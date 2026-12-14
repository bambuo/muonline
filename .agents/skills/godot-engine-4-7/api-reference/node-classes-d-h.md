# Decal

Inherits: VisualInstance3D < Node3D < Node < Object

Node that projects a texture onto a MeshInstance3D.

## Description

Decals are used to project a texture onto a Mesh in the scene. Use Decals to add detail to a scene without affecting the underlying Mesh. They are often used to add weathering to building, add dirt or mud to the ground, or add variety to props. Decals can be moved at any time, making them suitable for things like blob shadows or laser sight dots.

They are made of an AABB and a group of Texture2Ds specifying Color, normal, ORM (ambient occlusion, roughness, metallic), and emission. Decals are projected within their AABB so altering the orientation of the Decal affects the direction in which they are projected. By default, Decals are projected down (i.e. from positive Y to negative Y).

The Texture2Ds associated with the Decal are automatically stored in a texture atlas which is used for drawing the decals so all decals can be drawn at once. Godot uses clustered decals, meaning they are stored in cluster data and drawn when the mesh is drawn, they are not drawn as a post-processing effect after.

Note: Decals cannot affect an underlying material's transparency, regardless of its transparency mode (alpha blend, alpha scissor, alpha hash, opaque pre-pass). This means translucent or transparent areas of a material will remain translucent or transparent even if an opaque decal is applied on them.

Note: Decals are only supported in the Forward+ and Mobile rendering methods, not Compatibility. When using the Mobile rendering method, only 8 decals can be displayed on each mesh resource. Attempting to display more than 8 decals on a single mesh resource will result in decals flickering in and out as the camera moves.

Note: When using the Mobile rendering method, decals will only correctly affect meshes whose visibility AABB intersects with the decal's AABB. If using a shader to deform the mesh in a way that makes it go outside its AABB, GeometryInstance3D.extra_cull_margin must be increased on the mesh. Otherwise, the decal may not be visible on the mesh.

## Properties

float | albedo_mix | 1.0
int | cull_mask | 1048575
float | distance_fade_begin | 40.0
bool | distance_fade_enabled | false
float | distance_fade_length | 10.0
float | emission_energy | 1.0
float | lower_fade | 0.3
Color | modulate | Color(1, 1, 1, 1)
float | normal_fade | 0.0
Vector3 | size | Vector3(2, 2, 2)
Texture2D | texture_albedo |
Texture2D | texture_emission |
Texture2D | texture_normal |
Texture2D | texture_orm |
float | upper_fade | 0.3

## Methods

Texture2D | get_texture(type: DecalTexture) const
void | set_texture(type: DecalTexture, texture: Texture2D)

---

## Enumerations

enum DecalTexture
DecalTexture TEXTURE_ALBEDO = 0

Texture2D corresponding to texture_albedo.

DecalTexture TEXTURE_NORMAL = 1

Texture2D corresponding to texture_normal.

DecalTexture TEXTURE_ORM = 2

Texture2D corresponding to texture_orm.

DecalTexture TEXTURE_EMISSION = 3

Texture2D corresponding to texture_emission.

DecalTexture TEXTURE_MAX = 4

Max size of DecalTexture enum.

---

## Property Descriptions

float albedo_mix = 1.0 

- void set_albedo_mix(value: float)
- float get_albedo_mix()

Blends the albedo Color of the decal with albedo Color of the underlying mesh. This can be set to 0.0 to create a decal that only affects normal or ORM. In this case, an albedo texture is still required as its alpha channel will determine where the normal and ORM will be overridden. See also modulate.

---

int cull_mask = 1048575 

- void set_cull_mask(value: int)
- int get_cull_mask()

Specifies which VisualInstance3D.layers this decal will project on. By default, Decals affect all layers. This is used so you can specify which types of objects receive the Decal and which do not. This is especially useful so you can ensure that dynamic objects don't accidentally receive a Decal intended for the terrain under them.

---

float distance_fade_begin = 40.0 

- void set_distance_fade_begin(value: float)
- float get_distance_fade_begin()

The distance from the camera at which the Decal begins to fade away (in 3D units).

---

bool distance_fade_enabled = false 

- void set_enable_distance_fade(value: bool)
- bool is_distance_fade_enabled()

If true, decals will smoothly fade away when far from the active Camera3D starting at distance_fade_begin. The Decal will fade out over distance_fade_begin + distance_fade_length, after which it will be culled and not sent to the shader at all. Use this to reduce the number of active Decals in a scene and thus improve performance.

---

float distance_fade_length = 10.0 

- void set_distance_fade_length(value: float)
- float get_distance_fade_length()

The distance over which the Decal fades (in 3D units). The Decal becomes slowly more transparent over this distance and is completely invisible at the end. Higher values result in a smoother fade-out transition, which is more suited when the camera moves fast.

---

float emission_energy = 1.0 

- void set_emission_energy(value: float)
- float get_emission_energy()

Energy multiplier for the emission texture. This will make the decal emit light at a higher or lower intensity, independently of the albedo color. See also modulate.

---

float lower_fade = 0.3 

- void set_lower_fade(value: float)
- float get_lower_fade()

Sets the curve over which the decal will fade as the surface gets further from the center of the AABB. Only positive values are valid (negative values will be clamped to 0.0). See also upper_fade.

---

Color modulate = Color(1, 1, 1, 1) 

- void set_modulate(value: Color)
- Color get_modulate()

Changes the Color of the Decal by multiplying the albedo and emission colors with this value. The alpha component is only taken into account when multiplying the albedo color, not the emission color. See also emission_energy and albedo_mix to change the emission and albedo intensity independently of each other.

---

float normal_fade = 0.0 

- void set_normal_fade(value: float)
- float get_normal_fade()

Fades the Decal if the angle between the Decal's AABB and the target surface becomes too large. A value of 0 projects the Decal regardless of angle, a value of 1 limits the Decal to surfaces that are nearly perpendicular.

Note: Setting normal_fade to a value greater than 0.0 has a small performance cost due to the added normal angle computations.

---

Vector3 size = Vector3(2, 2, 2) 

- void set_size(value: Vector3)
- Vector3 get_size()

Sets the size of the AABB used by the decal. All dimensions must be set to a value greater than zero (they will be clamped to 0.001 if this is not the case). The AABB goes from -size/2 to size/2.

Note: To improve culling efficiency of "hard surface" decals, set their upper_fade and lower_fade to 0.0 and set the Y component of the size as low as possible. This will reduce the decals' AABB size without affecting their appearance.

---

Texture2D texture_albedo 

- void set_texture(type: DecalTexture, texture: Texture2D)
- Texture2D get_texture(type: DecalTexture) const

Texture2D with the base Color of the Decal. Either this or the texture_emission must be set for the Decal to be visible. Use the alpha channel like a mask to smoothly blend the edges of the decal with the underlying object.

Note: Unlike BaseMaterial3D whose filter mode can be adjusted on a per-material basis, the filter mode for Decal textures is set globally with ProjectSettings.rendering/textures/decals/filter.

---

Texture2D texture_emission 

- void set_texture(type: DecalTexture, texture: Texture2D)
- Texture2D get_texture(type: DecalTexture) const

Texture2D with the emission Color of the Decal. Either this or the texture_albedo must be set for the Decal to be visible. Use the alpha channel like a mask to smoothly blend the edges of the decal with the underlying object.

Note: Unlike BaseMaterial3D whose filter mode can be adjusted on a per-material basis, the filter mode for Decal textures is set globally with ProjectSettings.rendering/textures/decals/filter.

---

Texture2D texture_normal 

- void set_texture(type: DecalTexture, texture: Texture2D)
- Texture2D get_texture(type: DecalTexture) const

Texture2D with the per-pixel normal map for the decal. Use this to add extra detail to decals.

Note: Unlike BaseMaterial3D whose filter mode can be adjusted on a per-material basis, the filter mode for Decal textures is set globally with ProjectSettings.rendering/textures/decals/filter.

Note: Setting this texture alone will not result in a visible decal, as texture_albedo must also be set. To create a normal-only decal, load an albedo texture into texture_albedo and set albedo_mix to 0.0. The albedo texture's alpha channel will be used to determine where the underlying surface's normal map should be overridden (and its intensity).

---

Texture2D texture_orm 

- void set_texture(type: DecalTexture, texture: Texture2D)
- Texture2D get_texture(type: DecalTexture) const

Texture2D storing ambient occlusion, roughness, and metallic for the decal. Use this to add extra detail to decals.

Note: Unlike BaseMaterial3D whose filter mode can be adjusted on a per-material basis, the filter mode for Decal textures is set globally with ProjectSettings.rendering/textures/decals/filter.

Note: Setting this texture alone will not result in a visible decal, as texture_albedo must also be set. To create an ORM-only decal, load an albedo texture into texture_albedo and set albedo_mix to 0.0. The albedo texture's alpha channel will be used to determine where the underlying surface's ORM map should be overridden (and its intensity).

Note: Due to technical limitations, modifying the underlying surface's roughness using texture_orm does not affect screen-space reflections (Environment.ssr_enabled), reflections from VoxelGI, and reflections from SDFGI (Environment.sdfgi_enabled). Only reflections from ReflectionProbes are affected.

---

float upper_fade = 0.3 

- void set_upper_fade(value: float)
- float get_upper_fade()

Sets the curve over which the decal will fade as the surface gets further from the center of the AABB. Only positive values are valid (negative values will be clamped to 0.0). See also lower_fade.

---

## Method Descriptions

Texture2D get_texture(type: DecalTexture) const 

Returns the Texture2D associated with the specified DecalTexture. This is a convenience method, in most cases you should access the texture directly.

For example, instead of albedo_tex = $Decal.get_texture(Decal.TEXTURE_ALBEDO), use albedo_tex = $Decal.texture_albedo.

One case where this is better than accessing the texture directly is when you want to copy one Decal's textures to another. For example:

```
for i in Decal.TEXTURE_MAX:
    $NewDecal.set_texture(i, $OldDecal.get_texture(i))
```

```
for (int i = 0; i < (int)Decal.DecalTexture.Max; i++)
{
    GetNode("NewDecal").SetTexture(i, GetNode("OldDecal").GetTexture(i));
}
```

---

void set_texture(type: DecalTexture, texture: Texture2D) 

Sets the Texture2D associated with the specified DecalTexture. This is a convenience method, in most cases you should access the texture directly.

For example, instead of $Decal.set_texture(Decal.TEXTURE_ALBEDO, albedo_tex), use $Decal.texture_albedo = albedo_tex.

One case where this is better than accessing the texture directly is when you want to copy one Decal's textures to another. For example:

```
for i in Decal.TEXTURE_MAX:
    $NewDecal.set_texture(i, $OldDecal.get_texture(i))
```

```
for (int i = 0; i < (int)Decal.DecalTexture.Max; i++)
{
    GetNode("NewDecal").SetTexture(i, GetNode("OldDecal").GetTexture(i));
}
```
# DirectionalLight2D

Inherits: Light2D < Node2D < CanvasItem < Node < Object

Directional 2D light from a distance.

## Description

A directional light is a type of Light2D node that models an infinite number of parallel rays covering the entire scene. It is used for lights with strong intensity that are located far away from the scene (for example: to model sunlight or moonlight).

Light is emitted in the +Y direction of the node's global basis. For an unrotated light, this means that the light is emitted downwards. The position of the node is ignored; only the basis is used to determine light direction.

Note: DirectionalLight2D does not support light cull masks (but it supports shadow cull masks). It will always light up 2D nodes, regardless of the 2D node's CanvasItem.light_mask.

## Tutorials

- 2D lights and shadows

## Properties

float | height | 0.0
float | max_distance | 10000.0

---

## Property Descriptions

float height = 0.0 

- void set_height(value: float)
- float get_height()

The height of the light. Used with 2D normal mapping. Ranges from 0 (parallel to the plane) to 1 (perpendicular to the plane).

---

float max_distance = 10000.0 

- void set_max_distance(value: float)
- float get_max_distance()

The maximum distance from the camera center objects can be before their shadows are culled (in pixels). Decreasing this value can prevent objects located outside the camera from casting shadows (while also improving performance). Camera2D.zoom is not taken into account by max_distance, which means that at higher zoom values, shadows will appear to fade out sooner when zooming onto a given point.
# DirectionalLight3D

Inherits: Light3D < VisualInstance3D < Node3D < Node < Object

Directional light from a distance, as from the Sun.

## Description

A directional light is a type of Light3D node that models an infinite number of parallel rays covering the entire scene. It is used for lights with strong intensity that are located far away from the scene to model sunlight or moonlight.

Light is emitted in the -Z direction of the node's global basis. For an unrotated light, this means that the light is emitted forwards, illuminating the front side of a 3D model (see Vector3.FORWARD and Vector3.MODEL_FRONT). The position of the node is ignored; only the basis is used to determine light direction.

## Tutorials

- 3D lights and shadows
- Faking global illumination

## Properties

bool | directional_shadow_blend_splits | false
float | directional_shadow_fade_start | 0.8
float | directional_shadow_max_distance | 100.0
ShadowMode | directional_shadow_mode | 2
float | directional_shadow_pancake_size | 20.0
float | directional_shadow_split_1 | 0.1
float | directional_shadow_split_2 | 0.2
float | directional_shadow_split_3 | 0.5
SkyMode | sky_mode | 0

---

## Enumerations

enum ShadowMode
ShadowMode SHADOW_ORTHOGONAL = 0

Renders the entire scene's shadow map from an orthogonal point of view. This is the fastest directional shadow mode. May result in blurrier shadows on close objects.

ShadowMode SHADOW_PARALLEL_2_SPLITS = 1

Splits the view frustum in 2 areas, each with its own shadow map. This shadow mode is a compromise between SHADOW_ORTHOGONAL and SHADOW_PARALLEL_4_SPLITS in terms of performance.

ShadowMode SHADOW_PARALLEL_4_SPLITS = 2

Splits the view frustum in 4 areas, each with its own shadow map. This is the slowest directional shadow mode.

---

enum SkyMode
SkyMode SKY_MODE_LIGHT_AND_SKY = 0

Makes the light visible in both scene lighting and sky rendering.

SkyMode SKY_MODE_LIGHT_ONLY = 1

Makes the light visible in scene lighting only (including direct lighting and global illumination). When using this mode, the light will not be visible from sky shaders.

SkyMode SKY_MODE_SKY_ONLY = 2

Makes the light visible to sky shaders only. When using this mode the light will not cast light into the scene (either through direct lighting or through global illumination), but can be accessed through sky shaders. This can be useful, for example, when you want to control sky effects without illuminating the scene (during a night cycle, for example).

---

## Property Descriptions

bool directional_shadow_blend_splits = false 

- void set_blend_splits(value: bool)
- bool is_blend_splits_enabled()

If true, shadow detail is sacrificed in exchange for smoother transitions between splits. Enabling shadow blend splitting also has a moderate performance cost. This is ignored when directional_shadow_mode is SHADOW_ORTHOGONAL.

---

float directional_shadow_fade_start = 0.8 

- void set_param(value: float)
- float get_param()

Proportion of directional_shadow_max_distance at which point the shadow starts to fade. At directional_shadow_max_distance, the shadow will disappear. The default value is a balance between smooth fading and distant shadow visibility. If the camera moves fast and the directional_shadow_max_distance is low, consider lowering directional_shadow_fade_start below 0.8 to make shadow transitions less noticeable. On the other hand, if you tuned directional_shadow_max_distance to cover the entire scene, you can set directional_shadow_fade_start to 1.0 to prevent the shadow from fading in the distance (it will suddenly cut off instead).

---

float directional_shadow_max_distance = 100.0 

- void set_param(value: float)
- float get_param()

The maximum distance for shadow splits. Increasing this value will make directional shadows visible from further away, at the cost of lower overall shadow detail and performance (since more objects need to be included in the directional shadow rendering).

---

ShadowMode directional_shadow_mode = 2 

- void set_shadow_mode(value: ShadowMode)
- ShadowMode get_shadow_mode()

The light's shadow rendering algorithm.

---

float directional_shadow_pancake_size = 20.0 

- void set_param(value: float)
- float get_param()

Sets the size of the directional shadow pancake. The pancake offsets the start of the shadow's camera frustum to provide a higher effective depth resolution for the shadow. However, a high pancake size can cause artifacts in the shadows of large objects that are close to the edge of the frustum. Reducing the pancake size can help. Setting the size to 0 turns off the pancaking effect.

---

float directional_shadow_split_1 = 0.1 

- void set_param(value: float)
- float get_param()

The distance from camera to shadow split 1. Relative to directional_shadow_max_distance. Only used when directional_shadow_mode is SHADOW_PARALLEL_2_SPLITS or SHADOW_PARALLEL_4_SPLITS.

---

float directional_shadow_split_2 = 0.2 

- void set_param(value: float)
- float get_param()

The distance from shadow split 1 to split 2. Relative to directional_shadow_max_distance. Only used when directional_shadow_mode is SHADOW_PARALLEL_4_SPLITS.

---

float directional_shadow_split_3 = 0.5 

- void set_param(value: float)
- float get_param()

The distance from shadow split 2 to split 3. Relative to directional_shadow_max_distance. Only used when directional_shadow_mode is SHADOW_PARALLEL_4_SPLITS.

---

SkyMode sky_mode = 0 

- void set_sky_mode(value: SkyMode)
- SkyMode get_sky_mode()

Whether this DirectionalLight3D is visible in the sky, in the scene, or both in the sky and in the scene.
# EditorCommandPalette

Inherits: ConfirmationDialog < AcceptDialog < Window < Viewport < Node < Object

Godot editor's command palette.

## Description

Object that holds all the available Commands and their shortcuts text. These Commands can be accessed through Editor > Command Palette menu.

Command key names use slash delimiters to distinguish sections, for example: "example/command1" then example will be the section name.

```
var command_palette = EditorInterface.get_command_palette()
# external_command is a function that will be called with the command is executed.
var command_callable = Callable(self, "external_command").bind(arguments)
command_palette.add_command("command", "test/command",command_callable)
```

```
EditorCommandPalette commandPalette = EditorInterface.Singleton.GetCommandPalette();
// ExternalCommand is a function that will be called with the command is executed.
Callable commandCallable = new Callable(this, MethodName.ExternalCommand);
commandPalette.AddCommand("command", "test/command", commandCallable)
```

Note: This class shouldn't be instantiated directly. Instead, access the singleton using EditorInterface.get_command_palette().

## Methods

void | add_command(command_name: String, key_name: String, binded_callable: Callable, shortcut_text: String = "None")
void | remove_command(key_name: String)

---

## Method Descriptions

void add_command(command_name: String, key_name: String, binded_callable: Callable, shortcut_text: String = "None") 

Adds a custom command to EditorCommandPalette.

- command_name: String (Name of the Command. This is displayed to the user.)
- key_name: String (Name of the key for a particular Command. This is used to uniquely identify the Command.)
- binded_callable: Callable (Callable of the Command. This will be executed when the Command is selected.)
- shortcut_text: String (Shortcut text of the Command if available.)

---

void remove_command(key_name: String) 

Removes the custom command from EditorCommandPalette.

- key_name: String (Name of the key for a particular Command.)
# EditorDock

Experimental: This class may be changed or removed in future versions.

Inherits: MarginContainer < Container < Control < CanvasItem < Node < Object

Inherited By: FileSystemDock

Dockable container for the editor.

## Description

EditorDock is a Container node that can be docked in one of the editor's dock slots. Docks are added by plugins to provide space for controls related to an EditorPlugin. The editor comes with a few built-in docks, such as the Scene dock, FileSystem dock, etc.

You can add a dock by using EditorPlugin.add_dock(). The dock can be customized by changing its properties.

```gdscript
@tool
extends EditorPlugin
# Dock reference.
var dock
# Plugin initialization.
func _enter_tree():
    dock = EditorDock.new()
    dock.title = "My Dock"
    dock.dock_icon = preload("./dock_icon.png")
    dock.default_slot = EditorDock.DOCK_SLOT_RIGHT_UL
    var dock_content = preload("./dock_content.tscn").instantiate()
    dock.add_child(dock_content)
    add_dock(dock)
# Plugin clean-up.
func _exit_tree():
    remove_dock(dock)
    dock.queue_free()
    dock = null
```

## Tutorials

- Making plugins

## Properties

bool | accessibility_region | true (overrides Container)
BitField[DockLayout] | available_layouts | 5
bool | closable | false
DockSlot | default_slot | -1
Texture2D | dock_icon |
Shortcut | dock_shortcut |
bool | force_show_icon | false
bool | global | true
StringName | icon_name | &""
String | layout_key | ""
String | title | ""
Color | title_color | Color(0, 0, 0, 0)
bool | transient | false

## Methods

void | _load_layout_from_config(config: ConfigFile, section: String) virtual
void | _save_layout_to_config(config: ConfigFile, section: String) virtual const
void | _update_layout(layout: int) virtual
void | close()
void | make_visible()
void | open()

---

## Signals

closed() 

Emitted when the dock is closed with the Close button in the context popup, before it's removed from its parent. See closable.

---

opened() 

Emitted when the dock is opened via the Editor > Editor Docks menu, before it's made visible.

---

## Enumerations

flags DockLayout: 

DockLayout DOCK_LAYOUT_VERTICAL = 1

Allows placing the dock in the vertical dock slots on either side of the editor.

DockLayout DOCK_LAYOUT_HORIZONTAL = 2

Allows placing the dock in the horizontal dock slots at the bottom.

DockLayout DOCK_LAYOUT_FLOATING = 4

Allows making the dock floating (opened as a separate window).

DockLayout DOCK_LAYOUT_ALL = 7

Allows placing the dock in all available slots.

---

enum DockSlot
DockSlot DOCK_SLOT_NONE = -1

The dock is closed.

DockSlot DOCK_SLOT_LEFT_UL = 0

Dock slot, left side, upper-left (empty in default layout).

DockSlot DOCK_SLOT_LEFT_BL = 1

Dock slot, left side, bottom-left (empty in default layout).

DockSlot DOCK_SLOT_LEFT_UR = 2

Dock slot, left side, upper-right (in default layout includes Scene and Import docks).

DockSlot DOCK_SLOT_LEFT_BR = 3

Dock slot, left side, bottom-right (in default layout includes FileSystem and History docks).

DockSlot DOCK_SLOT_RIGHT_UL = 4

Dock slot, right side, upper-left (in default layout includes Inspector, Signal, and Group docks).

DockSlot DOCK_SLOT_RIGHT_BL = 5

Dock slot, right side, bottom-left (empty in default layout).

DockSlot DOCK_SLOT_RIGHT_UR = 6

Dock slot, right side, upper-right (empty in default layout).

DockSlot DOCK_SLOT_RIGHT_BR = 7

Dock slot, right side, bottom-right (empty in default layout).

DockSlot DOCK_SLOT_BOTTOM = 8

Bottom panel.

DockSlot DOCK_SLOT_BOTTOM_L = 9

Dock slot at the bottom, below bottom panel, on the left side.

DockSlot DOCK_SLOT_BOTTOM_R = 10

Dock slot at the bottom, below bottom panel, on the right side.

DockSlot DOCK_SLOT_MAX = 11

Represents the size of the DockSlot enum.

---

## Property Descriptions

BitField[DockLayout] available_layouts = 5 

- void set_available_layouts(value: BitField[DockLayout])
- BitField[DockLayout] get_available_layouts()

The available layouts for this dock, as a bitmask. By default, the dock allows vertical and floating layouts.

---

bool closable = false 

- void set_closable(value: bool)
- bool is_closable()

If true, the dock can be closed with the Close button in the context popup. Docks with global enabled are always closable.

---

DockSlot default_slot = -1 

- void set_default_slot(value: DockSlot)
- DockSlot get_default_slot()

The default dock slot used when adding the dock with EditorPlugin.add_dock().

After the dock is added, it can be moved to a different slot and the editor will automatically remember its position between sessions. If you remove and re-add the dock, it will be reset to default.

---

Texture2D dock_icon 

- void set_dock_icon(value: Texture2D)
- Texture2D get_dock_icon()

The icon for the dock, as a texture. If specified, it will override icon_name.

---

Shortcut dock_shortcut 

- void set_dock_shortcut(value: Shortcut)
- Shortcut get_dock_shortcut()

The shortcut used to open the dock.

---

bool force_show_icon = false 

- void set_force_show_icon(value: bool)
- bool get_force_show_icon()

If true, the dock will always display an icon, regardless of EditorSettings.interface/editor/docks/dock_tab_style or EditorSettings.interface/editor/docks/bottom_dock_tab_style.

---

bool global = true 

- void set_global(value: bool)
- bool is_global()

If true, the dock appears in the Editor > Editor Docks menu and can be closed. Non-global docks can still be closed using close() or when closable is true.

---

StringName icon_name = &"" 

- void set_icon_name(value: StringName)
- StringName get_icon_name()

The icon for the dock, as a name from the EditorIcons theme type in the editor theme. You can find the list of available icons here [https://godot-editor-icons.github.io/].

---

String layout_key = "" 

- void set_layout_key(value: String)
- String get_layout_key()

The key representing this dock in the editor's layout file. If empty, the dock's displayed name will be used instead.

---

String title = "" 

- void set_title(value: String)
- String get_title()

The title of the dock's tab. If empty, the dock's Node.name will be used. If the name is auto-generated (contains @), the first child's name will be used instead.

---

Color title_color = Color(0, 0, 0, 0) 

- void set_title_color(value: Color)
- Color get_title_color()

The color of the dock tab's title. If its alpha is 0.0, the default font color will be used.

---

bool transient = false 

- void set_transient(value: bool)
- bool is_transient()

If true, the dock is not automatically opened or closed when loading an editor layout, only moved. It also can't be opened using a shortcut. This is meant for docks that are opened and closed in specific cases, such as when selecting a TileMap or AnimationTree node.

---

## Method Descriptions

void _load_layout_from_config(config: ConfigFile, section: String) virtual 

Implement this method to handle loading this dock's layout. It's equivalent to EditorPlugin._set_window_layout(). section is a unique section based on layout_key.

---

void _save_layout_to_config(config: ConfigFile, section: String) virtual const 

Implement this method to handle saving this dock's layout. It's equivalent to EditorPlugin._get_window_layout(). section is a unique section based on layout_key.

---

void _update_layout(layout: int) virtual 

Implement this method to handle the layout switching for this dock. layout is one of the DockLayout constants.

```gdscript
func _update_layout(layout):
    box_container.vertical = (layout == DOCK_LAYOUT_VERTICAL)
```

---

void close() 

Closes the dock, making its tab hidden.

---

void make_visible() 

Focuses the dock's tab (or window if it's floating). If the dock was closed, it will be opened. If it's a bottom dock, makes the bottom panel visible.

---

void open() 

Opens the dock. It will appear in the last used dock slot. If the dock has no default slot, it will be opened floating.

Note: This does not focus the dock. If you want to open and focus the dock, use make_visible().
# EditorFileDialog

Inherits: FileDialog < ConfirmationDialog < AcceptDialog < Window < Viewport < Node < Object

A modified version of FileDialog used by the editor.

## Description

EditorFileDialog is a FileDialog tweaked to work in the editor. It automatically handles favorite and recent directory lists, and synchronizes some properties with their corresponding editor settings.

EditorFileDialog will automatically show a native dialog based on the EditorSettings.interface/editor/appearance/use_native_file_dialogs editor setting and ignores FileDialog.use_native_dialog.

Note: EditorFileDialog is invisible by default. To make it visible, call one of the popup_* methods from Window on the node, such as Window.popup_centered_clamped().

Note: On Linux and macOS, sandboxed apps always use native dialogs to access the host file system.

## Properties

bool | disable_overwrite_warning | false

## Methods

void | add_side_menu(menu: Control, title: String = "")

---

## Property Descriptions

bool disable_overwrite_warning = false 

- void set_disable_overwrite_warning(value: bool)
- bool is_overwrite_warning_disabled()

Deprecated: Use FileDialog.overwrite_warning_enabled instead.

If true, the EditorFileDialog will not warn the user before overwriting files.

---

## Method Descriptions

void add_side_menu(menu: Control, title: String = "") 

Deprecated: This feature is no longer supported.

This method is kept for compatibility and does nothing. As an alternative, you can display another dialog after showing the file dialog.
# EditorFileSystem

Inherits: Node < Object

Resource filesystem, as the editor sees it.

## Description

This object holds information of all resources in the filesystem, their types, etc.

Note: This class shouldn't be instantiated directly. Instead, access the singleton using EditorInterface.get_resource_filesystem().

## Methods

String | get_file_type(path: String) const
EditorFileSystemDirectory | get_filesystem()
EditorFileSystemDirectory | get_filesystem_path(path: String)
float | get_scanning_progress() const
bool | is_importing() const
bool | is_scanning() const
void | reimport_files(files: PackedStringArray)
void | scan()
void | scan_sources()
void | update_file(path: String)

---

## Signals

filesystem_changed() 

Emitted if the filesystem changed.

---

resources_reimported(resources: PackedStringArray) 

Emitted if a resource is reimported.

---

resources_reimporting(resources: PackedStringArray) 

Emitted before a resource is reimported.

---

resources_reload(resources: PackedStringArray) 

Emitted if at least one resource is reloaded when the filesystem is scanned.

---

script_classes_updated() 

Emitted when the list of global script classes gets updated.

---

sources_changed(exist: bool) 

Emitted if the source of any imported file changed.

---

## Method Descriptions

String get_file_type(path: String) const 

Returns the resource type of the file, given the full path. This returns a string such as "Resource" or "GDScript", not a file extension such as ".gd".

---

EditorFileSystemDirectory get_filesystem() 

Gets the root directory object.

---

EditorFileSystemDirectory get_filesystem_path(path: String) 

Returns a view into the filesystem at path.

---

float get_scanning_progress() const 

Returns the scan progress for 0 to 1 if the FS is being scanned.

---

bool is_importing() const 

Returns true if resources are currently being imported.

---

bool is_scanning() const 

Returns true if the filesystem is being scanned.

---

void reimport_files(files: PackedStringArray) 

Reimports a set of files. Call this if these files or their .import files were directly edited by script or an external program.

If the file type changed or the file was newly created, use update_file() or scan().

Note: This function blocks until the import is finished. However, the main loop iteration, including timers and Node._process(), will occur during the import process due to progress bar updates. Avoid calls to reimport_files() or scan() while an import is in progress.

---

void scan() 

Scan the filesystem for changes.

---

void scan_sources() 

Check if the source of any imported resource changed.

---

void update_file(path: String) 

Add a file in an existing directory, or schedule file information to be updated on editor restart. Can be used to update text files saved by an external program.

This will not import the file. To reimport, call reimport_files() or scan() methods.
# EditorInspector

Inherits: ScrollContainer < Container < Control < CanvasItem < Node < Object

A control used to edit properties of an object.

## Description

This is the control that implements property editing in the editor's Settings dialogs, the Inspector dock, etc. To get the EditorInspector used in the editor's Inspector dock, use EditorInterface.get_inspector().

EditorInspector will show properties in the same order as the array returned by Object.get_property_list().

If a property's name is path-like (i.e. if it contains forward slashes), EditorInspector will create nested sections for "directories" along the path. For example, if a property is named highlighting/gdscript/node_path_color, it will be shown as "Node Path Color" inside the "GDScript" section nested inside the "Highlighting" section.

If a property has @GlobalScope.PROPERTY_USAGE_GROUP usage, it will group subsequent properties whose name starts with the property's hint string. The group ends when a property does not start with that hint string or when a new group starts. An empty group name effectively ends the current group. EditorInspector will create a top-level section for each group. For example, if a property with group usage is named Collide With and its hint string is collide_with_, a subsequent collide_with_area property will be shown as "Area" inside the "Collide With" section. There is also a special case: when the hint string contains the name of a property, that property is grouped too. This is mainly to help grouping properties like font, font_color and font_size (using the hint string font_).

If a property has @GlobalScope.PROPERTY_USAGE_SUBGROUP usage, a subgroup will be created in the same way as a group, and a second-level section will be created for each subgroup.

Note: Unlike sections created from path-like property names, EditorInspector won't capitalize the name for sections created from groups. So properties with group usage usually use capitalized names instead of snake_cased names.

## Properties

bool | draw_focus_border | true (overrides ScrollContainer)
FocusMode | focus_mode | 2 (overrides Control)
bool | follow_focus | true (overrides ScrollContainer)
ScrollMode | horizontal_scroll_mode | 0 (overrides ScrollContainer)

## Methods

void | collapse_all_folding()
EditorInspector | create_default_inspector(filter_line_edit: LineEdit = null) static
void | edit(object: Object)
void | expand_all_folding()
void | expand_revertable()
Object | get_edited_object()
String | get_selected_path() const
EditorProperty | instantiate_property_editor(object: Object, type: Variant.Type, path: String, hint: PropertyHint, hint_text: String, usage: int, wide: bool = false) static

---

## Signals

edited_object_changed() 

Emitted when the object being edited by the inspector has changed.

---

object_id_selected(id: int) 

Emitted when the Edit button of an Object has been pressed in the inspector. This is mainly used in the remote scene tree Inspector.

---

property_deleted(property: String) 

Emitted when a property is removed from the inspector.

---

property_edited(property: String) 

Emitted when a property is edited in the inspector.

---

property_keyed(property: String, value: Variant, advance: bool) 

Emitted when a property is keyed in the inspector. Properties can be keyed by clicking the "key" icon next to a property when the Animation panel is toggled.

---

property_selected(property: String) 

Emitted when a property is selected in the inspector.

---

property_toggled(property: String, checked: bool) 

Emitted when a boolean property is toggled in the inspector.

