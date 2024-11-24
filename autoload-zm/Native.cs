using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Runtime.InteropServices;
// ReSharper disable InconsistentNaming

namespace autoload_zm;

[SuppressMessage("Interoperability", "SYSLIB1054:Use \'LibraryImportAttribute\' instead of \'DllImportAttribute\' to generate P/Invoke marshalling code at compile time")]
public static class Native
{
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetForegroundWindow(IntPtr hWnd);
    
    // https://stackoverflow.com/a/24759418
    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr GetDesktopWindow();
    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr GetWindowDC(IntPtr window);
    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern uint GetPixel(IntPtr dc, int x, int y);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern int ReleaseDC(IntPtr window, IntPtr dc);

    public static Color GetColorAt(int x, int y)
    {
        var desk = GetDesktopWindow();
        var dc = GetWindowDC(desk);
        var a = (int) GetPixel(dc, x, y);
#pragma warning disable CA1806
        ReleaseDC(desk, dc);
#pragma warning restore CA1806
        return Color.FromArgb(255, (a >> 0) & 0xff, (a >> 8) & 0xff, (a >> 16) & 0xff);
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

    private const int WM_KEYDOWN = 0x0100;
    private const int VK_RETURN = 0x0D;

    public static void SendEnterKey(IntPtr hWnd)
    {
        PostMessage(hWnd, WM_KEYDOWN, VK_RETURN, 0);
    }

    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, IntPtr dwExtraInfo);

    private const byte VK_DOWN = 0x28;
    private const int KEYEVENTF_EXTENDEDKEY = 0x0001;
    private const int KEYEVENTF_KEYUP = 0x0002;

    public static void SendDownArrowKey(nint hWnd)
    {
        SetForegroundWindow(hWnd);
        keybd_event(VK_DOWN, 0, KEYEVENTF_EXTENDEDKEY, IntPtr.Zero);
        keybd_event(VK_DOWN, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, IntPtr.Zero);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern void SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public MOUSEINPUT mi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }
    
    public static void Click(int x, int y)
    {
        var input = new INPUT[2];

        input[0].type = 0; // Mouse movement
        input[0].mi.dx = x * (65536 / Screen.PrimaryScreen!.Bounds.Width);
        input[0].mi.dy = y * (65536 / Screen.PrimaryScreen.Bounds.Height);
        input[0].mi.dwFlags = 0x8000 | 0x0001; // MOUSEEVENTF_ABSOLUTE | MOUSEEVENTF_MOVE

        input[1].type = 0; // Left button down
        input[1].mi.dwFlags = 0x0002; // MOUSEEVENTF_LEFTDOWN

        SendInput(2, input, Marshal.SizeOf(input[0].GetType()));
    }
    
    [DllImport("user32.dll", EntryPoint = "BlockInput")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool BlockInput([MarshalAs(UnmanagedType.Bool)] bool fBlockIt);
}