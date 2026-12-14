# Overview of renderers

See also

This page gives an overview of Godot's renderers, focusing on the differences
between their rendering features. For more technical details on the renderers,
see Internal rendering architecture.

## Introduction

Godot 4 includes three renderers:

- Forward+. The most advanced renderer, suited for desktop platforms only.
Used by default on desktop platforms. This renderer uses Vulkan, Direct3D 12,
or Metal as the rendering driver, and it uses the RenderingDevice backend.
- Mobile. Fewer features, but renders simple scenes faster. Suited for mobile
and desktop platforms. Used by default on mobile platforms. This renderer uses
Vulkan, Direct3D 12, or Metal as the rendering driver, and it uses
the RenderingDevice backend.
- Compatibility, sometimes called GL Compatibility. The least advanced
renderer, suited for low-end desktop and mobile platforms. Used by default on
the web platform. This renderer uses OpenGL as the rendering driver.

### Renderers, rendering drivers, and RenderingDevice

![Diagram of rendering layers. The Compatibility renderer runs on the OpenGL driver. The Forward+ and Mobile renderers run on RenderingDevice, which can use Vulkan, Direct3D 12, or Metal as a rendering driver.](../../_images/renderers_rendering_layers.png)

Godot's rendering abstraction layers.

The renderer, or rendering method, determines which features are available.
Most of the time, this is the only thing you need to think about. Godot's renderers
are Forward+, Mobile, and Compatibility.

The rendering driver tells the GPU what to do, using a graphics API. Godot can
use the OpenGL, Vulkan, Direct3D 12, and Metal rendering drivers.
Not every GPU supports every rendering driver, and therefore not every GPU supports
all renderers. Vulkan, Direct3D 12, and Metal are modern, low-level graphics APIs,
and requires newer hardware. OpenGL is an older graphics API that runs on most hardware.

RenderingDevice is a rendering backend, an abstraction layer between the renderer
and the rendering driver. It is used by the Forward+ and Mobile renderers, and
these renderers are sometimes called "RenderingDevice-based renderers".

## Choosing a renderer

Choosing a renderer is a complex question, and depends on your hardware and the
which platforms you are developing for. As a starting point:

Choose Forward+ if:

> You are developing for desktop.
> You have relatively new hardware which supports Vulkan, Direct3D 12, or Metal.
> You are developing a 3D game.
> You want to use the most advanced rendering features.

Choose Mobile if:

> You are developing for newer mobile devices, desktop XR, or desktop.
> You have relatively new hardware which supports Vulkan, Direct3D 12, or Metal.
> You are developing a 3D game.
> You want to use advanced rendering features, subject to the limitations
> of mobile hardware.

Choose Compatibility if:

> You are developing for older mobile devices, older desktop devices, or
> standalone XR. The Compatibility renderer supports the widest range of hardware.
> You are developing for web. In this case, Compatibility is the only choice.
> You have older hardware which does not support Vulkan. In this case,
> Compatibility is the only choice.
> You are developing a 2D game, or a 3D game which does not need advanced
> rendering features.
> You want the best performance possible on all devices and don't need advanced
> rendering features.

Keep in mind every game is unique, and this is only a starting point. For example,
you might choose to use the Compatibility renderer even though you have the latest
GPU, so you can support the widest range of hardware. Or you might want to use the
Forward+ renderer for a 2D game, so you can use advanced features like compute shaders.

### Switching between renderers

In the editor, you can always switch between renderers by clicking on the renderer
name in the upper-right corner of the editor.

Switching between renderers may require some manual tweaks to your scene, lighting,
and environment, since each renderer is different. In general, switching between
the Mobile and Forward+ renderers will require fewer adjustments than switching
between the Compatibility renderer and the Forward+ or Mobile renderers.

Since Godot 4.4, when using Forward+ or Mobile, if Vulkan is not supported, the
engine will fall back to Direct3D 12 and vice versa. If the attempted fallback
driver is not supported either, the engine will then fall back to Compatibility
when the RenderingDevice backend is not supported. This allows the project to run
anyway, but it may look different than the intended appearance due to the more
limited renderer. This behavior can be disabled in the project settings by unchecking
Rendering > Rendering Device > Fallback to OpenGL 3.

## Feature comparison

This is not a complete list of the features of each renderer. If a feature is
not listed here, it is available in all renderers, though it may be much faster
on some renderers. For a list of all features in Godot, see List of features.

Hardware with RenderingDevice support is hardware which can run Vulkan, Direct3D
12, or Metal.

### Overall comparison

Feature | Compatibility | Mobile | Forward+
Required
hardware | Older or low-end. | Newer or high-end.
Requires Vulkan, Direct3D
12, or Metal support. | Newer or high-end.
Requires Vulkan, Direct3D
12, or Metal support.
Runs on new hardware | ✔️ Yes. | ✔️ Yes. | ✔️ Yes.
Runs on old and
low-end hardware | ✔️ Yes. | ✔️ Yes, but slower than
Compatibility. | ✔️ Yes, but slowest of
all renderers.
Runs on hardware
without
RenderingDevice
support | ✔️ Yes. | ❌ No. | ❌ No.
Target platforms | Mobile, low-end desktop,
web. | Mobile, desktop. | Desktop.
Desktop | ✔️ Yes. | ✔️ Yes. | ✔️ Yes.
Mobile | ✔️ Yes (low-end). | ✔️ Yes (high-end). | ⚠️ Supported, but poorly
optimized. Use Mobile or
Compatibility instead.
XR | ✔️ Yes. Recommended for
standalone headsets. | ✔️ Yes. Recommended for
desktop headsets. | ⚠️ Supported, but poorly
optimized. Use Mobile or
Compatibility instead.
Web | ✔️ Yes. | ❌ No. | ❌ No.
2D Games | ✔️ Yes. | ✔️ Yes, but
Compatibility is usually
good enough for 2D. | ✔️ Yes, but
Compatibility is usually
good enough for 2D.
3D Games | ✔️ Yes. | ✔️ Yes. | ✔️ Yes.
Feature set | 2D and core 3D features. | Most rendering features. | All rendering features.
2D rendering
features | ✔️ Yes. | ✔️ Yes. | ✔️ Yes.
Core 3D rendering
features | ✔️ Yes. | ✔️ Yes. | ✔️ Yes.
Advanced
rendering features | ❌ No. | ⚠️ Yes, limited by
mobile hardware. | ✔️ Yes. All rendering
features are supported.
New features | ⚠️ Some new rendering
features are added to
Compatibility. Features
are added after Mobile
and Forward+. | ✔️ Most new rendering
features are added to
Mobile. Mobile usually
gets new features as
Forward+ does. | ✔️ All new features are
added to Forward+. As the
focus of new development,
Forward+ gets features
first.
Rendering cost | Low base cost, but
high scaling cost. | Medium base cost, and
medium scaling cost. | Highest base cost, and
low scaling cost.
Rendering driver | OpenGL. | Vulkan, Direct3D 12, or
Metal. | Vulkan, Direct3D 12, or
Metal.

### Lights and shadows

See 3D lights and shadows for more information.

Feature | Compatibility | Mobile | Forward+
Lighting approach | Forward single-pass.
Lights with shadows use
a multi-pass approach and
less accurate blending. | Forward single-pass. | Clustered forward.
Maximum
OmniLights | 8 per mesh. Can be
increased. | 8 per mesh, 256 per view. | 512 per cluster. Can be
increased.
Maximum
SpotLights | 8 per mesh. Can be
increased. | 8 per mesh, 256 per view. | 512 per cluster. Can be
increased.
Maximum
DirectionalLights | 8 | 8 | 8
PCSS for
OmniLight and SpotLight | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
PCSS for
DirectionalLight | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Light projector
textures | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.

### Global Illumination

See Introduction to global illumination for more information.

Feature | Compatibility | Mobile | Forward+
ReflectionProbe | ✔️ Supported, 2 per
mesh. | ✔️ Supported, 8 per
mesh. | ✔️ Supported, unlimited.
LightmapGI | ⚠️ Rendering of baked
lightmaps is supported.
Baking requires hardware
with RenderingDevice
support. | ✔️ Supported. | ✔️ Supported.
VoxelGI | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Screen-Space
Indirect Lighting (SSIL) | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Signed Distance Field
Global Illumination
(SDFGI) | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.

### Environment and post-processing

See Environment and post-processing for more information.

Feature | Compatibility | Mobile | Forward+
Fog (Depth and Height) | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Volumetric Fog | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Tonemapping | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Screen-Space Reflections | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Screen-Space Ambient
Occlusion (SSAO) | ✔️ Supported. | ❌ Not supported. | ✔️ Supported.
Screen-Space
Indirect Lighting (SSIL) | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Signed Distance Field
Global Illumination
(SDFGI) | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Glow | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Adjustments | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Custom post-processing
with fullscreen quad | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Custom post-processing
with CompositorEffects | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.

### Antialiasing

See 3D antialiasing for more information.

Feature | Compatibility | Mobile | Forward+
MSAA 3D | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
MSAA 2D | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
TAA | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
FSR2 | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
FXAA | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
SMAA | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
SSAA | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Screen-space
roughness limiter | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.

### StandardMaterial features

See Standard Material 3D and ORM Material 3D for more information.

Feature | Compatibility | Mobile | Forward+
Sub-surface scattering | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.

### Shader features

See Shading reference for more information.

Feature | Compatibility | Mobile | Forward+
Screen texture | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Depth texture | ✔️ Supported. | ✔️ Supported. | ✔️ Supported.
Normal/Roughness buffer | ❌ Not supported. | ❌ Not supported. | ✔️ Supported.
Compute shaders | ❌ Not supported. | ⚠️ Supported, but comes
with a performance
penalty on older devices. | ✔️ Supported.

### Other features

Feature | Compatibility | Mobile | Forward+
Color precision | RGBA8. Low dynamic range,
medium precision. | RGB10A2. Medium dynamic
range, low precision.
RGBA16F if HDR 2D is
enabled. | RGBA16F. High dynamic
range, good precision.
Depth precision | 24-bit without reverse Z.
Medium precision. | 24-bit with reverse Z.
Medium precision. | 32-bit with reverse Z.
Good precision.
Debanding | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
Variable rate
shading | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
Decals | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
Particle trails | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
Particle SDF collision | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
Depth of field blur | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
Adaptive and Mailbox
VSync modes | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
2D HDR Viewport | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
HDR output | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
RenderingDevice
access | ❌ Not supported. | ✔️ Supported. | ✔️ Supported.
# Using Viewports

## Introduction

Think of a Viewport as a screen onto which the game is projected. In order
to see the game, we need to have a surface on which to draw it. That surface is
the Root Viewport.

![../../_images/subviewportnode.png](../../_images/subviewportnode.png)

SubViewports are a kind of Viewport that can be added to the scene so that there
are multiple surfaces to draw on. When we are drawing to a SubViewport, we call it a render target. We can access the contents
of a render target by accessing its corresponding texture.
By using a SubViewport as render target, we can either render multiple scenes simultaneously or we can render to
a ViewportTexture which is applied to an object in the scene, for example a dynamic
skybox.