Note: This signal is never emitted if the internal autoclear property enabled. Since this property is always enabled in the editor inspector, this signal is never emitted by the editor itself.

---

resource_selected(resource: Resource, path: String) 

Emitted when a resource is selected in the inspector.

---

restart_requested() 

Emitted when a property that requires a restart to be applied is edited in the inspector. This is only used in the Project Settings and Editor Settings.

---

## Method Descriptions

void collapse_all_folding() 

Collapses all foldable sections.

---

EditorInspector create_default_inspector(filter_line_edit: LineEdit = null) static 

Creates an inspector with the same configuration as the one used in the editor's Inspector dock. When passing a LineEdit into filter_line_edit, the inspector will filter its properties based on LineEdit.text whenever LineEdit.text_changed is emitted.

---

void edit(object: Object) 

Shows the properties of the given object in this inspector for editing. To clear the inspector, call this method with null.

Note: If you want to edit an object in the editor's main inspector, use the edit_* methods in EditorInterface instead.

---

void expand_all_folding() 

Expands all foldable sections.

---

void expand_revertable() 

Expands only the foldable sections that contain a revertable (i.e. non-default) property.

---

Object get_edited_object() 

Returns the object currently selected in this inspector.

---

String get_selected_path() const 

Gets the path of the currently selected property.

---

EditorProperty instantiate_property_editor(object: Object, type: Variant.Type, path: String, hint: PropertyHint, hint_text: String, usage: int, wide: bool = false) static 

Creates a property editor that can be used by plugin UI to edit the specified property of an object.
# EditorPlugin

Inherits: Node < Object

Inherited By: GridMapEditorPlugin

Used by the editor to extend its functionality.

## Description

Plugins are used by the editor to extend functionality. The most common types of plugins are those which edit a given node or resource type, import plugins and export plugins. See also EditorScript to add functions to the editor.

Note: Some names in this class contain "left" or "right" (e.g. DOCK_SLOT_LEFT_UL). These APIs assume left-to-right layout, and would be backwards when using right-to-left layout. These names are kept for compatibility reasons.

## Tutorials

- Editor plugins documentation index

## Methods

void | _apply_changes() virtual
bool | _build() virtual
void | _clear() virtual
void | _disable_plugin() virtual
void | _edit(object: Object) virtual
void | _enable_plugin() virtual
void | _forward_3d_draw_over_viewport(viewport_control: Control) virtual
void | _forward_3d_force_draw_over_viewport(viewport_control: Control) virtual
int | _forward_3d_gui_input(viewport_camera: Camera3D, event: InputEvent) virtual
void | _forward_canvas_draw_over_viewport(viewport_control: Control) virtual
void | _forward_canvas_force_draw_over_viewport(viewport_control: Control) virtual
bool | _forward_canvas_gui_input(event: InputEvent) virtual
PackedStringArray | _get_breakpoints() virtual const
Texture2D | _get_plugin_icon() virtual const
String | _get_plugin_name() virtual const
Dictionary | _get_state() virtual const
String | _get_unsaved_status(for_scene: String) virtual const
void | _get_window_layout(configuration: ConfigFile) virtual
bool | _handles(object: Object) virtual const
bool | _has_main_screen() virtual const
void | _make_visible(visible: bool) virtual
PackedStringArray | _run_scene(scene: String, args: PackedStringArray) virtual const
void | _save_external_data() virtual
void | _set_state(state: Dictionary) virtual
void | _set_window_layout(configuration: ConfigFile) virtual
void | add_autoload_singleton(name: String, path: String)
void | add_context_menu_plugin(slot: ContextMenuSlot, plugin: EditorContextMenuPlugin)
Button | add_control_to_bottom_panel(control: Control, title: String, shortcut: Shortcut = null)
void | add_control_to_container(container: CustomControlContainer, control: Control)
void | add_control_to_dock(slot: DockSlot, control: Control, shortcut: Shortcut = null)
void | add_custom_type(type: String, base: String, script: Script, icon: Texture2D)
void | add_debugger_plugin(script: EditorDebuggerPlugin)
void | add_dock(dock: EditorDock)
void | add_export_platform(platform: EditorExportPlatform)
void | add_export_plugin(plugin: EditorExportPlugin)
void | add_import_plugin(importer: EditorImportPlugin, first_priority: bool = false)
void | add_inspector_plugin(plugin: EditorInspectorPlugin)
void | add_node_3d_gizmo_plugin(plugin: EditorNode3DGizmoPlugin)
void | add_resource_conversion_plugin(plugin: EditorResourceConversionPlugin)
void | add_scene_format_importer_plugin(scene_format_importer: EditorSceneFormatImporter, first_priority: bool = false)
void | add_scene_post_import_plugin(scene_import_plugin: EditorScenePostImportPlugin, first_priority: bool = false)
void | add_tool_menu_item(name: String, callable: Callable)
void | add_tool_submenu_item(name: String, submenu: PopupMenu)
void | add_translation_parser_plugin(parser: EditorTranslationParserPlugin)
void | add_undo_redo_inspector_hook_callback(callable: Callable)
EditorInterface | get_editor_interface()
PopupMenu | get_export_as_menu()
String | get_plugin_version() const
ScriptCreateDialog | get_script_create_dialog()
EditorUndoRedoManager | get_undo_redo()
void | hide_bottom_panel()
void | make_bottom_panel_item_visible(item: Control)
void | queue_save_layout()
void | remove_autoload_singleton(name: String)
void | remove_context_menu_plugin(plugin: EditorContextMenuPlugin)
void | remove_control_from_bottom_panel(control: Control)
void | remove_control_from_container(container: CustomControlContainer, control: Control)
void | remove_control_from_docks(control: Control)
void | remove_custom_type(type: String)
void | remove_debugger_plugin(script: EditorDebuggerPlugin)
void | remove_dock(dock: EditorDock)
void | remove_export_platform(platform: EditorExportPlatform)
void | remove_export_plugin(plugin: EditorExportPlugin)
void | remove_import_plugin(importer: EditorImportPlugin)
void | remove_inspector_plugin(plugin: EditorInspectorPlugin)
void | remove_node_3d_gizmo_plugin(plugin: EditorNode3DGizmoPlugin)
void | remove_resource_conversion_plugin(plugin: EditorResourceConversionPlugin)
void | remove_scene_format_importer_plugin(scene_format_importer: EditorSceneFormatImporter)
void | remove_scene_post_import_plugin(scene_import_plugin: EditorScenePostImportPlugin)
void | remove_tool_menu_item(name: String)
void | remove_translation_parser_plugin(parser: EditorTranslationParserPlugin)
void | remove_undo_redo_inspector_hook_callback(callable: Callable)
void | set_dock_tab_icon(control: Control, icon: Texture2D)
void | set_force_draw_over_forwarding_enabled()
void | set_input_event_forwarding_always_enabled()
int | update_overlays() const

---

## Signals

main_screen_changed(screen_name: String) 

Emitted when user changes the workspace (2D, 3D, Script, Game, Asset Store). Also works with custom screens defined by plugins.

---

project_settings_changed() 

Deprecated: Use ProjectSettings.settings_changed instead.

Emitted when any project setting has changed.

---

resource_saved(resource: Resource) 

Emitted when the given resource was saved on disc. See also scene_saved.

---

scene_changed(scene_root: Node) 

Emitted when the scene is changed in the editor. The argument will return the root node of the scene that has just become active. If this scene is new and empty, the argument will be null.

---

scene_closed(filepath: String) 

Emitted when user closes a scene. The argument is a file path to the closed scene.

---

scene_saved(filepath: String) 

Emitted when a scene was saved on disc. The argument is a file path to the saved scene. See also resource_saved.

---

## Enumerations

enum CustomControlContainer
CustomControlContainer CONTAINER_TOOLBAR = 0

Main editor toolbar, next to play buttons.

CustomControlContainer CONTAINER_SPATIAL_EDITOR_MENU = 1

The toolbar that appears when 3D editor is active.

CustomControlContainer CONTAINER_SPATIAL_EDITOR_SIDE_LEFT = 2

Left sidebar of the 3D editor.

CustomControlContainer CONTAINER_SPATIAL_EDITOR_SIDE_RIGHT = 3

Right sidebar of the 3D editor.

CustomControlContainer CONTAINER_SPATIAL_EDITOR_BOTTOM = 4

Bottom panel of the 3D editor.

CustomControlContainer CONTAINER_CANVAS_EDITOR_MENU = 5

The toolbar that appears when 2D editor is active.

CustomControlContainer CONTAINER_CANVAS_EDITOR_SIDE_LEFT = 6

Left sidebar of the 2D editor.

CustomControlContainer CONTAINER_CANVAS_EDITOR_SIDE_RIGHT = 7

Right sidebar of the 2D editor.

CustomControlContainer CONTAINER_CANVAS_EDITOR_BOTTOM = 8

Bottom panel of the 2D editor.

CustomControlContainer CONTAINER_INSPECTOR_BOTTOM = 9

Bottom section of the inspector.

CustomControlContainer CONTAINER_PROJECT_SETTING_TAB_LEFT = 10

Tab of Project Settings dialog, to the left of other tabs.

CustomControlContainer CONTAINER_PROJECT_SETTING_TAB_RIGHT = 11

Tab of Project Settings dialog, to the right of other tabs.

---

enum DockSlot
DockSlot DOCK_SLOT_NONE = -1

The dock is closed.

DockSlot DOCK_SLOT_LEFT_UL = 0

Dock slot, left side, upper-left (empty in default layout).

DockSlot DOCK_SLOT_LEFT_BL = 1

Dock slot, left side, bottom-left (empty in default layout).

DockSlot DOCK_SLOT_LEFT_UR = 2

Dock slot, left side, upper-right (in default layout includes Scene and Import docks).

DockSlot DOCK_SLOT_LEFT_BR = 3

Dock slot, left side, bottom-right (in default layout includes FileSystem dock).

DockSlot DOCK_SLOT_RIGHT_UL = 4

Dock slot, right side, upper-left (in default layout includes Inspector, Node, and History docks).

DockSlot DOCK_SLOT_RIGHT_BL = 5

Dock slot, right side, bottom-left (empty in default layout).

DockSlot DOCK_SLOT_RIGHT_UR = 6

Dock slot, right side, upper-right (empty in default layout).

DockSlot DOCK_SLOT_RIGHT_BR = 7

Dock slot, right side, bottom-right (empty in default layout).

DockSlot DOCK_SLOT_BOTTOM = 8

Bottom panel.

DockSlot DOCK_SLOT_MAX = 9

Represents the size of the DockSlot enum.

---

enum AfterGUIInput
AfterGUIInput AFTER_GUI_INPUT_PASS = 0

Forwards the InputEvent to other EditorPlugins.

AfterGUIInput AFTER_GUI_INPUT_STOP = 1

Prevents the InputEvent from reaching other Editor classes.

AfterGUIInput AFTER_GUI_INPUT_CUSTOM = 2

Pass the InputEvent to other editor plugins except the main Node3D one. This can be used to prevent node selection changes and work with sub-gizmos instead.

---

## Method Descriptions

void _apply_changes() virtual 

This method is called when the editor is about to save the project, switch to another tab, etc. It asks the plugin to apply any pending state changes to ensure consistency.

This is used, for example, in shader editors to let the plugin know that it must apply the shader code being written by the user to the object.

---

bool _build() virtual 

This method is called when the editor is about to run the project. The plugin can then perform required operations before the project runs.

This method must return a boolean. If this method returns false, the project will not run. The run is aborted immediately, so this also prevents all other plugins' _build() methods from running.

---

void _clear() virtual 

Clear all the state and reset the object being edited to zero. This ensures your plugin does not keep editing a currently existing node, or a node from the wrong scene.

---

void _disable_plugin() virtual 

Called by the engine when the user disables the EditorPlugin in the Plugin tab of the project settings window.

---

void _edit(object: Object) virtual 

This function is used for plugins that edit specific object types (nodes or resources). It requests the editor to edit the given object.

object can be null if the plugin was editing an object, but there is no longer any selected object handled by this plugin. It can be used to cleanup editing state.

---

void _enable_plugin() virtual 

Called by the engine when the user enables the EditorPlugin in the Plugin tab of the project settings window.

---

void _forward_3d_draw_over_viewport(viewport_control: Control) virtual 

Called by the engine when the 3D editor's viewport is updated. viewport_control is an overlay on top of the viewport and it can be used for drawing. You can update the viewport manually by calling update_overlays().

```
func _forward_3d_draw_over_viewport(overlay):
    # Draw a circle at the cursor's position.
    overlay.draw_circle(overlay.get_local_mouse_position(), 64, Color.WHITE)
func _forward_3d_gui_input(camera, event):
    if event is InputEventMouseMotion:
        # Redraw the viewport when the cursor is moved.
        update_overlays()
        return EditorPlugin.AFTER_GUI_INPUT_STOP
    return EditorPlugin.AFTER_GUI_INPUT_PASS
```

```
public override void _Forward3DDrawOverViewport(Control viewportControl)
{
    // Draw a circle at the cursor's position.
    viewportControl.DrawCircle(viewportControl.GetLocalMousePosition(), 64, Colors.White);
}
public override EditorPlugin.AfterGuiInput _Forward3DGuiInput(Camera3D viewportCamera, InputEvent @event)
{
    if (@event is InputEventMouseMotion)
    {
        // Redraw the viewport when the cursor is moved.
        UpdateOverlays();
        return EditorPlugin.AfterGuiInput.Stop;
    }
    return EditorPlugin.AfterGuiInput.Pass;
}
```

---

void _forward_3d_force_draw_over_viewport(viewport_control: Control) virtual 

This method is the same as _forward_3d_draw_over_viewport(), except it draws on top of everything. Useful when you need an extra layer that shows over anything else.

You need to enable calling of this method by using set_force_draw_over_forwarding_enabled().

---

int _forward_3d_gui_input(viewport_camera: Camera3D, event: InputEvent) virtual 

Called when there is a root node in the current edited scene, _handles() is implemented, and an InputEvent happens in the 3D viewport. The return value decides whether the InputEvent is consumed or forwarded to other EditorPlugins. See AfterGUIInput for options.

```
# Prevents the InputEvent from reaching other Editor classes.
func _forward_3d_gui_input(camera, event):
    return EditorPlugin.AFTER_GUI_INPUT_STOP
```

```
// Prevents the InputEvent from reaching other Editor classes.
public override EditorPlugin.AfterGuiInput _Forward3DGuiInput(Camera3D camera, InputEvent @event)
{
    return EditorPlugin.AfterGuiInput.Stop;
}
```

This method must return AFTER_GUI_INPUT_PASS in order to forward the InputEvent to other Editor classes.

```
# Consumes InputEventMouseMotion and forwards other InputEvent types.
func _forward_3d_gui_input(camera, event):
    return EditorPlugin.AFTER_GUI_INPUT_STOP if event is InputEventMouseMotion else EditorPlugin.AFTER_GUI_INPUT_PASS
```

```
// Consumes InputEventMouseMotion and forwards other InputEvent types.
public override EditorPlugin.AfterGuiInput _Forward3DGuiInput(Camera3D camera, InputEvent @event)
{
    return @event is InputEventMouseMotion ? EditorPlugin.AfterGuiInput.Stop : EditorPlugin.AfterGuiInput.Pass;
}
```

---

void _forward_canvas_draw_over_viewport(viewport_control: Control) virtual 

Called by the engine when the 2D editor's viewport is updated. viewport_control is an overlay on top of the viewport and it can be used for drawing. You can update the viewport manually by calling update_overlays().

```
func _forward_canvas_draw_over_viewport(overlay):
    # Draw a circle at the cursor's position.
    overlay.draw_circle(overlay.get_local_mouse_position(), 64, Color.WHITE)
func _forward_canvas_gui_input(event):
    if event is InputEventMouseMotion:
        # Redraw the viewport when the cursor is moved.
        update_overlays()
        return true
    return false
```

```
public override void _ForwardCanvasDrawOverViewport(Control viewportControl)
{
    // Draw a circle at the cursor's position.
    viewportControl.DrawCircle(viewportControl.GetLocalMousePosition(), 64, Colors.White);
}
public override bool _ForwardCanvasGuiInput(InputEvent @event)
{
    if (@event is InputEventMouseMotion)
    {
        // Redraw the viewport when the cursor is moved.
        UpdateOverlays();
        return true;
    }
    return false;
}
```

---

void _forward_canvas_force_draw_over_viewport(viewport_control: Control) virtual 

This method is the same as _forward_canvas_draw_over_viewport(), except it draws on top of everything. Useful when you need an extra layer that shows over anything else.

You need to enable calling of this method by using set_force_draw_over_forwarding_enabled().

---

bool _forward_canvas_gui_input(event: InputEvent) virtual 

Called when there is a root node in the current edited scene, _handles() is implemented, and an InputEvent happens in the 2D viewport. If this method returns true, event is intercepted by this EditorPlugin, otherwise event is forwarded to other Editor classes.

```
# Prevents the InputEvent from reaching other Editor classes.
func _forward_canvas_gui_input(event):
    return true
```

```
// Prevents the InputEvent from reaching other Editor classes.
public override bool ForwardCanvasGuiInput(InputEvent @event)
{
    return true;
}
```

This method must return false in order to forward the InputEvent to other Editor classes.

```
# Consumes InputEventMouseMotion and forwards other InputEvent types.
func _forward_canvas_gui_input(event):
    if (event is InputEventMouseMotion):
        return true
    return false
```

```
// Consumes InputEventMouseMotion and forwards other InputEvent types.
public override bool _ForwardCanvasGuiInput(InputEvent @event)
{
    if (@event is InputEventMouseMotion)
    {
        return true;
    }
    return false;
}
```

---

PackedStringArray _get_breakpoints() virtual const 

This is for editors that edit script-based objects. You can return a list of breakpoints in the format (script:line), for example: res://path_to_script.gd:25.

---

Texture2D _get_plugin_icon() virtual const 

Override this method in your plugin to return a Texture2D in order to give it an icon.

For main screen plugins, this appears at the top of the screen, to the right of the "2D", "3D", "Script", "Game", and "Asset Store" buttons.

Ideally, the plugin icon should be white with a transparent background and 16×16 pixels in size.

```
func _get_plugin_icon():
    # You can use a custom icon:
    return preload("res://addons/my_plugin/my_plugin_icon.svg")
    # Or use a built-in icon:
    return EditorInterface.get_editor_theme().get_icon("Node", "EditorIcons")
```

```
public override Texture2D _GetPluginIcon()
{
    // You can use a custom icon:
    return ResourceLoader.Load("res://addons/my_plugin/my_plugin_icon.svg");
    // Or use a built-in icon:
    return EditorInterface.Singleton.GetEditorTheme().GetIcon("Node", "EditorIcons");
}
```

---

String _get_plugin_name() virtual const 

Override this method in your plugin to provide the name of the plugin when displayed in the Godot editor.

For main screen plugins, this appears at the top of the screen, to the right of the "2D", "3D", "Script", "Game", and "Asset Store" buttons.

---

Dictionary _get_state() virtual const 

Override this method to provide a state data you want to be saved, like view position, grid settings, folding, etc. This is used when saving the scene (so state is kept when opening it again) and for switching tabs (so state can be restored when the tab returns). This data is automatically saved for each scene in an editstate file in the editor metadata folder. If you want to store global (scene-independent) editor data for your plugin, you can use _get_window_layout() instead.

Use _set_state() to restore your saved state.

Note: This method should not be used to save important settings that should persist with the project.

Note: You must implement _get_plugin_name() for the state to be stored and restored correctly.

```gdscript
func _get_state():
    var state = { "zoom": zoom, "preferred_color": my_color }
    return state
```

---

String _get_unsaved_status(for_scene: String) virtual const 

Override this method to provide a custom message that lists unsaved changes. The editor will call this method when exiting or when closing a scene, and display the returned string in a confirmation dialog. Return empty string if the plugin has no unsaved changes.

When closing a scene, for_scene is the path to the scene being closed. You can use it to handle built-in resources in that scene.

If the user confirms saving, _save_external_data() will be called, before closing the editor.

```gdscript
func _get_unsaved_status(for_scene):
    if not unsaved:
        return ""
    if for_scene.is_empty():
        return "Save changes in MyCustomPlugin before closing?"
    else:
        return "Scene %s has changes from MyCustomPlugin. Save before closing?" % for_scene.get_file()
func _save_external_data():
    unsaved = false
```

If the plugin has no scene-specific changes, you can ignore the calls when closing scenes:

```gdscript
func _get_unsaved_status(for_scene):
    if not for_scene.is_empty():
        return ""
```

---

void _get_window_layout(configuration: ConfigFile) virtual 

Override this method to provide the GUI layout of the plugin or any other data you want to be stored. This is used to save the project's editor layout when queue_save_layout() is called or the editor layout was changed (for example changing the position of a dock). The data is stored in the editor_layout.cfg file in the editor metadata directory.

Use _set_window_layout() to restore your saved layout.

```gdscript
func _get_window_layout(configuration):
    configuration.set_value("MyPlugin", "window_position", $Window.position)
    configuration.set_value("MyPlugin", "icon_color", $Icon.modulate)
```

---

bool _handles(object: Object) virtual const 

Implement this function if your plugin edits a specific type of object (Resource or Node). If you return true, then you will get the functions _edit() and _make_visible() called when the editor requests them. If you have declared the methods _forward_canvas_gui_input() and _forward_3d_gui_input() these will be called too.

Note: Each plugin should handle only one type of objects at a time. If a plugin handles more types of objects and they are edited at the same time, it will result in errors.

---

bool _has_main_screen() virtual const 

Returns true if this is a main screen editor plugin (it goes in the workspace selector together with 2D, 3D, Script, Game, and Asset Store).

When the plugin's workspace is selected, other main screen plugins will be hidden, but your plugin will not appear automatically. It needs to be added as a child of EditorInterface.get_editor_main_screen() and made visible inside _make_visible().

Use _get_plugin_name() and _get_plugin_icon() to customize the plugin button's appearance.

```gdscript
var plugin_control
func _enter_tree():
    plugin_control = preload("my_plugin_control.tscn").instantiate()
    EditorInterface.get_editor_main_screen().add_child(plugin_control)
    plugin_control.hide()
func _has_main_screen():
    return true
func _make_visible(visible):
    plugin_control.visible = visible
func _get_plugin_name():
    return "My Super Cool Plugin 3000"
func _get_plugin_icon():
    return EditorInterface.get_editor_theme().get_icon("Node", "EditorIcons")
```

---

void _make_visible(visible: bool) virtual 

This function will be called when the editor is requested to become visible. It is used for plugins that edit a specific object type.

Remember that you have to manage the visibility of all your editor controls manually.

---

PackedStringArray _run_scene(scene: String, args: PackedStringArray) virtual const 

This function is called when an individual scene is about to be played in the editor. args is a list of command line arguments that will be passed to the new Godot instance, which will be replaced by the list returned by this function.

```gdscript
func _run_scene(scene, args):
    args.append("--an-extra-argument")
    return args
```

Note: Text that is printed in this method will not be visible in the editor's Output panel unless EditorSettings.run/output/always_clear_output_on_play is false.

---

void _save_external_data() virtual 

This method is called after the editor saves the project or when it's closed. It asks the plugin to save edited external scenes/resources.

---

void _set_state(state: Dictionary) virtual 

Restore the state saved by _get_state(). This method is called when the current scene tab is changed in the editor.

Note: Your plugin must implement _get_plugin_name(), otherwise it will not be recognized and this method will not be called.

```gdscript
func _set_state(data):
    zoom = data.get("zoom", 1.0)
    preferred_color = data.get("my_color", Color.WHITE)
```

---

void _set_window_layout(configuration: ConfigFile) virtual 

Restore the plugin GUI layout and data saved by _get_window_layout(). This method is called for every plugin on editor startup. Use the provided configuration file to read your saved data.

```gdscript
func _set_window_layout(configuration):
    $Window.position = configuration.get_value("MyPlugin", "window_position", Vector2())
    $Icon.modulate = configuration.get_value("MyPlugin", "icon_color", Color.WHITE)
```

---

void add_autoload_singleton(name: String, path: String) 

Adds a script at path to the Autoload list as name.

---

void add_context_menu_plugin(slot: ContextMenuSlot, plugin: EditorContextMenuPlugin) 

Adds a plugin to the context menu. slot is the context menu where the plugin will be added.

Note: A plugin instance can belong only to a single context menu slot.

---

Button add_control_to_bottom_panel(control: Control, title: String, shortcut: Shortcut = null) 

Deprecated: Use add_dock() instead, with EditorDock.default_slot set to DOCK_SLOT_BOTTOM.

Adds a control to the bottom panel (together with Output, Debug, Animation, etc.). Returns a reference to a button that is outside the scene tree. It's up to you to hide/show the button when needed. When your plugin is deactivated, make sure to remove your custom control with remove_control_from_bottom_panel() and free it with Node.queue_free().

shortcut is a shortcut that, when activated, will toggle the bottom panel's visibility. The shortcut object is only set when this control is added to the bottom panel.

Note See the default editor bottom panel shortcuts in the Editor Settings for inspiration. By convention, they all use Alt modifier.

---

void add_control_to_container(container: CustomControlContainer, control: Control) 

Adds a custom control to a container in the editor UI.

Please remember that you have to manage the visibility of your custom controls yourself (and likely hide it after adding it).

When your plugin is deactivated, make sure to remove your custom control with remove_control_from_container() and free it with Node.queue_free().

---

void add_control_to_dock(slot: DockSlot, control: Control, shortcut: Shortcut = null) 

Deprecated: Use add_dock() instead.

Adds the control to a specific dock slot.

If the dock is repositioned and as long as the plugin is active, the editor will save the dock position on further sessions.

When your plugin is deactivated, make sure to remove your custom control with remove_control_from_docks() and free it with Node.queue_free().

Optionally, you can specify a shortcut parameter. When pressed, this shortcut will open and focus the dock.

---

void add_custom_type(type: String, base: String, script: Script, icon: Texture2D) 

Adds a custom type, which will appear in the list of nodes or resources.

When a given node or resource is selected, the base type will be instantiated (e.g. "Node3D", "Control", "Resource"), then the script will be loaded and set to this object.

Note: The base type is the base engine class which this type's class hierarchy inherits, not any custom type parent classes.

You can use the virtual method _handles() to check if your custom object is being edited by checking the script or using the is keyword.

During run-time, this will be a simple object with a script so this function does not need to be called then.

Note: Custom types added this way are not true classes. They are just a helper to create a node with specific script.

---

void add_debugger_plugin(script: EditorDebuggerPlugin) 

Adds a Script as debugger plugin to the Debugger. The script must extend EditorDebuggerPlugin.

---

void add_dock(dock: EditorDock) 

Adds a new dock.

When your plugin is deactivated, make sure to remove your custom dock with remove_dock() and free it with Node.queue_free().

---

void add_export_platform(platform: EditorExportPlatform) 

Registers a new EditorExportPlatform. Export platforms provides functionality of exporting to the specific platform.

---

void add_export_plugin(plugin: EditorExportPlugin) 

Registers a new EditorExportPlugin. Export plugins are used to perform tasks when the project is being exported.

See add_inspector_plugin() for an example of how to register a plugin.

---

void add_import_plugin(importer: EditorImportPlugin, first_priority: bool = false) 

Registers a new EditorImportPlugin. Import plugins are used to import custom and unsupported assets as a custom Resource type.

If first_priority is true, the new import plugin is inserted first in the list and takes precedence over pre-existing plugins.

Note: If you want to import custom 3D asset formats use add_scene_format_importer_plugin() instead.

See add_inspector_plugin() for an example of how to register a plugin.

---

void add_inspector_plugin(plugin: EditorInspectorPlugin) 

Registers a new EditorInspectorPlugin. Inspector plugins are used to extend EditorInspector and provide custom configuration tools for your object's properties.

Note: Always use remove_inspector_plugin() to remove the registered EditorInspectorPlugin when your EditorPlugin is disabled to prevent leaks and an unexpected behavior.

```
const MyInspectorPlugin = preload("res://addons/your_addon/path/to/your/script.gd")
var inspector_plugin = MyInspectorPlugin.new()
func _enter_tree():
    add_inspector_plugin(inspector_plugin)
func _exit_tree():
    remove_inspector_plugin(inspector_plugin)
```

---

void add_node_3d_gizmo_plugin(plugin: EditorNode3DGizmoPlugin) 

Registers a new EditorNode3DGizmoPlugin. Gizmo plugins are used to add custom gizmos to the 3D preview viewport for a Node3D.

See add_inspector_plugin() for an example of how to register a plugin.

---

void add_resource_conversion_plugin(plugin: EditorResourceConversionPlugin) 

Registers a new EditorResourceConversionPlugin. Resource conversion plugins are used to add custom resource converters to the editor inspector.

See EditorResourceConversionPlugin for an example of how to create a resource conversion plugin.

---

void add_scene_format_importer_plugin(scene_format_importer: EditorSceneFormatImporter, first_priority: bool = false) 

Registers a new EditorSceneFormatImporter. Scene importers are used to import custom 3D asset formats as scenes.

If first_priority is true, the new import plugin is inserted first in the list and takes precedence over pre-existing plugins.

---

void add_scene_post_import_plugin(scene_import_plugin: EditorScenePostImportPlugin, first_priority: bool = false) 

Add an EditorScenePostImportPlugin. These plugins allow customizing the import process of 3D assets by adding new options to the import dialogs.

If first_priority is true, the new import plugin is inserted first in the list and takes precedence over pre-existing plugins.

---

void add_tool_menu_item(name: String, callable: Callable) 

Adds a custom menu item to Project > Tools named name. When clicked, the provided callable will be called.

---

void add_tool_submenu_item(name: String, submenu: PopupMenu) 

Adds a custom PopupMenu submenu under Project > Tools > name. Use remove_tool_menu_item() on plugin clean up to remove the menu.

---

void add_translation_parser_plugin(parser: EditorTranslationParserPlugin) 

Registers a custom translation parser plugin for extracting translatable strings from custom files.

---

void add_undo_redo_inspector_hook_callback(callable: Callable) 

Hooks a callback into the undo/redo action creation when a property is modified in the inspector. This allows, for example, to save other properties that may be lost when a given property is modified.

The callback should have 4 arguments: Object undo_redo, Object modified_object, String property and Variant new_value. They are, respectively, the UndoRedo object used by the inspector, the currently modified object, the name of the modified property and the new value the property is about to take.

---

EditorInterface get_editor_interface() 

Deprecated: EditorInterface is a global singleton and can be accessed directly by its name.

Returns the EditorInterface singleton instance.

---

PopupMenu get_export_as_menu() 

Returns the PopupMenu under Scene > Export As....

---

String get_plugin_version() const 

Provide the version of the plugin declared in the plugin.cfg config file.

---

ScriptCreateDialog get_script_create_dialog() 

Gets the Editor's dialog used for making scripts.

Note: Users can configure it before use.

Warning: Removing and freeing this node will render a part of the editor useless and may cause a crash.

---

EditorUndoRedoManager get_undo_redo() 

Gets the undo/redo object. Most actions in the editor can be undoable, so use this object to make sure this happens when it's worth it.

---

void hide_bottom_panel() 

Minimizes the bottom panel.

---

void make_bottom_panel_item_visible(item: Control) 

Makes a specific item in the bottom panel visible.

---

void queue_save_layout() 

Queue save the project's editor layout.

---

void remove_autoload_singleton(name: String) 

Removes an Autoload name from the list.

---

void remove_context_menu_plugin(plugin: EditorContextMenuPlugin) 

Removes the specified context menu plugin.

---

void remove_control_from_bottom_panel(control: Control) 

Deprecated: Use remove_dock() instead.

Removes the control from the bottom panel. You have to manually Node.queue_free() the control.

---

void remove_control_from_container(container: CustomControlContainer, control: Control) 

Removes the control from the specified container. You have to manually Node.queue_free() the control.

---

void remove_control_from_docks(control: Control) 

Deprecated: Use remove_dock() instead.

Removes the control from the dock. You have to manually Node.queue_free() the control.

---

void remove_custom_type(type: String) 

Removes a custom type added by add_custom_type().

---

void remove_debugger_plugin(script: EditorDebuggerPlugin) 

Removes the debugger plugin with given script from the Debugger.

---

void remove_dock(dock: EditorDock) 

Removes dock from the available docks. You should manually call Node.queue_free() to free it.

---

void remove_export_platform(platform: EditorExportPlatform) 

Removes an export platform registered by add_export_platform().

---

void remove_export_plugin(plugin: EditorExportPlugin) 

Removes an export plugin registered by add_export_plugin().

---

void remove_import_plugin(importer: EditorImportPlugin) 

Removes an import plugin registered by add_import_plugin().

---

void remove_inspector_plugin(plugin: EditorInspectorPlugin) 

Removes an inspector plugin registered by add_inspector_plugin().

---

void remove_node_3d_gizmo_plugin(plugin: EditorNode3DGizmoPlugin) 

Removes a gizmo plugin registered by add_node_3d_gizmo_plugin().

---

void remove_resource_conversion_plugin(plugin: EditorResourceConversionPlugin) 

Removes a resource conversion plugin registered by add_resource_conversion_plugin().

---

void remove_scene_format_importer_plugin(scene_format_importer: EditorSceneFormatImporter) 

Removes a scene format importer registered by add_scene_format_importer_plugin().

---

void remove_scene_post_import_plugin(scene_import_plugin: EditorScenePostImportPlugin) 

Remove the EditorScenePostImportPlugin, added with add_scene_post_import_plugin().

---

void remove_tool_menu_item(name: String) 

Removes a menu name from Project > Tools.

---

void remove_translation_parser_plugin(parser: EditorTranslationParserPlugin) 

