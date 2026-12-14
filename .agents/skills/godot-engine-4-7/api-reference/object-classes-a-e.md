# AccessibilityServer

Inherits: Object

A server interface for screen reader support.

## Methods

RID | create_element(window_id: int, role: AccessibilityRole)
RID | create_sub_element(parent_rid: RID, role: AccessibilityRole, insert_pos: int = -1)
RID | create_sub_text_edit_elements(parent_rid: RID, shaped_text: RID, min_height: float, insert_pos: int = -1, is_last_line: bool = false)
Variant | element_get_meta(id: RID) const
void | element_set_meta(id: RID, meta: Variant)
void | free_element(id: RID)
RID | get_window_root(window_id: int) const
bool | has_element(id: RID) const
bool | is_supported() const
void | set_window_focused(window_id: int, focused: bool)
void | set_window_rect(window_id: int, rect_out: Rect2, rect_in: Rect2)
void | update_add_action(id: RID, action: AccessibilityAction, callable: Callable)
void | update_add_child(id: RID, child_id: RID)
void | update_add_custom_action(id: RID, action_id: int, action_description: String)
void | update_add_related_controls(id: RID, related_id: RID)
void | update_add_related_described_by(id: RID, related_id: RID)
void | update_add_related_details(id: RID, related_id: RID)
void | update_add_related_flow_to(id: RID, related_id: RID)
void | update_add_related_labeled_by(id: RID, related_id: RID)
void | update_add_related_radio_group(id: RID, related_id: RID)
void | update_set_active_descendant(id: RID, other_id: RID)
void | update_set_background_color(id: RID, color: Color)
void | update_set_bounds(id: RID, rect: Rect2)
void | update_set_braille_label(id: RID, name: String)
void | update_set_braille_role_description(id: RID, description: String)
void | update_set_checked(id: RID, checekd: bool)
void | update_set_classname(id: RID, classname: String)
void | update_set_color_value(id: RID, color: Color)
void | update_set_description(id: RID, description: String)
void | update_set_error_message(id: RID, other_id: RID)
void | update_set_extra_info(id: RID, name: String)
void | update_set_flag(id: RID, flag: AccessibilityFlags, value: bool)
void | update_set_focus(id: RID)
void | update_set_foreground_color(id: RID, color: Color)
void | update_set_in_page_link_target(id: RID, other_id: RID)
void | update_set_language(id: RID, language: String)
void | update_set_list_item_count(id: RID, size: int)
void | update_set_list_item_expanded(id: RID, expanded: bool)
void | update_set_list_item_index(id: RID, index: int)
void | update_set_list_item_level(id: RID, level: int)
void | update_set_list_item_selected(id: RID, selected: bool)
void | update_set_list_orientation(id: RID, vertical: bool)
void | update_set_live(id: RID, live: AccessibilityLiveMode)
void | update_set_member_of(id: RID, group_id: RID)
void | update_set_name(id: RID, name: String)
void | update_set_next_on_line(id: RID, other_id: RID)
void | update_set_num_jump(id: RID, jump: float)
void | update_set_num_range(id: RID, min: float, max: float)
void | update_set_num_step(id: RID, step: float)
void | update_set_num_value(id: RID, position: float)
void | update_set_placeholder(id: RID, placeholder: String)
void | update_set_popup_type(id: RID, popup: AccessibilityPopupType)
void | update_set_previous_on_line(id: RID, other_id: RID)
void | update_set_role(id: RID, role: AccessibilityRole)
void | update_set_role_description(id: RID, description: String)
void | update_set_scroll_x(id: RID, position: float)
void | update_set_scroll_x_range(id: RID, min: float, max: float)
void | update_set_scroll_y(id: RID, position: float)
void | update_set_scroll_y_range(id: RID, min: float, max: float)
void | update_set_shortcut(id: RID, shortcut: String)
void | update_set_state_description(id: RID, description: String)
void | update_set_table_cell_position(id: RID, row_index: int, column_index: int)
void | update_set_table_cell_span(id: RID, row_span: int, column_span: int)
void | update_set_table_column_count(id: RID, count: int)
void | update_set_table_column_index(id: RID, index: int)
void | update_set_table_row_count(id: RID, count: int)
void | update_set_table_row_index(id: RID, index: int)
void | update_set_text_align(id: RID, align: HorizontalAlignment)
void | update_set_text_decorations(id: RID, underline: bool, strikethrough: bool, overline: bool, color: Color = Color(0, 0, 0, 1))
void | update_set_text_orientation(id: RID, vertical: bool)
void | update_set_text_selection(id: RID, text_start_id: RID, start_char: int, text_end_id: RID, end_char: int)
void | update_set_tooltip(id: RID, tooltip: String)
void | update_set_transform(id: RID, transform: Transform2D)
void | update_set_url(id: RID, url: String)
void | update_set_value(id: RID, value: String)

---

## Enumerations

enum AccessibilityRole
AccessibilityRole ROLE_UNKNOWN = 0

Unknown or custom role.

AccessibilityRole ROLE_DEFAULT_BUTTON = 1

Default dialog button element.

AccessibilityRole ROLE_AUDIO = 2

Audio player element.

AccessibilityRole ROLE_VIDEO = 3

Video player element.

AccessibilityRole ROLE_STATIC_TEXT = 4

Non-editable text label.

AccessibilityRole ROLE_CONTAINER = 5

Container element. Elements with this role are used for internal structure and ignored by screen readers.

AccessibilityRole ROLE_PANEL = 6

Panel container element.

AccessibilityRole ROLE_BUTTON = 7

Button element.

AccessibilityRole ROLE_LINK = 8

Link element.

AccessibilityRole ROLE_CHECK_BOX = 9

Check box element.

AccessibilityRole ROLE_RADIO_BUTTON = 10

Radio button element.

AccessibilityRole ROLE_CHECK_BUTTON = 11

Check button element.

AccessibilityRole ROLE_SCROLL_BAR = 12

Scroll bar element.

AccessibilityRole ROLE_SCROLL_VIEW = 13

Scroll container element.

AccessibilityRole ROLE_SPLITTER = 14

Container splitter handle element.

AccessibilityRole ROLE_SLIDER = 15

Slider element.

AccessibilityRole ROLE_SPIN_BUTTON = 16

Spin box element.

AccessibilityRole ROLE_PROGRESS_INDICATOR = 17

Progress indicator element.

AccessibilityRole ROLE_TEXT_FIELD = 18

Editable text field element.

AccessibilityRole ROLE_MULTILINE_TEXT_FIELD = 19

Multiline editable text field element.

AccessibilityRole ROLE_COLOR_PICKER = 20

Color picker element.

AccessibilityRole ROLE_TABLE = 21

Table element.

AccessibilityRole ROLE_CELL = 22

Table/tree cell element.

AccessibilityRole ROLE_ROW = 23

Table/tree row element.

AccessibilityRole ROLE_ROW_GROUP = 24

Table/tree row group element.

AccessibilityRole ROLE_ROW_HEADER = 25

Table/tree row header element.

AccessibilityRole ROLE_COLUMN_HEADER = 26

Table/tree column header element.

AccessibilityRole ROLE_TREE = 27

Tree view element.

AccessibilityRole ROLE_TREE_ITEM = 28

Tree view item element.

AccessibilityRole ROLE_LIST = 29

List element.

AccessibilityRole ROLE_LIST_ITEM = 30

List item element.

AccessibilityRole ROLE_LIST_BOX = 31

List view element.

AccessibilityRole ROLE_LIST_BOX_OPTION = 32

List view item element.

AccessibilityRole ROLE_TAB_BAR = 33

Tab bar element.

AccessibilityRole ROLE_TAB = 34

Tab bar item element.

AccessibilityRole ROLE_TAB_PANEL = 35

Tab panel element.

AccessibilityRole ROLE_MENU_BAR = 36

Menu bar element.

AccessibilityRole ROLE_MENU = 37

Popup menu element.

AccessibilityRole ROLE_MENU_ITEM = 38

Popup menu item element.

AccessibilityRole ROLE_MENU_ITEM_CHECK_BOX = 39

Popup menu check button item element.

AccessibilityRole ROLE_MENU_ITEM_RADIO = 40

Popup menu radio button item element.

AccessibilityRole ROLE_IMAGE = 41

Image element.

AccessibilityRole ROLE_WINDOW = 42

Window element.

AccessibilityRole ROLE_TITLE_BAR = 43

Embedded window title bar element.

AccessibilityRole ROLE_DIALOG = 44

Dialog window element.

AccessibilityRole ROLE_TOOLTIP = 45

Tooltip element.

AccessibilityRole ROLE_REGION = 46

Region/landmark element. Screen readers can navigate between regions using landmark navigation.

AccessibilityRole ROLE_TEXT_RUN = 47

Unifor text run.

Note: This role is used for internal text elements, and should not be assigned to nodes.

---

enum AccessibilityPopupType
AccessibilityPopupType POPUP_MENU = 0

Popup menu.

AccessibilityPopupType POPUP_LIST = 1

Popup list.

AccessibilityPopupType POPUP_TREE = 2

Popup tree view.

AccessibilityPopupType POPUP_DIALOG = 3

Popup dialog.

---

enum AccessibilityFlags
AccessibilityFlags FLAG_HIDDEN = 0

Element is hidden for accessibility tools.

AccessibilityFlags FLAG_MULTISELECTABLE = 1

Element supports multiple item selection.

AccessibilityFlags FLAG_REQUIRED = 2

Element require user input.

AccessibilityFlags FLAG_VISITED = 3

Element is a visited link.

AccessibilityFlags FLAG_BUSY = 4

Element content is not ready (e.g. loading).

AccessibilityFlags FLAG_MODAL = 5

Element is modal window.

AccessibilityFlags FLAG_TOUCH_PASSTHROUGH = 6

Element allows touches to be passed through when a screen reader is in touch exploration mode.

AccessibilityFlags FLAG_READONLY = 7

Element is text field with selectable but read-only text.

AccessibilityFlags FLAG_DISABLED = 8

Element is disabled.

AccessibilityFlags FLAG_CLIPS_CHILDREN = 9

Element clips children.

---

enum AccessibilityAction
AccessibilityAction ACTION_CLICK = 0

Single click action, callback argument is not set.

AccessibilityAction ACTION_FOCUS = 1

Focus action, callback argument is not set.

AccessibilityAction ACTION_BLUR = 2

Blur action, callback argument is not set.

AccessibilityAction ACTION_COLLAPSE = 3

Collapse action, callback argument is not set.

AccessibilityAction ACTION_EXPAND = 4

Expand action, callback argument is not set.

AccessibilityAction ACTION_DECREMENT = 5

Decrement action, callback argument is not set.

AccessibilityAction ACTION_INCREMENT = 6

Increment action, callback argument is not set.

AccessibilityAction ACTION_HIDE_TOOLTIP = 7

Hide tooltip action, callback argument is not set.

AccessibilityAction ACTION_SHOW_TOOLTIP = 8

Show tooltip action, callback argument is not set.

AccessibilityAction ACTION_SET_TEXT_SELECTION = 9

Set text selection action, callback argument is set to Dictionary with the following keys:

- "start_element" accessibility element of the selection start.
- "start_char" character offset relative to the accessibility element of the selection start.
- "end_element" accessibility element of the selection end.
- "end_char" character offset relative to the accessibility element of the selection end.

AccessibilityAction ACTION_REPLACE_SELECTED_TEXT = 10

Replace text action, callback argument is set to String with the replacement text.

AccessibilityAction ACTION_SCROLL_BACKWARD = 11

Scroll backward action, callback argument is not set.

AccessibilityAction ACTION_SCROLL_DOWN = 12

Scroll down action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_FORWARD = 13

Scroll forward action, callback argument is not set.

AccessibilityAction ACTION_SCROLL_LEFT = 14

Scroll left action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_RIGHT = 15

Scroll right action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_UP = 16

Scroll up action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_INTO_VIEW = 17

Scroll into view action, callback argument is set to AccessibilityScrollHint.

AccessibilityAction ACTION_SCROLL_TO_POINT = 18

Scroll to point action, callback argument is set to Vector2 with the relative point coordinates.

AccessibilityAction ACTION_SET_SCROLL_OFFSET = 19

Set scroll offset action, callback argument is set to Vector2 with the scroll offset.

AccessibilityAction ACTION_SET_VALUE = 20

Set value action, callback argument is set to String or number with the new value.

AccessibilityAction ACTION_SHOW_CONTEXT_MENU = 21

Show context menu action, callback argument is not set.

AccessibilityAction ACTION_CUSTOM = 22

Custom action, callback argument is set to the integer action ID.

---

enum AccessibilityLiveMode
AccessibilityLiveMode LIVE_OFF = 0

Indicates that updates to the live region should not be presented.

AccessibilityLiveMode LIVE_POLITE = 1

Indicates that updates to the live region should be presented at the next opportunity (for example at the end of speaking the current sentence).

AccessibilityLiveMode LIVE_ASSERTIVE = 2

Indicates that updates to the live region have the highest priority and should be presented immediately.

---

enum AccessibilityScrollUnit
AccessibilityScrollUnit SCROLL_UNIT_ITEM = 0

The amount by which to scroll. A single item of a list, line of text.

AccessibilityScrollUnit SCROLL_UNIT_PAGE = 1

The amount by which to scroll. A single page.

---

enum AccessibilityScrollHint
AccessibilityScrollHint SCROLL_HINT_TOP_LEFT = 0

A preferred position for the node scrolled into view. Top-left edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_BOTTOM_RIGHT = 1

A preferred position for the node scrolled into view. Bottom-right edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_TOP_EDGE = 2

A preferred position for the node scrolled into view. Top edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_BOTTOM_EDGE = 3

A preferred position for the node scrolled into view. Bottom edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_LEFT_EDGE = 4

A preferred position for the node scrolled into view. Left edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_RIGHT_EDGE = 5

A preferred position for the node scrolled into view. Right edge of the scroll container.

---

## Method Descriptions

RID create_element(window_id: int, role: AccessibilityRole) 

Creates a new, empty accessibility element resource.

Note: An accessibility element is created and freed automatically for each Node. In general, this function should not be called manually.

---

RID create_sub_element(parent_rid: RID, role: AccessibilityRole, insert_pos: int = -1) 

Creates a new, empty accessibility sub-element resource. Sub-elements can be used to provide accessibility information for objects which are not Nodes, such as list items, table cells, or menu items. Sub-elements are freed automatically when the parent element is freed, or can be freed early using the free_element() method.

---

RID create_sub_text_edit_elements(parent_rid: RID, shaped_text: RID, min_height: float, insert_pos: int = -1, is_last_line: bool = false) 

Creates a new, empty accessibility sub-element from the shaped text buffer. Sub-elements are freed automatically when the parent element is freed, or can be freed early using the free_element() method.

If is_last_line is true, no trailing newline is appended to the text content. Set to true for the last line in multi-line text fields and for single-line text fields.

---

Variant element_get_meta(id: RID) const 

Returns the metadata of the accessibility element id.

---

void element_set_meta(id: RID, meta: Variant) 

Sets the metadata of the accessibility element id to meta.

---

void free_element(id: RID) 

Frees the accessibility element id created by create_element(), create_sub_element(), or create_sub_text_edit_elements().

---

RID get_window_root(window_id: int) const 

Returns the main accessibility element of the OS native window.

---

bool has_element(id: RID) const 

Returns true if id is a valid accessibility element.

---

bool is_supported() const 

Returns true if screen reader is support by this implementation.

---

void set_window_focused(window_id: int, focused: bool) 

Sets the window focused state for assistive apps.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Advanced users only! Window objects call this method automatically.

---

void set_window_rect(window_id: int, rect_out: Rect2, rect_in: Rect2) 

Sets window outer (with decorations) and inner (without decorations) bounds for assistive apps.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Advanced users only! Window objects call this method automatically.

---

void update_add_action(id: RID, action: AccessibilityAction, callable: Callable) 

Adds a callback for the accessibility action (action which can be performed by using a special screen reader command or buttons on the Braille display), and marks this action as supported. The action callback receives one Variant argument, which value depends on action type.

---

void update_add_child(id: RID, child_id: RID) 

Adds a child accessibility element.

Note: Node children and sub-elements are added to the child list automatically.

---

void update_add_custom_action(id: RID, action_id: int, action_description: String) 

Adds support for a custom accessibility action. action_id is passed as an argument to the callback of ACTION_CUSTOM action.

---

void update_add_related_controls(id: RID, related_id: RID) 

Adds an element that is controlled by this element.

---

void update_add_related_described_by(id: RID, related_id: RID) 

Adds an element that describes this element.

---

void update_add_related_details(id: RID, related_id: RID) 

Adds an element that details this element.

---

void update_add_related_flow_to(id: RID, related_id: RID) 

Adds an element that this element flow into.

---

void update_add_related_labeled_by(id: RID, related_id: RID) 

Adds an element that labels this element.

---

void update_add_related_radio_group(id: RID, related_id: RID) 

Adds an element that is part of the same radio group.

Note: This method should be called on each element of the group, using all other elements as related_id.

---

void update_set_active_descendant(id: RID, other_id: RID) 

Adds an element that is an active descendant of this element.

---

void update_set_background_color(id: RID, color: Color) 

Sets element background color.

---

void update_set_bounds(id: RID, rect: Rect2) 

Sets element bounding box, relative to the node position.

---

void update_set_braille_label(id: RID, name: String) 

Sets element accessibility label for Braille display.

---

void update_set_braille_role_description(id: RID, description: String) 

Sets element accessibility role description for Braille display.

---

void update_set_checked(id: RID, checekd: bool) 

Sets element checked state.

---

void update_set_classname(id: RID, classname: String) 

Sets element class name.

---

void update_set_color_value(id: RID, color: Color) 

Sets element color value.

---

void update_set_description(id: RID, description: String) 

Sets element accessibility description.

---

void update_set_error_message(id: RID, other_id: RID) 

Sets an element which contains an error message for this element.

---

void update_set_extra_info(id: RID, name: String) 

Sets element accessibility extra information added to the element name.

---

void update_set_flag(id: RID, flag: AccessibilityFlags, value: bool) 

Sets element flag.

---

void update_set_focus(id: RID) 

Sets currently focused element.

---

void update_set_foreground_color(id: RID, color: Color) 

Sets element foreground color.

---

void update_set_in_page_link_target(id: RID, other_id: RID) 

Sets target element for the link.

---

void update_set_language(id: RID, language: String) 

Sets element text language.

---

void update_set_list_item_count(id: RID, size: int) 

Sets number of items in the list.

---

void update_set_list_item_expanded(id: RID, expanded: bool) 

Sets list/tree item expanded status.

---

void update_set_list_item_index(id: RID, index: int) 

Sets the position of the element in the list.

---

void update_set_list_item_level(id: RID, level: int) 

Sets the hierarchical level of the element in the list.

---

void update_set_list_item_selected(id: RID, selected: bool) 

Sets list/tree item selected status.

---

void update_set_list_orientation(id: RID, vertical: bool) 

Sets the orientation of the list elements.

---

void update_set_live(id: RID, live: AccessibilityLiveMode) 

Sets the priority of the live region updates.

---

void update_set_member_of(id: RID, group_id: RID) 

Sets the element to be a member of the group.

---

void update_set_name(id: RID, name: String) 

Sets element accessibility name.

---

void update_set_next_on_line(id: RID, other_id: RID) 

Sets next element on the line.

---

void update_set_num_jump(id: RID, jump: float) 

Sets numeric value jump.

---

void update_set_num_range(id: RID, min: float, max: float) 

Sets numeric value range.

---

void update_set_num_step(id: RID, step: float) 

Sets numeric value step.

---

void update_set_num_value(id: RID, position: float) 

Sets numeric value.

---

void update_set_placeholder(id: RID, placeholder: String) 

Sets placeholder text.

---

void update_set_popup_type(id: RID, popup: AccessibilityPopupType) 

Sets popup type for popup buttons.

---

void update_set_previous_on_line(id: RID, other_id: RID) 

Sets previous element on the line.

---

void update_set_role(id: RID, role: AccessibilityRole) 

Sets element accessibility role.

---

void update_set_role_description(id: RID, description: String) 

Sets element accessibility role description text.

---

void update_set_scroll_x(id: RID, position: float) 

Sets scroll bar x position.

---

void update_set_scroll_x_range(id: RID, min: float, max: float) 

Sets scroll bar x range.

---

void update_set_scroll_y(id: RID, position: float) 

Sets scroll bar y position.

---

void update_set_scroll_y_range(id: RID, min: float, max: float) 

Sets scroll bar y range.

---

void update_set_shortcut(id: RID, shortcut: String) 

Sets the list of keyboard shortcuts used by element.

---

void update_set_state_description(id: RID, description: String) 

Sets human-readable description of the current checked state.

---

void update_set_table_cell_position(id: RID, row_index: int, column_index: int) 

Sets cell position in the table.

---

void update_set_table_cell_span(id: RID, row_span: int, column_span: int) 

Sets cell row/column span.

---

void update_set_table_column_count(id: RID, count: int) 

Sets number of columns in the table.

---

void update_set_table_column_index(id: RID, index: int) 

Sets position of the column.

---

void update_set_table_row_count(id: RID, count: int) 

Sets number of rows in the table.

---

void update_set_table_row_index(id: RID, index: int) 

Sets position of the row in the table.

---

void update_set_text_align(id: RID, align: HorizontalAlignment) 

Sets element text alignment.

---

void update_set_text_decorations(id: RID, underline: bool, strikethrough: bool, overline: bool, color: Color = Color(0, 0, 0, 1)) 

Sets text underline/overline/strikethrough.

---

void update_set_text_orientation(id: RID, vertical: bool) 

Sets text orientation.

---

void update_set_text_selection(id: RID, text_start_id: RID, start_char: int, text_end_id: RID, end_char: int) 

Sets text selection to the text field. text_start_id and text_end_id should be elements created by create_sub_text_edit_elements(). Character offsets are relative to the corresponding element.

---

void update_set_tooltip(id: RID, tooltip: String) 

Sets tooltip text.

---

void update_set_transform(id: RID, transform: Transform2D) 

Sets element 2D transform.

---

void update_set_url(id: RID, url: String) 

Sets link URL.

---

void update_set_value(id: RID, value: String) 

Sets element text value.
# AESContext

Inherits: RefCounted < Object

Provides access to AES encryption/decryption of raw data.

## Description

This class holds the context information required for encryption and decryption operations with AES (Advanced Encryption Standard). Both AES-ECB and AES-CBC modes are supported.

```
extends Node
var aes = AESContext.new()
func _ready():
    var key = "My secret key!!!" # Key must be either 16 or 32 bytes.
    var data = "My secret text!!" # Data size must be multiple of 16 bytes, apply padding if needed.
    # Encrypt ECB
    aes.start(AESContext.MODE_ECB_ENCRYPT, key.to_utf8_buffer())
    var encrypted = aes.update(data.to_utf8_buffer())
    aes.finish()
    # Decrypt ECB
    aes.start(AESContext.MODE_ECB_DECRYPT, key.to_utf8_buffer())
    var decrypted = aes.update(encrypted)
    aes.finish()
    # Check ECB
    assert(decrypted == data.to_utf8_buffer())
    var iv = "My secret iv!!!!" # IV must be of exactly 16 bytes.
    # Encrypt CBC
    aes.start(AESContext.MODE_CBC_ENCRYPT, key.to_utf8_buffer(), iv.to_utf8_buffer())
    encrypted = aes.update(data.to_utf8_buffer())
    aes.finish()
    # Decrypt CBC
    aes.start(AESContext.MODE_CBC_DECRYPT, key.to_utf8_buffer(), iv.to_utf8_buffer())
    decrypted = aes.update(encrypted)
    aes.finish()
    # Check CBC
    assert(decrypted == data.to_utf8_buffer())
```

```
using Godot;
using System.Diagnostics;
public partial class MyNode : Node
{
    private AesContext _aes = new AesContext();
    public override void _Ready()
    {
        string key = "My secret key!!!"; // Key must be either 16 or 32 bytes.
        string data = "My secret text!!"; // Data size must be multiple of 16 bytes, apply padding if needed.
        // Encrypt ECB
        _aes.Start(AesContext.Mode.EcbEncrypt, key.ToUtf8Buffer());
        byte[] encrypted = _aes.Update(data.ToUtf8Buffer());
        _aes.Finish();
        // Decrypt ECB
        _aes.Start(AesContext.Mode.EcbDecrypt, key.ToUtf8Buffer());
        byte[] decrypted = _aes.Update(encrypted);
        _aes.Finish();
        // Check ECB
        Debug.Assert(decrypted == data.ToUtf8Buffer());
        string iv = "My secret iv!!!!"; // IV must be of exactly 16 bytes.
        // Encrypt CBC
        _aes.Start(AesContext.Mode.EcbEncrypt, key.ToUtf8Buffer(), iv.ToUtf8Buffer());
        encrypted = _aes.Update(data.ToUtf8Buffer());
        _aes.Finish();
        // Decrypt CBC
        _aes.Start(AesContext.Mode.EcbDecrypt, key.ToUtf8Buffer(), iv.ToUtf8Buffer());
        decrypted = _aes.Update(encrypted);
        _aes.Finish();
        // Check CBC
        Debug.Assert(decrypted == data.ToUtf8Buffer());
    }
}
```

## Methods

void | finish()
PackedByteArray | get_iv_state()
Error | start(mode: Mode, key: PackedByteArray, iv: PackedByteArray = PackedByteArray())
PackedByteArray | update(src: PackedByteArray)

---

## Enumerations

enum Mode
Mode MODE_ECB_ENCRYPT = 0

AES electronic codebook encryption mode.

Mode MODE_ECB_DECRYPT = 1

AES electronic codebook decryption mode.

Mode MODE_CBC_ENCRYPT = 2

AES cipher block chaining encryption mode.

Mode MODE_CBC_DECRYPT = 3

AES cipher block chaining decryption mode.

Mode MODE_MAX = 4

Maximum value for the mode enum.

---

## Method Descriptions

void finish() 

Close this AES context so it can be started again. See start().

---

PackedByteArray get_iv_state() 

Get the current IV state for this context (IV gets updated when calling update()). You normally don't need this function.

Note: This function only makes sense when the context is started with MODE_CBC_ENCRYPT or MODE_CBC_DECRYPT.

---

Error start(mode: Mode, key: PackedByteArray, iv: PackedByteArray = PackedByteArray()) 

Start the AES context in the given mode. A key of either 16 or 32 bytes must always be provided, while an iv (initialization vector) of exactly 16 bytes, is only needed when mode is either MODE_CBC_ENCRYPT or MODE_CBC_DECRYPT.

---

PackedByteArray update(src: PackedByteArray) 

Run the desired operation for this AES context. Will return a PackedByteArray containing the result of encrypting (or decrypting) the given src. See start() for mode of operation.

Note: The size of src must be a multiple of 16. Apply some padding if needed.
# AStar2D

Inherits: RefCounted < Object

An implementation of A* for finding the shortest path between two vertices on a connected graph in 2D space.

## Description

An implementation of the A* algorithm, used to find the shortest path between two vertices on a connected graph in 2D space.

See AStar3D for a more thorough explanation on how to use this class. AStar2D is a wrapper for AStar3D that enforces 2D coordinates.

## Tutorials

- Grid-based Navigation with AStarGrid2D Demo [https://godotengine.org/asset-library/asset/2723]

## Properties

bool | neighbor_filter_enabled | false

## Methods

float | _compute_cost(from_id: int, to_id: int) virtual const
float | _estimate_cost(from_id: int, end_id: int) virtual const
bool | _filter_neighbor(from_id: int, neighbor_id: int) virtual const
void | add_point(id: int, position: Vector2, weight_scale: float = 1.0)
bool | are_points_connected(id: int, to_id: int, bidirectional: bool = true) const
void | clear()
void | connect_points(id: int, to_id: int, bidirectional: bool = true)
void | disconnect_points(id: int, to_id: int, bidirectional: bool = true)
int | get_available_point_id() const
int | get_closest_point(to_position: Vector2, include_disabled: bool = false) const
Vector2 | get_closest_position_in_segment(to_position: Vector2) const
PackedInt64Array | get_id_path(from_id: int, to_id: int, allow_partial_path: bool = false)
int | get_point_capacity() const
PackedInt64Array | get_point_connections(id: int)
int | get_point_count() const
PackedInt64Array | get_point_ids()
PackedVector2Array | get_point_path(from_id: int, to_id: int, allow_partial_path: bool = false)
Vector2 | get_point_position(id: int) const
float | get_point_weight_scale(id: int) const
bool | has_point(id: int) const
bool | is_point_disabled(id: int) const
void | remove_point(id: int)
void | reserve_space(num_nodes: int)
void | set_point_disabled(id: int, disabled: bool = true)
void | set_point_position(id: int, position: Vector2)
void | set_point_weight_scale(id: int, weight_scale: float)

---

## Property Descriptions

bool neighbor_filter_enabled = false 

- void set_neighbor_filter_enabled(value: bool)
- bool is_neighbor_filter_enabled()

If true enables the filtering of neighbors via _filter_neighbor().

---

## Method Descriptions

float _compute_cost(from_id: int, to_id: int) virtual const 

Called when computing the cost between two connected points.

Note that this function is hidden in the default AStar2D class.

---

float _estimate_cost(from_id: int, end_id: int) virtual const 

Called when estimating the cost between a point and the path's ending point.

Note that this function is hidden in the default AStar2D class.

---

bool _filter_neighbor(from_id: int, neighbor_id: int) virtual const 

Called when neighboring enters processing and if neighbor_filter_enabled is true. If true is returned the point will not be processed.

Note that this function is hidden in the default AStar2D class.

---

void add_point(id: int, position: Vector2, weight_scale: float = 1.0) 

Adds a new point at the given position with the given identifier. The id must be 0 or larger, and the weight_scale must be 0.0 or greater.

The weight_scale is multiplied by the result of _compute_cost() when determining the overall cost of traveling across a segment from a neighboring point to this point. Thus, all else being equal, the algorithm prefers points with lower weight_scales to form a path.

```
var astar = AStar2D.new()
astar.add_point(1, Vector2(1, 0), 4) # Adds the point (1, 0) with weight_scale 4 and id 1
```

```
var astar = new AStar2D();
astar.AddPoint(1, new Vector2(1, 0), 4); // Adds the point (1, 0) with weight_scale 4 and id 1
```

If there already exists a point for the given id, its position and weight scale are updated to the given values.

---

bool are_points_connected(id: int, to_id: int, bidirectional: bool = true) const 

Returns whether there is a connection/segment between the given points. If bidirectional is false, returns whether movement from id to to_id is possible through this segment.

---

void clear() 

Clears all the points and segments.

---

void connect_points(id: int, to_id: int, bidirectional: bool = true) 

Creates a segment between the given points. If bidirectional is false, only movement from id to to_id is allowed, not the reverse direction.

```
var astar = AStar2D.new()
astar.add_point(1, Vector2(1, 1))
astar.add_point(2, Vector2(0, 5))
astar.connect_points(1, 2, false)
```

```
var astar = new AStar2D();
astar.AddPoint(1, new Vector2(1, 1));
astar.AddPoint(2, new Vector2(0, 5));
astar.ConnectPoints(1, 2, false);
```

---

void disconnect_points(id: int, to_id: int, bidirectional: bool = true) 

Deletes the segment between the given points. If bidirectional is false, only movement from id to to_id is prevented, and a unidirectional segment possibly remains.

---

int get_available_point_id() const 

Returns the next available point ID with no point associated to it.

---

int get_closest_point(to_position: Vector2, include_disabled: bool = false) const 

Returns the ID of the closest point to to_position, optionally taking disabled points into account. Returns -1 if there are no points in the points pool.

Note: If several points are the closest to to_position, the one with the smallest ID will be returned, ensuring a deterministic result.

---

Vector2 get_closest_position_in_segment(to_position: Vector2) const 

Returns the closest position to to_position that resides inside a segment between two connected points.

```
var astar = AStar2D.new()
astar.add_point(1, Vector2(0, 0))
astar.add_point(2, Vector2(0, 5))
astar.connect_points(1, 2)
var res = astar.get_closest_position_in_segment(Vector2(3, 3)) # Returns (0, 3)
```

```
var astar = new AStar2D();
astar.AddPoint(1, new Vector2(0, 0));
astar.AddPoint(2, new Vector2(0, 5));
astar.ConnectPoints(1, 2);
Vector2 res = astar.GetClosestPositionInSegment(new Vector2(3, 3)); // Returns (0, 3)
```

The result is in the segment that goes from y = 0 to y = 5. It's the closest position in the segment to the given point.

---

PackedInt64Array get_id_path(from_id: int, to_id: int, allow_partial_path: bool = false) 

Returns an array with the IDs of the points that form the path found by AStar2D between the given points. The array is ordered from the starting point to the ending point of the path.

If from_id point is disabled, returns an empty array (even if from_id == to_id).

If from_id point is not disabled, there is no valid path to the target, and allow_partial_path is true, returns a path to the point closest to the target that can be reached.

Note: When allow_partial_path is true and to_id is disabled the search may take an unusually long time to finish.

```
var astar = AStar2D.new()
astar.add_point(1, Vector2(0, 0))
astar.add_point(2, Vector2(0, 1), 1) # Default weight is 1
astar.add_point(3, Vector2(1, 1))
astar.add_point(4, Vector2(2, 0))
astar.connect_points(1, 2, false)
astar.connect_points(2, 3, false)
astar.connect_points(4, 3, false)
astar.connect_points(1, 4, false)
var res = astar.get_id_path(1, 3) # Returns [1, 2, 3]
```

```
var astar = new AStar2D();
astar.AddPoint(1, new Vector2(0, 0));
astar.AddPoint(2, new Vector2(0, 1), 1); // Default weight is 1
astar.AddPoint(3, new Vector2(1, 1));
astar.AddPoint(4, new Vector2(2, 0));
astar.ConnectPoints(1, 2, false);
astar.ConnectPoints(2, 3, false);
astar.ConnectPoints(4, 3, false);
astar.ConnectPoints(1, 4, false);
long[] res = astar.GetIdPath(1, 3); // Returns [1, 2, 3]
```

If you change the 2nd point's weight to 3, then the result will be [1, 4, 3] instead, because now even though the distance is longer, it's "easier" to get through point 4 than through point 2.

---

int get_point_capacity() const 

Returns the capacity of the structure backing the points, useful in conjunction with reserve_space().

---

PackedInt64Array get_point_connections(id: int) 

Returns an array with the IDs of the points that form the connection with the given point.

```
var astar = AStar2D.new()
astar.add_point(1, Vector2(0, 0))
astar.add_point(2, Vector2(0, 1))
astar.add_point(3, Vector2(1, 1))
astar.add_point(4, Vector2(2, 0))
astar.connect_points(1, 2, true)
astar.connect_points(1, 3, true)
var neighbors = astar.get_point_connections(1) # Returns [2, 3]
```

```
var astar = new AStar2D();
astar.AddPoint(1, new Vector2(0, 0));
astar.AddPoint(2, new Vector2(0, 1));
astar.AddPoint(3, new Vector2(1, 1));
astar.AddPoint(4, new Vector2(2, 0));
astar.ConnectPoints(1, 2, true);
astar.ConnectPoints(1, 3, true);
long[] neighbors = astar.GetPointConnections(1); // Returns [2, 3]
```

---

int get_point_count() const 

Returns the number of points currently in the points pool.

---

PackedInt64Array get_point_ids() 

Returns an array of all point IDs.

---

PackedVector2Array get_point_path(from_id: int, to_id: int, allow_partial_path: bool = false) 

Returns an array with the points that are in the path found by AStar2D between the given points. The array is ordered from the starting point to the ending point of the path.

If from_id point is disabled, returns an empty array (even if from_id == to_id).

If from_id point is not disabled, there is no valid path to the target, and allow_partial_path is true, returns a path to the point closest to the target that can be reached.

Note: This method is not thread-safe; it can only be used from a single Thread at a given time. Consider using Mutex to ensure exclusive access to one thread to avoid race conditions.

Additionally, when allow_partial_path is true and to_id is disabled the search may take an unusually long time to finish.

---

Vector2 get_point_position(id: int) const 

Returns the position of the point associated with the given id.

---

float get_point_weight_scale(id: int) const 

Returns the weight scale of the point associated with the given id.

---

bool has_point(id: int) const 

Returns whether a point associated with the given id exists.

---

bool is_point_disabled(id: int) const 

Returns whether a point is disabled or not for pathfinding. By default, all points are enabled.

---

void remove_point(id: int) 

Removes the point associated with the given id from the points pool.

---

void reserve_space(num_nodes: int) 

Reserves space internally for num_nodes points. Useful if you're adding a known large number of points at once, such as points on a grid.

---

void set_point_disabled(id: int, disabled: bool = true) 

Disables or enables the specified point for pathfinding. Useful for making a temporary obstacle.

---

void set_point_position(id: int, position: Vector2) 

Sets the position for the point with the given id.

---

void set_point_weight_scale(id: int, weight_scale: float) 

Sets the weight_scale for the point with the given id. The weight_scale is multiplied by the result of _compute_cost() when determining the overall cost of traveling across a segment from a neighboring point to this point.
# AStar3D

Inherits: RefCounted < Object

An implementation of A* for finding the shortest path between two vertices on a connected graph in 3D space.

## Description

A* (A star) is a computer algorithm used in pathfinding and graph traversal, the process of plotting short paths among vertices (points), passing through a given set of edges (segments). It enjoys widespread use due to its performance and accuracy. Godot's A* implementation uses points in 3D space and Euclidean distances by default.

You must add points manually with add_point() and create segments manually with connect_points(). Once done, you can test if there is a path between two points with the are_points_connected() function, get a path containing indices by get_id_path(), or one containing actual coordinates with get_point_path().

It is also possible to use non-Euclidean distances. To do so, create a script that extends AStar3D and override the methods _compute_cost() and _estimate_cost(). Both should take two point IDs and return the distance between the corresponding points.

Example: Use Manhattan distance instead of Euclidean distance:

```
class_name MyAStar3D
extends AStar3D
func _compute_cost(u, v):
    var u_pos = get_point_position(u)
    var v_pos = get_point_position(v)
    return abs(u_pos.x - v_pos.x) + abs(u_pos.y - v_pos.y) + abs(u_pos.z - v_pos.z)
func _estimate_cost(u, v):
    var u_pos = get_point_position(u)
    var v_pos = get_point_position(v)
    return abs(u_pos.x - v_pos.x) + abs(u_pos.y - v_pos.y) + abs(u_pos.z - v_pos.z)
```

```
using Godot;
[GlobalClass]
public partial class MyAStar3D : AStar3D
{
    public override float _ComputeCost(long fromId, long toId)
    {
        Vector3 fromPoint = GetPointPosition(fromId);
        Vector3 toPoint = GetPointPosition(toId);
        return Mathf.Abs(fromPoint.X - toPoint.X) + Mathf.Abs(fromPoint.Y - toPoint.Y) + Mathf.Abs(fromPoint.Z - toPoint.Z);
    }
    public override float _EstimateCost(long fromId, long toId)
    {
        Vector3 fromPoint = GetPointPosition(fromId);
        Vector3 toPoint = GetPointPosition(toId);
        return Mathf.Abs(fromPoint.X - toPoint.X) + Mathf.Abs(fromPoint.Y - toPoint.Y) + Mathf.Abs(fromPoint.Z - toPoint.Z);
    }
}
```

_estimate_cost() should return a lower bound of the distance, i.e. _estimate_cost(u, v) <= _compute_cost(u, v). This serves as a hint to the algorithm because the custom _compute_cost() might be computation-heavy. If this is not the case, make _estimate_cost() return the same value as _compute_cost() to provide the algorithm with the most accurate information.

If the default _estimate_cost() and _compute_cost() methods are used, or if the supplied _estimate_cost() method returns a lower bound of the cost, then the paths returned by A* will be the lowest-cost paths. Here, the cost of a path equals the sum of the _compute_cost() results of all segments in the path multiplied by the weight_scales of the endpoints of the respective segments. If the default methods are used and the weight_scales of all points are set to 1.0, then this equals the sum of Euclidean distances of all segments in the path.

## Properties

bool | neighbor_filter_enabled | false

## Methods

float | _compute_cost(from_id: int, to_id: int) virtual const
float | _estimate_cost(from_id: int, end_id: int) virtual const
bool | _filter_neighbor(from_id: int, neighbor_id: int) virtual const
void | add_point(id: int, position: Vector3, weight_scale: float = 1.0)
bool | are_points_connected(id: int, to_id: int, bidirectional: bool = true) const
void | clear()
void | connect_points(id: int, to_id: int, bidirectional: bool = true)
void | disconnect_points(id: int, to_id: int, bidirectional: bool = true)
int | get_available_point_id() const
int | get_closest_point(to_position: Vector3, include_disabled: bool = false) const
Vector3 | get_closest_position_in_segment(to_position: Vector3) const
PackedInt64Array | get_id_path(from_id: int, to_id: int, allow_partial_path: bool = false)
int | get_point_capacity() const
PackedInt64Array | get_point_connections(id: int)
int | get_point_count() const
PackedInt64Array | get_point_ids()
PackedVector3Array | get_point_path(from_id: int, to_id: int, allow_partial_path: bool = false)
Vector3 | get_point_position(id: int) const
float | get_point_weight_scale(id: int) const
bool | has_point(id: int) const
bool | is_point_disabled(id: int) const
void | remove_point(id: int)
void | reserve_space(num_nodes: int)
void | set_point_disabled(id: int, disabled: bool = true)
void | set_point_position(id: int, position: Vector3)
void | set_point_weight_scale(id: int, weight_scale: float)

---

## Property Descriptions

bool neighbor_filter_enabled = false 

- void set_neighbor_filter_enabled(value: bool)
- bool is_neighbor_filter_enabled()

If true enables the filtering of neighbors via _filter_neighbor().

---

## Method Descriptions

float _compute_cost(from_id: int, to_id: int) virtual const 

Called when computing the cost between two connected points.

Note that this function is hidden in the default AStar3D class.

---

float _estimate_cost(from_id: int, end_id: int) virtual const 

Called when estimating the cost between a point and the path's ending point.

Note that this function is hidden in the default AStar3D class.

---

bool _filter_neighbor(from_id: int, neighbor_id: int) virtual const 

Called when neighboring point enters processing and if neighbor_filter_enabled is true. If true is returned the point will not be processed.

Note that this function is hidden in the default AStar3D class.

---

void add_point(id: int, position: Vector3, weight_scale: float = 1.0) 

Adds a new point at the given position with the given identifier. The id must be 0 or larger, and the weight_scale must be 0.0 or greater.

The weight_scale is multiplied by the result of _compute_cost() when determining the overall cost of traveling across a segment from a neighboring point to this point. Thus, all else being equal, the algorithm prefers points with lower weight_scales to form a path.

```
var astar = AStar3D.new()
astar.add_point(1, Vector3(1, 0, 0), 4) # Adds the point (1, 0, 0) with weight_scale 4 and id 1
```

```
var astar = new AStar3D();
astar.AddPoint(1, new Vector3(1, 0, 0), 4); // Adds the point (1, 0, 0) with weight_scale 4 and id 1
```

If there already exists a point for the given id, its position and weight scale are updated to the given values.

---

bool are_points_connected(id: int, to_id: int, bidirectional: bool = true) const 

Returns whether the two given points are directly connected by a segment. If bidirectional is false, returns whether movement from id to to_id is possible through this segment.

---

void clear() 

Clears all the points and segments.

---

void connect_points(id: int, to_id: int, bidirectional: bool = true) 

Creates a segment between the given points. If bidirectional is false, only movement from id to to_id is allowed, not the reverse direction.

```
var astar = AStar3D.new()
astar.add_point(1, Vector3(1, 1, 0))
astar.add_point(2, Vector3(0, 5, 0))
astar.connect_points(1, 2, false)
```

```
var astar = new AStar3D();
astar.AddPoint(1, new Vector3(1, 1, 0));
astar.AddPoint(2, new Vector3(0, 5, 0));
astar.ConnectPoints(1, 2, false);
```

---

void disconnect_points(id: int, to_id: int, bidirectional: bool = true) 

Deletes the segment between the given points. If bidirectional is false, only movement from id to to_id is prevented, and a unidirectional segment possibly remains.

---

int get_available_point_id() const 

Returns the next available point ID with no point associated to it.

---

int get_closest_point(to_position: Vector3, include_disabled: bool = false) const 

Returns the ID of the closest point to to_position, optionally taking disabled points into account. Returns -1 if there are no points in the points pool.

Note: If several points are the closest to to_position, the one with the smallest ID will be returned, ensuring a deterministic result.

---

Vector3 get_closest_position_in_segment(to_position: Vector3) const 

Returns the closest position to to_position that resides inside a segment between two connected points.

```
var astar = AStar3D.new()
astar.add_point(1, Vector3(0, 0, 0))
astar.add_point(2, Vector3(0, 5, 0))
astar.connect_points(1, 2)
var res = astar.get_closest_position_in_segment(Vector3(3, 3, 0)) # Returns (0, 3, 0)
```

```
var astar = new AStar3D();
astar.AddPoint(1, new Vector3(0, 0, 0));
astar.AddPoint(2, new Vector3(0, 5, 0));
astar.ConnectPoints(1, 2);
Vector3 res = astar.GetClosestPositionInSegment(new Vector3(3, 3, 0)); // Returns (0, 3, 0)
```

The result is in the segment that goes from y = 0 to y = 5. It's the closest position in the segment to the given point.

---

PackedInt64Array get_id_path(from_id: int, to_id: int, allow_partial_path: bool = false) 

Returns an array with the IDs of the points that form the path found by AStar3D between the given points. The array is ordered from the starting point to the ending point of the path.

If from_id point is disabled, returns an empty array (even if from_id == to_id).

If from_id point is not disabled, there is no valid path to the target, and allow_partial_path is true, returns a path to the point closest to the target that can be reached.

Note: When allow_partial_path is true and to_id is disabled the search may take an unusually long time to finish.

```
var astar = AStar3D.new()
astar.add_point(1, Vector3(0, 0, 0))
astar.add_point(2, Vector3(0, 1, 0), 1) # Default weight is 1
astar.add_point(3, Vector3(1, 1, 0))
astar.add_point(4, Vector3(2, 0, 0))
astar.connect_points(1, 2, false)
astar.connect_points(2, 3, false)
astar.connect_points(4, 3, false)
astar.connect_points(1, 4, false)
var res = astar.get_id_path(1, 3) # Returns [1, 2, 3]
```

```
var astar = new AStar3D();
astar.AddPoint(1, new Vector3(0, 0, 0));
astar.AddPoint(2, new Vector3(0, 1, 0), 1); // Default weight is 1
astar.AddPoint(3, new Vector3(1, 1, 0));
astar.AddPoint(4, new Vector3(2, 0, 0));
astar.ConnectPoints(1, 2, false);
astar.ConnectPoints(2, 3, false);
astar.ConnectPoints(4, 3, false);
astar.ConnectPoints(1, 4, false);
long[] res = astar.GetIdPath(1, 3); // Returns [1, 2, 3]
```

If you change the 2nd point's weight to 3, then the result will be [1, 4, 3] instead, because now even though the distance is longer, it's "easier" to get through point 4 than through point 2.

---

int get_point_capacity() const 

Returns the capacity of the structure backing the points, useful in conjunction with reserve_space().

---

PackedInt64Array get_point_connections(id: int) 

Returns an array with the IDs of the points that form the connection with the given point.

```
var astar = AStar3D.new()
astar.add_point(1, Vector3(0, 0, 0))
astar.add_point(2, Vector3(0, 1, 0))
astar.add_point(3, Vector3(1, 1, 0))
astar.add_point(4, Vector3(2, 0, 0))
astar.connect_points(1, 2, true)
astar.connect_points(1, 3, true)
var neighbors = astar.get_point_connections(1) # Returns [2, 3]
```

```
var astar = new AStar3D();
astar.AddPoint(1, new Vector3(0, 0, 0));
astar.AddPoint(2, new Vector3(0, 1, 0));
astar.AddPoint(3, new Vector3(1, 1, 0));
astar.AddPoint(4, new Vector3(2, 0, 0));
astar.ConnectPoints(1, 2, true);
astar.ConnectPoints(1, 3, true);
long[] neighbors = astar.GetPointConnections(1); // Returns [2, 3]
```

---

int get_point_count() const 

Returns the number of points currently in the points pool.

---

PackedInt64Array get_point_ids() 

Returns an array of all point IDs.

---

PackedVector3Array get_point_path(from_id: int, to_id: int, allow_partial_path: bool = false) 

Returns an array with the points that are in the path found by AStar3D between the given points. The array is ordered from the starting point to the ending point of the path.

If from_id point is disabled, returns an empty array (even if from_id == to_id).

If from_id point is not disabled, there is no valid path to the target, and allow_partial_path is true, returns a path to the point closest to the target that can be reached.

Note: This method is not thread-safe; it can only be used from a single Thread at a given time. Consider using Mutex to ensure exclusive access to one thread to avoid race conditions.

Additionally, when allow_partial_path is true and to_id is disabled the search may take an unusually long time to finish.

---

Vector3 get_point_position(id: int) const 

Returns the position of the point associated with the given id.

---

float get_point_weight_scale(id: int) const 

Returns the weight scale of the point associated with the given id.

---

bool has_point(id: int) const 

Returns whether a point associated with the given id exists.

---

bool is_point_disabled(id: int) const 

Returns whether a point is disabled or not for pathfinding. By default, all points are enabled.

---

void remove_point(id: int) 

Removes the point associated with the given id from the points pool.

---

void reserve_space(num_nodes: int) 

Reserves space internally for num_nodes points. Useful if you're adding a known large number of points at once, such as points on a grid.

---

void set_point_disabled(id: int, disabled: bool = true) 

Disables or enables the specified point for pathfinding. Useful for making a temporary obstacle.

---

void set_point_position(id: int, position: Vector3) 

Sets the position for the point with the given id.

---

void set_point_weight_scale(id: int, weight_scale: float) 

Sets the weight_scale for the point with the given id. The weight_scale is multiplied by the result of _compute_cost() when determining the overall cost of traveling across a segment from a neighboring point to this point.
# AStarGrid2D

Inherits: RefCounted < Object

An implementation of A* for finding the shortest path between two points on a partial 2D grid.

## Description

AStarGrid2D is a variant of AStar2D that is specialized for partial 2D grids. It is simpler to use because it doesn't require you to manually create points and connect them together. This class also supports multiple types of heuristics, modes for diagonal movement, and a jumping mode to speed up calculations.

To use AStarGrid2D, you only need to set the region of the grid, optionally set the cell_size, and then call the update() method:

```
var astar_grid = AStarGrid2D.new()
astar_grid.region = Rect2i(0, 0, 32, 32)
astar_grid.cell_size = Vector2(16, 16)
astar_grid.update()
print(astar_grid.get_id_path(Vector2i(0, 0), Vector2i(3, 4))) # Prints [(0, 0), (1, 1), (2, 2), (3, 3), (3, 4)]
print(astar_grid.get_point_path(Vector2i(0, 0), Vector2i(3, 4))) # Prints [(0, 0), (16, 16), (32, 32), (48, 48), (48, 64)]
```

```
AStarGrid2D astarGrid = new AStarGrid2D();
astarGrid.Region = new Rect2I(0, 0, 32, 32);
astarGrid.CellSize = new Vector2I(16, 16);
astarGrid.Update();
GD.Print(astarGrid.GetIdPath(Vector2I.Zero, new Vector2I(3, 4))); // Prints [(0, 0), (1, 1), (2, 2), (3, 3), (3, 4)]
GD.Print(astarGrid.GetPointPath(Vector2I.Zero, new Vector2I(3, 4))); // Prints [(0, 0), (16, 16), (32, 32), (48, 48), (48, 64)]
```

To remove a point from the pathfinding grid, it must be set as "solid" with set_point_solid().

## Tutorials

- Grid-based Navigation with AStarGrid2D Demo [https://godotengine.org/asset-library/asset/2723]

## Properties

CellShape | cell_shape | 0
Vector2 | cell_size | Vector2(1, 1)
Heuristic | default_compute_heuristic | 0
Heuristic | default_estimate_heuristic | 0
DiagonalMode | diagonal_mode | 0
bool | jumping_enabled | false
Vector2 | offset | Vector2(0, 0)
Rect2i | region | Rect2i(0, 0, 0, 0)
Vector2i | size | Vector2i(0, 0)

## Methods

float | _compute_cost(from_id: Vector2i, to_id: Vector2i) virtual const
float | _estimate_cost(from_id: Vector2i, end_id: Vector2i) virtual const
void | clear()
void | fill_solid_region(region: Rect2i, solid: bool = true)
void | fill_weight_scale_region(region: Rect2i, weight_scale: float)
Array[Vector2i] | get_id_path(from_id: Vector2i, to_id: Vector2i, allow_partial_path: bool = false)
Array[Dictionary] | get_point_data_in_region(region: Rect2i) const
PackedVector2Array | get_point_path(from_id: Vector2i, to_id: Vector2i, allow_partial_path: bool = false)
Vector2 | get_point_position(id: Vector2i) const
float | get_point_weight_scale(id: Vector2i) const
bool | is_dirty() const
bool | is_in_bounds(x: int, y: int) const
bool | is_in_boundsv(id: Vector2i) const
bool | is_point_solid(id: Vector2i) const
void | set_point_solid(id: Vector2i, solid: bool = true)
void | set_point_weight_scale(id: Vector2i, weight_scale: float)
void | update()

---

## Enumerations

enum Heuristic
Heuristic HEURISTIC_EUCLIDEAN = 0

The Euclidean heuristic [https://en.wikipedia.org/wiki/Euclidean_distance] to be used for the pathfinding using the following formula:

```gdscript
dx = abs(to_id.x - from_id.x)
dy = abs(to_id.y - from_id.y)
result = sqrt(dx * dx + dy * dy)
```

Note: This is also the internal heuristic used in AStar3D and AStar2D by default (with the inclusion of possible z-axis coordinate).

Heuristic HEURISTIC_MANHATTAN = 1

The Manhattan heuristic [https://en.wikipedia.org/wiki/Taxicab_geometry] to be used for the pathfinding using the following formula:

```gdscript
dx = abs(to_id.x - from_id.x)
dy = abs(to_id.y - from_id.y)
result = dx + dy
```

Note: This heuristic is intended to be used with 4-side orthogonal movements, provided by setting the diagonal_mode to DIAGONAL_MODE_NEVER.

Heuristic HEURISTIC_OCTILE = 2

The Octile heuristic to be used for the pathfinding using the following formula:

```gdscript
dx = abs(to_id.x - from_id.x)
dy = abs(to_id.y - from_id.y)
f = sqrt(2) - 1
result = (dx < dy) ? f * dx + dy : f * dy + dx;
```

Heuristic HEURISTIC_CHEBYSHEV = 3

The Chebyshev heuristic [https://en.wikipedia.org/wiki/Chebyshev_distance] to be used for the pathfinding using the following formula:

```gdscript
dx = abs(to_id.x - from_id.x)
dy = abs(to_id.y - from_id.y)
result = max(dx, dy)
```

Heuristic HEURISTIC_MAX = 4

Represents the size of the Heuristic enum.

---

enum DiagonalMode
DiagonalMode DIAGONAL_MODE_ALWAYS = 0

The pathfinding algorithm will ignore solid neighbors around the target cell and allow passing using diagonals.

DiagonalMode DIAGONAL_MODE_NEVER = 1

The pathfinding algorithm will ignore all diagonals and the way will be always orthogonal.

DiagonalMode DIAGONAL_MODE_AT_LEAST_ONE_WALKABLE = 2

The pathfinding algorithm will avoid using diagonals if at least two obstacles have been placed around the neighboring cells of the specific path segment.

DiagonalMode DIAGONAL_MODE_ONLY_IF_NO_OBSTACLES = 3

The pathfinding algorithm will avoid using diagonals if any obstacle has been placed around the neighboring cells of the specific path segment.

DiagonalMode DIAGONAL_MODE_MAX = 4

Represents the size of the DiagonalMode enum.

---

enum CellShape
CellShape CELL_SHAPE_SQUARE = 0

Rectangular cell shape.

CellShape CELL_SHAPE_ISOMETRIC_RIGHT = 1

Diamond cell shape (for isometric look). Cell coordinates layout where the horizontal axis goes up-right, and the vertical one goes down-right.

CellShape CELL_SHAPE_ISOMETRIC_DOWN = 2

Diamond cell shape (for isometric look). Cell coordinates layout where the horizontal axis goes down-right, and the vertical one goes down-left.

CellShape CELL_SHAPE_MAX = 3

Represents the size of the CellShape enum.

---

## Property Descriptions

CellShape cell_shape = 0 

- void set_cell_shape(value: CellShape)
- CellShape get_cell_shape()

The cell shape. Affects how the positions are placed in the grid. If changed, update() needs to be called before finding the next path.

---

Vector2 cell_size = Vector2(1, 1) 

- void set_cell_size(value: Vector2)
- Vector2 get_cell_size()

The size of the point cell which will be applied to calculate the resulting point position returned by get_point_path(). If changed, update() needs to be called before finding the next path.

---

Heuristic default_compute_heuristic = 0 

- void set_default_compute_heuristic(value: Heuristic)
- Heuristic get_default_compute_heuristic()

The default Heuristic which will be used to calculate the cost between two points if _compute_cost() was not overridden.

---

Heuristic default_estimate_heuristic = 0 

- void set_default_estimate_heuristic(value: Heuristic)
- Heuristic get_default_estimate_heuristic()

The default Heuristic which will be used to calculate the cost between the point and the end point if _estimate_cost() was not overridden.

---

DiagonalMode diagonal_mode = 0 

- void set_diagonal_mode(value: DiagonalMode)
- DiagonalMode get_diagonal_mode()

A specific DiagonalMode mode which will force the path to avoid or accept the specified diagonals.

---

bool jumping_enabled = false 

- void set_jumping_enabled(value: bool)
- bool is_jumping_enabled()

Enables or disables jumping to skip up the intermediate points and speeds up the searching algorithm.

Note: Currently, toggling it on disables the consideration of weight scaling in pathfinding.

---

Vector2 offset = Vector2(0, 0) 

- void set_offset(value: Vector2)
- Vector2 get_offset()

The offset of the grid which will be applied to calculate the resulting point position returned by get_point_path(). If changed, update() needs to be called before finding the next path.

---

Rect2i region = Rect2i(0, 0, 0, 0) 

- void set_region(value: Rect2i)
- Rect2i get_region()

The region of grid cells available for pathfinding. If changed, update() needs to be called before finding the next path.

---

Vector2i size = Vector2i(0, 0) 

- void set_size(value: Vector2i)
- Vector2i get_size()

Deprecated: Use region instead.

The size of the grid (number of cells of size cell_size on each axis). If changed, update() needs to be called before finding the next path.

---

## Method Descriptions

float _compute_cost(from_id: Vector2i, to_id: Vector2i) virtual const 

Called when computing the cost between two connected points.

Note that this function is hidden in the default AStarGrid2D class.

---

float _estimate_cost(from_id: Vector2i, end_id: Vector2i) virtual const 

Called when estimating the cost between a point and the path's ending point.

Note that this function is hidden in the default AStarGrid2D class.

---

void clear() 

Clears the grid and sets the region to Rect2i(0, 0, 0, 0).

---

void fill_solid_region(region: Rect2i, solid: bool = true) 

Fills the given region on the grid with the specified value for the solid flag.

Note: Calling update() is not needed after the call of this function.

---

void fill_weight_scale_region(region: Rect2i, weight_scale: float) 

Fills the given region on the grid with the specified value for the weight scale.

Note: Calling update() is not needed after the call of this function.

---

Array[Vector2i] get_id_path(from_id: Vector2i, to_id: Vector2i, allow_partial_path: bool = false) 

Returns an array with the IDs of the points that form the path found by AStar2D between the given points. The array is ordered from the starting point to the ending point of the path.

If from_id point is disabled, returns an empty array (even if from_id == to_id).

If from_id point is not disabled, there is no valid path to the target, and allow_partial_path is true, returns a path to the point closest to the target that can be reached.

Note: When allow_partial_path is true and to_id is solid the search may take an unusually long time to finish.

---

Array[Dictionary] get_point_data_in_region(region: Rect2i) const 

Returns an array of dictionaries with point data (id: Vector2i, position: Vector2, solid: bool, weight_scale: float) within a region.

---

PackedVector2Array get_point_path(from_id: Vector2i, to_id: Vector2i, allow_partial_path: bool = false) 

Returns an array with the points that are in the path found by AStarGrid2D between the given points. The array is ordered from the starting point to the ending point of the path.

If from_id point is disabled, returns an empty array (even if from_id == to_id).

If from_id point is not disabled, there is no valid path to the target, and allow_partial_path is true, returns a path to the point closest to the target that can be reached.

Note: This method is not thread-safe; it can only be used from a single Thread at a given time. Consider using Mutex to ensure exclusive access to one thread to avoid race conditions.

Additionally, when allow_partial_path is true and to_id is solid the search may take an unusually long time to finish.

---

Vector2 get_point_position(id: Vector2i) const 

Returns the position of the point associated with the given id.

---

float get_point_weight_scale(id: Vector2i) const 

Returns the weight scale of the point associated with the given id.

---

bool is_dirty() const 

Indicates that the grid parameters were changed and update() needs to be called.

---

bool is_in_bounds(x: int, y: int) const 

Returns true if the x and y is a valid grid coordinate (id), i.e. if it is inside region. Equivalent to region.has_point(Vector2i(x, y)).

---

bool is_in_boundsv(id: Vector2i) const 

Returns true if the id vector is a valid grid coordinate, i.e. if it is inside region. Equivalent to region.has_point(id).

---

bool is_point_solid(id: Vector2i) const 

Returns true if a point is disabled for pathfinding. By default, all points are enabled.

---

void set_point_solid(id: Vector2i, solid: bool = true) 

Disables or enables the specified point for pathfinding. Useful for making an obstacle. By default, all points are enabled.

Note: Calling update() is not needed after the call of this function.

---

void set_point_weight_scale(id: Vector2i, weight_scale: float) 

Sets the weight_scale for the point with the given id. The weight_scale is multiplied by the result of _compute_cost() when determining the overall cost of traveling across a segment from a neighboring point to this point.

Note: Calling update() is not needed after the call of this function.

---

void update() 

Updates the internal state of the grid according to the parameters to prepare it to search the path. Needs to be called if parameters like region, cell_size or offset are changed. is_dirty() will return true if this is the case and this needs to be called.

Note: All point data (solidity and weight scale) will be cleared.
# AudioEffectInstance

Inherits: RefCounted < Object

Inherited By: AudioEffectSpectrumAnalyzerInstance

Manipulates the audio it receives for a given effect.

## Description

An audio effect instance manipulates the audio it receives for a given effect. This instance is automatically created by an AudioEffect when it is added to a bus, and should usually not be created directly. If necessary, it can be fetched at run-time with AudioServer.get_bus_effect_instance().

## Tutorials

- Audio buses
- Audio effects

## Methods

void | _process(src_buffer: const void*, r_dst_buffer: AudioFrame*, frame_count: int) virtual required
bool | _process_silence() virtual const

---

## Method Descriptions

void _process(src_buffer: const void*, r_dst_buffer: AudioFrame*, frame_count: int) virtual required 

Called by the AudioServer to process this effect. When _process_silence() is not overridden or it returns false, this method is called only when the bus is active.

Note: It is not useful to override this method in GDScript or C#. Only GDExtension can take advantage of it.

---

bool _process_silence() virtual const 

Override this method to customize the processing behavior of this effect instance.

Should return true to force the AudioServer to always call _process(), even if the bus has been muted or cannot otherwise be heard.
# AudioEffectSpectrumAnalyzerInstance

Inherits: AudioEffectInstance < RefCounted < Object

Queryable instance of an AudioEffectSpectrumAnalyzer.

## Description

The runtime part of an AudioEffectSpectrumAnalyzer, which can be used to query the magnitude of a frequency range on its host bus.

An instance of this class can be obtained with AudioServer.get_bus_effect_instance().

## Tutorials

- Audio buses
- Audio effects
- Audio Spectrum Visualizer Demo [https://godotengine.org/asset-library/asset/2762]

## Methods

Vector2 | get_magnitude_for_frequency_range(from_hz: float, to_hz: float, mode: MagnitudeMode = 1) const

---

## Enumerations

enum MagnitudeMode
MagnitudeMode MAGNITUDE_AVERAGE = 0

Use the average value across the frequency range as magnitude.

MagnitudeMode MAGNITUDE_MAX = 1

Use the maximum value of the frequency range as magnitude.

---

## Method Descriptions

Vector2 get_magnitude_for_frequency_range(from_hz: float, to_hz: float, mode: MagnitudeMode = 1) const 

Returns the magnitude of the frequencies from from_hz to to_hz in linear energy as a Vector2. The x component of the return value represents the left stereo channel, and y represents the right channel.

mode determines how the frequency range will be processed.
# AudioSample

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Base class for audio samples.

## Description

Base class for audio samples.
# AudioSamplePlayback

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Meta class for playing back audio samples.

## Description

Meta class for playing back audio samples.
# AudioServer

Inherits: Object

Server interface for low-level audio access.

## Description

AudioServer is a low-level server interface for audio access. It is in charge of creating sample data (playable audio) as well as its playback via a voice interface.

## Tutorials

- Audio buses
- Audio Device Changer Demo [https://godotengine.org/asset-library/asset/2758]
- Audio Microphone Record Demo [https://godotengine.org/asset-library/asset/2760]
- Audio Spectrum Visualizer Demo [https://godotengine.org/asset-library/asset/2762]

## Properties

int | bus_count | 1
String | input_device | "Default"
String | output_device | "Default"
float | playback_speed_scale | 1.0

## Methods

void | add_bus(at_position: int = -1)
void | add_bus_effect(bus_idx: int, effect: AudioEffect, at_position: int = -1)
AudioBusLayout | generate_bus_layout() const
int | get_bus_channels(bus_idx: int) const
AudioEffect | get_bus_effect(bus_idx: int, effect_idx: int)
int | get_bus_effect_count(bus_idx: int)
AudioEffectInstance | get_bus_effect_instance(bus_idx: int, effect_idx: int, channel: int = 0)
int | get_bus_index(bus_name: StringName) const
String | get_bus_name(bus_idx: int) const
float | get_bus_peak_volume_left_db(bus_idx: int, channel: int) const
float | get_bus_peak_volume_right_db(bus_idx: int, channel: int) const
StringName | get_bus_send(bus_idx: int) const
float | get_bus_volume_db(bus_idx: int) const
float | get_bus_volume_linear(bus_idx: int) const
String | get_driver_name() const
int | get_input_buffer_length_frames()
PackedStringArray | get_input_device_list()
PackedVector2Array | get_input_frames(frames: int)
int | get_input_frames_available()
float | get_input_mix_rate() const
float | get_mix_rate() const
PackedStringArray | get_output_device_list()
float | get_output_latency() const
SpeakerMode | get_speaker_mode() const
float | get_time_since_last_mix() const
float | get_time_to_next_mix() const
bool | is_bus_bypassing_effects(bus_idx: int) const
bool | is_bus_effect_enabled(bus_idx: int, effect_idx: int) const
bool | is_bus_mute(bus_idx: int) const
bool | is_bus_solo(bus_idx: int) const
bool | is_stream_registered_as_sample(stream: AudioStream)
void | lock()
void | move_bus(index: int, to_index: int)
void | register_stream_as_sample(stream: AudioStream)
void | remove_bus(index: int)
void | remove_bus_effect(bus_idx: int, effect_idx: int)
void | set_bus_bypass_effects(bus_idx: int, enable: bool)
void | set_bus_effect_enabled(bus_idx: int, effect_idx: int, enabled: bool)
void | set_bus_layout(bus_layout: AudioBusLayout)
void | set_bus_mute(bus_idx: int, enable: bool)
void | set_bus_name(bus_idx: int, name: String)
void | set_bus_send(bus_idx: int, send: StringName)
void | set_bus_solo(bus_idx: int, enable: bool)
void | set_bus_volume_db(bus_idx: int, volume_db: float)
void | set_bus_volume_linear(bus_idx: int, volume_linear: float)
void | set_enable_tagging_used_audio_streams(enable: bool)
Error | set_input_device_active(active: bool)
void | swap_bus_effects(bus_idx: int, effect_idx: int, by_effect_idx: int)
void | unlock()

---

## Signals

bus_layout_changed() 

Emitted when an audio bus is added, deleted, or moved.

---

bus_renamed(bus_index: int, old_name: StringName, new_name: StringName) 

Emitted when the audio bus at bus_index is renamed from old_name to new_name.

---

## Enumerations

enum SpeakerMode
SpeakerMode SPEAKER_MODE_STEREO = 0

Two or fewer speakers were detected.

SpeakerMode SPEAKER_SURROUND_31 = 1

A 3.1 channel surround setup was detected.

SpeakerMode SPEAKER_SURROUND_51 = 2

A 5.1 channel surround setup was detected.

SpeakerMode SPEAKER_SURROUND_71 = 3

A 7.1 channel surround setup was detected.

---

enum PlaybackType
PlaybackType PLAYBACK_TYPE_DEFAULT = 0

Experimental: This constant may be changed or removed in future versions.

The playback will be considered of the type declared at ProjectSettings.audio/general/default_playback_type.

PlaybackType PLAYBACK_TYPE_STREAM = 1

Experimental: This constant may be changed or removed in future versions.

Force the playback to be considered as a stream.

PlaybackType PLAYBACK_TYPE_SAMPLE = 2

Experimental: This constant may be changed or removed in future versions.

Force the playback to be considered as a sample. This can provide lower latency and more stable playback (with less risk of audio crackling), at the cost of having less flexibility.

Note: Only currently supported on the web platform.

Note: AudioEffects are not supported when playback is considered as a sample.

PlaybackType PLAYBACK_TYPE_MAX = 3

Experimental: This constant may be changed or removed in future versions.

Represents the size of the PlaybackType enum.

---

## Property Descriptions

int bus_count = 1 

- void set_bus_count(value: int)
- int get_bus_count()

Number of available audio buses.

---

String input_device = "Default" 

- void set_input_device(value: String)
- String get_input_device()

Name of the current device for audio input (see get_input_device_list()). On systems with multiple audio inputs (such as analog, USB and HDMI audio), this can be used to select the audio input device. The value "Default" will record audio on the system-wide default audio input. If an invalid device name is set, the value will be reverted back to "Default".

Note: ProjectSettings.audio/driver/enable_input must be true for audio input to work. See also that setting's description for caveats related to permissions and operating system privacy settings.

---

String output_device = "Default" 

- void set_output_device(value: String)
- String get_output_device()

Name of the current device for audio output (see get_output_device_list()). On systems with multiple audio outputs (such as analog, USB and HDMI audio), this can be used to select the audio output device. The value "Default" will play audio on the system-wide default audio output. If an invalid device name is set, the value will be reverted back to "Default".

---

float playback_speed_scale = 1.0 

- void set_playback_speed_scale(value: float)
- float get_playback_speed_scale()

Scales the rate at which audio is played (i.e. setting it to 0.5 will make the audio be played at half its speed). See also Engine.time_scale to affect the general simulation speed, which is independent from playback_speed_scale.

---

## Method Descriptions

void add_bus(at_position: int = -1) 

Adds a bus at at_position.

---

void add_bus_effect(bus_idx: int, effect: AudioEffect, at_position: int = -1) 

Adds an AudioEffect effect to the bus bus_idx at at_position.

---

AudioBusLayout generate_bus_layout() const 

Generates an AudioBusLayout using the available buses and effects.

---

int get_bus_channels(bus_idx: int) const 

Returns the number of channels of the bus at index bus_idx.

---

AudioEffect get_bus_effect(bus_idx: int, effect_idx: int) 

Returns the AudioEffect at position effect_idx in bus bus_idx.

---

int get_bus_effect_count(bus_idx: int) 

Returns the number of effects on the bus at bus_idx.

---

AudioEffectInstance get_bus_effect_instance(bus_idx: int, effect_idx: int, channel: int = 0) 

Returns the AudioEffectInstance assigned to the given bus and effect indices (and optionally channel).

---

int get_bus_index(bus_name: StringName) const 

Returns the index of the bus with the name bus_name. Returns -1 if no bus with the specified name exist.

---

String get_bus_name(bus_idx: int) const 

Returns the name of the bus with the index bus_idx.

---

float get_bus_peak_volume_left_db(bus_idx: int, channel: int) const 

Returns the peak volume of the left speaker at bus index bus_idx and channel index channel.

---

float get_bus_peak_volume_right_db(bus_idx: int, channel: int) const 

Returns the peak volume of the right speaker at bus index bus_idx and channel index channel.

---

StringName get_bus_send(bus_idx: int) const 

Returns the name of the bus that the bus at index bus_idx sends to.

---

float get_bus_volume_db(bus_idx: int) const 

Returns the volume of the bus at index bus_idx in dB.

---

float get_bus_volume_linear(bus_idx: int) const 

Returns the volume of the bus at index bus_idx as a linear value.

Note: The returned value is equivalent to the result of @GlobalScope.db_to_linear() on the result of get_bus_volume_db().

---

String get_driver_name() const 

Returns the name of the current audio driver. The default usually depends on the operating system, but may be overridden via the --audio-driver command line argument. --headless also automatically sets the audio driver to Dummy. See also ProjectSettings.audio/driver/driver.

---

int get_input_buffer_length_frames() 

Experimental: This method may be changed or removed in future versions.

Returns the absolute size of the microphone input buffer. This is set to a multiple of the audio latency and can be used to estimate the minimum rate at which the frames need to be fetched.

---

PackedStringArray get_input_device_list() 

Returns the names of all audio input devices detected on the system.

Note: ProjectSettings.audio/driver/enable_input must be true for audio input to work. See also that setting's description for caveats related to permissions and operating system privacy settings.

---

PackedVector2Array get_input_frames(frames: int) 

Experimental: This method may be changed or removed in future versions.

Returns a PackedVector2Array containing exactly frames audio samples from the internal microphone buffer if available, otherwise returns an empty PackedVector2Array.

The buffer is filled at the rate of get_input_mix_rate() frames per second when set_input_device_active() has successfully been set to true.

The samples are signed floating-point PCM values between -1 and 1.

---

int get_input_frames_available() 

Experimental: This method may be changed or removed in future versions.

Returns the number of frames available to read using get_input_frames().

---

float get_input_mix_rate() const 

Returns the sample rate at the input of the AudioServer.

---

float get_mix_rate() const 

Returns the sample rate at the output of the AudioServer.

---

PackedStringArray get_output_device_list() 

Returns the names of all audio output devices detected on the system.

---

float get_output_latency() const 

Returns the audio driver's effective output latency. This is based on ProjectSettings.audio/driver/output_latency, but the exact returned value will differ depending on the operating system and audio driver.

Note: This can be expensive; it is not recommended to call get_output_latency() every frame.

---

SpeakerMode get_speaker_mode() const 

Returns the speaker configuration.

---

float get_time_since_last_mix() const 

Returns the relative time since the last mix occurred, in seconds.

---

float get_time_to_next_mix() const 

Returns the relative time until the next mix occurs, in seconds.

---

bool is_bus_bypassing_effects(bus_idx: int) const 

If true, the bus at index bus_idx is bypassing effects.

---

bool is_bus_effect_enabled(bus_idx: int, effect_idx: int) const 

If true, the effect at index effect_idx on the bus at index bus_idx is enabled.

---

bool is_bus_mute(bus_idx: int) const 

If true, the bus at index bus_idx is muted.

---

bool is_bus_solo(bus_idx: int) const 

If true, the bus at index bus_idx is in solo mode.

---

bool is_stream_registered_as_sample(stream: AudioStream) 

Experimental: This method may be changed or removed in future versions.

If true, the stream is registered as a sample. The engine will not have to register it before playing the sample.

If false, the stream will have to be registered before playing it. To prevent lag spikes, register the stream as sample with register_stream_as_sample().

---

void lock() 

Locks the audio driver's main loop.

Note: Remember to unlock it afterwards.

---

void move_bus(index: int, to_index: int) 

Moves the bus from index index to index to_index.

---

void register_stream_as_sample(stream: AudioStream) 

Experimental: This method may be changed or removed in future versions.

Forces the registration of a stream as a sample.

Note: Lag spikes may occur when calling this method, especially on single-threaded builds. It is suggested to call this method while loading assets, where the lag spike could be masked, instead of registering the sample right before it needs to be played.

---

void remove_bus(index: int) 

Removes the bus at index index.

---

void remove_bus_effect(bus_idx: int, effect_idx: int) 

Removes the effect at index effect_idx from the bus at index bus_idx.

---

void set_bus_bypass_effects(bus_idx: int, enable: bool) 

If true, the bus at index bus_idx is bypassing effects.

---

void set_bus_effect_enabled(bus_idx: int, effect_idx: int, enabled: bool) 

If true, the effect at index effect_idx on the bus at index bus_idx is enabled.

---

void set_bus_layout(bus_layout: AudioBusLayout) 

Overwrites the currently used AudioBusLayout.

---

void set_bus_mute(bus_idx: int, enable: bool) 

If true, the bus at index bus_idx is muted.

---

void set_bus_name(bus_idx: int, name: String) 

Sets the name of the bus at index bus_idx to name.

---

void set_bus_send(bus_idx: int, send: StringName) 

Connects the output of the bus at bus_idx to the bus named send.

---

void set_bus_solo(bus_idx: int, enable: bool) 

If true, the bus at index bus_idx is in solo mode.

---

void set_bus_volume_db(bus_idx: int, volume_db: float) 

Sets the volume in decibels of the bus at index bus_idx to volume_db.

---

void set_bus_volume_linear(bus_idx: int, volume_linear: float) 

Sets the volume as a linear value of the bus at index bus_idx to volume_linear.

Note: Using this method is equivalent to calling set_bus_volume_db() with the result of @GlobalScope.linear_to_db() on a value.

---

void set_enable_tagging_used_audio_streams(enable: bool) 

If set to true, all instances of AudioStreamPlayback will call AudioStreamPlayback._tag_used_streams() every mix step.

Note: This is enabled by default in the editor, as it is used by editor plugins for the audio stream previews.

---

Error set_input_device_active(active: bool) 

Experimental: This method may be changed or removed in future versions.

If active is true, starts the microphone input stream specified by input_device or returns an error if it failed.

If active is false, stops the input stream if it is running.

---

void swap_bus_effects(bus_idx: int, effect_idx: int, by_effect_idx: int) 

Swaps the position of two effects in bus bus_idx.

---

void unlock() 

Unlocks the audio driver's main loop. (After locking it, you should always unlock it.)
# AudioStreamGeneratorPlayback

Inherits: AudioStreamPlaybackResampled < AudioStreamPlayback < RefCounted < Object

Plays back audio generated using AudioStreamGenerator.

## Description

This class is meant to be used with AudioStreamGenerator to play back the generated audio in real-time.

## Tutorials

- Audio Generator Demo [https://godotengine.org/asset-library/asset/2759]
- Godot 3.2 will get new audio features [https://godotengine.org/article/godot-32-will-get-new-audio-features]

## Methods

bool | can_push_buffer(amount: int) const
void | clear_buffer()
int | get_frames_available() const
int | get_skips() const
bool | push_buffer(frames: PackedVector2Array)
bool | push_frame(frame: Vector2)

---

## Method Descriptions

bool can_push_buffer(amount: int) const 

Returns true if a buffer of the size amount can be pushed to the audio sample data buffer without overflowing it, false otherwise.

---

void clear_buffer() 

Clears the audio sample data buffer.

---

int get_frames_available() const 

Returns the number of frames that can be pushed to the audio sample data buffer without overflowing it. If the result is 0, the buffer is full.

---

int get_skips() const 

Returns the number of times the playback skipped due to a buffer underrun in the audio sample data. This value is reset at the start of the playback.

---

bool push_buffer(frames: PackedVector2Array) 

Pushes several audio data frames to the buffer. This is usually more efficient than push_frame() in C# and compiled languages via GDExtension, but push_buffer() may be less efficient in GDScript.

---

bool push_frame(frame: Vector2) 

Pushes a single audio data frame to the buffer. This is usually less efficient than push_buffer() in C# and compiled languages via GDExtension, but push_frame() may be more efficient in GDScript.
# AudioStreamPlayback

Inherits: RefCounted < Object

Inherited By: AudioStreamPlaybackInteractive, AudioStreamPlaybackPlaylist, AudioStreamPlaybackPolyphonic, AudioStreamPlaybackResampled, AudioStreamPlaybackSynchronized

Meta class for playing back audio.

## Description

Can play, loop, pause a scroll through audio. See AudioStream and AudioStreamOggVorbis for usage.

## Tutorials

- Audio Generator Demo [https://godotengine.org/asset-library/asset/2759]

## Methods

int | _get_loop_count() virtual const
Variant | _get_parameter(name: StringName) virtual const
float | _get_playback_position() virtual required const
bool | _is_playing() virtual required const
int | _mix(buffer: AudioFrame*, rate_scale: float, frames: int) virtual required
void | _seek(position: float) virtual
void | _set_parameter(name: StringName, value: Variant) virtual
void | _start(from_pos: float) virtual required
void | _stop() virtual required
void | _tag_used_streams() virtual
int | get_loop_count() const
float | get_playback_position() const
AudioSamplePlayback | get_sample_playback() const
bool | is_playing() const
PackedVector2Array | mix_audio(rate_scale: float, frames: int)
void | seek(time: float = 0.0)
void | set_sample_playback(playback_sample: AudioSamplePlayback)
void | start(from_pos: float = 0.0)
void | stop()

---

## Method Descriptions

int _get_loop_count() virtual const 

Overridable method. Should return how many times this audio stream has looped. Most built-in playbacks always return 0.

---

Variant _get_parameter(name: StringName) virtual const 

Return the current value of a playback parameter by name (see AudioStream._get_parameter_list()).

---

float _get_playback_position() virtual required const 

Overridable method. Should return the current progress along the audio stream, in seconds.

---

bool _is_playing() virtual required const 

Overridable method. Should return true if this playback is active and playing its audio stream.

---

int _mix(buffer: AudioFrame*, rate_scale: float, frames: int) virtual required 

Override this method to customize how the audio stream is mixed. This method is called even if the playback is not active.

Note: It is not useful to override this method in GDScript or C#. Only GDExtension can take advantage of it.

---

void _seek(position: float) virtual 

Override this method to customize what happens when seeking this audio stream at the given position, such as by calling AudioStreamPlayer.seek().

---

void _set_parameter(name: StringName, value: Variant) virtual 

Set the current value of a playback parameter by name (see AudioStream._get_parameter_list()).

---

void _start(from_pos: float) virtual required 

Override this method to customize what happens when the playback starts at the given position, such as by calling AudioStreamPlayer.play().

---

void _stop() virtual required 

Override this method to customize what happens when the playback is stopped, such as by calling AudioStreamPlayer.stop().

---

void _tag_used_streams() virtual 

Overridable method. Called whenever the audio stream is mixed if the playback is active and AudioServer.set_enable_tagging_used_audio_streams() has been set to true. Editor plugins may use this method to "tag" the current position along the audio stream and display it in a preview.

---

int get_loop_count() const 

Returns the number of times the stream has looped.

---

float get_playback_position() const 

Returns the current position in the stream, in seconds.

---

AudioSamplePlayback get_sample_playback() const 

Experimental: This method may be changed or removed in future versions.

Returns the AudioSamplePlayback associated with this AudioStreamPlayback for playing back the audio sample of this stream.

---

bool is_playing() const 

Returns true if the stream is playing.

---

PackedVector2Array mix_audio(rate_scale: float, frames: int) 

Mixes up to frames of audio from the stream from the current position, at a rate of rate_scale, advancing the stream.

Returns a PackedVector2Array where each element holds the left and right channel volume levels of each frame.

Note: Can return fewer frames than requested, make sure to use the size of the return value.

---

void seek(time: float = 0.0) 

Seeks the stream at the given time, in seconds.

---

void set_sample_playback(playback_sample: AudioSamplePlayback) 

Experimental: This method may be changed or removed in future versions.

Associates AudioSamplePlayback to this AudioStreamPlayback for playing back the audio sample of this stream.

---

void start(from_pos: float = 0.0) 

Starts the stream from the given from_pos, in seconds.

---

void stop() 

Stops the stream.
# AudioStreamPlaybackInteractive

Inherits: AudioStreamPlayback < RefCounted < Object

Playback component of AudioStreamInteractive.

## Description

Playback component of AudioStreamInteractive. Contains functions to change the currently played clip.

## Methods

int | get_current_clip_index() const
void | switch_to_clip(clip_index: int)
void | switch_to_clip_by_name(clip_name: StringName)

---

## Method Descriptions

int get_current_clip_index() const 

Return the index of the currently playing clip. You can use this to get the name of the currently playing clip with AudioStreamInteractive.get_clip_name().

Example: Get the currently playing clip name from inside an AudioStreamPlayer node.

```
var playing_clip_name = stream.get_clip_name(get_stream_playback().get_current_clip_index())
```

---

void switch_to_clip(clip_index: int) 

Switch to a clip (by index).

---

void switch_to_clip_by_name(clip_name: StringName) 

Switch to a clip (by name).
# AudioStreamPlaybackOggVorbis

Inherits: AudioStreamPlaybackResampled < AudioStreamPlayback < RefCounted < Object

Playback class used for AudioStreamOggVorbis.

## Description

Playback component of AudioStreamOggVorbis. Uses OggPacketSequencePlayback for playback data.
# AudioStreamPlaybackPlaylist

Inherits: AudioStreamPlayback < RefCounted < Object

Playback class used for AudioStreamPlaylist.

## Description

Playback component of AudioStreamPlaylist. Handles the playback of multiple AudioStreams in sequence.
# AudioStreamPlaybackPolyphonic

Inherits: AudioStreamPlayback < RefCounted < Object

Playback instance for AudioStreamPolyphonic.

## Description

Playback instance for AudioStreamPolyphonic. After setting the stream property of AudioStreamPlayer, AudioStreamPlayer2D, or AudioStreamPlayer3D, the playback instance can be obtained by calling AudioStreamPlayer.get_stream_playback(), AudioStreamPlayer2D.get_stream_playback() or AudioStreamPlayer3D.get_stream_playback() methods.

## Methods

bool | is_stream_playing(stream: int) const
int | play_stream(stream: AudioStream, from_offset: float = 0, volume_db: float = 0, pitch_scale: float = 1.0, playback_type: PlaybackType = 0, bus: StringName = &"Master")
void | set_stream_pitch_scale(stream: int, pitch_scale: float)
void | set_stream_volume(stream: int, volume_db: float)
void | stop_stream(stream: int)

---

## Constants

INVALID_ID = -1 

Returned by play_stream() in case it could not allocate a stream for playback.

---

## Method Descriptions

bool is_stream_playing(stream: int) const 

Returns true if the stream associated with the given integer ID is still playing. Check play_stream() for information on when this ID becomes invalid.

---

int play_stream(stream: AudioStream, from_offset: float = 0, volume_db: float = 0, pitch_scale: float = 1.0, playback_type: PlaybackType = 0, bus: StringName = &"Master") 

Play an AudioStream at a given offset, volume, pitch scale, playback type, and bus. Playback starts immediately.

The return value is a unique integer ID that is associated to this playback stream and which can be used to control it.

This ID becomes invalid when the stream ends (if it does not loop), when the AudioStreamPlaybackPolyphonic is stopped, or when stop_stream() is called.

This function returns INVALID_ID if the amount of streams currently playing equals AudioStreamPolyphonic.polyphony. If you need a higher amount of maximum polyphony, raise this value.

---

void set_stream_pitch_scale(stream: int, pitch_scale: float) 

Change the stream pitch scale. The stream argument is an integer ID returned by play_stream().

---

void set_stream_volume(stream: int, volume_db: float) 

Change the stream volume (in db). The stream argument is an integer ID returned by play_stream().

---

void stop_stream(stream: int) 

Stop a stream. The stream argument is an integer ID returned by play_stream(), which becomes invalid after calling this function.
# AudioStreamPlaybackResampled

Inherits: AudioStreamPlayback < RefCounted < Object

Inherited By: AudioStreamGeneratorPlayback, AudioStreamPlaybackOggVorbis

Playback class used for resampled AudioStreams.

## Description

Playback class used to mix an AudioStream's audio samples to AudioServer.get_mix_rate() using cubic interpolation.

## Methods

float | _get_stream_sampling_rate() virtual required const
int | _mix_resampled(dst_buffer: AudioFrame*, frame_count: int) virtual required
void | begin_resample()

---

## Method Descriptions

float _get_stream_sampling_rate() virtual required const 

Returns an AudioStream's sample rate, in Hz. Used to perform resampling.

---

int _mix_resampled(dst_buffer: AudioFrame*, frame_count: int) virtual required 

Called by begin_resample() to mix an AudioStream to AudioServer.get_mix_rate(). Uses _get_stream_sampling_rate() as the source sample rate. Returns the number of mixed frames.

---

void begin_resample() 

Called when an AudioStream is played. Clears the cubic interpolation history and starts mixing by calling _mix_resampled().
# AudioStreamPlaybackSynchronized

Inherits: AudioStreamPlayback < RefCounted < Object

Playback class used for AudioStreamSynchronized.

## Description

Playback component of AudioStreamSynchronized. Handles the playback of multiple AudioStreams in synchrony.
# AwaitTweener

Inherits: Tweener < RefCounted < Object

Awaits a specified signal.

## Description

AwaitTweener is used to await a specified signal, allowing asynchronous steps in Tween animation. See Tween.tween_await() for more usage information.

The Tweener.finished signal is emitted when either the awaited signal is received, when timeout is reached, or when the target object is freed.

## Methods

AwaitTweener | set_timeout(timeout: float)

---

## Method Descriptions

AwaitTweener set_timeout(timeout: float) 

Sets the maximum time an AwaitTweener can wait for the signal. Can be used as a safeguard for signals that may never be emitted. If not specified, the tweener will wait indefinitely.
# CallbackTweener

Inherits: Tweener < RefCounted < Object

Calls the specified method after optional delay.

## Description

CallbackTweener is used to call a method in a tweening sequence. See Tween.tween_callback() for more usage information.

The tweener will finish automatically if the callback's target object is freed.

Note: Tween.tween_callback() is the only correct way to create CallbackTweener. Any CallbackTweener created manually will not function correctly.

## Methods

CallbackTweener | set_delay(delay: float)

---

## Method Descriptions

CallbackTweener set_delay(delay: float) 

Makes the callback call delayed by given time in seconds.

Example: Call Node.queue_free() after 2 seconds:

```gdscript
var tween = get_tree().create_tween()
tween.tween_callback(queue_free).set_delay(2)
```
# CameraFeed

Inherits: RefCounted < Object

A camera feed gives you access to a single physical camera attached to your device.

## Description

A camera feed gives you access to a single physical camera attached to your device. When enabled, Godot will start capturing frames from the camera which can then be used. See also CameraServer.

Note: Many cameras will return YCbCr images which are split into two textures and need to be combined in a shader. Godot does this automatically for you if you set the environment to show the camera image in the background.

Note: This class is currently only implemented on Linux, Android, macOS, and iOS. On other platforms no CameraFeeds will be available. To get a CameraFeed on iOS, enable EditorExportPlatformIOS.modules/camera.

## Properties

bool | feed_is_active | false
Transform2D | feed_transform | Transform2D(1, 0, 0, -1, 0, 1)
Array | formats | []

## Methods

bool | _activate_feed() virtual
void | _deactivate_feed() virtual
Array | _get_formats() virtual const
bool | _set_format(index: int, parameters: Dictionary) virtual
FeedDataType | get_datatype() const
int | get_id() const
String | get_name() const
FeedPosition | get_position() const
int | get_texture_tex_id(feed_image_type: FeedImage)
void | set_external(width: int, height: int)
bool | set_format(index: int, parameters: Dictionary)
void | set_name(name: String)
void | set_position(position: FeedPosition)
void | set_rgb_image(rgb_image: Image)
void | set_ycbcr_image(ycbcr_image: Image)
void | set_ycbcr_images(y_image: Image, cbcr_image: Image)

---

## Signals

format_changed() 

Emitted when the format has changed.

---

frame_changed() 

Emitted when a new frame is available.

---

## Enumerations

enum FeedDataType
FeedDataType FEED_NOIMAGE = 0

No image set for the feed.

FeedDataType FEED_RGB = 1

Feed supplies RGB images.

FeedDataType FEED_YCBCR = 2

Feed supplies YCbCr images that need to be converted to RGB.

FeedDataType FEED_YCBCR_SEP = 3

Feed supplies separate Y and CbCr images that need to be combined and converted to RGB.

FeedDataType FEED_EXTERNAL = 4

Feed supplies external image.

---

enum FeedPosition
FeedPosition FEED_UNSPECIFIED = 0

Unspecified position.

FeedPosition FEED_FRONT = 1

Camera is mounted at the front of the device.

FeedPosition FEED_BACK = 2

Camera is mounted at the back of the device.

---

## Property Descriptions

bool feed_is_active = false 

- void set_active(value: bool)
- bool is_active()

If true, the feed is active.

---

Transform2D feed_transform = Transform2D(1, 0, 0, -1, 0, 1) 

- void set_transform(value: Transform2D)
- Transform2D get_transform()

The transform applied to the camera's image.

---

Array formats = [] 

- Array get_formats()

Formats supported by the feed. Each entry is a Dictionary describing format parameters.

---

## Method Descriptions

bool _activate_feed() virtual 

Called when the camera feed is activated.

---

void _deactivate_feed() virtual 

Called when the camera feed is deactivated.

---

Array _get_formats() virtual const 

Override this method to define supported formats of the camera feed.

---

bool _set_format(index: int, parameters: Dictionary) virtual 

Override this method to set the format of the camera feed.

---

FeedDataType get_datatype() const 

Returns feed image data type.

---

int get_id() const 

Returns the unique ID for this feed.

---

String get_name() const 

Returns the camera's name.

---

FeedPosition get_position() const 

Returns the position of camera on the device.

---

int get_texture_tex_id(feed_image_type: FeedImage) 

Returns the texture backend ID (usable by some external libraries that need a handle to a texture to write data).

---

void set_external(width: int, height: int) 

Sets the feed as external feed provided by another library.

---

bool set_format(index: int, parameters: Dictionary) 

Sets the feed format parameters for the given index in the formats array. Returns true on success. By default, the YUYV encoded stream is transformed to FEED_RGB. The YUYV encoded stream output format can be changed by setting parameters's output entry to one of the following:

- "separate" will result in FEED_YCBCR_SEP;
- "grayscale" will result in desaturated FEED_RGB;
- "copy" will result in FEED_YCBCR.

---

void set_name(name: String) 

Sets the camera's name.

---

void set_position(position: FeedPosition) 

Sets the position of this camera.

---

void set_rgb_image(rgb_image: Image) 

Sets RGB image for this feed.

---

void set_ycbcr_image(ycbcr_image: Image) 

Sets YCbCr image for this feed.

---

void set_ycbcr_images(y_image: Image, cbcr_image: Image) 

Sets Y and CbCr images for this feed.
# CameraServer

Inherits: Object

Server keeping track of different cameras accessible in Godot.

## Description

The CameraServer keeps track of different cameras accessible in Godot. These are external cameras such as webcams or the cameras on your phone.

It is notably used to provide AR modules with a video feed from the camera.

Note: This class is currently only implemented on Linux, Android, macOS, and iOS. On other platforms no CameraFeeds will be available. To get a CameraFeed on iOS, enable EditorExportPlatformIOS.modules/camera.

## Properties

bool | monitoring_feeds | false

## Methods

void | add_feed(feed: CameraFeed)
Array[CameraFeed] | feeds()
CameraFeed | get_feed(index: int)
int | get_feed_count()
void | remove_feed(feed: CameraFeed)

---

## Signals

camera_feed_added(id: int) 

Emitted when a CameraFeed is added (e.g. a webcam is plugged in).

---

camera_feed_removed(id: int) 

Emitted when a CameraFeed is removed (e.g. a webcam is unplugged).

---

camera_feeds_updated() 

Emitted when camera feeds are updated.

---

## Enumerations

enum FeedImage
FeedImage FEED_RGBA_IMAGE = 0

The RGBA camera image.

FeedImage FEED_YCBCR_IMAGE = 0

The YCbCr [https://en.wikipedia.org/wiki/YCbCr] camera image.

FeedImage FEED_Y_IMAGE = 0

The Y component camera image.

FeedImage FEED_CBCR_IMAGE = 1

The CbCr component camera image.

---

## Property Descriptions

bool monitoring_feeds = false 

- void set_monitoring_feeds(value: bool)
- bool is_monitoring_feeds()

If true, the server is actively monitoring available camera feeds.

This has a performance cost, so only set it to true when you're actively accessing the camera.

Note: After setting it to true, you can receive updated camera feeds through the camera_feeds_updated signal.

```
func _ready():
    CameraServer.camera_feeds_updated.connect(_on_camera_feeds_updated)
    CameraServer.monitoring_feeds = true
func _on_camera_feeds_updated():
    var feeds = CameraServer.feeds()
```

```
public override void _Ready()
{
    CameraServer.CameraFeedsUpdated += OnCameraFeedsUpdated;
    CameraServer.MonitoringFeeds = true;
}
void OnCameraFeedsUpdated()
{
    var feeds = CameraServer.Feeds();
}
```

---

## Method Descriptions

void add_feed(feed: CameraFeed) 

Adds the camera feed to the camera server.

---

Array[CameraFeed] feeds() 

Returns an array of CameraFeeds.

---

CameraFeed get_feed(index: int) 

Returns the CameraFeed corresponding to the camera with the given index.

---

int get_feed_count() 

Returns the number of CameraFeeds registered.

---

void remove_feed(feed: CameraFeed) 

Removes the specified camera feed.
# CharFXTransform

Inherits: RefCounted < Object

Controls how an individual character will be displayed in a RichTextEffect.

## Description

By setting various properties on this object, you can control how individual characters will be displayed in a RichTextEffect.

## Tutorials

- BBCode in RichTextLabel

## Properties

Color | color | Color(0, 0, 0, 1)
float | elapsed_time | 0.0
Dictionary | env | {}
RID | font | RID()
int | glyph_count | 0
int | glyph_flags | 0
int | glyph_index | 0
Vector2 | offset | Vector2(0, 0)
bool | outline | false
Vector2i | range | Vector2i(0, 0)
int | relative_index | 0
Transform2D | transform | Transform2D(1, 0, 0, 1, 0, 0)
bool | visible | true

---

## Property Descriptions

Color color = Color(0, 0, 0, 1) 

- void set_color(value: Color)
- Color get_color()

The color the character will be drawn with.

---

float elapsed_time = 0.0 

- void set_elapsed_time(value: float)
- float get_elapsed_time()

The time elapsed since the RichTextLabel was added to the scene tree (in seconds). Time stops when the RichTextLabel is paused (see Node.process_mode). Resets when the text in the RichTextLabel is changed.

Note: Time still passes while the RichTextLabel is hidden.

---

Dictionary env = {} 

- void set_environment(value: Dictionary)
- Dictionary get_environment()

Contains the arguments passed in the opening BBCode tag. By default, arguments are strings; if their contents match a type such as bool, int or float, they will be converted automatically. Color codes in the form #rrggbb or #rgb will be converted to an opaque Color. String arguments may not contain spaces, even if they're quoted. If present, quotes will also be present in the final string.

For example, the opening BBCode tag [example foo=hello bar=true baz=42 color=#ffffff] will map to the following Dictionary:

```gdscript
{"foo": "hello", "bar": true, "baz": 42, "color": Color(1, 1, 1, 1)}
```

---

RID font = RID() 

- void set_font(value: RID)
- RID get_font()

TextServer RID of the font used to render glyph, this value can be used with TextServer.font_* methods to retrieve font information.

Note: Read-only. Setting this property won't affect drawing.

---

int glyph_count = 0 

- void set_glyph_count(value: int)
- int get_glyph_count()

Number of glyphs in the grapheme cluster. This value is set in the first glyph of a cluster.

Note: Read-only. Setting this property won't affect drawing.

---

int glyph_flags = 0 

- void set_glyph_flags(value: int)
- int get_glyph_flags()

Glyph flags. See GraphemeFlag for more info.

Note: Read-only. Setting this property won't affect drawing.

---

int glyph_index = 0 

- void set_glyph_index(value: int)
- int get_glyph_index()

Glyph index specific to the font. If you want to replace this glyph, use TextServer.font_get_glyph_index() with font to get a new glyph index for a single character.

---

Vector2 offset = Vector2(0, 0) 

- void set_offset(value: Vector2)
- Vector2 get_offset()

The position offset the character will be drawn with (in pixels).

---

bool outline = false 

- void set_outline(value: bool)
- bool is_outline()

If true, FX transform is called for outline drawing.

Note: Read-only. Setting this property won't affect drawing.

---

Vector2i range = Vector2i(0, 0) 

- void set_range(value: Vector2i)
- Vector2i get_range()

Absolute character range in the string, corresponding to the glyph.

Note: Read-only. Setting this property won't affect drawing.

---

int relative_index = 0 

- void set_relative_index(value: int)
- int get_relative_index()

The character offset of the glyph, relative to the current RichTextEffect custom block.

Note: Read-only. Setting this property won't affect drawing.

---

Transform2D transform = Transform2D(1, 0, 0, 1, 0, 0) 

- void set_transform(value: Transform2D)
- Transform2D get_transform()

The current transform of the current glyph. It can be overridden (for example, by driving the position and rotation from a curve). You can also alter the existing value to apply transforms on top of other effects.

---

bool visible = true 

- void set_visibility(value: bool)
- bool is_visible()

If true, the character will be drawn. If false, the character will be hidden. Characters around hidden characters will reflow to take the space of hidden characters. If this is not desired, set their color to Color(1, 1, 1, 0) instead.
# ClassDB

Inherits: Object

A class information repository.

## Description

Provides access to metadata stored for every available engine class.

Note: Script-defined classes with class_name are not part of ClassDB, so they will not return reflection data such as a method or property list. However, GDExtension-defined classes are part of ClassDB, so they will return reflection data.

## Methods

bool | can_instantiate(class: StringName) const
Variant | class_call_static(class: StringName, method: StringName, ...) vararg
bool | class_exists(class: StringName) const
APIType | class_get_api_type(class: StringName) const
PackedStringArray | class_get_enum_constants(class: StringName, enum: StringName, no_inheritance: bool = false) const
PackedStringArray | class_get_enum_list(class: StringName, no_inheritance: bool = false) const
int | class_get_integer_constant(class: StringName, name: StringName) const
StringName | class_get_integer_constant_enum(class: StringName, name: StringName, no_inheritance: bool = false) const
PackedStringArray | class_get_integer_constant_list(class: StringName, no_inheritance: bool = false) const
int | class_get_method_argument_count(class: StringName, method: StringName, no_inheritance: bool = false) const
Array[Dictionary] | class_get_method_list(class: StringName, no_inheritance: bool = false) const
Variant | class_get_property(object: Object, property: StringName) const
Variant | class_get_property_default_value(class: StringName, property: StringName) const
StringName | class_get_property_getter(class: StringName, property: StringName)
Array[Dictionary] | class_get_property_list(class: StringName, no_inheritance: bool = false) const
StringName | class_get_property_setter(class: StringName, property: StringName)
Dictionary | class_get_signal(class: StringName, signal: StringName) const
Array[Dictionary] | class_get_signal_list(class: StringName, no_inheritance: bool = false) const
bool | class_has_enum(class: StringName, name: StringName, no_inheritance: bool = false) const
bool | class_has_integer_constant(class: StringName, name: StringName) const
bool | class_has_method(class: StringName, method: StringName, no_inheritance: bool = false) const
bool | class_has_signal(class: StringName, signal: StringName) const
Error | class_set_property(object: Object, property: StringName, value: Variant) const
PackedStringArray | get_class_list() const
PackedStringArray | get_inheriters_from_class(class: StringName) const
StringName | get_parent_class(class: StringName) const
Variant | instantiate(class: StringName) const
bool | is_class_enabled(class: StringName) const
bool | is_class_enum_bitfield(class: StringName, enum: StringName, no_inheritance: bool = false) const
bool | is_parent_class(class: StringName, inherits: StringName) const

---

## Enumerations

enum APIType
APIType API_CORE = 0

Native Core class type.

APIType API_EDITOR = 1

Native Editor class type.

APIType API_EXTENSION = 2

GDExtension class type.

APIType API_EDITOR_EXTENSION = 3

GDExtension Editor class type.

APIType API_NONE = 4

Unknown class type.

---

## Method Descriptions

bool can_instantiate(class: StringName) const 

Returns true if objects can be instantiated from the specified class, otherwise returns false.

---

Variant class_call_static(class: StringName, method: StringName, ...) vararg 

Calls a static method on a class.

---

bool class_exists(class: StringName) const 

Returns whether the specified class is available or not.

---

APIType class_get_api_type(class: StringName) const 

Returns the API type of the specified class.

---

PackedStringArray class_get_enum_constants(class: StringName, enum: StringName, no_inheritance: bool = false) const 

Returns an array with all the keys in enum of class or its ancestry.

---

PackedStringArray class_get_enum_list(class: StringName, no_inheritance: bool = false) const 

Returns an array with all the enums of class or its ancestry.

---

int class_get_integer_constant(class: StringName, name: StringName) const 

Returns the value of the integer constant name of class or its ancestry. Always returns 0 when the constant could not be found.

---

StringName class_get_integer_constant_enum(class: StringName, name: StringName, no_inheritance: bool = false) const 

Returns which enum the integer constant name of class or its ancestry belongs to.

---

PackedStringArray class_get_integer_constant_list(class: StringName, no_inheritance: bool = false) const 

Returns an array with the names all the integer constants of class or its ancestry.

---

int class_get_method_argument_count(class: StringName, method: StringName, no_inheritance: bool = false) const 

Returns the number of arguments of the method method of class or its ancestry if no_inheritance is false.

---

Array[Dictionary] class_get_method_list(class: StringName, no_inheritance: bool = false) const 

Returns an array with all the methods of class or its ancestry if no_inheritance is false. Every element of the array is a Dictionary with the following keys: args, default_args, flags, id, name, return: (class_name, hint, hint_string, name, type, usage).

Note: In exported release builds the debug info is not available, so the returned dictionaries will contain only method names.

---

Variant class_get_property(object: Object, property: StringName) const 

Returns the value of property of object or its ancestry.

---

Variant class_get_property_default_value(class: StringName, property: StringName) const 

Returns the default value of property of class or its ancestor classes.

---

StringName class_get_property_getter(class: StringName, property: StringName) 

Returns the getter method name of property of class.

---

Array[Dictionary] class_get_property_list(class: StringName, no_inheritance: bool = false) const 

Returns an array with all the properties of class or its ancestry if no_inheritance is false.

---

StringName class_get_property_setter(class: StringName, property: StringName) 

Returns the setter method name of property of class.

---

Dictionary class_get_signal(class: StringName, signal: StringName) const 

Returns the signal data of class or its ancestry. The returned value is a Dictionary with the following keys: args, default_args, flags, id, name, return: (class_name, hint, hint_string, name, type, usage).

---

Array[Dictionary] class_get_signal_list(class: StringName, no_inheritance: bool = false) const 

Returns an array with all the signals of class or its ancestry if no_inheritance is false. Every element of the array is a Dictionary as described in class_get_signal().

---

bool class_has_enum(class: StringName, name: StringName, no_inheritance: bool = false) const 

Returns whether class or its ancestry has an enum called name or not.

---

bool class_has_integer_constant(class: StringName, name: StringName) const 

Returns whether class or its ancestry has an integer constant called name or not.

---

bool class_has_method(class: StringName, method: StringName, no_inheritance: bool = false) const 

Returns whether class (or its ancestry if no_inheritance is false) has a method called method or not.

---

bool class_has_signal(class: StringName, signal: StringName) const 

Returns whether class or its ancestry has a signal called signal or not.

---

Error class_set_property(object: Object, property: StringName, value: Variant) const 

Sets property value of object to value.

---

PackedStringArray get_class_list() const 

Returns the names of all engine classes available.

Note: Script-defined classes with class_name are not included in this list. Use ProjectSettings.get_global_class_list() to get a list of script-defined classes instead.

---

PackedStringArray get_inheriters_from_class(class: StringName) const 

Returns the names of all engine classes that directly or indirectly inherit from class.

---

StringName get_parent_class(class: StringName) const 

Returns the parent class of class.

---

Variant instantiate(class: StringName) const 

Creates an instance of class.

---

bool is_class_enabled(class: StringName) const 

Returns whether this class is enabled or not.

---

bool is_class_enum_bitfield(class: StringName, enum: StringName, no_inheritance: bool = false) const 

Returns whether class (or its ancestor classes if no_inheritance is false) has an enum called enum that is a bitfield.

---

bool is_parent_class(class: StringName, inherits: StringName) const 

Returns whether inherits is an ancestor of class or not.
# ConfigFile

Inherits: RefCounted < Object

Helper class to handle INI-style files.

## Description

This helper class can be used to store Variant values on the filesystem using INI-style formatting. The stored values are identified by a section and a key:

```
[section]
some_key=42
string_example="Hello World3D!"
a_vector=Vector3(1, 0, 2)
```

The stored data can be saved to or parsed from a file, though ConfigFile objects can also be used directly without accessing the filesystem.

The following example shows how to create a simple ConfigFile and save it on disc:

```
# Create new ConfigFile object.
var config = ConfigFile.new()
# Store some values.
config.set_value("Player1", "player_name", "Steve")
config.set_value("Player1", "best_score", 10)
config.set_value("Player2", "player_name", "V3geta")
config.set_value("Player2", "best_score", 9001)
# Save it to a file (overwrite if already exists).
config.save("user://scores.cfg")
```

```
// Create new ConfigFile object.
var config = new ConfigFile();
// Store some values.
config.SetValue("Player1", "player_name", "Steve");
config.SetValue("Player1", "best_score", 10);
config.SetValue("Player2", "player_name", "V3geta");
config.SetValue("Player2", "best_score", 9001);
// Save it to a file (overwrite if already exists).
config.Save("user://scores.cfg");
```

This example shows how the above file could be loaded:

```
var score_data = {}
var config = ConfigFile.new()
# Load data from a file.
var err = config.load("user://scores.cfg")
# If the file didn't load, ignore it.
if err != OK:
    return
# Iterate over all sections.
for player in config.get_sections():
    # Fetch the data for each section.
    var player_name = config.get_value(player, "player_name")
    var player_score = config.get_value(player, "best_score")
    score_data[player_name] = player_score
```

```
var score_data = new Godot.Collections.Dictionary();
var config = new ConfigFile();
// Load data from a file.
Error err = config.Load("user://scores.cfg");
// If the file didn't load, ignore it.
if (err != Error.Ok)
{
    return;
}
// Iterate over all sections.
foreach (String player in config.GetSections())
{
    // Fetch the data for each section.
    var player_name = (String)config.GetValue(player, "player_name");
    var player_score = (int)config.GetValue(player, "best_score");
    score_data[player_name] = player_score;
}
```

Any operation that mutates the ConfigFile such as set_value(), clear(), or erase_section(), only changes what is loaded in memory. If you want to write the change to a file, you have to save the changes with save(), save_encrypted(), or save_encrypted_pass().

Keep in mind that section and property names can't contain spaces. Anything after a space will be ignored on save and on load.

ConfigFiles can also contain manually written comment lines starting with a semicolon (;). Those lines will be ignored when parsing the file. Note that comments will be lost when saving the ConfigFile. This can still be useful for dedicated server configuration files, which are typically never overwritten without explicit user action.

Note: The file extension given to a ConfigFile does not have any impact on its formatting or behavior. By convention, the .cfg extension is used here, but any other extension such as .ini is also valid. Since neither .cfg nor .ini are standardized, Godot's ConfigFile formatting may differ from files written by other programs.

## Methods

void | clear()
String | encode_to_text() const
void | erase_section(section: String)
void | erase_section_key(section: String, key: String)
PackedStringArray | get_section_keys(section: String) const
PackedStringArray | get_sections() const
Variant | get_value(section: String, key: String, default: Variant = null) const
bool | has_section(section: String) const
bool | has_section_key(section: String, key: String) const
Error | load(path: String)
Error | load_encrypted(path: String, key: PackedByteArray)
Error | load_encrypted_pass(path: String, password: String)
Error | parse(data: String)
Error | save(path: String)
Error | save_encrypted(path: String, key: PackedByteArray)
Error | save_encrypted_pass(path: String, password: String)
void | set_value(section: String, key: String, value: Variant)

---

## Method Descriptions

void clear() 

Removes the entire contents of the config.

---

String encode_to_text() const 

Obtain the text version of this config file (the same text that would be written to a file).

---

void erase_section(section: String) 

Deletes the specified section along with all the key-value pairs inside. Raises an error if the section does not exist.

---

void erase_section_key(section: String, key: String) 

Deletes the specified key in a section. Raises an error if either the section or the key do not exist.

---

PackedStringArray get_section_keys(section: String) const 

Returns an array of all defined key identifiers in the specified section. Raises an error and returns an empty array if the section does not exist.

---

PackedStringArray get_sections() const 

Returns an array of all defined section identifiers.

---

Variant get_value(section: String, key: String, default: Variant = null) const 

Returns the current value for the specified section and key. If either the section or the key do not exist, the method returns the fallback default value. If default is not specified or set to null, an error is also raised.

---

bool has_section(section: String) const 

Returns true if the specified section exists.

---

bool has_section_key(section: String, key: String) const 

Returns true if the specified section-key pair exists.

---

Error load(path: String) 

Loads the config file specified as a parameter. The file's contents are parsed and loaded in the ConfigFile object which the method was called on.

Returns @GlobalScope.OK on success, or one of the other Error values if the operation failed.

---

Error load_encrypted(path: String, key: PackedByteArray) 

Loads the encrypted config file specified as a parameter, using the provided key to decrypt it. The file's contents are parsed and loaded in the ConfigFile object which the method was called on.

Returns @GlobalScope.OK on success, or one of the other Error values if the operation failed.

---

Error load_encrypted_pass(path: String, password: String) 

Loads the encrypted config file specified as a parameter, using the provided password to decrypt it. The file's contents are parsed and loaded in the ConfigFile object which the method was called on.

Returns @GlobalScope.OK on success, or one of the other Error values if the operation failed.

---

Error parse(data: String) 

Parses the passed string as the contents of a config file. The string is parsed and loaded in the ConfigFile object which the method was called on.

Returns @GlobalScope.OK on success, or one of the other Error values if the operation failed.

---

Error save(path: String) 

Saves the contents of the ConfigFile object to the file specified as a parameter. The output file uses an INI-style structure.

Returns @GlobalScope.OK on success, or one of the other Error values if the operation failed.

---

Error save_encrypted(path: String, key: PackedByteArray) 

Saves the contents of the ConfigFile object to the AES-256 encrypted file specified as a parameter, using the provided key to encrypt it. The output file uses an INI-style structure.

Returns @GlobalScope.OK on success, or one of the other Error values if the operation failed.

---

Error save_encrypted_pass(path: String, password: String) 

Saves the contents of the ConfigFile object to the AES-256 encrypted file specified as a parameter, using the provided password to encrypt it. The output file uses an INI-style structure.

Returns @GlobalScope.OK on success, or one of the other Error values if the operation failed.

---

void set_value(section: String, key: String, value: Variant) 

Assigns a value to the specified key of the specified section. If either the section or the key do not exist, they are created. Passing a null value deletes the specified key if it exists, and deletes the section if it ends up empty once the key has been removed.
# Crypto

Inherits: RefCounted < Object

Provides access to advanced cryptographic functionalities.

## Description

The Crypto class provides access to advanced cryptographic functionalities.

Currently, this includes asymmetric key encryption/decryption, signing/verification, and generating cryptographically secure random bytes, RSA keys, HMAC digests, and self-signed X509Certificates.

```
var crypto = Crypto.new()
# Generate new RSA key.
var key = crypto.generate_rsa(4096)
# Generate new self-signed certificate with the given key.
var cert = crypto.generate_self_signed_certificate(key, "CN=mydomain.com,O=My Game Company,C=IT")
# Save key and certificate in the user folder.
key.save("user://generated.key")
cert.save("user://generated.crt")
# Encryption
var data = "Some data"
var encrypted = crypto.encrypt(key, data.to_utf8_buffer())
# Decryption
var decrypted = crypto.decrypt(key, encrypted)
# Signing
var signature = crypto.sign(HashingContext.HASH_SHA256, data.sha256_buffer(), key)
# Verifying
var verified = crypto.verify(HashingContext.HASH_SHA256, data.sha256_buffer(), signature, key)
# Checks
assert(verified)
assert(data.to_utf8_buffer() == decrypted)
```

```
using Godot;
using System.Diagnostics;
Crypto crypto = new Crypto();
// Generate new RSA key.
CryptoKey key = crypto.GenerateRsa(4096);
// Generate new self-signed certificate with the given key.
X509Certificate cert = crypto.GenerateSelfSignedCertificate(key, "CN=mydomain.com,O=My Game Company,C=IT");
// Save key and certificate in the user folder.
key.Save("user://generated.key");
cert.Save("user://generated.crt");
// Encryption
string data = "Some data";
byte[] encrypted = crypto.Encrypt(key, data.ToUtf8Buffer());
// Decryption
byte[] decrypted = crypto.Decrypt(key, encrypted);
// Signing
byte[] signature = crypto.Sign(HashingContext.HashType.Sha256, Data.Sha256Buffer(), key);
// Verifying
bool verified = crypto.Verify(HashingContext.HashType.Sha256, Data.Sha256Buffer(), signature, key);
// Checks
Debug.Assert(verified);
Debug.Assert(data.ToUtf8Buffer() == decrypted);
```

## Methods

bool | constant_time_compare(trusted: PackedByteArray, received: PackedByteArray)
PackedByteArray | decrypt(key: CryptoKey, ciphertext: PackedByteArray)
PackedByteArray | encrypt(key: CryptoKey, plaintext: PackedByteArray)
PackedByteArray | generate_random_bytes(size: int)
CryptoKey | generate_rsa(size: int)
X509Certificate | generate_self_signed_certificate(key: CryptoKey, issuer_name: String = "CN=myserver,O=myorganisation,C=IT", not_before: String = "20140101000000", not_after: String = "20340101000000")
PackedByteArray | hmac_digest(hash_type: HashType, key: PackedByteArray, msg: PackedByteArray)
PackedByteArray | sign(hash_type: HashType, hash: PackedByteArray, key: CryptoKey)
bool | verify(hash_type: HashType, hash: PackedByteArray, signature: PackedByteArray, key: CryptoKey)

---

## Method Descriptions

bool constant_time_compare(trusted: PackedByteArray, received: PackedByteArray) 

Compares two PackedByteArrays for equality without leaking timing information in order to prevent timing attacks.

See this blog post [https://paragonie.com/blog/2015/11/preventing-timing-attacks-on-string-comparison-with-double-hmac-strategy] for more information.

---

PackedByteArray decrypt(key: CryptoKey, ciphertext: PackedByteArray) 

Decrypt the given ciphertext with the provided private key.

Note: The maximum size of accepted ciphertext is limited by the key size.

---

PackedByteArray encrypt(key: CryptoKey, plaintext: PackedByteArray) 

Encrypt the given plaintext with the provided public key.

Note: The maximum size of accepted plaintext is limited by the key size.

---

PackedByteArray generate_random_bytes(size: int) 

Generates a PackedByteArray of cryptographically secure random bytes with given size.

---

CryptoKey generate_rsa(size: int) 

Generates an RSA CryptoKey that can be used for creating self-signed certificates and passed to StreamPeerTLS.accept_stream().

---

X509Certificate generate_self_signed_certificate(key: CryptoKey, issuer_name: String = "CN=myserver,O=myorganisation,C=IT", not_before: String = "20140101000000", not_after: String = "20340101000000") 

Generates a self-signed X509Certificate from the given CryptoKey and issuer_name. The certificate validity will be defined by not_before and not_after (first valid date and last valid date). The issuer_name must contain at least "CN=" (common name, i.e. the domain name), "O=" (organization, i.e. your company name), "C=" (country, i.e. 2 lettered ISO-3166 code of the country the organization is based in).

A small example to generate an RSA key and an X509 self-signed certificate.

```
var crypto = Crypto.new()
# Generate 4096 bits RSA key.
var key = crypto.generate_rsa(4096)
# Generate self-signed certificate using the given key.
var cert = crypto.generate_self_signed_certificate(key, "CN=example.com,O=A Game Company,C=IT")
```

```
var crypto = new Crypto();
// Generate 4096 bits RSA key.
CryptoKey key = crypto.GenerateRsa(4096);
// Generate self-signed certificate using the given key.
X509Certificate cert = crypto.GenerateSelfSignedCertificate(key, "CN=mydomain.com,O=My Game Company,C=IT");
```

---

PackedByteArray hmac_digest(hash_type: HashType, key: PackedByteArray, msg: PackedByteArray) 

Generates an HMAC [https://en.wikipedia.org/wiki/HMAC] digest of msg using key. The hash_type parameter is the hashing algorithm that is used for the inner and outer hashes.

Currently, only HashingContext.HASH_SHA256 and HashingContext.HASH_SHA1 are supported.

---

PackedByteArray sign(hash_type: HashType, hash: PackedByteArray, key: CryptoKey) 

Sign a given hash of type hash_type with the provided private key.

---

bool verify(hash_type: HashType, hash: PackedByteArray, signature: PackedByteArray, key: CryptoKey) 

Verify that a given signature for hash of type hash_type against the provided public key.
# DirAccess

Inherits: RefCounted < Object

Provides methods for managing directories and their content.

## Description

This class is used to manage directories and their content, even outside of the project folder.

DirAccess can't be instantiated directly. Instead it is created with a static method that takes a path for which it will be opened.

Most of the methods have a static alternative that can be used without creating a DirAccess. Static methods only support absolute paths (including res:// and user://).

```gdscript
# Standard
var dir = DirAccess.open("user://levels")
dir.make_dir("world1")
# Static
DirAccess.make_dir_absolute("user://levels/world1")
```

Note: Accessing project ("res://") directories once exported may behave unexpectedly as some files are converted to engine-specific formats and their original source files may not be present in the expected PCK package. Because of this, to access resources in an exported project, it is recommended to use ResourceLoader instead of FileAccess.

Here is an example on how to iterate through the files of a directory:

```
func dir_contents(path):
    var dir = DirAccess.open(path)
    if dir:
        dir.list_dir_begin()
        var file_name = dir.get_next()
        while file_name != "":
            if dir.current_is_dir():
                print("Found directory: " + file_name)
            else:
                print("Found file: " + file_name)
            file_name = dir.get_next()
    else:
        print("An error occurred when trying to access the path.")
```

```
public void DirContents(string path)
{
    using var dir = DirAccess.Open(path);
    if (dir != null)
    {
        dir.ListDirBegin();
        string fileName = dir.GetNext();
        while (fileName != "")
        {
            if (dir.CurrentIsDir())
            {
                GD.Print($"Found directory: {fileName}");
            }
            else
            {
                GD.Print($"Found file: {fileName}");
            }
            fileName = dir.GetNext();
        }
    }
    else
    {
        GD.Print("An error occurred when trying to access the path.");
    }
}
```

Keep in mind that file names may change or be remapped after export. If you want to see the actual resource file list as it appears in the editor, use ResourceLoader.list_directory() instead.

## Tutorials

- File system

## Properties

bool | include_hidden
bool | include_navigational

## Methods

Error | change_dir(to_dir: String)
Error | copy(from: String, to: String, chmod_flags: int = -1)
Error | copy_absolute(from: String, to: String, chmod_flags: int = -1) static
Error | create_link(source: String, target: String)
DirAccess | create_temp(prefix: String = "", keep: bool = false) static
bool | current_is_dir() const
bool | dir_exists(path: String)
bool | dir_exists_absolute(path: String) static
bool | file_exists(path: String)
String | get_current_dir(include_drive: bool = true) const
int | get_current_drive()
PackedStringArray | get_directories()
PackedStringArray | get_directories_at(path: String) static
int | get_drive_count() static
String | get_drive_label(idx: int) static
String | get_drive_name(idx: int) static
PackedStringArray | get_files()
PackedStringArray | get_files_at(path: String) static
String | get_filesystem_type() const
String | get_next()
Error | get_open_error() static
int | get_space_left()
bool | is_bundle(path: String) const
bool | is_case_sensitive(path: String) const
bool | is_equivalent(path_a: String, path_b: String) const
bool | is_link(path: String)
Error | list_dir_begin()
void | list_dir_end()
Error | make_dir(path: String)
Error | make_dir_absolute(path: String) static
Error | make_dir_recursive(path: String)
Error | make_dir_recursive_absolute(path: String) static
DirAccess | open(path: String) static
String | read_link(path: String)
Error | remove(path: String)
Error | remove_absolute(path: String) static
Error | rename(from: String, to: String)
Error | rename_absolute(from: String, to: String) static

---

## Property Descriptions

bool include_hidden 

- void set_include_hidden(value: bool)
- bool get_include_hidden()

If true, hidden files are included when navigating the directory.

Affects list_dir_begin(), get_directories() and get_files().

---

bool include_navigational 

- void set_include_navigational(value: bool)
- bool get_include_navigational()

If true, . and .. are included when navigating the directory.

Affects list_dir_begin() and get_directories().

---

## Method Descriptions

Error change_dir(to_dir: String) 

Changes the currently opened directory to the one passed as an argument. The argument can be relative to the current directory (e.g. newdir or ../newdir), or an absolute path (e.g. /tmp/newdir or res://somedir/newdir).

Returns one of the Error code constants (@GlobalScope.OK on success).

Note: The new directory must be within the same scope, e.g. when you had opened a directory inside res://, you can't change it to user:// directory. If you need to open a directory in another access scope, use open() to create a new instance instead.

---

Error copy(from: String, to: String, chmod_flags: int = -1) 

Copies the from file to the to destination. Both arguments should be paths to files, either relative or absolute. If the destination file exists and is not access-protected, it will be overwritten.

If chmod_flags is different than -1, the Unix permissions for the destination path will be set to the provided value, if available on the current operating system.

Returns one of the Error code constants (@GlobalScope.OK on success).

---

Error copy_absolute(from: String, to: String, chmod_flags: int = -1) static 

Static version of copy(). Supports only absolute paths.

---

Error create_link(source: String, target: String) 

Creates symbolic link between files or folders.

Note: On Windows, this method works only if the application is running with elevated privileges or Developer Mode is enabled.

Note: This method is implemented on macOS, Linux, and Windows.

---

DirAccess create_temp(prefix: String = "", keep: bool = false) static 

Creates a temporary directory. This directory will be freed when the returned DirAccess is freed.

If prefix is not empty, it will be prefixed to the directory name, separated by a -.

If keep is true, the directory is not deleted when the returned DirAccess is freed.

Returns null if opening the directory failed. You can use get_open_error() to check the error that occurred.

---

bool current_is_dir() const 

Returns whether the current item processed with the last get_next() call is a directory (. and .. are considered directories).

---

bool dir_exists(path: String) 

Returns whether the target directory exists. The argument can be relative to the current directory, or an absolute path.

Note: The returned bool in the editor and after exporting when used on a path in the res:// directory may be different. Some files are converted to engine-specific formats when exported, potentially changing the directory structure.

---

bool dir_exists_absolute(path: String) static 

Static version of dir_exists(). Supports only absolute paths.

Note: The returned bool in the editor and after exporting when used on a path in the res:// directory may be different. Some files are converted to engine-specific formats when exported, potentially changing the directory structure.

---

bool file_exists(path: String) 

Returns whether the target file exists. The argument can be relative to the current directory, or an absolute path.

For a static equivalent, use FileAccess.file_exists().

Note: Many resources types are imported (e.g. textures or sound files), and their source asset will not be included in the exported game, as only the imported version is used. See ResourceLoader.exists() for an alternative approach that takes resource remapping into account.

---

String get_current_dir(include_drive: bool = true) const 

Returns the absolute path to the currently opened directory (e.g. res://folder or C:\tmp\folder).

---

int get_current_drive() 

Returns the currently opened directory's drive index. See get_drive_name() to convert returned index to the name of the drive.

---

PackedStringArray get_directories() 

Returns a PackedStringArray containing filenames of the directory contents, excluding files. The array is sorted alphabetically.

Affected by include_hidden and include_navigational.

Note: The returned directories in the editor and after exporting in the res:// directory may differ as some files are converted to engine-specific formats when exported.

---

PackedStringArray get_directories_at(path: String) static 

Returns a PackedStringArray containing filenames of the directory contents, excluding files, at the given path. The array is sorted alphabetically.

Use get_directories() if you want more control of what gets included.

Note: The returned directories in the editor and after exporting in the res:// directory may differ as some files are converted to engine-specific formats when exported.

---

int get_drive_count() static 

On Windows, returns the number of drives (partitions) mounted on the current filesystem.

On macOS and Android, returns the number of mounted volumes.

On Linux, returns the number of mounted volumes and GTK 3 bookmarks.

On other platforms, the method returns 0.

---

String get_drive_label(idx: int) static 

On Windows, returns the label of the drive (partition) passed as an argument.

On other platforms, or if the requested drive does not exist, returns an empty String.

---

String get_drive_name(idx: int) static 

On Windows, returns the name of the drive (partition) passed as an argument (e.g. C:).

On macOS, returns the path to the mounted volume passed as an argument.

On Linux, returns the path to the mounted volume or GTK 3 bookmark passed as an argument.

On Android (API level 30+), returns the path to the mounted volume as an argument.

On other platforms, or if the requested drive does not exist, returns an empty String.

---

PackedStringArray get_files() 

Returns a PackedStringArray containing filenames of the directory contents, excluding directories. The array is sorted alphabetically.

Affected by include_hidden.

Note: When used on a res:// path in an exported project, only the files actually included in the PCK at the given folder level are returned. In practice, this means that since imported resources are stored in a top-level .godot/ folder, only paths to *.gd and *.import files are returned (plus a few files such as project.godot or project.binary and the project icon). In an exported project, the list of returned files will also vary depending on whether ProjectSettings.editor/export/convert_text_resources_to_binary is true.

---

PackedStringArray get_files_at(path: String) static 

Returns a PackedStringArray containing filenames of the directory contents, excluding directories, at the given path. The array is sorted alphabetically.

Use get_files() if you want more control of what gets included.

Note: When used on a res:// path in an exported project, only the files included in the PCK at the given folder level are returned. In practice, this means that since imported resources are stored in a top-level .godot/ folder, only paths to .gd and .import files are returned (plus a few other files, such as project.godot or project.binary and the project icon). In an exported project, the list of returned files will also vary depending on ProjectSettings.editor/export/convert_text_resources_to_binary.

---

String get_filesystem_type() const 

Returns file system type name of the current directory's disk. Returned values are uppercase strings like NTFS, FAT32, EXFAT, APFS, EXT4, BTRFS, and so on.

Note: This method is implemented on macOS, Linux, Windows and for PCK virtual file system.

---

String get_next() 

Returns the next element (file or directory) in the current directory.

The name of the file or directory is returned (and not its full path). Once the stream has been fully processed, the method returns an empty String and closes the stream automatically (i.e. list_dir_end() would not be mandatory in such a case).

---

Error get_open_error() static 

Returns the result of the last open() call in the current thread.

---

int get_space_left() 

Returns the available space on the current directory's disk, in bytes. Returns 0 if the platform-specific method to query the available space fails.

---

bool is_bundle(path: String) const 

Returns true if the directory is a macOS bundle.

Note: This method is implemented on macOS.

---

bool is_case_sensitive(path: String) const 

Returns true if the file system or directory use case sensitive file names.

Note: This method is implemented on macOS, Linux (for EXT4 and F2FS filesystems only) and Windows. On other platforms, it always returns true.

---

bool is_equivalent(path_a: String, path_b: String) const 

Returns true if paths path_a and path_b resolve to the same file system object. Returns false otherwise, even if the files are bit-for-bit identical (e.g., identical copies of the file that are not symbolic links).

---

bool is_link(path: String) 

Returns true if the file or directory is a symbolic link, directory junction, or other reparse point.

Note: This method is implemented on macOS, Linux, and Windows.

---

Error list_dir_begin() 

Initializes the stream used to list all files and directories using the get_next() function, closing the currently opened stream if needed. Once the stream has been processed, it should typically be closed with list_dir_end().

Affected by include_hidden and include_navigational.

Note: The order of files and directories returned by this method is not deterministic, and can vary between operating systems. If you want a list of all files or folders sorted alphabetically, use get_files() or get_directories().

---

void list_dir_end() 

Closes the current stream opened with list_dir_begin() (whether it has been fully processed with get_next() does not matter).

---

Error make_dir(path: String) 

Creates a directory. The argument can be relative to the current directory, or an absolute path. The target directory should be placed in an already existing directory (to create the full path recursively, see make_dir_recursive()).

Returns one of the Error code constants (@GlobalScope.OK on success).

---

Error make_dir_absolute(path: String) static 

Static version of make_dir(). Supports only absolute paths.

---

Error make_dir_recursive(path: String) 

Creates a target directory and all necessary intermediate directories in its path, by calling make_dir() recursively. The argument can be relative to the current directory, or an absolute path.

Returns one of the Error code constants (@GlobalScope.OK on success).

---

Error make_dir_recursive_absolute(path: String) static 

Static version of make_dir_recursive(). Supports only absolute paths.

---

DirAccess open(path: String) static 

Creates a new DirAccess object and opens an existing directory of the filesystem. The path argument can be within the project tree (res://folder), the user directory (user://folder) or an absolute path of the user filesystem (e.g. /tmp/folder or C:\tmp\folder).

Returns null if opening the directory failed. You can use get_open_error() to check the error that occurred.

---

String read_link(path: String) 

Returns target of the symbolic link.

Note: This method is implemented on macOS, Linux, and Windows.

---

Error remove(path: String) 

Permanently deletes the target file or an empty directory. The argument can be relative to the current directory, or an absolute path. If the target directory is not empty, the operation will fail.

If you don't want to delete the file/directory permanently, use OS.move_to_trash() instead.

Returns one of the Error code constants (@GlobalScope.OK on success).

---

Error remove_absolute(path: String) static 

Static version of remove(). Supports only absolute paths.

---

Error rename(from: String, to: String) 

Renames (move) the from file or directory to the to destination. Both arguments should be paths to files or directories, either relative or absolute. If the destination file or directory exists and is not access-protected, it will be overwritten.

Returns one of the Error code constants (@GlobalScope.OK on success).

---

Error rename_absolute(from: String, to: String) static 

Static version of rename(). Supports only absolute paths.
# DisplayServer

Inherits: Object

A server interface for low-level window management.

## Description

DisplayServer handles everything related to window management. It is separated from OS as a single operating system may support multiple display servers.

Headless mode: Starting the engine with the --headless command line argument disables all rendering and window management functions. Most functions from DisplayServer will return dummy values in this case.

## Methods

RID | accessibility_create_element(window_id: int, role: AccessibilityRole)
RID | accessibility_create_sub_element(parent_rid: RID, role: AccessibilityRole, insert_pos: int = -1)
RID | accessibility_create_sub_text_edit_elements(parent_rid: RID, shaped_text: RID, min_height: float, insert_pos: int = -1, is_last_line: bool = false)
Variant | accessibility_element_get_meta(id: RID) const
void | accessibility_element_set_meta(id: RID, meta: Variant)
void | accessibility_free_element(id: RID)
RID | accessibility_get_window_root(window_id: int) const
bool | accessibility_has_element(id: RID) const
int | accessibility_screen_reader_active() const
void | accessibility_set_window_focused(window_id: int, focused: bool)
void | accessibility_set_window_rect(window_id: int, rect_out: Rect2, rect_in: Rect2)
int | accessibility_should_increase_contrast() const
int | accessibility_should_reduce_animation() const
int | accessibility_should_reduce_transparency() const
void | accessibility_update_add_action(id: RID, action: AccessibilityAction, callable: Callable)
void | accessibility_update_add_child(id: RID, child_id: RID)
void | accessibility_update_add_custom_action(id: RID, action_id: int, action_description: String)
void | accessibility_update_add_related_controls(id: RID, related_id: RID)
void | accessibility_update_add_related_described_by(id: RID, related_id: RID)
void | accessibility_update_add_related_details(id: RID, related_id: RID)
void | accessibility_update_add_related_flow_to(id: RID, related_id: RID)
void | accessibility_update_add_related_labeled_by(id: RID, related_id: RID)
void | accessibility_update_add_related_radio_group(id: RID, related_id: RID)
void | accessibility_update_set_active_descendant(id: RID, other_id: RID)
void | accessibility_update_set_background_color(id: RID, color: Color)
void | accessibility_update_set_bounds(id: RID, rect: Rect2)
void | accessibility_update_set_checked(id: RID, checekd: bool)
void | accessibility_update_set_classname(id: RID, classname: String)
void | accessibility_update_set_color_value(id: RID, color: Color)
void | accessibility_update_set_description(id: RID, description: String)
void | accessibility_update_set_error_message(id: RID, other_id: RID)
void | accessibility_update_set_extra_info(id: RID, name: String)
void | accessibility_update_set_flag(id: RID, flag: AccessibilityFlags, value: bool)
void | accessibility_update_set_focus(id: RID)
void | accessibility_update_set_foreground_color(id: RID, color: Color)
void | accessibility_update_set_in_page_link_target(id: RID, other_id: RID)
void | accessibility_update_set_language(id: RID, language: String)
void | accessibility_update_set_list_item_count(id: RID, size: int)
void | accessibility_update_set_list_item_expanded(id: RID, expanded: bool)
void | accessibility_update_set_list_item_index(id: RID, index: int)
void | accessibility_update_set_list_item_level(id: RID, level: int)
void | accessibility_update_set_list_item_selected(id: RID, selected: bool)
void | accessibility_update_set_list_orientation(id: RID, vertical: bool)
void | accessibility_update_set_live(id: RID, live: AccessibilityLiveMode)
void | accessibility_update_set_member_of(id: RID, group_id: RID)
void | accessibility_update_set_name(id: RID, name: String)
void | accessibility_update_set_next_on_line(id: RID, other_id: RID)
void | accessibility_update_set_num_jump(id: RID, jump: float)
void | accessibility_update_set_num_range(id: RID, min: float, max: float)
void | accessibility_update_set_num_step(id: RID, step: float)
void | accessibility_update_set_num_value(id: RID, position: float)
void | accessibility_update_set_placeholder(id: RID, placeholder: String)
void | accessibility_update_set_popup_type(id: RID, popup: AccessibilityPopupType)
void | accessibility_update_set_previous_on_line(id: RID, other_id: RID)
void | accessibility_update_set_role(id: RID, role: AccessibilityRole)
void | accessibility_update_set_role_description(id: RID, description: String)
void | accessibility_update_set_scroll_x(id: RID, position: float)
void | accessibility_update_set_scroll_x_range(id: RID, min: float, max: float)
void | accessibility_update_set_scroll_y(id: RID, position: float)
void | accessibility_update_set_scroll_y_range(id: RID, min: float, max: float)
void | accessibility_update_set_shortcut(id: RID, shortcut: String)
void | accessibility_update_set_state_description(id: RID, description: String)
void | accessibility_update_set_table_cell_position(id: RID, row_index: int, column_index: int)
void | accessibility_update_set_table_cell_span(id: RID, row_span: int, column_span: int)
void | accessibility_update_set_table_column_count(id: RID, count: int)
void | accessibility_update_set_table_column_index(id: RID, index: int)
void | accessibility_update_set_table_row_count(id: RID, count: int)
void | accessibility_update_set_table_row_index(id: RID, index: int)
void | accessibility_update_set_text_align(id: RID, align: HorizontalAlignment)
void | accessibility_update_set_text_decorations(id: RID, underline: bool, strikethrough: bool, overline: bool)
void | accessibility_update_set_text_orientation(id: RID, vertical: bool)
void | accessibility_update_set_text_selection(id: RID, text_start_id: RID, start_char: int, text_end_id: RID, end_char: int)
void | accessibility_update_set_tooltip(id: RID, tooltip: String)
void | accessibility_update_set_transform(id: RID, transform: Transform2D)
void | accessibility_update_set_url(id: RID, url: String)
void | accessibility_update_set_value(id: RID, value: String)
void | beep() const
String | clipboard_get() const
Image | clipboard_get_image() const
String | clipboard_get_primary() const
bool | clipboard_has() const
bool | clipboard_has_image() const
void | clipboard_set(clipboard: String)
void | clipboard_set_primary(clipboard_primary: String)
bool | color_picker(callback: Callable)
int | create_status_indicator(icon: Texture2D, tooltip: String, callback: Callable)
CursorShape | cursor_get_shape() const
void | cursor_set_custom_image(cursor: Resource, shape: CursorShape = 0, hotspot: Vector2 = Vector2(0, 0))
void | cursor_set_shape(shape: CursorShape)
void | delete_status_indicator(id: int)
Error | dialog_input_text(title: String, description: String, existing_text: String, callback: Callable)
Error | dialog_show(title: String, description: String, buttons: PackedStringArray, callback: Callable)
void | enable_for_stealing_focus(process_id: int)
Error | file_dialog_show(title: String, current_directory: String, filename: String, show_hidden: bool, mode: FileDialogMode, filters: PackedStringArray, callback: Callable, parent_window_id: int = 0)
Error | file_dialog_with_options_show(title: String, current_directory: String, root: String, filename: String, show_hidden: bool, mode: FileDialogMode, filters: PackedStringArray, options: Array[Dictionary], callback: Callable, parent_window_id: int = 0)
void | force_process_and_drop_events()
Color | get_accent_color() const
Color | get_base_color() const
Array[Rect2] | get_display_cutouts() const
Rect2i | get_display_safe_area() const
int | get_keyboard_focus_screen() const
String | get_name() const
int | get_primary_screen() const
int | get_screen_count() const
int | get_screen_from_rect(rect: Rect2) const
bool | get_swap_cancel_ok()
int | get_window_at_screen_position(position: Vector2i) const
PackedInt32Array | get_window_list() const
int | global_menu_add_check_item(menu_root: String, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | global_menu_add_icon_check_item(menu_root: String, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | global_menu_add_icon_item(menu_root: String, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | global_menu_add_icon_radio_check_item(menu_root: String, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | global_menu_add_item(menu_root: String, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | global_menu_add_multistate_item(menu_root: String, label: String, max_states: int, default_state: int, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | global_menu_add_radio_check_item(menu_root: String, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | global_menu_add_separator(menu_root: String, index: int = -1)
int | global_menu_add_submenu_item(menu_root: String, label: String, submenu: String, index: int = -1)
void | global_menu_clear(menu_root: String)
Key | global_menu_get_item_accelerator(menu_root: String, idx: int) const
Callable | global_menu_get_item_callback(menu_root: String, idx: int) const
int | global_menu_get_item_count(menu_root: String) const
Texture2D | global_menu_get_item_icon(menu_root: String, idx: int) const
int | global_menu_get_item_indentation_level(menu_root: String, idx: int) const
int | global_menu_get_item_index_from_tag(menu_root: String, tag: Variant) const
int | global_menu_get_item_index_from_text(menu_root: String, text: String) const
Callable | global_menu_get_item_key_callback(menu_root: String, idx: int) const
int | global_menu_get_item_max_states(menu_root: String, idx: int) const
int | global_menu_get_item_state(menu_root: String, idx: int) const
String | global_menu_get_item_submenu(menu_root: String, idx: int) const
Variant | global_menu_get_item_tag(menu_root: String, idx: int) const
String | global_menu_get_item_text(menu_root: String, idx: int) const
String | global_menu_get_item_tooltip(menu_root: String, idx: int) const
Dictionary | global_menu_get_system_menu_roots() const
bool | global_menu_is_item_checkable(menu_root: String, idx: int) const
bool | global_menu_is_item_checked(menu_root: String, idx: int) const
bool | global_menu_is_item_disabled(menu_root: String, idx: int) const
bool | global_menu_is_item_hidden(menu_root: String, idx: int) const
bool | global_menu_is_item_radio_checkable(menu_root: String, idx: int) const
void | global_menu_remove_item(menu_root: String, idx: int)
void | global_menu_set_item_accelerator(menu_root: String, idx: int, keycode: Key)
void | global_menu_set_item_callback(menu_root: String, idx: int, callback: Callable)
void | global_menu_set_item_checkable(menu_root: String, idx: int, checkable: bool)
void | global_menu_set_item_checked(menu_root: String, idx: int, checked: bool)
void | global_menu_set_item_disabled(menu_root: String, idx: int, disabled: bool)
void | global_menu_set_item_hidden(menu_root: String, idx: int, hidden: bool)
void | global_menu_set_item_hover_callbacks(menu_root: String, idx: int, callback: Callable)
void | global_menu_set_item_icon(menu_root: String, idx: int, icon: Texture2D)
void | global_menu_set_item_indentation_level(menu_root: String, idx: int, level: int)
void | global_menu_set_item_key_callback(menu_root: String, idx: int, key_callback: Callable)
void | global_menu_set_item_max_states(menu_root: String, idx: int, max_states: int)
void | global_menu_set_item_radio_checkable(menu_root: String, idx: int, checkable: bool)
void | global_menu_set_item_state(menu_root: String, idx: int, state: int)
void | global_menu_set_item_submenu(menu_root: String, idx: int, submenu: String)
void | global_menu_set_item_tag(menu_root: String, idx: int, tag: Variant)
void | global_menu_set_item_text(menu_root: String, idx: int, text: String)
void | global_menu_set_item_tooltip(menu_root: String, idx: int, tooltip: String)
void | global_menu_set_popup_callbacks(menu_root: String, open_callback: Callable, close_callback: Callable)
bool | has_additional_outputs() const
bool | has_feature(feature: Feature) const
bool | has_hardware_keyboard() const
void | help_set_search_callbacks(search_callback: Callable, action_callback: Callable)
Vector2i | ime_get_selection() const
String | ime_get_text() const
bool | is_dark_mode() const
bool | is_dark_mode_supported() const
bool | is_in_pip_mode(window_id: int = 0)
bool | is_touchscreen_available() const
bool | is_window_transparency_available() const
int | keyboard_get_current_layout() const
Key | keyboard_get_keycode_from_physical(keycode: Key) const
Key | keyboard_get_label_from_physical(keycode: Key) const
int | keyboard_get_layout_count() const
String | keyboard_get_layout_language(index: int) const
String | keyboard_get_layout_name(index: int) const
void | keyboard_set_current_layout(index: int)
BitField[MouseButtonMask] | mouse_get_button_state() const
MouseMode | mouse_get_mode() const
Vector2i | mouse_get_position() const
void | mouse_set_mode(mouse_mode: MouseMode)
void | pip_mode_enter(window_id: int = 0)
void | pip_mode_set_aspect_ratio(numerator: int, denominator: int, window_id: int = 0)
void | pip_mode_set_auto_enter_on_background(auto_enter_on_background: bool, window_id: int = 0)
void | process_events()
void | register_additional_output(object: Object)
int | screen_get_dpi(screen: int = -1) const
Image | screen_get_image(screen: int = -1) const
Image | screen_get_image_rect(rect: Rect2i) const
float | screen_get_max_scale() const
ScreenOrientation | screen_get_orientation(screen: int = -1) const
Color | screen_get_pixel(position: Vector2i) const
Vector2i | screen_get_position(screen: int = -1) const
float | screen_get_refresh_rate(screen: int = -1) const
float | screen_get_scale(screen: int = -1) const
Vector2i | screen_get_size(screen: int = -1) const
Rect2i | screen_get_usable_rect(screen: int = -1) const
bool | screen_is_kept_on() const
void | screen_set_keep_on(enable: bool)
void | screen_set_orientation(orientation: ScreenOrientation, screen: int = -1)
void | set_hardware_keyboard_connection_change_callback(callable: Callable)
void | set_icon(image: Image)
void | set_native_icon(filename: String)
void | set_system_theme_change_callback(callable: Callable)
void | show_emoji_and_symbol_picker() const
Rect2 | status_indicator_get_rect(id: int) const
void | status_indicator_set_callback(id: int, callback: Callable)
void | status_indicator_set_icon(id: int, icon: Texture2D)
void | status_indicator_set_menu(id: int, menu_rid: RID)
void | status_indicator_set_tooltip(id: int, tooltip: String)
String | tablet_get_current_driver() const
int | tablet_get_driver_count() const
String | tablet_get_driver_name(idx: int) const
void | tablet_set_current_driver(name: String)
Array[Dictionary] | tts_get_voices() const
PackedStringArray | tts_get_voices_for_language(language: String) const
bool | tts_is_paused() const
bool | tts_is_speaking() const
void | tts_pause()
void | tts_resume()
void | tts_set_utterance_callback(event: TTSUtteranceEvent, callable: Callable)
void | tts_speak(text: String, voice: String, volume: int = 50, pitch: float = 1.0, rate: float = 1.0, utterance_id: int = 0, interrupt: bool = false)
void | tts_stop()
void | unregister_additional_output(object: Object)
int | virtual_keyboard_get_height() const
void | virtual_keyboard_hide()
void | virtual_keyboard_show(existing_text: String, position: Rect2 = Rect2(0, 0, 0, 0), type: VirtualKeyboardType = 0, max_length: int = -1, cursor_start: int = -1, cursor_end: int = -1)
void | warp_mouse(position: Vector2i)
bool | window_can_draw(window_id: int = 0) const
int | window_get_active_popup() const
int | window_get_attached_instance_id(window_id: int = 0) const
int | window_get_current_screen(window_id: int = 0) const
bool | window_get_flag(flag: WindowFlags, window_id: int = 0) const
float | window_get_hdr_output_current_max_luminance(window_id: int = 0) const
float | window_get_hdr_output_current_reference_luminance(window_id: int = 0) const
float | window_get_hdr_output_max_luminance(window_id: int = 0) const
float | window_get_hdr_output_reference_luminance(window_id: int = 0) const
Vector2i | window_get_max_size(window_id: int = 0) const
Vector2i | window_get_min_size(window_id: int = 0) const
WindowMode | window_get_mode(window_id: int = 0) const
int | window_get_native_handle(handle_type: HandleType, window_id: int = 0) const
float | window_get_output_max_linear_value(window_id: int = 0) const
Rect2i | window_get_popup_safe_rect(window: int) const
Vector2i | window_get_position(window_id: int = 0) const
Vector2i | window_get_position_with_decorations(window_id: int = 0) const
Vector3i | window_get_safe_title_margins(window_id: int = 0) const
Vector2i | window_get_size(window_id: int = 0) const
Vector2i | window_get_size_with_decorations(window_id: int = 0) const
Vector2i | window_get_title_size(title: String, window_id: int = 0) const
VSyncMode | window_get_vsync_mode(window_id: int = 0) const
bool | window_is_focused(window_id: int = 0) const
bool | window_is_hdr_output_enabled(window_id: int = 0) const
bool | window_is_hdr_output_requested(window_id: int = 0) const
bool | window_is_hdr_output_supported(window_id: int = 0) const
bool | window_is_maximize_allowed(window_id: int = 0) const
bool | window_maximize_on_title_dbl_click() const
bool | window_minimize_on_title_dbl_click() const
void | window_move_to_foreground(window_id: int = 0)
void | window_request_attention(window_id: int = 0)
void | window_request_hdr_output(enable: bool, window_id: int = 0)
void | window_set_color(color: Color)
void | window_set_current_screen(screen: int, window_id: int = 0)
void | window_set_drop_files_callback(callback: Callable, window_id: int = 0)
void | window_set_exclusive(window_id: int, exclusive: bool)
void | window_set_flag(flag: WindowFlags, enabled: bool, window_id: int = 0)
void | window_set_hdr_output_max_luminance(max_luminance: float, window_id: int = 0)
void | window_set_hdr_output_reference_luminance(reference_luminance: float, window_id: int = 0)
void | window_set_icon(icon: Image, window_id: int = 0)
void | window_set_ime_active(active: bool, window_id: int = 0)
void | window_set_ime_position(position: Vector2i, window_id: int = 0)
void | window_set_input_event_callback(callback: Callable, window_id: int = 0)
void | window_set_input_text_callback(callback: Callable, window_id: int = 0)
void | window_set_max_size(max_size: Vector2i, window_id: int = 0)
void | window_set_min_size(min_size: Vector2i, window_id: int = 0)
void | window_set_mode(mode: WindowMode, window_id: int = 0)
void | window_set_mouse_passthrough(region: PackedVector2Array, window_id: int = 0)
void | window_set_popup_safe_rect(window: int, rect: Rect2i)
void | window_set_position(position: Vector2i, window_id: int = 0)
void | window_set_rect_changed_callback(callback: Callable, window_id: int = 0)
void | window_set_size(size: Vector2i, window_id: int = 0)
void | window_set_taskbar_progress_state(state: ProgressState, window_id: int = 0)
void | window_set_taskbar_progress_value(value: float, window_id: int = 0)
void | window_set_title(title: String, window_id: int = 0)
void | window_set_transient(window_id: int, parent_window_id: int)
void | window_set_vsync_mode(vsync_mode: VSyncMode, window_id: int = 0)
void | window_set_window_buttons_offset(offset: Vector2i, window_id: int = 0)
void | window_set_window_event_callback(callback: Callable, window_id: int = 0)
void | window_start_drag(window_id: int = 0)
void | window_start_resize(edge: WindowResizeEdge, window_id: int = 0)

---

## Signals

orientation_changed(orientation: int) 

Emitted when the device orientation changes. orientation is the new orientation.

Returns 1 for portrait, 2 for landscape, and 0 if the orientation is undefined.

Note: This method is implemented on Android and iOS.

---

## Enumerations

enum Feature
Feature FEATURE_GLOBAL_MENU = 0

Deprecated: Use NativeMenu or PopupMenu instead.

Display server supports global menu. This allows the application to display its menu items in the operating system's top bar. macOS

Feature FEATURE_SUBWINDOWS = 1

Display server supports multiple windows that can be moved outside of the main window. Windows, macOS, Linux (X11)

Feature FEATURE_TOUCHSCREEN = 2

Display server supports touchscreen input. Windows, Linux (X11/Wayland), Android, iOS, Web

Feature FEATURE_MOUSE = 3

Display server supports mouse input. Windows, macOS, Linux (X11/Wayland), Android, Web

Feature FEATURE_MOUSE_WARP = 4

Display server supports warping mouse coordinates to keep the mouse cursor constrained within an area, but looping when one of the edges is reached. Windows, macOS, Linux (X11/Wayland)

Feature FEATURE_CLIPBOARD = 5

Display server supports setting and getting clipboard data. See also FEATURE_CLIPBOARD_PRIMARY. Windows, macOS, Linux (X11/Wayland), Android, iOS, Web

Feature FEATURE_VIRTUAL_KEYBOARD = 6

Display server supports popping up a virtual keyboard when requested to input text without a physical keyboard. Android, iOS, Web

Feature FEATURE_CURSOR_SHAPE = 7

Display server supports setting the mouse cursor shape to be different from the default. Windows, macOS, Linux (X11/Wayland), Android, Web

Feature FEATURE_CUSTOM_CURSOR_SHAPE = 8

Display server supports setting the mouse cursor shape to a custom image. Windows, macOS, Linux (X11/Wayland), Web

Feature FEATURE_NATIVE_DIALOG = 9

Display server supports spawning text dialogs using the operating system's native look-and-feel. See dialog_show(). Windows, macOS

Feature FEATURE_IME = 10

Display server supports Input Method Editor [https://en.wikipedia.org/wiki/Input_method], which is commonly used for inputting Chinese/Japanese/Korean text. This is handled by the operating system, rather than by Godot. Windows, macOS, Linux (X11)

Feature FEATURE_WINDOW_TRANSPARENCY = 11

Display server supports windows can use per-pixel transparency to make windows behind them partially or fully visible. Windows, macOS, Linux (X11/Wayland), Android

Feature FEATURE_HIDPI = 12

Display server supports querying the operating system's display scale factor. This allows automatically detecting the hiDPI display reliably, instead of guessing based on the screen resolution and the display's reported DPI (which might be unreliable due to broken monitor EDID). Windows, Linux (Wayland), macOS

Feature FEATURE_ICON = 13

Display server supports changing the window icon (usually displayed in the top-left corner). Windows, macOS, Linux (X11/Wayland)

Note: Use on Wayland requires the compositor to implement the xdg_toplevel_icon_v1 [https://wayland.app/protocols/xdg-toplevel-icon-v1#xdg_toplevel_icon_v1] protocol, which not all compositors do. See xdg_toplevel_icon_v1#compositor-support [https://wayland.app/protocols/xdg-toplevel-icon-v1#compositor-support] for more information on individual compositor support.

Feature FEATURE_NATIVE_ICON = 14

Display server supports changing the window icon (usually displayed in the top-left corner). Windows, macOS

Feature FEATURE_ORIENTATION = 15

Display server supports changing the screen orientation. Android, iOS

Feature FEATURE_SWAP_BUFFERS = 16

Display server supports V-Sync status can be changed from the default (which is forced to be enabled platforms not supporting this feature). Windows, macOS, Linux (X11/Wayland)

Feature FEATURE_CLIPBOARD_PRIMARY = 18

Display server supports Primary clipboard can be used. This is a different clipboard from FEATURE_CLIPBOARD. Linux (X11/Wayland)

Feature FEATURE_TEXT_TO_SPEECH = 19

Display server supports text-to-speech. See tts_* methods. Windows, macOS, Linux (X11/Wayland), Android, iOS, Web

Feature FEATURE_EXTEND_TO_TITLE = 20

Display server supports expanding window content to the title. See WINDOW_FLAG_EXTEND_TO_TITLE. macOS

Feature FEATURE_SCREEN_CAPTURE = 21

Display server supports reading screen pixels. See screen_get_pixel().

Feature FEATURE_STATUS_INDICATOR = 22

Display server supports application status indicators.

Feature FEATURE_NATIVE_HELP = 23

Display server supports native help system search callbacks. See help_set_search_callbacks().

Feature FEATURE_NATIVE_DIALOG_INPUT = 24

Display server supports spawning text input dialogs using the operating system's native look-and-feel. See dialog_input_text(). Windows, macOS

Feature FEATURE_NATIVE_DIALOG_FILE = 25

Display server supports spawning dialogs for selecting files or directories using the operating system's native look-and-feel. See file_dialog_show(). Windows, macOS, Linux (X11/Wayland), Android

Feature FEATURE_NATIVE_DIALOG_FILE_EXTRA = 26

The display server supports all features of FEATURE_NATIVE_DIALOG_FILE, with the added functionality of Options and native dialog file access to res:// and user:// paths. See file_dialog_show() and file_dialog_with_options_show(). Windows, macOS, Linux (X11/Wayland)

Feature FEATURE_WINDOW_DRAG = 27

The display server supports initiating window drag and resize operations on demand. See window_start_drag() and window_start_resize().

Feature FEATURE_SCREEN_EXCLUDE_FROM_CAPTURE = 28

Display server supports WINDOW_FLAG_EXCLUDE_FROM_CAPTURE window flag. Windows, macOS

Feature FEATURE_WINDOW_EMBEDDING = 29

Display server supports embedding a window from another process. Windows, Linux (X11), macOS

Feature FEATURE_NATIVE_DIALOG_FILE_MIME = 30

Native file selection dialog supports MIME types as filters.

Feature FEATURE_EMOJI_AND_SYMBOL_PICKER = 31

Display server supports system emoji and symbol picker. Windows, macOS

Feature FEATURE_NATIVE_COLOR_PICKER = 32

Display server supports native color picker. Linux (X11/Wayland)

Feature FEATURE_SELF_FITTING_WINDOWS = 33

Display server automatically fits popups according to the screen boundaries. Window nodes should not attempt to do that themselves.

Feature FEATURE_ACCESSIBILITY_SCREEN_READER = 34

Display server supports interaction with screen reader or Braille display. Linux (X11/Wayland), macOS, Windows

Feature FEATURE_HDR_OUTPUT = 35

Display server supports HDR output. Linux (Wayland), macOS, iOS, visionOS, Windows

Feature FEATURE_PIP_MODE = 36

Display server supports putting the application in picture-in-picture mode. Android

---

enum AccessibilityRole
AccessibilityRole ROLE_UNKNOWN = 0

Deprecated: Use AccessibilityServer instead.

Unknown or custom role.

AccessibilityRole ROLE_DEFAULT_BUTTON = 1

Deprecated: Use AccessibilityServer instead.

Default dialog button element.

AccessibilityRole ROLE_AUDIO = 2

Deprecated: Use AccessibilityServer instead.

Audio player element.

AccessibilityRole ROLE_VIDEO = 3

Deprecated: Use AccessibilityServer instead.

Video player element.

AccessibilityRole ROLE_STATIC_TEXT = 4

Deprecated: Use AccessibilityServer instead.

Non-editable text label.

AccessibilityRole ROLE_CONTAINER = 5

Deprecated: Use AccessibilityServer instead.

Container element. Elements with this role are used for internal structure and ignored by screen readers.

AccessibilityRole ROLE_PANEL = 6

Deprecated: Use AccessibilityServer instead.

Panel container element.

AccessibilityRole ROLE_BUTTON = 7

Deprecated: Use AccessibilityServer instead.

Button element.

AccessibilityRole ROLE_LINK = 8

Deprecated: Use AccessibilityServer instead.

Link element.

AccessibilityRole ROLE_CHECK_BOX = 9

Deprecated: Use AccessibilityServer instead.

Check box element.

AccessibilityRole ROLE_RADIO_BUTTON = 10

Deprecated: Use AccessibilityServer instead.

Radio button element.

AccessibilityRole ROLE_CHECK_BUTTON = 11

Deprecated: Use AccessibilityServer instead.

Check button element.

AccessibilityRole ROLE_SCROLL_BAR = 12

Deprecated: Use AccessibilityServer instead.

Scroll bar element.

AccessibilityRole ROLE_SCROLL_VIEW = 13

Deprecated: Use AccessibilityServer instead.

Scroll container element.

AccessibilityRole ROLE_SPLITTER = 14

Deprecated: Use AccessibilityServer instead.

Container splitter handle element.

AccessibilityRole ROLE_SLIDER = 15

Deprecated: Use AccessibilityServer instead.

Slider element.

AccessibilityRole ROLE_SPIN_BUTTON = 16

Deprecated: Use AccessibilityServer instead.

Spin box element.

AccessibilityRole ROLE_PROGRESS_INDICATOR = 17

Deprecated: Use AccessibilityServer instead.

Progress indicator element.

AccessibilityRole ROLE_TEXT_FIELD = 18

Deprecated: Use AccessibilityServer instead.

Editable text field element.

AccessibilityRole ROLE_MULTILINE_TEXT_FIELD = 19

Deprecated: Use AccessibilityServer instead.

Multiline editable text field element.

AccessibilityRole ROLE_COLOR_PICKER = 20

Deprecated: Use AccessibilityServer instead.

Color picker element.

AccessibilityRole ROLE_TABLE = 21

Deprecated: Use AccessibilityServer instead.

Table element.

AccessibilityRole ROLE_CELL = 22

Deprecated: Use AccessibilityServer instead.

Table/tree cell element.

AccessibilityRole ROLE_ROW = 23

Deprecated: Use AccessibilityServer instead.

Table/tree row element.

AccessibilityRole ROLE_ROW_GROUP = 24

Deprecated: Use AccessibilityServer instead.

Table/tree row group element.

AccessibilityRole ROLE_ROW_HEADER = 25

Deprecated: Use AccessibilityServer instead.

Table/tree row header element.

AccessibilityRole ROLE_COLUMN_HEADER = 26

Deprecated: Use AccessibilityServer instead.

Table/tree column header element.

AccessibilityRole ROLE_TREE = 27

Deprecated: Use AccessibilityServer instead.

Tree view element.

AccessibilityRole ROLE_TREE_ITEM = 28

Deprecated: Use AccessibilityServer instead.

Tree view item element.

AccessibilityRole ROLE_LIST = 29

Deprecated: Use AccessibilityServer instead.

List element.

AccessibilityRole ROLE_LIST_ITEM = 30

Deprecated: Use AccessibilityServer instead.

List item element.

AccessibilityRole ROLE_LIST_BOX = 31

Deprecated: Use AccessibilityServer instead.

List view element.

AccessibilityRole ROLE_LIST_BOX_OPTION = 32

Deprecated: Use AccessibilityServer instead.

List view item element.

AccessibilityRole ROLE_TAB_BAR = 33

Deprecated: Use AccessibilityServer instead.

Tab bar element.

AccessibilityRole ROLE_TAB = 34

Deprecated: Use AccessibilityServer instead.

Tab bar item element.

AccessibilityRole ROLE_TAB_PANEL = 35

Deprecated: Use AccessibilityServer instead.

Tab panel element.

AccessibilityRole ROLE_MENU_BAR = 36

Deprecated: Use AccessibilityServer instead.

Menu bar element.

AccessibilityRole ROLE_MENU = 37

Deprecated: Use AccessibilityServer instead.

Popup menu element.

AccessibilityRole ROLE_MENU_ITEM = 38

Deprecated: Use AccessibilityServer instead.

Popup menu item element.

AccessibilityRole ROLE_MENU_ITEM_CHECK_BOX = 39

Deprecated: Use AccessibilityServer instead.

Popup menu check button item element.

AccessibilityRole ROLE_MENU_ITEM_RADIO = 40

Deprecated: Use AccessibilityServer instead.

Popup menu radio button item element.

AccessibilityRole ROLE_IMAGE = 41

Deprecated: Use AccessibilityServer instead.

Image element.

AccessibilityRole ROLE_WINDOW = 42

Deprecated: Use AccessibilityServer instead.

Window element.

AccessibilityRole ROLE_TITLE_BAR = 43

Deprecated: Use AccessibilityServer instead.

Embedded window title bar element.

AccessibilityRole ROLE_DIALOG = 44

Deprecated: Use AccessibilityServer instead.

Dialog window element.

AccessibilityRole ROLE_TOOLTIP = 45

Deprecated: Use AccessibilityServer instead.

Tooltip element.

AccessibilityRole ROLE_REGION = 46

Deprecated: Use AccessibilityServer instead.

Region/landmark element. Screen readers can navigate between regions using landmark navigation.

AccessibilityRole ROLE_TEXT_RUN = 47

Deprecated: Use AccessibilityServer instead.

Unifor text run.

Note: This role is used for internal text elements, and should not be assigned to nodes.

---

enum AccessibilityPopupType
AccessibilityPopupType POPUP_MENU = 0

Deprecated: Use AccessibilityServer instead.

Popup menu.

AccessibilityPopupType POPUP_LIST = 1

Deprecated: Use AccessibilityServer instead.

Popup list.

AccessibilityPopupType POPUP_TREE = 2

Deprecated: Use AccessibilityServer instead.

Popup tree view.

AccessibilityPopupType POPUP_DIALOG = 3

Deprecated: Use AccessibilityServer instead.

Popup dialog.

---

enum AccessibilityFlags
AccessibilityFlags FLAG_HIDDEN = 0

Deprecated: Use AccessibilityServer instead.

Element is hidden for accessibility tools.

AccessibilityFlags FLAG_MULTISELECTABLE = 1

Deprecated: Use AccessibilityServer instead.

Element supports multiple item selection.

AccessibilityFlags FLAG_REQUIRED = 2

Deprecated: Use AccessibilityServer instead.

Element require user input.

AccessibilityFlags FLAG_VISITED = 3

Deprecated: Use AccessibilityServer instead.

Element is a visited link.

AccessibilityFlags FLAG_BUSY = 4

Deprecated: Use AccessibilityServer instead.

Element content is not ready (e.g. loading).

AccessibilityFlags FLAG_MODAL = 5

Deprecated: Use AccessibilityServer instead.

Element is modal window.

AccessibilityFlags FLAG_TOUCH_PASSTHROUGH = 6

Deprecated: Use AccessibilityServer instead.

Element allows touches to be passed through when a screen reader is in touch exploration mode.

AccessibilityFlags FLAG_READONLY = 7

Deprecated: Use AccessibilityServer instead.

Element is text field with selectable but read-only text.

AccessibilityFlags FLAG_DISABLED = 8

Deprecated: Use AccessibilityServer instead.

Element is disabled.

AccessibilityFlags FLAG_CLIPS_CHILDREN = 9

Deprecated: Use AccessibilityServer instead.

Element clips children.

---

enum AccessibilityAction
AccessibilityAction ACTION_CLICK = 0

Deprecated: Use AccessibilityServer instead.

Single click action, callback argument is not set.

AccessibilityAction ACTION_FOCUS = 1

Deprecated: Use AccessibilityServer instead.

Focus action, callback argument is not set.

AccessibilityAction ACTION_BLUR = 2

Deprecated: Use AccessibilityServer instead.

Blur action, callback argument is not set.

AccessibilityAction ACTION_COLLAPSE = 3

Deprecated: Use AccessibilityServer instead.

Collapse action, callback argument is not set.

AccessibilityAction ACTION_EXPAND = 4

Deprecated: Use AccessibilityServer instead.

Expand action, callback argument is not set.

AccessibilityAction ACTION_DECREMENT = 5

Deprecated: Use AccessibilityServer instead.

Decrement action, callback argument is not set.

AccessibilityAction ACTION_INCREMENT = 6

Deprecated: Use AccessibilityServer instead.

Increment action, callback argument is not set.

AccessibilityAction ACTION_HIDE_TOOLTIP = 7

Deprecated: Use AccessibilityServer instead.

Hide tooltip action, callback argument is not set.

AccessibilityAction ACTION_SHOW_TOOLTIP = 8

Deprecated: Use AccessibilityServer instead.

Show tooltip action, callback argument is not set.

AccessibilityAction ACTION_SET_TEXT_SELECTION = 9

Deprecated: Use AccessibilityServer instead.

Set text selection action, callback argument is set to Dictionary with the following keys:

- "start_element" accessibility element of the selection start.
- "start_char" character offset relative to the accessibility element of the selection start.
- "end_element" accessibility element of the selection end.
- "end_char" character offset relative to the accessibility element of the selection end.

AccessibilityAction ACTION_REPLACE_SELECTED_TEXT = 10

Deprecated: Use AccessibilityServer instead.

Replace text action, callback argument is set to String with the replacement text.

AccessibilityAction ACTION_SCROLL_BACKWARD = 11

Deprecated: Use AccessibilityServer instead.

Scroll backward action, callback argument is not set.

AccessibilityAction ACTION_SCROLL_DOWN = 12

Deprecated: Use AccessibilityServer instead.

Scroll down action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_FORWARD = 13

Deprecated: Use AccessibilityServer instead.

Scroll forward action, callback argument is not set.

AccessibilityAction ACTION_SCROLL_LEFT = 14

Deprecated: Use AccessibilityServer instead.

Scroll left action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_RIGHT = 15

Deprecated: Use AccessibilityServer instead.

Scroll right action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_UP = 16

Deprecated: Use AccessibilityServer instead.

Scroll up action, callback argument is set to AccessibilityScrollUnit.

AccessibilityAction ACTION_SCROLL_INTO_VIEW = 17

Deprecated: Use AccessibilityServer instead.

Scroll into view action, callback argument is set to AccessibilityScrollHint.

AccessibilityAction ACTION_SCROLL_TO_POINT = 18

Deprecated: Use AccessibilityServer instead.

Scroll to point action, callback argument is set to Vector2 with the relative point coordinates.

AccessibilityAction ACTION_SET_SCROLL_OFFSET = 19

Deprecated: Use AccessibilityServer instead.

Set scroll offset action, callback argument is set to Vector2 with the scroll offset.

AccessibilityAction ACTION_SET_VALUE = 20

Deprecated: Use AccessibilityServer instead.

Set value action, callback argument is set to String or number with the new value.

AccessibilityAction ACTION_SHOW_CONTEXT_MENU = 21

Deprecated: Use AccessibilityServer instead.

Show context menu action, callback argument is not set.

AccessibilityAction ACTION_CUSTOM = 22

Deprecated: Use AccessibilityServer instead.

Custom action, callback argument is set to the integer action ID.

---

enum AccessibilityLiveMode
AccessibilityLiveMode LIVE_OFF = 0

Deprecated: Use AccessibilityServer instead.

Indicates that updates to the live region should not be presented.

AccessibilityLiveMode LIVE_POLITE = 1

Deprecated: Use AccessibilityServer instead.

Indicates that updates to the live region should be presented at the next opportunity (for example at the end of speaking the current sentence).

AccessibilityLiveMode LIVE_ASSERTIVE = 2

Deprecated: Use AccessibilityServer instead.

Indicates that updates to the live region have the highest priority and should be presented immediately.

---

enum AccessibilityScrollUnit
AccessibilityScrollUnit SCROLL_UNIT_ITEM = 0

Deprecated: Use AccessibilityServer instead.

The amount by which to scroll. A single item of a list, line of text.

AccessibilityScrollUnit SCROLL_UNIT_PAGE = 1

Deprecated: Use AccessibilityServer instead.

The amount by which to scroll. A single page.

---

enum AccessibilityScrollHint
AccessibilityScrollHint SCROLL_HINT_TOP_LEFT = 0

Deprecated: Use AccessibilityServer instead.

A preferred position for the node scrolled into view. Top-left edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_BOTTOM_RIGHT = 1

Deprecated: Use AccessibilityServer instead.

A preferred position for the node scrolled into view. Bottom-right edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_TOP_EDGE = 2

Deprecated: Use AccessibilityServer instead.

A preferred position for the node scrolled into view. Top edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_BOTTOM_EDGE = 3

Deprecated: Use AccessibilityServer instead.

A preferred position for the node scrolled into view. Bottom edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_LEFT_EDGE = 4

Deprecated: Use AccessibilityServer instead.

A preferred position for the node scrolled into view. Left edge of the scroll container.

AccessibilityScrollHint SCROLL_HINT_RIGHT_EDGE = 5

Deprecated: Use AccessibilityServer instead.

A preferred position for the node scrolled into view. Right edge of the scroll container.

---

enum MouseMode
MouseMode MOUSE_MODE_VISIBLE = 0

Makes the mouse cursor visible if it is hidden.

MouseMode MOUSE_MODE_HIDDEN = 1

Makes the mouse cursor hidden if it is visible.

MouseMode MOUSE_MODE_CAPTURED = 2

Captures the mouse. The mouse will be hidden and its position locked at the center of the window manager's window.

Note: If you want to process the mouse's movement in this mode, you need to use InputEventMouseMotion.relative.

MouseMode MOUSE_MODE_CONFINED = 3

Confines the mouse cursor to the game window, and make it visible.

MouseMode MOUSE_MODE_CONFINED_HIDDEN = 4

Confines the mouse cursor to the game window, and make it hidden.

MouseMode MOUSE_MODE_MAX = 5

Max value of the MouseMode.

---

enum ScreenOrientation
ScreenOrientation SCREEN_LANDSCAPE = 0

Default landscape orientation.

ScreenOrientation SCREEN_PORTRAIT = 1

Default portrait orientation.

ScreenOrientation SCREEN_REVERSE_LANDSCAPE = 2

Reverse landscape orientation (upside down).

ScreenOrientation SCREEN_REVERSE_PORTRAIT = 3

Reverse portrait orientation (upside down).

ScreenOrientation SCREEN_SENSOR_LANDSCAPE = 4

Automatic landscape orientation (default or reverse depending on sensor).

ScreenOrientation SCREEN_SENSOR_PORTRAIT = 5

Automatic portrait orientation (default or reverse depending on sensor).

ScreenOrientation SCREEN_SENSOR = 6

Automatic landscape or portrait orientation (default or reverse depending on sensor).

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

enum CursorShape
CursorShape CURSOR_ARROW = 0

Arrow cursor shape. This is the default when not pointing anything that overrides the mouse cursor, such as a LineEdit or TextEdit.

CursorShape CURSOR_IBEAM = 1

I-beam cursor shape. This is used by default when hovering a control that accepts text input, such as LineEdit or TextEdit.

CursorShape CURSOR_POINTING_HAND = 2

Pointing hand cursor shape. This is used by default when hovering a LinkButton or a URL tag in a RichTextLabel.

CursorShape CURSOR_CROSS = 3

Crosshair cursor. This is intended to be displayed when the user needs precise aim over an element, such as a rectangle selection tool or a color picker.

CursorShape CURSOR_WAIT = 4

Wait cursor. On most cursor themes, this displays a spinning icon besides the arrow. Intended to be used for non-blocking operations (when the user can do something else at the moment). See also CURSOR_BUSY.

CursorShape CURSOR_BUSY = 5

Wait cursor. On most cursor themes, this replaces the arrow with a spinning icon. Intended to be used for blocking operations (when the user can't do anything else at the moment). See also CURSOR_WAIT.

CursorShape CURSOR_DRAG = 6

Dragging hand cursor. This is displayed during drag-and-drop operations. See also CURSOR_CAN_DROP.

CursorShape CURSOR_CAN_DROP = 7

"Can drop" cursor. This is displayed during drag-and-drop operations if hovering over a Control that can accept the drag-and-drop event. On most cursor themes, this displays a dragging hand with an arrow symbol besides it. See also CURSOR_DRAG.

CursorShape CURSOR_FORBIDDEN = 8

Forbidden cursor. This is displayed during drag-and-drop operations if the hovered Control can't accept the drag-and-drop event.

CursorShape CURSOR_VSIZE = 9

Vertical resize cursor. Intended to be displayed when the hovered Control can be vertically resized using the mouse. See also CURSOR_VSPLIT.

CursorShape CURSOR_HSIZE = 10

Horizontal resize cursor. Intended to be displayed when the hovered Control can be horizontally resized using the mouse. See also CURSOR_HSPLIT.

CursorShape CURSOR_BDIAGSIZE = 11

Secondary diagonal resize cursor (top-right/bottom-left). Intended to be displayed when the hovered Control can be resized on both axes at once using the mouse.

CursorShape CURSOR_FDIAGSIZE = 12

Main diagonal resize cursor (top-left/bottom-right). Intended to be displayed when the hovered Control can be resized on both axes at once using the mouse.

CursorShape CURSOR_MOVE = 13

Move cursor. Intended to be displayed when the hovered Control can be moved using the mouse.

CursorShape CURSOR_VSPLIT = 14

Vertical split cursor. This is displayed when hovering a Control with splits that can be vertically resized using the mouse, such as VSplitContainer. On some cursor themes, this cursor may have the same appearance as CURSOR_VSIZE.

CursorShape CURSOR_HSPLIT = 15

Horizontal split cursor. This is displayed when hovering a Control with splits that can be horizontally resized using the mouse, such as HSplitContainer. On some cursor themes, this cursor may have the same appearance as CURSOR_HSIZE.

CursorShape CURSOR_HELP = 16

Help cursor. On most cursor themes, this displays a question mark icon instead of the mouse cursor. Intended to be used when the user has requested help on the next element that will be clicked.

CursorShape CURSOR_MAX = 17

Represents the size of the CursorShape enum.

---

enum FileDialogMode
FileDialogMode FILE_DIALOG_MODE_OPEN_FILE = 0

The native file dialog allows selecting one, and only one file.

FileDialogMode FILE_DIALOG_MODE_OPEN_FILES = 1

The native file dialog allows selecting multiple files.

FileDialogMode FILE_DIALOG_MODE_OPEN_DIR = 2

The native file dialog only allows selecting a directory, disallowing the selection of any file.

FileDialogMode FILE_DIALOG_MODE_OPEN_ANY = 3

The native file dialog allows selecting one file or directory.

FileDialogMode FILE_DIALOG_MODE_SAVE_FILE = 4

The native file dialog will warn when a file exists.

---

enum WindowMode
WindowMode WINDOW_MODE_WINDOWED = 0

Windowed mode, i.e. Window doesn't occupy the whole screen (unless set to the size of the screen).

WindowMode WINDOW_MODE_MINIMIZED = 1

Minimized window mode, i.e. Window is not visible and available on window manager's window list. Normally happens when the minimize button is pressed.

WindowMode WINDOW_MODE_MAXIMIZED = 2

Maximized window mode, i.e. Window will occupy whole screen area except task bar and still display its borders. Normally happens when the maximize button is pressed.

WindowMode WINDOW_MODE_FULLSCREEN = 3

Full screen mode with full multi-window support.

Full screen window covers the entire display area of a screen and has no decorations. The display's video mode is not changed.

On Android: This enables immersive mode.

On macOS: A new desktop is used to display the running project.

Note: Regardless of the platform, enabling full screen will change the window size to match the monitor's size. Therefore, make sure your project supports multiple resolutions when enabling full screen mode.

WindowMode WINDOW_MODE_EXCLUSIVE_FULLSCREEN = 4

A single window full screen mode. This mode has less overhead, but only one window can be open on a given screen at a time (opening a child window or application switching will trigger a full screen transition).

Full screen window covers the entire display area of a screen and has no border or decorations. The display's video mode is not changed.

Note: This mode might not work with screen recording software.

On Android: This enables immersive mode.

On Windows: Depending on video driver, full screen transition might cause screens to go black for a moment.

On macOS: A new desktop is used to display the running project. Exclusive full screen mode prevents Dock and Menu from showing up when the mouse pointer is hovering the edge of the screen.

On Linux (X11): Exclusive full screen mode bypasses compositor.

On Linux (Wayland): Equivalent to WINDOW_MODE_FULLSCREEN.

Note: Regardless of the platform, enabling full screen will change the window size to match the monitor's size. Therefore, make sure your project supports multiple resolutions when enabling full screen mode.

---

enum ProgressState
ProgressState PROGRESS_STATE_NOPROGRESS = 0

Stops displaying progress and returns the button to its normal state.

ProgressState PROGRESS_STATE_INDETERMINATE = 1

The progress indicator shows an indeterminate progress.

On Windows, the progress indicator does not grow in size, but cycles repeatedly along the length of the taskbar button by default.

ProgressState PROGRESS_STATE_NORMAL = 2

The progress indicator shows progress normally.

ProgressState PROGRESS_STATE_ERROR = 3

The progress indicator shows that an error has occurred.

On Windows, the progress indicator turns red by default to show that an error has occurred in one of the windows that is broadcasting progress.

ProgressState PROGRESS_STATE_PAUSED = 4

The progress indicator shows it was paused.

On Windows, the progress indicator turns yellow by default to show that progress is currently stopped in one of the windows but can be resumed by the user.

---

enum WindowFlags
WindowFlags WINDOW_FLAG_RESIZE_DISABLED = 0

The window can't be resized by dragging its resize grip. It's still possible to resize the window using window_set_size(). This flag is ignored for full screen windows.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

WindowFlags WINDOW_FLAG_BORDERLESS = 1

The window do not have native title bar and other decorations. This flag is ignored for full-screen windows.

Note: This flag is implemented on Linux (X11/Wayland), macOS, and Windows.

WindowFlags WINDOW_FLAG_ALWAYS_ON_TOP = 2

The window is floating on top of all other windows. This flag is ignored for full-screen windows.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

WindowFlags WINDOW_FLAG_TRANSPARENT = 3

The window background can be transparent.

Note: This flag has no effect if is_window_transparency_available() returns false.

Note: Transparency support is implemented on Linux (X11/Wayland), macOS, and Windows, but availability might vary depending on GPU driver, display manager, and compositor capabilities.

Note: Transparency support is implemented on Android, but can only be enabled via ProjectSettings.display/window/per_pixel_transparency/allowed. This flag has no effect on Android.

WindowFlags WINDOW_FLAG_NO_FOCUS = 4

The window can't be focused. No-focus window will ignore all input, except mouse clicks.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

WindowFlags WINDOW_FLAG_POPUP = 5

Window is part of menu or OptionButton dropdown. This flag can't be changed when the window is visible. An active popup window will exclusively receive all input, without stealing focus from its parent. Popup windows are automatically closed when uses click outside it, or when an application is switched. Popup window must have transient parent set (see window_set_transient()).

Note: This flag is implemented on Linux (X11/Wayland), macOS, and Windows.

WindowFlags WINDOW_FLAG_EXTEND_TO_TITLE = 6

Window content is expanded to the full size of the window. Unlike borderless window, the frame is left intact and can be used to resize the window, title bar is transparent, but have minimize/maximize/close buttons.

Use window_set_window_buttons_offset() to adjust minimize/maximize/close buttons offset.

Use window_get_safe_title_margins() to determine area under the title bar that is not covered by decorations.

Note: This flag is implemented only on macOS.

WindowFlags WINDOW_FLAG_MOUSE_PASSTHROUGH = 7

All mouse events are passed to the underlying window of the same application.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

WindowFlags WINDOW_FLAG_SHARP_CORNERS = 8

Window style is overridden, forcing sharp corners.

Note: This flag is implemented only on Windows (11).

WindowFlags WINDOW_FLAG_EXCLUDE_FROM_CAPTURE = 9

Window is excluded from screenshots taken by screen_get_image(), screen_get_image_rect(), and screen_get_pixel().

Note: This flag is implemented on macOS and Windows (10, 20H1).

Note: Setting this flag will prevent standard screenshot methods from capturing a window image, but does NOT guarantee that other apps won't be able to capture an image. It should not be used as a DRM or security measure.

WindowFlags WINDOW_FLAG_POPUP_WM_HINT = 10

Signals the window manager that this window is supposed to be an implementation-defined "popup" (usually a floating, borderless, untileable and immovable child window).

Note: This flag is implemented on Linux (Wayland).

WindowFlags WINDOW_FLAG_MINIMIZE_DISABLED = 11

Window minimize button is disabled.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

WindowFlags WINDOW_FLAG_MAXIMIZE_DISABLED = 12

Window maximize button is disabled.

Note: This flag is implemented on Linux (X11), macOS, and Windows.

WindowFlags WINDOW_FLAG_MAX = 13

Represents the size of the WindowFlags enum.

---

enum WindowEvent
WindowEvent WINDOW_EVENT_MOUSE_ENTER = 0

Sent when the mouse pointer enters the window.

WindowEvent WINDOW_EVENT_MOUSE_EXIT = 1

Sent when the mouse pointer exits the window.

WindowEvent WINDOW_EVENT_FOCUS_IN = 2

Sent when the window grabs focus.

WindowEvent WINDOW_EVENT_FOCUS_OUT = 3

Sent when the window loses focus.

WindowEvent WINDOW_EVENT_CLOSE_REQUEST = 4

Sent when the user has attempted to close the window (e.g. close button is pressed).

WindowEvent WINDOW_EVENT_GO_BACK_REQUEST = 5

Sent when the device "Back" button is pressed.

Note: This event is implemented only on Android.

WindowEvent WINDOW_EVENT_DPI_CHANGE = 6

Sent when the window is moved to the display with different DPI, or display DPI is changed.

Note: This flag is implemented only on macOS and Linux (Wayland).

WindowEvent WINDOW_EVENT_TITLEBAR_CHANGE = 7

Sent when the window title bar decoration is changed (e.g. WINDOW_FLAG_EXTEND_TO_TITLE is set or window entered/exited full screen mode).

Note: This flag is implemented only on macOS.

WindowEvent WINDOW_EVENT_FORCE_CLOSE = 8

Sent when the window has been forcibly closed by the display server. The window will immediately hide and clean any internal rendering references.

Note: This flag is implemented only on Linux (Wayland).

WindowEvent WINDOW_EVENT_OUTPUT_MAX_LINEAR_VALUE_CHANGED = 9

Sent when the output max linear value returned by Window.get_output_max_linear_value() has changed.

This occurs when HDR output is enabled or disabled and when any HDR output luminance values of the window have changed, such as when the player adjusts their screen brightness setting or moves the window to a different screen.

---

enum WindowResizeEdge
WindowResizeEdge WINDOW_EDGE_TOP_LEFT = 0

Top-left edge of a window.

WindowResizeEdge WINDOW_EDGE_TOP = 1

Top edge of a window.

WindowResizeEdge WINDOW_EDGE_TOP_RIGHT = 2

Top-right edge of a window.

WindowResizeEdge WINDOW_EDGE_LEFT = 3

Left edge of a window.

WindowResizeEdge WINDOW_EDGE_RIGHT = 4

Right edge of a window.

WindowResizeEdge WINDOW_EDGE_BOTTOM_LEFT = 5

Bottom-left edge of a window.

WindowResizeEdge WINDOW_EDGE_BOTTOM = 6

Bottom edge of a window.

WindowResizeEdge WINDOW_EDGE_BOTTOM_RIGHT = 7

Bottom-right edge of a window.

WindowResizeEdge WINDOW_EDGE_MAX = 8

Represents the size of the WindowResizeEdge enum.

---

enum VSyncMode
VSyncMode VSYNC_DISABLED = 0

No vertical synchronization, which means the engine will display frames as fast as possible (tearing may be visible). Framerate is unlimited (regardless of Engine.max_fps).

VSyncMode VSYNC_ENABLED = 1

Default vertical synchronization mode, the image is displayed only on vertical blanking intervals (no tearing is visible). Framerate is limited by the monitor refresh rate (regardless of Engine.max_fps).

VSyncMode VSYNC_ADAPTIVE = 2

Behaves like VSYNC_DISABLED when the framerate drops below the screen's refresh rate to reduce stuttering (tearing may be visible). Otherwise, vertical synchronization is enabled to avoid tearing. Framerate is limited by the monitor refresh rate (regardless of Engine.max_fps). Behaves like VSYNC_ENABLED when using the Compatibility rendering method.

VSyncMode VSYNC_MAILBOX = 3

Displays the most recent image in the queue on vertical blanking intervals, while rendering to the other images (no tearing is visible). Framerate is unlimited (regardless of Engine.max_fps).

Although not guaranteed, the images can be rendered as fast as possible, which may reduce input lag (also called "Fast" V-Sync mode). VSYNC_MAILBOX works best when at least twice as many frames as the display refresh rate are rendered. Behaves like VSYNC_ENABLED when using the Compatibility rendering method.

---

enum HandleType
HandleType DISPLAY_HANDLE = 0

Display handle:

- Linux (X11): X11::Display* for the display.
- Linux (Wayland): wl_display for the display.
- Android: EGLDisplay for the display.

HandleType WINDOW_HANDLE = 1

Window handle:

- Windows: HWND for the window.
- Linux (X11): X11::Window* for the window.
- Linux (Wayland): wl_surface for the window.
- macOS: NSWindow* for the window.
- iOS: UIViewController* for the view controller.
- Android: jObject for the activity.

HandleType WINDOW_VIEW = 2

Window view:

- Windows: HDC for the window (only with the Compatibility renderer).
- macOS: NSView* for the window main view.
- iOS: UIView* for the window main view.

HandleType OPENGL_CONTEXT = 3

OpenGL context (only with the Compatibility renderer):

- Windows: HGLRC for the window (native GL), or EGLContext for the window (ANGLE).
- Linux (X11): GLXContext* for the window.
- Linux (Wayland): EGLContext for the window.
- macOS: NSOpenGLContext* for the window (native GL), or EGLContext for the window (ANGLE).
- Android: EGLContext for the window.

HandleType EGL_DISPLAY = 4

- Windows: EGLDisplay for the window (ANGLE).
- macOS: EGLDisplay for the window (ANGLE).
- Linux (Wayland): EGLDisplay for the window.

HandleType EGL_CONFIG = 5

- Windows: EGLConfig for the window (ANGLE).
- macOS: EGLConfig for the window (ANGLE).
- Linux (Wayland): EGLConfig for the window.

HandleType GLX_VISUALID = 6

The GLX VisualID for the window.

Note: Only available on Linux when using X11.

HandleType GLX_FBCONFIG = 7

The GLXFBConfig for the window.

Note: Only available on Linux when using X11.

---

enum TTSUtteranceEvent
TTSUtteranceEvent TTS_UTTERANCE_STARTED = 0

Utterance has begun to be spoken.

TTSUtteranceEvent TTS_UTTERANCE_ENDED = 1

Utterance was successfully finished.

TTSUtteranceEvent TTS_UTTERANCE_CANCELED = 2

Utterance was canceled, or TTS service was unable to process it.

TTSUtteranceEvent TTS_UTTERANCE_BOUNDARY = 3

Utterance reached a word or sentence boundary.

---

## Constants

INVALID_SCREEN = -1 

The ID that refers to a screen that does not exist. This is returned by some DisplayServer methods if no screen matches the requested result.

SCREEN_WITH_MOUSE_FOCUS = -4 

Represents the screen containing the mouse pointer.

Note: On Android, iOS, Web, and Linux (Wayland), this constant always represents the screen at index 0.

SCREEN_WITH_KEYBOARD_FOCUS = -3 

Represents the screen containing the window with the keyboard focus.

Note: On Android, iOS, Web, and Linux (Wayland), this constant always represents the screen at index 0.

SCREEN_PRIMARY = -2 

Represents the primary screen.

Note: On Android, iOS, Web, and Linux (Wayland), this constant always represents the screen at index 0.

SCREEN_OF_MAIN_WINDOW = -1 

Represents the screen where the main window is located. This is usually the default value in functions that allow specifying one of several screens.

Note: On Android, iOS, Web, and Linux (Wayland), this constant always represents the screen at index 0.

MAIN_WINDOW_ID = 0 

The ID of the main window spawned by the engine, which can be passed to methods expecting a window_id.

INVALID_WINDOW_ID = -1 

The ID that refers to a nonexistent window. This is returned by some DisplayServer methods if no window matches the requested result.

INVALID_INDICATOR_ID = -1 

The ID that refers to a nonexistent application status indicator.

---

## Method Descriptions

RID accessibility_create_element(window_id: int, role: AccessibilityRole) 

Deprecated: Use AccessibilityServer instead.

Creates a new, empty accessibility element resource.

Note: An accessibility element is created and freed automatically for each Node. In general, this function should not be called manually.

---

RID accessibility_create_sub_element(parent_rid: RID, role: AccessibilityRole, insert_pos: int = -1) 

Deprecated: Use AccessibilityServer instead.

Creates a new, empty accessibility sub-element resource. Sub-elements can be used to provide accessibility information for objects which are not Nodes, such as list items, table cells, or menu items. Sub-elements are freed automatically when the parent element is freed, or can be freed early using the accessibility_free_element() method.

---

RID accessibility_create_sub_text_edit_elements(parent_rid: RID, shaped_text: RID, min_height: float, insert_pos: int = -1, is_last_line: bool = false) 

Deprecated: Use AccessibilityServer instead.

Creates a new, empty accessibility sub-element from the shaped text buffer. Sub-elements are freed automatically when the parent element is freed, or can be freed early using the accessibility_free_element() method.

If is_last_line is true, no trailing newline is appended to the text content. Set to true for the last line in multi-line text fields and for single-line text fields.

---

Variant accessibility_element_get_meta(id: RID) const 

Deprecated: Use AccessibilityServer instead.

Returns the metadata of the accessibility element id.

---

void accessibility_element_set_meta(id: RID, meta: Variant) 

Deprecated: Use AccessibilityServer instead.

Sets the metadata of the accessibility element id to meta.

---

void accessibility_free_element(id: RID) 

Deprecated: Use AccessibilityServer instead.

Frees the accessibility element id created by accessibility_create_element(), accessibility_create_sub_element(), or accessibility_create_sub_text_edit_elements().

---

RID accessibility_get_window_root(window_id: int) const 

Deprecated: Use AccessibilityServer instead.

Returns the main accessibility element of the OS native window.

---

bool accessibility_has_element(id: RID) const 

Deprecated: Use AccessibilityServer instead.

Returns true if id is a valid accessibility element.

---

int accessibility_screen_reader_active() const 

Returns 1 if a screen reader, Braille display or other assistive app is active, 0 otherwise. Returns -1 if status is unknown.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Accessibility debugging tools, such as Accessibility Insights for Windows, Accessibility Inspector (macOS), or AT-SPI Browser (Linux/BSD), do not count as assistive apps and will not affect this value. To test your project with these tools, set ProjectSettings.accessibility/general/accessibility_support to 1.

---

void accessibility_set_window_focused(window_id: int, focused: bool) 

Deprecated: Use AccessibilityServer instead.

Sets the window focused state for assistive apps.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Advanced users only! Window objects call this method automatically.

---

void accessibility_set_window_rect(window_id: int, rect_out: Rect2, rect_in: Rect2) 

Deprecated: Use AccessibilityServer instead.

Sets window outer (with decorations) and inner (without decorations) bounds for assistive apps.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Advanced users only! Window objects call this method automatically.

---

int accessibility_should_increase_contrast() const 

Returns 1 if a high-contrast user interface theme should be used, 0 otherwise. Returns -1 if status is unknown.

Note: This method is implemented on Linux (X11/Wayland, GNOME), macOS, and Windows.

---

int accessibility_should_reduce_animation() const 

Returns 1 if flashing, blinking, and other moving content that can cause seizures in users with photosensitive epilepsy should be disabled, 0 otherwise. Returns -1 if status is unknown.

Note: This method is implemented on macOS and Windows.

---

int accessibility_should_reduce_transparency() const 

Returns 1 if background images, transparency, and other features that can reduce the contrast between the foreground and background should be disabled, 0 otherwise. Returns -1 if status is unknown.

Note: This method is implemented on macOS and Windows.

---

void accessibility_update_add_action(id: RID, action: AccessibilityAction, callable: Callable) 

Deprecated: Use AccessibilityServer instead.

Adds a callback for the accessibility action (action which can be performed by using a special screen reader command or buttons on the Braille display), and marks this action as supported. The action callback receives one Variant argument, which value depends on action type.

---

void accessibility_update_add_child(id: RID, child_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds a child accessibility element.

Note: Node children and sub-elements are added to the child list automatically.

---

void accessibility_update_add_custom_action(id: RID, action_id: int, action_description: String) 

Deprecated: Use AccessibilityServer instead.

Adds support for a custom accessibility action. action_id is passed as an argument to the callback of ACTION_CUSTOM action.

---

void accessibility_update_add_related_controls(id: RID, related_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds an element that is controlled by this element.

---

void accessibility_update_add_related_described_by(id: RID, related_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds an element that describes this element.

---

void accessibility_update_add_related_details(id: RID, related_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds an element that details this element.

---

void accessibility_update_add_related_flow_to(id: RID, related_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds an element that this element flow into.

---

void accessibility_update_add_related_labeled_by(id: RID, related_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds an element that labels this element.

---

void accessibility_update_add_related_radio_group(id: RID, related_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds an element that is part of the same radio group.

Note: This method should be called on each element of the group, using all other elements as related_id.

---

void accessibility_update_set_active_descendant(id: RID, other_id: RID) 

Deprecated: Use AccessibilityServer instead.

Adds an element that is an active descendant of this element.

---

void accessibility_update_set_background_color(id: RID, color: Color) 

Deprecated: Use AccessibilityServer instead.

Sets element background color.

---

void accessibility_update_set_bounds(id: RID, rect: Rect2) 

Deprecated: Use AccessibilityServer instead.

Sets element bounding box, relative to the node position.

---

void accessibility_update_set_checked(id: RID, checekd: bool) 

Deprecated: Use AccessibilityServer instead.

Sets element checked state.

---

void accessibility_update_set_classname(id: RID, classname: String) 

Deprecated: Use AccessibilityServer instead.

Sets element class name.

---

void accessibility_update_set_color_value(id: RID, color: Color) 

Deprecated: Use AccessibilityServer instead.

Sets element color value.

---

void accessibility_update_set_description(id: RID, description: String) 

Deprecated: Use AccessibilityServer instead.

Sets element accessibility description.

---

void accessibility_update_set_error_message(id: RID, other_id: RID) 

Deprecated: Use AccessibilityServer instead.

Sets an element which contains an error message for this element.

---

void accessibility_update_set_extra_info(id: RID, name: String) 

Deprecated: Use AccessibilityServer instead.

Sets element accessibility extra information added to the element name.

---

void accessibility_update_set_flag(id: RID, flag: AccessibilityFlags, value: bool) 

Deprecated: Use AccessibilityServer instead.

Sets element flag.

---

void accessibility_update_set_focus(id: RID) 

Deprecated: Use AccessibilityServer instead.

Sets currently focused element.

---

void accessibility_update_set_foreground_color(id: RID, color: Color) 

Deprecated: Use AccessibilityServer instead.

Sets element foreground color.

---

void accessibility_update_set_in_page_link_target(id: RID, other_id: RID) 

Deprecated: Use AccessibilityServer instead.

Sets target element for the link.

---

void accessibility_update_set_language(id: RID, language: String) 

Deprecated: Use AccessibilityServer instead.

Sets element text language.

---

void accessibility_update_set_list_item_count(id: RID, size: int) 

Deprecated: Use AccessibilityServer instead.

Sets number of items in the list.

---

void accessibility_update_set_list_item_expanded(id: RID, expanded: bool) 

Deprecated: Use AccessibilityServer instead.

Sets list/tree item expanded status.

---

void accessibility_update_set_list_item_index(id: RID, index: int) 

Deprecated: Use AccessibilityServer instead.

Sets the position of the element in the list.

---

void accessibility_update_set_list_item_level(id: RID, level: int) 

Deprecated: Use AccessibilityServer instead.

Sets the hierarchical level of the element in the list.

---

void accessibility_update_set_list_item_selected(id: RID, selected: bool) 

Deprecated: Use AccessibilityServer instead.

Sets list/tree item selected status.

---

void accessibility_update_set_list_orientation(id: RID, vertical: bool) 

Deprecated: Use AccessibilityServer instead.

Sets the orientation of the list elements.

---

void accessibility_update_set_live(id: RID, live: AccessibilityLiveMode) 

Deprecated: Use AccessibilityServer instead.

Sets the priority of the live region updates.

---

void accessibility_update_set_member_of(id: RID, group_id: RID) 

Deprecated: Use AccessibilityServer instead.

Sets the element to be a member of the group.

---

void accessibility_update_set_name(id: RID, name: String) 

Deprecated: Use AccessibilityServer instead.

Sets element accessibility name.

---

void accessibility_update_set_next_on_line(id: RID, other_id: RID) 

Deprecated: Use AccessibilityServer instead.

Sets next element on the line.

---

void accessibility_update_set_num_jump(id: RID, jump: float) 

Deprecated: Use AccessibilityServer instead.

Sets numeric value jump.

---

void accessibility_update_set_num_range(id: RID, min: float, max: float) 

Deprecated: Use AccessibilityServer instead.

Sets numeric value range.

---

void accessibility_update_set_num_step(id: RID, step: float) 

Deprecated: Use AccessibilityServer instead.

Sets numeric value step.

---

void accessibility_update_set_num_value(id: RID, position: float) 

Deprecated: Use AccessibilityServer instead.

Sets numeric value.

---

void accessibility_update_set_placeholder(id: RID, placeholder: String) 

Deprecated: Use AccessibilityServer instead.

Sets placeholder text.

---

void accessibility_update_set_popup_type(id: RID, popup: AccessibilityPopupType) 

Deprecated: Use AccessibilityServer instead.

Sets popup type for popup buttons.

---

void accessibility_update_set_previous_on_line(id: RID, other_id: RID) 

Deprecated: Use AccessibilityServer instead.

Sets previous element on the line.

---

void accessibility_update_set_role(id: RID, role: AccessibilityRole) 

Deprecated: Use AccessibilityServer instead.

Sets element accessibility role.

---

void accessibility_update_set_role_description(id: RID, description: String) 

Deprecated: Use AccessibilityServer instead.

Sets element accessibility role description text.

---

void accessibility_update_set_scroll_x(id: RID, position: float) 

Deprecated: Use AccessibilityServer instead.

Sets scroll bar x position.

---

void accessibility_update_set_scroll_x_range(id: RID, min: float, max: float) 

Deprecated: Use AccessibilityServer instead.

Sets scroll bar x range.

---

void accessibility_update_set_scroll_y(id: RID, position: float) 

Deprecated: Use AccessibilityServer instead.

Sets scroll bar y position.

---

void accessibility_update_set_scroll_y_range(id: RID, min: float, max: float) 

Deprecated: Use AccessibilityServer instead.

Sets scroll bar y range.

---

void accessibility_update_set_shortcut(id: RID, shortcut: String) 

Deprecated: Use AccessibilityServer instead.

Sets the list of keyboard shortcuts used by element.

---

void accessibility_update_set_state_description(id: RID, description: String) 

Deprecated: Use AccessibilityServer instead.

Sets human-readable description of the current checked state.

---

void accessibility_update_set_table_cell_position(id: RID, row_index: int, column_index: int) 

Deprecated: Use AccessibilityServer instead.

Sets cell position in the table.

---

void accessibility_update_set_table_cell_span(id: RID, row_span: int, column_span: int) 

Deprecated: Use AccessibilityServer instead.

Sets cell row/column span.

---

void accessibility_update_set_table_column_count(id: RID, count: int) 

Deprecated: Use AccessibilityServer instead.

Sets number of columns in the table.

---

void accessibility_update_set_table_column_index(id: RID, index: int) 

Deprecated: Use AccessibilityServer instead.

Sets position of the column.

---

void accessibility_update_set_table_row_count(id: RID, count: int) 

Deprecated: Use AccessibilityServer instead.

Sets number of rows in the table.

---

void accessibility_update_set_table_row_index(id: RID, index: int) 

Deprecated: Use AccessibilityServer instead.

Sets position of the row in the table.

---

void accessibility_update_set_text_align(id: RID, align: HorizontalAlignment) 

Deprecated: Use AccessibilityServer instead.

Sets element text alignment.

---

void accessibility_update_set_text_decorations(id: RID, underline: bool, strikethrough: bool, overline: bool) 

Deprecated: Use AccessibilityServer instead.

Sets text underline/overline/strikethrough.

---

void accessibility_update_set_text_orientation(id: RID, vertical: bool) 

Deprecated: Use AccessibilityServer instead.

Sets text orientation.

---

void accessibility_update_set_text_selection(id: RID, text_start_id: RID, start_char: int, text_end_id: RID, end_char: int) 

Deprecated: Use AccessibilityServer instead.

Sets text selection to the text field. text_start_id and text_end_id should be elements created by accessibility_create_sub_text_edit_elements(). Character offsets are relative to the corresponding element.

---

void accessibility_update_set_tooltip(id: RID, tooltip: String) 

Deprecated: Use AccessibilityServer instead.

Sets tooltip text.

---

void accessibility_update_set_transform(id: RID, transform: Transform2D) 

Deprecated: Use AccessibilityServer instead.

Sets element 2D transform.

---

void accessibility_update_set_url(id: RID, url: String) 

Deprecated: Use AccessibilityServer instead.

Sets link URL.

---

void accessibility_update_set_value(id: RID, value: String) 

Deprecated: Use AccessibilityServer instead.

Sets element text value.

---

void beep() const 

Plays the beep sound from the operative system, if possible. Because it comes from the OS, the beep sound will be audible even if the application is muted. It may also be disabled for the entire OS by the user.

Note: This method is implemented on macOS, Linux (X11/Wayland), and Windows.

---

String clipboard_get() const 

Returns the user's clipboard as a string if possible.

---

Image clipboard_get_image() const 

Returns the user's clipboard as an image if possible.

Note: This method uses the copied pixel data, e.g. from an image editing software or a web browser, not an image file copied from file explorer.

---

String clipboard_get_primary() const 

Returns the user's primary [https://unix.stackexchange.com/questions/139191/whats-the-difference-between-primary-selection-and-clipboard-buffer] clipboard as a string if possible. This is the clipboard that is set when the user selects text in any application, rather than when pressing Ctrl + C. The clipboard data can then be pasted by clicking the middle mouse button in any application that supports the primary clipboard mechanism.

Note: This method is only implemented on Linux (X11/Wayland).

---

bool clipboard_has() const 

Returns true if there is a text content on the user's clipboard.

---

bool clipboard_has_image() const 

Returns true if there is an image content on the user's clipboard.

---

void clipboard_set(clipboard: String) 

Sets the user's clipboard content to the given string.

---

void clipboard_set_primary(clipboard_primary: String) 

Sets the user's primary [https://unix.stackexchange.com/questions/139191/whats-the-difference-between-primary-selection-and-clipboard-buffer] clipboard content to the given string. This is the clipboard that is set when the user selects text in any application, rather than when pressing Ctrl + C. The clipboard data can then be pasted by clicking the middle mouse button in any application that supports the primary clipboard mechanism.

Note: This method is only implemented on Linux (X11/Wayland).

---

bool color_picker(callback: Callable) 

Displays OS native color picker.

Callbacks have the following arguments: status: bool, color: Color.

Note: This method is implemented if the display server has the FEATURE_NATIVE_COLOR_PICKER feature.

Note: This method is only implemented on Linux (X11/Wayland).

---

int create_status_indicator(icon: Texture2D, tooltip: String, callback: Callable) 

Creates a new application status indicator with the specified icon, tooltip, and activation callback.

callback should take two arguments: the pressed mouse button (one of the MouseButton constants) and the click position in screen coordinates (a Vector2i).

---

CursorShape cursor_get_shape() const 

Returns the default mouse cursor shape set by cursor_set_shape().

---

void cursor_set_custom_image(cursor: Resource, shape: CursorShape = 0, hotspot: Vector2 = Vector2(0, 0)) 

Sets a custom mouse cursor image for the given shape. This means the user's operating system and mouse cursor theme will no longer influence the mouse cursor's appearance.

cursor can be either a Texture2D or an Image, and it should not be larger than 256×256 to display correctly. Optionally, hotspot can be set to offset the image's position relative to the click point. By default, hotspot is set to the top-left corner of the image. See also cursor_set_shape().

Note: On Web, calling this method every frame can cause the cursor to flicker.

---

void cursor_set_shape(shape: CursorShape) 

Sets the default mouse cursor shape. The cursor's appearance will vary depending on the user's operating system and mouse cursor theme. See also cursor_get_shape() and cursor_set_custom_image().

---

void delete_status_indicator(id: int) 

Removes the application status indicator.

---

Error dialog_input_text(title: String, description: String, existing_text: String, callback: Callable) 

Shows a text input dialog which uses the operating system's native look-and-feel. callback should accept a single String parameter which contains the text field's contents.

Note: This method is implemented if the display server has the FEATURE_NATIVE_DIALOG_INPUT feature. Supported platforms include macOS, Windows, and Android.

---

Error dialog_show(title: String, description: String, buttons: PackedStringArray, callback: Callable) 

Shows a text dialog which uses the operating system's native look-and-feel. callback should accept a single int parameter which corresponds to the index of the pressed button.

Note: This method is implemented if the display server has the FEATURE_NATIVE_DIALOG feature. Supported platforms include macOS, Windows, and Android.

---

void enable_for_stealing_focus(process_id: int) 

Allows the process_id PID to steal focus from this window. In other words, this disables the operating system's focus stealing protection for the specified PID.

Note: This method is implemented only on Windows.

---

Error file_dialog_show(title: String, current_directory: String, filename: String, show_hidden: bool, mode: FileDialogMode, filters: PackedStringArray, callback: Callable, parent_window_id: int = 0) 

Displays OS native dialog for selecting files or directories in the file system.

Each filter string in the filters array should be formatted like this: *.png,*.jpg,*.jpeg;Image Files;image/png,image/jpeg. The description text of the filter is optional and can be omitted. It is recommended to set both file extension and MIME type. See also FileDialog.filters.

Callbacks have the following arguments: status: bool, selected_paths: PackedStringArray, selected_filter_index: int. On Android, the third callback argument (selected_filter_index) is always 0.

Note: This method is implemented if the display server has the FEATURE_NATIVE_DIALOG_FILE feature. Supported platforms include Linux (X11/Wayland), Windows, macOS, and Android.

Note: current_directory might be ignored.

Note: Embedded file dialogs and Windows file dialogs support only file extensions, while Android, Linux, and macOS file dialogs also support MIME types.

Note: On Android and Linux, show_hidden is ignored.

Note: On Android and macOS, native file dialogs have no title.

Note: On macOS, sandboxed apps will save security-scoped bookmarks to retain access to the opened folders across multiple sessions. Use OS.get_granted_permissions() to get a list of saved bookmarks.

Note: On Android, this method uses the Android Storage Access Framework (SAF).

The file picker returns a URI instead of a filesystem path. This URI can be passed directly to FileAccess to perform read/write operations.

When using FILE_DIALOG_MODE_OPEN_DIR, it returns a tree URI that grants full access to the selected directory. File operations inside this directory can be performed by passing a path on the form treeUri#relative/path/to/file to FileAccess.

To avoid opening the file picker again after each app restart, you can take persistable URI permission as follows:

```
val uri = "content://com.android..." # URI of the selected file or folder.
val persist = true # Set to false to release the persistable permission.
var android_runtime = Engine.get_singleton("AndroidRuntime")
android_runtime.updatePersistableUriPermission(uri, persist)
```

The persistable URI permission remains valid across app restarts as long as the directory is not moved, renamed, or deleted.

---

Error file_dialog_with_options_show(title: String, current_directory: String, root: String, filename: String, show_hidden: bool, mode: FileDialogMode, filters: PackedStringArray, options: Array[Dictionary], callback: Callable, parent_window_id: int = 0) 

Displays OS native dialog for selecting files or directories in the file system with additional user selectable options.

Each filter string in the filters array should be formatted like this: *.png,*.jpg,*.jpeg;Image Files;image/png,image/jpeg. The description text of the filter is optional and can be omitted. It is recommended to set both file extension and MIME type. See also FileDialog.filters.

options is array of Dictionarys with the following keys:

- "name" - option's name String.
- "values" - PackedStringArray of values. If empty, boolean option (check box) is used.
- "default" - default selected option index (int) or default boolean value (bool).

Callbacks have the following arguments: status: bool, selected_paths: PackedStringArray, selected_filter_index: int, selected_option: Dictionary.

Note: This method is implemented if the display server has the FEATURE_NATIVE_DIALOG_FILE_EXTRA feature. Supported platforms include Linux (X11/Wayland), Windows, and macOS.

Note: current_directory might be ignored.

Note: Embedded file dialogs and Windows file dialogs support only file extensions, while Android, Linux, and macOS file dialogs also support MIME types.

Note: On Linux (X11), show_hidden is ignored.

Note: On macOS, native file dialogs have no title.

Note: On macOS, sandboxed apps will save security-scoped bookmarks to retain access to the opened folders across multiple sessions. Use OS.get_granted_permissions() to get a list of saved bookmarks.

---

void force_process_and_drop_events() 

Forces window manager processing while ignoring all InputEvents. See also process_events().

Note: This method is implemented on Windows and macOS.

---

Color get_accent_color() const 

Returns OS theme accent color. Returns Color(0, 0, 0, 0), if accent color is unknown.

Note: This method is implemented on macOS, Windows, Android, and Linux (X11/Wayland).

---

Color get_base_color() const 

Returns the OS theme base color (default control background). Returns Color(0, 0, 0, 0) if the base color is unknown.

Note: This method is implemented on macOS, Windows, and Android.

---

Array[Rect2] get_display_cutouts() const 

Returns an Array of Rect2, each of which is the bounding rectangle for a display cutout or notch. These are non-functional areas on edge-to-edge screens used by cameras and sensors. Returns an empty array if the device does not have cutouts. See also get_display_safe_area().

Note: Currently only implemented on Android. Other platforms will return an empty array even if they do have display cutouts or notches.

---

Rect2i get_display_safe_area() const 

Returns the unobscured area of the display where interactive controls should be rendered. See also get_display_cutouts().

Note: Currently only implemented on Android and iOS. On other platforms, screen_get_usable_rect(SCREEN_OF_MAIN_WINDOW) will be returned as a fallback. See also screen_get_usable_rect().

---

int get_keyboard_focus_screen() const 

Returns the index of the screen containing the window with the keyboard focus, or the primary screen if there's no focused window.

Note: This method is implemented on Linux/X11, macOS, and Windows. On other platforms, this method always returns the primary screen.

---

String get_name() const 

Returns the name of the DisplayServer currently in use. Most operating systems only have a single DisplayServer, but Linux has access to more than one DisplayServer (currently X11 and Wayland).

The names of built-in display servers are Windows, macOS, X11 (Linux), Wayland (Linux), Android, iOS, web (HTML5), and headless (when started with the --headless command line argument).

---

int get_primary_screen() const 

Returns the index of the primary screen.

Note: This method is implemented on Linux/X11, macOS, and Windows. On other platforms, this method always returns 0.

---

int get_screen_count() const 

Returns the number of displays available.

Note: This method is implemented on Linux (X11 and Wayland), macOS, and Windows. On other platforms, this method always returns 1.

---

int get_screen_from_rect(rect: Rect2) const 

Returns the index of the screen that overlaps the most with the given rectangle. Returns INVALID_SCREEN if the rectangle doesn't overlap with any screen or has no area.

---

bool get_swap_cancel_ok() 

Returns true if positions of OK and Cancel buttons are swapped in dialogs. This is enabled by default on Windows to follow interface conventions, and be toggled by changing ProjectSettings.gui/common/swap_cancel_ok.

Note: This doesn't affect native dialogs such as the ones spawned by dialog_show().

---

int get_window_at_screen_position(position: Vector2i) const 

Returns the ID of the window at the specified screen position (in pixels). On multi-monitor setups, the screen position is relative to the virtual desktop area. On multi-monitor setups with different screen resolutions or orientations, the origin may be located outside any display like this:

```
* (0, 0)        +-------+
                |       |
+-------------+ |       |
|             | |       |
|             | |       |
+-------------+ +-------+
```

---

PackedInt32Array get_window_list() const 

Returns the list of Godot window IDs belonging to this process.

Note: Native dialogs are not included in this list.

---

int global_menu_add_check_item(menu_root: String, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a new checkable item with text label to the global menu with ID menu_root.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_icon_check_item(menu_root: String, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a new checkable item with text label and icon icon to the global menu with ID menu_root.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_icon_item(menu_root: String, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a new item with text label and icon icon to the global menu with ID menu_root.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_icon_radio_check_item(menu_root: String, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a new radio-checkable item with text label and icon icon to the global menu with ID menu_root.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: Radio-checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See global_menu_set_item_checked() for more info on how to control it.

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_item(menu_root: String, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a new item with text label to the global menu with ID menu_root.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_multistate_item(menu_root: String, label: String, max_states: int, default_state: int, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a new item with text label to the global menu with ID menu_root.

Contrarily to normal binary items, multistate items can have more than two states, as defined by max_states. Each press or activate of the item will increase the state by one. The default value is defined by default_state.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: By default, there's no indication of the current item state, it should be changed manually.

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_radio_check_item(menu_root: String, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a new radio-checkable item with text label to the global menu with ID menu_root.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: Radio-checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See global_menu_set_item_checked() for more info on how to control it.

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_separator(menu_root: String, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds a separator between items to the global menu with ID menu_root. Separators also occupy an index.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

int global_menu_add_submenu_item(menu_root: String, label: String, submenu: String, index: int = -1) 

Deprecated: Use NativeMenu or PopupMenu instead.

Adds an item that will act as a submenu of the global menu menu_root. The submenu argument is the ID of the global menu root that will be shown when the item is clicked.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

void global_menu_clear(menu_root: String) 

Deprecated: Use NativeMenu or PopupMenu instead.

Removes all items from the global menu with ID menu_root.

Note: This method is implemented only on macOS.

Supported system menu IDs:

```
"_main" - Main menu (macOS).
"_dock" - Dock popup menu (macOS).
"_apple" - Apple menu (macOS, custom items added before "Services").
"_window" - Window menu (macOS, custom items added after "Bring All to Front").
"_help" - Help menu (macOS).
```

---

Key global_menu_get_item_accelerator(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the accelerator of the item at index idx. Accelerators are special combinations of keys that activate the item, no matter which control is focused.

Note: This method is implemented only on macOS.

---

Callable global_menu_get_item_callback(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the callback of the item at index idx.

Note: This method is implemented only on macOS.

---

int global_menu_get_item_count(menu_root: String) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns number of items in the global menu with ID menu_root.

Note: This method is implemented only on macOS.

---

Texture2D global_menu_get_item_icon(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the icon of the item at index idx.

Note: This method is implemented only on macOS.

---

int global_menu_get_item_indentation_level(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the horizontal offset of the item at the given idx.

Note: This method is implemented only on macOS.

---

int global_menu_get_item_index_from_tag(menu_root: String, tag: Variant) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the index of the item with the specified tag. Indices are automatically assigned to each item by the engine, and cannot be set manually.

Note: This method is implemented only on macOS.

---

int global_menu_get_item_index_from_text(menu_root: String, text: String) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the index of the item with the specified text. Indices are automatically assigned to each item by the engine, and cannot be set manually.

Note: This method is implemented only on macOS.

---

Callable global_menu_get_item_key_callback(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the callback of the item accelerator at index idx.

Note: This method is implemented only on macOS.

---

int global_menu_get_item_max_states(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns number of states of a multistate item. See global_menu_add_multistate_item() for details.

Note: This method is implemented only on macOS.

---

int global_menu_get_item_state(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the state of a multistate item. See global_menu_add_multistate_item() for details.

Note: This method is implemented only on macOS.

---

String global_menu_get_item_submenu(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the submenu ID of the item at index idx. See global_menu_add_submenu_item() for more info on how to add a submenu.

Note: This method is implemented only on macOS.

---

Variant global_menu_get_item_tag(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the metadata of the specified item, which might be of any type. You can set it with global_menu_set_item_tag(), which provides a simple way of assigning context data to items.

Note: This method is implemented only on macOS.

---

String global_menu_get_item_text(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the text of the item at index idx.

Note: This method is implemented only on macOS.

---

String global_menu_get_item_tooltip(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns the tooltip associated with the specified index idx.

Note: This method is implemented only on macOS.

---

Dictionary global_menu_get_system_menu_roots() const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns Dictionary of supported system menu IDs and names.

Note: This method is implemented only on macOS.

---

bool global_menu_is_item_checkable(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns true if the item at index idx is checkable in some way, i.e. if it has a checkbox or radio button.

Note: This method is implemented only on macOS.

---

bool global_menu_is_item_checked(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns true if the item at index idx is checked.

Note: This method is implemented only on macOS.

---

bool global_menu_is_item_disabled(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns true if the item at index idx is disabled. When it is disabled it can't be selected, or its action invoked.

See global_menu_set_item_disabled() for more info on how to disable an item.

Note: This method is implemented only on macOS.

---

bool global_menu_is_item_hidden(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns true if the item at index idx is hidden.

See global_menu_set_item_hidden() for more info on how to hide an item.

Note: This method is implemented only on macOS.

---

bool global_menu_is_item_radio_checkable(menu_root: String, idx: int) const 

Deprecated: Use NativeMenu or PopupMenu instead.

Returns true if the item at index idx has radio button-style checkability.

Note: This is purely cosmetic; you must add the logic for checking/unchecking items in radio groups.

Note: This method is implemented only on macOS.

---

void global_menu_remove_item(menu_root: String, idx: int) 

Deprecated: Use NativeMenu or PopupMenu instead.

Removes the item at index idx from the global menu menu_root.

Note: The indices of items after the removed item will be shifted by one.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_accelerator(menu_root: String, idx: int, keycode: Key) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the accelerator of the item at index idx. keycode can be a single Key, or a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: This method is implemented only on macOS.

---

void global_menu_set_item_callback(menu_root: String, idx: int, callback: Callable) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the callback of the item at index idx. Callback is emitted when an item is pressed.

Note: The callback Callable needs to accept exactly one Variant parameter, the parameter passed to the Callable will be the value passed to the tag parameter when the menu item was created.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_checkable(menu_root: String, idx: int, checkable: bool) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets whether the item at index idx has a checkbox. If false, sets the type of the item to plain text.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_checked(menu_root: String, idx: int, checked: bool) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the checkstate status of the item at index idx.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_disabled(menu_root: String, idx: int, disabled: bool) 

Deprecated: Use NativeMenu or PopupMenu instead.

Enables/disables the item at index idx. When it is disabled, it can't be selected and its action can't be invoked.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_hidden(menu_root: String, idx: int, hidden: bool) 

Deprecated: Use NativeMenu or PopupMenu instead.

Hides/shows the item at index idx. When it is hidden, an item does not appear in a menu and its action cannot be invoked.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_hover_callbacks(menu_root: String, idx: int, callback: Callable) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the callback of the item at index idx. The callback is emitted when an item is hovered.

Note: The callback Callable needs to accept exactly one Variant parameter, the parameter passed to the Callable will be the value passed to the tag parameter when the menu item was created.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_icon(menu_root: String, idx: int, icon: Texture2D) 

Deprecated: Use NativeMenu or PopupMenu instead.

Replaces the Texture2D icon of the specified idx.

Note: This method is implemented only on macOS.

Note: This method is not supported by macOS "_dock" menu items.

---

void global_menu_set_item_indentation_level(menu_root: String, idx: int, level: int) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the horizontal offset of the item at the given idx.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_key_callback(menu_root: String, idx: int, key_callback: Callable) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the callback of the item at index idx. Callback is emitted when its accelerator is activated.

Note: The key_callback Callable needs to accept exactly one Variant parameter, the parameter passed to the Callable will be the value passed to the tag parameter when the menu item was created.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_max_states(menu_root: String, idx: int, max_states: int) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets number of state of a multistate item. See global_menu_add_multistate_item() for details.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_radio_checkable(menu_root: String, idx: int, checkable: bool) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the type of the item at the specified index idx to radio button. If false, sets the type of the item to plain text.

Note: This is purely cosmetic; you must add the logic for checking/unchecking items in radio groups.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_state(menu_root: String, idx: int, state: int) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the state of a multistate item. See global_menu_add_multistate_item() for details.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_submenu(menu_root: String, idx: int, submenu: String) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the submenu of the item at index idx. The submenu is the ID of a global menu root that would be shown when the item is clicked.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_tag(menu_root: String, idx: int, tag: Variant) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the metadata of an item, which may be of any type. You can later get it with global_menu_get_item_tag(), which provides a simple way of assigning context data to items.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_text(menu_root: String, idx: int, text: String) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the text of the item at index idx.

Note: This method is implemented only on macOS.

---

void global_menu_set_item_tooltip(menu_root: String, idx: int, tooltip: String) 

Deprecated: Use NativeMenu or PopupMenu instead.

Sets the String tooltip of the item at the specified index idx.

Note: This method is implemented only on macOS.

---

void global_menu_set_popup_callbacks(menu_root: String, open_callback: Callable, close_callback: Callable) 

Deprecated: Use NativeMenu or PopupMenu instead.

Registers callables to emit when the menu is respectively about to show or closed. Callback methods should have zero arguments.

---

bool has_additional_outputs() const 

Returns true if any additional outputs have been registered via register_additional_output().

---

bool has_feature(feature: Feature) const 

Returns true if the specified feature is supported by the current DisplayServer, false otherwise.

---

bool has_hardware_keyboard() const 

Returns true if a hardware keyboard is connected.

Note: This method is implemented on Android and iOS. On other platforms, this method always returns true.

---

void help_set_search_callbacks(search_callback: Callable, action_callback: Callable) 

Sets native help system search callbacks.

search_callback has the following arguments: String search_string, int result_limit and return a Dictionary with "key, display name" pairs for the search results. Called when the user enters search terms in the Help menu.

action_callback has the following arguments: String key. Called when the user selects a search result in the Help menu.

Note: This method is implemented only on macOS.

---

Vector2i ime_get_selection() const 

Returns the text selection in the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] composition string, with the Vector2i's x component being the caret position and y being the length of the selection.

Note: This method is implemented only on macOS.

---

String ime_get_text() const 

Returns the composition string contained within the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] window.

Note: This method is implemented only on macOS.

---

bool is_dark_mode() const 

Returns true if OS is using dark mode.

Note: This method is implemented on Android, iOS, macOS, Windows, and Linux (X11/Wayland).

---

bool is_dark_mode_supported() const 

Returns true if OS supports dark mode.

Note: This method is implemented on Android, iOS, macOS, Windows, and Linux (X11/Wayland).

---

bool is_in_pip_mode(window_id: int = 0) 

Returns true if the application is in picture-in-picture mode.

Note: This method is implemented on Android.

---

bool is_touchscreen_available() const 

Returns true if touch events are available (Android or iOS), the capability is detected on the Web platform or if ProjectSettings.input_devices/pointing/emulate_touch_from_mouse is true.

---

bool is_window_transparency_available() const 

Returns true if the window background can be made transparent. This method returns false if ProjectSettings.display/window/per_pixel_transparency/allowed is set to false, or if transparency is not supported by the renderer or OS compositor.

---

int keyboard_get_current_layout() const 

Returns active keyboard layout index.

Note: This method is implemented on Linux (X11/Wayland), macOS, and Windows.

---

Key keyboard_get_keycode_from_physical(keycode: Key) const 

Converts a physical (US QWERTY) keycode to one in the active keyboard layout.

Note: This method is implemented on Linux (X11/Wayland), macOS and Windows.

---

Key keyboard_get_label_from_physical(keycode: Key) const 

Converts a physical (US QWERTY) keycode to localized label printed on the key in the active keyboard layout.

Note: This method is implemented on Linux (X11/Wayland), macOS and Windows.

---

int keyboard_get_layout_count() const 

Returns the number of keyboard layouts.

Note: This method is implemented on Linux (X11/Wayland), macOS and Windows.

---

String keyboard_get_layout_language(index: int) const 

Returns the ISO-639/BCP-47 language code of the keyboard layout at position index.

Note: This method is implemented on Linux (X11/Wayland), macOS and Windows.

---

String keyboard_get_layout_name(index: int) const 

Returns the localized name of the keyboard layout at position index.

Note: This method is implemented on Linux (X11/Wayland), macOS and Windows.

---

void keyboard_set_current_layout(index: int) 

Sets the active keyboard layout.

Note: This method is implemented on Linux (X11/Wayland), macOS and Windows.

---

BitField[MouseButtonMask] mouse_get_button_state() const 

Returns the current state of mouse buttons (whether each button is pressed) as a bitmask. If multiple mouse buttons are pressed at the same time, the bits are added together. Equivalent to Input.get_mouse_button_mask().

---

MouseMode mouse_get_mode() const 

Returns the current mouse mode. See also mouse_set_mode().

---

Vector2i mouse_get_position() const 

Returns the mouse cursor's current position in screen coordinates.

---

void mouse_set_mode(mouse_mode: MouseMode) 

Sets the current mouse mode. See also mouse_get_mode().

---

void pip_mode_enter(window_id: int = 0) 

Enters picture-in-picture mode.

Note: This method is implemented on Android.

---

void pip_mode_set_aspect_ratio(numerator: int, denominator: int, window_id: int = 0) 

Specifies the aspect ratio for picture-in-picture mode.

Note: This method is implemented on Android.

---

void pip_mode_set_auto_enter_on_background(auto_enter_on_background: bool, window_id: int = 0) 

Specifies whether picture-in-picture mode should be entered automatically when the application goes in the background.

Note: This method is implemented on Android.

---

void process_events() 

Perform window manager processing, including input flushing. See also force_process_and_drop_events(), Input.flush_buffered_events() and Input.use_accumulated_input.

---

void register_additional_output(object: Object) 

Registers an Object which represents an additional output that will be rendered too, beyond normal windows. The Object is only used as an identifier, which can be later passed to unregister_additional_output().

This can be used to prevent Godot from skipping rendering when no normal windows are visible.

---

int screen_get_dpi(screen: int = -1) const 

Returns the dots per inch density of the specified screen. Returns platform specific default value if screen is invalid.

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: On macOS, returned value is inaccurate if fractional display scaling mode is used.

Note: On Android devices, the actual screen densities are grouped into six generalized densities:

```
   ldpi - 120 dpi
   mdpi - 160 dpi
   hdpi - 240 dpi
  xhdpi - 320 dpi
 xxhdpi - 480 dpi
xxxhdpi - 640 dpi
```

Note: This method is implemented on Android, iOS, Linux (X11/Wayland), macOS, Web, and Windows. On other platforms, this method always returns 72.

---

Image screen_get_image(screen: int = -1) const 

Returns a screenshot of the screen. Returns null if screen is invalid or the DisplayServer fails to capture screenshot.

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: This method is implemented on Linux (X11, excluding XWayland), macOS, and Windows. On other platforms, this method always returns null.

Note: On macOS, this method requires the "Screen Recording" permission. If permission is not granted, this method returns a screenshot that will not include other application windows or OS elements not related to the application.

---

Image screen_get_image_rect(rect: Rect2i) const 

Returns a screenshot of the screen region defined by rect. Returns null if rect is outside screen bounds or the DisplayServer fails to capture screenshot.

Note: This method is implemented on macOS and Windows. On other platforms, this method always returns null.

Note: On macOS, this method requires the "Screen Recording" permission. If permission is not granted, this method returns a screenshot that will not include other application windows or OS elements not related to the application.

---

float screen_get_max_scale() const 

Returns the greatest scale factor of all screens.

Note: On macOS returned value is 2.0 if there is at least one hiDPI (Retina) screen in the system, and 1.0 in all other cases.

Note: This method is implemented only on macOS.

---

ScreenOrientation screen_get_orientation(screen: int = -1) const 

Returns the screen's current orientation. See also screen_set_orientation(). Returns SCREEN_LANDSCAPE if screen is invalid.

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: This method is implemented on Android and iOS. On other platforms, this method always returns SCREEN_LANDSCAPE.

---

Color screen_get_pixel(position: Vector2i) const 

Returns the color of the pixel at the given screen position. On multi-monitor setups, the screen position is relative to the virtual desktop area.

Note: This method is implemented on Linux (X11, excluding XWayland), macOS, and Windows. On other platforms, this method always returns Color(0, 0, 0, 1).

Note: On macOS, this method requires the "Screen Recording" permission. If permission is not granted, this method returns a color from a screenshot that will not include other application windows or OS elements not related to the application.

---

Vector2i screen_get_position(screen: int = -1) const 

Returns the screen's top-left corner position in pixels. Returns Vector2i.ZERO if screen is invalid. On multi-monitor setups, the screen position is relative to the virtual desktop area. On multi-monitor setups with different screen resolutions or orientations, the origin might be located outside any display like this:

```
* (0, 0)        +-------+
                |       |
+-------------+ |       |
|             | |       |
|             | |       |
+-------------+ +-------+
```

See also screen_get_size().

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

---

float screen_get_refresh_rate(screen: int = -1) const 

Returns the current refresh rate of the specified screen. When V-Sync is enabled, this returns the maximum framerate the project can effectively reach. Returns -1.0 if screen is invalid or the DisplayServer fails to find the refresh rate for the specified screen.

To fallback to a default refresh rate if the method fails, try:

```gdscript
var refresh_rate = DisplayServer.screen_get_refresh_rate()
if refresh_rate < 0:
    refresh_rate = 60.0
```

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: This method is implemented on Android, iOS, macOS, Linux (X11 and Wayland), and Windows. On other platforms, this method always returns -1.0.

---

float screen_get_scale(screen: int = -1) const 

Returns the scale factor of the specified screen by index. Returns 1.0 if screen is invalid.

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: On macOS, the returned value is 2.0 for hiDPI (Retina) screens, and 1.0 for all other cases.

Note: On Linux (Wayland), the returned value is accurate only when screen is SCREEN_OF_MAIN_WINDOW. Due to API limitations, passing a direct index will return a rounded-up integer, if the screen has a fractional scale (e.g. 1.25 would get rounded up to 2.0).

Note: This method is implemented on Android, iOS, Web, macOS, and Linux (Wayland). On other platforms, this method always returns 1.0.

---

Vector2i screen_get_size(screen: int = -1) const 

Returns the screen's size in pixels. See also screen_get_position() and screen_get_usable_rect(). Returns Vector2i.ZERO if screen is invalid.

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

---

Rect2i screen_get_usable_rect(screen: int = -1) const 

Returns the portion of the screen that is not obstructed by a status bar in pixels. See also screen_get_size().

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: This method is implemented on Linux/X11, macOS, and Windows. On other platforms, this method always returns Rect2i(screen_get_position(screen), screen_get_size(screen)).

---

bool screen_is_kept_on() const 

Returns true if the screen should never be turned off by the operating system's power-saving measures. See also screen_set_keep_on().

---

void screen_set_keep_on(enable: bool) 

Sets whether the screen should never be turned off by the operating system's power-saving measures. See also screen_is_kept_on().

---

void screen_set_orientation(orientation: ScreenOrientation, screen: int = -1) 

Sets the screen's orientation. See also screen_get_orientation().

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: This method is implemented on Android and iOS.

Note: On iOS, this method has no effect if ProjectSettings.display/window/handheld/orientation is not set to SCREEN_SENSOR.

---

void set_hardware_keyboard_connection_change_callback(callable: Callable) 

Sets the callback that should be called when a hardware keyboard is connected or disconnected. callable should accept a single bool argument indicating whether the keyboard has been connected (true) or disconnected (false).

Note: This method is only implemented on Android.

---

void set_icon(image: Image) 

Sets the application icon and icons of all windows with an Image. To use icons in the operating system's native format, use set_native_icon() instead.

Note: Requires support for FEATURE_ICON.

---

void set_native_icon(filename: String) 

Sets the window icon (usually displayed in the top-left corner) in the operating system's native format. The file at filename must be in .ico format on Windows or .icns on macOS. By using specially crafted .ico or .icns icons, set_native_icon() allows specifying different icons depending on the size the icon is displayed at. This size is determined by the operating system and user preferences (including the display scale factor). To use icons in other formats, use set_icon() instead.

Note: Requires support for FEATURE_NATIVE_ICON.

---

void set_system_theme_change_callback(callable: Callable) 

Sets the callback that should be called when the system's theme settings are changed. callable should accept zero arguments.

Note: This method is implemented on Android, iOS, macOS, Windows, and Linux (X11/Wayland).

---

void show_emoji_and_symbol_picker() const 

Opens system emoji and symbol picker.

Note: This method is implemented on macOS and Windows.

---

Rect2 status_indicator_get_rect(id: int) const 

Returns the rectangle for the given status indicator id in screen coordinates. If the status indicator is not visible, returns an empty Rect2.

Note: This method is implemented on macOS and Windows.

---

void status_indicator_set_callback(id: int, callback: Callable) 

Sets the application status indicator activation callback. callback should take two arguments: int mouse button index (one of MouseButton values) and Vector2i click position in screen coordinates.

Note: This method is implemented on macOS and Windows.

---

void status_indicator_set_icon(id: int, icon: Texture2D) 

Sets the application status indicator icon.

Note: This method is implemented on macOS and Windows.

---

void status_indicator_set_menu(id: int, menu_rid: RID) 

Sets the application status indicator native popup menu.

Note: On macOS, the menu is activated by any mouse button. Its activation callback is not triggered.

Note: On Windows, the menu is activated by the right mouse button, selecting the status icon and pressing Shift + F10, or the applications key. The menu's activation callback for the other mouse buttons is still triggered.

Note: Native popup is only supported if NativeMenu supports the NativeMenu.FEATURE_POPUP_MENU feature.

---

void status_indicator_set_tooltip(id: int, tooltip: String) 

Sets the application status indicator tooltip.

Note: This method is implemented on macOS and Windows.

---

String tablet_get_current_driver() const 

Returns current active tablet driver name.

Note: This method is implemented only on Windows.

---

int tablet_get_driver_count() const 

Returns the total number of available tablet drivers.

Note: This method is implemented only on Windows.

---

String tablet_get_driver_name(idx: int) const 

Returns the tablet driver name for the given index.

Note: This method is implemented only on Windows.

---

void tablet_set_current_driver(name: String) 

Set active tablet driver name.

Supported drivers:

- winink: Windows Ink API, default.
- wintab: Wacom Wintab API (compatible device driver required).
- dummy: Dummy driver, tablet input is disabled.

Note: This method is implemented only on Windows.

---

Array[Dictionary] tts_get_voices() const 

Returns an Array of voice information dictionaries.

Each Dictionary contains two String entries:

- name is voice name.
- id is voice identifier.
- language is language code in lang_Variant format. The lang part is a 2 or 3-letter code based on the ISO-639 standard, in lowercase. The Variant part is an engine-dependent string describing country, region or/and dialect.

Note that Godot depends on system libraries for text-to-speech functionality. These libraries are installed by default on Windows and macOS, but not on all Linux distributions. If they are not present, this method will return an empty list. This applies to both Godot users on Linux, as well as end-users on Linux running Godot games that use text-to-speech.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

PackedStringArray tts_get_voices_for_language(language: String) const 

Returns a PackedStringArray of voice identifiers for the language.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

bool tts_is_paused() const 

Returns true if the synthesizer is in a paused state.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

bool tts_is_speaking() const 

Returns true if the synthesizer is generating speech, or have utterance waiting in the queue.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

void tts_pause() 

Puts the synthesizer into a paused state.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

void tts_resume() 

Resumes the synthesizer if it was paused.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

void tts_set_utterance_callback(event: TTSUtteranceEvent, callable: Callable) 

Adds a callback, which is called when the utterance has started, finished, canceled or reached a text boundary.

- TTS_UTTERANCE_STARTED, TTS_UTTERANCE_ENDED, and TTS_UTTERANCE_CANCELED callable's method should take one int parameter, the utterance ID.
- TTS_UTTERANCE_BOUNDARY callable's method should take two int parameters, the index of the character and the utterance ID.

Note: The granularity of the boundary callbacks is engine dependent.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

void tts_speak(text: String, voice: String, volume: int = 50, pitch: float = 1.0, rate: float = 1.0, utterance_id: int = 0, interrupt: bool = false) 

Adds an utterance to the queue. If interrupt is true, the queue is cleared first.

- voice identifier is one of the "id" values returned by tts_get_voices() or one of the values returned by tts_get_voices_for_language().
- volume ranges from 0 (lowest) to 100 (highest).
- pitch ranges from 0.0 (lowest) to 2.0 (highest), 1.0 is default pitch for the current voice.
- rate ranges from 0.1 (lowest) to 10.0 (highest), 1.0 is a normal speaking rate. Other values act as a percentage relative.
- utterance_id is passed as a parameter to the callback functions.

Note: On Windows and Linux (X11/Wayland), utterance text can use SSML markup. SSML support is engine and voice dependent. If the engine does not support SSML, you should strip out all XML markup before calling tts_speak().

Note: The granularity of pitch, rate, and volume is engine and voice dependent. Values may be truncated.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

void tts_stop() 

Stops synthesis in progress and removes all utterances from the queue.

Note: This method is implemented on Android, iOS, Web, Linux (X11/Wayland), macOS, and Windows.

---

void unregister_additional_output(object: Object) 

Unregisters an Object representing an additional output, that was registered via register_additional_output().

---

int virtual_keyboard_get_height() const 

Returns the on-screen keyboard's height in pixels. Returns 0 if there is no keyboard or if it is currently hidden.

Note: On Android 7 and 8, the keyboard height may return 0 the first time the keyboard is opened in non-immersive mode. This behavior does not occur in immersive mode.

---

void virtual_keyboard_hide() 

Hides the virtual keyboard if it is shown, does nothing otherwise.

---

void virtual_keyboard_show(existing_text: String, position: Rect2 = Rect2(0, 0, 0, 0), type: VirtualKeyboardType = 0, max_length: int = -1, cursor_start: int = -1, cursor_end: int = -1) 

Shows the virtual keyboard if the platform has one.

existing_text parameter is useful for implementing your own LineEdit or TextEdit, as it tells the virtual keyboard what text has already been typed (the virtual keyboard uses it for auto-correct and predictions).

position parameter is the screen space Rect2 of the edited text.

type parameter allows configuring which type of virtual keyboard to show.

max_length limits the number of characters that can be entered if different from -1.

cursor_start can optionally define the current text cursor position if cursor_end is not set.

cursor_start and cursor_end can optionally define the current text selection.

Note: This method is implemented on Android, iOS and Web.

---

void warp_mouse(position: Vector2i) 

Sets the mouse cursor position to the given position relative to an origin at the upper left corner of the currently focused game Window Manager window.

Note: warp_mouse() is only supported on Windows, macOS, and Linux (X11/Wayland). It has no effect on Android, iOS, and Web.

---

bool window_can_draw(window_id: int = 0) const 

Returns true if anything can be drawn in the window specified by window_id, false otherwise. Using the --disable-render-loop command line argument or a headless build will return false.

---

int window_get_active_popup() const 

Returns ID of the active popup window, or INVALID_WINDOW_ID if there is none.

---

int window_get_attached_instance_id(window_id: int = 0) const 

Returns the Object.get_instance_id() of the Window the window_id is attached to.

---

int window_get_current_screen(window_id: int = 0) const 

Returns the screen the window specified by window_id is currently positioned on. If the screen overlaps multiple displays, the screen where the window's center is located is returned. See also window_set_current_screen(). Returns INVALID_SCREEN if window_id is invalid.

Note: This method is implemented on Linux/X11, macOS, and Windows. On other platforms, this method always returns 0.

---

bool window_get_flag(flag: WindowFlags, window_id: int = 0) const 

Returns the current value of the given window's flag.

---

float window_get_hdr_output_current_max_luminance(window_id: int = 0) const 

Experimental: This method may be changed or removed in future versions.

When window_is_hdr_output_enabled() returns true, this returns the current maximum luminance in nits (cd/m²) for HDR output by the window specified by window_id. If the maximum luminance is being automatically adjusted based on the screen's capabilities, this method will return that value. Otherwise, it will return the value set by window_set_hdr_output_max_luminance(). This maximum luminance value is used when calculating window_get_output_max_linear_value().

Note: This maximum luminance may not match the physical behavior of the screen, but will always be proportionally correct relative to window_get_hdr_output_current_reference_luminance().

---

float window_get_hdr_output_current_reference_luminance(window_id: int = 0) const 

When window_is_hdr_output_enabled() returns true, this returns the current reference white luminance in nits (cd/m²) for HDR output by the window specified by window_id. If the reference luminance is being automatically adjusted to match the operating system brightness, this will return that value. Otherwise, it will return the value set by window_set_hdr_output_reference_luminance(). This reference luminance value is used when calculating window_get_output_max_linear_value().

Note: This reference white luminance may not match the physical behavior of the screen, but will always be proportionally correct relative to window_get_hdr_output_current_max_luminance().

---

float window_get_hdr_output_max_luminance(window_id: int = 0) const 

Experimental: This method may be changed or removed in future versions.

Returns the maximum luminance in nits (cd/m²) set for HDR output by the window specified by window_id. Negative values indicate that the value is being automatically adjusted based on the screen's capabilities. See also window_get_hdr_output_current_max_luminance().

---

float window_get_hdr_output_reference_luminance(window_id: int = 0) const 

Returns the reference white luminance in nits (cd/m²) set for HDR output by the window specified by window_id. Negative values indicate that the value is being automatically adjusted to match the operating system brightness. See also window_get_hdr_output_current_reference_luminance().

---

Vector2i window_get_max_size(window_id: int = 0) const 

Returns the window's maximum size (in pixels). See also window_set_max_size().

---

Vector2i window_get_min_size(window_id: int = 0) const 

Returns the window's minimum size (in pixels). See also window_set_min_size().

---

WindowMode window_get_mode(window_id: int = 0) const 

Returns the mode of the given window.

---

int window_get_native_handle(handle_type: HandleType, window_id: int = 0) const 

Returns internal structure pointers for use in plugins.

Note: This method is implemented on Android, Linux (X11/Wayland), macOS, and Windows.

---

float window_get_output_max_linear_value(window_id: int = 0) const 

Returns the maximum value for linear color components that can be displayed for the window specified by window_id, regardless of SDR or HDR output. Returns 1.0 if HDR is not enabled or not supported. When HDR output is enabled, this is calculated based on window_get_hdr_output_current_reference_luminance() and window_get_hdr_output_current_max_luminance(). The Window.output_max_linear_value_changed signal will be emitted whenever this value changes. This value is used by tonemapping and other Environment effects to ensure that bright colors are presented in the range that can be displayed by this window. Corresponds to Window.get_output_max_linear_value().

---

Rect2i window_get_popup_safe_rect(window: int) const 

Returns the bounding box of control, or menu item that was used to open the popup window, in the screen coordinate system.

---

Vector2i window_get_position(window_id: int = 0) const 

Returns the position of the client area of the given window on the screen.

---

Vector2i window_get_position_with_decorations(window_id: int = 0) const 

Returns the position of the given window on the screen including the borders drawn by the operating system. See also window_get_position().

---

Vector3i window_get_safe_title_margins(window_id: int = 0) const 

Returns left margins (x), right margins (y) and height (z) of the title that are safe to use (contains no buttons or other elements) when WINDOW_FLAG_EXTEND_TO_TITLE flag is set.

---

Vector2i window_get_size(window_id: int = 0) const 

Returns the size of the window specified by window_id (in pixels), excluding the borders drawn by the operating system. This is also called the "client area". See also window_get_size_with_decorations(), window_set_size() and window_get_position().

---

Vector2i window_get_size_with_decorations(window_id: int = 0) const 

Returns the size of the window specified by window_id (in pixels), including the borders drawn by the operating system. See also window_get_size().

---

Vector2i window_get_title_size(title: String, window_id: int = 0) const 

Returns the estimated window title bar size (including text and window buttons) for the window specified by window_id (in pixels). This method does not change the window title.

Note: This method is implemented on macOS and Windows.

---

VSyncMode window_get_vsync_mode(window_id: int = 0) const 

Returns the V-Sync mode of the given window.

---

bool window_is_focused(window_id: int = 0) const 

Returns true if the window specified by window_id is focused.

---

bool window_is_hdr_output_enabled(window_id: int = 0) const 

Returns true if HDR output is currently enabled for the window specified by window_id. The returned value may change dynamically based on system settings, screen capabilities, and which screen the window is currently on.

---

bool window_is_hdr_output_requested(window_id: int = 0) const 

Returns true if HDR output is requested for the window specified by window_id. Corresponds to Window.hdr_output_requested.

---

bool window_is_hdr_output_supported(window_id: int = 0) const 

Returns true if the window specified by window_id supports HDR output. This depends on the platform, screen capabilities, system settings, and the screen the window is currently on.

---

bool window_is_maximize_allowed(window_id: int = 0) const 

Returns true if the given window can be maximized (the maximize button is enabled).

---

bool window_maximize_on_title_dbl_click() const 

Returns true if double-clicking on a window's title should maximize it.

Note: This method is implemented only on macOS.

---

bool window_minimize_on_title_dbl_click() const 

Returns true if double-clicking on a window's title should minimize it.

Note: This method is implemented only on macOS.

---

void window_move_to_foreground(window_id: int = 0) 

Moves the window specified by window_id to the foreground, so that it is visible over other windows.

---

void window_request_attention(window_id: int = 0) 

Makes the window specified by window_id request attention, which is materialized by the window title and taskbar entry blinking until the window is focused. This usually has no visible effect if the window is currently focused. The exact behavior varies depending on the operating system.

---

void window_request_hdr_output(enable: bool, window_id: int = 0) 

If enable is true, HDR output is requested for the window specified by window_id. The window will automatically switch between HDR and SDR if it is moved between screens, screen capabilities change, or system settings are modified. This will internally force Viewport.use_hdr_2d to be enabled on the main Viewport. All other SubViewport of the Window must have their Viewport.use_hdr_2d property enabled to produce HDR output. Corresponds to Window.hdr_output_requested.

---

void window_set_color(color: Color) 

Sets the background color of the root window.

Note: This method is implemented only on Android.

---

void window_set_current_screen(screen: int, window_id: int = 0) 

Moves the window specified by window_id to the specified screen. See also window_get_current_screen().

Note: One of the following constants can be used as screen: SCREEN_OF_MAIN_WINDOW, SCREEN_PRIMARY, SCREEN_WITH_MOUSE_FOCUS, or SCREEN_WITH_KEYBOARD_FOCUS.

Note: This method is implemented on Linux/X11, macOS, and Windows.

---

void window_set_drop_files_callback(callback: Callable, window_id: int = 0) 

Sets the callback that should be called when files are dropped from the operating system's file manager to the window specified by window_id. callback should take one PackedStringArray argument, which is the list of dropped files.

Warning: Advanced users only! Adding such a callback to a Window node will override its default implementation, which can introduce bugs.

Note: This method is implemented on Windows, macOS, Linux (X11/Wayland), and Web.

---

void window_set_exclusive(window_id: int, exclusive: bool) 

If set to true, this window will always stay on top of its parent window, parent window will ignore input while this window is opened.

Note: On macOS, exclusive windows are confined to the same space (virtual desktop or screen) as the parent window.

Note: This method is implemented on macOS and Windows.

---

void window_set_flag(flag: WindowFlags, enabled: bool, window_id: int = 0) 

Enables or disables the given window's given flag.

---

void window_set_hdr_output_max_luminance(max_luminance: float, window_id: int = 0) 

Experimental: This method may be changed or removed in future versions.

Sets the maximum luminance in nits (cd/m²) for HDR output by the window specified by window_id. If max_luminance is negative, the window uses the screen's maximum luminance that is reported by the operating system. By default, this luminance is set to -1.0 for every window. Typically this property should be left at this default value, but may optionally be exposed through in-game settings to allow the player to correct an inaccurate maximum luminance reported by the operating system. See also window_get_hdr_output_current_max_luminance() and window_get_hdr_output_max_luminance().

Note: This method is only implemented on macOS and Windows. Other platforms will always use the screen's maximum luminance that is reported by the operating system.

---

void window_set_hdr_output_reference_luminance(reference_luminance: float, window_id: int = 0) 

Sets the reference white luminance in nits (cd/m²) for HDR output by the window specified by window_id. If reference_luminance is negative, the window automatically adjusts to the brightness set by the operating system. By default, this luminance is set to -1.0 for every window. Typically this property should be left at this default value, but may optionally be exposed as an "HDR Brightness" in-game setting to allow the player to adjust the brightness of their game, independently of their device settings. See also window_get_hdr_output_current_reference_luminance() and window_get_hdr_output_reference_luminance().

Note: This method is only implemented on Windows. Other platforms will always use the reference luminance that is reported by the operating system.

---

void window_set_icon(icon: Image, window_id: int = 0) 

Sets the window icon (usually displayed in the top-left corner) for the window specified by window_id.

Note: This method is implemented on Linux and Windows.

---

void window_set_ime_active(active: bool, window_id: int = 0) 

Sets whether Input Method Editor [https://en.wikipedia.org/wiki/Input_method] should be enabled for the window specified by window_id. See also window_set_ime_position().

---

void window_set_ime_position(position: Vector2i, window_id: int = 0) 

Sets the position of the Input Method Editor [https://en.wikipedia.org/wiki/Input_method] popup for the specified window_id. Only effective if window_set_ime_active() was set to true for the specified window_id.

---

void window_set_input_event_callback(callback: Callable, window_id: int = 0) 

Sets the callback that should be called when any InputEvent is sent to the window specified by window_id.

Warning: Advanced users only! Adding such a callback to a Window node will override its default implementation, which can introduce bugs.

---

void window_set_input_text_callback(callback: Callable, window_id: int = 0) 

Sets the callback that should be called when text is entered using the virtual keyboard to the window specified by window_id.

Warning: Advanced users only! Adding such a callback to a Window node will override its default implementation, which can introduce bugs.

---

void window_set_max_size(max_size: Vector2i, window_id: int = 0) 

Sets the maximum size of the window specified by window_id in pixels. Normally, the user will not be able to drag the window to make it larger than the specified size. See also window_get_max_size().

Note: It's recommended to change this value using Window.max_size instead.

Note: Using third-party tools, it is possible for users to disable window geometry restrictions and therefore bypass this limit.

---

void window_set_min_size(min_size: Vector2i, window_id: int = 0) 

Sets the minimum size for the given window to min_size in pixels. Normally, the user will not be able to drag the window to make it smaller than the specified size. See also window_get_min_size().

Note: It's recommended to change this value using Window.min_size instead.

Note: By default, the main window has a minimum size of Vector2i(64, 64). This prevents issues that can arise when the window is resized to a near-zero size.

Note: Using third-party tools, it is possible for users to disable window geometry restrictions and therefore bypass this limit.

---

void window_set_mode(mode: WindowMode, window_id: int = 0) 

Sets window mode for the given window to mode.

Note: On Android, setting it to WINDOW_MODE_FULLSCREEN or WINDOW_MODE_EXCLUSIVE_FULLSCREEN will enable immersive mode.

Note: Setting the window to full screen forcibly sets the borderless flag to true, so make sure to set it back to false when not wanted.

---

void window_set_mouse_passthrough(region: PackedVector2Array, window_id: int = 0) 

Sets a polygonal region of the window which accepts mouse events. Mouse events outside the region will be passed through.

Passing an empty array will disable passthrough support (all mouse events will be intercepted by the window, which is the default behavior).

```
# Set region, using Path2D node.
DisplayServer.window_set_mouse_passthrough($Path2D.curve.get_baked_points())
# Set region, using Polygon2D node.
DisplayServer.window_set_mouse_passthrough($Polygon2D.polygon)
# Reset region to default.
DisplayServer.window_set_mouse_passthrough([])
```

```
// Set region, using Path2D node.
DisplayServer.WindowSetMousePassthrough(GetNode("Path2D").Curve.GetBakedPoints());
// Set region, using Polygon2D node.
DisplayServer.WindowSetMousePassthrough(GetNode("Polygon2D").Polygon);
// Reset region to default.
DisplayServer.WindowSetMousePassthrough([]);
```

Note: On Windows, the portion of a window that lies outside the region is not drawn, while on Linux (X11) and macOS it is.

Note: This method is implemented on Linux (X11), macOS and Windows.

---

void window_set_popup_safe_rect(window: int, rect: Rect2i) 

Sets the bounding box of control, or menu item that was used to open the popup window, in the screen coordinate system. Clicking this area will not auto-close this popup.

---

void window_set_position(position: Vector2i, window_id: int = 0) 

Sets the position of the given window to position. On multi-monitor setups, the screen position is relative to the virtual desktop area. On multi-monitor setups with different screen resolutions or orientations, the origin may be located outside any display like this:

```
* (0, 0)        +-------+
                |       |
+-------------+ |       |
|             | |       |
|             | |       |
+-------------+ +-------+
```

See also window_get_position() and window_set_size().

Note: It's recommended to change this value using Window.position instead.

Note: On Linux (Wayland): this method is a no-op.

---

void window_set_rect_changed_callback(callback: Callable, window_id: int = 0) 

Sets the callback that will be called when the window specified by window_id is moved or resized.

Warning: Advanced users only! Adding such a callback to a Window node will override its default implementation, which can introduce bugs.

---

void window_set_size(size: Vector2i, window_id: int = 0) 

Sets the size of the given window to size (in pixels). See also window_get_size() and window_get_position().

Note: It's recommended to change this value using Window.size instead.

---

void window_set_taskbar_progress_state(state: ProgressState, window_id: int = 0) 

Sets the type and state of the progress bar on the taskbar/dock icon of the window specified by window_id. See ProgressState for possible values and how each mode behaves.

Note: This method is implemented only on Windows and macOS.

Note: On macOS, the progress bar is displayed only for the main window.

---

void window_set_taskbar_progress_value(value: float, window_id: int = 0) 

Creates a progress bar on the taskbar/dock icon of the window specified by window_id if it does not exist, sets the progress of the icon.

value acts as a relative percentage value, ranges from 0.0 (lowest) to 1.0 (highest).

Note: This method is implemented only on Windows and macOS.

Note: On macOS, the progress bar is displayed only for the main window.

---

void window_set_title(title: String, window_id: int = 0) 

Sets the title of the given window to title.

Note: It's recommended to change this value using Window.title instead.

Note: Avoid changing the window title every frame, as this can cause performance issues on certain window managers. Try to change the window title only a few times per second at most.

---

void window_set_transient(window_id: int, parent_window_id: int) 

Sets window transient parent. Transient window will be destroyed with its transient parent and will return focus to their parent when closed. The transient window is displayed on top of a non-exclusive full-screen parent window. Transient windows can't enter full-screen mode.

Note: It's recommended to change this value using Window.transient instead.

Note: The behavior might be different depending on the platform.

---

void window_set_vsync_mode(vsync_mode: VSyncMode, window_id: int = 0) 

Sets the V-Sync mode of the given window. See also ProjectSettings.display/window/vsync/vsync_mode.

Depending on the platform and used renderer, the engine will fall back to VSYNC_ENABLED if the desired mode is not supported.

Note: V-Sync modes other than VSYNC_ENABLED are only supported in the Forward+ and Mobile rendering methods, not Compatibility.

---

void window_set_window_buttons_offset(offset: Vector2i, window_id: int = 0) 

When WINDOW_FLAG_EXTEND_TO_TITLE flag is set, set offset to the center of the first titlebar button.

Note: This flag is implemented only on macOS.

---

void window_set_window_event_callback(callback: Callable, window_id: int = 0) 

Sets the callback that will be called when an event occurs in the window specified by window_id.

Warning: Advanced users only! Adding such a callback to a Window node will override its default implementation, which can introduce bugs.

---

void window_start_drag(window_id: int = 0) 

Starts an interactive drag operation on the window with the given window_id, using the current mouse position. Call this method when handling a mouse button being pressed to simulate a pressed event on the window's title bar. Using this method allows the window to participate in space switching, tiling, and other system features.

Note: This method is implemented on Linux (X11/Wayland), macOS, and Windows.

---

void window_start_resize(edge: WindowResizeEdge, window_id: int = 0) 

Starts an interactive resize operation on the window with the given window_id, using the current mouse position. Call this method when handling a mouse button being pressed to simulate a pressed event on the window's edge.

Note: This method is implemented on Linux (X11/Wayland), macOS, and Windows.
# DTLSServer

Inherits: RefCounted < Object

Helper class to implement a DTLS server.

## Description

This class is used to store the state of a DTLS server. Upon setup() it converts connected PacketPeerUDP to PacketPeerDTLS accepting them via take_connection() as DTLS clients. Under the hood, this class is used to store the DTLS state and cookies of the server. The reason of why the state and cookies are needed is outside of the scope of this documentation.

Below a small example of how to use it:

```
# server_node.gd
extends Node
var dtls = DTLSServer.new()
var server = UDPServer.new()
var peers = []
func _ready():
    server.listen(4242)
    var key = load("key.key") # Your private key.
    var cert = load("cert.crt") # Your X509 certificate.
    dtls.setup(TlsOptions.server(key, cert))
func _process(delta):
    while server.is_connection_available():
        var peer = server.take_connection()
        var dtls_peer = dtls.take_connection(peer)
        if dtls_peer.get_status() != PacketPeerDTLS.STATUS_HANDSHAKING:
            continue # It is normal that 50% of the connections fails due to cookie exchange.
        print("Peer connected!")
        peers.append(dtls_peer)
    for p in peers:
        p.poll() # Must poll to update the state.
        if p.get_status() == PacketPeerDTLS.STATUS_CONNECTED:
            while p.get_available_packet_count() > 0:
                print("Received message from client: %s" % p.get_packet().get_string_from_utf8())
                p.put_packet("Hello DTLS client".to_utf8_buffer())
```

```
// ServerNode.cs
using Godot;
public partial class ServerNode : Node
{
    private DtlsServer _dtls = new DtlsServer();
    private UdpServer _server = new UdpServer();
    private Godot.Collections.Array _peers = [];
    public override void _Ready()
    {
        _server.Listen(4242);
        var key = GD.Load("key.key"); // Your private key.
        var cert = GD.Load("cert.crt"); // Your X509 certificate.
        _dtls.Setup(TlsOptions.Server(key, cert));
    }
    public override void _Process(double delta)
    {
        while (_server.IsConnectionAvailable())
        {
            PacketPeerUdp peer = _server.TakeConnection();
            PacketPeerDtls dtlsPeer = _dtls.TakeConnection(peer);
            if (dtlsPeer.GetStatus() != PacketPeerDtls.Status.Handshaking)
            {
                continue; // It is normal that 50% of the connections fails due to cookie exchange.
            }
            GD.Print("Peer connected!");
            _peers.Add(dtlsPeer);
        }
        foreach (var p in _peers)
        {
            p.Poll(); // Must poll to update the state.
            if (p.GetStatus() == PacketPeerDtls.Status.Connected)
            {
                while (p.GetAvailablePacketCount() > 0)
                {
                    GD.Print($"Received Message From Client: {p.GetPacket().GetStringFromUtf8()}");
                    p.PutPacket("Hello DTLS Client".ToUtf8Buffer());
                }
            }
        }
    }
}
```

```
# client_node.gd
extends Node
var dtls = PacketPeerDTLS.new()
var udp = PacketPeerUDP.new()
var connected = false
func _ready():
    udp.connect_to_host("127.0.0.1", 4242)
    dtls.connect_to_peer(udp, false) # Use true in production for certificate validation!
func _process(delta):
    dtls.poll()
    if dtls.get_status() == PacketPeerDTLS.STATUS_CONNECTED:
        if !connected:
            # Try to contact server
            dtls.put_packet("The answer is... 42!".to_utf8_buffer())
        while dtls.get_available_packet_count() > 0:
            print("Connected: %s" % dtls.get_packet().get_string_from_utf8())
            connected = true
```

```
// ClientNode.cs
using Godot;
using System.Text;
public partial class ClientNode : Node
{
    private PacketPeerDtls _dtls = new PacketPeerDtls();
    private PacketPeerUdp _udp = new PacketPeerUdp();
    private bool _connected = false;
    public override void _Ready()
    {
        _udp.ConnectToHost("127.0.0.1", 4242);
        _dtls.ConnectToPeer(_udp, validateCerts: false); // Use true in production for certificate validation!
    }
    public override void _Process(double delta)
    {
        _dtls.Poll();
        if (_dtls.GetStatus() == PacketPeerDtls.Status.Connected)
        {
            if (!_connected)
            {
                // Try to contact server
                _dtls.PutPacket("The Answer Is..42!".ToUtf8Buffer());
            }
            while (_dtls.GetAvailablePacketCount() > 0)
            {
                GD.Print($"Connected: {_dtls.GetPacket().GetStringFromUtf8()}");
                _connected = true;
            }
        }
    }
}
```

## Methods

Error | setup(server_options: TLSOptions)
PacketPeerDTLS | take_connection(udp_peer: PacketPeerUDP)

---

## Method Descriptions

Error setup(server_options: TLSOptions) 

Setup the DTLS server to use the given server_options. See TLSOptions.server().

---

PacketPeerDTLS take_connection(udp_peer: PacketPeerUDP) 

Try to initiate the DTLS handshake with the given udp_peer which must be already connected (see PacketPeerUDP.connect_to_host()).

Note: You must check that the state of the return PacketPeerUDP is PacketPeerDTLS.STATUS_HANDSHAKING, as it is normal that 50% of the new connections will be invalid due to cookie exchange.
# EditorContextMenuPlugin

Inherits: RefCounted < Object

Plugin for adding custom context menus in the editor.

## Description

EditorContextMenuPlugin allows for the addition of custom options in the editor's context menu.

Currently, context menus are supported for three commonly used areas: the file system, scene tree, and editor script list panel.

## Methods

void | _popup_menu(paths: PackedStringArray) virtual
void | add_context_menu_item(name: String, callback: Callable, icon: Texture2D = null)
void | add_context_menu_item_from_shortcut(name: String, shortcut: Shortcut, icon: Texture2D = null)
void | add_context_submenu_item(name: String, menu: PopupMenu, icon: Texture2D = null)
void | add_menu_shortcut(shortcut: Shortcut, callback: Callable)

---

## Enumerations

enum ContextMenuSlot
ContextMenuSlot CONTEXT_SLOT_SCENE_TREE = 0

Context menu of Scene dock. _popup_menu() will be called with a list of paths to currently selected nodes, while option callback will receive the list of currently selected nodes.

ContextMenuSlot CONTEXT_SLOT_FILESYSTEM = 1

Context menu of FileSystem dock. _popup_menu() and option callback will be called with list of paths of the currently selected files.

ContextMenuSlot CONTEXT_SLOT_SCRIPT_EDITOR = 2

Context menu of Script editor's script tabs. _popup_menu() will be called with the path to the currently edited script, while option callback will receive reference to that script.

ContextMenuSlot CONTEXT_SLOT_FILESYSTEM_CREATE = 3

The "Create..." submenu of FileSystem dock's context menu, or the "New" section of the main context menu when empty space is clicked. _popup_menu() and option callback will be called with the path of the currently selected folder. When clicking the empty space, the list of paths for popup method will be empty.

```gdscript
func _popup_menu(paths):
    if paths.is_empty():
        add_context_menu_item("New Image File...", create_image)
    else:
        add_context_menu_item("Image File...", create_image)
```

ContextMenuSlot CONTEXT_SLOT_SCRIPT_EDITOR_CODE = 4

Context menu of Script editor's code editor. _popup_menu() will be called with the path to the CodeEdit node. You can fetch it using this code:

```gdscript
func _popup_menu(paths):
    var code_edit = Engine.get_main_loop().root.get_node(paths[0]);
```

The option callback will receive reference to that node. You can use CodeEdit methods to perform symbol lookups etc.

ContextMenuSlot CONTEXT_SLOT_SCENE_TABS = 5

Context menu of scene tabs. _popup_menu() will be called with the path of the clicked scene, or empty PackedStringArray if the menu was opened on empty space. The option callback will receive the path of the clicked scene, or empty String if none was clicked.

ContextMenuSlot CONTEXT_SLOT_2D_EDITOR = 6

Context menu of 2D editor's basic right-click menu. _popup_menu() will be called with paths to all CanvasItem nodes under the cursor. You can fetch them using this code:

```gdscript
func _popup_menu(paths):
    var canvas_item = Engine.get_main_loop().root.get_node(paths[0]); # Replace 0 with the desired index.
```

The paths array is empty if there weren't any nodes under cursor. The option callback will receive a typed array of CanvasItem nodes.

ContextMenuSlot CONTEXT_SLOT_INSPECTOR_PROPERTY = 7

Context menu of the inspectors right-click menu. _popup_menu() will be called with an array of two items: The first will be the object's ID, the second will be the property name. An object can be retrieved from it's ID via @GlobalScope.instance_from_id() after converting it to an int. The option callback will receive the EditorProperty directly.

---

## Method Descriptions

void _popup_menu(paths: PackedStringArray) virtual 

Called when creating a context menu, custom options can be added by using the add_context_menu_item() or add_context_menu_item_from_shortcut() functions. paths contains currently selected paths (depending on menu), which can be used to conditionally add options.

---

void add_context_menu_item(name: String, callback: Callable, icon: Texture2D = null) 

Add custom option to the context menu of the plugin's specified slot. When the option is activated, callback will be called. Callback should take single Array argument; array contents depend on context menu slot.

```gdscript
func _popup_menu(paths):
    add_context_menu_item("File Custom options", handle, ICON)
```

If you want to assign shortcut to the menu item, use add_context_menu_item_from_shortcut() instead.

---

void add_context_menu_item_from_shortcut(name: String, shortcut: Shortcut, icon: Texture2D = null) 

Add custom option to the context menu of the plugin's specified slot. The option will have the shortcut assigned and reuse its callback. The shortcut has to be registered beforehand with add_menu_shortcut().

```gdscript
func _init():
    add_menu_shortcut(SHORTCUT, handle)
func _popup_menu(paths):
    add_context_menu_item_from_shortcut("File Custom options", SHORTCUT, ICON)
```

---

void add_context_submenu_item(name: String, menu: PopupMenu, icon: Texture2D = null) 

Add a submenu to the context menu of the plugin's specified slot. The submenu is not automatically handled, you need to connect to its signals yourself. Also the submenu is freed on every popup, so provide a new PopupMenu every time.

```gdscript
func _popup_menu(paths):
    var popup_menu = PopupMenu.new()
    popup_menu.add_item("Blue")
    popup_menu.add_item("White")
    popup_menu.id_pressed.connect(_on_color_submenu_option)
    add_context_submenu_item("Set Node Color", popup_menu)
```

---

void add_menu_shortcut(shortcut: Shortcut, callback: Callable) 

Registers a shortcut associated with the plugin's context menu. This method should be called once (e.g. in plugin's Object._init()). callback will be called when user presses the specified shortcut while the menu's context is in effect (e.g. FileSystem dock is focused). Callback should take single Array argument; array contents depend on context menu slot.

```gdscript
func _init():
    add_menu_shortcut(SHORTCUT, handle)
```
# EditorDebuggerPlugin

Inherits: RefCounted < Object

A base class to implement debugger plugins.

## Description

EditorDebuggerPlugin provides functions related to the editor side of the debugger.

To interact with the debugger, an instance of this class must be added to the editor via EditorPlugin.add_debugger_plugin().

Once added, the _setup_session() callback will be called for every EditorDebuggerSession available to the plugin, and when new ones are created (the sessions may be inactive during this stage).

You can retrieve the available EditorDebuggerSessions via get_sessions() or get a specific one via get_session().

```
@tool
extends EditorPlugin
class ExampleEditorDebugger extends EditorDebuggerPlugin:
    func _has_capture(capture):
        # Return true if you wish to handle messages with the prefix "my_plugin:".
        return capture == "my_plugin"
    func _capture(message, data, session_id):
        if message == "my_plugin:ping":
            get_session(session_id).send_message("my_plugin:echo", data)
            return true
        return false
    func _setup_session(session_id):
        # Add a new tab in the debugger session UI containing a label.
        var label = Label.new()
        label.name = "Example plugin" # Will be used as the tab title.
        label.text = "Example plugin"
        var session = get_session(session_id)
        # Listens to the session started and stopped signals.
        session.started.connect(func (): print("Session started"))
        session.stopped.connect(func (): print("Session stopped"))
        session.add_session_tab(label)
var debugger = ExampleEditorDebugger.new()
func _enter_tree():
    add_debugger_plugin(debugger)
func _exit_tree():
    remove_debugger_plugin(debugger)
```

To connect on the running game side, use the EngineDebugger singleton:

```
extends Node
func _ready():
    EngineDebugger.register_message_capture("my_plugin", _capture)
    EngineDebugger.send_message("my_plugin:ping", ["test"])
func _capture(message, data):
    # Note that the "my_plugin:" prefix is not used here.
    if message == "echo":
        prints("Echo received:", data)
        return true
    return false
```

Note: While the game is running, @GlobalScope.print() and similar functions called in the editor do not print anything, the Output Log prints only game messages.

## Methods

void | _breakpoint_set_in_tree(script: Script, line: int, enabled: bool) virtual
void | _breakpoints_cleared_in_tree() virtual
bool | _capture(message: String, data: Array, session_id: int) virtual
void | _goto_script_line(script: Script, line: int) virtual
bool | _has_capture(capture: String) virtual const
void | _setup_session(session_id: int) virtual
EditorDebuggerSession | get_session(id: int)
Array | get_sessions()

---

## Method Descriptions

void _breakpoint_set_in_tree(script: Script, line: int, enabled: bool) virtual 

Override this method to be notified when a breakpoint is set in the editor.

---

void _breakpoints_cleared_in_tree() virtual 

Override this method to be notified when all breakpoints are cleared in the editor.

---

bool _capture(message: String, data: Array, session_id: int) virtual 

Override this method to process incoming messages. The session_id is the ID of the EditorDebuggerSession that received the message. Use get_session() to retrieve the session. This method should return true if the message is recognized.

---

void _goto_script_line(script: Script, line: int) virtual 

Override this method to be notified when a breakpoint line has been clicked in the debugger breakpoint panel.

---

bool _has_capture(capture: String) virtual const 

Override this method to enable receiving messages from the debugger. If capture is "my_message" then messages starting with "my_message:" will be passed to the _capture() method.

---

void _setup_session(session_id: int) virtual 

Override this method to be notified whenever a new EditorDebuggerSession is created. Note that the session may be inactive during this stage.

---

EditorDebuggerSession get_session(id: int) 

Returns the EditorDebuggerSession with the given id.

---

Array get_sessions() 

Returns an array of EditorDebuggerSession currently available to this debugger plugin.

Note: Sessions in the array may be inactive, check their state via EditorDebuggerSession.is_active().
# EditorDebuggerSession

Inherits: RefCounted < Object

A class to interact with the editor debugger.

## Description

This class cannot be directly instantiated and must be retrieved via an EditorDebuggerPlugin.

You can add tabs to the session UI via add_session_tab(), send messages via send_message(), and toggle EngineProfilers via toggle_profiler().

## Methods

void | add_session_tab(control: Control)
bool | is_active()
bool | is_breaked()
bool | is_debuggable()
void | remove_session_tab(control: Control)
void | send_message(message: String, data: Array = [])
void | set_breakpoint(path: String, line: int, enabled: bool)
void | toggle_profiler(profiler: String, enable: bool, data: Array = [])

---

## Signals

breaked(can_debug: bool) 

Emitted when the attached remote instance enters a break state. If can_debug is true, the remote instance will enter the debug loop.

---

continued() 

Emitted when the attached remote instance exits a break state.

---

started() 

Emitted when a remote instance is attached to this session (i.e. the session becomes active).

---

stopped() 

Emitted when a remote instance is detached from this session (i.e. the session becomes inactive).

---

## Method Descriptions

void add_session_tab(control: Control) 

Adds the given control to the debug session UI in the debugger bottom panel. The control's node name will be used as the tab title.

---

bool is_active() 

Returns true if the debug session is currently attached to a remote instance.

---

bool is_breaked() 

Returns true if the attached remote instance is currently in the debug loop.

---

bool is_debuggable() 

Returns true if the attached remote instance can be debugged.

---

void remove_session_tab(control: Control) 

Removes the given control from the debug session UI in the debugger bottom panel.

---

void send_message(message: String, data: Array = []) 

Sends the given message to the attached remote instance, optionally passing additionally data. See EngineDebugger for how to retrieve those messages.

---

void set_breakpoint(path: String, line: int, enabled: bool) 

Enables or disables a specific breakpoint based on enabled, updating the Editor Breakpoint Panel accordingly.

---

void toggle_profiler(profiler: String, enable: bool, data: Array = []) 

Toggle the given profiler on the attached remote instance, optionally passing additionally data. See EngineProfiler for more details.
# EditorExportPlatform

Inherits: RefCounted < Object

Inherited By: EditorExportPlatformAndroid, EditorExportPlatformAppleEmbedded, EditorExportPlatformExtension, EditorExportPlatformMacOS, EditorExportPlatformPC, EditorExportPlatformWeb

Identifies a supported export platform, and internally provides the functionality of exporting to that platform.

## Description

Base resource that provides the functionality of exporting a release build of a project to a platform, from the editor. Stores platform-specific metadata such as the name and supported features of the platform, and performs the exporting of projects, PCK files, and ZIP files. Uses an export template for the platform provided at the time of project exporting.

Used in scripting by EditorExportPlugin to configure platform-specific customization of scenes and resources. See EditorExportPlugin._begin_customize_scenes() and EditorExportPlugin._begin_customize_resources() for more details.

## Methods

void | add_message(type: ExportMessageType, category: String, message: String)
void | clear_messages()
EditorExportPreset | create_preset()
Error | export_pack(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags] = 0)
Error | export_pack_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray = PackedStringArray(), flags: BitField[DebugFlags] = 0)
Error | export_project(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags] = 0, notify: bool = true)
Error | export_project_files(preset: EditorExportPreset, debug: bool, save_cb: Callable, shared_cb: Callable = Callable())
Error | export_zip(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags] = 0)
Error | export_zip_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray = PackedStringArray(), flags: BitField[DebugFlags] = 0)
Dictionary | find_export_template(template_file_name: String) const
PackedStringArray | gen_export_flags(flags: BitField[DebugFlags])
Array | get_current_presets() const
PackedStringArray | get_forced_export_files(preset: EditorExportPreset = null) static
Dictionary | get_internal_export_files(preset: EditorExportPreset, debug: bool)
String | get_message_category(index: int) const
int | get_message_count() const
String | get_message_text(index: int) const
ExportMessageType | get_message_type(index: int) const
String | get_os_name() const
ExportMessageType | get_worst_message_type() const
Dictionary | save_pack(preset: EditorExportPreset, debug: bool, path: String, embed: bool = false)
Dictionary | save_pack_patch(preset: EditorExportPreset, debug: bool, path: String)
Dictionary | save_zip(preset: EditorExportPreset, debug: bool, path: String)
Dictionary | save_zip_patch(preset: EditorExportPreset, debug: bool, path: String)
Error | ssh_push_to_remote(host: String, port: String, scp_args: PackedStringArray, src_file: String, dst_file: String) const
Error | ssh_run_on_remote(host: String, port: String, ssh_arg: PackedStringArray, cmd_args: String, output: Array = [], port_fwd: int = -1) const
int | ssh_run_on_remote_no_wait(host: String, port: String, ssh_args: PackedStringArray, cmd_args: String, port_fwd: int = -1) const

---

## Enumerations

enum ExportMessageType
ExportMessageType EXPORT_MESSAGE_NONE = 0

Invalid message type used as the default value when no type is specified.

ExportMessageType EXPORT_MESSAGE_INFO = 1

Message type for informational messages that have no effect on the export.

ExportMessageType EXPORT_MESSAGE_WARNING = 2

Message type for warning messages that should be addressed but still allow to complete the export.

ExportMessageType EXPORT_MESSAGE_ERROR = 3

Message type for error messages that must be addressed and fail the export.

---

flags DebugFlags: 

DebugFlags DEBUG_FLAG_DUMB_CLIENT = 1

Flag is set if the remotely debugged project is expected to use the remote file system. If set, gen_export_flags() will append --remote-fs and --remote-fs-password (if EditorSettings.filesystem/file_server/password is defined) command line arguments to the returned list.

DebugFlags DEBUG_FLAG_REMOTE_DEBUG = 2

Flag is set if remote debug is enabled. If set, gen_export_flags() will append --remote-debug and --breakpoints (if breakpoints are selected in the script editor or added by the plugin) command line arguments to the returned list.

DebugFlags DEBUG_FLAG_REMOTE_DEBUG_LOCALHOST = 4

Flag is set if remotely debugged project is running on the localhost. If set, gen_export_flags() will use localhost instead of EditorSettings.network/debug/remote_host as remote debugger host.

DebugFlags DEBUG_FLAG_VIEW_COLLISIONS = 8

Flag is set if the "Visible Collision Shapes" remote debug option is enabled. If set, gen_export_flags() will append the --debug-collisions command line argument to the returned list.

DebugFlags DEBUG_FLAG_VIEW_NAVIGATION = 16

Flag is set if the "Visible Navigation" remote debug option is enabled. If set, gen_export_flags() will append the --debug-navigation command line argument to the returned list.

---

## Method Descriptions

void add_message(type: ExportMessageType, category: String, message: String) 

Adds a message to the export log that will be displayed when exporting ends.

---

void clear_messages() 

Clears the export log.

---

EditorExportPreset create_preset() 

Create a new preset for this platform.

---

Error export_pack(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags] = 0) 

Creates a PCK archive at path for the specified preset.

---

Error export_pack_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray = PackedStringArray(), flags: BitField[DebugFlags] = 0) 

Creates a patch PCK archive at path for the specified preset, containing only the files that have changed since the last patch.

Note: patches is an optional override of the set of patches defined in the export preset. When empty the patches defined in the export preset will be used instead.

---

Error export_project(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags] = 0, notify: bool = true) 

Creates a full project at path for the specified preset. If notify is true, plugins using EditorExportPlugin._export_begin() will be called during the process.

---

Error export_project_files(preset: EditorExportPreset, debug: bool, save_cb: Callable, shared_cb: Callable = Callable()) 

Exports project files for the specified preset. This method can be used to implement custom export format, other than PCK and ZIP. One of the callbacks is called for each exported file.

save_cb is called for all exported files and have the following arguments: file_path: String, file_data: PackedByteArray, file_index: int, file_count: int, encryption_include_filters: PackedStringArray, encryption_exclude_filters: PackedStringArray, encryption_key: PackedByteArray.

shared_cb is called for exported native shared/static libraries and have the following arguments: file_path: String, tags: PackedStringArray, target_folder: String.

Note: file_index and file_count are intended for progress tracking only and aren't necessarily unique and precise.

---

Error export_zip(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags] = 0) 

Create a ZIP archive at path for the specified preset.

---

Error export_zip_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray = PackedStringArray(), flags: BitField[DebugFlags] = 0) 

Create a patch ZIP archive at path for the specified preset, containing only the files that have changed since the last patch.

Note: patches is an optional override of the set of patches defined in the export preset. When empty the patches defined in the export preset will be used instead.

---

Dictionary find_export_template(template_file_name: String) const 

Locates export template for the platform, and returns Dictionary with the following keys: path: String and error: String. This method is provided for convenience and custom export platforms aren't required to use it or keep export templates stored in the same way official templates are.

---

PackedStringArray gen_export_flags(flags: BitField[DebugFlags]) 

Generates array of command line arguments for the default export templates for the debug flags and editor settings.

---

Array get_current_presets() const 

Returns array of EditorExportPresets for this platform.

---

PackedStringArray get_forced_export_files(preset: EditorExportPreset = null) static 

Returns array of core file names that always should be exported regardless of preset config.

---

Dictionary get_internal_export_files(preset: EditorExportPreset, debug: bool) 

Returns additional files that should always be exported regardless of preset configuration, and are not part of the project source. The returned Dictionary contains filename keys (String) and their corresponding raw data (PackedByteArray).

---

String get_message_category(index: int) const 

Returns the message category for the message with the given index.

---

int get_message_count() const 

Returns the number of messages in the export log.

---

String get_message_text(index: int) const 

Returns the text for the message with the given index.

---

ExportMessageType get_message_type(index: int) const 

Returns the type for the message with the given index.

---

String get_os_name() const 

Returns the name of the export operating system handled by this EditorExportPlatform class, as a friendly string. Possible return values are Windows, Linux, macOS, Android, iOS, and Web.

---

ExportMessageType get_worst_message_type() const 

Returns most severe message type currently present in the export log.

---

Dictionary save_pack(preset: EditorExportPreset, debug: bool, path: String, embed: bool = false) 

Saves PCK archive and returns Dictionary with the following keys: result: Error, so_files: Array (array of the shared/static objects which contains dictionaries with the following keys: path: String, tags: PackedStringArray, and target_folder: String).

If embed is true, PCK content is appended to the end of path file and return Dictionary additionally include following keys: embedded_start: int (embedded PCK offset) and embedded_size: int (embedded PCK size).

---

Dictionary save_pack_patch(preset: EditorExportPreset, debug: bool, path: String) 

Saves patch PCK archive and returns Dictionary with the following keys: result: Error, so_files: Array (array of the shared/static objects which contains dictionaries with the following keys: path: String, tags: PackedStringArray, and target_folder: String).

---

Dictionary save_zip(preset: EditorExportPreset, debug: bool, path: String) 

Saves ZIP archive and returns Dictionary with the following keys: result: Error, so_files: Array (array of the shared/static objects which contains dictionaries with the following keys: path: String, tags: PackedStringArray, and target_folder: String).

---

Dictionary save_zip_patch(preset: EditorExportPreset, debug: bool, path: String) 

Saves patch ZIP archive and returns Dictionary with the following keys: result: Error, so_files: Array (array of the shared/static objects which contains dictionaries with the following keys: path: String, tags: PackedStringArray, and target_folder: String).

---

Error ssh_push_to_remote(host: String, port: String, scp_args: PackedStringArray, src_file: String, dst_file: String) const 

Uploads specified file over SCP protocol to the remote host.

---

Error ssh_run_on_remote(host: String, port: String, ssh_arg: PackedStringArray, cmd_args: String, output: Array = [], port_fwd: int = -1) const 

Executes specified command on the remote host via SSH protocol and returns command output in the output.

---

int ssh_run_on_remote_no_wait(host: String, port: String, ssh_args: PackedStringArray, cmd_args: String, port_fwd: int = -1) const 

Executes specified command on the remote host via SSH protocol and returns process ID (on the remote host) without waiting for command to finish.
# EditorExportPlatformAndroid

Inherits: EditorExportPlatform < RefCounted < Object

Exporter for Android.

## Tutorials

- Exporting for Android
- Gradle builds for Android
- Android plugins documentation index

## Properties

bool | architectures/arm64-v8a
bool | architectures/armeabi-v7a
bool | architectures/x86
bool | architectures/x86_64
String | command_line/extra_args
String | custom_template/debug
String | custom_template/release
bool | gesture/swipe_to_dismiss
String | gradle_build/android_source_template
bool | gradle_build/compress_native_libraries
Dictionary | gradle_build/custom_theme_attributes
int | gradle_build/export_format
String | gradle_build/gradle_build_directory
String | gradle_build/min_sdk
String | gradle_build/target_sdk
bool | gradle_build/use_gradle_build
bool | graphics/opengl_debug
String | keystore/debug
String | keystore/debug_password
String | keystore/debug_user
String | keystore/release
String | keystore/release_password
String | keystore/release_user
String | launcher_icons/adaptive_background_432x432
String | launcher_icons/adaptive_foreground_432x432
String | launcher_icons/adaptive_monochrome_432x432
String | launcher_icons/main_192x192
int | package/app_category
bool | package/exclude_from_recents
String | package/name
bool | package/retain_data_on_uninstall
bool | package/show_as_launcher_app
bool | package/show_in_android_tv
bool | package/show_in_app_library
bool | package/signed
String | package/unique_name
bool | permissions/access_checkin_properties
bool | permissions/access_coarse_location
bool | permissions/access_fine_location
bool | permissions/access_location_extra_commands
bool | permissions/access_media_location
bool | permissions/access_mock_location
bool | permissions/access_network_state
bool | permissions/access_surface_flinger
bool | permissions/access_wifi_state
bool | permissions/account_manager
bool | permissions/add_voicemail
bool | permissions/authenticate_accounts
bool | permissions/battery_stats
bool | permissions/bind_accessibility_service
bool | permissions/bind_appwidget
bool | permissions/bind_device_admin
bool | permissions/bind_input_method
bool | permissions/bind_nfc_service
bool | permissions/bind_notification_listener_service
bool | permissions/bind_print_service
bool | permissions/bind_remoteviews
bool | permissions/bind_text_service
bool | permissions/bind_vpn_service
bool | permissions/bind_wallpaper
bool | permissions/bluetooth
bool | permissions/bluetooth_admin
bool | permissions/bluetooth_privileged
bool | permissions/brick
bool | permissions/broadcast_package_removed
bool | permissions/broadcast_sms
bool | permissions/broadcast_sticky
bool | permissions/broadcast_wap_push
bool | permissions/call_phone
bool | permissions/call_privileged
bool | permissions/camera
bool | permissions/capture_audio_output
bool | permissions/capture_secure_video_output
bool | permissions/capture_video_output
bool | permissions/change_component_enabled_state
bool | permissions/change_configuration
bool | permissions/change_network_state
bool | permissions/change_wifi_multicast_state
bool | permissions/change_wifi_state
bool | permissions/clear_app_cache
bool | permissions/clear_app_user_data
bool | permissions/control_location_updates
PackedStringArray | permissions/custom_permissions
bool | permissions/delete_cache_files
bool | permissions/delete_packages
bool | permissions/device_power
bool | permissions/diagnostic
bool | permissions/disable_keyguard
bool | permissions/dump
bool | permissions/expand_status_bar
bool | permissions/factory_test
bool | permissions/flashlight
bool | permissions/force_back
bool | permissions/get_accounts
bool | permissions/get_package_size
bool | permissions/get_tasks
bool | permissions/get_top_activity_info
bool | permissions/global_search
bool | permissions/hardware_test
bool | permissions/inject_events
bool | permissions/install_location_provider
bool | permissions/install_packages
bool | permissions/install_shortcut
bool | permissions/internal_system_window
bool | permissions/internet
bool | permissions/kill_background_processes
bool | permissions/location_hardware
bool | permissions/manage_accounts
bool | permissions/manage_app_tokens
bool | permissions/manage_documents
bool | permissions/manage_external_storage
bool | permissions/manage_media
bool | permissions/master_clear
bool | permissions/media_content_control
bool | permissions/modify_audio_settings
bool | permissions/modify_phone_state
bool | permissions/mount_format_filesystems
bool | permissions/mount_unmount_filesystems
bool | permissions/nfc
bool | permissions/persistent_activity
bool | permissions/post_notifications
bool | permissions/process_outgoing_calls
bool | permissions/read_calendar
bool | permissions/read_call_log
bool | permissions/read_contacts
bool | permissions/read_external_storage
bool | permissions/read_frame_buffer
bool | permissions/read_history_bookmarks
bool | permissions/read_input_state
bool | permissions/read_logs
bool | permissions/read_media_audio
bool | permissions/read_media_images
bool | permissions/read_media_video
bool | permissions/read_media_visual_user_selected
bool | permissions/read_phone_state
bool | permissions/read_profile
bool | permissions/read_sms
bool | permissions/read_social_stream
bool | permissions/read_sync_settings
bool | permissions/read_sync_stats
bool | permissions/read_user_dictionary
bool | permissions/reboot
bool | permissions/receive_boot_completed
bool | permissions/receive_mms
bool | permissions/receive_sms
bool | permissions/receive_wap_push
bool | permissions/record_audio
bool | permissions/reorder_tasks
bool | permissions/restart_packages
bool | permissions/send_respond_via_message
bool | permissions/send_sms
bool | permissions/set_activity_watcher
bool | permissions/set_alarm
bool | permissions/set_always_finish
bool | permissions/set_animation_scale
bool | permissions/set_debug_app
bool | permissions/set_orientation
bool | permissions/set_pointer_speed
bool | permissions/set_preferred_applications
bool | permissions/set_process_limit
bool | permissions/set_time
bool | permissions/set_time_zone
bool | permissions/set_wallpaper
bool | permissions/set_wallpaper_hints
bool | permissions/signal_persistent_processes
bool | permissions/status_bar
bool | permissions/subscribed_feeds_read
bool | permissions/subscribed_feeds_write
bool | permissions/system_alert_window
bool | permissions/transmit_ir
bool | permissions/uninstall_shortcut
bool | permissions/update_device_stats
bool | permissions/use_credentials
bool | permissions/use_sip
bool | permissions/vibrate
bool | permissions/wake_lock
bool | permissions/write_apn_settings
bool | permissions/write_calendar
bool | permissions/write_call_log
bool | permissions/write_contacts
bool | permissions/write_external_storage
bool | permissions/write_gservices
bool | permissions/write_history_bookmarks
bool | permissions/write_profile
bool | permissions/write_secure_settings
bool | permissions/write_settings
bool | permissions/write_sms
bool | permissions/write_social_stream
bool | permissions/write_sync_settings
bool | permissions/write_user_dictionary
Color | screen/background_color
bool | screen/edge_to_edge
bool | screen/immersive_mode
bool | screen/support_large
bool | screen/support_normal
bool | screen/support_small
bool | screen/support_xlarge
bool | shader_baker/enabled
Color | splash_screen/background_color
String | splash_screen/branding_image
bool | splash_screen/disable_godot_boot_splash
String | splash_screen/icon
bool | user_data_backup/allow
int | version/code
String | version/name
int | xr_features/xr_mode

---

## Property Descriptions

bool architectures/arm64-v8a 

If true, arm64 binaries are included into exported project.

---

bool architectures/armeabi-v7a 

If true, arm32 binaries are included into exported project.

---

bool architectures/x86 

If true, x86_32 binaries are included into exported project.

---

bool architectures/x86_64 

If true, x86_64 binaries are included into exported project.

---

String command_line/extra_args 

A list of additional command line arguments, separated by space, which the exported project will receive when started.

---

String custom_template/debug 

Path to an APK file to use as a custom export template for debug exports. If left empty, default template is used.

Note: This is only used if gradle_build/use_gradle_build is disabled.

---

String custom_template/release 

Path to an APK file to use as a custom export template for release exports. If left empty, default template is used.

Note: This is only used if gradle_build/use_gradle_build is disabled.

---

bool gesture/swipe_to_dismiss 

If true, Swipe to dismiss [https://developer.android.com/design/ui/wear/guides/components/swipe-to-dismiss] will be enabled.

This functionality is intended for smartwatches and is generally ignored on standard Android devices. However, some devices may not ignore it. Therefore, it is recommended to keep this feature disabled for standard Android apps to avoid unexpected behavior.

Note: This is false by default. To enable this behavior, gradle_build/use_gradle_build is required.

---

String gradle_build/android_source_template 

Path to a ZIP file holding the source for the export template used in a Gradle build. If left empty, the default template is used.

---

bool gradle_build/compress_native_libraries 

If true, native libraries are compressed when performing a Gradle build.

Note: While enabling compression can reduce the size of the binary, it may result in slower application startup because the native libraries must be extracted before use, rather than being loaded directly.

If you're distributing your app via the Play Store, it's generally recommended to keep this option false, see official documentation [https://developer.android.com/build/releases/past-releases/agp-3-6-0-release-notes#extractNativeLibs].

---

Dictionary gradle_build/custom_theme_attributes 

A dictionary of custom theme attributes to include in the exported Android project. Each entry defines a theme attribute name and its value, and will be added to the GodotAppMainTheme.

For example, the key android:windowSwipeToDismiss with the value false is resolved to false.

Note: To add a custom attribute to the GodotAppSplashTheme, prefix the attribute name with [splash].

Note: Reserved attributes configured via other export options or project settings cannot be overridden by custom_theme_attributes and are skipped during export.

---

int gradle_build/export_format 

Application export format (*.apk or *.aab).

---

String gradle_build/gradle_build_directory 

Path to the Gradle build directory. If left empty, then res://android will be used.

---

String gradle_build/min_sdk 

Minimum Android API level required for the application to run (used during Gradle build). See android:minSdkVersion [https://developer.android.com/guide/topics/manifest/uses-sdk-element#uses].

---

String gradle_build/target_sdk 

The Android API level on which the application is designed to run (used during Gradle build). See android:targetSdkVersion [https://developer.android.com/guide/topics/manifest/uses-sdk-element#uses].

---

bool gradle_build/use_gradle_build 

If true, Gradle build is used instead of pre-built APK.

---

bool graphics/opengl_debug 

If true, OpenGL ES debug context will be created (additional runtime checking, validation, and logging).

---

String keystore/debug 

Path of the debug keystore file.

Can be overridden with the environment variable GODOT_ANDROID_KEYSTORE_DEBUG_PATH.

Fallbacks to EditorSettings.export/android/debug_keystore if empty.

---

String keystore/debug_password 

Password for the debug keystore file.

Can be overridden with the environment variable GODOT_ANDROID_KEYSTORE_DEBUG_PASSWORD.

Fallbacks to EditorSettings.export/android/debug_keystore_pass if both it and keystore/debug are empty.

---

String keystore/debug_user 

User name for the debug keystore file.

Can be overridden with the environment variable GODOT_ANDROID_KEYSTORE_DEBUG_USER.

Fallbacks to EditorSettings.export/android/debug_keystore_user if both it and keystore/debug are empty.

---

String keystore/release 

Path of the release keystore file.

Can be overridden with the environment variable GODOT_ANDROID_KEYSTORE_RELEASE_PATH.

---

String keystore/release_password 

Password for the release keystore file.

Can be overridden with the environment variable GODOT_ANDROID_KEYSTORE_RELEASE_PASSWORD.

---

String keystore/release_user 

User name for the release keystore file.

Can be overridden with the environment variable GODOT_ANDROID_KEYSTORE_RELEASE_USER.

---

String launcher_icons/adaptive_background_432x432 

Background layer of the application adaptive icon file. See Design adaptive icons [https://developer.android.com/develop/ui/views/launch/icon_design_adaptive#design-adaptive-icons].

---

String launcher_icons/adaptive_foreground_432x432 

Foreground layer of the application adaptive icon file. See Design adaptive icons [https://developer.android.com/develop/ui/views/launch/icon_design_adaptive#design-adaptive-icons].

---

String launcher_icons/adaptive_monochrome_432x432 

Monochrome layer of the application adaptive icon file. See Design adaptive icons [https://developer.android.com/develop/ui/views/launch/icon_design_adaptive#design-adaptive-icons].

---

String launcher_icons/main_192x192 

Application icon file. If left empty, it will fallback to ProjectSettings.application/config/icon.

---

int package/app_category 

Application category for the Google Play Store. Only define this if your application fits one of the categories well. See android:appCategory [https://developer.android.com/guide/topics/manifest/application-element#appCategory].

---

bool package/exclude_from_recents 

If true, task initiated by main activity will be excluded from the list of recently used applications. See android:excludeFromRecents [https://developer.android.com/guide/topics/manifest/activity-element#exclude].

---

String package/name 

Name of the application.

---

bool package/retain_data_on_uninstall 

If true, when the user uninstalls an app, a prompt to keep the app's data will be shown. See android:hasFragileUserData [https://developer.android.com/guide/topics/manifest/application-element#fragileuserdata].

---

bool package/show_as_launcher_app 

If true, the user will be able to set this app as the system launcher in Android preferences.

---

bool package/show_in_android_tv 

If true, this app will show in Android TV launcher UI.

---

bool package/show_in_app_library 

If true, this app will show in the device's app library.

Note: This is true by default.

---

bool package/signed 

If true, package signing is enabled.

---

String package/unique_name 

Unique application identifier in a reverse-DNS format. The reverse DNS format should preferably match a domain name you control, but this is not strictly required. For instance, if you own example.com, your package unique name should preferably be of the form com.example.mygame. This identifier can only contain lowercase alphanumeric characters (a-z, and 0-9), underscores (_), and periods (.). Each component of the reverse DNS format must start with a letter: for instance, com.example.8game is not valid.

If $genname is present in the value, it will be replaced by the project name converted to lowercase. If there are invalid characters in the project name, they will be stripped. If all characters in the project name are stripped, $genname is replaced by noname.

Note: Changing the package name will cause the package to be considered as a new package, with its own installation and data paths. The new package won't be usable to update existing installations.

Note: When publishing to Google Play, the package name must be globally unique. This means no other apps published on Google Play must be using the same package name as yours. Otherwise, you'll be prevented from publishing your app on Google Play.

---

bool permissions/access_checkin_properties 

Allows read/write access to the "properties" table in the checkin database. See ACCESS_CHECKIN_PROPERTIES [https://developer.android.com/reference/android/Manifest.permission#ACCESS_CHECKIN_PROPERTIES].

---

bool permissions/access_coarse_location 

Allows access to the approximate location information. See ACCESS_COARSE_LOCATION [https://developer.android.com/reference/android/Manifest.permission#ACCESS_COARSE_LOCATION].

---

bool permissions/access_fine_location 

Allows access to the precise location information. See ACCESS_FINE_LOCATION [https://developer.android.com/reference/android/Manifest.permission#ACCESS_FINE_LOCATION].

---

bool permissions/access_location_extra_commands 

Allows access to the extra location provider commands. See ACCESS_LOCATION_EXTRA_COMMANDS [https://developer.android.com/reference/android/Manifest.permission#ACCESS_LOCATION_EXTRA_COMMANDS].

---

bool permissions/access_media_location 

Allows an application to access any geographic locations persisted in the user's shared collection. See ACCESS_MEDIA_LOCATION [https://developer.android.com/reference/android/Manifest.permission#ACCESS_MEDIA_LOCATION].

---

bool permissions/access_mock_location 

Allows an application to create mock location providers for testing.

---

bool permissions/access_network_state 

Allows access to the information about networks. See ACCESS_NETWORK_STATE [https://developer.android.com/reference/android/Manifest.permission#ACCESS_NETWORK_STATE].

---

bool permissions/access_surface_flinger 

Allows an application to use SurfaceFlinger's low level features.

---

bool permissions/access_wifi_state 

Allows access to the information about Wi-Fi networks. See ACCESS_WIFI_STATE [https://developer.android.com/reference/android/Manifest.permission#ACCESS_WIFI_STATE].

---

bool permissions/account_manager 

Allows applications to call into AccountAuthenticators. See ACCOUNT_MANAGER [https://developer.android.com/reference/android/Manifest.permission#ACCOUNT_MANAGER].

---

bool permissions/add_voicemail 

Allows an application to add voicemails into the system. See ADD_VOICEMAIL [https://developer.android.com/reference/android/Manifest.permission#ADD_VOICEMAIL].

---

bool permissions/authenticate_accounts 

Allows an application to act as an AccountAuthenticator for the AccountManager.

---

bool permissions/battery_stats 

Allows an application to collect battery statistics. See BATTERY_STATS [https://developer.android.com/reference/android/Manifest.permission#BATTERY_STATS].

---

bool permissions/bind_accessibility_service 

Must be required by an AccessibilityService, to ensure that only the system can bind to it. See BIND_ACCESSIBILITY_SERVICE [https://developer.android.com/reference/android/Manifest.permission#BIND_ACCESSIBILITY_SERVICE].

---

bool permissions/bind_appwidget 

Allows an application to tell the AppWidget service which application can access AppWidget's data. See BIND_APPWIDGET [https://developer.android.com/reference/android/Manifest.permission#BIND_APPWIDGET].

---

bool permissions/bind_device_admin 

Must be required by device administration receiver, to ensure that only the system can interact with it. See BIND_DEVICE_ADMIN [https://developer.android.com/reference/android/Manifest.permission#BIND_DEVICE_ADMIN].

---

bool permissions/bind_input_method 

Must be required by an InputMethodService, to ensure that only the system can bind to it. See BIND_INPUT_METHOD [https://developer.android.com/reference/android/Manifest.permission#BIND_INPUT_METHOD].

---

bool permissions/bind_nfc_service 

Must be required by a HostApduService or OffHostApduService to ensure that only the system can bind to it. See BIND_NFC_SERVICE [https://developer.android.com/reference/android/Manifest.permission#BIND_NFC_SERVICE].

---

bool permissions/bind_notification_listener_service 

Must be required by a NotificationListenerService, to ensure that only the system can bind to it. See BIND_NOTIFICATION_LISTENER_SERVICE [https://developer.android.com/reference/android/Manifest.permission#BIND_NOTIFICATION_LISTENER_SERVICE].

---

bool permissions/bind_print_service 

Must be required by a PrintService, to ensure that only the system can bind to it. See BIND_PRINT_SERVICE [https://developer.android.com/reference/android/Manifest.permission#BIND_PRINT_SERVICE].

---

bool permissions/bind_remoteviews 

Must be required by a RemoteViewsService, to ensure that only the system can bind to it. See BIND_REMOTEVIEWS [https://developer.android.com/reference/android/Manifest.permission#BIND_REMOTEVIEWS].

---

bool permissions/bind_text_service 

Must be required by a TextService (e.g. SpellCheckerService) to ensure that only the system can bind to it. See BIND_TEXT_SERVICE [https://developer.android.com/reference/android/Manifest.permission#BIND_TEXT_SERVICE].

---

bool permissions/bind_vpn_service 

Must be required by a VpnService, to ensure that only the system can bind to it. See BIND_VPN_SERVICE [https://developer.android.com/reference/android/Manifest.permission#BIND_VPN_SERVICE].

---

bool permissions/bind_wallpaper 

Must be required by a WallpaperService, to ensure that only the system can bind to it. See BIND_WALLPAPER [https://developer.android.com/reference/android/Manifest.permission#BIND_WALLPAPER].

---

bool permissions/bluetooth 

Allows applications to connect to paired bluetooth devices. See BLUETOOTH [https://developer.android.com/reference/android/Manifest.permission#BLUETOOTH].

---

bool permissions/bluetooth_admin 

Allows applications to discover and pair bluetooth devices. See BLUETOOTH_ADMIN [https://developer.android.com/reference/android/Manifest.permission#BLUETOOTH_ADMIN].

---

bool permissions/bluetooth_privileged 

Allows applications to pair bluetooth devices without user interaction, and to allow or disallow phonebook access or message access. See BLUETOOTH_PRIVILEGED [https://developer.android.com/reference/android/Manifest.permission#BLUETOOTH_PRIVILEGED].

---

bool permissions/brick 

Required to be able to disable the device (very dangerous!).

---

bool permissions/broadcast_package_removed 

Allows an application to broadcast a notification that an application package has been removed. See BROADCAST_PACKAGE_REMOVED [https://developer.android.com/reference/android/Manifest.permission#BROADCAST_PACKAGE_REMOVED].

---

bool permissions/broadcast_sms 

Allows an application to broadcast an SMS receipt notification. See BROADCAST_SMS [https://developer.android.com/reference/android/Manifest.permission#BROADCAST_SMS].

---

bool permissions/broadcast_sticky 

Allows an application to broadcast sticky intents. See BROADCAST_STICKY [https://developer.android.com/reference/android/Manifest.permission#BROADCAST_STICKY].

---

bool permissions/broadcast_wap_push 

Allows an application to broadcast a WAP PUSH receipt notification. See BROADCAST_WAP_PUSH [https://developer.android.com/reference/android/Manifest.permission#BROADCAST_WAP_PUSH].

---

bool permissions/call_phone 

Allows an application to initiate a phone call without going through the Dialer user interface. See CALL_PHONE [https://developer.android.com/reference/android/Manifest.permission#CALL_PHONE].

---

bool permissions/call_privileged 

Allows an application to call any phone number, including emergency numbers, without going through the Dialer user interface. See CALL_PRIVILEGED [https://developer.android.com/reference/android/Manifest.permission#CALL_PRIVILEGED].

---

bool permissions/camera 

Required to be able to access the camera device. See CAMERA [https://developer.android.com/reference/android/Manifest.permission#CAMERA].

---

bool permissions/capture_audio_output 

Allows an application to capture audio output. See CAPTURE_AUDIO_OUTPUT [https://developer.android.com/reference/android/Manifest.permission#CAPTURE_AUDIO_OUTPUT].

---

bool permissions/capture_secure_video_output 

Allows an application to capture secure video output.

---

bool permissions/capture_video_output 

Allows an application to capture video output.

---

bool permissions/change_component_enabled_state 

Allows an application to change whether an application component (other than its own) is enabled or not. See CHANGE_COMPONENT_ENABLED_STATE [https://developer.android.com/reference/android/Manifest.permission#CHANGE_COMPONENT_ENABLED_STATE].

---

bool permissions/change_configuration 

Allows an application to modify the current configuration, such as locale. See CHANGE_CONFIGURATION [https://developer.android.com/reference/android/Manifest.permission#CHANGE_CONFIGURATION].

---

bool permissions/change_network_state 

Allows applications to change network connectivity state. See CHANGE_NETWORK_STATE [https://developer.android.com/reference/android/Manifest.permission#CHANGE_NETWORK_STATE].

---

bool permissions/change_wifi_multicast_state 

Allows applications to enter Wi-Fi Multicast mode. See CHANGE_WIFI_MULTICAST_STATE [https://developer.android.com/reference/android/Manifest.permission#CHANGE_WIFI_MULTICAST_STATE].

---

bool permissions/change_wifi_state 

Allows applications to change Wi-Fi connectivity state. See CHANGE_WIFI_STATE [https://developer.android.com/reference/android/Manifest.permission#CHANGE_WIFI_STATE].

---

bool permissions/clear_app_cache 

Allows an application to clear the caches of all installed applications on the device. See CLEAR_APP_CACHE [https://developer.android.com/reference/android/Manifest.permission#CLEAR_APP_CACHE].

---

bool permissions/clear_app_user_data 

Allows an application to clear user data.

---

bool permissions/control_location_updates 

Allows enabling/disabling location update notifications from the radio. See CONTROL_LOCATION_UPDATES [https://developer.android.com/reference/android/Manifest.permission#CONTROL_LOCATION_UPDATES].

---

PackedStringArray permissions/custom_permissions 

Array of custom permission strings.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool permissions/delete_cache_files 

Deprecated: This property may be changed or removed in future versions.

---

bool permissions/delete_packages 

Allows an application to delete packages. See DELETE_PACKAGES [https://developer.android.com/reference/android/Manifest.permission#DELETE_PACKAGES].

---

bool permissions/device_power 

Allows low-level access to power management.

---

bool permissions/diagnostic 

Allows applications to RW to diagnostic resources. See DIAGNOSTIC [https://developer.android.com/reference/android/Manifest.permission#DIAGNOSTIC].

---

bool permissions/disable_keyguard 

Allows applications to disable the keyguard if it is not secure. See DISABLE_KEYGUARD [https://developer.android.com/reference/android/Manifest.permission#DISABLE_KEYGUARD].

---

bool permissions/dump 

Allows an application to retrieve state dump information from system services. See DUMP [https://developer.android.com/reference/android/Manifest.permission#DUMP].

---

bool permissions/expand_status_bar 

Allows an application to expand or collapse the status bar. See EXPAND_STATUS_BAR [https://developer.android.com/reference/android/Manifest.permission#EXPAND_STATUS_BAR].

---

bool permissions/factory_test 

Run as a manufacturer test application, running as the root user. See FACTORY_TEST [https://developer.android.com/reference/android/Manifest.permission#FACTORY_TEST].

---

bool permissions/flashlight 

Allows access to the flashlight.

---

bool permissions/force_back 

Allows an application to force a BACK operation on whatever is the top activity.

---

bool permissions/get_accounts 

Allows access to the list of accounts in the Accounts Service. See GET_ACCOUNTS [https://developer.android.com/reference/android/Manifest.permission#GET_ACCOUNTS].

---

bool permissions/get_package_size 

Allows an application to find out the space used by any package. See GET_PACKAGE_SIZE [https://developer.android.com/reference/android/Manifest.permission#GET_PACKAGE_SIZE].

---

bool permissions/get_tasks 

Deprecated: Deprecated in API level 21.

---

bool permissions/get_top_activity_info 

Allows an application to retrieve private information about the current top activity.

---

bool permissions/global_search 

Used on content providers to allow the global search system to access their data. See GLOBAL_SEARCH [https://developer.android.com/reference/android/Manifest.permission#GLOBAL_SEARCH].

---

bool permissions/hardware_test 

Allows access to hardware peripherals.

---

bool permissions/inject_events 

Allows an application to inject user events (keys, touch, trackball) into the event stream and deliver them to ANY window.

---

bool permissions/install_location_provider 

Allows an application to install a location provider into the Location Manager. See INSTALL_LOCATION_PROVIDER [https://developer.android.com/reference/android/Manifest.permission#INSTALL_LOCATION_PROVIDER].

---

bool permissions/install_packages 

Allows an application to install packages. See INSTALL_PACKAGES [https://developer.android.com/reference/android/Manifest.permission#INSTALL_PACKAGES].

---

bool permissions/install_shortcut 

Allows an application to install a shortcut in Launcher. See INSTALL_SHORTCUT [https://developer.android.com/reference/android/Manifest.permission#INSTALL_SHORTCUT].

---

bool permissions/internal_system_window 

Allows an application to open windows that are for use by parts of the system user interface.

---

bool permissions/internet 

Allows applications to open network sockets. See INTERNET [https://developer.android.com/reference/android/Manifest.permission#INTERNET].

---

bool permissions/kill_background_processes 

Allows an application to call ActivityManager.killBackgroundProcesses(String). See KILL_BACKGROUND_PROCESSES [https://developer.android.com/reference/android/Manifest.permission#KILL_BACKGROUND_PROCESSES].

---

bool permissions/location_hardware 

Allows an application to use location features in hardware, such as the geofencing api. See LOCATION_HARDWARE [https://developer.android.com/reference/android/Manifest.permission#LOCATION_HARDWARE].

---

bool permissions/manage_accounts 

Allows an application to manage the list of accounts in the AccountManager.

---

bool permissions/manage_app_tokens 

Allows an application to manage (create, destroy, Z-order) application tokens in the window manager.

---

bool permissions/manage_documents 

Allows an application to manage access to documents, usually as part of a document picker. See MANAGE_DOCUMENTS [https://developer.android.com/reference/android/Manifest.permission#MANAGE_DOCUMENTS].

---

bool permissions/manage_external_storage 

Allows an application a broad access to external storage in scoped storage. See MANAGE_EXTERNAL_STORAGE [https://developer.android.com/reference/android/Manifest.permission#MANAGE_EXTERNAL_STORAGE].

---

bool permissions/manage_media 

Allows an application to modify and delete media files on this device or any connected storage device without user confirmation. Applications must already be granted the READ_EXTERNAL_STORAGE or MANAGE_EXTERNAL_STORAGE permissions for this permission to take effect. See MANAGE_MEDIA [https://developer.android.com/reference/android/Manifest.permission#MANAGE_MEDIA].

---

bool permissions/master_clear 

See MASTER_CLEAR [https://developer.android.com/reference/android/Manifest.permission#MASTER_CLEAR].

---

bool permissions/media_content_control 

Allows an application to know what content is playing and control its playback. See MEDIA_CONTENT_CONTROL [https://developer.android.com/reference/android/Manifest.permission#MEDIA_CONTENT_CONTROL].

---

bool permissions/modify_audio_settings 

Allows an application to modify global audio settings. See MODIFY_AUDIO_SETTINGS [https://developer.android.com/reference/android/Manifest.permission#MODIFY_AUDIO_SETTINGS].

---

bool permissions/modify_phone_state 

Allows modification of the telephony state - power on, mmi, etc. Does not include placing calls. See MODIFY_PHONE_STATE [https://developer.android.com/reference/android/Manifest.permission#MODIFY_PHONE_STATE].

---

bool permissions/mount_format_filesystems 

Allows formatting file systems for removable storage. See MOUNT_FORMAT_FILESYSTEMS [https://developer.android.com/reference/android/Manifest.permission#MOUNT_FORMAT_FILESYSTEMS].

---

bool permissions/mount_unmount_filesystems 

Allows mounting and unmounting file systems for removable storage. See MOUNT_UNMOUNT_FILESYSTEMS [https://developer.android.com/reference/android/Manifest.permission#MOUNT_UNMOUNT_FILESYSTEMS].

---

bool permissions/nfc 

Allows applications to perform I/O operations over NFC. See NFC [https://developer.android.com/reference/android/Manifest.permission#NFC].

---

bool permissions/persistent_activity 

Deprecated: Deprecated in API level 15.

Allows an application to make its activities persistent.

---

bool permissions/post_notifications 

Allows an application to post notifications. Added in API level 33. See Notification runtime permission [https://developer.android.com/develop/ui/views/notifications/notification-permission].

---

bool permissions/process_outgoing_calls 

Deprecated: Deprecated in API level 29.

Allows an application to see the number being dialed during an outgoing call with the option to redirect the call to a different number or abort the call altogether. See PROCESS_OUTGOING_CALLS [https://developer.android.com/reference/android/Manifest.permission#PROCESS_OUTGOING_CALLS].

---

bool permissions/read_calendar 

Allows an application to read the user's calendar data. See READ_CALENDAR [https://developer.android.com/reference/android/Manifest.permission#READ_CALENDAR].

---

bool permissions/read_call_log 

Allows an application to read the user's call log. See READ_CALL_LOG [https://developer.android.com/reference/android/Manifest.permission#READ_CALL_LOG].

---

bool permissions/read_contacts 

Allows an application to read the user's contacts data. See READ_CONTACTS [https://developer.android.com/reference/android/Manifest.permission#READ_CONTACTS].

---

bool permissions/read_external_storage 

Deprecated: Deprecated in API level 33.

Allows an application to read from external storage. See READ_EXTERNAL_STORAGE [https://developer.android.com/reference/android/Manifest.permission#READ_EXTERNAL_STORAGE].

---

bool permissions/read_frame_buffer 

Allows an application to take screen shots and more generally get access to the frame buffer data.

---

bool permissions/read_history_bookmarks 

Allows an application to read (but not write) the user's browsing history and bookmarks.

---

bool permissions/read_input_state 

Deprecated: Deprecated in API level 16.

---

bool permissions/read_logs 

Allows an application to read the low-level system log files. See READ_LOGS [https://developer.android.com/reference/android/Manifest.permission#READ_LOGS].

---

bool permissions/read_media_audio 

Allows an application to read audio files from external storage. See READ_MEDIA_AUDIO [https://developer.android.com/reference/android/Manifest.permission#READ_MEDIA_AUDIO].

---

bool permissions/read_media_images 

Allows an application to read image files from external storage. See READ_MEDIA_IMAGES [https://developer.android.com/reference/android/Manifest.permission#READ_MEDIA_IMAGES].

---

bool permissions/read_media_video 

Allows an application to read video files from external storage. See READ_MEDIA_VIDEO [https://developer.android.com/reference/android/Manifest.permission#READ_MEDIA_VIDEO].

---

bool permissions/read_media_visual_user_selected 

Allows an application to read image or video files from external storage that a user has selected via the permission prompt photo picker. See READ_MEDIA_VISUAL_USER_SELECTED [https://developer.android.com/reference/android/Manifest.permission#READ_MEDIA_VISUAL_USER_SELECTED].

---

bool permissions/read_phone_state 

Allows read only access to phone state. See READ_PHONE_STATE [https://developer.android.com/reference/android/Manifest.permission#READ_PHONE_STATE].

---

bool permissions/read_profile 

Allows an application to read the user's personal profile data.

---

bool permissions/read_sms 

Allows an application to read SMS messages. See READ_SMS [https://developer.android.com/reference/android/Manifest.permission#READ_SMS].

---

bool permissions/read_social_stream 

Allows an application to read from the user's social stream.

---

bool permissions/read_sync_settings 

Allows applications to read the sync settings. See READ_SYNC_SETTINGS [https://developer.android.com/reference/android/Manifest.permission#READ_SYNC_SETTINGS].

---

bool permissions/read_sync_stats 

Allows applications to read the sync stats. See READ_SYNC_STATS [https://developer.android.com/reference/android/Manifest.permission#READ_SYNC_STATS].

---

bool permissions/read_user_dictionary 

Allows an application to read the user dictionary.

---

bool permissions/reboot 

Required to be able to reboot the device. See REBOOT [https://developer.android.com/reference/android/Manifest.permission#REBOOT].

---

bool permissions/receive_boot_completed 

Allows an application to receive the Intent.ACTION_BOOT_COMPLETED that is broadcast after the system finishes booting. See RECEIVE_BOOT_COMPLETED [https://developer.android.com/reference/android/Manifest.permission#RECEIVE_BOOT_COMPLETED].

---

bool permissions/receive_mms 

Allows an application to monitor incoming MMS messages. See RECEIVE_MMS [https://developer.android.com/reference/android/Manifest.permission#RECEIVE_MMS].

---

bool permissions/receive_sms 

Allows an application to receive SMS messages. See RECEIVE_SMS [https://developer.android.com/reference/android/Manifest.permission#RECEIVE_SMS].

---

bool permissions/receive_wap_push 

Allows an application to receive WAP push messages. See RECEIVE_WAP_PUSH [https://developer.android.com/reference/android/Manifest.permission#RECEIVE_WAP_PUSH].

---

bool permissions/record_audio 

Allows an application to record audio. See RECORD_AUDIO [https://developer.android.com/reference/android/Manifest.permission#RECORD_AUDIO].

---

bool permissions/reorder_tasks 

Allows an application to change the Z-order of tasks. See REORDER_TASKS [https://developer.android.com/reference/android/Manifest.permission#REORDER_TASKS].

---

bool permissions/restart_packages 

Deprecated: Deprecated in API level 15.

---

bool permissions/send_respond_via_message 

Allows an application (Phone) to send a request to other applications to handle the respond-via-message action during incoming calls. See SEND_RESPOND_VIA_MESSAGE [https://developer.android.com/reference/android/Manifest.permission#SEND_RESPOND_VIA_MESSAGE].

---

bool permissions/send_sms 

Allows an application to send SMS messages. See SEND_SMS [https://developer.android.com/reference/android/Manifest.permission#SEND_SMS].

---

bool permissions/set_activity_watcher 

Allows an application to watch and control how activities are started globally in the system.

---

bool permissions/set_alarm 

Allows an application to broadcast an Intent to set an alarm for the user. See SET_ALARM [https://developer.android.com/reference/android/Manifest.permission#SET_ALARM].

---

bool permissions/set_always_finish 

Allows an application to control whether activities are immediately finished when put in the background. See SET_ALWAYS_FINISH [https://developer.android.com/reference/android/Manifest.permission#SET_ALWAYS_FINISH].

---

bool permissions/set_animation_scale 

Allows to modify the global animation scaling factor. See SET_ANIMATION_SCALE [https://developer.android.com/reference/android/Manifest.permission#SET_ANIMATION_SCALE].

---

bool permissions/set_debug_app 

Configure an application for debugging. See SET_DEBUG_APP [https://developer.android.com/reference/android/Manifest.permission#SET_DEBUG_APP].

---

bool permissions/set_orientation 

Allows low-level access to setting the orientation (actually rotation) of the screen.

---

bool permissions/set_pointer_speed 

Allows low-level access to setting the pointer speed.

---

bool permissions/set_preferred_applications 

Deprecated: Deprecated in API level 15.

---

bool permissions/set_process_limit 

Allows an application to set the maximum number of (not needed) application processes that can be running. See SET_PROCESS_LIMIT [https://developer.android.com/reference/android/Manifest.permission#SET_PROCESS_LIMIT].

---

bool permissions/set_time 

Allows applications to set the system time directly. See SET_TIME [https://developer.android.com/reference/android/Manifest.permission#SET_TIME].

---

bool permissions/set_time_zone 

Allows applications to set the system time zone directly. See SET_TIME_ZONE [https://developer.android.com/reference/android/Manifest.permission#SET_TIME_ZONE].

---

bool permissions/set_wallpaper 

Allows applications to set the wallpaper. See SET_WALLPAPER [https://developer.android.com/reference/android/Manifest.permission#SET_WALLPAPER].

---

bool permissions/set_wallpaper_hints 

Allows applications to set the wallpaper hints. See SET_WALLPAPER_HINTS [https://developer.android.com/reference/android/Manifest.permission#SET_WALLPAPER_HINTS].

---

bool permissions/signal_persistent_processes 

Allow an application to request that a signal be sent to all persistent processes. See SIGNAL_PERSISTENT_PROCESSES [https://developer.android.com/reference/android/Manifest.permission#SIGNAL_PERSISTENT_PROCESSES].

---

bool permissions/status_bar 

Allows an application to open, close, or disable the status bar and its icons. See STATUS_BAR [https://developer.android.com/reference/android/Manifest.permission#STATUS_BAR].

---

bool permissions/subscribed_feeds_read 

Allows an application to allow access the subscribed feeds ContentProvider.

---

bool permissions/subscribed_feeds_write 

Deprecated: This property may be changed or removed in future versions.

---

bool permissions/system_alert_window 

Allows an app to create windows using the type WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY, shown on top of all other apps. See SYSTEM_ALERT_WINDOW [https://developer.android.com/reference/android/Manifest.permission#SYSTEM_ALERT_WINDOW].

---

bool permissions/transmit_ir 

Allows using the device's IR transmitter, if available. See TRANSMIT_IR [https://developer.android.com/reference/android/Manifest.permission#TRANSMIT_IR].

---

bool permissions/uninstall_shortcut 

Deprecated: This property may be changed or removed in future versions.

---

bool permissions/update_device_stats 

Allows an application to update device statistics. See UPDATE_DEVICE_STATS [https://developer.android.com/reference/android/Manifest.permission#UPDATE_DEVICE_STATS].

---

bool permissions/use_credentials 

Allows an application to request authtokens from the AccountManager.

---

bool permissions/use_sip 

Allows an application to use SIP service. See USE_SIP [https://developer.android.com/reference/android/Manifest.permission#USE_SIP].

---

bool permissions/vibrate 

Allows access to the vibrator. See VIBRATE [https://developer.android.com/reference/android/Manifest.permission#VIBRATE].

---

bool permissions/wake_lock 

Allows using PowerManager WakeLocks to keep processor from sleeping or screen from dimming. See WAKE_LOCK [https://developer.android.com/reference/android/Manifest.permission#WAKE_LOCK].

---

bool permissions/write_apn_settings 

Allows applications to write the apn settings and read sensitive fields of an existing apn settings like user and password. See WRITE_APN_SETTINGS [https://developer.android.com/reference/android/Manifest.permission#WRITE_APN_SETTINGS].

---

bool permissions/write_calendar 

Allows an application to write the user's calendar data. See WRITE_CALENDAR [https://developer.android.com/reference/android/Manifest.permission#WRITE_CALENDAR].

---

bool permissions/write_call_log 

Allows an application to write (but not read) the user's call log data. See WRITE_CALL_LOG [https://developer.android.com/reference/android/Manifest.permission#WRITE_CALL_LOG].

---

bool permissions/write_contacts 

Allows an application to write the user's contacts data. See WRITE_CONTACTS [https://developer.android.com/reference/android/Manifest.permission#WRITE_CONTACTS].

---

bool permissions/write_external_storage 

Allows an application to write to external storage. See WRITE_EXTERNAL_STORAGE [https://developer.android.com/reference/android/Manifest.permission#WRITE_EXTERNAL_STORAGE].

---

bool permissions/write_gservices 

Allows an application to modify the Google service map. See WRITE_GSERVICES [https://developer.android.com/reference/android/Manifest.permission#WRITE_GSERVICES].

---

bool permissions/write_history_bookmarks 

Allows an application to write (but not read) the user's browsing history and bookmarks.

---

bool permissions/write_profile 

Allows an application to write (but not read) the user's personal profile data.

---

bool permissions/write_secure_settings 

Allows an application to read or write the secure system settings. See WRITE_SECURE_SETTINGS [https://developer.android.com/reference/android/Manifest.permission#WRITE_SECURE_SETTINGS].

---

bool permissions/write_settings 

Allows an application to read or write the system settings. See WRITE_SETTINGS [https://developer.android.com/reference/android/Manifest.permission#WRITE_SETTINGS].

---

bool permissions/write_sms 

Allows an application to write SMS messages.

---

bool permissions/write_social_stream 

Allows an application to write (but not read) the user's social stream data.

---

bool permissions/write_sync_settings 

Allows applications to write the sync settings. See WRITE_SYNC_SETTINGS [https://developer.android.com/reference/android/Manifest.permission#WRITE_SYNC_SETTINGS].

---

bool permissions/write_user_dictionary 

Allows an application to write to the user dictionary.

---

Color screen/background_color 

The background color used for the root window. By default it's Color.BLACK.

---

bool screen/edge_to_edge 

If true, this makes the navigation and status bars translucent and allows the application content to extend edge to edge.

Note: You should ensure that none of the application content is occluded by system elements by using the DisplayServer.get_display_safe_area() and DisplayServer.get_display_cutouts() methods.

---

bool screen/immersive_mode 

If true, hides the navigation and status bar. Set DisplayServer.window_set_mode() to change this at runtime.

---

bool screen/support_large 

Indicates whether the application supports larger screen form-factors.

---

bool screen/support_normal 

Indicates whether an application supports the "normal" screen form-factors.

---

bool screen/support_small 

Indicates whether the application supports smaller screen form-factors.

---

bool screen/support_xlarge 

Indicates whether the application supports extra large screen form-factors.

---

bool shader_baker/enabled 

If true, shaders will be compiled and embedded in the application. This option is only supported when using the Forward+ or Mobile renderers.

Note: When exporting as a dedicated server, the shader baker is always disabled since no rendering is performed.

---

Color splash_screen/background_color 

The background color used for the system splash screen window.

If not set, it will fallback to launcher_icons/adaptive_background_432x432.

Note: This is only applied if gradle_build/use_gradle_build is enabled.

---

String splash_screen/branding_image 

System splash screen branding image file. If left empty, no branding image will be used. See splash-screen dimensions [https://developer.android.com/develop/ui/views/launch/splash-screen#dimensions].

Note: Can be used to set an image to be shown at the bottom of the splash screen.

---

bool splash_screen/disable_godot_boot_splash 

If true, Godot's boot splash will not be shown, and the system boot splash will remain visible for a longer time, until the mainloop starts.

---

String splash_screen/icon 

System splash screen icon file. If left empty, it will fall back to launcher_icons/adaptive_foreground_432x432. See splash-screen dimensions [https://developer.android.com/develop/ui/views/launch/splash-screen#dimensions].

Note: You can provide an AnimatedVectorDrawable (AVD) [https://developer.android.com/reference/android/graphics/drawable/AnimatedVectorDrawable] XML. However, the XML file will only be used if gradle_build/use_gradle_build is enabled. If not, it will fall back to launcher_icons/adaptive_background_432x432.

---

bool user_data_backup/allow 

If true, allows the application to participate in the backup and restore infrastructure.

---

int version/code 

Machine-readable application version. This must be incremented for every new release pushed to the Play Store.

---

String version/name 

Application version visible to the user. Falls back to ProjectSettings.application/config/version if left empty.

---

int xr_features/xr_mode 

The extended reality (XR) mode for this application.
# EditorExportPlatformAppleEmbedded

Inherits: EditorExportPlatform < RefCounted < Object

Inherited By: EditorExportPlatformIOS, EditorExportPlatformVisionOS

Base class for the Apple embedded platform exporters (iOS and visionOS).

## Description

The base class for Apple embedded platform exporters. These include iOS and visionOS, but not macOS. See the classes inheriting from this one for more details.

## Tutorials

- Exporting for iOS
- iOS plugins documentation index
# EditorExportPlatformExtension

Inherits: EditorExportPlatform < RefCounted < Object

Base class for custom EditorExportPlatform implementations (plugins).

## Description

External EditorExportPlatform implementations should inherit from this class.

To use EditorExportPlatform, register it using the EditorPlugin.add_export_platform() method first.

## Methods

bool | _can_export(preset: EditorExportPreset, debug: bool) virtual const
void | _cleanup() virtual
Error | _export_pack(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags]) virtual
Error | _export_pack_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray, flags: BitField[DebugFlags]) virtual
Error | _export_project(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags]) virtual required
Error | _export_zip(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags]) virtual
Error | _export_zip_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray, flags: BitField[DebugFlags]) virtual
PackedStringArray | _get_binary_extensions(preset: EditorExportPreset) virtual required const
String | _get_debug_protocol() virtual const
String | _get_device_architecture(device: int) virtual const
bool | _get_export_option_visibility(preset: EditorExportPreset, option: String) virtual const
String | _get_export_option_warning(preset: EditorExportPreset, option: StringName) virtual const
Array[Dictionary] | _get_export_options() virtual const
Texture2D | _get_logo() virtual required const
String | _get_name() virtual required const
Texture2D | _get_option_icon(device: int) virtual const
String | _get_option_label(device: int) virtual const
String | _get_option_tooltip(device: int) virtual const
int | _get_options_count() virtual const
String | _get_options_tooltip() virtual const
String | _get_os_name() virtual required const
PackedStringArray | _get_platform_features() virtual required const
PackedStringArray | _get_preset_features(preset: EditorExportPreset) virtual required const
Texture2D | _get_run_icon() virtual const
bool | _has_valid_export_configuration(preset: EditorExportPreset, debug: bool) virtual required const
bool | _has_valid_project_configuration(preset: EditorExportPreset) virtual required const
void | _initialize() virtual
bool | _is_executable(path: String) virtual const
bool | _poll_export() virtual
Error | _run(preset: EditorExportPreset, device: int, debug_flags: BitField[DebugFlags]) virtual
bool | _should_update_export_options() virtual
String | get_config_error() const
bool | get_config_missing_templates() const
void | set_config_error(error_text: String) const
void | set_config_missing_templates(missing_templates: bool) const

---

## Method Descriptions

bool _can_export(preset: EditorExportPreset, debug: bool) virtual const 

Returns true if the specified preset is valid and can be exported. Use set_config_error() and set_config_missing_templates() to set error details.

Usual implementations call _has_valid_export_configuration() and _has_valid_project_configuration() to determine if exporting is possible.

---

void _cleanup() virtual 

Called by the editor before platform is unregistered.

---

Error _export_pack(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags]) virtual 

Creates a PCK archive at path for the specified preset.

This method is called when "Export PCK/ZIP" button is pressed in the export dialog, with "Export as Patch" disabled, and PCK is selected as a file type.

---

Error _export_pack_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray, flags: BitField[DebugFlags]) virtual 

Creates a patch PCK archive at path for the specified preset, containing only the files that have changed since the last patch.

This method is called when "Export PCK/ZIP" button is pressed in the export dialog, with "Export as Patch" enabled, and PCK is selected as a file type.

Note: The patches provided in patches have already been loaded when this method is called and are merely provided as context. When empty the patches defined in the export preset have been loaded instead.

---

Error _export_project(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags]) virtual required 

Creates a full project at path for the specified preset.

This method is called when "Export" button is pressed in the export dialog.

This method implementation can call EditorExportPlatform.save_pack() or EditorExportPlatform.save_zip() to use default PCK/ZIP export process, or calls EditorExportPlatform.export_project_files() and implement custom callback for processing each exported file.

---

Error _export_zip(preset: EditorExportPreset, debug: bool, path: String, flags: BitField[DebugFlags]) virtual 

Create a ZIP archive at path for the specified preset.

This method is called when "Export PCK/ZIP" button is pressed in the export dialog, with "Export as Patch" disabled, and ZIP is selected as a file type.

---

Error _export_zip_patch(preset: EditorExportPreset, debug: bool, path: String, patches: PackedStringArray, flags: BitField[DebugFlags]) virtual 

Create a ZIP archive at path for the specified preset, containing only the files that have changed since the last patch.

This method is called when "Export PCK/ZIP" button is pressed in the export dialog, with "Export as Patch" enabled, and ZIP is selected as a file type.

Note: The patches provided in patches have already been loaded when this method is called and are merely provided as context. When empty the patches defined in the export preset have been loaded instead.

---

PackedStringArray _get_binary_extensions(preset: EditorExportPreset) virtual required const 

Returns array of supported binary extensions for the full project export.

---

String _get_debug_protocol() virtual const 

Returns protocol used for remote debugging. Default implementation return tcp://.

---

String _get_device_architecture(device: int) virtual const 

Returns device architecture for one-click deploy.

---

bool _get_export_option_visibility(preset: EditorExportPreset, option: String) virtual const 

Validates option and returns visibility for the specified preset. Default implementation return true for all options.

---

String _get_export_option_warning(preset: EditorExportPreset, option: StringName) virtual const 

Validates option and returns warning message for the specified preset. Default implementation return empty string for all options.

---

Array[Dictionary] _get_export_options() virtual const 

Returns a property list, as an Array of dictionaries. Each Dictionary must at least contain the name: StringName and type: Variant.Type entries.

Additionally, the following keys are supported:

- hint: PropertyHint
- hint_string: String
- usage: PropertyUsageFlags
- class_name: StringName
- default_value: Variant, default value of the property.
- update_visibility: bool, if set to true, _get_export_option_visibility() is called for each property when this property is changed.
- required: bool, if set to true, this property warnings are critical, and should be resolved to make export possible. This value is a hint for the _has_valid_export_configuration() implementation, and not used by the engine directly.

See also Object._get_property_list().

---

Texture2D _get_logo() virtual required const 

Returns the platform logo displayed in the export dialog. The logo should be 32×32 pixels, adjusted for the current editor scale (see EditorInterface.get_editor_scale()).

---

String _get_name() virtual required const 

Returns export platform name.

---

Texture2D _get_option_icon(device: int) virtual const 

Returns the item icon for the specified device in the one-click deploy menu. The icon should be 16×16 pixels, adjusted for the current editor scale (see EditorInterface.get_editor_scale()).

---

String _get_option_label(device: int) virtual const 

Returns one-click deploy menu item label for the specified device.

---

String _get_option_tooltip(device: int) virtual const 

Returns one-click deploy menu item tooltip for the specified device.

---

int _get_options_count() virtual const 

Returns the number of devices (or other options) available in the one-click deploy menu.

---

String _get_options_tooltip() virtual const 

Returns tooltip of the one-click deploy menu button.

---

String _get_os_name() virtual required const 

Returns target OS name.

---

PackedStringArray _get_platform_features() virtual required const 

Returns array of platform specific features.

---

PackedStringArray _get_preset_features(preset: EditorExportPreset) virtual required const 

Returns array of platform specific features for the specified preset.

---

Texture2D _get_run_icon() virtual const 

Returns the icon of the one-click deploy menu button. The icon should be 16×16 pixels, adjusted for the current editor scale (see EditorInterface.get_editor_scale()).

---

bool _has_valid_export_configuration(preset: EditorExportPreset, debug: bool) virtual required const 

Returns true if export configuration is valid.

---

bool _has_valid_project_configuration(preset: EditorExportPreset) virtual required const 

Returns true if project configuration is valid.

---

void _initialize() virtual 

Initializes the plugin. Called by the editor when platform is registered.

---

bool _is_executable(path: String) virtual const 

Returns true if specified file is a valid executable (native executable or script) for the target platform.

---

bool _poll_export() virtual 

Returns true if one-click deploy options are changed and editor interface should be updated.

---

Error _run(preset: EditorExportPreset, device: int, debug_flags: BitField[DebugFlags]) virtual 

This method is called when device one-click deploy menu option is selected.

Implementation should export project to a temporary location, upload and run it on the specific device, or perform another action associated with the menu item.

---

bool _should_update_export_options() virtual 

Returns true if export options list is changed and presets should be updated.

---

String get_config_error() const 

Returns current configuration error message text. This method should be called only from the _can_export(), _has_valid_export_configuration(), or _has_valid_project_configuration() implementations.

---

bool get_config_missing_templates() const 

Returns true is export templates are missing from the current configuration. This method should be called only from the _can_export(), _has_valid_export_configuration(), or _has_valid_project_configuration() implementations.

---

void set_config_error(error_text: String) const 

Sets current configuration error message text. This method should be called only from the _can_export(), _has_valid_export_configuration(), or _has_valid_project_configuration() implementations.

---

void set_config_missing_templates(missing_templates: bool) const 

Set to true is export templates are missing from the current configuration. This method should be called only from the _can_export(), _has_valid_export_configuration(), or _has_valid_project_configuration() implementations.
# EditorExportPlatformIOS

Inherits: EditorExportPlatformAppleEmbedded < EditorExportPlatform < RefCounted < Object

Exporter for iOS.

## Tutorials

- Exporting for iOS
- iOS plugins documentation index

## Properties

String | application/additional_plist_content
String | application/app_store_team_id
String | application/bundle_identifier
String | application/code_sign_identity_debug
String | application/code_sign_identity_release
bool | application/delete_old_export_files_unconditionally
int | application/export_method_debug
int | application/export_method_release
bool | application/export_project_only
int | application/icon_interpolation
String | application/min_ios_version
String | application/provisioning_profile_specifier_debug
String | application/provisioning_profile_specifier_release
String | application/provisioning_profile_uuid_debug
String | application/provisioning_profile_uuid_release
String | application/short_version
String | application/signature
int | application/targeted_device_family
String | application/version
bool | architectures/arm64
bool | capabilities/access_wifi
PackedStringArray | capabilities/additional
bool | capabilities/performance_a12
bool | capabilities/performance_gaming_tier
String | custom_template/debug
String | custom_template/release
String | entitlements/additional
bool | entitlements/game_center
bool | entitlements/increased_memory_limit
String | entitlements/push_notifications
String | icons/app_store_1024x1024
String | icons/app_store_1024x1024_dark
String | icons/app_store_1024x1024_tinted
String | icons/icon_1024x1024
String | icons/icon_1024x1024_dark
String | icons/icon_1024x1024_tinted
String | icons/ios_128x128
String | icons/ios_128x128_dark
String | icons/ios_128x128_tinted
String | icons/ios_136x136
String | icons/ios_136x136_dark
String | icons/ios_136x136_tinted
String | icons/ios_192x192
String | icons/ios_192x192_dark
String | icons/ios_192x192_tinted
String | icons/ipad_152x152
String | icons/ipad_152x152_dark
String | icons/ipad_152x152_tinted
String | icons/ipad_167x167
String | icons/ipad_167x167_dark
String | icons/ipad_167x167_tinted
String | icons/iphone_120x120
String | icons/iphone_120x120_dark
String | icons/iphone_120x120_tinted
String | icons/iphone_180x180
String | icons/iphone_180x180_dark
String | icons/iphone_180x180_tinted
String | icons/notification_40x40
String | icons/notification_40x40_dark
String | icons/notification_40x40_tinted
String | icons/notification_60x60
String | icons/notification_60x60_dark
String | icons/notification_60x60_tinted
String | icons/notification_76x76
String | icons/notification_76x76_dark
String | icons/notification_76x76_tinted
String | icons/notification_114x114
String | icons/notification_114x114_dark
String | icons/notification_114x114_tinted
String | icons/settings_58x58
String | icons/settings_58x58_dark
String | icons/settings_58x58_tinted
String | icons/settings_87x87
String | icons/settings_87x87_dark
String | icons/settings_87x87_tinted
String | icons/spotlight_80x80
String | icons/spotlight_80x80_dark
String | icons/spotlight_80x80_tinted
String | icons/spotlight_120x120
String | icons/spotlight_120x120_dark
String | icons/spotlight_120x120_tinted
bool | modules/camera
int | privacy/active_keyboard_access_reasons
String | privacy/camera_usage_description
Dictionary | privacy/camera_usage_description_localized
bool | privacy/collected_data/advertising_data/collected
int | privacy/collected_data/advertising_data/collection_purposes
bool | privacy/collected_data/advertising_data/linked_to_user
bool | privacy/collected_data/advertising_data/used_for_tracking
bool | privacy/collected_data/audio_data/collected
int | privacy/collected_data/audio_data/collection_purposes
bool | privacy/collected_data/audio_data/linked_to_user
bool | privacy/collected_data/audio_data/used_for_tracking
bool | privacy/collected_data/browsing_history/collected
int | privacy/collected_data/browsing_history/collection_purposes
bool | privacy/collected_data/browsing_history/linked_to_user
bool | privacy/collected_data/browsing_history/used_for_tracking
bool | privacy/collected_data/coarse_location/collected
int | privacy/collected_data/coarse_location/collection_purposes
bool | privacy/collected_data/coarse_location/linked_to_user
bool | privacy/collected_data/coarse_location/used_for_tracking
bool | privacy/collected_data/contacts/collected
int | privacy/collected_data/contacts/collection_purposes
bool | privacy/collected_data/contacts/linked_to_user
bool | privacy/collected_data/contacts/used_for_tracking
bool | privacy/collected_data/crash_data/collected
int | privacy/collected_data/crash_data/collection_purposes
bool | privacy/collected_data/crash_data/linked_to_user
bool | privacy/collected_data/crash_data/used_for_tracking
bool | privacy/collected_data/credit_info/collected
int | privacy/collected_data/credit_info/collection_purposes
bool | privacy/collected_data/credit_info/linked_to_user
bool | privacy/collected_data/credit_info/used_for_tracking
bool | privacy/collected_data/customer_support/collected
int | privacy/collected_data/customer_support/collection_purposes
bool | privacy/collected_data/customer_support/linked_to_user
bool | privacy/collected_data/customer_support/used_for_tracking
bool | privacy/collected_data/device_id/collected
int | privacy/collected_data/device_id/collection_purposes
bool | privacy/collected_data/device_id/linked_to_user
bool | privacy/collected_data/device_id/used_for_tracking
bool | privacy/collected_data/email_address/collected
int | privacy/collected_data/email_address/collection_purposes
bool | privacy/collected_data/email_address/linked_to_user
bool | privacy/collected_data/email_address/used_for_tracking
bool | privacy/collected_data/emails_or_text_messages/collected
int | privacy/collected_data/emails_or_text_messages/collection_purposes
bool | privacy/collected_data/emails_or_text_messages/linked_to_user
bool | privacy/collected_data/emails_or_text_messages/used_for_tracking
bool | privacy/collected_data/environment_scanning/collected
int | privacy/collected_data/environment_scanning/collection_purposes
bool | privacy/collected_data/environment_scanning/linked_to_user
bool | privacy/collected_data/environment_scanning/used_for_tracking
bool | privacy/collected_data/fitness/collected
int | privacy/collected_data/fitness/collection_purposes
bool | privacy/collected_data/fitness/linked_to_user
bool | privacy/collected_data/fitness/used_for_tracking
bool | privacy/collected_data/gameplay_content/collected
int | privacy/collected_data/gameplay_content/collection_purposes
bool | privacy/collected_data/gameplay_content/linked_to_user
bool | privacy/collected_data/gameplay_content/used_for_tracking
bool | privacy/collected_data/hands/collected
int | privacy/collected_data/hands/collection_purposes
bool | privacy/collected_data/hands/linked_to_user
bool | privacy/collected_data/hands/used_for_tracking
bool | privacy/collected_data/head/collected
int | privacy/collected_data/head/collection_purposes
bool | privacy/collected_data/head/linked_to_user
bool | privacy/collected_data/head/used_for_tracking
bool | privacy/collected_data/health/collected
int | privacy/collected_data/health/collection_purposes
bool | privacy/collected_data/health/linked_to_user
bool | privacy/collected_data/health/used_for_tracking
bool | privacy/collected_data/name/collected
int | privacy/collected_data/name/collection_purposes
bool | privacy/collected_data/name/linked_to_user
bool | privacy/collected_data/name/used_for_tracking
bool | privacy/collected_data/other_contact_info/collected
int | privacy/collected_data/other_contact_info/collection_purposes
bool | privacy/collected_data/other_contact_info/linked_to_user
bool | privacy/collected_data/other_contact_info/used_for_tracking
bool | privacy/collected_data/other_data_types/collected
int | privacy/collected_data/other_data_types/collection_purposes
bool | privacy/collected_data/other_data_types/linked_to_user
bool | privacy/collected_data/other_data_types/used_for_tracking
bool | privacy/collected_data/other_diagnostic_data/collected
int | privacy/collected_data/other_diagnostic_data/collection_purposes
bool | privacy/collected_data/other_diagnostic_data/linked_to_user
bool | privacy/collected_data/other_diagnostic_data/used_for_tracking
bool | privacy/collected_data/other_financial_info/collected
int | privacy/collected_data/other_financial_info/collection_purposes
bool | privacy/collected_data/other_financial_info/linked_to_user
bool | privacy/collected_data/other_financial_info/used_for_tracking
bool | privacy/collected_data/other_usage_data/collected
int | privacy/collected_data/other_usage_data/collection_purposes
bool | privacy/collected_data/other_usage_data/linked_to_user
bool | privacy/collected_data/other_usage_data/used_for_tracking
bool | privacy/collected_data/other_user_content/collected
int | privacy/collected_data/other_user_content/collection_purposes
bool | privacy/collected_data/other_user_content/linked_to_user
bool | privacy/collected_data/other_user_content/used_for_tracking
bool | privacy/collected_data/payment_info/collected
int | privacy/collected_data/payment_info/collection_purposes
bool | privacy/collected_data/payment_info/linked_to_user
bool | privacy/collected_data/payment_info/used_for_tracking
bool | privacy/collected_data/performance_data/collected
int | privacy/collected_data/performance_data/collection_purposes
bool | privacy/collected_data/performance_data/linked_to_user
bool | privacy/collected_data/performance_data/used_for_tracking
bool | privacy/collected_data/phone_number/collected
int | privacy/collected_data/phone_number/collection_purposes
bool | privacy/collected_data/phone_number/linked_to_user
bool | privacy/collected_data/phone_number/used_for_tracking
bool | privacy/collected_data/photos_or_videos/collected
int | privacy/collected_data/photos_or_videos/collection_purposes
bool | privacy/collected_data/photos_or_videos/linked_to_user
bool | privacy/collected_data/photos_or_videos/used_for_tracking
bool | privacy/collected_data/physical_address/collected
int | privacy/collected_data/physical_address/collection_purposes
bool | privacy/collected_data/physical_address/linked_to_user
bool | privacy/collected_data/physical_address/used_for_tracking
bool | privacy/collected_data/precise_location/collected
int | privacy/collected_data/precise_location/collection_purposes
bool | privacy/collected_data/precise_location/linked_to_user
bool | privacy/collected_data/precise_location/used_for_tracking
bool | privacy/collected_data/product_interaction/collected
int | privacy/collected_data/product_interaction/collection_purposes
bool | privacy/collected_data/product_interaction/linked_to_user
bool | privacy/collected_data/product_interaction/used_for_tracking
bool | privacy/collected_data/purchase_history/collected
int | privacy/collected_data/purchase_history/collection_purposes
bool | privacy/collected_data/purchase_history/linked_to_user
bool | privacy/collected_data/purchase_history/used_for_tracking
bool | privacy/collected_data/search_history/collected
int | privacy/collected_data/search_history/collection_purposes
bool | privacy/collected_data/search_history/linked_to_user
bool | privacy/collected_data/search_history/used_for_tracking
bool | privacy/collected_data/sensitive_info/collected
int | privacy/collected_data/sensitive_info/collection_purposes
bool | privacy/collected_data/sensitive_info/linked_to_user
bool | privacy/collected_data/sensitive_info/used_for_tracking
bool | privacy/collected_data/user_id/collected
int | privacy/collected_data/user_id/collection_purposes
bool | privacy/collected_data/user_id/linked_to_user
bool | privacy/collected_data/user_id/used_for_tracking
int | privacy/disk_space_access_reasons
int | privacy/file_timestamp_access_reasons
String | privacy/microphone_usage_description
Dictionary | privacy/microphone_usage_description_localized
String | privacy/photolibrary_usage_description
Dictionary | privacy/photolibrary_usage_description_localized
int | privacy/system_boot_time_access_reasons
PackedStringArray | privacy/tracking_domains
bool | privacy/tracking_enabled
int | privacy/user_defaults_access_reasons
bool | shader_baker/enabled
Color | storyboard/custom_bg_color
String | storyboard/custom_image@2x
String | storyboard/custom_image@3x
int | storyboard/image_scale_mode
bool | storyboard/use_custom_bg_color
bool | user_data/accessible_from_files_app
bool | user_data/accessible_from_itunes_sharing

---

## Property Descriptions

String application/additional_plist_content 

Additional data added to the root  section of the Info.plist [https://developer.apple.com/documentation/bundleresources/information_property_list] file. The value should be an XML section with pairs of key-value elements, e.g.:

```
key_name
value
```

---

String application/app_store_team_id 

Apple Team ID, unique 10-character string. To locate your Team ID check "Membership details" section in your Apple developer account dashboard, or "Organizational Unit" of your code signing certificate. See Locate your Team ID [https://developer.apple.com/help/account/manage-your-team/locate-your-team-id].

---

String application/bundle_identifier 

Unique application identifier in a reverse-DNS format, can only contain alphanumeric characters (A-Z, a-z, and 0-9), hyphens (-), and periods (.).

---

String application/code_sign_identity_debug 

The "Full Name", "Common Name", or SHA-1 hash of the signing identity used for debug export.

---

String application/code_sign_identity_release 

The "Full Name", "Common Name", or SHA-1 hash of the signing identity used for release export.

---

bool application/delete_old_export_files_unconditionally 

If true, existing "project name" and "project name.xcodeproj" in the export destination directory will be unconditionally deleted during export.

---

int application/export_method_debug 

Application distribution target (debug export).

---

int application/export_method_release 

Application distribution target (release export).

---

bool application/export_project_only 

If true, exports iOS project files without building an XCArchive or .ipa file. If false, exports iOS project files and builds an XCArchive and .ipa file at the same time. When combining Godot with Fastlane or other build pipelines, you may want to set this to true.

---

int application/icon_interpolation 

Interpolation method used to resize application icon.

---

String application/min_ios_version 

Minimum version of iOS required for this application to run in the major.minor.patch or major.minor format, can only contain numeric characters (0-9) and periods (.).

---

String application/provisioning_profile_specifier_debug 

Name of the provisioning profile. Sets Xcode PROVISIONING_PROFILE_SPECIFIER for debug. Used for manual provisioning [https://developer.apple.com/documentation/xcode/build-settings-reference#Provisioning-Profile].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROFILE_SPECIFIER_DEBUG.

---

String application/provisioning_profile_specifier_release 

Name of the provisioning profile. Sets Xcode PROVISIONING_PROFILE_SPECIFIER for release. Used for manual provisioning [https://developer.apple.com/documentation/xcode/build-settings-reference#Provisioning-Profile].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROFILE_SPECIFIER_RELEASE.

---

String application/provisioning_profile_uuid_debug 

UUID of the provisioning profile. If left empty, Xcode will download or create a provisioning profile automatically. See Edit, download, or delete provisioning profiles [https://developer.apple.com/help/account/manage-profiles/edit-download-or-delete-profiles].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROVISIONING_PROFILE_UUID_DEBUG.

---

String application/provisioning_profile_uuid_release 

UUID of the provisioning profile. If left empty, Xcode will download or create a provisioning profile automatically. See Edit, download, or delete provisioning profiles [https://developer.apple.com/help/account/manage-profiles/edit-download-or-delete-profiles].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROVISIONING_PROFILE_UUID_RELEASE.

---

String application/short_version 

Application version visible to the user. Can only contain numeric characters (0-9) and periods (.). Falls back to ProjectSettings.application/config/version if left empty.

Note: This value is used for the Identity > Version value in the generated Xcode project.

---

String application/signature 

A four-character creator code that is specific to the bundle. Optional.

---

int application/targeted_device_family 

Supported device family.

---

String application/version 

Machine-readable application version in the major.minor.patch format. Can only contain numeric characters (0-9) and periods (.). This must be incremented with every new release pushed to the App Store. Falls back to ProjectSettings.application/config/version if left empty.

Note: This value is used for the Identity > Build value in the generated Xcode project.

---

bool architectures/arm64 

If true, arm64 binaries are included into exported project.

---

bool capabilities/access_wifi 

If true, networking features related to Wi-Fi access are enabled. See Required Device Capabilities [https://developer.apple.com/support/required-device-capabilities/].

---

PackedStringArray capabilities/additional 

Additional data added to the UIRequiredDeviceCapabilities array of the Info.plist file.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool capabilities/performance_a12 

Requires the graphics performance and features of the A12 Bionic and later chips (devices supporting all Vulkan renderer features).

Enabling this option limits supported devices to: iPhone XS, iPhone XR, iPad Mini (5th gen.), iPad Air (3rd gen.), iPad (8th gen), and newer.

---

bool capabilities/performance_gaming_tier 

Requires the graphics performance and features of the A17 Pro and later chips.

Enabling this option limits supported devices to: iPhone 15 Pro and newer.

---

String custom_template/debug 

Path to the custom export template. If left empty, default template is used.

---

String custom_template/release 

Path to the custom export template. If left empty, default template is used.

---

String entitlements/additional 

Additional data added to the root  section of the .entitlements [https://developer.apple.com/documentation/bundleresources/entitlements] file. The value should be an XML section with pairs of key-value elements, for example:

```
key_name
value
```

---

bool entitlements/game_center 

If true, allows access to Game Center features. See com.apple.developer.game-center [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_developer_game-center].

---

bool entitlements/increased_memory_limit 

If true, hints that the app might perform better with a higher memory limit. See com.apple.developer.kernel.increased-memory-limit [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_developer_kernel_increased-memory-limit].

---

String entitlements/push_notifications 

Environment for Apple Push Notification service. See aps-environment [https://developer.apple.com/documentation/bundleresources/entitlements/aps-environment].

---

String icons/app_store_1024x1024 

App Store application icon file. If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/app_store_1024x1024_dark 

App Store application icon file, dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/app_store_1024x1024_tinted 

App Store application icon file, tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/icon_1024x1024 

Base application icon used to generate other icons. If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/icon_1024x1024_dark 

Base application icon used to generate other icons, dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/icon_1024x1024_tinted 

Base application icon used to generate other icons, tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_128x128 

iOS application 64x64 icon file (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_128x128_dark 

iOS application 64x64 icon file (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_128x128_tinted 

iOS application 64x64 icon file (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_136x136 

iOS application 68x68 icon file (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_136x136_dark 

iOS application 68x68 icon file (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_136x136_tinted 

iOS application 68x68 icon file (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_192x192 

iOS application 64x64 icon file (3x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_192x192_dark 

iOS application 64x64 icon file (3x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ios_192x192_tinted 

iOS application 64x64 icon file (3x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ipad_152x152 

Home screen application icon file on iPad (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ipad_152x152_dark 

Home screen application icon file on iPad (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ipad_152x152_tinted 

Home screen application icon file on iPad (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ipad_167x167 

Home screen application icon file on iPad (3x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ipad_167x167_dark 

Home screen application icon file on iPad (3x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/ipad_167x167_tinted 

Home screen application icon file on iPad (3x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/iphone_120x120 

Home screen application icon file on iPhone (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/iphone_120x120_dark 

Home screen application icon file on iPhone (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/iphone_120x120_tinted 

Home screen application icon file on iPhone (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/iphone_180x180 

Home screen application icon file on iPhone (3x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/iphone_180x180_dark 

Home screen application icon file on iPhone (3x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/iphone_180x180_tinted 

Home screen application icon file on iPhone (3x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_40x40 

Notification icon file on iPad and iPhone (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_40x40_dark 

Notification icon file on iPad and iPhone (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_40x40_tinted 

Notification icon file on iPad and iPhone (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_60x60 

Notification icon file on iPhone (3x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_60x60_dark 

Notification icon file on iPhone (3x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_60x60_tinted 

Notification icon file on iPhone (3x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_76x76 

Notification icon file on iPad and iPhone (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_76x76_dark 

Notification icon file on iPad and iPhone (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_76x76_tinted 

Notification icon file on iPad and iPhone (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_114x114 

Notification icon file on iPad and iPhone (3x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_114x114_dark 

Notification icon file on iPad and iPhone (3x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/notification_114x114_tinted 

Notification icon file on iPad and iPhone (3x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/settings_58x58 

Application settings icon file on iPad and iPhone (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/settings_58x58_dark 

Application settings icon file on iPad and iPhone (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/settings_58x58_tinted 

Application settings icon file on iPad and iPhone (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/settings_87x87 

Application settings icon file on iPhone (3x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/settings_87x87_dark 

Application settings icon file on iPhone (3x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/settings_87x87_tinted 

Application settings icon file on iPhone (3x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/spotlight_80x80 

Spotlight icon file on iPad and iPhone (2x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/spotlight_80x80_dark 

Spotlight icon file on iPad and iPhone (2x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/spotlight_80x80_tinted 

Spotlight icon file on iPad and iPhone (2x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/spotlight_120x120 

Spotlight icon file on iPad and iPhone (3x DPI). If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/spotlight_120x120_dark 

Spotlight icon file on iPad and iPhone (3x DPI), dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/spotlight_120x120_tinted 

Spotlight icon file on iPad and iPhone (3x DPI), tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

bool modules/camera 

If true, CameraServer module is added to the exported project.

---

int privacy/active_keyboard_access_reasons 

The reasons your app use active keyboard API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

String privacy/camera_usage_description 

A message displayed when requesting access to the device's camera (in English).

---

Dictionary privacy/camera_usage_description_localized 

A message displayed when requesting access to the device's camera (localized).

---

bool privacy/collected_data/advertising_data/collected 

Indicates whether your app collects advertising data.

---

int privacy/collected_data/advertising_data/collection_purposes 

The reasons your app collects advertising data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/advertising_data/linked_to_user 

Indicates whether your app links advertising data to the user's identity.

---

bool privacy/collected_data/advertising_data/used_for_tracking 

Indicates whether your app uses advertising data for tracking.

---

bool privacy/collected_data/audio_data/collected 

Indicates whether your app collects audio data.

---

int privacy/collected_data/audio_data/collection_purposes 

The reasons your app collects audio data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/audio_data/linked_to_user 

Indicates whether your app links audio data to the user's identity.

---

bool privacy/collected_data/audio_data/used_for_tracking 

Indicates whether your app uses audio data for tracking.

---

bool privacy/collected_data/browsing_history/collected 

Indicates whether your app collects browsing history.

---

int privacy/collected_data/browsing_history/collection_purposes 

The reasons your app collects browsing history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/browsing_history/linked_to_user 

Indicates whether your app links browsing history to the user's identity.

---

bool privacy/collected_data/browsing_history/used_for_tracking 

Indicates whether your app uses browsing history for tracking.

---

bool privacy/collected_data/coarse_location/collected 

Indicates whether your app collects coarse location data.

---

int privacy/collected_data/coarse_location/collection_purposes 

The reasons your app collects coarse location data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/coarse_location/linked_to_user 

Indicates whether your app links coarse location data to the user's identity.

---

bool privacy/collected_data/coarse_location/used_for_tracking 

Indicates whether your app uses coarse location data for tracking.

---

bool privacy/collected_data/contacts/collected 

Indicates whether your app collects contacts.

---

int privacy/collected_data/contacts/collection_purposes 

The reasons your app collects contacts. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/contacts/linked_to_user 

Indicates whether your app links contacts to the user's identity.

---

bool privacy/collected_data/contacts/used_for_tracking 

Indicates whether your app uses contacts for tracking.

---

bool privacy/collected_data/crash_data/collected 

Indicates whether your app collects crash data.

---

int privacy/collected_data/crash_data/collection_purposes 

The reasons your app collects crash data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/crash_data/linked_to_user 

Indicates whether your app links crash data to the user's identity.

---

bool privacy/collected_data/crash_data/used_for_tracking 

Indicates whether your app uses crash data for tracking.

---

bool privacy/collected_data/credit_info/collected 

Indicates whether your app collects credit information.

---

int privacy/collected_data/credit_info/collection_purposes 

The reasons your app collects credit information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/credit_info/linked_to_user 

Indicates whether your app links credit information to the user's identity.

---

bool privacy/collected_data/credit_info/used_for_tracking 

Indicates whether your app uses credit information for tracking.

---

bool privacy/collected_data/customer_support/collected 

Indicates whether your app collects customer support data.

---

int privacy/collected_data/customer_support/collection_purposes 

The reasons your app collects customer support data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/customer_support/linked_to_user 

Indicates whether your app links customer support data to the user's identity.

---

bool privacy/collected_data/customer_support/used_for_tracking 

Indicates whether your app uses customer support data for tracking.

---

bool privacy/collected_data/device_id/collected 

Indicates whether your app collects device IDs.

---

int privacy/collected_data/device_id/collection_purposes 

The reasons your app collects device IDs. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/device_id/linked_to_user 

Indicates whether your app links device IDs to the user's identity.

---

bool privacy/collected_data/device_id/used_for_tracking 

Indicates whether your app uses device IDs for tracking.

---

bool privacy/collected_data/email_address/collected 

Indicates whether your app collects email address.

---

int privacy/collected_data/email_address/collection_purposes 

The reasons your app collects email address. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/email_address/linked_to_user 

Indicates whether your app links email address to the user's identity.

---

bool privacy/collected_data/email_address/used_for_tracking 

Indicates whether your app uses email address for tracking.

---

bool privacy/collected_data/emails_or_text_messages/collected 

Indicates whether your app collects emails or text messages.

---

int privacy/collected_data/emails_or_text_messages/collection_purposes 

The reasons your app collects emails or text messages. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/emails_or_text_messages/linked_to_user 

Indicates whether your app links emails or text messages to the user's identity.

---

bool privacy/collected_data/emails_or_text_messages/used_for_tracking 

Indicates whether your app uses emails or text messages for tracking.

---

bool privacy/collected_data/environment_scanning/collected 

Indicates whether your app collects environment scanning data.

---

int privacy/collected_data/environment_scanning/collection_purposes 

The reasons your app collects environment scanning data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/environment_scanning/linked_to_user 

Indicates whether your app links environment scanning data to the user's identity.

---

bool privacy/collected_data/environment_scanning/used_for_tracking 

Indicates whether your app uses environment scanning data for tracking.

---

bool privacy/collected_data/fitness/collected 

Indicates whether your app collects fitness and exercise data.

---

int privacy/collected_data/fitness/collection_purposes 

The reasons your app collects fitness and exercise data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/fitness/linked_to_user 

Indicates whether your app links fitness and exercise data to the user's identity.

---

bool privacy/collected_data/fitness/used_for_tracking 

Indicates whether your app uses fitness and exercise data for tracking.

---

bool privacy/collected_data/gameplay_content/collected 

Indicates whether your app collects gameplay content.

---

int privacy/collected_data/gameplay_content/collection_purposes 

The reasons your app collects gameplay content. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/gameplay_content/linked_to_user 

Indicates whether your app links gameplay content to the user's identity.

---

bool privacy/collected_data/gameplay_content/used_for_tracking 

Indicates whether your app uses gameplay content for tracking.

---

bool privacy/collected_data/hands/collected 

Indicates whether your app collects user's hand structure and hand movements.

---

int privacy/collected_data/hands/collection_purposes 

The reasons your app collects user's hand structure and hand movements. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/hands/linked_to_user 

Indicates whether your app links user's hand structure and hand movements to the user's identity.

---

bool privacy/collected_data/hands/used_for_tracking 

Indicates whether your app uses user's hand structure and hand movements for tracking.

---

bool privacy/collected_data/head/collected 

Indicates whether your app collects user's head movement.

---

int privacy/collected_data/head/collection_purposes 

The reasons your app collects user's head movement. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/head/linked_to_user 

Indicates whether your app links user's head movement to the user's identity.

---

bool privacy/collected_data/head/used_for_tracking 

Indicates whether your app uses user's head movement for tracking.

---

bool privacy/collected_data/health/collected 

Indicates whether your app collects health and medical data.

---

int privacy/collected_data/health/collection_purposes 

The reasons your app collects health and medical data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/health/linked_to_user 

Indicates whether your app links health and medical data to the user's identity.

---

bool privacy/collected_data/health/used_for_tracking 

Indicates whether your app uses health and medical data for tracking.

---

bool privacy/collected_data/name/collected 

Indicates whether your app collects user's name.

---

int privacy/collected_data/name/collection_purposes 

The reasons your app collects user's name. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/name/linked_to_user 

Indicates whether your app links user's name to the user's identity.

---

bool privacy/collected_data/name/used_for_tracking 

Indicates whether your app uses user's name for tracking.

---

bool privacy/collected_data/other_contact_info/collected 

Indicates whether your app collects any other contact information.

---

int privacy/collected_data/other_contact_info/collection_purposes 

The reasons your app collects any other contact information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_contact_info/linked_to_user 

Indicates whether your app links any other contact information to the user's identity.

---

bool privacy/collected_data/other_contact_info/used_for_tracking 

Indicates whether your app uses any other contact information for tracking.

---

bool privacy/collected_data/other_data_types/collected 

Indicates whether your app collects any other data.

---

int privacy/collected_data/other_data_types/collection_purposes 

The reasons your app collects any other data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_data_types/linked_to_user 

Indicates whether your app links any other data to the user's identity.

---

bool privacy/collected_data/other_data_types/used_for_tracking 

Indicates whether your app uses any other data for tracking.

---

bool privacy/collected_data/other_diagnostic_data/collected 

Indicates whether your app collects any other diagnostic data.

---

int privacy/collected_data/other_diagnostic_data/collection_purposes 

The reasons your app collects any other diagnostic data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_diagnostic_data/linked_to_user 

Indicates whether your app links any other diagnostic data to the user's identity.

---

bool privacy/collected_data/other_diagnostic_data/used_for_tracking 

Indicates whether your app uses any other diagnostic data for tracking.

---

bool privacy/collected_data/other_financial_info/collected 

Indicates whether your app collects any other financial information.

---

int privacy/collected_data/other_financial_info/collection_purposes 

The reasons your app collects any other financial information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_financial_info/linked_to_user 

Indicates whether your app links any other financial information to the user's identity.

---

bool privacy/collected_data/other_financial_info/used_for_tracking 

Indicates whether your app uses any other financial information for tracking.

---

bool privacy/collected_data/other_usage_data/collected 

Indicates whether your app collects any other usage data.

---

int privacy/collected_data/other_usage_data/collection_purposes 

The reasons your app collects any other usage data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_usage_data/linked_to_user 

Indicates whether your app links any other usage data to the user's identity.

---

bool privacy/collected_data/other_usage_data/used_for_tracking 

Indicates whether your app uses any other usage data for tracking.

---

bool privacy/collected_data/other_user_content/collected 

Indicates whether your app collects any other user generated content.

---

int privacy/collected_data/other_user_content/collection_purposes 

The reasons your app collects any other user generated content. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_user_content/linked_to_user 

Indicates whether your app links any other user generated content to the user's identity.

---

bool privacy/collected_data/other_user_content/used_for_tracking 

Indicates whether your app uses any other user generated content for tracking.

---

bool privacy/collected_data/payment_info/collected 

Indicates whether your app collects payment information.

---

int privacy/collected_data/payment_info/collection_purposes 

The reasons your app collects payment information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/payment_info/linked_to_user 

Indicates whether your app links payment information to the user's identity.

---

bool privacy/collected_data/payment_info/used_for_tracking 

Indicates whether your app uses payment information for tracking.

---

bool privacy/collected_data/performance_data/collected 

Indicates whether your app collects performance data.

---

int privacy/collected_data/performance_data/collection_purposes 

The reasons your app collects performance data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/performance_data/linked_to_user 

Indicates whether your app links performance data to the user's identity.

---

bool privacy/collected_data/performance_data/used_for_tracking 

Indicates whether your app uses performance data for tracking.

---

bool privacy/collected_data/phone_number/collected 

Indicates whether your app collects phone number.

---

int privacy/collected_data/phone_number/collection_purposes 

The reasons your app collects phone number. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/phone_number/linked_to_user 

Indicates whether your app links phone number to the user's identity.

---

bool privacy/collected_data/phone_number/used_for_tracking 

Indicates whether your app uses phone number for tracking.

---

bool privacy/collected_data/photos_or_videos/collected 

Indicates whether your app collects photos or videos.

---

int privacy/collected_data/photos_or_videos/collection_purposes 

The reasons your app collects photos or videos. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/photos_or_videos/linked_to_user 

Indicates whether your app links photos or videos to the user's identity.

---

bool privacy/collected_data/photos_or_videos/used_for_tracking 

Indicates whether your app uses photos or videos for tracking.

---

bool privacy/collected_data/physical_address/collected 

Indicates whether your app collects physical address.

---

int privacy/collected_data/physical_address/collection_purposes 

The reasons your app collects physical address. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/physical_address/linked_to_user 

Indicates whether your app links physical address to the user's identity.

---

bool privacy/collected_data/physical_address/used_for_tracking 

Indicates whether your app uses physical address for tracking.

---

bool privacy/collected_data/precise_location/collected 

Indicates whether your app collects precise location data.

---

int privacy/collected_data/precise_location/collection_purposes 

The reasons your app collects precise location data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/precise_location/linked_to_user 

Indicates whether your app links precise location data to the user's identity.

---

bool privacy/collected_data/precise_location/used_for_tracking 

Indicates whether your app uses precise location data for tracking.

---

bool privacy/collected_data/product_interaction/collected 

Indicates whether your app collects product interaction data.

---

int privacy/collected_data/product_interaction/collection_purposes 

The reasons your app collects product interaction data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/product_interaction/linked_to_user 

Indicates whether your app links product interaction data to the user's identity.

---

bool privacy/collected_data/product_interaction/used_for_tracking 

Indicates whether your app uses product interaction data for tracking.

---

bool privacy/collected_data/purchase_history/collected 

Indicates whether your app collects purchase history.

---

int privacy/collected_data/purchase_history/collection_purposes 

The reasons your app collects purchase history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/purchase_history/linked_to_user 

Indicates whether your app links purchase history to the user's identity.

---

bool privacy/collected_data/purchase_history/used_for_tracking 

Indicates whether your app uses purchase history for tracking.

---

bool privacy/collected_data/search_history/collected 

Indicates whether your app collects search history.

---

int privacy/collected_data/search_history/collection_purposes 

The reasons your app collects search history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/search_history/linked_to_user 

Indicates whether your app links search history to the user's identity.

---

bool privacy/collected_data/search_history/used_for_tracking 

Indicates whether your app uses search history for tracking.

---

bool privacy/collected_data/sensitive_info/collected 

Indicates whether your app collects sensitive user information.

---

int privacy/collected_data/sensitive_info/collection_purposes 

The reasons your app collects sensitive user information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/sensitive_info/linked_to_user 

Indicates whether your app links sensitive user information to the user's identity.

---

bool privacy/collected_data/sensitive_info/used_for_tracking 

Indicates whether your app uses sensitive user information for tracking.

---

bool privacy/collected_data/user_id/collected 

Indicates whether your app collects user IDs.

---

int privacy/collected_data/user_id/collection_purposes 

The reasons your app collects user IDs. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/user_id/linked_to_user 

Indicates whether your app links user IDs to the user's identity.

---

bool privacy/collected_data/user_id/used_for_tracking 

Indicates whether your app uses user IDs for tracking.

---

int privacy/disk_space_access_reasons 

The reasons your app use free disk space API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

int privacy/file_timestamp_access_reasons 

The reasons your app use file timestamp/metadata API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

String privacy/microphone_usage_description 

A message displayed when requesting access to the device's microphone (in English).

---

Dictionary privacy/microphone_usage_description_localized 

A message displayed when requesting access to the device's microphone (localized).

---

String privacy/photolibrary_usage_description 

A message displayed when requesting access to the user's photo library (in English).

---

Dictionary privacy/photolibrary_usage_description_localized 

A message displayed when requesting access to the user's photo library (localized).

---

int privacy/system_boot_time_access_reasons 

The reasons your app use system boot time / absolute time API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

PackedStringArray privacy/tracking_domains 

The list of internet domains your app connects to that engage in tracking. See Privacy manifest files [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files].

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool privacy/tracking_enabled 

Indicates whether your app uses data for tracking. See Privacy manifest files [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files].

---

int privacy/user_defaults_access_reasons 

The reasons your app use user defaults API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

bool shader_baker/enabled 

If true, shaders will be compiled and embedded in the application. This option is only supported when using the Forward+ or Mobile renderers.

Note: When exporting as a dedicated server, the shader baker is always disabled since no rendering is performed.

---

Color storyboard/custom_bg_color 

A custom background color of the storyboard launch screen.

---

String storyboard/custom_image@2x 

Application launch screen image file (2x DPI). If left empty, it will fallback to ProjectSettings.application/boot_splash/image.

---

String storyboard/custom_image@3x 

Application launch screen image file (3x DPI). If left empty, it will fallback to ProjectSettings.application/boot_splash/image.

---

int storyboard/image_scale_mode 

Launch screen image scaling mode.

---

bool storyboard/use_custom_bg_color 

If true, storyboard/custom_bg_color is used as a launch screen background color, otherwise application/boot_splash/bg_color project setting is used.

---

bool user_data/accessible_from_files_app 

If true, the app "Documents" folder can be accessed via "Files" app. See LSSupportsOpeningDocumentsInPlace [https://developer.apple.com/documentation/bundleresources/information_property_list/lssupportsopeningdocumentsinplace].

---

bool user_data/accessible_from_itunes_sharing 

If true, the app "Documents" folder can be accessed via iTunes file sharing. See UIFileSharingEnabled [https://developer.apple.com/documentation/bundleresources/information_property_list/uifilesharingenabled].
# EditorExportPlatformLinuxBSD

Inherits: EditorExportPlatformPC < EditorExportPlatform < RefCounted < Object

Exporter for Linux/BSD.

## Tutorials

- Exporting for Linux

## Properties

String | binary_format/architecture
bool | binary_format/embed_pck
String | custom_template/debug
String | custom_template/release
int | debug/export_console_wrapper
bool | shader_baker/enabled
String | ssh_remote_deploy/cleanup_script
bool | ssh_remote_deploy/enabled
String | ssh_remote_deploy/extra_args_scp
String | ssh_remote_deploy/extra_args_ssh
String | ssh_remote_deploy/host
String | ssh_remote_deploy/port
String | ssh_remote_deploy/run_script
bool | texture_format/etc2_astc
bool | texture_format/s3tc_bptc

---

## Property Descriptions

String binary_format/architecture 

Application executable architecture.

Supported architectures: x86_32, x86_64, arm64, arm32, rv64, ppc64, and loongarch64.

Official export templates include x86_32, x86_64, arm32, and arm64 binaries only.

---

bool binary_format/embed_pck 

If true, project resources are embedded into the executable.

---

String custom_template/debug 

Path to the custom export template. If left empty, default template is used.

---

String custom_template/release 

Path to the custom export template. If left empty, default template is used.

---

int debug/export_console_wrapper 

If true, a console wrapper is exported alongside the main executable, which allows running the project with enabled console output.

---

bool shader_baker/enabled 

If true, shaders will be compiled and embedded in the application. This option is only supported when using the Forward+ or Mobile renderers.

Note: When exporting as a dedicated server, the shader baker is always disabled since no rendering is performed.

---

String ssh_remote_deploy/cleanup_script 

Script code to execute on the remote host when app is finished.

The following variables can be used in the script:

- {temp_dir} - Path of temporary folder on the remote, used to upload app and scripts to.
- {archive_name} - Name of the ZIP containing uploaded application.
- {exe_name} - Name of application executable.
- {cmd_args} - Array of the command line argument for the application.

---

bool ssh_remote_deploy/enabled 

Enables remote deploy using SSH/SCP.

---

String ssh_remote_deploy/extra_args_scp 

Array of the additional command line arguments passed to the SCP.

---

String ssh_remote_deploy/extra_args_ssh 

Array of the additional command line arguments passed to the SSH.

---

String ssh_remote_deploy/host 

Remote host SSH user name and address, in user@address format.

---

String ssh_remote_deploy/port 

Remote host SSH port number.

---

String ssh_remote_deploy/run_script 

Script code to execute on the remote host when running the app.

The following variables can be used in the script:

- {temp_dir} - Path of temporary folder on the remote, used to upload app and scripts to.
- {archive_name} - Name of the ZIP containing uploaded application.
- {exe_name} - Name of application executable.
- {cmd_args} - Array of the command line argument for the application.

---

bool texture_format/etc2_astc 

If true, project textures are exported in the ETC2/ASTC format.

---

bool texture_format/s3tc_bptc 

If true, project textures are exported in the S3TC/BPTC format.
# EditorExportPlatformMacOS

Inherits: EditorExportPlatform < RefCounted < Object

Exporter for macOS.

## Tutorials

- Exporting for macOS
- Running Godot apps on macOS

## Properties

String | application/additional_plist_content
String | application/app_category
String | application/bundle_identifier
String | application/copyright
Dictionary | application/copyright_localized
int | application/export_angle
String | application/icon
int | application/icon_interpolation
String | application/liquid_glass_icon
String | application/min_macos_version_arm64
String | application/min_macos_version_x86_64
String | application/short_version
String | application/signature
String | application/version
String | binary_format/architecture
String | codesign/apple_team_id
String | codesign/certificate_file
String | codesign/certificate_password
int | codesign/codesign
PackedStringArray | codesign/custom_options
String | codesign/entitlements/additional
bool | codesign/entitlements/address_book
bool | codesign/entitlements/allow_dyld_environment_variables
bool | codesign/entitlements/allow_jit_code_execution
bool | codesign/entitlements/allow_unsigned_executable_memory
bool | codesign/entitlements/app_sandbox/device_bluetooth
bool | codesign/entitlements/app_sandbox/device_usb
bool | codesign/entitlements/app_sandbox/enabled
int | codesign/entitlements/app_sandbox/files_downloads
int | codesign/entitlements/app_sandbox/files_movies
int | codesign/entitlements/app_sandbox/files_music
int | codesign/entitlements/app_sandbox/files_pictures
int | codesign/entitlements/app_sandbox/files_user_selected
Array | codesign/entitlements/app_sandbox/helper_executables
bool | codesign/entitlements/app_sandbox/network_client
bool | codesign/entitlements/app_sandbox/network_server
bool | codesign/entitlements/apple_events
bool | codesign/entitlements/audio_input
bool | codesign/entitlements/calendars
bool | codesign/entitlements/camera
String | codesign/entitlements/custom_file
bool | codesign/entitlements/debugging
bool | codesign/entitlements/disable_library_validation
bool | codesign/entitlements/location
bool | codesign/entitlements/photos_library
String | codesign/identity
String | codesign/installer_identity
String | codesign/provisioning_profile
String | custom_template/debug
String | custom_template/release
int | debug/export_console_wrapper
bool | display/high_res
int | export/distribution_type
String | notarization/api_key
String | notarization/api_key_id
String | notarization/api_uuid
String | notarization/apple_id_name
String | notarization/apple_id_password
int | notarization/notarization
String | privacy/address_book_usage_description
Dictionary | privacy/address_book_usage_description_localized
String | privacy/calendar_usage_description
Dictionary | privacy/calendar_usage_description_localized
String | privacy/camera_usage_description
Dictionary | privacy/camera_usage_description_localized
bool | privacy/collected_data/advertising_data/collected
int | privacy/collected_data/advertising_data/collection_purposes
bool | privacy/collected_data/advertising_data/linked_to_user
bool | privacy/collected_data/advertising_data/used_for_tracking
bool | privacy/collected_data/audio_data/collected
int | privacy/collected_data/audio_data/collection_purposes
bool | privacy/collected_data/audio_data/linked_to_user
bool | privacy/collected_data/audio_data/used_for_tracking
bool | privacy/collected_data/browsing_history/collected
int | privacy/collected_data/browsing_history/collection_purposes
bool | privacy/collected_data/browsing_history/linked_to_user
bool | privacy/collected_data/browsing_history/used_for_tracking
bool | privacy/collected_data/coarse_location/collected
int | privacy/collected_data/coarse_location/collection_purposes
bool | privacy/collected_data/coarse_location/linked_to_user
bool | privacy/collected_data/coarse_location/used_for_tracking
bool | privacy/collected_data/contacts/collected
int | privacy/collected_data/contacts/collection_purposes
bool | privacy/collected_data/contacts/linked_to_user
bool | privacy/collected_data/contacts/used_for_tracking
bool | privacy/collected_data/crash_data/collected
int | privacy/collected_data/crash_data/collection_purposes
bool | privacy/collected_data/crash_data/linked_to_user
bool | privacy/collected_data/crash_data/used_for_tracking
bool | privacy/collected_data/credit_info/collected
int | privacy/collected_data/credit_info/collection_purposes
bool | privacy/collected_data/credit_info/linked_to_user
bool | privacy/collected_data/credit_info/used_for_tracking
bool | privacy/collected_data/customer_support/collected
int | privacy/collected_data/customer_support/collection_purposes
bool | privacy/collected_data/customer_support/linked_to_user
bool | privacy/collected_data/customer_support/used_for_tracking
bool | privacy/collected_data/device_id/collected
int | privacy/collected_data/device_id/collection_purposes
bool | privacy/collected_data/device_id/linked_to_user
bool | privacy/collected_data/device_id/used_for_tracking
bool | privacy/collected_data/email_address/collected
int | privacy/collected_data/email_address/collection_purposes
bool | privacy/collected_data/email_address/linked_to_user
bool | privacy/collected_data/email_address/used_for_tracking
bool | privacy/collected_data/emails_or_text_messages/collected
int | privacy/collected_data/emails_or_text_messages/collection_purposes
bool | privacy/collected_data/emails_or_text_messages/linked_to_user
bool | privacy/collected_data/emails_or_text_messages/used_for_tracking
bool | privacy/collected_data/environment_scanning/collected
int | privacy/collected_data/environment_scanning/collection_purposes
bool | privacy/collected_data/environment_scanning/linked_to_user
bool | privacy/collected_data/environment_scanning/used_for_tracking
bool | privacy/collected_data/fitness/collected
int | privacy/collected_data/fitness/collection_purposes
bool | privacy/collected_data/fitness/linked_to_user
bool | privacy/collected_data/fitness/used_for_tracking
bool | privacy/collected_data/gameplay_content/collected
int | privacy/collected_data/gameplay_content/collection_purposes
bool | privacy/collected_data/gameplay_content/linked_to_user
bool | privacy/collected_data/gameplay_content/used_for_tracking
bool | privacy/collected_data/hands/collected
int | privacy/collected_data/hands/collection_purposes
bool | privacy/collected_data/hands/linked_to_user
bool | privacy/collected_data/hands/used_for_tracking
bool | privacy/collected_data/head/collected
int | privacy/collected_data/head/collection_purposes
bool | privacy/collected_data/head/linked_to_user
bool | privacy/collected_data/head/used_for_tracking
bool | privacy/collected_data/health/collected
int | privacy/collected_data/health/collection_purposes
bool | privacy/collected_data/health/linked_to_user
bool | privacy/collected_data/health/used_for_tracking
bool | privacy/collected_data/name/collected
int | privacy/collected_data/name/collection_purposes
bool | privacy/collected_data/name/linked_to_user
bool | privacy/collected_data/name/used_for_tracking
bool | privacy/collected_data/other_contact_info/collected
int | privacy/collected_data/other_contact_info/collection_purposes
bool | privacy/collected_data/other_contact_info/linked_to_user
bool | privacy/collected_data/other_contact_info/used_for_tracking
bool | privacy/collected_data/other_data_types/collected
int | privacy/collected_data/other_data_types/collection_purposes
bool | privacy/collected_data/other_data_types/linked_to_user
bool | privacy/collected_data/other_data_types/used_for_tracking
bool | privacy/collected_data/other_diagnostic_data/collected
int | privacy/collected_data/other_diagnostic_data/collection_purposes
bool | privacy/collected_data/other_diagnostic_data/linked_to_user
bool | privacy/collected_data/other_diagnostic_data/used_for_tracking
bool | privacy/collected_data/other_financial_info/collected
int | privacy/collected_data/other_financial_info/collection_purposes
bool | privacy/collected_data/other_financial_info/linked_to_user
bool | privacy/collected_data/other_financial_info/used_for_tracking
bool | privacy/collected_data/other_usage_data/collected
int | privacy/collected_data/other_usage_data/collection_purposes
bool | privacy/collected_data/other_usage_data/linked_to_user
bool | privacy/collected_data/other_usage_data/used_for_tracking
bool | privacy/collected_data/other_user_content/collected
int | privacy/collected_data/other_user_content/collection_purposes
bool | privacy/collected_data/other_user_content/linked_to_user
bool | privacy/collected_data/other_user_content/used_for_tracking
bool | privacy/collected_data/payment_info/collected
int | privacy/collected_data/payment_info/collection_purposes
bool | privacy/collected_data/payment_info/linked_to_user
bool | privacy/collected_data/payment_info/used_for_tracking
bool | privacy/collected_data/performance_data/collected
int | privacy/collected_data/performance_data/collection_purposes
bool | privacy/collected_data/performance_data/linked_to_user
bool | privacy/collected_data/performance_data/used_for_tracking
bool | privacy/collected_data/phone_number/collected
int | privacy/collected_data/phone_number/collection_purposes
bool | privacy/collected_data/phone_number/linked_to_user
bool | privacy/collected_data/phone_number/used_for_tracking
bool | privacy/collected_data/photos_or_videos/collected
int | privacy/collected_data/photos_or_videos/collection_purposes
bool | privacy/collected_data/photos_or_videos/linked_to_user
bool | privacy/collected_data/photos_or_videos/used_for_tracking
bool | privacy/collected_data/physical_address/collected
int | privacy/collected_data/physical_address/collection_purposes
bool | privacy/collected_data/physical_address/linked_to_user
bool | privacy/collected_data/physical_address/used_for_tracking
bool | privacy/collected_data/precise_location/collected
int | privacy/collected_data/precise_location/collection_purposes
bool | privacy/collected_data/precise_location/linked_to_user
bool | privacy/collected_data/precise_location/used_for_tracking
bool | privacy/collected_data/product_interaction/collected
int | privacy/collected_data/product_interaction/collection_purposes
bool | privacy/collected_data/product_interaction/linked_to_user
bool | privacy/collected_data/product_interaction/used_for_tracking
bool | privacy/collected_data/purchase_history/collected
int | privacy/collected_data/purchase_history/collection_purposes
bool | privacy/collected_data/purchase_history/linked_to_user
bool | privacy/collected_data/purchase_history/used_for_tracking
bool | privacy/collected_data/search_history/collected
int | privacy/collected_data/search_history/collection_purposes
bool | privacy/collected_data/search_history/linked_to_user
bool | privacy/collected_data/search_history/used_for_tracking
bool | privacy/collected_data/sensitive_info/collected
int | privacy/collected_data/sensitive_info/collection_purposes
bool | privacy/collected_data/sensitive_info/linked_to_user
bool | privacy/collected_data/sensitive_info/used_for_tracking
bool | privacy/collected_data/user_id/collected
int | privacy/collected_data/user_id/collection_purposes
bool | privacy/collected_data/user_id/linked_to_user
bool | privacy/collected_data/user_id/used_for_tracking
String | privacy/desktop_folder_usage_description
Dictionary | privacy/desktop_folder_usage_description_localized
String | privacy/documents_folder_usage_description
Dictionary | privacy/documents_folder_usage_description_localized
String | privacy/downloads_folder_usage_description
Dictionary | privacy/downloads_folder_usage_description_localized
String | privacy/location_usage_description
Dictionary | privacy/location_usage_description_localized
String | privacy/microphone_usage_description
Dictionary | privacy/microphone_usage_description_localized
String | privacy/network_volumes_usage_description
Dictionary | privacy/network_volumes_usage_description_localized
String | privacy/photos_library_usage_description
Dictionary | privacy/photos_library_usage_description_localized
String | privacy/removable_volumes_usage_description
Dictionary | privacy/removable_volumes_usage_description_localized
PackedStringArray | privacy/tracking_domains
bool | privacy/tracking_enabled
bool | shader_baker/enabled
String | ssh_remote_deploy/cleanup_script
bool | ssh_remote_deploy/enabled
String | ssh_remote_deploy/extra_args_scp
String | ssh_remote_deploy/extra_args_ssh
String | ssh_remote_deploy/host
String | ssh_remote_deploy/port
String | ssh_remote_deploy/run_script
String | xcode/platform_build
String | xcode/sdk_build
String | xcode/sdk_name
String | xcode/sdk_version
String | xcode/xcode_build
String | xcode/xcode_version

---

## Property Descriptions

String application/additional_plist_content 

Additional data added to the root  section of the Info.plist [https://developer.apple.com/documentation/bundleresources/information_property_list] file. The value should be an XML section with pairs of key-value elements, e.g.:

```
key_name
value
```

---

String application/app_category 

Application category for the App Store.

---

String application/bundle_identifier 

Unique application identifier in a reverse-DNS format, can only contain alphanumeric characters (A-Z, a-z, and 0-9), hyphens (-), and periods (.).

---

String application/copyright 

Copyright notice for the bundle visible to the user (in English).

---

Dictionary application/copyright_localized 

Copyright notice for the bundle visible to the user (localized).

---

int application/export_angle 

If set to 1, ANGLE libraries are exported with the exported application. If set to 0, ANGLE libraries are exported only if ProjectSettings.rendering/gl_compatibility/driver is set to "opengl3_angle".

---

String application/icon 

Application icon file. If left empty, it will fallback to ProjectSettings.application/config/macos_native_icon, and then to ProjectSettings.application/config/icon.

---

int application/icon_interpolation 

Interpolation method used to resize application icon.

---

String application/liquid_glass_icon 

macOS 26 Liquid Glass icon source file. Use Icon Composer [https://developer.apple.com/icon-composer/] to create Liquid Glass icons.

Note: Supported when exporting from macOS only, Xcode 26+ required.

Note: Liquid Glass icons are supported on macOS 26 only, use application/icon to set the icon for older macOS versions.

---

String application/min_macos_version_arm64 

Minimum version of macOS required for this application to run on Apple Silicon Macs, in the major.minor.patch or major.minor format, can only contain numeric characters (0-9) and periods (.).

---

String application/min_macos_version_x86_64 

Minimum version of macOS required for this application to run on Intel Macs, in the major.minor.patch or major.minor format, can only contain numeric characters (0-9) and periods (.).

---

String application/short_version 

Application version visible to the user. Can only contain numeric characters (0-9) and periods (.). Falls back to ProjectSettings.application/config/version if left empty.

Note: This value is used for the Identity > Version value in the generated Xcode project.

---

String application/signature 

A four-character creator code that is specific to the bundle. Optional.

---

String application/version 

Machine-readable application version in the major.minor.patch format. Can only contain numeric characters (0-9) and periods (.). This must be incremented with every new release pushed to the App Store. Falls back to ProjectSettings.application/config/version if left empty.

Note: This value is used for the Identity > Build value in the generated Xcode project.

---

String binary_format/architecture 

Application executable architecture.

Supported architectures: x86_64, arm64, and universal (x86_64 + arm64).

Official export templates include universal binaries only.

---

String codesign/apple_team_id 

Apple Team ID, unique 10-character string. To locate your Team ID check "Membership details" section in your Apple developer account dashboard, or "Organizational Unit" of your code signing certificate. See Locate your Team ID [https://developer.apple.com/help/account/manage-your-team/locate-your-team-id].

---

String codesign/certificate_file 

PKCS #12 certificate file used to sign .app bundle.

Can be overridden with the environment variable GODOT_MACOS_CODESIGN_CERTIFICATE_FILE.

---

String codesign/certificate_password 

Password for the certificate file used to sign .app bundle.

Can be overridden with the environment variable GODOT_MACOS_CODESIGN_CERTIFICATE_PASSWORD.

---

int codesign/codesign 

Tool to use for code signing.

---

PackedStringArray codesign/custom_options 

Array of the additional command line arguments passed to the code signing tool.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

String codesign/entitlements/additional 

Additional data added to the root  section of the .entitlements [https://developer.apple.com/documentation/bundleresources/entitlements] file. The value should be an XML section with pairs of key-value elements, for example:

```
key_name
value
```

---

bool codesign/entitlements/address_book 

Enable to allow access to contacts in the user's address book, if it's enabled you should also provide usage message in the privacy/address_book_usage_description option. See com.apple.security.personal-information.addressbook [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_personal-information_addressbook].

---

bool codesign/entitlements/allow_dyld_environment_variables 

Allows app to use dynamic linker environment variables to inject code. If you are using add-ons with dynamic or self-modifying native code, enable them according to the add-on documentation. See com.apple.security.cs.allow-dyld-environment-variables [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_cs_allow-dyld-environment-variables].

---

bool codesign/entitlements/allow_jit_code_execution 

Allows creating writable and executable memory for JIT code. If you are using add-ons with dynamic or self-modifying native code, enable them according to the add-on documentation. See com.apple.security.cs.allow-jit [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_cs_allow-jit].

---

bool codesign/entitlements/allow_unsigned_executable_memory 

Allows creating writable and executable memory without JIT restrictions. If you are using add-ons with dynamic or self-modifying native code, enable them according to the add-on documentation. See com.apple.security.cs.allow-unsigned-executable-memory [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_cs_allow-unsigned-executable-memory].

---

bool codesign/entitlements/app_sandbox/device_bluetooth 

Enable to allow app to interact with Bluetooth devices. This entitlement is required to use wireless controllers. See com.apple.security.device.bluetooth [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_device_bluetooth].

---

bool codesign/entitlements/app_sandbox/device_usb 

Enable to allow app to interact with USB devices. This entitlement is required to use wired controllers. See com.apple.security.device.usb [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_device_usb].

---

bool codesign/entitlements/app_sandbox/enabled 

Enables App Sandbox. The App Sandbox restricts access to user data, networking, and devices. Sandboxed apps can't access most of the file system, can't use custom file dialogs and execute binaries outside the .app bundle. See App Sandbox [https://developer.apple.com/documentation/security/app_sandbox].

Note: To distribute an app through the App Store, you must enable the App Sandbox.

---

int codesign/entitlements/app_sandbox/files_downloads 

Allows read or write access to the user's "Downloads" folder. See com.apple.security.files.downloads.read-write [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_files_downloads_read-write].

---

int codesign/entitlements/app_sandbox/files_movies 

Allows read or write access to the user's "Movies" folder. See com.apple.security.files.movies.read-write [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_assets_movies_read-write].

---

int codesign/entitlements/app_sandbox/files_music 

Allows read or write access to the user's "Music" folder. See com.apple.security.files.music.read-write [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_assets_music_read-write].

---

int codesign/entitlements/app_sandbox/files_pictures 

Allows read or write access to the user's "Pictures" folder. See com.apple.security.files.pictures.read-write [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_assets_pictures_read-write].

---

int codesign/entitlements/app_sandbox/files_user_selected 

Allows read or write access to the locations the user has selected using a native file dialog. See com.apple.security.files.user-selected.read-write [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_files_user-selected_read-write].

---

Array codesign/entitlements/app_sandbox/helper_executables 

List of helper executables to embedded to the app bundle. Sandboxed app are limited to execute only these executable. See Embedding a command-line tool in a sandboxed app [https://developer.apple.com/documentation/xcode/embedding-a-helper-tool-in-a-sandboxed-app].

---

bool codesign/entitlements/app_sandbox/network_client 

Enable to allow app to establish outgoing network connections. See com.apple.security.network.client [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_network_client].

---

bool codesign/entitlements/app_sandbox/network_server 

Enable to allow app to listen for incoming network connections. See com.apple.security.network.server [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_network_server].

---

bool codesign/entitlements/apple_events 

Enable to allow app to send Apple events to other apps. See com.apple.security.automation.apple-events [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_automation_apple-events].

---

bool codesign/entitlements/audio_input 

Enable if you need to use the microphone or other audio input sources, if it's enabled you should also provide usage message in the privacy/microphone_usage_description option. See com.apple.security.device.audio-input [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_device_audio-input].

---

bool codesign/entitlements/calendars 

Enable to allow access to the user's calendar, if it's enabled you should also provide usage message in the privacy/calendar_usage_description option. See com.apple.security.personal-information.calendars [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_personal-information_calendars].

---

bool codesign/entitlements/camera 

Enable if you need to use the camera, if it's enabled you should also provide usage message in the privacy/camera_usage_description option. See com.apple.security.device.camera [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_device_camera].

---

String codesign/entitlements/custom_file 

Custom entitlements .plist file, if specified the rest of entitlements in the export config are ignored.

---

bool codesign/entitlements/debugging 

You can temporarily enable this entitlement to use native debugger (GDB, LLDB) with the exported app. This entitlement should be disabled for production export. See Embedding a command-line tool in a sandboxed app [https://developer.apple.com/documentation/xcode/embedding-a-helper-tool-in-a-sandboxed-app].

---

bool codesign/entitlements/disable_library_validation 

Allows app to load arbitrary libraries and frameworks (not signed with the same Team ID as the main executable or by Apple). Enable it if you are using GDExtension add-ons or ad-hoc signing, or want to support user-provided external add-ons. See com.apple.security.cs.disable-library-validation [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_cs_disable-library-validation].

---

bool codesign/entitlements/location 

Enable if you need to use location information from Location Services, if it's enabled you should also provide usage message in the privacy/location_usage_description option. See com.apple.security.personal-information.location [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_personal-information_location].

---

bool codesign/entitlements/photos_library 

Enable to allow access to the user's Photos library, if it's enabled you should also provide usage message in the privacy/photos_library_usage_description option. See com.apple.security.personal-information.photos-library [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_security_personal-information_photos-library].

---

String codesign/identity 

The "Full Name", "Common Name" or SHA-1 hash of the signing identity used to sign .app bundle.

---

String codesign/installer_identity 

The "Full Name", "Common Name" or SHA-1 hash of the signing identity used to sign .pkg installer package for App Store distribution, use 3rd Party Mac Developer Installer: Name. identity.

---

String codesign/provisioning_profile 

Provisioning profile file downloaded from Apple developer account dashboard. See Edit, download, or delete provisioning profiles [https://developer.apple.com/help/account/manage-profiles/edit-download-or-delete-profiles].

Can be overridden with the environment variable GODOT_MACOS_CODESIGN_PROVISIONING_PROFILE.

---

String custom_template/debug 

Path to the custom export template. If left empty, default template is used.

---

String custom_template/release 

Path to the custom export template. If left empty, default template is used.

---

int debug/export_console_wrapper 

If enabled, a wrapper that can be used to run the application with console output is created alongside the exported application.

---

bool display/high_res 

If true, the application is rendered at native display resolution, otherwise it is always rendered at loDPI resolution and upscaled by OS when required.

---

int export/distribution_type 

Application distribution target.

---

String notarization/api_key 

Apple App Store Connect API issuer key file.

Can be overridden with the environment variable GODOT_MACOS_NOTARIZATION_API_KEY.

---

String notarization/api_key_id 

Apple App Store Connect API issuer key ID.

Can be overridden with the environment variable GODOT_MACOS_NOTARIZATION_API_KEY_ID.

---

String notarization/api_uuid 

Apple App Store Connect API issuer UUID.

Can be overridden with the environment variable GODOT_MACOS_NOTARIZATION_API_UUID.

---

String notarization/apple_id_name 

Apple ID account name (email address).

Can be overridden with the environment variable GODOT_MACOS_NOTARIZATION_APPLE_ID_NAME.

---

String notarization/apple_id_password 

Apple ID app-specific password.

Can be overridden with the environment variable GODOT_MACOS_NOTARIZATION_APPLE_ID_PASSWORD.

---

int notarization/notarization 

Tool to use for notarization.

---

String privacy/address_book_usage_description 

A message displayed when requesting access to the user's contacts (in English).

---

Dictionary privacy/address_book_usage_description_localized 

A message displayed when requesting access to the user's contacts (localized).

---

String privacy/calendar_usage_description 

A message displayed when requesting access to the user's calendar data (in English).

---

Dictionary privacy/calendar_usage_description_localized 

A message displayed when requesting access to the user's calendar data (localized).

---

String privacy/camera_usage_description 

A message displayed when requesting access to the device's camera (in English).

---

Dictionary privacy/camera_usage_description_localized 

A message displayed when requesting access to the device's camera (localized).

---

bool privacy/collected_data/advertising_data/collected 

Indicates whether your app collects advertising data.

---

int privacy/collected_data/advertising_data/collection_purposes 

The reasons your app collects advertising data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/advertising_data/linked_to_user 

Indicates whether your app links advertising data to the user's identity.

---

bool privacy/collected_data/advertising_data/used_for_tracking 

Indicates whether your app uses advertising data for tracking.

---

bool privacy/collected_data/audio_data/collected 

Indicates whether your app collects audio data.

---

int privacy/collected_data/audio_data/collection_purposes 

The reasons your app collects audio data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/audio_data/linked_to_user 

Indicates whether your app links audio data to the user's identity.

---

bool privacy/collected_data/audio_data/used_for_tracking 

Indicates whether your app uses audio data for tracking.

---

bool privacy/collected_data/browsing_history/collected 

Indicates whether your app collects browsing history.

---

int privacy/collected_data/browsing_history/collection_purposes 

The reasons your app collects browsing history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/browsing_history/linked_to_user 

Indicates whether your app links browsing history to the user's identity.

---

bool privacy/collected_data/browsing_history/used_for_tracking 

Indicates whether your app uses browsing history for tracking.

---

bool privacy/collected_data/coarse_location/collected 

Indicates whether your app collects coarse location data.

---

int privacy/collected_data/coarse_location/collection_purposes 

The reasons your app collects coarse location data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/coarse_location/linked_to_user 

Indicates whether your app links coarse location data to the user's identity.

---

bool privacy/collected_data/coarse_location/used_for_tracking 

Indicates whether your app uses coarse location data for tracking.

---

bool privacy/collected_data/contacts/collected 

Indicates whether your app collects contacts.

---

int privacy/collected_data/contacts/collection_purposes 

The reasons your app collects contacts. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/contacts/linked_to_user 

Indicates whether your app links contacts to the user's identity.

---

bool privacy/collected_data/contacts/used_for_tracking 

Indicates whether your app uses contacts for tracking.

---

bool privacy/collected_data/crash_data/collected 

Indicates whether your app collects crash data.

---

int privacy/collected_data/crash_data/collection_purposes 

The reasons your app collects crash data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/crash_data/linked_to_user 

Indicates whether your app links crash data to the user's identity.

---

bool privacy/collected_data/crash_data/used_for_tracking 

Indicates whether your app uses crash data for tracking.

---

bool privacy/collected_data/credit_info/collected 

Indicates whether your app collects credit information.

---

int privacy/collected_data/credit_info/collection_purposes 

The reasons your app collects credit information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/credit_info/linked_to_user 

Indicates whether your app links credit information to the user's identity.

---

bool privacy/collected_data/credit_info/used_for_tracking 

Indicates whether your app uses credit information for tracking.

---

bool privacy/collected_data/customer_support/collected 

Indicates whether your app collects customer support data.

---

int privacy/collected_data/customer_support/collection_purposes 

The reasons your app collects customer support data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/customer_support/linked_to_user 

Indicates whether your app links customer support data to the user's identity.

---

bool privacy/collected_data/customer_support/used_for_tracking 

Indicates whether your app uses customer support data for tracking.

---

bool privacy/collected_data/device_id/collected 

Indicates whether your app collects device IDs.

---

int privacy/collected_data/device_id/collection_purposes 

The reasons your app collects device IDs. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/device_id/linked_to_user 

Indicates whether your app links device IDs to the user's identity.

---

bool privacy/collected_data/device_id/used_for_tracking 

Indicates whether your app uses device IDs for tracking.

---

bool privacy/collected_data/email_address/collected 

Indicates whether your app collects email address.

---

int privacy/collected_data/email_address/collection_purposes 

The reasons your app collects email address. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/email_address/linked_to_user 

Indicates whether your app links email address to the user's identity.

---

bool privacy/collected_data/email_address/used_for_tracking 

Indicates whether your app uses email address for tracking.

---

bool privacy/collected_data/emails_or_text_messages/collected 

Indicates whether your app collects emails or text messages.

---

int privacy/collected_data/emails_or_text_messages/collection_purposes 

The reasons your app collects emails or text messages. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/emails_or_text_messages/linked_to_user 

Indicates whether your app links emails or text messages to the user's identity.

---

bool privacy/collected_data/emails_or_text_messages/used_for_tracking 

Indicates whether your app uses emails or text messages for tracking.

---

bool privacy/collected_data/environment_scanning/collected 

Indicates whether your app collects environment scanning data.

---

int privacy/collected_data/environment_scanning/collection_purposes 

The reasons your app collects environment scanning data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/environment_scanning/linked_to_user 

Indicates whether your app links environment scanning data to the user's identity.

---

bool privacy/collected_data/environment_scanning/used_for_tracking 

Indicates whether your app uses environment scanning data for tracking.

---

bool privacy/collected_data/fitness/collected 

Indicates whether your app collects fitness and exercise data.

---

int privacy/collected_data/fitness/collection_purposes 

The reasons your app collects fitness and exercise data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/fitness/linked_to_user 

Indicates whether your app links fitness and exercise data to the user's identity.

---

bool privacy/collected_data/fitness/used_for_tracking 

Indicates whether your app uses fitness and exercise data for tracking.

---

bool privacy/collected_data/gameplay_content/collected 

Indicates whether your app collects gameplay content.

---

int privacy/collected_data/gameplay_content/collection_purposes 

The reasons your app collects gameplay content. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/gameplay_content/linked_to_user 

Indicates whether your app links gameplay content to the user's identity.

---

bool privacy/collected_data/gameplay_content/used_for_tracking 

Indicates whether your app uses gameplay content for tracking.

---

bool privacy/collected_data/hands/collected 

Indicates whether your app collects user's hand structure and hand movements.

---

int privacy/collected_data/hands/collection_purposes 

The reasons your app collects user's hand structure and hand movements. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/hands/linked_to_user 

Indicates whether your app links user's hand structure and hand movements to the user's identity.

---

bool privacy/collected_data/hands/used_for_tracking 

Indicates whether your app uses user's hand structure and hand movements for tracking.

---

bool privacy/collected_data/head/collected 

Indicates whether your app collects user's head movement.

---

int privacy/collected_data/head/collection_purposes 

The reasons your app collects user's head movement. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/head/linked_to_user 

Indicates whether your app links user's head movement to the user's identity.

---

bool privacy/collected_data/head/used_for_tracking 

Indicates whether your app uses user's head movement for tracking.

---

bool privacy/collected_data/health/collected 

Indicates whether your app collects health and medical data.

---

int privacy/collected_data/health/collection_purposes 

The reasons your app collects health and medical data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/health/linked_to_user 

Indicates whether your app links health and medical data to the user's identity.

---

bool privacy/collected_data/health/used_for_tracking 

Indicates whether your app uses health and medical data for tracking.

---

bool privacy/collected_data/name/collected 

Indicates whether your app collects user's name.

---

int privacy/collected_data/name/collection_purposes 

The reasons your app collects user's name. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/name/linked_to_user 

Indicates whether your app links user's name to the user's identity.

---

bool privacy/collected_data/name/used_for_tracking 

Indicates whether your app uses user's name for tracking.

---

bool privacy/collected_data/other_contact_info/collected 

Indicates whether your app collects any other contact information.

---

int privacy/collected_data/other_contact_info/collection_purposes 

The reasons your app collects any other contact information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_contact_info/linked_to_user 

Indicates whether your app links any other contact information to the user's identity.

---

bool privacy/collected_data/other_contact_info/used_for_tracking 

Indicates whether your app uses any other contact information for tracking.

---

bool privacy/collected_data/other_data_types/collected 

Indicates whether your app collects any other data.

---

int privacy/collected_data/other_data_types/collection_purposes 

The reasons your app collects any other data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_data_types/linked_to_user 

Indicates whether your app links any other data to the user's identity.

---

bool privacy/collected_data/other_data_types/used_for_tracking 

Indicates whether your app uses any other data for tracking.

---

bool privacy/collected_data/other_diagnostic_data/collected 

Indicates whether your app collects any other diagnostic data.

---

int privacy/collected_data/other_diagnostic_data/collection_purposes 

The reasons your app collects any other diagnostic data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_diagnostic_data/linked_to_user 

Indicates whether your app links any other diagnostic data to the user's identity.

---

bool privacy/collected_data/other_diagnostic_data/used_for_tracking 

Indicates whether your app uses any other diagnostic data for tracking.

---

bool privacy/collected_data/other_financial_info/collected 

Indicates whether your app collects any other financial information.

---

int privacy/collected_data/other_financial_info/collection_purposes 

The reasons your app collects any other financial information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_financial_info/linked_to_user 

Indicates whether your app links any other financial information to the user's identity.

---

bool privacy/collected_data/other_financial_info/used_for_tracking 

Indicates whether your app uses any other financial information for tracking.

---

bool privacy/collected_data/other_usage_data/collected 

Indicates whether your app collects any other usage data.

---

int privacy/collected_data/other_usage_data/collection_purposes 

The reasons your app collects any other usage data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_usage_data/linked_to_user 

Indicates whether your app links any other usage data to the user's identity.

---

bool privacy/collected_data/other_usage_data/used_for_tracking 

Indicates whether your app uses any other usage data for tracking.

---

bool privacy/collected_data/other_user_content/collected 

Indicates whether your app collects any other user generated content.

---

int privacy/collected_data/other_user_content/collection_purposes 

The reasons your app collects any other user generated content. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_user_content/linked_to_user 

Indicates whether your app links any other user generated content to the user's identity.

---

bool privacy/collected_data/other_user_content/used_for_tracking 

Indicates whether your app uses any other user generated content for tracking.

---

bool privacy/collected_data/payment_info/collected 

Indicates whether your app collects payment information.

---

int privacy/collected_data/payment_info/collection_purposes 

The reasons your app collects payment information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/payment_info/linked_to_user 

Indicates whether your app links payment information to the user's identity.

---

bool privacy/collected_data/payment_info/used_for_tracking 

Indicates whether your app uses payment information for tracking.

---

bool privacy/collected_data/performance_data/collected 

Indicates whether your app collects performance data.

---

int privacy/collected_data/performance_data/collection_purposes 

The reasons your app collects performance data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/performance_data/linked_to_user 

Indicates whether your app links performance data to the user's identity.

---

bool privacy/collected_data/performance_data/used_for_tracking 

Indicates whether your app uses performance data for tracking.

---

bool privacy/collected_data/phone_number/collected 

Indicates whether your app collects phone number.

---

int privacy/collected_data/phone_number/collection_purposes 

The reasons your app collects phone number. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/phone_number/linked_to_user 

Indicates whether your app links phone number to the user's identity.

---

bool privacy/collected_data/phone_number/used_for_tracking 

Indicates whether your app uses phone number for tracking.

---

bool privacy/collected_data/photos_or_videos/collected 

Indicates whether your app collects photos or videos.

---

int privacy/collected_data/photos_or_videos/collection_purposes 

The reasons your app collects photos or videos. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/photos_or_videos/linked_to_user 

Indicates whether your app links photos or videos to the user's identity.

---

bool privacy/collected_data/photos_or_videos/used_for_tracking 

Indicates whether your app uses photos or videos for tracking.

---

bool privacy/collected_data/physical_address/collected 

Indicates whether your app collects physical address.

---

int privacy/collected_data/physical_address/collection_purposes 

The reasons your app collects physical address. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/physical_address/linked_to_user 

Indicates whether your app links physical address to the user's identity.

---

bool privacy/collected_data/physical_address/used_for_tracking 

Indicates whether your app uses physical address for tracking.

---

bool privacy/collected_data/precise_location/collected 

Indicates whether your app collects precise location data.

---

int privacy/collected_data/precise_location/collection_purposes 

The reasons your app collects precise location data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/precise_location/linked_to_user 

Indicates whether your app links precise location data to the user's identity.

---

bool privacy/collected_data/precise_location/used_for_tracking 

Indicates whether your app uses precise location data for tracking.

---

bool privacy/collected_data/product_interaction/collected 

Indicates whether your app collects product interaction data.

---

int privacy/collected_data/product_interaction/collection_purposes 

The reasons your app collects product interaction data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/product_interaction/linked_to_user 

Indicates whether your app links product interaction data to the user's identity.

---

bool privacy/collected_data/product_interaction/used_for_tracking 

Indicates whether your app uses product interaction data for tracking.

---

bool privacy/collected_data/purchase_history/collected 

Indicates whether your app collects purchase history.

---

int privacy/collected_data/purchase_history/collection_purposes 

The reasons your app collects purchase history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/purchase_history/linked_to_user 

Indicates whether your app links purchase history to the user's identity.

---

bool privacy/collected_data/purchase_history/used_for_tracking 

Indicates whether your app uses purchase history for tracking.

---

bool privacy/collected_data/search_history/collected 

Indicates whether your app collects search history.

---

int privacy/collected_data/search_history/collection_purposes 

The reasons your app collects search history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/search_history/linked_to_user 

Indicates whether your app links search history to the user's identity.

---

bool privacy/collected_data/search_history/used_for_tracking 

Indicates whether your app uses search history for tracking.

---

bool privacy/collected_data/sensitive_info/collected 

Indicates whether your app collects sensitive user information.

---

int privacy/collected_data/sensitive_info/collection_purposes 

The reasons your app collects sensitive user information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/sensitive_info/linked_to_user 

Indicates whether your app links sensitive user information to the user's identity.

---

bool privacy/collected_data/sensitive_info/used_for_tracking 

Indicates whether your app uses sensitive user information for tracking.

---

bool privacy/collected_data/user_id/collected 

Indicates whether your app collects user IDs.

---

int privacy/collected_data/user_id/collection_purposes 

The reasons your app collects user IDs. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/user_id/linked_to_user 

Indicates whether your app links user IDs to the user's identity.

---

bool privacy/collected_data/user_id/used_for_tracking 

Indicates whether your app uses user IDs for tracking.

---

String privacy/desktop_folder_usage_description 

A message displayed when requesting access to the user's "Desktop" folder (in English).

---

Dictionary privacy/desktop_folder_usage_description_localized 

A message displayed when requesting access to the user's "Desktop" folder (localized).

---

String privacy/documents_folder_usage_description 

A message displayed when requesting access to the user's "Documents" folder (in English).

---

Dictionary privacy/documents_folder_usage_description_localized 

A message displayed when requesting access to the user's "Documents" folder (localized).

---

String privacy/downloads_folder_usage_description 

A message displayed when requesting access to the user's "Downloads" folder (in English).

---

Dictionary privacy/downloads_folder_usage_description_localized 

A message displayed when requesting access to the user's "Downloads" folder (localized).

---

String privacy/location_usage_description 

A message displayed when requesting access to the user's location information (in English).

---

Dictionary privacy/location_usage_description_localized 

A message displayed when requesting access to the user's location information (localized).

---

String privacy/microphone_usage_description 

A message displayed when requesting access to the device's microphone (in English).

---

Dictionary privacy/microphone_usage_description_localized 

A message displayed when requesting access to the device's microphone (localized).

---

String privacy/network_volumes_usage_description 

A message displayed when requesting access to the user's network drives (in English).

---

Dictionary privacy/network_volumes_usage_description_localized 

A message displayed when requesting access to the user's network drives (localized).

---

String privacy/photos_library_usage_description 

A message displayed when requesting access to the user's photo library (in English).

---

Dictionary privacy/photos_library_usage_description_localized 

A message displayed when requesting access to the user's photo library (localized).

---

String privacy/removable_volumes_usage_description 

A message displayed when requesting access to the user's removable drives (in English).

---

Dictionary privacy/removable_volumes_usage_description_localized 

A message displayed when requesting access to the user's removable drives (localized).

---

PackedStringArray privacy/tracking_domains 

The list of internet domains your app connects to that engage in tracking. See Privacy manifest files [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files].

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool privacy/tracking_enabled 

Indicates whether your app uses data for tracking. See Privacy manifest files [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files].

---

bool shader_baker/enabled 

If true, shaders will be compiled and embedded in the application. This option is only supported when using the Forward+ or Mobile renderers.

Note: When exporting as a dedicated server, the shader baker is always disabled since no rendering is performed.

---

String ssh_remote_deploy/cleanup_script 

Script code to execute on the remote host when app is finished.

The following variables can be used in the script:

- {temp_dir} - Path of temporary folder on the remote, used to upload app and scripts to.
- {archive_name} - Name of the ZIP containing uploaded application.
- {exe_name} - Name of application executable.
- {cmd_args} - Array of the command line argument for the application.

---

bool ssh_remote_deploy/enabled 

Enables remote deploy using SSH/SCP.

---

String ssh_remote_deploy/extra_args_scp 

Array of the additional command line arguments passed to the SCP.

---

String ssh_remote_deploy/extra_args_ssh 

Array of the additional command line arguments passed to the SSH.

---

String ssh_remote_deploy/host 

Remote host SSH user name and address, in user@address format.

---

String ssh_remote_deploy/port 

Remote host SSH port number.

---

String ssh_remote_deploy/run_script 

Script code to execute on the remote host when running the app.

The following variables can be used in the script:

- {temp_dir} - Path of temporary folder on the remote, used to upload app and scripts to.
- {archive_name} - Name of the ZIP containing uploaded application.
- {exe_name} - Name of application executable.
- {cmd_args} - Array of the command line argument for the application.

---

String xcode/platform_build 

macOS build number used to build application executable.

---

String xcode/sdk_build 

macOS SDK build number used to build application executable.

---

String xcode/sdk_name 

macOS SDK name used to build application executable.

---

String xcode/sdk_version 

macOS SDK version used to build application executable in the major.minor format.

---

String xcode/xcode_build 

Xcode build number used to build application executable.

---

String xcode/xcode_version 

Xcode version used to build application executable.
# EditorExportPlatformPC

Inherits: EditorExportPlatform < RefCounted < Object

Inherited By: EditorExportPlatformLinuxBSD, EditorExportPlatformWindows

Base class for the desktop platform exporter (Windows and Linux/BSD).

## Description

The base class for the desktop platform exporters. These include Windows and Linux/BSD, but not macOS. See the classes inheriting from this one for more details.

## Tutorials

- Exporting for Windows
- Exporting for Linux
# EditorExportPlatformVisionOS

Inherits: EditorExportPlatformAppleEmbedded < EditorExportPlatform < RefCounted < Object

Exporter for visionOS.

## Tutorials

- Exporting for iOS
- iOS plugins documentation index

## Properties

String | application/additional_plist_content
String | application/app_store_team_id
String | application/bundle_identifier
String | application/code_sign_identity_debug
String | application/code_sign_identity_release
bool | application/delete_old_export_files_unconditionally
int | application/export_method_debug
int | application/export_method_release
bool | application/export_project_only
int | application/icon_interpolation
String | application/min_visionos_version
String | application/provisioning_profile_specifier_debug
String | application/provisioning_profile_specifier_release
String | application/provisioning_profile_uuid_debug
String | application/provisioning_profile_uuid_release
String | application/short_version
String | application/signature
String | application/version
bool | architectures/arm64
bool | capabilities/access_wifi
PackedStringArray | capabilities/additional
bool | capabilities/performance_a12
bool | capabilities/performance_gaming_tier
String | custom_template/debug
String | custom_template/release
String | entitlements/additional
bool | entitlements/game_center
bool | entitlements/increased_memory_limit
String | entitlements/push_notifications
String | icons/icon_1024x1024
String | icons/icon_1024x1024_dark
String | icons/icon_1024x1024_tinted
bool | modules/camera
int | privacy/active_keyboard_access_reasons
String | privacy/camera_usage_description
Dictionary | privacy/camera_usage_description_localized
bool | privacy/collected_data/advertising_data/collected
int | privacy/collected_data/advertising_data/collection_purposes
bool | privacy/collected_data/advertising_data/linked_to_user
bool | privacy/collected_data/advertising_data/used_for_tracking
bool | privacy/collected_data/audio_data/collected
int | privacy/collected_data/audio_data/collection_purposes
bool | privacy/collected_data/audio_data/linked_to_user
bool | privacy/collected_data/audio_data/used_for_tracking
bool | privacy/collected_data/browsing_history/collected
int | privacy/collected_data/browsing_history/collection_purposes
bool | privacy/collected_data/browsing_history/linked_to_user
bool | privacy/collected_data/browsing_history/used_for_tracking
bool | privacy/collected_data/coarse_location/collected
int | privacy/collected_data/coarse_location/collection_purposes
bool | privacy/collected_data/coarse_location/linked_to_user
bool | privacy/collected_data/coarse_location/used_for_tracking
bool | privacy/collected_data/contacts/collected
int | privacy/collected_data/contacts/collection_purposes
bool | privacy/collected_data/contacts/linked_to_user
bool | privacy/collected_data/contacts/used_for_tracking
bool | privacy/collected_data/crash_data/collected
int | privacy/collected_data/crash_data/collection_purposes
bool | privacy/collected_data/crash_data/linked_to_user
bool | privacy/collected_data/crash_data/used_for_tracking
bool | privacy/collected_data/credit_info/collected
int | privacy/collected_data/credit_info/collection_purposes
bool | privacy/collected_data/credit_info/linked_to_user
bool | privacy/collected_data/credit_info/used_for_tracking
bool | privacy/collected_data/customer_support/collected
int | privacy/collected_data/customer_support/collection_purposes
bool | privacy/collected_data/customer_support/linked_to_user
bool | privacy/collected_data/customer_support/used_for_tracking
bool | privacy/collected_data/device_id/collected
int | privacy/collected_data/device_id/collection_purposes
bool | privacy/collected_data/device_id/linked_to_user
bool | privacy/collected_data/device_id/used_for_tracking
bool | privacy/collected_data/email_address/collected
int | privacy/collected_data/email_address/collection_purposes
bool | privacy/collected_data/email_address/linked_to_user
bool | privacy/collected_data/email_address/used_for_tracking
bool | privacy/collected_data/emails_or_text_messages/collected
int | privacy/collected_data/emails_or_text_messages/collection_purposes
bool | privacy/collected_data/emails_or_text_messages/linked_to_user
bool | privacy/collected_data/emails_or_text_messages/used_for_tracking
bool | privacy/collected_data/environment_scanning/collected
int | privacy/collected_data/environment_scanning/collection_purposes
bool | privacy/collected_data/environment_scanning/linked_to_user
bool | privacy/collected_data/environment_scanning/used_for_tracking
bool | privacy/collected_data/fitness/collected
int | privacy/collected_data/fitness/collection_purposes
bool | privacy/collected_data/fitness/linked_to_user
bool | privacy/collected_data/fitness/used_for_tracking
bool | privacy/collected_data/gameplay_content/collected
int | privacy/collected_data/gameplay_content/collection_purposes
bool | privacy/collected_data/gameplay_content/linked_to_user
bool | privacy/collected_data/gameplay_content/used_for_tracking
bool | privacy/collected_data/hands/collected
int | privacy/collected_data/hands/collection_purposes
bool | privacy/collected_data/hands/linked_to_user
bool | privacy/collected_data/hands/used_for_tracking
bool | privacy/collected_data/head/collected
int | privacy/collected_data/head/collection_purposes
bool | privacy/collected_data/head/linked_to_user
bool | privacy/collected_data/head/used_for_tracking
bool | privacy/collected_data/health/collected
int | privacy/collected_data/health/collection_purposes
bool | privacy/collected_data/health/linked_to_user
bool | privacy/collected_data/health/used_for_tracking
bool | privacy/collected_data/name/collected
int | privacy/collected_data/name/collection_purposes
bool | privacy/collected_data/name/linked_to_user
bool | privacy/collected_data/name/used_for_tracking
bool | privacy/collected_data/other_contact_info/collected
int | privacy/collected_data/other_contact_info/collection_purposes
bool | privacy/collected_data/other_contact_info/linked_to_user
bool | privacy/collected_data/other_contact_info/used_for_tracking
bool | privacy/collected_data/other_data_types/collected
int | privacy/collected_data/other_data_types/collection_purposes
bool | privacy/collected_data/other_data_types/linked_to_user
bool | privacy/collected_data/other_data_types/used_for_tracking
bool | privacy/collected_data/other_diagnostic_data/collected
int | privacy/collected_data/other_diagnostic_data/collection_purposes
bool | privacy/collected_data/other_diagnostic_data/linked_to_user
bool | privacy/collected_data/other_diagnostic_data/used_for_tracking
bool | privacy/collected_data/other_financial_info/collected
int | privacy/collected_data/other_financial_info/collection_purposes
bool | privacy/collected_data/other_financial_info/linked_to_user
bool | privacy/collected_data/other_financial_info/used_for_tracking
bool | privacy/collected_data/other_usage_data/collected
int | privacy/collected_data/other_usage_data/collection_purposes
bool | privacy/collected_data/other_usage_data/linked_to_user
bool | privacy/collected_data/other_usage_data/used_for_tracking
bool | privacy/collected_data/other_user_content/collected
int | privacy/collected_data/other_user_content/collection_purposes
bool | privacy/collected_data/other_user_content/linked_to_user
bool | privacy/collected_data/other_user_content/used_for_tracking
bool | privacy/collected_data/payment_info/collected
int | privacy/collected_data/payment_info/collection_purposes
bool | privacy/collected_data/payment_info/linked_to_user
bool | privacy/collected_data/payment_info/used_for_tracking
bool | privacy/collected_data/performance_data/collected
int | privacy/collected_data/performance_data/collection_purposes
bool | privacy/collected_data/performance_data/linked_to_user
bool | privacy/collected_data/performance_data/used_for_tracking
bool | privacy/collected_data/phone_number/collected
int | privacy/collected_data/phone_number/collection_purposes
bool | privacy/collected_data/phone_number/linked_to_user
bool | privacy/collected_data/phone_number/used_for_tracking
bool | privacy/collected_data/photos_or_videos/collected
int | privacy/collected_data/photos_or_videos/collection_purposes
bool | privacy/collected_data/photos_or_videos/linked_to_user
bool | privacy/collected_data/photos_or_videos/used_for_tracking
bool | privacy/collected_data/physical_address/collected
int | privacy/collected_data/physical_address/collection_purposes
bool | privacy/collected_data/physical_address/linked_to_user
bool | privacy/collected_data/physical_address/used_for_tracking
bool | privacy/collected_data/precise_location/collected
int | privacy/collected_data/precise_location/collection_purposes
bool | privacy/collected_data/precise_location/linked_to_user
bool | privacy/collected_data/precise_location/used_for_tracking
bool | privacy/collected_data/product_interaction/collected
int | privacy/collected_data/product_interaction/collection_purposes
bool | privacy/collected_data/product_interaction/linked_to_user
bool | privacy/collected_data/product_interaction/used_for_tracking
bool | privacy/collected_data/purchase_history/collected
int | privacy/collected_data/purchase_history/collection_purposes
bool | privacy/collected_data/purchase_history/linked_to_user
bool | privacy/collected_data/purchase_history/used_for_tracking
bool | privacy/collected_data/search_history/collected
int | privacy/collected_data/search_history/collection_purposes
bool | privacy/collected_data/search_history/linked_to_user
bool | privacy/collected_data/search_history/used_for_tracking
bool | privacy/collected_data/sensitive_info/collected
int | privacy/collected_data/sensitive_info/collection_purposes
bool | privacy/collected_data/sensitive_info/linked_to_user
bool | privacy/collected_data/sensitive_info/used_for_tracking
bool | privacy/collected_data/user_id/collected
int | privacy/collected_data/user_id/collection_purposes
bool | privacy/collected_data/user_id/linked_to_user
bool | privacy/collected_data/user_id/used_for_tracking
int | privacy/disk_space_access_reasons
int | privacy/file_timestamp_access_reasons
String | privacy/microphone_usage_description
Dictionary | privacy/microphone_usage_description_localized
String | privacy/photolibrary_usage_description
Dictionary | privacy/photolibrary_usage_description_localized
int | privacy/system_boot_time_access_reasons
PackedStringArray | privacy/tracking_domains
bool | privacy/tracking_enabled
int | privacy/user_defaults_access_reasons
bool | shader_baker/enabled
bool | user_data/accessible_from_files_app
bool | user_data/accessible_from_itunes_sharing

---

## Property Descriptions

String application/additional_plist_content 

Additional data added to the root  section of the Info.plist [https://developer.apple.com/documentation/bundleresources/information_property_list] file. The value should be an XML section with pairs of key-value elements, e.g.:

```
key_name
value
```

---

String application/app_store_team_id 

Apple Team ID, unique 10-character string. To locate your Team ID check "Membership details" section in your Apple developer account dashboard, or "Organizational Unit" of your code signing certificate. See Locate your Team ID [https://developer.apple.com/help/account/manage-your-team/locate-your-team-id].

---

String application/bundle_identifier 

Unique application identifier in a reverse-DNS format, can only contain alphanumeric characters (A-Z, a-z, and 0-9), hyphens (-), and periods (.).

---

String application/code_sign_identity_debug 

The "Full Name", "Common Name" or SHA-1 hash of the signing identity used for debug export.

---

String application/code_sign_identity_release 

The "Full Name", "Common Name" or SHA-1 hash of the signing identity used for release export.

---

bool application/delete_old_export_files_unconditionally 

If true, existing "project name" and "project name.xcodeproj" in the export destination directory will be unconditionally deleted during export.

---

int application/export_method_debug 

Application distribution target (debug export).

---

int application/export_method_release 

Application distribution target (release export).

---

bool application/export_project_only 

If true, exports iOS project files without building an XCArchive or .ipa file. If false, exports iOS project files and builds an XCArchive and .ipa file at the same time. When combining Godot with Fastlane or other build pipelines, you may want to set this to true.

---

int application/icon_interpolation 

Interpolation method used to resize application icon.

---

String application/min_visionos_version 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String application/provisioning_profile_specifier_debug 

Name of the provisioning profile. Sets XCode PROVISIONING_PROFILE_SPECIFIER for debug. Used for manual provisioning [https://developer.apple.com/documentation/xcode/build-settings-reference#Provisioning-Profile].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROFILE_SPECIFIER_DEBUG.

---

String application/provisioning_profile_specifier_release 

Name of the provisioning profile. Sets XCode PROVISIONING_PROFILE_SPECIFIER for release. Used for manual provisioning [https://developer.apple.com/documentation/xcode/build-settings-reference#Provisioning-Profile].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROFILE_SPECIFIER_RELEASE.

---

String application/provisioning_profile_uuid_debug 

UUID of the provisioning profile. If left empty, Xcode will download or create a provisioning profile automatically. See Edit, download, or delete provisioning profiles [https://developer.apple.com/help/account/manage-profiles/edit-download-or-delete-profiles].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROVISIONING_PROFILE_UUID_DEBUG.

---

String application/provisioning_profile_uuid_release 

UUID of the provisioning profile. If left empty, Xcode will download or create a provisioning profile automatically. See Edit, download, or delete provisioning profiles [https://developer.apple.com/help/account/manage-profiles/edit-download-or-delete-profiles].

Can be overridden with the environment variable GODOT_APPLE_PLATFORM_PROVISIONING_PROFILE_UUID_RELEASE.

---

String application/short_version 

Application version visible to the user. Can only contain numeric characters (0-9) and periods (.). Falls back to ProjectSettings.application/config/version if left empty.

Note: This value is used for the Identity > Version value in the generated Xcode project.

---

String application/signature 

A four-character creator code that is specific to the bundle. Optional.

---

String application/version 

Machine-readable application version in the major.minor.patch format. Can only contain numeric characters (0-9) and periods (.). This must be incremented with every new release pushed to the App Store. Falls back to ProjectSettings.application/config/version if left empty.

Note: This value is used for the Identity > Build value in the generated Xcode project.

---

bool architectures/arm64 

If true, arm64 binaries are included into exported project.

---

bool capabilities/access_wifi 

If true, networking features related to Wi-Fi access are enabled. See Required Device Capabilities [https://developer.apple.com/support/required-device-capabilities/].

---

PackedStringArray capabilities/additional 

Additional data added to the UIRequiredDeviceCapabilities array of the Info.plist file.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool capabilities/performance_a12 

Requires the graphics performance and features of the A12 Bionic and later chips (devices supporting all Vulkan renderer features).

Enabling this option limits supported devices to: iPhone XS, iPhone XR, iPad Mini (5th gen.), iPad Air (3rd gen.), iPad (8th gen) and newer.

---

bool capabilities/performance_gaming_tier 

Requires the graphics performance and features of the A17 Pro and later chips.

Enabling this option limits supported devices to: iPhone 15 Pro and newer.

---

String custom_template/debug 

Path to the custom export template. If left empty, default template is used.

---

String custom_template/release 

Path to the custom export template. If left empty, default template is used.

---

String entitlements/additional 

Additional data added to the root  section of the .entitlements [https://developer.apple.com/documentation/bundleresources/entitlements] file. The value should be an XML section with pairs of key-value elements, for example:

```
key_name
value
```

---

bool entitlements/game_center 

If true, allows access to Game Center features. See com.apple.developer.game-center [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_developer_game-center].

---

bool entitlements/increased_memory_limit 

If true, hints that the app might perform better with a higher memory limit. See com.apple.developer.kernel.increased-memory-limit [https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_developer_kernel_increased-memory-limit].

---

String entitlements/push_notifications 

Environment for Apple Push Notification service. See aps-environment [https://developer.apple.com/documentation/bundleresources/entitlements/aps-environment].

---

String icons/icon_1024x1024 

Base application icon used to generate other icons. If left empty, it will fallback to ProjectSettings.application/config/icon. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/icon_1024x1024_dark 

Base application icon used to generate other icons, dark version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

String icons/icon_1024x1024_tinted 

Base application icon used to generate other icons, tinted version. See App icons [https://developer.apple.com/design/human-interface-guidelines/foundations/app-icons].

---

bool modules/camera 

If true, CameraServer module is added to the exported project.

---

int privacy/active_keyboard_access_reasons 

The reasons your app use active keyboard API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

String privacy/camera_usage_description 

A message displayed when requesting access to the device's camera (in English).

---

Dictionary privacy/camera_usage_description_localized 

A message displayed when requesting access to the device's camera (localized).

---

bool privacy/collected_data/advertising_data/collected 

Indicates whether your app collects advertising data.

---

int privacy/collected_data/advertising_data/collection_purposes 

The reasons your app collects advertising data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/advertising_data/linked_to_user 

Indicates whether your app links advertising data to the user's identity.

---

bool privacy/collected_data/advertising_data/used_for_tracking 

Indicates whether your app uses advertising data for tracking.

---

bool privacy/collected_data/audio_data/collected 

Indicates whether your app collects audio data.

---

int privacy/collected_data/audio_data/collection_purposes 

The reasons your app collects audio data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/audio_data/linked_to_user 

Indicates whether your app links audio data to the user's identity.

---

bool privacy/collected_data/audio_data/used_for_tracking 

Indicates whether your app uses audio data for tracking.

---

bool privacy/collected_data/browsing_history/collected 

Indicates whether your app collects browsing history.

---

int privacy/collected_data/browsing_history/collection_purposes 

The reasons your app collects browsing history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/browsing_history/linked_to_user 

Indicates whether your app links browsing history to the user's identity.

---

bool privacy/collected_data/browsing_history/used_for_tracking 

Indicates whether your app uses browsing history for tracking.

---

bool privacy/collected_data/coarse_location/collected 

Indicates whether your app collects coarse location data.

---

int privacy/collected_data/coarse_location/collection_purposes 

The reasons your app collects coarse location data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/coarse_location/linked_to_user 

Indicates whether your app links coarse location data to the user's identity.

---

bool privacy/collected_data/coarse_location/used_for_tracking 

Indicates whether your app uses coarse location data for tracking.

---

bool privacy/collected_data/contacts/collected 

Indicates whether your app collects contacts.

---

int privacy/collected_data/contacts/collection_purposes 

The reasons your app collects contacts. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/contacts/linked_to_user 

Indicates whether your app links contacts to the user's identity.

---

bool privacy/collected_data/contacts/used_for_tracking 

Indicates whether your app uses contacts for tracking.

---

bool privacy/collected_data/crash_data/collected 

Indicates whether your app collects crash data.

---

int privacy/collected_data/crash_data/collection_purposes 

The reasons your app collects crash data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/crash_data/linked_to_user 

Indicates whether your app links crash data to the user's identity.

---

bool privacy/collected_data/crash_data/used_for_tracking 

Indicates whether your app uses crash data for tracking.

---

bool privacy/collected_data/credit_info/collected 

Indicates whether your app collects credit information.

---

int privacy/collected_data/credit_info/collection_purposes 

The reasons your app collects credit information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/credit_info/linked_to_user 

Indicates whether your app links credit information to the user's identity.

---

bool privacy/collected_data/credit_info/used_for_tracking 

Indicates whether your app uses credit information for tracking.

---

bool privacy/collected_data/customer_support/collected 

Indicates whether your app collects customer support data.

---

int privacy/collected_data/customer_support/collection_purposes 

The reasons your app collects customer support data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/customer_support/linked_to_user 

Indicates whether your app links customer support data to the user's identity.

---

bool privacy/collected_data/customer_support/used_for_tracking 

Indicates whether your app uses customer support data for tracking.

---

bool privacy/collected_data/device_id/collected 

Indicates whether your app collects device IDs.

---

int privacy/collected_data/device_id/collection_purposes 

The reasons your app collects device IDs. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/device_id/linked_to_user 

Indicates whether your app links device IDs to the user's identity.

---

bool privacy/collected_data/device_id/used_for_tracking 

Indicates whether your app uses device IDs for tracking.

---

bool privacy/collected_data/email_address/collected 

Indicates whether your app collects email address.

---

int privacy/collected_data/email_address/collection_purposes 

The reasons your app collects email address. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/email_address/linked_to_user 

Indicates whether your app links email address to the user's identity.

---

bool privacy/collected_data/email_address/used_for_tracking 

Indicates whether your app uses email address for tracking.

---

bool privacy/collected_data/emails_or_text_messages/collected 

Indicates whether your app collects emails or text messages.

---

int privacy/collected_data/emails_or_text_messages/collection_purposes 

The reasons your app collects emails or text messages. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/emails_or_text_messages/linked_to_user 

Indicates whether your app links emails or text messages to the user's identity.

---

bool privacy/collected_data/emails_or_text_messages/used_for_tracking 

Indicates whether your app uses emails or text messages for tracking.

---

bool privacy/collected_data/environment_scanning/collected 

Indicates whether your app collects environment scanning data.

---

int privacy/collected_data/environment_scanning/collection_purposes 

The reasons your app collects environment scanning data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/environment_scanning/linked_to_user 

Indicates whether your app links environment scanning data to the user's identity.

---

bool privacy/collected_data/environment_scanning/used_for_tracking 

Indicates whether your app uses environment scanning data for tracking.

---

bool privacy/collected_data/fitness/collected 

Indicates whether your app collects fitness and exercise data.

---

int privacy/collected_data/fitness/collection_purposes 

The reasons your app collects fitness and exercise data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/fitness/linked_to_user 

Indicates whether your app links fitness and exercise data to the user's identity.

---

bool privacy/collected_data/fitness/used_for_tracking 

Indicates whether your app uses fitness and exercise data for tracking.

---

bool privacy/collected_data/gameplay_content/collected 

Indicates whether your app collects gameplay content.

---

int privacy/collected_data/gameplay_content/collection_purposes 

The reasons your app collects gameplay content. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/gameplay_content/linked_to_user 

Indicates whether your app links gameplay content to the user's identity.

---

bool privacy/collected_data/gameplay_content/used_for_tracking 

Indicates whether your app uses gameplay content for tracking.

---

bool privacy/collected_data/hands/collected 

Indicates whether your app collects user's hand structure and hand movements.

---

int privacy/collected_data/hands/collection_purposes 

The reasons your app collects user's hand structure and hand movements. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/hands/linked_to_user 

Indicates whether your app links user's hand structure and hand movements to the user's identity.

---

bool privacy/collected_data/hands/used_for_tracking 

Indicates whether your app uses user's hand structure and hand movements for tracking.

---

bool privacy/collected_data/head/collected 

Indicates whether your app collects user's head movement.

---

int privacy/collected_data/head/collection_purposes 

The reasons your app collects user's head movement. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/head/linked_to_user 

Indicates whether your app links user's head movement to the user's identity.

---

bool privacy/collected_data/head/used_for_tracking 

Indicates whether your app uses user's head movement for tracking.

---

bool privacy/collected_data/health/collected 

Indicates whether your app collects health and medical data.

---

int privacy/collected_data/health/collection_purposes 

The reasons your app collects health and medical data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/health/linked_to_user 

Indicates whether your app links health and medical data to the user's identity.

---

bool privacy/collected_data/health/used_for_tracking 

Indicates whether your app uses health and medical data for tracking.

---

bool privacy/collected_data/name/collected 

Indicates whether your app collects user's name.

---

int privacy/collected_data/name/collection_purposes 

The reasons your app collects user's name. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/name/linked_to_user 

Indicates whether your app links user's name to the user's identity.

---

bool privacy/collected_data/name/used_for_tracking 

Indicates whether your app uses user's name for tracking.

---

bool privacy/collected_data/other_contact_info/collected 

Indicates whether your app collects any other contact information.

---

int privacy/collected_data/other_contact_info/collection_purposes 

The reasons your app collects any other contact information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_contact_info/linked_to_user 

Indicates whether your app links any other contact information to the user's identity.

---

bool privacy/collected_data/other_contact_info/used_for_tracking 

Indicates whether your app uses any other contact information for tracking.

---

bool privacy/collected_data/other_data_types/collected 

Indicates whether your app collects any other data.

---

int privacy/collected_data/other_data_types/collection_purposes 

The reasons your app collects any other data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_data_types/linked_to_user 

Indicates whether your app links any other data to the user's identity.

---

bool privacy/collected_data/other_data_types/used_for_tracking 

Indicates whether your app uses any other data for tracking.

---

bool privacy/collected_data/other_diagnostic_data/collected 

Indicates whether your app collects any other diagnostic data.

---

int privacy/collected_data/other_diagnostic_data/collection_purposes 

The reasons your app collects any other diagnostic data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_diagnostic_data/linked_to_user 

Indicates whether your app links any other diagnostic data to the user's identity.

---

bool privacy/collected_data/other_diagnostic_data/used_for_tracking 

Indicates whether your app uses any other diagnostic data for tracking.

---

bool privacy/collected_data/other_financial_info/collected 

Indicates whether your app collects any other financial information.

---

int privacy/collected_data/other_financial_info/collection_purposes 

The reasons your app collects any other financial information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_financial_info/linked_to_user 

Indicates whether your app links any other financial information to the user's identity.

---

bool privacy/collected_data/other_financial_info/used_for_tracking 

Indicates whether your app uses any other financial information for tracking.

---

bool privacy/collected_data/other_usage_data/collected 

Indicates whether your app collects any other usage data.

---

int privacy/collected_data/other_usage_data/collection_purposes 

The reasons your app collects any other usage data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_usage_data/linked_to_user 

Indicates whether your app links any other usage data to the user's identity.

---

bool privacy/collected_data/other_usage_data/used_for_tracking 

Indicates whether your app uses any other usage data for tracking.

---

bool privacy/collected_data/other_user_content/collected 

Indicates whether your app collects any other user generated content.

---

int privacy/collected_data/other_user_content/collection_purposes 

The reasons your app collects any other user generated content. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/other_user_content/linked_to_user 

Indicates whether your app links any other user generated content to the user's identity.

---

bool privacy/collected_data/other_user_content/used_for_tracking 

Indicates whether your app uses any other user generated content for tracking.

---

bool privacy/collected_data/payment_info/collected 

Indicates whether your app collects payment information.

---

int privacy/collected_data/payment_info/collection_purposes 

The reasons your app collects payment information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/payment_info/linked_to_user 

Indicates whether your app links payment information to the user's identity.

---

bool privacy/collected_data/payment_info/used_for_tracking 

Indicates whether your app uses payment information for tracking.

---

bool privacy/collected_data/performance_data/collected 

Indicates whether your app collects performance data.

---

int privacy/collected_data/performance_data/collection_purposes 

The reasons your app collects performance data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/performance_data/linked_to_user 

Indicates whether your app links performance data to the user's identity.

---

bool privacy/collected_data/performance_data/used_for_tracking 

Indicates whether your app uses performance data for tracking.

---

bool privacy/collected_data/phone_number/collected 

Indicates whether your app collects phone number.

---

int privacy/collected_data/phone_number/collection_purposes 

The reasons your app collects phone number. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/phone_number/linked_to_user 

Indicates whether your app links phone number to the user's identity.

---

bool privacy/collected_data/phone_number/used_for_tracking 

Indicates whether your app uses phone number for tracking.

---

bool privacy/collected_data/photos_or_videos/collected 

Indicates whether your app collects photos or videos.

---

int privacy/collected_data/photos_or_videos/collection_purposes 

The reasons your app collects photos or videos. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/photos_or_videos/linked_to_user 

Indicates whether your app links photos or videos to the user's identity.

---

bool privacy/collected_data/photos_or_videos/used_for_tracking 

Indicates whether your app uses photos or videos for tracking.

---

bool privacy/collected_data/physical_address/collected 

Indicates whether your app collects physical address.

---

int privacy/collected_data/physical_address/collection_purposes 

The reasons your app collects physical address. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/physical_address/linked_to_user 

Indicates whether your app links physical address to the user's identity.

---

bool privacy/collected_data/physical_address/used_for_tracking 

Indicates whether your app uses physical address for tracking.

---

bool privacy/collected_data/precise_location/collected 

Indicates whether your app collects precise location data.

---

int privacy/collected_data/precise_location/collection_purposes 

The reasons your app collects precise location data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/precise_location/linked_to_user 

Indicates whether your app links precise location data to the user's identity.

---

bool privacy/collected_data/precise_location/used_for_tracking 

Indicates whether your app uses precise location data for tracking.

---

bool privacy/collected_data/product_interaction/collected 

Indicates whether your app collects product interaction data.

---

int privacy/collected_data/product_interaction/collection_purposes 

The reasons your app collects product interaction data. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/product_interaction/linked_to_user 

Indicates whether your app links product interaction data to the user's identity.

---

bool privacy/collected_data/product_interaction/used_for_tracking 

Indicates whether your app uses product interaction data for tracking.

---

bool privacy/collected_data/purchase_history/collected 

Indicates whether your app collects purchase history.

---

int privacy/collected_data/purchase_history/collection_purposes 

The reasons your app collects purchase history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/purchase_history/linked_to_user 

Indicates whether your app links purchase history to the user's identity.

---

bool privacy/collected_data/purchase_history/used_for_tracking 

Indicates whether your app uses purchase history for tracking.

---

bool privacy/collected_data/search_history/collected 

Indicates whether your app collects search history.

---

int privacy/collected_data/search_history/collection_purposes 

The reasons your app collects search history. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/search_history/linked_to_user 

Indicates whether your app links search history to the user's identity.

---

bool privacy/collected_data/search_history/used_for_tracking 

Indicates whether your app uses search history for tracking.

---

bool privacy/collected_data/sensitive_info/collected 

Indicates whether your app collects sensitive user information.

---

int privacy/collected_data/sensitive_info/collection_purposes 

The reasons your app collects sensitive user information. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/sensitive_info/linked_to_user 

Indicates whether your app links sensitive user information to the user's identity.

---

bool privacy/collected_data/sensitive_info/used_for_tracking 

Indicates whether your app uses sensitive user information for tracking.

---

bool privacy/collected_data/user_id/collected 

Indicates whether your app collects user IDs.

---

int privacy/collected_data/user_id/collection_purposes 

The reasons your app collects user IDs. See Describing data use in privacy manifests [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_data_use_in_privacy_manifests].

---

bool privacy/collected_data/user_id/linked_to_user 

Indicates whether your app links user IDs to the user's identity.

---

bool privacy/collected_data/user_id/used_for_tracking 

Indicates whether your app uses user IDs for tracking.

---

int privacy/disk_space_access_reasons 

The reasons your app use free disk space API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

int privacy/file_timestamp_access_reasons 

The reasons your app use file timestamp/metadata API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

String privacy/microphone_usage_description 

A message displayed when requesting access to the device's microphone (in English).

---

Dictionary privacy/microphone_usage_description_localized 

A message displayed when requesting access to the device's microphone (localized).

---

String privacy/photolibrary_usage_description 

A message displayed when requesting access to the user's photo library (in English).

---

Dictionary privacy/photolibrary_usage_description_localized 

A message displayed when requesting access to the user's photo library (localized).

---

int privacy/system_boot_time_access_reasons 

The reasons your app use system boot time / absolute time API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

PackedStringArray privacy/tracking_domains 

The list of internet domains your app connects to that engage in tracking. See Privacy manifest files [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files].

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool privacy/tracking_enabled 

Indicates whether your app uses data for tracking. See Privacy manifest files [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files].

---

int privacy/user_defaults_access_reasons 

The reasons your app use user defaults API. See Describing use of required reason API [https://developer.apple.com/documentation/bundleresources/privacy_manifest_files/describing_use_of_required_reason_api].

---

bool shader_baker/enabled 

If true, shaders will be compiled and embedded in the application. This option is only supported when using the Forward+ and Mobile renderers.

Note: When exporting as a dedicated server, the shader baker is always disabled since no rendering is performed.

---

bool user_data/accessible_from_files_app 

If true, the app "Documents" folder can be accessed via "Files" app. See LSSupportsOpeningDocumentsInPlace [https://developer.apple.com/documentation/bundleresources/information_property_list/lssupportsopeningdocumentsinplace].

---

bool user_data/accessible_from_itunes_sharing 

If true, the app "Documents" folder can be accessed via iTunes file sharing. See UIFileSharingEnabled [https://developer.apple.com/documentation/bundleresources/information_property_list/uifilesharingenabled].
# EditorExportPlatformWeb

Inherits: EditorExportPlatform < RefCounted < Object

Exporter for the Web.

## Description

The Web exporter customizes how a web build is handled. In the editor's "Export" window, it is created when adding a new "Web" preset.

Note: Godot on Web is rendered inside a  tag. Normally, the canvas cannot be positioned or resized manually, but otherwise acts as the main Window of the application.

## Tutorials

- Exporting for the Web
- Web documentation index

## Properties

String | custom_template/debug
String | custom_template/release
int | html/canvas_resize_policy
String | html/custom_html_shell
bool | html/experimental_virtual_keyboard
bool | html/export_icon
bool | html/focus_canvas_on_start
String | html/head_include
Color | progressive_web_app/background_color
int | progressive_web_app/display
bool | progressive_web_app/enabled
bool | progressive_web_app/ensure_cross_origin_isolation_headers
String | progressive_web_app/icon_144x144
String | progressive_web_app/icon_180x180
String | progressive_web_app/icon_512x512
String | progressive_web_app/offline_page
int | progressive_web_app/orientation
int | threads/emscripten_pool_size
int | threads/godot_pool_size
bool | variant/extensions_support
bool | variant/thread_support
bool | vram_texture_compression/for_desktop
bool | vram_texture_compression/for_mobile

---

## Property Descriptions

String custom_template/debug 

File path to the custom export template used for debug builds. If left empty, the default template is used.

---

String custom_template/release 

File path to the custom export template used for release builds. If left empty, the default template is used.

---

int html/canvas_resize_policy 

Determines how the canvas should be resized by Godot.

- None: The canvas is not automatically resized.
- Project: The size of the canvas is dependent on the ProjectSettings.
- Adaptive: The canvas is automatically resized to fit as much of the web page as possible.

---

String html/custom_html_shell 

The custom HTML page that wraps the exported web build. If left empty, the default HTML shell is used.

For more information, see the Customizing HTML5 Shell tutorial.

---

bool html/experimental_virtual_keyboard 

Experimental: This property may be changed or removed in future versions.

If true, embeds support for a virtual keyboard into the web page, which is shown when necessary on touchscreen devices.

---

bool html/export_icon 

If true, the project icon will be used as the favicon for this application's web page.

---

bool html/focus_canvas_on_start 

If true, the canvas will be focused as soon as the application is loaded, if the browser window is already in focus.

---

String html/head_include 

Additional HTML tags to include inside the , such as  tags.

Note: You do not need to add a  tag, as it is automatically included based on the project's name.

---

Color progressive_web_app/background_color 

The background color used behind the web application.

---

int progressive_web_app/display 

The display mode [https://developer.mozilla.org/en-US/docs/Web/Manifest/display/] to use for this progressive web application. Different browsers and platforms may not behave the same.

- Fullscreen: Displays the app in fullscreen and hides all of the browser's UI elements.
- Standalone: Displays the app in a separate window and hides all of the browser's UI elements.
- Minimal UI: Displays the app in a separate window and only shows the browser's UI elements for navigation.
- Browser: Displays the app as a normal web page.

---

bool progressive_web_app/enabled 

If true, turns this web build into a progressive web application [https://en.wikipedia.org/wiki/Progressive_web_app] (PWA).

---

bool progressive_web_app/ensure_cross_origin_isolation_headers 

When enabled, the progressive web app will make sure that each request has cross-origin isolation headers (COEP/COOP).

This can simplify the setup to serve the exported game.

---

String progressive_web_app/icon_144x144 

File path to the smallest icon for this web application. If not defined, defaults to the project icon.

Note: If the icon is not 144×144, it will be automatically resized for the final build.

---

String progressive_web_app/icon_180x180 

File path to the small icon for this web application. If not defined, defaults to the project icon.

Note: If the icon is not 180×180, it will be automatically resized for the final build.

---

String progressive_web_app/icon_512x512 

File path to the largest icon for this web application. If not defined, defaults to the project icon.

Note: If the icon is not 512×512, it will be automatically resized for the final build.

---

String progressive_web_app/offline_page 

The page to display, should the server hosting the page not be available. This page is saved in the client's machine.

---

int progressive_web_app/orientation 

The orientation to use when the web application is run through a mobile device.

- Any: No orientation is forced.
- Landscape: Forces a horizontal layout (wider than it is taller).
- Portrait: Forces a vertical layout (taller than it is wider).

---

int threads/emscripten_pool_size 

The number of threads that emscripten will allocate at startup. A smaller value will allocate fewer threads and consume fewer system resources, but you may run the risk of running out of threads in the pool and needing to allocate more threads at run time which may cause a deadlock.

Note: Some browsers have a hard cap on the number of threads that can be allocated, so it is best to be cautious and keep this number low.

---

int threads/godot_pool_size 

Override for the default size of the WorkerThreadPool. This setting is used when ProjectSettings.threading/worker_pool/max_threads size is set to -1 (which it is by default). This size must be smaller than threads/emscripten_pool_size otherwise deadlocks may occur.

When using threads, this size needs to be large enough to accommodate features that rely on having a dedicated thread like ProjectSettings.physics/2d/run_on_separate_thread or ProjectSettings.rendering/driver/threads/thread_model. In general, it is best to ensure that this is at least 4 and is at least 2 or 3 less than threads/emscripten_pool_size.

---

bool variant/extensions_support 

If true enables GDExtension support for this web build.

---

bool variant/thread_support 

If true, the exported game will support threads. It requires a "cross-origin isolated" website [https://web.dev/articles/coop-coep], which may be difficult to set up and is limited for security reasons (such as not being able to communicate with third-party websites).

If false, the exported game will not support threads. As a result, it is more prone to performance and audio issues, but will only require to be run on an HTTPS website.

---

bool vram_texture_compression/for_desktop 

If true, allows textures to be optimized for desktop through the S3TC/BPTC algorithm.

---

bool vram_texture_compression/for_mobile 

If true allows textures to be optimized for mobile through the ETC2/ASTC algorithm.
# EditorExportPlatformWindows

Inherits: EditorExportPlatformPC < EditorExportPlatform < RefCounted < Object

Exporter for Windows.

## Description

The Windows exporter customizes how a Windows build is handled. In the editor's "Export" window, it is created when adding a new "Windows" preset.

## Tutorials

- Exporting for Windows

## Properties

String | application/company_name
String | application/console_wrapper_icon
String | application/copyright
bool | application/d3d12_agility_sdk_multiarch
int | application/export_angle
int | application/export_d3d12
String | application/file_description
String | application/file_version
String | application/icon
int | application/icon_interpolation
bool | application/modify_resources
String | application/product_name
String | application/product_version
String | application/trademarks
String | binary_format/architecture
bool | binary_format/embed_pck
PackedStringArray | codesign/custom_options
String | codesign/description
int | codesign/digest_algorithm
bool | codesign/enable
String | codesign/identity
int | codesign/identity_type
String | codesign/password
bool | codesign/timestamp
String | codesign/timestamp_server_url
String | custom_template/debug
String | custom_template/release
int | debug/export_console_wrapper
bool | shader_baker/enabled
String | ssh_remote_deploy/cleanup_script
bool | ssh_remote_deploy/enabled
String | ssh_remote_deploy/extra_args_scp
String | ssh_remote_deploy/extra_args_ssh
String | ssh_remote_deploy/host
String | ssh_remote_deploy/port
String | ssh_remote_deploy/run_script
bool | texture_format/etc2_astc
bool | texture_format/s3tc_bptc

---

## Property Descriptions

String application/company_name 

Company that produced the application. Required. See StringFileInfo [https://learn.microsoft.com/en-us/windows/win32/menurc/stringfileinfo-block].

---

String application/console_wrapper_icon 

Console wrapper icon file. If left empty, it will fallback to application/icon, then to ProjectSettings.application/config/windows_native_icon, and lastly, ProjectSettings.application/config/icon.

---

String application/copyright 

Copyright notice for the bundle visible to the user. Optional. See StringFileInfo [https://learn.microsoft.com/en-us/windows/win32/menurc/stringfileinfo-block].

---

bool application/d3d12_agility_sdk_multiarch 

If true, and application/export_d3d12 is set, the Agility SDK DLLs will be stored in arch-specific subdirectories.

---

int application/export_angle 

If set to 1, ANGLE libraries are exported with the exported application. If set to 0, ANGLE libraries are exported only if ProjectSettings.rendering/gl_compatibility/driver is set to "opengl3_angle".

---

int application/export_d3d12 

If set to 1, the Direct3D 12 runtime libraries (Agility SDK, PIX) are exported with the exported application. If set to 0, Direct3D 12 libraries are exported only if ProjectSettings.rendering/rendering_device/driver is set to "d3d12".

---

String application/file_description 

File description to be presented to users. Required. See StringFileInfo [https://learn.microsoft.com/en-us/windows/win32/menurc/stringfileinfo-block].

---

String application/file_version 

Version number of the file. Falls back to ProjectSettings.application/config/version if left empty. See StringFileInfo [https://learn.microsoft.com/en-us/windows/win32/menurc/stringfileinfo-block].

---

String application/icon 

Application icon file. If left empty, it will fallback to ProjectSettings.application/config/windows_native_icon, and then to ProjectSettings.application/config/icon.

---

int application/icon_interpolation 

Interpolation method used to resize application icon.

---

bool application/modify_resources 

If enabled, icon and metadata of the exported executable is set according to the other application/* values.

---

String application/product_name 

Name of the application. Required. See StringFileInfo [https://learn.microsoft.com/en-us/windows/win32/menurc/stringfileinfo-block].

---

String application/product_version 

Application version visible to the user. Falls back to ProjectSettings.application/config/version if left empty. See StringFileInfo [https://learn.microsoft.com/en-us/windows/win32/menurc/stringfileinfo-block].

---

String application/trademarks 

Trademarks and registered trademarks that apply to the file. Optional. See StringFileInfo [https://learn.microsoft.com/en-us/windows/win32/menurc/stringfileinfo-block].

---

String binary_format/architecture 

Application executable architecture.

Supported architectures: x86_32, x86_64, and arm64.

---

bool binary_format/embed_pck 

If true, project resources are embedded into the executable.

---

PackedStringArray codesign/custom_options 

Array of the additional command line arguments passed to the code signing tool. See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

String codesign/description 

Description of the signed content. See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

---

int codesign/digest_algorithm 

Digest algorithm to use for creating signature. See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

---

bool codesign/enable 

If true, executable signing is enabled.

---

String codesign/identity 

PKCS #12 certificate file used to sign executable or certificate SHA-1 hash (if codesign/identity_type is set to "Use certificate store"). See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

Can be overridden with the environment variable GODOT_WINDOWS_CODESIGN_IDENTITY.

---

int codesign/identity_type 

Type of identity to use. See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

Can be overridden with the environment variable GODOT_WINDOWS_CODESIGN_IDENTITY_TYPE.

---

String codesign/password 

Password for the certificate file used to sign executable. See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

Can be overridden with the environment variable GODOT_WINDOWS_CODESIGN_PASSWORD.

---

bool codesign/timestamp 

If true, time-stamp is added to the signature. See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

---

String codesign/timestamp_server_url 

URL of the time stamp server. If left empty, the default server is used. See Sign Tool [https://learn.microsoft.com/en-us/dotnet/framework/tools/signtool-exe].

---

String custom_template/debug 

Path to the custom export template. If left empty, default template is used.

---

String custom_template/release 

Path to the custom export template. If left empty, default template is used.

---

int debug/export_console_wrapper 

If true, a console wrapper executable is exported alongside the main executable, which allows running the project with enabled console output.

---

bool shader_baker/enabled 

If true, shaders will be compiled and embedded in the application. This option is only supported when using the Forward+ and Mobile renderers.

Note: When exporting as a dedicated server, the shader baker is always disabled since no rendering is performed.

---

String ssh_remote_deploy/cleanup_script 

Script code to execute on the remote host when app is finished.

The following variables can be used in the script:

- {temp_dir} - Path of temporary folder on the remote, used to upload app and scripts to.
- {archive_name} - Name of the ZIP containing uploaded application.
- {exe_name} - Name of application executable.
- {cmd_args} - Array of the command line argument for the application.

---

bool ssh_remote_deploy/enabled 

Enables remote deploy using SSH/SCP.

---

String ssh_remote_deploy/extra_args_scp 

Array of the additional command line arguments passed to the SCP.

---

String ssh_remote_deploy/extra_args_ssh 

Array of the additional command line arguments passed to the SSH.

---

String ssh_remote_deploy/host 

Remote host SSH user name and address, in user@address format.

---

String ssh_remote_deploy/port 

Remote host SSH port number.

---

String ssh_remote_deploy/run_script 

Script code to execute on the remote host when running the app.

The following variables can be used in the script:

- {temp_dir} - Path of temporary folder on the remote, used to upload app and scripts to.
- {archive_name} - Name of the ZIP containing uploaded application.
- {exe_name} - Name of application executable.
- {cmd_args} - Array of the command line argument for the application.

---

bool texture_format/etc2_astc 

If true, project textures are exported in the ETC2/ASTC format.

---

bool texture_format/s3tc_bptc 

If true, project textures are exported in the S3TC/BPTC format.
# EditorExportPlugin

Inherits: RefCounted < Object

A script that is executed when exporting the project.

## Description

EditorExportPlugins are automatically invoked whenever the user exports the project. They can be used to modify scenes and resources during project export based on what Feature Tags are set. For each plugin, _export_begin() is called at the beginning of the export process and then _export_file() is called for each exported file.

Register a EditorExportPlugin by creating a new EditorPlugin and calling its EditorPlugin.add_export_plugin() method.

## Tutorials

- Export Android plugins

## Methods

bool | _begin_customize_resources(platform: EditorExportPlatform, features: PackedStringArray) virtual const
bool | _begin_customize_scenes(platform: EditorExportPlatform, features: PackedStringArray) virtual const
Resource | _customize_resource(resource: Resource, path: String) virtual required
Node | _customize_scene(scene: Node, path: String) virtual required
void | _end_customize_resources() virtual
void | _end_customize_scenes() virtual
void | _end_generate_apple_embedded_project(path: String, will_build_archive: bool) virtual
void | _export_begin(features: PackedStringArray, is_debug: bool, path: String, flags: int) virtual
void | _export_end() virtual
void | _export_file(path: String, type: String, features: PackedStringArray) virtual
PackedStringArray | _get_android_dependencies(platform: EditorExportPlatform, debug: bool) virtual const
PackedStringArray | _get_android_dependencies_maven_repos(platform: EditorExportPlatform, debug: bool) virtual const
PackedStringArray | _get_android_libraries(platform: EditorExportPlatform, debug: bool) virtual const
String | _get_android_manifest_activity_element_contents(platform: EditorExportPlatform, debug: bool) virtual const
String | _get_android_manifest_application_element_contents(platform: EditorExportPlatform, debug: bool) virtual const
String | _get_android_manifest_element_contents(platform: EditorExportPlatform, debug: bool) virtual const
int | _get_customization_configuration_hash() virtual required const
PackedStringArray | _get_export_features(platform: EditorExportPlatform, debug: bool) virtual const
bool | _get_export_option_visibility(platform: EditorExportPlatform, option: String) virtual const
String | _get_export_option_warning(platform: EditorExportPlatform, option: String) virtual const
Array[Dictionary] | _get_export_options(platform: EditorExportPlatform) virtual const
Dictionary | _get_export_options_overrides(platform: EditorExportPlatform) virtual const
String | _get_name() virtual required const
bool | _should_update_export_options(platform: EditorExportPlatform) virtual const
bool | _supports_platform(platform: EditorExportPlatform) virtual const
PackedByteArray | _update_android_prebuilt_manifest(platform: EditorExportPlatform, manifest_data: PackedByteArray) virtual const
void | add_apple_embedded_platform_bundle_file(path: String)
void | add_apple_embedded_platform_cpp_code(code: String)
void | add_apple_embedded_platform_embedded_framework(path: String)
void | add_apple_embedded_platform_framework(path: String)
void | add_apple_embedded_platform_linker_flags(flags: String)
void | add_apple_embedded_platform_plist_content(plist_content: String)
void | add_apple_embedded_platform_project_static_lib(path: String)
void | add_file(path: String, file: PackedByteArray, remap: bool)
void | add_ios_bundle_file(path: String)
void | add_ios_cpp_code(code: String)
void | add_ios_embedded_framework(path: String)
void | add_ios_framework(path: String)
void | add_ios_linker_flags(flags: String)
void | add_ios_plist_content(plist_content: String)
void | add_ios_project_static_lib(path: String)
void | add_macos_plugin_file(path: String)
void | add_shared_object(path: String, tags: PackedStringArray, target: String)
EditorExportPlatform | get_export_platform() const
EditorExportPreset | get_export_preset() const
Variant | get_option(name: StringName) const
void | skip()

---

## Method Descriptions

bool _begin_customize_resources(platform: EditorExportPlatform, features: PackedStringArray) virtual const 

Return true if this plugin will customize resources based on the platform and features used.

When enabled, _get_customization_configuration_hash() and _customize_resource() will be called and must be implemented.

---

bool _begin_customize_scenes(platform: EditorExportPlatform, features: PackedStringArray) virtual const 

Return true if this plugin will customize scenes based on the platform and features used.

When enabled, _get_customization_configuration_hash() and _customize_scene() will be called and must be implemented.

Note: _customize_scene() will only be called for scenes that have been modified since the last export.

---

Resource _customize_resource(resource: Resource, path: String) virtual required 

Customize a resource. If changes are made to it, return the same or a new resource. Otherwise, return null. When a new resource is returned, resource will be replaced by a copy of the new resource.

The path argument is only used when customizing an actual file, otherwise this means that this resource is part of another one and it will be empty.

Implementing this method is required if _begin_customize_resources() returns true.

Note: When customizing any of the following types and returning another resource, the other resource should not be skipped using skip() in _export_file():

- AtlasTexture
- CompressedCubemap
- CompressedCubemapArray
- CompressedTexture2D
- CompressedTexture2DArray
- CompressedTexture3D

---

Node _customize_scene(scene: Node, path: String) virtual required 

Customize a scene. If changes are made to it, return the same or a new scene. Otherwise, return null. If a new scene is returned, it is up to you to dispose of the old one.

Implementing this method is required if _begin_customize_scenes() returns true.

Note: To change a variable in your scene, use the @export annotation when declaring it.

---

void _end_customize_resources() virtual 

This is called when the customization process for resources ends.

---

void _end_customize_scenes() virtual 

This is called when the customization process for scenes ends.

---

void _end_generate_apple_embedded_project(path: String, will_build_archive: bool) virtual 

This is called after Xcode project generation, but before it is built.

Note: Only supported on iOS and visionOS.

---

void _export_begin(features: PackedStringArray, is_debug: bool, path: String, flags: int) virtual 

Virtual method to be overridden by the user. It is called when the export starts and provides all information about the export. features is the list of features for the export, is_debug is true for debug builds, path is the target path for the exported project. flags is only used when running a runnable profile, e.g. when using native run on Android.

---

void _export_end() virtual 

Virtual method to be overridden by the user. Called when the export is finished.

---

void _export_file(path: String, type: String, features: PackedStringArray) virtual 

Virtual method to be overridden by the user. Called for each exported file before _customize_resource() and _customize_scene(). The arguments can be used to identify the file. path is the path of the file, type is the Resource represented by the file (e.g. PackedScene), and features is the list of features for the export.

Calling skip() inside this callback will make the file not included in the export.

---

PackedStringArray _get_android_dependencies(platform: EditorExportPlatform, debug: bool) virtual const 

Virtual method to be overridden by the user. This is called to retrieve the set of Android dependencies provided by this plugin. Each returned Android dependency should have the format of an Android remote binary dependency: org.godot.example:my-plugin:0.0.0

For more information see Android documentation on dependencies [https://developer.android.com/build/dependencies?agpversion=4.1#dependency-types].

Note: Only supported on Android and requires EditorExportPlatformAndroid.gradle_build/use_gradle_build to be enabled.

---

PackedStringArray _get_android_dependencies_maven_repos(platform: EditorExportPlatform, debug: bool) virtual const 

Virtual method to be overridden by the user. This is called to retrieve the URLs of Maven repositories for the set of Android dependencies provided by this plugin.

For more information see Gradle documentation on dependency management [https://docs.gradle.org/current/userguide/dependency_management.html#sec:maven_repo].

Note: Google's Maven repo and the Maven Central repo are already included by default.

Note: Only supported on Android and requires EditorExportPlatformAndroid.gradle_build/use_gradle_build to be enabled.

---

PackedStringArray _get_android_libraries(platform: EditorExportPlatform, debug: bool) virtual const 

Virtual method to be overridden by the user. This is called to retrieve the local paths of the Android libraries archive (AAR) files provided by this plugin.

Note: Relative paths must be relative to Godot's res://addons/ directory. For example, an AAR file located under res://addons/hello_world_plugin/HelloWorld.release.aar can be returned as an absolute path using res://addons/hello_world_plugin/HelloWorld.release.aar or a relative path using hello_world_plugin/HelloWorld.release.aar.

Note: Only supported on Android and requires EditorExportPlatformAndroid.gradle_build/use_gradle_build to be enabled.

---

String _get_android_manifest_activity_element_contents(platform: EditorExportPlatform, debug: bool) virtual const 

Virtual method to be overridden by the user. This is used at export time to update the contents of the activity element in the generated Android manifest.

Note: Only supported on Android and requires EditorExportPlatformAndroid.gradle_build/use_gradle_build to be enabled.

---

String _get_android_manifest_application_element_contents(platform: EditorExportPlatform, debug: bool) virtual const 

Virtual method to be overridden by the user. This is used at export time to update the contents of the application element in the generated Android manifest.

Note: Only supported on Android and requires EditorExportPlatformAndroid.gradle_build/use_gradle_build to be enabled.

---

String _get_android_manifest_element_contents(platform: EditorExportPlatform, debug: bool) virtual const 

Virtual method to be overridden by the user. This is used at export time to update the contents of the manifest element in the generated Android manifest.

Note: Only supported on Android and requires EditorExportPlatformAndroid.gradle_build/use_gradle_build to be enabled.

---

int _get_customization_configuration_hash() virtual required const 

Return a hash based on the configuration passed (for both scenes and resources). This helps keep separate caches for separate export configurations.

Implementing this method is required if _begin_customize_resources() returns true.

Note: _customize_resource() and _customize_scene() will not be called when the EditorExportPlugin script is modified unless this hash changes too.

---

PackedStringArray _get_export_features(platform: EditorExportPlatform, debug: bool) virtual const 

Return a PackedStringArray of additional features this preset, for the given platform, should have.

---

bool _get_export_option_visibility(platform: EditorExportPlatform, option: String) virtual const 

Validates option and returns the visibility for the specified platform. The default implementation returns true for all options.

---

String _get_export_option_warning(platform: EditorExportPlatform, option: String) virtual const 

Check the requirements for the given option and return a non-empty warning string if they are not met.

Note: Use get_option() to check the value of the export options.

---

Array[Dictionary] _get_export_options(platform: EditorExportPlatform) virtual const 

Return a list of export options that can be configured for this export plugin.

Each element in the return value is a Dictionary with the following keys:

- option: A dictionary with the structure documented by Object.get_property_list(), but all keys are optional.
- default_value: The default value for this option.
- update_visibility: An optional boolean value. If set to true, the preset will emit Object.property_list_changed when the option is changed.

---

Dictionary _get_export_options_overrides(platform: EditorExportPlatform) virtual const 

Return a Dictionary of override values for export options, that will be used instead of user-provided values. Overridden options will be hidden from the user interface.

```gdscript
class MyExportPlugin extends EditorExportPlugin:
    func _get_name() -> String:
        return "MyExportPlugin"
    func _supports_platform(platform) -> bool:
        if platform is EditorExportPlatformPC:
            # Run on all desktop platforms including Windows, MacOS and Linux.
            return true
        return false
    func _get_export_options_overrides(platform) -> Dictionary:
        # Override "Embed PCK" to always be enabled.
        return {
            "binary_format/embed_pck": true,
        }
```

---

String _get_name() virtual required const 

Return the name identifier of this plugin (for future identification by the exporter). The plugins are sorted by name before exporting.

Implementing this method is required.

---

bool _should_update_export_options(platform: EditorExportPlatform) virtual const 

Return true if the result of _get_export_options() has changed and the export options of the preset corresponding to platform should be updated.

---

bool _supports_platform(platform: EditorExportPlatform) virtual const 

Return true if the plugin supports the given platform.

---

PackedByteArray _update_android_prebuilt_manifest(platform: EditorExportPlatform, manifest_data: PackedByteArray) virtual const 

Provide access to the Android prebuilt manifest and allows the plugin to modify it if needed.

Implementers of this virtual method should take the binary manifest data from manifest_data, copy it, modify it, and then return it with the modifications.

If no modifications are needed, then an empty PackedByteArray should be returned.

---

void add_apple_embedded_platform_bundle_file(path: String) 

Adds an Apple embedded platform bundle file from the given path to the exported project.

---

void add_apple_embedded_platform_cpp_code(code: String) 

Adds C++ code to the Apple embedded platform export. The final code is created from the code appended by each active export plugin.

---

void add_apple_embedded_platform_embedded_framework(path: String) 

Adds a dynamic library (*.dylib, *.framework) to the Linking Phase in the Apple embedded platform's Xcode project and embeds it into the resulting binary.

Note: For static libraries (*.a), this works in the same way as add_apple_embedded_platform_framework().

Note: This method should not be used for System libraries as they are already present on the device.

---

void add_apple_embedded_platform_framework(path: String) 

Adds a static library (*.a) or a dynamic library (*.dylib, *.framework) to the Linking Phase to the Apple embedded platform's Xcode project.

---

void add_apple_embedded_platform_linker_flags(flags: String) 

Adds linker flags for the Apple embedded platform export.

---

void add_apple_embedded_platform_plist_content(plist_content: String) 

Adds additional fields to the Apple embedded platform's project Info.plist file.

---

void add_apple_embedded_platform_project_static_lib(path: String) 

Adds a static library from the given path to the Apple embedded platform project.

---

void add_file(path: String, file: PackedByteArray, remap: bool) 

Adds a custom file to be exported. path is the virtual path that can be used to load the file, file is the binary data of the file.

When called inside _export_file() and remap is true, the current file will not be exported, but instead remapped to this custom file. remap is ignored when called in other places.

file will not be imported, so consider using _customize_resource() to remap imported resources.

---

void add_ios_bundle_file(path: String) 

Deprecated: Use add_apple_embedded_platform_bundle_file() instead.

Adds an iOS bundle file from the given path to the exported project.

---

void add_ios_cpp_code(code: String) 

Deprecated: Use add_apple_embedded_platform_cpp_code() instead.

Adds C++ code to the iOS export. The final code is created from the code appended by each active export plugin.

---

void add_ios_embedded_framework(path: String) 

Deprecated: Use add_apple_embedded_platform_embedded_framework() instead.

Adds a dynamic library (*.dylib, *.framework) to Linking Phase in iOS's Xcode project and embeds it into resulting binary.

Note: For static libraries (*.a), this works the in same way as add_apple_embedded_platform_framework().

Note: This method should not be used for System libraries as they are already present on the device.

---

void add_ios_framework(path: String) 

Deprecated: Use add_apple_embedded_platform_framework() instead.

Adds a static library (*.a) or a dynamic library (*.dylib, *.framework) to the Linking Phase to the iOS Xcode project.

---

void add_ios_linker_flags(flags: String) 

Deprecated: Use add_apple_embedded_platform_linker_flags() instead.

Adds linker flags for the iOS export.

---

void add_ios_plist_content(plist_content: String) 

Deprecated: Use add_apple_embedded_platform_plist_content() instead.

Adds additional fields to the iOS project Info.plist file.

---

void add_ios_project_static_lib(path: String) 

Deprecated: Use add_apple_embedded_platform_project_static_lib() instead.

Adds a static library from the given path to the iOS project.

---

void add_macos_plugin_file(path: String) 

Adds file or directory matching path to PlugIns directory of macOS app bundle.

Note: This is useful only for macOS exports.

---

void add_shared_object(path: String, tags: PackedStringArray, target: String) 

Adds a shared object or a directory containing only shared objects with the given tags and destination path.

Note: In case of macOS exports, those shared objects will be added to Frameworks directory of app bundle.

In case of a directory code-sign will error if you place non code object in directory.

---

EditorExportPlatform get_export_platform() const 

Returns currently used export platform.

---

EditorExportPreset get_export_preset() const 

Returns currently used export preset.

---

Variant get_option(name: StringName) const 

Returns the current value of an export option supplied by _get_export_options().

---

void skip() 

To be called inside _export_file(). Skips the current file, so it's not included in the export.
# EditorExportPreset

Inherits: RefCounted < Object

Export preset configuration.

## Description

Represents the configuration of an export preset, as created by the editor's export dialog. An EditorExportPreset instance is intended to be used a read-only configuration passed to the EditorExportPlatform methods when exporting the project.

## Methods

bool | are_advanced_options_enabled() const
String | get_custom_features() const
Dictionary | get_customized_files() const
int | get_customized_files_count() const
bool | get_encrypt_directory() const
bool | get_encrypt_pck() const
String | get_encryption_ex_filter() const
String | get_encryption_in_filter() const
String | get_encryption_key() const
String | get_exclude_filter() const
ExportFilter | get_export_filter() const
String | get_export_path() const
FileExportMode | get_file_export_mode(path: String, default: FileExportMode = 0) const
PackedStringArray | get_files_to_export() const
String | get_include_filter() const
Variant | get_or_env(name: StringName, env_var: String) const
PackedStringArray | get_patches() const
String | get_preset_name() const
Variant | get_project_setting(name: StringName)
ScriptExportMode | get_script_export_mode() const
String | get_version(name: StringName, windows_version: bool) const
bool | has(property: StringName) const
bool | has_export_file(path: String)
bool | is_dedicated_server() const
bool | is_runnable() const

---

## Enumerations

enum ExportFilter
ExportFilter EXPORT_ALL_RESOURCES = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ExportFilter EXPORT_SELECTED_SCENES = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ExportFilter EXPORT_SELECTED_RESOURCES = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ExportFilter EXCLUDE_SELECTED_RESOURCES = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ExportFilter EXPORT_CUSTOMIZED = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

enum FileExportMode
FileExportMode MODE_FILE_NOT_CUSTOMIZED = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

FileExportMode MODE_FILE_STRIP = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

FileExportMode MODE_FILE_KEEP = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

FileExportMode MODE_FILE_REMOVE = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

enum ScriptExportMode
ScriptExportMode MODE_SCRIPT_TEXT = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ScriptExportMode MODE_SCRIPT_BINARY_TOKENS = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ScriptExportMode MODE_SCRIPT_BINARY_TOKENS_COMPRESSED = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

bool are_advanced_options_enabled() const 

Returns true if the "Advanced" toggle is enabled in the export dialog.

---

String get_custom_features() const 

Returns a comma-separated list of custom features added to this preset, as a string. See Feature tags in the documentation for more information.

---

Dictionary get_customized_files() const 

Returns a dictionary of files selected in the "Resources" tab of the export dialog. The dictionary's keys are file paths, and its values are the corresponding export modes: "strip", "keep", or "remove". See also get_file_export_mode().

---

int get_customized_files_count() const 

Returns the number of files selected in the "Resources" tab of the export dialog.

---

bool get_encrypt_directory() const 

Returns true if PCK directory encryption is enabled in the export dialog.

---

bool get_encrypt_pck() const 

Returns true if PCK encryption is enabled in the export dialog.

---

String get_encryption_ex_filter() const 

Returns file filters to exclude during PCK encryption.

---

String get_encryption_in_filter() const 

Returns file filters to include during PCK encryption.

---

String get_encryption_key() const 

Returns PCK encryption key.

---

String get_exclude_filter() const 

Returns file filters to exclude during export.

---

ExportFilter get_export_filter() const 

Returns export file filter mode selected in the "Resources" tab of the export dialog.

---

String get_export_path() const 

Returns export target path.

---

FileExportMode get_file_export_mode(path: String, default: FileExportMode = 0) const 

Returns file export mode for the specified file.

---

PackedStringArray get_files_to_export() const 

Returns array of files to export.

---

String get_include_filter() const 

Returns file filters to include during export.

---

Variant get_or_env(name: StringName, env_var: String) const 

Returns export option value or value of environment variable if it is set.

---

PackedStringArray get_patches() const 

Returns the list of packs on which to base a patch export on.

---

String get_preset_name() const 

Returns this export preset's name.

---

Variant get_project_setting(name: StringName) 

Returns the value of the setting identified by name using export preset feature tag overrides instead of current OS features.

---

ScriptExportMode get_script_export_mode() const 

Returns the export mode used by GDScript files. 0 for "Text", 1 for "Binary tokens", and 2 for "Compressed binary tokens (smaller files)".

---

String get_version(name: StringName, windows_version: bool) const 

Returns the preset's version number, or fall back to the ProjectSettings.application/config/version project setting if set to an empty string.

If windows_version is true, formats the returned version number to be compatible with Windows executable metadata.

---

bool has(property: StringName) const 

Returns true if the preset has the property named property.

---

bool has_export_file(path: String) 

Returns true if the file at the specified path will be exported.

---

bool is_dedicated_server() const 

Returns true if the dedicated server export mode is selected in the export dialog.

---

bool is_runnable() const 

Returns true if the "Runnable" toggle is enabled in the export dialog.
# EditorFeatureProfile

Inherits: RefCounted < Object

An editor feature profile which can be used to disable specific features.

## Description

An editor feature profile can be used to disable specific features of the Godot editor. When disabled, the features won't appear in the editor, which makes the editor less cluttered. This is useful in education settings to reduce confusion or when working in a team. For example, artists and level designers could use a feature profile that disables the script editor to avoid accidentally making changes to files they aren't supposed to edit.

To manage editor feature profiles visually, use Editor > Manage Feature Profiles... at the top of the editor window.

## Methods

String | get_feature_name(feature: Feature)
bool | is_class_disabled(class_name: StringName) const
bool | is_class_editor_disabled(class_name: StringName) const
bool | is_class_property_disabled(class_name: StringName, property: StringName) const
bool | is_feature_disabled(feature: Feature) const
Error | load_from_file(path: String)
Error | save_to_file(path: String)
void | set_disable_class(class_name: StringName, disable: bool)
void | set_disable_class_editor(class_name: StringName, disable: bool)
void | set_disable_class_property(class_name: StringName, property: StringName, disable: bool)
void | set_disable_feature(feature: Feature, disable: bool)

---

## Enumerations

enum Feature
Feature FEATURE_3D = 0

The 3D editor. If this feature is disabled, the 3D editor won't display but 3D nodes will still display in the Create New Node dialog.

Feature FEATURE_SCRIPT = 1

The Script tab, which contains the script editor and class reference browser. If this feature is disabled, the Script tab won't display.

Feature FEATURE_ASSET_LIB = 2

The Asset Store tab. If this feature is disabled, the Asset Store tab won't display.

Feature FEATURE_SCENE_TREE = 3

Scene tree editing. If this feature is disabled, the Scene tree dock will still be visible but will be read-only.

Feature FEATURE_NODE_DOCK = 4

Deprecated: Replaced by the Signals and Groups docks.

The Node dock. If this feature is disabled, signals and groups won't be visible and modifiable from the editor.

Feature FEATURE_FILESYSTEM_DOCK = 5

The FileSystem dock. If this feature is disabled, the FileSystem dock won't be visible.

Feature FEATURE_IMPORT_DOCK = 6

The Import dock. If this feature is disabled, the Import dock won't be visible.

Feature FEATURE_HISTORY_DOCK = 7

The History dock. If this feature is disabled, the History dock won't be visible.

Feature FEATURE_GAME = 8

The Game tab, which allows embedding the game window and selecting nodes by clicking inside of it. If this feature is disabled, the Game tab won't display.

Feature FEATURE_SIGNALS_DOCK = 9

The Signals dock. If this feature is disabled, signals won't be visible and modifiable from the editor.

Feature FEATURE_GROUPS_DOCK = 10

The Groups dock. If this feature is disabled, groups won't be visible and modifiable from the editor.

Feature FEATURE_MAX = 11

Represents the size of the Feature enum.

---

## Method Descriptions

String get_feature_name(feature: Feature) 

Returns the specified feature's human-readable name.

---

bool is_class_disabled(class_name: StringName) const 

Returns true if the class specified by class_name is disabled. When disabled, the class won't appear in the Create New Node dialog.

---

bool is_class_editor_disabled(class_name: StringName) const 

Returns true if editing for the class specified by class_name is disabled. When disabled, the class will still appear in the Create New Node dialog but the Inspector will be read-only when selecting a node that extends the class.

---

bool is_class_property_disabled(class_name: StringName, property: StringName) const 

Returns true if property is disabled in the class specified by class_name. When a property is disabled, it won't appear in the Inspector when selecting a node that extends the class specified by class_name.

---

bool is_feature_disabled(feature: Feature) const 

Returns true if the feature is disabled. When a feature is disabled, it will disappear from the editor entirely.

---

Error load_from_file(path: String) 

Loads an editor feature profile from a file. The file must follow the JSON format obtained by using the feature profile manager's Export button or the save_to_file() method.

Note: Feature profiles created via the user interface are loaded from the feature_profiles directory, as a file with the .profile extension. The editor configuration folder can be found by using EditorPaths.get_config_dir().

---

Error save_to_file(path: String) 

Saves the editor feature profile to a file in JSON format. It can then be imported using the feature profile manager's Import button or the load_from_file() method.

Note: Feature profiles created via the user interface are saved in the feature_profiles directory, as a file with the .profile extension. The editor configuration folder can be found by using EditorPaths.get_config_dir().

---

void set_disable_class(class_name: StringName, disable: bool) 

If disable is true, disables the class specified by class_name. When disabled, the class won't appear in the Create New Node dialog.

---

void set_disable_class_editor(class_name: StringName, disable: bool) 

If disable is true, disables editing for the class specified by class_name. When disabled, the class will still appear in the Create New Node dialog but the Inspector will be read-only when selecting a node that extends the class.

---

void set_disable_class_property(class_name: StringName, property: StringName, disable: bool) 

If disable is true, disables editing for property in the class specified by class_name. When a property is disabled, it won't appear in the Inspector when selecting a node that extends the class specified by class_name.

---

void set_disable_feature(feature: Feature, disable: bool) 

If disable is true, disables the editor feature specified in feature. When a feature is disabled, it will disappear from the editor entirely.
# EditorFileSystemDirectory

Inherits: Object

A directory for the resource filesystem.

## Description

A more generalized, low-level variation of the directory concept.

## Methods

int | find_dir_index(name: String) const
int | find_file_index(name: String) const
String | get_file(idx: int) const
int | get_file_count() const
bool | get_file_import_is_valid(idx: int) const
String | get_file_path(idx: int) const
String | get_file_script_class_extends(idx: int) const
String | get_file_script_class_name(idx: int) const
StringName | get_file_type(idx: int) const
String | get_name()
EditorFileSystemDirectory | get_parent()
String | get_path() const
EditorFileSystemDirectory | get_subdir(idx: int)
int | get_subdir_count() const

---

## Method Descriptions

int find_dir_index(name: String) const 

Returns the index of the directory with name name or -1 if not found.

---

int find_file_index(name: String) const 

Returns the index of the file with name name or -1 if not found.

---

String get_file(idx: int) const 

Returns the name of the file at index idx.

---

int get_file_count() const 

Returns the number of files in this directory.

---

bool get_file_import_is_valid(idx: int) const 

Returns true if the file at index idx imported properly.

---

String get_file_path(idx: int) const 

Returns the path to the file at index idx.

---

String get_file_script_class_extends(idx: int) const 

Returns the base class of the script class defined in the file at index idx. If the file doesn't define a script class using the class_name syntax, this will return an empty string.

---

String get_file_script_class_name(idx: int) const 

Returns the name of the script class defined in the file at index idx. If the file doesn't define a script class using the class_name syntax, this will return an empty string.

---

StringName get_file_type(idx: int) const 

Returns the resource type of the file at index idx. This returns a string such as "Resource" or "GDScript", not a file extension such as ".gd".

---

String get_name() 

Returns the name of this directory.

---

EditorFileSystemDirectory get_parent() 

Returns the parent directory for this directory or null if called on a directory at res:// or user://.

---

String get_path() const 

Returns the path to this directory.

---

EditorFileSystemDirectory get_subdir(idx: int) 

Returns the subdirectory at index idx.

---

int get_subdir_count() const 

Returns the number of subdirectories in this directory.
# EditorFileSystemImportFormatSupportQuery

Inherits: RefCounted < Object

Used to query and configure import format support.

## Description

This class is used to query and configure a certain import format. It is used in conjunction with asset format import plugins.

## Methods

PackedStringArray | _get_file_extensions() virtual required const
bool | _is_active() virtual required const
bool | _query() virtual required const

---

## Method Descriptions

PackedStringArray _get_file_extensions() virtual required const 

Return the file extensions supported.

---

bool _is_active() virtual required const 

Return whether this importer is active.

---

bool _query() virtual required const 

Query support. Return false if import must not continue.
# EditorImportPlugin

Inherits: ResourceImporter < RefCounted < Object

Registers a custom resource importer in the editor. Use the class to parse any file and import it as a new resource type.

## Description

EditorImportPlugins provide a way to extend the editor's resource import functionality. Use them to import resources from custom files or to provide alternatives to the editor's existing importers.

EditorImportPlugins work by associating with specific file extensions and a resource type. See _get_recognized_extensions() and _get_resource_type(). They may optionally specify some import presets that affect the import process. EditorImportPlugins are responsible for creating the resources and saving them in the .godot/imported directory (see ProjectSettings.application/config/use_hidden_project_data_directory).

Below is an example EditorImportPlugin that imports a Mesh from a file with the extension ".special" or ".spec":

```
@tool
extends EditorImportPlugin
func _get_importer_name():
    return "my.special.plugin"
func _get_visible_name():
    return "Special Mesh"
func _get_recognized_extensions():
    return ["special", "spec"]
func _get_save_extension():
    return "mesh"
func _get_resource_type():
    return "Mesh"
func _get_preset_count():
    return 1
func _get_preset_name(preset_index):
    return "Default"
func _get_import_options(path, preset_index):
    return [{"name": "my_option", "default_value": false}]
func _import(source_file, save_path, options, platform_variants, gen_files):
    var file = FileAccess.open(source_file, FileAccess.READ)
    if file == null:
        return FAILED
    var mesh = ArrayMesh.new()
    # Fill the Mesh with data read in "file", left as an exercise to the reader.
    var filename = save_path + "." + _get_save_extension()
    return ResourceSaver.save(mesh, filename)
```

```
using Godot;
public partial class MySpecialPlugin : EditorImportPlugin
{
    public override string _GetImporterName()
    {
        return "my.special.plugin";
    }
    public override string _GetVisibleName()
    {
        return "Special Mesh";
    }
    public override string[] _GetRecognizedExtensions()
    {
        return ["special", "spec"];
    }
    public override string _GetSaveExtension()
    {
        return "mesh";
    }
    public override string _GetResourceType()
    {
        return "Mesh";
    }
    public override int _GetPresetCount()
    {
        return 1;
    }
    public override string _GetPresetName(int presetIndex)
    {
        return "Default";
    }
    public override Godot.Collections.Array _GetImportOptions(string path, int presetIndex)
    {
        return
        [
            new Godot.Collections.Dictionary
            {
                { "name", "myOption" },
                { "default_value", false },
            },
        ];
    }
    public override Error _Import(string sourceFile, string savePath, Godot.Collections.Dictionary options, Godot.Collections.Array platformVariants, Godot.Collections.Array genFiles)
    {
        using var file = FileAccess.Open(sourceFile, FileAccess.ModeFlags.Read);
        if (file.GetError() != Error.Ok)
        {
            return Error.Failed;
        }
        var mesh = new ArrayMesh();
        // Fill the Mesh with data read in "file", left as an exercise to the reader.
        string filename = $"{savePath}.{_GetSaveExtension()}";
        return ResourceSaver.Save(mesh, filename);
    }
}
```

To use EditorImportPlugin, register it using the EditorPlugin.add_import_plugin() method first.

## Tutorials

- Import plugins

## Methods

bool | _can_import_threaded() virtual const
int | _get_format_version() virtual const
Array[Dictionary] | _get_import_options(path: String, preset_index: int) virtual required const
int | _get_import_order() virtual const
String | _get_importer_name() virtual required const
bool | _get_option_visibility(path: String, option_name: StringName, options: Dictionary) virtual const
int | _get_preset_count() virtual const
String | _get_preset_name(preset_index: int) virtual required const
float | _get_priority() virtual const
PackedStringArray | _get_recognized_extensions() virtual required const
String | _get_resource_type() virtual required const
String | _get_save_extension() virtual required const
String | _get_visible_name() virtual required const
Error | _import(source_file: String, save_path: String, options: Dictionary, platform_variants: Array[String], gen_files: Array[String]) virtual required const
Error | append_import_external_resource(path: String, custom_options: Dictionary = {}, custom_importer: String = "", generator_parameters: Variant = null)

---

## Method Descriptions

bool _can_import_threaded() virtual const 

Tells whether this importer can be run in parallel on threads, or, on the contrary, it's only safe for the editor to call it from the main thread, for one file at a time.

If this importer's implementation is thread-safe and can be run in parallel, override this with true to optimize for concurrency.

If not overridden, returns false.

---

int _get_format_version() virtual const 

Gets the format version of this importer. Increment this version when making incompatible changes to the format of the imported resources.

If not overridden, the format version is 0.

---

Array[Dictionary] _get_import_options(path: String, preset_index: int) virtual required const 

Gets the options and default values for the preset at this index. Returns an Array of Dictionaries with the following keys: name, default_value, property_hint (optional), hint_string (optional), usage (optional).

---

int _get_import_order() virtual const 

Gets the order of this importer to be run when importing resources. Importers with lower import orders will be called first, and higher values will be called later. Use this to ensure the importer runs after the dependencies are already imported. The default import order is 0 unless overridden by a specific importer. See ImportOrder for some predefined values.

---

String _get_importer_name() virtual required const 

Gets the unique name of the importer.

---

bool _get_option_visibility(path: String, option_name: StringName, options: Dictionary) virtual const 

Gets whether the import option specified by option_name should be visible in the Import dock. The default implementation always returns true, making all options visible. This is mainly useful for hiding options that depend on others if one of them is disabled.

```
func _get_option_visibility(path, option_name, options):
    # Only show the lossy quality setting if the compression mode is set to "Lossy".
    if option_name == "compress/lossy_quality" and options.has("compress/mode"):
        return int(options["compress/mode"]) == COMPRESS_LOSSY # This is a constant that you set
    return true
```

```
public override bool _GetOptionVisibility(string path, StringName optionName, Godot.Collections.Dictionary options)
{
    // Only show the lossy quality setting if the compression mode is set to "Lossy".
    if (optionName == "compress/lossy_quality" && options.ContainsKey("compress/mode"))
    {
        return (int)options["compress/mode"] == CompressLossy; // This is a constant you set
    }
    return true;
}
```

---

int _get_preset_count() virtual const 

Gets the number of initial presets defined by the plugin. Use _get_import_options() to get the default options for the preset and _get_preset_name() to get the name of the preset.

By default, there are no presets.

---

String _get_preset_name(preset_index: int) virtual required const 

Gets the name of the options preset at this index.

---

float _get_priority() virtual const 

Gets the priority of this plugin for the recognized extension. Higher priority plugins will be preferred. The default priority is 1.0.

---

PackedStringArray _get_recognized_extensions() virtual required const 

Gets the list of file extensions to associate with this loader (case-insensitive). e.g. ["obj"].

---

String _get_resource_type() virtual required const 

Gets the Godot resource type associated with this loader. e.g. "Mesh" or "Animation".

---

String _get_save_extension() virtual required const 

Gets the extension used to save this resource in the .godot/imported directory (see ProjectSettings.application/config/use_hidden_project_data_directory).

---

String _get_visible_name() virtual required const 

Gets the name to display in the import window. You should choose this name as a continuation to "Import as", e.g. "Import as Special Mesh".

---

Error _import(source_file: String, save_path: String, options: Dictionary, platform_variants: Array[String], gen_files: Array[String]) virtual required const 

Imports source_file with the import options specified. Should return @GlobalScope.OK if the import is successful, other values indicate failure.

The imported resource is expected to be saved to save_path + "." + _get_save_extension(). If a different variant is preferred for a feature tag, save the variant to save_path + "." + tag + "." + _get_save_extension() and add the feature tag to platform_variants.

If additional resource files are generated in the resource filesystem (res://), add their full path to gen_files so that the editor knows they depend on source_file.

This method must be overridden to do the actual importing work. See this class' description for an example of overriding this method.

---

Error append_import_external_resource(path: String, custom_options: Dictionary = {}, custom_importer: String = "", generator_parameters: Variant = null) 

This function can only be called during the _import() callback and it allows manually importing resources from it. This is useful when the imported file generates external resources that require importing (as example, images). Custom parameters for the ".import" file can be passed via the custom_options. Additionally, in cases where multiple importers can handle a file, the custom_importer can be specified to force a specific one. This function performs a resource import and returns immediately with a success or error code. generator_parameters defines optional extra metadata which will be stored as generator_parameters in the remap section of the .import file, for example to store a md5 hash of the source data.
# EditorInspectorPlugin

Inherits: RefCounted < Object

Plugin for adding custom property editors on the inspector.

## Description

EditorInspectorPlugin allows adding custom property editors to EditorInspector.

When an object is edited, the _can_handle() function is called and must return true if the object type is supported.

If supported, the function _parse_begin() will be called, allowing to place custom controls at the beginning of the class.

Subsequently, the _parse_category() and _parse_property() are called for every category and property. They offer the ability to add custom controls to the inspector too.

Finally, _parse_end() will be called.

On each of these calls, the "add" functions can be called.

To use EditorInspectorPlugin, register it using the EditorPlugin.add_inspector_plugin() method first.

## Tutorials

- Inspector plugins

## Methods

bool | _can_handle(object: Object) virtual const
void | _parse_begin(object: Object) virtual
void | _parse_category(object: Object, category: String) virtual
void | _parse_end(object: Object) virtual
void | _parse_group(object: Object, group: String) virtual
bool | _parse_property(object: Object, type: Variant.Type, name: String, hint_type: PropertyHint, hint_string: String, usage_flags: BitField[PropertyUsageFlags], wide: bool) virtual
void | add_custom_control(control: Control)
void | add_property_editor(property: String, editor: Control, add_to_end: bool = false, label: String = "")
void | add_property_editor_for_multiple_properties(label: String, properties: PackedStringArray, editor: Control)

---

## Method Descriptions

bool _can_handle(object: Object) virtual const 

Returns true if this object can be handled by this plugin.

---

void _parse_begin(object: Object) virtual 

Called to allow adding controls at the beginning of the property list for object.

---

void _parse_category(object: Object, category: String) virtual 

Called to allow adding controls at the beginning of a category in the property list for object.

---

void _parse_end(object: Object) virtual 

Called to allow adding controls at the end of the property list for object.

---

void _parse_group(object: Object, group: String) virtual 

Called to allow adding controls at the beginning of a group or a sub-group in the property list for object.

---

bool _parse_property(object: Object, type: Variant.Type, name: String, hint_type: PropertyHint, hint_string: String, usage_flags: BitField[PropertyUsageFlags], wide: bool) virtual 

Called to allow adding property-specific editors to the property list for object. The added editor control must extend EditorProperty. Returning true removes the built-in editor for this property, otherwise allows to insert a custom editor before the built-in one.

---

void add_custom_control(control: Control) 

Adds a custom control, which is not necessarily a property editor.

---

void add_property_editor(property: String, editor: Control, add_to_end: bool = false, label: String = "") 

Adds a property editor for an individual property. The editor control must extend EditorProperty.

There can be multiple property editors for a property. If add_to_end is true, this newly added editor will be displayed after all the other editors of the property whose add_to_end is false. For example, the editor uses this parameter to add an "Edit Region" button for Sprite2D.region_rect below the regular Rect2 editor.

label can be used to choose a custom label for the property editor in the inspector. If left empty, the label is computed from the name of the property instead.

---

void add_property_editor_for_multiple_properties(label: String, properties: PackedStringArray, editor: Control) 

Adds an editor that allows modifying multiple properties. The editor control must extend EditorProperty.
# EditorInterface

Inherits: Object

Godot editor's interface.

## Description

EditorInterface gives you control over Godot editor's window. It allows customizing the window, saving and (re-)loading scenes, rendering mesh previews, inspecting and editing resources and objects, and provides access to EditorSettings, EditorFileSystem, EditorResourcePreview, ScriptEditor, the editor viewport, and information about scenes.

Note: This class shouldn't be instantiated directly. Instead, access the singleton directly by its name.

```
var editor_settings = EditorInterface.get_editor_settings()
```

```
// In C# you can access it via the static Singleton property.
EditorSettings settings = EditorInterface.Singleton.GetEditorSettings();
```

## Properties

bool | distraction_free_mode
bool | movie_maker_enabled

## Methods

void | add_root_node(node: Node)
Error | close_scene()
void | edit_node(node: Node)
void | edit_resource(resource: Resource)
void | edit_script(script: Script, line: int = -1, column: int = 0, grab_focus: bool = true)
Control | get_base_control() const
EditorCommandPalette | get_command_palette() const
String | get_current_directory() const
String | get_current_feature_profile() const
String | get_current_path() const
Node | get_edited_scene_root() const
String | get_editor_language() const
VBoxContainer | get_editor_main_screen() const
EditorPaths | get_editor_paths() const
float | get_editor_scale() const
EditorSettings | get_editor_settings() const
Theme | get_editor_theme() const
EditorToaster | get_editor_toaster() const
EditorUndoRedoManager | get_editor_undo_redo() const
SubViewport | get_editor_viewport_2d() const
SubViewport | get_editor_viewport_3d(idx: int = 0) const
FileSystemDock | get_file_system_dock() const
EditorInspector | get_inspector() const
float | get_node_3d_rotate_snap() const
float | get_node_3d_scale_snap() const
float | get_node_3d_translate_snap() const
Array[Node] | get_open_scene_roots() const
PackedStringArray | get_open_scenes() const
String | get_playing_scene() const
EditorFileSystem | get_resource_filesystem() const
EditorResourcePreview | get_resource_previewer() const
ScriptEditor | get_script_editor() const
PackedStringArray | get_selected_paths() const
EditorSelection | get_selection() const
PackedStringArray | get_unsaved_scenes() const
void | inspect_object(object: Object, for_property: String = "", inspector_only: bool = false)
bool | is_multi_window_enabled() const
bool | is_node_3d_snap_enabled() const
bool | is_object_edited(object: Object) const
bool | is_playing_scene() const
bool | is_plugin_enabled(plugin: String) const
Array[Texture2D] | make_mesh_previews(meshes: Array[Mesh], preview_size: int)
void | mark_scene_as_unsaved()
void | open_scene_from_path(scene_filepath: String, set_inherited: bool = false)
void | play_current_scene()
void | play_custom_scene(scene_filepath: String)
void | play_main_scene()
void | popup_create_dialog(callback: Callable, base_type: StringName = "", current_type: String = "", dialog_title: String = "", type_blocklist: Array[StringName] = [])
void | popup_dialog(dialog: Window, rect: Rect2i = Rect2i(0, 0, 0, 0))
void | popup_dialog_centered(dialog: Window, minsize: Vector2i = Vector2i(0, 0))
void | popup_dialog_centered_clamped(dialog: Window, minsize: Vector2i = Vector2i(0, 0), fallback_ratio: float = 0.75)
void | popup_dialog_centered_ratio(dialog: Window, ratio: float = 0.8)
void | popup_method_selector(object: Object, callback: Callable, current_value: String = "")
void | popup_node_selector(callback: Callable, valid_types: Array[StringName] = [], current_value: Node = null)
void | popup_property_selector(object: Object, callback: Callable, type_filter: PackedInt32Array = PackedInt32Array(), current_value: String = "")
void | popup_quick_open(callback: Callable, base_types: Array[StringName] = [])
void | reload_scene_from_path(scene_filepath: String)
void | restart_editor(save: bool = true)
void | save_all_scenes()
Error | save_scene()
void | save_scene_as(path: String, with_preview: bool = true)
void | select_file(file: String)
void | set_current_feature_profile(profile_name: String)
void | set_main_screen_editor(name: String)
void | set_object_edited(object: Object, edited: bool)
void | set_plugin_enabled(plugin: String, enabled: bool)
void | stop_playing_scene()

---

## Property Descriptions

bool distraction_free_mode 

- void set_distraction_free_mode(value: bool)
- bool is_distraction_free_mode_enabled()

If true, enables distraction-free mode which hides side docks to increase the space available for the main view.

---

bool movie_maker_enabled 

- void set_movie_maker_enabled(value: bool)
- bool is_movie_maker_enabled()

If true, the Movie Maker mode is enabled in the editor. See MovieWriter for more information.

---

## Method Descriptions

void add_root_node(node: Node) 

Makes node root of the currently opened scene. Only works if the scene is empty. If the node is a scene instance, an inheriting scene will be created.

---

Error close_scene() 

Closes the currently active scene, discarding any pending changes in the process. Returns @GlobalScope.OK on success or @GlobalScope.ERR_DOES_NOT_EXIST if there is no scene to close.

---

void edit_node(node: Node) 

Edits the given Node. The node will be also selected if it's inside the scene tree.

---

void edit_resource(resource: Resource) 

Edits the given Resource. If the resource is a Script you can also edit it with edit_script() to specify the line and column position.

---

void edit_script(script: Script, line: int = -1, column: int = 0, grab_focus: bool = true) 

Edits the given Script. The line and column on which to open the script can also be specified. The script will be open with the user-configured editor for the script's language which may be an external editor.

---

Control get_base_control() const 

Returns the main container of Godot editor's window. For example, you can use it to retrieve the size of the container and place your controls accordingly.

Warning: Removing and freeing this node will render the editor useless and may cause a crash.

---

EditorCommandPalette get_command_palette() const 

Returns the editor's EditorCommandPalette instance.

Warning: Removing and freeing this node will render a part of the editor useless and may cause a crash.

---

String get_current_directory() const 

Returns the current directory being viewed in the FileSystemDock. If a file is selected, its base directory will be returned using String.get_base_dir() instead.

---

String get_current_feature_profile() const 

Returns the name of the currently activated feature profile. If the default profile is currently active, an empty string is returned instead.

In order to get a reference to the EditorFeatureProfile, you must load the feature profile using EditorFeatureProfile.load_from_file().

Note: Feature profiles created via the user interface are loaded from the feature_profiles directory, as a file with the .profile extension. The editor configuration folder can be found by using EditorPaths.get_config_dir().

---

String get_current_path() const 

Returns the current path being viewed in the FileSystemDock.

---

Node get_edited_scene_root() const 

Returns the edited (current) scene's root Node.

---

String get_editor_language() const 

Returns the language currently used for the editor interface.

---

VBoxContainer get_editor_main_screen() const 

Returns the editor control responsible for main screen plugins and tools. Use it with plugins that implement EditorPlugin._has_main_screen().

Note: This node is a VBoxContainer, which means that if you add a Control child to it, you need to set the child's Control.size_flags_vertical to Control.SIZE_EXPAND_FILL to make it use the full available space.

Warning: Removing and freeing this node will render a part of the editor useless and may cause a crash.

---

EditorPaths get_editor_paths() const 

Returns the EditorPaths singleton.

---

float get_editor_scale() const 

Returns the actual scale of the editor UI (1.0 being 100% scale). This can be used to adjust position and dimensions of the UI added by plugins.

Note: This value is set via the EditorSettings.interface/editor/appearance/display_scale and EditorSettings.interface/editor/appearance/custom_display_scale settings. The editor must be restarted for changes to be properly applied.

---

EditorSettings get_editor_settings() const 

Returns the editor's EditorSettings instance.

---

Theme get_editor_theme() const 

Returns the editor's Theme.

Note: When creating custom editor UI, prefer accessing theme items directly from your GUI nodes using the get_theme_* methods.

---

EditorToaster get_editor_toaster() const 

Returns the editor's EditorToaster.

---

EditorUndoRedoManager get_editor_undo_redo() const 

Returns the editor's EditorUndoRedoManager.

---

SubViewport get_editor_viewport_2d() const 

Returns the 2D editor SubViewport. It does not have a camera. Instead, the view transforms are done directly and can be accessed with Viewport.global_canvas_transform.

---

SubViewport get_editor_viewport_3d(idx: int = 0) const 

Returns the specified 3D editor SubViewport, from 0 to 3. The viewport can be used to access the active editor cameras with Viewport.get_camera_3d().

---

FileSystemDock get_file_system_dock() const 

Returns the editor's FileSystemDock instance.

Warning: Removing and freeing this node will render a part of the editor useless and may cause a crash.

---

EditorInspector get_inspector() const 

Returns the editor's EditorInspector instance.

Warning: Removing and freeing this node will render a part of the editor useless and may cause a crash.

---

float get_node_3d_rotate_snap() const 

Returns the amount of degrees the 3D editor's rotational snapping is set to.

---

float get_node_3d_scale_snap() const 

Returns the amount of units the 3D editor's scale snapping is set to.

---

float get_node_3d_translate_snap() const 

Returns the amount of units the 3D editor's translation snapping is set to.

---

Array[Node] get_open_scene_roots() const 

Returns an array with references to the root nodes of the currently opened scenes.

---

PackedStringArray get_open_scenes() const 

Returns an array with the file paths of the currently opened scenes.

---

String get_playing_scene() const 

Returns the name of the scene that is being played. If no scene is currently being played, returns an empty string.

---

EditorFileSystem get_resource_filesystem() const 

Returns the editor's EditorFileSystem instance.

---

EditorResourcePreview get_resource_previewer() const 

Returns the editor's EditorResourcePreview instance.

---

ScriptEditor get_script_editor() const 

Returns the editor's ScriptEditor instance.

Warning: Removing and freeing this node will render a part of the editor useless and may cause a crash.

---

PackedStringArray get_selected_paths() const 

Returns an array containing the paths of the currently selected files (and directories) in the FileSystemDock.

---

EditorSelection get_selection() const 

Returns the editor's EditorSelection instance.

---

PackedStringArray get_unsaved_scenes() const 

Returns an array of file paths of currently unsaved scenes.

---

void inspect_object(object: Object, for_property: String = "", inspector_only: bool = false) 

Shows the given property on the given object in the editor's Inspector dock. If inspector_only is true, plugins will not attempt to edit object.

---

bool is_multi_window_enabled() const 

Returns true if multiple window support is enabled in the editor. Multiple window support is enabled if all of these statements are true:

- EditorSettings.interface/multi_window/enable is true.
- EditorSettings.interface/editor/display/single_window_mode is false.
- Viewport.gui_embed_subwindows is false. This is forced to true on platforms that don't support multiple windows such as Web, or when the --single-window command line argument is used.

---

bool is_node_3d_snap_enabled() const 

Returns true if the 3D editor currently has snapping mode enabled, and false otherwise.

---

bool is_object_edited(object: Object) const 

Returns true if the object has been marked as edited through set_object_edited().

---

bool is_playing_scene() const 

Returns true if a scene is currently being played, false otherwise. Paused scenes are considered as being played.

---

bool is_plugin_enabled(plugin: String) const 

Returns true if the specified plugin is enabled. The plugin name is the same as its directory name.

---

Array[Texture2D] make_mesh_previews(meshes: Array[Mesh], preview_size: int) 

Returns mesh previews rendered at the given size as an Array of Texture2Ds.

---

void mark_scene_as_unsaved() 

Marks the current scene tab as unsaved.

---

void open_scene_from_path(scene_filepath: String, set_inherited: bool = false) 

Opens the scene at the given path. If set_inherited is true, creates a new inherited scene.

---

void play_current_scene() 

Plays the currently active scene.

---

void play_custom_scene(scene_filepath: String) 

Plays the scene specified by its filepath.

---

void play_main_scene() 

Plays the main scene.

---

void popup_create_dialog(callback: Callable, base_type: StringName = "", current_type: String = "", dialog_title: String = "", type_blocklist: Array[StringName] = []) 

Experimental: This method may be changed or removed in future versions.

Pops up an editor dialog for creating an object.

The callback must take a single argument of type String, which will contain the type name of the selected object (or the script path of the type, if the type is created from a script), or be an empty string if no item is selected.

The base_type specifies the base type of objects to display. For example, if you set this to "Resource", all types derived from Resource will display in the create dialog.

The current_type will be passed in the search box of the create dialog, and the specified type can be immediately selected when the dialog pops up. If the current_type is not derived from base_type, there will be no result of the type in the dialog.

The dialog_title allows you to define a custom title for the dialog. This is useful if you want to accurately hint the usage of the dialog. If the dialog_title is an empty string, the dialog will use "Create New 'Base Type'" as the default title.

The type_blocklist contains a list of type names, and the types in the blocklist will be hidden from the create dialog.

Note: Trying to list the base type in the type_blocklist will hide all types derived from the base type from the create dialog.

---

void popup_dialog(dialog: Window, rect: Rect2i = Rect2i(0, 0, 0, 0)) 

Pops up the dialog in the editor UI with Window.popup_exclusive(). The dialog must have no current parent, otherwise the method fails.

See also Window.set_unparent_when_invisible().

---

void popup_dialog_centered(dialog: Window, minsize: Vector2i = Vector2i(0, 0)) 

Pops up the dialog in the editor UI with Window.popup_exclusive_centered(). The dialog must have no current parent, otherwise the method fails.

See also Window.set_unparent_when_invisible().

---

void popup_dialog_centered_clamped(dialog: Window, minsize: Vector2i = Vector2i(0, 0), fallback_ratio: float = 0.75) 

Pops up the dialog in the editor UI with Window.popup_exclusive_centered_clamped(). The dialog must have no current parent, otherwise the method fails.

See also Window.set_unparent_when_invisible().

---

void popup_dialog_centered_ratio(dialog: Window, ratio: float = 0.8) 

Pops up the dialog in the editor UI with Window.popup_exclusive_centered_ratio(). The dialog must have no current parent, otherwise the method fails.

See also Window.set_unparent_when_invisible().

---

void popup_method_selector(object: Object, callback: Callable, current_value: String = "") 

Pops up an editor dialog for selecting a method from object. The callback must take a single argument of type String which will contain the name of the selected method or be empty if the dialog is canceled. If current_value is provided, the method will be selected automatically in the method list, if it exists.

---

void popup_node_selector(callback: Callable, valid_types: Array[StringName] = [], current_value: Node = null) 

Pops up an editor dialog for selecting a Node from the edited scene. The callback must take a single argument of type NodePath. It is called on the selected NodePath or the empty path ^"" if the dialog is canceled. If valid_types is provided, the dialog will only show Nodes that match one of the listed Node types. If current_value is provided, the Node will be automatically selected in the tree, if it exists.

Example: Display the node selection dialog as soon as this node is added to the tree for the first time:

```gdscript
func _ready():
    if Engine.is_editor_hint():
        EditorInterface.popup_node_selector(_on_node_selected, ["Button"])
func _on_node_selected(node_path):
    if node_path.is_empty():
        print("node selection canceled")
    else:
        print("selected ", node_path)
```

---

void popup_property_selector(object: Object, callback: Callable, type_filter: PackedInt32Array = PackedInt32Array(), current_value: String = "") 

Pops up an editor dialog for selecting properties from object. The callback must take a single argument of type NodePath. It is called on the selected property path (see NodePath.get_as_property_path()) or the empty path ^"" if the dialog is canceled. If type_filter is provided, the dialog will only show properties that match one of the listed Variant.Type values. If current_value is provided, the property will be selected automatically in the property list, if it exists.

```gdscript
func _ready():
    if Engine.is_editor_hint():
        EditorInterface.popup_property_selector(this, _on_property_selected, [TYPE_INT])
func _on_property_selected(property_path):
    if property_path.is_empty():
        print("property selection canceled")
    else:
        print("selected ", property_path)
```

---

void popup_quick_open(callback: Callable, base_types: Array[StringName] = []) 

Pops up an editor dialog for quick selecting a resource file. The callback must take a single argument of type String which will contain the path of the selected resource or be empty if the dialog is canceled. If base_types is provided, the dialog will only show resources that match these types. Only types deriving from Resource are supported.

---

void reload_scene_from_path(scene_filepath: String) 

Reloads the scene at the given path. Fails if the scene is not open.

---

void restart_editor(save: bool = true) 

Restarts the editor. This closes the editor and then opens the same project. If save is true, the project will be saved before restarting.

---

void save_all_scenes() 

Saves all opened scenes in the editor.

---

Error save_scene() 

Saves the currently active scene. Returns either @GlobalScope.OK or @GlobalScope.ERR_CANT_CREATE.

---

void save_scene_as(path: String, with_preview: bool = true) 

Saves the currently active scene as a file at path.

---

void select_file(file: String) 

Selects the file, with the path provided by file, in the FileSystem dock.

---

void set_current_feature_profile(profile_name: String) 

Selects and activates the specified feature profile with the given profile_name. Set profile_name to an empty string to reset to the default feature profile.

A feature profile can be created programmatically using the EditorFeatureProfile class.

Note: The feature profile that gets activated must be located in the feature_profiles directory, as a file with the .profile extension. If a profile could not be found, an error occurs. The editor configuration folder can be found by using EditorPaths.get_config_dir().

---

void set_main_screen_editor(name: String) 

Sets the editor's current main screen to the one specified in name. name must match the title of the tab in question exactly (e.g. 2D, 3D, Script, Game, or Asset Store for default tabs).

---

void set_object_edited(object: Object, edited: bool) 

If edited is true, the object is marked as edited.

Note: This is primarily used by the editor for Resource based objects to track their modified state. For example, any changes to an open scene, a resource in the inspector, or an edited script will cause this method to be called with true. Saving the scene, script, or resource resets the edited state by calling this method with false.

Note: Each call to this method increments the object's edited version. This is used to track changes in the editor and to trigger when thumbnails should be regenerated for resources.

---

void set_plugin_enabled(plugin: String, enabled: bool) 

Sets the enabled status of a plugin. The plugin name is the same as its directory name.

---

void stop_playing_scene() 

Stops the scene that is currently playing.
# EditorNode3DGizmo

Inherits: Node3DGizmo < RefCounted < Object

Gizmo for editing Node3D objects.

## Description

Gizmo that is used for providing custom visualization and editing (handles and subgizmos) for Node3D objects. Can be overridden to create custom gizmos, but for simple gizmos creating an EditorNode3DGizmoPlugin is usually recommended.

## Methods

void | _begin_handle_action(id: int, secondary: bool) virtual
void | _commit_handle(id: int, secondary: bool, restore: Variant, cancel: bool) virtual
void | _commit_subgizmos(ids: PackedInt32Array, restores: Array[Transform3D], cancel: bool) virtual
String | _get_handle_name(id: int, secondary: bool) virtual const
Variant | _get_handle_value(id: int, secondary: bool) virtual const
Transform3D | _get_subgizmo_transform(id: int) virtual const
bool | _is_handle_highlighted(id: int, secondary: bool) virtual const
void | _redraw() virtual
void | _set_handle(id: int, secondary: bool, camera: Camera3D, point: Vector2) virtual
void | _set_subgizmo_transform(id: int, transform: Transform3D) virtual
PackedInt32Array | _subgizmos_intersect_frustum(camera: Camera3D, frustum: Array[Plane]) virtual const
int | _subgizmos_intersect_ray(camera: Camera3D, point: Vector2) virtual const
void | add_collision_segments(segments: PackedVector3Array)
void | add_collision_triangles(triangles: TriangleMesh)
void | add_handles(handles: PackedVector3Array, material: Material, ids: PackedInt32Array, billboard: bool = false, secondary: bool = false)
void | add_lines(lines: PackedVector3Array, material: Material, billboard: bool = false, modulate: Color = Color(1, 1, 1, 1))
void | add_mesh(mesh: Mesh, material: Material = null, transform: Transform3D = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0), skeleton: SkinReference = null)
void | add_unscaled_billboard(material: Material, default_scale: float = 1, modulate: Color = Color(1, 1, 1, 1))
void | clear()
Node3D | get_node_3d() const
EditorNode3DGizmoPlugin | get_plugin() const
PackedInt32Array | get_subgizmo_selection() const
bool | is_subgizmo_selected(id: int) const
void | set_hidden(hidden: bool)
void | set_node_3d(node: Node)

---

## Method Descriptions

void _begin_handle_action(id: int, secondary: bool) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _commit_handle(id: int, secondary: bool, restore: Variant, cancel: bool) virtual 

Override this method to commit a handle being edited (handles must have been previously added by add_handles()). This usually means creating an UndoRedo action for the change, using the current handle value as "do" and the restore argument as "undo".

If the cancel argument is true, the restore value should be directly set, without any UndoRedo action.

The secondary argument is true when the committed handle is secondary (see add_handles() for more information).

---

void _commit_subgizmos(ids: PackedInt32Array, restores: Array[Transform3D], cancel: bool) virtual 

Override this method to commit a group of subgizmos being edited (see _subgizmos_intersect_ray() and _subgizmos_intersect_frustum()). This usually means creating an UndoRedo action for the change, using the current transforms as "do" and the restores transforms as "undo".

If the cancel argument is true, the restores transforms should be directly set, without any UndoRedo action.

---

String _get_handle_name(id: int, secondary: bool) virtual const 

Override this method to return the name of an edited handle (handles must have been previously added by add_handles()). Handles can be named for reference to the user when editing.

The secondary argument is true when the requested handle is secondary (see add_handles() for more information).

---

Variant _get_handle_value(id: int, secondary: bool) virtual const 

Override this method to return the current value of a handle. This value will be requested at the start of an edit and used as the restore argument in _commit_handle().

The secondary argument is true when the requested handle is secondary (see add_handles() for more information).

---

Transform3D _get_subgizmo_transform(id: int) virtual const 

Override this method to return the current transform of a subgizmo. This transform will be requested at the start of an edit and used as the restore argument in _commit_subgizmos().

---

bool _is_handle_highlighted(id: int, secondary: bool) virtual const 

Override this method to return true whenever the given handle should be highlighted in the editor.

The secondary argument is true when the requested handle is secondary (see add_handles() for more information).

---

void _redraw() virtual 

Override this method to add all the gizmo elements whenever a gizmo update is requested. It's common to call clear() at the beginning of this method and then add visual elements depending on the node's properties.

---

void _set_handle(id: int, secondary: bool, camera: Camera3D, point: Vector2) virtual 

Override this method to update the node properties when the user drags a gizmo handle (previously added with add_handles()). The provided point is the mouse position in screen coordinates and the camera can be used to convert it to raycasts.

The secondary argument is true when the edited handle is secondary (see add_handles() for more information).

---

void _set_subgizmo_transform(id: int, transform: Transform3D) virtual 

Override this method to update the node properties during subgizmo editing (see _subgizmos_intersect_ray() and _subgizmos_intersect_frustum()). The transform is given in the Node3D's local coordinate system.

---

PackedInt32Array _subgizmos_intersect_frustum(camera: Camera3D, frustum: Array[Plane]) virtual const 

Override this method to allow selecting subgizmos using mouse drag box selection. Given a camera and a frustum, this method should return which subgizmos are contained within the frustum. The frustum argument consists of an array with all the Planes that make up the selection frustum. The returned value should contain a list of unique subgizmo identifiers, which can have any non-negative value and will be used in other virtual methods like _get_subgizmo_transform() or _commit_subgizmos().

---

int _subgizmos_intersect_ray(camera: Camera3D, point: Vector2) virtual const 

Override this method to allow selecting subgizmos using mouse clicks. Given a camera and a point in screen coordinates, this method should return which subgizmo should be selected. The returned value should be a unique subgizmo identifier, which can have any non-negative value and will be used in other virtual methods like _get_subgizmo_transform() or _commit_subgizmos().

---

void add_collision_segments(segments: PackedVector3Array) 

Adds the specified segments to the gizmo's collision shape for picking. Call this method during _redraw().

---

void add_collision_triangles(triangles: TriangleMesh) 

Adds collision triangles to the gizmo for picking. A TriangleMesh can be generated from a regular Mesh too. Call this method during _redraw().

---

void add_handles(handles: PackedVector3Array, material: Material, ids: PackedInt32Array, billboard: bool = false, secondary: bool = false) 

Adds a list of handles (points) which can be used to edit the properties of the gizmo's Node3D. The ids argument can be used to specify a custom identifier for each handle, if an empty array is passed, the ids will be assigned automatically from the handles argument order.

The secondary argument marks the added handles as secondary, meaning they will normally have lower selection priority than regular handles. When the user is holding the shift key secondary handles will switch to have higher priority than regular handles. This change in priority can be used to place multiple handles at the same point while still giving the user control on their selection.

There are virtual methods which will be called upon editing of these handles. Call this method during _redraw().

---

void add_lines(lines: PackedVector3Array, material: Material, billboard: bool = false, modulate: Color = Color(1, 1, 1, 1)) 

Adds lines to the gizmo (as sets of 2 points), with a given material. The lines are used for visualizing the gizmo. Call this method during _redraw().

---

void add_mesh(mesh: Mesh, material: Material = null, transform: Transform3D = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0), skeleton: SkinReference = null) 

Adds a mesh to the gizmo with the specified material, local transform and skeleton. Call this method during _redraw().

---

void add_unscaled_billboard(material: Material, default_scale: float = 1, modulate: Color = Color(1, 1, 1, 1)) 

Adds an unscaled billboard for visualization and selection. Call this method during _redraw().

---

void clear() 

Removes everything in the gizmo including meshes, collisions and handles.

---

Node3D get_node_3d() const 

Returns the Node3D node associated with this gizmo.

---

EditorNode3DGizmoPlugin get_plugin() const 

Returns the EditorNode3DGizmoPlugin that owns this gizmo. It's useful to retrieve materials using EditorNode3DGizmoPlugin.get_material().

---

PackedInt32Array get_subgizmo_selection() const 

Returns a list of the currently selected subgizmos. Can be used to highlight selected elements during _redraw().

---

bool is_subgizmo_selected(id: int) const 

Returns true if the given subgizmo is currently selected. Can be used to highlight selected elements during _redraw().

---

void set_hidden(hidden: bool) 

Sets the gizmo's hidden state. If true, the gizmo will be hidden. If false, it will be shown.

---

void set_node_3d(node: Node) 

Sets the reference Node3D node for the gizmo. node must inherit from Node3D.
# EditorPaths

Inherits: Object

Editor-only singleton that returns paths to various OS-specific data folders and files.

## Description

This editor-only singleton returns OS-specific paths to various data folders and files. It can be used in editor plugins to ensure files are saved in the correct location on each operating system.

Note: This singleton is not accessible in exported projects. Attempting to access it in an exported project will result in a script error as the singleton won't be declared. To prevent script errors in exported projects, use Engine.has_singleton() to check whether the singleton is available before using it.

Note: On the Linux/BSD platform, Godot complies with the XDG Base Directory Specification [https://specifications.freedesktop.org/basedir-spec/basedir-spec-latest.html]. You can override environment variables following the specification to change the editor and project data paths.

## Tutorials

- File paths in Godot projects

## Methods

String | get_cache_dir() const
String | get_config_dir() const
String | get_data_dir() const
String | get_project_settings_dir() const
String | get_self_contained_file() const
bool | is_self_contained() const

---

## Method Descriptions

String get_cache_dir() const 

Returns the absolute path to the user's cache folder. This folder should be used for temporary data that can be removed safely whenever the editor is closed (such as generated resource thumbnails).

Default paths per platform:

```
- Windows: %LOCALAPPDATA%\Godot\
- macOS: ~/Library/Caches/Godot/
- Linux: ~/.cache/godot/
```

---

String get_config_dir() const 

Returns the absolute path to the user's configuration folder. This folder should be used for persistent user configuration files.

Default paths per platform:

```
- Windows: %APPDATA%\Godot\                    (same as `get_data_dir()`)
- macOS: ~/Library/Application Support/Godot/  (same as `get_data_dir()`)
- Linux: ~/.config/godot/
```

---

String get_data_dir() const 

Returns the absolute path to the user's data folder. This folder should be used for persistent user data files such as installed export templates.

Default paths per platform:

```
- Windows: %APPDATA%\Godot\                    (same as `get_config_dir()`)
- macOS: ~/Library/Application Support/Godot/  (same as `get_config_dir()`)
- Linux: ~/.local/share/godot/
```

---

String get_project_settings_dir() const 

Returns the relative path to the editor settings for this project. This is usually "res://.godot/editor". Projects all have a unique subdirectory inside the settings path where project-specific editor settings are saved.

---

String get_self_contained_file() const 

Returns the absolute path to the self-contained file that makes the current Godot editor instance be considered as self-contained. Returns an empty string if the current Godot editor instance isn't self-contained. See also is_self_contained().

---

bool is_self_contained() const 

Returns true if the editor is marked as self-contained, false otherwise. When self-contained mode is enabled, user configuration, data and cache files are saved in an editor_data/ folder next to the editor binary. This makes portable usage easier and ensures the Godot editor minimizes file writes outside its own folder. Self-contained mode is not available for exported projects.

Self-contained mode can be enabled by creating a file named ._sc_ or _sc_ in the same folder as the editor binary or macOS .app bundle while the editor is not running. See also get_self_contained_file().

Note: On macOS, quarantine flag should be manually removed before using self-contained mode, see Running on macOS [https://docs.godotengine.org/en/stable/tutorials/export/running_on_macos.html].

Note: On macOS, placing _sc_ or any other file inside .app bundle will break digital signature and make it non-portable, consider placing it in the same folder as the .app bundle instead.

Note: The Steam release of Godot uses self-contained mode by default.
# EditorResourceConversionPlugin

Inherits: RefCounted < Object

Plugin for adding custom converters from one resource format to another in the editor resource picker context menu; for example, converting a StandardMaterial3D to a ShaderMaterial.

## Description

EditorResourceConversionPlugin is invoked when the context menu is brought up for a resource in the editor inspector. Relevant conversion plugins will appear as menu options to convert the given resource to a target type.

Below shows an example of a basic plugin that will convert an ImageTexture to a PortableCompressedTexture2D.

```
extends EditorResourceConversionPlugin
func _handles(resource: Resource):
    return resource is ImageTexture
func _converts_to():
    return "PortableCompressedTexture2D"
func _convert(itex: Resource):
    var ptex = PortableCompressedTexture2D.new()
    ptex.create_from_image(itex.get_image(), PortableCompressedTexture2D.COMPRESSION_MODE_LOSSLESS)
    return ptex
```

To use an EditorResourceConversionPlugin, register it using the EditorPlugin.add_resource_conversion_plugin() method first.

## Methods

Resource | _convert(resource: Resource) virtual const
String | _converts_to() virtual const
bool | _handles(resource: Resource) virtual const

---

## Method Descriptions

Resource _convert(resource: Resource) virtual const 

Takes an input Resource and converts it to the type given in _converts_to(). The returned Resource is the result of the conversion, and the input Resource remains unchanged.

---

String _converts_to() virtual const 

Returns the class name of the target type of Resource that this plugin converts source resources to.

---

bool _handles(resource: Resource) virtual const 

Called to determine whether a particular Resource can be converted to the target resource type by this plugin.
# EditorResourcePreviewGenerator

Inherits: RefCounted < Object

Custom generator of previews.

## Description

Custom code to generate previews. Check EditorSettings.filesystem/file_dialog/thumbnail_size to find a proper size to generate previews at.

## Methods

bool | _can_generate_small_preview() virtual const
Texture2D | _generate(resource: Resource, size: Vector2i, metadata: Dictionary) virtual required const
Texture2D | _generate_from_path(path: String, size: Vector2i, metadata: Dictionary) virtual const
bool | _generate_small_preview_automatically() virtual const
bool | _handles(type: String) virtual required const
void | request_draw_and_wait(viewport: RID) const

---

## Method Descriptions

bool _can_generate_small_preview() virtual const 

If this function returns true, the generator will call _generate() or _generate_from_path() for small previews as well.

By default, it returns false.

---

Texture2D _generate(resource: Resource, size: Vector2i, metadata: Dictionary) virtual required const 

Generate a preview from a given resource with the specified size. This must always be implemented.

Returning null is an OK way to fail and let another generator take care.

Care must be taken because this function is always called from a thread (not the main thread).

metadata dictionary can be modified to store file-specific metadata that can be used in EditorResourceTooltipPlugin._make_tooltip_for_path() (like image size, sample length etc.).

---

Texture2D _generate_from_path(path: String, size: Vector2i, metadata: Dictionary) virtual const 

Generate a preview directly from a path with the specified size. Implementing this is optional, as default code will load and call _generate().

Returning null is an OK way to fail and let another generator take care.

Care must be taken because this function is always called from a thread (not the main thread).

metadata dictionary can be modified to store file-specific metadata that can be used in EditorResourceTooltipPlugin._make_tooltip_for_path() (like image size, sample length etc.).

---

bool _generate_small_preview_automatically() virtual const 

If this function returns true, the generator will automatically generate the small previews from the normal preview texture generated by the methods _generate() or _generate_from_path().

By default, it returns false.

---

bool _handles(type: String) virtual required const 

Returns true if your generator supports the resource of type type.

---

void request_draw_and_wait(viewport: RID) const 

Call from within _generate() to request the rendering server draw to the viewport.
# EditorResourceTooltipPlugin

Inherits: RefCounted < Object

A plugin that advanced tooltip for its handled resource type.

## Description

Resource tooltip plugins are used by FileSystemDock to generate customized tooltips for specific resources. E.g. tooltip for a Texture2D displays a bigger preview and the texture's dimensions.

A plugin must be first registered with FileSystemDock.add_resource_tooltip_plugin(). When the user hovers a resource in filesystem dock which is handled by the plugin, _make_tooltip_for_path() is called to create the tooltip. It works similarly to Control._make_custom_tooltip().

## Methods

bool | _handles(type: String) virtual const
Control | _make_tooltip_for_path(path: String, metadata: Dictionary, base: Control) virtual const
void | request_thumbnail(path: String, control: TextureRect) const

---

## Method Descriptions

bool _handles(type: String) virtual const 

Return true if the plugin is going to handle the given Resource type.

---

Control _make_tooltip_for_path(path: String, metadata: Dictionary, base: Control) virtual const 

Create and return a tooltip that will be displayed when the user hovers a resource under the given path in filesystem dock.

The metadata dictionary is provided by preview generator (see EditorResourcePreviewGenerator._generate()).

base is the base default tooltip, which is a VBoxContainer with a file name, type and size labels. If another plugin handled the same file type, base will be output from the previous plugin. For best result, make sure the base tooltip is part of the returned Control.

Note: It's unadvised to use ResourceLoader.load(), especially with heavy resources like models or textures, because it will make the editor unresponsive when creating the tooltip. You can use request_thumbnail() if you want to display a preview in your tooltip.

Note: If you decide to discard the base, make sure to call Node.queue_free(), because it's not freed automatically.

```gdscript
func _make_tooltip_for_path(path, metadata, base):
    var t_rect = TextureRect.new()
    request_thumbnail(path, t_rect)
    base.add_child(t_rect) # The TextureRect will appear at the bottom of the tooltip.
    return base
```

---

void request_thumbnail(path: String, control: TextureRect) const 

Requests a thumbnail for the given TextureRect. The thumbnail is created asynchronously by EditorResourcePreview and automatically set when available.
# EditorSceneFormatImporter

Inherits: RefCounted < Object

Inherited By: EditorSceneFormatImporterBlend, EditorSceneFormatImporterFBX2GLTF, EditorSceneFormatImporterGLTF, EditorSceneFormatImporterUFBX

Imports scenes from third-parties' 3D files.

## Description

EditorSceneFormatImporter allows to define an importer script for a third-party 3D format.

To use EditorSceneFormatImporter, register it using the EditorPlugin.add_scene_format_importer_plugin() method first.

## Methods

PackedStringArray | _get_extensions() virtual required const
void | _get_import_options(path: String) virtual
Variant | _get_option_visibility(path: String, for_animation: bool, option: String) virtual const
Object | _import_scene(path: String, flags: int, options: Dictionary) virtual required
void | add_import_option(name: String, value: Variant)
void | add_import_option_advanced(type: Variant.Type, name: String, default_value: Variant, hint: PropertyHint = 0, hint_string: String = "", usage_flags: int = 6)

---

## Enumerations

flags ImportFlags: 

ImportFlags IMPORT_SCENE = 1

Unused flag (this has no effect when enabled).

ImportFlags IMPORT_ANIMATION = 2

Import animations from the 3D scene. When importing a scene as an AnimationLibrary, this flag is always enabled.

ImportFlags IMPORT_FAIL_ON_MISSING_DEPENDENCIES = 4

Unused flag (this has no effect when enabled).

ImportFlags IMPORT_GENERATE_TANGENT_ARRAYS = 8

If true, generate vertex tangents using Mikktspace [http://www.mikktspace.com/] if the input meshes don't have tangent data. When possible, it's recommended to let the 3D modeling software generate tangents on export instead of relying on this option. Tangents are required for correct display of normal and height maps, along with any material/shader features that require tangents.

If you don't need material features that require tangents, disabling this can reduce output file size and speed up importing if the source 3D file doesn't contain tangents.

ImportFlags IMPORT_USE_NAMED_SKIN_BINDS = 16

If checked, use named Skins for animation. The MeshInstance3D node contains 3 properties of relevance here: a skeleton NodePath pointing to the Skeleton3D node (usually ..), a mesh, and a skin:

- The Skeleton3D node contains a list of bones with names, their pose and rest, a name, and a parent bone.
- The mesh is all of the raw vertex data needed to display a mesh. In terms of the mesh, it knows how vertices are weight-painted and uses some internal numbering often imported from 3D modeling software.
- The skin contains the information necessary to bind this mesh onto this Skeleton3D. For each of the internal bone IDs chosen by the 3D modeling software, it contains two things. Firstly, a matrix known as the Bind Pose Matrix, Inverse Bind Matrix, or IBM for short. Secondly, the Skin contains each bone's name (if this flag is enabled), or the bone's index within the Skeleton3D list (if this flag is disabled).

Together, this information is enough to tell Godot how to use the bone poses in the Skeleton3D node to render the mesh from each MeshInstance3D. Note that each MeshInstance3D may share binds, as is common in models exported from Blender, or each MeshInstance3D may use a separate Skin object, as is common in models exported from other tools such as Maya.

ImportFlags IMPORT_DISCARD_MESHES_AND_MATERIALS = 32

Ignore meshes and materials on import. When importing a scene as an AnimationLibrary, this flag is always enabled.

ImportFlags IMPORT_FORCE_DISABLE_MESH_COMPRESSION = 64

If true, mesh compression will not be used. Consider enabling if you notice blocky artifacts in your mesh normals or UVs, or if you have meshes that are larger than a few thousand meters in each direction.

---

## Method Descriptions

PackedStringArray _get_extensions() virtual required const 

Return supported file extensions for this scene importer.

---

void _get_import_options(path: String) virtual 

Override to add general import options. These will appear in the main import dock on the editor. Add options via add_import_option() and add_import_option_advanced().

Note: All EditorSceneFormatImporter and EditorScenePostImportPlugin instances will add options for all files. It is good practice to check the file extension when path is non-empty.

When the user is editing project settings, path will be empty. It is recommended to add all options when path is empty to allow the user to customize Import Defaults.

---

Variant _get_option_visibility(path: String, for_animation: bool, option: String) virtual const 

Should return true to show the given option, false to hide the given option, or null to ignore.

---

Object _import_scene(path: String, flags: int, options: Dictionary) virtual required 

Perform the bulk of the scene import logic here, for example using GLTFDocument or FBXDocument.

---

void add_import_option(name: String, value: Variant) 

Add a specific import option (name and default value only). This function can only be called from _get_import_options().

---

void add_import_option_advanced(type: Variant.Type, name: String, default_value: Variant, hint: PropertyHint = 0, hint_string: String = "", usage_flags: int = 6) 

Add a specific import option. This function can only be called from _get_import_options().
# EditorSceneFormatImporterBlend

Inherits: EditorSceneFormatImporter < RefCounted < Object

Importer for Blender's .blend scene file format.

## Description

Imports Blender scenes in the .blend file format through the glTF 2.0 3D import pipeline. This importer requires Blender to be installed by the user, so that it can be used to export the scene as glTF 2.0.

The location of the Blender binary is set via the EditorSettings.filesystem/import/blender/blender_path setting.

This importer is only used if ProjectSettings.filesystem/import/blender/enabled is enabled, otherwise .blend files present in the project folder are not imported.

Blend import requires Blender 3.0.

Internally, the EditorSceneFormatImporterBlend uses the Blender glTF "Use Original" mode to reference external textures.
# EditorSceneFormatImporterFBX2GLTF

Inherits: EditorSceneFormatImporter < RefCounted < Object

Importer for the .fbx scene file format.

## Description

Imports Autodesk FBX 3D scenes by way of converting them to glTF 2.0 using the FBX2glTF command line tool.

The location of the FBX2glTF binary is set via the EditorSettings.filesystem/import/fbx/fbx2gltf_path editor setting.

This importer is only used if ProjectSettings.filesystem/import/fbx2gltf/enabled is set to true.
# EditorSceneFormatImporterGLTF

Inherits: EditorSceneFormatImporter < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# EditorSceneFormatImporterUFBX

Experimental: This class may be changed or removed in future versions.

Inherits: EditorSceneFormatImporter < RefCounted < Object

Import FBX files using the ufbx library.

## Description

EditorSceneFormatImporterUFBX is designed to load FBX files and supports both binary and ASCII FBX files from version 3000 onward. This class supports various 3D object types like meshes, skins, blend shapes, materials, and rigging information. The class aims for feature parity with the official FBX SDK and supports FBX 7.4 specifications.
# EditorScenePostImport

Inherits: RefCounted < Object

Post-processes scenes after import.

## Description

Imported scenes can be automatically modified right after import by setting their Custom Script Import property to a tool script that inherits from this class.

The _post_import() callback receives the imported scene's root node and returns the modified version of the scene:

```
@tool # Needed so it runs in editor.
extends EditorScenePostImport
# This sample changes all node names.
# Called right after the scene is imported and gets the root node.
func _post_import(scene):
    # Change all node names to "modified_[oldnodename]"
    iterate(scene)
    return scene # Remember to return the imported scene
func iterate(node):
    if node != null:
        node.name = "modified_" + node.name
        for child in node.get_children():
            iterate(child)
```

```
using Godot;
// This sample changes all node names.
// Called right after the scene is imported and gets the root node.
[Tool]
public partial class NodeRenamer : EditorScenePostImport
{
    public override GodotObject _PostImport(Node scene)
    {
        // Change all node names to "modified_[oldnodename]"
        Iterate(scene);
        return scene; // Remember to return the imported scene
    }
    public void Iterate(Node node)
    {
        if (node != null)
        {
            node.Name = $"modified_{node.Name}";
            foreach (Node child in node.GetChildren())
            {
                Iterate(child);
            }
        }
    }
}
```

## Tutorials

- Importing 3D scenes: Configuration: Using import scripts for automation

## Methods

Object | _post_import(scene: Node) virtual
String | get_source_file() const

---

## Method Descriptions

Object _post_import(scene: Node) virtual 

Called after the scene was imported. This method must return the modified version of the scene.

---

String get_source_file() const 

Returns the source file path which got imported (e.g. res://scene.dae).
# EditorScenePostImportPlugin

Inherits: RefCounted < Object

Plugin to control and modifying the process of importing a scene.

## Description

This plugin type exists to modify the process of importing scenes, allowing to change the content as well as add importer options at every stage of the process.

## Methods

void | _get_import_options(path: String) virtual
void | _get_internal_import_options(category: int) virtual
Variant | _get_internal_option_update_view_required(category: int, option: String) virtual const
Variant | _get_internal_option_visibility(category: int, for_animation: bool, option: String) virtual const
Variant | _get_option_visibility(path: String, for_animation: bool, option: String) virtual const
void | _internal_process(category: int, base_node: Node, node: Node, resource: Resource) virtual
void | _post_process(scene: Node) virtual
void | _pre_process(scene: Node) virtual
void | add_import_option(name: String, value: Variant)
void | add_import_option_advanced(type: Variant.Type, name: String, default_value: Variant, hint: PropertyHint = 0, hint_string: String = "", usage_flags: int = 6)
Variant | get_option_value(name: StringName) const

---

## Enumerations

enum InternalImportCategory
InternalImportCategory INTERNAL_IMPORT_CATEGORY_NODE = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

InternalImportCategory INTERNAL_IMPORT_CATEGORY_MESH_3D_NODE = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

InternalImportCategory INTERNAL_IMPORT_CATEGORY_MESH = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

InternalImportCategory INTERNAL_IMPORT_CATEGORY_MATERIAL = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

InternalImportCategory INTERNAL_IMPORT_CATEGORY_ANIMATION = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

InternalImportCategory INTERNAL_IMPORT_CATEGORY_ANIMATION_NODE = 5

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

InternalImportCategory INTERNAL_IMPORT_CATEGORY_SKELETON_3D_NODE = 6

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

InternalImportCategory INTERNAL_IMPORT_CATEGORY_MAX = 7

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

void _get_import_options(path: String) virtual 

Override to add general import options. These will appear in the main import dock on the editor. Add options via add_import_option() and add_import_option_advanced().

---

void _get_internal_import_options(category: int) virtual 

Override to add internal import options. These will appear in the 3D scene import dialog. Add options via add_import_option() and add_import_option_advanced().

---

Variant _get_internal_option_update_view_required(category: int, option: String) virtual const 

Should return true if the 3D view of the import dialog needs to update when changing the given option.

---

Variant _get_internal_option_visibility(category: int, for_animation: bool, option: String) virtual const 

Should return true to show the given option, false to hide the given option, or null to ignore.

---

Variant _get_option_visibility(path: String, for_animation: bool, option: String) virtual const 

Should return true to show the given option, false to hide the given option, or null to ignore.

---

void _internal_process(category: int, base_node: Node, node: Node, resource: Resource) virtual 

Process a specific node or resource for a given category.

---

void _post_process(scene: Node) virtual 

Post-process the scene. This function is called after the final scene has been configured.

---

void _pre_process(scene: Node) virtual 

Pre-process the scene. This function is called right after the scene format loader loaded the scene and no changes have been made.

Pre-process may be used to adjust internal import options in the "nodes", "meshes", "animations" or "materials" keys inside get_option_value("_subresources").

---

void add_import_option(name: String, value: Variant) 

Add a specific import option (name and default value only). This function can only be called from _get_import_options() and _get_internal_import_options().

---

void add_import_option_advanced(type: Variant.Type, name: String, default_value: Variant, hint: PropertyHint = 0, hint_string: String = "", usage_flags: int = 6) 

Add a specific import option. This function can only be called from _get_import_options() and _get_internal_import_options().

---

Variant get_option_value(name: StringName) const 

Query the value of an option. This function can only be called from those querying visibility, or processing.
# EditorScript

Inherits: RefCounted < Object

Base script that can be used to add extension functions to the editor.

## Description

Scripts extending this class and implementing its _run() method can be executed from the Script Editor's File > Run menu option (or by pressing Ctrl + Shift + X) while the editor is running. This is useful for adding custom in-editor functionality to Godot. For more complex additions, consider using EditorPlugins instead.

If a script extending this class also has a global class name, it will be included in the editor's command palette.

Note: Extending scripts need to have tool mode enabled.

Example: Running the following script prints "Hello from the Godot Editor!":

```
@tool
extends EditorScript
func _run():
    print("Hello from the Godot Editor!")
```

```
using Godot;
[Tool]
public partial class HelloEditor : EditorScript
{
    public override void _Run()
    {
        GD.Print("Hello from the Godot Editor!");
    }
}
```

Note: EditorScript is RefCounted, meaning it is destroyed when nothing references it. This can cause errors during asynchronous operations if there are no references to the script.

## Methods

void | _run() virtual required
void | add_root_node(node: Node)
EditorInterface | get_editor_interface() const
Node | get_scene() const

---

## Method Descriptions

void _run() virtual required 

This method is executed by the Editor when File > Run is used.

---

void add_root_node(node: Node) 

Deprecated: Use EditorInterface.add_root_node() instead.

Makes node root of the currently opened scene. Only works if the scene is empty. If the node is a scene instance, an inheriting scene will be created.

---

EditorInterface get_editor_interface() const 

Deprecated: EditorInterface is a global singleton and can be accessed directly by its name.

Returns the EditorInterface singleton instance.

---

Node get_scene() const 

Deprecated: Use EditorInterface.get_edited_scene_root() instead.

Returns the edited (current) scene's root Node. Equivalent of EditorInterface.get_edited_scene_root().
# EditorSelection

Inherits: Object

Manages the SceneTree selection in the editor.

## Description

This object manages the SceneTree selection in the editor.

Note: This class shouldn't be instantiated directly. Instead, access the singleton using EditorInterface.get_selection().

## Methods

void | add_node(node: Node)
void | clear()
Array[Node] | get_selected_nodes()
Array[Node] | get_top_selected_nodes()
Array[Node] | get_transformable_selected_nodes()
void | remove_node(node: Node)

---

## Signals

selection_changed() 

Emitted when the selection changes.

---

## Method Descriptions

void add_node(node: Node) 

Adds a node to the selection.

Note: The newly selected node will not be automatically edited in the inspector. If you want to edit a node, use EditorInterface.edit_node().

---

void clear() 

Clear the selection.

---

Array[Node] get_selected_nodes() 

Returns the list of selected nodes.

---

Array[Node] get_top_selected_nodes() 

Returns the list of top selected nodes only, excluding any children. This is useful for performing transform operations (moving them, rotating, etc.).

For example, if there is a node A with a child B and a sibling C, then selecting all three will cause this method to return only A and C. Changing the global transform of A will affect the global transform of B, so there is no need to change B separately.

---

Array[Node] get_transformable_selected_nodes() 

Deprecated: Use get_top_selected_nodes() instead.

Returns the list of top selected nodes only, excluding any children. This is useful for performing transform operations (moving them, rotating, etc.). See get_top_selected_nodes().

---

void remove_node(node: Node) 

Removes a node from the selection.
# EditorTranslationParserPlugin

Inherits: RefCounted < Object

Plugin for adding custom parsers to extract strings that are to be translated from custom files (.csv, .json etc.).

## Description

EditorTranslationParserPlugin is invoked when a file is being parsed to extract strings that require translation. To define the parsing and string extraction logic, override the _parse_file() method in script.

The return value should be an Array of PackedStringArrays, one for each extracted translatable string. Each entry should contain [msgid, msgctxt, msgid_plural, comment, source_line], where all except msgid are optional. Empty strings will be ignored.

The extracted strings will be written into a translation template file selected by user under "Template Generation" in "Localization" tab in "Project Settings" menu.

Below shows an example of a custom parser that extracts strings from a CSV file to write into a template.

```
@tool
extends EditorTranslationParserPlugin
func _parse_file(path):
    var ret: Array[PackedStringArray] = []
    var file = FileAccess.open(path, FileAccess.READ)
    var text = file.get_as_text()
    var split_strs = text.split(",", false)
    for s in split_strs:
        ret.append(PackedStringArray([s]))
        #print("Extracted string: " + s)
    return ret
func _get_recognized_extensions():
    return ["csv"]
```

```
using Godot;
[Tool]
public partial class CustomParser : EditorTranslationParserPlugin
{
    public override Godot.Collections.Array _ParseFile(string path)
    {
        Godot.Collections.Array ret;
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        string text = file.GetAsText();
        string[] splitStrs = text.Split(",", allowEmpty: false);
        foreach (string s in splitStrs)
        {
            ret.Add([s]);
            //GD.Print($"Extracted string: {s}");
        }
        return ret;
    }
    public override string[] _GetRecognizedExtensions()
    {
        return ["csv"];
    }
}
```

To add a translatable string associated with a context, plural, comment, or source line:

```
# This will add a message with msgid "Test 1", msgctxt "context", msgid_plural "test 1 plurals", comment "test 1 comment", and source line "7".
ret.append(PackedStringArray(["Test 1", "context", "test 1 plurals", "test 1 comment", "7"]))
# This will add a message with msgid "A test without context" and msgid_plural "plurals".
ret.append(PackedStringArray(["A test without context", "", "plurals"]))
# This will add a message with msgid "Only with context" and msgctxt "a friendly context".
ret.append(PackedStringArray(["Only with context", "a friendly context"]))
```

```
// This will add a message with msgid "Test 1", msgctxt "context", msgid_plural "test 1 plurals", comment "test 1 comment", and source line "7".
ret.Add(["Test 1", "context", "test 1 plurals", "test 1 comment", "7"]);
// This will add a message with msgid "A test without context" and msgid_plural "plurals".
ret.Add(["A test without context", "", "plurals"]);
// This will add a message with msgid "Only with context" and msgctxt "a friendly context".
ret.Add(["Only with context", "a friendly context"]);
```

Note: If you override parsing logic for standard script types (GDScript, C#, etc.), it would be better to load the path argument using ResourceLoader.load(). This is because built-in scripts are loaded as Resource type, not FileAccess type. For example:

```
func _parse_file(path):
    var res = ResourceLoader.load(path, "Script")
    var text = res.source_code
    # Parsing logic.
func _get_recognized_extensions():
    return ["gd"]
```

```
public override Godot.Collections.Array _ParseFile(string path)
{
    var res = ResourceLoader.Load(path, "Script");
    string text = res.SourceCode;
    // Parsing logic.
}
public override string[] _GetRecognizedExtensions()
{
    return ["gd"];
}
```

Alternatively, the plugin can directly modify the final list of strings, by implementing _customize_strings().

To use EditorTranslationParserPlugin, register it using the EditorPlugin.add_translation_parser_plugin() method first.

## Methods

Array[PackedStringArray] | _customize_strings(strings: Array[PackedStringArray]) virtual const
PackedStringArray | _get_recognized_extensions() virtual const
Array[PackedStringArray] | _parse_file(path: String) virtual

---

## Method Descriptions

Array[PackedStringArray] _customize_strings(strings: Array[PackedStringArray]) virtual const 

Called after parsing all files. You can modify the strings array to add or remove entries from the final list of strings, then return it after modifications. Each entry is a PackedStringArray like explained in the EditorTranslationParserPlugin's description.

```gdscript
@tool
extends EditorTranslationParserPlugin
func _customize_strings(strings):
    # Add new string.
    strings.append(["Test 1", "context", "test 1 plurals", "test 1 comment"])
    # Remove all strings that begin with $.
    strings = strings.filter(func(s): return not s[0].begins_with("$"))
    return strings
```

---

PackedStringArray _get_recognized_extensions() virtual const 

Gets the list of file extensions to associate with this parser, e.g. ["csv"].

---

Array[PackedStringArray] _parse_file(path: String) virtual 

Override this method to define a custom parsing logic to extract the translatable strings.
# EditorUndoRedoManager

Inherits: Object

Manages undo history of scenes opened in the editor.

## Description

EditorUndoRedoManager is a manager for UndoRedo objects associated with edited scenes. Each scene has its own undo history and EditorUndoRedoManager ensures that each action performed in the editor gets associated with a proper scene. For actions not related to scenes (ProjectSettings edits, external resources, etc.), a separate global history is used.

The usage is mostly the same as UndoRedo. You create and commit actions and the manager automatically decides under-the-hood what scenes it belongs to. The scene is deduced based on the first operation in an action, using the object from the operation. The rules are as follows:

- If the object is a Node, use the currently edited scene;
- If the object is a built-in resource, use the scene from its path;
- If the object is external resource or anything else, use global history.

This guessing can sometimes yield false results, so you can provide a custom context object when creating an action.

EditorUndoRedoManager is intended to be used by Godot editor plugins. You can obtain it using EditorPlugin.get_undo_redo(). For non-editor uses or plugins that don't need to integrate with the editor's undo history, use UndoRedo instead.

The manager's API is mostly the same as in UndoRedo, so you can refer to its documentation for more examples. The main difference is that EditorUndoRedoManager uses object + method name for actions, instead of Callable.

## Methods

void | add_do_method(object: Object, method: StringName, ...) vararg
void | add_do_property(object: Object, property: StringName, value: Variant)
void | add_do_reference(object: Object)
void | add_undo_method(object: Object, method: StringName, ...) vararg
void | add_undo_property(object: Object, property: StringName, value: Variant)
void | add_undo_reference(object: Object)
void | clear_history(id: int = -99, increase_version: bool = true)
void | commit_action(execute: bool = true)
void | create_action(name: String, merge_mode: MergeMode = 0, custom_context: Object = null, backward_undo_ops: bool = false, mark_unsaved: bool = true)
void | force_fixed_history()
UndoRedo | get_history_undo_redo(id: int) const
int | get_object_history_id(object: Object) const
bool | is_committing_action() const

---

## Signals

history_changed() 

Emitted when the list of actions in any history has changed, either when an action is committed or a history is cleared.

---

version_changed() 

Emitted when the version of any history has changed as a result of undo or redo call.

---

## Enumerations

enum SpecialHistory
SpecialHistory GLOBAL_HISTORY = 0

Global history not associated with any scene, but with external resources etc.

SpecialHistory REMOTE_HISTORY = -9

History associated with remote inspector. Used when live editing a running project.

SpecialHistory INVALID_HISTORY = -99

Invalid "null" history. It's a special value, not associated with any object.

---

## Method Descriptions

void add_do_method(object: Object, method: StringName, ...) vararg 

Register a method that will be called when the action is committed (i.e. the "do" action).

If this is the first operation, the object will be used to deduce target undo history.

---

void add_do_property(object: Object, property: StringName, value: Variant) 

Register a property value change for "do".

If this is the first operation, the object will be used to deduce target undo history.

---

void add_do_reference(object: Object) 

Register a reference for "do" that will be erased if the "do" history is lost. This is useful mostly for new nodes created for the "do" call. Do not use for resources.

---

void add_undo_method(object: Object, method: StringName, ...) vararg 

Register a method that will be called when the action is undone (i.e. the "undo" action).

If this is the first operation, the object will be used to deduce target undo history.

---

void add_undo_property(object: Object, property: StringName, value: Variant) 

Register a property value change for "undo".

If this is the first operation, the object will be used to deduce target undo history.

---

void add_undo_reference(object: Object) 

Register a reference for "undo" that will be erased if the "undo" history is lost. This is useful mostly for nodes removed with the "do" call (not the "undo" call!).

---

void clear_history(id: int = -99, increase_version: bool = true) 

Clears the given undo history. You can clear history for a specific scene, global history, or for all histories at once (except REMOTE_HISTORY) if id is INVALID_HISTORY.

If increase_version is true, the undo history version will be increased, marking it as unsaved. Useful for operations that modify the scene, but don't support undo.

```gdscript
var scene_root = EditorInterface.get_edited_scene_root()
var undo_redo = EditorInterface.get_editor_undo_redo()
undo_redo.clear_history(undo_redo.get_object_history_id(scene_root))
```

Note: If you want to mark an edited scene as unsaved without clearing its history, use EditorInterface.mark_scene_as_unsaved() instead.

---

void commit_action(execute: bool = true) 

Commits the action. If execute is true (default), all "do" methods/properties are called/set when this function is called.

---

void create_action(name: String, merge_mode: MergeMode = 0, custom_context: Object = null, backward_undo_ops: bool = false, mark_unsaved: bool = true) 

Create a new action. After this is called, do all your calls to add_do_method(), add_undo_method(), add_do_property(), and add_undo_property(), then commit the action with commit_action().

The way actions are merged is dictated by the merge_mode argument.

If custom_context object is provided, it will be used for deducing target history (instead of using the first operation).

The way undo operation are ordered in actions is dictated by backward_undo_ops. When backward_undo_ops is false undo option are ordered in the same order they were added. Which means the first operation to be added will be the first to be undone.

If mark_unsaved is false, the action will not mark the history as unsaved. This is useful for example for actions that change a selection, or a setting that will be saved automatically. Otherwise, this should be left to true if the action requires saving by the user or if it can cause data loss when left unsaved.

---

void force_fixed_history() 

Forces the next operation (e.g. add_do_method()) to use the action's history rather than guessing it from the object. This is sometimes needed when a history can't be correctly determined, like for a nested resource that doesn't have a path yet.

This method should only be used when absolutely necessary, otherwise it might cause invalid history state. For most of complex cases, the custom_context parameter of create_action() is sufficient.

---

UndoRedo get_history_undo_redo(id: int) const 

Returns the UndoRedo object associated with the given history id.

id above 0 are mapped to the opened scene tabs (but it doesn't match their order). id of 0 or lower have special meaning (see SpecialHistory).

Best used with get_object_history_id(). This method is only provided in case you need some more advanced methods of UndoRedo (but keep in mind that directly operating on the UndoRedo object might affect editor's stability).

---

int get_object_history_id(object: Object) const 

Returns the history ID deduced from the given object. It can be used with get_history_undo_redo().

---

bool is_committing_action() const 

Returns true if the EditorUndoRedoManager is currently committing the action, i.e. running its "do" method or property change (see commit_action()).
# EditorVCSInterface

Inherits: Object

Version Control System (VCS) interface, which reads and writes to the local VCS in use.

## Description

Defines the API that the editor uses to extract information from the underlying VCS. The implementation of this API is included in VCS plugins, which are GDExtension plugins that inherit EditorVCSInterface and are attached (on demand) to the singleton instance of EditorVCSInterface. Instead of performing the task themselves, all the virtual functions listed below are calling the internally overridden functions in the VCS plugins to provide a plug-n-play experience. A custom VCS plugin is supposed to inherit from EditorVCSInterface and override each of these virtual functions.

## Tutorials

- Version control systems

## Methods

bool | _allow_amends() virtual
bool | _checkout_branch(branch_name: String) virtual required
void | _commit(msg: String, amend: bool) virtual
void | _create_branch(branch_name: String) virtual required
void | _create_remote(remote_name: String, remote_url: String) virtual required
void | _discard_file(file_path: String) virtual required
void | _fetch(remote: String) virtual required
Array[String] | _get_branch_list() virtual required
String | _get_current_branch_name() virtual required
Array[Dictionary] | _get_diff(identifier: String, area: int) virtual required
Array[Dictionary] | _get_line_diff(file_path: String, text: String) virtual required
Array[Dictionary] | _get_modified_files_data() virtual required
Array[Dictionary] | _get_previous_commits(max_commits: int) virtual required
Array[String] | _get_remotes() virtual required
String | _get_vcs_name() virtual required
bool | _initialize(project_path: String) virtual required
void | _pull(remote: String) virtual required
void | _push(remote: String, force: bool) virtual required
void | _remove_branch(branch_name: String) virtual required
void | _remove_remote(remote_name: String) virtual required
void | _set_credentials(username: String, password: String, ssh_public_key_path: String, ssh_private_key_path: String, ssh_passphrase: String) virtual required
bool | _shut_down() virtual required
void | _stage_file(file_path: String) virtual required
void | _unstage_file(file_path: String) virtual required
Dictionary | add_diff_hunks_into_diff_file(diff_file: Dictionary, diff_hunks: Array[Dictionary])
Dictionary | add_line_diffs_into_diff_hunk(diff_hunk: Dictionary, line_diffs: Array[Dictionary])
Dictionary | create_commit(msg: String, author: String, id: String, unix_timestamp: int, offset_minutes: int)
Dictionary | create_diff_file(new_file: String, old_file: String)
Dictionary | create_diff_hunk(old_start: int, new_start: int, old_lines: int, new_lines: int)
Dictionary | create_diff_line(new_line_no: int, old_line_no: int, content: String, status: String)
Dictionary | create_status_file(file_path: String, change_type: ChangeType, area: TreeArea)
void | popup_error(msg: String)

---

## Enumerations

enum ChangeType
ChangeType CHANGE_TYPE_NEW = 0

A new file has been added.

ChangeType CHANGE_TYPE_MODIFIED = 1

An earlier added file has been modified.

ChangeType CHANGE_TYPE_RENAMED = 2

An earlier added file has been renamed.

ChangeType CHANGE_TYPE_DELETED = 3

An earlier added file has been deleted.

ChangeType CHANGE_TYPE_TYPECHANGE = 4

An earlier added file has been typechanged.

ChangeType CHANGE_TYPE_UNMERGED = 5

A file is left unmerged.

---

enum TreeArea
TreeArea TREE_AREA_COMMIT = 0

A commit is encountered from the commit area.

TreeArea TREE_AREA_STAGED = 1

A file is encountered from the staged area.

TreeArea TREE_AREA_UNSTAGED = 2

A file is encountered from the unstaged area.

---

## Method Descriptions

bool _allow_amends() virtual 

Returns whether or not the plugin allows commit amends.

---

bool _checkout_branch(branch_name: String) virtual required 

Checks out a branch_name in the VCS.

---

void _commit(msg: String, amend: bool) virtual 

Commits the currently staged changes and applies the commit msg to the resulting commit. If amend is true the commit will modify the most recent commit instead.

---

void _create_branch(branch_name: String) virtual required 

Creates a new branch named branch_name in the VCS.

---

void _create_remote(remote_name: String, remote_url: String) virtual required 

Creates a new remote destination with name remote_name and points it to remote_url. This can be an HTTPS remote or an SSH remote.

---

void _discard_file(file_path: String) virtual required 

Discards the changes made in a file present at file_path.

---

void _fetch(remote: String) virtual required 

Fetches new changes from the remote, but doesn't write changes to the current working directory. Equivalent to git fetch.

---

Array[String] _get_branch_list() virtual required 

Gets an instance of an Array of Strings containing available branch names in the VCS.

---

String _get_current_branch_name() virtual required 

Gets the current branch name defined in the VCS.

---

Array[Dictionary] _get_diff(identifier: String, area: int) virtual required 

Returns an array of Dictionary items (see create_diff_file(), create_diff_hunk(), create_diff_line(), add_line_diffs_into_diff_hunk() and add_diff_hunks_into_diff_file()), each containing information about a diff. If identifier is a file path, returns a file diff, and if it is a commit identifier, then returns a commit diff.

---

Array[Dictionary] _get_line_diff(file_path: String, text: String) virtual required 

Returns an Array of Dictionary items (see create_diff_hunk()), each containing a line diff between a file at file_path and the text which is passed in.

---

Array[Dictionary] _get_modified_files_data() virtual required 

Returns an Array of Dictionary items (see create_status_file()), each containing the status data of every modified file in the project folder.

---

Array[Dictionary] _get_previous_commits(max_commits: int) virtual required 

Returns an Array of Dictionary items (see create_commit()), each containing the data for a past commit.

---

Array[String] _get_remotes() virtual required 

Returns an Array of Strings, each containing the name of a remote configured in the VCS.

---

String _get_vcs_name() virtual required 

Returns the name of the underlying VCS provider.

---

bool _initialize(project_path: String) virtual required 

Initializes the VCS plugin when called from the editor. Returns whether or not the plugin was successfully initialized. A VCS project is initialized at project_path.

---

void _pull(remote: String) virtual required 

Pulls changes from the remote. This can give rise to merge conflicts.

---

void _push(remote: String, force: bool) virtual required 

Pushes changes to the remote. If force is true, a force push will override the change history already present on the remote.

---

void _remove_branch(branch_name: String) virtual required 

Remove a branch from the local VCS.

---

void _remove_remote(remote_name: String) virtual required 

Remove a remote from the local VCS.

---

void _set_credentials(username: String, password: String, ssh_public_key_path: String, ssh_private_key_path: String, ssh_passphrase: String) virtual required 

Set user credentials in the underlying VCS. username and password are used only during HTTPS authentication unless not already mentioned in the remote URL. ssh_public_key_path, ssh_private_key_path, and ssh_passphrase are only used during SSH authentication.

---

bool _shut_down() virtual required 

Shuts down VCS plugin instance. Called when the user either closes the editor or shuts down the VCS plugin through the editor UI.

---

void _stage_file(file_path: String) virtual required 

Stages the file present at file_path to the staged area.

---

void _unstage_file(file_path: String) virtual required 

Unstages the file present at file_path from the staged area to the unstaged area.

---

Dictionary add_diff_hunks_into_diff_file(diff_file: Dictionary, diff_hunks: Array[Dictionary]) 

Helper function to add an array of diff_hunks into a diff_file.

---

Dictionary add_line_diffs_into_diff_hunk(diff_hunk: Dictionary, line_diffs: Array[Dictionary]) 

Helper function to add an array of line_diffs into a diff_hunk.

---

Dictionary create_commit(msg: String, author: String, id: String, unix_timestamp: int, offset_minutes: int) 

Helper function to create a commit Dictionary item. msg is the commit message of the commit. author is a single human-readable string containing all the author's details, e.g. the email and name configured in the VCS. id is the identifier of the commit, in whichever format your VCS may provide an identifier to commits. unix_timestamp is the UTC Unix timestamp of when the commit was created. offset_minutes is the timezone offset in minutes, recorded from the system timezone where the commit was created.

---

Dictionary create_diff_file(new_file: String, old_file: String) 

Helper function to create a Dictionary for storing old and new diff file paths.

---

Dictionary create_diff_hunk(old_start: int, new_start: int, old_lines: int, new_lines: int) 

Helper function to create a Dictionary for storing diff hunk data. old_start is the starting line number in old file. new_start is the starting line number in new file. old_lines is the number of lines in the old file. new_lines is the number of lines in the new file.

---

Dictionary create_diff_line(new_line_no: int, old_line_no: int, content: String, status: String) 

Helper function to create a Dictionary for storing a line diff. new_line_no is the line number in the new file (can be -1 if the line is deleted). old_line_no is the line number in the old file (can be -1 if the line is added). content is the diff text. status is a single character string which stores the line origin.

---

Dictionary create_status_file(file_path: String, change_type: ChangeType, area: TreeArea) 

Helper function to create a Dictionary used by editor to read the status of a file.

---

void popup_error(msg: String) 

Pops up an error message in the editor which is shown as coming from the underlying VCS. Use this to show VCS specific error messages.
# EncodedObjectAsID

Inherits: RefCounted < Object

Holds a reference to an Object's instance ID.

## Description

Utility class which holds a reference to the internal identifier of an Object instance, as given by Object.get_instance_id(). This ID can then be used to retrieve the object instance with @GlobalScope.instance_from_id().

This class is used internally by the editor inspector and script debugger, but can also be used in plugins to pass and display objects as their IDs.

## Properties

int | object_id | 0

---

## Property Descriptions

int object_id = 0 

- void set_object_id(value: int)
- int get_object_id()

The Object identifier stored in this EncodedObjectAsID instance. The object instance can be retrieved with @GlobalScope.instance_from_id().
# ENetConnection

Inherits: RefCounted < Object

A wrapper class for an ENetHost [http://enet.bespin.org/group__host.html].

## Description

ENet's purpose is to provide a relatively thin, simple and robust network communication layer on top of UDP (User Datagram Protocol).

## Tutorials

- API documentation on the ENet website [http://enet.bespin.org/usergroup0.html]

## Methods

void | bandwidth_limit(in_bandwidth: int = 0, out_bandwidth: int = 0)
void | broadcast(channel: int, packet: PackedByteArray, flags: int)
void | channel_limit(limit: int)
void | compress(mode: CompressionMode)
ENetPacketPeer | connect_to_host(address: String, port: int, channels: int = 0, data: int = 0)
Error | create_host(max_peers: int = 32, max_channels: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0)
Error | create_host_bound(bind_address: String, bind_port: int, max_peers: int = 32, max_channels: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0)
void | destroy()
Error | dtls_client_setup(hostname: String, client_options: TLSOptions = null)
Error | dtls_server_setup(server_options: TLSOptions)
void | flush()
int | get_local_port() const
int | get_max_channels() const
Array[ENetPacketPeer] | get_peers()
float | pop_statistic(statistic: HostStatistic)
void | refuse_new_connections(refuse: bool)
Array | service(timeout: int = 0)
void | socket_send(destination_address: String, destination_port: int, packet: PackedByteArray)

---

## Enumerations

enum CompressionMode
CompressionMode COMPRESS_NONE = 0

No compression. This uses the most bandwidth, but has the upside of requiring the fewest CPU resources. This option may also be used to make network debugging using tools like Wireshark easier.

CompressionMode COMPRESS_RANGE_CODER = 1

ENet's built-in range encoding. Works well on small packets, but is not the most efficient algorithm on packets larger than 4 KB.

CompressionMode COMPRESS_FASTLZ = 2

FastLZ [https://fastlz.org/] compression. This option uses less CPU resources compared to COMPRESS_ZLIB, at the expense of using more bandwidth.

CompressionMode COMPRESS_ZLIB = 3

Zlib [https://www.zlib.net/] compression. This option uses less bandwidth compared to COMPRESS_FASTLZ, at the expense of using more CPU resources.

CompressionMode COMPRESS_ZSTD = 4

Zstandard [https://facebook.github.io/zstd/] compression. Note that this algorithm is not very efficient on packets smaller than 4 KB. Therefore, it's recommended to use other compression algorithms in most cases.

---

enum EventType
EventType EVENT_ERROR = -1

An error occurred during service(). You will likely need to destroy() the host and recreate it.

EventType EVENT_NONE = 0

No event occurred within the specified time limit.

EventType EVENT_CONNECT = 1

A connection request initiated by enet_host_connect has completed. The array will contain the peer which successfully connected.

EventType EVENT_DISCONNECT = 2

A peer has disconnected. This event is generated on a successful completion of a disconnect initiated by ENetPacketPeer.peer_disconnect(), if a peer has timed out, or if a connection request initialized by connect_to_host() has timed out. The array will contain the peer which disconnected. The data field contains user supplied data describing the disconnection, or 0, if none is available.

EventType EVENT_RECEIVE = 3

A packet has been received from a peer. The array will contain the peer which sent the packet and the channel number upon which the packet was received. The received packet will be queued to the associated ENetPacketPeer.

---

enum HostStatistic
HostStatistic HOST_TOTAL_SENT_DATA = 0

Total data sent.

HostStatistic HOST_TOTAL_SENT_PACKETS = 1

Total UDP packets sent.

HostStatistic HOST_TOTAL_RECEIVED_DATA = 2

Total data received.

HostStatistic HOST_TOTAL_RECEIVED_PACKETS = 3

Total UDP packets received.

---

## Method Descriptions

void bandwidth_limit(in_bandwidth: int = 0, out_bandwidth: int = 0) 

Adjusts the bandwidth limits of a host.

---

void broadcast(channel: int, packet: PackedByteArray, flags: int) 

Queues a packet to be sent to all peers associated with the host over the specified channel. See ENetPacketPeer FLAG_* constants for available packet flags.

---

void channel_limit(limit: int) 

Limits the maximum allowed channels of future incoming connections.

---

void compress(mode: CompressionMode) 

Sets the compression method used for network packets. These have different tradeoffs of compression speed versus bandwidth, you may need to test which one works best for your use case if you use compression at all.

Note: Most games' network design involve sending many small packets frequently (smaller than 4 KB each). If in doubt, it is recommended to keep the default compression algorithm as it works best on these small packets.

Note: The compression mode must be set to the same value on both the server and all its clients. Clients will fail to connect if the compression mode set on the client differs from the one set on the server.

---

ENetPacketPeer connect_to_host(address: String, port: int, channels: int = 0, data: int = 0) 

Initiates a connection to a foreign address using the specified port and allocating the requested channels. Optional data can be passed during connection in the form of a 32 bit integer.

Note: You must call either create_host() or create_host_bound() on both ends before calling this method.

---

Error create_host(max_peers: int = 32, max_channels: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0) 

Creates an ENetHost that allows up to max_peers connected peers, each allocating up to max_channels channels, optionally limiting bandwidth to in_bandwidth and out_bandwidth (if greater than zero).

This method binds a random available dynamic UDP port on the host machine at the unspecified address. Use create_host_bound() to specify the address and port.

Note: It is necessary to create a host in both client and server in order to establish a connection.

---

Error create_host_bound(bind_address: String, bind_port: int, max_peers: int = 32, max_channels: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0) 

Creates an ENetHost bound to the given bind_address and bind_port that allows up to max_peers connected peers, each allocating up to max_channels channels, optionally limiting bandwidth to in_bandwidth and out_bandwidth (if greater than zero).

Note: It is necessary to create a host in both client and server in order to establish a connection.

---

void destroy() 

Destroys the host and all resources associated with it.

---

Error dtls_client_setup(hostname: String, client_options: TLSOptions = null) 

Configure this ENetHost to use the custom Godot extension allowing DTLS encryption for ENet clients. Call this before connect_to_host() to have ENet connect using DTLS validating the server certificate against hostname. You can pass the optional client_options parameter to customize the trusted certification authorities, or disable the common name verification. See TLSOptions.client() and TLSOptions.client_unsafe().

---

Error dtls_server_setup(server_options: TLSOptions) 

Configure this ENetHost to use the custom Godot extension allowing DTLS encryption for ENet servers. Call this right after create_host_bound() to have ENet expect peers to connect using DTLS. See TLSOptions.server().

---

void flush() 

Sends any queued packets on the host specified to its designated peers.

---

int get_local_port() const 

Returns the local port to which this peer is bound.

---

int get_max_channels() const 

Returns the maximum number of channels allowed for connected peers.

---

Array[ENetPacketPeer] get_peers() 

Returns the list of peers associated with this host.

Note: This list might include some peers that are not fully connected or are still being disconnected.

---

float pop_statistic(statistic: HostStatistic) 

Returns and resets host statistics.

---

void refuse_new_connections(refuse: bool) 

Configures the DTLS server to automatically drop new connections.

Note: This method is only relevant after calling dtls_server_setup().

---

Array service(timeout: int = 0) 

Waits for events on this connection and shuttles packets between the host and its peers, with the given timeout (in milliseconds). The returned Array will have 4 elements. An EventType, the ENetPacketPeer which generated the event, the event associated data (if any), the event associated channel (if any). If the generated event is EVENT_RECEIVE, the received packet will be queued to the associated ENetPacketPeer.

Call this function regularly to handle connections, disconnections, and to receive new packets.

Note: This method must be called on both ends involved in the event (sending and receiving hosts).

---

void socket_send(destination_address: String, destination_port: int, packet: PackedByteArray) 

Sends a packet toward a destination from the address and port currently bound by this ENetConnection instance.

This is useful as it serves to establish entries in NAT routing tables on all devices between this bound instance and the public facing internet, allowing a prospective client's connection packets to be routed backward through the NAT device(s) between the public internet and this host.

This requires forward knowledge of a prospective client's address and communication port as seen by the public internet - after any NAT devices have handled their connection request. This information can be obtained by a STUN [https://en.wikipedia.org/wiki/STUN] service, and must be handed off to your host by an entity that is not the prospective client. This will never work for a client behind a Symmetric NAT due to the nature of the Symmetric NAT routing algorithm, as their IP and Port cannot be known beforehand.
# ENetMultiplayerPeer

Inherits: MultiplayerPeer < PacketPeer < RefCounted < Object

A MultiplayerPeer implementation using the ENet [http://enet.bespin.org/index.html] library.

## Description

A MultiplayerPeer implementation that should be passed to MultiplayerAPI.multiplayer_peer after being initialized as either a client, server, or mesh. Events can then be handled by connecting to MultiplayerAPI signals. See ENetConnection for more information on the ENet library wrapper.

Note: ENet only uses UDP, not TCP. When forwarding the server port to make your server accessible on the public Internet, you only need to forward the server port in UDP. You can use the UPNP class to try to forward the server port automatically when starting the server.

## Tutorials

- High-level multiplayer
- API documentation on the ENet website [http://enet.bespin.org/usergroup0.html]

## Properties

ENetConnection | host

## Methods

Error | add_mesh_peer(peer_id: int, host: ENetConnection)
Error | create_client(address: String, port: int, channel_count: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0, local_port: int = 0)
Error | create_mesh(unique_id: int)
Error | create_server(port: int, max_clients: int = 32, max_channels: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0)
ENetPacketPeer | get_peer(id: int) const
void | set_bind_ip(ip: String)

---

## Property Descriptions

ENetConnection host 

- ENetConnection get_host()

The underlying ENetConnection created after create_client() and create_server().

---

## Method Descriptions

Error add_mesh_peer(peer_id: int, host: ENetConnection) 

Add a new remote peer with the given peer_id connected to the given host.

Note: The host must have exactly one peer in the ENetPacketPeer.STATE_CONNECTED state.

---

Error create_client(address: String, port: int, channel_count: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0, local_port: int = 0) 

Create client that connects to a server at address using specified port. The given address needs to be either a fully qualified domain name (e.g. "www.example.com") or an IP address in IPv4 or IPv6 format (e.g. "192.168.1.1"). The port is the port the server is listening on. The channel_count parameter can be used to specify the number of ENet channels allocated for the connection. The in_bandwidth and out_bandwidth parameters can be used to limit the incoming and outgoing bandwidth to the given number of bytes per second. The default of 0 means unlimited bandwidth. Note that ENet will strategically drop packets on specific sides of a connection between peers to ensure the peer's bandwidth is not overwhelmed. The bandwidth parameters also determine the window size of a connection which limits the amount of reliable packets that may be in transit at any given time. Returns @GlobalScope.OK if a client was created, @GlobalScope.ERR_ALREADY_IN_USE if this ENetMultiplayerPeer instance already has an open connection (in which case you need to call MultiplayerPeer.close() first) or @GlobalScope.ERR_CANT_CREATE if the client could not be created. If local_port is specified, the client will also listen to the given port; this is useful for some NAT traversal techniques.

---

Error create_mesh(unique_id: int) 

Initialize this MultiplayerPeer in mesh mode. The provided unique_id will be used as the local peer network unique ID once assigned as the MultiplayerAPI.multiplayer_peer. In the mesh configuration you will need to set up each new peer manually using ENetConnection before calling add_mesh_peer(). While this technique is more advanced, it allows for better control over the connection process (e.g. when dealing with NAT punch-through) and for better distribution of the network load (which would otherwise be more taxing on the server).

---

Error create_server(port: int, max_clients: int = 32, max_channels: int = 0, in_bandwidth: int = 0, out_bandwidth: int = 0) 

Create server that listens to connections via port. The port needs to be an available, unused port between 0 and 65535. Note that ports below 1024 are privileged and may require elevated permissions depending on the platform. To change the interface the server listens on, use set_bind_ip(). The default IP is the wildcard "*", which listens on all available interfaces. max_clients is the maximum number of clients that are allowed at once, any number up to 4095 may be used, although the achievable number of simultaneous clients may be far lower and depends on the application. For additional details on the bandwidth parameters, see create_client(). Returns @GlobalScope.OK if a server was created, @GlobalScope.ERR_ALREADY_IN_USE if this ENetMultiplayerPeer instance already has an open connection (in which case you need to call MultiplayerPeer.close() first) or @GlobalScope.ERR_CANT_CREATE if the server could not be created.

---

ENetPacketPeer get_peer(id: int) const 

Returns the ENetPacketPeer associated to the given id.

---

void set_bind_ip(ip: String) 

The IP used when creating a server. This is set to the wildcard "*" by default, which binds to all available interfaces. The given IP needs to be in IPv4 or IPv6 address format, for example: "192.168.1.1".
# ENetPacketPeer

Inherits: PacketPeer < RefCounted < Object

A wrapper class for an ENetPeer [http://enet.bespin.org/group__peer.html].

## Description

A PacketPeer implementation representing a peer of an ENetConnection.

This class cannot be instantiated directly but can be retrieved during ENetConnection.service() or via ENetConnection.get_peers().

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Tutorials

- API documentation on the ENet website [http://enet.bespin.org/usergroup0.html]

## Methods

int | get_channels() const
int | get_packet_flags() const
String | get_remote_address() const
int | get_remote_port() const
PeerState | get_state() const
float | get_statistic(statistic: PeerStatistic)
bool | is_active() const
void | peer_disconnect(data: int = 0)
void | peer_disconnect_later(data: int = 0)
void | peer_disconnect_now(data: int = 0)
void | ping()
void | ping_interval(ping_interval: int)
void | reset()
Error | send(channel: int, packet: PackedByteArray, flags: int)
void | set_timeout(timeout: int, timeout_min: int, timeout_max: int)
void | throttle_configure(interval: int, acceleration: int, deceleration: int)

---

## Enumerations

enum PeerState
PeerState STATE_DISCONNECTED = 0

The peer is disconnected.

PeerState STATE_CONNECTING = 1

The peer is currently attempting to connect.

PeerState STATE_ACKNOWLEDGING_CONNECT = 2

The peer has acknowledged the connection request.

PeerState STATE_CONNECTION_PENDING = 3

The peer is currently connecting.

PeerState STATE_CONNECTION_SUCCEEDED = 4

The peer has successfully connected, but is not ready to communicate with yet (STATE_CONNECTED).

PeerState STATE_CONNECTED = 5

The peer is currently connected and ready to communicate with.

PeerState STATE_DISCONNECT_LATER = 6

The peer is expected to disconnect after it has no more outgoing packets to send.

PeerState STATE_DISCONNECTING = 7

The peer is currently disconnecting.

PeerState STATE_ACKNOWLEDGING_DISCONNECT = 8

The peer has acknowledged the disconnection request.

PeerState STATE_ZOMBIE = 9

The peer has lost connection, but is not considered truly disconnected (as the peer didn't acknowledge the disconnection request).

---

enum PeerStatistic
PeerStatistic PEER_PACKET_LOSS = 0

Mean packet loss of reliable packets as a ratio with respect to the PACKET_LOSS_SCALE.

PeerStatistic PEER_PACKET_LOSS_VARIANCE = 1

Packet loss variance.

PeerStatistic PEER_PACKET_LOSS_EPOCH = 2

The time at which packet loss statistics were last updated (in milliseconds since the connection started). The interval for packet loss statistics updates is 10 seconds, and at least one packet must have been sent since the last statistics update.

PeerStatistic PEER_ROUND_TRIP_TIME = 3

Mean packet round trip time for reliable packets.

PeerStatistic PEER_ROUND_TRIP_TIME_VARIANCE = 4

Variance of the mean round trip time.

PeerStatistic PEER_LAST_ROUND_TRIP_TIME = 5

Last recorded round trip time for a reliable packet.

PeerStatistic PEER_LAST_ROUND_TRIP_TIME_VARIANCE = 6

Variance of the last trip time recorded.

PeerStatistic PEER_PACKET_THROTTLE = 7

The peer's current throttle status.

PeerStatistic PEER_PACKET_THROTTLE_LIMIT = 8

The maximum number of unreliable packets that should not be dropped. This value is always greater than or equal to 1. The initial value is equal to PACKET_THROTTLE_SCALE.

PeerStatistic PEER_PACKET_THROTTLE_COUNTER = 9

Internal value used to increment the packet throttle counter. The value is hardcoded to 7 and cannot be changed. You probably want to look at PEER_PACKET_THROTTLE_ACCELERATION instead.

PeerStatistic PEER_PACKET_THROTTLE_EPOCH = 10

The time at which throttle statistics were last updated (in milliseconds since the connection started). The interval for throttle statistics updates is PEER_PACKET_THROTTLE_INTERVAL.

PeerStatistic PEER_PACKET_THROTTLE_ACCELERATION = 11

The throttle's acceleration factor. Higher values will make ENet adapt to fluctuating network conditions faster, causing unrelaible packets to be sent more often. The default value is 2.

PeerStatistic PEER_PACKET_THROTTLE_DECELERATION = 12

The throttle's deceleration factor. Higher values will make ENet adapt to fluctuating network conditions faster, causing unrelaible packets to be sent less often. The default value is 2.

PeerStatistic PEER_PACKET_THROTTLE_INTERVAL = 13

The interval over which the lowest mean round trip time should be measured for use by the throttle mechanism (in milliseconds). The default value is 5000.

---

## Constants

PACKET_LOSS_SCALE = 65536 

The reference scale for packet loss. See get_statistic() and PEER_PACKET_LOSS.

PACKET_THROTTLE_SCALE = 32 

The reference value for throttle configuration. The default value is 32. See throttle_configure().

FLAG_RELIABLE = 1 

Mark the packet to be sent as reliable.

FLAG_UNSEQUENCED = 2 

Mark the packet to be sent unsequenced (unreliable).

FLAG_UNRELIABLE_FRAGMENT = 8 

Mark the packet to be sent unreliable even if the packet is too big and needs fragmentation (increasing the chance of it being dropped).

---

## Method Descriptions

int get_channels() const 

Returns the number of channels allocated for communication with peer.

---

int get_packet_flags() const 

Returns the ENet flags of the next packet in the received queue. See FLAG_* constants for available packet flags. Note that not all flags are replicated from the sending peer to the receiving peer.

---

String get_remote_address() const 

Returns the IP address of this peer.

---

int get_remote_port() const 

Returns the remote port of this peer.

---

PeerState get_state() const 

Returns the current peer state.

---

float get_statistic(statistic: PeerStatistic) 

Returns the requested statistic for this peer.

---

bool is_active() const 

Returns true if the peer is currently active (i.e. the associated ENetConnection is still valid).

---

void peer_disconnect(data: int = 0) 

Request a disconnection from a peer. An ENetConnection.EVENT_DISCONNECT will be generated during ENetConnection.service() once the disconnection is complete.

---

void peer_disconnect_later(data: int = 0) 

Request a disconnection from a peer, but only after all queued outgoing packets are sent. An ENetConnection.EVENT_DISCONNECT will be generated during ENetConnection.service() once the disconnection is complete.

---

void peer_disconnect_now(data: int = 0) 

Force an immediate disconnection from a peer. No ENetConnection.EVENT_DISCONNECT will be generated. The foreign peer is not guaranteed to receive the disconnect notification, and is reset immediately upon return from this function.

---

void ping() 

Sends a ping request to a peer. ENet automatically pings all connected peers at regular intervals, however, this function may be called to ensure more frequent ping requests.

---

void ping_interval(ping_interval: int) 

Sets the ping_interval in milliseconds at which pings will be sent to a peer. Pings are used both to monitor the liveness of the connection and also to dynamically adjust the throttle during periods of low traffic so that the throttle has reasonable responsiveness during traffic spikes. The default ping interval is 500 milliseconds.

---

void reset() 

Forcefully disconnects a peer. The foreign host represented by the peer is not notified of the disconnection and will timeout on its connection to the local host.

---

Error send(channel: int, packet: PackedByteArray, flags: int) 

Queues a packet to be sent over the specified channel. See FLAG_* constants for available packet flags.

---

void set_timeout(timeout: int, timeout_min: int, timeout_max: int) 

Sets the timeout parameters for a peer. The timeout parameters control how and when a peer will timeout from a failure to acknowledge reliable traffic. Timeout values are expressed in milliseconds.

The timeout is a factor that, multiplied by a value based on the average round trip time, will determine the timeout limit for a reliable packet. When that limit is reached, the timeout will be doubled, and the peer will be disconnected if that limit has reached timeout_min. The timeout_max parameter, on the other hand, defines a fixed timeout for which any packet must be acknowledged or the peer will be dropped.

---

void throttle_configure(interval: int, acceleration: int, deceleration: int) 

Configures throttle parameter for a peer.

Unreliable packets are dropped by ENet in response to the varying conditions of the Internet connection to the peer. The throttle represents a probability that an unreliable packet should not be dropped and thus sent by ENet to the peer. By measuring fluctuations in round trip times of reliable packets over the specified interval, ENet will either increase the probability by the amount specified in the acceleration parameter, or decrease it by the amount specified in the deceleration parameter (both are ratios to PACKET_THROTTLE_SCALE).

When the throttle has a value of PACKET_THROTTLE_SCALE, no unreliable packets are dropped by ENet, and so 100% of all unreliable packets will be sent.

When the throttle has a value of 0, all unreliable packets are dropped by ENet, and so 0% of all unreliable packets will be sent.

Intermediate values for the throttle represent intermediate probabilities between 0% and 100% of unreliable packets being sent. The bandwidth limits of the local and foreign hosts are taken into account to determine a sensible limit for the throttle probability above which it should not raise even in the best of conditions.
# Engine

Inherits: Object

Provides access to engine properties.

## Description

The Engine singleton allows you to query and modify the project's run-time parameters, such as frames per second, time scale, and others. It also stores information about the current build of Godot, such as the current version.

## Properties

int | max_fps | 0
int | max_physics_steps_per_frame | 8
float | physics_jitter_fix | 0.5
int | physics_ticks_per_second | 60
bool | print_error_messages | true
bool | print_to_stdout | true
float | time_scale | 1.0

## Methods

Array[ScriptBacktrace] | capture_script_backtraces(include_variables: bool = false) const
String | get_architecture_name() const
Dictionary | get_author_info() const
Array[Dictionary] | get_copyright_info() const
Dictionary | get_donor_info() const
int | get_frames_drawn()
float | get_frames_per_second() const
Dictionary | get_license_info() const
String | get_license_text() const
MainLoop | get_main_loop() const
int | get_physics_frames() const
float | get_physics_interpolation_fraction() const
int | get_process_frames() const
ScriptLanguage | get_script_language(index: int) const
int | get_script_language_count()
Object | get_singleton(name: StringName) const
PackedStringArray | get_singleton_list() const
Dictionary | get_version_info() const
String | get_write_movie_path() const
bool | has_singleton(name: StringName) const
bool | is_editor_hint() const
bool | is_embedded_in_editor() const
bool | is_in_physics_frame() const
Error | register_script_language(language: ScriptLanguage)
void | register_singleton(name: StringName, instance: Object)
Error | unregister_script_language(language: ScriptLanguage)
void | unregister_singleton(name: StringName)

---

## Property Descriptions

int max_fps = 0 

- void set_max_fps(value: int)
- int get_max_fps()

The maximum number of frames that can be rendered every second (FPS). A value of 0 means the framerate is uncapped.

Limiting the FPS can be useful to reduce the host machine's power consumption, which reduces heat, noise emissions, and improves battery life.

If ProjectSettings.display/window/vsync/vsync_mode is Enabled or Adaptive, the setting takes precedence and the max FPS number cannot exceed the monitor's refresh rate. See also DisplayServer.screen_get_refresh_rate().

If ProjectSettings.display/window/vsync/vsync_mode is Enabled, on monitors with variable refresh rate enabled (G-Sync/FreeSync), using an FPS limit a few frames lower than the monitor's refresh rate will reduce input lag while avoiding tearing [https://blurbusters.com/howto-low-lag-vsync-on/]. At higher refresh rates, the difference between the FPS limit and the monitor refresh rate should be increased to ensure frames to account for timing inaccuracies. The optimal formula for the FPS limit value in this scenario is r - (r * r) / 3600.0, where r is the monitor's refresh rate.

Note: The actual number of frames per second may still be below this value if the CPU or GPU cannot keep up with the project's logic and rendering.

Note: If ProjectSettings.display/window/vsync/vsync_mode is Disabled, limiting the FPS to a high value that can be consistently reached on the system can reduce input lag compared to an uncapped framerate. Since this works by ensuring the GPU load is lower than 100%, this latency reduction is only effective in GPU-bottlenecked scenarios, not CPU-bottlenecked scenarios.

---

int max_physics_steps_per_frame = 8 

- void set_max_physics_steps_per_frame(value: int)
- int get_max_physics_steps_per_frame()

The maximum number of physics steps that can be simulated each rendered frame.

Note: The default value is tuned to prevent expensive physics simulations from triggering even more expensive simulations indefinitely. However, the game will appear to slow down if the rendering FPS is less than 1 / max_physics_steps_per_frame of physics_ticks_per_second. This occurs even if delta is consistently used in physics calculations. To avoid this, increase max_physics_steps_per_frame if you have increased physics_ticks_per_second significantly above its default value.

---

float physics_jitter_fix = 0.5 

- void set_physics_jitter_fix(value: float)
- float get_physics_jitter_fix()

How much physics ticks are synchronized with real time. If 0 or less, the ticks are fully synchronized. Higher values cause the in-game clock to deviate more from the real clock, but they smooth out framerate jitters.

Note: The default value of 0.5 should be good enough for most cases; values above 2 could cause the game to react to dropped frames with a noticeable delay and are not recommended.

Note: When using a custom physics interpolation solution, or within a network game, it's recommended to disable the physics jitter fix by setting this property to 0.

---

int physics_ticks_per_second = 60 

- void set_physics_ticks_per_second(value: int)
- int get_physics_ticks_per_second()

The number of fixed iterations per second. This controls how often physics simulation and the Node._physics_process() method are run.

CPU usage scales approximately with the physics tick rate. However, at very low tick rates (usually below 30), physics behavior can break down. Input can also become less responsive at low tick rates as there can be a gap between input being registered, and the response on the next physics tick. High tick rates give more accurate physics simulation, particularly for fast moving objects. For example, racing games may benefit from increasing the tick rate above the default 60.

See also max_fps and ProjectSettings.physics/common/physics_ticks_per_second.

Note: Only max_physics_steps_per_frame physics ticks may be simulated per rendered frame at most. If more physics ticks have to be simulated per rendered frame to keep up with rendering, the project will appear to slow down (even if delta is used consistently in physics calculations). Therefore, it is recommended to also increase max_physics_steps_per_frame if increasing physics_ticks_per_second significantly above its default value.

Note: Consider enabling physics interpolation if you change physics_ticks_per_second to a value that is not a multiple of 60. Using physics interpolation will avoid jittering when the monitor refresh rate and physics update rate don't exactly match.

---

bool print_error_messages = true 

- void set_print_error_messages(value: bool)
- bool is_printing_error_messages()

If false, stops printing error and warning messages to the console and editor Output log. This can be used to hide error and warning messages during unit test suite runs. This property is equivalent to the ProjectSettings.application/run/disable_stderr project setting.

Note: This property does not impact the editor's Errors tab when running a project from the editor.

Warning: If set to false anywhere in the project, important error messages may be hidden even if they are emitted from other scripts. In a @tool script, this will also impact the editor itself. Do not report bugs before ensuring error messages are enabled (as they are by default).

---

bool print_to_stdout = true 

- void set_print_to_stdout(value: bool)
- bool is_printing_to_stdout()

If false, stops printing messages (for example using @GlobalScope.print()) to the console, log files, and editor Output log. This property is equivalent to the ProjectSettings.application/run/disable_stdout project setting.

Note: This does not stop printing errors or warnings produced by scripts to the console or log files, for more details see print_error_messages.

---

float time_scale = 1.0 

- void set_time_scale(value: float)
- float get_time_scale()

The speed multiplier at which the in-game clock updates, compared to real time. For example, if set to 2.0 the game runs twice as fast, and if set to 0.5 the game runs half as fast.

This value affects Timer, SceneTreeTimer, and all other simulations that make use of delta time (such as Node._process() and Node._physics_process()).

Note: It's recommended to keep this property above 0.0, as the game may behave unexpectedly otherwise.

Note: This does not affect audio playback speed. Use AudioServer.playback_speed_scale to adjust audio playback speed independently of time_scale.

Note: This does not automatically adjust physics_ticks_per_second. With values above 1.0 physics simulation may become less precise, as each physics tick will stretch over a larger period of engine time. If you're modifying time_scale to speed up simulation by a large factor, consider also increasing physics_ticks_per_second to make the simulation more reliable.

---

## Method Descriptions

Array[ScriptBacktrace] capture_script_backtraces(include_variables: bool = false) const 

Captures and returns backtraces from all registered script languages.

By default, the returned ScriptBacktrace will only contain stack frames in editor builds and debug builds. To enable them for release builds as well, you need to enable ProjectSettings.debug/settings/gdscript/always_track_call_stacks.

If include_variables is true, the backtrace will also include the names and values of any global variables (e.g. autoload singletons) at the point of the capture, as well as local variables and class member variables at each stack frame. This will however will only be respected when running the game with a debugger attached, like when running the game from the editor. To enable it for export builds as well, you need to enable ProjectSettings.debug/settings/gdscript/always_track_local_variables.

Warning: When include_variables is true, any captured variables can potentially (e.g. with GDScript backtraces) be their actual values, including any object references. This means that storing such a ScriptBacktrace will prevent those objects from being deallocated, so it's generally recommended not to do so.

---

String get_architecture_name() const 

Returns the name of the CPU architecture the Godot binary was built for. Possible return values include "x86_64", "x86_32", "arm64", "arm32", "rv64", "ppc64", "loongarch64", "wasm64", and "wasm32".

To detect whether the current build is 64-bit, or the type of architecture, don't use the architecture name. Instead, use OS.has_feature() to check for the "64" feature tag, or tags such as "x86" or "arm". See the Feature Tags documentation for more details.

Note: This method does not return the name of the system's CPU architecture (like OS.get_processor_name()). For example, when running an x86_32 Godot binary on an x86_64 system, the returned value will still be "x86_32".

---

Dictionary get_author_info() const 

Returns the engine author information as a Dictionary, where each entry is an Array of strings with the names of notable contributors to the Godot Engine: lead_developers, founders, project_managers, and developers.

---

Array[Dictionary] get_copyright_info() const 

Returns an Array of dictionaries with copyright information for every component of Godot's source code.

Every Dictionary contains a name identifier, and a parts array of dictionaries. It describes the component in detail with the following entries:

- files - Array of file paths from the source code affected by this component;
- copyright - Array of owners of this component;
- license - The license applied to this component (such as "Expat [https://en.wikipedia.org/wiki/MIT_License#Ambiguity_and_variants]" or "CC-BY-4.0 [https://creativecommons.org/licenses/by/4.0/]").

---

Dictionary get_donor_info() const 

Returns a Dictionary of categorized donor names. Each entry is an Array of strings:

{platinum_sponsors, gold_sponsors, silver_sponsors, bronze_sponsors, mini_sponsors, gold_donors, silver_donors, bronze_donors}

---

int get_frames_drawn() 

Returns the total number of frames drawn since the engine started.

Note: On headless platforms, or if rendering is disabled with --disable-render-loop via command line, this method always returns 0. See also get_process_frames().

---

float get_frames_per_second() const 

Returns the average frames rendered every second (FPS), also known as the framerate.

---

Dictionary get_license_info() const 

Returns a Dictionary of licenses used by Godot and included third party components. Each entry is a license name (such as "Expat [https://en.wikipedia.org/wiki/MIT_License#Ambiguity_and_variants]") and its associated text.

---

String get_license_text() const 

Returns the full Godot license text.

---

MainLoop get_main_loop() const 

Returns the instance of the MainLoop. This is usually the main SceneTree and is the same as Node.get_tree().

Note: The type instantiated as the main loop can changed with ProjectSettings.application/run/main_loop_type.

---

int get_physics_frames() const 

Returns the total number of frames passed since the engine started. This number is increased every physics frame. See also get_process_frames().

This method can be used to run expensive logic less often without relying on a Timer:

```
func _physics_process(_delta):
    if Engine.get_physics_frames() % 2 == 0:
        pass # Run expensive logic only once every 2 physics frames here.
```

```
public override void _PhysicsProcess(double delta)
{
    base._PhysicsProcess(delta);
    if (Engine.GetPhysicsFrames() % 2 == 0)
    {
        // Run expensive logic only once every 2 physics frames here.
    }
}
```

---

float get_physics_interpolation_fraction() const 

Returns the fraction through the current physics tick we are at the time of rendering the frame. This can be used to implement fixed timestep interpolation.

---

int get_process_frames() const 

Returns the total number of frames passed since the engine started. This number is increased every process frame, regardless of whether the render loop is enabled. See also get_frames_drawn() and get_physics_frames().

This method can be used to run expensive logic less often without relying on a Timer:

```
func _process(_delta):
    if Engine.get_process_frames() % 5 == 0:
        pass # Run expensive logic only once every 5 process (render) frames here.
```

```
public override void _Process(double delta)
{
    base._Process(delta);
    if (Engine.GetProcessFrames() % 5 == 0)
    {
        // Run expensive logic only once every 5 process (render) frames here.
    }
}
```

---

ScriptLanguage get_script_language(index: int) const 

Returns an instance of a ScriptLanguage with the given index.

---

int get_script_language_count() 

Returns the number of available script languages. Use with get_script_language().

---

Object get_singleton(name: StringName) const 

Returns the global singleton with the given name, or null if it does not exist. Often used for plugins. See also has_singleton() and get_singleton_list().

Note: Global singletons are not the same as autoloaded nodes, which are configurable in the project settings.

---

PackedStringArray get_singleton_list() const 

Returns a list of names of all available global singletons. See also get_singleton().

---

Dictionary get_version_info() const 

Returns the current engine version information as a Dictionary containing the following entries:

- major - Major version number as an int;
- minor - Minor version number as an int;
- patch - Patch version number as an int;
- hex - Full version encoded as a hexadecimal int with one byte (2 hex digits) per number (see example below);
- status - Status (such as "beta", "rc1", "rc2", "stable", etc.) as a String;
- build - Build name (e.g. "custom_build") as a String;
- hash - Full Git commit hash as a String;
- timestamp - Holds the Git commit date UNIX timestamp in seconds as an int, or 0 if unavailable;
- string - major, minor, patch, status, and build in a single String.

The hex value is encoded as follows, from left to right: one byte for the major, one byte for the minor, one byte for the patch version. For example, "3.1.12" would be 0x03010C.

Note: The hex value is still an int internally, and printing it will give you its decimal representation, which is not particularly meaningful. Use hexadecimal literals for quick version comparisons from code:

```
if Engine.get_version_info().hex >= 0x040100:
    pass # Do things specific to version 4.1 or later.
else:
    pass # Do things specific to versions before 4.1.
```

```
if ((int)Engine.GetVersionInfo()["hex"] >= 0x040100)
{
    // Do things specific to version 4.1 or later.
}
else
{
    // Do things specific to versions before 4.1.
}
```

---

String get_write_movie_path() const 

Returns the path to the MovieWriter's output file, or an empty string if the engine wasn't started in Movie Maker mode. The default path can be changed in ProjectSettings.editor/movie_writer/movie_file.

---

bool has_singleton(name: StringName) const 

Returns true if a singleton with the given name exists in the global scope. See also get_singleton().

```
print(Engine.has_singleton("OS"))          # Prints true
print(Engine.has_singleton("Engine"))      # Prints true
print(Engine.has_singleton("AudioServer")) # Prints true
print(Engine.has_singleton("Unknown"))     # Prints false
```

```
GD.Print(Engine.HasSingleton("OS"));          // Prints True
GD.Print(Engine.HasSingleton("Engine"));      // Prints True
GD.Print(Engine.HasSingleton("AudioServer")); // Prints True
GD.Print(Engine.HasSingleton("Unknown"));     // Prints False
```

Note: Global singletons are not the same as autoloaded nodes, which are configurable in the project settings.

---

bool is_editor_hint() const 

Returns true if the script is currently running inside the editor, otherwise returns false. This is useful for @tool scripts to conditionally draw editor helpers, or prevent accidentally running "game" code that would affect the scene state while in the editor:

```
if Engine.is_editor_hint():
    draw_gizmos()
else:
    simulate_physics()
```

```
if (Engine.IsEditorHint())
    DrawGizmos();
else
    SimulatePhysics();
```

See Running code in the editor in the documentation for more information.

Note: To detect whether the script is running on an editor build (such as when pressing F5), use OS.has_feature() with the "editor" argument instead. OS.has_feature("editor") evaluate to true both when the script is running in the editor and when running the project from the editor, but returns false when run from an exported project.

---

bool is_embedded_in_editor() const 

Returns true if the engine is running embedded in the editor. This is useful to prevent attempting to update window mode or window flags that are not supported when running the project embedded in the editor.

---

bool is_in_physics_frame() const 

Returns true if the engine is inside the fixed physics process step of the main loop.

```gdscript
func _enter_tree():
    # Depending on when the node is added to the tree,
    # prints either "true" or "false".
    print(Engine.is_in_physics_frame())
func _process(delta):
    print(Engine.is_in_physics_frame()) # Prints false
func _physics_process(delta):
    print(Engine.is_in_physics_frame()) # Prints true
```

---

Error register_script_language(language: ScriptLanguage) 

Registers a ScriptLanguage instance to be available with ScriptServer.

Returns:

- @GlobalScope.OK on success;
- @GlobalScope.ERR_UNAVAILABLE if ScriptServer has reached the limit and cannot register any new language;
- @GlobalScope.ERR_ALREADY_EXISTS if ScriptServer already contains a language with similar extension/name/type.

---

void register_singleton(name: StringName, instance: Object) 

Registers the given Object instance as a singleton, available globally under name. Useful for plugins.

---

Error unregister_script_language(language: ScriptLanguage) 

Unregisters the ScriptLanguage instance from ScriptServer.

Returns:

- @GlobalScope.OK on success;
- @GlobalScope.ERR_DOES_NOT_EXIST if the language is not registered in ScriptServer.

---

void unregister_singleton(name: StringName) 

Removes the singleton registered under name. The singleton object is not freed. Only works with user-defined singletons registered with register_singleton().
# EngineDebugger

Inherits: Object

Exposes the internal debugger.

## Description

EngineDebugger handles the communication between the editor and the running game. It is active in the running game. Messages can be sent/received through it. It also manages the profilers.

## Methods

void | clear_breakpoints()
void | debug(can_continue: bool = true, is_error_breakpoint: bool = false)
int | get_depth() const
int | get_lines_left() const
bool | has_capture(name: StringName)
bool | has_profiler(name: StringName)
void | insert_breakpoint(line: int, source: StringName)
bool | is_active()
bool | is_breakpoint(line: int, source: StringName) const
bool | is_profiling(name: StringName)
bool | is_skipping_breakpoints() const
void | line_poll()
void | profiler_add_frame_data(name: StringName, data: Array)
void | profiler_enable(name: StringName, enable: bool, arguments: Array = [])
void | register_message_capture(name: StringName, callable: Callable)
void | register_profiler(name: StringName, profiler: EngineProfiler)
void | remove_breakpoint(line: int, source: StringName)
void | script_debug(language: ScriptLanguage, can_continue: bool = true, is_error_breakpoint: bool = false)
void | send_message(message: String, data: Array)
void | set_depth(depth: int)
void | set_lines_left(lines: int)
void | unregister_message_capture(name: StringName)
void | unregister_profiler(name: StringName)

---

## Method Descriptions

void clear_breakpoints() 

Clears all breakpoints.

---

void debug(can_continue: bool = true, is_error_breakpoint: bool = false) 

Starts a debug break in script execution, optionally specifying whether the program can continue based on can_continue and whether the break was due to a breakpoint.

---

int get_depth() const 

Experimental: This method may be changed or removed in future versions.

Returns the current debug depth.

---

int get_lines_left() const 

Experimental: This method may be changed or removed in future versions.

Returns the number of lines that remain.

---

bool has_capture(name: StringName) 

Returns true if a capture with the given name is present otherwise false.

---

bool has_profiler(name: StringName) 

Returns true if a profiler with the given name is present otherwise false.

---

void insert_breakpoint(line: int, source: StringName) 

Inserts a new breakpoint with the given source and line.

---

bool is_active() 

Returns true if the debugger is active otherwise false.

---

bool is_breakpoint(line: int, source: StringName) const 

Returns true if the given source and line represent an existing breakpoint.

---

bool is_profiling(name: StringName) 

Returns true if a profiler with the given name is present and active otherwise false.

---

bool is_skipping_breakpoints() const 

Returns true if the debugger is skipping breakpoints otherwise false.

---

void line_poll() 

Forces a processing loop of debugger events. The purpose of this method is just processing events every now and then when the script might get too busy, so that bugs like infinite loops can be caught.

---

void profiler_add_frame_data(name: StringName, data: Array) 

Calls the add callable of the profiler with given name and data.

---

void profiler_enable(name: StringName, enable: bool, arguments: Array = []) 

Calls the toggle callable of the profiler with given name and arguments. Enables/Disables the same profiler depending on enable argument.

---

void register_message_capture(name: StringName, callable: Callable) 

Registers a message capture with given name. If name is "my_message" then messages starting with "my_message:" will be called with the given callable.

The callable must accept a message string and a data array as argument. The callable should return true if the message is recognized.

Note: The callable will receive the message with the prefix stripped, unlike EditorDebuggerPlugin._capture(). See the EditorDebuggerPlugin description for an example.

---

void register_profiler(name: StringName, profiler: EngineProfiler) 

Registers a profiler with the given name. See EngineProfiler for more information.

---

void remove_breakpoint(line: int, source: StringName) 

Removes a breakpoint with the given source and line.

---

void script_debug(language: ScriptLanguage, can_continue: bool = true, is_error_breakpoint: bool = false) 

Starts a debug break in script execution, optionally specifying whether the program can continue based on can_continue and whether the break was due to a breakpoint.

---

void send_message(message: String, data: Array) 

Sends a message with given message and data array.

---

void set_depth(depth: int) 

Experimental: This method may be changed or removed in future versions.

Sets the current debugging depth.

---

void set_lines_left(lines: int) 

Experimental: This method may be changed or removed in future versions.

Sets the current debugging lines that remain.

---

void unregister_message_capture(name: StringName) 

Unregisters the message capture with given name.

---

void unregister_profiler(name: StringName) 

Unregisters a profiler with given name.
# EngineProfiler

Inherits: RefCounted < Object

Base class for creating custom profilers.

## Description

This class can be used to implement custom profilers that are able to interact with the engine and editor debugger.

See EngineDebugger and EditorDebuggerPlugin for more information.

## Methods

void | _add_frame(data: Array) virtual
void | _tick(frame_time: float, process_time: float, physics_time: float, physics_frame_time: float) virtual
void | _toggle(enable: bool, options: Array) virtual

---

## Method Descriptions

void _add_frame(data: Array) virtual 

Called when data is added to profiler using EngineDebugger.profiler_add_frame_data().

---

void _tick(frame_time: float, process_time: float, physics_time: float, physics_frame_time: float) virtual 

Called once every engine iteration when the profiler is active with information about the current frame. All time values are in seconds. Lower values represent faster processing times and are therefore considered better.

---

void _toggle(enable: bool, options: Array) virtual 

Called when the profiler is enabled/disabled, along with a set of options.
# Expression

Inherits: RefCounted < Object

A class that stores an expression you can execute.

## Description

An expression can be made of any arithmetic operation, built-in math function call, method call of a passed instance, or built-in type construction call.

An example expression text using the built-in math functions could be sqrt(pow(3, 2) + pow(4, 2)).

In the following example we use a LineEdit node to write our expression and show the result.

```
var expression = Expression.new()
func _ready():
    $LineEdit.text_submitted.connect(self._on_text_submitted)
func _on_text_submitted(command):
    var error = expression.parse(command)
    if error != OK:
        print(expression.get_error_text())
        return
    var result = expression.execute()
    if not expression.has_execute_failed():
        $LineEdit.text = str(result)
```

```
private Expression _expression = new Expression();
public override void _Ready()
{
    GetNode("LineEdit").TextSubmitted += OnTextEntered;
}
private void OnTextEntered(string command)
{
    Error error = _expression.Parse(command);
    if (error != Error.Ok)
    {
        GD.Print(_expression.GetErrorText());
        return;
    }
    Variant result = _expression.Execute();
    if (!_expression.HasExecuteFailed())
    {
        GetNode("LineEdit").Text = result.ToString();
    }
}
```

## Tutorials

- Evaluating Expressions

## Methods

Variant | execute(inputs: Array = [], base_instance: Object = null, show_error: bool = true, const_calls_only: bool = false)
String | get_error_text() const
bool | has_execute_failed() const
Error | parse(expression: String, input_names: PackedStringArray = PackedStringArray())

---

## Method Descriptions

Variant execute(inputs: Array = [], base_instance: Object = null, show_error: bool = true, const_calls_only: bool = false) 

Executes the expression that was previously parsed by parse() and returns the result. Before you use the returned object, you should check if the method failed by calling has_execute_failed().

If you defined input variables in parse(), you can specify their values in the inputs array, in the same order.

---

String get_error_text() const 

Returns the error text if parse() or execute() has failed.

---

bool has_execute_failed() const 

Returns true if execute() has failed.

---

Error parse(expression: String, input_names: PackedStringArray = PackedStringArray()) 

Parses the expression and returns an Error code.

You can optionally specify names of variables that may appear in the expression with input_names, so that you can bind them when it gets executed.
# FileAccess

Inherits: RefCounted < Object

Provides methods for file reading and writing operations.

## Description

This class can be used to permanently store data in the user device's file system and to read from it. This is useful for storing game save data or player configuration files.

Example: How to write and read from a file. The file named "save_game.dat" will be stored in the user data folder, as specified in the Data paths documentation:

```
func save_to_file(content):
    var file = FileAccess.open("user://save_game.dat", FileAccess.WRITE)
    file.store_string(content)
func load_from_file():
    var file = FileAccess.open("user://save_game.dat", FileAccess.READ)
    var content = file.get_as_text()
    return content
```

```
public void SaveToFile(string content)
{
    using var file = FileAccess.Open("user://save_game.dat", FileAccess.ModeFlags.Write);
    file.StoreString(content);
}
public string LoadFromFile()
{
    using var file = FileAccess.Open("user://save_game.dat", FileAccess.ModeFlags.Read);
    string content = file.GetAsText();
    return content;
}
```

A FileAccess instance has its own file cursor, which is the position in bytes in the file where the next read/write operation will occur. Functions such as get_8(), get_16(), store_8(), and store_16() will move the file cursor forward by the number of bytes read/written. The file cursor can be moved to a specific position using seek() or seek_end(), and its position can be retrieved using get_position().

A FileAccess instance will close its file when the instance is freed. Since it inherits RefCounted, this happens automatically when it is no longer in use. close() can be called to close it earlier. In C#, the reference must be disposed manually, which can be done with the using statement or by calling the Dispose method directly.

Note: To access project resources once exported, it is recommended to use ResourceLoader instead of FileAccess, as some files are converted to engine-specific formats and their original source files might not be present in the exported PCK package. If using FileAccess, make sure the file is included in the export by changing its import mode to Keep File (exported as is) in the Import dock, or, for files where this option is not available, change the non-resource export filter in the Export dialog to include the file's extension (e.g. *.txt).

Note: Files are automatically closed only if the process exits "normally" (such as by clicking the window manager's close button or pressing Alt + F4). If you stop the project execution by pressing F8 while the project is running, the file won't be closed as the game process will be killed. You can work around this by calling flush() at regular intervals.

## Tutorials

- File system
- Runtime file loading and saving
- Binary serialization API
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

bool | big_endian

## Methods

void | close()
FileAccess | create_temp(mode_flags: ModeFlags, prefix: String = "", extension: String = "", keep: bool = false) static
bool | eof_reached() const
bool | file_exists(path: String) static
void | flush()
int | get_8() const
int | get_16() const
int | get_32() const
int | get_64() const
int | get_access_time(file: String) static
String | get_as_text() const
PackedByteArray | get_buffer(length: int) const
PackedStringArray | get_csv_line(delim: String = ",") const
float | get_double() const
Error | get_error() const
PackedByteArray | get_extended_attribute(file: String, attribute_name: String) static
String | get_extended_attribute_string(file: String, attribute_name: String) static
PackedStringArray | get_extended_attributes_list(file: String) static
PackedByteArray | get_file_as_bytes(path: String) static
String | get_file_as_string(path: String) static
float | get_float() const
float | get_half() const
bool | get_hidden_attribute(file: String) static
int | get_length() const
String | get_line() const
String | get_md5(path: String) static
int | get_modified_time(file: String) static
Error | get_open_error() static
String | get_pascal_string()
String | get_path() const
String | get_path_absolute() const
int | get_position() const
bool | get_read_only_attribute(file: String) static
float | get_real() const
String | get_sha256(path: String) static
int | get_size(file: String) static
BitField[UnixPermissionFlags] | get_unix_permissions(file: String) static
Variant | get_var(allow_objects: bool = false) const
bool | is_open() const
FileAccess | open(path: String, flags: ModeFlags) static
FileAccess | open_compressed(path: String, mode_flags: ModeFlags, compression_mode: CompressionMode = 0) static
FileAccess | open_encrypted(path: String, mode_flags: ModeFlags, key: PackedByteArray, iv: PackedByteArray = PackedByteArray()) static
FileAccess | open_encrypted_with_pass(path: String, mode_flags: ModeFlags, pass: String) static
Error | remove_extended_attribute(file: String, attribute_name: String) static
Error | resize(length: int)
void | seek(position: int)
void | seek_end(position: int = 0)
Error | set_extended_attribute(file: String, attribute_name: String, data: PackedByteArray) static
Error | set_extended_attribute_string(file: String, attribute_name: String, data: String) static
Error | set_hidden_attribute(file: String, hidden: bool) static
Error | set_read_only_attribute(file: String, ro: bool) static
Error | set_unix_permissions(file: String, permissions: BitField[UnixPermissionFlags]) static
bool | store_8(value: int)
bool | store_16(value: int)
bool | store_32(value: int)
bool | store_64(value: int)
bool | store_buffer(buffer: PackedByteArray)
bool | store_csv_line(values: PackedStringArray, delim: String = ",")
bool | store_double(value: float)
bool | store_float(value: float)
bool | store_half(value: float)
bool | store_line(line: String)
bool | store_pascal_string(string: String)
bool | store_real(value: float)
bool | store_string(string: String)
bool | store_var(value: Variant, full_objects: bool = false)

---

## Enumerations

enum ModeFlags
ModeFlags READ = 1

Opens the file for read operations. The file cursor is positioned at the beginning of the file.

ModeFlags WRITE = 2

Opens the file for write operations. If the file exists, it is truncated to zero length and its contents are cleared. Otherwise, it is created.

Note: When creating a file it must be in an already existing directory. To recursively create directories for a file path, see DirAccess.make_dir_recursive().

ModeFlags READ_WRITE = 3

Opens the file for read and write operations. Does not truncate the file. The file cursor is positioned at the beginning of the file.

ModeFlags WRITE_READ = 7

Opens the file for read and write operations. If the file exists, it is truncated to zero length and its contents are cleared. Otherwise, it is created. The file cursor is positioned at the beginning of the file.

Note: When creating a file it must be in an already existing directory. To recursively create directories for a file path, see DirAccess.make_dir_recursive().

---

enum CompressionMode
CompressionMode COMPRESSION_FASTLZ = 0

Uses the FastLZ [https://fastlz.org/] compression method.

CompressionMode COMPRESSION_DEFLATE = 1

Uses the DEFLATE [https://en.wikipedia.org/wiki/DEFLATE] compression method.

CompressionMode COMPRESSION_ZSTD = 2

Uses the Zstandard [https://facebook.github.io/zstd/] compression method.

CompressionMode COMPRESSION_GZIP = 3

Uses the gzip [https://www.gzip.org/] compression method.

CompressionMode COMPRESSION_BROTLI = 4

Uses the brotli [https://github.com/google/brotli] compression method (only decompression is supported).

---

flags UnixPermissionFlags: 

UnixPermissionFlags UNIX_READ_OWNER = 256

Read for owner bit.

UnixPermissionFlags UNIX_WRITE_OWNER = 128

Write for owner bit.

UnixPermissionFlags UNIX_EXECUTE_OWNER = 64

Execute for owner bit.

UnixPermissionFlags UNIX_READ_GROUP = 32

Read for group bit.

UnixPermissionFlags UNIX_WRITE_GROUP = 16

Write for group bit.

UnixPermissionFlags UNIX_EXECUTE_GROUP = 8

Execute for group bit.

UnixPermissionFlags UNIX_READ_OTHER = 4

Read for other bit.

UnixPermissionFlags UNIX_WRITE_OTHER = 2

Write for other bit.

UnixPermissionFlags UNIX_EXECUTE_OTHER = 1

Execute for other bit.

UnixPermissionFlags UNIX_SET_USER_ID = 2048

Set user id on execution bit.

UnixPermissionFlags UNIX_SET_GROUP_ID = 1024

Set group id on execution bit.

UnixPermissionFlags UNIX_RESTRICTED_DELETE = 512

Restricted deletion (sticky) bit.

---

## Property Descriptions

bool big_endian 

- void set_big_endian(value: bool)
- bool is_big_endian()

If true, the file is read with big-endian endianness [https://en.wikipedia.org/wiki/Endianness]. If false, the file is read with little-endian endianness. If in doubt, leave this to false as most files are written with little-endian endianness.

Note: This is always reset to system endianness, which is little-endian on all supported platforms, whenever you open the file. Therefore, you must set big_endian after opening the file, not before.

---

## Method Descriptions

void close() 

Closes the currently opened file and prevents subsequent read/write operations. Use flush() to persist the data to disk without closing the file.

Note: FileAccess will automatically close when it's freed, which happens when it goes out of scope or when it gets assigned with null. In C# the reference must be disposed after we are done using it, this can be done with the using statement or calling the Dispose method directly.

---

FileAccess create_temp(mode_flags: ModeFlags, prefix: String = "", extension: String = "", keep: bool = false) static 

Creates a temporary file. This file will be freed when the returned FileAccess is freed.

If prefix is not empty, it will be prefixed to the file name, separated by a -.

If extension is not empty, it will be appended to the temporary file name.

If keep is true, the file is not deleted when the returned FileAccess is freed.

Returns null if opening the file failed. You can use get_open_error() to check the error that occurred.

---

bool eof_reached() const 

Returns true if the file cursor has already read past the end of the file.

Note: eof_reached() == false cannot be used to check whether there is more data available. To loop while there is more data available, use:

```
while file.get_position() < file.get_length():
    # Read data
```

```
while (file.GetPosition() < file.GetLength())
{
    // Read data
}
```

---

bool file_exists(path: String) static 

Returns true if the file exists in the given path.

Note: Many resources types are imported (e.g. textures or sound files), and their source asset will not be included in the exported game, as only the imported version is used. See ResourceLoader.exists() for an alternative approach that takes resource remapping into account.

For a non-static, relative equivalent, use DirAccess.file_exists().

---

void flush() 

Writes the file's buffer to disk. Flushing is automatically performed when the file is closed. This means you don't need to call flush() manually before closing a file. Still, calling flush() can be used to ensure the data is safe even if the project crashes instead of being closed gracefully.

Note: Only call flush() when you actually need it. Otherwise, it will decrease performance due to constant disk writes.

---

int get_8() const 

Returns the next 8 bits from the file as an integer. This advances the file cursor by 1 byte. See store_8() for details on what values can be stored and retrieved this way.

---

int get_16() const 

Returns the next 16 bits from the file as an integer. This advances the file cursor by 2 bytes. See store_16() for details on what values can be stored and retrieved this way.

---

int get_32() const 

Returns the next 32 bits from the file as an integer. This advances the file cursor by 4 bytes. See store_32() for details on what values can be stored and retrieved this way.

---

int get_64() const 

Returns the next 64 bits from the file as an integer. This advances the file cursor by 8 bytes. See store_64() for details on what values can be stored and retrieved this way.

---

int get_access_time(file: String) static 

Returns the last time the file was accessed in Unix timestamp format, or 0 on error. This Unix timestamp can be converted to another format using the Time singleton.

---

String get_as_text() const 

Returns the whole file as a String. Text is interpreted as being UTF-8 encoded. This ignores the file cursor and does not affect it.

---

PackedByteArray get_buffer(length: int) const 

Returns next length bytes of the file as a PackedByteArray. This advances the file cursor by length bytes.

---

PackedStringArray get_csv_line(delim: String = ",") const 

Returns the next value of the file in CSV (Comma-Separated Values) format. You can pass a different delimiter delim to use other than the default "," (comma). This delimiter must be one-character long, and cannot be a double quotation mark.

Text is interpreted as being UTF-8 encoded. Text values must be enclosed in double quotes if they include the delimiter character. Double quotes within a text value can be escaped by doubling their occurrence. This advances the file cursor to after the newline character at the end of the line.

For example, the following CSV lines are valid and will be properly parsed as two strings each:

```
Alice,"Hello, Bob!"
Bob,Alice! What a surprise!
Alice,"I thought you'd reply with ""Hello, world""."
```

Note how the second line can omit the enclosing quotes as it does not include the delimiter. However it could very well use quotes, it was only written without for demonstration purposes. The third line must use "" for each quotation mark that needs to be interpreted as such instead of the end of a text value.

---

float get_double() const 

Returns the next 64 bits from the file as a floating-point number. This advances the file cursor by 8 bytes.

---

Error get_error() const 

Returns the last error that happened when trying to perform operations. Compare with the ERR_FILE_* constants from Error.

---

PackedByteArray get_extended_attribute(file: String, attribute_name: String) static 

Reads the file extended attribute with name attribute_name as a byte array.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Extended attributes support depends on the file system. Attributes will be lost when the file is moved between incompatible file systems.

Note: On Linux, only "user" namespace attributes are accessible, namespace prefix should not be included.

Note: On Windows, alternate data streams are used to store extended attributes.

---

String get_extended_attribute_string(file: String, attribute_name: String) static 

Reads the file extended attribute with name attribute_name as a UTF-8 encoded string.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Extended attributes support depends on the file system. Attributes will be lost when the file is moved between incompatible file systems.

Note: On Linux, only "user" namespace attributes are accessible, namespace prefix should not be included.

Note: On Windows, alternate data streams are used to store extended attributes.

---

PackedStringArray get_extended_attributes_list(file: String) static 

Returns a list of file extended attributes.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Extended attributes support depends on the file system. Attributes will be lost when the file is moved between incompatible file systems.

Note: On Linux, only "user" namespace attributes are accessible, namespace prefix should not be included.

Note: On Windows, alternate data streams are used to store extended attributes.

---

PackedByteArray get_file_as_bytes(path: String) static 

Returns the whole path file contents as a PackedByteArray without any decoding.

Returns an empty PackedByteArray if an error occurred while opening the file. You can use get_open_error() to check the error that occurred.

---

String get_file_as_string(path: String) static 

Returns the whole path file contents as a String. Text is interpreted as being UTF-8 encoded.

Returns an empty String if an error occurred while opening the file. You can use get_open_error() to check the error that occurred.

---

float get_float() const 

Returns the next 32 bits from the file as a floating-point number. This advances the file cursor by 4 bytes.

---

float get_half() const 

Returns the next 16 bits from the file as a half-precision floating-point number. This advances the file cursor by 2 bytes.

---

bool get_hidden_attribute(file: String) static 

Returns true if the hidden attribute is set on the file at the given path.

Note: This method is implemented on iOS, BSD, macOS, and Windows.

---

int get_length() const 

Returns the size of the file in bytes. For a pipe, returns the number of bytes available for reading from the pipe.

---

String get_line() const 

Returns the next line of the file as a String. The returned string doesn't include newline (\n) or carriage return (\r) characters, but does include any other leading or trailing whitespace. This advances the file cursor to after the newline character at the end of the line.

Text is interpreted as being UTF-8 encoded.

---

String get_md5(path: String) static 

Returns an MD5 String representing the file at the given path or an empty String on failure.

---

int get_modified_time(file: String) static 

Returns the last time the file was modified in Unix timestamp format, or 0 on error. This Unix timestamp can be converted to another format using the Time singleton.

---

Error get_open_error() static 

Returns the result of the last open() call in the current thread.

---

String get_pascal_string() 

Returns a String saved in Pascal format from the file, meaning that the length of the string is explicitly stored at the start. See store_pascal_string(). This may include newline characters. The file cursor is advanced after the bytes read.

Text is interpreted as being UTF-8 encoded.

---

String get_path() const 

Returns the path as a String for the current open file.

---

String get_path_absolute() const 

Returns the absolute path as a String for the current open file.

---

int get_position() const 

Returns the file cursor's position in bytes from the beginning of the file. This is the file reading/writing cursor set by seek() or seek_end() and advanced by read/write operations.

---

bool get_read_only_attribute(file: String) static 

Returns true if the read only attribute is set on the file at the given path.

Note: This method is implemented on iOS, BSD, macOS, and Windows.

---

float get_real() const 

Returns the next bits from the file as a floating-point number. This advances the file cursor by either 4 or 8 bytes, depending on the precision used by the Godot build that saved the file.

If the file was saved by a Godot build compiled with the precision=single option (the default), the number of read bits for that file is 32. Otherwise, if compiled with the precision=double option, the number of read bits is 64.

---

String get_sha256(path: String) static 

Returns an SHA-256 String representing the file at the given path or an empty String on failure.

---

int get_size(file: String) static 

Returns the size of the file at the given path, in bytes, or -1 on error.

---

BitField[UnixPermissionFlags] get_unix_permissions(file: String) static 

Returns the UNIX permissions of the file at the given path.

Note: This method is implemented on iOS, Linux/BSD, and macOS.

---

Variant get_var(allow_objects: bool = false) const 

Returns the next Variant value from the file. If allow_objects is true, decoding objects is allowed. This advances the file cursor by the number of bytes read.

Internally, this uses the same decoding mechanism as the @GlobalScope.bytes_to_var() method, as described in the Binary serialization API documentation.

Warning: Deserialized objects can contain code which gets executed. Do not use this option if the serialized object comes from untrusted sources to avoid potential security threats such as remote code execution.

---

bool is_open() const 

Returns true if the file is currently opened.

---

FileAccess open(path: String, flags: ModeFlags) static 

Creates a new FileAccess object and opens the file for writing or reading, depending on the flags.

Returns null if opening the file failed. You can use get_open_error() to check the error that occurred.

---

FileAccess open_compressed(path: String, mode_flags: ModeFlags, compression_mode: CompressionMode = 0) static 

Creates a new FileAccess object and opens a compressed file for reading or writing.

Note: open_compressed() can only read files that were saved by Godot, not third-party compression formats. See GitHub issue #28999 [https://github.com/godotengine/godot/issues/28999] for a workaround.

Returns null if opening the file failed. You can use get_open_error() to check the error that occurred.

---

FileAccess open_encrypted(path: String, mode_flags: ModeFlags, key: PackedByteArray, iv: PackedByteArray = PackedByteArray()) static 

Creates a new FileAccess object and opens an encrypted file in write or read mode. You need to pass a binary key to encrypt/decrypt it.

Note: The provided key must be 32 bytes long.

Returns null if opening the file failed. You can use get_open_error() to check the error that occurred.

---

FileAccess open_encrypted_with_pass(path: String, mode_flags: ModeFlags, pass: String) static 

Creates a new FileAccess object and opens an encrypted file in write or read mode. You need to pass a password to encrypt/decrypt it.

Returns null if opening the file failed. You can use get_open_error() to check the error that occurred.

---

Error remove_extended_attribute(file: String, attribute_name: String) static 

Removes file extended attribute with name attribute_name.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Extended attributes support depends on the file system. Attributes will be lost when the file is moved between incompatible file systems.

Note: On Linux, only "user" namespace attributes are accessible, namespace prefix should not be included.

Note: On Windows, alternate data streams are used to store extended attributes.

---

Error resize(length: int) 

Resizes the file to a specified length. The file must be open in a mode that permits writing. If the file is extended, NUL characters are appended. If the file is truncated, all data from the end file to the original length of the file is lost.

---

void seek(position: int) 

Sets the file cursor to the specified position in bytes, from the beginning of the file. This changes the value returned by get_position().

---

void seek_end(position: int = 0) 

Sets the file cursor to the specified position in bytes, from the end of the file. This changes the value returned by get_position().

Note: This is an offset, so you should use negative numbers otherwise the file cursor will move past the end of the file.

---

Error set_extended_attribute(file: String, attribute_name: String, data: PackedByteArray) static 

Writes file extended attribute with name attribute_name as a byte array.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Extended attributes support depends on the file system. Attributes will be lost when the file is moved between incompatible file systems.

Note: On Linux, only "user" namespace attributes are accessible, namespace prefix should not be included.

Note: On Windows, alternate data streams are used to store extended attributes.

---

Error set_extended_attribute_string(file: String, attribute_name: String, data: String) static 

Writes file extended attribute with name attribute_name as a UTF-8 encoded string.

Note: This method is implemented on Linux, macOS, and Windows.

Note: Extended attributes support depends on the file system. Attributes will be lost when the file is moved between incompatible file systems.

Note: On Linux, only "user" namespace attributes are accessible, namespace prefix should not be included.

Note: On Windows, alternate data streams are used to store extended attributes.

---

Error set_hidden_attribute(file: String, hidden: bool) static 

Sets file hidden attribute.

Note: This method is implemented on iOS, BSD, macOS, and Windows.

---

Error set_read_only_attribute(file: String, ro: bool) static 

Sets file read only attribute.

Note: This method is implemented on iOS, BSD, macOS, and Windows.

---

Error set_unix_permissions(file: String, permissions: BitField[UnixPermissionFlags]) static 

Sets file UNIX permissions.

Note: This method is implemented on iOS, Linux/BSD, and macOS.

---

bool store_8(value: int) 

Stores an integer as 8 bits in the file. This advances the file cursor by 1 byte. Returns true if the operation is successful.

Note: The value should lie in the interval [0, 255]. Any other value will overflow and wrap around.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

To store a signed integer, use store_64(), or convert it manually (see store_16() for an example).

---

bool store_16(value: int) 

Stores an integer as 16 bits in the file. This advances the file cursor by 2 bytes. Returns true if the operation is successful.

Note: The value should lie in the interval [0, 2^16 - 1]. Any other value will overflow and wrap around.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

To store a signed integer, use store_64() or store a signed integer from the interval [-2^15, 2^15 - 1] (i.e. keeping one bit for the signedness) and compute its sign manually when reading. For example:

```
const MAX_15B = 1 << 15
const MAX_16B = 1 << 16
func unsigned16_to_signed(unsigned):
    return (unsigned + MAX_15B) % MAX_16B - MAX_15B
func _ready():
    var f = FileAccess.open("user://file.dat", FileAccess.WRITE_READ)
    f.store_16(-42) # This wraps around and stores 65494 (2^16 - 42).
    f.store_16(121) # In bounds, will store 121.
    f.seek(0) # Go back to start to read the stored value.
    var read1 = f.get_16() # 65494
    var read2 = f.get_16() # 121
    var converted1 = unsigned16_to_signed(read1) # -42
    var converted2 = unsigned16_to_signed(read2) # 121
```

```
public override void _Ready()
{
    using var f = FileAccess.Open("user://file.dat", FileAccess.ModeFlags.WriteRead);
    f.Store16(unchecked((ushort)-42)); // This wraps around and stores 65494 (2^16 - 42).
    f.Store16(121); // In bounds, will store 121.
    f.Seek(0); // Go back to start to read the stored value.
    ushort read1 = f.Get16(); // 65494
    ushort read2 = f.Get16(); // 121
    short converted1 = (short)read1; // -42
    short converted2 = (short)read2; // 121
}
```

---

bool store_32(value: int) 

Stores an integer as 32 bits in the file. This advances the file cursor by 4 bytes. Returns true if the operation is successful.

Note: The value should lie in the interval [0, 2^32 - 1]. Any other value will overflow and wrap around.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

To store a signed integer, use store_64(), or convert it manually (see store_16() for an example).

---

bool store_64(value: int) 

Stores an integer as 64 bits in the file. This advances the file cursor by 8 bytes. Returns true if the operation is successful.

Note: The value must lie in the interval [-2^63, 2^63 - 1] (i.e. be a valid int value).

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_buffer(buffer: PackedByteArray) 

Stores the given array of bytes in the file. This advances the file cursor by the number of bytes written. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_csv_line(values: PackedStringArray, delim: String = ",") 

Stores the given PackedStringArray in the file as a line formatted in the CSV (Comma-Separated Values) format. You can pass a different delimiter delim to use other than the default "," (comma). This delimiter must be one-character long.

Text will be encoded as UTF-8. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_double(value: float) 

Stores a floating-point number as 64 bits in the file. This advances the file cursor by 8 bytes. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_float(value: float) 

Stores a floating-point number as 32 bits in the file. This advances the file cursor by 4 bytes. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_half(value: float) 

Stores a half-precision floating-point number as 16 bits in the file. This advances the file cursor by 2 bytes. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_line(line: String) 

Stores line in the file followed by a newline character (\n), encoding the text as UTF-8. This advances the file cursor by the length of the line, after the newline character. The amount of bytes written depends on the UTF-8 encoded bytes, which may be different from String.length() which counts the number of UTF-32 codepoints. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_pascal_string(string: String) 

Stores the given String as a line in the file in Pascal format (i.e. also store the length of the string). Text will be encoded as UTF-8. This advances the file cursor by the number of bytes written depending on the UTF-8 encoded bytes, which may be different from String.length() which counts the number of UTF-32 codepoints. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_real(value: float) 

Stores a floating-point number in the file. This advances the file cursor by either 4 or 8 bytes, depending on the precision used by the current Godot build.

If using a Godot build compiled with the precision=single option (the default), this method will save a 32-bit float. Otherwise, if compiled with the precision=double option, this will save a 64-bit float. Returns true if the operation is successful.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_string(string: String) 

Stores string in the file without a newline character (\n), encoding the text as UTF-8. This advances the file cursor by the length of the string in UTF-8 encoded bytes, which may be different from String.length() which counts the number of UTF-32 codepoints. Returns true if the operation is successful.

Note: This method is intended to be used to write text files. The string is stored as a UTF-8 encoded buffer without string length or terminating zero, which means that it can't be loaded back easily. If you want to store a retrievable string in a binary file, consider using store_pascal_string() instead. For retrieving strings from a text file, you can use get_buffer(length).get_string_from_utf8() (if you know the length) or get_as_text().

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.

---

bool store_var(value: Variant, full_objects: bool = false) 

Stores any Variant value in the file. If full_objects is true, encoding objects is allowed (and can potentially include code). This advances the file cursor by the number of bytes written. Returns true if the operation is successful.

Internally, this uses the same encoding mechanism as the @GlobalScope.var_to_bytes() method, as described in the Binary serialization API documentation.

Note: Not all properties are included. Only properties that are configured with the @GlobalScope.PROPERTY_USAGE_STORAGE flag set will be serialized. You can add a new usage flag to a property by overriding the Object._get_property_list() method in your class. You can also check how property usage is configured by calling Object._get_property_list(). See PropertyUsageFlags for the possible usage flags.

Note: If an error occurs, the resulting value of the file position indicator is indeterminate.
# FramebufferCacheRD

Inherits: Object

Framebuffer cache manager for Rendering Device based renderers.

## Description

Framebuffer cache manager for RenderingDevice-based renderers. Provides a way to create a framebuffer and reuse it in subsequent calls for as long as the used textures exists. Framebuffers will automatically be cleaned up when dependent objects are freed.

## Methods

RID | get_cache_multipass(textures: Array[RID], passes: Array[RDFramebufferPass], views: int) static

---

## Method Descriptions

RID get_cache_multipass(textures: Array[RID], passes: Array[RDFramebufferPass], views: int) static 

Creates, or obtains a cached, framebuffer. textures lists textures accessed. passes defines the subpasses and texture allocation, if left empty a single pass is created and textures are allocated depending on their usage flags. views defines the number of views used when rendering.
# GDExtensionManager

Inherits: Object

Provides access to GDExtension functionality.

## Description

The GDExtensionManager loads, initializes, and keeps track of all available GDExtension libraries in the project.

Note: Do not worry about GDExtension unless you know what you are doing.

## Tutorials

- GDExtension overview
- GDExtension example in C++

## Methods

GDExtension | get_extension(path: String)
PackedStringArray | get_loaded_extensions() const
bool | is_extension_loaded(path: String) const
LoadStatus | load_extension(path: String)
LoadStatus | load_extension_from_function(path: String, init_func: const GDExtensionInitializationFunction*)
LoadStatus | reload_extension(path: String)
LoadStatus | unload_extension(path: String)

---

## Signals

extension_loaded(extension: GDExtension) 

Emitted after the editor has finished loading a new extension.

Note: This signal is only emitted in editor builds.

---

extension_unloading(extension: GDExtension) 

Emitted before the editor starts unloading an extension.

Note: This signal is only emitted in editor builds.

---

extensions_reloaded() 

Emitted after the editor has finished reloading one or more extensions.

---

## Enumerations

enum LoadStatus
LoadStatus LOAD_STATUS_OK = 0

The extension has loaded successfully.

LoadStatus LOAD_STATUS_FAILED = 1

The extension has failed to load, possibly because it does not exist or has missing dependencies.

LoadStatus LOAD_STATUS_ALREADY_LOADED = 2

The extension has already been loaded.

LoadStatus LOAD_STATUS_NOT_LOADED = 3

The extension has not been loaded.

LoadStatus LOAD_STATUS_NEEDS_RESTART = 4

The extension requires the application to restart to fully load.

---

## Method Descriptions

GDExtension get_extension(path: String) 

Returns the GDExtension at the given file path, or null if it has not been loaded or does not exist.

---

PackedStringArray get_loaded_extensions() const 

Returns the file paths of all currently loaded extensions.

---

bool is_extension_loaded(path: String) const 

Returns true if the extension at the given file path has already been loaded successfully. See also get_loaded_extensions().

---

LoadStatus load_extension(path: String) 

Loads an extension by absolute file path. The path needs to point to a valid GDExtension. Returns LOAD_STATUS_OK if successful.

---

LoadStatus load_extension_from_function(path: String, init_func: const GDExtensionInitializationFunction*) 

Loads the extension already in address space via the given path and initialization function. The path needs to be unique and start with "libgodot://". Returns LOAD_STATUS_OK if successful.

---

LoadStatus reload_extension(path: String) 

Reloads the extension at the given file path. The path needs to point to a valid GDExtension, otherwise this method may return either LOAD_STATUS_NOT_LOADED or LOAD_STATUS_FAILED.

Note: You can only reload extensions in the editor. In release builds, this method always fails and returns LOAD_STATUS_FAILED.

---

LoadStatus unload_extension(path: String) 

Unloads an extension by file path. The path needs to point to an already loaded GDExtension, otherwise this method returns LOAD_STATUS_NOT_LOADED.
# GDScriptLanguageProtocol

Experimental: This class may be changed or removed in future versions.

Inherits: JSONRPC < Object

GDScript language server.

## Description

Provides access to certain features that are implemented in the language server.

Note: This class is not a language server client that can be used to access LSP functionality. It only provides access to a limited set of features that is implemented using the same technical foundation as the language server.

## Methods

GDScriptTextDocument | get_text_document()
GDScriptWorkspace | get_workspace()
Variant | initialize(params: Dictionary)
void | initialized(params: Variant)
bool | is_initialized() const
bool | is_smart_resolve_enabled() const
void | notify_client(method: String, params: Variant = null, client_id: int = -1)
Error | on_client_connected()
void | on_client_disconnected(client_id: int)

---

## Method Descriptions

GDScriptTextDocument get_text_document() 

Deprecated: GDScriptTextDocument is deprecated.

Returns the language server's GDScriptTextDocument instance.

---

GDScriptWorkspace get_workspace() 

Returns the language server's GDScriptWorkspace instance.

---

Variant initialize(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

void initialized(params: Variant) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

bool is_initialized() const 

Returns true if the language server was initialized by a language server client, false otherwise.

---

bool is_smart_resolve_enabled() const 

Returns true if the language server is providing the smart resolve feature, false otherwise. The feature can be configured through the editor settings.

---

void notify_client(method: String, params: Variant = null, client_id: int = -1) 

Deprecated: Might result in unwanted side effects for connected clients.

---

Error on_client_connected() 

Deprecated: Might result in unwanted side effects for connected clients.

---

void on_client_disconnected(client_id: int) 

Deprecated: Might result in unwanted side effects for connected clients.
# GDScriptTextDocument

Deprecated: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Document related language server functionality.

## Description

Provides language server functionality related to documents.

## Methods

Array | codeLens(params: Dictionary)
Array | colorPresentation(params: Dictionary)
Array | completion(params: Dictionary)
Variant | declaration(params: Dictionary)
Array | definition(params: Dictionary)
void | didChange(params: Variant)
void | didClose(params: Variant)
void | didOpen(params: Variant)
void | didSave(params: Variant)
Array | documentLink(params: Dictionary)
Array | documentSymbol(params: Dictionary)
Array | foldingRange(params: Dictionary)
Variant | hover(params: Dictionary)
Variant | nativeSymbol(params: Dictionary)
Variant | prepareRename(params: Dictionary)
Array | references(params: Dictionary)
Dictionary | rename(params: Dictionary)
Dictionary | resolve(params: Dictionary)
void | show_native_symbol_in_editor(symbol_id: String)
Variant | signatureHelp(params: Dictionary)
void | willSaveWaitUntil(params: Variant)

---

## Method Descriptions

Array codeLens(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Array colorPresentation(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Array completion(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Variant declaration(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Array definition(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

void didChange(params: Variant) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

void didClose(params: Variant) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

void didOpen(params: Variant) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

void didSave(params: Variant) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Array documentLink(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Array documentSymbol(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Array foldingRange(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Variant hover(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Variant nativeSymbol(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Variant prepareRename(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Array references(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Dictionary rename(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Dictionary resolve(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

void show_native_symbol_in_editor(symbol_id: String) 

Deprecated: Use ScriptEditor.goto_help() instead.

---

Variant signatureHelp(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

void willSaveWaitUntil(params: Variant) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.
# GDScriptWorkspace

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Workspace related language server functionality.

## Description

Provides language server functionality related to the workspace.

## Methods

void | apply_new_signal(obj: Object, function: String, args: PackedStringArray)
void | didDeleteFiles(params: Dictionary)
Dictionary | generate_script_api(path: String)
String | get_file_path(uri: String)
String | get_file_uri(path: String) const
Error | parse_local_script(path: String)
Error | parse_script(path: String, content: String)
void | publish_diagnostics(path: String)

---

## Method Descriptions

void apply_new_signal(obj: Object, function: String, args: PackedStringArray) 

Deprecated: Might result in unwanted side effects for connected clients.

---

void didDeleteFiles(params: Dictionary) 

Deprecated: Accessing LSP endpoints directly might lead to unwanted side effects. Connect to the server via TCP, like a regular language server client.

---

Dictionary generate_script_api(path: String) 

Returns the interface of the script in a machine-readable format.

---

String get_file_path(uri: String) 

Converts a URI to a file path.

---

String get_file_uri(path: String) const 

Converts a file path to a URI.

---

Error parse_local_script(path: String) 

Deprecated: Might result in unwanted side effects for connected clients.

---

Error parse_script(path: String, content: String) 

Deprecated: Might result in unwanted side effects for connected clients.

---

void publish_diagnostics(path: String) 

Deprecated: Might result in unwanted side effects for connected clients.
# Geometry2D

Inherits: Object

Provides methods for some common 2D geometric operations.

## Description

Provides a set of helper functions to create geometric shapes, compute intersections between shapes, and process various other geometric operations in 2D.

## Methods

Array[Vector2i] | bresenham_line(from: Vector2i, to: Vector2i)
Array[PackedVector2Array] | clip_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array)
Array[PackedVector2Array] | clip_polyline_with_polygon(polyline: PackedVector2Array, polygon: PackedVector2Array)
PackedVector2Array | convex_hull(points: PackedVector2Array)
Array[PackedVector2Array] | decompose_polygon_in_convex(polygon: PackedVector2Array)
Array[PackedVector2Array] | exclude_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array)
Vector2 | get_closest_point_to_segment(point: Vector2, s1: Vector2, s2: Vector2)
Vector2 | get_closest_point_to_segment_uncapped(point: Vector2, s1: Vector2, s2: Vector2)
PackedVector2Array | get_closest_points_between_segments(p1: Vector2, q1: Vector2, p2: Vector2, q2: Vector2)
Array[PackedVector2Array] | intersect_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array)
Array[PackedVector2Array] | intersect_polyline_with_polygon(polyline: PackedVector2Array, polygon: PackedVector2Array)
bool | is_point_in_circle(point: Vector2, circle_position: Vector2, circle_radius: float)
bool | is_point_in_polygon(point: Vector2, polygon: PackedVector2Array)
bool | is_polygon_clockwise(polygon: PackedVector2Array)
Variant | line_intersects_line(from_a: Vector2, dir_a: Vector2, from_b: Vector2, dir_b: Vector2)
Dictionary | make_atlas(sizes: PackedVector2Array)
Array[PackedVector2Array] | merge_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array)
Array[PackedVector2Array] | offset_polygon(polygon: PackedVector2Array, delta: float, join_type: PolyJoinType = 0)
Array[PackedVector2Array] | offset_polyline(polyline: PackedVector2Array, delta: float, join_type: PolyJoinType = 0, end_type: PolyEndType = 3)
bool | point_is_inside_triangle(point: Vector2, a: Vector2, b: Vector2, c: Vector2) const
float | segment_intersects_circle(segment_from: Vector2, segment_to: Vector2, circle_position: Vector2, circle_radius: float)
Variant | segment_intersects_segment(from_a: Vector2, to_a: Vector2, from_b: Vector2, to_b: Vector2)
PackedInt32Array | triangulate_delaunay(points: PackedVector2Array)
PackedInt32Array | triangulate_polygon(polygon: PackedVector2Array)

---

## Enumerations

enum PolyBooleanOperation
PolyBooleanOperation OPERATION_UNION = 0

Create regions where either subject or clip polygons (or both) are filled.

PolyBooleanOperation OPERATION_DIFFERENCE = 1

Create regions where subject polygons are filled except where clip polygons are filled.

PolyBooleanOperation OPERATION_INTERSECTION = 2

Create regions where both subject and clip polygons are filled.

PolyBooleanOperation OPERATION_XOR = 3

Create regions where either subject or clip polygons are filled but not where both are filled.

---

enum PolyJoinType
PolyJoinType JOIN_SQUARE = 0

Squaring is applied uniformally at all convex edge joins at 1 * delta.

PolyJoinType JOIN_ROUND = 1

While flattened paths can never perfectly trace an arc, they are approximated by a series of arc chords.

PolyJoinType JOIN_MITER = 2

There's a necessary limit to mitered joins since offsetting edges that join at very acute angles will produce excessively long and narrow "spikes". For any given edge join, when miter offsetting would exceed that maximum distance, "square" joining is applied.

---

enum PolyEndType
PolyEndType END_POLYGON = 0

Endpoints are joined using the PolyJoinType value and the path filled as a polygon.

PolyEndType END_JOINED = 1

Endpoints are joined using the PolyJoinType value and the path filled as a polyline.

PolyEndType END_BUTT = 2

Endpoints are squared off with no extension.

PolyEndType END_SQUARE = 3

Endpoints are squared off and extended by delta units.

PolyEndType END_ROUND = 4

Endpoints are rounded off and extended by delta units.

---

## Method Descriptions

Array[Vector2i] bresenham_line(from: Vector2i, to: Vector2i) 

Returns the Bresenham line [https://en.wikipedia.org/wiki/Bresenham%27s_line_algorithm] between the from and to points. A Bresenham line is a series of pixels that draws a line and is always 1-pixel thick on every row and column of the drawing (never more, never less).

Example code to draw a line between two Marker2D nodes using a series of CanvasItem.draw_rect() calls:

```gdscript
func _draw():
    for pixel in Geometry2D.bresenham_line($MarkerA.position, $MarkerB.position):
        draw_rect(Rect2(pixel, Vector2.ONE), Color.WHITE)
```

---

Array[PackedVector2Array] clip_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array) 

Clips polygon_a against polygon_b and returns an array of clipped polygons. This performs OPERATION_DIFFERENCE between polygons. Returns an empty array if polygon_b completely overlaps polygon_a.

If polygon_b is enclosed by polygon_a, returns an outer polygon (boundary) and inner polygon (hole) which could be distinguished by calling is_polygon_clockwise().

---

Array[PackedVector2Array] clip_polyline_with_polygon(polyline: PackedVector2Array, polygon: PackedVector2Array) 

Clips polyline against polygon and returns an array of clipped polylines. This performs OPERATION_DIFFERENCE between the polyline and the polygon. This operation can be thought of as cutting a line with a closed shape.

---

PackedVector2Array convex_hull(points: PackedVector2Array) 

Given an array of Vector2s, returns the convex hull as a list of points in counterclockwise order. The last point is the same as the first one.

---

Array[PackedVector2Array] decompose_polygon_in_convex(polygon: PackedVector2Array) 

Decomposes the polygon into multiple convex hulls and returns an array of PackedVector2Array.

---

Array[PackedVector2Array] exclude_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array) 

Mutually excludes common area defined by intersection of polygon_a and polygon_b (see intersect_polygons()) and returns an array of excluded polygons. This performs OPERATION_XOR between polygons. In other words, returns all but common area between polygons.

The operation may result in an outer polygon (boundary) and inner polygon (hole) produced which could be distinguished by calling is_polygon_clockwise().

---

Vector2 get_closest_point_to_segment(point: Vector2, s1: Vector2, s2: Vector2) 

Returns the 2D point on the 2D segment (s1, s2) that is closest to point. The returned point will always be inside the specified segment.

---

Vector2 get_closest_point_to_segment_uncapped(point: Vector2, s1: Vector2, s2: Vector2) 

Returns the 2D point on the 2D line defined by (s1, s2) that is closest to point. The returned point can be inside the segment (s1, s2) or outside of it, i.e. somewhere on the line extending from the segment.

---

PackedVector2Array get_closest_points_between_segments(p1: Vector2, q1: Vector2, p2: Vector2, q2: Vector2) 

Given the two 2D segments (p1, q1) and (p2, q2), finds those two points on the two segments that are closest to each other. Returns a PackedVector2Array that contains this point on (p1, q1) as well the accompanying point on (p2, q2).

---

Array[PackedVector2Array] intersect_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array) 

Intersects polygon_a with polygon_b and returns an array of intersected polygons. This performs OPERATION_INTERSECTION between polygons. In other words, returns common area shared by polygons. Returns an empty array if no intersection occurs.

The operation may result in an outer polygon (boundary) and inner polygon (hole) produced which could be distinguished by calling is_polygon_clockwise().

---

Array[PackedVector2Array] intersect_polyline_with_polygon(polyline: PackedVector2Array, polygon: PackedVector2Array) 

Intersects polyline with polygon and returns an array of intersected polylines. This performs OPERATION_INTERSECTION between the polyline and the polygon. This operation can be thought of as chopping a line with a closed shape.

---

bool is_point_in_circle(point: Vector2, circle_position: Vector2, circle_radius: float) 

Returns true if point is inside the circle or if it's located exactly on the circle's boundary, otherwise returns false.

---

bool is_point_in_polygon(point: Vector2, polygon: PackedVector2Array) 

Returns true if point is inside polygon or if it's located exactly on polygon's boundary, otherwise returns false.

---

bool is_polygon_clockwise(polygon: PackedVector2Array) 

Returns true if polygon's vertices are ordered in clockwise order, otherwise returns false.

Note: Assumes a Cartesian coordinate system where +x is right and +y is up. If using screen coordinates (+y is down), the result will need to be flipped (i.e. a true result will indicate counter-clockwise).

---

Variant line_intersects_line(from_a: Vector2, dir_a: Vector2, from_b: Vector2, dir_b: Vector2) 

Returns the point of intersection between the two lines (from_a, dir_a) and (from_b, dir_b). Returns a Vector2, or null if the lines are parallel.

from and dir are not endpoints of a line segment or ray but the slope (dir) and a known point (from) on that line. To get the intersection between two line segments, use segment_intersects_segment().

```
var from_a = Vector2.ZERO
var dir_a = Vector2.RIGHT
var from_b = Vector2.DOWN
# Returns Vector2(1, 0)
Geometry2D.line_intersects_line(from_a, dir_a, from_b, Vector2(1, -1))
# Returns Vector2(-1, 0)
Geometry2D.line_intersects_line(from_a, dir_a, from_b, Vector2(-1, -1))
# Returns null
Geometry2D.line_intersects_line(from_a, dir_a, from_b, Vector2.RIGHT)
```

```
var fromA = Vector2.Zero;
var dirA = Vector2.Right;
var fromB = Vector2.Down;
// Returns new Vector2(1, 0)
Geometry2D.LineIntersectsLine(fromA, dirA, fromB, new Vector2(1, -1));
// Returns new Vector2(-1, 0)
Geometry2D.LineIntersectsLine(fromA, dirA, fromB, new Vector2(-1, -1));
// Returns null
Geometry2D.LineIntersectsLine(fromA, dirA, fromB, Vector2.Right);
```

---

Dictionary make_atlas(sizes: PackedVector2Array) 

Given an array of Vector2s representing tiles, builds an atlas. The returned dictionary has two keys: points is a PackedVector2Array that specifies the positions of each tile, size contains the overall size of the whole atlas as Vector2i.

---

Array[PackedVector2Array] merge_polygons(polygon_a: PackedVector2Array, polygon_b: PackedVector2Array) 

Merges (combines) polygon_a and polygon_b and returns an array of merged polygons. This performs OPERATION_UNION between polygons.

The operation may result in an outer polygon (boundary) and multiple inner polygons (holes) produced which could be distinguished by calling is_polygon_clockwise().

---

Array[PackedVector2Array] offset_polygon(polygon: PackedVector2Array, delta: float, join_type: PolyJoinType = 0) 

Inflates or deflates polygon by delta units (pixels). If delta is positive, makes the polygon grow outward. If delta is negative, shrinks the polygon inward. Returns an array of polygons because inflating/deflating may result in multiple discrete polygons. Returns an empty array if delta is negative and the absolute value of it approximately exceeds the minimum bounding rectangle dimensions of the polygon.

Each polygon's vertices will be rounded as determined by join_type.

The operation may result in an outer polygon (boundary) and inner polygon (hole) produced which could be distinguished by calling is_polygon_clockwise().

Note: To translate the polygon's vertices specifically, multiply them to a Transform2D:

```
var polygon = PackedVector2Array([Vector2(0, 0), Vector2(100, 0), Vector2(100, 100), Vector2(0, 100)])
var offset = Vector2(50, 50)
polygon = Transform2D(0, offset) * polygon
print(polygon) # Prints [(50.0, 50.0), (150.0, 50.0), (150.0, 150.0), (50.0, 150.0)]
```

```
Vector2[] polygon = [new Vector2(0, 0), new Vector2(100, 0), new Vector2(100, 100), new Vector2(0, 100)];
var offset = new Vector2(50, 50);
polygon = new Transform2D(0, offset) * polygon;
GD.Print((Variant)polygon); // Prints [(50, 50), (150, 50), (150, 150), (50, 150)]
```

---

Array[PackedVector2Array] offset_polyline(polyline: PackedVector2Array, delta: float, join_type: PolyJoinType = 0, end_type: PolyEndType = 3) 

Inflates or deflates polyline by delta units (pixels), producing polygons. If delta is positive, makes the polyline grow outward. Returns an array of polygons because inflating/deflating may result in multiple discrete polygons. If delta is negative, returns an empty array.

Each polygon's vertices will be rounded as determined by join_type.

Each polygon's endpoints will be rounded as determined by end_type.

The operation may result in an outer polygon (boundary) and inner polygon (hole) produced which could be distinguished by calling is_polygon_clockwise().

---

bool point_is_inside_triangle(point: Vector2, a: Vector2, b: Vector2, c: Vector2) const 

Returns if point is inside the triangle specified by a, b and c.

---

float segment_intersects_circle(segment_from: Vector2, segment_to: Vector2, circle_position: Vector2, circle_radius: float) 

Given the 2D segment (segment_from, segment_to), returns the position on the segment (as a number between 0 and 1) at which the segment hits the circle that is located at position circle_position and has radius circle_radius. If the segment does not intersect the circle, -1 is returned (this is also the case if the line extending the segment would intersect the circle, but the segment does not).

---

Variant segment_intersects_segment(from_a: Vector2, to_a: Vector2, from_b: Vector2, to_b: Vector2) 

Checks if two line segments intersect, with line a between from_a and to_a and line b between from_b and to_b. If the line segments intersect, the point of intersection is returned as a Vector2. If no intersection takes place, null is returned.

---

PackedInt32Array triangulate_delaunay(points: PackedVector2Array) 

Triangulates the area specified by discrete set of points such that no point is inside the circumcircle of any resulting triangle. Returns a PackedInt32Array where each triangle consists of three consecutive point indices into points (i.e. the returned array will have n * 3 elements, with n being the number of found triangles). If the triangulation did not succeed, an empty PackedInt32Array is returned.

---

PackedInt32Array triangulate_polygon(polygon: PackedVector2Array) 

Triangulates the polygon specified by the points in polygon. Returns a PackedInt32Array where each triangle consists of three consecutive point indices into polygon (i.e. the returned array will have n * 3 elements, with n being the number of found triangles). Output triangles will always be counter clockwise, and the contour will be flipped if it's clockwise. If the triangulation did not succeed, an empty PackedInt32Array is returned.
# Geometry3D

Inherits: Object

Provides methods for some common 3D geometric operations.

## Description

Provides a set of helper functions to create geometric shapes, compute intersections between shapes, and process various other geometric operations in 3D.

## Methods

Array[Plane] | build_box_planes(extents: Vector3)
Array[Plane] | build_capsule_planes(radius: float, height: float, sides: int, lats: int, axis: Axis = 2)
Array[Plane] | build_cylinder_planes(radius: float, height: float, sides: int, axis: Axis = 2)
PackedVector3Array | clip_polygon(points: PackedVector3Array, plane: Plane)
PackedVector3Array | compute_convex_mesh_points(planes: Array[Plane])
Vector3 | get_closest_point_to_segment(point: Vector3, s1: Vector3, s2: Vector3)
Vector3 | get_closest_point_to_segment_uncapped(point: Vector3, s1: Vector3, s2: Vector3)
PackedVector3Array | get_closest_points_between_segments(p1: Vector3, p2: Vector3, q1: Vector3, q2: Vector3)
Vector3 | get_triangle_barycentric_coords(point: Vector3, a: Vector3, b: Vector3, c: Vector3)
Variant | ray_intersects_triangle(from: Vector3, dir: Vector3, a: Vector3, b: Vector3, c: Vector3)
PackedVector3Array | segment_intersects_convex(from: Vector3, to: Vector3, planes: Array[Plane])
PackedVector3Array | segment_intersects_cylinder(from: Vector3, to: Vector3, height: float, radius: float)
PackedVector3Array | segment_intersects_sphere(from: Vector3, to: Vector3, sphere_position: Vector3, sphere_radius: float)
Variant | segment_intersects_triangle(from: Vector3, to: Vector3, a: Vector3, b: Vector3, c: Vector3)
PackedInt32Array | tetrahedralize_delaunay(points: PackedVector3Array)

---

## Method Descriptions

Array[Plane] build_box_planes(extents: Vector3) 

Returns an array with 6 Planes that describe the sides of a box centered at the origin. The box size is defined by extents, which represents one (positive) corner of the box (i.e. half its actual size).

---

Array[Plane] build_capsule_planes(radius: float, height: float, sides: int, lats: int, axis: Axis = 2) 

Returns an array of Planes closely bounding a faceted capsule centered at the origin with radius radius and height height. The parameter sides defines how many planes will be generated for the side part of the capsule, whereas lats gives the number of latitudinal steps at the bottom and top of the capsule. The parameter axis describes the axis along which the capsule is oriented (0 for X, 1 for Y, 2 for Z).

---

Array[Plane] build_cylinder_planes(radius: float, height: float, sides: int, axis: Axis = 2) 

Returns an array of Planes closely bounding a faceted cylinder centered at the origin with radius radius and height height. The parameter sides defines how many planes will be generated for the round part of the cylinder. The parameter axis describes the axis along which the cylinder is oriented (0 for X, 1 for Y, 2 for Z).

---

PackedVector3Array clip_polygon(points: PackedVector3Array, plane: Plane) 

Clips the polygon defined by the points in points against the plane and returns the points of the clipped polygon.

---

PackedVector3Array compute_convex_mesh_points(planes: Array[Plane]) 

Calculates and returns all the vertex points of a convex shape defined by an array of planes.

---

Vector3 get_closest_point_to_segment(point: Vector3, s1: Vector3, s2: Vector3) 

Returns the 3D point on the 3D segment (s1, s2) that is closest to point. The returned point will always be inside the specified segment.

---

Vector3 get_closest_point_to_segment_uncapped(point: Vector3, s1: Vector3, s2: Vector3) 

Returns the 3D point on the 3D line defined by (s1, s2) that is closest to point. The returned point can be inside the segment (s1, s2) or outside of it, i.e. somewhere on the line extending from the segment.

---

PackedVector3Array get_closest_points_between_segments(p1: Vector3, p2: Vector3, q1: Vector3, q2: Vector3) 

Given the two 3D segments (p1, p2) and (q1, q2), finds those two points on the two segments that are closest to each other. Returns a PackedVector3Array that contains this point on (p1, p2) as well the accompanying point on (q1, q2).

---

Vector3 get_triangle_barycentric_coords(point: Vector3, a: Vector3, b: Vector3, c: Vector3) 

Returns a Vector3 containing weights based on how close a 3D position (point) is to a triangle's different vertices (a, b and c). This is useful for interpolating between the data of different vertices in a triangle. One example use case is using this to smoothly rotate over a mesh instead of relying solely on face normals.

Here is a more detailed explanation of barycentric coordinates. [https://en.wikipedia.org/wiki/Barycentric_coordinate_system]

---

Variant ray_intersects_triangle(from: Vector3, dir: Vector3, a: Vector3, b: Vector3, c: Vector3) 

Tests if the 3D ray starting at from with the direction of dir intersects the triangle specified by a, b and c. If yes, returns the point of intersection as Vector3. If no intersection takes place, returns null.

---

PackedVector3Array segment_intersects_convex(from: Vector3, to: Vector3, planes: Array[Plane]) 

Given a convex hull defined though the Planes in the array planes, tests if the segment (from, to) intersects with that hull. If an intersection is found, returns a PackedVector3Array containing the point the intersection and the hull's normal. Otherwise, returns an empty array.

---

PackedVector3Array segment_intersects_cylinder(from: Vector3, to: Vector3, height: float, radius: float) 

Checks if the segment (from, to) intersects the cylinder with height height that is centered at the origin and has radius radius. If no, returns an empty PackedVector3Array. If an intersection takes place, the returned array contains the point of intersection and the cylinder's normal at the point of intersection.

---

PackedVector3Array segment_intersects_sphere(from: Vector3, to: Vector3, sphere_position: Vector3, sphere_radius: float) 

Checks if the segment (from, to) intersects the sphere that is located at sphere_position and has radius sphere_radius. If no, returns an empty PackedVector3Array. If yes, returns a PackedVector3Array containing the point of intersection and the sphere's normal at the point of intersection.

---

Variant segment_intersects_triangle(from: Vector3, to: Vector3, a: Vector3, b: Vector3, c: Vector3) 

Tests if the segment (from, to) intersects the triangle a, b, c. If yes, returns the point of intersection as Vector3. If no intersection takes place, returns null.

---

PackedInt32Array tetrahedralize_delaunay(points: PackedVector3Array) 

Tetrahedralizes the volume specified by a discrete set of points in 3D space, ensuring that no point lies within the circumsphere of any resulting tetrahedron. The method returns a PackedInt32Array where each tetrahedron consists of four consecutive point indices into the points array (resulting in an array with n * 4 elements, where n is the number of tetrahedra found). If the tetrahedralization is unsuccessful, an empty PackedInt32Array is returned.
# GLTFObjectModelProperty

Inherits: RefCounted < Object

Describes how to access a property as defined in the glTF object model.

## Description

GLTFObjectModelProperty defines a mapping between a property in the glTF object model and a NodePath in the Godot scene tree. This can be used to animate properties in a glTF file using the KHR_animation_pointer extension, or to access them through an engine-agnostic script such as a behavior graph as defined by the KHR_interactivity extension.

The glTF property is identified by JSON pointer(s) stored in json_pointers, while the Godot property it maps to is defined by node_paths. In most cases json_pointers and node_paths will each only have one item, but in some cases a single glTF JSON pointer will map to multiple Godot properties, or a single Godot property will be mapped to multiple glTF JSON pointers, or it might be a many-to-many relationship.

Expression objects can be used to define conversions between the data, such as when glTF defines an angle in radians and Godot uses degrees. The object_model_type property defines the type of data stored in the glTF file as defined by the object model, see GLTFObjectModelType for possible values.

## Tutorials

- GLTF Object Model [https://github.com/KhronosGroup/glTF/blob/main/specification/2.0/ObjectModel.adoc]
- KHR_animation_pointer GLTF extension [https://github.com/KhronosGroup/glTF/tree/main/extensions/2.0/Khronos/KHR_animation_pointer]

## Properties

Expression | gltf_to_godot_expression |
Expression | godot_to_gltf_expression |
Array[PackedStringArray] | json_pointers | []
Array[NodePath] | node_paths | []
GLTFObjectModelType | object_model_type | 0
Variant.Type | variant_type | 0

## Methods

void | append_node_path(node_path: NodePath)
void | append_path_to_property(node_path: NodePath, prop_name: StringName)
GLTFAccessorType | get_accessor_type() const
bool | has_json_pointers() const
bool | has_node_paths() const
void | set_types(variant_type: Variant.Type, obj_model_type: GLTFObjectModelType)

---

## Enumerations

enum GLTFObjectModelType
GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_UNKNOWN = 0

Unknown or not set object model type. If the object model type is set to this value, the real type still needs to be determined.

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_BOOL = 1

Object model type "bool". Represented in the glTF JSON as a boolean, and encoded in a GLTFAccessor as "SCALAR". When encoded in an accessor, a value of 0 is false, and any other value is true.

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT = 2

Object model type "float". Represented in the glTF JSON as a number, and encoded in a GLTFAccessor as "SCALAR".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT_ARRAY = 3

Object model type "float[]". Represented in the glTF JSON as an array of numbers, and encoded in a GLTFAccessor as "SCALAR".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT2 = 4

Object model type "float2". Represented in the glTF JSON as an array of two numbers, and encoded in a GLTFAccessor as "VEC2".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT3 = 5

Object model type "float3". Represented in the glTF JSON as an array of three numbers, and encoded in a GLTFAccessor as "VEC3".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT4 = 6

Object model type "float4". Represented in the glTF JSON as an array of four numbers, and encoded in a GLTFAccessor as "VEC4".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT2X2 = 7

Object model type "float2x2". Represented in the glTF JSON as an array of four numbers, and encoded in a GLTFAccessor as "MAT2".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT3X3 = 8

Object model type "float3x3". Represented in the glTF JSON as an array of nine numbers, and encoded in a GLTFAccessor as "MAT3".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_FLOAT4X4 = 9

Object model type "float4x4". Represented in the glTF JSON as an array of sixteen numbers, and encoded in a GLTFAccessor as "MAT4".

GLTFObjectModelType GLTF_OBJECT_MODEL_TYPE_INT = 10

Object model type "int". Represented in the glTF JSON as a number, and encoded in a GLTFAccessor as "SCALAR". The range of values is limited to signed integers. For KHR_interactivity, only 32-bit integers are supported.

---

## Property Descriptions

Expression gltf_to_godot_expression 

- void set_gltf_to_godot_expression(value: Expression)
- Expression get_gltf_to_godot_expression()

If set, this Expression will be used to convert the property value from the glTF object model to the value expected by the Godot property. This is useful when the glTF object model uses a different unit system, or when the data needs to be transformed in some way. If null, the value will be copied as-is.

---

Expression godot_to_gltf_expression 

- void set_godot_to_gltf_expression(value: Expression)
- Expression get_godot_to_gltf_expression()

If set, this Expression will be used to convert the property value from the Godot property to the value expected by the glTF object model. This is useful when the glTF object model uses a different unit system, or when the data needs to be transformed in some way. If null, the value will be copied as-is.

---

Array[PackedStringArray] json_pointers = [] 

- void set_json_pointers(value: Array[PackedStringArray])
- Array[PackedStringArray] get_json_pointers()

The glTF object model JSON pointers used to identify the property in the glTF object model. In most cases, there will be only one item in this array, but specific cases may require multiple pointers. The items are themselves arrays which represent the JSON pointer split into its components.

---

Array[NodePath] node_paths = [] 

- void set_node_paths(value: Array[NodePath])
- Array[NodePath] get_node_paths()

An array of NodePaths that point to a property, or multiple properties, in the Godot scene tree. On import, this will either be set by GLTFDocument, or by a GLTFDocumentExtension class. For simple cases, use append_path_to_property() to add properties to this array.

In most cases node_paths will only have one item, but in some cases a single glTF JSON pointer will map to multiple Godot properties. For example, a GLTFCamera or GLTFLight used on multiple glTF nodes will be represented by multiple Godot nodes.

---

GLTFObjectModelType object_model_type = 0 

- void set_object_model_type(value: GLTFObjectModelType)
- GLTFObjectModelType get_object_model_type()

The type of data stored in the glTF file as defined by the object model. This is a superset of the available accessor types, and determines the accessor type.

---

Variant.Type variant_type = 0 

- void set_variant_type(value: Variant.Type)
- Variant.Type get_variant_type()

The type of data stored in the Godot property. This is the type of the property that the node_paths point to.

---

## Method Descriptions

void append_node_path(node_path: NodePath) 

Appends a NodePath to node_paths. This can be used by GLTFDocumentExtension classes to define how a glTF object model property maps to a Godot property, or multiple Godot properties. Prefer using append_path_to_property() for simple cases. Be sure to also call set_types() once (the order does not matter).

---

void append_path_to_property(node_path: NodePath, prop_name: StringName) 

High-level wrapper over append_node_path() that handles the most common cases. It constructs a new NodePath using node_path as a base and appends prop_name to the subpath. Be sure to also call set_types() once (the order does not matter).

---

GLTFAccessorType get_accessor_type() const 

The GLTF accessor type associated with this property's object_model_type. See GLTFAccessor.accessor_type for possible values, and see GLTFObjectModelType for how the object model type maps to accessor types.

---

bool has_json_pointers() const 

Returns true if json_pointers is not empty. This is used during export to determine if a GLTFObjectModelProperty can handle converting a Godot property to a glTF object model property.

---

bool has_node_paths() const 

Returns true if node_paths is not empty. This is used during import to determine if a GLTFObjectModelProperty can handle converting a glTF object model property to a Godot property.

---

void set_types(variant_type: Variant.Type, obj_model_type: GLTFObjectModelType) 

Sets the variant_type and object_model_type properties. This is a convenience method to set both properties at once, since they are almost always known at the same time. This method should be called once. Calling it again with the same values will have no effect.
