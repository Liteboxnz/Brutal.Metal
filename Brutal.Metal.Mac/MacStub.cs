using System.Runtime.CompilerServices;

namespace Brutal.MetalApi;

/// <summary>
/// Failure for every call that has to message Metal.framework or Cocoa. Those calls need a Mac.
/// </summary>
static class MacStub
{
    public static T Pending<T>([CallerMemberName] string member = "") =>
        throw new NotImplementedException($"{member} needs a Mac. Metal.framework is not bound yet.");

    public static void Pending([CallerMemberName] string member = "") =>
        throw new NotImplementedException($"{member} needs a Mac. Metal.framework is not bound yet.");
}
