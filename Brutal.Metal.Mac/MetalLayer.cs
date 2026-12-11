using Brutal.GlfwApi;

namespace Brutal.MetalApi;

/// <summary>
/// <c>CAMetalLayer</c> attached to a GLFW window's <c>NSView</c>. Creating the layer and asking for
/// a drawable both message Cocoa, so both are stubs.
/// </summary>
public sealed class MetalLayer
{
    public GlfwWindow Window { get; }

    public Device? Device { get; set; }

    public MtlPixelFormat PixelFormat { get; set; } = MtlPixelFormat.BGRA8Unorm;

    public nuint DrawableWidth { get; set; }

    public nuint DrawableHeight { get; set; }

    public MetalLayer(GlfwWindow window) => Window = window;

    /// <summary>
    /// On a Mac this is <c>window.GetCocoaView()</c> from <c>Brutal.GlfwApi.Cocoa</c>, then a
    /// <c>CAMetalLayer</c> assigned to <c>NSView.layer</c> with <c>wantsLayer</c> set.
    /// </summary>
    public nint CocoaView() =>
        throw new NotImplementedException(
            $"glfwGetCocoaView for '{Window.Title}' is macOS-only. Call GetCocoaView() from Brutal.GlfwApi.Cocoa on a Mac, then attach a CAMetalLayer."
        );

    public void Attach() => MacStub.Pending();

    public Drawable NextDrawable() => MacStub.Pending<Drawable>();
}
