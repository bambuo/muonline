# VisualShaderNodeBooleanParameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A boolean parameter to be used within the visual shader graph.

## Description

Translated to uniform bool in the shader language.

## Properties

bool | default_value | false
bool | default_value_enabled | false

---

## Property Descriptions

bool default_value = false 

- void set_default_value(value: bool)
- bool get_default_value()

A default value to be assigned within the shader.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

Enables usage of the default_value.
# VisualShaderNodeClamp

Inherits: VisualShaderNode < Resource < RefCounted < Object

Clamps a value within the visual shader graph.

## Description

Constrains a value to lie between min and max values.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_FLOAT = 0

A floating-point scalar.

OpType OP_TYPE_INT = 1

An integer scalar.

OpType OP_TYPE_UINT = 2

An unsigned integer scalar.

OpType OP_TYPE_VECTOR_2D = 3

A 2D vector type.

OpType OP_TYPE_VECTOR_3D = 4

A 3D vector type.

OpType OP_TYPE_VECTOR_4D = 5

A 4D vector type.

OpType OP_TYPE_MAX = 6

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.
# VisualShaderNodeColorConstant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A Color constant to be used within the visual shader graph.

## Description

Has two output ports representing RGB and alpha channels of Color.

Translated to vec3 rgb and float alpha in the shader language.

## Properties

Color | constant | Color(1, 1, 1, 1)

---

## Property Descriptions

Color constant = Color(1, 1, 1, 1) 

- void set_constant(value: Color)
- Color get_constant()

A Color constant which represents a state of this node.
# VisualShaderNodeColorFunc

Inherits: VisualShaderNode < Resource < RefCounted < Object

A Color function to be used within the visual shader graph.

## Description

Accept a Color to the input port and transform it according to function.

## Properties

Function | function | 0

---

## Enumerations

enum Function
Function FUNC_GRAYSCALE = 0

Converts the color to grayscale using the following formula:

```gdscript
vec3 c = input;
float max1 = max(c.r, c.g);
float max2 = max(max1, c.b);
float max3 = max(max1, max2);
return vec3(max3, max3, max3);
```

Function FUNC_HSV2RGB = 1

Converts HSV vector to RGB equivalent.

Function FUNC_RGB2HSV = 2

Converts RGB vector to HSV equivalent.

Function FUNC_SEPIA = 3

Applies sepia tone effect using the following formula:

```gdscript
vec3 c = input;
float r = (c.r * 0.393) + (c.g * 0.769) + (c.b * 0.189);
float g = (c.r * 0.349) + (c.g * 0.686) + (c.b * 0.168);
float b = (c.r * 0.272) + (c.g * 0.534) + (c.b * 0.131);
return vec3(r, g, b);
```

Function FUNC_LINEAR_TO_SRGB = 4

Converts color from linear encoding to nonlinear sRGB encoding using the following formula:

```gdscript
const vec3 a = vec3(0.055f);
return mix((vec3(1.0f) + a) * pow(c.rgb, vec3(1.0f / 2.4f)) - a, 12.92f * c.rgb, lessThan(c.rgb, vec3(0.0031308f)));
```

The Compatibility renderer uses a simpler formula that may produce undefined behavior with negative input values:

```gdscript
vec3 c = input;
return max(vec3(1.055) * pow(c, vec3(0.416666667)) - vec3(0.055), vec3(0.0));
```

Function FUNC_SRGB_TO_LINEAR = 5

Converts color from nonlinear sRGB encoding to linear encoding using the following formula:

```gdscript
vec3 c = input;
return mix(pow((c.rgb + vec3(0.055)) * (1.0 / (1.0 + 0.055)), vec3(2.4)), c.rgb * (1.0 / 12.92), lessThan(c.rgb, vec3(0.04045)));
```

The Compatibility renderer uses a simpler formula that behaves poorly with negative input values:

```gdscript
vec3 c = input;
return c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878);
```

Function FUNC_MAX = 6

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 0 

- void set_function(value: Function)
- Function get_function()

A function to be applied to the input color.
# VisualShaderNodeColorOp

Inherits: VisualShaderNode < Resource < RefCounted < Object

A Color operator to be used within the visual shader graph.

## Description

Applies operator to two color inputs.

## Properties

Operator | operator | 0

---

## Enumerations

enum Operator
Operator OP_SCREEN = 0

Produce a screen effect with the following formula:

```gdscript
result = vec3(1.0) - (vec3(1.0) - a) * (vec3(1.0) - b);
```

Operator OP_DIFFERENCE = 1

Produce a difference effect with the following formula:

```gdscript
result = abs(a - b);
```

Operator OP_DARKEN = 2

Produce a darken effect with the following formula:

```gdscript
result = min(a, b);
```

Operator OP_LIGHTEN = 3

Produce a lighten effect with the following formula:

```gdscript
result = max(a, b);
```

Operator OP_OVERLAY = 4

Produce an overlay effect with the following formula:

```gdscript
for (int i = 0; i < 3; i++) {
    float base = a[i];
    float blend = b[i];
    if (base < 0.5) {
        result[i] = 2.0 * base * blend;
    } else {
        result[i] = 1.0 - 2.0 * (1.0 - blend) * (1.0 - base);
    }
}
```

Operator OP_DODGE = 5

Produce a dodge effect with the following formula:

```gdscript
result = a / (vec3(1.0) - b);
```

Operator OP_BURN = 6

Produce a burn effect with the following formula:

```gdscript
result = vec3(1.0) - (vec3(1.0) - a) / b;
```

Operator OP_SOFT_LIGHT = 7

Produce a soft light effect with the following formula:

```gdscript
for (int i = 0; i < 3; i++) {
    float base = a[i];
    float blend = b[i];
    if (base < 0.5) {
        result[i] = base * (blend + 0.5);
    } else {
        result[i] = 1.0 - (1.0 - base) * (1.0 - (blend - 0.5));
    }
}
```

Operator OP_HARD_LIGHT = 8

Produce a hard light effect with the following formula:

```gdscript
for (int i = 0; i < 3; i++) {
    float base = a[i];
    float blend = b[i];
    if (base < 0.5) {
        result[i] = base * (2.0 * blend);
    } else {
        result[i] = 1.0 - (1.0 - base) * (1.0 - 2.0 * (blend - 0.5));
    }
}
```

Operator OP_MAX = 9

Represents the size of the Operator enum.

---

## Property Descriptions

Operator operator = 0 

- void set_operator(value: Operator)
- Operator get_operator()

An operator to be applied to the inputs.
# VisualShaderNodeColorParameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A Color parameter to be used within the visual shader graph.

## Description

Translated to uniform vec4 in the shader language.

## Properties

Color | default_value | Color(1, 1, 1, 1)
bool | default_value_enabled | false

---

## Property Descriptions

Color default_value = Color(1, 1, 1, 1) 

- void set_default_value(value: Color)
- Color get_default_value()

A default value to be assigned within the shader.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

Enables usage of the default_value.
# VisualShaderNodeComment

Deprecated: This class has no function anymore and only exists for compatibility.

Inherits: VisualShaderNodeFrame < VisualShaderNodeResizableBase < VisualShaderNode < Resource < RefCounted < Object

Only exists for compatibility. Use VisualShaderNodeFrame as a replacement.

## Description

This node was replaced by VisualShaderNodeFrame and only exists to preserve compatibility. In the VisualShader editor it behaves exactly like VisualShaderNodeFrame.

## Properties

String | description | ""

---

## Property Descriptions

String description = "" 

- void set_description(value: String)
- String get_description()

This property only exists to preserve data authored in earlier versions of Godot. It has currently no function.
# VisualShaderNodeCompare

Inherits: VisualShaderNode < Resource < RefCounted < Object

A comparison function for common types within the visual shader graph.

## Description

Compares a and b of type by function. Returns a boolean scalar. Translates to if instruction in shader code.

## Properties

Condition | condition | 0
Function | function | 0
ComparisonType | type | 0

---

## Enumerations

enum ComparisonType
ComparisonType CTYPE_SCALAR = 0

A floating-point scalar.

ComparisonType CTYPE_SCALAR_INT = 1

An integer scalar.

ComparisonType CTYPE_SCALAR_UINT = 2

An unsigned integer scalar.

ComparisonType CTYPE_VECTOR_2D = 3

A 2D vector type.

ComparisonType CTYPE_VECTOR_3D = 4

A 3D vector type.

ComparisonType CTYPE_VECTOR_4D = 5

A 4D vector type.

ComparisonType CTYPE_BOOLEAN = 6

A boolean type.

ComparisonType CTYPE_TRANSFORM = 7

A transform (mat4) type.

ComparisonType CTYPE_MAX = 8

Represents the size of the ComparisonType enum.

---

enum Function
Function FUNC_EQUAL = 0

Comparison for equality (a == b).

Function FUNC_NOT_EQUAL = 1

Comparison for inequality (a != b).

Function FUNC_GREATER_THAN = 2

Comparison for greater than (a > b). Cannot be used if type set to CTYPE_BOOLEAN or CTYPE_TRANSFORM.

Function FUNC_GREATER_THAN_EQUAL = 3

Comparison for greater than or equal (a >= b). Cannot be used if type set to CTYPE_BOOLEAN or CTYPE_TRANSFORM.

Function FUNC_LESS_THAN = 4

Comparison for less than (a < b). Cannot be used if type set to CTYPE_BOOLEAN or CTYPE_TRANSFORM.

Function FUNC_LESS_THAN_EQUAL = 5

Comparison for less than or equal (a <= b). Cannot be used if type set to CTYPE_BOOLEAN or CTYPE_TRANSFORM.

Function FUNC_MAX = 6

Represents the size of the Function enum.

---

enum Condition
Condition COND_ALL = 0

The result will be true if all components in the vector satisfy the comparison condition.

Condition COND_ANY = 1

The result will be true if any component in the vector satisfies the comparison condition.

Condition COND_MAX = 2

Represents the size of the Condition enum.

---

## Property Descriptions

Condition condition = 0 

- void set_condition(value: Condition)
- Condition get_condition()

Extra condition which is applied if type is set to CTYPE_VECTOR_3D.

---

Function function = 0 

- void set_function(value: Function)
- Function get_function()

A comparison function.

---

ComparisonType type = 0 

- void set_comparison_type(value: ComparisonType)
- ComparisonType get_comparison_type()

The type to be used in the comparison.
# VisualShaderNodeConstant

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeBooleanConstant, VisualShaderNodeColorConstant, VisualShaderNodeFloatConstant, VisualShaderNodeIntConstant, VisualShaderNodeTransformConstant, VisualShaderNodeUIntConstant, VisualShaderNodeVec2Constant, VisualShaderNodeVec3Constant, VisualShaderNodeVec4Constant

A base type for the constants within the visual shader graph.

## Description

This is an abstract class. See the derived types for descriptions of the possible values.
# VisualShaderNodeCubemap

Inherits: VisualShaderNode < Resource < RefCounted < Object

A Cubemap sampling node to be used within the visual shader graph.

## Description

Translated to texture(cubemap, vec3) in the shader language. Returns a color vector and alpha channel as scalar.

## Properties

TextureLayered | cube_map |
Source | source | 0
TextureType | texture_type | 0

---

## Enumerations

enum Source
Source SOURCE_TEXTURE = 0

Use the Cubemap set via cube_map. If this is set to source, the samplerCube port is ignored.

Source SOURCE_PORT = 1

Use the Cubemap sampler reference passed via the samplerCube port. If this is set to source, the cube_map texture is ignored.

Source SOURCE_MAX = 2

Represents the size of the Source enum.

---

enum TextureType
TextureType TYPE_DATA = 0

No hints are added to the uniform declaration.

TextureType TYPE_COLOR = 1

Adds source_color as hint to the uniform declaration for proper conversion from nonlinear sRGB encoding to linear encoding.

TextureType TYPE_NORMAL_MAP = 2

Adds hint_normal as hint to the uniform declaration, which internally converts the texture for proper usage as normal map.

TextureType TYPE_MAX = 3

Represents the size of the TextureType enum.

---

## Property Descriptions

TextureLayered cube_map 

- void set_cube_map(value: TextureLayered)
- TextureLayered get_cube_map()

The Cubemap texture to sample when using SOURCE_TEXTURE as source.

---

Source source = 0 

- void set_source(value: Source)
- Source get_source()

Defines which source should be used for the sampling.

---

TextureType texture_type = 0 

- void set_texture_type(value: TextureType)
- TextureType get_texture_type()

Defines the type of data provided by the source texture.
# VisualShaderNodeCubemapParameter

Inherits: VisualShaderNodeTextureParameter < VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A Cubemap parameter node to be used within the visual shader graph.

## Description

Translated to uniform samplerCube in the shader language. The output value can be used as port for VisualShaderNodeCubemap.
# VisualShaderNodeCurveTexture

Inherits: VisualShaderNodeResizableBase < VisualShaderNode < Resource < RefCounted < Object

Performs a CurveTexture lookup within the visual shader graph.

## Description

Comes with a built-in editor for texture's curves.

## Properties

CurveTexture | texture

---

## Property Descriptions

CurveTexture texture 

- void set_texture(value: CurveTexture)
- CurveTexture get_texture()

The source texture.
# VisualShaderNodeCurveXYZTexture

Inherits: VisualShaderNodeResizableBase < VisualShaderNode < Resource < RefCounted < Object

Performs a CurveXYZTexture lookup within the visual shader graph.

## Description

Comes with a built-in editor for texture's curves.

## Properties

CurveXYZTexture | texture

---

## Property Descriptions

CurveXYZTexture texture 

- void set_texture(value: CurveXYZTexture)
- CurveXYZTexture get_texture()

The source texture.
# VisualShaderNodeCustom

Inherits: VisualShaderNode < Resource < RefCounted < Object

Virtual class to define custom VisualShaderNodes for use in the Visual Shader Editor.

## Description

By inheriting this class you can create a custom VisualShader script addon which will be automatically added to the Visual Shader Editor. The VisualShaderNode's behavior is defined by overriding the provided virtual methods.

In order for the node to be registered as an editor addon, you must use the @tool annotation and provide a class_name for your custom script. For example:

```gdscript
@tool
extends VisualShaderNodeCustom
class_name VisualShaderNodeNoise
```

## Tutorials

- Visual Shader plugins

## Methods

String | _get_category() virtual const
String | _get_code(input_vars: Array[String], output_vars: Array[String], mode: Mode, type: Type) virtual const
int | _get_default_input_port(type: PortType) virtual const
String | _get_description() virtual const
String | _get_func_code(mode: Mode, type: Type) virtual const
String | _get_global_code(mode: Mode) virtual const
int | _get_input_port_count() virtual const
Variant | _get_input_port_default_value(port: int) virtual const
String | _get_input_port_name(port: int) virtual const
PortType | _get_input_port_type(port: int) virtual const
String | _get_name() virtual const
int | _get_output_port_count() virtual const
String | _get_output_port_name(port: int) virtual const
PortType | _get_output_port_type(port: int) virtual const
int | _get_property_count() virtual const
int | _get_property_default_index(index: int) virtual const
String | _get_property_name(index: int) virtual const
PackedStringArray | _get_property_options(index: int) virtual const
PortType | _get_return_icon_type() virtual const
bool | _is_available(mode: Mode, type: Type) virtual const
bool | _is_highend() virtual const
int | get_option_index(option: int) const

---

## Method Descriptions

String _get_category() virtual const 

Override this method to define the path to the associated custom node in the Visual Shader Editor's members dialog. The path may look like "MyGame/MyFunctions/Noise".

Defining this method is optional. If not overridden, the node will be filed under the "Addons" category.

---

String _get_code(input_vars: Array[String], output_vars: Array[String], mode: Mode, type: Type) virtual const 

Override this method to define the actual shader code of the associated custom node. The shader code should be returned as a string, which can have multiple lines (the """ multiline string construct can be used for convenience).

The input_vars and output_vars arrays contain the string names of the various input and output variables, as defined by _get_input_* and _get_output_* virtual methods in this class.

The output ports can be assigned values in the shader code. For example, return output_vars[0] + " = " + input_vars[0] + ";".

You can customize the generated code based on the shader mode and/or type.

Defining this method is required.

---

int _get_default_input_port(type: PortType) virtual const 

Override this method to define the input port which should be connected by default when this node is created as a result of dragging a connection from an existing node to the empty space on the graph.

Defining this method is optional. If not overridden, the connection will be created to the first valid port.

---

String _get_description() virtual const 

Override this method to define the description of the associated custom node in the Visual Shader Editor's members dialog.

Defining this method is optional.

---

String _get_func_code(mode: Mode, type: Type) virtual const 

Override this method to add a shader code to the beginning of each shader function (once). The shader code should be returned as a string, which can have multiple lines (the """ multiline string construct can be used for convenience).

If there are multiple custom nodes of different types which use this feature the order of each insertion is undefined.

You can customize the generated code based on the shader mode and/or type.

Defining this method is optional.

---

String _get_global_code(mode: Mode) virtual const 