SubViewports have a variety of use cases, including:

- Rendering 3D objects within a 2D game
- Rendering 2D elements in a 3D game
- Rendering dynamic textures
- Generating procedural textures at runtime
- Rendering multiple cameras in the same scene

What all these use cases have in common is that you are given the ability to
draw objects to a texture as if it were another screen and can then choose
what to do with the resulting texture.

Another kind of Viewports in Godot are Windows. They allow their content to be projected onto a window. While the Root Viewport is a Window, they are less
flexible. If you want to use the texture of a Viewport, you'll be working with SubViewports most of the time.

## Input

Viewports are also responsible for delivering properly adjusted and
scaled input events to their children nodes. By default SubViewports don't
automatically receive input, unless they receive it from their direct
SubViewportContainer parent node. In this case, input can be
disabled with the Disable Input property.

![../../_images/input.png](../../_images/input.png)

For more information on how Godot handles input, please read the Input Event Tutorial.

## Listener

Godot supports 3D sound (in both 2D and 3D nodes). More on this can be
found in the Audio Streams Tutorial. For this type of sound to be
audible, the Viewport needs to be enabled as a listener (for 2D or 3D).
If you are using a SubViewport to display your World3D or
World2D, don't forget to enable this!

## Cameras (2D & 3D)

When using a Camera3D or
Camera2D, it will always display on the
closest parent Viewport (going towards the root). For example, in the
following hierarchy:

![../../_images/cameras.png](../../_images/cameras.png)

CameraA will display on the Root Viewport and it will draw MeshA. CameraB
will be captured by the SubViewport along with MeshB. Even though MeshB is in the scene
hierarchy, it will still not be drawn to the Root Viewport. Similarly, MeshA will not
be visible from the SubViewport because SubViewports only
capture nodes below them in the hierarchy.

There can only be one active camera per Viewport, so if there is more
than one, make sure that the desired one has the current property set,
or make it the current camera by calling:

```
camera.make_current()
```

```
camera.MakeCurrent();
```

By default, cameras will render all objects in their world. In 3D, cameras can use their
cull_mask property combined with the
VisualInstance3D's layer
property to restrict which objects are rendered.

## Scale & stretching

SubViewports have a size property, which represents the size of the SubViewport
in pixels. For SubViewports which are children of SubViewportContainers,
these values are overridden, but for all others, this sets their resolution.

It is also possible to scale the 2D content and make the SubViewport resolution
different from the one specified in size, by calling:

```
sub_viewport.set_size_2d_override(Vector2i(width, height)) # Custom size for 2D.
sub_viewport.set_size_2d_override_stretch(true) # Enable stretch for custom size.
```

```
subViewport.Size2DOverride = new Vector2I(width, height); // Custom size for 2D.
subViewport.Size2DOverrideStretch = true; // Enable stretch for custom size.
```

For information on scaling and stretching with the Root Viewport visit the Multiple Resolutions Tutorial

## Worlds

For 3D, a Viewport will contain a World3D. This
is basically the universe that links physics and rendering together.
Node3D-based nodes will register using the World3D of the closest Viewport.
By default, newly created Viewports do not contain a World3D but
use the same as their parent Viewport. The Root Viewport always contains a
World3D, which is the one objects are rendered to by default.

A World3D can
be set in a Viewport using the World 3D property, that will separate
all children nodes of this Viewport and will prevent them from interacting with the parent
Viewport's World3D. This is especially useful in scenarios where, for
example, you might want to show a separate character in 3D imposed over
the game (like in StarCraft).

As a helper for situations where you want to create Viewports that
display single objects and don't want to create a World3D, Viewport has
the option to use its Own World3D. This is useful when you want to
instance 3D characters or objects in World2D.

For 2D, each Viewport always contains its own World2D.
This suffices in most cases, but in case sharing them may be desired, it
is possible to do so by setting world_2d on the Viewport through code.

For an example of how this works, see the demo projects 3D in 2D [https://github.com/godotengine/godot-demo-projects/tree/master/viewport/3d_in_2d] and 2D in 3D [https://github.com/godotengine/godot-demo-projects/tree/master/viewport/2d_in_3d] respectively.

## Capture

It is possible to query a capture of the Viewport contents. For the Root
Viewport, this is effectively a screen capture. This is done with the
following code:

```
# Retrieve the captured Image using get_image().
var img = get_viewport().get_texture().get_image()
# Convert Image to ImageTexture.
var tex = ImageTexture.create_from_image(img)
# Set sprite texture.
sprite.texture = tex
```

```
// Retrieve the captured Image using get_image().
var img = GetViewport().GetTexture().GetImage();
// Convert Image to ImageTexture.
var tex = ImageTexture.CreateFromImage(img);
// Set sprite texture.
sprite.Texture = tex;
```

But if you use this in _ready() or from the first frame of the Viewport's initialization,
you will get an empty texture because there is nothing to get as texture. You can deal with
it using (for example):

```
# Wait until the frame has finished before getting the texture.
await RenderingServer.frame_post_draw
# You can get the image after this.
```

```
// Wait until the frame has finished before getting the texture.
await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
// You can get the image after this.
```

## Viewport Container

If the SubViewport is a child of a SubViewportContainer, it will become active and display anything it has inside. The layout looks like this:

![../../_images/container.png](../../_images/container.png)

The SubViewport will cover the area of its parent SubViewportContainer completely
if Stretch is set to true in the SubViewportContainer.

Note

The size of the SubViewportContainer cannot be smaller than the size of the SubViewport.

## Rendering

Due to the fact that the Viewport is an entryway into another rendering surface, it exposes a few
rendering properties that can be different from the project settings. You can
choose to use a different level of MSAA for each Viewport. The default behavior is Disabled.

If you know that the Viewport is only going to be used for 2D, you can Disable 3D. Godot will then
restrict how the Viewport is drawn.
Disabling 3D is slightly faster and uses less memory compared to enabled 3D. It's a good idea to disable 3D if your viewport doesn't render anything in 3D.

Note

If you need to render 3D shadows in the viewport, make sure to set the viewport's positional_shadow_atlas_size property to a value higher than 0.
Otherwise, shadows won't be rendered. By default, the equivalent project setting is set to 4096 on desktop platforms and 2048 on mobile platforms.

Godot also provides a way of customizing how everything is drawn inside Viewports using Debug Draw.
Debug Draw allows you to specify a mode which determines how the Viewport will display things drawn
inside it. Debug Draw is Disabled by default. Some other options are Unshaded, Overdraw, and Wireframe. For a full list, refer to the Viewport Documentation.

- Debug Draw = Disabled (default): The scene is drawn normally.

- Debug Draw = Unshaded: Unshaded draws the scene without using lighting information so all the objects appear flatly colored in their albedo color.

- Debug Draw = Overdraw: Overdraw draws the meshes semi-transparent with an additive blend so you can see how the meshes overlap.

- Debug Draw = Wireframe: Wireframe draws the scene using only the edges of triangles in the meshes.

Note

Debug Draw modes are currently not supported when using the
Compatibility rendering method. They will appear as regular draw modes.

## Render target

When rendering to a SubViewport, whatever is inside will not be
visible in the scene editor. To display the contents, you have to draw the SubViewport's ViewportTexture somewhere.
This can be requested via code using (for example):

```
# This gives us the ViewportTexture.
var tex = viewport.get_texture()
sprite.texture = tex
```

```
// This gives us the ViewportTexture.
var tex = viewport.GetTexture();
sprite.Texture = tex;
```

Or it can be assigned in the editor by selecting "New ViewportTexture"

![../../_images/texturemenu.png](../../_images/texturemenu.png)

and then selecting the Viewport you want to use.

![../../_images/texturepath.png](../../_images/texturepath.png)

Every frame, the Viewport's texture is cleared away with the default clear color (or a transparent
color if Transparent BG is set to true). This can be changed by setting Clear Mode to Never or Next Frame.
As the name implies, Never means the texture will never be cleared, while next frame will
clear the texture on the next frame and then set itself to Never.

By default, re-rendering of the SubViewport happens when
its ViewportTexture has been drawn in a frame. If visible, it will be
rendered, otherwise, it will not. This behavior can be changed by setting Update Mode to Never, Once, Always, or When Parent Visible.
Never and Always will never or always re-render respectively. Once will re-render the next frame and change to Never afterwards. This can be used to manually update the Viewport.
This flexibility allows users to render an image once and then use the texture without incurring the cost of rendering every frame.

Note

Make sure to check the Viewport demos. They are available in the
viewport folder of the demos archive, or at
https://github.com/godotengine/godot-demo-projects/tree/master/viewport.
# Multiple resolutions

## The problem of multiple resolutions

Developers often have trouble understanding how to best support multiple
resolutions in their games. For desktop and console games, this is more or less
straightforward, as most screen aspect ratios are 16:9 and resolutions
are standard (720p, 1080p, 1440p, 4K, …).

For mobile games, at first, it was easy. For many years, the iPhone and iPad
used the same resolution. When Retina was implemented, they just doubled
the pixel density; most developers had to supply assets in default and double
resolutions.

Nowadays, this is no longer the case, as there are plenty of different screen
sizes, densities, and aspect ratios. Non-conventional sizes are also becoming
increasingly popular, such as ultrawide displays.

For 3D rendering, there is not much of a need to support multiple resolutions.
Thanks to its vector-based nature, 3D geometry will just fill the screen based
on the viewport size. For 2D and game UIs, this is a different matter,
as art needs to be created using specific pixel sizes in software such
as Photoshop, GIMP or Krita.

Since layouts, aspect ratios, resolutions, and pixel densities can change so
much, it is no longer possible to design UIs for every specific screen.
Another method must be used.

## One size fits all

