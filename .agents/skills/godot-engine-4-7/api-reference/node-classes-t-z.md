# Sprite3D

Inherits: SpriteBase3D < GeometryInstance3D < VisualInstance3D < Node3D < Node < Object

2D sprite node in a 3D world.

## Description

A node that displays a 2D texture in a 3D environment. The texture displayed can be a region from a larger atlas texture, or a frame from a sprite sheet animation. See also SpriteBase3D where properties such as the billboard mode are defined.

## Properties

int | frame | 0
Vector2i | frame_coords | Vector2i(0, 0)
int | hframes | 1
bool | region_enabled | false
Rect2 | region_rect | Rect2(0, 0, 0, 0)
Texture2D | texture |
int | vframes | 1

---

## Signals

frame_changed() 

Emitted when the frame changes.

---

texture_changed() 

Emitted when the texture changes.

---

## Property Descriptions

int frame = 0 

- void set_frame(value: int)
- int get_frame()

Current frame to display from sprite sheet. hframes or vframes must be greater than 1. This property is automatically adjusted when hframes or vframes are changed to keep pointing to the same visual frame (same column and row). If that's impossible, this value is reset to 0.

---

Vector2i frame_coords = Vector2i(0, 0) 

- void set_frame_coords(value: Vector2i)
- Vector2i get_frame_coords()

Coordinates of the frame to display from sprite sheet. This is as an alias for the frame property. hframes or vframes must be greater than 1.

---

int hframes = 1 

- void set_hframes(value: int)
- int get_hframes()

The number of columns in the sprite sheet. When this property is changed, frame is adjusted so that the same visual frame is maintained (same row and column). If that's impossible, frame is reset to 0.

---

bool region_enabled = false 

- void set_region_enabled(value: bool)
- bool is_region_enabled()

If true, the sprite will use region_rect and display only the specified part of its texture.

---

Rect2 region_rect = Rect2(0, 0, 0, 0) 

- void set_region_rect(value: Rect2)
- Rect2 get_region_rect()

The region of the atlas texture to display. region_enabled must be true.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

Texture2D object to draw. If GeometryInstance3D.material_override is used, this will be overridden. The size information is still used.

---

int vframes = 1 

- void set_vframes(value: int)
- int get_vframes()

The number of rows in the sprite sheet. When this property is changed, frame is adjusted so that the same visual frame is maintained (same row and column). If that's impossible, frame is reset to 0.
# SpriteBase3D

Inherits: GeometryInstance3D < VisualInstance3D < Node3D < Node < Object

Inherited By: AnimatedSprite3D, Sprite3D

2D sprite node in 3D environment.

## Description

A node that displays 2D texture information in a 3D environment. See also Sprite3D where many other properties are defined.

## Properties

float | alpha_antialiasing_edge | 0.0
AlphaAntiAliasing | alpha_antialiasing_mode | 0
AlphaCutMode | alpha_cut | 0
float | alpha_hash_scale | 1.0
float | alpha_scissor_threshold | 0.5
Axis | axis | 2
BillboardMode | billboard | 0
bool | centered | true
bool | double_sided | true
bool | fixed_size | false
bool | flip_h | false
bool | flip_v | false
Color | modulate | Color(1, 1, 1, 1)
bool | no_depth_test | false
Vector2 | offset | Vector2(0, 0)
float | pixel_size | 0.01
int | render_priority | 0
bool | shaded | false
TextureFilter | texture_filter | 3
bool | transparent | true

## Methods

TriangleMesh | generate_triangle_mesh() const
bool | get_draw_flag(flag: DrawFlags) const
Rect2 | get_item_rect() const
void | set_draw_flag(flag: DrawFlags, enabled: bool)

---

## Enumerations

enum DrawFlags
DrawFlags FLAG_TRANSPARENT = 0

If set, the texture's transparency and the opacity are used to make those parts of the sprite invisible.

DrawFlags FLAG_SHADED = 1

If set, lights in the environment affect the sprite.

DrawFlags FLAG_DOUBLE_SIDED = 2

If set, texture can be seen from the back as well. If not, the texture is invisible when looking at it from behind.

DrawFlags FLAG_DISABLE_DEPTH_TEST = 3

Disables the depth test, so this object is drawn on top of all others. However, objects drawn after it in the draw order may cover it.

DrawFlags FLAG_FIXED_SIZE = 4

Label is scaled by depth so that it always appears the same size on screen.

DrawFlags FLAG_MAX = 5

Represents the size of the DrawFlags enum.

---

enum AlphaCutMode
AlphaCutMode ALPHA_CUT_DISABLED = 0

This mode performs standard alpha blending. It can display translucent areas, but transparency sorting issues may be visible when multiple transparent materials are overlapping.

AlphaCutMode ALPHA_CUT_DISCARD = 1

This mode only allows fully transparent or fully opaque pixels. Harsh edges will be visible unless some form of screen-space antialiasing is enabled (see ProjectSettings.rendering/anti_aliasing/quality/screen_space_aa). On the bright side, this mode doesn't suffer from transparency sorting issues when multiple transparent materials are overlapping. This mode is also known as alpha testing or 1-bit transparency.

AlphaCutMode ALPHA_CUT_OPAQUE_PREPASS = 2

This mode draws fully opaque pixels in the depth prepass. This is slower than ALPHA_CUT_DISABLED or ALPHA_CUT_DISCARD, but it allows displaying translucent areas and smooth edges while using proper sorting.

AlphaCutMode ALPHA_CUT_HASH = 3

This mode draws cuts off all values below a spatially-deterministic threshold, the rest will remain opaque.

---

## Property Descriptions

float alpha_antialiasing_edge = 0.0 

- void set_alpha_antialiasing_edge(value: float)
- float get_alpha_antialiasing_edge()

Threshold at which antialiasing will be applied on the alpha channel.

---

AlphaAntiAliasing alpha_antialiasing_mode = 0 

- void set_alpha_antialiasing(value: AlphaAntiAliasing)
- AlphaAntiAliasing get_alpha_antialiasing()

The type of alpha antialiasing to apply.

---

AlphaCutMode alpha_cut = 0 

- void set_alpha_cut_mode(value: AlphaCutMode)
- AlphaCutMode get_alpha_cut_mode()

The alpha cutting mode to use for the sprite.

---

float alpha_hash_scale = 1.0 

- void set_alpha_hash_scale(value: float)
- float get_alpha_hash_scale()

The hashing scale for Alpha Hash. Recommended values between 0 and 2.

---

float alpha_scissor_threshold = 0.5 

- void set_alpha_scissor_threshold(value: float)
- float get_alpha_scissor_threshold()

Threshold at which the alpha scissor will discard values.

---

Axis axis = 2 

- void set_axis(value: Axis)
- Axis get_axis()

The direction in which the front of the texture faces.

---

BillboardMode billboard = 0 

- void set_billboard_mode(value: BillboardMode)
- BillboardMode get_billboard_mode()

The billboard mode to use for the sprite.

Note: When billboarding is enabled and the material also casts shadows, billboards will face the camera in the scene when rendering shadows. In scenes with multiple cameras, the intended shadow cannot be determined and this will result in undefined behavior. See GitHub Pull Request #72638 [https://github.com/godotengine/godot/pull/72638] for details.

---

bool centered = true 

- void set_centered(value: bool)
- bool is_centered()

If true, texture will be centered.

---

bool double_sided = true 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, texture can be seen from the back as well, if false, it is invisible when looking at it from behind.

---

bool fixed_size = false 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, the texture is rendered at the same size regardless of distance. The texture's size on screen is the same as if the camera was 1.0 units away from the texture's origin, regardless of the actual distance from the camera. The Camera3D's field of view (or Camera3D.size when in orthogonal/frustum mode) still affects the size the sprite is drawn at.

---

bool flip_h = false 

- void set_flip_h(value: bool)
- bool is_flipped_h()

If true, texture is flipped horizontally.

---

bool flip_v = false 

- void set_flip_v(value: bool)
- bool is_flipped_v()

If true, texture is flipped vertically.

---

Color modulate = Color(1, 1, 1, 1) 

- void set_modulate(value: Color)
- Color get_modulate()

A color value used to multiply the texture's colors. Can be used for mood-coloring or to simulate the color of ambient light.

Note: Unlike CanvasItem.modulate for 2D, colors with values above 1.0 (overbright) are not supported.

Note: If a GeometryInstance3D.material_override is defined on the SpriteBase3D, the material override must be configured to take vertex colors into account for albedo. Otherwise, the color defined in modulate will be ignored. For a BaseMaterial3D, BaseMaterial3D.vertex_color_use_as_albedo must be true. For a ShaderMaterial, ALBEDO *= COLOR.rgb; must be inserted in the shader's fragment() function.

---

bool no_depth_test = false 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, depth testing is disabled and the object will be drawn in render order.

---

Vector2 offset = Vector2(0, 0) 

- void set_offset(value: Vector2)
- Vector2 get_offset()

The texture's drawing offset.

Note: When you increase offset.y in Sprite3D, the sprite moves upward in world space (i.e., +Y is up).

---

float pixel_size = 0.01 

- void set_pixel_size(value: float)
- float get_pixel_size()

The size of one pixel's width on the sprite to scale it in 3D.

---

int render_priority = 0 

- void set_render_priority(value: int)
- int get_render_priority()

Sets the render priority for the sprite. Higher priority objects will be sorted in front of lower priority objects.

Note: This only applies if alpha_cut is set to ALPHA_CUT_DISABLED (default value).

Note: This only applies to sorting of transparent objects. This will not impact how transparent objects are sorted relative to opaque objects. This is because opaque objects are not sorted, while transparent objects are sorted from back to front (subject to priority).

---

bool shaded = false 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, the Light3D in the Environment has effects on the sprite.

---

TextureFilter texture_filter = 3 

- void set_texture_filter(value: TextureFilter)
- TextureFilter get_texture_filter()

Filter flags for the texture.

Note: Linear filtering may cause artifacts around the edges, which are especially noticeable on opaque textures. To prevent this, use textures with transparent or identical colors around the edges.

---

bool transparent = true 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, the texture's transparency and the opacity are used to make those parts of the sprite invisible.

---

## Method Descriptions

TriangleMesh generate_triangle_mesh() const 

Returns a TriangleMesh with the sprite's vertices following its current configuration (such as its axis and pixel_size).

---

bool get_draw_flag(flag: DrawFlags) const 

Returns the value of the specified flag.

---

Rect2 get_item_rect() const 

Returns the rectangle representing this sprite.

---

void set_draw_flag(flag: DrawFlags, enabled: bool) 

If true, the specified flag will be enabled.
# StaticBody2D

Inherits: PhysicsBody2D < CollisionObject2D < Node2D < CanvasItem < Node < Object

Inherited By: AnimatableBody2D

A 2D physics body that can't be moved by external forces. When moved manually, it doesn't affect other bodies in its path.

## Description

A static 2D physics body. It can't be moved by external forces or contacts, but can be moved manually by other means such as code, AnimationMixers (with AnimationMixer.callback_mode_process set to AnimationMixer.ANIMATION_CALLBACK_MODE_PROCESS_PHYSICS), and RemoteTransform2D.

When StaticBody2D is moved, it is teleported to its new position without affecting other physics bodies in its path. If this is not desired, use AnimatableBody2D instead.

StaticBody2D is useful for completely static objects like floors and walls, as well as moving surfaces like conveyor belts and circular revolving platforms (by using constant_linear_velocity and constant_angular_velocity).

## Tutorials

- Physics introduction
- Troubleshooting physics issues

## Properties

float | constant_angular_velocity | 0.0
Vector2 | constant_linear_velocity | Vector2(0, 0)
PhysicsMaterial | physics_material_override |

---

## Property Descriptions

float constant_angular_velocity = 0.0 

- void set_constant_angular_velocity(value: float)
- float get_constant_angular_velocity()

The body's constant angular velocity. This does not rotate the body, but affects touching bodies, as if it were rotating.

---

Vector2 constant_linear_velocity = Vector2(0, 0) 

- void set_constant_linear_velocity(value: Vector2)
- Vector2 get_constant_linear_velocity()

The body's constant linear velocity. This does not move the body, but affects touching bodies, as if it were moving.

---

PhysicsMaterial physics_material_override 

- void set_physics_material_override(value: PhysicsMaterial)
- PhysicsMaterial get_physics_material_override()

The physics material override for the body.

If a material is assigned to this property, it will be used instead of any other physics material, such as an inherited one.
# StaticBody3D

Inherits: PhysicsBody3D < CollisionObject3D < Node3D < Node < Object

Inherited By: AnimatableBody3D

A 3D physics body that can't be moved by external forces. When moved manually, it doesn't affect other bodies in its path.

## Description

A static 3D physics body. It can't be moved by external forces or contacts, but can be moved manually by other means such as code, AnimationMixers (with AnimationMixer.callback_mode_process set to AnimationMixer.ANIMATION_CALLBACK_MODE_PROCESS_PHYSICS), and RemoteTransform3D.

When StaticBody3D is moved, it is teleported to its new position without affecting other physics bodies in its path. If this is not desired, use AnimatableBody3D instead.

StaticBody3D is useful for completely static objects like floors and walls, as well as moving surfaces like conveyor belts and circular revolving platforms (by using constant_linear_velocity and constant_angular_velocity).

## Tutorials

- Physics introduction
- Troubleshooting physics issues
- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

Vector3 | constant_angular_velocity | Vector3(0, 0, 0)
Vector3 | constant_linear_velocity | Vector3(0, 0, 0)
PhysicsMaterial | physics_material_override |

---

## Property Descriptions

Vector3 constant_angular_velocity = Vector3(0, 0, 0) 

- void set_constant_angular_velocity(value: Vector3)
- Vector3 get_constant_angular_velocity()

The body's constant angular velocity. This does not rotate the body, but affects touching bodies, as if it were rotating.

---

Vector3 constant_linear_velocity = Vector3(0, 0, 0) 

- void set_constant_linear_velocity(value: Vector3)
- Vector3 get_constant_linear_velocity()

The body's constant linear velocity. This does not move the body, but affects touching bodies, as if it were moving.

---

PhysicsMaterial physics_material_override 

- void set_physics_material_override(value: PhysicsMaterial)
- PhysicsMaterial get_physics_material_override()

The physics material override for the body.

If a material is assigned to this property, it will be used instead of any other physics material, such as an inherited one.
# StatusIndicator

Inherits: Node < Object

Application status indicator (aka notification area icon).

Note: Status indicator is implemented on macOS and Windows.

## Properties

Texture2D | icon |
NodePath | menu | NodePath("")
String | tooltip | ""
bool | visible | true

## Methods

Rect2 | get_rect() const

---

## Signals

pressed(mouse_button: int, mouse_position: Vector2i) 

Emitted when the status indicator is pressed.

---

## Property Descriptions

Texture2D icon 

- void set_icon(value: Texture2D)
- Texture2D get_icon()

Status indicator icon.

---

NodePath menu = NodePath("") 

- void set_menu(value: NodePath)
- NodePath get_menu()

Status indicator native popup menu. If this is set, the pressed signal is not emitted.

Note: Native popup is only supported if NativeMenu supports NativeMenu.FEATURE_POPUP_MENU feature.

---

String tooltip = "" 

- void set_tooltip(value: String)
- String get_tooltip()

Status indicator tooltip.

---

bool visible = true 

- void set_visible(value: bool)
- bool is_visible()

If true, the status indicator is visible.

---

## Method Descriptions

Rect2 get_rect() const 

Returns the status indicator rectangle in screen coordinates. If this status indicator is not visible, returns an empty Rect2.
# SubViewport

Inherits: Viewport < Node < Object

An interface to a game world that doesn't create a window or draw to the screen directly.

## Description

SubViewport Isolates a rectangular region of a scene to be displayed independently. This can be used, for example, to display UI in 3D space.

Note: SubViewport is a Viewport that isn't a Window, i.e. it doesn't draw anything by itself. To display anything, SubViewport must have a non-zero size and be either put inside a SubViewportContainer or assigned to a ViewportTexture.

Note: InputEvents are not passed to a standalone SubViewport by default. To ensure InputEvent propagation, a SubViewport can be placed inside of a SubViewportContainer.

## Tutorials

- Using Viewports
- Viewport and canvas transforms
- GUI in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2807]
- 3D in 2D Viewport Demo [https://godotengine.org/asset-library/asset/2804]
- 2D in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2803]
- Screen Capture Demo [https://godotengine.org/asset-library/asset/2808]
- Dynamic Split Screen Demo [https://godotengine.org/asset-library/asset/2806]
- 3D Resolution Scaling Demo [https://godotengine.org/asset-library/asset/2805]

## Properties

ClearMode | render_target_clear_mode | 0
UpdateMode | render_target_update_mode | 2
Vector2i | size | Vector2i(512, 512)
Vector2i | size_2d_override | Vector2i(0, 0)
bool | size_2d_override_stretch | false
int | view_count | 1

---

## Enumerations

enum ClearMode
ClearMode CLEAR_MODE_ALWAYS = 0

Always clear the render target before drawing.

ClearMode CLEAR_MODE_NEVER = 1

Never clear the render target.

ClearMode CLEAR_MODE_ONCE = 2

Clear the render target on the next frame, then switch to CLEAR_MODE_NEVER.

---

enum UpdateMode
UpdateMode UPDATE_DISABLED = 0

Do not update the render target.

UpdateMode UPDATE_ONCE = 1

Update the render target once, then switch to UPDATE_DISABLED.

UpdateMode UPDATE_WHEN_VISIBLE = 2

Update the render target only when it is visible. This is the default value.

UpdateMode UPDATE_WHEN_PARENT_VISIBLE = 3

Update the render target only when its parent is visible.

UpdateMode UPDATE_ALWAYS = 4

Always update the render target.

---

## Property Descriptions

ClearMode render_target_clear_mode = 0 

- void set_clear_mode(value: ClearMode)
- ClearMode get_clear_mode()

The clear mode when the sub-viewport is used as a render target.

Note: This property is intended for 2D usage.

---

UpdateMode render_target_update_mode = 2 

- void set_update_mode(value: UpdateMode)
- UpdateMode get_update_mode()

The update mode when the sub-viewport is used as a render target.

---

Vector2i size = Vector2i(512, 512) 

- void set_size(value: Vector2i)
- Vector2i get_size()

The width and height of the sub-viewport. Must be set to a value greater than or equal to 2 pixels on both dimensions. Otherwise, nothing will be displayed.

Note: If the parent node is a SubViewportContainer and its SubViewportContainer.stretch is true, the viewport size cannot be changed manually.

---

Vector2i size_2d_override = Vector2i(0, 0) 

- void set_size_2d_override(value: Vector2i)
- Vector2i get_size_2d_override()

The 2D size override of the sub-viewport. If either the width or height is 0, the override is disabled.

---

bool size_2d_override_stretch = false 

- void set_size_2d_override_stretch(value: bool)
- bool is_size_2d_override_stretch_enabled()

If true, the 2D size override affects stretch as well.

---

int view_count = 1 

- void set_view_count(value: int)
- int get_view_count()

The number of view layers we are rendering to. Set this to 2 to enable stereo rendering.
# SubViewportContainer

Inherits: Container < Control < CanvasItem < Node < Object

A container used for displaying the contents of a SubViewport.

## Description

A container that displays the contents of underlying SubViewport child nodes. It uses the combined size of the SubViewports as minimum size, unless stretch is enabled.

Note: Changing a SubViewportContainer's Control.scale will cause its contents to appear distorted. To change its visual size without causing distortion, adjust the node's margins instead (if it's not already in a container).

Note: The SubViewportContainer forwards mouse-enter and mouse-exit notifications to its sub-viewports.

## Properties

FocusMode | focus_mode | 1 (overrides Control)
bool | mouse_target | false
bool | stretch | false
int | stretch_shrink | 1

## Methods

bool | _propagate_input_event(event: InputEvent) virtual const

---

## Property Descriptions

bool mouse_target = false 

- void set_mouse_target(value: bool)
- bool is_mouse_target_enabled()

Configure, if either the SubViewportContainer or alternatively the Control nodes of its SubViewport children should be available as targets of mouse-related functionalities, like identifying the drop target in drag-and-drop operations or cursor shape of hovered Control node.

If false, the Control nodes inside its SubViewport children are considered as targets.

If true, the SubViewportContainer itself will be considered as a target.

---

bool stretch = false 

- void set_stretch(value: bool)
- bool is_stretch_enabled()

If true, the sub-viewport will be automatically resized to the control's size.

Note: If true, this will prohibit changing SubViewport.size of its children manually.

---

int stretch_shrink = 1 

- void set_stretch_shrink(value: int)
- int get_stretch_shrink()

Divides the sub-viewport's effective resolution by this value while preserving its scale. This can be used to speed up rendering.

For example, a 1280×720 sub-viewport with stretch_shrink set to 2 will be rendered at 640×360 while occupying the same size in the container.

Note: stretch must be true for this property to work.

---

## Method Descriptions

bool _propagate_input_event(event: InputEvent) virtual const 

Experimental: This method may be changed or removed in future versions.

Virtual method to be implemented by the user. If it returns true, the event is propagated to SubViewport children. Propagation doesn't happen if it returns false. If the function is not implemented, all events are propagated to SubViewports.
# TabBar

Inherits: Control < CanvasItem < Node < Object

A control that provides a horizontal bar with tabs.

## Description

A control that provides a horizontal bar with tabs. Similar to TabContainer but is only in charge of drawing tabs, not interacting with children.

## Properties

bool | clip_tabs | true
bool | close_with_middle_mouse | true
int | current_tab | -1
bool | deselect_enabled | false
bool | drag_to_rearrange_enabled | false
FocusMode | focus_mode | 2 (overrides Control)
int | max_tab_width | 0
bool | scroll_to_selected | true
bool | scrolling_enabled | true
bool | select_with_rmb | false
bool | switch_on_drag_hover | true
AlignmentMode | tab_alignment | 0
CloseButtonDisplayPolicy | tab_close_display_policy | 0
int | tab_count | 0
bool | tab_{index}/disabled | false
Texture2D | tab_{index}/icon |
String | tab_{index}/title | ""
String | tab_{index}/tooltip | ""
int | tabs_rearrange_group | -1

## Methods

void | add_tab(title: String = "", icon: Texture2D = null)
void | clear_tabs()
void | ensure_tab_visible(idx: int)
bool | get_offset_buttons_visible() const
int | get_previous_tab() const
Texture2D | get_tab_button_icon(tab_idx: int) const
Texture2D | get_tab_icon(tab_idx: int) const
int | get_tab_icon_max_width(tab_idx: int) const
int | get_tab_idx_at_point(point: Vector2) const
String | get_tab_language(tab_idx: int) const
Variant | get_tab_metadata(tab_idx: int) const
int | get_tab_offset() const
Rect2 | get_tab_rect(tab_idx: int) const
TextDirection | get_tab_text_direction(tab_idx: int) const
String | get_tab_title(tab_idx: int) const
String | get_tab_tooltip(tab_idx: int) const
bool | is_tab_disabled(tab_idx: int) const
bool | is_tab_hidden(tab_idx: int) const
void | move_tab(from: int, to: int)
void | remove_tab(tab_idx: int)
bool | select_next_available()
bool | select_previous_available()
void | set_tab_button_icon(tab_idx: int, icon: Texture2D)
void | set_tab_disabled(tab_idx: int, disabled: bool)
void | set_tab_hidden(tab_idx: int, hidden: bool)
void | set_tab_icon(tab_idx: int, icon: Texture2D)
void | set_tab_icon_max_width(tab_idx: int, width: int)
void | set_tab_language(tab_idx: int, language: String)
void | set_tab_metadata(tab_idx: int, metadata: Variant)
void | set_tab_text_direction(tab_idx: int, direction: TextDirection)
void | set_tab_title(tab_idx: int, title: String)
void | set_tab_tooltip(tab_idx: int, tooltip: String)

## Theme Properties

Color | drop_mark_color | Color(1, 1, 1, 1)
Color | font_disabled_color | Color(0.875, 0.875, 0.875, 0.5)
Color | font_hovered_color | Color(0.95, 0.95, 0.95, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_selected_color | Color(0.95, 0.95, 0.95, 1)
Color | font_unselected_color | Color(0.7, 0.7, 0.7, 1)
Color | icon_disabled_color | Color(1, 1, 1, 1)
Color | icon_hovered_color | Color(1, 1, 1, 1)
Color | icon_selected_color | Color(1, 1, 1, 1)
Color | icon_unselected_color | Color(1, 1, 1, 1)
int | h_separation | 4
int | hover_switch_wait_msec | 500
int | icon_max_width | 0
int | outline_size | 0
int | tab_separation | 0
Font | font |
int | font_size |
Texture2D | close |
Texture2D | decrement |
Texture2D | decrement_highlight |
Texture2D | drop_mark |
Texture2D | increment |
Texture2D | increment_highlight |
StyleBox | button_highlight |
StyleBox | button_pressed |
StyleBox | tab_disabled |
StyleBox | tab_focus |
StyleBox | tab_hovered |
StyleBox | tab_selected |
StyleBox | tab_unselected |

---

## Signals

active_tab_rearranged(idx_to: int) 

Emitted when the active tab is rearranged via mouse drag. See drag_to_rearrange_enabled.

---

tab_button_pressed(tab: int) 

Emitted when a tab's right button is pressed. See set_tab_button_icon().

---

tab_changed(tab: int) 

Emitted when switching to another tab.

---

tab_clicked(tab: int) 

Emitted when a tab is clicked, even if it is the current tab.

---

tab_close_pressed(tab: int) 

Emitted when a tab's close button is pressed or, if close_with_middle_mouse is true, when middle-clicking on a tab.

Note: Tabs are not removed automatically; this behavior needs to be coded manually. For example:

```
$TabBar.tab_close_pressed.connect($TabBar.remove_tab)
```

```
GetNode("TabBar").TabClosePressed += GetNode("TabBar").RemoveTab;
```

---

tab_hovered(tab: int) 

Emitted when a tab is hovered by the mouse.

---

tab_rmb_clicked(tab: int) 

Emitted when a tab is right-clicked.

---

tab_selected(tab: int) 

Emitted when a tab is selected via click, directional input, or script, even if it is the current tab.

---

## Enumerations

enum AlignmentMode
AlignmentMode ALIGNMENT_LEFT = 0

Aligns tabs to the left.

AlignmentMode ALIGNMENT_CENTER = 1

Aligns tabs in the middle.

AlignmentMode ALIGNMENT_RIGHT = 2

Aligns tabs to the right.

AlignmentMode ALIGNMENT_MAX = 3

Represents the size of the AlignmentMode enum.

---

enum CloseButtonDisplayPolicy
CloseButtonDisplayPolicy CLOSE_BUTTON_SHOW_NEVER = 0

Never show the close buttons.

CloseButtonDisplayPolicy CLOSE_BUTTON_SHOW_ACTIVE_ONLY = 1

Only show the close button on the currently active tab.

CloseButtonDisplayPolicy CLOSE_BUTTON_SHOW_ALWAYS = 2

Show the close button on all tabs.

CloseButtonDisplayPolicy CLOSE_BUTTON_MAX = 3

Represents the size of the CloseButtonDisplayPolicy enum.

---

## Property Descriptions

bool clip_tabs = true 

- void set_clip_tabs(value: bool)
- bool get_clip_tabs()

If true, tabs overflowing this node's width will be hidden, displaying two navigation buttons instead. Otherwise, this node's minimum size is updated so that all tabs are visible.

---

bool close_with_middle_mouse = true 

- void set_close_with_middle_mouse(value: bool)
- bool get_close_with_middle_mouse()

If true, middle-clicking on a tab will emit the tab_close_pressed signal.

---

int current_tab = -1 

- void set_current_tab(value: int)
- int get_current_tab()

The index of the current selected tab. A value of -1 means that no tab is selected and can only be set when deselect_enabled is true or if all tabs are hidden or disabled.

---

bool deselect_enabled = false 

- void set_deselect_enabled(value: bool)
- bool get_deselect_enabled()

If true, all tabs can be deselected so that no tab is selected. Click on the current tab to deselect it.

---

bool drag_to_rearrange_enabled = false 

- void set_drag_to_rearrange_enabled(value: bool)
- bool get_drag_to_rearrange_enabled()

If true, tabs can be rearranged with mouse drag.

---

int max_tab_width = 0 

- void set_max_tab_width(value: int)
- int get_max_tab_width()

Sets the maximum width which all tabs should be limited to. Unlimited if set to 0.

---

bool scroll_to_selected = true 

- void set_scroll_to_selected(value: bool)
- bool get_scroll_to_selected()

If true, the tab offset will be changed to keep the currently selected tab visible.

---

bool scrolling_enabled = true 

- void set_scrolling_enabled(value: bool)
- bool get_scrolling_enabled()

if true, the mouse's scroll wheel can be used to navigate the scroll view.

---

bool select_with_rmb = false 

- void set_select_with_rmb(value: bool)
- bool get_select_with_rmb()

If true, enables selecting a tab with the right mouse button.

---

bool switch_on_drag_hover = true 

- void set_switch_on_drag_hover(value: bool)
- bool get_switch_on_drag_hover()

If true, hovering over a tab while dragging something will switch to that tab. Does not have effect when hovering another tab to rearrange. The delay for when this happens is dictated by hover_switch_wait_msec.

---

AlignmentMode tab_alignment = 0 

- void set_tab_alignment(value: AlignmentMode)
- AlignmentMode get_tab_alignment()

The horizontal alignment of the tabs.

---

CloseButtonDisplayPolicy tab_close_display_policy = 0 

- void set_tab_close_display_policy(value: CloseButtonDisplayPolicy)
- CloseButtonDisplayPolicy get_tab_close_display_policy()

When the close button will appear on the tabs.

---

int tab_count = 0 

- void set_tab_count(value: int)
- int get_tab_count()

The number of tabs currently in the bar.

---

bool tab_{index}/disabled = false 

If true, the tab at index is disabled.

Note: index is a value in the 0 .. tab_count - 1 range.

---

Texture2D tab_{index}/icon 

If true, the tab at index is hidden.

Note: index is a value in the 0 .. tab_count - 1 range.

---

String tab_{index}/title = "" 

The title text of the tab at index.

Note: index is a value in the 0 .. tab_count - 1 range.

---

String tab_{index}/tooltip = "" 

The tooltip text of the tab at index.

Note: index is a value in the 0 .. tab_count - 1 range.

---

int tabs_rearrange_group = -1 

- void set_tabs_rearrange_group(value: int)
- int get_tabs_rearrange_group()

TabBars with the same rearrange group ID will allow dragging the tabs between them. Enable drag with drag_to_rearrange_enabled.

Setting this to -1 will disable rearranging between TabBars.

---

## Method Descriptions

void add_tab(title: String = "", icon: Texture2D = null) 

Adds a new tab.

---

void clear_tabs() 

Clears all tabs.

---

void ensure_tab_visible(idx: int) 

Moves the scroll view to make the tab visible.

---

bool get_offset_buttons_visible() const 

Returns true if the offset buttons (the ones that appear when there's not enough space for all tabs) are visible.

---

int get_previous_tab() const 

Returns the previously active tab index.

---

Texture2D get_tab_button_icon(tab_idx: int) const 

Returns the icon for the right button of the tab at index tab_idx or null if the right button has no icon.

---

Texture2D get_tab_icon(tab_idx: int) const 

Returns the icon for the tab at index tab_idx or null if the tab has no icon.

---

int get_tab_icon_max_width(tab_idx: int) const 

Returns the maximum allowed width of the icon for the tab at index tab_idx.

---

int get_tab_idx_at_point(point: Vector2) const 

Returns the index of the tab at local coordinates point. Returns -1 if the point is outside the control boundaries or if there's no tab at the queried position.

---

String get_tab_language(tab_idx: int) const 

Returns tab title language code.

---

Variant get_tab_metadata(tab_idx: int) const 

Returns the metadata value set to the tab at index tab_idx using set_tab_metadata(). If no metadata was previously set, returns null by default.

---

int get_tab_offset() const 

Returns the number of hidden tabs offsetted to the left.

---

Rect2 get_tab_rect(tab_idx: int) const 

Returns tab Rect2 with local position and size.

---

TextDirection get_tab_text_direction(tab_idx: int) const 

Returns tab title text base writing direction.

---

String get_tab_title(tab_idx: int) const 

Returns the title of the tab at index tab_idx.

---

String get_tab_tooltip(tab_idx: int) const 

Returns the tooltip text of the tab at index tab_idx.

---

bool is_tab_disabled(tab_idx: int) const 

Returns true if the tab at index tab_idx is disabled.

---

bool is_tab_hidden(tab_idx: int) const 

Returns true if the tab at index tab_idx is hidden.

---

void move_tab(from: int, to: int) 

Moves a tab from from to to.

---

void remove_tab(tab_idx: int) 

Removes the tab at index tab_idx.

---

bool select_next_available() 

Selects the first available tab with greater index than the currently selected. Returns true if tab selection changed.

---

bool select_previous_available() 

Selects the first available tab with lower index than the currently selected. Returns true if tab selection changed.

---

void set_tab_button_icon(tab_idx: int, icon: Texture2D) 

Sets an icon for the button of the tab at index tab_idx (located to the right, before the close button), making it visible and clickable (See tab_button_pressed). Giving it a null value will hide the button.

---

void set_tab_disabled(tab_idx: int, disabled: bool) 

If disabled is true, disables the tab at index tab_idx, making it non-interactable.

---

void set_tab_hidden(tab_idx: int, hidden: bool) 

If hidden is true, hides the tab at index tab_idx, making it disappear from the tab area.

---

void set_tab_icon(tab_idx: int, icon: Texture2D) 

Sets an icon for the tab at index tab_idx.

---

void set_tab_icon_max_width(tab_idx: int, width: int) 

Sets the maximum allowed width of the icon for the tab at index tab_idx. This limit is applied on top of the default size of the icon and on top of icon_max_width. The height is adjusted according to the icon's ratio.

---

void set_tab_language(tab_idx: int, language: String) 

Sets the language code of the title for the tab at index tab_idx to language. This is used for line-breaking and text shaping algorithms. If language is empty, the current locale is used.

---

void set_tab_metadata(tab_idx: int, metadata: Variant) 

Sets the metadata value for the tab at index tab_idx, which can be retrieved later using get_tab_metadata().

---

void set_tab_text_direction(tab_idx: int, direction: TextDirection) 

Sets tab title base writing direction.

---

void set_tab_title(tab_idx: int, title: String) 

Sets a title for the tab at index tab_idx.

---

void set_tab_tooltip(tab_idx: int, tooltip: String) 

Sets a tooltip for tab at index tab_idx.

Note: By default, if the tooltip is empty and the tab text is truncated (not all characters fit into the tab), the title will be displayed as a tooltip. To hide the tooltip, assign " " as the tooltip text.

---

## Theme Property Descriptions

Color drop_mark_color = Color(1, 1, 1, 1) 

Modulation color for the drop_mark icon.

---

Color font_disabled_color = Color(0.875, 0.875, 0.875, 0.5) 

Font color of disabled tabs.

---

Color font_hovered_color = Color(0.95, 0.95, 0.95, 1) 

Font color of the currently hovered tab. Does not apply to the selected tab.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the tab name.

---

Color font_selected_color = Color(0.95, 0.95, 0.95, 1) 

Font color of the currently selected tab.

---

Color font_unselected_color = Color(0.7, 0.7, 0.7, 1) 

Font color of the other, unselected tabs.

---

Color icon_disabled_color = Color(1, 1, 1, 1) 

Icon color of disabled tabs.

---

Color icon_hovered_color = Color(1, 1, 1, 1) 

Icon color of the currently hovered tab. Does not apply to the selected tab.

---

Color icon_selected_color = Color(1, 1, 1, 1) 

Icon color of the currently selected tab.

---

Color icon_unselected_color = Color(1, 1, 1, 1) 

Icon color of the other, unselected tabs.

---

int h_separation = 4 

The horizontal separation between the elements inside tabs.

---

int hover_switch_wait_msec = 500 

During a drag-and-drop, this is how many milliseconds to wait before switching the tab.

---

int icon_max_width = 0 

The maximum allowed width of the tab's icon. This limit is applied on top of the default size of the icon, but before the value set with set_tab_icon_max_width(). The height is adjusted according to the icon's ratio.

---

int outline_size = 0 

The size of the tab text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int tab_separation = 0 

The space between tabs in the tab bar.

---

Font font 

The font used to draw tab names.

---

int font_size 

Font size of the tab names.

---

Texture2D close 

The icon for the close button (see tab_close_display_policy).

---

Texture2D decrement 

Icon for the left arrow button that appears when there are too many tabs to fit in the container width. When the button is disabled (i.e. the first tab is visible), it appears semi-transparent.

---

Texture2D decrement_highlight 

Icon for the left arrow button that appears when there are too many tabs to fit in the container width. Used when the button is being hovered with the cursor.

---

Texture2D drop_mark 

Icon shown to indicate where a dragged tab will be dropped (see drag_to_rearrange_enabled).

---

Texture2D increment 

Icon for the right arrow button that appears when there are too many tabs to fit in the container width. When the button is disabled (i.e. the last tab is visible) it appears semi-transparent.

---

Texture2D increment_highlight 

Icon for the right arrow button that appears when there are too many tabs to fit in the container width. Used when the button is being hovered with the cursor.

---

StyleBox button_highlight 

Background of the tab and close buttons when they're being hovered with the cursor.

---

StyleBox button_pressed 

Background of the tab and close buttons when it's being pressed.

---

StyleBox tab_disabled 

The style of disabled tabs.

---

StyleBox tab_focus 

StyleBox used when the TabBar is focused. The tab_focus StyleBox is displayed over the base StyleBox of the selected tab, so a partially transparent StyleBox should be used to ensure the base StyleBox remains visible. A StyleBox that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a StyleBoxEmpty resource. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.

---

StyleBox tab_hovered 

The style of the currently hovered tab. Does not apply to the selected tab.

Note: This style will be drawn with the same width as tab_unselected at minimum.

---

StyleBox tab_selected 

The style of the currently selected tab.

---

StyleBox tab_unselected 

The style of the other, unselected tabs.
# TabContainer

Inherits: Container < Control < CanvasItem < Node < Object

A container that creates a tab for each child control, displaying only the active tab's control.

## Description

Arranges child controls into a tabbed view, creating a tab for each one. The active tab's corresponding control is made visible, while all other child controls are hidden. Ignores non-control children.

Note: The drawing of the clickable tabs is handled by this node; TabBar is not needed.

## Tutorials

- Using Containers

## Properties

bool | all_tabs_in_front |
bool | clip_tabs | true
int | current_tab | -1
bool | deselect_enabled | false
bool | drag_to_rearrange_enabled | false
bool | switch_on_drag_hover | true
AlignmentMode | tab_alignment | 0
FocusMode | tab_focus_mode | 2
bool | tab_{index}/disabled | false
bool | tab_{index}/hidden | false
Texture2D | tab_{index}/icon |
String | tab_{index}/title | ""
TabPosition | tabs_position | 0
int | tabs_rearrange_group | -1
bool | tabs_visible | true
bool | use_hidden_tabs_for_min_size | false

## Methods

Control | get_current_tab_control() const
Popup | get_popup() const
int | get_previous_tab() const
TabBar | get_tab_bar() const
Texture2D | get_tab_button_icon(tab_idx: int) const
Control | get_tab_control(tab_idx: int) const
int | get_tab_count() const
Texture2D | get_tab_icon(tab_idx: int) const
int | get_tab_icon_max_width(tab_idx: int) const
int | get_tab_idx_at_point(point: Vector2) const
int | get_tab_idx_from_control(control: Control) const
Variant | get_tab_metadata(tab_idx: int) const
String | get_tab_title(tab_idx: int) const
String | get_tab_tooltip(tab_idx: int) const
bool | is_tab_disabled(tab_idx: int) const
bool | is_tab_hidden(tab_idx: int) const
bool | select_next_available()
bool | select_previous_available()
void | set_popup(popup: Node)
void | set_tab_button_icon(tab_idx: int, icon: Texture2D)
void | set_tab_disabled(tab_idx: int, disabled: bool)
void | set_tab_hidden(tab_idx: int, hidden: bool)
void | set_tab_icon(tab_idx: int, icon: Texture2D)
void | set_tab_icon_max_width(tab_idx: int, width: int)
void | set_tab_metadata(tab_idx: int, metadata: Variant)
void | set_tab_title(tab_idx: int, title: String)
void | set_tab_tooltip(tab_idx: int, tooltip: String)

## Theme Properties

Color | drop_mark_color | Color(1, 1, 1, 1)
Color | font_disabled_color | Color(0.875, 0.875, 0.875, 0.5)
Color | font_hovered_color | Color(0.95, 0.95, 0.95, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_selected_color | Color(0.95, 0.95, 0.95, 1)
Color | font_unselected_color | Color(0.7, 0.7, 0.7, 1)
Color | icon_disabled_color | Color(1, 1, 1, 1)
Color | icon_hovered_color | Color(1, 1, 1, 1)
Color | icon_selected_color | Color(1, 1, 1, 1)
Color | icon_unselected_color | Color(1, 1, 1, 1)
int | icon_max_width | 0
int | icon_separation | 4
int | outline_size | 0
int | side_margin | 8
int | tab_separation | 0
Font | font |
int | font_size |
Texture2D | decrement |
Texture2D | decrement_highlight |
Texture2D | drop_mark |
Texture2D | increment |
Texture2D | increment_highlight |
Texture2D | menu |
Texture2D | menu_highlight |
StyleBox | panel |
StyleBox | tab_disabled |
StyleBox | tab_focus |
StyleBox | tab_hovered |
StyleBox | tab_selected |
StyleBox | tab_unselected |
StyleBox | tabbar_background |

---

## Signals

active_tab_rearranged(idx_to: int) 

Emitted when the active tab is rearranged via mouse drag. See drag_to_rearrange_enabled.

---

pre_popup_pressed() 

Emitted when the TabContainer's Popup button is clicked. See set_popup() for details.

---

tab_button_pressed(tab: int) 

Emitted when the user clicks on the button icon on this tab.

---

tab_changed(tab: int) 

Emitted when switching to another tab.

---

tab_clicked(tab: int) 

Emitted when a tab is clicked, even if it is the current tab.

---

tab_hovered(tab: int) 

Emitted when a tab is hovered by the mouse.

---

tab_selected(tab: int) 

Emitted when a tab is selected via click, directional input, or script, even if it is the current tab.

---

## Enumerations

enum TabPosition
TabPosition POSITION_TOP = 0

Places the tab bar at the top.

TabPosition POSITION_BOTTOM = 1

Places the tab bar at the bottom. The tab bar's StyleBox will be flipped vertically.

TabPosition POSITION_MAX = 2

Represents the size of the TabPosition enum.

---

## Property Descriptions

bool all_tabs_in_front 

- void set_all_tabs_in_front(value: bool)
- bool is_all_tabs_in_front()

Deprecated: Due to internal changes this doesn't do anything anymore, as they're always in front.

This doesn't do anything.

---

bool clip_tabs = true 

- void set_clip_tabs(value: bool)
- bool get_clip_tabs()

If true, tabs overflowing this node's width will be hidden, displaying two navigation buttons instead. Otherwise, this node's minimum size is updated so that all tabs are visible.

---

int current_tab = -1 

- void set_current_tab(value: int)
- int get_current_tab()

The current tab index. When set, this index's Control node's visible property is set to true and all others are set to false.

A value of -1 means that no tab is selected.

---

bool deselect_enabled = false 

- void set_deselect_enabled(value: bool)
- bool get_deselect_enabled()

If true, all tabs can be deselected so that no tab is selected. Click on the current_tab to deselect it.

Only the tab header will be shown if no tabs are selected.

---

bool drag_to_rearrange_enabled = false 

- void set_drag_to_rearrange_enabled(value: bool)
- bool get_drag_to_rearrange_enabled()

If true, tabs can be rearranged with mouse drag.

---

bool switch_on_drag_hover = true 

- void set_switch_on_drag_hover(value: bool)
- bool get_switch_on_drag_hover()

If true, hovering over a tab while dragging something will switch to that tab. Does not have effect when hovering another tab to rearrange.

---

AlignmentMode tab_alignment = 0 

- void set_tab_alignment(value: AlignmentMode)
- AlignmentMode get_tab_alignment()

The position at which tabs will be placed.

---

FocusMode tab_focus_mode = 2 

- void set_tab_focus_mode(value: FocusMode)
- FocusMode get_tab_focus_mode()

The focus access mode for the internal TabBar node.

---

bool tab_{index}/disabled = false 

If true, the tab at index is disabled.

Note: index is a value in the 0 .. get_tab_count() - 1 range.

---

bool tab_{index}/hidden = false 

If true, the tab at index is hidden.

Note: index is a value in the 0 .. get_tab_count() - 1 range.

---

Texture2D tab_{index}/icon 

The title text of the tab at index.

Note: index is a value in the 0 .. get_tab_count() - 1 range.

---

String tab_{index}/title = "" 

The tooltip text of the tab at index.

Note: index is a value in the 0 .. get_tab_count() - 1 range.

---

TabPosition tabs_position = 0 

- void set_tabs_position(value: TabPosition)
- TabPosition get_tabs_position()

The horizontal alignment of the tabs.

---

int tabs_rearrange_group = -1 

- void set_tabs_rearrange_group(value: int)
- int get_tabs_rearrange_group()

TabContainers with the same rearrange group ID will allow dragging the tabs between them. Enable drag with drag_to_rearrange_enabled.

Setting this to -1 will disable rearranging between TabContainers.

---

bool tabs_visible = true 

- void set_tabs_visible(value: bool)
- bool are_tabs_visible()

If true, tabs are visible. If false, tabs' content and titles are hidden.

---

bool use_hidden_tabs_for_min_size = false 

- void set_use_hidden_tabs_for_min_size(value: bool)
- bool get_use_hidden_tabs_for_min_size()

If true, child Control nodes that are hidden have their minimum size take into account in the total, instead of only the currently visible one.

---

## Method Descriptions

Control get_current_tab_control() const 

Returns the child Control node located at the active tab index.

---

Popup get_popup() const 

Returns the Popup node instance if one has been set already with set_popup().

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their Window.visible property.

---

int get_previous_tab() const 

Returns the previously active tab index.

---

TabBar get_tab_bar() const 

Returns the TabBar contained in this container.

Warning: This is a required internal node, removing and freeing it or editing its tabs may cause a crash. If you wish to edit the tabs, use the methods provided in TabContainer.

---

Texture2D get_tab_button_icon(tab_idx: int) const 

Returns the button icon from the tab at index tab_idx.

---

Control get_tab_control(tab_idx: int) const 

Returns the Control node from the tab at index tab_idx.

---

int get_tab_count() const 

Returns the number of tabs.

---

Texture2D get_tab_icon(tab_idx: int) const 

Returns the Texture2D for the tab at index tab_idx or null if the tab has no Texture2D.

---

int get_tab_icon_max_width(tab_idx: int) const 

Returns the maximum allowed width of the icon for the tab at index tab_idx.

---

int get_tab_idx_at_point(point: Vector2) const 

Returns the index of the tab at local coordinates point. Returns -1 if the point is outside the control boundaries or if there's no tab at the queried position.

---

int get_tab_idx_from_control(control: Control) const 

Returns the index of the tab tied to the given control. The control must be a child of the TabContainer.

---

Variant get_tab_metadata(tab_idx: int) const 

Returns the metadata value set to the tab at index tab_idx using set_tab_metadata(). If no metadata was previously set, returns null by default.

---

String get_tab_title(tab_idx: int) const 

Returns the title of the tab at index tab_idx. Tab titles default to the name of the indexed child node, but this can be overridden with set_tab_title().

---

String get_tab_tooltip(tab_idx: int) const 

Returns the tooltip text of the tab at index tab_idx.

---

bool is_tab_disabled(tab_idx: int) const 

Returns true if the tab at index tab_idx is disabled.

---

bool is_tab_hidden(tab_idx: int) const 

Returns true if the tab at index tab_idx is hidden.

---

bool select_next_available() 

Selects the first available tab with greater index than the currently selected. Returns true if tab selection changed.

---

bool select_previous_available() 

Selects the first available tab with lower index than the currently selected. Returns true if tab selection changed.

---

void set_popup(popup: Node) 

If set on a Popup node instance, a popup menu icon appears in the top-right corner of the TabContainer (setting it to null will make it go away). Clicking it will expand the Popup node.

---

void set_tab_button_icon(tab_idx: int, icon: Texture2D) 

Sets the button icon from the tab at index tab_idx.

---

void set_tab_disabled(tab_idx: int, disabled: bool) 

If disabled is true, disables the tab at index tab_idx, making it non-interactable.

---

void set_tab_hidden(tab_idx: int, hidden: bool) 

If hidden is true, hides the tab at index tab_idx, making it disappear from the tab area.

---

void set_tab_icon(tab_idx: int, icon: Texture2D) 

Sets an icon for the tab at index tab_idx.

---

void set_tab_icon_max_width(tab_idx: int, width: int) 

Sets the maximum allowed width of the icon for the tab at index tab_idx. This limit is applied on top of the default size of the icon and on top of icon_max_width. The height is adjusted according to the icon's ratio.

---

void set_tab_metadata(tab_idx: int, metadata: Variant) 

Sets the metadata value for the tab at index tab_idx, which can be retrieved later using get_tab_metadata().

---

void set_tab_title(tab_idx: int, title: String) 

Sets a custom title for the tab at index tab_idx (tab titles default to the name of the indexed child node). Set it back to the child's name to make the tab default to it again.

---

void set_tab_tooltip(tab_idx: int, tooltip: String) 

Sets a custom tooltip text for tab at index tab_idx.

Note: By default, if the tooltip is empty and the tab text is truncated (not all characters fit into the tab), the title will be displayed as a tooltip. To hide the tooltip, assign " " as the tooltip text.

---

## Theme Property Descriptions

Color drop_mark_color = Color(1, 1, 1, 1) 

Modulation color for the drop_mark icon.

---

Color font_disabled_color = Color(0.875, 0.875, 0.875, 0.5) 

Font color of disabled tabs.

---

Color font_hovered_color = Color(0.95, 0.95, 0.95, 1) 

Font color of the currently hovered tab. Does not apply to the selected tab.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the tab name.

---

Color font_selected_color = Color(0.95, 0.95, 0.95, 1) 

Font color of the currently selected tab.

---

Color font_unselected_color = Color(0.7, 0.7, 0.7, 1) 

Font color of the other, unselected tabs.

---

Color icon_disabled_color = Color(1, 1, 1, 1) 

Icon color of disabled tabs.

---

Color icon_hovered_color = Color(1, 1, 1, 1) 

Icon color of the currently hovered tab. Does not apply to the selected tab.

---

Color icon_selected_color = Color(1, 1, 1, 1) 

Icon color of the currently selected tab.

---

Color icon_unselected_color = Color(1, 1, 1, 1) 

Icon color of the other, unselected tabs.

---

int icon_max_width = 0 

The maximum allowed width of the tab's icon. This limit is applied on top of the default size of the icon, but before the value set with TabBar.set_tab_icon_max_width(). The height is adjusted according to the icon's ratio.

---

int icon_separation = 4 

Space between tab's name and its icon.

---

int outline_size = 0 

The size of the tab text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int side_margin = 8 

The space at the left or right edges of the tab bar, accordingly with the current tab_alignment.

The margin is ignored with TabBar.ALIGNMENT_RIGHT if the tabs are clipped (see clip_tabs) or a popup has been set (see set_popup()). The margin is always ignored with TabBar.ALIGNMENT_CENTER.

---

int tab_separation = 0 

The space between tabs in the tab bar.

---

Font font 

The font used to draw tab names.

---

int font_size 

Font size of the tab names.

---

Texture2D decrement 

Icon for the left arrow button that appears when there are too many tabs to fit in the container width. When the button is disabled (i.e. the first tab is visible), it appears semi-transparent.

---

Texture2D decrement_highlight 

Icon for the left arrow button that appears when there are too many tabs to fit in the container width. Used when the button is being hovered with the cursor.

---

Texture2D drop_mark 

Icon shown to indicate where a dragged tab will be dropped (see drag_to_rearrange_enabled).

---

Texture2D increment 

Icon for the right arrow button that appears when there are too many tabs to fit in the container width. When the button is disabled (i.e. the last tab is visible) it appears semi-transparent.

---

Texture2D increment_highlight 

Icon for the right arrow button that appears when there are too many tabs to fit in the container width. Used when the button is being hovered with the cursor.

---

Texture2D menu 

The icon for the menu button (see set_popup()).

---

Texture2D menu_highlight 

The icon for the menu button (see set_popup()) when it's being hovered with the cursor.

---

StyleBox panel 

The style for the background fill.

---

StyleBox tab_disabled 

The style of disabled tabs.

---

StyleBox tab_focus 

StyleBox used when the TabBar is focused. The tab_focus StyleBox is displayed over the base StyleBox of the selected tab, so a partially transparent StyleBox should be used to ensure the base StyleBox remains visible. A StyleBox that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a StyleBoxEmpty resource. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.

---

StyleBox tab_hovered 

The style of the currently hovered tab.

Note: This style will be drawn with the same width as tab_unselected at minimum.

---

StyleBox tab_selected 

The style of the currently selected tab.

---

StyleBox tab_unselected 

The style of the other, unselected tabs.

---

StyleBox tabbar_background 

The style for the background fill of the TabBar area.
# TextEdit

Inherits: Control < CanvasItem < Node < Object

Inherited By: CodeEdit

A multiline text editor.

## Description

A multiline text editor. It also has limited facilities for editing code, such as syntax highlighting support. For more advanced facilities for editing code, see CodeEdit.

While entering text, it is possible to insert special characters using Unicode, OEM or Windows alt codes:

- To enter Unicode codepoints, hold Alt and type the codepoint on the numpad. For example, to enter the character á (U+00E1), hold Alt and type +E1 on the numpad (the leading zeroes can be omitted).
- To enter OEM codepoints, hold Alt and type the code on the numpad. For example, to enter the character á (OEM 160), hold Alt and type 160 on the numpad.
- To enter Windows codepoints, hold Alt and type the code on the numpad. For example, to enter the character á (Windows 0225), hold Alt and type 0, 2, 2, 5 on the numpad. The leading zero here must not be omitted, as this is how Windows codepoints are distinguished from OEM codepoints.

Note: Most viewport, caret, and edit methods contain a caret_index argument for caret_multiple support. The argument should be one of the following: -1 for all carets, 0 for the main caret, or greater than 0 for secondary carets in the order they were created.

Note: When holding down Alt, the vertical scroll wheel will scroll 5 times as fast as it would normally do. This also works in the Godot script editor.

## Properties

AutowrapMode | autowrap_mode | 3
bool | backspace_deletes_composite_character_enabled | false
bool | caret_blink | false
float | caret_blink_interval | 0.65
bool | caret_draw_when_editable_disabled | false
bool | caret_mid_grapheme | false
bool | caret_move_on_right_click | true
bool | caret_multiple | true
CaretType | caret_type | 0
bool | context_menu_enabled | true
String | custom_word_separators | ""
bool | deselect_on_focus_loss_enabled | true
bool | drag_and_drop_selection_enabled | true
bool | draw_control_chars | false
bool | draw_spaces | false
bool | draw_tabs | false
bool | editable | true
bool | emoji_menu_enabled | true
bool | empty_selection_clipboard_enabled | true
FocusMode | focus_mode | 2 (overrides Control)
bool | highlight_all_occurrences | false
bool | highlight_current_line | false
bool | indent_wrapped_lines | false
String | language | ""
bool | middle_mouse_paste_enabled | true
bool | minimap_draw | false
int | minimap_width | 80
CursorShape | mouse_default_cursor_shape | 1 (overrides Control)
String | placeholder_text | ""
bool | scroll_fit_content_height | false
bool | scroll_fit_content_width | false
int | scroll_horizontal | 0
bool | scroll_past_end_of_file | false
bool | scroll_smooth | false
float | scroll_v_scroll_speed | 80.0
float | scroll_vertical | 0.0
bool | selecting_enabled | true
bool | shortcut_keys_enabled | true
StructuredTextParser | structured_text_bidi_override | 0
Array | structured_text_bidi_override_options | []
SyntaxHighlighter | syntax_highlighter |
bool | tab_input_mode | true
String | text | ""
TextDirection | text_direction | 0
bool | use_custom_word_separators | false
bool | use_default_word_separators | true
bool | virtual_keyboard_enabled | true
bool | virtual_keyboard_show_on_focus | true
LineWrappingMode | wrap_mode | 0

## Methods

void | _backspace(caret_index: int) virtual
void | _copy(caret_index: int) virtual
void | _cut(caret_index: int) virtual
void | _handle_unicode_input(unicode_char: int, caret_index: int) virtual
void | _paste(caret_index: int) virtual
void | _paste_primary_clipboard(caret_index: int) virtual
int | add_caret(line: int, column: int)
void | add_caret_at_carets(below: bool)
void | add_gutter(at: int = -1)
void | add_selection_for_next_occurrence()
void | adjust_carets_after_edit(caret: int, from_line: int, from_col: int, to_line: int, to_col: int)
void | adjust_viewport_to_caret(caret_index: int = 0)
void | apply_ime()
void | backspace(caret_index: int = -1)
void | begin_complex_operation()
void | begin_multicaret_edit()
void | cancel_ime()
void | center_viewport_to_caret(caret_index: int = 0)
void | clear()
void | clear_undo_history()
void | collapse_carets(from_line: int, from_column: int, to_line: int, to_column: int, inclusive: bool = false)
void | copy(caret_index: int = -1)
void | cut(caret_index: int = -1)
void | delete_selection(caret_index: int = -1)
void | deselect(caret_index: int = -1)
void | end_action()
void | end_complex_operation()
void | end_multicaret_edit()
int | get_caret_column(caret_index: int = 0) const
int | get_caret_count() const
Vector2 | get_caret_draw_pos(caret_index: int = 0) const
PackedInt32Array | get_caret_index_edit_order()
int | get_caret_line(caret_index: int = 0) const
int | get_caret_wrap_index(caret_index: int = 0) const
int | get_first_non_whitespace_column(line: int) const
int | get_first_visible_line() const
int | get_gutter_count() const
String | get_gutter_name(gutter: int) const
GutterType | get_gutter_type(gutter: int) const
int | get_gutter_width(gutter: int) const
HScrollBar | get_h_scroll_bar() const
int | get_indent_level(line: int) const
int | get_last_full_visible_line() const
int | get_last_full_visible_line_wrap_index() const
int | get_last_unhidden_line() const
String | get_line(line: int) const
Color | get_line_background_color(line: int) const
Vector2i | get_line_column_at_pos(position: Vector2i, clamp_line: bool = true, clamp_column: bool = true) const
int | get_line_count() const
Texture2D | get_line_gutter_icon(line: int, gutter: int) const
Color | get_line_gutter_item_color(line: int, gutter: int) const
Variant | get_line_gutter_metadata(line: int, gutter: int) const
String | get_line_gutter_text(line: int, gutter: int) const
int | get_line_height() const
Array[Vector2i] | get_line_ranges_from_carets(only_selections: bool = false, merge_adjacent: bool = true) const
int | get_line_width(line: int, wrap_index: int = -1) const
String | get_line_with_ime(line: int) const
int | get_line_wrap_count(line: int) const
int | get_line_wrap_index_at_column(line: int, column: int) const
PackedStringArray | get_line_wrapped_text(line: int) const
Vector2 | get_local_mouse_pos() const
PopupMenu | get_menu() const
int | get_minimap_line_at_pos(position: Vector2i) const
int | get_minimap_visible_lines() const
int | get_next_composite_character_column(line: int, column: int) const
Vector2i | get_next_visible_line_index_offset_from(line: int, wrap_index: int, visible_amount: int) const
int | get_next_visible_line_offset_from(line: int, visible_amount: int) const
Vector2i | get_pos_at_line_column(line: int, column: int) const
int | get_previous_composite_character_column(line: int, column: int) const
Rect2i | get_rect_at_line_column(line: int, column: int) const
int | get_saved_version() const
float | get_scroll_pos_for_line(line: int, wrap_index: int = 0) const
String | get_selected_text(caret_index: int = -1)
int | get_selection_at_line_column(line: int, column: int, include_edges: bool = true, only_selections: bool = true) const
int | get_selection_column(caret_index: int = 0) const
int | get_selection_from_column(caret_index: int = 0) const
int | get_selection_from_line(caret_index: int = 0) const
int | get_selection_line(caret_index: int = 0) const
SelectionMode | get_selection_mode() const
int | get_selection_origin_column(caret_index: int = 0) const
int | get_selection_origin_line(caret_index: int = 0) const
int | get_selection_to_column(caret_index: int = 0) const
int | get_selection_to_line(caret_index: int = 0) const
PackedInt32Array | get_sorted_carets(include_ignored_carets: bool = false) const
int | get_tab_size() const
int | get_total_gutter_width() const
int | get_total_visible_line_count() const
VScrollBar | get_v_scroll_bar() const
int | get_version() const
int | get_visible_line_count() const
int | get_visible_line_count_in_range(from_line: int, to_line: int) const
String | get_word_at_pos(position: Vector2) const
String | get_word_under_caret(caret_index: int = -1) const
bool | has_ime_text() const
bool | has_redo() const
bool | has_selection(caret_index: int = -1) const
bool | has_undo() const
void | insert_line_at(line: int, text: String)
void | insert_text(text: String, line: int, column: int, before_selection_begin: bool = true, before_selection_end: bool = false)
void | insert_text_at_caret(text: String, caret_index: int = -1)
bool | is_caret_after_selection_origin(caret_index: int = 0) const
bool | is_caret_visible(caret_index: int = 0) const
bool | is_dragging_cursor() const
bool | is_gutter_clickable(gutter: int) const
bool | is_gutter_drawn(gutter: int) const
bool | is_gutter_overwritable(gutter: int) const
bool | is_in_mulitcaret_edit() const
bool | is_line_gutter_clickable(line: int, gutter: int) const
bool | is_line_in_viewport(line: int) const
bool | is_line_wrapped(line: int) const
bool | is_menu_visible() const
bool | is_mouse_over_selection(edges: bool, caret_index: int = -1) const
bool | is_overtype_mode_enabled() const
void | menu_option(option: int)
void | merge_gutters(from_line: int, to_line: int)
void | merge_overlapping_carets()
bool | multicaret_edit_ignore_caret(caret_index: int) const
void | paste(caret_index: int = -1)
void | paste_primary_clipboard(caret_index: int = -1)
void | redo()
void | remove_caret(caret: int)
void | remove_gutter(gutter: int)
void | remove_line_at(line: int, move_carets_down: bool = true)
void | remove_secondary_carets()
void | remove_text(from_line: int, from_column: int, to_line: int, to_column: int)
Vector2i | search(text: String, flags: int, from_line: int, from_column: int) const
void | select(origin_line: int, origin_column: int, caret_line: int, caret_column: int, caret_index: int = 0)
void | select_all()
void | select_word_under_caret(caret_index: int = -1)
void | set_caret_column(column: int, adjust_viewport: bool = true, caret_index: int = 0)
void | set_caret_line(line: int, adjust_viewport: bool = true, can_be_hidden: bool = true, wrap_index: int = 0, caret_index: int = 0)
void | set_gutter_clickable(gutter: int, clickable: bool)
void | set_gutter_custom_draw(column: int, draw_callback: Callable)
void | set_gutter_draw(gutter: int, draw: bool)
void | set_gutter_name(gutter: int, name: String)
void | set_gutter_overwritable(gutter: int, overwritable: bool)
void | set_gutter_type(gutter: int, type: GutterType)
void | set_gutter_width(gutter: int, width: int)
void | set_line(line: int, new_text: String)
void | set_line_as_center_visible(line: int, wrap_index: int = 0)
void | set_line_as_first_visible(line: int, wrap_index: int = 0)
void | set_line_as_last_visible(line: int, wrap_index: int = 0)
void | set_line_background_color(line: int, color: Color)
void | set_line_gutter_clickable(line: int, gutter: int, clickable: bool)
void | set_line_gutter_icon(line: int, gutter: int, icon: Texture2D)
void | set_line_gutter_item_color(line: int, gutter: int, color: Color)
void | set_line_gutter_metadata(line: int, gutter: int, metadata: Variant)
void | set_line_gutter_text(line: int, gutter: int, text: String)
void | set_overtype_mode_enabled(enabled: bool)
void | set_search_flags(flags: int)
void | set_search_text(search_text: String)
void | set_selection_mode(mode: SelectionMode)
void | set_selection_origin_column(column: int, caret_index: int = 0)
void | set_selection_origin_line(line: int, can_be_hidden: bool = true, wrap_index: int = -1, caret_index: int = 0)
void | set_tab_size(size: int)
void | set_tooltip_request_func(callback: Callable)
void | skip_selection_for_next_occurrence()
void | start_action(action: EditAction)
void | swap_lines(from_line: int, to_line: int)
void | tag_saved_version()
void | undo()

## Theme Properties

Color | background_color | Color(0, 0, 0, 0)
Color | caret_background_color | Color(0, 0, 0, 1)
Color | caret_color | Color(0.875, 0.875, 0.875, 1)
Color | current_line_color | Color(0.25, 0.25, 0.26, 0.8)
Color | font_color | Color(0.875, 0.875, 0.875, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_placeholder_color | Color(0.875, 0.875, 0.875, 0.6)
Color | font_readonly_color | Color(0.875, 0.875, 0.875, 0.5)
Color | font_selected_color | Color(0, 0, 0, 0)
Color | search_result_border_color | Color(0.3, 0.3, 0.3, 0.4)
Color | search_result_color | Color(0.3, 0.3, 0.3, 1)
Color | selection_color | Color(0.5, 0.5, 0.5, 1)
Color | word_highlighted_color | Color(0.5, 0.5, 0.5, 0.25)
int | caret_width | 1
int | line_spacing | 4
int | outline_size | 0
int | wrap_offset | 10
Font | font |
int | font_size |
Texture2D | space |
Texture2D | tab |
StyleBox | focus |
StyleBox | normal |
StyleBox | read_only |

---

## Signals

caret_changed() 

Emitted when any caret changes position.

---

gutter_added() 

Emitted when a gutter is added.

---

gutter_clicked(line: int, gutter: int) 

Emitted when a gutter is clicked.

---

gutter_removed() 

Emitted when a gutter is removed.

---

lines_edited_from(from_line: int, to_line: int) 

Emitted immediately when the text changes.

When text is added from_line will be less than to_line. On a remove to_line will be less than from_line.

---

text_changed() 

Emitted when the text changes.

---

text_set() 

Emitted when clear() is called or text is set.

---

## Enumerations

enum MenuItems
MenuItems MENU_CUT = 0

Cuts (copies and clears) the selected text.

MenuItems MENU_COPY = 1

Copies the selected text.

MenuItems MENU_PASTE = 2

Pastes the clipboard text over the selected text (or at the cursor's position).

MenuItems MENU_CLEAR = 3

Erases the whole TextEdit text.

MenuItems MENU_SELECT_ALL = 4

Selects the whole TextEdit text.

MenuItems MENU_UNDO = 5

Undoes the previous action.

MenuItems MENU_REDO = 6

Redoes the previous action.

MenuItems MENU_SUBMENU_TEXT_DIR = 7

ID of "Text Writing Direction" submenu.

MenuItems MENU_DIR_INHERITED = 8

Sets text direction to inherited.

MenuItems MENU_DIR_AUTO = 9

Sets text direction to automatic.

MenuItems MENU_DIR_LTR = 10

Sets text direction to left-to-right.

MenuItems MENU_DIR_RTL = 11

Sets text direction to right-to-left.

MenuItems MENU_DISPLAY_UCC = 12

Toggles control character display.

MenuItems MENU_SUBMENU_INSERT_UCC = 13

ID of "Insert Control Character" submenu.

MenuItems MENU_INSERT_LRM = 14

Inserts left-to-right mark (LRM) character.

MenuItems MENU_INSERT_RLM = 15

Inserts right-to-left mark (RLM) character.

MenuItems MENU_INSERT_LRE = 16

Inserts start of left-to-right embedding (LRE) character.

MenuItems MENU_INSERT_RLE = 17

Inserts start of right-to-left embedding (RLE) character.

MenuItems MENU_INSERT_LRO = 18

Inserts start of left-to-right override (LRO) character.

MenuItems MENU_INSERT_RLO = 19

Inserts start of right-to-left override (RLO) character.

MenuItems MENU_INSERT_PDF = 20

Inserts pop direction formatting (PDF) character.

MenuItems MENU_INSERT_ALM = 21

Inserts Arabic letter mark (ALM) character.

MenuItems MENU_INSERT_LRI = 22

Inserts left-to-right isolate (LRI) character.

MenuItems MENU_INSERT_RLI = 23

Inserts right-to-left isolate (RLI) character.

MenuItems MENU_INSERT_FSI = 24

Inserts first strong isolate (FSI) character.

MenuItems MENU_INSERT_PDI = 25

Inserts pop direction isolate (PDI) character.

MenuItems MENU_INSERT_ZWJ = 26

Inserts zero width joiner (ZWJ) character.

MenuItems MENU_INSERT_ZWNJ = 27

Inserts zero width non-joiner (ZWNJ) character.

MenuItems MENU_INSERT_WJ = 28

Inserts word joiner (WJ) character.

MenuItems MENU_INSERT_SHY = 29

Inserts soft hyphen (SHY) character.

MenuItems MENU_EMOJI_AND_SYMBOL = 30

Opens system emoji and symbol picker.

MenuItems MENU_MAX = 31

Represents the size of the MenuItems enum.

---

enum EditAction
EditAction ACTION_NONE = 0

No current action.

EditAction ACTION_TYPING = 1

A typing action.

EditAction ACTION_BACKSPACE = 2

A backwards delete action.

EditAction ACTION_DELETE = 3

A forward delete action.

---

enum SearchFlags
SearchFlags SEARCH_MATCH_CASE = 1

Match case when searching.

SearchFlags SEARCH_WHOLE_WORDS = 2

Match whole words when searching.

SearchFlags SEARCH_BACKWARDS = 4

Search from end to beginning.

---

enum CaretType
CaretType CARET_TYPE_LINE = 0

Vertical line caret.

CaretType CARET_TYPE_BLOCK = 1

Block caret.

---

enum SelectionMode
SelectionMode SELECTION_MODE_NONE = 0

Not selecting.

SelectionMode SELECTION_MODE_SHIFT = 1

Select as if shift is pressed.

SelectionMode SELECTION_MODE_POINTER = 2

Select single characters as if the user single clicked.

SelectionMode SELECTION_MODE_WORD = 3

Select whole words as if the user double clicked.

SelectionMode SELECTION_MODE_LINE = 4

Select whole lines as if the user triple clicked.

---

enum LineWrappingMode
LineWrappingMode LINE_WRAPPING_NONE = 0

Line wrapping is disabled.

LineWrappingMode LINE_WRAPPING_BOUNDARY = 1

Line wrapping occurs at the control boundary, beyond what would normally be visible.

---

enum GutterType
GutterType GUTTER_TYPE_STRING = 0

When a gutter is set to string using set_gutter_type(), it is used to contain text set via the set_line_gutter_text() method.

GutterType GUTTER_TYPE_ICON = 1

When a gutter is set to icon using set_gutter_type(), it is used to contain an icon set via the set_line_gutter_icon() method.

GutterType GUTTER_TYPE_CUSTOM = 2

When a gutter is set to custom using set_gutter_type(), it is used to contain custom visuals controlled by a callback method set via the set_gutter_custom_draw() method.

---

## Property Descriptions

AutowrapMode autowrap_mode = 3 

- void set_autowrap_mode(value: AutowrapMode)
- AutowrapMode get_autowrap_mode()

If wrap_mode is set to LINE_WRAPPING_BOUNDARY, sets text wrapping mode.

---

bool backspace_deletes_composite_character_enabled = false 

- void set_backspace_deletes_composite_character_enabled(value: bool)
- bool is_backspace_deletes_composite_character_enabled()

If true and caret_mid_grapheme is false, backspace deletes an entire composite character such as ❤️‍🩹, instead of deleting part of the composite character.

---

bool caret_blink = false 

- void set_caret_blink_enabled(value: bool)
- bool is_caret_blink_enabled()

If true, makes the caret blink.

---

float caret_blink_interval = 0.65 

- void set_caret_blink_interval(value: float)
- float get_caret_blink_interval()

The interval at which the caret blinks (in seconds).

---

bool caret_draw_when_editable_disabled = false 

- void set_draw_caret_when_editable_disabled(value: bool)
- bool is_drawing_caret_when_editable_disabled()

If true, caret will be visible when editable is disabled.

---

bool caret_mid_grapheme = false 

- void set_caret_mid_grapheme_enabled(value: bool)
- bool is_caret_mid_grapheme_enabled()

Allow moving caret, selecting and removing the individual composite character components.

Note: Backspace is always removing individual composite character components.

---

bool caret_move_on_right_click = true 

- void set_move_caret_on_right_click_enabled(value: bool)
- bool is_move_caret_on_right_click_enabled()

If true, a right-click moves the caret at the mouse position before displaying the context menu.

If false, the context menu ignores mouse location.

---

bool caret_multiple = true 

- void set_multiple_carets_enabled(value: bool)
- bool is_multiple_carets_enabled()

If true, multiple carets are allowed. Left-clicking with Alt adds a new caret. See add_caret() and get_caret_count().

---

CaretType caret_type = 0 

- void set_caret_type(value: CaretType)
- CaretType get_caret_type()

Set the type of caret to draw.

---

bool context_menu_enabled = true 

- void set_context_menu_enabled(value: bool)
- bool is_context_menu_enabled()

If true, a right-click displays the context menu.

---

String custom_word_separators = "" 

- void set_custom_word_separators(value: String)
- String get_custom_word_separators()

The characters to consider as word delimiters if use_custom_word_separators is true. The characters should be defined without separation, for example #_!.

---

bool deselect_on_focus_loss_enabled = true 

- void set_deselect_on_focus_loss_enabled(value: bool)
- bool is_deselect_on_focus_loss_enabled()

If true, the selected text will be deselected when focus is lost.

---

bool drag_and_drop_selection_enabled = true 

- void set_drag_and_drop_selection_enabled(value: bool)
- bool is_drag_and_drop_selection_enabled()

If true, allow drag and drop of selected text. Text can still be dropped from other sources.

---

bool draw_control_chars = false 

- void set_draw_control_chars(value: bool)
- bool get_draw_control_chars()

If true, control characters are displayed.

---

bool draw_spaces = false 

- void set_draw_spaces(value: bool)
- bool is_drawing_spaces()

If true, the "space" character will have a visible representation.

---

bool draw_tabs = false 

- void set_draw_tabs(value: bool)
- bool is_drawing_tabs()

If true, the "tab" character will have a visible representation.

---

bool editable = true 

- void set_editable(value: bool)
- bool is_editable()

If false, existing text cannot be modified and new text cannot be added.

---

bool emoji_menu_enabled = true 

- void set_emoji_menu_enabled(value: bool)
- bool is_emoji_menu_enabled()

If true, "Emoji and Symbols" menu is enabled.

---

bool empty_selection_clipboard_enabled = true 

- void set_empty_selection_clipboard_enabled(value: bool)
- bool is_empty_selection_clipboard_enabled()

If true, copying or cutting without a selection is performed on all lines with a caret. Otherwise, copy and cut require a selection.

---

bool highlight_all_occurrences = false 

- void set_highlight_all_occurrences(value: bool)
- bool is_highlight_all_occurrences_enabled()

If true, all occurrences of the selected text will be highlighted.

---

bool highlight_current_line = false 

- void set_highlight_current_line(value: bool)
- bool is_highlight_current_line_enabled()

If true, the line containing the cursor is highlighted.

---

bool indent_wrapped_lines = false 

- void set_indent_wrapped_lines(value: bool)
- bool is_indent_wrapped_lines()

If true, all wrapped lines are indented to the same amount as the unwrapped line.

---

String language = "" 

- void set_language(value: String)
- String get_language()

Language code used for line-breaking and text shaping algorithms. If left empty, the current locale is used instead.

---

bool middle_mouse_paste_enabled = true 

- void set_middle_mouse_paste_enabled(value: bool)
- bool is_middle_mouse_paste_enabled()

If false, using middle mouse button to paste clipboard will be disabled.

Note: This method is only implemented on Linux.

---

bool minimap_draw = false 

- void set_draw_minimap(value: bool)
- bool is_drawing_minimap()

If true, a minimap is shown, providing an outline of your source code. The minimap uses a fixed-width text size.

---

int minimap_width = 80 

- void set_minimap_width(value: int)
- int get_minimap_width()

The width, in pixels, of the minimap.

---

String placeholder_text = "" 

- void set_placeholder(value: String)
- String get_placeholder()

Text shown when the TextEdit is empty. It is not the TextEdit's default value (see text).

---

bool scroll_fit_content_height = false 

- void set_fit_content_height_enabled(value: bool)
- bool is_fit_content_height_enabled()

If true, TextEdit fits its minimum height to the number of visible lines instead of scrolling vertically. If a maximum height is set (for example via Control.custom_maximum_size) and content exceeds it, a vertical scrollbar is shown.

---

bool scroll_fit_content_width = false 

- void set_fit_content_width_enabled(value: bool)
- bool is_fit_content_width_enabled()

If true, TextEdit fits its minimum width to the widest line instead of scrolling horizontally. If a maximum width is set (for example via Control.custom_maximum_size) and content exceeds it, a horizontal scrollbar is shown.

---

int scroll_horizontal = 0 

- void set_h_scroll(value: int)
- int get_h_scroll()

If there is a horizontal scrollbar, this determines the current horizontal scroll value in pixels.

---

bool scroll_past_end_of_file = false 

- void set_scroll_past_end_of_file_enabled(value: bool)
- bool is_scroll_past_end_of_file_enabled()

Allow scrolling past the last line into "virtual" space.

---

bool scroll_smooth = false 

- void set_smooth_scroll_enabled(value: bool)
- bool is_smooth_scroll_enabled()

Scroll smoothly over the text rather than jumping to the next location.

---

float scroll_v_scroll_speed = 80.0 

- void set_v_scroll_speed(value: float)
- float get_v_scroll_speed()

Sets the scroll speed with the minimap or when scroll_smooth is enabled.

---

float scroll_vertical = 0.0 

- void set_v_scroll(value: float)
- float get_v_scroll()

If there is a vertical scrollbar, this determines the current vertical scroll value in line numbers, starting at 0 for the top line.

---

bool selecting_enabled = true 

- void set_selecting_enabled(value: bool)
- bool is_selecting_enabled()

If true, text can be selected.

If false, text can not be selected by the user or by the select() or select_all() methods.

---

bool shortcut_keys_enabled = true 

- void set_shortcut_keys_enabled(value: bool)
- bool is_shortcut_keys_enabled()

If true, shortcut keys for context menu items are enabled, even if the context menu is disabled.

---

StructuredTextParser structured_text_bidi_override = 0 

- void set_structured_text_bidi_override(value: StructuredTextParser)
- StructuredTextParser get_structured_text_bidi_override()

Set BiDi algorithm override for the structured text.

---

Array structured_text_bidi_override_options = [] 

- void set_structured_text_bidi_override_options(value: Array)
- Array get_structured_text_bidi_override_options()

Set additional options for BiDi override.

---

SyntaxHighlighter syntax_highlighter 

- void set_syntax_highlighter(value: SyntaxHighlighter)
- SyntaxHighlighter get_syntax_highlighter()

The syntax highlighter to use.

Note: A SyntaxHighlighter instance should not be used across multiple TextEdit nodes.

---

bool tab_input_mode = true 

- void set_tab_input_mode(value: bool)
- bool get_tab_input_mode()

If true, ProjectSettings.input/ui_text_indent input Tab character, otherwise it moves keyboard focus to the next Control in the scene.

---

String text = "" 

- void set_text(value: String)
- String get_text()

String value of the TextEdit.

---

TextDirection text_direction = 0 

- void set_text_direction(value: TextDirection)
- TextDirection get_text_direction()

Base text writing direction.

---

bool use_custom_word_separators = false 

- void set_use_custom_word_separators(value: bool)
- bool is_custom_word_separators_enabled()

If false, using Ctrl + Left or Ctrl + Right (Cmd + Left or Cmd + Right on macOS) bindings will use the behavior of use_default_word_separators. If true, it will also stop the caret if a character within custom_word_separators is detected. Useful for subword moving. This behavior also will be applied to the behavior of text selection.

---

bool use_default_word_separators = true 

- void set_use_default_word_separators(value: bool)
- bool is_default_word_separators_enabled()

If false, using Ctrl + Left or Ctrl + Right (Cmd + Left or Cmd + Right on macOS) bindings will stop moving caret only if a space or punctuation is detected. If true, it will also stop the caret if a character is part of !"#$%&'()*+,-./:;<=>?@[\]^`{|}~, the Unicode General Punctuation table, or the Unicode CJK Punctuation table. Useful for subword moving. This behavior also will be applied to the behavior of text selection.

---

bool virtual_keyboard_enabled = true 

- void set_virtual_keyboard_enabled(value: bool)
- bool is_virtual_keyboard_enabled()

If true, the native virtual keyboard is enabled on platforms that support it.

---

bool virtual_keyboard_show_on_focus = true 

- void set_virtual_keyboard_show_on_focus(value: bool)
- bool get_virtual_keyboard_show_on_focus()

If true, the native virtual keyboard is shown on focus events on platforms that support it.

---

LineWrappingMode wrap_mode = 0 

- void set_line_wrapping_mode(value: LineWrappingMode)
- LineWrappingMode get_line_wrapping_mode()

Sets the line wrapping mode to use.

---

## Method Descriptions

void _backspace(caret_index: int) virtual 

Override this method to define what happens when the user presses the backspace key.

---

void _copy(caret_index: int) virtual 

Override this method to define what happens when the user performs a copy operation.

---

void _cut(caret_index: int) virtual 

Override this method to define what happens when the user performs a cut operation.

---

void _handle_unicode_input(unicode_char: int, caret_index: int) virtual 

Override this method to define what happens when the user types in the provided key unicode_char.

---

void _paste(caret_index: int) virtual 

Override this method to define what happens when the user performs a paste operation.

---

void _paste_primary_clipboard(caret_index: int) virtual 

Override this method to define what happens when the user performs a paste operation with middle mouse button.

Note: This method is only implemented on Linux.

---

int add_caret(line: int, column: int) 

Adds a new caret at the given location. Returns the index of the new caret, or -1 if the location is invalid.

---

void add_caret_at_carets(below: bool) 

Adds an additional caret above or below every caret. If below is true the new caret will be added below and above otherwise.

---

void add_gutter(at: int = -1) 

Register a new gutter to this TextEdit. Use at to have a specific gutter order. A value of -1 appends the gutter to the right.

---

void add_selection_for_next_occurrence() 

Adds a selection and a caret for the next occurrence of the current selection. If there is no active selection, selects word under caret.

---

void adjust_carets_after_edit(caret: int, from_line: int, from_col: int, to_line: int, to_col: int) 

Deprecated: No longer necessary since methods now adjust carets themselves.

This method does nothing.

---

void adjust_viewport_to_caret(caret_index: int = 0) 

Adjust the viewport so the caret is visible.

---

void apply_ime() 

Applies text from the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] (IME) to each caret and closes the IME if it is open.

---

void backspace(caret_index: int = -1) 

Called when the user presses the backspace key. Can be overridden with _backspace().

---

void begin_complex_operation() 

Starts a multipart edit. All edits will be treated as one action until end_complex_operation() is called.

---

void begin_multicaret_edit() 

Starts an edit for multiple carets. The edit must be ended with end_multicaret_edit(). Multicaret edits can be used to edit text at multiple carets and delay merging the carets until the end, so the caret indexes aren't affected immediately. begin_multicaret_edit() and end_multicaret_edit() can be nested, and the merge will happen at the last end_multicaret_edit().

```gdscript
begin_complex_operation()
begin_multicaret_edit()
for i in range(get_caret_count()):
    if multicaret_edit_ignore_caret(i):
        continue
    # Logic here.
end_multicaret_edit()
end_complex_operation()
```

---

void cancel_ime() 

Closes the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] (IME) if it is open. Any text in the IME will be lost.

---

void center_viewport_to_caret(caret_index: int = 0) 

Centers the viewport on the line the editing caret is at. This also resets the scroll_horizontal value to 0.

---

void clear() 

Performs a full reset of TextEdit, including undo history.

---

void clear_undo_history() 

Clears the undo history.

---

void collapse_carets(from_line: int, from_column: int, to_line: int, to_column: int, inclusive: bool = false) 

Collapse all carets in the given range to the from_line and from_column position.

inclusive applies to both ends.

If is_in_mulitcaret_edit() is true, carets that are collapsed will be true for multicaret_edit_ignore_caret().

merge_overlapping_carets() will be called if any carets were collapsed.

---

void copy(caret_index: int = -1) 

Copies the current text selection. Can be overridden with _copy().

---

void cut(caret_index: int = -1) 

Cut's the current selection. Can be overridden with _cut().

---

void delete_selection(caret_index: int = -1) 

Deletes the selected text.

---

void deselect(caret_index: int = -1) 

Deselects the current selection.

---

void end_action() 

Marks the end of steps in the current action started with start_action().

---

void end_complex_operation() 

Ends a multipart edit, started with begin_complex_operation(). If called outside a complex operation, the current operation is pushed onto the undo/redo stack.

---

void end_multicaret_edit() 

Ends an edit for multiple carets, that was started with begin_multicaret_edit(). If this was the last end_multicaret_edit() and merge_overlapping_carets() was called, carets will be merged.

---

int get_caret_column(caret_index: int = 0) const 

Returns the column the editing caret is at.

---

int get_caret_count() const 

Returns the number of carets in this TextEdit.

---

Vector2 get_caret_draw_pos(caret_index: int = 0) const 

Returns the caret pixel draw position.

---

PackedInt32Array get_caret_index_edit_order() 

Deprecated: Carets no longer need to be edited in any specific order. If the carets need to be sorted, use get_sorted_carets() instead.

Returns a list of caret indexes in their edit order, this done from bottom to top. Edit order refers to the way actions such as insert_text_at_caret() are applied.

---

int get_caret_line(caret_index: int = 0) const 

Returns the line the editing caret is on.

---

int get_caret_wrap_index(caret_index: int = 0) const 

Returns the wrap index the editing caret is on.

---

int get_first_non_whitespace_column(line: int) const 

Returns the first column containing a non-whitespace character on the given line. If there is only whitespace, returns the number of characters.

---

int get_first_visible_line() const 

Returns the first visible line.

---

int get_gutter_count() const 

Returns the number of gutters registered.

---

String get_gutter_name(gutter: int) const 

Returns the name of the gutter at the given index.

---

GutterType get_gutter_type(gutter: int) const 

Returns the type of the gutter at the given index. Gutters can contain icons, text, or custom visuals.

---

int get_gutter_width(gutter: int) const 

Returns the width of the gutter at the given index.

---

HScrollBar get_h_scroll_bar() const 

Returns the HScrollBar used by TextEdit.

---

int get_indent_level(line: int) const 

Returns the indent level of the given line. This is the number of spaces and tabs at the beginning of the line, with the tabs taking the tab size into account (see get_tab_size()).

---

int get_last_full_visible_line() const 

Returns the last visible line. Use get_last_full_visible_line_wrap_index() for the wrap index.

---

int get_last_full_visible_line_wrap_index() const 

Returns the last visible wrap index of the last visible line.

---

int get_last_unhidden_line() const 

Returns the last unhidden line in the entire TextEdit.

---

String get_line(line: int) const 

Returns the text of a specific line.

---

Color get_line_background_color(line: int) const 

Returns the custom background color of the given line. If no color is set, returns Color(0, 0, 0, 0).

---

Vector2i get_line_column_at_pos(position: Vector2i, clamp_line: bool = true, clamp_column: bool = true) const 

Returns the line and column at the given position. In the returned vector, x is the column and y is the line.

If clamp_line is false and position is below the last line, Vector2i(-1, -1) is returned.

If clamp_column is false and position is outside the column range of the line, Vector2i(-1, -1) is returned.

---

int get_line_count() const 

Returns the number of lines in the text.

---

Texture2D get_line_gutter_icon(line: int, gutter: int) const 

Returns the icon currently in gutter at line. This only works when the gutter type is GUTTER_TYPE_ICON (see set_gutter_type()).

---

Color get_line_gutter_item_color(line: int, gutter: int) const 

Returns the color currently in gutter at line.

---

Variant get_line_gutter_metadata(line: int, gutter: int) const 

Returns the metadata currently in gutter at line.

---

String get_line_gutter_text(line: int, gutter: int) const 

Returns the text currently in gutter at line. This only works when the gutter type is GUTTER_TYPE_STRING (see set_gutter_type()).

---

int get_line_height() const 

Returns the maximum value of the line height among all lines.

Note: The return value is influenced by line_spacing and font_size. And it will not be less than 1.

---

Array[Vector2i] get_line_ranges_from_carets(only_selections: bool = false, merge_adjacent: bool = true) const 

Returns an Array of line ranges where x is the first line and y is the last line. All lines within these ranges will have a caret on them or be part of a selection. Each line will only be part of one line range, even if it has multiple carets on it.

If a selection's end column (get_selection_to_column()) is at column 0, that line will not be included. If a selection begins on the line after another selection ends and merge_adjacent is true, or they begin and end on the same line, one line range will include both selections.

---

int get_line_width(line: int, wrap_index: int = -1) const 

Returns the width in pixels of the wrap_index on line.

---

String get_line_with_ime(line: int) const 

Returns line text as it is currently displayed, including IME composition string.

---

int get_line_wrap_count(line: int) const 

Returns the number of times the given line is wrapped.

---

int get_line_wrap_index_at_column(line: int, column: int) const 

Returns the wrap index of the given column on the given line. This ranges from 0 to get_line_wrap_count().

---

PackedStringArray get_line_wrapped_text(line: int) const 

Returns an array of Strings representing each wrapped index.

---

Vector2 get_local_mouse_pos() const 

Returns the local mouse position adjusted for the text direction.

---

PopupMenu get_menu() const 

Returns the PopupMenu of this TextEdit. By default, this menu is displayed when right-clicking on the TextEdit.

You can add custom menu items or remove standard ones. Make sure your IDs don't conflict with the standard ones (see MenuItems). For example:

```
func _ready():
    var menu = get_menu()
    # Remove all items after "Redo".
    menu.item_count = menu.get_item_index(MENU_REDO) + 1
    # Add custom items.
    menu.add_separator()
    menu.add_item("Insert Date", MENU_MAX + 1)
    # Connect callback.
    menu.id_pressed.connect(_on_item_pressed)
func _on_item_pressed(id):
    if id == MENU_MAX + 1:
        insert_text_at_caret(Time.get_date_string_from_system())
```

```
public override void _Ready()
{
    var menu = GetMenu();
    // Remove all items after "Redo".
    menu.ItemCount = menu.GetItemIndex(TextEdit.MenuItems.Redo) + 1;
    // Add custom items.
    menu.AddSeparator();
    menu.AddItem("Insert Date", TextEdit.MenuItems.Max + 1);
    // Add event handler.
    menu.IdPressed += OnItemPressed;
}
public void OnItemPressed(int id)
{
    if (id == TextEdit.MenuItems.Max + 1)
    {
        InsertTextAtCaret(Time.GetDateStringFromSystem());
    }
}
```

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their Window.visible property.

---

int get_minimap_line_at_pos(position: Vector2i) const 

Returns the equivalent minimap line at position.

---

int get_minimap_visible_lines() const 

Returns the number of lines that may be drawn on the minimap.

---

int get_next_composite_character_column(line: int, column: int) const 

Returns the correct column at the end of a composite character like ❤️‍🩹 (mending heart; Unicode: U+2764 U+FE0F U+200D U+1FA79) which is comprised of more than one Unicode code point, if the caret is at the start of the composite character. Also returns the correct column with the caret at mid grapheme and for non-composite characters.

Note: To check at caret location use get_next_composite_character_column(get_caret_line(), get_caret_column())

---

Vector2i get_next_visible_line_index_offset_from(line: int, wrap_index: int, visible_amount: int) const 

Similar to get_next_visible_line_offset_from(), but takes into account the line wrap indexes. In the returned vector, x is the line, y is the wrap index.

---

int get_next_visible_line_offset_from(line: int, visible_amount: int) const 

Returns the count to the next visible line from line to line + visible_amount. Can also count backwards. For example if a TextEdit has 5 lines with lines 2 and 3 hidden, calling this with line = 1, visible_amount = 1 would return 3.

---

Vector2i get_pos_at_line_column(line: int, column: int) const 

Returns the local position for the given line and column. If x or y of the returned vector equal -1, the position is outside of the viewable area of the control.

Note: The Y position corresponds to the bottom side of the line. Use get_rect_at_line_column() to get the top side position.

---

int get_previous_composite_character_column(line: int, column: int) const 

Returns the correct column at the start of a composite character like ❤️‍🩹 (mending heart; Unicode: U+2764 U+FE0F U+200D U+1FA79) which is comprised of more than one Unicode code point, if the caret is at the end of the composite character. Also returns the correct column with the caret at mid grapheme and for non-composite characters.

Note: To check at caret location use get_previous_composite_character_column(get_caret_line(), get_caret_column())

---

Rect2i get_rect_at_line_column(line: int, column: int) const 

Returns the local position and size for the grapheme at the given line and column. If x or y position of the returned rect equal -1, the position is outside of the viewable area of the control.

Note: The Y position of the returned rect corresponds to the top side of the line, unlike get_pos_at_line_column() which returns the bottom side.

---

int get_saved_version() const 

Returns the last tagged saved version from tag_saved_version().

---

float get_scroll_pos_for_line(line: int, wrap_index: int = 0) const 

Returns the scroll position for wrap_index of line.

---

String get_selected_text(caret_index: int = -1) 

Returns the text inside the selection of a caret, or all the carets if caret_index is its default value -1.

---

int get_selection_at_line_column(line: int, column: int, include_edges: bool = true, only_selections: bool = true) const 

Returns the caret index of the selection at the given line and column, or -1 if there is none.

If include_edges is false, the position must be inside the selection and not at either end. If only_selections is false, carets without a selection will also be considered.

---

int get_selection_column(caret_index: int = 0) const 

Deprecated: Use get_selection_origin_column() instead.

Returns the original start column of the selection.

---

int get_selection_from_column(caret_index: int = 0) const 

Returns the selection begin column. Returns the caret column if there is no selection.

---

int get_selection_from_line(caret_index: int = 0) const 

Returns the selection begin line. Returns the caret line if there is no selection.

---

int get_selection_line(caret_index: int = 0) const 

Deprecated: Use get_selection_origin_line() instead.

Returns the original start line of the selection.

---

SelectionMode get_selection_mode() const 

Returns the current selection mode.

---

int get_selection_origin_column(caret_index: int = 0) const 

Returns the origin column of the selection. This is the opposite end from the caret.

---

int get_selection_origin_line(caret_index: int = 0) const 

Returns the origin line of the selection. This is the opposite end from the caret.

---

int get_selection_to_column(caret_index: int = 0) const 

Returns the selection end column. Returns the caret column if there is no selection.

---

int get_selection_to_line(caret_index: int = 0) const 

Returns the selection end line. Returns the caret line if there is no selection.

---

PackedInt32Array get_sorted_carets(include_ignored_carets: bool = false) const 

Returns the carets sorted by selection beginning from lowest line and column to highest (from top to bottom of text).

If include_ignored_carets is false, carets from multicaret_edit_ignore_caret() will be ignored.

---

int get_tab_size() const 

Returns the TextEdit's' tab size.

---

int get_total_gutter_width() const 

Returns the total width of all gutters and internal padding.

---

int get_total_visible_line_count() const 

Returns the total number of lines in the text. This includes wrapped lines and excludes folded lines. If wrap_mode is set to LINE_WRAPPING_NONE and no lines are folded (see CodeEdit.is_line_folded()) then this is equivalent to get_line_count(). See get_visible_line_count_in_range() for a limited range of lines.

---

VScrollBar get_v_scroll_bar() const 

Returns the VScrollBar of the TextEdit.

---

int get_version() const 

Returns the current version of the TextEdit. The version is a count of recorded operations by the undo/redo history.

---

int get_visible_line_count() const 

Returns the number of lines that can visually fit, rounded down, based on this control's height.

---

int get_visible_line_count_in_range(from_line: int, to_line: int) const 

Returns the total number of lines between from_line and to_line (inclusive) in the text. This includes wrapped lines and excludes folded lines. If the range covers all lines it is equivalent to get_total_visible_line_count().

---

String get_word_at_pos(position: Vector2) const 

Returns the word at position.

---

String get_word_under_caret(caret_index: int = -1) const 

Returns a String text with the word under the caret's location.

---

bool has_ime_text() const 

Returns true if the user has text in the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] (IME).

---

bool has_redo() const 

Returns true if a "redo" action is available.

---

bool has_selection(caret_index: int = -1) const 

Returns true if the user has selected text.

---

bool has_undo() const 

Returns true if an "undo" action is available.

---

void insert_line_at(line: int, text: String) 

Inserts a new line with text at line.

---

void insert_text(text: String, line: int, column: int, before_selection_begin: bool = true, before_selection_end: bool = false) 

Inserts the text at line and column.

If before_selection_begin is true, carets and selections that begin at line and column will moved to the end of the inserted text, along with all carets after it.

If before_selection_end is true, selections that end at line and column will be extended to the end of the inserted text. These parameters can be used to insert text inside of or outside of selections.

---

void insert_text_at_caret(text: String, caret_index: int = -1) 

Insert the specified text at the caret position.

---

bool is_caret_after_selection_origin(caret_index: int = 0) const 

Returns true if the caret of the selection is after the selection origin. This can be used to determine the direction of the selection.

---

bool is_caret_visible(caret_index: int = 0) const 

Returns true if the caret is visible, false otherwise. A caret will be considered hidden if it is outside the scrollable area when scrolling is enabled.

Note: is_caret_visible() does not account for a caret being off-screen if it is still within the scrollable area. It will return true even if the caret is off-screen as long as it meets TextEdit's own conditions for being visible. This includes uses of scroll_fit_content_width and scroll_fit_content_height that cause the TextEdit to expand beyond the viewport's bounds.

Note: This method does not guarantee an accurate visibility check immediately after setting the caret position. The correct value may only be available in the next frame after the TextEdit has finished drawing. This also applies to any operation that causes the TextEdit to change in size.

---

bool is_dragging_cursor() const 

Returns true if the user is dragging their mouse for scrolling, selecting, or text dragging.

---

bool is_gutter_clickable(gutter: int) const 

Returns true if the gutter at the given index is clickable. See set_gutter_clickable().

---

bool is_gutter_drawn(gutter: int) const 

Returns true if the gutter at the given index is currently drawn. See set_gutter_draw().

---

bool is_gutter_overwritable(gutter: int) const 

Returns true if the gutter at the given index is overwritable. See set_gutter_overwritable().

---

bool is_in_mulitcaret_edit() const 

Returns true if a begin_multicaret_edit() has been called and end_multicaret_edit() has not yet been called.

---

bool is_line_gutter_clickable(line: int, gutter: int) const 

Returns true if the gutter at the given index on the given line is clickable. See set_line_gutter_clickable().

---

bool is_line_in_viewport(line: int) const 

Returns true if the given line is within the scope of the scrollable area of the viewport.

---

bool is_line_wrapped(line: int) const 

Returns if the given line is wrapped.

---

bool is_menu_visible() const 

Returns true if the menu is visible. Use this instead of get_menu().visible to improve performance (so the creation of the menu is avoided). See get_menu().

---

bool is_mouse_over_selection(edges: bool, caret_index: int = -1) const 

Returns true if the mouse is over a selection. If edges is true, the edges are considered part of the selection.

---

bool is_overtype_mode_enabled() const 

Returns true if overtype mode is enabled. See set_overtype_mode_enabled().

---

void menu_option(option: int) 

Executes a given action as defined in the MenuItems enum.

---

void merge_gutters(from_line: int, to_line: int) 

Merge the gutters from from_line into to_line. Only overwritable gutters will be copied. See set_gutter_overwritable().

---

void merge_overlapping_carets() 

Merges any overlapping carets. Will favor the newest caret, or the caret with a selection.

If is_in_mulitcaret_edit() is true, the merge will be queued to happen at the end of the multicaret edit. See begin_multicaret_edit() and end_multicaret_edit().

Note: This is not called when a caret changes position but after certain actions, so it is possible to get into a state where carets overlap.

---

bool multicaret_edit_ignore_caret(caret_index: int) const 

Returns true if the given caret_index should be ignored as part of a multicaret edit. See begin_multicaret_edit() and end_multicaret_edit(). Carets that should be ignored are ones that were part of removed text and will likely be merged at the end of the edit, or carets that were added during the edit.

It is recommended to continue within a loop iterating on multiple carets if a caret should be ignored.

---

void paste(caret_index: int = -1) 

Paste at the current location. Can be overridden with _paste().

---

void paste_primary_clipboard(caret_index: int = -1) 

Pastes the primary clipboard.

---

void redo() 

Perform redo operation.

---

void remove_caret(caret: int) 

Removes the given caret index.

Note: This can result in adjustment of all other caret indices.

---

void remove_gutter(gutter: int) 

Removes the gutter at the given index.

---

void remove_line_at(line: int, move_carets_down: bool = true) 

Removes the line of text at line. Carets on this line will attempt to match their previous visual x position.

If move_carets_down is true carets will move to the next line down, otherwise carets will move up.

---

void remove_secondary_carets() 

Removes all additional carets.

---

void remove_text(from_line: int, from_column: int, to_line: int, to_column: int) 

Removes text between the given positions.

---

Vector2i search(text: String, flags: int, from_line: int, from_column: int) const 

Perform a search inside the text. Search flags can be specified in the SearchFlags enum.

In the returned vector, x is the column, y is the line. If no results are found, both are equal to -1.

```
var result = search("print", SEARCH_WHOLE_WORDS, 0, 0)
if result.x != -1:
    # Result found.
    var line_number = result.y
    var column_number = result.x
```

```
Vector2I result = Search("print", (uint)TextEdit.SearchFlags.WholeWords, 0, 0);
if (result.X != -1)
{
    // Result found.
    int lineNumber = result.Y;
    int columnNumber = result.X;
}
```

---

void select(origin_line: int, origin_column: int, caret_line: int, caret_column: int, caret_index: int = 0) 

Selects text from origin_line and origin_column to caret_line and caret_column for the given caret_index. This moves the selection origin and the caret. If the positions are the same, the selection will be deselected.

If selecting_enabled is false, no selection will occur.

Note: If supporting multiple carets this will not check for any overlap. See merge_overlapping_carets().

---

void select_all() 

Select all the text.

If selecting_enabled is false, no selection will occur.

---

void select_word_under_caret(caret_index: int = -1) 

Selects the word under the caret.

---

void set_caret_column(column: int, adjust_viewport: bool = true, caret_index: int = 0) 

Moves the caret to the specified column index.

If adjust_viewport is true, the viewport will center at the caret position after the move occurs.

Note: If supporting multiple carets this will not check for any overlap. See merge_overlapping_carets().

---

void set_caret_line(line: int, adjust_viewport: bool = true, can_be_hidden: bool = true, wrap_index: int = 0, caret_index: int = 0) 

Moves the caret to the specified line index. The caret column will be moved to the same visual position it was at the last time set_caret_column() was called, or clamped to the end of the line.

If adjust_viewport is true, the viewport will center at the caret position after the move occurs.

If can_be_hidden is true, the specified line can be hidden.

If wrap_index is -1, the caret column will be clamped to the line's length. If wrap_index is greater than -1, the column will be moved to attempt to match the visual x position on the line's wrap_index to the position from the last time set_caret_column() was called.

Note: If supporting multiple carets this will not check for any overlap. See merge_overlapping_carets().

---

void set_gutter_clickable(gutter: int, clickable: bool) 

If true, the mouse cursor will change to a pointing hand (Control.CURSOR_POINTING_HAND) when hovering over the gutter at the given index. See is_gutter_clickable() and set_line_gutter_clickable().

---

void set_gutter_custom_draw(column: int, draw_callback: Callable) 

Set a custom draw callback for the gutter at the given index. draw_callback must take the following arguments: A line index int, a gutter index int, and an area Rect2. This callback only works when the gutter type is GUTTER_TYPE_CUSTOM (see set_gutter_type()).

---

void set_gutter_draw(gutter: int, draw: bool) 

If true, the gutter at the given index is drawn. The gutter type (set_gutter_type()) determines how it is drawn. See is_gutter_drawn().

---

void set_gutter_name(gutter: int, name: String) 

Sets the name of the gutter at the given index.

---

void set_gutter_overwritable(gutter: int, overwritable: bool) 

If true, the line data of the gutter at the given index can be overridden when using merge_gutters(). See is_gutter_overwritable().

---

void set_gutter_type(gutter: int, type: GutterType) 

Sets the type of gutter at the given index. Gutters can contain icons, text, or custom visuals.

---

void set_gutter_width(gutter: int, width: int) 

Set the width of the gutter at the given index.

---

void set_line(line: int, new_text: String) 

Sets the text for a specific line.

Carets on the line will attempt to keep their visual x position.

---

void set_line_as_center_visible(line: int, wrap_index: int = 0) 

Positions the wrap_index of line at the center of the viewport.

---

void set_line_as_first_visible(line: int, wrap_index: int = 0) 

Positions the wrap_index of line at the top of the viewport.

---

void set_line_as_last_visible(line: int, wrap_index: int = 0) 

Positions the wrap_index of line at the bottom of the viewport.

---

void set_line_background_color(line: int, color: Color) 

Sets the custom background color of the given line. If transparent, this color is applied on top of the default background color (See background_color). If set to Color(0, 0, 0, 0), no additional color is applied.

---

void set_line_gutter_clickable(line: int, gutter: int, clickable: bool) 

If clickable is true, makes the gutter on the given line clickable. This is like set_gutter_clickable(), but for a single line. If is_gutter_clickable() is true, this will not have any effect. See is_line_gutter_clickable() and gutter_clicked.

---

void set_line_gutter_icon(line: int, gutter: int, icon: Texture2D) 

Sets the icon for gutter on line to icon. This only works when the gutter type is GUTTER_TYPE_ICON (see set_gutter_type()).

---

void set_line_gutter_item_color(line: int, gutter: int, color: Color) 

Sets the color for gutter on line to color.

---

void set_line_gutter_metadata(line: int, gutter: int, metadata: Variant) 

Sets the metadata for gutter on line to metadata.

---

void set_line_gutter_text(line: int, gutter: int, text: String) 

Sets the text for gutter on line to text. This only works when the gutter type is GUTTER_TYPE_STRING (see set_gutter_type()).

---

void set_overtype_mode_enabled(enabled: bool) 

If true, enables overtype mode. In this mode, typing overrides existing text instead of inserting text. The ProjectSettings.input/ui_text_toggle_insert_mode action toggles overtype mode. See is_overtype_mode_enabled().

---

void set_search_flags(flags: int) 

Sets the search flags. This is used with set_search_text() to highlight occurrences of the searched text. Search flags can be specified from the SearchFlags enum.

---

void set_search_text(search_text: String) 

Sets the search text. See set_search_flags().

---

void set_selection_mode(mode: SelectionMode) 

Sets the current selection mode.

---

void set_selection_origin_column(column: int, caret_index: int = 0) 

Sets the selection origin column to the column for the given caret_index. If the selection origin is moved to the caret position, the selection will deselect.

---

void set_selection_origin_line(line: int, can_be_hidden: bool = true, wrap_index: int = -1, caret_index: int = 0) 

Sets the selection origin line to the line for the given caret_index. If the selection origin is moved to the caret position, the selection will deselect.

If can_be_hidden is false, The line will be set to the nearest unhidden line below or above.

If wrap_index is -1, the selection origin column will be clamped to the line's length. If wrap_index is greater than -1, the column will be moved to attempt to match the visual x position on the line's wrap_index to the position from the last time set_selection_origin_column() or select() was called.

---

void set_tab_size(size: int) 

Sets the tab size for the TextEdit to use.

---

void set_tooltip_request_func(callback: Callable) 

Provide custom tooltip text. The callback method must take the following args: hovered_word: String.

---

void skip_selection_for_next_occurrence() 

Moves a selection and a caret for the next occurrence of the current selection. If there is no active selection, moves to the next occurrence of the word under caret.

---

void start_action(action: EditAction) 

Starts an action, will end the current action if action is different.

An action will also end after a call to end_action(), after ProjectSettings.gui/timers/text_edit_idle_detect_sec is triggered or a new undoable step outside the start_action() and end_action() calls.

---

void swap_lines(from_line: int, to_line: int) 

Swaps the two lines. Carets will be swapped with the lines.

---

void tag_saved_version() 

Tag the current version as saved.

---

void undo() 

Perform undo operation.

---

## Theme Property Descriptions

Color background_color = Color(0, 0, 0, 0) 

Sets the background Color of this TextEdit.

---

Color caret_background_color = Color(0, 0, 0, 1) 

Color of the text behind the caret when using a block caret.

---

Color caret_color = Color(0.875, 0.875, 0.875, 1) 

Color of the caret. This can be set to a fully transparent color to hide the caret entirely.

---

Color current_line_color = Color(0.25, 0.25, 0.26, 0.8) 

Background Color of the line containing the caret.

---

Color font_color = Color(0.875, 0.875, 0.875, 1) 

Sets the font Color.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the TextEdit.

---

Color font_placeholder_color = Color(0.875, 0.875, 0.875, 0.6) 

Font color for placeholder_text.

---

Color font_readonly_color = Color(0.875, 0.875, 0.875, 0.5) 

Sets the font Color when editable is disabled.

---

Color font_selected_color = Color(0, 0, 0, 0) 

Sets the Color of the selected text. If equal to Color(0, 0, 0, 0), it will be ignored.

---

Color search_result_border_color = Color(0.3, 0.3, 0.3, 0.4) 

Color of the border around text that matches the search query.

---

Color search_result_color = Color(0.3, 0.3, 0.3, 1) 

Color behind the text that matches the search query.

---

Color selection_color = Color(0.5, 0.5, 0.5, 1) 

Sets the highlight Color of text selections.

---

Color word_highlighted_color = Color(0.5, 0.5, 0.5, 0.25) 

Sets the highlight Color of multiple occurrences. highlight_all_occurrences has to be enabled.

---

int caret_width = 1 

The caret's width in pixels. Greater values can be used to improve accessibility by ensuring the caret is easily visible, or to ensure consistency with a large font size. If set to 0 or lower, the caret width is automatically set to 1 pixel and multiplied by the display scaling factor.

---

int line_spacing = 4 

Additional vertical spacing between lines (in pixels), spacing is added to line descent. This value can be negative.

---

int outline_size = 0 

The size of the text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int wrap_offset = 10 

Sets an additional margin for line wrapping width.

---

Font font 

Sets the default Font.

---

int font_size 

Sets default font size.

---

Texture2D space 

Sets a custom Texture2D for space text characters.

---

Texture2D tab 

Sets a custom Texture2D for tab text characters.

---

StyleBox focus 

Sets the StyleBox when in focus. The focus StyleBox is displayed over the base StyleBox, so a partially transparent StyleBox should be used to ensure the base StyleBox remains visible. A StyleBox that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a StyleBoxEmpty resource. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.

---

StyleBox normal 

Sets the StyleBox of this TextEdit.

---

StyleBox read_only 

Sets the StyleBox of this TextEdit when editable is disabled.
# TextureButton

Inherits: BaseButton < Control < CanvasItem < Node < Object

Texture-based button. Supports Pressed, Hover, Disabled and Focused states.

## Description

TextureButton has the same functionality as Button, except it uses sprites instead of Godot's Theme resource. It is faster to create, but it doesn't support localization like more complex Controls.

See also BaseButton which contains common properties and methods associated with this node.

Note: Setting a texture for the "normal" state (texture_normal) is recommended. If texture_normal is not set, the TextureButton will still receive input events and be clickable, but the user will not be able to see it unless they activate another one of its states with a texture assigned (e.g., hover over it to show texture_hover).

## Tutorials

- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

bool | flip_h | false
bool | flip_v | false
bool | ignore_texture_size | false
StretchMode | stretch_mode | 2
BitMap | texture_click_mask |
Texture2D | texture_disabled |
Texture2D | texture_focused |
Texture2D | texture_hover |
Texture2D | texture_normal |
Texture2D | texture_pressed |

---

## Enumerations

enum StretchMode
StretchMode STRETCH_SCALE = 0

Scale to fit the node's bounding rectangle.

StretchMode STRETCH_TILE = 1

Tile inside the node's bounding rectangle.

StretchMode STRETCH_KEEP = 2

The texture keeps its original size and stays in the bounding rectangle's top-left corner.

StretchMode STRETCH_KEEP_CENTERED = 3

The texture keeps its original size and stays centered in the node's bounding rectangle.

StretchMode STRETCH_KEEP_ASPECT = 4

Scale the texture to fit the node's bounding rectangle, but maintain the texture's aspect ratio.

StretchMode STRETCH_KEEP_ASPECT_CENTERED = 5

Scale the texture to fit the node's bounding rectangle, center it, and maintain its aspect ratio.

StretchMode STRETCH_KEEP_ASPECT_COVERED = 6

Scale the texture so that the shorter side fits the bounding rectangle. The other side clips to the node's limits.

---

## Property Descriptions

bool flip_h = false 

- void set_flip_h(value: bool)
- bool is_flipped_h()

If true, texture is flipped horizontally.

---

bool flip_v = false 

- void set_flip_v(value: bool)
- bool is_flipped_v()

If true, texture is flipped vertically.

---

bool ignore_texture_size = false 

- void set_ignore_texture_size(value: bool)
- bool get_ignore_texture_size()

If true, the size of the texture won't be considered for minimum size calculation, so the TextureButton can be shrunk down past the texture size.

---

StretchMode stretch_mode = 2 

- void set_stretch_mode(value: StretchMode)
- StretchMode get_stretch_mode()

Controls the texture's behavior when you resize the node's bounding rectangle. See the StretchMode constants for available options.

---

BitMap texture_click_mask 

- void set_click_mask(value: BitMap)
- BitMap get_click_mask()

Pure black and white BitMap image to use for click detection. On the mask, white pixels represent the button's clickable area. Use it to create buttons with curved shapes.

---

Texture2D texture_disabled 

- void set_texture_disabled(value: Texture2D)
- Texture2D get_texture_disabled()

Texture to display when the node is disabled. See BaseButton.disabled. If not assigned, the TextureButton displays texture_normal instead.

---

Texture2D texture_focused 

- void set_texture_focused(value: Texture2D)
- Texture2D get_texture_focused()

Texture to overlay on the base texture when the node has mouse or keyboard focus. Because texture_focused is displayed on top of the base texture, a partially transparent texture should be used to ensure the base texture remains visible. A texture that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a fully transparent texture of any size. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.

---

Texture2D texture_hover 

- void set_texture_hover(value: Texture2D)
- Texture2D get_texture_hover()

Texture to display when the mouse hovers over the node. If not assigned, the TextureButton displays texture_normal instead when hovered over.

---

Texture2D texture_normal 

- void set_texture_normal(value: Texture2D)
- Texture2D get_texture_normal()

Texture to display by default, when the node is not in the disabled, hover or pressed state. This texture is still displayed in the focused state, with texture_focused drawn on top.

---

Texture2D texture_pressed 

- void set_texture_pressed(value: Texture2D)
- Texture2D get_texture_pressed()

Texture to display on mouse down over the node, if the node has keyboard focus and the player presses the Enter key or if the player presses the BaseButton.shortcut key. If not assigned, the TextureButton displays texture_hover instead when pressed.
# TextureProgressBar

Inherits: Range < Control < CanvasItem < Node < Object

Texture-based progress bar. Useful for loading screens and life or stamina bars.

## Description

TextureProgressBar works like ProgressBar, but uses up to 3 textures instead of Godot's Theme resource. It can be used to create horizontal, vertical and radial progress bars.

## Properties

int | fill_mode | 0
MouseFilter | mouse_filter | 1 (overrides Control)
bool | nine_patch_stretch | false
Vector2 | radial_center_offset | Vector2(0, 0)
float | radial_fill_degrees | 360.0
float | radial_initial_angle | 0.0
BitField[SizeFlags] | size_flags_vertical | 1 (overrides Control)
float | step | 1.0 (overrides Range)
int | stretch_margin_bottom | 0
int | stretch_margin_left | 0
int | stretch_margin_right | 0
int | stretch_margin_top | 0
Texture2D | texture_over |
Texture2D | texture_progress |
Vector2 | texture_progress_offset | Vector2(0, 0)
Texture2D | texture_under |
Color | tint_over | Color(1, 1, 1, 1)
Color | tint_progress | Color(1, 1, 1, 1)
Color | tint_under | Color(1, 1, 1, 1)

## Methods

int | get_stretch_margin(margin: Side) const
void | set_stretch_margin(margin: Side, value: int)

---

## Enumerations

enum FillMode
FillMode FILL_LEFT_TO_RIGHT = 0

The texture_progress fills from left to right.

FillMode FILL_RIGHT_TO_LEFT = 1

The texture_progress fills from right to left.

FillMode FILL_TOP_TO_BOTTOM = 2

The texture_progress fills from top to bottom.

FillMode FILL_BOTTOM_TO_TOP = 3

The texture_progress fills from bottom to top.

FillMode FILL_CLOCKWISE = 4

Turns the node into a radial bar. The texture_progress fills clockwise. See radial_center_offset, radial_initial_angle and radial_fill_degrees to control the way the bar fills up.

FillMode FILL_COUNTER_CLOCKWISE = 5

Turns the node into a radial bar. The texture_progress fills counterclockwise. See radial_center_offset, radial_initial_angle and radial_fill_degrees to control the way the bar fills up.

FillMode FILL_BILINEAR_LEFT_AND_RIGHT = 6

The texture_progress fills from the center, expanding both towards the left and the right.

FillMode FILL_BILINEAR_TOP_AND_BOTTOM = 7

The texture_progress fills from the center, expanding both towards the top and the bottom.

FillMode FILL_CLOCKWISE_AND_COUNTER_CLOCKWISE = 8

Turns the node into a radial bar. The texture_progress fills radially from the center, expanding both clockwise and counterclockwise. See radial_center_offset, radial_initial_angle and radial_fill_degrees to control the way the bar fills up.

---

## Property Descriptions

int fill_mode = 0 

- void set_fill_mode(value: int)
- int get_fill_mode()

The fill direction. See FillMode for possible values.

---

bool nine_patch_stretch = false 

- void set_nine_patch_stretch(value: bool)
- bool get_nine_patch_stretch()

If true, Godot treats the bar's textures like in NinePatchRect. Use the stretch_margin_* properties like stretch_margin_bottom to set up the nine patch's 3×3 grid. When using a radial fill_mode, this setting will only enable stretching for texture_progress, while texture_under and texture_over will be treated like in NinePatchRect.

---

Vector2 radial_center_offset = Vector2(0, 0) 

- void set_radial_center_offset(value: Vector2)
- Vector2 get_radial_center_offset()

Offsets texture_progress if fill_mode is FILL_CLOCKWISE, FILL_COUNTER_CLOCKWISE, or FILL_CLOCKWISE_AND_COUNTER_CLOCKWISE.

Note: The effective radial center always stays within the texture_progress bounds. If you need to move it outside the texture's bounds, modify the texture_progress to contain additional empty space where needed.

---

float radial_fill_degrees = 360.0 

- void set_fill_degrees(value: float)
- float get_fill_degrees()

Upper limit for the fill of texture_progress if fill_mode is FILL_CLOCKWISE, FILL_COUNTER_CLOCKWISE, or FILL_CLOCKWISE_AND_COUNTER_CLOCKWISE. When the node's value is equal to its max_value, the texture fills up to this angle.

See Range.value, Range.max_value.

---

float radial_initial_angle = 0.0 

- void set_radial_initial_angle(value: float)
- float get_radial_initial_angle()

Starting angle for the fill of texture_progress if fill_mode is FILL_CLOCKWISE, FILL_COUNTER_CLOCKWISE, or FILL_CLOCKWISE_AND_COUNTER_CLOCKWISE. When the node's value is equal to its min_value, the texture doesn't show up at all. When the value increases, the texture fills and tends towards radial_fill_degrees.

Note: radial_initial_angle is wrapped between 0 and 360 degrees (inclusive).

---

int stretch_margin_bottom = 0 

- void set_stretch_margin(margin: Side, value: int)
- int get_stretch_margin(margin: Side) const

The height of the 9-patch's bottom row. A margin of 16 means the 9-slice's bottom corners and side will have a height of 16 pixels. You can set all 4 margin values individually to create panels with non-uniform borders. Only effective if nine_patch_stretch is true.

---

int stretch_margin_left = 0 

- void set_stretch_margin(margin: Side, value: int)
- int get_stretch_margin(margin: Side) const

The width of the 9-patch's left column. Only effective if nine_patch_stretch is true.

---

int stretch_margin_right = 0 

- void set_stretch_margin(margin: Side, value: int)
- int get_stretch_margin(margin: Side) const

The width of the 9-patch's right column. Only effective if nine_patch_stretch is true.

---

int stretch_margin_top = 0 

- void set_stretch_margin(margin: Side, value: int)
- int get_stretch_margin(margin: Side) const

The height of the 9-patch's top row. Only effective if nine_patch_stretch is true.

---

Texture2D texture_over 

- void set_over_texture(value: Texture2D)
- Texture2D get_over_texture()

Texture2D that draws over the progress bar. Use it to add highlights or an upper-frame that hides part of texture_progress.

---

Texture2D texture_progress 

- void set_progress_texture(value: Texture2D)
- Texture2D get_progress_texture()

Texture2D that clips based on the node's value and fill_mode. As value increased, the texture fills up. It shows entirely when value reaches max_value. It doesn't show at all if value is equal to min_value.

The value property comes from Range. See Range.value, Range.min_value, Range.max_value.

---

Vector2 texture_progress_offset = Vector2(0, 0) 

- void set_texture_progress_offset(value: Vector2)
- Vector2 get_texture_progress_offset()

The offset of texture_progress. Useful for texture_over and texture_under with fancy borders, to avoid transparent margins in your progress texture.

---

Texture2D texture_under 

- void set_under_texture(value: Texture2D)
- Texture2D get_under_texture()

Texture2D that draws under the progress bar. The bar's background.

---

Color tint_over = Color(1, 1, 1, 1) 

- void set_tint_over(value: Color)
- Color get_tint_over()

Multiplies the color of the bar's texture_over texture. The effect is similar to CanvasItem.modulate, except it only affects this specific texture instead of the entire node.

---

Color tint_progress = Color(1, 1, 1, 1) 

- void set_tint_progress(value: Color)
- Color get_tint_progress()

Multiplies the color of the bar's texture_progress texture.

---

Color tint_under = Color(1, 1, 1, 1) 

- void set_tint_under(value: Color)
- Color get_tint_under()

Multiplies the color of the bar's texture_under texture.

---

## Method Descriptions

int get_stretch_margin(margin: Side) const 

Returns the stretch margin with the specified index. See stretch_margin_bottom and related properties.

---

void set_stretch_margin(margin: Side, value: int) 

Sets the stretch margin with the specified index. See stretch_margin_bottom and related properties.
# TextureRect

Inherits: Control < CanvasItem < Node < Object

A control that displays a texture.

## Description

A control that displays a texture, for example an icon inside a GUI. The texture's placement can be controlled with the stretch_mode property. It can scale, tile, or stay centered inside its bounding rectangle.

## Tutorials

- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

ExpandMode | expand_mode | 0
bool | flip_h | false
bool | flip_v | false
MouseFilter | mouse_filter | 1 (overrides Control)
StretchMode | stretch_mode | 0
Texture2D | texture |

---

## Enumerations

enum ExpandMode
ExpandMode EXPAND_KEEP_SIZE = 0

The minimum size will be equal to texture size, i.e. TextureRect can't be smaller than the texture.

ExpandMode EXPAND_IGNORE_SIZE = 1

The size of the texture won't be considered for minimum size calculation, so the TextureRect can be shrunk down past the texture size.

ExpandMode EXPAND_FIT_WIDTH = 2

The height of the texture will be ignored. Minimum width will be equal to the current height. Useful for horizontal layouts, e.g. inside HBoxContainer.

ExpandMode EXPAND_FIT_WIDTH_PROPORTIONAL = 3

Same as EXPAND_FIT_WIDTH, but keeps texture's aspect ratio.

ExpandMode EXPAND_FIT_HEIGHT = 4

The width of the texture will be ignored. Minimum height will be equal to the current width. Useful for vertical layouts, e.g. inside VBoxContainer.

ExpandMode EXPAND_FIT_HEIGHT_PROPORTIONAL = 5

Same as EXPAND_FIT_HEIGHT, but keeps texture's aspect ratio.

---

enum StretchMode
StretchMode STRETCH_SCALE = 0

Scale to fit the node's bounding rectangle.

StretchMode STRETCH_TILE = 1

Tile inside the node's bounding rectangle.

Note: STRETCH_TILE mode is not supported for texture set to an AtlasTexture with non-zero AtlasTexture.margin.

StretchMode STRETCH_KEEP = 2

The texture keeps its original size and stays in the bounding rectangle's top-left corner.

StretchMode STRETCH_KEEP_CENTERED = 3

The texture keeps its original size and stays centered in the node's bounding rectangle.

StretchMode STRETCH_KEEP_ASPECT = 4

Scale the texture to fit the node's bounding rectangle, but maintain the texture's aspect ratio.

StretchMode STRETCH_KEEP_ASPECT_CENTERED = 5

Scale the texture to fit the node's bounding rectangle, center it and maintain its aspect ratio.

StretchMode STRETCH_KEEP_ASPECT_COVERED = 6

Scale the texture so that the shorter side fits the bounding rectangle. The other side clips to the node's limits.

---

## Property Descriptions

ExpandMode expand_mode = 0 

- void set_expand_mode(value: ExpandMode)
- ExpandMode get_expand_mode()

Experimental: Using EXPAND_FIT_WIDTH, EXPAND_FIT_WIDTH_PROPORTIONAL, EXPAND_FIT_HEIGHT, or EXPAND_FIT_HEIGHT_PROPORTIONAL may result in unstable behavior in some Container controls. This behavior may be re-evaluated and changed in the future.

Defines how minimum size is determined based on the texture's size.

---

bool flip_h = false 

- void set_flip_h(value: bool)
- bool is_flipped_h()

If true, texture is flipped horizontally.

---

bool flip_v = false 

- void set_flip_v(value: bool)
- bool is_flipped_v()

If true, texture is flipped vertically.

---

StretchMode stretch_mode = 0 

- void set_stretch_mode(value: StretchMode)
- StretchMode get_stretch_mode()

Controls the texture's behavior when resizing the node's bounding rectangle.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The node's Texture2D resource.
# TileMap

Deprecated: Use multiple TileMapLayer nodes instead. To convert a TileMap to a set of TileMapLayer nodes, open the TileMap bottom panel with the node selected, click the toolbox icon in the top-right corner and choose 'Extract TileMap layers as individual TileMapLayer nodes'.

Inherits: Node2D < CanvasItem < Node < Object

Node for 2D tile-based maps.

## Description

Node for 2D tile-based maps. Tilemaps use a TileSet which contain a list of tiles which are used to create grid-based maps. A TileMap may have several layers, layouting tiles on top of each other.

For performance reasons, all TileMap updates are batched at the end of a frame. Notably, this means that scene tiles from a TileSetScenesCollectionSource may be initialized after their parent. This is only queued when inside the scene tree.

To force an update earlier on, call update_internals().

Note: For performance and compatibility reasons, the coordinates serialized by TileMap are limited to 16-bit signed integers, i.e. the range for X and Y coordinates is from -32768 to 32767. When saving tile data, tiles outside this range are wrapped.

## Tutorials

- Using Tilemaps
- 2D Platformer Demo [https://godotengine.org/asset-library/asset/2727]
- 2D Isometric Demo [https://godotengine.org/asset-library/asset/2718]
- 2D Hexagonal Demo [https://godotengine.org/asset-library/asset/2717]
- 2D Grid-based Navigation with AStarGrid2D Demo [https://godotengine.org/asset-library/asset/2723]
- 2D Role Playing Game (RPG) Demo [https://godotengine.org/asset-library/asset/2729]
- 2D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2719]
- 2D Dynamic TileMap Layers Demo [https://godotengine.org/asset-library/asset/2713]

## Properties

bool | collision_animatable | false
VisibilityMode | collision_visibility_mode | 0
VisibilityMode | navigation_visibility_mode | 0
int | rendering_quadrant_size | 16
TileSet | tile_set |

## Methods

void | _tile_data_runtime_update(layer: int, coords: Vector2i, tile_data: TileData) virtual
bool | _use_tile_data_runtime_update(layer: int, coords: Vector2i) virtual
void | add_layer(to_position: int)
void | clear()
void | clear_layer(layer: int)
void | erase_cell(layer: int, coords: Vector2i)
void | fix_invalid_tiles()
void | force_update(layer: int = -1)
int | get_cell_alternative_tile(layer: int, coords: Vector2i, use_proxies: bool = false) const
Vector2i | get_cell_atlas_coords(layer: int, coords: Vector2i, use_proxies: bool = false) const
int | get_cell_source_id(layer: int, coords: Vector2i, use_proxies: bool = false) const
TileData | get_cell_tile_data(layer: int, coords: Vector2i, use_proxies: bool = false) const
Vector2i | get_coords_for_body_rid(body: RID)
int | get_layer_for_body_rid(body: RID)
Color | get_layer_modulate(layer: int) const
String | get_layer_name(layer: int) const
RID | get_layer_navigation_map(layer: int) const
int | get_layer_y_sort_origin(layer: int) const
int | get_layer_z_index(layer: int) const
int | get_layers_count() const
RID | get_navigation_map(layer: int) const
Vector2i | get_neighbor_cell(coords: Vector2i, neighbor: CellNeighbor) const
TileMapPattern | get_pattern(layer: int, coords_array: Array[Vector2i])
Array[Vector2i] | get_surrounding_cells(coords: Vector2i)
Array[Vector2i] | get_used_cells(layer: int) const
Array[Vector2i] | get_used_cells_by_id(layer: int, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = -1) const
Rect2i | get_used_rect() const
bool | is_cell_flipped_h(layer: int, coords: Vector2i, use_proxies: bool = false) const
bool | is_cell_flipped_v(layer: int, coords: Vector2i, use_proxies: bool = false) const
bool | is_cell_transposed(layer: int, coords: Vector2i, use_proxies: bool = false) const
bool | is_layer_enabled(layer: int) const
bool | is_layer_navigation_enabled(layer: int) const
bool | is_layer_y_sort_enabled(layer: int) const
Vector2i | local_to_map(local_position: Vector2) const
Vector2i | map_pattern(position_in_tilemap: Vector2i, coords_in_pattern: Vector2i, pattern: TileMapPattern)
Vector2 | map_to_local(map_position: Vector2i) const
void | move_layer(layer: int, to_position: int)
void | notify_runtime_tile_data_update(layer: int = -1)
void | remove_layer(layer: int)
void | set_cell(layer: int, coords: Vector2i, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = 0)
void | set_cells_terrain_connect(layer: int, cells: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true)
void | set_cells_terrain_path(layer: int, path: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true)
void | set_layer_enabled(layer: int, enabled: bool)
void | set_layer_modulate(layer: int, modulate: Color)
void | set_layer_name(layer: int, name: String)
void | set_layer_navigation_enabled(layer: int, enabled: bool)
void | set_layer_navigation_map(layer: int, map: RID)
void | set_layer_y_sort_enabled(layer: int, y_sort_enabled: bool)
void | set_layer_y_sort_origin(layer: int, y_sort_origin: int)
void | set_layer_z_index(layer: int, z_index: int)
void | set_navigation_map(layer: int, map: RID)
void | set_pattern(layer: int, position: Vector2i, pattern: TileMapPattern)
void | update_internals()

---

## Signals

changed() 

Emitted when the TileSet of this TileMap changes.

---

## Enumerations

enum VisibilityMode
VisibilityMode VISIBILITY_MODE_DEFAULT = 0

Use the debug settings to determine visibility.

VisibilityMode VISIBILITY_MODE_FORCE_HIDE = 2

Always hide.

VisibilityMode VISIBILITY_MODE_FORCE_SHOW = 1

Always show.

---

## Property Descriptions

bool collision_animatable = false 

- void set_collision_animatable(value: bool)
- bool is_collision_animatable()

If enabled, the TileMap will see its collisions synced to the physics tick and change its collision type from static to kinematic. This is required to create TileMap-based moving platform.

Note: Enabling collision_animatable may have a small performance impact, only do it if the TileMap is moving and has colliding tiles.

---

VisibilityMode collision_visibility_mode = 0 

- void set_collision_visibility_mode(value: VisibilityMode)
- VisibilityMode get_collision_visibility_mode()

Show or hide the TileMap's collision shapes. If set to VISIBILITY_MODE_DEFAULT, this depends on the show collision debug settings.

---

VisibilityMode navigation_visibility_mode = 0 

- void set_navigation_visibility_mode(value: VisibilityMode)
- VisibilityMode get_navigation_visibility_mode()

Show or hide the TileMap's navigation meshes. If set to VISIBILITY_MODE_DEFAULT, this depends on the show navigation debug settings.

---

int rendering_quadrant_size = 16 

- void set_rendering_quadrant_size(value: int)
- int get_rendering_quadrant_size()

The TileMap's quadrant size. A quadrant is a group of tiles to be drawn together on a single canvas item, for optimization purposes. rendering_quadrant_size defines the length of a square's side, in the map's coordinate system, that forms the quadrant. Thus, the default quadrant size groups together 16 * 16 = 256 tiles.

The quadrant size does not apply on Y-sorted layers, as tiles are grouped by Y position instead in that case.

Note: As quadrants are created according to the map's coordinate system, the quadrant's "square shape" might not look like square in the TileMap's local coordinate system.

---

TileSet tile_set 

- void set_tileset(value: TileSet)
- TileSet get_tileset()

The TileSet used by this TileMap. The textures, collisions, and additional behavior of all available tiles are stored here.

---

## Method Descriptions

void _tile_data_runtime_update(layer: int, coords: Vector2i, tile_data: TileData) virtual 

Called with a TileData object about to be used internally by the TileMap, allowing its modification at runtime.

This method is only called if _use_tile_data_runtime_update() is implemented and returns true for the given tile coords and layer.

Warning: The tile_data object's sub-resources are the same as the one in the TileSet. Modifying them might impact the whole TileSet. Instead, make sure to duplicate those resources.

Note: If the properties of tile_data object should change over time, use notify_runtime_tile_data_update() to notify the TileMap it needs an update.

---

bool _use_tile_data_runtime_update(layer: int, coords: Vector2i) virtual 

Should return true if the tile at coordinates coords on layer layer requires a runtime update.

Warning: Make sure this function only return true when needed. Any tile processed at runtime without a need for it will imply a significant performance penalty.

Note: If the result of this function should changed, use notify_runtime_tile_data_update() to notify the TileMap it needs an update.

---

void add_layer(to_position: int) 

Adds a layer at the given position to_position in the array. If to_position is negative, the position is counted from the end, with -1 adding the layer at the end of the array.

---

void clear() 

Clears all cells.

---

void clear_layer(layer: int) 

Clears all cells on the given layer.

If layer is negative, the layers are accessed from the last one.

---

void erase_cell(layer: int, coords: Vector2i) 

Erases the cell on layer layer at coordinates coords.

If layer is negative, the layers are accessed from the last one.

---

void fix_invalid_tiles() 

Clears cells that do not exist in the tileset.

---

void force_update(layer: int = -1) 

Deprecated: Use notify_runtime_tile_data_update() and/or update_internals() instead.

Forces the TileMap and the layer layer to update.

---

int get_cell_alternative_tile(layer: int, coords: Vector2i, use_proxies: bool = false) const 

Returns the tile alternative ID of the cell on layer layer at coords.

If use_proxies is false, ignores the TileSet's tile proxies, returning the raw alternative identifier. See TileSet.map_tile_proxy().

If layer is negative, the layers are accessed from the last one.

---

Vector2i get_cell_atlas_coords(layer: int, coords: Vector2i, use_proxies: bool = false) const 

Returns the tile atlas coordinates ID of the cell on layer layer at coordinates coords. Returns Vector2i(-1, -1) if the cell does not exist.

If use_proxies is false, ignores the TileSet's tile proxies, returning the raw atlas coordinate identifier. See TileSet.map_tile_proxy().

If layer is negative, the layers are accessed from the last one.

---

int get_cell_source_id(layer: int, coords: Vector2i, use_proxies: bool = false) const 

Returns the tile source ID of the cell on layer layer at coordinates coords. Returns -1 if the cell does not exist.

If use_proxies is false, ignores the TileSet's tile proxies, returning the raw source identifier. See TileSet.map_tile_proxy().

If layer is negative, the layers are accessed from the last one.

---

TileData get_cell_tile_data(layer: int, coords: Vector2i, use_proxies: bool = false) const 

Returns the TileData object associated with the given cell, or null if the cell does not exist or is not a TileSetAtlasSource.

If layer is negative, the layers are accessed from the last one.

```gdscript
func get_clicked_tile_power():
    var clicked_cell = tile_map.local_to_map(tile_map.get_local_mouse_position())
    var data = tile_map.get_cell_tile_data(0, clicked_cell)
    if data:
        return data.get_custom_data("power")
    else:
        return 0
```

If use_proxies is false, ignores the TileSet's tile proxies. See TileSet.map_tile_proxy().

---

Vector2i get_coords_for_body_rid(body: RID) 

Returns the coordinates of the tile for given physics body RID. Such RID can be retrieved from KinematicCollision2D.get_collider_rid(), when colliding with a tile.

---

int get_layer_for_body_rid(body: RID) 

Returns the tilemap layer of the tile for given physics body RID. Such RID can be retrieved from KinematicCollision2D.get_collider_rid(), when colliding with a tile.

---

Color get_layer_modulate(layer: int) const 

Returns a TileMap layer's modulate.

If layer is negative, the layers are accessed from the last one.

---

String get_layer_name(layer: int) const 

Returns a TileMap layer's name.

If layer is negative, the layers are accessed from the last one.

---

RID get_layer_navigation_map(layer: int) const 

Returns the RID of the NavigationServer2D navigation map assigned to the specified TileMap layer layer.

By default the TileMap uses the default World2D navigation map for the first TileMap layer. For each additional TileMap layer a new navigation map is created for the additional layer.

In order to make NavigationAgent2D switch between TileMap layer navigation maps use NavigationAgent2D.set_navigation_map() with the navigation map received from get_layer_navigation_map().

If layer is negative, the layers are accessed from the last one.

---

int get_layer_y_sort_origin(layer: int) const 

Returns a TileMap layer's Y sort origin.

If layer is negative, the layers are accessed from the last one.

---

int get_layer_z_index(layer: int) const 

Returns a TileMap layer's Z-index value.

If layer is negative, the layers are accessed from the last one.

---

int get_layers_count() const 

Returns the number of layers in the TileMap.

---

RID get_navigation_map(layer: int) const 

Deprecated: Use get_layer_navigation_map() instead.

Returns the RID of the NavigationServer2D navigation map assigned to the specified TileMap layer layer.

---

Vector2i get_neighbor_cell(coords: Vector2i, neighbor: CellNeighbor) const 

Returns the neighboring cell to the one at coordinates coords, identified by the neighbor direction. This method takes into account the different layouts a TileMap can take.

---

TileMapPattern get_pattern(layer: int, coords_array: Array[Vector2i]) 

Creates a new TileMapPattern from the given layer and set of cells.

If layer is negative, the layers are accessed from the last one.

---

Array[Vector2i] get_surrounding_cells(coords: Vector2i) 

Returns the list of all neighbourings cells to the one at coords.

---

Array[Vector2i] get_used_cells(layer: int) const 

Returns a Vector2i array with the positions of all cells containing a tile in the given layer. A cell is considered empty if its source identifier equals -1, its atlas coordinates identifiers is Vector2(-1, -1) and its alternative identifier is -1.

If layer is negative, the layers are accessed from the last one.

---

Array[Vector2i] get_used_cells_by_id(layer: int, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = -1) const 

Returns a Vector2i array with the positions of all cells containing a tile in the given layer. Tiles may be filtered according to their source (source_id), their atlas coordinates (atlas_coords) or alternative id (alternative_tile).

If a parameter has its value set to the default one, this parameter is not used to filter a cell. Thus, if all parameters have their respective default value, this method returns the same result as get_used_cells().

A cell is considered empty if its source identifier equals -1, its atlas coordinates identifiers is Vector2(-1, -1) and its alternative identifier is -1.

If layer is negative, the layers are accessed from the last one.

---

Rect2i get_used_rect() const 

Returns a rectangle enclosing the used (non-empty) tiles of the map, including all layers.

---

bool is_cell_flipped_h(layer: int, coords: Vector2i, use_proxies: bool = false) const 

Returns true if the cell on layer layer at coordinates coords is flipped horizontally. The result is valid only for atlas sources.

---

bool is_cell_flipped_v(layer: int, coords: Vector2i, use_proxies: bool = false) const 

Returns true if the cell on layer layer at coordinates coords is flipped vertically. The result is valid only for atlas sources.

---

bool is_cell_transposed(layer: int, coords: Vector2i, use_proxies: bool = false) const 

Returns true if the cell on layer layer at coordinates coords is transposed. The result is valid only for atlas sources.

---

bool is_layer_enabled(layer: int) const 

Returns if a layer is enabled.

If layer is negative, the layers are accessed from the last one.

---

bool is_layer_navigation_enabled(layer: int) const 

Returns if a layer's built-in navigation regions generation is enabled.

---

bool is_layer_y_sort_enabled(layer: int) const 

Returns if a layer Y-sorts its tiles.

If layer is negative, the layers are accessed from the last one.

---

Vector2i local_to_map(local_position: Vector2) const 

Returns the map coordinates of the cell containing the given local_position. If local_position is in global coordinates, consider using Node2D.to_local() before passing it to this method. See also map_to_local().

---

Vector2i map_pattern(position_in_tilemap: Vector2i, coords_in_pattern: Vector2i, pattern: TileMapPattern) 

Returns for the given coordinate coords_in_pattern in a TileMapPattern the corresponding cell coordinates if the pattern was pasted at the position_in_tilemap coordinates (see set_pattern()). This mapping is required as in half-offset tile shapes, the mapping might not work by calculating position_in_tile_map + coords_in_pattern.

---

Vector2 map_to_local(map_position: Vector2i) const 

Returns the centered position of a cell in the TileMap's local coordinate space. To convert the returned value into global coordinates, use Node2D.to_global(). See also local_to_map().

Note: This may not correspond to the visual position of the tile, i.e. it ignores the TileData.texture_origin property of individual tiles.

---

void move_layer(layer: int, to_position: int) 

Moves the layer at index layer to the given position to_position in the array.

---

void notify_runtime_tile_data_update(layer: int = -1) 

Notifies the TileMap node that calls to _use_tile_data_runtime_update() or _tile_data_runtime_update() will lead to different results. This will thus trigger a TileMap update.

If layer is provided, only notifies changes for the given layer. Providing the layer argument (when applicable) is usually preferred for performance reasons.

Warning: Updating the TileMap is computationally expensive and may impact performance. Try to limit the number of calls to this function to avoid unnecessary update.

Note: This does not trigger a direct update of the TileMap, the update will be done at the end of the frame as usual (unless you call update_internals()).

---

void remove_layer(layer: int) 

Removes the layer at index layer.

---

void set_cell(layer: int, coords: Vector2i, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = 0) 

Sets the tile identifiers for the cell on layer layer at coordinates coords. Each tile of the TileSet is identified using three parts:

- The source identifier source_id identifies a TileSetSource identifier. See TileSet.set_source_id(),
- The atlas coordinates identifier atlas_coords identifies a tile coordinates in the atlas (if the source is a TileSetAtlasSource). For TileSetScenesCollectionSource it should always be Vector2i(0, 0)),
- The alternative tile identifier alternative_tile identifies a tile alternative in the atlas (if the source is a TileSetAtlasSource), and the scene for a TileSetScenesCollectionSource.

If source_id is set to -1, atlas_coords to Vector2i(-1, -1) or alternative_tile to -1, the cell will be erased. An erased cell gets all its identifiers automatically set to their respective invalid values, namely -1, Vector2i(-1, -1) and -1.

If layer is negative, the layers are accessed from the last one.

---

void set_cells_terrain_connect(layer: int, cells: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true) 

Update all the cells in the cells coordinates array so that they use the given terrain for the given terrain_set. If an updated cell has the same terrain as one of its neighboring cells, this function tries to join the two. This function might update neighboring tiles if needed to create correct terrain transitions.

If ignore_empty_terrains is true, empty terrains will be ignored when trying to find the best fitting tile for the given terrain constraints.

If layer is negative, the layers are accessed from the last one.

Note: To work correctly, this method requires the TileMap's TileSet to have terrains set up with all required terrain combinations. Otherwise, it may produce unexpected results.

---

void set_cells_terrain_path(layer: int, path: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true) 

Update all the cells in the path coordinates array so that they use the given terrain for the given terrain_set. The function will also connect two successive cell in the path with the same terrain. This function might update neighboring tiles if needed to create correct terrain transitions.

If ignore_empty_terrains is true, empty terrains will be ignored when trying to find the best fitting tile for the given terrain constraints.

If layer is negative, the layers are accessed from the last one.

Note: To work correctly, this method requires the TileMap's TileSet to have terrains set up with all required terrain combinations. Otherwise, it may produce unexpected results.

---

void set_layer_enabled(layer: int, enabled: bool) 

Enables or disables the layer layer. A disabled layer is not processed at all (no rendering, no physics, etc.).

If layer is negative, the layers are accessed from the last one.

---

void set_layer_modulate(layer: int, modulate: Color) 

Sets a layer's color. It will be multiplied by tile's color and TileMap's modulate.

If layer is negative, the layers are accessed from the last one.

---

void set_layer_name(layer: int, name: String) 

Sets a layer's name. This is mostly useful in the editor.

If layer is negative, the layers are accessed from the last one.

---

void set_layer_navigation_enabled(layer: int, enabled: bool) 

Enables or disables a layer's built-in navigation regions generation. Disable this if you need to bake navigation regions from a TileMap using a NavigationRegion2D node.

---

void set_layer_navigation_map(layer: int, map: RID) 

Assigns map as a NavigationServer2D navigation map for the specified TileMap layer layer.

By default the TileMap uses the default World2D navigation map for the first TileMap layer. For each additional TileMap layer a new navigation map is created for the additional layer.

In order to make NavigationAgent2D switch between TileMap layer navigation maps use NavigationAgent2D.set_navigation_map() with the navigation map received from get_layer_navigation_map().

If layer is negative, the layers are accessed from the last one.

---

void set_layer_y_sort_enabled(layer: int, y_sort_enabled: bool) 

Enables or disables a layer's Y-sorting. If a layer is Y-sorted, the layer will behave as a CanvasItem node where each of its tile gets Y-sorted.

Y-sorted layers should usually be on different Z-index values than not Y-sorted layers, otherwise, each of those layer will be Y-sorted as whole with the Y-sorted one. This is usually an undesired behavior.

If layer is negative, the layers are accessed from the last one.

---

void set_layer_y_sort_origin(layer: int, y_sort_origin: int) 

Sets a layer's Y-sort origin value. This Y-sort origin value is added to each tile's Y-sort origin value.

This allows, for example, to fake a different height level on each layer. This can be useful for top-down view games.

If layer is negative, the layers are accessed from the last one.

---

void set_layer_z_index(layer: int, z_index: int) 

Sets a layers Z-index value. This Z-index is added to each tile's Z-index value.

If layer is negative, the layers are accessed from the last one.

---

void set_navigation_map(layer: int, map: RID) 

Deprecated: Use set_layer_navigation_map() instead.

Assigns map as a NavigationServer2D navigation map for the specified TileMap layer layer.

---

void set_pattern(layer: int, position: Vector2i, pattern: TileMapPattern) 

Paste the given TileMapPattern at the given position and layer in the tile map.

If layer is negative, the layers are accessed from the last one.

---

void update_internals() 

Triggers a direct update of the TileMap. Usually, calling this function is not needed, as TileMap node updates automatically when one of its properties or cells is modified.

However, for performance reasons, those updates are batched and delayed to the end of the frame. Calling this function will force the TileMap to update right away instead.

Warning: Updating the TileMap is computationally expensive and may impact performance. Try to limit the number of updates and how many tiles they impact.
# TileMapLayer

Inherits: Node2D < CanvasItem < Node < Object

Node for 2D tile-based maps.

## Description

Node for 2D tile-based maps. A TileMapLayer uses a TileSet which contain a list of tiles which are used to create grid-based maps. Unlike the TileMap node, which is deprecated, TileMapLayer has only one layer of tiles. You can use several TileMapLayer to achieve the same result as a TileMap node.

For performance reasons, all TileMap updates are batched at the end of a frame. Notably, this means that scene tiles from a TileSetScenesCollectionSource are initialized after their parent. This is only queued when inside the scene tree.

To force an update earlier on, call update_internals().

Note: For performance and compatibility reasons, the coordinates serialized by TileMapLayer are limited to 16-bit signed integers, i.e. the range for X and Y coordinates is from -32768 to 32767. When saving tile data, tiles outside this range are wrapped.

## Tutorials

- Using Tilemaps
- 2D Platformer Demo [https://godotengine.org/asset-library/asset/2727]
- 2D Isometric Demo [https://godotengine.org/asset-library/asset/2718]
- 2D Hexagonal Demo [https://godotengine.org/asset-library/asset/2717]
- 2D Grid-based Navigation with AStarGrid2D Demo [https://godotengine.org/asset-library/asset/2723]
- 2D Role Playing Game (RPG) Demo [https://godotengine.org/asset-library/asset/2729]
- 2D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2719]
- 2D Dynamic TileMap Layers Demo [https://godotengine.org/asset-library/asset/2713]

## Properties

bool | collision_enabled | true
DebugVisibilityMode | collision_visibility_mode | 0
bool | enabled | true
bool | navigation_enabled | true
DebugVisibilityMode | navigation_visibility_mode | 0
bool | occlusion_enabled | true
int | physics_quadrant_size | 16
int | rendering_quadrant_size | 16
PackedByteArray | tile_map_data | PackedByteArray()
TileSet | tile_set |
bool | use_kinematic_bodies | false
bool | x_draw_order_reversed | false
int | y_sort_origin | 0

## Methods

void | _tile_data_runtime_update(coords: Vector2i, tile_data: TileData) virtual
void | _update_cells(coords: Array[Vector2i], forced_cleanup: bool) virtual
bool | _use_tile_data_runtime_update(coords: Vector2i) virtual
void | clear()
void | erase_cell(coords: Vector2i)
void | fix_invalid_tiles()
int | get_cell_alternative_tile(coords: Vector2i) const
Vector2i | get_cell_atlas_coords(coords: Vector2i) const
int | get_cell_source_id(coords: Vector2i) const
TileData | get_cell_tile_data(coords: Vector2i) const
Vector2i | get_coords_for_body_rid(body: RID) const
RID | get_navigation_map() const
Vector2i | get_neighbor_cell(coords: Vector2i, neighbor: CellNeighbor) const
TileMapPattern | get_pattern(coords_array: Array[Vector2i])
Array[Vector2i] | get_surrounding_cells(coords: Vector2i)
Array[Vector2i] | get_used_cells() const
Array[Vector2i] | get_used_cells_by_id(source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = -1) const
Rect2i | get_used_rect() const
bool | has_body_rid(body: RID) const
bool | is_cell_flipped_h(coords: Vector2i) const
bool | is_cell_flipped_v(coords: Vector2i) const
bool | is_cell_transposed(coords: Vector2i) const
Vector2i | local_to_map(local_position: Vector2) const
Vector2i | map_pattern(position_in_tilemap: Vector2i, coords_in_pattern: Vector2i, pattern: TileMapPattern)
Vector2 | map_to_local(map_position: Vector2i) const
void | notify_runtime_tile_data_update()
void | set_cell(coords: Vector2i, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = 0)
void | set_cells_terrain_connect(cells: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true)
void | set_cells_terrain_path(path: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true)
void | set_navigation_map(map: RID)
void | set_pattern(position: Vector2i, pattern: TileMapPattern)
void | update_internals()

---

## Signals

changed() 

Emitted when this TileMapLayer's properties changes. This includes modified cells, properties, or changes made to its assigned TileSet.

Note: This signal may be emitted very often when batch-modifying a TileMapLayer. Avoid executing complex processing in a connected function, and consider delaying it to the end of the frame instead (i.e. calling Object.call_deferred()).

---

## Enumerations

enum DebugVisibilityMode
DebugVisibilityMode DEBUG_VISIBILITY_MODE_DEFAULT = 0

Hide the collisions or navigation debug shapes in the editor, and use the debug settings to determine their visibility in game (i.e. SceneTree.debug_collisions_hint or SceneTree.debug_navigation_hint).

DebugVisibilityMode DEBUG_VISIBILITY_MODE_FORCE_HIDE = 2

Always hide the collisions or navigation debug shapes.

DebugVisibilityMode DEBUG_VISIBILITY_MODE_FORCE_SHOW = 1

Always show the collisions or navigation debug shapes.

---

## Property Descriptions

bool collision_enabled = true 

- void set_collision_enabled(value: bool)
- bool is_collision_enabled()

Enable or disable collisions.

---

DebugVisibilityMode collision_visibility_mode = 0 

- void set_collision_visibility_mode(value: DebugVisibilityMode)
- DebugVisibilityMode get_collision_visibility_mode()

Show or hide the TileMapLayer's collision shapes. If set to DEBUG_VISIBILITY_MODE_DEFAULT, this depends on the show collision debug settings.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

If false, disables this TileMapLayer completely (rendering, collision, navigation, scene tiles, etc.)

---

bool navigation_enabled = true 

- void set_navigation_enabled(value: bool)
- bool is_navigation_enabled()

If true, navigation regions are enabled.

---

DebugVisibilityMode navigation_visibility_mode = 0 

- void set_navigation_visibility_mode(value: DebugVisibilityMode)
- DebugVisibilityMode get_navigation_visibility_mode()

Show or hide the TileMapLayer's navigation meshes. If set to DEBUG_VISIBILITY_MODE_DEFAULT, this depends on the show navigation debug settings.

---

bool occlusion_enabled = true 

- void set_occlusion_enabled(value: bool)
- bool is_occlusion_enabled()

Enable or disable light occlusion.

---

int physics_quadrant_size = 16 

- void set_physics_quadrant_size(value: int)
- int get_physics_quadrant_size()

The TileMapLayer's physics quadrant size. Within a physics quadrant, cells with similar physics properties are grouped together and their collision shapes get merged. physics_quadrant_size defines the length of a square's side, in the map's coordinate system, that forms the quadrant. Thus, the default quadrant size groups together 16 * 16 = 256 tiles.

Note: As quadrants are created according to the map's coordinate system, the quadrant's "square shape" might not look like square in the TileMapLayer's local coordinate system.

Note: This impacts the value returned by get_coords_for_body_rid(). Higher values will make that function less precise. To get the exact cell coordinates, you need to set physics_quadrant_size to 1, which disables physics chunking.

---

int rendering_quadrant_size = 16 

- void set_rendering_quadrant_size(value: int)
- int get_rendering_quadrant_size()

The TileMapLayer's rendering quadrant size. A quadrant is a group of tiles to be drawn together on a single canvas item, for optimization purposes. rendering_quadrant_size defines the length of a square's side, in the map's coordinate system, that forms the quadrant. Thus, the default quadrant size groups together 16 * 16 = 256 tiles.

The quadrant size does not apply on a Y-sorted TileMapLayer, as tiles are grouped by Y position instead in that case.

Note: As quadrants are created according to the map's coordinate system, the quadrant's "square shape" might not look like square in the TileMapLayer's local coordinate system.

---

PackedByteArray tile_map_data = PackedByteArray() 

- void set_tile_map_data_from_array(value: PackedByteArray)
- PackedByteArray get_tile_map_data_as_array()

The raw tile map data as a byte array.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

TileSet tile_set 

- void set_tile_set(value: TileSet)
- TileSet get_tile_set()

The TileSet used by this layer. The textures, collisions, and additional behavior of all available tiles are stored here.

---

bool use_kinematic_bodies = false 

- void set_use_kinematic_bodies(value: bool)
- bool is_using_kinematic_bodies()

If true, this TileMapLayer collision shapes will be instantiated as kinematic bodies. This can be needed for moving TileMapLayer nodes (i.e. moving platforms).

---

bool x_draw_order_reversed = false 

- void set_x_draw_order_reversed(value: bool)
- bool is_x_draw_order_reversed()

If CanvasItem.y_sort_enabled is enabled, setting this to true will reverse the order the tiles are drawn on the X-axis.

---

int y_sort_origin = 0 

- void set_y_sort_origin(value: int)
- int get_y_sort_origin()

This Y-sort origin value is added to each tile's Y-sort origin value. This allows, for example, to fake a different height level. This can be useful for top-down view games.

---

## Method Descriptions

void _tile_data_runtime_update(coords: Vector2i, tile_data: TileData) virtual 

Called with a TileData object about to be used internally by the TileMapLayer, allowing its modification at runtime.

This method is only called if _use_tile_data_runtime_update() is implemented and returns true for the given tile coords.

Warning: The tile_data object's sub-resources are the same as the one in the TileSet. Modifying them might impact the whole TileSet. Instead, make sure to duplicate those resources.

Note: If the properties of tile_data object should change over time, use notify_runtime_tile_data_update() to notify the TileMapLayer it needs an update.

---

void _update_cells(coords: Array[Vector2i], forced_cleanup: bool) virtual 

Called when this TileMapLayer's cells need an internal update. This update may be caused from individual cells being modified or by a change in the tile_set (causing all cells to be queued for an update). The first call to this function is always for initializing all the TileMapLayer's cells. coords contains the coordinates of all modified cells, roughly in the order they were modified. forced_cleanup is true when the TileMapLayer's internals should be fully cleaned up. This is the case when:

- The layer is disabled;
- The layer is not visible;
- tile_set is set to null;
- The node is removed from the tree;
- The node is freed.

Note that any internal update happening while one of these conditions is verified is considered to be a "cleanup". See also update_internals().

Warning: Implementing this method may degrade the TileMapLayer's performance.

---

bool _use_tile_data_runtime_update(coords: Vector2i) virtual 

Should return true if the tile at coordinates coords requires a runtime update.

Warning: Make sure this function only returns true when needed. Any tile processed at runtime without a need for it will imply a significant performance penalty.

Note: If the result of this function should change, use notify_runtime_tile_data_update() to notify the TileMapLayer it needs an update.

---

void clear() 

Clears all cells.

---

void erase_cell(coords: Vector2i) 

Erases the cell at coordinates coords.

---

void fix_invalid_tiles() 

Clears cells containing tiles that do not exist in the tile_set.

---

int get_cell_alternative_tile(coords: Vector2i) const 

Returns the tile alternative ID of the cell at coordinates coords.

---

Vector2i get_cell_atlas_coords(coords: Vector2i) const 

Returns the tile atlas coordinates ID of the cell at coordinates coords. Returns Vector2i(-1, -1) if the cell does not exist.

---

int get_cell_source_id(coords: Vector2i) const 

Returns the tile source ID of the cell at coordinates coords. Returns -1 if the cell does not exist.

---

TileData get_cell_tile_data(coords: Vector2i) const 

Returns the TileData object associated with the given cell, or null if the cell does not exist or is not a TileSetAtlasSource.

```gdscript
func get_clicked_tile_power():
    var clicked_cell = tile_map_layer.local_to_map(tile_map_layer.get_local_mouse_position())
    var data = tile_map_layer.get_cell_tile_data(clicked_cell)
    if data:
        return data.get_custom_data("power")
    else:
        return 0
```

---

Vector2i get_coords_for_body_rid(body: RID) const 

Returns the coordinates of the physics quadrant (see physics_quadrant_size) for given physics body RID. Such an RID can be retrieved from KinematicCollision2D.get_collider_rid(), when colliding with a tile.

Note: Higher values of physics_quadrant_size will make this function less precise. To get the exact cell coordinates, you need to set physics_quadrant_size to 1, which disables physics chunking.

---

RID get_navigation_map() const 

Returns the RID of the NavigationServer2D navigation used by this TileMapLayer.

By default this returns the default World2D navigation map, unless a custom map was provided using set_navigation_map().

---

Vector2i get_neighbor_cell(coords: Vector2i, neighbor: CellNeighbor) const 

Returns the neighboring cell to the one at coordinates coords, identified by the neighbor direction. This method takes into account the different layouts a TileMap can take.

---

TileMapPattern get_pattern(coords_array: Array[Vector2i]) 

Creates and returns a new TileMapPattern from the given array of cells. See also set_pattern().

---

Array[Vector2i] get_surrounding_cells(coords: Vector2i) 

Returns the list of all neighboring cells to the one at coords. Any neighboring cell is one that is touching edges, so for a square cell 4 cells would be returned, for a hexagon 6 cells are returned.

---

Array[Vector2i] get_used_cells() const 

Returns a Vector2i array with the positions of all cells containing a tile. A cell is considered empty if its source identifier equals -1, its atlas coordinate identifier is Vector2(-1, -1) and its alternative identifier is -1.

---

Array[Vector2i] get_used_cells_by_id(source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = -1) const 

Returns a Vector2i array with the positions of all cells containing a tile. Tiles may be filtered according to their source (source_id), their atlas coordinates (atlas_coords), or alternative id (alternative_tile).

If a parameter has its value set to the default one, this parameter is not used to filter a cell. Thus, if all parameters have their respective default values, this method returns the same result as get_used_cells().

A cell is considered empty if its source identifier equals -1, its atlas coordinate identifier is Vector2(-1, -1) and its alternative identifier is -1.

---

Rect2i get_used_rect() const 

Returns a rectangle enclosing the used (non-empty) tiles of the map.

---

bool has_body_rid(body: RID) const 

Returns whether the provided body RID belongs to one of this TileMapLayer's cells.

---

bool is_cell_flipped_h(coords: Vector2i) const 

Returns true if the cell at coordinates coords is flipped horizontally. The result is valid only for atlas sources.

---

bool is_cell_flipped_v(coords: Vector2i) const 

Returns true if the cell at coordinates coords is flipped vertically. The result is valid only for atlas sources.

---

bool is_cell_transposed(coords: Vector2i) const 

Returns true if the cell at coordinates coords is transposed. The result is valid only for atlas sources.

---

Vector2i local_to_map(local_position: Vector2) const 

Returns the map coordinates of the cell containing the given local_position. If local_position is in global coordinates, consider using Node2D.to_local() before passing it to this method. See also map_to_local().

---

Vector2i map_pattern(position_in_tilemap: Vector2i, coords_in_pattern: Vector2i, pattern: TileMapPattern) 

Returns for the given coordinates coords_in_pattern in a TileMapPattern the corresponding cell coordinates if the pattern was pasted at the position_in_tilemap coordinates (see set_pattern()). This mapping is required as in half-offset tile shapes, the mapping might not work by calculating position_in_tile_map + coords_in_pattern.

---

Vector2 map_to_local(map_position: Vector2i) const 

Returns the centered position of a cell in the TileMapLayer's local coordinate space. To convert the returned value into global coordinates, use Node2D.to_global(). See also local_to_map().

Note: This may not correspond to the visual position of the tile, i.e. it ignores the TileData.texture_origin property of individual tiles.

---

void notify_runtime_tile_data_update() 

Notifies the TileMapLayer node that calls to _use_tile_data_runtime_update() or _tile_data_runtime_update() will lead to different results. This will thus trigger a TileMapLayer update.

Warning: Updating the TileMapLayer is computationally expensive and may impact performance. Try to limit the number of calls to this function to avoid unnecessary update.

Note: This does not trigger a direct update of the TileMapLayer, the update will be done at the end of the frame as usual (unless you call update_internals()).

---

void set_cell(coords: Vector2i, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = 0) 

Sets the tile identifiers for the cell at coordinates coords. Each tile of the TileSet is identified using three parts:

- The source identifier source_id identifies a TileSetSource identifier. See TileSet.set_source_id(),
- The atlas coordinate identifier atlas_coords identifies a tile coordinates in the atlas (if the source is a TileSetAtlasSource). For TileSetScenesCollectionSource it should always be Vector2i(0, 0),
- The alternative tile identifier alternative_tile identifies a tile alternative in the atlas (if the source is a TileSetAtlasSource), and the scene for a TileSetScenesCollectionSource.

If source_id is set to -1, atlas_coords to Vector2i(-1, -1), or alternative_tile to -1, the cell will be erased. An erased cell gets all its identifiers automatically set to their respective invalid values, namely -1, Vector2i(-1, -1) and -1.

---

void set_cells_terrain_connect(cells: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true) 

Update all the cells in the cells coordinates array so that they use the given terrain for the given terrain_set. If an updated cell has the same terrain as one of its neighboring cells, this function tries to join the two. This function might update neighboring tiles if needed to create correct terrain transitions.

If ignore_empty_terrains is true, empty terrains will be ignored when trying to find the best fitting tile for the given terrain constraints.

Note: To work correctly, this method requires the TileMapLayer's TileSet to have terrains set up with all required terrain combinations. Otherwise, it may produce unexpected results.

---

void set_cells_terrain_path(path: Array[Vector2i], terrain_set: int, terrain: int, ignore_empty_terrains: bool = true) 

Update all the cells in the path coordinates array so that they use the given terrain for the given terrain_set. The function will also connect two successive cell in the path with the same terrain. This function might update neighboring tiles if needed to create correct terrain transitions.

If ignore_empty_terrains is true, empty terrains will be ignored when trying to find the best fitting tile for the given terrain constraints.

Note: To work correctly, this method requires the TileMapLayer's TileSet to have terrains set up with all required terrain combinations. Otherwise, it may produce unexpected results.

---

void set_navigation_map(map: RID) 

Sets a custom map as a NavigationServer2D navigation map. If not set, uses the default World2D navigation map instead.

---

void set_pattern(position: Vector2i, pattern: TileMapPattern) 

Pastes the TileMapPattern at the given position in the tile map. See also get_pattern().

---

void update_internals() 

Triggers a direct update of the TileMapLayer. Usually, calling this function is not needed, as TileMapLayer node updates automatically when one of its properties or cells is modified.

However, for performance reasons, those updates are batched and delayed to the end of the frame. Calling this function will force the TileMapLayer to update right away instead.

Warning: Updating the TileMapLayer is computationally expensive and may impact performance. Try to limit the number of updates and how many tiles they impact.
# Timer

Inherits: Node < Object

A countdown timer.

## Description

The Timer node is a countdown timer and is the simplest way to handle time-based logic in the engine. When a timer reaches the end of its wait_time, it will emit the timeout signal.

After a timer enters the scene tree, it can be manually started with start(). A timer node is also started automatically if autostart is true.

Without requiring much code, a timer node can be added and configured in the editor. The timeout signal it emits can also be connected through the Signals dock in the editor:

```gdscript
func _on_timer_timeout():
    print("Time to attack!")
```

Note: To create a one-shot timer without instantiating a node, use SceneTree.create_timer().

Note: Timers are affected by Engine.time_scale unless ignore_time_scale is true. The higher the time scale, the sooner timers will end. How often a timer processes may depend on the framerate or Engine.physics_ticks_per_second.

## Tutorials

- 2D Dodge The Creeps Demo [https://godotengine.org/asset-library/asset/2712]

## Properties

bool | autostart | false
bool | ignore_time_scale | false
bool | one_shot | false
bool | paused |
TimerProcessCallback | process_callback | 1
float | time_left |
float | wait_time | 1.0

## Methods

bool | is_stopped() const
void | start(time_sec: float = -1)
void | stop()

---

## Signals

timeout() 

Emitted when the timer reaches the end.

---

## Enumerations

enum TimerProcessCallback
TimerProcessCallback TIMER_PROCESS_PHYSICS = 0

Update the timer every physics process frame (see Node.NOTIFICATION_INTERNAL_PHYSICS_PROCESS).

TimerProcessCallback TIMER_PROCESS_IDLE = 1

Update the timer every process (rendered) frame (see Node.NOTIFICATION_INTERNAL_PROCESS).

---

## Property Descriptions

bool autostart = false 

- void set_autostart(value: bool)
- bool has_autostart()

If true, the timer will start immediately when it enters the scene tree.

Note: After the timer enters the tree, this property is automatically set to false.

Note: This property does nothing when the timer is running in the editor.

---

bool ignore_time_scale = false 

- void set_ignore_time_scale(value: bool)
- bool is_ignoring_time_scale()

If true, the timer will ignore Engine.time_scale and update with the real, elapsed time.

---

bool one_shot = false 

- void set_one_shot(value: bool)
- bool is_one_shot()

If true, the timer will stop after reaching the end. Otherwise, as by default, the timer will automatically restart.

---

bool paused 

- void set_paused(value: bool)
- bool is_paused()

If true, the timer is paused. A paused timer does not process until this property is set back to false, even when start() is called. See also stop().

---

TimerProcessCallback process_callback = 1 

- void set_timer_process_callback(value: TimerProcessCallback)
- TimerProcessCallback get_timer_process_callback()

Specifies when the timer is updated during the main loop.

---

float time_left 

- float get_time_left()

The timer's remaining time in seconds. This is always 0 if the timer is stopped.

Note: This property is read-only and cannot be modified. It is based on wait_time.

---

float wait_time = 1.0 

- void set_wait_time(value: float)
- float get_wait_time()

The time required for the timer to end, in seconds. This property can also be set every time start() is called.

Note: Timers can only process once per physics or process frame (depending on the process_callback). An unstable framerate may cause the timer to end inconsistently, which is especially noticeable if the wait time is lower than roughly 0.05 seconds. For very short timers, it is recommended to write your own code instead of using a Timer node. Timers are also affected by Engine.time_scale.

---

## Method Descriptions

bool is_stopped() const 

Returns true if the timer is stopped or has not started.

---

void start(time_sec: float = -1) 

Starts the timer, or resets the timer if it was started already. Fails if the timer is not inside the scene tree. If time_sec is greater than 0, this value is used for the wait_time.

Note: This method does not resume a paused timer. See paused.

---

void stop() 

Stops the timer. See also paused. Unlike start(), this can safely be called if the timer is not inside the scene tree.

Note: Calling stop() does not emit the timeout signal, as the timer is not considered to have timed out. If this is desired, use $Timer.timeout.emit() after calling stop() to manually emit the signal.
# TouchScreenButton

Inherits: Node2D < CanvasItem < Node < Object

Button for touch screen devices for gameplay use.

## Description

TouchScreenButton allows you to create on-screen buttons for touch devices. It's intended for gameplay use, such as a unit you have to touch to move. Unlike Button, TouchScreenButton supports multitouch out of the box. Several TouchScreenButtons can be pressed at the same time with touch input.

This node inherits from Node2D. Unlike with Control nodes, you cannot set anchors on it. If you want to create menus or user interfaces, you may want to use Button nodes instead. To make button nodes react to touch events, you can enable ProjectSettings.input_devices/pointing/emulate_mouse_from_touch in the Project Settings.

You can configure TouchScreenButton to be visible only on touch devices, helping you develop your game both for desktop and mobile devices.

## Properties

String | action | ""
BitMap | bitmask |
bool | passby_press | false
Shape2D | shape |
bool | shape_centered | true
bool | shape_visible | true
Texture2D | texture_normal |
Texture2D | texture_pressed |
VisibilityMode | visibility_mode | 0

## Methods

bool | is_pressed() const

---

## Signals

pressed() 

Emitted when the button is pressed (down).

---

released() 

Emitted when the button is released (up).

---

## Enumerations

enum VisibilityMode
VisibilityMode VISIBILITY_ALWAYS = 0

Always visible.

VisibilityMode VISIBILITY_TOUCHSCREEN_ONLY = 1

Visible on touch screens only.

---

## Property Descriptions

String action = "" 

- void set_action(value: String)
- String get_action()

The button's action. Actions can be handled with InputEventAction.

---

BitMap bitmask 

- void set_bitmask(value: BitMap)
- BitMap get_bitmask()

The button's bitmask.

---

bool passby_press = false 

- void set_passby_press(value: bool)
- bool is_passby_press_enabled()

If true, the pressed and released signals are emitted whenever a pressed finger goes in and out of the button, even if the pressure started outside the active area of the button.

Note: This is a "pass-by" (not "bypass") press mode.

---

Shape2D shape 

- void set_shape(value: Shape2D)
- Shape2D get_shape()

The button's shape.

---

bool shape_centered = true 

- void set_shape_centered(value: bool)
- bool is_shape_centered()

If true, the button's shape is centered in the provided texture. If no texture is used, this property has no effect.

---

bool shape_visible = true 

- void set_shape_visible(value: bool)
- bool is_shape_visible()

If true, the button's shape is visible in the editor.

---

Texture2D texture_normal 

- void set_texture_normal(value: Texture2D)
- Texture2D get_texture_normal()

The button's texture for the normal state.

---

Texture2D texture_pressed 

- void set_texture_pressed(value: Texture2D)
- Texture2D get_texture_pressed()

The button's texture for the pressed state.

---

VisibilityMode visibility_mode = 0 

- void set_visibility_mode(value: VisibilityMode)
- VisibilityMode get_visibility_mode()

The button's visibility mode.

---

## Method Descriptions

bool is_pressed() const 

Returns true if this button is currently pressed.
# Tree

Inherits: Control < CanvasItem < Node < Object

A control used to show a set of internal TreeItems in a hierarchical structure.

## Description

A control used to show a set of internal TreeItems in a hierarchical structure. The tree items can be selected, expanded and collapsed. The tree can have multiple columns with custom controls like LineEdits, buttons and popups. It can be useful for structured displays and interactions.

Trees are built via code, using TreeItem objects to create the structure. They have a single root, but multiple roots can be simulated with hide_root:

```
func _ready():
    var tree = Tree.new()
    var root = tree.create_item()
    tree.hide_root = true
    var child1 = tree.create_item(root)
    var child2 = tree.create_item(root)
    var subchild1 = tree.create_item(child1)
    subchild1.set_text(0, "Subchild1")
```

```
public override void _Ready()
{
    var tree = new Tree();
    TreeItem root = tree.CreateItem();
    tree.HideRoot = true;
    TreeItem child1 = tree.CreateItem(root);
    TreeItem child2 = tree.CreateItem(root);
    TreeItem subchild1 = tree.CreateItem(child1);
    subchild1.SetText(0, "Subchild1");
}
```

To iterate over all the TreeItem objects in a Tree object, use TreeItem.get_next() and TreeItem.get_first_child() after getting the root through get_root(). You can use Object.free() on a TreeItem to remove it from the Tree.

Incremental search: Like ItemList and PopupMenu, Tree supports searching within the list while the control is focused. Press a key that matches the first letter of an item's name to select the first item starting with the given letter. After that point, there are two ways to perform incremental search: 1) Press the same key again before the timeout duration to select the next item starting with the same letter. 2) Press letter keys that match the rest of the word before the timeout duration to match to select the item in question directly. Both of these actions will be reset to the beginning of the list if the timeout duration has passed since the last keystroke was registered. You can adjust the timeout duration by changing ProjectSettings.gui/timers/incremental_search_max_interval_msec.

## Properties

bool | allow_reselect | false
bool | allow_rmb_select | false
bool | allow_search | true
bool | auto_tooltip | true
bool | clip_contents | true (overrides Control)
bool | column_titles_visible | false
int | columns | 1
int | drop_mode_flags | 0
bool | enable_drag_unfolding | true
bool | enable_recursive_folding | true
FocusMode | focus_mode | 2 (overrides Control)
bool | hide_folding | false
bool | hide_root | false
ScrollHintMode | scroll_hint_mode | 0
bool | scroll_horizontal_enabled | true
bool | scroll_vertical_enabled | true
SelectMode | select_mode | 0
bool | tile_scroll_hint | false

## Methods

void | clear()
TreeItem | create_item(parent: TreeItem = null, index: int = -1)
void | deselect_all()
bool | edit_selected(force_edit: bool = false)
void | ensure_cursor_is_visible()
int | get_button_id_at_position(position: Vector2) const
int | get_column_at_position(position: Vector2) const
int | get_column_expand_ratio(column: int) const
String | get_column_title(column: int) const
HorizontalAlignment | get_column_title_alignment(column: int) const
TextDirection | get_column_title_direction(column: int) const
String | get_column_title_language(column: int) const
String | get_column_title_tooltip_text(column: int) const
int | get_column_width(column: int) const
RID | get_custom_drawing_canvas_item() const
Rect2 | get_custom_popup_rect() const
int | get_drop_section_at_position(position: Vector2) const
TreeItem | get_edited() const
int | get_edited_column() const
Rect2 | get_item_area_rect(item: TreeItem, column: int = -1, button_index: int = -1) const
TreeItem | get_item_at_position(position: Vector2) const
TreeItem | get_next_selected(from: TreeItem)
int | get_pressed_button() const
TreeItem | get_root() const
Vector2 | get_scroll() const
TreeItem | get_selected() const
int | get_selected_column() const
bool | is_column_clipping_content(column: int) const
bool | is_column_expanding(column: int) const
void | scroll_to_item(item: TreeItem, center_on_item: bool = false)
void | set_column_clip_content(column: int, enable: bool)
void | set_column_custom_minimum_width(column: int, min_width: int)
void | set_column_expand(column: int, expand: bool)
void | set_column_expand_ratio(column: int, ratio: int)
void | set_column_title(column: int, title: String)
void | set_column_title_alignment(column: int, title_alignment: HorizontalAlignment)
void | set_column_title_direction(column: int, direction: TextDirection)
void | set_column_title_language(column: int, language: String)
void | set_column_title_tooltip_text(column: int, tooltip_text: String)
void | set_selected(item: TreeItem, column: int)

## Theme Properties

Color | children_hl_line_color | Color(0.27, 0.27, 0.27, 1)
Color | custom_button_font_highlight | Color(0.95, 0.95, 0.95, 1)
Color | drop_on_item_color | Color(1, 1, 1, 1)
Color | drop_position_color | Color(1, 1, 1, 1)
Color | font_color | Color(0.7, 0.7, 0.7, 1)
Color | font_disabled_color | Color(0.875, 0.875, 0.875, 0.5)
Color | font_hovered_color | Color(0.95, 0.95, 0.95, 1)
Color | font_hovered_dimmed_color | Color(0.875, 0.875, 0.875, 1)
Color | font_hovered_selected_color | Color(1, 1, 1, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_selected_color | Color(1, 1, 1, 1)
Color | guide_color | Color(0.7, 0.7, 0.7, 0.25)
Color | parent_hl_line_color | Color(0.27, 0.27, 0.27, 1)
Color | relationship_line_color | Color(0.27, 0.27, 0.27, 1)
Color | scroll_hint_color | Color(0, 0, 0, 1)
Color | title_button_color | Color(0.875, 0.875, 0.875, 1)
int | button_margin | 4
int | check_h_separation | 4
int | children_hl_line_width | 1
int | dragging_unfold_wait_msec | 500
int | draw_guides | 1
int | draw_relationship_lines | 0
int | h_separation | 4
int | icon_h_separation | 4
int | icon_max_width | 0
int | inner_item_margin_bottom | 0
int | inner_item_margin_left | 0
int | inner_item_margin_right | 0
int | inner_item_margin_top | 0
int | item_margin | 16
int | outline_size | 0
int | parent_hl_line_margin | 0
int | parent_hl_line_width | 1
int | relationship_line_width | 1
int | scroll_border | 4
int | scroll_speed | 12
int | scrollbar_h_separation | 4
int | scrollbar_margin_bottom | -1
int | scrollbar_margin_left | -1
int | scrollbar_margin_right | -1
int | scrollbar_margin_top | -1
int | scrollbar_v_separation | 4
int | v_separation | 4
Font | font |
Font | title_button_font |
int | font_size |
int | title_button_font_size |
Texture2D | arrow |
Texture2D | arrow_collapsed |
Texture2D | arrow_collapsed_mirrored |
Texture2D | checked |
Texture2D | checked_disabled |
Texture2D | indeterminate |
Texture2D | indeterminate_disabled |
Texture2D | scroll_hint |
Texture2D | select_arrow |
Texture2D | unchecked |
Texture2D | unchecked_disabled |
Texture2D | updown |
StyleBox | button_hover |
StyleBox | button_pressed |
StyleBox | cursor |
StyleBox | cursor_unfocused |
StyleBox | custom_button |
StyleBox | custom_button_hover |
StyleBox | custom_button_pressed |
StyleBox | focus |
StyleBox | hovered |
StyleBox | hovered_dimmed |
StyleBox | hovered_selected |
StyleBox | hovered_selected_focus |
StyleBox | panel |
StyleBox | selected |
StyleBox | selected_focus |
StyleBox | title_button_hover |
StyleBox | title_button_normal |
StyleBox | title_button_pressed |

---

## Signals

button_clicked(item: TreeItem, column: int, id: int, mouse_button_index: int) 

Emitted when a button on the tree was pressed (see TreeItem.add_button()).

---

cell_selected() 

Emitted when a cell is selected.

---

check_propagated_to_item(item: TreeItem, column: int) 

Emitted when TreeItem.propagate_check() is called. Connect to this signal to process the items that are affected when TreeItem.propagate_check() is invoked. The order that the items affected will be processed is as follows: the item that invoked the method, children of that item, and finally parents of that item.

---

column_title_clicked(column: int, mouse_button_index: int) 

Emitted when a column's title is clicked with either @GlobalScope.MOUSE_BUTTON_LEFT or @GlobalScope.MOUSE_BUTTON_RIGHT.

---

custom_item_clicked(mouse_button_index: int) 

Emitted when an item with TreeItem.CELL_MODE_CUSTOM is clicked with a mouse button.

---

custom_popup_edited(arrow_clicked: bool) 

Emitted when a cell with the TreeItem.CELL_MODE_CUSTOM is clicked to be edited.

---

empty_clicked(click_position: Vector2, mouse_button_index: int) 

Emitted when a mouse button is clicked in the empty space of the tree.

---

item_activated() 

Emitted when an item is double-clicked, or selected with a ui_accept input event (e.g. using Enter or Space on the keyboard).

---

item_collapsed(item: TreeItem) 

Emitted when an item is expanded or collapsed by clicking on the folding arrow or through code.

Note: Despite its name, this signal is also emitted when an item is expanded.

---

item_edited() 

Emitted when an item is edited.

---

item_icon_double_clicked() 

Emitted when an item's icon is double-clicked. For a signal that emits when any part of the item is double-clicked, see item_activated.

---

item_mouse_selected(mouse_position: Vector2, mouse_button_index: int) 

Emitted when an item is selected with a mouse button.

---

item_selected() 

Emitted when an item is selected.

---

multi_selected(item: TreeItem, column: int, selected: bool) 

Emitted instead of item_selected if select_mode is set to SELECT_MULTI.

---

nothing_selected() 

Emitted when a left mouse button click does not select any item.

---

## Enumerations

enum SelectMode
SelectMode SELECT_SINGLE = 0

Allows selection of a single cell at a time. From the perspective of items, only a single item is allowed to be selected. And there is only one column selected in the selected item.

The focus cursor is always hidden in this mode, but it is positioned at the current selection, making the currently selected item the currently focused item.

SelectMode SELECT_ROW = 1

Allows selection of a single row at a time. From the perspective of items, only a single items is allowed to be selected. And all the columns are selected in the selected item.

The focus cursor is always hidden in this mode, but it is positioned at the first column of the current selection, making the currently selected item the currently focused item.

SelectMode SELECT_MULTI = 2

Allows selection of multiple cells at the same time. From the perspective of items, multiple items are allowed to be selected. And there can be multiple columns selected in each selected item.

The focus cursor is visible in this mode, the item or column under the cursor is not necessarily selected.

---

enum DropModeFlags
DropModeFlags DROP_MODE_DISABLED = 0

Disables all drop sections.

Note: This is the default flag, it has no effect when combined with other flags.

DropModeFlags DROP_MODE_ON_ITEM = 1

Enables the "on item" drop section. This drop section covers the entire item.

When combined with DROP_MODE_INBETWEEN, this drop section halves in height and stays centered vertically.

DropModeFlags DROP_MODE_INBETWEEN = 2

Enables "above item" and "below item" drop sections. The "above item" drop section covers the top half of the item, while the "below item" drop section covers the bottom half, and extends downward to the left of any children.

When combined with DROP_MODE_ON_ITEM, these drop sections halve in height and stay at the top and bottom respectively.

---

enum ScrollHintMode
ScrollHintMode SCROLL_HINT_MODE_DISABLED = 0

Scroll hints will never be shown.

ScrollHintMode SCROLL_HINT_MODE_BOTH = 1

Scroll hints will be shown at the top and bottom.

ScrollHintMode SCROLL_HINT_MODE_TOP = 2

Only the top scroll hint will be shown.

ScrollHintMode SCROLL_HINT_MODE_BOTTOM = 3

Only the bottom scroll hint will be shown.

---

## Property Descriptions

bool allow_reselect = false 

- void set_allow_reselect(value: bool)
- bool get_allow_reselect()

If true, the currently selected cell may be selected again.

---

bool allow_rmb_select = false 

- void set_allow_rmb_select(value: bool)
- bool get_allow_rmb_select()

If true, a right mouse button click can select items.

---

bool allow_search = true 

- void set_allow_search(value: bool)
- bool get_allow_search()

If true, allows navigating the Tree with letter keys through incremental search.

---

bool auto_tooltip = true 

- void set_auto_tooltip(value: bool)
- bool is_auto_tooltip_enabled()

If true, tree items with no tooltip assigned display their text as their tooltip. See also TreeItem.get_tooltip_text() and TreeItem.get_button_tooltip_text().

---

bool column_titles_visible = false 

- void set_column_titles_visible(value: bool)
- bool are_column_titles_visible()

If true, column titles are visible.

---

int columns = 1 

- void set_columns(value: int)
- int get_columns()

The number of columns.

Prints an error and does not allow setting the columns during mouse selection.

---

int drop_mode_flags = 0 

- void set_drop_mode_flags(value: int)
- int get_drop_mode_flags()

The drop mode as an OR combination of flags. See DropModeFlags constants. Once dropping is done, reverts to DROP_MODE_DISABLED. Setting this during Control._can_drop_data() is recommended.

This controls the drop sections, i.e. the decision and drawing of possible drop locations based on the mouse position.

---

bool enable_drag_unfolding = true 

- void set_enable_drag_unfolding(value: bool)
- bool is_drag_unfolding_enabled()

If true, tree items will unfold when hovered over during a drag-and-drop. The delay for when this happens is dictated by dragging_unfold_wait_msec.

---

bool enable_recursive_folding = true 

- void set_enable_recursive_folding(value: bool)
- bool is_recursive_folding_enabled()

If true, recursive folding is enabled for this Tree. Holding down Shift while clicking the fold arrow or using ui_right/ui_left shortcuts collapses or uncollapses the TreeItem and all its descendants.

---

bool hide_folding = false 

- void set_hide_folding(value: bool)
- bool is_folding_hidden()

If true, the folding arrow is hidden.

---

bool hide_root = false 

- void set_hide_root(value: bool)
- bool is_root_hidden()

If true, the tree's root is hidden.

---

ScrollHintMode scroll_hint_mode = 0 

- void set_scroll_hint_mode(value: ScrollHintMode)
- ScrollHintMode get_scroll_hint_mode()

The way which scroll hints (indicators that show that the content can still be scrolled in a certain direction) will be shown.

---

bool scroll_horizontal_enabled = true 

- void set_h_scroll_enabled(value: bool)
- bool is_h_scroll_enabled()

If true, enables horizontal scrolling.

---

bool scroll_vertical_enabled = true 

- void set_v_scroll_enabled(value: bool)
- bool is_v_scroll_enabled()

If true, enables vertical scrolling.

---

SelectMode select_mode = 0 

- void set_select_mode(value: SelectMode)
- SelectMode get_select_mode()

Allows single or multiple selection. See the SelectMode constants.

---

bool tile_scroll_hint = false 

- void set_tile_scroll_hint(value: bool)
- bool is_scroll_hint_tiled()

If true, the scroll hint texture will be tiled instead of stretched. See scroll_hint_mode.

---

## Method Descriptions

void clear() 

Clears the tree. This removes all items.

Prints an error and does not allow clearing the tree if called during mouse selection.

---

TreeItem create_item(parent: TreeItem = null, index: int = -1) 

Creates an item in the tree and adds it as a child of parent, which can be either a valid TreeItem or null.

If parent is null, the root item will be the parent, or the new item will be the root itself if the tree is empty.

The new item will be the index-th child of parent, or it will be the last child if there are not enough siblings.

Prints an error and returns null if called during mouse selection, or if the parent does not belong to this tree.

---

void deselect_all() 

Deselects all tree items (rows and columns). In SELECT_MULTI mode also removes selection cursor.

---

bool edit_selected(force_edit: bool = false) 

Edits the selected tree item as if it was clicked.

Either the item must be set editable with TreeItem.set_editable() or force_edit must be true.

Returns true if the item could be edited. Fails if no item is selected.

---

void ensure_cursor_is_visible() 

Makes the currently focused cell visible.

This will scroll the tree if necessary. In SELECT_ROW mode, this will not do horizontal scrolling, as all the cells in the selected row is focused logically.

Note: Despite the name of this method, the focus cursor itself is only visible in SELECT_MULTI mode.

---

int get_button_id_at_position(position: Vector2) const 

Returns the button ID at position, or -1 if no button is there.

---

int get_column_at_position(position: Vector2) const 

Returns the column index at position, or -1 if no item is there.

---

int get_column_expand_ratio(column: int) const 

Returns the expand ratio assigned to the column.

---

String get_column_title(column: int) const 

Returns the column's title.

---

HorizontalAlignment get_column_title_alignment(column: int) const 

Returns the column title alignment.

---

TextDirection get_column_title_direction(column: int) const 

Returns column title base writing direction.

---

String get_column_title_language(column: int) const 

Returns column title language code.

---

String get_column_title_tooltip_text(column: int) const 

Returns the column title's tooltip text.

---

int get_column_width(column: int) const 

Returns the column's width in pixels.

---

RID get_custom_drawing_canvas_item() const 

Returns the internal canvas item designated for custom drawing. See TreeItem.set_custom_draw_callback().

Note: This canvas item clears automatically on each Tree draw call.

---

Rect2 get_custom_popup_rect() const 

Returns the rectangle for custom popups. Helper to create custom cell controls that display a popup. See TreeItem.set_cell_mode().

---

int get_drop_section_at_position(position: Vector2) const 

Returns the drop section at position, as permitted by enabled DropModeFlags.

- -1 if the position is above the item. Typically used to insert as the item's previous sibling.
- 0 if the position is on the item. Typically used to insert as the item's last child.
- 1 if the position is below the item, when the item has no children. Typically used to insert as the item's next sibling. If the item does have children, this section is still reachable by hovering to the left of the item's collapse arrow, and below.
- 2 if the position is below the item, when the item has children. Typically used to insert as the item's first child.
- -100 if the position is not over any item, or no DropModeFlags are set.

See DropModeFlags for a description of each drop region. To get the item which the returned drop section refers to, use get_item_at_position().

---

TreeItem get_edited() const 

Returns the currently edited item. Can be used with item_edited to get the item that was modified.

```
func _ready():
    $Tree.item_edited.connect(on_Tree_item_edited)
func on_Tree_item_edited():
    print($Tree.get_edited()) # This item just got edited (e.g. checked).
```

```
public override void _Ready()
{
    GetNode("Tree").ItemEdited += OnTreeItemEdited;
}
public void OnTreeItemEdited()
{
    GD.Print(GetNode("Tree").GetEdited()); // This item just got edited (e.g. checked).
}
```

---

int get_edited_column() const 

Returns the column for the currently edited item.

---

Rect2 get_item_area_rect(item: TreeItem, column: int = -1, button_index: int = -1) const 

Returns the rectangle area for the specified TreeItem. If column is specified, only get the position and size of that column, otherwise get the rectangle containing all columns. If a button index is specified, the rectangle of that button will be returned.

---

TreeItem get_item_at_position(position: Vector2) const 

Returns the tree item at the specified position (relative to the tree origin position).

---

TreeItem get_next_selected(from: TreeItem) 

Returns the next selected TreeItem after the given one, or null if the end is reached.

If from is null, this returns the first selected item.

---

int get_pressed_button() const 

Returns the last pressed button's index.

---

TreeItem get_root() const 

Returns the tree's root item, or null if the tree is empty.

---

Vector2 get_scroll() const 

Returns the current scrolling position.

---

TreeItem get_selected() const 

Returns the currently focused item, or null if no item is focused.

In SELECT_ROW and SELECT_SINGLE modes, the focused item is same as the selected item. In SELECT_MULTI mode, the focused item is the item under the focus cursor, not necessarily selected.

To get the currently selected item(s), use get_next_selected().

---

int get_selected_column() const 

Returns the currently focused column, or -1 if no column is focused.

In SELECT_SINGLE mode, the focused column is the selected column. In SELECT_ROW mode, the focused column is always 0 if any item is selected. In SELECT_MULTI mode, the focused column is the column under the focus cursor, and there are not necessarily any column selected.

To tell whether a column of an item is selected, use TreeItem.is_selected().

---

bool is_column_clipping_content(column: int) const 

Returns true if the column has enabled clipping (see set_column_clip_content()).

---

bool is_column_expanding(column: int) const 

Returns true if the column has enabled expanding (see set_column_expand()).

---

void scroll_to_item(item: TreeItem, center_on_item: bool = false) 

Causes the Tree to jump to the specified TreeItem.

---

void set_column_clip_content(column: int, enable: bool) 

Allows to enable clipping for column's content, making the content size ignored.

---

void set_column_custom_minimum_width(column: int, min_width: int) 

Overrides the calculated minimum width of a column. It can be set to 0 to restore the default behavior. Columns that have the "Expand" flag will use their "min_width" in a similar fashion to Control.size_flags_stretch_ratio.

---

void set_column_expand(column: int, expand: bool) 

If true, the column will have the "Expand" flag of Control. Columns that have the "Expand" flag will use their expand ratio in a similar fashion to Control.size_flags_stretch_ratio (see set_column_expand_ratio()).

---

void set_column_expand_ratio(column: int, ratio: int) 

Sets the relative expand ratio for a column. See set_column_expand().

---

void set_column_title(column: int, title: String) 

Sets the title of a column.

---

void set_column_title_alignment(column: int, title_alignment: HorizontalAlignment) 

Sets the column title alignment. Note that @GlobalScope.HORIZONTAL_ALIGNMENT_FILL is not supported for column titles.

---

void set_column_title_direction(column: int, direction: TextDirection) 

Sets column title base writing direction.

---

void set_column_title_language(column: int, language: String) 

Sets the language code of the given column's title to language. This is used for line-breaking and text shaping algorithms. If language is empty, the current locale is used.

---

void set_column_title_tooltip_text(column: int, tooltip_text: String) 

Sets the column title's tooltip text.

---

void set_selected(item: TreeItem, column: int) 

Selects the specified TreeItem and column.

---

## Theme Property Descriptions

Color children_hl_line_color = Color(0.27, 0.27, 0.27, 1) 

The Color of the relationship lines between the selected TreeItem and its children.

---

Color custom_button_font_highlight = Color(0.95, 0.95, 0.95, 1) 

Text Color for a TreeItem.CELL_MODE_CUSTOM mode cell when it's hovered.

---

Color drop_on_item_color = Color(1, 1, 1, 1) 

Color used to draw the highlight outline when dragging items that can only be dropped "on" other items.

---

Color drop_position_color = Color(1, 1, 1, 1) 

Color used to draw possible drop locations. See DropModeFlags constants for further description of drop locations.

---

Color font_color = Color(0.7, 0.7, 0.7, 1) 

Default text Color of the item.

---

Color font_disabled_color = Color(0.875, 0.875, 0.875, 0.5) 

Text Color for a TreeItem.CELL_MODE_CHECK mode cell when it's non-editable (see TreeItem.set_editable()).

---

Color font_hovered_color = Color(0.95, 0.95, 0.95, 1) 

Text Color used when the item is hovered and not selected yet.

---

Color font_hovered_dimmed_color = Color(0.875, 0.875, 0.875, 1) 

Text Color used when the item is hovered, while a button of the same item is hovered as the same time.

---

Color font_hovered_selected_color = Color(1, 1, 1, 1) 

Text Color used when the item is hovered and selected.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the item.

---

Color font_selected_color = Color(1, 1, 1, 1) 

Text Color used when the item is selected.

---

Color guide_color = Color(0.7, 0.7, 0.7, 0.25) 

Color of the guideline.

---

Color parent_hl_line_color = Color(0.27, 0.27, 0.27, 1) 

The Color of the relationship lines between the selected TreeItem and its parents.

---

Color relationship_line_color = Color(0.27, 0.27, 0.27, 1) 

The default Color of the relationship lines.

---

Color scroll_hint_color = Color(0, 0, 0, 1) 

Color used to modulate the scroll_hint texture.

---

Color title_button_color = Color(0.875, 0.875, 0.875, 1) 

Default text Color of the title button.

---

int button_margin = 4 

The horizontal space between each button in a cell.

---

int check_h_separation = 4 

The horizontal space between the checkbox and the text in a TreeItem.CELL_MODE_CHECK mode cell.

---

int children_hl_line_width = 1 

The width of the relationship lines between the selected TreeItem and its children.

---

int dragging_unfold_wait_msec = 500 

During a drag-and-drop, this is how many milliseconds to wait over a section before the section unfolds.

---

int draw_guides = 1 

Draws the guidelines if not zero, this acts as a boolean. The guideline is a horizontal line drawn at the bottom of each item.

---

int draw_relationship_lines = 0 

Draws the relationship lines if not zero, this acts as a boolean. Relationship lines are drawn at the start of child items to show hierarchy.

---

int h_separation = 4 

The horizontal space between item cells. This is also used as the margin at the start of an item when folding is disabled.

---

int icon_h_separation = 4 

The horizontal space between the icon and the text in item's cells.

---

int icon_max_width = 0 

The maximum allowed width of the icon in item's cells. This limit is applied on top of the default size of the icon, but before the value set with TreeItem.set_icon_max_width(). The height is adjusted according to the icon's ratio.

---

int inner_item_margin_bottom = 0 

The inner bottom margin of a cell.

---

int inner_item_margin_left = 0 

The inner left margin of a cell.

---

int inner_item_margin_right = 0 

The inner right margin of a cell.

---

int inner_item_margin_top = 0 

The inner top margin of a cell.

---

int item_margin = 16 

The horizontal margin at the start of an item. This is used when folding is enabled for the item.

---

int outline_size = 0 

The size of the text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int parent_hl_line_margin = 0 

The space between the parent relationship lines for the selected TreeItem and the relationship lines to its siblings that are not selected.

---

int parent_hl_line_width = 1 

The width of the relationship lines between the selected TreeItem and its parents.

---

int relationship_line_width = 1 

The default width of the relationship lines.

---

int scroll_border = 4 

The maximum distance between the mouse cursor and the control's border to trigger border scrolling when dragging.

---

int scroll_speed = 12 

The speed of border scrolling.

---

int scrollbar_h_separation = 4 

The horizontal separation of tree content and scrollbar.

---

int scrollbar_margin_bottom = -1 

The bottom margin of the scrollbars. When negative, uses panel bottom margin.

---

int scrollbar_margin_left = -1 

The left margin of the horizontal scrollbar. When negative, uses panel left margin.

---

int scrollbar_margin_right = -1 

The right margin of the scrollbars. When negative, uses panel right margin.

---

int scrollbar_margin_top = -1 

The top margin of the vertical scrollbar. When negative, uses panel top margin.

---

int scrollbar_v_separation = 4 

The vertical separation of tree content and scrollbar.

---

int v_separation = 4 

The vertical padding inside each item, i.e. the distance between the item's content and top/bottom border.

---

Font font 

Font of the item's text.

---

Font title_button_font 

Font of the title button's text.

---

int font_size 

Font size of the item's text.

---

int title_button_font_size 

Font size of the title button's text.

---

Texture2D arrow 

The arrow icon used when a foldable item is not collapsed.

---

Texture2D arrow_collapsed 

The arrow icon used when a foldable item is collapsed (for left-to-right layouts).

---

Texture2D arrow_collapsed_mirrored 

The arrow icon used when a foldable item is collapsed (for right-to-left layouts).

---

Texture2D checked 

The check icon to display when the TreeItem.CELL_MODE_CHECK mode cell is checked and editable (see TreeItem.set_editable()).

---

Texture2D checked_disabled 

The check icon to display when the TreeItem.CELL_MODE_CHECK mode cell is checked and non-editable (see TreeItem.set_editable()).

---

Texture2D indeterminate 

The check icon to display when the TreeItem.CELL_MODE_CHECK mode cell is indeterminate and editable (see TreeItem.set_editable()).

---

Texture2D indeterminate_disabled 

The check icon to display when the TreeItem.CELL_MODE_CHECK mode cell is indeterminate and non-editable (see TreeItem.set_editable()).

---

Texture2D scroll_hint 

The indicator that will be shown when the content can still be scrolled. See scroll_hint_mode.

---

Texture2D select_arrow 

The arrow icon to display for the TreeItem.CELL_MODE_RANGE mode cell.

---

Texture2D unchecked 

The check icon to display when the TreeItem.CELL_MODE_CHECK mode cell is unchecked and editable (see TreeItem.set_editable()).

---

Texture2D unchecked_disabled 

The check icon to display when the TreeItem.CELL_MODE_CHECK mode cell is unchecked and non-editable (see TreeItem.set_editable()).

---

Texture2D updown 

The updown arrow icon to display for the TreeItem.CELL_MODE_RANGE mode cell.

---

StyleBox button_hover 

StyleBox used when a button in the tree is hovered.

---

StyleBox button_pressed 

StyleBox used when a button in the tree is pressed.

---

StyleBox cursor 

StyleBox used for the cursor, when the Tree is being focused.

---

StyleBox cursor_unfocused 

StyleBox used for the cursor, when the Tree is not being focused.

---

StyleBox custom_button 

Default StyleBox for a TreeItem.CELL_MODE_CUSTOM mode cell when button is enabled with TreeItem.set_custom_as_button().

---

StyleBox custom_button_hover 

StyleBox for a TreeItem.CELL_MODE_CUSTOM mode button cell when it's hovered.

---

StyleBox custom_button_pressed 

StyleBox for a TreeItem.CELL_MODE_CUSTOM mode button cell when it's pressed.

---

StyleBox focus 

The focused style for the Tree, drawn on top of everything.

---

StyleBox hovered 

StyleBox for the item being hovered, but not selected.

---

StyleBox hovered_dimmed 

StyleBox for the item being hovered, while a button of the same item is hovered as the same time.

---

StyleBox hovered_selected 

StyleBox for the hovered and selected items, used when the Tree is not being focused.

---

StyleBox hovered_selected_focus 

StyleBox for the hovered and selected items, used when the Tree is being focused.

---

StyleBox panel 

The background style for the Tree.

---

StyleBox selected 

StyleBox for the selected items, used when the Tree is not being focused.

---

StyleBox selected_focus 

StyleBox for the selected items, used when the Tree is being focused.

---

StyleBox title_button_hover 

StyleBox used when the title button is being hovered.

---

StyleBox title_button_normal 

Default StyleBox for the title button.

---

StyleBox title_button_pressed 

StyleBox used when the title button is being pressed.
# TwoBoneIK3D

Inherits: IKModifier3D < SkeletonModifier3D < Node3D < Node < Object

Rotation based intersection of two circles inverse kinematics solver.

## Description

This IKModifier3D requires a pole target. It provides deterministic results by constructing a plane from each joint and pole target and finding the intersection of two circles (disks in 3D).

This IK can handle twist by setting the pole direction. If there are more than one bone between each set bone, their rotations are ignored, and the straight line connecting the root-middle and middle-end joints are treated as virtual bones.

Note: All the methods in this class take an index parameter. This parameter specifies which setting list entry to return if the IK has multiple entries (e.g. settings//root_bone_name).

## Properties

int | setting_count | 0

## Methods

int | get_end_bone(index: int) const
BoneDirection | get_end_bone_direction(index: int) const
float | get_end_bone_length(index: int) const
String | get_end_bone_name(index: int) const
int | get_middle_bone(index: int) const
String | get_middle_bone_name(index: int) const
SecondaryDirection | get_pole_direction(index: int) const
Vector3 | get_pole_direction_vector(index: int) const
NodePath | get_pole_node(index: int) const
int | get_root_bone(index: int) const
String | get_root_bone_name(index: int) const
NodePath | get_target_node(index: int) const
bool | is_end_bone_extended(index: int) const
bool | is_using_virtual_end(index: int) const
void | set_end_bone(index: int, bone: int)
void | set_end_bone_direction(index: int, bone_direction: BoneDirection)
void | set_end_bone_length(index: int, length: float)
void | set_end_bone_name(index: int, bone_name: String)
void | set_extend_end_bone(index: int, enabled: bool)
void | set_middle_bone(index: int, bone: int)
void | set_middle_bone_name(index: int, bone_name: String)
void | set_pole_direction(index: int, direction: SecondaryDirection)
void | set_pole_direction_vector(index: int, vector: Vector3)
void | set_pole_node(index: int, pole_node: NodePath)
void | set_root_bone(index: int, bone: int)
void | set_root_bone_name(index: int, bone_name: String)
void | set_target_node(index: int, target_node: NodePath)
void | set_use_virtual_end(index: int, enabled: bool)

---

## Property Descriptions

int setting_count = 0 

- void set_setting_count(value: int)
- int get_setting_count()

The number of settings.

---

## Method Descriptions

int get_end_bone(index: int) const 

Returns the end bone index.

---

BoneDirection get_end_bone_direction(index: int) const 

Returns the end bone's tail direction when is_end_bone_extended() is true.

---

float get_end_bone_length(index: int) const 

Returns the end bone tail length of the bone chain when is_end_bone_extended() is true.

---

String get_end_bone_name(index: int) const 

Returns the end bone name.

---

int get_middle_bone(index: int) const 

Returns the middle bone index.

---

String get_middle_bone_name(index: int) const 

Returns the middle bone name.

---

SecondaryDirection get_pole_direction(index: int) const 

Returns the pole direction.

---

Vector3 get_pole_direction_vector(index: int) const 

Returns the pole direction vector.

If get_pole_direction() is SkeletonModifier3D.SECONDARY_DIRECTION_NONE, this method returns Vector3(0, 0, 0).

---

NodePath get_pole_node(index: int) const 

Returns the pole target node that constructs a plane which the joints are all on and the pole is trying to direct.

---

int get_root_bone(index: int) const 

Returns the root bone index.

---

String get_root_bone_name(index: int) const 

Returns the root bone name.

---

NodePath get_target_node(index: int) const 

Returns the target node that the end bone is trying to reach.

---

bool is_end_bone_extended(index: int) const 

Returns true if the end bone is extended to have a tail.

---

bool is_using_virtual_end(index: int) const 

Returns true if the end bone is extended from the middle bone as a virtual bone.

---

void set_end_bone(index: int, bone: int) 

Sets the end bone index.

---

void set_end_bone_direction(index: int, bone_direction: BoneDirection) 

Sets the end bone tail direction when is_end_bone_extended() is true.

---

void set_end_bone_length(index: int, length: float) 

Sets the end bone tail length when is_end_bone_extended() is true.

---

void set_end_bone_name(index: int, bone_name: String) 

Sets the end bone name.

Note: The end bone must be a child of the middle bone.

---

void set_extend_end_bone(index: int, enabled: bool) 

If enabled is true, the end bone is extended to have a tail.

---

void set_middle_bone(index: int, bone: int) 

Sets the middle bone index.

---

void set_middle_bone_name(index: int, bone_name: String) 

Sets the middle bone name.

Note: The middle bone must be a child of the root bone.

---

void set_pole_direction(index: int, direction: SecondaryDirection) 

Sets the pole direction.

The pole is on the middle bone and will direct to the pole target.

The rotation axis is a vector that is orthogonal to this and the forward vector.

Note: The pole direction and the forward vector shouldn't be colinear to avoid unintended rotation.

---

void set_pole_direction_vector(index: int, vector: Vector3) 

Sets the pole direction vector.

This vector is normalized by an internal process.

If the vector length is 0, it is considered synonymous with SkeletonModifier3D.SECONDARY_DIRECTION_NONE.

---

void set_pole_node(index: int, pole_node: NodePath) 

Sets the pole target node that constructs a plane which the joints are all on and the pole is trying to direct.

---

void set_root_bone(index: int, bone: int) 

Sets the root bone index.

---

void set_root_bone_name(index: int, bone_name: String) 

Sets the root bone name.

---

void set_target_node(index: int, target_node: NodePath) 

Sets the target node that the end bone is trying to reach.

---

void set_use_virtual_end(index: int, enabled: bool) 

If enabled is true, the end bone is extended from the middle bone as a virtual bone.
# VBoxContainer

Inherits: BoxContainer < Container < Control < CanvasItem < Node < Object

Inherited By: ColorPicker, ScriptEditorBase

A container that arranges its child controls vertically.

## Description

A variant of BoxContainer that can only arrange its child controls vertically. Child controls are rearranged automatically when their minimum size changes.

## Tutorials

- Using Containers
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]
# VehicleBody3D

Inherits: RigidBody3D < PhysicsBody3D < CollisionObject3D < Node3D < Node < Object

A 3D physics body that simulates the behavior of a car.

## Description

This physics body implements all the physics logic needed to simulate a car. It is based on the raycast vehicle system commonly found in physics engines. Aside from a CollisionShape3D for the main body of the vehicle, you must also add a VehicleWheel3D node for each wheel. You should also add a MeshInstance3D to this node for the 3D model of the vehicle, but this model should generally not include meshes for the wheels. You can control the vehicle by using the brake, engine_force, and steering properties. The position or orientation of this node shouldn't be changed directly.

Note: The local forward for this node is Vector3.MODEL_FRONT.

Note: The origin point of your VehicleBody3D will determine the center of gravity of your vehicle. To make the vehicle more grounded, the origin point is usually kept low, moving the CollisionShape3D and MeshInstance3D upwards.

Note: This class has known issues and isn't designed to provide realistic 3D vehicle physics. If you want advanced vehicle physics, you may have to write your own physics integration using CharacterBody3D or RigidBody3D.

## Tutorials

- Physics introduction
- Troubleshooting physics issues
- 3D Truck Town Demo [https://godotengine.org/asset-library/asset/2752]

## Properties

float | brake | 0.0
float | engine_force | 0.0
float | mass | 40.0 (overrides RigidBody3D)
float | steering | 0.0

---

## Property Descriptions

float brake = 0.0 

- void set_brake(value: float)
- float get_brake()

Slows down the vehicle by applying a braking force. The vehicle is only slowed down if the wheels are in contact with a surface. The force you need to apply to adequately slow down your vehicle depends on the RigidBody3D.mass of the vehicle. For a vehicle with a mass set to 1000, try a value in the 25 - 30 range for hard braking.

---

float engine_force = 0.0 

- void set_engine_force(value: float)
- float get_engine_force()

Accelerates the vehicle by applying an engine force. The vehicle is only sped up if the wheels that have VehicleWheel3D.use_as_traction set to true and are in contact with a surface. The RigidBody3D.mass of the vehicle has an effect on the acceleration of the vehicle. For a vehicle with a mass set to 1000, try a value in the 25 - 50 range for acceleration.

Note: The simulation does not take the effect of gears into account, you will need to add logic for this if you wish to simulate gears.

A negative value will result in the vehicle reversing.

---

float steering = 0.0 

- void set_steering(value: float)
- float get_steering()

The steering angle for the vehicle. Setting this to a non-zero value will result in the vehicle turning when it's moving. Wheels that have VehicleWheel3D.use_as_steering set to true will automatically be rotated.

Note: This property is edited in the inspector in degrees. In code the property is set in radians.
# VehicleWheel3D

Inherits: Node3D < Node < Object

A 3D physics body for a VehicleBody3D that simulates the behavior of a wheel.

## Description

A node used as a child of a VehicleBody3D parent to simulate the behavior of one of its wheels. This node also acts as a collider to detect if the wheel is touching a surface.

Note: This class has known issues and isn't designed to provide realistic 3D vehicle physics. If you want advanced vehicle physics, you may need to write your own physics integration using another PhysicsBody3D class.

## Tutorials

- 3D Truck Town Demo [https://godotengine.org/asset-library/asset/2752]

## Properties

float | brake | 0.0
float | damping_compression | 0.83
float | damping_relaxation | 0.88
float | engine_force | 0.0
PhysicsInterpolationMode | physics_interpolation_mode | 2 (overrides Node)
float | steering | 0.0
float | suspension_max_force | 6000.0
float | suspension_stiffness | 5.88
float | suspension_travel | 0.2
bool | use_as_steering | false
bool | use_as_traction | false
float | wheel_friction_slip | 10.5
float | wheel_radius | 0.5
float | wheel_rest_length | 0.15
float | wheel_roll_influence | 0.1

## Methods

Node3D | get_contact_body() const
Vector3 | get_contact_normal() const
Vector3 | get_contact_point() const
float | get_rpm() const
float | get_skidinfo() const
bool | is_in_contact() const

---

## Property Descriptions

float brake = 0.0 

- void set_brake(value: float)
- float get_brake()

Slows down the wheel by applying a braking force. The wheel is only slowed down if it is in contact with a surface. The force you need to apply to adequately slow down your vehicle depends on the RigidBody3D.mass of the vehicle. For a vehicle with a mass set to 1000, try a value in the 25 - 30 range for hard braking.

---

float damping_compression = 0.83 

- void set_damping_compression(value: float)
- float get_damping_compression()

The damping applied to the suspension spring when being compressed, meaning when the wheel is moving up relative to the vehicle. It is measured in Newton-seconds per millimeter (N⋅s/mm), or megagrams per second (Mg/s). This value should be between 0.0 (no damping) and 1.0, but may be more. A value of 0.0 means the car will keep bouncing as the spring keeps its energy. A good value for this is around 0.3 for a normal car, 0.5 for a race car.

---

float damping_relaxation = 0.88 

- void set_damping_relaxation(value: float)
- float get_damping_relaxation()

The damping applied to the suspension spring when rebounding or extending, meaning when the wheel is moving down relative to the vehicle. It is measured in Newton-seconds per millimeter (N⋅s/mm), or megagrams per second (Mg/s). This value should be between 0.0 (no damping) and 1.0, but may be more. This value should always be slightly higher than the damping_compression property. For a damping_compression value of 0.3, try a relaxation value of 0.5.

---

float engine_force = 0.0 

- void set_engine_force(value: float)
- float get_engine_force()

Accelerates the wheel by applying an engine force. The wheel is only sped up if it is in contact with a surface. The RigidBody3D.mass of the vehicle has an effect on the acceleration of the vehicle. For a vehicle with a mass set to 1000, try a value in the 25 - 50 range for acceleration.

Note: The simulation does not take the effect of gears into account, you will need to add logic for this if you wish to simulate gears.

A negative value will result in the wheel reversing.

---

float steering = 0.0 

- void set_steering(value: float)
- float get_steering()

The steering angle for the wheel, in radians. Setting this to a non-zero value will result in the vehicle turning when it's moving.

---

float suspension_max_force = 6000.0 

- void set_suspension_max_force(value: float)
- float get_suspension_max_force()

The maximum force the spring can resist. This value should be higher than a quarter of the RigidBody3D.mass of the VehicleBody3D or the spring will not carry the weight of the vehicle. Good results are often obtained by a value that is about 3× to 4× this number.

---

float suspension_stiffness = 5.88 

- void set_suspension_stiffness(value: float)
- float get_suspension_stiffness()

The stiffness of the suspension, measured in Newtons per millimeter (N/mm), or megagrams per second squared (Mg/s²). Use a value lower than 50 for an off-road car, a value between 50 and 100 for a race car and try something around 200 for something like a Formula 1 car.

---

float suspension_travel = 0.2 

- void set_suspension_travel(value: float)
- float get_suspension_travel()

This is the distance the suspension can travel. As Godot units are equivalent to meters, keep this setting relatively low. Try a value between 0.1 and 0.3 depending on the type of car.

---

bool use_as_steering = false 

- void set_use_as_steering(value: bool)
- bool is_used_as_steering()

If true, this wheel will be turned when the car steers. This value is used in conjunction with VehicleBody3D.steering and ignored if you are using the per-wheel steering value instead.

---

bool use_as_traction = false 

- void set_use_as_traction(value: bool)
- bool is_used_as_traction()

If true, this wheel transfers engine force to the ground to propel the vehicle forward. This value is used in conjunction with VehicleBody3D.engine_force and ignored if you are using the per-wheel engine_force value instead.

---

float wheel_friction_slip = 10.5 

- void set_friction_slip(value: float)
- float get_friction_slip()

This determines how much grip this wheel has. It is combined with the friction setting of the surface the wheel is in contact with. 0.0 means no grip, 1.0 is normal grip. For a drift car setup, try setting the grip of the rear wheels slightly lower than the front wheels, or use a lower value to simulate tire wear.

It's best to set this to 1.0 when starting out.

---

float wheel_radius = 0.5 

- void set_radius(value: float)
- float get_radius()

The radius of the wheel in meters.

---

float wheel_rest_length = 0.15 

- void set_suspension_rest_length(value: float)
- float get_suspension_rest_length()

This is the distance in meters the wheel is lowered from its origin point. Don't set this to 0.0 and move the wheel into position, instead move the origin point of your wheel (the gizmo in Godot) to the position the wheel will take when bottoming out, then use the rest length to move the wheel down to the position it should be in when the car is in rest.

---

float wheel_roll_influence = 0.1 

- void set_roll_influence(value: float)
- float get_roll_influence()

This value affects the roll of your vehicle. If set to 1.0 for all wheels, your vehicle will resist body roll, while a value of 0.0 will be prone to rolling over.

---

## Method Descriptions

Node3D get_contact_body() const 

Returns the contacting body node if valid in the tree, as Node3D. At the moment, GridMap is not supported so the node will be always of type PhysicsBody3D.

Returns null if the wheel is not in contact with a surface, or the contact body is not a PhysicsBody3D.

---

Vector3 get_contact_normal() const 

Returns the normal of the suspension's collision in world space if the wheel is in contact. If the wheel isn't in contact with anything, returns a vector pointing directly along the suspension axis toward the vehicle in world space.

---

Vector3 get_contact_point() const 

Returns the point of the suspension's collision in world space if the wheel is in contact. If the wheel isn't in contact with anything, returns the maximum point of the wheel's ray cast in world space, which is defined by wheel_rest_length + wheel_radius.

---

float get_rpm() const 

Returns the rotational speed of the wheel in revolutions per minute.

---

float get_skidinfo() const 

Returns a value between 0.0 and 1.0 that indicates whether this wheel is skidding. 0.0 is skidding (the wheel has lost grip, e.g. icy terrain), 1.0 means not skidding (the wheel has full grip, e.g. dry asphalt road).

---

bool is_in_contact() const 

Returns true if this wheel is in contact with a surface.
# VFlowContainer

Inherits: FlowContainer < Container < Control < CanvasItem < Node < Object

A container that arranges its child controls vertically and wraps them around at the borders.

## Description

A variant of FlowContainer that can only arrange its child controls vertically, wrapping them around at the borders. This is similar to how text in a book wraps around when no more words can fit on a line, except vertically.

## Tutorials

- Using Containers
# VideoStreamPlayer

Inherits: Control < CanvasItem < Node < Object

A control used for video playback.

## Description

A control used for playback of VideoStream resources.

Supported video formats are Ogg Theora [https://www.theora.org/] (.ogv, VideoStreamTheora) and any format exposed via a GDExtension plugin.

Warning: On Web, video playback will perform poorly due to missing architecture-specific assembly optimizations.

## Tutorials

- Playing videos

## Properties

int | audio_track | 0
bool | autoplay | false
int | buffering_msec | 500
StringName | bus | &"Master"
bool | expand | false
bool | loop | false
bool | paused | false
float | speed_scale | 1.0
VideoStream | stream |
float | stream_position |
float | volume |
float | volume_db | 0.0

## Methods

float | get_stream_length() const
String | get_stream_name() const
Texture2D | get_video_texture() const
bool | is_playing() const
void | play()
void | stop()

---

## Signals

finished() 

Emitted when playback is finished.

---

## Property Descriptions

int audio_track = 0 

- void set_audio_track(value: int)
- int get_audio_track()

The embedded audio track to play.

---

bool autoplay = false 

- void set_autoplay(value: bool)
- bool has_autoplay()

If true, playback starts when the scene loads.

---

int buffering_msec = 500 

- void set_buffering_msec(value: int)
- int get_buffering_msec()

Amount of time in milliseconds to store in buffer while playing.

---

StringName bus = &"Master" 

- void set_bus(value: StringName)
- StringName get_bus()

Audio bus to use for sound playback.

---

bool expand = false 

- void set_expand(value: bool)
- bool has_expand()

If true, the video scales to the control size. Otherwise, the control minimum size will be automatically adjusted to match the video stream's dimensions.

---

bool loop = false 

- void set_loop(value: bool)
- bool has_loop()

If true, the video restarts when it reaches its end.

---

bool paused = false 

- void set_paused(value: bool)
- bool is_paused()

If true, the video is paused.

---

float speed_scale = 1.0 

- void set_speed_scale(value: float)
- float get_speed_scale()

The stream's current speed scale. 1.0 is the normal speed, while 2.0 is double speed and 0.5 is half speed. A speed scale of 0.0 pauses the video, similar to setting paused to true.

---

VideoStream stream 

- void set_stream(value: VideoStream)
- VideoStream get_stream()

The assigned video stream. See description for supported formats.

---

float stream_position 

- void set_stream_position(value: float)
- float get_stream_position()

The current position of the stream, in seconds.

---

float volume 

- void set_volume(value: float)
- float get_volume()

Audio volume as a linear value.

---

float volume_db = 0.0 

- void set_volume_db(value: float)
- float get_volume_db()

Audio volume in dB.

---

## Method Descriptions

float get_stream_length() const 

The length of the current stream, in seconds.

---

String get_stream_name() const 

Returns the video stream's name, or "" if no video stream is assigned.

---

Texture2D get_video_texture() const 

Returns the current frame as a Texture2D.

---

bool is_playing() const 

Returns true if the video is playing.

Note: The video is still considered playing if paused during playback.

---

void play() 

Starts the video playback from the beginning. If the video is paused, this will not unpause the video.

---

void stop() 

Stops the video playback and sets the stream position to 0.

Note: Although the stream position will be set to 0, the first frame of the video stream won't become the current frame.
# Viewport

Inherits: Node < Object

Inherited By: SubViewport, Window

Abstract base class for viewports. Encapsulates drawing and interaction with a game world.

## Description

A Viewport creates a different view into the screen, or a sub-view inside another viewport. Child 2D nodes will display on it, and child Camera3D 3D nodes will render on it too.

Optionally, a viewport can have its own 2D or 3D world, so it doesn't share what it draws with other viewports.

Viewports can also choose to be audio listeners, so they generate positional audio depending on a 2D or 3D camera child of it.

Also, viewports can be assigned to different screens in case the devices have multiple screens.

Finally, viewports can also behave as render targets, in which case they will not be visible unless the associated texture is used to draw.

## Tutorials

- Using Viewports
- Viewport and canvas transforms
- GUI in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2807]
- 3D in 2D Viewport Demo [https://godotengine.org/asset-library/asset/2804]
- 2D in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2803]
- Screen Capture Demo [https://godotengine.org/asset-library/asset/2808]
- Dynamic Split Screen Demo [https://godotengine.org/asset-library/asset/2806]
- 3D Resolution Scaling Demo [https://godotengine.org/asset-library/asset/2805]

## Properties

AnisotropicFiltering | anisotropic_filtering_level | 2
bool | audio_listener_enable_2d | false
bool | audio_listener_enable_3d | false
int | canvas_cull_mask | 4294967295
DefaultCanvasItemTextureFilter | canvas_item_default_texture_filter | 1
DefaultCanvasItemTextureRepeat | canvas_item_default_texture_repeat | 0
Transform2D | canvas_transform |
DebugDraw | debug_draw | 0
bool | disable_3d | false
float | fsr_sharpness | 0.2
Transform2D | global_canvas_transform |
bool | gui_disable_input | false
int | gui_drag_threshold | 10
bool | gui_embed_subwindows | false
bool | gui_snap_controls_to_pixels | true
bool | handle_input_locally | true
float | mesh_lod_threshold | 1.0
MSAA | msaa_2d | 0
MSAA | msaa_3d | 0
bool | oversampling | true
float | oversampling_override | 0.0
bool | own_world_3d | false
PhysicsInterpolationMode | physics_interpolation_mode | 1 (overrides Node)
bool | physics_object_picking | false
bool | physics_object_picking_first_only | false
bool | physics_object_picking_sort | false
bool | positional_shadow_atlas_16_bits | true
PositionalShadowAtlasQuadrantSubdiv | positional_shadow_atlas_quad_0 | 2
PositionalShadowAtlasQuadrantSubdiv | positional_shadow_atlas_quad_1 | 2
PositionalShadowAtlasQuadrantSubdiv | positional_shadow_atlas_quad_2 | 3
PositionalShadowAtlasQuadrantSubdiv | positional_shadow_atlas_quad_3 | 4
int | positional_shadow_atlas_size | 2048
Scaling3DMode | scaling_3d_mode | 0
float | scaling_3d_scale | 1.0
ScreenSpaceAA | screen_space_aa | 0
SDFOversize | sdf_oversize | 1
SDFScale | sdf_scale | 1
bool | snap_2d_transforms_to_pixel | false
bool | snap_2d_vertices_to_pixel | false
float | texture_mipmap_bias | 0.0
bool | transparent_bg | false
bool | use_debanding | false
bool | use_hdr_2d | false
bool | use_occlusion_culling | false
bool | use_taa | false
bool | use_xr | false
VRSMode | vrs_mode | 0
Texture2D | vrs_texture |
VRSUpdateMode | vrs_update_mode | 1
World2D | world_2d |
World3D | world_3d |

## Methods

World2D | find_world_2d() const
World3D | find_world_3d() const
AudioListener2D | get_audio_listener_2d() const
AudioListener3D | get_audio_listener_3d() const
Camera2D | get_camera_2d() const
Camera3D | get_camera_3d() const
bool | get_canvas_cull_mask_bit(layer: int) const
Array[Window] | get_embedded_subwindows() const
Transform2D | get_final_transform() const
Vector2 | get_mouse_position() const
float | get_oversampling() const
PositionalShadowAtlasQuadrantSubdiv | get_positional_shadow_atlas_quadrant_subdiv(quadrant: int) const
int | get_render_info(type: RenderInfoType, info: RenderInfo)
Transform2D | get_screen_transform() const
Transform2D | get_stretch_transform() const
ViewportTexture | get_texture() const
RID | get_viewport_rid() const
Rect2 | get_visible_rect() const
void | gui_cancel_drag()
Variant | gui_get_drag_data() const
String | gui_get_drag_description() const
Control | gui_get_focus_owner() const
Control | gui_get_hovered_control() const
bool | gui_is_drag_successful() const
bool | gui_is_dragging() const
void | gui_release_focus()
void | gui_set_drag_description(description: String)
bool | is_input_handled() const
void | notify_mouse_entered()
void | notify_mouse_exited()
void | push_input(event: InputEvent, in_local_coords: bool = false)
void | push_text_input(text: String)
void | push_unhandled_input(event: InputEvent, in_local_coords: bool = false)
void | set_canvas_cull_mask_bit(layer: int, enable: bool)
void | set_input_as_handled()
void | set_positional_shadow_atlas_quadrant_subdiv(quadrant: int, subdiv: PositionalShadowAtlasQuadrantSubdiv)
void | update_mouse_cursor_state()
void | warp_mouse(position: Vector2)

---

## Signals

gui_focus_changed(node: Control) 

Emitted when a Control node grabs keyboard focus.

Note: A Control node losing focus doesn't cause this signal to be emitted.

---

size_changed() 

Emitted when the size of the viewport is changed, whether by resizing of window, or some other means.

---

## Enumerations

enum PositionalShadowAtlasQuadrantSubdiv
PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_DISABLED = 0

This quadrant will not be used.

PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_1 = 1

This quadrant will only be used by one shadow map.

PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_4 = 2

This quadrant will be split in 4 and used by up to 4 shadow maps.

PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_16 = 3

This quadrant will be split 16 ways and used by up to 16 shadow maps.

PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_64 = 4

This quadrant will be split 64 ways and used by up to 64 shadow maps.

PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_256 = 5

This quadrant will be split 256 ways and used by up to 256 shadow maps. Unless the positional_shadow_atlas_size is very high, the shadows in this quadrant will be very low resolution.

PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_1024 = 6

This quadrant will be split 1024 ways and used by up to 1024 shadow maps. Unless the positional_shadow_atlas_size is very high, the shadows in this quadrant will be very low resolution.

PositionalShadowAtlasQuadrantSubdiv SHADOW_ATLAS_QUADRANT_SUBDIV_MAX = 7

Represents the size of the PositionalShadowAtlasQuadrantSubdiv enum.

---

enum Scaling3DMode
Scaling3DMode SCALING_3D_MODE_BILINEAR = 0

Use bilinear scaling for the viewport's 3D buffer. The amount of scaling can be set using scaling_3d_scale. Values less than 1.0 will result in undersampling while values greater than 1.0 will result in supersampling. A value of 1.0 disables scaling.

Scaling3DMode SCALING_3D_MODE_FSR = 1

Use AMD FidelityFX Super Resolution 1.0 upscaling for the viewport's 3D buffer. The amount of scaling can be set using scaling_3d_scale. Values less than 1.0 will result in the viewport being upscaled using FSR. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 disables scaling.

Scaling3DMode SCALING_3D_MODE_FSR2 = 2

Use AMD FidelityFX Super Resolution 2.2 upscaling for the viewport's 3D buffer. The amount of scaling can be set using scaling_3d_scale. Values less than 1.0 will result in the viewport being upscaled using FSR2. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 will use FSR2 at native resolution as a TAA solution.

Scaling3DMode SCALING_3D_MODE_METALFX_SPATIAL = 3

Use the MetalFX spatial upscaler [https://developer.apple.com/documentation/metalfx/mtlfxspatialscaler#overview] for the viewport's 3D buffer.

The amount of scaling can be set using scaling_3d_scale.

Values less than 1.0 will result in the viewport being upscaled using MetalFX. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 disables scaling.

More information: MetalFX [https://developer.apple.com/documentation/metalfx].

Note: Only supported when the Metal rendering driver is in use, which limits this scaling mode to macOS and iOS.

Scaling3DMode SCALING_3D_MODE_METALFX_TEMPORAL = 4

Use the MetalFX temporal upscaler [https://developer.apple.com/documentation/metalfx/mtlfxtemporalscaler#overview] for the viewport's 3D buffer.

The amount of scaling can be set using scaling_3d_scale. To determine the minimum input scale, use the RenderingDevice.limit_get() method with RenderingDevice.LIMIT_METALFX_TEMPORAL_SCALER_MIN_SCALE.

Values less than 1.0 will result in the viewport being upscaled using MetalFX. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 will use MetalFX at native resolution as a TAA solution.

More information: MetalFX [https://developer.apple.com/documentation/metalfx].

Note: Only supported when the Metal rendering driver is in use, which limits this scaling mode to macOS and iOS.

Scaling3DMode SCALING_3D_MODE_NEAREST = 5

Use nearest-neighbor filtering for the viewport's 3D buffer. This looks crisper than SCALING_3D_MODE_BILINEAR and has no additional rendering cost. The amount of scaling can be set using scaling_3d_scale. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 disables scaling.

Note: When using the Nearest scaling mode, to avoid uneven pixel scaling, it's highly recommended to use a value equal to an integer divisor with a dividend of 1. For example, it's best to use a scale of 0.5 (1/2), 0.3333 (1/3), 0.25 (1/4), 0.2 (1/5), and so on.

Scaling3DMode SCALING_3D_MODE_MAX = 6

Represents the size of the Scaling3DMode enum.

---

enum MSAA
MSAA MSAA_DISABLED = 0

Multisample antialiasing mode disabled. This is the default value, and is also the fastest setting.

MSAA MSAA_2X = 1

Use 2× Multisample Antialiasing. This has a moderate performance cost. It helps reduce aliasing noticeably, but 4× MSAA still looks substantially better.

MSAA MSAA_4X = 2

Use 4× Multisample Antialiasing. This has a significant performance cost, and is generally a good compromise between performance and quality.

MSAA MSAA_8X = 3

Use 8× Multisample Antialiasing. This has a very high performance cost. The difference between 4× and 8× MSAA may not always be visible in real gameplay conditions. Likely unsupported on low-end and older hardware.

MSAA MSAA_MAX = 4

Represents the size of the MSAA enum.

---

enum AnisotropicFiltering
AnisotropicFiltering ANISOTROPY_DISABLED = 0

Anisotropic filtering is disabled.

AnisotropicFiltering ANISOTROPY_2X = 1

Use 2× anisotropic filtering.

AnisotropicFiltering ANISOTROPY_4X = 2

Use 4× anisotropic filtering. This is the default value.

AnisotropicFiltering ANISOTROPY_8X = 3

Use 8× anisotropic filtering.

AnisotropicFiltering ANISOTROPY_16X = 4

Use 16× anisotropic filtering.

AnisotropicFiltering ANISOTROPY_MAX = 5

Represents the size of the AnisotropicFiltering enum.

---

enum ScreenSpaceAA
ScreenSpaceAA SCREEN_SPACE_AA_DISABLED = 0

Do not perform any antialiasing in the full screen post-process.

ScreenSpaceAA SCREEN_SPACE_AA_FXAA = 1

Use fast approximate antialiasing. FXAA is a popular screen-space antialiasing method, which is fast but will make the image look blurry, especially at lower resolutions. It can still work relatively well at large resolutions such as 1440p and 4K.

ScreenSpaceAA SCREEN_SPACE_AA_SMAA = 2

Use subpixel morphological antialiasing. SMAA may produce clearer results than FXAA, but at a slightly higher performance cost.

ScreenSpaceAA SCREEN_SPACE_AA_MAX = 3

Represents the size of the ScreenSpaceAA enum.

---

enum RenderInfo
RenderInfo RENDER_INFO_OBJECTS_IN_FRAME = 0

Amount of objects in frame.

RenderInfo RENDER_INFO_PRIMITIVES_IN_FRAME = 1

Amount of vertices in frame.

RenderInfo RENDER_INFO_DRAW_CALLS_IN_FRAME = 2

Amount of draw calls in frame.

RenderInfo RENDER_INFO_MAX = 3

Represents the size of the RenderInfo enum.

---

enum RenderInfoType
RenderInfoType RENDER_INFO_TYPE_VISIBLE = 0

Visible render pass (excluding shadows).

RenderInfoType RENDER_INFO_TYPE_SHADOW = 1

Shadow render pass. Objects will be rendered several times depending on the number of amounts of lights with shadows and the number of directional shadow splits.

RenderInfoType RENDER_INFO_TYPE_CANVAS = 2

Canvas item rendering. This includes all 2D rendering.

RenderInfoType RENDER_INFO_TYPE_MAX = 3

Represents the size of the RenderInfoType enum.

---

enum DebugDraw
DebugDraw DEBUG_DRAW_DISABLED = 0

Objects are displayed normally.

DebugDraw DEBUG_DRAW_UNSHADED = 1

Objects are displayed without light information.

DebugDraw DEBUG_DRAW_LIGHTING = 2

Objects are displayed without textures and only with lighting information.

Note: When using this debug draw mode, custom shaders are ignored since all materials in the scene temporarily use a debug material. This means the result from custom shader functions (such as vertex displacement) won't be visible anymore when using this debug draw mode.

DebugDraw DEBUG_DRAW_OVERDRAW = 3

Objects are displayed semi-transparent with additive blending so you can see where they are drawing over top of one another. A higher overdraw means you are wasting performance on drawing pixels that are being hidden behind others.

Note: When using this debug draw mode, custom shaders are ignored since all materials in the scene temporarily use a debug material. This means the result from custom shader functions (such as vertex displacement) won't be visible anymore when using this debug draw mode.

DebugDraw DEBUG_DRAW_WIREFRAME = 4

Objects are displayed as wireframe models.

Note: RenderingServer.set_debug_generate_wireframes() must be called before loading any meshes for wireframes to be visible when using the Compatibility renderer.

Note: In the Compatibility renderer, backfaces are always visible when using wireframe rendering. In the Forward+ and Mobile renderers, wireframes follow the material's backface culling properties instead.

DebugDraw DEBUG_DRAW_NORMAL_BUFFER = 5

Objects are displayed without lighting information and their textures replaced by normal mapping.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_VOXEL_GI_ALBEDO = 6

Objects are displayed with only the albedo value from VoxelGIs. Requires at least one visible VoxelGI node that has been baked to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_VOXEL_GI_LIGHTING = 7

Objects are displayed with only the lighting value from VoxelGIs. Requires at least one visible VoxelGI node that has been baked to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_VOXEL_GI_EMISSION = 8

Objects are displayed with only the emission color from VoxelGIs. Requires at least one visible VoxelGI node that has been baked to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_SHADOW_ATLAS = 9

Draws the shadow atlas that stores shadows from OmniLight3Ds and SpotLight3Ds in the upper left quadrant of the Viewport.

DebugDraw DEBUG_DRAW_DIRECTIONAL_SHADOW_ATLAS = 10

Draws the shadow atlas that stores shadows from DirectionalLight3Ds in the upper left quadrant of the Viewport.

DebugDraw DEBUG_DRAW_SCENE_LUMINANCE = 11

Draws the scene luminance buffer (if available) in the upper left quadrant of the Viewport.

Note: Only supported when using the Forward+ or Mobile rendering methods.

DebugDraw DEBUG_DRAW_SSAO = 12

Draws the screen-space ambient occlusion texture instead of the scene so that you can clearly see how it is affecting objects. In order for this display mode to work, you must have Environment.ssao_enabled set in your WorldEnvironment.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_SSIL = 13

Draws the screen-space indirect lighting texture instead of the scene so that you can clearly see how it is affecting objects. In order for this display mode to work, you must have Environment.ssil_enabled set in your WorldEnvironment.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_PSSM_SPLITS = 14

Colors each PSSM split for the DirectionalLight3Ds in the scene a different color so you can see where the splits are. In order (from closest to furthest from the camera), they are colored red, green, blue, and yellow.

Note: When using this debug draw mode, custom shaders are ignored since all materials in the scene temporarily use a debug material. This means the result from custom shader functions (such as vertex displacement) won't be visible anymore when using this debug draw mode.

Note: Only supported when using the Forward+ or Mobile rendering methods.

DebugDraw DEBUG_DRAW_DECAL_ATLAS = 15

Draws the decal atlas used by Decals and light projector textures in the upper left quadrant of the Viewport.

Note: Only supported when using the Forward+ or Mobile rendering methods.

DebugDraw DEBUG_DRAW_SDFGI = 16

Draws the cascades used to render signed distance field global illumination (SDFGI).

Does nothing if the current environment's Environment.sdfgi_enabled is false.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_SDFGI_PROBES = 17

Draws the probes used for signed distance field global illumination (SDFGI).

When in the editor, left-clicking a probe will display additional bright dots that show its occlusion information. A white dot means the light is not occluded at all at the dot's position, while a red dot means the light is fully occluded. Intermediate values are possible.

Does nothing if the current environment's Environment.sdfgi_enabled is false.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_GI_BUFFER = 18

Draws the buffer used for global illumination from VoxelGI or SDFGI. Requires VoxelGI (at least one visible baked VoxelGI node) or SDFGI (Environment.sdfgi_enabled) to be enabled to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_DISABLE_LOD = 19

Draws all of the objects at their highest polycount regardless of their distance from the camera. No low level of detail (LOD) is applied.

DebugDraw DEBUG_DRAW_CLUSTER_OMNI_LIGHTS = 20

Draws the cluster used by OmniLight3D nodes to optimize light rendering.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_CLUSTER_SPOT_LIGHTS = 21

Draws the cluster used by SpotLight3D nodes to optimize light rendering.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_CLUSTER_DECALS = 22

Draws the cluster used by Decal nodes to optimize decal rendering.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_CLUSTER_REFLECTION_PROBES = 23

Draws the cluster used by ReflectionProbe nodes to optimize reflection probes.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_OCCLUDERS = 24

Draws the buffer used for occlusion culling.

Note: Only supported when using the Forward+ or Mobile rendering methods.

DebugDraw DEBUG_DRAW_MOTION_VECTORS = 25

Draws vector lines over the viewport to indicate the movement of pixels between frames.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_INTERNAL_BUFFER = 26

Draws the internal resolution buffer of the scene in linear colorspace before tonemapping or post-processing is applied.

Note: Only supported when using the Forward+ or Mobile rendering methods.

DebugDraw DEBUG_DRAW_CLUSTER_AREA_LIGHTS = 27

Draws the cluster used by AreaLight3D nodes to optimize light rendering.

Note: Only supported when using the Forward+ rendering method.

DebugDraw DEBUG_DRAW_AREA_LIGHT_ATLAS = 28

Draws the atlas used by AreaLight3D nodes in the upper left quadrant of the Viewport.

Note: Only supported when using the Forward+ or Mobile rendering method.

---

enum DefaultCanvasItemTextureFilter
DefaultCanvasItemTextureFilter DEFAULT_CANVAS_ITEM_TEXTURE_FILTER_NEAREST = 0

The texture filter reads from the nearest pixel only. This makes the texture look pixelated from up close, and grainy from a distance (due to mipmaps not being sampled).

DefaultCanvasItemTextureFilter DEFAULT_CANVAS_ITEM_TEXTURE_FILTER_LINEAR = 1

The texture filter blends between the nearest 4 pixels. This makes the texture look smooth from up close, and grainy from a distance (due to mipmaps not being sampled).

DefaultCanvasItemTextureFilter DEFAULT_CANVAS_ITEM_TEXTURE_FILTER_LINEAR_WITH_MIPMAPS = 2

The texture filter blends between the nearest 4 pixels and between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look smooth from up close, and smooth from a distance.

Use this for non-pixel art textures that may be viewed at a low scale (e.g. due to Camera2D zoom or sprite scaling), as mipmaps are important to smooth out pixels that are smaller than on-screen pixels.

DefaultCanvasItemTextureFilter DEFAULT_CANVAS_ITEM_TEXTURE_FILTER_NEAREST_WITH_MIPMAPS = 3

The texture filter reads from the nearest pixel and blends between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look pixelated from up close, and smooth from a distance.

Use this for non-pixel art textures that may be viewed at a low scale (e.g. due to Camera2D zoom or sprite scaling), as mipmaps are important to smooth out pixels that are smaller than on-screen pixels.

DefaultCanvasItemTextureFilter DEFAULT_CANVAS_ITEM_TEXTURE_FILTER_PARENT_NODE = 4

The Viewport will inherit the filter from its parent CanvasItem or Viewport.

DefaultCanvasItemTextureFilter DEFAULT_CANVAS_ITEM_TEXTURE_FILTER_MAX = 5

Represents the size of the DefaultCanvasItemTextureFilter enum.

---

enum DefaultCanvasItemTextureRepeat
DefaultCanvasItemTextureRepeat DEFAULT_CANVAS_ITEM_TEXTURE_REPEAT_DISABLED = 0

Disables textures repeating. Instead, when reading UVs outside the 0-1 range, the value will be clamped to the edge of the texture, resulting in a stretched out look at the borders of the texture.

DefaultCanvasItemTextureRepeat DEFAULT_CANVAS_ITEM_TEXTURE_REPEAT_ENABLED = 1

Enables the texture to repeat when UV coordinates are outside the 0-1 range. If using one of the linear filtering modes, this can result in artifacts at the edges of a texture when the sampler filters across the edges of the texture.

DefaultCanvasItemTextureRepeat DEFAULT_CANVAS_ITEM_TEXTURE_REPEAT_MIRROR = 2

Flip the texture when repeating so that the edge lines up instead of abruptly changing.

DefaultCanvasItemTextureRepeat DEFAULT_CANVAS_ITEM_TEXTURE_REPEAT_PARENT_NODE = 3

The Viewport will inherit the repeat mode from its parent CanvasItem or Viewport.

DefaultCanvasItemTextureRepeat DEFAULT_CANVAS_ITEM_TEXTURE_REPEAT_MAX = 4

Represents the size of the DefaultCanvasItemTextureRepeat enum.

---

enum SDFOversize
SDFOversize SDF_OVERSIZE_100_PERCENT = 0

The signed distance field only covers the viewport's own rectangle.

SDFOversize SDF_OVERSIZE_120_PERCENT = 1

The signed distance field is expanded to cover 20% of the viewport's size around the borders.

SDFOversize SDF_OVERSIZE_150_PERCENT = 2

The signed distance field is expanded to cover 50% of the viewport's size around the borders.

SDFOversize SDF_OVERSIZE_200_PERCENT = 3

The signed distance field is expanded to cover 100% (double) of the viewport's size around the borders.

SDFOversize SDF_OVERSIZE_MAX = 4

Represents the size of the SDFOversize enum.

---

enum SDFScale
SDFScale SDF_SCALE_100_PERCENT = 0

The signed distance field is rendered at full resolution.

SDFScale SDF_SCALE_50_PERCENT = 1

The signed distance field is rendered at half the resolution of this viewport.

SDFScale SDF_SCALE_25_PERCENT = 2

The signed distance field is rendered at a quarter the resolution of this viewport.

SDFScale SDF_SCALE_MAX = 3

Represents the size of the SDFScale enum.

---

enum VRSMode
VRSMode VRS_DISABLED = 0

Variable Rate Shading is disabled.

VRSMode VRS_TEXTURE = 1

Variable Rate Shading uses a texture. Note, for stereoscopic use a texture atlas with a texture for each view.

VRSMode VRS_XR = 2

Variable Rate Shading's texture is supplied by the primary XRInterface.

VRSMode VRS_MAX = 3

Represents the size of the VRSMode enum.

---

enum VRSUpdateMode
VRSUpdateMode VRS_UPDATE_DISABLED = 0

The input texture for variable rate shading will not be processed.

VRSUpdateMode VRS_UPDATE_ONCE = 1

The input texture for variable rate shading will be processed once.

VRSUpdateMode VRS_UPDATE_ALWAYS = 2

The input texture for variable rate shading will be processed each frame.

VRSUpdateMode VRS_UPDATE_MAX = 3

Represents the size of the VRSUpdateMode enum.

---

## Property Descriptions

AnisotropicFiltering anisotropic_filtering_level = 2 

- void set_anisotropic_filtering_level(value: AnisotropicFiltering)
- AnisotropicFiltering get_anisotropic_filtering_level()

Sets the maximum number of samples to take when using anisotropic filtering on textures (as a power of two). A higher sample count will result in sharper textures at oblique angles, but is more expensive to compute. A value of 0 forcibly disables anisotropic filtering, even on materials where it is enabled.

The anisotropic filtering level also affects decals and light projectors if they are configured to use anisotropic filtering. See ProjectSettings.rendering/textures/decals/filter and ProjectSettings.rendering/textures/light_projectors/filter.

Note: In 3D, for this setting to have an effect, set BaseMaterial3D.texture_filter to BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC or BaseMaterial3D.TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC on materials.

Note: In 2D, for this setting to have an effect, set CanvasItem.texture_filter to CanvasItem.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC or CanvasItem.TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC on the CanvasItem node displaying the texture (or in CanvasTexture). However, anisotropic filtering is rarely useful in 2D, so only enable it for textures in 2D if it makes a meaningful visual difference.

---

bool audio_listener_enable_2d = false 

- void set_as_audio_listener_2d(value: bool)
- bool is_audio_listener_2d()

If true, the viewport will process 2D audio streams.

---

bool audio_listener_enable_3d = false 

- void set_as_audio_listener_3d(value: bool)
- bool is_audio_listener_3d()

If true, the viewport will process 3D audio streams.

---

int canvas_cull_mask = 4294967295 

- void set_canvas_cull_mask(value: int)
- int get_canvas_cull_mask()

The rendering layers in which this Viewport renders CanvasItem nodes.

Note: A CanvasItem does not inherit its parents' visibility layers. See CanvasItem.visibility_layer's description for details.

---

DefaultCanvasItemTextureFilter canvas_item_default_texture_filter = 1 

- void set_default_canvas_item_texture_filter(value: DefaultCanvasItemTextureFilter)
- DefaultCanvasItemTextureFilter get_default_canvas_item_texture_filter()

The default filter mode used by CanvasItem nodes in this viewport.

---

DefaultCanvasItemTextureRepeat canvas_item_default_texture_repeat = 0 

- void set_default_canvas_item_texture_repeat(value: DefaultCanvasItemTextureRepeat)
- DefaultCanvasItemTextureRepeat get_default_canvas_item_texture_repeat()

The default repeat mode used by CanvasItem nodes in this viewport.

---

Transform2D canvas_transform 

- void set_canvas_transform(value: Transform2D)
- Transform2D get_canvas_transform()

The canvas transform of the viewport, useful for changing the on-screen positions of all child CanvasItems. This is relative to the global canvas transform of the viewport.

---

DebugDraw debug_draw = 0 

- void set_debug_draw(value: DebugDraw)
- DebugDraw get_debug_draw()

The overlay mode for test rendered geometry in debug purposes.

---

bool disable_3d = false 

- void set_disable_3d(value: bool)
- bool is_3d_disabled()

Disable 3D rendering (but keep 2D rendering).

---

float fsr_sharpness = 0.2 

- void set_fsr_sharpness(value: float)
- float get_fsr_sharpness()

Determines how sharp the upscaled image will be when using the FSR upscaling mode. Sharpness halves with every whole number. Values go from 0.0 (sharpest) to 2.0. Values above 2.0 won't make a visible difference.

To control this property on the root viewport, set the ProjectSettings.rendering/scaling_3d/fsr_sharpness project setting.

---

Transform2D global_canvas_transform 

- void set_global_canvas_transform(value: Transform2D)
- Transform2D get_global_canvas_transform()

The global canvas transform of the viewport. The canvas transform is relative to this.

---

bool gui_disable_input = false 

- void set_disable_input(value: bool)
- bool is_input_disabled()

If true, the viewport will not receive input events.

---

int gui_drag_threshold = 10 

- void set_drag_threshold(value: int)
- int get_drag_threshold()

The minimum distance the mouse cursor must move while pressed before a drag operation begins.

---

bool gui_embed_subwindows = false 

- void set_embedding_subwindows(value: bool)
- bool is_embedding_subwindows()

If true, sub-windows (popups and dialogs) will be embedded inside application window as control-like nodes. If false, they will appear as separate windows handled by the operating system.

---

bool gui_snap_controls_to_pixels = true 

- void set_snap_controls_to_pixels(value: bool)
- bool is_snap_controls_to_pixels_enabled()

If true, the GUI controls on the viewport will lay pixel perfectly.

---

bool handle_input_locally = true 

- void set_handle_input_locally(value: bool)
- bool is_handling_input_locally()

If true, this viewport will mark incoming input events as handled by itself. If false, this is instead done by the first parent viewport that is set to handle input locally.

A SubViewportContainer will automatically set this property to false for the Viewport contained inside of it.

See also set_input_as_handled() and is_input_handled().

---

float mesh_lod_threshold = 1.0 

- void set_mesh_lod_threshold(value: float)
- float get_mesh_lod_threshold()

The automatic LOD bias to use for meshes rendered within the Viewport (this is analogous to ReflectionProbe.mesh_lod_threshold). Higher values will use less detailed versions of meshes that have LOD variations generated. If set to 0.0, automatic LOD is disabled. Increase mesh_lod_threshold to improve performance at the cost of geometry detail.

To control this property on the root viewport, set the ProjectSettings.rendering/mesh_lod/lod_change/threshold_pixels project setting.

Note: Depending on the mesh's attributes (vertex colors, blend shapes, ...), a mesh may have fewer levels of LOD generated to avoid visible distortion of the mesh once it is affected by vertex colors or blend shapes. Meshes with a very low vertex count will also not have any LODs generated, which means this setting will not affect them at all. In general, this setting makes the largest impact on static meshes with a high vertex count.

Note: mesh_lod_threshold does not affect GeometryInstance3D visibility ranges (also known as "manual" LOD or hierarchical LOD).

---

MSAA msaa_2d = 0 

- void set_msaa_2d(value: MSAA)
- MSAA get_msaa_2d()

The multisample antialiasing mode for 2D/Canvas rendering. A higher number results in smoother edges at the cost of significantly worse performance. A value of MSAA_2X or MSAA_4X is best unless targeting very high-end systems. This has no effect on shader-induced aliasing or texture aliasing.

See also ProjectSettings.rendering/anti_aliasing/quality/msaa_2d and RenderingServer.viewport_set_msaa_2d().

---

MSAA msaa_3d = 0 

- void set_msaa_3d(value: MSAA)
- MSAA get_msaa_3d()

The multisample antialiasing mode for 3D rendering. A higher number results in smoother edges at the cost of significantly worse performance. A value of MSAA_2X or MSAA_4X is best unless targeting very high-end systems. See also bilinear scaling 3D scaling_3d_mode for supersampling, which provides higher quality but is much more expensive. This has no effect on shader-induced aliasing or texture aliasing.

See also ProjectSettings.rendering/anti_aliasing/quality/msaa_3d and RenderingServer.viewport_set_msaa_3d().

---

bool oversampling = true 

- void set_use_oversampling(value: bool)
- bool is_using_oversampling()

If true and one of the following conditions are true: SubViewport.size_2d_override_stretch and SubViewport.size_2d_override are set, Window.content_scale_factor is set and scaling is enabled, oversampling_override is set, font and DPITexture oversampling are enabled.

---

float oversampling_override = 0.0 

- void set_oversampling_override(value: float)
- float get_oversampling_override()

If greater than zero, this value is used as the font oversampling factor, otherwise oversampling is equal to viewport scale.

---

bool own_world_3d = false 

- void set_use_own_world_3d(value: bool)
- bool is_using_own_world_3d()

If true, the viewport will use a unique copy of the World3D defined in world_3d.

---

bool physics_object_picking = false 

- void set_physics_object_picking(value: bool)
- bool get_physics_object_picking()

If true, the objects rendered by viewport become subjects of mouse picking process.

Note: The number of simultaneously pickable objects is limited to 64 and they are selected in a non-deterministic order, which can be different in each picking process.

---

bool physics_object_picking_first_only = false 

- void set_physics_object_picking_first_only(value: bool)
- bool get_physics_object_picking_first_only()

If true, the input_event signal will only be sent to one physics object in the mouse picking process. If you want to get the top object only, you must also enable physics_object_picking_sort.

If false, an input_event signal will be sent to all physics objects in the mouse picking process.

This applies to 2D CanvasItem object picking only.

---

bool physics_object_picking_sort = false 

- void set_physics_object_picking_sort(value: bool)
- bool get_physics_object_picking_sort()

If true, objects receive mouse picking events sorted primarily by their CanvasItem.z_index and secondarily by their position in the scene tree. If false, the order is undetermined.

Note: This setting is disabled by default because of its potential expensive computational cost.

Note: Sorting happens after selecting the pickable objects. Because of the limitation of 64 simultaneously pickable objects, it is not guaranteed that the object with the highest CanvasItem.z_index receives the picking event.

---

bool positional_shadow_atlas_16_bits = true 

- void set_positional_shadow_atlas_16_bits(value: bool)
- bool get_positional_shadow_atlas_16_bits()

Use 16 bits for the omni/spot shadow depth map. Enabling this results in shadows having less precision and may result in shadow acne, but can lead to performance improvements on some devices.

---

PositionalShadowAtlasQuadrantSubdiv positional_shadow_atlas_quad_0 = 2 

- void set_positional_shadow_atlas_quadrant_subdiv(quadrant: int, subdiv: PositionalShadowAtlasQuadrantSubdiv)
- PositionalShadowAtlasQuadrantSubdiv get_positional_shadow_atlas_quadrant_subdiv(quadrant: int) const

The subdivision amount of the first quadrant on the shadow atlas.

---

PositionalShadowAtlasQuadrantSubdiv positional_shadow_atlas_quad_1 = 2 

- void set_positional_shadow_atlas_quadrant_subdiv(quadrant: int, subdiv: PositionalShadowAtlasQuadrantSubdiv)
- PositionalShadowAtlasQuadrantSubdiv get_positional_shadow_atlas_quadrant_subdiv(quadrant: int) const

The subdivision amount of the second quadrant on the shadow atlas.

---

PositionalShadowAtlasQuadrantSubdiv positional_shadow_atlas_quad_2 = 3 

- void set_positional_shadow_atlas_quadrant_subdiv(quadrant: int, subdiv: PositionalShadowAtlasQuadrantSubdiv)
- PositionalShadowAtlasQuadrantSubdiv get_positional_shadow_atlas_quadrant_subdiv(quadrant: int) const

The subdivision amount of the third quadrant on the shadow atlas.

---

PositionalShadowAtlasQuadrantSubdiv positional_shadow_atlas_quad_3 = 4 

- void set_positional_shadow_atlas_quadrant_subdiv(quadrant: int, subdiv: PositionalShadowAtlasQuadrantSubdiv)
- PositionalShadowAtlasQuadrantSubdiv get_positional_shadow_atlas_quadrant_subdiv(quadrant: int) const

The subdivision amount of the fourth quadrant on the shadow atlas.

---

int positional_shadow_atlas_size = 2048 

- void set_positional_shadow_atlas_size(value: int)
- int get_positional_shadow_atlas_size()

The shadow atlas' resolution (used for omni and spot lights). The value is rounded up to the nearest power of 2.

Note: If this is set to 0, no positional shadows will be visible at all. This can improve performance significantly on low-end systems by reducing both the CPU and GPU load (as fewer draw calls are needed to draw the scene without shadows).

---

Scaling3DMode scaling_3d_mode = 0 

- void set_scaling_3d_mode(value: Scaling3DMode)
- Scaling3DMode get_scaling_3d_mode()

Sets scaling 3D mode. Bilinear scaling renders at different resolution to either undersample or supersample the viewport. FidelityFX Super Resolution 1.0, abbreviated to FSR, is an upscaling technology that produces high quality images at fast framerates by using a spatially aware upscaling algorithm. FSR is slightly more expensive than bilinear, but it produces significantly higher image quality. FSR should be used where possible.

To control this property on the root viewport, set the ProjectSettings.rendering/scaling_3d/mode project setting.

---

float scaling_3d_scale = 1.0 

- void set_scaling_3d_scale(value: float)
- float get_scaling_3d_scale()

Scales the 3D render buffer based on the viewport size uses an image filter specified in ProjectSettings.rendering/scaling_3d/mode to scale the output image to the full viewport size. Values lower than 1.0 can be used to speed up 3D rendering at the cost of quality (undersampling). Values greater than 1.0 are only valid for bilinear mode and can be used to improve 3D rendering quality at a high performance cost (supersampling). See also ProjectSettings.rendering/anti_aliasing/quality/msaa_3d for multi-sample antialiasing, which is significantly cheaper but only smooths the edges of polygons.

When using FSR upscaling, AMD recommends exposing the following values as preset options to users "Ultra Quality: 0.77", "Quality: 0.67", "Balanced: 0.59", "Performance: 0.5" instead of exposing the entire scale.

To control this property on the root viewport, set the ProjectSettings.rendering/scaling_3d/scale project setting.

---

ScreenSpaceAA screen_space_aa = 0 

- void set_screen_space_aa(value: ScreenSpaceAA)
- ScreenSpaceAA get_screen_space_aa()

Sets the screen-space antialiasing method used. Screen-space antialiasing works by selectively blurring edges in a post-process shader. It differs from MSAA which takes multiple coverage samples while rendering objects. Screen-space AA methods are typically faster than MSAA and will smooth out specular aliasing, but tend to make scenes appear blurry.

See also ProjectSettings.rendering/anti_aliasing/quality/screen_space_aa and RenderingServer.viewport_set_screen_space_aa().

---

SDFOversize sdf_oversize = 1 

- void set_sdf_oversize(value: SDFOversize)
- SDFOversize get_sdf_oversize()

Controls how much of the original viewport's size should be covered by the 2D signed distance field. This SDF can be sampled in CanvasItem shaders and is also used for GPUParticles2D collision. Higher values allow portions of occluders located outside the viewport to still be taken into account in the generated signed distance field, at the cost of performance. If you notice particles falling through LightOccluder2Ds as the occluders leave the viewport, increase this setting.

The percentage is added on each axis and on both sides. For example, with the default SDF_OVERSIZE_120_PERCENT, the signed distance field will cover 20% of the viewport's size outside the viewport on each side (top, right, bottom, left).

---

SDFScale sdf_scale = 1 

- void set_sdf_scale(value: SDFScale)
- SDFScale get_sdf_scale()

The resolution scale to use for the 2D signed distance field. Higher values lead to a more precise and more stable signed distance field as the camera moves, at the cost of performance.

---

bool snap_2d_transforms_to_pixel = false 

- void set_snap_2d_transforms_to_pixel(value: bool)
- bool is_snap_2d_transforms_to_pixel_enabled()

If true, CanvasItem nodes will internally snap to full pixels. Their position can still be sub-pixel, but the decimals will not have effect. This can lead to a crisper appearance at the cost of less smooth movement, especially when Camera2D smoothing is enabled.

---

bool snap_2d_vertices_to_pixel = false 

- void set_snap_2d_vertices_to_pixel(value: bool)
- bool is_snap_2d_vertices_to_pixel_enabled()

If true, vertices of CanvasItem nodes will snap to full pixels. Only affects the final vertex positions, not the transforms. This can lead to a crisper appearance at the cost of less smooth movement, especially when Camera2D smoothing is enabled.

---

float texture_mipmap_bias = 0.0 

- void set_texture_mipmap_bias(value: float)
- float get_texture_mipmap_bias()

Affects the final texture sharpness by reading from a lower or higher mipmap (also called "texture LOD bias"). Negative values make mipmapped textures sharper but grainier when viewed at a distance, while positive values make mipmapped textures blurrier (even when up close).

Enabling temporal antialiasing (use_taa) will automatically apply a -0.5 offset to this value, while enabling FXAA (screen_space_aa) will automatically apply a -0.25 offset to this value. If both TAA and FXAA are enabled at the same time, an offset of -0.75 is applied to this value.

To control this property on the root viewport, set the ProjectSettings.rendering/textures/default_filters/texture_mipmap_bias project setting.

Note: If scaling_3d_scale is lower than 1.0 (exclusive), texture_mipmap_bias is used to adjust the automatic mipmap bias which is calculated internally based on the scale factor. The formula for this is log2(scaling_3d_scale) + mipmap_bias.

Note: This property is only supported in the Forward+ and Mobile renderers, not Compatibility. In Compatibility, this property is always treated as if it was set to 0.0.

---

bool transparent_bg = false 

- void set_transparent_background(value: bool)
- bool has_transparent_background()

If true, the viewport should render its background as transparent.

Note: Due to technical limitations, certain rendering features are disabled when a viewport has a transparent background. This currently applies to screen-space reflections, subsurface scattering, and depth of field.

---

bool use_debanding = false 

- void set_use_debanding(value: bool)
- bool is_using_debanding()

When using the Mobile or Forward+ renderers, set use_debanding to enable or disable the debanding feature of this Viewport. If use_hdr_2d is false, 2D rendering is not affected by debanding unless the Environment.background_mode is Environment.BG_CANVAS. If use_hdr_2d is true, debanding will only be applied if this is the root Viewport and will affect all 2D and 3D rendering, including canvas items.

use_debanding has no effect when using the Compatibility rendering method. The Mobile renderer can also use material debanding, which can be set with RenderingServer.material_set_use_debanding() or configured with ProjectSettings.rendering/anti_aliasing/quality/use_debanding.

See also ProjectSettings.rendering/anti_aliasing/quality/use_debanding, RenderingServer.material_set_use_debanding(), and RenderingServer.viewport_set_use_debanding().

---

bool use_hdr_2d = false 

- void set_use_hdr_2d(value: bool)
- bool is_using_hdr_2d()

If true, 2D rendering will use a high dynamic range (HDR) RGBA16 format framebuffer. Additionally, 2D rendering will be performed on linear values and will be converted using the appropriate transfer function immediately before blitting to the screen (if the Viewport is attached to the screen).

Practically speaking, this means that the end result of the Viewport will not be clamped to the 0-1 range and can be used in 3D rendering without color encoding adjustments. This allows 2D rendering to take advantage of effects requiring high dynamic range (e.g. 2D glow) as well as substantially improves the appearance of effects requiring highly detailed gradients.

---

bool use_occlusion_culling = false 

- void set_use_occlusion_culling(value: bool)
- bool is_using_occlusion_culling()

If true, OccluderInstance3D nodes will be usable for occlusion culling in 3D for this viewport. For the root viewport, ProjectSettings.rendering/occlusion_culling/use_occlusion_culling must be set to true instead.

Note: Enabling occlusion culling has a cost on the CPU. Only enable occlusion culling if you actually plan to use it, and think whether your scene can actually benefit from occlusion culling. Large, open scenes with few or no objects blocking the view will generally not benefit much from occlusion culling. Large open scenes generally benefit more from mesh LOD and visibility ranges (GeometryInstance3D.visibility_range_begin and GeometryInstance3D.visibility_range_end) compared to occlusion culling.

Note: Due to memory constraints, occlusion culling is not supported by default in Web export templates. It can be enabled by compiling custom Web export templates with module_raycast_enabled=yes.

---

bool use_taa = false 

- void set_use_taa(value: bool)
- bool is_using_taa()

Enables temporal antialiasing for this viewport. TAA works by jittering the camera and accumulating the images of the last rendered frames, motion vector rendering is used to account for camera and object motion.

Note: The implementation is not complete yet, some visual instances such as particles and skinned meshes may show artifacts.

See also ProjectSettings.rendering/anti_aliasing/quality/use_taa and RenderingServer.viewport_set_use_taa().

---

bool use_xr = false 

- void set_use_xr(value: bool)
- bool is_using_xr()

If true, the viewport will use the primary XR interface to render XR output. When applicable this can result in a stereoscopic image and the resulting render being output to a headset.

---

VRSMode vrs_mode = 0 

- void set_vrs_mode(value: VRSMode)
- VRSMode get_vrs_mode()

The Variable Rate Shading (VRS) mode that is used for this viewport. Note, if hardware does not support VRS this property is ignored.

---

Texture2D vrs_texture 

- void set_vrs_texture(value: Texture2D)
- Texture2D get_vrs_texture()

Texture to use when vrs_mode is set to VRS_TEXTURE.

The texture must use a lossless compression format so that colors can be matched precisely. The following VRS densities are mapped to various colors, with brighter colors representing a lower level of shading precision:

```
- 1×1 = rgb(0, 0, 0)     - #000000
- 1×2 = rgb(0, 85, 0)    - #005500
- 2×1 = rgb(85, 0, 0)    - #550000
- 2×2 = rgb(85, 85, 0)   - #555500
- 2×4 = rgb(85, 170, 0)  - #55aa00
- 4×2 = rgb(170, 85, 0)  - #aa5500
- 4×4 = rgb(170, 170, 0) - #aaaa00
- 4×8 = rgb(170, 255, 0) - #aaff00 - Not supported on most hardware
- 8×4 = rgb(255, 170, 0) - #ffaa00 - Not supported on most hardware
- 8×8 = rgb(255, 255, 0) - #ffff00 - Not supported on most hardware
```

---

VRSUpdateMode vrs_update_mode = 1 

- void set_vrs_update_mode(value: VRSUpdateMode)
- VRSUpdateMode get_vrs_update_mode()

Sets the update mode for Variable Rate Shading (VRS) for the viewport. VRS requires the input texture to be converted to the format usable by the VRS method supported by the hardware. The update mode defines how often this happens. If the GPU does not support VRS, or VRS is not enabled, this property is ignored.

---

World2D world_2d 

- void set_world_2d(value: World2D)
- World2D get_world_2d()

The custom World2D which can be used as 2D environment source.

---

World3D world_3d 

- void set_world_3d(value: World3D)
- World3D get_world_3d()

The custom World3D which can be used as 3D environment source.

---

## Method Descriptions

World2D find_world_2d() const 

Returns the first valid World2D for this viewport, searching the world_2d property of itself and any Viewport ancestor.

---

World3D find_world_3d() const 

Returns the first valid World3D for this viewport, searching the world_3d property of itself and any Viewport ancestor.

---

AudioListener2D get_audio_listener_2d() const 

Returns the currently active 2D audio listener. Returns null if there are no active 2D audio listeners, in which case the active 2D camera will be treated as listener.

---

AudioListener3D get_audio_listener_3d() const 

Returns the currently active 3D audio listener. Returns null if there are no active 3D audio listeners, in which case the active 3D camera will be treated as listener.

---

Camera2D get_camera_2d() const 

Returns the currently active 2D camera. Returns null if there are no active cameras.

Note: If called while the Camera Override system is active in editor, this will return the internally managed override camera. It is therefore advised to avoid caching the return value, or to check that the cached value is still a valid instance and is the current camera before use. See @GlobalScope.is_instance_valid() and Camera2D.is_current().

---

Camera3D get_camera_3d() const 

Returns the currently active 3D camera. Returns null if there are no active cameras.

Note: If called while the Camera Override system is active in editor, this will return the internally managed override camera. It is therefore advised to avoid caching the return value, or to check that the cached value is a valid instance and is the current camera before use. See @GlobalScope.is_instance_valid() and Camera3D.current.

---

bool get_canvas_cull_mask_bit(layer: int) const 

Returns an individual bit on the rendering layer mask.

---

Array[Window] get_embedded_subwindows() const 

Returns a list of the visible embedded Windows inside the viewport.

Note: Windows inside other viewports will not be listed.

---

Transform2D get_final_transform() const 

Returns the transform from the viewport's coordinate system to the embedder's coordinate system.

---

Vector2 get_mouse_position() const 

Returns the mouse's position in this Viewport using the coordinate system of this Viewport.

---

float get_oversampling() const 

Returns viewport oversampling factor.

---

PositionalShadowAtlasQuadrantSubdiv get_positional_shadow_atlas_quadrant_subdiv(quadrant: int) const 

Returns the positional shadow atlas quadrant subdivision of the specified quadrant.

---

int get_render_info(type: RenderInfoType, info: RenderInfo) 

Returns rendering statistics of the given type.

---

Transform2D get_screen_transform() const 

Returns the transform from the Viewport's coordinates to the screen coordinates of the containing window manager window.

---

Transform2D get_stretch_transform() const 

Returns the automatically computed 2D stretch transform, taking the Viewport's stretch settings into account. The final value is multiplied by Window.content_scale_factor, but only for the root viewport. If this method is called on a SubViewport (e.g., in a scene tree with SubViewportContainer and SubViewport), the scale factor of the root window will not be applied. Using Transform2D.get_scale() on the returned value, this can be used to compensate for scaling when zooming a Camera2D node, or to scale down a TextureRect to be pixel-perfect regardless of the automatically computed scale factor.

Note: Due to how pixel scaling works, the returned transform's X and Y scale may differ slightly, even when Window.content_scale_aspect is set to a mode that preserves the pixels' aspect ratio. If Window.content_scale_aspect is Window.CONTENT_SCALE_ASPECT_IGNORE, the X and Y scale may differ significantly.

---

ViewportTexture get_texture() const 

Returns the viewport's texture.

Note: When trying to store the current texture (e.g. in a file), it might be completely black or outdated if used too early, especially when used in e.g. Node._ready(). To make sure the texture you get is correct, you can await RenderingServer.frame_post_draw signal.

```
func _ready():
    await RenderingServer.frame_post_draw
    $Viewport.get_texture().get_image().save_png("user://Screenshot.png")
```

```
public async override void _Ready()
{
    await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
    var viewport = GetNode("Viewport");
    viewport.GetTexture().GetImage().SavePng("user://Screenshot.png");
}
```

Note: When use_hdr_2d is true the returned texture will be an HDR image using linear encoding.

---

RID get_viewport_rid() const 

Returns the viewport's RID from the RenderingServer.

---

Rect2 get_visible_rect() const 

Returns the visible rectangle in global screen coordinates.

---

void gui_cancel_drag() 

Cancels the drag operation that was previously started through Control._get_drag_data() or forced with Control.force_drag().

---

Variant gui_get_drag_data() const 

Returns the drag data from the GUI, that was previously returned by Control._get_drag_data().

---

String gui_get_drag_description() const 

Returns the human-readable description of the drag data, used for assistive apps.

---

Control gui_get_focus_owner() const 

Returns the currently focused Control within this viewport. If no Control is focused, returns null.

---

Control gui_get_hovered_control() const 

Returns the Control that the mouse is currently hovering over in this viewport. If no Control has the cursor, returns null.

Typically the leaf Control node or deepest level of the subtree which claims hover. This is very useful when used together with Node.is_ancestor_of() to find if the mouse is within a control tree.

---

bool gui_is_drag_successful() const 

Returns true if the drag operation is successful.

---

bool gui_is_dragging() const 

Returns true if a drag operation is currently ongoing and where the drop action could happen in this viewport.

Alternative to Node.NOTIFICATION_DRAG_BEGIN and Node.NOTIFICATION_DRAG_END when you prefer polling the value.

---

void gui_release_focus() 

Removes the focus from the currently focused Control within this viewport. If no Control has the focus, does nothing.

---

void gui_set_drag_description(description: String) 

Sets the human-readable description of the drag data to description, used for assistive apps.

---

bool is_input_handled() const 

Returns whether the current InputEvent has been handled. Input events are not handled until set_input_as_handled() has been called during the lifetime of an InputEvent.

This is usually done as part of input handling methods like Node._input(), Control._gui_input() or others, as well as in corresponding signal handlers.

If handle_input_locally is set to false, this method will try finding the first parent viewport that is set to handle input locally, and return its value for is_input_handled() instead.

---

void notify_mouse_entered() 

Inform the Viewport that the mouse has entered its area. Use this function before sending an InputEventMouseButton or InputEventMouseMotion to the Viewport with push_input(). See also notify_mouse_exited().

Note: In most cases, it is not necessary to call this function because SubViewport nodes that are children of SubViewportContainer are notified automatically. This is only necessary when interacting with viewports in non-default ways, for example as textures in TextureRect or with an Area3D that forwards input events.

---

void notify_mouse_exited() 

Inform the Viewport that the mouse has left its area. Use this function when the node that displays the viewport notices the mouse has left the area of the displayed viewport. See also notify_mouse_entered().

Note: In most cases, it is not necessary to call this function because SubViewport nodes that are children of SubViewportContainer are notified automatically. This is only necessary when interacting with viewports in non-default ways, for example as textures in TextureRect or with an Area3D that forwards input events.

---

void push_input(event: InputEvent, in_local_coords: bool = false) 

Triggers the given event in this Viewport. This can be used to pass an InputEvent between viewports, or to locally apply inputs that were sent over the network or saved to a file.

If in_local_coords is false, the event's position is in the embedder's coordinates and will be converted to viewport coordinates. If in_local_coords is true, the event's position is in viewport coordinates.

While this method serves a similar purpose as Input.parse_input_event(), it does not remap the specified event based on project settings like ProjectSettings.input_devices/pointing/emulate_touch_from_mouse.

Calling this method will propagate calls to child nodes for following methods in the given order:

- Node._input()
- Control._gui_input() for Control nodes
- Node._shortcut_input()
- Node._unhandled_key_input()
- Node._unhandled_input()

If an earlier method marks the input as handled via set_input_as_handled(), any later method in this list will not be called.

If none of the methods handle the event and physics_object_picking is true, the event is used for physics object picking.

---

void push_text_input(text: String) 

Helper method which calls the set_text() method on the currently focused Control, provided that it is defined (e.g. if the focused Control is Button or LineEdit).

---

void push_unhandled_input(event: InputEvent, in_local_coords: bool = false) 

Deprecated: Use push_input() instead.

Triggers the given event in this Viewport. This can be used to pass an InputEvent between viewports, or to locally apply inputs that were sent over the network or saved to a file.

If in_local_coords is false, the event's position is in the embedder's coordinates and will be converted to viewport coordinates. If in_local_coords is true, the event's position is in viewport coordinates.

Calling this method will propagate calls to child nodes for following methods in the given order:

- Node._shortcut_input()
- Node._unhandled_key_input()
- Node._unhandled_input()

If an earlier method marks the input as handled via set_input_as_handled(), any later method in this list will not be called.

If none of the methods handle the event and physics_object_picking is true, the event is used for physics object picking.

Note: This method doesn't propagate input events to embedded Windows or SubViewports.

---

void set_canvas_cull_mask_bit(layer: int, enable: bool) 

Set/clear individual bits on the rendering layer mask. This simplifies editing this Viewport's layers.

---

void set_input_as_handled() 

Stops the input from propagating further up the SceneTree.

Note: This does not affect the methods in Input, only the way events are propagated.

---

void set_positional_shadow_atlas_quadrant_subdiv(quadrant: int, subdiv: PositionalShadowAtlasQuadrantSubdiv) 

Sets the number of subdivisions to use in the specified quadrant. A higher number of subdivisions allows you to have more shadows in the scene at once, but reduces the quality of the shadows. A good practice is to have quadrants with a varying number of subdivisions and to have as few subdivisions as possible.

---

void update_mouse_cursor_state() 

Force instantly updating the display based on the current mouse cursor position. This includes updating the mouse cursor shape and sending necessary Control.mouse_entered, CollisionObject2D.mouse_entered, CollisionObject3D.mouse_entered and Window.mouse_entered signals and their respective mouse_exited counterparts.

---

void warp_mouse(position: Vector2) 

Moves the mouse pointer to the specified position in this Viewport using the coordinate system of this Viewport.

Note: warp_mouse() is only supported on Windows, macOS and Linux. It has no effect on Android, iOS and Web.
# VirtualJoystick

Inherits: Control < CanvasItem < Node < Object

A virtual joystick control for touchscreen devices.

## Description

A customizable on-screen joystick control designed for touchscreen devices. It allows users to provide directional input by dragging a virtual tip within a defined circular area.

This control can simulate directional actions (see action_up, action_down, action_left, and action_right), which are triggered when the joystick is moved in the corresponding directions.

## Properties

StringName | action_down | &"ui_down"
StringName | action_left | &"ui_left"
StringName | action_right | &"ui_right"
StringName | action_up | &"ui_up"
float | clampzone_ratio | 1.0
float | deadzone_ratio | 0.0
Vector2 | initial_offset_ratio | Vector2(0.5, 0.5)
JoystickMode | joystick_mode | 0
float | joystick_size | 100.0
float | tip_size | 50.0
VisibilityMode | visibility_mode | 0

## Theme Properties

StyleBox | normal_joystick
StyleBox | normal_tip
StyleBox | pressed_joystick
StyleBox | pressed_tip

---

## Signals

flick_canceled() 

Emitted when the tip enters the deadzone after being outside of it.

---

flicked(input_vector: Vector2) 

Emitted when the tip moved outside the deadzone and the joystick is released. The input_vector contains the last input direction and strength before release. Its length is between 0.0 and 1.0.

---

pressed() 

Emitted when the joystick is pressed.

---

released(input_vector: Vector2) 

Emitted when the joystick is released. The input_vector is the final input direction and strength, with a length between 0.0 and 1.0.

---

tapped() 

Emitted when the joystick is released without moving the tip.

---

## Enumerations

enum JoystickMode
JoystickMode JOYSTICK_FIXED = 0

The joystick doesn't move.

JoystickMode JOYSTICK_DYNAMIC = 1

The joystick is moved to the initial touch position as long as it's within the joystick's bounds. It moves back to its original position when released.

JoystickMode JOYSTICK_FOLLOWING = 2

The joystick is moved to the initial touch position as long as it's within the joystick's bounds. It will follow the touch input if it goes outside the joystick's range. It moves back to its original position when released.

---

enum VisibilityMode
VisibilityMode VISIBILITY_ALWAYS = 0

The joystick is always visible.

VisibilityMode VISIBILITY_WHEN_TOUCHED = 1

The joystick is only visible when being touched.

---

## Property Descriptions

StringName action_down = &"ui_down" 

- void set_action_down(value: StringName)
- StringName get_action_down()

The action to trigger when the joystick is moved down.

---

StringName action_left = &"ui_left" 

- void set_action_left(value: StringName)
- StringName get_action_left()

The action to trigger when the joystick is moved left.

---

StringName action_right = &"ui_right" 

- void set_action_right(value: StringName)
- StringName get_action_right()

The action to trigger when the joystick is moved right.

---

StringName action_up = &"ui_up" 

- void set_action_up(value: StringName)
- StringName get_action_up()

The action to trigger when the joystick is moved up.

---

float clampzone_ratio = 1.0 

- void set_clampzone_ratio(value: float)
- float get_clampzone_ratio()

The multiplier applied to the joystick's radius that defines the clamp zone.

This zone limits how far the joystick tip can move from its center before being clamped.

A value of 1.0 means the tip can move up to the edge of the joystick's visual size.

In JOYSTICK_FOLLOWING mode, this radius also determines how far the finger can move before the joystick base starts following the touch input.

---

float deadzone_ratio = 0.0 

- void set_deadzone_ratio(value: float)
- float get_deadzone_ratio()

The ratio of the joystick size that defines the joystick deadzone. The joystick tip must move beyond this ratio before being considered active.

This deadzone is applied before triggering input actions and affects the joystick's input vector and all related signals.

Note that input actions may also define their own deadzones in the InputMap. If both are set, the joystick deadzone is applied first, followed by the action's deadzone.

By default, this value is 0.0, meaning the joystick does not apply its own deadzone and relies entirely on the InputMap action deadzones.

---

Vector2 initial_offset_ratio = Vector2(0.5, 0.5) 

- void set_initial_offset_ratio(value: Vector2)
- Vector2 get_initial_offset_ratio()

The initial position of the joystick as a ratio of the control's size. (0, 0) is top-left and (1, 1) is bottom-right.

---

JoystickMode joystick_mode = 0 

- void set_joystick_mode(value: JoystickMode)
- JoystickMode get_joystick_mode()

The joystick mode to use.

---

float joystick_size = 100.0 

- void set_joystick_size(value: float)
- float get_joystick_size()

The size of the joystick in pixels.

---

float tip_size = 50.0 

- void set_tip_size(value: float)
- float get_tip_size()

The size of the joystick tip in pixels.

---

VisibilityMode visibility_mode = 0 

- void set_visibility_mode(value: VisibilityMode)
- VisibilityMode get_visibility_mode()

The visibility mode to use.

---

## Theme Property Descriptions

StyleBox normal_joystick 

Base joystick StyleBox.

---

StyleBox normal_tip 

Tip joystick StyleBox.

---

StyleBox pressed_joystick 

Base joystick StyleBox when pressed.

---

StyleBox pressed_tip 

Tip joystick StyleBox when pressed.
# VisibleOnScreenEnabler2D

Inherits: VisibleOnScreenNotifier2D < Node2D < CanvasItem < Node < Object

A rectangular region of 2D space that, when visible on screen, enables a target node.

## Description

VisibleOnScreenEnabler2D contains a rectangular region of 2D space and a target node. The target node will be automatically enabled (via its Node.process_mode property) when any part of this region becomes visible on the screen, and automatically disabled otherwise. This can for example be used to activate enemies only when the player approaches them.

See VisibleOnScreenNotifier2D if you only want to be notified when the region is visible on screen.

Note: VisibleOnScreenEnabler2D uses the render culling code to determine whether it's visible on screen, so it won't function unless CanvasItem.visible is set to true.

## Properties

EnableMode | enable_mode | 0
NodePath | enable_node_path | NodePath("..")

---

## Enumerations

enum EnableMode
EnableMode ENABLE_MODE_INHERIT = 0

Corresponds to Node.PROCESS_MODE_INHERIT.

EnableMode ENABLE_MODE_ALWAYS = 1

Corresponds to Node.PROCESS_MODE_ALWAYS.

EnableMode ENABLE_MODE_WHEN_PAUSED = 2

Corresponds to Node.PROCESS_MODE_WHEN_PAUSED.

---

## Property Descriptions

EnableMode enable_mode = 0 

- void set_enable_mode(value: EnableMode)
- EnableMode get_enable_mode()

Determines how the target node is enabled. Corresponds to ProcessMode. When the node is disabled, it always uses Node.PROCESS_MODE_DISABLED.

---

NodePath enable_node_path = NodePath("..") 

- void set_enable_node_path(value: NodePath)
- NodePath get_enable_node_path()

The path to the target node, relative to the VisibleOnScreenEnabler2D. The target node is cached; it's only assigned when setting this property (if the VisibleOnScreenEnabler2D is inside the scene tree) and every time the VisibleOnScreenEnabler2D enters the scene tree. If the path is empty, no node will be affected. If the path is invalid, an error is also generated.
# VisibleOnScreenEnabler3D

Inherits: VisibleOnScreenNotifier3D < VisualInstance3D < Node3D < Node < Object

A box-shaped region of 3D space that, when visible on screen, enables a target node.

## Description

VisibleOnScreenEnabler3D contains a box-shaped region of 3D space and a target node. The target node will be automatically enabled (via its Node.process_mode property) when any part of this region becomes visible on the screen, and automatically disabled otherwise. This can for example be used to activate enemies only when the player approaches them.

See VisibleOnScreenNotifier3D if you only want to be notified when the region is visible on screen.

Note: VisibleOnScreenEnabler3D uses an approximate heuristic that doesn't take walls and other occlusion into account, unless occlusion culling is used. It also won't function unless Node3D.visible is set to true.

## Properties

EnableMode | enable_mode | 0
NodePath | enable_node_path | NodePath("..")

---

## Enumerations

enum EnableMode
EnableMode ENABLE_MODE_INHERIT = 0

Corresponds to Node.PROCESS_MODE_INHERIT.

EnableMode ENABLE_MODE_ALWAYS = 1

Corresponds to Node.PROCESS_MODE_ALWAYS.

EnableMode ENABLE_MODE_WHEN_PAUSED = 2

Corresponds to Node.PROCESS_MODE_WHEN_PAUSED.

---

## Property Descriptions

EnableMode enable_mode = 0 

- void set_enable_mode(value: EnableMode)
- EnableMode get_enable_mode()

Determines how the target node is enabled. Corresponds to ProcessMode. When the node is disabled, it always uses Node.PROCESS_MODE_DISABLED.

---

NodePath enable_node_path = NodePath("..") 

- void set_enable_node_path(value: NodePath)
- NodePath get_enable_node_path()

The path to the target node, relative to the VisibleOnScreenEnabler3D. The target node is cached; it's only assigned when setting this property (if the VisibleOnScreenEnabler3D is inside the scene tree) and every time the VisibleOnScreenEnabler3D enters the scene tree. If the path is empty, no node will be affected. If the path is invalid, an error is also generated.
# VisibleOnScreenNotifier2D

Inherits: Node2D < CanvasItem < Node < Object

Inherited By: VisibleOnScreenEnabler2D

A rectangular region of 2D space that detects whether it is visible on screen.

## Description

VisibleOnScreenNotifier2D represents a rectangular region of 2D space. When any part of this region becomes visible on screen or in a viewport, it will emit a screen_entered signal, and likewise it will emit a screen_exited signal when no part of it remains visible.

If you want a node to be enabled automatically when this region is visible on screen, use VisibleOnScreenEnabler2D.

Note: VisibleOnScreenNotifier2D uses the render culling code to determine whether it's visible on screen, so it won't function unless CanvasItem.visible is set to true.

## Tutorials

- 2D Dodge The Creeps Demo [https://godotengine.org/asset-library/asset/2712]

## Properties

Rect2 | rect | Rect2(-10, -10, 20, 20)
bool | show_rect | true

## Methods

bool | is_on_screen() const

---

## Signals

screen_entered() 

Emitted when the VisibleOnScreenNotifier2D enters the screen.

---

screen_exited() 

Emitted when the VisibleOnScreenNotifier2D exits the screen.

---

## Property Descriptions

Rect2 rect = Rect2(-10, -10, 20, 20) 

- void set_rect(value: Rect2)
- Rect2 get_rect()

The VisibleOnScreenNotifier2D's bounding rectangle.

---

bool show_rect = true 

- void set_show_rect(value: bool)
- bool is_showing_rect()

If true, shows the rectangle area of rect in the editor with a translucent magenta fill. Unlike changing the visibility of the VisibleOnScreenNotifier2D, this does not affect the screen culling detection.

---

## Method Descriptions

bool is_on_screen() const 

If true, the bounding rectangle is on the screen.

Note: It takes one frame for the VisibleOnScreenNotifier2D's visibility to be determined once added to the scene tree, so this method will always return false right after it is instantiated, before the draw pass.
# VisibleOnScreenNotifier3D

Inherits: VisualInstance3D < Node3D < Node < Object

Inherited By: VisibleOnScreenEnabler3D

A box-shaped region of 3D space that detects whether it is visible on screen.

## Description

VisibleOnScreenNotifier3D represents a box-shaped region of 3D space. When any part of this region becomes visible on screen or in a Camera3D's view, it will emit a screen_entered signal, and likewise it will emit a screen_exited signal when no part of it remains visible.

If you want a node to be enabled automatically when this region is visible on screen, use VisibleOnScreenEnabler3D.

Note: VisibleOnScreenNotifier3D uses an approximate heuristic that doesn't take walls and other occlusion into account, unless occlusion culling is used. It also won't function unless Node3D.visible is set to true.

## Properties

AABB | aabb | AABB(-1, -1, -1, 2, 2, 2)

## Methods

bool | is_on_screen() const

---

## Signals

screen_entered() 

Emitted when the VisibleOnScreenNotifier3D enters the screen.

---

screen_exited() 

Emitted when the VisibleOnScreenNotifier3D exits the screen.

---

## Property Descriptions

AABB aabb = AABB(-1, -1, -1, 2, 2, 2) 

- void set_aabb(value: AABB)
- AABB get_aabb()

The VisibleOnScreenNotifier3D's bounding box.

---

## Method Descriptions

bool is_on_screen() const 

Returns true if the bounding box is on the screen.

Note: It takes one frame for the VisibleOnScreenNotifier3D's visibility to be assessed once added to the scene tree, so this method will always return false right after it is instantiated.
# VisualInstance3D

Inherits: Node3D < Node < Object

Inherited By: Decal, FogVolume, GeometryInstance3D, GPUParticlesAttractor3D, GPUParticlesCollision3D, Light3D, LightmapGI, OccluderInstance3D, OpenXRVisibilityMask, ReflectionProbe, RootMotionView, VisibleOnScreenNotifier3D, VoxelGI

Parent of all visual 3D nodes.

## Description

The VisualInstance3D is used to connect a resource to a visual representation. All visual 3D nodes inherit from the VisualInstance3D. In general, you should not access the VisualInstance3D properties directly as they are accessed and managed by the nodes that inherit from VisualInstance3D. VisualInstance3D is the node representation of the RenderingServer instance.

## Properties

int | layers | 1
float | sorting_offset | 0.0
bool | sorting_use_aabb_center |

## Methods

AABB | _get_aabb() virtual const
AABB | get_aabb() const
RID | get_base() const
RID | get_instance() const
bool | get_layer_mask_value(layer_number: int) const
void | set_base(base: RID)
void | set_layer_mask_value(layer_number: int, value: bool)

---

## Property Descriptions

int layers = 1 

- void set_layer_mask(value: int)
- int get_layer_mask()

The render layer(s) this VisualInstance3D is drawn on.

This object will only be visible for Camera3Ds whose cull mask includes any of the render layers this VisualInstance3D is set to.

For Light3Ds, this can be used to control which VisualInstance3Ds are affected by a specific light. For GPUParticles3D, this can be used to control which particles are effected by a specific attractor. For Decals, this can be used to control which VisualInstance3Ds are affected by a specific decal.

To adjust layers more easily using a script, use get_layer_mask_value() and set_layer_mask_value().

Note: VoxelGI, SDFGI and LightmapGI will always take all layers into account to determine what contributes to global illumination. If this is an issue, set GeometryInstance3D.gi_mode to GeometryInstance3D.GI_MODE_DISABLED for meshes and Light3D.light_bake_mode to Light3D.BAKE_DISABLED for lights to exclude them from global illumination.

---

float sorting_offset = 0.0 

- void set_sorting_offset(value: float)
- float get_sorting_offset()

The amount by which the depth of this VisualInstance3D will be adjusted when sorting by depth. Uses the same units as the engine (which are typically meters). Adjusting it to a higher value will make the VisualInstance3D reliably draw on top of other VisualInstance3Ds that are otherwise positioned at the same spot. To ensure it always draws on top of other objects around it (not positioned at the same spot), set the value to be greater than the distance between this VisualInstance3D and the other nearby VisualInstance3Ds.

---

bool sorting_use_aabb_center 

- void set_sorting_use_aabb_center(value: bool)
- bool is_sorting_use_aabb_center()

If true, the object is sorted based on the AABB center. The object will be sorted based on the global position otherwise.

The AABB center based sorting is generally more accurate for 3D models. The position based sorting instead allows to better control the drawing order when working with GPUParticles3D and CPUParticles3D.

---

## Method Descriptions

AABB _get_aabb() virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

AABB get_aabb() const 

Returns the AABB (also known as the bounding box) for this VisualInstance3D.

---

RID get_base() const 

Returns the RID of the resource associated with this VisualInstance3D. For example, if the Node is a MeshInstance3D, this will return the RID of the associated Mesh.

---

RID get_instance() const 

Returns the RID of this instance. This RID is the same as the RID returned by RenderingServer.instance_create(). This RID is needed if you want to call RenderingServer functions directly on this VisualInstance3D.

---

bool get_layer_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the layers is enabled, given a layer_number between 1 and 20.

---

void set_base(base: RID) 

Sets the resource that is instantiated by this VisualInstance3D, which changes how the engine handles the VisualInstance3D under the hood. Equivalent to RenderingServer.instance_set_base().

---

void set_layer_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the layers, given a layer_number between 1 and 20.
# VoxelGI

Inherits: VisualInstance3D < Node3D < Node < Object

Real-time global illumination (GI) probe.

## Description

VoxelGIs are used to provide high-quality real-time indirect light and reflections to scenes. They precompute the effect of objects that emit light and the effect of static geometry to simulate the behavior of complex light in real-time. VoxelGIs need to be baked before having a visible effect. However, once baked, dynamic objects will receive light from them. Furthermore, lights can be fully dynamic or baked.

Note: VoxelGI is only supported in the Forward+ rendering method, not Mobile or Compatibility.

Procedural generation: VoxelGI can be baked in an exported project, which makes it suitable for procedurally generated or user-built levels as long as all the geometry is generated in advance. For games where geometry is generated at any time during gameplay, SDFGI is more suitable (see Environment.sdfgi_enabled).

Performance: VoxelGI is relatively demanding on the GPU and is not suited to low-end hardware such as integrated graphics (consider LightmapGI instead). To improve performance, adjust ProjectSettings.rendering/global_illumination/voxel_gi/quality and enable ProjectSettings.rendering/global_illumination/gi/use_half_resolution in the Project Settings. To provide a fallback for low-end hardware, consider adding an option to disable VoxelGI in your project's options menus. A VoxelGI node can be disabled by hiding it.

Note: Meshes should have sufficiently thick walls to avoid light leaks (avoid one-sided walls). For interior levels, enclose your level geometry in a sufficiently large box and bridge the loops to close the mesh. To further prevent light leaks, you can also strategically place temporary MeshInstance3D nodes with their GeometryInstance3D.gi_mode set to GeometryInstance3D.GI_MODE_STATIC. These temporary nodes can then be hidden after baking the VoxelGI node.

## Tutorials

- Using Voxel global illumination
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

CameraAttributes | camera_attributes |
VoxelGIData | data |
Vector3 | size | Vector3(20, 20, 20)
Subdiv | subdiv | 1

## Methods

void | bake(from_node: Node = null, create_visual_debug: bool = false)
void | debug_bake()

---

## Enumerations

enum Subdiv
Subdiv SUBDIV_64 = 0

Use 64 subdivisions. This is the lowest quality setting, but the fastest. Use it if you can, but especially use it on lower-end hardware.

Subdiv SUBDIV_128 = 1

Use 128 subdivisions. This is the default quality setting.

Subdiv SUBDIV_256 = 2

Use 256 subdivisions.

Subdiv SUBDIV_512 = 3

Use 512 subdivisions. This is the highest quality setting, but the slowest. On lower-end hardware, this could cause the GPU to stall.

Subdiv SUBDIV_MAX = 4

Represents the size of the Subdiv enum.

---

## Property Descriptions

CameraAttributes camera_attributes 

- void set_camera_attributes(value: CameraAttributes)
- CameraAttributes get_camera_attributes()

The CameraAttributes resource that specifies exposure levels to bake at. Auto-exposure and non exposure properties will be ignored. Exposure settings should be used to reduce the dynamic range present when baking. If exposure is too high, the VoxelGI will have banding artifacts or may have over-exposure artifacts.

---

VoxelGIData data 

- void set_probe_data(value: VoxelGIData)
- VoxelGIData get_probe_data()

The VoxelGIData resource that holds the data for this VoxelGI.

---

Vector3 size = Vector3(20, 20, 20) 

- void set_size(value: Vector3)
- Vector3 get_size()

The size of the area covered by the VoxelGI. This must be 1.0 or greater on each axis.

Note: If you make the size larger without increasing the number of subdivisions with subdiv, the size of each cell will increase and result in less detailed lighting.

---

Subdiv subdiv = 1 

- void set_subdiv(value: Subdiv)
- Subdiv get_subdiv()

Number of times to subdivide the grid that the VoxelGI operates on. A higher number results in finer detail and thus higher visual quality, while lower numbers result in better performance.

---

## Method Descriptions

void bake(from_node: Node = null, create_visual_debug: bool = false) 

Bakes the effect from all GeometryInstance3Ds marked with GeometryInstance3D.GI_MODE_STATIC and Light3Ds marked with either Light3D.BAKE_STATIC or Light3D.BAKE_DYNAMIC. If create_visual_debug is true, after baking the light, this will generate a MultiMesh that has a cube representing each solid cell with each cube colored to the cell's albedo color. This can be used to visualize the VoxelGI's data and debug any issues that may be occurring.

Note: bake() works from the editor and in exported projects. This makes it suitable for procedurally generated or user-built levels. Baking a VoxelGI node generally takes from 5 to 20 seconds in most scenes. Reducing subdiv can speed up baking.

Note: GeometryInstance3Ds and Light3Ds must be fully ready before bake() is called. If you are procedurally creating those and some meshes or lights are missing from your baked VoxelGI, use call_deferred("bake") instead of calling bake() directly.

---

void debug_bake() 

Calls bake() with create_visual_debug enabled.
# VScrollBar

Inherits: ScrollBar < Range < Control < CanvasItem < Node < Object

A vertical scrollbar that goes from top (min) to bottom (max).

## Description

A vertical scrollbar, typically used to navigate through content that extends beyond the visible height of a control. It is a Range-based control and goes from top (min) to bottom (max). Note that this direction is the opposite of VSlider's.

## Properties

BitField[SizeFlags] | size_flags_horizontal | 0 (overrides Control)
BitField[SizeFlags] | size_flags_vertical | 1 (overrides Control)

## Theme Properties

int | padding_left | 0
int | padding_right | 0

---

## Theme Property Descriptions

int padding_left = 0 

Padding between the left of the ScrollBar.scroll element and the ScrollBar.grabber.

Note: To apply vertical padding, modify the top/bottom content margins of ScrollBar.scroll instead.

---

int padding_right = 0 

Padding between the right of the ScrollBar.scroll element and the ScrollBar.grabber.

Note: To apply vertical padding, modify the top/bottom content margins of ScrollBar.scroll instead.
# VSeparator

Inherits: Separator < Control < CanvasItem < Node < Object

A vertical line used for separating other controls.

## Description

A vertical separator used for separating other controls that are arranged horizontally. VSeparator is purely visual and normally drawn as a StyleBoxLine.
# VSlider

Inherits: Slider < Range < Control < CanvasItem < Node < Object

A vertical slider that goes from bottom (min) to top (max).

## Description

A vertical slider, used to adjust a value by moving a grabber along a vertical axis. It is a Range-based control and goes from bottom (min) to top (max). Note that this direction is the opposite of VScrollBar's.

## Properties

BitField[SizeFlags] | size_flags_horizontal | 0 (overrides Control)
BitField[SizeFlags] | size_flags_vertical | 1 (overrides Control)
# VSplitContainer

Inherits: SplitContainer < Container < Control < CanvasItem < Node < Object

A container that splits two child controls vertically and provides a grabber for adjusting the split ratio.

## Description

A container that accepts only two child controls, then arranges them vertically and creates a divisor between them. The divisor can be dragged around to change the size relation between the child controls.

## Tutorials

- Using Containers
# Window

Inherits: Viewport < Node < Object

Inherited By: AcceptDialog, Popup

Base class for all windows, dialogs, and popups.

## Description

A node that creates a window. The window can either be a native system window or embedded inside another Window (see Viewport.gui_embed_subwindows).

At runtime, Windows will not close automatically when requested. You need to handle it manually using the close_requested signal (this applies both to pressing the close button and clicking outside of a popup).

## Tutorials

- HDR output
- Multiple Windows demo [https://github.com/godotengine/godot-demo-projects/tree/master/misc/multiple_windows]

## Properties

String | accessibility_description | ""
String | accessibility_name | ""
bool | always_on_top | false
bool | auto_translate |
bool | borderless | false
ContentScaleAspect | content_scale_aspect | 0
float | content_scale_factor | 1.0
ContentScaleMode | content_scale_mode | 0
Vector2i | content_scale_size | Vector2i(0, 0)
ContentScaleStretch | content_scale_stretch | 0
int | current_screen |
bool | exclude_from_capture | false
bool | exclusive | false
bool | extend_to_title | false
bool | force_native | false
bool | hdr_output_requested | false
WindowInitialPosition | initial_position | 0
bool | keep_title_visible | false
Vector2i | max_size | Vector2i(0, 0)
bool | maximize_disabled | false
Vector2i | min_size | Vector2i(0, 0)
bool | minimize_disabled | false
Mode | mode | 0
bool | mouse_passthrough | false
PackedVector2Array | mouse_passthrough_polygon | PackedVector2Array()
Rect2i | nonclient_area | Rect2i(0, 0, 0, 0)
bool | popup_window | false
bool | popup_wm_hint | false
Vector2i | position | Vector2i(0, 0)
bool | sharp_corners | false
Vector2i | size | Vector2i(100, 100)
Theme | theme |
StringName | theme_type_variation | &""
String | title | ""
bool | transient | false
bool | transient_to_focused | false
bool | transparent | false
bool | unfocusable | false
bool | unresizable | false
bool | visible | true
bool | wrap_controls | false

## Methods

Vector2 | _get_contents_minimum_size() virtual const
void | add_theme_color_override(name: StringName, color: Color)
void | add_theme_constant_override(name: StringName, constant: int)
void | add_theme_font_override(name: StringName, font: Font)
void | add_theme_font_size_override(name: StringName, font_size: int)
void | add_theme_icon_override(name: StringName, texture: Texture2D)
void | add_theme_stylebox_override(name: StringName, stylebox: StyleBox)
void | begin_bulk_theme_override()
bool | can_draw() const
void | child_controls_changed()
void | end_bulk_theme_override()
Vector2 | get_contents_minimum_size() const
bool | get_flag(flag: Flags) const
Window | get_focused_window() static
LayoutDirection | get_layout_direction() const
float | get_output_max_linear_value() const
Vector2i | get_position_with_decorations() const
Vector2i | get_size_with_decorations() const
Color | get_theme_color(name: StringName, theme_type: StringName = &"") const
int | get_theme_constant(name: StringName, theme_type: StringName = &"") const
float | get_theme_default_base_scale() const
Font | get_theme_default_font() const
int | get_theme_default_font_size() const
Font | get_theme_font(name: StringName, theme_type: StringName = &"") const
int | get_theme_font_size(name: StringName, theme_type: StringName = &"") const
Texture2D | get_theme_icon(name: StringName, theme_type: StringName = &"") const
StyleBox | get_theme_stylebox(name: StringName, theme_type: StringName = &"") const
int | get_window_id() const
void | grab_focus()
bool | has_focus() const
bool | has_theme_color(name: StringName, theme_type: StringName = &"") const
bool | has_theme_color_override(name: StringName) const
bool | has_theme_constant(name: StringName, theme_type: StringName = &"") const
bool | has_theme_constant_override(name: StringName) const
bool | has_theme_font(name: StringName, theme_type: StringName = &"") const
bool | has_theme_font_override(name: StringName) const
bool | has_theme_font_size(name: StringName, theme_type: StringName = &"") const
bool | has_theme_font_size_override(name: StringName) const
bool | has_theme_icon(name: StringName, theme_type: StringName = &"") const
bool | has_theme_icon_override(name: StringName) const
bool | has_theme_stylebox(name: StringName, theme_type: StringName = &"") const
bool | has_theme_stylebox_override(name: StringName) const
void | hide()
bool | is_embedded() const
bool | is_layout_rtl() const
bool | is_maximize_allowed() const
bool | is_using_font_oversampling() const
void | move_to_center()
void | move_to_foreground()
void | popup(rect: Rect2i = Rect2i(0, 0, 0, 0))
void | popup_centered(minsize: Vector2i = Vector2i(0, 0))
void | popup_centered_clamped(minsize: Vector2i = Vector2i(0, 0), fallback_ratio: float = 0.75)
void | popup_centered_ratio(ratio: float = 0.8)
void | popup_exclusive(from_node: Node, rect: Rect2i = Rect2i(0, 0, 0, 0))
void | popup_exclusive_centered(from_node: Node, minsize: Vector2i = Vector2i(0, 0))
void | popup_exclusive_centered_clamped(from_node: Node, minsize: Vector2i = Vector2i(0, 0), fallback_ratio: float = 0.75)
void | popup_exclusive_centered_ratio(from_node: Node, ratio: float = 0.8)
void | popup_exclusive_on_parent(from_node: Node, parent_rect: Rect2i)
void | popup_on_parent(parent_rect: Rect2i)
void | remove_theme_color_override(name: StringName)
void | remove_theme_constant_override(name: StringName)
void | remove_theme_font_override(name: StringName)
void | remove_theme_font_size_override(name: StringName)
void | remove_theme_icon_override(name: StringName)
void | remove_theme_stylebox_override(name: StringName)
void | request_attention()
void | reset_size()
void | set_flag(flag: Flags, enabled: bool)
void | set_ime_active(active: bool)
void | set_ime_position(position: Vector2i)
void | set_layout_direction(direction: LayoutDirection)
void | set_taskbar_progress_state(state: ProgressState)
void | set_taskbar_progress_value(value: float)
void | set_unparent_when_invisible(unparent: bool)
void | set_use_font_oversampling(enable: bool)
void | show()
void | start_drag()
void | start_resize(edge: WindowResizeEdge)

## Theme Properties

Color | title_color | Color(0.875, 0.875, 0.875, 1)
Color | title_outline_modulate | Color(0, 0, 0, 1)
int | close_h_offset | 18
int | close_v_offset | 24
int | resize_margin | 4
int | title_height | 36
int | title_outline_size | 0
Font | title_font |
int | title_font_size |
Texture2D | close |
Texture2D | close_pressed |
StyleBox | embedded_border |
StyleBox | embedded_unfocused_border |

---

## Signals

about_to_popup() 

Emitted right after popup() call, before the Window appears or does anything.

---

close_requested() 

Emitted when the Window's close button is pressed or when popup_window is enabled and user clicks outside the window.

This signal can be used to handle window closing, e.g. by connecting it to hide().

---

dpi_changed() 

Emitted when the Window's DPI changes as a result of OS-level changes (e.g. moving the window from a Retina display to a lower resolution one).

Note: Only implemented on macOS and Linux (Wayland).

---

files_dropped(files: PackedStringArray) 

Emitted when files are dragged from the OS file manager and dropped in the game window. The argument is a list of file paths.

```gdscript
func _ready():
    get_window().files_dropped.connect(on_files_dropped)
func on_files_dropped(files):
    print(files)
```

Note: This signal only works with native windows, i.e. the main window and Window-derived nodes when Viewport.gui_embed_subwindows is disabled in the main viewport.

---

focus_entered() 

Emitted when the Window gains focus.

---

focus_exited() 

Emitted when the Window loses its focus.

---

go_back_requested() 

Emitted when a go back request is sent (e.g. pressing the "Back" button on Android), right after Node.NOTIFICATION_WM_GO_BACK_REQUEST.

---

mouse_entered() 

Emitted when the mouse cursor enters the Window's visible area, that is not occluded behind other Controls or windows, provided its Viewport.gui_disable_input is false and regardless if it's currently focused or not.

---

mouse_exited() 

Emitted when the mouse cursor leaves the Window's visible area, that is not occluded behind other Controls or windows, provided its Viewport.gui_disable_input is false and regardless if it's currently focused or not.

---

nonclient_window_input(event: InputEvent) 

Emitted when the mouse event is received by the custom decoration area defined by nonclient_area, and normal input to the window is blocked (such as when it has an exclusive child opened). event's position is in the embedder's coordinate system.

---

output_max_linear_value_changed(output_max_linear_value: float) 

Emitted when the output max linear value returned by get_output_max_linear_value() has changed. This occurs when HDR output is enabled or disabled and when any HDR output luminance values of the window have changed, such as when the player adjusts their screen brightness setting or moves the window to a different screen. output_max_linear_value is the new value.

---

theme_changed() 

Emitted when the NOTIFICATION_THEME_CHANGED notification is sent.

---

title_changed() 

Emitted when window title bar text is changed.

---

titlebar_changed() 

Emitted when window title bar decorations are changed, e.g. macOS window enter/exit full screen mode, or extend-to-title flag is changed.

---

visibility_changed() 

Emitted when Window is made visible or disappears.

---

window_input(event: InputEvent) 

Emitted when the Window is currently focused and receives any input, passing the received event as an argument. The event's position, if present, is in the embedder's coordinate system.

---

## Enumerations

enum Mode
Mode MODE_WINDOWED = 0

Windowed mode, i.e. Window doesn't occupy the whole screen (unless set to the size of the screen).

Mode MODE_MINIMIZED = 1

Minimized window mode, i.e. Window is not visible and available on window manager's window list. Normally happens when the minimize button is pressed.

Mode MODE_MAXIMIZED = 2

Maximized window mode, i.e. Window will occupy whole screen area except task bar and still display its borders. Normally happens when the maximize button is pressed.

Mode MODE_FULLSCREEN = 3

Full screen mode with full multi-window support.

Full screen window covers the entire display area of a screen and has no decorations. The display's video mode is not changed.

On Android: This enables immersive mode.

On macOS: A new desktop is used to display the running project.

Note: Regardless of the platform, enabling full screen will change the window size to match the monitor's size. Therefore, make sure your project supports multiple resolutions when enabling full screen mode.

Mode MODE_EXCLUSIVE_FULLSCREEN = 4

A single window full screen mode. This mode has less overhead, but only one window can be open on a given screen at a time (opening a child window or application switching will trigger a full screen transition).

Full screen window covers the entire display area of a screen and has no border or decorations. The display's video mode is not changed.

Note: This mode might not work with screen recording software.

On Android: This enables immersive mode.

On Windows: Depending on video driver, full screen transition might cause screens to go black for a moment.

On macOS: A new desktop is used to display the running project. Exclusive full screen mode prevents Dock and Menu from showing up when the mouse pointer is hovering the edge of the screen.

On Linux (X11): Exclusive full screen mode bypasses compositor.

On Linux (Wayland): Equivalent to MODE_FULLSCREEN.

Note: Regardless of the platform, enabling full screen will change the window size to match the monitor's size. Therefore, make sure your project supports multiple resolutions when enabling full screen mode.

---

enum Flags
Flags FLAG_RESIZE_DISABLED = 0

The window can't be resized by dragging its resize grip. It's still possible to resize the window using size. This flag is ignored for full screen windows. Set with unresizable.

Note: This flag is implemented on Linux (X11), macOS, Windows, and embedded windows.

Flags FLAG_BORDERLESS = 1

The window do not have native title bar and other decorations. This flag is ignored for full-screen windows. Set with borderless.

Note: This flag is implemented on Linux (X11/Wayland), macOS, Windows, and embedded windows.

Flags FLAG_ALWAYS_ON_TOP = 2

The window is floating on top of all other windows. This flag is ignored for full-screen windows. Set with always_on_top.

Note: This flag is implemented on Linux (X11), macOS, Windows, and embedded windows.

Flags FLAG_TRANSPARENT = 3

The window background can be transparent. Set with transparent.

Note: This flag has no effect if either ProjectSettings.display/window/per_pixel_transparency/allowed, or the window's Viewport.transparent_bg is set to false.

Note: Transparency support is implemented on Linux (X11/Wayland), macOS, Windows, and embedded windows.

Flags FLAG_NO_FOCUS = 4

The window can't be focused. No-focus window will ignore all input, except mouse clicks. Set with unfocusable.

Note: This flag is implemented on Linux (X11), macOS, Windows, and embedded windows.

Flags FLAG_POPUP = 5

Window is part of menu or OptionButton dropdown. This flag can't be changed when the window is visible. An active popup window will exclusively receive all input, without stealing focus from its parent. Popup windows are automatically closed when uses click outside it, or when an application is switched. Popup window must have transient parent set (see transient).

Note: This flag is implemented on Linux (X11/Wayland), macOS, Windows, and embedded Popup windows.

Flags FLAG_EXTEND_TO_TITLE = 6

Window content is expanded to the full size of the window. Unlike borderless window, the frame is left intact and can be used to resize the window, title bar is transparent, but have minimize/maximize/close buttons. Set with extend_to_title.

Note: This flag has no effect in embedded windows.

Note: This flag is implemented only on macOS.

Flags FLAG_MOUSE_PASSTHROUGH = 7

All mouse events are passed to the underlying window of the same application.

Note: This flag has no effect in embedded windows.

Note: This flag is implemented on Linux (X11), macOS, Windows.

Flags FLAG_SHARP_CORNERS = 8

Window style is overridden, forcing sharp corners.

Note: This flag has no effect in embedded windows.

Note: This flag is implemented only on Windows (11).

Flags FLAG_EXCLUDE_FROM_CAPTURE = 9

Windows is excluded from screenshots taken by DisplayServer.screen_get_image(), DisplayServer.screen_get_image_rect(), and DisplayServer.screen_get_pixel().

Note: This flag has no effect in embedded windows.

Note: This flag is implemented on macOS and Windows (10, 20H1).

Note: Setting this flag will prevent standard screenshot methods from capturing a window image, but does NOT guarantee that other apps won't be able to capture an image. It should not be used as a DRM or security measure.

Flags FLAG_POPUP_WM_HINT = 10

Signals the window manager that this window is supposed to be an implementation-defined "popup" (usually a floating, borderless, untileable and immovable child window).

Note: This flag has no effect in embedded windows.

Note: This flag is implemented on Linux (Wayland).

Flags FLAG_MINIMIZE_DISABLED = 11

Window minimize button is disabled.

Note: This flag has no effect in embedded windows.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

Flags FLAG_MAXIMIZE_DISABLED = 12

Window maximize button is disabled.

Note: This flag has no effect in embedded windows.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

Flags FLAG_MAX = 13

Max value of the Flags.

---

enum ContentScaleMode
ContentScaleMode CONTENT_SCALE_MODE_DISABLED = 0

The content will not be scaled to match the Window's size (content_scale_size is ignored).

ContentScaleMode CONTENT_SCALE_MODE_CANVAS_ITEMS = 1

The content will be rendered at the target size. This is more performance-expensive than CONTENT_SCALE_MODE_VIEWPORT, but provides better results.

ContentScaleMode CONTENT_SCALE_MODE_VIEWPORT = 2

The content will be rendered at the base size and then scaled to the target size. More performant than CONTENT_SCALE_MODE_CANVAS_ITEMS, but results in pixelated image.

---

enum ContentScaleAspect
ContentScaleAspect CONTENT_SCALE_ASPECT_IGNORE = 0

The aspect will be ignored. Scaling will simply stretch the content to fit the target size.

ContentScaleAspect CONTENT_SCALE_ASPECT_KEEP = 1

The content's aspect will be preserved. If the target size has different aspect from the base one, the image will be centered and black bars will appear on left and right sides.

ContentScaleAspect CONTENT_SCALE_ASPECT_KEEP_WIDTH = 2

The content can be expanded vertically. Scaling horizontally will result in keeping the width ratio and then black bars on left and right sides.

ContentScaleAspect CONTENT_SCALE_ASPECT_KEEP_HEIGHT = 3

The content can be expanded horizontally. Scaling vertically will result in keeping the height ratio and then black bars on top and bottom sides.

ContentScaleAspect CONTENT_SCALE_ASPECT_EXPAND = 4

The content's aspect will be preserved. If the target size has different aspect from the base one, the content will stay in the top-left corner and add an extra visible area in the stretched space.

---

enum ContentScaleStretch
ContentScaleStretch CONTENT_SCALE_STRETCH_FRACTIONAL = 0

The content will be stretched according to a fractional factor. This fills all the space available in the window, but allows "pixel wobble" to occur due to uneven pixel scaling.

ContentScaleStretch CONTENT_SCALE_STRETCH_INTEGER = 1

The content will be stretched only according to an integer factor, preserving sharp pixels. This may leave a black background visible on the window's edges depending on the window size.

---

enum LayoutDirection
LayoutDirection LAYOUT_DIRECTION_INHERITED = 0

Automatic layout direction, determined from the parent window layout direction.

LayoutDirection LAYOUT_DIRECTION_APPLICATION_LOCALE = 1

Automatic layout direction, determined from the current locale.

LayoutDirection LAYOUT_DIRECTION_LTR = 2

Left-to-right layout direction.

LayoutDirection LAYOUT_DIRECTION_RTL = 3

Right-to-left layout direction.

LayoutDirection LAYOUT_DIRECTION_SYSTEM_LOCALE = 4

Automatic layout direction, determined from the system locale.

LayoutDirection LAYOUT_DIRECTION_MAX = 5

Represents the size of the LayoutDirection enum.

LayoutDirection LAYOUT_DIRECTION_LOCALE = 1

Deprecated: Use LAYOUT_DIRECTION_APPLICATION_LOCALE instead.

---

enum WindowInitialPosition
WindowInitialPosition WINDOW_INITIAL_POSITION_ABSOLUTE = 0

Initial window position is determined by position.

WindowInitialPosition WINDOW_INITIAL_POSITION_CENTER_PRIMARY_SCREEN = 1

Initial window position is the center of the primary screen.

WindowInitialPosition WINDOW_INITIAL_POSITION_CENTER_MAIN_WINDOW_SCREEN = 2

Initial window position is the center of the main window screen.

WindowInitialPosition WINDOW_INITIAL_POSITION_CENTER_OTHER_SCREEN = 3

Initial window position is the center of current_screen screen.

WindowInitialPosition WINDOW_INITIAL_POSITION_CENTER_SCREEN_WITH_MOUSE_FOCUS = 4

Initial window position is the center of the screen containing the mouse pointer.

WindowInitialPosition WINDOW_INITIAL_POSITION_CENTER_SCREEN_WITH_KEYBOARD_FOCUS = 5

Initial window position is the center of the screen containing the window with the keyboard focus.

---

## Constants

NOTIFICATION_VISIBILITY_CHANGED = 30 

Emitted when Window's visibility changes, right before visibility_changed.

NOTIFICATION_THEME_CHANGED = 32 

Sent when the node needs to refresh its theme items. This happens in one of the following cases:

- The theme property is changed on this node or any of its ancestors.
- The theme_type_variation property is changed on this node.
- The node enters the scene tree.

Note: As an optimization, this notification won't be sent from changes that occur while this node is outside of the scene tree. Instead, all of the theme item updates can be applied at once when the node enters the scene tree.

---

## Property Descriptions

String accessibility_description = "" 

- void set_accessibility_description(value: String)
- String get_accessibility_description()

The human-readable node description that is reported to assistive apps.

---

String accessibility_name = "" 

- void set_accessibility_name(value: String)
- String get_accessibility_name()

The human-readable node name that is reported to assistive apps.

---

bool always_on_top = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the window will be on top of all other windows. Does not work if transient is enabled.

---

bool auto_translate 

- void set_auto_translate(value: bool)
- bool is_auto_translating()

Deprecated: Use Node.auto_translate_mode and Node.can_auto_translate() instead.

Toggles if any text should automatically change to its translated version depending on the current locale.

---

bool borderless = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the window will have no borders.

---

ContentScaleAspect content_scale_aspect = 0 

- void set_content_scale_aspect(value: ContentScaleAspect)
- ContentScaleAspect get_content_scale_aspect()

Specifies how the content's aspect behaves when the Window is resized. The base aspect is determined by content_scale_size.

---

float content_scale_factor = 1.0 

- void set_content_scale_factor(value: float)
- float get_content_scale_factor()

Specifies the base scale of Window's content when its size is equal to content_scale_size. See also Viewport.get_stretch_transform().

---

ContentScaleMode content_scale_mode = 0 

- void set_content_scale_mode(value: ContentScaleMode)
- ContentScaleMode get_content_scale_mode()

Specifies how the content is scaled when the Window is resized.

---

Vector2i content_scale_size = Vector2i(0, 0) 

- void set_content_scale_size(value: Vector2i)
- Vector2i get_content_scale_size()

The content's base size in "virtual" pixels. Not to be confused with size, which sets the actual window's physical size in pixels. If set to a value greater than 0 and content_scale_mode is set to a value other than CONTENT_SCALE_MODE_DISABLED, the Window's content will be scaled when the window is resized to a different size. Higher values will make the content appear smaller, as it will be able to fit more of the project in view. On the root Window, this is set to match ProjectSettings.display/window/size/viewport_width and ProjectSettings.display/window/size/viewport_height by default.

For example, when using CONTENT_SCALE_MODE_CANVAS_ITEMS and content_scale_size set to Vector2i(1280, 720), using a window size of 2560×1440 will make 2D elements appear at double their original size, as the content is scaled by a factor of 2.0 (2560.0 / 1280.0 = 2.0, 1440.0 / 720.0 = 2.0).

See the Base size section of the Multiple resolutions documentation for details.

---

ContentScaleStretch content_scale_stretch = 0 

- void set_content_scale_stretch(value: ContentScaleStretch)
- ContentScaleStretch get_content_scale_stretch()

The policy to use to determine the final scale factor for 2D elements. This affects how content_scale_factor is applied, in addition to the automatic scale factor determined by content_scale_size.

---

int current_screen 

- void set_current_screen(value: int)
- int get_current_screen()

The screen the window is currently on.

---

bool exclude_from_capture = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window is excluded from screenshots taken by DisplayServer.screen_get_image(), DisplayServer.screen_get_image_rect(), and DisplayServer.screen_get_pixel().

Note: This property is implemented on macOS and Windows.

Note: Enabling this setting will prevent standard screenshot methods from capturing a window image, but does NOT guarantee that other apps won't be able to capture an image. It should not be used as a DRM or security measure.

---

bool exclusive = false 

- void set_exclusive(value: bool)
- bool is_exclusive()

If true, the Window will be in exclusive mode. Exclusive windows are always on top of their parent and will block all input going to the parent Window.

Needs transient enabled to work.

---

bool extend_to_title = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window contents is expanded to the full size of the window, window title bar is transparent.

Note: This property is implemented only on macOS.

Note: This property only works with native windows.

---

bool force_native = false 

- void set_force_native(value: bool)
- bool get_force_native()

If true, native window will be used regardless of parent viewport and project settings.

---

bool hdr_output_requested = false 

- void set_hdr_output_requested(value: bool)
- bool is_hdr_output_requested()

If true, requests HDR output for the Window, falling back to SDR if not supported, and automatically switching between HDR and SDR as the window moves between screens, screen capabilities change, or system settings are modified. This will internally force Viewport.use_hdr_2d to be enabled on the main Viewport. All other SubViewport of this Window must have their Viewport.use_hdr_2d property enabled to produce HDR output.

---

WindowInitialPosition initial_position = 0 

- void set_initial_position(value: WindowInitialPosition)
- WindowInitialPosition get_initial_position()

Specifies the initial type of position for the Window.

---

bool keep_title_visible = false 

- void set_keep_title_visible(value: bool)
- bool get_keep_title_visible()

If true, the Window width is expanded to keep the title bar text fully visible.

---

Vector2i max_size = Vector2i(0, 0) 

- void set_max_size(value: Vector2i)
- Vector2i get_max_size()

If non-zero, the Window can't be resized to be bigger than this size.

Note: This property will be ignored if the value is lower than min_size.

---

bool maximize_disabled = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window's maximize button is disabled.

Note: If both minimize and maximize buttons are disabled, buttons are fully hidden, and only close button is visible.

Note: This property is implemented only on macOS and Windows.

---

Vector2i min_size = Vector2i(0, 0) 

- void set_min_size(value: Vector2i)
- Vector2i get_min_size()

If non-zero, the Window can't be resized to be smaller than this size.

Note: This property will be ignored in favor of get_contents_minimum_size() if wrap_controls is enabled and if its size is bigger.

---

bool minimize_disabled = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window's minimize button is disabled.

Note: If both minimize and maximize buttons are disabled, buttons are fully hidden, and only close button is visible.

Note: This property is implemented only on macOS and Windows.

---

Mode mode = 0 

- void set_mode(value: Mode)
- Mode get_mode()

Set's the window's current mode.

Note: Fullscreen mode is not exclusive full screen on Windows and Linux.

Note: This method only works with native windows, i.e. the main window and Window-derived nodes when Viewport.gui_embed_subwindows is disabled in the main viewport.

---

bool mouse_passthrough = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, all mouse events will be passed to the underlying window of the same application. See also mouse_passthrough_polygon.

Note: This property is implemented on Linux (X11), macOS and Windows.

Note: This property only works with native windows.

---

PackedVector2Array mouse_passthrough_polygon = PackedVector2Array() 

- void set_mouse_passthrough_polygon(value: PackedVector2Array)
- PackedVector2Array get_mouse_passthrough_polygon()

Sets a polygonal region of the window which accepts mouse events. Mouse events outside the region will be passed through.

Passing an empty array will disable passthrough support (all mouse events will be intercepted by the window, which is the default behavior).

```
# Set region, using Path2D node.
$Window.mouse_passthrough_polygon = $Path2D.curve.get_baked_points()
# Set region, using Polygon2D node.
$Window.mouse_passthrough_polygon = $Polygon2D.polygon
# Reset region to default.
$Window.mouse_passthrough_polygon = []
```

```
// Set region, using Path2D node.
GetNode("Window").MousePassthroughPolygon = GetNode("Path2D").Curve.GetBakedPoints();
// Set region, using Polygon2D node.
GetNode("Window").MousePassthroughPolygon = GetNode("Polygon2D").Polygon;
// Reset region to default.
GetNode("Window").MousePassthroughPolygon = [];
```

Note: This property is ignored if mouse_passthrough is set to true.

Note: On Windows, the portion of a window that lies outside the region is not drawn, while on Linux (X11) and macOS it is.

Note: This property is implemented on Linux (X11), macOS and Windows.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

Rect2i nonclient_area = Rect2i(0, 0, 0, 0) 

- void set_nonclient_area(value: Rect2i)
- Rect2i get_nonclient_area()

If set, defines the window's custom decoration area which will receive mouse input, even if normal input to the window is blocked (such as when it has an exclusive child opened). See also nonclient_window_input.

---

bool popup_window = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window will be considered a popup. Popups are sub-windows that don't show as separate windows in system's window manager's window list and will send close request when anything is clicked outside of them (unless exclusive is enabled).

---

bool popup_wm_hint = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window will signal to the window manager that it is supposed to be an implementation-defined "popup" (usually a floating, borderless, untileable and immovable child window).

---

Vector2i position = Vector2i(0, 0) 

- void set_position(value: Vector2i)
- Vector2i get_position()

The window's position in pixels.

If ProjectSettings.display/window/subwindows/embed_subwindows is false, the position is in absolute screen coordinates. This typically applies to editor plugins. If the setting is true, the window's position is in the coordinates of its parent Viewport.

Note: This property only works if initial_position is set to WINDOW_INITIAL_POSITION_ABSOLUTE.

---

bool sharp_corners = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window will override the OS window style to display sharp corners.

Note: This property is implemented only on Windows (11).

Note: This property only works with native windows.

---

Vector2i size = Vector2i(100, 100) 

- void set_size(value: Vector2i)
- Vector2i get_size()

The window's size in pixels. See also content_scale_size, which doesn't set the window's physical size but affects how scaling works relative to the current content_scale_mode.

---

Theme theme 

- void set_theme(value: Theme)
- Theme get_theme()

The Theme resource this node and all its Control and Window children use. If a child node has its own Theme resource set, theme items are merged with child's definitions having higher priority.

Note: Window styles will have no effect unless the window is embedded.

---

StringName theme_type_variation = &"" 

- void set_theme_type_variation(value: StringName)
- StringName get_theme_type_variation()

The name of a theme type variation used by this Window to look up its own theme items. See Control.theme_type_variation for more details.

---

String title = "" 

- void set_title(value: String)
- String get_title()

The window's title. If the Window is native, title styles set in Theme will have no effect.

---

bool transient = false 

- void set_transient(value: bool)
- bool is_transient()

If true, the Window is transient, i.e. it's considered a child of another Window. The transient window will be destroyed with its transient parent and will return focus to their parent when closed. The transient window is displayed on top of a non-exclusive full-screen parent window. Transient windows can't enter full-screen mode.

Note that behavior might be different depending on the platform.

---

bool transient_to_focused = false 

- void set_transient_to_focused(value: bool)
- bool is_transient_to_focused()

If true, and the Window is transient, this window will (at the time of becoming visible) become transient to the currently focused window instead of the immediate parent window in the hierarchy. Note that the transient parent is assigned at the time this window becomes visible, so changing it afterwards has no effect until re-shown.

---

bool transparent = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window's background can be transparent. This is best used with embedded windows.

Note: Transparency support is implemented on Linux, macOS and Windows, but availability might vary depending on GPU driver, display manager, and compositor capabilities.

Note: This property has no effect if ProjectSettings.display/window/per_pixel_transparency/allowed is set to false.

---

bool unfocusable = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the Window can't be focused nor interacted with. It can still be visible.

---

bool unresizable = false 

- void set_flag(flag: Flags, enabled: bool)
- bool get_flag(flag: Flags) const

If true, the window can't be resized.

---

bool visible = true 

- void set_visible(value: bool)
- bool is_visible()

If true, the window is visible.

---

bool wrap_controls = false 

- void set_wrap_controls(value: bool)
- bool is_wrapping_controls()

If true, the window's size will automatically update when a child node is added or removed, ignoring min_size if the new size is bigger.

If false, you need to call child_controls_changed() manually.

---

## Method Descriptions

Vector2 _get_contents_minimum_size() virtual const 

Virtual method to be implemented by the user. Overrides the value returned by get_contents_minimum_size().

---

void add_theme_color_override(name: StringName, color: Color) 

Creates a local override for a theme Color with the specified name. Local overrides always take precedence when fetching theme items for the control. An override can be removed with remove_theme_color_override().

See also get_theme_color() and Control.add_theme_color_override() for more details.

---

void add_theme_constant_override(name: StringName, constant: int) 

Creates a local override for a theme constant with the specified name. Local overrides always take precedence when fetching theme items for the control. An override can be removed with remove_theme_constant_override().

See also get_theme_constant().

---

void add_theme_font_override(name: StringName, font: Font) 

Creates a local override for a theme Font with the specified name. Local overrides always take precedence when fetching theme items for the control. An override can be removed with remove_theme_font_override().

See also get_theme_font().

---

void add_theme_font_size_override(name: StringName, font_size: int) 

Creates a local override for a theme font size with the specified name. Local overrides always take precedence when fetching theme items for the control. An override can be removed with remove_theme_font_size_override().

See also get_theme_font_size().

---

void add_theme_icon_override(name: StringName, texture: Texture2D) 

Creates a local override for a theme icon with the specified name. Local overrides always take precedence when fetching theme items for the control. An override can be removed with remove_theme_icon_override().

See also get_theme_icon().

---

void add_theme_stylebox_override(name: StringName, stylebox: StyleBox) 

Creates a local override for a theme StyleBox with the specified name. Local overrides always take precedence when fetching theme items for the control. An override can be removed with remove_theme_stylebox_override().

See also get_theme_stylebox() and Control.add_theme_stylebox_override() for more details.

---

void begin_bulk_theme_override() 

Prevents *_theme_*_override methods from emitting NOTIFICATION_THEME_CHANGED until end_bulk_theme_override() is called.

---

bool can_draw() const 

Returns whether the window is being drawn to the screen.

---

void child_controls_changed() 

Requests an update of the Window size to fit underlying Control nodes.

---

void end_bulk_theme_override() 

Ends a bulk theme override update. See begin_bulk_theme_override().

---

Vector2 get_contents_minimum_size() const 

Returns the combined minimum size from the child Control nodes of the window. Use child_controls_changed() to update it when child nodes have changed.

The value returned by this method can be overridden with _get_contents_minimum_size().

---

bool get_flag(flag: Flags) const 

Returns true if the flag is set.

---

Window get_focused_window() static 

Returns the focused window.

---

LayoutDirection get_layout_direction() const 

Returns layout direction and text writing direction.

---

float get_output_max_linear_value() const 

Returns the maximum value for linear color components that can be displayed in this window, regardless of SDR or HDR output. Returns 1.0 if HDR is not enabled or not supported. The output_max_linear_value_changed signal will be emitted whenever this value changes.

This value is used by tonemapping and other Environment effects to ensure that bright colors are presented in the range that can be displayed by this window. When using this maximum linear value in your project, it should only be used to present colors directly to the screen without tonemapping and without influencing lighting, post-processing effects, or surrounding color. The following is an example that produces the brightest purple color that the screen can produce:

```
func _process(_delta):
    # output_max_linear_value may change often, so do this every frame.
    var max_linear_value = get_window().get_output_max_linear_value()
    # Replace this with your color:
    var original_color = Color.PURPLE
    # Normalize to max_linear_value to produce the brightest color possible,
    # regardless of SDR or HDR output:
    var bright_color = normalize_color(original_color, max_linear_value)
func normalize_color(srgb_color, max_linear_value = 1.0):
    # Color must be linear-encoded to use math operations.
    var linear_color = srgb_color.srgb_to_linear()
    var max_rgb_value = maxf(linear_color.r, maxf(linear_color.g, linear_color.b))
    var brightness_scale = max_linear_value / max_rgb_value
    linear_color *= brightness_scale
    # Undo changes to the alpha channel, which should not be modified.
    linear_color.a = srgb_color.a
    # Convert back to nonlinear sRGB encoding, which is required for Color in
    # Godot unless stated otherwise.
    return linear_color.linear_to_srgb()
```

Note: You will need to convert sRGB colors to linear before multiplying by this value to get correct results.

---

Vector2i get_position_with_decorations() const 

Returns the window's position including its border.

Note: If visible is false, this method returns the same value as position.

---

Vector2i get_size_with_decorations() const 

Returns the window's size including its border.

Note: If visible is false, this method returns the same value as size.

---

Color get_theme_color(name: StringName, theme_type: StringName = &"") const 

Returns a Color from the first matching Theme in the tree if that Theme has a color item with the specified name and theme_type.

See Control.get_theme_color() for more details.

---

int get_theme_constant(name: StringName, theme_type: StringName = &"") const 

Returns a constant from the first matching Theme in the tree if that Theme has a constant item with the specified name and theme_type.

See Control.get_theme_color() for more details.

---

float get_theme_default_base_scale() const 

Returns the default base scale value from the first matching Theme in the tree if that Theme has a valid Theme.default_base_scale value.

See Control.get_theme_color() for details.

---

Font get_theme_default_font() const 

Returns the default font from the first matching Theme in the tree if that Theme has a valid Theme.default_font value.

See Control.get_theme_color() for details.

---

int get_theme_default_font_size() const 

Returns the default font size value from the first matching Theme in the tree if that Theme has a valid Theme.default_font_size value.

See Control.get_theme_color() for details.

---

Font get_theme_font(name: StringName, theme_type: StringName = &"") const 

Returns a Font from the first matching Theme in the tree if that Theme has a font item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

int get_theme_font_size(name: StringName, theme_type: StringName = &"") const 

Returns a font size from the first matching Theme in the tree if that Theme has a font size item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

Texture2D get_theme_icon(name: StringName, theme_type: StringName = &"") const 

Returns an icon from the first matching Theme in the tree if that Theme has an icon item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

StyleBox get_theme_stylebox(name: StringName, theme_type: StringName = &"") const 

Returns a StyleBox from the first matching Theme in the tree if that Theme has a stylebox item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

int get_window_id() const 

Returns the ID of the window.

---

void grab_focus() 

Causes the window to grab focus, allowing it to receive user input.

---

bool has_focus() const 

Returns true if the window is focused.

---

bool has_theme_color(name: StringName, theme_type: StringName = &"") const 

Returns true if there is a matching Theme in the tree that has a color item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

bool has_theme_color_override(name: StringName) const 

Returns true if there is a local override for a theme Color with the specified name in this Control node.

See add_theme_color_override().

---

bool has_theme_constant(name: StringName, theme_type: StringName = &"") const 

Returns true if there is a matching Theme in the tree that has a constant item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

bool has_theme_constant_override(name: StringName) const 

Returns true if there is a local override for a theme constant with the specified name in this Control node.

See add_theme_constant_override().

---

bool has_theme_font(name: StringName, theme_type: StringName = &"") const 

Returns true if there is a matching Theme in the tree that has a font item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

bool has_theme_font_override(name: StringName) const 

Returns true if there is a local override for a theme Font with the specified name in this Control node.

See add_theme_font_override().

---

bool has_theme_font_size(name: StringName, theme_type: StringName = &"") const 

Returns true if there is a matching Theme in the tree that has a font size item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

bool has_theme_font_size_override(name: StringName) const 

Returns true if there is a local override for a theme font size with the specified name in this Control node.

See add_theme_font_size_override().

---

bool has_theme_icon(name: StringName, theme_type: StringName = &"") const 

Returns true if there is a matching Theme in the tree that has an icon item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

bool has_theme_icon_override(name: StringName) const 

Returns true if there is a local override for a theme icon with the specified name in this Control node.

See add_theme_icon_override().

---

bool has_theme_stylebox(name: StringName, theme_type: StringName = &"") const 

Returns true if there is a matching Theme in the tree that has a stylebox item with the specified name and theme_type.

See Control.get_theme_color() for details.

---

bool has_theme_stylebox_override(name: StringName) const 

Returns true if there is a local override for a theme StyleBox with the specified name in this Control node.

See add_theme_stylebox_override().

---

void hide() 

Hides the window. This is not the same as minimized state. Hidden window can't be interacted with and needs to be made visible with show().

---

bool is_embedded() const 

Returns true if the window is currently embedded in another window.

---

bool is_layout_rtl() const 

Returns true if the layout is right-to-left.

---

bool is_maximize_allowed() const 

Returns true if the window can be maximized (the maximize button is enabled).

---

bool is_using_font_oversampling() const 

Returns true if font oversampling is enabled. See set_use_font_oversampling().

---

void move_to_center() 

Centers the window in the current screen. If the window is embedded, it is centered in the embedder Viewport instead.

---

void move_to_foreground() 

Deprecated: Use grab_focus() instead.

Causes the window to grab focus, allowing it to receive user input.

---

void popup(rect: Rect2i = Rect2i(0, 0, 0, 0)) 

Shows the Window and makes it transient (see transient). If rect is provided, it will be set as the Window's size. Fails if called on the main window.

If ProjectSettings.display/window/subwindows/embed_subwindows is true (single-window mode), rect's coordinates are global and relative to the main window's top-left corner (excluding window decorations). If rect's position coordinates are negative, the window will be located outside the main window and may not be visible as a result.

If ProjectSettings.display/window/subwindows/embed_subwindows is false (multi-window mode), rect's coordinates are global and relative to the top-left corner of the leftmost screen. If rect's position coordinates are negative, the window will be placed at the top-left corner of the screen.

Note: rect must be in global coordinates if specified.

---

void popup_centered(minsize: Vector2i = Vector2i(0, 0)) 

Popups the Window at the center of the current screen, with optionally given minimum size. If the Window is embedded, it will be centered in the parent Viewport instead.

Note: Calling it with the default value of minsize is equivalent to calling it with size.

---

void popup_centered_clamped(minsize: Vector2i = Vector2i(0, 0), fallback_ratio: float = 0.75) 

Popups the Window centered inside its parent Window. fallback_ratio determines the maximum size of the Window, in relation to its parent.

Note: Calling it with the default value of minsize is equivalent to calling it with size.

---

void popup_centered_ratio(ratio: float = 0.8) 

If Window is embedded, popups the Window centered inside its embedder and sets its size as a ratio of embedder's size.

If Window is a native window, popups the Window centered inside the screen of its parent Window and sets its size as a ratio of the screen size.

---

void popup_exclusive(from_node: Node, rect: Rect2i = Rect2i(0, 0, 0, 0)) 

Attempts to parent this dialog to the last exclusive window relative to from_node, and then calls popup() on it. The dialog must have no current parent, otherwise the method fails.

See also set_unparent_when_invisible() and Node.get_last_exclusive_window().

---

void popup_exclusive_centered(from_node: Node, minsize: Vector2i = Vector2i(0, 0)) 

Attempts to parent this dialog to the last exclusive window relative to from_node, and then calls popup_centered() on it. The dialog must have no current parent, otherwise the method fails.

See also set_unparent_when_invisible() and Node.get_last_exclusive_window().

---

void popup_exclusive_centered_clamped(from_node: Node, minsize: Vector2i = Vector2i(0, 0), fallback_ratio: float = 0.75) 

Attempts to parent this dialog to the last exclusive window relative to from_node, and then calls popup_centered_clamped() on it. The dialog must have no current parent, otherwise the method fails.

See also set_unparent_when_invisible() and Node.get_last_exclusive_window().

---

void popup_exclusive_centered_ratio(from_node: Node, ratio: float = 0.8) 

Attempts to parent this dialog to the last exclusive window relative to from_node, and then calls popup_centered_ratio() on it. The dialog must have no current parent, otherwise the method fails.

See also set_unparent_when_invisible() and Node.get_last_exclusive_window().

---

void popup_exclusive_on_parent(from_node: Node, parent_rect: Rect2i) 

Attempts to parent this dialog to the last exclusive window relative to from_node, and then calls popup_on_parent() on it. The dialog must have no current parent, otherwise the method fails.

See also set_unparent_when_invisible() and Node.get_last_exclusive_window().

---

void popup_on_parent(parent_rect: Rect2i) 

Popups the Window with a position shifted by parent Window's position. If the Window is embedded, has the same effect as popup().

---

void remove_theme_color_override(name: StringName) 

Removes a local override for a theme Color with the specified name previously added by add_theme_color_override() or via the Inspector dock.

---

void remove_theme_constant_override(name: StringName) 

Removes a local override for a theme constant with the specified name previously added by add_theme_constant_override() or via the Inspector dock.

---

void remove_theme_font_override(name: StringName) 

Removes a local override for a theme Font with the specified name previously added by add_theme_font_override() or via the Inspector dock.

---

void remove_theme_font_size_override(name: StringName) 

Removes a local override for a theme font size with the specified name previously added by add_theme_font_size_override() or via the Inspector dock.

---

void remove_theme_icon_override(name: StringName) 

Removes a local override for a theme icon with the specified name previously added by add_theme_icon_override() or via the Inspector dock.

---

void remove_theme_stylebox_override(name: StringName) 

Removes a local override for a theme StyleBox with the specified name previously added by add_theme_stylebox_override() or via the Inspector dock.

---

void request_attention() 

Tells the OS that the Window needs an attention. This makes the window stand out in some way depending on the system, e.g. it might blink on the task bar.

---

void reset_size() 

Resets the size to the minimum size, which is the max of min_size and (if wrap_controls is enabled) get_contents_minimum_size(). This is equivalent to calling set_size(Vector2i()) (or any size below the minimum).

---

void set_flag(flag: Flags, enabled: bool) 

Sets a specified window flag.

---

void set_ime_active(active: bool) 

If active is true, enables system's native IME (Input Method Editor).

---

void set_ime_position(position: Vector2i) 

Moves IME to the given position.

---

void set_layout_direction(direction: LayoutDirection) 

Sets layout direction and text writing direction. Right-to-left layouts are necessary for certain languages (e.g. Arabic and Hebrew).

---

void set_taskbar_progress_state(state: ProgressState) 

Sets the type and state of the progress bar on the taskbar/dock icon of the Window. See ProgressState for possible values and how each mode behaves.

Note: This method is implemented only on Windows and macOS.

---

void set_taskbar_progress_value(value: float) 

Creates a progress bar on the taskbar/dock icon of the Window if it does not exist, sets the progress of the icon.

value acts as a relative percentage value, ranges from 0.0 (lowest) to 1.0 (highest).

Note: This method is implemented only on Windows and macOS.

---

void set_unparent_when_invisible(unparent: bool) 

If unparent is true, the window is automatically unparented when going invisible.

Note: Make sure to keep a reference to the node, otherwise it will be orphaned. You also need to manually call Node.queue_free() to free the window if it's not parented.

---

void set_use_font_oversampling(enable: bool) 

Enables font oversampling. This makes fonts look better when they are scaled up.

---

void show() 

Makes the Window appear. This enables interactions with the Window and doesn't change any of its property other than visibility (unlike e.g. popup()).

---

void start_drag() 

Starts an interactive drag operation on the window, using the current mouse position. Call this method when handling a mouse button being pressed to simulate a pressed event on the window's title bar. Using this method allows the window to participate in space switching, tiling, and other system features.

---

void start_resize(edge: WindowResizeEdge) 

Starts an interactive resize operation on the window, using the current mouse position. Call this method when handling a mouse button being pressed to simulate a pressed event on the window's edge.

---

## Theme Property Descriptions

Color title_color = Color(0.875, 0.875, 0.875, 1) 

The color of the title's text.

---

Color title_outline_modulate = Color(0, 0, 0, 1) 

The color of the title's text outline.

---

int close_h_offset = 18 

Horizontal position offset of the close button, relative to the end of the title bar, towards the beginning of the title bar.

---

int close_v_offset = 24 

Vertical position offset of the close button, relative to the bottom of the title bar, towards the top of the title bar.

---

int resize_margin = 4 

Defines the outside margin at which the window border can be grabbed with mouse and resized.

---

int title_height = 36 

Height of the title bar.

---

int title_outline_size = 0 

The size of the title outline.

---

Font title_font 

The font used to draw the title.

---

int title_font_size 

The size of the title font.

---

Texture2D close 

The icon for the close button.

---

Texture2D close_pressed 

The icon for the close button when it's being pressed.

---

StyleBox embedded_border 

The background style used when the Window is embedded. Note that this is drawn only under the window's content, excluding the title. For proper borders and title bar style, you can use expand_margin_* properties of StyleBoxFlat.

Note: The content background will not be visible unless transparent is enabled.

---

StyleBox embedded_unfocused_border 

The background style used when the Window is embedded and unfocused.
# WorldEnvironment

Inherits: Node < Object

Default environment properties for the entire scene (post-processing effects, lighting and background settings).

## Description

The WorldEnvironment node is used to configure the default Environment for the scene.

The parameters defined in the WorldEnvironment can be overridden by an Environment node set on the current Camera3D. Additionally, only one WorldEnvironment may be instantiated in a given scene at a time.

The WorldEnvironment allows the user to specify default lighting parameters (e.g. ambient lighting), various post-processing effects (e.g. SSAO, DOF, Tonemapping), and how to draw the background (e.g. solid color, skybox). Usually, these are added in order to improve the realism/color balance of the scene.

## Tutorials

- Environment and post-processing
- 3D Material Testers Demo [https://godotengine.org/asset-library/asset/2742]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

CameraAttributes | camera_attributes
Compositor | compositor
Environment | environment

---

## Property Descriptions

CameraAttributes camera_attributes 

- void set_camera_attributes(value: CameraAttributes)
- CameraAttributes get_camera_attributes()

The default CameraAttributes resource to use if none set on the Camera3D.

---

Compositor compositor 

- void set_compositor(value: Compositor)
- Compositor get_compositor()

The default Compositor resource to use if none set on the Camera3D.

---

Environment environment 

- void set_environment(value: Environment)
- Environment get_environment()

The Environment resource used by this WorldEnvironment, defining the default properties.
# XRAnchor3D

Inherits: XRNode3D < Node3D < Node < Object

An anchor point in AR space.

## Description

The XRAnchor3D point is an XRNode3D that maps a real world location identified by the AR platform to a position within the game world. For example, as long as plane detection in ARKit is on, ARKit will identify and update the position of planes (tables, floors, etc.) and create anchors for them.

This node is mapped to one of the anchors through its unique ID. When you receive a signal that a new anchor is available, you should add this node to your scene for that anchor. You can predefine nodes and set the ID; the nodes will simply remain on (0, 0, 0) until a plane is recognized.

Keep in mind that, as long as plane detection is enabled, the size, placing and orientation of an anchor will be updated as the detection logic learns more about the real world out there especially if only part of the surface is in view.

## Tutorials

- XR documentation index

## Methods

Plane | get_plane() const
Vector3 | get_size() const

---

## Method Descriptions

Plane get_plane() const 

Returns a plane aligned with our anchor; handy for intersection testing.

---

Vector3 get_size() const 

Returns the estimated size of the plane that was detected. Say when the anchor relates to a table in the real world, this is the estimated size of the surface of that table.
# XRBodyModifier3D

Experimental: This class may be changed or removed in future versions.

Inherits: SkeletonModifier3D < Node3D < Node < Object

A node for driving body meshes from XRBodyTracker data.

## Description

This node uses body tracking data from an XRBodyTracker to pose the skeleton of a body mesh.

Positioning of the body is performed by creating an XRNode3D ancestor of the body mesh driven by the same XRBodyTracker.

The body tracking position-data is scaled by Skeleton3D.motion_scale when applied to the skeleton, which can be used to adjust the tracked body to match the scale of the body model.

## Tutorials

- XR documentation index

## Properties

StringName | body_tracker | &"/user/body_tracker"
BitField[BodyUpdate] | body_update | 7
BoneUpdate | bone_update | 0

---

## Enumerations

flags BodyUpdate: 

BodyUpdate BODY_UPDATE_UPPER_BODY = 1

The skeleton's upper body joints are updated.

BodyUpdate BODY_UPDATE_LOWER_BODY = 2

The skeleton's lower body joints are updated.

BodyUpdate BODY_UPDATE_HANDS = 4

The skeleton's hand joints are updated.

---

enum BoneUpdate
BoneUpdate BONE_UPDATE_FULL = 0

The skeleton's bones are fully updated (both position and rotation) to match the tracked bones.

BoneUpdate BONE_UPDATE_ROTATION_ONLY = 1

The skeleton's bones are only rotated to align with the tracked bones, preserving bone length.

BoneUpdate BONE_UPDATE_MAX = 2

Represents the size of the BoneUpdate enum.

---

## Property Descriptions

StringName body_tracker = &"/user/body_tracker" 

- void set_body_tracker(value: StringName)
- StringName get_body_tracker()

The name of the XRBodyTracker registered with XRServer to obtain the body tracking data from.

---

BitField[BodyUpdate] body_update = 7 

- void set_body_update(value: BitField[BodyUpdate])
- BitField[BodyUpdate] get_body_update()

Specifies the body parts to update.

---

BoneUpdate bone_update = 0 

- void set_bone_update(value: BoneUpdate)
- BoneUpdate get_bone_update()

Specifies the type of updates to perform on the bones.
# XRCamera3D

Inherits: Camera3D < Node3D < Node < Object

A camera node which automatically positions itself based on XR tracking data.

## Description

A camera node which automatically positions itself based on XR tracking data.

In contrast to XRController3D, the render thread has access to more up-to-date tracking data, and the location of the XRCamera3D node can lag a few milliseconds behind what is used for rendering.

Note: If Viewport.use_xr is true, most of the camera properties are overridden by the active XRInterface. The only properties that can be trusted are the near and far planes.

## Tutorials

- XR documentation index

## Properties

PhysicsInterpolationMode | physics_interpolation_mode | 2 (overrides Node)
# XRController3D

Inherits: XRNode3D < Node3D < Node < Object

A 3D node representing a spatially-tracked controller.

## Description

This is a helper 3D node that is linked to the tracking of controllers. It also offers several handy passthroughs to the state of buttons and such on the controllers.

Controllers are linked by their ID. You can create controller nodes before the controllers are available. If your game always uses two controllers (one for each hand), you can predefine the controllers with ID 1 and 2; they will become active as soon as the controllers are identified. If you expect additional controllers to be used, you should react to the signals and add XRController3D nodes to your scene.

The position of the controller node is automatically updated by the XRServer. This makes this node ideal to add child nodes to visualize the controller.

The current XRInterface defines the names of inputs. In the case of OpenXR, these are the names of actions in the current action set from the OpenXR action map.

## Tutorials

- XR documentation index

## Methods

float | get_float(name: StringName) const
Variant | get_input(name: StringName) const
TrackerHand | get_tracker_hand() const
Vector2 | get_vector2(name: StringName) const
bool | is_button_pressed(name: StringName) const

---

## Signals

button_pressed(action_name: String) 

Emitted when a button on this controller is pressed.

---

button_released(action_name: String) 

Emitted when a button on this controller is released.

---

input_float_changed(action_name: String, value: float) 

Emitted when a trigger or similar input on this controller changes value.

---

input_vector2_changed(action_name: String, value: Vector2) 

Emitted when a thumbstick or thumbpad on this controller is moved.

---

profile_changed(role: String) 

Emitted when the interaction profile on this controller is changed.

---

## Method Descriptions

float get_float(name: StringName) const 

Returns a numeric value for the input with the given name. This is used for triggers and grip sensors.

Note: The current XRInterface defines the name for each input. In the case of OpenXR, these are the names of actions in the current action set.

---

Variant get_input(name: StringName) const 

Returns a Variant for the input with the given name. This works for any input type, the variant will be typed according to the actions configuration.

Note: The current XRInterface defines the name for each input. In the case of OpenXR, these are the names of actions in the current action set.

---

TrackerHand get_tracker_hand() const 

Returns the hand holding this controller, if known.

---

Vector2 get_vector2(name: StringName) const 

Returns a Vector2 for the input with the given name. This is used for thumbsticks and thumbpads found on many controllers.

Note: The current XRInterface defines the name for each input. In the case of OpenXR, these are the names of actions in the current action set.

---

bool is_button_pressed(name: StringName) const 

Returns true if the button with the given name is pressed.

Note: The current XRInterface defines the name for each input. In the case of OpenXR, these are the names of actions in the current action set.
# XRFaceModifier3D

Experimental: This class may be changed or removed in future versions.

Inherits: Node3D < Node < Object

A node for driving standard face meshes from XRFaceTracker weights.

## Description

This node applies weights from an XRFaceTracker to a mesh with supporting face blend shapes.

The Unified Expressions [https://docs.vrcft.io/docs/tutorial-avatars/tutorial-avatars-extras/unified-blendshapes] blend shapes are supported, as well as ARKit and SRanipal blend shapes.

The node attempts to identify blend shapes based on name matching. Blend shapes should match the names listed in the Unified Expressions Compatibility [https://docs.vrcft.io/docs/tutorial-avatars/tutorial-avatars-extras/compatibility/overview] chart.

## Tutorials

- XR documentation index

## Properties

StringName | face_tracker | &"/user/face_tracker"
NodePath | target | NodePath("")

---

## Property Descriptions

StringName face_tracker = &"/user/face_tracker" 

- void set_face_tracker(value: StringName)
- StringName get_face_tracker()

The XRFaceTracker path.

---

NodePath target = NodePath("") 

- void set_target(value: NodePath)
- NodePath get_target()

The NodePath of the face MeshInstance3D.
# XRHandModifier3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

A node for driving hand meshes from XRHandTracker data.

## Description

This node uses hand tracking data from an XRHandTracker to pose the skeleton of a hand mesh.

Positioning of hands is performed by creating an XRNode3D ancestor of the hand mesh driven by the same XRHandTracker.

The hand tracking position-data is scaled by Skeleton3D.motion_scale when applied to the skeleton, which can be used to adjust the tracked hand to match the scale of the hand model.

## Tutorials

- XR documentation index

## Properties

BoneUpdate | bone_update | 0
StringName | hand_tracker | &"/user/hand_tracker/left"

---

## Enumerations

enum BoneUpdate
BoneUpdate BONE_UPDATE_FULL = 0

The skeleton's bones are fully updated (both position and rotation) to match the tracked bones.

BoneUpdate BONE_UPDATE_ROTATION_ONLY = 1

The skeleton's bones are only rotated to align with the tracked bones, preserving bone length.

BoneUpdate BONE_UPDATE_MAX = 2

Represents the size of the BoneUpdate enum.

---

## Property Descriptions

BoneUpdate bone_update = 0 

- void set_bone_update(value: BoneUpdate)
- BoneUpdate get_bone_update()

Specifies the type of updates to perform on the bones.

---

StringName hand_tracker = &"/user/hand_tracker/left" 

- void set_hand_tracker(value: StringName)
- StringName get_hand_tracker()

The name of the XRHandTracker registered with XRServer to obtain the hand tracking data from.
# XRNode3D

Inherits: Node3D < Node < Object

Inherited By: XRAnchor3D, XRController3D

A 3D node that has its position automatically updated by the XRServer.

## Description

This node can be bound to a specific pose of an XRPositionalTracker and will automatically have its Node3D.transform updated by the XRServer. Nodes of this type must be added as children of the XROrigin3D node.

## Tutorials

- XR documentation index

## Properties

PhysicsInterpolationMode | physics_interpolation_mode | 2 (overrides Node)
StringName | pose | &"default"
bool | show_when_tracked | false
StringName | tracker | &""

## Methods

bool | get_has_tracking_data() const
bool | get_is_active() const
XRPose | get_pose()
void | trigger_haptic_pulse(action_name: String, frequency: float, amplitude: float, duration_sec: float, delay_sec: float)

---

## Signals

tracking_changed(tracking: bool) 

Emitted when the tracker starts or stops receiving updated tracking data for the pose being tracked. The tracking argument indicates whether the tracker is getting updated tracking data.

---

## Property Descriptions

StringName pose = &"default" 

- void set_pose_name(value: StringName)
- StringName get_pose_name()

The name of the pose we're bound to. Which poses a tracker supports is not known during design time.

Godot defines number of standard pose names such as aim and grip but other may be configured within a given XRInterface.

---

bool show_when_tracked = false 

- void set_show_when_tracked(value: bool)
- bool get_show_when_tracked()

Enables showing the node when tracking starts, and hiding the node when tracking is lost.

---

StringName tracker = &"" 

- void set_tracker(value: StringName)
- StringName get_tracker()

The name of the tracker we're bound to. Which trackers are available is not known during design time.

Godot defines a number of standard trackers such as left_hand and right_hand but others may be configured within a given XRInterface.

---

## Method Descriptions

bool get_has_tracking_data() const 

Returns true if the tracker has current tracking data for the pose being tracked.

---

bool get_is_active() const 

Returns true if the tracker has been registered and the pose is being tracked.

---

XRPose get_pose() 

Returns the XRPose containing the current state of the pose being tracked. This gives access to additional properties of this pose.

---

void trigger_haptic_pulse(action_name: String, frequency: float, amplitude: float, duration_sec: float, delay_sec: float) 

Triggers a haptic pulse on a device associated with this interface.

action_name is the name of the action for this pulse.

frequency is the frequency of the pulse, set to 0.0 to have the system use a default frequency.

amplitude is the amplitude of the pulse between 0.0 and 1.0.

duration_sec is the duration of the pulse in seconds.

delay_sec is a delay in seconds before the pulse is given.
# XROrigin3D

Inherits: Node3D < Node < Object

The origin point in AR/VR.

## Description

This is a special node within the AR/VR system that maps the physical location of the center of our tracking space to the virtual location within our game world.

Multiple origin points can be added to the scene tree, but only one can used at a time. All the XRCamera3D, XRController3D, and XRAnchor3D nodes should be direct children of this node for spatial tracking to work correctly.

It is the position of this node that you update when your character needs to move through your game world while we're not moving in the real world. Movement in the real world is always in relation to this origin point.

For example, if your character is driving a car, the XROrigin3D node should be a child node of this car. Or, if you're implementing a teleport system to move your character, you should change the position of this node.

## Tutorials

- XR documentation index

## Properties

bool | current | false
float | world_scale | 1.0

---

## Property Descriptions

bool current = false 

- void set_current(value: bool)
- bool is_current()

If true, this origin node is currently being used by the XRServer. Only one origin point can be used at a time.

---

float world_scale = 1.0 

- void set_world_scale(value: float)
- float get_world_scale()

The scale of the game world compared to the real world. This is the same as XRServer.world_scale. By default, most AR/VR platforms assume that 1 game unit corresponds to 1 real world meter.
