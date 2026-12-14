# Upgrading from Godot 3 to Godot 4

## Should I upgrade to Godot 4?

Before beginning the upgrade process, it's worth thinking about the advantages
and disadvantages that upgrading would bring to your project.

### Advantages of upgrading

Along with the
new features present in 4.0 [https://godotengine.org/article/godot-4-0-sets-sail],
upgrading gives the following advantages:

- Many bugs are fixed in 4.0, but cannot be resolved in 3.x for various reasons
(such as graphics API differences or backwards compatibility).
- 4.x will enjoy a longer support period. Godot 3.x
will continue to be supported for some time after 4.0 is released, but it will
eventually stop receiving support.

See Documentation changelog for a list of pages documenting new features in
Godot 4.0, and List of features for a list of all features in Godot.

### Disadvantages of upgrading

If you don't need any features present in Godot 4.x, you may want to stay on
Godot 3.x for the following reasons:

- Godot 4's baseline hardware requirements (such as memory usage) are slightly
higher, both for the editor and exported projects. This was required for the
implementation of some core optimizations.
- Since Godot 4 includes more features than Godot 3, Godot 4's binary size for
exported projects is larger. While this can be mitigated by
optimizing a build for size, a 4.0 build with
a given set of enabled modules will remain larger compared to a 3.x build with
the same modules. This can be an issue for
exporting to the Web, as binary size directly
influences how fast the engine can initialize (regardless of download speed).
- Godot 4 does not and will not have support for GLES2 rendering.
(There is still support for GLES3 rendering using the new Compatibility renderer,
which means that devices without Vulkan support can still run Godot 4.)

If you are targeting very old hardware such as Intel Sandy Bridge (2nd
generation) integrated graphics, this will prevent the project from running
on such hardware after upgrading.
Software OpenGL implementations [https://github.com/pal1000/mesa-dist-win]
can be used to bypass this limitation, but they're too slow for gaming.
  - If you are targeting very old hardware such as Intel Sandy Bridge (2nd
generation) integrated graphics, this will prevent the project from running
on such hardware after upgrading.
Software OpenGL implementations [https://github.com/pal1000/mesa-dist-win]
can be used to bypass this limitation, but they're too slow for gaming.

### Caveats of upgrading

Since Godot 4 is a complete rewrite in many aspects, some features have
unfortunately been lost in the process. Some of these features may be restored
in future Godot releases:

- Bullet physics was removed in favor of GodotPhysics. This only affects 3D
projects that used the default physics engine (which was Bullet) and didn't
manually change it to GodotPhysics. There are no plans to re-add Bullet physics
in core, but a third-party add-on could be created for it thanks to
GDExtension.
- By default, rendering in 2D is no longer performed in HDR, which means
"overbright" modulate values have no visible effect. Since Godot 4.2, you can
enable the project setting HDR 2D
to perform 2D rendering in HDR. See also Using glow in 2D.
- While rendering still happens in HDR in 3D when using the Forward+ or Mobile
renderers, Viewports cannot return HDR data anymore. This is planned to be
restored at some point in the future.
- Mono was replaced by .NET 6. This means exporting C# projects to Android, iOS
and HTML5 is no longer supported for now. Exporting C# projects to desktop
platforms is still supported, and as of 4.2 there's experimental support for
exporting to mobile platforms. Support for exporting C# projects to more
platforms will be restored in future 4.x releases as upstream support
improves.

You can find a more complete list of functional regressions by searching for
issues labeled "regression" but not "bug" on GitHub [https://github.com/godotengine/godot/issues?q=is%3Aissue+is%3Aopen+label%3Aregression+-label%3Abug].

## Preparing before the upgrade (optional)

If you want to be ready to upgrade to Godot 4 in the future, consider using
Tweener and the Time singleton in your project. These
classes are both available in Godot 3.5 and later.

This way, you won't be relying on the deprecated Tween node and OS time
functions, both of which are removed in Godot 4.0.

It's also a good idea to rename external shaders so that their extension is
.gdshader instead of .shader. Godot 3.x supports both extensions, but
only .gdshader is supported in Godot 4.0.

## Running the project upgrade tool

Danger

Make a full backup of your project before upgrading! The project upgrade
tool will not perform any backups of the project that is being upgraded.

You can backup a project by using version control, or by copying the project
folder to another location.

### Using the Project Manager

To use the project upgrade tool:

1. Open the Godot 4 Project Manager.
2. Import the Godot 3.x project using the Import button, or use the Scan
button to find the project within a folder.
3. Double-click the imported project (or select the project then choose Edit).
4. You will see a dialog appearing with two options: Convert project.godot
Only and Convert Full Project. After ensuring your project is backed up
(see the above warning), choose Convert Full Project. Convert
project.godot Only is intended to be used for advanced use cases only, in
case the conversion tool fails.
5. Wait until the project conversion process finishes. This can take up to a few
minutes for large projects with lots of scenes.
6. When the Project Manager interface becomes available again, double-click the
project (or select the project then choose Edit) to open it in the
editor.

If you hit conversion issues due to some project files being too large or long,
you can use the command line to upgrade the project (see below). This will allow
you to override the converter's size limits.

### Using the command line

To use the project upgrade tool from the command line,
it's recommended to validate the project conversion by running the Godot editor binary with the following arguments:

```gdscript
# [] [] are optional arguments.
# Remove them if you aren't changing their values.
path/to/godot.binary --path /path/to/project/folder --validate-conversion-3to4 [] []
```

If the list of planned upgrades looks good to you, run the following command on
the Godot editor binary to upgrade project files:

```gdscript
# [] [] are optional arguments.
# Remove them if you aren't changing their values.
path/to/godot.binary --path /path/to/project/folder --convert-3to4 [] []
```

[] and [] are optional arguments to specify
the maximum size of files to be converted (in kilobytes and lines). The default
limits are 4 MB and 100,000 lines respectively. If a file hits either of those
limits, it will not be upgraded by the project converter. This is useful to
prevent large resources from slowing down the upgrade to a crawl.

If you still want large files to be converted by the project upgrade tool,
increase the size limits when running the project upgrade tool. For example,
running the Godot editor binary with those arguments increases both limits by a
10× factor:

```gdscript
path/to/godot.binary --path /path/to/project/folder --convert-3to4 40000 1000000
```

Note

Only Godot 3.0 and later projects can be upgraded using the project
conversion tool found in the Godot 4 editor.

It's recommended to ensure that your project is up-to-date with the latest
3.x stable release before running the project upgrade tool.

## Fixing the project after running the project upgrade tool

After upgrading the project, you may notice that certain things don't look as
they should. Scripts will likely contain various errors as well (possibly
hundreds in large projects). This is because the project upgrade tool cannot
cater to all situations. Therefore, a large part of the upgrade process remains
manual.

### Automatically renamed nodes and resources

The list below refers to nodes which were simply renamed for consistency or
clarity in Godot 4.0. The project upgrade tool renames them automatically in
your scripts.

One noteworthy set of renames is 3D nodes, which all got a 3D suffix added for
consistency with their 2D counterparts. For example, Area is now Area3D.

For ease of searching, this table lists all nodes and resources that were renamed
and are automatically converted, excluding the ones which only involved adding
a 3D suffix to the old name:

Old name (Godot 3.x) | New name (Godot 4)
AnimatedSprite | AnimatedSprite2D
ARVRCamera | XRCamera3D
ARVRController | XRController3D
ARVRAnchor | XRAnchor3D
ARVRInterface | XRInterface
ARVROrigin | XROrigin3D
ARVRPositionalTracker | XRPositionalTracker
ARVRServer | XRServer
BoxShape | BoxShape3D
CapsuleShape | CapsuleShape3D
CubeMesh | BoxMesh
EditorSpatialGizmo | EditorNode3DGizmo
EditorSpatialGizmoPlugin | EditorNode3DGizmoPlugin
GIProbe | VoxelGI
GIProbeData | VoxelGIData
GradientTexture | GradientTexture1D
KinematicBody | CharacterBody3D
KinematicBody2D | CharacterBody2D
Light2D | PointLight2D
LineShape2D | WorldBoundaryShape2D
Listener | AudioListener3D
NavigationMeshInstance | NavigationRegion3D
NavigationPolygonInstance | NavigationRegion2D
Navigation2DServer | NavigationServer2D
PanoramaSky | Sky
Particles | GPUParticles3D
Particles2D | GPUParticles2D
ParticlesMaterial | ParticleProcessMaterial
Physics2DDirectBodyState | PhysicsDirectBodyState2D
Physics2DDirectSpaceState | PhysicsDirectSpaceState2D
Physics2DServer | PhysicsServer2D
Physics2DShapeQueryParameters | PhysicsShapeQueryParameters2D
Physics2DTestMotionResult | PhysicsTestMotionResult2D
PlaneShape | WorldBoundaryShape3D
Position2D | Marker2D
Position3D | Marker3D
ProceduralSky | Sky
RayShape | SeparationRayShape3D
RayShape2D | SeparationRayShape2D
ShortCut | Shortcut
Spatial | Node3D
SpatialGizmo | Node3DGizmo
SpatialMaterial | StandardMaterial3D
Sprite | Sprite2D
StreamTexture | CompressedTexture2D
TextureProgress | TextureProgressBar
VideoPlayer | VideoStreamPlayer
ViewportContainer | SubViewportContainer
Viewport | SubViewport
VisibilityEnabler | VisibleOnScreenEnabler3D
VisibilityNotifier | VisibleOnScreenNotifier3D
VisibilityNotifier2D | VisibleOnScreenNotifier2D
VisibilityNotifier3D | VisibleOnScreenNotifier3D
VisualServer | RenderingServer
VisualShaderNodeScalarConstant | VisualShaderNodeFloatConstant
VisualShaderNodeScalarFunc | VisualShaderNodeFloatFunc
VisualShaderNodeScalarOp | VisualShaderNodeFloatOp
VisualShaderNodeScalarClamp | VisualShaderNodeClamp
VisualShaderNodeVectorClamp | VisualShaderNodeClamp
VisualShaderNodeScalarInterp | VisualShaderNodeMix
VisualShaderNodeVectorInterp | VisualShaderNodeMix
VisualShaderNodeVectorScalarMix | VisualShaderNodeMix
VisualShaderNodeScalarSmoothStep | VisualShaderNodeSmoothStep
VisualShaderNodeVectorSmoothStep | VisualShaderNodeSmoothStep
VisualShaderNodeVectorScalarSmoothStep | VisualShaderNodeSmoothStep
VisualShaderNodeVectorScalarStep | VisualShaderNodeStep
VisualShaderNodeScalarSwitch | VisualShaderNodeSwitch
VisualShaderNodeScalarTransformMult | VisualShaderNodeTransformOp
VisualShaderNodeScalarDerivativeFunc | VisualShaderNodeDerivativeFunc
VisualShaderNodeVectorDerivativeFunc | VisualShaderNodeDerivativeFunc
VisualShaderNodeBooleanUniform | VisualShaderNodeBooleanParameter
VisualShaderNodeColorUniform | VisualShaderNodeColorParameter
VisualShaderNodeScalarUniform | VisualShaderNodeFloatParameter
VisualShaderNodeCubeMapUniform | VisualShaderNodeCubeMapParameter
VisualShaderNodeTextureUniform | VisualShaderNodeTexture2DParameter
VisualShaderNodeTextureUniformTriplanar | VisualShaderNodeTextureParameterTriplanar
VisualShaderNodeTransformUniform | VisualShaderNodeTransformParameter
VisualShaderNodeVec3Uniform | VisualShaderNodeVec3Parameter
VisualShaderNodeUniform | VisualShaderNodeParameter
VisualShaderNodeUniformRef | VisualShaderNodeParameterRef

### Manually renaming methods, properties, signals and constants

Due to how the project upgrade tool works, not all
API renames can be performed automatically.
The list below contains all renames that must be performed manually using the script editor.

If you cannot find a node or resource in the list below, refer to the above
table to find its new name.

Tip

You can use the Replace in Files dialog to speed up replacement by pressing
Ctrl + Shift + R while the script editor is open. However, be careful
as the Replace in Files dialog doesn't offer any way to undo a replacement.
Use version control to commit your upgrade work regularly.
Command line tools such as sd [https://github.com/chmln/sd] can also be used
if you need something more flexible than the editor's Replace in Files dialog.

If using C#, remember to search for outdated API usage with PascalCase
notation in the project (and perform the replacement with PascalCase
notation).

Methods

- File and Directory classes were replaced by FileAccess and
DirAccess, which have an entirely different API. Several methods
are now static, which means you can call them directly on FileAccess or
DirAccess without having to create an instance of that class.
- Screen and window-related methods from the OS singleton (such as
OS.get_screen_size()) were moved to the DisplayServer singleton.
Method naming was also changed to use the
DisplayServer.__property() form instead. For example,
OS.get_screen_size() becomes DisplayServer.screen_get_size().
- Time and date methods from the OS singleton were moved to the
Time singleton.
(The Time singleton is also available in Godot 3.5 and later.)
- You may have to replace some instance() calls with instantiate(). The
converter should handle this automatically, but this relies on custom code that
may not work in 100% of situations.
- AcceptDialog's set_autowrap() is now set_autowrap_mode().
- AnimationNode's process() is now _process()
(note the leading underscore, which denotes a virtual method).
- AnimationPlayer's add_animation() is now add_animation_library() and now uses an AnimationLibrary.
- AnimationTree's set_process_mode() is now set_process_callback().
- Array's empty() is now is_empty().
- Array's invert() is now reverse().
- Array's remove() is now remove_at().
- AStar2D and AStar3D's get_points() is now get_points_id().
- BaseButton's set_event() is now set_shortcut().
- Camera2D's get_h_offset() is now get_drag_horizontal_offset().
- Camera2D's get_v_offset() is now get_drag_vertical_offset().
- Camera2D's set_h_offset() is now set_drag_horizontal_offset().
- Camera2D's set_v_offset() is now set_drag_vertical_offset().
- CanvasItem's raise() is now move_to_front().
- CanvasItem's update() is now queue_redraw().
- Control's get_stylebox() is now get_theme_stylebox().
- Control's set_tooltip() is now set_tooltip_text().
- EditorNode3DGizmoPlugin's create_gizmo() is now _create_gizmo()
(note the leading underscore, which denotes a virtual method).
- ENetMultiplayerPeer's get_peer_port() is now get_peer().
- FileDialog's get_mode() is now get_file_mode().
- FileDialog's set_mode() is now set_file_mode().
- GraphNode's get_offset() is now get_position_offset().
- GridMap's map_to_world() is now map_to_local().
- GridMap's world_to_map() is now local_to_map().
- Image's get_rect() is now get_region().
- ImmediateGeometry's set_normal() is now surface_set_normal().
- ImmediateMesh's set_color() is now surface_set_color().
- ImmediateMesh's set_uv() is now surface_set_uv().
- ItemList's get_v_scroll() is now get_v_scroll_bar().
- MultiPlayerAPI's get_network_connected_peers() is now get_peers().
- MultiPlayerAPI's get_network_peer() is now get_peer().
- MultiPlayerAPI's get_network_unique_id() is now get_unique_id().
- MultiPlayerAPI's has_network_peer() is now has_multiplayer_peer().
- MultiplayerAPI's is_refusing_new_network_connections() is now is_refusing_new_connections().
- PacketPeerUDP's is_listening() is now is_bound().
- PacketPeerUDP's listen() is now bind().
- ParticleProcessMaterial's set_flag() is now set_particle_flag().
- PhysicsTestMotionResult2D's get_motion() is now get_travel().
- RenderingServer's get_render_info() is now get_rendering_info().
- ResourceFormatLoader's get_dependencies() is now _get_dependencies()
(note the leading underscore, which denotes a virtual method).
- ResourceFormatLoader's load() is now _load().
- SceneTree's change_scene() is now change_scene_to_file().
- Shortcut's is_valid() is now has_valid_event().
- TileMap's map_to_world() is now map_to_local().
- TileMap's world_to_map() is now local_to_map().
- Transform2D's xform() is mat * vec and xform_inv() is vec * mat.
- XRPositionalTracker's get_name() is now get_tracker_name().
- XRPositionalTracker's get_type() is now get_tracker_type().
- XRPositionalTracker's _set_name() is now get_tracker_name().

Properties

Note

If a property is listed here, its associated getter and setter methods must
also be renamed manually if used in the project. For example, PathFollow2D
and PathFollow3D's set_offset() and get_offset() must be renamed to
set_progress() and get_progress() respectively.

- AudioServer's device is now output_device.
- BaseButton's group is now button_group.
- Camera3D's zfar is now far.
- Camera3D's znear is now near
- Control's margin is now offset.
- InputEventMouseButton's doubleclick is now double_click.
- InputEventWithModifiers's alt is now alt_pressed.
- InputEventWithModifiers's command is now command_pressed.
- InputEventWithModifiers's control is now ctrl_pressed.
- InputEventWithModifiers's meta is now meta_pressed.
- InputEventWithModifiers's shift is now shift_pressed.
- Label's percent_visible is now visible_ratio.
- MultiPlayerAPI's refuse_new_network_connections is now refuse_new_connections.
- Node's filename is now scene_file_path.
- PathFollow2D's rotate is now rotates.
- PathFollow2D and PathFollow3D's offset is now progress.
- RectangleShape2D's extents is now size
- TextureProgressBar's percent_visible is now show_percentage.
- Theme's off is now unchecked.
- Theme's ofs is now offset.
- Theme's on is now checked.
- Window's window_title is now title.
- WorldMarginShape2D's d is now distance.
- The extents property on CSG nodes and VoxelGI will have to be replaced
with size, with the set value halved (as they're no longer half-extents).
This also affects its setter/getter methods set_extents() and
get_extents().
- The Engine.editor_hint property was removed in favor of the
Engine.is_editor_hint() method. This is because it's read-only, and
properties in Godot are not used for read-only values.

Enums

- CPUParticles2D's FLAG_MAX is now PARTICLE_FLAG_MAX.

Signals

- FileSystemDock's instantiate is now instance.
- CanvasItem's hide is now hidden. This rename does not apply to the
hide() method, only the signal.
- Tween's tween_all_completed is now loop_finished.
- EditorSettings' changed is now settings_changed.

Constants

- Color names are now uppercase and use underscores between words.
For example, Color.palegreen is now Color.PALE_GREEN.
- MainLoop's NOTIFICATION_ constants were duplicated to Node which means
you can remove the MainLoop. prefix when referencing them.
- MainLoop's NOTIFICATION_WM_QUIT_REQUEST is now NOTIFICATION_WM_CLOSE_REQUEST.

### Checking project settings

Several project settings were renamed, and some of them had their enums changed
in incompatible ways (such as shadow filter quality). This means you may need to
set some project settings' values again. Make sure the Advanced toggle is
enabled in the project settings dialog so you can see all project settings.

### Checking Environment settings

Graphics quality settings were moved from Environment properties to project
settings. This was done to make runtime quality adjustments easier, without
having to access the currently active Environment resource then modify its
properties.

As a result, you will have to configure Environment quality settings in the
project settings as old Environment quality settings aren't converted
automatically to project settings.

If you have a graphics settings menu that changed environment properties in
Godot 3.x, you will have to change its code to call RenderingServer
methods that affect environment effects' quality. Only the "base" toggle of each
environment effect and its visual knobs remain within the Environment resource.

### Updating shaders

There have been some changes to shaders that aren't covered by the upgrade tool.
You will need to make some manual changes, especially if your shader uses coordinate
space transformations or a custom light() function.

The .shader file extension is no longer supported, which means you must
rename .shader files to .gdshader and update references accordingly in
scene/resource files using an external text editor.

Some notable changes you will need to perform in shaders are:

- Texture filter and repeat modes are now set on individual uniforms, rather
than the texture files themselves.
- hint_albedo is now source_color.
- hint_color is now source_color.
- Built in matrix variables were renamed.
- Particles shaders no longer use the vertex() processor function. Instead
they use start() and process().
- In the Forward+ and Mobile renderers, normalized device coordinates now have a Z-range of [0.0,1.0]
instead of [-1.0,1.0]. When reconstructing NDC from SCREEN_UV and depth, use
vec3 ndc = vec3(SCREEN_UV * 2.0 - 1.0, depth); instead of
vec3 ndc = vec3(SCREEN_UV, depth) * 2.0 - 1.0;. The Compatibility renderer is unchanged,
using the same NDC Z-range as 3.x.
- The lighting model changed. If your shader has a custom light() function,
you may need to make changes to get the same visual result.
- In 4.3 and up, the reverse Z depth buffer technique is now implemented, which
may break advanced shaders. See
Introducing Reverse Z (AKA I'm sorry for breaking your shader) [https://godotengine.org/article/introducing-reverse-z/].

See Shading language for more information.

This list is not exhaustive. If you made all the changes mentioned here and your
shader still doesn't work, try asking for help in one of the community channels [https://godotengine.org/community/].

### Updating scripts to take backwards-incompatible changes into account

Some changes performed between Godot 3.x and 4 are not renames, but they still
break backwards compatibility due to different default behavior.

The most notable examples of this are:

- Lifecycle functions such as _ready() and _process() no longer
implicitly call parent classes' functions that have the same name. Instead,
you must use super() at the top of a lifecycle function in the child class
so that the parent class function is called first.
- Both String and StringName are now exposed to
GDScript. This allows for greater optimization, as StringName is specifically
designed to be used for "constant" strings that are created once and reused
many times. These types are not strictly equivalent to each other, which means
is_same("example", &"example") returns false. Although in most cases
they are interchangeable ("example" == &"example" returns true),
sometimes you may have to replace "example" with &"example".
- GDScript setter and getter syntax
was changed, but it's only partially converted by the conversion tool. In most
cases, manual changes are required to make setters and getters working again.
- GDScript signal connection syntax was changed.
The conversion tool will use the string-based syntax which is still present in
Godot 4, but it's recommended to switch to the Signal-based syntax
described on the linked page. This way, strings are no longer involved,
which avoids issues with signal name errors that can only be discovered at runtime.
- Built-in scripts that are tool scripts
do not get the tool keyword converted to the @tool annotation.
- The Tween node was removed in favor of Tweeners, which are also available in
Godot 3.5 and later. See the
original pull request [https://github.com/godotengine/godot/pull/41794]
for details.
- randomize() is now automatically called on project load, so deterministic
randomness with the global RandomNumberGenerate instance requires manually
setting a seed in a script's _ready() function.
- call_group(), set_group() and notify_group() are now immediate by
default. If calling an expensive function, this may result in stuttering when
used on a group containing a large number of nodes. To use deferred calls like
before, replace call_group(...) with
call_group_flags(SceneTree.GROUP_CALL_DEFERRED, ...) (and do the same with
set_group() and notify_group() respectively).
- Instead of rotation_degrees, the rotation property is exposed to the
editor, which is automatically displayed as degrees in the Inspector
dock. This may break animations, as the conversion is not handled automatically by the
conversion tool.
- AABB's has_no_surface() was inverted and renamed to has_surface().
- AABB and Rect2's has_no_area() was inverted and
renamed to has_area().
- AnimatedTexture's fps property was replaced by speed_scale,
which works the same as AnimationPlayer's playback_speed property.
- AnimatedSprite2D and AnimatedSprite3D now allow
negative speed_scale values. This may break animations if you relied on
speed_scale being internally clamped to 0.0.
- AnimatedSprite2D and AnimatedSprite3D's playing
property was removed. Use play()/stop() method instead OR configure
autoplay animation via the SpriteFrames bottom panel (but not both at once).
- Array's slice() second parameter (end) is now exclusive,
instead of being inclusive. For example, this means that
[1, 2, 3].slice(0, 1) now returns [1] instead of [1, 2].
- BaseButton's signals are now button_up and button_down.
The pressed property is now button_pressed.
- Camera2D's rotating property was replaced by
ignore_rotation, which has inverted behavior.
- Camera2D's zoom property was inverted: higher values are now more zoomed
in, instead of less.
- Node's remove_and_skip() method was removed.
If you need to reimplement it in a script, you can use the
old C++ implementation [https://github.com/godotengine/godot/blob/7936b3cc4c657e4b273b376068f095e1e0e4d82a/scene/main/node.cpp#L1910-L1945]
as a reference.
- OS.get_system_time_secs() should be converted to
Time.get_time_dict_from_system()["second"].
- ResourceSaver's save() method now has its arguments swapped around
(resource: Resource, path: String). This also applies to
ResourceFormatSaver's _save() method.
- A StreamPeerTCP must have poll() called on it to update its
state, instead of relying on get_status() automatically polling:
GH-59582 [https://github.com/godotengine/godot/pull/59582]
- String's right() method has changed behavior [https://github.com/godotengine/godot/pull/36180]:
it now returns a number of characters from the right of the string, rather than
the right side of the string from a given position. If you need the old behavior,
you can use substr() instead.
- is_connected_to_host() was removed from StreamPeerTCP and PacketPeerUDP as
per GH-59582 [https://github.com/godotengine/godot/pull/59582].
get_status() can be used in StreamPeerTCP instead.
is_socket_connected() can be used in PacketPeerUDP instead.
- In _get_property_list(), the or_lesser property hint string is now or_less.
- In _get_property_list(), the noslider property hint string is now no_slider.
- VisualShaderNodeVec4Parameter now takes a Vector4 as parameter
instead of a Quaternion.

Removed or replaced nodes/resources

This lists all nodes that were replaced by another node requiring different
configuration. The setup must be done from scratch again, as the project
converter doesn't support updating existing setups:

Removed node | Closest approximation | Comment
AnimationTreePlayer | AnimationTree | AnimationTreePlayer was deprecated since Godot 3.1.
BakedLightmap | LightmapGI | See Using Lightmap global illumination.
BakedLightmapData | LightmapGIData
BitmapFont | FontFile | See Using Fonts.
DynamicFont | FontFile
DynamicFontData | FontFile
ClippedCamera | Camera2D or Camera3D | Camera's pyramid shape was moved to :ref:'class_Camera3D'.
InterpolatedCamera | Camera2D or Camera3D
Navigation2D | Node2D | Replaced by other 2D Navigation nodes.
Navigation3D | Node3D | Replaced by other 3D Navigation nodes.
OpenSimplexNoise | FastNoiseLite | Has different parameters and more noise types such as cellular. No
support for 4D noise as it's absent from the FastNoiseLite library.
ToolButton | Button | ToolButton was Button with the Flat property enabled by default.
YSort | Node2D or Control | CanvasItem has a new Y Sort Enabled property in 4.0.
ProximityGroup | Node3D | VisibleOnScreenNotifier3D can act as a replacement.
Portal | Node3D | Portal and room occlusion culling was replaced by raster
occlusion culling
(OccluderInstance3D node), which requires a different setup process.
Room | Node3D
RoomManager | Node3D
RoomGroup | Node3D
Occluder | Node3D | Geometry occlusion culling was replaced by raster
occlusion culling
(OccluderInstance3D node), which requires a different setup process.
OccluderShapeSphere | Resource

If loading an old project, the node will be replaced with its
Closest approximation automatically (even if not using the project upgrade tool).

Threading changes

Threading APIs have changed in 4.0. For
example, the following code snippet in Godot 3.x must be modified to work in 4.0:

```gdscript
# 3.x
var start_success = new_thread.start(self, "__threaded_background_loader",
    [resource_path, thread_num]
)
# 4.0
var start_success = new_thread.start(__threaded_background_loader.bind(resource_path, thread_num))
```

Thread.is_active() is no longer used and should be converted to Thread.is_alive().

See also

See the changelog [https://github.com/godotengine/godot/blob/master/CHANGELOG.md]
for a full list of changes between Godot 3.x and 4.

### ArrayMesh resource compatibility breakage

If you've saved an ArrayMesh resource to a .res or .tres file, the
format used in 4.0 is not compatible with the one used in 3.x. You will need to
go through the process of importing the source mesh file and saving it as an
ArrayMesh resource again.

## List of automatically renamed methods, properties, signals and constants

The editor/project_upgrade/renames_map_3_to_4.cpp [https://github.com/godotengine/godot/blob/master/editor/project_upgrade/renames_map_3_to_4.cpp]
source file lists all automatic renames performed by the project upgrade tool.
Lines that are commented out refer to API renames that cannot be performed automatically.

## Porting editor settings

Godot 3.x and 4.0 use different editor settings files. This means their settings
can be changed independently from each other.

If you wish to port over your Godot 3.x settings to Godot 4, open the
editor settings folder and copy
editor_settings-3.tres to editor_settings-4.tres while the Godot 4
editor is closed.

Note

Many settings' names and categories have changed since Godot 3.x. Editor settings
whose name or category has changed won't carry over to Godot 4.0; you will
have to set their values again.

## Updating version control settings

Godot 3.x and 4.x have entirely different lists of files and folders that should
be ignored by your version control system.


---

# Upgrading from Godot 4.0 to Godot 4.1

For most games and apps made with 4.0, it should be relatively safe to migrate to 4.1.
This page intends to cover everything you need to pay attention to when migrating
your project.

## Breaking changes

If you are migrating from 4.0 to 4.1, the breaking changes listed here might
affect you. Changes are grouped by areas/systems.

Warning

The GDExtension API completely breaks compatibility in 4.1, so it's not included
in the table below. See the Updating your GDExtension for 4.1 section
for more information.

This article indicates whether each breaking change affects GDScript and whether
the C# breaking change is binary compatible or source compatible:

- Binary compatible - Existing binaries will load and execute successfully without
recompilation, and the runtime behavior won't change.
- Source compatible - Source code will compile successfully without changes when
upgrading Godot.

### Core

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Basis |  |  |  |
Method looking_at adds a new use_model_front optional parameter | ✔️ | ✔️ | ✔️ | GH-76082 [https://github.com/godotengine/godot/pull/76082]
Object |  |  |  |
Method get_meta_list changes return type from PackedStringArray to Array[StringName] | ✔️ | ❌ | ❌ | GH-76418 [https://github.com/godotengine/godot/pull/76418]
Transform3D |  |  |  |
Method looking_at adds a new use_model_front optional parameter | ✔️ | ✔️ | ✔️ | GH-76082 [https://github.com/godotengine/godot/pull/76082]
UndoRedo |  |  |  |
Method create_action adds a new backward_undo_ops optional parameter | ✔️ | ✔️ | ✔️ | GH-76688 [https://github.com/godotengine/godot/pull/76688]
WorkerThreadPool |  |  |  |
Method wait_for_task_completion changes return type from void to Error | ✔️ | ❌ | ✔️ | GH-77143 [https://github.com/godotengine/godot/pull/77143]

### Animation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AnimationNode |  |  |  |
Method _process adds a new test_only parameter | ❌ | ❌ | ❌ | GH-75759 [https://github.com/godotengine/godot/pull/75759]
Method blend_input adds a new test_only optional parameter | ✔️ | ✔️ | ✔️ | GH-75759 [https://github.com/godotengine/godot/pull/75759]
Method blend_node adds a new test_only optional parameter | ✔️ | ✔️ | ✔️ | GH-75759 [https://github.com/godotengine/godot/pull/75759]
AnimationNodeStateMachinePlayback |  |  |  |
Method get_travel_path changes return type from PackedStringArray to Array[StringName] | ✔️ | ❌ | ❌ | GH-76418 [https://github.com/godotengine/godot/pull/76418]

### 2D nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
PathFollow2D |  |  |  |
Property lookahead removed | ❌ | ❌ | ❌ | GH-72842 [https://github.com/godotengine/godot/pull/72842]

### 3D nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Geometry3D |  |  |  |
Method segment_intersects_convex changes planes parameter type from untyped Array to Array[Plane] | ✔️ | ✔️ | ❌ | GH-76418 [https://github.com/godotengine/godot/pull/76418]
MeshInstance3D |  |  |  |
Method create_multiple_convex_collisions adds a new settings optional parameter | ✔️ | ✔️ | ✔️ | GH-72152 [https://github.com/godotengine/godot/pull/72152]
Node3D |  |  |  |
Method look_at adds a new use_model_front optional parameter | ✔️ | ✔️ | ✔️ | GH-76082 [https://github.com/godotengine/godot/pull/76082]
Method look_at_from_position adds a new use_model_front optional parameter | ✔️ | ✔️ | ✔️ | GH-76082 [https://github.com/godotengine/godot/pull/76082]

### GUI nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
CodeEdit |  |  |  |
Method add_code_completion_option adds a new location optional parameter | ✔️ | ✔️ | ✔️ | GH-75746 [https://github.com/godotengine/godot/pull/75746]
RichTextLabel |  |  |  |
Method push_list adds a new bullet optional parameter | ✔️ | ✔️ | ✔️ | GH-75017 [https://github.com/godotengine/godot/pull/75017]
Method push_paragraph adds a new justification_flags optional parameter | ✔️ | ✔️ | ✔️ | GH-75250 [https://github.com/godotengine/godot/pull/75250]
Method push_paragraph adds a new tab_stops optional parameter | ✔️ | ✔️ | ✔️ | GH-76401 [https://github.com/godotengine/godot/pull/76401]
Tree |  |  |  |
Method edit_selected adds a new force_edit optional parameter | ✔️ | ✔️ | ✔️ | GH-76794 [https://github.com/godotengine/godot/pull/76794]

### Physics

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Area2D |  |  |  |
Property priority changes type from float to int | ❌ | ❌ | ❌ | GH-72749 [https://github.com/godotengine/godot/pull/72749]
Area3D |  |  |  |
Property priority changes type from float to int | ❌ | ❌ | ❌ | GH-72749 [https://github.com/godotengine/godot/pull/72749]
PhysicsDirectSpaceState2D |  |  |  |
Method collide_shape changes return type from Array[PackedVector2Array] to Array[Vector2] | ❌ | ❌ | ❌ | GH-75260 [https://github.com/godotengine/godot/pull/75260]
PhysicsDirectSpaceState3D |  |  |  |
Method collide_shape changes return type from Array[PackedVector3Array] to Array[Vector3] | ❌ | ❌ | ❌ | GH-75260 [https://github.com/godotengine/godot/pull/75260]

### Rendering

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
RDShaderFile |  |  |  |
Method get_version_list changes return type from PackedStringArray to Array[StringName] | ✔️ | ❌ | ❌ | GH-76418 [https://github.com/godotengine/godot/pull/76418]
RenderingDevice |  |  |  |
Method draw_list_begin changes storage_textures parameter type from untyped Array to Array[RID] | ✔️ | ✔️ | ❌ | GH-76418 [https://github.com/godotengine/godot/pull/76418]
RenderingServer |  |  |  |
Method global_shader_parameter_get_list changes return type from PackedStringArray to Array[StringName] | ✔️ | ❌ | ❌ | GH-76418 [https://github.com/godotengine/godot/pull/76418]
SurfaceTool |  |  |  |
Method add_triangle_fan changes tangents parameter type from untyped Array to Array[Plane] | ✔️ | ✔️ | ❌ | GH-76418 [https://github.com/godotengine/godot/pull/76418]

### Navigation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
NavigationAgent2D |  |  |  |
Method set_velocity replaced with velocity property | ✔️ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Property time_horizon split into time_horizon_agents and time_horizon_obstacles | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
NavigationAgent3D |  |  |  |
Property agent_height_offset renamed to path_height_offset | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Property ignore_y removed | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Method set_velocity replaced with velocity property | ✔️ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Property time_horizon split into time_horizon_agents and time_horizon_obstacles | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
NavigationObstacle2D |  |  |  |
Property estimate_radius removed | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Method get_rid renamed to get_agent_rid | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
NavigationObstacle3D |  |  |  |
Property estimate_radius removed | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Method get_rid renamed to get_agent_rid | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
NavigationServer2D |  |  |  |
Method agent_set_callback renamed to agent_set_avoidance_callback | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Method agent_set_target_velocity removed | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Method agent_set_time_horizon split into agent_set_time_horizon_agents and agent_set_time_horizon_obstacles | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
NavigationServer3D |  |  |  |
Method agent_set_callback renamed to agent_set_avoidance_callback | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Method agent_set_target_velocity removed | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]
Method agent_set_time_horizon split into agent_set_time_horizon_agents and agent_set_time_horizon_obstacles | ❌ | ❌ | ❌ | GH-69988 [https://github.com/godotengine/godot/pull/69988]

### Networking

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
WebRTCPeerConnectionExtension |  |  |  |
Method _create_data_channel changes return type from Object to WebRTCDataChannel | ✔️ | ❌ | ✔️ | GH-78237 [https://github.com/godotengine/godot/pull/78237]

### Editor plugins

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AnimationTrackEditPlugin |  |  |  |
Type AnimationTrackEditPlugin removed | ❌ | ❌ | ❌ | GH-76413 [https://github.com/godotengine/godot/pull/76413]
EditorInterface |  |  |  |
Type EditorInterface changes inheritance from Node to Object | ✔️ | ❌ | ❌ | GH-76176 [https://github.com/godotengine/godot/pull/76176]
Method set_movie_maker_enabled replaced with movie_maker_enabled property | ✔️ | ❌ | ❌ | GH-76176 [https://github.com/godotengine/godot/pull/76176]
Method is_movie_maker_enabled replaced with movie_maker_enabled property | ✔️ | ❌ | ❌ | GH-76176 [https://github.com/godotengine/godot/pull/76176]
EditorResourcePreviewGenerator |  |  |  |
Method _generate adds a new metadata parameter | ❌ | ❌ | ❌ | GH-64628 [https://github.com/godotengine/godot/pull/64628]
Method _generate_from_path adds a new metadata parameter | ❌ | ❌ | ❌ | GH-64628 [https://github.com/godotengine/godot/pull/64628]
EditorUndoRedoManager |  |  |  |
Method create_action adds a new backward_undo_ops optional parameter | ✔️ | ✔️ | ✔️ | GH-76688 [https://github.com/godotengine/godot/pull/76688]

## Behavior changes

In 4.1, some behavior changes have been introduced, which might require you to adjust your project.

Change | Introduced
SubViewportContainer |
When input events should reach SubViewports and their children, SubViewportContainer.mouse_filter now needs to be MOUSE_FILTER_STOP or MOUSE_FILTER_PASS. See GH-79271 [https://github.com/godotengine/godot/issues/79271] for details. | GH-57894 [https://github.com/godotengine/godot/pull/57894]
Multiple layered SubViewportContainer nodes, that should all receive mouse input events, now need to be replaced by Area2D nodes. See GH-79128 [https://github.com/godotengine/godot/issues/79128] for details. | GH-57894 [https://github.com/godotengine/godot/pull/57894]
Viewport |
Viewport nodes, that have Physics Picking enabled, now automatically set InputEvents as handled. See GH-79897 [https://github.com/godotengine/godot/issues/79897] for workarounds. | GH-77595 [https://github.com/godotengine/godot/pull/77595]

## Updating your GDExtension for 4.1

In order to fix a serious bug, in Godot 4.1 we had to break binary compatibility in a big
way and source compatibility in a small way.

This means that GDExtensions made for Godot 4.0 will need to be recompiled for Godot 4.1
(using the  4.1 branch of godot-cpp), with a small change to their source code.

In Godot 4.0, your "entry_symbol" function looks something like this:

```cpp
GDExtensionBool GDE_EXPORT example_library_init(const GDExtensionInterface *p_interface, const GDExtensionClassLibraryPtr p_library, GDExtensionInitialization *r_initialization) {
    godot::GDExtensionBinding::InitObject init_obj(p_interface, p_library, r_initialization);
    init_obj.register_initializer(initialize_example_module);
    init_obj.register_terminator(uninitialize_example_module);
    init_obj.set_minimum_library_initialization_level(MODULE_INITIALIZATION_LEVEL_SCENE);
    return init_obj.init();
}
```

However, for Godot 4.1, it should look like:

```cpp
GDExtensionBool GDE_EXPORT example_library_init(GDExtensionInterfaceGetProcAddress p_get_proc_address, const GDExtensionClassLibraryPtr p_library, GDExtensionInitialization *r_initialization) {
    godot::GDExtensionBinding::InitObject init_obj(p_get_proc_address, p_library, r_initialization);
    init_obj.register_initializer(initialize_example_module);
    init_obj.register_terminator(uninitialize_example_module);
    init_obj.set_minimum_library_initialization_level(MODULE_INITIALIZATION_LEVEL_SCENE);
    return init_obj.init();
}
```

There are two small changes:

1. The first argument changes from const GDExtensionInterface *p_interface to GDExtensionInterfaceGetProcAddress p_get_proc_address
2. The constructor for the init_obj variable now receives p_get_proc_address as its first parameter

You also need to add an extra compatibility_minimum line to your .gdextension file, so that it looks something like:

```gdscript
[configuration]
entry_symbol = "example_library_init"
compatibility_minimum = 4.1
```

This lets Godot know that your GDExtension has been updated and is safe to load in Godot 4.1.


---

# Upgrading from Godot 4.1 to Godot 4.2

For most games and apps made with 4.1 it should be relatively safe to migrate to 4.2.
This page intends to cover everything you need to pay attention to when migrating
your project.

## Breaking changes

If you are migrating from 4.1 to 4.2, the breaking changes listed here might
affect you. Changes are grouped by areas/systems.

Warning

The Mesh resource format has changed in 4.2 to allow for
vertex and attribute compression [https://github.com/godotengine/godot/pull/81138].
This allows for improved rendering performance, especially on platforms
constrained by memory bandwidth such as mobile.

It is still possible to load the Godot 4.0-4.1 Mesh formats, but it is
not possible to load the Godot 4.2 Mesh format in prior Godot versions.
When opening a Godot project made with a version prior to 4.2, you may
be presented with an upgrade dialog that offers two options:

- Restart & Upgrade: Upgrades the mesh format for all meshes in the
project and saves the result to disk. Once chosen, this option prevents
downgrading the project to a Godot version prior to 4.2. Set up a
version control system and push your changes before choosing this option!
- Upgrade Only: Upgrades the mesh format in-memory without writing it
to disk. This allows downgrading the project to a Godot version older than 4.2
if you need to do so in the future. The downside is that loading the project
will be slower every time as the mesh format needs to be upgraded every time
the project is loaded. These increased loading times will also affect the
exported project. The number and complexity of Mesh resources determines
how much loading times are affected.

If this dialog doesn't appear, use Project > Tools > Upgrade Mesh Surfaces…
at the top of the editor.

This article indicates whether each breaking change affects GDScript and whether
the C# breaking change is binary compatible or source compatible:

- Binary compatible - Existing binaries will load and execute successfully without
recompilation, and the runtime behavior won't change.
- Source compatible - Source code will compile successfully without changes when
upgrading Godot.

### Core

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Node |  |  |  |
Constant NOTIFICATION_NODE_RECACHE_REQUESTED removed | ❌ | ✔️ | ❌ | GH-84419 [https://github.com/godotengine/godot/pull/84419]

### Animation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AnimationPlayer |  |  |  |
Method _post_process_key_value moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method add_animation_library moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method advance moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Signal animation_finished moved to base class AnimationMixer | ✔️ | ❌ | ❌ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Signal animation_started moved to base class AnimationMixer | ✔️ | ❌ | ❌ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Signal animation_libraries_updated moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Signal animation_list_changed moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property audio_max_polyphony moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Signal caches_cleared moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method clear_caches moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method find_animation moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method find_animation_library moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_animation moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_animation_library moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_animation_library_list moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_animation_list moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method has_animation moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method has_animation_library moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property method_call_mode renamed to callback_mode_method and moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property playback_active renamed to active and moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property playback_process_mode renamed to callback_mode_process and moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method remove_animation_library moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method rename_animation_library moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property reset_on_save moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property root_node moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method set_reset_on_save_enabled moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method seek adds a new update_only optional parameter | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
AnimationTree |  |  |  |
Method _post_process_key_value moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property active moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method advance moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Signal animation_finished moved to base class AnimationMixer | ✔️ | ❌ | ❌ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Signal animation_started moved to base class AnimationMixer | ✔️ | ❌ | ❌ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property audio_max_polyphony moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_root_motion_position moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_root_motion_position_accumulator moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_root_motion_rotation moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_root_motion_rotation_accumulator moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_root_motion_scale moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Method get_root_motion_scale_accumulator moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property process_callback renamed to callback_mode_process and moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property root_motion_track  moved to base class AnimationMixer | ✔️ | ✔️ | ✔️ | GH-80813 [https://github.com/godotengine/godot/pull/80813]
Property tree_root changes type from AnimationNode to AnimationRootNode | ✔️ | ❌ | ❌ | GH-80813 [https://github.com/godotengine/godot/pull/80813]

### GUI nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
PopupMenu |  |  |  |
Method add_icon_shortcut adds a new allow_echo optional parameter | ✔️ | ✔️ | ✔️ | GH-36493 [https://github.com/godotengine/godot/pull/36493]
Method add_shortcut adds a new allow_echo optional parameter | ✔️ | ✔️ | ✔️ | GH-36493 [https://github.com/godotengine/godot/pull/36493]
Method clear adds a new free_submenus optional parameter | ✔️ | ✔️ | ✔️ | GH-79965 [https://github.com/godotengine/godot/pull/79965]
RichTextLabel |  |  |  |
Method add_image adds new key, pad, tooltip, and size_in_percent optional parameters | ✔️ | ✔️ | ✔️ | GH-80410 [https://github.com/godotengine/godot/pull/80410]

### Rendering

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
ImporterMesh |  |  |  |
Method add_surface changes flags parameter type from uint32 to uint64 | ✔️ | ✔️ | ✔️ | GH-81138 [https://github.com/godotengine/godot/pull/81138]
Method get_surface_format changes return type from uint32 to uint64 | ✔️ | ❌ | ❌ | GH-81138 [https://github.com/godotengine/godot/pull/81138]
MeshDataTool |  |  |  |
Method commit_to_surface adds a new compression_flags optional parameter | ✔️ | ✔️ | ✔️ | GH-81138 [https://github.com/godotengine/godot/pull/81138]
Method get_format changes return type from uint32 to uint64 | ✔️ | ❌ | ❌ | GH-81138 [https://github.com/godotengine/godot/pull/81138]
RenderingDevice |  |  |  |
Enum field BarrierMask.BARRIER_MASK_RASTER changes value from 1 to 9 | ✔️ | ✔️ | ✔️ | GH-79911 [https://github.com/godotengine/godot/pull/79911]
Enum field BarrierMask.BARRIER_MASK_ALL_BARRIERS changes value from 7 to 32767 | ✔️ | ✔️ | ✔️ | GH-79911 [https://github.com/godotengine/godot/pull/79911]
Enum field BarrierMask.BARRIER_MASK_NO_BARRIER changes value from 8 to 32768 | ✔️ | ✔️ | ✔️ | GH-79911 [https://github.com/godotengine/godot/pull/79911]
Method shader_create_from_bytecode adds a new placeholder_rid optional parameter | ✔️ | ✔️ | ✔️ | GH-79606 [https://github.com/godotengine/godot/pull/79606]
Method shader_get_vertex_input_attribute_ask changes return type from uint32 to uint64 | ✔️ | ❌ | ❌ | GH-81138 [https://github.com/godotengine/godot/pull/81138]
SurfaceTool |  |  |  |
Method commit changes flags parameter type from uint32 to uint64 | ✔️ | ✔️ | ✔️ | GH-81138 [https://github.com/godotengine/godot/pull/81138]

### Text

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Font |  |  |  |
Method set_fallbacks replaced with fallbacks property | ✔️ | ❌ | ❌ | GH-78266 [https://github.com/godotengine/godot/pull/78266]
Method get_fallbacks replaced with fallbacks property | ✔️ | ❌ | ❌ | GH-78266 [https://github.com/godotengine/godot/pull/78266]
Method find_variation adds new spacing_top, spacing_bottom, spacing_space, and spacing_glyph optional parameters | ✔️ | ✔️ | ✔️ | GH-80954 [https://github.com/godotengine/godot/pull/80954]

### GraphEdit

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
GraphEdit |  |  |  |
Property arrange_nodes_button_hidden renamed to show_arrange_button | ❌ | ✔️ | ✔️ | GH-81582 [https://github.com/godotengine/godot/pull/81582]
Method get_zoom_hbox renamed to get_menu_hbox | ❌ | ✔️ | ✔️ | GH-79308 [https://github.com/godotengine/godot/pull/79308]
Property snap_distance renamed to snapping_distance | ❌ | ✔️ | ✔️ | GH-79308 [https://github.com/godotengine/godot/pull/79308]
Property use_snap renamed to snapping_enabled | ❌ | ✔️ | ✔️ | GH-79308 [https://github.com/godotengine/godot/pull/79308]
GraphNode |  |  |  |
Property comment removed | ❌ | ❌ | ❌ | GH-79307 [https://github.com/godotengine/godot/pull/79307]
Signal close_request renamed to delete_request and moved to base class GraphElement | ❌ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property draggable moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property draggable moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Signal dragged moved to base class GraphElement | ✔️ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_input_color removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_input_count removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_input_height removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_input_position removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_input_slot removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_input_type removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_output_color removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_output_count removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_output_height removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_output_position removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_output_slot removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Method get_connection_output_type removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property language removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Signal node_deselected moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Signal node_selected moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property overlay removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property position_offset moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Signal position_offset_changed moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Signal raise_request moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property resizable moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Signal resize_request moved to base class GraphElement | ✔️ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property selectable moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property selected moved to base class GraphElement | ✔️ | ✔️ | ✔️ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property show_close removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]
Property text_direction removed | ❌ | ❌ | ❌ | GH-79311 [https://github.com/godotengine/godot/pull/79311]

### TileMap

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
TileMap |  |  |  |
Property cell_quadrant_size renamed to rendering_quadrant_size | ❌ | ✔️ | ✔️ | GH-81070 [https://github.com/godotengine/godot/pull/81070]

### XR

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
XRInterface |  |  |  |
Property environment_blend_mode added | ✔️ | ❌ | ❌ | GH-81561 [https://github.com/godotengine/godot/pull/81561]

Note

This change breaks compatibility in C# because the new property conflicts with the name of an existing enum
and the C# bindings generator gives priority to properties, so the enum type was renamed from
EnvironmentBlendMode to EnvironmentBlendModeEnum.


---

# Upgrading from Godot 4.2 to Godot 4.3

For most games and apps made with 4.2 it should be relatively safe to migrate to 4.3.
This page intends to cover everything you need to pay attention to when migrating
your project.

## Breaking changes

If you are migrating from 4.2 to 4.3, the breaking changes listed here might
affect you. Changes are grouped by areas/systems.

This article indicates whether each breaking change affects GDScript and whether
the C# breaking change is binary compatible or source compatible:

- Binary compatible - Existing binaries will load and execute successfully without
recompilation, and the runtime behavior won't change.
- Source compatible - Source code will compile successfully without changes when
upgrading Godot.

### GDExtension

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
GDExtension |  |  |  |
Method close_library removed | ❌ | ❌ | ❌ | GH-88418 [https://github.com/godotengine/godot/pull/88418]
Method initialize_library removed | ❌ | ❌ | ❌ | GH-88418 [https://github.com/godotengine/godot/pull/88418]
Method open_library removed | ❌ | ❌ | ❌ | GH-88418 [https://github.com/godotengine/godot/pull/88418]

Since it was basically impossible to use these methods in any useful way, these methods have been removed. Use GDExtensionManager::load_extension and GDExtensionManager::unload_extension instead to correctly load and unload a GDExtension.

### Animation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Animation |  |  |  |
Method position_track_interpolate adds a new backward optional parameter | ✔️ | ✔️ | ✔️ | GH-86629 [https://github.com/godotengine/godot/pull/86629]
Method rotation_track_interpolate adds a new backward optional parameter | ✔️ | ✔️ | ✔️ | GH-86629 [https://github.com/godotengine/godot/pull/86629]
Method scale_track_interpolate adds a new backward optional parameter | ✔️ | ✔️ | ✔️ | GH-86629 [https://github.com/godotengine/godot/pull/86629]
Method blend_shape_track_interpolate adds a new backward optional parameter | ✔️ | ✔️ | ✔️ | GH-86629 [https://github.com/godotengine/godot/pull/86629]
Method value_track_interpolate adds a new backward optional parameter | ✔️ | ✔️ | ✔️ | GH-86629 [https://github.com/godotengine/godot/pull/86629]
Method track_find_key adds a new limit optional parameter | ✔️ | ✔️ | ✔️ | GH-86661 [https://github.com/godotengine/godot/pull/86661]
Method track_find_key adds a new backward optional parameter | ✔️ | ✔️ | ✔️ | GH-92861 [https://github.com/godotengine/godot/pull/92861]
AnimationMixer |  |  |  |
Method _post_process_key_value changes object parameter type from Object to uint64 | ✔️ | ❌ | ❌ | GH-86687 [https://github.com/godotengine/godot/pull/86687]
Skeleton3D |  |  |  |
Method add_bone changes return type from void to int32 | ✔️ | ❌ | ✔️ | GH-88791 [https://github.com/godotengine/godot/pull/88791]
Signal bone_pose_changed replaced by skeleton_updated | ❌ | ❌ | ❌ | GH-90575 [https://github.com/godotengine/godot/pull/90575]
BoneAttachment3D |  |  |  |
Method on_bone_pose_update replaced by on_skeleton_update | ✔️ | ✔️ | ✔️ | GH-90575 [https://github.com/godotengine/godot/pull/90575]

### GUI nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AcceptDialog |  |  |  |
Method register_text_enter changes parameter line_edit type from Control to LineEdit | ✔️ | ✔️ | ✔️ | GH-89419 [https://github.com/godotengine/godot/pull/89419]
Method remove_button changes parameter button type from Control to Button | ✔️ | ✔️ | ✔️ | GH-89419 [https://github.com/godotengine/godot/pull/89419]

### Physics

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
PhysicsShapeQueryParameters3D |  |  |  |
Property motion changes type from Vector2 to Vector3 | ❌ | ❌ | ❌ | GH-85393 [https://github.com/godotengine/godot/pull/85393]

Note

In C#, the enum PhysicsServer3D.G6DofJointAxisFlag breaks compatibility because of the way the bindings generator
detects the enum prefix. New members were added in GH-89851 [https://github.com/godotengine/godot/pull/89851] to the enum that caused the enum members to be renamed.

### Rendering

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
RenderingDevice |  |  |  |
Enum field FinalAction.FINAL_ACTION_CONTINUE changes value from 2 to 0 | ✔️ | ❌ | ❌ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Enum field InitialAction.INITIAL_ACTION_CLEAR changes value from 0 to 1 | ✔️ | ❌ | ❌ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Enum field InitialAction.INITIAL_ACTION_CLEAR_REGION_CONTINUE changes value from 2 to 1 | ✔️ | ❌ | ❌ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Enum field InitialAction.INITIAL_ACTION_CONTINUE changes value from 5 to 0 | ✔️ | ❌ | ❌ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Enum field InitialAction.INITIAL_ACTION_DROP changes value from 4 to 2 | ✔️ | ❌ | ❌ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Enum field InitialAction.INITIAL_ACTION_KEEP changes value from 3 to 0 | ✔️ | ❌ | ❌ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method buffer_clear removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method buffer_update removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method compute_list_begin removes allow_draw_overlap parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method compute_list_end removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method draw_list_begin removes storage_textures parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method draw_list_end removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method texture_clear removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method texture_copy removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method texture_resolve_multisample removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
Method texture_update removes post_barrier parameter | ✔️ | ✔️ | ✔️ | GH-84976 [https://github.com/godotengine/godot/pull/84976]
RenderingServer |  |  |  |
Method environment_set_fog adds a new fog_mode optional parameter | ✔️ | ✔️ | ✔️ | GH-84792 [https://github.com/godotengine/godot/pull/84792]
RenderSceneBuffersRD |  |  |  |
Method get_color_layer adds a new msaa optional parameter | ✔️ | ✔️ | ✔️ | GH-80214 [https://github.com/godotengine/godot/pull/80214]
Method get_depth_layer adds a new msaa optional parameter | ✔️ | ✔️ | ✔️ | GH-80214 [https://github.com/godotengine/godot/pull/80214]
Method get_velocity_layer adds a new msaa optional parameter | ✔️ | ✔️ | ✔️ | GH-80214 [https://github.com/godotengine/godot/pull/80214]
Method get_color_texture adds a new msaa optional parameter | ✔️ | ✔️ | ✔️ | GH-80214 [https://github.com/godotengine/godot/pull/80214]
Method get_depth_texture adds a new msaa optional parameter | ✔️ | ✔️ | ✔️ | GH-80214 [https://github.com/godotengine/godot/pull/80214]
Method get_velocity_texture adds a new msaa optional parameter | ✔️ | ✔️ | ✔️ | GH-80214 [https://github.com/godotengine/godot/pull/80214]

Note

While the values of the enum fields in RenderingDevice.InitialAction and RenderingDevice.FinalAction changed,
the only method that consumed them (draw_list_begin) added a compatibility method which supports the old values.
So in practice it doesn't break compatibility.

Note

In C#, the enum RenderingDevice.DriverResource breaks compatibility because of the way the bindings generator
detects the enum prefix. New members were added in GH-83452 [https://github.com/godotengine/godot/pull/83452] to the enum that caused the enum members to be
renamed.

### Text

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Font |  |  |  |
Method find_variation adds a new baseline_offset optional parameter | ✔️ | ✔️ | ✔️ | GH-87668 [https://github.com/godotengine/godot/pull/87668]
RichTextLabel |  |  |  |
Method push_meta adds a new underline_mode optional parameter | ✔️ | ✔️ | ✔️ | GH-89024 [https://github.com/godotengine/godot/pull/89024]
TextServer |  |  |  |
Method shaped_text_get_word_breaks adds a new optional skip_grapheme_flags parameter | ✔️ | ✔️ | ✔️ | GH-90732 [https://github.com/godotengine/godot/pull/90732]
TextServerExtension |  |  |  |
Method _shaped_text_get_word_breaks adds a new skip_grapheme_flags parameter | ❌ | ❌ | ❌ | GH-90732 [https://github.com/godotengine/godot/pull/90732]

### Audio

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AudioStreamPlaybackPolyphonic |  |  |  |
Method play_stream adds new playback_type, and bus optional parameters | ✔️ | ✔️ | ✔️ | GH-91382 [https://github.com/godotengine/godot/pull/91382]

### Navigation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AStar2D |  |  |  |
Method get_id_path adds new allow_partial_path optional parameter | ✔️ | ✔️ | ✔️ | GH-88047 [https://github.com/godotengine/godot/pull/88047]
Method get_point_path adds new allow_partial_path optional parameter | ✔️ | ✔️ | ✔️ | GH-88047 [https://github.com/godotengine/godot/pull/88047]
AStar3D |  |  |  |
Method get_id_path adds new allow_partial_path optional parameter | ✔️ | ✔️ | ✔️ | GH-88047 [https://github.com/godotengine/godot/pull/88047]
Method get_point_path adds new allow_partial_path optional parameter | ✔️ | ✔️ | ✔️ | GH-88047 [https://github.com/godotengine/godot/pull/88047]
AStarGrid2D |  |  |  |
Method get_id_path adds new allow_partial_path optional parameter | ✔️ | ✔️ | ✔️ | GH-88047 [https://github.com/godotengine/godot/pull/88047]
Method get_point_path adds new allow_partial_path optional parameter | ✔️ | ✔️ | ✔️ | GH-88047 [https://github.com/godotengine/godot/pull/88047]
NavigationRegion2D |  |  |  |
Property avoidance_layers removed | ❌ | ❌ | ❌ | GH-90747 [https://github.com/godotengine/godot/pull/90747]
Property constrain_avoidance removed | ❌ | ❌ | ❌ | GH-90747 [https://github.com/godotengine/godot/pull/90747]
Method get_avoidance_layer_value removed | ❌ | ❌ | ❌ | GH-90747 [https://github.com/godotengine/godot/pull/90747]
Method set_avoidance_layer_value removed | ❌ | ❌ | ❌ | GH-90747 [https://github.com/godotengine/godot/pull/90747]

Note

The constrain avoidance feature in NavigationRegion2D was experimental and has been discontinued with no
replacement.

### TileMap

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
TileData |  |  |  |
Method get_navigation_polygon adds new flip_h, flip_v, and transpose optional parameters | ✔️ | ✔️ | ✔️ | GH-84660 [https://github.com/godotengine/godot/pull/84660]
Method get_occluder adds new flip_h, flip_v, and transpose optional parameters | ✔️ | ✔️ | ✔️ | GH-84660 [https://github.com/godotengine/godot/pull/84660]

### XR

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
WebXRInterface |  |  |  |
Method get_input_source_tracker changes return type from XRPositionalTracker to XRControllerTracker | ✔️ | ❌ | ✔️ | GH-90645 [https://github.com/godotengine/godot/pull/90645]
XRServer |  |  |  |
Method get_tracker changes return type from XRPositionalTracker to XRTracker | ✔️ | ❌ | ❌ | GH-90645 [https://github.com/godotengine/godot/pull/90645]

### Editor plugins

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
EditorInspectorPlugin |  |  |  |
Method add_property_editor adds a new label optional parameter | ✔️ | ✔️ | ✔️ | GH-92322 [https://github.com/godotengine/godot/pull/92322]
EditorPlugin |  |  |  |
Method add_control_to_bottom_panel adds a new shortcut optional parameter | ✔️ | ✔️ | ✔️ | GH-88081 [https://github.com/godotengine/godot/pull/88081]
Method add_control_to_dock adds a new shortcut optional parameter | ✔️ | ✔️ | ✔️ | GH-88081 [https://github.com/godotengine/godot/pull/88081]
EditorSceneFormatImporterFBX |  |  |  |
Type renamed to EditorSceneFormatImporterFBX2GLTF | ❌ | ❌ | ❌ | GH-81746 [https://github.com/godotengine/godot/pull/81746]

## Behavior changes

In 4.3, some behavior changes have been introduced, which might require you to adjust your project.

### Core

Note

Binary serialization was modified to fix some issues with the serialization of scripted Objects and typed Arrays (GH-78219 [https://github.com/godotengine/godot/pull/78219]).
This breaks compat with script encoding/decoding.

Note

PackedByteArray is now able to use a more compact base64 encoding for storage. But the trade-off is that it breaks
compatibility, meaning that older versions of Godot may not be able to open resources saved by 4.3 (GH-89186 [https://github.com/godotengine/godot/pull/89186]).

To maximize compatibility, this new storage format will only be enabled for resources and scenes that contain large
PackedByteArrays for now. Support for this new format will also be added in patch updates for older versions of Godot.
Once all supported Godot versions are able to read the new format, we will gradually retire the compatibility measures
and have all resources and scenes use the new storage format.

Note

In C#, the Transform3D.InterpolateWith implementation was fixed to use the right order of operations, applying the rotation before the scale (GH-89843 [https://github.com/godotengine/godot/pull/89843]).

Note

In C#, the Aabb.GetSupport implementation was fixed to properly return the support vector (GH-88919 [https://github.com/godotengine/godot/pull/88919]).

Note

In C#, the Variant types' ToString implementation now defaults to using the InvariantCulture (GH-89547 [https://github.com/godotengine/godot/pull/89547])
which means Vector2(1.2, 3.4) is formatted using . as the decimal separator independently of the language
of the operating system that the program is running on.

### Animation

Note

AnimationMixer replaced its Capture mode with a new Capture feature that works much better than the old one,
this replaces the existing cache (GH-86715 [https://github.com/godotengine/godot/pull/86715]).

Note

AnimationNode has a reworked process for retrieving the semantic time info. This ensures that time-related
behavior works as expected, but changes the blending behavior. Implementors of the _process virtual method
should also note that this method is now deprecated and will be replaced by a new one in the future (GH-87171 [https://github.com/godotengine/godot/pull/87171]).

More information about the changes to Animation can be found in the
Migrating Animations from Godot 4.0 to 4.3 [https://godotengine.org/article/migrating-animations-from-godot-4-0-to-4-3]
article.

### GUI nodes

Note

The default font outline color was changed from white to black (GH-54641 [https://github.com/godotengine/godot/pull/54641]).

Note

The auto_translate property is deprecated in favor of the auto_translate_mode property which is now in Node (GH-87530 [https://github.com/godotengine/godot/pull/87530]).
The default value for auto_translate_mode is AUTO_TRANSLATE_INHERIT, which means nodes inherit the auto_translate_mode value
from their parent. This means, existing nodes with the auto_translate property set to true may no longer be translated if they
are children of a node with the auto_translate property set to false.

### Multiplayer

Note

The SceneMultiplayer caching protocol was changed to send the received ID instead of the Node path when sending a node removal confirmation packet (GH-90027 [https://github.com/godotengine/godot/pull/90027]).

This is a breaking change for the high-level multiplayer protocol making it incompatible with previous Godot versions.
Upgrade both your server and client versions to Godot 4.3 to handle this change gracefully.

Note that high-level multiplayer facilities are only ever meant to be compatible with server and client using the same Godot version. It is recommended to implement some kind of version checking.

### Rendering

Note

Decals now convert the modulate color from an sRGB color to a linear color, like all other inputs, to ensure proper
blending (GH-89849 [https://github.com/godotengine/godot/pull/89849]). Existing projects that were using the decal's modulate property will notice a change in
their visuals.

Note

The reverse Z depth buffer technique is now implemented. This may break compatibility for some shaders.
Read the Introducing Reverse Z (AKA I'm sorry for breaking your shader) [https://godotengine.org/article/introducing-reverse-z/]
article for more information and guidance on how to fix common scenarios.

### TileMap

Note

TileMap layers were moved to individual nodes (GH-87379 [https://github.com/godotengine/godot/pull/87379] and GH-89179 [https://github.com/godotengine/godot/pull/89179]).

### Android

Note

Android permissions are no longer requested automatically because it goes against the recommended best practices (GH-87080 [https://github.com/godotengine/godot/pull/87080]).
Use the request_permission method in OS and the on_request_permissions_result signal on MainLoop to request
permissions and wait for the user response.


---

# Upgrading from Godot 4.3 to Godot 4.4

For most games and apps made with 4.3 it should be relatively safe to migrate to 4.4.
This page intends to cover everything you need to pay attention to when migrating
your project.

## Breaking changes

If you are migrating from 4.3 to 4.4, the breaking changes listed here might
affect you. Changes are grouped by areas/systems.

This article indicates whether each breaking change affects GDScript and whether
the C# breaking change is binary compatible or source compatible:

- Binary compatible - Existing binaries will load and execute successfully without
recompilation, and the run-time behavior won't change.
- Source compatible - Source code will compile successfully without changes when
upgrading Godot.

### Core

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
FileAccess |  |  |  |
Method open_encrypted adds a new iv optional parameter | ✔️ | ✔️ | ✔️ | GH-98918 [https://github.com/godotengine/godot/pull/98918]
Method store_8 changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_16 changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_32 changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_64 changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_buffer changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_csv_line changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_double changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_float changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_half changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_line changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_pascal_string changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_real changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_string changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
Method store_var changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-78289 [https://github.com/godotengine/godot/pull/78289]
OS |  |  |  |
Method execute_with_pipe adds a new blocking optional parameter | ✔️ | ✔️ | ✔️ | GH-94434 [https://github.com/godotengine/godot/pull/94434]
Method read_string_from_stdin adds a new buffer_size parameter [1] | ❌ | ✔️ | ✔️ | GH-91201 [https://github.com/godotengine/godot/pull/91201]
RegEx |  |  |  |
Method compile adds a new show_error optional parameter | ✔️ | ✔️ | ✔️ | GH-95212 [https://github.com/godotengine/godot/pull/95212]
Method create_from_string adds a new show_error optional parameter | ✔️ | ✔️ | ✔️ | GH-95212 [https://github.com/godotengine/godot/pull/95212]
Semaphore |  |  |  |
Method post adds a new count optional parameter | ✔️ | ✔️ | ✔️ | GH-93605 [https://github.com/godotengine/godot/pull/93605]
TranslationServer |  |  |  |
Method standardize_locale adds a new add_defaults optional parameter | ✔️ | ✔️ | ✔️ | GH-98972 [https://github.com/godotengine/godot/pull/98972]

Export annotations

Warning

The behavior of @export_file changed in Godot 4.4. When assigning a new value
from the Inspector, the path is now stored and returned as a uid:// reference
instead of the traditional res:// path(GH-97912 [https://github.com/godotengine/godot/pull/97912]). This is a breaking change and may
cause issues if you're expecting res://-based paths in scripts or serialized
files.

For example, exported arrays of files may now contain a mix of uid:// and
res:// paths, especially if they were partially edited in the Inspector.

In 4.4, the only way to retain the res:// format is to manually edit the
.tscn or .tres files in a text editor. Starting in Godot 4.5, a new annotation
@export_file_path can be used to explicitly retain the old behavior and export
raw res:// paths.

[1]
Default buffer size in 4.3 is 1024.

### GUI nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
RichTextLabel |  |  |  |
Method push_meta adds a new tooltip optional parameter | ✔️ | ✔️ | ✔️ | GH-99481 [https://github.com/godotengine/godot/pull/99481]
Method set_table_column_expand adds a new shrink optional parameter | ✔️ | ✔️ | ✔️ | GH-101482 [https://github.com/godotengine/godot/pull/101482]
GraphEdit |  |  |  |
Method connect_node adds a new keep_alive optional parameter | ✔️ | ✔️ | ✔️ | GH-97449 [https://github.com/godotengine/godot/pull/97449]
Signal frame_rect_changed changes new_rect parameter type from Vector2 to Rect2 | ❌ | ❌ | ❌ | GH-102796 [https://github.com/godotengine/godot/pull/102796]

### Physics

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
SoftBody3D |  |  |  |
Method set_point_pinned adds a new insert_at optional parameter | ✔️ | ✔️ | ✔️ | GH-94684 [https://github.com/godotengine/godot/pull/94684]

### Rendering

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
CPUParticles2D |  |  |  |
Method restart adds a new keep_seed optional parameter | ✔️ | ✔️ | ✔️ | GH-92089 [https://github.com/godotengine/godot/pull/92089]
CPUParticles3D |  |  |  |
Method restart adds a new keep_seed optional parameter | ✔️ | ✔️ | ✔️ | GH-92089 [https://github.com/godotengine/godot/pull/92089]
GPUParticles2D |  |  |  |
Method restart adds a new keep_seed optional parameter | ✔️ | ✔️ | ✔️ | GH-92089 [https://github.com/godotengine/godot/pull/92089]
GPUParticles3D |  |  |  |
Method restart adds a new keep_seed optional parameter | ✔️ | ✔️ | ✔️ | GH-92089 [https://github.com/godotengine/godot/pull/92089]
RenderingDevice |  |  |  |
Method draw_list_begin adds a new breadcrumb optional parameter | ✔️ | ✔️ | ✔️ | GH-90993 [https://github.com/godotengine/godot/pull/90993]
Method draw_list_begin removes many parameters | ❌ | ✔️ | ✔️ | GH-98670 [https://github.com/godotengine/godot/pull/98670]
Method index_buffer_create adds a new enable_device_address optional parameter | ✔️ | ✔️ | ✔️ | GH-100062 [https://github.com/godotengine/godot/pull/100062]
Method uniform_buffer_create adds a new enable_device_address optional parameter | ✔️ | ✔️ | ✔️ | GH-100062 [https://github.com/godotengine/godot/pull/100062]
Method vertex_buffer_create adds a new enable_device_address optional parameter | ✔️ | ✔️ | ✔️ | GH-100062 [https://github.com/godotengine/godot/pull/100062]
RenderingServer |  |  |  |
Method multimesh_allocate_data adds a new use_indirect optional parameter | ✔️ | ✔️ | ✔️ | GH-99455 [https://github.com/godotengine/godot/pull/99455]
Shader |  |  |  |
Method get_default_texture_parameter changes return type from Texture2D to Texture | ✔️ | ❌ | ❌ | GH-95126 [https://github.com/godotengine/godot/pull/95126]
Method set_default_texture_parameter changes texture parameter type from Texture2D to Texture | ✔️ | ❌ | ✔️ | GH-95126 [https://github.com/godotengine/godot/pull/95126]
VisualShaderNodeCubemap |  |  |  |
Property cube_map changes type from Cubemap to TextureLayered | ✔️ | ❌ | ❌ | GH-95126 [https://github.com/godotengine/godot/pull/95126]
VisualShaderNodeTexture2DArray |  |  |  |
Property texture_array changes type from Texture2DArray to TextureLayered | ✔️ | ❌ | ❌ | GH-95126 [https://github.com/godotengine/godot/pull/95126]

Note

In C#, the enum RenderingDevice.StorageBufferUsage breaks compatibility because of the way the bindings generator
detects the enum prefix. New members where added in GH-100062 [https://github.com/godotengine/godot/pull/100062] to the enum that caused the enum members to be renamed.

### Navigation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
NavigationServer2D |  |  |  |
Method query_path adds a new callback optional parameter | ✔️ | ✔️ | ✔️ | GH-100129 [https://github.com/godotengine/godot/pull/100129]
NavigationServer3D |  |  |  |
Method query_path adds a new callback optional parameter | ✔️ | ✔️ | ✔️ | GH-100129 [https://github.com/godotengine/godot/pull/100129]

### Editor plugins

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
EditorInterface |  |  |  |
Method open_scene_from_path adds a new set_inherited optional parameter | ✔️ | ✔️ | ✔️ | GH-90057 [https://github.com/godotengine/godot/pull/90057]
Method popup_node_selector adds a new current_value optional parameter | ✔️ | ✔️ | ✔️ | GH-94323 [https://github.com/godotengine/godot/pull/94323]
Method popup_property_selector adds a new current_value optional parameter | ✔️ | ✔️ | ✔️ | GH-94323 [https://github.com/godotengine/godot/pull/94323]
EditorSceneFormatImporter |  |  |  |
Method _get_import_flags removed | ❌ | ❌ | ❌ | GH-101531 [https://github.com/godotengine/godot/pull/101531]
EditorTranslationParserPlugin |  |  |  |
Method _parse_file changes return type to Array and removes msgids and msgids_context_plural parameters | ❌ | ❌ | ❌ | GH-99297 [https://github.com/godotengine/godot/pull/99297]

Note

The method _get_import_flags was never used by the engine. It was removed despite the
compatibility breakage as there's no way for users to rely on this affecting engine behavior.

## Behavior changes

### Core

Note

The Curve resource now enforces its value range, so min_value and max_value need to be changed
if any of the points fall outside of the default [0, 1] range.

### Rendering

Note

The VisualShaderNodeVec4Constant shader node had its input type changed to Vector4. Users need to
recreate the values in their constants.

### CSG

Note

The CSG implementation now uses Emmett Lalish's Manifold [https://github.com/elalish/manifold] library (GH-94321 [https://github.com/godotengine/godot/pull/94321]).
The new implementation is more consistent with manifold definitions and fixes a number of bugs and stability
issues. As a result, non-manifold meshes are no longer supported. You can use MeshInstance3D for
rendering non-manifold geometry, such as quads or planes.

### Android

Note

Android sensor events are no longer enabled by default (GH-94799 [https://github.com/godotengine/godot/pull/94799]). Projects that use sensor events can
enable them as needed in Project Settings under Input Devices > Sensors.


---

# Upgrading from Godot 4.4 to Godot 4.5

For most games and apps made with 4.4 it should be relatively safe to migrate to 4.5.
This page intends to cover everything you need to pay attention to when migrating
your project.

## Breaking changes

If you are migrating from 4.4 to 4.5, the breaking changes listed here might
affect you. Changes are grouped by areas/systems.

Warning

In order to support new Google Play requirements [https://android-developers.googleblog.com/2025/05/prepare-play-apps-for-devices-with-16kb-page-size.html] Android now requires
targeting .NET 9 when exporting C# projects to Android, other platforms
continue to use .NET 8 as the minimum required version but newer versions
are supported and encouraged.

If you are using C# in your project and want to export to Android, you will
need to upgrade your project to .NET 9 (see Upgrading to a new .NET version [https://learn.microsoft.com/en-us/dotnet/core/install/upgrade]
for instructions).

This article indicates whether each breaking change affects GDScript and whether
the C# breaking change is binary compatible or source compatible:

- Binary compatible - Existing binaries will load and execute successfully without
recompilation, and the run-time behavior won't change.
- Source compatible - Source code will compile successfully without changes when
upgrading Godot.

### Core

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
JSONRPC |  |  |  |
Method set_scope replaced by set_method | ❌ | ❌ | ❌ | GH-104890 [https://github.com/godotengine/godot/pull/104890]
Node |  |  |  |
Method get_rpc_config renamed to get_node_rpc_config | ❌ | ✔️ | ✔️ | GH-106848 [https://github.com/godotengine/godot/pull/106848]
Method set_name changes name parameter type from String to StringName | ✔️ | ✔️ | ✔️ | GH-76560 [https://github.com/godotengine/godot/pull/76560]

### Rendering

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
DisplayServer |  |  |  |
Method file_dialog_show adds a new parent_window_id optional parameter | ✔️ | ✔️ | ✔️ | GH-98194 [https://github.com/godotengine/godot/pull/98194]
Method file_dialog_with_options_show adds a new parent_window_id optional parameter | ✔️ | ✔️ | ✔️ | GH-98194 [https://github.com/godotengine/godot/pull/98194]
RenderingDevice |  |  |  |
Method texture_create_from_extension adds a new mipmaps optional parameter | ✔️ | ✔️ | ✔️ | GH-105570 [https://github.com/godotengine/godot/pull/105570]
RenderingServer |  |  |  |
Method instance_reset_physics_interpolation removed | ❌ | ✔️ | ✔️ | GH-104269 [https://github.com/godotengine/godot/pull/104269]
Method instance_set_interpolated removed | ❌ | ✔️ | ✔️ | GH-104269 [https://github.com/godotengine/godot/pull/104269]

Note

In C#, the enum RenderingDevice.Features breaks compatibility because of the way the bindings generator
detects the enum prefix. New members were added to the enum in GH-103941 [https://github.com/godotengine/godot/pull/103941] that caused the enum member
Address to be renamed to BufferDeviceAddress.

### GLTF

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
GLTFAccessor |  |  |  |
Property byte_offset changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property component_type changes type from int to GLTFAccessor::GLTFComponentType | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property count changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property sparse_count changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property sparse_indices_byte_offset changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property sparse_indices_component_type changes type from int to GLTFAccessor::GLTFComponentType | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property sparse_values_byte_offset changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
GLTFBufferView |  |  |  |
Property byte_length changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property byte_offset changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]
Property byte_stride changes type metadata from int32 to int64 | ✔️ | ❌ | ❌ | GH-106220 [https://github.com/godotengine/godot/pull/106220]

Note

As a result of changing the type metadata, the C# bindings changed the type from int (32-bytes) to long (64-bytes).

### Text

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
CanvasItem |  |  |  |
Method draw_char adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_char_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_multiline_string adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_multiline_string_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_string adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_string_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Font |  |  |  |
Method draw_char adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_char_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_multiline_string adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_multiline_string_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_string adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_string_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
RichTextLabel |  |  |  |
Method add_image adds a new alt_text optional parameter | ✔️ | ✔️ | ✔️ | GH-76829 [https://github.com/godotengine/godot/pull/76829]
Method add_image replaced size_in_percent parameter by width_in_percent and height_in_percent | ✔️ | ✔️ | ✔️ | GH-107347 [https://github.com/godotengine/godot/pull/107347]
Method push_strikethrough adds optional color parameter | ✔️ | ✔️ | ✔️ | GH-106300 [https://github.com/godotengine/godot/pull/106300]
Method push_table adds a new name optional parameter | ✔️ | ✔️ | ✔️ | GH-76829 [https://github.com/godotengine/godot/pull/76829]
Method push_underline adds optional color parameter | ✔️ | ✔️ | ✔️ | GH-106300 [https://github.com/godotengine/godot/pull/106300]
Method update_image replaced size_in_percent parameter by width_in_percent and height_in_percent | ✔️ | ✔️ | ✔️ | GH-107347 [https://github.com/godotengine/godot/pull/107347]
TextLine |  |  |  |
Method draw adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
TextParagraph |  |  |  |
Method draw adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_dropcap adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_dropcap_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_line adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_line_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method draw_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
TextServer |  |  |  |
Method font_draw_glyph adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method font_draw_glyph_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method shaped_text_draw adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method shaped_text_draw_outline adds a new oversampling optional parameter | ✔️ | ✔️ | ✔️ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
TreeItem |  |  |  |
Method add_button adds a new alt_text optional parameter | ✔️ | ✔️ | ✔️ | GH-76829 [https://github.com/godotengine/godot/pull/76829]
TextServerExtension |  |  |  |
Method _font_draw_glyph adds a new oversampling optional parameter | ❌ | ❌ | ❌ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method _font_draw_glyph_outline adds a new oversampling optional parameter | ❌ | ❌ | ❌ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method _shaped_text_draw adds a new oversampling optional parameter | ❌ | ❌ | ❌ | GH-104872 [https://github.com/godotengine/godot/pull/104872]
Method _shaped_text_draw_outline adds a new oversampling optional parameter | ❌ | ❌ | ❌ | GH-104872 [https://github.com/godotengine/godot/pull/104872]

### XR

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
OpenXRAPIExtension |  |  |  |
Method register_composition_layer_provider changes extension parameter type from OpenXRExtensionWrapperExtension to OpenXRExtensionWrapper | ✔️ | ✔️ | ✔️ | GH-104087 [https://github.com/godotengine/godot/pull/104087]
Method register_projection_views_extension changes extension parameter type from OpenXRExtensionWrapperExtension to OpenXRExtensionWrapper | ✔️ | ✔️ | ✔️ | GH-104087 [https://github.com/godotengine/godot/pull/104087]
Method unregister_composition_layer_provider changes extension parameter type from OpenXRExtensionWrapperExtension to OpenXRExtensionWrapper | ✔️ | ✔️ | ✔️ | GH-104087 [https://github.com/godotengine/godot/pull/104087]
Method unregister_projection_views_extension changes extension parameter type from OpenXRExtensionWrapperExtension to OpenXRExtensionWrapper | ✔️ | ✔️ | ✔️ | GH-104087 [https://github.com/godotengine/godot/pull/104087]
OpenXRBindingModifierEditor |  |  |  |
Type OpenXRBindingModifierEditor changed API type from Core to Editor | ❌ | ❌ | ❌ | GH-103869 [https://github.com/godotengine/godot/pull/103869]
OpenXRInteractionProfileEditor |  |  |  |
Type OpenXRInteractionProfileEditor changed API type from Core to Editor | ❌ | ❌ | ❌ | GH-103869 [https://github.com/godotengine/godot/pull/103869]
OpenXRInteractionProfileEditorBase |  |  |  |
Type OpenXRInteractionProfileEditorBase changed API type from Core to Editor | ❌ | ❌ | ❌ | GH-103869 [https://github.com/godotengine/godot/pull/103869]

Note

Classes OpenXRBindingModifierEditor, OpenXRInteractionProfileEditor, and OpenXRInteractionProfileEditorBase
are only available in the editor. Using them outside of the editor will result in a compilation error.

In C#, this means the types are moved from the GodotSharp assembly to the GodotSharpEditor assembly.
Make sure to wrap code that uses these types in a #if TOOLS block to ensure they are not included in an exported game.

This change was also backported to 4.4.1.

### Editor plugins

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
EditorExportPlatform |  |  |  |
Method get_forced_export_files adds a new preset optional parameter | ✔️ | ✔️ | ✔️ | GH-71542 [https://github.com/godotengine/godot/pull/71542]
EditorUndoRedoManager |  |  |  |
Method create_action adds a new mark_unsaved optional parameter | ✔️ | ✔️ | ✔️ | GH-106121 [https://github.com/godotengine/godot/pull/106121]
EditorExportPlatformExtension |  |  |  |
Method _get_option_icon changes return type from ImageTexture to Texture2D | ✔️ | ❌ | ❌ | GH-108825 [https://github.com/godotengine/godot/pull/108825]

## Behavior changes

In 4.5, some behavior changes have been introduced, which might require you to adjust your project.

### TileMapLayer

TileMapLayer.get_coords_for_body_rid()
will return different values in 4.5 compared to 4.4,
as TileMapLayer physics chunking is enabled by default. Higher values of
TileMapLayer.physics_quadrant_size
will make this function less precise. To get the exact cell coordinates like in 4.4 and prior
versions, you need to set
TileMapLayer.physics_quadrant_size
to 1, which disables physics chunking.

### 3D Model Import

A fix has been made to the 3D model importers to correctly handle non-joint nodes within a skeleton hierarchy (GH-104184 [https://github.com/godotengine/godot/pull/104184]).
To preserve compatibility, the default behavior is to import existing files with the same behavior as before (GH-107352 [https://github.com/godotengine/godot/pull/107352]).
New .gltf, .glb, .blend, and .fbx files (without a corresponding .import file)
will be imported with the new behavior. However, for existing files, if you want to use the
new behavior, you must change the "Naming Version" option at the bottom of the Import dock:

![../../_images/gltf_naming_version.png](../../_images/gltf_naming_version.png)

### Core

Note

Resource.duplicate(true) (which performs
deep duplication) now only duplicates resources internal to the resource file
it's called on. In 4.4, this duplicated everything instead, including external resources.
If you were deep-duplicating a resource that contained references to other
external resources, those external resources aren't duplicated anymore. You must call
Resource.duplicate_deep(DEEP_DUPLICATE_ALL)
instead to keep the old behavior.

Note

ProjectSettings.add_property_info()
now prints a warning when the dictionary parameter has missing keys or invalid keys.
Most importantly, it will now warn when a usage key is passed, as this key is not used.
This was also the case before 4.5, but it was silently ignored instead.
As a reminder, to set property usage information correctly, you must use
ProjectSettings.set_as_basic(),
ProjectSettings.set_restart_if_changed(),
or ProjectSettings.set_as_internal() instead.

Note

In C#, StringExtensions.PathJoin now avoids adding an extra path separator when the original string is empty,
or when the appended path starts with a path separator (GH-105281 [https://github.com/godotengine/godot/pull/105281]).

Note

In C#, StringExtensions.GetExtension now returns an empty string instead of the original string
when the original string does not contain an extension (GH-108041 [https://github.com/godotengine/godot/pull/108041]).

Note

In C#, the Quaternion(Vector3, Vector3) constructor now correctly creates a quaternion representing
the shortest arc between the two input vectors. Previously, it would return incorrect values for certain inputs
(GH-107618 [https://github.com/godotengine/godot/pull/107618]).

### Navigation

Note

By default, the regions in a NavigationServer map now update asynchronously using threads to improve performance.
This can cause additional delay in the update due to thread synchronisation.
The asynchronous region update can be toggled with the navigation/world/region_use_async_iterations project setting.

Note

The merging of navmeshes in the NavigationServer has changed processing order. Regions now merge and cache
internal navmeshes first, then the remaining free edges are merged by the navigation map.
If a project had navigation map synchronisation errors before, it might now have shifted
affected edges, making already existing errors in a layout more noticeable in the pathfinding.
The navigation/2d_or_3d/merge_rasterizer_cell_scale project setting can be set to a lower value
to increase the detail of the rasterization grid (with 0.01 being the smallest cell size possible).
If edge merge errors still persist with the lowest possible rasterization scale value,
the error may be caused by overlap: two navmeshes are stacked on top of each other, causing geometry conflict.

### Physics

Note

When the 3D physics engine is set to Jolt Physics, you will now always have overlaps between Area3D and static
bodies reported by default, as the physics/jolt_physics_3d/simulation/areas_detect_static_bodies project setting
has been removed (GH-105746 [https://github.com/godotengine/godot/pull/105746]). If you still want such overlaps to be ignored, you will need to change the collision mask
or layer of either the Area3D or the static body instead.

### Text

Note

In GDScript, calls to functions RichTextLabel::add_image and RichTextLabel::update_image will continue to work,
but the size_in_percent argument will now be used as the value for width_in_percent and height_in_percent
will default to false (GH-107347 [https://github.com/godotengine/godot/pull/107347]). To restore the previous behavior, you can explicitly set height_in_percent
to the same value you were passing as size_in_percent.


---

# Upgrading from Godot 4.5 to Godot 4.6

For most games and apps made with 4.5 it should be relatively safe to migrate to 4.6.
This page intends to cover everything you need to pay attention to when migrating
your project.

## Breaking changes

If you are migrating from 4.5 to 4.6, the breaking changes listed here might
affect you. Changes are grouped by areas/systems.

This article indicates whether each breaking change affects GDScript and whether
the C# breaking change is binary compatible or source compatible:

- Binary compatible - Existing binaries will load and execute successfully without
recompilation, and the run-time behavior won't change.
- Source compatible - Source code will compile successfully without changes when
upgrading Godot.

### Core

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
FileAccess |  |  |  |
Method create_temp changes mode_flags parameter type from int to FileAccess.ModeFlags | ✔️ | ✔️ | ✔️ | GH-114053 [https://github.com/godotengine/godot/pull/114053]
Method get_as_text removes skip_cr parameter | ✔️ | ✔️ | ✔️ | GH-110867 [https://github.com/godotengine/godot/pull/110867]
Performance |  |  |  |
Method add_custom_monitor adds a new type optional parameter | ✔️ | ✔️ | ✔️ | GH-110433 [https://github.com/godotengine/godot/pull/110433]

### Animation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AnimationPlayer |  |  |  |
Property assigned_animation changes type from String to StringName | ✔️ | ❌ | ❌ | GH-110767 [https://github.com/godotengine/godot/pull/110767]
Property autoplay changes type from String to StringName | ✔️ | ❌ | ❌ | GH-110767 [https://github.com/godotengine/godot/pull/110767]
Property current_animation changes type from String to StringName | ✔️ | ❌ | ❌ | GH-110767 [https://github.com/godotengine/godot/pull/110767]
Method get_queue changes return type from PackedStringArray to StringName[] | ✔️ | ❌ | ❌ | GH-110767 [https://github.com/godotengine/godot/pull/110767]
Signal current_animation_changed changes name parameter type from String to StringName | ✔️ | ❌ | ❌ | GH-110767 [https://github.com/godotengine/godot/pull/110767]

### 3D

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
SpringBoneSimulator3D |  |  |  |
Method get_end_bone_direction changes return type from SpringBoneSimulator3D.BoneDirection to SkeletonModifier3D.BoneDirection | ✔️ | ❌ | ✔️ | GH-110120 [https://github.com/godotengine/godot/pull/110120]
Method get_joint_rotation_axis changes return type from SpringBoneSimulator3D.RotationAxis to SkeletonModifier3D.RotationAxis | ✔️ | ❌ | ✔️ | GH-110120 [https://github.com/godotengine/godot/pull/110120]
Method get_rotation_axis changes return type from SpringBoneSimulator3D.RotationAxis to SkeletonModifier3D.RotationAxis | ✔️ | ❌ | ✔️ | GH-110120 [https://github.com/godotengine/godot/pull/110120]
Method set_end_bone_direction changes bone_direction parameter type from SpringBoneSimulator3D.BoneDirection to SkeletonModifier3D.BoneDirection | ✔️ | ❌ | ✔️ | GH-110120 [https://github.com/godotengine/godot/pull/110120]
Method set_joint_rotation_axis changes axis parameter type from SpringBoneSimulator3D.RotationAxis to SkeletonModifier3D.RotationAxis | ✔️ | ❌ | ✔️ | GH-110120 [https://github.com/godotengine/godot/pull/110120]
Method set_rotation_axis changes axis parameter type from SpringBoneSimulator3D.RotationAxis to SkeletonModifier3D.RotationAxis | ✔️ | ❌ | ✔️ | GH-110120 [https://github.com/godotengine/godot/pull/110120]

### Rendering

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
DisplayServer |  |  |  |
Method accessibility_create_sub_text_edit_elements adds a new is_last_line optional parameter | ✔️ | ✔️ | ✔️ | GH-113459 [https://github.com/godotengine/godot/pull/113459]
Method tts_speak changes utterance_id parameter type metadata from int32 to int64 | ✔️ | ✔️ | ✔️ | GH-112379 [https://github.com/godotengine/godot/pull/112379]

### GUI nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Control |  |  |  |
Method grab_focus adds a new hide_focus optional parameter | ✔️ | ✔️ | ✔️ | GH-110250 [https://github.com/godotengine/godot/pull/110250]
Method has_focus adds a new ignore_hidden_focus optional parameter | ✔️ | ✔️ | ✔️ | GH-110250 [https://github.com/godotengine/godot/pull/110250]
FileDialog |  |  |  |
Method add_filter adds a new mime_type optional parameter | ✔️ | ✔️ | ✔️ | GH-111439 [https://github.com/godotengine/godot/pull/111439]
LineEdit |  |  |  |
Method edit adds a new hide_focus optional parameter | ✔️ | ✔️ | ✔️ | GH-111117 [https://github.com/godotengine/godot/pull/111117]
SplitContainer |  |  |  |
Method clamp_split_offset adds a new priority_index optional parameter | ✔️ | ✔️ | ✔️ | GH-90411 [https://github.com/godotengine/godot/pull/90411]

### Networking

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
StreamPeerTCP |  |  |  |
Method disconnect_from_host moved to base class StreamPeerSocket | ✔️ | ✔️ | ✔️ | GH-107954 [https://github.com/godotengine/godot/pull/107954]
Method get_status moved to base class StreamPeerSocket | ✔️ | ❌ | ✔️ | GH-107954 [https://github.com/godotengine/godot/pull/107954]
Method poll moved to base class StreamPeerSocket | ✔️ | ✔️ | ✔️ | GH-107954 [https://github.com/godotengine/godot/pull/107954]
TCPServer |  |  |  |
Method is_connection_available moved to base class SocketServer | ✔️ | ✔️ | ✔️ | GH-107954 [https://github.com/godotengine/godot/pull/107954]
Method is_listening moved to base class SocketServer | ✔️ | ✔️ | ✔️ | GH-107954 [https://github.com/godotengine/godot/pull/107954]
Method stop moved to base class SocketServer | ✔️ | ✔️ | ✔️ | GH-107954 [https://github.com/godotengine/godot/pull/107954]

### OpenXR

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
OpenXRExtensionWrapper |  |  |  |
Method _get_requested_extensions adds a new xr_version parameter | ❌ | ❌ | ❌ | GH-109302 [https://github.com/godotengine/godot/pull/109302]
Method _set_instance_create_info_and_get_next_pointer adds  a new xr_version parameter | N/A | N/A | N/A | GH-109302 [https://github.com/godotengine/godot/pull/109302]

Note

The OpenXRExtensionWrapper type is intended to be subclassed from GDExtensions. The method _set_instance_create_info_and_get_next_pointer
has a void* parameter so it's not exposed to scripting.

### Editor

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
EditorExportPreset |  |  |  |
Method get_script_export_mode changes return type from int to EditorExportPreset.ScriptExportMode | ✔️ | ❌ | ❌ | GH-107167 [https://github.com/godotengine/godot/pull/107167]
EditorFileDialog |  |  |  |
Method add_filter moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method add_option moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method add_side_menu removed | ❌ | ❌ | ❌ | GH-111162 [https://github.com/godotengine/godot/pull/111162]
Method clear_filename_filter moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method clear_filters moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method get_filename_filter moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method get_line_edit moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method get_option_default moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method get_option_name moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method get_option_values moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method get_selected_options moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method get_vbox moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method invalidate moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method popup_file_dialog moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method set_filename_filter moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method set_option_default moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method set_option_name moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Method set_option_values moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property access moved to base class FileDialog | ✔️ | ❌ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property current_dir moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property current_file moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property current_path moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property display_mode moved to base class FileDialog | ✔️ | ❌ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property file_mode moved to base class FileDialog | ✔️ | ❌ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property filters moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property option_count moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Property show_hidden_files moved to base class FileDialog | ✔️ | ✔️ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Signal dir_selected moved to base class FileDialog | ✔️ | ❌ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Signal filename_filter_changed moved to base class FileDialog | ✔️ | ❌ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Signal file_selected moved to base class FileDialog | ✔️ | ❌ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]
Signal files_selected moved to base class FileDialog | ✔️ | ❌ | ✔️ | GH-111212 [https://github.com/godotengine/godot/pull/111212]

## Behavior changes

### Android

Note

The source sets configuration for Android export templates has been updated to match
the default Android Studio project structure (GH-110829 [https://github.com/godotengine/godot/pull/110829]). This affects the directory
layout of the Android project:

- Files previously in [Project root]/android/build/src/ are now in [Project root]/android/build/src/main/java/.
- Android manifest file and assets directory have been moved to src/main/ subdirectories.

For example, GodotApp.java moved from src/com/godot/game/GodotApp.java to
src/main/java/com/godot/game/GodotApp.java.

### Core

Note

The TSCN file format has changed in two ways in Godot 4.6:

- load_steps is no longer written in scene files (GH-103352 [https://github.com/godotengine/godot/pull/103352]).
This attribute wasn't used by the editor.
- Unique node IDs are now saved to scene files to help track nodes when
they are moved or renamed (GH-106837 [https://github.com/godotengine/godot/pull/106837]). This makes scene refactoring significantly more robust.

The changes are backwards-compatible and forwards-compatible, which means
scenes saved in Godot 4.5 can still be loaded in Godot 4.6 and vice-versa
(notwithstanding other incompatible changes performed in the scene itself).

As a result, when saving a scene that was last edited in Godot 4.5 in Godot
4.6, significant diffs will occur in version control programs. These diffs are
expected.

As a reminder, you can upgrade all files in a project to the latest format
using Project > Tools > Upgrade Project Files... in the editor,
then committing the changes to version control.
This allows you to avoid large diffs later on when editing scenes.

### Rendering

Note

The default blend mode for Glow is now Screen, which looks more correct
but is significantly brighter than the previous Soft Light mode (GH-110671 [https://github.com/godotengine/godot/pull/110671]).

Several other glow defaults were changed to ensure the glow didn't
become too strong, but you will likely need to tweak glow properties
in Environment after upgrading.

In addition, glow's Soft Light blend mode now always behaves as it did
previously with use_hdr_2d, regardless of the Viewport's use_hdr_2d
setting (GH-109971 [https://github.com/godotengine/godot/pull/109971]).

When using the Mobile renderer, the rewritten glow effect will look
significantly different to the previous one for performance reasons
(GH-110077 [https://github.com/godotengine/godot/pull/110077]). You may need to further adjust glow settings in Environment
to achieve a similar look to before.

Note

Volumetric fog blending has been changed to be more physically accurate
(GH-112494 [https://github.com/godotengine/godot/pull/112494]). This will cause volumetric fog to appear brighter in most
scenes.

To compensate for this, you will need to decrease volumetric fog density or
brightness in Environment, or decrease the Volumetric Fog Energy
property on specific lights.

### Navigation

Note

AStar2D.get_point_path, AStar3D.get_point_path, AStarGrid2D.get_id_path and AStarGrid2D.get_point_path will now return an
empty path when from_id is a disabled/solid point (GH-113988 [https://github.com/godotengine/godot/pull/113988]).

## Changed defaults

The following default values have been changed. If your project relies on the previous defaults,
you may need to explicitly set them to the old values.

Note

The default rendering driver on Windows for newly created projects is now D3D12 (GH-113213 [https://github.com/godotengine/godot/pull/113213]).
This can be changed in Project Settings under rendering/rendering_device/driver.windows.

Note

The default 3D physics engine for newly created projects is now Jolt Physics (GH-105737 [https://github.com/godotengine/godot/pull/105737]).
This can be changed in Project Settings under physics/3d/physics_engine.

### 3D

Member | Old Value | New Value | Introduced
MeshInstance3D |  |  |
Property skeleton | NodePath("..") | NodePath("") | GH-112267 [https://github.com/godotengine/godot/pull/112267]

Note

The default value of skeleton has changed. Enable animation/compatibility/default_parent_skeleton_in_mesh_instance_3d in Project Settings
if the old behavior is needed for compatibility.

### Rendering

Member | Old Value | New Value | Introduced
ProjectSettings |  |  |
Property rendering/reflections/sky_reflections/roughness_layers | 8 | 7 | GH-107902 [https://github.com/godotengine/godot/pull/107902]
Property rendering/rendering_device/d3d12/agility_sdk_version | 613 | 618 | GH-114043 [https://github.com/godotengine/godot/pull/114043]
Environment |  |  |
Property glow_blend_mode | 2 | 1 | GH-110671 [https://github.com/godotengine/godot/pull/110671]
Property glow_intensity | 0.8 | 0.3 | GH-110671 [https://github.com/godotengine/godot/pull/110671]
Property glow_levels/2 | 0.0 | 0.8 | GH-110671 [https://github.com/godotengine/godot/pull/110671]
Property glow_levels/3 | 1.0 | 0.4 | GH-110671 [https://github.com/godotengine/godot/pull/110671]
Property glow_levels/4 | 0.0 | 0.1 | GH-110671 [https://github.com/godotengine/godot/pull/110671]
Property glow_levels/5 | 1.0 | 0.0 | GH-110671 [https://github.com/godotengine/godot/pull/110671]
Property ssr_depth_tolerance | 0.2 | 0.5 | GH-111210 [https://github.com/godotengine/godot/pull/111210]

### GUI nodes

Property/Parameter | Old Value | New Value | Introduced
PopupMenu |  |  |
Property submenu_popup_delay | 0.3 | 0.2 | GH-110256 [https://github.com/godotengine/godot/pull/110256]
ResourceImporterCSVTranslation |  |  |
Property compress | true | 1 | GH-112073 [https://github.com/godotengine/godot/pull/112073]


---

# Upgrading from Godot 4.6 to Godot 4.7

For most games and apps made with 4.6 it should be relatively safe to migrate to 4.7.
This page intends to cover everything you need to pay attention to when migrating
your project.

## Breaking changes

If you are migrating from 4.6 to 4.7, the breaking changes listed here might
affect you. Changes are grouped by areas/systems.

This article indicates whether each breaking change affects GDScript and whether
the C# breaking change is binary compatible or source compatible:

- Binary compatible - Existing binaries will load and execute successfully without
recompilation, and the runtime behavior won't change.
- Source compatible - Source code will compile successfully without changes when
upgrading Godot.

### Core

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Object |  |  |  |
Method is_class changes class parameter type from String to StringName | ✔️ | ✔️ | ✔️ | GH-118582 [https://github.com/godotengine/godot/pull/118582]
ZIPPacker |  |  |  |
Method start_file adds new permissions and modified_time optional parameters | ✔️ | ✔️ | ✔️ | GH-115946 [https://github.com/godotengine/godot/pull/115946]
OptimizedTranslation |  |  |  |
Method generate changes return type from void to bool | ✔️ | ❌ | ✔️ | GH-119563 [https://github.com/godotengine/godot/pull/119563]

### 2D

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
CPUParticles2D |  |  |  |
Method request_particles_process adds new process_time_residual optional parameter | ✔️ | ✔️ | ✔️ | GH-109142 [https://github.com/godotengine/godot/pull/109142]
GPUParticles2D |  |  |  |
Method request_particles_process adds new process_time_residual optional parameter | ✔️ | ✔️ | ✔️ | GH-109142 [https://github.com/godotengine/godot/pull/109142]

### 3D

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
CPUParticles3D |  |  |  |
Method request_particles_process adds new process_time_residual optional parameter | ✔️ | ✔️ | ✔️ | GH-109142 [https://github.com/godotengine/godot/pull/109142]
GPUParticles3D |  |  |  |
Method request_particles_process adds new process_time_residual optional parameter | ✔️ | ✔️ | ✔️ | GH-109142 [https://github.com/godotengine/godot/pull/109142]

### GUI nodes

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Control |  |  |  |
Property accessibility_live changes type from DisplayServer.AccessibilityLiveMode to AccessibilityServer.AccessibilityLiveMode | ✔️ | ❌ | ❌ | GH-116839 [https://github.com/godotengine/godot/pull/116839]
RichTextLabel |  |  |  |
Enum field ImageUpdateMask.UPDATE_WIDTH_IN_PERCENT renamed to ImageUpdateMask.UPDATE_WIDTH_UNIT | ❌ | ✔️ | ❌ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method add_image changes width parameter type from int to float | ✔️ | ✔️ | ✔️ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method add_image changes height parameter type from int to float | ✔️ | ✔️ | ✔️ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method add_image renames width_in_percent parameter to width_unit and changes type from bool to RichTextLabel.ImageUnit | ✔️ | ✔️ | ❌ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method add_image renames height_in_percent parameter to height_unit and changes type from bool to RichTextLabel.ImageUnit | ✔️ | ✔️ | ❌ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method update_image changes width parameter type from int to float | ✔️ | ✔️ | ✔️ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method update_image changes height parameter type from int to float | ✔️ | ✔️ | ✔️ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method update_image renames width_in_percent parameter to width_unit and changes type from bool to RichTextLabel.ImageUnit | ✔️ | ✔️ | ❌ | GH-112617 [https://github.com/godotengine/godot/pull/112617]
Method update_image renames height_in_percent parameter to height_unit and changes type from bool to RichTextLabel.ImageUnit | ✔️ | ✔️ | ❌ | GH-112617 [https://github.com/godotengine/godot/pull/112617]

### Text

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Font |  |  |  |
Method find_variation adds new palette_index and custom_colors optional parameters | ✔️ | ✔️ | ✔️ | GH-117149 [https://github.com/godotengine/godot/pull/117149]
TreeItem |  |  |  |
Method select adds new set_as_cursor optional parameter | ✔️ | ✔️ | ✔️ | GH-119367 [https://github.com/godotengine/godot/pull/119367]

### Rendering

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Image |  |  |  |
Method save_exr adds new color_image and max_linear_value optional parameters | ✔️ | ✔️ | ✔️ | GH-117800 [https://github.com/godotengine/godot/pull/117800]
Method save_exr_to_buffer adds new color_image and max_linear_value optional parameters | ✔️ | ✔️ | ✔️ | GH-117800 [https://github.com/godotengine/godot/pull/117800]
ImageTexture |  |  |  |
Method get_format moved to base class Texture2D | ✔️ | ✔️ | ✔️ | GH-109004 [https://github.com/godotengine/godot/pull/109004]
PortableCompressedTexture2D |  |  |  |
Method get_format moved to base class Texture2D | ✔️ | ✔️ | ✔️ | GH-109004 [https://github.com/godotengine/godot/pull/109004]
RenderingServer |  |  |  |
Method particles_request_process_time renames time parameter to process_time and adds new process_time_residual optional parameter | ✔️ | ✔️ | ❌ | GH-109142 [https://github.com/godotengine/godot/pull/109142]
Method viewport_set_size adds new view_count optional parameter | ✔️ | ✔️ | ✔️ | GH-115799 [https://github.com/godotengine/godot/pull/115799]

### Animation

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
Animation |  |  |  |
Property length changes type metadata from float to double | ✔️ | ❌ | ❌ | GH-116394 [https://github.com/godotengine/godot/pull/116394]
AnimationNodeBlendSpace1D |  |  |  |
Method add_blend_point adds new name optional parameter | ✔️ | ✔️ | ✔️ | GH-110369 [https://github.com/godotengine/godot/pull/110369]
AnimationNodeBlendSpace2D |  |  |  |
Method add_blend_point adds new name optional parameter | ✔️ | ✔️ | ✔️ | GH-110369 [https://github.com/godotengine/godot/pull/110369]

### Physics

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
PhysicsServer2D |  |  |  |
Method body_set_shape_as_one_way_collision adds new direction optional parameter | ✔️ | ✔️ | ✔️ | GH-104736 [https://github.com/godotengine/godot/pull/104736]
PhysicsServer2DExtension |  |  |  |
Method _body_set_shape_as_one_way_collision adds new direction parameter | ❌ | ❌ | ❌ | GH-104736 [https://github.com/godotengine/godot/pull/104736]

### Audio

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
AudioEffectSpectrumAnalyzer |  |  |  |
Property tap_back_pos removed | ❌ | ❌ | ❌ | GH-114355 [https://github.com/godotengine/godot/pull/114355]

### XR

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
OpenXRExtensionWrapper |  |  |  |
Method _on_register_metadata adds new interaction_profile_metadata parameter | ❌ | ❌ | ❌ | GH-117399 [https://github.com/godotengine/godot/pull/117399]
OpenXRSpatialAnchorCapability |  |  |  |
Method create_new_anchor adds new next optional parameter | ✔️ | ✔️ | ✔️ | GH-118128 [https://github.com/godotengine/godot/pull/118128]

### Editor

Change | GDScript Compatible | C# Binary Compatible | C# Source Compatible | Introduced
EditorSceneFormatImporter |  |  |  |
Constant IMPORT_ANIMATION moved to enum ImportFlags | ✔️ | ✔️ | ❌ | GH-115788 [https://github.com/godotengine/godot/pull/115788]
Constant IMPORT_DISCARD_MESHES_AND_MATERIALS moved to enum ImportFlags | ✔️ | ✔️ | ❌ | GH-115788 [https://github.com/godotengine/godot/pull/115788]
Constant IMPORT_FAIL_ON_MISSING_DEPENDENCIES moved to enum ImportFlags | ✔️ | ✔️ | ❌ | GH-115788 [https://github.com/godotengine/godot/pull/115788]
Constant IMPORT_FORCE_DISABLE_MESH_COMPRESSION moved to enum ImportFlags | ✔️ | ✔️ | ❌ | GH-115788 [https://github.com/godotengine/godot/pull/115788]
Constant IMPORT_GENERATE_TANGENT_ARRAYS moved to enum ImportFlags | ✔️ | ✔️ | ❌ | GH-115788 [https://github.com/godotengine/godot/pull/115788]
Constant IMPORT_SCENE moved to enum ImportFlags | ✔️ | ✔️ | ❌ | GH-115788 [https://github.com/godotengine/godot/pull/115788]
Constant IMPORT_USE_NAMED_SKIN_BINDS moved to enum ImportFlags | ✔️ | ✔️ | ❌ | GH-115788 [https://github.com/godotengine/godot/pull/115788]
EditorVCSInterface |  |  |  |
Method _commit adds new amend parameter | ❌ | ❌ | ❌ | GH-117968 [https://github.com/godotengine/godot/pull/117968]

## Behavior changes

### Rendering

Note

The LinearToSRGB visual shader no longer clamps to the range [0.0, 1.0]
when using the Mobile or Forward+ renderer (GH-113956 [https://github.com/godotengine/godot/pull/113956]).

Note

CanvasItem now avoids adding the antialiasing feather when drawing lines (GH-105122 [https://github.com/godotengine/godot/pull/105122]).
The feather made lines appear thicker than intended, projects that relied on this behavior
will have to be updated to draw a thicker line width.

### Physics

Note

The default area_mask for AudioStreamPlayer was changed from 1 to 0 (disabled) (GH-107679 [https://github.com/godotengine/godot/pull/107679]).
If you use the audio_bus_override feature on Area2D or Area3D, and you
use the AudioStreamPlayer default area_mask (just layer 1 ticked), you will need
to reset the mask to layer 1 — otherwise, the bus overrides will stop working.
If the mask was set to anything except layer 1, it will continue to work as expected.

Note

When using Jolt Physics as the 3D physics engine, WorldBoundaryShape3D will now use the same
convention as Godot when applying WorldBoundaryShape3D.plane.d, resulting in the sign of the plane
distance being interpreted in the opposite way compared to Godot 4.6 (GH-118948 [https://github.com/godotengine/godot/pull/118948]). You will need to flip
the sign yourself to get the same behavior as in Godot 4.6.

Note

When using Jolt Physics as the 3D physics engine, SoftBody3D will no longer default its mass to 0,
which resulted in an automatically calculated weight of 1 kg per point, resulting in a very high total
mass for the body. Now instead it will default to 1 kg for the entire SoftBody3D, same as Godot
Physics (GH-116041 [https://github.com/godotengine/godot/pull/116041]).

Note

When using Jolt Physics as the 3D physics engine, SoftBody3D will now apply
SoftBody3D.linear_stiffness in a way that better matches Godot Physics, and in a way that's more
appropriate in general (GH-116041 [https://github.com/godotengine/godot/pull/116041]). This will affect every SoftBody3D instance in one way or
another, meaning you will need to re-tweak properties like SoftBody3D.linear_stiffness and
SoftBody3D.damping_coefficient to achieve your desired behavior.

Note

When using Jolt Physics as the 3D physics engine, Area3D will now report overlaps with SoftBody3D
from its various signals and methods (GH-114198 [https://github.com/godotengine/godot/pull/114198]). To work around this breaking change, configure your
collision layers/masks such that any undesirable interactions between Area3D and SoftBody3D are
ignored.

### Input

Note

The device IDs for mouse and keyboard were changed from 0 to InputEvent.DEVICE_ID_MOUSE and
InputEvent.DEVICE_ID_KEYBOARD because some joypads may use 0 as their ID (GH-116274 [https://github.com/godotengine/godot/pull/116274]).
Check the input event by type or compare the device ID InputEvent.device to the constants
InputEvent.DEVICE_ID_MOUSE and InputEvent.DEVICE_ID_KEYBOARD instead.

### GDScript

Note

Setting the element of packed arrays no longer calls the setter for the entire packed array property
(GH-113228 [https://github.com/godotengine/godot/pull/113228]).

Note

Methods that inherit from a method with a typed return now inherit the return type as well,
requiring an explicit return statement in the override (GH-115763 [https://github.com/godotengine/godot/pull/115763]).
Add return null to the end of the method to fix the error.

## Changed defaults

The following default values have been changed. If your project uses any of these properties
with their default value, you can achieve a similar behavior to the previous version by manually
setting the values to match the old defaults.

### Animation

Property/Parameter | Old Default | New Default
LookAtModifier3D |  |
Property relative | true | false

### Core

Property/Parameter | Old Default | New Default
ProjectSettings |  |
Property rendering/reflections/sky_reflections/roughness_layers | 7 | 8

### GUI nodes

Property/Parameter | Old Default | New Default
RichTextLabel |  |
Method add_image parameter width_in_percent | false | 0
Method add_image parameter height_in_percent | false | 0
Method update_image parameter width_in_percent | false | 0
Method update_image parameter height_in_percent | false | 0

### Import

Property/Parameter | Old Default | New Default
ResourceImporterDynamicFont |  |
Property hinting | 1 | 3
