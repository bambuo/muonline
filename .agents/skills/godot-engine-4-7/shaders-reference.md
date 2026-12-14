# Shading reference

- Shading language
- Built-in functions
- Shader preprocessor
- Spatial shaders
- CanvasItem shaders
- Particle shaders
- Sky shaders
- Fog shaders
- Texture blit shaders
# Shading language

## Introduction

Godot uses a shading language similar to GLSL ES 3.0. Most datatypes and
functions are supported, and the few remaining ones will likely be added over
time.

If you are already familiar with GLSL, the Godot Shader Migration
Guide is a resource that will help you
transition from regular GLSL to Godot's shading language.

## Data types

Most GLSL ES 3.0 datatypes are supported:

Type | Description
void | Void datatype, useful only for functions that return nothing.
bool | Boolean datatype, can only contain true or false.
bvec2 | Two-component vector of booleans.
bvec3 | Three-component vector of booleans.
bvec4 | Four-component vector of booleans.
int | 32 bit signed scalar integer.
ivec2 | Two-component vector of signed integers.
ivec3 | Three-component vector of signed integers.
ivec4 | Four-component vector of signed integers.
uint | Unsigned scalar integer; can't contain negative numbers.
uvec2 | Two-component vector of unsigned integers.
uvec3 | Three-component vector of unsigned integers.
uvec4 | Four-component vector of unsigned integers.
float | 32 bit floating-point scalar.
vec2 | Two-component vector of floating-point values.
vec3 | Three-component vector of floating-point values.
vec4 | Four-component vector of floating-point values.
mat2 | 2x2 matrix, in column major order.
mat3 | 3x3 matrix, in column major order.
mat4 | 4x4 matrix, in column major order.
sampler2D | Sampler type for binding 2D textures, which are read as float.
isampler2D | Sampler type for binding 2D textures, which are read as signed integer.
usampler2D | Sampler type for binding 2D textures, which are read as unsigned integer.
sampler2DArray | Sampler type for binding 2D texture arrays, which are read as float.
isampler2DArray | Sampler type for binding 2D texture arrays, which are read as signed integer.
usampler2DArray | Sampler type for binding 2D texture arrays, which are read as unsigned integer.
sampler3D | Sampler type for binding 3D textures, which are read as float.
isampler3D | Sampler type for binding 3D textures, which are read as signed integer.
usampler3D | Sampler type for binding 3D textures, which are read as unsigned integer.
samplerCube | Sampler type for binding Cubemaps, which are read as float.
samplerCubeArray | Sampler type for binding Cubemap arrays, which are read as float.
Only supported in Forward+ and Mobile, not Compatibility.
samplerExternalOES | External sampler type.
Only supported in Compatibility/Android platform.

These types can also be put inside arrays
or structs, which are also usable as function parameters
or return values. Arrays can be used as uniforms, but structs cannot.

Warning

Local variables are not initialized to a default value such as 0.0. If
you use a variable without assigning it first, it will contain whatever
value was already present at that memory location, and unpredictable visual
glitches will appear. However, uniforms and varyings are initialized to a
default value.

### Comments

The shading language supports the same comment syntax as used in C# and C++,
using // for single-line comments and /* */ for multi-line comments:

```glsl
// Single-line comment.
int a = 2;  // Another single-line comment.
/*
Multi-line comment.
The comment ends when the ending delimiter is found
(here, it's on the line below).
*/
int b = 3;
```