Removes a custom translation parser plugin registered by add_translation_parser_plugin().

---

void remove_undo_redo_inspector_hook_callback(callable: Callable) 

Removes a callback previously added by add_undo_redo_inspector_hook_callback().

---

void set_dock_tab_icon(control: Control, icon: Texture2D) 

Deprecated: Use EditorDock.dock_icon instead.

Sets the tab icon for the given control in a dock slot. Setting to null removes the icon.

---

void set_force_draw_over_forwarding_enabled() 

Enables calling of _forward_canvas_force_draw_over_viewport() for the 2D editor and _forward_3d_force_draw_over_viewport() for the 3D editor when their viewports are updated. You need to call this method only once and it will work permanently for this plugin.

---

void set_input_event_forwarding_always_enabled() 

Use this method if you always want to receive inputs from 3D view screen inside _forward_3d_gui_input(). It might be especially usable if your plugin will want to use raycast in the scene.

---

int update_overlays() const 

Updates the overlays of the 2D and 3D editor viewport. Causes methods _forward_canvas_draw_over_viewport(), _forward_canvas_force_draw_over_viewport(), _forward_3d_draw_over_viewport() and _forward_3d_force_draw_over_viewport() to be called.
# EditorProperty

Inherits: Container < Control < CanvasItem < Node < Object

Custom control for editing properties that can be added to the EditorInspector.

## Description

A custom control for editing properties that can be added to the EditorInspector. It is added via EditorInspectorPlugin.

## Properties

bool | checkable | false
bool | checked | false
bool | deletable | false
bool | draw_background | true
bool | draw_label | true
bool | draw_warning | false
FocusMode | focus_mode | 3 (overrides Control)
bool | keying | false
String | label | ""
float | name_split_ratio | 0.5
bool | read_only | false
bool | selectable | true
bool | use_folding | false

## Methods

void | _set_read_only(read_only: bool) virtual
void | _update_property() virtual
void | add_focusable(control: Control)
void | deselect()
void | emit_changed(property: StringName, value: Variant, field: StringName = &"", changing: bool = false)
Object | get_edited_object()
StringName | get_edited_property() const
bool | is_selected() const
void | select(focusable: int = -1)
void | set_bottom_editor(editor: Control)
void | set_label_reference(control: Control)
void | set_object_and_property(object: Object, property: StringName)
void | update_property()

---

## Signals

multiple_properties_changed(properties: PackedStringArray, value: Array) 

Emit it if you want multiple properties modified at the same time. Do not use if added via EditorInspectorPlugin._parse_property().

---

object_id_selected(property: StringName, id: int) 

Used by sub-inspectors. Emit it if what was selected was an Object ID.

---

property_can_revert_changed(property: StringName, can_revert: bool) 

Emitted when the revertability (i.e., whether it has a non-default value and thus is displayed with a revert icon) of a property has changed.

---

property_changed(property: StringName, value: Variant, field: StringName, changing: bool) 

Do not emit this manually, use the emit_changed() method instead.

---

property_checked(property: StringName, checked: bool) 

Emitted when a property was checked. Used internally.

---

property_deleted(property: StringName) 

Emitted when a property was deleted. Used internally.

---

property_favorited(property: StringName, favorited: bool) 

Emit it if you want to mark a property as favorited, making it appear at the top of the inspector.

---

property_keyed(property: StringName) 

Emit it if you want to add this value as an animation key (check for keying being enabled first).

---

property_keyed_with_value(property: StringName, value: Variant) 

Emit it if you want to key a property with a single value.

---

property_overridden() 

Emitted when a setting override for the current project is requested.

---

property_pinned(property: StringName, pinned: bool) 

Emit it if you want to mark (or unmark) the value of a property for being saved regardless of being equal to the default value.

The default value is the one the property will get when the node is just instantiated and can come from an ancestor scene in the inheritance/instantiation chain, a script or a builtin class.

---

resource_selected(path: String, resource: Resource) 

If you want a sub-resource to be edited, emit this signal with the resource.

---

selected(path: String, focusable_idx: int) 

Emitted when selected. Used internally.

---

## Property Descriptions

bool checkable = false 

- void set_checkable(value: bool)
- bool is_checkable()

Used by the inspector, set to true when the property is checkable.

---

bool checked = false 

- void set_checked(value: bool)
- bool is_checked()

Used by the inspector, set to true when the property is checked.

---

bool deletable = false 

- void set_deletable(value: bool)
- bool is_deletable()

Used by the inspector, set to true when the property can be deleted by the user.

---

bool draw_background = true 

- void set_draw_background(value: bool)
- bool is_draw_background()

Used by the inspector, set to true when the property background is drawn.

---

bool draw_label = true 

- void set_draw_label(value: bool)
- bool is_draw_label()

Used by the inspector, set to true when the property label is drawn.

---

bool draw_warning = false 

- void set_draw_warning(value: bool)
- bool is_draw_warning()

Used by the inspector, set to true when the property is drawn with the editor theme's warning color. This is used for editable children's properties.

---

bool keying = false 

- void set_keying(value: bool)
- bool is_keying()

Used by the inspector, set to true when the property can add keys for animation.

---

String label = "" 

- void set_label(value: String)
- String get_label()

Set this property to change the label (if you want to show one).

---

float name_split_ratio = 0.5 

- void set_name_split_ratio(value: float)
- float get_name_split_ratio()

Space distribution ratio between the label and the editing field.

---

bool read_only = false 

- void set_read_only(value: bool)
- bool is_read_only()

Used by the inspector, set to true when the property is read-only.

---

bool selectable = true 

- void set_selectable(value: bool)
- bool is_selectable()

Used by the inspector, set to true when the property is selectable.

---

bool use_folding = false 

- void set_use_folding(value: bool)
- bool is_using_folding()

Used by the inspector, set to true when the property is using folding.

---

## Method Descriptions

void _set_read_only(read_only: bool) virtual 

Called when the read-only status of the property is changed. It may be used to change custom controls into a read-only or modifiable state.

---

void _update_property() virtual 

When this virtual function is called, you must update your editor.

---

void add_focusable(control: Control) 

If any of the controls added can gain keyboard focus, add it here. This ensures that focus will be restored if the inspector is refreshed.

---

void deselect() 

Draw property as not selected. Used by the inspector.

---

void emit_changed(property: StringName, value: Variant, field: StringName = &"", changing: bool = false) 

If one or several properties have changed, this must be called. field is used in case your editor can modify fields separately (as an example, Vector3.x). The changing argument avoids the editor requesting this property to be refreshed (leave as false if unsure).

---

Object get_edited_object() 

Returns the edited object.

Note: This method could return null if the editor has not yet been associated with a property. However, in _update_property() and _set_read_only(), this value is guaranteed to be non-null.

---

StringName get_edited_property() const 

Returns the edited property. If your editor is for a single property (added via EditorInspectorPlugin._parse_property()), then this will return the property.

Note: This method could return null if the editor has not yet been associated with a property. However, in _update_property() and _set_read_only(), this value is guaranteed to be non-null.

---

bool is_selected() const 

Returns true if property is drawn as selected. Used by the inspector.

---

void select(focusable: int = -1) 

Draw property as selected. Used by the inspector.

---

void set_bottom_editor(editor: Control) 

Puts the editor control below the property label. The control must be previously added using Node.add_child().

---

void set_label_reference(control: Control) 

Used by the inspector, set to a control that will be used as a reference to calculate the size of the label.

---

void set_object_and_property(object: Object, property: StringName) 

Assigns object and property to edit.

---

void update_property() 

Forces a refresh of the property display.
# EditorResourcePicker

Inherits: HBoxContainer < BoxContainer < Container < Control < CanvasItem < Node < Object

Inherited By: EditorScriptPicker

Godot editor's control for selecting Resource type properties.

## Description

This Control node is used in the editor's Inspector dock to allow editing of Resource type properties. It provides options for creating, loading, saving and converting resources. Can be used with EditorInspectorPlugin to recreate the same behavior.

Note: This Control does not include any editor for the resource, as editing is controlled by the Inspector dock itself or sub-Inspectors.

## Properties

String | base_type | ""
bool | editable | true
Resource | edited_resource |
bool | toggle_mode | false

## Methods

bool | _handle_menu_selected(id: int) virtual
void | _set_create_options(menu_node: Object) virtual
PackedStringArray | get_allowed_types() const
void | set_toggle_pressed(pressed: bool)

---

## Signals

resource_changed(resource: Resource) 

Emitted when the value of the edited resource was changed.

---

resource_selected(resource: Resource, inspect: bool) 

Emitted when the resource value was set and user clicked to edit it. When inspect is true, the signal was caused by the context menu "Edit" or "Inspect" option.

---

## Property Descriptions

String base_type = "" 

- void set_base_type(value: String)
- String get_base_type()

The base type of allowed resource types. Can be a comma-separated list of several options.

---

bool editable = true 

- void set_editable(value: bool)
- bool is_editable()

If true, the value can be selected and edited.

---

Resource edited_resource 

- void set_edited_resource(value: Resource)
- Resource get_edited_resource()

The edited resource value.

---

bool toggle_mode = false 

- void set_toggle_mode(value: bool)
- bool is_toggle_mode()

If true, the main button with the resource preview works in the toggle mode. Use set_toggle_pressed() to manually set the state.

---

## Method Descriptions

bool _handle_menu_selected(id: int) virtual 

This virtual method can be implemented to handle context menu items not handled by default. See _set_create_options().

---

void _set_create_options(menu_node: Object) virtual 

This virtual method is called when updating the context menu of an editable EditorResourcePicker. Implement this method to override the "New" items section with your own options. menu_node is a reference to the PopupMenu node.

Note: Implement _handle_menu_selected() to handle these custom items.

Note: Relevant built-in options ("Load", "Copy", "Paste", etc.) are automatically added to the menu_node afterwards, using their hard-coded IDs starting from 0. Custom options need to use non-colliding IDs to be handled properly. Using id = 100 + custom_option_index is safe (this is what the default items in the "New" section use).

---

PackedStringArray get_allowed_types() const 

Returns a list of all allowed types and subtypes corresponding to the base_type. If the base_type is empty, an empty list is returned.

---

void set_toggle_pressed(pressed: bool) 

Sets the toggle mode state for the main button. Works only if toggle_mode is set to true.
# EditorResourcePreview

Inherits: Node < Object

A node used to generate previews of resources or files.

## Description

This node is used to generate previews for resources or files.

Note: This class shouldn't be instantiated directly. Instead, access the singleton using EditorInterface.get_resource_previewer().

## Methods

void | add_preview_generator(generator: EditorResourcePreviewGenerator)
void | check_for_invalidation(path: String)
void | queue_edited_resource_preview(resource: Resource, receiver: Object, receiver_func: StringName, userdata: Variant)
void | queue_resource_preview(path: String, receiver: Object, receiver_func: StringName, userdata: Variant)
void | remove_preview_generator(generator: EditorResourcePreviewGenerator)

---

## Signals

preview_invalidated(path: String) 

Emitted if a preview was invalidated (changed). path corresponds to the path of the preview.

---

## Method Descriptions

void add_preview_generator(generator: EditorResourcePreviewGenerator) 

Create an own, custom preview generator.

---

void check_for_invalidation(path: String) 

Check if the resource changed, if so, it will be invalidated and the corresponding signal emitted.

---

void queue_edited_resource_preview(resource: Resource, receiver: Object, receiver_func: StringName, userdata: Variant) 

Queue the resource being edited for preview. Once the preview is ready, the receiver's receiver_func will be called. The receiver_func must take the following four arguments: String path, Texture2D preview, Texture2D thumbnail_preview, Variant userdata. userdata can be anything, and will be returned when receiver_func is called.

Note: If it was not possible to create the preview the receiver_func will still be called, but the preview will be null.

---

void queue_resource_preview(path: String, receiver: Object, receiver_func: StringName, userdata: Variant) 

Queue a resource file located at path for preview. Once the preview is ready, the receiver's receiver_func will be called. The receiver_func must take the following four arguments: String path, Texture2D preview, Texture2D thumbnail_preview, Variant userdata. userdata can be anything, and will be returned when receiver_func is called.

Note: If it was not possible to create the preview the receiver_func will still be called, but the preview will be null.

---

void remove_preview_generator(generator: EditorResourcePreviewGenerator) 

Removes a custom preview generator.
# EditorScriptPicker

Inherits: EditorResourcePicker < HBoxContainer < BoxContainer < Container < Control < CanvasItem < Node < Object

Godot editor's control for selecting the script property of a Node.

## Description

Similar to EditorResourcePicker this Control node is used in the editor's Inspector dock, but only to edit the script property of a Node. Default options for creating new resources of all possible subtypes are replaced with dedicated buttons that open the "Attach Node Script" dialog. Can be used with EditorInspectorPlugin to recreate the same behavior.

Note: You must set the script_owner for the custom context menu items to work.

## Properties

Node | script_owner

---

## Property Descriptions

Node script_owner 

- void set_script_owner(value: Node)
- Node get_script_owner()

The owner Node of the script property that holds the edited resource.
# EditorSpinSlider

Inherits: Range < Control < CanvasItem < Node < Object

Godot editor's control for editing numeric values.

## Description

This Control node is used in the editor's Inspector dock to allow editing of numeric values. Can be used with EditorInspectorPlugin to recreate the same behavior.

If the Range.step value is 1, the EditorSpinSlider will display up/down arrows, similar to SpinBox. If the Range.step value is not 1, a slider will be displayed instead.

## Properties

ControlState | control_state | 0
bool | deferred_drag_mode | false
bool | editing_integer | false
bool | flat | false
FocusMode | focus_mode | 2 (overrides Control)
bool | hide_slider | false
String | label | ""
bool | read_only | false
BitField[SizeFlags] | size_flags_vertical | 1 (overrides Control)
float | step | 1.0 (overrides Range)
String | suffix | ""

## Theme Properties

Texture2D | updown
Texture2D | updown_disabled

---

## Signals

grabbed() 

Emitted when the spinner/slider is grabbed.

---

ungrabbed() 

Emitted when the spinner/slider is ungrabbed.

---

updown_pressed() 

Emitted when the updown button is pressed.

---

value_focus_entered() 

Emitted when the value form gains focus.

---

value_focus_exited() 

Emitted when the value form loses focus.

---

## Enumerations

enum ControlState
ControlState CONTROL_STATE_DEFAULT = 0

The type of control used will depend on the value of editing_integer. Up-down arrows if true, a slider if false.

ControlState CONTROL_STATE_PREFER_SLIDER = 1

A slider will always be used, even if editing_integer is enabled.

ControlState CONTROL_STATE_HIDE = 2

Neither the up-down arrows nor the slider will be shown.

---

## Property Descriptions

ControlState control_state = 0 

- void set_control_state(value: ControlState)
- ControlState get_control_state()

The state in which the control used to manipulate the value will be.

---

bool deferred_drag_mode = false 

- void set_deferred_drag_mode_enabled(value: bool)
- bool is_deferred_drag_mode_enabled()

If true, changing via dragging is applied only at the end of the input (for example, when the user releases a mouse button).

---

bool editing_integer = false 

- void set_editing_integer(value: bool)
- bool is_editing_integer()

If true, the EditorSpinSlider is considered to be editing an integer value. If false, the EditorSpinSlider is considered to be editing a floating-point value. This is used to determine whether a slider should be drawn by default. The slider is only drawn for floats; integers use up-down arrows similar to SpinBox instead, unless control_state is set to CONTROL_STATE_PREFER_SLIDER. It will also use EditorSettings.interface/inspector/integer_drag_speed instead of EditorSettings.interface/inspector/float_drag_speed if the slider is available.

---

bool flat = false 

- void set_flat(value: bool)
- bool is_flat()

If true, the slider will not draw background.

---

bool hide_slider = false 

- void set_hide_slider(value: bool)
- bool is_hiding_slider()

Deprecated: Use control_state instead.

If true, the slider and up/down arrows are hidden.

---

String label = "" 

- void set_label(value: String)
- String get_label()

The text that displays to the left of the value.

---

bool read_only = false 

- void set_read_only(value: bool)
- bool is_read_only()

If true, the slider can't be interacted with.

---

String suffix = "" 

- void set_suffix(value: String)
- String get_suffix()

The suffix to display after the value (in a faded color). This should generally be a plural word. You may have to use an abbreviation if the suffix is too long to be displayed.

---

## Theme Property Descriptions

Texture2D updown 

Single texture representing both the up and down buttons.

---

Texture2D updown_disabled 

Single texture representing both the up and down buttons, when the control is readonly or disabled.
# EditorToaster

Inherits: HBoxContainer < BoxContainer < Container < Control < CanvasItem < Node < Object

Manages toast notifications within the editor.

## Description

This object manages the functionality and display of toast notifications within the editor, ensuring immediate and informative alerts are presented to the user.

Note: This class shouldn't be instantiated directly. Instead, access the singleton using EditorInterface.get_editor_toaster().

## Methods

void | push_toast(message: String, severity: Severity = 0, tooltip: String = "")

---

## Enumerations

enum Severity
Severity SEVERITY_INFO = 0

Toast will display with an INFO severity.

Severity SEVERITY_WARNING = 1

Toast will display with a WARNING severity and have a corresponding color.

Severity SEVERITY_ERROR = 2

Toast will display with an ERROR severity and have a corresponding color.

---

## Method Descriptions

void push_toast(message: String, severity: Severity = 0, tooltip: String = "") 

Pushes a toast notification to the editor for display.
# FABRIK3D

Inherits: IterateIK3D < ChainIK3D < IKModifier3D < SkeletonModifier3D < Node3D < Node < Object

Position based forward and backward reaching inverse kinematics solver.

## Description

FABRIK3D is position based IK, allowing precise and accurate tracking of targets. It's ideal for simple chains without limitations.

The resulting twist around the forward vector will always be kept from the previous pose.

Note: When the target is close to the root, it tends to produce zig-zag patterns, resulting in unnatural visual movement.

## Tutorials

