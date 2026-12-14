# GDScript reference

GDScript is a high-level, object-oriented [https://en.wikipedia.org/wiki/Object-oriented_programming], imperative [https://en.wikipedia.org/wiki/Imperative_programming], and gradually typed [https://en.wikipedia.org/wiki/Gradual_typing] programming language built for Godot.
It uses an indentation-based syntax similar to languages like
Python [https://en.wikipedia.org/wiki/Python_%28programming_language%29].
Its goal is to be optimized for and tightly integrated with Godot Engine,
allowing great flexibility for content creation and integration.

GDScript is entirely independent from Python and is not based on it.

## History

Note

Documentation about GDScript's history has been moved to the
Frequently Asked Questions.

## Example of GDScript

Some people can learn better by taking a look at the syntax, so
here's an example of how GDScript looks.

```gdscript
# Everything after "#" is a comment.
# A file is a class!
# (optional) icon to show in the editor dialogs:
@icon("res://path/to/optional/icon.svg")
# (optional) class definition:
class_name MyClass
# Inheritance:
extends BaseClass
# Member variables.
var a = 5
var s = "Hello"
var arr = [1, 2, 3]
var dict = {"key": "value", 2: 3}
var other_dict = {key = "value", other_key = 2}
var typed_var: int
var inferred_type := "String"
# Constants.
const ANSWER = 42
const THE_NAME = "Charly"
# Enums.
enum {UNIT_NEUTRAL, UNIT_ENEMY, UNIT_ALLY}
enum Named {THING_1, THING_2, ANOTHER_THING = -1}
# Built-in vector types.
var v2 = Vector2(1, 2)
var v3 = Vector3(1, 2, 3)
# Function, with a default value for the last parameter.
func some_function(param1, param2, param3 = 123):
    const local_const = 5
    if param1 < local_const:
        print(param1)
    elif param2 > 5:
        print(param2)
    else:
        print("Fail!")
    for i in range(20):
        print(i)
    while param2 != 0:
        param2 -= 1
    match param3:
        3:
            print("param3 is 3!")
        _:
            print("param3 is not 3!")
    var local_var = param1 + 3
    return local_var
# Functions override functions with the same name on the base/super class.
# If you still want to call them, use "super":
func something(p1, p2):
    super(p1, p2)
# It's also possible to call another function in the super class:
func other_something(p1, p2):
    super.something(p1, p2)
# Inner class
class Something:
    var a = 10
# Constructor
func _init():
    print("Constructed!")
    var lv = Something.new()
    print(lv.a)
```

If you have previous experience with statically typed languages such as
C, C++, or C# but never used a dynamically typed one before, it is advised you
read this tutorial: GDScript: An introduction to dynamic languages.

## Identifiers

Any string that restricts itself to alphabetic characters (a to z and
A to Z), digits (0 to 9) and _ qualifies as an identifier.
Additionally, identifiers must not begin with a digit. Identifiers are
case-sensitive (foo is different from FOO).

Identifiers may also contain most Unicode characters part of
UAX#31 [https://www.unicode.org/reports/tr31/]. This allows you to use
identifier names written in languages other than English. Unicode characters
that are considered "confusable" for ASCII characters and emoji are not allowed
in identifiers.

## Keywords

The following is the list of keywords supported by the language. Since
keywords are reserved words (tokens), they can't be used as identifiers.
Operators (like in, not, and or or) and names of built-in types
as listed in the following sections are also reserved.

Keywords are defined in the GDScript tokenizer [https://github.com/godotengine/godot/blob/master/modules/gdscript/gdscript_tokenizer.cpp]
in case you want to take a look under the hood.

Keyword | Description
if | See if/else/elif.
elif | See if/else/elif.
else | See if/else/elif.
for | See for.
while | See while.
match | See match.
when | Used by pattern guards in match statements.
break | Exits the execution of the current for or while loop.
continue | Immediately skips to the next iteration of the for or while loop.
pass | Used where a statement is required syntactically but execution of code is undesired, e.g. in empty functions.
return | Returns a value from a function.
class | Defines an inner class. See Inner classes.
class_name | Defines the script as a globally accessible class with the specified name. See Registering named classes.
extends | Defines what class to extend with the current class.
is | Tests whether a variable extends a given class, or is of a given built-in type.
in | Tests whether a value is within a string, array, range, dictionary, or node. When used with for, it iterates through them instead of testing.
as | Cast the value to a given type if possible.
self | Refers to current class instance. See self.
super | Resolves the scope of the parent method. See Inheritance.
signal | Defines a signal. See Signals.
func | Defines a function.  See Functions.
static | Defines a static function or a static member variable.
const | Defines a constant. See Constants.
enum | Defines an enum. See Enums.
var | Defines a variable. See Variables.
breakpoint | Editor helper for debugger breakpoints. Unlike breakpoints created by clicking in the gutter, breakpoint is stored in the script itself.
This makes it persistent across different machines when using version control.
preload | Preloads a class or variable. See Classes as resources.
await | Waits for a signal or a coroutine to finish. See Awaiting signals or coroutines.
yield | Previously used for coroutines. Kept as keyword for transition.
assert | Asserts a condition, logs error on failure. Ignored in non-debug builds. See Assert keyword.
void | Used to represent that a function does not return any value.
PI | PI constant.
TAU | TAU constant.
INF | Infinity constant. Used for comparisons and as result of calculations.
NAN | NAN (not a number) constant. Used as impossible result from calculations.

## Operators

The following is the list of supported operators and their precedence. All binary operators are left-associative [https://en.wikipedia.org/wiki/Operator_associativity],
including the ** operator. This means that 2 ** 2 ** 3 is equal to (2 ** 2) ** 3. Use parentheses to explicitly specify precedence you need, for
example 2 ** (2 ** 3). The ternary if/else operator is right-associative.

Operator | Description
( ) | Grouping (highest priority)
Parentheses are not really an operator, but allow you to explicitly specify
the precedence of an operation.
x[index] | Subscription
x.attribute | Attribute reference
foo() | Function call
await x | Awaiting signals or coroutines
x is Node
x is not Node | Type checking
See also is_instance_of()
function.
x ** y | Power
Multiplies x by itself y times, similar to calling
pow() function.
~x | Bitwise NOT
+x
-x | Identity / Negation
x * y
x / y
x % y | Multiplication / Division / Remainder
The % operator is additionally used for
format strings.
Note: These operators have the same behavior as C++, which may be
unexpected for users coming from Python, JavaScript, etc. See a detailed
note after the table.
x + y
x - y | Addition (or Concatenation) / Subtraction
x << y
x >> y | Bit shifting
x & y | Bitwise AND
x ^ y | Bitwise XOR
x | y | Bitwise OR
x == y
x != y
x < y
x > y
x <= y
x >= y | Comparison
See a detailed note after the table.
x in y
x not in y | Inclusion checking
in is also used with the for keyword as part of the syntax.
not x
!x | Boolean NOT and its unrecommended alias
x and y
x && y | Boolean AND and its unrecommended alias
x or y
x || y | Boolean OR and its unrecommended alias
true_expr if cond else false_expr | Ternary if/else
x as Node | Type casting
x = y
x += y
x -= y
x *= y
x /= y
x **= y
x %= y
x &= y
x |= y
x ^= y
x <<= y
x >>= y | Assignment (lowest priority)
You cannot use an assignment operator inside an expression.

Note

The behavior of some operators may differ from what you expect:

1. If both operands of the / operator are int, then integer division is performed instead of fractional. For example 5 / 2 == 2, not 2.5.
If this is not desired, use at least one float literal (x / 2.0), cast (float(x) / y), or multiply by 1.0 (x * 1.0 / y).
2. The % operator is only available for ints, for floats use the fmod() function.
3. For negative values, the % operator and fmod() use truncation [https://en.wikipedia.org/wiki/Truncation] instead of rounding towards negative infinity.
This means that the remainder has a sign. If you need the remainder in a mathematical sense, use the posmod() and
fposmod() functions instead.
4. The == and != operators sometimes allow you to compare values of different types (for example, 1 == 1.0 is true), but in other cases it can cause
a runtime error. If you're not sure about the types of the operands, you can safely use the is_same() function
(but note that it is more strict about types and references). To compare floats, use the is_equal_approx()
and is_zero_approx() functions instead.

## Literals

Example(s) | Description
null | Null value
false, true | Boolean values
45 | Base 10 integer
0x8f51 | Base 16 (hexadecimal) integer
0b101010 | Base 2 (binary) integer
3.14, 58.1e-10 | Floating-point number (real)
"Hello", 'Hi' | Regular strings
"""Hello""", '''Hi''' | Triple-quoted regular strings
r"Hello", r'Hi' | Raw strings
r"""Hello""", r'''Hi''' | Triple-quoted raw strings
&"name" | StringName
^"Node/Label" | NodePath

There are also two constructs that look like literals, but actually are not:

Example | Description
$NodePath | Shorthand for get_node("NodePath")
%UniqueNode | Shorthand for get_node("%UniqueNode")

Integers and floats can have their numbers separated with _ to make them more readable.
The following ways to write numbers are all valid:

```gdscript
12_345_678  # Equal to 12345678.
3.141_592_7  # Equal to 3.1415927.
0x8080_0000_ffff  # Equal to 0x80800000ffff.
0b11_00_11_00  # Equal to 0b11001100.
```

Regular string literals can contain the following escape sequences:

Escape sequence | Expands to
\n | Newline (line feed)
\t | Horizontal tab character
\r | Carriage return
\a | Alert (beep/bell)
\b | Backspace
\f | Formfeed page break
\v | Vertical tab character
\" | Double quote
\' | Single quote
\\ | Backslash
\uXXXX | UTF-16 Unicode codepoint
XXXX
(hexadecimal, case-insensitive)
\UXXXXXX | UTF-32 Unicode codepoint
XXXXXX
(hexadecimal, case-insensitive)

There are two ways to represent an escaped Unicode character above 0xFFFF:

- as a UTF-16 surrogate pair [https://en.wikipedia.org/wiki/UTF-16#Code_points_from_U+010000_to_U+10FFFF] \uXXXX\uXXXX.
- as a single UTF-32 codepoint \UXXXXXX.

Also, using \ followed by a newline inside a string will allow you to continue it in the next line,
without inserting a newline character in the string itself.

A string enclosed in quotes of one type (for example ") can contain quotes of another type
(for example ') without escaping. Triple-quoted strings allow you to avoid escaping up to
two consecutive quotes of the same type (unless they are adjacent to the string edges).

Raw string literals always encode the string as it appears in the source code.
This is especially useful for regular expressions. A raw string literal doesn't process escape sequences,
however it does recognize \\ and \" (\') and replaces them with themselves.
Thus, a string can have a quote that matches the opening one, but only if it's preceded by a backslash.

```gdscript
print("\tchar=\"\\t\"")  # Prints `    char="\t"`.
print(r"\tchar=\"\\t\"") # Prints `\tchar=\"\\t\"`.
```

Note

Some strings cannot be represented using raw string literals: you cannot have an odd number
of backslashes at the end of a string or have an unescaped opening quote inside the string.
However, in practice this doesn't matter since you can use a different quote type
or use concatenation with a regular string literal.

GDScript also supports format strings.

## Annotations

Annotations are special tokens in GDScript that act as modifiers to an entire script,
a declaration, a statement, or a location in the source code. Annotations may affect
how the script is treated by the Godot editor and the GDScript compiler.

Every annotation starts with the @ character and is specified by a name. A
detailed description and example for each annotation can be found inside the
GDScript class reference.

For instance, you can use it to export a value to the editor:

```gdscript
@export_range(1, 100, 1, "or_greater")
var ranged_var: int = 50
```

For more information about exporting properties, read the GDScript exports
article.

Any constant expression compatible with the required argument type can be passed as an annotation argument value:

```gdscript
const MAX_SPEED = 120.0
@export_range(0.0, 0.5 * MAX_SPEED)
var initial_speed: float = 0.25 * MAX_SPEED
```

Annotations can be specified one per line or all in the same line. They affect
the next statement that isn't an annotation. Annotations can have arguments sent
between parentheses and separated by commas.

Both of these are the same:

```gdscript
@annotation_a
@annotation_b
var variable
@annotation_a @annotation_b var variable
```

### @onready annotation

When using nodes, it's common to desire to keep references to parts
of the scene in a variable. As scenes are only warranted to be
configured when entering the active scene tree, the sub-nodes can only
be obtained when a call to Node._ready() is made.

```gdscript
var my_label
func _ready():
    my_label = get_node("MyLabel")
```

This can get a little cumbersome, especially when nodes and external
references pile up. For this, GDScript has the @onready annotation, that
defers initialization of a member variable until _ready() is called. It
can replace the above code with a single line:

```gdscript
@onready var my_label = get_node("MyLabel")
```

Warning

Applying @onready and any @export annotation to the same variable
doesn't work as you might expect. The @onready annotation will cause
the default value to be set after the @export takes effect and will
override it:

```gdscript
@export var a = "init_value_a"
@onready @export var b = "init_value_b"
func _init():
    prints(a, b) # init_value_a 
func _notification(what):
    if what == NOTIFICATION_SCENE_INSTANTIATED:
        prints(a, b) # exported_value_a exported_value_b
func _ready():
    prints(a, b) # exported_value_a init_value_b
```

Therefore, the ONREADY_WITH_EXPORT warning is generated, which is treated
as an error by default. We do not recommend disabling or ignoring it.

## Comments

Anything from a # to the end of the line is ignored and is
considered a comment.

```gdscript
# This is a comment.
```

Tip

In the Godot script editor, special keywords are highlighted within comments
to bring the user's attention to specific comments:

- Critical (appears in red): ALERT, ATTENTION, CAUTION,
CRITICAL, DANGER, SECURITY
- Warning (appears in yellow): BUG, DEPRECATED, FIXME,
HACK, TASK, TBD, TODO, WARNING
- Notice (appears in green): INFO, NOTE, NOTICE, TEST,
TESTING

These keywords are case-sensitive, so they must be written in uppercase for them
to be recognized:

```gdscript
# In the example below, "TODO" will appear in yellow by default.
# The `:` symbol after the keyword is not required, but it's often used.
# TODO: Add more items for the player to choose from.
```

The list of highlighted keywords and their colors can be changed in the Text
Editor > Theme > Comment Markers section of the Editor Settings.

Use two hash symbols (##) instead of one (#) to add a documentation
comment, which will appear in the script documentation and in the inspector
description of an exported variable. Documentation comments must be placed
directly above a documentable item (such as a member variable), or at the top
of a file. Dedicated formatting options are also available. See
GDScript documentation comments for details.

```gdscript
## This comment will appear in the script documentation.
var value
## This comment will appear in the inspector tooltip, and in the documentation.
@export var exported_value
```

## Code regions

Code regions are special types of comments that the script editor understands as
foldable regions. This means that after writing code region comments, you can
collapse and expand the region by clicking the arrow that appears at the left of
the comment. This arrow appears within a purple square to be distinguishable
from standard code folding.

The syntax is as follows:

```gdscript
# Important: There must be *no* space between the `#` and `region` or `endregion`.
# Region without a description:
#region
...
#endregion
# Region with a description:
#region Some description that is displayed even when collapsed
...
#endregion
```

Tip

To create a code region quickly, select several lines in the script editor,
right-click the selection then choose Create Code Region. The region
description will be selected automatically for editing.

It is possible to nest code regions within other code regions.

Here's a concrete usage example of code regions:

```gdscript
# This comment is outside the code region. It will be visible when collapsed.
#region Terrain generation
# This comment is inside the code region. It won't be visible when collapsed.
func generate_lakes():
    pass
func generate_hills():
    pass
#endregion
#region Terrain population
func place_vegetation():
    pass
func place_roads():
    pass
#endregion
```

This can be useful to organize large chunks of code into easier to understand
sections. However, remember that external editors generally don't support this
feature, so make sure your code is easy to follow even when not relying on
folding code regions.

Note

Individual functions and indented sections (such as if and for) can
always be collapsed in the script editor. This means you should avoid
using a code region to contain a single function or indented section, as it
won't bring much of a benefit. Code regions work best when they're used to
group multiple elements together.

## Line continuation

A line of code in GDScript can be continued on the next line by using a backslash
(\). Add one at the end of a line and the code on the next line will act like
it's where the backslash is. Here is an example:

```gdscript
var a = 1 + \
2
```

A line can be continued multiple times like this:

```gdscript
var a = 1 + \
4 + \
10 + \
4
```

## Built-in types

Built-in types are stack-allocated. They are passed as values. This means a copy
is created on each assignment or when passing them as arguments to functions.
The exceptions are Object, Array, Dictionary, and packed arrays
(such as PackedByteArray), which are passed by reference so they are shared.
All arrays, Dictionary, and some objects (Node, Resource)
have a duplicate() method that allows you to make a copy.

### Basic built-in types

A variable in GDScript can be assigned to several built-in types.

#### null

null is an empty data type that contains no information and can not
be assigned any other value.

Only types that inherit from Object can have a null value
(Object is therefore called a "nullable" type).
Variant types must have a valid value at all times,
and therefore cannot have a null value.

#### bool

Short for "boolean", it can only contain true or false.

#### int

Short for "integer", it stores whole numbers (positive and negative).
It is stored as a 64-bit value, equivalent to int64_t in C++.

#### float

Stores real numbers, including decimals, using floating-point values.
It is stored as a 64-bit value, equivalent to double in C++.
Note: Currently, data structures such as Vector2, Vector3, and
PackedFloat32Array store 32-bit single-precision float values.

#### String

A sequence of characters in Unicode format [https://en.wikipedia.org/wiki/Unicode].

#### StringName

An immutable string that allows only one instance of each name. They are slower to
create and may result in waiting for locks when multithreading. In exchange, they're
very fast to compare, which makes them good candidates for dictionary keys.

#### NodePath

A pre-parsed path to a node or a node property.  It can be
easily assigned to, and from, a String. They are useful to interact with
the tree to get a node, or affecting properties like with Tweens.

### Vector built-in types

#### Vector2

2D vector type containing x and y fields. Can also be
accessed as an array.

#### Vector2i

Same as a Vector2 but the components are integers. Useful for representing
items in a 2D grid.

#### Rect2

2D Rectangle type containing two vectors fields: position and size.
Also contains an end field which is position + size.

#### Vector3

3D vector type containing x, y and z fields. This can also
be accessed as an array.

#### Vector3i

Same as Vector3 but the components are integers. Can be use for indexing items
in a 3D grid.

#### Transform2D

3×2 matrix used for 2D transforms.

#### Plane

3D Plane type in normalized form that contains a normal vector field
and a d scalar distance.

#### Quaternion

Quaternion is a datatype used for representing a 3D rotation. It's
useful for interpolating rotations.

#### AABB

Axis-aligned bounding box (or 3D box) contains 2 vectors fields: position
and size. Also contains an end field which is
position + size.

#### Basis

3x3 matrix used for 3D rotation and scale. It contains 3 vector fields
(x, y and z) and can also be accessed as an array of 3D
vectors.

#### Transform3D

3D Transform contains a Basis field basis and a Vector3 field
origin.

### Engine built-in types

#### Color

Color data type contains r, g, b, and a fields. It can
also be accessed as h, s, and v for hue/saturation/value.

#### RID

Resource ID (RID). Servers use generic RIDs to reference opaque data.

#### Object

Base class for anything that is not a built-in type.

### Container built-in types

#### Array

Generic sequence of arbitrary object types, including other arrays or dictionaries (see below).
The array can resize dynamically. Arrays are indexed starting from index 0.
Negative indices count from the end.

```gdscript
var arr = []
arr = [1, 2, 3]
var b = arr[1] # This is 2.
var c = arr[arr.size() - 1] # This is 3.
var d = arr[-1] # Same as the previous line, but shorter.
arr[0] = "Hi!" # Replacing value 1 with "Hi!".
arr.append(4) # Array is now ["Hi!", 2, 3, 4].
```

#### Typed arrays

Godot also features support for typed arrays. On write operations, Godot checks that
element values match the specified type, so the array cannot contain invalid values.
The GDScript static analyzer takes typed arrays into account, however array methods like
front() and back() still have the Variant return type.

Typed arrays have the syntax Array[Type], where Type can be any Variant type,
native or user class, or enum. Nested array types (like Array[Array[int]]) are not supported.

```gdscript
var a: Array[int]
var b: Array[Node]
var c: Array[MyClass]
var d: Array[MyEnum]
var e: Array[Variant]
```

Array and Array[Variant] are the same thing.

Note

Arrays are passed by reference, so the array element type is also an attribute of the in-memory
structure referenced by a variable in runtime. The static type of a variable restricts the structures
that it can reference to. Therefore, you cannot assign an array with a different element type,
even if the type is a subtype of the required type.

If you want to convert a typed array, you can create a new array and use the
Array.assign() method:

```gdscript
var a: Array[Node2D] = [Node2D.new()]
# (OK) You can add the value to the array because `Node2D` extends `Node`.
var b: Array[Node] = [a[0]]
# (Error) You cannot assign an `Array[Node2D]` to an `Array[Node]` variable.
b = a
# (OK) But you can use the `assign()` method instead. Unlike the `=` operator,
# the `assign()` method copies the contents of the array, not the reference.
b.assign(a)
```

The only exception was made for the Array (Array[Variant]) type, for user convenience
and compatibility with old code. However, operations on untyped arrays are considered unsafe.

#### Packed arrays

PackedArrays are generally faster to iterate on and modify compared to a typed
Array of the same type (e.g. PackedInt64Array versus Array[int]) and consume
less memory. In the worst case, they are expected to be as fast as an untyped
Array. Conversely, non-Packed Arrays (typed or not) have extra convenience
methods such as Array.map that PackedArrays
lack. Consult the class reference for details
on the methods available. Typed Arrays are generally faster to iterate on and
modify than untyped Arrays.

While all Arrays can cause memory fragmentation when they become large enough,
if memory usage and performance (iteration and modification speed) is a concern
and the type of data you're storing is compatible with one of the Packed
Array types, then using those may yield improvements. However, if you do not
have such concerns (e.g. the size of your array does not reach the tens of
thousands of elements) it is likely more helpful to use regular or typed
Arrays, as they provide convenience methods that can make your code easier to
write and maintain (and potentially faster if your data requires such
operations a lot). If the data you will store is of a known type (including
your own defined classes), prefer to use a typed Array as it may yield better
performance in iteration and modification compared to an untyped Array.

- PackedByteArray: An array of bytes (integers from 0 to 255).
- PackedInt32Array: An array of 32-bit integers.
- PackedInt64Array: An array of 64-bit integers.
- PackedFloat32Array: An array of 32-bit floats.
- PackedFloat64Array: An array of 64-bit floats.
- PackedStringArray: An array of strings.
- PackedVector2Array: An array of Vector2 values.
- PackedVector3Array: An array of Vector3 values.
- PackedVector4Array: An array of Vector4 values.
- PackedColorArray: An array of Color values.

#### Dictionary

Associative container which contains values referenced by unique keys.

```gdscript
var d = {4: 5, "A key": "A value", 28: [1, 2, 3]}
d["Hi!"] = 0
d = {
    22: "value",
    "some_key": 2,
    "other_key": [2, 3, 4],
    "more_key": "Hello"
}
```

Lua-style table syntax is also supported. Lua-style uses = instead of :
and doesn't use quotes to mark string keys (making for slightly less to write).
However, keys written in this form can't start with a digit (like any GDScript
identifier), and must be string literals.

```gdscript
var d = {
    test22 = "value",
    some_key = 2,
    other_key = [2, 3, 4],
    more_key = "Hello"
}
```

To add a key to an existing dictionary, access it like an existing key and
assign to it:

```gdscript
var d = {} # Create an empty Dictionary.
d.waiting = 14 # Add String "waiting" as a key and assign the value 14 to it.
d[4] = "hello" # Add integer 4 as a key and assign the String "hello" as its value.
d["Godot"] = 3.01 # Add String "Godot" as a key and assign the value 3.01 to it.
var test = 4
# Prints "hello" by indexing the dictionary with a dynamic key.
# This is not the same as `d.test`. The bracket syntax equivalent to
# `d.test` is `d["test"]`.
print(d[test])
```

Note

The bracket syntax can be used to access properties of any
Object, not just Dictionaries. Keep in mind it will cause a
script error when attempting to index a non-existing property. To avoid
this, use the Object.get() and
Object.set() methods instead.

#### Typed dictionaries

Godot 4.4 added support for typed dictionaries. On write operations, Godot checks that
element keys and values match the specified type, so the dictionary cannot contain invalid
keys or values. The GDScript static analyzer takes typed dictionaries into account. However,
dictionary methods that return values still have the Variant return type.

Typed dictionaries have the syntax Dictionary[KeyType, ValueType], where KeyType and ValueType
can be any Variant type, native or user class, or enum. Both the key and value type must be specified,
but you can use Variant to make either of them untyped.
Nested typed collections (like Dictionary[String, Dictionary[String, int]])
are not supported.

```gdscript
var a: Dictionary[String, int]
var b: Dictionary[String, Node]
var c: Dictionary[Vector2i, MyClass]
var d: Dictionary[MyEnum, float]
# String keys, values can be any type.
var e: Dictionary[String, Variant]
# Keys can be any type, boolean values.
var f: Dictionary[Variant, bool]
```

Dictionary and Dictionary[Variant, Variant] are the same thing.

#### Signal

A signal is a message that can be emitted by an object to those who want to
listen to it. The Signal type can be used for passing the emitter around.

Signals are better used by getting them from actual objects, e.g. $Button.button_up.

#### Callable

Contains an object and a function, which is useful for passing functions as
values (e.g. when connecting to signals).

Getting a method as a member returns a callable. var x = $Sprite2D.rotate
will set the value of x to a callable with $Sprite2D as the object and
rotate as the method.

You can call it using the call method: x.call(PI).

## Variables

Variables can exist as class members or local to functions. They are
created with the var keyword and may, optionally, be assigned a
value upon initialization.

```gdscript
var a # Data type is 'null' by default.
var b = 5
var c = 3.8
var d = b + c # Variables are always initialized in direct order (see below).
```

Variables can optionally have a type specification. When a type is specified,
the variable will be forced to have always that same type, and trying to assign
an incompatible value will raise an error.

Types are specified in the variable declaration using a : (colon) symbol
after the variable name, followed by the type.

```gdscript
var my_vector2: Vector2
var my_node: Node = Sprite2D.new()
```

If the variable is initialized within the declaration, the type can be inferred, so
it's possible to omit the type name:

```gdscript
var my_vector2 := Vector2() # 'my_vector2' is of type 'Vector2'.
var my_node := Sprite2D.new() # 'my_node' is of type 'Sprite2D'.
```

Type inference is only possible if the assigned value has a defined type, otherwise
it will raise an error.

Valid types are:

- Built-in types (Array, Vector2, int, String, etc.).
- Engine classes (Node, Resource, RefCounted, etc.).
- Constant names if they contain a script resource (MyScript if you declared const MyScript = preload("res://my_script.gd")).
- Other classes in the same script, respecting scope (InnerClass.NestedClass if you declared class NestedClass inside the class InnerClass in the same scope).
- Script classes declared with the class_name keyword.
- Autoloads registered as singletons.

Note

While Variant is a valid type specification, it's not an actual type. It
only means there's no set type and is equivalent to not having a static type
at all. Therefore, inference is not allowed by default for Variant,
since it's likely a mistake.

You can turn off this check, or make it only a warning, by changing it in
the project settings. See GDScript warning system for details.

### Initialization order

Member variables are initialized in the following order:

1. Depending on the variable's static type, the variable is either null
(untyped variables and objects) or has a default value of the type
(0 for int, false for bool, etc.).
2. The specified values are assigned in the order of the variables in the script,
from top to bottom.

(Only for Node-derived classes) If the @onready annotation is applied to a variable,
its initialization is deferred to step 5.
  - (Only for Node-derived classes) If the @onready annotation is applied to a variable,
its initialization is deferred to step 5.

3. If defined, the _init() method is called.
4. When instantiating scenes and resources, the exported values are assigned.
5. (Only for Node-derived classes) @onready variables are initialized.
6. (Only for Node-derived classes) If defined, the _ready() method is called.

Warning

You can specify a complex expression as a variable initializer, including function calls.
Make sure the variables are initialized in the correct order, otherwise your values
may be overwritten. For example:

```gdscript
var a: int = proxy("a", 1)
var b: int = proxy("b", 2)
var _data: Dictionary = {}
func proxy(key: String, value: int):
    _data[key] = value
    print(_data)
    return value
func _init() -> void:
    print(_data)
```

Will print:

```gdscript
{ "a": 1 }
{ "a": 1, "b": 2 }
{  }
```

To fix this, move the _data variable definition above the a definition
or remove the empty dictionary assignment (= {}).

### Static variables

A class member variable can be declared static:

```gdscript
static var a
```

Static variables belong to the class, not instances. This means that static variables
share values between multiple instances, unlike regular member variables.

From inside a class, you can access static variables from any function, both static and non-static.
From outside the class, you can access static variables using the class or an instance
(the second is not recommended as it is less readable).

Note

The @export and @onready annotations cannot be applied to a static variable.
Local variables cannot be static.

The following example defines a Person class with a static variable named max_id.
We increment the max_id in the _init() function. This makes it easy to keep track
of the number of Person instances in our game.

```gdscript
# person.gd
class_name Person
static var max_id = 0
var id
var name
func _init(p_name):
    max_id += 1
    id = max_id
    name = p_name
```

In this code, we create two instances of our Person class and check that the class
and every instance have the same max_id value, because the variable is static and accessible to every instance.

```gdscript
# test.gd
extends Node
func _ready():
    var person1 = Person.new("John Doe")
    var person2 = Person.new("Jane Doe")
    print(person1.id) # 1
    print(person2.id) # 2
    print(Person.max_id)  # 2
    print(person1.max_id) # 2
    print(person2.max_id) # 2
```

Static variables can have type hints, setters and getters:

```gdscript
static var balance: int = 0
static var debt: int:
    get:
        return -balance
    set(value):
        balance = -value
```

A base class static variable can also be accessed via a child class:

```gdscript
class A:
    static var x = 1
class B extends A:
    pass
func _ready():
    prints(A.x, B.x) # 1 1
    A.x = 2
    prints(A.x, B.x) # 2 2
    B.x = 3
    prints(A.x, B.x) # 3 3
```

Note

When referencing a static variable from a tool script, the other script
containing the static variable must also be a tool script.
See Running code in the editor
for details.

### @static_unload annotation

Since GDScript classes are resources, having static variables in a script prevents it from being unloaded
even if there are no more instances of that class and no other references left. This can be important
if static variables store large amounts of data or hold references to other project resources, such as scenes.
You should clean up this data manually, or use the @static_unload
annotation if static variables don't store important data and can be reset.

Warning

Currently, due to a bug, scripts are never freed, even if @static_unload annotation is used.

Note that @static_unload applies to the entire script (including inner classes)
and must be placed at the top of the script, before class_name and extends:

```gdscript
@static_unload
class_name MyNode
extends Node
```

See also Static functions and Static constructor.

### Casting

Values assigned to typed variables must have a compatible type. If it's needed to
coerce a value to be of a certain type, in particular for object types, you can
use the casting operator as.

Casting between object types results in the same object if the value is of the
same type or a subtype of the cast type.

```gdscript
var my_node2D: Node2D
my_node2D = $Sprite2D as Node2D # Works since Sprite2D is a subtype of Node2D.
```

If the value is not a subtype, the casting operation will result in a null value.

```gdscript
var my_node2D: Node2D
my_node2D = $Button as Node2D # Results in 'null' since a Button is not a subtype of Node2D.
```

For built-in types, they will be forcibly converted if possible, otherwise the
engine will raise an error.

```gdscript
var my_int: int
my_int = "123" as int # The string can be converted to int.
my_int = Vector2() as int # A Vector2 can't be converted to int, this will cause an error.
```

Casting is also useful to have better type-safe variables when interacting with
the scene tree:

```gdscript
# Will infer the variable to be of type Sprite2D.
var my_sprite := $Character as Sprite2D
# Will fail if $AnimPlayer is not an AnimationPlayer, even if it has the method 'play()'.
($AnimPlayer as AnimationPlayer).play("walk")
```

## Constants

Constants are values you cannot change when the game is running.
Their value must be known at compile-time. Using the
const keyword allows you to give a constant value a name. Trying to assign a
value to a constant after it's declared will give you an error.

We recommend using constants whenever a value is not meant to change.

```gdscript
const A = 5
const B = Vector2(20, 20)
const C = 10 + 20 # Constant expression.
const D = Vector2(20, 30).x # Constant expression: 20.
const E = [1, 2, 3, 4][0] # Constant expression: 1.
const F = sin(20) # 'sin()' can be used in constant expressions.
const G = x + 20 # Invalid; this is not a constant expression!
const H = A + 20 # Constant expression: 25 (`A` is a constant).
```

Although the type of constants is inferred from the assigned value, it's also
possible to add explicit type specification:

```gdscript
const A: int = 5
const B: Vector2 = Vector2()
```

Assigning a value of an incompatible type will raise an error.

You can also create constants inside a function, which is useful to name local
magic values.

### Enums

Enums are basically a shorthand for constants, and are pretty useful if you
want to assign consecutive integers to some constant.

```gdscript
enum {TILE_BRICK, TILE_FLOOR, TILE_SPIKE, TILE_TELEPORT}
# Is the same as:
const TILE_BRICK = 0
const TILE_FLOOR = 1
const TILE_SPIKE = 2
const TILE_TELEPORT = 3
```

If you pass a name to the enum, it will put all the keys inside a constant
Dictionary of that name. This means all constant methods of
a dictionary can also be used with a named enum. This only works for
GDScript enums, not for enums from built-in classes.

Important

Keys in a named enum are not registered
as global constants. They should be accessed prefixed
by the enum's name (Name.KEY).

```gdscript
enum State {STATE_IDLE, STATE_JUMP = 5, STATE_SHOOT}
# Is the same as:
const State = {STATE_IDLE = 0, STATE_JUMP = 5, STATE_SHOOT = 6}
# Access values with State.STATE_IDLE, etc.
func _ready():
    # Access values with Name.KEY, prints '5'
    print(State.STATE_JUMP)
    # Use dictionary methods:
    # prints '["STATE_IDLE", "STATE_JUMP", "STATE_SHOOT"]'
    print(State.keys())
    # prints '{ "STATE_IDLE": 0, "STATE_JUMP": 5, "STATE_SHOOT": 6 }'
    print(State)
    # prints '[0, 5, 6]'
    print(State.values())
```

If not assigning a value to a key of an enum it will be assigned the previous value plus one,
or 0 if it is the first entry in the enum. Multiple keys with the same value are allowed.

## Functions

Functions always belong to a class. The scope priority for
variable look-up is: local → class member → global. The self variable is
always available and is provided as an option for accessing class members
(see self), but is not always required (and should not be sent as the
function's first argument, unlike Python).

```gdscript
func my_function(a, b):
    print(a)
    print(b)
    return a + b  # Return is optional; without it 'null' is returned.
```

A function can return at any point. The default return value is null.

By default, all function parameters are required. You can make one or more
parameters at the end optional by assigning a default value to them:

```gdscript
# Since the last two parameters are optional, all these calls are valid:
# - my_function(1)
# - my_function(1, 20)
# - my_function(1, 20, 100)
func my_function(a_required, b_optional = 10, c_optional = 42):
    print(a_required)
    print(b_optional)
    print(c_optional)
```

If a function contains only one line of code, it can be written on one line:

```gdscript
func square(a): return a * a
func hello_world(): print("Hello World")
func empty_function(): pass
```

Functions can also have type specification for the arguments and for the return
value. Types for arguments can be added in a similar way to variables:

```gdscript
func my_function(a: int, b: String):
    pass
```

If a function argument has a default value, it's possible to infer the type:

```gdscript
func my_function(int_arg := 42, String_arg := "string"):
    pass
```

The return type of the function can be specified after the arguments list using
the arrow token (->):

```gdscript
func my_int_function() -> int:
    return 0
```

Functions that have a return type must return a proper value. Setting the
type as void means the function doesn't return anything. Void functions can
return early with the return keyword, but they can't return any value.

```gdscript
func void_function() -> void:
    return # Can't return a value.
```

Note

Non-void functions must always return a value, so if your code has
branching statements (such as an if/else construct), all the
possible paths must have a return. E.g., if you have a return
inside an if block but not after it, the editor will raise an
error because if the block is not executed, the function won't have a
valid value to return.

### Referencing functions

Functions are first-class values in terms of the Callable object.
Referencing a function by name without calling it will automatically generate the proper
callable. This can be used to pass functions as arguments.

```gdscript
func map(arr: Array, function: Callable) -> Array:
    var result = []
    for item in arr:
        result.push_back(function.call(item))
    return result
func add1(value: int) -> int:
    return value + 1;
func _ready() -> void:
    var my_array = [1, 2, 3]
    var plus_one = map(my_array, add1)
    print(plus_one) # Prints `[2, 3, 4]`.
```

Note

Callables must be called with the call() method.
You cannot use the () operator directly. This behavior is implemented to avoid
performance issues on direct function calls.

### Lambda functions

Lambda functions allow you to declare functions that do not belong to a class. Instead, a
Callable object is created and assigned to a variable directly.
This can be useful to create callables to pass around without polluting the class scope.

```gdscript
var lambda = func (x):
    print(x)
```

To call the created lambda you can use the call() method:

```gdscript
lambda.call(42) # Prints `42`.
```

Lambda functions can be named for debugging purposes (the name is displayed in the Debugger):

```gdscript
var lambda = func my_lambda(x):
    print(x)
```

You can specify type hints for lambda functions in the same way as for regular ones:

```gdscript
var lambda := func (x: int) -> void:
    print(x)
```

Note that if you want to return a value from a lambda function, an explicit return
is required (you can't omit return):

```gdscript
var lambda = func (x): return x ** 2
print(lambda.call(2)) # Prints `4`.
```

Lambda functions capture the local environment:

```gdscript
var x = 42
var lambda = func ():
    print(x) # Prints `42`.
lambda.call()
```

Warning

Local variables are captured by value once, when the lambda is created.
So they won't be updated in the lambda if reassigned in the outer function:

```gdscript
var x = 42
var lambda = func (): print(x)
lambda.call() # Prints `42`.
x = "Hello"
lambda.call() # Prints `42`.
```

Also, a lambda cannot reassign an outer local variable. After exiting the lambda,
the variable will be unchanged, because the lambda capture implicitly shadows it:

```gdscript
var x = 42
var lambda = func ():
    print(x) # Prints `42`.
    x = "Hello" # Produces the `CONFUSABLE_CAPTURE_REASSIGNMENT` warning.
    print(x) # Prints `Hello`.
lambda.call()
print(x) # Prints `42`.
```

However, if you use pass-by-reference data types (arrays, dictionaries, and objects),
then the content changes are shared until you reassign the variable:

```gdscript
var a = []
var lambda = func ():
    a.append(1)
    print(a) # Prints `[1]`.
    a = [2] # Produces the `CONFUSABLE_CAPTURE_REASSIGNMENT` warning.
    print(a) # Prints `[2]`.
lambda.call()
print(a) # Prints `[1]`.
```

### Static functions

A function can be declared static. When a function is static, it has no access to the instance member variables or self.
A static function has access to static variables. Also static functions are useful to make libraries of helper functions:

```gdscript
static func sum2(a, b):
    return a + b
```

Lambda functions cannot be declared static.

See also Static variables and Static constructor.

### Variadic functions

A variadic function is a function that can take a variable number of arguments.
Since Godot 4.5, GDScript supports variadic functions. To declare a variadic function,
you need to use the rest parameter, which collects all the excess arguments into an array.

```gdscript
func my_func(a, b = 0, ...args):
    prints(a, b, args)
func _ready():
    my_func(1)             # 1 0 []
    my_func(1, 2)          # 1 2 []
    my_func(1, 2, 3)       # 1 2 [3]
    my_func(1, 2, 3, 4)    # 1 2 [3, 4]
    my_func(1, 2, 3, 4, 5) # 1 2 [3, 4, 5]
```

A function can have at most one rest parameter, which must be the last one in the parameter list.
The rest parameter cannot have a default value. Static and lambda functions can also be variadic.

Static typing works for variadic functions too. However, typed arrays are currently not supported
as a static type of the rest parameter:

```gdscript
# You cannot specify `...values: Array[int]`.
func sum(...values: Array) -> int:
    var result := 0
    for value in values:
        assert(value is int)
        result += value
    return result
```

Note

Although you can declare functions as variadic using the rest parameter, unpacking parameters
when calling a function using spread syntax that exists in some languages ​​(JavaScript, PHP)
is currently not supported in GDScript. However, you can use callv() to call a function
with an array of arguments:

```gdscript
func test_func(...args):
    #log_data(...args) # This won't work.
    log_data.callv(args) # This will work.
func log_data(...values):
    # You should use `callv()` if you want to pass `values` as the argument list,
    # rather than passing the array as the first argument.
    prints.callv(values)
    # You can use array concatenation to prepend/append the argument list.
    write_data.callv(["user://log.txt"] + values)
func write_data(path, ...values):
    # ...
```

### Abstract functions

See Abstract classes and methods.

## Statements and control flow

Statements are standard and can be assignments, function calls, control
flow structures, etc (see below). ; as a statement separator is
entirely optional.

### Expressions

Expressions are sequences of operators and their operands in orderly fashion. An expression by itself can be a
statement too, though only calls are reasonable to use as statements since other expressions don't have side effects.

Expressions return values that can be assigned to valid targets. Operands to some operator can be another
expression. An assignment is not an expression and thus does not return any value.

Here are some examples of expressions:

```gdscript
2 + 2 # Binary operation.
-5 # Unary operation.
"okay" if x > 4 else "not okay" # Ternary operation.
x # Identifier representing variable or constant.
x.a # Attribute access.
x[4] # Subscript access.
x > 2 or x < 5 # Comparisons and logic operators.
x == y + 2 # Equality test.
do_something() # Function call.
[1, 2, 3] # Array definition.
{A = 1, B = 2} # Dictionary definition.
preload("res://icon.svg") # Preload builtin function.
self # Reference to current instance.
```

Identifiers, attributes, and subscripts are valid assignment targets. Other expressions cannot be on the left side of
an assignment.

#### self

self can be used to refer to the current instance and is often equivalent to
directly referring to symbols available in the current script. However, self
also allows you to access properties, methods, and other names that are defined
dynamically (i.e. are expected to exist in subtypes of the current class, or are
provided using _set() and/or
_get()).

```gdscript
extends Node
func _ready():
    # Compile time error, as `my_var` is not defined in the current class or its ancestors.
    print(my_var)
    # Checked at runtime, thus may work for dynamic properties or descendant classes.
    print(self.my_var)
    # Compile time error, as `my_func()` is not defined in the current class or its ancestors.
    my_func()
    # Checked at runtime, thus may work for descendant classes.
    self.my_func()
```

Warning

Beware that accessing members of child classes in the base class is often
considered a bad practice, because this blurs the area of responsibility of
any given piece of code, making the overall relationship between parts of
your game harder to reason about. Besides that, one can simply forget that
the parent class had some expectations about it's descendants.

### if/else/elif

Simple conditions are created by using the if/else/elif syntax.
Parenthesis around conditions are allowed, but not required. Given the
nature of the tab-based indentation, elif can be used instead of
else/if to maintain a level of indentation.

```gdscript
if (expression):
    statement(s)
elif (expression):
    statement(s)
else:
    statement(s)
```

Short statements can be written on the same line as the condition:

```gdscript
if 1 + 1 == 2: return 2 + 2
else:
    var x = 3 + 3
    return x
```

Sometimes, you might want to assign a different initial value based on a
boolean expression. In this case, ternary-if expressions come in handy:

```gdscript
var x = (value) if (expression) else (value)
y += 3 if y < 10 else -1
```

Ternary-if expressions can be nested to handle more than 2 cases. When nesting
ternary-if expressions, it is recommended to wrap the complete expression over
multiple lines to preserve readability:

```gdscript
var count = 0
var fruit = (
        "apple" if count == 2
        else "pear" if count == 1
        else "banana" if count == 0
        else "orange"
)
print(fruit)  # banana
# Alternative syntax with backslashes instead of parentheses (for multi-line expressions).
# Less lines required, but harder to refactor.
var fruit_alt = \
        "apple" if count == 2 \
        else "pear" if count == 1 \
        else "banana" if count == 0 \
        else "orange"
print(fruit_alt)  # banana
```

You may also wish to check if a value is contained within something. You can
use an if statement combined with the in operator to accomplish this:

```gdscript
# Check if a letter is in a string.
var text = "abc"
if 'b' in text: print("The string contains b")
# Check if a variable is contained within a node.
if "varName" in get_parent(): print("varName is defined in parent!")
```

### while

Simple loops are created by using while syntax. Loops can be broken
using break or continued using continue (which skips to the next
iteration of the loop without executing any further code in the current iteration):

```gdscript
while (expression):
    statement(s)
```

### for

To iterate through a range, such as an array or table, a for loop is
used. When iterating over an array, the current array element is stored in
the loop variable. When iterating over a dictionary, the key is stored
in the loop variable.

```gdscript
for x in [5, 7, 11]:
    statement # Loop iterates 3 times with 'x' as 5, then 7 and finally 11.
var names = ["John", "Marta", "Samantha", "Jimmy"]
for name: String in names: # Typed loop variable.
    print(name) # Prints name's content.
var dict = {"a": 0, "b": 1, "c": 2}
for i in dict:
    print(dict[i]) # Prints 0, then 1, then 2.
for i in range(3):
    statement # Similar to [0, 1, 2] but does not allocate an array.
for i in range(1, 3):
    statement # Similar to [1, 2] but does not allocate an array.
for i in range(2, 8, 2):
    statement # Similar to [2, 4, 6] but does not allocate an array.
for i in range(8, 2, -2):
    statement # Similar to [8, 6, 4] but does not allocate an array.
for c in "Hello":
    print(c) # Iterate through all characters in a String, print every letter on new line.
for i in 3:
    statement # Similar to range(3).
for i in 2.2:
    statement # Similar to range(ceil(2.2)).
```

If you want to assign values on an array as it is being iterated through, it
is best to use for i in array.size().

```gdscript
for i in array.size():
    array[i] = "Hello World"
```

The loop variable is local to the for-loop and assigning to it will not change
the value on the array. Objects passed by reference (such as nodes) can still
be manipulated by calling methods on the loop variable.

```gdscript
for string in string_array:
    string = "Hello World" # This has no effect
for node in node_array:
    node.add_to_group("Cool_Group") # This has an effect
```

### match

A match statement is used to branch execution of a program.
It's the equivalent of the switch statement found in many other languages, but offers some additional features.

Warning

match is more type strict than the == operator. For example 1 will not match 1.0. The only exception is String vs StringName matching:
for example, the String "hello" is considered equal to the StringName &"hello".

#### Basic syntax

```gdscript
match :
    :
        
     when :
        
    <...>
```

#### Crash-course for people who are familiar with switch statements

1. Replace switch with match.
2. Remove case.
3. Remove any breaks.
4. Change default to a single underscore.

#### Control flow

The patterns are matched from top to bottom.
If a pattern matches, the first corresponding block will be executed. After that, the execution continues below the match statement.

Note

The special continue behavior in match supported in 3.x was removed in Godot 4.0.

The following pattern types are available:

- Literal patternMatches a literal:
match x:
    1:
        print("We are number one!")
    2:
        print("Two are better than one!")
    "test":
        print("Oh snap! It's a string!")
- Expression patternMatches a constant expression, an identifier, or an attribute access (A.B):
match typeof(x):
    TYPE_FLOAT:
        print("float")
    TYPE_STRING:
        print("text")
    TYPE_ARRAY:
        print("array")
- Wildcard patternThis pattern matches everything. It's written as a single underscore.
It can be used as the equivalent of the default in a switch statement in other languages:
match x:
    1:
        print("It's one!")
    2:
        print("It's one times two!")
    _:
        print("It's not 1 or 2. I don't care to be honest.")
- Binding patternA binding pattern introduces a new variable. Like the wildcard pattern, it matches everything - and also gives that value a name.
It's especially useful in array and dictionary patterns:
match x:
    1:
        print("It's one!")
    2:
        print("It's one times two!")
    var new_var:
        print("It's not 1 or 2, it's ", new_var)
- Array patternMatches an array. Every single element of the array pattern is a pattern itself, so you can nest them.
The length of the array is tested first, it has to be the same size as the pattern, otherwise the pattern doesn't match.
Open-ended array: An array can be bigger than the pattern by making the last subpattern ...
Every subpattern has to be comma-separated.
match x:
    []:
        print("Empty array")
    [1, 3, "test", null]:
        print("Very specific array")
    [var start, _, "test"]:
        print("First element is ", start, ", and the last is \"test\"")
    [42, ..]:
        print("Open ended array")
- Dictionary patternWorks in the same way as the array pattern. Every key has to be a constant pattern.
The size of the dictionary is tested first, it has to be the same size as the pattern, otherwise the pattern doesn't match.
Open-ended dictionary: A dictionary can be bigger than the pattern by making the last subpattern ...
Every subpattern has to be comma separated.
If you don't specify a value, then only the existence of the key is checked.
A value pattern is separated from the key pattern with a :.
match x:
    {}:
        print("Empty dict")
    {"name": "Dennis"}:
        print("The name is Dennis")
    {"name": "Dennis", "age": var age}:
        print("Dennis is ", age, " years old.")
    {"name", "age"}:
        print("Has a name and an age, but it's not Dennis :(")
    {"key": "godotisawesome", ..}:
        print("I only checked for one entry and ignored the rest")
- Multiple patternsYou can also specify multiple patterns separated by a comma. These patterns aren't allowed to have any bindings in them.
match x:
    1, 2, 3:
        print("It's 1 - 3")
    "Sword", "Splash potion", "Fist":
        print("Yep, you've taken damage")

#### Pattern guards

A pattern guard is an optional condition that follows the pattern list
and allows you to make additional checks before choosing a match branch.
Unlike a pattern, a pattern guard can be an arbitrary expression.

Only one branch can be executed per match. Once a branch is chosen, the rest are not checked.
If you want to use the same pattern for multiple branches or to prevent choosing a branch with too general pattern,
you can specify a pattern guard after the list of patterns with the when keyword:

```gdscript
match point:
    [0, 0]:
        print("Origin")
    [_, 0]:
        print("Point on X-axis")
    [0, _]:
        print("Point on Y-axis")
    [var x, var y] when y == x:
        print("Point on line y = x")
    [var x, var y] when y == -x:
        print("Point on line y = -x")
    [var x, var y]:
        print("Point (%s, %s)" % [x, y])
```

- If there is no matching pattern for the current branch, the pattern guard
is not evaluated and the patterns of the next branch are checked.
- If a matching pattern is found, the pattern guard is evaluated.

If it's true, then the body of the branch is executed and match ends.
If it's false, then the patterns of the next branch are checked.
  - If it's true, then the body of the branch is executed and match ends.
  - If it's false, then the patterns of the next branch are checked.

## Classes

By default, all script files are unnamed classes. In this case, you can only
reference them using the file's path, using either a relative or an absolute
path. For example, if you name a script file character.gd:

```gdscript
# Inherit from 'character.gd'.
extends "res://path/to/character.gd"
# Load character.gd and create a new node instance from it.
var Character = load("res://path/to/character.gd")
var character_node = Character.new()
```

### Registering named classes

You can give your class a name to register it as a new type in Godot's
editor. For that, you use the class_name keyword. You can optionally use
the @icon annotation with a path to an image, to use it as an icon. Your
class will then appear with its new icon in the editor:

```gdscript
# item.gd
@icon("res://interface/icons/item.png")
class_name Item
extends Node
```

![../../../_images/class_name_editor_register_example.png](../../../_images/class_name_editor_register_example.png)

Tip

SVG images that are used as custom node icons should have the
Editor > Scale With Editor Scale and Editor > Convert Icons With Editor Theme
import options enabled. This allows
icons to follow the editor's scale and theming settings if the icons are designed with
the same color palette as Godot's own icons.

Here's a class file example:

```gdscript
# Saved as a file named 'character.gd'.
class_name Character
var health = 5
func print_health():
    print(health)
func print_this_script_three_times():
    print(get_script())
    print(ResourceLoader.load("res://character.gd"))
    print(Character)
```

If you want to use extends too, you can keep both on the same line:

```gdscript
class_name MyNode extends Node
```

Named classes are globally registered, which means they become available to use
in other scripts without the need to load or preload them:

```gdscript
var player
func _ready():
    player = Character.new()
```

Note

Godot initializes non-static variables every time you create an instance,
and this includes arrays and dictionaries. This is in the spirit of thread safety,
since scripts can be initialized in separate threads without the user knowing.

Warning

The Godot editor will hide these custom classes with names that begin with the prefix
"Editor" in the 'Create New Node' or 'Create New Scene' dialog windows. The classes
are available for instantiation at runtime via their class names, but are
automatically hidden by the editor windows along with the built-in editor nodes used
by the Godot editor.

### Abstract classes and methods

Since Godot 4.5, you can define abstract classes and methods using
the @abstract annotation.

An abstract class is a class that cannot be instantiated directly.
Instead, it is meant to be inherited by other classes. Attempting to instantiate
an abstract class will result in an error.

An abstract method is a method that has no implementation. Therefore, a newline
or a semicolon is expected after the function header. This defines a contract that
inheriting classes must conform to, because the method signature must be compatible
when overriding.

Inheriting classes must either provide implementations for all abstract methods,
or the inheriting class must be marked as abstract. If a class has at least one
abstract method (either its own or an unimplemented inherited one),
then it must also be marked as abstract. However, the reverse is not true:
an abstract class is allowed to have no abstract methods.

Tip

If you want to declare a method as optional to be overridden, you should use
a non-abstract method and provide a default implementation.

For example, you could have an abstract class called Shape that defines
an abstract method called draw(). You can then create subclasses like Circle
and Square that implement the draw() method in their own way.
This allows you to define a common interface for all shapes without
having to implement all the details in the abstract class itself:

```gdscript
@abstract class Shape:
    @abstract func draw()
# This is a concrete (non-abstract) subclass of Shape.
# You **must** implement all abstract methods in concrete classes.
class Circle extends Shape:
    func draw():
        print("Drawing a circle.")
class Square extends Shape:
    func draw():
        print("Drawing a square.")
```

Both inner classes and classes created using class_name can be abstract.
This example creates two abstract classes, one of which is a subclass of another
abstract class:

```gdscript
@abstract
class_name AbstractClass
extends Node
@abstract class AbstractInnerClass:
    func _ready():
        pass
# This is an example of a concrete subclass of `AbstractInnerClass`.
# This class can be instantiated using `AbstractClass.ConcreteInnerClass.new()`
# in other scripts, even though it's part of an abstract `class_name` script.
class ConcreteInnerClass extends AbstractInnerClass:
    func _ready():
        print("Concrete class ready.")
```

Warning

Since an abstract class cannot be instantiated, it is not possible to attach
an abstract class to a node. If you attempt to do so, the engine will print
an error when running the scene:

```
Cannot set object script. Script '' should not be abstract.
```

Unnamed classes can also be defined as abstract, the @abstract annotation
must precede extends:

```gdscript
@abstract
extends Node
```

### Inheritance

A class (stored as a file) can inherit from:

- A global class.
- Another class file.
- An inner class inside another class file.

Multiple inheritance is not allowed.

Inheritance uses the extends keyword:

```gdscript
# Inherit/extend a globally available class.
extends SomeClass
# Inherit/extend a named class file.
extends "somefile.gd"
# Inherit/extend an inner class in another file.
extends "somefile.gd".SomeInnerClass
```

Note

If inheritance is not explicitly defined, the class will default to inheriting
RefCounted.

To check if a given instance inherits from a given class,
the is keyword can be used:

```gdscript
# Cache the enemy class.
const Enemy = preload("enemy.gd")
# [...]
# Use 'is' to check inheritance.
if entity is Enemy:
    entity.apply_damage()
```

To call a function in a super class (i.e. one extend-ed in your current
class), use the super keyword:

```gdscript
super(args)
```

This is especially useful because functions in extending classes replace
functions with the same name in their super classes. If you still want to
call them, you can use super:

```gdscript
func some_func(x):
    super(x) # Calls the same function on the super class.
```

If you need to call a different function from the super class, you can specify
the function name with the attribute operator:

```gdscript
func overriding():
    return 0 # This overrides the method in the base class.
func dont_override():
    return super.overriding() # This calls the method as defined in the base class.
```

Warning

One of the common misconceptions is trying to override non-virtual engine methods
such as get_class(), queue_free(), etc. This is not supported for technical reasons.

In Godot 3, you can shadow engine methods in GDScript, and it will work if you call this method in GDScript.
However, the engine will not execute your code if the method is called inside the engine on some event.

In Godot 4, even shadowing may not always work, as GDScript optimizes native method calls.
Therefore, we added the NATIVE_METHOD_OVERRIDE warning, which is treated as an error by default.
We strongly advise against disabling or ignoring the warning.

Note that this does not apply to virtual methods such as _ready(), _process() and others
(marked with the virtual qualifier in the documentation and the names start with an underscore).
These methods are specifically for customizing engine behavior and can be overridden in GDScript.
Signals and notifications can also be useful for these purposes.

### Class constructor

The class constructor, called on class instantiation, is named _init. If you
want to call the base class constructor, you can also use the super syntax.
Note that every class has an implicit constructor that is always called
(defining the default values of class variables). super is used to call the
explicit constructor:

```gdscript
func _init(arg):
   super("some_default", arg) # Call the custom base constructor.
```

This is better explained through examples. Consider this scenario:

```gdscript
# state.gd (inherited class).
var entity = null
var message = null
func _init(e = null):
    entity = e
func enter(m):
    message = m
# idle.gd (inheriting class).
extends "state.gd"
func _init(e = null, m = null):
    super(e)
    # Do something with 'e'.
    message = m
```

There are a few things to keep in mind here:

1. If the inherited class (state.gd) defines an _init constructor that takes
arguments (e in this case), then the inheriting class (idle.gd) must
define _init as well and pass appropriate parameters to _init from state.gd.
2. idle.gd can have a different number of arguments than the base class state.gd.
3. In the example above, e passed to the state.gd constructor is the same e passed
in to idle.gd.
4. If idle.gd's _init constructor takes 0 arguments, it still needs to pass some value
to the state.gd base class, even if it does nothing. This brings us to the fact that you
can pass expressions to the base constructor as well, not just variables, e.g.:

```gdscript
# idle.gd
func _init():
    super(5)
```

### Static constructor

A static constructor is a static function _static_init that is called automatically
when the class is loaded, after the static variables have been initialized:

```gdscript
static var my_static_var = 1
static func _static_init():
    my_static_var = 2
```

A static constructor cannot take arguments and must not return any value.

### Inner classes

A class file can contain inner classes. Inner classes are defined using the
class keyword. They are instanced using the ClassName.new()
function.

```gdscript
# Inside a class file.
# An inner class in this class file.
class SomeInnerClass:
    var a = 5
    func print_value_of_a():
        print(a)
# This is the constructor of the class file's main class.
func _init():
    var c = SomeInnerClass.new()
    c.print_value_of_a()
```

### Classes as resources

Classes stored as files are treated as GDScripts. They
must be loaded from disk to access them in other classes. This is done using
either the load or preload functions (see below). Instancing of a loaded
class resource is done by calling the new function on the class object:

```gdscript
# Load the class resource when calling load().
var MyClass = load("myclass.gd")
# Preload the class only once at compile time.
const MyClass = preload("myclass.gd")
func _init():
    var a = MyClass.new()
    a.some_function()
```

## Exports

Note

Documentation about exports has been moved to GDScript exported properties.

## Properties (setters and getters)

Sometimes, you want a class' member variable to do more than just hold data and actually perform
some validation or computation whenever its value changes. It may also be desired to
encapsulate its access in some way.

For this, GDScript provides a special syntax to define properties using the set and get
keywords after a variable declaration. Then you can define a code block that will be executed
when the variable is accessed or assigned.

Example:

```gdscript
var milliseconds: int = 0
var seconds: int:
    get:
        return milliseconds / 1000
    set(value):
        milliseconds = value * 1000
```

Note

Unlike setget in previous Godot versions, set and get methods are always called (except as noted below),
even when accessed inside the same class (with or without prefixing with self.). This makes the behavior
consistent. If you need direct access to the value, use another variable for direct access and make the property
code use that name.

### Alternative syntax

Also there is another notation to use existing class functions if you want to split the code from the variable declaration
or you need to reuse the code across multiple properties (but you can't distinguish which property the setter/getter is being called for):

```gdscript
var my_prop:
    get = get_my_prop, set = set_my_prop
```

This can also be done in the same line:

```gdscript
var my_prop: get = get_my_prop, set = set_my_prop
```

The setter and getter must use the same notation, mixing styles for the same variable is not allowed.

Note

You cannot specify type hints for inline setters and getters. This is done on purpose to reduce the boilerplate.
If the variable is typed, then the setter's argument is automatically of the same type, and the getter's return value must match it.
Separated setter/getter functions can have type hints, and the type must match the variable's type or be a wider type.

### When setter/getter is not called

When a variable is initialized, the value of the initializer will be written directly to the variable.
Including if the @onready annotation is applied to the variable.

Using the variable's name to set it inside its own setter or to get it inside its own getter will directly access the underlying member,
so it won't generate infinite recursion and saves you from explicitly declaring another variable:

```gdscript
signal changed(new_value)
var warns_when_changed = "some value":
    get:
        return warns_when_changed
    set(value):
        changed.emit(value)
        warns_when_changed = value
```

This also applies to the alternative syntax:

```gdscript
var my_prop: set = set_my_prop
func set_my_prop(value):
    my_prop = value # No infinite recursion.
```

Warning

The exception does not propagate to other functions called in the setter/getter.
For example, the following code will cause an infinite recursion:

```gdscript
var my_prop:
    set(value):
        set_my_prop(value)
func set_my_prop(value):
    my_prop = value # Infinite recursion, since `set_my_prop()` is not the setter.
```

## Tool mode

By default, scripts don't run inside the editor and only the exported
properties can be changed. In some cases, it is desired that they do run
inside the editor (as long as they don't execute game code or manually
avoid doing so). For this, the @tool annotation exists and must be
placed at the top of the file:

```gdscript
@tool
extends Button
func _ready():
    print("Hello")
```

See Running code in the editor for more information.

Warning

Be cautious when freeing nodes with queue_free() or free()
in a tool script (especially the script's owner itself). As tool
scripts run their code in the editor, misusing them may lead to
crashing the editor.

## Memory management

Godot implements reference counting to free certain instances that are no longer
used, instead of a garbage collector, or requiring purely manual management.
Any instance of the RefCounted class (or any class that inherits
it, such as Resource) will be freed automatically when no longer
in use. For an instance of any class that is not a RefCounted
(such as Node or the base Object type), it will
remain in memory until it is deleted with free() (or queue_free()
for Nodes).

Note

If a Node is deleted via free() or queue_free(),
all of its children will also recursively be deleted.

To avoid reference cycles that can't be freed, a WeakRef
function is provided for creating weak references, which allow access
to the object without preventing a RefCounted from freeing.
Here is an example:

```gdscript
extends Node
var my_file_ref
func _ready():
    var f = FileAccess.open("user://example_file.json", FileAccess.READ)
    my_file_ref = weakref(f)
    # the FileAccess class inherits RefCounted, so it will be freed when not in use
    # the WeakRef will not prevent f from being freed when other_node is finished
    other_node.use_file(f)
func _this_is_called_later():
    var my_file = my_file_ref.get_ref()
    if my_file:
        my_file.close()
```

Alternatively, when not using references, the
is_instance_valid(instance) can be used to check if an object has been
freed.

## Signals

Signals are a tool to emit messages from an object that other objects can react
to. To create custom signals for a class, use the signal keyword.

```gdscript
extends Node
# A signal named health_depleted.
signal health_depleted
```

Note

Signals are a Callback [https://en.wikipedia.org/wiki/Callback_(computer_programming)]
mechanism. They also fill the role of Observers, a common programming
pattern. For more information, read the Observer tutorial [https://gameprogrammingpatterns.com/observer.html] in the
Game Programming Patterns ebook.

You can connect these signals to methods the same way you connect built-in
signals of nodes like Button or RigidBody3D.

In the example below, we connect the health_depleted signal from a
Character node to a Game node. When the Character node emits the
signal, the game node's _on_character_health_depleted is called:

```gdscript
# game.gd
func _ready():
    var character_node = get_node('Character')
    character_node.health_depleted.connect(_on_character_health_depleted)
func _on_character_health_depleted():
    get_tree().reload_current_scene()
```

You can emit as many arguments as you want along with a signal.

Here is an example where this is useful. Let's say we want a life bar on screen
to react to health changes with an animation, but we want to keep the user
interface separate from the player in our scene tree.

In our character.gd script, we define a health_changed signal and emit
it with Signal.emit(), and from
a Game node higher up our scene tree, we connect it to the Lifebar using
the Signal.connect() method:

```gdscript
# character.gd
...
signal health_changed
func take_damage(amount):
    var old_health = health
    health -= amount
    # We emit the health_changed signal every time the
    # character takes damage.
    health_changed.emit(old_health, health)
...
```

```gdscript
# lifebar.gd
# Here, we define a function to use as a callback when the
# character's health_changed signal is emitted.
...
func _on_Character_health_changed(old_value, new_value):
    if old_value > new_value:
        progress_bar.modulate = Color.RED
    else:
        progress_bar.modulate = Color.GREEN
    # Imagine that `animate` is a user-defined function that animates the
    # bar filling up or emptying itself.
    progress_bar.animate(old_value, new_value)
...
```

In the Game node, we get both the Character and Lifebar nodes, then
connect the character, that emits the signal, to the receiver, the Lifebar
node in this case.

```gdscript
# game.gd
func _ready():
    var character_node = get_node('Character')
    var lifebar_node = get_node('UserInterface/Lifebar')
    character_node.health_changed.connect(lifebar_node._on_Character_health_changed)
```

This allows the Lifebar to react to health changes without coupling it to
the Character node.

You can write optional argument names in parentheses after the signal's definition:

```gdscript
# Defining a signal that forwards two arguments.
signal health_changed(old_value, new_value)
```

These arguments show up in the editor's Signals dock, and Godot can use them to
generate callback functions for you. However, you can still emit any number of
arguments when you emit signals; it's up to you to emit the correct values.

![../../../_images/gdscript_basics_signals_node_tab_1.png](../../../_images/gdscript_basics_signals_node_tab_1.png)

You can also create copies of GDScript Callable objects which accept additional
arguments using Callable.bind(). This
allows you to add extra information to the connection if the emitted signal
itself doesn't give you access to all the data that you need.

When the signal is emitted, the callback method receives the bound values, in
addition to those provided by the signal.

Building on the example above, let's say we want to display a log of the damage
taken by each character on the screen, like Player1 took 22 damage.. The
health_changed signal doesn't give us the name of the character that took
damage. So when we connect the signal to the in-game console, we can add the
character's name using the bind method:

```gdscript
# game.gd
func _ready():
    var character_node = get_node('Character')
    var battle_log_node = get_node('UserInterface/BattleLog')
    character_node.health_changed.connect(battle_log_node._on_Character_health_changed.bind(character_node.name))
```

Our BattleLog node receives each bound element as an extra argument:

```gdscript
# battle_log.gd
func _on_Character_health_changed(old_value, new_value, character_name):
    if not new_value <= old_value:
        return
    var damage = old_value - new_value
    label.text += character_name + " took " + str(damage) + " damage."
```

### Awaiting signals or coroutines

The await keyword can be used to create coroutines [https://en.wikipedia.org/wiki/Coroutine]
which wait until a signal is emitted before continuing execution. Using the await keyword with a signal or a
call to a function that is also a coroutine will immediately return the control to the caller. When the signal is
emitted (or the called coroutine finishes), it will resume execution from the point on where it stopped.

For example, to stop execution until the user presses a button, you can do something like this:

```gdscript
func wait_confirmation():
    print("Prompting user")
    await $Button.button_up # Waits for the button_up signal from Button node.
    print("User confirmed")
    return true
```

In this case, the wait_confirmation becomes a coroutine, which means that the caller also needs to await it:

```gdscript
func request_confirmation():
    print("Will ask the user")
    var confirmed = await wait_confirmation()
    if confirmed:
        print("User confirmed")
    else:
        print("User cancelled")
```

Note that requesting a coroutine's return value without await will trigger an error:

```gdscript
func wrong():
    var confirmed = wait_confirmation() # Will give an error.
```

However, if you don't depend on the result, you can just call it asynchronously, which won't stop execution and won't
make the current function a coroutine:

```gdscript
func okay():
    wait_confirmation()
    print("This will be printed immediately, before the user press the button.")
```

If you use await with an expression that isn't a signal nor a coroutine, the value will be returned immediately and the
function won't give the control back to the caller:

```gdscript
func no_wait():
    var x = await get_five()
    print("This doesn't make this function a coroutine.")
func get_five():
    return 5
```

This also means that returning a signal from a function that isn't a coroutine will make the caller await that signal:

```gdscript
func get_signal():
    return $Button.button_up
func wait_button():
    await get_signal()
    print("Button was pressed")
```

Note

Unlike yield in previous Godot versions, you cannot obtain the function state object.
This is done to ensure type safety.
With this type safety in place, a function cannot say that it returns an int while it actually returns a function state object
during runtime.

You can store the arguments passed to the signal's parameters. If there is only one parameter, the awaited value will have the same type as the argument:

```gdscript
func toggled():
    var signal_args = await $Button.toggled
    assert(typeof(signal_args) == TYPE_BOOL)
```

If there is more than one parameter, the awaited value will be of type Array:

```gdscript
func request_completed():
    var signal_args = await $HTTPRequest.request_completed
    assert(typeof(signal_args) == TYPE_ARRAY)
```

Otherwise, the awaited value will be null:

```gdscript
func button_up():
    var signal_args = await $Button.button_up
    assert(signal_args == null)
```

## Assert keyword

The assert keyword can be used to check conditions in debug builds. These
assertions are ignored in non-debug builds. This means that the expression
passed as argument won't be evaluated in a project exported in release mode.
Due to this, assertions must not contain expressions that have
side effects. Otherwise, the behavior of the script would vary
depending on whether the project is run in a debug build.

```gdscript
# Check that 'i' is 0. If 'i' is not 0, an assertion error will occur.
assert(i == 0)
```

When running a project from the editor, the project will be paused if an
assertion error occurs.

You can optionally pass a custom error message to be shown if the assertion fails:

```gdscript
assert(enemy_power < 256, "Enemy is too powerful!")
```
# GDScript: An introduction to dynamic languages

## About

This tutorial aims to be a quick reference for how to use GDScript more
efficiently. It focuses on common cases specific to the language, but
also covers a lot of information on dynamically typed languages.

It's meant to be especially useful for programmers with little or no previous
experience with dynamically typed languages.

## Dynamic nature

### Pros & cons of dynamic typing

GDScript is a Dynamically Typed language. As such, its main advantages
are that:

- The language is easy to get started with.
- Most code can be written and changed quickly and without hassle.
- The code is easy to read (little clutter).
- No compilation is required to test.
- Runtime is tiny.
- It has duck-typing and polymorphism by nature.

While the main disadvantages are:

- Less performance than statically typed languages.
- More difficult to refactor (symbols can't be traced).
- Some errors that would typically be detected at compile time in
statically typed languages only appear while running the code
(because expression parsing is more strict).
- Less flexibility for code-completion (some variable types are only
known at runtime).

This, translated to reality, means that Godot used with GDScript is a combination
designed to create games quickly and efficiently. For games that are very
computationally intensive and can't benefit from the engine built-in
tools (such as the Vector types, Physics Engine, Math library, etc), the
possibility of using C++ is present too. This allows you to still create most of the
game in GDScript and add small bits of C++ in the areas that need
a performance boost.

### Variables & assignment

All variables in a dynamically typed language are "variant"-like. This
means that their type is not fixed, and is only modified through
assignment. Example:

Static:

```cpp
int a; // Value uninitialized.
a = 5; // This is valid.
a = "Hi!"; // This is invalid.
```

Dynamic:

```gdscript
var a # 'null' by default.
a = 5 # Valid, 'a' becomes an integer.
a = "Hi!" # Valid, 'a' changed to a string.
```

### As function arguments:

Functions are of dynamic nature too, which means they can be called with
different arguments, for example:

Static:

```cpp
void print_value(int value) {
    printf("value is %i\n", value);
}
[..]
print_value(55); // Valid.
print_value("Hello"); // Invalid.
```

Dynamic:

```gdscript
func print_value(value):
    print(value)
[..]
print_value(55) # Valid.
print_value("Hello") # Valid.
```

### Pointers & referencing:

In static languages, such as C or C++ (and to some extent Java and C#),
there is a distinction between a variable and a pointer/reference to a
variable. The latter allows the object to be modified by other functions
by passing a reference to the original one.

In C# or Java, everything not a built-in type (int, float, sometimes
String) is always a pointer or a reference. References are also
garbage-collected automatically, which means they are erased when no
longer used. Dynamically typed languages tend to use this memory model,
too. Some Examples:

- C++:

```cpp
void use_class(SomeClass *instance) {
    instance->use();
}
void do_something() {
    SomeClass *instance = new SomeClass; // Created as pointer.
    use_class(instance); // Passed as pointer.
    delete instance; // Otherwise it will leak memory.
}
```

- Java:

```
@Override
public final void use_class(SomeClass instance) {
    instance.use();
}
public final void do_something() {
    SomeClass instance = new SomeClass(); // Created as reference.
    use_class(instance); // Passed as reference.
    // Garbage collector will get rid of it when not in
    // use and freeze your game randomly for a second.
}
```

- GDScript:

```gdscript
func use_class(instance): # Does not care about class type
    instance.use() # Will work with any class that has a ".use()" method.
func do_something():
    var instance = SomeClass.new() # Created as reference.
    use_class(instance) # Passed as reference.
    # Will be unreferenced and deleted.
```

In GDScript, only base types (int, float, string and the vector types)
are passed by value to functions (value is copied). Everything else
(instances, arrays, dictionaries, etc) is passed as reference. Classes
that inherit RefCounted (the default if nothing is specified)
will be freed when not used, but manual memory management is allowed too
if inheriting manually from Object.

## Arrays

Arrays in dynamically typed languages can contain many different mixed
datatypes inside and are always dynamic (can be resized at any time).
Compare for example arrays in statically typed languages:

```cpp
int *array = new int[4]; // Create array.
array[0] = 10; // Initialize manually.
array[1] = 20; // Can't mix types.
array[2] = 40;
array[3] = 60;
// Can't resize.
use_array(array); // Passed as pointer.
delete[] array; // Must be freed.
// or
std::vector array;
array.resize(4);
array[0] = 10; // Initialize manually.
array[1] = 20; // Can't mix types.
array[2] = 40;
array[3] = 60;
array.resize(3); // Can be resized.
use_array(array); // Passed reference or value.
// Freed when stack ends.
```

And in GDScript:

```gdscript
var array = [10, "hello", 40, 60] # You can mix types.
array.resize(3) # Can be resized.
use_array(array) # Passed as reference.
# Freed when no longer in use.
```

In dynamically typed languages, arrays can also double as other
datatypes, such as lists:

```gdscript
var array = []
array.append(4)
array.append(5)
array.pop_front()
```

Or unordered sets:

```gdscript
var a = 20
if a in [10, 20, 30]:
    print("We have a winner!")
```

## Dictionaries

Dictionaries are a powerful tool in dynamically typed languages. In
GDScript, untyped dictionaries can be used for many cases where a statically
typed language would tend to use another data structure.

Dictionaries can map any value to any other value with complete
disregard for the datatype used as either key or value. Contrary to
popular belief, they are efficient because they can be implemented
with hash tables. They are, in fact, so efficient that some languages
will go as far as implementing arrays as dictionaries.

Example of Dictionary:

```gdscript
var d = {"name": "John", "age": 22}
print("Name: ", d["name"], " Age: ", d["age"])
```

Dictionaries are also dynamic, keys can be added or removed at any point
at little cost:

```gdscript
d["mother"] = "Rebecca" # Addition.
d["age"] = 11 # Modification.
d.erase("name") # Removal.
```

In most cases, two-dimensional arrays can often be implemented more
easily with dictionaries. Here's a battleship game example:

```gdscript
# Battleship Game
const SHIP = 0
const SHIP_HIT = 1
const WATER_HIT = 2
var board = {}
func initialize():
    board[Vector2(1, 1)] = SHIP
    board[Vector2(1, 2)] = SHIP
    board[Vector2(1, 3)] = SHIP
func missile(pos):
    if pos in board: # Something at that position.
        if board[pos] == SHIP: # There was a ship! hit it.
            board[pos] = SHIP_HIT
        else:
            print("Already hit here!") # Hey dude you already hit here.
    else: # Nothing, mark as water.
        board[pos] = WATER_HIT
func game():
    initialize()
    missile(Vector2(1, 1))
    missile(Vector2(5, 8))
    missile(Vector2(2, 3))
```

Dictionaries can also be used as data markup or quick structures. While
GDScript's dictionaries resemble python dictionaries, it also supports Lua
style syntax and indexing, which makes it useful for writing initial
states and quick structs:

```gdscript
# Same example, lua-style support.
# This syntax is a lot more readable and usable.
# Like any GDScript identifier, keys written in this form cannot start
# with a digit.
var d = {
    name = "John",
    age = 22
}
print("Name: ", d.name, " Age: ", d.age) # Used "." based indexing.
# Indexing
d["mother"] = "Rebecca"
d.mother = "Caroline" # This would work too to create a new key.
```

## For & while

Iterating using the C-style for loop in C-derived languages can be quite complex:

```cpp
const char** strings = new const char*[50];
[..]
for (int i = 0; i < 50; i++) {
    printf("Value: %c Index: %d\n", strings[i], i);
}
// Even in STL:
std::list strings;
[..]
for (std::string::const_iterator it = strings.begin(); it != strings.end(); it++) {
    std::cout << *it << std::endl;
}
```

Because of this, GDScript makes the opinionated decision to have a for-in loop over iterables instead:

```gdscript
for s in strings:
    print(s)
```

Container datatypes (arrays and dictionaries) are iterable. Dictionaries
allow iterating the keys:

```gdscript
for key in dict:
    print(key, " -> ", dict[key])
```

Iterating with indices is also possible:

```gdscript
for i in range(strings.size()):
    print(strings[i])
```

The range() function can take 3 arguments:

```gdscript
range(n) # Will count from 0 to n in steps of 1. The parameter n is exclusive.
range(b, n) # Will count from b to n in steps of 1. The parameters b is inclusive. The parameter n is exclusive.
range(b, n, s) # Will count from b to n, in steps of s. The parameters b is inclusive. The parameter n is exclusive.
```

Some examples involving C-style for loops:

```cpp
for (int i = 0; i < 10; i++) {}
for (int i = 5; i < 10; i++) {}
for (int i = 5; i < 10; i += 2) {}
```

Translate to:

```gdscript
for i in range(10):
    pass
for i in range(5, 10):
    pass
for i in range(5, 10, 2):
    pass
```

And backwards looping done through a negative counter:

```gdscript
for (int i = 10; i > 0; i--) {}
```

Becomes:

```gdscript
for i in range(10, 0, -1):
    pass
```

## While

while() loops are the same everywhere:

```gdscript
var i = 0
while i < strings.size():
    print(strings[i])
    i += 1
```

## Custom iterators

You can create custom iterators in case the default ones don't quite meet your
needs by overriding _iter_init(), _iter_next(), and _iter_get()
functions in your script. An example implementation of a forward iterator follows:

```gdscript
class ForwardIterator:
    var _start
    var _end
    var _increment
    func _init(start, end, increment):
        _start = start
        _end = end
        _increment = increment
    func _should_continue(current):
        return current < _end
    func _iter_init(iter):
        # Initialize the state to store the current value.
        iter[0] = _start
        return _should_continue(iter[0])
    func _iter_next(iter):
        iter[0] += _increment
        return _should_continue(iter[0])
    func _iter_get(iter):
        # The state is not wrapped in an array for `_iter_get()`.
        # The iteration value is the same as the state.
        return iter
```

And it can be used like any other iterator:

```gdscript
var itr = ForwardIterator.new(0, 6, 2)
for i in itr:
    print(i) # Will print 0, 2, and 4.
```

It is possible but discouraged to store the state in a member variable.
Multiple states are necessary in cases such as nested loops where the same
iterator instance is used simultaneously. The iter parameter in
_iter_init() and _iter_next() is a single-element array so that updates
can persist. Whereas in _iter_get(), the state is is not wrapped because it
is supposed to be read-only.

Returning true from _iter_init() and _iter_next() indicates that the
iterator is valid. Returning false will terminate the loop.

For more details see _iter_init(),
_iter_next(), and
_iter_get().

## Duck typing

One of the most difficult concepts to grasp when moving from a
statically typed language to a dynamic one is duck typing. Duck typing
makes overall code design much simpler and straightforward to write, but
it's not obvious how it works.

As an example, imagine a situation where a big rock is falling down a
tunnel, smashing everything on its way. The code for the rock, in a
statically typed language would be something like:

```cpp
void BigRollingRock::on_object_hit(Smashable *entity) {
    entity->smash();
}
```

This way, everything that can be smashed by a rock would have to
inherit Smashable. If a character, enemy, piece of furniture, small rock
were all smashable, they would need to inherit from the class Smashable,
possibly requiring multiple inheritance. If multiple inheritance was
undesired, then they would have to inherit a common class like Entity.
Yet, it would not be very elegant to add a virtual method smash() to
Entity only if a few of them can be smashed.

With dynamically typed languages, this is not a problem. Duck typing
makes sure you only have to define a smash() function where required
and that's it. No need to consider inheritance, base classes, etc.

```gdscript
func _on_object_hit(object):
    object.smash()
```

And that's it. If the object that hit the big rock has a smash() method,
it will be called. No need for inheritance or polymorphism. Dynamically
typed languages only care about the instance having the desired method
or member, not what it inherits or the class type. The definition of
Duck Typing should make this clearer:

"When I see a bird that walks like a duck and swims like a duck and
quacks like a duck, I call that bird a duck"

In this case, it translates to:

"If the object can be smashed, don't care what it is, just smash it."

Yes, we should call it Hulk typing instead.

It's possible that the object being hit doesn't have a smash() function.
Some dynamically typed languages simply ignore a method call when it
doesn't exist, but GDScript is stricter, so checking if the function
exists is desirable:

```gdscript
func _on_object_hit(object):
    if object.has_method("smash"):
        object.smash()
```

Then, define that method and anything the rock touches can be smashed.
# GDScript exported properties

In Godot, class members can be exported. This means their value gets saved along
with the resource (such as the scene) they're
attached to, and get transferred over when using RPCs.
They will also be available for editing in the property editor. Exporting is done by using
the @export annotation.

```gdscript
@export var number: int = 5
```

In that example the value 5 will be saved and visible in the property editor.

An exported variable must be initialized to a constant expression or have a type specifier
in the variable. Some of the export annotations have a specific type and don't need the variable to be typed (see the
Examples section below).

One of the fundamental benefits of exporting member variables is to have
them visible and editable in the editor. This way, artists and game designers
can modify values that later influence how the program runs. For this, a
special export syntax is provided. Additionally, documentation comments can be
used for tooltip descriptions, visible on mouse over.

Note

Exporting properties can also be done in other languages such as C#.
The syntax varies depending on the language. See C# exported properties
for information on C# exports.

## Basic use

If the exported value assigns a constant or constant expression,
the type will be inferred and used in the editor.

```gdscript
@export var number = 5
```

If there's no default value, you can add a type to the variable.

```gdscript
@export var number: int
```

Resources and nodes can be exported.

```gdscript
@export var resource: Resource
@export var node: Node
```

Even if a script is not executed in the editor, exported properties
can still be edited. However, getters and setters will only be used
if the script is in Tool mode.

## Grouping exports

It is possible to group your exported properties inside the Inspector
with the @export_group
annotation. Every exported property after this annotation will be added to
the group. Start a new group or use @export_group("") to break out.

```gdscript
@export_group("My Properties")
@export var number = 3
```

The second argument of the annotation can be used to only group properties
with the specified prefix.

Groups cannot be nested, use @export_subgroup
to create subgroups within a group.

```gdscript
@export_subgroup("Extra Properties")
@export var string = ""
@export var flag = false
```

You can also change the name of your main category, or create additional
categories in the property list with the @export_category
annotation.

```gdscript
@export_category("Main Category")
@export var number = 3
@export var string = ""
@export_category("Extra Category")
@export var flag = false
```

Note

The list of properties is organized based on the class inheritance and
new categories break that expectation. Use them carefully, especially
when creating projects for public use.

## Strings as paths

String as a path to a file. See @export_file.

```gdscript
@export_file var f
```

String as a path to a directory. See @export_dir.

```gdscript
@export_dir var f
```

String as a path to a file, custom filter provided as hint. See again @export_file.

```gdscript
@export_file("*.txt") var f
```

Using paths in the global filesystem is also possible,
but only in scripts in tool mode.

String as a path to a PNG file in the global filesystem. See @export_global_file.

```gdscript
@export_global_file("*.png") var tool_image
```

String as a path to a directory in the global filesystem. See @export_global_dir.

```gdscript
@export_global_dir var tool_dir
```

The multiline annotation tells the editor to show a large input
field for editing over multiple lines. See @export_multiline.

```gdscript
@export_multiline var text
```

## Strings as input actions

String as an input action defined in the project's input map.

```gdscript
@export_custom(PROPERTY_HINT_INPUT_NAME) var my_input
```

String as an input action defined in the project's input map, plus default
built-in values such as ui_accept and ui_cancel.

```gdscript
@export_custom(PROPERTY_HINT_INPUT_NAME, "show_builtin") var my_input
```

String as an input action defined in the project's input map, plus arbitrary
values that can manually be entered.

```gdscript
@export_custom(PROPERTY_HINT_INPUT_NAME, "loose_mode") var my_input
```

String as an input action defined in the project's input map, plus default
built-in values such as ui_accept and ui_cancel and arbitrary values
that can manually be entered.

```gdscript
@export_custom(PROPERTY_HINT_INPUT_NAME, "show_builtin,loose_mode") var my_input
```

## Limiting editor input ranges

See @export_range for all of the following.

Allow integer values from 0 to 20.

```gdscript
@export_range(0, 20) var i
```

Allow integer values from -10 to 20.

```gdscript
@export_range(-10, 20) var j
```

Allow floats from -10 to 20 and snap the value to multiples of 0.2.

```gdscript
@export_range(-10, 20, 0.2) var k: float
```

The limits can be made to affect only the slider if you add the hints "or_less"
and/or "or_greater". If either these hints are used, it will be possible for
the user to enter any value or drag the value with the mouse when not using
the slider, even if outside the specified range.

```gdscript
@export_range(0, 100, 1, "or_less", "or_greater") var l: int
```

The "exp" hint can be used to make a value have an exponential slider
instead of a linear slider. This means that when dragging the slider towards
the right, changes will become progressively faster when dragging the mouse.
This is useful to make editing values that can be either very small or very large
easier, at the cost of being less intuitive.

```gdscript
@export_range(0, 100000, 0.01, "exp") var exponential: float
```

For values that are meant to represent an easing factor, use
Floats with easing hint instead.

The "hide_slider" hint can be used to hide the horizontal bar that
appears below float properties, or the up/down arrows that appear besides
int properties:

```gdscript
@export_range(0, 1000, 0.01, "hide_slider") var no_slider: float
```

On the other hand, the "prefer_slider" hint can be used to show a horizontal
bar below int properties instead of up/down arrows:

```gdscript
@export_range(0, 100, 1, "prefer_slider") var with_slider: int
```

## Adding suffixes and handling degrees/radians

A suffix can also be defined to make the value more self-explanatory in the
inspector. For example, to define a value that is meant to be configured as
"meters" (m) by the user:

```gdscript
@export_range(0, 100, 1, "suffix:m") var m: int
```

For angles that are stored in radians but displayed as degrees to the user, use
the "radians_as_degrees" hint:

```gdscript
@export_range(0, 360, 0.1, "radians_as_degrees") var angle: float
```

This performs automatic conversion when the value is displayed or modified in
the inspector and also displays a degree (°) suffix. This approach is used
by Godot's own rotation properties throughout the editor.

If the angle is stored in degrees instead, use the "degrees" hint to display
the degree symbol while disabling the automatic degrees-to-radians conversion
when the value is modified from the inspector.

## Linking vector values together

It is possible to link vector values together. When the user adjusts one of the
vector's components, the other components are automatically adjusted
proportionally. For example, this is useful to maintain the aspect ratio of a 2D
sprite when adjusting its scale. This feature can be temporarily disabled by the
user by clicking the link icon to the right of the property.

```gdscript
# Leave the hint string empty if you don't want to add a suffix.
@export_custom(PROPERTY_HINT_LINK, "suffix:px") var vector2_linked: Vector2 = Vector2(16, 16)
```

Results in:

![Linked Vector2i property with the "px" suffix](../../../_images/gdscript_exports_linked_vector.png)

Linked Vector2i property with the "px" suffix

This hint is effective
on Vector2, Vector2i, Vector3, Vector3i, Vector4, and Vector4i. It can be used
at the same time as a property suffix, as seen in the example above.

## Floats with easing hint

Display a visual representation of the ease() function
when editing. See @export_exp_easing.

```gdscript
@export_exp_easing var transition_speed
```

## Colors

Regular color given as red-green-blue-alpha value.

```gdscript
@export var col: Color
```

Color given as red-green-blue value (alpha will always be 1). See @export_color_no_alpha.

```gdscript
@export_color_no_alpha var col: Color
```

## Nodes

Nodes can also be directly exported as properties in a script without
having to use NodePaths:

```gdscript
# Allows any node.
@export var node: Node
# Allows any node that inherits from BaseButton.
# Custom classes declared with `class_name` can also be used.
@export var some_button: BaseButton
```

Exporting NodePaths like in Godot 3.x is still possible, in case you need it:

```gdscript
@export var node_path: NodePath
var node = get_node(node_path)
```

If you want to limit the types of nodes for NodePaths, you can use the
@export_node_path
annotation:

```gdscript
@export_node_path("Button", "TouchScreenButton") var some_button
```

## Resources

```gdscript
@export var resource: Resource
```

In the Inspector, you can then drag and drop a resource file
from the FileSystem dock into the variable slot.

Opening the inspector dropdown may result in an
extremely long list of possible classes to create, however.
Therefore, if you specify an extension of Resource such as:

```gdscript
@export var resource: AnimationNode
```

The drop-down menu will be limited to AnimationNode and all
its derived classes.

Note

Using @export variables for Resource objects
makes them a dependency of the instance, meaning that all the resources
referenced by @export variables are loaded when the scene
containing the script is loaded. If you want to reference a
Resource object but load it manually when you need
it (which, for example, is often the case for
PackedScenes containing a whole level), use
@export_file or @export_file_path instead.

## Exporting bit flags

See @export_flags.

Integers used as bit flags can store multiple true/false (boolean)
values in one property. By using the @export_flags annotation, they
can be set from the editor:

```gdscript
# Set any of the given flags from the editor.
@export_flags("Fire", "Water", "Earth", "Wind") var spell_elements = 0
```

You must provide a string description for each flag. In this example, Fire
has value 1, Water has value 2, Earth has value 4 and Wind
corresponds to value 8. Usually, constants should be defined accordingly (e.g.
const ELEMENT_WIND = 8 and so on).

You can add explicit values using a colon:

```gdscript
@export_flags("Self:4", "Allies:8", "Foes:16") var spell_targets = 0
```

Only power of 2 values are valid as bit flags options. The lowest allowed value
is 1, as 0 means that nothing is selected. You can also add options that are a
combination of other flags:

```gdscript
@export_flags("Self:4", "Allies:8", "Self and Allies:12", "Foes:16")
var spell_targets = 0
```

Export annotations are also provided for the physics, render, and navigation layers defined in the project settings:

```gdscript
@export_flags_2d_physics var layers_2d_physics
@export_flags_2d_render var layers_2d_render
@export_flags_2d_navigation var layers_2d_navigation
@export_flags_3d_physics var layers_3d_physics
@export_flags_3d_render var layers_3d_render
@export_flags_3d_navigation var layers_3d_navigation
```

Using bit flags requires some understanding of bitwise operations.
If in doubt, use boolean variables instead.

## Exporting enums

See @export_enum.

Properties can be exported with a type hint referencing an enum to limit their values
to the values of the enumeration. The editor will create a widget in the Inspector, enumerating
the following as "Thing 1", "Thing 2", "Another Thing". The value will be stored as an integer.

```gdscript
enum NamedEnum {THING_1, THING_2, ANOTHER_THING = -1}
@export var x: NamedEnum
```

Integer and string properties can also be limited to a specific list of values using
the @export_enum annotation.
The editor will create a widget in the Inspector, enumerating the following as Warrior,
Magician, Thief. The value will be stored as an integer, corresponding to the index
of the selected option (i.e. 0, 1,  or 2).

```gdscript
@export_enum("Warrior", "Magician", "Thief") var character_class: int
```

You can add explicit values using a colon:

```gdscript
@export_enum("Slow:30", "Average:60", "Very Fast:200") var character_speed: int
```

If the type is String, the value will be stored as a string.

```gdscript
@export_enum("Rebecca", "Mary", "Leah") var character_name: String
```

If you want to set an initial value, you must specify it explicitly:

```gdscript
@export_enum("Rebecca", "Mary", "Leah") var character_name: String = "Rebecca"
```

## Exporting arrays

Exported arrays can have initializers, but they must be constant expressions.

If the exported array specifies a type which inherits from Resource, the array
values can be set in the inspector by dragging and dropping multiple files
from the FileSystem dock at once.

The default value must be a constant expression.

```gdscript
@export var a = [1, 2, 3]
```

Exported arrays can specify type (using the same hints as before).

```gdscript
@export var ints: Array[int] = [1, 2, 3]
# Nested typed arrays such as `Array[Array[float]]` are not supported yet.
@export var two_dimensional: Array[Array] = [[1.0, 2.0], [3.0, 4.0]]
```

You can omit the default value, but it would then be null if not assigned.

```gdscript
@export var b: Array
@export var scenes: Array[PackedScene]
```

Arrays with specified types which inherit from resource can be set by
drag-and-dropping multiple files from the FileSystem dock.

```gdscript
@export var textures: Array[Texture] = []
@export var scenes: Array[PackedScene] = []
```

Packed type arrays also work, but only initialized empty:

```gdscript
@export var vector3s = PackedVector3Array()
@export var strings = PackedStringArray()
```

Other export variants can also be used when exporting arrays:

```gdscript
@export_range(-360, 360, 0.001, "degrees") var laser_angles: Array[float] = []
@export_file("*.json") var skill_trees: Array[String] = []
@export_color_no_alpha var hair_colors = PackedColorArray()
@export_enum("Espresso", "Mocha", "Latte", "Capuccino") var barista_suggestions: Array[String] = []
```

## @export_storage

See @export_storage.

By default, exporting a property has two effects:

1. makes the property stored in the scene/resource file (PROPERTY_USAGE_STORAGE);
2. adds a field to the Inspector (PROPERTY_USAGE_EDITOR).

However, sometimes you may want to make a property serializable, but not display it
in the editor to prevent unintentional changes and cluttering the interface.

To do this you can use @export_storage.
This can be useful for @tool scripts.
Also the property value is copied when Resource.duplicate()
or Node.duplicate() is called, unlike non-exported variables.

```gdscript
var a # Not stored in the file, not displayed in the editor.
@export_storage var b # Stored in the file, not displayed in the editor.
@export var c: int # Stored in the file, displayed in the editor.
```

## @export_custom

If you need more control than what's exposed with the built-in @export
annotations, you can use @export_custom instead. This allows defining any
property hint, hint string and usage flags, with a syntax similar to the one
used by the editor for built-in nodes.

For example, this exposes the altitude property with no range limits but an
m (meter) suffix defined:

```gdscript
@export_custom(PROPERTY_HINT_NONE, "suffix:m") var altitude: float
```

The above is normally not feasible with the standard @export_range syntax,
since it requires defining a range.

See the class reference
for a list of parameters and their allowed values.

Warning

When using @export_custom, GDScript does not perform any validation on
the syntax. Invalid syntax may have unexpected behavior in the inspector.

## @export_tool_button

If you need to create a clickable inspector button, you can use @export_tool_button.
This exports a Callable property as a clickable button. When the button is pressed, the callable is called.

You can specify a custom icon name, which must match one of the icon
file names from the
editor/icons [https://github.com/godotengine/godot/tree/master/editor/icons]
folder of the Godot source repository (case-sensitive).
You can also browse the editor icons using the
Godot editor icons [https://godot-editor-icons.github.io/] website.

For example, if you wish to use Node2D.svg from that folder, you must
specify "Node2D" as the second parameter of @export_tool_button. It is
not currently possible to use custom icons from the project folder; only
built-in editor icons can be used.

This exports a button with label "Hello" and icon "Callable" (which is the
default if no icon is specified). When you press it, it will print "Hello
world!".

```gdscript
@tool
extends Node
@export_tool_button("Hello", "Callable") var hello_action = hello
func hello():
    print("Hello world!")
```

## Setting exported variables from a tool script

When changing an exported variable's value from a script in
Tool mode, the value in the inspector won't be updated
automatically. To update it, call
notify_property_list_changed()
after setting the exported variable's value.

## Reading an exported variable's value early on

If you read an exported variable's value in _init(),
it will return the default value specified in the export annotation instead of the value
that was set in the inspector. This is because assigning values from the saved scene/resource
file occurs after object initialization; until then, the default value is used.

To get the value that was set in the inspector (and therefore saved in the scene/resource file),
you need to read it after the object is constructed, such as in
Node._ready(). You can also read the value
in a setter that's defined on the exported property, which is useful in
custom resources where _ready() is not available:

```gdscript
# Set this property to 3 in the inspector.
@export var exported_variable = 2:
    set(value):
        exported_variable = value
        print("Inspector-set value: ", exported_variable)
func _init():
    print("Initial value: ", exported_variable)
```

Results in:

```
Initial value: 2
Inspector-set value: 3
```

## Advanced exports

Not every type of export can be provided on the level of the language itself to
avoid unnecessary design complexity. The following describes some more or less
common exporting features which can be implemented with a low-level API.

Before reading further, you should get familiar with the way properties are
handled and how they can be customized with
_set(),
_get(), and
_get_property_list() methods as
described in Accessing data or logic from an object.

See also

For binding properties using the above methods in C++, see
Binding properties using _set/_get/_get_property_list.

Warning

The script must operate in the @tool mode so the above methods
can work from within the editor.
# GDScript documentation comments

In GDScript, comments can be used to document your code and add descriptions to the
members of a script. There are two differences between a normal comment and a documentation
comment. Firstly, a documentation comment should start with double hash symbols
##. Secondly, it must immediately precede a script member, or for script descriptions,
be placed at the top of the script. If an exported variable is documented,
its description is used as a tooltip in the editor. This documentation can be
generated as XML files by the editor.

## Documenting a script

Comments documenting a script must come before any member documentation. A
suggested format for script documentation can be divided into three parts.

- A brief description of the script.
- Detailed description.
- Tutorials and deprecated/experimental marks.

To separate these from each other, the documentation comments use special tags.
The tag must be at the beginning of a line (ignoring preceding white space)
and must have the format @, followed by the keyword.

### Tags

Brief description | No tag. Lives at the very beginning of
the documentation section.
Description | No tag. Use one blank line to separate the description
from the brief.
Tutorial | @tutorial: https://example.com
@tutorial(The Title Here): https://example.com
Deprecated | @deprecated
@deprecated: Use [AnotherClass] instead.
Experimental | @experimental
@experimental: This class is unstable.

For example:

```gdscript
extends Node2D
## A brief description of the class's role and functionality.
##
## The description of the script, what it can do,
## and any further detail.
##
## @tutorial:             https://example.com/tutorial_1
## @tutorial(Tutorial 2): https://example.com/tutorial_2
## @experimental
```

Warning

If there is any space in between the tag name and colon, for example
@tutorial  :, it won't be treated as a valid tag and will be ignored.

Note

When the description spans multiple lines, the preceding and trailing white
spaces will be stripped and joined with a single space. To preserve the line
break use [br]. See also BBCode and class reference below.

## Documenting script members

Members that are applicable for documentation:

- Signal
- Enum
- Enum value
- Constant
- Variable
- Function
- Inner class

Documentation of a script member must immediately precede the member or its annotations
if it has any. The description can have more than one line but every line must start with
the double hash symbol ## to be considered as part of the documentation.

### Tags

Description | No tag.
Deprecated | @deprecated
@deprecated: Use [member another] instead.
Experimental | @experimental
@experimental: This method is incomplete.

For example:

```gdscript
## The description of the variable.
## @deprecated: Use [member other_var] instead.
var my_var
```

Alternatively, you can use inline documentation comments:

```gdscript
signal my_signal ## My signal.
enum MyEnum { ## My enum.
    VALUE_A = 0, ## Value A.
    VALUE_B = 1, ## Value B.
}
const MY_CONST = 1 ## My constant.
var my_var ## My variable.
func my_func(): ## My func.
    pass
class MyClass: ## My class.
    pass
```

The script documentation will update in the editor help window every time the script is updated.
If any member variable or function name starts with an underscore, it will be treated as private.
It will not appear in the documentation and will be ignored in the help window.

## Complete script example

```gdscript
extends Node2D
## A brief description of the class's role and functionality.
##
## The description of the script, what it can do,
## and any further detail.
##
## @tutorial:             https://example.com/tutorial_1
## @tutorial(Tutorial 2): https://example.com/tutorial_2
## @experimental
## The description of a signal.
signal my_signal
## This is a description of the below enum.
enum Direction {
    ## Direction up.
    UP = 0,
    ## Direction down.
    DOWN = 1,
    ## Direction left.
    LEFT = 2,
    ## Direction right.
    RIGHT = 3,
}
## The description of a constant.
const GRAVITY = 9.8
## The description of the variable v1.
var v1
## This is a multiline description of the variable v2.[br]
## The type information below will be extracted for the documentation.
var v2: int
## If the member has any annotation, the annotation should
## immediately precede it.
@export
var v3 := some_func()
## As the following function is documented, even though its name starts with
## an underscore, it will appear in the help window.
func _fn(p1: int, p2: String) -> int:
    return 0
# The below function isn't documented and its name starts with an underscore
# so it will treated as private and will not be shown in the help window.
func _internal() -> void:
    pass
## Documenting an inner class.
##
## The same rules apply here. The documentation must
## immediately precede the class definition.
##
## @tutorial: https://example.com/tutorial
## @experimental
class Inner:
    ## Inner class variable v4.
    var v4
    ## Inner class function fn.
    func fn(): pass
```

## @deprecated and @experimental tags

You can mark a class or any of its members as deprecated or experimental.
This will add the corresponding indicator in the built-in documentation viewer.
Optionally, you can provide a short message explaining why the API is not recommended.
This can be especially useful for plugin and library creators.

![../../../_images/deprecated_and_experimental_tags.png](../../../_images/deprecated_and_experimental_tags.png)

- Deprecated marks a non-recommended API that is subject to removal or incompatible change
in a future major release. Usually the API is kept for backwards compatibility.
- Experimental marks a new unstable API that may be changed or removed in the current
major branch. Using this API is not recommended in production code.

Note

While technically you can use both @deprecated and @experimental tags on the same
class/member, this is not recommended as it is against common conventions.

## BBCode and class reference

Godot's class reference supports BBCode-like tags. They add nice formatting to the text which could also
be used in the documentation. See also class reference bbcode.
Note that this is slightly different from the RichTextLabel BBCode.

Whenever you link to a member of another class, you need to specify the class name.
For links to the same class, the class name is optional and can be omitted.

Here's the list of available tags:

Tag and Description | Example | Result
[Class]
Link to class | Move the [Sprite2D]. | Move the Sprite2D.
[annotation Class.name]
Link to annotation | See [annotation @GDScript.@rpc]. | See @GDScript.@rpc.
[constant Class.name]
Link to constant | See [constant Color.RED]. | See Color.RED.
[enum Class.name]
Link to enum | See [enum Mesh.ArrayType]. | See Mesh.ArrayType.
[member Class.name]
Link to member (property) | Get [member Node2D.scale]. | Get Node2D.scale.
[method Class.name]
Link to method | Call [method Node3D.hide]. | Call Node3D.hide().
[constructor Class.name]
Link to built-in constructor | Use [constructor Color.Color]. | Use  Color.Color.
[operator Class.name]
Link to built-in operator | Use [operator Color.operator *]. | Use  Color.operator *.
[signal Class.name]
Link to signal | Emit [signal Node.renamed]. | Emit Node.renamed.
[theme_item Class.name]
Link to theme item | See [theme_item Label.font]. | See Label.font.
[param name]
Parameter name (as code) | Takes [param size] for the size. | Takes size for the size.
[br]
Line break | Line 1.[br]
Line 2. | Line 1.
Line 2.
[lb] [rb]
[ and ] respectively | [lb]b[rb]text[lb]/b[rb] | [b]text[/b]
[b] [/b]
Bold | Do [b]not[/b] call this method. | Do not call this method.
[i] [/i]
Italic | Returns the [i]global[/i] position. | Returns the global position.
[u] [/u]
Underline | [u]Always[/u] use this method. | Always use this method.
[s] [/s]
Strikethrough | [s]Outdated information.[/s] | Outdated information.
[color] [/color]
Color | [color=red]Error![/color] | Error!
[font] [/font]
Font | [font=res://mono.ttf]LICENSE[/font] | LICENSE
[img] [/img]
Image | [img width=32]res://icon.svg[/img] |
 
Hyperlink | https://example.com
Website | https://example.com
Website [https://example.com]
[center] [/center]
Horizontal centering | [center]2 + 2 = 4[/center] | 2 + 2 = 4
[kbd] [/kbd]
Keyboard/mouse shortcut | Press [kbd]Ctrl + C[/kbd]. | Press Ctrl + C.
[code] [/code]
Inline code fragment | Returns [code]true[/code]. | Returns true.
[codeblock]
[/codeblock]
Multiline code block | See below. | See below.

Note

1. Currently only @GDScript has annotations.
2. [kbd] disables BBCode until the parser encounters [/kbd].
3. [code] disables BBCode until the parser encounters [/code].
4. [codeblock] disables BBCode until the parser encounters [/codeblock].

Warning

Use [codeblock] for pre-formatted code blocks. Inside [codeblock],
always use four spaces for indentation (the parser will delete tabs).

```gdscript
## Do something for this plugin. Before using the method
## you first have to [method initialize] [MyPlugin].[br]
## [color=yellow]Warning:[/color] Always [method clean] after use.[br]
## Usage:
## [codeblock]
## func _ready():
##     the_plugin.initialize()
##     the_plugin.do_something()
##     the_plugin.clean()
## [/codeblock]
func do_something():
    pass
```

By default, [codeblock] highlights GDScript syntax. You can change it using
the lang attribute. Currently supported options are:

- [codeblock lang=text] disables syntax highlighting;
- [codeblock lang=gdscript] highlights GDScript syntax;
- [codeblock lang=csharp] highlights C# syntax (only in .NET version).
# GDScript style guide

This style guide lists conventions to write elegant GDScript. The goal is to
encourage writing clean, readable code and promote consistency across projects,
discussions, and tutorials. Hopefully, this will also support the development of
auto-formatting tools.

Since GDScript is close to Python, this guide is inspired by Python's
PEP 8 [https://www.python.org/dev/peps/pep-0008/] programming
style guide.

Style guides aren't meant as hard rulebooks. At times, you may not be able to
apply some of the guidelines below. When that happens, use your best judgment,
and ask fellow developers for insights.

In general, keeping your code consistent in your projects and within your team is
more important than following this guide to a tee.

Note

Godot's built-in script editor uses a lot of these conventions
by default. Let it help you.

Here is a complete class example based on these guidelines:

```gdscript
class_name StateMachine
extends Node
## Hierarchical State machine for the player.
##
## Initializes states and delegates engine callbacks ([method Node._physics_process],
## [method Node._unhandled_input]) to the state.
signal state_changed(previous, new)
@export var initial_state: Node
var is_active = true:
    set = set_is_active
@onready var _state = initial_state:
    set = set_state
@onready var _state_name = _state.name
func _init():
    add_to_group("state_machine")
func _enter_tree():
    print("this happens before the ready method!")
func _ready():
    state_changed.connect(_on_state_changed)
    _state.enter()
func _unhandled_input(event):
    _state.unhandled_input(event)
func _physics_process(delta):
    _state.physics_process(delta)
func transition_to(target_state_path, msg={}):
    if not has_node(target_state_path):
        return
    var target_state = get_node(target_state_path)
    assert(target_state.is_composite == false)
    _state.exit()
    self._state = target_state
    _state.enter(msg)
    Events.player_state_changed.emit(_state.name)
func set_is_active(value):
    is_active = value
    set_physics_process(value)
    set_process_unhandled_input(value)
    set_block_signals(not value)
func set_state(value):
    _state = value
    _state_name = _state.name
func _on_state_changed(previous, new):
    print("state changed")
    state_changed.emit()
class State:
    var foo = 0
    func _init():
        print("Hello!")
```

## Formatting

### Encoding and special characters

- Use line feed (LF) characters to break lines, not CRLF or CR. (editor default)
- Use one line feed character at the end of each file. (editor default)
- Use UTF-8 encoding without a byte order mark [https://en.wikipedia.org/wiki/Byte_order_mark]. (editor default)
- Use Tabs instead of spaces for indentation. (editor default)

### Indentation

Each indent level should be one greater than the block containing it.

Good:

```gdscript
for i in range(10):
    print("hello")
```

Bad:

```gdscript
for i in range(10):
  print("hello")
for i in range(10):
        print("hello")
```

Use 2 indent levels to distinguish continuation lines from
regular code blocks.

Good:

```gdscript
effect.interpolate_property(sprite, "transform/scale",
        sprite.get_scale(), Vector2(2.0, 2.0), 0.3,
        Tween.TRANS_QUAD, Tween.EASE_OUT)
```

Bad:

```gdscript
effect.interpolate_property(sprite, "transform/scale",
    sprite.get_scale(), Vector2(2.0, 2.0), 0.3,
    Tween.TRANS_QUAD, Tween.EASE_OUT)
```

Exceptions to this rule are arrays, dictionaries, and enums. Use a single
indentation level to distinguish continuation lines:

Good:

```gdscript
var party = [
    "Godot",
    "Godette",
    "Steve",
]
var character_dict = {
    "Name": "Bob",
    "Age": 27,
    "Job": "Mechanic",
}
enum Tile {
    BRICK,
    FLOOR,
    SPIKE,
    TELEPORT,
}
```

Bad:

```gdscript
var party = [
        "Godot",
        "Godette",
        "Steve",
]
var character_dict = {
        "Name": "Bob",
        "Age": 27,
        "Job": "Mechanic",
}
enum Tile {
        BRICK,
        FLOOR,
        SPIKE,
        TELEPORT,
}
```

### Trailing comma

Use a trailing comma on the last line in arrays, dictionaries, and enums. This
results in easier refactoring and better diffs in version control as the last
line doesn't need to be modified when adding new elements.

Good:

```gdscript
var array = [
    1,
    2,
    3,
]
```

Bad:

```gdscript
var array = [
    1,
    2,
    3
]
```

Trailing commas are unnecessary in single-line lists, so don't add them in this case.

Good:

```gdscript
var array = [1, 2, 3]
```

Bad:

```gdscript
var array = [1, 2, 3,]
```

### Blank lines

Surround functions and class definitions with two blank lines:

```gdscript
func heal(amount):
    health += amount
    health = min(health, max_health)
    health_changed.emit(health)
func take_damage(amount, effect=null):
    health -= amount
    health = max(0, health)
    health_changed.emit(health)
```

Use one blank line inside functions to separate logical sections.

Note

We use a single line between classes and function definitions in the class reference and
in short code snippets in this documentation.

### Line length

Keep individual lines of code under 100 characters.

If you can, try to keep lines under 80 characters. This helps to read the code
on small displays and with two scripts opened side-by-side in an external text
editor. For example, when looking at a differential revision.

### One statement per line

Avoid combining multiple statements on a single line, including conditional
statements, to adhere to the GDScript style guidelines for readability.

Good:

```gdscript
if position.x > width:
    position.x = 0
if flag:
    print("flagged")
```

Bad:

```gdscript
if position.x > width: position.x = 0
if flag: print("flagged")
```

The only exception to that rule is the ternary operator:

```gdscript
next_state = "idle" if is_on_floor() else "fall"
```

### Format multiline statements for readability

When you have particularly long if statements or nested ternary expressions,
wrapping them over multiple lines improves readability. Since continuation lines
are still part of the same expression, 2 indent levels should be used instead of one.

GDScript allows wrapping statements using multiple lines using parentheses or
backslashes. Parentheses are favored in this style guide since they make for
easier refactoring. With backslashes, you have to ensure that the last line
never contains a backslash at the end. With parentheses, you don't have to
worry about the last line having a backslash at the end.

When wrapping a conditional expression over multiple lines, the and/or
keywords should be placed at the beginning of the line continuation, not at the
end of the previous line.

Good:

```gdscript
var angle_degrees = 135
var quadrant = (
        "northeast" if angle_degrees <= 90
        else "southeast" if angle_degrees <= 180
        else "southwest" if angle_degrees <= 270
        else "northwest"
)
var position = Vector2(250, 350)
if (
        position.x > 200 and position.x < 400
        and position.y > 300 and position.y < 400
):
    pass
```

Bad:

```gdscript
var angle_degrees = 135
var quadrant = "northeast" if angle_degrees <= 90 else "southeast" if angle_degrees <= 180 else "southwest" if angle_degrees <= 270 else "northwest"
var position = Vector2(250, 350)
if position.x > 200 and position.x < 400 and position.y > 300 and position.y < 400:
    pass
```

### Avoid unnecessary parentheses

Avoid parentheses in expressions and conditional statements. Unless
necessary for order of operations or wrapping over multiple lines,
they only reduce readability.

Good:

```gdscript
if is_colliding():
    queue_free()
```

Bad:

```gdscript
if (is_colliding()):
    queue_free()
```

### Boolean operators

Prefer the plain English versions of boolean operators, as they are the most accessible:

- Use and instead of &&.
- Use or instead of ||.
- Use not instead of !.

You may also use parentheses around boolean operators to clear any ambiguity.
This can make long expressions easier to read.

Good:

```gdscript
if (foo and bar) or not baz:
    print("condition is true")
```

Bad:

```gdscript
if foo && bar || !baz:
    print("condition is true")
```

### Comment spacing

Regular comments (#) and documentation comments (##) should start with a
space, but not code that you comment out. Additionally, code region comments
(#region/#endregion) must follow that precise syntax, so they should not
start with a space.

Using a space for regular and documentation comments helps differentiate text
comments from disabled code.

Good:

```gdscript
# This is a comment.
#print("This is disabled code")
```

Bad:

```gdscript
#This is a comment.
# print("This is disabled code")
```

Note

In the script editor, to toggle commenting of the selected code, press
Ctrl + K. This feature adds/removes a single # sign before any
code on the selected lines.

Prefer writing comments on their own line as opposed to inline comments
(comments written on the same line as code). Inline comments are best used for
short comments, typically a few words at most:

Good:

```gdscript
# This is a long comment that would make the line below too long if written inline.
print("Example") # Short comment.
```

Bad:

```gdscript
print("Example") # This is a long comment that would make this line too long if written inline.
```

### Whitespace

Always use one space around operators and after commas. Also, avoid extra spaces
in dictionary references and function calls. One exception to this is for
single-line dictionary declarations, where a space should be added after the
opening brace and before the closing brace. This makes the dictionary easier to
visually distinguish from an array, as the [] characters look close to
{} with most fonts.

Good:

```gdscript
position.x = 5
position.y = target_position.y + 10
dict["key"] = 5
my_array = [4, 5, 6]
my_dictionary = { key = "value" }
print("foo")
```

Bad:

```gdscript
position.x=5
position.y = mpos.y+10
dict ["key"] = 5
myarray = [4,5,6]
my_dictionary = {key = "value"}
print ("foo")
```

Don't use spaces to align expressions vertically:

```gdscript
x        = 100
y        = 100
velocity = 500
```

### Quotes

Use double quotes unless single quotes make it possible to escape fewer
characters in a given string. See the examples below:

```gdscript
# Normal string.
print("hello world")
# Use double quotes as usual to avoid escapes.
print("hello 'world'")
# Use single quotes as an exception to the rule to avoid escapes.
print('hello "world"')
# Both quote styles would require 2 escapes; prefer double quotes if it's a tie.
print("'hello' \"world\"")
```

### Numbers

Don't omit the leading or trailing zero in floating-point numbers. Otherwise,
this makes them less readable and harder to distinguish from integers at a
glance.

Good:

```gdscript
var float_number = 0.234
var other_float_number = 13.0
```

Bad:

```gdscript
var float_number = .234
var other_float_number = 13.
```

Use lowercase for letters in hexadecimal numbers, as their lower height makes
the number easier to read.

Good:

```gdscript
var hex_number = 0xfb8c0b
```

Bad:

```gdscript
var hex_number = 0xFB8C0B
```

Take advantage of GDScript's underscores in literals to make large numbers more
readable.

Good:

```gdscript
var large_number = 1_234_567_890
var large_hex_number = 0xffff_f8f8_0000
var large_bin_number = 0b1101_0010_1010
# Numbers lower than 1000000 generally don't need separators.
var small_number = 12345
```

Bad:

```gdscript
var large_number = 1234567890
var large_hex_number = 0xfffff8f80000
var large_bin_number = 0b110100101010
# Numbers lower than 1000000 generally don't need separators.
var small_number = 12_345
```

## Naming conventions

These naming conventions follow the Godot Engine style. Breaking these will make
your code clash with the built-in naming conventions, leading to inconsistent
code. As a summary table:

Type | Convention | Example
File names | snake_case | yaml_parser.gd
Class names | PascalCase | class_name YAMLParser
Node names | PascalCase | Camera3D, Player
Functions | snake_case | func load_level():
Variables | snake_case | var particle_effect
Signals | snake_case | signal door_opened
Constants | CONSTANT_CASE | const MAX_SPEED = 200
Enum names | PascalCase | enum Element
Enum members | CONSTANT_CASE | {EARTH, WATER, AIR, FIRE}

### File names

Use snake_case for file names. For named classes, convert the PascalCase class
name to snake_case:

```gdscript
# This file should be saved as `weapon.gd`.
class_name Weapon
extends Node
```

```gdscript
# This file should be saved as `yaml_parser.gd`.
class_name YAMLParser
extends Object
```

This is consistent with how C++ files are named in Godot's source code. This
also avoids case sensitivity issues that can crop up when exporting a project
from Windows to other platforms.

### Classes and nodes

Use PascalCase for class and node names:

```gdscript
extends CharacterBody3D
```

Also use PascalCase when loading a class into a constant or a variable:

```gdscript
const Weapon = preload("res://weapon.gd")
```

### Functions and variables

Use snake_case to name functions and variables:

```gdscript
var particle_effect
func load_level():
```

Prepend a single underscore (_) to virtual methods functions the user must
override, private functions, and private variables:

```gdscript
var _counter = 0
func _recalculate_path():
```

### Signals

Use the past tense to name signals:

```gdscript
signal door_opened
signal score_changed
```

### Constants and enums

Write constants with CONSTANT_CASE, that is to say in all caps with an
underscore (_) to separate words:

```gdscript
const MAX_SPEED = 200
```

Use PascalCase for enum names and keep them singular, as they represent a type. Use CONSTANT_CASE for their members, as they
are constants:

```gdscript
enum Element {
    EARTH,
    WATER,
    AIR,
    FIRE,
}
```

Write enums with each item on its own line. This allows adding documentation comments above each item
more easily, and also makes for cleaner diffs in version control when items are added or removed.

Good:

```gdscript
enum Element {
    EARTH,
    WATER,
    AIR,
    FIRE,
}
```

Bad:

```gdscript
enum Element { EARTH, WATER, AIR, FIRE }
```

## Code order

This section focuses on code order. For formatting, see
Formatting. For naming conventions, see Naming conventions.

We suggest to organize GDScript code this way:

```gdscript
01. @tool, @icon, @static_unload
02. class_name
03. extends
04. ## doc comment
05. signals
06. enums
07. constants
08. static variables
09. @export variables
10. remaining regular variables
11. @onready variables
12. _static_init()
13. remaining static methods
14. overridden built-in virtual methods:
    1. _init()
    2. _enter_tree()
    3. _ready()
    4. _process()
    5. _physics_process()
    6. remaining virtual methods
15. overridden custom methods
16. remaining methods
17. inner classes
```

And put the class methods and variables in the following order depending on their access modifiers:

```gdscript
1. public
2. private
```

We optimized the order to make it easy to read the code from top to bottom, to
help developers reading the code for the first time understand how it works, and
to avoid errors linked to the order of variable declarations.

This code order follows four rules of thumb:

1. Properties and signals come first, followed by methods.
2. Public comes before private.
3. Virtual callbacks come before the class's interface.
4. The object's construction and initialization functions, _init and
_ready, come before functions that modify the object at runtime.

### Class declaration

If the code is meant to run in the editor, place the @tool annotation on the
first line of the script.

Follow with the optional @icon then the class_name if necessary. You can turn a
GDScript file into a global type in your project using class_name. For more
information, see Registering named classes. If the class is meant
to be an abstract class,
add @abstract before the class_name keyword.

Then, add the extends keyword if the class extends a built-in type.

Following that, you should have the class's optional
documentation comments.
You can use that to explain the role of your class to your teammates, how it works,
and how other developers should use it, for example.

```gdscript
@abstract
class_name MyNode
extends Node
## A brief description of the class's role and functionality.
##
## The description of the script, what it can do,
## and any further detail.
```

For inner classes, use single-line declarations:

```gdscript
## A brief description of the class's role and functionality.
##
## The description of the script, what it can do,
## and any further detail.
@abstract class MyNode extends Node:
    pass
```

### Signals and properties

Write signal declarations, followed by properties, that is to say, member
variables, after the docstring.

Enums should come after signals, as you can use them as export hints for other
properties.

Then, write constants, exported variables, public, private, and onready
variables, in that order.

```gdscript
signal player_spawned(position)
enum Job {
    KNIGHT,
    WIZARD,
    ROGUE,
    HEALER,
    SHAMAN,
}
const MAX_LIVES = 3
@export var job: Job = Job.KNIGHT
@export var max_health = 50
@export var attack = 5
var health = max_health:
    set(new_health):
        health = new_health
var _speed = 300.0
@onready var sword = get_node("Sword")
@onready var gun = get_node("Gun")
```

Note

GDScript evaluates @onready variables right before the _ready
callback. You can use that to cache node dependencies, that is to say, to get
child nodes in the scene that your class relies on. This is what the example
above shows.

### Member variables

Don't declare member variables if they are only used locally in a method, as it
makes the code more difficult to follow. Instead, declare them as local
variables in the method's body.

### Local variables

Declare local variables as close as possible to their first use. This makes it
easier to follow the code, without having to scroll too much to find where the
variable was declared.

### Methods and static functions

After the class's properties come the methods.

Start with the _init() callback method, that the engine will call upon
creating the object in memory. Follow with the _ready() callback, that Godot
calls when it adds a node to the scene tree.

These functions should come first because they show how the object is
initialized.

Other built-in virtual callbacks, like _unhandled_input() and
_physics_process, should come next. These control the object's main loop and
interactions with the game engine.

The rest of the class's interface, public and private methods, come after that,
in that order.

```gdscript
func _init():
    add_to_group("state_machine")
func _ready():
    state_changed.connect(_on_state_changed)
    _state.enter()
func _unhandled_input(event):
    _state.unhandled_input(event)
func transition_to(target_state_path, msg={}):
    if not has_node(target_state_path):
        return
    var target_state = get_node(target_state_path)
    assert(target_state.is_composite == false)
    _state.exit()
    self._state = target_state
    _state.enter(msg)
    Events.player_state_changed.emit(_state.name)
func _on_state_changed(previous, new):
    print("state changed")
    state_changed.emit()
```

## Static typing

GDScript supports optional static typing.

### Declared types

To declare a variable's type, use : :

```gdscript
var health: int = 0
```

To declare the return type of a function, use -> :

```gdscript
func heal(amount: int) -> void:
```

### Inferred types

In most cases, you can let the compiler infer the type using :=.
Prefer := when the type is written on the same line as the assignment,
otherwise prefer writing the type explicitly.

Good:

```gdscript
# The type can be int or float, and thus should be stated explicitly.
var health: int = 0
# The type is clearly inferred as Vector3.
var direction := Vector3(1, 2, 3)
```

Include the type hint when the type is ambiguous, and
omit the type hint when it's redundant.

Bad:

```gdscript
# Typed as int, but it could be that float was intended.
var health := 0
# The type hint has redundant information.
var direction: Vector3 = Vector3(1, 2, 3)
# What type is this? It's not immediately clear to the reader, so it's bad.
var value := complex_function()
```

In some cases, the type must be stated explicitly, otherwise the behavior
will not be as expected because the compiler will only be able to use
the function's return type. For example, get_node() cannot infer a type
unless the scene or file of the node is loaded in memory. In this case, you
should set the type explicitly.

Good:

```gdscript
@onready var health_bar: ProgressBar = get_node("UI/LifeBar")
```

Bad:

```gdscript
# The compiler can't infer the exact type and will use Node
# instead of ProgressBar.
@onready var health_bar := get_node("UI/LifeBar")
```

Alternatively, you can use the as keyword to cast the return type, and
that type will be used to infer the type of the var.

```gdscript
@onready var health_bar := get_node("UI/LifeBar") as ProgressBar
# health_bar will be typed as ProgressBar
```

Note

This option is considered more type-safe than type hints,
but also less null-safe as it silently casts the variable to null in case of a type mismatch at runtime,
without an error/warning.
# Static typing in GDScript

In this guide, you will learn:

- how to use static typing in GDScript;
- that static types can help you avoid bugs;
- that static typing improves your experience with the editor.

Where and how you use this language feature is entirely up to you: you can use it
only in some sensitive GDScript files, use it everywhere, or don't use it at all.

Static types can be used on variables, constants, functions, parameters,
and return types.

## A brief look at static typing

With static typing, GDScript can detect more errors without even running the code.
Also type hints give you and your teammates more information as you're working,
as the arguments' types show up when you call a method. Static typing improves
editor autocompletion and documentation
of your scripts.

Imagine you're programming an inventory system. You code an Item class,
then an Inventory. To add items to the inventory, the people who work with
your code should always pass an Item to the Inventory.add() method.
With types, you can enforce this:

```gdscript
class_name Inventory
func add(reference: Item, amount: int = 1):
    var item := find_item(reference)
    if not item:
        item = _instance_item_from_db(reference)
    item.amount += amount
```

Static types also give you better code completion options. Below, you can see
the difference between a dynamic and a static typed completion options.

You've probably encountered a lack of autocomplete suggestions after a dot:

![Completion options for dynamic typed code.](../../../_images/typed_gdscript_code_completion_dynamic.png)

This is due to dynamic code. Godot cannot know what value type you're passing
to the function. If you write the type explicitly however, you will get all
methods, properties, constants, etc. from the value:

![Completion options for static typed code.](../../../_images/typed_gdscript_code_completion_typed.png)

Tip

If you prefer static typing, we recommend enabling the
Text Editor > Completion > Add Type Hints editor setting. Also consider
enabling some warnings that are disabled by default.

Also, typed GDScript improves performance by using optimized opcodes when operand/argument
types are known at compile time. More GDScript optimizations are planned in the future,
such as JIT/AOT compilation.

Overall, typed programming gives you a more structured experience. It
helps prevent errors and improves the self-documenting aspect of your
scripts. This is especially helpful when you're working in a team or on
a long-term project: studies have shown that developers spend most of
their time reading other people's code, or scripts they wrote in the
past and forgot about. The clearer and the more structured the code, the
faster it is to understand, the faster you can move forward.

## How to use static typing

To define the type of a variable, parameter, or constant, write a colon after the name,
followed by its type. E.g. var health: int. This forces the variable's type
to always stay the same:

```gdscript
var damage: float = 10.5
const MOVE_SPEED: float = 50.0
func sum(a: float = 0.0, b: float = 0.0) -> float:
    return a + b
```

Godot will try to infer types if you write a colon, but you omit the type:

```gdscript
var damage := 10.5
const MOVE_SPEED := 50.0
func sum(a := 0.0, b := 0.0) -> float:
    return a + b
```

Note

1. There is no difference between = and := for constants.
2. You don't need to write type hints for constants, as Godot sets it automatically
from the assigned value. But you can still do so to make the intent of your code clearer.
Also, this is useful for typed arrays (like const A: Array[int] = [1, 2, 3]),
since untyped arrays are used by default.

### What can be a type hint

Here is a complete list of what can be used as a type hint:

1. Variant. Any type. In most cases this is not much different from an untyped
declaration, but increases readability. As a return type, forces the function
to explicitly return some value.
2. (Only return type) void. Indicates that the function does not return any value.
3. Built-in types.
4. Native classes (Object, Node, Area2D, Camera2D, etc.).
5. Global classes.
6. Inner classes.
7. Global, native and custom named enums. Note that an enum type is just an int,
there is no guarantee that the value belongs to the set of enum values.
8. Constants (including local ones) if they contain a preloaded class or enum.

You can use any class, including your custom classes, as types. There are two ways
to use them in scripts. The first method is to preload the script you want to use
as a type in a constant:

```gdscript
const Rifle = preload("res://player/weapons/rifle.gd")
var my_rifle: Rifle
```

The second method is to use the class_name keyword when you create the script.
For the example above, your rifle.gd would look like this:

```gdscript
class_name Rifle
extends Node2D
```

If you use class_name, Godot registers the Rifle type globally in the editor,
and you can use it anywhere, without having to preload it into a constant:

```gdscript
var my_rifle: Rifle
```

### Specify the return type of a function with the arrow ->

To define the return type of a function, write a dash and a right angle bracket ->
after its declaration, followed by the return type:

```gdscript
func _process(delta: float) -> void:
    pass
```

The type void means the function does not return anything. You can use any type,
as with variables:

```gdscript
func hit(damage: float) -> bool:
    health_points -= damage
    return health_points <= 0
```

You can also use your own classes as return types:

```gdscript
# Adds an item to the inventory and returns it.
func add(reference: Item, amount: int) -> Item:
    var item: Item = find_item(reference)
    if not item:
        item = ItemDatabase.get_instance(reference)
    item.amount += amount
    return item
```

### Covariance and contravariance

When inheriting base class methods, you should follow the Liskov substitution
principle [https://en.wikipedia.org/wiki/Liskov_substitution_principle].

Covariance: When you inherit a method, you can specify a return type that is
more specific (subtype) than the parent method.

Contravariance: When you inherit a method, you can specify a parameter type
that is less specific (supertype) than the parent method.

Example:

```gdscript
class_name Parent
func get_property(param: Label) -> Node:
    # ...
```

```gdscript
class_name Child extends Parent
# `Control` is a supertype of `Label`.
# `Node2D` is a subtype of `Node`.
func get_property(param: Control) -> Node2D:
    # ...
```

### Specify the element type of an Array

To define the type of an Array, enclose the type name in [].

An array's type applies to for loop variables, as well as some operators like
[], [...] = (assignment), and +. Array methods
(such as push_back) and other operators (such as ==)
are still untyped. Built-in types, native and custom classes,
and enums may be used as element types. Nested array types (like Array[Array[int]])
are not supported.

```gdscript
var scores: Array[int] = [10, 20, 30]
var vehicles: Array[Node] = [$Car, $Plane]
var items: Array[Item] = [Item.new()]
var array_of_arrays: Array[Array] = [[], []]
# var arrays: Array[Array[int]] -- disallowed
for score in scores:
    # score has type `int`
# The following would be errors:
scores += vehicles
var s: String = scores[0]
scores[0] = "lots"
```

Since Godot 4.2, you can also specify a type for the loop variable in a for loop.
For instance, you can write:

```gdscript
var names = ["John", "Marta", "Samantha", "Jimmy"]
for name: String in names:
    pass
```

The array will remain untyped, but the name variable within the for loop
will always be of String type.

### Specify the element type of a Dictionary

To define the type of a Dictionary's keys and values, enclose the type name in []
and separate the key and value type with a comma.

A dictionary's value type applies to for loop variables, as well as some operators like
[] and [...] = (assignment). Dictionary methods that return values
and other operators (such as ==) are still untyped. Built-in types, native
and custom classes, and enums may be used as element types. Nested typed collections
(like Dictionary[String, Dictionary[String, int]]) are not supported.

```gdscript
var fruit_costs: Dictionary[String, int] = { "apple": 5, "orange": 10 }
var vehicles: Dictionary[String, Node] = { "car": $Car, "plane": $Plane }
var item_tiles: Dictionary[Vector2i, Item] = { Vector2i(0, 0): Item.new(), Vector2i(0, 1): Item.new() }
var dictionary_of_dictionaries: Dictionary[String, Dictionary] = { { } }
# var dicts: Dictionary[String, Dictionary[String, int]] -- disallowed
for fruit in fruit_costs:
    # `fruit` has type `String`
# The following would be errors:
fruit_costs["pear"] += vehicles
var s: String = fruit_costs["apple"]
fruit_costs["orange"] = "lots"
```

### Type casting

Type casting is an important concept in typed languages.
Casting is the conversion of a value from one type to another.

Imagine an Enemy in your game, that extends Area2D. You want it to collide
with the Player, a CharacterBody2D with a script called PlayerController
attached to it. You use the body_entered signal to detect the collision.
With typed code, the body you detect is going to be a generic PhysicsBody2D,
and not your PlayerController on the _on_body_entered callback.

You can check if this PhysicsBody2D is your Player with the as keyword,
and using the colon : again to force the variable to use this type.
This forces the variable to stick to the PlayerController type:

```gdscript
func _on_body_entered(body: PhysicsBody2D) -> void:
    var player := body as PlayerController
    if not player:
        return
    player.damage()
```

As we're dealing with a custom type, if the body doesn't extend
PlayerController, the player variable will be set to null.
We can use this to check if the body is the player or not. We will also
get full autocompletion on the player variable thanks to that cast.

Note

The as keyword silently casts the variable to null in case of a type
mismatch at runtime, without an error/warning. While this may be convenient
in some cases, it can also lead to bugs. Use the as keyword only if this
behavior is intended. A safer alternative is to use the is keyword:

```gdscript
if not (body is PlayerController):
    push_error("Bug: body is not PlayerController.")
var player: PlayerController = body
if not player:
    return
player.damage()
```

You can also simplify the code by using the is not operator:

```gdscript
if body is not PlayerController:
    push_error("Bug: body is not PlayerController")
```

Alternatively, you can use the assert() statement:

```gdscript
assert(body is PlayerController, "Bug: body is not PlayerController.")
var player: PlayerController = body
if not player:
    return
player.damage()
```

Note

If you try to cast with a built-in type and it fails, Godot will throw an error.

#### Safe lines

You can also use casting to ensure safe lines. Safe lines are a tool to tell you
when ambiguous lines of code are type-safe. As you can mix and match typed
and dynamic code, at times, Godot doesn't have enough information to know if
an instruction will trigger an error or not at runtime.

This happens when you get a child node. Let's take a timer for example:
with dynamic code, you can get the node with $Timer. GDScript supports
duck-typing [https://stackoverflow.com/a/4205163/8125343],
so even if your timer is of type Timer, it is also a Node and
an Object, two classes it extends. With dynamic GDScript, you also don't
care about the node's type as long as it has the methods you need to call.

You can use casting to tell Godot the type you expect when you get a node:
($Timer as Timer), ($Player as CharacterBody2D), etc.
Godot will ensure the type works and if so, the line number will turn
green at the left of the script editor.

![Unsafe vs Safe Line](../../../_images/typed_gdscript_safe_unsafe_line.png)

Unsafe line (line 7) vs Safe Lines (line 6 and 8)

Note

Safe lines do not always mean better or more reliable code. See the note above
about the as keyword. For example:

```gdscript
@onready var node_1 := $Node1 as Type1 # Safe line.
@onready var node_2: Type2 = $Node2 # Unsafe line.
```

Even though node_2 declaration is marked as an unsafe line, it is more
reliable than node_1 declaration. Because if you change the node type
in the scene and accidentally forget to change it in the script, the error
will be detected immediately when the scene is loaded. Unlike node_1,
which will be silently cast to null and the error will be detected later.

Note

You can turn off safe lines or change their color in the editor settings.

## Typed or dynamic: stick to one style

Typed GDScript and dynamic GDScript can coexist in the same project. But
it's recommended to stick to either style for consistency in your codebase,
and for your peers. It's easier for everyone to work together if you follow
the same guidelines, and faster to read and understand other people's code.

Typed code takes a little more writing, but you get the benefits we discussed
above. Here's an example of the same, empty script, in a dynamic style:

```gdscript
extends Node
func _ready():
    pass
func _process(delta):
    pass
```

And with static typing:

```gdscript
extends Node
func _ready() -> void:
    pass
func _process(delta: float) -> void:
    pass
```

As you can see, you can also use types with the engine's virtual methods.
Signal callbacks, like any methods, can also use types. Here's a body_entered
signal in a dynamic style:

```gdscript
func _on_area_2d_body_entered(body):
    pass
```

And the same callback, with type hints:

```gdscript
func _on_area_2d_body_entered(body: PhysicsBody2D) -> void:
    pass
```

## Warning system

Note

Detailed documentation about the GDScript warning system has been moved to
GDScript warning system.

Godot gives you warnings about your code as you write it. The engine identifies
sections of your code that may lead to issues at runtime, but lets you decide
whether or not you want to leave the code as it is.

We have a number of warnings aimed specifically at users of typed GDScript.
By default, these warnings are disabled, you can enable them in Project Settings
(Debug > GDScript, make sure Advanced Settings is enabled).

You can enable the UNTYPED_DECLARATION warning if you want to always use
static types. Additionally, you can enable the INFERRED_DECLARATION warning
if you prefer a more readable and reliable, but more verbose syntax.

UNSAFE_* warnings make unsafe operations more noticeable, than unsafe lines.
Currently, UNSAFE_* warnings do not cover all cases that unsafe lines cover.

## Common unsafe operations and their safe counterparts

### Global scope methods

The following global scope methods are not statically typed, but they have
typed counterparts available. These methods return statically typed values:

Method | Statically typed equivalents
abs() | absf(),
absi()
Vector2.abs(),
Vector2i.abs()
Vector3.abs(),
Vector3i.abs()
Vector4.abs(),
Vector4i.abs()
ceil() | ceilf(),
ceili()
Vector2.ceil()
Vector3.ceil()
Vector4.ceil()
clamp() | clampf(),
clampi()
Vector2.clamp(),
Vector2i.clamp()
Vector3.clamp(),
Vector3i.clamp()
Vector4.clamp(),
Vector4i.clamp()
Color.clamp()
(untyped clamp() does not work on Color)
floor() | floorf(),
floori()
Vector2.floor()
Vector3.floor()
Vector4.floor()
lerp() | lerpf()
Vector2.lerp()
Vector3.lerp()
Vector4.lerp()
Color.lerp()
Quaternion.slerp()
Basis.slerp()
Transform2D.interpolate_with()
Transform3D.interpolate_with()
round() | roundf(),
roundi()
Vector2.round()
Vector3.round()
Vector4.round()
sign() | signf()
signi()
Vector2.sign(),
Vector2i.sign()
Vector3.sign(),
Vector3i.sign()
Vector4.sign(),
Vector4i.sign()
snapped() | snappedf()
snappedi()
Vector2.snapped(),
Vector2i.snapped()
Vector3.snapped(),
Vector3i.snapped()
Vector4.snapped(),
Vector4i.snapped()

When using static typing, use the typed global scope methods whenever possible.
This ensures you have safe lines and benefit from typed instructions for
better performance.

### UNSAFE_PROPERTY_ACCESS and UNSAFE_METHOD_ACCESS warnings

In this example, we aim to set a property and call a method on an object
that has a script attached with class_name MyScript and that extends
Node2D. If we have a reference to the object as a Node2D (for instance,
as it was passed to us by the physics system), we can first check if the
property and method exist and then set and call them if they do:

```gdscript
if "some_property" in node_2d:
    node_2d.some_property = 20  # Produces UNSAFE_PROPERTY_ACCESS warning.
if node_2d.has_method("some_function"):
    node_2d.some_function()  # Produces UNSAFE_METHOD_ACCESS warning.
```

However, this code will produce UNSAFE_PROPERTY_ACCESS and
UNSAFE_METHOD_ACCESS warnings as the property and method are not present
in the referenced type - in this case a Node2D. To make these operations
safe, you can first check if the object is of type MyScript using the
is keyword and then declare a variable with the type MyScript on
which you can set its properties and call its methods:

```gdscript
if node_2d is MyScript:
    var my_script: MyScript = node_2d
    my_script.some_property = 20
    my_script.some_function()
```

Alternatively, you can declare a variable and use the as operator to try
to cast the object. You'll then want to check whether the cast was successful
by confirming that the variable was assigned:

```gdscript
var my_script := node_2d as MyScript
if my_script != null:
    my_script.some_property = 20
    my_script.some_function()
```

### UNSAFE_CAST warning

In this example, we would like the label connected to an object entering our
collision area to show the area's name. Once the object enters the collision
area, the physics system sends a signal with a Node2D object, and the most
straightforward (but not statically typed) solution to do what we want could
be achieved like this:

```gdscript
func _on_body_entered(body: Node2D) -> void:
    body.label.text = name  # Produces UNSAFE_PROPERTY_ACCESS warning.
```

This piece of code produces an UNSAFE_PROPERTY_ACCESS warning because
label is not defined in Node2D. To solve this, we could first check if the
label property exist and cast it to type Label before settings its text
property like so:

```gdscript
func _on_body_entered(body: Node2D) -> void:
    if "label" in body:
        (body.label as Label).text = name  # Produces UNSAFE_CAST warning.
```

However, this produces an UNSAFE_CAST warning because body.label is of a
Variant type. To safely get the property in the type you want, you can use the
Object.get() method which returns the object as a Variant value or returns
null if the property doesn't exist. You can then determine whether the
property contains an object of the right type using the is keyword, and
finally declare a statically typed variable with the object:

```gdscript
func _on_body_entered(body: Node2D) -> void:
    var label_variant: Variant = body.get("label")
    if label_variant is Label:
        var label: Label = label_variant
        label.text = name
```

## Cases where you can't specify types

To wrap up this introduction, let's mention cases where you can't use type hints.
This will trigger a syntax error.

1. You can't specify the type of individual elements in an array or a dictionary:

```gdscript
var enemies: Array = [$Goblin: Enemy, $Zombie: Enemy]
var character: Dictionary = {
    name: String = "Richard",
    money: int = 1000,
    inventory: Inventory = $Inventory,
}
```

1. Nested types are not currently supported:

```gdscript
var teams: Array[Array[Character]] = []
```

## Summary

Typed GDScript is a powerful tool. It helps you write more structured code,
avoid common errors, and create scalable and reliable systems. Static types
improve GDScript performance and more optimizations are planned for the future.
# GDScript warning system

The GDScript warning system complements static typing
(but it can work without static typing too). It's here to help you avoid
mistakes that are hard to spot during development, and that may lead
to runtime errors.

You can configure warnings in the Project Settings under the section
called GDScript:

![../../../_images/typed_gdscript_warning_system_settings.png](../../../_images/typed_gdscript_warning_system_settings.png)

Note

You must enable Advanced Settings in order to see the
GDScript section in the sidebar. You can also search for "GDScript" when
Advanced Settings is off.

You can find a list of warnings for the active GDScript file in the
script editor's status bar. The example below has 2 warnings:

![../../../_images/typed_gdscript_warning_example.png](../../../_images/typed_gdscript_warning_example.png)

To ignore single warnings within a file, use the
@warning_ignore annotation.
You can click on the ignore link to the left of the warning's description.
Godot will add an annotation above the corresponding line and the code
won't trigger the corresponding warning anymore:

![../../../_images/typed_gdscript_warning_system_ignore.png](../../../_images/typed_gdscript_warning_system_ignore.png)

To ignore multiple warnings in a region within a file, use the
@warning_ignore_start
and @warning_ignore_restore
annotations. You can omit @warning_ignore_restore if you want to ignore
the specified warning types until the end of the file.

The names of the warnings to ignore match the names of the project settings.
For example, to ignore the warning configured by the
debug/gdscript/warnings/unused_variable
project setting, use @warning_ignore("unused_variable").
An autocompletion dialog displays when entering a warning name in the
annotation, listing all available warnings.

Warnings won't prevent the game from running, but you can turn them into
errors if you'd like. This way your game won't compile unless you fix
all warnings. Head to the GDScript section of the Project Settings to
turn on this option to the warning that you want. Here's the same file as
the previous example with the warning unused_variable as an error turned on:

![../../../_images/typed_gdscript_warning_system_errors.png](../../../_images/typed_gdscript_warning_system_errors.png)
# GDScript format strings

Godot offers multiple ways to dynamically change the contents of strings:

- Format strings: var string = "I have %s cats." % "3"
- The String.format() method: var string = "I have {0} cats.".format([3])
- String concatenation: var string = "I have " + str(3) + " cats."

This page explains how to use format strings, and briefly explains the format()
method and string concatenation.

## Format strings

Format strings are a way to reuse text templates to succinctly create different
but similar strings.

Format strings are just like normal strings, except they contain certain
placeholder character sequences such as %s. These placeholders can then
be replaced by parameters handed to the format string.

Examine this concrete GDScript example:

```gdscript
# Define a format string with placeholder '%s'
var format_string = "We're waiting for %s."
# Using the '%' operator, the placeholder is replaced with the desired value
var actual_string = format_string % "Godot"
print(actual_string)
# Output: "We're waiting for Godot."
```

Placeholders always start with a %, but the next character or characters,
the format specifier, determines how the given value is converted to a
string.

The %s seen in the example above is the simplest placeholder and works for
most use cases: it converts the value by the same method by which an implicit
String conversion or str() would convert
it. Strings remain unchanged, booleans turn into either "True" or "False",
an int or float becomes a decimal, and other types usually return their data
in a human-readable string.

There are other format specifiers.

## Multiple placeholders

Format strings may contain multiple placeholders. In such a case, the values
are handed in the form of an array, one value per placeholder (unless using a
format specifier with *, see dynamic padding):

```gdscript
var format_string = "%s was reluctant to learn %s, but now he enjoys it."
var actual_string = format_string % ["Estragon", "GDScript"]
print(actual_string)
# Output: "Estragon was reluctant to learn GDScript, but now he enjoys it."
```

Note the values are inserted in order. Remember all placeholders must be
replaced at once, so there must be an appropriate number of values.

## Format specifiers

There are format specifiers other than s that can be used in placeholders.
They consist of one or more characters. Some of them work by themselves like
s, some appear before other characters, some only work with certain
values or characters.

### Placeholder types

One and only one of these must always appear as the last character in a format
specifier. Apart from s, these require certain types of parameters.

s | Simple conversion to String by the same method as implicit
String conversion.
c | A single Unicode character. Accepts a Unicode code point
(integer) or a single-character string. Supports values beyond 255.
d | A decimal integer. Expects an integer or a real number
(will be floored).
o | An octal integer. Expects an integer or a real number
(will be floored).
x | A hexadecimal integer with lower-case letters.
Expects an integer or a real number (will be floored).
X | A hexadecimal integer with upper-case letters.
Expects an integer or a real number (will be floored).
f | A decimal real number. Expects an integer or a real number.
v | A vector. Expects any float or int-based vector object (
Vector2, Vector3, Vector4, Vector2i, Vector3i or
Vector4i). Will display the vector coordinates in parentheses,
formatting each coordinate as if it was an %f, and using the
same modifiers.

### Placeholder modifiers

These characters appear before the above. Some of them work only under certain
conditions.

+ | In number specifiers, show + sign if positive.
Integer | Set padding. Padded with spaces or with zeroes if integer
starts with 0 in an integer or real number placeholder.
The leading 0 is ignored if - is present.
When used after ., see ..
. | Before f or v, set precision to 0 decimal places. Can
be followed up with numbers to change. Padded with zeroes.
- | Pad to the right rather than the left.
* | Dynamic padding, expects additional integer parameter to set
padding or precision after ., see dynamic padding.

## Padding

The . (dot), * (asterisk), - (minus sign) and digit
(0-9) characters are used for padding. This allows printing several
values aligned vertically as if in a column, provided a fixed-width font is
used.

To pad a string to a minimum length, add an integer to the specifier:

```gdscript
print("%10d" % 12345)
# output: "     12345"
# 5 leading spaces for a total length of 10
```

If the integer starts with 0, integer values are padded with zeroes
instead of white space:

```gdscript
print("%010d" % 12345)
# output: "0000012345"
```

Precision can be specified for real numbers by adding a . (dot) with an
integer following it. With no integer after ., a precision of 0 is used,
rounding to integer values. The integer to use for padding must appear before
the dot.

```gdscript
# Pad to minimum length of 10, round to 3 decimal places
print("%10.3f" % 10000.5555)
# Output: " 10000.556"
# 1 leading space
```

The - character will cause padding to the right rather than the left,
useful for right text alignment:

```gdscript
print("%-10d" % 12345678)
# Output: "12345678  "
# 2 trailing spaces
```

### Dynamic padding

By using the * (asterisk) character, the padding or precision can be set
without modifying the format string. It is used in place of an integer in the
format specifier. The values for padding and precision are then passed when
formatting:

```gdscript
var format_string = "%*.*f"
# Pad to length of 7, round to 3 decimal places:
print(format_string % [7, 3, 8.8888])
# Output: "  8.889"
# 2 leading spaces
```

It is still possible to pad with zeroes in integer placeholders by adding 0
before *:

```gdscript
print("%0*d" % [2, 3])
# Output: "03"
```

## Escape sequence

To insert a literal % character into a format string, it must be escaped to
avoid reading it as a placeholder. This is done by doubling the character:

```gdscript
var health = 56
print("Remaining health: %d%%" % health)
# Output: "Remaining health: 56%"
```

## String format method

There is also another way to format text in GDScript, namely the
String.format()
method. It replaces all occurrences of a key in the string with the corresponding
value. The method can handle arrays or dictionaries for the key/value pairs.

Arrays can be used as key, index, or mixed style (see below examples). Order only
matters when the index or mixed style of Array is used.

A quick example in GDScript:

```gdscript
# Define a format string
var format_string = "We're waiting for {str}"
# Using the 'format' method, replace the 'str' placeholder
var actual_string = format_string.format({"str": "Godot"})
print(actual_string)
# Output: "We're waiting for Godot"
```

### Format method examples

The following are some examples of how to use the various invocations of the
String.format()  method.

Type | Style | Example | Result
Dictionary | key | "Hi, {name} v{version}!".format({"name":"Godette", "version":"3.0"}) | Hi, Godette v3.0!
Dictionary | index | "Hi, {0} v{1}!".format({"0":"Godette", "1":"3.0"}) | Hi, Godette v3.0!
Dictionary | mix | "Hi, {0} v{version}!".format({"0":"Godette", "version":"3.0"}) | Hi, Godette v3.0!
Array | key | "Hi, {name} v{version}!".format([["version","3.0"], ["name","Godette"]]) | Hi, Godette v3.0!
Array | index | "Hi, {0} v{1}!".format(["Godette","3.0"]) | Hi, Godette v3.0!
Array | mix | "Hi, {name} v{0}!".format(["3.0", ["name","Godette"]]) | Hi, Godette v3.0!
Array | no index | "Hi, {} v{}!".format(["Godette", "3.0"], "{}") | Hi, Godette v3.0!

Placeholders can also be customized when using String.format, here's some
examples of that functionality.

Type | Example | Result
Infix (default) | "Hi, {0} v{1}".format(["Godette", "3.0"], "{_}") | Hi, Godette v3.0
Postfix | "Hi, 0% v1%".format(["Godette", "3.0"], "_%") | Hi, Godette v3.0
Prefix | "Hi, %0 v%1".format(["Godette", "3.0"], "%_") | Hi, Godette v3.0

Combining both the String.format method and the % operator could be useful, as
String.format does not have a way to manipulate the representation of numbers.

Example | Result
"Hi, {0} v{version}".format({0:"Godette", "version":"%0.2f" % 3.114}) | Hi, Godette v3.11

## String concatenation

You can also combine strings by concatenating them together, using the +
operator.

```gdscript
# Define a base string
var base_string = "We're waiting for "
# Concatenate the string
var actual_string = base_string + "Godot"
print(actual_string)
# Output: "We're waiting for Godot"
```

When using string concatenation, values that are not strings must be converted using
the str() function. There is no way to specify the string format of converted
values.

```gdscript
var name_string = "Godette"
var version = 3.0
var actual_string = "Hi, " + name_string + " v" + str(version) + "!"
print(actual_string)
# Output: "Hi, Godette v3!"
```

Because of these limitations, format strings or the format() method are often
a better choice. In many cases, string concatenation is also less readable.

Note

In Godot's C++ code, GDScript format strings can be accessed using the
vformat() helper function in the Variant header.
# C#/.NET

C# is a high-level programming language developed by Microsoft. Godot supports
C# as an option for a scripting language, alongside Godot's own
GDScript.

The standard Godot executable does not contain C# support out of the box. Instead,
to enable C# support for your project you need to download a .NET version [https://godotengine.org/download/]
of the editor from the Godot website.

- C# basics
- C# language features
- C# style guide
- C# diagnostics

## Godot API for C#

As a general purpose game engine Godot offers some high-level features as a part
of its API. Articles below explain how these features integrate into C# and how
C# API may be different from GDScript.

- C# API differences to GDScript
- C# collections
- C# Variant
- C# signals
- C# exported properties
- C# global classes

## C# platform support

See also

See System requirements for hardware and software version
requirements for the Godot engine.

Note

Since C# projects use the .NET runtime, also check the system requirements
for the version of .NET that you'll be using.
See supported OS [https://github.com/dotnet/core/tree/main/release-notes#supported-os].

Since Godot 4.2, projects written in C# support all desktop platforms (Windows, Linux,
and macOS), as well as Android and iOS.

Android support is currently experimental.

iOS support is currently experimental and has a few limitations.

- The official export templates for the iOS simulator only supports the x64 architecture.
- Exporting to iOS can only be done from a macOS device.

Currently, projects written in C# cannot be exported to the web platform. To use C#
on that platform, consider Godot 3 instead.