Additionally, you can use documentation comments that are displayed in the
inspector when hovering a shader parameter. Documentation comments are currently
only supported when placed immediately above a uniform declaration. These
documentation comments only support the multiline comment syntax
(even if used on a single line) and must use two leading asterisks
(/**) instead of just one (/*):

```glsl
/**
 * This is a documentation comment.
 * These lines will appear in the inspector when hovering the shader parameter
 * named "Something".
 * You can use [b]BBCode[/b] [i]formatting[/i] in the comment.
 */
uniform int something = 1;
/** This is a single-line documentation comment. */
uniform float something_else = 1.0;
```

The asterisks on the follow-up lines are not required, but are recommended as
per the Shaders style guide. These asterisks are automatically
stripped by the inspector, so they won't appear in the tooltip.

### Casting

Just like GLSL ES 3.0, implicit casting between scalars and vectors of the same
size but different type is not allowed. Casting of types of different size is
also not allowed. Conversion must be done explicitly via constructors.

Example:

```glsl
float a = 2; // invalid
float a = 2.0; // valid
float a = float(2); // valid
```

Default integer constants are signed, so casting is always needed to convert to
unsigned:

```glsl
int a = 2; // valid
uint a = 2; // invalid
uint a = uint(2); // valid
```

### Members

Individual scalar members of vector types are accessed via the "x", "y", "z" and
"w" members. Alternatively, using "r", "g", "b" and "a" also works and is
equivalent. Use whatever fits best for your needs.

For matrices, use the m[column][row] indexing syntax to access each scalar,
or m[column] to access a vector by column index. For example, for accessing the
y-component of the translation from a mat4 transform matrix (4th column, 2nd line) you use m[3][1] or m[3].y.

### Constructing

Construction of vector types must always pass:

```glsl
// The required amount of scalars
vec4 a = vec4(0.0, 1.0, 2.0, 3.0);
// Complementary vectors and/or scalars
vec4 a = vec4(vec2(0.0, 1.0), vec2(2.0, 3.0));
vec4 a = vec4(vec3(0.0, 1.0, 2.0), 3.0);
// A single scalar for the whole vector
vec4 a = vec4(0.0);
```

Construction of matrix types requires vectors of the same dimension as the
matrix, interpreted as columns. You can also build a diagonal matrix using matx(float) syntax.
Accordingly, mat4(1.0) is an identity matrix.

```glsl
mat2 m2 = mat2(vec2(1.0, 0.0), vec2(0.0, 1.0));
mat3 m3 = mat3(vec3(1.0, 0.0, 0.0), vec3(0.0, 1.0, 0.0), vec3(0.0, 0.0, 1.0));
mat4 identity = mat4(1.0);
```

Matrices can also be built from a matrix of another dimension. There are two
rules:

1. If a larger matrix is constructed from a smaller matrix, the additional rows
and columns are set to the values they would have in an identity matrix.
1. If a smaller matrix is constructed from a larger matrix, the top, left
submatrix of the larger matrix is used.

```glsl
mat3 basis = mat3(MODEL_MATRIX);
mat4 m4 = mat4(basis);
mat2 m2 = mat2(m4);
```

### Swizzling

It is possible to obtain any combination of components in any order, as long as
the result is another vector type (or scalar). This is easier shown than
explained:

```glsl
vec4 a = vec4(0.0, 1.0, 2.0, 3.0);
vec3 b = a.rgb; // Creates a vec3 with vec4 components.
vec3 b = a.ggg; // Also valid; creates a vec3 and fills it with a single vec4 component.
vec3 b = a.bgr; // "b" will be vec3(2.0, 1.0, 0.0).
vec3 b = a.xyz; // Also rgba, xyzw are equivalent.
vec3 b = a.stp; // And stpq (for texture coordinates).
float c = b.w; // Invalid, because "w" is not present in vec3 b.
vec3 c = b.xrt; // Invalid, mixing different styles is forbidden.
b.rrr = a.rgb; // Invalid, assignment with duplication.
b.bgr = a.rgb; // Valid assignment. "b"'s "blue" component will be "a"'s "red" and vice versa.
```

### Precision

It is possible to add precision modifiers to datatypes; use them for uniforms,
variables, arguments and varyings:

```glsl
lowp vec4 a = vec4(0.0, 1.0, 2.0, 3.0); // low precision, usually 8 bits per component mapped to 0-1
mediump vec4 a = vec4(0.0, 1.0, 2.0, 3.0); // medium precision, usually 16 bits or half float
highp vec4 a = vec4(0.0, 1.0, 2.0, 3.0); // high precision, uses full float or integer range (32 bit default)
```

Using lower precision for some operations can speed up the math involved (at the
cost of less precision). This is rarely needed in the vertex processor function
(where full precision is needed most of the time), but is often useful in the
fragment processor.

Some architectures (mainly mobile) can benefit significantly from this, but
there are downsides such as the additional overhead of conversion between
precisions. Refer to the documentation of the target architecture for further
information. In many cases, mobile drivers cause inconsistent or unexpected
behavior and it is best to avoid specifying precision unless necessary.

## Arrays

Arrays are containers for multiple variables of a similar type.

### Local arrays

Local arrays are declared in functions. They can use all of the allowed
datatypes, except samplers. The array declaration follows a C-style syntax:
[const] + [precision] + typename + identifier + [array size].

```glsl
void fragment() {
    float arr[3];
}
```

They can be initialized at the beginning like:

```glsl
float float_arr[3] = float[3] (1.0, 0.5, 0.0); // first constructor
int int_arr[3] = int[] (2, 1, 0); // second constructor
vec2 vec2_arr[3] = { vec2(1.0, 1.0), vec2(0.5, 0.5), vec2(0.0, 0.0) }; // third constructor
bool bool_arr[] = { true, true, false }; // fourth constructor - size is defined automatically from the element count
```

You can declare multiple arrays (even with different sizes) in one expression:

```glsl
float a[3] = float[3] (1.0, 0.5, 0.0),
b[2] = { 1.0, 0.5 },
c[] = { 0.7 },
d = 0.0,
e[5];
```

To access an array element, use the indexing syntax:

```glsl
float arr[3];
arr[0] = 1.0; // setter
COLOR.r = arr[0]; // getter
```

Arrays also have a built-in function .length() (not to be confused with the
built-in length() function). It doesn't accept any parameters and will
return the array's size.

```glsl
float arr[] = { 0.0, 1.0, 0.5, -1.0 };
for (int i = 0; i < arr.length(); i++) {
    // ...
}
```

Note

If you use an index either below 0 or greater than array size - the shader will
crash and break rendering. To prevent this, use length(), if, or
clamp() functions to ensure the index is between 0 and the array's
length. Always carefully test and check your code. If you pass a constant
expression or a number, the editor will check its bounds to prevent
this crash.

### Global arrays

You can declare arrays in global space as either const or uniform:

```glsl
shader_type spatial;
const lowp vec3 v[1] = lowp vec3[1] ( vec3(0, 0, 1) );
uniform lowp vec3 w[1];
void fragment() {
  ALBEDO = v[0] + w[0];
}
```

Note

Global arrays use the same syntax as local arrays, except with a const
or uniform added to their declaration. Note that uniform arrays can't
have a default value.

## Constants

Use the const keyword before the variable declaration to make that variable
immutable, which means that it cannot be modified. All basic types, except
samplers can be declared as constants. Accessing and using a constant value is
slightly faster than using a uniform. Constants must be initialized at their
declaration.

```glsl
const vec2 a = vec2(0.0, 1.0);
vec2 b;
a = b; // invalid
b = a; // valid
```

Constants cannot be modified and additionally cannot have hints, but multiple of
them (if they have the same type) can be declared in a single expression e.g

```glsl
const vec2 V1 = vec2(1, 1), V2 = vec2(2, 2);
```

Similar to variables, arrays can also be declared with const.

```glsl
const float arr[] = { 1.0, 0.5, 0.0 };
arr[0] = 1.0; // invalid
COLOR.r = arr[0]; // valid
```

Constants can be declared both globally (outside of any function) or locally
(inside a function). Global constants are useful when you want to have access to
a value throughout your shader that does not need to be modified. Like uniforms,
global constants are shared between all shader stages, but they are not
accessible outside of the shader.

```glsl
shader_type spatial;
const float GOLDEN_RATIO = 1.618033988749894;
```

Constants of the float type must be initialized using . notation after the
decimal part or by using the scientific notation. The optional f post-suffix is
also supported.

```glsl
float a = 1.0;
float b = 1.0f; // same, using suffix for clarity
float c = 1e-1; // gives 0.1 by using the scientific notation
```

Constants of the uint (unsigned int) type must have a u suffix to differentiate them from signed integers.
Alternatively, this can be done by using the uint(x) built-in conversion function.

```glsl
uint a = 1u;
uint b = uint(1);
```

## Structs

Structs are compound types which can be used for better abstraction of shader
code. You can declare them at the global scope like:

```glsl
struct PointLight {
    vec3 position;
    vec3 color;
    float intensity;
};
```

After declaration, you can instantiate and initialize them like:

```glsl
void fragment()
{
    PointLight light;
    light.position = vec3(0.0);
    light.color = vec3(1.0, 0.0, 0.0);
    light.intensity = 0.5;
}
```

Or use struct constructor for same purpose:

```glsl
PointLight light = PointLight(vec3(0.0), vec3(1.0, 0.0, 0.0), 0.5);
```

Structs may contain other struct or array, you can also instance them as global
constant:

```glsl
shader_type spatial;
...
struct Scene {
    PointLight lights[2];
};
const Scene scene = Scene(PointLight[2](PointLight(vec3(0.0, 0.0, 0.0), vec3(1.0, 0.0, 0.0), 1.0), PointLight(vec3(0.0, 0.0, 0.0), vec3(1.0, 0.0, 0.0), 1.0)));
void fragment()
{
    ALBEDO = scene.lights[0].color;
}
```

You can also pass them to functions:

```glsl
shader_type canvas_item;
...
Scene construct_scene(PointLight light1, PointLight light2) {
    return Scene({light1, light2});
}
void fragment()
{
    COLOR.rgb = construct_scene(PointLight(vec3(0.0, 0.0, 0.0), vec3(1.0, 0.0, 0.0), 1.0), PointLight(vec3(0.0, 0.0, 0.0), vec3(1.0, 0.0, 1.0), 1.0)).lights[0].color;
}
```

## Operators

Godot shading language supports the same set of operators as GLSL ES 3.0. Below
is the list of them in precedence order:

Precedence | Class | Operator
1 (highest) | parenthetical grouping | ()
2 | unary | +, -, !, ~
3 | multiplicative | /, *, %
4 | additive | +, -
5 | bit-wise shift | <<, >>
6 | relational | <, >, <=, >=
7 | equality | ==, !=
8 | bit-wise AND | &
9 | bit-wise exclusive OR | ^
10 | bit-wise inclusive OR | |
11 | logical AND | &&
12 (lowest) | logical inclusive OR | ||

Note

Most operators that accept vectors or matrices (multiplication, division, etc) operate component-wise, meaning the function
is applied to the first value of each vector and then on the second value of each vector, etc. Some examples:

Operation | Equivalent Scalar Operation
vec3(4, 5, 6) + 2 | vec3(4 + 2, 5 + 2, 6 + 2)
vec2(3, 4) * vec2(10, 20) | vec2(3 * 10, 4 * 20)
mat2(vec2(1, 2), vec2(3, 4)) + 10 | mat2(vec2(1 + 10, 2 + 10), vec2(3 + 10, 4 + 10))

The GLSL Language Specification [http://www.opengl.org/registry/doc/GLSLangSpec.4.30.6.pdf] says under section 5.10 Vector and Matrix Operations:

> With a few exceptions, operations are component-wise. Usually, when an operator operates on a
> vector or matrix, it is operating independently on each component of the vector or matrix,
> in a component-wise fashion. [...] The exceptions are matrix multiplied by vector,
> vector multiplied by matrix, and matrix multiplied by matrix. These do not operate component-wise,
> but rather perform the correct linear algebraic multiply.

## Flow control

Godot Shading language supports the most common types of flow control:

```glsl
// `if`, `else if` and `else`.
if (cond) {
} else if (other_cond) {
} else {
}
// Ternary operator.
// This is an expression that behaves like `if`/`else` and returns the value.
// If `cond` evaluates to `true`, `result` will be `9`.
// Otherwise, `result` will be `5`.
int result = cond ? 9 : 5;
// `switch`.
switch (i) { // `i` should be a signed integer expression.
    case -1:
        break;
    case 0:
        return; // `break` or `return` to avoid running the next `case`.
    case 1: // Fallthrough (no `break` or `return`): will run the next `case`.
    case 2:
        break;
    //...
    default: // Only run if no `case` above matches. Optional.
        break;
}
// `for` loop. Best used when the number of elements to iterate on
// is known in advance.
for (int i = 0; i < 10; i++) {
}
// `while` loop. Best used when the number of elements to iterate on
// is not known in advance.
while (cond) {
}
// `do while`. Like `while`, but always runs at least once even if `cond`
// never evaluates to `true`.
do {
} while (cond);
```

Keep in mind that in modern GPUs, an infinite loop can exist and can freeze
your application (including editor). Godot can't protect you from this, so be
careful not to make this mistake!

Also, when comparing floating-point values against a number, make sure to
compare them against a range instead of an exact number.

A comparison like if (value == 0.3) may not evaluate to true.
Floating-point math is often approximate and can defy expectations. It can also
behave differently depending on the hardware.

Don't do this.

```glsl
float value = 0.1 + 0.2;
// May not evaluate to `true`!
if (value == 0.3) {
    // ...
}
```

Instead, always perform a range comparison with an epsilon value. The larger the
floating-point number (and the less precise the floating-point number), the
larger the epsilon value should be.

```glsl
const float EPSILON = 0.0001;
if (value >= 0.3 - EPSILON && value <= 0.3 + EPSILON) {
    // ...
}
```

See floating-point-gui.de [https://floating-point-gui.de/] for more
information.

## Discarding

Fragment, light, and custom functions (called from fragment or light) can use the
discard keyword. If used, the fragment is discarded and nothing is written.

Beware that discard has a performance cost when used, as it will prevent the
depth prepass from being effective on any surfaces using the shader. Also, a
discarded pixel still needs to be rendered in the vertex shader, which means a
shader that uses discard on all of its pixels is still more expensive to
render compared to not rendering any object in the first place.

## Functions

It is possible to define functions in a Godot shader. They use the following
syntax:

```glsl
ret_type func_name(args) {
    return ret_type; // if returning a value
}
// a more specific example:
int sum2(int a, int b) {
    return a + b;
}
```

You can only use functions that have been defined above (higher in the editor)
the function from which you are calling them. Redefining a function that has
already been defined above (or is a built-in function name) will cause an error.

Function arguments can have special qualifiers:

- in: Means the argument is only for reading (default).
- out: Means the argument is only for writing.
- inout: Means the argument is fully passed via reference.
- const: Means the argument is a constant and cannot be changed, may be
combined with in qualifier.

Example below:

```glsl
void sum2(int a, int b, inout int result) {
    result = a + b;
}
```

Function overloading is supported. You can define multiple functions with the same
name, but different arguments. Note that implicit casting in overloaded
function calls is not allowed, such as from int to float (1 to 1.0).

```glsl
vec3 get_color(int t) {
    return vec3(1, 0, 0); // Red color.
}
vec3 get_color(float t) {
    return vec3(0, 1, 0); // Green color.
}
void fragment() {
    vec3 red = get_color(1);
    vec3 green = get_color(1.0);
}
```

## Varyings

To send data from the vertex to the fragment (or light) processor function, varyings are
used. They are set for every primitive vertex in the vertex processor, and the
value is interpolated for every pixel in the fragment processor.

```glsl
shader_type spatial;
varying vec3 some_color;
void vertex() {
    some_color = NORMAL; // Make the normal the color.
}
void fragment() {
    ALBEDO = some_color;
}
void light() {
    DIFFUSE_LIGHT = some_color * 100; // optionally
}
```

Varying can also be an array:

```glsl
shader_type spatial;
varying float var_arr[3];
void vertex() {
    var_arr[0] = 1.0;
    var_arr[1] = 0.0;
}
void fragment() {
    ALBEDO = vec3(var_arr[0], var_arr[1], var_arr[2]); // red color
}
```

It's also possible to send data from fragment to light processors using varying keyword. To do so you can assign it in the fragment and later use it in the light function.

```glsl
shader_type spatial;
varying vec3 some_light;
void fragment() {
    some_light = ALBEDO * 100.0; // Make a shining light.
}
void light() {
    DIFFUSE_LIGHT = some_light;
}
```

Note that varying may not be assigned in custom functions or a light processor function like:

```glsl
shader_type spatial;
varying float test;
void foo() {
    test = 0.0; // Error.
}
void vertex() {
    test = 0.0;
}
void light() {
    test = 0.0; // Error too.
}
```

This limitation was introduced to prevent incorrect usage before initialization.

## Interpolation qualifiers

Certain values are interpolated during the shading pipeline. You can modify how
these interpolations are done by using interpolation qualifiers.

```glsl
shader_type spatial;
varying flat vec3 our_color;
void vertex() {
    our_color = COLOR.rgb;
}
void fragment() {
    ALBEDO = our_color;
}
```

There are two possible interpolation qualifiers:

Qualifier | Description
flat | The value is not interpolated.
smooth | The value is interpolated in a perspective-correct fashion. This is the default.

## Uniforms

Passing values to shaders is possible with uniforms, which are defined in the
global scope of the shader, outside of functions. When a shader is later
assigned to a material, the uniforms will appear as editable parameters in the
material's inspector. Uniforms can't be written from within the shader. Any
data type except for void can be a uniform.

```glsl
shader_type spatial;
uniform float some_value;
uniform vec3 colors[3];
```

You can set uniforms in the editor in the material's inspector. Alternately, you
can set them from code.

### Uniform hints

Godot provides optional uniform hints to make the compiler understand what the
uniform is used for, and how the editor should allow users to modify it.

```glsl
shader_type spatial;
uniform vec4 color : source_color;
uniform float amount : hint_range(0, 1);
uniform vec4 other_color : source_color = vec4(1.0); // Default values go after the hint.
uniform sampler2D image : source_color;
```

Uniforms can also be assigned default values:

```glsl
shader_type spatial;
uniform vec4 some_vector = vec4(0.0);
uniform vec4 some_color : source_color = vec4(1.0);
```

Note that when adding a default value and a hint, the default value goes after the hint.

Full list of uniform hints below:

Type | Hint | Description
vec3, vec4 | source_color | Used as color.
int | hint_enum("String1", "String2") | Displays int input as a dropdown widget in the editor.
int, float | hint_range(min, max[, step]) | Restricted to values in a range (with min/max/step).
sampler2D | source_color | Used as albedo color.
sampler2D | hint_normal | Used as normalmap.
sampler2D | hint_default_white | As value or albedo color, default to opaque white.
sampler2D | hint_default_black | As value or albedo color, default to opaque black.
sampler2D | hint_default_transparent | As value or albedo color, default to transparent black.
sampler2D | hint_anisotropy | As flowmap, default to right.
sampler2D | hint_roughness[_r, _g, _b, _a, _normal, _gray] | Used for roughness limiter on import (attempts reducing specular aliasing).
_normal is a normal map that guides the roughness limiter,
with roughness increasing in areas that have high-frequency detail.
sampler2D | filter[_nearest, _linear][_mipmap][_anisotropic] | Enabled specified texture filtering.
sampler2D | repeat[_enable, _disable] | Enabled texture repeating.
sampler2D | hint_screen_texture | Texture is the screen texture.
sampler2D | hint_depth_texture | Texture is the depth texture.
sampler2D | hint_normal_roughness_texture | Texture is the normal roughness texture (only supported in Forward+).

#### Using hint_enum

You can access int values as a readable dropdown widget using the hint_enum uniform:

```gdscript
uniform int noise_type : hint_enum("OpenSimplex2", "Cellular", "Perlin", "Value") = 0;
```

You can assign explicit values to the hint_enum uniform using colon syntax similar to GDScript:

```gdscript
uniform int character_speed: hint_enum("Slow:30", "Average:60", "Very Fast:200") = 60;
```

The value will be stored as an integer, corresponding to the index of the selected
option (i.e. 0, 1, or 2) or the value assigned by colon syntax
(i.e. 30, 60, or 200). When setting the value with
set_shader_parameter(), you must use the integer value, not the String
name.

#### Using source_color

Any texture which contains sRGB color data requires a source_color hint
in order to be correctly sampled. This is because Godot renders in linear
color space, but some textures contain sRGB color data. If this hint is not
used, the texture will appear washed out.

Albedo and color textures should typically have a source_color hint. Normal,
roughness, metallic, and height textures typically do not need a source_color
hint.

Using source_color hint is required in the Forward+ and Mobile renderers,
and in canvas_item shaders when HDR 2D
is enabled. The source_color hint is optional for the Compatibility renderer,
and for canvas_item shaders if HDR 2D is disabled. However, it is
recommended to always use the source_color hint, because it works even
if you change renderers or disable HDR 2D.

### Uniform groups

To group multiple uniforms in a section in the inspector, you can use a
group_uniform keyword like this:

```glsl
group_uniforms MyGroup;
uniform sampler2D test;
```

You can close the group by using:

```glsl
group_uniforms;
```

The syntax also supports subgroups (it's not mandatory to declare the base group before this):

```glsl
group_uniforms MyGroup.MySubgroup;
```

### Global uniforms

Sometimes, you want to modify a parameter in many different shaders at once.
With a regular uniform, this takes a lot of work as all these shaders need to be
tracked and the uniform needs to be set for each of them. Global uniforms allow
you to create and update uniforms that will be available in all shaders, in
every shader type (canvas_item, spatial, particles, sky and
fog).

Global uniforms are especially useful for environmental effects that affect many
objects in a scene, like having foliage bend when the player is nearby, or having
objects move with the wind.

Note

Global uniforms are not the same as global scope for an individual
shader. While regular uniforms are defined outside of shader functions and are
therefore the global scope of the shader, global uniforms are global to all
shaders in the entire project (but within each shader, are also in the global
scope).

To create a global uniform, open the Project Settings then go to the
Shader Globals tab. Specify a name for the uniform (case-sensitive) and a
type, then click Add in the top-right corner of the dialog. You can then
edit the value assigned to the uniform by clicking the value in the list of
uniforms:

![Adding a global uniform in the Shader Globals tab of the Project Settings](../../../_images/shading_language_adding_global_uniforms.png)

Adding a global uniform in the Shader Globals tab of the Project Settings

After creating a global uniform, you can use it in a shader as follows:

```glsl
shader_type canvas_item;
global uniform vec4 my_color;
void fragment() {
    COLOR = my_color.rgb;
}
```

Note that the global uniform must exist in the Project Settings at the time
the shader is saved, or compilation will fail. While you can assign a default
value using global uniform vec4 my_color = ... in the shader code, it will
be ignored as the global uniform must always be defined in the Project Settings
anyway.

To change the value of a global uniform at runtime, use the
RenderingServer.global_shader_parameter_set
method in a script:

```gdscript
RenderingServer.global_shader_parameter_set("my_color", Color(0.3, 0.6, 1.0))
```

Assigning global uniform values can be done as many times as desired without
impacting performance, as setting data doesn't require synchronization between
the CPU and GPU.

You can also add or remove global uniforms at runtime:

```gdscript
RenderingServer.global_shader_parameter_add("my_color", RenderingServer.GLOBAL_VAR_TYPE_COLOR, Color(0.3, 0.6, 1.0))
RenderingServer.global_shader_parameter_remove("my_color")
```

Adding or removing global uniforms at runtime has a performance cost, although
it's not as pronounced compared to getting global uniform values from a script
(see the warning below).

Warning

While you can query the value of a global uniform at runtime in a script
using RenderingServer.global_shader_parameter_get("uniform_name"), this
has a large performance penalty as the rendering thread needs to synchronize
with the calling thread.

Therefore, it's not recommended to read global shader uniform values
continuously in a script. If you need to read values in a script after
setting them, consider creating an autoload
where you store the values you need to query at the same time you're setting
them as global uniforms.

### Per-instance uniforms

Note

Per-instance uniforms are available in both canvas_item (2D) and spatial (3D) shaders.

Sometimes, you want to modify a parameter on each node using the material. As an
example, in a forest full of trees, when you want each tree to have a slightly
different color that is editable by hand. Without per-instance uniforms, this
requires creating a unique material for each tree (each with a slightly
different hue). This makes material management more complex, and also has a
performance overhead due to the scene requiring more unique material instances.
Vertex colors could also be used here, but they'd require creating unique copies
of the mesh for each different color, which also has a performance overhead.

Per-instance uniforms are set on each GeometryInstance3D, rather than on each
Material instance. Take this into account when working with meshes that have
multiple materials assigned to them, or MultiMesh setups.

```glsl
shader_type spatial;
// Provide a hint to edit as a color. Optionally, a default value can be provided.
// If no default value is provided, the type's default is used (e.g. opaque black for colors).
instance uniform vec4 my_color : source_color = vec4(1.0, 0.5, 0.0, 1.0);
void fragment() {
    ALBEDO = my_color.rgb;
}
```

After saving the shader, you can change the per-instance uniform's value using
the inspector:

![Setting a per-instance uniform's value in the GeometryInstance3D section of the inspector](../../../_images/shading_language_per_instance_uniforms_inspector.png)

Setting a per-instance uniform's value in the GeometryInstance3D section of the inspector

Per-instance uniform values can also be set at runtime using
set_instance_shader_parameter
method on a node that inherits from GeometryInstance3D:

```gdscript
$MeshInstance3D.set_instance_shader_parameter("my_color", Color(0.3, 0.6, 1.0))
```

When using per-instance uniforms, there are some restrictions you should be aware of:

- Per-instance uniforms do not support textures or arrays, only regular scalar and
vector types. As a workaround, you can pass a texture array as a regular uniform,
then pass the index of the texture to be drawn using a per-instance uniform.

Note

> In GLSL versions before 4.0 (i.e. GLSL 3.3 and lower), you cannot directly index
> a texture array using a per-instance uniform, as sampler arrays can only be indexed by
> compile-time constant expressions. This affects shaders compiled with the Compatibility
> renderer.
> If you are affected, use the switch statement to select the texture:

```glsl
uniform sampler2D texture_array[2];
instance uniform int texture_index;
void fragment() {
    vec4 color;
    switch (texture_index) {
        case 0:
            color = texture(texture_array[0], UV);
            break;
        case 1:
            color = texture(texture_array[1], UV);
            break;
    }
    COLOR = color;
}
```

- There is a practical maximum limit of 16 instance uniforms per shader.
- If your mesh uses multiple materials, the parameters for the first mesh
material found will "win" over the subsequent ones, unless they have the same
name, index and type. In this case, all parameters are affected correctly.
- If you run into the above situation, you can avoid clashes by manually
specifying the index (0-15) of the instance uniform by using the
instance_index hint:

```glsl
instance uniform vec4 my_color : source_color, instance_index(5);
```

### Setting uniforms from code

You can set uniforms from GDScript using the
set_shader_parameter()
method:

```gdscript
material.set_shader_parameter("some_value", some_value)
material.set_shader_parameter("colors", [Vector3(1, 0, 0), Vector3(0, 1, 0), Vector3(0, 0, 1)])
```

Note

The first argument to set_shader_parameter() is the name of the uniform
in the shader. It must match exactly to the name of the uniform in
the shader or else it will not be recognized.

GDScript uses different variable types than GLSL does, so when passing variables
from GDScript to shaders, Godot converts the type automatically. Below is a
table of the corresponding types:

GLSL type | GDScript type | Notes
bool | bool |
bvec2 | int | Bitwise packed int where bit 0 (LSB) corresponds to x.
For example, a bvec2 of (bx, by) could be created in
the following way:
bvec2_input: int = (int(bx)) | (int(by) << 1)
bvec3 | int | Bitwise packed int where bit 0 (LSB) corresponds to x.
bvec4 | int | Bitwise packed int where bit 0 (LSB) corresponds to x.
int | int |
ivec2 | Vector2i |
ivec3 | Vector3i |
ivec4 | Vector4i |
uint | int |
uvec2 | Vector2i |
uvec3 | Vector3i |
uvec4 | Vector4i |
float | float |
vec2 | Vector2 |
vec3 | Vector3, Color | When Color is used, it will be interpreted as (r, g, b).
vec4 | Vector4, Color,
Rect2, Plane,
Quaternion | When Color is used, it will be interpreted as (r, g, b, a).
When Rect2 is used, it will be interpreted as
(position.x, position.y, size.x, size.y).
When Plane is used it will be interpreted as
(normal.x, normal.y, normal.z, d).
mat2 | Transform2D |
mat3 | Basis |
mat4 | Projection,
Transform3D | When a Transform3D is used, the w Vector is set to the
identity.
sampler2D | Texture2D |
isampler2D | Texture2D |
usampler2D | Texture2D |
sampler2DArray | Texture2DArray |
isampler2DArray | Texture2DArray |
usampler2DArray | Texture2DArray |
sampler3D | Texture3D |
isampler3D | Texture3D |
usampler3D | Texture3D |
samplerCube | Cubemap | See Changing import type for
instructions on importing cubemaps for use in Godot.
samplerCubeArray | CubemapArray | Only supported in Forward+ and Mobile, not Compatibility.
samplerExternalOES | ExternalTexture | Only supported in Compatibility/Android platform.

Note

Be careful when setting shader uniforms from GDScript, since no error
will be thrown if the type does not match. Your shader will just exhibit
undefined behavior. Specifically, this includes setting a GDScript
int/float (64 bit) into a Godot shader language int/float (32 bit).
This may lead to unintended consequences in cases where high
precision is required.

### Uniform limits

There is a limit to the total size of shader uniforms that you can use
in a single shader. On most desktop platforms, this limit is 65536
bytes, or 4096 vec4 uniforms. On mobile platforms, the limit is
typically 16384 bytes, or 1024 vec4 uniforms. Vector uniforms
smaller than a vec4, such as vec2 or vec3, are padded to
the size of a vec4. Scalar uniforms such as int or float
are not padded, and bool is padded to the size of an int.

Arrays count as the total size of their contents. If you need a uniform
array that is larger than this limit, consider packing the data into a
texture instead, since the contents of a texture do not count towards
this limit, only the size of the sampler uniform.

## Built-in variables

A large number of built-in variables are available, like UV, COLOR and
VERTEX. What variables are available depends on the type of shader
(spatial, canvas_item, particle, etc) and the
function used (vertex, fragment, light, start, process,
sky, or fog). For a list of the built-in variables that are available,
please see the corresponding pages:

- Spatial shaders
- Canvas item shaders
- Particle shaders
- Sky shaders
- Fog shaders

## Built-in functions

A large number of built-in functions are supported, conforming to GLSL ES 3.0.
See the Built-in functions page for details.
# Built-in functions

Godot supports a large number of built-in functions, conforming roughly to the
GLSL ES 3.0 specification.

Note

The following type aliases only used in documentation to reduce repetitive function declarations.
They can each refer to any of several actual types.

alias | actual types | glsl documentation alias
vec_type | float, vec2, vec3, or vec4 | genType
vec_int_type | int, ivec2, ivec3, or ivec4 | genIType
vec_uint_type | uint, uvec2, uvec3, or uvec4 | genUType
vec_bool_type | bool, bvec2, bvec3, or bvec4 | genBType
mat_type | mat2, mat3, or mat4 | mat
gvec4_type | vec4, ivec4, or uvec4 | gvec4
gsampler2D | sampler2D, isampler2D, or uSampler2D | gsampler2D
gsampler2DArray | sampler2DArray, isampler2DArray, or uSampler2DArray | gsampler2DArray
gsampler3D | sampler3D, isampler3D, or uSampler3D | gsampler3D

If any of these are specified for multiple parameters, they must all be the same type unless otherwise noted.

Note

Many functions that accept one or more vectors or matrices perform the described function on each component of the vector/matrix.
Some examples:

Operation | Equivalent Scalar Operation
sqrt(vec2(4, 64)) | vec2(sqrt(4), sqrt(64))
min(vec2(3, 4), 1) | vec2(min(3, 1), min(4, 1))
min(vec3(1, 2, 3),vec3(5, 1, 3)) | vec3(min(1, 5), min(2, 1), min(3, 3))
pow(vec3(3, 8, 5 ), 2) | vec3(pow(3, 2), pow(8, 2), pow(5, 2))
pow(vec3(3, 8, 5), vec3(1, 2, 4)) | vec3(pow(3, 1), pow(8, 2), pow(5, 4))

The GLSL Language Specification [http://www.opengl.org/registry/doc/GLSLangSpec.4.30.6.pdf] says under section 5.10 Vector and Matrix Operations:

> With a few exceptions, operations are component-wise. Usually, when an operator operates on a
> vector or matrix, it is operating independently on each component of the vector or matrix,
> in a component-wise fashion. [...] The exceptions are matrix multiplied by vector,
> vector multiplied by matrix, and matrix multiplied by matrix. These do not operate component-wise,
> but rather perform the correct linear algebraic multiply.

These function descriptions are adapted and modified from
official OpenGL documentation [https://registry.khronos.org/OpenGL-Refpages/gl4/]
originally published by Khronos Group under the
Open Publication License [https://opencontent.org/openpub].
Each function description links to the corresponding official OpenGL
documentation. Modification history for this page can be found on
GitHub [https://github.com/godotengine/godot-docs/blob/master/tutorials/shaders/shader_reference/shader_functions.rst].

---

## Trigonometric functions

Return Type | Function | Description / Return value
vec_type | radians(vec_type degrees) | Convert degrees to radians.
vec_type | degrees(vec_type radians) | Convert radians to degrees.
vec_type | sin(vec_type x) | Sine.
vec_type | cos(vec_type x) | Cosine.
vec_type | tan(vec_type x) | Tangent.
vec_type | asin(vec_type x) | Arc sine.
vec_type | acos(vec_type x) | Arc cosine.
vec_type
vec_type | atan(vec_type y_over_x)
atan(vec_type y, vec_type x) | Arc tangent.
vec_type | sinh(vec_type x) | Hyperbolic sine.
vec_type | cosh(vec_type x) | Hyperbolic cosine.
vec_type | tanh(vec_type x) | Hyperbolic tangent.
vec_type | asinh(vec_type x) | Arc hyperbolic sine.
vec_type | acosh(vec_type x) | Arc hyperbolic cosine.
vec_type | atanh(vec_type x) | Arc hyperbolic tangent.

### Trigonometric function descriptions

vec_type radians(vec_type degrees) 

> Component-wise Function.
> Converts a quantity specified in degrees into radians, with the formula
> degrees * (PI / 180).
>
> param degrees:
> The quantity, in degrees, to be converted to radians.
>
> return:
> The input degrees converted to radians.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/radians.xhtml

---

vec_type degrees(vec_type radians) 

> Component-wise Function.
> Converts a quantity specified in radians into degrees, with the formula
> radians * (180 / PI)
>
> param radians:
> The quantity, in radians, to be converted to degrees.
>
> return:
> The input radians converted to degrees.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/degrees.xhtml

---

vec_type sin(vec_type angle) 

> Component-wise Function.
> Returns the trigonometric sine of angle.
>
> param angle:
> The quantity, in radians, of which to return the sine.
>
> return:
> The sine of angle.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/sin.xhtml

---

vec_type cos(vec_type angle) 

> Component-wise Function.
> Returns the trigonometric cosine of angle.
>
> param angle:
> The quantity, in radians, of which to return the cosine.
>
> return:
> The cosine of angle.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/cos.xhtml

---

vec_type tan(vec_type angle) 

> Component-wise Function.
> Returns the trigonometric tangent of angle.
>
> param angle:
> The quantity, in radians, of which to return the tangent.
>
> return:
> The tangent of angle.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/tan.xhtml

---

vec_type asin(vec_type x) 

> Component-wise Function.
> Arc sine, or inverse sine.
> Calculates the angle whose sine is x and is in the range [-PI/2, PI/2].
> The result is undefined if x < -1 or x > 1.
>
> param x:
> The value whose arc sine to return.
>
> return:
> The angle whose trigonometric sine is x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/asin.xhtml

---

vec_type acos(vec_type x) 

> Component-wise Function.
> Arc cosine, or inverse cosine.
> Calculates the angle whose cosine is x and is in the range [0, PI].
> The result is undefined if x < -1 or x > 1.
>
> param x:
> The value whose arc cosine to return.
>
> return:
> The angle whose trigonometric cosine is x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/acos.xhtml

---

vec_type atan(vec_type y_over_x) 

> Component-wise Function.
> Calculates the arc tangent given a tangent value of y/x.
>
> Note
> Because of the sign ambiguity, the function cannot determine with certainty in
> which quadrant the angle falls only by its tangent value. If you need to know the
> quadrant, use atan(vec_type y, vec_type x).
>
>
> param y_over_x:
> The fraction whose arc tangent to return.
>
> return:
> The trigonometric arc-tangent of y_over_x and is
> in the range [-PI/2, PI/2].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/atan.xhtml

---

vec_type atan(vec_type y, vec_type x) 

> Component-wise Function.
> Calculates the arc tangent given a numerator and denominator. The signs of
> y and x are used to determine the quadrant that the angle lies in.
> The result is undefined if x == 0.
> Equivalent to atan2() in GDScript.
>
> param y:
> The numerator of the fraction whose arc tangent to return.
>
> param x:
> The denominator of the fraction whose arc tangent to return.
>
> return:
> The trigonometric arc tangent of y/x and is in
> the range [-PI, PI].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/atan.xhtml

---

vec_type sinh(vec_type x) 

> Component-wise Function.
> Calculates the hyperbolic sine using (e^x - e^-x)/2.
>
> param x:
> The value whose hyperbolic sine to return.
>
> return:
> The hyperbolic sine of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/sinh.xhtml

---

vec_type cosh(vec_type x) 

> Component-wise Function.
> Calculates the hyperbolic cosine using (e^x + e^-x)/2.
>
> param x:
> The value whose hyperbolic cosine to return.
>
> return:
> The hyperbolic cosine of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/cosh.xhtml

---

vec_type tanh(vec_type x) 

> Component-wise Function.
> Calculates the hyperbolic tangent using sinh(x)/cosh(x).
>
> param x:
> The value whose hyperbolic tangent to return.
>
> return:
> The hyperbolic tangent of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/tanh.xhtml

---

vec_type asinh(vec_type x) 

> Component-wise Function.
> Calculates the arc hyperbolic sine of x, or the inverse of sinh.
>
> param x:
> The value whose arc hyperbolic sine to return.
>
> return:
> The arc hyperbolic sine of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/asinh.xhtml

---

vec_type acosh(vec_type x) 

> Component-wise Function.
> Calculates the arc hyperbolic cosine of x, or the non-negative inverse of cosh.
> The result is undefined if x < 1.
>
> param x:
> The value whose arc hyperbolic cosine to return.
>
> return:
> The arc hyperbolic cosine of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/acosh.xhtml

---

vec_type atanh(vec_type x) 

> Component-wise Function.
> Calculates the arc hyperbolic tangent of x, or the inverse of tanh.
> The result is undefined if abs(x) > 1.
>
> param x:
> The value whose arc hyperbolic tangent to return.
>
> return:
> The arc hyperbolic tangent of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/atanh.xhtml

---

## Exponential and math functions

Return Type | Function | Description / Return value
vec_type | pow(vec_type x, vec_type y) | Power (undefined if x < 0 or if x == 0 and y <= 0).
vec_type | exp(vec_type x) | Base-e exponential.
vec_type | exp2(vec_type x) | Base-2 exponential.
vec_type | log(vec_type x) | Natural (base-e) logarithm.
vec_type | log2(vec_type x) | Base-2 logarithm.
vec_type | sqrt(vec_type x) | Square root.
vec_type | inversesqrt(vec_type x) | Inverse square root.
vec_type
vec_int_type | abs(vec_type x)
abs(vec_int_type x) | Absolute value (returns positive value if negative).
vec_type | sign(vec_type x) | Returns 1.0 if positive, -1.0 if negative,
0.0 otherwise.
vec_int_type | sign(vec_int_type x) | Returns 1 if positive, -1 if negative,
0 otherwise.
vec_type | floor(vec_type x) | Rounds to the integer below.
vec_type | round(vec_type x) | Rounds to the nearest integer.
vec_type | roundEven(vec_type x) | Rounds to the nearest even integer.
vec_type | trunc(vec_type x) | Truncation.
vec_type | ceil(vec_type x) | Rounds to the integer above.
vec_type | fract(vec_type x) | Fractional (returns x - floor(x)).
vec_type
vec_type | mod(vec_type x, vec_type y)
mod(vec_type x, float y) | Modulo (division remainder).
vec_type | modf(vec_type x, out vec_type i) | Fractional of x, with i as integer part.
vec_type
vec_type
vec_int_type
vec_int_type
vec_uint_type
vec_uint_type | min(vec_type a, vec_type b)
min(vec_type a, float b)
min(vec_int_type a, vec_int_type b)
min(vec_int_type a, int b)
min(vec_uint_type a, vec_uint_type b)
min(vec_uint_type a, uint b) | Lowest value between a and b.
vec_type
vec_type
vec_int_type
vec_int_type
vec_uint_type
vec_uint_type | max(vec_type a, vec_type b)
max(vec_type a, float b)
max(vec_int_type a, vec_int_type b)
max(vec_int_type a, int b)
max(vec_uint_type a, vec_uint_type b)
max(vec_uint_type a, uint b) | Highest value between a and b.
vec_type
vec_type
vec_int_type
vec_int_type
vec_uint_type
vec_uint_type | clamp(vec_type x, vec_type min, vec_type max)
clamp(vec_type x, float min, float max)
clamp(vec_int_type x, vec_int_type min, vec_int_type max)
clamp(vec_int_type x, int min, int max)
clamp(vec_uint_type x, vec_uint_type min, vec_uint_type max)
clamp(vec_uint_type x, uint min, uint max) | Clamps x between min and max (inclusive).
vec_type
vec_type
vec_type | mix(vec_type a, vec_type b, vec_type c)
mix(vec_type a, vec_type b, float c)
mix(vec_type a, vec_type b, vec_bool_type c) | Linear interpolate between a and b by c.
vec_type | fma(vec_type a, vec_type b, vec_type c) | Fused multiply-add operation: (a * b + c)
vec_type
vec_type | step(vec_type a, vec_type b)
step(float a, vec_type b) | b < a ? 0.0 : 1.0
vec_type
vec_type | smoothstep(vec_type a, vec_type b, vec_type c)
smoothstep(float a, float b, vec_type c) | Hermite interpolate between a and b by c.
vec_bool_type | isnan(vec_type x) | Returns true if scalar or vector component is NaN.
vec_bool_type | isinf(vec_type x) | Returns true if scalar or vector component is INF.
vec_int_type | floatBitsToInt(vec_type x) | float to int bit copying, no conversion.
vec_uint_type | floatBitsToUint(vec_type x) | float to uint bit copying, no conversion.
vec_type | intBitsToFloat(vec_int_type x) | int to float bit copying, no conversion.
vec_type | uintBitsToFloat(vec_uint_type x) | uint to float bit copying, no conversion.

### Exponential and math function descriptions

vec_type pow(vec_type x, vec_type y) 

> Component-wise Function.
> Raises x to the power of y.
> The result is undefined if x < 0 or  if x == 0 and y <= 0.
>
> param x:
> The value to be raised to the power y.
>
> param y:
> The power to which x will be raised.
>
> return:
> The value of x raised to the y power.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/pow.xhtml

---

vec_type exp(vec_type x) 

> Component-wise Function.
> Raises e to the power of x, or the the natural exponentiation.
> Equivalent to pow(e, x).
>
> param x:
> The value to exponentiate.
>
> return:
> The natural exponentiation of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/exp.xhtml

---

vec_type exp2(vec_type x) 

> Component-wise Function.
> Raises 2 to the power of x.
> Equivalent to pow(2.0, x).
>
> param x:
> The value of the power to which 2 will be raised.
>
> return:
> 2 raised to the power of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/exp2.xhtml

---

vec_type log(vec_type x) 

> Component-wise Function.
> Returns the natural logarithm of x, i.e. the value y which satisfies x == pow(e, y).
> The result is undefined if x <= 0.
>
> param x:
> The value of which to take the natural logarithm.
>
> return:
> The natural logarithm of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/log.xhtml

---

vec_type log2(vec_type x) 

> Component-wise Function.
> Returns the base-2 logarithm of x, i.e. the value y which satisfies x == pow(2, y).
> The result is undefined if x <= 0.
>
> param x:
> The value of which to take the base-2 logarithm.
>
> return:
> The base-2 logarithm of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/log2.xhtml

---

vec_type sqrt(vec_type x) 

> Component-wise Function.
> Returns the square root of x.
> The result is undefined if x < 0.
>
> param x:
> The value of which to take the square root.
>
> return:
> The square root of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/sqrt.xhtml

---

vec_type inversesqrt(vec_type x) 

> Component-wise Function.
> Returns the inverse of the square root of x, or 1.0 / sqrt(x).
> The result is undefined if x <= 0.
>
> param x:
> The value of which to take the inverse of the square root.
>
> return:
> The inverse of the square root of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/inversesqrt.xhtml

---

vec_type abs(vec_type x) 

vec_int_type abs(vec_int_type x) 

> Component-wise Function.
> Returns the absolute value of x. Returns x if x is positive, otherwise returns -1 * x.
>
> param x:
> The value of which to return the absolute.
>
> return:
> The absolute value of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/abs.xhtml

---

vec_type sign(vec_type x) 

vec_int_type sign(vec_int_type x) 

> Component-wise Function.
> Returns -1 if x < 0, 0 if x == 0, and 1 if x > 0.
>
> param x:
> The value from which to extract the sign.
>
> return:
> The sign of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/sign.xhtml

---

vec_type floor(vec_type x) 

> Component-wise Function.
> Returns a value equal to the nearest integer that is less than or equal to x.
>
> param x:
> The value to floor.
>
> return:
> The nearest integer that is less than or equal to x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/floor.xhtml

---

vec_type round(vec_type x) 

> Component-wise Function.
> Rounds x to the nearest integer.
>
> Note
> Rounding of values with a fractional part of 0.5 is implementation-dependent.
> This includes the possibility that round(x) returns the same value as
> roundEven(x)``for all values of ``x.
>
>
> param x:
> The value to round.
>
> return:
> The rounded value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/round.xhtml

---

vec_type roundEven(vec_type x) 

> Component-wise Function.
> Rounds x to the nearest integer. A value with a fractional part of 0.5
> will always round toward the nearest even integer.
> For example, both 3.5 and 4.5 will round to 4.0.
>
> param x:
> The value to round.
>
> return:
> The rounded value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/roundEven.xhtml

---

vec_type trunc(vec_type x) 

> Component-wise Function.
> Truncates x. Returns a value equal to the nearest integer to x whose
> absolute value is not larger than the absolute value of x.
>
> param x:
> The value to evaluate.
>
> return:
> The truncated value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/trunc.xhtml

---

vec_type ceil(vec_type x) 

> Component-wise Function.
> Returns a value equal to the nearest integer that is greater than or equal to x.
>
> param x:
> The value to evaluate.
>
> return:
> The ceiling-ed value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/ceil.xhtml

---

vec_type fract(vec_type x) 

> Component-wise Function.
> Returns the fractional part of x.
> This is calculated as x - floor(x).
>
> param x:
> The value to evaluate.
>
> return:
> The fractional part of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/fract.xhtml

---

vec_type mod(vec_type x, vec_type y) 

vec_type mod(vec_type x, float y) 

> Component-wise Function.
> Returns the value of x modulo y.
> This is also sometimes called the remainder.
> This is computed as x - y * floor(x/y).
>
> param x:
> The value to evaluate.
>
> return:
> The value of x modulo y.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/mod.xhtml

---

vec_type modf(vec_type x, out vec_type i) 

> Component-wise Function.
> Separates a floating-point value x into its integer and fractional parts.
> The fractional part of the number is returned from the function.
> The integer part (as a floating-point quantity) is returned in the output parameter i.
>
> param x:
> The value to separate.
>
> param out i:
> A variable that receives the integer part of x.
>
> return:
> The fractional part of the number.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/modf.xhtml

---

vec_type min(vec_type a, vec_type b) 

vec_type min(vec_type a, float b) 

vec_int_type min(vec_int_type a, vec_int_type b) 

vec_int_type min(vec_int_type a, int b) 

vec_uint_type min(vec_uint_type a, vec_uint_type b) 

vec_uint_type min(vec_uint_type a, uint b) 

> Component-wise Function.
> Returns the minimum of two values a and b.
> Returns b if b < a, otherwise returns a.
>
> param a:
> The first value to compare.
>
> param b:
> The second value to compare.
>
> return:
> The minimum value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/min.xhtml

---

vec_type max(vec_type a, vec_type b) 

vec_type max(vec_type a, float b) 

vec_uint_type max(vec_uint_type a, vec_uint_type b) 

vec_uint_type max(vec_uint_type a, uint b) 

vec_int_type max(vec_int_type a, vec_int_type b) 

vec_int_type max(vec_int_type a, int b) 

> Component-wise Function.
> Returns the maximum of two values a and b.
> It returns b if b > a, otherwise it returns a.
>
> param a:
> The first value to compare.
>
> param b:
> The second value to compare.
>
> return:
> The maximum value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/max.xhtml

---

vec_type clamp(vec_type x, vec_type minVal, vec_type maxVal) 

vec_type clamp(vec_type x, float minVal, float maxVal) 

vec_int_type clamp(vec_int_type x, vec_int_type minVal, vec_int_type maxVal) 

vec_int_type clamp(vec_int_type x, int minVal, int maxVal) 

vec_uint_type clamp(vec_uint_type x, vec_uint_type minVal, vec_uint_type maxVal) 

vec_uint_type clamp(vec_uint_type x, uint minVal, uint maxVal) 

> Component-wise Function.
> Returns the value of x constrained to the range minVal to maxVal.
> The returned value is computed as min(max(x, minVal), maxVal).
>
> param x:
> The value to constrain.
>
> param minVal:
> The lower end of the range into which to constrain x.
>
> param maxVal:
> The upper end of the range into which to constrain x.
>
> return:
> The clamped value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/clamp.xhtml

---

vec_type mix(vec_type a, vec_type b, vec_type c) 

vec_type mix(vec_type a, vec_type b, float c) 

> Component-wise Function.
> Performs a linear interpolation between a and b using c to weight between them.
> Computed as a * (1 - c) + b * c.
> Equivalent to lerp() in GDScript.
>
> param a:
> The start of the range in which to interpolate.
>
> param b:
> The end of the range in which to interpolate.
>
> param c:
> The value to use to interpolate between a and b.
>
> return:
> The interpolated value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/mix.xhtml

---

vec_type mix(vec_type a, vec_type b, vec_bool_type c) 

> Selects either value a or value b based on the value of c.
> For a component of c that is false, the corresponding component of a is returned.
> For a component of c that is true, the corresponding component of b is returned.
> Components of a and b that are not selected are allowed to be invalid floating-point values and will have no effect on the results.
> If a, b, and c are vector types the operation is performed component-wise.
> ie. mix(vec2(42, 314), vec2(9.8, 6e23), bvec2(true, false))) will return vec2(9.8, 314).
>
> param a:
> Value returned when c is false.
>
> param b:
> Value returned when c is true.
>
> param c:
> The value used to select between a and b.
>
> return:
> The interpolated value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/mix.xhtml

---

vec_type fma(vec_type a, vec_type b, vec_type c) 

> Component-wise Function.
> Performs, where possible, a fused multiply-add operation, returning a * b + c. In use cases where the
> return value is eventually consumed by a variable declared as precise:
>
>
> fma() is considered a single operation, whereas the expression a * b + c consumed by a variable declared as precise is considered two operations.
> The precision of fma() can differ from the precision of the expression a * b + c.
> fma() will be computed with the same precision as any other fma() consumed by a precise variable,
> giving invariant results for the same input values of a, b and c.
>
>
> Otherwise, in the absence of precise consumption, there are no special constraints on the number of operations
> or difference in precision between fma() and the expression a * b + c.
>
> param a:
> The first value to be multiplied.
>
> param b:
> The second value to be multiplied.
>
> param c:
> The value to be added to the result.
>
> return:
> The value of a * b + c.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/fma.xhtml

---

vec_type step(vec_type a, vec_type b) 

vec_type step(float a, vec_type b) 

> Component-wise Function.
> Generates a step function by comparing b to a.
> Equivalent to if (b < a) { return 0.0; } else { return 1.0; }.
> For element i of the return value, 0.0 is returned if b[i] < a[i], and 1.0 is returned otherwise.
>
> param a:
> The location of the edge of the step function.
>
> param b:
> The value to be used to generate the step function.
>
> return:
> 0.0 or 1.0.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/step.xhtml

---

vec_type smoothstep(vec_type a, vec_type b, vec_type c) 

vec_type smoothstep(float a, float b, vec_type c) 

> Component-wise Function.
> Performs smooth Hermite interpolation between 0 and 1 when a < c < b.
> This is useful in cases where a threshold function with a smooth transition is desired.
> Smoothstep is equivalent to:
> vec_type t;
> t = clamp((c - a) / (b - a), 0.0, 1.0);
> return t * t * (3.0 - 2.0 * t);
>
>
> Results are undefined if a >= b.
>
> param a:
> The value of the lower edge of the Hermite function.
>
> param b:
> The value of the upper edge of the Hermite function.
>
> param c:
> The source value for interpolation.
>
> return:
> The interpolated value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/smoothstep.xhtml

---

vec_bool_type isnan(vec_type x) 

> Component-wise Function.
> For each element i of the result, returns true if x[i] is positive
> or negative floating-point NaN (Not a Number) and false otherwise.
>
> param x:
> The value to test for NaN.
>
> return:
> true or false.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/isnan.xhtml

---

vec_bool_type isinf(vec_type x) 

> Component-wise Function.
> For each element i of the result, returns true if x[i] is positive or negative
> floating-point infinity and false otherwise.
>
> param x:
> The value to test for infinity.
>
> return:
> true or false.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/isinf.xhtml

---

vec_int_type floatBitsToInt(vec_type x) 

> Component-wise Function.
> Returns the encoding of the floating-point parameters as int.
> The floating-point bit-level representation is preserved.
>
> param x:
> The value whose floating-point encoding to return.
>
> return:
> The floating-point encoding of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/floatBitsToInt.xhtml

---

vec_uint_type floatBitsToUint(vec_type x) 

> Component-wise Function.
> Returns the encoding of the floating-point parameters as uint.
> The floating-point bit-level representation is preserved.
>
> param x:
> The value whose floating-point encoding to return.
>
> return:
> The floating-point encoding of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/floatBitsToInt.xhtml

---

vec_type intBitsToFloat(vec_int_type x) 

> Component-wise Function.
> Converts a bit encoding to a floating-point value. Opposite of floatBitsToInt
> If the encoding of a NaN is passed in x, it will not signal and the resulting value will be undefined.
> If the encoding of a floating-point infinity is passed in parameter x, the resulting floating-point value is
> the corresponding (positive or negative) floating-point infinity.
>
> param x:
> The bit encoding to return as a floating-point value.
>
> return:
> A floating-point value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/intBitsToFloat.xhtml

---

vec_type uintBitsToFloat(vec_uint_type x) 

> Component-wise Function.
> Converts a bit encoding to a floating-point value. Opposite of floatBitsToUint
> If the encoding of a NaN is passed in x, it will not signal and the resulting value will be undefined.
> If the encoding of a floating-point infinity is passed in parameter x, the resulting floating-point value is
> the corresponding (positive or negative) floating-point infinity.
>
> param x:
> The bit encoding to return as a floating-point value.
>
> return:
> A floating-point value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/intBitsToFloat.xhtml

---

## Geometric functions

float | length(vec_type x) | Vector length.
float | distance(vec_type a, vec_type b) | Distance between vectors i.e length(a - b).
float | dot(vec_type a, vec_type b) | Dot product.
vec3 | cross(vec3 a, vec3 b) | Cross product.
vec_type | normalize(vec_type x) | Normalize to unit length.
vec3 | reflect(vec3 I, vec3 N) | Reflect.
vec3 | refract(vec3 I, vec3 N, float eta) | Refract.
vec_type | faceforward(vec_type N, vec_type I, vec_type Nref) | If dot(Nref, I) < 0, return N, otherwise -N.
mat_type | matrixCompMult(mat_type x, mat_type y) | Matrix component multiplication.
mat_type | outerProduct(vec_type column, vec_type row) | Matrix outer product.
mat_type | transpose(mat_type m) | Transpose matrix.
float | determinant(mat_type m) | Matrix determinant.
mat_type | inverse(mat_type m) | Inverse matrix.

### Geometric function descriptions

float length(vec_type x) 

> Returns the length of the vector.
> ie. sqrt(x[0] * x[0] + x[1] * x[1] + ... + x[n] * x[n])
>
> param x:
> The vector
>
> return:
> The length of the vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/length.xhtml

---

float distance(vec_type a, vec_type b) 

> Returns the distance between the two points a and b.
> i.e., length(b - a);
>
> param a:
> The first point.
>
> param b:
> The second point.
>
> return:
> The scalar distance between the points
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/distance.xhtml

---

float dot(vec_type a, vec_type b) 

> Returns the dot product of two vectors, a and b.
> i.e., a.x * b.x + a.y * b.y + ...
>
> param a:
> The first vector.
>
> param b:
> The second vector.
>
> return:
> The dot product.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/dot.xhtml

---

vec3 cross(vec3 a, vec3 b) 

> Returns the cross product of two vectors. i.e.:
> vec2( a.y * b.z - b.y * a.z,
>       a.z * b.x - b.z * a.x,
>       a.x * b.z - b.x * a.y)
>
>
>
> param a:
> The first vector.
>
> param b:
> The second vector.
>
> return:
> The cross product of a and b.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/cross.xhtml

---

vec_type normalize(vec_type x) 

> Returns a vector with the same direction as x but with length 1.0.
>
> param x:
> The vector to normalize.
>
> return:
> The normalized vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/normalize.xhtml

---

vec3 reflect(vec3 I, vec3 N) 

> Calculate the reflection direction for an incident vector.
> For a given incident vector I and surface normal N reflect returns the reflection direction calculated as I - 2.0 * dot(N, I) * N.
>
> Note
> N should be normalized in order to achieve the desired result.
>
>
> param I:
> The incident vector.
>
> param N:
> The normal vector.
>
> return:
> The reflection vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/reflect.xhtml

---

vec3 refract(vec3 I, vec3 N, float eta) 

> Calculate the refraction direction for an incident vector.
> For a given incident vector I, surface normal N and ratio of indices of refraction, eta, refract returns the refraction vector, R.
> R is calculated as:
> k = 1.0 - eta * eta * (1.0 - dot(N, I) * dot(N, I));
> if (k < 0.0)
>     R = genType(0.0);       // or genDType(0.0)
> else
>     R = eta * I - (eta * dot(N, I) + sqrt(k)) * N;
>
>
>
> Note
> The input parameters I and N should be normalized in order to achieve the desired result.
>
>
> param I:
> The incident vector.
>
> param N:
> The normal vector.
>
> param eta:
> The ratio of indices of refraction.
>
> return:
> The refraction vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/refract.xhtml

---

vec_type faceforward(vec_type N, vec_type I, vec_type Nref) 

> Returns a vector pointing in the same direction as another.
> Orients a vector to point away from a surface as defined by its normal.
> If dot(Nref, I) < 0 faceforward returns N, otherwise it returns -N.
>
> param N:
> The vector to orient.
>
> param I:
> The incident vector.
>
> param Nref:
> The reference vector.
>
> return:
> The oriented vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/faceforward.xhtml

---

mat_type matrixCompMult(mat_type x, mat_type y) 

> Perform a component-wise multiplication of two matrices.
> Performs a component-wise multiplication of two matrices, yielding a result
> matrix where each component, result[i][j] is computed as the scalar
> product of x[i][j] and y[i][j].
>
> param x:
> The first matrix multiplicand.
>
> param y:
> The second matrix multiplicand.
>
> return:
> The resultant matrix.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/matrixCompMult.xhtml

---

mat_type outerProduct(vec_type column, vec_type row) 

> Calculate the outer product of a pair of vectors.
> Does a linear algebraic matrix multiply column * row, yielding a matrix whose number of
> rows is the number of components in column and whose number of columns is the number of
> components in row.
>
> param column:
> The column vector for multiplication.
>
> param row:
> The row vector for multiplication.
>
> return:
> The outer product matrix.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/outerProduct.xhtml

---

mat_type transpose(mat_type m) 

> Calculate the transpose of a matrix.
>
> param m:
> The matrix to transpose.
>
> return:
> A new matrix that is the transpose of the input matrix m.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/transpose.xhtml

---

float determinant(mat_type m) 

> Calculate the determinant of a matrix.
>
> param m:
> The matrix.
>
> return:
> The determinant of the input matrix m.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/determinant.xhtml

---

mat_type inverse(mat_type m) 

> Calculate the inverse of a matrix.
> The values in the returned matrix are undefined if m is singular or poorly-conditioned (nearly singular).
>
> param m:
> The matrix of which to take the inverse.
>
> return:
> A new matrix which is the inverse of the input matrix m.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/inverse.xhtml

---

## Comparison functions

vec_bool_type | lessThan(vec_type x, vec_type y) | Bool vector comparison on < int/uint/float vectors.
vec_bool_type | greaterThan(vec_type x, vec_type y) | Bool vector comparison on > int/uint/float vectors.
vec_bool_type | lessThanEqual(vec_type x, vec_type y) | Bool vector comparison on <= int/uint/float vectors.
vec_bool_type | greaterThanEqual( vec_type x, vec_type y) | Bool vector comparison on >= int/uint/float vectors.
vec_bool_type | equal(vec_type x, vec_type y) | Bool vector comparison on == int/uint/float vectors.
vec_bool_type | notEqual(vec_type x, vec_type y) | Bool vector comparison on != int/uint/float vectors.
bool | any(vec_bool_type x) | true if any component is true, false otherwise.
bool | all(vec_bool_type x) | true if all components are true, false otherwise.
vec_bool_type | not(vec_bool_type x) | Invert boolean vector.

### Comparison function descriptions

vec_bool_type lessThan(vec_type x, vec_type y) 

> Performs a component-wise less-than comparison of two vectors.
>
> param x:
> The first vector to compare.
>
> param y:
> The second vector to compare.
>
> return:
> A boolean vector in which each element i is computed as x[i] < y[i].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/lessThan.xhtml

---

vec_bool_type greaterThan(vec_type x, vec_type y) 

> Performs a component-wise greater-than comparison of two vectors.
>
> param x:
> The first vector to compare.
>
> param y:
> The second vector to compare.
>
> return:
> A boolean vector in which each element i is computed as x[i] > y[i].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/greaterThan.xhtml

---

vec_bool_type lessThanEqual(vec_type x, vec_type y) 

> Performs a component-wise less-than-or-equal comparison of two vectors.
>
> param x:
> The first vector to compare.
>
> param y:
> The second vector to compare.
>
> return:
> A boolean vector in which each element i is computed as x[i] <= y[i].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/lessThanEqual.xhtml

---

vec_bool_type greaterThanEqual(vec_type x, vec_type y) 

> Performs a component-wise greater-than-or-equal comparison of two vectors.
>
> param x:
> The first vector to compare.
>
> param y:
> The second vector to compare.
>
> return:
> A boolean vector in which each element i is computed as x[i] >= y[i].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/greaterThanEqual.xhtml

---

vec_bool_type equal(vec_type x, vec_type y) 

> Performs a component-wise equal-to comparison of two vectors.
>
> param x:
> The first vector to compare.
>
> param y:
> The second vector to compare.
>
> return:
> A boolean vector in which each element i is computed as x[i] == y[i].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/equal.xhtml

---

vec_bool_type notEqual(vec_type x, vec_type y) 

> Performs a component-wise not-equal-to comparison of two vectors.
>
> param x:
> The first vector for comparison.
>
> param y:
> The second vector for comparison.
>
> return:
> A boolean vector in which each element i is computed as x[i] != y[i].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/notEqual.xhtml

---

bool any(vec_bool_type x) 

> Returns true if any element of a boolean vector is true, false otherwise.
> Functionally equivalent to:
> bool any(bvec x) {     // bvec can be bvec2, bvec3 or bvec4
>     bool result = false;
>     int i;
>     for (i = 0; i < x.length(); ++i) {
>         result |= x[i];
>     }
>     return result;
> }
>
>
>
> param x:
> The vector to be tested for truth.
>
> return:
> True if any element of x is true and false otherwise.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/any.xhtml

---

bool all(vec_bool_type x) 

> Returns true if all elements of a boolean vector are true, false otherwise.
> Functionally equivalent to:
> bool all(bvec x)       // bvec can be bvec2, bvec3 or bvec4
> {
>     bool result = true;
>     int i;
>     for (i = 0; i < x.length(); ++i)
>     {
>         result &= x[i];
>     }
>     return result;
> }
>
>
>
> param x:
> The vector to be tested for truth.
>
> return:
> true if all elements of x are true and false otherwise.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/all.xhtml

---

vec_bool_type not(vec_bool_type x) 

> Logically invert a boolean vector.
>
> param x:
> The vector to be inverted.
>
> return:
> A new boolean vector for which each element i is computed as !x[i].
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/not.xhtml

---

## Texture functions

ivec2
ivec2
ivec2
ivec3
ivec3 | textureSize(gsampler2D s, int lod)
textureSize(samplerCube s, int lod)
textureSize(samplerCubeArray s, int lod)
textureSize(gsampler2DArray s, int lod)
textureSize(gsampler3D s, int lod) | Get the size of a texture.
For performance reasons, this function should be avoided as it
always performs a full texture read. When possible, you should pass
the texture size as a uniform instead.
vec2
vec3
vec2
vec2 | textureQueryLod(gsampler2D s, vec2 p)
textureQueryLod(gsampler2DArray s, vec2 p)
textureQueryLod(gsampler3D s, vec3 p)
textureQueryLod(samplerCube s, vec3 p) | Compute the level-of-detail that would be used to sample from a
texture.
int
int
int
int | textureQueryLevels(gsampler2D s)
textureQueryLevels(gsampler2DArray s)
textureQueryLevels(gsampler3D s)
textureQueryLevels(samplerCube s) | Get the number of accessible mipmap levels of a texture.
gvec4_type
gvec4_type
gvec4_type
vec4
vec4
vec4 | texture(gsampler2D s, vec2 p [, float bias] )
texture(gsampler2DArray s, vec3 p [, float bias] )
texture(gsampler3D s, vec3 p [, float bias] )
texture(samplerCube s, vec3 p [, float bias] )
texture(samplerCubeArray s, vec4 p [, float bias] )
texture(samplerExternalOES s, vec2 p [, float bias] ) | Performs a texture read.
gvec4_type
gvec4_type
gvec4_type | textureProj(gsampler2D s, vec3 p [, float bias] )
textureProj(gsampler2D s, vec4 p [, float bias] )
textureProj(gsampler3D s, vec4 p [, float bias] ) | Performs a texture read with projection.
gvec4_type
gvec4_type
gvec4_type
vec4
vec4 | textureLod(gsampler2D s, vec2 p, float lod)
textureLod(gsampler2DArray s, vec3 p, float lod)
textureLod(gsampler3D s, vec3 p, float lod)
textureLod(samplerCube s, vec3 p, float lod)
textureLod(samplerCubeArray s, vec4 p, float lod) | Performs a texture read at custom mipmap.
gvec4_type
gvec4_type
gvec4_type | textureProjLod(gsampler2D s, vec3 p, float lod)
textureProjLod(gsampler2D s, vec4 p, float lod)
textureProjLod(gsampler3D s, vec4 p, float lod) | Performs a texture read with projection/LOD.
gvec4_type
gvec4_type
gvec4_type
vec4
vec4 | textureGrad(gsampler2D s, vec2 p, vec2 dPdx, vec2 dPdy)
textureGrad(gsampler2DArray s, vec3 p, vec2 dPdx, vec2 dPdy)
textureGrad(gsampler3D s, vec3 p, vec2 dPdx, vec2 dPdy)
textureGrad(samplerCube s, vec3 p, vec3 dPdx, vec3 dPdy)
textureGrad(samplerCubeArray s, vec3 p, vec3 dPdx, vec3 dPdy) | Performs a texture read with explicit gradients.
gvec4_type
gvec4_type
gvec4_type | textureProjGrad(gsampler2D s, vec3 p, vec2 dPdx, vec2 dPdy)
textureProjGrad(gsampler2D s, vec4 p, vec2 dPdx, vec2 dPdy)
textureProjGrad(gsampler3D s, vec4 p, vec3 dPdx, vec3 dPdy) | Performs a texture read with projection/LOD and with explicit
gvec4_type
gvec4_type
gvec4_type | texelFetch(gsampler2D s, ivec2 p, int lod)
texelFetch(gsampler2DArray s, ivec3 p, int lod)
texelFetch(gsampler3D s, ivec3 p, int lod) | Fetches a single texel using integer coordinates.
gvec4_type
gvec4_type
vec4 | textureGather(gsampler2D s, vec2 p [, int comps] )
textureGather(gsampler2DArray s, vec3 p [, int comps] )
textureGather(samplerCube s, vec3 p [, int comps] ) | Gathers four texels from a texture.
vec_type | dFdx(vec_type p) | Derivative with respect to x window coordinate,
automatic granularity.
vec_type | dFdxCoarse(vec_type p) | Derivative with respect to x window coordinate,
course granularity.
Not available when using the Compatibility renderer.
vec_type | dFdxFine(vec_type p) | Derivative with respect to x window coordinate,
fine granularity.
Not available when using the Compatibility renderer.
vec_type | dFdy(vec_type p) | Derivative with respect to y window coordinate,
automatic granularity.
vec_type | dFdyCoarse(vec_type p) | Derivative with respect to y window coordinate,
course granularity.
Not available when using the Compatibility renderer.
vec_type | dFdyFine(vec_type p) | Derivative with respect to y window coordinate,
fine granularity.
Not available when using the Compatibility renderer.
vec_type | fwidth(vec_type p) | Sum of absolute derivative in x and y.
vec_type | fwidthCoarse(vec_type p) | Sum of absolute derivative in x and y.
Not available when using the Compatibility renderer.
vec_type | fwidthFine(vec_type p) | Sum of absolute derivative in x and y.
Not available when using the Compatibility renderer.

### Texture function descriptions

ivec2 textureSize(gsampler2D s, int lod) 

ivec2 textureSize(samplerCube s, int lod) 

ivec2 textureSize(samplerCubeArray s, int lod) 

ivec3 textureSize(gsampler2DArray s, int lod) 

ivec3 textureSize(gsampler3D s, int lod) 

> Retrieves the dimensions of a level of a texture.
> Returns the dimensions of level lod (if present) of the texture bound to sampler.
> The components in the return value are filled in, in order, with the width, height and depth
> of the texture. For the array forms, the last component of the return value is
> the number of layers in the texture array.
>
> param s:
> The sampler to which the texture whose dimensions to retrieve is bound.
>
> param lod:
> The level of the texture for which to retrieve the dimensions.
>
> return:
> The dimensions of level lod (if present) of the texture bound to sampler.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureSize.xhtml

---

vec2 textureQueryLod(gsampler2D s, vec2 p) 

vec2 textureQueryLod(gsampler2DArray s, vec2 p) 

vec2 textureQueryLod(gsampler3D s, vec3 p) 

vec2 textureQueryLod(samplerCube s, vec3 p) 

> Note
> Available only in the fragment shader.
>
> Compute the level-of-detail that would be used to sample from a texture.
> The mipmap array(s) that would be accessed is returned in the x component of
> the return value. The computed level-of-detail relative to the base level is
> returned in the y component of the return value.
> If called on an incomplete texture, the result of the operation is undefined.
>
> param s:
> The sampler to which the texture whose level-of-detail will be queried is bound.
>
> param p:
> The texture coordinates at which the level-of-detail will be queried.
>
> return:
> See description.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureQueryLod.xhtml

---

int textureQueryLevels(gsampler2D s) 

int textureQueryLevels(gsampler2DArray s) 

int textureQueryLevels(gsampler3D s) 

int textureQueryLevels(samplerCube s) 

> Compute the number of accessible mipmap levels of a texture.
> If called on an incomplete texture, or if no texture is associated with sampler, 0 is returned.
>
> param s:
> The sampler to which the texture whose mipmap level count will be queried is bound.
>
> return:
> The number of accessible mipmap levels in the texture, or 0.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureQueryLevels.xhtml

---

gvec4_type texture(gsampler2D s, vec2 p [, float bias] ) 

gvec4_type texture(gsampler2DArray s, vec3 p [, float bias] ) 

gvec4_type texture(gsampler3D s, vec3 p [, float bias] ) 

vec4 texture(samplerCube s, vec3 p [, float bias] ) 

vec4 texture(samplerCubeArray s, vec4 p [, float bias] ) 

vec4 texture(samplerExternalOES s, vec2 p [, float bias] ) 

> Retrieves texels from a texture.
> Samples texels from the texture bound to s at texture coordinate p. An optional bias, specified in bias is
> included in the level-of-detail computation that is used to choose mipmap(s) from which to sample.
> For shadow forms, the last component of p is used as Dsub and the array layer is specified in the second to last
> component of p. (The second component of p is unused for 1D shadow lookups.)
> For non-shadow variants, the array layer comes from the last component of P.
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param bias:
> An optional bias to be applied during level-of-detail computation.
>
> return:
> A texel.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/texture.xhtml

---

gvec4_type textureProj(gsampler2D s, vec3 p [, float bias] ) 

gvec4_type textureProj(gsampler2D s, vec4 p [, float bias] ) 

gvec4_type textureProj(gsampler3D s, vec4 p [, float bias] ) 

> Perform a texture lookup with projection.
> The texture coordinates consumed from p, not including the last component of p, are
> divided by the last component of p. The resulting 3rd component of p in the shadow
> forms is used as Dref. After these values are computed, the texture lookup proceeds as in texture.
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param bias:
> Optional bias to be applied during level-of-detail computation.
>
> return:
> A texel.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureProj.xhtml

---

gvec4_type textureLod(gsampler2D s, vec2 p, float lod) 

gvec4_type textureLod(gsampler2DArray s, vec3 p, float lod) 

gvec4_type textureLod(gsampler3D s, vec3 p, float lod) 

vec4 textureLod(samplerCube s, vec3 p, float lod) 

vec4 textureLod(samplerCubeArray s, vec4 p, float lod) 

> Performs a texture lookup at coordinate p from the texture bound to sampler with
> an explicit level-of-detail as specified in lod. lod specifies λbase and sets the
> partial derivatives as follows:
> δu/δx=0, δv/δx=0, δw/δx=0
> δu/δy=0, δv/δy=0, δw/δy=0
>
>
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param lod:
> The explicit level-of-detail.
>
> return:
> A texel.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureLod.xhtml

---

gvec4_type textureProjLod(gsampler2D s, vec3 p, float lod) 

gvec4_type textureProjLod(gsampler2D s, vec4 p, float lod) 

gvec4_type textureProjLod(gsampler3D s, vec4 p, float lod) 

> Performs a texture lookup with projection from an explicitly specified level-of-detail.
> The texture coordinates consumed from P, not including the last component of p, are
> divided by the last component of p. The resulting 3rd component of p in the shadow
> forms is used as Dref. After these values are computed, the texture lookup proceeds as in
> textureLod, with lod used to specify the level-of-detail from
> which the texture will be sampled.
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param lod:
> The explicit level-of-detail from which to fetch texels.
>
> return:
> a texel
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureProjLod.xhtml

---

gvec4_type textureGrad(gsampler2D s, vec2 p, vec2 dPdx, vec2 dPdy) 

gvec4_type textureGrad(gsampler2DArray s, vec3 p, vec2 dPdx, vec2 dPdy) 

gvec4_type textureGrad(gsampler3D s, vec3 p, vec2 dPdx, vec2 dPdy) 

vec4 textureGrad(samplerCube s, vec3 p, vec3 dPdx, vec3 dPdy) 

vec4 textureGrad(samplerCubeArray s, vec3 p, vec3 dPdx, vec3 dPdy) 

> Performs a texture lookup at coordinate p from the texture bound to sampler with explicit texture coordinate gradiends as specified in dPdx and dPdy. Set:
> δs/δx=δp/δx for a 1D texture, δp.s/δx otherwise
> δs/δy=δp/δy for a 1D texture, δp.s/δy otherwise
> δt/δx=0.0 for a 1D texture, δp.t/δx otherwise
> δt/δy=0.0 for a 1D texture, δp.t/δy otherwise
> δr/δx=0.0 for a 1D or 2D texture, δp.p/δx otherwise
> δr/δy=0.0  for a 1D or 2D texture, δp.p/δy otherwise
>
>
>
> For the cube version, the partial derivatives of p are assumed to be in the coordinate system used before texture coordinates are projected onto the appropriate cube face.
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param dPdx:
> The partial derivative of P with respect to window x.
>
> param dPdy:
> The partial derivative of P with respect to window y.
>
> return:
> A texel.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureGrad.xhtml

---

gvec4_type textureProjGrad(gsampler2D s, vec3 p, vec2 dPdx, vec2 dPdy) 

gvec4_type textureProjGrad(gsampler2D s, vec4 p, vec2 dPdx, vec2 dPdy) 

gvec4_type textureProjGrad(gsampler3D s, vec4 p, vec3 dPdx, vec3 dPdy) 

> Perform a texture lookup with projection and explicit gradients.
> The texture coordinates consumed from p, not including the last component of p, are divided by the last component of p.
> After these values are computed, the texture lookup proceeds as in textureGrad, passing dPdx and dPdy as gradients.
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param dPdx:
> The partial derivative of p with respect to window x.
>
> param dPdy:
> The partial derivative of p with respect to window y.
>
> return:
> A texel.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureProjGrad.xhtml

---

gvec4_type texelFetch(gsampler2D s, ivec2 p, int lod) 

gvec4_type texelFetch(gsampler2DArray s, ivec3 p, int lod) 

gvec4_type texelFetch(gsampler3D s, ivec3 p, int lod) 

> Performs a lookup of a single texel from texture coordinate p in the texture bound to sampler.
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param lod:
> Specifies the level-of-detail within the texture from which the texel will be fetched.
>
> return:
> A texel.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/texelFetch.xhtml

---

gvec4_type textureGather(gsampler2D s, vec2 p [, int comps] ) 

gvec4_type textureGather(gsampler2DArray s, vec3 p [, int comps] ) 

vec4 textureGather(samplerCube s, vec3 p [, int comps] ) 

> Gathers four texels from a texture.
> Returns the value:
> vec4(Sample_i0_j1(p, base).comps,
>      Sample_i1_j1(p, base).comps,
>      Sample_i1_j0(p, base).comps,
>      Sample_i0_j0(p, base).comps);
>
>
>
> param s:
> The sampler to which the texture from which texels will be retrieved is bound.
>
> param p:
> The texture coordinates at which texture will be sampled.
>
> param comps:
> optional the component of the source texture (0 -> x, 1 -> y, 2 -> z, 3 -> w) that will be used to generate the resulting vector. Zero if not specified.
>
> return:
> The gathered texel.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/textureGather.xhtml

---

vec_type dFdx(vec_type p) 

> Note
> Available only in the fragment shader.
>
> Returns the partial derivative of p with respect to the window x coordinate using local differencing.
> Returns either dFdxCoarse or dFdxFine.
> The implementation may choose which calculation to perform based upon factors
> such as performance or the value of the API GL_FRAGMENT_SHADER_DERIVATIVE_HINT hint.
>
> Warning
> Expressions that imply higher order derivatives such as dFdx(dFdx(n))
> have undefined results, as do mixed-order derivatives such as dFdx(dFdy(n)).
>
>
> param p:
> The expression of which to take the partial derivative.
>
> Note
> It is assumed that the expression p is continuous and therefore expressions evaluated via non-uniform control flow may be undefined.
>
>
> return:
> The partial derivative of p.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/dFdx.xhtml

---

vec_type dFdxCoarse(vec_type p) 

> Note
> Available only in the fragment shader.
> Not available when using the Compatibility renderer.
>
> Returns the partial derivative of p with respect to the window x coordinate.
> Calculates derivatives using local differencing based on the value of p
> for the current fragment's neighbors, and will possibly, but not necessarily,
> include the value for the current fragment. That is, over a given area, the
> implementation can compute derivatives in fewer unique locations than would
> be allowed for the corresponding dFdxFine function.
>
> Warning
> Expressions that imply higher order derivatives such as dFdx(dFdx(n))
> have undefined results, as do mixed-order derivatives such as dFdx(dFdy(n)).
>
>
> param p:
> The expression of which to take the partial derivative.
>
> Note
> It is assumed that the expression p is continuous and therefore
> expressions evaluated via non-uniform control flow may be undefined.
>
>
> return:
> The partial derivative of p.
>
>
> https://registry.khronos.org/OpenGL-Refpages/gl4/html/dFdx.xhtml

---

vec_type dFdxFine(vec_type p) 

> Note
> Available only in the fragment shader.
> Not available when using the Compatibility renderer.
>
> Returns the partial derivative of p with respect to the window x coordinate.
> Calculates derivatives using local differencing based on the value of p for the current fragment and its immediate neighbor(s).
>
> Warning
> Expressions that imply higher order derivatives such as dFdx(dFdx(n))
> have undefined results, as do mixed-order derivatives such as dFdx(dFdy(n)).
>
>
> param p:
> The expression of which to take the partial derivative.
>
> Note
> It is assumed that the expression p is continuous and therefore expressions evaluated via non-uniform control flow may be undefined.
>
>
> return:
> The partial derivative of p.
>
>
> https://registry.khronos.org/OpenGL-Refpages/gl4/html/dFdx.xhtml

---

vec_type dFdy(vec_type p) 

> Note
> Available only in the fragment shader.
>
> Returns the partial derivative of p with respect to the window y coordinate using local differencing.
> Returns either dFdyCoarse or dFdyFine.
> The implementation may choose which calculation to perform based upon factors
> such as performance or the value of the API GL_FRAGMENT_SHADER_DERIVATIVE_HINT hint.
>
> Warning
> Expressions that imply higher order derivatives such as dFdx(dFdx(n))
> have undefined results, as do mixed-order derivatives such as dFdx(dFdy(n)).
>
>
> param p:
> The expression of which to take the partial derivative.
>
> Note
> It is assumed that the expression p is continuous and therefore expressions evaluated via non-uniform control flow may be undefined.
>
>
> return:
> The partial derivative of p.
>
>
> https://registry.khronos.org/OpenGL-Refpages/gl4/html/dFdx.xhtml

---

vec_type dFdyCoarse(vec_type p) 

> Note
> Available only in the fragment shader.
> Not available when using the Compatibility renderer.
>
> Returns the partial derivative of p with respect to the window y coordinate.
> Calculates derivatives using local differencing based on the value of p for the current fragment's neighbors, and will possibly,
> but not necessarily, include the value for the current fragment. That is, over a given area, the implementation can compute derivatives in fewer unique locations than
> would be allowed for the corresponding dFdyFine and dFdyFine functions.
>
> Warning
> Expressions that imply higher order derivatives such as dFdx(dFdx(n)) have undefined results, as do mixed-order derivatives such as dFdx(dFdy(n)).
>
>
> param p:
> The expression of which to take the partial derivative.
>
> Note
> It is assumed that the expression p is continuous and therefore expressions evaluated via non-uniform control flow may be undefined.
>
>
> return:
> The partial derivative of p.
>
>
> https://registry.khronos.org/OpenGL-Refpages/gl4/html/dFdx.xhtml

---

vec_type dFdyFine(vec_type p) 

> Note
> Available only in the fragment shader.
> Not available when using the Compatibility renderer.
>
> Returns the partial derivative of p with respect to the window y coordinate.
> Calculates derivatives using local differencing based on the value of p for the current fragment and its immediate neighbor(s).
>
> Warning
> Expressions that imply higher order derivatives such as dFdx(dFdx(n)) have undefined results, as do mixed-order derivatives such as dFdx(dFdy(n)).
>
>
> param p:
> The expression of which to take the partial derivative.
>
> Note
> It is assumed that the expression p is continuous and therefore expressions evaluated via non-uniform control flow may be undefined.
>
>
> return:
> The partial derivative of p.
>
>
> https://registry.khronos.org/OpenGL-Refpages/gl4/html/dFdx.xhtml

---

vec_type fwidth(vec_type p) 

> Returns the sum of the absolute value of derivatives in x and y.
> Uses local differencing for the input argument p.
> Equivalent to abs(dFdx(p)) + abs(dFdy(p)).
>
> param p:
> The expression of which to take the partial derivative.
>
> return:
> The partial derivative.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/fwidth.xhtml

---

vec_type fwidthCoarse(vec_type p) 

> Note
> Available only in the fragment shader.
> Not available when using the Compatibility renderer.
>
> Returns the sum of the absolute value of derivatives in x and y.
> Uses local differencing for the input argument p.
> Equivalent  to abs(dFdxCoarse(p)) + abs(dFdyCoarse(p)).
>
> param p:
> The expression of which to take the partial derivative.
>
> return:
> The partial derivative.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/fwidth.xhtml

---

vec_type fwidthFine(vec_type p) 

> Note
> Available only in the fragment shader.
> Not available when using the Compatibility renderer.
>
> Returns the sum of the absolute value of derivatives in x and y.
> Uses local differencing for the input argument p.
> Equivalent to abs(dFdxFine(p)) + abs(dFdyFine(p)).
>
> param p:
> The expression of which to take the partial derivative.
>
> return:
> The partial derivative.
>
>
> https://registry.khronos.org/OpenGL-Refpages/gl4/html/fwidth.xhtml

---

## Packing and unpacking functions

These functions convert floating-point numbers into various sized integers and
then pack those integers into a single 32bit unsigned integer. The 'unpack'
functions perform the opposite operation, returning the original
floating-point numbers.

uint
vec2 | packHalf2x16(vec2 v)
unpackHalf2x16(uint v) | Convert two 32-bit floats to 16 bit floats and pack them.
uint
vec2 | packUnorm2x16(vec2 v)
unpackUnorm2x16(uint v) | Convert two normalized (range 0..1) 32-bit floats
to 16-bit unsigned ints and pack them.
uint
vec2 | packSnorm2x16(vec2 v)
unpackSnorm2x16(uint v) | Convert two signed normalized (range -1..1) 32-bit floats
to 16-bit signed ints and pack them.
uint
vec4 | packUnorm4x8(vec4 v)
unpackUnorm4x8(uint v) | Convert four normalized (range 0..1) 32-bit floats
into 8-bit unsigned ints and pack them.
uint
vec4 | packSnorm4x8(vec4 v)
unpackSnorm4x8(uint v) | Convert four signed normalized (range -1..1) 32-bit floats
into 8-bit signed ints and pack them.

### Packing and unpacking function descriptions

uint packHalf2x16(vec2 v) 

> Converts two 32-bit floating-point quantities to 16-bit floating-point
> quantities and packs them into a single 32-bit integer.
> Returns an unsigned integer obtained by converting the components of a two-component floating-point vector to
> the 16-bit floating-point representation found in the OpenGL Specification, and then packing these two
> 16-bit integers into a 32-bit unsigned integer. The first vector component specifies the 16 least-significant
> bits of the result; the second component specifies the 16 most-significant bits.
>
> param v:
> A vector of two 32-bit floating-point values that are to be converted to 16-bit representation and packed into the result.
>
> return:
> The packed value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/packHalf2x16.xhtml

---

vec2 unpackHalf2x16(uint v) 

> Inverse of packHalf2x16.
> Unpacks a 32-bit integer into two 16-bit floating-point values, converts them to 32-bit floating-point values, and puts them into a vector.
> The first component of the vector is obtained from the 16 least-significant bits of v; the second component is obtained from the
> 16 most-significant bits of v.
>
> param v:
> A single 32-bit unsigned integer containing 2 packed 16-bit floating-point values.
>
> return:
> Two unpacked floating-point values.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/unpackHalf2x16.xhtml

---

uint packUnorm2x16(vec2 v) 

> Pack floating-point values into an unsigned integer.
> Converts each component of the normalized floating-point value v into 16-bit integer values and then packs the results into a 32-bit unsigned integer.
> The conversion for component c of v to fixed-point is performed as follows:
> round(clamp(c, 0.0, 1.0) * 65535.0)
>
>
> The first component of the vector will be written to the least significant bits of the output; the last component will be written to the most significant bits.
>
> param v:
> A vector of values to be packed into an unsigned integer.
>
> return:
> Unsigned 32 bit integer containing the packed encoding of the vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/packUnorm.xhtml

---

vec2 unpackUnorm2x16(uint v) 

> Unpack floating-point values from an unsigned integer.
> Unpack single 32-bit unsigned integers into a pair of 16-bit unsigned integers.
> Then, each component is converted to a normalized floating-point value to generate the returned two-component vector.
> The conversion for unpacked fixed point value f to floating-point is performed as follows:
>
> f / 65535.0
>
> The first component of the returned vector will be extracted from the least significant bits of the input; the last component will be extracted from the most significant bits.
>
> param v:
> An unsigned integer containing packed floating-point values.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/unpackUnorm.xhtml

---

uint packSnorm2x16(vec2 v) 

> Packs floating-point values into an unsigned integer.
> Convert each component of the normalized floating-point value v into 16-bit integer values and then packs the results into a 32-bit unsigned integer.
> The conversion for component c of v to fixed-point is performed as follows:
> round(clamp(c, -1.0, 1.0) * 32767.0)
>
>
> The first component of the vector will be written to the least significant bits of the output; the last component will be written to the most significant bits.
>
> param v:
> A vector of values to be packed into an unsigned integer.
>
> return:
> Unsigned 32 bit integer containing the packed encoding of the vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/packUnorm.xhtml

---

vec2 unpackSnorm2x16(uint v) 

> Unpacks floating-point values from an unsigned integer.
> Unpacks single 32-bit unsigned integers into a pair of 16-bit signed integers.
> Then, each component is converted to a normalized floating-point value to generate the returned two-component vector.
> The conversion for unpacked fixed point value f to floating-point is performed as follows:
>
> clamp(f / 32727.0, -1.0, 1.0)
>
> The first component of the returned vector will be extracted from the least significant bits of the input; the last component will be extracted from the most significant bits.
>
> param v:
> An unsigned integer containing packed floating-point values.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/unpackUnorm.xhtml

---

uint packUnorm4x8(vec4 v) 

> Packs floating-point values into an unsigned integer.
> Converts each component of the normalized floating-point value v into 16-bit integer values and then packs the results into a 32-bit unsigned integer.
> The conversion for component c of v to fixed-point is performed as follows:
> round(clamp(c, 0.0, 1.0) * 255.0)
>
>
> The first component of the vector will be written to the least significant bits of the output; the last component will be written to the most significant bits.
>
> param v:
> A vector of values to be packed into an unsigned integer.
>
> return:
> Unsigned 32 bit integer containing the packed encoding of the vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/packUnorm.xhtml

---

vec4 unpackUnorm4x8(uint v) 

> Unpacks floating-point values from an unsigned integer.
> Unpacks single 32-bit unsigned integers into four 8-bit unsigned integers.
> Then, each component is converted to a normalized floating-point value to generate the returned four-component vector.
> The conversion for unpacked fixed point value f to floating-point is performed as follows:
>
> f / 255.0
>
> The first component of the returned vector will be extracted from the least significant bits of the input; the last component will be extracted from the most significant bits.
>
> param v:
> An unsigned integer containing packed floating-point values.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/unpackUnorm.xhtml

---

uint packSnorm4x8(vec4 v) 

> Packs floating-point values into an unsigned integer.
> Convert each component of the normalized floating-point value v into 16-bit integer values and then packs the results into a 32-bit unsigned integer.
> The conversion for component c of v to fixed-point is performed as follows:
> round(clamp(c, -1.0, 1.0) * 127.0)
>
>
> The first component of the vector will be written to the least significant bits of the output; the last component will be written to the most significant bits.
>
> param v:
> A vector of values to be packed into an unsigned integer.
>
> return:
> Unsigned 32 bit integer containing the packed encoding of the vector.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/packUnorm.xhtml

---

vec4 unpackSnorm4x8(uint v) 

> Unpack floating-point values from an unsigned integer.
> Unpack single 32-bit unsigned integers into four 8-bit signed integers.
> Then, each component is converted to a normalized floating-point value to generate the returned four-component vector.
> The conversion for unpacked fixed point value f to floating-point is performed as follows:
>
> clamp(f / 127.0, -1.0, 1.0)
>
> The first component of the returned vector will be extracted from the least significant bits of the input; the last component will be extracted from the most significant bits.
>
> param v:
> An unsigned integer containing packed floating-point values.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/unpackUnorm.xhtml

---

## Bitwise functions

vec_int_type
vec_uint_type | bitfieldExtract(vec_int_type value, int offset, int bits)
bitfieldExtract(vec_uint_type value, int offset, int bits) | Extracts a range of bits from an integer.
vec_int_type
vec_uint_type | bitfieldInsert(vec_int_type base, vec_int_type insert, int offset, int bits)
bitfieldInsert(vec_uint_type base, vec_uint_type insert, int offset, int bits) | Insert a range of bits into an integer.
vec_int_type
vec_uint_type | bitfieldReverse(vec_int_type value)
bitfieldReverse(vec_uint_type value) | Reverse the order of bits in an integer.
vec_int_type
vec_uint_type | bitCount(vec_int_type value)
bitCount(vec_uint_type value) | Counts the number of 1 bits in an integer.
vec_int_type
vec_uint_type | findLSB(vec_int_type value)
findLSB(vec_uint_type value) | Find the index of the least significant bit set to 1 in an integer.
vec_int_type
vec_uint_type | findMSB(vec_int_type value)
findMSB(vec_uint_type value) | Find the index of the most significant bit set to 1 in an integer.
void
void | imulExtended(vec_int_type x, vec_int_type y, out vec_int_type msb, out vec_int_type lsb)
umulExtended(vec_uint_type x, vec_uint_type y, out vec_uint_type msb, out vec_uint_type lsb) | Multiplies two 32-bit numbers and produce a 64-bit result.
vec_uint_type | uaddCarry(vec_uint_type x, vec_uint_type y, out vec_uint_type carry) | Adds two unsigned integers and generates carry.
vec_uint_type | usubBorrow(vec_uint_type x, vec_uint_type y, out vec_uint_type borrow) | Subtracts two unsigned integers and generates borrow.
vec_type | ldexp(vec_type x, out vec_int_type exp) | Assemble a floating-point number from a value and exponent.
vec_type | frexp(vec_type x, out vec_int_type exp) | Splits a floating-point number (x) into significand integral
components

### Bitwise function descriptions

vec_int_type bitfieldExtract(vec_int_type value, int offset, int bits) 

> Extracts a subset of the bits of value and returns it in the least significant bits of the result.
> The range of bits extracted is [offset, offset + bits - 1].
> The most significant bits of the result will be set to zero.
>
> Note
> If bits is zero, the result will be zero.
>
>
> Warning
> The result will be undefined if:
>
> offset or bits is negative.
> if the sum of offset and bits is greater than the number of bits used to store the operand.
>
>
>
> param value:
> The integer from which to extract bits.
>
> param offset:
> The index of the first bit to extract.
>
> param bits:
> The number of bits to extract.
>
> return:
> Integer with the requested bits.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/bitfieldExtract.xhtml

---

vec_uint_type bitfieldExtract(vec_uint_type value, int offset, int bits) 

> Component-wise Function.
> Extracts a subset of the bits of value and returns it in the least significant bits of the result.
> The range of bits extracted is [offset, offset + bits - 1].
> The most significant bits will be set to the value of offset + base - 1 (i.e., it is sign extended to the width of the return type).
>
> Note
> If bits is zero, the result will be zero.
>
>
> Warning
> The result will be undefined if:
>
> offset or bits is negative.
> if the sum of offset and bits is greater than the number of bits used to store the operand.
>
>
>
> param value:
> The integer from which to extract bits.
>
> param offset:
> The index of the first bit to extract.
>
> param bits:
> The number of bits to extract.
>
> return:
> Integer with the requested bits.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/bitfieldExtract.xhtml

---

vec_uint_type bitfieldExtract(vec_uint_type value, int offset, int bits) 

vec_uint_type bitfieldInsert(vec_uint_type base, vec_uint_type insert, int offset, int bits) 

> Component-wise Function.
> Inserts the bits least significant bits of insert into base at offset offset.
> The returned value will have bits [offset, offset + bits + 1] taken from [0, bits - 1] of insert and
> all other bits taken directly from the corresponding bits of base.
>
> Note
> If bits is zero, the result will be the original value of base.
>
>
> Warning
> The result will be undefined if:
>
> offset or bits is negative.
> if the sum of offset and bits is greater than the number of bits used to store the operand.
>
>
>
> param base:
> The integer into which to insert insert.
>
> param insert:
> The value of the bits to insert.
>
> param offset:
> The index of the first bit to insert.
>
> param bits:
> The number of bits to insert.
>
> return:
> base with inserted bits.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/bitfieldInsert.xhtml

---

vec_int_type bitfieldReverse(vec_int_type value) 

vec_uint_type bitfieldReverse(vec_uint_type value) 

> Component-wise Function.
> Reverse the order of bits in an integer.
> The bit numbered n will be taken from bit (bits - 1) - n of value, where bits is the total number of bits used to represent value.
>
> param value:
> The value whose bits to reverse.
>
> return:
> value but with its bits reversed.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/bitfieldReverse.xhtml

---

vec_int_type bitCount(vec_int_type value) 

vec_uint_type bitCount(vec_uint_type value) 

> Component-wise Function.
> Counts the number of 1 bits in an integer.
>
> param value:
> The value whose bits to count.
>
> return:
> The number of bits that are set to 1 in the binary representation of value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/bitCount.xhtml

---

vec_int_type findLSB(vec_int_type value) 

vec_uint_type findLSB(vec_uint_type value) 

> Component-wise Function.
> Find the index of the least significant bit set to 1.
>
> Note
> If value is zero, -1 will be returned.
>
>
> param value:
> The value whose bits to scan.
>
> return:
> The bit number of the least significant bit that is set to 1 in the binary representation of value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/findLSB.xhtml

---

vec_int_type findMSB(vec_int_type value) 

vec_uint_type findMSB(vec_uint_type value) 

> Component-wise Function.
> Find the index of the most significant bit set to 1.
>
> Note
>
> For signed integer types, the sign bit is checked first and then:
> For positive integers, the result will be the bit number of the most significant bit that is set to 1.
> For negative integers, the result will be the bit number of the most significant bit set to 0.
>
>
>
>
>
> Note
> For a value of zero or negative 1, -1 will be returned.
>
>
> param value:
> The value whose bits to scan.
>
> return:
> The bit number of the most significant bit that is set to 1 in the binary representation of value.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/findMSB.xhtml

---

void imulExtended(vec_int_type x, vec_int_type y, out vec_int_type msb, out vec_int_type lsb) 

> Component-wise Function.
> Perform 32-bit by 32-bit signed multiplication to produce a 64-bit result.
> The 32 least significant bits of this product are returned in lsb and the 32 most significant bits are returned in msb.
>
> param x:
> The first multiplicand.
>
> param y:
> The second multiplicand.
>
> param msb:
> The variable to receive the most significant word of the product.
>
> param lsb:
> The variable to receive the least significant word of the product.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/umulExtended.xhtml

---

void umulExtended(vec_uint_type x, vec_uint_type y, out vec_uint_type msb, out vec_uint_type lsb) 

> Component-wise Function.
> Perform 32-bit by 32-bit unsigned multiplication to produce a 64-bit result.
> The 32 least significant bits of this product are returned in lsb and the 32 most significant bits are returned in msb.
>
> param x:
> The first multiplicand.
>
> param y:
> The second multiplicand.
>
> param msb:
> The variable to receive the most significant word of the product.
>
> param lsb:
> The variable to receive the least significant word of the product.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/umulExtended.xhtml

---

vec_uint_type uaddCarry(vec_uint_type x, vec_uint_type y, out vec_uint_type carry) 

> Component-wise Function.
> Add unsigned integers and generate carry.
> adds two 32-bit unsigned integer variables (scalars or vectors) and generates a 32-bit unsigned integer result, along with a carry output.
> The value carry is .
>
> param x:
> The first operand.
>
> param y:
> The second operand.
>
> param carry:
> 0 if the sum is less than 232, otherwise 1.
>
> return:
> (x + y) % 2^32.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/uaddCarry.xhtml

---

vec_uint_type usubBorrow(vec_uint_type x, vec_uint_type y, out vec_uint_type borrow) 

> Component-wise Function.
> Subtract unsigned integers and generate borrow.
>
> param x:
> The first operand.
>
> param y:
> The second operand.
>
> param borrow:
> 0 if x >= y, otherwise 1.
>
> return:
> The difference of x and y if non-negative, or 232 plus that difference otherwise.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/usubBorrow.xhtml

---

vec_type ldexp(vec_type x, out vec_int_type exp) 

> Component-wise Function.
> Assembles a floating-point number from a value and exponent.
>
> Warning
> If this product is too large to be represented in the floating-point
> type, the result is undefined.
>
>
> param x:
> The value to be used as a source of significand.
>
> param exp:
> The value to be used as a source of exponent.
>
> return:
> x * 2^exp
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/ldexp.xhtml

---

vec_type frexp(vec_type x, out vec_int_type exp) 

> Component-wise Function.
> Extracts x into a floating-point significand in the range [0.5, 1.0) and in integral exponent of two, such that:
> x = significand * 2 ^ exponent
>
>
> For a floating-point value of zero, the significand and exponent are both zero.
>
> Warning
> For a floating-point value that is an infinity or a floating-point NaN, the results are undefined.
>
>
> param x:
> The value from which significand and exponent are to be extracted.
>
> param exp:
> The variable into which to place the exponent of x.
>
> return:
> The significand of x.
>
>
> https://www.khronos.org/registry/OpenGL-Refpages/gl4/html/frexp.xhtml

---
# Shader preprocessor

## Why use a shader preprocessor?

In programming languages, a preprocessor allows changing the code before the
compiler reads it. Unlike the compiler, the preprocessor does not care about
whether the syntax of the preprocessed code is valid. The preprocessor always
performs what the directives tell it to do. A directive is a statement
starting with a hash symbol (#). It is not a keyword of the shader
language (such as if or for), but a special kind of token within the
language.

To avoid repetition and improve code reuse, you can use a shader preprocessor
within text-based shaders. The syntax is similar to what most GLSL shader
compilers support (which in turn is similar to the C/C++ preprocessor).

Note

The shader preprocessor is not available in visual shaders.
If you need to introduce preprocessor statements to a visual shader, you can
convert it to a text-based shader using the Convert to Shader option in
the VisualShader inspector resource dropdown. This conversion is a one-way
operation; text shaders cannot be converted back to visual shaders.

## Directives

### General syntax

- Preprocessor directives do not use brackets ({}), but can use parentheses.
- Preprocessor directives never end with semicolons (with the exception of #define,
where this is allowed but potentially dangerous).
- Preprocessor directives can span several lines by ending each line with a
backslash (\). The first line break not featuring a backslash will end
the preprocessor statement.

### #define

Syntax: #define  [replacement_code].

Defines the identifier after that directive as a macro, and replaces all
successive occurrences of it with the replacement code given in the shader.
Replacement is performed on a "whole words" basis, which means no replacement is
performed if the string is part of another string (without any spaces or
operators separating it).

Defines with replacements may also have one or more arguments, which can then
be passed when referencing the define (similar to a function call).

If the replacement code is not defined, the identifier may only be used with
#ifdef or #ifndef directives.

If the concatenation symbol (##) is present in the replacement code then
it will be removed upon macro insertion, together with any space surrounding
it, and join the surrounding words and arguments into a new token.

```glsl
uniform sampler2D material0;
#define SAMPLE(N) vec4 tex##N = texture(material##N, UV)
void fragment() {
    SAMPLE(0);
    ALBEDO = tex0.rgb;
}
```

Compared to constants (const CONSTANT = value;), #define can be used
anywhere within the shader (including in uniform hints).
#define can also be used to insert arbitrary shader code at any location,
while constants can't do that.

```glsl
shader_type spatial;
// Notice the lack of semicolon at the end of the line, as the replacement text
// shouldn't insert a semicolon on its own.
// If the directive ends with a semicolon, the semicolon is inserted in every usage
// of the directive, even when this causes a syntax error.
#define USE_MY_COLOR
#define MY_COLOR vec3(1, 0, 0)
// Replacement with arguments.
// All arguments are required (no default values can be provided).
#define BRIGHTEN_COLOR(r, g, b) vec3(r + 0.5, g + 0.5, b + 0.5)
// Multiline replacement using backslashes for continuation:
#define SAMPLE(param1, param2, param3, param4) long_function_call( \
        param1, \
        param2, \
        param3, \
        param4 \
)
void fragment() {
#ifdef USE_MY_COLOR
    ALBEDO = MY_COLOR;
#endif
}
```

Defining a #define for an identifier that is already defined results in an
error. To prevent this, use #undef .

### #undef

Syntax: #undef identifier

The #undef directive may be used to cancel a previously defined #define directive:

```glsl
#define MY_COLOR vec3(1, 0, 0)
vec3 get_red_color() {
    return MY_COLOR;
}
#undef MY_COLOR
#define MY_COLOR vec3(0, 1, 0)
vec3 get_green_color() {
    return MY_COLOR;
}
// Like in most preprocessors, undefining a define that was not previously defined is allowed
// (and won't print any warning or error).
#undef THIS_DOES_NOT_EXIST
```

Without #undef in the above example, there would be a macro redefinition error.

### #if

Syntax: #if 

The #if directive checks whether the condition passed. If it evaluates
to a non-zero value, the code block is included, otherwise it is skipped.

To evaluate correctly, the condition must be an expression giving a simple
floating-point, integer or boolean result. There may be multiple condition
blocks connected by && (AND) or || (OR) operators. It may be continued
by an #else block, but must be ended with the #endif directive.

```glsl
#define VAR 3
#define USE_LIGHT 0 // Evaluates to `false`.
#define USE_COLOR 1 // Evaluates to `true`.
#if VAR == 3 && (USE_LIGHT || USE_COLOR)
// Condition is `true`. Include this portion in the final shader.
#endif
```

Using the defined() preprocessor function, you can check whether the
passed identifier is defined a by #define placed above that directive. This
is useful for creating multiple shader versions in the same file. It may be
continued by an #else block, but must be ended with the #endif directive.

The defined() function's result can be negated by using the ! (boolean NOT)
symbol in front of it. This can be used to check whether a define is not set.

```glsl
#define USE_LIGHT
#define USE_COLOR
// Correct syntax:
#if defined(USE_LIGHT) || defined(USE_COLOR) || !defined(USE_REFRACTION)
// Condition is `true`. Include this portion in the final shader.
#endif
```

Be careful, as defined() must only wrap a single identifier within parentheses, never more:

```glsl
// Incorrect syntax (parentheses are not placed where they should be):
#if defined(USE_LIGHT || USE_COLOR || !USE_REFRACTION)
// This will cause an error or not behave as expected.
#endif
```

Tip

In the shader editor, preprocessor branches that evaluate to false (and
are therefore excluded from the final compiled shader) will appear grayed
out. This does not apply to runtime if statements.

#if preprocessor versus if statement: Performance caveats

The shading language supports runtime if statements:

```glsl
uniform bool USE_LIGHT = true;
if (USE_LIGHT) {
    // This part is included in the compiled shader, and always run.
} else {
    // This part is included in the compiled shader, but never run.
}
```

If the uniform is never changed, this behaves identical to the following usage
of the #if preprocessor statement:

```glsl
#define USE_LIGHT
#if defined(USE_LIGHT)
// This part is included in the compiled shader, and always run.
#else
// This part is *not* included in the compiled shader (and therefore never run).
#endif
```

However, the #if variant can be faster in certain scenarios. This is because
all runtime branches in a shader are still compiled and variables within
those branches may still take up register space, even if they are never run in
practice.

Modern GPUs are quite effective [https://medium.com/@jasonbooth_86226/branching-on-a-gpu-18bfc83694f2]
at performing "static" branching. "Static" branching refers to if statements where
all pixels/vertices evaluate to the same result in a given shader invocation. However,
high amounts of VGPRs (which can be caused by
having too many branches) can still slow down shader execution significantly.

### #elif

The #elif directive stands for "else if" and checks the condition passed if
the above #if evaluated to false. #elif can only be used within an
#if block. It is possible to use several #elif statements after an #if statement.

```glsl
#define VAR 2
#if VAR == 0
// Not included.
#elif VAR == 1
// Not included.
#elif VAR == 2
// Condition is `true`. Include this portion in the final shader.
#else
// Not included.
#endif
```

Like with #if, the defined() preprocessor function can be used:

```glsl
#define SHADOW_QUALITY_MEDIUM
#if defined(SHADOW_QUALITY_HIGH)
// High shadow quality.
#elif defined(SHADOW_QUALITY_MEDIUM)
// Medium shadow quality.
#else
// Low shadow quality.
#endif
```

### #ifdef

Syntax: #ifdef 

This is a shorthand for #if defined(...). Checks whether the passed
identifier is defined by #define placed above that directive. This is useful
for creating multiple shader versions in the same file. It may be continued by an
#else block, but must be ended with the #endif directive.

```glsl
#define USE_LIGHT
#ifdef USE_LIGHT
// USE_LIGHT is defined. Include this portion in the final shader.
#endif
```

The processor does not support #elifdef as a shortcut for #elif defined(...).
Instead, use the following series of #ifdef and #else when you need more
than two branches:

```glsl
#define SHADOW_QUALITY_MEDIUM
#ifdef SHADOW_QUALITY_HIGH
// High shadow quality.
#else
#ifdef SHADOW_QUALITY_MEDIUM
// Medium shadow quality.
#else
// Low shadow quality.
#endif // This ends `SHADOW_QUALITY_MEDIUM`'s branch.
#endif // This ends `SHADOW_QUALITY_HIGH`'s branch.
```

### #ifndef

Syntax: #ifndef 

This is a shorthand for #if !defined(...). Similar to #ifdef, but checks
whether the passed identifier is not defined by #define before that
directive.

This is the exact opposite of #ifdef; it will always match in situations
where #ifdef would never match, and vice versa.

```glsl
#define USE_LIGHT
#ifndef USE_LIGHT
// Evaluates to `false`. This portion won't be included in the final shader.
#endif
#ifndef USE_COLOR
// Evaluates to `true`. This portion will be included in the final shader.
#endif
```

### #else

Syntax: #else

Defines the optional block which is included when the previously defined #if,
#elif, #ifdef or #ifndef directive evaluates to false.

```glsl
shader_type spatial;
#define MY_COLOR vec3(1.0, 0, 0)
void fragment() {
#ifdef MY_COLOR
    ALBEDO = MY_COLOR;
#else
    ALBEDO = vec3(0, 0, 1.0);
#endif
}
```

### #endif

Syntax: #endif

Used as terminator for the #if, #ifdef, #ifndef or subsequent #else directives.

### #error

Syntax: #error 

The #error directive forces the preprocessor to emit an error with optional message.
For example, it's useful when used within #if block to provide a strict limitation of the
defined value.

```glsl
#define MAX_LOD 3
#define LOD 4
#if LOD > MAX_LOD
#error LOD exceeds MAX_LOD
#endif
```

### #include

Syntax: #include "path"

The #include directive includes the entire content of a shader include
file in a shader. "path" can be an absolute res:// path or relative to
the current shader file. Relative paths are only allowed in shaders that are
saved to .gdshader or .gdshaderinc files, while absolute paths can be
used in shaders that are built into a scene/resource file.

You can create new shader includes by using the File > Create Shader Include
menu option of the shader editor, or by creating a new ShaderInclude resource
in the FileSystem dock.

Shader includes can be included from within any shader, or other shader include, at
any point in the file.

When including shader includes in the global scope of a shader, it is recommended
to do this after the initial shader_type statement.

You can also include shader includes from within the body a function. Please note that
the shader editor is likely going to report errors for your shader include's code, as it
may not be valid outside of the context that it was written for. You can either choose
to ignore these errors (the shader will still compile fine), or you can wrap the include
in an #ifdef block that checks for a define from your shader.

#include is useful for creating libraries of helper functions (or macros)
and reducing code duplication. When using #include, be careful about naming
collisions, as redefining functions or macros is not allowed.

#include is subject to several restrictions:

- Only shader include resources (ending with .gdshaderinc) can be included.
.gdshader files cannot be included by another shader, but a
.gdshaderinc file can include other .gdshaderinc files.
- Cyclic dependencies are not allowed and will result in an error.
- To avoid infinite recursion, include depth is limited to 25 steps.

Example shader include file:

```glsl
// fancy_color.gdshaderinc
// While technically allowed, there is usually no `shader_type` declaration in include files.
vec3 get_fancy_color() {
    return vec3(0.3, 0.6, 0.9);
}
```

Example base shader (using the include file we created above):

```glsl
// material.gdshader
shader_type spatial;
#include "res://fancy_color.gdshaderinc"
void fragment() {
    // No error, as we've included a definition for `get_fancy_color()` via the shader include.
    COLOR = get_fancy_color();
}
```

### #pragma

Syntax: #pragma value

The #pragma directive provides additional information to the preprocessor or compiler.

Currently, it may have only one value: disable_preprocessor. If you don't need
the preprocessor, use that directive to speed up shader compilation by excluding
the preprocessor step.

```glsl
#pragma disable_preprocessor
#if USE_LIGHT
// This causes a shader compilation error, as the `#if USE_LIGHT` and `#endif`
// are included as-is in the final shader code.
#endif
```

## Built-in defines

### Current renderer

Since Godot 4.4, you can check which renderer is currently used with the built-in
defines CURRENT_RENDERER, RENDERER_COMPATIBILITY, RENDERER_MOBILE,
and RENDERER_FORWARD_PLUS:

- CURRENT_RENDERER is set to either 0, 1, or 2 depending on the
current renderer.
- RENDERER_COMPATIBILITY is always 0.
- RENDERER_MOBILE is always 1.
- RENDERER_FORWARD_PLUS is always 2.

As an example, this shader sets ALBEDO to a different color in each renderer:

```glsl
shader_type spatial;
void fragment() {
#if CURRENT_RENDERER == RENDERER_COMPATIBILITY
    ALBEDO = vec3(0.0, 0.0, 1.0);
#elif CURRENT_RENDERER == RENDERER_MOBILE
    ALBEDO = vec3(1.0, 0.0, 0.0);
#else // CURRENT_RENDERER == RENDERER_FORWARD_PLUS
    ALBEDO = vec3(0.0, 1.0, 0.0);
#endif
}
```
# Spatial shaders

Spatial shaders are used for shading 3D objects. They are the most complex type of shader Godot offers.
Spatial shaders are highly configurable with different render modes and different rendering options
(e.g. Subsurface Scattering, Transmission, Ambient Occlusion, Rim lighting, etc.). Users can optionally
write vertex, fragment, and light processor functions to affect how objects are drawn.

## Render modes

For visual examples of these render modes, see Standard Material 3D and ORM Material 3D.

Render mode | Description
blend_mix | Mix blend mode (alpha is transparency), default.
blend_add | Additive blend mode.
blend_sub | Subtractive blend mode.
blend_mul | Multiplicative blend mode.
blend_premul_alpha | Premultiplied alpha blend mode (fully transparent = add, fully opaque = mix).
depth_draw_opaque | Only draw depth for opaque geometry (not transparent).
depth_draw_always | Always draw depth (opaque and transparent).
depth_draw_never | Never draw depth.
depth_prepass_alpha | Do opaque depth pre-pass for transparent geometry.
depth_test_disabled | Disable depth testing.
depth_test_default | Depth test will discard the pixel if it is behind other pixels.
In Forward+ only, the pixel is also discarded if it's at the exact same depth as another pixel.
depth_test_inverted | Depth test will discard the pixel if it is in front of other pixels. Useful for stencil effects.
sss_mode_skin | Subsurface Scattering mode for skin (optimizes visuals for human skin, e.g. boosted red channel).
cull_back | Cull back-faces (default).
cull_front | Cull front-faces.
cull_disabled | Culling disabled (double sided).
unshaded | Result is just albedo. No lighting/shading happens in material, making it faster to render.
wireframe | Geometry draws using lines (useful for troubleshooting).
When using the Compatibility renderer, you must call
RenderingServer.set_debug_generate_wireframes(true) before the mesh is loaded for wireframe
rendering to work. In the Compatibility renderer, backface culling is always disabled in wireframe
mode, while in the Forward+ and Mobile renderers, the cull mode is respected.
debug_shadow_splits | Directional shadows are drawn using different colors for each split (useful for troubleshooting).
diffuse_burley | Burley (Disney PBS) for diffuse (default).
diffuse_lambert | Lambert shading for diffuse.
diffuse_lambert_wrap | Lambert-wrap shading (roughness-dependent) for diffuse.
diffuse_toon | Toon shading for diffuse.
specular_schlick_ggx | Schlick-GGX for direct light specular lobes (default).
specular_toon | Toon for direct light specular lobes.
specular_disabled | Disable direct light specular lobes. Doesn't affect reflected light (use SPECULAR = 0.0 instead).
skip_vertex_transform | VERTEX, NORMAL, TANGENT, and BITANGENT
need to be transformed manually in the vertex() function.
world_vertex_coords | VERTEX, NORMAL, TANGENT, and BITANGENT
are modified in world space instead of model space.
ensure_correct_normals | Use when non-uniform scale is applied to mesh (note: currently unimplemented).
shadows_disabled | Disable computing shadows in shader. The shader will not receive shadows, but can still cast them.
ambient_light_disabled | Disable contribution from ambient light and radiance map.
shadow_to_opacity | Lighting modifies the alpha so shadowed areas are opaque and
non-shadowed areas are transparent. Useful for overlaying shadows onto
a camera feed in AR.
vertex_lighting | Use vertex-based lighting instead of per-pixel lighting.
particle_trails | Enables the trails when used on particle geometry.
alpha_to_coverage | Alpha antialiasing mode, see here [https://github.com/godotengine/godot/pull/40364] for more.
alpha_to_coverage_and_one | Alpha antialiasing mode, see here [https://github.com/godotengine/godot/pull/40364] for more.
fog_disabled | Disable receiving depth-based or volumetric fog. Useful for blend_add materials like particles.

## Stencil modes

Note

Stencil support is experimental, use at your own risk.
We will try to not break compatibility as much as possible,
but if significant flaws are found in the API, it may change
in the next minor version.

Stencil operations are a set of operations that allow writing to
an efficient buffer in an hardware-accelerated manner.
This is generally used to mask in or out parts of the scene.

Some of the most well-known uses are:

- Outlines: Mask out the inner mesh that is being outlined to avoid inner outlines.
- X-Ray: Display a mesh behind other objects.
- Portals: Draw geometry that is normally "impossible" (non-Euclidian) by masking objects.

Note

You can only read from the stencil buffer in the transparent pass.
Any attempt to read in the opaque pass will fail, as it's currently not supported behavior.

Note that for compositor effects, the main renderer's stencil buffer can't be copied
to a custom texture.

Stencil mode | Description
read | Read from the stencil buffer.
write | Write reference value to the stencil buffer.
write_if_depth_fail | Write reference value to the stencil buffer if the depth test fails.
compare_always | Always pass stencil test.
compare_equal | Pass stencil test if the reference value is equal to the stencil buffer value.
compare_not_equal | Pass stencil test if the reference value is not equal to the stencil buffer value.
compare_less | Pass stencil test if the reference value is less than the stencil buffer value.
compare_less_or_equal | Pass stencil test if the reference value is less than or equal to the stencil buffer value.
compare_greater | Pass stencil test if the reference value is greater than the stencil buffer value.
compare_greater_or_equal | Pass stencil test if the reference value is greater than or equal to the stencil buffer value.

## Built-ins

Values marked as in are read-only. Values marked as out can optionally be written to and will
not necessarily contain sensible values. Values marked as inout provide a sensible default
value, and can optionally be written to. Samplers cannot be written to so they are not marked.

Not all built-ins are available in all processing functions. To access a vertex
built-in from the fragment() function, you can use a varying.
The same applies for accessing fragment built-ins from the light() function.

## Global built-ins

Global built-ins are available everywhere, including custom functions.

Built-in | Description
in float TIME | Global time since the engine has started, in seconds. It repeats after every 3,600
seconds (which can be changed with the
rollover
setting). It's affected by time_scale but not by pausing.
If you need a TIME variable that is not affected by time scale, add your own
global shader uniform and update it each
frame.
in float PI | A PI constant (3.141592).
The ratio of a circle's circumference to its diameter and the number of radians in a half turn.
in float TAU | A TAU constant (6.283185).
Equivalent to PI * 2 and the number of radians in a full turn.
in float E | An E constant (2.718281). Euler's number, the base of the natural logarithm.
in bool OUTPUT_IS_SRGB | true when output is in sRGB color space (this is true in the Compatibility
renderer, false in Forward+ and Mobile).
in float CLIP_SPACE_FAR | Clip space far z value.
In the Forward+ or Mobile renderers, it's 0.0.
In the Compatibility renderer, it's -1.0.
in bool IS_MULTIVIEW | true when output is stereoscopic (XR), false when output is monoscopic.
in bool IN_SHADOW_PASS | true when the shader is being rendered in a shadow mapping pass, false otherwise.
This can be used to render objects differently in shadow maps compared to their regular rendering.

## Vertex built-ins

Vertex data (VERTEX, NORMAL, TANGENT, and BITANGENT) are presented in model space
(also called local space). If not written to, these values will not be modified and be
passed through as they came, then transformed into view space to be used in fragment().

They can optionally be presented in world space by using the world_vertex_coords render mode.

Users can disable the built-in modelview transform (projection will still happen later) and do
it manually with the following code:

```glsl
shader_type spatial;
render_mode skip_vertex_transform;
void vertex() {
    VERTEX = (MODELVIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
    NORMAL = normalize((MODELVIEW_MATRIX * vec4(NORMAL, 0.0)).xyz);
    BINORMAL = normalize((MODELVIEW_MATRIX * vec4(BINORMAL, 0.0)).xyz);
    TANGENT = normalize((MODELVIEW_MATRIX * vec4(TANGENT, 0.0)).xyz);
}
```

Other built-ins, such as UV, UV2, and COLOR, are also passed through to the fragment() function if not modified.

Users can override the modelview and projection transforms using the POSITION built-in. If POSITION is written
to anywhere in the shader, it will always be used, so the user becomes responsible for ensuring that it always has
an acceptable value. When POSITION is used, the value from VERTEX is ignored and projection does not happen.
However, the value passed to the fragment shader still comes from VERTEX.

For instancing, the INSTANCE_CUSTOM variable contains the instance custom data. When using particles, this information
is usually:

- x: Rotation angle in radians.
- y: Phase during lifetime (0.0 to 1.0).
- z: Animation frame.

This allows you to easily adjust the shader to a particle system using default particle material. When writing a custom particle
shader, this value can be used as desired.

Built-in | Description
in vec2 VIEWPORT_SIZE | Size of viewport (in pixels).
in mat4 VIEW_MATRIX | World space to view space transform.
in mat4 INV_VIEW_MATRIX | View space to world space transform.
in mat4 MAIN_CAM_INV_VIEW_MATRIX | View space to world space transform of the camera used
to draw the current viewport.
in mat4 INV_PROJECTION_MATRIX | Clip space to view space transform.
in vec3 NODE_POSITION_WORLD | Node position, in world space.
in vec3 NODE_POSITION_VIEW | Node position, in view space.
in vec3 CAMERA_POSITION_WORLD | Camera position, in world space. Represents the
midpoint of the two eyes when in multiview/stereo
rendering.
in vec3 CAMERA_DIRECTION_WORLD | Camera direction, in world space.
in uint CAMERA_VISIBLE_LAYERS | Cull layers of the camera rendering the current pass.
in int INSTANCE_ID | Instance ID for instancing.
in vec4 INSTANCE_CUSTOM | Instance custom data (for particles, mostly).
in int VIEW_INDEX | The view that we are rendering.
VIEW_MONO_LEFT (0) for Mono (not multiview) or
left eye, VIEW_RIGHT (1) for right eye.
in int VIEW_MONO_LEFT | Constant for Mono or left eye, always 0.
in int VIEW_RIGHT | Constant for right eye, always 1.
in vec3 EYE_OFFSET | Position offset for the eye being rendered, in view
space. Only applicable for multiview rendering.
inout vec3 VERTEX | Position of the vertex, in model space.
In world space if world_vertex_coords is used.
in int VERTEX_ID | The index of the current vertex in the vertex buffer.
inout vec3 NORMAL | Normal in model space.
In world space if world_vertex_coords is used.
inout vec3 TANGENT | Tangent in model space.
In world space if world_vertex_coords is used.
inout vec3 BINORMAL | Binormal in model space.
In world space if world_vertex_coords is used.
out vec4 POSITION | If written to on any branch, overrides final vertex
position in clip space.
inout vec2 UV | UV main channel.
inout vec2 UV2 | UV secondary channel.
inout vec4 COLOR | Color from vertices. Limited to values between 0.0
and 1.0 for each channel and 8 bits per channel
precision (256 possible levels). Alpha channel is
supported. Values outside the allowed range are
clamped, and values may be rounded due to precision
limitations. Use CUSTOM0-CUSTOM3 to pass data
with more precision if needed.
out float ROUGHNESS | Roughness for vertex lighting.
inout float POINT_SIZE | Point size for point rendering.
inout mat4 MODELVIEW_MATRIX | Model/local space to view space transform
(use if possible).
inout mat3 MODELVIEW_NORMAL_MATRIX |
in mat4 MODEL_MATRIX | Model/local space to world space transform.
in mat3 MODEL_NORMAL_MATRIX |
inout mat4 PROJECTION_MATRIX | View space to clip space transform.
in uvec4 BONE_INDICES |
in vec4 BONE_WEIGHTS |
in vec4 CUSTOM0 | Custom value from vertex primitive. When using extra
UVs, xy is UV3 and zw is UV4.
in vec4 CUSTOM1 | Custom value from vertex primitive. When using extra
UVs, xy is UV5 and zw is UV6.
in vec4 CUSTOM2 | Custom value from vertex primitive. When using extra
UVs, xy is UV7 and zw is UV8.
in vec4 CUSTOM3 | Custom value from vertex primitive.
out float Z_CLIP_SCALE | If written to on any branch, scales the vertex towards
the camera to avoid clipping into things like walls.
Lighting and shadows will continue to work correctly
when this is written to, but screen-space effects like
SSAO and SSR may break with lower scales. Try to keep
this value as close to 1.0 as possible.

Note

MODELVIEW_MATRIX combines both the MODEL_MATRIX and VIEW_MATRIX and is better suited when floating point issues may arise. For example, if the object is very far away from the world origin, you may run into floating point issues when using the separated MODEL_MATRIX and VIEW_MATRIX.

Note

INV_VIEW_MATRIX is the matrix used for rendering the object in that pass, unlike MAIN_CAM_INV_VIEW_MATRIX, which is the matrix of the camera in the scene. In the shadow pass, INV_VIEW_MATRIX's view is based on the camera that is located at the position of the light.

## Fragment built-ins

The default use of a Godot fragment processor function is to set up the material properties of your object
and to let the built-in renderer handle the final shading. However, you are not required to use all
these properties, and if you don't write to them, Godot will optimize away the corresponding functionality.

Built-in | Description
in vec2 VIEWPORT_SIZE | Size of viewport (in pixels).
in vec4 FRAGCOORD | Coordinate of pixel center in screen space. xy specifies position in window. Upper-left of
the viewport is the origin, (0.0, 0.0). Bottom-right of the viewport is (1.0, 1.0).
z specifies fragment depth. It is also used as the output value for the fragment depth
unless DEPTH is written to.
in bool FRONT_FACING | true if current face is front facing, false otherwise.
in vec3 VIEW | Normalized vector from fragment position to camera (in view space). This is the same for both
perspective and orthogonal cameras.
in vec2 UV | UV that comes from the vertex() function.
in vec2 UV2 | UV2 that comes from the vertex() function.
in vec4 COLOR | COLOR that comes from the vertex() function.
in vec2 POINT_COORD | Point coordinate for drawing points with POINT_SIZE.
in mat4 MODEL_MATRIX | Model/local space to world space transform.
in mat3 MODEL_NORMAL_MATRIX | Model/local space to world space transform for normals. This is the same as MODEL_MATRIX
by default unless the object is scaled non-uniformly, in which case this is set to
transpose(inverse(mat3(MODEL_MATRIX))).
in mat4 VIEW_MATRIX | World space to view space transform.
in mat4 INV_VIEW_MATRIX | View space to world space transform.
in mat4 PROJECTION_MATRIX | View space to clip space transform.
in mat4 INV_PROJECTION_MATRIX | Clip space to view space transform.
in vec3 NODE_POSITION_WORLD | Node position, in world space.
in vec3 NODE_POSITION_VIEW | Node position, in view space.
in vec3 CAMERA_POSITION_WORLD | Camera position, in world space. Represents the midpoint of the two eyes when in
multiview/stereo rendering.
in vec3 CAMERA_DIRECTION_WORLD | Camera direction, in world space.
in uint CAMERA_VISIBLE_LAYERS | Cull layers of the camera rendering the current pass.
in vec3 VERTEX | Position of the fragment (pixel), in view space. It is the VERTEX value from vertex()
interpolated between the face's vertices and transformed into view space.
If skip_vertex_transform is enabled, it may not be in view space.
inout vec3 LIGHT_VERTEX | A writable version of VERTEX that can be used to alter light and shadows. Writing to this
will not change the position of the fragment.
in int VIEW_INDEX | The view that we are rendering. Used to distinguish between views in multiview/stereo rendering.
VIEW_MONO_LEFT (0) for Mono (not multiview) or
left eye, VIEW_RIGHT (1) for right eye.
in int VIEW_MONO_LEFT | Constant for Mono or left eye, always 0.
in int VIEW_RIGHT | Constant for right eye, always 1.
in vec3 EYE_OFFSET | Position offset for the eye being rendered, in view space. Only applicable for multiview
rendering.
sampler2D SCREEN_TEXTURE | Removed in Godot 4. Use a sampler2D with hint_screen_texture instead.
in vec2 SCREEN_UV | Screen UV coordinate for the current pixel.
sampler2D DEPTH_TEXTURE | Removed in Godot 4. Use a sampler2D with hint_depth_texture instead.
out float DEPTH | Custom depth value (range [0.0, 1.0]). If DEPTH is written to in any shader branch,
then you are responsible for setting DEPTH for all other branches.
Otherwise, the graphics API will leave them uninitialized.
inout vec3 NORMAL | Normal that comes from the vertex() function, in view space.
If skip_vertex_transform is enabled, it may not be in view space.
inout vec3 TANGENT | Tangent that comes from the vertex() function, in view space.
If skip_vertex_transform is enabled, it may not be in view space.
inout vec3 BINORMAL | Binormal that comes from the vertex() function, in view space.
If skip_vertex_transform is enabled, it may not be in view space.
out vec3 NORMAL_MAP | Set normal here in tangent space if reading normal from a texture instead of NORMAL.
The blue channel is ignored, as it's reconstructed in the engine instead.
This allows normal maps with RGTC compression to work.
out float NORMAL_MAP_DEPTH | Depth from NORMAL_MAP. Defaults to 1.0.
out vec3 BENT_NORMAL_MAP | Set bent normal map here in tangent space to enable
bent normals.
This is used to improve specular occlusion, and requires a specially authored bent normal map.
The blue channel is ignored, as it's reconstructed in the engine instead. This allows
bent normal maps with RGTC compression to work.
out vec3 ALBEDO | Albedo (default white). Base color.
out float ALPHA | Alpha (range [0.0, 1.0]). If read from or written to, the material will go to the
transparent pipeline.
out float ALPHA_SCISSOR_THRESHOLD | If written to on any branch, values below a certain amount of alpha are discarded.
out float ALPHA_HASH_SCALE | Alpha hash scale when using the alpha hash transparency mode. Defaults to 1.0.
Higher values result in more visible pixels in the dithering pattern.
out float ALPHA_ANTIALIASING_EDGE | The threshold below which alpha to coverage antialiasing should be used. Defaults to 0.0.
Requires the alpha_to_coverage render mode. Should be set to a value lower than
ALPHA_SCISSOR_THRESHOLD to be effective.
out vec2 ALPHA_TEXTURE_COORDINATE | The texture coordinate to use for alpha-to-coverge antialiasing. Requires the
alpha_to_coverage render mode. Typically set to UV * vec2(albedo_texture_size) where
albedo_texture_size is the size of the albedo texture in pixels.
out float PREMUL_ALPHA_FACTOR | Premultiplied alpha factor. Only effective if render_mode blend_premul_alpha; is used.
This should be written to when using a shaded material with premultiplied alpha blending for
interaction with lighting. This is not required for unshaded materials.
out float METALLIC | Metallic (range [0.0, 1.0]).
out float SPECULAR | Specular (not physically accurate to change). Defaults to 0.5. 0.0 disables reflections.
out float ROUGHNESS | Roughness (range [0.0, 1.0]).
out float RIM | Rim (range [0.0, 1.0]). If used, Godot calculates rim lighting.
Rim size depends on ROUGHNESS.
out float RIM_TINT | Rim Tint, range from 0.0 (white) to 1.0 (albedo). If used, Godot calculates rim lighting.
out float CLEARCOAT | Small specular blob added on top of the existing one. If used, Godot calculates clearcoat.
out float CLEARCOAT_GLOSS | Gloss of clearcoat. If used, Godot calculates clearcoat.
out float ANISOTROPY | For distorting the specular blob according to tangent space.
out vec2 ANISOTROPY_FLOW | Distortion direction, use with flowmaps.
out float SSS_STRENGTH | Strength of subsurface scattering. If used, subsurface scattering will be applied to the object.
out vec4 SSS_TRANSMITTANCE_COLOR | Color of subsurface scattering transmittance. If used, subsurface scattering transmittance
will be applied to the object.
out float SSS_TRANSMITTANCE_DEPTH | Depth of subsurface scattering transmittance. Higher values allow the effect to reach deeper
into the object.
out float SSS_TRANSMITTANCE_BOOST | Boosts the subsurface scattering transmittance if set above 0.0. This makes the effect
show up even on directly lit surfaces
inout vec3 BACKLIGHT | Color of backlighting (works like direct light, but it's received even if the normal
is slightly facing away from the light). If used, backlighting will be applied to the object.
Can be used as a cheaper approximation of subsurface scattering.
out float AO | Strength of ambient occlusion. For use with pre-baked AO.
out float AO_LIGHT_AFFECT | How much ambient occlusion affects direct light (range [0.0, 1.0], default 0.0).
out vec3 EMISSION | Emission color (can go over (1.0, 1.0, 1.0) for HDR).
out vec4 FOG | If written to on any branch, blends final pixel color with FOG.rgb based on FOG.a.
out vec4 RADIANCE | If written to on any branch, blends environment map radiance with RADIANCE.rgb based on
RADIANCE.a.
out vec4 IRRADIANCE | If written to on any branch, blends environment map irradiance with IRRADIANCE.rgb based on
IRRADIANCE.a.

Note

Shaders going through the transparent pipeline when ALPHA is written to
may exhibit transparency sorting issues. Read the
transparency sorting section in the 3D rendering limitations page
for more information and ways to avoid issues.

## Light built-ins

Writing light processor functions is completely optional. You can skip the light() function by using
the unshaded render mode. If no light function is written, Godot will use the material properties
written to in the fragment() function to calculate the lighting for you (subject to the render mode).

The light() function is called for every light in every pixel. It is called within a loop for each light type.

Below is an example of a custom light() function using a Lambertian lighting model:

```glsl
void light() {
    if (LIGHT_IS_AREA) {
        // Area light GGX shading.
        DIFFUSE_LIGHT += LIGHT_AREA_DIFFUSE_MULTIPLIER * ATTENUATION * LIGHT_COLOR;
        SPECULAR_LIGHT += LIGHT_AREA_SPECULAR_MULTIPLIER * ATTENUATION * LIGHT_COLOR * SPECULAR_AMOUNT;
    } else {
        // Used for all other light types (directional, omni, spot).
        DIFFUSE_LIGHT += clamp(dot(NORMAL, LIGHT), 0.0, 1.0) * ATTENUATION * LIGHT_COLOR / PI;
    }
}
```

If you want the lights to add together, add the light contribution to DIFFUSE_LIGHT using +=, rather than overwriting it.

Warning

The light() function won't be run if the vertex_lighting render mode is enabled, or if
Rendering > Quality > Shading > Force Vertex Shading
is enabled in the Project Settings. (It's enabled by default on mobile platforms.)

Built-in | Description
in vec2 VIEWPORT_SIZE | Size of viewport (in pixels).
in vec4 FRAGCOORD | Coordinate of pixel center in screen space. xy specifies position
in window. Upper-left of the viewport is the origin, (0.0, 0.0).
Bottom-right of the viewport is (1.0, 1.0).
z specifies fragment depth. It is also used as the output value
for the fragment depth unless DEPTH is written to.
in mat4 MODEL_MATRIX | Model/local space to world space transform.
in mat4 INV_VIEW_MATRIX | View space to world space transform.
in mat4 VIEW_MATRIX | World space to view space transform.
in mat4 PROJECTION_MATRIX | View space to clip space transform.
in mat4 INV_PROJECTION_MATRIX | Clip space to view space transform.
in vec3 NORMAL | Normal vector, in view space.
in vec2 SCREEN_UV | Screen UV coordinate for the current pixel.
in vec2 UV | UV that comes from the vertex() function.
in vec2 UV2 | UV2 that comes from the vertex() function.
in vec3 VIEW | View vector, in view space.
in vec3 LIGHT | Light vector, in view space.
in vec3 LIGHT_COLOR | Light color multiplied by
light energy multiplied by
PI. The PI multiplication is present because
physically-based lighting models include a division by PI.
in float SPECULAR_AMOUNT | For OmniLight3D and SpotLight3D,
2.0 multiplied by
light_specular.
For DirectionalLight3D, 1.0.
in bool LIGHT_IS_DIRECTIONAL | true if this pass is a DirectionalLight3D.
in float ATTENUATION | Attenuation based on distance or shadow.
in vec3 ALBEDO | Base albedo.
in vec3 BACKLIGHT |
in float METALLIC | Metallic.
in float ROUGHNESS | Roughness.
out vec3 DIFFUSE_LIGHT | Diffuse light result.
out vec3 SPECULAR_LIGHT | Specular light result.
out float ALPHA | Alpha (range [0.0, 1.0]). If written to on any branch, the
material will go through the transparent pipeline.

Note

Shaders going through the transparent pipeline when ALPHA is written to
may exhibit transparency sorting issues. Read the
transparency sorting section in the 3D rendering limitations page
for more information and ways to avoid issues.

Transparent materials also cannot cast shadows or appear in
hint_screen_texture and hint_depth_texture uniforms. This in turn prevents those
materials from appearing in screen-space reflections or refraction.
SDFGI sharp reflections are not visible on transparent
materials (only rough reflections are visible on transparent materials).
# CanvasItem shaders

CanvasItem shaders are used to draw all 2D elements in Godot. These include
all nodes that inherit from CanvasItems, and all GUI elements.

CanvasItem shaders contain fewer built-in variables and functionality than
Spatial shaders, but they maintain the same basic structure
with vertex, fragment, and light processor functions.

## Render modes

Render mode | Description
blend_mix | Mix blend mode (alpha is transparency), default.
blend_add | Additive blend mode.
blend_sub | Subtractive blend mode.
blend_mul | Multiplicative blend mode.
blend_premul_alpha | Pre-multiplied alpha blend mode.
blend_disabled | Disable blending, values (including alpha) are written as-is.
unshaded | Result is just albedo. No lighting/shading happens in material.
light_only | Only draw in the light pass.
skip_vertex_transform | VERTEX needs to be transformed manually in the vertex()
function.
world_vertex_coords | VERTEX is modified in world coordinates instead of local.

## Built-ins

Values marked as in are read-only. Values marked as out can optionally be written to and will
not necessarily contain sensible values. Values marked as inout provide a sensible default
value, and can optionally be written to. Samplers cannot be written to so they are not marked.

Not all built-ins are available in all processing functions. To access a vertex
built-in from the fragment() function, you can use a varying.
The same applies for accessing fragment built-ins from the light() function.

## Global built-ins

Global built-ins are available everywhere, including custom functions.

Built-in | Description
in float TIME | Global time since the engine has started, in seconds. It repeats after every 3,600
seconds (which can be changed with the
rollover
setting). It's affected by
time_scale but not by pausing. If you need a
TIME variable that is not affected by time scale, add your own
global shader uniform and update it each
frame.
in float PI | A PI constant (3.141592).
The ratio of a circle's circumference to its diameter and the number of radians in a half turn.
in float TAU | A TAU constant (6.283185).
Equivalent to PI * 2 and the number of radians in a full turn.
in float E | An E constant (2.718281).
Euler's number, the base of the natural logarithm.

## Vertex built-ins

Vertex data (VERTEX) is presented in local space (pixel coordinates, relative to the Node2D's origin).
If not written to, these values will not be modified and be passed through as they came.

The user can disable the built-in model to world transform (world to screen and projection will still
happen later) and do it manually with the following code:

```glsl
shader_type canvas_item;
render_mode skip_vertex_transform;
void vertex() {
    VERTEX = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}
```

Other built-ins, such as UV and COLOR, are also passed through to the fragment() function if not modified.

For instancing, the INSTANCE_CUSTOM variable contains the instance custom data. When using particles, this information
is usually:

- x: Rotation angle in radians.
- y: Phase during lifetime (0.0 to 1.0).
- z: Animation frame.

Built-in | Description
in mat4 MODEL_MATRIX | Local space to world space transform. World space
is the coordinates you normally use in the editor.
in mat4 CANVAS_MATRIX | World space to canvas space transform. In canvas
space the origin is the upper-left corner of the
screen and coordinates range from (0.0, 0.0)
to viewport size.
in mat4 SCREEN_MATRIX | Canvas space to clip space transform. In clip space
coordinates range from (-1.0, -1.0) to
(1.0, 1.0).
in int  INSTANCE_ID | Instance ID for instancing.
in vec4 INSTANCE_CUSTOM | Instance custom data.
in bool AT_LIGHT_PASS | Always false.
in vec2 TEXTURE_PIXEL_SIZE | Normalized pixel size of the default 2D texture.
For a Sprite2D with a texture of size 64×32 pixels,
TEXTURE_PIXEL_SIZE = vec2(1.0 / 64.0, 1.0 / 32.0).
inout vec2 VERTEX | Vertex position, in local space.
in int VERTEX_ID | The index of the current vertex in the vertex
buffer.
inout vec2 UV | Normalized texture coordinates. Range from 0.0
to 1.0.
inout vec4 COLOR | Color from vertex primitive multiplied by the CanvasItem's
modulate
multiplied by CanvasItem's
self_modulate.
inout float POINT_SIZE | Point size for point drawing.
in vec4 CUSTOM0 | Custom value from vertex primitive.
in vec4 CUSTOM1 | Custom value from vertex primitive.

## Fragment built-ins

### COLOR and TEXTURE

The built-in variable COLOR is used for a few things:

> In the vertex() function, COLOR contains the color from the vertex
> primitive multiplied by the CanvasItem's
> modulate multiplied by the
> CanvasItem's self_modulate.
> In the fragment() function, the input value COLOR is that same value
> multiplied by the color from the default TEXTURE (if present).
> In the fragment() function, COLOR is also the final output.

Certain nodes (for example, Sprite2D) display a texture
by default, for example texture. When
using a custom fragment() function, you have a few options on how to sample
this texture.

To read only the contents of the default texture, ignoring the vertex COLOR:

```glsl
void fragment() {
  COLOR = texture(TEXTURE, UV);
}
```

To read the contents of the default texture multiplied by vertex COLOR:

```glsl
void fragment() {
  // Equivalent to an empty fragment() function, since COLOR is also the output variable.
  COLOR = COLOR;
}
```

To read only the vertex COLOR in fragment(), ignoring the main texture,
you must pass COLOR as a varying, then read it in fragment():

```glsl
varying vec4 vertex_color;
void vertex() {
  vertex_color = COLOR;
}
void fragment() {
  COLOR = vertex_color;
}
```

### NORMAL

Similarly, if a normal map is used in the CanvasTexture, Godot uses
it by default and assigns its value to the built-in NORMAL variable. If you are using a normal
map meant for use in 3D, it will appear inverted. In order to use it in your shader, you must assign
it to the NORMAL_MAP property. Godot will handle converting it for use in 2D and overwriting NORMAL.

```glsl
NORMAL_MAP = texture(NORMAL_TEXTURE, UV).rgb;
```

Built-in | Description
in vec4 FRAGCOORD | Coordinate of pixel center. In screen space. xy specifies
position in viewport. Upper-left of the viewport is the
origin, (0.0, 0.0). Bottom-right of the viewport is
(1.0, 1.0).
in vec2 SCREEN_PIXEL_SIZE | Size of individual pixels. Equal to the inverse of resolution.
in vec4 REGION_RECT | Visible area of the sprite region in format
(x, y, width, height). Varies according to
Sprite2D's region_enabled property. Values are
normalized; for example, a 600×400 region on a 1000×800
texture with a 100×100 offset would be
vec4(0.1, 0.125, 0.6, 0.5). Values may exceed the 0.0 to
1.0 range if the X/Y offset is negative, or if the size
exceeds the texture's size.
in vec2 POINT_COORD | Coordinate for drawing points in the 0.0 to 1.0 range.
sampler2D TEXTURE | Default 2D texture.
in vec2 TEXTURE_PIXEL_SIZE | Normalized pixel size of the default 2D texture.
For a Sprite2D with a texture of size 64×32 pixels,
TEXTURE_PIXEL_SIZE = vec2(1.0 / 64.0, 1.0 / 32.0).
in bool AT_LIGHT_PASS | Always false.
sampler2D SPECULAR_SHININESS_TEXTURE | Specular shininess texture of this object.
in vec4 SPECULAR_SHININESS | Specular shininess color, as sampled from the texture.
in vec2 UV | UV from the vertex() function.
For a Sprite2D with region enabled, this will sample the
entire texture. Use REGION_RECT instead to sample only
the region defined in the Sprite2D's properties.
in vec2 SCREEN_UV | Screen UV coordinate for the current pixel.
sampler2D SCREEN_TEXTURE | Removed in Godot 4. Use a sampler2D with
hint_screen_texture instead.
inout vec3 NORMAL | Normal read from NORMAL_TEXTURE. Writable.
sampler2D NORMAL_TEXTURE | Default 2D normal texture.
out vec3 NORMAL_MAP | Configures normal maps meant for 3D for use in 2D. If used,
overrides NORMAL.
out float NORMAL_MAP_DEPTH | Normal map depth for scaling.
inout vec2 VERTEX | Pixel position in screen space.
inout vec2 SHADOW_VERTEX | Same as VERTEX but can be written to alter shadows.
inout vec3 LIGHT_VERTEX | Same as VERTEX but can be written to alter lighting.
Z component represents height.
inout vec4 COLOR | COLOR from the vertex() function multiplied by the
TEXTURE color. Also output color value.

## Light built-ins

Light processor functions work differently in Godot 4.x than they did in Godot
3.x. In Godot 4.x all lighting is done during the regular draw pass. In other
words, Godot no longer draws the object again for each light.

Use the unshaded render mode if you do not want the light() function to
run. Use the light_only render mode if you only want to see the impact of
lighting on an object; this can be useful when you only want the object visible
where it is covered by light.

If you define a light() function it will replace the built-in light function,
even if your light function is empty.

Below is an example of a light shader that takes a CanvasItem's normal map into account:

```glsl
void light() {
  float cNdotL = max(0.0, dot(NORMAL, LIGHT_DIRECTION));
  LIGHT = vec4(LIGHT_COLOR.rgb * COLOR.rgb * LIGHT_ENERGY * cNdotL, LIGHT_COLOR.a);
}
```

Built-in | Description
in vec4 FRAGCOORD | Coordinate of pixel center. In screen space. xy specifies
position in viewport. Upper-left of the viewport is the origin,
(0.0, 0.0). Bottom-right of the viewport is (1.0, 1.0).
in vec3 NORMAL | Input normal.
in vec4 COLOR | Input color. This is the output of the fragment() function.
in vec2 UV | UV from the vertex() function, equivalent to the UV in the
fragment() function.
sampler2D TEXTURE | Current texture in use for the CanvasItem.
in vec2 TEXTURE_PIXEL_SIZE | Normalized pixel size of TEXTURE.
For a Sprite2D with a TEXTURE of size 64×32 pixels,
TEXTURE_PIXEL_SIZE = vec2(1.0 / 64.0, 1.0 / 32.0).
in vec2 SCREEN_UV | Screen UV coordinate for the current pixel.
in vec2 POINT_COORD | UV for Point Sprite.
in vec4 LIGHT_COLOR | Color of the Light2D.
If the light is a PointLight2D, multiplied by the light's
texture.
in float LIGHT_ENERGY | Energy multiplier of the
Light2D.
in vec3 LIGHT_POSITION | Position of the Light2D in screen space. If using a
DirectionalLight2D this is always (0.0, 0.0, 0.0).
in vec3 LIGHT_DIRECTION | Direction of the Light2D in screen space.
in bool LIGHT_IS_DIRECTIONAL | true if this pass is a DirectionalLight2D.
in vec3 LIGHT_VERTEX | Pixel position, in screen space as modified in the fragment() function.
inout vec4 LIGHT | Output color for this Light2D.
in vec4 SPECULAR_SHININESS | Specular shininess, as set in the object's texture.
out vec4 SHADOW_MODULATE | Multiply shadows cast at this point by this color.

## SDF functions

There are a few additional functions implemented to sample an automatically
generated Signed Distance Field texture. These functions are available in the fragment()
and light() functions of CanvasItem shaders. Custom functions may also use them as long
as they are called from supported functions.

The signed distance field is generated from LightOccluder2D nodes
present in the scene with the SDF Collision property enabled (which is the
default). See the 2D lights and shadows
documentation for more information.

Function | Description
float texture_sdf (vec2 sdf_pos) | Performs an SDF texture lookup.
vec2 texture_sdf_normal (vec2 sdf_pos) | Calculates a normal from the SDF texture.
vec2 sdf_to_screen_uv (vec2 sdf_pos) | Converts an SDF to screen UV.
vec2 screen_uv_to_sdf (vec2 uv) | Converts screen UV to an SDF.
# Particle shaders

Particle shaders are a special type of shader that runs before the object is
drawn. They are used for calculating material properties such as color,
position, and rotation. They can be drawn with any regular material for CanvasItem
or Spatial, depending on whether they are 2D or 3D.

Particle shaders are unique because they are not used to draw the object itself;
they are used to calculate particle properties, which are then used by a
CanvasItem or Spatial
shader. They contain two processor functions: start() and process().

Unlike other shader types, particle shaders keep the data that was output the
previous frame. Therefore, particle shaders can be used for complex effects that
take place over multiple frames.

Note

Particle shaders are only available with GPU-based particle nodes
(GPUParticles2D and GPUParticles3D).

CPU-based particle nodes (CPUParticles2D and
CPUParticles3D) are rendered on the GPU (which means they can
use custom CanvasItem or Spatial shaders), but their motion is simulated
on the CPU.

## Render modes

Render mode | Description
keep_data | Do not clear previous data on restart.
disable_force | Disable attractor force.
disable_velocity | Ignore VELOCITY value.
collision_use_scale | Scale the particle's size for collisions.

## Built-ins

Values marked as in are read-only. Values marked as out can optionally be written to and will
not necessarily contain sensible values. Values marked as inout provide a sensible default
value, and can optionally be written to. Samplers cannot be written to so they are not marked.

## Global built-ins

Global built-ins are available everywhere, including custom functions.

Built-in | Description
in float TIME | Global time since the engine has started, in seconds. It repeats after every 3,600
seconds (which can be changed with the
rollover
setting). It's affected by
time_scale but not by pausing. If you need a
TIME variable that is not affected by time scale, add your own
global shader uniform and update it each
frame.
in float PI | A PI constant (3.141592).
The ratio of a circle's circumference to its diameter and the number of radians in a half turn.
in float TAU | A TAU constant (6.283185).
Equivalent to PI * 2 and the number of radians in a full turn.
in float E | An E constant (2.718281). Euler's number, the base of the natural logarithm.

## Start and Process built-ins

These properties can be accessed from both the start() and process() functions.

Function | Description
in float LIFETIME | Particle lifetime.
in float DELTA | Delta process time.
in uint NUMBER | Unique number since emission start.
in uint INDEX | Particle index (from total particles).
in mat4 EMISSION_TRANSFORM | Emitter transform (used for non-local systems).
in uint RANDOM_SEED | Random seed used as base for random.
inout bool ACTIVE | true when the particle is active, can be set to false.
inout vec4 COLOR | Particle color, can be written to and accessed in the mesh's vertex function.
inout vec3 VELOCITY | Particle velocity, can be modified.
inout mat4 TRANSFORM | Particle transform.
inout vec4 CUSTOM | Custom particle data. Accessible from the mesh's shader as INSTANCE_CUSTOM.
inout float MASS | Particle mass, intended to be used with attractors. 1.0 by default.
in vec4 USERDATAX | Vector that enables the integration of supplementary user-defined data into the particle process shader.
USERDATAX are six built-ins identified by number, X can be numbers between 1 and 6, for example USERDATA3.
in uint FLAG_EMIT_POSITION | A flag for the last argument of the emit_subparticle() function to assign a position to a new particle's transform.
in uint FLAG_EMIT_ROT_SCALE | A flag for the last argument of the emit_subparticle() function to assign a rotation and scale to a new particle's transform.
in uint FLAG_EMIT_VELOCITY | A flag for the last argument of the emit_subparticle() function to assign a velocity to a new particle.
in uint FLAG_EMIT_COLOR | A flag for the last argument of the emit_subparticle() function to assign a color to a new particle.
in uint FLAG_EMIT_CUSTOM | A flag for the last argument of the emit_subparticle() function to assign a custom data vector to a new particle.
in vec3 EMITTER_VELOCITY | Velocity of the Particles2D (3D) node.
in float INTERPOLATE_TO_END | Value of the interp_to_end
(3D) property of the Particles node.
in uint AMOUNT_RATIO | Value of the amount_ratio
(3D) property of the Particles node.

Note

In order to use the COLOR variable in a StandardMaterial3D, set vertex_color_use_as_albedo
to true. In a ShaderMaterial, access it with the COLOR variable.

## Start built-ins

Built-in | Description
in bool RESTART_POSITION | true if particle is restarted, or emitted without a custom position (i.e. this particle was created by emit_subparticle() without the FLAG_EMIT_POSITION flag).
in bool RESTART_ROT_SCALE | true if particle is restarted, or emitted without a custom rotation or scale (i.e. this particle was created by emit_subparticle() without the FLAG_EMIT_ROT_SCALE flag).
in bool RESTART_VELOCITY | true if particle is restarted, or emitted without a custom velocity (i.e. this particle was created by emit_subparticle() without the FLAG_EMIT_VELOCITY flag).
in bool RESTART_COLOR | true if particle is restarted, or emitted without a custom color (i.e. this particle was created by emit_subparticle() without the FLAG_EMIT_COLOR flag).
in bool RESTART_CUSTOM | true if particle is restarted, or emitted without a custom property (i.e. this particle was created by emit_subparticle() without the FLAG_EMIT_CUSTOM flag).

## Process built-ins

Built-in | Description
in bool RESTART | true if the current process frame is the first for the particle.
in bool COLLIDED | true when the particle has collided with a particle collider.
in vec3 COLLISION_NORMAL | A normal of the last collision. If there is no collision detected it is equal to (0.0, 0.0, 0.0).
in float COLLISION_DEPTH | A length of the normal of the last collision. If there is no collision detected it is equal to 0.0.
in vec3 ATTRACTOR_FORCE | A combined force of the attractors at the moment on that particle.

## Process functions

emit_subparticle() is currently the only custom function supported by
particle shaders. It allows users to add a new particle with specified
parameters from a sub-emitter. The newly created particle will only use the
properties that match the flags parameter. For example, the
following code will emit a particle with a specified position, velocity, and
color, but unspecified rotation, scale, and custom value:

```glsl
mat4 custom_transform = mat4(1.0);
custom_transform[3].xyz = vec3(10.5, 0.0, 4.0);
emit_subparticle(custom_transform, vec3(1.0, 0.5, 1.0), vec4(1.0, 0.0, 0.0, 1.0), vec4(1.0), FLAG_EMIT_POSITION | FLAG_EMIT_VELOCITY | FLAG_EMIT_COLOR);
```

Function | Description
bool emit_subparticle (mat4 xform, vec3 velocity, vec4 color, vec4 custom, uint flags) | Emits a particle from a sub-emitter.
# Sky shaders

Sky shaders are a special type of shader used for drawing sky backgrounds
and for updating radiance cubemaps which are used for image-based lighting
(IBL). Sky shaders only have one processing function, the sky()
function.

There are three places the sky shader is used.

- First the sky shader is used to draw the sky when you have selected to use
a Sky as the background in your scene.
- Second, the sky shader is used to update the radiance cubemap
when using the Sky for ambient color or reflections.
- Third, the sky shader is used to draw the lower res subpasses which can be
used in the high-res background or cubemap pass.

In total, this means the sky shader can run up
to six times per frame, however, in practice it will be much less than that
because the radiance cubemap does not need to be updated every frame, and
not all subpasses will be used. You can change the behavior of the shader
based on where it is called by checking the AT_*_PASS booleans. For
example:

```glsl
shader_type sky;
void sky() {
    if (AT_CUBEMAP_PASS) {
        // Sets the radiance cubemap to a nice shade of blue instead of doing
        // expensive sky calculations
        COLOR = vec3(0.2, 0.6, 1.0);
    } else {
        // Do expensive sky calculations for background sky only
        COLOR = get_sky_color(EYEDIR);
    }
}
```

When using the sky shader to draw a background, the shader will be called for
all non-occluded fragments on the screen. However, for the background's
subpasses, the shader will be called for every pixel of the subpass.

When using the sky shader to update the radiance cubemap, the sky shader
will be called for every pixel in the cubemap. On the other hand, the shader
will only be called when the radiance cubemap needs to be updated. The radiance
cubemap needs to be updated when any of the shader parameters are updated.
For example, if TIME is used in the shader, then the radiance cubemap
will update every frame. The following list of changes force an update of
the radiance cubemap:

- TIME is used.
- POSITION is used and the camera position changes.
- If any LIGHTX_* properties are used and any
DirectionalLight3D changes.
- If any uniform is changed in the shader.
- If the screen is resized and either of the subpasses are used.

Try to avoid updating the radiance cubemap needlessly. If you do need to
update the radiance cubemap each frame, make sure your
Sky process mode is set to
PROCESS_MODE_REALTIME.

Note that the process mode only
affects the rendering of the radiance cubemap. The visible sky is always
rendered by calling the fragment shader for every pixel. With complex fragment
shaders, this can result in a high rendering overhead. If the sky is static
(the conditions listed above are met) or changes slowly, running the full
fragment shader every frame is not needed. This can be avoided by rendering the
full sky into the radiance cubemap, and reading from this cubemap when
rendering the visible sky. With a completely static sky, this means that it
needs to be rendered only once.

The following code renders the full sky into the radiance cubemap and reads
from that cubemap for displaying the visible sky:

```glsl
shader_type sky;
void sky() {
    if (AT_CUBEMAP_PASS) {
        vec3 dir = EYEDIR;
        vec4 col = vec4(0.0);
        // Complex color calculation
        COLOR = col.xyz;
        ALPHA = 1.0;
    } else {
        COLOR = texture(RADIANCE, EYEDIR).rgb;
    }
}
```

This way, the complex calculations happen only in the cubemap pass, which can
be optimized by setting the sky's process mode
and the radiance size to get the
desired balance between performance and visual fidelity.

## Render modes

Subpasses allow you to do more expensive calculations at a lower resolution
to speed up your shaders. For example the following code renders clouds at
a lower resolution than the rest of the sky:

```glsl
shader_type sky;
render_mode use_half_res_pass;
void sky() {
    if (AT_HALF_RES_PASS) {
        // Run cloud calculation for 1/4 of the pixels
        vec4 color = generate_clouds(EYEDIR);
        COLOR = color.rgb;
        ALPHA = color.a;
    } else {
        // At full resolution pass, blend sky and clouds together
        vec3 color = generate_sky(EYEDIR);
        COLOR = color + HALF_RES_COLOR.rgb * HALF_RES_COLOR.a;
    }
}
```

Render mode | Description
use_half_res_pass | Allows the shader to write to and access the half resolution pass.
use_quarter_res_pass | Allows the shader to write to and access the quarter resolution pass.
disable_fog | If used, fog will not affect the sky.

## Built-ins

Values marked as in are read-only. Values marked as out can optionally
be written to and will not necessarily contain sensible values. Samplers cannot
be written to so they are not marked.

## Global built-ins

Global built-ins are available everywhere, including in custom functions.

There are 4 LIGHTX lights, accessed as LIGHT0, LIGHT1, LIGHT2, and LIGHT3.

Built-in | Description
in float TIME | Global time since the engine has started, in seconds. It repeats after every 3,600
seconds (which can be changed with the
rollover
setting). It's affected by time_scale but not by pausing. If you need a
TIME variable that is not affected by time scale, add your own
global shader uniform and update it each
frame.
in vec3 POSITION | Camera position, in world space.
samplerCube RADIANCE | Radiance cubemap. Can only be read from during the background pass. Check !AT_CUBEMAP_PASS before using.
in bool AT_HALF_RES_PASS | true when rendering to the half resolution pass.
in bool AT_QUARTER_RES_PASS | true when rendering to the quarter resolution pass.
in bool AT_CUBEMAP_PASS | true when rendering to the radiance cubemap.
in bool LIGHTX_ENABLED | true if LIGHTX is visible and in the scene. If false, other light properties may be garbage.
in float LIGHTX_ENERGY | Energy multiplier for LIGHTX.
in vec3 LIGHTX_DIRECTION | Direction that LIGHTX is facing.
in vec3 LIGHTX_COLOR | Color of LIGHTX.
in float LIGHTX_SIZE | Angular diameter of LIGHTX in the sky. Expressed in radians. For reference, the sun from earth is about .0087 radians
(0.5 degrees).
in float PI | A PI constant (3.141592).
The ratio of a circle's circumference to its diameter and the number of radians in a half turn.
in float TAU | A TAU constant (6.283185).
Equivalent to PI * 2 and the number of radians in a full turn.
in float E | An E constant (2.718281).
Euler's number, the base of the natural logarithm.

## Sky built-ins

Built-in | Description
in vec3 EYEDIR | Normalized direction of the current pixel. Use this as your basic direction for procedural effects.
in vec2 SCREEN_UV | Screen UV coordinate for the current pixel. Used to map a texture to the full screen.
in vec2 SKY_COORDS | Sphere UV. Used to map a panorama texture to the sky.
in vec4 HALF_RES_COLOR | Color value of the corresponding pixel from the half resolution pass. Uses linear filter.
in vec4 QUARTER_RES_COLOR | Color value of the corresponding pixel from the quarter resolution pass. Uses linear filter.
out vec3 COLOR | Output color.
out float ALPHA | Output alpha value, can only be used in subpasses.
out vec4 FOG |
# Fog shaders

Fog shaders are used to define how fog is added to (or subtracted from) a scene in
a given area. Fog shaders are always used together with
FogVolumes and volumetric fog. Fog shaders only have
one processing function, the fog() function.

The resolution of the fog shaders depends on the resolution of the
volumetric fog froxel grid. Accordingly, the level of detail that a fog shader
can add depends on how close the FogVolume is to the
camera.

Fog shaders are a special form of compute shader that is called once for
every froxel that is touched by an axis-aligned bounding box of the associated
FogVolume. This means that froxels that just barely
touch a given FogVolume will still be used.

## Built-ins

Values marked as in are read-only. Values marked as out can optionally
be written to and will not necessarily contain sensible values. Samplers cannot
be written to so they are not marked.

## Global built-ins

Global built-ins are available everywhere, including in custom functions.

Built-in | Description
in float TIME | Global time since the engine has started, in seconds. It repeats after every 3,600
seconds (which can be changed with the
rollover
setting). It's affected by
time_scale but not by pausing. If you need a
TIME variable that is not affected by time scale, add your own
global shader uniform and update it each
frame.
in float PI | A PI constant (3.141592).
The ratio of a circle's circumference to its diameter and the number of radians in a half turn.
in float TAU | A TAU constant (6.283185).
Equivalent to PI * 2 and the number of radians in a full turn.
in float E | An E constant (2.718281).
Euler's number, the base of the natural logarithm.

## Fog built-ins

All of the output values of fog volumes overlap one another. This allows
FogVolumes to be rendered efficiently as they can all
be drawn at once.

Built-in | Description
in vec3 WORLD_POSITION | Position of current froxel cell in world space.
in vec3 OBJECT_POSITION | Position of the center of the current FogVolume in world space.
in vec3 UVW | 3-dimensional UV, used to map a 3D texture to the current FogVolume.
in vec3 SIZE | Size of the current FogVolume when its
shape has a size.
in vec3 SDF | Signed distance field to the surface of the FogVolume. Negative if
inside volume, positive otherwise.
out vec3 ALBEDO | Output base color value, interacts with light to produce final color. Only written to fog
volume if used.
out float DENSITY | Output density value. Can be negative to allow subtracting one volume from another. Density
must be used for fog shader to write anything at all.
out vec3 EMISSION | Output emission color value, added to color during light pass to produce final color. Only
written to fog volume if used.
# Texture blit shaders

Texture blit shaders are used to define the behavior of blit calls on a
DrawableTexture2D.

Texture blit shaders only have one processing function, the blit() function,
which runs for every pixel of the source texture inside the rect given to
blit_rect().

See also

See Using DrawableTextures for more information on how to use texture
blit shaders as part of a DrawableTexture.

## Render modes

Render mode | Description
blend_mix | Mix blend mode (alpha is transparency), default.
blend_add | Additive blend mode.
blend_sub | Subtractive blend mode.
blend_mul | Multiplicative blend mode.
blend_disabled | Disable blending, values (including alpha) are written as-is.

Note

There is no premultiplied alpha blend mode for Texture blit shaders.

## Built-ins

Values marked as in are read-only. Values marked as out can optionally be written to and will
not necessarily contain sensible values. Values marked as inout provide a sensible default
value, and can optionally be written to. Samplers cannot be written to so they are not marked.

## Global built-ins

Global built-ins are available everywhere, including custom functions.

Built-in | Description
in float TIME | Global time since the engine has started, in seconds. It repeats after every 3,600
seconds (which can be changed with the
rollover
setting). It's affected by
time_scale but not by pausing. If you need a
TIME variable that is not affected by time scale, add your own
global shader uniform and update it each
frame.
in float PI | A PI constant (3.141592).
The ratio of a circle's circumference to its diameter and the number of radians in a
half turn.
in float TAU | A TAU constant (6.283185).
An equivalent of PI * 2 and amount of radians in full turn.
in float E | An E constant (2.718281).
Euler's number and a base of the natural logarithm.

## Blit built-ins

### Source textures

Texture blit shaders have up to 4 source textures bound as inputs. These can be
accessed with a sampler2D using hint_blit_source0,
hint_blit_source1, hint_blit_source2, and hint_blit_source3.

Built-in | Description
in vec4 FRAGCOORD | Coordinate of pixel center. In screen space. xy specifies
position in viewport. Upper-left of the viewport is the
origin, (0.0, 0.0).
in vec2 UV | UV from the vertex() function.
This is set to sample all of a source texture.
in vec4 MODULATE | MODULATE color passed in by RenderingServer API.
out vec4 COLOR0 | Output color to blended with the DrawableTexture target.
Initialized to (0.0, 0.0, 0.0, 0.0).
out vec4 COLOR1 | Output color to blended with an extra DrawableTexture target.
Initialized to (0.0, 0.0, 0.0, 0.0).
out vec4 COLOR2 | Output color to blended with an extra DrawableTexture target.
Initialized to (0.0, 0.0, 0.0, 0.0).
out vec4 COLOR3 | Output color to blended with an extra DrawableTexture target.
Initialized to (0.0, 0.0, 0.0, 0.0).
# Your first shader

This tutorial series will walk you through writing your first shader. It is intended
for people who have very little prior experience with shaders and want to get started
with the basics. This tutorial will not cover advanced topics and it is not
comprehensive. For a comprehensive and detailed overview of shaders in Godot see the
Shading Reference Page.

The "your first shader" tutorials walk you through the process of writing a shader
step-by-step.

For a more general introduction into shaders and the OpenGL Shading Language, use
The Book of Shaders [https://thebookofshaders.com].

- Your first 2D shader
- Your first 3D shader
- Your second 3D shader
# Your first 2D shader

## Introduction

Shaders are special programs that execute on the GPU and are used for rendering
graphics. All modern rendering is done with shaders. For a more detailed
description of what shaders are please see What are shaders.

This tutorial will focus on the practical aspects of writing shader programs by
walking you through the process of writing a shader with both vertex and
fragment functions. This tutorial targets absolute beginners to shaders.

Note

If you have experience writing shaders and are just looking for an
overview of how shaders work in Godot, see the Shading Reference.

## Setup

CanvasItem shaders are used to draw all 2D
objects in Godot, while Spatial shaders are used
to draw all 3D objects.

In order to use a shader it must be attached inside a Material which must be attached to an object. Materials are a type of
Resource. To draw multiple objects with the same
material, the material must be attached to each object.

All objects derived from a CanvasItem have a material
property. This includes all GUI elements, Sprite2Ds, TileMapLayers, MeshInstance2Ds etc. They also have an option to inherit their parent's
material. This can be useful if you have a large number of nodes that you want
to use the same material.

To begin, create a Sprite2D node. You can use any CanvasItem,
so long as it is drawing to the canvas, so for this tutorial we will use a Sprite2D,
as it is the easiest CanvasItem to start drawing with.

In the Inspector, click beside "Texture" where it says "[empty]" and select
"Load", then select "icon.svg". For new projects, this is the Godot icon. You
should now see the icon in the viewport.

Next, look down in the Inspector, under the CanvasItem section, click beside
"Material" and select "New ShaderMaterial". This creates a new Material
resource. Click on the sphere that appears. Godot currently doesn't know whether
you are writing a CanvasItem Shader or a Spatial Shader and it previews the
output of spatial shaders. So what you are seeing is the output of the default
Spatial Shader.

Note

Materials that inherit from the Material resource, such as StandardMaterial3D
and ParticleProcessMaterial, can be converted to a ShaderMaterial
and their existing properties will be converted to an accompanying text shader.
To do so, right-click on the material in the FileSystem dock and choose
Convert to ShaderMaterial. You can also do so by right-clicking on any
property holding a reference to the material in the inspector.

Click beside "Shader" and select "New Shader". Finally, click on the shader
you just created and the shader editor will open. You are now ready to begin writing
your first shader.

## Your first CanvasItem shader

In Godot, all shaders start with a line specifying what type of shader they are.
It uses the following format:

```glsl
shader_type canvas_item;
```

Because we are writing a CanvasItem shader, we specify canvas_item in the
first line. All our code will go beneath this declaration.

This line tells the engine which built-in variables and functionality to supply
you with.

In Godot you can override three functions to control how the shader operates;
vertex, fragment, and light. This tutorial will walk you through
writing a shader with both vertex and fragment functions. Light functions are
significantly more complex than vertex and fragment functions and so will not be
covered here.

## Your first fragment function

The fragment function runs for every pixel in a Sprite2D and determines what color
that pixel should be.

They are restricted to the pixels covered by the Sprite2D, that means you cannot
use one to, for example, create an outline around a Sprite2D.

The most basic fragment function does nothing except assign a single color to
every pixel.

We do so by writing a vec4 to the built-in variable COLOR. vec4 is
shorthand for constructing a vector with 4 numbers. For more information about
vectors see the Vector math tutorial. COLOR is both
an input variable to the fragment function and the final output from it.

```glsl
void fragment(){
  COLOR = vec4(0.4, 0.6, 0.9, 1.0);
}
```

![../../../_images/blue-box.png](../../../_images/blue-box.png)

Congratulations! You're done. You have successfully written your first shader in
Godot.

Now let's make things more complex.

There are many inputs to the fragment function that you can use for calculating
COLOR. UV is one of them. UV coordinates are specified in your Sprite2D
(without you knowing it!) and they tell the shader where to read from textures
for each part of the mesh.

In the fragment function you can only read from UV, but you can use it in
other functions or to assign values to COLOR directly.

UV varies between 0-1 from left-right and from top-bottom.

![../../../_images/iconuv.png](../../../_images/iconuv.png)

```glsl
void fragment() {
  COLOR = vec4(UV, 0.5, 1.0);
}
```

![../../../_images/UV.png](../../../_images/UV.png)

### Using TEXTURE built-in

The default fragment function reads from the set Sprite2D texture and displays it.

When you want to adjust a color in a Sprite2D you can adjust the color
from the texture manually like in the code below.

```glsl
void fragment(){
  // This shader will result in a blue-tinted icon
  COLOR.b = 1.0;
}
```

Certain nodes, like Sprite2Ds, have a dedicated texture variable that can be accessed
in the shader using TEXTURE. If you want to use the Sprite2D texture to combine
with other colors, you can use the UV with the texture function to access
this variable. Use them to redraw the Sprite2D with the texture.

```glsl
void fragment(){
  COLOR = texture(TEXTURE, UV); // Read from texture again.
  COLOR.b = 1.0; //set blue channel to 1.0
}
```

![../../../_images/blue-tex.png](../../../_images/blue-tex.png)

### Uniform input

Uniform input is used to pass data into a shader that will be the same across
the entire shader.

You can use uniforms by defining them at the top of your shader like so:

```glsl
uniform float size;
```

For more information about usage see the Shading Language doc.

Add a uniform to change the amount of blue in our Sprite2D.

```glsl
uniform float blue = 1.0; // you can assign a default value to uniforms
void fragment(){
  COLOR = texture(TEXTURE, UV); // Read from texture
  COLOR.b = blue;
}
```

Now you can change the amount of blue in the Sprite2D from the editor. Look back
at the Inspector under where you created your shader. You should see a section
called "Shader Param". Unfold that section and you will see the uniform you just
declared. If you change the value in the editor, it will overwrite the default
value you provided in the shader.

### Interacting with shaders from code

You can change uniforms from code using the function set_shader_parameter()
which is called on the node's material resource. With a Sprite2D node, the
following code can be used to set the blue uniform.

```
var blue_value = 1.0
material.set_shader_parameter("blue", blue_value)
```

```
var blueValue = 1.0;
((ShaderMaterial)Material).SetShaderParameter("blue", blueValue);
```

Note that the name of the uniform is a string. The string must match exactly
with how it is written in the shader, including spelling and case.

## Your first vertex function

Now that we have a fragment function, let's write a vertex function.

Use the vertex function to calculate where on the screen each vertex should end
up.

The most important variable in the vertex function is VERTEX. Initially, it
specifies the vertex coordinates in your model, but you also write to it to
determine where to actually draw those vertices. VERTEX is a vec2 that
is initially presented in local-space (i.e. not relative to the camera,
viewport, or parent nodes).

You can offset the vertices by directly adding to VERTEX.

```glsl
void vertex() {
  VERTEX += vec2(10.0, 0.0);
}
```

Combined with the TIME built-in variable, this can be used for basic
animation.

```glsl
void vertex() {
  // Animate Sprite2D moving in big circle around its location
  VERTEX += vec2(cos(TIME)*100.0, sin(TIME)*100.0);
}
```

## Conclusion

At their core, shaders do what you have seen so far, they compute VERTEX and
COLOR. It is up to you to dream up more complex mathematical strategies for
assigning values to those variables.

For inspiration, take a look at some of the more advanced shader tutorials, and
look at other sites like Shadertoy [https://www.shadertoy.com/results?query=&sort=popular&from=10&num=4] and The
Book of Shaders [https://thebookofshaders.com].
# Your first 3D shader

You have decided to start writing your own custom Spatial shader. Maybe you saw
a cool trick online that was done with shaders, or you have found that the
StandardMaterial3D isn't quite meeting your
needs. Either way, you have decided to write your own and now you need to figure
out where to start.

This tutorial will explain how to write a Spatial shader and will cover more
topics than the CanvasItem tutorial.

Spatial shaders have more built-in functionality than CanvasItem shaders. The
expectation with spatial shaders is that Godot has already provided the
functionality for common use cases and all the user needs to do in the shader is
set the proper parameters. This is especially true for a PBR (physically based
rendering) workflow.

This is a two-part tutorial. In this first part we will create terrain using
vertex displacement from a heightmap in the
vertex function. In the second part we
will take the concepts from this tutorial and set up
custom materials in a fragment shader by writing an ocean water shader.

Note

This tutorial assumes some basic shader knowledge such as types
(vec2, float, sampler2D), and functions. If you are
uncomfortable with these concepts it is best to get a gentle
introduction from The Book of Shaders [https://thebookofshaders.com] before completing this tutorial.

## Where to assign my material

In 3D, objects are drawn using Meshes. Meshes are a resource
type that store geometry (the shape of your object) and materials (the color and
how the object reacts to light) in units called "surfaces". A Mesh can have
multiple surfaces, or just one. Typically, you would import a mesh from another
program (e.g. Blender). But Godot also has a few PrimitiveMeshes that allow you to add basic geometry to a scene without
importing Meshes.

There are multiple node types that you can use to draw a mesh. The main one is
MeshInstance3D, but you can also use GPUParticles3D, MultiMeshes (with a
MultiMeshInstance3D), or others.

Typically, a material is associated with a given surface in a mesh, but some
nodes, like MeshInstance3D, allow you to override the material for a specific
surface, or for all surfaces.

If you set a material on the surface or mesh itself, then all MeshInstance3Ds that
share that mesh will share that material. However, if you want to reuse the same
mesh across multiple mesh instances, but have different materials for each
instance then you should set the material on the MeshInstance3D.

For this tutorial we will set our material on the mesh itself rather than taking
advantage of the MeshInstance3D's ability to override materials.

## Setting up

Add a new MeshInstance3D node to your scene.

In the inspector tab, set the MeshInstance3D's Mesh property to a new
PlaneMesh resource, by clicking on  and
choosing New PlaneMesh. Then expand the resource by clicking on the image of
a plane that appears.

This adds a plane to our scene.

Then, in the viewport, click in the upper left corner on the Perspective button.
In the menu that appears, select Display Wireframe.

This will allow you to see the triangles making up the plane.

![../../../_images/plane.png](../../../_images/plane.png)

Now set Subdivide Width and Subdivide Depth of the PlaneMesh to 32.

![../../../_images/plane-sub-set.png](../../../_images/plane-sub-set.png)

You can see that there are now many more triangles in the
MeshInstance3D. This will give us more vertices to work with
and thus allow us to add more detail.

![../../../_images/plane-sub.png](../../../_images/plane-sub.png)

PrimitiveMeshes, like PlaneMesh, only have one
surface, so instead of an array of materials there is only one. Set the
Material to a new ShaderMaterial, then expand the material by clicking on
the sphere that appears.

Note

Materials that inherit from the Material resource, such as StandardMaterial3D
and ParticleProcessMaterial, can be converted to a ShaderMaterial
and their existing properties will be converted to an accompanying text shader.
To do so, right-click on the material in the FileSystem dock and choose
Convert to ShaderMaterial. You can also do so by right-clicking on any
property holding a reference to the material in the inspector.

Now set the material's Shader to a new Shader by clicking  and
select New Shader.... Leave the default settings, give your shader a name,
and click Create.

Click on the shader in the inspector, and the shader editor should now pop up. You
are ready to begin writing your first Spatial shader!

## Shader magic

![../../../_images/shader-editor.png](../../../_images/shader-editor.png)

The new shader is already generated with a shader_type variable, the
vertex() function, and the fragment() function. The first thing Godot
shaders need is a declaration of what type of shader they are. In this case the
shader_type is set to spatial because this is a spatial shader.

```glsl
shader_type spatial;
```

The vertex() function determines where the vertices of your MeshInstance3D
appear in the final scene. We will be using it to offset the height of each vertex
and make our flat plane appear like a little terrain.

With nothing in the vertex() function, Godot will use its default vertex
shader. We can start to make changes by adding a single line:

```glsl
void vertex() {
  VERTEX.y += cos(VERTEX.x) * sin(VERTEX.z);
}
```

Adding this line, you should get an image like the one below.

![../../../_images/cos.png](../../../_images/cos.png)

Okay, let's unpack this. The y value of the VERTEX is being increased.
And we are passing the x and z components of the VERTEX as arguments
to cos() and sin(); that gives
us a wave-like appearance across the x and z axes.

What we want to achieve is the look of little hills; after all. cos() and
sin() already look kind of like hills. We do so by scaling the inputs to the
cos() and sin() functions.

```glsl
void vertex() {
  VERTEX.y += cos(VERTEX.x * 4.0) * sin(VERTEX.z * 4.0);
}
```

![../../../_images/cos4.png](../../../_images/cos4.png)

This looks better, but it is still too spiky and repetitive, let's make it a
little more interesting.

## Noise heightmap

Noise is a very popular tool for faking the look of terrain. Think of it as
similar to the cosine function where you have repeating hills except, with
noise, each hill has a different height.

Godot provides the NoiseTexture2D resource for
generating a noise texture that can be accessed from a shader.

To access a texture in a shader add the following code near the top of your
shader, outside the vertex() function.

```glsl
uniform sampler2D noise;
```

This will allow you to send a noise texture to the shader. Now look in the
inspector under your material. You should see a section called Shader Parameters.
If you open it up, you'll see a parameter called "Noise".

Set this Noise parameter to a new NoiseTexture2D.
Then in your NoiseTexture2D, set its Noise property to a new
FastNoiseLite. The FastNoiseLite class is used by
the NoiseTexture2D to generate a heightmap.

Once you set it up and should look like this.

![../../../_images/noise-set.png](../../../_images/noise-set.png)

Now, access the noise texture using the texture() function:

```glsl
void vertex() {
  float height = texture(noise, VERTEX.xz / 2.0 + 0.5).x;
  VERTEX.y += height;
}
```

texture() takes a texture as the first argument and
a vec2 for the position on the texture as the second argument. We use the
x and z channels of VERTEX to determine where on the texture to look
up.

Since the PlaneMesh coordinates are within the [-1.0, 1.0] range (for a size
of 2.0), while the texture coordinates are within [0.0, 1.0], to remap
the coordinates we divide by the size of the PlaneMesh by 2.0 and add
0.5 .

texture() returns a vec4 of the r, g, b, a channels at the position.
Since the noise texture is grayscale, all of the values are the same, so we can
use any one of the channels as the height. In this case we'll use the r, or
x channel.

Note

xyzw is the same as rgba in GLSL, so instead of texture().x
above, we could use texture().r. See the OpenGL documentation [https://www.khronos.org/opengl/wiki/Data_Type_(GLSL)#Vectors] for more
details.

Using this code you can see the texture creates random looking hills.

![../../../_images/noise.png](../../../_images/noise.png)

Right now it is too spiky, we want to soften the hills a bit. To do that, we
will use a uniform. You already used a uniform above to pass in the noise
texture, now let's learn how they work.

## Uniforms

Uniform variables allow you to pass data
from the game into the shader. They are
very useful for controlling shader effects. Uniforms can be almost any datatype
that can be used in the shader. To use a uniform, you declare it in your
Shader using the keyword uniform.

Let's make a uniform that changes the height of the terrain.

```glsl
uniform float height_scale = 0.5;
```

Godot lets you initialize a uniform with a value; here, height_scale is set
to 0.5. You can set uniforms from GDScript by calling the function
set_shader_parameter()
on the material corresponding to the shader. The value passed from GDScript
takes precedence over the value used to initialize it in the shader.

```gdscript
# called from the MeshInstance3D
mesh.material.set_shader_parameter("height_scale", 0.5)
```

Note

Changing uniforms in Spatial-based nodes is different from
CanvasItem-based nodes. Here, we set the material inside the PlaneMesh
resource. In other mesh resources you may need to first access the
material by calling surface_get_material(). While in the
MeshInstance3D you would access the material using
get_surface_material() or material_override.

Remember that the string passed into set_shader_parameter() must match the name
of the uniform variable in the shader. You can use the
uniform variable anywhere inside your shader. Here, we will
use it to set the height value instead of arbitrarily multiplying by 0.5.

```glsl
VERTEX.y += height * height_scale;
```

Now it looks much better.

![../../../_images/noise-low.png](../../../_images/noise-low.png)

Using uniforms, we can even change the value every frame to animate the height
of the terrain. Combined with Tweens, this can be
especially useful for animations.

## Interacting with light

First, turn wireframe off. To do so, open the Perspective menu in the
upper-left of the viewport again, and select Display Normal. Additionally in
the 3D scene toolbar, turn off preview sunlight.

![../../../_images/normal.png](../../../_images/normal.png)

Note how the mesh color goes flat. This is because the lighting on it is flat.
Let's add a light!

First, we will add an OmniLight3D to the scene, and
drag it up so it is above the terrain.

![../../../_images/light.png](../../../_images/light.png)

You can see the light affecting the terrain, but it looks odd. The problem is
the light is affecting the terrain as if it were a flat plane. This is because
the light shader uses the normals from the Mesh to calculate
light.

The normals are stored in the Mesh, but we are changing the shape of the Mesh in
the shader, so the normals are no longer correct. To fix this, we can
recalculate the normals in the shader or use a normal texture that corresponds
to our noise. Godot makes both easy for us.

You can calculate the new normal manually in the vertex function and then just
set NORMAL. With NORMAL set, Godot will do all the difficult lighting
calculations for us. We will cover this method in the next part of this
tutorial, for now we will read normals from a texture.

Instead we will rely on the NoiseTexture again to calculate normals for us. We
do that by passing in a second noise texture.

```glsl
uniform sampler2D normalmap;
```

Set this second uniform texture to another NoiseTexture2D with another
FastNoiseLite. But this time, check As Normal Map.

![../../../_images/normal-set.png](../../../_images/normal-set.png)

When we have normals that correspond to a specific vertex we set NORMAL, but
if you have a normalmap that comes from a texture, set the normal using
NORMAL_MAP in the fragment() function. This way Godot will handle
wrapping the texture around the mesh automatically.

Lastly, in order to ensure that we are reading from the same places on the noise
texture and the normalmap texture, we are going to pass the VERTEX.xz
position from the vertex() function to the fragment() function. We do
that using a varying.

Above the vertex() define a varying vec2 called tex_position. And
inside the vertex() function assign VERTEX.xz to tex_position.

```glsl
varying vec2 tex_position;
void vertex() {
  tex_position = VERTEX.xz / 2.0 + 0.5;
  float height = texture(noise, tex_position).x;
  VERTEX.y += height * height_scale;
}
```

And now we can access tex_position from the fragment() function.

```glsl
void fragment() {
  NORMAL_MAP = texture(normalmap, tex_position).xyz;
}
```

With the normals in place the light now reacts to the height of the mesh
dynamically.

![../../../_images/normalmap.png](../../../_images/normalmap.png)

We can even drag the light around and the lighting will update automatically.

![../../../_images/normalmap2.png](../../../_images/normalmap2.png)

## Full code

Here is the full code for this tutorial. You can see it is not very long as
Godot handles most of the difficult stuff for you.

```glsl
shader_type spatial;
uniform float height_scale = 0.5;
uniform sampler2D noise;
uniform sampler2D normalmap;
varying vec2 tex_position;
void vertex() {
  tex_position = VERTEX.xz / 2.0 + 0.5;
  float height = texture(noise, tex_position).x;
  VERTEX.y += height * height_scale;
}
void fragment() {
  NORMAL_MAP = texture(normalmap, tex_position).xyz;
}
```

That is everything for this part. Hopefully, you now understand the basics of
vertex shaders in Godot. In the next part of this tutorial we will write a
fragment function to accompany this vertex function and we will cover a more
advanced technique to turn this terrain into an ocean of moving waves.
# Your second 3D shader

From a high-level, what Godot does is give the user a bunch of parameters that
can be optionally set (AO, SSS_Strength, RIM, etc.). These
parameters correspond to different complex effects (Ambient Occlusion,
SubSurface Scattering, Rim Lighting, etc.). When not written to, the code is
thrown out before it is compiled and so the shader does not incur the cost of
the extra feature. This makes it easy for users to have complex PBR-correct
shading, without writing complex shaders. Of course, Godot also allows you to
ignore all these parameters and write a fully customized shader.

For a full list of these parameters see the spatial shader reference doc.

A difference between the vertex function and a fragment function is that the
vertex function runs per vertex and sets properties such as VERTEX
(position) and NORMAL, while the fragment shader runs per pixel and, most
importantly, sets the ALBEDO color of the MeshInstance3D.

## Your first spatial fragment function

As mentioned in the previous part of this tutorial. The standard use of the
fragment function in Godot is to set up different material properties and let
Godot handle the rest. In order to provide even more flexibility, Godot also
provides things called render modes. Render modes are set at the top of the
shader, directly below shader_type, and they specify what sort of
functionality you want the built-in aspects of the shader to have.

For example, if you do not want to have lights affect an object, set the render
mode to unshaded:

```glsl
render_mode unshaded;
```

You can also stack multiple render modes together. For example, if you want to
use toon shading instead of more-realistic PBR shading, set the diffuse mode and
specular mode to toon:

```glsl
render_mode diffuse_toon, specular_toon;
```

This model of built-in functionality allows you to write complex custom shaders
by changing only a few parameters.

For a full list of render modes see the Spatial shader reference.

In this part of the tutorial, we will walk through how to take the bumpy terrain
from the previous part and turn it into an ocean.

First let's set the color of the water. We do that by setting ALBEDO.

ALBEDO is a vec3 that contains the color of the object.

Let's set it to a nice shade of blue.

```glsl
void fragment() {
  ALBEDO = vec3(0.1, 0.3, 0.5);
}
```

![../../../_images/albedo.png](../../../_images/albedo.png)

We set it to a very dark shade of blue because most of the blueness of the water
will come from reflections from the sky.

The PBR model that Godot uses relies on two main parameters: METALLIC and
ROUGHNESS.

ROUGHNESS specifies how smooth/rough the surface of a material is. A low
ROUGHNESS will make a material appear like a shiny plastic, while a high
roughness makes the material appear more solid in color.

METALLIC specifies how much like a metal the object is. It is better set
close to 0 or 1. Think of METALLIC as changing the balance between
the reflection and the ALBEDO color. A high METALLIC almost ignores
ALBEDO altogether, and looks like a mirror of the sky. While a low
METALLIC has a more equal representation of sky color and ALBEDO color.

ROUGHNESS increases from 0 to 1 from left to right while
METALLIC increase from 0 to 1 from top to bottom.

![../../../_images/PBR.png](../../../_images/PBR.png)

Note

METALLIC should be close to 0 or 1 for proper PBR shading.
Only set it between them for blending between materials.

Water is not a metal, so we will set its METALLIC property to 0.0. Water
is also highly reflective, so we will set its ROUGHNESS property to be quite
low as well.

```glsl
void fragment() {
  METALLIC = 0.0;
  ROUGHNESS = 0.01;
  ALBEDO = vec3(0.1, 0.3, 0.5);
}
```

![../../../_images/plastic.png](../../../_images/plastic.png)

Now we have a smooth plastic looking surface. It is time to think about some
particular properties of water that we want to emulate. There are two main ones
that will take this from a weird plastic surface to nice stylized water. The
first is specular reflections. Specular reflections are those bright spots you
see from where the sun reflects directly into your eye. The second is fresnel
reflectance. Fresnel reflectance is the property of objects to become more
reflective at shallow angles. It is the reason why you can see into water below
you, but farther away it reflects the sky.

In order to increase the specular reflections, we will do two things. First, we
will change the render mode for specular to toon because the toon render mode
has larger specular highlights.

```glsl
render_mode specular_toon;
```

![../../../_images/specular-toon.png](../../../_images/specular-toon.png)

Second we will add rim lighting. Rim lighting increases the effect of light at
glancing angles. Usually it is used to emulate the way light passes through
fabric on the edges of an object, but we will use it here to help achieve a nice
watery effect.

```glsl
void fragment() {
  RIM = 0.2;
  METALLIC = 0.0;
  ROUGHNESS = 0.01;
  ALBEDO = vec3(0.1, 0.3, 0.5);
}
```

![../../../_images/rim.png](../../../_images/rim.png)

In order to add fresnel reflectance, we will compute a fresnel term in our
fragment shader. Here, we aren't going to use a real fresnel term for
performance reasons. Instead, we'll approximate it using the dot product of the
NORMAL and VIEW vectors. The NORMAL vector points away from the
mesh's surface, while the VIEW vector is the direction between your eye and
that point on the surface. The dot product between them is a handy way to tell
when you are looking at the surface head-on or at a glancing angle.

```glsl
float fresnel = sqrt(1.0 - dot(NORMAL, VIEW));
```

And mix it into both ROUGHNESS and ALBEDO. This is the benefit of
ShaderMaterials over StandardMaterial3Ds. With StandardMaterial3D, we could set
these properties with a texture, or to a flat number. But with shaders we can
set them based on any mathematical function that we can dream up.

```glsl
void fragment() {
  float fresnel = sqrt(1.0 - dot(NORMAL, VIEW));
  RIM = 0.2;
  METALLIC = 0.0;
  ROUGHNESS = 0.01 * (1.0 - fresnel);
  ALBEDO = vec3(0.1, 0.3, 0.5) + (0.1 * fresnel);
}
```

![../../../_images/fresnel.png](../../../_images/fresnel.png)

And now, with only 5 lines of code, you can have complex looking water. Now that
we have lighting, this water is looking too bright. Let's darken it. This is
done easily by decreasing the values of the vec3 we pass into ALBEDO.
Let's set them to vec3(0.01, 0.03, 0.05).

![../../../_images/dark-water.png](../../../_images/dark-water.png)

## Animating with TIME

Going back to the vertex function, we can animate the waves using the built-in
variable TIME.

TIME is a built-in variable that is accessible from the vertex and fragment
functions.

In the last tutorial we calculated height by reading from a heightmap. For this
tutorial, we will do the same. Put the heightmap code in a function called
height().

```glsl
float height(vec2 position) {
  return texture(noise, position / 10.0).x; // Scaling factor is based on mesh size (this PlaneMesh is 10×10).
}
```

In order to use TIME in the height() function, we need to pass it in.

```glsl
float height(vec2 position, float time) {
}
```

And make sure to correctly pass it in inside the vertex function.

```glsl
void vertex() {
  vec2 pos = VERTEX.xz;
  float k = height(pos, TIME);
  VERTEX.y = k;
}
```

Instead of using a normalmap to calculate normals. We are going to compute them
manually in the vertex() function. To do so use the following line of code.

```glsl
NORMAL = normalize(vec3(k - height(pos + vec2(0.1, 0.0), TIME), 0.1, k - height(pos + vec2(0.0, 0.1), TIME)));
```

We need to compute NORMAL manually because in the next section we will be
using math to create complex-looking waves.

Now, we are going to make the height() function a little more complicated by
offsetting position by the cosine of TIME.

```glsl
float height(vec2 position, float time) {
  vec2 offset = 0.01 * cos(position + time);
  return texture(noise, (position / 10.0) - offset).x;
}
```

This results in waves that move slowly, but not in a very natural way. The next
section will dig deeper into using shaders to create more complex effects, in
this case realistic waves, by adding a few more mathematical functions.

## Advanced effects: waves

What makes shaders so powerful is that you can achieve complex effects by using
math. To illustrate this, we are going to take our waves to the next level by
modifying the height() function and by introducing a new function called
wave().

wave() has one parameter, position, which is the same as it is in
height().

We are going to call wave() multiple times in height() in order to fake
the way waves look.

```glsl
float wave(vec2 position){
  position += texture(noise, position / 10.0).x * 2.0 - 1.0;
  vec2 wv = 1.0 - abs(sin(position));
  return pow(1.0 - pow(wv.x * wv.y, 0.65), 4.0);
}
```

At first this looks complicated. So let's go through it line-by-line.

```glsl
position += texture(noise, position / 10.0).x * 2.0 - 1.0;
```

Offset the position by the noise texture. This will make the waves curve, so
they won't be straight lines completely aligned with the grid.

```glsl
vec2 wv = 1.0 - abs(sin(position));
```

Define a wave-like function using sin() and position. Normally sin()
waves are very round. We use abs() to absolute to give them a sharp ridge
and constrain them to the 0-1 range. And then we subtract it from 1.0 to put
the peak on top.

```glsl
return pow(1.0 - pow(wv.x * wv.y, 0.65), 4.0);
```

Multiply the x-directional wave by the y-directional wave and raise it to a
power to sharpen the peaks. Then subtract that from 1.0 so that the ridges
become peaks and raise that to a power to sharpen the ridges.

We can now replace the contents of our height() function with wave().

```glsl
float height(vec2 position, float time) {
  float h = wave(position);
  return h;
}
```

Using this, you get:

![../../../_images/wave1.png](../../../_images/wave1.png)

The shape of the sin wave is too obvious. So let's spread the waves out a bit.
We do this by scaling position.

```glsl
float height(vec2 position, float time) {
  float h = wave(position * 0.4);
  return h;
}
```

Now it looks much better.

![../../../_images/wave2.png](../../../_images/wave2.png)

We can do even better if we layer multiple waves on top of each other at varying
frequencies and amplitudes. What this means is that we are going to scale
position for each one to make the waves thinner or wider (frequency). And we are
going to multiply the output of the wave to make them shorter or taller
(amplitude).

Here is an example for how you could layer the four waves to achieve nicer
looking waves.

```glsl
float height(vec2 position, float time) {
  float d = wave((position + time) * 0.4) * 0.3;
  d += wave((position - time) * 0.3) * 0.3;
  d += wave((position + time) * 0.5) * 0.2;
  d += wave((position - time) * 0.6) * 0.2;
  return d;
}
```

Note that we add time to two and subtract it from the other two. This makes the
waves move in different directions creating a complex effect. Also note that the
amplitudes (the number the result is multiplied by) all add up to 1.0. This
keeps the wave in the 0-1 range.

With this code you should end up with more complex looking waves and all you had
to do was add a bit of math!

![../../../_images/wave3.png](../../../_images/wave3.png)

For more information about Spatial shaders read the Shading Language doc and the Spatial Shaders
doc. Also look at more advanced tutorials in the Shading section and the 3D
sections.
# Using VisualShaders

VisualShaders are the visual alternative for creating shaders.

As shaders are inherently linked to visuals, the graph-based approach with
previews of textures, materials, etc. offers a lot of additional convenience
compared to purely script-based shaders. On the other hand, VisualShaders do not
expose all features of the shader script and using both in parallel might be
necessary for specific effects.

Note

If you are not familiar with shaders, start by reading
Introduction to shaders.

## Creating a VisualShader

VisualShaders can be created in any ShaderMaterial. To begin using
VisualShaders, create a new ShaderMaterial in an object of your choice.

![../../_images/shader_material_create_mesh.png](../../_images/shader_material_create_mesh.png)

Then assign a Shader resource to the Shader property.

![../../_images/visual_shader_create.png](../../_images/visual_shader_create.png)

Click on the new Shader resource and the Create Shader dialog will
open automatically. Change the Type option to VisualShader
in the dropdown, then give it a name.

![../../_images/visual_shader_create2.png](../../_images/visual_shader_create2.png)

Click on the visual shader you just created to open the Shader Editor.
The layout of the Shader Editor comprises four parts, a file list on
the left, the upper toolbar, the graph itself, and a material preview
on the right that can be toggled off

![../../_images/visual_shader_editor2.png](../../_images/visual_shader_editor2.png)

From left to right in the toolbar:

- The arrow can be used to toggle the files panel's visibility.
- The File button opens a dropdown menu for saving, loading, and creating
files.
- The Add Node button displays a popup menu to let you add nodes to the
shader graph.
- The drop-down menu is the shader type: Vertex, Fragment and Light. Like for
script shaders, it defines what built-in nodes will be available.
- The following buttons and number input control the zooming level, grid
snapping and distance between grid lines (in pixels).
- The toggle controls if the graph minimap in the bottom right of the editor
is visible or not.
- The automatically arrange selected nodes button will try to organize any
nodes you have selected as efficiently and cleanly as possible.
- The Manage Varyings button opens a dropdown that lets you add or remove a
varying.
- The show generated code button shows shader code corresponding to your graph.
- The toggle turns the material preview on or off.
- The Online Docs button opens this documentation page in your web browser.
- The last button allows you to put the shader editor in its own window,
separate from the rest of the editor.

Note

Although VisualShaders do not require coding, they share the same logic with
script shaders. It is advised to learn the basics of both to have a good
understanding of the shading pipeline.

The visual shader graph is converted to a script shader behind the scene,
and you can see this code by pressing the last button in the toolbar. This
can be convenient to understand what a given node does and how to reproduce
it in scripts.

## Using the Visual Shader Editor

By default, every new VisualShader will have an output node. Every node
connection ends at one of the output node's sockets. A node is the basic unit to
create your shader. To add a new node, click on the Add Node button on the
upper left corner or right click on any empty location in the graph, and a menu
will pop up.

![../../_images/vs_popup.png](../../_images/vs_popup.png)

This popup has the following properties:

- If you right-click on the graph, this menu will be called at the cursor
position and the created node, in that case, will also be placed under that
position; otherwise, it will be created at the graph's center.
- It can be resized horizontally and vertically allowing more content to be
shown. Size transform and tree content position are saved between the calls,
so if you suddenly closed the popup you can easily restore its previous state.
- The Expand All and Collapse All options in the drop-down option menu
can be used to easily list the available nodes.
- You can also drag and drop nodes from the popup onto the graph.

While the popup has nodes sorted in categories, it can seem overwhelming at
first. Try to add some of the nodes, plug them in the output socket and observe
what happens.

When connecting any scalar output to a vector input, all components of
the vector will take the value of the scalar.

When connecting any vector output to a scalar input, the value of the
scalar will be the average of the vector's components.

## Visual Shader node interface

Visual shader nodes have input and output ports. The input ports are located on the left side of the node, and output ports are located on the right side of the node.

![../../_images/vs_node.png](../../_images/vs_node.png)

These ports are colored to differentiate type of port:

Type | Color | Description | Example
Scalar | Gray | Scalar is a single value. |
Vector | Purple | Vector is a set of values. |
Boolean | Green | On or off, true or false. |
Transform | Pink | A matrix, usually used to transform vertices. |
Sampler | Orange | A texture sampler. It can be used to sample textures. |

All of the types are used in the calculations of vertices, fragments, and lights in the shader. For example: matrix multiplication,
vector addition, or scalar division.

There are other types but these are the main ones.

## Visual Shader nodes

Below are some special nodes that are worth knowing about. The list is not
exhaustive and might be expanded with more nodes and examples.

### Expression node

The Expression node allows you to write Godot Shading Language (GLSL-like)
expressions inside your visual shaders. The node has buttons to add any amount
of required input and output ports and can be resized. You can also set up the
name and type of each port. The expression you have entered will apply
immediately to the material (once the focus leaves the expression text box). Any
parsing or compilation errors will be printed to the Output tab. The outputs are
initialized to their zero value by default. The node is located under the
Special tab and can be used in all shader modes.

The possibilities of this node are almost limitless – you can write complex
procedures, and use all the power of text-based shaders, such as loops, the
discard keyword, extended types, etc. For example:

![../../_images/vs_expression2.png](../../_images/vs_expression2.png)

### Reroute node

The Reroute node is used purely for organizational purposes. In a complicated
shader with many nodes you may find that the paths between nodes can make
things hard to read. Reroute, as its name suggests, allows you to adjust the path
between nodes to make things easier to read. You can even have multiple reroute
nodes for a single path, which can be used to make right angles.

![../../_images/vs_reroute.png](../../_images/vs_reroute.png)

To move a reroute node move your mouse cursor above it, and grab the handle that
appears.

![../../_images/vs_reroute_handle.png](../../_images/vs_reroute_handle.png)

### Fresnel node

The Fresnel node is designed to accept normal and view vectors and produces
a scalar which is the saturated dot product between them. Additionally, you can
setup the inversion and the power of equation. The Fresnel node is great for
adding a rim-like lighting effect to objects.

![../../_images/vs_fresnel.png](../../_images/vs_fresnel.png)

### Boolean node

The Boolean node can be converted to Scalar or Vector to represent
0 or 1 and (0, 0, 0) or (1, 1, 1) respectively. This property
can be used to enable or disable some effect parts with one click.

![../../_images/vs_boolean.gif](../../_images/vs_boolean.gif)

### If node

The If node allows you to setup a vector which will be returned the result
of the comparison between a and b. There are three vectors which can be
returned: a == b (in that case the tolerance parameter is provided as a
comparison threshold – by default it is equal to the minimal value, i.e.
0.00001), a > b and a < b.

![../../_images/vs_if.png](../../_images/vs_if.png)

### Switch node

The Switch node returns a vector if the boolean condition is true or
false. Boolean was introduced above. If you want to convert a vector
to a true boolean, all components of the vector should be non-zero.

![../../_images/vs_switch.png](../../_images/vs_switch.png)

### Mesh Emitter

The Mesh Emitter node is used for emitting particles from mesh vertices. This is
only available for shaders that are in Particles mode.

Keep in mind that not all 3D objects are mesh files. a glTF file can't be dragged
and dropped into the graph. However, you can create an inherited scene from it,
save the mesh in that scene as its own file, and use that.

![../../_images/vs_meshemitter.png](../../_images/vs_meshemitter.png)

You can also drag and drop obj files into the graph editor to add the node
for that specific mesh, other mesh files will not work for this.
# Using compute shaders

This tutorial will walk you through the process of creating a minimal compute
shader. But first, a bit of background on compute shaders and how they work with
Godot.

Note

This tutorial assumes you are familiar with shaders generally. If you are new
to shaders please read Introduction to shaders and your
first shader before proceeding with this tutorial.

A compute shader is a special type of shader program that is orientated towards
general purpose programming. In other words, they are more flexible than vertex
shaders and fragment shaders as they don't have a fixed purpose (i.e.
transforming vertices or writing colors to an image). Unlike fragment shaders
and vertex shaders, compute shaders have very little going on behind the scenes.
The code you write is what the GPU runs and very little else. This can make them
a very useful tool to offload heavy calculations to the GPU.

Now let's get started by creating a short compute shader.

First, in the external text editor of your choice, create a new file called
compute_example.glsl in your project folder. When you write compute shaders
in Godot, you write them in GLSL directly. The Godot shader language is based on
GLSL. If you are familiar with normal shaders in Godot, the syntax below will
look somewhat familiar.

Note

Compute shaders can only be used from RenderingDevice-based renderers (the
Forward+ or Mobile renderer). To follow along with this tutorial, ensure that
you are using the Forward+ or Mobile renderer. The setting for which is
located in the top right-hand corner of the editor.

Note that compute shader support is generally poor on mobile devices (due to
driver bugs), even if they are technically supported.

Let's take a look at this compute shader code:

```glsl
#[compute]
#version 450
// Invocations in the (x, y, z) dimension
layout(local_size_x = 2, local_size_y = 1, local_size_z = 1) in;
// A binding to the buffer we create in our script
layout(set = 0, binding = 0, std430) restrict buffer MyDataBuffer {
    float data[];
}
my_data_buffer;
// The code we want to execute in each invocation
void main() {
    // gl_GlobalInvocationID.x uniquely identifies this invocation across all work groups
    my_data_buffer.data[gl_GlobalInvocationID.x] *= 2.0;
}
```

This code takes an array of floats, multiplies each element by 2 and store the
results back in the buffer array. Now let's look at it line-by-line.

```glsl
#[compute]
#version 450
```

These two lines communicate two things:

> The following code is a compute shader. This is a Godot-specific hint that is needed for the editor to properly import the shader file.
> The code is using GLSL version 450.

You should never have to change these two lines for your custom compute shaders.

```glsl
// Invocations in the (x, y, z) dimension
layout(local_size_x = 2, local_size_y = 1, local_size_z = 1) in;
```

Next, we communicate the number of invocations to be used in each workgroup.
Invocations are instances of the shader that are running within the same
workgroup. When we launch a compute shader from the CPU, we tell it how many
workgroups to run. Workgroups run in parallel to each other. While running one
workgroup, you cannot access information in another workgroup. However,
invocations in the same workgroup can have some limited access to other invocations.

Think about workgroups and invocations as a giant nested for loop.

```glsl
for (int x = 0; x < workgroup_size_x; x++) {
  for (int y = 0; y < workgroup_size_y; y++) {
     for (int z = 0; z < workgroup_size_z; z++) {
        // Each workgroup runs independently and in parallel.
        for (int local_x = 0; local_x < invocation_size_x; local_x++) {
           for (int local_y = 0; local_y < invocation_size_y; local_y++) {
              for (int local_z = 0; local_z < invocation_size_z; local_z++) {
                 // Compute shader runs here.
              }
           }
        }
     }
  }
}
```

Workgroups and invocations are an advanced topic. For now, remember that we will
be running two invocations per workgroup.

```glsl
// A binding to the buffer we create in our script
layout(set = 0, binding = 0, std430) restrict buffer MyDataBuffer {
    float data[];
}
my_data_buffer;
```

Here we provide information about the memory that the compute shader will have
access to. The layout property allows us to tell the shader where to look
for the buffer, we will need to match these set and binding positions
from the CPU side later.

The restrict keyword tells the shader that this buffer is only going to be
accessed from one place in this shader. In other words, we won't bind this
buffer in another set or binding index. This is important as it allows
the shader compiler to optimize the shader code. Always use restrict when
you can.

This is an unsized buffer, which means it can be any size. So we need to be
careful not to read from an index larger than the size of the buffer.

```glsl
// The code we want to execute in each invocation
void main() {
    // gl_GlobalInvocationID.x uniquely identifies this invocation across all work groups
    my_data_buffer.data[gl_GlobalInvocationID.x] *= 2.0;
}
```

Finally, we write the main function which is where all the logic happens. We
access a position in the storage buffer using the gl_GlobalInvocationID
built-in variables. gl_GlobalInvocationID gives you the global unique ID for
the current invocation.

To continue, write the code above into your newly created compute_example.glsl
file.

## Create a local RenderingDevice

To interact with and execute a compute shader, we need a script.
Create a new script in the language of your choice and attach it to any Node
in your scene.

Now to execute our shader we need a local RenderingDevice
which can be created using the RenderingServer:

```
# Create a local rendering device.
var rd := RenderingServer.create_local_rendering_device()
```

```
// Create a local rendering device.
var rd = RenderingServer.CreateLocalRenderingDevice();
```

After that, we can load the newly created shader file compute_example.glsl
and create a precompiled version of it using this:

```
# Load GLSL shader
var shader_file := load("res://compute_example.glsl")
var shader_spirv: RDShaderSPIRV = shader_file.get_spirv()
var shader := rd.shader_create_from_spirv(shader_spirv)
```

```
// Load GLSL shader
var shaderFile = GD.Load("res://compute_example.glsl");
var shaderBytecode = shaderFile.GetSpirV();
var shader = rd.ShaderCreateFromSpirV(shaderBytecode);
```

Warning

Local RenderingDevices cannot be debugged using tools such as
RenderDoc [https://renderdoc.org/].

## Provide input data

As you might remember, we want to pass an input array to our shader, multiply
each element by 2 and get the results.

We need to create a buffer to pass values to a compute shader. We are dealing
with an array of floats, so we will use a storage buffer for this example. A
storage buffer takes an array of bytes and allows the CPU to transfer data to
and from the GPU.

So let's initialize an array of floats and create a storage buffer:

```
# Prepare our data. We use floats in the shader, so we need 32 bit.
var input := PackedFloat32Array([1, 2, 3, 4, 5, 6, 7, 8, 9, 10])
var input_bytes := input.to_byte_array()
# Create a storage buffer that can hold our float values.
# Each float has 4 bytes (32 bit) so 10 x 4 = 40 bytes
var buffer := rd.storage_buffer_create(input_bytes.size(), input_bytes)
```

```
// Prepare our data. We use floats in the shader, so we need 32 bit.
float[] input = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
var inputBytes = new byte[input.Length * sizeof(float)];
Buffer.BlockCopy(input, 0, inputBytes, 0, inputBytes.Length);
// Create a storage buffer that can hold our float values.
// Each float has 4 bytes (32 bit) so 10 x 4 = 40 bytes
var buffer = rd.StorageBufferCreate((uint)inputBytes.Length, inputBytes);
```

With the buffer in place we need to tell the rendering device to use this
buffer. To do that we will need to create a uniform (like in normal shaders) and
assign it to a uniform set which we can pass to our shader later.

```
# Create a uniform to assign the buffer to the rendering device
var uniform := RDUniform.new()
uniform.uniform_type = RenderingDevice.UNIFORM_TYPE_STORAGE_BUFFER
uniform.binding = 0 # this needs to match the "binding" in our shader file
uniform.add_id(buffer)
var uniform_set := rd.uniform_set_create([uniform], shader, 0) # the last parameter (the 0) needs to match the "set" in our shader file
```

```
// Create a uniform to assign the buffer to the rendering device
var uniform = new RDUniform
{
    UniformType = RenderingDevice.UniformType.StorageBuffer,
    Binding = 0
};
uniform.AddId(buffer);
var uniformSet = rd.UniformSetCreate([uniform], shader, 0);
```

## Defining a compute pipeline

The next step is to create a set of instructions our GPU can execute.
We need a pipeline and a compute list for that.

The steps we need to do to compute our result are:

1. Create a new pipeline.
2. Begin a list of instructions for our GPU to execute.
3. Bind our compute list to our pipeline
4. Bind our buffer uniform to our pipeline
5. Specify how many workgroups to use
6. End the list of instructions

```
# Create a compute pipeline
var pipeline := rd.compute_pipeline_create(shader)
var compute_list := rd.compute_list_begin()
rd.compute_list_bind_compute_pipeline(compute_list, pipeline)
rd.compute_list_bind_uniform_set(compute_list, uniform_set, 0)
rd.compute_list_dispatch(compute_list, 5, 1, 1)
rd.compute_list_end()
```

```
// Create a compute pipeline
var pipeline = rd.ComputePipelineCreate(shader);
var computeList = rd.ComputeListBegin();
rd.ComputeListBindComputePipeline(computeList, pipeline);
rd.ComputeListBindUniformSet(computeList, uniformSet, 0);
rd.ComputeListDispatch(computeList, xGroups: 5, yGroups: 1, zGroups: 1);
rd.ComputeListEnd();
```

Note that we are dispatching the compute shader with 5 work groups in the
X axis, and one in the others. Since we have 2 local invocations in the X axis
(specified in our shader), 10 compute shader invocations will be launched in
total. If you read or write to indices outside of the range of your buffer, you
may access memory outside of your shaders control or parts of other variables
which may cause issues on some hardware.

## Execute a compute shader

After all of this we are almost done, but we still need to execute our pipeline.
So far we have only recorded what we would like the GPU to do; we have not
actually run the shader program.

To execute our compute shader we need to submit the pipeline to the GPU and
wait for the execution to finish:

```
# Submit to GPU and wait for sync
rd.submit()
rd.sync()
```

```
// Submit to GPU and wait for sync
rd.Submit();
rd.Sync();
```

Ideally, you would not call sync() to synchronize the RenderingDevice right
away as it will cause the CPU to wait for the GPU to finish working. In our
example, we synchronize right away because we want our data available for reading
right away. In general, you will want to wait at least 2 or 3 frames before
synchronizing so that the GPU is able to run in parallel with the CPU.

Warning

Long computations can cause Windows graphics drivers to "crash" due to
TDR being triggered by Windows.
This is a mechanism that reinitializes the graphics driver after a certain
amount of time has passed without any activity from the graphics driver
(usually 5 to 10 seconds).

Depending on the duration your compute shader takes to execute, you may need
to split it into multiple dispatches to reduce the time each dispatch takes
and reduce the chances of triggering a TDR. Given TDR is time-dependent,
slower GPUs may be more prone to TDRs when running a given compute shader
compared to a faster GPU.

## Retrieving results

You may have noticed that, in the example shader, we modified the contents of the
storage buffer. In other words, the shader read from our array and stored the data
in the same array again so our results are already there. Let's retrieve
the data and print the results to our console.

```
# Read back the data from the buffer
var output_bytes := rd.buffer_get_data(buffer)
var output := output_bytes.to_float32_array()
print("Input: ", input)
print("Output: ", output)
```

```
// Read back the data from the buffers
var outputBytes = rd.BufferGetData(buffer);
var output = new float[input.Length];
Buffer.BlockCopy(outputBytes, 0, output, 0, outputBytes.Length);
GD.Print("Input: ", string.Join(", ", input));
GD.Print("Output: ", string.Join(", ", output));
```

## Freeing memory

The buffer, pipeline, and uniform_set variables we've been using are
each an RID. Because RenderingDevice is meant to be a lower-level
API, RIDs aren't freed automatically. This means that once you're done using
buffer or any other RID, you are responsible for freeing its memory
manually using the RenderingDevice's
free_rid() method.

With that, you have everything you need to get started working with compute
shaders.

See also

The demo projects repository contains a
Compute Shader Heightmap demo [https://github.com/godotengine/godot-demo-projects/tree/master/compute/heightmap]
This project performs heightmap image generation on the CPU and
GPU separately, which lets you compare how a similar algorithm can be
implemented in two different ways (with the GPU implementation being faster
in most cases).
# Screen-reading shaders

## Introduction

It is often desired to make a shader that reads from the same
screen to which it's writing. 3D APIs, such as OpenGL or DirectX, make this very
difficult because of internal hardware limitations. GPUs are extremely
parallel, so reading and writing causes all sorts of cache and coherency
problems. As a result, not even the most modern hardware supports this
properly.

The workaround is to make a copy of the screen, or a part of the screen,
to a back-buffer and then read from it while drawing. Godot provides a
few tools that make this process easy.

## Screen texture

Godot Shading language has a special texture to access the already
rendered contents of the screen. It is used by specifying a hint when declaring
a sampler2D uniform: hint_screen_texture. A special built-in varying
SCREEN_UV can be used to obtain the UV relative to the screen for the current
fragment. As a result, this canvas_item fragment shader results in an invisible
object, because it only shows what lies behind:

```glsl
shader_type canvas_item;
uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
void fragment() {
    COLOR = textureLod(screen_texture, SCREEN_UV, 0.0);
}
```

textureLod is used here as we only want to read from the bottom mipmap. If
you want to read from a blurred version of the texture instead, you can increase
the third argument to textureLod and change the hint filter_nearest to
filter_nearest_mipmap (or any other filter with mipmaps enabled). If using a
filter with mipmaps, Godot will automatically calculate the blurred texture for
you.

Warning

If the filter mode is not changed to a filter mode that contains mipmap in its name,
textureLod with an LOD parameter greater than 0.0 will have the same appearance
as with the 0.0 LOD parameter.

## Screen texture example

The screen texture can be used for many things. There is a
special demo for Screen Space Shaders, that you can download to see
and learn. One example is a simple shader to adjust brightness, contrast
and saturation:

```glsl
shader_type canvas_item;
uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
uniform float brightness = 1.0;
uniform float contrast = 1.0;
uniform float saturation = 1.0;
void fragment() {
    vec3 c = textureLod(screen_texture, SCREEN_UV, 0.0).rgb;
    c.rgb = mix(vec3(0.0), c.rgb, brightness);
    c.rgb = mix(vec3(0.5), c.rgb, contrast);
    c.rgb = mix(vec3(dot(vec3(1.0), c.rgb) * 0.33333), c.rgb, saturation);
    COLOR.rgb = c;
}
```

## Behind the scenes

While this seems magical, it's not. In 2D, when hint_screen_texture is first
found in a node that is about to be drawn, Godot does a full-screen copy to a
back-buffer. Subsequent nodes that use it in shaders will not have the screen
copied for them, because this ends up being inefficient. In 3D, the screen is
copied after the opaque geometry pass, but before the transparent geometry pass,
so transparent objects will not be captured in the screen texture.

As a result, in 2D, if shaders that use hint_screen_texture overlap, the
second one will not use the result of the first one, resulting in unexpected
visuals:

![../../_images/texscreen_demo1.png](../../_images/texscreen_demo1.png)

In the above image, the second sphere (top right) is using the same source for
the screen texture as the first one below, so the first one "disappears", or is
not visible.

In 2D, this can be corrected via the BackBufferCopy
node, which can be instantiated between both spheres. BackBufferCopy can work by
either specifying a screen region or the whole screen:

![../../_images/texscreen_bbc.png](../../_images/texscreen_bbc.png)

With correct back-buffer copying, the two spheres blend correctly:

![../../_images/texscreen_demo2.png](../../_images/texscreen_demo2.png)

Warning

In 3D, materials that use hint_screen_texture are considered transparent themselves and
will not appear in the resulting screen texture of other materials.
If you plan to instance a scene that uses a material with hint_screen_texture,
you will need to use a BackBufferCopy node.

In 3D, there is less flexibility to solve this particular issue because the
screen texture is only captured once. Be careful when using the screen texture
in 3D as it won't capture transparent objects and may capture some opaque
objects that are in front of the object using the screen texture.

You can reproduce the back-buffer logic in 3D by creating a Viewport
with a camera in the same position as your object, and then use the
Viewport's texture instead of the screen texture.

## Back-buffer logic

So, to make it clearer, here's how the backbuffer copying logic works in 2D in
Godot:

- If a node uses hint_screen_texture, the entire screen is copied to the
back buffer before drawing that node. This only happens the first
time; subsequent nodes do not trigger this.
- If a BackBufferCopy node was processed before the situation in the point
above (even if hint_screen_texture was not used), the behavior described
in the point above does not happen. In other words, automatic copying of the
entire screen only happens if hint_screen_texture is used in a node for
the first time and no BackBufferCopy node (not disabled) was found before in
tree-order.
- BackBufferCopy can copy either the entire screen or a region. If set to only
a region (not the whole screen) and your shader uses pixels not in the region
copied, the result of that read is undefined (most likely garbage from
previous frames). In other words, it's possible to use BackBufferCopy to copy
back a region of the screen and then read the screen texture from a different
region. Avoid this behavior!

## Depth texture

For 3D shaders, it's also possible to access the screen depth buffer. For this,
the hint_depth_texture hint is used. This texture is not linear; it must be
converted using the inverse projection matrix.

The following code retrieves the 3D position below the pixel being drawn:

```glsl
uniform sampler2D depth_texture : hint_depth_texture, repeat_disable, filter_nearest;
void fragment() {
    float depth = textureLod(depth_texture, SCREEN_UV, 0.0).r;
    vec4 upos = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, depth, 1.0);
    vec3 pixel_position = upos.xyz / upos.w;
}
```

## Normal-roughness texture

Note

Normal-roughness texture is only supported in the Forward+ rendering method,
not Mobile or Compatibility.

Similarly, the normal-roughness texture can be used to read the normals and
roughness of objects rendered in the depth prepass. The normal is stored in the
.xyz channels (mapped to the 0-1 range) while the roughness is stored in the
.w channel.

```glsl
uniform sampler2D normal_roughness_texture : hint_normal_roughness_texture, repeat_disable, filter_nearest;
void fragment() {
    float screen_roughness = texture(normal_roughness_texture, SCREEN_UV).w;
    vec3 screen_normal = texture(normal_roughness_texture, SCREEN_UV).xyz;
    screen_normal = screen_normal * 2.0 - 1.0;
```

## Redefining screen textures

The screen texture hints (hint_screen_texture, hint_depth_texture, and
hint_normal_roughness_texture) can be used with multiple uniforms. For
example, you may want to read from the texture multiple times with a different
repeat flag or filter flag.

The following example shows a shader that reads the screen space normal with
linear filtering, but reads the screen space roughness using nearest neighbor
filtering.

```glsl
uniform sampler2D normal_roughness_texture : hint_normal_roughness_texture, repeat_disable, filter_nearest;
uniform sampler2D normal_roughness_texture2 : hint_normal_roughness_texture, repeat_enable, filter_linear;
void fragment() {
    float screen_roughness = texture(normal_roughness_texture, SCREEN_UV).w;
    vec3 screen_normal = texture(normal_roughness_texture2, SCREEN_UV).xyz;
    screen_normal = screen_normal * 2.0 - 1.0;
```
# Converting GLSL to Godot shaders

This document explains the differences between Godot's shading language and GLSL
and gives practical advice on how to migrate shaders from other sources, such as
Shadertoy and The Book of Shaders, into Godot shaders.

For detailed information on Godot's shading language, please refer to the
Shading Language reference.

## GLSL

Godot uses a shading language based on GLSL with the addition of a few
quality-of-life features. Accordingly, most features available in GLSL are
available in Godot's shading language.

### Shader programs

In GLSL, each shader uses a separate program. You have one program for the
vertex shader and one for the fragment shader. In Godot, you have a single
shader that contains a vertex and/or a fragment function. If you only
choose to write one, Godot will supply the other.

Godot allows uniform variables and functions to be shared by defining the
fragment and vertex shaders in one file. In GLSL, the vertex and fragment
programs cannot share variables except when varyings are used.

### Vertex attributes

In GLSL, you can pass in per-vertex information using attributes and have the
flexibility to pass in as much or as little as you want. In Godot, you have a
set number of input attributes, including VERTEX (position), COLOR,
UV, UV2, NORMAL. Each shaders' page in the shader reference section
of the documentation comes with a complete list of its vertex attributes.

### gl_Position

gl_Position receives the final position of a vertex specified in the vertex
shader. It is specified by the user in clip space. Typically, in GLSL, the model
space vertex position is passed in using a vertex attribute called position
and you handle the conversion from model space to clip space manually.

In Godot, VERTEX specifies the vertex position in model space at the
beginning of the vertex function. Godot also handles the final conversion to
clip space after the user-defined vertex function is run. If you want to
skip the conversion from model to view space, you can set the render_mode to
skip_vertex_transform. If you want to skip all transforms, set
render_mode to skip_vertex_transform and set the PROJECTION_MATRIX
to mat4(1.0) in order to nullify the final transform from view space to clip
space.

### Varyings

Varyings are a type of variable that can be passed from the vertex shader to the
fragment shader. In modern GLSL (3.0 and up), varyings are defined with the
in and out keywords. A variable going out of the vertex shader is
defined with out in the vertex shader and in inside the fragment shader.

### Main

In GLSL, each shader program looks like a self-contained C-style program.
Accordingly, the main entry point is main. If you are copying a vertex
shader, rename main to vertex and if you are copying a fragment shader,
rename main to fragment.

### Macros

The Godot shader preprocessor supports the following macros:

- #define / #undef
- #if, #elif, #else, #endif, defined(), #ifdef, #ifndef
- #include (only .gdshaderinc files and with a maximum depth of 25)
- #pragma disable_preprocessor, which disables preprocessing for the rest of the file

### Variables

GLSL has many built-in variables that are hard-coded. These variables are not
uniforms, so they are not editable from the main program.

Variable | Type | Equivalent | Description
gl_FragColor | out vec4 | COLOR | Output color for each pixel.
gl_FragCoord | vec4 | FRAGCOORD | For full screen quads. For smaller quads, use UV.
gl_Position | vec4 | VERTEX | Position of Vertex, output from Vertex Shader.
gl_PointSize | float | POINT_SIZE | Size of Point primitive.
gl_PointCoord | vec2 | POINT_COORD | Position on point when drawing Point primitives.
gl_FrontFacing | bool | FRONT_FACING | True if front face of primitive.

### Coordinates

gl_FragCoord in GLSL and FRAGCOORD in the Godot shading language use the
same coordinate system. If using UV in Godot, the y-coordinate will be flipped
upside down.

### Precision

In GLSL, you can define the precision of a given type (float or int) at the top
of the shader with the precision keyword. In Godot, you can set the
precision of individual variables as you need by placing precision qualifiers
lowp, mediump, and highp before the type when defining the variable.
For more information, see the Shading Language
reference.

## Shadertoy

Shadertoy [https://www.shadertoy.com/results?query=&sort=popular&from=10&num=4]
is a website that makes it easy to write fragment shaders and
create pure magic [https://www.shadertoy.com/view/4tjGRh].

Shadertoy does not give the user full control over the shader. It handles all
the input and uniforms and only lets the user write the fragment shader.

### Types

Shadertoy uses the webgl spec, so it runs a slightly different version of GLSL.
However, it still has the regular types, including constants and macros.

### mainImage

The main point of entry to a Shadertoy shader is the mainImage function.
mainImage has two parameters, fragColor and fragCoord, which
correspond to COLOR and FRAGCOORD in Godot, respectively. These
parameters are handled automatically in Godot, so you do not need to include
them as parameters yourself. Anything in the mainImage function should be
copied into the fragment function when porting to Godot.

### Variables

In order to make writing fragment shaders straightforward and easy, Shadertoy
handles passing a lot of helpful information from the main program into the
fragment shader for you. A few of these have no equivalents in Godot because
Godot has chosen not to make them available by default. This is okay because
Godot gives you the ability to make your own uniforms. For variables whose
equivalents are listed as "Provide with Uniform", users are responsible for
creating that uniform themselves. The description gives the reader a hint about
what they can pass in as a substitute.

Variable | Type | Equivalent | Description
fragColor | out vec4 | COLOR | Output color for each pixel.
fragCoord | vec2 | FRAGCOORD.xy | For full screen quads. For smaller quads, use UV.
iResolution | vec3 | 1.0 / SCREEN_PIXEL_SIZE | Can also pass in manually.
iTime | float | TIME | Time since shader started.
iTimeDelta | float | Provide with Uniform | Time to render previous frame.
iFrame | float | Provide with Uniform | Frame number.
iChannelTime[4] | float | Provide with Uniform | Time since that particular texture started.
iMouse | vec4 | Provide with Uniform | Mouse position in pixel coordinates.
iDate | vec4 | Provide with Uniform | Current date, expressed in seconds.
iChannelResolution[4] | vec3 | 1.0 / TEXTURE_PIXEL_SIZE | Resolution of particular texture.
iChanneli | Sampler2D | TEXTURE | Godot provides only one built-in; user can make more.

### Coordinates

fragCoord behaves the same as gl_FragCoord in GLSL and FRAGCOORD in Godot.

## The Book of Shaders

Similar to Shadertoy, The Book of Shaders [https://thebookofshaders.com]
provides access to a fragment shader in the web browser, with which the user may
interact. The user is restricted to writing fragment shader code with a set list
of uniforms passed in and with no ability to add additional uniforms.

For further help on porting shaders to various frameworks generally, The Book of
Shaders provides a page [https://thebookofshaders.com/04] on running shaders
in various frameworks.

### Types

The Book of Shaders uses the webgl spec, so it runs a slightly different version
of GLSL. However, it still has the regular types, including constants and
macros.

### Main

The entry point for a Book of Shaders fragment shader is main, just like in
GLSL. Everything written in a Book of Shaders main function should be copied
into Godot's fragment function.

### Variables

The Book of Shaders sticks closer to plain GLSL than Shadertoy does. It also
implements fewer uniforms than Shadertoy.

Variable | Type | Equivalent | Description
gl_FragColor | out vec4 | COLOR | Output color for each pixel.
gl_FragCoord | vec4 | FRAGCOORD | For full screen quads. For smaller quads, use UV.
u_resolution | vec2 | 1.0 / SCREEN_PIXEL_SIZE | Can also pass in manually.
u_time | float | TIME | Time since shader started.
u_mouse | vec2 | Provide with Uniform | Mouse position in pixel coordinates.

### Coordinates

The Book of Shaders uses the same coordinate system as
GLSL.
# Shaders style guide

This style guide lists conventions to write elegant shaders. The goal is to
encourage writing clean, readable code and promote consistency across projects,
discussions, and tutorials. Hopefully, this will also support the development of
auto-formatting tools.

Since the Godot shader language is close to C-style languages and GLSL, this
guide is inspired by Godot's own GLSL formatting. You can view examples of
GLSL files in Godot's source code
here [https://github.com/godotengine/godot/blob/master/drivers/gles3/shaders/].

Style guides aren't meant as hard rulebooks. At times, you may not be able to
apply some of the guidelines below. When that happens, use your best judgment,
and ask fellow developers for insights.

In general, keeping your code consistent in your projects and within your team is
more important than following this guide to a tee.

Note

Godot's built-in shader editor uses a lot of these conventions
by default. Let it help you.

Here is a complete shader example based on these guidelines:

```glsl
shader_type canvas_item;
// Screen-space shader to adjust a 2D scene's brightness, contrast
// and saturation. Taken from
// https://github.com/godotengine/godot-demo-projects/blob/master/2d/screen_space_shaders/shaders/BCS.gdshader
uniform sampler2D screen_texture : hint_screen_texture, filter_linear_mipmap;
uniform float brightness = 0.8;
uniform float contrast = 1.5;
uniform float saturation = 1.8;
void fragment() {
    vec3 c = textureLod(screen_texture, SCREEN_UV, 0.0).rgb;
    c.rgb = mix(vec3(0.0), c.rgb, brightness);
    c.rgb = mix(vec3(0.5), c.rgb, contrast);
    c.rgb = mix(vec3(dot(vec3(1.0), c.rgb) * 0.33333), c.rgb, saturation);
    COLOR.rgb = c;
}
```

## Formatting

### Encoding and special characters

- Use line feed (LF) characters to break lines, not CRLF or CR. (editor default)
- Use one line feed character at the end of each file. (editor default)
- Use UTF-8 encoding without a byte order mark [https://en.wikipedia.org/wiki/Byte_order_mark]. (editor default)
- Use Tabs instead of spaces for indentation. (editor default)

### Indentation

Each indent level should be one tab greater than the block containing it.

Good:

```glsl
void fragment() {
    COLOR = vec3(1.0, 1.0, 1.0);
}
```

Bad:

```glsl
void fragment() {
        COLOR = vec3(1.0, 1.0, 1.0);
}
```

Use 2 indent levels to distinguish continuation lines from
regular code blocks.

Good:

```glsl
vec2 st = vec2(
        atan(NORMAL.x, NORMAL.z),
        acos(NORMAL.y));
```

Bad:

```glsl
vec2 st = vec2(
    atan(NORMAL.x, NORMAL.z),
    acos(NORMAL.y));
```

### Line breaks and blank lines

For a general indentation rule, follow
the "1TBS Style" [https://en.wikipedia.org/wiki/Indentation_style#Variant:_1TBS_(OTBS)]
which recommends placing the brace associated with a control statement on the
same line. Always use braces for statements, even if they only span one line.
This makes them easier to refactor and avoids mistakes when adding more lines to
an if statement or similar.

Good:

```glsl
void fragment() {
    if (true) {
        // ...
    }
}
```

Bad:

```glsl
void fragment()
{
    if (true)
        // ...
}
```

### Blank lines

Surround function definitions with one (and only one) blank line:

```glsl
void do_something() {
    // ...
}
void fragment() {
    // ...
}
```

Use one (and only one) blank line inside functions to separate logical sections.

### Line length

Keep individual lines of code under 100 characters.

If you can, try to keep lines under 80 characters. This helps to read the code
on small displays and with two shaders opened side-by-side in an external text
editor. For example, when looking at a differential revision.

### One statement per line

Never combine multiple statements on a single line.

Good:

```glsl
void fragment() {
    ALBEDO = vec3(1.0);
    EMISSION = vec3(1.0);
}
```

Bad:

```glsl
void fragment() {
    ALBEDO = vec3(1.0); EMISSION = vec3(1.0);
}
```

The only exception to that rule is the ternary operator:

```glsl
void fragment() {
     bool should_be_white = true;
     ALBEDO = should_be_white ? vec3(1.0) : vec3(0.0);
 }
```

### Comment spacing

Regular comments should start with a space, but not code that you comment out.
This helps differentiate text comments from disabled code.

Good:

```glsl
// This is a comment.
//return;
```

Bad:

```glsl
//This is a comment.
// return;
```

Don't use multiline comment syntax if your comment can fit on a single line:

```glsl
/* This is another comment. */
```

Note

In the shader editor, to make the selected code a comment (or uncomment it),
press Ctrl + K. This feature adds or removes // at the start of
the selected lines.

### Documentation comments

Use the following format for documentation comments above uniforms, with two
leading asterisks (/**) and follow-up asterisks on every line:

```glsl
/**
 * This is a documentation comment.
 * These lines will appear in the inspector when hovering the shader parameter
 * named "Something".
 * You can use [b]BBCode[/b] [i]formatting[/i] in the comment.
 */
uniform int something = 1;
```

These comments will appear when hovering a property in the inspector. If you
don't wish the comment to be visible in the inspector, use the standard comment
syntax instead (// ... or /* ... */ with only one leading asterisk).

### Whitespace

Always use one space around operators and after commas. Also, avoid extraneous spaces
in function calls.

Good:

```glsl
COLOR.r = 5.0;
COLOR.r = COLOR.g + 0.1;
COLOR.b = some_function(1.0, 2.0);
```

Bad:

```glsl
COLOR.r=5.0;
COLOR.r = COLOR.g+0.1;
COLOR.b = some_function (1.0,2.0);
```

Don't use spaces to align expressions vertically:

```glsl
ALBEDO.r   = 1.0;
EMISSION.r = 1.0;
```

### Floating-point numbers

Always specify at least one digit for both the integer and fractional part. This
makes it easier to distinguish floating-point numbers from integers, as well as
distinguishing numbers greater than 1 from those lower than 1.

Good:

```glsl
void fragment() {
    ALBEDO.rgb = vec3(5.0, 0.1, 0.2);
}
```

Bad:

```glsl
void fragment() {
    ALBEDO.rgb = vec3(5., .1, .2);
}
```

## Accessing vector members

Use r, g, b, and a when accessing a vector's members if it
contains a color. If the vector contains anything else than a color, use x,
y, z, and w. This allows those reading your code to better
understand what the underlying data represents.

Good:

```glsl
COLOR.rgb = vec3(5.0, 0.1, 0.2);
```

Bad:

```glsl
COLOR.xyz = vec3(5.0, 0.1, 0.2);
```

## Naming conventions

These naming conventions follow the Godot Engine style. Breaking these will make
your code clash with the built-in naming conventions, leading to inconsistent
code.

### Functions and variables

Use snake_case to name functions and variables:

```glsl
void some_function() {
     float some_variable = 0.5;
}
```

### Constants

Write constants with CONSTANT_CASE, that is to say in all caps with an
underscore (_) to separate words:

```glsl
const float GOLDEN_RATIO = 1.618;
```

### Preprocessor directives

Shader preprocessor directives should be written in CONSTANT__CASE.
Directives should be written without any indentation before them, even if
nested within a function.

To preserve the natural flow of indentation when shader errors are printed to
the console, extra indentation should not be added within #if,
#ifdef or #ifndef blocks:

Good:

```glsl
#define HEIGHTMAP_ENABLED
void fragment() {
    vec2 position = vec2(1.0, 2.0);
#ifdef HEIGHTMAP_ENABLED
    sample_heightmap(position);
#endif
}
```

Bad:

```glsl
#define heightmap_enabled
void fragment() {
    vec2 position = vec2(1.0, 2.0);
    #ifdef heightmap_enabled
        sample_heightmap(position);
    #endif
}
```

## Applying formatting automatically

To automatically format shader files, you can use
clang-format [https://clang.llvm.org/docs/ClangFormat.html] on one or several
.gdshader files, as the syntax is close enough to a C-style language.

However, the default style in clang-format doesn't follow this style guide,
so you need to save this file as .clang-format in your project's root folder:

```yaml
BasedOnStyle: LLVM
AlignAfterOpenBracket: DontAlign
AlignOperands: DontAlign
AlignTrailingComments:
  Kind: Never
  OverEmptyLines: 0
AllowAllParametersOfDeclarationOnNextLine: false
AllowShortFunctionsOnASingleLine: Inline
BreakConstructorInitializers: AfterColon
ColumnLimit: 0
ContinuationIndentWidth: 8
IndentCaseLabels: true
IndentWidth: 4
InsertBraces: true
KeepEmptyLinesAtTheStartOfBlocks: false
RemoveSemicolon: true
SpacesInLineCommentPrefix:
  Minimum: 0 # We want a minimum of 1 for comments, but allow 0 for disabled code.
  Maximum: -1
TabWidth: 4
UseTab: Always
```

While in the project root, you can then call clang-format -i path/to/shader.gdshader
in a terminal to format a single shader file, or clang-format -i path/to/folder/*.gdshader
to format all shaders in a folder.

## Code order

We suggest to organize shader code this way:

```glsl
01. shader type declaration
02. render mode declaration
03. // docstring
04. uniforms
05. constants
06. varyings
07. other functions
08. vertex() function
09. fragment() function
10. light() function
```

We optimized the order to make it easy to read the code from top to bottom, to
help developers reading the code for the first time understand how it works, and
to avoid errors linked to the order of variable declarations.

This code order follows two rules of thumb:

1. Metadata and properties first, followed by methods.
2. "Public" comes before "private". In a shader language's context, "public"
refers to what's easily adjustable by the user (uniforms).

### Local variables

Declare local variables as close as possible to their first use. This makes it
easier to follow the code, without having to scroll too much to find where the
variable was declared.
# Using a SubViewport as a texture

## Introduction

This tutorial will introduce you to using the SubViewport as a
texture that can be applied to 3D objects. In order to do so, it will walk you through the process
of making a procedural planet like the one below:

![../../_images/planet_example.png](../../_images/planet_example.png)

Note

This tutorial does not cover how to code a dynamic atmosphere like the one this planet has.

This tutorial assumes you are familiar with how to set up a basic scene including:
a Camera3D, a light source, a
MeshInstance3D with a Primitive Mesh,
and applying a StandardMaterial3D to the mesh. The focus will be on using
the SubViewport to dynamically create textures that can be applied to the mesh.

In this tutorial, we'll cover the following topics:

- How to use a SubViewport as a render texture
- Mapping a texture to a sphere with equirectangular mapping
- Fragment shader techniques for procedural planets
- Setting a Roughness map from a Viewport Texture

## Setting up the scene

Create a new scene and add the following nodes exactly as shown below.

![../../_images/viewport_texture_node_tree.png](../../_images/viewport_texture_node_tree.png)

Go into the the MeshInstance3D and make the mesh a SphereMesh

## Setting up the SubViewport

Click on the SubViewport node and set its size to (1024, 512). The
SubViewport can actually be any size so long as the width is double the
height. The width needs to be double the height so that the image will accurately map onto the
sphere, as we will be using equirectangular projection, but more on that later.

Next disable 3D. We will be using a ColorRect to render the surface, so
we don't need 3D either.

![../../_images/planet_new_viewport.png](../../_images/planet_new_viewport.png)

Select the ColorRect and in the inspector set the anchors preset to Full Rect.
This will ensure that the ColorRect takes up the entire SubViewport.

![../../_images/planet_new_colorrect.png](../../_images/planet_new_colorrect.png)

Next, we add a Shader Material to the ColorRect (ColorRect > CanvasItem > Material > Material > New ShaderMaterial).

Note

Basic familiarity with shading is recommended for this tutorial. However, even if you are new
to shaders, all the code will be provided, so you should have no problem following along.

Click the dropdown menu button for the shader material and click / Edit. From here go to Shader > New Shader.
give it a name and click "Create". click the shader in the inspector to open the shader editor. Delete the default code
and add the following:

```glsl
shader_type canvas_item;
void fragment() {
    COLOR = vec4(UV.x, UV.y, 0.5, 1.0);
}
```

save the shader code, you'll see in the inspector that the above code renders a gradient like the one below.

![../../_images/planet_gradient.png](../../_images/planet_gradient.png)

Now we have the basics of a SubViewport that we render to and we have a unique image that we can
apply to the sphere.

## Applying the texture

Now go into the MeshInstance3D and add a StandardMaterial3D
to it. No need for a special Shader Material (although that would be a good idea
for more advanced effects, like the atmosphere in the example above).

MeshInstance3D > GeometryInstance > Geometry > Material Override > New StandardMaterial3D

Then click the dropdown for the StandardMaterial3D and click "Edit"

Go to the "Resource" section and check the Local to scene box. Then, go to the "Albedo" section
and click beside the "Texture" property to add an Albedo Texture. Here we will apply the texture we made.
Choose "New ViewportTexture"

![../../_images/planet_new_viewport_texture.png](../../_images/planet_new_viewport_texture.png)

Click on the ViewportTexture you just created in the inspector, then click "Assign".
Then, from the menu that pops up, select the Viewport that we rendered to earlier.

![../../_images/planet_pick_viewport_texture.png](../../_images/planet_pick_viewport_texture.png)

Your sphere should now be colored in with the colors we rendered to the Viewport.

![../../_images/planet_seam.png](../../_images/planet_seam.png)

Notice the ugly seam that forms where the texture wraps around? This is because we are picking
a color based on UV coordinates and UV coordinates do not wrap around the texture. This is a classic
problem in 2D map projection. Game developers often have a 2-dimensional map they want to project
onto a sphere, but when it wraps around, it has large seams. There is an elegant workaround for this
problem that we will illustrate in the next section.

## Making the planet texture

So now, when we render to our SubViewport, it appears magically on the sphere. But there is an ugly
seam created by our texture coordinates. So how do we get a range of coordinates that wrap around
the sphere in a nice way? One solution is to use a function that repeats on the domain of our texture.
sin and cos are two such functions. Let's apply them to the texture and see what happens. Replace the
existing color code in the shader with the following:

```glsl
COLOR.xyz = vec3(sin(UV.x * 3.14159 * 4.0) * cos(UV.y * 3.14159 * 4.0) * 0.5 + 0.5);
```

![../../_images/planet_sincos.png](../../_images/planet_sincos.png)

Not too bad. If you look around, you can see that the seam has now disappeared, but in its place, we
have pinching at the poles. This pinching is due to the way Godot maps textures to spheres in its
StandardMaterial3D. It uses a projection technique called equirectangular
projection, which translates a spherical map onto a 2D plane.

Note

If you are interested in a little extra information on the technique, we will be converting from
spherical coordinates into Cartesian coordinates. Spherical coordinates map the longitude and
latitude of the sphere, while Cartesian coordinates are, for all intents and purposes, a
vector from the center of the sphere to the point.

For each pixel, we will calculate its 3D position on the sphere. From that, we will use
3D noise to determine a color value. By calculating the noise in 3D, we solve the problem
of the pinching at the poles. To understand why, picture the noise being calculated across the
surface of the sphere instead of across the 2D plane. When you calculate across the
surface of the sphere, you never hit an edge, and hence you never create a seam or
a pinch point on the pole. The following code converts the UVs into Cartesian
coordinates.

```glsl
float theta = UV.y * 3.14159;
float phi = UV.x * 3.14159 * 2.0;
vec3 unit = vec3(0.0, 0.0, 0.0);
unit.x = sin(phi) * sin(theta);
unit.y = cos(theta) * -1.0;
unit.z = cos(phi) * sin(theta);
unit = normalize(unit);
```

And if we use unit as an output COLOR value, we get:

![../../_images/planet_normals.png](../../_images/planet_normals.png)

Now that we can calculate the 3D position of the surface of the sphere, we can use 3D noise
to make the planet. We will be using this noise function directly from a Shadertoy [https://www.shadertoy.com/view/Xsl3Dl]:

```glsl
vec3 hash(vec3 p) {
    p = vec3(dot(p, vec3(127.1, 311.7, 74.7)),
             dot(p, vec3(269.5, 183.3, 246.1)),
             dot(p, vec3(113.5, 271.9, 124.6)));
    return -1.0 + 2.0 * fract(sin(p) * 43758.5453123);
}
float noise(vec3 p) {
  vec3 i = floor(p);
  vec3 f = fract(p);
  vec3 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(mix(dot(hash(i + vec3(0.0, 0.0, 0.0)), f - vec3(0.0, 0.0, 0.0)),
                     dot(hash(i + vec3(1.0, 0.0, 0.0)), f - vec3(1.0, 0.0, 0.0)), u.x),
                 mix(dot(hash(i + vec3(0.0, 1.0, 0.0)), f - vec3(0.0, 1.0, 0.0)),
                     dot(hash(i + vec3(1.0, 1.0, 0.0)), f - vec3(1.0, 1.0, 0.0)), u.x), u.y),
             mix(mix(dot(hash(i + vec3(0.0, 0.0, 1.0)), f - vec3(0.0, 0.0, 1.0)),
                     dot(hash(i + vec3(1.0, 0.0, 1.0)), f - vec3(1.0, 0.0, 1.0)), u.x),
                 mix(dot(hash(i + vec3(0.0, 1.0, 1.0)), f - vec3(0.0, 1.0, 1.0)),
                     dot(hash(i + vec3(1.0, 1.0, 1.0)), f - vec3(1.0, 1.0, 1.0)), u.x), u.y), u.z );
}
```

Note

All credit goes to the author, Inigo Quilez. It is published under the MIT licence.

Now to use noise, add the following to the    fragment function:

```glsl
float n = noise(unit * 5.0);
COLOR.xyz = vec3(n * 0.5 + 0.5);
```

![../../_images/planet_noise.png](../../_images/planet_noise.png)

Note

In order to highlight the texture, we set the material to unshaded.

You can see now that the noise indeed wraps seamlessly around the sphere. Although this
looks nothing like the planet you were promised. So let's move onto something more colorful.

## Coloring the planet

Now to make the planet colors. While there are many ways to do this, for now, we will stick
with a gradient between water and land.

To make a gradient in GLSL, we use the mix function. mix takes two values to interpolate
between and a third argument to choose how much to interpolate between them; in essence,
it mixes the two values together. In other APIs, this function is often called lerp.
However, lerp is typically reserved for mixing two floats together; mix can take any
values whether it be floats or vector types.

```glsl
COLOR.xyz = mix(vec3(0.05, 0.3, 0.5), vec3(0.9, 0.4, 0.1), n * 0.5 + 0.5);
```

The first color is blue for the ocean. The second color is a kind of reddish color (because
all alien planets need red terrain). And finally, they are mixed together by n * 0.5 + 0.5.
n smoothly varies between -1 and 1. So we map it into the 0-1 range that mix expects.
Now you can see that the colors change between blue and red.

![../../_images/planet_noise_color.png](../../_images/planet_noise_color.png)

That is a little more blurry than we want. Planets typically have a relatively clear separation between
land and sea. In order to do that, we will change the last term to smoothstep(-0.1, 0.0, n).
And thus the whole line becomes:

```glsl
COLOR.xyz = mix(vec3(0.05, 0.3, 0.5), vec3(0.9, 0.4, 0.1), smoothstep(-0.1, 0.0, n));
```

What smoothstep does is return 0 if the third argument is below the first and 1 if the
third argument is larger than the second and smoothly blends between 0 and 1 if the third number
is between the first and the second. So in this line, smoothstep returns 0 whenever n is less than -0.1
and it returns 1 whenever n is above 0.

![../../_images/planet_noise_smooth.png](../../_images/planet_noise_smooth.png)

One more thing to make this a little more planet-y. The land shouldn't be so blobby; let's make the edges
a little rougher. A trick that is often used in shaders to make rough looking terrain with noise is
to layer levels of noise over one another at various frequencies. We use one layer to make the
overall blobby structure of the continents. Then another layer breaks up the edges a bit, and then
another, and so on. What we will do is calculate n with four lines of shader code
instead of just one. n becomes:

```glsl
float n = noise(unit * 5.0) * 0.5;
n += noise(unit * 10.0) * 0.25;
n += noise(unit * 20.0) * 0.125;
n += noise(unit * 40.0) * 0.0625;
```

And now the planet looks like:

![../../_images/planet_noise_fbm.png](../../_images/planet_noise_fbm.png)

## Making an ocean

One final thing to make this look more like a planet. The ocean and the land reflect light differently.
So we want the ocean to shine a little more than the land. We can do this by passing a fourth value
into the alpha channel of our output COLOR and using it as a Roughness map.

```glsl
COLOR.a = 0.3 + 0.7 * smoothstep(-0.1, 0.0, n);
```

This line returns 0.3 for water and 1.0 for land. This means that the land is going to be quite
rough, while the water will be quite smooth.

And then, in the material, under the "Metallic" section, make sure Metallic is set to 0 and
Specular is set to 1. The reason for this is the water reflects light really well, but
isn't metallic. These values are not physically accurate, but they are good enough for this demo.

Next, under the "Roughness" section set the roughness texture to a
Viewport Texture pointing to our planet texture SubViewport.
Finally, set the Texture Channel to Alpha. This instructs the renderer to use the alpha
channel of our output COLOR as the Roughness value.

![../../_images/planet_ocean.png](../../_images/planet_ocean.png)

You'll notice that very little changes except that the planet is no longer reflecting the sky.
This is happening because, by default, when something is rendered with an
alpha value, it gets drawn as a transparent object over the background. And since the default background
of the SubViewport is opaque, the alpha channel of the
Viewport Texture is 1, resulting in the planet texture being
drawn with slightly fainter colors and a Roughness value of 1 everywhere. To correct this, we
go into the SubViewport and enable the "Transparent Bg" property. Since we are now
rendering one transparent object on top of another, we want to enable blend_premul_alpha:

```glsl
render_mode blend_premul_alpha;
```

This pre-multiplies the colors by the alpha value and then blends them correctly together. Typically,
when blending one transparent color on top of another, even if the background has an alpha of 0 (as it
does in this case), you end up with weird color bleed issues. Setting blend_premul_alpha fixes that.

Now the planet should look like it is reflecting light on the ocean but not the land. move around the OmniLight3D
in the scene so you can see the effect of the reflections on the ocean.

![../../_images/planet_ocean_reflect.png](../../_images/planet_ocean_reflect.png)

And there you have it. A procedural planet generated using a SubViewport.
# Custom post-processing

## Introduction

Godot provides many post-processing effects out of the box, including Bloom,
DOF, and SSAO, which are described in Environment and post-processing.
However, advanced use cases may require custom effects. This article explains how
to write your own custom effects.

The easiest way to implement a custom post-processing shader is to use Godot's
built-in ability to read from the screen texture. If you're not familiar with
this, you should read the
Screen Reading Shaders Tutorial first.

## Single pass post-processing

Post-processing effects are shaders applied to a frame after Godot has rendered
it. To apply a shader to a frame, create a CanvasLayer, and give it a ColorRect. Assign a
new ShaderMaterial to the newly created
ColorRect, and set the ColorRect's anchor preset to Full Rect:

![Setting the anchor preset to Full Rect on the ColorRect node](../../_images/custom_postprocessing_anchors_preset_full_rect.png)

Setting the anchor preset to Full Rect on the ColorRect node

Your scene tree will look something like this:

![../../_images/post_tree1.png](../../_images/post_tree1.png)

Note

Another more efficient method is to use a BackBufferCopy to copy a region of the screen to a buffer and to
access it in a shader script through a sampler2D using
hint_screen_texture.

Note

As of the time of writing, Godot does not support rendering to multiple
buffers at the same time. Your post-processing shader will not have access
to other render passes and buffers not exposed by Godot (such as depth or
normal/roughness). You only have access to the rendered frame and buffers
exposed by Godot as samplers.

For this demo, we will use this Sprite of a sheep.

![../../_images/post_example1.png](../../_images/post_example1.png)

Assign a new Shader to the ColorRect's
ShaderMaterial. You can access the frame's texture and UV with a
sampler2D using hint_screen_texture and the built-in SCREEN_UV
uniforms.

Copy the following code to your shader. The code below is a hex pixelization
shader by arlez80 [https://bitbucket.org/arlez80/hex-mosaic/src/master/],

```glsl
shader_type canvas_item;
uniform vec2 size = vec2(32.0, 28.0);
// If you intend to read from mipmaps with `textureLod()` LOD values greater than `0.0`,
// use `filter_nearest_mipmap` instead. This shader doesn't require it.
uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
void fragment() {
        vec2 norm_size = size * SCREEN_PIXEL_SIZE;
        bool less_than_half = mod(SCREEN_UV.y / 2.0, norm_size.y) / norm_size.y < 0.5;
        vec2 uv = SCREEN_UV + vec2(norm_size.x * 0.5 * float(less_than_half), 0.0);
        vec2 center_uv = floor(uv / norm_size) * norm_size;
        vec2 norm_uv = mod(uv, norm_size) / norm_size;
        center_uv += mix(vec2(0.0, 0.0),
                         mix(mix(vec2(norm_size.x, -norm_size.y),
                                 vec2(0.0, -norm_size.y),
                                 float(norm_uv.x < 0.5)),
                             mix(vec2(0.0, -norm_size.y),
                                 vec2(-norm_size.x, -norm_size.y),
                                 float(norm_uv.x < 0.5)),
                             float(less_than_half)),
                         float(norm_uv.y < 0.3333333) * float(norm_uv.y / 0.3333333 < (abs(norm_uv.x - 0.5) * 2.0)));
        COLOR = textureLod(screen_texture, center_uv, 0.0);
}
```

The sheep will look something like this:

![../../_images/post_example2.png](../../_images/post_example2.png)

## Multi-pass post-processing

Some post-processing effects like blurs are resource intensive. You can make
them run a lot faster if you break them down in multiple passes. In a multipass
material, each pass takes the result from the previous pass as an input and
processes it.

To produce a multi-pass post-processing shader, you stack CanvasLayer and
ColorRect nodes. In the example above, you use a CanvasLayer object to
render a shader using the frame on the layer below. Apart from the node
structure, the steps are the same as with the single-pass post-processing
shader.

Your scene tree will look something like this:

![../../_images/post_tree2.png](../../_images/post_tree2.png)

As an example, you could write a full screen Gaussian blur effect by attaching
the following pieces of code to each of the ColorRect nodes. The order in
which you apply the shaders depends on the position of the CanvasLayer in
the scene tree, higher means sooner. For this blur shader, the order does not
matter.

```glsl
shader_type canvas_item;
uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
// Blurs the screen in the X-direction.
void fragment() {
    vec3 col = texture(screen_texture, SCREEN_UV).xyz * 0.16;
    col += texture(screen_texture, SCREEN_UV + vec2(SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.15;
    col += texture(screen_texture, SCREEN_UV + vec2(-SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.15;
    col += texture(screen_texture, SCREEN_UV + vec2(2.0 * SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.12;
    col += texture(screen_texture, SCREEN_UV + vec2(2.0 * -SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.12;
    col += texture(screen_texture, SCREEN_UV + vec2(3.0 * SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.09;
    col += texture(screen_texture, SCREEN_UV + vec2(3.0 * -SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.09;
    col += texture(screen_texture, SCREEN_UV + vec2(4.0 * SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.05;
    col += texture(screen_texture, SCREEN_UV + vec2(4.0 * -SCREEN_PIXEL_SIZE.x, 0.0)).xyz * 0.05;
    COLOR.xyz = col;
}
```

```glsl
shader_type canvas_item;
uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
// Blurs the screen in the Y-direction.
void fragment() {
    vec3 col = texture(screen_texture, SCREEN_UV).xyz * 0.16;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, SCREEN_PIXEL_SIZE.y)).xyz * 0.15;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, -SCREEN_PIXEL_SIZE.y)).xyz * 0.15;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, 2.0 * SCREEN_PIXEL_SIZE.y)).xyz * 0.12;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, 2.0 * -SCREEN_PIXEL_SIZE.y)).xyz * 0.12;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, 3.0 * SCREEN_PIXEL_SIZE.y)).xyz * 0.09;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, 3.0 * -SCREEN_PIXEL_SIZE.y)).xyz * 0.09;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, 4.0 * SCREEN_PIXEL_SIZE.y)).xyz * 0.05;
    col += texture(screen_texture, SCREEN_UV + vec2(0.0, 4.0 * -SCREEN_PIXEL_SIZE.y)).xyz * 0.05;
    COLOR.xyz = col;
}
```

Using the above code, you should end up with a full screen blur effect like
below.

![../../_images/post_example3.png](../../_images/post_example3.png)
# Advanced post-processing

## Introduction

This tutorial describes an advanced method for post-processing in Godot.
In particular, it will explain how to write a post-processing shader that
uses the depth buffer. You should already be familiar with post-processing
generally and, in particular, with the methods outlined in the custom post-processing tutorial.

## Full screen quad

One way to make custom post-processing effects is by using a viewport. However,
there are two main drawbacks of using a Viewport:

1. The depth buffer cannot be accessed
2. The effect of the post-processing shader is not visible in the editor

To get around the limitation on using the depth buffer, use a MeshInstance3D
with a QuadMesh primitive. This allows us to use a
shader and to access the depth texture of the scene. Next, use a vertex shader
to make the quad cover the screen at all times so that the post-processing
effect will be applied at all times, including in the editor.

First, create a new MeshInstance3D and set its mesh to a QuadMesh. This creates
a quad centered at position (0, 0, 0) with a width and height of 1. Set
the width and height to 2 and enable Flip Faces. Right now, the quad
occupies a position in world space at the origin. However, we want it to move
with the camera so that it always covers the entire screen. To do this, we will
bypass the coordinate transforms that translate the vertex positions through the
difference coordinate spaces and treat the vertices as if they were already in
clip space.

The vertex shader expects coordinates to be output in clip space, which are coordinates
ranging from -1 at the left and bottom of the screen to 1 at the top and right
of the screen. This is why the QuadMesh needs to have height and width of 2.
Godot handles the transform from model to view space to clip space behind the scenes,
so we need to nullify the effects of Godot's transformations. We do this by setting the
POSITION built-in to our desired position. POSITION bypasses the built-in transformations
and sets the vertex position in clip space directly.

```glsl
shader_type spatial;
// Prevent the quad from being affected by lighting and fog. This also improves performance.
render_mode unshaded, fog_disabled;
void vertex() {
  POSITION = vec4(VERTEX.xy, 1.0, 1.0);
}
```

Note

In versions of Godot earlier than 4.3, this code recommended using POSITION = vec4(VERTEX, 1.0);
which implicitly assumed the clip-space near plane was at 0.0.
That code is now incorrect and will not work in versions 4.3+ as we
use a "reversed-z" depth buffer now where the near plane is at 1.0.

Even with this vertex shader, the quad keeps disappearing. This is due to frustum
culling, which is done on the CPU. Frustum culling uses the camera matrix and the
AABBs of Meshes to determine if the Mesh will be visible before passing it to the GPU.
The CPU has no knowledge of what we are doing with the vertices, so it assumes the
coordinates specified refer to world positions, not clip space positions, which results
in Godot culling the quad when we turn away from the center of the scene. In
order to keep the quad from being culled, there are a few options:

1. Add the QuadMesh as a child to the camera, so the camera is always pointed at it
2. Set the Geometry property extra_cull_margin as large as possible in the QuadMesh

The second option ensures that the quad is visible in the editor, while the first
option guarantees that it will still be visible even if the camera moves outside the cull margin.
You can also use both options.

## Depth texture

To read from the depth texture, we first need to create a texture uniform set to the depth buffer
by using hint_depth_texture.

```glsl
uniform sampler2D depth_texture : hint_depth_texture;
```

Once defined, the depth texture can be read with the texture() function.

```glsl
float depth = texture(depth_texture, SCREEN_UV).x;
```

Note

Similar to accessing the screen texture, accessing the depth texture is only
possible when reading from the current viewport. The depth texture cannot be
accessed from another viewport to which you have rendered.

The values returned by depth_texture are between 1.0 and 0.0 (corresponding to
the near and far plane, respectively, because of using a "reverse-z" depth buffer) and are nonlinear.
When displaying depth directly from the depth_texture, everything will look almost
black unless it is very close due to that nonlinearity. In order to make the depth value align with world or
model coordinates, we need to linearize the value. When we apply the projection matrix to the
vertex position, the z value is made nonlinear, so to linearize it, we multiply it by the
inverse of the projection matrix, which in Godot, is accessible with the variable
INV_PROJECTION_MATRIX.

Firstly, take the screen space coordinates and transform them into normalized device
coordinates (NDC). NDC run -1.0 to 1.0 in x and y directions and
from 0.0 to 1.0 in the z direction when using the Vulkan backend.
Reconstruct the NDC using SCREEN_UV for the x and y axis, and
the depth value for z.

```glsl
void fragment() {
  float depth = texture(depth_texture, SCREEN_UV).x;
  vec3 ndc = vec3(SCREEN_UV * 2.0 - 1.0, depth);
}
```

Note

This tutorial assumes the use of the Forward+ or Mobile renderers, which both
use Vulkan NDCs with a Z-range of [0.0, 1.0]. In contrast, the Compatibility
renderer uses OpenGL NDCs with a Z-range of [-1.0, 1.0]. For the Compatibility
renderer, replace the NDC calculation with this instead:

```glsl
vec3 ndc = vec3(SCREEN_UV, depth) * 2.0 - 1.0;
```

You can also use the CURRENT_RENDERER and RENDERER_COMPATIBILITY
built-in defines for a shader that will work in all renderers:

```glsl
#if CURRENT_RENDERER == RENDERER_COMPATIBILITY
vec3 ndc = vec3(SCREEN_UV, depth) * 2.0 - 1.0;
#else
vec3 ndc = vec3(SCREEN_UV * 2.0 - 1.0, depth);
#endif
```

Convert NDC to view space by multiplying the NDC by INV_PROJECTION_MATRIX.
Recall that view space gives positions relative to the camera, so the z value will give us
the distance to the point.

```glsl
void fragment() {
  ...
  vec4 view = INV_PROJECTION_MATRIX * vec4(ndc, 1.0);
  view.xyz /= view.w;
  float linear_depth = -view.z;
}
```

Because the camera is facing the negative z direction, the position will have a negative z value.
In order to get a usable depth value, we have to negate view.z.

The world position can be constructed from the depth buffer using the following code, using the
INV_VIEW_MATRIX to transform the position from view space into world space.

```glsl
void fragment() {
  ...
  vec4 world = INV_VIEW_MATRIX * INV_PROJECTION_MATRIX * vec4(ndc, 1.0);
  vec3 world_position = world.xyz / world.w;
}
```

## Example shader

Once we add a line to output to ALBEDO, we have a complete shader that looks something like this.
This shader lets you visualize the linear depth or world space coordinates, depending on which
line is commented out.

```glsl
shader_type spatial;
// Prevent the quad from being affected by lighting and fog. This also improves performance.
render_mode unshaded, fog_disabled;
uniform sampler2D depth_texture : hint_depth_texture;
void vertex() {
  POSITION = vec4(VERTEX.xy, 1.0, 1.0);
}
void fragment() {
  float depth = texture(depth_texture, SCREEN_UV).x;
  vec3 ndc = vec3(SCREEN_UV * 2.0 - 1.0, depth);
  vec4 view = INV_PROJECTION_MATRIX * vec4(ndc, 1.0);
  view.xyz /= view.w;
  float linear_depth = -view.z;
  vec4 world = INV_VIEW_MATRIX * INV_PROJECTION_MATRIX * vec4(ndc, 1.0);
  vec3 world_position = world.xyz / world.w;
  // Visualize linear depth
  ALBEDO.rgb = vec3(fract(linear_depth));
  // Visualize world coordinates
  //ALBEDO.rgb = fract(world_position).xyz;
}
```

## An optimization

You can benefit from using a single large triangle rather than using a full
screen quad. The reason for this is explained here [https://michaldrobot.com/2014/04/01/gcn-execution-patterns-in-full-screen-passes].
However, the benefit is quite small and only beneficial when running especially
complex fragment shaders.

Set the Mesh in the MeshInstance3D to an ArrayMesh. An
ArrayMesh is a tool that allows you to easily construct a Mesh from Arrays for
vertices, normals, colors, etc.

Now, attach a script to the MeshInstance3D and use the following code:

```gdscript
extends MeshInstance3D
func _ready():
  # Create a single triangle out of vertices:
  var verts = PackedVector3Array()
  verts.append(Vector3(-1.0, -1.0, 0.0))
  verts.append(Vector3(3.0, -1.0, 0.0))
  verts.append(Vector3(-1.0, 3.0, 0.0))
  # Create an array of arrays.
  # This could contain normals, colors, UVs, etc.
  var mesh_array = []
  mesh_array.resize(Mesh.ARRAY_MAX) #required size for ArrayMesh Array
  mesh_array[Mesh.ARRAY_VERTEX] = verts #position of vertex array in ArrayMesh Array
  # Create mesh from mesh_array:
  mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, mesh_array)
