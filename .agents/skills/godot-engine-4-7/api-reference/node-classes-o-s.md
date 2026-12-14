# OpenXRCompositionLayerQuad

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRCompositionLayer < Node3D < Node < Object

An OpenXR composition layer that is rendered as a quad.

## Description

An OpenXR composition layer that allows rendering a SubViewport on a quad.

## Properties

Vector2 | quad_size | Vector2(1, 1)

---

## Property Descriptions

Vector2 quad_size = Vector2(1, 1) 

- void set_quad_size(value: Vector2)
- Vector2 get_quad_size()

The dimensions of the quad.
# OpenXRHand

Deprecated: Use XRHandModifier3D instead.

Inherits: Node3D < Node < Object

Node supporting hand and finger tracking in OpenXR.

## Description

This node enables OpenXR's hand tracking functionality. The node should be a child node of an XROrigin3D node, tracking will update its position to the player's tracked hand Palm joint location (the center of the middle finger's metacarpal bone). This node also updates the skeleton of a properly skinned hand or avatar model.

If the skeleton is a hand (one of the hand bones is the root node of the skeleton), then the skeleton will be placed relative to the hand palm location and the hand mesh and skeleton should be children of the OpenXRHand node.

If the hand bones are part of a full skeleton, then the root of the hand will keep its location with the assumption that IK is used to position the hand and arm.

By default the skeleton hand bones are repositioned to match the size of the tracked hand. To preserve the modeled bone sizes change bone_update to apply rotation only.

## Properties

BoneUpdate | bone_update | 0
Hands | hand | 0
NodePath | hand_skeleton | NodePath("")
MotionRange | motion_range | 0
SkeletonRig | skeleton_rig | 0

---

## Enumerations

enum Hands
Hands HAND_LEFT = 0

Tracking the player's left hand.

Hands HAND_RIGHT = 1

Tracking the player's right hand.

Hands HAND_MAX = 2

Maximum supported hands.

---

enum MotionRange
MotionRange MOTION_RANGE_UNOBSTRUCTED = 0

When player grips, hand skeleton will form a full fist.

MotionRange MOTION_RANGE_CONFORM_TO_CONTROLLER = 1

When player grips, hand skeleton conforms to the controller the player is holding.

MotionRange MOTION_RANGE_MAX = 2

Maximum supported motion ranges.

---

enum SkeletonRig
SkeletonRig SKELETON_RIG_OPENXR = 0

An OpenXR compliant skeleton.

SkeletonRig SKELETON_RIG_HUMANOID = 1

A SkeletonProfileHumanoid compliant skeleton.

SkeletonRig SKELETON_RIG_MAX = 2

Maximum supported hands.

---

enum BoneUpdate
BoneUpdate BONE_UPDATE_FULL = 0

The skeletons bones are fully updated (both position and rotation) to match the tracked bones.

BoneUpdate BONE_UPDATE_ROTATION_ONLY = 1

The skeletons bones are only rotated to align with the tracked bones, preserving bone length.

BoneUpdate BONE_UPDATE_MAX = 2

Maximum supported bone update mode.

---

## Property Descriptions

BoneUpdate bone_update = 0 

- void set_bone_update(value: BoneUpdate)
- BoneUpdate get_bone_update()

Specify the type of updates to perform on the bone.

---

Hands hand = 0 

- void set_hand(value: Hands)
- Hands get_hand()

Specifies whether this node tracks the left or right hand of the player.

---

NodePath hand_skeleton = NodePath("") 

- void set_hand_skeleton(value: NodePath)
- NodePath get_hand_skeleton()

Set a Skeleton3D node for which the pose positions will be updated.

---

MotionRange motion_range = 0 

- void set_motion_range(value: MotionRange)
- MotionRange get_motion_range()

Set the motion range (if supported) limiting the hand motion.

---

SkeletonRig skeleton_rig = 0 

- void set_skeleton_rig(value: SkeletonRig)
- SkeletonRig get_skeleton_rig()

Set the type of skeleton rig the hand_skeleton is compliant with.
# OpenXRInteractionProfileEditor

Inherits: OpenXRInteractionProfileEditorBase < HBoxContainer < BoxContainer < Container < Control < CanvasItem < Node < Object

Default OpenXR interaction profile editor.

## Description

This is the default OpenXR interaction profile editor that provides a generic interface for editing any interaction profile for which no custom editor has been defined.
# OpenXRInteractionProfileEditorBase

Inherits: HBoxContainer < BoxContainer < Container < Control < CanvasItem < Node < Object

Inherited By: OpenXRInteractionProfileEditor

Base class for editing interaction profiles.

## Description

This is a base class for interaction profile editors used by the OpenXR action map editor. It can be used to create bespoke editors for specific interaction profiles.

## Methods

void | setup(action_map: OpenXRActionMap, interaction_profile: OpenXRInteractionProfile)

---

## Method Descriptions

void setup(action_map: OpenXRActionMap, interaction_profile: OpenXRInteractionProfile) 

Setup this editor for the provided action_map and interaction_profile.
# OpenXRRenderModel

Inherits: Node3D < Node < Object

This node will display an OpenXR render model.

## Description

This node will display an OpenXR render model by accessing the associated GLTF and processes all animation data (if supported by the XR runtime).

Render models were introduced to allow showing the correct model for the controller (or other device) the user has in hand, since the OpenXR action map does not provide information about the hardware used by the user. Note that while the controller (or device) can be somewhat inferred by the bound action map profile, this is a dangerous approach as the user may be using hardware not known at time of development and OpenXR will simply simulate an available interaction profile.

## Properties

RID | render_model | RID()

## Methods

String | get_top_level_path() const

---

## Signals

render_model_top_level_path_changed() 

Emitted when the top level path of this render model has changed.

---

## Property Descriptions

RID render_model = RID() 

- void set_render_model(value: RID)
- RID get_render_model()

The render model RID for the render model to load, as returned by OpenXRRenderModelExtension.render_model_create() or OpenXRRenderModelExtension.render_model_get_all().

---

## Method Descriptions

String get_top_level_path() const 

Returns the top level path related to this render model.
# OpenXRRenderModelManager

Inherits: Node3D < Node < Object

Helper node that will automatically manage displaying render models.

## Description

This helper node will automatically manage displaying render models. It will create new OpenXRRenderModel nodes as controllers and other hand held devices are detected, and remove those nodes when they are deactivated.

Note: If you want more control over this logic you can alternatively call OpenXRRenderModelExtension.render_model_get_all() to obtain a list of active render model ids and create OpenXRRenderModel instances for each render model id provided.

## Properties

String | make_local_to_pose | ""
RenderModelTracker | tracker | 0

---

## Signals

render_model_added(render_model: OpenXRRenderModel) 

Emitted when a render model node is added as a child to this node.

---

render_model_removed(render_model: OpenXRRenderModel) 

Emitted when a render model child node is about to be removed from this node.

---

## Enumerations

enum RenderModelTracker
RenderModelTracker RENDER_MODEL_TRACKER_ANY = 0

All active render models are shown regardless of what tracker they relate to.

RenderModelTracker RENDER_MODEL_TRACKER_NONE_SET = 1

Only active render models are shown that are not related to any tracker we manage.

RenderModelTracker RENDER_MODEL_TRACKER_LEFT_HAND = 2

Only active render models are shown that are related to the left hand tracker.

RenderModelTracker RENDER_MODEL_TRACKER_RIGHT_HAND = 3

Only active render models are shown that are related to the right hand tracker.

---

## Property Descriptions

String make_local_to_pose = "" 

- void set_make_local_to_pose(value: String)
- String get_make_local_to_pose()

Position render models local to this pose (this will adjust the position of the render models container node).

---

RenderModelTracker tracker = 0 

- void set_tracker(value: RenderModelTracker)
- RenderModelTracker get_tracker()

Limits render models to the specified tracker. Include: 0 = All render models, 1 = Render models not related to a tracker, 2 = Render models related to the left hand tracker, 3 = Render models related to the right hand tracker.
# OpenXRVisibilityMask

Inherits: VisualInstance3D < Node3D < Node < Object

Draws a stereo correct visibility mask.

## Description

The visibility mask allows us to black out the part of the render result that is invisible due to lens distortion.

As this is rendered first, it prevents fragments with expensive lighting calculations to be processed as they are discarded through z-checking.
# OptionButton

Inherits: Button < BaseButton < Control < CanvasItem < Node < Object

A button that brings up a dropdown with selectable options when pressed.

## Description

OptionButton is a type of button that brings up a dropdown with selectable items when pressed. The item selected becomes the "current" item and is displayed as the button text.

See also BaseButton which contains common properties and methods associated with this node.

Note: The IDs used for items are limited to signed 32-bit integers, not the full 64 bits of int. These have a range of -2^31 to 2^31 - 1, that is, -2147483648 to 2147483647.

Note: The Button.text and Button.icon properties are set automatically based on the selected item. They shouldn't be changed manually.

## Properties

ActionMode | action_mode | 0 (overrides BaseButton)
HorizontalAlignment | alignment | 0 (overrides Button)
bool | allow_reselect | false
bool | fit_to_longest_item | true
int | item_count | 0
bool | popup/item_{index}/disabled | false
Texture2D | popup/item_{index}/icon |
int | popup/item_{index}/id | 0
bool | popup/item_{index}/separator | false
String | popup/item_{index}/text | ""
bool | search_bar_enabled | false
bool | search_bar_fuzzy_search_enabled | true
int | search_bar_fuzzy_search_max_misses | 2
int | search_bar_min_item_count | 0
int | selected | -1
bool | toggle_mode | true (overrides BaseButton)

## Methods

void | add_icon_item(texture: Texture2D, label: String, id: int = -1)
void | add_item(label: String, id: int = -1)
void | add_separator(text: String = "")
void | clear()
AutoTranslateMode | get_item_auto_translate_mode(idx: int) const
Texture2D | get_item_icon(idx: int) const
int | get_item_id(idx: int) const
int | get_item_index(id: int) const
Variant | get_item_metadata(idx: int) const
String | get_item_text(idx: int) const
String | get_item_tooltip(idx: int) const
PopupMenu | get_popup() const
int | get_selectable_item(from_last: bool = false) const
int | get_selected_id() const
Variant | get_selected_metadata() const
bool | has_selectable_items() const
bool | is_item_disabled(idx: int) const
bool | is_item_separator(idx: int) const
void | remove_item(idx: int)
void | select(idx: int)
void | set_disable_shortcuts(disabled: bool)
void | set_item_auto_translate_mode(idx: int, mode: AutoTranslateMode)
void | set_item_disabled(idx: int, disabled: bool)
void | set_item_icon(idx: int, texture: Texture2D)
void | set_item_id(idx: int, id: int)
void | set_item_metadata(idx: int, metadata: Variant)
void | set_item_text(idx: int, text: String)
void | set_item_tooltip(idx: int, tooltip: String)
void | show_popup()

## Theme Properties

int | arrow_margin | 4
int | modulate_arrow | 0
Texture2D | arrow |

---

## Signals

item_focused(index: int) 

Emitted when the user navigates to an item using the ProjectSettings.input/ui_up or ProjectSettings.input/ui_down input actions. The index of the item focused is passed as argument.

---

item_selected(index: int) 

Emitted when the current item has been changed by the user. The index of the item selected is passed as argument.

allow_reselect must be enabled to reselect an item.

---

## Property Descriptions

bool allow_reselect = false 

- void set_allow_reselect(value: bool)
- bool get_allow_reselect()

If true, the currently selected item can be selected again.

---

bool fit_to_longest_item = true 

- void set_fit_to_longest_item(value: bool)
- bool is_fit_to_longest_item()

If true, minimum size will be determined by the longest item's text, instead of the currently selected one's.

Note: For performance reasons, the minimum size doesn't update immediately when adding, removing or modifying items.

---

int item_count = 0 

- void set_item_count(value: int)
- int get_item_count()

The number of items to select from.

---

bool popup/item_{index}/disabled = false 

If true, the item at index is disabled.

Note: index is a value in the 0 .. item_count - 1 range.

---

Texture2D popup/item_{index}/icon 

The icon of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

int popup/item_{index}/id = 0 

The ID of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool popup/item_{index}/separator = false 

If true, the item at index is a separator.

Note: index is a value in the 0 .. item_count - 1 range.

---

String popup/item_{index}/text = "" 

The text of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool search_bar_enabled = false 

- void set_search_bar_enabled(value: bool)
- bool is_search_bar_enabled()

If true, shows a search bar at the top of the PopupMenu for filtering items. See search_bar_min_item_count for dynamically controlling its visibility based on the number of items.

---

bool search_bar_fuzzy_search_enabled = true 

- void set_search_bar_fuzzy_search_enabled(value: bool)
- bool is_search_bar_fuzzy_search_enabled()

If true, enables fuzzy searching in the PopupMenu search bar. This allows the search results to include items that almost match the search query, as well items that match the individual characters of the search query, but not in sequence.

Use search_bar_fuzzy_search_max_misses to set the maximum number of mismatches allowed in the search results.

---

int search_bar_fuzzy_search_max_misses = 2 

- void set_search_bar_fuzzy_search_max_misses(value: int)
- int get_search_bar_fuzzy_search_max_misses()

Sets the maximum number of mismatches allowed in each search result when fuzzy searching is enabled for the PopupMenu search bar. Any item with more mismatches will be hidden from the search results.

---

int search_bar_min_item_count = 0 

- void set_search_bar_min_item_count(value: int)
- int get_search_bar_min_item_count()

Sets the minimum number of items required for the PopupMenu search bar to be visible. search_bar_enabled must be true for this to have any effect.

---

int selected = -1 

- int get_selected()

The index of the currently selected item, or -1 if no item is selected.

---

## Method Descriptions

void add_icon_item(texture: Texture2D, label: String, id: int = -1) 

Adds an item, with a texture icon, text label and (optionally) id. If no id is passed, the item index will be used as the item's ID. New items are appended at the end.

Note: The item will be selected if there are no other items.

---

void add_item(label: String, id: int = -1) 

Adds an item, with text label and (optionally) id. If no id is passed, the item index will be used as the item's ID. New items are appended at the end.

Note: The item will be selected if there are no other items.

---

void add_separator(text: String = "") 

Adds a separator to the list of items. Separators help to group items, and can optionally be given a text header. A separator also gets an index assigned, and is appended at the end of the item list.

---

void clear() 

Clears all the items in the OptionButton.

---

AutoTranslateMode get_item_auto_translate_mode(idx: int) const 

Returns the auto translate mode of the item at index idx.

---

Texture2D get_item_icon(idx: int) const 

Returns the icon of the item at index idx.

---

int get_item_id(idx: int) const 

Returns the ID of the item at index idx.

---

int get_item_index(id: int) const 

Returns the index of the item with the given id.

---

Variant get_item_metadata(idx: int) const 

Retrieves the metadata of an item. Metadata may be any type and can be used to store extra information about an item, such as an external string ID.

---

String get_item_text(idx: int) const 

Returns the text of the item at index idx.

---

String get_item_tooltip(idx: int) const 

Returns the tooltip of the item at index idx.

---

PopupMenu get_popup() const 

Returns the PopupMenu contained in this button.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their Window.visible property.

---

int get_selectable_item(from_last: bool = false) const 

Returns the index of the first item which is not disabled, or marked as a separator. If from_last is true, the items will be searched in reverse order.

Returns -1 if no item is found.

---

int get_selected_id() const 

Returns the ID of the selected item, or -1 if no item is selected.

---

Variant get_selected_metadata() const 

Gets the metadata of the selected item. Metadata for items can be set using set_item_metadata().

---

bool has_selectable_items() const 

Returns true if this button contains at least one item which is not disabled, or marked as a separator.

---

bool is_item_disabled(idx: int) const 

Returns true if the item at index idx is disabled.

---

bool is_item_separator(idx: int) const 

Returns true if the item at index idx is marked as a separator.

---

void remove_item(idx: int) 

Removes the item at index idx.

---

void select(idx: int) 

Selects an item by index and makes it the current item. This will work even if the item is disabled.

Passing -1 as the index deselects any currently selected item.

---

void set_disable_shortcuts(disabled: bool) 

If true, shortcuts are disabled and cannot be used to trigger the button.

---

void set_item_auto_translate_mode(idx: int, mode: AutoTranslateMode) 

Sets the auto translate mode of the item at index idx.

Items use Node.AUTO_TRANSLATE_MODE_INHERIT by default, which uses the same auto translate mode as the OptionButton itself.

---

void set_item_disabled(idx: int, disabled: bool) 

Sets whether the item at index idx is disabled.

Disabled items are drawn differently in the dropdown and are not selectable by the user. If the current selected item is set as disabled, it will remain selected.

---

void set_item_icon(idx: int, texture: Texture2D) 

Sets the icon of the item at index idx.

---

void set_item_id(idx: int, id: int) 

Sets the ID of the item at index idx.

---

void set_item_metadata(idx: int, metadata: Variant) 

Sets the metadata of an item. Metadata may be of any type and can be used to store extra information about an item, such as an external string ID.

---

void set_item_text(idx: int, text: String) 

Sets the text of the item at index idx.

---

void set_item_tooltip(idx: int, tooltip: String) 

Sets the tooltip of the item at index idx.

---

void show_popup() 

Adjusts popup position and sizing for the OptionButton, then shows the PopupMenu. Prefer this over using get_popup().popup().

---

## Theme Property Descriptions

int arrow_margin = 4 

The horizontal space between the arrow icon and the right edge of the button.

---

int modulate_arrow = 0 

If different than 0, the arrow icon will be modulated to the font color.

---

Texture2D arrow 

The arrow icon to be drawn on the right end of the button.
# Panel

Inherits: Control < CanvasItem < Node < Object

A GUI control that displays a StyleBox.

## Description

Panel is a GUI control that displays a StyleBox. See also PanelContainer.

## Tutorials

- 2D Role Playing Game (RPG) Demo [https://godotengine.org/asset-library/asset/2729]
- Hierarchical Finite State Machine Demo [https://godotengine.org/asset-library/asset/2714]

## Theme Properties

StyleBox | panel

---

## Theme Property Descriptions

StyleBox panel 

The StyleBox of this control.
# PanelContainer

Inherits: Container < Control < CanvasItem < Node < Object

Inherited By: OpenXRBindingModifierEditor, ScriptEditor

A container that keeps its child controls within the area of a StyleBox.

## Description

A container that keeps its child controls within the area of a StyleBox. Useful for giving controls an outline.

## Tutorials

- Using Containers
- 2D Role Playing Game (RPG) Demo [https://godotengine.org/asset-library/asset/2729]

## Properties

MouseFilter | mouse_filter | 0 (overrides Control)

## Theme Properties

StyleBox | panel

---

## Theme Property Descriptions

StyleBox panel 

The style of PanelContainer's background.
# Parallax2D

Inherits: Node2D < CanvasItem < Node < Object

A node used to create a parallax scrolling background.

## Description

A Parallax2D is used to create a parallax effect. It can move at a different speed relative to the camera movement using scroll_scale. This creates an illusion of depth in a 2D game. If manual scrolling is desired, the Camera2D position can be ignored with ignore_camera_scroll.

Note: Any changes to this node's position made after it enters the scene tree will be overridden if ignore_camera_scroll is false or screen_offset is modified.

## Tutorials

- 2D Parallax

## Properties

Vector2 | autoscroll | Vector2(0, 0)
bool | follow_viewport | true
bool | ignore_camera_scroll | false
Vector2 | limit_begin | Vector2(-10000000, -10000000)
Vector2 | limit_end | Vector2(10000000, 10000000)
PhysicsInterpolationMode | physics_interpolation_mode | 2 (overrides Node)
Vector2 | repeat_size | Vector2(0, 0)
int | repeat_times | 1
Vector2 | screen_offset | Vector2(0, 0)
Vector2 | scroll_offset | Vector2(0, 0)
Vector2 | scroll_scale | Vector2(1, 1)

---

## Property Descriptions

Vector2 autoscroll = Vector2(0, 0) 

- void set_autoscroll(value: Vector2)
- Vector2 get_autoscroll()

Velocity at which the offset scrolls automatically, in pixels per second.

---

bool follow_viewport = true 

- void set_follow_viewport(value: bool)
- bool get_follow_viewport()

If true, this Parallax2D is offset by the current camera's position. If the Parallax2D is in a CanvasLayer separate from the current camera, it may be desired to match the value with CanvasLayer.follow_viewport_enabled.

---

bool ignore_camera_scroll = false 

- void set_ignore_camera_scroll(value: bool)
- bool is_ignore_camera_scroll()

If true, Parallax2D's position is not affected by the position of the camera.

---

Vector2 limit_begin = Vector2(-10000000, -10000000) 

- void set_limit_begin(value: Vector2)
- Vector2 get_limit_begin()

Top-left limits for scrolling to begin. If the camera is outside of this limit, the Parallax2D stops scrolling. Must be lower than limit_end minus the viewport size to work.

---

Vector2 limit_end = Vector2(10000000, 10000000) 

- void set_limit_end(value: Vector2)
- Vector2 get_limit_end()

Bottom-right limits for scrolling to end. If the camera is outside of this limit, the Parallax2D will stop scrolling. Must be higher than limit_begin and the viewport size combined to work.

---

Vector2 repeat_size = Vector2(0, 0) 

- void set_repeat_size(value: Vector2)
- Vector2 get_repeat_size()

Repeats the Texture2D of each of this node's children and offsets them by this value. When scrolling, the node's position loops, giving the illusion of an infinite scrolling background if the values are larger than the screen size. If an axis is set to 0, the Texture2D will not be repeated.

---

int repeat_times = 1 

- void set_repeat_times(value: int)
- int get_repeat_times()

Overrides the amount of times the texture repeats. Each texture copy spreads evenly from the original by repeat_size. Useful for when zooming out with a camera.

---

Vector2 screen_offset = Vector2(0, 0) 

- void set_screen_offset(value: Vector2)
- Vector2 get_screen_offset()

Offset used to scroll this Parallax2D. This value is updated automatically unless ignore_camera_scroll is true.

---

Vector2 scroll_offset = Vector2(0, 0) 

- void set_scroll_offset(value: Vector2)
- Vector2 get_scroll_offset()

The Parallax2D's offset. Similar to screen_offset and Node2D.position, but will not be overridden.

Note: Values will loop if repeat_size is set higher than 0.

---

Vector2 scroll_scale = Vector2(1, 1) 

- void set_scroll_scale(value: Vector2)
- Vector2 get_scroll_scale()

Multiplier to the final Parallax2D's offset. Can be used to simulate distance from the camera.

For example, a value of 1 scrolls at the same speed as the camera. A value greater than 1 scrolls faster, making objects appear closer. Less than 1 scrolls slower, making objects appear further, and a value of 0 stops the objects completely.
# ParallaxBackground

Deprecated: Use the Parallax2D node instead.

Inherits: CanvasLayer < Node < Object

A node used to create a parallax scrolling background.

## Description

A ParallaxBackground uses one or more ParallaxLayer child nodes to create a parallax effect. Each ParallaxLayer can move at a different speed using ParallaxLayer.motion_offset. This creates an illusion of depth in a 2D game. If not used with a Camera2D, you must manually calculate the scroll_offset.

Note: Each ParallaxBackground is drawn on one specific Viewport and cannot be shared between multiple Viewports, see CanvasLayer.custom_viewport. When using multiple Viewports, for example in a split-screen game, you need create an individual ParallaxBackground for each Viewport you want it to be drawn on.

## Properties

int | layer | -100 (overrides CanvasLayer)
Vector2 | scroll_base_offset | Vector2(0, 0)
Vector2 | scroll_base_scale | Vector2(1, 1)
bool | scroll_ignore_camera_zoom | false
Vector2 | scroll_limit_begin | Vector2(0, 0)
Vector2 | scroll_limit_end | Vector2(0, 0)
Vector2 | scroll_offset | Vector2(0, 0)

---

## Property Descriptions

Vector2 scroll_base_offset = Vector2(0, 0) 

- void set_scroll_base_offset(value: Vector2)
- Vector2 get_scroll_base_offset()

The base position offset for all ParallaxLayer children.

---

Vector2 scroll_base_scale = Vector2(1, 1) 

- void set_scroll_base_scale(value: Vector2)
- Vector2 get_scroll_base_scale()

The base motion scale for all ParallaxLayer children.

---

bool scroll_ignore_camera_zoom = false 

- void set_ignore_camera_zoom(value: bool)
- bool is_ignore_camera_zoom()

If true, elements in ParallaxLayer child aren't affected by the zoom level of the camera.

---

Vector2 scroll_limit_begin = Vector2(0, 0) 

- void set_limit_begin(value: Vector2)
- Vector2 get_limit_begin()

Top-left limits for scrolling to begin. If the camera is outside of this limit, the background will stop scrolling. Must be lower than scroll_limit_end to work.

---

Vector2 scroll_limit_end = Vector2(0, 0) 

- void set_limit_end(value: Vector2)
- Vector2 get_limit_end()

Bottom-right limits for scrolling to end. If the camera is outside of this limit, the background will stop scrolling. Must be higher than scroll_limit_begin to work.

---

Vector2 scroll_offset = Vector2(0, 0) 

- void set_scroll_offset(value: Vector2)
- Vector2 get_scroll_offset()

The ParallaxBackground's scroll value. Calculated automatically when using a Camera2D, but can be used to manually manage scrolling when no camera is present.
# ParallaxLayer

Deprecated: Use the Parallax2D node instead.

Inherits: Node2D < CanvasItem < Node < Object

A parallax scrolling layer to be used with ParallaxBackground.

## Description

A ParallaxLayer must be the child of a ParallaxBackground node. Each ParallaxLayer can be set to move at different speeds relative to the camera movement or the ParallaxBackground.scroll_offset value.

This node's children will be affected by its scroll offset.

Note: Any changes to this node's position and scale made after it enters the scene will be ignored.

## Properties

Vector2 | motion_mirroring | Vector2(0, 0)
Vector2 | motion_offset | Vector2(0, 0)
Vector2 | motion_scale | Vector2(1, 1)
PhysicsInterpolationMode | physics_interpolation_mode | 2 (overrides Node)

---

## Property Descriptions

Vector2 motion_mirroring = Vector2(0, 0) 

- void set_mirroring(value: Vector2)
- Vector2 get_mirroring()

The interval, in pixels, at which the ParallaxLayer is drawn repeatedly. Useful for creating an infinitely scrolling background. If an axis is set to 0, the ParallaxLayer will be drawn only once along that direction.

Note: If you want the repetition to pixel-perfect match a Texture2D displayed by a child node, you should account for any scale applied to the texture when defining this interval. For example, if you use a child Sprite2D scaled to 0.5 to display a 600x600 texture, and want this sprite to be repeated continuously horizontally, you should set the mirroring to Vector2(300, 0).

Note: If the length of the viewport axis is bigger than twice the repeated axis size, it will not repeat infinitely, as the parallax layer only draws 2 instances of the layer at any given time. The visibility window is calculated from the parent ParallaxBackground's position, not the layer's own position. So, if you use mirroring, do not change the ParallaxLayer position relative to its parent. Instead, if you need to adjust the background's position, set the CanvasLayer.offset property in the parent ParallaxBackground.

Note: Despite the name, the layer will not be mirrored, it will only be repeated.

---

Vector2 motion_offset = Vector2(0, 0) 

- void set_motion_offset(value: Vector2)
- Vector2 get_motion_offset()

The ParallaxLayer's offset relative to the parent ParallaxBackground's ParallaxBackground.scroll_offset.

---

Vector2 motion_scale = Vector2(1, 1) 

- void set_motion_scale(value: Vector2)
- Vector2 get_motion_scale()

Multiplies the ParallaxLayer's motion. If an axis is set to 0, it will not scroll.
# Path2D

Inherits: Node2D < CanvasItem < Node < Object

Contains a Curve2D path for PathFollow2D nodes to follow.

## Description

Can have PathFollow2D child nodes moving along the Curve2D. See PathFollow2D for more information on usage.

Note: The path is considered as relative to the moved nodes (children of PathFollow2D). As such, the curve should usually start with a zero vector ((0, 0)).

## Properties

Curve2D | curve

---

## Property Descriptions

Curve2D curve 

- void set_curve(value: Curve2D)
- Curve2D get_curve()

A Curve2D describing the path.
# Path3D

Inherits: Node3D < Node < Object

Contains a Curve3D path for PathFollow3D nodes to follow.

## Description

Can have PathFollow3D child nodes moving along the Curve3D. See PathFollow3D for more information on the usage.

Note that the path is considered as relative to the moved nodes (children of PathFollow3D). As such, the curve should usually start with a zero vector (0, 0, 0).

## Properties

Curve3D | curve |
Color | debug_custom_color | Color(0, 0, 0, 1)

---

## Signals

curve_changed() 

Emitted when the curve changes.

---

debug_color_changed() 

Emitted when the debug_custom_color changes.

---

## Property Descriptions

Curve3D curve 

- void set_curve(value: Curve3D)
- Curve3D get_curve()

A Curve3D describing the path.

---

Color debug_custom_color = Color(0, 0, 0, 1) 

- void set_debug_custom_color(value: Color)
- Color get_debug_custom_color()

The custom color used to draw the path in the editor. If set to Color.BLACK (as by default), the color set in ProjectSettings.debug/shapes/paths/geometry_color is used.
# PathFollow2D

Inherits: Node2D < CanvasItem < Node < Object

Point sampler for a Path2D.

## Description

This node takes its parent Path2D, and returns the coordinates of a point within it, given a distance from the first vertex.

It is useful for making other nodes follow a path, without coding the movement pattern. For that, the nodes must be children of this node. The descendant nodes will then move accordingly when setting the progress in this node.

## Properties

bool | cubic_interp | true
float | h_offset | 0.0
bool | loop | true
float | progress | 0.0
float | progress_ratio | 0.0
bool | rotates | true
float | v_offset | 0.0

---

## Property Descriptions

bool cubic_interp = true 

- void set_cubic_interpolation(value: bool)
- bool get_cubic_interpolation()

If true, the position between two cached points is interpolated cubically, and linearly otherwise.

The points along the Curve2D of the Path2D are precomputed before use, for faster calculations. The point at the requested offset is then calculated interpolating between two adjacent cached points. This may present a problem if the curve makes sharp turns, as the cached points may not follow the curve closely enough.

There are two answers to this problem: either increase the number of cached points and increase memory consumption, or make a cubic interpolation between two points at the cost of (slightly) slower calculations.

---

float h_offset = 0.0 

- void set_h_offset(value: float)
- float get_h_offset()

The node's offset along the curve.

---

bool loop = true 

- void set_loop(value: bool)
- bool has_loop()

If true, any offset outside the path's length will wrap around, instead of stopping at the ends. Use it for cyclic paths.

---

float progress = 0.0 

- void set_progress(value: float)
- float get_progress()

The distance along the path, in pixels. Changing this value sets this node's position to a point within the path.

---

float progress_ratio = 0.0 

- void set_progress_ratio(value: float)
- float get_progress_ratio()

The distance along the path as a number in the range 0.0 (for the first vertex) to 1.0 (for the last). This is just another way of expressing the progress within the path, as the offset supplied is multiplied internally by the path's length.

It can be set or get only if the PathFollow2D is the child of a Path2D which is part of the scene tree, and that this Path2D has a Curve2D with a non-zero length. Otherwise, trying to set this field will print an error, and getting this field will return 0.0.

---

bool rotates = true 

- void set_rotates(value: bool)
- bool is_rotating()

If true, this node rotates to follow the path, with the +X direction facing forward on the path.

---

float v_offset = 0.0 

- void set_v_offset(value: float)
- float get_v_offset()

The node's offset perpendicular to the curve.
# PathFollow3D

Inherits: Node3D < Node < Object

Point sampler for a Path3D.

## Description

This node takes its parent Path3D, and returns the coordinates of a point within it, given a distance from the first vertex.

It is useful for making other nodes follow a path, without coding the movement pattern. For that, the nodes must be children of this node. The descendant nodes will then move accordingly when setting the progress in this node.

## Properties

bool | cubic_interp | true
float | h_offset | 0.0
bool | loop | true
float | progress | 0.0
float | progress_ratio | 0.0
RotationMode | rotation_mode | 3
bool | tilt_enabled | true
bool | use_model_front | false
float | v_offset | 0.0

## Methods

Transform3D | correct_posture(transform: Transform3D, rotation_mode: RotationMode) static

---

## Enumerations

enum RotationMode
RotationMode ROTATION_NONE = 0

Forbids the PathFollow3D to rotate.

RotationMode ROTATION_Y = 1

Allows the PathFollow3D to rotate in the Y axis only.

RotationMode ROTATION_XY = 2

Allows the PathFollow3D to rotate in both the X, and Y axes.

RotationMode ROTATION_XYZ = 3

Allows the PathFollow3D to rotate in any axis.

RotationMode ROTATION_ORIENTED = 4

Uses the up vector information in a Curve3D to enforce orientation. This rotation mode requires the Path3D's Curve3D.up_vector_enabled property to be set to true.

---

## Property Descriptions

bool cubic_interp = true 

- void set_cubic_interpolation(value: bool)
- bool get_cubic_interpolation()

If true, the position between two cached points is interpolated cubically, and linearly otherwise.

The points along the Curve3D of the Path3D are precomputed before use, for faster calculations. The point at the requested offset is then calculated interpolating between two adjacent cached points. This may present a problem if the curve makes sharp turns, as the cached points may not follow the curve closely enough.

There are two answers to this problem: either increase the number of cached points and increase memory consumption, or make a cubic interpolation between two points at the cost of (slightly) slower calculations.

---

float h_offset = 0.0 

- void set_h_offset(value: float)
- float get_h_offset()

The node's offset along the curve.

---

bool loop = true 

- void set_loop(value: bool)
- bool has_loop()

If true, any offset outside the path's length will wrap around, instead of stopping at the ends. Use it for cyclic paths.

---

float progress = 0.0 

- void set_progress(value: float)
- float get_progress()

The distance from the first vertex, measured in 3D units along the path. Changing this value sets this node's position to a point within the path.

---

float progress_ratio = 0.0 

- void set_progress_ratio(value: float)
- float get_progress_ratio()

The distance from the first vertex, considering 0.0 as the first vertex and 1.0 as the last. This is just another way of expressing the progress within the path, as the progress supplied is multiplied internally by the path's length.

It can be set or get only if the PathFollow3D is the child of a Path3D which is part of the scene tree, and that this Path3D has a Curve3D with a non-zero length. Otherwise, trying to set this field will print an error, and getting this field will return 0.0.

---

RotationMode rotation_mode = 3 

- void set_rotation_mode(value: RotationMode)
- RotationMode get_rotation_mode()

Allows or forbids rotation on one or more axes, depending on the RotationMode constants being used.

---

bool tilt_enabled = true 

- void set_tilt_enabled(value: bool)
- bool is_tilt_enabled()

If true, the tilt property of Curve3D takes effect.

---

bool use_model_front = false 

- void set_use_model_front(value: bool)
- bool is_using_model_front()

If true, the node moves on the travel path with orienting the +Z axis as forward. See also Vector3.FORWARD and Vector3.MODEL_FRONT.

---

float v_offset = 0.0 

- void set_v_offset(value: float)
- float get_v_offset()

The node's offset perpendicular to the curve.

---

## Method Descriptions

Transform3D correct_posture(transform: Transform3D, rotation_mode: RotationMode) static 

Correct the transform. rotation_mode implicitly specifies how posture (forward, up and sideway direction) is calculated.
# PhysicalBone2D

Inherits: RigidBody2D < PhysicsBody2D < CollisionObject2D < Node2D < CanvasItem < Node < Object

A RigidBody2D-derived node used to make Bone2Ds in a Skeleton2D react to physics.

## Description

The PhysicalBone2D node is a RigidBody2D-based node that can be used to make Bone2Ds in a Skeleton2D react to physics.

Note: To make the Bone2Ds visually follow the PhysicalBone2D node, use a SkeletonModification2DPhysicalBones modification on the Skeleton2D parent.

Note: The PhysicalBone2D node does not automatically create a Joint2D node to keep PhysicalBone2D nodes together. They must be created manually. For most cases, you want to use a PinJoint2D node. The PhysicalBone2D node will automatically configure the Joint2D node once it's been added as a child node.

## Properties

bool | auto_configure_joint | true
int | bone2d_index | -1
NodePath | bone2d_nodepath | NodePath("")
bool | follow_bone_when_simulating | false
bool | simulate_physics | false

## Methods

Joint2D | get_joint() const
bool | is_simulating_physics() const

---

## Property Descriptions

bool auto_configure_joint = true 

- void set_auto_configure_joint(value: bool)
- bool get_auto_configure_joint()

If true, the PhysicalBone2D will automatically configure the first Joint2D child node. The automatic configuration is limited to setting up the node properties and positioning the Joint2D.

---

int bone2d_index = -1 

- void set_bone2d_index(value: int)
- int get_bone2d_index()

The index of the Bone2D that this PhysicalBone2D should simulate.

---

NodePath bone2d_nodepath = NodePath("") 

- void set_bone2d_nodepath(value: NodePath)
- NodePath get_bone2d_nodepath()

The NodePath to the Bone2D that this PhysicalBone2D should simulate.

---

bool follow_bone_when_simulating = false 

- void set_follow_bone_when_simulating(value: bool)
- bool get_follow_bone_when_simulating()

If true, the PhysicalBone2D will keep the transform of the bone it is bound to when simulating physics.

---

bool simulate_physics = false 

- void set_simulate_physics(value: bool)
- bool get_simulate_physics()

If true, the PhysicalBone2D will start simulating using physics. If false, the PhysicalBone2D will follow the transform of the Bone2D node.

Note: To have the Bone2Ds visually follow the PhysicalBone2D, use a SkeletonModification2DPhysicalBones modification on the Skeleton2D node with the Bone2D nodes.

---

## Method Descriptions

Joint2D get_joint() const 

Returns the first Joint2D child node, if one exists. This is mainly a helper function to make it easier to get the Joint2D that the PhysicalBone2D is autoconfiguring.

---

bool is_simulating_physics() const 

Returns a boolean that indicates whether the PhysicalBone2D is running and simulating using the Godot 2D physics engine. When true, the PhysicalBone2D node is using physics.
# PhysicalBone3D

Inherits: PhysicsBody3D < CollisionObject3D < Node3D < Node < Object

A physics body used to make bones in a Skeleton3D react to physics.

## Description

The PhysicalBone3D node is a physics body that can be used to make bones in a Skeleton3D react to physics.

Note: In order to detect physical bones with raycasts, the SkeletonModifier3D.active property of the parent PhysicalBoneSimulator3D must be true and the Skeleton3D's bone must be assigned to PhysicalBone3D correctly; it means that get_bone_id() should return a valid id (>= 0).

## Tutorials

- Ragdoll System

## Properties

float | angular_damp | 0.0
DampMode | angular_damp_mode | 0
Vector3 | angular_velocity | Vector3(0, 0, 0)
Transform3D | body_offset | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)
float | bounce | 0.0
bool | can_sleep | true
bool | custom_integrator | false
float | friction | 1.0
float | gravity_scale | 1.0
Transform3D | joint_offset | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)
Vector3 | joint_rotation | Vector3(0, 0, 0)
JointType | joint_type | 0
float | linear_damp | 0.0
DampMode | linear_damp_mode | 0
Vector3 | linear_velocity | Vector3(0, 0, 0)
float | mass | 1.0

## Methods

void | _integrate_forces(state: PhysicsDirectBodyState3D) virtual
void | apply_central_impulse(impulse: Vector3)
void | apply_impulse(impulse: Vector3, position: Vector3 = Vector3(0, 0, 0))
int | get_bone_id() const
bool | get_simulate_physics()
bool | is_simulating_physics()

---

## Enumerations

enum DampMode
DampMode DAMP_MODE_COMBINE = 0

In this mode, the body's damping value is added to any value set in areas or the default value.

DampMode DAMP_MODE_REPLACE = 1

In this mode, the body's damping value replaces any value set in areas or the default value.

---

enum JointType
JointType JOINT_TYPE_NONE = 0

No joint is applied to the PhysicsBone3D.

JointType JOINT_TYPE_PIN = 1

A pin joint is applied to the PhysicsBone3D.

JointType JOINT_TYPE_CONE = 2

A cone joint is applied to the PhysicsBone3D.

JointType JOINT_TYPE_HINGE = 3

A hinge joint is applied to the PhysicsBone3D.

JointType JOINT_TYPE_SLIDER = 4

A slider joint is applied to the PhysicsBone3D.

JointType JOINT_TYPE_6DOF = 5

A 6 degrees of freedom joint is applied to the PhysicsBone3D.

---

## Property Descriptions

float angular_damp = 0.0 

- void set_angular_damp(value: float)
- float get_angular_damp()

Damps the body's rotation. By default, the body will use the ProjectSettings.physics/3d/default_angular_damp project setting or any value override set by an Area3D the body is in. Depending on angular_damp_mode, you can set angular_damp to be added to or to replace the body's damping value.

See ProjectSettings.physics/3d/default_angular_damp for more details about damping.

---

DampMode angular_damp_mode = 0 

- void set_angular_damp_mode(value: DampMode)
- DampMode get_angular_damp_mode()

Defines how angular_damp is applied.

---

Vector3 angular_velocity = Vector3(0, 0, 0) 

- void set_angular_velocity(value: Vector3)
- Vector3 get_angular_velocity()

The PhysicalBone3D's rotational velocity in radians per second.

---

Transform3D body_offset = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_body_offset(value: Transform3D)
- Transform3D get_body_offset()

Sets the body's transform.

---

float bounce = 0.0 

- void set_bounce(value: float)
- float get_bounce()

The body's bounciness. Values range from 0 (no bounce) to 1 (full bounciness).

Note: Even with bounce set to 1.0, some energy will be lost over time due to linear and angular damping. To have a PhysicalBone3D that preserves all its energy over time, set bounce to 1.0, linear_damp_mode to DAMP_MODE_REPLACE, linear_damp to 0.0, angular_damp_mode to DAMP_MODE_REPLACE, and angular_damp to 0.0.

---

bool can_sleep = true 

- void set_can_sleep(value: bool)
- bool is_able_to_sleep()

If true, the body is deactivated when there is no movement, so it will not take part in the simulation until it is awakened by an external force.

---

bool custom_integrator = false 

- void set_use_custom_integrator(value: bool)
- bool is_using_custom_integrator()

If true, the standard force integration (like gravity or damping) will be disabled for this body. Other than collision response, the body will only move as determined by the _integrate_forces() method, if that virtual method is overridden.

Setting this property will call the method PhysicsServer3D.body_set_omit_force_integration() internally.

---

float friction = 1.0 

- void set_friction(value: float)
- float get_friction()

The body's friction, from 0 (frictionless) to 1 (max friction).

---

float gravity_scale = 1.0 

- void set_gravity_scale(value: float)
- float get_gravity_scale()

This is multiplied by ProjectSettings.physics/3d/default_gravity to produce this body's gravity. For example, a value of 1.0 will apply normal gravity, 2.0 will apply double the gravity, and 0.5 will apply half the gravity to this body.

---

Transform3D joint_offset = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_joint_offset(value: Transform3D)
- Transform3D get_joint_offset()

Sets the joint's transform.

---

Vector3 joint_rotation = Vector3(0, 0, 0) 

- void set_joint_rotation(value: Vector3)
- Vector3 get_joint_rotation()

Sets the joint's rotation in radians.

---

JointType joint_type = 0 

- void set_joint_type(value: JointType)
- JointType get_joint_type()

Sets the joint type.

---

float linear_damp = 0.0 

- void set_linear_damp(value: float)
- float get_linear_damp()

Damps the body's movement. By default, the body will use ProjectSettings.physics/3d/default_linear_damp or any value override set by an Area3D the body is in. Depending on linear_damp_mode, linear_damp may be added to or replace the body's damping value.

See ProjectSettings.physics/3d/default_linear_damp for more details about damping.

---

DampMode linear_damp_mode = 0 

- void set_linear_damp_mode(value: DampMode)
- DampMode get_linear_damp_mode()

Defines how linear_damp is applied.

---

Vector3 linear_velocity = Vector3(0, 0, 0) 

- void set_linear_velocity(value: Vector3)
- Vector3 get_linear_velocity()

The body's linear velocity in units per second. Can be used sporadically, but don't set this every frame, because physics may run in another thread and runs at a different granularity. Use _integrate_forces() as your process loop for precise control of the body state.

---

float mass = 1.0 

- void set_mass(value: float)
- float get_mass()

The body's mass.

---

## Method Descriptions

void _integrate_forces(state: PhysicsDirectBodyState3D) virtual 

Called during physics processing, allowing you to read and safely modify the simulation state for the object. By default, it is called before the standard force integration, but the custom_integrator property allows you to disable the standard force integration and do fully custom force integration for a body.

---

void apply_central_impulse(impulse: Vector3) 

Applies a directional impulse without affecting rotation.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_integrate_forces" functions otherwise).

This is equivalent to using apply_impulse() at the body's center of mass.

---

void apply_impulse(impulse: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Applies a positioned impulse to the PhysicsBone3D.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_integrate_forces" functions otherwise).

position is the offset from the PhysicsBone3D origin in global coordinates.

---

int get_bone_id() const 

Returns the unique identifier of the PhysicsBone3D.

---

bool get_simulate_physics() 

Returns true if the PhysicsBone3D is allowed to simulate physics.

---

bool is_simulating_physics() 

Returns true if the PhysicsBone3D is currently simulating physics.
# PhysicalBoneSimulator3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

Node that can be the parent of PhysicalBone3D and can apply the simulation results to Skeleton3D.

## Description

Node that can be the parent of PhysicalBone3D and can apply the simulation results to Skeleton3D.

## Methods

bool | is_simulating_physics() const
void | physical_bones_add_collision_exception(exception: RID)
void | physical_bones_remove_collision_exception(exception: RID)
void | physical_bones_start_simulation(bones: Array[StringName] = [])
void | physical_bones_stop_simulation()

---

## Method Descriptions

bool is_simulating_physics() const 

Returns a boolean that indicates whether the PhysicalBoneSimulator3D is running and simulating.

---

void physical_bones_add_collision_exception(exception: RID) 

Adds a collision exception to the physical bone.

Works just like the RigidBody3D node.

---

void physical_bones_remove_collision_exception(exception: RID) 

Removes a collision exception to the physical bone.

Works just like the RigidBody3D node.

---

void physical_bones_start_simulation(bones: Array[StringName] = []) 

Tells the PhysicalBone3D nodes in the Skeleton to start simulating and reacting to the physics world.

Optionally, a list of bone names can be passed-in, allowing only the passed-in bones to be simulated.

---

void physical_bones_stop_simulation() 

Tells the PhysicalBone3D nodes in the Skeleton to stop simulating.
# PhysicsBody2D

Inherits: CollisionObject2D < Node2D < CanvasItem < Node < Object

Inherited By: CharacterBody2D, RigidBody2D, StaticBody2D

Abstract base class for 2D game objects affected by physics.

## Description

PhysicsBody2D is an abstract base class for 2D game objects affected by physics. All 2D physics bodies inherit from it.

## Tutorials

- Physics introduction
- Troubleshooting physics issues

## Properties

bool | input_pickable | false (overrides CollisionObject2D)

## Methods

void | add_collision_exception_with(body: Node)
Array[PhysicsBody2D] | get_collision_exceptions()
Vector2 | get_gravity() const
KinematicCollision2D | move_and_collide(motion: Vector2, test_only: bool = false, safe_margin: float = 0.08, recovery_as_collision: bool = false)
void | remove_collision_exception_with(body: Node)
bool | test_move(from: Transform2D, motion: Vector2, collision: KinematicCollision2D = null, safe_margin: float = 0.08, recovery_as_collision: bool = false)

---

## Method Descriptions

void add_collision_exception_with(body: Node) 

Adds a body to the list of bodies that this body can't collide with.

---

Array[PhysicsBody2D] get_collision_exceptions() 

Returns an array of nodes that were added as collision exceptions for this body.

---

Vector2 get_gravity() const 

Returns the gravity vector computed from all sources that can affect the body, including all gravity overrides from Area2D nodes and the global world gravity.

---

KinematicCollision2D move_and_collide(motion: Vector2, test_only: bool = false, safe_margin: float = 0.08, recovery_as_collision: bool = false) 

Moves the body along the vector motion. In order to be frame rate independent in Node._physics_process() or Node._process(), motion should be computed using delta.

Returns a KinematicCollision2D, which contains information about the collision when stopped, or when touching another body along the motion.

If test_only is true, the body does not move but the would-be collision information is given.

safe_margin is the extra margin used for collision recovery (see CharacterBody2D.safe_margin for more details).

If recovery_as_collision is true, any depenetration from the recovery phase is also reported as a collision; this is used e.g. by CharacterBody2D for improving floor detection during floor snapping.

---

void remove_collision_exception_with(body: Node) 

Removes a body from the list of bodies that this body can't collide with.

---

bool test_move(from: Transform2D, motion: Vector2, collision: KinematicCollision2D = null, safe_margin: float = 0.08, recovery_as_collision: bool = false) 

Checks for collisions without moving the body. In order to be frame rate independent in Node._physics_process() or Node._process(), motion should be computed using delta.

Virtually sets the node's position, scale and rotation to that of the given Transform2D, then tries to move the body along the vector motion. Returns true if a collision would stop the body from moving along the whole path.

collision is an optional object of type KinematicCollision2D, which contains additional information about the collision when stopped, or when touching another body along the motion.

safe_margin is the extra margin used for collision recovery (see CharacterBody2D.safe_margin for more details).

If recovery_as_collision is true, any depenetration from the recovery phase is also reported as a collision; this is useful for checking whether the body would touch any other bodies.
# PhysicsBody3D

Inherits: CollisionObject3D < Node3D < Node < Object

Inherited By: CharacterBody3D, PhysicalBone3D, RigidBody3D, StaticBody3D

Abstract base class for 3D game objects affected by physics.

## Description

PhysicsBody3D is an abstract base class for 3D game objects affected by physics. All 3D physics bodies inherit from it.

Warning: With a non-uniform scale, this node will likely not behave as expected. It is advised to keep its scale the same on all axes and adjust its collision shape(s) instead.

## Tutorials

- Physics introduction
- Troubleshooting physics issues

## Properties

bool | axis_lock_angular_x | false
bool | axis_lock_angular_y | false
bool | axis_lock_angular_z | false
bool | axis_lock_linear_x | false
bool | axis_lock_linear_y | false
bool | axis_lock_linear_z | false

## Methods

void | add_collision_exception_with(body: Node)
bool | get_axis_lock(axis: BodyAxis) const
Array[PhysicsBody3D] | get_collision_exceptions()
Vector3 | get_gravity() const
KinematicCollision3D | move_and_collide(motion: Vector3, test_only: bool = false, safe_margin: float = 0.001, recovery_as_collision: bool = false, max_collisions: int = 1)
void | remove_collision_exception_with(body: Node)
void | set_axis_lock(axis: BodyAxis, lock: bool)
bool | test_move(from: Transform3D, motion: Vector3, collision: KinematicCollision3D = null, safe_margin: float = 0.001, recovery_as_collision: bool = false, max_collisions: int = 1)

---

## Property Descriptions

bool axis_lock_angular_x = false 

- void set_axis_lock(axis: BodyAxis, lock: bool)
- bool get_axis_lock(axis: BodyAxis) const

Lock the body's rotation in the X axis.

---

bool axis_lock_angular_y = false 

- void set_axis_lock(axis: BodyAxis, lock: bool)
- bool get_axis_lock(axis: BodyAxis) const

Lock the body's rotation in the Y axis.

---

bool axis_lock_angular_z = false 

- void set_axis_lock(axis: BodyAxis, lock: bool)
- bool get_axis_lock(axis: BodyAxis) const

Lock the body's rotation in the Z axis.

---

bool axis_lock_linear_x = false 

- void set_axis_lock(axis: BodyAxis, lock: bool)
- bool get_axis_lock(axis: BodyAxis) const

Lock the body's linear movement in the X axis.

---

bool axis_lock_linear_y = false 

- void set_axis_lock(axis: BodyAxis, lock: bool)
- bool get_axis_lock(axis: BodyAxis) const

Lock the body's linear movement in the Y axis.

---

bool axis_lock_linear_z = false 

- void set_axis_lock(axis: BodyAxis, lock: bool)
- bool get_axis_lock(axis: BodyAxis) const

Lock the body's linear movement in the Z axis.

---

## Method Descriptions

void add_collision_exception_with(body: Node) 

Adds a body to the list of bodies that this body can't collide with.

---

bool get_axis_lock(axis: BodyAxis) const 

Returns true if the specified linear or rotational axis is locked.

---

Array[PhysicsBody3D] get_collision_exceptions() 

Returns an array of nodes that were added as collision exceptions for this body.

---

Vector3 get_gravity() const 

Returns the gravity vector computed from all sources that can affect the body, including all gravity overrides from Area3D nodes and the global world gravity.

---

KinematicCollision3D move_and_collide(motion: Vector3, test_only: bool = false, safe_margin: float = 0.001, recovery_as_collision: bool = false, max_collisions: int = 1) 

Moves the body along the vector motion. In order to be frame rate independent in Node._physics_process() or Node._process(), motion should be computed using delta.

The body will stop if it collides. Returns a KinematicCollision3D, which contains information about the collision when stopped, or when touching another body along the motion.

If test_only is true, the body does not move but the would-be collision information is given.

safe_margin is the extra margin used for collision recovery (see CharacterBody3D.safe_margin for more details).

If recovery_as_collision is true, any depenetration from the recovery phase is also reported as a collision; this is used e.g. by CharacterBody3D for improving floor detection during floor snapping.

max_collisions allows to retrieve more than one collision result.

---

void remove_collision_exception_with(body: Node) 

Removes a body from the list of bodies that this body can't collide with.

---

void set_axis_lock(axis: BodyAxis, lock: bool) 

Locks or unlocks the specified linear or rotational axis depending on the value of lock.

---

bool test_move(from: Transform3D, motion: Vector3, collision: KinematicCollision3D = null, safe_margin: float = 0.001, recovery_as_collision: bool = false, max_collisions: int = 1) 

Checks for collisions without moving the body. In order to be frame rate independent in Node._physics_process() or Node._process(), motion should be computed using delta.

Virtually sets the node's position, scale and rotation to that of the given Transform3D, then tries to move the body along the vector motion. Returns true if a collision would stop the body from moving along the whole path.

collision is an optional object of type KinematicCollision3D, which contains additional information about the collision when stopped, or when touching another body along the motion.

safe_margin is the extra margin used for collision recovery (see CharacterBody3D.safe_margin for more details).

If recovery_as_collision is true, any depenetration from the recovery phase is also reported as a collision; this is useful for checking whether the body would touch any other bodies.

max_collisions allows to retrieve more than one collision result.
# PinJoint2D

Inherits: Joint2D < Node2D < CanvasItem < Node < Object

A physics joint that attaches two 2D physics bodies at a single point, allowing them to freely rotate.

## Description

A physics joint that attaches two 2D physics bodies at a single point, allowing them to freely rotate. For example, a RigidBody2D can be attached to a StaticBody2D to create a pendulum or a seesaw.

## Properties

bool | angular_limit_enabled | false
float | angular_limit_lower | 0.0
float | angular_limit_upper | 0.0
bool | motor_enabled | false
float | motor_target_velocity | 0.0
float | softness | 0.0

---

## Property Descriptions

bool angular_limit_enabled = false 

- void set_angular_limit_enabled(value: bool)
- bool is_angular_limit_enabled()

If true, the pin maximum and minimum rotation, defined by angular_limit_lower and angular_limit_upper are applied.

---

float angular_limit_lower = 0.0 

- void set_angular_limit_lower(value: float)
- float get_angular_limit_lower()

The minimum rotation. Only active if angular_limit_enabled is true.

---

float angular_limit_upper = 0.0 

- void set_angular_limit_upper(value: float)
- float get_angular_limit_upper()

The maximum rotation. Only active if angular_limit_enabled is true.

---

bool motor_enabled = false 

- void set_motor_enabled(value: bool)
- bool is_motor_enabled()

When activated, a motor turns the pin.

---

float motor_target_velocity = 0.0 

- void set_motor_target_velocity(value: float)
- float get_motor_target_velocity()

Target speed for the motor. In radians per second.

---

float softness = 0.0 

- void set_softness(value: float)
- float get_softness()

The higher this value, the more the bond to the pinned partner can flex.
# PinJoint3D

Inherits: Joint3D < Node3D < Node < Object

A physics joint that attaches two 3D physics bodies at a single point, allowing them to freely rotate.

## Description

A physics joint that attaches two 3D physics bodies at a single point, allowing them to freely rotate. For example, a RigidBody3D can be attached to a StaticBody3D to create a pendulum or a seesaw.

## Properties

float | params/bias | 0.3
float | params/damping | 1.0
float | params/impulse_clamp | 0.0

## Methods

float | get_param(param: Param) const
void | set_param(param: Param, value: float)

---

## Enumerations

enum Param
Param PARAM_BIAS = 0

The force with which the pinned objects stay in positional relation to each other. The higher, the stronger.

Param PARAM_DAMPING = 1

The force with which the pinned objects stay in velocity relation to each other. The higher, the stronger.

Param PARAM_IMPULSE_CLAMP = 2

If above 0, this value is the maximum value for an impulse that this Joint3D produces.

---

## Property Descriptions

float params/bias = 0.3 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The force with which the pinned objects stay in positional relation to each other. The higher, the stronger.

---

float params/damping = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The force with which the pinned objects stay in velocity relation to each other. The higher, the stronger.

---

float params/impulse_clamp = 0.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

If above 0, this value is the maximum value for an impulse that this Joint3D produces.

---

## Method Descriptions

float get_param(param: Param) const 

Returns the value of the specified parameter.

---

void set_param(param: Param, value: float) 

Sets the value of the specified parameter.
# PointLight2D

Inherits: Light2D < Node2D < CanvasItem < Node < Object

Positional 2D light source.

## Description

Casts light in a 2D environment. This light's shape is defined by a (usually grayscale) texture.

## Tutorials

- 2D lights and shadows

## Properties

float | height | 0.0
Vector2 | offset | Vector2(0, 0)
Texture2D | texture |
float | texture_scale | 1.0

---

## Property Descriptions

float height = 0.0 

- void set_height(value: float)
- float get_height()

The height of the light. Used with 2D normal mapping. The units are in pixels, e.g. if the height is 100, then it will illuminate an object 100 pixels away at a 45° angle to the plane.

---

Vector2 offset = Vector2(0, 0) 

- void set_texture_offset(value: Vector2)
- Vector2 get_texture_offset()

The offset of the light's texture.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

Texture2D used for the light's appearance.

---

float texture_scale = 1.0 

- void set_texture_scale(value: float)
- float get_texture_scale()

The texture's scale factor.
# Polygon2D

Inherits: Node2D < CanvasItem < Node < Object

A 2D polygon.

## Description

A Polygon2D is defined by a set of points. Each point is connected to the next, with the final point being connected to the first, resulting in a closed polygon. Polygon2Ds can be filled with color (solid or gradient) or filled with a given texture.

## Properties

bool | antialiased | false
Color | color | Color(1, 1, 1, 1)
int | internal_vertex_count | 0
float | invert_border | 100.0
bool | invert_enabled | false
Vector2 | offset | Vector2(0, 0)
PackedVector2Array | polygon | PackedVector2Array()
Array | polygons | []
NodePath | skeleton | NodePath("")
Texture2D | texture |
Vector2 | texture_offset | Vector2(0, 0)
float | texture_rotation | 0.0
Vector2 | texture_scale | Vector2(1, 1)
PackedVector2Array | uv | PackedVector2Array()
PackedColorArray | vertex_colors | PackedColorArray()

## Methods

void | add_bone(path: NodePath, weights: PackedFloat32Array)
void | clear_bones()
void | erase_bone(index: int)
int | get_bone_count() const
NodePath | get_bone_path(index: int) const
PackedFloat32Array | get_bone_weights(index: int) const
void | set_bone_path(index: int, path: NodePath)
void | set_bone_weights(index: int, weights: PackedFloat32Array)

---

## Property Descriptions

bool antialiased = false 

- void set_antialiased(value: bool)
- bool get_antialiased()

If true, polygon edges will be anti-aliased.

---

Color color = Color(1, 1, 1, 1) 

- void set_color(value: Color)
- Color get_color()

The polygon's fill color. If texture is set, it will be multiplied by this color. It will also be the default color for vertices not set in vertex_colors.

---

int internal_vertex_count = 0 

- void set_internal_vertex_count(value: int)
- int get_internal_vertex_count()

Number of internal vertices, used for UV mapping.

---

float invert_border = 100.0 

- void set_invert_border(value: float)
- float get_invert_border()

Added padding applied to the bounding box when invert_enabled is set to true. Setting this value too small may result in a "Bad Polygon" error.

---

bool invert_enabled = false 

- void set_invert_enabled(value: bool)
- bool get_invert_enabled()

If true, the polygon will be inverted, containing the area outside the defined points and extending to the invert_border.

---

Vector2 offset = Vector2(0, 0) 

- void set_offset(value: Vector2)
- Vector2 get_offset()

The offset applied to each vertex.

---

PackedVector2Array polygon = PackedVector2Array() 

- void set_polygon(value: PackedVector2Array)
- PackedVector2Array get_polygon()

The polygon's list of vertices. The final point will be connected to the first.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

Array polygons = [] 

- void set_polygons(value: Array)
- Array get_polygons()

The list of polygons, in case more than one is being represented. Every individual polygon is stored as a PackedInt32Array where each int is an index to a point in polygon. If empty, this property will be ignored, and the resulting single polygon will be composed of all points in polygon, using the order they are stored in.

---

NodePath skeleton = NodePath("") 

- void set_skeleton(value: NodePath)
- NodePath get_skeleton()

Path to a Skeleton2D node used for skeleton-based deformations of this polygon. If empty or invalid, skeletal deformations will not be used.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The polygon's fill texture. Use uv to set texture coordinates.

---

Vector2 texture_offset = Vector2(0, 0) 

- void set_texture_offset(value: Vector2)
- Vector2 get_texture_offset()

Amount to offset the polygon's texture. If set to Vector2(0, 0), the texture's origin (its top-left corner) will be placed at the polygon's position.

---

float texture_rotation = 0.0 

- void set_texture_rotation(value: float)
- float get_texture_rotation()

The texture's rotation in radians.

---

Vector2 texture_scale = Vector2(1, 1) 

- void set_texture_scale(value: Vector2)
- Vector2 get_texture_scale()

Amount to multiply the uv coordinates when using texture. Larger values make the texture smaller, and vice versa.

---

PackedVector2Array uv = PackedVector2Array() 

- void set_uv(value: PackedVector2Array)
- PackedVector2Array get_uv()

Texture coordinates for each vertex of the polygon. There should be one UV value per polygon vertex. If there are fewer, undefined vertices will use Vector2(0, 0).

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

PackedColorArray vertex_colors = PackedColorArray() 

- void set_vertex_colors(value: PackedColorArray)
- PackedColorArray get_vertex_colors()

Color for each vertex. Colors are interpolated between vertices, resulting in smooth gradients. There should be one per polygon vertex. If there are fewer, undefined vertices will use color.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedColorArray for more details.

---

## Method Descriptions

void add_bone(path: NodePath, weights: PackedFloat32Array) 

Adds a bone with the specified path and weights.

---

void clear_bones() 

Removes all bones from this Polygon2D.

---

void erase_bone(index: int) 

Removes the specified bone from this Polygon2D.

---

int get_bone_count() const 

Returns the number of bones in this Polygon2D.

---

NodePath get_bone_path(index: int) const 

Returns the path to the node associated with the specified bone.

---

PackedFloat32Array get_bone_weights(index: int) const 

Returns the weight values of the specified bone.

---

void set_bone_path(index: int, path: NodePath) 

Sets the path to the node associated with the specified bone.

---

void set_bone_weights(index: int, weights: PackedFloat32Array) 

Sets the weight values for the specified bone.
# Popup

Inherits: Window < Viewport < Node < Object

Inherited By: PopupMenu, PopupPanel

Base class for contextual windows and panels with fixed position.

## Description

Popup is a base class for contextual windows and panels with fixed position. It's a modal by default (see Window.popup_window) and provides methods for implementing custom popup behavior.

Note: Popup is invisible by default. To make it visible, call one of the popup_* methods from Window on the node, such as Window.popup_centered_clamped().

## Properties

bool | borderless | true (overrides Window)
bool | maximize_disabled | true (overrides Window)
bool | minimize_disabled | true (overrides Window)
bool | popup_window | true (overrides Window)
bool | popup_wm_hint | true (overrides Window)
bool | transient | true (overrides Window)
bool | unresizable | true (overrides Window)
bool | visible | false (overrides Window)
bool | wrap_controls | true (overrides Window)

---

## Signals

popup_hide() 

Emitted when the popup is hidden.
# PopupMenu

Inherits: Popup < Window < Viewport < Node < Object

A modal window used to display a list of options.

## Description

PopupMenu is a modal window used to display a list of options. Useful for toolbars and context menus.

The size of a PopupMenu can be limited by using Window.max_size. If the height of the list of items is larger than the maximum height of the PopupMenu, a ScrollContainer within the popup will allow the user to scroll the contents. If no maximum size is set, or if it is set to 0, the PopupMenu height will be limited by its parent rect.

All set_* methods allow negative item indices, i.e. -1 to access the last item, -2 to select the second-to-last item, and so on.

Incremental search: Like ItemList and Tree, PopupMenu supports searching within the list while the control is focused. Press a key that matches the first letter of an item's name to select the first item starting with the given letter. After that point, there are two ways to perform incremental search: 1) Press the same key again before the timeout duration to select the next item starting with the same letter. 2) Press letter keys that match the rest of the word before the timeout duration to match to select the item in question directly. Both of these actions will be reset to the beginning of the list if the timeout duration has passed since the last keystroke was registered. You can adjust the timeout duration by changing ProjectSettings.gui/timers/incremental_search_max_interval_msec.

Note: PopupMenu is invisible by default. To make it visible, call one of the popup_* methods from Window on the node, such as Window.popup_centered_clamped().

Note: The ID values used for items are limited to 32 bits, not full 64 bits of int. This has a range of -2^32 to 2^32 - 1, i.e. -2147483648 to 2147483647.

## Properties

bool | allow_search | true
DefaultCanvasItemTextureFilter | canvas_item_default_texture_filter | 4 (overrides Viewport)
DefaultCanvasItemTextureRepeat | canvas_item_default_texture_repeat | 3 (overrides Viewport)
bool | hide_on_checkable_item_selection | true
bool | hide_on_item_selection | true
bool | hide_on_state_item_selection | false
int | item_count | 0
int | item_{index}/checkable | 0
bool | item_{index}/checked | false
bool | item_{index}/disabled | false
Texture2D | item_{index}/icon |
int | item_{index}/id | 0
bool | item_{index}/separator | false
String | item_{index}/text | ""
bool | prefer_native_menu | false
bool | search_bar_enabled | false
bool | search_bar_fuzzy_search_enabled | true
int | search_bar_fuzzy_search_max_misses | 2
int | search_bar_min_item_count | 0
bool | shrink_height | true
bool | shrink_width | true
float | submenu_popup_delay | 0.2
SystemMenus | system_menu_id | 0
bool | transparent | true (overrides Window)
bool | transparent_bg | true (overrides Viewport)

## Methods

bool | activate_item_by_event(event: InputEvent, for_global_only: bool = false)
void | add_check_item(label: String, id: int = -1, accel: Key = 0)
void | add_check_shortcut(shortcut: Shortcut, id: int = -1, global: bool = false)
void | add_icon_check_item(texture: Texture2D, label: String, id: int = -1, accel: Key = 0)
void | add_icon_check_shortcut(texture: Texture2D, shortcut: Shortcut, id: int = -1, global: bool = false)
void | add_icon_item(texture: Texture2D, label: String, id: int = -1, accel: Key = 0)
void | add_icon_radio_check_item(texture: Texture2D, label: String, id: int = -1, accel: Key = 0)
void | add_icon_radio_check_shortcut(texture: Texture2D, shortcut: Shortcut, id: int = -1, global: bool = false)
void | add_icon_shortcut(texture: Texture2D, shortcut: Shortcut, id: int = -1, global: bool = false, allow_echo: bool = false)
void | add_item(label: String, id: int = -1, accel: Key = 0)
void | add_multistate_item(label: String, max_states: int, default_state: int = 0, id: int = -1, accel: Key = 0)
void | add_radio_check_item(label: String, id: int = -1, accel: Key = 0)
void | add_radio_check_shortcut(shortcut: Shortcut, id: int = -1, global: bool = false)
void | add_separator(label: String = "", id: int = -1)
void | add_shortcut(shortcut: Shortcut, id: int = -1, global: bool = false, allow_echo: bool = false)
void | add_submenu_item(label: String, submenu: String, id: int = -1)
void | add_submenu_node_item(label: String, submenu: PopupMenu, id: int = -1)
void | clear(free_submenus: bool = false)
int | get_focused_item() const
Key | get_item_accelerator(index: int) const
AutoTranslateMode | get_item_auto_translate_mode(index: int) const
Texture2D | get_item_icon(index: int) const
int | get_item_icon_max_width(index: int) const
Color | get_item_icon_modulate(index: int) const
int | get_item_id(index: int) const
int | get_item_indent(index: int) const
int | get_item_index(id: int) const
String | get_item_language(index: int) const
Variant | get_item_metadata(index: int) const
int | get_item_multistate(index: int) const
int | get_item_multistate_max(index: int) const
Shortcut | get_item_shortcut(index: int) const
String | get_item_submenu(index: int) const
PopupMenu | get_item_submenu_node(index: int) const
String | get_item_text(index: int) const
TextDirection | get_item_text_direction(index: int) const
String | get_item_tooltip(index: int) const
bool | is_item_checkable(index: int) const
bool | is_item_checked(index: int) const
bool | is_item_disabled(index: int) const
bool | is_item_radio_checkable(index: int) const
bool | is_item_separator(index: int) const
bool | is_item_shortcut_disabled(index: int) const
bool | is_native_menu() const
bool | is_system_menu() const
void | remove_item(index: int)
void | scroll_to_item(index: int)
void | set_focused_item(index: int)
void | set_item_accelerator(index: int, accel: Key)
void | set_item_as_checkable(index: int, enable: bool)
void | set_item_as_radio_checkable(index: int, enable: bool)
void | set_item_as_separator(index: int, enable: bool)
void | set_item_auto_translate_mode(index: int, mode: AutoTranslateMode)
void | set_item_checked(index: int, checked: bool)
void | set_item_disabled(index: int, disabled: bool)
void | set_item_icon(index: int, icon: Texture2D)
void | set_item_icon_max_width(index: int, width: int)
void | set_item_icon_modulate(index: int, modulate: Color)
void | set_item_id(index: int, id: int)
void | set_item_indent(index: int, indent: int)
void | set_item_index(index: int, target_index: int)
void | set_item_language(index: int, language: String)
void | set_item_metadata(index: int, metadata: Variant)
void | set_item_multistate(index: int, state: int)
void | set_item_multistate_max(index: int, max_states: int)
void | set_item_shortcut(index: int, shortcut: Shortcut, global: bool = false)
void | set_item_shortcut_disabled(index: int, disabled: bool)
void | set_item_submenu(index: int, submenu: String)
void | set_item_submenu_node(index: int, submenu: PopupMenu)
void | set_item_text(index: int, text: String)
void | set_item_text_direction(index: int, direction: TextDirection)
void | set_item_tooltip(index: int, tooltip: String)
void | toggle_item_checked(index: int)
void | toggle_item_multistate(index: int)

## Theme Properties

Color | font_accelerator_color | Color(0.7, 0.7, 0.7, 0.8)
Color | font_color | Color(0.875, 0.875, 0.875, 1)
Color | font_disabled_color | Color(0.4, 0.4, 0.4, 0.8)
Color | font_hover_color | Color(0.875, 0.875, 0.875, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_separator_color | Color(0.875, 0.875, 0.875, 1)
Color | font_separator_outline_color | Color(0, 0, 0, 1)
int | gutter_compact | 1
int | h_separation | 4
int | icon_max_width | 0
int | indent | 10
int | item_end_padding | 2
int | item_start_padding | 2
int | outline_size | 0
int | search_bar_separation | 4
int | separator_outline_size | 0
int | v_separation | 4
Font | font |
Font | font_separator |
int | font_separator_size |
int | font_size |
Texture2D | checked |
Texture2D | checked_disabled |
Texture2D | radio_checked |
Texture2D | radio_checked_disabled |
Texture2D | radio_unchecked |
Texture2D | radio_unchecked_disabled |
Texture2D | search |
Texture2D | submenu |
Texture2D | submenu_mirrored |
Texture2D | unchecked |
Texture2D | unchecked_disabled |
StyleBox | hover |
StyleBox | labeled_separator_left |
StyleBox | labeled_separator_right |
StyleBox | panel |
StyleBox | separator |

---

## Signals

id_focused(id: int) 

Emitted when the user navigated to an item of some id using the ProjectSettings.input/ui_up or ProjectSettings.input/ui_down input action.

---

id_pressed(id: int) 

Emitted when an item of some id is pressed. Also emitted when its accelerator is activated on macOS.

Note: If id is negative (either explicitly or due to overflow), this will return the corresponding index instead.

---

index_pressed(index: int) 

Emitted when an item of some index is pressed. Also emitted when its accelerator is activated on macOS.

---

menu_changed() 

Emitted when any item is added, modified or removed.

---

## Property Descriptions

bool allow_search = true 

- void set_allow_search(value: bool)
- bool get_allow_search()

If true, allows navigating PopupMenu with letter keys.

---

bool hide_on_checkable_item_selection = true 

- void set_hide_on_checkable_item_selection(value: bool)
- bool is_hide_on_checkable_item_selection()

If true, hides the PopupMenu when a checkbox or radio button is selected.

---

bool hide_on_item_selection = true 

- void set_hide_on_item_selection(value: bool)
- bool is_hide_on_item_selection()

If true, hides the PopupMenu when an item is selected.

---

bool hide_on_state_item_selection = false 

- void set_hide_on_state_item_selection(value: bool)
- bool is_hide_on_state_item_selection()

If true, hides the PopupMenu when a state item is selected.

---

int item_count = 0 

- void set_item_count(value: int)
- int get_item_count()

The number of items currently in the list.

---

int item_{index}/checkable = 0 

The checkable item type of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool item_{index}/checked = false 

If true, the item at index is checked.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool item_{index}/disabled = false 

If true, the item at index is disabled.

Note: index is a value in the 0 .. item_count - 1 range.

---

Texture2D item_{index}/icon 

The icon of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

int item_{index}/id = 0 

The ID of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool item_{index}/separator = false 

If true, the item at index is a separator.

Note: index is a value in the 0 .. item_count - 1 range.

---

String item_{index}/text = "" 

The text of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool prefer_native_menu = false 

- void set_prefer_native_menu(value: bool)
- bool is_prefer_native_menu()

If true, MenuBar will use native menu when supported.

Note: If PopupMenu is linked to StatusIndicator, MenuBar, or another PopupMenu item it can use native menu regardless of this property, use is_native_menu() to check it.

---

bool search_bar_enabled = false 

- void set_search_bar_enabled(value: bool)
- bool is_search_bar_enabled()

If true, shows a search bar at the top of the PopupMenu for filtering items. See search_bar_min_item_count for dynamically controlling its visibility based on the number of items.

Note: When enabled, allow_search is ignored.

---

bool search_bar_fuzzy_search_enabled = true 

- void set_search_bar_fuzzy_search_enabled(value: bool)
- bool is_search_bar_fuzzy_search_enabled()

If true, enables fuzzy searching in the PopupMenu search bar. This allows the search results to include items that almost match the search query, as well items that match the individual characters of the search query, but not in sequence.

Use search_bar_fuzzy_search_max_misses to set the maximum number of mismatches allowed in the search results.

---

int search_bar_fuzzy_search_max_misses = 2 

- void set_search_bar_fuzzy_search_max_misses(value: int)
- int get_search_bar_fuzzy_search_max_misses()

Sets the maximum number of mismatches allowed in each search result when fuzzy searching is enabled for the PopupMenu search bar. Any item with more mismatches will be hidden from the search results.

---

int search_bar_min_item_count = 0 

- void set_search_bar_min_item_count(value: int)
- int get_search_bar_min_item_count()

Sets the minimum number of items required for the search bar to be visible. search_bar_enabled must be true for this to have any effect. Separator items are not counted.

---

bool shrink_height = true 

- void set_shrink_height(value: bool)
- bool get_shrink_height()

If true, shrinks PopupMenu to minimum height when it's shown.

---

bool shrink_width = true 

- void set_shrink_width(value: bool)
- bool get_shrink_width()

If true, shrinks PopupMenu to minimum width when it's shown.

---

float submenu_popup_delay = 0.2 

- void set_submenu_popup_delay(value: float)
- float get_submenu_popup_delay()

Sets the delay time in seconds for the submenu item to popup on mouse hovering. If the popup menu is added as a child of another (acting as a submenu), it will inherit the delay time of the parent menu item.

Note: If the mouse is exiting a submenu item with an open submenu and enters a different submenu item, the submenu popup delay time is affected by the direction of the mouse movement toward the open submenu. If the mouse is moving toward the submenu, the open submenu will wait approximately 0.5 seconds before closing, which then allows the hovered submenu item to open. This additional delay allows the mouse time to move to the open submenu across other menu items without prematurely closing. If the mouse is not moving toward the open submenu, for example in a downward direction, the open submenu will close immediately.

---

SystemMenus system_menu_id = 0 

- void set_system_menu(value: SystemMenus)
- SystemMenus get_system_menu()

If set to one of the values of SystemMenus, this PopupMenu is bound to the special system menu. Only one PopupMenu can be bound to each special menu at a time.

---

## Method Descriptions

bool activate_item_by_event(event: InputEvent, for_global_only: bool = false) 

Checks the provided event against the PopupMenu's shortcuts and accelerators, and activates the first item with matching events. If for_global_only is true, only shortcuts and accelerators with global set to true will be called.

Returns true if an item was successfully activated.

Note: Certain Controls, such as MenuButton, will call this method automatically.

---

void add_check_item(label: String, id: int = -1, accel: Key = 0) 

Adds a new checkable item with text label.

An id can optionally be provided, as well as an accelerator (accel). If no id is provided, one will be created from the index. If no accel is provided, then the default value of 0 (corresponding to @GlobalScope.KEY_NONE) will be assigned to the item (which means it won't have any accelerator). See get_item_accelerator() for more info on accelerators.

Note: Checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

---

void add_check_shortcut(shortcut: Shortcut, id: int = -1, global: bool = false) 

Adds a new checkable item and assigns the specified Shortcut to it. Sets the label of the checkbox to the Shortcut's name.

An id can optionally be provided. If no id is provided, one will be created from the index.

Note: Checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

---

void add_icon_check_item(texture: Texture2D, label: String, id: int = -1, accel: Key = 0) 

Adds a new checkable item with text label and icon texture.

An id can optionally be provided, as well as an accelerator (accel). If no id is provided, one will be created from the index. If no accel is provided, then the default value of 0 (corresponding to @GlobalScope.KEY_NONE) will be assigned to the item (which means it won't have any accelerator). See get_item_accelerator() for more info on accelerators.

Note: Checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

---

void add_icon_check_shortcut(texture: Texture2D, shortcut: Shortcut, id: int = -1, global: bool = false) 

Adds a new checkable item and assigns the specified Shortcut and icon texture to it. Sets the label of the checkbox to the Shortcut's name.

An id can optionally be provided. If no id is provided, one will be created from the index.

Note: Checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

---

void add_icon_item(texture: Texture2D, label: String, id: int = -1, accel: Key = 0) 

Adds a new item with text label and icon texture.

An id can optionally be provided, as well as an accelerator (accel). If no id is provided, one will be created from the index. If no accel is provided, then the default value of 0 (corresponding to @GlobalScope.KEY_NONE) will be assigned to the item (which means it won't have any accelerator). See get_item_accelerator() for more info on accelerators.

---

void add_icon_radio_check_item(texture: Texture2D, label: String, id: int = -1, accel: Key = 0) 

Same as add_icon_check_item(), but uses a radio check button.

---

void add_icon_radio_check_shortcut(texture: Texture2D, shortcut: Shortcut, id: int = -1, global: bool = false) 

Same as add_icon_check_shortcut(), but uses a radio check button.

---

void add_icon_shortcut(texture: Texture2D, shortcut: Shortcut, id: int = -1, global: bool = false, allow_echo: bool = false) 

Adds a new item and assigns the specified Shortcut and icon texture to it. Sets the label of the checkbox to the Shortcut's name.

An id can optionally be provided. If no id is provided, one will be created from the index.

If allow_echo is true, the shortcut can be activated with echo events.

---

void add_item(label: String, id: int = -1, accel: Key = 0) 

Adds a new item with text label.

An id can optionally be provided, as well as an accelerator (accel). If no id is provided, one will be created from the index. If no accel is provided, then the default value of 0 (corresponding to @GlobalScope.KEY_NONE) will be assigned to the item (which means it won't have any accelerator). See get_item_accelerator() for more info on accelerators.

Note: The provided id is used only in id_pressed and id_focused signals. It's not related to the index arguments in e.g. set_item_checked().

---

void add_multistate_item(label: String, max_states: int, default_state: int = 0, id: int = -1, accel: Key = 0) 

Adds a new multistate item with text label.

Contrarily to normal binary items, multistate items can have more than two states, as defined by max_states. The default value is defined by default_state.

An id can optionally be provided, as well as an accelerator (accel). If no id is provided, one will be created from the index. If no accel is provided, then the default value of 0 (corresponding to @GlobalScope.KEY_NONE) will be assigned to the item (which means it won't have any accelerator). See get_item_accelerator() for more info on accelerators.

```gdscript
func _ready():
    add_multistate_item("Item", 3, 0)
    index_pressed.connect(func(index: int):
            toggle_item_multistate(index)
            match get_item_multistate(index):
                0:
                    print("First state")
                1:
                    print("Second state")
                2:
                    print("Third state")
        )
```

Note: Multistate items don't update their state automatically and must be done manually. See toggle_item_multistate(), set_item_multistate() and get_item_multistate() for more info on how to control it.

---

void add_radio_check_item(label: String, id: int = -1, accel: Key = 0) 

Adds a new radio check button with text label.

An id can optionally be provided, as well as an accelerator (accel). If no id is provided, one will be created from the index. If no accel is provided, then the default value of 0 (corresponding to @GlobalScope.KEY_NONE) will be assigned to the item (which means it won't have any accelerator). See get_item_accelerator() for more info on accelerators.

Note: Checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

---

void add_radio_check_shortcut(shortcut: Shortcut, id: int = -1, global: bool = false) 

Adds a new radio check button and assigns a Shortcut to it. Sets the label of the checkbox to the Shortcut's name.

An id can optionally be provided. If no id is provided, one will be created from the index.

Note: Checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

---

void add_separator(label: String = "", id: int = -1) 

Adds a separator between items. Separators also occupy an index, which you can set by using the id parameter.

A label can optionally be provided, which will appear at the center of the separator.

---

void add_shortcut(shortcut: Shortcut, id: int = -1, global: bool = false, allow_echo: bool = false) 

Adds a Shortcut.

An id can optionally be provided. If no id is provided, one will be created from the index.

If allow_echo is true, the shortcut can be activated with echo events.

---

void add_submenu_item(label: String, submenu: String, id: int = -1) 

Deprecated: Prefer using add_submenu_node_item() instead.

Adds an item that will act as a submenu of the parent PopupMenu node when clicked. The submenu argument must be the name of an existing PopupMenu that has been added as a child to this node. This submenu will be shown when the item is clicked, hovered for long enough, or activated using the ui_select or ui_right input actions.

An id can optionally be provided. If no id is provided, one will be created from the index.

---

void add_submenu_node_item(label: String, submenu: PopupMenu, id: int = -1) 

Adds an item that will act as a submenu of the parent PopupMenu node when clicked. This submenu will be shown when the item is clicked, hovered for long enough, or activated using the ui_select or ui_right input actions.

submenu must be either child of this PopupMenu or has no parent node (in which case it will be automatically added as a child). If the submenu popup has another parent, this method will fail.

An id can optionally be provided. If no id is provided, one will be created from the index.

---

void clear(free_submenus: bool = false) 

Removes all items from the PopupMenu. If free_submenus is true, the submenu nodes are automatically freed.

---

int get_focused_item() const 

Returns the index of the currently focused item. Returns -1 if no item is focused.

---

Key get_item_accelerator(index: int) const 

Returns the accelerator of the item at the given index. An accelerator is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The return value is an integer which is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A). If no accelerator is defined for the specified index, get_item_accelerator() returns 0 (corresponding to @GlobalScope.KEY_NONE).

---

AutoTranslateMode get_item_auto_translate_mode(index: int) const 

Returns the auto translate mode of the item at the given index.

---

Texture2D get_item_icon(index: int) const 

Returns the icon of the item at the given index.

---

int get_item_icon_max_width(index: int) const 

Returns the maximum allowed width of the icon for the item at the given index.

---

Color get_item_icon_modulate(index: int) const 

Returns a Color modulating the item's icon at the given index.

---

int get_item_id(index: int) const 

Returns the ID of the item at the given index.

---

int get_item_indent(index: int) const 

Returns the horizontal offset of the item at the given index.

---

int get_item_index(id: int) const 

Returns the index of the item containing the specified id. The index is automatically assigned to each item by the engine when added and represents the order items will be displayed.

---

String get_item_language(index: int) const 

Returns item's text language code.

---

Variant get_item_metadata(index: int) const 

Returns the metadata of the specified item, which might be of any type. You can set it with set_item_metadata(), which provides a simple way of assigning context data to items.

---

int get_item_multistate(index: int) const 

Returns the state of the item at the given index.

---

int get_item_multistate_max(index: int) const 

Returns the max states of the item at the given index.

---

Shortcut get_item_shortcut(index: int) const 

Returns the Shortcut associated with the item at the given index.

---

String get_item_submenu(index: int) const 

Deprecated: Prefer using get_item_submenu_node() instead.

Returns the submenu name of the item at the given index. See add_submenu_item() for more info on how to add a submenu.

---

PopupMenu get_item_submenu_node(index: int) const 

Returns the submenu of the item at the given index, or null if no submenu was added. See add_submenu_node_item() for more info on how to add a submenu.

---

String get_item_text(index: int) const 

Returns the text of the item at the given index.

---

TextDirection get_item_text_direction(index: int) const 

Returns item's text base writing direction.

---

String get_item_tooltip(index: int) const 

Returns the tooltip associated with the item at the given index.

---

bool is_item_checkable(index: int) const 

Returns true if the item at the given index is checkable in some way, i.e. if it has a checkbox or radio button.

Note: Checkable items just display a checkmark or radio button, but don't have any built-in checking behavior and must be checked/unchecked manually.

---

bool is_item_checked(index: int) const 

Returns true if the item at the given index is checked.

---

bool is_item_disabled(index: int) const 

Returns true if the item at the given index is disabled. When it is disabled it can't be selected, or its action invoked.

See set_item_disabled() for more info on how to disable an item.

---

bool is_item_radio_checkable(index: int) const 

Returns true if the item at the given index has radio button-style checkability.

Note: This is purely cosmetic; you must add the logic for checking/unchecking items in radio groups.

---

bool is_item_separator(index: int) const 

Returns true if the item is a separator. If it is, it will be displayed as a line. See add_separator() for more info on how to add a separator.

---

bool is_item_shortcut_disabled(index: int) const 

Returns true if the specified item's shortcut is disabled.

---

bool is_native_menu() const 

Returns true if the system native menu is supported and currently used by this PopupMenu.

---

bool is_system_menu() const 

Returns true if the menu is bound to the special system menu.

---

void remove_item(index: int) 

Removes the item at the given index from the menu.

Note: The indices of items after the removed item will be shifted by one.

---

void scroll_to_item(index: int) 

Moves the scroll view to make the item at the given index visible.

---

void set_focused_item(index: int) 

Sets the currently focused item as the given index.

Passing -1 as the index makes so that no item is focused.

---

void set_item_accelerator(index: int, accel: Key) 

Sets the accelerator of the item at the given index. An accelerator is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. accel is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

---

void set_item_as_checkable(index: int, enable: bool) 

Sets whether the item at the given index has a checkbox. If false, sets the type of the item to plain text.

Note: Checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually.

---

void set_item_as_radio_checkable(index: int, enable: bool) 

Sets the type of the item at the given index to radio button. If false, sets the type of the item to plain text.

---

void set_item_as_separator(index: int, enable: bool) 

Mark the item at the given index as a separator, which means that it would be displayed as a line. If false, sets the type of the item to plain text.

---

void set_item_auto_translate_mode(index: int, mode: AutoTranslateMode) 

Sets the auto translate mode of the item at the given index.

Items use Node.AUTO_TRANSLATE_MODE_INHERIT by default, which uses the same auto translate mode as the PopupMenu itself.

---

void set_item_checked(index: int, checked: bool) 

Sets the checkstate status of the item at the given index.

---

void set_item_disabled(index: int, disabled: bool) 

Enables/disables the item at the given index. When it is disabled, it can't be selected and its action can't be invoked.

---

void set_item_icon(index: int, icon: Texture2D) 

Replaces the Texture2D icon of the item at the given index.

---

void set_item_icon_max_width(index: int, width: int) 

Sets the maximum allowed width of the icon for the item at the given index. This limit is applied on top of the default size of the icon and on top of icon_max_width. The height is adjusted according to the icon's ratio.

---

void set_item_icon_modulate(index: int, modulate: Color) 

Sets a modulating Color of the item's icon at the given index.

---

void set_item_id(index: int, id: int) 

Sets the id of the item at the given index.

The id is used in id_pressed and id_focused signals.

---

void set_item_indent(index: int, indent: int) 

Sets the horizontal offset of the item at the given index.

---

void set_item_index(index: int, target_index: int) 

Changes the index of the item at index index to be at index target_index. This can be used to move an item above other items. The moved item will keep the same ID, even if it was generated from the original index.

Note: The indices of any items between index index and index target_index will be shifted by one.

---

void set_item_language(index: int, language: String) 

Sets the language code of the text for the item at the given index to language. This is used for line-breaking and text shaping algorithms. If language is empty, the current locale is used.

---

void set_item_metadata(index: int, metadata: Variant) 

Sets the metadata of an item, which may be of any type. You can later get it with get_item_metadata(), which provides a simple way of assigning context data to items.

---

void set_item_multistate(index: int, state: int) 

Sets the state of a multistate item. See add_multistate_item() for details.

---

void set_item_multistate_max(index: int, max_states: int) 

Sets the max states of a multistate item. See add_multistate_item() for details.

---

void set_item_shortcut(index: int, shortcut: Shortcut, global: bool = false) 

Sets a Shortcut for the item at the given index.

---

void set_item_shortcut_disabled(index: int, disabled: bool) 

Disables the Shortcut of the item at the given index.

---

void set_item_submenu(index: int, submenu: String) 

Deprecated: Prefer using set_item_submenu_node() instead.

Sets the submenu of the item at the given index. The submenu is the name of a child PopupMenu node that would be shown when the item is clicked.

---

void set_item_submenu_node(index: int, submenu: PopupMenu) 

Sets the submenu of the item at the given index. The submenu is a PopupMenu node that would be shown when the item is clicked. It must either be a child of this PopupMenu or has no parent (in which case it will be automatically added as a child). If the submenu popup has another parent, this method will fail.

---

void set_item_text(index: int, text: String) 

Sets the text of the item at the given index.

---

void set_item_text_direction(index: int, direction: TextDirection) 

Sets item's text base writing direction.

---

void set_item_tooltip(index: int, tooltip: String) 

Sets the String tooltip of the item at the given index.

---

void toggle_item_checked(index: int) 

Toggles the check state of the item at the given index.

---

void toggle_item_multistate(index: int) 

Cycle to the next state of a multistate item. See add_multistate_item() for details.

---

## Theme Property Descriptions

Color font_accelerator_color = Color(0.7, 0.7, 0.7, 0.8) 

The text Color used for shortcuts and accelerators that show next to the menu item name when defined. See get_item_accelerator() for more info on accelerators.

---

Color font_color = Color(0.875, 0.875, 0.875, 1) 

The default text Color for menu items' names.

---

Color font_disabled_color = Color(0.4, 0.4, 0.4, 0.8) 

Color used for disabled menu items' text.

---

Color font_hover_color = Color(0.875, 0.875, 0.875, 1) 

Color used for the hovered text.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the menu item.

---

Color font_separator_color = Color(0.875, 0.875, 0.875, 1) 

Color used for labeled separators' text. See add_separator().

---

Color font_separator_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the labeled separator.

---

int gutter_compact = 1 

If not 0, the icon gutter will be merged with the checkbox gutter when possible. This acts as a boolean.

---

int h_separation = 4 

The horizontal space between the item's elements.

---

int icon_max_width = 0 

The maximum allowed width of the item's icon. This limit is applied on top of the default size of the icon, but before the value set with set_item_icon_max_width(). The height is adjusted according to the icon's ratio.

---

int indent = 10 

Width of the single indentation level.

---

int item_end_padding = 2 

Horizontal padding to the right of the items (or left, in RTL layout).

---

int item_start_padding = 2 

Horizontal padding to the left of the items (or right, in RTL layout).

---

int outline_size = 0 

The size of the item text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int search_bar_separation = 4 

The vertical space between search bar and menu items.

---

int separator_outline_size = 0 

The size of the labeled separator text outline.

---

int v_separation = 4 

The vertical space between each menu item.

---

Font font 

Font used for the menu items.

---

Font font_separator 

Font used for the labeled separator.

---

int font_separator_size 

Font size of the labeled separator.

---

int font_size 

Font size of the menu items.

---

Texture2D checked 

Texture2D icon for the checked checkbox items.

---

Texture2D checked_disabled 

Texture2D icon for the checked checkbox items when they are disabled.

---

Texture2D radio_checked 

Texture2D icon for the checked radio button items.

---

Texture2D radio_checked_disabled 

Texture2D icon for the checked radio button items when they are disabled.

---

Texture2D radio_unchecked 

Texture2D icon for the unchecked radio button items.

---

Texture2D radio_unchecked_disabled 

Texture2D icon for the unchecked radio button items when they are disabled.

---

Texture2D search 

Texture2D icon for the search bar's search icon.

---

Texture2D submenu 

Texture2D icon for the submenu arrow (for left-to-right layouts).

---

Texture2D submenu_mirrored 

Texture2D icon for the submenu arrow (for right-to-left layouts).

---

Texture2D unchecked 

Texture2D icon for the unchecked checkbox items.

---

Texture2D unchecked_disabled 

Texture2D icon for the unchecked checkbox items when they are disabled.

---

StyleBox hover 

StyleBox displayed when the PopupMenu item is hovered.

---

StyleBox labeled_separator_left 

StyleBox for the left side of labeled separator. See add_separator().

---

StyleBox labeled_separator_right 

StyleBox for the right side of labeled separator. See add_separator().

---

StyleBox panel 

StyleBox for the background panel.

---

StyleBox separator 

StyleBox used for the separators. See add_separator().
# PopupPanel

Inherits: Popup < Window < Viewport < Node < Object

A popup with a panel background.

## Description

A popup with a configurable panel background. Any child controls added to this node will be stretched to fit the panel's size (similar to how PanelContainer works). If you are making windows, see Window.

## Properties

DefaultCanvasItemTextureFilter | canvas_item_default_texture_filter | 4 (overrides Viewport)
DefaultCanvasItemTextureRepeat | canvas_item_default_texture_repeat | 3 (overrides Viewport)
bool | transparent | true (overrides Window)
bool | transparent_bg | true (overrides Viewport)

## Theme Properties

StyleBox | panel

---

## Theme Property Descriptions

StyleBox panel 

StyleBox for the background panel.
# ProgressBar

Inherits: Range < Control < CanvasItem < Node < Object

A control used for visual representation of a percentage.

## Description

A control used for visual representation of a percentage. Shows the fill percentage in the center. Can also be used to show indeterminate progress. For more fill modes, use TextureProgressBar instead.

## Properties

bool | editor_preview_indeterminate |
int | fill_mode | 0
bool | indeterminate | false
bool | show_percentage | true

## Theme Properties

Color | font_color | Color(0.95, 0.95, 0.95, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
int | outline_size | 0
Font | font |
int | font_size |
StyleBox | background |
StyleBox | fill |

---

## Enumerations

enum FillMode
FillMode FILL_BEGIN_TO_END = 0

The progress bar fills from begin to end horizontally, according to the language direction. If Control.is_layout_rtl() returns false, it fills from left to right, and if it returns true, it fills from right to left.

FillMode FILL_END_TO_BEGIN = 1

The progress bar fills from end to begin horizontally, according to the language direction. If Control.is_layout_rtl() returns false, it fills from right to left, and if it returns true, it fills from left to right.

FillMode FILL_TOP_TO_BOTTOM = 2

The progress fills from top to bottom.

FillMode FILL_BOTTOM_TO_TOP = 3

The progress fills from bottom to top.

---

## Property Descriptions

bool editor_preview_indeterminate 

- void set_editor_preview_indeterminate(value: bool)
- bool is_editor_preview_indeterminate_enabled()

If false, the indeterminate animation will be paused in the editor.

---

int fill_mode = 0 

- void set_fill_mode(value: int)
- int get_fill_mode()

The fill direction. See FillMode for possible values.

---

bool indeterminate = false 

- void set_indeterminate(value: bool)
- bool is_indeterminate()

When set to true, the progress bar indicates that something is happening with an animation, but does not show the fill percentage or value.

---

bool show_percentage = true 

- void set_show_percentage(value: bool)
- bool is_percentage_shown()

If true, the fill percentage is displayed on the bar.

---

## Theme Property Descriptions

Color font_color = Color(0.95, 0.95, 0.95, 1) 

The color of the text.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the ProgressBar.

---

int outline_size = 0 

The size of the text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

Font font 

Font used to draw the fill percentage if show_percentage is true.

---

int font_size 

Font size used to draw the fill percentage if show_percentage is true.

---

StyleBox background 

The style of the background.

---

StyleBox fill 

The style of the progress (i.e. the part that fills the bar).
# Range

Inherits: Control < CanvasItem < Node < Object

Inherited By: EditorSpinSlider, ProgressBar, ScrollBar, Slider, SpinBox, TextureProgressBar

Abstract base class for controls that represent a number within a range.

## Description

Range is an abstract base class for controls that represent a number within a range, using a configured step and page size. See e.g. ScrollBar and Slider for examples of higher-level nodes using Range.

## Properties

bool | allow_greater | false
bool | allow_lesser | false
bool | exp_edit | false
float | max_value | 100.0
float | min_value | 0.0
float | page | 0.0
float | ratio |
bool | rounded | false
BitField[SizeFlags] | size_flags_vertical | 0 (overrides Control)
float | step | 0.01
float | value | 0.0

## Methods

void | _value_changed(new_value: float) virtual
void | set_value_no_signal(value: float)
void | share(with: Node)
void | unshare()

---

## Signals

changed() 

Emitted when min_value, max_value, page, or step change.

---

value_changed(value: float) 

Emitted when value changes. When used on a Slider, this is called continuously while dragging (potentially every frame). If you are performing an expensive operation in a function connected to value_changed, consider using a debouncing Timer to call the function less often.

Note: Unlike signals such as LineEdit.text_changed, value_changed is also emitted when value is set directly via code.

---

## Property Descriptions

bool allow_greater = false 

- void set_allow_greater(value: bool)
- bool is_greater_allowed()

If true, value may be greater than max_value.

---

bool allow_lesser = false 

- void set_allow_lesser(value: bool)
- bool is_lesser_allowed()

If true, value may be less than min_value.

---

bool exp_edit = false 

- void set_exp_ratio(value: bool)
- bool is_ratio_exp()

If true, and min_value is greater or equal to 0, value will be represented exponentially rather than linearly.

---

float max_value = 100.0 

- void set_max(value: float)
- float get_max()

Maximum value. Range is clamped if value is greater than max_value.

---

float min_value = 0.0 

- void set_min(value: float)
- float get_min()

Minimum value. Range is clamped if value is less than min_value.

---

float page = 0.0 

- void set_page(value: float)
- float get_page()

Page size. Used mainly for ScrollBar. A ScrollBar's grabber length is the ScrollBar's size multiplied by page over the difference between min_value and max_value.

---

float ratio 

- void set_as_ratio(value: float)
- float get_as_ratio()

The value mapped between 0 and 1.

---

bool rounded = false 

- void set_use_rounded_values(value: bool)
- bool is_using_rounded_values()

If true, value will always be rounded to the nearest integer.

---

float step = 0.01 

- void set_step(value: float)
- float get_step()

If greater than 0.0, value will always be rounded to a multiple of this property's value above min_value. For example, if min_value is 0.1 and step is 0.2, then value is limited to 0.1, 0.3, 0.5, and so on. If rounded is also true, value will first be rounded to a multiple of this property's value, then rounded to the nearest integer.

---

float value = 0.0 

- void set_value(value: float)
- float get_value()

Range's current value. Changing this property (even via code) will trigger value_changed signal. Use set_value_no_signal() if you want to avoid it.

---

## Method Descriptions

void _value_changed(new_value: float) virtual 

Called when the Range's value is changed (following the same conditions as value_changed).

---

void set_value_no_signal(value: float) 

Sets the Range's current value to the specified value, without emitting the value_changed signal.

---

void share(with: Node) 

Binds two Ranges together along with any ranges previously grouped with either of them. When any of range's member variables change, it will share the new value with all other ranges in its group.

---

void unshare() 

Stops the Range from sharing its member variables with any other.
# RayCast2D

Inherits: Node2D < CanvasItem < Node < Object

A ray in 2D space, used to find the first collision object it intersects.

## Description

A raycast represents a ray from its origin to its target_position that finds the closest object along its path, if it intersects any.

RayCast2D can ignore some objects by adding them to an exception list, by making its detection reporting ignore Area2Ds (collide_with_areas) or PhysicsBody2Ds (collide_with_bodies), or by configuring physics layers.

RayCast2D calculates intersection every physics frame, and it holds the result until the next physics frame. For an immediate raycast, or if you want to configure a RayCast2D multiple times within the same physics frame, use force_raycast_update().

To sweep over a region of 2D space, you can approximate the region with multiple RayCast2Ds or use ShapeCast2D.

## Tutorials

- Ray-casting

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 1
bool | enabled | true
bool | exclude_parent | true
bool | hit_from_inside | false
Vector2 | target_position | Vector2(0, 50)

## Methods

void | add_exception(node: CollisionObject2D)
void | add_exception_rid(rid: RID)
void | clear_exceptions()
void | force_raycast_update()
Object | get_collider() const
RID | get_collider_rid() const
int | get_collider_shape() const
bool | get_collision_mask_value(layer_number: int) const
Vector2 | get_collision_normal() const
Vector2 | get_collision_point() const
bool | is_colliding() const
void | remove_exception(node: CollisionObject2D)
void | remove_exception_rid(rid: RID)
void | set_collision_mask_value(layer_number: int, value: bool)

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, collisions with Area2Ds will be reported.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, collisions with PhysicsBody2Ds will be reported.

---

int collision_mask = 1 

- void set_collision_mask(value: int)
- int get_collision_mask()

The ray's collision mask. Only objects in at least one collision layer enabled in the mask will be detected. See Collision layers and masks in the documentation for more information.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

If true, collisions will be reported.

---

bool exclude_parent = true 

- void set_exclude_parent_body(value: bool)
- bool get_exclude_parent_body()

If true, this raycast will not report collisions with its parent node. This property only has an effect if the parent node is a CollisionObject2D. See also Node.get_parent() and add_exception().

---

bool hit_from_inside = false 

- void set_hit_from_inside(value: bool)
- bool is_hit_from_inside_enabled()

If true, the ray will detect a hit when starting inside shapes. In this case the collision normal will be Vector2(0, 0). Does not affect concave polygon shapes.

---

Vector2 target_position = Vector2(0, 50) 

- void set_target_position(value: Vector2)
- Vector2 get_target_position()

The ray's destination point, relative to this raycast's Node2D.position.

---

## Method Descriptions

void add_exception(node: CollisionObject2D) 

Adds a collision exception so the ray does not report collisions with the specified node.

---

void add_exception_rid(rid: RID) 

Adds a collision exception so the ray does not report collisions with the specified RID.

---

void clear_exceptions() 

Removes all collision exceptions for this ray.

---

void force_raycast_update() 

Updates the collision information for the ray immediately, without waiting for the next _physics_process call. Use this method, for example, when the ray or its parent has changed state.

Note: enabled does not need to be true for this to work.

---

Object get_collider() const 

Returns the first object that the ray intersects, or null if no object is intersecting the ray (i.e. is_colliding() returns false).

Note: This object is not guaranteed to be a CollisionObject2D. For example, if the ray intersects a TileMapLayer, the method will return a TileMapLayer instance.

---

RID get_collider_rid() const 

Returns the RID of the first object that the ray intersects, or an empty RID if no object is intersecting the ray (i.e. is_colliding() returns false).

---

int get_collider_shape() const 

Returns the shape ID of the first object that the ray intersects, or 0 if no object is intersecting the ray (i.e. is_colliding() returns false).

To get the intersected shape node, for a CollisionObject2D target, use:

```
var target = get_collider() # A CollisionObject2D.
var shape_id = get_collider_shape() # The shape index in the collider.
var owner_id = target.shape_find_owner(shape_id) # The owner ID in the collider.
var shape = target.shape_owner_get_owner(owner_id)
```

```
var target = (CollisionObject2D)GetCollider(); // A CollisionObject2D.
var shapeId = GetColliderShape(); // The shape index in the collider.
var ownerId = target.ShapeFindOwner(shapeId); // The owner ID in the collider.
var shape = target.ShapeOwnerGetOwner(ownerId);
```

---

bool get_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_mask is enabled, given a layer_number between 1 and 32.

---

Vector2 get_collision_normal() const 

Returns the normal of the intersecting object's shape at the collision point, or Vector2(0, 0) if the ray starts inside the shape and hit_from_inside is true.

Note: Check that is_colliding() returns true before calling this method to ensure the returned normal is valid and up-to-date.

---

Vector2 get_collision_point() const 

Returns the collision point at which the ray intersects the closest object, in the global coordinate system. If hit_from_inside is true and the ray starts inside of a collision shape, this function will return the origin point of the ray.

Note: Check that is_colliding() returns true before calling this method to ensure the returned point is valid and up-to-date.

---

bool is_colliding() const 

Returns whether any object is intersecting with the ray's vector (considering the vector length).

---

void remove_exception(node: CollisionObject2D) 

Removes a collision exception so the ray can report collisions with the specified node.

---

void remove_exception_rid(rid: RID) 

Removes a collision exception so the ray can report collisions with the specified RID.

---

void set_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_mask, given a layer_number between 1 and 32.
# RayCast3D

Inherits: Node3D < Node < Object

A ray in 3D space, used to find the first collision object it intersects.

## Description

A raycast represents a ray from its origin to its target_position that finds the closest object along its path, if it intersects any.

RayCast3D can ignore some objects by adding them to an exception list, by making its detection reporting ignore Area3Ds (collide_with_areas) or PhysicsBody3Ds (collide_with_bodies), or by configuring physics layers.

RayCast3D calculates intersection every physics frame, and it holds the result until the next physics frame. For an immediate raycast, or if you want to configure a RayCast3D multiple times within the same physics frame, use force_raycast_update().

To sweep over a region of 3D space, you can approximate the region with multiple RayCast3Ds or use ShapeCast3D.

## Tutorials

- Ray-casting
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 1
Color | debug_shape_custom_color | Color(0, 0, 0, 1)
int | debug_shape_thickness | 2
bool | enabled | true
bool | exclude_parent | true
bool | hit_back_faces | true
bool | hit_from_inside | false
Vector3 | target_position | Vector3(0, -1, 0)

## Methods

void | add_exception(node: CollisionObject3D)
void | add_exception_rid(rid: RID)
void | clear_exceptions()
void | force_raycast_update()
Object | get_collider() const
RID | get_collider_rid() const
int | get_collider_shape() const
int | get_collision_face_index() const
bool | get_collision_mask_value(layer_number: int) const
Vector3 | get_collision_normal() const
Vector3 | get_collision_point() const
bool | is_colliding() const
void | remove_exception(node: CollisionObject3D)
void | remove_exception_rid(rid: RID)
void | set_collision_mask_value(layer_number: int, value: bool)

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, collisions with Area3Ds will be reported.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, collisions with PhysicsBody3Ds will be reported.

---

int collision_mask = 1 

- void set_collision_mask(value: int)
- int get_collision_mask()

The ray's collision mask. Only objects in at least one collision layer enabled in the mask will be detected. See Collision layers and masks in the documentation for more information.

---

Color debug_shape_custom_color = Color(0, 0, 0, 1) 

- void set_debug_shape_custom_color(value: Color)
- Color get_debug_shape_custom_color()

The custom color to use to draw the shape in the editor and at run-time if Visible Collision Shapes is enabled in the Debug menu. This color will be highlighted at run-time if the RayCast3D is colliding with something.

If set to Color(0.0, 0.0, 0.0) (by default), the color set in ProjectSettings.debug/shapes/collision/shape_color is used.

---

int debug_shape_thickness = 2 

- void set_debug_shape_thickness(value: int)
- int get_debug_shape_thickness()

If set to 1, a line is used as the debug shape. Otherwise, a truncated pyramid is drawn to represent the RayCast3D. Requires Visible Collision Shapes to be enabled in the Debug menu for the debug shape to be visible at run-time.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

If true, collisions will be reported.

---

bool exclude_parent = true 

- void set_exclude_parent_body(value: bool)
- bool get_exclude_parent_body()

If true, this raycast will not report collisions with its parent node. This property only has an effect if the parent node is a CollisionObject3D. See also Node.get_parent() and add_exception().

---

bool hit_back_faces = true 

- void set_hit_back_faces(value: bool)
- bool is_hit_back_faces_enabled()

If true, the ray will hit back faces with concave polygon shapes with back face enabled or heightmap shapes.

---

bool hit_from_inside = false 

- void set_hit_from_inside(value: bool)
- bool is_hit_from_inside_enabled()

If true, the ray will detect a hit when starting inside shapes. In this case the collision normal will be Vector3(0, 0, 0). Does not affect shapes with no volume like concave polygon or heightmap.

---

Vector3 target_position = Vector3(0, -1, 0) 

- void set_target_position(value: Vector3)
- Vector3 get_target_position()

The ray's destination point, relative to this raycast's Node3D.position.

---

## Method Descriptions

void add_exception(node: CollisionObject3D) 

Adds a collision exception so the ray does not report collisions with the specified node.

---

void add_exception_rid(rid: RID) 

Adds a collision exception so the ray does not report collisions with the specified RID.

---

void clear_exceptions() 

Removes all collision exceptions for this ray.

---

void force_raycast_update() 

Updates the collision information for the ray immediately, without waiting for the next _physics_process call. Use this method, for example, when the ray or its parent has changed state.

Note: enabled does not need to be true for this to work.

---

Object get_collider() const 

Returns the first object that the ray intersects, or null if no object is intersecting the ray (i.e. is_colliding() returns false).

Note: This object is not guaranteed to be a CollisionObject3D. For example, if the ray intersects a CSGShape3D or a GridMap, the method will return a CSGShape3D or GridMap instance.

---

RID get_collider_rid() const 

Returns the RID of the first object that the ray intersects, or an empty RID if no object is intersecting the ray (i.e. is_colliding() returns false).

---

int get_collider_shape() const 

Returns the shape ID of the first object that the ray intersects, or 0 if no object is intersecting the ray (i.e. is_colliding() returns false).

To get the intersected shape node, for a CollisionObject3D target, use:

```
var target = get_collider() # A CollisionObject3D.
var shape_id = get_collider_shape() # The shape index in the collider.
var owner_id = target.shape_find_owner(shape_id) # The owner ID in the collider.
var shape = target.shape_owner_get_owner(owner_id)
```

```
var target = (CollisionObject3D)GetCollider(); // A CollisionObject3D.
var shapeId = GetColliderShape(); // The shape index in the collider.
var ownerId = target.ShapeFindOwner(shapeId); // The owner ID in the collider.
var shape = target.ShapeOwnerGetOwner(ownerId);
```

---

int get_collision_face_index() const 

Returns the collision object's face index at the collision point, or -1 if the shape intersecting the ray is not a ConcavePolygonShape3D.

---

bool get_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_mask is enabled, given a layer_number between 1 and 32.

---

Vector3 get_collision_normal() const 

Returns the normal of the intersecting object's shape at the collision point, or Vector3(0, 0, 0) if the ray starts inside the shape and hit_from_inside is true.

Note: Check that is_colliding() returns true before calling this method to ensure the returned normal is valid and up-to-date.

---

Vector3 get_collision_point() const 

Returns the collision point at which the ray intersects the closest object, in the global coordinate system. If hit_from_inside is true and the ray starts inside of a collision shape, this function will return the origin point of the ray.

Note: Check that is_colliding() returns true before calling this method to ensure the returned point is valid and up-to-date.

---

bool is_colliding() const 

Returns whether any object is intersecting with the ray's vector (considering the vector length).

---

void remove_exception(node: CollisionObject3D) 

Removes a collision exception so the ray can report collisions with the specified node.

---

void remove_exception_rid(rid: RID) 

Removes a collision exception so the ray can report collisions with the specified RID.

---

void set_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_mask, given a layer_number between 1 and 32.
# ReferenceRect

Inherits: Control < CanvasItem < Node < Object

A rectangular box for designing UIs.

## Description

A rectangular box that displays only a colored border around its rectangle (see Control.get_rect()). It can be used to visualize the extents of a Control node, for testing purposes.

## Properties

Color | border_color | Color(1, 0, 0, 1)
float | border_width | 1.0
bool | editor_only | true

---

## Property Descriptions

Color border_color = Color(1, 0, 0, 1) 

- void set_border_color(value: Color)
- Color get_border_color()

Sets the border color of the ReferenceRect.

---

float border_width = 1.0 

- void set_border_width(value: float)
- float get_border_width()

Sets the border width of the ReferenceRect. The border grows both inwards and outwards with respect to the rectangle box.

---

bool editor_only = true 

- void set_editor_only(value: bool)
- bool get_editor_only()

If true, the ReferenceRect will only be visible while in editor. Otherwise, ReferenceRect will be visible in the running project.
# ReflectionProbe

Inherits: VisualInstance3D < Node3D < Node < Object

Captures its surroundings to create fast, accurate reflections from a given point.

## Description

Captures its surroundings as a cubemap, and stores versions of it with increasing levels of blur to simulate different material roughnesses.

The ReflectionProbe is used to create high-quality reflections at a low performance cost (when update_mode is UPDATE_ONCE). ReflectionProbes can be blended together and with the rest of the scene smoothly. ReflectionProbes can also be combined with VoxelGI, SDFGI (Environment.sdfgi_enabled) and screen-space reflections (Environment.ssr_enabled) to get more accurate reflections in specific areas. ReflectionProbes render all objects within their cull_mask, so updating them can be quite expensive. It is best to update them once with the important static objects and then leave them as-is.

Note: Unlike VoxelGI and SDFGI, ReflectionProbes only source their environment from a WorldEnvironment node. If you specify an Environment resource within a Camera3D node, it will be ignored by the ReflectionProbe. This can lead to incorrect lighting within the ReflectionProbe.

Note: When using the Mobile rendering method, only 8 reflection probes can be displayed on each mesh resource, while the Compatibility rendering method only supports up to 2 reflection probes on each mesh. Attempting to display more than 8 reflection probes on a single mesh resource using the Mobile renderer will result in reflection probes flickering in and out as the camera moves, while the Compatibility renderer will not render any additional probes if more than 2 reflection probes are being used.

Note: When using the Mobile rendering method, reflection probes will only correctly affect meshes whose visibility AABB intersects with the reflection probe's AABB. If using a shader to deform the mesh in a way that makes it go outside its AABB, GeometryInstance3D.extra_cull_margin must be increased on the mesh. Otherwise, the reflection probe may not be visible on the mesh.

## Tutorials

- Reflection probes

## Properties

Color | ambient_color | Color(0, 0, 0, 1)
float | ambient_color_energy | 1.0
AmbientMode | ambient_mode | 1
float | blend_distance | 1.0
bool | box_projection | false
int | cull_mask | 1048575
bool | enable_shadows | false
float | intensity | 1.0
bool | interior | false
float | max_distance | 0.0
float | mesh_lod_threshold | 1.0
Vector3 | origin_offset | Vector3(0, 0, 0)
int | reflection_mask | 1048575
Vector3 | size | Vector3(20, 20, 20)
UpdateMode | update_mode | 0

---

## Enumerations

enum UpdateMode
UpdateMode UPDATE_ONCE = 0

Update the probe once on the next frame (recommended for most objects). The corresponding radiance map will be generated over the following six frames. This takes more time to update than UPDATE_ALWAYS, but it has a lower performance cost and can result in higher-quality reflections. The ReflectionProbe is updated when its transform changes, but not when nearby geometry changes. You can force a ReflectionProbe update by moving the ReflectionProbe slightly in any direction.

UpdateMode UPDATE_ALWAYS = 1

Update the probe every frame. This provides better results for fast-moving dynamic objects (such as cars). However, it has a significant performance cost. Due to the cost, it's recommended to only use one ReflectionProbe with UPDATE_ALWAYS at most per scene. For all other use cases, use UPDATE_ONCE.

---

enum AmbientMode
AmbientMode AMBIENT_DISABLED = 0

Do not apply any ambient lighting inside the ReflectionProbe's box defined by its size.

AmbientMode AMBIENT_ENVIRONMENT = 1

Apply automatically-sourced environment lighting inside the ReflectionProbe's box defined by its size.

AmbientMode AMBIENT_COLOR = 2

Apply custom ambient lighting inside the ReflectionProbe's box defined by its size. See ambient_color and ambient_color_energy.

---

## Property Descriptions

Color ambient_color = Color(0, 0, 0, 1) 

- void set_ambient_color(value: Color)
- Color get_ambient_color()

The custom ambient color to use within the ReflectionProbe's box defined by its size. Only effective if ambient_mode is AMBIENT_COLOR.

---

float ambient_color_energy = 1.0 

- void set_ambient_color_energy(value: float)
- float get_ambient_color_energy()

The custom ambient color energy to use within the ReflectionProbe's box defined by its size. Only effective if ambient_mode is AMBIENT_COLOR.

---

AmbientMode ambient_mode = 1 

- void set_ambient_mode(value: AmbientMode)
- AmbientMode get_ambient_mode()

The ambient color to use within the ReflectionProbe's box defined by its size. The ambient color will smoothly blend with other ReflectionProbes and the rest of the scene (outside the ReflectionProbe's box defined by its size).

---

float blend_distance = 1.0 

- void set_blend_distance(value: float)
- float get_blend_distance()

Defines the distance in meters over which a probe blends into the scene.

---

bool box_projection = false 

- void set_enable_box_projection(value: bool)
- bool is_box_projection_enabled()

If true, enables box projection. This makes reflections look more correct in rectangle-shaped rooms by offsetting the reflection center depending on the camera's location.

Note: To better fit rectangle-shaped rooms that are not aligned to the grid, you can rotate the ReflectionProbe node.

---

int cull_mask = 1048575 

- void set_cull_mask(value: int)
- int get_cull_mask()

Sets the cull mask which determines what objects are drawn by this probe. Every VisualInstance3D with a layer included in this cull mask will be rendered by the probe. It is best to only include large objects which are likely to take up a lot of space in the reflection in order to save on rendering cost.

This can also be used to prevent an object from reflecting upon itself (for instance, a ReflectionProbe centered on a vehicle).

---

bool enable_shadows = false 

- void set_enable_shadows(value: bool)
- bool are_shadows_enabled()

If true, computes shadows in the reflection probe. This makes the reflection probe slower to render; you may want to disable this if using the UPDATE_ALWAYS update_mode.

---

float intensity = 1.0 

- void set_intensity(value: float)
- float get_intensity()

Defines the reflection intensity. Intensity modulates the strength of the reflection.

---

bool interior = false 

- void set_as_interior(value: bool)
- bool is_set_as_interior()

If true, reflections will ignore sky contribution.

---

float max_distance = 0.0 

- void set_max_distance(value: float)
- float get_max_distance()

The maximum distance away from the ReflectionProbe an object can be before it is culled. Decrease this to improve performance, especially when using the UPDATE_ALWAYS update_mode.

Note: The maximum reflection distance is always at least equal to the probe's extents. This means that decreasing max_distance will not always cull objects from reflections, especially if the reflection probe's box defined by its size is already large.

---

float mesh_lod_threshold = 1.0 

- void set_mesh_lod_threshold(value: float)
- float get_mesh_lod_threshold()

The automatic LOD bias to use for meshes rendered within the ReflectionProbe (this is analog to Viewport.mesh_lod_threshold). Higher values will use less detailed versions of meshes that have LOD variations generated. If set to 0.0, automatic LOD is disabled. Increase mesh_lod_threshold to improve performance at the cost of geometry detail, especially when using the UPDATE_ALWAYS update_mode.

Note: mesh_lod_threshold does not affect GeometryInstance3D visibility ranges (also known as "manual" LOD or hierarchical LOD).

---

Vector3 origin_offset = Vector3(0, 0, 0) 

- void set_origin_offset(value: Vector3)
- Vector3 get_origin_offset()

Sets the origin offset to be used when this ReflectionProbe is in box_projection mode. This can be set to a non-zero value to ensure a reflection fits a rectangle-shaped room, while reducing the number of objects that "get in the way" of the reflection.

---

int reflection_mask = 1048575 

- void set_reflection_mask(value: int)
- int get_reflection_mask()

Sets the reflection mask which determines what objects have reflections applied from this probe. Every VisualInstance3D with a layer included in this reflection mask will have reflections applied from this probe. See also cull_mask, which can be used to exclude objects from appearing in the reflection while still making them affected by the ReflectionProbe.

---

Vector3 size = Vector3(20, 20, 20) 

- void set_size(value: Vector3)
- Vector3 get_size()

The size of the reflection probe. The larger the size, the more space covered by the probe, which will lower the perceived resolution. It is best to keep the size only as large as you need it.

Note: To better fit areas that are not aligned to the grid, you can rotate the ReflectionProbe node.

---

UpdateMode update_mode = 0 

- void set_update_mode(value: UpdateMode)
- UpdateMode get_update_mode()

Sets how frequently the ReflectionProbe is updated. Can be UPDATE_ONCE or UPDATE_ALWAYS.
# RemoteTransform2D

Inherits: Node2D < CanvasItem < Node < Object

RemoteTransform2D pushes its own Transform2D to another Node2D derived node in the scene.

## Description

RemoteTransform2D pushes its own Transform2D to another Node2D derived node (called the remote node) in the scene.

It can be set to update another node's position, rotation and/or scale. It can use either global or local coordinates.

## Properties

NodePath | remote_path | NodePath("")
bool | update_position | true
bool | update_rotation | true
bool | update_scale | true
bool | use_global_coordinates | true

## Methods

void | force_update_cache()

---

## Property Descriptions

NodePath remote_path = NodePath("") 

- void set_remote_node(value: NodePath)
- NodePath get_remote_node()

The NodePath to the remote node, relative to the RemoteTransform2D's position in the scene.

---

bool update_position = true 

- void set_update_position(value: bool)
- bool get_update_position()

If true, the remote node's position is updated.

---

bool update_rotation = true 

- void set_update_rotation(value: bool)
- bool get_update_rotation()

If true, the remote node's rotation is updated.

---

bool update_scale = true 

- void set_update_scale(value: bool)
- bool get_update_scale()

If true, the remote node's scale is updated.

---

bool use_global_coordinates = true 

- void set_use_global_coordinates(value: bool)
- bool get_use_global_coordinates()

If true, global coordinates are used. If false, local coordinates are used.

---

## Method Descriptions

void force_update_cache() 

RemoteTransform2D caches the remote node. It may not notice if the remote node disappears; force_update_cache() forces it to update the cache again.
# RemoteTransform3D

Inherits: Node3D < Node < Object

RemoteTransform3D pushes its own Transform3D to another Node3D derived Node in the scene.

## Description

RemoteTransform3D pushes its own Transform3D to another Node3D derived Node (called the remote node) in the scene.

It can be set to update another Node's position, rotation and/or scale. It can use either global or local coordinates.

## Properties

NodePath | remote_path | NodePath("")
bool | update_position | true
bool | update_rotation | true
bool | update_scale | true
bool | use_global_coordinates | true

## Methods

void | force_update_cache()

---

## Property Descriptions

NodePath remote_path = NodePath("") 

- void set_remote_node(value: NodePath)
- NodePath get_remote_node()

The NodePath to the remote node, relative to the RemoteTransform3D's position in the scene.

---

bool update_position = true 

- void set_update_position(value: bool)
- bool get_update_position()

If true, the remote node's position is updated.

---

bool update_rotation = true 

- void set_update_rotation(value: bool)
- bool get_update_rotation()

If true, the remote node's rotation is updated.

---

bool update_scale = true 

- void set_update_scale(value: bool)
- bool get_update_scale()

If true, the remote node's scale is updated.

---

bool use_global_coordinates = true 

- void set_use_global_coordinates(value: bool)
- bool get_use_global_coordinates()

If true, global coordinates are used. If false, local coordinates are used.

---

## Method Descriptions

void force_update_cache() 

RemoteTransform3D caches the remote node. It may not notice if the remote node disappears; force_update_cache() forces it to update the cache again.
# ResourcePreloader

Inherits: Node < Object

A node used to preload sub-resources inside a scene.

## Description

This node is used to preload sub-resources inside a scene, so when the scene is loaded, all the resources are ready to use and can be retrieved from the preloader. You can add the resources using the ResourcePreloader tab when the node is selected.

GDScript has a simplified @GDScript.preload() built-in method which can be used in most situations, leaving the use of ResourcePreloader for more advanced scenarios.

## Methods

void | add_resource(name: StringName, resource: Resource)
Resource | get_resource(name: StringName) const
PackedStringArray | get_resource_list() const
bool | has_resource(name: StringName) const
void | remove_resource(name: StringName)
void | rename_resource(name: StringName, newname: StringName)

---

## Method Descriptions

void add_resource(name: StringName, resource: Resource) 

Adds a resource to the preloader with the given name. If a resource with the given name already exists, the new resource will be renamed to "name N" where N is an incrementing number starting from 2.

---

Resource get_resource(name: StringName) const 

Returns the resource associated to name.

---

PackedStringArray get_resource_list() const 

Returns the list of resources inside the preloader.

---

bool has_resource(name: StringName) const 

Returns true if the preloader contains a resource associated to name.

---

void remove_resource(name: StringName) 

Removes the resource associated to name from the preloader.

---

void rename_resource(name: StringName, newname: StringName) 

Renames a resource inside the preloader from name to newname.
# RetargetModifier3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

A modifier to transfer parent skeleton poses (or global poses) to child skeletons in model space with different rests.

## Description

Retrieves the pose (or global pose) relative to the parent Skeleton's rest in model space and transfers it to the child Skeleton.

This modifier rewrites the pose of the child skeleton directly in the parent skeleton's update process. This means that it overwrites the mapped bone pose set in the normal process on the target skeleton. If you want to set the target skeleton bone pose after retargeting, you will need to add a SkeletonModifier3D child to the target skeleton and thereby modify the pose.

Note: When the use_global_pose is enabled, even if it is an unmapped bone, it can cause visual problems because the global pose is applied ignoring the parent bone's pose if it has mapped bone children. See also use_global_pose.

## Properties

BitField[TransformFlag] | enable | 7
SkeletonProfile | profile |
bool | use_global_pose | false

## Methods

bool | is_position_enabled() const
bool | is_rotation_enabled() const
bool | is_scale_enabled() const
void | set_position_enabled(enabled: bool)
void | set_rotation_enabled(enabled: bool)
void | set_scale_enabled(enabled: bool)

---

## Enumerations

flags TransformFlag: 

TransformFlag TRANSFORM_FLAG_POSITION = 1

If set, allows to retarget the position.

TransformFlag TRANSFORM_FLAG_ROTATION = 2

If set, allows to retarget the rotation.

TransformFlag TRANSFORM_FLAG_SCALE = 4

If set, allows to retarget the scale.

TransformFlag TRANSFORM_FLAG_ALL = 7

If set, allows to retarget the position/rotation/scale.

---

## Property Descriptions

BitField[TransformFlag] enable = 7 

- void set_enable_flags(value: BitField[TransformFlag])
- BitField[TransformFlag] get_enable_flags()

Flags to control the process of the transform elements individually when use_global_pose is disabled.

---

SkeletonProfile profile 

- void set_profile(value: SkeletonProfile)
- SkeletonProfile get_profile()

SkeletonProfile for retargeting bones with names matching the bone list.

---

bool use_global_pose = false 

- void set_use_global_pose(value: bool)
- bool is_using_global_pose()

If false, in case the target skeleton has fewer bones than the source skeleton, the source bone parent's transform will be ignored.

Instead, it is possible to retarget between models with different body shapes, and position, rotation, and scale can be retargeted separately.

If true, retargeting is performed taking into account global pose.

In case the target skeleton has fewer bones than the source skeleton, the source bone parent's transform is taken into account. However, bone length between skeletons must match exactly, if not, the bones will be forced to expand or shrink.

This is useful for using dummy bone with length 0 to match postures when retargeting between models with different number of bones.

---

## Method Descriptions

bool is_position_enabled() const 

Returns true if enable has TRANSFORM_FLAG_POSITION.

---

bool is_rotation_enabled() const 

Returns true if enable has TRANSFORM_FLAG_ROTATION.

---

bool is_scale_enabled() const 

Returns true if enable has TRANSFORM_FLAG_SCALE.

---

void set_position_enabled(enabled: bool) 

Sets TRANSFORM_FLAG_POSITION into enable.

---

void set_rotation_enabled(enabled: bool) 

Sets TRANSFORM_FLAG_ROTATION into enable.

---

void set_scale_enabled(enabled: bool) 

Sets TRANSFORM_FLAG_SCALE into enable.
# RichTextLabel

Inherits: Control < CanvasItem < Node < Object

A control for displaying text that can contain different font styles, images, and basic formatting.

## Description

A control for displaying text that can contain custom fonts, images, and basic formatting. RichTextLabel manages these as an internal tag stack. It also adapts itself to given width/heights.

Note: newline(), push_paragraph(), "\n", "\r\n", p tag, and alignment tags start a new paragraph. Each paragraph is processed independently, in its own BiDi context. If you want to force line wrapping within paragraph, any other line breaking character can be used, for example, Form Feed (U+000C), Next Line (U+0085), Line Separator (U+2028).

Note: Assignments to text clear the tag stack and reconstruct it from the property's contents. Any edits made to text will erase previous edits made from other manual sources such as append_text() and the push_* / pop() methods.

Note: RichTextLabel doesn't support entangled BBCode tags. For example, instead of using [b]bold[i]bold italic[/b]italic[/i], use [b]bold[i]bold italic[/i][/b][i]italic[/i].

Note: push_*/pop_* functions won't affect BBCode.

Note: While bbcode_enabled is enabled, alignment tags such as [center] will take priority over the horizontal_alignment setting which determines the default text alignment.

## Tutorials

- BBCode in RichTextLabel
- Rich Text Label with BBCode Demo [https://godotengine.org/asset-library/asset/2774]
- Operating System Testing Demo [https://godotengine.org/asset-library/asset/2789]

## Properties

AutowrapMode | autowrap_mode | 3
BitField[LineBreakFlag] | autowrap_trim_flags | 192
bool | bbcode_enabled | false
bool | clip_contents | true (overrides Control)
bool | context_menu_enabled | false
Array | custom_effects | []
bool | deselect_on_focus_loss_enabled | true
bool | drag_and_drop_selection_enabled | true
bool | fit_content | false
FocusMode | focus_mode | 3 (overrides Control)
bool | hint_underlined | true
HorizontalAlignment | horizontal_alignment | 0
BitField[JustificationFlag] | justification_flags | 163
String | language | ""
bool | meta_underlined | true
int | progress_bar_delay | 1000
bool | scroll_active | true
bool | scroll_following | false
bool | scroll_following_visible_characters | false
bool | selection_enabled | false
bool | shortcut_keys_enabled | true
StructuredTextParser | structured_text_bidi_override | 0
Array | structured_text_bidi_override_options | []
int | tab_size | 4
PackedFloat32Array | tab_stops | PackedFloat32Array()
String | text | ""
TextDirection | text_direction | 0
bool | threaded | false
VerticalAlignment | vertical_alignment | 0
int | visible_characters | -1
VisibleCharactersBehavior | visible_characters_behavior | 0
float | visible_ratio | 1.0

## Methods

void | add_hr(width: int = 90, height: int = 2, color: Color = Color(1, 1, 1, 1), alignment: HorizontalAlignment = 1, width_in_percent: bool = true, height_in_percent: bool = false)
void | add_image(image: Texture2D, width: float = 0, height: float = 0, color: Color = Color(1, 1, 1, 1), inline_align: InlineAlignment = 5, region: Rect2 = Rect2(0, 0, 0, 0), key: Variant = null, pad: bool = false, tooltip: String = "", width_unit: ImageUnit = 0, height_unit: ImageUnit = 0, alt_text: String = "")
void | add_text(text: String)
void | append_text(bbcode: String)
void | clear()
void | deselect()
int | get_character_line(character: int)
int | get_character_paragraph(character: int)
int | get_content_height() const
int | get_content_width() const
int | get_line_count() const
int | get_line_height(line: int) const
float | get_line_offset(line: int)
Vector2i | get_line_range(line: int)
int | get_line_width(line: int) const
PopupMenu | get_menu() const
int | get_paragraph_count() const
float | get_paragraph_offset(paragraph: int)
String | get_parsed_text() const
String | get_selected_text() const
int | get_selection_from() const
float | get_selection_line_offset() const
int | get_selection_to() const
int | get_total_character_count() const
VScrollBar | get_v_scroll_bar()
Rect2i | get_visible_content_rect() const
int | get_visible_line_count() const
int | get_visible_paragraph_count() const
void | install_effect(effect: Variant)
bool | invalidate_paragraph(paragraph: int)
bool | is_finished() const
bool | is_menu_visible() const
bool | is_ready() const
void | menu_option(option: int)
void | newline()
void | parse_bbcode(bbcode: String)
Dictionary | parse_expressions_for_values(expressions: PackedStringArray)
void | pop()
void | pop_all()
void | pop_context()
void | push_bgcolor(bgcolor: Color)
void | push_bold()
void | push_bold_italics()
void | push_cell()
void | push_color(color: Color)
void | push_context()
void | push_customfx(effect: RichTextEffect, env: Dictionary)
void | push_dropcap(string: String, font: Font, size: int, dropcap_margins: Rect2 = Rect2(0, 0, 0, 0), color: Color = Color(1, 1, 1, 1), outline_size: int = 0, outline_color: Color = Color(0, 0, 0, 0))
void | push_fgcolor(fgcolor: Color)
void | push_font(font: Font, font_size: int = 0)
void | push_font_size(font_size: int)
void | push_hint(description: String)
void | push_indent(level: int)
void | push_italics()
void | push_language(language: String)
void | push_list(level: int, type: ListType, capitalize: bool, bullet: String = "•")
void | push_meta(data: Variant, underline_mode: MetaUnderline = 1, tooltip: String = "")
void | push_mono()
void | push_normal()
void | push_outline_color(color: Color)
void | push_outline_size(outline_size: int)
void | push_paragraph(alignment: HorizontalAlignment, base_direction: TextDirection = 0, language: String = "", st_parser: StructuredTextParser = 0, justification_flags: BitField[JustificationFlag] = 163, tab_stops: PackedFloat32Array = PackedFloat32Array())
void | push_strikethrough(color: Color = Color(0, 0, 0, 0))
void | push_table(columns: int, inline_align: InlineAlignment = 0, align_to_row: int = -1, name: String = "")
void | push_underline(color: Color = Color(0, 0, 0, 0))
void | reload_effects()
bool | remove_paragraph(paragraph: int, no_invalidate: bool = false)
void | scroll_to_line(line: int)
void | scroll_to_paragraph(paragraph: int)
void | scroll_to_selection()
void | select_all()
void | set_cell_border_color(color: Color)
void | set_cell_padding(padding: Rect2)
void | set_cell_row_background_color(odd_row_bg: Color, even_row_bg: Color)
void | set_cell_size_override(min_size: Vector2, max_size: Vector2)
void | set_table_column_expand(column: int, expand: bool, ratio: int = 1, shrink: bool = true)
void | set_table_column_name(column: int, name: String)
void | update_image(key: Variant, mask: BitField[ImageUpdateMask], image: Texture2D, width: float = 0, height: float = 0, color: Color = Color(1, 1, 1, 1), inline_align: InlineAlignment = 5, region: Rect2 = Rect2(0, 0, 0, 0), pad: bool = false, tooltip: String = "", width_unit: ImageUnit = 0, height_unit: ImageUnit = 0)

## Theme Properties

Color | default_color | Color(1, 1, 1, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_selected_color | Color(0, 0, 0, 0)
Color | font_shadow_color | Color(0, 0, 0, 0)
Color | selection_color | Color(0.1, 0.1, 1, 0.8)
Color | table_border | Color(0, 0, 0, 0)
Color | table_even_row_bg | Color(0, 0, 0, 0)
Color | table_odd_row_bg | Color(0, 0, 0, 0)
int | line_separation | 0
int | outline_size | 0
int | paragraph_separation | 0
int | shadow_offset_x | 1
int | shadow_offset_y | 1
int | shadow_outline_size | 1
int | strikethrough_alpha | 50
int | table_h_separation | 3
int | table_v_separation | 3
int | text_highlight_h_padding | 3
int | text_highlight_v_padding | 3
int | underline_alpha | 50
Font | bold_font |
Font | bold_italics_font |
Font | italics_font |
Font | mono_font |
Font | normal_font |
int | bold_font_size |
int | bold_italics_font_size |
int | italics_font_size |
int | mono_font_size |
int | normal_font_size |
Texture2D | horizontal_rule |
StyleBox | focus |
StyleBox | normal |

---

## Signals

finished() 

Triggered when the document is fully loaded.

Note: This can happen before the text is processed for drawing. Scrolling values may not be valid until the document is drawn for the first time after this signal.

---

meta_clicked(meta: Variant) 

Triggered when the user clicks on content between meta (URL) tags. If the meta is defined in BBCode, e.g. Text, then the parameter for this signal will always be a String type. If a particular type or an object is desired, the push_meta() method must be used to manually insert the data into the tag stack. Alternatively, you can convert the String input to the desired type based on its contents (such as calling JSON.parse() on it).

For example, the following method can be connected to meta_clicked to open clicked URLs using the user's default web browser:

```
# This assumes RichTextLabel's `meta_clicked` signal was connected to
# the function below using the signal connection dialog.
func _richtextlabel_on_meta_clicked(meta):
    # `meta` is of Variant type, so convert it to a String to avoid script errors at run-time.
    OS.shell_open(str(meta))
```

---

meta_hover_ended(meta: Variant) 

Triggers when the mouse exits a meta tag.

---

meta_hover_started(meta: Variant) 

Triggers when the mouse enters a meta tag.

---

## Enumerations

enum ListType
ListType LIST_NUMBERS = 0

Each list item has a number marker.

ListType LIST_LETTERS = 1

Each list item has a letter marker.

ListType LIST_ROMAN = 2

Each list item has a roman number marker.

ListType LIST_DOTS = 3

Each list item has a filled circle marker.

---

enum MenuItems
MenuItems MENU_COPY = 0

Copies the selected text.

MenuItems MENU_SELECT_ALL = 1

Selects the whole RichTextLabel text.

MenuItems MENU_MAX = 2

Represents the size of the MenuItems enum.

---

enum MetaUnderline
MetaUnderline META_UNDERLINE_NEVER = 0

Meta tag does not display an underline, even if meta_underlined is true.

MetaUnderline META_UNDERLINE_ALWAYS = 1

If meta_underlined is true, meta tag always display an underline.

MetaUnderline META_UNDERLINE_ON_HOVER = 2

If meta_underlined is true, meta tag display an underline when the mouse cursor is over it.

---

flags ImageUpdateMask: 

ImageUpdateMask UPDATE_TEXTURE = 1

If this bit is set, update_image() changes image texture.

ImageUpdateMask UPDATE_SIZE = 2

If this bit is set, update_image() changes image size.

ImageUpdateMask UPDATE_COLOR = 4

If this bit is set, update_image() changes image color.

ImageUpdateMask UPDATE_ALIGNMENT = 8

If this bit is set, update_image() changes image inline alignment.

ImageUpdateMask UPDATE_REGION = 16

If this bit is set, update_image() changes image texture region.

ImageUpdateMask UPDATE_PAD = 32

If this bit is set, update_image() changes image padding.

ImageUpdateMask UPDATE_TOOLTIP = 64

If this bit is set, update_image() changes image tooltip.

ImageUpdateMask UPDATE_WIDTH_UNIT = 128

If this bit is set, update_image() changes the units used to calculate image size.

---

enum ImageUnit
ImageUnit IMAGE_UNIT_PIXEL = 0

Images drawn with this unit will be in pixels.

ImageUnit IMAGE_UNIT_PERCENT = 1

Images drawn with this unit will be in percentages of the control width.

ImageUnit IMAGE_UNIT_EM = 2

Images drawn with this unit will be in percentages of the surrounding font size.

---

## Property Descriptions

AutowrapMode autowrap_mode = 3 

- void set_autowrap_mode(value: AutowrapMode)
- AutowrapMode get_autowrap_mode()

If set to something other than TextServer.AUTOWRAP_OFF, the text gets wrapped inside the node's bounding rectangle.

Note: RichTextLabels with autowrapping and fit_content enabled must have a custom maximum width configured to work correctly, either through the RichTextLabel's own Control.custom_maximum_size or as a result of a propagated maximum size from a parent Control with Control.propagate_maximum_size enabled.

---

BitField[LineBreakFlag] autowrap_trim_flags = 192 

- void set_autowrap_trim_flags(value: BitField[LineBreakFlag])
- BitField[LineBreakFlag] get_autowrap_trim_flags()

Autowrap space trimming flags. See TextServer.BREAK_TRIM_START_EDGE_SPACES and TextServer.BREAK_TRIM_END_EDGE_SPACES for more info.

---

bool bbcode_enabled = false 

- void set_use_bbcode(value: bool)
- bool is_using_bbcode()

If true, the label uses BBCode formatting.

Note: This only affects the contents of text, not the tag stack.

---

bool context_menu_enabled = false 

- void set_context_menu_enabled(value: bool)
- bool is_context_menu_enabled()

If true, a right-click displays the context menu.

---

Array custom_effects = [] 

- void set_effects(value: Array)
- Array get_effects()

The currently installed custom effects. This is an array of RichTextEffects.

To add a custom effect, it's more convenient to use install_effect().

---

bool deselect_on_focus_loss_enabled = true 

- void set_deselect_on_focus_loss_enabled(value: bool)
- bool is_deselect_on_focus_loss_enabled()

If true, the selected text will be deselected when focus is lost.

---

bool drag_and_drop_selection_enabled = true 

- void set_drag_and_drop_selection_enabled(value: bool)
- bool is_drag_and_drop_selection_enabled()

If true, allow drag and drop of selected text.

---

bool fit_content = false 

- void set_fit_content(value: bool)
- bool is_fit_content_enabled()

If true, the label's minimum size will be automatically updated to fit its content, matching the behavior of Label.

Note: RichTextLabels with autowrapping and fit_content enabled must have a custom maximum width configured to work correctly, either through the RichTextLabel's own Control.custom_maximum_size or as a result of a propagated maximum size from a parent Control with Control.propagate_maximum_size enabled.

---

bool hint_underlined = true 

- void set_hint_underline(value: bool)
- bool is_hint_underlined()

If true, the label underlines hint tags such as [hint=description]{text}[/hint].

---

HorizontalAlignment horizontal_alignment = 0 

- void set_horizontal_alignment(value: HorizontalAlignment)
- HorizontalAlignment get_horizontal_alignment()

Controls the text's horizontal alignment. Supports left, center, right, and fill (also known as justify).

---

BitField[JustificationFlag] justification_flags = 163 

- void set_justification_flags(value: BitField[JustificationFlag])
- BitField[JustificationFlag] get_justification_flags()

Line fill alignment rules.

---

String language = "" 

- void set_language(value: String)
- String get_language()

Language code used for line-breaking and text shaping algorithms. If left empty, the current locale is used instead.

---

bool meta_underlined = true 

- void set_meta_underline(value: bool)
- bool is_meta_underlined()

If true, the label underlines meta tags such as {text}. These tags can call a function when clicked if meta_clicked is connected to a function.

---

int progress_bar_delay = 1000 

- void set_progress_bar_delay(value: int)
- int get_progress_bar_delay()

The delay after which the loading progress bar is displayed, in milliseconds. Set to -1 to disable progress bar entirely.

Note: Progress bar is displayed only if threaded is enabled.

---

bool scroll_active = true 

- void set_scroll_active(value: bool)
- bool is_scroll_active()

If true, the scrollbar is visible. Setting this to false does not block scrolling completely. See scroll_to_line().

---

bool scroll_following = false 

- void set_scroll_follow(value: bool)
- bool is_scroll_following()

If true, the window scrolls down to display new content automatically.

---

bool scroll_following_visible_characters = false 

- void set_scroll_follow_visible_characters(value: bool)
- bool is_scroll_following_visible_characters()

If true, the window scrolls to display the last visible line when visible_characters or visible_ratio is changed.

---

bool selection_enabled = false 

- void set_selection_enabled(value: bool)
- bool is_selection_enabled()

If true, the label allows text selection.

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

int tab_size = 4 

- void set_tab_size(value: int)
- int get_tab_size()

The number of spaces associated with a single tab length. Does not affect \t in text tags, only indent tags.

---

PackedFloat32Array tab_stops = PackedFloat32Array() 

- void set_tab_stops(value: PackedFloat32Array)
- PackedFloat32Array get_tab_stops()

Aligns text to the given tab-stops.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat32Array for more details.

---

String text = "" 

- void set_text(value: String)
- String get_text()

The label's text in BBCode format. Is not representative of manual modifications to the internal tag stack. Erases changes made by other methods when edited.

Note: If bbcode_enabled is true, it is unadvised to use the += operator with text (e.g. text += "some string") as it replaces the whole text and can cause slowdowns. It will also erase all BBCode that was added to stack using push_* methods. Use append_text() for adding text instead, unless you absolutely need to close a tag that was opened in an earlier method call.

---

TextDirection text_direction = 0 

- void set_text_direction(value: TextDirection)
- TextDirection get_text_direction()

Base text writing direction.

---

bool threaded = false 

- void set_threaded(value: bool)
- bool is_threaded()

If true, text processing is done in a background thread.

---

VerticalAlignment vertical_alignment = 0 

- void set_vertical_alignment(value: VerticalAlignment)
- VerticalAlignment get_vertical_alignment()

Controls the text's vertical alignment. Supports top, center, bottom, and fill.

---

int visible_characters = -1 

- void set_visible_characters(value: int)
- int get_visible_characters()

The number of characters to display. If set to -1, all characters are displayed. This can be useful when animating the text appearing in a dialog box.

Note: Setting this property updates visible_ratio accordingly.

Note: Characters are counted as Unicode codepoints. A single visible grapheme may contain multiple codepoints (e.g. certain emoji use three codepoints). A single codepoint may contain two UTF-16 characters, which are used in C# strings.

---

VisibleCharactersBehavior visible_characters_behavior = 0 

- void set_visible_characters_behavior(value: VisibleCharactersBehavior)
- VisibleCharactersBehavior get_visible_characters_behavior()

The clipping behavior when visible_characters or visible_ratio is set.

---

float visible_ratio = 1.0 

- void set_visible_ratio(value: float)
- float get_visible_ratio()

The fraction of characters to display, relative to the total number of characters (see get_total_character_count()). If set to 1.0, all characters are displayed. If set to 0.5, only half of the characters will be displayed. This can be useful when animating the text appearing in a dialog box.

Note: Setting this property updates visible_characters accordingly.

---

## Method Descriptions

void add_hr(width: int = 90, height: int = 2, color: Color = Color(1, 1, 1, 1), alignment: HorizontalAlignment = 1, width_in_percent: bool = true, height_in_percent: bool = false) 

Adds a horizontal rule that can be used to separate content.

If width_in_percent is set, width values are percentages of the control width instead of pixels.

If height_in_percent is set, height values are percentages of the control width instead of pixels.

---

void add_image(image: Texture2D, width: float = 0, height: float = 0, color: Color = Color(1, 1, 1, 1), inline_align: InlineAlignment = 5, region: Rect2 = Rect2(0, 0, 0, 0), key: Variant = null, pad: bool = false, tooltip: String = "", width_unit: ImageUnit = 0, height_unit: ImageUnit = 0, alt_text: String = "") 

Adds an image's opening and closing tags to the tag stack, optionally providing a width and height to resize the image, a color to tint the image and a region to only use parts of the image.

If width or height is set to 0, the image size will be adjusted in order to keep the original aspect ratio.

If width and height are not set, but region is, the region's rect will be used.

key is an optional identifier, that can be used to modify the image via update_image().

If pad is set, and the image is smaller than the size specified by width and height, the image padding is added to match the size instead of upscaling.

Parameters width_unit and height_unit determine the units used to calculate the image width and height, respectively.

alt_text is used as the image description for assistive apps.

---

void add_text(text: String) 

Adds raw non-BBCode-parsed text to the tag stack.

---

void append_text(bbcode: String) 

Parses bbcode and adds tags to the tag stack as needed.

Note: Using this method, you can't close a tag that was opened in a previous append_text() call. This is done to improve performance, especially when updating large RichTextLabels since rebuilding the whole BBCode every time would be slower. If you absolutely need to close a tag in a future method call, append the text instead of using append_text().

---

void clear() 

Clears the tag stack, causing the label to display nothing.

Note: This method does not affect text, and its contents will show again if the label is redrawn. However, setting text to an empty String also clears the stack.

---

void deselect() 

Clears the current selection.

---

int get_character_line(character: int) 

Returns the line number of the character position provided. Line and character numbers are both zero-indexed.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

int get_character_paragraph(character: int) 

Returns the paragraph number of the character position provided. Paragraph and character numbers are both zero-indexed.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

int get_content_height() const 

Returns the height of the content.

Note: This method always returns the full content size, and is not affected by visible_ratio and visible_characters. To get the visible content size, use get_visible_content_rect().

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

int get_content_width() const 

Returns the width of the content.

Note: This method always returns the full content size, and is not affected by visible_ratio and visible_characters. To get the visible content size, use get_visible_content_rect().

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

int get_line_count() const 

Returns the total number of lines in the text. Wrapped text is counted as multiple lines.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

int get_line_height(line: int) const 

Returns the height of the line found at the provided index.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether the document is fully loaded.

---

float get_line_offset(line: int) 

Returns the vertical offset of the line found at the provided index.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

Vector2i get_line_range(line: int) 

Returns the indexes of the first and last visible characters for the given line, as a Vector2i.

Note: If visible_characters_behavior is set to TextServer.VC_CHARS_BEFORE_SHAPING only visible wrapped lines are counted.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

int get_line_width(line: int) const 

Returns the width of the line found at the provided index.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether the document is fully loaded.

---

PopupMenu get_menu() const 

Returns the PopupMenu of this RichTextLabel. By default, this menu is displayed when right-clicking on the RichTextLabel.

You can add custom menu items or remove standard ones. Make sure your IDs don't conflict with the standard ones (see MenuItems). For example:

```
func _ready():
    var menu = get_menu()
    # Remove "Select All" item.
    menu.remove_item(MENU_SELECT_ALL)
    # Add custom items.
    menu.add_separator()
    menu.add_item("Duplicate Text", MENU_MAX + 1)
    # Connect callback.
    menu.id_pressed.connect(_on_item_pressed)
func _on_item_pressed(id):
    if id == MENU_MAX + 1:
        add_text("\n" + get_parsed_text())
```

```
public override void _Ready()
{
    var menu = GetMenu();
    // Remove "Select All" item.
    menu.RemoveItem(RichTextLabel.MenuItems.SelectAll);
    // Add custom items.
    menu.AddSeparator();
    menu.AddItem("Duplicate Text", RichTextLabel.MenuItems.Max + 1);
    // Add event handler.
    menu.IdPressed += OnItemPressed;
}
public void OnItemPressed(int id)
{
    if (id == TextEdit.MenuItems.Max + 1)
    {
        AddText("\n" + GetParsedText());
    }
}
```

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their Window.visible property.

---

int get_paragraph_count() const 

Returns the total number of paragraphs (newlines or p tags in the tag stack's text tags). Considers wrapped text as one paragraph.

---

float get_paragraph_offset(paragraph: int) 

Returns the vertical offset of the paragraph found at the provided index.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

String get_parsed_text() const 

Returns the text without BBCode mark-up.

---

String get_selected_text() const 

Returns the current selection text. Does not include BBCodes.

---

int get_selection_from() const 

Returns the current selection first character index if a selection is active, -1 otherwise. Does not include BBCodes.

---

float get_selection_line_offset() const 

Returns the current selection vertical line offset if a selection is active, -1.0 otherwise.

---

int get_selection_to() const 

Returns the current selection last character index if a selection is active, -1 otherwise. Does not include BBCodes.

---

int get_total_character_count() const 

Returns the total number of characters from text tags. Does not include BBCodes.

---

VScrollBar get_v_scroll_bar() 

Returns the vertical scrollbar.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their CanvasItem.visible property.

---

Rect2i get_visible_content_rect() const 

Returns the bounding rectangle of the visible content.

Note: This method returns a correct value only after the label has been drawn.

```
extends RichTextLabel
@export var background_panel: Panel
func _ready():
    await draw
    background_panel.position = get_visible_content_rect().position
    background_panel.size = get_visible_content_rect().size
```

```
public partial class TestLabel : RichTextLabel
{
    [Export]
    public Panel BackgroundPanel { get; set; }
    public override async void _Ready()
    {
        await ToSignal(this, Control.SignalName.Draw);
        BackgroundGPanel.Position = GetVisibleContentRect().Position;
        BackgroundPanel.Size = GetVisibleContentRect().Size;
    }
}
```

---

int get_visible_line_count() const 

Returns the number of visible lines.

Note: This method returns a correct value only after the label has been drawn.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

int get_visible_paragraph_count() const 

Returns the number of visible paragraphs. A paragraph is considered visible if at least one of its lines is visible.

Note: This method returns a correct value only after the label has been drawn.

Note: If threaded is enabled, this method returns a value for the loaded part of the document. Use is_finished() or finished to determine whether document is fully loaded.

---

void install_effect(effect: Variant) 

Installs a custom effect. This can also be done in the Inspector through the custom_effects property. effect should be a valid RichTextEffect.

Example: With the following script extending from RichTextEffect:

```gdscript
# effect.gd
class_name MyCustomEffect
extends RichTextEffect
var bbcode = "my_custom_effect"
# ...
```

The above effect can be installed in RichTextLabel from a script:

```gdscript
# rich_text_label.gd
extends RichTextLabel
func _ready():
    install_effect(MyCustomEffect.new())
    # Alternatively, if not using `class_name` in the script that extends RichTextEffect:
    install_effect(preload("res://effect.gd").new())
```

---

bool invalidate_paragraph(paragraph: int) 

Invalidates paragraph and all subsequent paragraphs cache.

---

bool is_finished() const 

If threaded is enabled, returns true if the background thread has finished text processing, otherwise always return true.

---

bool is_menu_visible() const 

Returns whether the menu is visible. Use this instead of get_menu().visible to improve performance (so the creation of the menu is avoided).

---

bool is_ready() const 

Deprecated: Use is_finished() instead.

If threaded is enabled, returns true if the background thread has finished text processing, otherwise always return true.

---

void menu_option(option: int) 

Executes a given action as defined in the MenuItems enum.

---

void newline() 

Adds a newline tag to the tag stack.

---

void parse_bbcode(bbcode: String) 

The assignment version of append_text(). Clears the tag stack and inserts the new content.

---

Dictionary parse_expressions_for_values(expressions: PackedStringArray) 

Parses BBCode parameter expressions into a dictionary.

---

void pop() 

Terminates the current tag. Use after push_* methods to close BBCodes manually. Does not need to follow add_* methods.

---

void pop_all() 

Terminates all tags opened by push_* methods.

---

void pop_context() 

Terminates tags opened after the last push_context() call (including context marker), or all tags if there's no context marker on the stack.

---

void push_bgcolor(bgcolor: Color) 

Adds a [bgcolor] tag to the tag stack.

Note: The background color has padding applied by default, which is controlled using text_highlight_h_padding and text_highlight_v_padding. This can lead to overlapping highlights if background colors are placed on neighboring lines/columns, so consider setting those theme items to 0 if you want to avoid this.

---

void push_bold() 

Adds a [font] tag with a bold font to the tag stack. This is the same as adding a [b] tag if not currently in a [i] tag.

---

void push_bold_italics() 

Adds a [font] tag with a bold italics font to the tag stack.

---

void push_cell() 

Adds a [cell] tag to the tag stack. Must be inside a [table] tag. See push_table() for details. Use set_table_column_expand() to set column expansion ratio, set_cell_border_color() to set cell border, set_cell_row_background_color() to set cell background, set_cell_size_override() to override cell size, and set_cell_padding() to set padding.

---

void push_color(color: Color) 

Adds a [color] tag to the tag stack.

---

void push_context() 

Adds a context marker to the tag stack. See pop_context().

---

void push_customfx(effect: RichTextEffect, env: Dictionary) 

Adds a custom effect tag to the tag stack. The effect does not need to be in custom_effects. The environment is directly passed to the effect.

---

void push_dropcap(string: String, font: Font, size: int, dropcap_margins: Rect2 = Rect2(0, 0, 0, 0), color: Color = Color(1, 1, 1, 1), outline_size: int = 0, outline_color: Color = Color(0, 0, 0, 0)) 

Adds a [dropcap] tag to the tag stack. Drop cap (dropped capital) is a decorative element at the beginning of a paragraph that is larger than the rest of the text.

---

void push_fgcolor(fgcolor: Color) 

Adds a [fgcolor] tag to the tag stack.

Note: The foreground color has padding applied by default, which is controlled using text_highlight_h_padding and text_highlight_v_padding. This can lead to overlapping highlights if foreground colors are placed on neighboring lines/columns, so consider setting those theme items to 0 if you want to avoid this.

---

void push_font(font: Font, font_size: int = 0) 

Adds a [font] tag to the tag stack. Overrides default fonts for its duration.

Passing 0 to font_size will use the existing default font size.

---

void push_font_size(font_size: int) 

Adds a [font_size] tag to the tag stack. Overrides default font size for its duration.

---

void push_hint(description: String) 

Adds a [hint] tag to the tag stack. Same as BBCode [hint=something]{text}[/hint].

---

void push_indent(level: int) 

Adds an [indent] tag to the tag stack. Multiplies level by current tab_size to determine new margin length.

---

void push_italics() 

Adds a [font] tag with an italics font to the tag stack. This is the same as adding an [i] tag if not currently in a [b] tag.

---

void push_language(language: String) 

Adds language code used for text shaping algorithm and Open-Type font features.

---

void push_list(level: int, type: ListType, capitalize: bool, bullet: String = "•") 

Adds [ol] or [ul] tag to the tag stack. Multiplies level by current tab_size to determine new margin length.

---

void push_meta(data: Variant, underline_mode: MetaUnderline = 1, tooltip: String = "") 

Adds a meta tag to the tag stack. Similar to the BBCode {text}, but supports non-String metadata types.

If meta_underlined is true, meta tags display an underline. This behavior can be customized with underline_mode.

Note: Meta tags do nothing by default when clicked. To assign behavior when clicked, connect meta_clicked to a function that is called when the meta tag is clicked.

---

void push_mono() 

Adds a [font] tag with a monospace font to the tag stack.

---

void push_normal() 

Adds a [font] tag with a normal font to the tag stack.

---

void push_outline_color(color: Color) 

Adds a [outline_color] tag to the tag stack. Adds text outline for its duration.

---

void push_outline_size(outline_size: int) 

Adds a [outline_size] tag to the tag stack. Overrides default text outline size for its duration.

---

void push_paragraph(alignment: HorizontalAlignment, base_direction: TextDirection = 0, language: String = "", st_parser: StructuredTextParser = 0, justification_flags: BitField[JustificationFlag] = 163, tab_stops: PackedFloat32Array = PackedFloat32Array()) 

Adds a [p] tag to the tag stack.

---

void push_strikethrough(color: Color = Color(0, 0, 0, 0)) 

Adds a [s] tag to the tag stack. If color's alpha value is 0.0, the current font's color with its alpha multiplied by strikethrough_alpha is used.

---

void push_table(columns: int, inline_align: InlineAlignment = 0, align_to_row: int = -1, name: String = "") 

Adds a [table=columns,inline_align] tag to the tag stack. Use set_table_column_expand() to set column expansion ratio. Use push_cell() to add cells. name is used as the table name for assistive apps.

---

void push_underline(color: Color = Color(0, 0, 0, 0)) 

Adds a [u] tag to the tag stack. If color's alpha value is 0.0, the current font's color with its alpha multiplied by underline_alpha is used.

---

void reload_effects() 

Reloads custom effects. Useful when custom_effects is modified manually.

---

bool remove_paragraph(paragraph: int, no_invalidate: bool = false) 

Removes a paragraph of content from the label. Returns true if the paragraph exists.

The paragraph argument is the index of the paragraph to remove, it can take values in the interval [0, get_paragraph_count() - 1].

If no_invalidate is set to true, cache for the subsequent paragraphs is not invalidated. Use it for faster updates if deleted paragraph is fully self-contained (have no unclosed tags), or this call is part of the complex edit operation and invalidate_paragraph() will be called at the end of operation.

---

void scroll_to_line(line: int) 

Scrolls the window's top line to match line.

---

void scroll_to_paragraph(paragraph: int) 

Scrolls the window's top line to match first line of the paragraph.

---

void scroll_to_selection() 

Scrolls to the beginning of the current selection.

---

void select_all() 

Select all the text.

If selection_enabled is false, no selection will occur.

---

void set_cell_border_color(color: Color) 

Sets color of a table cell border.

---

void set_cell_padding(padding: Rect2) 

Sets inner padding of a table cell.

---

void set_cell_row_background_color(odd_row_bg: Color, even_row_bg: Color) 

Sets color of a table cell. Separate colors for alternating rows can be specified.

---

void set_cell_size_override(min_size: Vector2, max_size: Vector2) 

Sets minimum and maximum size overrides for a table cell.

---

void set_table_column_expand(column: int, expand: bool, ratio: int = 1, shrink: bool = true) 

Edits the selected column's expansion options. If expand is true, the column expands in proportion to its expansion ratio versus the other columns' ratios.

For example, 2 columns with ratios 3 and 4 plus 70 pixels in available width would expand 30 and 40 pixels, respectively.

If expand is false, the column will not contribute to the total ratio.

---

void set_table_column_name(column: int, name: String) 

Sets table column name for assistive apps.

---

void update_image(key: Variant, mask: BitField[ImageUpdateMask], image: Texture2D, width: float = 0, height: float = 0, color: Color = Color(1, 1, 1, 1), inline_align: InlineAlignment = 5, region: Rect2 = Rect2(0, 0, 0, 0), pad: bool = false, tooltip: String = "", width_unit: ImageUnit = 0, height_unit: ImageUnit = 0) 

Updates the existing images with the key key. Only properties specified by mask bits are updated. See add_image().

---

## Theme Property Descriptions

Color default_color = Color(1, 1, 1, 1) 

The default text color.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The default tint of text outline.

---

Color font_selected_color = Color(0, 0, 0, 0) 

The color of selected text, used when selection_enabled is true. If equal to Color(0, 0, 0, 0), it will be ignored.

---

Color font_shadow_color = Color(0, 0, 0, 0) 

The color of the font's shadow.

---

Color selection_color = Color(0.1, 0.1, 1, 0.8) 

The color of the selection box.

---

Color table_border = Color(0, 0, 0, 0) 

The default cell border color.

---

Color table_even_row_bg = Color(0, 0, 0, 0) 

The default background color for even rows.

---

Color table_odd_row_bg = Color(0, 0, 0, 0) 

The default background color for odd rows.

---

int line_separation = 0 

Additional vertical spacing between lines (in pixels), spacing is added to line descent. This value can be negative.

---

int outline_size = 0 

The size of the text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int paragraph_separation = 0 

Additional vertical spacing between paragraphs (in pixels). Spacing is added after the last line. This value can be negative.

---

int shadow_offset_x = 1 

The horizontal offset of the font's shadow.

---

int shadow_offset_y = 1 

The vertical offset of the font's shadow.

---

int shadow_outline_size = 1 

The size of the shadow outline.

---

int strikethrough_alpha = 50 

The default strikethrough color transparency (percent). For strikethroughs with a custom color, this theme item is only used if the custom color's alpha is 0.0 (fully transparent).

---

int table_h_separation = 3 

The horizontal separation of elements in a table.

---

int table_v_separation = 3 

The vertical separation of elements in a table.

---

int text_highlight_h_padding = 3 

The horizontal padding around boxes drawn by the [fgcolor] and [bgcolor] tags. This does not affect the appearance of text selection. To avoid any risk of neighboring highlights overlapping each other, set this to 0 to disable padding.

---

int text_highlight_v_padding = 3 

The vertical padding around boxes drawn by the [fgcolor] and [bgcolor] tags. This does not affect the appearance of text selection. To avoid any risk of neighboring highlights overlapping each other, set this to 0 to disable padding.

---

int underline_alpha = 50 

The default underline color transparency (percent). For underlines with a custom color, this theme item is only used if the custom color's alpha is 0.0 (fully transparent).

---

Font bold_font 

The font used for bold text.

---

Font bold_italics_font 

The font used for bold italics text.

---

Font italics_font 

The font used for italics text.

---

Font mono_font 

The font used for monospace text.

---

Font normal_font 

The default text font.

---

int bold_font_size 

The font size used for bold text.

---

int bold_italics_font_size 

The font size used for bold italics text.

---

int italics_font_size 

The font size used for italics text.

---

int mono_font_size 

The font size used for monospace text.

---

int normal_font_size 

The default text font size.

---

Texture2D horizontal_rule 

The horizontal rule texture.

---

StyleBox focus 

The background used when the RichTextLabel is focused. The focus StyleBox is displayed over the base StyleBox, so a partially transparent StyleBox should be used to ensure the base StyleBox remains visible. A StyleBox that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a StyleBoxEmpty resource. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.

---

StyleBox normal 

The normal background for the RichTextLabel.
# RigidBody2D

Inherits: PhysicsBody2D < CollisionObject2D < Node2D < CanvasItem < Node < Object

Inherited By: PhysicalBone2D

A 2D physics body that is moved by a physics simulation.

## Description

RigidBody2D implements full 2D physics. It cannot be controlled directly, instead, you must apply forces to it (gravity, impulses, etc.), and the physics simulation will calculate the resulting movement, rotation, react to collisions, and affect other physics bodies in its path.

The body's behavior can be adjusted via lock_rotation, freeze, and freeze_mode. By changing various properties of the object, such as mass, you can control how the physics simulation acts on it.

A rigid body will always maintain its shape and size, even when forces are applied to it. It is useful for objects that can be interacted with in an environment, such as a tree that can be knocked over or a stack of crates that can be pushed around.

If you need to directly affect the body, prefer _integrate_forces() as it allows you to directly access the physics state.

If you need to override the default physics behavior, you can write a custom force integration function. See custom_integrator.

Note: Changing the 2D transform or linear_velocity of a RigidBody2D very often may lead to some unpredictable behaviors. This also happens when a RigidBody2D is the descendant of a constantly moving node, like another RigidBody2D, as that will cause its global transform to be set whenever its ancestor moves.

## Tutorials

- Physics introduction
- Troubleshooting physics issues
- 2D Physics Platformer Demo [https://godotengine.org/asset-library/asset/2725]
- Instancing Demo [https://godotengine.org/asset-library/asset/2716]

## Properties

float | angular_damp | 0.0
DampMode | angular_damp_mode | 0
float | angular_velocity | 0.0
bool | can_sleep | true
Vector2 | center_of_mass | Vector2(0, 0)
CenterOfMassMode | center_of_mass_mode | 0
Vector2 | constant_force | Vector2(0, 0)
float | constant_torque | 0.0
bool | contact_monitor | false
CCDMode | continuous_cd | 0
bool | custom_integrator | false
bool | freeze | false
FreezeMode | freeze_mode | 0
float | gravity_scale | 1.0
float | inertia | 0.0
float | linear_damp | 0.0
DampMode | linear_damp_mode | 0
Vector2 | linear_velocity | Vector2(0, 0)
bool | lock_rotation | false
float | mass | 1.0
int | max_contacts_reported | 0
PhysicsMaterial | physics_material_override |
bool | sleeping | false

## Methods

void | _integrate_forces(state: PhysicsDirectBodyState2D) virtual
void | add_constant_central_force(force: Vector2)
void | add_constant_force(force: Vector2, position: Vector2 = Vector2(0, 0))
void | add_constant_torque(torque: float)
void | apply_central_force(force: Vector2)
void | apply_central_impulse(impulse: Vector2 = Vector2(0, 0))
void | apply_force(force: Vector2, position: Vector2 = Vector2(0, 0))
void | apply_impulse(impulse: Vector2, position: Vector2 = Vector2(0, 0))
void | apply_torque(torque: float)
void | apply_torque_impulse(torque: float)
Array[Node2D] | get_colliding_bodies() const
int | get_contact_count() const
void | set_axis_velocity(axis_velocity: Vector2)

---

## Signals

body_entered(body: Node) 

Emitted when a collision with another PhysicsBody2D or TileMap occurs. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. TileMaps are detected if the TileSet has Collision Shape2Ds.

body the Node, if it exists in the tree, of the other PhysicsBody2D or TileMap.

---

body_exited(body: Node) 

Emitted when the collision with another PhysicsBody2D or TileMap ends. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. TileMaps are detected if the TileSet has Collision Shape2Ds.

body the Node, if it exists in the tree, of the other PhysicsBody2D or TileMap.

---

body_shape_entered(body_rid: RID, body: Node, body_shape_index: int, local_shape_index: int) 

Emitted when one of this RigidBody2D's Shape2Ds collides with another PhysicsBody2D or TileMap's Shape2Ds. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. TileMaps are detected if the TileSet has Collision Shape2Ds.

body_rid the RID of the other PhysicsBody2D or TileSet's CollisionObject2D used by the PhysicsServer2D.

body the Node, if it exists in the tree, of the other PhysicsBody2D or TileMap.

body_shape_index the index of the Shape2D of the other PhysicsBody2D or TileMap used by the PhysicsServer2D. Get the CollisionShape2D node with body.shape_owner_get_owner(body.shape_find_owner(body_shape_index)).

local_shape_index the index of the Shape2D of this RigidBody2D used by the PhysicsServer2D. Get the CollisionShape2D node with self.shape_owner_get_owner(self.shape_find_owner(local_shape_index)).

---

body_shape_exited(body_rid: RID, body: Node, body_shape_index: int, local_shape_index: int) 

Emitted when the collision between one of this RigidBody2D's Shape2Ds and another PhysicsBody2D or TileMap's Shape2Ds ends. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. TileMaps are detected if the TileSet has Collision Shape2Ds.

body_rid the RID of the other PhysicsBody2D or TileSet's CollisionObject2D used by the PhysicsServer2D.

body the Node, if it exists in the tree, of the other PhysicsBody2D or TileMap.

body_shape_index the index of the Shape2D of the other PhysicsBody2D or TileMap used by the PhysicsServer2D. Get the CollisionShape2D node with body.shape_owner_get_owner(body.shape_find_owner(body_shape_index)).

local_shape_index the index of the Shape2D of this RigidBody2D used by the PhysicsServer2D. Get the CollisionShape2D node with self.shape_owner_get_owner(self.shape_find_owner(local_shape_index)).

---

sleeping_state_changed() 

Emitted when the physics engine changes the body's sleeping state.

Note: Changing the value sleeping will not trigger this signal. It is only emitted if the sleeping state is changed by the physics engine or emit_signal("sleeping_state_changed") is used.

---

## Enumerations

enum FreezeMode
FreezeMode FREEZE_MODE_STATIC = 0

Static body freeze mode (default). The body is not affected by gravity and forces. It can be only moved by user code and doesn't collide with other bodies along its path.

FreezeMode FREEZE_MODE_KINEMATIC = 1

Kinematic body freeze mode. Similar to FREEZE_MODE_STATIC, but collides with other bodies along its path when moved. Useful for a frozen body that needs to be animated.

---

enum CenterOfMassMode
CenterOfMassMode CENTER_OF_MASS_MODE_AUTO = 0

In this mode, the body's center of mass is calculated automatically based on its shapes. This assumes that the shapes' origins are also their center of mass.

CenterOfMassMode CENTER_OF_MASS_MODE_CUSTOM = 1

In this mode, the body's center of mass is set through center_of_mass. Defaults to the body's origin position.

---

enum DampMode
DampMode DAMP_MODE_COMBINE = 0

In this mode, the body's damping value is added to any value set in areas or the default value.

DampMode DAMP_MODE_REPLACE = 1

In this mode, the body's damping value replaces any value set in areas or the default value.

---

enum CCDMode
CCDMode CCD_MODE_DISABLED = 0

Continuous collision detection disabled. This is the fastest way to detect body collisions, but can miss small, fast-moving objects.

CCDMode CCD_MODE_CAST_RAY = 1

Continuous collision detection enabled using raycasting. This is faster than shapecasting but less precise.

CCDMode CCD_MODE_CAST_SHAPE = 2

Continuous collision detection enabled using shapecasting. This is the slowest CCD method and the most precise.

---

## Property Descriptions

float angular_damp = 0.0 

- void set_angular_damp(value: float)
- float get_angular_damp()

Damps the body's rotation. By default, the body will use the ProjectSettings.physics/2d/default_angular_damp setting or any value override set by an Area2D the body is in. Depending on angular_damp_mode, you can set angular_damp to be added to or to replace the body's damping value.

See ProjectSettings.physics/2d/default_angular_damp for more details about damping.

---

DampMode angular_damp_mode = 0 

- void set_angular_damp_mode(value: DampMode)
- DampMode get_angular_damp_mode()

Defines how angular_damp is applied.

---

float angular_velocity = 0.0 

- void set_angular_velocity(value: float)
- float get_angular_velocity()

The body's rotational velocity in radians per second.

---

bool can_sleep = true 

- void set_can_sleep(value: bool)
- bool is_able_to_sleep()

If true, the body can enter sleep mode when there is no movement. See sleeping.

---

Vector2 center_of_mass = Vector2(0, 0) 

- void set_center_of_mass(value: Vector2)
- Vector2 get_center_of_mass()

The body's custom center of mass, relative to the body's origin position, when center_of_mass_mode is set to CENTER_OF_MASS_MODE_CUSTOM. This is the balanced point of the body, where applied forces only cause linear acceleration. Applying forces outside of the center of mass causes angular acceleration.

When center_of_mass_mode is set to CENTER_OF_MASS_MODE_AUTO (default value), the center of mass is automatically determined, but this does not update the value of center_of_mass.

---

CenterOfMassMode center_of_mass_mode = 0 

- void set_center_of_mass_mode(value: CenterOfMassMode)
- CenterOfMassMode get_center_of_mass_mode()

Defines the way the body's center of mass is set.

---

Vector2 constant_force = Vector2(0, 0) 

- void set_constant_force(value: Vector2)
- Vector2 get_constant_force()

The body's total constant positional forces applied during each physics update.

See add_constant_force() and add_constant_central_force().

---

float constant_torque = 0.0 

- void set_constant_torque(value: float)
- float get_constant_torque()

The body's total constant rotational forces applied during each physics update.

See add_constant_torque().

---

bool contact_monitor = false 

- void set_contact_monitor(value: bool)
- bool is_contact_monitor_enabled()

If true, the RigidBody2D will emit signals when it collides with another body.

Note: By default the maximum contacts reported is set to 0, meaning nothing will be recorded, see max_contacts_reported.

---

CCDMode continuous_cd = 0 

- void set_continuous_collision_detection_mode(value: CCDMode)
- CCDMode get_continuous_collision_detection_mode()

Continuous collision detection mode.

Continuous collision detection tries to predict where a moving body will collide instead of moving it and correcting its movement after collision. Continuous collision detection is slower, but more precise and misses fewer collisions with small, fast-moving objects. Raycasting and shapecasting methods are available.

---

bool custom_integrator = false 

- void set_use_custom_integrator(value: bool)
- bool is_using_custom_integrator()

If true, the standard force integration (like gravity or damping) will be disabled for this body. Other than collision response, the body will only move as determined by the _integrate_forces() method, if that virtual method is overridden.

Setting this property will call the method PhysicsServer2D.body_set_omit_force_integration() internally.

---

bool freeze = false 

- void set_freeze_enabled(value: bool)
- bool is_freeze_enabled()

If true, the body is frozen. Gravity and forces are not applied anymore.

See freeze_mode to set the body's behavior when frozen.

Note: For a body that is always frozen, use StaticBody2D or AnimatableBody2D instead.

---

FreezeMode freeze_mode = 0 

- void set_freeze_mode(value: FreezeMode)
- FreezeMode get_freeze_mode()

The body's freeze mode. Determines the body's behavior when freeze is true.

Note: For a body that is always frozen, use StaticBody2D or AnimatableBody2D instead.

---

float gravity_scale = 1.0 

- void set_gravity_scale(value: float)
- float get_gravity_scale()

Multiplies the gravity applied to the body. The body's gravity is calculated from the ProjectSettings.physics/2d/default_gravity project setting and/or any additional gravity vector applied by Area2Ds.

---

float inertia = 0.0 

- void set_inertia(value: float)
- float get_inertia()

The body's moment of inertia. This is like mass, but for rotation: it determines how much torque it takes to rotate the body. The moment of inertia is usually computed automatically from the mass and the shapes, but this property allows you to set a custom value.

If set to 0, inertia is automatically computed (default value).

Note: This value does not change when inertia is automatically computed. Use PhysicsServer2D to get the computed inertia.

```
@onready var ball = $Ball
func get_ball_inertia():
    return 1.0 / PhysicsServer2D.body_get_direct_state(ball.get_rid()).inverse_inertia
```

```
private RigidBody2D _ball;
public override void _Ready()
{
    _ball = GetNode("Ball");
}
private float GetBallInertia()
{
    return 1.0f / PhysicsServer2D.BodyGetDirectState(_ball.GetRid()).InverseInertia;
}
```

---

float linear_damp = 0.0 

- void set_linear_damp(value: float)
- float get_linear_damp()

Damps the body's movement. By default, the body will use the ProjectSettings.physics/2d/default_linear_damp setting or any value override set by an Area2D the body is in. Depending on linear_damp_mode, you can set linear_damp to be added to or to replace the body's damping value.

See ProjectSettings.physics/2d/default_linear_damp for more details about damping.

---

DampMode linear_damp_mode = 0 

- void set_linear_damp_mode(value: DampMode)
- DampMode get_linear_damp_mode()

Defines how linear_damp is applied.

---

Vector2 linear_velocity = Vector2(0, 0) 

- void set_linear_velocity(value: Vector2)
- Vector2 get_linear_velocity()

The body's linear velocity in pixels per second. Can be used sporadically, but don't set this every frame, because physics may run in another thread and runs at a different granularity. Use _integrate_forces() as your process loop for precise control of the body state.

---

bool lock_rotation = false 

- void set_lock_rotation_enabled(value: bool)
- bool is_lock_rotation_enabled()

If true, the body cannot rotate. Gravity and forces only apply linear movement.

---

float mass = 1.0 

- void set_mass(value: float)
- float get_mass()

The body's mass.

---

int max_contacts_reported = 0 

- void set_max_contacts_reported(value: int)
- int get_max_contacts_reported()

The maximum number of contacts that will be recorded. Requires a value greater than 0 and contact_monitor to be set to true to start to register contacts. Use get_contact_count() to retrieve the count or get_colliding_bodies() to retrieve bodies that have been collided with.

Note: The number of contacts is different from the number of collisions. Collisions between parallel edges will result in two contacts (one at each end), and collisions between parallel faces will result in four contacts (one at each corner).

---

PhysicsMaterial physics_material_override 

- void set_physics_material_override(value: PhysicsMaterial)
- PhysicsMaterial get_physics_material_override()

The physics material override for the body.

If a material is assigned to this property, it will be used instead of any other physics material, such as an inherited one.

---

bool sleeping = false 

- void set_sleeping(value: bool)
- bool is_sleeping()

If true, the body will not move and will not calculate forces until woken up by another body through, for example, a collision, or by using the apply_impulse() or apply_force() methods.

---

## Method Descriptions

void _integrate_forces(state: PhysicsDirectBodyState2D) virtual 

Called during physics processing, allowing you to read and safely modify the simulation state for the object. By default, it is called before the standard force integration, but the custom_integrator property allows you to disable the standard force integration and do fully custom force integration for a body.

---

void add_constant_central_force(force: Vector2) 

Adds a constant directional force without affecting rotation that keeps being applied over time until cleared with constant_force = Vector2(0, 0).

This is equivalent to using add_constant_force() at the body's center of mass.

---

void add_constant_force(force: Vector2, position: Vector2 = Vector2(0, 0)) 

Adds a constant positioned force to the body that keeps being applied over time until cleared with constant_force = Vector2(0, 0).

position is the offset from the body origin in global coordinates.

---

void add_constant_torque(torque: float) 

Adds a constant rotational force without affecting position that keeps being applied over time until cleared with constant_torque = 0.

---

void apply_central_force(force: Vector2) 

Applies a directional force without affecting rotation. A force is time dependent and meant to be applied every physics update.

This is equivalent to using apply_force() at the body's center of mass.

---

void apply_central_impulse(impulse: Vector2 = Vector2(0, 0)) 

Applies a directional impulse without affecting rotation.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

This is equivalent to using apply_impulse() at the body's center of mass.

---

void apply_force(force: Vector2, position: Vector2 = Vector2(0, 0)) 

Applies a positioned force to the body. A force is time dependent and meant to be applied every physics update.

position is the offset from the body origin in global coordinates.

---

void apply_impulse(impulse: Vector2, position: Vector2 = Vector2(0, 0)) 

Applies a positioned impulse to the body.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

position is the offset from the body origin in global coordinates.

---

void apply_torque(torque: float) 

Applies a rotational force without affecting position. A force is time dependent and meant to be applied every physics update.

Note: inertia is required for this to work. To have inertia, an active CollisionShape2D must be a child of the node, or you can manually set inertia.

---

void apply_torque_impulse(torque: float) 

Applies a rotational impulse to the body without affecting the position.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

Note: inertia is required for this to work. To have inertia, an active CollisionShape2D must be a child of the node, or you can manually set inertia.

---

Array[Node2D] get_colliding_bodies() const 

Returns a list of the bodies colliding with this one. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions.

Note: The result of this test is not immediate after moving objects. For performance, list of collisions is updated once per frame and before the physics step. Consider using signals instead.

---

int get_contact_count() const 

Returns the number of contacts this body has with other bodies. By default, this returns 0 unless bodies are configured to monitor contacts (see contact_monitor).

Note: To retrieve the colliding bodies, use get_colliding_bodies().

---

void set_axis_velocity(axis_velocity: Vector2) 

Sets the body's velocity on the given axis. The velocity in the given vector axis will be set as the given vector length. This is useful for jumping behavior.
# RigidBody3D

Inherits: PhysicsBody3D < CollisionObject3D < Node3D < Node < Object

Inherited By: VehicleBody3D

A 3D physics body that is moved by a physics simulation.

## Description

RigidBody3D implements full 3D physics. It cannot be controlled directly, instead, you must apply forces to it (gravity, impulses, etc.), and the physics simulation will calculate the resulting movement, rotation, react to collisions, and affect other physics bodies in its path.

The body's behavior can be adjusted via lock_rotation, freeze, and freeze_mode. By changing various properties of the object, such as mass, you can control how the physics simulation acts on it.

A rigid body will always maintain its shape and size, even when forces are applied to it. It is useful for objects that can be interacted with in an environment, such as a tree that can be knocked over or a stack of crates that can be pushed around.

If you need to directly affect the body, prefer _integrate_forces() as it allows you to directly access the physics state.

If you need to override the default physics behavior, you can write a custom force integration function. See custom_integrator.

Note: Changing the 3D transform or linear_velocity of a RigidBody3D very often may lead to some unpredictable behaviors. This also happens when a RigidBody3D is the descendant of a constantly moving node, like another RigidBody3D, as that will cause its global transform to be set whenever its ancestor moves.

## Tutorials

- Physics introduction
- Troubleshooting physics issues
- 3D Truck Town Demo [https://godotengine.org/asset-library/asset/2752]
- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]

## Properties

float | angular_damp | 0.0
DampMode | angular_damp_mode | 0
Vector3 | angular_velocity | Vector3(0, 0, 0)
bool | can_sleep | true
Vector3 | center_of_mass | Vector3(0, 0, 0)
CenterOfMassMode | center_of_mass_mode | 0
Vector3 | constant_force | Vector3(0, 0, 0)
Vector3 | constant_torque | Vector3(0, 0, 0)
bool | contact_monitor | false
bool | continuous_cd | false
bool | custom_integrator | false
bool | freeze | false
FreezeMode | freeze_mode | 0
float | gravity_scale | 1.0
Vector3 | inertia | Vector3(0, 0, 0)
float | linear_damp | 0.0
DampMode | linear_damp_mode | 0
Vector3 | linear_velocity | Vector3(0, 0, 0)
bool | lock_rotation | false
float | mass | 1.0
int | max_contacts_reported | 0
PhysicsMaterial | physics_material_override |
bool | sleeping | false

## Methods

void | _integrate_forces(state: PhysicsDirectBodyState3D) virtual
void | add_constant_central_force(force: Vector3)
void | add_constant_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | add_constant_torque(torque: Vector3)
void | apply_central_force(force: Vector3)
void | apply_central_impulse(impulse: Vector3)
void | apply_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | apply_impulse(impulse: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | apply_torque(torque: Vector3)
void | apply_torque_impulse(impulse: Vector3)
Array[Node3D] | get_colliding_bodies() const
int | get_contact_count() const
Basis | get_inverse_inertia_tensor() const
void | set_axis_velocity(axis_velocity: Vector3)

---

## Signals

body_entered(body: Node) 

Emitted when a collision with another PhysicsBody3D or GridMap occurs. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. GridMaps are detected if the MeshLibrary has Collision Shape3Ds.

body the Node, if it exists in the tree, of the other PhysicsBody3D or GridMap.

---

body_exited(body: Node) 

Emitted when the collision with another PhysicsBody3D or GridMap ends. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. GridMaps are detected if the MeshLibrary has Collision Shape3Ds.

body the Node, if it exists in the tree, of the other PhysicsBody3D or GridMap.

---

body_shape_entered(body_rid: RID, body: Node, body_shape_index: int, local_shape_index: int) 

Emitted when one of this RigidBody3D's Shape3Ds collides with another PhysicsBody3D or GridMap's Shape3Ds. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. GridMaps are detected if the MeshLibrary has Collision Shape3Ds.

body_rid the RID of the other PhysicsBody3D or MeshLibrary's CollisionObject3D used by the PhysicsServer3D.

body the Node, if it exists in the tree, of the other PhysicsBody3D or GridMap.

body_shape_index the index of the Shape3D of the other PhysicsBody3D or GridMap used by the PhysicsServer3D. Get the CollisionShape3D node with body.shape_owner_get_owner(body.shape_find_owner(body_shape_index)).

local_shape_index the index of the Shape3D of this RigidBody3D used by the PhysicsServer3D. Get the CollisionShape3D node with self.shape_owner_get_owner(self.shape_find_owner(local_shape_index)).

---

body_shape_exited(body_rid: RID, body: Node, body_shape_index: int, local_shape_index: int) 

Emitted when the collision between one of this RigidBody3D's Shape3Ds and another PhysicsBody3D or GridMap's Shape3Ds ends. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions. GridMaps are detected if the MeshLibrary has Collision Shape3Ds.

body_rid the RID of the other PhysicsBody3D or MeshLibrary's CollisionObject3D used by the PhysicsServer3D. GridMaps are detected if the Meshes have Shape3Ds.

body the Node, if it exists in the tree, of the other PhysicsBody3D or GridMap.

body_shape_index the index of the Shape3D of the other PhysicsBody3D or GridMap used by the PhysicsServer3D. Get the CollisionShape3D node with body.shape_owner_get_owner(body.shape_find_owner(body_shape_index)).

local_shape_index the index of the Shape3D of this RigidBody3D used by the PhysicsServer3D. Get the CollisionShape3D node with self.shape_owner_get_owner(self.shape_find_owner(local_shape_index)).

---

sleeping_state_changed() 

Emitted when the physics engine changes the body's sleeping state.

Note: Changing the value sleeping will not trigger this signal. It is only emitted if the sleeping state is changed by the physics engine or emit_signal("sleeping_state_changed") is used.

---

## Enumerations

enum FreezeMode
FreezeMode FREEZE_MODE_STATIC = 0

Static body freeze mode (default). The body is not affected by gravity and forces. It can be only moved by user code and doesn't collide with other bodies along its path.

FreezeMode FREEZE_MODE_KINEMATIC = 1

Kinematic body freeze mode. Similar to FREEZE_MODE_STATIC, but collides with other bodies along its path when moved. Useful for a frozen body that needs to be animated.

---

enum CenterOfMassMode
CenterOfMassMode CENTER_OF_MASS_MODE_AUTO = 0

In this mode, the body's center of mass is calculated automatically based on its shapes. This assumes that the shapes' origins are also their center of mass.

CenterOfMassMode CENTER_OF_MASS_MODE_CUSTOM = 1

In this mode, the body's center of mass is set through center_of_mass. Defaults to the body's origin position.

---

enum DampMode
DampMode DAMP_MODE_COMBINE = 0

In this mode, the body's damping value is added to any value set in areas or the default value.

DampMode DAMP_MODE_REPLACE = 1

In this mode, the body's damping value replaces any value set in areas or the default value.

---

## Property Descriptions

float angular_damp = 0.0 

- void set_angular_damp(value: float)
- float get_angular_damp()

Damps the body's rotation. By default, the body will use the ProjectSettings.physics/3d/default_angular_damp project setting or any value override set by an Area3D the body is in. Depending on angular_damp_mode, you can set angular_damp to be added to or to replace the body's damping value.

See ProjectSettings.physics/3d/default_angular_damp for more details about damping.

---

DampMode angular_damp_mode = 0 

- void set_angular_damp_mode(value: DampMode)
- DampMode get_angular_damp_mode()

Defines how angular_damp is applied.

---

Vector3 angular_velocity = Vector3(0, 0, 0) 

- void set_angular_velocity(value: Vector3)
- Vector3 get_angular_velocity()

The RigidBody3D's rotational velocity in radians per second.

---

bool can_sleep = true 

- void set_can_sleep(value: bool)
- bool is_able_to_sleep()

If true, the body can enter sleep mode when there is no movement. See sleeping.

---

Vector3 center_of_mass = Vector3(0, 0, 0) 

- void set_center_of_mass(value: Vector3)
- Vector3 get_center_of_mass()

The body's custom center of mass, relative to the body's origin position, when center_of_mass_mode is set to CENTER_OF_MASS_MODE_CUSTOM. This is the balanced point of the body, where applied forces only cause linear acceleration. Applying forces outside of the center of mass causes angular acceleration.

When center_of_mass_mode is set to CENTER_OF_MASS_MODE_AUTO (default value), the center of mass is automatically determined, but this does not update the value of center_of_mass.

---

CenterOfMassMode center_of_mass_mode = 0 

- void set_center_of_mass_mode(value: CenterOfMassMode)
- CenterOfMassMode get_center_of_mass_mode()

Defines the way the body's center of mass is set.

---

Vector3 constant_force = Vector3(0, 0, 0) 

- void set_constant_force(value: Vector3)
- Vector3 get_constant_force()

The body's total constant positional forces applied during each physics update.

See add_constant_force() and add_constant_central_force().

---

Vector3 constant_torque = Vector3(0, 0, 0) 

- void set_constant_torque(value: Vector3)
- Vector3 get_constant_torque()

The body's total constant rotational forces applied during each physics update.

See add_constant_torque().

---

bool contact_monitor = false 

- void set_contact_monitor(value: bool)
- bool is_contact_monitor_enabled()

If true, the RigidBody3D will emit signals when it collides with another body.

Note: By default the maximum contacts reported is set to 0, meaning nothing will be recorded, see max_contacts_reported.

---

bool continuous_cd = false 

- void set_use_continuous_collision_detection(value: bool)
- bool is_using_continuous_collision_detection()

If true, continuous collision detection is used.

Continuous collision detection tries to predict where a moving body will collide, instead of moving it and correcting its movement if it collided. Continuous collision detection is more precise, and misses fewer impacts by small, fast-moving objects. Not using continuous collision detection is faster to compute, but can miss small, fast-moving objects.

---

bool custom_integrator = false 

- void set_use_custom_integrator(value: bool)
- bool is_using_custom_integrator()

If true, the standard force integration (like gravity or damping) will be disabled for this body. Other than collision response, the body will only move as determined by the _integrate_forces() method, if that virtual method is overridden.

Setting this property will call the method PhysicsServer3D.body_set_omit_force_integration() internally.

---

bool freeze = false 

- void set_freeze_enabled(value: bool)
- bool is_freeze_enabled()

If true, the body is frozen. Gravity and forces are not applied anymore.

See freeze_mode to set the body's behavior when frozen.

Note: For a body that is always frozen, use StaticBody3D or AnimatableBody3D instead.

---

FreezeMode freeze_mode = 0 

- void set_freeze_mode(value: FreezeMode)
- FreezeMode get_freeze_mode()

The body's freeze mode. Determines the body's behavior when freeze is true.

Note: For a body that is always frozen, use StaticBody3D or AnimatableBody3D instead.

---

float gravity_scale = 1.0 

- void set_gravity_scale(value: float)
- float get_gravity_scale()

This is multiplied by ProjectSettings.physics/3d/default_gravity to produce this body's gravity. For example, a value of 1.0 will apply normal gravity, 2.0 will apply double the gravity, and 0.5 will apply half the gravity to this body.

---

Vector3 inertia = Vector3(0, 0, 0) 

- void set_inertia(value: Vector3)
- Vector3 get_inertia()

The body's moment of inertia. This is like mass, but for rotation: it determines how much torque it takes to rotate the body on each axis. The moment of inertia is usually computed automatically from the mass and the shapes, but this property allows you to set a custom value.

If set to Vector3.ZERO, inertia is automatically computed (default value).

Note: This value does not change when inertia is automatically computed. Use PhysicsServer3D to get the computed inertia.

```
@onready var ball = $Ball
func get_ball_inertia():
    return PhysicsServer3D.body_get_direct_state(ball.get_rid()).inverse_inertia.inverse()
```

```
private RigidBody3D _ball;
public override void _Ready()
{
    _ball = GetNode("Ball");
}
private Vector3 GetBallInertia()
{
    return PhysicsServer3D.BodyGetDirectState(_ball.GetRid()).InverseInertia.Inverse();
}
```

---

float linear_damp = 0.0 

- void set_linear_damp(value: float)
- float get_linear_damp()

Damps the body's movement. By default, the body will use the ProjectSettings.physics/3d/default_linear_damp project setting or any value override set by an Area3D the body is in. Depending on linear_damp_mode, you can set linear_damp to be added to or to replace the body's damping value.

See ProjectSettings.physics/3d/default_linear_damp for more details about damping.

---

DampMode linear_damp_mode = 0 

- void set_linear_damp_mode(value: DampMode)
- DampMode get_linear_damp_mode()

Defines how linear_damp is applied.

---

Vector3 linear_velocity = Vector3(0, 0, 0) 

- void set_linear_velocity(value: Vector3)
- Vector3 get_linear_velocity()

The body's linear velocity in units per second. Can be used sporadically, but don't set this every frame, because physics may run in another thread and runs at a different granularity. Use _integrate_forces() as your process loop for precise control of the body state.

---

bool lock_rotation = false 

- void set_lock_rotation_enabled(value: bool)
- bool is_lock_rotation_enabled()

If true, the body cannot rotate. Gravity and forces only apply linear movement.

---

float mass = 1.0 

- void set_mass(value: float)
- float get_mass()

The body's mass.

---

int max_contacts_reported = 0 

- void set_max_contacts_reported(value: int)
- int get_max_contacts_reported()

The maximum number of contacts that will be recorded. Requires a value greater than 0 and contact_monitor to be set to true to start to register contacts. Use get_contact_count() to retrieve the count or get_colliding_bodies() to retrieve bodies that have been collided with.

Note: The number of contacts is different from the number of collisions. Collisions between parallel edges will result in two contacts (one at each end), and collisions between parallel faces will result in four contacts (one at each corner).

---

PhysicsMaterial physics_material_override 

- void set_physics_material_override(value: PhysicsMaterial)
- PhysicsMaterial get_physics_material_override()

The physics material override for the body.

If a material is assigned to this property, it will be used instead of any other physics material, such as an inherited one.

---

bool sleeping = false 

- void set_sleeping(value: bool)
- bool is_sleeping()

If true, the body will not move and will not calculate forces until woken up by another body through, for example, a collision, or by using the apply_impulse() or apply_force() methods.

---

## Method Descriptions

void _integrate_forces(state: PhysicsDirectBodyState3D) virtual 

Called during physics processing, allowing you to read and safely modify the simulation state for the object. By default, it is called before the standard force integration, but the custom_integrator property allows you to disable the standard force integration and do fully custom force integration for a body.

---

void add_constant_central_force(force: Vector3) 

Adds a constant directional force without affecting rotation that keeps being applied over time until cleared with constant_force = Vector3(0, 0, 0).

This is equivalent to using add_constant_force() at the body's center of mass.

---

void add_constant_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Adds a constant positioned force to the body that keeps being applied over time until cleared with constant_force = Vector3(0, 0, 0).

position is the offset from the body origin in global coordinates.

---

void add_constant_torque(torque: Vector3) 

Adds a constant rotational force without affecting position that keeps being applied over time until cleared with constant_torque = Vector3(0, 0, 0).

---

void apply_central_force(force: Vector3) 

Applies a directional force without affecting rotation. A force is time dependent and meant to be applied every physics update.

This is equivalent to using apply_force() at the body's center of mass.

---

void apply_central_impulse(impulse: Vector3) 

Applies a directional impulse without affecting rotation.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

This is equivalent to using apply_impulse() at the body's center of mass.

---

void apply_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Applies a positioned force to the body. A force is time dependent and meant to be applied every physics update.

position is the offset from the body origin in global coordinates.

---

void apply_impulse(impulse: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Applies a positioned impulse to the body.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

position is the offset from the body origin in global coordinates.

---

void apply_torque(torque: Vector3) 

Applies a rotational force without affecting position. A force is time dependent and meant to be applied every physics update.

Note: inertia is required for this to work. To have inertia, an active CollisionShape3D must be a child of the node, or you can manually set inertia.

---

void apply_torque_impulse(impulse: Vector3) 

Applies a rotational impulse to the body without affecting the position.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

Note: inertia is required for this to work. To have inertia, an active CollisionShape3D must be a child of the node, or you can manually set inertia.

---

Array[Node3D] get_colliding_bodies() const 

Returns a list of the bodies colliding with this one. Requires contact_monitor to be set to true and max_contacts_reported to be set high enough to detect all the collisions.

Note: The result of this test is not immediate after moving objects. For performance, list of collisions is updated once per frame and before the physics step. Consider using signals instead.

---

int get_contact_count() const 

Returns the number of contacts this body has with other bodies. By default, this returns 0 unless bodies are configured to monitor contacts (see contact_monitor).

Note: To retrieve the colliding bodies, use get_colliding_bodies().

---

Basis get_inverse_inertia_tensor() const 

Returns the inverse inertia tensor basis. This is used to calculate the angular acceleration resulting from a torque applied to the RigidBody3D.

---

void set_axis_velocity(axis_velocity: Vector3) 

Sets an axis velocity. The velocity in the given vector axis will be set as the given vector length. This is useful for jumping behavior.
# RootMotionView

Inherits: VisualInstance3D < Node3D < Node < Object

Editor-only helper for setting up root motion in AnimationMixer.

## Description

Root motion refers to an animation technique where a mesh's skeleton is used to give impulse to a character. When working with 3D animations, a popular technique is for animators to use the root skeleton bone to give motion to the rest of the skeleton. This allows animating characters in a way where steps actually match the floor below. It also allows precise interaction with objects during cinematics. See also AnimationMixer.

Note: RootMotionView is only visible in the editor. It will be hidden automatically in the running project.

## Tutorials

- Using AnimationTree - Root motion

## Properties

NodePath | animation_path | NodePath("")
float | cell_size | 1.0
Color | color | Color(0.5, 0.5, 1, 1)
float | radius | 10.0
bool | zero_y | true

---

## Property Descriptions

NodePath animation_path = NodePath("") 

- void set_animation_path(value: NodePath)
- NodePath get_animation_path()

Path to an AnimationMixer node to use as a basis for root motion.

---

float cell_size = 1.0 

- void set_cell_size(value: float)
- float get_cell_size()

The grid's cell size in 3D units.

---

Color color = Color(0.5, 0.5, 1, 1) 

- void set_color(value: Color)
- Color get_color()

The grid's color.

---

float radius = 10.0 

- void set_radius(value: float)
- float get_radius()

The grid's radius in 3D units. The grid's opacity will fade gradually as the distance from the origin increases until this radius is reached.

---

bool zero_y = true 

- void set_zero_y(value: bool)
- bool get_zero_y()

If true, the grid's points will all be on the same Y coordinate (local Y = 0). If false, the points' original Y coordinate is preserved.
# ScriptCreateDialog

Inherits: ConfirmationDialog < AcceptDialog < Window < Viewport < Node < Object

Godot editor's popup dialog for creating new Script files.

## Description

The ScriptCreateDialog creates script files according to a given template for a given scripting language. The standard use is to configure its fields prior to calling one of the Window.popup() methods.

```
func _ready():
    var dialog = ScriptCreateDialog.new();
    dialog.config("Node", "res://new_node.gd") # For in-engine types.
    dialog.config("\"res://base_node.gd\"", "res://derived_node.gd") # For script types.
    dialog.popup_centered()
```

```
public override void _Ready()
{
    var dialog = new ScriptCreateDialog();
    dialog.Config("Node", "res://NewNode.cs"); // For in-engine types.
    dialog.Config("\"res://BaseNode.cs\"", "res://DerivedNode.cs"); // For script types.
    dialog.PopupCentered();
}
```

## Properties

bool | dialog_hide_on_ok | false (overrides AcceptDialog)
String | ok_button_text | "Create" (overrides AcceptDialog)
String | title | "Attach Node Script" (overrides Window)

## Methods

void | config(inherits: String, path: String, built_in_enabled: bool = true, load_enabled: bool = true)

---

## Signals

script_created(script: Script) 

Emitted when the user clicks the OK button.

---

## Method Descriptions

void config(inherits: String, path: String, built_in_enabled: bool = true, load_enabled: bool = true) 

Prefills required fields to configure the ScriptCreateDialog for use.
# ScriptEditor

Inherits: PanelContainer < Container < Control < CanvasItem < Node < Object

Godot editor's script editor.

## Description

Godot editor's script editor.

Note: This class shouldn't be instantiated directly. Instead, access the singleton using EditorInterface.get_script_editor().

## Methods

void | clear_docs_from_script(script: Script)
Error | close_file(path: String)
PackedStringArray | get_breakpoints()
ScriptEditorBase | get_current_editor() const
Script | get_current_script()
Array[ScriptEditorBase] | get_open_script_editors() const
Array[Script] | get_open_scripts() const
PackedStringArray | get_unsaved_files() const
void | goto_help(topic: String)
void | goto_line(line_number: int)
void | open_script_create_dialog(base_name: String, base_path: String)
void | register_syntax_highlighter(syntax_highlighter: EditorSyntaxHighlighter)
void | reload_open_files()
void | save_all_scripts()
void | unregister_syntax_highlighter(syntax_highlighter: EditorSyntaxHighlighter)
void | update_docs_from_script(script: Script)

---

## Signals

editor_script_changed(script: Script) 

Emitted when user changed active script. Argument is a freshly activated Script.

---

script_close(script: Script) 

Emitted when editor is about to close the active script. Argument is a Script that is going to be closed.

---

## Method Descriptions

void clear_docs_from_script(script: Script) 

Removes the documentation for the given script.

Note: This should be called whenever the script is changed to keep the open documentation state up to date.

---

Error close_file(path: String) 

Closes the file at the given path, discarding any unsaved changes.

Returns @GlobalScope.OK on success or @GlobalScope.ERR_FILE_NOT_FOUND if the file is not found.

---

PackedStringArray get_breakpoints() 

Returns array of breakpoints.

---

ScriptEditorBase get_current_editor() const 

Returns the ScriptEditorBase object that the user is currently editing.

---

Script get_current_script() 

Returns a Script that is currently active in editor.

---

Array[ScriptEditorBase] get_open_script_editors() const 

Returns an array with all ScriptEditorBase objects which are currently open in editor.

---

Array[Script] get_open_scripts() const 

Returns an array with all Script objects which are currently open in editor.

---

PackedStringArray get_unsaved_files() const 

Returns an array of file paths of scripts with unsaved changes open in the editor.

---

void goto_help(topic: String) 

Opens help for the given topic. The topic is an encoded string that controls which class, method, constant, signal, annotation, property, or theme item should be focused.

The supported topic formats include class_name:class, class_method:class:method, class_constant:class:constant, class_signal:class:signal, class_annotation:class:@annotation, class_property:class:property, and class_theme_item:class:item, where class is the class name, method is the method name, constant is the constant name, signal is the signal name, annotation is the annotation name, property is the property name, and item is the theme item.

```gdscript
# Shows help for the Node class.
class_name:Node
# Shows help for the global min function.
# Global objects are accessible in the `@GlobalScope` namespace, shown here.
class_method:@GlobalScope:min
# Shows help for get_viewport in the Node class.
class_method:Node:get_viewport
# Shows help for the Input constant MOUSE_BUTTON_MIDDLE.
class_constant:Input:MOUSE_BUTTON_MIDDLE
# Shows help for the BaseButton signal pressed.
class_signal:BaseButton:pressed
# Shows help for the CanvasItem property visible.
class_property:CanvasItem:visible
# Shows help for the GDScript annotation export.
# Annotations should be prefixed with the `@` symbol in the descriptor, as shown here.
class_annotation:@GDScript:@export
# Shows help for the GraphNode theme item named panel_selected.
class_theme_item:GraphNode:panel_selected
```

---

void goto_line(line_number: int) 

Goes to the specified line in the current script.

---

void open_script_create_dialog(base_name: String, base_path: String) 

Opens the script create dialog. The script will extend base_name. The file extension can be omitted from base_path. It will be added based on the selected scripting language.

---

void register_syntax_highlighter(syntax_highlighter: EditorSyntaxHighlighter) 

Registers the EditorSyntaxHighlighter to the editor, the EditorSyntaxHighlighter will be available on all open scripts.

Note: Does not apply to scripts that are already opened.

---

void reload_open_files() 

Reloads all currently opened files. This should be used when opened files are changed outside of the script editor. The user may be prompted to resolve file conflicts, see EditorSettings.text_editor/behavior/files/auto_reload_scripts_on_external_change.

---

void save_all_scripts() 

Saves all open scripts.

---

void unregister_syntax_highlighter(syntax_highlighter: EditorSyntaxHighlighter) 

Unregisters the EditorSyntaxHighlighter from the editor.

Note: The EditorSyntaxHighlighter will still be applied to scripts that are already opened.

---

void update_docs_from_script(script: Script) 

Updates the documentation for the given script.

Note: This should be called whenever the script is changed to keep the open documentation state up to date.
# ScriptEditorBase

Inherits: VBoxContainer < BoxContainer < Container < Control < CanvasItem < Node < Object

Base editor for editing scripts in the ScriptEditor.

## Description

Base editor for editing scripts in the ScriptEditor. This does not include documentation items.

## Methods

void | add_syntax_highlighter(highlighter: EditorSyntaxHighlighter)
Control | get_base_editor() const

---

## Signals

edited_script_changed() 

Emitted after script validation.

---

go_to_help(what: String) 

Emitted when the user requests a specific documentation page.

---

go_to_method(script: Object, method: String) 

Emitted when the user requests to view a specific method of a script, similar to request_open_script_at_line.

---

name_changed() 

Emitted after script validation or when the edited resource has changed.

---

replace_in_files_requested(text: String) 

Emitted when the user request to find and replace text in the file system.

---

request_help(topic: String) 

Emitted when the user requests contextual help.

---

request_open_script_at_line(script: Object, line: int) 

Emitted when the user requests to view a specific line of a script, similar to go_to_method.

---

request_save_history() 

Emitted when the user contextual goto and the item is in the same script.

---

request_save_previous_state(state: Dictionary) 

Emitted when the user changes current script or moves caret by 10 or more columns within the same script.

---

search_in_files_requested(text: String) 

Emitted when the user request to search text in the file system.

---

## Method Descriptions

void add_syntax_highlighter(highlighter: EditorSyntaxHighlighter) 

Adds an EditorSyntaxHighlighter to the open script.

---

Control get_base_editor() const 

Returns the underlying Control used for editing scripts. For text scripts, this is a CodeEdit.
# ScrollBar

Inherits: Range < Control < CanvasItem < Node < Object

Inherited By: HScrollBar, VScrollBar

Abstract base class for scrollbars.

## Description

Abstract base class for scrollbars, typically used to navigate through content that extends beyond the visible area of a control. Scrollbars are Range-based controls.

## Properties

float | custom_step | -1.0
FocusMode | focus_mode | 3 (overrides Control)
float | step | 0.0 (overrides Range)

## Theme Properties

Texture2D | decrement
Texture2D | decrement_highlight
Texture2D | decrement_pressed
Texture2D | increment
Texture2D | increment_highlight
Texture2D | increment_pressed
StyleBox | grabber
StyleBox | grabber_highlight
StyleBox | grabber_pressed
StyleBox | scroll
StyleBox | scroll_focus

---

## Signals

scrolling() 

Emitted when the scrollbar is being scrolled.

---

## Property Descriptions

float custom_step = -1.0 

- void set_custom_step(value: float)
- float get_custom_step()

Overrides the step used when clicking increment and decrement buttons or when using arrow keys when the ScrollBar is focused.

---

## Theme Property Descriptions

Texture2D decrement 

Icon used as a button to scroll the ScrollBar left/up. Supports custom step using the custom_step property.

---

Texture2D decrement_highlight 

Displayed when the mouse cursor hovers over the decrement button.

---

Texture2D decrement_pressed 

Displayed when the decrement button is being pressed.

---

Texture2D increment 

Icon used as a button to scroll the ScrollBar right/down. Supports custom step using the custom_step property.

---

Texture2D increment_highlight 

Displayed when the mouse cursor hovers over the increment button.

---

Texture2D increment_pressed 

Displayed when the increment button is being pressed.

---

StyleBox grabber 

Used as texture for the grabber, the draggable element representing current scroll.

---

StyleBox grabber_highlight 

Used when the mouse hovers over the grabber.

---

StyleBox grabber_pressed 

Used when the grabber is being dragged.

---

StyleBox scroll 

Used as background of this ScrollBar.

---

StyleBox scroll_focus 

Used as background when the ScrollBar has the GUI focus.
# ScrollContainer

Inherits: Container < Control < CanvasItem < Node < Object

Inherited By: EditorInspector

A container used to provide scrollbars to a child control when needed.

## Description

A container used to provide a child control with scrollbars when needed. Scrollbars will automatically be drawn at the right (for vertical) or bottom (for horizontal) and will enable dragging to move the viewable Control (and its children) within the ScrollContainer. Scrollbars will also automatically resize the grabber based on the Control.custom_minimum_size of the Control relative to the ScrollContainer.

## Tutorials

- Using Containers

## Properties

bool | clip_contents | true (overrides Control)
bool | draw_focus_border | false
bool | follow_focus | false
ScrollMode | horizontal_scroll_mode | 1
bool | propagate_maximum_size | false (overrides Control)
int | scroll_deadzone | 0
ScrollHintMode | scroll_hint_mode | 0
int | scroll_horizontal | 0
bool | scroll_horizontal_by_default | false
float | scroll_horizontal_custom_step | -1.0
int | scroll_vertical | 0
float | scroll_vertical_custom_step | -1.0
bool | tile_scroll_hint | false
ScrollMode | vertical_scroll_mode | 1

## Methods

void | ensure_control_visible(control: Control)
HScrollBar | get_h_scroll_bar()
VScrollBar | get_v_scroll_bar()

## Theme Properties

Color | scroll_hint_horizontal_color | Color(0, 0, 0, 1)
Color | scroll_hint_vertical_color | Color(0, 0, 0, 1)
int | scrollbar_h_separation | 0
int | scrollbar_v_separation | 0
Texture2D | scroll_hint_horizontal |
Texture2D | scroll_hint_vertical |
StyleBox | focus |
StyleBox | panel |

---

## Signals

scroll_ended() 

Emitted when scrolling stops when dragging the scrollable area with a touch event. This signal is not emitted when scrolling by dragging the scrollbar, scrolling with the mouse wheel or scrolling with keyboard/gamepad events.

Note: This signal is only emitted on Android or iOS, or on desktop/web platforms when ProjectSettings.input_devices/pointing/emulate_touch_from_mouse is enabled.

---

scroll_started() 

Emitted when scrolling starts when dragging the scrollable area with a touch event. This signal is not emitted when scrolling by dragging the scrollbar, scrolling with the mouse wheel or scrolling with keyboard/gamepad events.

Note: This signal is only emitted on Android or iOS, or on desktop/web platforms when ProjectSettings.input_devices/pointing/emulate_touch_from_mouse is enabled.

---

## Enumerations

enum ScrollMode
ScrollMode SCROLL_MODE_DISABLED = 0

Scrolling disabled, scrollbar will be invisible.

ScrollMode SCROLL_MODE_AUTO = 1

Scrolling enabled, scrollbar will be visible only if necessary, i.e. container's content is bigger than the container.

ScrollMode SCROLL_MODE_SHOW_ALWAYS = 2

Scrolling enabled, scrollbar will be always visible.

ScrollMode SCROLL_MODE_SHOW_NEVER = 3

Scrolling enabled, scrollbar will be hidden.

ScrollMode SCROLL_MODE_RESERVE = 4

Combines SCROLL_MODE_AUTO and SCROLL_MODE_SHOW_ALWAYS. The scrollbar is only visible if necessary, but the content size is adjusted as if it was always visible. It's useful for ensuring that content size stays the same regardless if the scrollbar is visible.

ScrollMode SCROLL_MODE_MAXIMIZE_FIRST = 5

Behaves like SCROLL_MODE_AUTO, but makes the ScrollContainer report a minimum size based on its content (limited by Control.custom_maximum_size when set on the corresponding axis). This allows it to grow first and only start scrolling once constrained.

---

enum ScrollHintMode
ScrollHintMode SCROLL_HINT_MODE_DISABLED = 0

Scroll hints will never be shown.

ScrollHintMode SCROLL_HINT_MODE_ALL = 1

Scroll hints will be shown at the top and bottom (if vertical), or left and right (if horizontal).

ScrollHintMode SCROLL_HINT_MODE_TOP_AND_LEFT = 2

Scroll hints will be shown at the top (if vertical), or the left (if horizontal).

ScrollHintMode SCROLL_HINT_MODE_BOTTOM_AND_RIGHT = 3

Scroll hints will be shown at the bottom (if horizontal), or the right (if horizontal).

---

## Property Descriptions

bool draw_focus_border = false 

- void set_draw_focus_border(value: bool)
- bool get_draw_focus_border()

If true, focus is drawn when the ScrollContainer or one of its descendant nodes is focused.

---

bool follow_focus = false 

- void set_follow_focus(value: bool)
- bool is_following_focus()

If true, the ScrollContainer will automatically scroll to focused children (including indirect children) to make sure they are fully visible.

---

ScrollMode horizontal_scroll_mode = 1 

- void set_horizontal_scroll_mode(value: ScrollMode)
- ScrollMode get_horizontal_scroll_mode()

Controls whether horizontal scrollbar can be used and when it should be visible.

---

int scroll_deadzone = 0 

- void set_deadzone(value: int)
- int get_deadzone()

Deadzone for touch scrolling. Lower deadzone makes the scrolling more sensitive.

---

ScrollHintMode scroll_hint_mode = 0 

- void set_scroll_hint_mode(value: ScrollHintMode)
- ScrollHintMode get_scroll_hint_mode()

The way which scroll hints (indicators that show that the content can still be scrolled in a certain direction) will be shown.

Note: Hints won't be shown if the content can be scrolled both vertically and horizontally.

---

int scroll_horizontal = 0 

- void set_h_scroll(value: int)
- int get_h_scroll()

The current horizontal scroll value.

Note: If you are setting this value in the Node._ready() function or earlier, it needs to be wrapped with Object.set_deferred(), since scroll bar's Range.max_value is not initialized yet.

```gdscript
func _ready():
    set_deferred("scroll_horizontal", 600)
```

---

bool scroll_horizontal_by_default = false 

- void set_scroll_horizontal_by_default(value: bool)
- bool is_scroll_horizontal_by_default()

If true, the mouse wheel scrolls the view horizontally, and holding Shift scrolls vertically.

If false (default), the mouse wheel scrolls the view vertically, and holding Shift scrolls horizontally.

---

float scroll_horizontal_custom_step = -1.0 

- void set_horizontal_custom_step(value: float)
- float get_horizontal_custom_step()

Overrides the ScrollBar.custom_step used when clicking the internal scroll bar's horizontal increment and decrement buttons or when using arrow keys when the ScrollBar is focused.

---

int scroll_vertical = 0 

- void set_v_scroll(value: int)
- int get_v_scroll()

The current vertical scroll value.

Note: Setting it early needs to be deferred, just like in scroll_horizontal.

```gdscript
func _ready():
    set_deferred("scroll_vertical", 600)
```

---

float scroll_vertical_custom_step = -1.0 

- void set_vertical_custom_step(value: float)
- float get_vertical_custom_step()

Overrides the ScrollBar.custom_step used when clicking the internal scroll bar's vertical increment and decrement buttons or when using arrow keys when the ScrollBar is focused.

---

bool tile_scroll_hint = false 

- void set_tile_scroll_hint(value: bool)
- bool is_scroll_hint_tiled()

If true, the scroll hint texture will be tiled instead of stretched. See scroll_hint_mode.

---

ScrollMode vertical_scroll_mode = 1 

- void set_vertical_scroll_mode(value: ScrollMode)
- ScrollMode get_vertical_scroll_mode()

Controls whether vertical scrollbar can be used and when it should be visible.

---

## Method Descriptions

void ensure_control_visible(control: Control) 

Ensures the given control is visible (must be a direct or indirect child of the ScrollContainer). Used by follow_focus.

Note: This will not work on a node that was just added during the same frame. If you want to scroll to a newly added child, you must wait until the next frame using SceneTree.process_frame:

```gdscript
add_child(child_node)
await get_tree().process_frame
ensure_control_visible(child_node)
```

---

HScrollBar get_h_scroll_bar() 

Returns the horizontal scrollbar HScrollBar of this ScrollContainer.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to disable or hide a scrollbar, you can use horizontal_scroll_mode.

---

VScrollBar get_v_scroll_bar() 

Returns the vertical scrollbar VScrollBar of this ScrollContainer.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to disable or hide a scrollbar, you can use vertical_scroll_mode.

---

## Theme Property Descriptions

Color scroll_hint_horizontal_color = Color(0, 0, 0, 1) 

Color used to modulate the scroll_hint_horizontal texture.

---

Color scroll_hint_vertical_color = Color(0, 0, 0, 1) 

Color used to modulate the scroll_hint_vertical texture.

---

int scrollbar_h_separation = 0 

The space between the ScrollContainer's vertical scroll bar and its content, in pixels. No space will be added when the content's minimum size is larger than the ScrollContainer's size.

---

int scrollbar_v_separation = 0 

The space between the ScrollContainer's horizontal scroll bar and its content, in pixels. No space will be added when the content's minimum size is larger than the ScrollContainer's size.

---

Texture2D scroll_hint_horizontal 

The indicator that will be shown when the content can still be scrolled horizontally. See scroll_hint_mode.

---

Texture2D scroll_hint_vertical 

The indicator that will be shown when the content can still be scrolled vertically. See scroll_hint_mode.

---

StyleBox focus 

The focus border StyleBox of the ScrollContainer. Only used if draw_focus_border is true.

---

StyleBox panel 

The background StyleBox of the ScrollContainer.
# Separator

Inherits: Control < CanvasItem < Node < Object

Inherited By: HSeparator, VSeparator

Abstract base class for separators.

## Description

Abstract base class for separators, used for separating other controls. Separators are purely visual and normally drawn as a StyleBoxLine.

## Theme Properties

int | separation | 0
StyleBox | separator |

---

## Theme Property Descriptions

int separation = 0 

The size of the area covered by the separator. Effectively works like a minimum width/height.

---

StyleBox separator 

The style for the separator line. Works best with StyleBoxLine (remember to enable StyleBoxLine.vertical for VSeparator).
# ShaderGlobalsOverride

Inherits: Node < Object

A node used to override global shader parameters' values in a scene.

## Description

Similar to how a WorldEnvironment node can be used to override the environment while a specific scene is loaded, ShaderGlobalsOverride can be used to override global shader parameters temporarily. Once the node is removed, the project-wide values for the global shader parameters are restored. See the RenderingServer global_shader_parameter_* methods for more information.

Note: Only one ShaderGlobalsOverride can be used per scene. If there is more than one ShaderGlobalsOverride node in the scene tree, only the first node (in tree order) will be taken into account.

Note: All ShaderGlobalsOverride nodes are made part of a "shader_overrides_group" group when they are added to the scene tree. The currently active ShaderGlobalsOverride node also has a "shader_overrides_group_active" group added to it. You can use this to check which ShaderGlobalsOverride node is currently active.

## Tutorials

- Shading language
# ShapeCast2D

Inherits: Node2D < CanvasItem < Node < Object

A 2D shape that sweeps a region of space to detect CollisionObject2Ds.

## Description

Shape casting allows to detect collision objects by sweeping its shape along the cast direction determined by target_position. This is similar to RayCast2D, but it allows for sweeping a region of space, rather than just a straight line. ShapeCast2D can detect multiple collision objects. It is useful for things like wide laser beams or snapping a simple shape to a floor.

Immediate collision overlaps can be done with the target_position set to Vector2(0, 0) and by calling force_shapecast_update() within the same physics frame. This helps to overcome some limitations of Area2D when used as an instantaneous detection area, as collision information isn't immediately available to it.

Note: Shape casting is more computationally expensive than ray casting.

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 1
Array | collision_result | []
bool | enabled | true
bool | exclude_parent | true
float | margin | 0.0
int | max_results | 32
Shape2D | shape |
Vector2 | target_position | Vector2(0, 50)

## Methods

void | add_exception(node: CollisionObject2D)
void | add_exception_rid(rid: RID)
void | clear_exceptions()
void | force_shapecast_update()
float | get_closest_collision_safe_fraction() const
float | get_closest_collision_unsafe_fraction() const
Object | get_collider(index: int) const
RID | get_collider_rid(index: int) const
int | get_collider_shape(index: int) const
int | get_collision_count() const
bool | get_collision_mask_value(layer_number: int) const
Vector2 | get_collision_normal(index: int) const
Vector2 | get_collision_point(index: int) const
bool | is_colliding() const
void | remove_exception(node: CollisionObject2D)
void | remove_exception_rid(rid: RID)
void | set_collision_mask_value(layer_number: int, value: bool)

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, collisions with Area2Ds will be reported.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, collisions with PhysicsBody2Ds will be reported.

---

int collision_mask = 1 

- void set_collision_mask(value: int)
- int get_collision_mask()

The shape's collision mask. Only objects in at least one collision layer enabled in the mask will be detected. See Collision layers and masks in the documentation for more information.

---

Array collision_result = [] 

- Array get_collision_result()

Returns the complete collision information from the collision sweep. The data returned is the same as in the PhysicsDirectSpaceState2D.get_rest_info() method.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

If true, collisions will be reported.

---

bool exclude_parent = true 

- void set_exclude_parent_body(value: bool)
- bool get_exclude_parent_body()

If true, the parent node will be excluded from collision detection.

---

float margin = 0.0 

- void set_margin(value: float)
- float get_margin()

The collision margin for the shape. A larger margin helps detecting collisions more consistently, at the cost of precision.

---

int max_results = 32 

- void set_max_results(value: int)
- int get_max_results()

The number of intersections can be limited with this parameter, to reduce the processing time.

---

Shape2D shape 

- void set_shape(value: Shape2D)
- Shape2D get_shape()

The shape to be used for collision queries.

---

Vector2 target_position = Vector2(0, 50) 

- void set_target_position(value: Vector2)
- Vector2 get_target_position()

The shape's destination point, relative to this node's Node2D.position.

---

## Method Descriptions

void add_exception(node: CollisionObject2D) 

Adds a collision exception so the shape does not report collisions with the specified node.

---

void add_exception_rid(rid: RID) 

Adds a collision exception so the shape does not report collisions with the specified RID.

---

void clear_exceptions() 

Removes all collision exceptions for this shape.

---

void force_shapecast_update() 

Updates the collision information for the shape immediately, without waiting for the next _physics_process call. Use this method, for example, when the shape or its parent has changed state.

Note: Setting enabled to true is not required for this to work.

---

float get_closest_collision_safe_fraction() const 

Returns the fraction from this cast's origin to its target_position of how far the shape can move without triggering a collision, as a value between 0.0 and 1.0.

---

float get_closest_collision_unsafe_fraction() const 

Returns the fraction from this cast's origin to its target_position of how far the shape must move to trigger a collision, as a value between 0.0 and 1.0.

In ideal conditions this would be the same as get_closest_collision_safe_fraction(), however shape casting is calculated in discrete steps, so the precise point of collision can occur between two calculated positions.

---

Object get_collider(index: int) const 

Returns the collided Object of one of the multiple collisions at index, or null if no object is intersecting the shape (i.e. is_colliding() returns false).

---

RID get_collider_rid(index: int) const 

Returns the RID of the collided object of one of the multiple collisions at index.

---

int get_collider_shape(index: int) const 

Returns the shape ID of the colliding shape of one of the multiple collisions at index, or 0 if no object is intersecting the shape (i.e. is_colliding() returns false).

---

int get_collision_count() const 

The number of collisions detected at the point of impact. Use this to iterate over multiple collisions as provided by get_collider(), get_collider_shape(), get_collision_point(), and get_collision_normal() methods.

---

bool get_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_mask is enabled, given a layer_number between 1 and 32.

---

Vector2 get_collision_normal(index: int) const 

Returns the normal of one of the multiple collisions at index of the intersecting object.

---

Vector2 get_collision_point(index: int) const 

Returns the collision point of one of the multiple collisions at index where the shape intersects the colliding object.

Note: This point is in the global coordinate system.

---

bool is_colliding() const 

Returns whether any object is intersecting with the shape's vector (considering the vector length).

---

void remove_exception(node: CollisionObject2D) 

Removes a collision exception so the shape does report collisions with the specified node.

---

void remove_exception_rid(rid: RID) 

Removes a collision exception so the shape does report collisions with the specified RID.

---

void set_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_mask, given a layer_number between 1 and 32.
# ShapeCast3D

Inherits: Node3D < Node < Object

A 3D shape that sweeps a region of space to detect CollisionObject3Ds.

## Description

Shape casting allows to detect collision objects by sweeping its shape along the cast direction determined by target_position. This is similar to RayCast3D, but it allows for sweeping a region of space, rather than just a straight line. ShapeCast3D can detect multiple collision objects. It is useful for things like wide laser beams or snapping a simple shape to a floor.

Immediate collision overlaps can be done with the target_position set to Vector3(0, 0, 0) and by calling force_shapecast_update() within the same physics frame. This helps to overcome some limitations of Area3D when used as an instantaneous detection area, as collision information isn't immediately available to it.

Note: Shape casting is more computationally expensive than ray casting.

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 1
Array | collision_result | []
Color | debug_shape_custom_color | Color(0, 0, 0, 1)
bool | enabled | true
bool | exclude_parent | true
float | margin | 0.0
int | max_results | 32
Shape3D | shape |
Vector3 | target_position | Vector3(0, -1, 0)

## Methods

void | add_exception(node: CollisionObject3D)
void | add_exception_rid(rid: RID)
void | clear_exceptions()
void | force_shapecast_update()
float | get_closest_collision_safe_fraction() const
float | get_closest_collision_unsafe_fraction() const
Object | get_collider(index: int) const
RID | get_collider_rid(index: int) const
int | get_collider_shape(index: int) const
int | get_collision_count() const
bool | get_collision_mask_value(layer_number: int) const
Vector3 | get_collision_normal(index: int) const
Vector3 | get_collision_point(index: int) const
bool | is_colliding() const
void | remove_exception(node: CollisionObject3D)
void | remove_exception_rid(rid: RID)
void | resource_changed(resource: Resource)
void | set_collision_mask_value(layer_number: int, value: bool)

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, collisions with Area3Ds will be reported.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, collisions with PhysicsBody3Ds will be reported.

---

int collision_mask = 1 

- void set_collision_mask(value: int)
- int get_collision_mask()

The shape's collision mask. Only objects in at least one collision layer enabled in the mask will be detected. See Collision layers and masks in the documentation for more information.

---

Array collision_result = [] 

- Array get_collision_result()

Returns the complete collision information from the collision sweep. The data returned is the same as in the PhysicsDirectSpaceState3D.get_rest_info() method.

---

Color debug_shape_custom_color = Color(0, 0, 0, 1) 

- void set_debug_shape_custom_color(value: Color)
- Color get_debug_shape_custom_color()

The custom color to use to draw the shape in the editor and at run-time if Visible Collision Shapes is enabled in the Debug menu. This color will be highlighted at run-time if the ShapeCast3D is colliding with something.

If set to Color(0.0, 0.0, 0.0) (by default), the color set in ProjectSettings.debug/shapes/collision/shape_color is used.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

If true, collisions will be reported.

---

bool exclude_parent = true 

- void set_exclude_parent_body(value: bool)
- bool get_exclude_parent_body()

If true, the parent node will be excluded from collision detection.

---

float margin = 0.0 

- void set_margin(value: float)
- float get_margin()

The collision margin for the shape. A larger margin helps detecting collisions more consistently, at the cost of precision.

---

int max_results = 32 

- void set_max_results(value: int)
- int get_max_results()

The number of intersections can be limited with this parameter, to reduce the processing time.

---

Shape3D shape 

- void set_shape(value: Shape3D)
- Shape3D get_shape()

The shape to be used for collision queries.

---

Vector3 target_position = Vector3(0, -1, 0) 

- void set_target_position(value: Vector3)
- Vector3 get_target_position()

The shape's destination point, relative to this node's Node3D.position.

---

## Method Descriptions

void add_exception(node: CollisionObject3D) 

Adds a collision exception so the shape does not report collisions with the specified node.

---

void add_exception_rid(rid: RID) 

Adds a collision exception so the shape does not report collisions with the specified RID.

---

void clear_exceptions() 

Removes all collision exceptions for this shape.

---

void force_shapecast_update() 

Updates the collision information for the shape immediately, without waiting for the next _physics_process call. Use this method, for example, when the shape or its parent has changed state.

Note: Setting enabled to true is not required for this to work.

---

float get_closest_collision_safe_fraction() const 

Returns the fraction from this cast's origin to its target_position of how far the shape can move without triggering a collision, as a value between 0.0 and 1.0.

---

float get_closest_collision_unsafe_fraction() const 

Returns the fraction from this cast's origin to its target_position of how far the shape must move to trigger a collision, as a value between 0.0 and 1.0.

In ideal conditions this would be the same as get_closest_collision_safe_fraction(), however shape casting is calculated in discrete steps, so the precise point of collision can occur between two calculated positions.

---

Object get_collider(index: int) const 

Returns the collided Object of one of the multiple collisions at index, or null if no object is intersecting the shape (i.e. is_colliding() returns false).

---

RID get_collider_rid(index: int) const 

Returns the RID of the collided object of one of the multiple collisions at index.

---

int get_collider_shape(index: int) const 

Returns the shape ID of the colliding shape of one of the multiple collisions at index, or 0 if no object is intersecting the shape (i.e. is_colliding() returns false).

---

int get_collision_count() const 

The number of collisions detected at the point of impact. Use this to iterate over multiple collisions as provided by get_collider(), get_collider_shape(), get_collision_point(), and get_collision_normal() methods.

---

bool get_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_mask is enabled, given a layer_number between 1 and 32.

---

Vector3 get_collision_normal(index: int) const 

Returns the normal of one of the multiple collisions at index of the intersecting object.

---

Vector3 get_collision_point(index: int) const 

Returns the collision point of one of the multiple collisions at index where the shape intersects the colliding object.

Note: This point is in the global coordinate system.

---

bool is_colliding() const 

Returns whether any object is intersecting with the shape's vector (considering the vector length).

---

void remove_exception(node: CollisionObject3D) 

Removes a collision exception so the shape does report collisions with the specified node.

---

void remove_exception_rid(rid: RID) 

Removes a collision exception so the shape does report collisions with the specified RID.

---

void resource_changed(resource: Resource) 

Deprecated: Use Resource.changed instead.

This method does nothing.

---

void set_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_mask, given a layer_number between 1 and 32.
# Skeleton2D

Inherits: Node2D < CanvasItem < Node < Object

The parent of a hierarchy of Bone2Ds, used to create a 2D skeletal animation.

## Description

Skeleton2D parents a hierarchy of Bone2D nodes. It holds a reference to each Bone2D's rest pose and acts as a single point of access to its bones.

To set up different types of inverse kinematics for the given Skeleton2D, a SkeletonModificationStack2D should be created. The inverse kinematics be applied by increasing SkeletonModificationStack2D.modification_count and creating the desired number of modifications.

## Tutorials

- 2D skeletons

## Methods

void | execute_modifications(delta: float, execution_mode: int)
Bone2D | get_bone(idx: int)
int | get_bone_count() const
Transform2D | get_bone_local_pose_override(bone_idx: int)
SkeletonModificationStack2D | get_modification_stack() const
RID | get_skeleton() const
void | set_bone_local_pose_override(bone_idx: int, override_pose: Transform2D, strength: float, persistent: bool)
void | set_modification_stack(modification_stack: SkeletonModificationStack2D)

---

## Signals

bone_setup_changed() 

Emitted when the Bone2D setup attached to this skeletons changes. This is primarily used internally within the skeleton.

---

## Method Descriptions

void execute_modifications(delta: float, execution_mode: int) 

Executes all the modifications on the SkeletonModificationStack2D, if the Skeleton2D has one assigned.

---

Bone2D get_bone(idx: int) 

Returns a Bone2D from the node hierarchy parented by Skeleton2D. The object to return is identified by the parameter idx. Bones are indexed by descending the node hierarchy from top to bottom, adding the children of each branch before moving to the next sibling.

---

int get_bone_count() const 

Returns the number of Bone2D nodes in the node hierarchy parented by Skeleton2D.

---

Transform2D get_bone_local_pose_override(bone_idx: int) 

Returns the local pose override transform for bone_idx.

---

SkeletonModificationStack2D get_modification_stack() const 

Returns the SkeletonModificationStack2D attached to this skeleton, if one exists.

---

RID get_skeleton() const 

Returns the RID of a Skeleton2D instance.

---

void set_bone_local_pose_override(bone_idx: int, override_pose: Transform2D, strength: float, persistent: bool) 

Sets the local pose transform, override_pose, for the bone at bone_idx.

strength is the interpolation strength that will be used when applying the pose, and persistent determines if the applied pose will remain.

Note: The pose transform needs to be a local transform relative to the Bone2D node at bone_idx!

---

void set_modification_stack(modification_stack: SkeletonModificationStack2D) 

Sets the SkeletonModificationStack2D attached to this skeleton.
# Skeleton3D

Inherits: Node3D < Node < Object

A node containing a bone hierarchy, used to create a 3D skeletal animation.

## Description

Skeleton3D provides an interface for managing a hierarchy of bones, including pose, rest and animation (see Animation). It can also use ragdoll physics.

The overall transform of a bone with respect to the skeleton is determined by bone pose. Bone rest defines the initial transform of the bone pose.

Note that "global pose" below refers to the overall transform of the bone with respect to skeleton, so it is not the actual global/world transform of the bone.

## Tutorials

- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

bool | animate_physical_bones | true
ModifierCallbackModeProcess | modifier_callback_mode_process | 1
float | motion_scale | 1.0
bool | show_rest_only | false

## Methods

int | add_bone(name: String)
void | advance(delta: float)
void | clear_bones()
void | clear_bones_global_pose_override()
Skin | create_skin_from_rest_transforms()
int | find_bone(name: String) const
void | force_update_all_bone_transforms()
void | force_update_bone_child_transform(bone_idx: int)
PackedInt32Array | get_bone_children(bone_idx: int) const
int | get_bone_count() const
Transform3D | get_bone_global_pose(bone_idx: int) const
Transform3D | get_bone_global_pose_no_override(bone_idx: int) const
Transform3D | get_bone_global_pose_override(bone_idx: int) const
Transform3D | get_bone_global_rest(bone_idx: int) const
Variant | get_bone_meta(bone_idx: int, key: StringName) const
Array[StringName] | get_bone_meta_list(bone_idx: int) const
String | get_bone_name(bone_idx: int) const
int | get_bone_parent(bone_idx: int) const
Transform3D | get_bone_pose(bone_idx: int) const
Vector3 | get_bone_pose_position(bone_idx: int) const
Quaternion | get_bone_pose_rotation(bone_idx: int) const
Vector3 | get_bone_pose_scale(bone_idx: int) const
Transform3D | get_bone_rest(bone_idx: int) const
StringName | get_concatenated_bone_names() const
PackedInt32Array | get_parentless_bones() const
int | get_version() const
bool | has_bone_meta(bone_idx: int, key: StringName) const
bool | is_bone_enabled(bone_idx: int) const
void | localize_rests()
void | physical_bones_add_collision_exception(exception: RID)
void | physical_bones_remove_collision_exception(exception: RID)
void | physical_bones_start_simulation(bones: Array[StringName] = [])
void | physical_bones_stop_simulation()
SkinReference | register_skin(skin: Skin)
void | reset_bone_pose(bone_idx: int)
void | reset_bone_poses()
void | set_bone_enabled(bone_idx: int, enabled: bool = true)
void | set_bone_global_pose(bone_idx: int, pose: Transform3D)
void | set_bone_global_pose_override(bone_idx: int, pose: Transform3D, amount: float, persistent: bool = false)
void | set_bone_meta(bone_idx: int, key: StringName, value: Variant)
void | set_bone_name(bone_idx: int, name: String)
void | set_bone_parent(bone_idx: int, parent_idx: int)
void | set_bone_pose(bone_idx: int, pose: Transform3D)
void | set_bone_pose_position(bone_idx: int, position: Vector3)
void | set_bone_pose_rotation(bone_idx: int, rotation: Quaternion)
void | set_bone_pose_scale(bone_idx: int, scale: Vector3)
void | set_bone_rest(bone_idx: int, rest: Transform3D)
void | unparent_bone_and_rest(bone_idx: int)

---

## Signals

bone_enabled_changed(bone_idx: int) 

Emitted when the bone at bone_idx is toggled with set_bone_enabled(). Use is_bone_enabled() to check the new value.

---

bone_list_changed() 

Emitted when the list of bones changes, such as when calling add_bone(), set_bone_parent(), unparent_bone_and_rest(), or clear_bones().

---

pose_updated() 

Emitted when the pose is updated.

Note: During the update process, this signal is not fired, so modification by SkeletonModifier3D is not detected.

---

rest_updated() 

Emitted when the rest is updated.

---

show_rest_only_changed() 

Emitted when the value of show_rest_only changes.

---

skeleton_updated() 

Emitted when the final pose has been calculated will be applied to the skin in the update process.

This means that all SkeletonModifier3D processing is complete. In order to detect the completion of the processing of each SkeletonModifier3D, use SkeletonModifier3D.modification_processed.

---

## Enumerations

enum ModifierCallbackModeProcess
ModifierCallbackModeProcess MODIFIER_CALLBACK_MODE_PROCESS_PHYSICS = 0

Set a flag to process modification during physics frames (see Node.NOTIFICATION_INTERNAL_PHYSICS_PROCESS).

ModifierCallbackModeProcess MODIFIER_CALLBACK_MODE_PROCESS_IDLE = 1

Set a flag to process modification during process frames (see Node.NOTIFICATION_INTERNAL_PROCESS).

ModifierCallbackModeProcess MODIFIER_CALLBACK_MODE_PROCESS_MANUAL = 2

Do not process modification. Use advance() to process the modification manually.

---

## Constants

NOTIFICATION_UPDATE_SKELETON = 50 

Notification received when this skeleton's pose needs to be updated. In that case, this is called only once per frame in a deferred process.

---

## Property Descriptions

bool animate_physical_bones = true 

- void set_animate_physical_bones(value: bool)
- bool get_animate_physical_bones()

Deprecated: This property may be changed or removed in future versions.

If you follow the recommended workflow and explicitly have PhysicalBoneSimulator3D as a child of Skeleton3D, you can control whether it is affected by raycasting without running physical_bones_start_simulation(), by its SkeletonModifier3D.active.

However, for old (deprecated) configurations, Skeleton3D has an internal virtual PhysicalBoneSimulator3D for compatibility. This property controls the internal virtual PhysicalBoneSimulator3D's SkeletonModifier3D.active.

---

ModifierCallbackModeProcess modifier_callback_mode_process = 1 

- void set_modifier_callback_mode_process(value: ModifierCallbackModeProcess)
- ModifierCallbackModeProcess get_modifier_callback_mode_process()

Sets the processing timing for the Modifier.

---

float motion_scale = 1.0 

- void set_motion_scale(value: float)
- float get_motion_scale()

Multiplies the 3D position track animation.

Note: Unless this value is 1.0, the key value in animation will not match the actual position value.

---

bool show_rest_only = false 

- void set_show_rest_only(value: bool)
- bool is_show_rest_only()

If true, forces the bones in their default rest pose, regardless of their values. In the editor, this also prevents the bones from being edited.

---

## Method Descriptions

int add_bone(name: String) 

Adds a new bone with the given name. Returns the new bone's index, or -1 if this method fails.

Note: Bone names should be unique, non empty, and cannot include the : and / characters.

---

void advance(delta: float) 

Manually advance the child SkeletonModifier3Ds by the specified time (in seconds).

Note: The delta is temporarily accumulated in the Skeleton3D, and the deferred process uses the accumulated value to process the modification.

---

void clear_bones() 

Clear all the bones in this skeleton.

---

void clear_bones_global_pose_override() 

Deprecated: This method may be changed or removed in future versions.

Removes the global pose override on all bones in the skeleton.

---

Skin create_skin_from_rest_transforms() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int find_bone(name: String) const 

Returns the bone index that matches name as its name. Returns -1 if no bone with this name exists.

---

void force_update_all_bone_transforms() 

Deprecated: This method should only be called internally.

Force updates the bone transforms/poses for all bones in the skeleton.

---

void force_update_bone_child_transform(bone_idx: int) 

Force updates the bone transform for the bone at bone_idx and all of its children.

---

PackedInt32Array get_bone_children(bone_idx: int) const 

Returns an array containing the bone indexes of all the child node of the passed in bone, bone_idx.

---

int get_bone_count() const 

Returns the number of bones in the skeleton.

---

Transform3D get_bone_global_pose(bone_idx: int) const 

Returns the overall transform of the specified bone, with respect to the skeleton. Being relative to the skeleton frame, this is not the actual "global" transform of the bone.

Note: This is the global pose you set to the skeleton in the process, the final global pose can get overridden by modifiers in the deferred process, if you want to access the final global pose, use SkeletonModifier3D.modification_processed.

---

Transform3D get_bone_global_pose_no_override(bone_idx: int) const 

Deprecated: This method may be changed or removed in future versions.

Returns the overall transform of the specified bone, with respect to the skeleton, but without any global pose overrides. Being relative to the skeleton frame, this is not the actual "global" transform of the bone.

---

Transform3D get_bone_global_pose_override(bone_idx: int) const 

Deprecated: This method may be changed or removed in future versions.

Returns the global pose override transform for bone_idx.

---

Transform3D get_bone_global_rest(bone_idx: int) const 

Returns the global rest transform for bone_idx.

---

Variant get_bone_meta(bone_idx: int, key: StringName) const 

Returns the metadata with the given key for the bone at index bone_idx.

---

Array[StringName] get_bone_meta_list(bone_idx: int) const 

Returns the list of all metadata keys for the bone at index bone_idx.

---

String get_bone_name(bone_idx: int) const 

Returns the name of the bone at index bone_idx.

---

int get_bone_parent(bone_idx: int) const 

Returns the bone index which is the parent of the bone at bone_idx. If -1, then bone has no parent.

Note: The parent bone returned will always be less than bone_idx.

---

Transform3D get_bone_pose(bone_idx: int) const 

Returns the pose transform of the specified bone.

Note: This is the pose you set to the skeleton in the process, the final pose can get overridden by modifiers in the deferred process, if you want to access the final pose, use SkeletonModifier3D.modification_processed.

---

Vector3 get_bone_pose_position(bone_idx: int) const 

Returns the pose position of the bone at bone_idx. The returned Vector3 is in the local coordinate space of the Skeleton3D node.

---

Quaternion get_bone_pose_rotation(bone_idx: int) const 

Returns the pose rotation of the bone at bone_idx. The returned Quaternion is local to the bone with respect to the rotation of any parent bones.

---

Vector3 get_bone_pose_scale(bone_idx: int) const 

Returns the pose scale of the bone at bone_idx.

---

Transform3D get_bone_rest(bone_idx: int) const 

Returns the rest transform for a bone bone_idx.

---

StringName get_concatenated_bone_names() const 

Returns all bone names concatenated with commas (,) as a single StringName.

It is useful to set it as a hint for the enum property.

---

PackedInt32Array get_parentless_bones() const 

Returns an array with all of the bones that are parentless. Another way to look at this is that it returns the indexes of all the bones that are not dependent or modified by other bones in the Skeleton.

---

int get_version() const 

Returns the number of times the bone hierarchy has changed within this skeleton, including renames.

The Skeleton version is not serialized: only use within a single instance of Skeleton3D.

Use for invalidating caches in IK solvers and other nodes which process bones.

---

bool has_bone_meta(bone_idx: int, key: StringName) const 

Returns true if the bone at index bone_idx has metadata with the given key.

---

bool is_bone_enabled(bone_idx: int) const 

Returns whether the bone pose for the bone at bone_idx is enabled.

---

void localize_rests() 

Returns all bones in the skeleton to their rest poses.

---

void physical_bones_add_collision_exception(exception: RID) 

Deprecated: This method may be changed or removed in future versions.

Adds a collision exception to the physical bone.

Works just like the RigidBody3D node.

---

void physical_bones_remove_collision_exception(exception: RID) 

Deprecated: This method may be changed or removed in future versions.

Removes a collision exception to the physical bone.

Works just like the RigidBody3D node.

---

void physical_bones_start_simulation(bones: Array[StringName] = []) 

Deprecated: This method may be changed or removed in future versions.

Tells the PhysicalBone3D nodes in the Skeleton to start simulating and reacting to the physics world.

Optionally, a list of bone names can be passed-in, allowing only the passed-in bones to be simulated.

---

void physical_bones_stop_simulation() 

Deprecated: This method may be changed or removed in future versions.

Tells the PhysicalBone3D nodes in the Skeleton to stop simulating.

---

SkinReference register_skin(skin: Skin) 

Binds the given Skin to the Skeleton.

---

void reset_bone_pose(bone_idx: int) 

Sets the bone pose to rest for bone_idx.

---

void reset_bone_poses() 

Sets all bone poses to rests.

---

void set_bone_enabled(bone_idx: int, enabled: bool = true) 

Disables the pose for the bone at bone_idx if false, enables the bone pose if true.

---

void set_bone_global_pose(bone_idx: int, pose: Transform3D) 

Sets the global pose transform, pose, for the bone at bone_idx.

Note: If other bone poses have been changed, this method executes a dirty poses recalculation and will cause performance to deteriorate. If you know that multiple global poses will be applied, consider using set_bone_pose() with precalculation.

---

void set_bone_global_pose_override(bone_idx: int, pose: Transform3D, amount: float, persistent: bool = false) 

Deprecated: This method may be changed or removed in future versions.

Sets the global pose transform, pose, for the bone at bone_idx.

amount is the interpolation strength that will be used when applying the pose, and persistent determines if the applied pose will remain.

Note: The pose transform needs to be a global pose! To convert a world transform from a Node3D to a global bone pose, multiply the Transform3D.affine_inverse() of the node's Node3D.global_transform by the desired world transform.

---

void set_bone_meta(bone_idx: int, key: StringName, value: Variant) 

Sets the metadata with the given key to value for the bone at index bone_idx.

---

void set_bone_name(bone_idx: int, name: String) 

Sets the bone name, name, for the bone at bone_idx.

---

void set_bone_parent(bone_idx: int, parent_idx: int) 

Sets the bone index parent_idx as the parent of the bone at bone_idx. If -1, then bone has no parent.

Note: parent_idx must be less than bone_idx.

---

void set_bone_pose(bone_idx: int, pose: Transform3D) 

Sets the pose transform, pose, for the bone at bone_idx.

---

void set_bone_pose_position(bone_idx: int, position: Vector3) 

Sets the pose position of the bone at bone_idx to position. position is a Vector3 describing a position local to the Skeleton3D node.

---

void set_bone_pose_rotation(bone_idx: int, rotation: Quaternion) 

Sets the pose rotation of the bone at bone_idx to rotation. rotation is a Quaternion describing a rotation in the bone's local coordinate space with respect to the rotation of any parent bones.

---

void set_bone_pose_scale(bone_idx: int, scale: Vector3) 

Sets the pose scale of the bone at bone_idx to scale.

---

void set_bone_rest(bone_idx: int, rest: Transform3D) 

Sets the rest transform for bone bone_idx.

---

void unparent_bone_and_rest(bone_idx: int) 

Unparents the bone at bone_idx and sets its rest position to that of its parent prior to being reset.
# SkeletonIK3D

Deprecated: This class may be changed or removed in future versions.

Inherits: SkeletonModifier3D < Node3D < Node < Object

A node used to rotate all bones of a Skeleton3D bone chain a way that places the end bone at a desired 3D position.

## Description

SkeletonIK3D is used to rotate all bones of a Skeleton3D bone chain a way that places the end bone at a desired 3D position. A typical scenario for IK in games is to place a character's feet on the ground or a character's hands on a currently held object. SkeletonIK uses FabrikInverseKinematic internally to solve the bone chain and applies the results to the Skeleton3D bones_global_pose_override property for all affected bones in the chain. If fully applied, this overwrites any bone transform from Animations or bone custom poses set by users. The applied amount can be controlled with the SkeletonModifier3D.influence property.

```gdscript
# Apply IK effect automatically on every new frame (not the current)
skeleton_ik_node.start()
# Apply IK effect only on the current frame
skeleton_ik_node.start(true)
# Stop IK effect and reset bones_global_pose_override on Skeleton
skeleton_ik_node.stop()
# Apply full IK effect
skeleton_ik_node.set_influence(1.0)
# Apply half IK effect
skeleton_ik_node.set_influence(0.5)
# Apply zero IK effect (a value at or below 0.01 also removes bones_global_pose_override on Skeleton)
skeleton_ik_node.set_influence(0.0)
```

## Properties

float | interpolation |
Vector3 | magnet | Vector3(0, 0, 0)
int | max_iterations | 10
float | min_distance | 0.01
bool | override_tip_basis | true
StringName | root_bone | &""
Transform3D | target | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)
NodePath | target_node | NodePath("")
StringName | tip_bone | &""
bool | use_magnet | false

## Methods

Skeleton3D | get_parent_skeleton() const
bool | is_running()
void | start(one_time: bool = false)
void | stop()

---

## Property Descriptions

float interpolation 

- void set_interpolation(value: float)
- float get_interpolation()

Deprecated: Use SkeletonModifier3D.influence instead.

Interpolation value for how much the IK results are applied to the current skeleton bone chain. A value of 1.0 will overwrite all skeleton bone transforms completely while a value of 0.0 will visually disable the SkeletonIK.

---

Vector3 magnet = Vector3(0, 0, 0) 

- void set_magnet_position(value: Vector3)
- Vector3 get_magnet_position()

Secondary target position (first is target property or target_node) for the IK chain. Use magnet position (pole target) to control the bending of the IK chain. Only works if the bone chain has more than 2 bones. The middle chain bone position will be linearly interpolated with the magnet position.

---

int max_iterations = 10 

- void set_max_iterations(value: int)
- int get_max_iterations()

Number of iteration loops used by the IK solver to produce more accurate (and elegant) bone chain results.

---

float min_distance = 0.01 

- void set_min_distance(value: float)
- float get_min_distance()

The minimum distance between bone and goal target. If the distance is below this value, the IK solver stops further iterations.

---

bool override_tip_basis = true 

- void set_override_tip_basis(value: bool)
- bool is_override_tip_basis()

If true overwrites the rotation of the tip bone with the rotation of the target (or target_node if defined).

---

StringName root_bone = &"" 

- void set_root_bone(value: StringName)
- StringName get_root_bone()

The name of the current root bone, the first bone in the IK chain.

---

Transform3D target = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_target_transform(value: Transform3D)
- Transform3D get_target_transform()

First target of the IK chain where the tip bone is placed and, if override_tip_basis is true, how the tip bone is rotated. If a target_node path is available the nodes transform is used instead and this property is ignored.

---

NodePath target_node = NodePath("") 

- void set_target_node(value: NodePath)
- NodePath get_target_node()

Target node NodePath for the IK chain. If available, the node's current Transform3D is used instead of the target property.

---

StringName tip_bone = &"" 

- void set_tip_bone(value: StringName)
- StringName get_tip_bone()

The name of the current tip bone, the last bone in the IK chain placed at the target transform (or target_node if defined).

---

bool use_magnet = false 

- void set_use_magnet(value: bool)
- bool is_using_magnet()

If true, instructs the IK solver to consider the secondary magnet target (pole target) when calculating the bone chain. Use the magnet position (pole target) to control the bending of the IK chain.

---

## Method Descriptions

Skeleton3D get_parent_skeleton() const 

Returns the parent Skeleton3D node that was present when SkeletonIK entered the scene tree. Returns null if the parent node was not a Skeleton3D node when SkeletonIK3D entered the scene tree.

---

bool is_running() 

Returns true if SkeletonIK is applying IK effects on continues frames to the Skeleton3D bones. Returns false if SkeletonIK is stopped or start() was used with the one_time parameter set to true.

---

void start(one_time: bool = false) 

Starts applying IK effects on each frame to the Skeleton3D bones but will only take effect starting on the next frame. If one_time is true, this will take effect immediately but also reset on the next frame.

---

void stop() 

Stops applying IK effects on each frame to the Skeleton3D bones and also calls Skeleton3D.clear_bones_global_pose_override() to remove existing overrides on all bones.
# SkeletonModifier3D

Inherits: Node3D < Node < Object

Inherited By: BoneConstraint3D, BoneTwistDisperser3D, IKModifier3D, LimitAngularVelocityModifier3D, LookAtModifier3D, ModifierBoneTarget3D, PhysicalBoneSimulator3D, RetargetModifier3D, SkeletonIK3D, SpringBoneSimulator3D, XRBodyModifier3D, XRHandModifier3D

A node that may modify a Skeleton3D's bones.

## Description

SkeletonModifier3D retrieves a target Skeleton3D by having a Skeleton3D parent.

If there is an AnimationMixer, a modification always performs after playback process of the AnimationMixer.

This node should be used to implement custom IK solvers, constraints, or skeleton physics.

## Tutorials

- Design of the Skeleton Modifier 3D [https://godotengine.org/article/design-of-the-skeleton-modifier-3d/]

## Properties

bool | active | true
float | influence | 1.0

## Methods

void | _process_modification() virtual
void | _process_modification_with_delta(delta: float) virtual
void | _skeleton_changed(old_skeleton: Skeleton3D, new_skeleton: Skeleton3D) virtual
void | _validate_bone_names() virtual
Skeleton3D | get_skeleton() const

---

## Signals

modification_processed() 

Notifies when the modification have been finished.

Note: If you want to get the modified bone pose by the modifier, you must use Skeleton3D.get_bone_pose() or Skeleton3D.get_bone_global_pose() at the moment this signal is fired.

---

## Enumerations

enum BoneAxis
BoneAxis BONE_AXIS_PLUS_X = 0

Enumerated value for the +X axis.

BoneAxis BONE_AXIS_MINUS_X = 1

Enumerated value for the -X axis.

BoneAxis BONE_AXIS_PLUS_Y = 2

Enumerated value for the +Y axis.

BoneAxis BONE_AXIS_MINUS_Y = 3

Enumerated value for the -Y axis.

BoneAxis BONE_AXIS_PLUS_Z = 4

Enumerated value for the +Z axis.

BoneAxis BONE_AXIS_MINUS_Z = 5

Enumerated value for the -Z axis.

---

enum BoneDirection
BoneDirection BONE_DIRECTION_PLUS_X = 0

Enumerated value for the +X axis.

BoneDirection BONE_DIRECTION_MINUS_X = 1

Enumerated value for the -X axis.

BoneDirection BONE_DIRECTION_PLUS_Y = 2

Enumerated value for the +Y axis.

BoneDirection BONE_DIRECTION_MINUS_Y = 3

Enumerated value for the -Y axis.

BoneDirection BONE_DIRECTION_PLUS_Z = 4

Enumerated value for the +Z axis.

BoneDirection BONE_DIRECTION_MINUS_Z = 5

Enumerated value for the -Z axis.

BoneDirection BONE_DIRECTION_FROM_PARENT = 6

Enumerated value for the axis from a parent bone to the child bone.

---

enum SecondaryDirection
SecondaryDirection SECONDARY_DIRECTION_NONE = 0

Enumerated value for the case when the axis is undefined.

SecondaryDirection SECONDARY_DIRECTION_PLUS_X = 1

Enumerated value for the +X axis.

SecondaryDirection SECONDARY_DIRECTION_MINUS_X = 2

Enumerated value for the -X axis.

SecondaryDirection SECONDARY_DIRECTION_PLUS_Y = 3

Enumerated value for the +Y axis.

SecondaryDirection SECONDARY_DIRECTION_MINUS_Y = 4

Enumerated value for the -Y axis.

SecondaryDirection SECONDARY_DIRECTION_PLUS_Z = 5

Enumerated value for the +Z axis.

SecondaryDirection SECONDARY_DIRECTION_MINUS_Z = 6

Enumerated value for the -Z axis.

SecondaryDirection SECONDARY_DIRECTION_CUSTOM = 7

Enumerated value for an optional axis.

---

enum RotationAxis
RotationAxis ROTATION_AXIS_X = 0

Enumerated value for the rotation of the X axis.

RotationAxis ROTATION_AXIS_Y = 1

Enumerated value for the rotation of the Y axis.

RotationAxis ROTATION_AXIS_Z = 2

Enumerated value for the rotation of the Z axis.

RotationAxis ROTATION_AXIS_ALL = 3

Enumerated value for the unconstrained rotation.

RotationAxis ROTATION_AXIS_CUSTOM = 4

Enumerated value for an optional rotation axis.

---

## Property Descriptions

bool active = true 

- void set_active(value: bool)
- bool is_active()

If true, the SkeletonModifier3D will be processing.

---

float influence = 1.0 

- void set_influence(value: float)
- float get_influence()

Sets the influence of the modification.

Note: This value is used by Skeleton3D to blend, so the SkeletonModifier3D should always apply only 100% of the result without interpolation.

---

## Method Descriptions

void _process_modification() virtual 

Deprecated: Use _process_modification_with_delta() instead.

Override this virtual method to implement a custom skeleton modifier. You should do things like get the Skeleton3D's current pose and apply the pose here.

_process_modification() must not apply influence to bone poses because the Skeleton3D automatically applies influence to all bone poses set by the modifier.

---

void _process_modification_with_delta(delta: float) virtual 

Override this virtual method to implement a custom skeleton modifier. You should do things like get the Skeleton3D's current pose and apply the pose here.

_process_modification_with_delta() must not apply influence to bone poses because the Skeleton3D automatically applies influence to all bone poses set by the modifier.

delta is passed from parent Skeleton3D. See also Skeleton3D.advance().

Note: This method may be called outside Node._process() and Node._physics_process() with delta is 0.0, since the modification should be processed immediately after initialization of the Skeleton3D.

---

void _skeleton_changed(old_skeleton: Skeleton3D, new_skeleton: Skeleton3D) virtual 

Called when the skeleton is changed.

---

void _validate_bone_names() virtual 

Called when bone names and indices need to be validated, such as when entering the scene tree or changing skeleton.

---

Skeleton3D get_skeleton() const 

Returns the parent Skeleton3D node if it exists. Otherwise, returns null.
# Slider

Inherits: Range < Control < CanvasItem < Node < Object

Inherited By: HSlider, VSlider

Abstract base class for sliders.

## Description

Abstract base class for sliders, used to adjust a value by moving a grabber along a horizontal or vertical axis. Sliders are Range-based controls.

## Properties

bool | editable | true
FocusMode | focus_mode | 2 (overrides Control)
bool | scrollable | true
float | step | 1.0 (overrides Range)
int | tick_count | 0
bool | ticks_on_borders | false
TickPosition | ticks_position | 0

## Theme Properties

int | center_grabber | 0
int | grabber_offset | 0
int | tick_offset | 0
Texture2D | grabber |
Texture2D | grabber_disabled |
Texture2D | grabber_highlight |
Texture2D | tick |
StyleBox | grabber_area |
StyleBox | grabber_area_highlight |
StyleBox | slider |

---

## Signals

drag_ended(value_changed: bool) 

Emitted when the grabber stops being dragged. If value_changed is true, Range.value is different from the value when the dragging was started.

---

drag_started() 

Emitted when the grabber starts being dragged. This is emitted before the corresponding Range.value_changed signal.

---

## Enumerations

enum TickPosition
TickPosition TICK_POSITION_BOTTOM_RIGHT = 0

Places the ticks at the bottom of the HSlider, or right of the VSlider.

TickPosition TICK_POSITION_TOP_LEFT = 1

Places the ticks at the top of the HSlider, or left of the VSlider.

TickPosition TICK_POSITION_BOTH = 2

Places the ticks at the both sides of the slider.

TickPosition TICK_POSITION_CENTER = 3

Places the ticks at the center of the slider.

---

## Property Descriptions

bool editable = true 

- void set_editable(value: bool)
- bool is_editable()

If true, the slider can be interacted with. If false, the value can be changed only by code.

---

bool scrollable = true 

- void set_scrollable(value: bool)
- bool is_scrollable()

If true, the value can be changed using the mouse wheel.

---

int tick_count = 0 

- void set_ticks(value: int)
- int get_ticks()

Number of ticks displayed on the slider, including border ticks. Ticks are uniformly-distributed value markers.

---

bool ticks_on_borders = false 

- void set_ticks_on_borders(value: bool)
- bool get_ticks_on_borders()

If true, the slider will display ticks for minimum and maximum values.

---

TickPosition ticks_position = 0 

- void set_ticks_position(value: TickPosition)
- TickPosition get_ticks_position()

Sets the position of the ticks. See TickPosition for details.

---

## Theme Property Descriptions

int center_grabber = 0 

Boolean constant. If 1, the grabber texture size will be ignored and it will fit within slider's bounds based only on its center position.

---

int grabber_offset = 0 

Vertical or horizontal offset of the grabber.

---

int tick_offset = 0 

Vertical or horizontal offset of the ticks. The offset is reversed for top or left ticks.

---

Texture2D grabber 

The texture for the grabber (the draggable element).

---

Texture2D grabber_disabled 

The texture for the grabber when it's disabled.

---

Texture2D grabber_highlight 

The texture for the grabber when it's focused.

---

Texture2D tick 

The texture for the ticks, visible when tick_count is greater than 0.

---

StyleBox grabber_area 

The background of the area to the left or bottom of the grabber.

---

StyleBox grabber_area_highlight 

The background of the area to the left or bottom of the grabber that displays when it's being hovered or focused.

---

StyleBox slider 

The background for the whole slider. Affects the height or width of the grabber_area.
# SliderJoint3D

Inherits: Joint3D < Node3D < Node < Object

A physics joint that restricts the movement of a 3D physics body along an axis relative to another physics body.

## Description

A physics joint that restricts the movement of a 3D physics body along an axis relative to another physics body. For example, Body A could be a StaticBody3D representing a piston base, while Body B could be a RigidBody3D representing the piston head, moving up and down.

## Properties

float | angular_limit/damping | 0.0
float | angular_limit/lower_angle | 0.0
float | angular_limit/restitution | 0.7
float | angular_limit/softness | 1.0
float | angular_limit/upper_angle | 0.0
float | angular_motion/damping | 1.0
float | angular_motion/restitution | 0.7
float | angular_motion/softness | 1.0
float | angular_ortho/damping | 1.0
float | angular_ortho/restitution | 0.7
float | angular_ortho/softness | 1.0
float | linear_limit/damping | 1.0
float | linear_limit/lower_distance | -1.0
float | linear_limit/restitution | 0.7
float | linear_limit/softness | 1.0
float | linear_limit/upper_distance | 1.0
float | linear_motion/damping | 0.0
float | linear_motion/restitution | 0.7
float | linear_motion/softness | 1.0
float | linear_ortho/damping | 1.0
float | linear_ortho/restitution | 0.7
float | linear_ortho/softness | 1.0

## Methods

float | get_param(param: Param) const
void | set_param(param: Param, value: float)

---

## Enumerations

enum Param
Param PARAM_LINEAR_LIMIT_UPPER = 0

Constant for accessing linear_limit/upper_distance. The maximum difference between the pivot points on their X axis before damping happens.

Param PARAM_LINEAR_LIMIT_LOWER = 1

Constant for accessing linear_limit/lower_distance. The minimum difference between the pivot points on their X axis before damping happens.

Param PARAM_LINEAR_LIMIT_SOFTNESS = 2

Constant for accessing linear_limit/softness. A factor applied to the movement across the slider axis once the limits get surpassed. The lower, the slower the movement.

Param PARAM_LINEAR_LIMIT_RESTITUTION = 3

Constant for accessing linear_limit/restitution. The amount of restitution once the limits are surpassed. The lower, the more velocity-energy gets lost.

Param PARAM_LINEAR_LIMIT_DAMPING = 4

Constant for accessing linear_limit/damping. The amount of damping once the slider limits are surpassed.

Param PARAM_LINEAR_MOTION_SOFTNESS = 5

Constant for accessing linear_motion/softness. A factor applied to the movement across the slider axis as long as the slider is in the limits. The lower, the slower the movement.

Param PARAM_LINEAR_MOTION_RESTITUTION = 6

Constant for accessing linear_motion/restitution. The amount of restitution inside the slider limits.

Param PARAM_LINEAR_MOTION_DAMPING = 7

Constant for accessing linear_motion/damping. The amount of damping inside the slider limits.

Param PARAM_LINEAR_ORTHOGONAL_SOFTNESS = 8

Constant for accessing linear_ortho/softness. A factor applied to the movement across axes orthogonal to the slider.

Param PARAM_LINEAR_ORTHOGONAL_RESTITUTION = 9

Constant for accessing linear_motion/restitution. The amount of restitution when movement is across axes orthogonal to the slider.

Param PARAM_LINEAR_ORTHOGONAL_DAMPING = 10

Constant for accessing linear_motion/damping. The amount of damping when movement is across axes orthogonal to the slider.

Param PARAM_ANGULAR_LIMIT_UPPER = 11

Constant for accessing angular_limit/upper_angle. The upper limit of rotation in the slider.

Param PARAM_ANGULAR_LIMIT_LOWER = 12

Constant for accessing angular_limit/lower_angle. The lower limit of rotation in the slider.

Param PARAM_ANGULAR_LIMIT_SOFTNESS = 13

Constant for accessing angular_limit/softness. A factor applied to the all rotation once the limit is surpassed.

Param PARAM_ANGULAR_LIMIT_RESTITUTION = 14

Constant for accessing angular_limit/restitution. The amount of restitution of the rotation when the limit is surpassed.

Param PARAM_ANGULAR_LIMIT_DAMPING = 15

Constant for accessing angular_limit/damping. The amount of damping of the rotation when the limit is surpassed.

Param PARAM_ANGULAR_MOTION_SOFTNESS = 16

Constant for accessing angular_motion/softness. A factor applied to the all rotation in the limits.

Param PARAM_ANGULAR_MOTION_RESTITUTION = 17

Constant for accessing angular_motion/restitution. The amount of restitution of the rotation in the limits.

Param PARAM_ANGULAR_MOTION_DAMPING = 18

Constant for accessing angular_motion/damping. The amount of damping of the rotation in the limits.

Param PARAM_ANGULAR_ORTHOGONAL_SOFTNESS = 19

Constant for accessing angular_ortho/softness. A factor applied to the all rotation across axes orthogonal to the slider.

Param PARAM_ANGULAR_ORTHOGONAL_RESTITUTION = 20

Constant for accessing angular_ortho/restitution. The amount of restitution of the rotation across axes orthogonal to the slider.

Param PARAM_ANGULAR_ORTHOGONAL_DAMPING = 21

Constant for accessing angular_ortho/damping. The amount of damping of the rotation across axes orthogonal to the slider.

Param PARAM_MAX = 22

Represents the size of the Param enum.

---

## Property Descriptions

float angular_limit/damping = 0.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of damping of the rotation when the limit is surpassed.

A lower damping value allows a rotation initiated by body A to travel to body B slower.

---

float angular_limit/lower_angle = 0.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The lower limit of rotation in the slider.

---

float angular_limit/restitution = 0.7 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of restitution of the rotation when the limit is surpassed.

Does not affect damping.

---

float angular_limit/softness = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

A factor applied to the all rotation once the limit is surpassed.

Makes all rotation slower when between 0 and 1.

---

float angular_limit/upper_angle = 0.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The upper limit of rotation in the slider.

---

float angular_motion/damping = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of damping of the rotation in the limits.

---

float angular_motion/restitution = 0.7 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of restitution of the rotation in the limits.

---

float angular_motion/softness = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

A factor applied to the all rotation in the limits.

---

float angular_ortho/damping = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of damping of the rotation across axes orthogonal to the slider.

---

float angular_ortho/restitution = 0.7 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of restitution of the rotation across axes orthogonal to the slider.

---

float angular_ortho/softness = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

A factor applied to the all rotation across axes orthogonal to the slider.

---

float linear_limit/damping = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of damping that happens once the limit defined by linear_limit/lower_distance and linear_limit/upper_distance is surpassed.

---

float linear_limit/lower_distance = -1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The minimum difference between the pivot points on their X axis before damping happens.

---

float linear_limit/restitution = 0.7 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of restitution once the limits are surpassed. The lower, the more velocity-energy gets lost.

---

float linear_limit/softness = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

A factor applied to the movement across the slider axis once the limits get surpassed. The lower, the slower the movement.

---

float linear_limit/upper_distance = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The maximum difference between the pivot points on their X axis before damping happens.

---

float linear_motion/damping = 0.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of damping inside the slider limits.

---

float linear_motion/restitution = 0.7 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of restitution inside the slider limits.

---

float linear_motion/softness = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

A factor applied to the movement across the slider axis as long as the slider is in the limits. The lower, the slower the movement.

---

float linear_ortho/damping = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of damping when movement is across axes orthogonal to the slider.

---

float linear_ortho/restitution = 0.7 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The amount of restitution when movement is across axes orthogonal to the slider.

---

float linear_ortho/softness = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

A factor applied to the movement across axes orthogonal to the slider.

---

## Method Descriptions

float get_param(param: Param) const 

Returns the value of the given parameter.

---

void set_param(param: Param, value: float) 

Assigns value to the given parameter.
# SoftBody3D

Inherits: MeshInstance3D < GeometryInstance3D < VisualInstance3D < Node3D < Node < Object

A deformable 3D physics mesh.

## Description

A deformable 3D physics mesh. Used to create elastic or deformable objects such as cloth, rubber, or other flexible materials.

Additionally, SoftBody3D is subject to wind forces defined in Area3D (see Area3D.wind_source_path, Area3D.wind_force_magnitude, and Area3D.wind_attenuation_factor).

Note: It's recommended to use Jolt Physics when using SoftBody3D instead of the default GodotPhysics3D, as Jolt Physics' soft body implementation is faster and more reliable. You can switch the physics engine using the ProjectSettings.physics/3d/physics_engine project setting.

## Tutorials

- SoftBody

## Properties

int | collision_layer | 1
int | collision_mask | 1
float | damping_coefficient | 0.01
DisableMode | disable_mode | 0
float | drag_coefficient | 0.0
float | linear_stiffness | 0.5
NodePath | parent_collision_ignore | NodePath("")
float | pressure_coefficient | 0.0
bool | ray_pickable | true
float | shrinking_factor | 0.0
int | simulation_precision | 5
float | total_mass | 1.0

## Methods

void | add_collision_exception_with(body: Node)
void | apply_central_force(force: Vector3)
void | apply_central_impulse(impulse: Vector3)
void | apply_force(point_index: int, force: Vector3)
void | apply_impulse(point_index: int, impulse: Vector3)
Array[PhysicsBody3D] | get_collision_exceptions()
bool | get_collision_layer_value(layer_number: int) const
bool | get_collision_mask_value(layer_number: int) const
RID | get_physics_rid() const
Vector3 | get_point_transform(point_index: int)
bool | is_point_pinned(point_index: int) const
void | remove_collision_exception_with(body: Node)
void | set_collision_layer_value(layer_number: int, value: bool)
void | set_collision_mask_value(layer_number: int, value: bool)
void | set_point_pinned(point_index: int, pinned: bool, attachment_path: NodePath = NodePath(""), insert_at: int = -1)

---

## Enumerations

enum DisableMode
DisableMode DISABLE_MODE_REMOVE = 0

When Node.process_mode is set to Node.PROCESS_MODE_DISABLED, remove from the physics simulation to stop all physics interactions with this SoftBody3D.

Automatically re-added to the physics simulation when the Node is processed again.

DisableMode DISABLE_MODE_KEEP_ACTIVE = 1

When Node.process_mode is set to Node.PROCESS_MODE_DISABLED, do not affect the physics simulation.

---

## Property Descriptions

int collision_layer = 1 

- void set_collision_layer(value: int)
- int get_collision_layer()

The physics layers this SoftBody3D is in. Collision objects can exist in one or more of 32 different layers. See also collision_mask.

Note: Object A can detect a contact with object B only if object B is in any of the layers that object A scans. See Collision layers and masks in the documentation for more information.

---

int collision_mask = 1 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers this SoftBody3D scans. Collision objects can scan one or more of 32 different layers. See also collision_layer.

Note: Object A can detect a contact with object B only if object B is in any of the layers that object A scans. See Collision layers and masks in the documentation for more information.

---

float damping_coefficient = 0.01 

- void set_damping_coefficient(value: float)
- float get_damping_coefficient()

The body's damping coefficient. Higher values will slow down the body more noticeably when forces are applied.

---

DisableMode disable_mode = 0 

- void set_disable_mode(value: DisableMode)
- DisableMode get_disable_mode()

Defines the behavior in physics when Node.process_mode is set to Node.PROCESS_MODE_DISABLED.

---

float drag_coefficient = 0.0 

- void set_drag_coefficient(value: float)
- float get_drag_coefficient()

The body's drag coefficient. Higher values increase this body's air resistance.

Note: This value is currently unused by Godot's default physics implementation.

---

float linear_stiffness = 0.5 

- void set_linear_stiffness(value: float)
- float get_linear_stiffness()

Higher values will result in a stiffer body, while lower values will increase the body's ability to bend. The value can be between 0.0 and 1.0 (inclusive).

---

NodePath parent_collision_ignore = NodePath("") 

- void set_parent_collision_ignore(value: NodePath)
- NodePath get_parent_collision_ignore()

NodePath to a CollisionObject3D this SoftBody3D should avoid clipping.

---

float pressure_coefficient = 0.0 

- void set_pressure_coefficient(value: float)
- float get_pressure_coefficient()

The pressure coefficient of this soft body. Simulate pressure build-up from inside this body. Higher values increase the strength of this effect.

---

bool ray_pickable = true 

- void set_ray_pickable(value: bool)
- bool is_ray_pickable()

If true, the SoftBody3D will respond to RayCast3Ds.

---

float shrinking_factor = 0.0 

- void set_shrinking_factor(value: float)
- float get_shrinking_factor()

Scales the rest lengths of SoftBody3D's edge constraints. Positive values shrink the mesh, while negative values expand it. For example, a value of 0.1 shortens the edges of the mesh by 10%, while -0.1 expands the edges by 10%.

Note: shrinking_factor is best used on surface meshes with pinned points.

---

int simulation_precision = 5 

- void set_simulation_precision(value: int)
- int get_simulation_precision()

Increasing this value will improve the resulting simulation, but can affect performance. Use with care.

---

float total_mass = 1.0 

- void set_total_mass(value: float)
- float get_total_mass()

The SoftBody3D's mass.

---

## Method Descriptions

void add_collision_exception_with(body: Node) 

Adds a body to the list of bodies that this body can't collide with.

---

void apply_central_force(force: Vector3) 

Distributes and applies a force to all points. A force is time dependent and meant to be applied every physics update.

---

void apply_central_impulse(impulse: Vector3) 

Distributes and applies an impulse to all points.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

---

void apply_force(point_index: int, force: Vector3) 

Applies a force to a point. A force is time dependent and meant to be applied every physics update.

---

void apply_impulse(point_index: int, impulse: Vector3) 

Applies an impulse to a point.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

---

Array[PhysicsBody3D] get_collision_exceptions() 

Returns an array of nodes that were added as collision exceptions for this body.

---

bool get_collision_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_layer is enabled, given a layer_number between 1 and 32.

---

bool get_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the collision_mask is enabled, given a layer_number between 1 and 32.

---

RID get_physics_rid() const 

Returns the internal RID used by the PhysicsServer3D for this body.

---

Vector3 get_point_transform(point_index: int) 

Returns local translation of a vertex in the surface array.

---

bool is_point_pinned(point_index: int) const 

Returns true if vertex is set to pinned.

---

void remove_collision_exception_with(body: Node) 

Removes a body from the list of bodies that this body can't collide with.

---

void set_collision_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_layer, given a layer_number between 1 and 32.

---

void set_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the collision_mask, given a layer_number between 1 and 32.

---

void set_point_pinned(point_index: int, pinned: bool, attachment_path: NodePath = NodePath(""), insert_at: int = -1) 

Sets the pinned state of a surface vertex. When set to true, the optional attachment_path can define a Node3D the pinned vertex will be attached to.
# SpinBox

Inherits: Range < Control < CanvasItem < Node < Object

An input field for numbers.

## Description

SpinBox is a numerical input text field. It allows entering integers and floating-point numbers. The SpinBox also has up and down buttons that can be clicked to increase or decrease the value. The value can also be changed by dragging the mouse up or down over the SpinBox's arrows.

Additionally, mathematical expressions can be entered. These are evaluated when the user presses Enter while editing the SpinBox's text field. This uses the Expression class to parse and evaluate the expression. The result of the expression is then set as the value of the SpinBox. Some examples of valid expressions are 5 + 2 * 3, pow(2, 4), and PI + sin(0.5). Expressions are case-sensitive.

Example: Create a SpinBox, disable its context menu and set its text alignment to right.

```
var spin_box = SpinBox.new()
add_child(spin_box)
var line_edit = spin_box.get_line_edit()
line_edit.context_menu_enabled = false
spin_box.horizontal_alignment = LineEdit.HORIZONTAL_ALIGNMENT_RIGHT
```

```
var spinBox = new SpinBox();
AddChild(spinBox);
var lineEdit = spinBox.GetLineEdit();
lineEdit.ContextMenuEnabled = false;
spinBox.AlignHorizontal = LineEdit.HorizontalAlignEnum.Right;
```

See Range class for more options over the SpinBox.

Note: With the SpinBox's context menu disabled, you can right-click the bottom half of the spinbox to set the value to its minimum, while right-clicking the top half sets the value to its maximum.

Note: SpinBox relies on an underlying LineEdit node. To theme a SpinBox's background, add theme items for LineEdit and customize them. The LineEdit has the SpinBoxInnerLineEdit theme variation, so that you can give it a distinct appearance from regular LineEdits.

Note: If you want to implement drag and drop for the underlying LineEdit, you can use Control.set_drag_forwarding() on the node returned by get_line_edit().

## Properties

HorizontalAlignment | alignment | 0
bool | custom_arrow_round | false
float | custom_arrow_step | 0.0
bool | editable | true
String | prefix | ""
bool | select_all_on_focus | false
BitField[SizeFlags] | size_flags_vertical | 1 (overrides Control)
float | step | 1.0 (overrides Range)
String | suffix | ""
bool | update_on_text_changed | false

## Methods

void | apply()
LineEdit | get_line_edit()

## Theme Properties

Color | down_disabled_icon_modulate | Color(0.875, 0.875, 0.875, 0.5)
Color | down_hover_icon_modulate | Color(0.95, 0.95, 0.95, 1)
Color | down_icon_modulate | Color(0.875, 0.875, 0.875, 1)
Color | down_pressed_icon_modulate | Color(0.95, 0.95, 0.95, 1)
Color | up_disabled_icon_modulate | Color(0.875, 0.875, 0.875, 0.5)
Color | up_hover_icon_modulate | Color(0.95, 0.95, 0.95, 1)
Color | up_icon_modulate | Color(0.875, 0.875, 0.875, 1)
Color | up_pressed_icon_modulate | Color(0.95, 0.95, 0.95, 1)
int | buttons_vertical_separation | 0
int | buttons_width | 16
int | field_and_buttons_separation | 2
int | set_min_buttons_width_from_icons | 1
Texture2D | down |
Texture2D | down_disabled |
Texture2D | down_hover |
Texture2D | down_pressed |
Texture2D | up |
Texture2D | up_disabled |
Texture2D | up_hover |
Texture2D | up_pressed |
Texture2D | updown |
StyleBox | down_background |
StyleBox | down_background_disabled |
StyleBox | down_background_hovered |
StyleBox | down_background_pressed |
StyleBox | field_and_buttons_separator |
StyleBox | up_background |
StyleBox | up_background_disabled |
StyleBox | up_background_hovered |
StyleBox | up_background_pressed |
StyleBox | up_down_buttons_separator |

---

## Property Descriptions

HorizontalAlignment alignment = 0 

- void set_horizontal_alignment(value: HorizontalAlignment)
- HorizontalAlignment get_horizontal_alignment()

Changes the alignment of the underlying LineEdit.

---

bool custom_arrow_round = false 

- void set_custom_arrow_round(value: bool)
- bool is_custom_arrow_rounding()

If true, the value will be rounded to a multiple of custom_arrow_step when interacting with the arrow buttons. Otherwise, increments the value by custom_arrow_step and then rounds it according to Range.step.

---

float custom_arrow_step = 0.0 

- void set_custom_arrow_step(value: float)
- float get_custom_arrow_step()

If not 0, sets the step when interacting with the arrow buttons of the SpinBox.

Note: Range.value will still be rounded to a multiple of Range.step.

---

bool editable = true 

- void set_editable(value: bool)
- bool is_editable()

If true, the SpinBox will be editable. Otherwise, it will be read only.

---

String prefix = "" 

- void set_prefix(value: String)
- String get_prefix()

Adds the specified prefix string before the numerical value of the SpinBox.

---

bool select_all_on_focus = false 

- void set_select_all_on_focus(value: bool)
- bool is_select_all_on_focus()

If true, the SpinBox will select the whole text when the LineEdit gains focus. Clicking the up and down arrows won't trigger this behavior.

---

String suffix = "" 

- void set_suffix(value: String)
- String get_suffix()

Adds the specified suffix string after the numerical value of the SpinBox.

---

bool update_on_text_changed = false 

- void set_update_on_text_changed(value: bool)
- bool get_update_on_text_changed()

Sets the value of the Range for this SpinBox when the LineEdit text is changed instead of submitted. See LineEdit.text_changed and LineEdit.text_submitted.

Note: If set to true, this will interfere with entering mathematical expressions in the SpinBox. The SpinBox will try to evaluate the expression as you type, which means symbols like a trailing + are removed immediately by the expression being evaluated.

---

## Method Descriptions

void apply() 

Applies the current value of this SpinBox. This is equivalent to pressing Enter while editing the LineEdit used by the SpinBox. This will cause LineEdit.text_submitted to be emitted and its currently contained expression to be evaluated.

---

LineEdit get_line_edit() 

Returns the LineEdit instance from this SpinBox. You can use it to access properties and methods of LineEdit.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their CanvasItem.visible property.

---

## Theme Property Descriptions

Color down_disabled_icon_modulate = Color(0.875, 0.875, 0.875, 0.5) 

Down button icon modulation color, when the button is disabled.

---

Color down_hover_icon_modulate = Color(0.95, 0.95, 0.95, 1) 

Down button icon modulation color, when the button is hovered.

---

Color down_icon_modulate = Color(0.875, 0.875, 0.875, 1) 

Down button icon modulation color.

---

Color down_pressed_icon_modulate = Color(0.95, 0.95, 0.95, 1) 

Down button icon modulation color, when the button is being pressed.

---

Color up_disabled_icon_modulate = Color(0.875, 0.875, 0.875, 0.5) 

Up button icon modulation color, when the button is disabled.

---

Color up_hover_icon_modulate = Color(0.95, 0.95, 0.95, 1) 

Up button icon modulation color, when the button is hovered.

---

Color up_icon_modulate = Color(0.875, 0.875, 0.875, 1) 

Up button icon modulation color.

---

Color up_pressed_icon_modulate = Color(0.95, 0.95, 0.95, 1) 

Up button icon modulation color, when the button is being pressed.

---

int buttons_vertical_separation = 0 

Vertical separation between the up and down buttons.

---

int buttons_width = 16 

Width of the up and down buttons. If smaller than any icon set on the buttons, the respective icon may overlap neighboring elements. If smaller than 0, the width is automatically adjusted from the icon size.

---

int field_and_buttons_separation = 2 

Width of the horizontal separation between the text input field (LineEdit) and the buttons.

---

int set_min_buttons_width_from_icons = 1 

If not 0, the minimum button width corresponds to the widest of all icons set on those buttons, even if buttons_width is smaller.

---

Texture2D down 

Down button icon, displayed in the middle of the down (value-decreasing) button.

---

Texture2D down_disabled 

Down button icon when the button is disabled.

---

Texture2D down_hover 

Down button icon when the button is hovered.

---

Texture2D down_pressed 

Down button icon when the button is being pressed.

---

Texture2D up 

Up button icon, displayed in the middle of the up (value-increasing) button.

---

Texture2D up_disabled 

Up button icon when the button is disabled.

---

Texture2D up_hover 

Up button icon when the button is hovered.

---

Texture2D up_pressed 

Up button icon when the button is being pressed.

---

Texture2D updown 

Single texture representing both the up and down buttons icons. It is displayed in the middle of the buttons and does not change upon interaction. If a valid icon is assigned, it will replace up and down.

---

StyleBox down_background 

Background style of the down button.

---

StyleBox down_background_disabled 

Background style of the down button when disabled.

---

StyleBox down_background_hovered 

Background style of the down button when hovered.

---

StyleBox down_background_pressed 

Background style of the down button when being pressed.

---

StyleBox field_and_buttons_separator 

StyleBox drawn in the space occupied by the separation between the input field and the buttons.

---

StyleBox up_background 

Background style of the up button.

---

StyleBox up_background_disabled 

Background style of the up button when disabled.

---

StyleBox up_background_hovered 

Background style of the up button when hovered.

---

StyleBox up_background_pressed 

Background style of the up button when being pressed.

---

StyleBox up_down_buttons_separator 

StyleBox drawn in the space occupied by the separation between the up and down buttons.
# SplineIK3D

Inherits: ChainIK3D < IKModifier3D < SkeletonModifier3D < Node3D < Node < Object

A SkeletonModifier3D for aligning bones along a Path3D.

## Description

A SkeletonModifier3D for aligning bones along a Path3D. The smoothness of the fitting depends on the Curve3D.bake_interval.

If you want the Path3D to attach to a specific bone, it is recommended to place a ModifierBoneTarget3D before the SplineIK3D in the SkeletonModifier3D list (children of the Skeleton3D), and then place a Path3D as the ModifierBoneTarget3D's child.

Bone twist is determined based on the Curve3D.get_point_tilt().

If the root bone joint and the start point of the Curve3D are separated, it assumes that there is a linear line segment between them. This means that the vector pointing toward the start point of the Curve3D takes precedence over the shortest intersection point along the Curve3D.

If the end bone joint exceeds the path length, it is bent as close as possible to the end point of the Curve3D.

Note: All the methods in this class take an index parameter. This parameter specifies which setting list entry to return if the IK has multiple entries (e.g. settings//root_bone_name).

## Properties

int | setting_count | 0

## Methods

NodePath | get_path_3d(index: int) const
int | get_tilt_fade_in(index: int) const
int | get_tilt_fade_out(index: int) const
bool | is_tilt_enabled(index: int) const
void | set_path_3d(index: int, path_3d: NodePath)
void | set_tilt_enabled(index: int, enabled: bool)
void | set_tilt_fade_in(index: int, size: int)
void | set_tilt_fade_out(index: int, size: int)

---

## Property Descriptions

int setting_count = 0 

- void set_setting_count(value: int)
- int get_setting_count()

The number of settings.

---

## Method Descriptions

NodePath get_path_3d(index: int) const 

Returns the node path of the Path3D which is describing the path.

---

int get_tilt_fade_in(index: int) const 

Returns the tilt interpolation method used between the root bone and the start point of the Curve3D when they are apart. See also set_tilt_fade_in().

---

int get_tilt_fade_out(index: int) const 

Returns the tilt interpolation method used between the end bone and the end point of the Curve3D when they are apart. See also set_tilt_fade_out().

---

bool is_tilt_enabled(index: int) const 

Returns if the tilt property of the Curve3D affects the bone twist.

---

void set_path_3d(index: int, path_3d: NodePath) 

Sets the node path of the Path3D which is describing the path.

---

void set_tilt_enabled(index: int, enabled: bool) 

Sets if the tilt property of the Curve3D should affect the bone twist.

---

void set_tilt_fade_in(index: int, size: int) 

If size is greater than 0, the tilt is interpolated between size start bones from the start point of the Curve3D when they are apart.

If size is equal 0, the tilts between the root bone head and the start point of the Curve3D are unified with a tilt of the start point of the Curve3D.

If size is less than 0, the tilts between the root bone and the start point of the Curve3D are 0.0.

---

void set_tilt_fade_out(index: int, size: int) 

If size is greater than 0, the tilt is interpolated between size end bones from the end point of the Curve3D when they are apart.

If size is equal 0, the tilts between the end bone tail and the end point of the Curve3D are unified with a tilt of the end point of the Curve3D.

If size is less than 0, the tilts between the end bone and the end point of the Curve3D are 0.0.
# SplitContainer

Inherits: Container < Control < CanvasItem < Node < Object

Inherited By: HSplitContainer, VSplitContainer

A container that arranges child controls horizontally or vertically and provides grabbers for adjusting the split ratios between them.

## Description

A container that arranges child controls horizontally or vertically and creates grabbers between them. The grabbers can be dragged around to change the size relations between the child controls.

## Tutorials

- Using Containers

## Properties

bool | collapsed | false
bool | drag_area_highlight_in_editor | false
int | drag_area_margin_begin | 0
int | drag_area_margin_end | 0
int | drag_area_offset | 0
bool | drag_nested_intersections | false
DraggerVisibility | dragger_visibility | 0
bool | dragging_enabled | true
int | split_offset | 0
PackedInt32Array | split_offsets | PackedInt32Array(0)
bool | touch_dragger_enabled | false
bool | vertical | false

## Methods

void | clamp_split_offset(priority_index: int = 0)
Control | get_drag_area_control()
Array[Control] | get_drag_area_controls()

## Theme Properties

Color | touch_dragger_color | Color(1, 1, 1, 0.3)
Color | touch_dragger_hover_color | Color(1, 1, 1, 0.6)
Color | touch_dragger_pressed_color | Color(1, 1, 1, 1)
int | autohide | 1
int | minimum_grab_thickness | 6
int | separation | 12
Texture2D | grabber |
Texture2D | h_grabber |
Texture2D | h_touch_dragger |
Texture2D | touch_dragger |
Texture2D | v_grabber |
Texture2D | v_touch_dragger |
StyleBox | split_bar_background |

---

## Signals

drag_ended() 

Emitted when the user ends dragging.

---

drag_started() 

Emitted when the user starts dragging.

---

dragged(offset: int) 

Emitted when any dragger is dragged by user.

---

## Enumerations

enum DraggerVisibility
DraggerVisibility DRAGGER_VISIBLE = 0

The split dragger icon is always visible when autohide is false, otherwise visible only when the cursor hovers it.

The size of the grabber icon determines the minimum separation.

The dragger icon is automatically hidden if the length of the grabber icon is longer than the split bar.

DraggerVisibility DRAGGER_HIDDEN = 1

The split dragger icon is never visible regardless of the value of autohide.

The size of the grabber icon determines the minimum separation.

DraggerVisibility DRAGGER_HIDDEN_COLLAPSED = 2

The split dragger icon is not visible, and the split bar is collapsed to zero thickness.

---

## Property Descriptions

bool collapsed = false 

- void set_collapsed(value: bool)
- bool is_collapsed()

If true, the draggers will be disabled and the children will be sized as if all split_offsets were 0.

---

bool drag_area_highlight_in_editor = false 

- void set_drag_area_highlight_in_editor(value: bool)
- bool is_drag_area_highlight_in_editor_enabled()

Highlights the drag area Rect2 so you can see where it is during development. The drag area is gold if dragging_enabled is true, and red if false.

---

int drag_area_margin_begin = 0 

- void set_drag_area_margin_begin(value: int)
- int get_drag_area_margin_begin()

Reduces the size of the drag area and split bar split_bar_background at the beginning of the container.

---

int drag_area_margin_end = 0 

- void set_drag_area_margin_end(value: int)
- int get_drag_area_margin_end()

Reduces the size of the drag area and split bar split_bar_background at the end of the container.

---

int drag_area_offset = 0 

- void set_drag_area_offset(value: int)
- int get_drag_area_offset()

Shifts the drag area in the axis of the container to prevent the drag area from overlapping the ScrollBar or other selectable Control of a child node.

---

bool drag_nested_intersections = false 

- void set_drag_nested_intersections(value: bool)
- bool is_dragging_nested_intersections()

Adds extra draggers at the intersection of the draggers of two SplitContainers to allow dragging both at once. This must be set to true for both SplitContainers, and one needs to be a descendant of the other. They also must be orthogonal (their vertical are different) and the descendant must be next to at least one of the ancestor's draggers (within minimum_grab_thickness).

---

DraggerVisibility dragger_visibility = 0 

- void set_dragger_visibility(value: DraggerVisibility)
- DraggerVisibility get_dragger_visibility()

Determines the dragger's visibility. This property does not determine whether dragging is enabled or not. Use dragging_enabled for that.

---

bool dragging_enabled = true 

- void set_dragging_enabled(value: bool)
- bool is_dragging_enabled()

Enables or disables split dragging.

---

int split_offset = 0 

- void set_split_offset(value: int)
- int get_split_offset()

Deprecated: Use split_offsets instead. The first element of the array is the split offset between the first two children.

The first element of split_offsets.

---

PackedInt32Array split_offsets = PackedInt32Array(0) 

- void set_split_offsets(value: PackedInt32Array)
- PackedInt32Array get_split_offsets()

Offsets for each dragger in pixels. Each one is the offset of the split between the Control nodes before and after the dragger, with 0 being the default position. The default position is based on the Control nodes expand flags and minimum sizes. See Control.size_flags_horizontal, Control.size_flags_vertical, and Control.size_flags_stretch_ratio.

If none of the Control nodes before the dragger are expanded, the default position will be at the start of the SplitContainer. If none of the Control nodes after the dragger are expanded, the default position will be at the end of the SplitContainer. If the dragger is in between expanded Control nodes, the default position will be in the middle, based on the Control.size_flags_stretch_ratios and minimum sizes.

Note: If the split offsets cause Control nodes to overlap, the first split will take priority when resolving the positions.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

bool touch_dragger_enabled = false 

- void set_touch_dragger_enabled(value: bool)
- bool is_touch_dragger_enabled()

If true, a touch-friendly drag handle will be enabled for better usability on smaller screens. Unlike the standard grabber, this drag handle overlaps the SplitContainer's children and does not affect their minimum separation. The standard grabber will no longer be drawn when this option is enabled.

---

bool vertical = false 

- void set_vertical(value: bool)
- bool is_vertical()

If true, the SplitContainer will arrange its children vertically, rather than horizontally.

Can't be changed when using HSplitContainer and VSplitContainer.

---

## Method Descriptions

void clamp_split_offset(priority_index: int = 0) 

Clamps the split_offsets values to ensure they are within valid ranges and do not overlap with each other. When overlaps occur, this method prioritizes one split offset (at index priority_index) by clamping any overlapping split offsets to it.

---

Control get_drag_area_control() 

Deprecated: Use the first element of get_drag_area_controls() instead.

Returns the drag area Control. For example, you can move a pre-configured button into the drag area Control so that it rides along with the split bar. Try setting the Button anchors to center prior to the reparent() call.

```gdscript
$BarnacleButton.reparent($SplitContainer.get_drag_area_control())
```

Note: The drag area Control is drawn over the SplitContainer's children, so CanvasItem draw objects called from the Control and children added to the Control will also appear over the SplitContainer's children. Try setting Control.mouse_filter of custom children to Control.MOUSE_FILTER_IGNORE to prevent blocking the mouse from dragging if desired.

Warning: This is a required internal node, removing and freeing it may cause a crash.

---

Array[Control] get_drag_area_controls() 

Returns an Array of the drag area Controls. These are the interactable Control nodes between each child. For example, this can be used to add a pre-configured button to a drag area Control so that it rides along with the split bar. Try setting the Button anchors to center prior to the Node.reparent() call.

```gdscript
$BarnacleButton.reparent($SplitContainer.get_drag_area_controls()[0])
```

Note: The drag area Controls are drawn over the SplitContainer's children, so CanvasItem draw objects called from a drag area and children added to it will also appear over the SplitContainer's children. Try setting Control.mouse_filter of custom children to Control.MOUSE_FILTER_IGNORE to prevent blocking the mouse from dragging if desired.

Warning: These are required internal nodes, removing or freeing them may cause a crash.

---

## Theme Property Descriptions

Color touch_dragger_color = Color(1, 1, 1, 0.3) 

The color of the touch dragger.

---

Color touch_dragger_hover_color = Color(1, 1, 1, 0.6) 

The color of the touch dragger when hovered.

---

Color touch_dragger_pressed_color = Color(1, 1, 1, 1) 

The color of the touch dragger when pressed.

---

int autohide = 1 

Boolean value. If 1 (true), the grabbers will hide automatically when they aren't under the cursor. If 0 (false), the grabbers are always visible. The dragger_visibility must be DRAGGER_VISIBLE.

---

int minimum_grab_thickness = 6 

The minimum thickness of the area users can click on to grab a split bar. This ensures that the split bar can still be dragged if separation or h_grabber / v_grabber's size is too narrow to easily select.

---

int separation = 12 

The split bar thickness, i.e., the gap between each child of the container. This is overridden by the size of the grabber icon if dragger_visibility is set to DRAGGER_VISIBLE, or DRAGGER_HIDDEN, and separation is smaller than the size of the grabber icon in the same axis.

Note: To obtain separation values less than the size of the grabber icon, for example a 1 px hairline, set h_grabber or v_grabber to a new ImageTexture, which effectively sets the grabber icon size to 0 px.

---

Texture2D grabber 

The icon used for the grabbers drawn in the separations. This is only used in HSplitContainer and VSplitContainer. For SplitContainer, see h_grabber and v_grabber instead.

---

Texture2D h_grabber 

The icon used for the grabbers drawn in the separations when vertical is false.

---

Texture2D h_touch_dragger 

The icon used for the drag handle when touch_dragger_enabled is true and vertical is false.

---

Texture2D touch_dragger 

The icon used for the drag handle when touch_dragger_enabled is true. This is only used in HSplitContainer and VSplitContainer. For SplitContainer, see h_touch_dragger and v_touch_dragger instead.

---

Texture2D v_grabber 

The icon used for the grabbers drawn in the separations when vertical is true.

---

Texture2D v_touch_dragger 

The icon used for the drag handle when touch_dragger_enabled is true and vertical is true.

---

StyleBox split_bar_background 

Determines the background of the split bar if its thickness is greater than zero.
# SpotLight3D

Inherits: Light3D < VisualInstance3D < Node3D < Node < Object

A spotlight, such as a reflector spotlight or a lantern.

## Description

A Spotlight is a type of Light3D node that emits lights in a specific direction, in the shape of a cone. The light is attenuated through the distance. This attenuation can be configured by changing the energy, radius and attenuation parameters of Light3D.

Light is emitted in the -Z direction of the node's global basis. For an unrotated light, this means that the light is emitted forwards, illuminating the front side of a 3D model (see Vector3.FORWARD and Vector3.MODEL_FRONT).

Note: When using the Mobile rendering method, only 8 spot lights can be displayed on each mesh resource. Attempting to display more than 8 spot lights on a single mesh resource will result in spot lights flickering in and out as the camera moves. When using the Compatibility rendering method, only 8 spot lights can be displayed on each mesh resource by default, but this can be increased by adjusting ProjectSettings.rendering/limits/opengl/max_lights_per_object.

Note: When using the Mobile or Compatibility rendering methods, spot lights will only correctly affect meshes whose visibility AABB intersects with the light's AABB. If using a shader to deform the mesh in a way that makes it go outside its AABB, GeometryInstance3D.extra_cull_margin must be increased on the mesh. Otherwise, the light may not be visible on the mesh.

## Tutorials

- 3D lights and shadows
- Faking global illumination
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

float | light_specular | 0.5 (overrides Light3D)
float | shadow_bias | 0.03 (overrides Light3D)
float | shadow_normal_bias | 1.0 (overrides Light3D)
float | spot_angle | 45.0
float | spot_angle_attenuation | 1.0
float | spot_attenuation | 1.0
float | spot_range | 5.0

---

## Property Descriptions

float spot_angle = 45.0 

- void set_param(value: float)
- float get_param()

The spotlight's angle in degrees. This is the angular radius, meaning the angle from the -Z axis, the cone's center, to the edge of the cone. The default angular radius of 45 degrees corresponds to a cone with an angular diameter of 90 degrees.

Note: spot_angle is not affected by Node3D.scale (the light's scale or its parent's scale).

---

float spot_angle_attenuation = 1.0 

- void set_param(value: float)
- float get_param()

The spotlight's angular attenuation curve. See also spot_attenuation.

---

float spot_attenuation = 1.0 

- void set_param(value: float)
- float get_param()

Controls the distance attenuation function for spotlights.

A value of 0.0 will maintain a constant brightness through most of the range, but smoothly attenuate the light at the edge of the range. Use a value of 2.0 for physically accurate lights as it results in the proper inverse square attenutation.

Note: Setting attenuation to 2.0 or higher may result in distant objects receiving minimal light, even within range. For example, with a range of 4096, an object at 100 units is attenuated by a factor of 0.0001. With a default brightness of 1, the light would not be visible at that distance.

Note: Using negative or values higher than 10.0 may lead to unexpected results.

---

float spot_range = 5.0 

- void set_param(value: float)
- float get_param()

The maximal range that can be reached by the spotlight. Note that the effectively lit area may appear to be smaller depending on the spot_attenuation in use. No matter the spot_attenuation in use, the light will never reach anything outside this range.

Note: spot_range is not affected by Node3D.scale (the light's scale or its parent's scale).
# SpringArm3D

Inherits: Node3D < Node < Object

A 3D raycast that dynamically moves its children near the collision point.

## Description

SpringArm3D casts a ray or a shape along its Z axis and moves all its direct children to the collision point, with an optional margin. This is useful for 3rd person cameras that move closer to the player when inside a tight space (you may need to exclude the player's collider from the SpringArm3D's collision check).

## Tutorials

- Third-person camera with spring arm

## Properties

int | collision_mask | 1
float | margin | 0.01
Shape3D | shape |
float | spring_length | 1.0

## Methods

void | add_excluded_object(RID: RID)
void | clear_excluded_objects()
float | get_hit_length()
bool | remove_excluded_object(RID: RID)

---

## Property Descriptions

int collision_mask = 1 

- void set_collision_mask(value: int)
- int get_collision_mask()

The layers against which the collision check will be done. See Collision layers and masks in the documentation for more information.

---

float margin = 0.01 

- void set_margin(value: float)
- float get_margin()

When the collision check is made, a candidate length for the SpringArm3D is given.

The margin is then subtracted to this length and the translation is applied to the child objects of the SpringArm3D.

This margin is useful for when the SpringArm3D has a Camera3D as a child node: without the margin, the Camera3D would be placed on the exact point of collision, while with the margin the Camera3D would be placed close to the point of collision.

---

Shape3D shape 

- void set_shape(value: Shape3D)
- Shape3D get_shape()

The Shape3D to use for the SpringArm3D.

When the shape is set, the SpringArm3D will cast the Shape3D on its z axis instead of performing a ray cast.

---

float spring_length = 1.0 

- void set_length(value: float)
- float get_length()

The maximum extent of the SpringArm3D. This is used as a length for both the ray and the shape cast used internally to calculate the desired position of the SpringArm3D's child nodes.

To know more about how to perform a shape cast or a ray cast, please consult the PhysicsDirectSpaceState3D documentation.

---

## Method Descriptions

void add_excluded_object(RID: RID) 

Adds the PhysicsBody3D object with the given RID to the list of PhysicsBody3D objects excluded from the collision check.

---

void clear_excluded_objects() 

Clears the list of PhysicsBody3D objects excluded from the collision check.

---

float get_hit_length() 

Returns the spring arm's current length.

---

bool remove_excluded_object(RID: RID) 

Removes the given RID from the list of PhysicsBody3D objects excluded from the collision check.
# SpringBoneCollision3D

Inherits: Node3D < Node < Object

Inherited By: SpringBoneCollisionCapsule3D, SpringBoneCollisionPlane3D, SpringBoneCollisionSphere3D

A base class of the collision that interacts with SpringBoneSimulator3D.

## Description

A collision can be a child of SpringBoneSimulator3D. If it is not a child of SpringBoneSimulator3D, it has no effect.

The colliding and sliding are done in the SpringBoneSimulator3D's modification process in order of its collision list which is set by SpringBoneSimulator3D.set_collision_path(). If SpringBoneSimulator3D.are_all_child_collisions_enabled() is true, the order matches SceneTree.

If bone is set, it synchronizes with the bone pose of the ancestor Skeleton3D, which is done in before the SpringBoneSimulator3D's modification process as the pre-process.

Warning: A scaled SpringBoneCollision3D will likely not behave as expected. Make sure that the parent Skeleton3D and its bones are not scaled.

## Properties

int | bone | -1
String | bone_name | ""
Vector3 | position_offset |
Quaternion | rotation_offset |

## Methods

Skeleton3D | get_skeleton() const

---

## Property Descriptions

int bone = -1 

- void set_bone(value: int)
- int get_bone()

The index of the attached bone.

---

String bone_name = "" 

- void set_bone_name(value: String)
- String get_bone_name()

The name of the attached bone.

---

Vector3 position_offset 

- void set_position_offset(value: Vector3)
- Vector3 get_position_offset()

The offset of the position from Skeleton3D's bone pose position.

---

Quaternion rotation_offset 

- void set_rotation_offset(value: Quaternion)
- Quaternion get_rotation_offset()

The offset of the rotation from Skeleton3D's bone pose rotation.

---

## Method Descriptions

Skeleton3D get_skeleton() const 

Get parent Skeleton3D node of the parent SpringBoneSimulator3D if found.
# SpringBoneCollisionCapsule3D

Inherits: SpringBoneCollision3D < Node3D < Node < Object

A capsule shape collision that interacts with SpringBoneSimulator3D.

## Description

A capsule shape collision that interacts with SpringBoneSimulator3D.

## Properties

float | height | 0.5
bool | inside | false
float | mid_height |
float | radius | 0.1

---

## Property Descriptions

float height = 0.5 

- void set_height(value: float)
- float get_height()

The capsule's full height, including the hemispheres.

Note: The height of a capsule must be at least twice its radius. Otherwise, the capsule becomes a sphere. If the height is less than twice the radius, the properties adjust to a valid value.

---

bool inside = false 

- void set_inside(value: bool)
- bool is_inside()

If true, the collision acts to trap the joint within the collision.

---

float mid_height 

- void set_mid_height(value: float)
- float get_mid_height()

The capsule's height, excluding the hemispheres. This is the height of the central cylindrical part in the middle of the capsule, and is the distance between the centers of the two hemispheres. This is a wrapper for height.

---

float radius = 0.1 

- void set_radius(value: float)
- float get_radius()

The capsule's radius.

Note: The radius of a capsule cannot be greater than half of its height. Otherwise, the capsule becomes a sphere. If the radius is greater than half of the height, the properties adjust to a valid value.
# SpringBoneCollisionPlane3D

Inherits: SpringBoneCollision3D < Node3D < Node < Object

An infinite plane collision that interacts with SpringBoneSimulator3D.

## Description

An infinite plane collision that interacts with SpringBoneSimulator3D. It is an infinite size XZ plane, and the +Y direction is treated as normal.
# SpringBoneCollisionSphere3D

Inherits: SpringBoneCollision3D < Node3D < Node < Object

A sphere shape collision that interacts with SpringBoneSimulator3D.

## Description

A sphere shape collision that interacts with SpringBoneSimulator3D.

## Properties

bool | inside | false
float | radius | 0.1

---

## Property Descriptions

bool inside = false 

- void set_inside(value: bool)
- bool is_inside()

If true, the collision acts to trap the joint within the collision.

---

float radius = 0.1 

- void set_radius(value: float)
- float get_radius()

The sphere's radius.
# SpringBoneSimulator3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

A SkeletonModifier3D to apply inertial wavering to bone chains.

## Description

This SkeletonModifier3D can be used to wiggle hair, cloth, and tails. This modifier behaves differently from PhysicalBoneSimulator3D as it attempts to return the original pose after modification.

If you setup set_root_bone() and set_end_bone(), it is treated as one bone chain. Note that it does not support a branched chain like Y-shaped chains.

When a bone chain is created, an array is generated from the bones that exist in between and listed in the joint list.

Several properties can be applied to each joint, such as set_joint_stiffness(), set_joint_drag(), and set_joint_gravity().

For simplicity, you can set values to all joints at the same time by using a Curve. If you want to specify detailed values individually, set set_individual_config() to true.

For physical simulation, SpringBoneSimulator3D can have children as self-standing collisions that are not related to PhysicsServer3D, see also SpringBoneCollision3D.

Warning: A scaled SpringBoneSimulator3D will likely not behave as expected. Make sure that the parent Skeleton3D and its bones are not scaled.

Note: Most methods in this class take an index parameter. This parameter specifies which setting list entry to return if the IK has multiple entries (e.g. settings//root_bone_name).

## Properties

Vector3 | external_force | Vector3(0, 0, 0)
bool | mutable_bone_axes | true
int | setting_count | 0

## Methods

bool | are_all_child_collisions_enabled(index: int) const
void | clear_collisions(index: int)
void | clear_exclude_collisions(index: int)
void | clear_settings()
int | get_center_bone(index: int) const
String | get_center_bone_name(index: int) const
CenterFrom | get_center_from(index: int) const
NodePath | get_center_node(index: int) const
int | get_collision_count(index: int) const
NodePath | get_collision_path(index: int, collision: int) const
float | get_drag(index: int) const
Curve | get_drag_damping_curve(index: int) const
int | get_end_bone(index: int) const
BoneDirection | get_end_bone_direction(index: int) const
float | get_end_bone_length(index: int) const
String | get_end_bone_name(index: int) const
int | get_exclude_collision_count(index: int) const
NodePath | get_exclude_collision_path(index: int, collision: int) const
float | get_gravity(index: int) const
Curve | get_gravity_damping_curve(index: int) const
Vector3 | get_gravity_direction(index: int) const
int | get_joint_bone(index: int, joint: int) const
String | get_joint_bone_name(index: int, joint: int) const
int | get_joint_count(index: int) const
float | get_joint_drag(index: int, joint: int) const
float | get_joint_gravity(index: int, joint: int) const
Vector3 | get_joint_gravity_direction(index: int, joint: int) const
float | get_joint_radius(index: int, joint: int) const
RotationAxis | get_joint_rotation_axis(index: int, joint: int) const
Vector3 | get_joint_rotation_axis_vector(index: int, joint: int) const
float | get_joint_stiffness(index: int, joint: int) const
float | get_radius(index: int) const
Curve | get_radius_damping_curve(index: int) const
int | get_root_bone(index: int) const
String | get_root_bone_name(index: int) const
RotationAxis | get_rotation_axis(index: int) const
Vector3 | get_rotation_axis_vector(index: int) const
float | get_stiffness(index: int) const
Curve | get_stiffness_damping_curve(index: int) const
bool | is_config_individual(index: int) const
bool | is_end_bone_extended(index: int) const
void | reset()
void | set_center_bone(index: int, bone: int)
void | set_center_bone_name(index: int, bone_name: String)
void | set_center_from(index: int, center_from: CenterFrom)
void | set_center_node(index: int, node_path: NodePath)
void | set_collision_count(index: int, count: int)
void | set_collision_path(index: int, collision: int, node_path: NodePath)
void | set_drag(index: int, drag: float)
void | set_drag_damping_curve(index: int, curve: Curve)
void | set_enable_all_child_collisions(index: int, enabled: bool)
void | set_end_bone(index: int, bone: int)
void | set_end_bone_direction(index: int, bone_direction: BoneDirection)
void | set_end_bone_length(index: int, length: float)
void | set_end_bone_name(index: int, bone_name: String)
void | set_exclude_collision_count(index: int, count: int)
void | set_exclude_collision_path(index: int, collision: int, node_path: NodePath)
void | set_extend_end_bone(index: int, enabled: bool)
void | set_gravity(index: int, gravity: float)
void | set_gravity_damping_curve(index: int, curve: Curve)
void | set_gravity_direction(index: int, gravity_direction: Vector3)
void | set_individual_config(index: int, enabled: bool)
void | set_joint_drag(index: int, joint: int, drag: float)
void | set_joint_gravity(index: int, joint: int, gravity: float)
void | set_joint_gravity_direction(index: int, joint: int, gravity_direction: Vector3)
void | set_joint_radius(index: int, joint: int, radius: float)
void | set_joint_rotation_axis(index: int, joint: int, axis: RotationAxis)
void | set_joint_rotation_axis_vector(index: int, joint: int, vector: Vector3)
void | set_joint_stiffness(index: int, joint: int, stiffness: float)
void | set_radius(index: int, radius: float)
void | set_radius_damping_curve(index: int, curve: Curve)
void | set_root_bone(index: int, bone: int)
void | set_root_bone_name(index: int, bone_name: String)
void | set_rotation_axis(index: int, axis: RotationAxis)
void | set_rotation_axis_vector(index: int, vector: Vector3)
void | set_stiffness(index: int, stiffness: float)
void | set_stiffness_damping_curve(index: int, curve: Curve)

---

## Enumerations

enum CenterFrom
CenterFrom CENTER_FROM_WORLD_ORIGIN = 0

The world origin is defined as center.

CenterFrom CENTER_FROM_NODE = 1

The Node3D specified by set_center_node() is defined as center.

If Node3D is not found, the parent Skeleton3D is treated as center.

CenterFrom CENTER_FROM_BONE = 2

The bone pose origin of the parent Skeleton3D specified by set_center_bone() is defined as center.

If Node3D is not found, the parent Skeleton3D is treated as center.

---

## Property Descriptions

Vector3 external_force = Vector3(0, 0, 0) 

- void set_external_force(value: Vector3)
- Vector3 get_external_force()

The constant force that always affected bones. It is equal to the result when the parent Skeleton3D moves at this speed in the opposite direction.

This is useful for effects such as wind and anti-gravity.

---

bool mutable_bone_axes = true 

- void set_mutable_bone_axes(value: bool)
- bool are_bone_axes_mutable()

If true, the solver retrieves the bone axis from the bone pose every frame.

If false, the solver retrieves the bone axis from the bone rest and caches it, which increases performance slightly, but position changes in the bone pose made before processing this SpringBoneSimulator3D are ignored.

---

int setting_count = 0 

- void set_setting_count(value: int)
- int get_setting_count()

The number of settings.

---

## Method Descriptions

bool are_all_child_collisions_enabled(index: int) const 

Returns true if all child SpringBoneCollision3Ds are contained in the collision list at index in the settings.

---

void clear_collisions(index: int) 

Clears all collisions from the collision list at index in the settings when are_all_child_collisions_enabled() is false.

---

void clear_exclude_collisions(index: int) 

Clears all exclude collisions from the collision list at index in the settings when are_all_child_collisions_enabled() is true.

---

void clear_settings() 

Clears all settings.

---

int get_center_bone(index: int) const 

Returns the center bone index of the bone chain.

---

String get_center_bone_name(index: int) const 

Returns the center bone name of the bone chain.

---

CenterFrom get_center_from(index: int) const 

Returns what the center originates from in the bone chain.

---

NodePath get_center_node(index: int) const 

Returns the center node path of the bone chain.

---

int get_collision_count(index: int) const 

Returns the collision count of the bone chain's collision list when are_all_child_collisions_enabled() is false.

---

NodePath get_collision_path(index: int, collision: int) const 

Returns the node path of the SpringBoneCollision3D at collision in the bone chain's collision list when are_all_child_collisions_enabled() is false.

---

float get_drag(index: int) const 

Returns the drag force damping curve of the bone chain.

---

Curve get_drag_damping_curve(index: int) const 

Returns the drag force damping curve of the bone chain.

---

int get_end_bone(index: int) const 

Returns the end bone index of the bone chain.

---

BoneDirection get_end_bone_direction(index: int) const 

Returns the tail direction of the end bone of the bone chain when is_end_bone_extended() is true.

---

float get_end_bone_length(index: int) const 

Returns the end bone tail length of the bone chain when is_end_bone_extended() is true.

---

String get_end_bone_name(index: int) const 

Returns the end bone name of the bone chain.

---

int get_exclude_collision_count(index: int) const 

Returns the exclude collision count of the bone chain's exclude collision list when are_all_child_collisions_enabled() is true.

---

NodePath get_exclude_collision_path(index: int, collision: int) const 

Returns the node path of the SpringBoneCollision3D at collision in the bone chain's exclude collision list when are_all_child_collisions_enabled() is true.

---

float get_gravity(index: int) const 

Returns the gravity amount of the bone chain.

---

Curve get_gravity_damping_curve(index: int) const 

Returns the gravity amount damping curve of the bone chain.

---

Vector3 get_gravity_direction(index: int) const 

Returns the gravity direction of the bone chain.

---

int get_joint_bone(index: int, joint: int) const 

Returns the bone index at joint in the bone chain's joint list.

---

String get_joint_bone_name(index: int, joint: int) const 

Returns the bone name at joint in the bone chain's joint list.

---

int get_joint_count(index: int) const 

Returns the joint count of the bone chain's joint list.

---

float get_joint_drag(index: int, joint: int) const 

Returns the drag force at joint in the bone chain's joint list.

---

float get_joint_gravity(index: int, joint: int) const 

Returns the gravity amount at joint in the bone chain's joint list.

---

Vector3 get_joint_gravity_direction(index: int, joint: int) const 

Returns the gravity direction at joint in the bone chain's joint list.

---

float get_joint_radius(index: int, joint: int) const 

Returns the radius at joint in the bone chain's joint list.

---

RotationAxis get_joint_rotation_axis(index: int, joint: int) const 

Returns the rotation axis at joint in the bone chain's joint list.

---

Vector3 get_joint_rotation_axis_vector(index: int, joint: int) const 

Returns the rotation axis vector for the specified joint in the bone chain. This vector represents the axis around which the joint can rotate. It is determined based on the rotation axis set for the joint.

If get_joint_rotation_axis() is SkeletonModifier3D.ROTATION_AXIS_ALL, this method returns Vector3(0, 0, 0).

---

float get_joint_stiffness(index: int, joint: int) const 

Returns the stiffness force at joint in the bone chain's joint list.

---

float get_radius(index: int) const 

Returns the joint radius of the bone chain.

---

Curve get_radius_damping_curve(index: int) const 

Returns the joint radius damping curve of the bone chain.

---

int get_root_bone(index: int) const 

Returns the root bone index of the bone chain.

---

String get_root_bone_name(index: int) const 

Returns the root bone name of the bone chain.

---

RotationAxis get_rotation_axis(index: int) const 

Returns the rotation axis of the bone chain.

---

Vector3 get_rotation_axis_vector(index: int) const 

Returns the rotation axis vector of the bone chain. This vector represents the axis around which the bone chain can rotate. It is determined based on the rotation axis set for the bone chain.

If get_rotation_axis() is SkeletonModifier3D.ROTATION_AXIS_ALL, this method returns Vector3(0, 0, 0).

---

float get_stiffness(index: int) const 

Returns the stiffness force of the bone chain.

---

Curve get_stiffness_damping_curve(index: int) const 

Returns the stiffness force damping curve of the bone chain.

---

bool is_config_individual(index: int) const 

Returns true if the config can be edited individually for each joint.

---

bool is_end_bone_extended(index: int) const 

Returns true if the end bone is extended to have a tail.

---

void reset() 

Resets a simulating state with respect to the current bone pose.

It is useful to prevent the simulation result getting violent. For example, calling this immediately after a call to AnimationPlayer.play() without a fading, or within the previous SkeletonModifier3D.modification_processed signal if it's condition changes significantly.

---

void set_center_bone(index: int, bone: int) 

Sets the center bone index of the bone chain.

---

void set_center_bone_name(index: int, bone_name: String) 

Sets the center bone name of the bone chain.

---

void set_center_from(index: int, center_from: CenterFrom) 

Sets what the center originates from in the bone chain.

Bone movement is calculated based on the difference in relative distance between center and bone in the previous and next frames.

For example, if the parent Skeleton3D is used as the center, the bones are considered to have not moved if the Skeleton3D moves in the world.

In this case, only a change in the bone pose is considered to be a bone movement.

---

void set_center_node(index: int, node_path: NodePath) 

Sets the center node path of the bone chain.

---

void set_collision_count(index: int, count: int) 

Sets the number of collisions in the collision list at index in the settings when are_all_child_collisions_enabled() is false.

---

void set_collision_path(index: int, collision: int, node_path: NodePath) 

Sets the node path of the SpringBoneCollision3D at collision in the bone chain's collision list when are_all_child_collisions_enabled() is false.

---

void set_drag(index: int, drag: float) 

Sets the drag force of the bone chain. The greater the value, the more suppressed the wiggling.

The value is scaled by set_drag_damping_curve() and cached in each joint setting in the joint list.

---

void set_drag_damping_curve(index: int, curve: Curve) 

Sets the drag force damping curve of the bone chain.

---

void set_enable_all_child_collisions(index: int, enabled: bool) 

If enabled is true, all child SpringBoneCollision3Ds are colliding and set_exclude_collision_path() is enabled as an exclusion list at index in the settings.

If enabled is false, you need to manually register all valid collisions with set_collision_path().

---

void set_end_bone(index: int, bone: int) 

Sets the end bone index of the bone chain.

---

void set_end_bone_direction(index: int, bone_direction: BoneDirection) 

Sets the end bone tail direction of the bone chain when is_end_bone_extended() is true.

---

void set_end_bone_length(index: int, length: float) 

Sets the end bone tail length of the bone chain when is_end_bone_extended() is true.

---

void set_end_bone_name(index: int, bone_name: String) 

Sets the end bone name of the bone chain.

Note: End bone must be the root bone or a child of the root bone. If they are the same, the tail must be extended by set_extend_end_bone() to jiggle the bone.

---

void set_exclude_collision_count(index: int, count: int) 

Sets the number of exclude collisions in the exclude collision list at index in the settings when are_all_child_collisions_enabled() is true.

---

void set_exclude_collision_path(index: int, collision: int, node_path: NodePath) 

Sets the node path of the SpringBoneCollision3D at collision in the bone chain's exclude collision list when are_all_child_collisions_enabled() is true.

---

void set_extend_end_bone(index: int, enabled: bool) 

If enabled is true, the end bone is extended to have a tail.

The extended tail config is allocated to the last element in the joint list. In other words, if you set enabled to false, the config of the last element in the joint list has no effect in the simulated result.

---

void set_gravity(index: int, gravity: float) 

Sets the gravity amount of the bone chain. This value is not an acceleration, but a constant velocity of movement in set_gravity_direction().

If gravity is not 0, the modified pose will not return to the original pose since it is always affected by gravity.

The value is scaled by set_gravity_damping_curve() and cached in each joint setting in the joint list.

---

void set_gravity_damping_curve(index: int, curve: Curve) 

Sets the gravity amount damping curve of the bone chain.

---

void set_gravity_direction(index: int, gravity_direction: Vector3) 

Sets the gravity direction of the bone chain. This value is internally normalized and then multiplied by set_gravity().

The value is cached in each joint setting in the joint list.

---

void set_individual_config(index: int, enabled: bool) 

If enabled is true, the config can be edited individually for each joint.

---

void set_joint_drag(index: int, joint: int, drag: float) 

Sets the drag force at joint in the bone chain's joint list when is_config_individual() is true.

---

void set_joint_gravity(index: int, joint: int, gravity: float) 

Sets the gravity amount at joint in the bone chain's joint list when is_config_individual() is true.

---

void set_joint_gravity_direction(index: int, joint: int, gravity_direction: Vector3) 

Sets the gravity direction at joint in the bone chain's joint list when is_config_individual() is true.

---

void set_joint_radius(index: int, joint: int, radius: float) 

Sets the joint radius at joint in the bone chain's joint list when is_config_individual() is true.

---

void set_joint_rotation_axis(index: int, joint: int, axis: RotationAxis) 

Sets the rotation axis at joint in the bone chain's joint list when is_config_individual() is true.

The axes are based on the reference pose's space, if axis is SkeletonModifier3D.ROTATION_AXIS_CUSTOM, you can specify any axis.

In here, the reference pose is the bone pose immediately before the simulation.

Note: The rotation axis and the forward vector shouldn't be colinear to avoid unintended rotation since SpringBoneSimulator3D does not factor in twisting forces.

---

void set_joint_rotation_axis_vector(index: int, joint: int, vector: Vector3) 

Sets the rotation axis vector for the specified joint in the bone chain.

This vector is normalized by an internal process and represents the axis around which the bone chain can rotate.

If the vector length is 0, it is considered synonymous with SkeletonModifier3D.ROTATION_AXIS_ALL.

---

void set_joint_stiffness(index: int, joint: int, stiffness: float) 

Sets the stiffness force at joint in the bone chain's joint list when is_config_individual() is true.

---

void set_radius(index: int, radius: float) 

Sets the joint radius of the bone chain. It is used to move and slide with the SpringBoneCollision3D in the collision list.

The value is scaled by set_radius_damping_curve() and cached in each joint setting in the joint list.

---

void set_radius_damping_curve(index: int, curve: Curve) 

Sets the joint radius damping curve of the bone chain.

---

void set_root_bone(index: int, bone: int) 

Sets the root bone index of the bone chain.

---

void set_root_bone_name(index: int, bone_name: String) 

Sets the root bone name of the bone chain.

---

void set_rotation_axis(index: int, axis: RotationAxis) 

Sets the rotation axis of the bone chain. If set to a specific axis, it acts like a hinge joint. The value is cached in each joint setting in the joint list.

The axes are based on the reference pose's space, if axis is SkeletonModifier3D.ROTATION_AXIS_CUSTOM, you can specify any axis.

In here, the reference pose is the bone pose immediately before the simulation.

Note: The rotation axis vector and the forward vector shouldn't be colinear to avoid unintended rotation since SpringBoneSimulator3D does not factor in twisting forces.

---

void set_rotation_axis_vector(index: int, vector: Vector3) 

Sets the rotation axis vector of the bone chain. The value is cached in each joint setting in the joint list.

This vector is normalized by an internal process and represents the axis around which the bone chain can rotate.

If the vector length is 0, it is considered synonymous with SkeletonModifier3D.ROTATION_AXIS_ALL.

---

void set_stiffness(index: int, stiffness: float) 

Sets the stiffness force of the bone chain. The greater the value, the faster it recovers to its initial pose.

If stiffness is 0, the modified pose will not return to the original pose.

The value is scaled by set_stiffness_damping_curve() and cached in each joint setting in the joint list.

---

void set_stiffness_damping_curve(index: int, curve: Curve) 

Sets the stiffness force damping curve of the bone chain.
# Sprite2D

Inherits: Node2D < CanvasItem < Node < Object

General-purpose sprite node.

## Description

A node that displays a 2D texture. The texture displayed can be a region from a larger atlas texture, or a frame from a sprite sheet animation.

## Tutorials

- Instancing Demo [https://godotengine.org/asset-library/asset/2716]

## Properties

bool | centered | true
bool | flip_h | false
bool | flip_v | false
int | frame | 0
Vector2i | frame_coords | Vector2i(0, 0)
int | hframes | 1
Vector2 | offset | Vector2(0, 0)
bool | region_enabled | false
bool | region_filter_clip_enabled | false
Rect2 | region_rect | Rect2(0, 0, 0, 0)
Texture2D | texture |
int | vframes | 1

## Methods

Rect2 | get_rect() const
bool | is_pixel_opaque(pos: Vector2) const

---

## Signals

frame_changed() 

Emitted when the frame changes.

---

texture_changed() 

Emitted when the texture changes.

---

## Property Descriptions

bool centered = true 

- void set_centered(value: bool)
- bool is_centered()

If true, texture is centered.

Note: For games with a pixel art aesthetic, textures may appear deformed when centered. This is caused by their position being between pixels. To prevent this, set this property to false, or consider enabling ProjectSettings.rendering/2d/snap/snap_2d_vertices_to_pixel and ProjectSettings.rendering/2d/snap/snap_2d_transforms_to_pixel.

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

Vector2 offset = Vector2(0, 0) 

- void set_offset(value: Vector2)
- Vector2 get_offset()

The texture's drawing offset.

Note: When you increase offset.y in Sprite2D, the sprite moves downward on screen (i.e., +Y is down).

---

bool region_enabled = false 

- void set_region_enabled(value: bool)
- bool is_region_enabled()

If true, texture is cut from a larger atlas texture. See region_rect.

Note: When using a custom Shader on a Sprite2D, the UV shader built-in will refer to the entire texture space. Use the REGION_RECT built-in to get the currently visible region defined in region_rect instead. See CanvasItem shaders for details.

---

bool region_filter_clip_enabled = false 

- void set_region_filter_clip_enabled(value: bool)
- bool is_region_filter_clip_enabled()

If true, the area outside of the region_rect is clipped to avoid bleeding of the surrounding texture pixels. region_enabled must be true.

---

Rect2 region_rect = Rect2(0, 0, 0, 0) 

- void set_region_rect(value: Rect2)
- Rect2 get_region_rect()

The region of the atlas texture to display. region_enabled must be true.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

Texture2D object to draw.

---

int vframes = 1 

- void set_vframes(value: int)
- int get_vframes()

The number of rows in the sprite sheet. When this property is changed, frame is adjusted so that the same visual frame is maintained (same row and column). If that's impossible, frame is reset to 0.

---

## Method Descriptions

Rect2 get_rect() const 

Returns a Rect2 representing the Sprite2D's boundary in local coordinates.

Example: Detect if the Sprite2D was clicked:

```
func _input(event):
    if event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
        if get_rect().has_point(to_local(event.position)):
            print("A click!")
```

```
public override void _Input(InputEvent @event)
{
    if (@event is InputEventMouseButton inputEventMouse)
    {
        if (inputEventMouse.Pressed && inputEventMouse.ButtonIndex == MouseButton.Left)
        {
            if (GetRect().HasPoint(ToLocal(inputEventMouse.Position)))
            {
                GD.Print("A click!");
            }
        }
    }
}
```

---

bool is_pixel_opaque(pos: Vector2) const 

Returns true if the pixel at the given position is opaque, false otherwise. Also returns false if the given position is out of bounds or this sprite's texture is null. pos is in local coordinates.
