# RDShaderSPIRV

Inherits: Resource < RefCounted < Object

SPIR-V intermediate representation as part of an RDShaderFile (used by RenderingDevice).

## Description

RDShaderSPIRV represents an RDShaderFile's SPIR-V [https://www.khronos.org/spir/] code for various shader stages, as well as possible compilation error messages. SPIR-V is a low-level intermediate shader representation. This intermediate representation is not used directly by GPUs for rendering, but it can be compiled into binary shaders that GPUs can understand. Unlike compiled shaders, SPIR-V is portable across GPU models and driver versions.

This object is used by RenderingDevice.

## Properties

PackedByteArray | bytecode_any_hit | PackedByteArray()
PackedByteArray | bytecode_closest_hit | PackedByteArray()
PackedByteArray | bytecode_compute | PackedByteArray()
PackedByteArray | bytecode_fragment | PackedByteArray()
PackedByteArray | bytecode_intersection | PackedByteArray()
PackedByteArray | bytecode_miss | PackedByteArray()
PackedByteArray | bytecode_raygen | PackedByteArray()
PackedByteArray | bytecode_tesselation_control | PackedByteArray()
PackedByteArray | bytecode_tesselation_evaluation | PackedByteArray()
PackedByteArray | bytecode_vertex | PackedByteArray()
String | compile_error_any_hit | ""
String | compile_error_closest_hit | ""
String | compile_error_compute | ""
String | compile_error_fragment | ""
String | compile_error_intersection | ""
String | compile_error_miss | ""
String | compile_error_raygen | ""
String | compile_error_tesselation_control | ""
String | compile_error_tesselation_evaluation | ""
String | compile_error_vertex | ""

## Methods

PackedByteArray | get_stage_bytecode(stage: ShaderStage) const
String | get_stage_compile_error(stage: ShaderStage) const
void | set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
void | set_stage_compile_error(stage: ShaderStage, compile_error: String)

---

## Property Descriptions

PackedByteArray bytecode_any_hit = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the any hit shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_closest_hit = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the closest hit shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_compute = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the compute shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_fragment = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the fragment shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_intersection = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the intersection shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_miss = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the miss shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_raygen = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the ray generation shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_tesselation_control = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the tessellation control shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_tesselation_evaluation = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the tessellation evaluation shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

PackedByteArray bytecode_vertex = PackedByteArray() 

- void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray)
- PackedByteArray get_stage_bytecode(stage: ShaderStage) const

The SPIR-V bytecode for the vertex shader stage.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

String compile_error_any_hit = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the any hit shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_closest_hit = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the closest hit shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_compute = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the compute shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_fragment = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the fragment shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_intersection = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the intersection shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_miss = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the miss shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_raygen = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the ray generation shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_tesselation_control = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the tessellation control shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_tesselation_evaluation = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the tessellation evaluation shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

String compile_error_vertex = "" 

- void set_stage_compile_error(stage: ShaderStage, compile_error: String)
- String get_stage_compile_error(stage: ShaderStage) const

The compilation error message for the vertex shader stage (set by the SPIR-V compiler and Godot). If empty, shader compilation was successful.

---

## Method Descriptions

PackedByteArray get_stage_bytecode(stage: ShaderStage) const 

Equivalent to getting one of bytecode_compute, bytecode_fragment, bytecode_tesselation_control, bytecode_tesselation_evaluation, bytecode_vertex.

---

String get_stage_compile_error(stage: ShaderStage) const 

Returns the compilation error message for the given shader stage. Equivalent to getting one of compile_error_compute, compile_error_fragment, compile_error_tesselation_control, compile_error_tesselation_evaluation, compile_error_vertex.

---

void set_stage_bytecode(stage: ShaderStage, bytecode: PackedByteArray) 

Sets the SPIR-V bytecode for the given shader stage. Equivalent to setting one of bytecode_compute, bytecode_fragment, bytecode_tesselation_control, bytecode_tesselation_evaluation, bytecode_vertex.

---

void set_stage_compile_error(stage: ShaderStage, compile_error: String) 

Sets the compilation error message for the given shader stage to compile_error. Equivalent to setting one of compile_error_compute, compile_error_fragment, compile_error_tesselation_control, compile_error_tesselation_evaluation, compile_error_vertex.
# RectangleShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D rectangle shape used for physics collision.

## Description

A 2D rectangle shape, intended for use in physics. Usually used to provide a shape for a CollisionShape2D.

Performance: RectangleShape2D is fast to check collisions against. It is faster than CapsuleShape2D, but slower than CircleShape2D.

## Tutorials

- 2D Pong Demo [https://godotengine.org/asset-library/asset/2728]
- 2D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2719]

## Properties

Vector2 | size | Vector2(20, 20)

---

## Property Descriptions

Vector2 size = Vector2(20, 20) 

- void set_size(value: Vector2)
- Vector2 get_size()

The rectangle's width and height.
# RibbonTrailMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Represents a straight ribbon-shaped PrimitiveMesh with variable width.

## Description

RibbonTrailMesh represents a straight ribbon-shaped mesh with variable width. The ribbon is composed of a number of flat or cross-shaped sections, each with the same section_length and number of section_segments. A curve is sampled along the total length of the ribbon, meaning that the curve determines the size of the ribbon along its length.

This primitive mesh is usually used for particle trails.

## Tutorials

- 3D Particle trails
- Particle systems (3D)

## Properties

Curve | curve |
float | section_length | 0.2
int | section_segments | 3
int | sections | 5
Shape | shape | 1
float | size | 1.0

---

## Enumerations

enum Shape
Shape SHAPE_FLAT = 0

Gives the mesh a single flat face.

Shape SHAPE_CROSS = 1

Gives the mesh two perpendicular flat faces, making a cross shape.

---

## Property Descriptions

Curve curve 

- void set_curve(value: Curve)
- Curve get_curve()

Determines the size of the ribbon along its length. The size of a particular section segment is obtained by multiplying the baseline size by the value of this curve at the given distance. For values smaller than 0, the faces will be inverted. Should be a unit Curve.

---

float section_length = 0.2 

- void set_section_length(value: float)
- float get_section_length()

The length of a section of the ribbon.

---

int section_segments = 3 

- void set_section_segments(value: int)
- int get_section_segments()

The number of segments in a section. The curve is sampled on each segment to determine its size. Higher values result in a more detailed ribbon at the cost of performance.

---

int sections = 5 

- void set_sections(value: int)
- int get_sections()

The total number of sections on the ribbon.

---

Shape shape = 1 

- void set_shape(value: Shape)
- Shape get_shape()

Determines the shape of the ribbon.

---

float size = 1.0 

- void set_size(value: float)
- float get_size()

The baseline size of the ribbon. The size of a particular section segment is obtained by multiplying this size by the value of the curve at the given distance.
# RichTextEffect

Inherits: Resource < RefCounted < Object

A custom effect for a RichTextLabel.

## Description

A custom effect for a RichTextLabel, which can be loaded in the RichTextLabel inspector or using RichTextLabel.install_effect().

Note: For a RichTextEffect to be usable, a BBCode tag must be defined as a member variable called bbcode in the script.

```
# The RichTextEffect will be usable like this: `[example]Some text[/example]`
var bbcode = "example"
```

```
// The RichTextEffect will be usable like this: `[example]Some text[/example]`
string bbcode = "example";
```

Note: As soon as a RichTextLabel contains at least one RichTextEffect, it will continuously process the effect unless the project is paused. This may impact battery life negatively.

## Tutorials

- BBCode in RichTextLabel

## Methods

bool | _process_custom_fx(char_fx: CharFXTransform) virtual const

---

## Method Descriptions

bool _process_custom_fx(char_fx: CharFXTransform) virtual const 

Override this method to modify properties in char_fx. The method must return true if the character could be transformed successfully. If the method returns false, it will skip transformation to avoid displaying broken text.
# SceneReplicationConfig

Inherits: Resource < RefCounted < Object

Configuration for properties to synchronize with a MultiplayerSynchronizer.

## Methods

void | add_property(path: NodePath, index: int = -1)
Array[NodePath] | get_properties() const
bool | has_property(path: NodePath) const
int | property_get_index(path: NodePath) const
ReplicationMode | property_get_replication_mode(path: NodePath)
bool | property_get_spawn(path: NodePath)
bool | property_get_sync(path: NodePath)
bool | property_get_watch(path: NodePath)
void | property_set_replication_mode(path: NodePath, mode: ReplicationMode)
void | property_set_spawn(path: NodePath, enabled: bool)
void | property_set_sync(path: NodePath, enabled: bool)
void | property_set_watch(path: NodePath, enabled: bool)
void | remove_property(path: NodePath)

---

## Enumerations

enum ReplicationMode
ReplicationMode REPLICATION_MODE_NEVER = 0

Do not keep the given property synchronized.

ReplicationMode REPLICATION_MODE_ALWAYS = 1

Replicate the given property on process by constantly sending updates using unreliable transfer mode.

ReplicationMode REPLICATION_MODE_ON_CHANGE = 2

Replicate the given property on process by sending updates using reliable transfer mode when its value changes.

---

## Method Descriptions

void add_property(path: NodePath, index: int = -1) 

Adds the property identified by the given path to the list of the properties being synchronized, optionally passing an index.

Note: For details on restrictions and limitations on property synchronization, see MultiplayerSynchronizer.

---

Array[NodePath] get_properties() const 

Returns a list of synchronized property NodePaths.

---

bool has_property(path: NodePath) const 

Returns true if the given path is configured for synchronization.

---

int property_get_index(path: NodePath) const 

Finds the index of the given path.

---

ReplicationMode property_get_replication_mode(path: NodePath) 

Returns the replication mode for the property identified by the given path.

---

bool property_get_spawn(path: NodePath) 

Returns true if the property identified by the given path is configured to be synchronized on spawn.

---

bool property_get_sync(path: NodePath) 

Deprecated: Use property_get_replication_mode() instead.

Returns true if the property identified by the given path is configured to be synchronized on process.

---

bool property_get_watch(path: NodePath) 

Deprecated: Use property_get_replication_mode() instead.

Returns true if the property identified by the given path is configured to be reliably synchronized when changes are detected on process.

---

void property_set_replication_mode(path: NodePath, mode: ReplicationMode) 

Sets the synchronization mode for the property identified by the given path.

---

void property_set_spawn(path: NodePath, enabled: bool) 

Sets whether the property identified by the given path is configured to be synchronized on spawn.

---

void property_set_sync(path: NodePath, enabled: bool) 

Deprecated: Use property_set_replication_mode() with REPLICATION_MODE_ALWAYS instead.

Sets whether the property identified by the given path is configured to be synchronized on process.

---

void property_set_watch(path: NodePath, enabled: bool) 

Deprecated: Use property_set_replication_mode() with REPLICATION_MODE_ON_CHANGE instead.

Sets whether the property identified by the given path is configured to be reliably synchronized when changes are detected on process.

---

void remove_property(path: NodePath) 

Removes the property identified by the given path from the configuration.
# Script

Inherits: Resource < RefCounted < Object

Inherited By: CSharpScript, GDScript, ScriptExtension

A class stored as a resource.

## Description

A class stored as a resource. A script extends the functionality of all objects that instantiate it.

This is the base class for all scripts and should not be used directly. Trying to create a new script with this class will result in an error.

The new method of a script subclass creates a new instance. Object.set_script() extends an existing object, if that object's class matches one of the script's base classes.

## Tutorials

- Scripting documentation index

## Properties

String | source_code

## Methods

bool | can_instantiate() const
Script | get_base_script() const
StringName | get_global_name() const
StringName | get_instance_base_type() const
Variant | get_property_default_value(property: StringName)
Variant | get_rpc_config() const
Dictionary | get_script_constant_map()
Array[Dictionary] | get_script_method_list()
Array[Dictionary] | get_script_property_list()
Array[Dictionary] | get_script_signal_list()
bool | has_script_method(method_name: StringName) const
bool | has_script_signal(signal_name: StringName) const
bool | has_source_code() const
bool | instance_has(base_object: Object) const
bool | is_abstract() const
bool | is_tool() const
Error | reload(keep_state: bool = false)

---

## Property Descriptions

String source_code 

- void set_source_code(value: String)
- String get_source_code()

The script source code or an empty string if source code is not available. When set, does not reload the class implementation automatically.

---

## Method Descriptions

bool can_instantiate() const 

Returns true if the script can be instantiated.

---

Script get_base_script() const 

Returns the script directly inherited by this script.

---

StringName get_global_name() const 

Returns the class name associated with the script, if there is one. Returns an empty string otherwise.

To give the script a global name, you can use the class_name keyword in GDScript and the [GlobalClass] attribute in C#.

```
class_name MyNode
extends Node
```

```
using Godot;
[GlobalClass]
public partial class MyNode : Node
{
}
```

---

StringName get_instance_base_type() const 

Returns the script's base type.

---

Variant get_property_default_value(property: StringName) 

Returns the default value of the specified property.

---

Variant get_rpc_config() const 

Returns a Dictionary mapping method names to their RPC configuration defined by this script.

---

Dictionary get_script_constant_map() 

Returns a dictionary containing constant names and their values.

---

Array[Dictionary] get_script_method_list() 

Returns the list of methods in this Script.

Note: The dictionaries returned by this method are formatted identically to those returned by Object.get_method_list().

---

Array[Dictionary] get_script_property_list() 

Returns the list of properties in this Script.

Note: The dictionaries returned by this method are formatted identically to those returned by Object.get_property_list().

---

Array[Dictionary] get_script_signal_list() 

Returns the list of signals defined in this Script.

Note: The dictionaries returned by this method are formatted identically to those returned by Object.get_signal_list().

---

bool has_script_method(method_name: StringName) const 

Returns true if the script, or a base class, defines a method with the given name.

---

bool has_script_signal(signal_name: StringName) const 

Returns true if the script, or a base class, defines a signal with the given name.

---

bool has_source_code() const 

Returns true if the script contains non-empty source code.

Note: If a script does not have source code, this does not mean that it is invalid or unusable. For example, a GDScript that was exported with binary tokenization has no source code, but still behaves as expected and could be instantiated. This can be checked with can_instantiate().

---

bool instance_has(base_object: Object) const 

Deprecated: Compare this script with Object.get_script() instead.

Returns true if base_object is an instance of this script.

---

bool is_abstract() const 

Returns true if the script is an abstract script. An abstract script does not have a constructor and cannot be instantiated.

---

bool is_tool() const 

Returns true if the script is a tool script. A tool script can run in the editor.

---

Error reload(keep_state: bool = false) 

Reloads the script's class implementation. Returns an error code.
# ScriptExtension

Inherits: Script < Resource < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

bool | _can_instantiate() virtual required const
bool | _editor_can_reload_from_file() virtual required
Script | _get_base_script() virtual required const
String | _get_class_icon_path() virtual const
Dictionary | _get_constants() virtual required const
StringName | _get_doc_class_name() virtual required const
Array[Dictionary] | _get_documentation() virtual required const
StringName | _get_global_name() virtual required const
StringName | _get_instance_base_type() virtual required const
ScriptLanguage | _get_language() virtual required const
int | _get_member_line(member: StringName) virtual required const
Array[StringName] | _get_members() virtual required const
Dictionary | _get_method_info(method: StringName) virtual required const
Variant | _get_property_default_value(property: StringName) virtual required const
Variant | _get_rpc_config() virtual required const
Variant | _get_script_method_argument_count(method: StringName) virtual const
Array[Dictionary] | _get_script_method_list() virtual required const
Array[Dictionary] | _get_script_property_list() virtual required const
Array[Dictionary] | _get_script_signal_list() virtual required const
String | _get_source_code() virtual required const
bool | _has_method(method: StringName) virtual required const
bool | _has_property_default_value(property: StringName) virtual required const
bool | _has_script_signal(signal: StringName) virtual required const
bool | _has_source_code() virtual required const
bool | _has_static_method(method: StringName) virtual required const
bool | _inherits_script(script: Script) virtual required const
void* | _instance_create(for_object: Object) virtual required const
bool | _instance_has(object: Object) virtual const
bool | _is_abstract() virtual const
bool | _is_placeholder_fallback_enabled() virtual required const
bool | _is_tool() virtual required const
bool | _is_valid() virtual required const
void | _placeholder_erased(placeholder: void*) virtual
void* | _placeholder_instance_create(for_object: Object) virtual required const
Error | _reload(keep_state: bool) virtual required
void | _set_source_code(code: String) virtual required
void | _update_exports() virtual required

---

## Method Descriptions

bool _can_instantiate() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _editor_can_reload_from_file() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Script _get_base_script() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _get_class_icon_path() virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _get_constants() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

StringName _get_doc_class_name() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[Dictionary] _get_documentation() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

StringName _get_global_name() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

StringName _get_instance_base_type() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

