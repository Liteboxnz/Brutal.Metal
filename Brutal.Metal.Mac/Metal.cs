namespace Brutal.MetalApi;

/// <summary>
/// Metal entry point. Same role as <c>Brutal.VulkanApi.Vulkan</c>: one device, then queues and buffers.
/// Selectors such as <c>MTLCreateSystemDefaultDevice</c> are not sent yet.
/// </summary>
public static class Metal
{
    public const bool IsStub = true;

    public static Device CreateSystemDefaultDevice() => MacStub.Pending<Device>();
}

public abstract class MetalObject<THandle> : IMetalHandle, IDisposable
    where THandle : unmanaged, IMetalHandle
{
    public THandle Handle { get; protected init; }

    public nint MetalHandle => Handle.MetalHandle;

    public bool IsNull() => Handle.IsNull();

    public virtual void Dispose() => GC.SuppressFinalize(this);
}

public sealed class Device : MetalObject<MtlDevice>
{
    public string Label { get; set; } = "";

    internal Device(MtlDevice handle) => Handle = handle;

    public CommandQueue CreateCommandQueue() => MacStub.Pending<CommandQueue>();

    public Buffer CreateBuffer(nuint length, MtlResourceOptions options) => MacStub.Pending<Buffer>();

    /// <summary><c>newLibraryWithSource:options:error:</c>.</summary>
    public Library CreateLibrary(string source) => MacStub.Pending<Library>();

    public RenderPipelineState CreateRenderPipelineState(RenderPipelineDescriptor descriptor) =>
        MacStub.Pending<RenderPipelineState>();

    public static implicit operator MtlDevice(Device device) => device.Handle;
}

public sealed class CommandQueue : MetalObject<MtlCommandQueue>
{
    public Device Device { get; }

    public string Label { get; set; } = "";

    internal CommandQueue(Device device, MtlCommandQueue handle)
    {
        Device = device;
        Handle = handle;
    }

    public CommandBuffer CreateCommandBuffer() => MacStub.Pending<CommandBuffer>();

    public static implicit operator MtlCommandQueue(CommandQueue queue) => queue.Handle;
}

public sealed class CommandBuffer : MetalObject<MtlCommandBuffer>
{
    public CommandQueue Queue { get; }

    public string Label { get; set; } = "";

    internal CommandBuffer(CommandQueue queue, MtlCommandBuffer handle)
    {
        Queue = queue;
        Handle = handle;
    }

    public RenderCommandEncoder CreateRenderCommandEncoder(RenderPassDescriptor descriptor) =>
        MacStub.Pending<RenderCommandEncoder>();

    /// <summary><c>presentDrawable:</c>.</summary>
    public void Present(Drawable drawable) => MacStub.Pending();

    /// <summary><c>commit</c>.</summary>
    public void Commit() => MacStub.Pending();

    public void WaitUntilCompleted() => MacStub.Pending();

    public static implicit operator MtlCommandBuffer(CommandBuffer commandBuffer) => commandBuffer.Handle;
}

public sealed class RenderCommandEncoder : MetalObject<MtlRenderCommandEncoder>
{
    public CommandBuffer CommandBuffer { get; }

    internal RenderCommandEncoder(CommandBuffer commandBuffer, MtlRenderCommandEncoder handle)
    {
        CommandBuffer = commandBuffer;
        Handle = handle;
    }

    public void SetRenderPipelineState(RenderPipelineState pipeline) => MacStub.Pending();

    public void SetViewport(MtlViewport viewport) => MacStub.Pending();

    public void SetVertexBuffer(Buffer? buffer, nuint offset, nuint index) => MacStub.Pending();

    public void DrawPrimitives(MtlPrimitiveType primitiveType, nuint vertexStart, nuint vertexCount) =>
        MacStub.Pending();

    public void EndEncoding() => MacStub.Pending();

    public static implicit operator MtlRenderCommandEncoder(RenderCommandEncoder encoder) => encoder.Handle;
}

public sealed class Buffer : MetalObject<MtlBuffer>
{
    public Device Device { get; }

    public nuint Length { get; }

    public string Label { get; set; } = "";

    internal Buffer(Device device, MtlBuffer handle, nuint length)
    {
        Device = device;
        Handle = handle;
        Length = length;
    }

    public unsafe void* Contents() => MacStub.Pending<nint>().ToPointer();

    public static implicit operator MtlBuffer(Buffer buffer) => buffer.Handle;
}

public sealed class Texture : MetalObject<MtlTexture>
{
    public nuint Width { get; }

    public nuint Height { get; }

    public MtlPixelFormat PixelFormat { get; }

    internal Texture(MtlTexture handle, nuint width, nuint height, MtlPixelFormat pixelFormat)
    {
        Handle = handle;
        Width = width;
        Height = height;
        PixelFormat = pixelFormat;
    }

    public static implicit operator MtlTexture(Texture texture) => texture.Handle;
}

public sealed class Library : MetalObject<MtlLibrary>
{
    public Device Device { get; }

    internal Library(Device device, MtlLibrary handle)
    {
        Device = device;
        Handle = handle;
    }

    public Function CreateFunction(string name) => MacStub.Pending<Function>();

    public static implicit operator MtlLibrary(Library library) => library.Handle;
}

public sealed class Function : MetalObject<MtlFunction>
{
    public Library Library { get; }

    public string Name { get; }

    internal Function(Library library, MtlFunction handle, string name)
    {
        Library = library;
        Handle = handle;
        Name = name;
    }

    public static implicit operator MtlFunction(Function function) => function.Handle;
}

public sealed class RenderPipelineState : MetalObject<MtlRenderPipelineState>
{
    public Device Device { get; }

    internal RenderPipelineState(Device device, MtlRenderPipelineState handle)
    {
        Device = device;
        Handle = handle;
    }

    public static implicit operator MtlRenderPipelineState(RenderPipelineState pipeline) => pipeline.Handle;
}

public sealed class Drawable : MetalObject<MtlDrawable>
{
    public Texture Texture => MacStub.Pending<Texture>();

    internal Drawable(MtlDrawable handle) => Handle = handle;

    public static implicit operator MtlDrawable(Drawable drawable) => drawable.Handle;
}