Override this method to add shader code on top of the global shader, to define your own standard library of reusable methods, varyings, constants, uniforms, etc. The shader code should be returned as a string, which can have multiple lines (the """ multiline string construct can be used for convenience).

Be careful with this functionality as it can cause name conflicts with other custom nodes, so be sure to give the defined entities unique names.

You can customize the generated code based on the shader mode.

Defining this method is optional.

---

int _get_input_port_count() virtual const 

Override this method to define the number of input ports of the associated custom node.

Defining this method is required. If not overridden, the node has no input ports.

---

Variant _get_input_port_default_value(port: int) virtual const 

Override this method to define the default value for the specified input port. Prefer use this over VisualShaderNode.set_input_port_default_value().

Defining this method is required. If not overridden, the node has no default values for their input ports.

---

String _get_input_port_name(port: int) virtual const 

Override this method to define the names of input ports of the associated custom node. The names are used both for the input slots in the editor and as identifiers in the shader code, and are passed in the input_vars array in _get_code().

Defining this method is optional, but recommended. If not overridden, input ports are named as "in" + str(port).

---

PortType _get_input_port_type(port: int) virtual const 

Override this method to define the returned type of each input port of the associated custom node.

Defining this method is optional, but recommended. If not overridden, input ports will return the VisualShaderNode.PORT_TYPE_SCALAR type.

---

String _get_name() virtual const 

Override this method to define the name of the associated custom node in the Visual Shader Editor's members dialog and graph.

Defining this method is optional, but recommended. If not overridden, the node will be named as "Unnamed".

---

int _get_output_port_count() virtual const 

Override this method to define the number of output ports of the associated custom node.

Defining this method is required. If not overridden, the node has no output ports.

---

String _get_output_port_name(port: int) virtual const 

Override this method to define the names of output ports of the associated custom node. The names are used both for the output slots in the editor and as identifiers in the shader code, and are passed in the output_vars array in _get_code().

Defining this method is optional, but recommended. If not overridden, output ports are named as "out" + str(port).

---

PortType _get_output_port_type(port: int) virtual const 

Override this method to define the returned type of each output port of the associated custom node.

Defining this method is optional, but recommended. If not overridden, output ports will return the VisualShaderNode.PORT_TYPE_SCALAR type.

---

int _get_property_count() virtual const 

Override this method to define the number of the properties.

Defining this method is optional.

---

int _get_property_default_index(index: int) virtual const 

Override this method to define the default index of the property of the associated custom node.

Defining this method is optional.

---

String _get_property_name(index: int) virtual const 

Override this method to define the names of the property of the associated custom node.

Defining this method is optional.

---

PackedStringArray _get_property_options(index: int) virtual const 

Override this method to define the options inside the drop-down list property of the associated custom node.

Defining this method is optional.

---

PortType _get_return_icon_type() virtual const 

Override this method to define the return icon of the associated custom node in the Visual Shader Editor's members dialog.

Defining this method is optional. If not overridden, no return icon is shown.

---

bool _is_available(mode: Mode, type: Type) virtual const 

Override this method to prevent the node to be visible in the member dialog for the certain mode and/or type.

Defining this method is optional. If not overridden, it's true.

---

bool _is_highend() virtual const 

Override this method to enable the high-end mark in the Visual Shader Editor's members dialog. This should return true for nodes that only work when using the Forward+ and Mobile renderers.

Defining this method is optional. If not overridden, it's false, which indicates this node works with all renderers (including Compatibility).

---

int get_option_index(option: int) const 

Returns the selected index of the drop-down list option within a graph. You may use this function to define the specific behavior in the _get_code() or _get_global_code().
# VisualShaderNodeDerivativeFunc

Inherits: VisualShaderNode < Resource < RefCounted < Object

Calculates a derivative within the visual shader graph.

## Description

This node is only available in Fragment and Light visual shaders.

## Properties

Function | function | 0
OpType | op_type | 0
Precision | precision | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_SCALAR = 0

A floating-point scalar.

OpType OP_TYPE_VECTOR_2D = 1

A 2D vector type.

OpType OP_TYPE_VECTOR_3D = 2

A 3D vector type.

OpType OP_TYPE_VECTOR_4D = 3

A 4D vector type.

OpType OP_TYPE_MAX = 4

Represents the size of the OpType enum.

---

enum Function
Function FUNC_SUM = 0

Sum of absolute derivative in x and y.

Function FUNC_X = 1

Derivative in x using local differencing.

Function FUNC_Y = 2

Derivative in y using local differencing.

Function FUNC_MAX = 3

Represents the size of the Function enum.

---

enum Precision
Precision PRECISION_NONE = 0

No precision is specified, the GPU driver is allowed to use whatever level of precision it chooses. This is the default option and is equivalent to using dFdx() or dFdy() in text shaders.

Precision PRECISION_COARSE = 1

The derivative will be calculated using the current fragment's neighbors (which may not include the current fragment). This tends to be faster than using PRECISION_FINE, but may not be suitable when more precision is needed. This is equivalent to using dFdxCoarse() or dFdyCoarse() in text shaders.

Precision PRECISION_FINE = 2

The derivative will be calculated using the current fragment and its immediate neighbors. This tends to be slower than using PRECISION_COARSE, but may be necessary when more precision is needed. This is equivalent to using dFdxFine() or dFdyFine() in text shaders.

Precision PRECISION_MAX = 3

Represents the size of the Precision enum.

---

## Property Descriptions

Function function = 0 

- void set_function(value: Function)
- Function get_function()

A derivative function type.

---

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.

---

Precision precision = 0 

- void set_precision(value: Precision)
- Precision get_precision()

Sets the level of precision to use for the derivative function. When using the Compatibility renderer, this setting has no effect.
# VisualShaderNodeDeterminant

Inherits: VisualShaderNode < Resource < RefCounted < Object

Calculates the determinant of a Transform3D within the visual shader graph.

## Description

Translates to determinant(x) in the shader language.
# VisualShaderNodeDistanceFade

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node representing distance fade effect.

## Description

The distance fade effect fades out each pixel based on its distance to another object.
# VisualShaderNodeDotProduct

Inherits: VisualShaderNode < Resource < RefCounted < Object

Calculates a dot product of two vectors within the visual shader graph.

## Description

Translates to dot(a, b) in the shader language.
# VisualShaderNodeExpression

Inherits: VisualShaderNodeGroupBase < VisualShaderNodeResizableBase < VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeGlobalExpression

A custom visual shader graph expression written in Godot Shading Language.

## Description

Custom Godot Shading Language expression, with a custom number of input and output ports.

The provided code is directly injected into the graph's matching shader function (vertex, fragment, or light), so it cannot be used to declare functions, varyings, uniforms, or global constants. See VisualShaderNodeGlobalExpression for such global definitions.

## Properties

String | expression | ""

---

## Property Descriptions

String expression = "" 

- void set_expression(value: String)
- String get_expression()

An expression in Godot Shading Language, which will be injected at the start of the graph's matching shader function (vertex, fragment, or light), and thus cannot be used to declare functions, varyings, uniforms, or global constants.
# VisualShaderNodeFaceForward

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

Returns the vector that points in the same direction as a reference vector within the visual shader graph.

## Description

Translates to faceforward(N, I, Nref) in the shader language. The function has three vector parameters: N, the vector to orient, I, the incident vector, and Nref, the reference vector. If the dot product of I and Nref is smaller than zero the return value is N. Otherwise, -N is returned.
# VisualShaderNodeFloatConstant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A scalar floating-point constant to be used within the visual shader graph.

## Description

Translated to float in the shader language.

## Properties

float | constant | 0.0

---

## Property Descriptions

float constant = 0.0 

- void set_constant(value: float)
- float get_constant()

A floating-point constant which represents a state of this node.
# VisualShaderNodeFloatFunc

Inherits: VisualShaderNode < Resource < RefCounted < Object

A scalar floating-point function to be used within the visual shader graph.

## Description

Accept a floating-point scalar (x) to the input port and transform it according to function.

## Properties

Function | function | 13

---

## Enumerations

enum Function
Function FUNC_SIN = 0

Returns the sine of the parameter. Translates to sin(x) in the Godot Shader Language.

Function FUNC_COS = 1

Returns the cosine of the parameter. Translates to cos(x) in the Godot Shader Language.

Function FUNC_TAN = 2

Returns the tangent of the parameter. Translates to tan(x) in the Godot Shader Language.

Function FUNC_ASIN = 3

Returns the arc-sine of the parameter. Translates to asin(x) in the Godot Shader Language.

Function FUNC_ACOS = 4

Returns the arc-cosine of the parameter. Translates to acos(x) in the Godot Shader Language.

Function FUNC_ATAN = 5

Returns the arc-tangent of the parameter. Translates to atan(x) in the Godot Shader Language.

Function FUNC_SINH = 6

Returns the hyperbolic sine of the parameter. Translates to sinh(x) in the Godot Shader Language.

Function FUNC_COSH = 7

Returns the hyperbolic cosine of the parameter. Translates to cosh(x) in the Godot Shader Language.

Function FUNC_TANH = 8

Returns the hyperbolic tangent of the parameter. Translates to tanh(x) in the Godot Shader Language.

Function FUNC_LOG = 9

Returns the natural logarithm of the parameter. Translates to log(x) in the Godot Shader Language.

Function FUNC_EXP = 10

Returns the natural exponentiation of the parameter. Translates to exp(x) in the Godot Shader Language.

Function FUNC_SQRT = 11

Returns the square root of the parameter. Translates to sqrt(x) in the Godot Shader Language.

Function FUNC_ABS = 12

Returns the absolute value of the parameter. Translates to abs(x) in the Godot Shader Language.

Function FUNC_SIGN = 13

Extracts the sign of the parameter. Translates to sign(x) in the Godot Shader Language.

Function FUNC_FLOOR = 14

Finds the nearest integer less than or equal to the parameter. Translates to floor(x) in the Godot Shader Language.

Function FUNC_ROUND = 15

Finds the nearest integer to the parameter. Translates to round(x) in the Godot Shader Language.

Function FUNC_CEIL = 16

Finds the nearest integer that is greater than or equal to the parameter. Translates to ceil(x) in the Godot Shader Language.

Function FUNC_FRACT = 17

Computes the fractional part of the argument. Translates to fract(x) in the Godot Shader Language.

Function FUNC_SATURATE = 18

Clamps the value between 0.0 and 1.0 using min(max(x, 0.0), 1.0).

Function FUNC_NEGATE = 19

Negates the x using -(x).

Function FUNC_ACOSH = 20

Returns the arc-hyperbolic-cosine of the parameter. Translates to acosh(x) in the Godot Shader Language.

Function FUNC_ASINH = 21

Returns the arc-hyperbolic-sine of the parameter. Translates to asinh(x) in the Godot Shader Language.

Function FUNC_ATANH = 22

Returns the arc-hyperbolic-tangent of the parameter. Translates to atanh(x) in the Godot Shader Language.

Function FUNC_DEGREES = 23

Convert a quantity in radians to degrees. Translates to degrees(x) in the Godot Shader Language.

Function FUNC_EXP2 = 24

Returns 2 raised by the power of the parameter. Translates to exp2(x) in the Godot Shader Language.

Function FUNC_INVERSE_SQRT = 25

Returns the inverse of the square root of the parameter. Translates to inversesqrt(x) in the Godot Shader Language.

Function FUNC_LOG2 = 26

Returns the base 2 logarithm of the parameter. Translates to log2(x) in the Godot Shader Language.

Function FUNC_RADIANS = 27

Convert a quantity in degrees to radians. Translates to radians(x) in the Godot Shader Language.

Function FUNC_RECIPROCAL = 28

Finds reciprocal value of dividing 1 by x (i.e. 1 / x).

Function FUNC_ROUNDEVEN = 29

Finds the nearest even integer to the parameter. Translates to roundEven(x) in the Godot Shader Language.

Function FUNC_TRUNC = 30

Returns a value equal to the nearest integer to x whose absolute value is not larger than the absolute value of x. Translates to trunc(x) in the Godot Shader Language.

Function FUNC_ONEMINUS = 31

Subtracts scalar x from 1 (i.e. 1 - x).

Function FUNC_MAX = 32

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 13 

- void set_function(value: Function)
- Function get_function()

A function to be applied to the scalar.
# VisualShaderNodeFloatOp

Inherits: VisualShaderNode < Resource < RefCounted < Object

A floating-point scalar operator to be used within the visual shader graph.

## Description

Applies operator to two floating-point inputs: a and b.

## Properties

Operator | operator | 0

---

## Enumerations

enum Operator
Operator OP_ADD = 0

Sums two numbers using a + b.

Operator OP_SUB = 1

Subtracts two numbers using a - b.

Operator OP_MUL = 2

Multiplies two numbers using a * b.

Operator OP_DIV = 3

Divides two numbers using a / b.

Operator OP_MOD = 4

Calculates the remainder of two numbers. Translates to mod(a, b) in the Godot Shader Language.

Operator OP_POW = 5

Raises the a to the power of b. Translates to pow(a, b) in the Godot Shader Language.

Operator OP_MAX = 6

Returns the greater of two numbers. Translates to max(a, b) in the Godot Shader Language.

Operator OP_MIN = 7

Returns the lesser of two numbers. Translates to min(a, b) in the Godot Shader Language.

Operator OP_ATAN2 = 8

Returns the arc-tangent of the parameters. Translates to atan(a, b) in the Godot Shader Language.

Operator OP_STEP = 9

Generates a step function by comparing b(x) to a(edge). Returns 0.0 if x is smaller than edge and otherwise 1.0. Translates to step(a, b) in the Godot Shader Language.

Operator OP_ENUM_SIZE = 10

Represents the size of the Operator enum.

---

## Property Descriptions

Operator operator = 0 

- void set_operator(value: Operator)
- Operator get_operator()

An operator to be applied to the inputs.
# VisualShaderNodeFloatParameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A scalar float parameter to be used within the visual shader graph.

## Description

Translated to uniform float in the shader language.

## Properties

float | default_value | 0.0
bool | default_value_enabled | false
Hint | hint | 0
float | max | 1.0
float | min | 0.0
float | step | 0.1

---

## Enumerations

enum Hint
Hint HINT_NONE = 0

No hint used.

Hint HINT_RANGE = 1

A range hint for scalar value, which limits possible input values between min and max. Translated to hint_range(min, max) in shader code.

Hint HINT_RANGE_STEP = 2

A range hint for scalar value with step, which limits possible input values between min and max, with a step (increment) of step). Translated to hint_range(min, max, step) in shader code.

Hint HINT_MAX = 3

Represents the size of the Hint enum.

---

## Property Descriptions

float default_value = 0.0 

- void set_default_value(value: float)
- float get_default_value()

A default value to be assigned within the shader.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

Enables usage of the default_value.

---

Hint hint = 0 

- void set_hint(value: Hint)
- Hint get_hint()

A hint applied to the uniform, which controls the values it can take when set through the Inspector.

---

float max = 1.0 

- void set_max(value: float)
- float get_max()

Minimum value for range hints. Used if hint is set to HINT_RANGE or HINT_RANGE_STEP.

---

float min = 0.0 

- void set_min(value: float)
- float get_min()

Maximum value for range hints. Used if hint is set to HINT_RANGE or HINT_RANGE_STEP.

---

float step = 0.1 

- void set_step(value: float)
- float get_step()

Step (increment) value for the range hint with step. Used if hint is set to HINT_RANGE_STEP.
# VisualShaderNodeFrame

Inherits: VisualShaderNodeResizableBase < VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeComment

A frame other visual shader nodes can be attached to for better organization.

## Description

A rectangular frame that can be used to group visual shader nodes together to improve organization.

Nodes attached to the frame will move with it when it is dragged and it can automatically resize to enclose all attached nodes.

Its title, description and color can be customized.

## Properties

PackedInt32Array | attached_nodes | PackedInt32Array()
bool | autoshrink | true
Color | tint_color | Color(0.3, 0.3, 0.3, 0.75)
bool | tint_color_enabled | false
String | title | "Title"

## Methods

void | add_attached_node(node: int)
void | remove_attached_node(node: int)

---

## Property Descriptions

PackedInt32Array attached_nodes = PackedInt32Array() 

- void set_attached_nodes(value: PackedInt32Array)
- PackedInt32Array get_attached_nodes()

The list of nodes attached to the frame.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

bool autoshrink = true 

- void set_autoshrink_enabled(value: bool)
- bool is_autoshrink_enabled()

If true, the frame will automatically resize to enclose all attached nodes.

---

Color tint_color = Color(0.3, 0.3, 0.3, 0.75) 

- void set_tint_color(value: Color)
- Color get_tint_color()

The color of the frame when tint_color_enabled is true.

---

bool tint_color_enabled = false 

- void set_tint_color_enabled(value: bool)
- bool is_tint_color_enabled()

If true, the frame will be tinted with the color specified in tint_color.

---

String title = "Title" 

- void set_title(value: String)
- String get_title()

The title of the node.

---

## Method Descriptions

void add_attached_node(node: int) 

Adds a node to the list of nodes attached to the frame. Should not be called directly, use the VisualShader.attach_node_to_frame() method instead.

---

void remove_attached_node(node: int) 

Removes a node from the list of nodes attached to the frame. Should not be called directly, use the VisualShader.detach_node_from_frame() method instead.
# VisualShaderNodeFresnel

Inherits: VisualShaderNode < Resource < RefCounted < Object

A Fresnel effect to be used within the visual shader graph.

## Description

Returns falloff based on the dot product of surface normal and view direction of camera (pass associated inputs to it).
# VisualShaderNodeGlobalExpression

Inherits: VisualShaderNodeExpression < VisualShaderNodeGroupBase < VisualShaderNodeResizableBase < VisualShaderNode < Resource < RefCounted < Object

A custom global visual shader graph expression written in Godot Shading Language.

## Description

Custom Godot Shader Language expression, which is placed on top of the generated shader. You can place various function definitions inside to call later in VisualShaderNodeExpressions (which are injected in the main shader functions). You can also declare varyings, uniforms and global constants.
# VisualShaderNodeGroupBase

Inherits: VisualShaderNodeResizableBase < VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeExpression

Base class for a family of nodes with variable number of input and output ports within the visual shader graph.

## Description

Currently, has no direct usage, use the derived classes instead.

## Methods

void | add_input_port(id: int, type: int, name: String)
void | add_output_port(id: int, type: int, name: String)
void | clear_input_ports()
void | clear_output_ports()
int | get_free_input_port_id() const
int | get_free_output_port_id() const
int | get_input_port_count() const
String | get_inputs() const
int | get_output_port_count() const
String | get_outputs() const
bool | has_input_port(id: int) const
bool | has_output_port(id: int) const
bool | is_valid_port_name(name: String) const
void | remove_input_port(id: int)
void | remove_output_port(id: int)
void | set_input_port_name(id: int, name: String)
void | set_input_port_type(id: int, type: int)
void | set_inputs(inputs: String)
void | set_output_port_name(id: int, name: String)
void | set_output_port_type(id: int, type: int)
void | set_outputs(outputs: String)

---

## Method Descriptions

void add_input_port(id: int, type: int, name: String) 

Adds an input port with the specified type (see PortType) and name.

---

void add_output_port(id: int, type: int, name: String) 

Adds an output port with the specified type (see PortType) and name.

---

void clear_input_ports() 

Removes all previously specified input ports.

---

void clear_output_ports() 

Removes all previously specified output ports.

---

int get_free_input_port_id() const 

Returns a free input port ID which can be used in add_input_port().

---

int get_free_output_port_id() const 

Returns a free output port ID which can be used in add_output_port().

---

int get_input_port_count() const 

Returns the number of input ports in use. Alternative for get_free_input_port_id().

---

String get_inputs() const 

Returns a String description of the input ports as a colon-separated list using the format id,type,name; (see add_input_port()).

---

int get_output_port_count() const 

Returns the number of output ports in use. Alternative for get_free_output_port_id().

---

String get_outputs() const 

Returns a String description of the output ports as a colon-separated list using the format id,type,name; (see add_output_port()).

---

bool has_input_port(id: int) const 

Returns true if the specified input port exists.

---

bool has_output_port(id: int) const 

Returns true if the specified output port exists.

---

bool is_valid_port_name(name: String) const 

Returns true if the specified port name does not override an existed port name and is valid within the shader.

---

void remove_input_port(id: int) 

Removes the specified input port.

---

void remove_output_port(id: int) 

Removes the specified output port.

---

void set_input_port_name(id: int, name: String) 

Renames the specified input port.

---

void set_input_port_type(id: int, type: int) 

Sets the specified input port's type (see PortType).

---

void set_inputs(inputs: String) 

Defines all input ports using a String formatted as a colon-separated list: id,type,name; (see add_input_port()).

---

void set_output_port_name(id: int, name: String) 

Renames the specified output port.

---

void set_output_port_type(id: int, type: int) 

Sets the specified output port's type (see PortType).

---

void set_outputs(outputs: String) 

Defines all output ports using a String formatted as a colon-separated list: id,type,name; (see add_output_port()).
# VisualShaderNodeIf

Inherits: VisualShaderNode < Resource < RefCounted < Object

Outputs a 3D vector based on the result of a floating-point comparison within the visual shader graph.

## Description

This visual shader node has six input ports:

- Port 1 and 2 provide the two floating-point numbers a and b that will be compared.
- Port 3 is the tolerance, which allows similar floating-point numbers to be considered equal.
- Ports 4, 5, and 6 are the possible outputs, returned if a == b, a > b, or a < b respectively.
# VisualShaderNodeInput

Inherits: VisualShaderNode < Resource < RefCounted < Object

Represents the input shader parameter within the visual shader graph.

## Description

Gives access to input variables (built-ins) available for the shader. See the shading reference for the list of available built-ins for each shader type (check Tutorials section for link).

## Tutorials

- Shading reference index

## Properties

String | input_name | "[None]"

## Methods

String | get_input_real_name() const

---

## Signals

input_type_changed() 

Emitted when input is changed via input_name.

---

## Property Descriptions

String input_name = "[None]" 

- void set_input_name(value: String)
- String get_input_name()

One of the several input constants in lower-case style like: "vertex" (VERTEX) or "point_size" (POINT_SIZE).

---

## Method Descriptions

String get_input_real_name() const 

Returns a translated name of the current constant in the Godot Shader Language. E.g. "ALBEDO" if the input_name equal to "albedo".
# VisualShaderNodeIntConstant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A scalar integer constant to be used within the visual shader graph.

## Description

Translated to int in the shader language.

## Properties

int | constant | 0

---

## Property Descriptions

int constant = 0 

- void set_constant(value: int)
- int get_constant()

An integer constant which represents a state of this node.
# VisualShaderNodeIntFunc

Inherits: VisualShaderNode < Resource < RefCounted < Object

A scalar integer function to be used within the visual shader graph.

## Description

Accept an integer scalar (x) to the input port and transform it according to function.

## Properties

Function | function | 2

---

## Enumerations

enum Function
Function FUNC_ABS = 0

Returns the absolute value of the parameter. Translates to abs(x) in the Godot Shader Language.

Function FUNC_NEGATE = 1

Negates the x using -(x).

Function FUNC_SIGN = 2

Extracts the sign of the parameter. Translates to sign(x) in the Godot Shader Language.

Function FUNC_BITWISE_NOT = 3

Returns the result of bitwise NOT operation on the integer. Translates to ~a in the Godot Shader Language.

Function FUNC_MAX = 4

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 2 

- void set_function(value: Function)
- Function get_function()

A function to be applied to the scalar.
# VisualShaderNodeIntOp

Inherits: VisualShaderNode < Resource < RefCounted < Object

An integer scalar operator to be used within the visual shader graph.

## Description

Applies operator to two integer inputs: a and b.

## Properties

Operator | operator | 0

---

## Enumerations

enum Operator
Operator OP_ADD = 0

Sums two numbers using a + b.

Operator OP_SUB = 1

Subtracts two numbers using a - b.

Operator OP_MUL = 2

Multiplies two numbers using a * b.

Operator OP_DIV = 3

Divides two numbers using a / b.

Operator OP_MOD = 4

Calculates the remainder of two numbers using a % b.

Operator OP_MAX = 5

Returns the greater of two numbers. Translates to max(a, b) in the Godot Shader Language.

Operator OP_MIN = 6

Returns the lesser of two numbers. Translates to max(a, b) in the Godot Shader Language.

Operator OP_BITWISE_AND = 7

Returns the result of bitwise AND operation on the integer. Translates to a & b in the Godot Shader Language.

Operator OP_BITWISE_OR = 8

Returns the result of bitwise OR operation for two integers. Translates to a | b in the Godot Shader Language.

Operator OP_BITWISE_XOR = 9

Returns the result of bitwise XOR operation for two integers. Translates to a ^ b in the Godot Shader Language.

Operator OP_BITWISE_LEFT_SHIFT = 10

Returns the result of bitwise left shift operation on the integer. Translates to a << b in the Godot Shader Language.

Operator OP_BITWISE_RIGHT_SHIFT = 11

Returns the result of bitwise right shift operation on the integer. Translates to a >> b in the Godot Shader Language.

Operator OP_ENUM_SIZE = 12

Represents the size of the Operator enum.

---

## Property Descriptions

Operator operator = 0 

- void set_operator(value: Operator)
- Operator get_operator()

An operator to be applied to the inputs.
# VisualShaderNodeIntParameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A visual shader node for shader parameter (uniform) of type int.

## Description

A VisualShaderNodeParameter of type int. Offers additional customization for range of accepted values.

## Properties

int | default_value | 0
bool | default_value_enabled | false
PackedStringArray | enum_names | PackedStringArray()
Hint | hint | 0
int | max | 100
int | min | 0
int | step | 1

---

## Enumerations

enum Hint
Hint HINT_NONE = 0

The parameter will not constrain its value.

Hint HINT_RANGE = 1

The parameter's value must be within the specified min/max range.

Hint HINT_RANGE_STEP = 2

The parameter's value must be within the specified range, with the given step between values.

Hint HINT_ENUM = 3

The parameter uses an enum to associate preset values to names in the editor.

Hint HINT_MAX = 4

Represents the size of the Hint enum.

---

## Property Descriptions

int default_value = 0 

- void set_default_value(value: int)
- int get_default_value()

Default value of this parameter, which will be used if not set externally. default_value_enabled must be enabled; defaults to 0 otherwise.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

If true, the node will have a custom default value.

---

PackedStringArray enum_names = PackedStringArray() 

- void set_enum_names(value: PackedStringArray)
- PackedStringArray get_enum_names()

The names used for the enum select in the editor. hint must be HINT_ENUM for this to take effect.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

Hint hint = 0 

- void set_hint(value: Hint)
- Hint get_hint()

Range hint of this node. Use it to customize valid parameter range.

---

int max = 100 

- void set_max(value: int)
- int get_max()

The maximum value this parameter can take. hint must be either HINT_RANGE or HINT_RANGE_STEP for this to take effect.

---

int min = 0 

- void set_min(value: int)
- int get_min()

The minimum value this parameter can take. hint must be either HINT_RANGE or HINT_RANGE_STEP for this to take effect.

---

int step = 1 

- void set_step(value: int)
- int get_step()

The step between parameter's values. Forces the parameter to be a multiple of the given value. hint must be HINT_RANGE_STEP for this to take effect.
# VisualShaderNodeIs

Inherits: VisualShaderNode < Resource < RefCounted < Object

A boolean comparison operator to be used within the visual shader graph.

## Description

Returns the boolean result of the comparison between INF or NaN and a scalar parameter.

## Properties

Function | function | 0

---

## Enumerations

enum Function
Function FUNC_IS_INF = 0

Comparison with INF (Infinity).

Function FUNC_IS_NAN = 1

Comparison with NaN (Not a Number; indicates invalid numeric results, such as division by zero).

Function FUNC_MAX = 2

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 0 

- void set_function(value: Function)
- Function get_function()

The comparison function.
# VisualShaderNodeLinearSceneDepth

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that returns the depth value of the DEPTH_TEXTURE node in a linear space.

## Description

This node can be used in fragment shaders.
# VisualShaderNodeMix

Inherits: VisualShaderNode < Resource < RefCounted < Object

Linearly interpolates between two values within the visual shader graph.

## Description

Translates to mix(a, b, weight) in the shader language.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_SCALAR = 0

A floating-point scalar.

OpType OP_TYPE_VECTOR_2D = 1

A 2D vector type.

OpType OP_TYPE_VECTOR_2D_SCALAR = 2

The a and b ports use a 2D vector type. The weight port uses a scalar type.

OpType OP_TYPE_VECTOR_3D = 3

A 3D vector type.

OpType OP_TYPE_VECTOR_3D_SCALAR = 4

The a and b ports use a 3D vector type. The weight port uses a scalar type.

OpType OP_TYPE_VECTOR_4D = 5

A 4D vector type.

OpType OP_TYPE_VECTOR_4D_SCALAR = 6

The a and b ports use a 4D vector type. The weight port uses a scalar type.

OpType OP_TYPE_MAX = 7

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.
# VisualShaderNodeMultiplyAdd

Inherits: VisualShaderNode < Resource < RefCounted < Object

Performs a fused multiply-add operation within the visual shader graph.

## Description

Uses three operands to compute (a * b + c) expression.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_SCALAR = 0

A floating-point scalar type.

OpType OP_TYPE_VECTOR_2D = 1

A 2D vector type.

OpType OP_TYPE_VECTOR_3D = 2

A 3D vector type.

OpType OP_TYPE_VECTOR_4D = 3

A 4D vector type.

OpType OP_TYPE_MAX = 4

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.
# VisualShaderNodeOuterProduct

Inherits: VisualShaderNode < Resource < RefCounted < Object

Calculates an outer product of two vectors within the visual shader graph.

## Description

OuterProduct treats the first parameter c as a column vector (matrix with one column) and the second parameter r as a row vector (matrix with one row) and does a linear algebraic matrix multiply c * r, yielding a matrix whose number of rows is the number of components in c and whose number of columns is the number of components in r.
# VisualShaderNodeOutput

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeParticleOutput

Represents the output shader parameters within the visual shader graph.

## Description

This visual shader node is present in all shader graphs in form of "Output" block with multiple output value ports.
# VisualShaderNodeParameter

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeBooleanParameter, VisualShaderNodeColorParameter, VisualShaderNodeFloatParameter, VisualShaderNodeIntParameter, VisualShaderNodeTextureParameter, VisualShaderNodeTransformParameter, VisualShaderNodeUIntParameter, VisualShaderNodeVec2Parameter, VisualShaderNodeVec3Parameter, VisualShaderNodeVec4Parameter

A base type for the parameters within the visual shader graph.

## Description

A parameter represents a variable in the shader which is set externally, i.e. from the ShaderMaterial. Parameters are exposed as properties in the ShaderMaterial and can be assigned from the Inspector or from a script.

## Properties

int | instance_index | 0
String | parameter_name | ""
Qualifier | qualifier | 0

---

## Enumerations

enum Qualifier
Qualifier QUAL_NONE = 0

The parameter will be tied to the ShaderMaterial using this shader.

Qualifier QUAL_GLOBAL = 1

The parameter will use a global value, defined in Project Settings.

Qualifier QUAL_INSTANCE = 2

The parameter will be tied to the node with attached ShaderMaterial using this shader.

Qualifier QUAL_INSTANCE_INDEX = 3

The parameter will be tied to the node with attached ShaderMaterial using this shader. Enables setting a instance_index property.

Qualifier QUAL_MAX = 4

Represents the size of the Qualifier enum.

---

## Property Descriptions

int instance_index = 0 

- void set_instance_index(value: int)
- int get_instance_index()

The index within 0-15 range, which is used to avoid clashes when shader used on multiple materials.

---

String parameter_name = "" 

- void set_parameter_name(value: String)
- String get_parameter_name()

Name of the parameter, by which it can be accessed through the ShaderMaterial properties.

---

Qualifier qualifier = 0 

- void set_qualifier(value: Qualifier)
- Qualifier get_qualifier()

Defines the scope of the parameter.
# VisualShaderNodeParameterRef

Inherits: VisualShaderNode < Resource < RefCounted < Object

A reference to an existing VisualShaderNodeParameter.

## Description

Creating a reference to a VisualShaderNodeParameter allows you to reuse this parameter in different shaders or shader stages easily.

## Properties

String | parameter_name | "[None]"

---

## Property Descriptions

String parameter_name = "[None]" 

- void set_parameter_name(value: String)
- String get_parameter_name()

The name of the parameter which this reference points to.
# VisualShaderNodeParticleAccelerator

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that accelerates particles.

## Description

Particle accelerator can be used in "process" step of particle shader. It will accelerate the particles. Connect it to the Velocity output port.

## Properties

Mode | mode | 0

---

## Enumerations

enum Mode
Mode MODE_LINEAR = 0

The particles will be accelerated based on their velocity.

Mode MODE_RADIAL = 1

The particles will be accelerated towards or away from the center.

Mode MODE_TANGENTIAL = 2

The particles will be accelerated tangentially to the radius vector from center to their position.

Mode MODE_MAX = 3

Represents the size of the Mode enum.

---

## Property Descriptions

Mode mode = 0 

- void set_mode(value: Mode)
- Mode get_mode()

Defines in what manner the particles will be accelerated.
# VisualShaderNodeParticleBoxEmitter

Inherits: VisualShaderNodeParticleEmitter < VisualShaderNode < Resource < RefCounted < Object

A visual shader node that makes particles emitted in a box shape.

## Description

VisualShaderNodeParticleEmitter that makes the particles emitted in box shape with the specified extents.
# VisualShaderNodeParticleConeVelocity

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that makes particles move in a cone shape.

## Description

This node can be used in "start" step of particle shader. It defines the initial velocity of the particles, making them move in cone shape starting from the center, with a given spread.
# VisualShaderNodeParticleEmit

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that forces to emit a particle from a sub-emitter.

## Description

This node internally calls emit_subparticle shader method. It will emit a particle from the configured sub-emitter and also allows to customize how its emitted. Requires a sub-emitter assigned to the particles node with this shader.

## Properties

EmitFlags | flags | 31

---

## Enumerations

enum EmitFlags
EmitFlags EMIT_FLAG_POSITION = 1

If enabled, the particle starts with the position defined by this node.

EmitFlags EMIT_FLAG_ROT_SCALE = 2

If enabled, the particle starts with the rotation and scale defined by this node.

EmitFlags EMIT_FLAG_VELOCITY = 4

If enabled,the particle starts with the velocity defined by this node.

EmitFlags EMIT_FLAG_COLOR = 8

If enabled, the particle starts with the color defined by this node.

EmitFlags EMIT_FLAG_CUSTOM = 16

If enabled, the particle starts with the CUSTOM data defined by this node.

---

## Property Descriptions

EmitFlags flags = 31 

- void set_flags(value: EmitFlags)
- EmitFlags get_flags()

Flags used to override the properties defined in the sub-emitter's process material.
# VisualShaderNodeParticleEmitter

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeParticleBoxEmitter, VisualShaderNodeParticleMeshEmitter, VisualShaderNodeParticleRingEmitter, VisualShaderNodeParticleSphereEmitter

A base class for particle emitters.

## Description

Particle emitter nodes can be used in "start" step of particle shaders and they define the starting position of the particles. Connect them to the Position output port.

## Properties

bool | mode_2d | false

---

## Property Descriptions

bool mode_2d = false 

- void set_mode_2d(value: bool)
- bool is_mode_2d()

If true, the result of this emitter is projected to 2D space. By default it is false and meant for use in 3D space.
# VisualShaderNodeParticleMeshEmitter

Inherits: VisualShaderNodeParticleEmitter < VisualShaderNode < Resource < RefCounted < Object

A visual shader node that makes particles emitted in a shape defined by a Mesh.

## Description

VisualShaderNodeParticleEmitter that makes the particles emitted in a shape of the assigned mesh. It will emit from the mesh's surfaces, either all or only the specified one.

## Properties

Mesh | mesh |
int | surface_index | 0
bool | use_all_surfaces | true

---

## Property Descriptions

Mesh mesh 

- void set_mesh(value: Mesh)
- Mesh get_mesh()

The Mesh that defines emission shape.

---

int surface_index = 0 

- void set_surface_index(value: int)
- int get_surface_index()

Index of the surface that emits particles. use_all_surfaces must be false for this to take effect.

---

bool use_all_surfaces = true 

- void set_use_all_surfaces(value: bool)
- bool is_use_all_surfaces()

If true, the particles will emit from all surfaces of the mesh.
# VisualShaderNodeParticleMultiplyByAxisAngle

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader helper node for multiplying position and rotation of particles.

## Description

This node helps to multiply a position input vector by rotation using specific axis. Intended to work with emitters.

## Properties

bool | degrees_mode | true

---

## Property Descriptions

bool degrees_mode = true 

- void set_degrees_mode(value: bool)
- bool is_degrees_mode()

If true, the angle will be interpreted in degrees instead of radians.
# VisualShaderNodeParticleOutput

Inherits: VisualShaderNodeOutput < VisualShaderNode < Resource < RefCounted < Object

Visual shader node that defines output values for particle emitting.

## Description

This node defines how particles are emitted. It allows to customize e.g. position and velocity. Available ports are different depending on which function this node is inside (start, process, collision) and whether custom data is enabled.
# VisualShaderNodeParticleRandomness

Inherits: VisualShaderNode < Resource < RefCounted < Object

Visual shader node for randomizing particle values.

## Description

Randomness node will output pseudo-random values of the given type based on the specified minimum and maximum values.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_SCALAR = 0

A floating-point scalar.

OpType OP_TYPE_VECTOR_2D = 1

A 2D vector type.

OpType OP_TYPE_VECTOR_3D = 2

A 3D vector type.

OpType OP_TYPE_VECTOR_4D = 3

A 4D vector type.

OpType OP_TYPE_MAX = 4

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.
# VisualShaderNodeParticleRingEmitter

Inherits: VisualShaderNodeParticleEmitter < VisualShaderNode < Resource < RefCounted < Object

A visual shader node that makes particles emitted in a ring shape.

## Description

VisualShaderNodeParticleEmitter that makes the particles emitted in ring shape with the specified inner and outer radii and height.
# VisualShaderNodeParticleSphereEmitter

Inherits: VisualShaderNodeParticleEmitter < VisualShaderNode < Resource < RefCounted < Object

A visual shader node that makes particles emitted in a sphere shape.

## Description

VisualShaderNodeParticleEmitter that makes the particles emitted in sphere shape with the specified inner and outer radii.
# VisualShaderNodeProximityFade

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node representing proximity fade effect.

## Description

The proximity fade effect fades out each pixel based on its distance to another object.
# VisualShaderNodeRandomRange

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that generates a pseudo-random scalar.

## Description

Random range node will output a pseudo-random scalar value in the specified range, based on the seed. The value is always the same for the given seed and range, so you should provide a changing input, e.g. by using time.
# VisualShaderNodeRemap

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node for remap function.

## Description

Remap will transform the input range into output range, e.g. you can change a 0..1 value to -2..2 etc. See @GlobalScope.remap() for more details.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_SCALAR = 0

A floating-point scalar type.

OpType OP_TYPE_VECTOR_2D = 1

A 2D vector type.

OpType OP_TYPE_VECTOR_2D_SCALAR = 2

The value port uses a 2D vector type, while the input min, input max, output min, and output max ports use a floating-point scalar type.

OpType OP_TYPE_VECTOR_3D = 3

A 3D vector type.

OpType OP_TYPE_VECTOR_3D_SCALAR = 4

The value port uses a 3D vector type, while the input min, input max, output min, and output max ports use a floating-point scalar type.

OpType OP_TYPE_VECTOR_4D = 5

A 4D vector type.

OpType OP_TYPE_VECTOR_4D_SCALAR = 6

The value port uses a 4D vector type, while the input min, input max, output min, and output max ports use a floating-point scalar type.

OpType OP_TYPE_MAX = 7

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# VisualShaderNodeReroute

Inherits: VisualShaderNode < Resource < RefCounted < Object

A node that allows rerouting a connection within the visual shader graph.

## Description

Automatically adapts its port type to the type of the incoming connection and ensures valid connections.

## Methods

PortType | get_port_type() const

---

## Method Descriptions

PortType get_port_type() const 

Returns the port type of the reroute node.
# VisualShaderNodeResizableBase

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeCurveTexture, VisualShaderNodeCurveXYZTexture, VisualShaderNodeFrame, VisualShaderNodeGroupBase

Base class for resizable nodes in a visual shader graph.

## Description

Resizable nodes have a handle that allows the user to adjust their size as needed.

## Properties

Vector2 | size | Vector2(0, 0)

---

## Property Descriptions

Vector2 size = Vector2(0, 0) 

- void set_size(value: Vector2)
- Vector2 get_size()

The size of the node in the visual shader graph.
# VisualShaderNodeRotationByAxis

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that modifies the rotation of the object using a rotation matrix.

## Description

RotationByAxis node will transform the vertices of a mesh with specified axis and angle in radians. It can be used to rotate an object in an arbitrary axis.
# VisualShaderNodeSample3D

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeTexture2DArray, VisualShaderNodeTexture3D

A base node for nodes which samples 3D textures in the visual shader graph.

## Description

A virtual class, use the descendants instead.

## Properties

Source | source | 0

---

## Enumerations

enum Source
Source SOURCE_TEXTURE = 0

Creates internal uniform and provides a way to assign it within node.

Source SOURCE_PORT = 1

Use the uniform texture from sampler port.

Source SOURCE_MAX = 2

Represents the size of the Source enum.

---

## Property Descriptions

Source source = 0 

- void set_source(value: Source)
- Source get_source()

An input source type.
# VisualShaderNodeScreenNormalWorldSpace

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that unpacks the screen normal texture in World Space.

## Description

The ScreenNormalWorldSpace node allows to create outline effects.
# VisualShaderNodeScreenUVToSDF

Inherits: VisualShaderNode < Resource < RefCounted < Object

A function to convert screen UV to an SDF (signed-distance field), to be used within the visual shader graph.

## Description

Translates to screen_uv_to_sdf(uv) in the shader language. If the UV port isn't connected, SCREEN_UV is used instead.
# VisualShaderNodeSDFRaymarch

Inherits: VisualShaderNode < Resource < RefCounted < Object

SDF raymarching algorithm to be used within the visual shader graph.

## Description

Casts a ray against the screen SDF (signed-distance field) and returns the distance travelled.
# VisualShaderNodeSDFToScreenUV

Inherits: VisualShaderNode < Resource < RefCounted < Object

A function to convert an SDF (signed-distance field) to screen UV, to be used within the visual shader graph.

## Description

Translates to sdf_to_screen_uv(sdf_pos) in the shader language.
# VisualShaderNodeSmoothStep

Inherits: VisualShaderNode < Resource < RefCounted < Object

Calculates a SmoothStep function within the visual shader graph.

## Description

Translates to smoothstep(edge0, edge1, x) in the shader language.

Returns 0.0 if x is smaller than edge0 and 1.0 if x is larger than edge1. Otherwise, the return value is interpolated between 0.0 and 1.0 using Hermite polynomials.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_SCALAR = 0

A floating-point scalar type.

OpType OP_TYPE_VECTOR_2D = 1

A 2D vector type.

OpType OP_TYPE_VECTOR_2D_SCALAR = 2

The x port uses a 2D vector type. The first two ports use a floating-point scalar type.

OpType OP_TYPE_VECTOR_3D = 3

A 3D vector type.

OpType OP_TYPE_VECTOR_3D_SCALAR = 4

The x port uses a 3D vector type. The first two ports use a floating-point scalar type.

OpType OP_TYPE_VECTOR_4D = 5

A 4D vector type.

OpType OP_TYPE_VECTOR_4D_SCALAR = 6

The a and b ports use a 4D vector type. The weight port uses a scalar type.

OpType OP_TYPE_MAX = 7

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.
# VisualShaderNodeStep

Inherits: VisualShaderNode < Resource < RefCounted < Object

Calculates a Step function within the visual shader graph.

## Description

Translates to step(edge, x) in the shader language.

Returns 0.0 if x is smaller than edge and 1.0 otherwise.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_SCALAR = 0

A floating-point scalar type.

OpType OP_TYPE_VECTOR_2D = 1

A 2D vector type.

OpType OP_TYPE_VECTOR_2D_SCALAR = 2

The x port uses a 2D vector type, while the edge port uses a floating-point scalar type.

OpType OP_TYPE_VECTOR_3D = 3

A 3D vector type.

OpType OP_TYPE_VECTOR_3D_SCALAR = 4

The x port uses a 3D vector type, while the edge port uses a floating-point scalar type.

OpType OP_TYPE_VECTOR_4D = 5

A 4D vector type.

OpType OP_TYPE_VECTOR_4D_SCALAR = 6

The a and b ports use a 4D vector type. The weight port uses a scalar type.

OpType OP_TYPE_MAX = 7

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.
# VisualShaderNodeSwitch

Inherits: VisualShaderNode < Resource < RefCounted < Object

A selector function for use within the visual shader graph.

## Description

Returns an associated value of the op_type type if the provided boolean value is true or false.

## Properties

OpType | op_type | 0

---

## Enumerations

enum OpType
OpType OP_TYPE_FLOAT = 0

A floating-point scalar.

OpType OP_TYPE_INT = 1

An integer scalar.

OpType OP_TYPE_UINT = 2

An unsigned integer scalar.

OpType OP_TYPE_VECTOR_2D = 3

A 2D vector type.

OpType OP_TYPE_VECTOR_3D = 4

A 3D vector type.

OpType OP_TYPE_VECTOR_4D = 5

A 4D vector type.

OpType OP_TYPE_BOOLEAN = 6

A boolean type.

OpType OP_TYPE_TRANSFORM = 7

A transform type.

OpType OP_TYPE_MAX = 8

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 0 

- void set_op_type(value: OpType)
- OpType get_op_type()

A type of operands and returned value.
# VisualShaderNodeTexture

Inherits: VisualShaderNode < Resource < RefCounted < Object

Performs a 2D texture lookup within the visual shader graph.

## Description

Performs a lookup operation on the provided texture, with support for multiple texture sources to choose from.

## Properties

Source | source | 0
Texture2D | texture |
TextureType | texture_type | 0

---

## Enumerations

enum Source
Source SOURCE_TEXTURE = 0

Use the texture given as an argument for this function.

Source SOURCE_SCREEN = 1

Use the current viewport's texture as the source.

Source SOURCE_2D_TEXTURE = 2

Use the texture from this shader's texture built-in (e.g. a texture of a Sprite2D).

Source SOURCE_2D_NORMAL = 3

Use the texture from this shader's normal map built-in.

Source SOURCE_DEPTH = 4

Use the depth texture captured during the depth prepass. Only available when the depth prepass is used (i.e. in spatial shaders and in the forward_plus or gl_compatibility renderers).

Source SOURCE_PORT = 5

Use the texture provided in the input port for this function.

Source SOURCE_3D_NORMAL = 6

Use the normal buffer captured during the depth prepass. Only available when the normal-roughness buffer is available (i.e. in spatial shaders and in the forward_plus renderer).

Source SOURCE_ROUGHNESS = 7

Use the roughness buffer captured during the depth prepass. Only available when the normal-roughness buffer is available (i.e. in spatial shaders and in the forward_plus renderer).

Source SOURCE_MAX = 8

Represents the size of the Source enum.

---

enum TextureType
TextureType TYPE_DATA = 0

No hints are added to the uniform declaration.

TextureType TYPE_COLOR = 1

Adds source_color as hint to the uniform declaration for proper conversion from nonlinear sRGB encoding to linear encoding.

TextureType TYPE_NORMAL_MAP = 2

Adds hint_normal as hint to the uniform declaration, which internally converts the texture for proper usage as normal map.

TextureType TYPE_MAX = 3

Represents the size of the TextureType enum.

---

## Property Descriptions

Source source = 0 

- void set_source(value: Source)
- Source get_source()

Determines the source for the lookup.

---

Texture2D texture 

- void set_texture(value: Texture2D)
- Texture2D get_texture()

The source texture, if needed for the selected source.

---

TextureType texture_type = 0 

- void set_texture_type(value: TextureType)
- TextureType get_texture_type()

Specifies the type of the texture if source is set to SOURCE_TEXTURE.
# VisualShaderNodeTexture2DArray

Inherits: VisualShaderNodeSample3D < VisualShaderNode < Resource < RefCounted < Object

A 2D texture uniform array to be used within the visual shader graph.

## Description

Translated to uniform sampler2DArray in the shader language.

## Properties

TextureLayered | texture_array

---

## Property Descriptions

TextureLayered texture_array 

- void set_texture_array(value: TextureLayered)
- TextureLayered get_texture_array()

A source texture array. Used if VisualShaderNodeSample3D.source is set to VisualShaderNodeSample3D.SOURCE_TEXTURE.
# VisualShaderNodeTexture2DArrayParameter

Inherits: VisualShaderNodeTextureParameter < VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A visual shader node for shader parameter (uniform) of type Texture2DArray.

## Description

This parameter allows to provide a collection of textures for the shader. You can use VisualShaderNodeTexture2DArray to extract the textures from array.
# VisualShaderNodeTexture2DParameter

Inherits: VisualShaderNodeTextureParameter < VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

Provides a 2D texture parameter within the visual shader graph.

## Description

Translated to uniform sampler2D in the shader language.
# VisualShaderNodeTexture3D

Inherits: VisualShaderNodeSample3D < VisualShaderNode < Resource < RefCounted < Object

Performs a 3D texture lookup within the visual shader graph.

## Description

Performs a lookup operation on the provided texture, with support for multiple texture sources to choose from.

## Properties

Texture3D | texture

---

## Property Descriptions

Texture3D texture 

- void set_texture(value: Texture3D)
- Texture3D get_texture()

A source texture. Used if VisualShaderNodeSample3D.source is set to VisualShaderNodeSample3D.SOURCE_TEXTURE.
# VisualShaderNodeTexture3DParameter

Inherits: VisualShaderNodeTextureParameter < VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

Provides a 3D texture parameter within the visual shader graph.

## Description

Translated to uniform sampler3D in the shader language.
# VisualShaderNodeTextureParameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeCubemapParameter, VisualShaderNodeTexture2DArrayParameter, VisualShaderNodeTexture2DParameter, VisualShaderNodeTexture3DParameter, VisualShaderNodeTextureParameterTriplanar

Performs a uniform texture lookup within the visual shader graph.

## Description

Performs a lookup operation on the texture provided as a uniform for the shader.

## Properties

ColorDefault | color_default | 0
TextureFilter | texture_filter | 0
TextureRepeat | texture_repeat | 0
TextureSource | texture_source | 0
TextureType | texture_type | 0

---

## Enumerations

enum TextureType
TextureType TYPE_DATA = 0

No hints are added to the uniform declaration.

TextureType TYPE_COLOR = 1

Adds source_color as hint to the uniform declaration for proper conversion from nonlinear sRGB encoding to linear encoding.

TextureType TYPE_NORMAL_MAP = 2

Adds hint_normal as hint to the uniform declaration, which internally converts the texture for proper usage as normal map.

TextureType TYPE_ANISOTROPY = 3

Adds hint_anisotropy as hint to the uniform declaration to use for a flowmap.

TextureType TYPE_MAX = 4

Represents the size of the TextureType enum.

---

enum ColorDefault
ColorDefault COLOR_DEFAULT_WHITE = 0

Defaults to fully opaque white color.

ColorDefault COLOR_DEFAULT_BLACK = 1

Defaults to fully opaque black color.

ColorDefault COLOR_DEFAULT_TRANSPARENT = 2

Defaults to fully transparent black color.

ColorDefault COLOR_DEFAULT_MAX = 3

Represents the size of the ColorDefault enum.

---

enum TextureFilter
TextureFilter FILTER_DEFAULT = 0

Sample the texture using the filter determined by the node this shader is attached to.

TextureFilter FILTER_NEAREST = 1

The texture filter reads from the nearest pixel only. This makes the texture look pixelated from up close, and grainy from a distance (due to mipmaps not being sampled).

TextureFilter FILTER_LINEAR = 2

The texture filter blends between the nearest 4 pixels. This makes the texture look smooth from up close, and grainy from a distance (due to mipmaps not being sampled).

TextureFilter FILTER_NEAREST_MIPMAP = 3

The texture filter reads from the nearest pixel and blends between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look pixelated from up close, and smooth from a distance.

Use this for non-pixel art textures that may be viewed at a low scale (e.g. due to Camera2D zoom or sprite scaling), as mipmaps are important to smooth out pixels that are smaller than on-screen pixels.

TextureFilter FILTER_LINEAR_MIPMAP = 4

The texture filter blends between the nearest 4 pixels and between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look smooth from up close, and smooth from a distance.

Use this for non-pixel art textures that may be viewed at a low scale (e.g. due to Camera2D zoom or sprite scaling), as mipmaps are important to smooth out pixels that are smaller than on-screen pixels.

TextureFilter FILTER_NEAREST_MIPMAP_ANISOTROPIC = 5

The texture filter reads from the nearest pixel and blends between 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true) based on the angle between the surface and the camera view. This makes the texture look pixelated from up close, and smooth from a distance. Anisotropic filtering improves texture quality on surfaces that are almost in line with the camera, but is slightly slower. The anisotropic filtering level can be changed by adjusting ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

Note: This texture filter is rarely useful in 2D projects. FILTER_NEAREST_MIPMAP is usually more appropriate in this case.

TextureFilter FILTER_LINEAR_MIPMAP_ANISOTROPIC = 6

The texture filter blends between the nearest 4 pixels and blends between 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true) based on the angle between the surface and the camera view. This makes the texture look smooth from up close, and smooth from a distance. Anisotropic filtering improves texture quality on surfaces that are almost in line with the camera, but is slightly slower. The anisotropic filtering level can be changed by adjusting ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

Note: This texture filter is rarely useful in 2D projects. FILTER_LINEAR_MIPMAP is usually more appropriate in this case.

TextureFilter FILTER_MAX = 7

Represents the size of the TextureFilter enum.

---

enum TextureRepeat
TextureRepeat REPEAT_DEFAULT = 0

Sample the texture using the repeat mode determined by the node this shader is attached to.

TextureRepeat REPEAT_ENABLED = 1

Texture will repeat normally.

TextureRepeat REPEAT_DISABLED = 2

Texture will not repeat.

TextureRepeat REPEAT_MAX = 3

Represents the size of the TextureRepeat enum.

---

enum TextureSource
TextureSource SOURCE_NONE = 0

The texture source is not specified in the shader.

TextureSource SOURCE_SCREEN = 1

The texture source is the screen texture which captures all opaque objects drawn this frame.

TextureSource SOURCE_DEPTH = 2

The texture source is the depth texture from the depth prepass.

TextureSource SOURCE_NORMAL_ROUGHNESS = 3

The texture source is the normal-roughness buffer from the depth prepass.

TextureSource SOURCE_MAX = 4

Represents the size of the TextureSource enum.

---

## Property Descriptions

ColorDefault color_default = 0 

- void set_color_default(value: ColorDefault)
- ColorDefault get_color_default()

Sets the default color if no texture is assigned to the uniform.

---

TextureFilter texture_filter = 0 

- void set_texture_filter(value: TextureFilter)
- TextureFilter get_texture_filter()

Sets the texture filtering mode.

---

TextureRepeat texture_repeat = 0 

- void set_texture_repeat(value: TextureRepeat)
- TextureRepeat get_texture_repeat()

Sets the texture repeating mode.

---

TextureSource texture_source = 0 

- void set_texture_source(value: TextureSource)
- TextureSource get_texture_source()

Sets the texture source mode. Used for reading from the screen, depth, or normal_roughness texture.

---

TextureType texture_type = 0 

- void set_texture_type(value: TextureType)
- TextureType get_texture_type()

Defines the type of data provided by the source texture.
# VisualShaderNodeTextureParameterTriplanar

Inherits: VisualShaderNodeTextureParameter < VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

Performs a uniform texture lookup with triplanar within the visual shader graph.

## Description

Performs a lookup operation on the texture provided as a uniform for the shader, with support for triplanar mapping.
# VisualShaderNodeTextureSDF

Inherits: VisualShaderNode < Resource < RefCounted < Object

Performs an SDF (signed-distance field) texture lookup within the visual shader graph.

## Description

Translates to texture_sdf(sdf_pos) in the shader language.
# VisualShaderNodeTextureSDFNormal

Inherits: VisualShaderNode < Resource < RefCounted < Object

Performs an SDF (signed-distance field) normal texture lookup within the visual shader graph.

## Description

Translates to texture_sdf_normal(sdf_pos) in the shader language.
# VisualShaderNodeTransformCompose

Inherits: VisualShaderNode < Resource < RefCounted < Object

Composes a Transform3D from four Vector3s within the visual shader graph.

## Description

Creates a 4×4 transform matrix using four vectors of type vec3. Each vector is one row in the matrix and the last column is a vec4(0, 0, 0, 1).
# VisualShaderNodeTransformConstant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A Transform3D constant for use within the visual shader graph.

## Description

A constant Transform3D, which can be used as an input node.

## Properties

Transform3D | constant | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)

---

## Property Descriptions

Transform3D constant = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_constant(value: Transform3D)
- Transform3D get_constant()

A Transform3D constant which represents the state of this node.
# VisualShaderNodeTransformDecompose

Inherits: VisualShaderNode < Resource < RefCounted < Object

Decomposes a Transform3D into four Vector3s within the visual shader graph.

## Description

Takes a 4×4 transform matrix and decomposes it into four vec3 values, one from each row of the matrix.
# VisualShaderNodeTransformFunc

Inherits: VisualShaderNode < Resource < RefCounted < Object

Computes a Transform3D function within the visual shader graph.

## Description

Computes an inverse or transpose function on the provided Transform3D.

## Properties

Function | function | 0

---

## Enumerations

enum Function
Function FUNC_INVERSE = 0

Perform the inverse operation on the Transform3D matrix.

Function FUNC_TRANSPOSE = 1

Perform the transpose operation on the Transform3D matrix.

Function FUNC_MAX = 2

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 0 

- void set_function(value: Function)
- Function get_function()

The function to be computed.
# VisualShaderNodeTransformOp

Inherits: VisualShaderNode < Resource < RefCounted < Object

A Transform3D operator to be used within the visual shader graph.

## Description

Applies operator to two transform (4×4 matrices) inputs.

## Properties

Operator | operator | 0

---

## Enumerations

enum Operator
Operator OP_AxB = 0

Multiplies transform a by the transform b.

Operator OP_BxA = 1

Multiplies transform b by the transform a.

Operator OP_AxB_COMP = 2

Performs a component-wise multiplication of transform a by the transform b.

Operator OP_BxA_COMP = 3

Performs a component-wise multiplication of transform b by the transform a.

Operator OP_ADD = 4

Adds two transforms.

Operator OP_A_MINUS_B = 5

Subtracts the transform a from the transform b.

Operator OP_B_MINUS_A = 6

Subtracts the transform b from the transform a.

Operator OP_A_DIV_B = 7

Divides the transform a by the transform b.

Operator OP_B_DIV_A = 8

Divides the transform b by the transform a.

Operator OP_MAX = 9

Represents the size of the Operator enum.

---

## Property Descriptions

Operator operator = 0 

- void set_operator(value: Operator)
- Operator get_operator()

The type of the operation to be performed on the transforms.
# VisualShaderNodeTransformParameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A Transform3D parameter for use within the visual shader graph.

## Description

Translated to uniform mat4 in the shader language.

## Properties

Transform3D | default_value | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)
bool | default_value_enabled | false

---

## Property Descriptions

Transform3D default_value = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_default_value(value: Transform3D)
- Transform3D get_default_value()

A default value to be assigned within the shader.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

Enables usage of the default_value.
# VisualShaderNodeTransformVecMult

Inherits: VisualShaderNode < Resource < RefCounted < Object

Multiplies a Transform3D and a Vector3 within the visual shader graph.

## Description

A multiplication operation on a transform (4×4 matrix) and a vector, with support for different multiplication operators.

## Properties

Operator | operator | 0

---

## Enumerations

enum Operator
Operator OP_AxB = 0

Multiplies transform a by the vector b.

Operator OP_BxA = 1

Multiplies vector b by the transform a.

Operator OP_3x3_AxB = 2

Multiplies transform a by the vector b, skipping the last row and column of the transform.

Operator OP_3x3_BxA = 3

Multiplies vector b by the transform a, skipping the last row and column of the transform.

Operator OP_MAX = 4

Represents the size of the Operator enum.

---

## Property Descriptions

Operator operator = 0 

- void set_operator(value: Operator)
- Operator get_operator()

The multiplication type to be performed.
# VisualShaderNodeUIntConstant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

An unsigned scalar integer constant to be used within the visual shader graph.

## Description

Translated to uint in the shader language.

## Properties

int | constant | 0

---

## Property Descriptions

int constant = 0 

- void set_constant(value: int)
- int get_constant()

An unsigned integer constant which represents a state of this node.
# VisualShaderNodeUIntFunc

Inherits: VisualShaderNode < Resource < RefCounted < Object

An unsigned scalar integer function to be used within the visual shader graph.

## Description

Accept an unsigned integer scalar (x) to the input port and transform it according to function.

## Properties

Function | function | 0

---

## Enumerations

enum Function
Function FUNC_NEGATE = 0

Negates the x using -(x).

Function FUNC_BITWISE_NOT = 1

Returns the result of bitwise NOT operation on the integer. Translates to ~a in the Godot Shader Language.

Function FUNC_MAX = 2

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 0 

- void set_function(value: Function)
- Function get_function()

A function to be applied to the scalar.
# VisualShaderNodeUIntOp

Inherits: VisualShaderNode < Resource < RefCounted < Object

An unsigned integer scalar operator to be used within the visual shader graph.

## Description

Applies operator to two unsigned integer inputs: a and b.

## Properties

Operator | operator | 0

---

## Enumerations

enum Operator
Operator OP_ADD = 0

Sums two numbers using a + b.

Operator OP_SUB = 1

Subtracts two numbers using a - b.

Operator OP_MUL = 2

Multiplies two numbers using a * b.

Operator OP_DIV = 3

Divides two numbers using a / b.

Operator OP_MOD = 4

Calculates the remainder of two numbers using a % b.

Operator OP_MAX = 5

Returns the greater of two numbers. Translates to max(a, b) in the Godot Shader Language.

Operator OP_MIN = 6

Returns the lesser of two numbers. Translates to max(a, b) in the Godot Shader Language.

Operator OP_BITWISE_AND = 7

Returns the result of bitwise AND operation on the integer. Translates to a & b in the Godot Shader Language.

Operator OP_BITWISE_OR = 8

Returns the result of bitwise OR operation for two integers. Translates to a | b in the Godot Shader Language.

Operator OP_BITWISE_XOR = 9

Returns the result of bitwise XOR operation for two integers. Translates to a ^ b in the Godot Shader Language.

Operator OP_BITWISE_LEFT_SHIFT = 10

Returns the result of bitwise left shift operation on the integer. Translates to a << b in the Godot Shader Language.

Operator OP_BITWISE_RIGHT_SHIFT = 11

Returns the result of bitwise right shift operation on the integer. Translates to a >> b in the Godot Shader Language.

Operator OP_ENUM_SIZE = 12

Represents the size of the Operator enum.

---

## Property Descriptions

Operator operator = 0 

- void set_operator(value: Operator)
- Operator get_operator()

An operator to be applied to the inputs.
# VisualShaderNodeUIntParameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A visual shader node for shader parameter (uniform) of type unsigned int.

## Description

A VisualShaderNodeParameter of type unsigned int. Offers additional customization for range of accepted values.

## Properties

int | default_value | 0
bool | default_value_enabled | false

---

## Property Descriptions

int default_value = 0 

- void set_default_value(value: int)
- int get_default_value()

Default value of this parameter, which will be used if not set externally. default_value_enabled must be enabled; defaults to 0 otherwise.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

If true, the node will have a custom default value.
# VisualShaderNodeUVFunc

Inherits: VisualShaderNode < Resource < RefCounted < Object

Contains functions to modify texture coordinates (uv) to be used within the visual shader graph.

## Description

UV functions are similar to Vector2 functions, but the input port of this node uses the shader's UV value by default.

## Properties

Function | function | 0

---

## Enumerations

enum Function
Function FUNC_PANNING = 0

Translates uv by using scale and offset values using the following formula: uv = uv + offset * scale. uv port is connected to UV built-in by default.

Function FUNC_SCALING = 1

Scales uv by using scale and pivot values using the following formula: uv = (uv - pivot) * scale + pivot. uv port is connected to UV built-in by default.

Function FUNC_MAX = 2

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 0 

- void set_function(value: Function)
- Function get_function()

A function to be applied to the texture coordinates.
# VisualShaderNodeUVPolarCoord

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that modifies the texture UV using polar coordinates.

## Description

UV polar coord node will transform UV values into polar coordinates, with specified scale, zoom strength and repeat parameters. It can be used to create various swirl distortions.
# VisualShaderNodeVarying

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeVaryingGetter, VisualShaderNodeVaryingSetter

A visual shader node that represents a "varying" shader value.

## Description

Varying values are shader variables that can be passed between shader functions, e.g. from Vertex shader to Fragment shader.

## Properties

String | varying_name | "[None]"
VaryingType | varying_type | 0

---

## Property Descriptions

String varying_name = "[None]" 

- void set_varying_name(value: String)
- String get_varying_name()

Name of the variable. Must be unique.

---

VaryingType varying_type = 0 

- void set_varying_type(value: VaryingType)
- VaryingType get_varying_type()

Type of the variable. Determines where the variable can be accessed.
# VisualShaderNodeVaryingGetter

Inherits: VisualShaderNodeVarying < VisualShaderNode < Resource < RefCounted < Object

A visual shader node that gets a value of a varying.

## Description

Outputs a value of a varying defined in the shader. You need to first create a varying that can be used in the given function, e.g. varying getter in Fragment shader requires a varying with mode set to VisualShader.VARYING_MODE_VERTEX_TO_FRAG_LIGHT.
# VisualShaderNodeVaryingSetter

Inherits: VisualShaderNodeVarying < VisualShaderNode < Resource < RefCounted < Object

A visual shader node that sets a value of a varying.

## Description

Inputs a value to a varying defined in the shader. You need to first create a varying that can be used in the given function, e.g. varying setter in Fragment shader requires a varying with mode set to VisualShader.VARYING_MODE_FRAG_TO_LIGHT.
# VisualShaderNodeVec2Constant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A Vector2 constant to be used within the visual shader graph.

## Description

A constant Vector2, which can be used as an input node.

## Properties

Vector2 | constant | Vector2(0, 0)

---

## Property Descriptions

Vector2 constant = Vector2(0, 0) 

- void set_constant(value: Vector2)
- Vector2 get_constant()

A Vector2 constant which represents the state of this node.
# VisualShaderNodeVec2Parameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A Vector2 parameter to be used within the visual shader graph.

## Description

Translated to uniform vec2 in the shader language.

## Properties

Vector2 | default_value | Vector2(0, 0)
bool | default_value_enabled | false

---

## Property Descriptions

Vector2 default_value = Vector2(0, 0) 

- void set_default_value(value: Vector2)
- Vector2 get_default_value()

A default value to be assigned within the shader.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

Enables usage of the default_value.
# VisualShaderNodeVec3Constant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A Vector3 constant to be used within the visual shader graph.

## Description

A constant Vector3, which can be used as an input node.

## Properties

Vector3 | constant | Vector3(0, 0, 0)

---

## Property Descriptions

Vector3 constant = Vector3(0, 0, 0) 

- void set_constant(value: Vector3)
- Vector3 get_constant()

A Vector3 constant which represents the state of this node.
# VisualShaderNodeVec3Parameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A Vector3 parameter to be used within the visual shader graph.

## Description

Translated to uniform vec3 in the shader language.

## Properties

Vector3 | default_value | Vector3(0, 0, 0)
bool | default_value_enabled | false

---

## Property Descriptions

Vector3 default_value = Vector3(0, 0, 0) 

- void set_default_value(value: Vector3)
- Vector3 get_default_value()

A default value to be assigned within the shader.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

Enables usage of the default_value.
# VisualShaderNodeVec4Constant

Inherits: VisualShaderNodeConstant < VisualShaderNode < Resource < RefCounted < Object

A 4D vector constant to be used within the visual shader graph.

## Description

A constant 4D vector, which can be used as an input node.

## Properties

Quaternion | constant | Quaternion(0, 0, 0, 1)

---

## Property Descriptions

Quaternion constant = Quaternion(0, 0, 0, 1) 

- void set_constant(value: Quaternion)
- Quaternion get_constant()

A 4D vector (represented as a Quaternion) constant which represents the state of this node.
# VisualShaderNodeVec4Parameter

Inherits: VisualShaderNodeParameter < VisualShaderNode < Resource < RefCounted < Object

A 4D vector parameter to be used within the visual shader graph.

## Description

Translated to uniform vec4 in the shader language.

## Properties

Vector4 | default_value | Vector4(0, 0, 0, 0)
bool | default_value_enabled | false

---

## Property Descriptions

Vector4 default_value = Vector4(0, 0, 0, 0) 

- void set_default_value(value: Vector4)
- Vector4 get_default_value()

A default value to be assigned within the shader.

---

bool default_value_enabled = false 

- void set_default_value_enabled(value: bool)
- bool is_default_value_enabled()

Enables usage of the default_value.
# VisualShaderNodeVectorBase

Inherits: VisualShaderNode < Resource < RefCounted < Object

Inherited By: VisualShaderNodeFaceForward, VisualShaderNodeVectorCompose, VisualShaderNodeVectorDecompose, VisualShaderNodeVectorDistance, VisualShaderNodeVectorFunc, VisualShaderNodeVectorLen, VisualShaderNodeVectorOp, VisualShaderNodeVectorRefract

A base type for the nodes that perform vector operations within the visual shader graph.

## Description

This is an abstract class. See the derived types for descriptions of the possible operations.

## Properties

OpType | op_type | 1

---

## Enumerations

enum OpType
OpType OP_TYPE_VECTOR_2D = 0

A 2D vector type.

OpType OP_TYPE_VECTOR_3D = 1

A 3D vector type.

OpType OP_TYPE_VECTOR_4D = 2

A 4D vector type.

OpType OP_TYPE_MAX = 3

Represents the size of the OpType enum.

---

## Property Descriptions

OpType op_type = 1 

- void set_op_type(value: OpType)
- OpType get_op_type()

A vector type that this operation is performed on.
# VisualShaderNodeVectorCompose

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

Composes a Vector2, Vector3 or 4D vector (represented as a Quaternion) from scalars within the visual shader graph.

## Description

Creates a vec2, vec3 or vec4 using scalar values that can be provided from separate inputs.
# VisualShaderNodeVectorDecompose

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

Decomposes a Vector2, Vector3 or 4D vector (represented as a Quaternion) into scalars within the visual shader graph.

## Description

Takes a vec2, vec3 or vec4 and decomposes it into scalar values that can be used as separate outputs.
# VisualShaderNodeVectorDistance

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

Returns the distance between two points. To be used within the visual shader graph.

## Description

Calculates distance from point represented by vector p0 to vector p1.

Translated to distance(p0, p1) in the shader language.
# VisualShaderNodeVectorFunc

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

A vector function to be used within the visual shader graph.

## Description

A visual shader node able to perform different functions using vectors.

## Properties

Function | function | 0

---

## Enumerations

enum Function
Function FUNC_NORMALIZE = 0

Normalizes the vector so that it has a length of 1 but points in the same direction.

Function FUNC_SATURATE = 1

Clamps the value between 0.0 and 1.0.

Function FUNC_NEGATE = 2

Returns the opposite value of the parameter.

Function FUNC_RECIPROCAL = 3

Returns 1/vector.

Function FUNC_ABS = 4

Returns the absolute value of the parameter.

Function FUNC_ACOS = 5

Returns the arc-cosine of the parameter.

Function FUNC_ACOSH = 6

Returns the inverse hyperbolic cosine of the parameter.

Function FUNC_ASIN = 7

Returns the arc-sine of the parameter.

Function FUNC_ASINH = 8

Returns the inverse hyperbolic sine of the parameter.

Function FUNC_ATAN = 9

Returns the arc-tangent of the parameter.

Function FUNC_ATANH = 10

Returns the inverse hyperbolic tangent of the parameter.

Function FUNC_CEIL = 11

Finds the nearest integer that is greater than or equal to the parameter.

Function FUNC_COS = 12

Returns the cosine of the parameter.

Function FUNC_COSH = 13

Returns the hyperbolic cosine of the parameter.

Function FUNC_DEGREES = 14

Converts a quantity in radians to degrees.

Function FUNC_EXP = 15

Base-e Exponential.

Function FUNC_EXP2 = 16

Base-2 Exponential.

Function FUNC_FLOOR = 17

Finds the nearest integer less than or equal to the parameter.

Function FUNC_FRACT = 18

Computes the fractional part of the argument.

Function FUNC_INVERSE_SQRT = 19

Returns the inverse of the square root of the parameter.

Function FUNC_LOG = 20

Natural logarithm.

Function FUNC_LOG2 = 21

Base-2 logarithm.

Function FUNC_RADIANS = 22

Converts a quantity in degrees to radians.

Function FUNC_ROUND = 23

Finds the nearest integer to the parameter.

Function FUNC_ROUNDEVEN = 24

Finds the nearest even integer to the parameter.

Function FUNC_SIGN = 25

Extracts the sign of the parameter, i.e. returns -1 if the parameter is negative, 1 if it's positive and 0 otherwise.

Function FUNC_SIN = 26

Returns the sine of the parameter.

Function FUNC_SINH = 27

Returns the hyperbolic sine of the parameter.

Function FUNC_SQRT = 28

Returns the square root of the parameter.

Function FUNC_TAN = 29

Returns the tangent of the parameter.

Function FUNC_TANH = 30

Returns the hyperbolic tangent of the parameter.

Function FUNC_TRUNC = 31

Returns a value equal to the nearest integer to the parameter whose absolute value is not larger than the absolute value of the parameter.

Function FUNC_ONEMINUS = 32

Returns 1.0 - vector.

Function FUNC_MAX = 33

Represents the size of the Function enum.

---

## Property Descriptions

Function function = 0 

- void set_function(value: Function)
- Function get_function()

The function to be performed.
# VisualShaderNodeVectorLen

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

Returns the length of a Vector3 within the visual shader graph.

## Description

Translated to length(p0) in the shader language.
# VisualShaderNodeVectorOp

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

A vector operator to be used within the visual shader graph.

## Description

A visual shader node for use of vector operators. Operates on vector a and vector b.

## Properties

Operator | operator | 0

---

## Enumerations

enum Operator
Operator OP_ADD = 0

Adds two vectors.

Operator OP_SUB = 1

Subtracts a vector from a vector.

Operator OP_MUL = 2

Multiplies two vectors.

Operator OP_DIV = 3

Divides vector by vector.

Operator OP_MOD = 4

Returns the remainder of the two vectors.

Operator OP_POW = 5

Returns the value of the first parameter raised to the power of the second, for each component of the vectors.

Operator OP_MAX = 6

Returns the greater of two values, for each component of the vectors.

Operator OP_MIN = 7

Returns the lesser of two values, for each component of the vectors.

Operator OP_CROSS = 8

Calculates the cross product of two vectors.

Operator OP_ATAN2 = 9

Returns the arc-tangent of the parameters.

Operator OP_REFLECT = 10

Returns the vector that points in the direction of reflection. a is incident vector and b is the normal vector.

Operator OP_STEP = 11

Vector step operator. Returns 0.0 if a is smaller than b and 1.0 otherwise.

Operator OP_ENUM_SIZE = 12

Represents the size of the Operator enum.

---

## Property Descriptions

Operator operator = 0 

- void set_operator(value: Operator)
- Operator get_operator()

The operator to be used.
# VisualShaderNodeVectorRefract

Inherits: VisualShaderNodeVectorBase < VisualShaderNode < Resource < RefCounted < Object

Returns the vector that points in the direction of refraction. For use within the visual shader graph.

## Description

Translated to refract(I, N, eta) in the shader language, where I is the incident vector, N is the normal vector and eta is the ratio of the indices of the refraction.
# VisualShaderNodeWorldPositionFromDepth

Inherits: VisualShaderNode < Resource < RefCounted < Object

A visual shader node that calculates the position of the pixel in world space using the depth texture.

## Description

The WorldPositionFromDepth node reconstructs the depth position of the pixel in world space. This can be used to obtain world space UVs for projection mapping like Caustics.
# VoxelGIData

Inherits: Resource < RefCounted < Object

Contains baked voxel global illumination data for use in a VoxelGI node.

## Description

VoxelGIData contains baked voxel global illumination for use in a VoxelGI node. VoxelGIData also offers several properties to adjust the final appearance of the global illumination. These properties can be adjusted at run-time without having to bake the VoxelGI node again.

Note: To prevent text-based scene files (.tscn) from growing too much and becoming slow to load and save, always save VoxelGIData to an external binary resource file (.res) instead of embedding it within the scene. This can be done by clicking the dropdown arrow next to the VoxelGIData resource, choosing Edit, clicking the floppy disk icon at the top of the Inspector then choosing Save As....

## Tutorials

- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

float | bias | 1.5
float | dynamic_range | 2.0
float | energy | 1.0
bool | interior | false
float | normal_bias | 0.0
float | propagation | 0.5
bool | use_two_bounces | true

## Methods

void | allocate(to_cell_xform: Transform3D, aabb: AABB, octree_size: Vector3, octree_cells: PackedByteArray, data_cells: PackedByteArray, distance_field: PackedByteArray, level_counts: PackedInt32Array)
AABB | get_bounds() const
PackedByteArray | get_data_cells() const
PackedInt32Array | get_level_counts() const
PackedByteArray | get_octree_cells() const
Vector3 | get_octree_size() const
Transform3D | get_to_cell_xform() const

---

## Property Descriptions

float bias = 1.5 

- void set_bias(value: float)
- float get_bias()

The normal bias to use for indirect lighting and reflections. Higher values reduce self-reflections visible in non-rough materials, at the cost of more visible light leaking and flatter-looking indirect lighting. To prioritize hiding self-reflections over lighting quality, set bias to 0.0 and normal_bias to a value between 1.0 and 2.0.

---

float dynamic_range = 2.0 

- void set_dynamic_range(value: float)
- float get_dynamic_range()

The dynamic range to use (1.0 represents a low dynamic range scene brightness). Higher values can be used to provide brighter indirect lighting, at the cost of more visible color banding in dark areas (both in indirect lighting and reflections). To avoid color banding, it's recommended to use the lowest value that does not result in visible light clipping.

---

float energy = 1.0 

- void set_energy(value: float)
- float get_energy()

The energy of the indirect lighting and reflections produced by the VoxelGI node. Higher values result in brighter indirect lighting. If indirect lighting looks too flat, try decreasing propagation while increasing energy at the same time. See also use_two_bounces which influences the indirect lighting's effective brightness.

---

bool interior = false 

- void set_interior(value: bool)
- bool is_interior()

If true, Environment lighting is ignored by the VoxelGI node. If false, Environment lighting is taken into account by the VoxelGI node. Environment lighting updates in real-time, which means it can be changed without having to bake the VoxelGI node again.

---

float normal_bias = 0.0 

- void set_normal_bias(value: float)
- float get_normal_bias()

The normal bias to use for indirect lighting and reflections. Higher values reduce self-reflections visible in non-rough materials, at the cost of more visible light leaking and flatter-looking indirect lighting. See also bias. To prioritize hiding self-reflections over lighting quality, set bias to 0.0 and normal_bias to a value between 1.0 and 2.0.

---

float propagation = 0.5 

- void set_propagation(value: float)
- float get_propagation()

The multiplier to use when light bounces off a surface. Higher values result in brighter indirect lighting. If indirect lighting looks too flat, try decreasing propagation while increasing energy at the same time. See also use_two_bounces which influences the indirect lighting's effective brightness.

---

bool use_two_bounces = true 

- void set_use_two_bounces(value: bool)
- bool is_using_two_bounces()

If true, performs two bounces of indirect lighting instead of one. This makes indirect lighting look more natural and brighter at a small performance cost. The second bounce is also visible in reflections. If the scene appears too bright after enabling use_two_bounces, adjust propagation and energy.

---

## Method Descriptions

void allocate(to_cell_xform: Transform3D, aabb: AABB, octree_size: Vector3, octree_cells: PackedByteArray, data_cells: PackedByteArray, distance_field: PackedByteArray, level_counts: PackedInt32Array) 

Initializes this VoxelGIData with the specified data. octree_cells must be a multiple of 32. octree_cells must be double the size of data_cells. The allocated data can be retrieved later using the various getter methods.

---

AABB get_bounds() const 

Returns the bounds of the baked voxel data as an AABB, which should match VoxelGI.size after being baked (which only contains the size as a Vector3).

Note: If the size was modified without baking the VoxelGI data, then the value of get_bounds() and VoxelGI.size will not match.

---

PackedByteArray get_data_cells() const 

Returns the baked cell data for this VoxelGIData.

---

PackedInt32Array get_level_counts() const 

Returns the baked level counts for this VoxelGIData.

---

PackedByteArray get_octree_cells() const 

Returns the baked octree cell data for this VoxelGIData.

---

Vector3 get_octree_size() const 

Returns the baked octree size for this VoxelGIData, which corresponds to the number of subdivisions per axis. This can be viewed in the editor by hovering the Bake VoxelGI button at the top of the 3D editor viewport when a VoxelGI node is selected and looking at the Subdivisions field in the tooltip.

---

Transform3D get_to_cell_xform() const 

Returns the baked cell transform for this VoxelGIData.
# World2D

Inherits: Resource < RefCounted < Object

A resource that holds all components of a 2D world, such as a canvas and a physics space.

## Description

Class that has everything pertaining to a 2D world: A physics space, a canvas, and a sound space. 2D nodes register their resources into the current 2D world.

## Tutorials

- Ray-casting

## Properties

RID | canvas
PhysicsDirectSpaceState2D | direct_space_state
RID | navigation_map
RID | space

---

## Property Descriptions

RID canvas 

- RID get_canvas()

The RID of this world's canvas resource. Used by the RenderingServer for 2D drawing.

---

PhysicsDirectSpaceState2D direct_space_state 

- PhysicsDirectSpaceState2D get_direct_space_state()

Direct access to the world's physics 2D space state. Used for querying current and potential collisions. When using multi-threaded physics, access is limited to Node._physics_process() in the main thread.

---

RID navigation_map 

- RID get_navigation_map()

The RID of this world's navigation map. Used by the NavigationServer2D.

---

RID space 

- RID get_space()

The RID of this world's physics space resource. Used by the PhysicsServer2D for 2D physics, treating it as both a space and an area.
# World3D

Inherits: Resource < RefCounted < Object

A resource that holds all components of a 3D world, such as a visual scenario and a physics space.

## Description

Class that has everything pertaining to a world: A physics space, a visual scenario, and a sound space. 3D nodes register their resources into the current 3D world.

## Tutorials

- Ray-casting

## Properties

CameraAttributes | camera_attributes
PhysicsDirectSpaceState3D | direct_space_state
Environment | environment
Environment | fallback_environment
RID | navigation_map
RID | scenario
RID | space

---

## Property Descriptions

CameraAttributes camera_attributes 

- void set_camera_attributes(value: CameraAttributes)
- CameraAttributes get_camera_attributes()

The default CameraAttributes resource to use if none set on the Camera3D.

---

PhysicsDirectSpaceState3D direct_space_state 

- PhysicsDirectSpaceState3D get_direct_space_state()

Direct access to the world's physics 3D space state. Used for querying current and potential collisions. When using multi-threaded physics, access is limited to Node._physics_process() in the main thread.

---

Environment environment 

- void set_environment(value: Environment)
- Environment get_environment()

The World3D's Environment.

---

Environment fallback_environment 

- void set_fallback_environment(value: Environment)
- Environment get_fallback_environment()

The World3D's fallback environment will be used if environment fails or is missing.

---

RID navigation_map 

- RID get_navigation_map()

The RID of this world's navigation map. Used by the NavigationServer3D.

---

RID scenario 

- RID get_scenario()

The World3D's visual scenario.

---

RID space 

- RID get_space()

The World3D's physics space.
# WorldBoundaryShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D world boundary (half-plane) shape used for physics collision.

## Description

A 2D world boundary shape, intended for use in physics. WorldBoundaryShape2D works like an infinite straight line that forces all physics bodies to stay above it. The line's normal determines which direction is considered as "above" and in the editor, the smaller line over it represents this direction. It can for example be used for endless flat floors.

## Properties

float | distance | 0.0
Vector2 | normal | Vector2(0, -1)

---

## Property Descriptions

float distance = 0.0 

- void set_distance(value: float)
- float get_distance()

The distance from the origin to the line, expressed in terms of normal (according to its direction and magnitude). Actual absolute distance from the origin to the line can be calculated as abs(distance) / normal.length().

In the scalar equation of the line ax + by = d, this is d, while the (a, b) coordinates are represented by the normal property.

---

Vector2 normal = Vector2(0, -1) 

- void set_normal(value: Vector2)
- Vector2 get_normal()

The line's normal, typically a unit vector. Its direction indicates the non-colliding half-plane. Can be of any length but zero. Defaults to Vector2.UP.
# WorldBoundaryShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D world boundary (half-space) shape used for physics collision.

## Description

A 3D world boundary shape, intended for use in physics. WorldBoundaryShape3D works like an infinite plane that forces all physics bodies to stay above it. The plane's normal determines which direction is considered as "above" and in the editor, the line over the plane represents this direction. It can for example be used for endless flat floors.

Note: When the physics engine is set to Jolt Physics in the project settings (ProjectSettings.physics/3d/physics_engine), WorldBoundaryShape3D has a finite size (centered at the shape's origin). It can be adjusted by changing ProjectSettings.physics/jolt_physics_3d/limits/world_boundary_shape_size.

## Properties

Plane | plane | Plane(0, 1, 0, 0)

---

## Property Descriptions

Plane plane = Plane(0, 1, 0, 0) 

- void set_plane(value: Plane)
- Plane get_plane()

The Plane used by the WorldBoundaryShape3D for collision.
# X509Certificate

Inherits: Resource < RefCounted < Object

An X509 certificate (e.g. for TLS).

## Description

The X509Certificate class represents an X509 certificate. Certificates can be loaded and saved like any other Resource.

They can be used as the server certificate in StreamPeerTLS.accept_stream() (along with the proper CryptoKey), and to specify the only certificate that should be accepted when connecting to a TLS server via StreamPeerTLS.connect_to_stream().

## Tutorials

- SSL certificates

## Methods

Error | load(path: String)
Error | load_from_string(string: String)
Error | save(path: String)
String | save_to_string()

---

## Method Descriptions

Error load(path: String) 

Loads a certificate from path ("*.crt" file).

---

Error load_from_string(string: String) 

Loads a certificate from the given string.

---

Error save(path: String) 

Saves a certificate to the given path (should be a "*.crt" file).

---

String save_to_string() 

Returns a string representation of the certificate, or an empty string if the certificate is invalid.
# Object

Inherited By: AccessibilityServer, AudioServer, CameraServer, ClassDB, DisplayServer, EditorFileSystemDirectory, EditorInterface, EditorPaths, EditorSelection, EditorUndoRedoManager, EditorVCSInterface, Engine, EngineDebugger, FramebufferCacheRD, GDExtensionManager, Geometry2D, Geometry3D, GodotInstance, Input, InputMap, IP, JavaClassWrapper, JavaScriptBridge, JNISingleton, JSONRPC, MainLoop, Marshalls, MovieWriter, NativeMenu, NavigationMeshGenerator, NavigationServer2D, NavigationServer2DManager, NavigationServer3D, NavigationServer3DManager, Node, OpenXRExtensionWrapper, OpenXRInteractionProfileMetadata, OS, Performance, PhysicsDirectBodyState2D, PhysicsDirectBodyState3D, PhysicsDirectSpaceState2D, PhysicsDirectSpaceState3D, PhysicsServer2D, PhysicsServer2DManager, PhysicsServer3D, PhysicsServer3DManager, PhysicsServer3DRenderingServerHandler, ProjectSettings, RefCounted, RenderData, RenderingDevice, RenderingServer, RenderSceneData, ResourceLoader, ResourceSaver, ResourceUID, ScriptLanguage, ShaderIncludeDB, TextServerManager, ThemeDB, TileData, Time, TranslationServer, TreeItem, UndoRedo, UniformSetCacheRD, WorkerThreadPool, XRServer, XRVRS

Base class for all other classes in the engine.

## Description

An advanced Variant type. All classes in the engine inherit from Object. Each class may define new properties, methods or signals, which are available to all inheriting classes. For example, a Sprite2D instance is able to call Node.add_child() because it inherits from Node.

You can create new instances, using Object.new() in GDScript, or new GodotObject in C#.

To delete an Object instance, call free(). This is necessary for most classes inheriting Object, because they do not manage memory on their own, and will otherwise cause memory leaks when no longer in use. There are a few classes that perform memory management. For example, RefCounted (and by extension Resource) deletes itself when no longer referenced, and Node deletes its children when freed.

Objects can have a Script attached to them. Once the Script is instantiated, it effectively acts as an extension to the base class, allowing it to define and inherit new properties, methods and signals.

Inside a Script, _get_property_list() may be overridden to customize properties in several ways. This allows them to be available to the editor, display as lists of options, sub-divide into groups, save on disk, etc. Scripting languages offer easier ways to customize properties, such as with the @GDScript.@export annotation.

Godot is very dynamic. An object's script, and therefore its properties, methods and signals, can be changed at run-time. Because of this, there can be occasions where, for example, a property required by a method may not exist. To prevent run-time errors, see methods such as set(), get(), call(), has_method(), has_signal(), etc. Note that these methods are much slower than direct references.

In GDScript, you can also check if a given property, method, or signal name exists in an object with the in operator:

```gdscript
var node = Node.new()
print("name" in node)         # Prints true
print("get_parent" in node)   # Prints true
print("tree_entered" in node) # Prints true
print("unknown" in node)      # Prints false
```

Notifications are int constants commonly sent and received by objects. For example, on every rendered frame, the SceneTree notifies nodes inside the tree with a Node.NOTIFICATION_PROCESS. The nodes receive it and may call Node._process() to update. To make use of notifications, see notification() and _notification().

Lastly, every object can also contain metadata (data about data). set_meta() can be useful to store information that the object itself does not depend on. To keep your code clean, making excessive use of metadata is discouraged.

Note: Unlike references to a RefCounted, references to an object stored in a variable can become invalid without being set to null. To check if an object has been deleted, do not compare it against null. Instead, use @GlobalScope.is_instance_valid(). It's also recommended to inherit from RefCounted for classes storing data instead of Object.

Note: The script is not exposed like most properties. To set or get an object's Script in code, use set_script() and get_script(), respectively.

Note: In a boolean context, an Object will evaluate to false if it is equal to null or it has been freed. Otherwise, an Object will always evaluate to true. See also @GlobalScope.is_instance_valid().

## Tutorials

- Object class introduction
- When and how to avoid using nodes for everything
- Object notifications

## Methods

Variant | _get(property: StringName) virtual
Array[Dictionary] | _get_property_list() virtual
void | _init() virtual
Variant | _iter_get(iter: Variant) virtual
bool | _iter_init(iter: Array) virtual
bool | _iter_next(iter: Array) virtual
void | _notification(what: int) virtual
bool | _property_can_revert(property: StringName) virtual
Variant | _property_get_revert(property: StringName) virtual
bool | _set(property: StringName, value: Variant) virtual
String | _to_string() virtual
void | _validate_property(property: Dictionary) virtual
void | add_user_signal(signal: String, arguments: Array = [])
Variant | call(method: StringName, ...) vararg
Variant | call_deferred(method: StringName, ...) vararg
Variant | callv(method: StringName, arg_array: Array)
bool | can_translate_messages() const
void | cancel_free()
Error | connect(signal: StringName, callable: Callable, flags: int = 0)
void | disconnect(signal: StringName, callable: Callable)
Error | emit_signal(signal: StringName, ...) vararg
void | free()
Variant | get(property: StringName) const
String | get_class() const
Array[Dictionary] | get_incoming_connections() const
Variant | get_indexed(property_path: NodePath) const
int | get_instance_id() const
Variant | get_meta(name: StringName, default: Variant = null) const
Array[StringName] | get_meta_list() const
int | get_method_argument_count(method: StringName) const
Array[Dictionary] | get_method_list() const
Array[Dictionary] | get_property_list() const
Variant | get_script() const
Array[Dictionary] | get_signal_connection_list(signal: StringName) const
Array[Dictionary] | get_signal_list() const
StringName | get_translation_domain() const
bool | has_connections(signal: StringName) const
bool | has_meta(name: StringName) const
bool | has_method(method: StringName) const
bool | has_signal(signal: StringName) const
bool | has_user_signal(signal: StringName) const
bool | is_blocking_signals() const
bool | is_class(class: StringName) const
bool | is_connected(signal: StringName, callable: Callable) const
bool | is_queued_for_deletion() const
void | notification(what: int, reversed: bool = false)
void | notify_property_list_changed()
bool | property_can_revert(property: StringName) const
Variant | property_get_revert(property: StringName) const
void | remove_meta(name: StringName)
void | remove_user_signal(signal: StringName)
void | set(property: StringName, value: Variant)
void | set_block_signals(enable: bool)
void | set_deferred(property: StringName, value: Variant)
void | set_indexed(property_path: NodePath, value: Variant)
void | set_message_translation(enable: bool)
void | set_meta(name: StringName, value: Variant)
void | set_script(script: Variant)
void | set_translation_domain(domain: StringName)
String | to_string()
String | tr(message: StringName, context: StringName = &"") const
String | tr_n(message: StringName, plural_message: StringName, n: int, context: StringName = &"") const

---

## Signals

property_list_changed() 

Emitted when notify_property_list_changed() is called.

---

script_changed() 

Emitted when the object's script is changed.

Note: When this signal is emitted, the new script is not initialized yet. If you need to access the new script, defer connections to this signal with CONNECT_DEFERRED.

---

## Enumerations

flags ConnectFlags: 

ConnectFlags CONNECT_DEFERRED = 1

Deferred connections trigger their Callables on idle time (at the end of the frame), rather than instantly.

ConnectFlags CONNECT_PERSIST = 2

Persisting connections are stored when the object is serialized (such as when using PackedScene.pack()). In the editor, connections created through the Signals dock are always persisting.

Note: Connections to lambda functions (that is, when the function code is embedded in the connect() call) cannot be made persistent.

ConnectFlags CONNECT_ONE_SHOT = 4

One-shot connections disconnect themselves after emission.

ConnectFlags CONNECT_REFERENCE_COUNTED = 8

Reference-counted connections can be assigned to the same Callable multiple times. Each disconnection decreases the internal counter. The signal fully disconnects only when the counter reaches 0.

ConnectFlags CONNECT_APPEND_SOURCE_OBJECT = 16

On signal emission, the source object is automatically appended after the original arguments of the signal, regardless of the connected Callable's unbinds which affect only the original arguments of the signal (see Callable.unbind(), Callable.get_unbound_arguments_count()).

```gdscript
extends Object
signal test_signal
func test():
    print(self) # Prints e.g. 
    test_signal.connect(prints.unbind(1), CONNECT_APPEND_SOURCE_OBJECT)
    test_signal.emit("emit_arg_1", "emit_arg_2") # Prints emit_arg_1 
```

---

## Constants

NOTIFICATION_POSTINITIALIZE = 0 

Notification received when the object is initialized, before its script is attached. Used internally.

NOTIFICATION_PREDELETE = 1 

Notification received when the object is about to be deleted. Can be used like destructors in object-oriented programming languages.

This notification is sent in reversed order.

NOTIFICATION_EXTENSION_RELOADED = 2 

Notification received when the object finishes hot reloading. This notification is only sent for extensions classes and derived.

---

## Method Descriptions

Variant _get(property: StringName) virtual 

Override this method to customize the behavior of get(). Should return the given property's value, or null if the property should be handled normally.

Combined with _set() and _get_property_list(), this method allows defining custom properties, which is particularly useful for editor plugins.

Note: This method is not called when getting built-in properties of an object, including properties defined with @GDScript.@export.

```
func _get(property):
    if property == "fake_property":
        print("Getting my property!")
        return 4
    return null
func _get_property_list():
    return [
        { "name": "fake_property", "type": TYPE_INT }
    ]
```

```
public override Variant _Get(StringName property)
{
    if (property == "FakeProperty")
    {
        GD.Print("Getting my property!");
        return 4;
    }
    return default;
}
public override Godot.Collections.Array _GetPropertyList()
{
    return
    [
        new Godot.Collections.Dictionary()
        {
            { "name", "FakeProperty" },
            { "type", (int)Variant.Type.Int },
        },
    ];
}
```

Note: Unlike other virtual methods, this method is called automatically for every script that overrides it. This means that the base implementation should not be called via super in GDScript or its equivalents in other languages. The bottom-most sub-class will be called first, with subsequent calls ascending the class hierarchy. The call chain will stop on the first class that returns a non-null value.

Warning: This method must be thread-safe if overridden. Otherwise, the engine may crash when trying to save a resource containing the object.

---

Array[Dictionary] _get_property_list() virtual 

Override this method to provide a custom list of additional properties to handle by the engine.

Should return a property list, as an Array of dictionaries. The result is added to the array of get_property_list(), and should be formatted in the same way. Each Dictionary must at least contain the name and type entries.

You can use _property_can_revert() and _property_get_revert() to customize the default values of the properties added by this method.

The example below displays a list of numbers shown as words going from ZERO to FIVE, with number_count controlling the size of the list:

```
@tool
extends Node
@export var number_count = 3:
    set(nc):
        number_count = nc
        numbers.resize(number_count)
        notify_property_list_changed()
var numbers = PackedInt32Array([0, 0, 0])
func _get_property_list():
    var properties: Array[Dictionary] = []
    for i in range(number_count):
        properties.append({
            "name": "number_%d" % i,
            "type": TYPE_INT,
            "hint": PROPERTY_HINT_ENUM,
            "hint_string": "ZERO,ONE,TWO,THREE,FOUR,FIVE",
        })
    return properties
func _get(property):
    if property.begins_with("number_"):
        var index = property.get_slice("_", 1).to_int()
        return numbers[index]
    return null
func _set(property, value):
    if property.begins_with("number_"):
        var index = property.get_slice("_", 1).to_int()
        numbers[index] = value
        return true
    return false
```

```
[Tool]
public partial class MyNode : Node
{
    private int _numberCount;
    [Export]
    public int NumberCount
    {
        get => _numberCount;
        set
        {
            _numberCount = value;
            _numbers.Resize(_numberCount);
            NotifyPropertyListChanged();
        }
    }
    private Godot.Collections.Array _numbers = [];
    public override Godot.Collections.Array _GetPropertyList()
    {
        Godot.Collections.Array properties = [];
        for (int i = 0; i < _numberCount; i++)
        {
            properties.Add(new Godot.Collections.Dictionary()
            {
                { "name", $"number_{i}" },
                { "type", (int)Variant.Type.Int },
                { "hint", (int)PropertyHint.Enum },
                { "hint_string", "Zero,One,Two,Three,Four,Five" },
            });
        }
        return properties;
    }
    public override Variant _Get(StringName property)
    {
        string propertyName = property.ToString();
        if (propertyName.StartsWith("number_"))
        {
            int index = int.Parse(propertyName.Substring("number_".Length));
            return _numbers[index];
        }
        return default;
    }
    public override bool _Set(StringName property, Variant value)
    {
        string propertyName = property.ToString();
        if (propertyName.StartsWith("number_"))
        {
            int index = int.Parse(propertyName.Substring("number_".Length));
            _numbers[index] = value.As();
            return true;
        }
        return false;
    }
}
```

Note: This method is intended for advanced purposes. For most common use cases, the scripting languages offer easier ways to handle properties. See @GDScript.@export, @GDScript.@export_enum, @GDScript.@export_group, etc. If you want to customize exported properties, use _validate_property().

Note: If the object's script is not @GDScript.@tool, this method will not be called in the editor.

Note: Unlike other virtual methods, this method is called automatically for every script that overrides it. This means that the base implementation should not be called via super in GDScript or its equivalents in other languages. The bottom-most sub-class will be called first, with subsequent calls ascending the class hierarchy.

Warning: This method must be thread-safe if overridden. Otherwise, the engine may crash when trying to save a resource containing the object.

---

void _init() virtual 

Called when the object's script is instantiated, oftentimes after the object is initialized in memory (through Object.new() in GDScript, or new GodotObject in C#). It can be also defined to take in parameters. This method is similar to a constructor in most programming languages.

Note: If _init() is defined with required parameters, the Object with script may only be created directly. If any other means (such as PackedScene.instantiate() or Node.duplicate()) are used, the script's initialization will fail.

---

Variant _iter_get(iter: Variant) virtual 

Returns the current iterable value. iter stores the iteration state, but unlike _iter_init() and _iter_next() the state is supposed to be read-only, so there is no Array wrapper.

Tip: In GDScript, you can use a subtype of Variant as the return type for _iter_get(). The specified type will be used to set the type of the iterator variable in for loops, enhancing type safety.

---

bool _iter_init(iter: Array) virtual 

Initializes the iterator. iter stores the iteration state. Since GDScript does not support passing arguments by reference, a single-element array is used as a wrapper. Returns true so long as the iterator has not reached the end.

```gdscript
class MyRange:
    var _from
    var _to
    func _init(from, to):
        assert(from <= to)
        _from = from
        _to = to
    func _iter_init(iter):
        iter[0] = _from
        return iter[0] < _to
    func _iter_next(iter):
        iter[0] += 1
        return iter[0] < _to
    func _iter_get(iter):
        return iter
func _ready():
    var my_range = MyRange.new(2, 5)
    for x in my_range:
        print(x) # Prints 2, 3, 4.
```

Note: Avoid storing iterator state in a member variable, use the iter parameter instead. Otherwise, you won't be able to reuse the same iterator instance in nested loops.

See also online docs.

---

bool _iter_next(iter: Array) virtual 

Moves the iterator to the next iteration. iter stores the iteration state. Since GDScript does not support passing arguments by reference, a single-element array is used as a wrapper. Returns true so long as the iterator has not reached the end.

---

void _notification(what: int) virtual 

Called when the object receives a notification, which can be identified in what by comparing it with a constant. See also notification().

```
func _notification(what):
    if what == NOTIFICATION_PREDELETE:
        print("Goodbye!")
```

```
public override void _Notification(int what)
{
    if (what == NotificationPredelete)
    {
        GD.Print("Goodbye!");
    }
}
```

Note: The base Object defines a few notifications (NOTIFICATION_POSTINITIALIZE and NOTIFICATION_PREDELETE). Inheriting classes such as Node define a lot more notifications, which are also received by this method.

Note: Unlike other virtual methods, this method is called automatically for every script that overrides it. This means that the base implementation should not be called via super in GDScript or its equivalents in other languages. Call order depends on the reversed argument of notification() and varies between different notifications. Most notifications are sent in the forward order (i.e. Object class first, most derived class last).

---

bool _property_can_revert(property: StringName) virtual 

Override this method to customize the given property's revert behavior. Should return true if the property has a custom default value and is revertible in the Inspector dock. Use _property_get_revert() to specify the property's default value.

Note: This method must return consistently, regardless of the current value of the property.

Note: Unlike other virtual methods, this method is called automatically for every script that overrides it. This means that the base implementation should not be called via super in GDScript or its equivalents in other languages. The bottom-most sub-class will be called first, with subsequent calls ascending the class hierarchy. The call chain will stop on the first class that returns true.

---

Variant _property_get_revert(property: StringName) virtual 

Override this method to customize the given property's revert behavior. Should return the default value for the property. If the default value differs from the property's current value, a revert icon is displayed in the Inspector dock.

Note: _property_can_revert() must also be overridden for this method to be called.

Note: Unlike other virtual methods, this method is called automatically for every script that overrides it. This means that the base implementation should not be called via super in GDScript or its equivalents in other languages. The bottom-most sub-class will be called first, with subsequent calls ascending the class hierarchy. The call chain will stop on the first class that returns a non-null value.

---

bool _set(property: StringName, value: Variant) virtual 

Override this method to customize the behavior of set(). Should set the property to value and return true, or false if the property should be handled normally. The exact way to set the property is up to this method's implementation.

Combined with _get() and _get_property_list(), this method allows defining custom properties, which is particularly useful for editor plugins.

Note: This method is not called when setting built-in properties of an object, including properties defined with @GDScript.@export.

```
var internal_data = {}
func _set(property, value):
    if property == "fake_property":
        # Storing the value in the fake property.
        internal_data["fake_property"] = value
        return true
    return false
func _get_property_list():
    return [
        { "name": "fake_property", "type": TYPE_INT }
    ]
```

```
private Godot.Collections.Dictionary _internalData = new Godot.Collections.Dictionary();
public override bool _Set(StringName property, Variant value)
{
    if (property == "FakeProperty")
    {
        // Storing the value in the fake property.
        _internalData["FakeProperty"] = value;
        return true;
    }
    return false;
}
public override Godot.Collections.Array _GetPropertyList()
{
    return
    [
        new Godot.Collections.Dictionary()
        {
            { "name", "FakeProperty" },
            { "type", (int)Variant.Type.Int },
        },
    ];
}
```

Note: Unlike other virtual methods, this method is called automatically for every script that overrides it. This means that the base implementation should not be called via super in GDScript or its equivalents in other languages. The bottom-most sub-class will be called first, with subsequent calls ascending the class hierarchy. The call chain will stop on the first class that returns true.

---

String _to_string() virtual 

Override this method to customize the return value of to_string(), and therefore the object's representation as a String.

```gdscript
func _to_string():
    return "Welcome to Godot 4!"
func _init():
    print(self)       # Prints "Welcome to Godot 4!"
    var a = str(self) # a is "Welcome to Godot 4!"
```

---

void _validate_property(property: Dictionary) virtual 

Override this method to customize existing properties. Every property info goes through this method, except properties added with _get_property_list(). The dictionary contents is the same as in _get_property_list().

```
@tool
extends Node
@export var is_number_editable: bool:
    set(value):
        is_number_editable = value
        notify_property_list_changed()
@export var number: int
func _validate_property(property: Dictionary):
    if property.name == "number" and not is_number_editable:
        property.usage |= PROPERTY_USAGE_READ_ONLY
```

```
[Tool]
public partial class MyNode : Node
{
    private bool _isNumberEditable;
    [Export]
    public bool IsNumberEditable
    {
        get => _isNumberEditable;
        set
        {
            _isNumberEditable = value;
            NotifyPropertyListChanged();
        }
    }
    [Export]
    public int Number { get; set; }
    public override void _ValidateProperty(Godot.Collections.Dictionary property)
    {
        if (property["name"].AsStringName() == PropertyName.Number && !IsNumberEditable)
        {
            var usage = property["usage"].As() | PropertyUsageFlags.ReadOnly;
            property["usage"] = (int)usage;
        }
    }
}
```

---

void add_user_signal(signal: String, arguments: Array = []) 

Adds a user-defined signal named signal. Optional arguments for the signal can be added as an Array of dictionaries, each defining a name String and a type int (see Variant.Type). See also has_user_signal() and remove_user_signal().

```
add_user_signal("hurt", [
    { "name": "damage", "type": TYPE_INT },
    { "name": "source", "type": TYPE_OBJECT }
])
```

```
AddUserSignal("Hurt",
[
    new Godot.Collections.Dictionary()
    {
        { "name", "damage" },
        { "type", (int)Variant.Type.Int },
    },
    new Godot.Collections.Dictionary()
    {
        { "name", "source" },
        { "type", (int)Variant.Type.Object },
    },
]);
```

---

Variant call(method: StringName, ...) vararg 

Calls the method on the object and returns the result. This method supports a variable number of arguments, so parameters can be passed as a comma separated list.

```
var node = Node3D.new()
node.call("rotate", Vector3(1.0, 0.0, 0.0), 1.571)
```

```
var node = new Node3D();
node.Call(Node3D.MethodName.Rotate, new Vector3(1f, 0f, 0f), 1.571f);
```

Note: In C#, method must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the MethodName class to avoid allocating a new StringName on each call.

---

Variant call_deferred(method: StringName, ...) vararg 

Calls the method on the object during idle time. Always returns null, not the method's result.

Idle time happens mainly at the end of process and physics frames. In it, deferred calls will be run until there are none left, which means you can defer calls from other deferred calls and they'll still be run in the current idle time cycle. This means you should not call a method deferred from itself (or from a method called by it), as this causes infinite recursion the same way as if you had called the method directly.

This method supports a variable number of arguments, so parameters can be passed as a comma separated list.

```
var node = Node3D.new()
node.call_deferred("rotate", Vector3(1.0, 0.0, 0.0), 1.571)
```

```
var node = new Node3D();
node.CallDeferred(Node3D.MethodName.Rotate, new Vector3(1f, 0f, 0f), 1.571f);
```

For methods that are deferred from the same thread, the order of execution at idle time is identical to the order in which call_deferred was called.

See also Callable.call_deferred().

Note: In C#, method must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the MethodName class to avoid allocating a new StringName on each call.

Note: If you're looking to delay the function call by a frame, refer to the SceneTree.process_frame and SceneTree.physics_frame signals.

```gdscript
var node = Node3D.new()
# Make a Callable and bind the arguments to the node's rotate() call.
var callable = node.rotate.bind(Vector3(1.0, 0.0, 0.0), 1.571)
# Connect the callable to the process_frame signal, so it gets called in the next process frame.
# CONNECT_ONE_SHOT makes sure it only gets called once instead of every frame.
get_tree().process_frame.connect(callable, CONNECT_ONE_SHOT)
```

---

Variant callv(method: StringName, arg_array: Array) 

Calls the method on the object and returns the result. Unlike call(), this method expects all parameters to be contained inside arg_array.

```
var node = Node3D.new()
node.callv("rotate", [Vector3(1.0, 0.0, 0.0), 1.571])
```

```
var node = new Node3D();
node.Callv(Node3D.MethodName.Rotate, [new Vector3(1f, 0f, 0f), 1.571f]);
```

Note: In C#, method must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the MethodName class to avoid allocating a new StringName on each call.

---

bool can_translate_messages() const 

Returns true if the object is allowed to translate messages with tr() and tr_n(). See also set_message_translation().

---

void cancel_free() 

If this method is called during NOTIFICATION_PREDELETE, this object will reject being freed and will remain allocated. This is mostly an internal function used for error handling to avoid the user from freeing objects when they are not intended to.

---

Error connect(signal: StringName, callable: Callable, flags: int = 0) 

Connects a signal by name to a callable. Optional flags can be also added to configure the connection's behavior (see ConnectFlags constants).

A signal can only be connected once to the same Callable. If the signal is already connected, this method returns @GlobalScope.ERR_INVALID_PARAMETER and generates an error, unless the signal is connected with CONNECT_REFERENCE_COUNTED. To prevent this, use is_connected() first to check for existing connections.

Note: If the callable's object is freed, the connection will be lost.

Note: In GDScript, it is generally recommended to connect signals with Signal.connect() instead.

Note: This method, and all other signal-related methods, are thread-safe.

---

void disconnect(signal: StringName, callable: Callable) 

Disconnects a signal by name from a given callable. If the connection does not exist, generates an error. Use is_connected() to make sure that the connection exists.

---

Error emit_signal(signal: StringName, ...) vararg 

Emits the given signal by name. The signal must exist, so it should be a built-in signal of this class or one of its inherited classes, or a user-defined signal (see add_user_signal()). This method supports a variable number of arguments, so parameters can be passed as a comma separated list.

Returns @GlobalScope.ERR_UNAVAILABLE if signal does not exist or the parameters are invalid.

```
emit_signal("hit", "sword", 100)
emit_signal("game_over")
```

```
EmitSignal(SignalName.Hit, "sword", 100);
EmitSignal(SignalName.GameOver);
```

Note: In C#, signal must be in snake_case when referring to built-in Godot signals. Prefer using the names exposed in the SignalName class to avoid allocating a new StringName on each call.

---

void free() 

Deletes the object from memory. Pre-existing references to the object become invalid, and any attempt to access them will result in a runtime error. Checking the references with @GlobalScope.is_instance_valid() will return false. This is equivalent to the memdelete function in GDExtension C++.

---

Variant get(property: StringName) const 

Returns the Variant value of the given property. If the property does not exist, this method returns null.

```
var node = Node2D.new()
node.rotation = 1.5
var a = node.get("rotation") # a is 1.5
```

```
var node = new Node2D();
node.Rotation = 1.5f;
var a = node.Get(Node2D.PropertyName.Rotation); // a is 1.5
```

Note: In C#, property must be in snake_case when referring to built-in Godot properties. Prefer using the names exposed in the PropertyName class to avoid allocating a new StringName on each call.

---

String get_class() const 

Returns the object's built-in class name, as a String. See also is_class().

Note: This method ignores class_name declarations. If this object's script has defined a class_name, the base, built-in class name is returned instead.

---

Array[Dictionary] get_incoming_connections() const 

Returns an Array of signal connections received by this object. Each connection is represented as a Dictionary that contains three entries:

- signal is a reference to the Signal;
- callable is a reference to the Callable;
- flags is a combination of ConnectFlags.

---

Variant get_indexed(property_path: NodePath) const 

Gets the object's property indexed by the given property_path. The path should be a NodePath relative to the current object and can use the colon character (:) to access nested properties.

Examples: "position:x" or "material:next_pass:blend_mode".

```
var node = Node2D.new()
node.position = Vector2(5, -10)
var a = node.get_indexed("position")   # a is Vector2(5, -10)
var b = node.get_indexed("position:y") # b is -10
```

```
var node = new Node2D();
node.Position = new Vector2(5, -10);
var a = node.GetIndexed("position");   // a is Vector2(5, -10)
var b = node.GetIndexed("position:y"); // b is -10
```

Note: In C#, property_path must be in snake_case when referring to built-in Godot properties. Prefer using the names exposed in the PropertyName class to avoid allocating a new StringName on each call.

Note: This method does not support actual paths to nodes in the SceneTree, only sub-property paths. In the context of nodes, use Node.get_node_and_resource() instead.

---

int get_instance_id() const 

Returns the object's unique instance ID. This ID can be saved in EncodedObjectAsID, and can be used to retrieve this object instance with @GlobalScope.instance_from_id().

Note: This ID is only useful during the current session. It won't correspond to a similar object if the ID is sent over a network, or loaded from a file at a later time.

---

Variant get_meta(name: StringName, default: Variant = null) const 

Returns the object's metadata value for the given entry name. If the entry does not exist, returns default. If default is null, an error is also generated.

Note: A metadata's name must be a valid identifier as per StringName.is_valid_identifier() method.

Note: Metadata that has a name starting with an underscore (_) is considered editor-only. Editor-only metadata is not displayed in the Inspector and should not be edited, although it can still be found by this method.

---

Array[StringName] get_meta_list() const 

Returns the object's metadata entry names as an Array of StringNames.

---

int get_method_argument_count(method: StringName) const 

Returns the number of arguments of the given method by name.

Note: In C#, method must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the MethodName class to avoid allocating a new StringName on each call.

---

Array[Dictionary] get_method_list() const 

Returns this object's methods and their signatures as an Array of dictionaries. Each Dictionary contains the following entries:

- name is the name of the method, as a String;
- args is an Array of dictionaries representing the arguments;
- default_args is the default arguments as an Array of variants;
- flags is a combination of MethodFlags;
- id is the method's internal identifier int;
- return is the returned value, as a Dictionary;

Note: The dictionaries of args and return are formatted identically to the results of get_property_list(), although not all entries are used.

---

Array[Dictionary] get_property_list() const 

Returns the object's property list as an Array of dictionaries. Each Dictionary contains the following entries:

- name is the property's name, as a String;
- class_name is an empty StringName, unless the property is @GlobalScope.TYPE_OBJECT and it inherits from a class;
- type is the property's type, as an int (see Variant.Type);
- hint is how the property is meant to be edited (see PropertyHint);
- hint_string depends on the hint (see PropertyHint);
- usage is a combination of PropertyUsageFlags.

Note: In GDScript, all class members are treated as properties. In C# and GDExtension, it may be necessary to explicitly mark class members as Godot properties using decorators or attributes.

---

Variant get_script() const 

Returns the object's Script instance, or null if no script is attached.

---

Array[Dictionary] get_signal_connection_list(signal: StringName) const 

Returns an Array of connections for the given signal name. Each connection is represented as a Dictionary that contains three entries:

- signal is a reference to the Signal;
- callable is a reference to the connected Callable;
- flags is a combination of ConnectFlags.

---

Array[Dictionary] get_signal_list() const 

Returns the list of existing signals as an Array of dictionaries.

Note: Due to the implementation, each Dictionary is formatted very similarly to the returned values of get_method_list().

---

StringName get_translation_domain() const 

Returns the name of the translation domain used by tr() and tr_n(). See also TranslationServer.

---

bool has_connections(signal: StringName) const 

Returns true if any connection exists on the given signal name.

Note: In C#, signal must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the SignalName class to avoid allocating a new StringName on each call.

---

bool has_meta(name: StringName) const 

Returns true if a metadata entry is found with the given name. See also get_meta(), set_meta() and remove_meta().

Note: A metadata's name must be a valid identifier as per StringName.is_valid_identifier() method.

Note: Metadata that has a name starting with an underscore (_) is considered editor-only. Editor-only metadata is not displayed in the Inspector and should not be edited, although it can still be found by this method.

---

bool has_method(method: StringName) const 

Returns true if the given method name exists in the object.

Note: In C#, method must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the MethodName class to avoid allocating a new StringName on each call.

---

bool has_signal(signal: StringName) const 

Returns true if the given signal name exists in the object.

Note: In C#, signal must be in snake_case when referring to built-in Godot signals. Prefer using the names exposed in the SignalName class to avoid allocating a new StringName on each call.

---

bool has_user_signal(signal: StringName) const 

Returns true if the given user-defined signal name exists. Only signals added with add_user_signal() are included. See also remove_user_signal().

---

bool is_blocking_signals() const 

Returns true if the object is blocking its signals from being emitted. See set_block_signals().

---

bool is_class(class: StringName) const 

Returns true if the object inherits from the given class. See also get_class().

```
var sprite2d = Sprite2D.new()
sprite2d.is_class("Sprite2D") # Returns true
sprite2d.is_class("Node")     # Returns true
sprite2d.is_class("Node3D")   # Returns false
```

```
var sprite2D = new Sprite2D();
sprite2D.IsClass("Sprite2D"); // Returns true
sprite2D.IsClass("Node");     // Returns true
sprite2D.IsClass("Node3D");   // Returns false
```

Note: This method ignores class_name declarations in the object's script.

---

bool is_connected(signal: StringName, callable: Callable) const 

Returns true if a connection exists between the given signal name and callable.

Note: In C#, signal must be in snake_case when referring to built-in Godot signals. Prefer using the names exposed in the SignalName class to avoid allocating a new StringName on each call.

---

bool is_queued_for_deletion() const 

Returns true if the methods Node.queue_free() or SceneTree.queue_delete() was called for the object.

Note: This method does not return true on children of the node that Node.queue_free() has been called on, even though they will be freed together with the parent.

---

void notification(what: int, reversed: bool = false) 

Sends the given what notification to all classes inherited by the object, triggering calls to _notification(), starting from the highest ancestor (the Object class) and going down to the object's script.

If reversed is true, the call order is reversed.

```
var player = Node2D.new()
player.set_script(load("res://player.gd"))
player.notification(NOTIFICATION_ENTER_TREE)
# The call order is Object -> Node -> Node2D -> player.gd.
player.notification(NOTIFICATION_ENTER_TREE, true)
# The call order is player.gd -> Node2D -> Node -> Object.
```

```
var player = new Node2D();
player.SetScript(GD.Load("res://player.gd"));
player.Notification(NotificationEnterTree);
// The call order is GodotObject -> Node -> Node2D -> player.gd.
player.Notification(NotificationEnterTree, true);
// The call order is player.gd -> Node2D -> Node -> GodotObject.
```

---

void notify_property_list_changed() 

Emits the property_list_changed signal. This is mainly used to refresh the editor, so that the Inspector and editor plugins are properly updated.

---

bool property_can_revert(property: StringName) const 

Returns true if the given property has a custom default value. Use property_get_revert() to get the property's default value.

Note: This method is used by the Inspector dock to display a revert icon. The object must implement _property_can_revert() to customize the default value. If _property_can_revert() is not implemented, this method returns false.

---

Variant property_get_revert(property: StringName) const 

Returns the custom default value of the given property. Use property_can_revert() to check if the property has a custom default value.

Note: This method is used by the Inspector dock to display a revert icon. The object must implement _property_get_revert() to customize the default value. If _property_get_revert() is not implemented, this method returns null.

---

void remove_meta(name: StringName) 

Removes the given entry name from the object's metadata. See also has_meta(), get_meta() and set_meta().

Note: A metadata's name must be a valid identifier as per StringName.is_valid_identifier() method.

Note: Metadata that has a name starting with an underscore (_) is considered editor-only. Editor-only metadata is not displayed in the Inspector and should not be edited, although it can still be found by this method.

---

void remove_user_signal(signal: StringName) 

Removes the given user signal signal from the object. See also add_user_signal() and has_user_signal().

---

void set(property: StringName, value: Variant) 

Assigns value to the given property. If the property does not exist or the given value's type doesn't match, nothing happens.

```
var node = Node2D.new()
node.set("global_scale", Vector2(8, 2.5))
print(node.global_scale) # Prints (8.0, 2.5)
```

```
var node = new Node2D();
node.Set(Node2D.PropertyName.GlobalScale, new Vector2(8, 2.5f));
GD.Print(node.GlobalScale); // Prints (8, 2.5)
```

Note: In C#, property must be in snake_case when referring to built-in Godot properties. Prefer using the names exposed in the PropertyName class to avoid allocating a new StringName on each call.

---

void set_block_signals(enable: bool) 

If set to true, the object becomes unable to emit signals. As such, emit_signal() and signal connections will not work, until it is set to false.

---

void set_deferred(property: StringName, value: Variant) 

Assigns value to the given property, at the end of the current frame. This is equivalent to calling set() through call_deferred().

```
var node = Node2D.new()
add_child(node)
node.rotation = 1.5
node.set_deferred("rotation", 3.0)
print(node.rotation) # Prints 1.5
await get_tree().process_frame
print(node.rotation) # Prints 3.0
```

```
var node = new Node2D();
node.Rotation = 1.5f;
node.SetDeferred(Node2D.PropertyName.Rotation, 3f);
GD.Print(node.Rotation); // Prints 1.5
await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
GD.Print(node.Rotation); // Prints 3.0
```

Note: In C#, property must be in snake_case when referring to built-in Godot properties. Prefer using the names exposed in the PropertyName class to avoid allocating a new StringName on each call.

---

void set_indexed(property_path: NodePath, value: Variant) 

Assigns a new value to the property identified by the property_path. The path should be a NodePath relative to this object, and can use the colon character (:) to access nested properties.

```
var node = Node2D.new()
node.set_indexed("position", Vector2(42, 0))
node.set_indexed("position:y", -10)
print(node.position) # Prints (42.0, -10.0)
```

```
var node = new Node2D();
node.SetIndexed("position", new Vector2(42, 0));
node.SetIndexed("position:y", -10);
GD.Print(node.Position); // Prints (42, -10)
```

Note: In C#, property_path must be in snake_case when referring to built-in Godot properties. Prefer using the names exposed in the PropertyName class to avoid allocating a new StringName on each call.

---

void set_message_translation(enable: bool) 

If set to true, allows the object to translate messages with tr() and tr_n(). Enabled by default. See also can_translate_messages().

---

void set_meta(name: StringName, value: Variant) 

Adds or changes the entry name inside the object's metadata. The metadata value can be any Variant, although some types cannot be serialized correctly.

If value is null, the entry is removed. This is the equivalent of using remove_meta(). See also has_meta() and get_meta().

Note: A metadata's name must be a valid identifier as per StringName.is_valid_identifier() method.

Note: Metadata that has a name starting with an underscore (_) is considered editor-only. Editor-only metadata is not displayed in the Inspector and should not be edited, although it can still be found by this method.

---

void set_script(script: Variant) 

Attaches script to the object, and instantiates it. As a result, the script's _init() is called. A Script is used to extend the object's functionality.

If a script already exists, its instance is detached, and its property values and state are lost. Built-in property values are still kept.

---

void set_translation_domain(domain: StringName) 

Sets the name of the translation domain used by tr() and tr_n(). See also TranslationServer.

---

String to_string() 

Returns a String representing the object. Defaults to "". Override _to_string() to customize the string representation of the object.

---

String tr(message: StringName, context: StringName = &"") const 

Translates a message, using the translation catalogs configured in the Project Settings. Further context can be specified to help with the translation. Note that most Control nodes automatically translate their strings, so this method is mostly useful for formatted strings or custom drawn text.

If can_translate_messages() is false, or no translation is available, this method returns the message without changes. See set_message_translation().

For detailed examples, see Internationalizing games.

Note: This method can't be used without an Object instance, as it requires the can_translate_messages() method. To translate strings in a static context, use TranslationServer.translate().

---

String tr_n(message: StringName, plural_message: StringName, n: int, context: StringName = &"") const 

Translates a message or plural_message, using the translation catalogs configured in the Project Settings. Further context can be specified to help with the translation.

If can_translate_messages() is false, or no translation is available, this method returns message or plural_message, without changes. See set_message_translation().

The n is the number, or amount, of the message's subject. It is used by the translation system to fetch the correct plural form for the current language.

For detailed examples, see Localization using gettext.

Note: Negative and float numbers may not properly apply to some countable subjects. It's recommended to handle these cases with tr().

Note: This method can't be used without an Object instance, as it requires the can_translate_messages() method. To translate strings in a static context, use TranslationServer.translate_plural().