The most common approach is to use a single base resolution and
then fit it to everything else. This resolution is how most players are expected
to play the game (given their hardware). For mobile, Google has useful stats [https://developer.android.com/about/dashboards] online, and for desktop,
Steam also does [https://store.steampowered.com/hwsurvey/].

As an example, Steam shows that the most common primary display resolution is
1920×1080, so a sensible approach is to develop a game for this resolution, then
handle scaling for different sizes and aspect ratios.

Godot provides several useful tools to do this easily.

See also

You can see how Godot's support for multiple resolutions works in action using the
Multiple Resolutions and Aspect Ratios demo project [https://github.com/godotengine/godot-demo-projects/tree/master/gui/multiple_resolutions].

## Base size

A base size for the window can be specified in the Project Settings under
Display → Window.

![../../_images/screenres.png](../../_images/screenres.png)

However, what it does is not completely obvious; the engine will not
attempt to switch the monitor to this resolution. Rather, think of this
setting as the "design size", i.e. the size of the area that you work
with in the editor. This setting corresponds directly to the size of the
blue rectangle in the 2D editor.

There is often a need to support devices with screen and window sizes
that are different from this base size. Godot offers many ways to
control how the viewport will be resized and stretched to different
screen sizes.

Note

On this page, window refers to the screen area allotted to your game
by the system, while viewport refers to the root object (accessible
from get_tree().root) which the game controls to fill this screen area.
This viewport is a Window instance. Recall from the
introduction that all Window objects are viewports.

To configure the stretch base size at runtime from a script, use the
get_tree().root.content_scale_size property (see
Window.content_scale_size).
Changing this value can indirectly change the size of 2D elements. However, to
provide a user-accessible scaling option, using
Stretch Scale is recommended as it's easier to
adjust.

Note

Godot follows a modern approach to multiple resolutions. The engine will
never change the monitor's resolution on its own. While changing the
monitor's resolution is the most efficient approach, it's also the least
reliable approach as it can leave the monitor stuck on a low resolution if
the game crashes. This is especially common on macOS or Linux which don't
handle resolution changes as well as Windows.

Changing the monitor's resolution also removes any control from the game
developer over filtering and aspect ratio stretching, which can be important
to ensure correct display for pixel art games.

On top of that, changing the monitor's resolution makes alt-tabbing in and
out of a game much slower since the monitor has to change resolutions every
time this is done.

## Resizing

There are several types of devices, with several types of screens, which
in turn have different pixel density and resolutions. Handling all of
them can be a lot of work, so Godot tries to make the developer's life a
little easier. The Viewport
node has several functions to handle resizing, and the root node of the
scene tree is always a viewport (scenes loaded are instanced as a child
of it, and it can always be accessed by calling
get_tree().root or get_node("/root")).

In any case, while changing the root Viewport params is probably the
most flexible way to deal with the problem, it can be a lot of work,
code and guessing, so Godot provides a set of parameters in the
project settings to handle multiple resolutions.

Tip

To render 3D at a lower resolution than 2D elements (without needing
separate viewports), you can use Godot's
resolution scaling support. This is a good way
to improve performance significantly in GPU-bottlenecked scenarios.
This works with any stretch mode and stretch aspect combination.

## Stretch settings

Note

When testing different stretch modes and stretch aspect settings, make sure
game embedding is configured to use the Stretch to Fit
scaling option:

![../../_images/multiple_resolutions_game_embedding_size_dropdown.png](../../_images/multiple_resolutions_game_embedding_size_dropdown.png)

This ensures the viewport size always matches the window size, like when
game embedding is disabled.

Stretch settings are located in the project settings and provide several options:

![../../_images/stretchsettings.png](../../_images/stretchsettings.png)

### Stretch Mode

The Stretch Mode setting defines how the base size is stretched to fit
the resolution of the window or screen. The animations below use a "base
size" of just 16×9 pixels to demonstrate the effect of different stretch
modes. A single sprite, also 16×9 pixels in size, covers the entire viewport,
and a diagonal Line2D is added on top of it:

![../../_images/stretch_demo_scene.png](../../_images/stretch_demo_scene.png)

- Stretch Mode = Disabled (default): No stretching happens. One
unit in the scene corresponds to one pixel on the screen. In this
mode, the Stretch Aspect setting has no effect.
- Stretch Mode = Canvas Items: In this mode, the base size specified in
width and height in the project settings is
stretched to cover the whole screen (taking the Stretch Aspect
setting into account). This means that everything is rendered
directly at the target resolution. 3D is unaffected,
while in 2D, there is no longer a 1:1 correspondence between sprite
pixels and screen pixels, which may result in scaling artifacts.
- Stretch Mode = Viewport: Viewport scaling means that the size of
the root Viewport is set precisely to the
base size specified in the Project Settings' Display section.
The scene is rendered to this viewport first. Finally, this viewport
is scaled to fit the screen (taking the Stretch Aspect setting into
account).

To configure the stretch mode at runtime from a script, use the
get_tree().root.content_scale_mode property (see
Window.content_scale_mode
and the ContentScaleMode enum).

### Stretch Aspect

The second setting is the stretch aspect. Note that this only takes effect if
Stretch Mode is set to something other than Disabled.

In the animations below, you will notice gray and black areas. The black
areas are added by the engine and cannot be drawn into. The gray areas
are part of your scene, and can be drawn to. The gray areas correspond
to the region outside the blue frame you see in the 2D editor.

- Stretch Aspect = Ignore: Ignore the aspect ratio when stretching
the screen. This means that the original resolution will be stretched
to exactly fill the screen, even if it's wider or narrower. This may
result in nonuniform stretching: things looking wider or taller than
designed.
- Stretch Aspect = Keep: Keep aspect ratio when stretching the
screen. This means that the viewport retains its original size
regardless of the screen resolution, and black bars will be added to
the top/bottom of the screen ("letterboxing") or the sides
("pillarboxing").
This is a good option if you know the aspect ratio of your target
devices in advance, or if you don't want to handle different aspect
ratios.
- Stretch Aspect = Keep Width: Keep aspect ratio when stretching the
screen. If the screen is wider than the base size, black bars are
added at the left and right (pillarboxing). But if the screen is
taller than the base resolution, the viewport will be grown in the
vertical direction (and more content will be visible to the bottom).
You can also think of this as "Expand Vertically".
This is usually the best option for creating GUIs or HUDs that scale,
so some controls can be anchored to the bottom
(Size and anchors).
- Stretch Aspect = Keep Height: Keep aspect ratio when stretching
the screen. If the screen is taller than the base size, black
bars are added at the top and bottom (letterboxing). But if the
screen is wider than the base resolution, the viewport will be grown
in the horizontal direction (and more content will be visible to the
right). You can also think of this as "Expand Horizontally".
This is usually the best option for 2D games that scroll horizontally
(like runners or platformers).
- Stretch Aspect = Expand: Keep aspect ratio when stretching the
screen, but keep neither the base width nor height. Depending on the
screen aspect ratio, the viewport will either be larger in the
horizontal direction (if the screen is wider than the base size) or
in the vertical direction (if the screen is taller than the original
size).

Tip

To support both portrait and landscape mode with a similar automatically
determined scale factor, set your project's base resolution to be a square
(1:1 aspect ratio) instead of a rectangle. For instance, if you wish to design
for 1280×720 as the base resolution but wish to support both portrait and
landscape mode, use 720×720 as the project's base window size in the
Project Settings.

To allow the user to choose their preferred screen orientation at runtime,
remember to set Display > Window > Handheld > Orientation to sensor.

To configure the stretch aspect at runtime from a script, use the
get_tree().root.content_scale_aspect property (see
Window.content_scale_aspect
and the ContentScaleAspect enum).

### Stretch Scale

The Scale setting allows you to add an extra scaling factor on top of
what the Stretch options above already provide. The default value of 1.0
means that no additional scaling occurs.

For example, if you set Scale to 2.0 and leave Stretch Mode on
Disabled, each unit in your scene will correspond to 2×2 pixels on the
screen. This is a good way to provide scaling options for non-game applications.

If Stretch Mode is set to canvas_items, 2D elements will be scaled
relative to the base window size, then multiplied by the Scale setting. This
can be exposed to players to allow them to adjust the automatically determined
scale to their liking, for better accessibility.

If Stretch Mode is set to viewport, the viewport's resolution is divided
by Scale. This makes pixels look larger and reduces rendering resolution
(with a given window size), which can improve performance.

To configure the stretch scale at runtime from a script, use the
get_tree().root.content_scale_factor property (see
Window.content_scale_factor).

You can also adjust the scale at which the default project theme is generated
using the GUI > Theme > Default Theme Scale project setting. This can be
used to create more logically-sized UIs at base resolutions that are
significantly higher or lower than the default. However, this project setting
cannot be changed at runtime, as its value is only read once when the project starts.

### Stretch Scale Mode

Since Godot 4.2, the Stretch Scale Mode setting allows you to constrain the
automatically determined scale factor (as well as the manually specified
Stretch Scale setting) to integer values. By default, this setting is set to
fractional, which allows any scale factor to be applied (including fractional
values such as 2.5). When set to integer, the value is rounded down to
the nearest integer. For example, instead of using a scale factor of 2.5, it
would be rounded down to 2.0. This is useful to prevent distortion when
displaying pixel art.

Compare this pixel art which is displayed with the viewport stretch mode,
with the stretch scale mode set to fractional:

![Fractional scaling example (incorrect pixel art appearance)](../../_images/multiple_resolutions_pixel_art_fractional_scaling.png)

Checkerboard doesn't look "even". Line widths in the logo and text varies wildly.

This pixel art is also displayed with the viewport stretch mode, but the
stretch scale mode is set to integer this time:

![Integer scaling example (correct pixel art appearance)](../../_images/multiple_resolutions_pixel_art_integer_scaling.png)

Checkerboard looks perfectly even. Line widths are consistent.

For example, if your viewport base size is 640×360 and the window size is 1366×768:

- When using fractional, the viewport is displayed at a resolution of
1366×768 (scale factor is roughly 2.133×). The entire window space is used.
Each pixel in the viewport corresponds to 2.133×2.133 pixels in the displayed
area. However, since displays can only display "whole" pixels, this will lead
to uneven pixel scaling which results in incorrect appearance of pixel art.
- When using integer, the viewport is displayed at a resolution of 1280×720
(scale factor is 2×). The remaining space is filled with black bars on all
four sides, so that each pixel in the viewport corresponds to 2×2 pixels in
the displayed area.

This setting is effective with any stretch mode. However, when using the
disabled stretch mode, it will only affect the Stretch Scale setting by
rounding it down to the nearest integer value. This can be used for 3D games
that have a pixel art UI, so that the visible area in the 3D viewport doesn't
reduce in size (which occurs when using canvas_items or viewport stretch
mode with the integer scale mode).

Tip

Games should use the Exclusive Fullscreen window mode, as opposed to
Fullscreen which is designed to prevent Windows from automatically
treating the window as if it was exclusive fullscreen.

Fullscreen is meant to be used by GUI applications that want to use
per-pixel transparency without a risk of having it disabled by the OS. It
achieves this by leaving a 1-pixel line at the bottom of the screen. By
contrast, Exclusive Fullscreen uses the actual screen size and allows
Windows to reduce jitter and input lag for fullscreen games.

When using integer scaling, this is particularly important as the 1-pixel
height reduction from the Fullscreen mode can cause integer scaling to
use a smaller scale factor than expected.

## Common use case scenarios

The following settings are recommended to support multiple resolutions and aspect
ratios well.

### Desktop game

Non-pixel art:

- Set the base window width to 1920 and window height to 1080. If you have a
display smaller than 1920×1080, set Window Width Override and Window Height Override to
lower values to make the window smaller when the project starts.
- Alternatively, if you're targeting high-end devices primarily, set the base
window width to 3840 and window height to 2160.
This allows you to provide higher resolution 2D assets, resulting in crisper
visuals at the cost of higher memory usage and file sizes. You'll also want
to increase GUI > Theme > Default Theme Scale to a value between 2.0
and 3.0 to ensure UI elements remain readable.

Note that this will make non-mipmapped textures grainy on low resolution devices,
so make sure to follow the instructions described in
Reducing aliasing on downsampling.
  - Note that this will make non-mipmapped textures grainy on low resolution devices,
so make sure to follow the instructions described in
Reducing aliasing on downsampling.

- Set the stretch mode to canvas_items.
- Set the stretch aspect to expand. This allows for supporting multiple aspect ratios
and makes better use of tall smartphone displays (such as 18:9 or 19:9 aspect ratios).
- Configure Control nodes' anchors to snap to the correct corners using the Layout menu.
- For 3D games, consider exposing Resolution scaling in the game's options menu
to allow players to adjust the 3D rendering resolution separately from UI elements.
This is useful for performance tuning, especially on lower-end hardware.

Pixel art:

- Set the base window size to the viewport size you intend to use. Most pixel
art games use viewport sizes between 256×224 and 640×480. 640×360 is a good
baseline, as it scales to 1280×720, 1920×1080, 2560×1440, and 3840×2160 without
any black bars when using integer scaling. Higher viewport sizes will require
using higher resolution artwork, unless you intend to show more of the game
world at a given time.
- Set the stretch mode to viewport.
- Set the stretch aspect to keep to enforce a single aspect ratio (with
black bars). As an alternative, you can set the stretch aspect to expand to
support multiple aspect ratios.
- If using the expand stretch aspect, Configure Control nodes' anchors to
snap to the correct corners using the Layout menu.
- Set the stretch scale mode to integer. This prevents uneven pixel scaling
from occurring, which makes pixel art not display as intended.

Note

The viewport stretch mode provides low-resolution rendering that is then
stretched to the final window size. If you are OK with sprites being able to
move or rotate in "sub-pixel" positions or wish to have a high resolution 3D
viewport, you should use the canvas_items stretch mode instead of the viewport
stretch mode.

### Mobile game in landscape mode

Godot is configured to use landscape mode by default. This means you don't need
to change the display orientation project setting.

- Set the base window width to 1280 and window height to 720.
- Alternatively, if you're targeting high-end devices primarily, set the base
window width to 1920 and window height to 1080.
This allows you to provide higher resolution 2D assets, resulting in crisper
visuals at the cost of higher memory usage and file sizes. Many devices have
even higher resolution displays (1440p), but the difference with 1080p is
barely visible given the small size of smartphone displays. You'll also want
to increase GUI > Theme > Default Theme Scale to a value between 1.5
and 2.0 to ensure UI elements remain readable.

Note that this will make non-mipmapped textures grainy on low resolution devices,
so make sure to follow the instructions described in
Reducing aliasing on downsampling.
  - Note that this will make non-mipmapped textures grainy on low resolution devices,
so make sure to follow the instructions described in
Reducing aliasing on downsampling.

- Set the stretch mode to canvas_items.
- Set the stretch aspect to expand. This allows for supporting multiple aspect ratios
and makes better use of tall smartphone displays (such as 18:9 or 19:9 aspect ratios).
- Configure Control nodes' anchors to snap to the correct corners using the Layout menu.

Tip

To better support tablets and foldable phones (which frequently feature
displays with aspect ratios close to 4:3), consider using a base resolution
that has a 4:3 aspect ratio while following the rest of the instructions
here. For instance, you can set the base window width to 1280 and the
base window height to 960.

### Mobile game in portrait mode

- Set the base window width to 720 and window height to 1280.
- Alternatively, if you're targeting high-end devices primarily, set the base
window width to 1080 and window height to 1920.
This allows you to provide higher resolution 2D assets, resulting in crisper
visuals at the cost of higher memory usage and file sizes. Many devices have
even higher resolution displays (1440p), but the difference with 1080p is
barely visible given the small size of smartphone displays. You'll also want
to increase GUI > Theme > Default Theme Scale to a value between 1.5
and 2.0 to ensure UI elements remain readable.

Note that this will make non-mipmapped textures grainy on low resolution devices,
so make sure to follow the instructions described in
Reducing aliasing on downsampling.
  - Note that this will make non-mipmapped textures grainy on low resolution devices,
so make sure to follow the instructions described in
Reducing aliasing on downsampling.

- Set Display > Window > Handheld > Orientation to portrait.
- Set the stretch mode to canvas_items.
- Set the stretch aspect to expand. This allows for supporting multiple aspect ratios
and makes better use of tall smartphone displays (such as 18:9 or 19:9 aspect ratios).
- Configure Control nodes' anchors to snap to the correct corners using the Layout menu.

Tip

To better support tablets and foldable phones (which frequently feature
displays with aspect ratios close to 4:3), consider using a base resolution
that has a 3:4 aspect ratio while following the rest of the instructions
here. For instance, you can set the base window width to 960 and the
base window height to 1280.

### Non-game application

- Set the base window width and height to the smallest window size that you intend to target.
This is not required, but this ensures that you design your UI with small window sizes in mind.
- Keep the stretch mode to its default value, disabled.
- Keep the stretch aspect to its default value, keep
(its value won't be used since the stretch mode is disabled).
- You can define a minimum window size by setting get_window().min_size in a
script's _ready() function. This prevents the user from resizing the application
below a certain size, which could break the UI layout.
- Add a setting in the application's settings to change the root viewport's
stretch scale,
so that the UI can be made larger to account for hiDPI displays.
See also the section on hiDPI support below.

## hiDPI support

By default, Godot projects are considered DPI-aware by the operating system.
This is controlled by the Display > Window > DPI > Allow hiDPI project setting,
which should be left enabled whenever possible. Disabling DPI awareness can break
fullscreen behavior on Windows.

Since Godot projects are DPI-aware, they may appear at a very small window size
when launching on an hiDPI display (proportionally to the screen resolution).
For a game, the most common way to work around this issue is to make them
fullscreen by default. Alternatively, you could set the window size in an
autoload's _ready() function according to
the screen size.

To ensure 2D elements don't appear too small on hiDPI displays:

- For games, use the canvas_items or viewport stretch modes so that 2D
elements are automatically resized according to the current window size.
- For non-game applications, use the disabled stretch mode and set the
stretch scale to a value corresponding to the display scale factor in an
autoload's _ready() function.
The display scale factor is set in the operating system's settings and can be queried
using screen_get_scale. This
method is currently implemented on Android, iOS, Linux (Wayland only), macOS and Web.
On other platforms, you'll have to implement a method to guess the display
scale factor based on the screen resolution (with a setting to let the
user override this if needed). This is the approach currently used by the Godot editor.

The Allow hiDPI setting is only effective on Windows and macOS. It's ignored
on all other platforms.

Note

The Godot editor itself is always marked as DPI-aware. Running the project
from the editor will only be DPI-aware if Allow hiDPI is enabled in the
Project Settings.

## Font and image oversampling

Godot supports a process called oversampling, which refers to automatically
re-rendering textures from their original vector source when the viewport scale
factor changes. This ensures font and image textures remain crisp at any
resolution.

Font oversampling is enabled by default, but it can be disabled by unchecking
GUI > Fonts > Dynamic Fonts > Use Oversampling in the Project Settings.

Image oversampling is disabled by default, and can be enabled for specific
images in SVG format by changing their import type to DPITexture in
the Import dock. Other image formats do not support oversampling, as they store
bitmap data instead of vectors.

The editor automatically performs oversampling when zooming in the 2D editor,
which allows you to preview how oversampling will look at specific scale
factors. This can be disabled by unchecking View > Auto Resample CanvasItems
at the top of the 2D editor viewport.

Oversampling can also be applied according to the Node2D or Control's Scale
property. This scale-based oversampling behavior is disabled by default,
but it can be enabled by setting Oversampling with Scale in the inspector
to Enabled on the desired node. This is useful for nodes that may have
their scale changed at runtime, such as custom scale factors for certain UI
elements like crosshairs. However, keep in mind this can be demanding on the
CPU if the scale changes frequently, as the texture has to be re-rendered each time.

For best results, the node should use uniform scaling. Non-uniform scaling will
work, but may result in aliasing on the shorter axis as oversampling is always
applied uniformly.

Note

Control's offset_transform_enabled
property is taken into account by scale-based oversampling, but only if
offset_transform_visual_only is disabled.
When offset_transform_visual_only is enabled,
it does not affect the node's actual scale (as used for input coordinates),
but only its visual representation. Therefore, it is ignored by oversampling.

## Reducing aliasing on downsampling

If the game has a very high base resolution (e.g. 3840×2160), aliasing might
appear when downsampling to something considerably lower like 1280×720.

To resolve this, you can enable mipmaps on
all your 2D textures. However, enabling mipmaps will increase memory usage which
can be an issue on low-end mobile devices.

For SVG images, you can also change their import type to DPITexture in the Import dock
to benefit from automatic oversampling as described above. This avoids aliasing by re-rasterizing
the texture when the scale factor changes.

## Handling aspect ratios

Once scaling for different resolutions is accounted for, make sure that
your user interface also scales for different aspect ratios. This can be
done using anchors and/or containers.

## Field of view scaling

The 3D Camera node's Keep Aspect property defaults to the Keep Height
scaling mode (also called Hor+). This is usually the best value for desktop
games and mobile games in landscape mode, as widescreen displays will
automatically use a wider field of view.

However, if your 3D game is intended to be played in portrait mode, it may make
more sense to use Keep Width instead (also called Vert-). This way,
smartphones with an aspect ratio taller than 16:9 (e.g. 19:9) will use a
taller field of view, which is more logical here.

## Scaling 2D and 3D elements differently

To render 3D at a different resolution from 2D elements (such as the UI), use Godot's
resolution scaling functionality. This allows you to
control the resolution scale factor used for 3D without needing to use a separate Viewport
node. This can either be used to improve performance by rendering 3D at a lower resolution,
or improve quality via supersampling.
# Fixing jitter, stutter and input lag

## What is jitter, stutter and input lag?

Jitter and stutter are two different alterations to visible motion of
objects on screen that may affect a game, even when running at full speed. These
effects are mostly visible in games where the world moves at a constant speed in
a fixed direction, like runners or platformers.

Input lag is unrelated to jitter and stutter, but is sometimes discussed
alongside. Input lag refers to visible on-screen delay when performing actions
with the mouse, keyboard, controller or touchscreen. It can be related to game
code, engine code or external factors (such as hardware). Input lag is most
noticeable in games that use the mouse to aim, such as first-person games.
Input lag can't be completely eliminated, but it can be reduced in several ways.

## Distinguishing between jitter and stutter

A game running at a normal framerate without exhibiting any effect will appear smooth:

![../../_images/motion_normal.gif](../../_images/motion_normal.gif)

A game exhibiting jitter will shake constantly in a very subtle way:

![../../_images/motion_jitter.gif](../../_images/motion_jitter.gif)

Finally, a game exhibiting stutter will appear smooth, but appear to stop or
roll back a frame every few seconds:

![../../_images/motion_stutter.gif](../../_images/motion_stutter.gif)

## Jitter

There can be many causes of jitter. The most typical one happens when the game
physics frequency (usually 60 Hz) runs at a different resolution than the
monitor refresh rate. Check whether your monitor refresh rate is different from
60 Hz.

Sometimes, only some objects appear to jitter (character or background). This
happens when they are processed in different time sources (one is processed in
the physics step while another is processed in the idle step).

This cause of jitter can be alleviated by enabling
physics interpolation
in the Project Settings. Physics interpolation will smooth out physics updates by
interpolating the transforms of physics objects between physics frames.
This way, the visual representation of physics objects will always look
smooth no matter the framerate and physics tick rate.

Enabling physics interpolation has some caveats you should be aware of.
For example, care should be taken when teleporting objects so that they
don't visibly interpolate between the old position and new position
when it's not intended. See the
Physics Interpolation documentation for details.

Note

Enabling physics interpolation will increase input lag for behavior
that depends on the physics tick, such as player movement.
In most games, this is generally preferable to jitter, but consider this carefully
for games that operate on a fixed framerate (like fighting or rhythm games).
This increase in input lag can be compensated by increasing the physics
tick rate as described in the Input lag section.

## Stutter

Stutter may happen due to several different reasons. One reason is the game
not being able to keep full framerate performance due to a CPU or GPU bottleneck.
Solving this is game-specific and will require
optimization.

Another common reason for stuttering is shader compilation stutter. This occurs
when a shader needs to be compiled when a new material or particle effect is spawned
for the first time in a game. This kind of stuttering generally only happens on the first
playthrough, or after a graphics driver update when the shader cache is invalidated.

Since Godot 4.4, when using the Forward+ or Mobile renderers, the engine tries to
avoid shader compilation stutter using an ubershader approach.
For this approach to be most effective, care must be taken
when designing scenes and resources so that Godot can gather as much information as
possible when the scene/resource is loaded, as opposed as to when it's being drawn
for the first time. See Reducing stutter from shader (pipeline) compilations for more information.

However, when using the Compatibility renderer, it is not possible to use this
ubershader approach due to technical limitations in OpenGL. Therefore, to avoid
shader compilation stutter in the Compatibility renderer, you need to spawn every
mesh and visual effect in front of the camera for a single frame when the level is loading.
This will ensure the shader is compiled when the level is loaded, as opposed to
occurring during gameplay. This can be done behind solid 2D UI (such as a fullscreen
ColorRect node) so that it's not visible to the player.

Note

On platforms that support disabling V-Sync, stuttering can be made less
noticeable by disabling V-Sync in the project settings. This will however cause
tearing to appear, especially on monitors with low refresh rates. If your
monitor supports it, consider enabling variable refresh rate (G-Sync/FreeSync)
while leaving V-Sync enabled. This allows mitigating some forms of stuttering
without introducing tearing. However, it will not help with large stutters,
such as the ones caused by shader compilation stutter.

Forcing your graphics card to use the maximum performance profile can also help
reduce stuttering, at the cost of increased GPU power draw.

Additionally, stutter may be induced by the underlying operating system.
Here is some information regarding stutter on different OSes:

### Windows

Windows is known to cause stutter in windowed games. This mostly depends on the
hardware installed, drivers version and processes running in parallel (e.g.
having many browser tabs open may cause stutter in a running game). To avoid
this, Godot raises the game priority to "Above Normal". This helps considerably,
but may not completely eliminate stutter.

Eliminating this completely requires giving your game full privileges to become
"Time Critical", which is not advised. Some games may do it, but it is advised
to learn to live with this problem, as it is common for Windows games and most
users won't play games windowed (games that are played in a window, e.g. puzzle
games, will usually not exhibit this problem anyway).

For fullscreen, Windows gives special priority to the game so stutter is no
longer visible and very rare. This is how most games are played.

When using a mouse with a polling rate of 1,000 Hz or more, consider using a
fully up-to-date Windows 11 installation which comes with fixes related to high
CPU utilization with high polling rate mice. These fixes are not available in
Windows 10 and older versions.

Tip

Games should use the Exclusive Fullscreen window mode, as opposed to
Fullscreen which is designed to prevent Windows from automatically
treating the window as if it was exclusive fullscreen.

Fullscreen is meant to be used by GUI applications that want to use
per-pixel transparency without a risk of having it disabled by the OS. It
achieves this by leaving a 1-pixel line at the bottom of the screen. By
contrast, Exclusive Fullscreen uses the actual screen size and allows
Windows to reduce jitter and input lag for fullscreen games.

### Linux

Stutter may be visible on desktop Linux, but this is usually associated with
different video drivers and compositors. Some compositors may also trigger this
problem (e.g. KWin), so it is advised to try using a different one to rule it
out as the cause. Some window managers such as KWin and Xfwm allow you to
manually disable compositing, which can improve performance (at the cost of
tearing).

There is no workaround for driver or compositor stuttering, other than reporting
it as an issue to the driver or compositor developers. Stutter may be more
present when playing in windowed mode as opposed to fullscreen, even with
compositing disabled.

Feral GameMode [https://github.com/FeralInteractive/gamemode] can be used
to automatically apply optimizations (such as forcing the GPU performance profile)
when running specific processes.

### macOS

Generally, macOS is stutter-free, although recently some bugs were reported when
running on fullscreen (this is a macOS bug). If you have a machine exhibiting
this behavior, please let us know.

### Android

Generally, Android is stutter and jitter-free because the running activity gets
all the priority. That said, there may be problematic devices (older Kindle Fire
is known to be one). If you see this problem on Android, please let us know.

### iOS

iOS devices are generally stutter-free, but older devices running newer versions
of the operating system may exhibit problems. This is generally unavoidable.

## Input lag

### Project configuration

On platforms that support disabling V-Sync, input lag can be made less
noticeable by disabling V-Sync in the project settings. This will however cause
tearing to appear, especially on monitors with low refresh rates. It's suggested
to make V-Sync available as an option for players to toggle.

When using the Forward+ or Mobile rendering methods, another way to reduce
visual latency when V-Sync is enabled is to use double-buffered V-Sync instead
of the default triple-buffered V-Sync. Since Godot 4.3, this can be achieved by
reducing the Display > Window > V-Sync > Swapchain Image Count project
setting to 2.  The downside of using double buffering is that framerate will
be less stable if the display refresh rate can't be reached due to a CPU or GPU
bottleneck. For instance, on a 60 Hz display, if the framerate would normally
drop to 55 FPS during gameplay with triple buffering, it will have to drop down
to 30 FPS momentarily with double buffering (and then go back to 60 FPS when
possible). As a result, double-buffered V-Sync is only recommended if you can
consistently reach the display refresh rate on the target hardware.

Increasing the number of physics iterations per second can also reduce
physics-induced input latency. This is especially noticeable when using physics
interpolation (which improves smoothness but increases latency). To do so, set
Physics > Common > Physics Ticks Per Second to a value higher than the
default 60, or set Engine.physics_ticks_per_second at runtime in a
script. Values that are a multiple of the monitor refresh rate (typically
60) work best when physics interpolation is disabled, as they will avoid
jitter. This means values such as 120, 180 and 240 are good starting
points. As a bonus, higher physics FPSes make tunneling and physics instability
issues less likely to occur.

The downside of increasing physics FPS is that CPU usage will increase, which
can lead to performance bottlenecks in games that have heavy physics simulation
code. This can be alleviated by increasing physics FPS only in situations where
low latency is critical, or by letting players adjust physics FPS to match their
hardware. However, different physics FPS will lead to different outcomes in
physics simulation, even when delta is consistently used in your game logic.
This can give certain players an advantage over others. Therefore, allowing the
player to change the physics FPS themselves should be avoided for competitive
multiplayer games.

Lastly, you can disable input buffering on a per-rendered frame basis by calling
Input.set_use_accumulated_input(false) in a script. This will make it so the
_input() and _unhandled_input() functions in your scripts are called on
every input, rather than accumulating inputs and waiting for a frame to be
rendered. Disabling input accumulation will increase CPU usage, so it should be
done with caution.

Tip

On any Godot project, you can use the --disable-vsync
command line argument to forcibly disable V-Sync.
Since Godot 4.2, --max-fps  can also be used to set an FPS limit
(0 is unlimited). These arguments can be used at the same time.

### Hardware/OS-specific

If your monitor supports it, consider enabling variable refresh rate
(G-Sync/FreeSync) while leaving V-Sync enabled, then cap the framerate in the
project settings to a slightly lower value than your monitor's maximum refresh
rate as per this page [https://blurbusters.com/howto-low-lag-vsync-on/].
For example, on a 144 Hz monitor, you can set the project's framerate cap to
141. This may be counterintuitive at first, but capping the FPS below the
maximum refresh rate range ensures that the OS never has to wait for vertical
blanking to finish. This leads to similar input lag as V-Sync disabled with
the same framerate cap (usually less than 1 ms greater), but without any
tearing.

This can be done by changing the Application > Run > Max FPS project
setting or assigning Engine.max_fps at runtime in a script.

On some platforms, you can also opt into a low-latency mode in the graphics
driver options (such as the NVIDIA Control Panel on Windows). The Ultra
setting will give you the lowest possible latency, at the cost of slightly lower
average framerates. Forcing the GPU to use the maximum performance profile
can also further reduce input lag, at the cost of higher power consumption
(and resulting heat/fan noise).

Finally, make sure your monitor is running at its highest possible refresh rate
in the OS' display settings.

Also, ensure that your mouse is configured to use its highest polling rate
(typically 1,000 Hz for gaming mice, sometimes more). High USB polling rates can
however result in high CPU usage, so 500 Hz may be a safer bet on low-end CPUs.
If your mouse offers multiple DPI settings, consider also
using the highest possible setting and reducing in-game sensitivity to reduce mouse latency [https://www.youtube.com/watch?v=6AoRfv9W110].

On Linux when using X11, disabling compositing in window managers that allow it
(such as KWin or Xfwm) can reduce input lag significantly.

## Reporting jitter, stutter or input lag problems

If you are reporting a stutter or jitter problem (opening an issue) not caused
by any of the above reasons, please specify very clearly all the information
possible about device, operating system, driver versions, etc. This may help to
better troubleshoot it.

If you are reporting input lag problems, please include a capture made with a
high speed camera (such as your phone's slow motion video mode). The capture
must have both the screen and the input device visible so that the number of
frames between an input and the on-screen result can be counted. Also, make
sure to mention your monitor's refresh rate and your input device's polling rate
(especially for mice).

Also, make sure to use the correct term (jitter, stutter, input lag) based on the
exhibited behavior. This will help understand your issue much faster. Provide a
project that can be used to reproduce the issue, and if possible, include a
screen capture demonstrating the bug.
# The Compositor

The compositor is a new feature in Godot 4 that allows control over
the rendering pipeline when rendering the contents of a Viewport.

It can be configured on a WorldEnvironment
node where it applies to all Viewports, or it can be configured on
a Camera3D and apply only to
the Viewport using that camera.

The Compositor resource is used to configure
the compositor. To get started, create a new compositor on the appropriate node:

![../../_images/new_compositor.png](../../_images/new_compositor.png)

Note

The compositor is currently a feature that is only supported by
the Mobile and Forward+ renderers.

## Compositor effects

Compositor effects allow you to insert additional logic into the rendering
pipeline at various stages. This is an advanced feature that requires
a high level of understanding of the rendering pipeline to use to
its best advantage.

As the core logic of the compositor effect is called from the rendering
pipeline it is important to note that this logic will thus run within
the thread on which rendering takes place.
Care needs to be taken to ensure we don't run into threading issues.

To illustrate how to use compositor effects we'll create a simple
post processing effect that allows you to write your own shader code
and apply this full screen through a compute shader.
You can find the finished demo project here [https://github.com/godotengine/godot-demo-projects/tree/master/compute/post_shader].

We start by creating a new script called post_process_shader.gd.
We'll make this a tool script so we can see the compositor effect work in the editor.
We need to extend our node from CompositorEffect.
We must also give our script a class name.

post_process_shader.gd
```gdscript
@tool
extends CompositorEffect
class_name PostProcessShader
```

Next we're going to define a constant for our shader template code.
This is the boilerplate code that makes our compute shader work.

```gdscript
const template_shader: String = """
#version 450
// Invocations in the (x, y, z) dimension
layout(local_size_x = 8, local_size_y = 8, local_size_z = 1) in;
layout(rgba16f, set = 0, binding = 0) uniform image2D color_image;
// Our push constant
layout(push_constant, std430) uniform Params {
    vec2 raster_size;
    vec2 reserved;
} params;
// The code we want to execute in each invocation
void main() {
    ivec2 uv = ivec2(gl_GlobalInvocationID.xy);
    ivec2 size = ivec2(params.raster_size);
    if (uv.x >= size.x || uv.y >= size.y) {
        return;
    }
    vec4 color = imageLoad(color_image, uv);
    #COMPUTE_CODE
    imageStore(color_image, uv, color);
}
"""
```

For more information on how compute shaders work,
please check Using compute shaders.

The important bit here is that for every pixel on our screen,
our main function is executed and inside of this we load
the current color value of our pixel, execute our user code,
and write our modified color back to our color image.

#COMPUTE_CODE gets replaced by our user code.

In order to set our user code, we need an export variable.
We'll also define a few script variables we'll be using:

```gdscript
@export_multiline var shader_code: String = "":
    set(value):
        mutex.lock()
        shader_code = value
        shader_is_dirty = true
        mutex.unlock()
var rd: RenderingDevice
var shader: RID
var pipeline: RID
var mutex: Mutex = Mutex.new()
var shader_is_dirty: bool = true
```

Note the use of a Mutex in our code.
Most of our implementation gets called from the rendering engine
and thus runs within our rendering thread.

We need to ensure that we set our new shader code, and mark our
shader code as dirty, without our render thread accessing this
data at the same time.

Next we initialize our effect.

```gdscript
# Called when this resource is constructed.
func _init():
    effect_callback_type = EFFECT_CALLBACK_TYPE_POST_TRANSPARENT
    rd = RenderingServer.get_rendering_device()
```

The main thing here is setting our effect_callback_type which tells
the rendering engine at what stage of the render pipeline to call our code.

Note

Currently we only have access to the stages of the 3D rendering pipeline!

We also get a reference to our rendering device, which will come in very handy.

We also need to clean up after ourselves, for this we react to the
NOTIFICATION_PREDELETE notification:

```gdscript
# System notifications, we want to react on the notification that
# alerts us we are about to be destroyed.
func _notification(what):
    if what == NOTIFICATION_PREDELETE:
        if shader.is_valid():
            # Freeing our shader will also free any dependents such as the pipeline!
            rd.free_rid(shader)
```

Note that we do not use our mutex here even though we create our shader inside
of our render thread.
The methods on our rendering server are thread safe and free_rid will
be postponed cleaning up the shader until after any frames currently being
rendered are finished.

Also note that we are not freeing our pipeline. The rendering device does
dependency tracking and as the pipeline is dependent on the shader, it will
be automatically freed when the shader is destructed.

From this point onwards our code will run on the rendering thread.

Our next step is a helper function that will recompile the shader if the user
code was changed.

```gdscript
# Check if our shader has changed and needs to be recompiled.
func _check_shader() -> bool:
    if not rd:
        return false
    var new_shader_code: String = ""
    # Check if our shader is dirty.
    mutex.lock()
    if shader_is_dirty:
        new_shader_code = shader_code
        shader_is_dirty = false
    mutex.unlock()
    # We don't have a (new) shader?
    if new_shader_code.is_empty():
        return pipeline.is_valid()
    # Apply template.
    new_shader_code = template_shader.replace("#COMPUTE_CODE", new_shader_code);
    # Out with the old.
    if shader.is_valid():
        rd.free_rid(shader)
        shader = RID()
        pipeline = RID()
    # In with the new.
    var shader_source: RDShaderSource = RDShaderSource.new()
    shader_source.language = RenderingDevice.SHADER_LANGUAGE_GLSL
    shader_source.source_compute = new_shader_code
    var shader_spirv: RDShaderSPIRV = rd.shader_compile_spirv_from_source(shader_source)
    if shader_spirv.compile_error_compute != "":
        push_error(shader_spirv.compile_error_compute)
        push_error("In: " + new_shader_code)
        return false
    shader = rd.shader_create_from_spirv(shader_spirv)
    if not shader.is_valid():
        return false
    pipeline = rd.compute_pipeline_create(shader)
    return pipeline.is_valid()
```

At the top of this method we again use our mutex to protect accessing our
user shader code and our is dirty flag.
We make a local copy of the user shader code if our user shader code is dirty.

If we don't have a new code fragment, we return true if we already have a
valid pipeline.

If we do have a new code fragment we embed it in our template code and then
compile it.

Warning

The code shown here compiles our new code in runtime.
This is great for prototyping as we can immediately see the effect
of the changed shader.

This prevents precompiling and caching this shader which may be an issues
on some platforms such as consoles.
Note that the demo project comes with an alternative example where
a glsl file contains the entire compute shader and this is used.
Godot is able to precompile and cache the shader with this approach.

Finally we need to implement our effect callback, the rendering engine will call
this at the right stage of rendering.

```gdscript
# Called by the rendering thread every frame.
func _render_callback(p_effect_callback_type, p_render_data):
    if rd and p_effect_callback_type == EFFECT_CALLBACK_TYPE_POST_TRANSPARENT and _check_shader():
        # Get our render scene buffers object, this gives us access to our render buffers.
        # Note that implementation differs per renderer hence the need for the cast.
        var render_scene_buffers: RenderSceneBuffersRD = p_render_data.get_render_scene_buffers()
        if render_scene_buffers:
            # Get our render size, this is the 3D render resolution!
            var size = render_scene_buffers.get_internal_size()
            if size.x == 0 and size.y == 0:
                return
            # We can use a compute shader here.
            var x_groups = (size.x - 1) / 8 + 1
            var y_groups = (size.y - 1) / 8 + 1
            var z_groups = 1
            # Push constant.
            var push_constant: PackedFloat32Array = PackedFloat32Array()
            push_constant.push_back(size.x)
            push_constant.push_back(size.y)
            push_constant.push_back(0.0)
            push_constant.push_back(0.0)
            # Loop through views just in case we're doing stereo rendering. No extra cost if this is mono.
            var view_count = render_scene_buffers.get_view_count()
            for view in range(view_count):
                # Get the RID for our color image, we will be reading from and writing to it.
                var input_image = render_scene_buffers.get_color_layer(view)
                # Create a uniform set.
                # This will be cached; the cache will be cleared if our viewport's configuration is changed.
                var uniform: RDUniform = RDUniform.new()
                uniform.uniform_type = RenderingDevice.UNIFORM_TYPE_IMAGE
                uniform.binding = 0
                uniform.add_id(input_image)
                var uniform_set = UniformSetCacheRD.get_cache(shader, 0, [ uniform ])
                # Run our compute shader.
                var compute_list:= rd.compute_list_begin()
                rd.compute_list_bind_compute_pipeline(compute_list, pipeline)
                rd.compute_list_bind_uniform_set(compute_list, uniform_set, 0)
                rd.compute_list_set_push_constant(compute_list, push_constant.to_byte_array(), push_constant.size() * 4)
                rd.compute_list_dispatch(compute_list, x_groups, y_groups, z_groups)
                rd.compute_list_end()
```

At the start of this method we check if we have a rendering device,
if our callback type is the correct one, and check if we have our shader.

Note

The check for the effect type is only a safety mechanism.
We've set this in our _init function, however it is possible
for the user to change this in the UI.

Our p_render_data parameter gives us access to an object that holds
data specific to the frame we're currently rendering. We're currently only
interested in our render scene buffers, which provide us access to all the
internal buffers used by the rendering engine.
Note that we cast this to RenderSceneBuffersRD
to expose the full API to this data.

Next we obtain our internal size which is the resolution of our 3D render
buffers before they are upscaled (if applicable), upscaling happens after our
post processes have run.

From our internal size we calculate our group size, see our local size in our
template shader.

We also populate our push constant so our shader knows our size.
Godot does not support structs here yet so we use a
PackedFloat32Array to store this data into. Note that we have
to pad this array with a 16 byte alignment. In other words, the
length of our array needs to be a multiple of 4.

Now we loop through our views, this is in case we're using multiview rendering
which is applicable for stereo rendering (XR). In most cases we will only have
one view.

Note

There is no performance benefit to use multiview for post processing
here, handling the views separately like this will still enable the GPU
to use parallelism if beneficial.

Next we obtain the color buffer for this view. This is the buffer into which
our 3D scene has been rendered.

We then prepare a uniform set so we can communicate the color buffer to our
shader.

Note the use of our UniformSetCacheRD cache
which ensures we can check for our uniform set each frame.
As our color buffer can change from frame to frame and our uniform cache
will automatically clean up uniform sets when buffers are freed, this is
the safe way to ensure we do not leak memory or use an outdated set.

Finally we build our compute list by binding our pipeline,
binding our uniform set, pushing our push constant data,
and calling dispatch for our groups.

With our compositor effect completed, we now need to add it to our compositor.

On our compositor we expand the compositor effects property
and press Add Element.

Now we can add our compositor effect:

![../../_images/add_compositor_effect.png](../../_images/add_compositor_effect.png)

After selecting our PostProcessShader we need to set our user shader code:

```glsl
float gray = color.r * 0.2125 + color.g * 0.7154 + color.b * 0.0721;
color.rgb = vec3(gray);
```

With that all done, our output is in grayscale.

![../../_images/post_process_shader.png](../../_images/post_process_shader.png)

Note

For a more advanced example of post effects, check out the
Radial blur based sky rays [https://github.com/BastiaanOlij/RERadialSunRays]
example project created by Bastiaan Olij.
# Using DrawableTextures

DrawableTextures are a type of Texture2D with additional functions for modifying
the texture via the GPU. This can be used for procedural texturing, real-time effects,
and much more.

## Basic rectangle blitting

The most basic operation on a drawable texture is
blit_rect().
Blitting (copying) the whole of one texture into the given rectangle on the DrawableTexture.

```gdscript
texture.blit_rect(Rect2(20, 50, 60, 60), preload("res://circle.svg"))
texture.blit_rect(Rect2(20, 50, 60, 60), preload("res://circle.svg"), Color.WHITE, 0)
```

The code above blits the circle texture into the rectangle (20, 50, 60, 60)
on the DrawableTexture. (20, 50) is the top left corner of the rectangle
being drawn to, and (60, 60) is its size. If you wanted to draw over the
whole texture, simply match the rect parameter to the DrawableTexture's
size.

The third parameter in blit_rect() is an optional parameter, modulate.
This is a color that the output is multiplied by (in the default behavior). This
can be used to recolor, or even mask the drawn output of blit_rect(). For
example, using a modulate of Color(0, 0, 1, 0) will only draw to and update
the blue values of each pixel on the DrawableTexture.

blit_rect()'s fourth parameter, mipmap, can specify a mipmap level to
draw to. You only need to use this if you want fine control over each mipmap
layer. Keep in mind, you do not need to adjust the rectangle size; it is
converted to a portion of the texture's whole size. If you just want to update
all the mipmap layers, you should draw to the texture, then call
generate_mipmaps() on it.

## Blend modes and texture blit shaders

The drawing process for blit_rect() and DrawableTextures is governed by a
texture blit shader. Even when the user does
not supply one, the engine has a default texture blit shader it uses.

```glsl
// Default texture blit shader.
shader_type texture_blit;
render_mode blend_mix;
uniform sampler2D source_texture0 : hint_blit_source0;
uniform sampler2D source_texture1 : hint_blit_source1;
uniform sampler2D source_texture2 : hint_blit_source2;
uniform sampler2D source_texture3 : hint_blit_source3;
void blit() {
    // Copies from each whole source texture to a rect on each output texture.
    COLOR0 = texture(source_texture0, UV) * MODULATE;
    COLOR1 = texture(source_texture1, UV) * MODULATE;
    COLOR2 = texture(source_texture2, UV) * MODULATE;
    COLOR3 = texture(source_texture3, UV) * MODULATE;
}
```

The blend mode specified in render_mode defines how the output color value
is blended with the current color of the pixel on the DrawableTexture. The
engine defaults to blend_mix if no blend mode is specified in
render_mode. Texture blit shaders also support blend_add (additive),
blend_sub (subtractive), blend_mul (multiply), and blend_disabled
(alpha does not act as transparency and is written as-is).
The premultiplied alpha blend mode is not supported here.

It is also possible to use a different blend mode than the one specified in the shader.
To do so, you can instantiate and pass in a new BlitMaterial
in the script.

```gdscript
var blit_material = BlitMaterial.new()
blit_material.blend_mode = BlitMaterial.BLEND_MODE_DISABLED
texture.blit_rect(Rect2(0, 0, 200, 200), load("res://icon.svg"), Color.WHITE, 0, blit_material)
```

If you want more complex behavior, you can write your own texture blit shader.
Create a new shader with the texture_blit shader type, write your shader
code, and load it into a material to pass to the function.

Note

The material is passed as a function parameter, rather than bound to the
resource. This makes it easier to perform multiple types of draws to the
same texture.

## Using multiple blits in a single texture

DrawableTextures also have a blit_rect_multi()
method, which allows for up to 4 inputs and outputs in the same step.

```gdscript
texture.blit_rect_multi(
        Rect2(0, 0, 200, 200),
        [preload("res://icon.svg"), preload("res://circle.svg")],
        [other_drawable_texture]
    )
```

The default behavior of this is to just match each input and output in order.
For example, this can be useful for drawing to an albedo, normal, and height
texture simultaneously.

Of course, this behavior can also be customized via the texture blit shader.
In the shader, the extra outputs are written to via COLOR1, COLOR2,
and COLOR3 (with COLOR0 being the primary output). The extra inputs
can be read as uniforms with hint_blit_source1, hint_blit_source2,
and hint_blit_source3.

## Example 1: Simple painting

One of the most intuitive uses for DrawableTextures is for, well, drawing!
For this example, we're going to start a new project, and create
a new UI scene with a Control node at its root.

Next, you'll need to create a TextureRect node, which is going to
be our user's canvas. Size it appropriately for your screen, and then attach a
new script to it. The start of this script should initialize the TextureRect's
texture to a new DrawableTexture.

```gdscript
extends TextureRect
func _ready():
    texture = DrawableTexture2D.new()
    # Be careful; if the dimensions of the node are not equal to the size set here,
    # our draw call later will seem to happen at the wrong spot.
    texture.setup(500, 500, DrawableTexture2D.DRAWABLE_FORMAT_RGBA8, false)
```

Next, we need the TextureRect to respond to the player clicking and dragging as
if they are painting. To do this, we can override the _on_gui_input() method
from the TextureRect in our script, and parse InputMouseButton and
InputMouseMotion events:

```gdscript
var drawing = false
func _on_gui_input(event):
    if event is InputEventMouseButton:
        # Mouse click/unclick - start/stop drawing.
        drawing = not drawing
    if event is InputEventMouseMotion and drawing:
        # Calculate rect to center our drawn rectangle on mouse position
        # instead of mouse at top left.
        var rect = Rect2(event.position.x - 10, event.position.y - 10, 20, 20)
        texture.blit_rect(rect, null)
```

This should now draw black squares as you click and drag around the TextureRect.
For more natural drawing, we probably want to be drawing a circle shape, and
actually coloring it.

We can adjust what's being drawn by using a Texture to copy from, and the
modulate parameter. We will use this plain white circle texture,
which we load as the texture parameter in blit_rect(),
and use a red color as the modulate parameter.

```gdscript
if event is InputEventMouseMotion and drawing:
    # Calculate rect to center our drawn rectangle on mouse position
    # instead of mouse at top left.
    var rect = Rect2(event.position.x - 10, event.position.y - 10, 20, 20)
    texture.blit_rect(rect, preload("res://circle.svg"), Color.RED)
```

The drawing now looks much more natural and colorful. To further customize this,
you could connect a ColorPickerButton node to the script to store
the user's color choice for the modulate parameter of blit_rect(). You
could also store a brush size variable, give the user a way to adjust it, and
incorporate it into the rectangle calculation so the user can draw larger or
smaller strokes.

```gdscript
var drawing = false
var my_color = Color.RED
var my_size = 20.0
func _on_gui_input(event):
    if event is InputEventMouseButton:
        # Mouse click/unclick - start/stop drawing.
        drawing = not drawing
    if event is InputEventMouseMotion and drawing:
        # Calculate rect to center our drawn rectangle on mouse position
        # instead of mouse at top left.
        var rect = Rect2(event.position.x - my_size / 2, event.position.y - my_size / 2, my_size, my_size)
        texture.blit_rect(rect, preload("res://circle.svg"), my_color)
func _on_color_picker_button_color_changed(color):
    my_color = color
func _on_h_slider_value_changed(value):
    my_size = value
```
# HDR output

HDR output is a feature that enables presentation of High Dynamic Range (HDR) visuals on
HDR-capable screens. HDR output is not to be confused with the internal HDR rendering that is
used by Godot for both Standard Dynamic Range (SDR) output and HDR output modes.

HDR output is supported on iOS, Linux (Wayland), macOS, visionOS, and Windows. It is not supported
on Android, Linux (X11), or web.

Note

Both Windows 10 and 11 support HDR output, but only Windows 11
provides an app that can be used to configure the screen’s maximum
luminance that is used by the Godot editor.

On Linux, GNOME versions prior to 50 have a bug that prevents HDR output from working
on Wayland. If you are using an older version of GNOME, you will need to
upgrade to version 50 or later to use HDR output on Wayland.

## Enabling HDR output in your project

You can enable HDR output in any new or existing project using these steps:

1. Ensure no Environment resources use SDR-only features:

- Tonemap Mode: Filmic or ACES
- Glow Blend Mode: Soft Light
- Adjustments: Color Correction

1. Configure the Renderer
project setting to mobile or forward_plus.
2. Configure the Rendering Device Driver
advanced project setting to metal for iOS and d3d12 for Windows.
3. Configure the Display Server Driver.linuxbsd
advanced project setting to wayland and enable the Prefer Wayland
editor setting.
4. Turn on the HDR 2D project
setting and enable use_hdr_2d for all
SubViewports and Windows that should support
HDR output.
5. Turn on the Request HDR Output
project setting and enable hdr_output_requested
for all other Windows that should support HDR output.
6. [Optional] Provide in-game HDR settings by copying the example from the
HDR output demo project [https://github.com/godotengine/godot-demo-projects/tree/master/misc/hdr_output]
to your project.

Note

Some of these settings may already be configured correctly for HDR output in your project. For
example, the Windows Rendering Device Driver is set to d3d12 in projects created in Godot
4.6 onwards, but will need to be changed if the project was created with an older version of
Godot.

## Using HDR output in Godot

Try out the HDR output demo project [https://github.com/godotengine/godot-demo-projects/tree/master/misc/hdr_output]
as a first step to using HDR output in Godot. This demo contains examples of the concepts
described on this page and will help you ensure that your development environment is correctly
configured for HDR output.

### HDR output in the Godot editor

The Godot editor will use HDR output for its main window when the Request HDR Output
project setting has been
enabled. You can tell if your game is running in SDR or HDR output mode based on the text on the
right side of game view toolbar: Your game is running in HDR mode when the text "HDR" appears next
to the window size.

![../../_images/rendering_hdr_output_game_view.png](../../_images/rendering_hdr_output_game_view.png)

The number in parentheses next to the "HDR" text is the current output max linear value
which is described in the following sections. You can toggle the game's
Window.hdr_output_requested property in the game
window options menu:

![../../_images/rendering_hdr_output_game_window_options.png](../../_images/rendering_hdr_output_game_window_options.png)

## HDR output fundamentals

Godot uses the Extended Dynamic Range (EDR) [https://developer.apple.com/videos/play/wwdc2021/10161/]
paradigm for HDR output. While SDR
output allows color component values between 0.0 and 1.0 to be displayed, HDR output
allows values higher than 1.0. The maximum value that can be displayed is provided by
Window.get_output_max_linear_value() and
this method is valid when using SDR or HDR.

![../../_images/rendering_hdr_output_fundamentals.png](../../_images/rendering_hdr_output_fundamentals.png)

Note

These graphs are presented as SDR images that do not contain any HDR color. To compensate for
this limitation, the grayscale bars along each axis have a glow effect applied to represent
values that are outside of the SDR range. The "output max value" in this graph represents the
maximum linear color component value returned by
Window.get_output_max_linear_value().

## Designing for HDR output

There are two primary approaches to make the most of HDR output: using the
output max linear value and using
tonemapping.

While both approaches can be used in the same project, tonemapping should be used to produce HDR
output from a Viewport that uses lighting that exceeds the capabilities of an
SDR screen, indirect lighting, global illumination, emissive materials, post-processing effects, or
any other techniques that make use of the colors values in the scene.

The output max linear value should only be
used to present colors directly to the screen without tonemapping and without influencing lighting,
post-processing effects, or surrounding color. This makes the
output max linear value well suited for
CanvasItems or unshaded materials in a scene that has no lighting or basic
lighting that otherwise does not exceed the capabilities of an SDR screen.

The Viewport.own_world_3d property can be used to
separate which Viewports are affected by tonemapping and other
WorldEnvironment effects.

### Using output max linear value

In a traditional SDR-only game, the brightest presentation of a color is limited by either the
red, green, or blue component of the color reaching a maximum of 1.0. When using a modern HDR
screen this limitation no longer applies and color components above 1.0 can be accurately
presented. Godot provides the maximum color component value that can be presented by the screen
through the output max linear value. This
value can be used in both SDR and HDR, which makes it easy to build your game for both output
modes without needing to change behavior based on whether or not HDR output is enabled.

The output max linear value may change
often as the player adjusts their device brightness, enables or disables HDR output on their
device, or moves the game window between screens, so it's important to retrieve this value every
frame or use the output max linear value changed
signal. The value will always equal 1.0 in SDR mode and may also equal 1.0 when HDR output
is enabled and the player has adjusted their screen to its maximum brightness.

It is best to use this output max linear value
with "highlights" and special effects that
are either brief or involve a small portion of the screen; if the majority of the screen is
presented at this maximum brightness for more than a short time, it will cause the game to appear
uncomfortably bright, as if the game is ignoring the device brightness setting. You may also find
that some effects look best when limited to a maximum linear value that is greater than 1.0,
but less than the output max linear value.
You can read more about how it is sometimes desirable to limit the maximum HDR value in the
HDR and User Interfaces [https://android-developers.googleblog.com/2025/09/hdr-and-user-interfaces.html]
post of the Android Developers Blog.

Transforming a color to be the brightest the screen can present can be done with a script. When
working with CanvasItem, it may be convenient to apply the resulting modified color
to the modulate or
self_modulate property with the base color of the
CanvasItem set to white. The following script
demonstrates this:

```
extends CanvasItem
# Set this to your desired color when the CanvasItem's base color is white.
@export var sdr_self_modulate: Color = Color.WHITE
# Set this to -1.0 to disable limiting the maximum color value.
@export_range(0, 20, 0.1, "or_less", "or_greater") var max_linear_value_limit: float = -1.0
func _enter_tree() -> void:
        var window: Window = get_window()
        window.output_max_linear_value_changed.connect(_on_output_max_linear_value_changed)
        _on_output_max_linear_value_changed(window.get_output_max_linear_value())
func _exit_tree() -> void:
        get_window().output_max_linear_value_changed.disconnect(_on_output_max_linear_value_changed)
func _on_output_max_linear_value_changed(output_max_linear_value: float) -> void:
        # Adjust the brightness of color to be the brightest possible, regardless
        # of SDR or HDR output, but no brighter than max_linear_value_limit.
        if max_linear_value_limit >= 0.0:
                output_max_linear_value = minf(output_max_linear_value, max_linear_value_limit)
        self_modulate = normalize_color(sdr_self_modulate, output_max_linear_value)
func normalize_color(srgb_color, output_max_linear_value = 1.0):
        # Color must be linear-encoded to use math operations.
        var linear_color = srgb_color.srgb_to_linear()
        var max_rgb_value = maxf(linear_color.r, maxf(linear_color.g, linear_color.b))
        var brightness_scale = output_max_linear_value / max_rgb_value
        linear_color *= brightness_scale
        # Undo changes to the alpha channel, which should not be modified.
        linear_color.a = srgb_color.a
        # Convert back to nonlinear sRGB encoding, which is required for Color in
        # Godot unless stated otherwise.
        return linear_color.linear_to_srgb()
```

The HDR output demo project [https://github.com/godotengine/godot-demo-projects/tree/master/misc/hdr_output]
includes more advanced versions of this script and examples of how this approach can be used in your project.

### Using Tonemapping

To produce HDR output without using the output max linear value
your scenes will need color values
that exceed what an SDR screen can present, so it is important to use a tonemapper like
Reinhard or
AgX to handle display of these bright scene
values on both SDR and HDR screens.

Tonemapping and HDR

The primary role of a tonemapper is to reduce the dynamic range of a natural scene with a very
high dynamic range of brightness to a smaller dynamic range that can be presented on a screen.
Tonemappers in Godot use the output max linear value
to determine the output range that the screen is capable of presenting. For example, with the
Reinhard tonemapper in Godot, linear
scene values in the range of 0.0 to tonemap white
are mapped to an output range of 0.0 to
output max linear value.

![../../_images/rendering_hdr_output_sdr_tonemap.png](../../_images/rendering_hdr_output_sdr_tonemap.png)

With this approach, you can adjust tonemap white
to be sure that any linear scene value below tonemap white
will be shown without clipping. This ensures that details are not lost when presenting the image
on a screen with a lower dynamic range than the original scene.

![../../_images/rendering_hdr_output_tonemap_white.jpg](../../_images/rendering_hdr_output_tonemap_white.jpg)

While this behavior is perfectly stable in SDR, where the output max linear value
is fixed at 1.0, this behavior is dynamic with HDR based on the capabilities of the screen:

![../../_images/rendering_hdr_output_hdr_tonemap.png](../../_images/rendering_hdr_output_hdr_tonemap.png)

As shown in the graphs above, the
Reinhard tonemapper will behave the same
as the Linear tonemapper when
output max linear value is equal to or higher than
tonemap white. This allows for accurate color
reproduction on HDR screens that are capable of reproducing the original brighter scene values.
When output max linear value has increased
to be higher than tonemap white, tonemap white
will be adjusted to match this output max linear value.

The AgX tonemapper behaves similar to
Reinhard in this way, but its
tonemap white is always multiplied by
output max linear value. The
Linear tonemapper applies no tonemapping at
all; its tonemap white equals
output max linear value in all scenarios. The
Filmic and
ACES tonemappers ignore
output max linear value entirely and always produce an
image in the SDR range.

### Why not mix output max linear value with other techniques?

Tonemapping, indirect lighting, global illumination, and post-processing effects all depend on
stable scene color values to produce consistent and predictable results in both SDR and HDR modes.
If a developer uses these types of techniques with a scene that has color values that change based
on output max linear value, the results will
no longer be similar for screens with different capabilities.

For example, the strength of the glow effect
is directly influenced by the brightness of the scene. If the scene brightness changes based on
output max linear value, then the glow
strength will change as well: a larger
output max linear value will produce a
stronger glow effect, which is generally an undesirable behavior.

## Absolute luminance values

When using HDR output, output max linear value
is calculated based on the reference white luminance and the maximum luminance of the screen.

### Reference white luminance

The reference white luminance, or reference luminance for short, represents the brightest possible
SDR white value. When a user changes the brightness setting of the device that is producing the
video signal, such as a desktop computer, laptop, or smartphone, they are simply adjusting their
reference luminance. On a smartphone this change may happen automatically via the smartphone's
automatic screen brightness feature and also happens when the user manually adjusts their screen
brightness. On desktop or laptop computers, there are different ways to adjust this reference
luminance depending on the operating system.

This value is typically around 100 to 300 nits and is always represented by an
output max linear value of exactly 1.0.
This value may also be referred to as "paper white" or the "SDR white level".

Note

When using an external screen on Windows, the SDR content brightness HDR display setting
directly controls the reference luminance value and is the primary way to adjust the brightness
of the Windows desktop and Godot. When using a built-in HDR screen on Windows, changing HDR
content brightness also directly controls the reference luminance, but has no effect on the
brightness of the Windows desktop or Godot because a separate brightness implementation negates
any effect of changes to the reference luminance.

### Maximum luminance

The maximum luminance is a property of an HDR screen. This value may be anywhere from 250 to 2,000
nits or beyond. It is common for external screens to report a maximum luminance value that is higher
than the physical capabilities of the screen that results in visible tonemapping applied by the screen.
Some desktop or laptop operating systems provide a way to calibrate the maximum luminance value that
is used for each external screen.

Note

When using a built-in screen on Windows, the reported maximum luminance will change as the user
adjusts their laptop screen brightness while the reported reference luminance remains constant.
This behavior is opposite from using an external display on Windows and adjusting the SDR content
brightness HDR display setting and also opposite of other platforms.

### Output max linear value in practice

When in HDR mode, the output max linear value
will increase as the user decreases their
reference luminance because more HDR headroom becomes available. Similarly, as the user increases
their reference luminance, they will have less HDR headroom available and
output max linear value will decrease. In some cases when using
HDR mode with the highest reference luminance,
output max linear value will equal 1.0, matching SDR behavior,
because no HDR headroom is available.

## Not all screens are equal

SDR standards were designed to match the capabilities of existing screens that were commonly used
around the world. HDR standards have been intentionally written with the opposite approach: they
are designed to utilize the capabilities of an ideal screen that is not yet widely available.

In practice, this means that common HDR screens may perform their own internal tonemapping, gamut
mapping, or dynamic tonemapping (DTM) to support content that extends to a wider gamut and
luminance range than what the physical hardware can achieve. Some screens are not capable of
presenting very bright color values that fill more than a small (1% to 10%) portion of the
screen and will dim the entire image or part of the image temporarily when this happens. These
features may produce colors that are not representative of other screens so it's best to disable
them, if possible, when developing your HDR game. You may be able to disable some or all of these
features by enabling the HGiG mode on your screen or setting the screen's mode to "clip" and/or
"stable". Some HDR screens may present dark or saturated colors differently than others; this
difference in appearance is often the result of the screen technologies.
# Scripting

This section covers programming languages and core features to code your games
in Godot.

Here, you will find information that is not already covered in more specific
sections. For instance, to learn about inputs, we recommend you to read
Inputs.

## Programming languages

The sections below each focus on a given programming language.

- GDScript
- C#/.NET
- C++ (godot-cpp)
- Other languages

## Core features

Some features are specific to the engine and are available in all supported
languages. Whether you code in GDScript, C#, or another language, the pages
below will help you make the most of Godot.

- How to read the Godot API
- Debug
- Idle and Physics Processing
- Groups
- Nodes and scene instances
- Overridable functions
- Cross-language scripting
- Creating script templates
- Evaluating expressions
- Change scenes manually
- Instancing with signals
- Pausing games and process mode
- File system
- Resources
- Singletons (Autoload)
- Using SceneTree
- Scene Unique Nodes
- Logging
