namespace Brutal.MetalApi;

/// <summary><c>MTLPixelFormat</c>. Values match the Apple enumeration.</summary>
public enum MtlPixelFormat : ulong
{
    Invalid = 0,
    RGBA8Unorm = 70,
    BGRA8Unorm = 80,
    RGBA16Float = 115,
    Depth32Float = 252,
}

/// <summary><c>MTLPrimitiveType</c>.</summary>
public enum MtlPrimitiveType : ulong
{
    Point = 0,
    Line = 1,
    LineStrip = 2,
    Triangle = 3,
    TriangleStrip = 4,
}

/// <summary><c>MTLLoadAction</c>.</summary>
public enum MtlLoadAction : ulong
{
    DontCare = 0,
    Load = 1,
    Clear = 2,
}

/// <summary><c>MTLStoreAction</c>.</summary>
public enum MtlStoreAction : ulong
{
    DontCare = 0,
    Store = 1,
    MultisampleResolve = 2,
}

/// <summary><c>MTLResourceOptions</c>. Storage mode lives in bits 4..7.</summary>
[Flags]
public enum MtlResourceOptions : ulong
{
    None = 0,
    CpuCacheModeWriteCombined = 1,
    StorageModeShared = 0,
    StorageModeManaged = 1 << 4,
    StorageModePrivate = 2 << 4,
    StorageModeMemoryless = 3 << 4,
}