```

Note

The triangle is specified in normalized device coordinates.
Recall, NDC run from -1.0 to 1.0 in both the x and y
directions. This makes the screen 2 units wide and 2 units
tall. In order to cover the entire screen with a single triangle, use
a triangle that is 4 units wide and 4 units tall, double its
height and width.

Assign the same vertex shader from above and everything should look exactly the same.

The one drawback to using an ArrayMesh over using a QuadMesh is that the ArrayMesh
is not visible in the editor because the triangle is not constructed until the scene
is run. To get around that, construct a single triangle Mesh in a modeling program
and use that in the MeshInstance3D instead.
# Making trees

This is a short tutorial on how to make trees and other types of vegetation from scratch.

The aim is to not focus on the modeling techniques (there are plenty of tutorials about that), but how to make them look good in Godot.

![../../_images/tree_sway.gif](../../_images/tree_sway.gif)

## Start with a tree

I took this tree from SketchFab:

![../../_images/tree_base.png](../../_images/tree_base.png)

https://sketchfab.com/models/ea5e6ed7f9d6445ba69589d503e8cebf

and opened it in Blender.

## Paint with vertex colors

The first thing you may want to do is to use the vertex colors to paint how much the tree will sway when there is wind. Just use the vertex color painting tool of your favorite 3D modeling program and paint something like this:

![../../_images/tree_vertex_paint.png](../../_images/tree_vertex_paint.png)

This is a bit exaggerated, but the idea is that color indicates how much sway affects every part of the tree. This scale here represents it better:

![../../_images/tree_gradient.png](../../_images/tree_gradient.png)

## Write a custom shader for the leaves

This is an example of a shader for leaves:

```glsl
shader_type spatial;
render_mode depth_prepass_alpha, cull_disabled, world_vertex_coords;
```

This is a spatial shader. There is no front/back culling (so leaves can be seen from both sides), and alpha prepass is used, so there are less depth artifacts that result from using transparency (and leaves cast shadow). Finally, for the sway effect, world coordinates are recommended, so the tree can be duplicated, moved, etc. and it will still work together with other trees.

```glsl
uniform sampler2D texture_albedo : source_color;
uniform vec4 transmission : source_color;
```

Here, the texture is read, as well as a transmission color, which is used to add some back-lighting to the leaves, simulating subsurface scattering.

```glsl
uniform float sway_speed = 1.0;
uniform float sway_strength = 0.05;
uniform float sway_phase_len = 8.0;
void vertex() {
    float strength = COLOR.r * sway_strength;
    VERTEX.x += sin(VERTEX.x * sway_phase_len * 1.123 + TIME * sway_speed) * strength;
    VERTEX.y += sin(VERTEX.y * sway_phase_len + TIME * sway_speed * 1.12412) * strength;
    VERTEX.z += sin(VERTEX.z * sway_phase_len * 0.9123 + TIME * sway_speed * 1.3123) * strength;
}
```

This is the code to create the sway of the leaves. It's basic (just uses a sinewave multiplying by the time and axis position, but works well). Notice that the strength is multiplied by the color. Every axis uses a different small near 1.0 multiplication factor so axes don't appear in sync.

Finally, all that's left is the fragment shader:

```glsl
void fragment() {
    vec4 albedo_tex = texture(texture_albedo, UV);
    ALBEDO = albedo_tex.rgb;
    ALPHA = albedo_tex.a;
    METALLIC = 0.0;
    ROUGHNESS = 1.0;
    SSS_TRANSMITTANCE_COLOR = transmission.rgba;
}
```

And this is pretty much it.

The trunk shader is similar, except it does not write to the alpha channel (thus no alpha prepass is needed) and does not require transmission to work. Both shaders can be improved by adding normal mapping, AO and other maps.

## Improving the shader

There are many more resources on how to do this that you can read. Now that you know the basics, a recommended read is the chapter from GPU Gems3 about how Crysis does this
(focus mostly on the sway code, as many other techniques shown there are obsolete):

https://developer.nvidia.com/gpugems/GPUGems3/gpugems3_ch16.html
# User interface (UI)

In this section of the tutorial, we explain the basics of creating a graphical
user interface (GUI) in Godot.

## UI building blocks

Like everything else in Godot, the user interface is built using nodes, specifically
Control nodes. There are many different types of controls
which are useful for creating specific types of GUIs. For simplicity, we can
separate them into two groups: content and layout.

Typical content controls include:

- Buttons
- Labels
- LineEdits and TextEdits

Typical layout controls include:

- BoxContainers
- MarginContainers
- ScrollContainers
- TabContainers
- Popups

The following pages explain the basics of using such controls.

- Size and anchors
- Using Containers
- Custom GUI controls
- Keyboard/Controller Navigation and Focus
- Control node gallery

## GUI skinning and themes

Godot features an in-depth skinning/theming system for control nodes. The pages in this section
explain the benefits of that system and how to set it up in your projects.

- Introduction to GUI skinning
- Using the theme editor
- Theme type variations
- Using Fonts

## Control node tutorials

The following articles cover specific details of using particular control nodes.

- BBCode in RichTextLabel

## Creating applications

Godot can also be used to create applications (rather than games).

- Creating applications
