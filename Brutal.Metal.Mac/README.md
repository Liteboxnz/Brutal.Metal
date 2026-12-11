# Brutal.Metal.Mac

Mac-only Metal renderer. Copy this `mac` folder into its own git repo. It depends on BRUTAL packages. Nothing in BRUTAL depends on it.

The window is `Ahwoo.BRUTAL.Glfw`. The frame is `MetalRenderer`: device, shader library, pipeline, vertex buffer, `CAMetalLayer`, command buffer, present. That is the same order as the Vulkan triangle sample.

`Metal.framework` and Cocoa are not bound. `DrawFrame` throws `NotImplementedException` until those calls are filled in on a Mac. The first one is `MTLCreateSystemDefaultDevice`. The layer stub is `MetalLayer.CocoaView`, which should call `window.GetCocoaView()` from `Brutal.GlfwApi.Cocoa` and attach a `CAMetalLayer` to that `NSView`.

```xml
<PackageReference Include="LiteboxNZ.Brutal.Metal.Mac" Version="0.1.0-preview.1" />
```

```sh
dotnet run --project Brutal.Metal.Mac.Hello
```