ScriptLanguage _get_language() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_member_line(member: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[StringName] _get_members() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _get_method_info(method: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _get_property_default_value(property: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _get_rpc_config() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _get_script_method_argument_count(method: StringName) virtual const 

Return the expected argument count for the given method, or null if it can't be determined (which will then fall back to the default behavior).

---

Array[Dictionary] _get_script_method_list() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[Dictionary] _get_script_property_list() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[Dictionary] _get_script_signal_list() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _get_source_code() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _has_method(method: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _has_property_default_value(property: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _has_script_signal(signal: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _has_source_code() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _has_static_method(method: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _inherits_script(script: Script) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void* _instance_create(for_object: Object) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _instance_has(object: Object) virtual const 

Deprecated: This method is not called by the engine.

---

bool _is_abstract() virtual const 

Returns true if the script is an abstract script. Abstract scripts cannot be instantiated directly, instead other scripts should inherit them. Abstract scripts will be either unselectable or hidden in the Create New Node dialog (unselectable if there are non-abstract classes inheriting it, otherwise hidden).

---

bool _is_placeholder_fallback_enabled() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_tool() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_valid() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _placeholder_erased(placeholder: void*) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void* _placeholder_instance_create(for_object: Object) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _reload(keep_state: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_source_code(code: String) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _update_exports() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# SegmentShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D line segment shape used for physics collision.

## Description

A 2D line segment shape, intended for use in physics. Usually used to provide a shape for a CollisionShape2D.

## Properties

Vector2 | a | Vector2(0, 0)
Vector2 | b | Vector2(0, 10)

---

## Property Descriptions

Vector2 a = Vector2(0, 0) 

- void set_a(value: Vector2)
- Vector2 get_a()

The segment's first point position.

---

Vector2 b = Vector2(0, 10) 

- void set_b(value: Vector2)
- Vector2 get_b()

The segment's second point position.
# SeparationRayShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D ray shape used for physics collision that tries to separate itself from any collider.

## Description

A 2D ray shape, intended for use in physics. Usually used to provide a shape for a CollisionShape2D. When a SeparationRayShape2D collides with an object, it tries to separate itself from it by moving its endpoint to the collision point. For example, a SeparationRayShape2D next to a character can allow it to instantly move up when touching stairs.

## Properties

float | length | 20.0
bool | slide_on_slope | false

---

## Property Descriptions

float length = 20.0 

- void set_length(value: float)
- float get_length()

The ray's length.

---

bool slide_on_slope = false 

- void set_slide_on_slope(value: bool)
- bool get_slide_on_slope()

If false (default), the shape always separates and returns a normal along its own direction.

If true, the shape can return the correct normal and separate in any direction, allowing sliding motion on slopes.
# SeparationRayShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D ray shape used for physics collision that tries to separate itself from any collider.

## Description

A 3D ray shape, intended for use in physics. Usually used to provide a shape for a CollisionShape3D. When a SeparationRayShape3D collides with an object, it tries to separate itself from it by moving its endpoint to the collision point. For example, a SeparationRayShape3D next to a character can allow it to instantly move up when touching stairs.

## Properties

float | length | 1.0
bool | slide_on_slope | false

---

## Property Descriptions

float length = 1.0 

- void set_length(value: float)
- float get_length()

The ray's length.

---

bool slide_on_slope = false 

- void set_slide_on_slope(value: bool)
- bool get_slide_on_slope()

If false (default), the shape always separates and returns a normal along its own direction.

If true, the shape can return the correct normal and separate in any direction, allowing sliding motion on slopes.
# Shader

Inherits: Resource < RefCounted < Object

Inherited By: VisualShader

A shader implemented in the Godot shading language.

## Description

A custom shader program implemented in the Godot shading language, saved with the .gdshader extension.

This class is used by a ShaderMaterial and allows you to write your own custom behavior for rendering visual items or updating particle information. For a detailed explanation and usage, please see the tutorials linked below.

## Tutorials

- Shaders documentation index

## Properties

String | code | ""

## Methods

Texture | get_default_texture_parameter(name: StringName, index: int = 0) const
Mode | get_mode() const
Array | get_shader_uniform_list(get_groups: bool = false)
void | inspect_native_shader_code()
void | set_default_texture_parameter(name: StringName, texture: Texture, index: int = 0)

---

## Enumerations

enum Mode
Mode MODE_SPATIAL = 0

Mode used to draw all 3D objects.

Mode MODE_CANVAS_ITEM = 1

Mode used to draw all 2D objects.

Mode MODE_PARTICLES = 2

Mode used to calculate particle information on a per-particle basis. Not used for drawing.

Mode MODE_SKY = 3

Mode used for drawing skies. Only works with shaders attached to Sky objects.

Mode MODE_FOG = 4

Mode used for setting the color and density of volumetric fog effect.

Mode MODE_TEXTURE_BLIT = 5

Mode used for drawing to DrawableTexture resources via blit calls.

---

## Property Descriptions

String code = "" 

- void set_code(value: String)
- String get_code()

Returns the shader's code as the user has written it, not the full generated code used internally.

---

## Method Descriptions

Texture get_default_texture_parameter(name: StringName, index: int = 0) const 

Returns the texture that is set as default for the specified parameter.

Note: name must match the name of the uniform in the code exactly.

Note: If the sampler array is used use index to access the specified texture.

---

Mode get_mode() const 

Returns the shader mode for the shader.

---

Array get_shader_uniform_list(get_groups: bool = false) 

Returns the list of shader uniforms that can be assigned to a ShaderMaterial, for use with ShaderMaterial.set_shader_parameter() and ShaderMaterial.get_shader_parameter(). The parameters returned are contained in dictionaries in a similar format to the ones returned by Object.get_property_list().

If argument get_groups is true, parameter grouping hints are also included in the list.

---

void inspect_native_shader_code() 

Only available when running in the editor. Opens a popup that visualizes the generated shader code, including all variants and internal shader code. See also Material.inspect_native_shader_code().

---

void set_default_texture_parameter(name: StringName, texture: Texture, index: int = 0) 

Sets the default texture to be used with a texture uniform. The default is used if a texture is not set in the ShaderMaterial.

Note: name must match the name of the uniform in the code exactly.

Note: If the sampler array is used use index to access the specified texture.
# ShaderInclude

Inherits: Resource < RefCounted < Object

A snippet of shader code to be included in a Shader with #include.

## Description

A shader include file, saved with the .gdshaderinc extension. This class allows you to define a custom shader snippet that can be included in a Shader by using the preprocessor directive #include, followed by the file path (e.g. #include "res://shader_lib.gdshaderinc"). The snippet doesn't have to be a valid shader on its own.

## Tutorials

- Shader preprocessor

## Properties

String | code | ""

---

## Property Descriptions

String code = "" 

- void set_code(value: String)
- String get_code()

Returns the code of the shader include file. The returned text is what the user has written, not the full generated code used internally.
# ShaderMaterial

Inherits: Material < Resource < RefCounted < Object

A material defined by a custom Shader program and the values of its shader parameters.

## Description

A material that uses a custom Shader program to render visual items (canvas items, meshes, skies, fog), or to process particles. Compared to other materials, ShaderMaterial gives deeper control over the generated shader code. For more information, see the shaders documentation index below.

Multiple ShaderMaterials can use the same shader and configure different values for the shader uniforms.

Note: For performance reasons, the Resource.changed signal is only emitted when the Resource.resource_name changes. Only in editor, it is also emitted for shader changes.

## Tutorials

- Shaders documentation index

## Properties

Shader | shader

## Methods

Variant | get_shader_parameter(param: StringName) const
void | set_shader_parameter(param: StringName, value: Variant)

---

## Property Descriptions

Shader shader 

- void set_shader(value: Shader)
- Shader get_shader()

The Shader program used to render this material.

---

## Method Descriptions

Variant get_shader_parameter(param: StringName) const 

Returns the current value set for this material of a uniform in the shader.

---

void set_shader_parameter(param: StringName, value: Variant) 

Changes the value set for this material of a uniform in the shader.

Note: param is case-sensitive and must match the name of the uniform in the code exactly (not the capitalized name in the inspector).

Note: Changes to the shader uniform will be effective on all instances using this ShaderMaterial. To prevent this, use per-instance uniforms with CanvasItem.set_instance_shader_parameter(), GeometryInstance3D.set_instance_shader_parameter() or duplicate the ShaderMaterial resource using Resource.duplicate(). Per-instance uniforms allow for better shader reuse and are therefore faster, so they should be preferred over duplicating the ShaderMaterial when possible.
# Shape2D

Inherits: Resource < RefCounted < Object

Inherited By: CapsuleShape2D, CircleShape2D, ConcavePolygonShape2D, ConvexPolygonShape2D, RectangleShape2D, SegmentShape2D, SeparationRayShape2D, WorldBoundaryShape2D

Abstract base class for 2D shapes used for physics collision.

## Description

Abstract base class for all 2D shapes, intended for use in physics.

Performance: Primitive shapes, especially CircleShape2D, are fast to check collisions against. ConvexPolygonShape2D is slower, and ConcavePolygonShape2D is the slowest.

## Tutorials

- Physics introduction

## Properties

float | custom_solver_bias | 0.0

## Methods

bool | collide(local_xform: Transform2D, with_shape: Shape2D, shape_xform: Transform2D)
PackedVector2Array | collide_and_get_contacts(local_xform: Transform2D, with_shape: Shape2D, shape_xform: Transform2D)
bool | collide_with_motion(local_xform: Transform2D, local_motion: Vector2, with_shape: Shape2D, shape_xform: Transform2D, shape_motion: Vector2)
PackedVector2Array | collide_with_motion_and_get_contacts(local_xform: Transform2D, local_motion: Vector2, with_shape: Shape2D, shape_xform: Transform2D, shape_motion: Vector2)
void | draw(canvas_item: RID, color: Color)
Rect2 | get_rect() const

---

## Property Descriptions

float custom_solver_bias = 0.0 

- void set_custom_solver_bias(value: float)
- float get_custom_solver_bias()

The shape's custom solver bias. Defines how much bodies react to enforce contact separation when this shape is involved.

When set to 0, the default value from ProjectSettings.physics/2d/solver/default_contact_bias is used.

---

## Method Descriptions

bool collide(local_xform: Transform2D, with_shape: Shape2D, shape_xform: Transform2D) 

Returns true if this shape is colliding with another.

This method needs the transformation matrix for this shape (local_xform), the shape to check collisions with (with_shape), and the transformation matrix of that shape (shape_xform).

---

PackedVector2Array collide_and_get_contacts(local_xform: Transform2D, with_shape: Shape2D, shape_xform: Transform2D) 

Returns a list of contact point pairs where this shape touches another.

If there are no collisions, the returned list is empty. Otherwise, the returned list contains contact points arranged in pairs, with entries alternating between points on the boundary of this shape and points on the boundary of with_shape.

A collision pair A, B can be used to calculate the collision normal with (B - A).normalized(), and the collision depth with (B - A).length(). This information is typically used to separate shapes, particularly in collision solvers.

This method needs the transformation matrix for this shape (local_xform), the shape to check collisions with (with_shape), and the transformation matrix of that shape (shape_xform).

---

bool collide_with_motion(local_xform: Transform2D, local_motion: Vector2, with_shape: Shape2D, shape_xform: Transform2D, shape_motion: Vector2) 

Returns whether this shape would collide with another, if a given movement was applied.

This method needs the transformation matrix for this shape (local_xform), the movement to test on this shape (local_motion), the shape to check collisions with (with_shape), the transformation matrix of that shape (shape_xform), and the movement to test onto the other object (shape_motion).

---

PackedVector2Array collide_with_motion_and_get_contacts(local_xform: Transform2D, local_motion: Vector2, with_shape: Shape2D, shape_xform: Transform2D, shape_motion: Vector2) 

Returns a list of contact point pairs where this shape would touch another, if a given movement was applied.

If there would be no collisions, the returned list is empty. Otherwise, the returned list contains contact points arranged in pairs, with entries alternating between points on the boundary of this shape and points on the boundary of with_shape.

A collision pair A, B can be used to calculate the collision normal with (B - A).normalized(), and the collision depth with (B - A).length(). This information is typically used to separate shapes, particularly in collision solvers.

This method needs the transformation matrix for this shape (local_xform), the movement to test on this shape (local_motion), the shape to check collisions with (with_shape), the transformation matrix of that shape (shape_xform), and the movement to test onto the other object (shape_motion).

---

void draw(canvas_item: RID, color: Color) 

Draws a solid shape onto a CanvasItem with the RenderingServer API filled with the specified color. The exact drawing method is specific for each shape and cannot be configured.

---

Rect2 get_rect() const 

Returns a Rect2 representing the shapes boundary.
# Shape3D

Inherits: Resource < RefCounted < Object

Inherited By: BoxShape3D, CapsuleShape3D, ConcavePolygonShape3D, ConvexPolygonShape3D, CylinderShape3D, HeightMapShape3D, SeparationRayShape3D, SphereShape3D, WorldBoundaryShape3D

Abstract base class for 3D shapes used for physics collision.

## Description

Abstract base class for all 3D shapes, intended for use in physics.

Performance: Primitive shapes, especially SphereShape3D, are fast to check collisions against. ConvexPolygonShape3D and HeightMapShape3D are slower, and ConcavePolygonShape3D is the slowest.

## Tutorials

- Physics introduction

## Properties

float | custom_solver_bias | 0.0
float | margin | 0.04

## Methods

ArrayMesh | get_debug_mesh()

---

## Property Descriptions

float custom_solver_bias = 0.0 

- void set_custom_solver_bias(value: float)
- float get_custom_solver_bias()

The shape's custom solver bias. Defines how much bodies react to enforce contact separation when this shape is involved.

When set to 0, the default value from ProjectSettings.physics/3d/solver/default_contact_bias is used.

Note: custom_solver_bias is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

float margin = 0.04 

- void set_margin(value: float)
- float get_margin()

The collision margin for the shape. This is not used in Godot Physics.

Collision margins allow collision detection to be more efficient by adding an extra shell around shapes. Collision algorithms are more expensive when objects overlap by more than their margin, so a higher value for margins is better for performance, at the cost of accuracy around edges as it makes them less sharp.

---

## Method Descriptions

ArrayMesh get_debug_mesh() 

Returns the ArrayMesh used to draw the debug collision for this Shape3D.
# Shortcut

Inherits: Resource < RefCounted < Object

A shortcut for binding input.

## Description

Shortcuts (also known as hotkeys) are containers of InputEvent resources. They are commonly used to interact with a Control element from an InputEvent.

One shortcut can contain multiple InputEvent resources, making it possible to trigger one action with multiple different inputs.

Example: Capture the Ctrl + S shortcut using a Shortcut resource:

```
extends Node
var save_shortcut = Shortcut.new()
func _ready():
    var key_event = InputEventKey.new()
    key_event.keycode = KEY_S
    key_event.ctrl_pressed = true
    key_event.command_or_control_autoremap = true # Swaps Ctrl for Command on Mac.
    save_shortcut.events = [key_event]
func _input(event):
    if save_shortcut.matches_event(event) and event.is_pressed() and not event.is_echo():
        print("Save shortcut pressed!")
        get_viewport().set_input_as_handled()
```

```
using Godot;
public partial class MyNode : Node
{
    private readonly Shortcut _saveShortcut = new Shortcut();
    public override void _Ready()
    {
        InputEventKey keyEvent = new InputEventKey
        {
            Keycode = Key.S,
            CtrlPressed = true,
            CommandOrControlAutoremap = true, // Swaps Ctrl for Command on Mac.
        };
        _saveShortcut.Events = [keyEvent];
    }
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent &&
            _saveShortcut.MatchesEvent(@event) &&
            keyEvent.Pressed && !keyEvent.Echo)
        {
            GD.Print("Save shortcut pressed!");
            GetViewport().SetInputAsHandled();
        }
    }
}
```

## Properties

Array | events | []

## Methods

String | get_as_text() const
bool | has_valid_event() const
bool | matches_event(event: InputEvent) const

---

## Property Descriptions

Array events = [] 

- void set_events(value: Array)
- Array get_events()

The shortcut's InputEvent array.

Generally the InputEvent used is an InputEventKey, though it can be any InputEvent, including an InputEventAction.

---

## Method Descriptions

String get_as_text() const 

Returns the shortcut's first valid InputEvent as a String.

---

bool has_valid_event() const 

Returns whether events contains an InputEvent which is valid.

---

bool matches_event(event: InputEvent) const 

Returns whether any InputEvent in events equals event. This uses InputEvent.is_match() to compare events.
# SkeletonModification2D

Experimental: This class may be changed or removed in future versions.

Inherits: Resource < RefCounted < Object

Inherited By: SkeletonModification2DCCDIK, SkeletonModification2DFABRIK, SkeletonModification2DJiggle, SkeletonModification2DLookAt, SkeletonModification2DPhysicalBones, SkeletonModification2DStackHolder, SkeletonModification2DTwoBoneIK

Base class for resources that operate on Bone2Ds in a Skeleton2D.

## Description

This resource provides an interface that can be expanded so code that operates on Bone2D nodes in a Skeleton2D can be mixed and matched together to create complex interactions.

This is used to provide Godot with a flexible and powerful Inverse Kinematics solution that can be adapted for many different uses.

## Properties

bool | enabled | true
int | execution_mode | 0

## Methods

void | _draw_editor_gizmo() virtual
void | _execute(delta: float) virtual
void | _setup_modification(modification_stack: SkeletonModificationStack2D) virtual
float | clamp_angle(angle: float, min: float, max: float, invert: bool)
bool | get_editor_draw_gizmo() const
bool | get_is_setup() const
SkeletonModificationStack2D | get_modification_stack()
void | set_editor_draw_gizmo(draw_gizmo: bool)
void | set_is_setup(is_setup: bool)

---

## Property Descriptions

bool enabled = true 

- void set_enabled(value: bool)
- bool get_enabled()

If true, the modification's _execute() function will be called by the SkeletonModificationStack2D.

---

int execution_mode = 0 

- void set_execution_mode(value: int)
- int get_execution_mode()

The execution mode for the modification. This tells the modification stack when to execute the modification. Some modifications have settings that are only available in certain execution modes.

---

## Method Descriptions

void _draw_editor_gizmo() virtual 

Used for drawing editor-only modification gizmos. This function will only be called in the Godot editor and can be overridden to draw custom gizmos.

Note: You will need to use the Skeleton2D from SkeletonModificationStack2D.get_skeleton() and it's draw functions, as the SkeletonModification2D resource cannot draw on its own.

---

void _execute(delta: float) virtual 

Executes the given modification. This is where the modification performs whatever function it is designed to do.

---

void _setup_modification(modification_stack: SkeletonModificationStack2D) virtual 

Called when the modification is setup. This is where the modification performs initialization.

---

float clamp_angle(angle: float, min: float, max: float, invert: bool) 

Takes an angle and clamps it so it is within the passed-in min and max range. invert will inversely clamp the angle, clamping it to the range outside of the given bounds.

---

bool get_editor_draw_gizmo() const 

Returns whether this modification will call _draw_editor_gizmo() in the Godot editor to draw modification-specific gizmos.

---

bool get_is_setup() const 

Returns whether this modification has been successfully setup or not.

---

SkeletonModificationStack2D get_modification_stack() 

Returns the SkeletonModificationStack2D that this modification is bound to. Through the modification stack, you can access the Skeleton2D the modification is operating on.

---

void set_editor_draw_gizmo(draw_gizmo: bool) 

Sets whether this modification will call _draw_editor_gizmo() in the Godot editor to draw modification-specific gizmos.

---

void set_is_setup(is_setup: bool) 

Manually allows you to set the setup state of the modification. This function should only rarely be used, as the SkeletonModificationStack2D the modification is bound to should handle setting the modification up.
# SkeletonModification2DCCDIK

Experimental: This class may be changed or removed in future versions.

Inherits: SkeletonModification2D < Resource < RefCounted < Object

A modification that uses CCDIK to manipulate a series of bones to reach a target in 2D.

## Description

This SkeletonModification2D uses an algorithm called Cyclic Coordinate Descent Inverse Kinematics, or CCDIK, to manipulate a chain of bones in a Skeleton2D so it reaches a defined target.

CCDIK works by rotating a set of bones, typically called a "bone chain", on a single axis. Each bone is rotated to face the target from the tip (by default), which over a chain of bones allow it to rotate properly to reach the target. Because the bones only rotate on a single axis, CCDIK can look more robotic than other IK solvers.

Note: The CCDIK modifier has ccdik_joints, which are the data objects that hold the data for each joint in the CCDIK chain. This is different from a bone! CCDIK joints hold the data needed for each bone in the bone chain used by CCDIK.

CCDIK also fully supports angle constraints, allowing for more control over how a solution is met.

## Properties

int | ccdik_data_chain_length | 0
NodePath | target_nodepath | NodePath("")
NodePath | tip_nodepath | NodePath("")

## Methods

NodePath | get_ccdik_joint_bone2d_node(joint_idx: int) const
int | get_ccdik_joint_bone_index(joint_idx: int) const
bool | get_ccdik_joint_constraint_angle_invert(joint_idx: int) const
float | get_ccdik_joint_constraint_angle_max(joint_idx: int) const
float | get_ccdik_joint_constraint_angle_min(joint_idx: int) const
bool | get_ccdik_joint_enable_constraint(joint_idx: int) const
bool | get_ccdik_joint_rotate_from_joint(joint_idx: int) const
void | set_ccdik_joint_bone2d_node(joint_idx: int, bone2d_nodepath: NodePath)
void | set_ccdik_joint_bone_index(joint_idx: int, bone_idx: int)
void | set_ccdik_joint_constraint_angle_invert(joint_idx: int, invert: bool)
void | set_ccdik_joint_constraint_angle_max(joint_idx: int, angle_max: float)
void | set_ccdik_joint_constraint_angle_min(joint_idx: int, angle_min: float)
void | set_ccdik_joint_enable_constraint(joint_idx: int, enable_constraint: bool)
void | set_ccdik_joint_rotate_from_joint(joint_idx: int, rotate_from_joint: bool)

---

## Property Descriptions

int ccdik_data_chain_length = 0 

- void set_ccdik_data_chain_length(value: int)
- int get_ccdik_data_chain_length()

The number of CCDIK joints in the CCDIK modification.

---

NodePath target_nodepath = NodePath("") 

- void set_target_node(value: NodePath)
- NodePath get_target_node()

The NodePath to the node that is the target for the CCDIK modification. This node is what the CCDIK chain will attempt to rotate the bone chain to.

---

NodePath tip_nodepath = NodePath("") 

- void set_tip_node(value: NodePath)
- NodePath get_tip_node()

The end position of the CCDIK chain. Typically, this should be a child of a Bone2D node attached to the final Bone2D in the CCDIK chain.

---

## Method Descriptions

NodePath get_ccdik_joint_bone2d_node(joint_idx: int) const 

Returns the Bone2D node assigned to the CCDIK joint at joint_idx.

---

int get_ccdik_joint_bone_index(joint_idx: int) const 

Returns the index of the Bone2D node assigned to the CCDIK joint at joint_idx.

---

bool get_ccdik_joint_constraint_angle_invert(joint_idx: int) const 

Returns whether the CCDIK joint at joint_idx uses an inverted joint constraint. See set_ccdik_joint_constraint_angle_invert() for details.

---

float get_ccdik_joint_constraint_angle_max(joint_idx: int) const 

Returns the maximum angle constraint for the joint at joint_idx.

---

float get_ccdik_joint_constraint_angle_min(joint_idx: int) const 

Returns the minimum angle constraint for the joint at joint_idx.

---

bool get_ccdik_joint_enable_constraint(joint_idx: int) const 

Returns whether angle constraints on the CCDIK joint at joint_idx are enabled.

---

bool get_ccdik_joint_rotate_from_joint(joint_idx: int) const 

Returns whether the joint at joint_idx is set to rotate from the joint, true, or to rotate from the tip, false. The default is to rotate from the tip.

---

void set_ccdik_joint_bone2d_node(joint_idx: int, bone2d_nodepath: NodePath) 

Sets the Bone2D node assigned to the CCDIK joint at joint_idx.

---

void set_ccdik_joint_bone_index(joint_idx: int, bone_idx: int) 

Sets the bone index, bone_idx, of the CCDIK joint at joint_idx. When possible, this will also update the bone2d_node of the CCDIK joint based on data provided by the linked skeleton.

---

void set_ccdik_joint_constraint_angle_invert(joint_idx: int, invert: bool) 

Sets whether the CCDIK joint at joint_idx uses an inverted joint constraint.

An inverted joint constraint only constraints the CCDIK joint to the angles outside of the inputted minimum and maximum angles. For this reason, it is referred to as an inverted joint constraint, as it constraints the joint to the outside of the inputted values.

---

void set_ccdik_joint_constraint_angle_max(joint_idx: int, angle_max: float) 

Sets the maximum angle constraint for the joint at joint_idx.

---

void set_ccdik_joint_constraint_angle_min(joint_idx: int, angle_min: float) 

Sets the minimum angle constraint for the joint at joint_idx.

---

void set_ccdik_joint_enable_constraint(joint_idx: int, enable_constraint: bool) 

Determines whether angle constraints on the CCDIK joint at joint_idx are enabled. When true, constraints will be enabled and taken into account when solving.

---

void set_ccdik_joint_rotate_from_joint(joint_idx: int, rotate_from_joint: bool) 

Sets whether the joint at joint_idx is set to rotate from the joint, true, or to rotate from the tip, false.
# SkeletonModification2DFABRIK

Experimental: This class may be changed or removed in future versions.

Inherits: SkeletonModification2D < Resource < RefCounted < Object

A modification that uses FABRIK to manipulate a series of Bone2D nodes to reach a target.

## Description

This SkeletonModification2D uses an algorithm called Forward And Backward Reaching Inverse Kinematics, or FABRIK, to rotate a bone chain so that it reaches a target.

FABRIK works by knowing the positions and lengths of a series of bones, typically called a "bone chain". It first starts by running a forward pass, which places the final bone at the target's position. Then all other bones are moved towards the tip bone, so they stay at the defined bone length away. Then a backwards pass is performed, where the root/first bone in the FABRIK chain is placed back at the origin. Then all other bones are moved so they stay at the defined bone length away. This positions the bone chain so that it reaches the target when possible, but all of the bones stay the correct length away from each other.

Because of how FABRIK works, it often gives more natural results than those seen in SkeletonModification2DCCDIK.

Note: The FABRIK modifier has fabrik_joints, which are the data objects that hold the data for each joint in the FABRIK chain. This is different from Bone2D nodes! FABRIK joints hold the data needed for each Bone2D in the bone chain used by FABRIK.

To help control how the FABRIK joints move, a magnet vector can be passed, which can nudge the bones in a certain direction prior to solving, giving a level of control over the final result.

## Properties

int | fabrik_data_chain_length | 0
NodePath | target_nodepath | NodePath("")

## Methods

NodePath | get_fabrik_joint_bone2d_node(joint_idx: int) const
int | get_fabrik_joint_bone_index(joint_idx: int) const
Vector2 | get_fabrik_joint_magnet_position(joint_idx: int) const
bool | get_fabrik_joint_use_target_rotation(joint_idx: int) const
void | set_fabrik_joint_bone2d_node(joint_idx: int, bone2d_nodepath: NodePath)
void | set_fabrik_joint_bone_index(joint_idx: int, bone_idx: int)
void | set_fabrik_joint_magnet_position(joint_idx: int, magnet_position: Vector2)
void | set_fabrik_joint_use_target_rotation(joint_idx: int, use_target_rotation: bool)

---

## Property Descriptions

int fabrik_data_chain_length = 0 

- void set_fabrik_data_chain_length(value: int)
- int get_fabrik_data_chain_length()

The number of FABRIK joints in the FABRIK modification.

---

NodePath target_nodepath = NodePath("") 

- void set_target_node(value: NodePath)
- NodePath get_target_node()

The NodePath to the node that is the target for the FABRIK modification. This node is what the FABRIK chain will attempt to rotate the bone chain to.

---

## Method Descriptions

NodePath get_fabrik_joint_bone2d_node(joint_idx: int) const 

Returns the Bone2D node assigned to the FABRIK joint at joint_idx.

---

int get_fabrik_joint_bone_index(joint_idx: int) const 

Returns the index of the Bone2D node assigned to the FABRIK joint at joint_idx.

---

Vector2 get_fabrik_joint_magnet_position(joint_idx: int) const 

Returns the magnet position vector for the joint at joint_idx.

---

bool get_fabrik_joint_use_target_rotation(joint_idx: int) const 

Returns whether the joint is using the target's rotation rather than allowing FABRIK to rotate the joint. This option only applies to the tip/final joint in the chain.

---

void set_fabrik_joint_bone2d_node(joint_idx: int, bone2d_nodepath: NodePath) 

Sets the Bone2D node assigned to the FABRIK joint at joint_idx.

---

void set_fabrik_joint_bone_index(joint_idx: int, bone_idx: int) 

Sets the bone index, bone_idx, of the FABRIK joint at joint_idx. When possible, this will also update the bone2d_node of the FABRIK joint based on data provided by the linked skeleton.

---

void set_fabrik_joint_magnet_position(joint_idx: int, magnet_position: Vector2) 

Sets the magnet position vector for the joint at joint_idx.

---

void set_fabrik_joint_use_target_rotation(joint_idx: int, use_target_rotation: bool) 

Sets whether the joint at joint_idx will use the target node's rotation rather than letting FABRIK rotate the node.

Note: This option only works for the tip/final joint in the chain. For all other nodes, this option will be ignored.
# SkeletonModification2DJiggle

Experimental: This class may be changed or removed in future versions.

Inherits: SkeletonModification2D < Resource < RefCounted < Object

A modification that jiggles Bone2D nodes as they move towards a target.

## Description

This modification moves a series of bones, typically called a bone chain, towards a target. What makes this modification special is that it calculates the velocity and acceleration for each bone in the bone chain, and runs a very light physics-like calculation using the inputted values. This allows the bones to overshoot the target and "jiggle" around. It can be configured to act more like a spring, or sway around like cloth might.

This modification is useful for adding additional motion to things like hair, the edges of clothing, and more. It has several settings to that allow control over how the joint moves when the target moves.

Note: The Jiggle modifier has jiggle_joints, which are the data objects that hold the data for each joint in the Jiggle chain. This is different from than Bone2D nodes! Jiggle joints hold the data needed for each Bone2D in the bone chain used by the Jiggle modification.

## Properties

float | damping | 0.75
Vector2 | gravity | Vector2(0, 6)
int | jiggle_data_chain_length | 0
float | mass | 0.75
float | stiffness | 3.0
NodePath | target_nodepath | NodePath("")
bool | use_gravity | false

## Methods

int | get_collision_mask() const
NodePath | get_jiggle_joint_bone2d_node(joint_idx: int) const
int | get_jiggle_joint_bone_index(joint_idx: int) const
float | get_jiggle_joint_damping(joint_idx: int) const
Vector2 | get_jiggle_joint_gravity(joint_idx: int) const
float | get_jiggle_joint_mass(joint_idx: int) const
bool | get_jiggle_joint_override(joint_idx: int) const
float | get_jiggle_joint_stiffness(joint_idx: int) const
bool | get_jiggle_joint_use_gravity(joint_idx: int) const
bool | get_use_colliders() const
void | reset()
void | set_collision_mask(collision_mask: int)
void | set_jiggle_joint_bone2d_node(joint_idx: int, bone2d_node: NodePath)
void | set_jiggle_joint_bone_index(joint_idx: int, bone_idx: int)
void | set_jiggle_joint_damping(joint_idx: int, damping: float)
void | set_jiggle_joint_gravity(joint_idx: int, gravity: Vector2)
void | set_jiggle_joint_mass(joint_idx: int, mass: float)
void | set_jiggle_joint_override(joint_idx: int, override: bool)
void | set_jiggle_joint_stiffness(joint_idx: int, stiffness: float)
void | set_jiggle_joint_use_gravity(joint_idx: int, use_gravity: bool)
void | set_use_colliders(use_colliders: bool)

---

## Property Descriptions

float damping = 0.75 

- void set_damping(value: float)
- float get_damping()

The default amount of damping applied to the Jiggle joints, if they are not overridden. Higher values lead to more of the calculated velocity being applied.

---

Vector2 gravity = Vector2(0, 6) 

- void set_gravity(value: Vector2)
- Vector2 get_gravity()

The default amount of gravity applied to the Jiggle joints, if they are not overridden.

---

int jiggle_data_chain_length = 0 

- void set_jiggle_data_chain_length(value: int)
- int get_jiggle_data_chain_length()

The amount of Jiggle joints in the Jiggle modification.

---

float mass = 0.75 

- void set_mass(value: float)
- float get_mass()

The default amount of mass assigned to the Jiggle joints, if they are not overridden. Higher values lead to faster movements and more overshooting.

---

float stiffness = 3.0 

- void set_stiffness(value: float)
- float get_stiffness()

The default amount of stiffness assigned to the Jiggle joints, if they are not overridden. Higher values act more like springs, quickly moving into the correct position.

---

NodePath target_nodepath = NodePath("") 

- void set_target_node(value: NodePath)
- NodePath get_target_node()

The NodePath to the node that is the target for the Jiggle modification. This node is what the Jiggle chain will attempt to rotate the bone chain to.

---

bool use_gravity = false 

- void set_use_gravity(value: bool)
- bool get_use_gravity()

Whether the gravity vector, gravity, should be applied to the Jiggle joints, assuming they are not overriding the default settings.

---

## Method Descriptions

int get_collision_mask() const 

Returns the collision mask used by the Jiggle modifier when collisions are enabled.

---

NodePath get_jiggle_joint_bone2d_node(joint_idx: int) const 

Returns the Bone2D node assigned to the Jiggle joint at joint_idx.

---

int get_jiggle_joint_bone_index(joint_idx: int) const 

Returns the index of the Bone2D node assigned to the Jiggle joint at joint_idx.

---

float get_jiggle_joint_damping(joint_idx: int) const 

Returns the amount of damping of the Jiggle joint at joint_idx.

---

Vector2 get_jiggle_joint_gravity(joint_idx: int) const 

Returns a Vector2 representing the amount of gravity the Jiggle joint at joint_idx is influenced by.

---

float get_jiggle_joint_mass(joint_idx: int) const 

Returns the amount of mass of the jiggle joint at joint_idx.

---

bool get_jiggle_joint_override(joint_idx: int) const 

Returns a boolean that indicates whether the joint at joint_idx is overriding the default Jiggle joint data defined in the modification.

---

float get_jiggle_joint_stiffness(joint_idx: int) const 

Returns the stiffness of the Jiggle joint at joint_idx.

---

bool get_jiggle_joint_use_gravity(joint_idx: int) const 

Returns a boolean that indicates whether the joint at joint_idx is using gravity or not.

---

bool get_use_colliders() const 

Returns whether the jiggle modifier is taking physics colliders into account when solving.

---

void reset() 

Resets the internal jiggle simulation state to the current bone positions, clearing velocity, acceleration, and accumulated forces.

---

void set_collision_mask(collision_mask: int) 

Sets the collision mask that the Jiggle modifier will use when reacting to colliders, if the Jiggle modifier is set to take colliders into account.

---

void set_jiggle_joint_bone2d_node(joint_idx: int, bone2d_node: NodePath) 

Sets the Bone2D node assigned to the Jiggle joint at joint_idx.

---

void set_jiggle_joint_bone_index(joint_idx: int, bone_idx: int) 

Sets the bone index, bone_idx, of the Jiggle joint at joint_idx. When possible, this will also update the bone2d_node of the Jiggle joint based on data provided by the linked skeleton.

---

void set_jiggle_joint_damping(joint_idx: int, damping: float) 

Sets the amount of damping of the Jiggle joint at joint_idx.

---

void set_jiggle_joint_gravity(joint_idx: int, gravity: Vector2) 

Sets the gravity vector of the Jiggle joint at joint_idx.

---

void set_jiggle_joint_mass(joint_idx: int, mass: float) 

Sets the of mass of the Jiggle joint at joint_idx.

---

void set_jiggle_joint_override(joint_idx: int, override: bool) 

Sets whether the Jiggle joint at joint_idx should override the default Jiggle joint settings. Setting this to true will make the joint use its own settings rather than the default ones attached to the modification.

---

void set_jiggle_joint_stiffness(joint_idx: int, stiffness: float) 

Sets the of stiffness of the Jiggle joint at joint_idx.

---

void set_jiggle_joint_use_gravity(joint_idx: int, use_gravity: bool) 

Sets whether the Jiggle joint at joint_idx should use gravity.

---

void set_use_colliders(use_colliders: bool) 

If true, the Jiggle modifier will take colliders into account, keeping them from entering into these collision objects.
# SkeletonModification2DLookAt

Experimental: This class may be changed or removed in future versions.

Inherits: SkeletonModification2D < Resource < RefCounted < Object

A modification that rotates a Bone2D node to look at a target.

## Description

This SkeletonModification2D rotates a bone to look a target. This is extremely helpful for moving character's head to look at the player, rotating a turret to look at a target, or any other case where you want to make a bone rotate towards something quickly and easily.

## Properties

NodePath | bone2d_node | NodePath("")
int | bone_index | -1
NodePath | target_nodepath | NodePath("")

## Methods

float | get_additional_rotation() const
bool | get_constraint_angle_invert() const
float | get_constraint_angle_max() const
float | get_constraint_angle_min() const
bool | get_enable_constraint() const
void | set_additional_rotation(rotation: float)
void | set_constraint_angle_invert(invert: bool)
void | set_constraint_angle_max(angle_max: float)
void | set_constraint_angle_min(angle_min: float)
void | set_enable_constraint(enable_constraint: bool)

---

## Property Descriptions

NodePath bone2d_node = NodePath("") 

- void set_bone2d_node(value: NodePath)
- NodePath get_bone2d_node()

The Bone2D node that the modification will operate on.

---

int bone_index = -1 

- void set_bone_index(value: int)
- int get_bone_index()

The index of the Bone2D node that the modification will operate on.

---

NodePath target_nodepath = NodePath("") 

- void set_target_node(value: NodePath)
- NodePath get_target_node()

The NodePath to the node that is the target for the LookAt modification. This node is what the modification will rotate the Bone2D to.

---

## Method Descriptions

float get_additional_rotation() const 

Returns the amount of additional rotation that is applied after the LookAt modification executes.

---

bool get_constraint_angle_invert() const 

Returns whether the constraints to this modification are inverted or not.

---

float get_constraint_angle_max() const 

Returns the constraint's maximum allowed angle.

---

float get_constraint_angle_min() const 

Returns the constraint's minimum allowed angle.

---

bool get_enable_constraint() const 

Returns true if the LookAt modification is using constraints.

---

void set_additional_rotation(rotation: float) 

Sets the amount of additional rotation that is to be applied after executing the modification. This allows for offsetting the results by the inputted rotation amount.

---

void set_constraint_angle_invert(invert: bool) 

When true, the modification will use an inverted joint constraint.

An inverted joint constraint only constraints the Bone2D to the angles outside of the inputted minimum and maximum angles. For this reason, it is referred to as an inverted joint constraint, as it constraints the joint to the outside of the inputted values.

---

void set_constraint_angle_max(angle_max: float) 

Sets the constraint's maximum allowed angle.

---

void set_constraint_angle_min(angle_min: float) 

Sets the constraint's minimum allowed angle.

---

void set_enable_constraint(enable_constraint: bool) 

Sets whether this modification will use constraints or not. When true, constraints will be applied when solving the LookAt modification.
# SkeletonModification2DPhysicalBones

Experimental: Physical bones may be changed in the future to perform the position update of Bone2D on their own, without needing this resource.

Inherits: SkeletonModification2D < Resource < RefCounted < Object

A modification that applies the transforms of PhysicalBone2D nodes to Bone2D nodes.

## Description

This modification takes the transforms of PhysicalBone2D nodes and applies them to Bone2D nodes. This allows the Bone2D nodes to react to physics thanks to the linked PhysicalBone2D nodes.

## Properties

int | physical_bone_chain_length | 0

## Methods

void | fetch_physical_bones()
NodePath | get_physical_bone_node(joint_idx: int) const
void | set_physical_bone_node(joint_idx: int, physicalbone2d_node: NodePath)
void | start_simulation(bones: Array[StringName] = [])
void | stop_simulation(bones: Array[StringName] = [])

---

## Property Descriptions

int physical_bone_chain_length = 0 

- void set_physical_bone_chain_length(value: int)
- int get_physical_bone_chain_length()

The number of PhysicalBone2D nodes linked in this modification.

---

## Method Descriptions

void fetch_physical_bones() 

Empties the list of PhysicalBone2D nodes and populates it with all PhysicalBone2D nodes that are children of the Skeleton2D.

---

NodePath get_physical_bone_node(joint_idx: int) const 

Returns the PhysicalBone2D node at joint_idx.

---

void set_physical_bone_node(joint_idx: int, physicalbone2d_node: NodePath) 

Sets the PhysicalBone2D node at joint_idx.

Note: This is just the index used for this modification, not the bone index used in the Skeleton2D.

---

void start_simulation(bones: Array[StringName] = []) 

Tell the PhysicalBone2D nodes to start simulating and interacting with the physics world.

Optionally, an array of bone names can be passed to this function, and that will cause only PhysicalBone2D nodes with those names to start simulating.

---

void stop_simulation(bones: Array[StringName] = []) 

Tell the PhysicalBone2D nodes to stop simulating and interacting with the physics world.

Optionally, an array of bone names can be passed to this function, and that will cause only PhysicalBone2D nodes with those names to stop simulating.
# SkeletonModification2DStackHolder

Experimental: This class may be changed or removed in future versions.

Inherits: SkeletonModification2D < Resource < RefCounted < Object

A modification that holds and executes a SkeletonModificationStack2D.

## Description

This SkeletonModification2D holds a reference to a SkeletonModificationStack2D, allowing you to use multiple modification stacks on a single Skeleton2D.

Note: The modifications in the held SkeletonModificationStack2D will only be executed if their execution mode matches the execution mode of the SkeletonModification2DStackHolder.

## Methods

SkeletonModificationStack2D | get_held_modification_stack() const
void | set_held_modification_stack(held_modification_stack: SkeletonModificationStack2D)

---

## Method Descriptions

SkeletonModificationStack2D get_held_modification_stack() const 

Returns the SkeletonModificationStack2D that this modification is holding.

---

void set_held_modification_stack(held_modification_stack: SkeletonModificationStack2D) 

Sets the SkeletonModificationStack2D that this modification is holding. This modification stack will then be executed when this modification is executed.
# SkeletonModification2DTwoBoneIK

Experimental: This class may be changed or removed in future versions.

Inherits: SkeletonModification2D < Resource < RefCounted < Object

A modification that rotates two bones using the law of cosines to reach the target.

## Description

This SkeletonModification2D uses an algorithm typically called TwoBoneIK. This algorithm works by leveraging the law of cosines and the lengths of the bones to figure out what rotation the bones currently have, and what rotation they need to make a complete triangle, where the first bone, the second bone, and the target form the three vertices of the triangle. Because the algorithm works by making a triangle, it can only operate on two bones.

TwoBoneIK is great for arms, legs, and really any joints that can be represented by just two bones that bend to reach a target. This solver is more lightweight than SkeletonModification2DFABRIK, but gives similar, natural looking results.

## Properties

bool | flip_bend_direction | false
float | target_maximum_distance | 0.0
float | target_minimum_distance | 0.0
NodePath | target_nodepath | NodePath("")

## Methods

NodePath | get_joint_one_bone2d_node() const
int | get_joint_one_bone_idx() const
NodePath | get_joint_two_bone2d_node() const
int | get_joint_two_bone_idx() const
void | set_joint_one_bone2d_node(bone2d_node: NodePath)
void | set_joint_one_bone_idx(bone_idx: int)
void | set_joint_two_bone2d_node(bone2d_node: NodePath)
void | set_joint_two_bone_idx(bone_idx: int)

---

## Property Descriptions

bool flip_bend_direction = false 

- void set_flip_bend_direction(value: bool)
- bool get_flip_bend_direction()

If true, the bones in the modification will bend outward as opposed to inwards when contracting. If false, the bones will bend inwards when contracting.

---

float target_maximum_distance = 0.0 

- void set_target_maximum_distance(value: float)
- float get_target_maximum_distance()

The maximum distance the target can be at. If the target is farther than this distance, the modification will solve as if it's at this maximum distance. When set to 0, the modification will solve without distance constraints.

---

float target_minimum_distance = 0.0 

- void set_target_minimum_distance(value: float)
- float get_target_minimum_distance()

The minimum distance the target can be at. If the target is closer than this distance, the modification will solve as if it's at this minimum distance. When set to 0, the modification will solve without distance constraints.

---

NodePath target_nodepath = NodePath("") 

- void set_target_node(value: NodePath)
- NodePath get_target_node()

The NodePath to the node that is the target for the TwoBoneIK modification. This node is what the modification will use when bending the Bone2D nodes.

---

## Method Descriptions

NodePath get_joint_one_bone2d_node() const 

Returns the Bone2D node that is being used as the first bone in the TwoBoneIK modification.

---

int get_joint_one_bone_idx() const 

Returns the index of the Bone2D node that is being used as the first bone in the TwoBoneIK modification.

---

NodePath get_joint_two_bone2d_node() const 

Returns the Bone2D node that is being used as the second bone in the TwoBoneIK modification.

---

int get_joint_two_bone_idx() const 

Returns the index of the Bone2D node that is being used as the second bone in the TwoBoneIK modification.

---

void set_joint_one_bone2d_node(bone2d_node: NodePath) 

Sets the Bone2D node that is being used as the first bone in the TwoBoneIK modification.

---

void set_joint_one_bone_idx(bone_idx: int) 

Sets the index of the Bone2D node that is being used as the first bone in the TwoBoneIK modification.

---

void set_joint_two_bone2d_node(bone2d_node: NodePath) 

Sets the Bone2D node that is being used as the second bone in the TwoBoneIK modification.

---

void set_joint_two_bone_idx(bone_idx: int) 

Sets the index of the Bone2D node that is being used as the second bone in the TwoBoneIK modification.
# SkeletonModificationStack2D

Experimental: This class may be changed or removed in future versions.

Inherits: Resource < RefCounted < Object

A resource that holds a stack of SkeletonModification2Ds.

## Description

This resource is used by the Skeleton and holds a stack of SkeletonModification2Ds.

This controls the order of the modifications and how they are applied. Modification order is especially important for full-body IK setups, as you need to execute the modifications in the correct order to get the desired results. For example, you want to execute a modification on the spine before the arms on a humanoid skeleton.

This resource also controls how strongly all of the modifications are applied to the Skeleton2D.

## Properties

bool | enabled | false
int | modification_count | 0
float | strength | 1.0

## Methods

void | add_modification(modification: SkeletonModification2D)
void | delete_modification(mod_idx: int)
void | enable_all_modifications(enabled: bool)
void | execute(delta: float, execution_mode: int)
bool | get_is_setup() const
SkeletonModification2D | get_modification(mod_idx: int) const
Skeleton2D | get_skeleton() const
void | set_modification(mod_idx: int, modification: SkeletonModification2D)
void | setup()

---

## Property Descriptions

bool enabled = false 

- void set_enabled(value: bool)
- bool get_enabled()

If true, the modification's in the stack will be called. This is handled automatically through the Skeleton2D node.

---

int modification_count = 0 

- void set_modification_count(value: int)
- int get_modification_count()

The number of modifications in the stack.

---

float strength = 1.0 

- void set_strength(value: float)
- float get_strength()

The interpolation strength of the modifications in stack. A value of 0 will make it where the modifications are not applied, a strength of 0.5 will be half applied, and a strength of 1 will allow the modifications to be fully applied and override the Skeleton2D Bone2D poses.

---

## Method Descriptions

void add_modification(modification: SkeletonModification2D) 

Adds the passed-in SkeletonModification2D to the stack.

---

void delete_modification(mod_idx: int) 

Deletes the SkeletonModification2D at the index position mod_idx, if it exists.

---

void enable_all_modifications(enabled: bool) 

Enables all SkeletonModification2Ds in the stack.

---

void execute(delta: float, execution_mode: int) 

Executes all of the SkeletonModification2Ds in the stack that use the same execution mode as the passed-in execution_mode, starting from index 0 to modification_count.

Note: The order of the modifications can matter depending on the modifications. For example, modifications on a spine should operate before modifications on the arms in order to get proper results.

---

bool get_is_setup() const 

Returns a boolean that indicates whether the modification stack is setup and can execute.

---

SkeletonModification2D get_modification(mod_idx: int) const 

Returns the SkeletonModification2D at the passed-in index, mod_idx.

---

Skeleton2D get_skeleton() const 

Returns the Skeleton2D node that the SkeletonModificationStack2D is bound to.

---

void set_modification(mod_idx: int, modification: SkeletonModification2D) 

Sets the modification at mod_idx to the passed-in modification, modification.

---

void setup() 

Sets up the modification stack so it can execute. This function should be called by Skeleton2D and shouldn't be manually called unless you know what you are doing.
# SkeletonProfile

Inherits: Resource < RefCounted < Object

Inherited By: SkeletonProfileHumanoid

Base class for a profile of a virtual skeleton used as a target for retargeting.

## Description

This resource is used in EditorScenePostImport. Some parameters are referring to bones in Skeleton3D, Skin, Animation, and some other nodes are rewritten based on the parameters of SkeletonProfile.

Note: These parameters need to be set only when creating a custom profile. In SkeletonProfileHumanoid, they are defined internally as read-only values.

## Tutorials

- Retargeting 3D Skeletons

## Properties

int | bone_size | 0
int | group_size | 0
StringName | root_bone | &""
StringName | scale_base_bone | &""

## Methods

int | find_bone(bone_name: StringName) const
StringName | get_bone_name(bone_idx: int) const
StringName | get_bone_parent(bone_idx: int) const
StringName | get_bone_tail(bone_idx: int) const
StringName | get_group(bone_idx: int) const
StringName | get_group_name(group_idx: int) const
Vector2 | get_handle_offset(bone_idx: int) const
Transform3D | get_reference_pose(bone_idx: int) const
TailDirection | get_tail_direction(bone_idx: int) const
Texture2D | get_texture(group_idx: int) const
bool | is_required(bone_idx: int) const
void | set_bone_name(bone_idx: int, bone_name: StringName)
void | set_bone_parent(bone_idx: int, bone_parent: StringName)
void | set_bone_tail(bone_idx: int, bone_tail: StringName)
void | set_group(bone_idx: int, group: StringName)
void | set_group_name(group_idx: int, group_name: StringName)
void | set_handle_offset(bone_idx: int, handle_offset: Vector2)
void | set_reference_pose(bone_idx: int, bone_name: Transform3D)
void | set_required(bone_idx: int, required: bool)
void | set_tail_direction(bone_idx: int, tail_direction: TailDirection)
void | set_texture(group_idx: int, texture: Texture2D)

---

## Signals

profile_updated() 

This signal is emitted when change the value in profile. This is used to update key name in the BoneMap and to redraw the BoneMap editor.

Note: This signal is not connected directly to editor to simplify the reference, instead it is passed on to editor through the BoneMap.

---

## Enumerations

enum TailDirection
TailDirection TAIL_DIRECTION_AVERAGE_CHILDREN = 0

Direction to the average coordinates of bone children.

TailDirection TAIL_DIRECTION_SPECIFIC_CHILD = 1

Direction to the coordinates of specified bone child.

TailDirection TAIL_DIRECTION_END = 2

Direction is not calculated.

---

## Property Descriptions

int bone_size = 0 

- void set_bone_size(value: int)
- int get_bone_size()

The amount of bones in retargeting section's BoneMap editor. For example, SkeletonProfileHumanoid has 56 bones.

The size of elements in BoneMap updates when changing this property in it's assigned SkeletonProfile.

---

int group_size = 0 

- void set_group_size(value: int)
- int get_group_size()

The amount of groups of bones in retargeting section's BoneMap editor. For example, SkeletonProfileHumanoid has 4 groups.

This property exists to separate the bone list into several sections in the editor.

---

StringName root_bone = &"" 

- void set_root_bone(value: StringName)
- StringName get_root_bone()

A bone name that will be used as the root bone in AnimationTree. This should be the bone of the parent of hips that exists at the world origin.

---

StringName scale_base_bone = &"" 

- void set_scale_base_bone(value: StringName)
- StringName get_scale_base_bone()

A bone name which will use model's height as the coefficient for normalization. For example, SkeletonProfileHumanoid defines it as Hips.

---

## Method Descriptions

int find_bone(bone_name: StringName) const 

Returns the bone index that matches bone_name as its name.

---

StringName get_bone_name(bone_idx: int) const 

Returns the name of the bone at bone_idx that will be the key name in the BoneMap.

In the retargeting process, the returned bone name is the bone name of the target skeleton.

---

StringName get_bone_parent(bone_idx: int) const 

Returns the name of the bone which is the parent to the bone at bone_idx. The result is empty if the bone has no parent.

---

StringName get_bone_tail(bone_idx: int) const 

Returns the name of the bone which is the tail of the bone at bone_idx.

---

StringName get_group(bone_idx: int) const 

Returns the group of the bone at bone_idx.

---

StringName get_group_name(group_idx: int) const 

Returns the name of the group at group_idx that will be the drawing group in the BoneMap editor.

---

Vector2 get_handle_offset(bone_idx: int) const 

Returns the offset of the bone at bone_idx that will be the button position in the BoneMap editor.

This is the offset with origin at the top left corner of the square.

---

Transform3D get_reference_pose(bone_idx: int) const 

Returns the reference pose transform for bone bone_idx.

---

TailDirection get_tail_direction(bone_idx: int) const 

Returns the tail direction of the bone at bone_idx.

---

Texture2D get_texture(group_idx: int) const 

Returns the texture of the group at group_idx that will be the drawing group background image in the BoneMap editor.

---

bool is_required(bone_idx: int) const 

Returns whether the bone at bone_idx is required for retargeting.

This value is used by the bone map editor. If this method returns true, and no bone is assigned, the handle color will be red on the bone map editor.

---

void set_bone_name(bone_idx: int, bone_name: StringName) 

Sets the name of the bone at bone_idx that will be the key name in the BoneMap.

In the retargeting process, the setting bone name is the bone name of the target skeleton.

---

void set_bone_parent(bone_idx: int, bone_parent: StringName) 

Sets the bone with name bone_parent as the parent of the bone at bone_idx. If an empty string is passed, then the bone has no parent.

---

void set_bone_tail(bone_idx: int, bone_tail: StringName) 

Sets the bone with name bone_tail as the tail of the bone at bone_idx.

---

void set_group(bone_idx: int, group: StringName) 

Sets the group of the bone at bone_idx.

---

void set_group_name(group_idx: int, group_name: StringName) 

Sets the name of the group at group_idx that will be the drawing group in the BoneMap editor.

---

void set_handle_offset(bone_idx: int, handle_offset: Vector2) 

Sets the offset of the bone at bone_idx that will be the button position in the BoneMap editor.

This is the offset with origin at the top left corner of the square.

---

void set_reference_pose(bone_idx: int, bone_name: Transform3D) 

Sets the reference pose transform for bone bone_idx.

---

void set_required(bone_idx: int, required: bool) 

Sets the required status for bone bone_idx to required.

---

void set_tail_direction(bone_idx: int, tail_direction: TailDirection) 

Sets the tail direction of the bone at bone_idx.

Note: This only specifies the method of calculation. The actual coordinates required should be stored in an external skeleton, so the calculation itself needs to be done externally.

---

void set_texture(group_idx: int, texture: Texture2D) 

Sets the texture of the group at group_idx that will be the drawing group background image in the BoneMap editor.
# SkeletonProfileHumanoid

Inherits: SkeletonProfile < Resource < RefCounted < Object

A humanoid SkeletonProfile preset.

## Description

A SkeletonProfile as a preset that is optimized for the human form. This exists for standardization, so all parameters are read-only.

A humanoid skeleton profile contains 56 bones divided into 4 groups: "Body", "Face", "LeftHand", and "RightHand". It is structured as follows:

```
Root
└─ Hips
    ├─ LeftUpperLeg
    │  └─ LeftLowerLeg
    │     └─ LeftFoot
    │        └─ LeftToes
    ├─ RightUpperLeg
    │  └─ RightLowerLeg
    │     └─ RightFoot
    │        └─ RightToes
    └─ Spine
        └─ Chest
            └─ UpperChest
                ├─ Neck
                │   └─ Head
                │       ├─ Jaw
                │       ├─ LeftEye
                │       └─ RightEye
                ├─ LeftShoulder
                │  └─ LeftUpperArm
                │     └─ LeftLowerArm
                │        └─ LeftHand
                │           ├─ LeftThumbMetacarpal
                │           │  └─ LeftThumbProximal
                │           │    └─ LeftThumbDistal
                │           ├─ LeftIndexProximal
                │           │  └─ LeftIndexIntermediate
                │           │    └─ LeftIndexDistal
                │           ├─ LeftMiddleProximal
                │           │  └─ LeftMiddleIntermediate
                │           │    └─ LeftMiddleDistal
                │           ├─ LeftRingProximal
                │           │  └─ LeftRingIntermediate
                │           │    └─ LeftRingDistal
                │           └─ LeftLittleProximal
                │              └─ LeftLittleIntermediate
                │                └─ LeftLittleDistal
                └─ RightShoulder
                   └─ RightUpperArm
                      └─ RightLowerArm
                         └─ RightHand
                            ├─ RightThumbMetacarpal
                            │  └─ RightThumbProximal
                            │     └─ RightThumbDistal
                            ├─ RightIndexProximal
                            │  └─ RightIndexIntermediate
                            │     └─ RightIndexDistal
                            ├─ RightMiddleProximal
                            │  └─ RightMiddleIntermediate
                            │     └─ RightMiddleDistal
                            ├─ RightRingProximal
                            │  └─ RightRingIntermediate
                            │     └─ RightRingDistal
                            └─ RightLittleProximal
                               └─ RightLittleIntermediate
                                 └─ RightLittleDistal
```

## Tutorials

- Retargeting 3D Skeletons

## Properties

int | bone_size | 56 (overrides SkeletonProfile)
int | group_size | 4 (overrides SkeletonProfile)
StringName | root_bone | &"Root" (overrides SkeletonProfile)
StringName | scale_base_bone | &"Hips" (overrides SkeletonProfile)
# Skin

Inherits: Resource < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

void | add_bind(bone: int, pose: Transform3D)
void | add_named_bind(name: String, pose: Transform3D)
void | clear_binds()
int | get_bind_bone(bind_index: int) const
int | get_bind_count() const
StringName | get_bind_name(bind_index: int) const
Transform3D | get_bind_pose(bind_index: int) const
void | set_bind_bone(bind_index: int, bone: int)
void | set_bind_count(bind_count: int)
void | set_bind_name(bind_index: int, name: StringName)
void | set_bind_pose(bind_index: int, pose: Transform3D)

---

## Method Descriptions

void add_bind(bone: int, pose: Transform3D) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void add_named_bind(name: String, pose: Transform3D) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void clear_binds() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int get_bind_bone(bind_index: int) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int get_bind_count() const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

StringName get_bind_name(bind_index: int) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Transform3D get_bind_pose(bind_index: int) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_bind_bone(bind_index: int, bone: int) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_bind_count(bind_count: int) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_bind_name(bind_index: int, name: StringName) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_bind_pose(bind_index: int, pose: Transform3D) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# Sky

Inherits: Resource < RefCounted < Object

Defines a 3D environment's background by using a Material.

## Description

The Sky class uses a Material to render a 3D environment's background and the light it emits by updating the reflection/radiance cubemaps.

## Properties

ProcessMode | process_mode | 0
RadianceSize | radiance_size | 3
Material | sky_material |

---

## Enumerations

enum RadianceSize
RadianceSize RADIANCE_SIZE_32 = 0

Radiance texture size is 32×32 pixels.

RadianceSize RADIANCE_SIZE_64 = 1

Radiance texture size is 64×64 pixels.

RadianceSize RADIANCE_SIZE_128 = 2

Radiance texture size is 128×128 pixels.

RadianceSize RADIANCE_SIZE_256 = 3

Radiance texture size is 256×256 pixels.

RadianceSize RADIANCE_SIZE_512 = 4

Radiance texture size is 512×512 pixels.

RadianceSize RADIANCE_SIZE_1024 = 5

Radiance texture size is 1024×1024 pixels.

RadianceSize RADIANCE_SIZE_2048 = 6

Radiance texture size is 2048×2048 pixels.

RadianceSize RADIANCE_SIZE_MAX = 7

Represents the size of the RadianceSize enum.

---

enum ProcessMode
ProcessMode PROCESS_MODE_AUTOMATIC = 0

Automatically selects the appropriate process mode based on your sky shader. If your shader uses TIME or POSITION, this will use PROCESS_MODE_REALTIME. If your shader uses any of the LIGHT_* variables or any custom uniforms, this uses PROCESS_MODE_INCREMENTAL. Otherwise, this defaults to PROCESS_MODE_QUALITY.

ProcessMode PROCESS_MODE_QUALITY = 1

Uses high quality importance sampling to process the radiance map. In general, this results in much higher quality than PROCESS_MODE_REALTIME but takes much longer to generate. This should not be used if you plan on changing the sky at runtime. If you are finding that the reflection is not blurry enough and is showing sparkles or fireflies, try increasing ProjectSettings.rendering/reflections/sky_reflections/ggx_samples.

ProcessMode PROCESS_MODE_INCREMENTAL = 2

Uses the same high quality importance sampling to process the radiance map as PROCESS_MODE_QUALITY, but updates over several frames. The number of frames is determined by ProjectSettings.rendering/reflections/sky_reflections/roughness_layers. Use this when you need highest quality radiance maps, but have a sky that updates slowly.

ProcessMode PROCESS_MODE_REALTIME = 3

Uses the fast filtering algorithm to process the radiance map. In general this results in lower quality, but substantially faster run times. If you need better quality, but still need to update the sky every frame, consider turning on ProjectSettings.rendering/reflections/sky_reflections/fast_filter_high_quality.

Note: The fast filtering algorithm is limited to 256×256 cubemaps, so radiance_size must be set to RADIANCE_SIZE_256. Otherwise, a warning is printed and the overridden radiance size is ignored.

---

## Property Descriptions

ProcessMode process_mode = 0 

- void set_process_mode(value: ProcessMode)
- ProcessMode get_process_mode()

The method for generating the radiance map from the sky. The radiance map is a cubemap with increasingly blurry versions of the sky corresponding to different levels of roughness. Radiance maps can be expensive to calculate.

---

RadianceSize radiance_size = 3 

- void set_radiance_size(value: RadianceSize)
- RadianceSize get_radiance_size()

The Sky's radiance map size. The higher the radiance map size, the more detailed the lighting from the Sky will be.

Note: Some hardware will have trouble with higher radiance sizes, especially RADIANCE_SIZE_512 and above. Only use such high values on high-end hardware.

---

Material sky_material 

- void set_material(value: Material)
- Material get_material()

Material used to draw the background. Can be PanoramaSkyMaterial, ProceduralSkyMaterial, PhysicalSkyMaterial, or even a ShaderMaterial if you want to use your own custom shader.
# SphereMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Class representing a spherical PrimitiveMesh.

## Description

Class representing a spherical PrimitiveMesh.

## Properties

float | height | 1.0
bool | is_hemisphere | false
int | radial_segments | 64
float | radius | 0.5
int | rings | 32

---

## Property Descriptions

float height = 1.0 

- void set_height(value: float)
- float get_height()

Full height of the sphere.

---

bool is_hemisphere = false 

- void set_is_hemisphere(value: bool)
- bool get_is_hemisphere()

If true, a hemisphere is created rather than a full sphere.

Note: To get a regular hemisphere, the height and radius of the sphere must be equal.

---

int radial_segments = 64 

- void set_radial_segments(value: int)
- int get_radial_segments()

Number of radial segments on the sphere.

---

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

Radius of sphere.

---

int rings = 32 

- void set_rings(value: int)
- int get_rings()

Number of segments along the height of the sphere.
# SphereOccluder3D

Inherits: Occluder3D < Resource < RefCounted < Object

Spherical shape for use with occlusion culling in OccluderInstance3D.

## Description

SphereOccluder3D stores a sphere shape that can be used by the engine's occlusion culling system.

See OccluderInstance3D's documentation for instructions on setting up occlusion culling.

## Tutorials

- Occlusion culling

## Properties

float | radius | 1.0

---

## Property Descriptions

float radius = 1.0 

- void set_radius(value: float)
- float get_radius()

The sphere's radius in 3D units.
# SphereShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D sphere shape used for physics collision.

## Description

A 3D sphere shape, intended for use in physics. Usually used to provide a shape for a CollisionShape3D.

Performance: SphereShape3D is fast to check collisions against. It is faster than BoxShape3D, CapsuleShape3D, and CylinderShape3D.

## Tutorials

- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]

## Properties

float | radius | 0.5

---

## Property Descriptions

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

The sphere's radius. The shape's diameter is double the radius.
# SpriteFrames

Inherits: Resource < RefCounted < Object

Sprite frame library for AnimatedSprite2D and AnimatedSprite3D.

## Description

Sprite frame library for an AnimatedSprite2D or AnimatedSprite3D node. Contains frames and animation data for playback.

## Methods

void | add_animation(anim: StringName)
void | add_frame(anim: StringName, texture: Texture2D, duration: float = 1.0, at_position: int = -1)
void | clear(anim: StringName)
void | clear_all()
void | duplicate_animation(anim_from: StringName, anim_to: StringName)
bool | get_animation_loop(anim: StringName) const
LoopMode | get_animation_loop_mode(anim: StringName) const
PackedStringArray | get_animation_names() const
float | get_animation_speed(anim: StringName) const
int | get_frame_count(anim: StringName) const
float | get_frame_duration(anim: StringName, idx: int) const
Texture2D | get_frame_texture(anim: StringName, idx: int) const
bool | has_animation(anim: StringName) const
void | remove_animation(anim: StringName)
void | remove_frame(anim: StringName, idx: int)
void | rename_animation(anim: StringName, newname: StringName)
void | set_animation_loop(anim: StringName, loop: bool)
void | set_animation_loop_mode(anim: StringName, loop_mode: LoopMode)
void | set_animation_speed(anim: StringName, fps: float)
void | set_frame(anim: StringName, idx: int, texture: Texture2D, duration: float = 1.0)

---

## Enumerations

enum LoopMode
LoopMode LOOP_NONE = 0

The animation plays once and stops when it reaches the end, or the start if played in reverse.

LoopMode LOOP_LINEAR = 1

The animation restarts from the beginning when it reaches the end, or from the end if played in reverse, repeating continuously.

LoopMode LOOP_PINGPONG = 2

The animation alternates direction each time it reaches the end or start, playing forward and then in reverse repeatedly.

Note: Both AnimatedSprite2D and AnimatedSprite3D play the first/last frame for its duration only once at each end of the animation loop (instead of twice, once per forward/backward animation direction).

---

## Method Descriptions

void add_animation(anim: StringName) 

Adds a new anim animation to the library.

---

void add_frame(anim: StringName, texture: Texture2D, duration: float = 1.0, at_position: int = -1) 

Adds a frame to the anim animation. If at_position is -1, the frame will be added to the end of the animation. duration specifies the relative duration, see get_frame_duration() for details.

---

void clear(anim: StringName) 

Removes all frames from the anim animation.

---

void clear_all() 

Removes all animations. An empty default animation will be created.

---

void duplicate_animation(anim_from: StringName, anim_to: StringName) 

Duplicates the animation anim_from to a new animation named anim_to. Fails if anim_to already exists, or if anim_from does not exist.

---

bool get_animation_loop(anim: StringName) const 

Deprecated: Use get_animation_loop_mode() instead.

Returns true if get_animation_loop_mode(anim) == LOOP_LINEAR. Otherwise, returns false.

---

LoopMode get_animation_loop_mode(anim: StringName) const 

Returns the loop mode for the anim animation.

---

PackedStringArray get_animation_names() const 

Returns an array containing the names associated to each animation. Values are placed in alphabetical order.

---

float get_animation_speed(anim: StringName) const 

Returns the speed in frames per second for the anim animation.

---

int get_frame_count(anim: StringName) const 

Returns the number of frames for the anim animation.

---

float get_frame_duration(anim: StringName, idx: int) const 

Returns a relative duration of the frame idx in the anim animation (defaults to 1.0). For example, a frame with a duration of 2.0 is displayed twice as long as a frame with a duration of 1.0. You can calculate the absolute duration (in seconds) of a frame using the following formula:

```gdscript
absolute_duration = relative_duration / (animation_fps * abs(playing_speed))
```

In this example, playing_speed refers to either AnimatedSprite2D.get_playing_speed() or AnimatedSprite3D.get_playing_speed().

---

Texture2D get_frame_texture(anim: StringName, idx: int) const 

Returns the texture of the frame idx in the anim animation.

---

bool has_animation(anim: StringName) const 

Returns true if the anim animation exists.

---

void remove_animation(anim: StringName) 

Removes the anim animation.

---

void remove_frame(anim: StringName, idx: int) 

Removes the anim animation's frame idx.

---

void rename_animation(anim: StringName, newname: StringName) 

Changes the anim animation's name to newname.

---

void set_animation_loop(anim: StringName, loop: bool) 

Deprecated: Use set_animation_loop_mode() instead.

If loop is false equivalent to set_animation_loop_mode(LOOP_NONE).

If loop is true equivalent to set_animation_loop_mode(LOOP_LINEAR).

---

void set_animation_loop_mode(anim: StringName, loop_mode: LoopMode) 

Sets the loop_mode for the anim animation.

---

void set_animation_speed(anim: StringName, fps: float) 

Sets the speed for the anim animation in frames per second.

---

void set_frame(anim: StringName, idx: int, texture: Texture2D, duration: float = 1.0) 

Sets the texture and the duration of the frame idx in the anim animation. duration specifies the relative duration, see get_frame_duration() for details.
# StandardMaterial3D

Inherits: BaseMaterial3D < Material < Resource < RefCounted < Object

A PBR (Physically Based Rendering) material to be used on 3D objects.

## Description

StandardMaterial3D's properties are inherited from BaseMaterial3D. StandardMaterial3D uses separate textures for ambient occlusion, roughness and metallic maps. To use a single ORM map for all 3 textures, use an ORMMaterial3D instead.

## Tutorials

- Standard Material 3D and ORM Material 3D
# StyleBox

Inherits: Resource < RefCounted < Object

Inherited By: StyleBoxEmpty, StyleBoxFlat, StyleBoxLine, StyleBoxTexture

Abstract base class for defining stylized boxes for UI elements.

## Description

StyleBox is an abstract base class for drawing stylized boxes for UI elements. It is used for panels, buttons, LineEdit backgrounds, Tree backgrounds, etc. and also for testing a transparency mask for pointer signals. If mask test fails on a StyleBox assigned as mask to a control, clicks and motion signals will go through it to the one below.

Note: For control nodes that have Theme Properties, the focus StyleBox is displayed over the normal, hover or pressed StyleBox. This makes the focus StyleBox more reusable across different nodes.

## Properties

float | content_margin_bottom | -1.0
float | content_margin_left | -1.0
float | content_margin_right | -1.0
float | content_margin_top | -1.0

## Methods

void | _draw(to_canvas_item: RID, rect: Rect2) virtual required const
Rect2 | _get_draw_rect(rect: Rect2) virtual const
Vector2 | _get_minimum_size() virtual const
bool | _test_mask(point: Vector2, rect: Rect2) virtual const
void | draw(canvas_item: RID, rect: Rect2) const
float | get_content_margin(margin: Side) const
CanvasItem | get_current_item_drawn() const
float | get_margin(margin: Side) const
Vector2 | get_minimum_size() const
Vector2 | get_offset() const
void | set_content_margin(margin: Side, offset: float)
void | set_content_margin_all(offset: float)
bool | test_mask(point: Vector2, rect: Rect2) const

---

## Property Descriptions

float content_margin_bottom = -1.0 

- void set_content_margin(margin: Side, offset: float)
- float get_content_margin(margin: Side) const

The bottom margin for the contents of this style box. Increasing this value reduces the space available to the contents from the bottom.

If this value is negative, it is ignored and a child-specific margin is used instead. For example, for StyleBoxFlat, the border thickness (if any) is used instead.

It is up to the code using this style box to decide what these contents are: for example, a Button respects this content margin for the textual contents of the button.

get_margin() should be used to fetch this value as consumer instead of reading these properties directly. This is because it correctly respects negative values and the fallback mentioned above.

---

float content_margin_left = -1.0 

- void set_content_margin(margin: Side, offset: float)
- float get_content_margin(margin: Side) const

The left margin for the contents of this style box. Increasing this value reduces the space available to the contents from the left.

Refer to content_margin_bottom for extra considerations.

---

float content_margin_right = -1.0 

- void set_content_margin(margin: Side, offset: float)
- float get_content_margin(margin: Side) const

The right margin for the contents of this style box. Increasing this value reduces the space available to the contents from the right.

Refer to content_margin_bottom for extra considerations.

---

float content_margin_top = -1.0 

- void set_content_margin(margin: Side, offset: float)
- float get_content_margin(margin: Side) const

The top margin for the contents of this style box. Increasing this value reduces the space available to the contents from the top.

Refer to content_margin_bottom for extra considerations.

---

## Method Descriptions

void _draw(to_canvas_item: RID, rect: Rect2) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Rect2 _get_draw_rect(rect: Rect2) virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector2 _get_minimum_size() virtual const 

Virtual method to be implemented by the user. Returns a custom minimum size that the stylebox must respect when drawing. By default get_minimum_size() only takes content margins into account. This method can be overridden to add another size restriction. A combination of the default behavior and the output of this method will be used, to account for both sizes.

---

bool _test_mask(point: Vector2, rect: Rect2) virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void draw(canvas_item: RID, rect: Rect2) const 

Draws this stylebox using a canvas item identified by the given RID.

The RID value can either be the result of CanvasItem.get_canvas_item() called on an existing CanvasItem-derived node, or directly from creating a canvas item in the RenderingServer with RenderingServer.canvas_item_create().

---

float get_content_margin(margin: Side) const 

Returns the default margin of the specified Side.

---

CanvasItem get_current_item_drawn() const 

Returns the CanvasItem that handles its CanvasItem.NOTIFICATION_DRAW or CanvasItem._draw() callback at this moment.

---

float get_margin(margin: Side) const 

Returns the content margin offset for the specified Side.

Positive values reduce size inwards, unlike Control's margin values.

---

Vector2 get_minimum_size() const 

Returns the minimum size that this stylebox can be shrunk to.

---

Vector2 get_offset() const 

Returns the "offset" of a stylebox. This helper function returns a value equivalent to Vector2(style.get_margin(MARGIN_LEFT), style.get_margin(MARGIN_TOP)).

---

void set_content_margin(margin: Side, offset: float) 

Sets the default value of the specified Side to offset pixels.

---

void set_content_margin_all(offset: float) 

Sets the default margin to offset pixels for all sides.

---

bool test_mask(point: Vector2, rect: Rect2) const 

Test a position in a rectangle, return whether it passes the mask test.
# StyleBoxEmpty

Inherits: StyleBox < Resource < RefCounted < Object

An empty StyleBox (does not display anything).

## Description

An empty StyleBox that can be used to display nothing instead of the default style (e.g. it can "disable" focus styles).
# StyleBoxFlat

Inherits: StyleBox < Resource < RefCounted < Object

A customizable StyleBox that doesn't use a texture.

## Description

By configuring various properties of this style box, you can achieve many common looks without the need of a texture. This includes optionally rounded borders, antialiasing, shadows, and skew.

Setting corner radius to high values is allowed. As soon as corners overlap, the stylebox will switch to a relative system:

```
height = 30
corner_radius_top_left = 50
corner_radius_bottom_left = 100
```

The relative system now would take the 1:2 ratio of the two left corners to calculate the actual corner width. Both corners added will never be more than the height. Result:

```
corner_radius_top_left: 10
corner_radius_bottom_left: 20
```

## Properties

bool | anti_aliasing | true
float | anti_aliasing_size | 1.0
Color | bg_color | Color(0.6, 0.6, 0.6, 1)
bool | border_blend | false
Color | border_color | Color(0.8, 0.8, 0.8, 1)
int | border_width_bottom | 0
int | border_width_left | 0
int | border_width_right | 0
int | border_width_top | 0
int | corner_detail | 8
int | corner_radius_bottom_left | 0
int | corner_radius_bottom_right | 0
int | corner_radius_top_left | 0
int | corner_radius_top_right | 0
bool | draw_center | true
float | expand_margin_bottom | 0.0
float | expand_margin_left | 0.0
float | expand_margin_right | 0.0
float | expand_margin_top | 0.0
Color | shadow_color | Color(0, 0, 0, 0.6)
Vector2 | shadow_offset | Vector2(0, 0)
int | shadow_size | 0
Vector2 | skew | Vector2(0, 0)

## Methods

int | get_border_width(margin: Side) const
int | get_border_width_min() const
int | get_corner_radius(corner: Corner) const
float | get_expand_margin(margin: Side) const
void | set_border_width(margin: Side, width: int)
void | set_border_width_all(width: int)
void | set_corner_radius(corner: Corner, radius: int)
void | set_corner_radius_all(radius: int)
void | set_expand_margin(margin: Side, size: float)
void | set_expand_margin_all(size: float)

---

## Property Descriptions

bool anti_aliasing = true 

- void set_anti_aliased(value: bool)
- bool is_anti_aliased()

Antialiasing draws a small ring around the edges, which fades to transparency. As a result, edges look much smoother. This is only noticeable when using rounded corners or skew.

Note: When using beveled corners with 45-degree angles (corner_detail = 1), it is recommended to set anti_aliasing to false to ensure crisp visuals and avoid possible visual glitches.

---

float anti_aliasing_size = 1.0 

- void set_aa_size(value: float)
- float get_aa_size()

This changes the size of the antialiasing effect. 1.0 is recommended for an optimal result at 100% scale, identical to how rounded rectangles are rendered in web browsers and most vector drawing software.

Note: Higher values may produce a blur effect but can also create undesired artifacts on small boxes with large-radius corners.

---

Color bg_color = Color(0.6, 0.6, 0.6, 1) 

- void set_bg_color(value: Color)
- Color get_bg_color()

The background color of the stylebox.

---

bool border_blend = false 

- void set_border_blend(value: bool)
- bool get_border_blend()

If true, the border will fade into the background color.

---

Color border_color = Color(0.8, 0.8, 0.8, 1) 

- void set_border_color(value: Color)
- Color get_border_color()

Sets the color of the border.

---

int border_width_bottom = 0 

- void set_border_width(margin: Side, width: int)
- int get_border_width(margin: Side) const

Border width for the bottom border.

---

int border_width_left = 0 

- void set_border_width(margin: Side, width: int)
- int get_border_width(margin: Side) const

Border width for the left border.

---

int border_width_right = 0 

- void set_border_width(margin: Side, width: int)
- int get_border_width(margin: Side) const

Border width for the right border.

---

int border_width_top = 0 

- void set_border_width(margin: Side, width: int)
- int get_border_width(margin: Side) const

Border width for the top border.

---

int corner_detail = 8 

- void set_corner_detail(value: int)
- int get_corner_detail()

This sets the number of vertices used for each corner. Higher values result in rounder corners but take more processing power to compute. When choosing a value, you should take the corner radius (set_corner_radius_all()) into account.

For corner radii less than 10, 4 or 5 should be enough. For corner radii less than 30, values between 8 and 12 should be enough.

A corner detail of 1 will result in chamfered corners instead of rounded corners, which is useful for some artistic effects.

---

int corner_radius_bottom_left = 0 

- void set_corner_radius(corner: Corner, radius: int)
- int get_corner_radius(corner: Corner) const

The bottom-left corner's radius. If 0, the corner is not rounded.

---

int corner_radius_bottom_right = 0 

- void set_corner_radius(corner: Corner, radius: int)
- int get_corner_radius(corner: Corner) const

The bottom-right corner's radius. If 0, the corner is not rounded.

---

int corner_radius_top_left = 0 

- void set_corner_radius(corner: Corner, radius: int)
- int get_corner_radius(corner: Corner) const

The top-left corner's radius. If 0, the corner is not rounded.

---

int corner_radius_top_right = 0 

- void set_corner_radius(corner: Corner, radius: int)
- int get_corner_radius(corner: Corner) const

The top-right corner's radius. If 0, the corner is not rounded.

---

bool draw_center = true 

- void set_draw_center(value: bool)
- bool is_draw_center_enabled()

Toggles drawing of the inner part of the stylebox.

---

float expand_margin_bottom = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the stylebox outside of the control rect on the bottom edge. Useful in combination with border_width_bottom to draw a border outside the control rect.

Note: Unlike StyleBox.content_margin_bottom, expand_margin_bottom does not affect the size of the clickable area for Controls. This can negatively impact usability if used wrong, as the user may try to click an area of the StyleBox that cannot actually receive clicks.

---

float expand_margin_left = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the stylebox outside of the control rect on the left edge. Useful in combination with border_width_left to draw a border outside the control rect.

Note: Unlike StyleBox.content_margin_left, expand_margin_left does not affect the size of the clickable area for Controls. This can negatively impact usability if used wrong, as the user may try to click an area of the StyleBox that cannot actually receive clicks.

---

float expand_margin_right = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the stylebox outside of the control rect on the right edge. Useful in combination with border_width_right to draw a border outside the control rect.

Note: Unlike StyleBox.content_margin_right, expand_margin_right does not affect the size of the clickable area for Controls. This can negatively impact usability if used wrong, as the user may try to click an area of the StyleBox that cannot actually receive clicks.

---

float expand_margin_top = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the stylebox outside of the control rect on the top edge. Useful in combination with border_width_top to draw a border outside the control rect.

Note: Unlike StyleBox.content_margin_top, expand_margin_top does not affect the size of the clickable area for Controls. This can negatively impact usability if used wrong, as the user may try to click an area of the StyleBox that cannot actually receive clicks.

---

Color shadow_color = Color(0, 0, 0, 0.6) 

- void set_shadow_color(value: Color)
- Color get_shadow_color()

The color of the shadow. This has no effect if shadow_size is lower than 1.

---

Vector2 shadow_offset = Vector2(0, 0) 

- void set_shadow_offset(value: Vector2)
- Vector2 get_shadow_offset()

The shadow offset in pixels. Adjusts the position of the shadow relatively to the stylebox.

---

int shadow_size = 0 

- void set_shadow_size(value: int)
- int get_shadow_size()

The shadow size in pixels.

---

Vector2 skew = Vector2(0, 0) 

- void set_skew(value: Vector2)
- Vector2 get_skew()

If set to a non-zero value on either axis, skew distorts the StyleBox horizontally and/or vertically. This can be used for "futuristic"-style UIs. Positive values skew the StyleBox towards the right (X axis) and upwards (Y axis), while negative values skew the StyleBox towards the left (X axis) and downwards (Y axis).

Note: To ensure text does not touch the StyleBox's edges, consider increasing the StyleBox's content margin (see StyleBox.content_margin_bottom). It is preferable to increase the content margin instead of the expand margin (see expand_margin_bottom), as increasing the expand margin does not increase the size of the clickable area for Controls.

---

## Method Descriptions

int get_border_width(margin: Side) const 

Returns the specified Side's border width.

---

int get_border_width_min() const 

Returns the smallest border width out of all four borders.

---

int get_corner_radius(corner: Corner) const 

Returns the given corner's radius.

---

float get_expand_margin(margin: Side) const 

Returns the size of the specified Side's expand margin.

---

void set_border_width(margin: Side, width: int) 

Sets the specified Side's border width to width pixels.

---

void set_border_width_all(width: int) 

Sets the border width to width pixels for all sides.

---

void set_corner_radius(corner: Corner, radius: int) 

Sets the corner radius to radius pixels for the given corner.

---

void set_corner_radius_all(radius: int) 

Sets the corner radius to radius pixels for all corners.

---

void set_expand_margin(margin: Side, size: float) 

Sets the expand margin to size pixels for the specified Side.

---

void set_expand_margin_all(size: float) 

Sets the expand margin to size pixels for all sides.
# StyleBoxLine

Inherits: StyleBox < Resource < RefCounted < Object

A StyleBox that displays a single line of a given color and thickness.

## Description

A StyleBox that displays a single line of a given color and thickness. The line can be either horizontal or vertical. Useful for separators.

## Properties

Color | color | Color(0, 0, 0, 1)
float | grow_begin | 1.0
float | grow_end | 1.0
int | thickness | 1
bool | vertical | false

---

## Property Descriptions

Color color = Color(0, 0, 0, 1) 

- void set_color(value: Color)
- Color get_color()

The line's color.

---

float grow_begin = 1.0 

- void set_grow_begin(value: float)
- float get_grow_begin()

The number of pixels the line will extend before the StyleBoxLine's bounds. If set to a negative value, the line will begin inside the StyleBoxLine's bounds.

---

float grow_end = 1.0 

- void set_grow_end(value: float)
- float get_grow_end()

The number of pixels the line will extend past the StyleBoxLine's bounds. If set to a negative value, the line will end inside the StyleBoxLine's bounds.

---

int thickness = 1 

- void set_thickness(value: int)
- int get_thickness()

The line's thickness in pixels.

---

bool vertical = false 

- void set_vertical(value: bool)
- bool is_vertical()

If true, the line will be vertical. If false, the line will be horizontal.
# StyleBoxTexture

Inherits: StyleBox < Resource < RefCounted < Object

A texture-based nine-patch StyleBox.

## Description

A texture-based nine-patch StyleBox, in a way similar to NinePatchRect. This stylebox performs a 3×3 scaling of a texture, where only the center cell is fully stretched. This makes it possible to design bordered styles regardless of the stylebox's size.

## Properties

AxisStretchMode | axis_stretch_horizontal | 0
AxisStretchMode | axis_stretch_vertical | 0
bool | draw_center | true
float | expand_margin_bottom | 0.0
float | expand_margin_left | 0.0
float | expand_margin_right | 0.0
float | expand_margin_top | 0.0
Color | modulate_color | Color(1, 1, 1, 1)
Rect2 | region_rect | Rect2(0, 0, 0, 0)
Texture2D | texture |
float | texture_margin_bottom | 0.0
float | texture_margin_left | 0.0
float | texture_margin_right | 0.0
float | texture_margin_top | 0.0

## Methods

float | get_expand_margin(margin: Side) const
float | get_texture_margin(margin: Side) const
void | set_expand_margin(margin: Side, size: float)
void | set_expand_margin_all(size: float)
void | set_texture_margin(margin: Side, size: float)
void | set_texture_margin_all(size: float)

---

## Enumerations

enum AxisStretchMode
AxisStretchMode AXIS_STRETCH_MODE_STRETCH = 0

Stretch the stylebox's texture. This results in visible distortion unless the texture size matches the stylebox's size perfectly.

AxisStretchMode AXIS_STRETCH_MODE_TILE = 1

Repeats the stylebox's texture to match the stylebox's size according to the nine-patch system.

AxisStretchMode AXIS_STRETCH_MODE_TILE_FIT = 2

Repeats the stylebox's texture to match the stylebox's size according to the nine-patch system. Unlike AXIS_STRETCH_MODE_TILE, the texture may be slightly stretched to make the nine-patch texture tile seamlessly.

---

## Property Descriptions

AxisStretchMode axis_stretch_horizontal = 0 

- void set_h_axis_stretch_mode(value: AxisStretchMode)
- AxisStretchMode get_h_axis_stretch_mode()

Controls how the stylebox's texture will be stretched or tiled horizontally.

---

AxisStretchMode axis_stretch_vertical = 0 

- void set_v_axis_stretch_mode(value: AxisStretchMode)
- AxisStretchMode get_v_axis_stretch_mode()

Controls how the stylebox's texture will be stretched or tiled vertically.

---

bool draw_center = true 

- void set_draw_center(value: bool)
- bool is_draw_center_enabled()

If true, the nine-patch texture's center tile will be drawn.

---

float expand_margin_bottom = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the bottom margin of this style box when drawing, causing it to be drawn larger than requested.

---

float expand_margin_left = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the left margin of this style box when drawing, causing it to be drawn larger than requested.

---

float expand_margin_right = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the right margin of this style box when drawing, causing it to be drawn larger than requested.

---

float expand_margin_top = 0.0 

- void set_expand_margin(margin: Side, size: float)
- float get_expand_margin(margin: Side) const

Expands the top margin of this style box when drawing, causing it to be drawn larger than requested.

---

Color modulate_color = Color(1, 1, 1, 1) 

- void set_modulate(value: Color)
- Color get_modulate()

Modulates the color of the texture when this style box is drawn.

---

Rect2 region_rect = Rect2(0, 0, 0, 0) 

- void set_region_rect(value: Rect2)
- Rect2 get_region_rect()

The region to use from the texture.

This is equivalent to first wrapping the texture in an AtlasTexture with the same region.

If empty (Rect2(0, 0, 0, 0)), the whole texture is used.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The texture to use when drawing this style box.

---

float texture_margin_bottom = 0.0 

- void set_texture_margin(margin: Side, size: float)
- float get_texture_margin(margin: Side) const

Increases the bottom margin of the 3×3 texture box.

A higher value means more of the source texture is considered to be part of the bottom border of the 3×3 box.

This is also the value used as fallback for StyleBox.content_margin_bottom if it is negative.

---

float texture_margin_left = 0.0 

- void set_texture_margin(margin: Side, size: float)
- float get_texture_margin(margin: Side) const

Increases the left margin of the 3×3 texture box.

A higher value means more of the source texture is considered to be part of the left border of the 3×3 box.

This is also the value used as fallback for StyleBox.content_margin_left if it is negative.

---

float texture_margin_right = 0.0 

- void set_texture_margin(margin: Side, size: float)
- float get_texture_margin(margin: Side) const

Increases the right margin of the 3×3 texture box.

A higher value means more of the source texture is considered to be part of the right border of the 3×3 box.

This is also the value used as fallback for StyleBox.content_margin_right if it is negative.

---

float texture_margin_top = 0.0 

- void set_texture_margin(margin: Side, size: float)
- float get_texture_margin(margin: Side) const

Increases the top margin of the 3×3 texture box.

A higher value means more of the source texture is considered to be part of the top border of the 3×3 box.

This is also the value used as fallback for StyleBox.content_margin_top if it is negative.

---

## Method Descriptions

float get_expand_margin(margin: Side) const 

Returns the expand margin size of the specified Side.

---

float get_texture_margin(margin: Side) const 

Returns the margin size of the specified Side.

---

void set_expand_margin(margin: Side, size: float) 

Sets the expand margin to size pixels for the specified Side.

---

void set_expand_margin_all(size: float) 

Sets the expand margin to size pixels for all sides.

---

void set_texture_margin(margin: Side, size: float) 

Sets the margin to size pixels for the specified Side.

---

void set_texture_margin_all(size: float) 

Sets the margin to size pixels for all sides.
# SyntaxHighlighter

Inherits: Resource < RefCounted < Object

Inherited By: CodeHighlighter, EditorSyntaxHighlighter

Base class for syntax highlighters. Provides syntax highlighting data to a TextEdit.

## Description

Base class for syntax highlighters. Provides syntax highlighting data to a TextEdit. The associated TextEdit will call into the SyntaxHighlighter on an as-needed basis.

Note: A SyntaxHighlighter instance should not be used across multiple TextEdit nodes.

## Methods

void | _clear_highlighting_cache() virtual
Dictionary | _get_line_syntax_highlighting(line: int) virtual const
void | _update_cache() virtual
void | clear_highlighting_cache()
Dictionary | get_line_syntax_highlighting(line: int)
TextEdit | get_text_edit() const
void | update_cache()

---

## Method Descriptions

void _clear_highlighting_cache() virtual 

Virtual method which can be overridden to clear any local caches.

---

Dictionary _get_line_syntax_highlighting(line: int) virtual const 

Virtual method which can be overridden to return syntax highlighting data.

See get_line_syntax_highlighting() for more details.

---

void _update_cache() virtual 

Virtual method which can be overridden to update any local caches.

---

void clear_highlighting_cache() 

Clears all cached syntax highlighting data.

Then calls overridable method _clear_highlighting_cache().

---

Dictionary get_line_syntax_highlighting(line: int) 

Returns the syntax highlighting data for the line at index line. If the line is not cached, calls _get_line_syntax_highlighting() first to calculate the data.

Each entry is a column number containing a nested Dictionary. The column number denotes the start of a region, the region will end if another region is found, or at the end of the line. The nested Dictionary contains the data for that region. Currently only the key "color" is supported.

Example: Possible return value. This means columns 0 to 4 should be red, and columns 5 to the end of the line should be green:

```gdscript
{
    0: {
        "color": Color(1, 0, 0)
    },
    5: {
        "color": Color(0, 1, 0)
    }
}
```

---

TextEdit get_text_edit() const 

Returns the associated TextEdit node.

---

void update_cache() 

Clears then updates the SyntaxHighlighter caches. Override _update_cache() for a callback.

Note: This is called automatically when the associated TextEdit node, updates its own cache.
# SystemFont

Inherits: Font < Resource < RefCounted < Object

A font loaded from a system font. Falls back to a default theme font if not implemented on the host OS.

## Description

SystemFont loads a font from a system font with the first matching name from font_names.

It will attempt to match font style, but it's not guaranteed.

The returned font might be part of a font collection or be a variable font with OpenType "weight", "width" and/or "italic" features set.

You can create FontVariation of the system font for precise control over its features.

Note: This class is implemented on iOS, Linux, macOS and Windows, on other platforms it will fallback to default theme font.

## Properties

bool | allow_system_fallback | true
FontAntialiasing | antialiasing | 1
bool | disable_embedded_bitmaps | true
bool | font_italic | false
PackedStringArray | font_names | PackedStringArray()
int | font_stretch | 100
int | font_weight | 400
bool | force_autohinter | false
bool | generate_mipmaps | false
Hinting | hinting | 1
bool | keep_rounding_remainders | true
bool | modulate_color_glyphs | false
int | msdf_pixel_range | 16
int | msdf_size | 48
bool | multichannel_signed_distance_field | false
float | oversampling | 0.0
SubpixelPositioning | subpixel_positioning | 1

---

## Property Descriptions

bool allow_system_fallback = true 

- void set_allow_system_fallback(value: bool)
- bool is_allow_system_fallback()

If set to true, system fonts can be automatically used as fallbacks.

---

FontAntialiasing antialiasing = 1 

- void set_antialiasing(value: FontAntialiasing)
- FontAntialiasing get_antialiasing()

Font anti-aliasing mode.

---

bool disable_embedded_bitmaps = true 

- void set_disable_embedded_bitmaps(value: bool)
- bool get_disable_embedded_bitmaps()

If set to true, embedded font bitmap loading is disabled (bitmap-only and color fonts ignore this property).

---

bool font_italic = false 

- void set_font_italic(value: bool)
- bool get_font_italic()

If set to true, italic or oblique font is preferred.

---

PackedStringArray font_names = PackedStringArray() 

- void set_font_names(value: PackedStringArray)
- PackedStringArray get_font_names()

Array of font family names to search, first matching font found is used.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

int font_stretch = 100 

- void set_font_stretch(value: int)
- int get_font_stretch()

Preferred font stretch amount, compared to a normal width. A percentage value between 50% and 200%.

---

int font_weight = 400 

- void set_font_weight(value: int)
- int get_font_weight()

Preferred weight (boldness) of the font. A value in the 100...999 range, normal font weight is 400, bold font weight is 700.

---

bool force_autohinter = false 

- void set_force_autohinter(value: bool)
- bool is_force_autohinter()

If set to true, auto-hinting is supported and preferred over font built-in hinting.

---

bool generate_mipmaps = false 

- void set_generate_mipmaps(value: bool)
- bool get_generate_mipmaps()

If set to true, generate mipmaps for the font textures.

---

Hinting hinting = 1 

- void set_hinting(value: Hinting)
- Hinting get_hinting()

Font hinting mode.

---

bool keep_rounding_remainders = true 

- void set_keep_rounding_remainders(value: bool)
- bool get_keep_rounding_remainders()

If set to true, when aligning glyphs to the pixel boundaries rounding remainders are accumulated to ensure more uniform glyph distribution. This setting has no effect if subpixel positioning is enabled.

---

bool modulate_color_glyphs = false 

- void set_modulate_color_glyphs(value: bool)
- bool is_modulate_color_glyphs()

If set to true, color modulation is applied when drawing colored glyphs, otherwise it's applied to the monochrome glyphs only.

---

int msdf_pixel_range = 16 

- void set_msdf_pixel_range(value: int)
- int get_msdf_pixel_range()

The width of the range around the shape between the minimum and maximum representable signed distance. If using font outlines, msdf_pixel_range must be set to at least twice the size of the largest font outline. The default msdf_pixel_range value of 16 allows outline sizes up to 8 to look correct.

---

int msdf_size = 48 

- void set_msdf_size(value: int)
- int get_msdf_size()

Source font size used to generate MSDF textures. Higher values allow for more precision, but are slower to render and require more memory. Only increase this value if you notice a visible lack of precision in glyph rendering.

---

bool multichannel_signed_distance_field = false 

- void set_multichannel_signed_distance_field(value: bool)
- bool is_multichannel_signed_distance_field()

If set to true, glyphs of all sizes are rendered using single multichannel signed distance field generated from the dynamic font vector data.

---

float oversampling = 0.0 

- void set_oversampling(value: float)
- float get_oversampling()

If set to a positive value, overrides the oversampling factor of the viewport this font is used in. See Viewport.oversampling. This value doesn't override the oversampling parameter of draw_* methods.

---

SubpixelPositioning subpixel_positioning = 1 

- void set_subpixel_positioning(value: SubpixelPositioning)
- SubpixelPositioning get_subpixel_positioning()

Font glyph subpixel positioning mode. Subpixel positioning provides shaper text and better kerning for smaller font sizes, at the cost of memory usage and font rasterization speed. Use TextServer.SUBPIXEL_POSITIONING_AUTO to automatically enable it based on the font size.
# TextMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Generate a PrimitiveMesh from the text.

## Description

Generate a PrimitiveMesh from the text.

TextMesh can be generated only when using dynamic fonts with vector glyph contours. Bitmap fonts (including bitmap data in the TrueType/OpenType containers, like color emoji fonts) are not supported.

The UV layout is arranged in 4 horizontal strips, top to bottom: 40% of the height for the front face, 40% for the back face, 10% for the outer edges and 10% for the inner edges.

## Tutorials

- 3D text

## Properties

AutowrapMode | autowrap_mode | 0
float | curve_step | 0.5
float | depth | 0.05
Font | font |
int | font_size | 16
HorizontalAlignment | horizontal_alignment | 1
BitField[JustificationFlag] | justification_flags | 163
String | language | ""
float | line_spacing | 0.0
Vector2 | offset | Vector2(0, 0)
float | pixel_size | 0.01
StructuredTextParser | structured_text_bidi_override | 0
Array | structured_text_bidi_override_options | []
String | text | ""
Direction | text_direction | 0
bool | uppercase | false
VerticalAlignment | vertical_alignment | 1
float | width | 500.0

---

## Property Descriptions

AutowrapMode autowrap_mode = 0 

- void set_autowrap_mode(value: AutowrapMode)
- AutowrapMode get_autowrap_mode()

If set to something other than TextServer.AUTOWRAP_OFF, the text gets wrapped inside the node's bounding rectangle. If you resize the node, it will change its height automatically to show all the text.

---

float curve_step = 0.5 

- void set_curve_step(value: float)
- float get_curve_step()

Step (in pixels) used to approximate Bézier curves. Lower values result in smoother curves, but is slower to generate and render. Consider adjusting this according to the font size and the typical viewing distance.

Note: Changing this property will regenerate the mesh, which is a slow operation, especially with large font sizes and long texts.

---

float depth = 0.05 

- void set_depth(value: float)
- float get_depth()

Depths of the mesh, if set to 0.0 only front surface, is generated, and UV layout is changed to use full texture for the front face only.

---

Font font 

- void set_font(value: Font)
- Font get_font()

Font configuration used to display text.

---

int font_size = 16 

- void set_font_size(value: int)
- int get_font_size()

Font size of the TextMesh's text. This property works in tandem with pixel_size. Higher values will result in a more detailed font, regardless of curve_step and pixel_size. Consider keeping this value below 63 (inclusive) for good performance, and adjust pixel_size as needed to enlarge text.

Note: Changing this property will regenerate the mesh, which is a slow operation, especially with large font sizes and long texts. To change the text's size in real-time efficiently, change the node's Node3D.scale instead.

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

Vector2 offset = Vector2(0, 0) 

- void set_offset(value: Vector2)
- Vector2 get_offset()

The text drawing offset (in pixels).

Note: Changing this property will regenerate the mesh, which is a slow operation. To change the text's position in real-time efficiently, change the node's Node3D.position instead.

---

float pixel_size = 0.01 

- void set_pixel_size(value: float)
- float get_pixel_size()

The size of one pixel's width on the text to scale it in 3D. This property works in tandem with font_size.

Note: Changing this property will regenerate the mesh, which is a slow operation, especially with large font sizes and long texts. To change the text's size in real-time efficiently, change the node's Node3D.scale instead.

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

The text to generate mesh from.

Note: Due to being a Resource, it doesn't follow the rules of Node.auto_translate_mode. If disabling translation is desired, it should be done manually with Object.set_message_translation().

---

Direction text_direction = 0 

- void set_text_direction(value: Direction)
- Direction get_text_direction()

Base text writing direction.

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

Text width (in pixels), used for fill alignment.
# Texture

Inherits: Resource < RefCounted < Object

Inherited By: Texture2D, Texture3D, TextureLayered

Base class for all texture types.

## Description

Texture is the base class for all texture types. Common texture types are Texture2D and ImageTexture. See also Image.
# Texture2D

Inherits: Texture < Resource < RefCounted < Object

Inherited By: AnimatedTexture, AtlasTexture, CameraTexture, CanvasTexture, CompressedTexture2D, CurveTexture, CurveXYZTexture, DPITexture, DrawableTexture2D, ExternalTexture, GradientTexture1D, GradientTexture2D, ImageTexture, MeshTexture, NoiseTexture2D, PlaceholderTexture2D, PortableCompressedTexture2D, Texture2DRD, ViewportTexture

Texture for 2D and 3D.

## Description

A texture works by registering an image in the video hardware, which then can be used in 3D models or 2D Sprite2D or GUI Control.

Textures are often created by loading them from a file. See @GDScript.load().

Texture2D is a base for other resources. It cannot be used directly.

Note: The maximum texture size is 16384×16384 pixels due to graphics hardware limitations. Larger textures may fail to import.

## Methods

void | _draw(to_canvas_item: RID, pos: Vector2, modulate: Color, transpose: bool) virtual const
void | _draw_rect(to_canvas_item: RID, rect: Rect2, tile: bool, modulate: Color, transpose: bool) virtual const
void | _draw_rect_region(to_canvas_item: RID, rect: Rect2, src_rect: Rect2, modulate: Color, transpose: bool, clip_uv: bool) virtual const
Format | _get_format() virtual const
int | _get_height() virtual required const
Image | _get_image() virtual const
int | _get_mipmap_count() virtual const
int | _get_width() virtual required const
bool | _has_alpha() virtual const
bool | _has_mipmaps() virtual const
bool | _is_pixel_opaque(x: int, y: int) virtual const
Resource | create_placeholder() const
void | draw(canvas_item: RID, position: Vector2, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false) const
void | draw_rect(canvas_item: RID, rect: Rect2, tile: bool, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false) const
void | draw_rect_region(canvas_item: RID, rect: Rect2, src_rect: Rect2, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false, clip_uv: bool = true) const
Format | get_format() const
int | get_height() const
Image | get_image() const
int | get_mipmap_count() const
Vector2 | get_size() const
int | get_width() const
bool | has_alpha() const
bool | has_mipmaps() const

---

## Method Descriptions

void _draw(to_canvas_item: RID, pos: Vector2, modulate: Color, transpose: bool) virtual const 

Called when the entire Texture2D is requested to be drawn over a CanvasItem, with the top-left offset specified in pos. modulate specifies a multiplier for the colors being drawn, while transpose specifies whether drawing should be performed in column-major order instead of row-major order (resulting in 90-degree clockwise rotation).

Note: This is only used in 2D rendering, not 3D.

---

void _draw_rect(to_canvas_item: RID, rect: Rect2, tile: bool, modulate: Color, transpose: bool) virtual const 

Called when the Texture2D is requested to be drawn onto CanvasItem's specified rect. modulate specifies a multiplier for the colors being drawn, while transpose specifies whether drawing should be performed in column-major order instead of row-major order (resulting in 90-degree clockwise rotation).

Note: This is only used in 2D rendering, not 3D.

---

void _draw_rect_region(to_canvas_item: RID, rect: Rect2, src_rect: Rect2, modulate: Color, transpose: bool, clip_uv: bool) virtual const 

Called when a part of the Texture2D specified by src_rect's coordinates is requested to be drawn onto CanvasItem's specified rect. modulate specifies a multiplier for the colors being drawn, while transpose specifies whether drawing should be performed in column-major order instead of row-major order (resulting in 90-degree clockwise rotation).

Note: This is only used in 2D rendering, not 3D.

---

Format _get_format() virtual const 

Called when get_format() is called.

---

int _get_height() virtual required const 

Called when the Texture2D's height is queried.

---

Image _get_image() virtual const 

Called when get_image() is called.

---

int _get_mipmap_count() virtual const 

Called when get_mipmap_count() is called.

---

int _get_width() virtual required const 

Called when the Texture2D's width is queried.

---

bool _has_alpha() virtual const 

Called when the presence of an alpha channel in the Texture2D is queried.

---

bool _has_mipmaps() virtual const 

Called when has_mipmaps() is called.

---

bool _is_pixel_opaque(x: int, y: int) virtual const 

Called when a pixel's opaque state in the Texture2D is queried at the specified (x, y) position.

---

Resource create_placeholder() const 

Creates a placeholder version of this resource (PlaceholderTexture2D).

---

void draw(canvas_item: RID, position: Vector2, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false) const 

Draws the texture using a CanvasItem with the RenderingServer API at the specified position.

---

void draw_rect(canvas_item: RID, rect: Rect2, tile: bool, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false) const 

Draws the texture using a CanvasItem with the RenderingServer API.

---

void draw_rect_region(canvas_item: RID, rect: Rect2, src_rect: Rect2, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false, clip_uv: bool = true) const 

Draws a part of the texture using a CanvasItem with the RenderingServer API.

---

Format get_format() const 

Returns the image format of the texture.

---

int get_height() const 

Returns the texture height in pixels.

---

Image get_image() const 

Returns an Image that is a copy of data from this Texture2D (a new Image is created each time). Images can be accessed and manipulated directly.

Note: This will return null if this Texture2D is invalid.

Note: This will fetch the texture data from the GPU, which might cause performance problems when overused. Avoid calling get_image() every frame, especially on large textures.

---

int get_mipmap_count() const 

Returns the number of mipmaps of the texture.

---

Vector2 get_size() const 

Returns the texture size in pixels.

---

int get_width() const 

Returns the texture width in pixels.

---

bool has_alpha() const 

Returns true if this Texture2D has an alpha channel.

---

bool has_mipmaps() const 

Returns true if the texture has mipmaps.
# Texture2DArray

Inherits: ImageTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

A single texture resource which consists of multiple, separate images. Each image has the same dimensions and number of mipmap levels.

## Description

A Texture2DArray is different from a Texture3D: The Texture2DArray does not support trilinear interpolation between the Images, i.e. no blending. See also Cubemap and CubemapArray, which are texture arrays with specialized cubemap functions.

A Texture2DArray is also different from an AtlasTexture: In a Texture2DArray, all images are treated separately. In an atlas, the regions (i.e. the single images) can be of different sizes. Furthermore, you usually need to add a padding around the regions, to prevent accidental UV mapping to more than one region. The same goes for mipmapping: Mipmap chains are handled separately for each layer. In an atlas, the slicing has to be done manually in the fragment shader.

To create such a texture file yourself, reimport your image files using the Godot Editor import presets. To create a Texture2DArray from code, use ImageTextureLayered.create_from_images() on an instance of the Texture2DArray class.

## Methods

Resource | create_placeholder() const

---

## Method Descriptions

Resource create_placeholder() const 

Creates a placeholder version of this resource (PlaceholderTexture2DArray).
# Texture2DArrayRD

Inherits: TextureLayeredRD < TextureLayered < Texture < Resource < RefCounted < Object

Texture Array for 2D that is bound to a texture created on the RenderingDevice.

## Description

This texture array class allows you to use a 2D array texture created directly on the RenderingDevice as a texture for materials, meshes, etc.

Note: Texture2DArrayRD is intended for low-level usage with RenderingDevice. For most use cases, use Texture2DArray instead.

## Tutorials

- Compute Texture demo [https://godotengine.org/asset-library/asset/2764]
# Texture2DRD

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Texture for 2D that is bound to a texture created on the RenderingDevice.

## Description

This texture class allows you to use a 2D texture created directly on the RenderingDevice as a texture for materials, meshes, etc.

Note: Texture2DRD is intended for low-level usage with RenderingDevice. For most use cases, use Texture2D instead.

## Tutorials

- Compute Texture demo [https://godotengine.org/asset-library/asset/2764]

## Properties

bool | resource_local_to_scene | false (overrides Resource)
RID | texture_rd_rid |

---

## Property Descriptions

RID texture_rd_rid 

- void set_texture_rd_rid(value: RID)
- RID get_texture_rd_rid()

The RID of the texture object created on the RenderingDevice.
# Texture3D

Inherits: Texture < Resource < RefCounted < Object

Inherited By: CompressedTexture3D, ImageTexture3D, NoiseTexture3D, PlaceholderTexture3D, Texture3DRD

Base class for 3-dimensional textures.

## Description

Base class for ImageTexture3D and CompressedTexture3D. Cannot be used directly, but contains all the functions necessary for accessing the derived resource types. Texture3D is the base class for all 3-dimensional texture types. See also TextureLayered.

All images need to have the same width, height and number of mipmap levels.

To create such a texture file yourself, reimport your image files using the Godot Editor import presets.

## Methods

Array[Image] | _get_data() virtual required const
int | _get_depth() virtual required const
Format | _get_format() virtual required const
int | _get_height() virtual required const
int | _get_width() virtual required const
bool | _has_mipmaps() virtual required const
Resource | create_placeholder() const
Array[Image] | get_data() const
int | get_depth() const
Format | get_format() const
int | get_height() const
int | get_width() const
bool | has_mipmaps() const

---

## Method Descriptions

Array[Image] _get_data() virtual required const 

Called when the Texture3D's data is queried.

---

int _get_depth() virtual required const 

Called when the Texture3D's depth is queried.

---

Format _get_format() virtual required const 

Called when the Texture3D's format is queried.

---

int _get_height() virtual required const 

Called when the Texture3D's height is queried.

---

int _get_width() virtual required const 

Called when the Texture3D's width is queried.

---

bool _has_mipmaps() virtual required const 

Called when the presence of mipmaps in the Texture3D is queried.

---

Resource create_placeholder() const 

Creates a placeholder version of this resource (PlaceholderTexture3D).

---

Array[Image] get_data() const 

Returns the Texture3D's data as an array of Images. Each Image represents a slice of the Texture3D, with different slices mapping to different depth (Z axis) levels.

---

int get_depth() const 

Returns the Texture3D's depth in pixels. Depth is typically represented by the Z axis (a dimension not present in Texture2D).

---

Format get_format() const 

Returns the current format being used by this texture.

---

int get_height() const 

Returns the Texture3D's height in pixels. Width is typically represented by the Y axis.

---

int get_width() const 

Returns the Texture3D's width in pixels. Width is typically represented by the X axis.

---

bool has_mipmaps() const 

Returns true if the Texture3D has generated mipmaps.
# Texture3DRD

Inherits: Texture3D < Texture < Resource < RefCounted < Object

Texture for 3D that is bound to a texture created on the RenderingDevice.

## Description

This texture class allows you to use a 3D texture created directly on the RenderingDevice as a texture for materials, meshes, etc.

Note: Texture3DRD is intended for low-level usage with RenderingDevice. For most use cases, use Texture3D instead.

## Tutorials

- Compute Texture demo [https://godotengine.org/asset-library/asset/2764]

## Properties

RID | texture_rd_rid

---

## Property Descriptions

RID texture_rd_rid 

- void set_texture_rd_rid(value: RID)
- RID get_texture_rd_rid()

The RID of the texture object created on the RenderingDevice.
# TextureCubemapArrayRD

Inherits: TextureLayeredRD < TextureLayered < Texture < Resource < RefCounted < Object

Texture Array for Cubemaps that is bound to a texture created on the RenderingDevice.

## Description

This texture class allows you to use a cubemap array texture created directly on the RenderingDevice as a texture for materials, meshes, etc.

Note: TextureCubemapArrayRD is intended for low-level usage with RenderingDevice. For most use cases, use CubemapArray instead.

## Tutorials

- Compute Texture demo [https://godotengine.org/asset-library/asset/2764]
# TextureCubemapRD

Inherits: TextureLayeredRD < TextureLayered < Texture < Resource < RefCounted < Object

Texture for Cubemap that is bound to a texture created on the RenderingDevice.

## Description

This texture class allows you to use a cubemap texture created directly on the RenderingDevice as a texture for materials, meshes, etc.

Note: TextureCubemapRD is intended for low-level usage with RenderingDevice. For most use cases, use Cubemap instead.

## Tutorials

- Compute Texture demo [https://godotengine.org/asset-library/asset/2764]
# TextureLayered

Inherits: Texture < Resource < RefCounted < Object

Inherited By: CompressedTextureLayered, ImageTextureLayered, PlaceholderTextureLayered, TextureLayeredRD

Base class for texture types which contain the data of multiple Images. Each image is of the same size and format.

## Description

Base class for ImageTextureLayered and CompressedTextureLayered. Cannot be used directly, but contains all the functions necessary for accessing the derived resource types. See also Texture3D.

Data is set on a per-layer basis. For Texture2DArrays, the layer specifies the array layer.

All images need to have the same width, height and number of mipmap levels.

A TextureLayered can be loaded with ResourceLoader.load().

Internally, Godot maps these files to their respective counterparts in the target rendering driver (Vulkan, OpenGL3).

## Methods

Format | _get_format() virtual required const
int | _get_height() virtual required const
Image | _get_layer_data(layer_index: int) virtual required const
int | _get_layered_type() virtual required const
int | _get_layers() virtual required const
int | _get_width() virtual required const
bool | _has_mipmaps() virtual required const
Format | get_format() const
int | get_height() const
Image | get_layer_data(layer: int) const
LayeredType | get_layered_type() const
int | get_layers() const
int | get_width() const
bool | has_mipmaps() const

---

## Enumerations

enum LayeredType
LayeredType LAYERED_TYPE_2D_ARRAY = 0

Texture is a generic Texture2DArray.

LayeredType LAYERED_TYPE_CUBEMAP = 1

Texture is a Cubemap, with each side in its own layer (6 in total).

LayeredType LAYERED_TYPE_CUBEMAP_ARRAY = 2

Texture is a CubemapArray, with each cubemap being made of 6 layers.

---

## Method Descriptions

Format _get_format() virtual required const 

Called when the TextureLayered's format is queried.

---

int _get_height() virtual required const 

Called when the TextureLayered's height is queried.

---

Image _get_layer_data(layer_index: int) virtual required const 

Called when the data for a layer in the TextureLayered is queried.

---

int _get_layered_type() virtual required const 

Called when the layers' type in the TextureLayered is queried.

---

int _get_layers() virtual required const 

Called when the number of layers in the TextureLayered is queried.

---

int _get_width() virtual required const 

Called when the TextureLayered's width queried.

---

bool _has_mipmaps() virtual required const 

Called when the presence of mipmaps in the TextureLayered is queried.

---

Format get_format() const 

Returns the current format being used by this texture.

---

int get_height() const 

Returns the height of the texture in pixels. Height is typically represented by the Y axis.

---

Image get_layer_data(layer: int) const 

Returns an Image resource with the data from specified layer.

---

LayeredType get_layered_type() const 

Returns the TextureLayered's type. The type determines how the data is accessed, with cubemaps having special types.

---

int get_layers() const 

Returns the number of referenced Images.

---

int get_width() const 

Returns the width of the texture in pixels. Width is typically represented by the X axis.

---

bool has_mipmaps() const 

Returns true if the layers have generated mipmaps.
# TextureLayeredRD

Inherits: TextureLayered < Texture < Resource < RefCounted < Object

Inherited By: Texture2DArrayRD, TextureCubemapArrayRD, TextureCubemapRD

Abstract base class for layered texture RD types.

## Description

Base class for Texture2DArrayRD, TextureCubemapRD and TextureCubemapArrayRD. Cannot be used directly, but contains all the functions necessary for accessing the derived resource types.

Note: TextureLayeredRD is intended for low-level usage with RenderingDevice. For most use cases, use TextureLayered instead.

## Tutorials

- Compute Texture demo [https://godotengine.org/asset-library/asset/2764]

## Properties

RID | texture_rd_rid

---

## Property Descriptions

RID texture_rd_rid 

- void set_texture_rd_rid(value: RID)
- RID get_texture_rd_rid()

The RID of the texture object created on the RenderingDevice.
# Theme

Inherits: Resource < RefCounted < Object

A resource used for styling/skinning Controls and Windows.

## Description

A resource used for styling/skinning Control and Window nodes. While individual controls can be styled using their local theme overrides (see Control.add_theme_color_override()), theme resources allow you to store and apply the same settings across all controls sharing the same type (e.g. style all Buttons the same). One theme resource can be used for the entire project, but you can also set a separate theme resource to a branch of control nodes. A theme resource assigned to a control applies to the control itself, as well as all of its direct and indirect children (as long as a chain of controls is uninterrupted).

Use ProjectSettings.gui/theme/custom to set up a project-scope theme that will be available to every control in your project.

Use Control.theme of any control node to set up a theme that will be available to that control and all of its direct and indirect children.

## Tutorials

- GUI skinning
- Using the theme editor

## Properties

float | default_base_scale | 0.0
Font | default_font |
int | default_font_size | -1

## Methods

void | add_type(theme_type: StringName)
void | clear()
void | clear_color(name: StringName, theme_type: StringName)
void | clear_constant(name: StringName, theme_type: StringName)
void | clear_font(name: StringName, theme_type: StringName)
void | clear_font_size(name: StringName, theme_type: StringName)
void | clear_icon(name: StringName, theme_type: StringName)
void | clear_stylebox(name: StringName, theme_type: StringName)
void | clear_theme_item(data_type: DataType, name: StringName, theme_type: StringName)
void | clear_type_variation(theme_type: StringName)
Color | get_color(name: StringName, theme_type: StringName) const
PackedStringArray | get_color_list(theme_type: String) const
PackedStringArray | get_color_type_list() const
int | get_constant(name: StringName, theme_type: StringName) const
PackedStringArray | get_constant_list(theme_type: String) const
PackedStringArray | get_constant_type_list() const
Font | get_font(name: StringName, theme_type: StringName) const
PackedStringArray | get_font_list(theme_type: String) const
int | get_font_size(name: StringName, theme_type: StringName) const
PackedStringArray | get_font_size_list(theme_type: String) const
PackedStringArray | get_font_size_type_list() const
PackedStringArray | get_font_type_list() const
Texture2D | get_icon(name: StringName, theme_type: StringName) const
PackedStringArray | get_icon_list(theme_type: String) const
PackedStringArray | get_icon_type_list() const
StyleBox | get_stylebox(name: StringName, theme_type: StringName) const
PackedStringArray | get_stylebox_list(theme_type: String) const
PackedStringArray | get_stylebox_type_list() const
Variant | get_theme_item(data_type: DataType, name: StringName, theme_type: StringName) const
PackedStringArray | get_theme_item_list(data_type: DataType, theme_type: String) const
PackedStringArray | get_theme_item_type_list(data_type: DataType) const
PackedStringArray | get_type_list() const
StringName | get_type_variation_base(theme_type: StringName) const
PackedStringArray | get_type_variation_list(base_type: StringName) const
bool | has_color(name: StringName, theme_type: StringName) const
bool | has_constant(name: StringName, theme_type: StringName) const
bool | has_default_base_scale() const
bool | has_default_font() const
bool | has_default_font_size() const
bool | has_font(name: StringName, theme_type: StringName) const
bool | has_font_size(name: StringName, theme_type: StringName) const
bool | has_icon(name: StringName, theme_type: StringName) const
bool | has_stylebox(name: StringName, theme_type: StringName) const
bool | has_theme_item(data_type: DataType, name: StringName, theme_type: StringName) const
bool | is_type_variation(theme_type: StringName, base_type: StringName) const
void | merge_with(other: Theme)
void | remove_type(theme_type: StringName)
void | rename_color(old_name: StringName, name: StringName, theme_type: StringName)
void | rename_constant(old_name: StringName, name: StringName, theme_type: StringName)
void | rename_font(old_name: StringName, name: StringName, theme_type: StringName)
void | rename_font_size(old_name: StringName, name: StringName, theme_type: StringName)
void | rename_icon(old_name: StringName, name: StringName, theme_type: StringName)
void | rename_stylebox(old_name: StringName, name: StringName, theme_type: StringName)
void | rename_theme_item(data_type: DataType, old_name: StringName, name: StringName, theme_type: StringName)
void | rename_type(old_theme_type: StringName, theme_type: StringName)
void | set_color(name: StringName, theme_type: StringName, color: Color)
void | set_constant(name: StringName, theme_type: StringName, constant: int)
void | set_font(name: StringName, theme_type: StringName, font: Font)
void | set_font_size(name: StringName, theme_type: StringName, font_size: int)
void | set_icon(name: StringName, theme_type: StringName, texture: Texture2D)
void | set_stylebox(name: StringName, theme_type: StringName, texture: StyleBox)
void | set_theme_item(data_type: DataType, name: StringName, theme_type: StringName, value: Variant)
void | set_type_variation(theme_type: StringName, base_type: StringName)

---

## Enumerations

enum DataType
DataType DATA_TYPE_COLOR = 0

Theme's Color item type.

DataType DATA_TYPE_CONSTANT = 1

Theme's constant item type.

DataType DATA_TYPE_FONT = 2

Theme's Font item type.

DataType DATA_TYPE_FONT_SIZE = 3

Theme's font size item type.

DataType DATA_TYPE_ICON = 4

Theme's icon Texture2D item type.

DataType DATA_TYPE_STYLEBOX = 5

Theme's StyleBox item type.

DataType DATA_TYPE_MAX = 6

Maximum value for the DataType enum.

---

## Property Descriptions

float default_base_scale = 0.0 

- void set_default_base_scale(value: float)
- float get_default_base_scale()

The default base scale factor of this theme resource. Used by some controls to scale their visual properties based on the global scale factor. If this value is set to 0.0, the global scale factor is used (see ThemeDB.fallback_base_scale).

Use has_default_base_scale() to check if this value is valid.

---

Font default_font 

- void set_default_font(value: Font)
- Font get_default_font()

The default font of this theme resource. Used as the default value when trying to fetch a font resource that doesn't exist in this theme or is in invalid state. If the default font is also missing or invalid, the engine fallback value is used (see ThemeDB.fallback_font).

Use has_default_font() to check if this value is valid.

---

int default_font_size = -1 

- void set_default_font_size(value: int)
- int get_default_font_size()

The default font size of this theme resource. Used as the default value when trying to fetch a font size value that doesn't exist in this theme or is in invalid state. If the default font size is also missing or invalid, the engine fallback value is used (see ThemeDB.fallback_font_size).

Values below 1 are invalid and can be used to unset the property. Use has_default_font_size() to check if this value is valid.

---

## Method Descriptions

void add_type(theme_type: StringName) 

Adds an empty theme type for every valid data type.

Note: Empty types are not saved with the theme. This method only exists to perform in-memory changes to the resource. Use available set_* methods to add theme items.

---

void clear() 

Removes all the theme properties defined on the theme resource.

---

void clear_color(name: StringName, theme_type: StringName) 

Removes the Color property defined by name and theme_type, if it exists.

Fails if it doesn't exist. Use has_color() to check for existence.

---

void clear_constant(name: StringName, theme_type: StringName) 

Removes the constant property defined by name and theme_type, if it exists.

Fails if it doesn't exist. Use has_constant() to check for existence.

---

void clear_font(name: StringName, theme_type: StringName) 

Removes the Font property defined by name and theme_type, if it exists.

Fails if it doesn't exist. Use has_font() to check for existence.

---

void clear_font_size(name: StringName, theme_type: StringName) 

Removes the font size property defined by name and theme_type, if it exists.

Fails if it doesn't exist. Use has_font_size() to check for existence.

---

void clear_icon(name: StringName, theme_type: StringName) 

Removes the icon property defined by name and theme_type, if it exists.

Fails if it doesn't exist. Use has_icon() to check for existence.

---

void clear_stylebox(name: StringName, theme_type: StringName) 

Removes the StyleBox property defined by name and theme_type, if it exists.

Fails if it doesn't exist. Use has_stylebox() to check for existence.

---

void clear_theme_item(data_type: DataType, name: StringName, theme_type: StringName) 

Removes the theme property of data_type defined by name and theme_type, if it exists.

Fails if it doesn't exist. Use has_theme_item() to check for existence.

Note: This method is analogous to calling the corresponding data type specific method, but can be used for more generalized logic.

---

void clear_type_variation(theme_type: StringName) 

Unmarks theme_type as being a variation of another theme type. See set_type_variation().

---

Color get_color(name: StringName, theme_type: StringName) const 

Returns the Color property defined by name and theme_type, if it exists.

Returns the default color value if the property doesn't exist. Use has_color() to check for existence.

---

PackedStringArray get_color_list(theme_type: String) const 

Returns a list of names for Color properties defined with theme_type. Use get_color_type_list() to get a list of possible theme type names.

---

PackedStringArray get_color_type_list() const 

Returns a list of all unique theme type names for Color properties. Use get_type_list() to get a list of all unique theme types.

---

int get_constant(name: StringName, theme_type: StringName) const 

Returns the constant property defined by name and theme_type, if it exists.

Returns 0 if the property doesn't exist. Use has_constant() to check for existence.

---

PackedStringArray get_constant_list(theme_type: String) const 

Returns a list of names for constant properties defined with theme_type. Use get_constant_type_list() to get a list of possible theme type names.

---

PackedStringArray get_constant_type_list() const 

Returns a list of all unique theme type names for constant properties. Use get_type_list() to get a list of all unique theme types.

---

Font get_font(name: StringName, theme_type: StringName) const 

Returns the Font property defined by name and theme_type, if it exists.

Returns the default theme font if the property doesn't exist and the default theme font is set up (see default_font). Use has_font() to check for existence of the property and has_default_font() to check for existence of the default theme font.

Returns the engine fallback font value, if neither exist (see ThemeDB.fallback_font).

---

PackedStringArray get_font_list(theme_type: String) const 

Returns a list of names for Font properties defined with theme_type. Use get_font_type_list() to get a list of possible theme type names.

---

int get_font_size(name: StringName, theme_type: StringName) const 

Returns the font size property defined by name and theme_type, if it exists.

Returns the default theme font size if the property doesn't exist and the default theme font size is set up (see default_font_size). Use has_font_size() to check for existence of the property and has_default_font_size() to check for existence of the default theme font.

Returns the engine fallback font size value, if neither exist (see ThemeDB.fallback_font_size).

---

PackedStringArray get_font_size_list(theme_type: String) const 

Returns a list of names for font size properties defined with theme_type. Use get_font_size_type_list() to get a list of possible theme type names.

---

PackedStringArray get_font_size_type_list() const 

Returns a list of all unique theme type names for font size properties. Use get_type_list() to get a list of all unique theme types.

---

PackedStringArray get_font_type_list() const 

Returns a list of all unique theme type names for Font properties. Use get_type_list() to get a list of all unique theme types.

---

Texture2D get_icon(name: StringName, theme_type: StringName) const 

Returns the icon property defined by name and theme_type, if it exists.

Returns the engine fallback icon value if the property doesn't exist (see ThemeDB.fallback_icon). Use has_icon() to check for existence.

---

PackedStringArray get_icon_list(theme_type: String) const 

Returns a list of names for icon properties defined with theme_type. Use get_icon_type_list() to get a list of possible theme type names.

---

PackedStringArray get_icon_type_list() const 

Returns a list of all unique theme type names for icon properties. Use get_type_list() to get a list of all unique theme types.

---

StyleBox get_stylebox(name: StringName, theme_type: StringName) const 

Returns the StyleBox property defined by name and theme_type, if it exists.

Returns the engine fallback stylebox value if the property doesn't exist (see ThemeDB.fallback_stylebox). Use has_stylebox() to check for existence.

---

PackedStringArray get_stylebox_list(theme_type: String) const 

Returns a list of names for StyleBox properties defined with theme_type. Use get_stylebox_type_list() to get a list of possible theme type names.

---

PackedStringArray get_stylebox_type_list() const 

Returns a list of all unique theme type names for StyleBox properties. Use get_type_list() to get a list of all unique theme types.

---

Variant get_theme_item(data_type: DataType, name: StringName, theme_type: StringName) const 

Returns the theme property of data_type defined by name and theme_type, if it exists.

Returns the engine fallback value if the property doesn't exist (see ThemeDB). Use has_theme_item() to check for existence.

Note: This method is analogous to calling the corresponding data type specific method, but can be used for more generalized logic.

---

PackedStringArray get_theme_item_list(data_type: DataType, theme_type: String) const 

Returns a list of names for properties of data_type defined with theme_type. Use get_theme_item_type_list() to get a list of possible theme type names.

Note: This method is analogous to calling the corresponding data type specific method, but can be used for more generalized logic.

---

PackedStringArray get_theme_item_type_list(data_type: DataType) const 

Returns a list of all unique theme type names for data_type properties. Use get_type_list() to get a list of all unique theme types.

Note: This method is analogous to calling the corresponding data type specific method, but can be used for more generalized logic.

---

PackedStringArray get_type_list() const 

Returns a list of all unique theme type names. Use the appropriate get_*_type_list method to get a list of unique theme types for a single data type.

---

StringName get_type_variation_base(theme_type: StringName) const 

Returns the name of the base theme type if theme_type is a valid variation type. Returns an empty string otherwise.

---

PackedStringArray get_type_variation_list(base_type: StringName) const 

Returns a list of all type variations for the given base_type.

---

bool has_color(name: StringName, theme_type: StringName) const 

Returns true if the Color property defined by name and theme_type exists.

Returns false if it doesn't exist. Use set_color() to define it.

---

bool has_constant(name: StringName, theme_type: StringName) const 

Returns true if the constant property defined by name and theme_type exists.

Returns false if it doesn't exist. Use set_constant() to define it.

---

bool has_default_base_scale() const 

Returns true if default_base_scale has a valid value.

Returns false if it doesn't. The value must be greater than 0.0 to be considered valid.

---

bool has_default_font() const 

Returns true if default_font has a valid value.

Returns false if it doesn't.

---

bool has_default_font_size() const 

Returns true if default_font_size has a valid value.

Returns false if it doesn't. The value must be greater than 0 to be considered valid.

---

bool has_font(name: StringName, theme_type: StringName) const 

Returns true if the Font property defined by name and theme_type exists, or if the default theme font is set up (see has_default_font()).

Returns false if neither exist. Use set_font() to define the property.

---

bool has_font_size(name: StringName, theme_type: StringName) const 

Returns true if the font size property defined by name and theme_type exists, or if the default theme font size is set up (see has_default_font_size()).

Returns false if neither exist. Use set_font_size() to define the property.

---

bool has_icon(name: StringName, theme_type: StringName) const 

Returns true if the icon property defined by name and theme_type exists.

Returns false if it doesn't exist. Use set_icon() to define it.

---

bool has_stylebox(name: StringName, theme_type: StringName) const 

Returns true if the StyleBox property defined by name and theme_type exists.

Returns false if it doesn't exist. Use set_stylebox() to define it.

---

bool has_theme_item(data_type: DataType, name: StringName, theme_type: StringName) const 

Returns true if the theme property of data_type defined by name and theme_type exists.

Returns false if it doesn't exist. Use set_theme_item() to define it.

Note: This method is analogous to calling the corresponding data type specific method, but can be used for more generalized logic.

---

bool is_type_variation(theme_type: StringName, base_type: StringName) const 

Returns true if theme_type is marked as a variation of base_type.

---

void merge_with(other: Theme) 

Adds missing and overrides existing definitions with values from the other theme resource.

Note: This modifies the current theme. If you want to merge two themes together without modifying either one, create a new empty theme and merge the other two into it one after another.

---

void remove_type(theme_type: StringName) 

Removes the theme type, gracefully discarding defined theme items. If the type is a variation, this information is also erased. If the type is a base for type variations, those variations lose their base.

---

void rename_color(old_name: StringName, name: StringName, theme_type: StringName) 

Renames the Color property defined by old_name and theme_type to name, if it exists.

Fails if it doesn't exist, or if a similar property with the new name already exists. Use has_color() to check for existence, and clear_color() to remove the existing property.

---

void rename_constant(old_name: StringName, name: StringName, theme_type: StringName) 

Renames the constant property defined by old_name and theme_type to name, if it exists.

Fails if it doesn't exist, or if a similar property with the new name already exists. Use has_constant() to check for existence, and clear_constant() to remove the existing property.

---

void rename_font(old_name: StringName, name: StringName, theme_type: StringName) 

Renames the Font property defined by old_name and theme_type to name, if it exists.

Fails if it doesn't exist, or if a similar property with the new name already exists. Use has_font() to check for existence, and clear_font() to remove the existing property.

---

void rename_font_size(old_name: StringName, name: StringName, theme_type: StringName) 

Renames the font size property defined by old_name and theme_type to name, if it exists.

Fails if it doesn't exist, or if a similar property with the new name already exists. Use has_font_size() to check for existence, and clear_font_size() to remove the existing property.

---

void rename_icon(old_name: StringName, name: StringName, theme_type: StringName) 

Renames the icon property defined by old_name and theme_type to name, if it exists.

Fails if it doesn't exist, or if a similar property with the new name already exists. Use has_icon() to check for existence, and clear_icon() to remove the existing property.

---

void rename_stylebox(old_name: StringName, name: StringName, theme_type: StringName) 

Renames the StyleBox property defined by old_name and theme_type to name, if it exists.

Fails if it doesn't exist, or if a similar property with the new name already exists. Use has_stylebox() to check for existence, and clear_stylebox() to remove the existing property.

---

void rename_theme_item(data_type: DataType, old_name: StringName, name: StringName, theme_type: StringName) 

Renames the theme property of data_type defined by old_name and theme_type to name, if it exists.

Fails if it doesn't exist, or if a similar property with the new name already exists. Use has_theme_item() to check for existence, and clear_theme_item() to remove the existing property.

Note: This method is analogous to calling the corresponding data type specific method, but can be used for more generalized logic.

---

void rename_type(old_theme_type: StringName, theme_type: StringName) 

Renames the theme type old_theme_type to theme_type, if the old type exists and the new one doesn't exist.

Note: Renaming a theme type to an empty name or a variation to a type associated with a built-in class removes type variation connections in a way that cannot be undone by reversing the rename alone.

---

void set_color(name: StringName, theme_type: StringName, color: Color) 

Creates or changes the value of the Color property defined by name and theme_type. Use clear_color() to remove the property.

---

void set_constant(name: StringName, theme_type: StringName, constant: int) 

Creates or changes the value of the constant property defined by name and theme_type. Use clear_constant() to remove the property.

---

void set_font(name: StringName, theme_type: StringName, font: Font) 

Creates or changes the value of the Font property defined by name and theme_type. Use clear_font() to remove the property.

---

void set_font_size(name: StringName, theme_type: StringName, font_size: int) 

Creates or changes the value of the font size property defined by name and theme_type. Use clear_font_size() to remove the property.

---

void set_icon(name: StringName, theme_type: StringName, texture: Texture2D) 

Creates or changes the value of the icon property defined by name and theme_type. Use clear_icon() to remove the property.

---

void set_stylebox(name: StringName, theme_type: StringName, texture: StyleBox) 

Creates or changes the value of the StyleBox property defined by name and theme_type. Use clear_stylebox() to remove the property.

---

void set_theme_item(data_type: DataType, name: StringName, theme_type: StringName, value: Variant) 

Creates or changes the value of the theme property of data_type defined by name and theme_type. Use clear_theme_item() to remove the property.

Fails if the value type is not accepted by data_type.

Note: This method is analogous to calling the corresponding data type specific method, but can be used for more generalized logic.

---

void set_type_variation(theme_type: StringName, base_type: StringName) 

Marks theme_type as a variation of base_type.

This adds theme_type as a suggested option for Control.theme_type_variation on a Control that is of the base_type class.

Variations can also be nested, i.e. base_type can be another variation. If a chain of variations ends with a base_type matching the class of the Control, the whole chain is going to be suggested as options.

Note: Suggestions only show up if this theme resource is set as the project default theme. See ProjectSettings.gui/theme/custom.
# TileMapPattern

Inherits: Resource < RefCounted < Object

Holds a pattern to be copied from or pasted into TileMaps.

## Description

This resource holds a set of cells to help bulk manipulations of TileMap.

A pattern always starts at the (0, 0) coordinates and cannot have cells with negative coordinates.

## Methods

int | get_cell_alternative_tile(coords: Vector2i) const
Vector2i | get_cell_atlas_coords(coords: Vector2i) const
int | get_cell_source_id(coords: Vector2i) const
Vector2i | get_size() const
Array[Vector2i] | get_used_cells() const
bool | has_cell(coords: Vector2i) const
bool | is_empty() const
void | remove_cell(coords: Vector2i, update_size: bool)
void | set_cell(coords: Vector2i, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = -1)
void | set_size(size: Vector2i)

---

## Method Descriptions

int get_cell_alternative_tile(coords: Vector2i) const 

Returns the tile alternative ID of the cell at coords.

---

Vector2i get_cell_atlas_coords(coords: Vector2i) const 

Returns the tile atlas coordinates ID of the cell at coords.

---

int get_cell_source_id(coords: Vector2i) const 

Returns the tile source ID of the cell at coords.

---

Vector2i get_size() const 

Returns the size, in cells, of the pattern.

---

Array[Vector2i] get_used_cells() const 

Returns the list of used cell coordinates in the pattern.

---

bool has_cell(coords: Vector2i) const 

Returns whether the pattern has a tile at the given coordinates.

---

bool is_empty() const 

Returns whether the pattern is empty or not.

---

void remove_cell(coords: Vector2i, update_size: bool) 

Remove the cell at the given coordinates.

---

void set_cell(coords: Vector2i, source_id: int = -1, atlas_coords: Vector2i = Vector2i(-1, -1), alternative_tile: int = -1) 

Sets the tile identifiers for the cell at coordinates coords. See TileMap.set_cell().

---

void set_size(size: Vector2i) 

Sets the size of the pattern.
# TileSet

Inherits: Resource < RefCounted < Object

Tile library for tilemaps.

## Description

A TileSet is a library of tiles for a TileMapLayer. A TileSet handles a list of TileSetSource, each of them storing a set of tiles.

Tiles can either be from a TileSetAtlasSource, which renders tiles out of a texture with support for physics, navigation, etc., or from a TileSetScenesCollectionSource, which exposes scene-based tiles.

Tiles are referenced by using three IDs: their source ID, their atlas coordinates ID, and their alternative tile ID.

A TileSet can be configured so that its tiles expose more or fewer properties. To do so, the TileSet resources use property layers, which you can add or remove depending on your needs.

For example, adding a physics layer allows giving collision shapes to your tiles. Each layer has dedicated properties (physics layer and mask), so you may add several TileSet physics layers for each type of collision you need.

See the functions to add new layers for more information.

## Tutorials

- Using Tilemaps
- 2D Platformer Demo [https://godotengine.org/asset-library/asset/2727]
- 2D Isometric Demo [https://godotengine.org/asset-library/asset/2718]
- 2D Hexagonal Demo [https://godotengine.org/asset-library/asset/2717]
- 2D Grid-based Navigation with AStarGrid2D Demo [https://godotengine.org/asset-library/asset/2723]
- 2D Role Playing Game (RPG) Demo [https://godotengine.org/asset-library/asset/2729]
- 2D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2719]

## Properties

TileLayout | tile_layout | 0
TileOffsetAxis | tile_offset_axis | 0
TileShape | tile_shape | 0
Vector2i | tile_size | Vector2i(16, 16)
bool | uv_clipping | false

## Methods

void | add_custom_data_layer(to_position: int = -1)
void | add_navigation_layer(to_position: int = -1)
void | add_occlusion_layer(to_position: int = -1)
int | add_pattern(pattern: TileMapPattern, index: int = -1)
void | add_physics_layer(to_position: int = -1)
int | add_source(source: TileSetSource, atlas_source_id_override: int = -1)
void | add_terrain(terrain_set: int, to_position: int = -1)
void | add_terrain_set(to_position: int = -1)
void | cleanup_invalid_tile_proxies()
void | clear_terrains(terrain_set: int)
void | clear_tile_proxies()
Array | get_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int)
Array | get_coords_level_tile_proxy(source_from: int, coords_from: Vector2i)
int | get_custom_data_layer_by_name(layer_name: String) const
String | get_custom_data_layer_name(layer_index: int) const
Variant.Type | get_custom_data_layer_type(layer_index: int) const
int | get_custom_data_layers_count() const
bool | get_navigation_layer_layer_value(layer_index: int, layer_number: int) const
int | get_navigation_layer_layers(layer_index: int) const
int | get_navigation_layers_count() const
int | get_next_source_id() const
int | get_occlusion_layer_light_mask(layer_index: int) const
bool | get_occlusion_layer_sdf_collision(layer_index: int) const
int | get_occlusion_layers_count() const
TileMapPattern | get_pattern(index: int = -1)
int | get_patterns_count()
int | get_physics_layer_collision_layer(layer_index: int) const
int | get_physics_layer_collision_mask(layer_index: int) const
float | get_physics_layer_collision_priority(layer_index: int) const
PhysicsMaterial | get_physics_layer_physics_material(layer_index: int) const
int | get_physics_layers_count() const
TileSetSource | get_source(source_id: int) const
int | get_source_count() const
int | get_source_id(index: int) const
int | get_source_level_tile_proxy(source_from: int)
Color | get_terrain_color(terrain_set: int, terrain_index: int) const
String | get_terrain_name(terrain_set: int, terrain_index: int) const
TerrainMode | get_terrain_set_mode(terrain_set: int) const
int | get_terrain_sets_count() const
int | get_terrains_count(terrain_set: int) const
bool | has_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int)
bool | has_coords_level_tile_proxy(source_from: int, coords_from: Vector2i)
bool | has_custom_data_layer_by_name(layer_name: String) const
bool | has_source(source_id: int) const
bool | has_source_level_tile_proxy(source_from: int)
Array | map_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int) const
void | move_custom_data_layer(layer_index: int, to_position: int)
void | move_navigation_layer(layer_index: int, to_position: int)
void | move_occlusion_layer(layer_index: int, to_position: int)
void | move_physics_layer(layer_index: int, to_position: int)
void | move_terrain(terrain_set: int, terrain_index: int, to_position: int)
void | move_terrain_set(terrain_set: int, to_position: int)
void | remove_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int)
void | remove_coords_level_tile_proxy(source_from: int, coords_from: Vector2i)
void | remove_custom_data_layer(layer_index: int)
void | remove_navigation_layer(layer_index: int)
void | remove_occlusion_layer(layer_index: int)
void | remove_pattern(index: int)
void | remove_physics_layer(layer_index: int)
void | remove_source(source_id: int)
void | remove_source_level_tile_proxy(source_from: int)
void | remove_terrain(terrain_set: int, terrain_index: int)
void | remove_terrain_set(terrain_set: int)
void | set_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int, source_to: int, coords_to: Vector2i, alternative_to: int)
void | set_coords_level_tile_proxy(source_from: int, coords_from: Vector2i, source_to: int, coords_to: Vector2i)
void | set_custom_data_layer_name(layer_index: int, layer_name: String)
void | set_custom_data_layer_type(layer_index: int, layer_type: Variant.Type)
void | set_navigation_layer_layer_value(layer_index: int, layer_number: int, value: bool)
void | set_navigation_layer_layers(layer_index: int, layers: int)
void | set_occlusion_layer_light_mask(layer_index: int, light_mask: int)
void | set_occlusion_layer_sdf_collision(layer_index: int, sdf_collision: bool)
void | set_physics_layer_collision_layer(layer_index: int, layer: int)
void | set_physics_layer_collision_mask(layer_index: int, mask: int)
void | set_physics_layer_collision_priority(layer_index: int, priority: float)
void | set_physics_layer_physics_material(layer_index: int, physics_material: PhysicsMaterial)
void | set_source_id(source_id: int, new_source_id: int)
void | set_source_level_tile_proxy(source_from: int, source_to: int)
void | set_terrain_color(terrain_set: int, terrain_index: int, color: Color)
void | set_terrain_name(terrain_set: int, terrain_index: int, name: String)
void | set_terrain_set_mode(terrain_set: int, mode: TerrainMode)

---

## Enumerations

enum TileShape
TileShape TILE_SHAPE_SQUARE = 0

Rectangular tile shape.

TileShape TILE_SHAPE_ISOMETRIC = 1

Diamond tile shape (for isometric look).

Note: Isometric TileSet works best if all sibling TileMapLayers and their parent inheriting from Node2D have Y-sort enabled.

TileShape TILE_SHAPE_HALF_OFFSET_SQUARE = 2

Rectangular tile shape with one row/column out of two offset by half a tile.

TileShape TILE_SHAPE_HEXAGON = 3

Hexagonal tile shape.

---

enum TileLayout
TileLayout TILE_LAYOUT_STACKED = 0

Tile coordinates layout where both axis stay consistent with their respective local horizontal and vertical axis.

TileLayout TILE_LAYOUT_STACKED_OFFSET = 1

Same as TILE_LAYOUT_STACKED, but the first half-offset is negative instead of positive.

TileLayout TILE_LAYOUT_STAIRS_RIGHT = 2

Tile coordinates layout where the horizontal axis stay horizontal, and the vertical one goes down-right.

TileLayout TILE_LAYOUT_STAIRS_DOWN = 3

Tile coordinates layout where the vertical axis stay vertical, and the horizontal one goes down-right.

TileLayout TILE_LAYOUT_DIAMOND_RIGHT = 4

Tile coordinates layout where the horizontal axis goes up-right, and the vertical one goes down-right.

TileLayout TILE_LAYOUT_DIAMOND_DOWN = 5

Tile coordinates layout where the horizontal axis goes down-right, and the vertical one goes down-left.

---

enum TileOffsetAxis
TileOffsetAxis TILE_OFFSET_AXIS_HORIZONTAL = 0

Horizontal half-offset.

TileOffsetAxis TILE_OFFSET_AXIS_VERTICAL = 1

Vertical half-offset.

---

enum CellNeighbor
CellNeighbor CELL_NEIGHBOR_RIGHT_SIDE = 0

Neighbor on the right side.

CellNeighbor CELL_NEIGHBOR_RIGHT_CORNER = 1

Neighbor in the right corner.

CellNeighbor CELL_NEIGHBOR_BOTTOM_RIGHT_SIDE = 2

Neighbor on the bottom right side.

CellNeighbor CELL_NEIGHBOR_BOTTOM_RIGHT_CORNER = 3

Neighbor in the bottom right corner.

CellNeighbor CELL_NEIGHBOR_BOTTOM_SIDE = 4

Neighbor on the bottom side.

CellNeighbor CELL_NEIGHBOR_BOTTOM_CORNER = 5

Neighbor in the bottom corner.

CellNeighbor CELL_NEIGHBOR_BOTTOM_LEFT_SIDE = 6

Neighbor on the bottom left side.

CellNeighbor CELL_NEIGHBOR_BOTTOM_LEFT_CORNER = 7

Neighbor in the bottom left corner.

CellNeighbor CELL_NEIGHBOR_LEFT_SIDE = 8

Neighbor on the left side.

CellNeighbor CELL_NEIGHBOR_LEFT_CORNER = 9

Neighbor in the left corner.

CellNeighbor CELL_NEIGHBOR_TOP_LEFT_SIDE = 10

Neighbor on the top left side.

CellNeighbor CELL_NEIGHBOR_TOP_LEFT_CORNER = 11

Neighbor in the top left corner.

CellNeighbor CELL_NEIGHBOR_TOP_SIDE = 12

Neighbor on the top side.

CellNeighbor CELL_NEIGHBOR_TOP_CORNER = 13

Neighbor in the top corner.

CellNeighbor CELL_NEIGHBOR_TOP_RIGHT_SIDE = 14

Neighbor on the top right side.

CellNeighbor CELL_NEIGHBOR_TOP_RIGHT_CORNER = 15

Neighbor in the top right corner.

---

enum TerrainMode
TerrainMode TERRAIN_MODE_MATCH_CORNERS_AND_SIDES = 0

Requires both corners and side to match with neighboring tiles' terrains.

TerrainMode TERRAIN_MODE_MATCH_CORNERS = 1

Requires corners to match with neighboring tiles' terrains.

TerrainMode TERRAIN_MODE_MATCH_SIDES = 2

Requires sides to match with neighboring tiles' terrains.

---

## Property Descriptions

TileLayout tile_layout = 0 

- void set_tile_layout(value: TileLayout)
- TileLayout get_tile_layout()

For all half-offset shapes (Isometric, Hexagonal and Half-Offset square), changes the way tiles are indexed in the TileMapLayer grid.

---

TileOffsetAxis tile_offset_axis = 0 

- void set_tile_offset_axis(value: TileOffsetAxis)
- TileOffsetAxis get_tile_offset_axis()

For all half-offset shapes (Isometric, Hexagonal and Half-Offset square), determines the offset axis.

---

TileShape tile_shape = 0 

- void set_tile_shape(value: TileShape)
- TileShape get_tile_shape()

The tile shape.

---

Vector2i tile_size = Vector2i(16, 16) 

- void set_tile_size(value: Vector2i)
- Vector2i get_tile_size()

The tile size, in pixels. For all tile shapes, this size corresponds to the encompassing rectangle of the tile shape. This is thus the minimal cell size required in an atlas.

---

bool uv_clipping = false 

- void set_uv_clipping(value: bool)
- bool is_uv_clipping()

Enables/Disable uv clipping when rendering the tiles.

---

## Method Descriptions

void add_custom_data_layer(to_position: int = -1) 

Adds a custom data layer to the TileSet at the given position to_position in the array. If to_position is -1, adds it at the end of the array.

Custom data layers allow assigning custom properties to atlas tiles.

---

void add_navigation_layer(to_position: int = -1) 

Adds a navigation layer to the TileSet at the given position to_position in the array. If to_position is -1, adds it at the end of the array.

Navigation layers allow assigning a navigable area to atlas tiles.

---

void add_occlusion_layer(to_position: int = -1) 

Adds an occlusion layer to the TileSet at the given position to_position in the array. If to_position is -1, adds it at the end of the array.

Occlusion layers allow assigning occlusion polygons to atlas tiles.

---

int add_pattern(pattern: TileMapPattern, index: int = -1) 

Adds a TileMapPattern to be stored in the TileSet resource. If provided, insert it at the given index.

---

void add_physics_layer(to_position: int = -1) 

Adds a physics layer to the TileSet at the given position to_position in the array. If to_position is -1, adds it at the end of the array.

Physics layers allow assigning collision polygons to atlas tiles.

---

int add_source(source: TileSetSource, atlas_source_id_override: int = -1) 

Adds a TileSetSource to the TileSet. If atlas_source_id_override is not -1, also set its source ID. Otherwise, a unique identifier is automatically generated.

The function returns the added source ID or -1 if the source could not be added.

Warning: A source cannot belong to two TileSets at the same time. If the added source was attached to another TileSet, it will be removed from that one.

---

void add_terrain(terrain_set: int, to_position: int = -1) 

Adds a new terrain to the given terrain set terrain_set at the given position to_position in the array. If to_position is -1, adds it at the end of the array.

---

void add_terrain_set(to_position: int = -1) 

Adds a new terrain set at the given position to_position in the array. If to_position is -1, adds it at the end of the array.

---

void cleanup_invalid_tile_proxies() 

Clears tile proxies pointing to invalid tiles.

---

void clear_terrains(terrain_set: int) 

Clears all terrain properties for the given terrain set.

---

void clear_tile_proxies() 

Clears all tile proxies.

---

Array get_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int) 

Returns the alternative-level proxy for the given identifiers. The returned array contains the three proxie's target identifiers (source ID, atlas coords ID and alternative tile ID).

If the TileSet has no proxy for the given identifiers, returns an empty Array.

---

Array get_coords_level_tile_proxy(source_from: int, coords_from: Vector2i) 

Returns the coordinate-level proxy for the given identifiers. The returned array contains the two target identifiers of the proxy (source ID and atlas coordinates ID).

If the TileSet has no proxy for the given identifiers, returns an empty Array.

---

int get_custom_data_layer_by_name(layer_name: String) const 

Returns the index of the custom data layer identified by the given name.

---

String get_custom_data_layer_name(layer_index: int) const 

Returns the name of the custom data layer identified by the given index.

---

Variant.Type get_custom_data_layer_type(layer_index: int) const 

Returns the type of the custom data layer identified by the given index.

---

int get_custom_data_layers_count() const 

Returns the custom data layers count.

---

bool get_navigation_layer_layer_value(layer_index: int, layer_number: int) const 

Returns whether or not the specified navigation layer of the TileSet navigation data layer identified by the given layer_index is enabled, given a navigation_layers layer_number between 1 and 32.

---

int get_navigation_layer_layers(layer_index: int) const 

Returns the navigation layers (as in the Navigation server) of the given TileSet navigation layer.

---

int get_navigation_layers_count() const 

Returns the navigation layers count.

---

int get_next_source_id() const 

Returns a new unused source ID. This generated ID is the same that a call to add_source() would return.

---

int get_occlusion_layer_light_mask(layer_index: int) const 

Returns the light mask of the occlusion layer.

---

bool get_occlusion_layer_sdf_collision(layer_index: int) const 

Returns if the occluders from this layer use sdf_collision.

---

int get_occlusion_layers_count() const 

Returns the occlusion layers count.

---

TileMapPattern get_pattern(index: int = -1) 

Returns the TileMapPattern at the given index.

---

int get_patterns_count() 

Returns the number of TileMapPattern this tile set handles.

---

int get_physics_layer_collision_layer(layer_index: int) const 

Returns the collision layer (as in the physics server) bodies on the given TileSet's physics layer are in.

---

int get_physics_layer_collision_mask(layer_index: int) const 

Returns the collision mask of bodies on the given TileSet's physics layer.

---

float get_physics_layer_collision_priority(layer_index: int) const 

Returns the collision priority of bodies on the given TileSet's physics layer.

---

PhysicsMaterial get_physics_layer_physics_material(layer_index: int) const 

Returns the physics material of bodies on the given TileSet's physics layer.

---

int get_physics_layers_count() const 

Returns the physics layers count.

---

TileSetSource get_source(source_id: int) const 

Returns the TileSetSource with ID source_id.

---

int get_source_count() const 

Returns the number of TileSetSource in this TileSet.

---

int get_source_id(index: int) const 

Returns the source ID for source with index index.

---

int get_source_level_tile_proxy(source_from: int) 

Returns the source-level proxy for the given source identifier.

If the TileSet has no proxy for the given identifier, returns -1.

---

Color get_terrain_color(terrain_set: int, terrain_index: int) const 

Returns a terrain's color.

---

String get_terrain_name(terrain_set: int, terrain_index: int) const 

Returns a terrain's name.

---

TerrainMode get_terrain_set_mode(terrain_set: int) const 

Returns a terrain set mode.

---

int get_terrain_sets_count() const 

Returns the terrain sets count.

---

int get_terrains_count(terrain_set: int) const 

Returns the number of terrains in the given terrain set.

---

bool has_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int) 

Returns if there is an alternative-level proxy for the given identifiers.

---

bool has_coords_level_tile_proxy(source_from: int, coords_from: Vector2i) 

Returns if there is a coodinates-level proxy for the given identifiers.

---

bool has_custom_data_layer_by_name(layer_name: String) const 

Returns if there is a custom data layer named layer_name.

---

bool has_source(source_id: int) const 

Returns if this TileSet has a source for the given source ID.

---

bool has_source_level_tile_proxy(source_from: int) 

Returns if there is a source-level proxy for the given source ID.

---

Array map_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int) const 

According to the configured proxies, maps the provided identifiers to a new set of identifiers. The source ID, atlas coordinates ID and alternative tile ID are returned as a 3 elements Array.

This function first look for matching alternative-level proxies, then coordinates-level proxies, then source-level proxies.

If no proxy corresponding to provided identifiers are found, returns the same values the ones used as arguments.

---

void move_custom_data_layer(layer_index: int, to_position: int) 

Moves the custom data layer at index layer_index to the given position to_position in the array. Also updates the atlas tiles accordingly.

---

void move_navigation_layer(layer_index: int, to_position: int) 

Moves the navigation layer at index layer_index to the given position to_position in the array. Also updates the atlas tiles accordingly.

---

void move_occlusion_layer(layer_index: int, to_position: int) 

Moves the occlusion layer at index layer_index to the given position to_position in the array. Also updates the atlas tiles accordingly.

---

void move_physics_layer(layer_index: int, to_position: int) 

Moves the physics layer at index layer_index to the given position to_position in the array. Also updates the atlas tiles accordingly.

---

void move_terrain(terrain_set: int, terrain_index: int, to_position: int) 

Moves the terrain at index terrain_index for terrain set terrain_set to the given position to_position in the array. Also updates the atlas tiles accordingly.

---

void move_terrain_set(terrain_set: int, to_position: int) 

Moves the terrain set at index terrain_set to the given position to_position in the array. Also updates the atlas tiles accordingly.

---

void remove_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int) 

Removes an alternative-level proxy for the given identifiers.

---

void remove_coords_level_tile_proxy(source_from: int, coords_from: Vector2i) 

Removes a coordinates-level proxy for the given identifiers.

---

void remove_custom_data_layer(layer_index: int) 

Removes the custom data layer at index layer_index. Also updates the atlas tiles accordingly.

---

void remove_navigation_layer(layer_index: int) 

Removes the navigation layer at index layer_index. Also updates the atlas tiles accordingly.

---

void remove_occlusion_layer(layer_index: int) 

Removes the occlusion layer at index layer_index. Also updates the atlas tiles accordingly.

---

void remove_pattern(index: int) 

Remove the TileMapPattern at the given index.

---

void remove_physics_layer(layer_index: int) 

Removes the physics layer at index layer_index. Also updates the atlas tiles accordingly.

---

void remove_source(source_id: int) 

Removes the source with the given source ID.

---

void remove_source_level_tile_proxy(source_from: int) 

Removes a source-level tile proxy.

---

void remove_terrain(terrain_set: int, terrain_index: int) 

Removes the terrain at index terrain_index in the given terrain set terrain_set. Also updates the atlas tiles accordingly.

---

void remove_terrain_set(terrain_set: int) 

Removes the terrain set at index terrain_set. Also updates the atlas tiles accordingly.

---

void set_alternative_level_tile_proxy(source_from: int, coords_from: Vector2i, alternative_from: int, source_to: int, coords_to: Vector2i, alternative_to: int) 

Create an alternative-level proxy for the given identifiers. A proxy will map set of tile identifiers to another set of identifiers.

Proxied tiles can be automatically replaced in TileMapLayer nodes using the editor.

---

void set_coords_level_tile_proxy(source_from: int, coords_from: Vector2i, source_to: int, coords_to: Vector2i) 

Creates a coordinates-level proxy for the given identifiers. A proxy will map set of tile identifiers to another set of identifiers. The alternative tile ID is kept the same when using coordinates-level proxies.

Proxied tiles can be automatically replaced in TileMapLayer nodes using the editor.

---

void set_custom_data_layer_name(layer_index: int, layer_name: String) 

Sets the name of the custom data layer identified by the given index. Names are identifiers of the layer therefore if the name is already taken it will fail and raise an error.

---

void set_custom_data_layer_type(layer_index: int, layer_type: Variant.Type) 

Sets the type of the custom data layer identified by the given index.

---

void set_navigation_layer_layer_value(layer_index: int, layer_number: int, value: bool) 

Based on value, enables or disables the specified navigation layer of the TileSet navigation data layer identified by the given layer_index, given a navigation_layers layer_number between 1 and 32.

---

void set_navigation_layer_layers(layer_index: int, layers: int) 

Sets the navigation layers (as in the navigation server) for navigation regions in the given TileSet navigation layer.

---

void set_occlusion_layer_light_mask(layer_index: int, light_mask: int) 

Sets the occlusion layer (as in the rendering server) for occluders in the given TileSet occlusion layer.

---

void set_occlusion_layer_sdf_collision(layer_index: int, sdf_collision: bool) 

Enables or disables SDF collision for occluders in the given TileSet occlusion layer.

---

void set_physics_layer_collision_layer(layer_index: int, layer: int) 

Sets the collision layer (as in the physics server) for bodies in the given TileSet physics layer.

---

void set_physics_layer_collision_mask(layer_index: int, mask: int) 

Sets the collision mask for bodies in the given TileSet physics layer.

---

void set_physics_layer_collision_priority(layer_index: int, priority: float) 

Sets the collision priority for bodies in the given TileSet physics layer.

---

void set_physics_layer_physics_material(layer_index: int, physics_material: PhysicsMaterial) 

Sets the physics material for bodies in the given TileSet physics layer.

---

void set_source_id(source_id: int, new_source_id: int) 

Changes a source's ID.

---

void set_source_level_tile_proxy(source_from: int, source_to: int) 

Creates a source-level proxy for the given source ID. A proxy will map set of tile identifiers to another set of identifiers. Both the atlas coordinates ID and the alternative tile ID are kept the same when using source-level proxies.

Proxied tiles can be automatically replaced in TileMapLayer nodes using the editor.

---

void set_terrain_color(terrain_set: int, terrain_index: int, color: Color) 

Sets a terrain's color. This color is used for identifying the different terrains in the TileSet editor.

---

void set_terrain_name(terrain_set: int, terrain_index: int, name: String) 

Sets a terrain's name.

---

void set_terrain_set_mode(terrain_set: int, mode: TerrainMode) 

Sets a terrain mode. Each mode determines which bits of a tile shape is used to match the neighboring tiles' terrains.
# TileSetAtlasSource

Inherits: TileSetSource < Resource < RefCounted < Object

Exposes a 2D atlas texture as a set of tiles for a TileSet resource.

## Description

An atlas is a grid of tiles laid out on a texture. Each tile in the grid must be exposed using create_tile(). Those tiles are then indexed using their coordinates in the grid.

Each tile can also have a size in the grid coordinates, making it more or less cells in the atlas.

Alternatives version of a tile can be created using create_alternative_tile(), which are then indexed using an alternative ID. The main tile (the one in the grid), is accessed with an alternative ID equal to 0.

Each tile alternate has a set of properties that is defined by the source's TileSet layers. Those properties are stored in a TileData object that can be accessed and modified using get_tile_data().

As TileData properties are stored directly in the TileSetAtlasSource resource, their properties might also be set using TileSetAtlasSource.set("://").

## Properties

Vector2i | margins | Vector2i(0, 0)
Vector2i | separation | Vector2i(0, 0)
Texture2D | texture |
Vector2i | texture_region_size | Vector2i(16, 16)
bool | use_texture_padding | true

## Methods

void | clear_tiles_outside_texture()
int | create_alternative_tile(atlas_coords: Vector2i, alternative_id_override: int = -1)
void | create_tile(atlas_coords: Vector2i, size: Vector2i = Vector2i(1, 1))
Vector2i | get_atlas_grid_size() const
int | get_next_alternative_tile_id(atlas_coords: Vector2i) const
Texture2D | get_runtime_texture() const
Rect2i | get_runtime_tile_texture_region(atlas_coords: Vector2i, frame: int) const
int | get_tile_animation_columns(atlas_coords: Vector2i) const
float | get_tile_animation_frame_duration(atlas_coords: Vector2i, frame_index: int) const
int | get_tile_animation_frames_count(atlas_coords: Vector2i) const
TileAnimationMode | get_tile_animation_mode(atlas_coords: Vector2i) const
Vector2i | get_tile_animation_separation(atlas_coords: Vector2i) const
float | get_tile_animation_speed(atlas_coords: Vector2i) const
float | get_tile_animation_total_duration(atlas_coords: Vector2i) const
Vector2i | get_tile_at_coords(atlas_coords: Vector2i) const
TileData | get_tile_data(atlas_coords: Vector2i, alternative_tile: int) const
Vector2i | get_tile_size_in_atlas(atlas_coords: Vector2i) const
Rect2i | get_tile_texture_region(atlas_coords: Vector2i, frame: int = 0) const
PackedVector2Array | get_tiles_to_be_removed_on_change(texture: Texture2D, margins: Vector2i, separation: Vector2i, texture_region_size: Vector2i)
bool | has_room_for_tile(atlas_coords: Vector2i, size: Vector2i, animation_columns: int, animation_separation: Vector2i, frames_count: int, ignored_tile: Vector2i = Vector2i(-1, -1)) const
bool | has_tiles_outside_texture() const
void | move_tile_in_atlas(atlas_coords: Vector2i, new_atlas_coords: Vector2i = Vector2i(-1, -1), new_size: Vector2i = Vector2i(-1, -1))
void | remove_alternative_tile(atlas_coords: Vector2i, alternative_tile: int)
void | remove_tile(atlas_coords: Vector2i)
void | set_alternative_tile_id(atlas_coords: Vector2i, alternative_tile: int, new_id: int)
void | set_tile_animation_columns(atlas_coords: Vector2i, frame_columns: int)
void | set_tile_animation_frame_duration(atlas_coords: Vector2i, frame_index: int, duration: float)
void | set_tile_animation_frames_count(atlas_coords: Vector2i, frames_count: int)
void | set_tile_animation_mode(atlas_coords: Vector2i, mode: TileAnimationMode)
void | set_tile_animation_separation(atlas_coords: Vector2i, separation: Vector2i)
void | set_tile_animation_speed(atlas_coords: Vector2i, speed: float)

---

## Enumerations

enum TileAnimationMode
TileAnimationMode TILE_ANIMATION_MODE_DEFAULT = 0

Tile animations start at same time, looking identical.

TileAnimationMode TILE_ANIMATION_MODE_RANDOM_START_TIMES = 1

Tile animations start at random times, looking varied.

TileAnimationMode TILE_ANIMATION_MODE_MAX = 2

Represents the size of the TileAnimationMode enum.

---

## Constants

TRANSFORM_FLIP_H = 4096 

Represents cell's horizontal flip flag. Should be used directly with TileMapLayer to flip placed tiles by altering their alternative IDs.

```gdscript
var alternate_id = $TileMapLayer.get_cell_alternative_tile(Vector2i(2, 2))
if not alternate_id & TileSetAtlasSource.TRANSFORM_FLIP_H:
    # If tile is not already flipped, flip it.
    $TileMapLayer.set_cell(Vector2i(2, 2), source_id, atlas_coords, alternate_id | TileSetAtlasSource.TRANSFORM_FLIP_H)
```

Note: These transformations can be combined to do the equivalent of 0, 90, 180, and 270 degree rotations, as shown below:

```gdscript
enum TileTransform {
    ROTATE_0 = 0,
    ROTATE_90 = TileSetAtlasSource.TRANSFORM_TRANSPOSE | TileSetAtlasSource.TRANSFORM_FLIP_H,
    ROTATE_180 = TileSetAtlasSource.TRANSFORM_FLIP_H | TileSetAtlasSource.TRANSFORM_FLIP_V,
    ROTATE_270 = TileSetAtlasSource.TRANSFORM_TRANSPOSE | TileSetAtlasSource.TRANSFORM_FLIP_V,
}
```

TRANSFORM_FLIP_V = 8192 

Represents cell's vertical flip flag. See TRANSFORM_FLIP_H for usage.

TRANSFORM_TRANSPOSE = 16384 

Represents cell's transposed flag. See TRANSFORM_FLIP_H for usage.

---

## Property Descriptions

Vector2i margins = Vector2i(0, 0) 

- void set_margins(value: Vector2i)
- Vector2i get_margins()

Margins, in pixels, to offset the origin of the grid in the texture.

---

Vector2i separation = Vector2i(0, 0) 

- void set_separation(value: Vector2i)
- Vector2i get_separation()

Separation, in pixels, between each tile texture region of the grid.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The atlas texture.

---

Vector2i texture_region_size = Vector2i(16, 16) 

- void set_texture_region_size(value: Vector2i)
- Vector2i get_texture_region_size()

The base tile size in the texture (in pixel). This size must be bigger than or equal to the TileSet's tile_size value.

---

bool use_texture_padding = true 

- void set_use_texture_padding(value: bool)
- bool get_use_texture_padding()

If true, generates an internal texture with an additional one pixel padding around each tile. Texture padding avoids a common artifact where lines appear between tiles.

Disabling this setting might lead a small performance improvement, as generating the internal texture requires both memory and processing time when the TileSetAtlasSource resource is modified.

---

## Method Descriptions

void clear_tiles_outside_texture() 

Removes all tiles that don't fit the available texture area. This method iterates over all the source's tiles, so it's advised to use has_tiles_outside_texture() beforehand.

---

int create_alternative_tile(atlas_coords: Vector2i, alternative_id_override: int = -1) 

Creates an alternative tile for the tile at coordinates atlas_coords. If alternative_id_override is -1, give it an automatically generated unique ID, or assigns it the given ID otherwise.

Returns the new alternative identifier, or -1 if the alternative could not be created with a provided alternative_id_override.

---

void create_tile(atlas_coords: Vector2i, size: Vector2i = Vector2i(1, 1)) 

Creates a new tile at coordinates atlas_coords with the given size.

---

Vector2i get_atlas_grid_size() const 

Returns the atlas grid size, which depends on how many tiles can fit in the texture. It thus depends on the texture's size, the atlas margins, and the tiles' texture_region_size.

---

int get_next_alternative_tile_id(atlas_coords: Vector2i) const 

Returns the alternative ID a following call to create_alternative_tile() would return.

---

Texture2D get_runtime_texture() const 

If use_texture_padding is false, returns texture. Otherwise, returns an internal ImageTexture created that includes the padding.

---

Rect2i get_runtime_tile_texture_region(atlas_coords: Vector2i, frame: int) const 

Returns the region of the tile at coordinates atlas_coords for the given frame inside the texture returned by get_runtime_texture().

Note: If use_texture_padding is false, returns the same as get_tile_texture_region().

---

int get_tile_animation_columns(atlas_coords: Vector2i) const 

Returns how many columns the tile at atlas_coords has in its animation layout.

---

float get_tile_animation_frame_duration(atlas_coords: Vector2i, frame_index: int) const 

Returns the animation frame duration of frame frame_index for the tile at coordinates atlas_coords.

---

int get_tile_animation_frames_count(atlas_coords: Vector2i) const 

Returns how many animation frames has the tile at coordinates atlas_coords.

---

TileAnimationMode get_tile_animation_mode(atlas_coords: Vector2i) const 

Returns the tile animation mode of the tile at atlas_coords. See also set_tile_animation_mode().

---

Vector2i get_tile_animation_separation(atlas_coords: Vector2i) const 

Returns the separation (as in the atlas grid) between each frame of an animated tile at coordinates atlas_coords.

---

float get_tile_animation_speed(atlas_coords: Vector2i) const 

Returns the animation speed of the tile at coordinates atlas_coords.

---

float get_tile_animation_total_duration(atlas_coords: Vector2i) const 

Returns the sum of the sum of the frame durations of the tile at coordinates atlas_coords. This value needs to be divided by the animation speed to get the actual animation loop duration.

---

Vector2i get_tile_at_coords(atlas_coords: Vector2i) const 

If there is a tile covering the atlas_coords coordinates, returns the top-left coordinates of the tile (thus its coordinate ID). Returns Vector2i(-1, -1) otherwise.

---

TileData get_tile_data(atlas_coords: Vector2i, alternative_tile: int) const 

Returns the TileData object for the given atlas coordinates and alternative ID.

---

Vector2i get_tile_size_in_atlas(atlas_coords: Vector2i) const 

Returns the size of the tile (in the grid coordinates system) at coordinates atlas_coords.

---

Rect2i get_tile_texture_region(atlas_coords: Vector2i, frame: int = 0) const 

Returns a tile's texture region in the atlas texture. For animated tiles, a frame argument might be provided for the different frames of the animation.

---

PackedVector2Array get_tiles_to_be_removed_on_change(texture: Texture2D, margins: Vector2i, separation: Vector2i, texture_region_size: Vector2i) 

Returns an array of tiles coordinates ID that will be automatically removed when modifying one or several of those properties: texture, margins, separation or texture_region_size. This can be used to undo changes that would have caused tiles data loss.

---

bool has_room_for_tile(atlas_coords: Vector2i, size: Vector2i, animation_columns: int, animation_separation: Vector2i, frames_count: int, ignored_tile: Vector2i = Vector2i(-1, -1)) const 

Returns whether there is enough room in an atlas to create/modify a tile with the given properties. If ignored_tile is provided, act as is the given tile was not present in the atlas. This may be used when you want to modify a tile's properties.

---

bool has_tiles_outside_texture() const 

Checks if the source has any tiles that don't fit the texture area (either partially or completely).

---

void move_tile_in_atlas(atlas_coords: Vector2i, new_atlas_coords: Vector2i = Vector2i(-1, -1), new_size: Vector2i = Vector2i(-1, -1)) 

Move the tile and its alternatives at the atlas_coords coordinates to the new_atlas_coords coordinates with the new_size size. This functions will fail if a tile is already present in the given area.

If new_atlas_coords is Vector2i(-1, -1), keeps the tile's coordinates. If new_size is Vector2i(-1, -1), keeps the tile's size.

To avoid an error, first check if a move is possible using has_room_for_tile().

---

void remove_alternative_tile(atlas_coords: Vector2i, alternative_tile: int) 

Remove a tile's alternative with alternative ID alternative_tile.

Calling this function with alternative_tile equals to 0 will fail, as the base tile alternative cannot be removed.

---

void remove_tile(atlas_coords: Vector2i) 

Remove a tile and its alternative at coordinates atlas_coords.

---

void set_alternative_tile_id(atlas_coords: Vector2i, alternative_tile: int, new_id: int) 

Change a tile's alternative ID from alternative_tile to new_id.

Calling this function with new_id of 0 will fail, as the base tile alternative cannot be moved.

---

void set_tile_animation_columns(atlas_coords: Vector2i, frame_columns: int) 

Sets the number of columns in the animation layout of the tile at coordinates atlas_coords. If set to 0, then the different frames of the animation are laid out as a single horizontal line in the atlas.

---

void set_tile_animation_frame_duration(atlas_coords: Vector2i, frame_index: int, duration: float) 

Sets the animation frame duration of frame frame_index for the tile at coordinates atlas_coords.

---

void set_tile_animation_frames_count(atlas_coords: Vector2i, frames_count: int) 

Sets how many animation frames the tile at coordinates atlas_coords has.

---

void set_tile_animation_mode(atlas_coords: Vector2i, mode: TileAnimationMode) 

Sets the tile animation mode of the tile at atlas_coords to mode. See also get_tile_animation_mode().

---

void set_tile_animation_separation(atlas_coords: Vector2i, separation: Vector2i) 

Sets the margin (in grid tiles) between each tile in the animation layout of the tile at coordinates atlas_coords has.

---

void set_tile_animation_speed(atlas_coords: Vector2i, speed: float) 

Sets the animation speed of the tile at coordinates atlas_coords has.
# TileSetScenesCollectionSource

Inherits: TileSetSource < Resource < RefCounted < Object

Exposes a set of scenes as tiles for a TileSet resource.

## Description

When placed on a TileMapLayer, tiles from TileSetScenesCollectionSource will automatically instantiate an associated scene at the cell's position in the TileMapLayer.

Scenes are instantiated as children of the TileMapLayer after it enters the tree, at the end of the frame (their creation is deferred). If you add/remove a scene tile in the TileMapLayer that is already inside the tree, the TileMapLayer will automatically instantiate/free the scene accordingly.

Note: Scene tiles all occupy one tile slot and instead use alternate tile ID to identify scene index. TileSetSource.get_tiles_count() will always return 1. Use get_scene_tiles_count() to get a number of scenes in a TileSetScenesCollectionSource.

Use this code if you want to find the scene path at a given tile in TileMapLayer:

```
var source_id = tile_map_layer.get_cell_source_id(Vector2i(x, y))
if source_id > -1:
    var scene_source = tile_map_layer.tile_set.get_source(source_id)
    if scene_source is TileSetScenesCollectionSource:
        var alt_id = tile_map_layer.get_cell_alternative_tile(Vector2i(x, y))
        # The assigned PackedScene.
        var scene = scene_source.get_scene_tile_scene(alt_id)
```

```
int sourceId = tileMapLayer.GetCellSourceId(new Vector2I(x, y));
if (sourceId > -1)
{
    TileSetSource source = tileMapLayer.TileSet.GetSource(sourceId);
    if (source is TileSetScenesCollectionSource sceneSource)
    {
        int altId = tileMapLayer.GetCellAlternativeTile(new Vector2I(x, y));
        // The assigned PackedScene.
        PackedScene scene = sceneSource.GetSceneTileScene(altId);
    }
}
```

## Methods

int | create_scene_tile(packed_scene: PackedScene, id_override: int = -1)
int | get_next_scene_tile_id() const
bool | get_scene_tile_display_placeholder(id: int) const
int | get_scene_tile_id(index: int)
PackedScene | get_scene_tile_scene(id: int) const
int | get_scene_tiles_count()
bool | has_scene_tile_id(id: int)
void | remove_scene_tile(id: int)
void | set_scene_tile_display_placeholder(id: int, display_placeholder: bool)
void | set_scene_tile_id(id: int, new_id: int)
void | set_scene_tile_scene(id: int, packed_scene: PackedScene)

---

## Method Descriptions

int create_scene_tile(packed_scene: PackedScene, id_override: int = -1) 

Creates a scene-based tile out of the given scene.

Returns a newly generated unique ID.

---

int get_next_scene_tile_id() const 

Returns the scene ID a following call to create_scene_tile() would return.

---

bool get_scene_tile_display_placeholder(id: int) const 

Returns whether the scene tile with id displays a placeholder in the editor.

---

int get_scene_tile_id(index: int) 

Returns the scene tile ID of the scene tile at index.

---

PackedScene get_scene_tile_scene(id: int) const 

Returns the PackedScene resource of scene tile with id.

---

int get_scene_tiles_count() 

Returns the number or scene tiles this TileSet source has.

---

bool has_scene_tile_id(id: int) 

Returns whether this TileSet source has a scene tile with id.

---

void remove_scene_tile(id: int) 

Remove the scene tile with id.

---

void set_scene_tile_display_placeholder(id: int, display_placeholder: bool) 

Sets whether or not the scene tile with id should display a placeholder in the editor. This might be useful for scenes that are not visible.

---

void set_scene_tile_id(id: int, new_id: int) 

Changes a scene tile's ID from id to new_id. This will fail if there is already a tile with an ID equal to new_id.

---

void set_scene_tile_scene(id: int, packed_scene: PackedScene) 

Assigns a PackedScene resource to the scene tile with id. This will fail if the scene does not extend CanvasItem, as positioning properties are needed to place the scene on the TileMapLayer.
# TileSetSource

Inherits: Resource < RefCounted < Object

Inherited By: TileSetAtlasSource, TileSetScenesCollectionSource

Exposes a set of tiles for a TileSet resource.

## Description

Exposes a set of tiles for a TileSet resource.

Tiles in a source are indexed with two IDs, coordinates ID (of type Vector2i) and an alternative ID (of type int), named according to their use in the TileSetAtlasSource class.

Depending on the TileSet source type, those IDs might have restrictions on their values, this is why the base TileSetSource class only exposes getters for them.

You can iterate over all tiles exposed by a TileSetSource by first iterating over coordinates IDs using get_tiles_count() and get_tile_id(), then over alternative IDs using get_alternative_tiles_count() and get_alternative_tile_id().

Warning: TileSetSource can only be added to one TileSet at the same time. Calling TileSet.add_source() on a second TileSet will remove the source from the first one.

## Methods

int | get_alternative_tile_id(atlas_coords: Vector2i, index: int) const
int | get_alternative_tiles_count(atlas_coords: Vector2i) const
Vector2i | get_tile_id(index: int) const
int | get_tiles_count() const
bool | has_alternative_tile(atlas_coords: Vector2i, alternative_tile: int) const
bool | has_tile(atlas_coords: Vector2i) const

---

## Method Descriptions

int get_alternative_tile_id(atlas_coords: Vector2i, index: int) const 

Returns the alternative ID for the tile with coordinates ID atlas_coords at index index.

---

int get_alternative_tiles_count(atlas_coords: Vector2i) const 

Returns the number of alternatives tiles for the coordinates ID atlas_coords.

For TileSetAtlasSource, this always return at least 1, as the base tile with ID 0 is always part of the alternatives list.

Returns -1 if there is not tile at the given coords.

---

Vector2i get_tile_id(index: int) const 

Returns the tile coordinates ID of the tile with index index.

---

int get_tiles_count() const 

Returns how many tiles this atlas source defines (not including alternative tiles).

---

bool has_alternative_tile(atlas_coords: Vector2i, alternative_tile: int) const 

Returns if the base tile at coordinates atlas_coords has an alternative with ID alternative_tile.

---

bool has_tile(atlas_coords: Vector2i) const 

Returns if this atlas has a tile with coordinates ID atlas_coords.
# TorusMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Class representing a torus PrimitiveMesh.

## Description

Class representing a torus PrimitiveMesh.

## Properties

float | inner_radius | 0.5
float | outer_radius | 1.0
int | ring_segments | 32
int | rings | 64

---

## Property Descriptions

float inner_radius = 0.5 

- void set_inner_radius(value: float)
- float get_inner_radius()

The inner radius of the torus.

---

float outer_radius = 1.0 

- void set_outer_radius(value: float)
- float get_outer_radius()

The outer radius of the torus.

---

int ring_segments = 32 

- void set_ring_segments(value: int)
- int get_ring_segments()

The number of edges each ring of the torus is constructed of.

---

int rings = 64 

- void set_rings(value: int)
- int get_rings()

The number of slices the torus is constructed of.
# Translation

Inherits: Resource < RefCounted < Object

Inherited By: OptimizedTranslation

A language translation that maps a collection of strings to their individual translations.

## Description

Translation maps a collection of strings to their individual translations, and also provides convenience methods for pluralization.

A Translation consists of messages. A message is identified by its context and untranslated string. Unlike gettext [https://www.gnu.org/software/gettext/], using an empty context string in Godot means not using any context.

## Tutorials

- Internationalizing games
- Localization using gettext
- Locales

## Properties

String | locale | "en"
String | plural_rules_override | ""

## Methods

StringName | _get_message(src_message: StringName, context: StringName) virtual const
StringName | _get_plural_message(src_message: StringName, src_plural_message: StringName, n: int, context: StringName) virtual const
void | add_message(src_message: StringName, xlated_message: StringName, context: StringName = &"")
void | add_plural_message(src_message: StringName, xlated_messages: PackedStringArray, context: StringName = &"")
void | erase_message(src_message: StringName, context: StringName = &"")
StringName | get_message(src_message: StringName, context: StringName = &"") const
int | get_message_count() const
PackedStringArray | get_message_list() const
StringName | get_plural_message(src_message: StringName, src_plural_message: StringName, n: int, context: StringName = &"") const
PackedStringArray | get_translated_message_list() const

---

## Property Descriptions

String locale = "en" 

- void set_locale(value: String)
- String get_locale()

The locale of the translation.

---

String plural_rules_override = "" 

- void set_plural_rules_override(value: String)
- String get_plural_rules_override()

The plural rules string to enforce. See GNU gettext [https://www.gnu.org/software/gettext/manual/html_node/Plural-forms.html] for examples and more info.

If empty or invalid, default plural rules from TranslationServer.get_plural_rules() are used. The English plural rules are used as a fallback.

---

## Method Descriptions

StringName _get_message(src_message: StringName, context: StringName) virtual const 

Virtual method to override get_message().

---

StringName _get_plural_message(src_message: StringName, src_plural_message: StringName, n: int, context: StringName) virtual const 

Virtual method to override get_plural_message().

---

void add_message(src_message: StringName, xlated_message: StringName, context: StringName = &"") 

Adds a message if nonexistent, followed by its translation.

An additional context could be used to specify the translation context or differentiate polysemic words.

---

void add_plural_message(src_message: StringName, xlated_messages: PackedStringArray, context: StringName = &"") 

Adds a message involving plural translation if nonexistent, followed by its translation.

An additional context could be used to specify the translation context or differentiate polysemic words.

---

void erase_message(src_message: StringName, context: StringName = &"") 

Erases a message.

---

StringName get_message(src_message: StringName, context: StringName = &"") const 

Returns a message's translation.

---

int get_message_count() const 

Returns the number of existing messages.

---

PackedStringArray get_message_list() const 

Returns the keys of all messages, that is, the context and untranslated strings of each message.

Note: If a message does not use a context, the corresponding element is the untranslated string. Otherwise, the corresponding element is the context and untranslated string separated by the EOT character (U+0004). This is done for compatibility purposes.

```gdscript
for key in translation.get_message_list():
    var p = key.find("\u0004")
    if p == -1:
        var untranslated = key
        print("Message %s" % untranslated)
    else:
        var context = key.substr(0, p)
        var untranslated = key.substr(p + 1)
        print("Message %s with context %s" % [untranslated, context])
```

---

StringName get_plural_message(src_message: StringName, src_plural_message: StringName, n: int, context: StringName = &"") const 

Returns a message's translation involving plurals.

The number n is the number or quantity of the plural object. It will be used to guide the translation system to fetch the correct plural form for the selected language.

Note: Plurals are only supported in gettext-based translations (PO), not CSV.

---

PackedStringArray get_translated_message_list() const 

Returns all the translated strings.
# TubeTrailMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Represents a straight tube-shaped PrimitiveMesh with variable width.

## Description

TubeTrailMesh represents a straight tube-shaped mesh with variable width. The tube is composed of a number of cylindrical sections, each with the same section_length and number of section_rings. A curve is sampled along the total length of the tube, meaning that the curve determines the radius of the tube along its length.

This primitive mesh is usually used for particle trails.

## Tutorials

- 3D Particle trails
- Particle systems (3D)

## Properties

bool | cap_bottom | true
bool | cap_top | true
Curve | curve |
int | radial_steps | 8
float | radius | 0.5
float | section_length | 0.2
int | section_rings | 3
int | sections | 5

---

## Property Descriptions

bool cap_bottom = true 

- void set_cap_bottom(value: bool)
- bool is_cap_bottom()

If true, generates a cap at the bottom of the tube. This can be set to false to speed up generation and rendering when the cap is never seen by the camera.

---

bool cap_top = true 

- void set_cap_top(value: bool)
- bool is_cap_top()

If true, generates a cap at the top of the tube. This can be set to false to speed up generation and rendering when the cap is never seen by the camera.

---

Curve curve 

- void set_curve(value: Curve)
- Curve get_curve()

Determines the radius of the tube along its length. The radius of a particular section ring is obtained by multiplying the baseline radius by the value of this curve at the given distance. For values smaller than 0, the faces will be inverted. Should be a unit Curve.

---

int radial_steps = 8 

- void set_radial_steps(value: int)
- int get_radial_steps()

The number of sides on the tube. For example, a value of 5 means the tube will be pentagonal. Higher values result in a more detailed tube at the cost of performance.

---

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

The baseline radius of the tube. The radius of a particular section ring is obtained by multiplying this radius by the value of the curve at the given distance.

---

float section_length = 0.2 

- void set_section_length(value: float)
- float get_section_length()

The length of a section of the tube.

---

int section_rings = 3 

- void set_section_rings(value: int)
- int get_section_rings()

The number of rings in a section. The curve is sampled on each ring to determine its radius. Higher values result in a more detailed tube at the cost of performance.

---

int sections = 5 

- void set_sections(value: int)
- int get_sections()

The total number of sections on the tube.
# VideoStream

Inherits: Resource < RefCounted < Object

Inherited By: VideoStreamTheora

Base resource for video streams.

## Description

Base resource type for all video streams. Classes that derive from VideoStream can all be used as resource types to play back videos in VideoStreamPlayer.

## Tutorials

- Playing videos
- Runtime file loading and saving

## Properties

String | file | ""

## Methods

VideoStreamPlayback | _instantiate_playback() virtual required

---

## Property Descriptions

String file = "" 

- void set_file(value: String)
- String get_file()

The video file path or URI that this VideoStream resource handles.

For VideoStreamTheora, this filename should be an Ogg Theora video file with the .ogv extension.

---

## Method Descriptions

VideoStreamPlayback _instantiate_playback() virtual required 

Called when the video starts playing, to initialize and return a subclass of VideoStreamPlayback.
# VideoStreamPlayback

Inherits: Resource < RefCounted < Object

Internal class used by VideoStream to manage playback state when played from a VideoStreamPlayer.

## Description

This class is intended to be overridden by video decoder extensions with custom implementations of VideoStream.

## Methods

int | _get_channels() virtual const
float | _get_length() virtual const
int | _get_mix_rate() virtual const
float | _get_playback_position() virtual const
Texture2D | _get_texture() virtual const
bool | _is_paused() virtual const
bool | _is_playing() virtual const
void | _play() virtual
void | _seek(time: float) virtual
void | _set_audio_track(idx: int) virtual
void | _set_paused(paused: bool) virtual
void | _stop() virtual
void | _update(delta: float) virtual required
int | mix_audio(num_frames: int, buffer: PackedFloat32Array = PackedFloat32Array(), offset: int = 0)

---

## Method Descriptions

int _get_channels() virtual const 

Returns the number of audio channels.

---

float _get_length() virtual const 

Returns the video duration in seconds, if known, or 0 if unknown.

---

int _get_mix_rate() virtual const 

Returns the audio sample rate used for mixing.

---

float _get_playback_position() virtual const 

Return the current playback timestamp. Called in response to the VideoStreamPlayer.stream_position getter.

---

Texture2D _get_texture() virtual const 

Allocates a Texture2D in which decoded video frames will be drawn.

---

bool _is_paused() virtual const 

Returns the paused status, as set by _set_paused().

---

bool _is_playing() virtual const 

Returns the playback state, as determined by calls to _play() and _stop().

---

void _play() virtual 

Called in response to VideoStreamPlayer.autoplay or VideoStreamPlayer.play(). Note that manual playback may also invoke _stop() multiple times before this method is called. _is_playing() should return true once playing.

---

void _seek(time: float) virtual 

Seeks to time seconds. Called in response to the VideoStreamPlayer.stream_position setter.

---

void _set_audio_track(idx: int) virtual 

Select the audio track idx. Called when playback starts, and in response to the VideoStreamPlayer.audio_track setter.

---

void _set_paused(paused: bool) virtual 

Set the paused status of video playback. _is_paused() must return paused. Called in response to the VideoStreamPlayer.paused setter.

---

void _stop() virtual 

Stops playback. May be called multiple times before _play(), or in response to VideoStreamPlayer.stop(). _is_playing() should return false once stopped.

---

void _update(delta: float) virtual required 

Ticks video playback for delta seconds. Called every frame as long as both _is_paused() and _is_playing() return true.

---

int mix_audio(num_frames: int, buffer: PackedFloat32Array = PackedFloat32Array(), offset: int = 0) 

Render num_frames audio frames (of _get_channels() floats each) from buffer, starting from index offset in the array. Returns the number of audio frames rendered, or -1 on error.
# VideoStreamTheora

Inherits: VideoStream < Resource < RefCounted < Object

VideoStream resource for Ogg Theora videos.

## Description

VideoStream resource handling the Ogg Theora [https://www.theora.org/] video format with .ogv extension. The Theora codec is decoded on the CPU.

Note: While Ogg Theora videos can also have a .ogg extension, you will have to rename the extension to .ogv to use those videos within Godot.
# ViewportTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Provides the content of a Viewport as a dynamic texture.

## Description

A ViewportTexture provides the content of a Viewport as a dynamic Texture2D. This can be used to combine the rendering of Control, Node2D and Node3D nodes. For example, you can use this texture to display a 3D scene inside a TextureRect, or a 2D overlay in a Sprite3D.

To get a ViewportTexture in code, use the Viewport.get_texture() method on the target viewport.

Note: A ViewportTexture is always local to its scene (see Resource.resource_local_to_scene). If the scene root is not ready, it may return incorrect data (see Node.ready).

Note: Instantiating scenes containing a high-resolution ViewportTexture may cause noticeable stutter.

Note: When using a Viewport with Viewport.use_hdr_2d set to true, the returned texture will be an HDR image that uses linear encoding. This may look darker than normal when displayed directly on screen. To convert to nonlinear sRGB encoding, you can do the following:

```gdscript
img.convert(Image.FORMAT_RGBA8)
img.linear_to_srgb()
```

Note: Some nodes such as Decal, Light3D, and PointLight2D do not support using ViewportTexture directly. To use texture data from a ViewportTexture in these nodes, you need to create an ImageTexture by calling Texture2D.get_image() on the ViewportTexture and passing the result to ImageTexture.create_from_image(). This conversion is a slow operation, so it should not be performed every frame.

## Tutorials

- GUI in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2807]
- 3D in 2D Viewport Demo [https://godotengine.org/asset-library/asset/2804]
- 2D in 3D Viewport Demo [https://godotengine.org/asset-library/asset/2803]
- 3D Resolution Scaling Demo [https://godotengine.org/asset-library/asset/2805]

## Properties

NodePath | viewport_path | NodePath("")

---

## Property Descriptions

NodePath viewport_path = NodePath("") 

- void set_viewport_path_in_scene(value: NodePath)
- NodePath get_viewport_path_in_scene()

The path to the Viewport node to display. This is relative to the local scene root (see Resource.get_local_scene()), not to the nodes that use this texture.

Note: In the editor, this path is automatically updated when the target viewport or one of its ancestors is renamed or moved. At runtime, this path may not automatically update if the scene root cannot be found.
# VisualShader

Inherits: Shader < Resource < RefCounted < Object

A custom shader program with a visual editor.

## Description

This class provides a graph-like visual editor for creating a Shader. Although VisualShaders do not require coding, they share the same logic with script shaders. They use VisualShaderNodes that can be connected to each other to control the flow of the shader. The visual shader graph is converted to a script shader behind the scenes.

## Tutorials

- Using VisualShaders

## Properties

Vector2 | graph_offset

## Methods

void | add_node(type: Type, node: VisualShaderNode, position: Vector2, id: int)
void | add_varying(name: String, mode: VaryingMode, type: VaryingType)
void | attach_node_to_frame(type: Type, id: int, frame: int)
bool | can_connect_nodes(type: Type, from_node: int, from_port: int, to_node: int, to_port: int) const
Error | connect_nodes(type: Type, from_node: int, from_port: int, to_node: int, to_port: int)
void | connect_nodes_forced(type: Type, from_node: int, from_port: int, to_node: int, to_port: int)
void | detach_node_from_frame(type: Type, id: int)
void | disconnect_nodes(type: Type, from_node: int, from_port: int, to_node: int, to_port: int)
VisualShaderNode | get_node(type: Type, id: int) const
Array[Dictionary] | get_node_connections(type: Type) const
PackedInt32Array | get_node_list(type: Type) const
Vector2 | get_node_position(type: Type, id: int) const
int | get_valid_node_id(type: Type) const
bool | has_varying(name: String) const
bool | is_node_connection(type: Type, from_node: int, from_port: int, to_node: int, to_port: int) const
void | remove_node(type: Type, id: int)
void | remove_varying(name: String)
void | replace_node(type: Type, id: int, new_class: StringName)
void | set_mode(mode: Mode)
void | set_node_position(type: Type, id: int, position: Vector2)

---

## Enumerations

enum Type
Type TYPE_VERTEX = 0

A vertex shader, operating on vertices.

Type TYPE_FRAGMENT = 1

A fragment shader, operating on fragments (pixels).

Type TYPE_LIGHT = 2

A shader for light calculations.

Type TYPE_START = 3

A function for the "start" stage of particle shader.

Type TYPE_PROCESS = 4

A function for the "process" stage of particle shader.

Type TYPE_COLLIDE = 5

A function for the "collide" stage (particle collision handler) of particle shader.

Type TYPE_START_CUSTOM = 6

A function for the "start" stage of particle shader, with customized output.

Type TYPE_PROCESS_CUSTOM = 7

A function for the "process" stage of particle shader, with customized output.

Type TYPE_SKY = 8

A shader for 3D environment's sky.

Type TYPE_FOG = 9

A compute shader that runs for each froxel of the volumetric fog map.

Type TYPE_TEXTURE_BLIT = 10

A shader used to process blit calls to a DrawableTexture.

Type TYPE_MAX = 11

Represents the size of the Type enum.

---

enum VaryingMode
VaryingMode VARYING_MODE_VERTEX_TO_FRAG_LIGHT = 0

Varying is passed from Vertex function to Fragment and Light functions.

VaryingMode VARYING_MODE_FRAG_TO_LIGHT = 1

Varying is passed from Fragment function to Light function.

VaryingMode VARYING_MODE_MAX = 2

Represents the size of the VaryingMode enum.

---

enum VaryingType
VaryingType VARYING_TYPE_FLOAT = 0

Varying is of type float.

VaryingType VARYING_TYPE_INT = 1

Varying is of type int.

VaryingType VARYING_TYPE_UINT = 2

Varying is of type unsigned int.

VaryingType VARYING_TYPE_VECTOR_2D = 3

Varying is of type Vector2.

VaryingType VARYING_TYPE_VECTOR_3D = 4

Varying is of type Vector3.

VaryingType VARYING_TYPE_VECTOR_4D = 5

Varying is of type Vector4.

VaryingType VARYING_TYPE_BOOLEAN = 6

Varying is of type bool.

VaryingType VARYING_TYPE_TRANSFORM = 7

Varying is of type Transform3D.

VaryingType VARYING_TYPE_MAX = 8

Represents the size of the VaryingType enum.

---

## Constants

NODE_ID_INVALID = -1 

Indicates an invalid VisualShader node.

NODE_ID_OUTPUT = 0 

Indicates an output node of VisualShader.

---

## Property Descriptions

Vector2 graph_offset 

- void set_graph_offset(value: Vector2)
- Vector2 get_graph_offset()

Deprecated: This property does nothing and always equals to zero.

Deprecated.

---

## Method Descriptions

void add_node(type: Type, node: VisualShaderNode, position: Vector2, id: int) 

Adds the specified node to the shader.

---

void add_varying(name: String, mode: VaryingMode, type: VaryingType) 

Adds a new varying value node to the shader.

---

void attach_node_to_frame(type: Type, id: int, frame: int) 

Attaches the given node to the given frame.

---

bool can_connect_nodes(type: Type, from_node: int, from_port: int, to_node: int, to_port: int) const 

Returns true if the specified nodes and ports can be connected together.

---

Error connect_nodes(type: Type, from_node: int, from_port: int, to_node: int, to_port: int) 

Connects the specified nodes and ports.

---

void connect_nodes_forced(type: Type, from_node: int, from_port: int, to_node: int, to_port: int) 

Connects the specified nodes and ports, even if they can't be connected. Such connection is invalid and will not function properly.

---

void detach_node_from_frame(type: Type, id: int) 

Detaches the given node from the frame it is attached to.

---

void disconnect_nodes(type: Type, from_node: int, from_port: int, to_node: int, to_port: int) 

Connects the specified nodes and ports.

---

VisualShaderNode get_node(type: Type, id: int) const 

Returns the shader node instance with specified type and id.

---

Array[Dictionary] get_node_connections(type: Type) const 

Returns the list of connected nodes with the specified type.

---

PackedInt32Array get_node_list(type: Type) const 

Returns the list of all nodes in the shader with the specified type.

---

Vector2 get_node_position(type: Type, id: int) const 

Returns the position of the specified node within the shader graph.

---

int get_valid_node_id(type: Type) const 

Returns next valid node ID that can be added to the shader graph.

---

bool has_varying(name: String) const 

Returns true if the shader has a varying with the given name.

---

bool is_node_connection(type: Type, from_node: int, from_port: int, to_node: int, to_port: int) const 

Returns true if the specified node and port connection exist.

---

void remove_node(type: Type, id: int) 

Removes the specified node from the shader.

---

void remove_varying(name: String) 

Removes a varying value node with the given name. Prints an error if a node with this name is not found.

---

void replace_node(type: Type, id: int, new_class: StringName) 

Replaces the specified node with a node of new class type.

---

void set_mode(mode: Mode) 

Sets the mode of this shader.

---

void set_node_position(type: Type, id: int, position: Vector2) 

Sets the position of the specified node.
# VisualShaderNode

Inherits: Resource < RefCounted < Object

Inherited By: VisualShaderNodeBillboard, VisualShaderNodeClamp, VisualShaderNodeColorFunc, VisualShaderNodeColorOp, VisualShaderNodeCompare, VisualShaderNodeConstant, VisualShaderNodeCubemap, VisualShaderNodeCustom, VisualShaderNodeDerivativeFunc, VisualShaderNodeDeterminant, VisualShaderNodeDistanceFade, VisualShaderNodeDotProduct, VisualShaderNodeFloatFunc, VisualShaderNodeFloatOp, VisualShaderNodeFresnel, VisualShaderNodeIf, VisualShaderNodeInput, VisualShaderNodeIntFunc, VisualShaderNodeIntOp, VisualShaderNodeIs, VisualShaderNodeLinearSceneDepth, VisualShaderNodeMix, VisualShaderNodeMultiplyAdd, VisualShaderNodeOuterProduct, VisualShaderNodeOutput, VisualShaderNodeParameter, VisualShaderNodeParameterRef, VisualShaderNodeParticleAccelerator, VisualShaderNodeParticleConeVelocity, VisualShaderNodeParticleEmit, VisualShaderNodeParticleEmitter, VisualShaderNodeParticleMultiplyByAxisAngle, VisualShaderNodeParticleRandomness, VisualShaderNodeProximityFade, VisualShaderNodeRandomRange, VisualShaderNodeRemap, VisualShaderNodeReroute, VisualShaderNodeResizableBase, VisualShaderNodeRotationByAxis, VisualShaderNodeSample3D, VisualShaderNodeScreenNormalWorldSpace, VisualShaderNodeScreenUVToSDF, VisualShaderNodeSDFRaymarch, VisualShaderNodeSDFToScreenUV, VisualShaderNodeSmoothStep, VisualShaderNodeStep, VisualShaderNodeSwitch, VisualShaderNodeTexture, VisualShaderNodeTextureSDF, VisualShaderNodeTextureSDFNormal, VisualShaderNodeTransformCompose, VisualShaderNodeTransformDecompose, VisualShaderNodeTransformFunc, VisualShaderNodeTransformOp, VisualShaderNodeTransformVecMult, VisualShaderNodeUIntFunc, VisualShaderNodeUIntOp, VisualShaderNodeUVFunc, VisualShaderNodeUVPolarCoord, VisualShaderNodeVarying, VisualShaderNodeVectorBase, VisualShaderNodeWorldPositionFromDepth

Base class for VisualShader nodes. Not related to scene nodes.

## Description

Visual shader graphs consist of various nodes. Each node in the graph is a separate object and they are represented as a rectangular boxes with title and a set of properties. Each node also has connection ports that allow to connect it to another nodes and control the flow of the shader.

## Tutorials

- Using VisualShaders

## Properties

int | linked_parent_graph_frame | -1
int | output_port_for_preview | -1

## Methods

void | clear_default_input_values()
int | get_default_input_port(type: PortType) const
Array | get_default_input_values() const
Variant | get_input_port_default_value(port: int) const
void | remove_input_port_default_value(port: int)
void | set_default_input_values(values: Array)
void | set_input_port_default_value(port: int, value: Variant, prev_value: Variant = null)

---

## Enumerations

enum PortType
PortType PORT_TYPE_SCALAR = 0

Floating-point scalar. Translated to float type in shader code.

PortType PORT_TYPE_SCALAR_INT = 1

Integer scalar. Translated to int type in shader code.

PortType PORT_TYPE_SCALAR_UINT = 2

Unsigned integer scalar. Translated to uint type in shader code.

PortType PORT_TYPE_VECTOR_2D = 3

2D vector of floating-point values. Translated to vec2 type in shader code.

PortType PORT_TYPE_VECTOR_3D = 4

3D vector of floating-point values. Translated to vec3 type in shader code.

PortType PORT_TYPE_VECTOR_4D = 5

4D vector of floating-point values. Translated to vec4 type in shader code.

PortType PORT_TYPE_BOOLEAN = 6

Boolean type. Translated to bool type in shader code.

PortType PORT_TYPE_TRANSFORM = 7

Transform type. Translated to mat4 type in shader code.

PortType PORT_TYPE_SAMPLER = 8

Sampler type. Translated to reference of sampler uniform in shader code. Can only be used for input ports in non-uniform nodes.

PortType PORT_TYPE_MAX = 9

Represents the size of the PortType enum.

---

## Property Descriptions

int linked_parent_graph_frame = -1 

- void set_frame(value: int)
- int get_frame()

Represents the index of the frame this node is linked to. If set to -1 the node is not linked to any frame.

---

int output_port_for_preview = -1 

- void set_output_port_for_preview(value: int)
- int get_output_port_for_preview()

Sets the output port index which will be showed for preview. If set to -1 no port will be open for preview.

---

## Method Descriptions

void clear_default_input_values() 

Clears the default input ports value.

---

int get_default_input_port(type: PortType) const 

Returns the input port which should be connected by default when this node is created as a result of dragging a connection from an existing node to the empty space on the graph.

---

Array get_default_input_values() const 

Returns an Array containing default values for all of the input ports of the node in the form [index0, value0, index1, value1, ...].

---

Variant get_input_port_default_value(port: int) const 

Returns the default value of the input port.

---

void remove_input_port_default_value(port: int) 

Removes the default value of the input port.

---

void set_default_input_values(values: Array) 

Sets the default input ports values using an Array of the form [index0, value0, index1, value1, ...]. For example: [0, Vector3(0, 0, 0), 1, Vector3(0, 0, 0)].

---

void set_input_port_default_value(port: int, value: Variant, prev_value: Variant = null) 

Sets the default value for the selected input port.
# VisualShaderNodeBillboard

Inherits: VisualShaderNode < Resource < RefCounted < Object

A node that controls how the object faces the camera to be used within the visual shader graph.

## Description

The output port of this node needs to be connected to Model View Matrix port of VisualShaderNodeOutput.

## Properties

BillboardType | billboard_type | 1
bool | keep_scale | false

---

## Enumerations

enum BillboardType
BillboardType BILLBOARD_TYPE_DISABLED = 0

Billboarding is disabled and the node does nothing.

BillboardType BILLBOARD_TYPE_ENABLED = 1

A standard billboarding algorithm is enabled.

BillboardType BILLBOARD_TYPE_FIXED_Y = 2

A billboarding algorithm to rotate around Y-axis is enabled.

BillboardType BILLBOARD_TYPE_PARTICLES = 3

A billboarding algorithm designed to use on particles is enabled.

BillboardType BILLBOARD_TYPE_MAX = 4

Represents the size of the BillboardType enum.

---

## Property Descriptions

BillboardType billboard_type = 1 

- void set_billboard_type(value: BillboardType)
- BillboardType get_billboard_type()

Controls how the object faces the camera.

---

bool keep_scale = false 

- void set_keep_scale_enabled(value: bool)
- bool is_keep_scale_enabled()

If true, the shader will keep the scale set for the mesh. Otherwise, the scale is lost when billboarding.
# VisualShaderNodeBooleanConstant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A boolean constant to be used within the visual shader graph.

## Description

Has only one output port and no inputs.

Translated to bool in the shader language.

## Properties

bool | constant | false

---

## Property Descriptions

bool constant = false 

- void set_constant(value: bool)
- bool get_constant()

A boolean constant which represents a state of this node.
