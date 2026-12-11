namespace Brutal.MetalApi;

public interface IMetalHandle
{
    nint MetalHandle { get; }

    bool IsNull();
}

public readonly struct MtlDevice : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlDevice(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlCommandQueue : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlCommandQueue(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlCommandBuffer : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlCommandBuffer(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlRenderCommandEncoder : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlRenderCommandEncoder(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlBuffer : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlBuffer(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlTexture : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlTexture(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlLibrary : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlLibrary(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlFunction : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlFunction(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlRenderPipelineState : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlRenderPipelineState(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}

public readonly struct MtlDrawable : IMetalHandle
{
    public nint MetalHandle { get; }

    public MtlDrawable(nint handle) => MetalHandle = handle;

    public bool IsNull() => MetalHandle == 0;
}
