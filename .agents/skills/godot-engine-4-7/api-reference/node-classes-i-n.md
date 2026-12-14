# IKModifier3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

Inherited By: ChainIK3D, TwoBoneIK3D

A node for inverse kinematics which may modify more than one bone.

## Description

Base class of SkeletonModifier3Ds that has some joint lists and applies inverse kinematics. This class has some structs, enums, and helper methods which are useful to solve inverse kinematics.

## Tutorials

- Inverse Kinematics Returns to Godot 4.6 - IKModifier3D [https://godotengine.org/article/inverse-kinematics-returns-to-godot-4-6/#ikmodifier3d-and-7-child-classes]

## Properties

bool | mutable_bone_axes | true

## Methods

void | clear_settings()
int | get_setting_count() const
void | reset()
void | set_setting_count(count: int)

---

## Property Descriptions

bool mutable_bone_axes = true 

- void set_mutable_bone_axes(value: bool)
- bool are_bone_axes_mutable()

If true, the solver retrieves the bone axis from the bone pose every frame.

If false, the solver retrieves the bone axis from the bone rest and caches it, which increases performance slightly, but position changes in the bone pose made before processing this IKModifier3D are ignored.

---

## Method Descriptions

void clear_settings() 

Clears all settings.

---

int get_setting_count() const 

Returns the number of settings.

---

void reset() 

Resets a state with respect to the current bone pose.

---

void set_setting_count(count: int) 

Sets the number of settings.
# ImporterMeshInstance3D

Inherits: Node3D < Node < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Properties

ShadowCastingSetting | cast_shadow | 1
int | layer_mask | 1
ImporterMesh | mesh |
NodePath | skeleton_path | NodePath("")
Skin | skin |
float | visibility_range_begin | 0.0
float | visibility_range_begin_margin | 0.0
float | visibility_range_end | 0.0
float | visibility_range_end_margin | 0.0
VisibilityRangeFadeMode | visibility_range_fade_mode | 0

---

## Property Descriptions

ShadowCastingSetting cast_shadow = 1 

- void set_cast_shadows_setting(value: ShadowCastingSetting)
- ShadowCastingSetting get_cast_shadows_setting()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int layer_mask = 1 

- void set_layer_mask(value: int)
- int get_layer_mask()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

ImporterMesh mesh 

- void set_mesh(value: ImporterMesh)
- ImporterMesh get_mesh()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

NodePath skeleton_path = NodePath("") 

- void set_skeleton_path(value: NodePath)
- NodePath get_skeleton_path()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Skin skin 

- void set_skin(value: Skin)
- Skin get_skin()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float visibility_range_begin = 0.0 

- void set_visibility_range_begin(value: float)
- float get_visibility_range_begin()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float visibility_range_begin_margin = 0.0 

- void set_visibility_range_begin_margin(value: float)
- float get_visibility_range_begin_margin()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float visibility_range_end = 0.0 

- void set_visibility_range_end(value: float)
- float get_visibility_range_end()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float visibility_range_end_margin = 0.0 

- void set_visibility_range_end_margin(value: float)
- float get_visibility_range_end_margin()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

VisibilityRangeFadeMode visibility_range_fade_mode = 0 

- void set_visibility_range_fade_mode(value: VisibilityRangeFadeMode)
- VisibilityRangeFadeMode get_visibility_range_fade_mode()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# InstancePlaceholder

Inherits: Node < Object

Placeholder for the root Node of a PackedScene.

## Description

Turning on the option Load As Placeholder for an instantiated scene in the editor causes it to be replaced by an InstancePlaceholder when running the game, this will not replace the node in the editor. This makes it possible to delay actually loading the scene until calling create_instance(). This is useful to avoid loading large scenes all at once by loading parts of it selectively.

Note: Like Node, InstancePlaceholder does not have a transform. This causes any child nodes to be positioned relatively to the Viewport origin, rather than their parent as displayed in the editor. Replacing the placeholder with a scene with a transform will transform children relatively to their parent again.

## Methods

Node | create_instance(replace: bool = false, custom_scene: PackedScene = null)
String | get_instance_path() const
Dictionary | get_stored_values(with_order: bool = false)

---

## Method Descriptions

Node create_instance(replace: bool = false, custom_scene: PackedScene = null) 

Call this method to actually load in the node. The created node will be placed as a sibling above the InstancePlaceholder in the scene tree. The Node's reference is also returned for convenience.

Note: create_instance() is not thread-safe. Use Object.call_deferred() if calling from a thread.

---

String get_instance_path() const 

Gets the path to the PackedScene resource file that is loaded by default when calling create_instance(). Not thread-safe. Use Object.call_deferred() if calling from a thread.

---

Dictionary get_stored_values(with_order: bool = false) 

Returns the list of properties that will be applied to the node when create_instance() is called.

If with_order is true, a key named .order (note the leading period) is added to the dictionary. This .order key is an Array of String property names specifying the order in which properties will be applied (with index 0 being the first).
# ItemList

Inherits: Control < CanvasItem < Node < Object

A vertical list of selectable items with one or multiple columns.

## Description

This control provides a vertical list of selectable items that may be in a single or in multiple columns, with each item having options for text and an icon. Tooltips are supported and may be different for every item in the list.

Selectable items in the list may be selected or deselected and multiple selection may be enabled. Selection with right mouse button may also be enabled to allow use of popup context menus. Items may also be "activated" by double-clicking them or by pressing Enter.

Item text only supports single-line strings. Newline characters (e.g. \n) in the string won't produce a newline. Text wrapping is enabled in ICON_MODE_TOP mode, but the column's width is adjusted to fully fit its content by default. You need to set fixed_column_width greater than zero to wrap the text.

All set_* methods allow negative item indices, i.e. -1 to access the last item, -2 to select the second-to-last item, and so on.

Incremental search: Like PopupMenu and Tree, ItemList supports searching within the list while the control is focused. Press a key that matches the first letter of an item's name to select the first item starting with the given letter. After that point, there are two ways to perform incremental search: 1) Press the same key again before the timeout duration to select the next item starting with the same letter. 2) Press letter keys that match the rest of the word before the timeout duration to match to select the item in question directly. Both of these actions will be reset to the beginning of the list if the timeout duration has passed since the last keystroke was registered. You can adjust the timeout duration by changing ProjectSettings.gui/timers/incremental_search_max_interval_msec.

## Properties

bool | allow_reselect | false
bool | allow_rmb_select | false
bool | allow_search | true
bool | auto_height | false
bool | auto_width | false
bool | clip_contents | true (overrides Control)
int | fixed_column_width | 0
Vector2i | fixed_icon_size | Vector2i(0, 0)
FocusMode | focus_mode | 2 (overrides Control)
IconMode | icon_mode | 1
float | icon_scale | 1.0
int | item_count | 0
bool | item_{index}/disabled | false
Texture2D | item_{index}/icon |
bool | item_{index}/selectable | true
String | item_{index}/text | ""
int | max_columns | 1
int | max_text_lines | 1
bool | same_column_width | false
ScrollHintMode | scroll_hint_mode | 0
SelectMode | select_mode | 0
OverrunBehavior | text_overrun_behavior | 3
bool | tile_scroll_hint | false
bool | wraparound_items | true

## Methods

int | add_icon_item(icon: Texture2D, selectable: bool = true)
int | add_item(text: String, icon: Texture2D = null, selectable: bool = true)
void | center_on_current(center_verically: bool = true, center_horizontally: bool = true)
void | clear()
void | deselect(idx: int)
void | deselect_all()
void | ensure_current_is_visible()
void | force_update_list_size()
HScrollBar | get_h_scroll_bar()
int | get_item_at_position(position: Vector2, exact: bool = false) const
AutoTranslateMode | get_item_auto_translate_mode(idx: int) const
Color | get_item_custom_bg_color(idx: int) const
Color | get_item_custom_fg_color(idx: int) const
Texture2D | get_item_icon(idx: int) const
Color | get_item_icon_modulate(idx: int) const
Rect2 | get_item_icon_region(idx: int) const
String | get_item_language(idx: int) const
Variant | get_item_metadata(idx: int) const
Rect2 | get_item_rect(idx: int, expand: bool = true) const
String | get_item_text(idx: int) const
TextDirection | get_item_text_direction(idx: int) const
String | get_item_tooltip(idx: int) const
PackedInt32Array | get_selected_items()
VScrollBar | get_v_scroll_bar()
bool | is_anything_selected()
bool | is_item_disabled(idx: int) const
bool | is_item_icon_transposed(idx: int) const
bool | is_item_selectable(idx: int) const
bool | is_item_tooltip_enabled(idx: int) const
bool | is_selected(idx: int) const
void | move_item(from_idx: int, to_idx: int)
void | remove_item(idx: int)
void | select(idx: int, single: bool = true)
void | set_item_auto_translate_mode(idx: int, mode: AutoTranslateMode)
void | set_item_custom_bg_color(idx: int, custom_bg_color: Color)
void | set_item_custom_fg_color(idx: int, custom_fg_color: Color)
void | set_item_disabled(idx: int, disabled: bool)
void | set_item_icon(idx: int, icon: Texture2D)
void | set_item_icon_modulate(idx: int, modulate: Color)
void | set_item_icon_region(idx: int, rect: Rect2)
void | set_item_icon_transposed(idx: int, transposed: bool)
void | set_item_language(idx: int, language: String)
void | set_item_metadata(idx: int, metadata: Variant)
void | set_item_selectable(idx: int, selectable: bool)
void | set_item_text(idx: int, text: String)
void | set_item_text_direction(idx: int, direction: TextDirection)
void | set_item_tooltip(idx: int, tooltip: String)
void | set_item_tooltip_enabled(idx: int, enable: bool)
void | sort_items_by_text()

## Theme Properties

Color | font_color | Color(0.65, 0.65, 0.65, 1)
Color | font_hovered_color | Color(0.95, 0.95, 0.95, 1)
Color | font_hovered_selected_color | Color(1, 1, 1, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_selected_color | Color(1, 1, 1, 1)
Color | guide_color | Color(0.7, 0.7, 0.7, 0.25)
Color | scroll_hint_color | Color(0, 0, 0, 1)
int | h_separation | 4
int | icon_margin | 4
int | line_separation | 2
int | outline_size | 0
int | v_separation | 4
Font | font |
int | font_size |
Texture2D | scroll_hint |
StyleBox | cursor |
StyleBox | cursor_unfocused |
StyleBox | focus |
StyleBox | hovered |
StyleBox | hovered_selected |
StyleBox | hovered_selected_focus |
StyleBox | panel |
StyleBox | selected |
StyleBox | selected_focus |

---

## Signals

empty_clicked(at_position: Vector2, mouse_button_index: int) 

Emitted when any mouse click is issued within the rect of the list but on empty space.

at_position is the click position in this control's local coordinate system.

---

item_activated(index: int) 

Emitted when specified list item is activated via double-clicking or by pressing Enter.

---

item_clicked(index: int, at_position: Vector2, mouse_button_index: int) 

Emitted when specified list item has been clicked with any mouse button.

at_position is the click position in this control's local coordinate system.

---

item_selected(index: int) 

Emitted when specified item has been selected. Only applicable in single selection mode.

allow_reselect must be enabled to reselect an item.

---

multi_selected(index: int, selected: bool) 

Emitted when a multiple selection is altered on a list allowing multiple selection.

---

## Enumerations

enum IconMode
IconMode ICON_MODE_TOP = 0

Icon is drawn above the text.

IconMode ICON_MODE_LEFT = 1

Icon is drawn to the left of the text.

---

enum SelectMode
SelectMode SELECT_SINGLE = 0

Only allow selecting a single item.

SelectMode SELECT_MULTI = 1

Allows selecting multiple items by holding Ctrl or Shift.

SelectMode SELECT_TOGGLE = 2

Allows selecting multiple items by toggling them on and off.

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

If true, the currently selected item can be selected again.

---

bool allow_rmb_select = false 

- void set_allow_rmb_select(value: bool)
- bool get_allow_rmb_select()

If true, right mouse button click can select items.

---

bool allow_search = true 

- void set_allow_search(value: bool)
- bool get_allow_search()

If true, allows navigating the ItemList with letter keys through incremental search.

---

bool auto_height = false 

- void set_auto_height(value: bool)
- bool has_auto_height()

If true, the control will automatically resize the height to fit its content.

---

bool auto_width = false 

- void set_auto_width(value: bool)
- bool has_auto_width()

If true, the control will automatically resize the width to fit its content.

---

int fixed_column_width = 0 

- void set_fixed_column_width(value: int)
- int get_fixed_column_width()

The width all columns will be adjusted to.

A value of zero disables the adjustment, each item will have a width equal to the width of its content and the columns will have an uneven width.

---

Vector2i fixed_icon_size = Vector2i(0, 0) 

- void set_fixed_icon_size(value: Vector2i)
- Vector2i get_fixed_icon_size()

The size all icons will be adjusted to.

If either X or Y component is not greater than zero, icon size won't be affected.

---

IconMode icon_mode = 1 

- void set_icon_mode(value: IconMode)
- IconMode get_icon_mode()

The icon position, whether above or to the left of the text. See the IconMode constants.

---

float icon_scale = 1.0 

- void set_icon_scale(value: float)
- float get_icon_scale()

The scale of icon applied after fixed_icon_size and transposing takes effect.

---

int item_count = 0 

- void set_item_count(value: int)
- int get_item_count()

The number of items currently in the list.

---

bool item_{index}/disabled = false 

If true, the item at index is disabled.

Note: index is a value in the 0 .. item_count - 1 range.

---

Texture2D item_{index}/icon 

The icon of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool item_{index}/selectable = true 

If true, the item at index is selectable.

Note: index is a value in the 0 .. item_count - 1 range.

---

String item_{index}/text = "" 

The text of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

int max_columns = 1 

- void set_max_columns(value: int)
- int get_max_columns()

Maximum columns the list will have.

If greater than zero, the content will be split among the specified columns.

A value of zero means unlimited columns, i.e. all items will be put in the same row.

---

int max_text_lines = 1 

- void set_max_text_lines(value: int)
- int get_max_text_lines()

Maximum lines of text allowed in each item. Space will be reserved even when there is not enough lines of text to display.

Note: This property takes effect only when icon_mode is ICON_MODE_TOP. To make the text wrap, fixed_column_width should be greater than zero.

---

bool same_column_width = false 

- void set_same_column_width(value: bool)
- bool is_same_column_width()

Whether all columns will have the same width.

If true, the width is equal to the largest column width of all columns.

---

ScrollHintMode scroll_hint_mode = 0 

- void set_scroll_hint_mode(value: ScrollHintMode)
- ScrollHintMode get_scroll_hint_mode()

The way which scroll hints (indicators that show that the content can still be scrolled in a certain direction) will be shown.

---

SelectMode select_mode = 0 

- void set_select_mode(value: SelectMode)
- SelectMode get_select_mode()

Allows single or multiple item selection. See the SelectMode constants.

---

OverrunBehavior text_overrun_behavior = 3 

- void set_text_overrun_behavior(value: OverrunBehavior)
- OverrunBehavior get_text_overrun_behavior()

The clipping behavior when the text exceeds an item's bounding rectangle.

---

bool tile_scroll_hint = false 

- void set_tile_scroll_hint(value: bool)
- bool is_scroll_hint_tiled()

If true, the scroll hint texture will be tiled instead of stretched. See scroll_hint_mode.

---

bool wraparound_items = true 

- void set_wraparound_items(value: bool)
- bool has_wraparound_items()

If true, the control will automatically move items into a new row to fit its content. See also HFlowContainer for this behavior.

If false, the control will add a horizontal scrollbar to make all items visible.

---

## Method Descriptions

int add_icon_item(icon: Texture2D, selectable: bool = true) 

Adds an item to the item list with no text, only an icon. Returns the index of an added item.

---

int add_item(text: String, icon: Texture2D = null, selectable: bool = true) 

Adds an item to the item list with specified text. Returns the index of an added item.

Specify an icon, or use null as the icon for a list item with no icon.

If selectable is true, the list item will be selectable.

---

void center_on_current(center_verically: bool = true, center_horizontally: bool = true) 

Ensures the currently selected item (the first selected item if multiple selection is enabled) is visible, adjusting the scroll position as necessary to place the item at the center of the list if possible. See also ensure_current_is_visible().

Fails and prints an error if both arguments are false.

---

void clear() 

Removes all items from the list.

---

void deselect(idx: int) 

Ensures the item associated with the specified index is not selected.

---

void deselect_all() 

Ensures there are no items selected.

---

void ensure_current_is_visible() 

Ensures the currently selected item (the first selected item if multiple selection is enabled) is visible, adjusting the scroll position as necessary. See also center_on_current().

---

void force_update_list_size() 

Forces an update to the list size based on its items. This happens automatically whenever size of the items, or other relevant settings like auto_height, change. The method can be used to trigger the update ahead of next drawing pass.

---

HScrollBar get_h_scroll_bar() 

Returns the horizontal scrollbar.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their CanvasItem.visible property.

---

int get_item_at_position(position: Vector2, exact: bool = false) const 

Returns the item index at the given position.

When there is no item at that point, -1 will be returned if exact is true, and the closest item index will be returned otherwise.

Note: The returned value is unreliable if called right after modifying the ItemList, before it redraws in the next frame.

---

AutoTranslateMode get_item_auto_translate_mode(idx: int) const 

Returns item's auto translate mode.

---

Color get_item_custom_bg_color(idx: int) const 

Returns the custom background color of the item specified by idx index.

---

Color get_item_custom_fg_color(idx: int) const 

Returns the custom foreground color of the item specified by idx index.

---

Texture2D get_item_icon(idx: int) const 

Returns the icon associated with the specified index.

---

Color get_item_icon_modulate(idx: int) const 

Returns a Color modulating item's icon at the specified index.

---

Rect2 get_item_icon_region(idx: int) const 

Returns the region of item's icon used. The whole icon will be used if the region has no area.

---

String get_item_language(idx: int) const 

Returns item's text language code.

---

Variant get_item_metadata(idx: int) const 

Returns the metadata value of the specified index.

---

Rect2 get_item_rect(idx: int, expand: bool = true) const 

Returns the position and size of the item with the specified index, in the coordinate system of the ItemList node. If expand is true the last column expands to fill the rest of the row.

Note: The returned value is unreliable if called right after modifying the ItemList, before it redraws in the next frame.

---

String get_item_text(idx: int) const 

Returns the text associated with the specified index.

---

TextDirection get_item_text_direction(idx: int) const 

Returns item's text base writing direction.

---

String get_item_tooltip(idx: int) const 

Returns the tooltip hint associated with the specified index.

---

PackedInt32Array get_selected_items() 

Returns an array with the indexes of the selected items.

---

VScrollBar get_v_scroll_bar() 

Returns the vertical scrollbar.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their CanvasItem.visible property.

---

bool is_anything_selected() 

Returns true if one or more items are selected.

---

bool is_item_disabled(idx: int) const 

Returns true if the item at the specified index is disabled.

---

bool is_item_icon_transposed(idx: int) const 

Returns true if the item icon will be drawn transposed, i.e. the X and Y axes are swapped.

---

bool is_item_selectable(idx: int) const 

Returns true if the item at the specified index is selectable.

---

bool is_item_tooltip_enabled(idx: int) const 

Returns true if the tooltip is enabled for specified item index.

---

bool is_selected(idx: int) const 

Returns true if the item at the specified index is currently selected.

---

void move_item(from_idx: int, to_idx: int) 

Moves item from index from_idx to to_idx.

---

void remove_item(idx: int) 

Removes the item specified by idx index from the list.

---

void select(idx: int, single: bool = true) 

Selects the item at the specified index.

Note: This method does not trigger the item selection signal.

---

void set_item_auto_translate_mode(idx: int, mode: AutoTranslateMode) 

Sets the auto translate mode of the item associated with the specified index.

Items use Node.AUTO_TRANSLATE_MODE_INHERIT by default, which uses the same auto translate mode as the ItemList itself.

---

void set_item_custom_bg_color(idx: int, custom_bg_color: Color) 

Sets the background color of the item specified by idx index to the specified Color.

---

void set_item_custom_fg_color(idx: int, custom_fg_color: Color) 

Sets the foreground color of the item specified by idx index to the specified Color.

---

void set_item_disabled(idx: int, disabled: bool) 

Disables (or enables) the item at the specified index.

Disabled items cannot be selected and do not trigger activation signals (when double-clicking or pressing Enter).

---

void set_item_icon(idx: int, icon: Texture2D) 

Sets (or replaces) the icon's Texture2D associated with the specified index.

---

void set_item_icon_modulate(idx: int, modulate: Color) 

Sets a modulating Color of the item associated with the specified index.

---

void set_item_icon_region(idx: int, rect: Rect2) 

Sets the region of item's icon used. The whole icon will be used if the region has no area.

---

void set_item_icon_transposed(idx: int, transposed: bool) 

Sets whether the item icon will be drawn transposed.

---

void set_item_language(idx: int, language: String) 

Sets the language code of the text for the item at the given index to language. This is used for line-breaking and text shaping algorithms. If language is empty, the current locale is used.

---

void set_item_metadata(idx: int, metadata: Variant) 

Sets a value (of any type) to be stored with the item associated with the specified index.

---

void set_item_selectable(idx: int, selectable: bool) 

Allows or disallows selection of the item associated with the specified index.

---

void set_item_text(idx: int, text: String) 

Sets text of the item associated with the specified index.

---

void set_item_text_direction(idx: int, direction: TextDirection) 

Sets item's text base writing direction.

---

void set_item_tooltip(idx: int, tooltip: String) 

Sets the tooltip hint for the item associated with the specified index.

---

void set_item_tooltip_enabled(idx: int, enable: bool) 

Sets whether the tooltip hint is enabled for specified item index.

---

void sort_items_by_text() 

Sorts items in the list by their text.

---

## Theme Property Descriptions

Color font_color = Color(0.65, 0.65, 0.65, 1) 

Default text Color of the item.

---

Color font_hovered_color = Color(0.95, 0.95, 0.95, 1) 

Text Color used when the item is hovered and not selected yet.

---

Color font_hovered_selected_color = Color(1, 1, 1, 1) 

Text Color used when the item is hovered and selected.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the item.

---

Color font_selected_color = Color(1, 1, 1, 1) 

Text Color used when the item is selected, but not hovered.

---

Color guide_color = Color(0.7, 0.7, 0.7, 0.25) 

Color of the guideline. The guideline is a line drawn between each row of items.

---

Color scroll_hint_color = Color(0, 0, 0, 1) 

Color used to modulate the scroll_hint texture.

---

int h_separation = 4 

The horizontal spacing between items.

---

int icon_margin = 4 

The spacing between item's icon and text.

---

int line_separation = 2 

The vertical spacing between each line of text.

---

int outline_size = 0 

The size of the item text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int v_separation = 4 

The vertical spacing between items.

---

Font font 

Font of the item's text.

---

int font_size 

Font size of the item's text.

---

Texture2D scroll_hint 

The indicator that will be shown when the content can still be scrolled. See scroll_hint_mode.

---

StyleBox cursor 

StyleBox used for the cursor, when the ItemList is being focused.

---

StyleBox cursor_unfocused 

StyleBox used for the cursor, when the ItemList is not being focused.

---

StyleBox focus 

The focused style for the ItemList, drawn on top of everything.

---

StyleBox hovered 

StyleBox for the hovered, but not selected items.

---

StyleBox hovered_selected 

StyleBox for the hovered and selected items, used when the ItemList is not being focused.

---

StyleBox hovered_selected_focus 

StyleBox for the hovered and selected items, used when the ItemList is being focused.

---

StyleBox panel 

The background style for the ItemList.

---

StyleBox selected 

StyleBox for the selected items, used when the ItemList is not being focused.

---

StyleBox selected_focus 

StyleBox for the selected items, used when the ItemList is being focused.
# IterateIK3D

Inherits: ChainIK3D < IKModifier3D < SkeletonModifier3D < Node3D < Node < Object

Inherited By: CCDIK3D, FABRIK3D, JacobianIK3D

A SkeletonModifier3D to approach the goal by repeating small rotations.

## Description

Base class of SkeletonModifier3D to approach the goal by repeating small rotations.

Each bone chain (setting) has one effector, which is processed in order of the setting list. You can set some limitations for each joint.

Note: All the methods in this class take an index parameter. This parameter specifies which setting list entry to return if the IK has multiple entries (e.g. settings//target_node).

## Properties

float | angular_delta_limit | 0.034906585
bool | deterministic | false
int | max_iterations | 4
float | min_distance | 0.001
int | setting_count | 0

## Methods

JointLimitation3D | get_joint_limitation(index: int, joint: int) const
SecondaryDirection | get_joint_limitation_right_axis(index: int, joint: int) const
Vector3 | get_joint_limitation_right_axis_vector(index: int, joint: int) const
Quaternion | get_joint_limitation_rotation_offset(index: int, joint: int) const
RotationAxis | get_joint_rotation_axis(index: int, joint: int) const
Vector3 | get_joint_rotation_axis_vector(index: int, joint: int) const
NodePath | get_target_node(index: int) const
void | set_joint_limitation(index: int, joint: int, limitation: JointLimitation3D)
void | set_joint_limitation_right_axis(index: int, joint: int, direction: SecondaryDirection)
void | set_joint_limitation_right_axis_vector(index: int, joint: int, vector: Vector3)
void | set_joint_limitation_rotation_offset(index: int, joint: int, offset: Quaternion)
void | set_joint_rotation_axis(index: int, joint: int, axis: RotationAxis)
void | set_joint_rotation_axis_vector(index: int, joint: int, axis_vector: Vector3)
void | set_target_node(index: int, target_node: NodePath)

---

## Property Descriptions

float angular_delta_limit = 0.034906585 

- void set_angular_delta_limit(value: float)
- float get_angular_delta_limit()

The maximum amount each bone can rotate in a single iteration.

Note: This limitation is applied during each iteration. For example, if max_iterations is 4 and angular_delta_limit is 5 degrees, the maximum rotation possible in a single frame is 20 degrees.

---

bool deterministic = false 

- void set_deterministic(value: bool)
- bool is_deterministic()

If false, the result is calculated from the previous frame's IterateIK3D result as the initial state.

If true, the previous frame's IterateIK3D result is discarded. At this point, the new result is calculated from the bone pose excluding the IterateIK3D as the initial state. This means the result will be always equal as long as the target position and the previous bone pose are the same. However, if angular_delta_limit and max_iterations are set too small, the end bone of the chain will never reach the target.

---

int max_iterations = 4 

- void set_max_iterations(value: int)
- int get_max_iterations()

The number of iteration loops used by the IK solver to produce more accurate results.

---

float min_distance = 0.001 

- void set_min_distance(value: float)
- float get_min_distance()

The minimum distance between the end bone and the target. If the distance is below this value, the IK solver stops any further iterations.

---

int setting_count = 0 

- void set_setting_count(value: int)
- int get_setting_count()

The number of settings.

---

## Method Descriptions

JointLimitation3D get_joint_limitation(index: int, joint: int) const 

Returns the joint limitation at joint in the bone chain's joint list.

---

SecondaryDirection get_joint_limitation_right_axis(index: int, joint: int) const 

Returns the joint limitation right axis at joint in the bone chain's joint list.

---

Vector3 get_joint_limitation_right_axis_vector(index: int, joint: int) const 

Returns the joint limitation right axis vector at joint in the bone chain's joint list.

If get_joint_limitation_right_axis() is SkeletonModifier3D.SECONDARY_DIRECTION_NONE, this method returns Vector3(0, 0, 0).

---

Quaternion get_joint_limitation_rotation_offset(index: int, joint: int) const 

Returns the joint limitation rotation offset at joint in the bone chain's joint list.

Rotation is done in the local space which is constructed by the bone direction (in general parent to child) as the +Y axis and get_joint_limitation_right_axis_vector() as the +X axis.

If the +X and +Y axes are not orthogonal, the +X axis is implicitly modified to make it orthogonal.

Also, if the length of get_joint_limitation_right_axis_vector() is zero, the space is created by rotating the reference pose using the shortest arc that rotates the +Y axis of the reference pose to match the bone direction.

In here, the reference pose is the bone pose immediately before processing IK.

---

RotationAxis get_joint_rotation_axis(index: int, joint: int) const 

Returns the rotation axis at joint in the bone chain's joint list.

---

Vector3 get_joint_rotation_axis_vector(index: int, joint: int) const 

Returns the rotation axis vector for the specified joint in the bone chain. This vector represents the axis around which the joint can rotate. It is determined based on the rotation axis set for the joint.

If get_joint_rotation_axis() is SkeletonModifier3D.ROTATION_AXIS_ALL, this method returns Vector3(0, 0, 0).

---

NodePath get_target_node(index: int) const 

Returns the target node that the end bone is trying to reach.

---

void set_joint_limitation(index: int, joint: int, limitation: JointLimitation3D) 

Sets the joint limitation at joint in the bone chain's joint list.

---

void set_joint_limitation_right_axis(index: int, joint: int, direction: SecondaryDirection) 

Sets the joint limitation right axis at joint in the bone chain's joint list.

---

void set_joint_limitation_right_axis_vector(index: int, joint: int, vector: Vector3) 

Sets the optional joint limitation right axis vector at joint in the bone chain's joint list.

---

void set_joint_limitation_rotation_offset(index: int, joint: int, offset: Quaternion) 

Sets the joint limitation rotation offset at joint in the bone chain's joint list.

Rotation is done in the local space which is constructed by the bone direction (in general parent to child) as the +Y axis and get_joint_limitation_right_axis_vector() as the +X axis.

If the +X and +Y axes are not orthogonal, the +X axis is implicitly modified to make it orthogonal.

Also, if the length of get_joint_limitation_right_axis_vector() is zero, the space is created by rotating the reference pose using the shortest arc that rotates the +Y axis of the reference pose to match the bone direction.

In here, the reference pose is the bone pose immediately before processing IK.

---

void set_joint_rotation_axis(index: int, joint: int, axis: RotationAxis) 

Sets the rotation axis at joint in the bone chain's joint list.

The axes are based on the reference pose's space, if axis is SkeletonModifier3D.ROTATION_AXIS_CUSTOM, you can specify any axis.

In here, the reference pose is the bone pose immediately before processing IK.

Note: The rotation axis and the forward vector shouldn't be colinear to avoid unintended rotation since ChainIK3D does not factor in twisting forces.

---

void set_joint_rotation_axis_vector(index: int, joint: int, axis_vector: Vector3) 

Sets the rotation axis vector for the specified joint in the bone chain.

This vector is normalized by an internal process and represents the axis around which the bone chain can rotate.

If the vector length is 0, it is considered synonymous with SkeletonModifier3D.ROTATION_AXIS_ALL.

---

void set_target_node(index: int, target_node: NodePath) 

Sets the target node that the end bone is trying to reach.
# JacobianIK3D

Inherits: IterateIK3D < ChainIK3D < IKModifier3D < SkeletonModifier3D < Node3D < Node < Object

Jacobian transpose based inverse kinematics solver.

## Description

JacobianIK3D calculates rotations for all joints simultaneously, producing natural and smooth movement. It is particularly suited for biological animations.

The resulting twist around the forward vector will always be kept from the previous pose.

Note: It converges more slowly than other IK solvers, leading to gentler and less immediate tracking of targets.
# Joint2D

Inherits: Node2D < CanvasItem < Node < Object

Inherited By: DampedSpringJoint2D, GrooveJoint2D, PinJoint2D

Abstract base class for all 2D physics joints.

## Description

Abstract base class for all joints in 2D physics. 2D joints bind together two physics bodies (node_a and node_b) and apply a constraint.

## Properties

float | bias | 0.0
bool | disable_collision | true
NodePath | node_a | NodePath("")
NodePath | node_b | NodePath("")

## Methods

RID | get_rid() const

---

## Property Descriptions

float bias = 0.0 

- void set_bias(value: float)
- float get_bias()

When node_a and node_b move in different directions the bias controls how fast the joint pulls them back to their original position. The lower the bias the more the two bodies can pull on the joint.

When set to 0, the default value from ProjectSettings.physics/2d/solver/default_constraint_bias is used.

---

bool disable_collision = true 

- void set_exclude_nodes_from_collision(value: bool)
- bool get_exclude_nodes_from_collision()

If true, the two bodies bound together do not collide with each other.

---

NodePath node_a = NodePath("") 

- void set_node_a(value: NodePath)
- NodePath get_node_a()

Path to the first body (A) attached to the joint. The node must inherit PhysicsBody2D.

---

NodePath node_b = NodePath("") 

- void set_node_b(value: NodePath)
- NodePath get_node_b()

Path to the second body (B) attached to the joint. The node must inherit PhysicsBody2D.

---

## Method Descriptions

RID get_rid() const 

Returns the joint's internal RID from the PhysicsServer2D.
# Joint3D

Inherits: Node3D < Node < Object

Inherited By: ConeTwistJoint3D, Generic6DOFJoint3D, HingeJoint3D, PinJoint3D, SliderJoint3D

Abstract base class for all 3D physics joints.

## Description

Abstract base class for all joints in 3D physics. 3D joints bind together two physics bodies (node_a and node_b) and apply a constraint. If only one body is defined, it is attached to a fixed StaticBody3D without collision shapes.

## Tutorials

- 3D Truck Town Demo [https://godotengine.org/asset-library/asset/2752]

## Properties

bool | exclude_nodes_from_collision | true
NodePath | node_a | NodePath("")
NodePath | node_b | NodePath("")
int | solver_priority | 1

## Methods

RID | get_rid() const

---

## Property Descriptions

bool exclude_nodes_from_collision = true 

- void set_exclude_nodes_from_collision(value: bool)
- bool get_exclude_nodes_from_collision()

If true, the two bodies bound together do not collide with each other.

---

NodePath node_a = NodePath("") 

- void set_node_a(value: NodePath)
- NodePath get_node_a()

Path to the first node (A) attached to the joint. The node must inherit PhysicsBody3D.

If left empty and node_b is set, the body is attached to a fixed StaticBody3D without collision shapes.

---

NodePath node_b = NodePath("") 

- void set_node_b(value: NodePath)
- NodePath get_node_b()

Path to the second node (B) attached to the joint. The node must inherit PhysicsBody3D.

If left empty and node_a is set, the body is attached to a fixed StaticBody3D without collision shapes.

---

int solver_priority = 1 

- void set_solver_priority(value: int)
- int get_solver_priority()

The priority used to define which solver is executed first for multiple joints. The lower the value, the higher the priority.

Note: Only supported when using GodotPhysics3D. This property is ignored when using Jolt Physics.

---

## Method Descriptions

RID get_rid() const 

Returns the joint's internal RID from the PhysicsServer3D.
# Label

Inherits: Control < CanvasItem < Node < Object

A control for displaying plain text.

## Description

A control for displaying plain text. It gives you control over the horizontal and vertical alignment and can wrap the text inside the node's bounding rectangle. It doesn't support bold, italics, or other rich text formatting. For that, use RichTextLabel instead.

Note: A single Label node is not designed to display huge amounts of text. To display large amounts of text in a single node, consider using RichTextLabel instead as it supports features like an integrated scroll bar and threading. RichTextLabel generally performs better when displaying large amounts of text (several pages or more).

## Tutorials

- 2D Dodge The Creeps Demo [https://godotengine.org/asset-library/asset/2712]

## Properties

AutowrapMode | autowrap_mode | 0
BitField[LineBreakFlag] | autowrap_trim_flags | 192
bool | clip_text | false
String | ellipsis_char | "…"
HorizontalAlignment | horizontal_alignment | 0
BitField[JustificationFlag] | justification_flags | 163
LabelSettings | label_settings |
String | language | ""
int | lines_skipped | 0
int | max_lines_visible | -1
MouseFilter | mouse_filter | 2 (overrides Control)
String | paragraph_separator | "\\n"
BitField[SizeFlags] | size_flags_vertical | 4 (overrides Control)
StructuredTextParser | structured_text_bidi_override | 0
Array | structured_text_bidi_override_options | []
PackedFloat32Array | tab_stops | PackedFloat32Array()
String | text | ""
TextDirection | text_direction | 0
OverrunBehavior | text_overrun_behavior | 0
bool | uppercase | false
VerticalAlignment | vertical_alignment | 0
int | visible_characters | -1
VisibleCharactersBehavior | visible_characters_behavior | 0
float | visible_ratio | 1.0

## Methods

Rect2 | get_character_bounds(pos: int) const
int | get_line_count() const
int | get_line_height(line: int = -1) const
int | get_total_character_count() const
int | get_visible_line_count() const

## Theme Properties

Color | font_color | Color(1, 1, 1, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_shadow_color | Color(0, 0, 0, 0)
int | line_spacing | 3
int | outline_size | 0
int | paragraph_spacing | 0
int | shadow_offset_x | 1
int | shadow_offset_y | 1
int | shadow_outline_size | 1
Font | font |
int | font_size |
StyleBox | focus |
StyleBox | normal |

---

## Property Descriptions

AutowrapMode autowrap_mode = 0 

- void set_autowrap_mode(value: AutowrapMode)
- AutowrapMode get_autowrap_mode()

If set to something other than TextServer.AUTOWRAP_OFF, the text gets wrapped inside the node's bounding rectangle. If you resize the node, it will change its height automatically to show all the text.

Note: Labels with autowrapping enabled must have a custom maximum width configured to work correctly, either through the Label's own Control.custom_maximum_size or as a result of a propagated maximum size from a parent Control with Control.propagate_maximum_size enabled.

---

BitField[LineBreakFlag] autowrap_trim_flags = 192 

- void set_autowrap_trim_flags(value: BitField[LineBreakFlag])
- BitField[LineBreakFlag] get_autowrap_trim_flags()

Autowrap space trimming flags. See TextServer.BREAK_TRIM_START_EDGE_SPACES and TextServer.BREAK_TRIM_END_EDGE_SPACES for more info.

---

bool clip_text = false 

- void set_clip_text(value: bool)
- bool is_clipping_text()

If true, the Label only shows the text that fits inside its bounding rectangle and will clip text horizontally.

---

String ellipsis_char = "…" 

- void set_ellipsis_char(value: String)
- String get_ellipsis_char()

Ellipsis character used for text clipping.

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

LabelSettings label_settings 

- void set_label_settings(value: LabelSettings)
- LabelSettings get_label_settings()

A LabelSettings resource that can be shared between multiple Label nodes. Takes priority over theme properties.

---

String language = "" 

- void set_language(value: String)
- String get_language()

Language code used for line-breaking and text shaping algorithms. If left empty, the current locale is used instead.

---

int lines_skipped = 0 

- void set_lines_skipped(value: int)
- int get_lines_skipped()

The number of the lines ignored and not displayed from the start of the text value.

---

int max_lines_visible = -1 

- void set_max_lines_visible(value: int)
- int get_max_lines_visible()

Limits the lines of text the node shows on screen.

---

String paragraph_separator = "\\n" 

- void set_paragraph_separator(value: String)
- String get_paragraph_separator()

String used as a paragraph separator. Each paragraph is processed independently, in its own BiDi context.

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

PackedFloat32Array tab_stops = PackedFloat32Array() 

- void set_tab_stops(value: PackedFloat32Array)
- PackedFloat32Array get_tab_stops()

Aligns text to the given tab-stops.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat32Array for more details.

---

String text = "" 

- void set_text(value: String)
- String get_text()

The text to display on screen.

---

TextDirection text_direction = 0 

- void set_text_direction(value: TextDirection)
- TextDirection get_text_direction()

Base text writing direction.

---

OverrunBehavior text_overrun_behavior = 0 

- void set_text_overrun_behavior(value: OverrunBehavior)
- OverrunBehavior get_text_overrun_behavior()

The clipping behavior when the text exceeds the node's bounding rectangle.

---

bool uppercase = false 

- void set_uppercase(value: bool)
- bool is_uppercase()

If true, all the text displays as UPPERCASE.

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

Rect2 get_character_bounds(pos: int) const 

Returns the bounding rectangle of the character at position pos in the label's local coordinate system. If the character is a non-visual character or pos is outside the valid range, an empty Rect2 is returned. If the character is a part of a composite grapheme, the bounding rectangle of the whole grapheme is returned.

---

int get_line_count() const 

Returns the number of lines of text the Label has.

---

int get_line_height(line: int = -1) const 

Returns the height of the line line.

If line is set to -1, returns the biggest line height.

If there are no lines, returns font size in pixels.

---

int get_total_character_count() const 

Returns the total number of printable characters in the text (excluding spaces and newlines).

---

int get_visible_line_count() const 

Returns the number of lines shown. Useful if the Label's height cannot currently display all lines.

---

## Theme Property Descriptions

Color font_color = Color(1, 1, 1, 1) 

Default text Color of the Label.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The color of text outline.

---

Color font_shadow_color = Color(0, 0, 0, 0) 

Color of the text's shadow effect.

---

int line_spacing = 3 

Additional vertical spacing between lines (in pixels), spacing is added to line descent. This value can be negative.

---

int outline_size = 0 

Text outline size.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

Note: Using a value that is larger than half the font size is not recommended, as the font outline may fail to be fully closed in this case.

---

int paragraph_spacing = 0 

Vertical space between paragraphs. Added on top of line_spacing.

---

int shadow_offset_x = 1 

The horizontal offset of the text's shadow.

---

int shadow_offset_y = 1 

The vertical offset of the text's shadow.

---

int shadow_outline_size = 1 

The size of the shadow outline.

---

Font font 

Font used for the Label's text.

---

int font_size 

Font size of the Label's text.

---

StyleBox focus 

StyleBox used when the Label is focused (when used with assistive apps).

---

StyleBox normal 

Background StyleBox for the Label.
# Label3D

Inherits: GeometryInstance3D < VisualInstance3D < Node3D < Node < Object

A node for displaying plain text in 3D space.

## Description

A node for displaying plain text in 3D space. By adjusting various properties of this node, you can configure things such as the text's appearance and whether it always faces the camera.

## Tutorials

- 3D text

## Properties

float | alpha_antialiasing_edge | 0.0
AlphaAntiAliasing | alpha_antialiasing_mode | 0
AlphaCutMode | alpha_cut | 0
float | alpha_hash_scale | 1.0
float | alpha_scissor_threshold | 0.5
AutowrapMode | autowrap_mode | 0
BitField[LineBreakFlag] | autowrap_trim_flags | 192
BillboardMode | billboard | 0
ShadowCastingSetting | cast_shadow | 0 (overrides GeometryInstance3D)
bool | double_sided | true
bool | fixed_size | false
Font | font |
int | font_size | 32
GIMode | gi_mode | 0 (overrides GeometryInstance3D)
HorizontalAlignment | horizontal_alignment | 1
BitField[JustificationFlag] | justification_flags | 163
String | language | ""
float | line_spacing | 0.0
Color | modulate | Color(1, 1, 1, 1)
bool | no_depth_test | false
Vector2 | offset | Vector2(0, 0)
Color | outline_modulate | Color(0, 0, 0, 1)
int | outline_render_priority | -1
int | outline_size | 12
float | pixel_size | 0.005
int | render_priority | 0
bool | shaded | false
StructuredTextParser | structured_text_bidi_override | 0
Array | structured_text_bidi_override_options | []
String | text | ""
Direction | text_direction | 0
TextureFilter | texture_filter | 3
bool | uppercase | false
VerticalAlignment | vertical_alignment | 1
float | width | 500.0

## Methods

TriangleMesh | generate_triangle_mesh() const
bool | get_draw_flag(flag: DrawFlags) const
void | set_draw_flag(flag: DrawFlags, enabled: bool)

---

## Enumerations

enum DrawFlags
DrawFlags FLAG_SHADED = 0

If set, lights in the environment affect the label.

DrawFlags FLAG_DOUBLE_SIDED = 1

If set, text can be seen from the back as well. If not, the text is invisible when looking at it from behind.

DrawFlags FLAG_DISABLE_DEPTH_TEST = 2

Disables the depth test, so this object is drawn on top of all others. However, objects drawn after it in the draw order may cover it.

DrawFlags FLAG_FIXED_SIZE = 3

Label is scaled by depth so that it always appears the same size on screen.

DrawFlags FLAG_MAX = 4

Represents the size of the DrawFlags enum.

---

enum AlphaCutMode
AlphaCutMode ALPHA_CUT_DISABLED = 0

This mode performs standard alpha blending. It can display translucent areas, but transparency sorting issues may be visible when multiple transparent materials are overlapping. GeometryInstance3D.cast_shadow has no effect when this transparency mode is used; the Label3D will never cast shadows.

AlphaCutMode ALPHA_CUT_DISCARD = 1

This mode only allows fully transparent or fully opaque pixels. Harsh edges will be visible unless some form of screen-space antialiasing is enabled (see ProjectSettings.rendering/anti_aliasing/quality/screen_space_aa). This mode is also known as alpha testing or 1-bit transparency.

Note: This mode might have issues with anti-aliased fonts and outlines, try adjusting alpha_scissor_threshold or using MSDF font.

Note: When using text with overlapping glyphs (e.g., cursive scripts), this mode might have transparency sorting issues between the main text and the outline.

AlphaCutMode ALPHA_CUT_OPAQUE_PREPASS = 2

This mode draws fully opaque pixels in the depth prepass. This is slower than ALPHA_CUT_DISABLED or ALPHA_CUT_DISCARD, but it allows displaying translucent areas and smooth edges while using proper sorting.

Note: When using text with overlapping glyphs (e.g., cursive scripts), this mode might have transparency sorting issues between the main text and the outline.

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

AutowrapMode autowrap_mode = 0 

- void set_autowrap_mode(value: AutowrapMode)
- AutowrapMode get_autowrap_mode()

If set to something other than TextServer.AUTOWRAP_OFF, the text gets wrapped inside the node's bounding rectangle. If you resize the node, it will change its height automatically to show all the text.

---

BitField[LineBreakFlag] autowrap_trim_flags = 192 

- void set_autowrap_trim_flags(value: BitField[LineBreakFlag])
- BitField[LineBreakFlag] get_autowrap_trim_flags()

Autowrap space trimming flags. See TextServer.BREAK_TRIM_START_EDGE_SPACES and TextServer.BREAK_TRIM_END_EDGE_SPACES for more info.

---

BillboardMode billboard = 0 

- void set_billboard_mode(value: BillboardMode)
- BillboardMode get_billboard_mode()

The billboard mode to use for the label.

---

bool double_sided = true 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, text can be seen from the back as well, if false, it is invisible when looking at it from behind.

---

bool fixed_size = false 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, the label is rendered at the same size regardless of distance. The label's size on screen is the same as if the camera was 1.0 units away from the label's origin, regardless of the actual distance from the camera. The Camera3D's field of view (or Camera3D.size when in orthogonal/frustum mode) still affects the size the label is drawn at.

---

Font font 

- void set_font(value: Font)
- Font get_font()

Font configuration used to display text.

---

int font_size = 32 

- void set_font_size(value: int)
- int get_font_size()

Font size of the Label3D's text. To make the font look more detailed when up close, increase font_size while decreasing pixel_size at the same time.

Higher font sizes require more time to render new characters, which can cause stuttering during gameplay.

---

HorizontalAlignment horizontal_alignment = 1 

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

float line_spacing = 0.0 

- void set_line_spacing(value: float)
- float get_line_spacing()

Additional vertical spacing between lines (in pixels), spacing is added to line descent. This value can be negative.

---

Color modulate = Color(1, 1, 1, 1) 

- void set_modulate(value: Color)
- Color get_modulate()

Text Color of the Label3D.

---

bool no_depth_test = false 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, depth testing is disabled and the object will be drawn in render order.

---

Vector2 offset = Vector2(0, 0) 

- void set_offset(value: Vector2)
- Vector2 get_offset()

The text drawing offset (in pixels).

---

Color outline_modulate = Color(0, 0, 0, 1) 

- void set_outline_modulate(value: Color)
- Color get_outline_modulate()

The tint of text outline.

---

int outline_render_priority = -1 

- void set_outline_render_priority(value: int)
- int get_outline_render_priority()

Sets the render priority for the text outline. Higher priority objects will be sorted in front of lower priority objects.

Note: This only applies if alpha_cut is set to ALPHA_CUT_DISABLED (default value).

Note: This only applies to sorting of transparent objects. This will not impact how transparent objects are sorted relative to opaque objects. This is because opaque objects are not sorted, while transparent objects are sorted from back to front (subject to priority).

---

int outline_size = 12 

- void set_outline_size(value: int)
- int get_outline_size()

Text outline size.

---

float pixel_size = 0.005 

- void set_pixel_size(value: float)
- float get_pixel_size()

The size of one pixel's width on the label to scale it in 3D. To make the font look more detailed when up close, increase font_size while decreasing pixel_size at the same time.

---

int render_priority = 0 

- void set_render_priority(value: int)
- int get_render_priority()

Sets the render priority for the text. Higher priority objects will be sorted in front of lower priority objects.

Note: This only applies if alpha_cut is set to ALPHA_CUT_DISABLED (default value).

Note: This only applies to sorting of transparent objects. This will not impact how transparent objects are sorted relative to opaque objects. This is because opaque objects are not sorted, while transparent objects are sorted from back to front (subject to priority).

---

bool shaded = false 

- void set_draw_flag(flag: DrawFlags, enabled: bool)
- bool get_draw_flag(flag: DrawFlags) const

If true, the Light3D in the Environment has effects on the label.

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

String text = "" 

- void set_text(value: String)
- String get_text()

The text to display on screen.

---

Direction text_direction = 0 

- void set_text_direction(value: Direction)
- Direction get_text_direction()

Base text writing direction.

---

TextureFilter texture_filter = 3 

- void set_texture_filter(value: TextureFilter)
- TextureFilter get_texture_filter()

Filter flags for the texture.

---

bool uppercase = false 

- void set_uppercase(value: bool)
- bool is_uppercase()

If true, all the text displays as UPPERCASE.

---

VerticalAlignment vertical_alignment = 1 

- void set_vertical_alignment(value: VerticalAlignment)
- VerticalAlignment get_vertical_alignment()

Controls the text's vertical alignment. Supports top, center, and bottom.

---

float width = 500.0 

- void set_width(value: float)
- float get_width()

Text width (in pixels), used for autowrap and fill alignment.

---

## Method Descriptions

TriangleMesh generate_triangle_mesh() const 

Returns a TriangleMesh with the label's vertices following its current configuration (such as its pixel_size).

---

bool get_draw_flag(flag: DrawFlags) const 

Returns the value of the specified flag.

---

void set_draw_flag(flag: DrawFlags, enabled: bool) 

If true, the specified flag will be enabled.
# Light2D

Inherits: Node2D < CanvasItem < Node < Object

Inherited By: DirectionalLight2D, PointLight2D

Casts light in a 2D environment.

## Description

Casts light in a 2D environment. A light is defined as a color, an energy value, a mode (see constants), and various other parameters (range and shadows-related).

## Tutorials

- 2D lights and shadows

## Properties

BlendMode | blend_mode | 0
Color | color | Color(1, 1, 1, 1)
bool | editor_only | false
bool | enabled | true
float | energy | 1.0
int | range_item_cull_mask | 1
int | range_layer_max | 0
int | range_layer_min | 0
int | range_z_max | 1024
int | range_z_min | -1024
Color | shadow_color | Color(0, 0, 0, 0)
bool | shadow_enabled | false
ShadowFilter | shadow_filter | 0
float | shadow_filter_smooth | 0.0
int | shadow_item_cull_mask | 1

## Methods

float | get_height() const
void | set_height(height: float)

---

## Enumerations

enum ShadowFilter
ShadowFilter SHADOW_FILTER_NONE = 0

No filter applies to the shadow map. This provides hard shadow edges and is the fastest to render. See shadow_filter.

ShadowFilter SHADOW_FILTER_PCF5 = 1

Percentage closer filtering (5 samples) applies to the shadow map. This is slower compared to hard shadow rendering. See shadow_filter.

ShadowFilter SHADOW_FILTER_PCF13 = 2

Percentage closer filtering (13 samples) applies to the shadow map. This is the slowest shadow filtering mode, and should be used sparingly. See shadow_filter.

---

enum BlendMode
BlendMode BLEND_MODE_ADD = 0

Adds the value of pixels corresponding to the Light2D to the values of pixels under it. This is the common behavior of a light.

BlendMode BLEND_MODE_SUB = 1

Subtracts the value of pixels corresponding to the Light2D to the values of pixels under it, resulting in inversed light effect.

BlendMode BLEND_MODE_MIX = 2

Mix the value of pixels corresponding to the Light2D to the values of pixels under it by linear interpolation.

---

## Property Descriptions

BlendMode blend_mode = 0 

- void set_blend_mode(value: BlendMode)
- BlendMode get_blend_mode()

The Light2D's blend mode.

---

Color color = Color(1, 1, 1, 1) 

- void set_color(value: Color)
- Color get_color()

The Light2D's Color.

---

bool editor_only = false 

- void set_editor_only(value: bool)
- bool is_editor_only()

If true, Light2D will only appear when editing the scene.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

If true, Light2D will emit light.

---

float energy = 1.0 

- void set_energy(value: float)
- float get_energy()

The Light2D's energy value. The larger the value, the stronger the light.

---

int range_item_cull_mask = 1 

- void set_item_cull_mask(value: int)
- int get_item_cull_mask()

The layer mask. Only objects with a matching CanvasItem.light_mask will be affected by the Light2D. See also shadow_item_cull_mask, which affects which objects can cast shadows.

Note: range_item_cull_mask is ignored by DirectionalLight2D, which will always light a 2D node regardless of the 2D node's CanvasItem.light_mask.

---

int range_layer_max = 0 

- void set_layer_range_max(value: int)
- int get_layer_range_max()

Maximum layer value of objects that are affected by the Light2D.

---

int range_layer_min = 0 

- void set_layer_range_min(value: int)
- int get_layer_range_min()

Minimum layer value of objects that are affected by the Light2D.

---

int range_z_max = 1024 

- void set_z_range_max(value: int)
- int get_z_range_max()

Maximum z value of objects that are affected by the Light2D.

---

int range_z_min = -1024 

- void set_z_range_min(value: int)
- int get_z_range_min()

Minimum z value of objects that are affected by the Light2D.

---

Color shadow_color = Color(0, 0, 0, 0) 

- void set_shadow_color(value: Color)
- Color get_shadow_color()

Color of shadows cast by the Light2D.

---

bool shadow_enabled = false 

- void set_shadow_enabled(value: bool)
- bool is_shadow_enabled()

If true, the Light2D will cast shadows.

---

ShadowFilter shadow_filter = 0 

- void set_shadow_filter(value: ShadowFilter)
- ShadowFilter get_shadow_filter()

Shadow filter type.

---

float shadow_filter_smooth = 0.0 

- void set_shadow_smooth(value: float)
- float get_shadow_smooth()

Smoothing value for shadows. Higher values will result in softer shadows, at the cost of visible streaks that can appear in shadow rendering. shadow_filter_smooth only has an effect if shadow_filter is SHADOW_FILTER_PCF5 or SHADOW_FILTER_PCF13.

---

int shadow_item_cull_mask = 1 

- void set_item_shadow_cull_mask(value: int)
- int get_item_shadow_cull_mask()

The shadow mask. Used with LightOccluder2D to cast shadows. Only occluders with a matching CanvasItem.light_mask will cast shadows. See also range_item_cull_mask, which affects which objects can receive the light.

---

## Method Descriptions

float get_height() const 

Returns the light's height, which is used in 2D normal mapping. See PointLight2D.height and DirectionalLight2D.height.

---

void set_height(height: float) 

Sets the light's height, which is used in 2D normal mapping. See PointLight2D.height and DirectionalLight2D.height.
# Light3D

Inherits: VisualInstance3D < Node3D < Node < Object

Inherited By: AreaLight3D, DirectionalLight3D, OmniLight3D, SpotLight3D

Provides a base class for different kinds of light nodes.

## Description

Light3D is the abstract base class for light nodes. As it can't be instantiated, it shouldn't be used directly. Other types of light nodes inherit from it. Light3D contains the common variables and parameters used for lighting.

## Tutorials

- 3D lights and shadows
- Faking global illumination
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

float | distance_fade_begin | 40.0
bool | distance_fade_enabled | false
float | distance_fade_length | 10.0
float | distance_fade_shadow | 50.0
bool | editor_only | false
float | light_angular_distance | 0.0
BakeMode | light_bake_mode | 2
Color | light_color | Color(1, 1, 1, 1)
int | light_cull_mask | 4294967295
float | light_energy | 1.0
float | light_indirect_energy | 1.0
float | light_intensity_lumens |
float | light_intensity_lux |
bool | light_negative | false
Texture2D | light_projector |
float | light_size | 0.0
float | light_specular | 1.0
float | light_temperature |
float | light_volumetric_fog_energy | 1.0
float | shadow_bias | 0.1
float | shadow_blur | 1.0
int | shadow_caster_mask | 4294967295
bool | shadow_enabled | false
float | shadow_normal_bias | 2.0
float | shadow_opacity | 1.0
bool | shadow_reverse_cull_face | false
float | shadow_transmittance_bias | 0.05

## Methods

Color | get_correlated_color() const
float | get_param(param: Param) const
void | set_param(param: Param, value: float)

---

## Enumerations

enum Param
Param PARAM_ENERGY = 0

Constant for accessing light_energy.

Param PARAM_INDIRECT_ENERGY = 1

Constant for accessing light_indirect_energy.

Param PARAM_VOLUMETRIC_FOG_ENERGY = 2

Constant for accessing light_volumetric_fog_energy.

Param PARAM_SPECULAR = 3

Constant for accessing light_specular.

Param PARAM_RANGE = 4

Constant for accessing OmniLight3D.omni_range or SpotLight3D.spot_range.

Param PARAM_SIZE = 5

Constant for accessing light_size.

Param PARAM_ATTENUATION = 6

Constant for accessing OmniLight3D.omni_attenuation or SpotLight3D.spot_attenuation.

Param PARAM_SPOT_ANGLE = 7

Constant for accessing SpotLight3D.spot_angle.

Param PARAM_SPOT_ATTENUATION = 8

Constant for accessing SpotLight3D.spot_angle_attenuation.

Param PARAM_SHADOW_MAX_DISTANCE = 9

Constant for accessing DirectionalLight3D.directional_shadow_max_distance.

Param PARAM_SHADOW_SPLIT_1_OFFSET = 10

Constant for accessing DirectionalLight3D.directional_shadow_split_1.

Param PARAM_SHADOW_SPLIT_2_OFFSET = 11

Constant for accessing DirectionalLight3D.directional_shadow_split_2.

Param PARAM_SHADOW_SPLIT_3_OFFSET = 12

Constant for accessing DirectionalLight3D.directional_shadow_split_3.

Param PARAM_SHADOW_FADE_START = 13

Constant for accessing DirectionalLight3D.directional_shadow_fade_start.

Param PARAM_SHADOW_NORMAL_BIAS = 14

Constant for accessing shadow_normal_bias.

Param PARAM_SHADOW_BIAS = 15

Constant for accessing shadow_bias.

Param PARAM_SHADOW_PANCAKE_SIZE = 16

Constant for accessing DirectionalLight3D.directional_shadow_pancake_size.

Param PARAM_SHADOW_OPACITY = 17

Constant for accessing shadow_opacity.

Param PARAM_SHADOW_BLUR = 18

Constant for accessing shadow_blur.

Param PARAM_TRANSMITTANCE_BIAS = 19

Constant for accessing shadow_transmittance_bias.

Param PARAM_INTENSITY = 20

Constant for accessing light_intensity_lumens and light_intensity_lux. Only used when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is true.

Param PARAM_MAX = 21

Represents the size of the Param enum.

---

enum BakeMode
BakeMode BAKE_DISABLED = 0

Light is ignored when baking. This is the fastest mode, but the light will not be taken into account when baking global illumination. This mode should generally be used for dynamic lights that change quickly, as the effect of global illumination is less noticeable on those lights.

Note: Hiding a light does not affect baking LightmapGI. Hiding a light will still affect baking VoxelGI and SDFGI (see Environment.sdfgi_enabled).

BakeMode BAKE_STATIC = 1

Light is taken into account in static baking (VoxelGI, LightmapGI, SDFGI (Environment.sdfgi_enabled)). The light can be moved around or modified, but its global illumination will not update in real-time. This is suitable for subtle changes (such as flickering torches), but generally not large changes such as toggling a light on and off.

Note: The light is not baked in LightmapGI if editor_only is true.

BakeMode BAKE_DYNAMIC = 2

Light is taken into account in dynamic baking (VoxelGI and SDFGI (Environment.sdfgi_enabled) only). The light can be moved around or modified with global illumination updating in real-time. The light's global illumination appearance will be slightly different compared to BAKE_STATIC. This has a greater performance cost compared to BAKE_STATIC. When using SDFGI, the update speed of dynamic lights is affected by ProjectSettings.rendering/global_illumination/sdfgi/frames_to_update_lights.

---

## Property Descriptions

float distance_fade_begin = 40.0 

- void set_distance_fade_begin(value: float)
- float get_distance_fade_begin()

The distance from the camera at which the light begins to fade away (in 3D units).

Note: Only effective for OmniLight3D and SpotLight3D.

---

bool distance_fade_enabled = false 

- void set_enable_distance_fade(value: bool)
- bool is_distance_fade_enabled()

If true, the light will smoothly fade away when far from the active Camera3D starting at distance_fade_begin. This acts as a form of level of detail (LOD). The light will fade out over distance_fade_begin + distance_fade_length, after which it will be culled and not sent to the shader at all. Use this to reduce the number of active lights in a scene and thus improve performance.

Note: Only effective for OmniLight3D and SpotLight3D.

---

float distance_fade_length = 10.0 

- void set_distance_fade_length(value: float)
- float get_distance_fade_length()

Distance over which the light and its shadow fades. The light's energy and shadow's opacity is progressively reduced over this distance and is completely invisible at the end.

Note: Only effective for OmniLight3D and SpotLight3D.

---

float distance_fade_shadow = 50.0 

- void set_distance_fade_shadow(value: float)
- float get_distance_fade_shadow()

The distance from the camera at which the light's shadow cuts off (in 3D units). Set this to a value lower than distance_fade_begin + distance_fade_length to further improve performance, as shadow rendering is often more expensive than light rendering itself.

Note: Only effective for OmniLight3D and SpotLight3D, and only when shadow_enabled is true.

---

bool editor_only = false 

- void set_editor_only(value: bool)
- bool is_editor_only()

If true, the light only appears in the editor and will not be visible at runtime. If true, the light will never be baked in LightmapGI regardless of its light_bake_mode.

---

float light_angular_distance = 0.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The light's angular size in degrees. Increasing this will make shadows softer at greater distances (also called percentage-closer soft shadows, or PCSS). Only available for DirectionalLight3Ds. For reference, the Sun from the Earth is approximately 0.5. Increasing this value above 0.0 for lights with shadows enabled will have a noticeable performance cost due to PCSS.

Note: light_angular_distance is not affected by Node3D.scale (the light's scale or its parent's scale).

Note: PCSS for directional lights is only supported in the Forward+ rendering method, not Mobile or Compatibility.

---

BakeMode light_bake_mode = 2 

- void set_bake_mode(value: BakeMode)
- BakeMode get_bake_mode()

The light's bake mode. This will affect the global illumination techniques that have an effect on the light's rendering.

Note: Meshes' global illumination mode will also affect the global illumination rendering. See GeometryInstance3D.gi_mode.

---

Color light_color = Color(1, 1, 1, 1) 

- void set_color(value: Color)
- Color get_color()

The light's color in nonlinear sRGB encoding. An overbright color can be used to achieve a result equivalent to increasing the light's light_energy.

---

int light_cull_mask = 4294967295 

- void set_cull_mask(value: int)
- int get_cull_mask()

The light will affect objects in the selected layers.

Note: The light cull mask is ignored by VoxelGI, SDFGI, LightmapGI, and volumetric fog. These will always render lights in a way that ignores the cull mask. See also VisualInstance3D.layers.

---

float light_energy = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The light's strength multiplier (this is not a physical unit). For OmniLight3D and SpotLight3D, changing this value will only change the light color's intensity, not the light's radius.

---

float light_indirect_energy = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Secondary multiplier used with indirect light (light bounces). Used with VoxelGI and SDFGI (see Environment.sdfgi_enabled).

Note: This property is ignored if light_energy is equal to 0.0, as the light won't be present at all in the GI shader.

---

float light_intensity_lumens 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Used by positional lights (OmniLight3D and SpotLight3D) when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is true. Sets the intensity of the light source measured in Lumens. Lumens are a measure of luminous flux, which is the total amount of visible light emitted by a light source per unit of time.

For SpotLight3Ds, we assume that the area outside the visible cone is surrounded by a perfect light absorbing material. Accordingly, the apparent brightness of the cone area does not change as the cone increases and decreases in size.

A typical household lightbulb can range from around 600 lumens to 1,200 lumens, a candle is about 13 lumens, while a streetlight can be approximately 60,000 lumens.

---

float light_intensity_lux 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Used by DirectionalLight3Ds when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is true. Sets the intensity of the light source measured in Lux. Lux is a measure of luminous flux per unit area, it is equal to one lumen per square meter. Lux is the measure of how much light hits a surface at a given time.

On a clear sunny day a surface in direct sunlight may be approximately 100,000 lux, a typical room in a home may be approximately 50 lux, while the moonlit ground may be approximately 0.1 lux.

---

bool light_negative = false 

- void set_negative(value: bool)
- bool is_negative()

If true, the light's effect is reversed, darkening areas and casting bright shadows.

---

Texture2D light_projector 

- void set_projector(value: Texture2D)
- Texture2D get_projector()

Texture2D projected by light. shadow_enabled must be on for the projector to work. Light projectors make the light appear as if it is shining through a colored but transparent object, almost like light shining through stained-glass.

Note: Unlike BaseMaterial3D whose filter mode can be adjusted on a per-material basis, the filter mode for light projector textures is set globally with ProjectSettings.rendering/textures/light_projectors/filter.

Note: Light projector textures are only supported in the Forward+ and Mobile rendering methods, not Compatibility.

---

float light_size = 0.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The simulated size of the light in Godot units, affecting shading and shadows. For OmniLight3Ds and SpotLight3Ds, increasing this value simulates a spherical area light, expanding the size of specular highlights. If shadows are enabled, a penumbra is rendered, making shadows appear blurrier. For AreaLight3Ds, only the shadows are affected. Penumbras are simulated with percentage-closer soft shadows, or PCSS, which has a noticeable performance cost for values above 0.0.

Note: light_size is not affected by Node3D.scale (the light's scale or its parent's scale).

Note: PCSS for positional lights is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

---

float light_specular = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The intensity of the specular blob in objects affected by the light. At 0, the light becomes a pure diffuse light. When not baking emission, this can be used to avoid unrealistic reflections when placing lights above an emissive surface.

---

float light_temperature 

- void set_temperature(value: float)
- float get_temperature()

Sets the color temperature of the light source, measured in Kelvin. This is used to calculate a correlated color temperature which tints the light_color.

The sun on a cloudy day is approximately 6500 Kelvin, on a clear day it is between 5500 to 6000 Kelvin, and on a clear day at sunrise or sunset it ranges to around 1850 Kelvin.

---

float light_volumetric_fog_energy = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Secondary multiplier multiplied with light_energy then used with the Environment's volumetric fog (if enabled). If set to 0.0, computing volumetric fog will be skipped for this light, which can improve performance for large amounts of lights when volumetric fog is enabled.

Note: To prevent short-lived dynamic light effects from poorly interacting with volumetric fog, lights used in those effects should have light_volumetric_fog_energy set to 0.0 unless Environment.volumetric_fog_temporal_reprojection_enabled is disabled (or unless the reprojection amount is significantly lowered).

---

float shadow_bias = 0.1 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Used to adjust shadow appearance. Too small a value results in self-shadowing ("shadow acne"), while too large a value causes shadows to separate from casters ("peter-panning"). Adjust as needed.

---

float shadow_blur = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Blurs the edges of the shadow. Can be used to hide pixel artifacts in low-resolution shadow maps. A high value can impact performance, make shadows appear grainy and can cause other unwanted artifacts. Try to keep as near default as possible.

---

int shadow_caster_mask = 4294967295 

- void set_shadow_caster_mask(value: int)
- int get_shadow_caster_mask()

The light will only cast shadows using objects in the selected layers.

---

bool shadow_enabled = false 

- void set_shadow(value: bool)
- bool has_shadow()

If true, the light will cast real-time shadows. This has a significant performance cost. Only enable shadow rendering when it makes a noticeable difference in the scene's appearance, and consider using distance_fade_enabled to hide the light when far away from the Camera3D.

---

float shadow_normal_bias = 2.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

Offsets the lookup into the shadow map by the object's normal. This can be used to reduce self-shadowing artifacts without using shadow_bias. In practice, this value should be tweaked along with shadow_bias to reduce artifacts as much as possible.

---

float shadow_opacity = 1.0 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

The opacity to use when rendering the light's shadow map. Values lower than 1.0 make the light appear through shadows. This can be used to fake global illumination at a low performance cost.

---

bool shadow_reverse_cull_face = false 

- void set_shadow_reverse_cull_face(value: bool)
- bool get_shadow_reverse_cull_face()

If true, reverses the backface culling of the mesh. This can be useful when you have a flat mesh that has a light behind it. If you need to cast a shadow on both sides of the mesh, set the mesh to use double-sided shadows with GeometryInstance3D.SHADOW_CASTING_SETTING_DOUBLE_SIDED.

---

float shadow_transmittance_bias = 0.05 

- void set_param(param: Param, value: float)
- float get_param(param: Param) const

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

Color get_correlated_color() const 

Returns the Color of an idealized blackbody at the given light_temperature. This value is calculated internally based on the light_temperature. This Color is multiplied by light_color before being sent to the RenderingServer.

---

float get_param(param: Param) const 

Returns the value of the specified Param parameter.

---

void set_param(param: Param, value: float) 

Sets the value of the specified Param parameter.
# LightmapGI

Inherits: VisualInstance3D < Node3D < Node < Object

Computes and stores baked lightmaps for fast global illumination.

## Description

The LightmapGI node is used to compute and store baked lightmaps. Lightmaps are used to provide high-quality indirect lighting with very little light leaking. LightmapGI can also provide rough reflections using spherical harmonics if directional is enabled. Dynamic objects can receive indirect lighting thanks to light probes, which can be automatically placed by setting generate_probes_subdiv to a value other than GENERATE_PROBES_DISABLED. Additional lightmap probes can also be added by creating LightmapProbe nodes. The downside is that lightmaps are fully static and cannot be baked in an exported project. Baking a LightmapGI node is also slower compared to VoxelGI.

Procedural generation: Lightmap baking functionality is only available in the editor. This means LightmapGI is not suited to procedurally generated or user-built levels. For procedurally generated or user-built levels, use VoxelGI or SDFGI instead (see Environment.sdfgi_enabled).

Performance: LightmapGI provides the best possible run-time performance for global illumination. It is suitable for low-end hardware including integrated graphics and mobile devices.

Note: Due to how lightmaps work, most properties only have a visible effect once lightmaps are baked again.

Note: Lightmap baking on CSGShape3Ds and PrimitiveMeshes is not supported, as these cannot store UV2 data required for baking.

Note: If no custom lightmappers are installed, LightmapGI can only be baked from devices that support the Forward+ or Mobile renderers.

Note: The LightmapGI node only bakes light data for child nodes of its parent. Nodes further up the hierarchy of the scene will not be baked.

## Tutorials

- Using Lightmap global illumination

## Properties

float | bias | 0.0005
float | bounce_indirect_energy | 1.0
int | bounces | 3
CameraAttributes | camera_attributes |
int | denoiser_range | 10
float | denoiser_strength | 0.1
bool | directional | false
Color | environment_custom_color | Color(1, 1, 1, 1)
float | environment_custom_energy | 1.0
Sky | environment_custom_sky |
EnvironmentMode | environment_mode | 1
GenerateProbes | generate_probes_subdiv | 2
bool | interior | false
LightmapGIData | light_data |
int | max_texture_size | 16384
BakeQuality | quality | 1
ShadowmaskMode | shadowmask_mode | 0
bool | supersampling | false
float | supersampling_factor | 2.0
float | texel_scale | 1.0
bool | use_denoiser | true
bool | use_texture_for_bounces | true

---

## Enumerations

enum BakeQuality
BakeQuality BAKE_QUALITY_LOW = 0

Low bake quality (fastest bake times). The quality of this preset can be adjusted by changing ProjectSettings.rendering/lightmapping/bake_quality/low_quality_ray_count and ProjectSettings.rendering/lightmapping/bake_quality/low_quality_probe_ray_count.

BakeQuality BAKE_QUALITY_MEDIUM = 1

Medium bake quality (fast bake times). The quality of this preset can be adjusted by changing ProjectSettings.rendering/lightmapping/bake_quality/medium_quality_ray_count and ProjectSettings.rendering/lightmapping/bake_quality/medium_quality_probe_ray_count.

BakeQuality BAKE_QUALITY_HIGH = 2

High bake quality (slow bake times). The quality of this preset can be adjusted by changing ProjectSettings.rendering/lightmapping/bake_quality/high_quality_ray_count and ProjectSettings.rendering/lightmapping/bake_quality/high_quality_probe_ray_count.

BakeQuality BAKE_QUALITY_ULTRA = 3

Highest bake quality (slowest bake times). The quality of this preset can be adjusted by changing ProjectSettings.rendering/lightmapping/bake_quality/ultra_quality_ray_count and ProjectSettings.rendering/lightmapping/bake_quality/ultra_quality_probe_ray_count.

---

enum GenerateProbes
GenerateProbes GENERATE_PROBES_DISABLED = 0

Don't generate lightmap probes for lighting dynamic objects.

GenerateProbes GENERATE_PROBES_SUBDIV_4 = 1

Lowest level of subdivision (fastest bake times, smallest file sizes).

GenerateProbes GENERATE_PROBES_SUBDIV_8 = 2

Low level of subdivision (fast bake times, small file sizes).

GenerateProbes GENERATE_PROBES_SUBDIV_16 = 3

High level of subdivision (slow bake times, large file sizes).

GenerateProbes GENERATE_PROBES_SUBDIV_32 = 4

Highest level of subdivision (slowest bake times, largest file sizes).

---

enum BakeError
BakeError BAKE_ERROR_OK = 0

Lightmap baking was successful.

BakeError BAKE_ERROR_NO_SCENE_ROOT = 1

Lightmap baking failed because the root node for the edited scene could not be accessed.

BakeError BAKE_ERROR_FOREIGN_DATA = 2

Lightmap baking failed as the lightmap data resource is embedded in a foreign resource.

BakeError BAKE_ERROR_NO_LIGHTMAPPER = 3

Lightmap baking failed as there is no lightmapper available in this Godot build.

BakeError BAKE_ERROR_NO_SAVE_PATH = 4

Lightmap baking failed as the LightmapGIData save path isn't configured in the resource.

BakeError BAKE_ERROR_NO_MESHES = 5

Lightmap baking failed as there are no meshes whose GeometryInstance3D.gi_mode is GeometryInstance3D.GI_MODE_STATIC and with valid UV2 mapping in the current scene. You may need to select 3D scenes in the Import dock and change their global illumination mode accordingly.

BakeError BAKE_ERROR_MESHES_INVALID = 6

Lightmap baking failed as the lightmapper failed to analyze some of the meshes marked as static for baking.

BakeError BAKE_ERROR_CANT_CREATE_IMAGE = 7

Lightmap baking failed as the resulting image couldn't be saved or imported by Godot after it was saved.

BakeError BAKE_ERROR_USER_ABORTED = 8

The user aborted the lightmap baking operation (typically by clicking the Cancel button in the progress dialog).

BakeError BAKE_ERROR_TEXTURE_SIZE_TOO_SMALL = 9

Lightmap baking failed as the maximum texture size is too small to fit some of the meshes marked for baking.

BakeError BAKE_ERROR_LIGHTMAP_TOO_SMALL = 10

Lightmap baking failed as the lightmap is too small.

BakeError BAKE_ERROR_ATLAS_TOO_SMALL = 11

Lightmap baking failed as the lightmap was unable to fit into an atlas.

---

enum EnvironmentMode
EnvironmentMode ENVIRONMENT_MODE_DISABLED = 0

Ignore environment lighting when baking lightmaps.

EnvironmentMode ENVIRONMENT_MODE_SCENE = 1

Use the scene's environment lighting when baking lightmaps.

Note: If baking lightmaps in a scene with no WorldEnvironment node, this will act like ENVIRONMENT_MODE_DISABLED. The editor's preview sky and sun is not taken into account by LightmapGI when baking lightmaps.

EnvironmentMode ENVIRONMENT_MODE_CUSTOM_SKY = 2

Use environment_custom_sky as a source of environment lighting when baking lightmaps.

EnvironmentMode ENVIRONMENT_MODE_CUSTOM_COLOR = 3

Use environment_custom_color multiplied by environment_custom_energy as a constant source of environment lighting when baking lightmaps.

---

## Property Descriptions

float bias = 0.0005 

- void set_bias(value: float)
- float get_bias()

The bias to use when computing shadows. Increasing bias can fix shadow acne on the resulting baked lightmap, but can introduce peter-panning (shadows not connecting to their casters). Real-time Light3D shadows are not affected by this bias property.

---

float bounce_indirect_energy = 1.0 

- void set_bounce_indirect_energy(value: float)
- float get_bounce_indirect_energy()

The energy multiplier for each bounce. Higher values will make indirect lighting brighter. A value of 1.0 represents physically accurate behavior, but higher values can be used to make indirect lighting propagate more visibly when using a low number of bounces. This can be used to speed up bake times by lowering the number of bounces then increasing bounce_indirect_energy.

Note: bounce_indirect_energy only has an effect if bounces is set to a value greater than or equal to 1.

---

int bounces = 3 

- void set_bounces(value: int)
- int get_bounces()

Number of light bounces that are taken into account during baking. Higher values result in brighter, more realistic lighting, at the cost of longer bake times. If set to 0, only environment lighting, direct light and emissive lighting is baked.

---

CameraAttributes camera_attributes 

- void set_camera_attributes(value: CameraAttributes)
- CameraAttributes get_camera_attributes()

The CameraAttributes resource that specifies exposure levels to bake at. Auto-exposure and non exposure properties will be ignored. Exposure settings should be used to reduce the dynamic range present when baking. If exposure is too high, the LightmapGI will have banding artifacts or may have over-exposure artifacts.

---

int denoiser_range = 10 

- void set_denoiser_range(value: int)
- int get_denoiser_range()

The distance in pixels from which the denoiser samples. Lower values preserve more details, but may give blotchy results if the lightmap quality is not high enough. Only effective if use_denoiser is true and ProjectSettings.rendering/lightmapping/denoising/denoiser is set to JNLM.

---

float denoiser_strength = 0.1 

- void set_denoiser_strength(value: float)
- float get_denoiser_strength()

The strength of denoising step applied to the generated lightmaps. Only effective if use_denoiser is true and ProjectSettings.rendering/lightmapping/denoising/denoiser is set to JNLM.

---

bool directional = false 

- void set_directional(value: bool)
- bool is_directional()

If true, bakes lightmaps to contain directional information as spherical harmonics. This results in more realistic lighting appearance, especially with normal mapped materials and for lights that have their direct light baked (Light3D.light_bake_mode set to Light3D.BAKE_STATIC and with Light3D.editor_only set to false). The directional information is also used to provide rough reflections for static and dynamic objects. This has a small run-time performance cost as the shader has to perform more work to interpret the direction information from the lightmap. Directional lightmaps also take longer to bake and result in larger file sizes.

Note: The property's name has no relationship with DirectionalLight3D. directional works with all light types.

---

Color environment_custom_color = Color(1, 1, 1, 1) 

- void set_environment_custom_color(value: Color)
- Color get_environment_custom_color()

The color to use for environment lighting. Only effective if environment_mode is ENVIRONMENT_MODE_CUSTOM_COLOR.

---

float environment_custom_energy = 1.0 

- void set_environment_custom_energy(value: float)
- float get_environment_custom_energy()

The color multiplier to use for environment lighting. Only effective if environment_mode is ENVIRONMENT_MODE_CUSTOM_COLOR.

---

Sky environment_custom_sky 

- void set_environment_custom_sky(value: Sky)
- Sky get_environment_custom_sky()

The sky to use as a source of environment lighting. Only effective if environment_mode is ENVIRONMENT_MODE_CUSTOM_SKY.

---

EnvironmentMode environment_mode = 1 

- void set_environment_mode(value: EnvironmentMode)
- EnvironmentMode get_environment_mode()

The environment mode to use when baking lightmaps.

---

GenerateProbes generate_probes_subdiv = 2 

- void set_generate_probes(value: GenerateProbes)
- GenerateProbes get_generate_probes()

The level of subdivision to use when automatically generating LightmapProbes for dynamic object lighting. Higher values result in more accurate indirect lighting on dynamic objects, at the cost of longer bake times and larger file sizes.

Note: Automatically generated LightmapProbes are not visible as nodes in the Scene tree dock, and cannot be modified this way after they are generated.

Note: Regardless of generate_probes_subdiv, direct lighting on dynamic objects is always applied using Light3D nodes in real-time.

---

bool interior = false 

- void set_interior(value: bool)
- bool is_interior()

If true, ignore environment lighting when baking lightmaps.

---

LightmapGIData light_data 

- void set_light_data(value: LightmapGIData)
- LightmapGIData get_light_data()

The LightmapGIData associated to this LightmapGI node. This resource is automatically created after baking, and is not meant to be created manually.

---

int max_texture_size = 16384 

- void set_max_texture_size(value: int)
- int get_max_texture_size()

The maximum texture size for the generated texture atlas. Higher values will result in fewer slices being generated, but may not work on all hardware as a result of hardware limitations on texture sizes. Leave max_texture_size at its default value of 16384 if unsure.

---

BakeQuality quality = 1 

- void set_bake_quality(value: BakeQuality)
- BakeQuality get_bake_quality()

The quality preset to use when baking lightmaps. This affects bake times, but output file sizes remain mostly identical across quality levels.

To further speed up bake times, decrease bounces, disable use_denoiser and/or decrease texel_scale.

To further increase quality, enable supersampling and/or increase texel_scale.

---

ShadowmaskMode shadowmask_mode = 0 

- void set_shadowmask_mode(value: ShadowmaskMode)
- ShadowmaskMode get_shadowmask_mode()

Experimental: This property may be changed or removed in future versions.

The shadowmasking policy to use for directional shadows on static objects that are baked with this LightmapGI instance.

Shadowmasking allows DirectionalLight3D nodes to cast shadows even outside the range defined by their DirectionalLight3D.directional_shadow_max_distance property. This is done by baking a texture that contains a shadowmap for the directional light, then using this texture according to the current shadowmask mode.

Note: The shadowmask texture is only created if shadowmask_mode is not LightmapGIData.SHADOWMASK_MODE_NONE. To see a difference, you need to bake lightmaps again after switching from LightmapGIData.SHADOWMASK_MODE_NONE to any other mode.

---

bool supersampling = false 

- void set_supersampling_enabled(value: bool)
- bool is_supersampling_enabled()

If true, lightmaps are baked with the texel scale multiplied with supersampling_factor and downsampled before saving the lightmap (so the effective texel density is identical to having supersampling disabled).

Supersampling provides increased lightmap quality with less noise, smoother shadows and better shadowing of small-scale features in objects. However, it may result in significantly increased bake times and memory usage while baking lightmaps. Padding is automatically adjusted to avoid increasing light leaking.

---

float supersampling_factor = 2.0 

- void set_supersampling_factor(value: float)
- float get_supersampling_factor()

The factor by which the texel density is multiplied for supersampling. For best results, use an integer value. While fractional values are allowed, they can result in increased light leaking and a blurry lightmap.

Higher values may result in better quality, but also increase bake times and memory usage while baking.

See supersampling for more information.

---

float texel_scale = 1.0 

- void set_texel_scale(value: float)
- float get_texel_scale()

Scales the lightmap texel density of all meshes for the current bake. This is a multiplier that builds upon the existing lightmap texel size defined in each imported 3D scene, along with the per-mesh density multiplier (which is designed to be used when the same mesh is used at different scales). Lower values will result in faster bake times.

For example, doubling texel_scale doubles the lightmap texture resolution for all objects on each axis, so it will quadruple the texel count.

---

bool use_denoiser = true 

- void set_use_denoiser(value: bool)
- bool is_using_denoiser()

If true, uses a GPU-based denoising algorithm on the generated lightmap. This eliminates most noise within the generated lightmap at the cost of longer bake times. File sizes are generally not impacted significantly by the use of a denoiser, although lossless compression may do a better job at compressing a denoised image.

---

bool use_texture_for_bounces = true 

- void set_use_texture_for_bounces(value: bool)
- bool is_using_texture_for_bounces()

If true, a texture with the lighting information will be generated to speed up the generation of indirect lighting at the cost of some accuracy. The geometry might exhibit extra light leak artifacts when using low resolution lightmaps or UVs that stretch the lightmap significantly across surfaces. Leave use_texture_for_bounces at its default value of true if unsure.

Note: use_texture_for_bounces only has an effect if bounces is set to a value greater than or equal to 1.
# LightmapProbe

Inherits: Node3D < Node < Object

Represents a single manually placed probe for dynamic object lighting with LightmapGI.

## Description

LightmapProbe represents the position of a single manually placed probe for dynamic object lighting with LightmapGI. Lightmap probes affect the lighting of GeometryInstance3D-derived nodes that have their GeometryInstance3D.gi_mode set to GeometryInstance3D.GI_MODE_DYNAMIC.

Typically, LightmapGI probes are placed automatically by setting LightmapGI.generate_probes_subdiv to a value other than LightmapGI.GENERATE_PROBES_DISABLED. By creating LightmapProbe nodes before baking lightmaps, you can add more probes in specific areas for greater detail, or disable automatic generation and rely only on manually placed probes instead.

Note: LightmapProbe nodes that are placed after baking lightmaps are ignored by dynamic objects. You must bake lightmaps again after creating or modifying LightmapProbes for the probes to be effective.
# LightOccluder2D

Inherits: Node2D < CanvasItem < Node < Object

Occludes light cast by a Light2D, casting shadows.

## Description

Occludes light cast by a Light2D, casting shadows. The LightOccluder2D must be provided with an OccluderPolygon2D in order for the shadow to be computed.

## Tutorials

- 2D lights and shadows

## Properties

OccluderPolygon2D | occluder |
int | occluder_light_mask | 1
bool | sdf_collision | true

---

## Property Descriptions

OccluderPolygon2D occluder 

- void set_occluder_polygon(value: OccluderPolygon2D)
- OccluderPolygon2D get_occluder_polygon()

The OccluderPolygon2D used to compute the shadow.

---

int occluder_light_mask = 1 

- void set_occluder_light_mask(value: int)
- int get_occluder_light_mask()

The LightOccluder2D's occluder light mask. The LightOccluder2D will cast shadows only from Light2D(s) that have the same light mask(s).

---

bool sdf_collision = true 

- void set_as_sdf_collision(value: bool)
- bool is_set_as_sdf_collision()

If enabled, the occluder will be part of a real-time generated signed distance field that can be used in custom shaders.
# LimitAngularVelocityModifier3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

Limit bone rotation angular velocity.

## Description

This modifier limits bone rotation angular velocity by comparing poses between previous and current frame.

You can add bone chains by specifying their root and end bones, then add the bones between them to a list. Modifier processes either that list or the bones excluding those in the list depending on the option exclude.

Note: Most methods in this class take an index parameter. This parameter specifies which setting list entry to return if the IK has multiple entries (e.g. settings//root_bone_name).

## Properties

int | chain_count | 0
bool | exclude | false
int | joint_count | 0
float | max_angular_velocity | 6.2831855

## Methods

void | clear_chains()
int | get_end_bone(index: int) const
String | get_end_bone_name(index: int) const
int | get_root_bone(index: int) const
String | get_root_bone_name(index: int) const
void | reset()
void | set_end_bone(index: int, bone: int)
void | set_end_bone_name(index: int, bone_name: String)
void | set_root_bone(index: int, bone: int)
void | set_root_bone_name(index: int, bone_name: String)

---

## Property Descriptions

int chain_count = 0 

- void set_chain_count(value: int)
- int get_chain_count()

The number of chains.

---

bool exclude = false 

- void set_exclude(value: bool)
- bool is_exclude()

If true, the modifier processes bones not included in the bone list.

If false, the bones processed by the modifier are equal to the bone list.

---

int joint_count = 0 

The number of joints in the list which created by chains dynamically.

---

float max_angular_velocity = 6.2831855 

- void set_max_angular_velocity(value: float)
- float get_max_angular_velocity()

The maximum angular velocity per second.

---

## Method Descriptions

void clear_chains() 

Clear all chains.

---

int get_end_bone(index: int) const 

Returns the end bone index of the bone chain.

---

String get_end_bone_name(index: int) const 

Returns the end bone name of the bone chain.

---

int get_root_bone(index: int) const 

Returns the root bone index of the bone chain.

---

String get_root_bone_name(index: int) const 

Returns the root bone name of the bone chain.

---

void reset() 

Sets the reference pose for angle comparison to the current pose with the influence of constraints removed. This function is automatically triggered when joints change or upon activation.

---

void set_end_bone(index: int, bone: int) 

Sets the end bone index of the bone chain.

---

void set_end_bone_name(index: int, bone_name: String) 

Sets the end bone name of the bone chain.

Note: End bone must be the root bone or a child of the root bone.

---

void set_root_bone(index: int, bone: int) 

Sets the root bone index of the bone chain.

---

void set_root_bone_name(index: int, bone_name: String) 

Sets the root bone name of the bone chain.
# Line2D

Inherits: Node2D < CanvasItem < Node < Object

A 2D polyline that can optionally be textured.

## Description

This node draws a 2D polyline, i.e. a shape consisting of several points connected by segments. Line2D is not a mathematical polyline, i.e. the segments are not infinitely thin. It is intended for rendering and it can be colored and optionally textured.

Warning: Certain configurations may be impossible to draw nicely, such as very sharp angles. In these situations, the node uses fallback drawing logic to look decent.

Note: Line2D is drawn using a 2D mesh.

## Tutorials

- Matrix Transform Demo [https://godotengine.org/asset-library/asset/2787]
- 2.5D Game Demo [https://godotengine.org/asset-library/asset/2783]

## Properties

bool | antialiased | false
LineCapMode | begin_cap_mode | 0
bool | closed | false
Color | default_color | Color(1, 1, 1, 1)
LineCapMode | end_cap_mode | 0
Gradient | gradient |
LineJointMode | joint_mode | 0
PackedVector2Array | points | PackedVector2Array()
int | round_precision | 8
float | sharp_limit | 2.0
Texture2D | texture |
LineTextureMode | texture_mode | 0
float | width | 10.0
Curve | width_curve |

## Methods

void | add_point(position: Vector2, index: int = -1)
void | clear_points()
int | get_point_count() const
Vector2 | get_point_position(index: int) const
void | remove_point(index: int)
void | set_point_position(index: int, position: Vector2)

---

## Enumerations

enum LineJointMode
LineJointMode LINE_JOINT_SHARP = 0

Makes the polyline's joints pointy, connecting the sides of the two segments by extending them until they intersect. If the rotation of a joint is too big (based on sharp_limit), the joint falls back to LINE_JOINT_BEVEL to prevent very long miters.

LineJointMode LINE_JOINT_BEVEL = 1

Makes the polyline's joints bevelled/chamfered, connecting the sides of the two segments with a simple line.

LineJointMode LINE_JOINT_ROUND = 2

Makes the polyline's joints rounded, connecting the sides of the two segments with an arc. The detail of this arc depends on round_precision.

---

enum LineCapMode
LineCapMode LINE_CAP_NONE = 0

Draws no line cap.

LineCapMode LINE_CAP_BOX = 1

Draws the line cap as a box, slightly extending the first/last segment.

LineCapMode LINE_CAP_ROUND = 2

Draws the line cap as a semicircle attached to the first/last segment.

---

enum LineTextureMode
LineTextureMode LINE_TEXTURE_NONE = 0

Takes the left pixels of the texture and renders them over the whole polyline.

LineTextureMode LINE_TEXTURE_TILE = 1

Tiles the texture over the polyline. CanvasItem.texture_repeat of the Line2D node must be CanvasItem.TEXTURE_REPEAT_ENABLED or CanvasItem.TEXTURE_REPEAT_MIRROR for it to work properly.

LineTextureMode LINE_TEXTURE_STRETCH = 2

Stretches the texture across the polyline. CanvasItem.texture_repeat of the Line2D node must be CanvasItem.TEXTURE_REPEAT_DISABLED for best results.

---

## Property Descriptions

bool antialiased = false 

- void set_antialiased(value: bool)
- bool get_antialiased()

If true, the polyline's border will be anti-aliased.

Note: Line2D is not accelerated by batching when being anti-aliased.

---

LineCapMode begin_cap_mode = 0 

- void set_begin_cap_mode(value: LineCapMode)
- LineCapMode get_begin_cap_mode()

The style of the beginning of the polyline, if closed is false.

---

bool closed = false 

- void set_closed(value: bool)
- bool is_closed()

If true and the polyline has more than 2 points, the last point and the first one will be connected by a segment.

Note: The shape of the closing segment is not guaranteed to be seamless if a width_curve is provided.

Note: The joint between the closing segment and the first segment is drawn first and it samples the gradient and the width_curve at the beginning. This is an implementation detail that might change in a future version.

---

Color default_color = Color(1, 1, 1, 1) 

- void set_default_color(value: Color)
- Color get_default_color()

The color of the polyline. Will not be used if a gradient is set.

---

LineCapMode end_cap_mode = 0 

- void set_end_cap_mode(value: LineCapMode)
- LineCapMode get_end_cap_mode()

The style of the end of the polyline, if closed is false.

---

Gradient gradient 

- void set_gradient(value: Gradient)
- Gradient get_gradient()

The gradient is drawn through the whole line from start to finish. The default_color will not be used if this property is set.

---

LineJointMode joint_mode = 0 

- void set_joint_mode(value: LineJointMode)
- LineJointMode get_joint_mode()

The style of the connections between segments of the polyline.

---

PackedVector2Array points = PackedVector2Array() 

- void set_points(value: PackedVector2Array)
- PackedVector2Array get_points()

The points of the polyline, interpreted in local 2D coordinates. Segments are drawn between the adjacent points in this array.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

int round_precision = 8 

- void set_round_precision(value: int)
- int get_round_precision()

The smoothness used for rounded joints and caps. Higher values result in smoother corners, but are more demanding to render and update.

---

float sharp_limit = 2.0 

- void set_sharp_limit(value: float)
- float get_sharp_limit()

Determines the miter limit of the polyline. Normally, when joint_mode is set to LINE_JOINT_SHARP, sharp angles fall back to using the logic of LINE_JOINT_BEVEL joints to prevent very long miters. Higher values of this property mean that the fallback to a bevel joint will happen at sharper angles.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The texture used for the polyline. Uses texture_mode for drawing style.

---

LineTextureMode texture_mode = 0 

- void set_texture_mode(value: LineTextureMode)
- LineTextureMode get_texture_mode()

The style to render the texture of the polyline.

---

float width = 10.0 

- void set_width(value: float)
- float get_width()

The polyline's width.

---

Curve width_curve 

- void set_curve(value: Curve)
- Curve get_curve()

The polyline's width curve. The width of the polyline over its length will be equivalent to the value of the width curve over its domain. The width curve should be a unit Curve.

---

## Method Descriptions

void add_point(position: Vector2, index: int = -1) 

Adds a point with the specified position relative to the polyline's own position. If no index is provided, the new point will be added to the end of the points array.

If index is given, the new point is inserted before the existing point identified by index index. The indices of the points after the new point get increased by 1. The provided index must not exceed the number of existing points in the polyline. See get_point_count().

---

void clear_points() 

Removes all points from the polyline, making it empty.

---

int get_point_count() const 

Returns the number of points in the polyline.

---

Vector2 get_point_position(index: int) const 

Returns the position of the point at index index.

---

void remove_point(index: int) 

Removes the point at index index from the polyline.

---

void set_point_position(index: int, position: Vector2) 

Overwrites the position of the point at the given index with the supplied position.
# LineEdit

Inherits: Control < CanvasItem < Node < Object

An input field for single-line text.

## Description

LineEdit provides an input field for editing a single line of text.

- When the LineEdit control is focused using the keyboard arrow keys, it will only gain focus and not enter edit mode.
- To enter edit mode, click on the control with the mouse, see also keep_editing_on_text_submit.
- To exit edit mode, press ui_text_submit or ui_cancel (by default Escape) actions.
- Check edit(), unedit(), is_editing(), and editing_toggled for more information.

While entering text, it is possible to insert special characters using Unicode, OEM or Windows alt codes:

- To enter Unicode codepoints, hold Alt and type the codepoint on the numpad. For example, to enter the character á (U+00E1), hold Alt and type +E1 on the numpad (the leading zeroes can be omitted).
- To enter OEM codepoints, hold Alt and type the code on the numpad. For example, to enter the character á (OEM 160), hold Alt and type 160 on the numpad.
- To enter Windows codepoints, hold Alt and type the code on the numpad. For example, to enter the character á (Windows 0225), hold Alt and type 0, 2, 2, 5 on the numpad. The leading zero here must not be omitted, as this is how Windows codepoints are distinguished from OEM codepoints.

Important:

- Focusing the LineEdit with ui_focus_next (by default Tab) or ui_focus_prev (by default Shift + Tab) or Control.grab_focus() still enters edit mode (for compatibility).

LineEdit features many built-in shortcuts that are always available (Ctrl here maps to Cmd on macOS):

- Ctrl + C: Copy
- Ctrl + X: Cut
- Ctrl + V or Ctrl + Y: Paste/"yank"
- Ctrl + Z: Undo
- Ctrl + ~: Swap input direction.
- Ctrl + Shift + Z: Redo
- Ctrl + U: Delete text from the caret position to the beginning of the line
- Ctrl + K: Delete text from the caret position to the end of the line
- Ctrl + A: Select all text
- Up Arrow/Down Arrow: Move the caret to the beginning/end of the line

On macOS, some extra keyboard shortcuts are available:

- Cmd + F: Same as Right Arrow, move the caret one character right
- Cmd + B: Same as Left Arrow, move the caret one character left
- Cmd + P: Same as Up Arrow, move the caret to the previous line
- Cmd + N: Same as Down Arrow, move the caret to the next line
- Cmd + D: Same as Delete, delete the character on the right side of caret
- Cmd + H: Same as Backspace, delete the character on the left side of the caret
- Cmd + A: Same as Home, move the caret to the beginning of the line
- Cmd + E: Same as End, move the caret to the end of the line
- Cmd + Left Arrow: Same as Home, move the caret to the beginning of the line
- Cmd + Right Arrow: Same as End, move the caret to the end of the line

Note: Caret movement shortcuts listed above are not affected by shortcut_keys_enabled.

## Properties

HorizontalAlignment | alignment | 0
bool | backspace_deletes_composite_character_enabled | false
bool | caret_blink | false
float | caret_blink_interval | 0.65
int | caret_column | 0
bool | caret_force_displayed | false
bool | caret_mid_grapheme | false
bool | clear_button_enabled | false
bool | context_menu_enabled | true
bool | deselect_on_focus_loss_enabled | true
bool | drag_and_drop_selection_enabled | true
bool | draw_control_chars | false
bool | editable | true
bool | emoji_menu_enabled | true
bool | expand_to_text_length | false
bool | flat | false
FocusMode | focus_mode | 2 (overrides Control)
ExpandMode | icon_expand_mode | 0
bool | keep_editing_on_text_submit | false
String | language | ""
int | max_length | 0
bool | middle_mouse_paste_enabled | true
CursorShape | mouse_default_cursor_shape | 1 (overrides Control)
String | placeholder_text | ""
Texture2D | right_icon |
float | right_icon_scale | 1.0
bool | secret | false
String | secret_character | "•"
bool | select_all_on_focus | false
bool | selecting_enabled | true
bool | shortcut_keys_enabled | true
StructuredTextParser | structured_text_bidi_override | 0
Array | structured_text_bidi_override_options | []
String | text | ""
TextDirection | text_direction | 0
bool | virtual_keyboard_enabled | true
bool | virtual_keyboard_show_on_focus | true
VirtualKeyboardType | virtual_keyboard_type | 0

## Methods

void | apply_ime()
void | cancel_ime()
void | clear()
void | delete_char_at_caret()
void | delete_text(from_column: int, to_column: int)
void | deselect()
void | edit(hide_focus: bool = false)
PopupMenu | get_menu() const
int | get_next_composite_character_column(column: int) const
int | get_previous_composite_character_column(column: int) const
float | get_scroll_offset() const
String | get_selected_text()
int | get_selection_from_column() const
int | get_selection_to_column() const
bool | has_ime_text() const
bool | has_redo() const
bool | has_selection() const
bool | has_undo() const
void | insert_text_at_caret(text: String)
bool | is_editing() const
bool | is_menu_visible() const
void | menu_option(option: int)
void | select(from: int = 0, to: int = -1)
void | select_all()
void | unedit()

## Theme Properties

Color | caret_color | Color(0.95, 0.95, 0.95, 1)
Color | clear_button_color | Color(0.875, 0.875, 0.875, 1)
Color | clear_button_color_pressed | Color(1, 1, 1, 1)
Color | font_color | Color(0.875, 0.875, 0.875, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_placeholder_color | Color(0.875, 0.875, 0.875, 0.6)
Color | font_selected_color | Color(1, 1, 1, 1)
Color | font_uneditable_color | Color(0.875, 0.875, 0.875, 0.5)
Color | selection_color | Color(0.5, 0.5, 0.5, 1)
int | caret_width | 1
int | minimum_character_width | 4
int | outline_size | 0
Font | font |
int | font_size |
Texture2D | clear |
StyleBox | focus |
StyleBox | normal |
StyleBox | read_only |

---

## Signals

editing_toggled(toggled_on: bool) 

Emitted when the LineEdit switches in or out of edit mode.

---

text_change_rejected(rejected_substring: String) 

Emitted when appending text that overflows the max_length. The appended text is truncated to fit max_length, and the part that couldn't fit is passed as the rejected_substring argument.

---

text_changed(new_text: String) 

Emitted when the text changes.

---

text_submitted(new_text: String) 

Emitted when the user presses the ui_text_submit action (by default: Enter or Kp Enter) while the LineEdit has focus.

---

## Enumerations

enum MenuItems
MenuItems MENU_CUT = 0

Cuts (copies and clears) the selected text.

MenuItems MENU_COPY = 1

Copies the selected text.

MenuItems MENU_PASTE = 2

Pastes the clipboard text over the selected text (or at the caret's position).

Non-printable escape characters are automatically stripped from the OS clipboard via String.strip_escapes().

MenuItems MENU_CLEAR = 3

Erases the whole LineEdit text.

MenuItems MENU_SELECT_ALL = 4

Selects the whole LineEdit text.

MenuItems MENU_UNDO = 5

Undoes the previous action.

MenuItems MENU_REDO = 6

Reverse the last undo action.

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

enum VirtualKeyboardType
VirtualKeyboardType KEYBOARD_TYPE_DEFAULT = 0

Default text virtual keyboard.

VirtualKeyboardType KEYBOARD_TYPE_MULTILINE = 1

Multiline virtual keyboard.

VirtualKeyboardType KEYBOARD_TYPE_NUMBER = 2

Virtual number keypad, useful for PIN entry.

VirtualKeyboardType KEYBOARD_TYPE_NUMBER_DECIMAL = 3

Virtual number keypad, useful for entering fractional numbers.

VirtualKeyboardType KEYBOARD_TYPE_PHONE = 4

Virtual phone number keypad.

VirtualKeyboardType KEYBOARD_TYPE_EMAIL_ADDRESS = 5

Virtual keyboard with additional keys to assist with typing email addresses.

VirtualKeyboardType KEYBOARD_TYPE_PASSWORD = 6

Virtual keyboard for entering a password. On most platforms, this should disable autocomplete and autocapitalization.

Note: This is not supported on Web. Instead, this behaves identically to KEYBOARD_TYPE_DEFAULT.

VirtualKeyboardType KEYBOARD_TYPE_URL = 7

Virtual keyboard with additional keys to assist with typing URLs.

---

enum ExpandMode
ExpandMode EXPAND_MODE_ORIGINAL_SIZE = 0

Use the original size for the right icon.

ExpandMode EXPAND_MODE_FIT_TO_TEXT = 1

Scale the right icon's size to match the size of the text.

ExpandMode EXPAND_MODE_FIT_TO_LINE_EDIT = 2

Scale the right icon to fit the LineEdit.

---

## Property Descriptions

HorizontalAlignment alignment = 0 

- void set_horizontal_alignment(value: HorizontalAlignment)
- HorizontalAlignment get_horizontal_alignment()

The text's horizontal alignment.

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

int caret_column = 0 

- void set_caret_column(value: int)
- int get_caret_column()

The caret's column position inside the LineEdit. When set, the text may scroll to accommodate it.

---

bool caret_force_displayed = false 

- void set_caret_force_displayed(value: bool)
- bool is_caret_force_displayed()

If true, the LineEdit will always show the caret, even if not editing or focus is lost.

---

bool caret_mid_grapheme = false 

- void set_caret_mid_grapheme_enabled(value: bool)
- bool is_caret_mid_grapheme_enabled()

Allow moving caret, selecting and removing the individual composite character components.

Note: Backspace is always removing individual composite character components.

---

bool clear_button_enabled = false 

- void set_clear_button_enabled(value: bool)
- bool is_clear_button_enabled()

If true, the LineEdit will show a clear button if text is not empty, which can be used to clear the text quickly.

---

bool context_menu_enabled = true 

- void set_context_menu_enabled(value: bool)
- bool is_context_menu_enabled()

If true, the context menu will appear when right-clicked.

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

bool draw_control_chars = false 

- void set_draw_control_chars(value: bool)
- bool get_draw_control_chars()

If true, control characters are displayed.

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

bool expand_to_text_length = false 

- void set_expand_to_text_length_enabled(value: bool)
- bool is_expand_to_text_length_enabled()

If true, the LineEdit width will increase to stay longer than the text. It will not compress if the text is shortened.

---

bool flat = false 

- void set_flat(value: bool)
- bool is_flat()

If true, the LineEdit doesn't display decoration.

---

ExpandMode icon_expand_mode = 0 

- void set_icon_expand_mode(value: ExpandMode)
- ExpandMode get_icon_expand_mode()

Define the scaling behavior of the right_icon.

---

bool keep_editing_on_text_submit = false 

- void set_keep_editing_on_text_submit(value: bool)
- bool is_editing_kept_on_text_submit()

If true, the LineEdit will not exit edit mode when text is submitted by pressing ui_text_submit action (by default: Enter or Kp Enter).

---

String language = "" 

- void set_language(value: String)
- String get_language()

Language code used for line-breaking and text shaping algorithms. If left empty, the current locale is used instead.

---

int max_length = 0 

- void set_max_length(value: int)
- int get_max_length()

Maximum number of characters that can be entered inside the LineEdit. If 0, there is no limit.

When a limit is defined, characters that would exceed max_length are truncated. This happens both for existing text contents when setting the max length, or for new text inserted in the LineEdit, including pasting.

If any input text is truncated, the text_change_rejected signal is emitted with the truncated substring as a parameter:

```
text = "Hello world"
max_length = 5
# `text` becomes "Hello".
max_length = 10
text += " goodbye"
# `text` becomes "Hello good".
# `text_change_rejected` is emitted with "bye" as a parameter.
```

```
Text = "Hello world";
MaxLength = 5;
// `Text` becomes "Hello".
MaxLength = 10;
Text += " goodbye";
// `Text` becomes "Hello good".
// `text_change_rejected` is emitted with "bye" as a parameter.
```

---

bool middle_mouse_paste_enabled = true 

- void set_middle_mouse_paste_enabled(value: bool)
- bool is_middle_mouse_paste_enabled()

If false, using middle mouse button to paste clipboard will be disabled.

Note: This method is only implemented on Linux.

---

String placeholder_text = "" 

- void set_placeholder(value: String)
- String get_placeholder()

Text shown when the LineEdit is empty. It is not the LineEdit's default value (see text).

---

Texture2D right_icon 

- void set_right_icon(value: Texture2D)
- Texture2D get_right_icon()

Sets the icon that will appear in the right end of the LineEdit if there's no text, or always, if clear_button_enabled is set to false.

---

float right_icon_scale = 1.0 

- void set_right_icon_scale(value: float)
- float get_right_icon_scale()

Scale ratio of the icon when icon_expand_mode is set to EXPAND_MODE_FIT_TO_LINE_EDIT.

---

bool secret = false 

- void set_secret(value: bool)
- bool is_secret()

If true, every character is replaced with the secret character (see secret_character).

---

String secret_character = "•" 

- void set_secret_character(value: String)
- String get_secret_character()

The character to use to mask secret input. Only a single character can be used as the secret character. If it is longer than one character, only the first one will be used. If it is empty, a space will be used instead.

---

bool select_all_on_focus = false 

- void set_select_all_on_focus(value: bool)
- bool is_select_all_on_focus()

If true, the LineEdit will select the whole text when it gains focus.

---

bool selecting_enabled = true 

- void set_selecting_enabled(value: bool)
- bool is_selecting_enabled()

If false, it's impossible to select the text using mouse nor keyboard.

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

String text = "" 

- void set_text(value: String)
- String get_text()

String value of the LineEdit.

Note: Changing text using this property won't emit the text_changed signal.

---

TextDirection text_direction = 0 

- void set_text_direction(value: TextDirection)
- TextDirection get_text_direction()

Base text writing direction.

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

VirtualKeyboardType virtual_keyboard_type = 0 

- void set_virtual_keyboard_type(value: VirtualKeyboardType)
- VirtualKeyboardType get_virtual_keyboard_type()

Specifies the type of virtual keyboard to show.

---

## Method Descriptions

void apply_ime() 

Applies text from the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] (IME) and closes the IME if it is open.

---

void cancel_ime() 

Closes the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] (IME) if it is open. Any text in the IME will be lost.

---

void clear() 

Erases the LineEdit's text.

---

void delete_char_at_caret() 

Deletes one character at the caret's current position (equivalent to pressing Delete).

---

void delete_text(from_column: int, to_column: int) 

Deletes a section of the text going from position from_column to to_column. Both parameters should be within the text's length.

---

void deselect() 

Clears the current selection.

---

void edit(hide_focus: bool = false) 

Allows entering edit mode whether the LineEdit is focused or not. If hide_focus is true, the focused state will not be shown (see Control.grab_focus()).

See also keep_editing_on_text_submit.

---

PopupMenu get_menu() const 

Returns the PopupMenu of this LineEdit. By default, this menu is displayed when right-clicking on the LineEdit.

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
    menu.ItemCount = menu.GetItemIndex(LineEdit.MenuItems.Redo) + 1;
    // Add custom items.
    menu.AddSeparator();
    menu.AddItem("Insert Date", LineEdit.MenuItems.Max + 1);
    // Add event handler.
    menu.IdPressed += OnItemPressed;
}
public void OnItemPressed(int id)
{
    if (id == LineEdit.MenuItems.Max + 1)
    {
        InsertTextAtCaret(Time.GetDateStringFromSystem());
    }
}
```

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their Window.visible property.

---

int get_next_composite_character_column(column: int) const 

Returns the correct column at the end of a composite character like ❤️‍🩹 (mending heart; Unicode: U+2764 U+FE0F U+200D U+1FA79) which is comprised of more than one Unicode code point, if the caret is at the start of the composite character. Also returns the correct column with the caret at mid grapheme and for non-composite characters.

Note: To check at caret location use get_next_composite_character_column(get_caret_column())

---

int get_previous_composite_character_column(column: int) const 

Returns the correct column at the start of a composite character like ❤️‍🩹 (mending heart; Unicode: U+2764 U+FE0F U+200D U+1FA79) which is comprised of more than one Unicode code point, if the caret is at the end of the composite character. Also returns the correct column with the caret at mid grapheme and for non-composite characters.

Note: To check at caret location use get_previous_composite_character_column(get_caret_column())

---

float get_scroll_offset() const 

Returns the scroll offset due to caret_column, as a number of characters.

---

String get_selected_text() 

Returns the text inside the selection.

---

int get_selection_from_column() const 

Returns the selection begin column.

---

int get_selection_to_column() const 

Returns the selection end column.

---

bool has_ime_text() const 

Returns true if the user has text in the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] (IME).

---

bool has_redo() const 

Returns true if a "redo" action is available.

---

bool has_selection() const 

Returns true if the user has selected text.

---

bool has_undo() const 

Returns true if an "undo" action is available.

---

void insert_text_at_caret(text: String) 

Inserts text at the caret. If the resulting value is longer than max_length, nothing happens.

---

bool is_editing() const 

Returns whether the LineEdit is being edited.

---

bool is_menu_visible() const 

Returns whether the menu is visible. Use this instead of get_menu().visible to improve performance (so the creation of the menu is avoided).

---

void menu_option(option: int) 

Executes a given action as defined in the MenuItems enum.

---

void select(from: int = 0, to: int = -1) 

Selects characters inside LineEdit between from and to. By default, from is at the beginning and to at the end.

```
text = "Welcome"
select() # Will select "Welcome".
select(4) # Will select "ome".
select(2, 5) # Will select "lco".
```

```
Text = "Welcome";
Select(); // Will select "Welcome".
Select(4); // Will select "ome".
Select(2, 5); // Will select "lco".
```

---

void select_all() 

Selects the whole String.

---

void unedit() 

Allows exiting edit mode while preserving focus.

---

## Theme Property Descriptions

Color caret_color = Color(0.95, 0.95, 0.95, 1) 

Color of the LineEdit's caret (text cursor). This can be set to a fully transparent color to hide the caret entirely.

---

Color clear_button_color = Color(0.875, 0.875, 0.875, 1) 

Color used as default tint for the clear button.

---

Color clear_button_color_pressed = Color(1, 1, 1, 1) 

Color used for the clear button when it's pressed.

---

Color font_color = Color(0.875, 0.875, 0.875, 1) 

Default font color.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the LineEdit.

---

Color font_placeholder_color = Color(0.875, 0.875, 0.875, 0.6) 

Font color for placeholder_text.

---

Color font_selected_color = Color(1, 1, 1, 1) 

Font color for selected text (inside the selection rectangle).

---

Color font_uneditable_color = Color(0.875, 0.875, 0.875, 0.5) 

Font color when editing is disabled.

---

Color selection_color = Color(0.5, 0.5, 0.5, 1) 

Color of the selection rectangle.

---

int caret_width = 1 

The caret's width in pixels. Greater values can be used to improve accessibility by ensuring the caret is easily visible, or to ensure consistency with a large font size.

---

int minimum_character_width = 4 

Minimum horizontal space for the text (not counting the clear button and content margins). This value is measured in count of 'M' characters (i.e. this number of 'M' characters can be displayed without scrolling).

---

int outline_size = 0 

The size of the text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

Font font 

Font used for the text.

---

int font_size 

Font size of the LineEdit's text.

---

Texture2D clear 

Texture for the clear button. See clear_button_enabled.

---

StyleBox focus 

Background used when LineEdit has GUI focus. The focus StyleBox is displayed over the base StyleBox, so a partially transparent StyleBox should be used to ensure the base StyleBox remains visible. A StyleBox that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a StyleBoxEmpty resource. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.

---

StyleBox normal 

Default background for the LineEdit.

---

StyleBox read_only 

Background used when LineEdit is in read-only mode (editable is set to false).
# LinkButton

Inherits: BaseButton < Control < CanvasItem < Node < Object

A button that represents a link.

## Description

A button that represents a link. This type of button is primarily used for interactions that cause a context change (like linking to a web page).

See also BaseButton which contains common properties and methods associated with this node.

## Properties

String | ellipsis_char | "…"
FocusMode | focus_mode | 3 (overrides Control)
String | language | ""
CursorShape | mouse_default_cursor_shape | 2 (overrides Control)
StructuredTextParser | structured_text_bidi_override | 0
Array | structured_text_bidi_override_options | []
String | text | ""
TextDirection | text_direction | 0
OverrunBehavior | text_overrun_behavior | 0
UnderlineMode | underline | 0
String | uri | ""

## Theme Properties

Color | font_color | Color(0.875, 0.875, 0.875, 1)
Color | font_disabled_color | Color(0, 0, 0, 1)
Color | font_focus_color | Color(0.95, 0.95, 0.95, 1)
Color | font_hover_color | Color(0.95, 0.95, 0.95, 1)
Color | font_hover_pressed_color | Color(0, 0, 0, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_pressed_color | Color(1, 1, 1, 1)
int | outline_size | 0
int | underline_spacing | 2
Font | font |
int | font_size |
StyleBox | focus |

---

## Enumerations

enum UnderlineMode
UnderlineMode UNDERLINE_MODE_ALWAYS = 0

The LinkButton will always show an underline at the bottom of its text.

UnderlineMode UNDERLINE_MODE_ON_HOVER = 1

The LinkButton will show an underline at the bottom of its text when the mouse cursor is over it.

UnderlineMode UNDERLINE_MODE_NEVER = 2

The LinkButton will never show an underline at the bottom of its text.

---

## Property Descriptions

String ellipsis_char = "…" 

- void set_ellipsis_char(value: String)
- String get_ellipsis_char()

Ellipsis character used for text clipping.

---

String language = "" 

- void set_language(value: String)
- String get_language()

Language code used for line-breaking and text shaping algorithms. If left empty, the current locale is used instead.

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

String text = "" 

- void set_text(value: String)
- String get_text()

The button's text that will be displayed inside the button's area.

---

TextDirection text_direction = 0 

- void set_text_direction(value: TextDirection)
- TextDirection get_text_direction()

Base text writing direction.

---

OverrunBehavior text_overrun_behavior = 0 

- void set_text_overrun_behavior(value: OverrunBehavior)
- OverrunBehavior get_text_overrun_behavior()

Sets the clipping behavior when the text exceeds the node's bounding rectangle.

---

UnderlineMode underline = 0 

- void set_underline_mode(value: UnderlineMode)
- UnderlineMode get_underline_mode()

The underline mode to use for the text.

---

String uri = "" 

- void set_uri(value: String)
- String get_uri()

The URI [https://en.wikipedia.org/wiki/Uniform_Resource_Identifier] for this LinkButton. If set to a valid URI, pressing the button opens the URI using the operating system's default program for the protocol (via OS.shell_open()). HTTP and HTTPS URLs open the default web browser.

```
uri = "https://godotengine.org"  # Opens the URL in the default web browser.
uri = "C:\SomeFolder"  # Opens the file explorer at the given path.
uri = "C:\SomeImage.png"  # Opens the given image in the default viewing app.
```

```
Uri = "https://godotengine.org"; // Opens the URL in the default web browser.
Uri = "C:\SomeFolder"; // Opens the file explorer at the given path.
Uri = "C:\SomeImage.png"; // Opens the given image in the default viewing app.
```

---

## Theme Property Descriptions

Color font_color = Color(0.875, 0.875, 0.875, 1) 

Default text Color of the LinkButton.

---

Color font_disabled_color = Color(0, 0, 0, 1) 

Text Color used when the LinkButton is disabled.

---

Color font_focus_color = Color(0.95, 0.95, 0.95, 1) 

Text Color used when the LinkButton is focused. Only replaces the normal text color of the button. Disabled, hovered, and pressed states take precedence over this color.

---

Color font_hover_color = Color(0.95, 0.95, 0.95, 1) 

Text Color used when the LinkButton is being hovered.

---

Color font_hover_pressed_color = Color(0, 0, 0, 1) 

Text Color used when the LinkButton is being hovered and pressed.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the LinkButton.

---

Color font_pressed_color = Color(1, 1, 1, 1) 

Text Color used when the LinkButton is being pressed.

---

int outline_size = 0 

The size of the text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

int underline_spacing = 2 

The vertical space between the baseline of text and the underline.

---

Font font 

Font of the LinkButton's text.

---

int font_size 

Font size of the LinkButton's text.

---

StyleBox focus 

StyleBox used when the LinkButton is focused. The focus StyleBox is displayed over the base StyleBox, so a partially transparent StyleBox should be used to ensure the base StyleBox remains visible. A StyleBox that represents an outline or an underline works well for this purpose. To disable the focus visual effect, assign a StyleBoxEmpty resource. Note that disabling the focus visual effect will harm keyboard/controller navigation usability, so this is not recommended for accessibility reasons.
# LookAtModifier3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

The LookAtModifier3D rotates a bone to look at a target.

## Description

This SkeletonModifier3D rotates a bone to look at a target. This is helpful for moving a character's head to look at the player, rotating a turret to look at a target, or any other case where you want to make a bone rotate towards something quickly and easily.

When applying multiple LookAtModifier3Ds, the LookAtModifier3D assigned to the parent bone must be put above the LookAtModifier3D assigned to the child bone in the list in order for the child bone results to be correct.

## Properties

int | bone | -1
String | bone_name | ""
float | duration | 0.0
EaseType | ease_type | 0
BoneAxis | forward_axis | 4
int | origin_bone |
String | origin_bone_name |
NodePath | origin_external_node |
OriginFrom | origin_from | 0
Vector3 | origin_offset | Vector3(0, 0, 0)
float | origin_safe_margin | 0.1
float | primary_damp_threshold |
float | primary_limit_angle |
float | primary_negative_damp_threshold |
float | primary_negative_limit_angle |
float | primary_positive_damp_threshold |
float | primary_positive_limit_angle |
Axis | primary_rotation_axis | 1
bool | relative | false
float | secondary_damp_threshold |
float | secondary_limit_angle |
float | secondary_negative_damp_threshold |
float | secondary_negative_limit_angle |
float | secondary_positive_damp_threshold |
float | secondary_positive_limit_angle |
bool | symmetry_limitation |
NodePath | target_node | NodePath("")
TransitionType | transition_type | 0
bool | use_angle_limitation | false
bool | use_secondary_rotation | true

## Methods

float | get_interpolation_remaining() const
bool | is_interpolating() const
bool | is_target_within_limitation() const

---

## Enumerations

enum OriginFrom
OriginFrom ORIGIN_FROM_SELF = 0

The bone rest position of the bone specified in bone is used as origin.

OriginFrom ORIGIN_FROM_SPECIFIC_BONE = 1

The bone global pose position of the bone specified in origin_bone is used as origin.

Note: It is recommended that you select only the parent bone unless you are familiar with the bone processing process. The specified bone pose at the time the LookAtModifier3D is processed is used as a reference. In other words, if you specify a child bone and the LookAtModifier3D causes the child bone to move, the rendered result and direction will not match.

OriginFrom ORIGIN_FROM_EXTERNAL_NODE = 2

The global position of the Node3D specified in origin_external_node is used as origin.

Note: Same as ORIGIN_FROM_SPECIFIC_BONE, when specifying a BoneAttachment3D with a child bone assigned, the rendered result and direction will not match.

---

## Property Descriptions

int bone = -1 

- void set_bone(value: int)
- int get_bone()

Index of the bone_name in the parent Skeleton3D.

---

String bone_name = "" 

- void set_bone_name(value: String)
- String get_bone_name()

The bone name of the Skeleton3D that the modification will operate on.

---

float duration = 0.0 

- void set_duration(value: float)
- float get_duration()

The duration of the time-based interpolation. Interpolation is triggered at the following cases:

- When the target node is changed
- When an axis is flipped due to angle limitation

Note: The flipping occurs when the target is outside the angle limitation and the internally computed secondary rotation axis of the forward vector is flipped. Visually, it occurs when the target is outside the angle limitation and crosses the plane of the forward_axis and primary_rotation_axis.

---

EaseType ease_type = 0 

- void set_ease_type(value: EaseType)
- EaseType get_ease_type()

The ease type of the time-based interpolation. See also EaseType.

---

BoneAxis forward_axis = 4 

- void set_forward_axis(value: BoneAxis)
- BoneAxis get_forward_axis()

The forward axis of the bone. This SkeletonModifier3D modifies the bone so that this axis points toward the target_node.

---

int origin_bone 

- void set_origin_bone(value: int)
- int get_origin_bone()

Index of the origin_bone_name in the parent Skeleton3D.

---

String origin_bone_name 

- void set_origin_bone_name(value: String)
- String get_origin_bone_name()

If origin_from is ORIGIN_FROM_SPECIFIC_BONE, the bone global pose position specified for this is used as origin.

---

NodePath origin_external_node 

- void set_origin_external_node(value: NodePath)
- NodePath get_origin_external_node()

If origin_from is ORIGIN_FROM_EXTERNAL_NODE, the global position of the Node3D specified for this is used as origin.

---

OriginFrom origin_from = 0 

- void set_origin_from(value: OriginFrom)
- OriginFrom get_origin_from()

This value determines from what origin is retrieved for use in the calculation of the forward vector.

---

Vector3 origin_offset = Vector3(0, 0, 0) 

- void set_origin_offset(value: Vector3)
- Vector3 get_origin_offset()

The offset of the bone pose origin. Matching the origins by offset is useful for cases where multiple bones must always face the same direction, such as the eyes.

Note: This value indicates the local position of the object set in origin_from.

---

float origin_safe_margin = 0.1 

- void set_origin_safe_margin(value: float)
- float get_origin_safe_margin()

If the target passes through too close to the origin than this value, time-based interpolation is used even if the target is within the angular limitations, to prevent the angular velocity from becoming too high.

---

float primary_damp_threshold 

- void set_primary_damp_threshold(value: float)
- float get_primary_damp_threshold()

The threshold to start damping for primary_limit_angle. It provides non-linear (b-spline) interpolation, let it feel more resistance the more it rotate to the edge limit. This is useful for simulating the limits of human motion.

If 1.0, no damping is performed. If 0.0, damping is always performed.

---

float primary_limit_angle 

- void set_primary_limit_angle(value: float)
- float get_primary_limit_angle()

The limit angle of the primary rotation when symmetry_limitation is true, in radians.

---

float primary_negative_damp_threshold 

- void set_primary_negative_damp_threshold(value: float)
- float get_primary_negative_damp_threshold()

The threshold to start damping for primary_negative_limit_angle.

---

float primary_negative_limit_angle 

- void set_primary_negative_limit_angle(value: float)
- float get_primary_negative_limit_angle()

The limit angle of negative side of the primary rotation when symmetry_limitation is false, in radians.

---

float primary_positive_damp_threshold 

- void set_primary_positive_damp_threshold(value: float)
- float get_primary_positive_damp_threshold()

The threshold to start damping for primary_positive_limit_angle.

---

float primary_positive_limit_angle 

- void set_primary_positive_limit_angle(value: float)
- float get_primary_positive_limit_angle()

The limit angle of positive side of the primary rotation when symmetry_limitation is false, in radians.

---

Axis primary_rotation_axis = 1 

- void set_primary_rotation_axis(value: Axis)
- Axis get_primary_rotation_axis()

The axis of the first rotation. This SkeletonModifier3D works by compositing the rotation by Euler angles to prevent to rotate the forward_axis.

---

bool relative = false 

- void set_relative(value: bool)
- bool is_relative()

The relative option. If true, the rotation is applied relative to the pose. If false, the rotation is applied relative to the rest. It means to replace the current pose with the LookAtModifier3D's result.

Note: This option affects the base angle for use_angle_limitation. Since the LookAtModifier3D relies strongly on Euler rotation, the axis that determines the limitation and the actual rotation are strongly tied together.

---

float secondary_damp_threshold 

- void set_secondary_damp_threshold(value: float)
- float get_secondary_damp_threshold()

The threshold to start damping for secondary_limit_angle.

---

float secondary_limit_angle 

- void set_secondary_limit_angle(value: float)
- float get_secondary_limit_angle()

The limit angle of the secondary rotation when symmetry_limitation is true, in radians.

---

float secondary_negative_damp_threshold 

- void set_secondary_negative_damp_threshold(value: float)
- float get_secondary_negative_damp_threshold()

The threshold to start damping for secondary_negative_limit_angle.

---

float secondary_negative_limit_angle 

- void set_secondary_negative_limit_angle(value: float)
- float get_secondary_negative_limit_angle()

The limit angle of negative side of the secondary rotation when symmetry_limitation is false, in radians.

---

float secondary_positive_damp_threshold 

- void set_secondary_positive_damp_threshold(value: float)
- float get_secondary_positive_damp_threshold()

The threshold to start damping for secondary_positive_limit_angle.

---

float secondary_positive_limit_angle 

- void set_secondary_positive_limit_angle(value: float)
- float get_secondary_positive_limit_angle()

The limit angle of positive side of the secondary rotation when symmetry_limitation is false, in radians.

---

bool symmetry_limitation 

- void set_symmetry_limitation(value: bool)
- bool is_limitation_symmetry()

If true, the limitations are spread from the bone symmetrically.

If false, the limitation can be specified separately for each side of the bone rest.

---

NodePath target_node = NodePath("") 

- void set_target_node(value: NodePath)
- NodePath get_target_node()

The NodePath to the node that is the target for the look at modification. This node is what the modification will rotate the bone to.

---

TransitionType transition_type = 0 

- void set_transition_type(value: TransitionType)
- TransitionType get_transition_type()

The transition type of the time-based interpolation. See also TransitionType.

---

bool use_angle_limitation = false 

- void set_use_angle_limitation(value: bool)
- bool is_using_angle_limitation()

If true, limits the amount of rotation. For example, this helps to prevent a character's neck from rotating 360 degrees.

Note: As with AnimationTree blending, interpolation is provided that favors Skeleton3D.get_bone_rest() or Skeleton3D.get_bone_pose() depends on the relative option. This means that interpolation does not select the shortest path in some cases.

Note: Some values for transition_type (such as Tween.TRANS_BACK, Tween.TRANS_ELASTIC, and Tween.TRANS_SPRING) may exceed the limitations. If interpolation occurs while overshooting the limitations, the result might not respect the bone rest.

---

bool use_secondary_rotation = true 

- void set_use_secondary_rotation(value: bool)
- bool is_using_secondary_rotation()

If true, provides rotation by two axes.

---

## Method Descriptions

float get_interpolation_remaining() const 

Returns the remaining seconds of the time-based interpolation.

---

bool is_interpolating() const 

Returns true if time-based interpolation is running. If true, it is equivalent to get_interpolation_remaining() returning 0.0.

This is useful to determine whether a LookAtModifier3D can be removed safely.

---

bool is_target_within_limitation() const 

Returns whether the target is within the angle limitations. It is useful for unsetting the target_node when the target is outside of the angle limitations.

Note: The value is updated after SkeletonModifier3D._process_modification(). To retrieve this value correctly, we recommend using the signal SkeletonModifier3D.modification_processed.
# MarginContainer

Inherits: Container < Control < CanvasItem < Node < Object

Inherited By: EditorDock

A container that keeps a margin around its child controls.

## Description

MarginContainer adds an adjustable margin on each side of its child controls. The margins are added around all children, not around each individual one. To control the MarginContainer's margins, use the margin_* theme properties listed below.

Note: The margin sizes are theme overrides, not normal properties. This is an example of how to change them in code:

```
# This code sample assumes the current script is extending MarginContainer.
var margin_value = 100
add_theme_constant_override("margin_top", margin_value)
add_theme_constant_override("margin_left", margin_value)
add_theme_constant_override("margin_bottom", margin_value)
add_theme_constant_override("margin_right", margin_value)
```

```
// This code sample assumes the current script is extending MarginContainer.
int marginValue = 100;
AddThemeConstantOverride("margin_top", marginValue);
AddThemeConstantOverride("margin_left", marginValue);
AddThemeConstantOverride("margin_bottom", marginValue);
AddThemeConstantOverride("margin_right", marginValue);
```

## Tutorials

- Using Containers

## Theme Properties

int | margin_bottom | 0
int | margin_left | 0
int | margin_right | 0
int | margin_top | 0

---

## Theme Property Descriptions

int margin_bottom = 0 

Offsets towards the inside direct children of the container by this amount of pixels from the bottom.

---

int margin_left = 0 

Offsets towards the inside direct children of the container by this amount of pixels from the left.

---

int margin_right = 0 

Offsets towards the inside direct children of the container by this amount of pixels from the right.

---

int margin_top = 0 

Offsets towards the inside direct children of the container by this amount of pixels from the top.
# Marker2D

Inherits: Node2D < CanvasItem < Node < Object

Generic 2D position hint for editing.

## Description

Generic 2D position hint for editing. It's just like a plain Node2D, but it displays as a cross in the 2D editor at all times. You can set the cross' visual size by using the gizmo in the 2D editor while the node is selected.

## Properties

float | gizmo_extents | 10.0

---

## Property Descriptions

float gizmo_extents = 10.0 

- void set_gizmo_extents(value: float)
- float get_gizmo_extents()

Size of the gizmo cross that appears in the editor.
# Marker3D

Inherits: Node3D < Node < Object

Generic 3D position hint for editing.

## Description

Generic 3D position hint for editing. It's just like a plain Node3D, but it displays as a cross in the 3D editor at all times.

## Properties

float | gizmo_extents | 0.25

---

## Property Descriptions

float gizmo_extents = 0.25 

- void set_gizmo_extents(value: float)
- float get_gizmo_extents()

Size of the gizmo cross that appears in the editor.
# MenuBar

Inherits: Control < CanvasItem < Node < Object

A horizontal menu bar that creates a menu for each PopupMenu child.

## Description

A horizontal menu bar that creates a menu for each PopupMenu child. New items are created by adding PopupMenus to this node. Item title is determined by Window.title, or node name if Window.title is empty. Item title can be overridden using set_menu_title().

## Properties

bool | flat | false
FocusMode | focus_mode | 3 (overrides Control)
String | language | ""
bool | prefer_global_menu | true
int | start_index | -1
bool | switch_on_hover | true
TextDirection | text_direction | 0

## Methods

int | get_menu_count() const
PopupMenu | get_menu_popup(menu: int) const
String | get_menu_title(menu: int) const
String | get_menu_tooltip(menu: int) const
bool | is_menu_disabled(menu: int) const
bool | is_menu_hidden(menu: int) const
bool | is_native_menu() const
void | set_disable_shortcuts(disabled: bool)
void | set_menu_disabled(menu: int, disabled: bool)
void | set_menu_hidden(menu: int, hidden: bool)
void | set_menu_title(menu: int, title: String)
void | set_menu_tooltip(menu: int, tooltip: String)

## Theme Properties

Color | font_color | Color(0.875, 0.875, 0.875, 1)
Color | font_disabled_color | Color(0.875, 0.875, 0.875, 0.5)
Color | font_focus_color | Color(0.95, 0.95, 0.95, 1)
Color | font_hover_color | Color(0.95, 0.95, 0.95, 1)
Color | font_hover_pressed_color | Color(1, 1, 1, 1)
Color | font_outline_color | Color(0, 0, 0, 1)
Color | font_pressed_color | Color(1, 1, 1, 1)
int | h_separation | 4
int | outline_size | 0
Font | font |
int | font_size |
StyleBox | disabled |
StyleBox | disabled_mirrored |
StyleBox | hover |
StyleBox | hover_mirrored |
StyleBox | hover_pressed |
StyleBox | hover_pressed_mirrored |
StyleBox | normal |
StyleBox | normal_mirrored |
StyleBox | pressed |
StyleBox | pressed_mirrored |

---

## Property Descriptions

bool flat = false 

- void set_flat(value: bool)
- bool is_flat()

Flat MenuBar don't display item decoration.

---

String language = "" 

- void set_language(value: String)
- String get_language()

Language code used for line-breaking and text shaping algorithms. If left empty, the current locale is used instead.

---

bool prefer_global_menu = true 

- void set_prefer_global_menu(value: bool)
- bool is_prefer_global_menu()

If true, MenuBar will use system global menu when supported.

Note: If true and global menu is supported, this node is not displayed, has zero size, and all its child nodes except PopupMenus are inaccessible.

Note: This property overrides the value of the PopupMenu.prefer_native_menu property of the child nodes.

---

int start_index = -1 

- void set_start_index(value: int)
- int get_start_index()

Position order in the global menu to insert MenuBar items at. All menu items in the MenuBar are always inserted as a continuous range. Menus with lower start_index are inserted first. Menus with start_index equal to -1 are inserted last.

---

bool switch_on_hover = true 

- void set_switch_on_hover(value: bool)
- bool is_switch_on_hover()

If true, when the cursor hovers above menu item, it will close the current PopupMenu and open the other one.

---

TextDirection text_direction = 0 

- void set_text_direction(value: TextDirection)
- TextDirection get_text_direction()

Base text writing direction.

---

## Method Descriptions

int get_menu_count() const 

Returns number of menu items.

---

PopupMenu get_menu_popup(menu: int) const 

Returns PopupMenu associated with menu item.

---

String get_menu_title(menu: int) const 

Returns menu item title.

---

String get_menu_tooltip(menu: int) const 

Returns menu item tooltip.

---

bool is_menu_disabled(menu: int) const 

Returns true if the menu item is disabled.

---

bool is_menu_hidden(menu: int) const 

Returns true if the menu item is hidden.

---

bool is_native_menu() const 

Returns true if the current system's global menu is supported and used by this MenuBar.

---

void set_disable_shortcuts(disabled: bool) 

If true, shortcuts are disabled and cannot be used to trigger the button.

---

void set_menu_disabled(menu: int, disabled: bool) 

If true, menu item is disabled.

---

void set_menu_hidden(menu: int, hidden: bool) 

If true, menu item is hidden.

---

void set_menu_title(menu: int, title: String) 

Sets menu item title.

---

void set_menu_tooltip(menu: int, tooltip: String) 

Sets menu item tooltip.

---

## Theme Property Descriptions

Color font_color = Color(0.875, 0.875, 0.875, 1) 

Default text Color of the menu item.

---

Color font_disabled_color = Color(0.875, 0.875, 0.875, 0.5) 

Text Color used when the menu item is disabled.

---

Color font_focus_color = Color(0.95, 0.95, 0.95, 1) 

Text Color used when the menu item is focused. Only replaces the normal text color of the menu item. Disabled, hovered, and pressed states take precedence over this color.

---

Color font_hover_color = Color(0.95, 0.95, 0.95, 1) 

Text Color used when the menu item is being hovered.

---

Color font_hover_pressed_color = Color(1, 1, 1, 1) 

Text Color used when the menu item is being hovered and pressed.

---

Color font_outline_color = Color(0, 0, 0, 1) 

The tint of text outline of the menu item.

---

Color font_pressed_color = Color(1, 1, 1, 1) 

Text Color used when the menu item is being pressed.

---

int h_separation = 4 

The horizontal space between menu items.

---

int outline_size = 0 

The size of the text outline.

Note: If using a font with FontFile.multichannel_signed_distance_field enabled, its FontFile.msdf_pixel_range must be set to at least twice the value of outline_size for outline rendering to look correct. Otherwise, the outline may appear to be cut off earlier than intended.

---

Font font 

Font of the menu item's text.

---

int font_size 

Font size of the menu item's text.

---

StyleBox disabled 

StyleBox used when the menu item is disabled.

---

StyleBox disabled_mirrored 

StyleBox used when the menu item is disabled (for right-to-left layouts).

---

StyleBox hover 

StyleBox used when the menu item is being hovered.

---

StyleBox hover_mirrored 

StyleBox used when the menu item is being hovered (for right-to-left layouts).

---

StyleBox hover_pressed 

StyleBox used when the menu item is being pressed and hovered at the same time.

---

StyleBox hover_pressed_mirrored 

StyleBox used when the menu item is being pressed and hovered at the same time (for right-to-left layouts).

---

StyleBox normal 

Default StyleBox for the menu item.

---

StyleBox normal_mirrored 

Default StyleBox for the menu item (for right-to-left layouts).

---

StyleBox pressed 

StyleBox used when the menu item is being pressed.

---

StyleBox pressed_mirrored 

StyleBox used when the menu item is being pressed (for right-to-left layouts).
# MenuButton

Inherits: Button < BaseButton < Control < CanvasItem < Node < Object

A button that brings up a PopupMenu when clicked.

## Description

A button that brings up a PopupMenu when clicked. To create new items inside this PopupMenu, use get_popup().add_item("My Item Name"). You can also create them directly from Godot editor's inspector.

See also BaseButton which contains common properties and methods associated with this node.

## Properties

ActionMode | action_mode | 0 (overrides BaseButton)
bool | flat | true (overrides Button)
FocusMode | focus_mode | 3 (overrides Control)
int | item_count | 0
int | popup/item_{index}/checkable | 0
bool | popup/item_{index}/checked | false
bool | popup/item_{index}/disabled | false
Texture2D | popup/item_{index}/icon |
int | popup/item_{index}/id | 0
bool | popup/item_{index}/separator | false
String | popup/item_{index}/text | ""
bool | switch_on_hover | false
bool | toggle_mode | true (overrides BaseButton)

## Methods

PopupMenu | get_popup() const
void | set_disable_shortcuts(disabled: bool)
void | show_popup()

---

## Signals

about_to_popup() 

Emitted when the PopupMenu of this MenuButton is about to show.

---

## Property Descriptions

int item_count = 0 

- void set_item_count(value: int)
- int get_item_count()

The number of items currently in the list.

---

int popup/item_{index}/checkable = 0 

The checkable item type of the item at index.

Note: index is a value in the 0 .. item_count - 1 range.

---

bool popup/item_{index}/checked = false 

If true, the item at index is checked.

Note: index is a value in the 0 .. item_count - 1 range.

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

bool switch_on_hover = false 

- void set_switch_on_hover(value: bool)
- bool is_switch_on_hover()

If true, when the cursor hovers above another MenuButton within the same parent which also has switch_on_hover enabled, it will close the current MenuButton and open the other one.

---

## Method Descriptions

PopupMenu get_popup() const 

Returns the PopupMenu contained in this button.

Warning: This is a required internal node, removing and freeing it may cause a crash. If you wish to hide it or any of its children, use their Window.visible property.

---

void set_disable_shortcuts(disabled: bool) 

If true, shortcuts are disabled and cannot be used to trigger the button.

---

void show_popup() 

Adjusts popup position and sizing for the MenuButton, then shows the PopupMenu. Prefer this over using get_popup().popup().
# MeshInstance2D

Inherits: Node2D < CanvasItem < Node < Object

Node used for displaying a Mesh in 2D.

## Description

Node used for displaying a Mesh in 2D. This can be faster to render compared to displaying a Sprite2D node with large transparent areas, especially if the node takes up a lot of space on screen at high viewport resolutions. This is because using a mesh designed to fit the sprite's opaque areas will reduce GPU fill rate utilization (at the cost of increased vertex processing utilization).

When a Mesh has to be instantiated more than thousands of times close to each other, consider using a MultiMesh in a MultiMeshInstance2D instead.

A MeshInstance2D can be created from an existing Sprite2D via a tool in the editor toolbar. Select the Sprite2D node, then choose Sprite2D > Convert to MeshInstance2D at the top of the 2D editor viewport.

## Tutorials

- 2D meshes

## Properties

Mesh | mesh
Texture2D | texture

---

## Signals

texture_changed() 

Emitted when the texture is changed.

---

## Property Descriptions

Mesh mesh 

- void set_mesh(value: Mesh)
- Mesh get_mesh()

The Mesh that will be drawn by the MeshInstance2D.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The Texture2D that will be used if using the default CanvasItemMaterial. Can be accessed as TEXTURE in CanvasItem shader.
# MeshInstance3D

Inherits: GeometryInstance3D < VisualInstance3D < Node3D < Node < Object

Inherited By: SoftBody3D

Node that instances meshes into a scenario.

## Description

MeshInstance3D is a node that takes a Mesh resource and adds it to the current scenario by creating an instance of it. This is the class most often used to render 3D geometry and can be used to instance a single Mesh in many places. This allows reusing geometry, which can save on resources. When a Mesh has to be instantiated more than thousands of times at close proximity, consider using a MultiMesh in a MultiMeshInstance3D instead.

## Tutorials

- 3D Material Testers Demo [https://godotengine.org/asset-library/asset/2742]
- 3D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2739]
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

Mesh | mesh |
NodePath | skeleton | NodePath("")
Skin | skin |

## Methods

ArrayMesh | bake_mesh_from_current_blend_shape_mix(existing: ArrayMesh = null)
ArrayMesh | bake_mesh_from_current_skeleton_pose(existing: ArrayMesh = null)
void | create_convex_collision(clean: bool = true, simplify: bool = false)
void | create_debug_tangents()
void | create_multiple_convex_collisions(settings: MeshConvexDecompositionSettings = null)
void | create_trimesh_collision()
int | find_blend_shape_by_name(name: StringName)
Material | get_active_material(surface: int) const
int | get_blend_shape_count() const
float | get_blend_shape_value(blend_shape_idx: int) const
SkinReference | get_skin_reference() const
Material | get_surface_override_material(surface: int) const
int | get_surface_override_material_count() const
void | set_blend_shape_value(blend_shape_idx: int, value: float)
void | set_surface_override_material(surface: int, material: Material)

---

## Property Descriptions

Mesh mesh 

- void set_mesh(value: Mesh)
- Mesh get_mesh()

The Mesh resource for the instance.

---

NodePath skeleton = NodePath("") 

- void set_skeleton_path(value: NodePath)
- NodePath get_skeleton_path()

NodePath to the Skeleton3D associated with the instance.

Note: The default value of this property has changed in Godot 4.6. Enable ProjectSettings.animation/compatibility/default_parent_skeleton_in_mesh_instance_3d if the old behavior is needed for compatibility.

---

Skin skin 

- void set_skin(value: Skin)
- Skin get_skin()

The Skin to be used by this instance.

---

## Method Descriptions

ArrayMesh bake_mesh_from_current_blend_shape_mix(existing: ArrayMesh = null) 

Takes a snapshot from the current ArrayMesh with all blend shapes applied according to their current weights and bakes it to the provided existing mesh. If no existing mesh is provided a new ArrayMesh is created, baked and returned. Mesh surface materials are not copied.

Performance: Mesh data needs to be received from the GPU, stalling the RenderingServer in the process.

---

ArrayMesh bake_mesh_from_current_skeleton_pose(existing: ArrayMesh = null) 

Takes a snapshot of the current animated skeleton pose of the skinned mesh and bakes it to the provided existing mesh. If no existing mesh is provided a new ArrayMesh is created, baked, and returned. Requires a skeleton with a registered skin to work. Blendshapes are ignored. Mesh surface materials are not copied.

Performance: Mesh data needs to be retrieved from the GPU, stalling the RenderingServer in the process.

---

void create_convex_collision(clean: bool = true, simplify: bool = false) 

This helper creates a StaticBody3D child node with a ConvexPolygonShape3D collision shape calculated from the mesh geometry. It's mainly used for testing.

If clean is true (default), duplicate and interior vertices are removed automatically. You can set it to false to make the process faster if not needed.

If simplify is true, the geometry can be further simplified to reduce the number of vertices. Disabled by default.

---

void create_debug_tangents() 

This helper creates a MeshInstance3D child node with gizmos at every vertex calculated from the mesh geometry. It's mainly used for testing.

---

void create_multiple_convex_collisions(settings: MeshConvexDecompositionSettings = null) 

This helper creates a StaticBody3D child node with multiple ConvexPolygonShape3D collision shapes calculated from the mesh geometry via convex decomposition. The convex decomposition operation can be controlled with parameters from the optional settings.

---

void create_trimesh_collision() 

This helper creates a StaticBody3D child node with a ConcavePolygonShape3D collision shape calculated from the mesh geometry. It's mainly used for testing.

---

int find_blend_shape_by_name(name: StringName) 

Returns the index of the blend shape with the given name. Returns -1 if no blend shape with this name exists, including when mesh is null.

---

Material get_active_material(surface: int) const 

Returns the Material that will be used by the Mesh when drawing. This can return the GeometryInstance3D.material_override, the surface override Material defined in this MeshInstance3D, or the surface Material defined in the mesh. For example, if GeometryInstance3D.material_override is used, all surfaces will return the override material.

Returns null if no material is active, including when mesh is null.

---

int get_blend_shape_count() const 

Returns the number of blend shapes available. Produces an error if mesh is null.

---

float get_blend_shape_value(blend_shape_idx: int) const 

Returns the value of the blend shape at the given blend_shape_idx. Returns 0.0 and produces an error if mesh is null or doesn't have a blend shape at that index.

---

SkinReference get_skin_reference() const 

Returns the internal SkinReference containing the skeleton's RID attached to this RID. See also Resource.get_rid(), SkinReference.get_skeleton(), and RenderingServer.instance_attach_skeleton().

---

Material get_surface_override_material(surface: int) const 

Returns the override Material for the specified surface of the Mesh resource. See also get_surface_override_material_count().

Note: This returns the Material associated to the MeshInstance3D's Surface Material Override properties, not the material within the Mesh resource. To get the material within the Mesh resource, use Mesh.surface_get_material() instead.

---

int get_surface_override_material_count() const 

Returns the number of surface override materials. This is equivalent to Mesh.get_surface_count(). See also get_surface_override_material().

---

void set_blend_shape_value(blend_shape_idx: int, value: float) 

Sets the value of the blend shape at blend_shape_idx to value. Produces an error if mesh is null or doesn't have a blend shape at that index.

---

void set_surface_override_material(surface: int, material: Material) 

Sets the override material for the specified surface of the Mesh resource. This material is associated with this MeshInstance3D rather than with mesh.

Note: This assigns the Material associated to the MeshInstance3D's Surface Material Override properties, not the material within the Mesh resource. To set the material within the Mesh resource, use Mesh.surface_set_material() instead.
# MissingNode

Inherits: Node < Object

An internal editor class intended for keeping the data of unrecognized nodes.

## Description

This is an internal editor class intended for keeping data of nodes of unknown type (most likely this type was supplied by an extension that is no longer loaded). It can't be manually instantiated or placed in a scene.

Warning: Ignore missing nodes unless you know what you are doing. Existing properties on a missing node can be freely modified in code, regardless of the type they are intended to be.

## Properties

String | original_class
String | original_scene
bool | recording_properties
bool | recording_signals

---

## Property Descriptions

String original_class 

- void set_original_class(value: String)
- String get_original_class()

The name of the class this node was supposed to be (see Object.get_class()).

---

String original_scene 

- void set_original_scene(value: String)
- String get_original_scene()

Returns the path of the scene this node was instance of originally.

---

bool recording_properties 

- void set_recording_properties(value: bool)
- bool is_recording_properties()

If true, allows new properties to be set along with existing ones. If false, only existing properties' values can be set, and new properties cannot be added.

---

bool recording_signals 

- void set_recording_signals(value: bool)
- bool is_recording_signals()

If true, allows new signals to be connected to along with existing ones. If false, only existing signals can be connected to, and new signals cannot be added.
# ModifierBoneTarget3D

Inherits: SkeletonModifier3D < Node3D < Node < Object

А node that dynamically copies the 3D transform of a bone in its parent Skeleton3D.

## Description

This node selects a bone in a Skeleton3D and attaches to it. This means that the ModifierBoneTarget3D node will dynamically copy the 3D transform of the selected bone.

The functionality is similar to BoneAttachment3D, but this node adopts the SkeletonModifier3D cycle and is intended to be used as another SkeletonModifier3D's target.

## Properties

int | bone | -1
String | bone_name | ""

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
# MultiMeshInstance2D

Inherits: Node2D < CanvasItem < Node < Object

Node that instances a MultiMesh in 2D.

## Description

MultiMeshInstance2D is a specialized node to instance a MultiMesh resource in 2D. This can be faster to render compared to displaying many Sprite2D nodes with large transparent areas, especially if the nodes take up a lot of space on screen at high viewport resolutions. This is because using a mesh designed to fit the sprites' opaque areas will reduce GPU fill rate utilization (at the cost of increased vertex processing utilization).

Usage is the same as MultiMeshInstance3D.

## Properties

MultiMesh | multimesh
Texture2D | texture

---

## Signals

texture_changed() 

Emitted when the texture is changed.

---

## Property Descriptions

MultiMesh multimesh 

- void set_multimesh(value: MultiMesh)
- MultiMesh get_multimesh()

The MultiMesh that will be drawn by the MultiMeshInstance2D.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The Texture2D that will be used if using the default CanvasItemMaterial. Can be accessed as TEXTURE in CanvasItem shader.
# MultiMeshInstance3D

Inherits: GeometryInstance3D < VisualInstance3D < Node3D < Node < Object

Node that instances a MultiMesh.

## Description

MultiMeshInstance3D is a specialized node to instance GeometryInstance3Ds based on a MultiMesh resource.

This is useful to optimize the rendering of a high number of instances of a given mesh (for example trees in a forest or grass strands).

## Tutorials

- Using MultiMeshInstance
- Optimization using MultiMeshes
- Animating thousands of fish with MultiMeshInstance

## Properties

MultiMesh | multimesh

---

## Property Descriptions

MultiMesh multimesh 

- void set_multimesh(value: MultiMesh)
- MultiMesh get_multimesh()

The MultiMesh resource that will be used and shared among all instances of the MultiMeshInstance3D.
# MultiplayerSpawner

Inherits: Node < Object

Automatically replicates spawnable nodes from the authority to other multiplayer peers.

## Description

Spawnable scenes can be configured in the editor or through code (see add_spawnable_scene()).

Also supports custom node spawns through spawn(), calling spawn_function on all peers.

Internally, MultiplayerSpawner uses MultiplayerAPI.object_configuration_add() to notify spawns passing the spawned node as the object and itself as the configuration, and MultiplayerAPI.object_configuration_remove() to notify despawns in a similar way.

## Properties

Callable | spawn_function |
int | spawn_limit | 0
NodePath | spawn_path | NodePath("")

## Methods

void | add_spawnable_scene(path: String)
void | clear_spawnable_scenes()
String | get_spawnable_scene(index: int) const
int | get_spawnable_scene_count() const
Node | spawn(data: Variant = null)

---

## Signals

despawned(node: Node) 

Emitted when a spawnable scene or custom spawn was despawned by the multiplayer authority. Only called on remote peers.

---

spawned(node: Node) 

Emitted when a spawnable scene or custom spawn was spawned by the multiplayer authority. Only called on remote peers.

---

## Property Descriptions

Callable spawn_function 

- void set_spawn_function(value: Callable)
- Callable get_spawn_function()

Method called on all peers when a custom spawn() is requested by the authority. Will receive the data parameter, and should return a Node that is not in the scene tree.

Note: The returned node should not be added to the scene with Node.add_child(). This is done automatically.

---

int spawn_limit = 0 

- void set_spawn_limit(value: int)
- int get_spawn_limit()

Maximum number of nodes allowed to be spawned by this spawner. Includes both spawnable scenes and custom spawns.

When set to 0 (the default), there is no limit.

---

NodePath spawn_path = NodePath("") 

- void set_spawn_path(value: NodePath)
- NodePath get_spawn_path()

Path to the spawn root. Spawnable scenes that are added as direct children are replicated to other peers.

---

## Method Descriptions

void add_spawnable_scene(path: String) 

Adds a scene path to spawnable scenes, making it automatically replicated from the multiplayer authority to other peers when added as children of the node pointed by spawn_path.

---

void clear_spawnable_scenes() 

Clears all spawnable scenes. Does not despawn existing instances on remote peers.

---

String get_spawnable_scene(index: int) const 

Returns the spawnable scene path by index.

---

int get_spawnable_scene_count() const 

Returns the count of spawnable scene paths.

---

Node spawn(data: Variant = null) 

Requests a custom spawn, with data passed to spawn_function on all peers. Returns the locally spawned node instance already inside the scene tree, and added as a child of the node pointed by spawn_path.

Note: Spawnable scenes are spawned automatically. spawn() is only needed for custom spawns.
# MultiplayerSynchronizer

Inherits: Node < Object

Synchronizes properties from the multiplayer authority to the remote peers.

## Description

By default, MultiplayerSynchronizer synchronizes configured properties to all peers.

Visibility can be handled directly with set_visibility_for() or as-needed with add_visibility_filter() and update_visibility().

MultiplayerSpawners will handle nodes according to visibility of synchronizers as long as the node at root_path was spawned by one.

Internally, MultiplayerSynchronizer uses MultiplayerAPI.object_configuration_add() to notify synchronization start passing the Node at root_path as the object and itself as the configuration, and uses MultiplayerAPI.object_configuration_remove() to notify synchronization end in a similar way.

Note: Synchronization is not supported for Object type properties, like Resource. Properties that are unique to each peer, like the instance IDs of Objects (see Object.get_instance_id()) or RIDs, will also not work in synchronization.

## Properties

float | delta_interval | 0.0
bool | public_visibility | true
SceneReplicationConfig | replication_config |
float | replication_interval | 0.0
NodePath | root_path | NodePath("..")
VisibilityUpdateMode | visibility_update_mode | 0

## Methods

void | add_visibility_filter(filter: Callable)
bool | get_visibility_for(peer: int) const
void | remove_visibility_filter(filter: Callable)
void | set_visibility_for(peer: int, visible: bool)
void | update_visibility(for_peer: int = 0)

---

## Signals

delta_synchronized() 

Emitted when a new delta synchronization state is received by this synchronizer after the properties have been updated.

---

synchronized() 

Emitted when a new synchronization state is received by this synchronizer after the properties have been updated.

---

visibility_changed(for_peer: int) 

Emitted when visibility of for_peer is updated. See update_visibility().

---

## Enumerations

enum VisibilityUpdateMode
VisibilityUpdateMode VISIBILITY_PROCESS_IDLE = 0

Visibility filters are updated during process frames (see Node.NOTIFICATION_INTERNAL_PROCESS).

VisibilityUpdateMode VISIBILITY_PROCESS_PHYSICS = 1

Visibility filters are updated during physics frames (see Node.NOTIFICATION_INTERNAL_PHYSICS_PROCESS).

VisibilityUpdateMode VISIBILITY_PROCESS_NONE = 2

Visibility filters are not updated automatically, and must be updated manually by calling update_visibility().

---

## Property Descriptions

float delta_interval = 0.0 

- void set_delta_interval(value: float)
- float get_delta_interval()

Time interval between delta synchronizations. Used when the replication is set to SceneReplicationConfig.REPLICATION_MODE_ON_CHANGE. If set to 0.0 (the default), delta synchronizations happen every network process frame.

---

bool public_visibility = true 

- void set_visibility_public(value: bool)
- bool is_visibility_public()

Whether synchronization should be visible to all peers by default. See set_visibility_for() and add_visibility_filter() for ways of configuring fine-grained visibility options.

---

SceneReplicationConfig replication_config 

- void set_replication_config(value: SceneReplicationConfig)
- SceneReplicationConfig get_replication_config()

Resource containing which properties to synchronize.

---

float replication_interval = 0.0 

- void set_replication_interval(value: float)
- float get_replication_interval()

Time interval between synchronizations. Used when the replication is set to SceneReplicationConfig.REPLICATION_MODE_ALWAYS. If set to 0.0 (the default), synchronizations happen every network process frame.

---

NodePath root_path = NodePath("..") 

- void set_root_path(value: NodePath)
- NodePath get_root_path()

Node path that replicated properties are relative to.

If root_path was spawned by a MultiplayerSpawner, the node will be also be spawned and despawned based on this synchronizer visibility options.

---

VisibilityUpdateMode visibility_update_mode = 0 

- void set_visibility_update_mode(value: VisibilityUpdateMode)
- VisibilityUpdateMode get_visibility_update_mode()

Specifies when visibility filters are updated.

---

## Method Descriptions

void add_visibility_filter(filter: Callable) 

Adds a peer visibility filter for this synchronizer.

filter should take a peer ID int and return a bool.

---

bool get_visibility_for(peer: int) const 

Queries the current visibility for peer peer.

---

void remove_visibility_filter(filter: Callable) 

Removes a peer visibility filter from this synchronizer.

---

void set_visibility_for(peer: int, visible: bool) 

Sets the visibility of peer to visible. If peer is 0, the value of public_visibility will be updated instead.

---

void update_visibility(for_peer: int = 0) 

Updates the visibility of for_peer according to visibility filters. If for_peer is 0 (the default), all peers' visibilties are updated.
# NavigationAgent2D

Experimental: This class may be changed or removed in future versions.

Inherits: Node < Object

A 2D agent used to pathfind to a position while avoiding obstacles.

## Description

A 2D agent used to pathfind to a position while avoiding static and dynamic obstacles. The calculation can be used by the parent node to dynamically move it along the path. Requires navigation data to work correctly.

Dynamic obstacles are avoided using RVO collision avoidance. Avoidance is computed before physics, so the pathfinding information can be used safely in the physics step.

Note: After setting the target_position property, the get_next_path_position() method must be used once every physics frame to update the internal path logic of the navigation agent. The vector position it returns should be used as the next movement position for the agent's parent node.

Note: Several methods of this class, such as get_next_path_position(), can trigger a new path calculation. Calling these in your callback to an agent's signal, such as waypoint_reached, can cause infinite recursion. It is recommended to call these methods in the physics step or, alternatively, delay their call until the end of the frame (see Object.call_deferred() or Object.CONNECT_DEFERRED).

## Tutorials

- Using NavigationAgents

## Properties

bool | avoidance_enabled | false
int | avoidance_layers | 1
int | avoidance_mask | 1
float | avoidance_priority | 1.0
bool | debug_enabled | false
Color | debug_path_custom_color | Color(1, 1, 1, 1)
float | debug_path_custom_line_width | -1.0
float | debug_path_custom_point_size | 4.0
bool | debug_use_custom | false
int | max_neighbors | 10
float | max_speed | 100.0
int | navigation_layers | 1
float | neighbor_distance | 500.0
float | path_desired_distance | 20.0
float | path_max_distance | 100.0
BitField[PathMetadataFlags] | path_metadata_flags | 7
PathPostProcessing | path_postprocessing | 0
float | path_return_max_length | 0.0
float | path_return_max_radius | 0.0
float | path_search_max_distance | 0.0
int | path_search_max_polygons | 4096
PathfindingAlgorithm | pathfinding_algorithm | 0
float | radius | 10.0
float | simplify_epsilon | 0.0
bool | simplify_path | false
float | target_desired_distance | 10.0
Vector2 | target_position | Vector2(0, 0)
float | time_horizon_agents | 1.0
float | time_horizon_obstacles | 0.0
Vector2 | velocity | Vector2(0, 0)

## Methods

float | distance_to_target() const
bool | get_avoidance_layer_value(layer_number: int) const
bool | get_avoidance_mask_value(mask_number: int) const
PackedVector2Array | get_current_navigation_path() const
int | get_current_navigation_path_index() const
NavigationPathQueryResult2D | get_current_navigation_result() const
Vector2 | get_final_position()
bool | get_navigation_layer_value(layer_number: int) const
RID | get_navigation_map() const
Vector2 | get_next_path_position()
float | get_path_length() const
RID | get_rid() const
bool | is_navigation_finished()
bool | is_target_reachable()
bool | is_target_reached() const
void | set_avoidance_layer_value(layer_number: int, value: bool)
void | set_avoidance_mask_value(mask_number: int, value: bool)
void | set_navigation_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)
void | set_velocity_forced(velocity: Vector2)

---

## Signals

link_reached(details: Dictionary) 

Signals that the agent reached a navigation link. Emitted when the agent moves within path_desired_distance of the next position of the path when that position is a navigation link.

The details dictionary may contain the following keys depending on the value of path_metadata_flags:

- position: The start position of the link that was reached.
- type: Always NavigationPathQueryResult2D.PATH_SEGMENT_TYPE_LINK.
- rid: The RID of the link.
- owner: The object which manages the link (usually NavigationLink2D).
- link_entry_position: If owner is available and the owner is a NavigationLink2D, it will contain the global position of the link's point the agent is entering.
- link_exit_position: If owner is available and the owner is a NavigationLink2D, it will contain the global position of the link's point which the agent is exiting.

---

navigation_finished() 

Signals that the agent's navigation has finished. If the target is reachable, navigation ends when the target is reached. If the target is unreachable, navigation ends when the last waypoint of the path is reached. This signal is emitted only once per loaded path.

This signal will be emitted just after target_reached when the target is reachable.

---

path_changed() 

Emitted when the agent had to update the loaded path:

- because path was previously empty.
- because navigation map has changed.
- because agent pushed further away from the current path segment than the path_max_distance.

---

target_reached() 

Signals that the agent reached the target, i.e. the agent moved within target_desired_distance of the target_position. This signal is emitted only once per loaded path.

This signal will be emitted just before navigation_finished when the target is reachable.

It may not always be possible to reach the target but it should always be possible to reach the final position. See get_final_position().

---

velocity_computed(safe_velocity: Vector2) 

Notifies when the collision avoidance velocity is calculated. Emitted every update as long as avoidance_enabled is true and the agent has a navigation map.

---

waypoint_reached(details: Dictionary) 

Signals that the agent reached a waypoint. Emitted when the agent moves within path_desired_distance of the next position of the path.

The details dictionary may contain the following keys depending on the value of path_metadata_flags:

- position: The position of the waypoint that was reached.
- type: The type of navigation primitive (region or link) that contains this waypoint.
- rid: The RID of the containing navigation primitive (region or link).
- owner: The object which manages the containing navigation primitive (region or link).

---

## Property Descriptions

bool avoidance_enabled = false 

- void set_avoidance_enabled(value: bool)
- bool get_avoidance_enabled()

If true the agent is registered for an RVO avoidance callback on the NavigationServer2D. When velocity is used and the processing is completed a safe_velocity Vector2 is received with a signal connection to velocity_computed. Avoidance processing with many registered agents has a significant performance cost and should only be enabled on agents that currently require it.

---

int avoidance_layers = 1 

- void set_avoidance_layers(value: int)
- int get_avoidance_layers()

A bitfield determining the avoidance layers for this NavigationAgent. Other agents with a matching bit on the avoidance_mask will avoid this agent.

---

int avoidance_mask = 1 

- void set_avoidance_mask(value: int)
- int get_avoidance_mask()

A bitfield determining what other avoidance agents and obstacles this NavigationAgent will avoid when a bit matches at least one of their avoidance_layers.

---

float avoidance_priority = 1.0 

- void set_avoidance_priority(value: float)
- float get_avoidance_priority()

The agent does not adjust the velocity for other agents that would match the avoidance_mask but have a lower avoidance_priority. This in turn makes the other agents with lower priority adjust their velocities even more to avoid collision with this agent.

---

bool debug_enabled = false 

- void set_debug_enabled(value: bool)
- bool get_debug_enabled()

If true shows debug visuals for this agent.

---

Color debug_path_custom_color = Color(1, 1, 1, 1) 

- void set_debug_path_custom_color(value: Color)
- Color get_debug_path_custom_color()

If debug_use_custom is true uses this color for this agent instead of global color.

---

float debug_path_custom_line_width = -1.0 

- void set_debug_path_custom_line_width(value: float)
- float get_debug_path_custom_line_width()

If debug_use_custom is true uses this line width for rendering paths for this agent instead of global line width.

---

float debug_path_custom_point_size = 4.0 

- void set_debug_path_custom_point_size(value: float)
- float get_debug_path_custom_point_size()

If debug_use_custom is true uses this rasterized point size for rendering path points for this agent instead of global point size.

---

bool debug_use_custom = false 

- void set_debug_use_custom(value: bool)
- bool get_debug_use_custom()

If true uses the defined debug_path_custom_color for this agent instead of global color.

---

int max_neighbors = 10 

- void set_max_neighbors(value: int)
- int get_max_neighbors()

The maximum number of neighbors for the agent to consider.

---

float max_speed = 100.0 

- void set_max_speed(value: float)
- float get_max_speed()

The maximum speed that an agent can move.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

A bitfield determining which navigation layers of navigation regions this agent will use to calculate a path. Changing it during runtime will clear the current navigation path and generate a new one, according to the new navigation layers.

---

float neighbor_distance = 500.0 

- void set_neighbor_distance(value: float)
- float get_neighbor_distance()

The distance to search for other agents.

---

float path_desired_distance = 20.0 

- void set_path_desired_distance(value: float)
- float get_path_desired_distance()

The distance threshold before a path point is considered to be reached. This allows agents to not have to hit a path point on the path exactly, but only to reach its general area. If this value is set too high, the NavigationAgent will skip points on the path, which can lead to it leaving the navigation mesh. If this value is set too low, the NavigationAgent will be stuck in a repath loop because it will constantly overshoot the distance to the next point on each physics frame update.

---

float path_max_distance = 100.0 

- void set_path_max_distance(value: float)
- float get_path_max_distance()

The maximum distance the agent is allowed away from the ideal path to the final position. This can happen due to trying to avoid collisions. When the maximum distance is exceeded, it recalculates the ideal path.

---

BitField[PathMetadataFlags] path_metadata_flags = 7 

- void set_path_metadata_flags(value: BitField[PathMetadataFlags])
- BitField[PathMetadataFlags] get_path_metadata_flags()

Additional information to return with the navigation path.

---

PathPostProcessing path_postprocessing = 0 

- void set_path_postprocessing(value: PathPostProcessing)
- PathPostProcessing get_path_postprocessing()

The path postprocessing applied to the raw path corridor found by the pathfinding_algorithm.

---

float path_return_max_length = 0.0 

- void set_path_return_max_length(value: float)
- float get_path_return_max_length()

The maximum allowed length of the returned path in world units. A path will be clipped when going over this length.

---

float path_return_max_radius = 0.0 

- void set_path_return_max_radius(value: float)
- float get_path_return_max_radius()

The maximum allowed radius in world units that the returned path can be from the path start. The path will be clipped when going over this radius. Compared to path_return_max_length, this allows the agent to go that much further, if they need to walk around a corner.

Note: This will perform a sphere clip considering only the actual navigation mesh path points with the first path position being the sphere's center.

---

float path_search_max_distance = 0.0 

- void set_path_search_max_distance(value: float)
- float get_path_search_max_distance()

The maximum distance a searched polygon can be away from the start polygon before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

int path_search_max_polygons = 4096 

- void set_path_search_max_polygons(value: int)
- int get_path_search_max_polygons()

The maximum number of polygons that are searched before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

PathfindingAlgorithm pathfinding_algorithm = 0 

- void set_pathfinding_algorithm(value: PathfindingAlgorithm)
- PathfindingAlgorithm get_pathfinding_algorithm()

The pathfinding algorithm used in the path query.

---

float radius = 10.0 

- void set_radius(value: float)
- float get_radius()

The radius of the avoidance agent. This is the "body" of the avoidance agent and not the avoidance maneuver starting radius (which is controlled by neighbor_distance).

Does not affect normal pathfinding. To change an actor's pathfinding radius bake NavigationPolygon resources with a different NavigationPolygon.agent_radius property and use different navigation maps for each actor size.

---

float simplify_epsilon = 0.0 

- void set_simplify_epsilon(value: float)
- float get_simplify_epsilon()

The path simplification amount in worlds units.

---

bool simplify_path = false 

- void set_simplify_path(value: bool)
- bool get_simplify_path()

If true a simplified version of the path will be returned with less critical path points removed. The simplification amount is controlled by simplify_epsilon. The simplification uses a variant of Ramer-Douglas-Peucker algorithm for curve point decimation.

Path simplification can be helpful to mitigate various path following issues that can arise with certain agent types and script behaviors. E.g. "steering" agents or avoidance in "open fields".

---

float target_desired_distance = 10.0 

- void set_target_desired_distance(value: float)
- float get_target_desired_distance()

The distance threshold before the target is considered to be reached. On reaching the target, target_reached is emitted and navigation ends (see is_navigation_finished() and navigation_finished).

You can make navigation end early by setting this property to a value greater than path_desired_distance (navigation will end before reaching the last waypoint).

You can also make navigation end closer to the target than each individual path position by setting this property to a value lower than path_desired_distance (navigation won't immediately end when reaching the last waypoint). However, if the value set is too low, the agent will be stuck in a repath loop because it will constantly overshoot the distance to the target on each physics frame update.

---

Vector2 target_position = Vector2(0, 0) 

- void set_target_position(value: Vector2)
- Vector2 get_target_position()

If set, a new navigation path from the current agent position to the target_position is requested from the NavigationServer.

---

float time_horizon_agents = 1.0 

- void set_time_horizon_agents(value: float)
- float get_time_horizon_agents()

The minimal amount of time for which this agent's velocities, that are computed with the collision avoidance algorithm, are safe with respect to other agents. The larger the number, the sooner the agent will respond to other agents, but less freedom in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

float time_horizon_obstacles = 0.0 

- void set_time_horizon_obstacles(value: float)
- float get_time_horizon_obstacles()

The minimal amount of time for which this agent's velocities, that are computed with the collision avoidance algorithm, are safe with respect to static avoidance obstacles. The larger the number, the sooner the agent will respond to static avoidance obstacles, but less freedom in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

Vector2 velocity = Vector2(0, 0) 

- void set_velocity(value: Vector2)
- Vector2 get_velocity()

Sets the new wanted velocity for the agent. The avoidance simulation will try to fulfill this velocity if possible but will modify it to avoid collision with other agents and obstacles. When an agent is teleported to a new position, use set_velocity_forced() as well to reset the internal simulation velocity.

---

## Method Descriptions

float distance_to_target() const 

Returns the distance to the target position, using the agent's global position. The user must set target_position in order for this to be accurate.

---

bool get_avoidance_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the avoidance_layers bitmask is enabled, given a layer_number between 1 and 32.

---

bool get_avoidance_mask_value(mask_number: int) const 

Returns whether or not the specified mask of the avoidance_mask bitmask is enabled, given a mask_number between 1 and 32.

---

PackedVector2Array get_current_navigation_path() const 

Returns this agent's current path from start to finish in global coordinates. The path only updates when the target position is changed or the agent requires a repath. The path array is not intended to be used in direct path movement as the agent has its own internal path logic that would get corrupted by changing the path array manually. Use the intended get_next_path_position() once every physics frame to receive the next path point for the agents movement as this function also updates the internal path logic.

---

int get_current_navigation_path_index() const 

Returns which index the agent is currently on in the navigation path's PackedVector2Array.

---

NavigationPathQueryResult2D get_current_navigation_result() const 

Returns the path query result for the path the agent is currently following.

---

Vector2 get_final_position() 

Returns the reachable final position of the current navigation path in global coordinates. This position can change if the agent needs to update the navigation path which makes the agent emit the path_changed signal.

---

bool get_navigation_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the navigation_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the RID of the navigation map for this NavigationAgent node. This function returns always the map set on the NavigationAgent node and not the map of the abstract agent on the NavigationServer. If the agent map is changed directly with the NavigationServer API the NavigationAgent node will not be aware of the map change. Use set_navigation_map() to change the navigation map for the NavigationAgent and also update the agent on the NavigationServer.

---

Vector2 get_next_path_position() 

Returns the next position in global coordinates that can be moved to, making sure that there are no static objects in the way. If the agent does not have a navigation path, it will return the position of the agent's parent. The use of this function once every physics frame is required to update the internal path logic of the NavigationAgent.

---

float get_path_length() const 

Returns the length of the currently calculated path. The returned value is 0.0, if the path is still calculating or no calculation has been requested yet.

---

RID get_rid() const 

Returns the RID of this agent on the NavigationServer2D.

---

bool is_navigation_finished() 

Returns true if the agent's navigation has finished. If the target is reachable, navigation ends when the target is reached. If the target is unreachable, navigation ends when the last waypoint of the path is reached.

Note: While true prefer to stop calling update functions like get_next_path_position(). This avoids jittering the standing agent due to calling repeated path updates.

---

bool is_target_reachable() 

Returns true if get_final_position() is within target_desired_distance of the target_position.

---

bool is_target_reached() const 

Returns true if the agent reached the target, i.e. the agent moved within target_desired_distance of the target_position. It may not always be possible to reach the target but it should always be possible to reach the final position. See get_final_position().

---

void set_avoidance_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the avoidance_layers bitmask, given a layer_number between 1 and 32.

---

void set_avoidance_mask_value(mask_number: int, value: bool) 

Based on value, enables or disables the specified mask in the avoidance_mask bitmask, given a mask_number between 1 and 32.

---

void set_navigation_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the navigation_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this NavigationAgent node should use and also updates the agent on the NavigationServer.

---

void set_velocity_forced(velocity: Vector2) 

Replaces the internal velocity in the collision avoidance simulation with velocity. When an agent is teleported to a new position this function should be used in the same frame. If called frequently this function can get agents stuck.
# NavigationAgent3D

Experimental: This class may be changed or removed in future versions.

Inherits: Node < Object

A 3D agent used to pathfind to a position while avoiding obstacles.

## Description

A 3D agent used to pathfind to a position while avoiding static and dynamic obstacles. The calculation can be used by the parent node to dynamically move it along the path. Requires navigation data to work correctly.

Dynamic obstacles are avoided using RVO collision avoidance. Avoidance is computed before physics, so the pathfinding information can be used safely in the physics step.

Note: After setting the target_position property, the get_next_path_position() method must be used once every physics frame to update the internal path logic of the navigation agent. The vector position it returns should be used as the next movement position for the agent's parent node.

Note: Several methods of this class, such as get_next_path_position(), can trigger a new path calculation. Calling these in your callback to an agent's signal, such as waypoint_reached, can cause infinite recursion. It is recommended to call these methods in the physics step or, alternatively, delay their call until the end of the frame (see Object.call_deferred() or Object.CONNECT_DEFERRED).

## Tutorials

- Using NavigationAgents

## Properties

bool | avoidance_enabled | false
int | avoidance_layers | 1
int | avoidance_mask | 1
float | avoidance_priority | 1.0
bool | debug_enabled | false
Color | debug_path_custom_color | Color(1, 1, 1, 1)
float | debug_path_custom_point_size | 4.0
bool | debug_use_custom | false
float | height | 1.0
bool | keep_y_velocity | true
int | max_neighbors | 10
float | max_speed | 10.0
int | navigation_layers | 1
float | neighbor_distance | 50.0
float | path_desired_distance | 1.0
float | path_height_offset | 0.0
float | path_max_distance | 5.0
BitField[PathMetadataFlags] | path_metadata_flags | 7
PathPostProcessing | path_postprocessing | 0
float | path_return_max_length | 0.0
float | path_return_max_radius | 0.0
float | path_search_max_distance | 0.0
int | path_search_max_polygons | 4096
PathfindingAlgorithm | pathfinding_algorithm | 0
float | radius | 0.5
float | simplify_epsilon | 0.0
bool | simplify_path | false
float | target_desired_distance | 1.0
Vector3 | target_position | Vector3(0, 0, 0)
float | time_horizon_agents | 1.0
float | time_horizon_obstacles | 0.0
bool | use_3d_avoidance | false
Vector3 | velocity | Vector3(0, 0, 0)

## Methods

float | distance_to_target() const
bool | get_avoidance_layer_value(layer_number: int) const
bool | get_avoidance_mask_value(mask_number: int) const
PackedVector3Array | get_current_navigation_path() const
int | get_current_navigation_path_index() const
NavigationPathQueryResult3D | get_current_navigation_result() const
Vector3 | get_final_position()
bool | get_navigation_layer_value(layer_number: int) const
RID | get_navigation_map() const
Vector3 | get_next_path_position()
float | get_path_length() const
RID | get_rid() const
bool | is_navigation_finished()
bool | is_target_reachable()
bool | is_target_reached() const
void | set_avoidance_layer_value(layer_number: int, value: bool)
void | set_avoidance_mask_value(mask_number: int, value: bool)
void | set_navigation_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)
void | set_velocity_forced(velocity: Vector3)

---

## Signals

link_reached(details: Dictionary) 

Signals that the agent reached a navigation link. Emitted when the agent moves within path_desired_distance of the next position of the path when that position is a navigation link.

The details dictionary may contain the following keys depending on the value of path_metadata_flags:

- position: The start position of the link that was reached.
- type: Always NavigationPathQueryResult3D.PATH_SEGMENT_TYPE_LINK.
- rid: The RID of the link.
- owner: The object which manages the link (usually NavigationLink3D).
- link_entry_position: If owner is available and the owner is a NavigationLink3D, it will contain the global position of the link's point the agent is entering.
- link_exit_position: If owner is available and the owner is a NavigationLink3D, it will contain the global position of the link's point which the agent is exiting.

---

navigation_finished() 

Signals that the agent's navigation has finished. If the target is reachable, navigation ends when the target is reached. If the target is unreachable, navigation ends when the last waypoint of the path is reached. This signal is emitted only once per loaded path.

This signal will be emitted just after target_reached when the target is reachable.

---

path_changed() 

Emitted when the agent had to update the loaded path:

- because path was previously empty.
- because navigation map has changed.
- because agent pushed further away from the current path segment than the path_max_distance.

---

target_reached() 

Signals that the agent reached the target, i.e. the agent moved within target_desired_distance of the target_position. This signal is emitted only once per loaded path.

This signal will be emitted just before navigation_finished when the target is reachable.

It may not always be possible to reach the target but it should always be possible to reach the final position. See get_final_position().

---

velocity_computed(safe_velocity: Vector3) 

Notifies when the collision avoidance velocity is calculated. Emitted every update as long as avoidance_enabled is true and the agent has a navigation map.

---

waypoint_reached(details: Dictionary) 

Signals that the agent reached a waypoint. Emitted when the agent moves within path_desired_distance of the next position of the path.

The details dictionary may contain the following keys depending on the value of path_metadata_flags:

- position: The position of the waypoint that was reached.
- type: The type of navigation primitive (region or link) that contains this waypoint.
- rid: The RID of the containing navigation primitive (region or link).
- owner: The object which manages the containing navigation primitive (region or link).

---

## Property Descriptions

bool avoidance_enabled = false 

- void set_avoidance_enabled(value: bool)
- bool get_avoidance_enabled()

If true the agent is registered for an RVO avoidance callback on the NavigationServer3D. When velocity is set and the processing is completed a safe_velocity Vector3 is received with a signal connection to velocity_computed. Avoidance processing with many registered agents has a significant performance cost and should only be enabled on agents that currently require it.

---

int avoidance_layers = 1 

- void set_avoidance_layers(value: int)
- int get_avoidance_layers()

A bitfield determining the avoidance layers for this NavigationAgent. Other agents with a matching bit on the avoidance_mask will avoid this agent.

---

int avoidance_mask = 1 

- void set_avoidance_mask(value: int)
- int get_avoidance_mask()

A bitfield determining what other avoidance agents and obstacles this NavigationAgent will avoid when a bit matches at least one of their avoidance_layers.

---

float avoidance_priority = 1.0 

- void set_avoidance_priority(value: float)
- float get_avoidance_priority()

The agent does not adjust the velocity for other agents that would match the avoidance_mask but have a lower avoidance_priority. This in turn makes the other agents with lower priority adjust their velocities even more to avoid collision with this agent.

---

bool debug_enabled = false 

- void set_debug_enabled(value: bool)
- bool get_debug_enabled()

If true shows debug visuals for this agent.

---

Color debug_path_custom_color = Color(1, 1, 1, 1) 

- void set_debug_path_custom_color(value: Color)
- Color get_debug_path_custom_color()

If debug_use_custom is true uses this color for this agent instead of global color.

---

float debug_path_custom_point_size = 4.0 

- void set_debug_path_custom_point_size(value: float)
- float get_debug_path_custom_point_size()

If debug_use_custom is true uses this rasterized point size for rendering path points for this agent instead of global point size.

---

bool debug_use_custom = false 

- void set_debug_use_custom(value: bool)
- bool get_debug_use_custom()

If true uses the defined debug_path_custom_color for this agent instead of global color.

---

float height = 1.0 

- void set_height(value: float)
- float get_height()

The height of the avoidance agent. Agents will ignore other agents or obstacles that are above or below their current position + height in 2D avoidance. Does nothing in 3D avoidance which uses radius spheres alone.

---

bool keep_y_velocity = true 

- void set_keep_y_velocity(value: bool)
- bool get_keep_y_velocity()

If true, and the agent uses 2D avoidance, it will remember the set y-axis velocity and reapply it after the avoidance step. While 2D avoidance has no y-axis and simulates on a flat plane this setting can help to soften the most obvious clipping on uneven 3D geometry.

---

int max_neighbors = 10 

- void set_max_neighbors(value: int)
- int get_max_neighbors()

The maximum number of neighbors for the agent to consider.

---

float max_speed = 10.0 

- void set_max_speed(value: float)
- float get_max_speed()

The maximum speed that an agent can move.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

A bitfield determining which navigation layers of navigation regions this agent will use to calculate a path. Changing it during runtime will clear the current navigation path and generate a new one, according to the new navigation layers.

---

float neighbor_distance = 50.0 

- void set_neighbor_distance(value: float)
- float get_neighbor_distance()

The distance to search for other agents.

---

float path_desired_distance = 1.0 

- void set_path_desired_distance(value: float)
- float get_path_desired_distance()

The distance threshold before a path point is considered to be reached. This allows agents to not have to hit a path point on the path exactly, but only to reach its general area. If this value is set too high, the NavigationAgent will skip points on the path, which can lead to it leaving the navigation mesh. If this value is set too low, the NavigationAgent will be stuck in a repath loop because it will constantly overshoot the distance to the next point on each physics frame update.

---

float path_height_offset = 0.0 

- void set_path_height_offset(value: float)
- float get_path_height_offset()

The height offset is subtracted from the y-axis value of any vector path position for this NavigationAgent. The NavigationAgent height offset does not change or influence the navigation mesh or pathfinding query result. Additional navigation maps that use regions with navigation meshes that the developer baked with appropriate agent radius or height values are required to support different-sized agents.

---

float path_max_distance = 5.0 

- void set_path_max_distance(value: float)
- float get_path_max_distance()

The maximum distance the agent is allowed away from the ideal path to the final position. This can happen due to trying to avoid collisions. When the maximum distance is exceeded, it recalculates the ideal path.

---

BitField[PathMetadataFlags] path_metadata_flags = 7 

- void set_path_metadata_flags(value: BitField[PathMetadataFlags])
- BitField[PathMetadataFlags] get_path_metadata_flags()

Additional information to return with the navigation path.

---

PathPostProcessing path_postprocessing = 0 

- void set_path_postprocessing(value: PathPostProcessing)
- PathPostProcessing get_path_postprocessing()

The path postprocessing applied to the raw path corridor found by the pathfinding_algorithm.

---

float path_return_max_length = 0.0 

- void set_path_return_max_length(value: float)
- float get_path_return_max_length()

The maximum allowed length of the returned path in world units. A path will be clipped when going over this length.

---

float path_return_max_radius = 0.0 

- void set_path_return_max_radius(value: float)
- float get_path_return_max_radius()

The maximum allowed radius in world units that the returned path can be from the path start. The path will be clipped when going over this radius. Compared to path_return_max_length, this allows the agent to go that much further, if they need to walk around a corner.

Note: This will perform a sphere clip considering only the actual navigation mesh path points with the first path position being the sphere's center.

---

float path_search_max_distance = 0.0 

- void set_path_search_max_distance(value: float)
- float get_path_search_max_distance()

The maximum distance a searched polygon can be away from the start polygon before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

int path_search_max_polygons = 4096 

- void set_path_search_max_polygons(value: int)
- int get_path_search_max_polygons()

The maximum number of polygons that are searched before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

PathfindingAlgorithm pathfinding_algorithm = 0 

- void set_pathfinding_algorithm(value: PathfindingAlgorithm)
- PathfindingAlgorithm get_pathfinding_algorithm()

The pathfinding algorithm used in the path query.

---

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

The radius of the avoidance agent. This is the "body" of the avoidance agent and not the avoidance maneuver starting radius (which is controlled by neighbor_distance).

Does not affect normal pathfinding. To change an actor's pathfinding radius bake NavigationMesh resources with a different NavigationMesh.agent_radius property and use different navigation maps for each actor size.

---

float simplify_epsilon = 0.0 

- void set_simplify_epsilon(value: float)
- float get_simplify_epsilon()

The path simplification amount in worlds units.

---

bool simplify_path = false 

- void set_simplify_path(value: bool)
- bool get_simplify_path()

If true a simplified version of the path will be returned with less critical path points removed. The simplification amount is controlled by simplify_epsilon. The simplification uses a variant of Ramer-Douglas-Peucker algorithm for curve point decimation.

Path simplification can be helpful to mitigate various path following issues that can arise with certain agent types and script behaviors. E.g. "steering" agents or avoidance in "open fields".

---

float target_desired_distance = 1.0 

- void set_target_desired_distance(value: float)
- float get_target_desired_distance()

The distance threshold before the target is considered to be reached. On reaching the target, target_reached is emitted and navigation ends (see is_navigation_finished() and navigation_finished).

You can make navigation end early by setting this property to a value greater than path_desired_distance (navigation will end before reaching the last waypoint).

You can also make navigation end closer to the target than each individual path position by setting this property to a value lower than path_desired_distance (navigation won't immediately end when reaching the last waypoint). However, if the value set is too low, the agent will be stuck in a repath loop because it will constantly overshoot the distance to the target on each physics frame update.

---

Vector3 target_position = Vector3(0, 0, 0) 

- void set_target_position(value: Vector3)
- Vector3 get_target_position()

If set, a new navigation path from the current agent position to the target_position is requested from the NavigationServer.

---

float time_horizon_agents = 1.0 

- void set_time_horizon_agents(value: float)
- float get_time_horizon_agents()

The minimal amount of time for which this agent's velocities, that are computed with the collision avoidance algorithm, are safe with respect to other agents. The larger the number, the sooner the agent will respond to other agents, but less freedom in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

float time_horizon_obstacles = 0.0 

- void set_time_horizon_obstacles(value: float)
- float get_time_horizon_obstacles()

The minimal amount of time for which this agent's velocities, that are computed with the collision avoidance algorithm, are safe with respect to static avoidance obstacles. The larger the number, the sooner the agent will respond to static avoidance obstacles, but less freedom in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

bool use_3d_avoidance = false 

- void set_use_3d_avoidance(value: bool)
- bool get_use_3d_avoidance()

If true, the agent calculates avoidance velocities in 3D omnidirectionally, e.g. for games that take place in air, underwater or space. Agents using 3D avoidance only avoid other agents using 3D avoidance, and react to radius-based avoidance obstacles. They ignore any vertex-based obstacles.

If false, the agent calculates avoidance velocities in 2D along the x and z-axes, ignoring the y-axis. Agents using 2D avoidance only avoid other agents using 2D avoidance, and react to radius-based avoidance obstacles or vertex-based avoidance obstacles. Other agents using 2D avoidance that are below or above their current position including height are ignored.

---

Vector3 velocity = Vector3(0, 0, 0) 

- void set_velocity(value: Vector3)
- Vector3 get_velocity()

Sets the new wanted velocity for the agent. The avoidance simulation will try to fulfill this velocity if possible but will modify it to avoid collision with other agents and obstacles. When an agent is teleported to a new position, use set_velocity_forced() as well to reset the internal simulation velocity.

---

## Method Descriptions

float distance_to_target() const 

Returns the distance to the target position, using the agent's global position. The user must set target_position in order for this to be accurate.

---

bool get_avoidance_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the avoidance_layers bitmask is enabled, given a layer_number between 1 and 32.

---

bool get_avoidance_mask_value(mask_number: int) const 

Returns whether or not the specified mask of the avoidance_mask bitmask is enabled, given a mask_number between 1 and 32.

---

PackedVector3Array get_current_navigation_path() const 

Returns this agent's current path from start to finish in global coordinates. The path only updates when the target position is changed or the agent requires a repath. The path array is not intended to be used in direct path movement as the agent has its own internal path logic that would get corrupted by changing the path array manually. Use the intended get_next_path_position() once every physics frame to receive the next path point for the agents movement as this function also updates the internal path logic.

---

int get_current_navigation_path_index() const 

Returns which index the agent is currently on in the navigation path's PackedVector3Array.

---

NavigationPathQueryResult3D get_current_navigation_result() const 

Returns the path query result for the path the agent is currently following.

---

Vector3 get_final_position() 

Returns the reachable final position of the current navigation path in global coordinates. This position can change if the agent needs to update the navigation path which makes the agent emit the path_changed signal.

---

bool get_navigation_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the navigation_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the RID of the navigation map for this NavigationAgent node. This function returns always the map set on the NavigationAgent node and not the map of the abstract agent on the NavigationServer. If the agent map is changed directly with the NavigationServer API the NavigationAgent node will not be aware of the map change. Use set_navigation_map() to change the navigation map for the NavigationAgent and also update the agent on the NavigationServer.

---

Vector3 get_next_path_position() 

Returns the next position in global coordinates that can be moved to, making sure that there are no static objects in the way. If the agent does not have a navigation path, it will return the position of the agent's parent. The use of this function once every physics frame is required to update the internal path logic of the NavigationAgent.

---

float get_path_length() const 

Returns the length of the currently calculated path. The returned value is 0.0, if the path is still calculating or no calculation has been requested yet.

---

RID get_rid() const 

Returns the RID of this agent on the NavigationServer3D.

---

bool is_navigation_finished() 

Returns true if the agent's navigation has finished. If the target is reachable, navigation ends when the target is reached. If the target is unreachable, navigation ends when the last waypoint of the path is reached.

Note: While true prefer to stop calling update functions like get_next_path_position(). This avoids jittering the standing agent due to calling repeated path updates.

---

bool is_target_reachable() 

Returns true if get_final_position() is within target_desired_distance of the target_position.

---

bool is_target_reached() const 

Returns true if the agent reached the target, i.e. the agent moved within target_desired_distance of the target_position. It may not always be possible to reach the target but it should always be possible to reach the final position. See get_final_position().

---

void set_avoidance_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the avoidance_layers bitmask, given a layer_number between 1 and 32.

---

void set_avoidance_mask_value(mask_number: int, value: bool) 

Based on value, enables or disables the specified mask in the avoidance_mask bitmask, given a mask_number between 1 and 32.

---

void set_navigation_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the navigation_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this NavigationAgent node should use and also updates the agent on the NavigationServer.

---

void set_velocity_forced(velocity: Vector3) 

Replaces the internal velocity in the collision avoidance simulation with velocity. When an agent is teleported to a new position this function should be used in the same frame. If called frequently this function can get agents stuck.
# NavigationLink2D

Experimental: This class may be changed or removed in future versions.

Inherits: Node2D < CanvasItem < Node < Object

A link between two positions on NavigationRegion2Ds that agents can be routed through.

## Description

A link between two positions on NavigationRegion2Ds that agents can be routed through. These positions can be on the same NavigationRegion2D or on two different ones. Links are useful to express navigation methods other than traveling along the surface of the navigation polygon, such as ziplines, teleporters, or gaps that can be jumped across.

## Tutorials

- Using NavigationLinks

## Properties

bool | bidirectional | true
bool | enabled | true
Vector2 | end_position | Vector2(0, 0)
float | enter_cost | 0.0
int | navigation_layers | 1
Vector2 | start_position | Vector2(0, 0)
float | travel_cost | 1.0

## Methods

Vector2 | get_global_end_position() const
Vector2 | get_global_start_position() const
bool | get_navigation_layer_value(layer_number: int) const
RID | get_navigation_map() const
RID | get_rid() const
void | set_global_end_position(position: Vector2)
void | set_global_start_position(position: Vector2)
void | set_navigation_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)

---

## Property Descriptions

bool bidirectional = true 

- void set_bidirectional(value: bool)
- bool is_bidirectional()

Whether this link can be traveled in both directions or only from start_position to end_position.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

Whether this link is currently active. If false, NavigationServer2D.map_get_path() will ignore this link.

---

Vector2 end_position = Vector2(0, 0) 

- void set_end_position(value: Vector2)
- Vector2 get_end_position()

Ending position of the link.

This position will search out the nearest polygon in the navigation mesh to attach to.

The distance the link will search is controlled by NavigationServer2D.map_set_link_connection_radius().

---

float enter_cost = 0.0 

- void set_enter_cost(value: float)
- float get_enter_cost()

When pathfinding enters this link from another regions navigation mesh the enter_cost value is added to the path distance for determining the shortest path.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

A bitfield determining all navigation layers the link belongs to. These navigation layers will be checked when requesting a path with NavigationServer2D.map_get_path().

---

Vector2 start_position = Vector2(0, 0) 

- void set_start_position(value: Vector2)
- Vector2 get_start_position()

Starting position of the link.

This position will search out the nearest polygon in the navigation mesh to attach to.

The distance the link will search is controlled by NavigationServer2D.map_set_link_connection_radius().

---

float travel_cost = 1.0 

- void set_travel_cost(value: float)
- float get_travel_cost()

When pathfinding moves along the link the traveled distance is multiplied with travel_cost for determining the shortest path.

---

## Method Descriptions

Vector2 get_global_end_position() const 

Returns the end_position that is relative to the link as a global position.

---

Vector2 get_global_start_position() const 

Returns the start_position that is relative to the link as a global position.

---

bool get_navigation_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the navigation_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the current navigation map RID used by this link.

---

RID get_rid() const 

Returns the RID of this link on the NavigationServer2D.

---

void set_global_end_position(position: Vector2) 

Sets the end_position that is relative to the link from a global position.

---

void set_global_start_position(position: Vector2) 

Sets the start_position that is relative to the link from a global position.

---

void set_navigation_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the navigation_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this link should use. By default the link will automatically join the World2D default navigation map so this function is only required to override the default map.
# NavigationLink3D

Experimental: This class may be changed or removed in future versions.

Inherits: Node3D < Node < Object

A link between two positions on NavigationRegion3Ds that agents can be routed through.

## Description

A link between two positions on NavigationRegion3Ds that agents can be routed through. These positions can be on the same NavigationRegion3D or on two different ones. Links are useful to express navigation methods other than traveling along the surface of the navigation mesh, such as ziplines, teleporters, or gaps that can be jumped across.

## Tutorials

- Using NavigationLinks

## Properties

bool | bidirectional | true
bool | enabled | true
Vector3 | end_position | Vector3(0, 0, 0)
float | enter_cost | 0.0
int | navigation_layers | 1
Vector3 | start_position | Vector3(0, 0, 0)
float | travel_cost | 1.0

## Methods

Vector3 | get_global_end_position() const
Vector3 | get_global_start_position() const
bool | get_navigation_layer_value(layer_number: int) const
RID | get_navigation_map() const
RID | get_rid() const
void | set_global_end_position(position: Vector3)
void | set_global_start_position(position: Vector3)
void | set_navigation_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)

---

## Property Descriptions

bool bidirectional = true 

- void set_bidirectional(value: bool)
- bool is_bidirectional()

Whether this link can be traveled in both directions or only from start_position to end_position.

---

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

Whether this link is currently active. If false, NavigationServer3D.map_get_path() will ignore this link.

---

Vector3 end_position = Vector3(0, 0, 0) 

- void set_end_position(value: Vector3)
- Vector3 get_end_position()

Ending position of the link.

This position will search out the nearest polygon in the navigation mesh to attach to.

The distance the link will search is controlled by NavigationServer3D.map_set_link_connection_radius().

---

float enter_cost = 0.0 

- void set_enter_cost(value: float)
- float get_enter_cost()

When pathfinding enters this link from another regions navigation mesh the enter_cost value is added to the path distance for determining the shortest path.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

A bitfield determining all navigation layers the link belongs to. These navigation layers will be checked when requesting a path with NavigationServer3D.map_get_path().

---

Vector3 start_position = Vector3(0, 0, 0) 

- void set_start_position(value: Vector3)
- Vector3 get_start_position()

Starting position of the link.

This position will search out the nearest polygon in the navigation mesh to attach to.

The distance the link will search is controlled by NavigationServer3D.map_set_link_connection_radius().

---

float travel_cost = 1.0 

- void set_travel_cost(value: float)
- float get_travel_cost()

When pathfinding moves along the link the traveled distance is multiplied with travel_cost for determining the shortest path.

---

## Method Descriptions

Vector3 get_global_end_position() const 

Returns the end_position that is relative to the link as a global position.

---

Vector3 get_global_start_position() const 

Returns the start_position that is relative to the link as a global position.

---

bool get_navigation_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the navigation_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the current navigation map RID used by this link.

---

RID get_rid() const 

Returns the RID of this link on the NavigationServer3D.

---

void set_global_end_position(position: Vector3) 

Sets the end_position that is relative to the link from a global position.

---

void set_global_start_position(position: Vector3) 

Sets the start_position that is relative to the link from a global position.

---

void set_navigation_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the navigation_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this link should use. By default the link will automatically join the World3D default navigation map so this function is only required to override the default map.
# NavigationObstacle2D

Experimental: This class may be changed or removed in future versions.

Inherits: Node2D < CanvasItem < Node < Object

2D obstacle used to affect navigation mesh baking or constrain velocities of avoidance controlled agents.

## Description

An obstacle needs a navigation map and outline vertices defined to work correctly. The outlines can not cross or overlap.

Obstacles can be included in the navigation mesh baking process when affect_navigation_mesh is enabled. They do not add walkable geometry, instead their role is to discard other source geometry inside the shape. This can be used to prevent navigation mesh from appearing in unwanted places. If carve_navigation_mesh is enabled the baked shape will not be affected by offsets of the navigation mesh baking, e.g. the agent radius.

With avoidance_enabled the obstacle can constrain the avoidance velocities of avoidance using agents. If the obstacle's vertices are wound in clockwise order, avoidance agents will be pushed in by the obstacle, otherwise, avoidance agents will be pushed out. Obstacles using vertices and avoidance can warp to a new position but should not be moved every single frame as each change requires a rebuild of the avoidance map.

## Tutorials

- Using NavigationObstacles

## Properties

bool | affect_navigation_mesh | false
bool | avoidance_enabled | true
int | avoidance_layers | 1
bool | carve_navigation_mesh | false
float | radius | 0.0
Vector2 | velocity | Vector2(0, 0)
PackedVector2Array | vertices | PackedVector2Array()

## Methods

bool | get_avoidance_layer_value(layer_number: int) const
RID | get_navigation_map() const
RID | get_rid() const
void | set_avoidance_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)

---

## Property Descriptions

bool affect_navigation_mesh = false 

- void set_affect_navigation_mesh(value: bool)
- bool get_affect_navigation_mesh()

If enabled and parsed in a navigation mesh baking process the obstacle will discard source geometry inside its vertices defined shape.

---

bool avoidance_enabled = true 

- void set_avoidance_enabled(value: bool)
- bool get_avoidance_enabled()

If true the obstacle affects avoidance using agents.

---

int avoidance_layers = 1 

- void set_avoidance_layers(value: int)
- int get_avoidance_layers()

A bitfield determining the avoidance layers for this obstacle. Agents with a matching bit on the their avoidance mask will avoid this obstacle.

---

bool carve_navigation_mesh = false 

- void set_carve_navigation_mesh(value: bool)
- bool get_carve_navigation_mesh()

If enabled the obstacle vertices will carve into the baked navigation mesh with the shape unaffected by additional offsets (e.g. agent radius).

It will still be affected by further postprocessing of the baking process, like edge and polygon simplification.

Requires affect_navigation_mesh to be enabled.

---

float radius = 0.0 

- void set_radius(value: float)
- float get_radius()

Sets the avoidance radius for the obstacle.

---

Vector2 velocity = Vector2(0, 0) 

- void set_velocity(value: Vector2)
- Vector2 get_velocity()

Sets the wanted velocity for the obstacle so other agent's can better predict the obstacle if it is moved with a velocity regularly (every frame) instead of warped to a new position. Does only affect avoidance for the obstacles radius. Does nothing for the obstacles static vertices.

---

PackedVector2Array vertices = PackedVector2Array() 

- void set_vertices(value: PackedVector2Array)
- PackedVector2Array get_vertices()

The outline vertices of the obstacle. If the vertices are winded in clockwise order agents will be pushed in by the obstacle, else they will be pushed out. Outlines can not be crossed or overlap. Should the vertices using obstacle be warped to a new position agent's can not predict this movement and may get trapped inside the obstacle.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

## Method Descriptions

bool get_avoidance_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the avoidance_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the RID of the navigation map for this NavigationObstacle node. This function returns always the map set on the NavigationObstacle node and not the map of the abstract obstacle on the NavigationServer. If the obstacle map is changed directly with the NavigationServer API the NavigationObstacle node will not be aware of the map change. Use set_navigation_map() to change the navigation map for the NavigationObstacle and also update the obstacle on the NavigationServer.

---

RID get_rid() const 

Returns the RID of this obstacle on the NavigationServer2D.

---

void set_avoidance_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the avoidance_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this NavigationObstacle node should use and also updates the obstacle on the NavigationServer.
# NavigationObstacle3D

Experimental: This class may be changed or removed in future versions.

Inherits: Node3D < Node < Object

3D obstacle used to affect navigation mesh baking or constrain velocities of avoidance controlled agents.

## Description

An obstacle needs a navigation map and outline vertices defined to work correctly. The outlines can not cross or overlap and are restricted to a plane projection. This means the y-axis of the vertices is ignored, instead the obstacle's global y-axis position is used for placement. The projected shape is extruded by the obstacles height along the y-axis.

Obstacles can be included in the navigation mesh baking process when affect_navigation_mesh is enabled. They do not add walkable geometry, instead their role is to discard other source geometry inside the shape. This can be used to prevent navigation mesh from appearing in unwanted places, e.g. inside "solid" geometry or on top of it. If carve_navigation_mesh is enabled the baked shape will not be affected by offsets of the navigation mesh baking, e.g. the agent radius.

With avoidance_enabled the obstacle can constrain the avoidance velocities of avoidance using agents. If the obstacle's vertices are wound in clockwise order, avoidance agents will be pushed in by the obstacle, otherwise, avoidance agents will be pushed out. Obstacles using vertices and avoidance can warp to a new position but should not be moved every single frame as each change requires a rebuild of the avoidance map.

## Tutorials

- Using NavigationObstacles

## Properties

bool | affect_navigation_mesh | false
bool | avoidance_enabled | true
int | avoidance_layers | 1
bool | carve_navigation_mesh | false
float | height | 1.0
float | radius | 0.0
bool | use_3d_avoidance | false
Vector3 | velocity | Vector3(0, 0, 0)
PackedVector3Array | vertices | PackedVector3Array()

## Methods

bool | get_avoidance_layer_value(layer_number: int) const
RID | get_navigation_map() const
RID | get_rid() const
void | set_avoidance_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)

---

## Property Descriptions

bool affect_navigation_mesh = false 

- void set_affect_navigation_mesh(value: bool)
- bool get_affect_navigation_mesh()

If enabled and parsed in a navigation mesh baking process the obstacle will discard source geometry inside its vertices and height defined shape.

---

bool avoidance_enabled = true 

- void set_avoidance_enabled(value: bool)
- bool get_avoidance_enabled()

If true the obstacle affects avoidance using agents.

---

int avoidance_layers = 1 

- void set_avoidance_layers(value: int)
- int get_avoidance_layers()

A bitfield determining the avoidance layers for this obstacle. Agents with a matching bit on the their avoidance mask will avoid this obstacle.

---

bool carve_navigation_mesh = false 

- void set_carve_navigation_mesh(value: bool)
- bool get_carve_navigation_mesh()

If enabled the obstacle vertices will carve into the baked navigation mesh with the shape unaffected by additional offsets (e.g. agent radius).

It will still be affected by further postprocessing of the baking process, like edge and polygon simplification.

Requires affect_navigation_mesh to be enabled.

---

float height = 1.0 

- void set_height(value: float)
- float get_height()

Sets the obstacle height used in 2D avoidance. 2D avoidance using agent's ignore obstacles that are below or above them.

---

float radius = 0.0 

- void set_radius(value: float)
- float get_radius()

Sets the avoidance radius for the obstacle.

---

bool use_3d_avoidance = false 

- void set_use_3d_avoidance(value: bool)
- bool get_use_3d_avoidance()

If true the obstacle affects 3D avoidance using agent's with obstacle radius.

If false the obstacle affects 2D avoidance using agent's with both obstacle vertices as well as obstacle radius.

---

Vector3 velocity = Vector3(0, 0, 0) 

- void set_velocity(value: Vector3)
- Vector3 get_velocity()

Sets the wanted velocity for the obstacle so other agent's can better predict the obstacle if it is moved with a velocity regularly (every frame) instead of warped to a new position. Does only affect avoidance for the obstacles radius. Does nothing for the obstacles static vertices.

---

PackedVector3Array vertices = PackedVector3Array() 

- void set_vertices(value: PackedVector3Array)
- PackedVector3Array get_vertices()

The outline vertices of the obstacle. If the vertices are winded in clockwise order agents will be pushed in by the obstacle, else they will be pushed out. Outlines can not be crossed or overlap. Should the vertices using obstacle be warped to a new position agent's can not predict this movement and may get trapped inside the obstacle.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector3Array for more details.

---

## Method Descriptions

bool get_avoidance_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the avoidance_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the RID of the navigation map for this NavigationObstacle node. This function returns always the map set on the NavigationObstacle node and not the map of the abstract obstacle on the NavigationServer. If the obstacle map is changed directly with the NavigationServer API the NavigationObstacle node will not be aware of the map change. Use set_navigation_map() to change the navigation map for the NavigationObstacle and also update the obstacle on the NavigationServer.

---

RID get_rid() const 

Returns the RID of this obstacle on the NavigationServer3D.

---

void set_avoidance_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the avoidance_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this NavigationObstacle node should use and also updates the obstacle on the NavigationServer.
# NavigationRegion2D

Experimental: This class may be changed or removed in future versions.

Inherits: Node2D < CanvasItem < Node < Object

A traversable 2D region that NavigationAgent2Ds can use for pathfinding.

## Description

A traversable 2D region based on a NavigationPolygon that NavigationAgent2Ds can use for pathfinding.

Two regions can be connected to each other if they share a similar edge. You can set the minimum distance between two vertices required to connect two edges by using NavigationServer2D.map_set_edge_connection_margin().

Note: Overlapping two regions' navigation polygons is not enough for connecting two regions. They must share a similar edge.

The pathfinding cost of entering a region from another region can be controlled with the enter_cost value.

Note: This value is not added to the path cost when the start position is already inside this region.

The pathfinding cost of traveling distances inside this region can be controlled with the travel_cost multiplier.

Note: This node caches changes to its properties, so if you make changes to the underlying region RID in NavigationServer2D, they will not be reflected in this node's properties.

## Tutorials

- Using NavigationRegions

## Properties

bool | enabled | true
float | enter_cost | 0.0
int | navigation_layers | 1
NavigationPolygon | navigation_polygon |
float | travel_cost | 1.0
bool | use_edge_connections | true

## Methods

void | bake_navigation_polygon(on_thread: bool = true)
Rect2 | get_bounds() const
bool | get_navigation_layer_value(layer_number: int) const
RID | get_navigation_map() const
RID | get_region_rid() const
RID | get_rid() const
bool | is_baking() const
void | set_navigation_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)

---

## Signals

bake_finished() 

Emitted when a navigation polygon bake operation is completed.

---

navigation_polygon_changed() 

Emitted when the used navigation polygon is replaced or changes to the internals of the current navigation polygon are committed.

---

## Property Descriptions

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

Determines if the NavigationRegion2D is enabled or disabled.

---

float enter_cost = 0.0 

- void set_enter_cost(value: float)
- float get_enter_cost()

When pathfinding enters this region's navigation mesh from another regions navigation mesh the enter_cost value is added to the path distance for determining the shortest path.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

A bitfield determining all navigation layers the region belongs to. These navigation layers can be checked upon when requesting a path with NavigationServer2D.map_get_path().

---

NavigationPolygon navigation_polygon 

- void set_navigation_polygon(value: NavigationPolygon)
- NavigationPolygon get_navigation_polygon()

The NavigationPolygon resource to use.

---

float travel_cost = 1.0 

- void set_travel_cost(value: float)
- float get_travel_cost()

When pathfinding moves inside this region's navigation mesh the traveled distances are multiplied with travel_cost for determining the shortest path.

---

bool use_edge_connections = true 

- void set_use_edge_connections(value: bool)
- bool get_use_edge_connections()

If enabled the navigation region will use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

## Method Descriptions

void bake_navigation_polygon(on_thread: bool = true) 

Bakes the NavigationPolygon. If on_thread is set to true (default), the baking is done on a separate thread.

---

Rect2 get_bounds() const 

Returns the axis-aligned rectangle for the region's transformed navigation mesh.

---

bool get_navigation_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the navigation_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the current navigation map RID used by this region.

---

RID get_region_rid() const 

Deprecated: Use get_rid() instead.

Returns the RID of this region on the NavigationServer2D.

---

RID get_rid() const 

Returns the RID of this region on the NavigationServer2D. Combined with NavigationServer2D.map_get_closest_point_owner() can be used to identify the NavigationRegion2D closest to a point on the merged navigation map.

---

bool is_baking() const 

Returns true when the NavigationPolygon is being baked on a background thread.

---

void set_navigation_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the navigation_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this region should use. By default the region will automatically join the World2D default navigation map so this function is only required to override the default map.
# NavigationRegion3D

Experimental: This class may be changed or removed in future versions.

Inherits: Node3D < Node < Object

A traversable 3D region that NavigationAgent3Ds can use for pathfinding.

## Description

A traversable 3D region based on a NavigationMesh that NavigationAgent3Ds can use for pathfinding.

Two regions can be connected to each other if they share a similar edge. You can set the minimum distance between two vertices required to connect two edges by using NavigationServer3D.map_set_edge_connection_margin().

Note: Overlapping two regions' navigation meshes is not enough for connecting two regions. They must share a similar edge.

The cost of entering this region from another region can be controlled with the enter_cost value.

Note: This value is not added to the path cost when the start position is already inside this region.

The cost of traveling distances inside this region can be controlled with the travel_cost multiplier.

Note: This node caches changes to its properties, so if you make changes to the underlying region RID in NavigationServer3D, they will not be reflected in this node's properties.

## Tutorials

- Using NavigationRegions

## Properties

bool | enabled | true
float | enter_cost | 0.0
int | navigation_layers | 1
NavigationMesh | navigation_mesh |
float | travel_cost | 1.0
bool | use_edge_connections | true

## Methods

void | bake_navigation_mesh(on_thread: bool = true)
AABB | get_bounds() const
bool | get_navigation_layer_value(layer_number: int) const
RID | get_navigation_map() const
RID | get_region_rid() const
RID | get_rid() const
bool | is_baking() const
void | set_navigation_layer_value(layer_number: int, value: bool)
void | set_navigation_map(navigation_map: RID)

---

## Signals

bake_finished() 

Notifies when the navigation mesh bake operation is completed.

---

navigation_mesh_changed() 

Notifies when the NavigationMesh has changed.

---

## Property Descriptions

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

Determines if the NavigationRegion3D is enabled or disabled.

---

float enter_cost = 0.0 

- void set_enter_cost(value: float)
- float get_enter_cost()

When pathfinding enters this region's navigation mesh from another regions navigation mesh the enter_cost value is added to the path distance for determining the shortest path.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

A bitfield determining all navigation layers the region belongs to. These navigation layers can be checked upon when requesting a path with NavigationServer3D.map_get_path().

---

NavigationMesh navigation_mesh 

- void set_navigation_mesh(value: NavigationMesh)
- NavigationMesh get_navigation_mesh()

The NavigationMesh resource to use.

---

float travel_cost = 1.0 

- void set_travel_cost(value: float)
- float get_travel_cost()

When pathfinding moves inside this region's navigation mesh the traveled distances are multiplied with travel_cost for determining the shortest path.

---

bool use_edge_connections = true 

- void set_use_edge_connections(value: bool)
- bool get_use_edge_connections()

If enabled the navigation region will use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

## Method Descriptions

void bake_navigation_mesh(on_thread: bool = true) 

Bakes the NavigationMesh. If on_thread is set to true (default), the baking is done on a separate thread. Baking on separate thread is useful because navigation baking is not a cheap operation. When it is completed, it automatically sets the new NavigationMesh. Please note that baking on separate thread may be very slow if geometry is parsed from meshes as async access to each mesh involves heavy synchronization. Also, please note that baking on a separate thread is automatically disabled on operating systems that cannot use threads (such as Web with threads disabled).

---

AABB get_bounds() const 

Returns the axis-aligned bounding box for the region's transformed navigation mesh.

---

bool get_navigation_layer_value(layer_number: int) const 

Returns whether or not the specified layer of the navigation_layers bitmask is enabled, given a layer_number between 1 and 32.

---

RID get_navigation_map() const 

Returns the current navigation map RID used by this region.

---

RID get_region_rid() const 

Deprecated: Use get_rid() instead.

Returns the RID of this region on the NavigationServer3D.

---

RID get_rid() const 

Returns the RID of this region on the NavigationServer3D. Combined with NavigationServer3D.map_get_closest_point_owner() can be used to identify the NavigationRegion3D closest to a point on the merged navigation map.

---

bool is_baking() const 

Returns true when the NavigationMesh is being baked on a background thread.

---

void set_navigation_layer_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the navigation_layers bitmask, given a layer_number between 1 and 32.

---

void set_navigation_map(navigation_map: RID) 

Sets the RID of the navigation map this region should use. By default the region will automatically join the World3D default navigation map so this function is only required to override the default map.
# NinePatchRect

Inherits: Control < CanvasItem < Node < Object

A control that displays a texture by keeping its corners intact, but tiling its edges and center.

## Description

Also known as 9-slice panels, NinePatchRect produces clean panels of any size based on a small texture. To do so, it splits the texture in a 3×3 grid. When you scale the node, it tiles the texture's edges horizontally or vertically, tiles the center on both axes, and leaves the corners unchanged.

## Properties

AxisStretchMode | axis_stretch_horizontal | 0
AxisStretchMode | axis_stretch_vertical | 0
bool | draw_center | true
MouseFilter | mouse_filter | 2 (overrides Control)
int | patch_margin_bottom | 0
int | patch_margin_left | 0
int | patch_margin_right | 0
int | patch_margin_top | 0
Rect2 | region_rect | Rect2(0, 0, 0, 0)
Texture2D | texture |

## Methods

int | get_patch_margin(margin: Side) const
void | set_patch_margin(margin: Side, value: int)

---

## Signals

texture_changed() 

Emitted when the node's texture changes.

---

## Enumerations

enum AxisStretchMode
AxisStretchMode AXIS_STRETCH_MODE_STRETCH = 0

Stretches the center texture across the NinePatchRect. This may cause the texture to be distorted.

AxisStretchMode AXIS_STRETCH_MODE_TILE = 1

Repeats the center texture across the NinePatchRect. This won't cause any visible distortion. The texture must be seamless for this to work without displaying artifacts between edges.

AxisStretchMode AXIS_STRETCH_MODE_TILE_FIT = 2

Repeats the center texture across the NinePatchRect, but will also stretch the texture to make sure each tile is visible in full. This may cause the texture to be distorted, but less than AXIS_STRETCH_MODE_STRETCH. The texture must be seamless for this to work without displaying artifacts between edges.

---

## Property Descriptions

AxisStretchMode axis_stretch_horizontal = 0 

- void set_h_axis_stretch_mode(value: AxisStretchMode)
- AxisStretchMode get_h_axis_stretch_mode()

The stretch mode to use for horizontal stretching/tiling.

---

AxisStretchMode axis_stretch_vertical = 0 

- void set_v_axis_stretch_mode(value: AxisStretchMode)
- AxisStretchMode get_v_axis_stretch_mode()

The stretch mode to use for vertical stretching/tiling.

---

bool draw_center = true 

- void set_draw_center(value: bool)
- bool is_draw_center_enabled()

If true, draw the panel's center. Else, only draw the 9-slice's borders.

---

int patch_margin_bottom = 0 

- void set_patch_margin(margin: Side, value: int)
- int get_patch_margin(margin: Side) const

The height of the 9-slice's bottom row. A margin of 16 means the 9-slice's bottom corners and side will have a height of 16 pixels. You can set all 4 margin values individually to create panels with non-uniform borders.

---

int patch_margin_left = 0 

- void set_patch_margin(margin: Side, value: int)
- int get_patch_margin(margin: Side) const

The width of the 9-slice's left column. A margin of 16 means the 9-slice's left corners and side will have a width of 16 pixels. You can set all 4 margin values individually to create panels with non-uniform borders.

---

int patch_margin_right = 0 

- void set_patch_margin(margin: Side, value: int)
- int get_patch_margin(margin: Side) const

The width of the 9-slice's right column. A margin of 16 means the 9-slice's right corners and side will have a width of 16 pixels. You can set all 4 margin values individually to create panels with non-uniform borders.

---

int patch_margin_top = 0 

- void set_patch_margin(margin: Side, value: int)
- int get_patch_margin(margin: Side) const

The height of the 9-slice's top row. A margin of 16 means the 9-slice's top corners and side will have a height of 16 pixels. You can set all 4 margin values individually to create panels with non-uniform borders.

---

Rect2 region_rect = Rect2(0, 0, 0, 0) 

- void set_region_rect(value: Rect2)
- Rect2 get_region_rect()

Rectangular region of the texture to sample from. If you're working with an atlas, use this property to define the area the 9-slice should use. All other properties are relative to this one. If the rect is empty, NinePatchRect will use the whole texture.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The node's texture resource.

---

## Method Descriptions

int get_patch_margin(margin: Side) const 

Returns the size of the margin on the specified Side.

---

void set_patch_margin(margin: Side, value: int) 

Sets the size of the margin on the specified Side to value pixels.
# Node2D

Inherits: CanvasItem < Node < Object

Inherited By: AnimatedSprite2D, AudioListener2D, AudioStreamPlayer2D, BackBufferCopy, Bone2D, Camera2D, CanvasGroup, CanvasModulate, CollisionObject2D, CollisionPolygon2D, CollisionShape2D, CPUParticles2D, GPUParticles2D, Joint2D, Light2D, LightOccluder2D, Line2D, Marker2D, MeshInstance2D, MultiMeshInstance2D, NavigationLink2D, NavigationObstacle2D, NavigationRegion2D, Parallax2D, ParallaxLayer, Path2D, PathFollow2D, Polygon2D, RayCast2D, RemoteTransform2D, ShapeCast2D, Skeleton2D, Sprite2D, TileMap, TileMapLayer, TouchScreenButton, VisibleOnScreenNotifier2D

A 2D game object, inherited by all 2D-related nodes. Has a position, rotation, scale, and skew.

## Description

A 2D game object, with a transform (position, rotation, and scale). All 2D nodes, including physics objects and sprites, inherit from Node2D. Use Node2D as a parent node to move, scale and rotate children in a 2D project. Also gives control of the node's render order.

Note: Since both Node2D and Control inherit from CanvasItem, they share several concepts from the class such as the CanvasItem.z_index and CanvasItem.visible properties.

## Tutorials

- Custom drawing in 2D
- All 2D Demos [https://github.com/godotengine/godot-demo-projects/tree/master/2d]

## Properties

Vector2 | global_position |
float | global_rotation |
float | global_rotation_degrees |
Vector2 | global_scale |
float | global_skew |
Transform2D | global_transform |
Vector2 | position | Vector2(0, 0)
float | rotation | 0.0
float | rotation_degrees |
Vector2 | scale | Vector2(1, 1)
float | skew | 0.0
Transform2D | transform |

## Methods

void | apply_scale(ratio: Vector2)
float | get_angle_to(point: Vector2) const
Transform2D | get_relative_transform_to_parent(parent: Node) const
void | global_translate(offset: Vector2)
void | look_at(point: Vector2)
void | move_local_x(delta: float, scaled: bool = false)
void | move_local_y(delta: float, scaled: bool = false)
void | rotate(radians: float)
Vector2 | to_global(local_point: Vector2) const
Vector2 | to_local(global_point: Vector2) const
void | translate(offset: Vector2)

---

## Property Descriptions

Vector2 global_position 

- void set_global_position(value: Vector2)
- Vector2 get_global_position()

Global position. See also position.

---

float global_rotation 

- void set_global_rotation(value: float)
- float get_global_rotation()

Global rotation in radians. See also rotation.

---

float global_rotation_degrees 

- void set_global_rotation_degrees(value: float)
- float get_global_rotation_degrees()

Helper property to access global_rotation in degrees instead of radians. See also rotation_degrees.

---

Vector2 global_scale 

- void set_global_scale(value: Vector2)
- Vector2 get_global_scale()

Global scale. See also scale.

---

float global_skew 

- void set_global_skew(value: float)
- float get_global_skew()

Global skew in radians. See also skew.

---

Transform2D global_transform 

- void set_global_transform(value: Transform2D)
- Transform2D get_global_transform()

Global Transform2D. See also transform.

---

Vector2 position = Vector2(0, 0) 

- void set_position(value: Vector2)
- Vector2 get_position()

Position, relative to the node's parent. See also global_position.

---

float rotation = 0.0 

- void set_rotation(value: float)
- float get_rotation()

Rotation in radians, relative to the node's parent. See also global_rotation.

Note: This property is edited in the inspector in degrees. If you want to use degrees in a script, use rotation_degrees.

---

float rotation_degrees 

- void set_rotation_degrees(value: float)
- float get_rotation_degrees()

Helper property to access rotation in degrees instead of radians. See also global_rotation_degrees.

---

Vector2 scale = Vector2(1, 1) 

- void set_scale(value: Vector2)
- Vector2 get_scale()

The node's scale, relative to the node's parent. Unscaled value: (1, 1). See also global_scale.

Note: Negative X scales in 2D are not decomposable from the transformation matrix. Due to the way scale is represented with transformation matrices in Godot, negative scales on the X axis will be changed to negative scales on the Y axis and a rotation of 180 degrees when decomposed.

---

float skew = 0.0 

- void set_skew(value: float)
- float get_skew()

If set to a non-zero value, slants the node in one direction or another. This can be used for pseudo-3D effects. See also global_skew.

Note: Skew is performed on the X axis only, and between rotation and scaling.

Note: This property is edited in the inspector in degrees. If you want to use degrees in a script, use skew = deg_to_rad(value_in_degrees).

---

Transform2D transform 

- void set_transform(value: Transform2D)
- Transform2D get_transform()

The node's Transform2D, relative to the node's parent. See also global_transform.

---

## Method Descriptions

void apply_scale(ratio: Vector2) 

Multiplies the current scale by the ratio vector.

---

float get_angle_to(point: Vector2) const 

Returns the angle between the node and the point in radians. See also look_at().

Illustration of the returned angle. [https://raw.githubusercontent.com/godotengine/godot-docs/master/img/node2d_get_angle_to.png]

---

Transform2D get_relative_transform_to_parent(parent: Node) const 

Returns the Transform2D relative to this node's parent.

---

void global_translate(offset: Vector2) 

Adds the offset vector to the node's global position.

---

void look_at(point: Vector2) 

Rotates the node so that its local +X axis points towards the point, which is expected to use global coordinates. This method is a combination of both rotate() and get_angle_to().

point should not be the same as the node's position, otherwise the node always looks to the right.

---

void move_local_x(delta: float, scaled: bool = false) 

Applies a local translation on the node's X axis with the amount specified in delta. If scaled is false, normalizes the movement to occur independently of the node's scale.

---

void move_local_y(delta: float, scaled: bool = false) 

Applies a local translation on the node's Y axis with the amount specified in delta. If scaled is false, normalizes the movement to occur independently of the node's scale.

---

void rotate(radians: float) 

Applies a rotation to the node, in radians, starting from its current rotation. This is equivalent to rotation += radians.

---

Vector2 to_global(local_point: Vector2) const 

Transforms the provided local position into a position in global coordinate space. The input is expected to be local relative to the Node2D it is called on. e.g. Applying this method to the positions of child nodes will correctly transform their positions into the global coordinate space, but applying it to a node's own position will give an incorrect result, as it will incorporate the node's own transformation into its global position.

---

Vector2 to_local(global_point: Vector2) const 

Transforms the provided global position into a position in local coordinate space. The output will be local relative to the Node2D it is called on. e.g. It is appropriate for determining the positions of child nodes, but it is not appropriate for determining its own position relative to its parent.

---

void translate(offset: Vector2) 

Translates the node by the given offset in local coordinates. This is equivalent to position += offset.
# Node3D

Inherits: Node < Object

Inherited By: AudioListener3D, AudioStreamPlayer3D, BoneAttachment3D, Camera3D, CollisionObject3D, CollisionPolygon3D, CollisionShape3D, GridMap, ImporterMeshInstance3D, Joint3D, LightmapProbe, Marker3D, NavigationLink3D, NavigationObstacle3D, NavigationRegion3D, OpenXRCompositionLayer, OpenXRHand, OpenXRRenderModel, OpenXRRenderModelManager, Path3D, PathFollow3D, RayCast3D, RemoteTransform3D, ShapeCast3D, Skeleton3D, SkeletonModifier3D, SpringArm3D, SpringBoneCollision3D, VehicleWheel3D, VisualInstance3D, XRFaceModifier3D, XRNode3D, XROrigin3D

Base object in 3D space, inherited by all 3D nodes.

## Description

The Node3D node is the base representation of a node in 3D space. All other 3D nodes inherit from this class.

Affine operations (translation, rotation, scale) are calculated in the coordinate system relative to the parent, unless the Node3D's top_level is true. In this coordinate system, affine operations correspond to direct affine operations on the Node3D's transform. The term parent space refers to this coordinate system. The coordinate system that is attached to the Node3D itself is referred to as object-local coordinate system, or local space.

Note: Unless otherwise specified, all methods that need angle parameters must receive angles in radians. To convert degrees to radians, use @GlobalScope.deg_to_rad().

Note: In Godot 3 and older, Node3D was named Spatial.

## Tutorials

- Introduction to 3D
- All 3D Demos [https://github.com/godotengine/godot-demo-projects/tree/master/3d]

## Properties

Basis | basis |
Basis | global_basis |
Vector3 | global_position |
Vector3 | global_rotation |
Vector3 | global_rotation_degrees |
Transform3D | global_transform |
Vector3 | position | Vector3(0, 0, 0)
Quaternion | quaternion |
Vector3 | rotation | Vector3(0, 0, 0)
Vector3 | rotation_degrees |
RotationEditMode | rotation_edit_mode | 0
EulerOrder | rotation_order | 2
Vector3 | scale | Vector3(1, 1, 1)
bool | top_level | false
Transform3D | transform | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)
NodePath | visibility_parent | NodePath("")
bool | visible | true

## Methods

void | add_gizmo(gizmo: Node3DGizmo)
void | clear_gizmos()
void | clear_subgizmo_selection()
void | force_update_transform()
Array[Node3DGizmo] | get_gizmos() const
Transform3D | get_global_transform_interpolated()
Node3D | get_parent_node_3d() const
World3D | get_world_3d() const
void | global_rotate(axis: Vector3, angle: float)
void | global_scale(scale: Vector3)
void | global_translate(offset: Vector3)
void | hide()
bool | is_local_transform_notification_enabled() const
bool | is_scale_disabled() const
bool | is_transform_notification_enabled() const
bool | is_visible_in_tree() const
void | look_at(target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false)
void | look_at_from_position(position: Vector3, target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false)
void | orthonormalize()
void | rotate(axis: Vector3, angle: float)
void | rotate_object_local(axis: Vector3, angle: float)
void | rotate_x(angle: float)
void | rotate_y(angle: float)
void | rotate_z(angle: float)
void | scale_object_local(scale: Vector3)
void | set_disable_scale(disable: bool)
void | set_identity()
void | set_ignore_transform_notification(enabled: bool)
void | set_notify_local_transform(enable: bool)
void | set_notify_transform(enable: bool)
void | set_subgizmo_selection(gizmo: Node3DGizmo, id: int, transform: Transform3D)
void | show()
Vector3 | to_global(local_point: Vector3) const
Vector3 | to_local(global_point: Vector3) const
void | translate(offset: Vector3)
void | translate_object_local(offset: Vector3)
void | update_gizmos()

---

## Signals

visibility_changed() 

Emitted when this node's visibility changes (see visible and is_visible_in_tree()).

This signal is emitted after the related NOTIFICATION_VISIBILITY_CHANGED notification.

---

## Enumerations

enum RotationEditMode
RotationEditMode ROTATION_EDIT_MODE_EULER = 0

The rotation is edited using a Vector3 in Euler angles [https://en.wikipedia.org/wiki/Euler_angles]. In Godot, Euler angles always use intrinsic order, meaning that rotation happens around the local axes of the object.

RotationEditMode ROTATION_EDIT_MODE_QUATERNION = 1

The rotation is edited using a Quaternion. Quaternions avoid gimbal lock and having to choose an order of rotation, but are less intuitive. Quaternion rotation is mostly the same as rotors in 3D geometric algebra, except that the numbers are labeled differently.

RotationEditMode ROTATION_EDIT_MODE_BASIS = 2

The rotation is edited using a Basis. In this mode, the raw basis's axes can be freely modified, but the scale property is not available.

---

## Constants

NOTIFICATION_TRANSFORM_CHANGED = 2000 

Notification received when this node's global_transform changes, if is_transform_notification_enabled() is true. See also set_notify_transform().

Note: Most 3D nodes such as VisualInstance3D or CollisionObject3D automatically enable this to function correctly.

Note: In the editor, nodes will propagate this notification to their children if a gizmo is attached (see add_gizmo()).

NOTIFICATION_ENTER_WORLD = 41 

Notification received when this node is registered to a new World3D (see get_world_3d()).

NOTIFICATION_EXIT_WORLD = 42 

Notification received when this node is unregistered from the current World3D (see get_world_3d()).

This notification is sent in reversed order.

NOTIFICATION_VISIBILITY_CHANGED = 43 

Notification received when this node's visibility changes (see visible and is_visible_in_tree()).

This notification is received before the related visibility_changed signal.

NOTIFICATION_LOCAL_TRANSFORM_CHANGED = 44 

Notification received when this node's transform changes, if is_local_transform_notification_enabled() is true. This is not received when a parent Node3D's transform changes. See also set_notify_local_transform().

Note: Some 3D nodes such as CSGShape3D or CollisionShape3D automatically enable this to function correctly.

---

## Property Descriptions

Basis basis 

- void set_basis(value: Basis)
- Basis get_basis()

Basis of the transform property. Represents the rotation, scale, and shear of this node in parent space (relative to the parent node).

---

Basis global_basis 

- void set_global_basis(value: Basis)
- Basis get_global_basis()

Basis of the global_transform property. Represents the rotation, scale, and shear of this node in global space (relative to the world).

Note: If the node is not inside the tree, getting this property fails and returns Basis.IDENTITY.

---

Vector3 global_position 

- void set_global_position(value: Vector3)
- Vector3 get_global_position()

Global position (translation) of this node in global space (relative to the world). This is equivalent to the global_transform's Transform3D.origin.

Note: If the node is not inside the tree, getting this property fails and returns Vector3.ZERO.

---

Vector3 global_rotation 

- void set_global_rotation(value: Vector3)
- Vector3 get_global_rotation()

Global rotation of this node as Euler angles [https://en.wikipedia.org/wiki/Euler_angles], in radians and in global space (relative to the world). This value is obtained from global_basis's rotation.

- The Vector3.x is the angle around the global X axis (pitch);
- The Vector3.y is the angle around the global Y axis (yaw);
- The Vector3.z is the angle around the global Z axis (roll).

Note: Unlike rotation, this property always follows the YXZ convention (@GlobalScope.EULER_ORDER_YXZ).

Note: If the node is not inside the tree, getting this property fails and returns Vector3.ZERO.

---

Vector3 global_rotation_degrees 

- void set_global_rotation_degrees(value: Vector3)
- Vector3 get_global_rotation_degrees()

The global_rotation of this node, in degrees instead of radians.

Note: If the node is not inside the tree, getting this property fails and returns Vector3.ZERO.

---

Transform3D global_transform 

- void set_global_transform(value: Transform3D)
- Transform3D get_global_transform()

The transformation of this node, in global space (relative to the world). Contains and represents this node's global_position, global_rotation, and global scale.

Note: If the node is not inside the tree, getting this property fails and returns Transform3D.IDENTITY.

---

Vector3 position = Vector3(0, 0, 0) 

- void set_position(value: Vector3)
- Vector3 get_position()

Position (translation) of this node in parent space (relative to the parent node). This is equivalent to the transform's Transform3D.origin.

---

Quaternion quaternion 

- void set_quaternion(value: Quaternion)
- Quaternion get_quaternion()

Rotation of this node represented as a Quaternion in parent space (relative to the parent node). This value is obtained from basis's rotation.

Note: Quaternions are much more suitable for 3D math but are less intuitive. Setting this property can be useful for interpolation (see Quaternion.slerp()).

---

Vector3 rotation = Vector3(0, 0, 0) 

- void set_rotation(value: Vector3)
- Vector3 get_rotation()

Rotation of this node as Euler angles [https://en.wikipedia.org/wiki/Euler_angles], in radians and in parent space (relative to the parent node). This value is obtained from basis's rotation.

- The Vector3.x is the angle around the local X axis (pitch);
- The Vector3.y is the angle around the local Y axis (yaw);
- The Vector3.z is the angle around the local Z axis (roll).

The order of each consecutive rotation can be changed with rotation_order (see EulerOrder constants). In Godot, Euler angles always use intrinsic order. By default, the intrinsic YXZ convention is used (@GlobalScope.EULER_ORDER_YXZ).

Note: This property is edited in degrees in the inspector. If you want to use degrees in a script, use rotation_degrees.

---

Vector3 rotation_degrees 

- void set_rotation_degrees(value: Vector3)
- Vector3 get_rotation_degrees()

The rotation of this node, in degrees instead of radians.

Note: This is not the property available in the Inspector dock.

---

RotationEditMode rotation_edit_mode = 0 

- void set_rotation_edit_mode(value: RotationEditMode)
- RotationEditMode get_rotation_edit_mode()

How this node's rotation and scale are displayed in the Inspector dock.

---

EulerOrder rotation_order = 2 

- void set_rotation_order(value: EulerOrder)
- EulerOrder get_rotation_order()

The axis rotation order of the rotation property. In Godot, Euler angles always use intrinsic order, meaning that the final orientation is calculated by rotating around the local axes in this order.

---

Vector3 scale = Vector3(1, 1, 1) 

- void set_scale(value: Vector3)
- Vector3 get_scale()

Scale of this node in local space (relative to this node). This value is obtained from basis's scale.

Note: The behavior of some 3D node types is not affected by this property. These include Light3D, Camera3D, AudioStreamPlayer3D, and more.

Warning: The scale's components must either be all positive or all negative, and not exactly 0.0. Otherwise, it won't be possible to obtain the scale from the basis. This may cause the intended scale to be lost when reloaded from disk, and potentially other unstable behavior.

---

bool top_level = false 

- void set_as_top_level(value: bool)
- bool is_set_as_top_level()

If true, the node does not inherit its transformations from its parent. As such, node transformations will only be in global space, which also means that global_transform and transform will be identical.

---

Transform3D transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_transform(value: Transform3D)
- Transform3D get_transform()

The local transformation of this node, in parent space (relative to the parent node). Contains and represents this node's position, rotation, and scale.

---

NodePath visibility_parent = NodePath("") 

- void set_visibility_parent(value: NodePath)
- NodePath get_visibility_parent()

Path to the visibility range parent for this node and its descendants. The visibility parent must be a GeometryInstance3D.

Any visual instance will only be visible if the visibility parent (and all of its visibility ancestors) is hidden by being closer to the camera than its own GeometryInstance3D.visibility_range_begin. Nodes hidden via the visible property are essentially removed from the visibility dependency tree, so dependent instances will not take the hidden node or its descendants into account.

---

bool visible = true 

- void set_visible(value: bool)
- bool is_visible()

If true, this node can be visible. The node is only rendered when all of its ancestors are visible, as well. That means is_visible_in_tree() must return true.

---

## Method Descriptions

void add_gizmo(gizmo: Node3DGizmo) 

Attaches the given gizmo to this node. Only works in the editor.

Note: gizmo should be an EditorNode3DGizmo. The argument type is Node3DGizmo to avoid depending on editor classes in Node3D.

---

void clear_gizmos() 

Clears all EditorNode3DGizmo objects attached to this node. Only works in the editor.

---

void clear_subgizmo_selection() 

Deselects all subgizmos for this node. Useful to call when the selected subgizmo may no longer exist after a property change. Only works in the editor.

---

void force_update_transform() 

Forces the node's global_transform to update, by sending NOTIFICATION_TRANSFORM_CHANGED. Fails if the node is not inside the tree.

Note: For performance reasons, transform changes are usually accumulated and applied once at the end of the frame. The update propagates through Node3D children, as well. Therefore, use this method only when you need an up-to-date transform (such as during physics operations).

---

Array[Node3DGizmo] get_gizmos() const 

Returns all the EditorNode3DGizmo objects attached to this node. Only works in the editor.

---

Transform3D get_global_transform_interpolated() 

When using physics interpolation, there will be circumstances in which you want to know the interpolated (displayed) transform of a node rather than the standard transform (which may only be accurate to the most recent physics tick).

This is particularly important for frame-based operations that take place in Node._process(), rather than Node._physics_process(). Examples include Camera3Ds focusing on a node, or finding where to fire lasers from on a frame rather than physics tick.

Note: This function creates an interpolation pump on the Node3D the first time it is called, which can respond to physics interpolation resets. If you get problems with "streaking" when initially following a Node3D, be sure to call get_global_transform_interpolated() at least once before resetting the Node3D physics interpolation.

---

Node3D get_parent_node_3d() const 

Returns the parent Node3D that directly affects this node's global_transform. Returns null if no parent exists, the parent is not a Node3D, or top_level is true.

Note: This method is not always equivalent to Node.get_parent(), which does not take top_level into account.

---

World3D get_world_3d() const 

Returns the World3D this node is registered to.

Usually, this is the same as the world used by this node's viewport (see Node.get_viewport() and Viewport.find_world_3d()).

---

void global_rotate(axis: Vector3, angle: float) 

Rotates this node's global_basis around the global axis by the given angle, in radians. This operation is calculated in global space (relative to the world) and preserves the global_position.

---

void global_scale(scale: Vector3) 

Scales this node's global_basis by the given scale factor. This operation is calculated in global space (relative to the world) and preserves the global_position.

Note: This method is not to be confused with the scale property.

---

void global_translate(offset: Vector3) 

Adds the given translation offset to the node's global_position in global space (relative to the world).

---

void hide() 

Prevents this node from being rendered. Equivalent to setting visible to false. This is the opposite of show().

---

bool is_local_transform_notification_enabled() const 

Returns true if the node receives NOTIFICATION_LOCAL_TRANSFORM_CHANGED whenever transform changes. This is enabled with set_notify_local_transform().

---

bool is_scale_disabled() const 

Returns true if this node's global_transform is automatically orthonormalized. This results in this node not appearing distorted, as if its global scale were set to Vector3.ONE (or its negative counterpart). See also set_disable_scale() and orthonormalize().

Note: transform is not affected by this setting.

---

bool is_transform_notification_enabled() const 

Returns true if the node receives NOTIFICATION_TRANSFORM_CHANGED whenever global_transform changes. This is enabled with set_notify_transform().

---

bool is_visible_in_tree() const 

Returns true if this node is inside the scene tree and the visible property is true for this node and all of its Node3D ancestors in sequence. An ancestor of any other type (such as Node or Node2D) breaks the sequence. See also Node.get_parent().

Note: This method cannot take VisualInstance3D.layers into account, so even if this method returns true, the node may not be rendered.

---

void look_at(target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false) 

Rotates the node so that the local forward axis (-Z, Vector3.FORWARD) points toward the target position. This operation is calculated in global space (relative to the world).

The local up axis (+Y) points as close to the up vector as possible while staying perpendicular to the local forward axis. The resulting transform is orthogonal, and the scale is preserved. Non-uniform scaling may not work correctly.

The target position cannot be the same as the node's position, the up vector cannot be Vector3.ZERO. Furthermore, the direction from the node's position to the target position cannot be parallel to the up vector, to avoid an unintended rotation around the local Z axis.

If use_model_front is true, the +Z axis (asset front) is treated as forward (implies +X is left) and points toward the target position. By default, the -Z axis (camera forward) is treated as forward (implies +X is right).

Note: This method fails if the node is not in the scene tree. If necessary, use look_at_from_position() instead.

---

void look_at_from_position(position: Vector3, target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false) 

Moves the node to the specified position, then rotates the node to point toward the target position, similar to look_at(). This operation is calculated in global space (relative to the world).

---

void orthonormalize() 

Orthonormalizes this node's basis. This method sets this node's scale to Vector3.ONE (or its negative counterpart), but preserves the position and rotation. See also Transform3D.orthonormalized().

---

void rotate(axis: Vector3, angle: float) 

Rotates this node's basis around the axis by the given angle, in radians. This operation is calculated in parent space (relative to the parent) and preserves the position.

---

void rotate_object_local(axis: Vector3, angle: float) 

Rotates this node's basis around the axis by the given angle, in radians. This operation is calculated in local space (relative to this node) and preserves the position.

---

void rotate_x(angle: float) 

Rotates this node's basis around the X axis by the given angle, in radians. This operation is calculated in parent space (relative to the parent) and preserves the position.

---

void rotate_y(angle: float) 

Rotates this node's basis around the Y axis by the given angle, in radians. This operation is calculated in parent space (relative to the parent) and preserves the position.

---

void rotate_z(angle: float) 

Rotates this node's basis around the Z axis by the given angle, in radians. This operation is calculated in parent space (relative to the parent) and preserves the position.

---

void scale_object_local(scale: Vector3) 

Scales this node's basis by the given scale factor. This operation is calculated in local space (relative to this node) and preserves the position.

---

void set_disable_scale(disable: bool) 

If true, this node's global_transform is automatically orthonormalized. This results in this node not appearing distorted, as if its global scale were set to Vector3.ONE (or its negative counterpart). See also is_scale_disabled() and orthonormalize().

Note: transform is not affected by this setting.

---

void set_identity() 

Sets this node's transform to Transform3D.IDENTITY, which resets all transformations in parent space (position, rotation, and scale).

---

void set_ignore_transform_notification(enabled: bool) 

If true, the node will not receive NOTIFICATION_TRANSFORM_CHANGED or NOTIFICATION_LOCAL_TRANSFORM_CHANGED.

It may useful to call this method when handling these notifications to prevent infinite recursion.

---

void set_notify_local_transform(enable: bool) 

If true, the node will receive NOTIFICATION_LOCAL_TRANSFORM_CHANGED whenever transform changes.

Note: Some 3D nodes such as CSGShape3D or CollisionShape3D automatically enable this to function correctly.

---

void set_notify_transform(enable: bool) 

If true, the node will receive NOTIFICATION_TRANSFORM_CHANGED whenever global_transform changes.

Note: Most 3D nodes such as VisualInstance3D or CollisionObject3D automatically enable this to function correctly.

Note: In the editor, nodes will propagate this notification to their children if a gizmo is attached (see add_gizmo()).

---

void set_subgizmo_selection(gizmo: Node3DGizmo, id: int, transform: Transform3D) 

Selects the gizmo's subgizmo with the given id and sets its transform. Only works in the editor.

Note: The gizmo object would typically be an instance of EditorNode3DGizmo, but the argument type is kept generic to avoid creating a dependency on editor classes in Node3D.

---

void show() 

Allows this node to be rendered. Equivalent to setting visible to true. This is the opposite of hide().

---

Vector3 to_global(local_point: Vector3) const 

Returns the local_point converted from this node's local space to global space. This is the opposite of to_local().

---

Vector3 to_local(global_point: Vector3) const 

Returns the global_point converted from global space to this node's local space. This is the opposite of to_global().

---

void translate(offset: Vector3) 

Adds the given translation offset to the node's position, in local space (relative to this node).

Note: Prefer using translate_object_local(), instead, as this method may be changed in a future release.

Note: Despite the naming convention, this operation is not calculated in parent space for compatibility reasons. To translate in parent space, add offset to the position (node_3d.position += offset).

---

void translate_object_local(offset: Vector3) 

Adds the given translation offset to the node's position, in local space (relative to this node).

---

void update_gizmos() 

Updates all the EditorNode3DGizmo objects attached to this node. Only works in the editor.
# OccluderInstance3D

Inherits: VisualInstance3D < Node3D < Node < Object

Provides occlusion culling for 3D nodes, which improves performance in closed areas.

## Description

Occlusion culling can improve rendering performance in closed/semi-open areas by hiding geometry that is occluded by other objects.

The occlusion culling system is mostly static. OccluderInstance3Ds can be moved or hidden at run-time, but doing so will trigger a background recomputation that can take several frames. It is recommended to only move OccluderInstance3Ds sporadically (e.g. for procedural generation purposes), rather than doing so every frame.

The occlusion culling system works by rendering the occluders on the CPU in parallel using Embree [https://www.embree.org/], drawing the result to a low-resolution buffer then using this to cull 3D nodes individually. In the 3D editor, you can preview the occlusion culling buffer by choosing Perspective > Display Advanced... > Occlusion Culling Buffer in the top-left corner of the 3D viewport. The occlusion culling buffer quality can be adjusted in the Project Settings.

Baking: Select an OccluderInstance3D node, then use the Bake Occluders button at the top of the 3D editor. Only opaque materials will be taken into account; transparent materials (alpha-blended or alpha-tested) will be ignored by the occluder generation.

Note: Occlusion culling is only effective if ProjectSettings.rendering/occlusion_culling/use_occlusion_culling is true. Enabling occlusion culling has a cost on the CPU. Only enable occlusion culling if you actually plan to use it. Large open scenes with few or no objects blocking the view will generally not benefit much from occlusion culling. Large open scenes generally benefit more from mesh LOD and visibility ranges (GeometryInstance3D.visibility_range_begin and GeometryInstance3D.visibility_range_end) compared to occlusion culling.

Note: Due to memory constraints, occlusion culling is not supported by default in Web export templates. It can be enabled by compiling custom Web export templates with module_raycast_enabled=yes.

## Tutorials

- Occlusion culling

## Properties

int | bake_mask | 4294967295
float | bake_simplification_distance | 0.1
Occluder3D | occluder |

## Methods

bool | get_bake_mask_value(layer_number: int) const
void | set_bake_mask_value(layer_number: int, value: bool)

---

## Property Descriptions

int bake_mask = 4294967295 

- void set_bake_mask(value: int)
- int get_bake_mask()

The visual layers to account for when baking for occluders. Only MeshInstance3Ds whose VisualInstance3D.layers match with this bake_mask will be included in the generated occluder mesh. By default, all objects with opaque materials are taken into account for the occluder baking.

To improve performance and avoid artifacts, it is recommended to exclude dynamic objects, small objects and fixtures from the baking process by moving them to a separate visual layer and excluding this layer in bake_mask.

---

float bake_simplification_distance = 0.1 

- void set_bake_simplification_distance(value: float)
- float get_bake_simplification_distance()

The simplification distance to use for simplifying the generated occluder polygon (in 3D units). Higher values result in a less detailed occluder mesh, which improves performance but reduces culling accuracy.

The occluder geometry is rendered on the CPU, so it is important to keep its geometry as simple as possible. Since the buffer is rendered at a low resolution, less detailed occluder meshes generally still work well. The default value is fairly aggressive, so you may have to decrease it if you run into false negatives (objects being occluded even though they are visible by the camera). A value of 0.01 will act conservatively, and will keep geometry perceptually unaffected in the occlusion culling buffer. Depending on the scene, a value of 0.01 may still simplify the mesh noticeably compared to disabling simplification entirely.

Setting this to 0.0 disables simplification entirely, but vertices in the exact same position will still be merged. The mesh will also be re-indexed to reduce both the number of vertices and indices.

Note: This uses the meshoptimizer [https://meshoptimizer.org/] library under the hood, similar to LOD generation.

---

Occluder3D occluder 

- void set_occluder(value: Occluder3D)
- Occluder3D get_occluder()

The occluder resource for this OccluderInstance3D. You can generate an occluder resource by selecting an OccluderInstance3D node then using the Bake Occluders button at the top of the editor.

You can also draw your own 2D occluder polygon by adding a new PolygonOccluder3D resource to the occluder property in the Inspector.

Alternatively, you can select a primitive occluder to use: QuadOccluder3D, BoxOccluder3D or SphereOccluder3D.

---

## Method Descriptions

bool get_bake_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the bake_mask is enabled, given a layer_number between 1 and 32.

---

void set_bake_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the bake_mask, given a layer_number between 1 and 32.
# OmniLight3D

Inherits: Light3D < VisualInstance3D < Node3D < Node < Object

Omnidirectional light, such as a light bulb or a candle.

## Description

An Omnidirectional light is a type of Light3D that emits light in all directions. The light is attenuated by distance and this attenuation can be configured by changing its energy, radius, and attenuation parameters.

Note: When using the Mobile rendering method, only 8 omni lights can be displayed on each mesh resource. Attempting to display more than 8 omni lights on a single mesh resource will result in omni lights flickering in and out as the camera moves. When using the Compatibility rendering method, only 8 omni lights can be displayed on each mesh resource by default, but this can be increased by adjusting ProjectSettings.rendering/limits/opengl/max_lights_per_object.

Note: When using the Mobile or Compatibility rendering methods, omni lights will only correctly affect meshes whose visibility AABB intersects with the light's AABB. If using a shader to deform the mesh in a way that makes it go outside its AABB, GeometryInstance3D.extra_cull_margin must be increased on the mesh. Otherwise, the light may not be visible on the mesh.

## Tutorials

- 3D lights and shadows
- Faking global illumination

## Properties

float | light_specular | 0.5 (overrides Light3D)
float | omni_attenuation | 1.0
float | omni_range | 5.0
ShadowMode | omni_shadow_mode | 1
float | shadow_normal_bias | 1.0 (overrides Light3D)

---

## Enumerations

enum ShadowMode
ShadowMode SHADOW_DUAL_PARABOLOID = 0

Shadows are rendered to a dual-paraboloid texture. Faster than SHADOW_CUBE, but lower-quality.

ShadowMode SHADOW_CUBE = 1

Shadows are rendered to a cubemap. Slower than SHADOW_DUAL_PARABOLOID, but higher-quality.

---

## Property Descriptions

float omni_attenuation = 1.0 

- void set_param(value: float)
- float get_param()

Controls the distance attenuation function for omnilights.

A value of 0.0 will maintain a constant brightness through most of the range, but smoothly attenuate the light at the edge of the range. Use a value of 2.0 for physically accurate lights as it results in the proper inverse square attenutation.

Note: Setting attenuation to 2.0 or higher may result in distant objects receiving minimal light, even within range. For example, with a range of 4096, an object at 100 units is attenuated by a factor of 0.0001. With a default brightness of 1, the light would not be visible at that distance.

Note: Using negative or values higher than 10.0 may lead to unexpected results.

---

float omni_range = 5.0 

- void set_param(value: float)
- float get_param()

The light's radius. Note that the effectively lit area may appear to be smaller depending on the omni_attenuation in use. No matter the omni_attenuation in use, the light will never reach anything outside this radius.

Note: omni_range is not affected by Node3D.scale (the light's scale or its parent's scale).

---

ShadowMode omni_shadow_mode = 1 

- void set_shadow_mode(value: ShadowMode)
- ShadowMode get_shadow_mode()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# OpenXRBindingModifierEditor

Inherits: PanelContainer < Container < Control < CanvasItem < Node < Object

Binding modifier editor.

## Description

This is the default binding modifier editor used in the OpenXR action map.

## Methods

OpenXRBindingModifier | get_binding_modifier() const
void | setup(action_map: OpenXRActionMap, binding_modifier: OpenXRBindingModifier)

---

## Signals

binding_modifier_removed(binding_modifier_editor: Object) 

Signal emitted when the user presses the delete binding modifier button for this modifier.

---

## Method Descriptions

OpenXRBindingModifier get_binding_modifier() const 

Returns the OpenXRBindingModifier currently being edited.

---

void setup(action_map: OpenXRActionMap, binding_modifier: OpenXRBindingModifier) 

Setup this editor for the provided action_map and binding_modifier.
# OpenXRCompositionLayer

Experimental: This class may be changed or removed in future versions.

Inherits: Node3D < Node < Object

Inherited By: OpenXRCompositionLayerCylinder, OpenXRCompositionLayerEquirect, OpenXRCompositionLayerQuad

The parent class of all OpenXR composition layer nodes.

## Description

Composition layers allow 2D viewports to be displayed inside of the headset by the XR compositor through special projections that retain their quality. This allows for rendering clear text while keeping the layer at a native resolution.

Note: If the OpenXR runtime doesn't support the given composition layer type, a fallback mesh can be generated with a ViewportTexture, in order to emulate the composition layer.

## Properties

bool | alpha_blend | false
Vector2i | android_surface_size | Vector2i(1024, 1024)
bool | enable_hole_punch | false
EyeVisibility | eye_visibility | 0
SubViewport | layer_viewport |
bool | protected_content | false
int | sort_order | 1
Swizzle | swapchain_state_alpha_swizzle | 3
Swizzle | swapchain_state_blue_swizzle | 2
Color | swapchain_state_border_color | Color(0, 0, 0, 0)
Swizzle | swapchain_state_green_swizzle | 1
Wrap | swapchain_state_horizontal_wrap | 0
Filter | swapchain_state_mag_filter | 1
float | swapchain_state_max_anisotropy | 1.0
Filter | swapchain_state_min_filter | 1
MipmapMode | swapchain_state_mipmap_mode | 2
Swizzle | swapchain_state_red_swizzle | 0
Wrap | swapchain_state_vertical_wrap | 0
bool | use_android_surface | false

## Methods

JavaObject | get_android_surface()
Vector2 | intersects_ray(origin: Vector3, direction: Vector3) const
bool | is_natively_supported() const

---

## Enumerations

enum Filter
Filter FILTER_NEAREST = 0

Perform nearest-neighbor filtering when sampling the texture.

Filter FILTER_LINEAR = 1

Perform linear filtering when sampling the texture.

Filter FILTER_CUBIC = 2

Perform cubic filtering when sampling the texture.

---

enum MipmapMode
MipmapMode MIPMAP_MODE_DISABLED = 0

Disable mipmapping.

Note: Mipmapping can only be disabled in the Compatibility renderer.

MipmapMode MIPMAP_MODE_NEAREST = 1

Use the mipmap of the nearest resolution.

MipmapMode MIPMAP_MODE_LINEAR = 2

Use linear interpolation of the two mipmaps of the nearest resolution.

---

enum Wrap
Wrap WRAP_CLAMP_TO_BORDER = 0

Clamp the texture to its specified border color.

Wrap WRAP_CLAMP_TO_EDGE = 1

Clamp the texture to its edge color.

Wrap WRAP_REPEAT = 2

Repeat the texture infinitely.

Wrap WRAP_MIRRORED_REPEAT = 3

Repeat the texture infinitely, mirroring it on each repeat.

Wrap WRAP_MIRROR_CLAMP_TO_EDGE = 4

Mirror the texture once and then clamp the texture to its edge color.

Note: This wrap mode is not available in the Compatibility renderer.

---

enum Swizzle
Swizzle SWIZZLE_RED = 0

Maps a color channel to the value of the red channel.

Swizzle SWIZZLE_GREEN = 1

Maps a color channel to the value of the green channel.

Swizzle SWIZZLE_BLUE = 2

Maps a color channel to the value of the blue channel.

Swizzle SWIZZLE_ALPHA = 3

Maps a color channel to the value of the alpha channel.

Swizzle SWIZZLE_ZERO = 4

Maps a color channel to the value of zero.

Swizzle SWIZZLE_ONE = 5

Maps a color channel to the value of one.

---

enum EyeVisibility
EyeVisibility EYE_VISIBILITY_BOTH = 0

The layer is visible to both the left and right eyes.

EyeVisibility EYE_VISIBILITY_LEFT = 1

The layer is visible only to the left eye.

EyeVisibility EYE_VISIBILITY_RIGHT = 2

The layer is visible only to the right eye.

---

## Property Descriptions

bool alpha_blend = false 

- void set_alpha_blend(value: bool)
- bool get_alpha_blend()

Enables the blending the layer using its alpha channel.

Can be combined with Viewport.transparent_bg to give the layer a transparent background.

---

Vector2i android_surface_size = Vector2i(1024, 1024) 

- void set_android_surface_size(value: Vector2i)
- Vector2i get_android_surface_size()

The size of the Android surface to create if use_android_surface is enabled.

---

bool enable_hole_punch = false 

- void set_enable_hole_punch(value: bool)
- bool get_enable_hole_punch()

Enables a technique called "hole punching", which allows putting the composition layer behind the main projection layer (i.e. setting sort_order to a negative value) while "punching a hole" through everything rendered by Godot so that the layer is still visible.

This can be used to create the illusion that the composition layer exists in the same 3D space as everything rendered by Godot, allowing objects to appear to pass both behind or in front of the composition layer.

---

EyeVisibility eye_visibility = 0 

- void set_eye_visibility(value: EyeVisibility)
- EyeVisibility get_eye_visibility()

The eye(s) the composition layer is visible to.

Note: Not all composition layer types or runtimes support restricting visibility to a single eye.

---

SubViewport layer_viewport 

- void set_layer_viewport(value: SubViewport)
- SubViewport get_layer_viewport()

The SubViewport to render on the composition layer.

---

bool protected_content = false 

- void set_protected_content(value: bool)
- bool is_protected_content()

If enabled, the OpenXR swapchain will be created with the XR_SWAPCHAIN_CREATE_PROTECTED_CONTENT_BIT flag, which will protect its contents from CPU access.

When used with an Android Surface, this may allow DRM content to be presented, and will only take effect when the Surface is first created; later changes to this property will have no effect.

---

int sort_order = 1 

- void set_sort_order(value: int)
- int get_sort_order()

The sort order for this composition layer. Higher numbers will be shown in front of lower numbers.

Note: This will have no effect if a fallback mesh is being used.

---

Swizzle swapchain_state_alpha_swizzle = 3 

- void set_alpha_swizzle(value: Swizzle)
- Swizzle get_alpha_swizzle()

The swizzle value for the alpha channel of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Swizzle swapchain_state_blue_swizzle = 2 

- void set_blue_swizzle(value: Swizzle)
- Swizzle get_blue_swizzle()

The swizzle value for the blue channel of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Color swapchain_state_border_color = Color(0, 0, 0, 0) 

- void set_border_color(value: Color)
- Color get_border_color()

The border color of the swapchain state that is used when the wrap mode clamps to the border.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Swizzle swapchain_state_green_swizzle = 1 

- void set_green_swizzle(value: Swizzle)
- Swizzle get_green_swizzle()

The swizzle value for the green channel of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Wrap swapchain_state_horizontal_wrap = 0 

- void set_horizontal_wrap(value: Wrap)
- Wrap get_horizontal_wrap()

The horizontal wrap mode of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Filter swapchain_state_mag_filter = 1 

- void set_mag_filter(value: Filter)
- Filter get_mag_filter()

The magnification filter of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

float swapchain_state_max_anisotropy = 1.0 

- void set_max_anisotropy(value: float)
- float get_max_anisotropy()

The max anisotropy of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Filter swapchain_state_min_filter = 1 

- void set_min_filter(value: Filter)
- Filter get_min_filter()

The minification filter of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

MipmapMode swapchain_state_mipmap_mode = 2 

- void set_mipmap_mode(value: MipmapMode)
- MipmapMode get_mipmap_mode()

The mipmap mode of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Swizzle swapchain_state_red_swizzle = 0 

- void set_red_swizzle(value: Swizzle)
- Swizzle get_red_swizzle()

The swizzle value for the red channel of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

Wrap swapchain_state_vertical_wrap = 0 

- void set_vertical_wrap(value: Wrap)
- Wrap get_vertical_wrap()

The vertical wrap mode of the swapchain state.

Note: This property only has an effect on devices that support the OpenXR XR_FB_swapchain_update_state OpenGLES/Vulkan extensions.

---

bool use_android_surface = false 

- void set_use_android_surface(value: bool)
- bool get_use_android_surface()

If enabled, an Android surface will be created (with the dimensions from android_surface_size) which will provide the 2D content for the composition layer, rather than using layer_viewport.

See get_android_surface() for information about how to get the surface so that your application can draw to it.

Note: This will only work in Android builds.

---

## Method Descriptions

JavaObject get_android_surface() 

Returns a JavaObject representing an android.view.Surface if use_android_surface is enabled and OpenXR has created the surface. Otherwise, this will return null.

Note: The surface can only be created during an active OpenXR session. So, if use_android_surface is enabled outside of an OpenXR session, it won't be created until a new session fully starts.

---

Vector2 intersects_ray(origin: Vector3, direction: Vector3) const 

Returns UV coordinates where the given ray intersects with the composition layer. origin and direction must be in global space.

Returns Vector2(-1.0, -1.0) if the ray doesn't intersect.

---

bool is_natively_supported() const 

Returns true if the OpenXR runtime natively supports this composition layer type.

Note: This will only return an accurate result after the OpenXR session has started.
# OpenXRCompositionLayerCylinder

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRCompositionLayer < Node3D < Node < Object

An OpenXR composition layer that is rendered as an internal slice of a cylinder.

## Description

An OpenXR composition layer that allows rendering a SubViewport on an internal slice of a cylinder.

## Properties

float | aspect_ratio | 1.0
float | central_angle | 1.5707964
int | fallback_segments | 10
float | radius | 1.0

---

## Property Descriptions

float aspect_ratio = 1.0 

- void set_aspect_ratio(value: float)
- float get_aspect_ratio()

The aspect ratio of the slice. Used to set the height relative to the width.

---

float central_angle = 1.5707964 

- void set_central_angle(value: float)
- float get_central_angle()

The central angle of the cylinder. Used to set the width.

---

int fallback_segments = 10 

- void set_fallback_segments(value: int)
- int get_fallback_segments()

The number of segments to use in the fallback mesh.

---

float radius = 1.0 

- void set_radius(value: float)
- float get_radius()

The radius of the cylinder.
# OpenXRCompositionLayerEquirect

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRCompositionLayer < Node3D < Node < Object

An OpenXR composition layer that is rendered as an internal slice of a sphere.

## Description

An OpenXR composition layer that allows rendering a SubViewport on an internal slice of a sphere.

## Properties

float | central_horizontal_angle | 1.5707964
int | fallback_segments | 10
float | lower_vertical_angle | 0.7853982
float | radius | 1.0
float | upper_vertical_angle | 0.7853982

---

## Property Descriptions

float central_horizontal_angle = 1.5707964 

- void set_central_horizontal_angle(value: float)
- float get_central_horizontal_angle()

The central horizontal angle of the sphere. Used to set the width.

---

int fallback_segments = 10 

- void set_fallback_segments(value: int)
- int get_fallback_segments()

The number of segments to use in the fallback mesh.

---

float lower_vertical_angle = 0.7853982 

- void set_lower_vertical_angle(value: float)
- float get_lower_vertical_angle()

The lower vertical angle of the sphere. Used (together with upper_vertical_angle) to set the height.

---

float radius = 1.0 

- void set_radius(value: float)
- float get_radius()

The radius of the sphere.

---

float upper_vertical_angle = 0.7853982 

- void set_upper_vertical_angle(value: float)
- float get_upper_vertical_angle()

The upper vertical angle of the sphere. Used (together with lower_vertical_angle) to set the height.
