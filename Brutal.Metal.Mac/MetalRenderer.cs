using Brutal.GlfwApi;

namespace Brutal.MetalApi;

/// <summary>
/// Draws one coloured triangle into a GLFW window. The window is the BRUTAL GLFW window. The draw
/// calls follow the same order as a Vulkan frame: device, pipeline, command buffer, present.
/// </summary>
public sealed class MetalRenderer : IDisposable
{
    public const string VertexFunctionName = "vertex_main";
    public const string FragmentFunctionName = "fragment_main";

    // Positions are clip space. The shader reads the buffer as tightly packed float2 + float3.
    public static ReadOnlySpan<float> Triangle =>
    [
        0.0f,
        -0.5f,
        1.0f,
        0.0f,
        0.0f,
        0.5f,
        0.5f,
        0.0f,
        1.0f,
        0.0f,
        -0.5f,
        0.5f,
        0.0f,
        0.0f,
        1.0f,
    ];

    public const string ShaderSource = """
        #include <metal_stdlib>
        using namespace metal;

        struct Vertex {
            float2 position;
            float3 color;
        };

        struct Varyings {
            float4 position [[position]];
            float3 color;
        };

        vertex Varyings vertex_main(uint vid [[vertex_id]], constant Vertex* vertices [[buffer(0)]]) {
            Vertex in = vertices[vid];
            Varyings out;
            out.position = float4(in.position, 0.0, 1.0);
            out.color = in.color;
            return out;
        }

        fragment float4 fragment_main(Varyings in [[stage_in]]) {
            return float4(in.color, 1.0);
        }
        """;

    readonly GlfwWindow _window;
    Device? _device;
    CommandQueue? _queue;
    RenderPipelineState? _pipeline;
    Buffer? _vertices;

    public MetalRenderer(GlfwWindow window)
    {
        _window = window;
        Layer = new MetalLayer(window);
    }

    public MetalLayer Layer { get; }

    public void DrawFrame()
    {
        var device = Device();
        var queue = Queue(device);
        var pipeline = Pipeline(device);
        var vertices = Vertices(device);

        var size = _window.FramebufferSize;
        Layer.Device = device;
        Layer.DrawableWidth = (nuint)size.X;
        Layer.DrawableHeight = (nuint)size.Y;
        Layer.Attach();

        var drawable = Layer.NextDrawable();
        var pass = new RenderPassDescriptor();
        pass.ColorAttachment.Texture = drawable.Texture;
        pass.ColorAttachment.LoadAction = MtlLoadAction.Clear;
        pass.ColorAttachment.StoreAction = MtlStoreAction.Store;
        pass.ColorAttachment.ClearColor = MtlClearColor.Black;

        var commandBuffer = queue.CreateCommandBuffer();
        var encoder = commandBuffer.CreateRenderCommandEncoder(pass);
        encoder.SetRenderPipelineState(pipeline);
        encoder.SetViewport(new MtlViewport(0, 0, size.X, size.Y, 0, 1));
        encoder.SetVertexBuffer(vertices, 0, 0);
        encoder.DrawPrimitives(MtlPrimitiveType.Triangle, 0, 3);
        encoder.EndEncoding();
        commandBuffer.Present(drawable);
        commandBuffer.Commit();
    }

    Device Device() => _device ??= Metal.CreateSystemDefaultDevice();

    CommandQueue Queue(Device device) => _queue ??= device.CreateCommandQueue();

    RenderPipelineState Pipeline(Device device)
    {
        if (_pipeline is not null)
            return _pipeline;

        var library = device.CreateLibrary(ShaderSource);
        var descriptor = new RenderPipelineDescriptor
        {
            VertexFunction = library.CreateFunction(VertexFunctionName),
            FragmentFunction = library.CreateFunction(FragmentFunctionName),
            ColorAttachmentPixelFormat = Layer.PixelFormat,
        };
        return _pipeline = device.CreateRenderPipelineState(descriptor);
    }

    Buffer Vertices(Device device)
    {
        if (_vertices is not null)
            return _vertices;

        var bytes = (nuint)(Triangle.Length * sizeof(float));
        var buffer = device.CreateBuffer(bytes, MtlResourceOptions.StorageModeShared);
        unsafe
        {
            var destination = new Span<float>(buffer.Contents(), Triangle.Length);
            Triangle.CopyTo(destination);
        }

        return _vertices = buffer;
    }

    public void Dispose()
    {
        _vertices?.Dispose();
        _pipeline?.Dispose();
        _queue?.Dispose();
        _device?.Dispose();
    }
}
