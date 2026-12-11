using Brutal.GlfwApi;
using Brutal.MetalApi;
using Brutal.Numerics;

// The window is a BRUTAL GLFW window. Metal rendering starts at MetalRenderer.DrawFrame.
// GLFW_NO_API leaves the window without an OpenGL context so a CAMetalLayer can own it.
if (!Glfw.Init())
{
    var errorCode = Glfw.GetError(out var errorMessage);
    throw new InvalidOperationException($"Failed to initialize GLFW: {errorCode}, {errorMessage}");
}

try
{
    Glfw.WindowHint(GlfwWindowHint.ClientApi, Glfw.Constants.GLFW_NO_API);
    Glfw.WindowHint(GlfwWindowHint.Visible, Glfw.Constants.GLFW_FALSE);

    using var window = Glfw.CreateWindow(
        new GlfwWindow.CreateInfo { Title = "Metal", Size = new int2(640, 480) }
    );
    using var renderer = new MetalRenderer(window);
    renderer.DrawFrame();
}
finally
{
    Glfw.Terminate();
}
