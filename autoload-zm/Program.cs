using System.Diagnostics;
using autoload_zm;
using Kalon;

// all coordinates were calculated at 1920x1080 using 100% scaling with default text readability

Native.BlockInput(true);

Process.Start("boiii.exe");

nint gameHandle = 0;
var black = true;

while (black)
{
    Thread.Sleep(1000);

    foreach (var proc in Process.GetProcesses())
        if (proc.MainWindowTitle == "BOIII - knight")
        {
            if (Native.GetColorAt(5, 5) != Color.FromArgb(255, 0, 0, 0) &&
                Native.GetColorAt(5, 5) != Color.FromArgb(255, 28, 31, 52))
            {
                gameHandle = proc.MainWindowHandle;
                black = false;
            }
        }
}

Native.SetForegroundWindow(gameHandle);

Thread.Sleep(2000);

Native.SendEnterKey(gameHandle);

while (true)
{
    Thread.Sleep(1000);

    if (Native.GetColorAt(530, 384) == Color.FromArgb(255, 222, 97, 0))
        break;
}

Thread.Sleep(2500);

Native.SetForegroundWindow(gameHandle);

Thread.Sleep(500);

while (true)
{
    Native.SendDownArrowKey(gameHandle);
    Thread.Sleep(250);
    
    if (Native.GetColorAt(139, 809) == Color.FromArgb(255, 177, 57, 60))
    {
        break;
    }
}

Thread.Sleep(500);
Native.SendEnterKey(gameHandle);

Thread.Sleep(2000);

SendKeys.SendWait("{ENTER}");
Thread.Sleep(1000);
SendKeys.SendWait("{ENTER}");

CursorMover.MoveCursor(620, 198, TimeSpan.FromSeconds(1));
Thread.Sleep(1000);
Native.Click(620, 198);
SendKeys.SendWait("{ENTER}");

Native.BlockInput(false);