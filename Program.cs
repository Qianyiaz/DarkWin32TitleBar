using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using Silk.NET.Windowing.Glfw;

GlfwWindowing.Use(); // https://dotnet.github.io/Silk.NET/docs/hlu/troubleshooting
var window = Window.Create(WindowOptions.Default with
{
    Size = new Vector2D<int>(800, 450),
    API = GraphicsAPI.Default,
    Title = "MainWindow",
    IsEventDriven = true,
    VSync = true
});


GL gl = null!;
window.Load += () =>
{
    gl = window.CreateOpenGL();
    if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
        NativeMethods.SystemThemeWatcher.Watch(window.Native!.Win32!.Value.Hwnd);
};

window.Render += _ =>
{
    gl.Clear(ClearBufferMask.ColorBufferBit);
    window.SwapBuffers();
};

window.Resize += size =>
    gl.Viewport(0, 0, (uint)size.X, (uint)size.Y);

window.Closing += () => gl.Dispose();
window.Run();