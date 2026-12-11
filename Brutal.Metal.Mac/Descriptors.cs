namespace Brutal.MetalApi;

public readonly record struct MtlClearColor(double Red, double Green, double Blue, double Alpha)
{
    public static MtlClearColor Black => new(0, 0, 0, 1);
}

public readonly record struct MtlViewport(
    double OriginX,
    double OriginY,
    double Width,
    double Height,
    double ZNear,
    double ZFar
);

/// <summary>Managed stand-in for <c>MTLRenderPassDescriptor</c>. Filling this in does not touch Metal.</summary>
public sealed class RenderPassDescriptor
{
    public RenderPassColorAttachmentDescriptor ColorAttachment { get; } = new();
}

public sealed class RenderPassColorAttachmentDescriptor
{
    public Texture? Texture { get; set; }

    public MtlLoadAction LoadAction { get; set; }

    public MtlStoreAction StoreAction { get; set; }

    public MtlClearColor ClearColor { get; set; }
}

public sealed class RenderPipelineDescriptor
{
    public Function? VertexFunction { get; set; }

    public Function? FragmentFunction { get; set; }

    public MtlPixelFormat ColorAttachmentPixelFormat { get; set; } = MtlPixelFormat.BGRA8Unorm;
}
