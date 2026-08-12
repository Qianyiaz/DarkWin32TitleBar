using Hexa.NET.GLFW;

GLFW.Init();

GLFW.WindowHint(GLFW.GLFW_FOCUSED, 1); // Make window focused on start
GLFW.WindowHint(GLFW.GLFW_RESIZABLE, 1); // Make window resizable

var window = GLFW.CreateWindow(800, 450, "MainWindow", null, null);
if (window.IsNull)
{
    Console.WriteLine("Failed to create GLFW window.");
    GLFW.Terminate();
    return;
}

GLFW.MakeContextCurrent(window);

if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
    NativeMethods.SystemThemeWatcher.Watch(GLFW.GetWin32Window(window));

// Main loop
while (GLFW.WindowShouldClose(window) == 0) GLFW.WaitEvents(); // Just Wait

// Clean up and terminate GLFW
GLFW.DestroyWindow(window);
GLFW.Terminate();