# InputEventMagnifyGesture

Inherits: InputEventGesture < InputEventWithModifiers < InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Represents a magnifying touch gesture.

## Description

Stores the factor of a magnifying touch gesture. This is usually performed when the user pinches the touch screen and used for zooming in/out.

Note: On Android, this requires the ProjectSettings.input_devices/pointing/android/enable_pan_and_scale_gestures project setting to be enabled.

## Tutorials

- Using InputEvent

## Properties

float | factor | 1.0

---

## Property Descriptions

float factor = 1.0 

- void set_factor(value: float)
- float get_factor()

The amount (or delta) of the event. This value is closer to 1.0 the slower the gesture is performed.
# InputEventMIDI

Inherits: InputEvent < Resource < RefCounted < Object

Represents a MIDI message from a MIDI device, such as a musical keyboard.

## Description

InputEventMIDI stores information about messages from MIDI [https://en.wikipedia.org/wiki/MIDI] (Musical Instrument Digital Interface) devices. These may include musical keyboards, synthesizers, and drum machines.

MIDI messages can be received over a 5-pin MIDI connector or over USB. If your device supports both be sure to check the settings in the device to see which output it is using.

By default, Godot does not detect MIDI devices. You need to call OS.open_midi_inputs(), first. You can check which devices are detected with OS.get_connected_midi_inputs(), and close the connection with OS.close_midi_inputs().

```
func _ready():
    OS.open_midi_inputs()
    print(OS.get_connected_midi_inputs())
func _input(input_event):
    if input_event is InputEventMIDI:
        _print_midi_info(input_event)
func _print_midi_info(midi_event):
    print(midi_event)
    print("Channel ", midi_event.channel)
    print("Message ", midi_event.message)
    print("Pitch ", midi_event.pitch)
    print("Velocity ", midi_event.velocity)
    print("Instrument ", midi_event.instrument)
    print("Pressure ", midi_event.pressure)
    print("Controller number: ", midi_event.controller_number)
    print("Controller value: ", midi_event.controller_value)
```

```
public override void _Ready()
{
    OS.OpenMidiInputs();
    GD.Print(OS.GetConnectedMidiInputs());
}
public override void _Input(InputEvent inputEvent)
{
    if (inputEvent is InputEventMidi midiEvent)
    {
        PrintMIDIInfo(midiEvent);
    }
}
private void PrintMIDIInfo(InputEventMidi midiEvent)
{
    GD.Print(midiEvent);
    GD.Print($"Channel {midiEvent.Channel}");
    GD.Print($"Message {midiEvent.Message}");
    GD.Print($"Pitch {midiEvent.Pitch}");
    GD.Print($"Velocity {midiEvent.Velocity}");
    GD.Print($"Instrument {midiEvent.Instrument}");
    GD.Print($"Pressure {midiEvent.Pressure}");
    GD.Print($"Controller number: {midiEvent.ControllerNumber}");
    GD.Print($"Controller value: {midiEvent.ControllerValue}");
}
```

Note: Godot does not support MIDI output, so there is no way to emit MIDI messages from Godot. Only MIDI input is supported.

Note: On the Web platform, using MIDI input requires a browser permission to be granted first. This permission request is performed when calling OS.open_midi_inputs(). MIDI input will not work until the user accepts the permission request.

## Tutorials

- MIDI Message Status Byte List [https://www.midi.org/specifications-old/item/table-2-expanded-messages-list-status-bytes]
- Wikipedia General MIDI Instrument List [https://en.wikipedia.org/wiki/General_MIDI#Program_change_events]
- Wikipedia Piano Key Frequencies List [https://en.wikipedia.org/wiki/Piano_key_frequencies#List]

## Properties

int | channel | 0
int | controller_number | 0
int | controller_value | 0
int | instrument | 0
MIDIMessage | message | 0
int | pitch | 0
int | pressure | 0
int | velocity | 0

---

## Property Descriptions

int channel = 0 

- void set_channel(value: int)
- int get_channel()

The MIDI channel of this message, ranging from 0 to 15. MIDI channel 9 is reserved for percussion instruments.

---

int controller_number = 0 

- void set_controller_number(value: int)
- int get_controller_number()

The unique number of the controller, if message is @GlobalScope.MIDI_MESSAGE_CONTROL_CHANGE, otherwise this is 0. This value can be used to identify sliders for volume, balance, and panning, as well as switches and pedals on the MIDI device. See the General MIDI specification [https://en.wikipedia.org/wiki/General_MIDI#Controller_events] for a small list.

---

int controller_value = 0 

- void set_controller_value(value: int)
- int get_controller_value()

The value applied to the controller. If message is @GlobalScope.MIDI_MESSAGE_CONTROL_CHANGE, this value ranges from 0 to 127, otherwise it is 0. See also controller_value.

---

int instrument = 0 

- void set_instrument(value: int)
- int get_instrument()

The instrument (also called program or preset) used on this MIDI message. This value ranges from 0 to 127.

To see what each value means, refer to the General MIDI's instrument list [https://en.wikipedia.org/wiki/General_MIDI#Program_change_events]. Keep in mind that the list is off by 1 because it does not begin from 0. A value of 0 corresponds to the acoustic grand piano.

---

MIDIMessage message = 0 

- void set_message(value: MIDIMessage)
- MIDIMessage get_message()

Represents the type of MIDI message (see the MIDIMessage enum).

For more information, see the MIDI message status byte list chart [https://www.midi.org/specifications-old/item/table-2-expanded-messages-list-status-bytes].

---

int pitch = 0 

- void set_pitch(value: int)
- int get_pitch()

The pitch index number of this MIDI message. This value ranges from 0 to 127.

On a piano, the middle C is 60, followed by a C-sharp (61), then a D (62), and so on. Each octave is split in offsets of 12. See the "MIDI note number" column of the piano key frequency chart [https://en.wikipedia.org/wiki/Piano_key_frequencies] a full list.

---

int pressure = 0 

- void set_pressure(value: int)
- int get_pressure()

The strength of the key being pressed. This value ranges from 0 to 127.

Note: For many devices, this value is always 0. Other devices such as musical keyboards may simulate pressure by changing the velocity, instead.

---

int velocity = 0 

- void set_velocity(value: int)
- int get_velocity()

The velocity of the MIDI message. This value ranges from 0 to 127. For a musical keyboard, this corresponds to how quickly the key was pressed, and is rarely above 110 in practice.

Note: Some MIDI devices may send a @GlobalScope.MIDI_MESSAGE_NOTE_ON message with 0 velocity and expect it to be treated the same as a @GlobalScope.MIDI_MESSAGE_NOTE_OFF message. If necessary, this can be handled with a few lines of code:

```gdscript
func _input(event):
    if event is InputEventMIDI:
        if event.message == MIDI_MESSAGE_NOTE_ON and event.velocity > 0:
            print("Note pressed!")
```
# InputEventMouse

Inherits: InputEventWithModifiers < InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Inherited By: InputEventMouseButton, InputEventMouseMotion

Base input event type for mouse events.

## Description

Stores general information about mouse events.

## Tutorials

- Using InputEvent

## Properties

BitField[MouseButtonMask] | button_mask | 0
int | device | 32 (overrides InputEvent)
Vector2 | global_position | Vector2(0, 0)
Vector2 | position | Vector2(0, 0)

---

## Property Descriptions

BitField[MouseButtonMask] button_mask = 0 

- void set_button_mask(value: BitField[MouseButtonMask])
- BitField[MouseButtonMask] get_button_mask()

The mouse button mask identifier, one of or a bitwise combination of the MouseButton button masks.

---

Vector2 global_position = Vector2(0, 0) 

- void set_global_position(value: Vector2)
- Vector2 get_global_position()

When received in Node._input() or Node._unhandled_input(), returns the mouse's position in the root Viewport using the coordinate system of the root Viewport.

When received in Control._gui_input(), returns the mouse's position in the CanvasLayer that the Control is in using the coordinate system of the CanvasLayer.

---

Vector2 position = Vector2(0, 0) 

- void set_position(value: Vector2)
- Vector2 get_position()

When received in Node._input() or Node._unhandled_input(), returns the mouse's position in the Viewport this Node is in using the coordinate system of this Viewport.

When received in Control._gui_input(), returns the mouse's position in the Control using the local coordinate system of the Control.
# InputEventMouseButton

Inherits: InputEventMouse < InputEventWithModifiers < InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Represents a mouse button being pressed or released.

## Description

Stores information about mouse click events. See Node._input().

Note: On Wear OS devices, rotary input is mapped to @GlobalScope.MOUSE_BUTTON_WHEEL_UP and @GlobalScope.MOUSE_BUTTON_WHEEL_DOWN. This can be changed to @GlobalScope.MOUSE_BUTTON_WHEEL_LEFT and @GlobalScope.MOUSE_BUTTON_WHEEL_RIGHT with the ProjectSettings.input_devices/pointing/android/rotary_input_scroll_axis setting.

## Tutorials

- Using InputEvent
- Mouse and input coordinates

## Properties

MouseButton | button_index | 0
bool | canceled | false
bool | double_click | false
float | factor | 1.0
bool | pressed | false

---

## Property Descriptions

MouseButton button_index = 0 

- void set_button_index(value: MouseButton)
- MouseButton get_button_index()

The mouse button identifier, one of the MouseButton button or button wheel constants.

---

bool canceled = false 

- void set_canceled(value: bool)
- bool is_canceled()

If true, the mouse button event has been canceled.

---

bool double_click = false 

- void set_double_click(value: bool)
- bool is_double_click()

If true, the mouse button's state is a double-click.

---

float factor = 1.0 

- void set_factor(value: float)
- float get_factor()

The amount (or delta) of the event. When used for high-precision scroll events, this indicates the scroll amount (vertical or horizontal). This is only supported on some platforms; the reported sensitivity varies depending on the platform. May be 0 if not supported.

---

bool pressed = false 

- void set_pressed(value: bool)
- bool is_pressed()

If true, the mouse button's state is pressed. If false, the mouse button's state is released.
# InputEventMouseMotion

Inherits: InputEventMouse < InputEventWithModifiers < InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Represents a mouse or a pen movement.

## Description

Stores information about a mouse or a pen motion. This includes relative position, absolute position, and velocity. See Node._input().

Note: By default, this event is only emitted once per frame rendered at most. If you need more precise input reporting, set Input.use_accumulated_input to false to make events emitted as often as possible. If you use InputEventMouseMotion to draw lines, consider using Geometry2D.bresenham_line() as well to avoid visible gaps in lines if the user is moving the mouse quickly.

Note: This event may be emitted even when the mouse hasn't moved, either by the operating system or by Godot itself. If you really need to know if the mouse has moved (e.g. to suppress displaying a tooltip), you should check that relative.is_zero_approx() is false.

## Tutorials

- Using InputEvent
- Mouse and input coordinates
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

bool | pen_inverted | false
float | pressure | 0.0
Vector2 | relative | Vector2(0, 0)
Vector2 | screen_relative | Vector2(0, 0)
Vector2 | screen_velocity | Vector2(0, 0)
Vector2 | tilt | Vector2(0, 0)
Vector2 | velocity | Vector2(0, 0)

---

## Property Descriptions

bool pen_inverted = false 

- void set_pen_inverted(value: bool)
- bool get_pen_inverted()

Returns true when using the eraser end of a stylus pen.

Note: This property is implemented on Linux, macOS and Windows.

---

float pressure = 0.0 

- void set_pressure(value: float)
- float get_pressure()

Represents the pressure the user puts on the pen. Ranges from 0.0 to 1.0.

---

Vector2 relative = Vector2(0, 0) 

- void set_relative(value: Vector2)
- Vector2 get_relative()

The mouse position relative to the previous position (position at the last frame).

Note: Since InputEventMouseMotion may only be emitted when the mouse moves, it is not possible to reliably detect when the mouse has stopped moving by checking this property. A separate, short timer may be necessary.

Note: relative is automatically scaled according to the content scale factor, which is defined by the project's stretch mode settings. This means mouse sensitivity will appear different depending on resolution when using relative in a script that handles mouse aiming with the Input.MOUSE_MODE_CAPTURED mouse mode. To avoid this, use screen_relative instead.

---

Vector2 screen_relative = Vector2(0, 0) 

- void set_screen_relative(value: Vector2)
- Vector2 get_screen_relative()

The unscaled mouse position relative to the previous position in the coordinate system of the screen (position at the last frame).

Note: Since InputEventMouseMotion may only be emitted when the mouse moves, it is not possible to reliably detect when the mouse has stopped moving by checking this property. A separate, short timer may be necessary.

Note: This coordinate is not scaled according to the content scale factor or calls to InputEvent.xformed_by(). This should be preferred over relative for mouse aiming when using the Input.MOUSE_MODE_CAPTURED mouse mode, regardless of the project's stretch mode.

---

Vector2 screen_velocity = Vector2(0, 0) 

- void set_screen_velocity(value: Vector2)
- Vector2 get_screen_velocity()

The unscaled mouse velocity in pixels per second in screen coordinates. This velocity is not scaled according to the content scale factor or calls to InputEvent.xformed_by().

Note: In Input.MOUSE_MODE_CAPTURED mode, screen_velocity returns (0, 0) because the mouse cursor is hidden and locked. Use screen_relative for mouse aiming using the Input.MOUSE_MODE_CAPTURED mouse mode.

---

Vector2 tilt = Vector2(0, 0) 

- void set_tilt(value: Vector2)
- Vector2 get_tilt()

Represents the angles of tilt of the pen. Positive X-coordinate value indicates a tilt to the right. Positive Y-coordinate value indicates a tilt toward the user. Ranges from -1.0 to 1.0 for both axes.

---

Vector2 velocity = Vector2(0, 0) 

- void set_velocity(value: Vector2)
- Vector2 get_velocity()

The mouse velocity in pixels per second.

Note: velocity is automatically scaled according to the content scale factor, which is defined by the project's stretch mode settings. That means mouse sensitivity may appear different depending on resolution.

Note: In Input.MOUSE_MODE_CAPTURED mode, velocity returns (0, 0) because the mouse cursor is hidden and locked. Use screen_relative for mouse aiming using the Input.MOUSE_MODE_CAPTURED mouse mode.
# InputEventPanGesture

Inherits: InputEventGesture < InputEventWithModifiers < InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Represents a panning touch gesture.

## Description

Stores information about pan gestures. A pan gesture is performed when the user swipes the touch screen with two fingers. It's typically used for panning/scrolling.

Note: On Android, this requires the ProjectSettings.input_devices/pointing/android/enable_pan_and_scale_gestures project setting to be enabled.

## Tutorials

- Using InputEvent

## Properties

Vector2 | delta | Vector2(0, 0)

---

## Property Descriptions

Vector2 delta = Vector2(0, 0) 

- void set_delta(value: Vector2)
- Vector2 get_delta()

Panning amount since last pan event.
# InputEventScreenDrag

Inherits: InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Represents a screen drag event.

## Description

Stores information about screen drag events. See Node._input().

## Tutorials

- Using InputEvent

## Properties

int | index | 0
bool | pen_inverted | false
Vector2 | position | Vector2(0, 0)
float | pressure | 0.0
Vector2 | relative | Vector2(0, 0)
Vector2 | screen_relative | Vector2(0, 0)
Vector2 | screen_velocity | Vector2(0, 0)
Vector2 | tilt | Vector2(0, 0)
Vector2 | velocity | Vector2(0, 0)

---

## Property Descriptions

int index = 0 

- void set_index(value: int)
- int get_index()

The drag event index in the case of a multi-drag event.

---

bool pen_inverted = false 

- void set_pen_inverted(value: bool)
- bool get_pen_inverted()

Returns true when using the eraser end of a stylus pen.

---

Vector2 position = Vector2(0, 0) 

- void set_position(value: Vector2)
- Vector2 get_position()

The drag position in the viewport the node is in, using the coordinate system of this viewport.

---

float pressure = 0.0 

- void set_pressure(value: float)
- float get_pressure()

Represents the pressure the user puts on the pen. Ranges from 0.0 to 1.0.

---

Vector2 relative = Vector2(0, 0) 

- void set_relative(value: Vector2)
- Vector2 get_relative()

The drag position relative to the previous position (position at the last frame).

Note: relative is automatically scaled according to the content scale factor, which is defined by the project's stretch mode settings. This means touch sensitivity will appear different depending on resolution when using relative in a script that handles touch aiming. To avoid this, use screen_relative instead.

---

Vector2 screen_relative = Vector2(0, 0) 

- void set_screen_relative(value: Vector2)
- Vector2 get_screen_relative()

The unscaled drag position relative to the previous position in screen coordinates (position at the last frame). This position is not scaled according to the content scale factor or calls to InputEvent.xformed_by(). This should be preferred over relative for touch aiming regardless of the project's stretch mode.

---

Vector2 screen_velocity = Vector2(0, 0) 

- void set_screen_velocity(value: Vector2)
- Vector2 get_screen_velocity()

The unscaled drag velocity in pixels per second in screen coordinates. This velocity is not scaled according to the content scale factor or calls to InputEvent.xformed_by(). This should be preferred over velocity for touch aiming regardless of the project's stretch mode.

---

Vector2 tilt = Vector2(0, 0) 

- void set_tilt(value: Vector2)
- Vector2 get_tilt()

Represents the angles of tilt of the pen. Positive X-coordinate value indicates a tilt to the right. Positive Y-coordinate value indicates a tilt toward the user. Ranges from -1.0 to 1.0 for both axes.

---

Vector2 velocity = Vector2(0, 0) 

- void set_velocity(value: Vector2)
- Vector2 get_velocity()

The drag velocity.

Note: velocity is automatically scaled according to the content scale factor, which is defined by the project's stretch mode settings. This means touch sensitivity will appear different depending on resolution when using velocity in a script that handles touch aiming. To avoid this, use screen_velocity instead.
# InputEventScreenTouch

Inherits: InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Represents a screen touch event.

## Description

Stores information about multi-touch press/release input events. Supports touch press, touch release and index for multi-touch count and order.

## Tutorials

- Using InputEvent

## Properties

bool | canceled | false
bool | double_tap | false
int | index | 0
Vector2 | position | Vector2(0, 0)
bool | pressed | false

---

## Property Descriptions

bool canceled = false 

- void set_canceled(value: bool)
- bool is_canceled()

If true, the touch event has been canceled.

---

bool double_tap = false 

- void set_double_tap(value: bool)
- bool is_double_tap()

If true, the touch's state is a double tap.

---

int index = 0 

- void set_index(value: int)
- int get_index()

The touch index in the case of a multi-touch event. One index = one finger.

---

Vector2 position = Vector2(0, 0) 

- void set_position(value: Vector2)
- Vector2 get_position()

The touch position in the viewport the node is in, using the coordinate system of this viewport.

---

bool pressed = false 

- void set_pressed(value: bool)
- bool is_pressed()

If true, the touch's state is pressed. If false, the touch's state is released.
# InputEventShortcut

Inherits: InputEvent < Resource < RefCounted < Object

Represents a triggered keyboard Shortcut.

## Description

InputEventShortcut is a special event that can be received in Node._input(), Node._shortcut_input(), and Node._unhandled_input(). It is typically sent by the editor's Command Palette to trigger actions, but can also be sent manually using Viewport.push_input().

## Properties

Shortcut | shortcut

---

## Property Descriptions

Shortcut shortcut 

- void set_shortcut(value: Shortcut)
- Shortcut get_shortcut()

The Shortcut represented by this event. Its Shortcut.matches_event() method will always return true for this event.
# InputEventWithModifiers

Inherits: InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Inherited By: InputEventGesture, InputEventKey, InputEventMouse

Abstract base class for input events affected by modifier keys like Shift and Alt.

## Description

Stores information about mouse, keyboard, and touch gesture input events. This includes information about which modifier keys are pressed, such as Shift or Alt. See Node._input().

Note: Modifier keys are considered modifiers only when used in combination with another key. As a result, their corresponding member variables, such as ctrl_pressed, will return false if the key is pressed on its own.

## Tutorials

- Using InputEvent

## Properties

bool | alt_pressed | false
bool | command_or_control_autoremap | false
bool | ctrl_pressed | false
int | device | 16 (overrides InputEvent)
bool | meta_pressed | false
bool | shift_pressed | false

## Methods

BitField[KeyModifierMask] | get_modifiers_mask() const
bool | is_command_or_control_pressed() const

---

## Property Descriptions

bool alt_pressed = false 

- void set_alt_pressed(value: bool)
- bool is_alt_pressed()

State of the Alt modifier.

---

bool command_or_control_autoremap = false 

- void set_command_or_control_autoremap(value: bool)
- bool is_command_or_control_autoremap()

Automatically use Meta (Cmd) on macOS and Ctrl on other platforms. If true, ctrl_pressed and meta_pressed cannot be set.

---

bool ctrl_pressed = false 

- void set_ctrl_pressed(value: bool)
- bool is_ctrl_pressed()

State of the Ctrl modifier.

---

bool meta_pressed = false 

- void set_meta_pressed(value: bool)
- bool is_meta_pressed()

State of the Meta modifier. On Windows and Linux, this represents the Windows key (sometimes called "meta" or "super" on Linux). On macOS, this represents the Command key.

---

bool shift_pressed = false 

- void set_shift_pressed(value: bool)
- bool is_shift_pressed()

State of the Shift modifier.

---

## Method Descriptions

BitField[KeyModifierMask] get_modifiers_mask() const 

Returns the keycode combination of modifier keys.

---

bool is_command_or_control_pressed() const 

On macOS, returns true if Meta (Cmd) is pressed.

On other platforms, returns true if Ctrl is pressed.
# JointLimitation3D

Inherits: Resource < RefCounted < Object

Inherited By: JointLimitationCone3D

A base class of the limitation that interacts with ChainIK3D.

## Description

The limitation is attached to each joint and limits the rotation of the bone.
# JointLimitationCone3D

Inherits: JointLimitation3D < Resource < RefCounted < Object

A cone shape limitation that interacts with ChainIK3D.

## Description

A cone shape limitation that interacts with ChainIK3D.

## Properties

float | angle | 1.5707964

---

## Property Descriptions

float angle = 1.5707964 

- void set_angle(value: float)
- float get_angle()

The radius range of the hole made by the cone.

0 degrees makes a sphere without hole, 180 degrees makes a hemisphere, and 360 degrees become empty (no limitation).
# JSON

Inherits: Resource < RefCounted < Object

Helper class for creating and parsing JSON data.

## Description

The JSON class enables all data types to be converted to and from a JSON string. This is useful for serializing data, e.g. to save to a file or send over the network.

stringify() is used to convert any data type into a JSON string.

parse() is used to convert any existing JSON data into a Variant that can be used within Godot. If successfully parsed, use data to retrieve the Variant, and use @GlobalScope.typeof() to check if the Variant's type is what you expect. JSON Objects are converted into a Dictionary, but JSON data can be used to store Arrays, numbers, Strings and even just a boolean.

```gdscript
var data_to_send = ["a", "b", "c"]
var json_string = JSON.stringify(data_to_send)
# Save data
# ...
# Retrieve data
var json = JSON.new()
var error = json.parse(json_string)
if error == OK:
    var data_received = json.data
    if typeof(data_received) == TYPE_ARRAY:
        print(data_received) # Prints the array.
    else:
        print("Unexpected data")
else:
    print("JSON Parse Error: ", json.get_error_message(), " in ", json_string, " at line ", json.get_error_line())
```

Alternatively, you can parse strings using the static parse_string() method, but it doesn't handle errors.

```gdscript
var data = JSON.parse_string(json_string) # Returns null if parsing failed.
```

Note: Both parse methods do not fully comply with the JSON specification:

- Trailing commas in arrays or objects are ignored, instead of causing a parser error.
- New line and tab characters are accepted in string literals, and are treated like their corresponding escape sequences \n and \t.
- Numbers are parsed using String.to_float() which is generally more lax than the JSON specification.
- Certain errors, such as invalid Unicode sequences, do not cause a parser error. Instead, the string is cleaned up and an error is logged to the console.

## Properties

Variant | data | null

## Methods

Variant | from_native(variant: Variant, full_objects: bool = false) static
int | get_error_line() const
String | get_error_message() const
String | get_parsed_text() const
Error | parse(json_text: String, keep_text: bool = false)
Variant | parse_string(json_string: String) static
String | stringify(data: Variant, indent: String = "", sort_keys: bool = true, full_precision: bool = false) static
Variant | to_native(json: Variant, allow_objects: bool = false) static

---

## Property Descriptions

Variant data = null 

- void set_data(value: Variant)
- Variant get_data()

Contains the parsed JSON data in Variant form.

---

## Method Descriptions

Variant from_native(variant: Variant, full_objects: bool = false) static 

Converts a native engine type to a JSON-compliant value.

By default, objects are ignored for security reasons, unless full_objects is true.

You can convert a native value to a JSON string like this:

```gdscript
func encode_data(value, full_objects = false):
    return JSON.stringify(JSON.from_native(value, full_objects))
```

---

int get_error_line() const 

Returns 0 if the last call to parse() was successful, or the line number where the parse failed.

---

String get_error_message() const 

Returns an empty string if the last call to parse() was successful, or the error message if it failed.

---

String get_parsed_text() const 

Return the text parsed by parse() (requires passing keep_text to parse()).

---

Error parse(json_text: String, keep_text: bool = false) 

Attempts to parse the json_text provided.

Returns an Error. If the parse was successful, it returns @GlobalScope.OK and the result can be retrieved using data. If unsuccessful, use get_error_line() and get_error_message() to identify the source of the failure.

Non-static variant of parse_string(), if you want custom error handling.

The optional keep_text argument instructs the parser to keep a copy of the original text. This text can be obtained later by using the get_parsed_text() function and is used when saving the resource (instead of generating new text from data).

---

Variant parse_string(json_string: String) static 

Attempts to parse the json_string provided and returns the parsed data. Returns null if parse failed.

---

String stringify(data: Variant, indent: String = "", sort_keys: bool = true, full_precision: bool = false) static 

Converts a Variant var to JSON text and returns the result. Useful for serializing data to store or send over the network.

Note: The JSON specification does not define integer or float types, but only a number type. Therefore, converting a Variant to JSON text will convert all numerical values to float types.

Note: If full_precision is true, when stringifying floats, the unreliable digits are stringified in addition to the reliable digits to guarantee exact decoding.

The indent parameter controls if and how something is indented; its contents will be used where there should be an indent in the output. Even spaces like "   " will work. \t and \n can also be used for a tab indent, or to make a newline for each indent respectively.

Warning: Non-finite numbers are not supported in JSON. Any occurrences of @GDScript.INF will be replaced with 1e99999, and negative @GDScript.INF will be replaced with -1e99999, but they will be interpreted correctly as infinity by most JSON parsers. @GDScript.NAN will be replaced with null, and it will not be interpreted as NaN in JSON parsers. If you expect non-finite numbers, consider passing your data through from_native() first.

Example output:

```gdscript
## JSON.stringify(my_dictionary)
{"name":"my_dictionary","version":"1.0.0","entities":[{"name":"entity_0","value":"value_0"},{"name":"entity_1","value":"value_1"}]}
## JSON.stringify(my_dictionary, "\t")
{
    "name": "my_dictionary",
    "version": "1.0.0",
    "entities": [
        {
            "name": "entity_0",
            "value": "value_0"
        },
        {
            "name": "entity_1",
            "value": "value_1"
        }
    ]
}
## JSON.stringify(my_dictionary, "...")
{
..."name": "my_dictionary",
..."version": "1.0.0",
..."entities": [
......{
........."name": "entity_0",
........."value": "value_0"
......},
......{
........."name": "entity_1",
........."value": "value_1"
......}
...]
}
```

---

Variant to_native(json: Variant, allow_objects: bool = false) static 

Converts a JSON-compliant value that was created with from_native() back to native engine types.

By default, objects are ignored for security reasons, unless allow_objects is true.

You can convert a JSON string back to a native value like this:

```gdscript
func decode_data(string, allow_objects = false):
    return JSON.to_native(JSON.parse_string(string), allow_objects)
```
# LabelSettings

Inherits: Resource < RefCounted < Object

Provides common settings to customize the text in a Label.

## Description

LabelSettings is a resource that provides common settings to customize the text in a Label. It will take priority over the properties defined in Control.theme. The resource can be shared between multiple labels and changed on the fly, so it's convenient and flexible way to setup text style.

## Properties

Font | font |
Color | font_color | Color(1, 1, 1, 1)
int | font_size | 16
float | line_spacing | 3.0
Color | outline_color | Color(1, 1, 1, 1)
int | outline_size | 0
float | paragraph_spacing | 0.0
Color | shadow_color | Color(0, 0, 0, 0)
Vector2 | shadow_offset | Vector2(1, 1)
int | shadow_size | 1
int | stacked_outline_count | 0
Color | stacked_outline_{index}/color | Color(0, 0, 0, 1)
int | stacked_outline_{index}/size | 0
int | stacked_shadow_count | 0
Color | stacked_shadow_{index}/color | Color(0, 0, 0, 1)
Vector2 | stacked_shadow_{index}/offset | Vector2(1, 1)
int | stacked_shadow_{index}/outline_size | 0

## Methods

void | add_stacked_outline(index: int = -1)
void | add_stacked_shadow(index: int = -1)
Color | get_stacked_outline_color(index: int) const
int | get_stacked_outline_size(index: int) const
Color | get_stacked_shadow_color(index: int) const
Vector2 | get_stacked_shadow_offset(index: int) const
int | get_stacked_shadow_outline_size(index: int) const
void | move_stacked_outline(from_index: int, to_position: int)
void | move_stacked_shadow(from_index: int, to_position: int)
void | remove_stacked_outline(index: int)
void | remove_stacked_shadow(index: int)
void | set_stacked_outline_color(index: int, color: Color)
void | set_stacked_outline_size(index: int, size: int)
void | set_stacked_shadow_color(index: int, color: Color)
void | set_stacked_shadow_offset(index: int, offset: Vector2)
void | set_stacked_shadow_outline_size(index: int, size: int)

---

## Property Descriptions

Font font 

- void set_font(value: Font)
- Font get_font()

Font used for the text.

---

Color font_color = Color(1, 1, 1, 1) 

- void set_font_color(value: Color)
- Color get_font_color()

Color of the text.

---

int font_size = 16 

- void set_font_size(value: int)
- int get_font_size()

Size of the text.

---

float line_spacing = 3.0 

- void set_line_spacing(value: float)
- float get_line_spacing()

Additional vertical spacing between lines (in pixels), spacing is added to line descent. This value can be negative.

---

Color outline_color = Color(1, 1, 1, 1) 

- void set_outline_color(value: Color)
- Color get_outline_color()

The color of the outline.

---

int outline_size = 0 

- void set_outline_size(value: int)
- int get_outline_size()

Text outline size.

---

float paragraph_spacing = 0.0 

- void set_paragraph_spacing(value: float)
- float get_paragraph_spacing()

Vertical space between paragraphs. Added on top of line_spacing.

---

Color shadow_color = Color(0, 0, 0, 0) 

- void set_shadow_color(value: Color)
- Color get_shadow_color()

Color of the shadow effect. If alpha is 0, no shadow will be drawn.

---

Vector2 shadow_offset = Vector2(1, 1) 

- void set_shadow_offset(value: Vector2)
- Vector2 get_shadow_offset()

Offset of the shadow effect, in pixels.

---

int shadow_size = 1 

- void set_shadow_size(value: int)
- int get_shadow_size()

Size of the shadow effect.

---

int stacked_outline_count = 0 

- void set_stacked_outline_count(value: int)
- int get_stacked_outline_count()

The number of stacked outlines.

---

Color stacked_outline_{index}/color = Color(0, 0, 0, 1) 

The color of the outline at index.

Note: index is a value in the 0 .. stacked_outline_count - 1 range.

---

int stacked_outline_{index}/size = 0 

The size of the outline at index.

Note: index is a value in the 0 .. stacked_outline_count - 1 range.

---

int stacked_shadow_count = 0 

- void set_stacked_shadow_count(value: int)
- int get_stacked_shadow_count()

The number of stacked shadows.

---

Color stacked_shadow_{index}/color = Color(0, 0, 0, 1) 

The color of the shadow at index.

Note: index is a value in the 0 .. stacked_shadow_count - 1 range.

---

Vector2 stacked_shadow_{index}/offset = Vector2(1, 1) 

The offset of the shadow at index.

Note: index is a value in the 0 .. stacked_shadow_count - 1 range.

---

int stacked_shadow_{index}/outline_size = 0 

The size of the shadow outline at index.

Note: index is a value in the 0 .. stacked_shadow_count - 1 range.

---

## Method Descriptions

void add_stacked_outline(index: int = -1) 

Adds a new stacked outline to the label at the given index. If index is -1, the new stacked outline will be added at the end of the list.

---

void add_stacked_shadow(index: int = -1) 

Adds a new stacked shadow to the label at the given index. If index is -1, the new stacked shadow will be added at the end of the list.

---

Color get_stacked_outline_color(index: int) const 

Returns the color of the stacked outline at index.

---

int get_stacked_outline_size(index: int) const 

Returns the size of the stacked outline at index.

---

Color get_stacked_shadow_color(index: int) const 

Returns the color of the stacked shadow at index.

---

Vector2 get_stacked_shadow_offset(index: int) const 

Returns the offset of the stacked shadow at index.

---

int get_stacked_shadow_outline_size(index: int) const 

Returns the outline size of the stacked shadow at index.

---

void move_stacked_outline(from_index: int, to_position: int) 

Moves the stacked outline at index from_index to the given position to_position in the array.

---

void move_stacked_shadow(from_index: int, to_position: int) 

Moves the stacked shadow at index from_index to the given position to_position in the array.

---

void remove_stacked_outline(index: int) 

Removes the stacked outline at index index.

---

void remove_stacked_shadow(index: int) 

Removes the stacked shadow at index index.

---

void set_stacked_outline_color(index: int, color: Color) 

Sets the color of the stacked outline identified by the given index to color.

---

void set_stacked_outline_size(index: int, size: int) 

Sets the size of the stacked outline identified by the given index to size.

---

void set_stacked_shadow_color(index: int, color: Color) 

Sets the color of the stacked shadow identified by the given index to color.

---

void set_stacked_shadow_offset(index: int, offset: Vector2) 

Sets the offset of the stacked shadow identified by the given index to offset.

---

void set_stacked_shadow_outline_size(index: int, size: int) 

Sets the outline size of the stacked shadow identified by the given index to size.
# LightmapGIData

Inherits: Resource < RefCounted < Object

Contains baked lightmap and dynamic object probe data for LightmapGI.

## Description

LightmapGIData contains baked lightmap and dynamic object probe data for LightmapGI. It is replaced every time lightmaps are baked in LightmapGI.

## Properties

TextureLayered | light_texture |
Array[TextureLayered] | lightmap_textures | []
Array[TextureLayered] | shadowmask_textures | []

## Methods

void | add_user(path: NodePath, uv_scale: Rect2, slice_index: int, sub_instance: int)
void | clear_users()
int | get_user_count() const
NodePath | get_user_path(user_idx: int) const
bool | is_using_spherical_harmonics() const
void | set_uses_spherical_harmonics(uses_spherical_harmonics: bool)

---

## Enumerations

enum ShadowmaskMode
ShadowmaskMode SHADOWMASK_MODE_NONE = 0

Shadowmasking is disabled. No shadowmask texture will be created when baking lightmaps. Existing shadowmask textures will be removed during baking.

ShadowmaskMode SHADOWMASK_MODE_REPLACE = 1

Shadowmasking is enabled. Directional shadows that are outside the DirectionalLight3D.directional_shadow_max_distance will be rendered using the shadowmask texture. Shadows that are inside the range will be rendered using real-time shadows exclusively. This mode allows for more precise real-time shadows up close, without the potential "smearing" effect that can occur when using lightmaps with a high texel size. The downside is that when the camera moves fast, the transition between the real-time light and shadowmask can be obvious. Also, objects that only have shadows baked in the shadowmask (and no real-time shadows) won't display any shadows up close.

ShadowmaskMode SHADOWMASK_MODE_OVERLAY = 2

Shadowmasking is enabled. Directional shadows will be rendered with real-time shadows overlaid on top of the shadowmask texture. This mode makes for smoother shadow transitions when the camera moves fast, at the cost of a potential smearing effect for directional shadows that are up close (due to the real-time shadow being mixed with a low-resolution shadowmask). Objects that only have shadows baked in the shadowmask (and no real-time shadows) will keep their shadows up close.

---

## Property Descriptions

TextureLayered light_texture 

- void set_light_texture(value: TextureLayered)
- TextureLayered get_light_texture()

Deprecated: The lightmap atlas can now contain multiple textures. See lightmap_textures.

The lightmap atlas texture generated by the lightmapper.

---

Array[TextureLayered] lightmap_textures = [] 

- void set_lightmap_textures(value: Array[TextureLayered])
- Array[TextureLayered] get_lightmap_textures()

The lightmap atlas textures generated by the lightmapper.

---

Array[TextureLayered] shadowmask_textures = [] 

- void set_shadowmask_textures(value: Array[TextureLayered])
- Array[TextureLayered] get_shadowmask_textures()

The shadowmask atlas textures generated by the lightmapper.

---

## Method Descriptions

void add_user(path: NodePath, uv_scale: Rect2, slice_index: int, sub_instance: int) 

Adds an object that is considered baked within this LightmapGIData.

---

void clear_users() 

Clear all objects that are considered baked within this LightmapGIData.

---

int get_user_count() const 

Returns the number of objects that are considered baked within this LightmapGIData.

---

NodePath get_user_path(user_idx: int) const 

Returns the NodePath of the baked object at index user_idx.

---

bool is_using_spherical_harmonics() const 

If true, lightmaps were baked with directional information. See also LightmapGI.directional.

---

void set_uses_spherical_harmonics(uses_spherical_harmonics: bool) 

If uses_spherical_harmonics is true, tells the engine to treat the lightmap data as if it was baked with directional information.

Note: Changing this value on already baked lightmaps will not cause them to be baked again. This means the material appearance will look incorrect until lightmaps are baked again, in which case the value set here is discarded as the entire LightmapGIData resource is replaced by the lightmapper.
# Material

Inherits: Resource < RefCounted < Object

Inherited By: BaseMaterial3D, BlitMaterial, CanvasItemMaterial, FogMaterial, PanoramaSkyMaterial, ParticleProcessMaterial, PhysicalSkyMaterial, PlaceholderMaterial, ProceduralSkyMaterial, ShaderMaterial

Virtual base class for applying visual properties to an object, such as color and roughness.

## Description

Material is a base resource used for coloring and shading geometry. All materials inherit from it and almost all VisualInstance3D derived nodes carry a Material. A few flags and parameters are shared between all material types and are configured here.

Importantly, you can inherit from Material to create your own custom material type in script or in GDExtension.

## Tutorials

- 3D Material Testers Demo [https://godotengine.org/asset-library/asset/2742]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

Material | next_pass
int | render_priority

## Methods

bool | _can_do_next_pass() virtual const
bool | _can_use_render_priority() virtual const
Mode | _get_shader_mode() virtual required const
RID | _get_shader_rid() virtual required const
Resource | create_placeholder() const
void | inspect_native_shader_code()

---

## Constants

RENDER_PRIORITY_MAX = 127 

Maximum value for the render_priority parameter.

RENDER_PRIORITY_MIN = -128 

Minimum value for the render_priority parameter.

---

## Property Descriptions

Material next_pass 

- void set_next_pass(value: Material)
- Material get_next_pass()

Sets the Material to be used for the next pass. This renders the object again using a different material.

Note: next_pass materials are not necessarily drawn immediately after the source Material. Draw order is determined by material properties, render_priority, and distance to camera.

Note: This only applies to StandardMaterial3Ds and ShaderMaterials with type "Spatial".

---

int render_priority 

- void set_render_priority(value: int)
- int get_render_priority()

Sets the render priority for objects in 3D scenes. Higher priority objects will be sorted in front of lower priority objects. In other words, all objects with render_priority 1 will render on top of all objects with render_priority 0.

Note: This only applies to StandardMaterial3Ds and ShaderMaterials with type "Spatial".

Note: This will not impact how transparent objects are sorted relative to opaque objects or how dynamic meshes will be sorted relative to other opaque meshes. This is because all transparent objects are drawn after all opaque objects and all dynamic opaque meshes are drawn before other opaque meshes.

---

## Method Descriptions

bool _can_do_next_pass() virtual const 

Only exposed for the purpose of overriding. You cannot call this function directly. Used internally to determine if next_pass should be shown in the editor or not.

---

bool _can_use_render_priority() virtual const 

Only exposed for the purpose of overriding. You cannot call this function directly. Used internally to determine if render_priority should be shown in the editor or not.

---

Mode _get_shader_mode() virtual required const 

Only exposed for the purpose of overriding. You cannot call this function directly. Used internally by various editor tools.

---

RID _get_shader_rid() virtual required const 

Only exposed for the purpose of overriding. You cannot call this function directly. Used internally by various editor tools. Used to access the RID of the Material's Shader.

---

Resource create_placeholder() const 

Creates a placeholder version of this resource (PlaceholderMaterial).

---

void inspect_native_shader_code() 

Only available when running in the editor. Opens a popup that visualizes the generated shader code, including all variants and internal shader code. See also Shader.inspect_native_shader_code().
# Mesh

Inherits: Resource < RefCounted < Object

Inherited By: ArrayMesh, ImmediateMesh, PlaceholderMesh, PrimitiveMesh

A Resource that contains vertex array-based geometry.

## Description

Mesh is a type of Resource that contains vertex array-based geometry, divided in surfaces. Each surface contains a completely separate array and a material used to draw it. Design wise, a mesh with multiple surfaces is preferred to a single surface, because objects created in 3D editing software commonly contain multiple materials. The maximum number of surfaces per mesh is RenderingServer.MAX_MESH_SURFACES.

## Tutorials

- 3D Material Testers Demo [https://godotengine.org/asset-library/asset/2742]
- 3D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2739]
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

Vector2i | lightmap_size_hint | Vector2i(0, 0)

## Methods

AABB | _get_aabb() virtual required const
int | _get_blend_shape_count() virtual required const
StringName | _get_blend_shape_name(index: int) virtual required const
int | _get_surface_count() virtual required const
void | _set_blend_shape_name(index: int, name: StringName) virtual required
int | _surface_get_array_index_len(index: int) virtual required const
int | _surface_get_array_len(index: int) virtual required const
Array | _surface_get_arrays(index: int) virtual required const
Array[Array] | _surface_get_blend_shape_arrays(index: int) virtual required const
int | _surface_get_format(index: int) virtual required const
Dictionary | _surface_get_lods(index: int) virtual required const
Material | _surface_get_material(index: int) virtual required const
int | _surface_get_primitive_type(index: int) virtual required const
void | _surface_set_material(index: int, material: Material) virtual required
ConvexPolygonShape3D | create_convex_shape(clean: bool = true, simplify: bool = false) const
Mesh | create_outline(margin: float) const
Resource | create_placeholder() const
ConcavePolygonShape3D | create_trimesh_shape() const
TriangleMesh | generate_triangle_mesh() const
AABB | get_aabb() const
PackedVector3Array | get_faces() const
int | get_surface_count() const
Array | surface_get_arrays(surf_idx: int) const
Array[Array] | surface_get_blend_shape_arrays(surf_idx: int) const
Material | surface_get_material(surf_idx: int) const
void | surface_set_material(surf_idx: int, material: Material)

---

## Enumerations

enum PrimitiveType
PrimitiveType PRIMITIVE_POINTS = 0

Render array as points (one vertex equals one point).

PrimitiveType PRIMITIVE_LINES = 1

Render array as lines (every two vertices a line is created).

PrimitiveType PRIMITIVE_LINE_STRIP = 2

Render array as line strip.

PrimitiveType PRIMITIVE_TRIANGLES = 3

Render array as triangles (every three vertices a triangle is created).

PrimitiveType PRIMITIVE_TRIANGLE_STRIP = 4

Render array as triangle strips.

---

enum ArrayType
ArrayType ARRAY_VERTEX = 0

PackedVector3Array, PackedVector2Array, or Array of vertex positions.

ArrayType ARRAY_NORMAL = 1

PackedVector3Array of vertex normals.

Note: The array has to consist of normal vectors, otherwise they will be normalized by the engine, potentially causing visual discrepancies.

ArrayType ARRAY_TANGENT = 2

PackedFloat32Array of vertex tangents. Each element in groups of 4 floats, first 3 floats determine the tangent, and the last the binormal direction as -1 or 1.

ArrayType ARRAY_COLOR = 3

PackedColorArray of vertex colors.

ArrayType ARRAY_TEX_UV = 4

PackedVector2Array for UV coordinates.

ArrayType ARRAY_TEX_UV2 = 5

PackedVector2Array for second UV coordinates.

ArrayType ARRAY_CUSTOM0 = 6

Contains custom color channel 0. PackedByteArray if (format >> Mesh.ARRAY_FORMAT_CUSTOM0_SHIFT) & Mesh.ARRAY_FORMAT_CUSTOM_MASK is ARRAY_CUSTOM_RGBA8_UNORM, ARRAY_CUSTOM_RGBA8_SNORM, ARRAY_CUSTOM_RG_HALF, or ARRAY_CUSTOM_RGBA_HALF. PackedFloat32Array otherwise.

ArrayType ARRAY_CUSTOM1 = 7

Contains custom color channel 1. PackedByteArray if (format >> Mesh.ARRAY_FORMAT_CUSTOM1_SHIFT) & Mesh.ARRAY_FORMAT_CUSTOM_MASK is ARRAY_CUSTOM_RGBA8_UNORM, ARRAY_CUSTOM_RGBA8_SNORM, ARRAY_CUSTOM_RG_HALF, or ARRAY_CUSTOM_RGBA_HALF. PackedFloat32Array otherwise.

ArrayType ARRAY_CUSTOM2 = 8

Contains custom color channel 2. PackedByteArray if (format >> Mesh.ARRAY_FORMAT_CUSTOM2_SHIFT) & Mesh.ARRAY_FORMAT_CUSTOM_MASK is ARRAY_CUSTOM_RGBA8_UNORM, ARRAY_CUSTOM_RGBA8_SNORM, ARRAY_CUSTOM_RG_HALF, or ARRAY_CUSTOM_RGBA_HALF. PackedFloat32Array otherwise.

ArrayType ARRAY_CUSTOM3 = 9

Contains custom color channel 3. PackedByteArray if (format >> Mesh.ARRAY_FORMAT_CUSTOM3_SHIFT) & Mesh.ARRAY_FORMAT_CUSTOM_MASK is ARRAY_CUSTOM_RGBA8_UNORM, ARRAY_CUSTOM_RGBA8_SNORM, ARRAY_CUSTOM_RG_HALF, or ARRAY_CUSTOM_RGBA_HALF. PackedFloat32Array otherwise.

ArrayType ARRAY_BONES = 10

PackedFloat32Array or PackedInt32Array of bone indices. Contains either 4 or 8 numbers per vertex depending on the presence of the ARRAY_FLAG_USE_8_BONE_WEIGHTS flag.

ArrayType ARRAY_WEIGHTS = 11

PackedFloat32Array or PackedFloat64Array of bone weights in the range 0.0 to 1.0 (inclusive). Contains either 4 or 8 numbers per vertex depending on the presence of the ARRAY_FLAG_USE_8_BONE_WEIGHTS flag.

ArrayType ARRAY_INDEX = 12

PackedInt32Array of integers used as indices referencing vertices, colors, normals, tangents, and textures. All of those arrays must have the same number of elements as the vertex array. No index can be beyond the vertex array size. When this index array is present, it puts the function into "index mode," where the index selects the i'th vertex, normal, tangent, color, UV, etc. This means if you want to have different normals or colors along an edge, you have to duplicate the vertices.

For triangles, the index array is interpreted as triples, referring to the vertices of each triangle. For lines, the index array is in pairs indicating the start and end of each line.

ArrayType ARRAY_MAX = 13

Represents the size of the ArrayType enum.

---

enum ArrayCustomFormat
ArrayCustomFormat ARRAY_CUSTOM_RGBA8_UNORM = 0

Indicates this custom channel contains unsigned normalized byte colors from 0 to 1, encoded as PackedByteArray.

ArrayCustomFormat ARRAY_CUSTOM_RGBA8_SNORM = 1

Indicates this custom channel contains signed normalized byte colors from -1 to 1, encoded as PackedByteArray.

ArrayCustomFormat ARRAY_CUSTOM_RG_HALF = 2

Indicates this custom channel contains half precision float colors, encoded as PackedByteArray. Only red and green channels are used.

ArrayCustomFormat ARRAY_CUSTOM_RGBA_HALF = 3

Indicates this custom channel contains half precision float colors, encoded as PackedByteArray.

ArrayCustomFormat ARRAY_CUSTOM_R_FLOAT = 4

Indicates this custom channel contains full float colors, in a PackedFloat32Array. Only the red channel is used.

ArrayCustomFormat ARRAY_CUSTOM_RG_FLOAT = 5

Indicates this custom channel contains full float colors, in a PackedFloat32Array. Only red and green channels are used.

ArrayCustomFormat ARRAY_CUSTOM_RGB_FLOAT = 6

Indicates this custom channel contains full float colors, in a PackedFloat32Array. Only red, green and blue channels are used.

ArrayCustomFormat ARRAY_CUSTOM_RGBA_FLOAT = 7

Indicates this custom channel contains full float colors, in a PackedFloat32Array.

ArrayCustomFormat ARRAY_CUSTOM_MAX = 8

Represents the size of the ArrayCustomFormat enum.

---

flags ArrayFormat: 

ArrayFormat ARRAY_FORMAT_VERTEX = 1

Mesh array contains vertices. All meshes require a vertex array so this should always be present.

ArrayFormat ARRAY_FORMAT_NORMAL = 2

Mesh array contains normals.

ArrayFormat ARRAY_FORMAT_TANGENT = 4

Mesh array contains tangents.

ArrayFormat ARRAY_FORMAT_COLOR = 8

Mesh array contains colors.

ArrayFormat ARRAY_FORMAT_TEX_UV = 16

Mesh array contains UVs.

ArrayFormat ARRAY_FORMAT_TEX_UV2 = 32

Mesh array contains second UV.

ArrayFormat ARRAY_FORMAT_CUSTOM0 = 64

Mesh array contains custom channel index 0.

ArrayFormat ARRAY_FORMAT_CUSTOM1 = 128

Mesh array contains custom channel index 1.

ArrayFormat ARRAY_FORMAT_CUSTOM2 = 256

Mesh array contains custom channel index 2.

ArrayFormat ARRAY_FORMAT_CUSTOM3 = 512

Mesh array contains custom channel index 3.

ArrayFormat ARRAY_FORMAT_BONES = 1024

Mesh array contains bones.

ArrayFormat ARRAY_FORMAT_WEIGHTS = 2048

Mesh array contains bone weights.

ArrayFormat ARRAY_FORMAT_INDEX = 4096

Mesh array uses indices.

ArrayFormat ARRAY_FORMAT_BLEND_SHAPE_MASK = 7

Mask of mesh channels permitted in blend shapes.

ArrayFormat ARRAY_FORMAT_CUSTOM_BASE = 13

Shift of first custom channel.

ArrayFormat ARRAY_FORMAT_CUSTOM_BITS = 3

Number of format bits per custom channel. See ArrayCustomFormat.

ArrayFormat ARRAY_FORMAT_CUSTOM0_SHIFT = 13

Amount to shift ArrayCustomFormat for custom channel index 0.

ArrayFormat ARRAY_FORMAT_CUSTOM1_SHIFT = 16

Amount to shift ArrayCustomFormat for custom channel index 1.

ArrayFormat ARRAY_FORMAT_CUSTOM2_SHIFT = 19

Amount to shift ArrayCustomFormat for custom channel index 2.

ArrayFormat ARRAY_FORMAT_CUSTOM3_SHIFT = 22

Amount to shift ArrayCustomFormat for custom channel index 3.

ArrayFormat ARRAY_FORMAT_CUSTOM_MASK = 7

Mask of custom format bits per custom channel. Must be shifted by one of the SHIFT constants. See ArrayCustomFormat.

ArrayFormat ARRAY_COMPRESS_FLAGS_BASE = 25

Shift of first compress flag. Compress flags should be passed to ArrayMesh.add_surface_from_arrays() and SurfaceTool.commit().

ArrayFormat ARRAY_FLAG_USE_2D_VERTICES = 33554432

Flag used to mark that the array contains 2D vertices.

ArrayFormat ARRAY_FLAG_USE_DYNAMIC_UPDATE = 67108864

Flag used to mark that the mesh data will use GL_DYNAMIC_DRAW on GLES. Unused on Vulkan.

ArrayFormat ARRAY_FLAG_USE_8_BONE_WEIGHTS = 134217728

Flag used to mark that the mesh contains up to 8 bone influences per vertex. This flag indicates that ARRAY_BONES and ARRAY_WEIGHTS elements will have double length.

ArrayFormat ARRAY_FLAG_USES_EMPTY_VERTEX_ARRAY = 268435456

Flag used to mark that the mesh intentionally contains no vertex array.

ArrayFormat ARRAY_FLAG_COMPRESS_ATTRIBUTES = 536870912

Flag used to mark that a mesh is using compressed attributes (vertices, normals, tangents, UVs). When this form of compression is enabled, vertex positions will be packed into an RGBA16UNORM attribute and scaled in the vertex shader. The normal and tangent will be packed into an RG16UNORM representing an axis, and a 16-bit float stored in the A-channel of the vertex. UVs will use 16-bit normalized floats instead of full 32-bit signed floats. When using this compression mode you must use either vertices, normals, and tangents or only vertices. You cannot use normals without tangents. Importers will automatically enable this compression if they can.

---

enum BlendShapeMode
BlendShapeMode BLEND_SHAPE_MODE_NORMALIZED = 0

Blend shapes are normalized.

BlendShapeMode BLEND_SHAPE_MODE_RELATIVE = 1

Blend shapes are relative to base weight.

---

## Property Descriptions

Vector2i lightmap_size_hint = Vector2i(0, 0) 

- void set_lightmap_size_hint(value: Vector2i)
- Vector2i get_lightmap_size_hint()

Sets a hint to be used for lightmap resolution.

---

## Method Descriptions

AABB _get_aabb() virtual required const 

Virtual method to override the AABB for a custom class extending Mesh.

---

int _get_blend_shape_count() virtual required const 

Virtual method to override the number of blend shapes for a custom class extending Mesh.

---

StringName _get_blend_shape_name(index: int) virtual required const 

Virtual method to override the retrieval of blend shape names for a custom class extending Mesh.

---

int _get_surface_count() virtual required const 

Virtual method to override the surface count for a custom class extending Mesh.

---

void _set_blend_shape_name(index: int, name: StringName) virtual required 

Virtual method to override the names of blend shapes for a custom class extending Mesh.

---

int _surface_get_array_index_len(index: int) virtual required const 

Virtual method to override the surface array index length for a custom class extending Mesh.

---

int _surface_get_array_len(index: int) virtual required const 

Virtual method to override the surface array length for a custom class extending Mesh.

---

Array _surface_get_arrays(index: int) virtual required const 

Virtual method to override the surface arrays for a custom class extending Mesh.

---

Array[Array] _surface_get_blend_shape_arrays(index: int) virtual required const 

Virtual method to override the blend shape arrays for a custom class extending Mesh.

---

int _surface_get_format(index: int) virtual required const 

Virtual method to override the surface format for a custom class extending Mesh.

---

Dictionary _surface_get_lods(index: int) virtual required const 

Virtual method to override the surface LODs for a custom class extending Mesh.

---

Material _surface_get_material(index: int) virtual required const 

Virtual method to override the surface material for a custom class extending Mesh.

---

int _surface_get_primitive_type(index: int) virtual required const 

Virtual method to override the surface primitive type for a custom class extending Mesh.

---

void _surface_set_material(index: int, material: Material) virtual required 

Virtual method to override the setting of a material at the given index for a custom class extending Mesh.

---

ConvexPolygonShape3D create_convex_shape(clean: bool = true, simplify: bool = false) const 

Calculate a ConvexPolygonShape3D from the mesh.

If clean is true (default), duplicate and interior vertices are removed automatically. You can set it to false to make the process faster if not needed.

If simplify is true, the geometry can be further simplified to reduce the number of vertices. Disabled by default.

---

Mesh create_outline(margin: float) const 

Calculate an outline mesh at a defined offset (margin) from the original mesh.

Note: This method typically returns the vertices in reverse order (e.g. clockwise to counterclockwise).

---

Resource create_placeholder() const 

Creates a placeholder version of this resource (PlaceholderMesh).

---

ConcavePolygonShape3D create_trimesh_shape() const 

Calculate a ConcavePolygonShape3D from the mesh.

---

TriangleMesh generate_triangle_mesh() const 

Generate a TriangleMesh from the mesh. Considers only surfaces using one of these primitive types: PRIMITIVE_TRIANGLES, PRIMITIVE_TRIANGLE_STRIP.

---

AABB get_aabb() const 

Returns the smallest AABB enclosing this mesh in local space. Not affected by custom_aabb.

Note: This is only implemented for ArrayMesh and PrimitiveMesh.

---

PackedVector3Array get_faces() const 

Returns all the vertices that make up the faces of the mesh. Each three vertices represent one triangle.

---

int get_surface_count() const 

Returns the number of surfaces that the Mesh holds. This is equivalent to MeshInstance3D.get_surface_override_material_count().

---

Array surface_get_arrays(surf_idx: int) const 

Returns the arrays for the vertices, normals, UVs, etc. that make up the requested surface (see ArrayMesh.add_surface_from_arrays()).

---

Array[Array] surface_get_blend_shape_arrays(surf_idx: int) const 

Returns the blend shape arrays for the requested surface.

---

Material surface_get_material(surf_idx: int) const 

Returns a Material in a given surface. Surface is rendered using this material.

Note: This returns the material within the Mesh resource, not the Material associated to the MeshInstance3D's Surface Material Override properties. To get the Material associated to the MeshInstance3D's Surface Material Override properties, use MeshInstance3D.get_surface_override_material() instead.

---

void surface_set_material(surf_idx: int, material: Material) 

Sets a Material for a given surface. Surface will be rendered using this material.

Note: This assigns the material within the Mesh resource, not the Material associated to the MeshInstance3D's Surface Material Override properties. To set the Material associated to the MeshInstance3D's Surface Material Override properties, use MeshInstance3D.set_surface_override_material() instead.
# MeshLibrary

Inherits: Resource < RefCounted < Object

Library of meshes.

## Description

A library of meshes. Contains a list of Mesh resources, each with a name and ID. Each item can also include collision and navigation shapes. This resource is used in GridMap.

## Tutorials

- 3D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2739]
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]

## Methods

void | clear()
void | create_item(id: int)
int | find_item_by_name(name: String) const
int | get_item_count() const
PackedInt32Array | get_item_list() const
Mesh | get_item_mesh(id: int) const
ShadowCastingSetting | get_item_mesh_cast_shadow(id: int) const
Transform3D | get_item_mesh_transform(id: int) const
String | get_item_name(id: int) const
int | get_item_navigation_layers(id: int) const
NavigationMesh | get_item_navigation_mesh(id: int) const
Transform3D | get_item_navigation_mesh_transform(id: int) const
Texture2D | get_item_preview(id: int) const
Array | get_item_shapes(id: int) const
int | get_last_unused_item_id() const
void | remove_item(id: int)
void | set_item_mesh(id: int, mesh: Mesh)
void | set_item_mesh_cast_shadow(id: int, shadow_casting_setting: ShadowCastingSetting)
void | set_item_mesh_transform(id: int, mesh_transform: Transform3D)
void | set_item_name(id: int, name: String)
void | set_item_navigation_layers(id: int, navigation_layers: int)
void | set_item_navigation_mesh(id: int, navigation_mesh: NavigationMesh)
void | set_item_navigation_mesh_transform(id: int, navigation_mesh: Transform3D)
void | set_item_preview(id: int, texture: Texture2D)
void | set_item_shapes(id: int, shapes: Array)

---

## Method Descriptions

void clear() 

Clears the library.

---

void create_item(id: int) 

Creates a new item in the library with the given ID.

You can get an unused ID from get_last_unused_item_id().

---

int find_item_by_name(name: String) const 

Returns the first item with the given name, or -1 if no item is found.

---

int get_item_count() const 

Returns the number of items present in the library.

---

PackedInt32Array get_item_list() const 

Returns the list of item IDs in use.

---

Mesh get_item_mesh(id: int) const 

Returns the item's mesh.

---

ShadowCastingSetting get_item_mesh_cast_shadow(id: int) const 

Returns the item's shadow casting mode.

---

Transform3D get_item_mesh_transform(id: int) const 

Returns the transform applied to the item's mesh.

---

String get_item_name(id: int) const 

Returns the item's name.

---

int get_item_navigation_layers(id: int) const 

Returns the item's navigation layers bitmask.

---

NavigationMesh get_item_navigation_mesh(id: int) const 

Returns the item's navigation mesh.

---

Transform3D get_item_navigation_mesh_transform(id: int) const 

Returns the transform applied to the item's navigation mesh.

---

Texture2D get_item_preview(id: int) const 

When running in the editor, returns a generated item preview (a 3D rendering in isometric perspective). When used in a running project, returns the manually-defined item preview which can be set using set_item_preview(). Returns an empty Texture2D if no preview was manually set in a running project.

---

Array get_item_shapes(id: int) const 

Returns an item's collision shapes.

The array consists of each Shape3D followed by its Transform3D.

---

int get_last_unused_item_id() const 

Gets an unused ID for a new item.

---

void remove_item(id: int) 

Removes the item.

---

void set_item_mesh(id: int, mesh: Mesh) 

Sets the item's mesh.

---

void set_item_mesh_cast_shadow(id: int, shadow_casting_setting: ShadowCastingSetting) 

Sets the item's shadow casting mode to shadow_casting_setting.

---

void set_item_mesh_transform(id: int, mesh_transform: Transform3D) 

Sets the transform to apply to the item's mesh.

---

void set_item_name(id: int, name: String) 

Sets the item's name.

This name is shown in the editor. It can also be used to look up the item later using find_item_by_name().

---

void set_item_navigation_layers(id: int, navigation_layers: int) 

Sets the item's navigation layers bitmask.

---

void set_item_navigation_mesh(id: int, navigation_mesh: NavigationMesh) 

Sets the item's navigation mesh.

---

void set_item_navigation_mesh_transform(id: int, navigation_mesh: Transform3D) 

Sets the transform to apply to the item's navigation mesh.

---

void set_item_preview(id: int, texture: Texture2D) 

Sets a texture to use as the item's preview icon in the editor.

---

void set_item_shapes(id: int, shapes: Array) 

Sets an item's collision shapes.

The array should consist of Shape3D objects, each followed by a Transform3D that will be applied to it. For shapes that should not have a transform, use Transform3D.IDENTITY.
# MeshTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Simple texture that uses a mesh to draw itself.

## Description

Simple texture that uses a mesh to draw itself. It's limited because flags can't be changed and region drawing is not supported.

## Properties

Texture2D | base_texture |
Vector2 | image_size | Vector2(0, 0)
Mesh | mesh |
bool | resource_local_to_scene | false (overrides Resource)

---

## Property Descriptions

Texture2D base_texture 

- void set_base_texture(value: Texture2D)
- Texture2D get_base_texture()

Sets the base texture that the Mesh will use to draw.

---

Vector2 image_size = Vector2(0, 0) 

- void set_image_size(value: Vector2)
- Vector2 get_image_size()

Sets the size of the image, needed for reference.

---

Mesh mesh 

- void set_mesh(value: Mesh)
- Mesh get_mesh()

Sets the mesh used to draw. It must be a mesh using 2D vertices.
# MissingResource

Inherits: Resource < RefCounted < Object

An internal editor class intended for keeping the data of unrecognized resources.

## Description

This is an internal editor class intended for keeping data of resources of unknown type (most likely this type was supplied by an extension that is no longer loaded). It can't be manually instantiated or placed in a scene.

Warning: Ignore missing resources unless you know what you are doing. Existing properties on a missing resource can be freely modified in code, regardless of the type they are intended to be.

## Properties

String | original_class
bool | recording_properties

---

## Property Descriptions

String original_class 

- void set_original_class(value: String)
- String get_original_class()

The name of the class this resource was supposed to be (see Object.get_class()).

---

bool recording_properties 

- void set_recording_properties(value: bool)
- bool is_recording_properties()

If set to true, allows new properties to be added on top of the existing ones with Object.set().
# MultiMesh

Inherits: Resource < RefCounted < Object

Provides high-performance drawing of a mesh multiple times using GPU instancing.

## Description

MultiMesh provides low-level mesh instancing. Drawing thousands of MeshInstance3D nodes can be slow, since each object is submitted to the GPU then drawn individually.

MultiMesh is much faster as it can draw thousands of instances with a single draw call, resulting in less API overhead.

As a drawback, if the instances are too far away from each other, performance may be reduced as every single instance will always render (they are spatially indexed as one, for the whole object).

Since instances may have any behavior, the AABB used for visibility must be provided by the user.

Note: A MultiMesh is a single object, therefore the same maximum lights per object restriction applies. This means, that once the maximum lights are consumed by one or more instances, the rest of the MultiMesh instances will not receive any lighting.

Note: Blend Shapes will be ignored if used in a MultiMesh.

## Tutorials

- Using MultiMeshInstance
- Optimization using MultiMeshes
- Animating thousands of fish with MultiMeshInstance

## Properties

PackedFloat32Array | buffer | PackedFloat32Array()
PackedColorArray | color_array |
AABB | custom_aabb | AABB(0, 0, 0, 0, 0, 0)
PackedColorArray | custom_data_array |
int | instance_count | 0
Mesh | mesh |
PhysicsInterpolationQuality | physics_interpolation_quality | 0
PackedVector2Array | transform_2d_array |
PackedVector3Array | transform_array |
TransformFormat | transform_format | 0
bool | use_colors | false
bool | use_custom_data | false
int | visible_instance_count | -1

## Methods

AABB | get_aabb() const
Color | get_instance_color(instance: int) const
Color | get_instance_custom_data(instance: int) const
Transform3D | get_instance_transform(instance: int) const
Transform2D | get_instance_transform_2d(instance: int) const
void | reset_instance_physics_interpolation(instance: int)
void | reset_instances_physics_interpolation()
void | set_buffer_interpolated(buffer_curr: PackedFloat32Array, buffer_prev: PackedFloat32Array)
void | set_instance_color(instance: int, color: Color)
void | set_instance_custom_data(instance: int, custom_data: Color)
void | set_instance_transform(instance: int, transform: Transform3D)
void | set_instance_transform_2d(instance: int, transform: Transform2D)

---

## Enumerations

enum TransformFormat
TransformFormat TRANSFORM_2D = 0

Use this when using 2D transforms.

TransformFormat TRANSFORM_3D = 1

Use this when using 3D transforms.

---

enum PhysicsInterpolationQuality
PhysicsInterpolationQuality INTERP_QUALITY_FAST = 0

Always interpolate using Basis lerping, which can produce warping artifacts in some situations.

PhysicsInterpolationQuality INTERP_QUALITY_HIGH = 1

Attempt to interpolate using Basis slerping (spherical linear interpolation) where possible, otherwise fall back to lerping.

---

## Property Descriptions

PackedFloat32Array buffer = PackedFloat32Array() 

- void set_buffer(value: PackedFloat32Array)
- PackedFloat32Array get_buffer()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat32Array for more details.

---

PackedColorArray color_array 

Deprecated: Accessing this property is very slow. Use set_instance_color() and get_instance_color() instead.

Array containing each Color used by all instances of this mesh.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedColorArray for more details.

---

AABB custom_aabb = AABB(0, 0, 0, 0, 0, 0) 

- void set_custom_aabb(value: AABB)
- AABB get_custom_aabb()

Custom AABB for this MultiMesh resource. Setting this manually prevents costly runtime AABB recalculations.

---

PackedColorArray custom_data_array 

Deprecated: Accessing this property is very slow. Use set_instance_custom_data() and get_instance_custom_data() instead.

Array containing each custom data value used by all instances of this mesh, as a PackedColorArray.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedColorArray for more details.

---

int instance_count = 0 

- void set_instance_count(value: int)
- int get_instance_count()

Number of instances that will get drawn. This clears and (re)sizes the buffers. Setting data format or flags afterwards will have no effect.

By default, all instances are drawn but you can limit this with visible_instance_count.

---

Mesh mesh 

- void set_mesh(value: Mesh)
- Mesh get_mesh()

Mesh resource to be instanced.

The looks of the individual instances can be modified using set_instance_color() and set_instance_custom_data().

---

PhysicsInterpolationQuality physics_interpolation_quality = 0 

- void set_physics_interpolation_quality(value: PhysicsInterpolationQuality)
- PhysicsInterpolationQuality get_physics_interpolation_quality()

Choose whether to use an interpolation method that favors speed or quality.

When using low physics tick rates (typically below 20) or high rates of object rotation, you may get better results from the high quality setting.

Note: Fast quality does not equate to low quality. Except in the special cases mentioned above, the quality should be comparable to high quality.

---

PackedVector2Array transform_2d_array 

Deprecated: Accessing this property is very slow. Use set_instance_transform_2d() and get_instance_transform_2d() instead.

Array containing each Transform2D value used by all instances of this mesh, as a PackedVector2Array. Each transform is divided into 3 Vector2 values corresponding to the transforms' x, y, and origin.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

PackedVector3Array transform_array 

Deprecated: Accessing this property is very slow. Use set_instance_transform() and get_instance_transform() instead.

Array containing each Transform3D value used by all instances of this mesh, as a PackedVector3Array. Each transform is divided into 4 Vector3 values corresponding to the transforms' x, y, z, and origin.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector3Array for more details.

---

TransformFormat transform_format = 0 

- void set_transform_format(value: TransformFormat)
- TransformFormat get_transform_format()

Format of transform used to transform mesh, either 2D or 3D.

---

bool use_colors = false 

- void set_use_colors(value: bool)
- bool is_using_colors()

If true, the MultiMesh will use color data (see set_instance_color()). Can only be set when instance_count is 0 or less. This means that you need to call this method before setting the instance count, or temporarily reset it to 0.

---

bool use_custom_data = false 

- void set_use_custom_data(value: bool)
- bool is_using_custom_data()

If true, the MultiMesh will use custom data (see set_instance_custom_data()). Can only be set when instance_count is 0 or less. This means that you need to call this method before setting the instance count, or temporarily reset it to 0.

---

int visible_instance_count = -1 

- void set_visible_instance_count(value: int)
- int get_visible_instance_count()

Limits the number of instances drawn, -1 draws all instances. Changing this does not change the sizes of the buffers.

---

## Method Descriptions

AABB get_aabb() const 

Returns the visibility axis-aligned bounding box in local space.

---

Color get_instance_color(instance: int) const 

Gets a specific instance's color multiplier.

---

Color get_instance_custom_data(instance: int) const 

Returns the custom data that has been set for a specific instance.

---

Transform3D get_instance_transform(instance: int) const 

Returns the Transform3D of a specific instance.

---

Transform2D get_instance_transform_2d(instance: int) const 

Returns the Transform2D of a specific instance.

---

void reset_instance_physics_interpolation(instance: int) 

When using physics interpolation, this function allows you to prevent interpolation on an instance in the current physics tick.

This allows you to move instances instantaneously, and should usually be used when initially placing an instance such as a bullet to prevent graphical glitches.

---

void reset_instances_physics_interpolation() 

When using physics interpolation, this function allows you to prevent interpolation for all instances in the current physics tick.

This allows you to move all instances instantaneously, and should usually be used when initially placing instances to prevent graphical glitches.

---

void set_buffer_interpolated(buffer_curr: PackedFloat32Array, buffer_prev: PackedFloat32Array) 

An alternative to setting the buffer property, which can be used with physics interpolation. This method takes two arrays, and can set the data for the current and previous tick in one go. The renderer will automatically interpolate the data at each frame.

This is useful for situations where the order of instances may change from physics tick to tick, such as particle systems.

When the order of instances is coherent, the simpler alternative of setting buffer can still be used with interpolation.

---

void set_instance_color(instance: int, color: Color) 

Sets the color of a specific instance by multiplying the mesh's existing vertex colors. This allows for different color tinting per instance.

Note: Each component is stored in 32 bits in the Forward+ and Mobile rendering methods, but is packed into 16 bits in the Compatibility rendering method.

For the color to take effect, ensure that use_colors is true on the MultiMesh and BaseMaterial3D.vertex_color_use_as_albedo is true on the material. If you intend to set an absolute color instead of tinting, make sure the material's albedo color is set to pure white (Color(1, 1, 1)).

---

void set_instance_custom_data(instance: int, custom_data: Color) 

Sets custom data for a specific instance. custom_data is a Color type only to contain 4 floating-point numbers.

Note: Each number is stored in 32 bits in the Forward+ and Mobile rendering methods, but is packed into 16 bits in the Compatibility rendering method.

For the custom data to be used, ensure that use_custom_data is true.

This custom instance data has to be manually accessed in your custom shader using INSTANCE_CUSTOM.

---

void set_instance_transform(instance: int, transform: Transform3D) 

Sets the Transform3D for a specific instance.

---

void set_instance_transform_2d(instance: int, transform: Transform2D) 

Sets the Transform2D for a specific instance.
# NavigationMesh

Experimental: This class may be changed or removed in future versions.

Inherits: Resource < RefCounted < Object

A navigation mesh that defines traversable areas and obstacles.

## Description

A navigation mesh is a collection of polygons that define which areas of an environment are traversable to aid agents in pathfinding through complicated spaces.

## Tutorials

- Using NavigationMeshes
- 3D Navigation Demo [https://godotengine.org/asset-library/asset/2743]

## Properties

float | agent_height | 1.5
float | agent_max_climb | 0.25
float | agent_max_slope | 45.0
float | agent_radius | 0.5
float | border_size | 0.0
float | cell_height | 0.25
float | cell_size | 0.25
float | detail_sample_distance | 6.0
float | detail_sample_max_error | 1.0
float | edge_max_error | 1.3
float | edge_max_length | 0.0
AABB | filter_baking_aabb | AABB(0, 0, 0, 0, 0, 0)
Vector3 | filter_baking_aabb_offset | Vector3(0, 0, 0)
bool | filter_ledge_spans | false
bool | filter_low_hanging_obstacles | false
bool | filter_walkable_low_height_spans | false
int | geometry_collision_mask | 4294967295
ParsedGeometryType | geometry_parsed_geometry_type | 2
SourceGeometryMode | geometry_source_geometry_mode | 0
StringName | geometry_source_group_name | &"navigation_mesh_source_group"
float | region_merge_size | 20.0
float | region_min_size | 2.0
SamplePartitionType | sample_partition_type | 0
float | vertices_per_polygon | 6.0

## Methods

void | add_polygon(polygon: PackedInt32Array)
void | clear()
void | clear_polygons()
void | create_from_mesh(mesh: Mesh)
bool | get_collision_mask_value(layer_number: int) const
PackedInt32Array | get_polygon(idx: int)
int | get_polygon_count() const
PackedVector3Array | get_vertices() const
void | set_collision_mask_value(layer_number: int, value: bool)
void | set_vertices(vertices: PackedVector3Array)

---

## Enumerations

enum SamplePartitionType
SamplePartitionType SAMPLE_PARTITION_WATERSHED = 0

Watershed partitioning. Generally the best choice if you precompute the navigation mesh, use this if you have large open areas.

SamplePartitionType SAMPLE_PARTITION_MONOTONE = 1

Monotone partitioning. Use this if you want fast navigation mesh generation.

SamplePartitionType SAMPLE_PARTITION_LAYERS = 2

Layer partitioning. Good choice to use for tiled navigation mesh with medium and small sized tiles.

SamplePartitionType SAMPLE_PARTITION_MAX = 3

Represents the size of the SamplePartitionType enum.

---

enum ParsedGeometryType
ParsedGeometryType PARSED_GEOMETRY_MESH_INSTANCES = 0

Parses mesh instances as geometry. This includes MeshInstance3D, CSGShape3D, and GridMap nodes.

ParsedGeometryType PARSED_GEOMETRY_STATIC_COLLIDERS = 1

Parses StaticBody3D colliders as geometry. The collider should be in any of the layers specified by geometry_collision_mask.

ParsedGeometryType PARSED_GEOMETRY_BOTH = 2

Both PARSED_GEOMETRY_MESH_INSTANCES and PARSED_GEOMETRY_STATIC_COLLIDERS.

ParsedGeometryType PARSED_GEOMETRY_MAX = 3

Represents the size of the ParsedGeometryType enum.

---

enum SourceGeometryMode
SourceGeometryMode SOURCE_GEOMETRY_ROOT_NODE_CHILDREN = 0

Scans the child nodes of the root node recursively for geometry.

SourceGeometryMode SOURCE_GEOMETRY_GROUPS_WITH_CHILDREN = 1

Scans nodes in a group and their child nodes recursively for geometry. The group is specified by geometry_source_group_name.

SourceGeometryMode SOURCE_GEOMETRY_GROUPS_EXPLICIT = 2

Uses nodes in a group for geometry. The group is specified by geometry_source_group_name.

SourceGeometryMode SOURCE_GEOMETRY_MAX = 3

Represents the size of the SourceGeometryMode enum.

---

## Property Descriptions

float agent_height = 1.5 

- void set_agent_height(value: float)
- float get_agent_height()

The minimum floor to ceiling height that will still allow the floor area to be considered walkable.

Note: While baking, this value will be rounded up to the nearest multiple of cell_height.

---

float agent_max_climb = 0.25 

- void set_agent_max_climb(value: float)
- float get_agent_max_climb()

The minimum ledge height that is considered to still be traversable.

Note: While baking, this value will be rounded down to the nearest multiple of cell_height.

---

float agent_max_slope = 45.0 

- void set_agent_max_slope(value: float)
- float get_agent_max_slope()

The maximum slope that is considered walkable, in degrees.

---

float agent_radius = 0.5 

- void set_agent_radius(value: float)
- float get_agent_radius()

The distance to erode/shrink the walkable area of the heightfield away from obstructions.

Note: While baking, this value will be rounded up to the nearest multiple of cell_size.

Note: The radius must be equal or higher than 0.0. If the radius is 0.0, it won't be possible to fix invalid outline overlaps and other precision errors during the baking process. As a result, some obstacles may be excluded incorrectly from the final navigation mesh, or may delete the navigation mesh's polygons.

---

float border_size = 0.0 

- void set_border_size(value: float)
- float get_border_size()

The size of the non-navigable border around the bake bounding area.

In conjunction with the filter_baking_aabb and a edge_max_error value at 1.0 or below the border size can be used to bake tile aligned navigation meshes without the tile edges being shrunk by agent_radius.

Note: If this value is not 0.0, it will be rounded up to the nearest multiple of cell_size during baking.

---

float cell_height = 0.25 

- void set_cell_height(value: float)
- float get_cell_height()

The cell height used to rasterize the navigation mesh vertices on the Y axis. Must match with the cell height on the navigation map.

---

float cell_size = 0.25 

- void set_cell_size(value: float)
- float get_cell_size()

The cell size used to rasterize the navigation mesh vertices on the XZ plane. Must match with the cell size on the navigation map.

---

float detail_sample_distance = 6.0 

- void set_detail_sample_distance(value: float)
- float get_detail_sample_distance()

The sampling distance to use when generating the detail mesh, in cell unit.

---

float detail_sample_max_error = 1.0 

- void set_detail_sample_max_error(value: float)
- float get_detail_sample_max_error()

The maximum distance the detail mesh surface should deviate from heightfield, in cell unit.

---

float edge_max_error = 1.3 

- void set_edge_max_error(value: float)
- float get_edge_max_error()

The maximum distance a simplified contour's border edges should deviate the original raw contour.

---

float edge_max_length = 0.0 

- void set_edge_max_length(value: float)
- float get_edge_max_length()

The maximum allowed length for contour edges along the border of the mesh. A value of 0.0 disables this feature.

Note: While baking, this value will be rounded up to the nearest multiple of cell_size.

---

AABB filter_baking_aabb = AABB(0, 0, 0, 0, 0, 0) 

- void set_filter_baking_aabb(value: AABB)
- AABB get_filter_baking_aabb()

If the baking AABB has a volume the navigation mesh baking will be restricted to its enclosing area.

---

Vector3 filter_baking_aabb_offset = Vector3(0, 0, 0) 

- void set_filter_baking_aabb_offset(value: Vector3)
- Vector3 get_filter_baking_aabb_offset()

The position offset applied to the filter_baking_aabb AABB.

---

bool filter_ledge_spans = false 

- void set_filter_ledge_spans(value: bool)
- bool get_filter_ledge_spans()

If true, marks spans that are ledges as non-walkable.

---

bool filter_low_hanging_obstacles = false 

- void set_filter_low_hanging_obstacles(value: bool)
- bool get_filter_low_hanging_obstacles()

If true, marks non-walkable spans as walkable if their maximum is within agent_max_climb of a walkable neighbor.

---

bool filter_walkable_low_height_spans = false 

- void set_filter_walkable_low_height_spans(value: bool)
- bool get_filter_walkable_low_height_spans()

If true, marks walkable spans as not walkable if the clearance above the span is less than agent_height.

---

int geometry_collision_mask = 4294967295 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers to scan for static colliders.

Only used when geometry_parsed_geometry_type is PARSED_GEOMETRY_STATIC_COLLIDERS or PARSED_GEOMETRY_BOTH.

---

ParsedGeometryType geometry_parsed_geometry_type = 2 

- void set_parsed_geometry_type(value: ParsedGeometryType)
- ParsedGeometryType get_parsed_geometry_type()

Determines which type of nodes will be parsed as geometry.

---

SourceGeometryMode geometry_source_geometry_mode = 0 

- void set_source_geometry_mode(value: SourceGeometryMode)
- SourceGeometryMode get_source_geometry_mode()

The source of the geometry used when baking.

---

StringName geometry_source_group_name = &"navigation_mesh_source_group" 

- void set_source_group_name(value: StringName)
- StringName get_source_group_name()

The name of the group to scan for geometry.

Only used when geometry_source_geometry_mode is SOURCE_GEOMETRY_GROUPS_WITH_CHILDREN or SOURCE_GEOMETRY_GROUPS_EXPLICIT.

---

float region_merge_size = 20.0 

- void set_region_merge_size(value: float)
- float get_region_merge_size()

Any regions with a size smaller than this will be merged with larger regions if possible.

Note: This value will be squared to calculate the number of cells. For example, a value of 20 will set the number of cells to 400.

---

float region_min_size = 2.0 

- void set_region_min_size(value: float)
- float get_region_min_size()

The minimum size of a region for it to be created.

Note: This value will be squared to calculate the minimum number of cells allowed to form isolated island areas. For example, a value of 8 will set the number of cells to 64.

---

SamplePartitionType sample_partition_type = 0 

- void set_sample_partition_type(value: SamplePartitionType)
- SamplePartitionType get_sample_partition_type()

Partitioning algorithm for creating the navigation mesh polys.

---

float vertices_per_polygon = 6.0 

- void set_vertices_per_polygon(value: float)
- float get_vertices_per_polygon()

The maximum number of vertices allowed for polygons generated during the contour to polygon conversion process.

---

## Method Descriptions

void add_polygon(polygon: PackedInt32Array) 

Adds a polygon using the indices of the vertices you get when calling get_vertices().

---

void clear() 

Clears the internal arrays for vertices and polygon indices.

---

void clear_polygons() 

Clears the array of polygons, but it doesn't clear the array of vertices.

---

void create_from_mesh(mesh: Mesh) 

Initializes the navigation mesh by setting the vertices and indices according to a Mesh.

Note: The given mesh must be of type Mesh.PRIMITIVE_TRIANGLES and have an index array.

---

bool get_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the geometry_collision_mask is enabled, given a layer_number between 1 and 32.

---

PackedInt32Array get_polygon(idx: int) 

Returns a PackedInt32Array containing the indices of the vertices of a created polygon.

---

int get_polygon_count() const 

Returns the number of polygons in the navigation mesh.

---

PackedVector3Array get_vertices() const 

Returns a PackedVector3Array containing all the vertices being used to create the polygons.

---

void set_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the geometry_collision_mask, given a layer_number between 1 and 32.

---

void set_vertices(vertices: PackedVector3Array) 

Sets the vertices that can be then indexed to create polygons with the add_polygon() method.
# NavigationMeshSourceGeometryData2D

Experimental: This class may be changed or removed in future versions.

Inherits: Resource < RefCounted < Object

Container for parsed source geometry data used in navigation mesh baking.

## Description

Container for parsed source geometry data used in navigation mesh baking.

## Methods

void | add_obstruction_outline(shape_outline: PackedVector2Array)
void | add_projected_obstruction(vertices: PackedVector2Array, carve: bool)
void | add_traversable_outline(shape_outline: PackedVector2Array)
void | append_obstruction_outlines(obstruction_outlines: Array[PackedVector2Array])
void | append_traversable_outlines(traversable_outlines: Array[PackedVector2Array])
void | clear()
void | clear_projected_obstructions()
Rect2 | get_bounds()
Array[PackedVector2Array] | get_obstruction_outlines() const
Array | get_projected_obstructions() const
Array[PackedVector2Array] | get_traversable_outlines() const
bool | has_data()
void | merge(other_geometry: NavigationMeshSourceGeometryData2D)
void | set_obstruction_outlines(obstruction_outlines: Array[PackedVector2Array])
void | set_projected_obstructions(projected_obstructions: Array)
void | set_traversable_outlines(traversable_outlines: Array[PackedVector2Array])

---

## Method Descriptions

void add_obstruction_outline(shape_outline: PackedVector2Array) 

Adds the outline points of a shape as obstructed area.

---

void add_projected_obstruction(vertices: PackedVector2Array, carve: bool) 

Adds a projected obstruction shape to the source geometry. If carve is true the carved shape will not be affected by additional offsets (e.g. agent radius) of the navigation mesh baking process.

---

void add_traversable_outline(shape_outline: PackedVector2Array) 

Adds the outline points of a shape as traversable area.

---

void append_obstruction_outlines(obstruction_outlines: Array[PackedVector2Array]) 

Appends another array of obstruction_outlines at the end of the existing obstruction outlines array.

---

void append_traversable_outlines(traversable_outlines: Array[PackedVector2Array]) 

Appends another array of traversable_outlines at the end of the existing traversable outlines array.

---

void clear() 

Clears the internal data.

---

void clear_projected_obstructions() 

Clears all projected obstructions.

---

Rect2 get_bounds() 

Returns an axis-aligned bounding box that covers all the stored geometry data. The bounds are calculated when calling this function with the result cached until further geometry changes are made.

---

Array[PackedVector2Array] get_obstruction_outlines() const 

Returns all the obstructed area outlines arrays.

---

Array get_projected_obstructions() const 

Returns the projected obstructions as an Array of dictionaries. Each Dictionary contains the following entries:

- vertices - A PackedFloat32Array that defines the outline points of the projected shape.
- carve - A bool that defines how the projected shape affects the navigation mesh baking. If true the projected shape will not be affected by addition offsets, e.g. agent radius.

---

Array[PackedVector2Array] get_traversable_outlines() const 

Returns all the traversable area outlines arrays.

---

bool has_data() 

Returns true when parsed source geometry data exists.

---

void merge(other_geometry: NavigationMeshSourceGeometryData2D) 

Adds the geometry data of another NavigationMeshSourceGeometryData2D to the navigation mesh baking data.

---

void set_obstruction_outlines(obstruction_outlines: Array[PackedVector2Array]) 

Sets all the obstructed area outlines arrays.

---

void set_projected_obstructions(projected_obstructions: Array) 

Sets the projected obstructions with an Array of Dictionaries with the following key value pairs:

```
"vertices" : PackedFloat32Array
"carve" : bool
```

---

void set_traversable_outlines(traversable_outlines: Array[PackedVector2Array]) 

Sets all the traversable area outlines arrays.
# NavigationMeshSourceGeometryData3D

Experimental: This class may be changed or removed in future versions.

Inherits: Resource < RefCounted < Object

Container for parsed source geometry data used in navigation mesh baking.

## Description

Container for parsed source geometry data used in navigation mesh baking.

## Methods

void | add_faces(faces: PackedVector3Array, xform: Transform3D)
void | add_mesh(mesh: Mesh, xform: Transform3D)
void | add_mesh_array(mesh_array: Array, xform: Transform3D)
void | add_projected_obstruction(vertices: PackedVector3Array, elevation: float, height: float, carve: bool)
void | append_arrays(vertices: PackedFloat32Array, indices: PackedInt32Array)
void | clear()
void | clear_projected_obstructions()
AABB | get_bounds()
PackedInt32Array | get_indices() const
Array | get_projected_obstructions() const
PackedFloat32Array | get_vertices() const
bool | has_data()
void | merge(other_geometry: NavigationMeshSourceGeometryData3D)
void | set_indices(indices: PackedInt32Array)
void | set_projected_obstructions(projected_obstructions: Array)
void | set_vertices(vertices: PackedFloat32Array)

---

## Method Descriptions

void add_faces(faces: PackedVector3Array, xform: Transform3D) 

Adds an array of vertex positions to the geometry data for navigation mesh baking to form triangulated faces. For each face the array must have three vertex positions in clockwise winding order. Since NavigationMesh resources have no transform, all vertex positions need to be offset by the node's transform using xform.

---

void add_mesh(mesh: Mesh, xform: Transform3D) 

Adds the geometry data of a Mesh resource to the navigation mesh baking data. The mesh must have valid triangulated mesh data to be considered. Since NavigationMesh resources have no transform, all vertex positions need to be offset by the node's transform using xform.

---

void add_mesh_array(mesh_array: Array, xform: Transform3D) 

Adds an Array the size of Mesh.ARRAY_MAX and with vertices at index Mesh.ARRAY_VERTEX and indices at index Mesh.ARRAY_INDEX to the navigation mesh baking data. The array must have valid triangulated mesh data to be considered. Since NavigationMesh resources have no transform, all vertex positions need to be offset by the node's transform using xform.

---

void add_projected_obstruction(vertices: PackedVector3Array, elevation: float, height: float, carve: bool) 

Adds a projected obstruction shape to the source geometry. The vertices are considered projected on an xz-axes plane, placed at the global y-axis elevation and extruded by height. If carve is true the carved shape will not be affected by additional offsets (e.g. agent radius) of the navigation mesh baking process.

---

void append_arrays(vertices: PackedFloat32Array, indices: PackedInt32Array) 

Appends arrays of vertices and indices at the end of the existing arrays. Adds the existing index as an offset to the appended indices.

---

void clear() 

Clears the internal data.

---

void clear_projected_obstructions() 

Clears all projected obstructions.

---

AABB get_bounds() 

Returns an axis-aligned bounding box that covers all the stored geometry data. The bounds are calculated when calling this function with the result cached until further geometry changes are made.

---

PackedInt32Array get_indices() const 

Returns the parsed source geometry data indices array.

---

Array get_projected_obstructions() const 

Returns the projected obstructions as an Array of dictionaries. Each Dictionary contains the following entries:

- vertices - A PackedFloat32Array that defines the outline points of the projected shape.
- elevation - A float that defines the projected shape placement on the y-axis.
- height - A float that defines how much the projected shape is extruded along the y-axis.
- carve - A bool that defines how the obstacle affects the navigation mesh baking. If true the projected shape will not be affected by addition offsets, e.g. agent radius.

---

PackedFloat32Array get_vertices() const 

Returns the parsed source geometry data vertices array.

---

bool has_data() 

Returns true when parsed source geometry data exists.

---

void merge(other_geometry: NavigationMeshSourceGeometryData3D) 

Adds the geometry data of another NavigationMeshSourceGeometryData3D to the navigation mesh baking data.

---

void set_indices(indices: PackedInt32Array) 

Sets the parsed source geometry data indices. The indices need to be matched with appropriated vertices.

Warning: Inappropriate data can crash the baking process of the involved third-party libraries.

---

void set_projected_obstructions(projected_obstructions: Array) 

Sets the projected obstructions with an Array of Dictionaries with the following key value pairs:

```
"vertices" : PackedFloat32Array
"elevation" : float
"height" : float
"carve" : bool
```

---

void set_vertices(vertices: PackedFloat32Array) 

Sets the parsed source geometry data vertices. The vertices need to be matched with appropriated indices.

Warning: Inappropriate data can crash the baking process of the involved third-party libraries.
# NavigationPolygon

Experimental: This class may be changed or removed in future versions.

Inherits: Resource < RefCounted < Object

A 2D navigation mesh that describes a traversable surface for pathfinding.

## Description

A navigation mesh can be created either by baking it with the help of the NavigationServer2D, or by adding vertices and convex polygon indices arrays manually.

To bake a navigation mesh at least one outline needs to be added that defines the outer bounds of the baked area.

```
var new_navigation_mesh = NavigationPolygon.new()
var bounding_outline = PackedVector2Array([Vector2(0, 0), Vector2(0, 50), Vector2(50, 50), Vector2(50, 0)])
new_navigation_mesh.add_outline(bounding_outline)
NavigationServer2D.bake_from_source_geometry_data(new_navigation_mesh, NavigationMeshSourceGeometryData2D.new());
$NavigationRegion2D.navigation_polygon = new_navigation_mesh
```

```
var newNavigationMesh = new NavigationPolygon();
Vector2[] boundingOutline = [new Vector2(0, 0), new Vector2(0, 50), new Vector2(50, 50), new Vector2(50, 0)];
newNavigationMesh.AddOutline(boundingOutline);
NavigationServer2D.BakeFromSourceGeometryData(newNavigationMesh, new NavigationMeshSourceGeometryData2D());
GetNode("NavigationRegion2D").NavigationPolygon = newNavigationMesh;
```

Adding vertices and polygon indices manually.

```
var new_navigation_mesh = NavigationPolygon.new()
var new_vertices = PackedVector2Array([Vector2(0, 0), Vector2(0, 50), Vector2(50, 50), Vector2(50, 0)])
new_navigation_mesh.vertices = new_vertices
var new_polygon_indices = PackedInt32Array([0, 1, 2, 3])
new_navigation_mesh.add_polygon(new_polygon_indices)
$NavigationRegion2D.navigation_polygon = new_navigation_mesh
```

```
var newNavigationMesh = new NavigationPolygon();
Vector2[] newVertices = [new Vector2(0, 0), new Vector2(0, 50), new Vector2(50, 50), new Vector2(50, 0)];
newNavigationMesh.Vertices = newVertices;
int[] newPolygonIndices = [0, 1, 2, 3];
newNavigationMesh.AddPolygon(newPolygonIndices);
GetNode("NavigationRegion2D").NavigationPolygon = newNavigationMesh;
```

## Tutorials

- Using NavigationMeshes
- Navigation Polygon 2D Demo [https://godotengine.org/asset-library/asset/2722]

## Properties

float | agent_radius | 10.0
Rect2 | baking_rect | Rect2(0, 0, 0, 0)
Vector2 | baking_rect_offset | Vector2(0, 0)
float | border_size | 0.0
float | cell_size | 1.0
int | parsed_collision_mask | 4294967295
ParsedGeometryType | parsed_geometry_type | 2
SamplePartitionType | sample_partition_type | 0
StringName | source_geometry_group_name | &"navigation_polygon_source_geometry_group"
SourceGeometryMode | source_geometry_mode | 0

## Methods

void | add_outline(outline: PackedVector2Array)
void | add_outline_at_index(outline: PackedVector2Array, index: int)
void | add_polygon(polygon: PackedInt32Array)
void | clear()
void | clear_outlines()
void | clear_polygons()
NavigationMesh | get_navigation_mesh()
PackedVector2Array | get_outline(idx: int) const
int | get_outline_count() const
bool | get_parsed_collision_mask_value(layer_number: int) const
PackedInt32Array | get_polygon(idx: int)
int | get_polygon_count() const
PackedVector2Array | get_vertices() const
void | make_polygons_from_outlines()
void | remove_outline(idx: int)
void | set_outline(idx: int, outline: PackedVector2Array)
void | set_parsed_collision_mask_value(layer_number: int, value: bool)
void | set_vertices(vertices: PackedVector2Array)

---

## Enumerations

enum SamplePartitionType
SamplePartitionType SAMPLE_PARTITION_CONVEX_PARTITION = 0

Convex partitioning that results in a navigation mesh with convex polygons.

SamplePartitionType SAMPLE_PARTITION_TRIANGULATE = 1

Triangulation partitioning that results in a navigation mesh with triangle polygons.

SamplePartitionType SAMPLE_PARTITION_MAX = 2

Represents the size of the SamplePartitionType enum.

---

enum ParsedGeometryType
ParsedGeometryType PARSED_GEOMETRY_MESH_INSTANCES = 0

Parses mesh instances as obstruction geometry. This includes Polygon2D, MeshInstance2D, MultiMeshInstance2D, and TileMap nodes.

Meshes are only parsed when they use a 2D vertices surface format.

ParsedGeometryType PARSED_GEOMETRY_STATIC_COLLIDERS = 1

Parses StaticBody2D and TileMap colliders as obstruction geometry. The collider should be in any of the layers specified by parsed_collision_mask.

ParsedGeometryType PARSED_GEOMETRY_BOTH = 2

Both PARSED_GEOMETRY_MESH_INSTANCES and PARSED_GEOMETRY_STATIC_COLLIDERS.

ParsedGeometryType PARSED_GEOMETRY_MAX = 3

Represents the size of the ParsedGeometryType enum.

---

enum SourceGeometryMode
SourceGeometryMode SOURCE_GEOMETRY_ROOT_NODE_CHILDREN = 0

Scans the child nodes of the root node recursively for geometry.

SourceGeometryMode SOURCE_GEOMETRY_GROUPS_WITH_CHILDREN = 1

Scans nodes in a group and their child nodes recursively for geometry. The group is specified by source_geometry_group_name.

SourceGeometryMode SOURCE_GEOMETRY_GROUPS_EXPLICIT = 2

Uses nodes in a group for geometry. The group is specified by source_geometry_group_name.

SourceGeometryMode SOURCE_GEOMETRY_MAX = 3

Represents the size of the SourceGeometryMode enum.

---

## Property Descriptions

float agent_radius = 10.0 

- void set_agent_radius(value: float)
- float get_agent_radius()

The distance to erode/shrink the walkable surface when baking the navigation mesh.

Note: The radius must be equal or higher than 0.0. If the radius is 0.0, it won't be possible to fix invalid outline overlaps and other precision errors during the baking process. As a result, some obstacles may be excluded incorrectly from the final navigation mesh, or may delete the navigation mesh's polygons.

---

Rect2 baking_rect = Rect2(0, 0, 0, 0) 

- void set_baking_rect(value: Rect2)
- Rect2 get_baking_rect()

If the baking Rect2 has an area the navigation mesh baking will be restricted to its enclosing area.

---

Vector2 baking_rect_offset = Vector2(0, 0) 

- void set_baking_rect_offset(value: Vector2)
- Vector2 get_baking_rect_offset()

The position offset applied to the baking_rect Rect2.

---

float border_size = 0.0 

- void set_border_size(value: float)
- float get_border_size()

The size of the non-navigable border around the bake bounding area defined by the baking_rect Rect2.

In conjunction with the baking_rect the border size can be used to bake tile aligned navigation meshes without the tile edges being shrunk by agent_radius.

---

float cell_size = 1.0 

- void set_cell_size(value: float)
- float get_cell_size()

The cell size used to rasterize the navigation mesh vertices. Must match with the cell size on the navigation map.

---

int parsed_collision_mask = 4294967295 

- void set_parsed_collision_mask(value: int)
- int get_parsed_collision_mask()

The physics layers to scan for static colliders.

Only used when parsed_geometry_type is PARSED_GEOMETRY_STATIC_COLLIDERS or PARSED_GEOMETRY_BOTH.

---

ParsedGeometryType parsed_geometry_type = 2 

- void set_parsed_geometry_type(value: ParsedGeometryType)
- ParsedGeometryType get_parsed_geometry_type()

Determines which type of nodes will be parsed as geometry.

---

SamplePartitionType sample_partition_type = 0 

- void set_sample_partition_type(value: SamplePartitionType)
- SamplePartitionType get_sample_partition_type()

Partitioning algorithm for creating the navigation mesh polys.

---

StringName source_geometry_group_name = &"navigation_polygon_source_geometry_group" 

- void set_source_geometry_group_name(value: StringName)
- StringName get_source_geometry_group_name()

The group name of nodes that should be parsed for baking source geometry.

Only used when source_geometry_mode is SOURCE_GEOMETRY_GROUPS_WITH_CHILDREN or SOURCE_GEOMETRY_GROUPS_EXPLICIT.

---

SourceGeometryMode source_geometry_mode = 0 

- void set_source_geometry_mode(value: SourceGeometryMode)
- SourceGeometryMode get_source_geometry_mode()

The source of the geometry used when baking.

---

## Method Descriptions

void add_outline(outline: PackedVector2Array) 

Appends a PackedVector2Array that contains the vertices of an outline to the internal array that contains all the outlines.

---

void add_outline_at_index(outline: PackedVector2Array, index: int) 

Adds a PackedVector2Array that contains the vertices of an outline to the internal array that contains all the outlines at a fixed position.

---

void add_polygon(polygon: PackedInt32Array) 

Adds a polygon using the indices of the vertices you get when calling get_vertices().

---

void clear() 

Clears the internal arrays for vertices and polygon indices.

---

void clear_outlines() 

Clears the array of the outlines, but it doesn't clear the vertices and the polygons that were created by them.

---

void clear_polygons() 

Clears the array of polygons, but it doesn't clear the array of outlines and vertices.

---

NavigationMesh get_navigation_mesh() 

Returns the NavigationMesh resulting from this navigation polygon. This navigation mesh can be used to update the navigation mesh of a region with the NavigationServer3D.region_set_navigation_mesh() API directly.

---

PackedVector2Array get_outline(idx: int) const 

Returns a PackedVector2Array containing the vertices of an outline that was created in the editor or by script.

---

int get_outline_count() const 

Returns the number of outlines that were created in the editor or by script.

---

bool get_parsed_collision_mask_value(layer_number: int) const 

Returns whether or not the specified layer of the parsed_collision_mask is enabled, given a layer_number between 1 and 32.

---

PackedInt32Array get_polygon(idx: int) 

Returns a PackedInt32Array containing the indices of the vertices of a created polygon.

---

int get_polygon_count() const 

Returns the count of all polygons.

---

PackedVector2Array get_vertices() const 

Returns a PackedVector2Array containing all the vertices being used to create the polygons.

---

void make_polygons_from_outlines() 

Deprecated: Use NavigationServer2D.parse_source_geometry_data() and NavigationServer2D.bake_from_source_geometry_data() instead.

Creates polygons from the outlines added in the editor or by script.

---

void remove_outline(idx: int) 

Removes an outline created in the editor or by script. You have to call make_polygons_from_outlines() for the polygons to update.

---

void set_outline(idx: int, outline: PackedVector2Array) 

Changes an outline created in the editor or by script. You have to call make_polygons_from_outlines() for the polygons to update.

---

void set_parsed_collision_mask_value(layer_number: int, value: bool) 

Based on value, enables or disables the specified layer in the parsed_collision_mask, given a layer_number between 1 and 32.

---

void set_vertices(vertices: PackedVector2Array) 

Sets the vertices that can be then indexed to create polygons with the add_polygon() method.
# Noise

Inherits: Resource < RefCounted < Object

Inherited By: FastNoiseLite

Abstract base class for noise generators.

## Description

This class defines the interface for noise generation libraries to inherit from.

A default get_seamless_image() implementation is provided for libraries that do not provide seamless noise. This function requests a larger image from the get_image() method, reverses the quadrants of the image, then uses the strips of extra width to blend over the seams.

Inheriting noise classes can optionally override this function to provide a more optimal algorithm.

## Methods

Image | get_image(width: int, height: int, invert: bool = false, in_3d_space: bool = false, normalize: bool = true) const
Array[Image] | get_image_3d(width: int, height: int, depth: int, invert: bool = false, normalize: bool = true) const
float | get_noise_1d(x: float) const
float | get_noise_2d(x: float, y: float) const
float | get_noise_2dv(v: Vector2) const
float | get_noise_3d(x: float, y: float, z: float) const
float | get_noise_3dv(v: Vector3) const
Image | get_seamless_image(width: int, height: int, invert: bool = false, in_3d_space: bool = false, skirt: float = 0.1, normalize: bool = true) const
Array[Image] | get_seamless_image_3d(width: int, height: int, depth: int, invert: bool = false, skirt: float = 0.1, normalize: bool = true) const

---

## Method Descriptions

Image get_image(width: int, height: int, invert: bool = false, in_3d_space: bool = false, normalize: bool = true) const 

Returns an Image containing 2D noise values.

Note: With normalize set to false, the default implementation expects the noise generator to return values in the range -1.0 to 1.0.

---

Array[Image] get_image_3d(width: int, height: int, depth: int, invert: bool = false, normalize: bool = true) const 

Returns an Array of Images containing 3D noise values for use with ImageTexture3D.create().

Note: With normalize set to false, the default implementation expects the noise generator to return values in the range -1.0 to 1.0.

---

float get_noise_1d(x: float) const 

Returns the 1D noise value at the given (x) coordinate.

---

float get_noise_2d(x: float, y: float) const 

Returns the 2D noise value at the given position.

---

float get_noise_2dv(v: Vector2) const 

Returns the 2D noise value at the given position.

---

float get_noise_3d(x: float, y: float, z: float) const 

Returns the 3D noise value at the given position.

---

float get_noise_3dv(v: Vector3) const 

Returns the 3D noise value at the given position.

---

Image get_seamless_image(width: int, height: int, invert: bool = false, in_3d_space: bool = false, skirt: float = 0.1, normalize: bool = true) const 

Returns an Image containing seamless 2D noise values.

Note: With normalize set to false, the default implementation expects the noise generator to return values in the range -1.0 to 1.0.

---

Array[Image] get_seamless_image_3d(width: int, height: int, depth: int, invert: bool = false, skirt: float = 0.1, normalize: bool = true) const 

Returns an Array of Images containing seamless 3D noise values for use with ImageTexture3D.create().

Note: With normalize set to false, the default implementation expects the noise generator to return values in the range -1.0 to 1.0.
# NoiseTexture2D

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A 2D texture filled with noise generated by a Noise object.

## Description

Uses the FastNoiseLite library or other noise generators to fill the texture data of your desired size. NoiseTexture2D can also generate normal map textures.

The class uses Threads to generate the texture data internally, so Texture2D.get_image() may return null if the generation process has not completed yet. In that case, you need to wait for the texture to be generated before accessing the image and the generated byte data:

```gdscript
var texture = NoiseTexture2D.new()
texture.noise = FastNoiseLite.new()
await texture.changed
var image = texture.get_image()
var data = image.get_data()
```

## Properties

bool | as_normal_map | false
float | bump_strength | 8.0
Gradient | color_ramp |
bool | generate_mipmaps | true
int | height | 512
bool | in_3d_space | false
bool | invert | false
Noise | noise |
bool | normalize | true
bool | resource_local_to_scene | false (overrides Resource)
bool | seamless | false
float | seamless_blend_skirt | 0.1
int | width | 512

---

## Property Descriptions

bool as_normal_map = false 

- void set_as_normal_map(value: bool)
- bool is_normal_map()

If true, the resulting texture contains a normal map created from the original noise interpreted as a bump map.

---

float bump_strength = 8.0 

- void set_bump_strength(value: float)
- float get_bump_strength()

Strength of the bump maps used in this texture. A higher value will make the bump maps appear larger while a lower value will make them appear softer.

---

Gradient color_ramp 

- void set_color_ramp(value: Gradient)
- Gradient get_color_ramp()

A Gradient which is used to map the luminance of each pixel to a color value.

---

bool generate_mipmaps = true 

- void set_generate_mipmaps(value: bool)
- bool is_generating_mipmaps()

Determines whether mipmaps are generated for this texture. Enabling this results in less texture aliasing in the distance, at the cost of increasing memory usage by roughly 33% and making the noise texture generation take longer.

Note: generate_mipmaps requires mipmap filtering to be enabled on the material using the NoiseTexture2D to have an effect.

---

int height = 512 

- void set_height(value: int)
- int get_height()

Height of the generated texture (in pixels).

---

bool in_3d_space = false 

- void set_in_3d_space(value: bool)
- bool is_in_3d_space()

Determines whether the noise image is calculated in 3D space. May result in reduced contrast.

---

bool invert = false 

- void set_invert(value: bool)
- bool get_invert()

If true, inverts the noise texture. White becomes black, black becomes white.

---

Noise noise 

- void set_noise(value: Noise)
- Noise get_noise()

The instance of the Noise object.

---

bool normalize = true 

- void set_normalize(value: bool)
- bool is_normalized()

If true, the noise image coming from the noise generator is normalized to the range 0.0 to 1.0.

Turning normalization off can affect the contrast and allows you to generate non repeating tileable noise textures.

---

bool seamless = false 

- void set_seamless(value: bool)
- bool get_seamless()

If true, a seamless texture is requested from the Noise resource.

Note: Seamless noise textures may take longer to generate and/or can have a lower contrast compared to non-seamless noise depending on the used Noise resource. This is because some implementations use higher dimensions for generating seamless noise.

Note: The default FastNoiseLite implementation uses the fallback path for seamless generation. If using a width or height lower than the default, you may need to increase seamless_blend_skirt to make seamless blending more effective.

---

float seamless_blend_skirt = 0.1 

- void set_seamless_blend_skirt(value: float)
- float get_seamless_blend_skirt()

Used for the default/fallback implementation of the seamless texture generation. It determines the distance over which the seams are blended. High values may result in less details and contrast. See Noise for further details.

Note: If using a width or height lower than the default, you may need to increase seamless_blend_skirt to make seamless blending more effective.

---

int width = 512 

- void set_width(value: int)
- int get_width()

Width of the generated texture (in pixels).
# NoiseTexture3D

Inherits: Texture3D < Texture < Resource < RefCounted < Object

A 3D texture filled with noise generated by a Noise object.

## Description

Uses the FastNoiseLite library or other noise generators to fill the texture data of your desired size.

The class uses Threads to generate the texture data internally, so Texture3D.get_data() may return null if the generation process has not completed yet. In that case, you need to wait for the texture to be generated before accessing the image:

```gdscript
var texture = NoiseTexture3D.new()
texture.noise = FastNoiseLite.new()
await texture.changed
var data = texture.get_data()
```

## Properties

Gradient | color_ramp |
int | depth | 64
int | height | 64
bool | invert | false
Noise | noise |
bool | normalize | true
bool | seamless | false
float | seamless_blend_skirt | 0.1
int | width | 64

---

## Property Descriptions

Gradient color_ramp 

- void set_color_ramp(value: Gradient)
- Gradient get_color_ramp()

A Gradient which is used to map the luminance of each pixel to a color value.

---

int depth = 64 

- void set_depth(value: int)
- int get_depth()

Depth of the generated texture (in pixels).

---

int height = 64 

- void set_height(value: int)
- int get_height()

Height of the generated texture (in pixels).

---

bool invert = false 

- void set_invert(value: bool)
- bool get_invert()

If true, inverts the noise texture. White becomes black, black becomes white.

---

Noise noise 

- void set_noise(value: Noise)
- Noise get_noise()

The instance of the Noise object.

---

bool normalize = true 

- void set_normalize(value: bool)
- bool is_normalized()

If true, the noise image coming from the noise generator is normalized to the range 0.0 to 1.0.

Turning normalization off can affect the contrast and allows you to generate non repeating tileable noise textures.

---

bool seamless = false 

- void set_seamless(value: bool)
- bool get_seamless()

If true, a seamless texture is requested from the Noise resource.

Note: Seamless noise textures may take longer to generate and/or can have a lower contrast compared to non-seamless noise depending on the used Noise resource. This is because some implementations use higher dimensions for generating seamless noise.

Note: The default FastNoiseLite implementation uses the fallback path for seamless generation. If using a width, height or depth lower than the default, you may need to increase seamless_blend_skirt to make seamless blending more effective.

---

float seamless_blend_skirt = 0.1 

- void set_seamless_blend_skirt(value: float)
- float get_seamless_blend_skirt()

Used for the default/fallback implementation of the seamless texture generation. It determines the distance over which the seams are blended. High values may result in less details and contrast. See Noise for further details.

Note: If using a width, height or depth lower than the default, you may need to increase seamless_blend_skirt to make seamless blending more effective.

---

int width = 64 

- void set_width(value: int)
- int get_width()

Width of the generated texture (in pixels).
# Occluder3D

Inherits: Resource < RefCounted < Object

Inherited By: ArrayOccluder3D, BoxOccluder3D, PolygonOccluder3D, QuadOccluder3D, SphereOccluder3D

Occluder shape resource for use with occlusion culling in OccluderInstance3D.

## Description

Occluder3D stores an occluder shape that can be used by the engine's occlusion culling system.

See OccluderInstance3D's documentation for instructions on setting up occlusion culling.

## Tutorials

- Occlusion culling

## Methods

PackedInt32Array | get_indices() const
PackedVector3Array | get_vertices() const

---

## Method Descriptions

PackedInt32Array get_indices() const 

Returns the occluder shape's vertex indices.

---

PackedVector3Array get_vertices() const 

Returns the occluder shape's vertex positions.
# OccluderPolygon2D

Inherits: Resource < RefCounted < Object

Defines a 2D polygon for LightOccluder2D.

## Description

Editor facility that helps you draw a 2D polygon used as resource for LightOccluder2D.

## Properties

bool | closed | true
CullMode | cull_mode | 0
PackedVector2Array | polygon | PackedVector2Array()

---

## Enumerations

enum CullMode
CullMode CULL_DISABLED = 0

Culling is disabled. See cull_mode.

CullMode CULL_CLOCKWISE = 1

Culling is performed in the clockwise direction. See cull_mode.

CullMode CULL_COUNTER_CLOCKWISE = 2

Culling is performed in the counterclockwise direction. See cull_mode.

---

## Property Descriptions

bool closed = true 

- void set_closed(value: bool)
- bool is_closed()

If true, closes the polygon. A closed OccluderPolygon2D occludes the light coming from any direction. An opened OccluderPolygon2D occludes the light only at its outline's direction.

---

CullMode cull_mode = 0 

- void set_cull_mode(value: CullMode)
- CullMode get_cull_mode()

The culling mode to use.

---

PackedVector2Array polygon = PackedVector2Array() 

- void set_polygon(value: PackedVector2Array)
- PackedVector2Array get_polygon()

A Vector2 array with the index for polygon's vertices positions.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.
# OggPacketSequence

Inherits: Resource < RefCounted < Object

A sequence of Ogg packets.

## Description

A sequence of Ogg packets.

## Properties

PackedInt64Array | granule_positions | PackedInt64Array()
Array[Array] | packet_data | []
float | sampling_rate | 0.0

## Methods

float | get_length() const

---

## Property Descriptions

PackedInt64Array granule_positions = PackedInt64Array() 

- void set_packet_granule_positions(value: PackedInt64Array)
- PackedInt64Array get_packet_granule_positions()

Contains the granule positions for each page in this packet sequence.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt64Array for more details.

---

Array[Array] packet_data = [] 

- void set_packet_data(value: Array[Array])
- Array[Array] get_packet_data()

Contains the raw packets that make up this OggPacketSequence.

---

float sampling_rate = 0.0 

- void set_sampling_rate(value: float)
- float get_sampling_rate()

Holds sample rate information about this sequence. Must be set by another class that actually understands the codec.

---

## Method Descriptions

float get_length() const 

The length of this stream, in seconds.
# OpenXRAction

Inherits: Resource < RefCounted < Object

An OpenXR action.

## Description

This resource defines an OpenXR action. Actions can be used both for inputs (buttons, joysticks, triggers, etc.) and outputs (haptics).

OpenXR performs automatic conversion between action type and input type whenever possible. An analog trigger bound to a boolean action will thus return false if the trigger is depressed and true if pressed fully.

Actions are not directly bound to specific devices, instead OpenXR recognizes a limited number of top level paths that identify devices by usage. We can restrict which devices an action can be bound to by these top level paths. For instance an action that should only be used for hand held controllers can have the top level paths "/user/hand/left" and "/user/hand/right" associated with them. See the reserved path section in the OpenXR specification [https://www.khronos.org/registry/OpenXR/specs/1.0/html/xrspec.html#semantic-path-reserved] for more info on the top level paths.

Note that the name of the resource is used to register the action with.

## Properties

ActionType | action_type | 1
String | localized_name | ""
PackedStringArray | toplevel_paths | PackedStringArray()

---

## Enumerations

enum ActionType
ActionType OPENXR_ACTION_BOOL = 0

This action provides a boolean value.

ActionType OPENXR_ACTION_FLOAT = 1

This action provides a float value between 0.0 and 1.0 for any analog input such as triggers.

ActionType OPENXR_ACTION_VECTOR2 = 2

This action provides a Vector2 value and can be bound to embedded trackpads and joysticks.

ActionType OPENXR_ACTION_POSE = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Property Descriptions

ActionType action_type = 1 

- void set_action_type(value: ActionType)
- ActionType get_action_type()

The type of action.

---

String localized_name = "" 

- void set_localized_name(value: String)
- String get_localized_name()

The localized description of this action.

---

PackedStringArray toplevel_paths = PackedStringArray() 

- void set_toplevel_paths(value: PackedStringArray)
- PackedStringArray get_toplevel_paths()

A collections of toplevel paths to which this action can be bound.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.
# OpenXRActionBindingModifier

Inherits: OpenXRBindingModifier < Resource < RefCounted < Object

Inherited By: OpenXRAnalogThresholdModifier

Binding modifier that applies on individual actions related to an interaction profile.

## Description

Binding modifier that applies on individual actions related to an interaction profile.
# OpenXRActionMap

Inherits: Resource < RefCounted < Object

Collection of OpenXRActionSet and OpenXRInteractionProfile resources for the OpenXR module.

## Description

OpenXR uses an action system similar to Godots Input map system to bind inputs and outputs on various types of XR controllers to named actions. OpenXR specifies more detail on these inputs and outputs than Godot supports.

Another important distinction is that OpenXR offers no control over these bindings. The bindings we register are suggestions, it is up to the XR runtime to offer users the ability to change these bindings. This allows the XR runtime to fill in the gaps if new hardware becomes available.

The action map therefore needs to be loaded at startup and can't be changed afterwards. This resource is a container for the entire action map.

## Properties

Array | action_sets | []
Array | interaction_profiles | []

## Methods

void | add_action_set(action_set: OpenXRActionSet)
void | add_interaction_profile(interaction_profile: OpenXRInteractionProfile)
void | create_default_action_sets()
OpenXRActionSet | find_action_set(name: String) const
OpenXRInteractionProfile | find_interaction_profile(name: String) const
OpenXRActionSet | get_action_set(idx: int) const
int | get_action_set_count() const
OpenXRInteractionProfile | get_interaction_profile(idx: int) const
int | get_interaction_profile_count() const
void | remove_action_set(action_set: OpenXRActionSet)
void | remove_interaction_profile(interaction_profile: OpenXRInteractionProfile)

---

## Property Descriptions

Array action_sets = [] 

- void set_action_sets(value: Array)
- Array get_action_sets()

Collection of OpenXRActionSets that are part of this action map.

---

Array interaction_profiles = [] 

- void set_interaction_profiles(value: Array)
- Array get_interaction_profiles()

Collection of OpenXRInteractionProfiles that are part of this action map.

---

## Method Descriptions

void add_action_set(action_set: OpenXRActionSet) 

Add an action set.

---

void add_interaction_profile(interaction_profile: OpenXRInteractionProfile) 

Add an interaction profile.

---

void create_default_action_sets() 

Setup this action set with our default actions.

---

OpenXRActionSet find_action_set(name: String) const 

Retrieve an action set by name.

---

OpenXRInteractionProfile find_interaction_profile(name: String) const 

Find an interaction profile by its name (path).

---

OpenXRActionSet get_action_set(idx: int) const 

Retrieve the action set at this index.

---

int get_action_set_count() const 

Retrieve the number of actions sets in our action map.

---

OpenXRInteractionProfile get_interaction_profile(idx: int) const 

Get the interaction profile at this index.

---

int get_interaction_profile_count() const 

Retrieve the number of interaction profiles in our action map.

---

void remove_action_set(action_set: OpenXRActionSet) 

Remove an action set.

---

void remove_interaction_profile(interaction_profile: OpenXRInteractionProfile) 

Remove an interaction profile.
# OpenXRActionSet

Inherits: Resource < RefCounted < Object

Collection of OpenXRAction resources that make up an action set.

## Description

Action sets in OpenXR define a collection of actions that can be activated in unison. This allows games to easily change between different states that require different inputs or need to reinterpret inputs. For instance we could have an action set that is active when a menu is open, an action set that is active when the player is freely walking around and an action set that is active when the player is controlling a vehicle.

Action sets can contain the same action with the same name, if such action sets are active at the same time the action set with the highest priority defines which binding is active.

## Properties

Array | actions | []
String | localized_name | ""
int | priority | 0

## Methods

void | add_action(action: OpenXRAction)
int | get_action_count() const
void | remove_action(action: OpenXRAction)

---

## Property Descriptions

Array actions = [] 

- void set_actions(value: Array)
- Array get_actions()

Collection of actions for this action set.

---

String localized_name = "" 

- void set_localized_name(value: String)
- String get_localized_name()

The localized name of this action set.

---

int priority = 0 

- void set_priority(value: int)
- int get_priority()

The priority for this action set.

---

## Method Descriptions

void add_action(action: OpenXRAction) 

Add an action to this action set.

---

int get_action_count() const 

Retrieve the number of actions in our action set.

---

void remove_action(action: OpenXRAction) 

Remove an action from this action set.
# OpenXRAnalogThresholdModifier

Inherits: OpenXRActionBindingModifier < OpenXRBindingModifier < Resource < RefCounted < Object

The analog threshold binding modifier can modify a float input to a boolean input with specified thresholds.

## Description

The analog threshold binding modifier can modify a float input to a boolean input with specified thresholds.

See XR_VALVE_analog_threshold [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_VALVE_analog_threshold] for in-depth details.

## Properties

OpenXRHapticBase | off_haptic |
float | off_threshold | 0.4
OpenXRHapticBase | on_haptic |
float | on_threshold | 0.6

---

## Property Descriptions

OpenXRHapticBase off_haptic 

- void set_off_haptic(value: OpenXRHapticBase)
- OpenXRHapticBase get_off_haptic()

Haptic pulse to emit when the user releases the input.

---

float off_threshold = 0.4 

- void set_off_threshold(value: float)
- float get_off_threshold()

When our input value falls below this, our output becomes false.

---

OpenXRHapticBase on_haptic 

- void set_on_haptic(value: OpenXRHapticBase)
- OpenXRHapticBase get_on_haptic()

Haptic pulse to emit when the user presses the input.

---

float on_threshold = 0.6 

- void set_on_threshold(value: float)
- float get_on_threshold()

When our input value is equal or larger than this value, our output becomes true. It stays true until it falls under the off_threshold value.
# OpenXRBindingModifier

Inherits: Resource < RefCounted < Object

Inherited By: OpenXRActionBindingModifier, OpenXRIPBindingModifier

Binding modifier base class.

## Description

Binding modifier base class. Subclasses implement various modifiers that alter how an OpenXR runtime processes inputs.

## Methods

String | _get_description() virtual required const
PackedByteArray | _get_ip_modification() virtual required

---

## Method Descriptions

String _get_description() virtual required const 

Return the description of this class that is used for the title bar of the binding modifier editor.

---

PackedByteArray _get_ip_modification() virtual required 

Returns the data that is sent to OpenXR when submitting the suggested interacting bindings this modifier is a part of.

Note: This must be data compatible with an XrBindingModificationBaseHeaderKHR structure.
# OpenXRDpadBindingModifier

Inherits: OpenXRIPBindingModifier < OpenXRBindingModifier < Resource < RefCounted < Object

The DPad binding modifier converts an axis input to a dpad output.

## Description

The DPad binding modifier converts an axis input to a dpad output, emulating a DPad. New input paths for each dpad direction will be added to the interaction profile. When bound to actions the DPad emulation will be activated. You should not combine dpad inputs with normal inputs in the same action set for the same control, this will result in an error being returned when suggested bindings are submitted to OpenXR.

See XR_EXT_dpad_binding [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_EXT_dpad_binding] for in-depth details.

Note: If the DPad binding modifier extension is enabled, all dpad binding paths will be available in the action map. Adding the modifier to an interaction profile allows you to further customize the behavior.

## Properties

OpenXRActionSet | action_set |
float | center_region | 0.1
String | input_path | ""
bool | is_sticky | false
OpenXRHapticBase | off_haptic |
OpenXRHapticBase | on_haptic |
float | threshold | 0.6
float | threshold_released | 0.4
float | wedge_angle | 1.5707964

---

## Property Descriptions

OpenXRActionSet action_set 

- void set_action_set(value: OpenXRActionSet)
- OpenXRActionSet get_action_set()

Action set for which this dpad binding modifier is active.

---

float center_region = 0.1 

- void set_center_region(value: float)
- float get_center_region()

Center region in which our center position of our dpad return true.

---

String input_path = "" 

- void set_input_path(value: String)
- String get_input_path()

Input path for this dpad binding modifier.

---

bool is_sticky = false 

- void set_is_sticky(value: bool)
- bool get_is_sticky()

If false, when the joystick enters a new dpad zone this becomes true.

If true, when the joystick remains in active dpad zone, this remains true even if we overlap with another zone.

---

OpenXRHapticBase off_haptic 

- void set_off_haptic(value: OpenXRHapticBase)
- OpenXRHapticBase get_off_haptic()

Haptic pulse to emit when the user releases the input.

---

OpenXRHapticBase on_haptic 

- void set_on_haptic(value: OpenXRHapticBase)
- OpenXRHapticBase get_on_haptic()

Haptic pulse to emit when the user presses the input.

---

float threshold = 0.6 

- void set_threshold(value: float)
- float get_threshold()

When our input value is equal or larger than this value, our dpad in that direction becomes true. It stays true until it falls under the threshold_released value.

---

float threshold_released = 0.4 

- void set_threshold_released(value: float)
- float get_threshold_released()

When our input value falls below this, our output becomes false.

---

float wedge_angle = 1.5707964 

- void set_wedge_angle(value: float)
- float get_wedge_angle()

The angle of each wedge that identifies the 4 directions of the emulated dpad.
# OpenXRHapticBase

Inherits: Resource < RefCounted < Object

Inherited By: OpenXRHapticVibration

OpenXR Haptic feedback base class.

## Description

This is a base class for haptic feedback resources.
# OpenXRHapticVibration

Inherits: OpenXRHapticBase < Resource < RefCounted < Object

Vibration haptic feedback.

## Description

This haptic feedback resource makes it possible to define a vibration based haptic feedback pulse that can be triggered through actions in the OpenXR action map.

## Properties

float | amplitude | 1.0
int | duration | -1
float | frequency | 0.0

---

## Property Descriptions

float amplitude = 1.0 

- void set_amplitude(value: float)
- float get_amplitude()

The amplitude of the pulse between 0.0 and 1.0.

---

int duration = -1 

- void set_duration(value: int)
- int get_duration()

The duration of the pulse in nanoseconds. Use -1 for a minimum duration pulse for the current XR runtime.

---

float frequency = 0.0 

- void set_frequency(value: float)
- float get_frequency()

The frequency of the pulse in Hz. 0.0 will let the XR runtime chose an optimal frequency for the device used.
# OpenXRInteractionProfile

Inherits: Resource < RefCounted < Object

Suggested bindings object for OpenXR.

## Description

This object stores suggested bindings for an interaction profile. Interaction profiles define the metadata for a tracked XR device such as an XR controller.

For more information see the interaction profiles info in the OpenXR specification [https://www.khronos.org/registry/OpenXR/specs/1.0/html/xrspec.html#semantic-path-interaction-profiles].

## Properties

Array | binding_modifiers | []
Array | bindings | []
String | interaction_profile_path | ""

## Methods

OpenXRIPBinding | get_binding(index: int) const
int | get_binding_count() const
OpenXRIPBindingModifier | get_binding_modifier(index: int) const
int | get_binding_modifier_count() const

---

## Property Descriptions

Array binding_modifiers = [] 

- void set_binding_modifiers(value: Array)
- Array get_binding_modifiers()

Binding modifiers for this interaction profile.

---

Array bindings = [] 

- void set_bindings(value: Array)
- Array get_bindings()

Action bindings for this interaction profile.

---

String interaction_profile_path = "" 

- void set_interaction_profile_path(value: String)
- String get_interaction_profile_path()

The interaction profile path identifying the XR device.

---

## Method Descriptions

OpenXRIPBinding get_binding(index: int) const 

Retrieve the binding at this index.

---

int get_binding_count() const 

Get the number of bindings in this interaction profile.

---

OpenXRIPBindingModifier get_binding_modifier(index: int) const 

Get the OpenXRBindingModifier at this index.

---

int get_binding_modifier_count() const 

Get the number of binding modifiers in this interaction profile.
# OpenXRIPBinding

Inherits: Resource < RefCounted < Object

Defines a binding between an OpenXRAction and an XR input or output.

## Description

This binding resource binds an OpenXRAction to an input or output. As most controllers have left hand and right versions that are handled by the same interaction profile we can specify multiple bindings. For instance an action "Fire" could be bound to both "/user/hand/left/input/trigger" and "/user/hand/right/input/trigger". This would require two binding entries.

## Properties

OpenXRAction | action |
Array | binding_modifiers | []
String | binding_path | ""
PackedStringArray | paths |

## Methods

void | add_path(path: String)
OpenXRActionBindingModifier | get_binding_modifier(index: int) const
int | get_binding_modifier_count() const
int | get_path_count() const
bool | has_path(path: String) const
void | remove_path(path: String)

---

## Property Descriptions

OpenXRAction action 

- void set_action(value: OpenXRAction)
- OpenXRAction get_action()

OpenXRAction that is bound to binding_path.

---

Array binding_modifiers = [] 

- void set_binding_modifiers(value: Array)
- Array get_binding_modifiers()

Binding modifiers for this binding.

---

String binding_path = "" 

- void set_binding_path(value: String)
- String get_binding_path()

Binding path that defines the input or output bound to action.

Note: Binding paths are suggestions, an XR runtime may choose to bind the action to a different input or output emulating this input or output.

---

PackedStringArray paths 

- void set_paths(value: PackedStringArray)
- PackedStringArray get_paths()

Deprecated: Use binding_path instead.

Paths that define the inputs or outputs bound on the device.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

## Method Descriptions

void add_path(path: String) 

Deprecated: Binding is for a single path.

Add an input/output path to this binding.

---

OpenXRActionBindingModifier get_binding_modifier(index: int) const 

Get the OpenXRBindingModifier at this index.

---

int get_binding_modifier_count() const 

Get the number of binding modifiers for this binding.

---

int get_path_count() const 

Deprecated: Binding is for a single path.

Get the number of input/output paths in this binding.

---

bool has_path(path: String) const 

Deprecated: Binding is for a single path.

Returns true if this input/output path is part of this binding.

---

void remove_path(path: String) 

Deprecated: Binding is for a single path.

Removes this input/output path from this binding.
# OpenXRIPBindingModifier

Inherits: OpenXRBindingModifier < Resource < RefCounted < Object

Inherited By: OpenXRDpadBindingModifier

Binding modifier that applies directly on an interaction profile.

## Description

Binding modifier that applies directly on an interaction profile.
# OptimizedTranslation

Inherits: Translation < Resource < RefCounted < Object

An optimized translation.

## Description

An optimized translation. Uses real-time compressed translations, which results in very small dictionaries.

This class does not store the untranslated strings for optimization purposes. Therefore, Translation.get_message_list() always returns an empty array, and Translation.get_message_count() always returns 0.

## Methods

bool | generate(from: Translation)

---

## Method Descriptions

bool generate(from: Translation) 

Generates and sets an optimized translation from the given Translation resource. Returns true if successful.

Note: Messages in from should not use context or plural forms.

Note: This method is intended to be used in the editor. It does nothing when called from an exported project.
# ORMMaterial3D

Inherits: BaseMaterial3D < Material < Resource < RefCounted < Object

A PBR (Physically Based Rendering) material to be used on 3D objects. Uses an ORM texture.

## Description

ORMMaterial3D's properties are inherited from BaseMaterial3D. Unlike StandardMaterial3D, ORMMaterial3D uses a single texture for ambient occlusion, roughness and metallic maps, known as an ORM texture.

## Tutorials

- Standard Material 3D and ORM Material 3D
# PackedDataContainer

Deprecated: Use @GlobalScope.var_to_bytes() or FileAccess.store_var() instead. To enable data compression, use PackedByteArray.compress() or FileAccess.open_compressed().

Inherits: Resource < RefCounted < Object

Efficiently packs and serializes Array or Dictionary.

## Description

PackedDataContainer can be used to efficiently store data from untyped containers. The data is packed into raw bytes and can be saved to file. Only Array and Dictionary can be stored this way.

You can retrieve the data by iterating on the container, which will work as if iterating on the packed data itself. If the packed container is a Dictionary, the data can be retrieved by key names (String/StringName only).

```gdscript
var data = { "key": "value", "another_key": 123, "lock": Vector2() }
var packed = PackedDataContainer.new()
packed.pack(data)
ResourceSaver.save(packed, "packed_data.res")
```

```gdscript
var container = load("packed_data.res")
for key in container:
    prints(key, container[key])
```

Prints:

```
key value
lock (0, 0)
another_key 123
```

Nested containers will be packed recursively. While iterating, they will be returned as PackedDataContainerRef.

## Methods

Error | pack(value: Variant)
int | size() const

---

## Method Descriptions

Error pack(value: Variant) 

Packs the given container into a binary representation. The value must be either Array or Dictionary, any other type will result in invalid data error.

Note: Subsequent calls to this method will overwrite the existing data.

---

int size() const 

Returns the size of the packed container (see Array.size() and Dictionary.size()).
# PackedScene

Inherits: Resource < RefCounted < Object

An abstraction of a serialized scene.

## Description

A simplified interface to a scene file. Provides access to operations and checks that can be performed on the scene resource itself.

Can be used to save a node to a file. When saving, the node as well as all the nodes it owns get saved (see Node.owner property).

Note: The node doesn't need to own itself.

Example: Load a saved scene:

```
# Use load() instead of preload() if the path isn't known at compile-time.
var scene = preload("res://scene.tscn").instantiate()
# Add the node as a child of the node the script is attached to.
add_child(scene)
```

```
// C# has no preload, so you have to always use ResourceLoader.Load().
var scene = ResourceLoader.Load("res://scene.tscn").Instantiate();
// Add the node as a child of the node the script is attached to.
AddChild(scene);
```

Example: Save a node with different owners. The following example creates 3 objects: Node2D (node), RigidBody2D (body) and CollisionObject2D (collision). collision is a child of body which is a child of node. Only body is owned by node and pack() will therefore only save those two nodes, but not collision.

```
# Create the objects.
var node = Node2D.new()
var body = RigidBody2D.new()
var collision = CollisionShape2D.new()
# Create the object hierarchy.
body.add_child(collision)
node.add_child(body)
# Change owner of `body`, but not of `collision`.
body.owner = node
var scene = PackedScene.new()
# Only `node` and `body` are now packed.
var result = scene.pack(node)
if result == OK:
    var error = ResourceSaver.save(scene, "res://path/name.tscn")  # Or "user://..."
    if error != OK:
        push_error("An error occurred while saving the scene to disk.")
```

```
// Create the objects.
var node = new Node2D();
var body = new RigidBody2D();
var collision = new CollisionShape2D();
// Create the object hierarchy.
body.AddChild(collision);
node.AddChild(body);
// Change owner of `body`, but not of `collision`.
body.Owner = node;
var scene = new PackedScene();
// Only `node` and `body` are now packed.
Error result = scene.Pack(node);
if (result == Error.Ok)
{
    Error error = ResourceSaver.Save(scene, "res://path/name.tscn"); // Or "user://..."
    if (error != Error.Ok)
    {
        GD.PushError("An error occurred while saving the scene to disk.");
    }
}
```

## Tutorials

- 2D Role Playing Game (RPG) Demo [https://godotengine.org/asset-library/asset/2729]

## Methods

bool | can_instantiate() const
SceneState | get_state() const
Node | instantiate(edit_state: GenEditState = 0) const
Error | pack(path: Node)

---

## Enumerations

enum GenEditState
GenEditState GEN_EDIT_STATE_DISABLED = 0

If passed to instantiate(), blocks edits to the scene state.

GenEditState GEN_EDIT_STATE_INSTANCE = 1

If passed to instantiate(), provides local scene resources to the local scene.

Note: Only available in editor builds.

GenEditState GEN_EDIT_STATE_MAIN = 2

If passed to instantiate(), provides local scene resources to the local scene. Only the main scene should receive the main edit state.

Note: Only available in editor builds.

GenEditState GEN_EDIT_STATE_MAIN_INHERITED = 3

It's similar to GEN_EDIT_STATE_MAIN, but for the case where the scene is being instantiated to be the base of another one.

Note: Only available in editor builds.

---

## Method Descriptions

bool can_instantiate() const 

Returns true if the scene file has nodes.

---

SceneState get_state() const 

Returns the SceneState representing the scene file contents.

---

Node instantiate(edit_state: GenEditState = 0) const 

Instantiates the scene's node hierarchy. Triggers child scene instantiation(s). Triggers a Node.NOTIFICATION_SCENE_INSTANTIATED notification on the root node.

---

Error pack(path: Node) 

Packs the path node, and all owned sub-nodes, into this PackedScene. Any existing data will be cleared. See Node.owner.
# PanoramaSkyMaterial

Inherits: Material < Resource < RefCounted < Object

A material that provides a special texture to a Sky, usually an HDR panorama.

## Description

A resource referenced in a Sky that is used to draw a background. PanoramaSkyMaterial functions similar to skyboxes in other engines, except it uses an equirectangular sky map instead of a Cubemap.

Using an HDR panorama is strongly recommended for accurate, high-quality reflections. Godot supports the Radiance HDR (.hdr) and OpenEXR (.exr) image formats for this purpose.

You can use this tool [https://danilw.github.io/GLSL-howto/cubemap_to_panorama_js/cubemap_to_panorama.html] to convert a cubemap to an equirectangular sky map.

## Properties

float | energy_multiplier | 1.0
bool | filter | true
Texture2D | panorama |

---

## Property Descriptions

float energy_multiplier = 1.0 

- void set_energy_multiplier(value: float)
- float get_energy_multiplier()

The sky's overall brightness multiplier. Higher values result in a brighter sky.

---

bool filter = true 

- void set_filtering_enabled(value: bool)
- bool is_filtering_enabled()

A boolean value to determine if the background texture should be filtered or not.

---

Texture2D panorama 

- void set_panorama(value: Texture2D)
- Texture2D get_panorama()

Texture2D to be applied to the PanoramaSkyMaterial.
# ParticleProcessMaterial

Inherits: Material < Resource < RefCounted < Object

Holds a particle configuration for GPUParticles2D or GPUParticles3D nodes.

## Description

ParticleProcessMaterial defines particle properties and behavior. It is used in the process_material of the GPUParticles2D and GPUParticles3D nodes. Some of this material's properties are applied to each particle when emitted, while others can have a CurveTexture or a GradientTexture1D applied to vary numerical or color values over the lifetime of the particle.

## Properties

Texture2D | alpha_curve |
Texture2D | angle_curve |
float | angle_max | 0.0
float | angle_min | 0.0
Texture2D | angular_velocity_curve |
float | angular_velocity_max | 0.0
float | angular_velocity_min | 0.0
Texture2D | anim_offset_curve |
float | anim_offset_max | 0.0
float | anim_offset_min | 0.0
Texture2D | anim_speed_curve |
float | anim_speed_max | 0.0
float | anim_speed_min | 0.0
bool | attractor_interaction_enabled | true
float | collision_bounce |
float | collision_friction |
CollisionMode | collision_mode | 0
bool | collision_use_scale | false
Color | color | Color(1, 1, 1, 1)
Texture2D | color_initial_ramp |
Texture2D | color_ramp |
Texture2D | damping_curve |
float | damping_max | 0.0
float | damping_min | 0.0
Vector3 | direction | Vector3(1, 0, 0)
Texture2D | directional_velocity_curve |
float | directional_velocity_max |
float | directional_velocity_min |
Vector3 | emission_box_extents |
Texture2D | emission_color_texture |
Texture2D | emission_curve |
Texture2D | emission_normal_texture |
int | emission_point_count |
Texture2D | emission_point_texture |
Vector3 | emission_ring_axis |
float | emission_ring_cone_angle |
float | emission_ring_height |
float | emission_ring_inner_radius |
float | emission_ring_radius |
EmissionShape | emission_shape | 0
Vector3 | emission_shape_offset | Vector3(0, 0, 0)
Vector3 | emission_shape_scale | Vector3(1, 1, 1)
float | emission_sphere_radius |
float | flatness | 0.0
Vector3 | gravity | Vector3(0, -9.8, 0)
Texture2D | hue_variation_curve |
float | hue_variation_max | 0.0
float | hue_variation_min | 0.0
float | inherit_velocity_ratio | 0.0
float | initial_velocity_max | 0.0
float | initial_velocity_min | 0.0
float | lifetime_randomness | 0.0
Texture2D | linear_accel_curve |
float | linear_accel_max | 0.0
float | linear_accel_min | 0.0
Texture2D | orbit_velocity_curve |
float | orbit_velocity_max | 0.0
float | orbit_velocity_min | 0.0
bool | particle_flag_align_y | false
bool | particle_flag_damping_as_friction | false
bool | particle_flag_disable_z | false
bool | particle_flag_inherit_emitter_scale | false
bool | particle_flag_rotate_y | false
Texture2D | radial_accel_curve |
float | radial_accel_max | 0.0
float | radial_accel_min | 0.0
Texture2D | radial_velocity_curve |
float | radial_velocity_max | 0.0
float | radial_velocity_min | 0.0
Vector3 | rotation_3d_max |
Vector3 | rotation_3d_min |
Texture2D | rotation_velocity_3d_curve |
Vector3 | rotation_velocity_3d_max |
Vector3 | rotation_velocity_3d_min |
Vector3 | scale_3d_max |
Vector3 | scale_3d_min |
Texture2D | scale_curve |
float | scale_max | 1.0
float | scale_min | 1.0
Texture2D | scale_over_velocity_curve |
float | scale_over_velocity_max | 0.0
float | scale_over_velocity_min | 0.0
float | spread | 45.0
int | sub_emitter_amount_at_collision |
int | sub_emitter_amount_at_end |
int | sub_emitter_amount_at_start |
float | sub_emitter_frequency |
bool | sub_emitter_keep_velocity | false
SubEmitterMode | sub_emitter_mode | 0
Texture2D | tangential_accel_curve |
float | tangential_accel_max | 0.0
float | tangential_accel_min | 0.0
bool | turbulence_enabled | false
float | turbulence_influence_max | 0.1
float | turbulence_influence_min | 0.1
Texture2D | turbulence_influence_over_life |
float | turbulence_initial_displacement_max | 0.0
float | turbulence_initial_displacement_min | 0.0
float | turbulence_noise_scale | 9.0
Vector3 | turbulence_noise_speed | Vector3(0, 0, 0)
float | turbulence_noise_speed_random | 0.2
float | turbulence_noise_strength | 1.0
bool | use_rotation_3d | false
bool | use_rotation_velocity_3d | false
bool | use_scale_3d | false
Texture2D | velocity_limit_curve |
Vector3 | velocity_pivot | Vector3(0, 0, 0)

## Methods

Vector2 | get_param(param: Parameter) const
float | get_param_max(param: Parameter) const
float | get_param_min(param: Parameter) const
Texture2D | get_param_texture(param: Parameter) const
bool | get_particle_flag(particle_flag: ParticleFlags) const
void | set_param(param: Parameter, value: Vector2)
void | set_param_max(param: Parameter, value: float)
void | set_param_min(param: Parameter, value: float)
void | set_param_texture(param: Parameter, texture: Texture2D)
void | set_particle_flag(particle_flag: ParticleFlags, enable: bool)

---

## Signals

emission_shape_changed() 

Emitted when this material's emission shape is changed in any way. This includes changes to emission_shape, emission_shape_scale, or emission_sphere_radius, and any other property that affects the emission shape's offset, size, scale, or orientation.

Note: This signal is only emitted inside the editor for performance reasons.

---

## Enumerations

enum Parameter
Parameter PARAM_INITIAL_LINEAR_VELOCITY = 0

Use with set_param_min(), set_param_max(), and set_param_texture() to set initial velocity properties.

Parameter PARAM_ANGULAR_VELOCITY = 1

Use with set_param_min(), set_param_max(), and set_param_texture() to set angular velocity properties.

Parameter PARAM_ORBIT_VELOCITY = 2

Use with set_param_min(), set_param_max(), and set_param_texture() to set orbital velocity properties.

Parameter PARAM_LINEAR_ACCEL = 3

Use with set_param_min(), set_param_max(), and set_param_texture() to set linear acceleration properties.

Parameter PARAM_RADIAL_ACCEL = 4

Use with set_param_min(), set_param_max(), and set_param_texture() to set radial acceleration properties.

Parameter PARAM_TANGENTIAL_ACCEL = 5

Use with set_param_min(), set_param_max(), and set_param_texture() to set tangential acceleration properties.

Parameter PARAM_DAMPING = 6

Use with set_param_min(), set_param_max(), and set_param_texture() to set damping properties.

Parameter PARAM_ANGLE = 7

Use with set_param_min(), set_param_max(), and set_param_texture() to set angle properties.

Parameter PARAM_SCALE = 8

Use with set_param_min(), set_param_max(), and set_param_texture() to set scale properties.

Parameter PARAM_HUE_VARIATION = 9

Use with set_param_min(), set_param_max(), and set_param_texture() to set hue variation properties.

Parameter PARAM_ANIM_SPEED = 10

Use with set_param_min(), set_param_max(), and set_param_texture() to set animation speed properties.

Parameter PARAM_ANIM_OFFSET = 11

Use with set_param_min(), set_param_max(), and set_param_texture() to set animation offset properties.

Parameter PARAM_RADIAL_VELOCITY = 15

Use with set_param_min(), set_param_max(), and set_param_texture() to set radial velocity properties.

Parameter PARAM_DIRECTIONAL_VELOCITY = 16

Use with set_param_min(), set_param_max(), and set_param_texture() to set directional velocity properties.

Parameter PARAM_SCALE_OVER_VELOCITY = 17

Use with set_param_min(), set_param_max(), and set_param_texture() to set scale over velocity properties.

Parameter PARAM_MAX = 18

Represents the size of the Parameter enum.

Parameter PARAM_TURB_VEL_INFLUENCE = 13

Use with set_param_min() and set_param_max() to set the turbulence minimum und maximum influence on each particles velocity.

Parameter PARAM_TURB_INIT_DISPLACEMENT = 14

Use with set_param_min() and set_param_max() to set the turbulence minimum and maximum displacement of the particles spawn position.

Parameter PARAM_TURB_INFLUENCE_OVER_LIFE = 12

Use with set_param_texture() to set the turbulence influence over the particles life time.

---

enum ParticleFlags
ParticleFlags PARTICLE_FLAG_ALIGN_Y_TO_VELOCITY = 0

Use with set_particle_flag() to set particle_flag_align_y.

ParticleFlags PARTICLE_FLAG_ROTATE_Y = 1

Use with set_particle_flag() to set particle_flag_rotate_y.

ParticleFlags PARTICLE_FLAG_DISABLE_Z = 2

Use with set_particle_flag() to set particle_flag_disable_z.

ParticleFlags PARTICLE_FLAG_DAMPING_AS_FRICTION = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ParticleFlags PARTICLE_FLAG_INHERIT_EMITTER_SCALE = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ParticleFlags PARTICLE_FLAG_MAX = 5

Represents the size of the ParticleFlags enum.

---

enum EmissionShape
EmissionShape EMISSION_SHAPE_POINT = 0

All particles will be emitted from a single point.

EmissionShape EMISSION_SHAPE_SPHERE = 1

Particles will be emitted in the volume of a sphere.

EmissionShape EMISSION_SHAPE_SPHERE_SURFACE = 2

Particles will be emitted on the surface of a sphere.

EmissionShape EMISSION_SHAPE_BOX = 3

Particles will be emitted in the volume of a box.

EmissionShape EMISSION_SHAPE_POINTS = 4

Particles will be emitted at a position determined by sampling a random point on the emission_point_texture. Particle color will be modulated by emission_color_texture.

EmissionShape EMISSION_SHAPE_DIRECTED_POINTS = 5

Particles will be emitted at a position determined by sampling a random point on the emission_point_texture. Particle velocity and rotation will be set based on emission_normal_texture. Particle color will be modulated by emission_color_texture.

EmissionShape EMISSION_SHAPE_RING = 6

Particles will be emitted in a ring or cylinder.

EmissionShape EMISSION_SHAPE_MAX = 7

Represents the size of the EmissionShape enum.

---

enum SubEmitterMode
SubEmitterMode SUB_EMITTER_DISABLED = 0

The subemitter is disabled.

SubEmitterMode SUB_EMITTER_CONSTANT = 1

The submitter is emitted on the constant interval defined by sub_emitter_frequency.

SubEmitterMode SUB_EMITTER_AT_END = 2

The subemitter is emitted at the end of the particle's lifetime.

SubEmitterMode SUB_EMITTER_AT_COLLISION = 3

The subemitter is emitted when the particle collides.

SubEmitterMode SUB_EMITTER_AT_START = 4

The subemitter is emitted when the particle spawns.

SubEmitterMode SUB_EMITTER_MAX = 5

Represents the size of the SubEmitterMode enum.

---

enum CollisionMode
CollisionMode COLLISION_DISABLED = 0

No collision for particles. Particles will go through GPUParticlesCollision3D nodes.

CollisionMode COLLISION_RIGID = 1

RigidBody3D-style collision for particles using GPUParticlesCollision3D nodes.

CollisionMode COLLISION_HIDE_ON_CONTACT = 2

Hide particles instantly when colliding with a GPUParticlesCollision3D node. This can be combined with a subemitter that uses the COLLISION_RIGID collision mode to "replace" the parent particle with the subemitter on impact.

CollisionMode COLLISION_MAX = 3

Represents the size of the CollisionMode enum.

---

## Property Descriptions

Texture2D alpha_curve 

- void set_alpha_curve(value: Texture2D)
- Texture2D get_alpha_curve()

The alpha value of each particle's color will be multiplied by this CurveTexture over its lifetime.

Note: alpha_curve multiplies the particle mesh's vertex colors. To have a visible effect on a BaseMaterial3D, BaseMaterial3D.vertex_color_use_as_albedo must be true. For a ShaderMaterial, ALPHA *= COLOR.a; must be inserted in the shader's fragment() function. Otherwise, alpha_curve will have no visible effect.

---

Texture2D angle_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's rotation will be animated along this CurveTexture.

---

float angle_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum initial rotation applied to each particle, in degrees.

Only applied when particle_flag_disable_z or particle_flag_rotate_y are true or the BaseMaterial3D being used to draw the particle is using BaseMaterial3D.BILLBOARD_PARTICLES.

---

float angle_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of angle_max.

---

Texture2D angular_velocity_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's angular velocity (rotation speed) will vary along this CurveTexture over its lifetime.

---

float angular_velocity_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum initial angular velocity (rotation speed) applied to each particle in degrees per second.

Only applied when particle_flag_disable_z or particle_flag_rotate_y are true or the BaseMaterial3D being used to draw the particle is using BaseMaterial3D.BILLBOARD_PARTICLES.

---

float angular_velocity_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of angular_velocity_max.

---

Texture2D anim_offset_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's animation offset will vary along this CurveTexture.

---

float anim_offset_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum animation offset that corresponds to frame index in the texture. 0 is the first frame, 1 is the last one. See CanvasItemMaterial.particles_animation.

---

float anim_offset_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of anim_offset_max.

---

Texture2D anim_speed_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's animation speed will vary along this CurveTexture.

---

float anim_speed_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum particle animation speed. Animation speed of 1 means that the particles will make full 0 to 1 offset cycle during lifetime, 2 means 2 cycles etc.

With animation speed greater than 1, remember to enable CanvasItemMaterial.particles_anim_loop property if you want the animation to repeat.

---

float anim_speed_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of anim_speed_max.

---

bool attractor_interaction_enabled = true 

- void set_attractor_interaction_enabled(value: bool)
- bool is_attractor_interaction_enabled()

If true, interaction with particle attractors is enabled. In 3D, attraction only occurs within the area defined by the GPUParticles3D node's GPUParticles3D.visibility_aabb.

---

float collision_bounce 

- void set_collision_bounce(value: float)
- float get_collision_bounce()

The particles' bounciness. Values range from 0 (no bounce) to 1 (full bounciness). Only effective if collision_mode is COLLISION_RIGID.

---

float collision_friction 

- void set_collision_friction(value: float)
- float get_collision_friction()

The particles' friction. Values range from 0 (frictionless) to 1 (maximum friction). Only effective if collision_mode is COLLISION_RIGID.

---

CollisionMode collision_mode = 0 

- void set_collision_mode(value: CollisionMode)
- CollisionMode get_collision_mode()

The particles' collision mode.

Note: 3D Particles can only collide with GPUParticlesCollision3D nodes, not PhysicsBody3D nodes. To make particles collide with various objects, you can add GPUParticlesCollision3D nodes as children of PhysicsBody3D nodes. In 3D, collisions only occur within the area defined by the GPUParticles3D node's GPUParticles3D.visibility_aabb.

Note: 2D Particles can only collide with LightOccluder2D nodes, not PhysicsBody2D nodes.

---

bool collision_use_scale = false 

- void set_collision_use_scale(value: bool)
- bool is_collision_using_scale()

If true, GPUParticles3D.collision_base_size is multiplied by the particle's effective scale (see scale_min, scale_max, scale_curve, and scale_over_velocity_curve).

---

Color color = Color(1, 1, 1, 1) 

- void set_color(value: Color)
- Color get_color()

Each particle's initial color. If the GPUParticles2D's texture is defined, it will be multiplied by this color.

Note: color multiplies the particle mesh's vertex colors. To have a visible effect on a BaseMaterial3D, BaseMaterial3D.vertex_color_use_as_albedo must be true. For a ShaderMaterial, ALBEDO *= COLOR.rgb; must be inserted in the shader's fragment() function. Otherwise, color will have no visible effect.

---

Texture2D color_initial_ramp 

- void set_color_initial_ramp(value: Texture2D)
- Texture2D get_color_initial_ramp()

Each particle's initial color will vary along this GradientTexture1D (multiplied with color).

Note: color_initial_ramp multiplies the particle mesh's vertex colors. To have a visible effect on a BaseMaterial3D, BaseMaterial3D.vertex_color_use_as_albedo must be true. For a ShaderMaterial, ALBEDO *= COLOR.rgb; must be inserted in the shader's fragment() function. Otherwise, color_initial_ramp will have no visible effect.

---

Texture2D color_ramp 

- void set_color_ramp(value: Texture2D)
- Texture2D get_color_ramp()

Each particle's color will vary along this GradientTexture1D over its lifetime (multiplied with color).

Note: color_ramp multiplies the particle mesh's vertex colors. To have a visible effect on a BaseMaterial3D, BaseMaterial3D.vertex_color_use_as_albedo must be true. For a ShaderMaterial, ALBEDO *= COLOR.rgb; must be inserted in the shader's fragment() function. Otherwise, color_ramp will have no visible effect.

---

Texture2D damping_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Damping will vary along this CurveTexture.

---

float damping_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

The maximum rate at which particles lose velocity. For example value of 100 means that the particle will go from 100 velocity to 0 in 1 second.

---

float damping_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of damping_max.

---

Vector3 direction = Vector3(1, 0, 0) 

- void set_direction(value: Vector3)
- Vector3 get_direction()

Unit vector specifying the particles' emission direction.

---

Texture2D directional_velocity_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

A curve that specifies the velocity along each of the axes of the particle system along its lifetime.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

float directional_velocity_max 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum directional velocity value, which is multiplied by directional_velocity_curve.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

float directional_velocity_min 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum directional velocity value, which is multiplied by directional_velocity_curve.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

Vector3 emission_box_extents 

- void set_emission_box_extents(value: Vector3)
- Vector3 get_emission_box_extents()

The box's extents if emission_shape is set to EMISSION_SHAPE_BOX.

Note: emission_box_extents starts from the center point and applies the X, Y, and Z values in both directions. The size is twice the area of the extents.

---

Texture2D emission_color_texture 

- void set_emission_color_texture(value: Texture2D)
- Texture2D get_emission_color_texture()

Particle color will be modulated by color determined by sampling this texture at the same point as the emission_point_texture.

Note: emission_color_texture multiplies the particle mesh's vertex colors. To have a visible effect on a BaseMaterial3D, BaseMaterial3D.vertex_color_use_as_albedo must be true. For a ShaderMaterial, ALBEDO *= COLOR.rgb; must be inserted in the shader's fragment() function. Otherwise, emission_color_texture will have no visible effect.

---

Texture2D emission_curve 

- void set_emission_curve(value: Texture2D)
- Texture2D get_emission_curve()

Each particle's color will be multiplied by this CurveTexture over its lifetime.

Note: emission_curve multiplies the particle mesh's vertex colors. To have a visible effect on a BaseMaterial3D, BaseMaterial3D.vertex_color_use_as_albedo must be true. For a ShaderMaterial, ALBEDO *= COLOR.rgb; must be inserted in the shader's fragment() function. Otherwise, emission_curve will have no visible effect.

---

Texture2D emission_normal_texture 

- void set_emission_normal_texture(value: Texture2D)
- Texture2D get_emission_normal_texture()

Particle velocity and rotation will be set by sampling this texture at the same point as the emission_point_texture. Used only in EMISSION_SHAPE_DIRECTED_POINTS. Can be created automatically from mesh or node by selecting "Create Emission Points from Mesh/Node" under the "Particles" tool in the toolbar.

---

int emission_point_count 

- void set_emission_point_count(value: int)
- int get_emission_point_count()

The number of emission points if emission_shape is set to EMISSION_SHAPE_POINTS or EMISSION_SHAPE_DIRECTED_POINTS.

---

Texture2D emission_point_texture 

- void set_emission_point_texture(value: Texture2D)
- Texture2D get_emission_point_texture()

Particles will be emitted at positions determined by sampling this texture at a random position. Used with EMISSION_SHAPE_POINTS and EMISSION_SHAPE_DIRECTED_POINTS. Can be created automatically from mesh or node by selecting "Create Emission Points from Mesh/Node" under the "Particles" tool in the toolbar.

---

Vector3 emission_ring_axis 

- void set_emission_ring_axis(value: Vector3)
- Vector3 get_emission_ring_axis()

The axis of the ring when using the emitter EMISSION_SHAPE_RING.

---

float emission_ring_cone_angle 

- void set_emission_ring_cone_angle(value: float)
- float get_emission_ring_cone_angle()

The angle of the cone when using the emitter EMISSION_SHAPE_RING. The default angle of 90 degrees results in a ring, while an angle of 0 degrees results in a cone. Intermediate values will result in a ring where one end is larger than the other.

Note: Depending on emission_ring_height, the angle may be clamped if the ring's end is reached to form a perfect cone.

---

float emission_ring_height 

- void set_emission_ring_height(value: float)
- float get_emission_ring_height()

The height of the ring when using the emitter EMISSION_SHAPE_RING.

---

float emission_ring_inner_radius 

- void set_emission_ring_inner_radius(value: float)
- float get_emission_ring_inner_radius()

The inner radius of the ring when using the emitter EMISSION_SHAPE_RING.

---

float emission_ring_radius 

- void set_emission_ring_radius(value: float)
- float get_emission_ring_radius()

The radius of the ring when using the emitter EMISSION_SHAPE_RING.

---

EmissionShape emission_shape = 0 

- void set_emission_shape(value: EmissionShape)
- EmissionShape get_emission_shape()

Particles will be emitted inside this region.

---

Vector3 emission_shape_offset = Vector3(0, 0, 0) 

- void set_emission_shape_offset(value: Vector3)
- Vector3 get_emission_shape_offset()

The offset for the emission_shape, in local space.

---

Vector3 emission_shape_scale = Vector3(1, 1, 1) 

- void set_emission_shape_scale(value: Vector3)
- Vector3 get_emission_shape_scale()

The scale of the emission_shape, in local space.

---

float emission_sphere_radius 

- void set_emission_sphere_radius(value: float)
- float get_emission_sphere_radius()

The sphere's radius if emission_shape is set to EMISSION_SHAPE_SPHERE.

---

float flatness = 0.0 

- void set_flatness(value: float)
- float get_flatness()

Amount of spread along the Y axis.

---

Vector3 gravity = Vector3(0, -9.8, 0) 

- void set_gravity(value: Vector3)
- Vector3 get_gravity()

Gravity applied to every particle.

---

Texture2D hue_variation_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's hue will vary along this CurveTexture.

---

float hue_variation_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum initial hue variation applied to each particle. It will shift the particle color's hue.

---

float hue_variation_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of hue_variation_max.

---

float inherit_velocity_ratio = 0.0 

- void set_inherit_velocity_ratio(value: float)
- float get_inherit_velocity_ratio()

Percentage of the velocity of the respective GPUParticles2D or GPUParticles3D inherited by each particle when spawning.

---

float initial_velocity_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum initial velocity magnitude for each particle. Direction comes from direction and spread.

---

float initial_velocity_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of initial_velocity_max.

---

float lifetime_randomness = 0.0 

- void set_lifetime_randomness(value: float)
- float get_lifetime_randomness()

Particle lifetime randomness ratio. The equation for the lifetime of a particle is lifetime * (1.0 - randf() * lifetime_randomness). For example, a lifetime_randomness of 0.4 scales the lifetime between 0.6 to 1.0 of its original value.

---

Texture2D linear_accel_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's linear acceleration will vary along this CurveTexture.

---

float linear_accel_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum linear acceleration applied to each particle in the direction of motion.

---

float linear_accel_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of linear_accel_max.

---

Texture2D orbit_velocity_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's orbital velocity will vary along this CurveTexture.

Note: For 3D orbital velocity, use a CurveXYZTexture.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

float orbit_velocity_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum orbital velocity applied to each particle. Makes the particles circle around origin. Specified in number of full rotations around origin per second.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

float orbit_velocity_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of orbit_velocity_max.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

bool particle_flag_align_y = false 

- void set_particle_flag(particle_flag: ParticleFlags, enable: bool)
- bool get_particle_flag(particle_flag: ParticleFlags) const

Align Y axis of particle with the direction of its velocity.

---

bool particle_flag_damping_as_friction = false 

- void set_particle_flag(particle_flag: ParticleFlags, enable: bool)
- bool get_particle_flag(particle_flag: ParticleFlags) const

Changes the behavior of the damping properties from a linear deceleration to a deceleration based on speed percentage.

---

bool particle_flag_disable_z = false 

- void set_particle_flag(particle_flag: ParticleFlags, enable: bool)
- bool get_particle_flag(particle_flag: ParticleFlags) const

If true, particles will not move on the z axis.

---

bool particle_flag_inherit_emitter_scale = false 

- void set_particle_flag(particle_flag: ParticleFlags, enable: bool)
- bool get_particle_flag(particle_flag: ParticleFlags) const

If true, particles will inherit the scale of the emitter.

Note: This has no effect when GPUParticles3D.local_coords is true, since particles in local space are already affected by the emitter's scale.

---

bool particle_flag_rotate_y = false 

- void set_particle_flag(particle_flag: ParticleFlags, enable: bool)
- bool get_particle_flag(particle_flag: ParticleFlags) const

If true, particles rotate around Y axis by angle_min.

---

Texture2D radial_accel_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's radial acceleration will vary along this CurveTexture.

---

float radial_accel_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum radial acceleration applied to each particle. Makes particle accelerate away from the origin or towards it if negative.

---

float radial_accel_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of radial_accel_max.

---

Texture2D radial_velocity_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

A CurveTexture that defines the velocity over the particle's lifetime away (or toward) the velocity_pivot.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

float radial_velocity_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum radial velocity applied to each particle. Makes particles move away from the velocity_pivot, or toward it if negative.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

float radial_velocity_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum radial velocity applied to each particle. Makes particles move away from the velocity_pivot, or toward it if negative.

Note: Animated velocities will not be affected by damping, use velocity_limit_curve instead.

---

Vector3 rotation_3d_max 

- void set_rotation_3d_max(value: Vector3)
- Vector3 get_rotation_3d_max()

The maximum 3D orientation, in degrees. Works only in 3D and if use_rotation_3d is enabled.

---

Vector3 rotation_3d_min 

- void set_rotation_3d_min(value: Vector3)
- Vector3 get_rotation_3d_min()

The minimum 3D orientation, in degrees. Works only in 3D and if use_rotation_3d is enabled.

---

Texture2D rotation_velocity_3d_curve 

- void set_rotation_velocity_3d_curve(value: Texture2D)
- Texture2D get_rotation_velocity_3d_curve()

Rotation velocity curve over lifetime, per-axis. Enable use_rotation_velocity_3d to use this.

---

Vector3 rotation_velocity_3d_max 

- void set_rotation_velocity_3d_max(value: Vector3)
- Vector3 get_rotation_velocity_3d_max()

Maximum 3D rotation velocity on the particle's local axis. Enable use_rotation_velocity_3d to use this.

---

Vector3 rotation_velocity_3d_min 

- void set_rotation_velocity_3d_min(value: Vector3)
- Vector3 get_rotation_velocity_3d_min()

Minimum 3D rotation velocity on the particle's local axis. Enable use_rotation_velocity_3d to use this.

---

Vector3 scale_3d_max 

- void set_scale_3d_max(value: Vector3)
- Vector3 get_scale_3d_max()

The maximum value of the random scale vector for each particle.

Works only if use_scale_3d is enabled.

---

Vector3 scale_3d_min 

- void set_scale_3d_min(value: Vector3)
- Vector3 get_scale_3d_min()

The minimum value of the random scale vector for each particle.

Works only if use_scale_3d is enabled.

---

Texture2D scale_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's scale will vary along this CurveTexture over its lifetime. If a CurveXYZTexture is supplied instead, the scale will be separated per-axis.

---

float scale_max = 1.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum initial scale applied to each particle.

---

float scale_min = 1.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of scale_max.

---

Texture2D scale_over_velocity_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Either a CurveTexture or a CurveXYZTexture that scales each particle based on its velocity.

---

float scale_over_velocity_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum velocity value reference for scale_over_velocity_curve.

scale_over_velocity_curve will be interpolated between scale_over_velocity_min and scale_over_velocity_max.

---

float scale_over_velocity_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum velocity value reference for scale_over_velocity_curve.

scale_over_velocity_curve will be interpolated between scale_over_velocity_min and scale_over_velocity_max.

---

float spread = 45.0 

- void set_spread(value: float)
- float get_spread()

Each particle's initial direction range from +spread to -spread degrees.

---

int sub_emitter_amount_at_collision 

- void set_sub_emitter_amount_at_collision(value: int)
- int get_sub_emitter_amount_at_collision()

The amount of particles to spawn from the subemitter node when a collision occurs. When combined with COLLISION_HIDE_ON_CONTACT on the main particles material, this can be used to achieve effects such as raindrops hitting the ground.

Note: This value shouldn't exceed GPUParticles2D.amount or GPUParticles3D.amount defined on the subemitter node (not the main node), relative to the subemitter's particle lifetime. If the number of particles is exceeded, no new particles will spawn from the subemitter until enough particles have expired.

---

int sub_emitter_amount_at_end 

- void set_sub_emitter_amount_at_end(value: int)
- int get_sub_emitter_amount_at_end()

The amount of particles to spawn from the subemitter node when the particle expires.

Note: This value shouldn't exceed GPUParticles2D.amount or GPUParticles3D.amount defined on the subemitter node (not the main node), relative to the subemitter's particle lifetime. If the number of particles is exceeded, no new particles will spawn from the subemitter until enough particles have expired.

---

int sub_emitter_amount_at_start 

- void set_sub_emitter_amount_at_start(value: int)
- int get_sub_emitter_amount_at_start()

The amount of particles to spawn from the subemitter node when the particle spawns.

Note: This value shouldn't exceed GPUParticles2D.amount or GPUParticles3D.amount defined on the subemitter node (not the main node), relative to the subemitter's particle lifetime. If the number of particles is exceeded, no new particles will spawn from the subemitter until enough particles have expired.

---

float sub_emitter_frequency 

- void set_sub_emitter_frequency(value: float)
- float get_sub_emitter_frequency()

The frequency at which particles should be emitted from the subemitter node. One particle will be spawned every sub_emitter_frequency seconds.

Note: This value shouldn't exceed GPUParticles2D.amount or GPUParticles3D.amount defined on the subemitter node (not the main node), relative to the subemitter's particle lifetime. If the number of particles is exceeded, no new particles will spawn from the subemitter until enough particles have expired.

---

bool sub_emitter_keep_velocity = false 

- void set_sub_emitter_keep_velocity(value: bool)
- bool get_sub_emitter_keep_velocity()

If true, the subemitter inherits the parent particle's velocity when it spawns.

---

SubEmitterMode sub_emitter_mode = 0 

- void set_sub_emitter_mode(value: SubEmitterMode)
- SubEmitterMode get_sub_emitter_mode()

The particle subemitter mode (see GPUParticles2D.sub_emitter and GPUParticles3D.sub_emitter).

---

Texture2D tangential_accel_curve 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's tangential acceleration will vary along this CurveTexture.

---

float tangential_accel_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum tangential acceleration applied to each particle. Tangential acceleration is perpendicular to the particle's velocity giving the particles a swirling motion.

---

float tangential_accel_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum equivalent of tangential_accel_max.

---

bool turbulence_enabled = false 

- void set_turbulence_enabled(value: bool)
- bool get_turbulence_enabled()

If true, enables turbulence for the particle system. Turbulence can be used to vary particle movement according to its position (based on a 3D noise pattern). In 3D, GPUParticlesAttractorVectorField3D with NoiseTexture3D can be used as an alternative to turbulence that works in world space and with multiple particle systems reacting in the same way.

Note: Enabling turbulence has a high performance cost on the GPU. Only enable turbulence on a few particle systems at once at most, and consider disabling it when targeting mobile/web platforms.

---

float turbulence_influence_max = 0.1 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum turbulence influence on each particle.

The actual amount of turbulence influence on each particle is calculated as a random value between turbulence_influence_min and turbulence_influence_max and multiplied by the amount of turbulence influence from turbulence_influence_over_life.

---

float turbulence_influence_min = 0.1 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum turbulence influence on each particle.

The actual amount of turbulence influence on each particle is calculated as a random value between turbulence_influence_min and turbulence_influence_max and multiplied by the amount of turbulence influence from turbulence_influence_over_life.

---

Texture2D turbulence_influence_over_life 

- void set_param_texture(param: Parameter, texture: Texture2D)
- Texture2D get_param_texture(param: Parameter) const

Each particle's amount of turbulence will be influenced along this CurveTexture over its life time.

---

float turbulence_initial_displacement_max = 0.0 

- void set_param_max(param: Parameter, value: float)
- float get_param_max(param: Parameter) const

Maximum displacement of each particle's spawn position by the turbulence.

The actual amount of displacement will be a factor of the underlying turbulence multiplied by a random value between turbulence_initial_displacement_min and turbulence_initial_displacement_max.

---

float turbulence_initial_displacement_min = 0.0 

- void set_param_min(param: Parameter, value: float)
- float get_param_min(param: Parameter) const

Minimum displacement of each particle's spawn position by the turbulence.

The actual amount of displacement will be a factor of the underlying turbulence multiplied by a random value between turbulence_initial_displacement_min and turbulence_initial_displacement_max.

---

float turbulence_noise_scale = 9.0 

- void set_turbulence_noise_scale(value: float)
- float get_turbulence_noise_scale()

This value controls the overall scale/frequency of the turbulence noise pattern.

A small scale will result in smaller features with more detail while a high scale will result in smoother noise with larger features.

---

Vector3 turbulence_noise_speed = Vector3(0, 0, 0) 

- void set_turbulence_noise_speed(value: Vector3)
- Vector3 get_turbulence_noise_speed()

A scrolling velocity for the turbulence field. This sets a directional trend for the pattern to move in over time.

The default value of Vector3(0, 0, 0) turns off the scrolling.

---

float turbulence_noise_speed_random = 0.2 

- void set_turbulence_noise_speed_random(value: float)
- float get_turbulence_noise_speed_random()

The in-place rate of change of the turbulence field. This defines how quickly the noise pattern varies over time.

A value of 0.0 will result in a fixed pattern.

---

float turbulence_noise_strength = 1.0 

- void set_turbulence_noise_strength(value: float)
- float get_turbulence_noise_strength()

The turbulence noise strength. Increasing this will result in a stronger, more contrasting, flow pattern.

---

bool use_rotation_3d = false 

- void set_use_rotation_3d(value: bool)
- bool is_using_rotation_3d()

Enable the usage of rotation_3d_min and rotation_3d_max.

---

bool use_rotation_velocity_3d = false 

- void set_using_rotation_velocity_3d(value: bool)
- bool is_using_rotation_velocity_3d()

Enable 3D rotation velocity.

---

bool use_scale_3d = false 

- void set_use_scale_3d(value: bool)
- bool is_using_scale_3d()

Enable the usage of scale_3d_min and scale_3d_max.

---

Texture2D velocity_limit_curve 

- void set_velocity_limit_curve(value: Texture2D)
- Texture2D get_velocity_limit_curve()

A CurveTexture that defines the maximum velocity of a particle during its lifetime.

---

Vector3 velocity_pivot = Vector3(0, 0, 0) 

- void set_velocity_pivot(value: Vector3)
- Vector3 get_velocity_pivot()

A pivot point used to calculate radial and orbital velocity of particles.

---

## Method Descriptions

Vector2 get_param(param: Parameter) const 

Returns the minimum and maximum values of the given param as a vector.

The x component of the returned vector corresponds to minimum and the y component corresponds to maximum.

---

float get_param_max(param: Parameter) const 

Returns the maximum value range for the given parameter.

---

float get_param_min(param: Parameter) const 

Returns the minimum value range for the given parameter.

---

Texture2D get_param_texture(param: Parameter) const 

Returns the Texture2D used by the specified parameter.

---

bool get_particle_flag(particle_flag: ParticleFlags) const 

Returns true if the specified particle flag is enabled.

---

void set_param(param: Parameter, value: Vector2) 

Sets the minimum and maximum values of the given param.

The x component of the argument vector corresponds to minimum and the y component corresponds to maximum.

---

void set_param_max(param: Parameter, value: float) 

Sets the maximum value range for the given parameter.

---

void set_param_min(param: Parameter, value: float) 

Sets the minimum value range for the given parameter.

---

void set_param_texture(param: Parameter, texture: Texture2D) 

Sets the Texture2D for the specified Parameter.

---

void set_particle_flag(particle_flag: ParticleFlags, enable: bool) 

Sets the particle_flag to enable.
# PhysicalSkyMaterial

Inherits: Material < Resource < RefCounted < Object

A material that defines a sky for a Sky resource by a set of physical properties.

## Description

The PhysicalSkyMaterial uses the Preetham analytic daylight model to draw a sky based on physical properties. This results in a substantially more realistic sky than the ProceduralSkyMaterial, but it is slightly slower and less flexible.

The PhysicalSkyMaterial only supports one sun. The color, energy, and direction of the sun are taken from the first DirectionalLight3D in the scene tree.

## Properties

float | energy_multiplier | 1.0
Color | ground_color | Color(0.1, 0.07, 0.034, 1)
float | mie_coefficient | 0.005
Color | mie_color | Color(0.69, 0.729, 0.812, 1)
float | mie_eccentricity | 0.8
Texture2D | night_sky |
float | rayleigh_coefficient | 2.0
Color | rayleigh_color | Color(0.3, 0.405, 0.6, 1)
float | sun_disk_scale | 1.0
float | turbidity | 10.0
bool | use_debanding | true

---

## Property Descriptions

float energy_multiplier = 1.0 

- void set_energy_multiplier(value: float)
- float get_energy_multiplier()

The sky's overall brightness multiplier. Higher values result in a brighter sky.

---

Color ground_color = Color(0.1, 0.07, 0.034, 1) 

- void set_ground_color(value: Color)
- Color get_ground_color()

Modulates the Color on the bottom half of the sky to represent the ground.

---

float mie_coefficient = 0.005 

- void set_mie_coefficient(value: float)
- float get_mie_coefficient()

Controls the strength of Mie scattering [https://en.wikipedia.org/wiki/Mie_scattering] for the sky. Mie scattering results from light colliding with larger particles (like water). On earth, Mie scattering results in a whitish color around the sun and horizon.

---

Color mie_color = Color(0.69, 0.729, 0.812, 1) 

- void set_mie_color(value: Color)
- Color get_mie_color()

Controls the Color of the Mie scattering [https://en.wikipedia.org/wiki/Mie_scattering] effect. While not physically accurate, this allows for the creation of alien-looking planets.

---

float mie_eccentricity = 0.8 

- void set_mie_eccentricity(value: float)
- float get_mie_eccentricity()

Controls the direction of the Mie scattering [https://en.wikipedia.org/wiki/Mie_scattering]. A value of 1 means that when light hits a particle it's passing through straight forward. A value of -1 means that all light is scatter backwards.

---

Texture2D night_sky 

- void set_night_sky(value: Texture2D)
- Texture2D get_night_sky()

Texture2D for the night sky. This is added to the sky, so if it is bright enough, it may be visible during the day.

---

float rayleigh_coefficient = 2.0 

- void set_rayleigh_coefficient(value: float)
- float get_rayleigh_coefficient()

Controls the strength of the Rayleigh scattering [https://en.wikipedia.org/wiki/Rayleigh_scattering]. Rayleigh scattering results from light colliding with small particles. It is responsible for the blue color of the sky.

---

Color rayleigh_color = Color(0.3, 0.405, 0.6, 1) 

- void set_rayleigh_color(value: Color)
- Color get_rayleigh_color()

Controls the Color of the Rayleigh scattering [https://en.wikipedia.org/wiki/Rayleigh_scattering]. While not physically accurate, this allows for the creation of alien-looking planets. For example, setting this to a red Color results in a Mars-looking atmosphere with a corresponding blue sunset.

---

float sun_disk_scale = 1.0 

- void set_sun_disk_scale(value: float)
- float get_sun_disk_scale()

Sets the size of the sun disk. Default value is based on Sol's perceived size from Earth.

---

float turbidity = 10.0 

- void set_turbidity(value: float)
- float get_turbidity()

Sets the thickness of the atmosphere. High turbidity creates a foggy-looking atmosphere, while a low turbidity results in a clearer atmosphere.

---

bool use_debanding = true 

- void set_use_debanding(value: bool)
- bool get_use_debanding()

If true, enables debanding. Debanding adds a small amount of noise which helps reduce banding that appears from the smooth changes in color in the sky.
# PhysicsMaterial

Inherits: Resource < RefCounted < Object

Holds physics-related properties of a surface, namely its roughness and bounciness.

## Description

Holds physics-related properties of a surface, namely its roughness and bounciness. This class is used to apply these properties to a physics body.

## Properties

bool | absorbent | false
float | bounce | 0.0
float | friction | 1.0
bool | rough | false

---

## Property Descriptions

bool absorbent = false 

- void set_absorbent(value: bool)
- bool is_absorbent()

If true, subtracts the bounciness from the colliding object's bounciness instead of adding it.

---

float bounce = 0.0 

- void set_bounce(value: float)
- float get_bounce()

The body's bounciness. Values range from 0 (no bounce) to 1 (full bounciness).

Note: Even with bounce set to 1.0, some energy will be lost over time due to linear and angular damping. To have a physics body that preserves all its energy over time, set bounce to 1.0, the body's linear damp mode to Replace (if applicable), its linear damp to 0.0, its angular damp mode to Replace (if applicable), and its angular damp to 0.0.

---

float friction = 1.0 

- void set_friction(value: float)
- float get_friction()

The body's friction. Values range from 0 (frictionless) to 1 (maximum friction).

---

bool rough = false 

- void set_rough(value: bool)
- bool is_rough()

If true, the physics engine will use the friction of the object marked as "rough" when two objects collide. If false, the physics engine will use the lowest friction of all colliding objects instead. If true for both colliding objects, the physics engine will use the highest friction.
# PlaceholderCubemap

Inherits: PlaceholderTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

A Cubemap without image data.

## Description

This class replaces a Cubemap or a Cubemap-derived class in 2 conditions:

- In dedicated server mode, where the image data shouldn't affect game logic. This allows reducing the exported PCK's size significantly.
- When the Cubemap-derived class is missing, for example when using a different engine version.

Note: This class is not intended for rendering or for use in shaders. Operations like calculating UV are not guaranteed to work.
# PlaceholderCubemapArray

Inherits: PlaceholderTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

A CubemapArray without image data.

## Description

This class replaces a CubemapArray or a CubemapArray-derived class in 2 conditions:

- In dedicated server mode, where the image data shouldn't affect game logic. This allows reducing the exported PCK's size significantly.
- When the CubemapArray-derived class is missing, for example when using a different engine version.

Note: This class is not intended for rendering or for use in shaders. Operations like calculating UV are not guaranteed to work.
# PlaceholderMaterial

Inherits: Material < Resource < RefCounted < Object

Placeholder class for a material.

## Description

This class is used when loading a project that uses a Material subclass in 2 conditions:

- When running the project exported in dedicated server mode, only the texture's dimensions are kept (as they may be relied upon for gameplay purposes or positioning of other elements). This allows reducing the exported PCK's size significantly.
- When this subclass is missing due to using a different engine version or build (e.g. modules disabled).
# PlaceholderMesh

Inherits: Mesh < Resource < RefCounted < Object

Placeholder class for a mesh.

## Description

This class is used when loading a project that uses a Mesh subclass in 2 conditions:

- When running the project exported in dedicated server mode, only the texture's dimensions are kept (as they may be relied upon for gameplay purposes or positioning of other elements). This allows reducing the exported PCK's size significantly.
- When this subclass is missing due to using a different engine version or build (e.g. modules disabled).

## Properties

AABB | aabb | AABB(0, 0, 0, 0, 0, 0)

---

## Property Descriptions

AABB aabb = AABB(0, 0, 0, 0, 0, 0) 

- void set_aabb(value: AABB)
- AABB get_aabb()

The smallest AABB enclosing this mesh in local space.
# PlaceholderTexture2D

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Placeholder class for a 2-dimensional texture.

## Description

This class is used when loading a project that uses a Texture2D subclass in 2 conditions:

- When running the project exported in dedicated server mode, only the texture's dimensions are kept (as they may be relied upon for gameplay purposes or positioning of other elements). This allows reducing the exported PCK's size significantly.
- When this subclass is missing due to using a different engine version or build (e.g. modules disabled).

Note: This is not intended to be used as an actual texture for rendering. It is not guaranteed to work like one in shaders or materials (for example when calculating UV).

## Properties

bool | resource_local_to_scene | false (overrides Resource)
Vector2 | size | Vector2(1, 1)

---

## Property Descriptions

Vector2 size = Vector2(1, 1) 

- void set_size(value: Vector2)
- Vector2 get_size()

The texture's size (in pixels).
# PlaceholderTexture2DArray

Inherits: PlaceholderTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

Placeholder class for a 2-dimensional texture array.

## Description

This class is used when loading a project that uses a Texture2D subclass in 2 conditions:

- When running the project exported in dedicated server mode, only the texture's dimensions are kept (as they may be relied upon for gameplay purposes or positioning of other elements). This allows reducing the exported PCK's size significantly.
- When this subclass is missing due to using a different engine version or build (e.g. modules disabled).

Note: This is not intended to be used as an actual texture for rendering. It is not guaranteed to work like one in shaders or materials (for example when calculating UV).
# PlaceholderTexture3D

Inherits: Texture3D < Texture < Resource < RefCounted < Object

Placeholder class for a 3-dimensional texture.

## Description

This class is used when loading a project that uses a Texture3D subclass in 2 conditions:

- When running the project exported in dedicated server mode, only the texture's dimensions are kept (as they may be relied upon for gameplay purposes or positioning of other elements). This allows reducing the exported PCK's size significantly.
- When this subclass is missing due to using a different engine version or build (e.g. modules disabled).

Note: This is not intended to be used as an actual texture for rendering. It is not guaranteed to work like one in shaders or materials (for example when calculating UV).

## Properties

Vector3i | size | Vector3i(1, 1, 1)

---

## Property Descriptions

Vector3i size = Vector3i(1, 1, 1) 

- void set_size(value: Vector3i)
- Vector3i get_size()

The texture's size (in pixels).
# PlaceholderTextureLayered

Inherits: TextureLayered < Texture < Resource < RefCounted < Object

Inherited By: PlaceholderCubemap, PlaceholderCubemapArray, PlaceholderTexture2DArray

Placeholder class for a 2-dimensional texture array.

## Description

This class is used when loading a project that uses a TextureLayered subclass in 2 conditions:

- When running the project exported in dedicated server mode, only the texture's dimensions are kept (as they may be relied upon for gameplay purposes or positioning of other elements). This allows reducing the exported PCK's size significantly.
- When this subclass is missing due to using a different engine version or build (e.g. modules disabled).

Note: This is not intended to be used as an actual texture for rendering. It is not guaranteed to work like one in shaders or materials (for example when calculating UV).

## Properties

int | layers | 1
Vector2i | size | Vector2i(1, 1)

---

## Property Descriptions

int layers = 1 

- void set_layers(value: int)
- int get_layers()

The number of layers in the texture array.

---

Vector2i size = Vector2i(1, 1) 

- void set_size(value: Vector2i)
- Vector2i get_size()

The size of each texture layer (in pixels).
# PlaneMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Inherited By: QuadMesh

Class representing a planar PrimitiveMesh.

## Description

Class representing a planar PrimitiveMesh. This flat mesh does not have a thickness. By default, this mesh is aligned on the X and Z axes; this default rotation isn't suited for use with billboarded materials. For billboarded materials, change orientation to FACE_Z.

Note: When using a large textured PlaneMesh (e.g. as a floor), you may stumble upon UV jittering issues depending on the camera angle. To solve this, increase subdivide_depth and subdivide_width until you no longer notice UV jittering.

## Properties

Vector3 | center_offset | Vector3(0, 0, 0)
Orientation | orientation | 1
Vector2 | size | Vector2(2, 2)
int | subdivide_depth | 0
int | subdivide_width | 0

---

## Enumerations

enum Orientation
Orientation FACE_X = 0

PlaneMesh will face the positive X-axis.

Orientation FACE_Y = 1

PlaneMesh will face the positive Y-axis. This matches the behavior of the PlaneMesh in Godot 3.x.

Orientation FACE_Z = 2

PlaneMesh will face the positive Z-axis. This matches the behavior of the QuadMesh in Godot 3.x.

---

## Property Descriptions

Vector3 center_offset = Vector3(0, 0, 0) 

- void set_center_offset(value: Vector3)
- Vector3 get_center_offset()

Offset of the generated plane. Useful for particles.

---

Orientation orientation = 1 

- void set_orientation(value: Orientation)
- Orientation get_orientation()

Direction that the PlaneMesh is facing.

---

Vector2 size = Vector2(2, 2) 

- void set_size(value: Vector2)
- Vector2 get_size()

Size of the generated plane.

---

int subdivide_depth = 0 

- void set_subdivide_depth(value: int)
- int get_subdivide_depth()

Number of subdivision along the Z axis.

---

int subdivide_width = 0 

- void set_subdivide_width(value: int)
- int get_subdivide_width()

Number of subdivision along the X axis.
# PointMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Mesh with a single point primitive.

## Description

A PointMesh is a primitive mesh composed of a single point. Instead of relying on triangles, points are rendered as a single rectangle on the screen with a constant size. They are intended to be used with particle systems, but can also be used as a cheap way to render billboarded sprites (for example in a point cloud).

In order to be displayed, point meshes must be used with a material that has a point size. The point size can be accessed in a shader with the POINT_SIZE built-in, or in a BaseMaterial3D by setting the BaseMaterial3D.use_point_size and BaseMaterial3D.point_size properties.

Note: When using point meshes, properties that normally affect vertices will be ignored, including BaseMaterial3D.billboard_mode, BaseMaterial3D.grow, and BaseMaterial3D.cull_mode.
# PolygonOccluder3D

Inherits: Occluder3D < Resource < RefCounted < Object

Flat 2D polygon shape for use with occlusion culling in OccluderInstance3D.

## Description

PolygonOccluder3D stores a polygon shape that can be used by the engine's occlusion culling system. When an OccluderInstance3D with a PolygonOccluder3D is selected in the editor, an editor will appear at the top of the 3D viewport so you can add/remove points. All points must be placed on the same 2D plane, which means it is not possible to create arbitrary 3D shapes with a single PolygonOccluder3D. To use arbitrary 3D shapes as occluders, use ArrayOccluder3D or OccluderInstance3D's baking feature instead.

See OccluderInstance3D's documentation for instructions on setting up occlusion culling.

## Tutorials

- Occlusion culling

## Properties

PackedVector2Array | polygon | PackedVector2Array()

---

## Property Descriptions

PackedVector2Array polygon = PackedVector2Array() 

- void set_polygon(value: PackedVector2Array)
- PackedVector2Array get_polygon()

The polygon to use for occlusion culling. The polygon can be convex or concave, but it should have as few points as possible to maximize performance.

The polygon must not have intersecting lines. Otherwise, triangulation will fail (with an error message printed).

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.
# PolygonPathFinder

Inherits: Resource < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

PackedVector2Array | find_path(from: Vector2, to: Vector2)
Rect2 | get_bounds() const
Vector2 | get_closest_point(point: Vector2) const
PackedVector2Array | get_intersections(from: Vector2, to: Vector2) const
float | get_point_penalty(idx: int) const
bool | is_point_inside(point: Vector2) const
void | set_point_penalty(idx: int, penalty: float)
void | setup(points: PackedVector2Array, connections: PackedInt32Array)

---

## Method Descriptions

PackedVector2Array find_path(from: Vector2, to: Vector2) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Rect2 get_bounds() const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector2 get_closest_point(point: Vector2) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedVector2Array get_intersections(from: Vector2, to: Vector2) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float get_point_penalty(idx: int) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool is_point_inside(point: Vector2) const 

Returns true if point falls inside the polygon area.

```
var polygon_path_finder = PolygonPathFinder.new()
var points = [Vector2(0.0, 0.0), Vector2(1.0, 0.0), Vector2(0.0, 1.0)]
var connections = [0, 1, 1, 2, 2, 0]
polygon_path_finder.setup(points, connections)
print(polygon_path_finder.is_point_inside(Vector2(0.2, 0.2))) # Prints true
print(polygon_path_finder.is_point_inside(Vector2(1.0, 1.0))) # Prints false
```

```
var polygonPathFinder = new PolygonPathFinder();
Vector2[] points =
[
    new Vector2(0.0f, 0.0f),
    new Vector2(1.0f, 0.0f),
    new Vector2(0.0f, 1.0f)
];
int[] connections = [0, 1, 1, 2, 2, 0];
polygonPathFinder.Setup(points, connections);
GD.Print(polygonPathFinder.IsPointInside(new Vector2(0.2f, 0.2f))); // Prints True
GD.Print(polygonPathFinder.IsPointInside(new Vector2(1.0f, 1.0f))); // Prints False
```

---

void set_point_penalty(idx: int, penalty: float) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void setup(points: PackedVector2Array, connections: PackedInt32Array) 

Sets up PolygonPathFinder with an array of points that define the vertices of the polygon, and an array of indices that determine the edges of the polygon.

The length of connections must be even, returns an error if odd.

```
var polygon_path_finder = PolygonPathFinder.new()
var points = [Vector2(0.0, 0.0), Vector2(1.0, 0.0), Vector2(0.0, 1.0)]
var connections = [0, 1, 1, 2, 2, 0]
polygon_path_finder.setup(points, connections)
```

```
var polygonPathFinder = new PolygonPathFinder();
Vector2[] points =
[
    new Vector2(0.0f, 0.0f),
    new Vector2(1.0f, 0.0f),
    new Vector2(0.0f, 1.0f)
];
int[] connections = [0, 1, 1, 2, 2, 0];
polygonPathFinder.Setup(points, connections);
```
# PortableCompressedTexture2D

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Provides a compressed texture for disk and/or VRAM in a way that is portable.

## Description

This class allows storing compressed textures as self contained (not imported) resources.

For 2D usage (compressed on disk, uncompressed on VRAM), the lossy and lossless modes are recommended. For 3D usage (compressed on VRAM) it depends on the target platform.

If you intend to only use desktop, S3TC or BPTC are recommended. For only mobile, ETC2 is recommended.

For portable, self contained 3D textures that work on both desktop and mobile, Basis Universal is recommended (although it has a small quality cost and longer compression time as a tradeoff).

This resource is intended to be created from code.

## Properties

bool | keep_compressed_buffer | false
bool | resource_local_to_scene | false (overrides Resource)
Vector2 | size_override | Vector2(0, 0)

## Methods

void | create_from_image(image: Image, compression_mode: CompressionMode, normal_map: bool = false, lossy_quality: float = 0.8)
CompressionMode | get_compression_mode() const
bool | is_keeping_all_compressed_buffers() static
void | set_basisu_compressor_params(uastc_level: int, rdo_quality_loss: float)
void | set_keep_all_compressed_buffers(keep: bool) static

---

## Enumerations

enum CompressionMode
CompressionMode COMPRESSION_MODE_LOSSLESS = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CompressionMode COMPRESSION_MODE_LOSSY = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CompressionMode COMPRESSION_MODE_BASIS_UNIVERSAL = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CompressionMode COMPRESSION_MODE_S3TC = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CompressionMode COMPRESSION_MODE_ETC2 = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CompressionMode COMPRESSION_MODE_BPTC = 5

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CompressionMode COMPRESSION_MODE_ASTC = 6

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Property Descriptions

bool keep_compressed_buffer = false 

- void set_keep_compressed_buffer(value: bool)
- bool is_keeping_compressed_buffer()

If true, when running in the editor, this texture will keep the source-compressed data in memory, allowing the data to persist after loading. Otherwise, the source-compressed data is lost after loading and the texture can't be re-saved.

Note: This property must be set before create_from_image() for this to work.

---

Vector2 size_override = Vector2(0, 0) 

- void set_size_override(value: Vector2)
- Vector2 get_size_override()

Allows overriding the texture's size (for 2D only).

---

## Method Descriptions

void create_from_image(image: Image, compression_mode: CompressionMode, normal_map: bool = false, lossy_quality: float = 0.8) 

Initializes the compressed texture from a base image. The compression mode must be provided.

normal_map is recommended to ensure optimum quality if this image will be used as a normal map.

If lossy compression is requested, the quality setting can optionally be provided. This maps to Lossy WebP compression quality.

---

CompressionMode get_compression_mode() const 

Return the compression mode used (valid after initialized).

---

bool is_keeping_all_compressed_buffers() static 

Returns true if the flag is overridden for all textures of this type.

---

void set_basisu_compressor_params(uastc_level: int, rdo_quality_loss: float) 

Sets the compressor parameters for Basis Universal compression. See also the settings in ResourceImporterTexture.

Note: This method must be called before create_from_image() for this to work.

---

void set_keep_all_compressed_buffers(keep: bool) static 

If keep is true, overrides the flag globally for all textures of this type. This is used primarily by the editor.
# PrimitiveMesh

Inherits: Mesh < Resource < RefCounted < Object

Inherited By: BoxMesh, CapsuleMesh, CylinderMesh, PlaneMesh, PointMesh, PrismMesh, RibbonTrailMesh, SphereMesh, TextMesh, TorusMesh, TubeTrailMesh

Base class for all primitive meshes. Handles applying a Material to a primitive mesh.

## Description

Base class for all primitive meshes. Handles applying a Material to a primitive mesh. Examples include BoxMesh, CapsuleMesh, CylinderMesh, PlaneMesh, PrismMesh, and SphereMesh.

## Properties

bool | add_uv2 | false
AABB | custom_aabb | AABB(0, 0, 0, 0, 0, 0)
bool | flip_faces | false
Material | material |
float | uv2_padding | 2.0

## Methods

Array | _create_mesh_array() virtual const
Array | get_mesh_arrays() const
void | request_update()

---

## Property Descriptions

bool add_uv2 = false 

- void set_add_uv2(value: bool)
- bool get_add_uv2()

If set, generates UV2 UV coordinates applying a padding using the uv2_padding setting. UV2 is needed for lightmapping.

---

AABB custom_aabb = AABB(0, 0, 0, 0, 0, 0) 

- void set_custom_aabb(value: AABB)
- AABB get_custom_aabb()

Overrides the AABB with one defined by user for use with frustum culling. Especially useful to avoid unexpected culling when using a shader to offset vertices.

---

bool flip_faces = false 

- void set_flip_faces(value: bool)
- bool get_flip_faces()

If true, the order of the vertices in each triangle is reversed, resulting in the backside of the mesh being drawn.

This gives the same result as using BaseMaterial3D.CULL_FRONT in BaseMaterial3D.cull_mode.

---

Material material 

- void set_material(value: Material)
- Material get_material()

The current Material of the primitive mesh.

---

float uv2_padding = 2.0 

- void set_uv2_padding(value: float)
- float get_uv2_padding()

If add_uv2 is set, specifies the padding in pixels applied along seams of the mesh. Lower padding values allow making better use of the lightmap texture (resulting in higher texel density), but may introduce visible lightmap bleeding along edges.

If the size of the lightmap texture can't be determined when generating the mesh, UV2 is calculated assuming a texture size of 1024x1024.

---

## Method Descriptions

Array _create_mesh_array() virtual const 

Override this method to customize how this primitive mesh should be generated. Should return an Array where each element is another Array of values required for the mesh (see the ArrayType constants).

---

Array get_mesh_arrays() const 

Returns the mesh arrays used to make up the surface of this primitive mesh.

Example: Pass the result to ArrayMesh.add_surface_from_arrays() to create a new surface:

```
var c = CylinderMesh.new()
var arr_mesh = ArrayMesh.new()
arr_mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, c.get_mesh_arrays())
```

```
var c = new CylinderMesh();
var arrMesh = new ArrayMesh();
arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, c.GetMeshArrays());
```

---

void request_update() 

Request an update of this primitive mesh based on its properties.
# PrismMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Class representing a prism-shaped PrimitiveMesh.

## Description

Class representing a prism-shaped PrimitiveMesh.

## Properties

float | left_to_right | 0.5
Vector3 | size | Vector3(1, 1, 1)
int | subdivide_depth | 0
int | subdivide_height | 0
int | subdivide_width | 0

---

## Property Descriptions

float left_to_right = 0.5 

- void set_left_to_right(value: float)
- float get_left_to_right()

Displacement of the upper edge along the X axis. 0.0 positions edge straight above the bottom-left edge.

---

Vector3 size = Vector3(1, 1, 1) 

- void set_size(value: Vector3)
- Vector3 get_size()

Size of the prism.

---

int subdivide_depth = 0 

- void set_subdivide_depth(value: int)
- int get_subdivide_depth()

Number of added edge loops along the Z axis.

---

int subdivide_height = 0 

- void set_subdivide_height(value: int)
- int get_subdivide_height()

Number of added edge loops along the Y axis.

---

int subdivide_width = 0 

- void set_subdivide_width(value: int)
- int get_subdivide_width()

Number of added edge loops along the X axis.
# ProceduralSkyMaterial

Inherits: Material < Resource < RefCounted < Object

A material that defines a simple sky for a Sky resource.

## Description

ProceduralSkyMaterial provides a way to create an effective background quickly by defining procedural parameters for the sun, the sky and the ground. The sky and ground are defined by a main color, a color at the horizon, and an easing curve to interpolate between them. Suns are described by a position in the sky, a color, and a max angle from the sun at which the easing curve ends. The max angle therefore defines the size of the sun in the sky.

ProceduralSkyMaterial supports up to 4 suns, using the color, and energy, direction, and angular distance of the first four DirectionalLight3D nodes in the scene. This means that the suns are defined individually by the properties of their corresponding DirectionalLight3Ds and globally by sun_angle_max and sun_curve.

ProceduralSkyMaterial uses a lightweight shader to draw the sky and is therefore suited for real-time updates. This makes it a great option for a sky that is simple and computationally cheap, but unrealistic. If you need a more realistic procedural option, use PhysicalSkyMaterial.

## Properties

float | energy_multiplier | 1.0
Color | ground_bottom_color | Color(0.2, 0.169, 0.133, 1)
float | ground_curve | 0.02
float | ground_energy_multiplier | 1.0
Color | ground_horizon_color | Color(0.6463, 0.6558, 0.6708, 1)
Texture2D | sky_cover |
Color | sky_cover_modulate | Color(1, 1, 1, 1)
float | sky_curve | 0.15
float | sky_energy_multiplier | 1.0
Color | sky_horizon_color | Color(0.6463, 0.6558, 0.6708, 1)
Color | sky_top_color | Color(0.385, 0.454, 0.55, 1)
float | sun_angle_max | 30.0
float | sun_curve | 0.15
bool | use_debanding | true

---

## Property Descriptions

float energy_multiplier = 1.0 

- void set_energy_multiplier(value: float)
- float get_energy_multiplier()

The sky's overall brightness multiplier. Higher values result in a brighter sky.

---

Color ground_bottom_color = Color(0.2, 0.169, 0.133, 1) 

- void set_ground_bottom_color(value: Color)
- Color get_ground_bottom_color()

Color of the ground at the bottom. Blends with ground_horizon_color.

---

float ground_curve = 0.02 

- void set_ground_curve(value: float)
- float get_ground_curve()

How quickly the ground_horizon_color fades into the ground_bottom_color.

---

float ground_energy_multiplier = 1.0 

- void set_ground_energy_multiplier(value: float)
- float get_ground_energy_multiplier()

Multiplier for ground color. A higher value will make the ground brighter.

---

Color ground_horizon_color = Color(0.6463, 0.6558, 0.6708, 1) 

- void set_ground_horizon_color(value: Color)
- Color get_ground_horizon_color()

Color of the ground at the horizon. Blends with ground_bottom_color.

---

Texture2D sky_cover 

- void set_sky_cover(value: Texture2D)
- Texture2D get_sky_cover()

The sky cover texture to use. This texture must use an equirectangular projection (similar to PanoramaSkyMaterial). The texture's colors will be added to the existing sky color, and will be multiplied by sky_energy_multiplier and sky_cover_modulate. This is mainly suited to displaying stars at night, but it can also be used to display clouds at day or night (with a non-physically-accurate look).

---

Color sky_cover_modulate = Color(1, 1, 1, 1) 

- void set_sky_cover_modulate(value: Color)
- Color get_sky_cover_modulate()

The tint to apply to the sky_cover texture. This can be used to change the sky cover's colors or opacity independently of the sky energy, which is useful for day/night or weather transitions. Only effective if a texture is defined in sky_cover.

---

float sky_curve = 0.15 

- void set_sky_curve(value: float)
- float get_sky_curve()

How quickly the sky_horizon_color fades into the sky_top_color.

---

float sky_energy_multiplier = 1.0 

- void set_sky_energy_multiplier(value: float)
- float get_sky_energy_multiplier()

Multiplier for sky color. A higher value will make the sky brighter.

---

Color sky_horizon_color = Color(0.6463, 0.6558, 0.6708, 1) 

- void set_sky_horizon_color(value: Color)
- Color get_sky_horizon_color()

Color of the sky at the horizon. Blends with sky_top_color.

---

Color sky_top_color = Color(0.385, 0.454, 0.55, 1) 

- void set_sky_top_color(value: Color)
- Color get_sky_top_color()

Color of the sky at the top. Blends with sky_horizon_color.

---

float sun_angle_max = 30.0 

- void set_sun_angle_max(value: float)
- float get_sun_angle_max()

Distance from center of sun where it fades out completely.

---

float sun_curve = 0.15 

- void set_sun_curve(value: float)
- float get_sun_curve()

How quickly the sun fades away between the edge of the sun disk and sun_angle_max.

---

bool use_debanding = true 

- void set_use_debanding(value: bool)
- bool get_use_debanding()

If true, enables debanding. Debanding adds a small amount of noise which helps reduce banding that appears from the smooth changes in color in the sky.
# QuadMesh

Inherits: PlaneMesh < PrimitiveMesh < Mesh < Resource < RefCounted < Object

Class representing a square mesh facing the camera.

## Description

Class representing a square PrimitiveMesh. This flat mesh does not have a thickness. By default, this mesh is aligned on the X and Y axes; this rotation is more suited for use with billboarded materials. A QuadMesh is equivalent to a PlaneMesh except its default PlaneMesh.orientation is PlaneMesh.FACE_Z.

## Tutorials

- GUI in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2807]
- 2D in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2803]

## Properties

Orientation | orientation | 2 (overrides PlaneMesh)
Vector2 | size | Vector2(1, 1) (overrides PlaneMesh)
# QuadOccluder3D

Inherits: Occluder3D < Resource < RefCounted < Object

Flat plane shape for use with occlusion culling in OccluderInstance3D.

## Description

QuadOccluder3D stores a flat plane shape that can be used by the engine's occlusion culling system. See also PolygonOccluder3D if you need to customize the quad's shape.

See OccluderInstance3D's documentation for instructions on setting up occlusion culling.

## Tutorials

- Occlusion culling

## Properties

Vector2 | size | Vector2(1, 1)

---

## Property Descriptions

Vector2 size = Vector2(1, 1) 

- void set_size(value: Vector2)
- Vector2 get_size()

The quad's size in 3D units.
# RDShaderFile

Inherits: Resource < RefCounted < Object

Compiled shader file in SPIR-V form (used by RenderingDevice). Not to be confused with Godot's own Shader.

## Description

Compiled shader file in SPIR-V form.

See also RDShaderSource. RDShaderFile is only meant to be used with the RenderingDevice API. It should not be confused with Godot's own Shader resource, which is what Godot's various nodes use for high-level shader programming.

## Properties

String | base_error | ""

## Methods

RDShaderSPIRV | get_spirv(version: StringName = &"") const
Array[StringName] | get_version_list() const
void | set_bytecode(bytecode: RDShaderSPIRV, version: StringName = &"")

---

## Property Descriptions

String base_error = "" 

- void set_base_error(value: String)
- String get_base_error()

The base compilation error message, which indicates errors not related to a specific shader stage if non-empty. If empty, shader compilation is not necessarily successful (check RDShaderSPIRV's error message members).

---

## Method Descriptions

RDShaderSPIRV get_spirv(version: StringName = &"") const 

Returns the SPIR-V intermediate representation for the specified shader version.

---

Array[StringName] get_version_list() const 

Returns the list of compiled versions for this shader.

---

void set_bytecode(bytecode: RDShaderSPIRV, version: StringName = &"") 

Sets the SPIR-V bytecode that will be compiled for the specified version.