- Inverse Kinematics Returns to Godot 4.6 - IKModifier3D [https://godotengine.org/article/inverse-kinematics-returns-to-godot-4-6/#ikmodifier3d-and-7-child-classes]
# FileDialog

Inherits: ConfirmationDialog < AcceptDialog < Window < Viewport < Node < Object

Inherited By: EditorFileDialog

A dialog for selecting files or directories in the filesystem.

## Description

FileDialog is a preset dialog used to choose files and directories in the filesystem. It supports filter masks. FileDialog automatically sets its window title according to the file_mode. If you want to use a custom title, disable this by setting mode_overrides_title to false.

Note: FileDialog is invisible by default. To make it visible, call one of the popup_* methods from Window on the node, such as Window.popup_centered_clamped().

## Properties

Access | access | 0
String | current_dir |
String | current_file |
String | current_path |
bool | deleting_enabled | true
bool | dialog_hide_on_ok | false (overrides AcceptDialog)
DisplayMode | display_mode | 0
bool | favorites_enabled | true
bool | file_filter_toggle_enabled | true
FileMode | file_mode | 4
bool | file_sort_options_enabled | true
String | filename_filter | ""
PackedStringArray | filters | PackedStringArray()
bool | folder_creation_enabled | true
bool | hidden_files_toggle_enabled | true
bool | layout_toggle_enabled | true
bool | mode_overrides_title | true
int | option_count | 0
int | option_{index}/default | 0
String | option_{index}/name | ""
PackedStringArray | option_{index}/values | PackedStringArray()
bool | overwrite_warning_enabled | true
bool | recent_list_enabled | true
String | root_subfolder | ""
bool | show_hidden_files | false
Vector2i | size | Vector2i(640, 360) (overrides Window)
String | title | "Save a File" (overrides Window)
bool | use_native_dialog | false

## Methods

void | add_filter(filter: String, description: String = "", mime_type: String = "")
void | add_option(name: String, values: PackedStringArray, default_value_index: int)
void | clear_filename_filter()
void | clear_filters()
void | deselect_all()
PackedStringArray | get_favorite_list() static
LineEdit | get_line_edit()
int | get_option_default(option: int) const
String | get_option_name(option: int) const
PackedStringArray | get_option_values(option: int) const
PackedStringArray | get_recent_list() static
Dictionary | get_selected_options() const
VBoxContainer | get_vbox()
void | invalidate()
bool | is_customization_flag_enabled(flag: Customization) const
void | popup_file_dialog()
void | set_customization_flag_enabled(flag: Customization, enabled: bool)
void | set_favorite_list(favorites: PackedStringArray) static
void | set_get_icon_callback(callback: Callable) static
void | set_get_thumbnail_callback(callback: Callable) static
void | set_option_default(option: int, default_value_index: int)
void | set_option_name(option: int, name: String)
void | set_option_values(option: int, values: PackedStringArray)
void | set_recent_list(recents: PackedStringArray) static

## Theme Properties

Color | file_disabled_color | Color(1, 1, 1, 0.25)
Color | file_icon_color | Color(1, 1, 1, 1)
Color | folder_icon_color | Color(1, 1, 1, 1)
int | thumbnail_size | 64
Texture2D | back_folder |
Texture2D | create_folder |
Texture2D | favorite |
Texture2D | favorite_down |
Texture2D | favorite_up |
Texture2D | file |
Texture2D | file_thumbnail |
Texture2D | folder |
Texture2D | folder_thumbnail |
Texture2D | forward_folder |
Texture2D | list_mode |
Texture2D | menu_copy_path |
Texture2D | menu_delete |
Texture2D | menu_new_folder |
Texture2D | menu_open_bundle |
Texture2D | menu_refresh |
Texture2D | menu_show_in_file_manager |
Texture2D | parent_folder |
Texture2D | reload |
Texture2D | sort |
Texture2D | thumbnail_mode |
Texture2D | toggle_filename_filter |
Texture2D | toggle_hidden |

---

## Signals

dir_selected(dir: String) 

Emitted when the user selects a directory.

---

file_selected(path: String) 

Emitted when the user selects a file by double-clicking it or pressing the OK button.

---

filename_filter_changed(filter: String) 

Emitted when the filter for file names changes.

---

files_selected(paths: PackedStringArray) 

Emitted when the user selects multiple files.

---

## Enumerations

enum FileMode
FileMode FILE_MODE_OPEN_FILE = 0

The dialog allows selecting one, and only one file.

FileMode FILE_MODE_OPEN_FILES = 1

The dialog allows selecting multiple files.

FileMode FILE_MODE_OPEN_DIR = 2

The dialog only allows selecting a directory, disallowing the selection of any file.

FileMode FILE_MODE_OPEN_ANY = 3

The dialog allows selecting one file or directory.

FileMode FILE_MODE_SAVE_FILE = 4

The dialog will warn when a file exists.

---

enum Access
Access ACCESS_RESOURCES = 0

The dialog only allows accessing files under the Resource path (res://).

Access ACCESS_USERDATA = 1

The dialog only allows accessing files under user data path (user://).

Access ACCESS_FILESYSTEM = 2

The dialog allows accessing files on the whole file system.

---

enum DisplayMode
DisplayMode DISPLAY_THUMBNAILS = 0

The dialog displays files as a grid of thumbnails. Use thumbnail_size to adjust their size.

DisplayMode DISPLAY_LIST = 1

The dialog displays files as a list of filenames.

---

enum Customization
Customization CUSTOMIZATION_HIDDEN_FILES = 0

Toggles visibility of the favorite button, and the favorite list on the left side of the dialog.

Equivalent to hidden_files_toggle_enabled.

Customization CUSTOMIZATION_CREATE_FOLDER = 1

If enabled, shows the button for creating new directories (when using FILE_MODE_OPEN_DIR, FILE_MODE_OPEN_ANY, or FILE_MODE_SAVE_FILE).

Equivalent to folder_creation_enabled.

Customization CUSTOMIZATION_FILE_FILTER = 2

If enabled, shows the toggle file filter button.

Equivalent to file_filter_toggle_enabled.

Customization CUSTOMIZATION_FILE_SORT = 3

If enabled, shows the file sorting options button.

Equivalent to file_sort_options_enabled.

Customization CUSTOMIZATION_FAVORITES = 4

If enabled, shows the toggle favorite button and favorite list on the left side of the dialog.

Equivalent to favorites_enabled.

Customization CUSTOMIZATION_RECENT = 5

If enabled, shows the recent directories list on the left side of the dialog.

Equivalent to recent_list_enabled.

Customization CUSTOMIZATION_LAYOUT = 6

If enabled, shows the layout switch buttons (list/thumbnails).

Equivalent to layout_toggle_enabled.

Customization CUSTOMIZATION_OVERWRITE_WARNING = 7

If enabled, the FileDialog will warn the user before overwriting files in save mode.

Equivalent to overwrite_warning_enabled.

Customization CUSTOMIZATION_DELETE = 8

If enabled, the context menu will show the "Delete" option, which allows moving files and folders to trash.

Equivalent to deleting_enabled.

---

## Property Descriptions

Access access = 0 

- void set_access(value: Access)
- Access get_access()

The file system access scope.

Warning: In Web builds, FileDialog cannot access the host file system. In sandboxed Linux and macOS environments, use_native_dialog is automatically used to allow limited access to host file system.

---

String current_dir 

- void set_current_dir(value: String)
- String get_current_dir()

The current working directory of the file dialog.

Note: For native file dialogs, this property is only treated as a hint and may not be respected by specific OS implementations.

---

String current_file 

- void set_current_file(value: String)
- String get_current_file()

The currently selected file of the file dialog.

---

String current_path 

- void set_current_path(value: String)
- String get_current_path()

The currently selected file path of the file dialog.

---

bool deleting_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, the context menu will show the "Delete" option, which allows moving files and folders to trash.

---

DisplayMode display_mode = 0 

- void set_display_mode(value: DisplayMode)
- DisplayMode get_display_mode()

Display mode of the dialog's file list.

---

bool favorites_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, shows the toggle favorite button and favorite list on the left side of the dialog.

---

bool file_filter_toggle_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, shows the toggle file filter button.

---

FileMode file_mode = 4 

- void set_file_mode(value: FileMode)
- FileMode get_file_mode()

The dialog's open or save mode, which affects the selection behavior.

---

bool file_sort_options_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, shows the file sorting options button.

---

String filename_filter = "" 

- void set_filename_filter(value: String)
- String get_filename_filter()

The filter for file names (case-insensitive). When set to a non-empty string, only files that contains the substring will be shown. filename_filter can be edited by the user with the filter button at the top of the file dialog.

See also filters, which should be used to restrict the file types that can be selected instead of filename_filter which is meant to be set by the user.

---

PackedStringArray filters = PackedStringArray() 

- void set_filters(value: PackedStringArray)
- PackedStringArray get_filters()

The available file type filters. Each filter string in the array should be formatted like this: *.png,*.jpg,*.jpeg;Image Files;image/png,image/jpeg. The description text of the filter is optional and can be omitted. Both file extensions and MIME type should be always set.

Note: Embedded file dialogs and Windows file dialogs support only file extensions, while Android, Linux, and macOS file dialogs also support MIME types.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool folder_creation_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, shows the button for creating new directories (when using FILE_MODE_OPEN_DIR, FILE_MODE_OPEN_ANY, or FILE_MODE_SAVE_FILE), and the context menu will have the "New Folder..." option.

---

bool hidden_files_toggle_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, shows the toggle hidden files button.

---

bool layout_toggle_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, shows the layout switch buttons (list/thumbnails).

---

bool mode_overrides_title = true 

- void set_mode_overrides_title(value: bool)
- bool is_mode_overriding_title()

If true, changing the file_mode property will set the window title accordingly (e.g. setting file_mode to FILE_MODE_OPEN_FILE will change the window title to "Open a File").

---

int option_count = 0 

- void set_option_count(value: int)
- int get_option_count()

The number of additional OptionButtons and CheckBoxes in the dialog.

---

int option_{index}/default = 0 

The default value for the option at index.

Note: index is a value in the 0 .. option_count - 1 range.

---

String option_{index}/name = "" 

The name of the option at index.

Note: index is a value in the 0 .. option_count - 1 range.

---

PackedStringArray option_{index}/values = PackedStringArray() 

The list of values for the option at index.

Note: index is a value in the 0 .. option_count - 1 range.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool overwrite_warning_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, the FileDialog will warn the user before overwriting files in save mode.

---

bool recent_list_enabled = true 

- void set_customization_flag_enabled(flag: Customization, enabled: bool)
- bool is_customization_flag_enabled(flag: Customization) const

If true, shows the recent directories list on the left side of the dialog.

---

String root_subfolder = "" 

- void set_root_subfolder(value: String)
- String get_root_subfolder()

If non-empty, the given sub-folder will be "root" of this FileDialog, i.e. user won't be able to go to its parent directory.

Note: This property is ignored by native file dialogs.

---

bool show_hidden_files = false 

- void set_show_hidden_files(value: bool)
- bool is_showing_hidden_files()

If true, the dialog will show hidden files.

Note: This property is ignored by native file dialogs on Android and Linux.

---

bool use_native_dialog = false 

- void set_use_native_dialog(value: bool)
- bool get_use_native_dialog()

If true, and if supported by the current DisplayServer, OS native dialog will be used instead of custom one.

Note: On Android, it is only supported when using ACCESS_FILESYSTEM. For access mode ACCESS_RESOURCES and ACCESS_USERDATA, the system will fall back to custom FileDialog.

Note: On Linux and macOS, sandboxed apps always use native dialogs to access the host file system.

Note: On macOS, sandboxed apps will save security-scoped bookmarks to retain access to the opened folders across multiple sessions. Use OS.get_granted_permissions() to get a list of saved bookmarks.

Note: Native dialogs are isolated from the base process, file dialog properties can't be modified once the dialog is shown.

Note: This property is ignored in EditorFileDialog.

---

## Method Descriptions

void add_filter(filter: String, description: String = "", mime_type: String = "") 

Adds a comma-separated file extension filter and comma-separated MIME type mime_type option to the FileDialog with an optional description, which restricts what files can be picked.

A filter should be of the form "filename.extension", where filename and extension can be * to match any string. Filters starting with . (i.e. empty filenames) are not allowed.

For example, a filter of "*.png, *.jpg", a mime_type of image/png, image/jpeg, and a description of "Images" results in filter text "Images (*.png, *.jpg)".

Note: Embedded file dialogs and Windows file dialogs support only file extensions, while Android, Linux, and macOS file dialogs also support MIME types.

---

void add_option(name: String, values: PackedStringArray, default_value_index: int) 

Adds an additional OptionButton to the file dialog. If values is empty, a CheckBox is added instead.

default_value_index should be an index of the value in the values. If values is empty it should be either 1 (checked), or 0 (unchecked).

---

void clear_filename_filter() 

Clear the filter for file names.

---

void clear_filters() 

Clear all the added filters in the dialog.

---

void deselect_all() 

Clear all currently selected items in the dialog.

---

PackedStringArray get_favorite_list() static 

Returns the list of favorite directories, which is shared by all FileDialog nodes. Useful to store the list of favorites between project sessions. This method can be called only from the main thread.

---

LineEdit get_line_edit() 

Returns the LineEdit for the selected file.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their CanvasItem.visible property.

---

int get_option_default(option: int) const 

Returns the default value index of the OptionButton or CheckBox with index option.

---

String get_option_name(option: int) const 

Returns the name of the OptionButton or CheckBox with index option.

---

PackedStringArray get_option_values(option: int) const 

Returns an array of values of the OptionButton with index option.

---

PackedStringArray get_recent_list() static 

Returns the list of recent directories, which is shared by all FileDialog nodes. Useful to store the list of recents between project sessions. This method can be called only from the main thread.

---

Dictionary get_selected_options() const 

Returns a Dictionary with the selected values of the additional OptionButtons and/or CheckBoxes. Dictionary keys are names and values are selected value indices.

---

VBoxContainer get_vbox() 

Returns the vertical box container of the dialog, custom controls can be added to it.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their CanvasItem.visible property.

Note: Changes to this node are ignored by native file dialogs, use add_option() to add custom elements to the dialog instead.

---

void invalidate() 

Invalidates and updates this dialog's content list.

Note: This method does nothing on native file dialogs.

---

bool is_customization_flag_enabled(flag: Customization) const 

Returns true if the provided flag is enabled.

---

void popup_file_dialog() 

Shows the FileDialog using the default size and position for file dialogs, and selects the file name if there is a current file.

---

void set_customization_flag_enabled(flag: Customization, enabled: bool) 

Sets the specified customization flag, allowing to customize the features available in this FileDialog.

---

void set_favorite_list(favorites: PackedStringArray) static 

Sets the list of favorite directories, which is shared by all FileDialog nodes. Useful to restore the list of favorites saved with get_favorite_list(). This method can be called only from the main thread.

Note: FileDialog will update its internal ItemList of favorites when its visibility changes. Be sure to call this method earlier if you want your changes to have effect.

---

void set_get_icon_callback(callback: Callable) static 

Sets the callback used by the FileDialog nodes to get a file icon, when DISPLAY_LIST mode is used. The callback should take a single String argument (file path), and return a Texture2D. If an invalid texture is returned, the file icon will be used instead.

---

void set_get_thumbnail_callback(callback: Callable) static 

Sets the callback used by the FileDialog nodes to get a file icon, when DISPLAY_THUMBNAILS mode is used. The callback should take a single String argument (file path), and return a Texture2D. If an invalid texture is returned, the file_thumbnail icon will be used instead.

Thumbnails are usually more complex and may take a while to load. To avoid stalling the application, you can use ImageTexture to asynchronously create the thumbnail.

```gdscript
func _ready():
    FileDialog.set_get_thumbnail_callback(thumbnail_method)
func thumbnail_method(path):
    var image_texture = ImageTexture.new()
    make_thumbnail_async(path, image_texture)
    return image_texture
func make_thumbnail_async(path, image_texture):
    var thumbnail_texture = await generate_thumbnail(path) # Some method that generates a thumbnail.
    image_texture.set_image(thumbnail_texture.get_image())
```

---

void set_option_default(option: int, default_value_index: int) 

Sets the default value index of the OptionButton or CheckBox with index option.

---

void set_option_name(option: int, name: String) 

Sets the name of the OptionButton or CheckBox with index option.

---

void set_option_values(option: int, values: PackedStringArray) 

Sets the option values of the OptionButton with index option.

---

void set_recent_list(recents: PackedStringArray) static 

Sets the list of recent directories, which is shared by all FileDialog nodes. Useful to restore the list of recents saved with set_recent_list(). This method can be called only from the main thread.

Note: FileDialog will update its internal ItemList of recent directories when its visibility changes. Be sure to call this method earlier if you want your changes to have effect.

---

## Theme Property Descriptions

Color file_disabled_color = Color(1, 1, 1, 0.25) 

The color tint for disabled files (when the FileDialog is used in open folder mode).

---

Color file_icon_color = Color(1, 1, 1, 1) 

The color modulation applied to the file icon.

---

Color folder_icon_color = Color(1, 1, 1, 1) 

The color modulation applied to the folder icon.

---

int thumbnail_size = 64 

The size of thumbnail icons when DISPLAY_THUMBNAILS is enabled.

---

Texture2D back_folder 

Custom icon for the back arrow.

---

Texture2D create_folder 

Custom icon for the create folder button.

---

Texture2D favorite 

Custom icon for favorite folder button.

---

Texture2D favorite_down 

Custom icon for button to move down a favorite entry.

---

Texture2D favorite_up 

Custom icon for button to move up a favorite entry.

---

Texture2D file 

Custom icon for files.

---

Texture2D file_thumbnail 

Icon for files when in thumbnail mode.

---

Texture2D folder 

Custom icon for folders.

---

Texture2D folder_thumbnail 

Icon for folders when in thumbnail mode.

---

Texture2D forward_folder 

Custom icon for the forward arrow.

---

Texture2D list_mode 

Icon for the button that enables list mode.

---

Texture2D menu_copy_path 

Icon for the "Copy Path" context menu option.

---

Texture2D menu_delete 

Icon for the "Delete" context menu option.

---

Texture2D menu_new_folder 

Icon for the "New Folder..." context menu option. Usually it should be the same as create_folder; leave it empty if you want the context menu to show no icons.

---

Texture2D menu_open_bundle 

Icon for the "Show Package Contents" context menu option. The option only appears for macOS bundles.

---

Texture2D menu_refresh 

Icon for the "Refresh" context menu option. Usually it should be the same as reload; leave it empty if you want the context menu to show no icons.

---

Texture2D menu_show_in_file_manager 

Icon for the "Show in File Manager" context menu option.

---

Texture2D parent_folder 

Custom icon for the parent folder arrow.

---

Texture2D reload 

Custom icon for the reload button.

---

Texture2D sort 

Custom icon for the sorting options menu.

---

Texture2D thumbnail_mode 

Icon for the button that enables thumbnail mode.

---

Texture2D toggle_filename_filter 

Custom icon for the toggle button for the filter for file names.

---

Texture2D toggle_hidden 

Custom icon for the toggle hidden button.
# FileSystemDock

Inherits: EditorDock < MarginContainer < Container < Control < CanvasItem < Node < Object

Godot editor's dock for managing files in the project.

## Description

This class is available only in EditorPlugins and can't be instantiated. You can access it using EditorInterface.get_file_system_dock().

While FileSystemDock doesn't expose any methods for file manipulation, it can listen for various file-related signals.

## Methods

void | add_resource_tooltip_plugin(plugin: EditorResourceTooltipPlugin)
void | navigate_to_path(path: String)
void | remove_resource_tooltip_plugin(plugin: EditorResourceTooltipPlugin)

---

## Signals

display_mode_changed() 

Emitted when the user switches file display mode or split mode.

---

file_removed(file: String) 

Emitted when the given file was removed.

---

files_moved(old_file: String, new_file: String) 

Emitted when a file is moved from old_file path to new_file path.

---

folder_color_changed() 

Emitted when folders change color.

---

folder_moved(old_folder: String, new_folder: String) 

Emitted when a folder is moved from old_folder path to new_folder path.

---

folder_removed(folder: String) 

Emitted when the given folder was removed.

---

inherit(file: String) 

Emitted when a new scene is created that inherits the scene at file path.

---

instantiate(files: PackedStringArray) 

Emitted when the given scenes are being instantiated in the editor.

---

resource_removed(resource: Resource) 

Emitted when an external resource had its file removed.

---

selection_changed() 

Emitted when the selection changes. Use EditorInterface.get_selected_paths() in the connected method to get the selected paths.

---

## Method Descriptions

void add_resource_tooltip_plugin(plugin: EditorResourceTooltipPlugin) 

Registers a new EditorResourceTooltipPlugin.

---

void navigate_to_path(path: String) 

Sets the given path as currently selected, ensuring that the selected file/directory is visible.

---

void remove_resource_tooltip_plugin(plugin: EditorResourceTooltipPlugin) 

Removes an EditorResourceTooltipPlugin. Fails if the plugin wasn't previously added.
# FlowContainer

Inherits: Container < Control < CanvasItem < Node < Object

Inherited By: HFlowContainer, VFlowContainer

A container that arranges its child controls horizontally or vertically and wraps them around at the borders.

## Description

A container that arranges its child controls horizontally or vertically and wraps them around at the borders. This is similar to how text in a book wraps around when no more words can fit on a line.

## Tutorials

- Using Containers

## Properties

AlignmentMode | alignment | 0
LastWrapAlignmentMode | last_wrap_alignment | 0
bool | reverse_fill | false
bool | vertical | false

## Methods

int | get_line_count() const

## Theme Properties

int | h_separation | 4
int | v_separation | 4

---

## Enumerations

enum AlignmentMode
AlignmentMode ALIGNMENT_BEGIN = 0

The child controls will be arranged at the beginning of the container, i.e. top if orientation is vertical, left if orientation is horizontal (right for RTL layout).

AlignmentMode ALIGNMENT_CENTER = 1

The child controls will be centered in the container.

AlignmentMode ALIGNMENT_END = 2

The child controls will be arranged at the end of the container, i.e. bottom if orientation is vertical, right if orientation is horizontal (left for RTL layout).

---

enum LastWrapAlignmentMode
LastWrapAlignmentMode LAST_WRAP_ALIGNMENT_INHERIT = 0

The last partially filled row or column will wrap aligned to the previous row or column in accordance with alignment.

LastWrapAlignmentMode LAST_WRAP_ALIGNMENT_BEGIN = 1

The last partially filled row or column will wrap aligned to the beginning of the previous row or column.

LastWrapAlignmentMode LAST_WRAP_ALIGNMENT_CENTER = 2

The last partially filled row or column will wrap aligned to the center of the previous row or column.

LastWrapAlignmentMode LAST_WRAP_ALIGNMENT_END = 3

The last partially filled row or column will wrap aligned to the end of the previous row or column.

---

## Property Descriptions

AlignmentMode alignment = 0 

- void set_alignment(value: AlignmentMode)
- AlignmentMode get_alignment()

The alignment of the container's children (must be one of ALIGNMENT_BEGIN, ALIGNMENT_CENTER, or ALIGNMENT_END).

---

LastWrapAlignmentMode last_wrap_alignment = 0 

- void set_last_wrap_alignment(value: LastWrapAlignmentMode)
- LastWrapAlignmentMode get_last_wrap_alignment()

The wrap behavior of the last, partially filled row or column (must be one of LAST_WRAP_ALIGNMENT_INHERIT, LAST_WRAP_ALIGNMENT_BEGIN, LAST_WRAP_ALIGNMENT_CENTER, or LAST_WRAP_ALIGNMENT_END).

---

bool reverse_fill = false 

- void set_reverse_fill(value: bool)
- bool is_reverse_fill()

If true, reverses fill direction. Horizontal FlowContainers will fill rows bottom to top, vertical FlowContainers will fill columns right to left.

When using a vertical FlowContainer with a right to left Control.layout_direction, columns will fill left to right instead.

---

bool vertical = false 

- void set_vertical(value: bool)
- bool is_vertical()

If true, the FlowContainer will arrange its children vertically, rather than horizontally.

Can't be changed when using HFlowContainer and VFlowContainer.

---

## Method Descriptions

int get_line_count() const 

Returns the current line count.

---

## Theme Property Descriptions

int h_separation = 4 

The horizontal separation of child nodes.

---

int v_separation = 4 

The vertical separation of child nodes.
# FogVolume

Inherits: VisualInstance3D < Node3D < Node < Object

A region that contributes to the default volumetric fog from the world environment.

## Description

FogVolumes are used to add localized fog into the global volumetric fog effect. FogVolumes can also remove volumetric fog from specific areas if using a FogMaterial with a negative FogMaterial.density.

Performance of FogVolumes is directly related to their relative size on the screen and the complexity of their attached FogMaterial. It is best to keep FogVolumes relatively small and simple where possible.

Note: FogVolumes only have a visible effect if Environment.volumetric_fog_enabled is true. If you don't want fog to be globally visible (but only within FogVolume nodes), set Environment.volumetric_fog_density to 0.0.

## Tutorials

- Volumetric fog and fog volumes

## Properties

Material | material |
FogVolumeShape | shape | 3
Vector3 | size | Vector3(2, 2, 2)

---

## Property Descriptions

Material material 

- void set_material(value: Material)
- Material get_material()

The Material used by the FogVolume. Can be either a built-in FogMaterial or a custom ShaderMaterial.

---

FogVolumeShape shape = 3 

- void set_shape(value: FogVolumeShape)
- FogVolumeShape get_shape()

The shape of the FogVolume. This can be set to either RenderingServer.FOG_VOLUME_SHAPE_ELLIPSOID, RenderingServer.FOG_VOLUME_SHAPE_CONE, RenderingServer.FOG_VOLUME_SHAPE_CYLINDER, RenderingServer.FOG_VOLUME_SHAPE_BOX or RenderingServer.FOG_VOLUME_SHAPE_WORLD.

---

Vector3 size = Vector3(2, 2, 2) 

- void set_size(value: Vector3)
- Vector3 get_size()

The size of the FogVolume when shape is RenderingServer.FOG_VOLUME_SHAPE_ELLIPSOID, RenderingServer.FOG_VOLUME_SHAPE_CONE, RenderingServer.FOG_VOLUME_SHAPE_CYLINDER or RenderingServer.FOG_VOLUME_SHAPE_BOX.

Note: Thin fog volumes may appear to flicker when the camera moves or rotates. This can be alleviated by increasing ProjectSettings.rendering/environment/volumetric_fog/volume_depth (at a performance cost) or by decreasing Environment.volumetric_fog_length (at no performance cost, but at the cost of lower fog range). Alternatively, the FogVolume can be made thicker and use a lower density in the material.

Note: If shape is RenderingServer.FOG_VOLUME_SHAPE_CONE or RenderingServer.FOG_VOLUME_SHAPE_CYLINDER, the cone/cylinder will be adjusted to fit within the size. Non-uniform scaling of cone/cylinder shapes via the size property is not supported, but you can scale the FogVolume node instead.
# FoldableContainer

Inherits: Container < Control < CanvasItem < Node < Object

A container that can be expanded/collapsed.

## Description

A container that can be expanded/collapsed, with a title that can be filled with controls, such as buttons. This is also called an accordion.

The title can be positioned at the top or bottom of the container. The container can be expanded or collapsed by clicking the title or by pressing ui_accept when focused. Child control nodes are hidden when the container is collapsed. Ignores non-control children.

A FoldableContainer can be grouped with other FoldableContainers so that only one of them can be opened at a time; see foldable_group and FoldableGroup.

## Properties

FocusMode | focus_mode | 2 (overrides Control)
FoldableGroup | foldable_group |
bool | folded | false
String | language | ""
MouseFilter | mouse_filter | 0 (overrides Control)
String | title | ""
HorizontalAlignment | title_alignment | 0
TitlePosition | title_position | 0
TextDirection | title_text_direction | 0
OverrunBehavior | title_text_overrun_behavior | 0

## Methods

void | add_title_bar_control(control: Control)
void | expand()
void | fold()
void | remove_title_bar_control(control: Control)

## Theme Properties

Color | collapsed_font_color | Color(1, 1, 1, 1)
Color | font_color | Color(0.875, 0.875, 0.875, 1)
Color | font_outline_color | Color(1, 1, 1, 1)
Color | hover_font_color | Color(0.95, 0.95, 0.95, 1)
int | h_separation | 2
int | outline_size | 0
Font | font |
int | font_size |
Texture2D | expanded_arrow |
Texture2D | expanded_arrow_mirrored |
Texture2D | folded_arrow |
Texture2D | folded_arrow_mirrored |
StyleBox | focus |
StyleBox | panel |
StyleBox | title_collapsed_hover_panel |
StyleBox | title_collapsed_panel |
StyleBox | title_hover_panel |
StyleBox | title_panel |

---

## Signals

folding_changed(is_folded: bool) 

Emitted when the container is folded/expanded.

---

## Enumerations

enum TitlePosition
TitlePosition POSITION_TOP = 0

Makes the title appear at the top of the container.

TitlePosition POSITION_BOTTOM = 1

Makes the title appear at the bottom of the container. Also makes all StyleBoxes flipped vertically.

---

## Property Descriptions

FoldableGroup foldable_group 

- void set_foldable_group(value: FoldableGroup)
- FoldableGroup get_foldable_group()

The FoldableGroup associated with the container. When multiple FoldableContainer nodes share the same group, only one of them is allowed to be unfolded.

---

bool folded = false 

- void set_folded(value: bool)
- bool is_folded()

If true, the container will become folded and will hide all its children.

---

String language = "" 

- void set_language(value: String)
- String get_language()

Language code used for text shaping algorithms. If left empty, the current locale is used instead.

---

String title = "" 

- void set_title(value: String)
- String get_title()

The container's title text.

---

HorizontalAlignment title_alignment = 0 

- void set_title_alignment(value: HorizontalAlignment)
- HorizontalAlignment get_title_alignment()

Title's horizontal text alignment.

---

TitlePosition title_position = 0 

- void set_title_position(value: TitlePosition)
- TitlePosition get_title_position()

Title's position.

---

TextDirection title_text_direction = 0 

- void set_title_text_direction(value: TextDirection)
- TextDirection get_title_text_direction()

Title text writing direction.

---

OverrunBehavior title_text_overrun_behavior = 0 

- void set_title_text_overrun_behavior(value: OverrunBehavior)
- OverrunBehavior get_title_text_overrun_behavior()

Defines the behavior of the title when the text is longer than the available space.

---

## Method Descriptions

void add_title_bar_control(control: Control) 

Adds a Control that will be placed next to the container's title, obscuring the clickable area. Prime usage is adding Button nodes, but it can be any Control.

The control will be added as a child of this container and removed from previous parent if necessary. The controls will be placed aligned to the right, with the first added control being the leftmost one.

---

void expand() 

Expands the container and emits folding_changed.

---

void fold() 

Folds the container and emits folding_changed.

---

void remove_title_bar_control(control: Control) 

Removes a Control added with add_title_bar_control(). The node is not freed automatically, you need to use Node.queue_free().

---

## Theme Property Descriptions

Color collapsed_font_color = Color(1, 1, 1, 1) 

The title's font color when collapsed.

---

Color font_color = Color(0.875, 0.875, 0.875, 1) 

The title's font color when expanded.

---

Color font_outline_color = Color(1, 1, 1, 1) 

The title's font outline color.

---

Color hover_font_color = Color(0.95, 0.95, 0.95, 1) 

The title's font hover color.

---

int h_separation = 2 

The horizontal separation between the title's icon and text, and between title bar controls.

---

int outline_size = 0 

The title's font outline size.

---

Font font 

The title's font.

---

int font_size 

The title's font size.

---

Texture2D expanded_arrow 

The title's icon used when expanded.

---

Texture2D expanded_arrow_mirrored 

The title's icon used when expanded (for bottom title).

---

Texture2D folded_arrow 

The title's icon used when folded (for left-to-right layouts).

---

Texture2D folded_arrow_mirrored 

The title's icon used when collapsed (for right-to-left layouts).

---

StyleBox focus 

Background used when FoldableContainer has GUI focus. The focus StyleBox is displayed over the base StyleBox, so a partially transparent StyleBox should be used to ensure the base StyleBox remains visible. A StyleBox that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a StyleBoxEmpty resource. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.

---

StyleBox panel 

Default background for the FoldableContainer.

---

StyleBox title_collapsed_hover_panel 

Background used when the mouse cursor enters the title's area when collapsed.

---

StyleBox title_collapsed_panel 

Default background for the FoldableContainer's title when collapsed.

---

StyleBox title_hover_panel 

Background used when the mouse cursor enters the title's area when expanded.

---

StyleBox title_panel 

Default background for the FoldableContainer's title when expanded.
# Generic6DOFJoint3D

Inherits: Joint3D < Node3D < Node < Object

A physics joint that allows for complex movement and rotation between two 3D physics bodies.

## Description

The Generic6DOFJoint3D (6 Degrees Of Freedom) joint allows for implementing custom types of joints by locking the rotation and translation of certain axes.

The first 3 DOF represent the linear motion of the physics bodies and the last 3 DOF represent the angular motion of the physics bodies. Each axis can be either locked, or limited.

## Properties

float | angular_limit_x/damping | 1.0
bool | angular_limit_x/enabled | true
float | angular_limit_x/erp | 0.5
float | angular_limit_x/force_limit | 0.0
float | angular_limit_x/lower_angle | 0.0
float | angular_limit_x/restitution | 0.0
float | angular_limit_x/softness | 0.5
float | angular_limit_x/upper_angle | 0.0
float | angular_limit_y/damping | 1.0
bool | angular_limit_y/enabled | true
float | angular_limit_y/erp | 0.5
float | angular_limit_y/force_limit | 0.0
float | angular_limit_y/lower_angle | 0.0
float | angular_limit_y/restitution | 0.0
float | angular_limit_y/softness | 0.5
float | angular_limit_y/upper_angle | 0.0
float | angular_limit_z/damping | 1.0
bool | angular_limit_z/enabled | true
float | angular_limit_z/erp | 0.5
float | angular_limit_z/force_limit | 0.0
float | angular_limit_z/lower_angle | 0.0
float | angular_limit_z/restitution | 0.0
float | angular_limit_z/softness | 0.5
float | angular_limit_z/upper_angle | 0.0
bool | angular_motor_x/enabled | false
float | angular_motor_x/force_limit | 300.0
float | angular_motor_x/target_velocity | 0.0
bool | angular_motor_y/enabled | false
float | angular_motor_y/force_limit | 300.0
float | angular_motor_y/target_velocity | 0.0
bool | angular_motor_z/enabled | false
float | angular_motor_z/force_limit | 300.0
float | angular_motor_z/target_velocity | 0.0
float | angular_spring_x/damping | 0.0
bool | angular_spring_x/enabled | false
float | angular_spring_x/equilibrium_point | 0.0
float | angular_spring_x/stiffness | 0.0
float | angular_spring_y/damping | 0.0
bool | angular_spring_y/enabled | false
float | angular_spring_y/equilibrium_point | 0.0
float | angular_spring_y/stiffness | 0.0
float | angular_spring_z/damping | 0.0
bool | angular_spring_z/enabled | false
float | angular_spring_z/equilibrium_point | 0.0
float | angular_spring_z/stiffness | 0.0
float | linear_limit_x/damping | 1.0
bool | linear_limit_x/enabled | true
float | linear_limit_x/lower_distance | 0.0
float | linear_limit_x/restitution | 0.5
float | linear_limit_x/softness | 0.7
float | linear_limit_x/upper_distance | 0.0
float | linear_limit_y/damping | 1.0
bool | linear_limit_y/enabled | true
float | linear_limit_y/lower_distance | 0.0
float | linear_limit_y/restitution | 0.5
float | linear_limit_y/softness | 0.7
float | linear_limit_y/upper_distance | 0.0
float | linear_limit_z/damping | 1.0
bool | linear_limit_z/enabled | true
float | linear_limit_z/lower_distance | 0.0
float | linear_limit_z/restitution | 0.5
float | linear_limit_z/softness | 0.7
float | linear_limit_z/upper_distance | 0.0
bool | linear_motor_x/enabled | false
float | linear_motor_x/force_limit | 0.0
float | linear_motor_x/target_velocity | 0.0
bool | linear_motor_y/enabled | false
float | linear_motor_y/force_limit | 0.0
float | linear_motor_y/target_velocity | 0.0
bool | linear_motor_z/enabled | false
float | linear_motor_z/force_limit | 0.0
float | linear_motor_z/target_velocity | 0.0
float | linear_spring_x/damping | 0.01
bool | linear_spring_x/enabled | false
float | linear_spring_x/equilibrium_point | 0.0
float | linear_spring_x/stiffness | 0.01
float | linear_spring_y/damping | 0.01
bool | linear_spring_y/enabled | false
float | linear_spring_y/equilibrium_point | 0.0
float | linear_spring_y/stiffness | 0.01
float | linear_spring_z/damping | 0.01
bool | linear_spring_z/enabled | false
float | linear_spring_z/equilibrium_point | 0.0
float | linear_spring_z/stiffness | 0.01

## Methods

bool | get_flag_x(flag: Flag) const
bool | get_flag_y(flag: Flag) const
bool | get_flag_z(flag: Flag) const
float | get_param_x(param: Param) const
float | get_param_y(param: Param) const
float | get_param_z(param: Param) const
void | set_flag_x(flag: Flag, value: bool)
void | set_flag_y(flag: Flag, value: bool)
void | set_flag_z(flag: Flag, value: bool)
void | set_param_x(param: Param, value: float)
void | set_param_y(param: Param, value: float)
void | set_param_z(param: Param, value: float)

---

## Enumerations

enum Param
Param PARAM_LINEAR_LOWER_LIMIT = 0

The minimum difference between the pivot points' axes.

Param PARAM_LINEAR_UPPER_LIMIT = 1

The maximum difference between the pivot points' axes.

Param PARAM_LINEAR_LIMIT_SOFTNESS = 2

A factor applied to the movement across the axes. The lower, the slower the movement.

Param PARAM_LINEAR_RESTITUTION = 3

The amount of restitution on the axes' movement. The lower, the more momentum gets lost.

Param PARAM_LINEAR_DAMPING = 4

The amount of damping that happens at the linear motion across the axes.

Param PARAM_LINEAR_MOTOR_TARGET_VELOCITY = 5

The velocity the linear motor will try to reach.

Param PARAM_LINEAR_MOTOR_FORCE_LIMIT = 6

The maximum force the linear motor will apply while trying to reach the velocity target.

Param PARAM_LINEAR_SPRING_STIFFNESS = 7

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Param PARAM_LINEAR_SPRING_DAMPING = 8

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Param PARAM_LINEAR_SPRING_EQUILIBRIUM_POINT = 9

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Param PARAM_ANGULAR_LOWER_LIMIT = 10

The minimum rotation in negative direction to break loose and rotate around the axes.

Param PARAM_ANGULAR_UPPER_LIMIT = 11

The minimum rotation in positive direction to break loose and rotate around the axes.

Param PARAM_ANGULAR_LIMIT_SOFTNESS = 12

The speed of all rotations across the axes.

Param PARAM_ANGULAR_DAMPING = 13

The amount of rotational damping across the axes. The lower, the more damping occurs.

Param PARAM_ANGULAR_RESTITUTION = 14

The amount of rotational restitution across the axes. The lower, the more restitution occurs.

Param PARAM_ANGULAR_FORCE_LIMIT = 15

The maximum amount of force that can occur, when rotating around the axes.

Param PARAM_ANGULAR_ERP = 16

When rotating across the axes, this error tolerance factor defines how much the correction gets slowed down. The lower, the slower.

Param PARAM_ANGULAR_MOTOR_TARGET_VELOCITY = 17

Target speed for the motor at the axes.

Param PARAM_ANGULAR_MOTOR_FORCE_LIMIT = 18

Maximum acceleration for the motor at the axes.

Param PARAM_ANGULAR_SPRING_STIFFNESS = 19

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Param PARAM_ANGULAR_SPRING_DAMPING = 20

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Param PARAM_ANGULAR_SPRING_EQUILIBRIUM_POINT = 21

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Param PARAM_MAX = 22

Represents the size of the Param enum.

---

enum Flag
Flag FLAG_ENABLE_LINEAR_LIMIT = 0

If enabled, linear motion is possible within the given limits.

Flag FLAG_ENABLE_ANGULAR_LIMIT = 1

If enabled, rotational motion is possible within the given limits.

Flag FLAG_ENABLE_LINEAR_SPRING = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Flag FLAG_ENABLE_ANGULAR_SPRING = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Flag FLAG_ENABLE_MOTOR = 4

If enabled, there is a rotational motor across these axes.

Flag FLAG_ENABLE_LINEAR_MOTOR = 5

If enabled, there is a linear motor across these axes.

Flag FLAG_MAX = 6

Represents the size of the Flag enum.

---

## Property Descriptions

float angular_limit_x/damping = 1.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The amount of rotational damping across the X axis.

The lower, the longer an impulse from one side takes to travel to the other side.

---

bool angular_limit_x/enabled = true 

- void set_flag_x(flag: Flag, value: bool)
- bool get_flag_x(flag: Flag) const

If true, rotation across the X axis is limited.

---

float angular_limit_x/erp = 0.5 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

When rotating across the X axis, this error tolerance factor defines how much the correction gets slowed down. The lower, the slower.

---

float angular_limit_x/force_limit = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The maximum amount of force that can occur, when rotating around the X axis.

---

float angular_limit_x/lower_angle = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The minimum rotation in negative direction to break loose and rotate around the X axis.

---

float angular_limit_x/restitution = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The amount of rotational restitution across the X axis. The lower, the more restitution occurs.

---

float angular_limit_x/softness = 0.5 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The speed of all rotations across the X axis.

---

float angular_limit_x/upper_angle = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The minimum rotation in positive direction to break loose and rotate around the X axis.

---

float angular_limit_y/damping = 1.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The amount of rotational damping across the Y axis. The lower, the more damping occurs.

---

bool angular_limit_y/enabled = true 

- void set_flag_y(flag: Flag, value: bool)
- bool get_flag_y(flag: Flag) const

If true, rotation across the Y axis is limited.

---

float angular_limit_y/erp = 0.5 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

When rotating across the Y axis, this error tolerance factor defines how much the correction gets slowed down. The lower, the slower.

---

float angular_limit_y/force_limit = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The maximum amount of force that can occur, when rotating around the Y axis.

---

float angular_limit_y/lower_angle = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The minimum rotation in negative direction to break loose and rotate around the Y axis.

---

float angular_limit_y/restitution = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The amount of rotational restitution across the Y axis. The lower, the more restitution occurs.

---

float angular_limit_y/softness = 0.5 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The speed of all rotations across the Y axis.

---

float angular_limit_y/upper_angle = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The minimum rotation in positive direction to break loose and rotate around the Y axis.

---

float angular_limit_z/damping = 1.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The amount of rotational damping across the Z axis. The lower, the more damping occurs.

---

bool angular_limit_z/enabled = true 

- void set_flag_z(flag: Flag, value: bool)
- bool get_flag_z(flag: Flag) const

If true, rotation across the Z axis is limited.

---

float angular_limit_z/erp = 0.5 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

When rotating across the Z axis, this error tolerance factor defines how much the correction gets slowed down. The lower, the slower.

---

float angular_limit_z/force_limit = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The maximum amount of force that can occur, when rotating around the Z axis.

---

float angular_limit_z/lower_angle = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The minimum rotation in negative direction to break loose and rotate around the Z axis.

---

float angular_limit_z/restitution = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The amount of rotational restitution across the Z axis. The lower, the more restitution occurs.

---

float angular_limit_z/softness = 0.5 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The speed of all rotations across the Z axis.

---

float angular_limit_z/upper_angle = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The minimum rotation in positive direction to break loose and rotate around the Z axis.

---

bool angular_motor_x/enabled = false 

- void set_flag_x(flag: Flag, value: bool)
- bool get_flag_x(flag: Flag) const

If true, a rotating motor at the X axis is enabled.

---

float angular_motor_x/force_limit = 300.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

Maximum acceleration for the motor at the X axis.

---

float angular_motor_x/target_velocity = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

Target speed for the motor at the X axis.

---

bool angular_motor_y/enabled = false 

- void set_flag_y(flag: Flag, value: bool)
- bool get_flag_y(flag: Flag) const

If true, a rotating motor at the Y axis is enabled.

---

float angular_motor_y/force_limit = 300.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

Maximum acceleration for the motor at the Y axis.

---

float angular_motor_y/target_velocity = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

Target speed for the motor at the Y axis.

---

bool angular_motor_z/enabled = false 

- void set_flag_z(flag: Flag, value: bool)
- bool get_flag_z(flag: Flag) const

If true, a rotating motor at the Z axis is enabled.

---

float angular_motor_z/force_limit = 300.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

Maximum acceleration for the motor at the Z axis.

---

float angular_motor_z/target_velocity = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

Target speed for the motor at the Z axis.

---

float angular_spring_x/damping = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool angular_spring_x/enabled = false 

- void set_flag_x(flag: Flag, value: bool)
- bool get_flag_x(flag: Flag) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_x/equilibrium_point = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_x/stiffness = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_y/damping = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool angular_spring_y/enabled = false 

- void set_flag_y(flag: Flag, value: bool)
- bool get_flag_y(flag: Flag) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_y/equilibrium_point = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_y/stiffness = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_z/damping = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool angular_spring_z/enabled = false 

- void set_flag_z(flag: Flag, value: bool)
- bool get_flag_z(flag: Flag) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_z/equilibrium_point = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float angular_spring_z/stiffness = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_limit_x/damping = 1.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The amount of damping that happens at the X motion.

---

bool linear_limit_x/enabled = true 

- void set_flag_x(flag: Flag, value: bool)
- bool get_flag_x(flag: Flag) const

If true, the linear motion across the X axis is limited.

---

float linear_limit_x/lower_distance = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The minimum difference between the pivot points' X axis.

---

float linear_limit_x/restitution = 0.5 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The amount of restitution on the X axis movement. The lower, the more momentum gets lost.

---

float linear_limit_x/softness = 0.7 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

A factor applied to the movement across the X axis. The lower, the slower the movement.

---

float linear_limit_x/upper_distance = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The maximum difference between the pivot points' X axis.

---

float linear_limit_y/damping = 1.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The amount of damping that happens at the Y motion.

---

bool linear_limit_y/enabled = true 

- void set_flag_y(flag: Flag, value: bool)
- bool get_flag_y(flag: Flag) const

If true, the linear motion across the Y axis is limited.

---

float linear_limit_y/lower_distance = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The minimum difference between the pivot points' Y axis.

---

float linear_limit_y/restitution = 0.5 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The amount of restitution on the Y axis movement. The lower, the more momentum gets lost.

---

float linear_limit_y/softness = 0.7 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

A factor applied to the movement across the Y axis. The lower, the slower the movement.

---

float linear_limit_y/upper_distance = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The maximum difference between the pivot points' Y axis.

---

float linear_limit_z/damping = 1.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The amount of damping that happens at the Z motion.

---

bool linear_limit_z/enabled = true 

- void set_flag_z(flag: Flag, value: bool)
- bool get_flag_z(flag: Flag) const

If true, the linear motion across the Z axis is limited.

---

float linear_limit_z/lower_distance = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The minimum difference between the pivot points' Z axis.

---

float linear_limit_z/restitution = 0.5 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The amount of restitution on the Z axis movement. The lower, the more momentum gets lost.

---

float linear_limit_z/softness = 0.7 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

A factor applied to the movement across the Z axis. The lower, the slower the movement.

---

float linear_limit_z/upper_distance = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The maximum difference between the pivot points' Z axis.

---

bool linear_motor_x/enabled = false 

- void set_flag_x(flag: Flag, value: bool)
- bool get_flag_x(flag: Flag) const

If true, then there is a linear motor on the X axis. It will attempt to reach the target velocity while staying within the force limits.

---

float linear_motor_x/force_limit = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The maximum force the linear motor can apply on the X axis while trying to reach the target velocity.

---

float linear_motor_x/target_velocity = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

The speed that the linear motor will attempt to reach on the X axis.

---

bool linear_motor_y/enabled = false 

- void set_flag_y(flag: Flag, value: bool)
- bool get_flag_y(flag: Flag) const

If true, then there is a linear motor on the Y axis. It will attempt to reach the target velocity while staying within the force limits.

---

float linear_motor_y/force_limit = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The maximum force the linear motor can apply on the Y axis while trying to reach the target velocity.

---

float linear_motor_y/target_velocity = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

The speed that the linear motor will attempt to reach on the Y axis.

---

bool linear_motor_z/enabled = false 

- void set_flag_z(flag: Flag, value: bool)
- bool get_flag_z(flag: Flag) const

If true, then there is a linear motor on the Z axis. It will attempt to reach the target velocity while staying within the force limits.

---

float linear_motor_z/force_limit = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The maximum force the linear motor can apply on the Z axis while trying to reach the target velocity.

---

float linear_motor_z/target_velocity = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

The speed that the linear motor will attempt to reach on the Z axis.

---

float linear_spring_x/damping = 0.01 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool linear_spring_x/enabled = false 

- void set_flag_x(flag: Flag, value: bool)
- bool get_flag_x(flag: Flag) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_x/equilibrium_point = 0.0 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_x/stiffness = 0.01 

- void set_param_x(param: Param, value: float)
- float get_param_x(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_y/damping = 0.01 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool linear_spring_y/enabled = false 

- void set_flag_y(flag: Flag, value: bool)
- bool get_flag_y(flag: Flag) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_y/equilibrium_point = 0.0 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_y/stiffness = 0.01 

- void set_param_y(param: Param, value: float)
- float get_param_y(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_z/damping = 0.01 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool linear_spring_z/enabled = false 

- void set_flag_z(flag: Flag, value: bool)
- bool get_flag_z(flag: Flag) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_z/equilibrium_point = 0.0 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float linear_spring_z/stiffness = 0.01 

- void set_param_z(param: Param, value: float)
- float get_param_z(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

bool get_flag_x(flag: Flag) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool get_flag_y(flag: Flag) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool get_flag_z(flag: Flag) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float get_param_x(param: Param) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float get_param_y(param: Param) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float get_param_z(param: Param) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_flag_x(flag: Flag, value: bool) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_flag_y(flag: Flag, value: bool) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_flag_z(flag: Flag, value: bool) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_param_x(param: Param, value: float) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_param_y(param: Param, value: float) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_param_z(param: Param, value: float) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# GeometryInstance3D

Inherits: VisualInstance3D < Node3D < Node < Object

Inherited By: CPUParticles3D, CSGShape3D, GPUParticles3D, Label3D, MeshInstance3D, MultiMeshInstance3D, SpriteBase3D

Base node for geometry-based visual instances.

## Description

Base node for geometry-based visual instances. Shares some common functionality like visibility and custom materials.

## Tutorials

- Visibility ranges (HLOD)

## Properties

ShadowCastingSetting | cast_shadow | 1
AABB | custom_aabb | AABB(0, 0, 0, 0, 0, 0)
float | extra_cull_margin | 0.0
LightmapScale | gi_lightmap_scale | 0
float | gi_lightmap_texel_scale | 1.0
GIMode | gi_mode | 1
bool | ignore_occlusion_culling | false
float | lod_bias | 1.0
Material | material_overlay |
Material | material_override |
float | transparency | 0.0
float | visibility_range_begin | 0.0
float | visibility_range_begin_margin | 0.0
float | visibility_range_end | 0.0
float | visibility_range_end_margin | 0.0
VisibilityRangeFadeMode | visibility_range_fade_mode | 0

## Methods

Variant | get_instance_shader_parameter(name: StringName) const
void | set_instance_shader_parameter(name: StringName, value: Variant)

---

## Enumerations

enum ShadowCastingSetting
ShadowCastingSetting SHADOW_CASTING_SETTING_OFF = 0

Will not cast any shadows. Use this to improve performance for small geometry that is unlikely to cast noticeable shadows (such as debris).

ShadowCastingSetting SHADOW_CASTING_SETTING_ON = 1

Will cast shadows from all visible faces in the GeometryInstance3D.

Will take culling into account, so faces not being rendered will not be taken into account when shadow casting.

ShadowCastingSetting SHADOW_CASTING_SETTING_DOUBLE_SIDED = 2

Will cast shadows from all visible faces in the GeometryInstance3D.

Will not take culling into account, so all faces will be taken into account when shadow casting.

ShadowCastingSetting SHADOW_CASTING_SETTING_SHADOWS_ONLY = 3

Will only show the shadows casted from this object.

In other words, the actual mesh will not be visible, only the shadows casted from the mesh will be.

---

enum GIMode
GIMode GI_MODE_DISABLED = 0

Disabled global illumination mode. Use for dynamic objects that do not contribute to global illumination (such as characters). When using VoxelGI and SDFGI, the geometry will receive indirect lighting and reflections but the geometry will not be considered in GI baking.

GIMode GI_MODE_STATIC = 1

Baked global illumination mode. Use for static objects that contribute to global illumination (such as level geometry). This GI mode is effective when using VoxelGI, SDFGI and LightmapGI.

GIMode GI_MODE_DYNAMIC = 2

Dynamic global illumination mode. Use for dynamic objects that contribute to global illumination. This GI mode is only effective when using VoxelGI, but it has a higher performance impact than GI_MODE_STATIC. When using other GI methods, this will act the same as GI_MODE_DISABLED. When using LightmapGI, the object will receive indirect lighting using lightmap probes instead of using the baked lightmap texture.

---

enum LightmapScale
LightmapScale LIGHTMAP_SCALE_1X = 0

Deprecated: Use gi_lightmap_texel_scale instead.

The standard texel density for lightmapping with LightmapGI.

LightmapScale LIGHTMAP_SCALE_2X = 1

Deprecated: Use gi_lightmap_texel_scale instead.

Multiplies texel density by 2× for lightmapping with LightmapGI. To ensure consistency in texel density, use this when scaling a mesh by a factor between 1.5 and 3.0.

LightmapScale LIGHTMAP_SCALE_4X = 2

Deprecated: Use gi_lightmap_texel_scale instead.

Multiplies texel density by 4× for lightmapping with LightmapGI. To ensure consistency in texel density, use this when scaling a mesh by a factor between 3.0 and 6.0.

LightmapScale LIGHTMAP_SCALE_8X = 3

Deprecated: Use gi_lightmap_texel_scale instead.

Multiplies texel density by 8× for lightmapping with LightmapGI. To ensure consistency in texel density, use this when scaling a mesh by a factor greater than 6.0.

LightmapScale LIGHTMAP_SCALE_MAX = 4

Deprecated: Use gi_lightmap_texel_scale instead.

Represents the size of the LightmapScale enum.

---

enum VisibilityRangeFadeMode
VisibilityRangeFadeMode VISIBILITY_RANGE_FADE_DISABLED = 0

Will not fade itself nor its visibility dependencies, hysteresis will be used instead. This is the fastest approach to manual LOD, but it can result in noticeable LOD transitions depending on how the LOD meshes are authored. See visibility_range_begin and Node3D.visibility_parent for more information.

VisibilityRangeFadeMode VISIBILITY_RANGE_FADE_SELF = 1

Will fade-out itself when reaching the limits of its own visibility range. This is slower than VISIBILITY_RANGE_FADE_DISABLED, but it can provide smoother transitions. The fading range is determined by visibility_range_begin_margin and visibility_range_end_margin.

Note: Only supported when using the Forward+ rendering method. When using the Mobile or Compatibility rendering method, this mode acts like VISIBILITY_RANGE_FADE_DISABLED but with hysteresis disabled.

VisibilityRangeFadeMode VISIBILITY_RANGE_FADE_DEPENDENCIES = 2

Will fade-in its visibility dependencies (see Node3D.visibility_parent) when reaching the limits of its own visibility range. This is slower than VISIBILITY_RANGE_FADE_DISABLED, but it can provide smoother transitions. The fading range is determined by visibility_range_begin_margin and visibility_range_end_margin.

Note: Only supported when using the Forward+ rendering method. When using the Mobile or Compatibility rendering method, this mode acts like VISIBILITY_RANGE_FADE_DISABLED but with hysteresis disabled.

---

## Property Descriptions

ShadowCastingSetting cast_shadow = 1 

- void set_cast_shadows_setting(value: ShadowCastingSetting)
- ShadowCastingSetting get_cast_shadows_setting()

The mode used to cast shadows from this instance.

---

AABB custom_aabb = AABB(0, 0, 0, 0, 0, 0) 

- void set_custom_aabb(value: AABB)
- AABB get_custom_aabb()

Overrides the bounding box of this node with a custom one. This can be used to avoid the expensive AABB recalculation that happens when a skeleton is used with a MeshInstance3D or to have precise control over the MeshInstance3D's bounding box. To use the default AABB, set value to an AABB with all fields set to 0.0. To avoid frustum culling, set custom_aabb to a very large AABB that covers your entire game world such as AABB(-10000, -10000, -10000, 20000, 20000, 20000). To disable all forms of culling (including occlusion and layer culling), call RenderingServer.instance_set_ignore_culling() on the GeometryInstance3D's RID.

---

float extra_cull_margin = 0.0 

- void set_extra_cull_margin(value: float)
- float get_extra_cull_margin()

The extra distance added to the GeometryInstance3D's bounding box (AABB) to increase its cull box.

---

LightmapScale gi_lightmap_scale = 0 

- void set_lightmap_scale(value: LightmapScale)
- LightmapScale get_lightmap_scale()

Deprecated: Use gi_lightmap_texel_scale instead.

The texel density to use for lightmapping in LightmapGI.

---

float gi_lightmap_texel_scale = 1.0 

- void set_lightmap_texel_scale(value: float)
- float get_lightmap_texel_scale()

The texel density to use for lightmapping in LightmapGI. Greater scale values provide higher resolution in the lightmap, which can result in sharper shadows for lights that have both direct and indirect light baked. However, greater scale values will also increase the space taken by the mesh in the lightmap texture, which increases the memory, storage, and bake time requirements. When using a single mesh at different scales, consider adjusting this value to keep the lightmap texel density consistent across meshes.

For example, doubling gi_lightmap_texel_scale doubles the lightmap texture resolution for this object on each axis, so it will quadruple the texel count.

---

GIMode gi_mode = 1 

- void set_gi_mode(value: GIMode)
- GIMode get_gi_mode()

The global illumination mode to use for the whole geometry. To avoid inconsistent results, use a mode that matches the purpose of the mesh during gameplay (static/dynamic).

Note: Lights' bake mode will also affect the global illumination rendering. See Light3D.light_bake_mode.

---

bool ignore_occlusion_culling = false 

- void set_ignore_occlusion_culling(value: bool)
- bool is_ignoring_occlusion_culling()

If true, disables occlusion culling for this instance. Useful for gizmos that must be rendered even when occlusion culling is in use.

Note: ignore_occlusion_culling does not affect frustum culling (which is what happens when an object is not visible given the camera's angle). To avoid frustum culling, set custom_aabb to a very large AABB that covers your entire game world such as AABB(-10000, -10000, -10000, 20000, 20000, 20000).

---

float lod_bias = 1.0 

- void set_lod_bias(value: float)
- float get_lod_bias()

Changes how quickly the mesh transitions to a lower level of detail. A value of 0 will force the mesh to its lowest level of detail, a value of 1 will use the default settings, and larger values will keep the mesh in a higher level of detail at farther distances.

Useful for testing level of detail transitions in the editor.

---

Material material_overlay 

- void set_material_overlay(value: Material)
- Material get_material_overlay()

The material overlay for the whole geometry.

If a material is assigned to this property, it will be rendered on top of any other active material for all the surfaces.

---

Material material_override 

- void set_material_override(value: Material)
- Material get_material_override()

The material override for the whole geometry.

If a material is assigned to this property, it will be used instead of any material set in any material slot of the mesh.

---

float transparency = 0.0 

- void set_transparency(value: float)
- float get_transparency()

The transparency applied to the whole geometry (as a multiplier of the materials' existing transparency). 0.0 is fully opaque, while 1.0 is fully transparent. Values greater than 0.0 (exclusive) will force the geometry's materials to go through the transparent pipeline, which is slower to render and can exhibit rendering issues due to incorrect transparency sorting. However, unlike using a transparent material, setting transparency to a value greater than 0.0 (exclusive) will not disable shadow rendering.

In spatial shaders, 1.0 - transparency is set as the default value of the ALPHA built-in.

Note: transparency is clamped between 0.0 and 1.0, so this property cannot be used to make transparent materials more opaque than they originally are.

Note: Only supported when using the Forward+ rendering method. When using the Mobile or Compatibility rendering method, transparency is ignored and is considered as always being 0.0.

---

float visibility_range_begin = 0.0 

- void set_visibility_range_begin(value: float)
- float get_visibility_range_begin()

Starting distance from which the GeometryInstance3D will be visible, taking visibility_range_begin_margin into account as well. The default value of 0 is used to disable the range check.

---

float visibility_range_begin_margin = 0.0 

- void set_visibility_range_begin_margin(value: float)
- float get_visibility_range_begin_margin()

Margin for the visibility_range_begin threshold. The GeometryInstance3D will only change its visibility state when it goes over or under the visibility_range_begin threshold by this amount.

If visibility_range_fade_mode is VISIBILITY_RANGE_FADE_DISABLED, this acts as a hysteresis distance. If visibility_range_fade_mode is VISIBILITY_RANGE_FADE_SELF or VISIBILITY_RANGE_FADE_DEPENDENCIES, this acts as a fade transition distance and must be set to a value greater than 0.0 for the effect to be noticeable.

---

float visibility_range_end = 0.0 

- void set_visibility_range_end(value: float)
- float get_visibility_range_end()

Distance from which the GeometryInstance3D will be hidden, taking visibility_range_end_margin into account as well. The default value of 0 is used to disable the range check.

---

float visibility_range_end_margin = 0.0 

- void set_visibility_range_end_margin(value: float)
- float get_visibility_range_end_margin()

Margin for the visibility_range_end threshold. The GeometryInstance3D will only change its visibility state when it goes over or under the visibility_range_end threshold by this amount.

If visibility_range_fade_mode is VISIBILITY_RANGE_FADE_DISABLED, this acts as a hysteresis distance. If visibility_range_fade_mode is VISIBILITY_RANGE_FADE_SELF or VISIBILITY_RANGE_FADE_DEPENDENCIES, this acts as a fade transition distance and must be set to a value greater than 0.0 for the effect to be noticeable.

---

VisibilityRangeFadeMode visibility_range_fade_mode = 0 

- void set_visibility_range_fade_mode(value: VisibilityRangeFadeMode)
- VisibilityRangeFadeMode get_visibility_range_fade_mode()

Controls which instances will be faded when approaching the limits of the visibility range.

---

## Method Descriptions

Variant get_instance_shader_parameter(name: StringName) const 

Get the value of a shader parameter as set on this instance.

---

void set_instance_shader_parameter(name: StringName, value: Variant) 

Set the value of a shader uniform for this instance only (per-instance uniform). See also ShaderMaterial.set_shader_parameter() to assign a uniform on all instances using the same ShaderMaterial.

Note: For a shader uniform to be assignable on a per-instance basis, it must be defined with instance uniform ... rather than uniform ... in the shader code.

Note: name is case-sensitive and must match the name of the uniform in the code exactly (not the capitalized name in the inspector).

Note: Per-instance shader uniforms are only available in Spatial and CanvasItem shaders, but not for Fog, Sky, or Particles shaders.
# GPUParticles2D

Inherits: Node2D < CanvasItem < Node < Object

A 2D particle emitter.

## Description

2D particle node used to create a variety of particle systems and effects. GPUParticles2D features an emitter that generates some number of particles at a given rate.

Use the process_material property to add a ParticleProcessMaterial to configure particle appearance and behavior. Alternatively, you can add a ShaderMaterial which will be applied to all particles.

2D particles can optionally collide with LightOccluder2D, but they don't collide with PhysicsBody2D nodes.

## Tutorials

- Particle systems (2D)
- 2D Particles Demo [https://godotengine.org/asset-library/asset/2724]
- 2D Dodge The Creeps Demo (uses GPUParticles2D for the trail behind the player) [https://godotengine.org/asset-library/asset/2712]

## Properties

int | amount | 8
float | amount_ratio | 1.0
float | collision_base_size | 1.0
DrawOrder | draw_order | 1
bool | emitting | true
float | explosiveness | 0.0
int | fixed_fps | 30
bool | fract_delta | true
float | interp_to_end | 0.0
bool | interpolate | true
float | lifetime | 1.0
bool | local_coords | false
bool | one_shot | false
float | preprocess | 0.0
Material | process_material |
float | randomness | 0.0
int | seed | 0
float | speed_scale | 1.0
NodePath | sub_emitter | NodePath("")
Texture2D | texture |
bool | trail_enabled | false
float | trail_lifetime | 0.3
int | trail_section_subdivisions | 4
int | trail_sections | 8
bool | use_fixed_seed | false
Rect2 | visibility_rect | Rect2(-100, -100, 200, 200)

## Methods

Rect2 | capture_rect() const
void | convert_from_particles(particles: Node)
void | emit_particle(xform: Transform2D, velocity: Vector2, color: Color, custom: Color, flags: int)
void | request_particles_process(process_time: float, process_time_residual: float = 0)
void | restart(keep_seed: bool = false)

---

## Signals

finished() 

Emitted when all active particles have finished processing. To immediately restart the emission cycle, call restart().

This signal is never emitted when one_shot is disabled, as particles will be emitted and processed continuously.

Note: For one_shot emitters, due to the particles being computed on the GPU, there may be a short period after receiving the signal during which setting emitting to true will not restart the emission cycle. This delay is avoided by instead calling restart().

---

## Enumerations

enum DrawOrder
DrawOrder DRAW_ORDER_INDEX = 0

Particles are drawn in the order emitted.

DrawOrder DRAW_ORDER_LIFETIME = 1

Particles are drawn in order of remaining lifetime. In other words, the particle with the highest lifetime is drawn at the front.

DrawOrder DRAW_ORDER_REVERSE_LIFETIME = 2

Particles are drawn in reverse order of remaining lifetime. In other words, the particle with the lowest lifetime is drawn at the front.

---

enum EmitFlags
EmitFlags EMIT_FLAG_POSITION = 1

Particle starts at the specified position.

EmitFlags EMIT_FLAG_ROTATION_SCALE = 2

Particle starts with specified rotation and scale.

EmitFlags EMIT_FLAG_VELOCITY = 4

Particle starts with the specified velocity vector, which defines the emission direction and speed.

EmitFlags EMIT_FLAG_COLOR = 8

Particle starts with specified color.

EmitFlags EMIT_FLAG_CUSTOM = 16

Particle starts with specified CUSTOM data.

---

## Property Descriptions

int amount = 8 

- void set_amount(value: int)
- int get_amount()

The number of particles to emit in one emission cycle. The effective emission rate is (amount * amount_ratio) / lifetime particles per second. Higher values will increase GPU requirements, even if not all particles are visible at a given time or if amount_ratio is decreased.

Note: Changing this value will cause the particle system to restart. To avoid this, change amount_ratio instead.

---

float amount_ratio = 1.0 

- void set_amount_ratio(value: float)
- float get_amount_ratio()

The ratio of particles that should actually be emitted. If set to a value lower than 1.0, this will set the amount of emitted particles throughout the lifetime to amount * amount_ratio. Unlike changing amount, changing amount_ratio while emitting does not affect already-emitted particles and doesn't cause the particle system to restart. amount_ratio can be used to create effects that make the number of emitted particles vary over time.

Note: Reducing the amount_ratio has no performance benefit, since resources need to be allocated and processed for the total amount of particles regardless of the amount_ratio. If you don't intend to change the number of particles emitted while the particles are emitting, make sure amount_ratio is set to 1 and change amount to your liking instead.

---

float collision_base_size = 1.0 

- void set_collision_base_size(value: float)
- float get_collision_base_size()

Multiplier for particle's collision radius. 1.0 corresponds to the size of the sprite. If particles appear to sink into the ground when colliding, increase this value. If particles appear to float when colliding, decrease this value. Only effective if ParticleProcessMaterial.collision_mode is ParticleProcessMaterial.COLLISION_RIGID or ParticleProcessMaterial.COLLISION_HIDE_ON_CONTACT.

Note: Particles always have a spherical collision shape.

---

DrawOrder draw_order = 1 

- void set_draw_order(value: DrawOrder)
- DrawOrder get_draw_order()

Particle draw order.

---

bool emitting = true 

- void set_emitting(value: bool)
- bool is_emitting()

If true, particles are being emitted. emitting can be used to start and stop particles from emitting. However, if one_shot is true setting emitting to true will not restart the emission cycle unless all active particles have finished processing. Use the finished signal to be notified once all active particles finish processing.

Note: For one_shot emitters, due to the particles being computed on the GPU, there may be a short period after receiving the finished signal during which setting this to true will not restart the emission cycle.

Tip: If your one_shot emitter needs to immediately restart emitting particles once finished signal is received, consider calling restart() instead of setting emitting.

---

float explosiveness = 0.0 

- void set_explosiveness_ratio(value: float)
- float get_explosiveness_ratio()

How rapidly particles in an emission cycle are emitted. If greater than 0, there will be a gap in emissions before the next cycle begins.

---

int fixed_fps = 30 

- void set_fixed_fps(value: int)
- int get_fixed_fps()

The particle system's frame rate is fixed to a value. For example, changing the value to 2 will make the particles render at 2 frames per second. Note this does not slow down the simulation of the particle system itself.

---

bool fract_delta = true 

- void set_fractional_delta(value: bool)
- bool get_fractional_delta()

If true, results in fractional delta calculation which has a smoother particles display effect.

---

float interp_to_end = 0.0 

- void set_interp_to_end(value: float)
- float get_interp_to_end()

Causes all the particles in this node to interpolate towards the end of their lifetime.

Note: This only works when used with a ParticleProcessMaterial. It needs to be manually implemented for custom process shaders.

---

bool interpolate = true 

- void set_interpolate(value: bool)
- bool get_interpolate()

Enables particle interpolation, which makes the particle movement smoother when their fixed_fps is lower than the screen refresh rate.

---

float lifetime = 1.0 

- void set_lifetime(value: float)
- float get_lifetime()

The amount of time each particle will exist (in seconds). The effective emission rate is (amount * amount_ratio) / lifetime particles per second.

---

bool local_coords = false 

- void set_use_local_coordinates(value: bool)
- bool get_use_local_coordinates()

If true, particles use the parent node's coordinate space (known as local coordinates). This will cause particles to move and rotate along the GPUParticles2D node (and its parents) when it is moved or rotated. If false, particles use global coordinates; they will not move or rotate along the GPUParticles2D node (and its parents) when it is moved or rotated.

---

bool one_shot = false 

- void set_one_shot(value: bool)
- bool get_one_shot()

If true, only one emission cycle occurs. If set true during a cycle, emission will stop at the cycle's end.

---

float preprocess = 0.0 

- void set_pre_process_time(value: float)
- float get_pre_process_time()

Particle system starts as if it had already run for this many seconds.

Note: This can be very expensive if set to a high number as it requires running the particle shader a number of times equal to the fixed_fps (or 30, if fixed_fps is 0) for every second. In extreme cases it can even lead to a GPU crash due to the volume of work done in a single frame.

---

Material process_material 

- void set_process_material(value: Material)
- Material get_process_material()

Material for processing particles. Can be a ParticleProcessMaterial or a ShaderMaterial.

---

float randomness = 0.0 

- void set_randomness_ratio(value: float)
- float get_randomness_ratio()

Emission lifetime randomness ratio.

---

int seed = 0 

- void set_seed(value: int)
- int get_seed()

Sets the random seed used by the particle system. Only effective if use_fixed_seed is true.

---

float speed_scale = 1.0 

- void set_speed_scale(value: float)
- float get_speed_scale()

Particle system's running speed scaling ratio. A value of 0 can be used to pause the particles.

---

NodePath sub_emitter = NodePath("") 

- void set_sub_emitter(value: NodePath)
- NodePath get_sub_emitter()

Path to another GPUParticles2D node that will be used as a subemitter (see ParticleProcessMaterial.sub_emitter_mode). Subemitters can be used to achieve effects such as fireworks, sparks on collision, bubbles popping into water drops, and more.

Note: When sub_emitter is set, the target GPUParticles2D node will no longer emit particles on its own.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

Particle texture. If null, particles will be squares with a size of 1×1 pixels.

Note: To use a flipbook texture, assign a new CanvasItemMaterial to the GPUParticles2D's CanvasItem.material property, then enable CanvasItemMaterial.particles_animation and set CanvasItemMaterial.particles_anim_h_frames, CanvasItemMaterial.particles_anim_v_frames, and CanvasItemMaterial.particles_anim_loop to match the flipbook texture.

---

bool trail_enabled = false 

- void set_trail_enabled(value: bool)
- bool is_trail_enabled()

If true, enables particle trails using a mesh skinning system.

Note: Unlike GPUParticles3D, the number of trail sections and subdivisions is set with the trail_sections and trail_section_subdivisions properties.

---

float trail_lifetime = 0.3 

- void set_trail_lifetime(value: float)
- float get_trail_lifetime()

The amount of time the particle's trail should represent (in seconds). Only effective if trail_enabled is true.

---

int trail_section_subdivisions = 4 

- void set_trail_section_subdivisions(value: int)
- int get_trail_section_subdivisions()

The number of subdivisions to use for the particle trail rendering. Higher values can result in smoother trail curves, at the cost of performance due to increased mesh complexity. See also trail_sections. Only effective if trail_enabled is true.

---

int trail_sections = 8 

- void set_trail_sections(value: int)
- int get_trail_sections()

The number of sections to use for the particle trail rendering. Higher values can result in smoother trail curves, at the cost of performance due to increased mesh complexity. See also trail_section_subdivisions. Only effective if trail_enabled is true.

---

bool use_fixed_seed = false 

- void set_use_fixed_seed(value: bool)
- bool get_use_fixed_seed()

If true, particles will use the same seed for every simulation using the seed defined in seed. This is useful for situations where the visual outcome should be consistent across replays, for example when using Movie Maker mode.

---

Rect2 visibility_rect = Rect2(-100, -100, 200, 200) 

- void set_visibility_rect(value: Rect2)
- Rect2 get_visibility_rect()

The Rect2 that determines the node's region which needs to be visible on screen for the particle system to be active.

Grow the rect if particles suddenly appear/disappear when the node enters/exits the screen. The Rect2 can be grown via code or with the Particles → Generate Visibility Rect editor tool.

---

## Method Descriptions

Rect2 capture_rect() const 

Returns a rectangle containing the positions of all existing particles.

Note: When using threaded rendering this method synchronizes the rendering thread. Calling it often may have a negative impact on performance.

---

void convert_from_particles(particles: Node) 

Sets this node's properties to match a given CPUParticles2D node.

---

void emit_particle(xform: Transform2D, velocity: Vector2, color: Color, custom: Color, flags: int) 

Emits a single particle. Whether xform, velocity, color and custom are applied depends on the value of flags. See EmitFlags.

The default ParticleProcessMaterial will overwrite color and use the contents of custom as (rotation, age, animation, lifetime).

Note: emit_particle() is only supported on the Forward+ and Mobile rendering methods, not Compatibility.

---

void request_particles_process(process_time: float, process_time_residual: float = 0) 

Requests the particles to process for extra process time during a single frame.

process_time defines the time that the particles will process while emitting is on. process_time_residual defines the time that particles will process with emitting turned off for the simulation. When combined with speed_scale set to 0.0, this is useful to be able to seek a particle system timeline.

---

void restart(keep_seed: bool = false) 

Restarts the particle emission cycle, clearing existing particles. To avoid particles vanishing from the viewport, wait for the finished signal before calling.

Note: The finished signal is only emitted by one_shot emitters.

If keep_seed is true, the current random seed will be preserved. Useful for seeking and playback.
# GPUParticles3D

Inherits: GeometryInstance3D < VisualInstance3D < Node3D < Node < Object

A 3D particle emitter.

## Description

3D particle node used to create a variety of particle systems and effects. GPUParticles3D features an emitter that generates some number of particles at a given rate.

Use process_material to add a ParticleProcessMaterial to configure particle appearance and behavior. Alternatively, you can add a ShaderMaterial which will be applied to all particles.

## Tutorials

- Particle systems (3D)
- Controlling thousands of fish with Particles
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

int | amount | 8
float | amount_ratio | 1.0
float | collision_base_size | 0.01
DrawOrder | draw_order | 0
Mesh | draw_pass_1 |
Mesh | draw_pass_2 |
Mesh | draw_pass_3 |
Mesh | draw_pass_4 |
int | draw_passes | 1
Skin | draw_skin |
bool | emitting | true
float | explosiveness | 0.0
int | fixed_fps | 30
bool | fract_delta | true
float | interp_to_end | 0.0
bool | interpolate | true
float | lifetime | 1.0
bool | local_coords | false
bool | one_shot | false
float | preprocess | 0.0
Material | process_material |
float | randomness | 0.0
int | seed | 0
float | speed_scale | 1.0
NodePath | sub_emitter | NodePath("")
bool | trail_enabled | false
float | trail_lifetime | 0.3
TransformAlign | transform_align | 0
ParticlesTransformAlignAxis | transform_align_axis |
ParticlesTransformAlignCustomSrc | transform_align_channel_filter |
bool | use_fixed_seed | false
AABB | visibility_aabb | AABB(-4, -4, -4, 8, 8, 8)

## Methods

AABB | capture_aabb() const
void | convert_from_particles(particles: Node)
void | emit_particle(xform: Transform3D, velocity: Vector3, color: Color, custom: Color, flags: int)
Mesh | get_draw_pass_mesh(pass: int) const
void | request_particles_process(process_time: float, process_time_residual: float = 0.0)
void | restart(keep_seed: bool = false)
void | set_draw_pass_mesh(pass: int, mesh: Mesh)

---

## Signals

finished() 

Emitted when all active particles have finished processing. To immediately restart the emission cycle, call restart().

This signal is never emitted when one_shot is disabled, as particles will be emitted and processed continuously.

Note: For one_shot emitters, due to the particles being computed on the GPU, there may be a short period after receiving the signal during which setting emitting to true will not restart the emission cycle. This delay is avoided by instead calling restart().

---

## Enumerations

enum DrawOrder
DrawOrder DRAW_ORDER_INDEX = 0

Particles are drawn in the order emitted.

DrawOrder DRAW_ORDER_LIFETIME = 1

Particles are drawn in order of remaining lifetime. In other words, the particle with the highest lifetime is drawn at the front.

DrawOrder DRAW_ORDER_REVERSE_LIFETIME = 2

Particles are drawn in reverse order of remaining lifetime. In other words, the particle with the lowest lifetime is drawn at the front.

DrawOrder DRAW_ORDER_VIEW_DEPTH = 3

Particles are drawn in order of depth.

---

enum EmitFlags
EmitFlags EMIT_FLAG_POSITION = 1

Particle starts at the specified position.

EmitFlags EMIT_FLAG_ROTATION_SCALE = 2

Particle starts with specified rotation and scale.

EmitFlags EMIT_FLAG_VELOCITY = 4

Particle starts with the specified velocity vector, which defines the emission direction and speed.

EmitFlags EMIT_FLAG_COLOR = 8

Particle starts with specified color.

EmitFlags EMIT_FLAG_CUSTOM = 16

Particle starts with specified CUSTOM data.

---

enum TransformAlign
TransformAlign TRANSFORM_ALIGN_DISABLED = 0

Do not align particle transforms relative to the camera or velocity.

TransformAlign TRANSFORM_ALIGN_Z_BILLBOARD = 1

Align each particle's Z axis to face the camera.

TransformAlign TRANSFORM_ALIGN_Y_TO_VELOCITY = 2

Align each particle's Y axis to the velocity vector.

TransformAlign TRANSFORM_ALIGN_Z_BILLBOARD_Y_TO_VELOCITY = 3

Align each particle's Z axis to face the camera and Y axis to the velocity vector.

TransformAlign TRANSFORM_ALIGN_LOCAL_BILLBOARD = 4

Align each particle's Z axis to face the camera, while preserving a given axis (X or Y).

---

## Constants

MAX_DRAW_PASSES = 4 

Maximum number of draw passes supported.

---

## Property Descriptions

int amount = 8 

- void set_amount(value: int)
- int get_amount()

The number of particles to emit in one emission cycle. The effective emission rate is (amount * amount_ratio) / lifetime particles per second. Higher values will increase GPU requirements, even if not all particles are visible at a given time or if amount_ratio is decreased.

Note: Changing this value will cause the particle system to restart. To avoid this, change amount_ratio instead.

---

float amount_ratio = 1.0 

- void set_amount_ratio(value: float)
- float get_amount_ratio()

The ratio of particles that should actually be emitted. If set to a value lower than 1.0, this will set the amount of emitted particles throughout the lifetime to amount * amount_ratio. Unlike changing amount, changing amount_ratio while emitting does not affect already-emitted particles and doesn't cause the particle system to restart. amount_ratio can be used to create effects that make the number of emitted particles vary over time.

Note: Reducing the amount_ratio has no performance benefit, since resources need to be allocated and processed for the total amount of particles regardless of the amount_ratio. If you don't intend to change the number of particles emitted while the particles are emitting, make sure amount_ratio is set to 1 and change amount to your liking instead.

---

float collision_base_size = 0.01 

- void set_collision_base_size(value: float)
- float get_collision_base_size()

The base diameter for particle collision in meters. If particles appear to sink into the ground when colliding, increase this value. If particles appear to float when colliding, decrease this value. Only effective if ParticleProcessMaterial.collision_mode is ParticleProcessMaterial.COLLISION_RIGID or ParticleProcessMaterial.COLLISION_HIDE_ON_CONTACT.

Note: Particles always have a spherical collision shape.

---

DrawOrder draw_order = 0 

- void set_draw_order(value: DrawOrder)
- DrawOrder get_draw_order()

Particle draw order.

Note: DRAW_ORDER_INDEX is the only option that supports motion vectors for effects like TAA. It is suggested to use this draw order if the particles are opaque to fix ghosting artifacts.

---

Mesh draw_pass_1 

- void set_draw_pass_mesh(pass: int, mesh: Mesh)
- Mesh get_draw_pass_mesh(pass: int) const

Mesh that is drawn for the first draw pass.

---

Mesh draw_pass_2 

- void set_draw_pass_mesh(pass: int, mesh: Mesh)
- Mesh get_draw_pass_mesh(pass: int) const

Mesh that is drawn for the second draw pass.

---

Mesh draw_pass_3 

- void set_draw_pass_mesh(pass: int, mesh: Mesh)
- Mesh get_draw_pass_mesh(pass: int) const

Mesh that is drawn for the third draw pass.

---

Mesh draw_pass_4 

- void set_draw_pass_mesh(pass: int, mesh: Mesh)
- Mesh get_draw_pass_mesh(pass: int) const

Mesh that is drawn for the fourth draw pass.

---

int draw_passes = 1 

- void set_draw_passes(value: int)
- int get_draw_passes()

The number of draw passes when rendering particles.

---

Skin draw_skin 

- void set_skin(value: Skin)
- Skin get_skin()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool emitting = true 

- void set_emitting(value: bool)
- bool is_emitting()

If true, particles are being emitted. emitting can be used to start and stop particles from emitting. However, if one_shot is true setting emitting to true will not restart the emission cycle unless all active particles have finished processing. Use the finished signal to be notified once all active particles finish processing.

Note: For one_shot emitters, due to the particles being computed on the GPU, there may be a short period after receiving the finished signal during which setting this to true will not restart the emission cycle.

Tip: If your one_shot emitter needs to immediately restart emitting particles once finished signal is received, consider calling restart() instead of setting emitting.

---

float explosiveness = 0.0 

- void set_explosiveness_ratio(value: float)
- float get_explosiveness_ratio()

Time ratio between each emission. If 0, particles are emitted continuously. If 1, all particles are emitted simultaneously.

---

int fixed_fps = 30 

- void set_fixed_fps(value: int)
- int get_fixed_fps()

The particle system's frame rate is fixed to a value. For example, changing the value to 2 will make the particles render at 2 frames per second. Note this does not slow down the simulation of the particle system itself.

---

bool fract_delta = true 

- void set_fractional_delta(value: bool)
- bool get_fractional_delta()

If true, results in fractional delta calculation which has a smoother particles display effect.

---

float interp_to_end = 0.0 

- void set_interp_to_end(value: float)
- float get_interp_to_end()

Causes all the particles in this node to interpolate towards the end of their lifetime.

Note: This only works when used with a ParticleProcessMaterial. It needs to be manually implemented for custom process shaders.

---

bool interpolate = true 

- void set_interpolate(value: bool)
- bool get_interpolate()

Enables particle interpolation, which makes the particle movement smoother when their fixed_fps is lower than the screen refresh rate.

---

float lifetime = 1.0 

- void set_lifetime(value: float)
- float get_lifetime()

The amount of time each particle will exist (in seconds). The effective emission rate is (amount * amount_ratio) / lifetime particles per second.

---

bool local_coords = false 

- void set_use_local_coordinates(value: bool)
- bool get_use_local_coordinates()

If true, particles use the parent node's coordinate space (known as local coordinates). This will cause particles to move and rotate along the GPUParticles3D node (and its parents) when it is moved or rotated. If false, particles use global coordinates; they will not move or rotate along the GPUParticles3D node (and its parents) when it is moved or rotated.

---

bool one_shot = false 

- void set_one_shot(value: bool)
- bool get_one_shot()

If true, only the number of particles equal to amount will be emitted.

---

float preprocess = 0.0 

- void set_pre_process_time(value: float)
- float get_pre_process_time()

Amount of time to preprocess the particles before animation starts. Lets you start the animation some time after particles have started emitting.

Note: This can be very expensive if set to a high number as it requires running the particle shader a number of times equal to the fixed_fps (or 30, if fixed_fps is 0) for every second. In extreme cases it can even lead to a GPU crash due to the volume of work done in a single frame.

---

Material process_material 

- void set_process_material(value: Material)
- Material get_process_material()

Material for processing particles. Can be a ParticleProcessMaterial or a ShaderMaterial.

---

float randomness = 0.0 

- void set_randomness_ratio(value: float)
- float get_randomness_ratio()

Emission randomness ratio.

---

int seed = 0 

- void set_seed(value: int)
- int get_seed()

Sets the random seed used by the particle system. Only effective if use_fixed_seed is true.

---

float speed_scale = 1.0 

- void set_speed_scale(value: float)
- float get_speed_scale()

Speed scaling ratio. A value of 0 can be used to pause the particles.

---

NodePath sub_emitter = NodePath("") 

- void set_sub_emitter(value: NodePath)
- NodePath get_sub_emitter()

Path to another GPUParticles3D node that will be used as a subemitter (see ParticleProcessMaterial.sub_emitter_mode). Subemitters can be used to achieve effects such as fireworks, sparks on collision, bubbles popping into water drops, and more.

Note: When sub_emitter is set, the target GPUParticles3D node will no longer emit particles on its own.

---

bool trail_enabled = false 

- void set_trail_enabled(value: bool)
- bool is_trail_enabled()

If true, enables particle trails using a mesh skinning system. Designed to work with RibbonTrailMesh and TubeTrailMesh.

Note: BaseMaterial3D.use_particle_trails must also be enabled on the particle mesh's material. Otherwise, setting trail_enabled to true will have no effect.

Note: Unlike GPUParticles2D, the number of trail sections and subdivisions is set in the RibbonTrailMesh or the TubeTrailMesh's properties.

---

float trail_lifetime = 0.3 

- void set_trail_lifetime(value: float)
- float get_trail_lifetime()

The amount of time the particle's trail should represent (in seconds). Only effective if trail_enabled is true.

---

TransformAlign transform_align = 0 

- void set_transform_align(value: TransformAlign)
- TransformAlign get_transform_align()

The alignment of particles. Use this for billboarding and aligning to velocity.

---

ParticlesTransformAlignAxis transform_align_axis 

- void set_transform_align_axis(value: ParticlesTransformAlignAxis)
- ParticlesTransformAlignAxis get_transform_align_axis()

When using transform align local billboard, which axis to use for the billboarding. Supports only X or Y.

---

ParticlesTransformAlignCustomSrc transform_align_channel_filter 

- void set_transform_align_channel_filter(value: ParticlesTransformAlignCustomSrc)
- ParticlesTransformAlignCustomSrc get_transform_align_channel_filter()

In the case of billboarded particles, which custom channel to read from to calculate their angle.

---

bool use_fixed_seed = false 

- void set_use_fixed_seed(value: bool)
- bool get_use_fixed_seed()

If true, particles will use the same seed for every simulation using the seed defined in seed. This is useful for situations where the visual outcome should be consistent across replays, for example when using Movie Maker mode.

---

AABB visibility_aabb = AABB(-4, -4, -4, 8, 8, 8) 

- void set_visibility_aabb(value: AABB)
- AABB get_visibility_aabb()

The AABB that determines the node's region which needs to be visible on screen for the particle system to be active. GeometryInstance3D.extra_cull_margin is added on each of the AABB's axes. Particle collisions and attraction will only occur within this area.

Grow the box if particles suddenly appear/disappear when the node enters/exits the screen. The AABB can be grown via code or with the Particles → Generate AABB editor tool.

Note: visibility_aabb is overridden by GeometryInstance3D.custom_aabb if that property is set to a non-default value.

---

## Method Descriptions

AABB capture_aabb() const 

Returns the axis-aligned bounding box that contains all the particles that are active in the current frame.

---

void convert_from_particles(particles: Node) 

Sets this node's properties to match a given CPUParticles3D node.

---

void emit_particle(xform: Transform3D, velocity: Vector3, color: Color, custom: Color, flags: int) 

Emits a single particle. Whether xform, velocity, color and custom are applied depends on the value of flags. See EmitFlags.

The default ParticleProcessMaterial will overwrite color and use the contents of custom as (rotation, age, animation, lifetime).

Note: emit_particle() is only supported on the Forward+ and Mobile rendering methods, not Compatibility.

---

Mesh get_draw_pass_mesh(pass: int) const 

Returns the Mesh that is drawn at index pass.

---

void request_particles_process(process_time: float, process_time_residual: float = 0.0) 

Requests the particles to process for extra process time during a single frame.

process_time defines the time that the particles will process while emitting is on. process_time_residual defines the time that particles will process with emitting turned off for the simulation. When combined with speed_scale set to 0.0, this is useful to be able to seek a particle system timeline.

---

void restart(keep_seed: bool = false) 

Restarts the particle emission cycle, clearing existing particles. To avoid particles vanishing from the viewport, wait for the finished signal before calling.

Note: The finished signal is only emitted by one_shot emitters.

If keep_seed is true, the current random seed will be preserved. Useful for seeking and playback.

---

void set_draw_pass_mesh(pass: int, mesh: Mesh) 

Sets the Mesh that is drawn at index pass.
# GPUParticlesAttractor3D

Inherits: VisualInstance3D < Node3D < Node < Object

Inherited By: GPUParticlesAttractorBox3D, GPUParticlesAttractorSphere3D, GPUParticlesAttractorVectorField3D

Abstract base class for 3D particle attractors.

## Description

Particle attractors can be used to attract particles towards the attractor's origin, or to push them away from the attractor's origin.

Particle attractors work in real-time and can be moved, rotated and scaled during gameplay. Unlike collision shapes, non-uniform scaling of attractors is also supported.

Attractors can be temporarily disabled by hiding them, or by setting their strength to 0.0.

Note: Particle attractors only affect GPUParticles3D, not CPUParticles3D.

## Properties

float | attenuation | 1.0
int | cull_mask | 4294967295
float | directionality | 0.0
float | strength | 1.0

---

## Property Descriptions

float attenuation = 1.0 

- void set_attenuation(value: float)
- float get_attenuation()

The particle attractor's attenuation. Higher values result in more gradual pushing of particles as they come closer to the attractor's origin. Zero or negative values will cause particles to be pushed very fast as soon as the touch the attractor's edges.

---

int cull_mask = 4294967295 

- void set_cull_mask(value: int)
- int get_cull_mask()

The particle rendering layers (VisualInstance3D.layers) that will be affected by the attractor. By default, all particles are affected by an attractor.

After configuring particle nodes accordingly, specific layers can be unchecked to prevent certain particles from being affected by attractors. For example, this can be used if you're using an attractor as part of a spell effect but don't want the attractor to affect unrelated weather particles at the same position.

Particle attraction can also be disabled on a per-process material basis by setting ParticleProcessMaterial.attractor_interaction_enabled on the GPUParticles3D node.

---

float directionality = 0.0 

- void set_directionality(value: float)
- float get_directionality()

Adjusts how directional the attractor is. At 0.0, the attractor is not directional at all: it will attract particles towards its center. At 1.0, the attractor is fully directional: particles will always be pushed towards local -Z (or +Z if strength is negative).

Note: If directionality is greater than 0.0, the direction in which particles are pushed can be changed by rotating the GPUParticlesAttractor3D node.

---

float strength = 1.0 

- void set_strength(value: float)
- float get_strength()

Adjusts the strength of the attractor. If strength is negative, particles will be pushed in the opposite direction. Particles will be pushed away from the attractor's origin if directionality is 0.0, or towards local +Z if directionality is greater than 0.0.
# GPUParticlesAttractorBox3D

Inherits: GPUParticlesAttractor3D < VisualInstance3D < Node3D < Node < Object

A box-shaped attractor that influences particles from GPUParticles3D nodes.

## Description

A box-shaped attractor that influences particles from GPUParticles3D nodes. Can be used to attract particles towards its origin, or to push them away from its origin.

Particle attractors work in real-time and can be moved, rotated and scaled during gameplay. Unlike collision shapes, non-uniform scaling of attractors is also supported.

Note: Particle attractors only affect GPUParticles3D, not CPUParticles3D.

## Properties

Vector3 | size | Vector3(2, 2, 2)

---

## Property Descriptions

Vector3 size = Vector3(2, 2, 2) 

- void set_size(value: Vector3)
- Vector3 get_size()

The attractor box's size in 3D units.
# GPUParticlesAttractorSphere3D

Inherits: GPUParticlesAttractor3D < VisualInstance3D < Node3D < Node < Object

A spheroid-shaped attractor that influences particles from GPUParticles3D nodes.

## Description

A spheroid-shaped attractor that influences particles from GPUParticles3D nodes. Can be used to attract particles towards its origin, or to push them away from its origin.

Particle attractors work in real-time and can be moved, rotated and scaled during gameplay. Unlike collision shapes, non-uniform scaling of attractors is also supported.

Note: Particle attractors only affect GPUParticles3D, not CPUParticles3D.

## Properties

float | radius | 1.0

---

## Property Descriptions

float radius = 1.0 

- void set_radius(value: float)
- float get_radius()

The attractor sphere's radius in 3D units.

Note: Stretched ellipses can be obtained by using non-uniform scaling on the GPUParticlesAttractorSphere3D node.
# GPUParticlesAttractorVectorField3D

Inherits: GPUParticlesAttractor3D < VisualInstance3D < Node3D < Node < Object

A box-shaped attractor with varying directions and strengths defined in it that influences particles from GPUParticles3D nodes.

## Description

A box-shaped attractor with varying directions and strengths defined in it that influences particles from GPUParticles3D nodes.

Unlike GPUParticlesAttractorBox3D, GPUParticlesAttractorVectorField3D uses a texture to affect attraction strength within the box. This can be used to create complex attraction scenarios where particles travel in different directions depending on their location. This can be useful for weather effects such as sandstorms.

Particle attractors work in real-time and can be moved, rotated and scaled during gameplay. Unlike collision shapes, non-uniform scaling of attractors is also supported.

Note: Particle attractors only affect GPUParticles3D, not CPUParticles3D.

## Properties

Vector3 | size | Vector3(2, 2, 2)
Texture3D | texture |

---

## Property Descriptions

Vector3 size = Vector3(2, 2, 2) 

- void set_size(value: Vector3)
- Vector3 get_size()

The size of the vector field box in 3D units.

---

Texture3D texture 

- void set_texture(value: Texture3D)
- Texture3D get_texture()

The 3D texture to be used. Values are linearly interpolated between the texture's pixels.

Note: To get better performance, the 3D texture's resolution should reflect the size of the attractor. Since particle attraction is usually low-frequency data, the texture can be kept at a low resolution such as 64×64×64.
# GPUParticlesCollision3D

Inherits: VisualInstance3D < Node3D < Node < Object

Inherited By: GPUParticlesCollisionBox3D, GPUParticlesCollisionHeightField3D, GPUParticlesCollisionSDF3D, GPUParticlesCollisionSphere3D

Abstract base class for 3D particle collision shapes affecting GPUParticles3D nodes.

## Description

Particle collision shapes can be used to make particles stop or bounce against them.

Particle collision shapes work in real-time and can be moved, rotated and scaled during gameplay. Unlike attractors, non-uniform scaling of collision shapes is not supported.

Particle collision shapes can be temporarily disabled by hiding them.

Note: ParticleProcessMaterial.collision_mode must be ParticleProcessMaterial.COLLISION_RIGID or ParticleProcessMaterial.COLLISION_HIDE_ON_CONTACT on the GPUParticles3D's process material for collision to work.

Note: Particle collision only affects GPUParticles3D, not CPUParticles3D.

Note: Particles pushed by a collider that is being moved will not be interpolated, which can result in visible stuttering. This can be alleviated by setting GPUParticles3D.fixed_fps to 0 or a value that matches or exceeds the target framerate.

## Properties

int | cull_mask | 4294967295

---

## Property Descriptions

int cull_mask = 4294967295 

- void set_cull_mask(value: int)
- int get_cull_mask()

The particle rendering layers (VisualInstance3D.layers) that will be affected by the collision shape. By default, all particles that have ParticleProcessMaterial.collision_mode set to ParticleProcessMaterial.COLLISION_RIGID or ParticleProcessMaterial.COLLISION_HIDE_ON_CONTACT will be affected by a collision shape.

After configuring particle nodes accordingly, specific layers can be unchecked to prevent certain particles from being affected by colliders. For example, this can be used if you're using a collider as part of a spell effect but don't want the collider to affect unrelated weather particles at the same position.

Particle collision can also be disabled on a per-process material basis by setting ParticleProcessMaterial.collision_mode on the GPUParticles3D node.
# GPUParticlesCollisionBox3D

Inherits: GPUParticlesCollision3D < VisualInstance3D < Node3D < Node < Object

A box-shaped 3D particle collision shape affecting GPUParticles3D nodes.

## Description

A box-shaped 3D particle collision shape affecting GPUParticles3D nodes.

Particle collision shapes work in real-time and can be moved, rotated and scaled during gameplay. Unlike attractors, non-uniform scaling of collision shapes is not supported.

Note: ParticleProcessMaterial.collision_mode must be ParticleProcessMaterial.COLLISION_RIGID or ParticleProcessMaterial.COLLISION_HIDE_ON_CONTACT on the GPUParticles3D's process material for collision to work.

Note: Particle collision only affects GPUParticles3D, not CPUParticles3D.

## Properties

Vector3 | size | Vector3(2, 2, 2)

---

## Property Descriptions

Vector3 size = Vector3(2, 2, 2) 

- void set_size(value: Vector3)
- Vector3 get_size()

The collision box's size in 3D units.
# GPUParticlesCollisionHeightField3D

Inherits: GPUParticlesCollision3D < VisualInstance3D < Node3D < Node < Object

A real-time heightmap-shaped 3D particle collision shape affecting GPUParticles3D nodes.

## Description

A real-time heightmap-shaped 3D particle collision shape affecting GPUParticles3D nodes.

Heightmap shapes allow for efficiently representing collisions for convex and concave objects with a single "floor" (such as terrain). This is less flexible than GPUParticlesCollisionSDF3D, but it doesn't require a baking step.

GPUParticlesCollisionHeightField3D can also be regenerated in real-time when it is moved, when the camera moves, or even continuously. This makes GPUParticlesCollisionHeightField3D a good choice for weather effects such as rain and snow and games with highly dynamic geometry. However, this class is limited since heightmaps cannot represent overhangs (e.g. indoors or caves).

Note: ParticleProcessMaterial.collision_mode must be true on the GPUParticles3D's process material for collision to work.

Note: Particle collision only affects GPUParticles3D, not CPUParticles3D.

## Properties

bool | follow_camera_enabled | false
int | heightfield_mask | 1048575
Resolution | resolution | 2
Vector3 | size | Vector3(2, 2, 2)
UpdateMode | update_mode | 0

## Methods

bool | get_heightfield_mask_value(layer_number: int) const
void | set_heightfield_mask_value(layer_number: int, value: bool)

---

## Enumerations

enum Resolution
Resolution RESOLUTION_256 = 0

Generate a 256×256 heightmap. Intended for small-scale scenes, or larger scenes with no distant particles.

Resolution RESOLUTION_512 = 1

Generate a 512×512 heightmap. Intended for medium-scale scenes, or larger scenes with no distant particles.

Resolution RESOLUTION_1024 = 2

Generate a 1024×1024 heightmap. Intended for large scenes with distant particles.

Resolution RESOLUTION_2048 = 3

Generate a 2048×2048 heightmap. Intended for very large scenes with distant particles.

Resolution RESOLUTION_4096 = 4

Generate a 4096×4096 heightmap. Intended for huge scenes with distant particles.

Resolution RESOLUTION_8192 = 5

Generate a 8192×8192 heightmap. Intended for gigantic scenes with distant particles.

Resolution RESOLUTION_MAX = 6

Represents the size of the Resolution enum.

---

enum UpdateMode
UpdateMode UPDATE_MODE_WHEN_MOVED = 0

Only update the heightmap when the GPUParticlesCollisionHeightField3D node is moved, or when the camera moves if follow_camera_enabled is true. An update can be forced by slightly moving the GPUParticlesCollisionHeightField3D in any direction, or by calling RenderingServer.particles_collision_height_field_update().

UpdateMode UPDATE_MODE_ALWAYS = 1

Update the heightmap every frame. This has a significant performance cost. This update should only be used when geometry that particles can collide with changes significantly during gameplay.

---

## Property Descriptions

bool follow_camera_enabled = false 

- void set_follow_camera_enabled(value: bool)
- bool is_follow_camera_enabled()

If true, the GPUParticlesCollisionHeightField3D will follow the current camera in global space. The GPUParticlesCollisionHeightField3D does not need to be a child of the Camera3D node for this to work.

Following the camera has a performance cost, as it will force the heightmap to update whenever the camera moves. Consider lowering resolution to improve performance if follow_camera_enabled is true.

---

int heightfield_mask = 1048575 

- void set_heightfield_mask(value: int)
- int get_heightfield_mask()

The visual layers to account for when updating the heightmap. Only MeshInstance3Ds whose VisualInstance3D.layers match with this heightfield_mask will be included in the heightmap collision update. By default, all 20 user-visible layers are taken into account for updating the heightmap collision.

Note: Since the heightfield_mask allows for 32 layers to be stored in total, there are an additional 12 layers that are only used internally by the engine and aren't exposed in the editor. Setting heightfield_mask using a script allows you to toggle those reserved layers, which can be useful for editor plugins.

To adjust heightfield_mask more easily using a script, use get_heightfield_mask_value() and set_heightfield_mask_value().

---

Resolution resolution = 2 

- void set_resolution(value: Resolution)
- Resolution get_resolution()

Higher resolutions can represent small details more accurately in large scenes, at the cost of lower performance. If update_mode is UPDATE_MODE_ALWAYS, consider using the lowest resolution possible.

---

Vector3 size = Vector3(2, 2, 2) 

- void set_size(value: Vector3)
- Vector3 get_size()

The collision heightmap's size in 3D units. To improve heightmap quality, size should be set as small as possible while covering the parts of the scene you need.

---

UpdateMode update_mode = 0 

- void set_update_mode(value: UpdateMode)
- UpdateMode get_update_mode()

The update policy to use for the generated heightmap.

---

## Method Descriptions

bool get_heightfield_mask_value(layer_number: int) const 

Returns true if the specified layer of the heightfield_mask is enabled, given a layer_number between 1 and 20, inclusive.

---

void set_heightfield_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the heightfield_mask, given a layer_number between 1 and 20, inclusive.
# GPUParticlesCollisionSDF3D

Inherits: GPUParticlesCollision3D < VisualInstance3D < Node3D < Node < Object

A baked signed distance field 3D particle collision shape affecting GPUParticles3D nodes.

## Description

A baked signed distance field 3D particle collision shape affecting GPUParticles3D nodes.

Signed distance fields (SDF) allow for efficiently representing approximate collision shapes for convex and concave objects of any shape. This is more flexible than GPUParticlesCollisionHeightField3D, but it requires a baking step.

Baking: The signed distance field texture can be baked by selecting the GPUParticlesCollisionSDF3D node in the editor, then clicking Bake SDF at the top of the 3D viewport. Any visible MeshInstance3Ds within the size will be taken into account for baking, regardless of their GeometryInstance3D.gi_mode.

Note: Baking a GPUParticlesCollisionSDF3D's texture is only possible within the editor, as there is no bake method exposed for use in exported projects. However, it's still possible to load pre-baked Texture3Ds into its texture property in an exported project.

Note: ParticleProcessMaterial.collision_mode must be ParticleProcessMaterial.COLLISION_RIGID or ParticleProcessMaterial.COLLISION_HIDE_ON_CONTACT on the GPUParticles3D's process material for collision to work.

Note: Particle collision only affects GPUParticles3D, not CPUParticles3D.

## Properties

int | bake_mask | 4294967295
Resolution | resolution | 2
Vector3 | size | Vector3(2, 2, 2)
Texture3D | texture |
float | thickness | 1.0

## Methods

bool | get_bake_mask_value(layer_number: int) const
void | set_bake_mask_value(layer_number: int, value: bool)

---

## Enumerations

enum Resolution
Resolution RESOLUTION_16 = 0

Bake a 16×16×16 signed distance field. This is the fastest option, but also the least precise.

Resolution RESOLUTION_32 = 1

Bake a 32×32×32 signed distance field.

Resolution RESOLUTION_64 = 2

Bake a 64×64×64 signed distance field.

Resolution RESOLUTION_128 = 3

Bake a 128×128×128 signed distance field.

Resolution RESOLUTION_256 = 4

Bake a 256×256×256 signed distance field.

Resolution RESOLUTION_512 = 5

Bake a 512×512×512 signed distance field. This is the slowest option, but also the most precise.

Resolution RESOLUTION_MAX = 6

Represents the size of the Resolution enum.

---

## Property Descriptions

int bake_mask = 4294967295 

- void set_bake_mask(value: int)
- int get_bake_mask()

The visual layers to account for when baking the particle collision SDF. Only MeshInstance3Ds whose VisualInstance3D.layers match with this bake_mask will be included in the generated particle collision SDF. By default, all objects are taken into account for the particle collision SDF baking.

---

Resolution resolution = 2 

- void set_resolution(value: Resolution)
- Resolution get_resolution()

The bake resolution to use for the signed distance field texture. The texture must be baked again for changes to the resolution property to be effective. Higher resolutions have a greater performance cost and take more time to bake. Higher resolutions also result in larger baked textures, leading to increased VRAM and storage space requirements. To improve performance and reduce bake times, use the lowest resolution possible for the object you're representing the collision of.

---

Vector3 size = Vector3(2, 2, 2) 

- void set_size(value: Vector3)
- Vector3 get_size()

The collision SDF's size in 3D units. To improve SDF quality, the size should be set as small as possible while covering the parts of the scene you need.

---

Texture3D texture 

- void set_texture(value: Texture3D)
- Texture3D get_texture()

The 3D texture representing the signed distance field.

---

float thickness = 1.0 

- void set_thickness(value: float)
- float get_thickness()

The collision shape's thickness. Unlike other particle colliders, GPUParticlesCollisionSDF3D is actually hollow on the inside. thickness can be increased to prevent particles from tunneling through the collision shape at high speeds, or when the GPUParticlesCollisionSDF3D is moved.

---

## Method Descriptions

bool get_bake_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the bake_mask is enabled, given a layer_number between 1 and 32.

---

void set_bake_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the bake_mask, given a layer_number between 1 and 32.
# GPUParticlesCollisionSphere3D

Inherits: GPUParticlesCollision3D < VisualInstance3D < Node3D < Node < Object

A sphere-shaped 3D particle collision shape affecting GPUParticles3D nodes.

## Description

A sphere-shaped 3D particle collision shape affecting GPUParticles3D nodes.

Particle collision shapes work in real-time and can be moved, rotated and scaled during gameplay. Unlike attractors, non-uniform scaling of collision shapes is not supported.

Note: ParticleProcessMaterial.collision_mode must be ParticleProcessMaterial.COLLISION_RIGID or ParticleProcessMaterial.COLLISION_HIDE_ON_CONTACT on the GPUParticles3D's process material for collision to work.

Note: Particle collision only affects GPUParticles3D, not CPUParticles3D.

## Properties

float | radius | 1.0

---

## Property Descriptions

float radius = 1.0 

- void set_radius(value: float)
- float get_radius()

The collision sphere's radius in 3D units.
# GraphEdit

Inherits: Control < CanvasItem < Node < Object

An editor for graph-like structures, using GraphNodes.

## Description

GraphEdit provides tools for creation, manipulation, and display of various graphs. Its main purpose in the engine is to power the visual programming systems, such as visual shaders, but it is also available for use in user projects.

GraphEdit by itself is only an empty container, representing an infinite grid where GraphNodes can be placed. Each GraphNode represents a node in the graph, a single unit of data in the connected scheme. GraphEdit, in turn, helps to control various interactions with nodes and between nodes. When the user attempts to connect, disconnect, or delete a GraphNode, a signal is emitted in the GraphEdit, but no action is taken by default. It is the responsibility of the programmer utilizing this control to implement the necessary logic to determine how each request should be handled.

Performance: It is greatly advised to enable low-processor usage mode (see OS.low_processor_usage_mode) when using GraphEdits.

Note: Keep in mind that Node.get_children() will also return the connection layer node named _connection_layer due to technical limitations. This behavior may change in future releases.

## Properties

bool | clip_contents | true (overrides Control)
bool | connection_lines_antialiased | true
float | connection_lines_curvature | 0.5
float | connection_lines_thickness | 4.0
Array[Dictionary] | connections | []
FocusMode | focus_mode | 2 (overrides Control)
GridPattern | grid_pattern | 0
bool | minimap_enabled | true
float | minimap_opacity | 0.65
Vector2 | minimap_size | Vector2(240, 160)
PanningScheme | panning_scheme | 0
bool | right_disconnects | false
Vector2 | scroll_offset | Vector2(0, 0)
bool | show_arrange_button | true
bool | show_grid | true
bool | show_grid_buttons | true
bool | show_menu | true
bool | show_minimap_button | true
bool | show_zoom_buttons | true
bool | show_zoom_label | false
int | snapping_distance | 20
bool | snapping_enabled | true
Dictionary | type_names | {}
float | zoom | 1.0
float | zoom_max | 2.0736003
float | zoom_min | 0.23256795
float | zoom_step | 1.2

## Methods

PackedVector2Array | _get_connection_line(from_position: Vector2, to_position: Vector2) virtual const
bool | _is_in_input_hotzone(in_node: Object, in_port: int, mouse_position: Vector2) virtual
bool | _is_in_output_hotzone(in_node: Object, in_port: int, mouse_position: Vector2) virtual
bool | _is_node_hover_valid(from_node: StringName, from_port: int, to_node: StringName, to_port: int) virtual
void | add_valid_connection_type(from_type: int, to_type: int)
void | add_valid_left_disconnect_type(type: int)
void | add_valid_right_disconnect_type(type: int)
void | arrange_nodes()
void | attach_graph_element_to_frame(element: StringName, frame: StringName)
void | clear_connections()
Error | connect_node(from_node: StringName, from_port: int, to_node: StringName, to_port: int, keep_alive: bool = false)
void | detach_graph_element_from_frame(element: StringName)
void | disconnect_node(from_node: StringName, from_port: int, to_node: StringName, to_port: int)
void | force_connection_drag_end()
Array[StringName] | get_attached_nodes_of_frame(frame: StringName)
Dictionary | get_closest_connection_at_point(point: Vector2, max_distance: float = 4.0) const
int | get_connection_count(from_node: StringName, from_port: int)
PackedVector2Array | get_connection_line(from_node: Vector2, to_node: Vector2) const
Array[Dictionary] | get_connection_list_from_node(node: StringName) const
Array[Dictionary] | get_connections_intersecting_with_rect(rect: Rect2) const
GraphFrame | get_element_frame(element: StringName)
HBoxContainer | get_menu_hbox()
bool | is_node_connected(from_node: StringName, from_port: int, to_node: StringName, to_port: int)
bool | is_valid_connection_type(from_type: int, to_type: int) const
void | remove_valid_connection_type(from_type: int, to_type: int)
void | remove_valid_left_disconnect_type(type: int)
void | remove_valid_right_disconnect_type(type: int)
void | set_connection_activity(from_node: StringName, from_port: int, to_node: StringName, to_port: int, amount: float)
void | set_selected(node: Node)

## Theme Properties

Color | activity | Color(1, 1, 1, 1)
Color | connection_hover_tint_color | Color(0, 0, 0, 0.3)
Color | connection_rim_color | Color(0.1, 0.1, 0.1, 0.6)
Color | connection_valid_target_tint_color | Color(1, 1, 1, 0.4)
Color | grid_major | Color(1, 1, 1, 0.2)
Color | grid_minor | Color(1, 1, 1, 0.05)
Color | selection_fill | Color(1, 1, 1, 0.3)
Color | selection_stroke | Color(1, 1, 1, 0.8)
int | connection_hover_thickness | 0
int | port_hotzone_inner_extent | 22
int | port_hotzone_outer_extent | 26
Texture2D | grid_toggle |
Texture2D | layout |
Texture2D | minimap_toggle |
Texture2D | snapping_toggle |
Texture2D | zoom_in |
Texture2D | zoom_out |
Texture2D | zoom_reset |
StyleBox | menu_panel |
StyleBox | panel |
StyleBox | panel_focus |

---

## Signals

begin_node_move() 

Emitted at the beginning of a GraphElement's movement.

---

connection_drag_ended() 

Emitted at the end of a connection drag.

---

connection_drag_started(from_node: StringName, from_port: int, is_output: bool) 

Emitted at the beginning of a connection drag.

---

connection_from_empty(to_node: StringName, to_port: int, release_position: Vector2) 

Emitted when user drags a connection from an input port into the empty space of the graph.

---

connection_request(from_node: StringName, from_port: int, to_node: StringName, to_port: int) 

Emitted to the GraphEdit when the connection between the from_port of the from_node GraphNode and the to_port of the to_node GraphNode is attempted to be created.

---

connection_to_empty(from_node: StringName, from_port: int, release_position: Vector2) 

Emitted when user drags a connection from an output port into the empty space of the graph.

---

copy_nodes_request() 

Emitted when this GraphEdit captures a ui_copy action (Ctrl + C by default). In general, this signal indicates that the selected GraphElements should be copied.

---

cut_nodes_request() 

Emitted when this GraphEdit captures a ui_cut action (Ctrl + X by default). In general, this signal indicates that the selected GraphElements should be cut.

---

delete_nodes_request(nodes: Array[StringName]) 

Emitted when this GraphEdit captures a ui_graph_delete action (Delete by default).

nodes is an array of node names that should be removed. These usually include all selected nodes.

---

disconnection_request(from_node: StringName, from_port: int, to_node: StringName, to_port: int) 

Emitted to the GraphEdit when the connection between from_port of from_node GraphNode and to_port of to_node GraphNode is attempted to be removed.

---

duplicate_nodes_request() 

Emitted when this GraphEdit captures a ui_graph_duplicate action (Ctrl + D by default). In general, this signal indicates that the selected GraphElements should be duplicated.

---

end_node_move() 

Emitted at the end of a GraphElement's movement.

---

frame_rect_changed(frame: GraphFrame, new_rect: Rect2) 

Emitted when the GraphFrame frame is resized to new_rect.

---

graph_elements_linked_to_frame_request(elements: Array, frame: StringName) 

Emitted when one or more GraphElements are dropped onto the GraphFrame named frame, when they were not previously attached to any other one.

elements is an array of GraphElements to be attached.

---

node_deselected(node: Node) 

Emitted when the given GraphElement node is deselected.

---

node_selected(node: Node) 

Emitted when the given GraphElement node is selected.

---

paste_nodes_request() 

Emitted when this GraphEdit captures a ui_paste action (Ctrl + V by default). In general, this signal indicates that previously copied GraphElements should be pasted.

---

popup_request(at_position: Vector2) 

Emitted when a popup is requested. Happens on right-clicking in the GraphEdit. at_position is the position of the mouse pointer when the signal is sent.

---

scroll_offset_changed(offset: Vector2) 

Emitted when the scroll offset is changed by the user. It will not be emitted when changed in code.

---

## Enumerations

enum PanningScheme
PanningScheme SCROLL_ZOOMS = 0

Mouse Wheel will zoom, Ctrl + Mouse Wheel will move the view.

PanningScheme SCROLL_PANS = 1

Mouse Wheel will move the view, Ctrl + Mouse Wheel will zoom.

---

enum GridPattern
GridPattern GRID_PATTERN_LINES = 0

Draw the grid using solid lines.

GridPattern GRID_PATTERN_DOTS = 1

Draw the grid using dots.

---

## Property Descriptions

bool connection_lines_antialiased = true 

- void set_connection_lines_antialiased(value: bool)
- bool is_connection_lines_antialiased()

If true, the lines between nodes will use antialiasing.

---

float connection_lines_curvature = 0.5 

- void set_connection_lines_curvature(value: float)
- float get_connection_lines_curvature()

The curvature of the lines between the nodes. 0 results in straight lines.

---

float connection_lines_thickness = 4.0 

- void set_connection_lines_thickness(value: float)
- float get_connection_lines_thickness()

The thickness of the lines between the nodes.

---

Array[Dictionary] connections = [] 

- void set_connections(value: Array[Dictionary])
- Array[Dictionary] get_connection_list()

The connections between GraphNodes.

A connection is represented as a Dictionary in the form of:

```gdscript
{
    from_node: StringName,
    from_port: int,
    to_node: StringName,
    to_port: int,
    keep_alive: bool
}
```

Connections with keep_alive set to false may be deleted automatically if invalid during a redraw.

---

GridPattern grid_pattern = 0 

- void set_grid_pattern(value: GridPattern)
- GridPattern get_grid_pattern()

The pattern used for drawing the grid.

---

bool minimap_enabled = true 

- void set_minimap_enabled(value: bool)
- bool is_minimap_enabled()

If true, the minimap is visible.

---

float minimap_opacity = 0.65 

- void set_minimap_opacity(value: float)
- float get_minimap_opacity()

The opacity of the minimap rectangle.

---

Vector2 minimap_size = Vector2(240, 160) 

- void set_minimap_size(value: Vector2)
- Vector2 get_minimap_size()

The size of the minimap rectangle. The map itself is based on the size of the grid area and is scaled to fit this rectangle.

---

PanningScheme panning_scheme = 0 

- void set_panning_scheme(value: PanningScheme)
- PanningScheme get_panning_scheme()

Defines the control scheme for panning with mouse wheel.

---

bool right_disconnects = false 

- void set_right_disconnects(value: bool)
- bool is_right_disconnects_enabled()

If true, enables disconnection of existing connections in the GraphEdit by dragging the right end.

---

Vector2 scroll_offset = Vector2(0, 0) 

- void set_scroll_offset(value: Vector2)
- Vector2 get_scroll_offset()

The scroll offset.

---

bool show_arrange_button = true 

- void set_show_arrange_button(value: bool)
- bool is_showing_arrange_button()

If true, the button to automatically arrange graph nodes is visible.

---

bool show_grid = true 

- void set_show_grid(value: bool)
- bool is_showing_grid()

If true, the grid is visible.

---

bool show_grid_buttons = true 

- void set_show_grid_buttons(value: bool)
- bool is_showing_grid_buttons()

If true, buttons that allow to configure grid and snapping options are visible.

---

bool show_menu = true 

- void set_show_menu(value: bool)
- bool is_showing_menu()

If true, the menu toolbar is visible.

---

bool show_minimap_button = true 

- void set_show_minimap_button(value: bool)
- bool is_showing_minimap_button()

If true, the button to toggle the minimap is visible.

---

bool show_zoom_buttons = true 

- void set_show_zoom_buttons(value: bool)
- bool is_showing_zoom_buttons()

If true, buttons that allow to change and reset the zoom level are visible.

---

bool show_zoom_label = false 

- void set_show_zoom_label(value: bool)
- bool is_showing_zoom_label()

If true, the label with the current zoom level is visible. The zoom level is displayed in percents.

---

int snapping_distance = 20 

- void set_snapping_distance(value: int)
- int get_snapping_distance()

The snapping distance in pixels, also determines the grid line distance.

---

bool snapping_enabled = true 

- void set_snapping_enabled(value: bool)
- bool is_snapping_enabled()

If true, enables snapping.

---

Dictionary type_names = {} 

- void set_type_names(value: Dictionary)
- Dictionary get_type_names()

Dictionary of human-readable port type names.

---

float zoom = 1.0 

- void set_zoom(value: float)
- float get_zoom()

The current zoom value.

---

float zoom_max = 2.0736003 

- void set_zoom_max(value: float)
- float get_zoom_max()

The upper zoom limit.

---

float zoom_min = 0.23256795 

- void set_zoom_min(value: float)
- float get_zoom_min()

The lower zoom limit.

---

float zoom_step = 1.2 

- void set_zoom_step(value: float)
- float get_zoom_step()

The step of each zoom level.

---

## Method Descriptions

PackedVector2Array _get_connection_line(from_position: Vector2, to_position: Vector2) virtual const 

Virtual method which can be overridden to customize how connections are drawn.

---

bool _is_in_input_hotzone(in_node: Object, in_port: int, mouse_position: Vector2) virtual 

Returns whether the mouse_position is in the input hot zone.

By default, a hot zone is a Rect2 positioned such that its center is at in_node.GraphNode.get_input_port_position()(in_port) (For output's case, call GraphNode.get_output_port_position() instead). The hot zone's width is twice the Theme Property port_grab_distance_horizontal, and its height is twice the port_grab_distance_vertical.

Below is a sample code to help get started:

```gdscript
func _is_in_input_hotzone(in_node, in_port, mouse_position):
    var port_size = Vector2(get_theme_constant("port_grab_distance_horizontal"), get_theme_constant("port_grab_distance_vertical"))
    var port_pos = in_node.get_position() + in_node.get_input_port_position(in_port) - port_size / 2
    var rect = Rect2(port_pos, port_size)
    return rect.has_point(mouse_position)
```

---

bool _is_in_output_hotzone(in_node: Object, in_port: int, mouse_position: Vector2) virtual 

Returns whether the mouse_position is in the output hot zone. For more information on hot zones, see _is_in_input_hotzone().

Below is a sample code to help get started:

```gdscript
func _is_in_output_hotzone(in_node, in_port, mouse_position):
    var port_size = Vector2(get_theme_constant("port_grab_distance_horizontal"), get_theme_constant("port_grab_distance_vertical"))
    var port_pos = in_node.get_position() + in_node.get_output_port_position(in_port) - port_size / 2
    var rect = Rect2(port_pos, port_size)
    return rect.has_point(mouse_position)
```

---

bool _is_node_hover_valid(from_node: StringName, from_port: int, to_node: StringName, to_port: int) virtual 

This virtual method can be used to insert additional error detection while the user is dragging a connection over a valid port.

Return true if the connection is indeed valid or return false if the connection is impossible. If the connection is impossible, no snapping to the port and thus no connection request to that port will happen.

In this example a connection to same node is suppressed:

```
func _is_node_hover_valid(from, from_port, to, to_port):
    return from != to
```

```
public override bool _IsNodeHoverValid(StringName fromNode, int fromPort, StringName toNode, int toPort)
{
    return fromNode != toNode;
}
```

---

void add_valid_connection_type(from_type: int, to_type: int) 

Allows the connection between two different port types. The port type is defined individually for the left and the right port of each slot with the GraphNode.set_slot() method.

See also is_valid_connection_type() and remove_valid_connection_type().

---

void add_valid_left_disconnect_type(type: int) 

Allows to disconnect nodes when dragging from the left port of the GraphNode's slot if it has the specified type. See also remove_valid_left_disconnect_type().

---

void add_valid_right_disconnect_type(type: int) 

Allows to disconnect nodes when dragging from the right port of the GraphNode's slot if it has the specified type. See also remove_valid_right_disconnect_type().

---

void arrange_nodes() 

Rearranges selected nodes in a layout with minimum crossings between connections and uniform horizontal and vertical gap between nodes.

---

void attach_graph_element_to_frame(element: StringName, frame: StringName) 

Attaches the element GraphElement to the frame GraphFrame.

---

void clear_connections() 

Removes all connections between nodes.

---

Error connect_node(from_node: StringName, from_port: int, to_node: StringName, to_port: int, keep_alive: bool = false) 

Create a connection between the from_port of the from_node GraphNode and the to_port of the to_node GraphNode. If the connection already exists, no connection is created.

Connections with keep_alive set to false may be deleted automatically if invalid during a redraw.

---

void detach_graph_element_from_frame(element: StringName) 

Detaches the element GraphElement from the GraphFrame it is currently attached to.

---

void disconnect_node(from_node: StringName, from_port: int, to_node: StringName, to_port: int) 

Removes the connection between the from_port of the from_node GraphNode and the to_port of the to_node GraphNode. If the connection does not exist, no connection is removed.

---

void force_connection_drag_end() 

Ends the creation of the current connection. In other words, if you are dragging a connection you can use this method to abort the process and remove the line that followed your cursor.

This is best used together with connection_drag_started and connection_drag_ended to add custom behavior like node addition through shortcuts.

Note: This method suppresses any other connection request signals apart from connection_drag_ended.

---

Array[StringName] get_attached_nodes_of_frame(frame: StringName) 

Returns an array of node names that are attached to the GraphFrame with the given name.

---

Dictionary get_closest_connection_at_point(point: Vector2, max_distance: float = 4.0) const 

Returns the closest connection to the given point in screen space. If no connection is found within max_distance pixels, an empty Dictionary is returned.

A connection is represented as a Dictionary in the form of:

```gdscript
{
    from_node: StringName,
    from_port: int,
    to_node: StringName,
    to_port: int,
    keep_alive: bool
}
```

For example, getting a connection at a given mouse position can be achieved like this:

```
var connection = get_closest_connection_at_point(mouse_event.get_position())
```

---

int get_connection_count(from_node: StringName, from_port: int) 

Returns the number of connections from from_port of from_node.

---

PackedVector2Array get_connection_line(from_node: Vector2, to_node: Vector2) const 

Returns the points which would make up a connection between from_node and to_node.

---

Array[Dictionary] get_connection_list_from_node(node: StringName) const 

Returns an Array containing a list of all connections for node.

A connection is represented as a Dictionary in the form of:

```gdscript
{
    from_node: StringName,
    from_port: int,
    to_node: StringName,
    to_port: int,
    keep_alive: bool
}
```

Example: Get all connections on a specific port:

```gdscript
func get_connection_list_from_port(node, port):
    var connections = get_connection_list_from_node(node)
    var result = []
    for connection in connections:
        var dict = {}
        if connection["from_node"] == node and connection["from_port"] == port:
            dict["node"] = connection["to_node"]
            dict["port"] = connection["to_port"]
            dict["type"] = "left"
            result.push_back(dict)
        elif connection["to_node"] == node and connection["to_port"] == port:
            dict["node"] = connection["from_node"]
            dict["port"] = connection["from_port"]
            dict["type"] = "right"
            result.push_back(dict)
    return result
```

---

Array[Dictionary] get_connections_intersecting_with_rect(rect: Rect2) const 

Returns an Array containing the list of connections that intersect with the given Rect2.

A connection is represented as a Dictionary in the form of:

```gdscript
{
    from_node: StringName,
    from_port: int,
    to_node: StringName,
    to_port: int,
    keep_alive: bool
}
```

---

GraphFrame get_element_frame(element: StringName) 

Returns the GraphFrame that contains the GraphElement with the given name.

---

HBoxContainer get_menu_hbox() 

Gets the HBoxContainer that contains the zooming and grid snap controls in the top left of the graph. You can use this method to reposition the toolbar or to add your own custom controls to it.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their CanvasItem.visible property.

---

bool is_node_connected(from_node: StringName, from_port: int, to_node: StringName, to_port: int) 

Returns true if the from_port of the from_node GraphNode is connected to the to_port of the to_node GraphNode.

---

bool is_valid_connection_type(from_type: int, to_type: int) const 

Returns whether it's possible to make a connection between two different port types. The port type is defined individually for the left and the right port of each slot with the GraphNode.set_slot() method.

See also add_valid_connection_type() and remove_valid_connection_type().

---

void remove_valid_connection_type(from_type: int, to_type: int) 

Disallows the connection between two different port types previously allowed by add_valid_connection_type(). The port type is defined individually for the left and the right port of each slot with the GraphNode.set_slot() method.

See also is_valid_connection_type().

---

void remove_valid_left_disconnect_type(type: int) 

Disallows to disconnect nodes when dragging from the left port of the GraphNode's slot if it has the specified type. Use this to disable a disconnection previously allowed with add_valid_left_disconnect_type().

---

void remove_valid_right_disconnect_type(type: int) 

Disallows to disconnect nodes when dragging from the right port of the GraphNode's slot if it has the specified type. Use this to disable a disconnection previously allowed with add_valid_right_disconnect_type().

---

void set_connection_activity(from_node: StringName, from_port: int, to_node: StringName, to_port: int, amount: float) 

Sets the coloration of the connection between from_node's from_port and to_node's to_port with the color provided in the activity theme property. The color is linearly interpolated between the connection color and the activity color using amount as weight.

---

void set_selected(node: Node) 

Sets the specified node as the one selected.

---

## Theme Property Descriptions

Color activity = Color(1, 1, 1, 1) 

Color the connection line is interpolated to based on the activity value of a connection (see set_connection_activity()).

---

Color connection_hover_tint_color = Color(0, 0, 0, 0.3) 

Color which is blended with the connection line when the mouse is hovering over it.

---

Color connection_rim_color = Color(0.1, 0.1, 0.1, 0.6) 

Color of the rim around each connection line used for making intersecting lines more distinguishable.

---

Color connection_valid_target_tint_color = Color(1, 1, 1, 0.4) 

Color which is blended with the connection line when the currently dragged connection is hovering over a valid target port.

---

Color grid_major = Color(1, 1, 1, 0.2) 

Color of major grid lines/dots.

---

Color grid_minor = Color(1, 1, 1, 0.05) 

Color of minor grid lines/dots.

---

Color selection_fill = Color(1, 1, 1, 0.3) 

The fill color of the selection rectangle.

---

Color selection_stroke = Color(1, 1, 1, 0.8) 

The outline color of the selection rectangle.

---

int connection_hover_thickness = 0 

Widens the line of a connection when the mouse is hovering over it by a percentage factor. A value of 0 disables the highlight. A value of 100 doubles the line width.

---

int port_hotzone_inner_extent = 22 

The horizontal range within which a port can be grabbed (inner side).

---

int port_hotzone_outer_extent = 26 

The horizontal range within which a port can be grabbed (outer side).

---

Texture2D grid_toggle 

The icon for the grid toggle button.

---

Texture2D layout 

The icon for the layout button for auto-arranging the graph.

---

Texture2D minimap_toggle 

The icon for the minimap toggle button.

---

Texture2D snapping_toggle 

The icon for the snapping toggle button.

---

Texture2D zoom_in 

The icon for the zoom in button.

---

Texture2D zoom_out 

The icon for the zoom out button.

---

Texture2D zoom_reset 

The icon for the zoom reset button.

---

StyleBox menu_panel 

There is currently no description for this theme property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

StyleBox panel 

The background drawn under the grid.

---

StyleBox panel_focus 

StyleBox used when the GraphEdit is focused (when used with assistive apps).
# GraphElement

Inherits: Container < Control < CanvasItem < Node < Object

Inherited By: GraphFrame, GraphNode

A container that represents a basic element that can be placed inside a GraphEdit control.

## Description

GraphElement allows to create custom elements for a GraphEdit graph. By default such elements can be selected, resized, and repositioned, but they cannot be connected. For a graph element that allows for connections see GraphNode.

## Properties

bool | draggable | true
Vector2 | position_offset | Vector2(0, 0)
bool | resizable | false
bool | scaling_menus | false
bool | selectable | true
bool | selected | false

## Theme Properties

Texture2D | resizer

---

## Signals

delete_request() 

Emitted when removing the GraphElement is requested.

---

dragged(from: Vector2, to: Vector2) 

Emitted when the GraphElement is dragged.

---

node_deselected() 

Emitted when the GraphElement is deselected.

---

node_selected() 

Emitted when the GraphElement is selected.

---

position_offset_changed() 

Emitted when the GraphElement is moved.

---

raise_request() 

Emitted when displaying the GraphElement over other ones is requested. Happens on focusing (clicking into) the GraphElement.

---

resize_end(new_size: Vector2) 

Emitted when releasing the mouse button after dragging the resizer handle (see resizable).

---

resize_request(new_size: Vector2) 

Emitted when resizing the GraphElement is requested. Happens on dragging the resizer handle (see resizable).

---

## Property Descriptions

bool draggable = true 

- void set_draggable(value: bool)
- bool is_draggable()

If true, the user can drag the GraphElement.

---

Vector2 position_offset = Vector2(0, 0) 

- void set_position_offset(value: Vector2)
- Vector2 get_position_offset()

The offset of the GraphElement, relative to the scroll offset of the GraphEdit.

---

bool resizable = false 

- void set_resizable(value: bool)
- bool is_resizable()

If true, the user can resize the GraphElement.

Note: Dragging the handle will only emit the resize_request and resize_end signals, the GraphElement needs to be resized manually.

---

bool scaling_menus = false 

- void set_scaling_menus(value: bool)
- bool is_scaling_menus()

If true, PopupMenus that are descendants of the GraphElement are scaled with the GraphEdit zoom.

---

bool selectable = true 

- void set_selectable(value: bool)
- bool is_selectable()

If true, the user can select the GraphElement.

---

bool selected = false 

- void set_selected(value: bool)
- bool is_selected()

If true, the GraphElement is selected.

---

## Theme Property Descriptions

Texture2D resizer 

The icon used for the resizer, visible when resizable is enabled.
# GraphFrame

Inherits: GraphElement < Container < Control < CanvasItem < Node < Object

GraphFrame is a special GraphElement that can be used to organize other GraphElements inside a GraphEdit.

## Description

GraphFrame is a special GraphElement to which other GraphElements can be attached. It can be configured to automatically resize to enclose all attached GraphElements. If the frame is moved, all the attached GraphElements inside it will be moved as well.

A GraphFrame is always kept behind the connection layer and other GraphElements inside a GraphEdit.

## Properties

bool | autoshrink_enabled | true
int | autoshrink_margin | 40
int | drag_margin | 16
MouseFilter | mouse_filter | 0 (overrides Control)
Color | tint_color | Color(0.3, 0.3, 0.3, 0.75)
bool | tint_color_enabled | false
String | title | ""

## Methods

HBoxContainer | get_titlebar_hbox()

## Theme Properties

Color | resizer_color | Color(0.875, 0.875, 0.875, 1)
StyleBox | panel |
StyleBox | panel_selected |
StyleBox | titlebar |
StyleBox | titlebar_selected |

---

## Signals

autoshrink_changed() 

Emitted when autoshrink_enabled or autoshrink_margin changes.

---

## Property Descriptions

bool autoshrink_enabled = true 

- void set_autoshrink_enabled(value: bool)
- bool is_autoshrink_enabled()

If true, the frame's rect will be adjusted automatically to enclose all attached GraphElements.

---

int autoshrink_margin = 40 

- void set_autoshrink_margin(value: int)
- int get_autoshrink_margin()

The margin around the attached nodes that is used to calculate the size of the frame when autoshrink_enabled is true.

---

int drag_margin = 16 

- void set_drag_margin(value: int)
- int get_drag_margin()

The margin inside the frame that can be used to drag the frame.

---

Color tint_color = Color(0.3, 0.3, 0.3, 0.75) 

- void set_tint_color(value: Color)
- Color get_tint_color()

The color of the frame when tint_color_enabled is true.

---

bool tint_color_enabled = false 

- void set_tint_color_enabled(value: bool)
- bool is_tint_color_enabled()

If true, the tint color will be used to tint the frame.

---

String title = "" 

- void set_title(value: String)
- String get_title()

Title of the frame.

---

## Method Descriptions

HBoxContainer get_titlebar_hbox() 

Returns the HBoxContainer used for the title bar, only containing a Label for displaying the title by default.

This can be used to add custom controls to the title bar such as option or close buttons.

---

## Theme Property Descriptions

Color resizer_color = Color(0.875, 0.875, 0.875, 1) 

The color modulation applied to the resizer icon.

---

StyleBox panel 

The default StyleBox used for the background of the GraphFrame.

---

StyleBox panel_selected 

The StyleBox used for the background of the GraphFrame when it is selected.

---

StyleBox titlebar 

The StyleBox used for the title bar of the GraphFrame.

---

StyleBox titlebar_selected 

The StyleBox used for the title bar of the GraphFrame when it is selected.
# GraphNode

Inherits: GraphElement < Container < Control < CanvasItem < Node < Object

A container with connection ports, representing a node in a GraphEdit.

## Description

GraphNode allows to create nodes for a GraphEdit graph with customizable content based on its child controls. GraphNode is derived from Container and it is responsible for placing its children on screen. This works similar to VBoxContainer. Children, in turn, provide GraphNode with so-called slots, each of which can have a connection port on either side.

Each GraphNode slot is defined by its index and can provide the node with up to two ports: one on the left, and one on the right. By convention the left port is also referred to as the input port and the right port is referred to as the output port. Each port can be enabled and configured individually, using different type and color. The type is an arbitrary value that you can define using your own considerations. The parent GraphEdit will receive this information on each connect and disconnect request.

Slots can be configured in the Inspector dock once you add at least one child Control. The properties are grouped by each slot's index in the "Slot" section.

Note: While GraphNode is set up using slots and slot indices, connections are made between the ports which are enabled. Because of that GraphEdit uses the port's index and not the slot's index. You can use get_input_port_slot() and get_output_port_slot() to get the slot index from the port index.

## Properties

FocusMode | focus_mode | 3 (overrides Control)
bool | ignore_invalid_connection_type | false
MouseFilter | mouse_filter | 0 (overrides Control)
FocusMode | slots_focus_mode | 3
String | title | ""

## Methods

void | _draw_port(slot_index: int, position: Vector2i, left: bool, color: Color) virtual
void | clear_all_slots()
void | clear_slot(slot_index: int)
Color | get_input_port_color(port_idx: int)
int | get_input_port_count()
Vector2 | get_input_port_position(port_idx: int)
int | get_input_port_slot(port_idx: int)
int | get_input_port_type(port_idx: int)
Color | get_output_port_color(port_idx: int)
int | get_output_port_count()
Vector2 | get_output_port_position(port_idx: int)
int | get_output_port_slot(port_idx: int)
int | get_output_port_type(port_idx: int)
Color | get_slot_color_left(slot_index: int) const
Color | get_slot_color_right(slot_index: int) const
Texture2D | get_slot_custom_icon_left(slot_index: int) const
Texture2D | get_slot_custom_icon_right(slot_index: int) const
Variant | get_slot_metadata_left(slot_index: int) const
Variant | get_slot_metadata_right(slot_index: int) const
int | get_slot_type_left(slot_index: int) const
int | get_slot_type_right(slot_index: int) const
HBoxContainer | get_titlebar_hbox()
bool | is_slot_draw_stylebox(slot_index: int) const
bool | is_slot_enabled_left(slot_index: int) const
bool | is_slot_enabled_right(slot_index: int) const
void | set_slot(slot_index: int, enable_left_port: bool, type_left: int, color_left: Color, enable_right_port: bool, type_right: int, color_right: Color, custom_icon_left: Texture2D = null, custom_icon_right: Texture2D = null, draw_stylebox: bool = true)
void | set_slot_color_left(slot_index: int, color: Color)
void | set_slot_color_right(slot_index: int, color: Color)
void | set_slot_custom_icon_left(slot_index: int, custom_icon: Texture2D)
void | set_slot_custom_icon_right(slot_index: int, custom_icon: Texture2D)
void | set_slot_draw_stylebox(slot_index: int, enable: bool)
void | set_slot_enabled_left(slot_index: int, enable: bool)
void | set_slot_enabled_right(slot_index: int, enable: bool)
void | set_slot_metadata_left(slot_index: int, value: Variant)
void | set_slot_metadata_right(slot_index: int, value: Variant)
void | set_slot_type_left(slot_index: int, type: int)
void | set_slot_type_right(slot_index: int, type: int)

## Theme Properties

Color | resizer_color | Color(0.875, 0.875, 0.875, 1)
int | port_h_offset | 0
int | separation | 2
Texture2D | port |
StyleBox | panel |
StyleBox | panel_focus |
StyleBox | panel_selected |
StyleBox | slot |
StyleBox | slot_selected |
StyleBox | titlebar |
StyleBox | titlebar_selected |

---

## Signals

slot_sizes_changed() 

Emitted when any slot's size might have changed.

---

slot_updated(slot_index: int) 

Emitted when any GraphNode's slot is updated.

---

## Property Descriptions

bool ignore_invalid_connection_type = false 

- void set_ignore_invalid_connection_type(value: bool)
- bool is_ignoring_valid_connection_type()

If true, you can connect ports with different types, even if the connection was not explicitly allowed in the parent GraphEdit.

---

FocusMode slots_focus_mode = 3 

- void set_slots_focus_mode(value: FocusMode)
- FocusMode get_slots_focus_mode()

Determines how connection slots can be focused.

- If set to Control.FOCUS_CLICK, connections can only be made with the mouse.
- If set to Control.FOCUS_ALL, slots can also be focused using the ProjectSettings.input/ui_up and ProjectSettings.input/ui_down and connected using ProjectSettings.input/ui_left and ProjectSettings.input/ui_right input actions.
- If set to Control.FOCUS_ACCESSIBILITY, slot input actions are only enabled when the screen reader is active.

---

String title = "" 

- void set_title(value: String)
- String get_title()

The text displayed in the GraphNode's title bar.

---

## Method Descriptions

void _draw_port(slot_index: int, position: Vector2i, left: bool, color: Color) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void clear_all_slots() 

Disables all slots of the GraphNode. This will remove all input/output ports from the GraphNode.

---

void clear_slot(slot_index: int) 

Disables the slot with the given slot_index. This will remove the corresponding input and output port from the GraphNode.

---

Color get_input_port_color(port_idx: int) 

Returns the Color of the input port with the given port_idx.

---

int get_input_port_count() 

Returns the number of slots with an enabled input port.

---

Vector2 get_input_port_position(port_idx: int) 

Returns the position of the input port with the given port_idx.

---

int get_input_port_slot(port_idx: int) 

Returns the corresponding slot index of the input port with the given port_idx.

---

int get_input_port_type(port_idx: int) 

Returns the type of the input port with the given port_idx.

---

Color get_output_port_color(port_idx: int) 

Returns the Color of the output port with the given port_idx.

---

int get_output_port_count() 

Returns the number of slots with an enabled output port.

---

Vector2 get_output_port_position(port_idx: int) 

Returns the position of the output port with the given port_idx.

---

int get_output_port_slot(port_idx: int) 

Returns the corresponding slot index of the output port with the given port_idx.

---

int get_output_port_type(port_idx: int) 

Returns the type of the output port with the given port_idx.

---

Color get_slot_color_left(slot_index: int) const 

Returns the left (input) Color of the slot with the given slot_index.

---

Color get_slot_color_right(slot_index: int) const 

Returns the right (output) Color of the slot with the given slot_index.

---

Texture2D get_slot_custom_icon_left(slot_index: int) const 

Returns the left (input) custom Texture2D of the slot with the given slot_index.

---

Texture2D get_slot_custom_icon_right(slot_index: int) const 

Returns the right (output) custom Texture2D of the slot with the given slot_index.

---

Variant get_slot_metadata_left(slot_index: int) const 

Returns the left (input) metadata of the slot with the given slot_index.

---

Variant get_slot_metadata_right(slot_index: int) const 

Returns the right (output) metadata of the slot with the given slot_index.

---

int get_slot_type_left(slot_index: int) const 

Returns the left (input) type of the slot with the given slot_index.

---

int get_slot_type_right(slot_index: int) const 

Returns the right (output) type of the slot with the given slot_index.

---

HBoxContainer get_titlebar_hbox() 

Returns the HBoxContainer used for the title bar, only containing a Label for displaying the title by default. This can be used to add custom controls to the title bar such as option or close buttons.

---

bool is_slot_draw_stylebox(slot_index: int) const 

Returns true if the background StyleBox of the slot with the given slot_index is drawn.

---

bool is_slot_enabled_left(slot_index: int) const 

Returns true if left (input) side of the slot with the given slot_index is enabled.

---

bool is_slot_enabled_right(slot_index: int) const 

Returns true if right (output) side of the slot with the given slot_index is enabled.

---

void set_slot(slot_index: int, enable_left_port: bool, type_left: int, color_left: Color, enable_right_port: bool, type_right: int, color_right: Color, custom_icon_left: Texture2D = null, custom_icon_right: Texture2D = null, draw_stylebox: bool = true) 

Sets properties of the slot with the given slot_index.

If enable_left_port/enable_right_port is true, a port will appear and the slot will be able to be connected from this side.

With type_left/type_right an arbitrary type can be assigned to each port. Two ports can be connected if they share the same type, or if the connection between their types is allowed in the parent GraphEdit (see GraphEdit.add_valid_connection_type()). Keep in mind that the GraphEdit has the final say in accepting the connection. Type compatibility simply allows the GraphEdit.connection_request signal to be emitted.

Ports can be further customized using color_left/color_right and custom_icon_left/custom_icon_right. The color parameter adds a tint to the icon. The custom icon can be used to override the default port dot.

Additionally, draw_stylebox can be used to enable or disable drawing of the background stylebox for each slot. See slot.

Individual properties can also be set using one of the set_slot_* methods.

Note: This method only sets properties of the slot. To create the slot itself, add a Control-derived child to the GraphNode.

---

void set_slot_color_left(slot_index: int, color: Color) 

Sets the Color of the left (input) side of the slot with the given slot_index to color.

---

void set_slot_color_right(slot_index: int, color: Color) 

Sets the Color of the right (output) side of the slot with the given slot_index to color.

---

void set_slot_custom_icon_left(slot_index: int, custom_icon: Texture2D) 

Sets the custom Texture2D of the left (input) side of the slot with the given slot_index to custom_icon.

---

void set_slot_custom_icon_right(slot_index: int, custom_icon: Texture2D) 

Sets the custom Texture2D of the right (output) side of the slot with the given slot_index to custom_icon.

---

void set_slot_draw_stylebox(slot_index: int, enable: bool) 

Toggles the background StyleBox of the slot with the given slot_index.

---

void set_slot_enabled_left(slot_index: int, enable: bool) 

Toggles the left (input) side of the slot with the given slot_index. If enable is true, a port will appear on the left side and the slot will be able to be connected from this side.

---

void set_slot_enabled_right(slot_index: int, enable: bool) 

Toggles the right (output) side of the slot with the given slot_index. If enable is true, a port will appear on the right side and the slot will be able to be connected from this side.

---

void set_slot_metadata_left(slot_index: int, value: Variant) 

Sets the custom metadata for the left (input) side of the slot with the given slot_index to value.

---

void set_slot_metadata_right(slot_index: int, value: Variant) 

Sets the custom metadata for the right (output) side of the slot with the given slot_index to value.

---

void set_slot_type_left(slot_index: int, type: int) 

Sets the left (input) type of the slot with the given slot_index to type. If the value is negative, all connections will be disallowed to be created via user inputs.

---

void set_slot_type_right(slot_index: int, type: int) 

Sets the right (output) type of the slot with the given slot_index to type. If the value is negative, all connections will be disallowed to be created via user inputs.

---

## Theme Property Descriptions

Color resizer_color = Color(0.875, 0.875, 0.875, 1) 

The color modulation applied to the resizer icon.

---

int port_h_offset = 0 

Horizontal offset for the ports.

---

int separation = 2 

The vertical distance between ports.

---

Texture2D port 

The icon used for representing ports.

---

StyleBox panel 

The default background for the slot area of the GraphNode.

---

StyleBox panel_focus 

StyleBox used when the GraphNode is focused (when used with assistive apps).

---

StyleBox panel_selected 

The StyleBox used for the slot area when selected.

---

StyleBox slot 

The StyleBox used for each slot of the GraphNode.

---

StyleBox slot_selected 

StyleBox used when the slot is focused (when used with assistive apps).

---

StyleBox titlebar 

The StyleBox used for the title bar of the GraphNode.

---

StyleBox titlebar_selected 

The StyleBox used for the title bar of the GraphNode when it is selected.
# GridContainer

Inherits: Container < Control < CanvasItem < Node < Object

A container that arranges its child controls in a grid layout.

## Description

GridContainer arranges its child controls in a grid layout. The number of columns is specified by the columns property, whereas the number of rows depends on how many are needed for the child controls. The number of rows and columns is preserved for every size of the container.

Note: GridContainer only works with child nodes inheriting from Control. It won't rearrange child nodes inheriting from Node2D.

## Tutorials

- Using Containers
- Operating System Testing Demo [https://godotengine.org/asset-library/asset/2789]

## Properties

int | columns | 1

## Theme Properties

int | h_separation | 4
int | v_separation | 4

---

## Property Descriptions

int columns = 1 

- void set_columns(value: int)
- int get_columns()

The number of columns in the GridContainer. If modified, GridContainer reorders its Control-derived children to accommodate the new layout.

---

## Theme Property Descriptions

int h_separation = 4 

The horizontal separation of child nodes.

---

int v_separation = 4 

The vertical separation of child nodes.
# GridMap

Inherits: Node3D < Node < Object

Node for 3D tile-based maps.

## Description

GridMap lets you place meshes on a grid interactively. It works both from the editor and from scripts, which can help you create in-game level editors.

GridMaps use a MeshLibrary which contains a list of tiles. Each tile is a mesh with materials plus optional collision and navigation shapes.

A GridMap contains a collection of cells. Each grid cell refers to a tile in the MeshLibrary. All cells in the map have the same dimensions.

Internally, a GridMap is split into a sparse collection of octants for efficient rendering and physics processing. Every octant has the same dimensions and can contain several cells.

Note: GridMap doesn't extend VisualInstance3D and therefore can't be hidden or cull masked based on VisualInstance3D.layers. If you make a light not affect the first layer, the whole GridMap won't be lit by the light in question.

## Tutorials

- Using gridmaps
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- 3D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2739]

## Properties

bool | bake_navigation | false
bool | cell_center_x | true
bool | cell_center_y | true
bool | cell_center_z | true
int | cell_octant_size | 8
float | cell_scale | 1.0
Vector3 | cell_size | Vector3(2, 2, 2)
int | collision_layer | 1
int | collision_mask | 1
float | collision_priority | 1.0
DebugVisibilityMode | collision_visibility_mode | 0
MeshLibrary | mesh_library |
PhysicsMaterial | physics_material |

## Methods

void | clear()
void | clear_baked_meshes()
RID | get_bake_mesh_instance(idx: int)
Array | get_bake_meshes()
Basis | get_basis_with_orthogonal_index(index: int) const
int | get_cell_item(position: Vector3i) const
Basis | get_cell_item_basis(position: Vector3i) const
int | get_cell_item_orientation(position: Vector3i) const
bool | get_collision_layer_value(layer_number: int) const
bool | get_collision_mask_value(layer_number: int) const
Array | get_meshes() const
RID | get_navigation_map() const
Vector3i | get_octant_coords_from_cell_coords(cell_coords: Vector3i) const
Array[Vector3i] | get_octants_in_bounds(bounds: AABB) const
int | get_orthogonal_index_from_basis(basis: Basis) const
Array[Vector3i] | get_used_cells() const
Array[Vector3i] | get_used_cells_by_item(item: int) const
Array[Vector3i] | get_used_cells_in_octant(octant_coords: Vector3i) const
Array[Vector3i] | get_used_cells_in_octant_by_item(octant_coords: Vector3i, item: int) const
Array[Vector3i] | get_used_octants() const
Array[Vector3i] | get_used_octants_by_item(item: int) const
Array[Vector3i] | get_used_octants_in_bounds(bounds: AABB) const
Vector3i | local_to_map(local_position: Vector3) const
void | make_baked_meshes(gen_lightmap_uv: bool = false, lightmap_uv_texel_size: float = 0.1)
Vector3 | map_to_local(map_position: Vector3i) const
void | resource_changed(resource: Resource)
void | set_cell_item(position: Vector3i, item: int, orientation: int = 0)
void | set_collision_layer_value(layer_number: int, value: bool)
void | set_collision_mask_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)

---

## Signals

cell_size_changed(cell_size: Vector3) 

Emitted when cell_size changes.

---

changed() 

Emitted when the MeshLibrary of this GridMap changes.

---

## Enumerations

enum DebugVisibilityMode
DebugVisibilityMode DEBUG_VISIBILITY_MODE_DEFAULT = 0

Hide the collisions debug shapes in the editor, and use the debug settings to determine their visibility in game (i.e. SceneTree.debug_collisions_hint or SceneTree.debug_navigation_hint).

DebugVisibilityMode DEBUG_VISIBILITY_MODE_FORCE_SHOW = 1

Always show the collisions debug shapes.

DebugVisibilityMode DEBUG_VISIBILITY_MODE_FORCE_HIDE = 2

Always hide the collisions debug shapes.

---

## Constants

INVALID_CELL_ITEM = -1 

Invalid cell item that can be used in set_cell_item() to clear cells (or represent an empty cell in get_cell_item()).

---

## Property Descriptions

bool bake_navigation = false 

- void set_bake_navigation(value: bool)
- bool is_baking_navigation()

If true, this GridMap creates a navigation region for each cell that uses a mesh_library item with a navigation mesh. The created navigation region will use the navigation layers bitmask assigned to the MeshLibrary's item.

---

bool cell_center_x = true 

- void set_center_x(value: bool)
- bool get_center_x()

If true, grid items are centered on the X axis.

---

bool cell_center_y = true 

- void set_center_y(value: bool)
- bool get_center_y()

If true, grid items are centered on the Y axis.

---

bool cell_center_z = true 

- void set_center_z(value: bool)
- bool get_center_z()

If true, grid items are centered on the Z axis.

---

int cell_octant_size = 8 

- void set_octant_size(value: int)
- int get_octant_size()

The size of each octant measured in number of cells. This applies to all three axis.

---

float cell_scale = 1.0 

- void set_cell_scale(value: float)
- float get_cell_scale()

The scale of the cell items.

This does not affect the size of the grid cells themselves, only the items in them. This can be used to make cell items overlap their neighbors.

---

Vector3 cell_size = Vector3(2, 2, 2) 

- void set_cell_size(value: Vector3)
- Vector3 get_cell_size()

The dimensions of the grid's cells.

This does not affect the size of the meshes. See cell_scale.

---

int collision_layer = 1 

- void set_collision_layer(value: int)
- int get_collision_layer()

The physics layers this GridMap is in.

GridMaps act as static bodies, meaning they aren't affected by gravity or other forces. They only affect other physics bodies that collide with them.

---

int collision_mask = 1 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers this GridMap detects collisions in. See Collision layers and masks in the documentation for more information.

---

float collision_priority = 1.0 

- void set_collision_priority(value: float)
- float get_collision_priority()

The priority used to solve colliding when occurring penetration. The higher the priority is, the lower the penetration into the object will be. This can for example be used to prevent the player from breaking through the boundaries of a level.

---

DebugVisibilityMode collision_visibility_mode = 0 

- void set_collision_visibility_mode(value: DebugVisibilityMode)
- DebugVisibilityMode get_collision_visibility_mode()

Show or hide the GridMap's collision shapes. If set to DEBUG_VISIBILITY_MODE_DEFAULT, this depends on the show collision debug settings.

---

MeshLibrary mesh_library 

- void set_mesh_library(value: MeshLibrary)
- MeshLibrary get_mesh_library()

The assigned MeshLibrary.

---

PhysicsMaterial physics_material 

- void set_physics_material(value: PhysicsMaterial)
- PhysicsMaterial get_physics_material()

Overrides the default friction and bounce physics properties for the whole GridMap.

---

## Method Descriptions

void clear() 

Clear all cells.

---

void clear_baked_meshes() 

Clears all baked meshes. See make_baked_meshes().

---

RID get_bake_mesh_instance(idx: int) 

Returns RID of a baked mesh with the given idx.

---

Array get_bake_meshes() 

Returns an array of ArrayMeshes and Transform3D references of all bake meshes that exist within the current GridMap. Even indices contain ArrayMeshes, while odd indices contain Transform3Ds that are always equal to Transform3D.IDENTITY.

This method relies on the output of make_baked_meshes(), which will be called with gen_lightmap_uv set to true and lightmap_uv_texel_size set to 0.1 if it hasn't been called yet.

---

Basis get_basis_with_orthogonal_index(index: int) const 

Returns one of 24 possible rotations that lie along the vectors (x,y,z) with each component being either -1, 0, or 1. For further details, refer to the Godot source code.

---

int get_cell_item(position: Vector3i) const 

The MeshLibrary item index located at the given grid coordinates. If the cell is empty, INVALID_CELL_ITEM will be returned.

---

Basis get_cell_item_basis(position: Vector3i) const 

Returns the basis that gives the specified cell its orientation.

---

int get_cell_item_orientation(position: Vector3i) const 

The orientation of the cell at the given grid coordinates. -1 is returned if the cell is empty.

---

bool get_collision_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_layer is enabled, given a layer_number between 1 and 32.

---

bool get_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_mask is enabled, given a layer_number between 1 and 32.

---

Array get_meshes() const 

Returns an array of Transform3D and Mesh references corresponding to the non-empty cells in the grid. The transforms are specified in local space. Even indices contain Transform3Ds, while odd indices contain Meshes related to the Transform3D in the index preceding it.

---

RID get_navigation_map() const 

Returns the RID of the navigation map this GridMap node uses for its cell baked navigation meshes.

This function returns always the map set on the GridMap node and not the map on the NavigationServer. If the map is changed directly with the NavigationServer API the GridMap node will not be aware of the map change.

---

Vector3i get_octant_coords_from_cell_coords(cell_coords: Vector3i) const 

Returns the Vector3i octant coordinates of the octant that the cell at cell_coords belongs to.

---

Array[Vector3i] get_octants_in_bounds(bounds: AABB) const 

Returns an array of Vector3i octant coordinates that are inside the given bounds, including octants that have no cells in use.

---

int get_orthogonal_index_from_basis(basis: Basis) const 

This function considers a discretization of rotations into 24 points on unit sphere, lying along the vectors (x,y,z) with each component being either -1, 0, or 1, and returns the index (in the range from 0 to 23) of the point best representing the orientation of the object. For further details, refer to the Godot source code.

---

Array[Vector3i] get_used_cells() const 

Returns an array of Vector3 with the non-empty cell coordinates in the grid map.

---

Array[Vector3i] get_used_cells_by_item(item: int) const 

Returns an array of all cells with the given item index specified in item.

---

Array[Vector3i] get_used_cells_in_octant(octant_coords: Vector3i) const 

Returns an array of Vector3is with the cell coordinates of non-empty cells inside the octant at octant_coords.

---

Array[Vector3i] get_used_cells_in_octant_by_item(octant_coords: Vector3i, item: int) const 

Returns an array of Vector3is with the cell coordinates of cells inside the octant at octant_coords that use the specified cell item.

---

Array[Vector3i] get_used_octants() const 

Returns an array of Vector3is with the octant coordinates of the non-empty octants in the grid map.

---

Array[Vector3i] get_used_octants_by_item(item: int) const 

Returns an array of Vector3is with the octant coordinates of the octants that use the specified item in the grid map.

---

Array[Vector3i] get_used_octants_in_bounds(bounds: AABB) const 

Returns an array of Vector3is with the octant coordinates of non-empty octants that are inside the local bounds.

---

Vector3i local_to_map(local_position: Vector3) const 

Returns the map coordinates of the cell containing the given local_position. If local_position is in global coordinates, consider using Node3D.to_local() before passing it to this method. See also map_to_local().

---

void make_baked_meshes(gen_lightmap_uv: bool = false, lightmap_uv_texel_size: float = 0.1) 

Generates a baked mesh that represents all meshes in the assigned MeshLibrary for use with LightmapGI. If gen_lightmap_uv is true, UV2 data will be generated for each mesh currently used in the GridMap. Otherwise, only meshes that already have UV2 data present will be able to use baked lightmaps. When generating UV2, lightmap_uv_texel_size controls the texel density for lightmaps, with lower values resulting in more detailed lightmaps. lightmap_uv_texel_size is ignored if gen_lightmap_uv is false. See also get_bake_meshes(), which relies on the output of this method.

Note: Calling this method will not actually bake lightmaps, as lightmap baking is performed using the LightmapGI node.

---

Vector3 map_to_local(map_position: Vector3i) const 

Returns the position of a grid cell in the GridMap's local coordinate space. To convert the returned value into global coordinates, use Node3D.to_global(). See also local_to_map().

---

void resource_changed(resource: Resource) 

Deprecated: Use Resource.changed instead.

This method does nothing.

---

void set_cell_item(position: Vector3i, item: int, orientation: int = 0) 

Sets the mesh index for the cell referenced by its grid coordinates.

A negative item index such as INVALID_CELL_ITEM will clear the cell.

Optionally, the item's orientation can be passed. For valid orientation values, see get_orthogonal_index_from_basis().

---

void set_collision_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_layer, given a layer_number between 1 and 32.

---

void set_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_mask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this GridMap node should use for its cell baked navigation meshes.
# GridMapEditorPlugin

Inherits: EditorPlugin < Node < Object

Editor for GridMap nodes.

## Description

GridMapEditorPlugin provides access to the GridMap editor functionality.

## Methods

void | clear_selection()
GridMap | get_current_grid_map() const
Array | get_selected_cells() const
int | get_selected_palette_item() const
AABB | get_selection() const
bool | has_selection() const
void | set_selected_palette_item(item: int) const
void | set_selection(begin: Vector3i, end: Vector3i)

---

## Method Descriptions

void clear_selection() 

Deselects any currently selected cells.

---

GridMap get_current_grid_map() const 

Returns the GridMap node currently edited by the grid map editor.

---

Array get_selected_cells() const 

Returns an array of Vector3is with the selected cells' coordinates.

---

int get_selected_palette_item() const 

Returns the index of the selected MeshLibrary item in the grid map editor's palette or -1 if no item is selected.

Note: The indices might not be in the same order as they appear in the editor's interface.

---

AABB get_selection() const 

Returns the cell coordinate bounds of the current selection. Use has_selection() to check if there is an active selection.

---

bool has_selection() const 

Returns true if there are selected cells.

---

void set_selected_palette_item(item: int) const 

Selects the MeshLibrary item with the given index in the grid map editor's palette. If a negative index is given, no item will be selected. If a value greater than the last index is given, the last item will be selected.

Note: The indices might not be in the same order as they appear in the editor's interface.

---

void set_selection(begin: Vector3i, end: Vector3i) 

Selects the cells inside the given bounds from begin to end.
# GrooveJoint2D

Inherits: Joint2D < Node2D < CanvasItem < Node < Object

A physics joint that restricts the movement of two 2D physics bodies to a fixed axis.

## Description

A physics joint that restricts the movement of two 2D physics bodies to a fixed axis. For example, a StaticBody2D representing a piston base can be attached to a RigidBody2D representing the piston head, moving up and down.

## Properties

float | initial_offset | 25.0
float | length | 50.0

---

## Property Descriptions

float initial_offset = 25.0 

- void set_initial_offset(value: float)
- float get_initial_offset()

The body B's initial anchor position defined by the joint's origin and a local offset initial_offset along the joint's Y axis (along the groove).

---

float length = 50.0 

- void set_length(value: float)
- float get_length()

The groove's length. The groove is from the joint's origin towards length along the joint's local Y axis.
# HBoxContainer

Inherits: BoxContainer < Container < Control < CanvasItem < Node < Object

Inherited By: EditorResourcePicker, EditorToaster, OpenXRInteractionProfileEditorBase

A container that arranges its child controls horizontally.

## Description

A variant of BoxContainer that can only arrange its child controls horizontally. Child controls are rearranged automatically when their minimum size changes.

## Tutorials

- Using Containers
# HFlowContainer

Inherits: FlowContainer < Container < Control < CanvasItem < Node < Object

A container that arranges its child controls horizontally and wraps them around at the borders.

## Description

A variant of FlowContainer that can only arrange its child controls horizontally, wrapping them around at the borders. This is similar to how text in a book wraps around when no more words can fit on a line.

## Tutorials

- Using Containers
# HingeJoint3D

Inherits: Joint3D < Node3D < Node < Object

A physics joint that restricts the rotation of a 3D physics body around an axis relative to another physics body.

## Description

A physics joint that restricts the rotation of a 3D physics body around an axis relative to another physics body. For example, Body A can be a StaticBody3D representing a door hinge that a RigidBody3D rotates around.

## Properties

float | angular_limit/bias | 0.3
bool | angular_limit/enable | false
float | angular_limit/lower | -1.5707964
float | angular_limit/relaxation | 1.0
float | angular_limit/softness | 0.9
float | angular_limit/upper | 1.5707964
bool | motor/enable | false
float | motor/max_impulse | 1.0
float | motor/target_velocity | 1.0
float | params/bias | 0.3

## Methods

bool | get_flag(flag: Flag) const
float | get_param(param: Param) const
void | set_flag(flag: Flag, enabled: bool)
void | set_param(param: Param, value: float)

---

## Enumerations

enum Param
Param PARAM_BIAS = 0

The speed with which the two bodies get pulled together when they move in different directions.

Param PARAM_LIMIT_UPPER = 1

The maximum rotation. Only active if angular_limit/enable is true.

Param PARAM_LIMIT_LOWER = 2

The minimum rotation. Only active if angular_limit/enable is true.

Param PARAM_LIMIT_BIAS = 3

The speed with which the rotation across the axis perpendicular to the hinge gets corrected.

Param PARAM_LIMIT_SOFTNESS = 4

Deprecated: This property is never used by the engine and is kept for compatibility purpose.

Param PARAM_LIMIT_RELAXATION = 5

The lower this value, the more the rotation gets slowed down.

Param PARAM_MOTOR_TARGET_VELOCITY = 6

Target speed for the motor.

Param PARAM_MOTOR_MAX_IMPULSE = 7

Maximum acceleration for the motor.

Param PARAM_MAX = 8

Represents the size of the Param enum.

---

enum Flag
Flag FLAG_USE_LIMIT = 0

If true, the hinges maximum and minimum rotation, defined by angular_limit/lower and angular_limit/upper has effects.

Flag FLAG_ENABLE_MOTOR = 1

When activated, a motor turns the hinge.

Flag FLAG_MAX = 2

Represents the size of the Flag enum.

---

## Property Descriptions

float angular_limit/bias = 0.3 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The speed with which the rotation across the axis perpendicular to the hinge gets corrected.

---

bool angular_limit/enable = false 

- void set_flag(flag: Flag, enabled: bool)
- bool get_flag(flag: Flag) const

If true, the hinges maximum and minimum rotation, defined by angular_limit/lower and angular_limit/upper has effects.

---

float angular_limit/lower = -1.5707964 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The minimum rotation. Only active if angular_limit/enable is true.

---

float angular_limit/relaxation = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The lower this value, the more the rotation gets slowed down.

---

float angular_limit/softness = 0.9 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Deprecated: This property is never set by the engine and is kept for compatibility purposes.

---

float angular_limit/upper = 1.5707964 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The maximum rotation. Only active if angular_limit/enable is true.

---

bool motor/enable = false 

- void set_flag(flag: Flag, enabled: bool)
- bool get_flag(flag: Flag) const

When activated, a motor turns the hinge.

---

float motor/max_impulse = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Maximum acceleration for the motor.

---

float motor/target_velocity = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Target speed for the motor.

---

float params/bias = 0.3 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The speed with which the two bodies get pulled together when they move in different directions.

---

## Method Descriptions

bool get_flag(flag: Flag) const 

Returns the value of the specified flag.

---

float get_param(param: Param) const 

Returns the value of the specified parameter.

---

void set_flag(flag: Flag, enabled: bool) 

If true, enables the specified flag.

---

void set_param(param: Param, value: float) 

Sets the value of the specified parameter.
# HScrollBar

Inherits: ScrollBar < Range < Control < CanvasItem < Node < Object

A horizontal scrollbar that goes from left (min) to right (max).

## Description

A horizontal scrollbar, typically used to navigate through content that extends beyond the visible width of a control. It is a Range-based control and goes from left (min) to right (max).

## Theme Properties

int | padding_bottom | 0
int | padding_top | 0

---

## Theme Property Descriptions

int padding_bottom = 0 

Padding between the bottom of the ScrollBar.scroll element and the ScrollBar.grabber.

Note: To apply horizontal padding, modify the left/right content margins of ScrollBar.scroll instead.

---

int padding_top = 0 

Padding between the top of the ScrollBar.scroll element and the ScrollBar.grabber.

Note: To apply horizontal padding, modify the left/right content margins of ScrollBar.scroll instead.
# HSeparator

Inherits: Separator < Control < CanvasItem < Node < Object

A horizontal line used for separating other controls.

## Description

A horizontal separator used for separating other controls that are arranged vertically. HSeparator is purely visual and normally drawn as a StyleBoxLine.
# HSlider

Inherits: Slider < Range < Control < CanvasItem < Node < Object

A horizontal slider that goes from left (min) to right (max).

## Description

A horizontal slider, used to adjust a value by moving a grabber along a horizontal axis. It is a Range-based control and goes from left (min) to right (max).
# HSplitContainer

Inherits: SplitContainer < Container < Control < CanvasItem < Node < Object

A container that splits two child controls horizontally and provides a grabber for adjusting the split ratio.

## Description

A container that accepts only two child controls, then arranges them horizontally and creates a divisor between them. The divisor can be dragged around to change the size relation between the child controls.

## Tutorials

- Using Containers
# HTTPRequest

Inherits: Node < Object

A node with the ability to send HTTP(S) requests.

## Description

A node with the ability to send HTTP requests. Uses HTTPClient internally.

Can be used to make HTTP requests, i.e. download or upload files or web content via HTTP.

Warning: See the notes and warnings on HTTPClient for limitations, especially regarding TLS security.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

Example: Contact a REST API and print one of its returned fields:

```
func _ready():
    # Create an HTTP request node and connect its completion signal.
    var http_request = HTTPRequest.new()
    add_child(http_request)
    http_request.request_completed.connect(self._http_request_completed)
    # Perform a GET request. The URL below returns JSON as of writing.
    var error = http_request.request("https://httpbin.org/get")
    if error != OK:
        push_error("An error occurred in the HTTP request.")
    # Perform a POST request. The URL below returns JSON as of writing.
    # Note: Don't make simultaneous requests using a single HTTPRequest node.
    # The snippet below is provided for reference only.
    var body = JSON.stringify({"name": "Godette"})
    error = http_request.request("https://httpbin.org/post", [], HTTPClient.METHOD_POST, body)
    if error != OK:
        push_error("An error occurred in the HTTP request.")
# Called when the HTTP request is completed.
func _http_request_completed(result, response_code, headers, body):
    var json = JSON.new()
    json.parse(body.get_string_from_utf8())
    var response = json.get_data()
    # Will print the user agent string used by the HTTPRequest node (as recognized by httpbin.org).
    print(response.headers["User-Agent"])
```

```
public override void _Ready()
{
    // Create an HTTP request node and connect its completion signal.
    var httpRequest = new HttpRequest();
    AddChild(httpRequest);
    httpRequest.RequestCompleted += HttpRequestCompleted;
    // Perform a GET request. The URL below returns JSON as of writing.
    Error error = httpRequest.Request("https://httpbin.org/get");
    if (error != Error.Ok)
    {
        GD.PushError("An error occurred in the HTTP request.");
    }
    // Perform a POST request. The URL below returns JSON as of writing.
    // Note: Don't make simultaneous requests using a single HTTPRequest node.
    // The snippet below is provided for reference only.
    string body = Json.Stringify(new Godot.Collections.Dictionary
    {
        { "name", "Godette" }
    });
    error = httpRequest.Request("https://httpbin.org/post", null, HttpClient.Method.Post, body);
    if (error != Error.Ok)
    {
        GD.PushError("An error occurred in the HTTP request.");
    }
}
// Called when the HTTP request is completed.
private void HttpRequestCompleted(long result, long responseCode, string[] headers, byte[] body)
{
    var json = new Json();
    json.Parse(body.GetStringFromUtf8());
    var response = json.GetData().AsGodotDictionary();
    // Will print the user agent string used by the HTTPRequest node (as recognized by httpbin.org).
    GD.Print((response["headers"].AsGodotDictionary())["User-Agent"]);
}
```

Example: Load an image using HTTPRequest and display it:

```
func _ready():
    # Create an HTTP request node and connect its completion signal.
    var http_request = HTTPRequest.new()
    add_child(http_request)
    http_request.request_completed.connect(self._http_request_completed)
    # Perform the HTTP request. The URL below returns a PNG image as of writing.
    var error = http_request.request("https://placehold.co/512.png")
    if error != OK:
        push_error("An error occurred in the HTTP request.")
# Called when the HTTP request is completed.
func _http_request_completed(result, response_code, headers, body):
    if result != HTTPRequest.RESULT_SUCCESS:
        push_error("Image couldn't be downloaded. Try a different image.")
    var image = Image.new()
    var error = image.load_png_from_buffer(body)
    if error != OK:
        push_error("Couldn't load the image.")
    var texture = ImageTexture.create_from_image(image)
    # Display the image in a TextureRect node.
    var texture_rect = TextureRect.new()
    add_child(texture_rect)
    texture_rect.texture = texture
```

```
public override void _Ready()
{
    // Create an HTTP request node and connect its completion signal.
    var httpRequest = new HttpRequest();
    AddChild(httpRequest);
    httpRequest.RequestCompleted += HttpRequestCompleted;
    // Perform the HTTP request. The URL below returns a PNG image as of writing.
    Error error = httpRequest.Request("https://placehold.co/512.png");
    if (error != Error.Ok)
    {
        GD.PushError("An error occurred in the HTTP request.");
    }
}
// Called when the HTTP request is completed.
private void HttpRequestCompleted(long result, long responseCode, string[] headers, byte[] body)
{
    if (result != (long)HttpRequest.Result.Success)
    {
        GD.PushError("Image couldn't be downloaded. Try a different image.");
    }
    var image = new Image();
    Error error = image.LoadPngFromBuffer(body);
    if (error != Error.Ok)
    {
        GD.PushError("Couldn't load the image.");
    }
    var texture = ImageTexture.CreateFromImage(image);
    // Display the image in a TextureRect node.
    var textureRect = new TextureRect();
    AddChild(textureRect);
    textureRect.Texture = texture;
}
```

Note: HTTPRequest nodes will automatically handle decompression of response bodies. An Accept-Encoding header will be automatically added to each of your requests, unless one is already specified. Any response with a Content-Encoding: gzip header will automatically be decompressed and delivered to you as uncompressed bytes.

## Tutorials

- Making HTTP requests
- TLS certificates

## Properties

bool | accept_gzip | true
int | body_size_limit | -1
int | download_chunk_size | 65536
String | download_file | ""
int | max_redirects | 8
float | timeout | 0.0
bool | use_threads | false

## Methods

void | cancel_request()
int | get_body_size() const
int | get_downloaded_bytes() const
Status | get_http_client_status() const
Error | request(url: String, custom_headers: PackedStringArray = PackedStringArray(), method: Method = 0, request_data: String = "")
Error | request_raw(url: String, custom_headers: PackedStringArray = PackedStringArray(), method: Method = 0, request_data_raw: PackedByteArray = PackedByteArray())
void | set_http_proxy(host: String, port: int)
void | set_https_proxy(host: String, port: int)
void | set_tls_options(client_options: TLSOptions)

---

## Signals

request_completed(result: int, response_code: int, headers: PackedStringArray, body: PackedByteArray) 

Emitted when a request is completed.

---

## Enumerations

enum Result
Result RESULT_SUCCESS = 0

Request successful.

Result RESULT_CHUNKED_BODY_SIZE_MISMATCH = 1

Request failed due to a mismatch between the expected and actual chunked body size during transfer. Possible causes include network errors, server misconfiguration, or issues with chunked encoding.

Result RESULT_CANT_CONNECT = 2

Request failed while connecting.

Result RESULT_CANT_RESOLVE = 3

Request failed while resolving.

Result RESULT_CONNECTION_ERROR = 4

Request failed due to connection (read/write) error.

Result RESULT_TLS_HANDSHAKE_ERROR = 5

Request failed on TLS handshake.

Result RESULT_NO_RESPONSE = 6

Request does not have a response (yet).

Result RESULT_BODY_SIZE_LIMIT_EXCEEDED = 7

Request exceeded its maximum size limit, see body_size_limit.

Result RESULT_BODY_DECOMPRESS_FAILED = 8

Request failed due to an error while decompressing the response body. Possible causes include unsupported or incorrect compression format, corrupted data, or incomplete transfer.

Result RESULT_REQUEST_FAILED = 9

Request failed (currently unused).

Result RESULT_DOWNLOAD_FILE_CANT_OPEN = 10

HTTPRequest couldn't open the download file.

Result RESULT_DOWNLOAD_FILE_WRITE_ERROR = 11

HTTPRequest couldn't write to the download file.

Result RESULT_REDIRECT_LIMIT_REACHED = 12

Request reached its maximum redirect limit, see max_redirects.

Result RESULT_TIMEOUT = 13

Request failed due to a timeout. If you expect requests to take a long time, try increasing the value of timeout or setting it to 0.0 to remove the timeout completely.

---

## Property Descriptions

bool accept_gzip = true 

- void set_accept_gzip(value: bool)
- bool is_accepting_gzip()

If true, this header will be added to each request: Accept-Encoding: gzip, deflate telling servers that it's okay to compress response bodies.

Any Response body declaring a Content-Encoding of either gzip or deflate will then be automatically decompressed, and the uncompressed bytes will be delivered via request_completed.

If the user has specified their own Accept-Encoding header, then no header will be added regardless of accept_gzip.

If false no header will be added, and no decompression will be performed on response bodies. The raw bytes of the response body will be returned via request_completed.

---

int body_size_limit = -1 

- void set_body_size_limit(value: int)
- int get_body_size_limit()

Maximum allowed size for response bodies. If the response body is compressed, this will be used as the maximum allowed size for the decompressed body.

---

int download_chunk_size = 65536 

- void set_download_chunk_size(value: int)
- int get_download_chunk_size()

The size of the buffer used and maximum bytes to read per iteration. See HTTPClient.read_chunk_size.

Set this to a lower value (e.g. 4096 for 4 KiB) when downloading small files to decrease memory usage at the cost of download speeds.

---

String download_file = "" 

- void set_download_file(value: String)
- String get_download_file()

The file to download into. Will output any received file into it.

---

int max_redirects = 8 

- void set_max_redirects(value: int)
- int get_max_redirects()

Maximum number of allowed redirects.

---

float timeout = 0.0 

- void set_timeout(value: float)
- float get_timeout()

The duration to wait before a request times out, in seconds (independent of Engine.time_scale). If timeout is set to 0.0, the request will never time out.

For simple requests, such as communication with a REST API, it is recommended to set timeout to a value suitable for the server response time (commonly between 1.0 and 10.0). This will help prevent unwanted timeouts caused by variation in response times while still allowing the application to detect when a request has timed out. For larger requests such as file downloads, it is recommended to set timeout to 0.0, disabling the timeout functionality. This will help prevent large transfers from failing due to exceeding the timeout value.

---

bool use_threads = false 

- void set_use_threads(value: bool)
- bool is_using_threads()

If true, multithreading is used to improve performance.

---

## Method Descriptions

void cancel_request() 

Cancels the current request.

---

int get_body_size() const 

Returns the response body length.

Note: Some Web servers may not send a body length. In this case, the value returned will be -1. If using chunked transfer encoding, the body length will also be -1.

---

int get_downloaded_bytes() const 

Returns the number of bytes this HTTPRequest downloaded.

---

Status get_http_client_status() const 

Returns the current status of the underlying HTTPClient.

---

Error request(url: String, custom_headers: PackedStringArray = PackedStringArray(), method: Method = 0, request_data: String = "") 

Creates request on the underlying HTTPClient. If there is no configuration errors, it tries to connect using HTTPClient.connect_to_host() and passes parameters onto HTTPClient.request().

Returns @GlobalScope.OK if request is successfully created. (Does not imply that the server has responded), @GlobalScope.ERR_UNCONFIGURED if not in the tree, @GlobalScope.ERR_BUSY if still processing previous request, @GlobalScope.ERR_INVALID_PARAMETER if given string is not a valid URL format, or @GlobalScope.ERR_CANT_CONNECT if not using thread and the HTTPClient cannot connect to host.

Note: When method is HTTPClient.METHOD_GET, the payload sent via request_data might be ignored by the server or even cause the server to reject the request (check RFC 7231 section 4.3.1 [https://datatracker.ietf.org/doc/html/rfc7231#section-4.3.1] for more details). As a workaround, you can send data as a query string in the URL (see String.uri_encode() for an example).

Note: It's recommended to use transport encryption (TLS) and to avoid sending sensitive information (such as login credentials) in HTTP GET URL parameters. Consider using HTTP POST requests or HTTP headers for such information instead.

---

Error request_raw(url: String, custom_headers: PackedStringArray = PackedStringArray(), method: Method = 0, request_data_raw: PackedByteArray = PackedByteArray()) 

Creates request on the underlying HTTPClient using a raw array of bytes for the request body. If there is no configuration errors, it tries to connect using HTTPClient.connect_to_host() and passes parameters onto HTTPClient.request().

Returns @GlobalScope.OK if request is successfully created. (Does not imply that the server has responded), @GlobalScope.ERR_UNCONFIGURED if not in the tree, @GlobalScope.ERR_BUSY if still processing previous request, @GlobalScope.ERR_INVALID_PARAMETER if given string is not a valid URL format, or @GlobalScope.ERR_CANT_CONNECT if not using thread and the HTTPClient cannot connect to host.

---

void set_http_proxy(host: String, port: int) 

Sets the proxy server for HTTP requests.

The proxy server is unset if host is empty or port is -1.

---

void set_https_proxy(host: String, port: int) 

Sets the proxy server for HTTPS requests.

The proxy server is unset if host is empty or port is -1.

---

void set_tls_options(client_options: TLSOptions) 

Sets the TLSOptions to be used when connecting to an HTTPS server. See TLSOptions.client().
