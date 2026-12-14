# Variant

The most important data type in Godot.

## Description

In computer programming, a Variant class is a class that is designed to store a variety of other types. Dynamic programming languages like PHP, Lua, JavaScript and GDScript like to use them to store variables' data on the backend. With these Variants, properties are able to change value types freely.

```
var foo = 2 # foo is dynamically an integer
foo = "Now foo is a string!"
foo = RefCounted.new() # foo is an Object
var bar: int = 2 # bar is a statically typed integer.
# bar = "Uh oh! I can't make statically typed variables become a different type!"
```

```
// C# is statically typed. Once a variable has a type it cannot be changed. You can use the `var` keyword to let the compiler infer the type automatically.
var foo = 2; // Foo is a 32-bit integer (int). Be cautious, integers in GDScript are 64-bit and the direct C# equivalent is `long`.
// foo = "foo was and will always be an integer. It cannot be turned into a string!";
var boo = "Boo is a string!";
var ref = new RefCounted(); // var is especially useful when used together with a constructor.
// Godot also provides a Variant type that works like a union of all the Variant-compatible types.
Variant fooVar = 2; // fooVar is dynamically an integer (stored as a `long` in the Variant type).
fooVar = "Now fooVar is a string!";
fooVar = new RefCounted(); // fooVar is a GodotObject.
```

Godot tracks all scripting API variables within Variants. Without even realizing it, you use Variants all the time. When a particular language enforces its own rules for keeping data typed, then that language is applying its own custom logic over the base Variant scripting API.

- GDScript automatically wrap values in them. It keeps all data in plain Variants by default and then optionally enforces custom static typing rules on variable types.
- C# is statically typed, but uses its own implementation of the Variant type in place of Godot's Variant class when it needs to represent a dynamic value. C# Variant can be assigned any compatible type implicitly but converting requires an explicit cast.

The global @GlobalScope.typeof() function returns the enumerated value of the Variant type stored in the current variable (see Variant.Type).

```
var foo = 2
match typeof(foo):
    TYPE_NIL:
        print("foo is null")
    TYPE_INT:
        print("foo is an integer")
    TYPE_OBJECT:
        # Note that Objects are their own special category.
        # To get the name of the underlying Object type, you need the `get_class()` method.
        print("foo is a(n) %s" % foo.get_class()) # inject the class name into a formatted string.
        # Note that this does not get the script's `class_name` global identifier.
        # If the `class_name` is needed, use `foo.get_script().get_global_name()` instead.
```

```
Variant foo = 2;
switch (foo.VariantType)
{
    case Variant.Type.Nil:
        GD.Print("foo is null");
        break;
    case Variant.Type.Int:
        GD.Print("foo is an integer");
        break;
    case Variant.Type.Object:
        // Note that Objects are their own special category.
        // You can convert a Variant to a GodotObject and use reflection to get its name.
        GD.Print($"foo is a(n) {foo.AsGodotObject().GetType().Name}");
        break;
}
```

A Variant takes up only 20 bytes and can store almost any engine datatype inside of it. Variants are rarely used to hold information for long periods of time. Instead, they are used mainly for communication, editing, serialization and moving data around.

Godot has specifically invested in making its Variant class as flexible as possible; so much so that it is used for a multitude of operations to facilitate communication between all of Godot's systems.

A Variant:

- Can store almost any datatype.
- Can perform operations between many variants. GDScript uses Variant as its atomic/native datatype.
- Can be hashed, so it can be compared quickly to other variants.
- Can be used to convert safely between datatypes.
- Can be used to abstract calling methods and their arguments. Godot exports all its functions through variants.
- Can be used to defer calls or move data between threads.
- Can be serialized as binary and stored to disk, or transferred via network.
- Can be serialized to text and use it for printing values and editable settings.
- Can work as an exported property, so the editor can edit it universally.
- Can be used for dictionaries, arrays, parsers, etc.

Containers (Array and Dictionary): Both are implemented using variants. A Dictionary can match any datatype used as key to any other datatype. An Array just holds an array of Variants. Of course, a Variant can also hold a Dictionary and an Array inside, making it even more flexible.

Modifications to a container will modify all references to it. A Mutex should be created to lock it if multi-threaded access is desired.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Variant class introduction
# AABB

A 3D axis-aligned bounding box.

## Description

The AABB built-in Variant type represents an axis-aligned bounding box in a 3D space. It is defined by its position and size, which are Vector3. It is frequently used for fast overlap tests (see intersects()). Although AABB itself is axis-aligned, it can be combined with Transform3D to represent a rotated or skewed bounding box.

It uses floating-point coordinates. The 2D counterpart to AABB is Rect2. There is no version of AABB that uses integer coordinates.

Note: Negative values for size are not supported. With negative size, most AABB methods do not work correctly. Use abs() to get an equivalent AABB with a non-negative size.

Note: In a boolean context, an AABB evaluates to false if both position and size are zero (equal to Vector3.ZERO). Otherwise, it always evaluates to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Math documentation index
- Vector math
- Advanced vector math

## Properties

Vector3 | end | Vector3(0, 0, 0)
Vector3 | position | Vector3(0, 0, 0)
Vector3 | size | Vector3(0, 0, 0)

## Constructors

AABB | AABB()
AABB | AABB(from: AABB)
AABB | AABB(position: Vector3, size: Vector3)

## Methods

AABB | abs() const
bool | encloses(with: AABB) const
AABB | expand(to_point: Vector3) const
Vector3 | get_center() const
Vector3 | get_endpoint(idx: int) const
Vector3 | get_longest_axis() const
int | get_longest_axis_index() const
float | get_longest_axis_size() const
Vector3 | get_shortest_axis() const
int | get_shortest_axis_index() const
float | get_shortest_axis_size() const
Vector3 | get_support(direction: Vector3) const
float | get_volume() const
AABB | grow(by: float) const
bool | has_point(point: Vector3) const
bool | has_surface() const
bool | has_volume() const
AABB | intersection(with: AABB) const
bool | intersects(with: AABB) const
bool | intersects_plane(plane: Plane) const
Variant | intersects_ray(from: Vector3, dir: Vector3) const
Variant | intersects_segment(from: Vector3, to: Vector3) const
bool | is_equal_approx(aabb: AABB) const
bool | is_finite() const
AABB | merge(with: AABB) const

## Operators

bool | operator !=(right: AABB)
AABB | operator *(right: Transform3D)
bool | operator ==(right: AABB)

---

## Property Descriptions

Vector3 end = Vector3(0, 0, 0) 

The ending point. This is usually the corner on the top-right and back of the bounding box, and is equivalent to position + size. Setting this point affects the size.

---

Vector3 position = Vector3(0, 0, 0) 

The origin point. This is usually the corner on the bottom-left and forward of the bounding box.

---

Vector3 size = Vector3(0, 0, 0) 

The bounding box's width, height, and depth starting from position. Setting this value also affects the end point.

Note: It's recommended setting the width, height, and depth to non-negative values. This is because most methods in Godot assume that the position is the bottom-left-forward corner, and the end is the top-right-back corner. To get an equivalent bounding box with non-negative size, use abs().

---

## Constructor Descriptions

AABB AABB() 

Constructs an AABB with its position and size set to Vector3.ZERO.

---

AABB AABB(from: AABB)

Constructs an AABB as a copy of the given AABB.

---

AABB AABB(position: Vector3, size: Vector3)

Constructs an AABB by position and size.

---

## Method Descriptions

AABB abs() const 

Returns an AABB equivalent to this bounding box, with its width, height, and depth modified to be non-negative values.

```
var box = AABB(Vector3(5, 0, 5), Vector3(-20, -10, -5))
var absolute = box.abs()
print(absolute.position) # Prints (-15.0, -10.0, 0.0)
print(absolute.size)     # Prints (20.0, 10.0, 5.0)
```

```
var box = new Aabb(new Vector3(5, 0, 5), new Vector3(-20, -10, -5));
var absolute = box.Abs();
GD.Print(absolute.Position); // Prints (-15, -10, 0)
GD.Print(absolute.Size);     // Prints (20, 10, 5)
```

Note: It's recommended to use this method when size is negative, as most other methods in Godot assume that the size's components are greater than 0.

---

bool encloses(with: AABB) const 

Returns true if this bounding box completely encloses the with box. The edges of both boxes are included.

```
var a = AABB(Vector3(0, 0, 0), Vector3(4, 4, 4))
var b = AABB(Vector3(1, 1, 1), Vector3(3, 3, 3))
var c = AABB(Vector3(2, 2, 2), Vector3(8, 8, 8))
print(a.encloses(a)) # Prints true
print(a.encloses(b)) # Prints true
print(a.encloses(c)) # Prints false
```

```
var a = new Aabb(new Vector3(0, 0, 0), new Vector3(4, 4, 4));
var b = new Aabb(new Vector3(1, 1, 1), new Vector3(3, 3, 3));
var c = new Aabb(new Vector3(2, 2, 2), new Vector3(8, 8, 8));
GD.Print(a.Encloses(a)); // Prints True
GD.Print(a.Encloses(b)); // Prints True
GD.Print(a.Encloses(c)); // Prints False
```

---

AABB expand(to_point: Vector3) const 

Returns a copy of this bounding box expanded to align the edges with the given to_point, if necessary.

```
var box = AABB(Vector3(0, 0, 0), Vector3(5, 2, 5))
box = box.expand(Vector3(10, 0, 0))
print(box.position) # Prints (0.0, 0.0, 0.0)
print(box.size)     # Prints (10.0, 2.0, 5.0)
box = box.expand(Vector3(-5, 0, 5))
print(box.position) # Prints (-5.0, 0.0, 0.0)
print(box.size)     # Prints (15.0, 2.0, 5.0)
```

```
var box = new Aabb(new Vector3(0, 0, 0), new Vector3(5, 2, 5));
box = box.Expand(new Vector3(10, 0, 0));
GD.Print(box.Position); // Prints (0, 0, 0)
GD.Print(box.Size);     // Prints (10, 2, 5)
box = box.Expand(new Vector3(-5, 0, 5));
GD.Print(box.Position); // Prints (-5, 0, 0)
GD.Print(box.Size);     // Prints (15, 2, 5)
```

---

Vector3 get_center() const 

Returns the center point of the bounding box. This is the same as position + (size / 2.0).

---

Vector3 get_endpoint(idx: int) const 

Returns the position of one of the 8 vertices that compose this bounding box. With an idx of 0 this is the same as position, and an idx of 7 is the same as end.

---

Vector3 get_longest_axis() const 

Returns the longest normalized axis of this bounding box's size, as a Vector3 (Vector3.RIGHT, Vector3.UP, or Vector3.BACK).

```
var box = AABB(Vector3(0, 0, 0), Vector3(2, 4, 8))
print(box.get_longest_axis())       # Prints (0.0, 0.0, 1.0)
print(box.get_longest_axis_index()) # Prints 2
print(box.get_longest_axis_size())  # Prints 8.0
```

```
var box = new Aabb(new Vector3(0, 0, 0), new Vector3(2, 4, 8));
GD.Print(box.GetLongestAxis());      // Prints (0, 0, 1)
GD.Print(box.GetLongestAxisIndex()); // Prints Z
GD.Print(box.GetLongestAxisSize());  // Prints 8
```

See also get_longest_axis_index() and get_longest_axis_size().

---

int get_longest_axis_index() const 

Returns the index to the longest axis of this bounding box's size (see Vector3.AXIS_X, Vector3.AXIS_Y, and Vector3.AXIS_Z).

For an example, see get_longest_axis().

---

float get_longest_axis_size() const 

Returns the longest dimension of this bounding box's size.

For an example, see get_longest_axis().

---

Vector3 get_shortest_axis() const 

Returns the shortest normalized axis of this bounding box's size, as a Vector3 (Vector3.RIGHT, Vector3.UP, or Vector3.BACK).

```
var box = AABB(Vector3(0, 0, 0), Vector3(2, 4, 8))
print(box.get_shortest_axis())       # Prints (1.0, 0.0, 0.0)
print(box.get_shortest_axis_index()) # Prints 0
print(box.get_shortest_axis_size())  # Prints 2.0
```

```
var box = new Aabb(new Vector3(0, 0, 0), new Vector3(2, 4, 8));
GD.Print(box.GetShortestAxis());      // Prints (1, 0, 0)
GD.Print(box.GetShortestAxisIndex()); // Prints X
GD.Print(box.GetShortestAxisSize());  // Prints 2
```

See also get_shortest_axis_index() and get_shortest_axis_size().

---

int get_shortest_axis_index() const 

Returns the index to the shortest axis of this bounding box's size (see Vector3.AXIS_X, Vector3.AXIS_Y, and Vector3.AXIS_Z).

For an example, see get_shortest_axis().

---

float get_shortest_axis_size() const 

Returns the shortest dimension of this bounding box's size.

For an example, see get_shortest_axis().

---

Vector3 get_support(direction: Vector3) const 

Returns the vertex's position of this bounding box that's the farthest in the given direction. This point is commonly known as the support point in collision detection algorithms.

---

float get_volume() const 

Returns the bounding box's volume. This is equivalent to size.x * size.y * size.z. See also has_volume().

---

AABB grow(by: float) const 

Returns a copy of this bounding box extended on all sides by the given amount by. A negative amount shrinks the box instead.

```
var a = AABB(Vector3(4, 4, 4), Vector3(8, 8, 8)).grow(4)
print(a.position) # Prints (0.0, 0.0, 0.0)
print(a.size)     # Prints (16.0, 16.0, 16.0)
var b = AABB(Vector3(0, 0, 0), Vector3(8, 4, 2)).grow(2)
print(b.position) # Prints (-2.0, -2.0, -2.0)
print(b.size)     # Prints (12.0, 8.0, 6.0)
```

```
var a = new Aabb(new Vector3(4, 4, 4), new Vector3(8, 8, 8)).Grow(4);
GD.Print(a.Position); // Prints (0, 0, 0)
GD.Print(a.Size);     // Prints (16, 16, 16)
var b = new Aabb(new Vector3(0, 0, 0), new Vector3(8, 4, 2)).Grow(2);
GD.Print(b.Position); // Prints (-2, -2, -2)
GD.Print(b.Size);     // Prints (12, 8, 6)
```

---

bool has_point(point: Vector3) const 

Returns true if the bounding box contains the given point. By convention, points exactly on the right, top, and front sides are not included.

Note: This method is not reliable for AABB with a negative size. Use abs() first to get a valid bounding box.

---

bool has_surface() const 

Returns true if this bounding box has a surface or a length, that is, at least one component of size is greater than 0. Otherwise, returns false.

---

bool has_volume() const 

Returns true if this bounding box's width, height, and depth are all positive. See also get_volume().

---

AABB intersection(with: AABB) const 

Returns the intersection between this bounding box and with. If the boxes do not intersect, returns an empty AABB. If the boxes intersect at the edge, returns a flat AABB with no volume (see has_surface() and has_volume()).

```
var box1 = AABB(Vector3(0, 0, 0), Vector3(5, 2, 8))
var box2 = AABB(Vector3(2, 0, 2), Vector3(8, 4, 4))
var intersection = box1.intersection(box2)
print(intersection.position) # Prints (2.0, 0.0, 2.0)
print(intersection.size)     # Prints (3.0, 2.0, 4.0)
```

```
var box1 = new Aabb(new Vector3(0, 0, 0), new Vector3(5, 2, 8));
var box2 = new Aabb(new Vector3(2, 0, 2), new Vector3(8, 4, 4));
var intersection = box1.Intersection(box2);
GD.Print(intersection.Position); // Prints (2, 0, 2)
GD.Print(intersection.Size);     // Prints (3, 2, 4)
```

Note: If you only need to know whether two bounding boxes are intersecting, use intersects(), instead.

---

bool intersects(with: AABB) const 

Returns true if this bounding box overlaps with the box with. The edges of both boxes are always excluded.

---

bool intersects_plane(plane: Plane) const 

Returns true if this bounding box is on both sides of the given plane.

---

Variant intersects_ray(from: Vector3, dir: Vector3) const 

Returns the first point where this bounding box and the given ray intersect, as a Vector3. If no intersection occurs, returns null.

The ray begin at from, faces dir and extends towards infinity.

---

Variant intersects_segment(from: Vector3, to: Vector3) const 

Returns the first point where this bounding box and the given segment intersect, as a Vector3. If no intersection occurs, returns null.

The segment begins at from and ends at to.

---

bool is_equal_approx(aabb: AABB) const 

Returns true if this bounding box and aabb are approximately equal, by calling Vector3.is_equal_approx() on the position and the size.

---

bool is_finite() const 

Returns true if this bounding box's values are finite, by calling Vector3.is_finite() on the position and the size.

---

AABB merge(with: AABB) const 

Returns an AABB that encloses both this bounding box and with around the edges. See also encloses().

---

## Operator Descriptions

bool operator !=(right: AABB) 

Returns true if the position or size of both bounding boxes are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

AABB operator *(right: Transform3D) 

Inversely transforms (multiplies) the AABB by the given Transform3D transformation matrix, under the assumption that the transformation basis is orthonormal (i.e. rotation/reflection is fine, scaling/skew is not).

aabb * transform is equivalent to transform.inverse() * aabb. See Transform3D.inverse().

For transforming by inverse of an affine transformation (e.g. with scaling) transform.affine_inverse() * aabb can be used instead. See Transform3D.affine_inverse().

---

bool operator ==(right: AABB) 

Returns true if both position and size of the bounding boxes are exactly equal, respectively.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.
# Array

A built-in data structure that holds a sequence of elements.

## Description

An array data structure that can contain a sequence of elements of any Variant type by default. Values can optionally be constrained to a specific type by creating a typed array. Elements are accessed by a numerical index starting at 0. Negative indices are used to count from the back (-1 is the last element, -2 is the second to last, etc.).

```
var array = ["First", 2, 3, "Last"]
print(array[0])  # Prints "First"
print(array[2])  # Prints 3
print(array[-1]) # Prints "Last"
array[1] = "Second"
print(array[1])  # Prints "Second"
print(array[-3]) # Prints "Second"
# This typed array can only contain integers.
# Attempting to add any other type will result in an error.
var typed_array: Array[int] = [1, 2, 3]
```

```
Godot.Collections.Array array = ["First", 2, 3, "Last"];
GD.Print(array[0]); // Prints "First"
GD.Print(array[2]); // Prints 3
GD.Print(array[^1]); // Prints "Last"
array[1] = "Second";
GD.Print(array[1]); // Prints "Second"
GD.Print(array[^3]); // Prints "Second"
// This typed array can only contain integers.
// Attempting to add any other type will result in an error.
Godot.Collections.Array typedArray = [1, 2, 3];
```

Note: Arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate().

Note: Erasing elements while iterating over arrays is not supported and will result in unpredictable behavior.

Note: In a boolean context, an array will evaluate to false if it's empty ([]). Otherwise, an array will always evaluate to true.

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedInt64Array versus Array[int]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

Array | Array()
Array | Array(base: Array, type: int, class_name: StringName, script: Variant)
Array | Array(from: Array)
Array | Array(from: PackedByteArray)
Array | Array(from: PackedColorArray)
Array | Array(from: PackedFloat32Array)
Array | Array(from: PackedFloat64Array)
Array | Array(from: PackedInt32Array)
Array | Array(from: PackedInt64Array)
Array | Array(from: PackedStringArray)
Array | Array(from: PackedVector2Array)
Array | Array(from: PackedVector3Array)
Array | Array(from: PackedVector4Array)

## Methods

bool | all(method: Callable) const
bool | any(method: Callable) const
void | append(value: Variant)
void | append_array(array: Array)
void | assign(array: Array)
Variant | back() const
int | bsearch(value: Variant, before: bool = true) const
int | bsearch_custom(value: Variant, func: Callable, before: bool = true) const
void | clear()
int | count(value: Variant) const
Array | duplicate(deep: bool = false) const
Array | duplicate_deep(deep_subresources_mode: int = 1) const
void | erase(value: Variant)
void | fill(value: Variant)
Array | filter(method: Callable) const
int | find(what: Variant, from: int = 0) const
int | find_custom(method: Callable, from: int = 0) const
Variant | front() const
Variant | get(index: int) const
int | get_typed_builtin() const
StringName | get_typed_class_name() const
Variant | get_typed_script() const
bool | has(value: Variant) const
int | hash() const
int | insert(position: int, value: Variant)
bool | is_empty() const
bool | is_read_only() const
bool | is_same_typed(array: Array) const
bool | is_typed() const
void | make_read_only()
Array | map(method: Callable) const
Variant | max() const
Variant | min() const
Variant | pick_random() const
Variant | pop_at(position: int)
Variant | pop_back()
Variant | pop_front()
void | push_back(value: Variant)
void | push_front(value: Variant)
Variant | reduce(method: Callable, accum: Variant = null) const
void | remove_at(position: int)
int | resize(size: int)
void | reverse()
int | rfind(what: Variant, from: int = -1) const
int | rfind_custom(method: Callable, from: int = -1) const
void | set(index: int, value: Variant)
void | shuffle()
int | size() const
Array | slice(begin: int, end: int = 2147483647, step: int = 1, deep: bool = false) const
void | sort()
void | sort_custom(func: Callable)

## Operators

bool | operator !=(right: Array)
Array | operator +(right: Array)
bool | operator <(right: Array)
bool | operator <=(right: Array)
bool | operator ==(right: Array)
bool | operator >(right: Array)
bool | operator >=(right: Array)
Variant | operator [](index: int)

---

## Constructor Descriptions

Array Array() 

Constructs an empty Array.

---

Array Array(base: Array, type: int, class_name: StringName, script: Variant)

Creates a typed array from the base array. A typed array can only contain elements of the given type, or that inherit from the given class, as described by this constructor's parameters:

- type is the built-in Variant type, as one the Variant.Type constants.
- class_name is the built-in class name (see Object.get_class()).
- script is the associated script. It must be a Script instance or null.

If type is not @GlobalScope.TYPE_OBJECT, class_name must be an empty StringName and script must be null.

```gdscript
class_name Sword
extends Node
class Stats:
    pass
func _ready():
    var a = Array([], TYPE_INT, "", null)               # Array[int]
    var b = Array([], TYPE_OBJECT, "Node", null)        # Array[Node]
    var c = Array([], TYPE_OBJECT, "Node", Sword)       # Array[Sword]
    var d = Array([], TYPE_OBJECT, "RefCounted", Stats) # Array[Stats]
```

The base array's elements are converted when necessary. If this is not possible or base is already typed, this constructor fails and returns an empty Array.

In GDScript, this constructor is usually not necessary, as it is possible to create a typed array through static typing:

```gdscript
var numbers: Array[float] = []
var children: Array[Node] = [$Node, $Sprite2D, $RigidBody3D]
var integers: Array[int] = [0.2, 4.5, -2.0]
print(integers) # Prints [0, 4, -2]
```

---

Array Array(from: Array)

Returns the same array as from. If you need a copy of the array, use duplicate().

---

Array Array(from: PackedByteArray)

Constructs an array from a PackedByteArray.

---

Array Array(from: PackedColorArray)

Constructs an array from a PackedColorArray.

---

Array Array(from: PackedFloat32Array)

Constructs an array from a PackedFloat32Array.

---

Array Array(from: PackedFloat64Array)

Constructs an array from a PackedFloat64Array.

---

Array Array(from: PackedInt32Array)

Constructs an array from a PackedInt32Array.

---

Array Array(from: PackedInt64Array)

Constructs an array from a PackedInt64Array.

---

Array Array(from: PackedStringArray)

Constructs an array from a PackedStringArray.

---

Array Array(from: PackedVector2Array)

Constructs an array from a PackedVector2Array.

---

Array Array(from: PackedVector3Array)

Constructs an array from a PackedVector3Array.

---

Array Array(from: PackedVector4Array)

Constructs an array from a PackedVector4Array.

---

## Method Descriptions

bool all(method: Callable) const 

Calls the given Callable on each element in the array and returns true if the Callable returns true for all elements in the array. If the Callable returns false for one array element or more, this method returns false.

The method should take one Variant parameter (the current array element) and return a bool.

```
func greater_than_5(number):
    return number > 5
func _ready():
    print([6, 10, 6].all(greater_than_5)) # Prints true (3/3 elements evaluate to true).
    print([4, 10, 4].all(greater_than_5)) # Prints false (1/3 elements evaluate to true).
    print([4, 4, 4].all(greater_than_5))  # Prints false (0/3 elements evaluate to true).
    print([].all(greater_than_5))         # Prints true (0/0 elements evaluate to true).
    # Same as the first line above, but using a lambda function.
    print([6, 10, 6].all(func(element): return element > 5)) # Prints true
```

```
private static bool GreaterThan5(int number)
{
    return number > 5;
}
public override void _Ready()
{
    // Prints True (3/3 elements evaluate to true).
    GD.Print(new Godot.Collections.Array { 6, 10, 6 }.All(GreaterThan5));
    // Prints False (1/3 elements evaluate to true).
    GD.Print(new Godot.Collections.Array { 4, 10, 4 }.All(GreaterThan5));
    // Prints False (0/3 elements evaluate to true).
    GD.Print(new Godot.Collections.Array { 4, 4, 4 }.All(GreaterThan5));
    // Prints True (0/0 elements evaluate to true).
    GD.Print(new Godot.Collections.Array { }.All(GreaterThan5));
    // Same as the first line above, but using a lambda function.
    GD.Print(new Godot.Collections.Array { 6, 10, 6 }.All(element => element > 5)); // Prints True
}
```

See also any(), filter(), map() and reduce().

Note: Unlike relying on the size of an array returned by filter(), this method will return as early as possible to improve performance (especially with large arrays).

Note: For an empty array, this method always [https://en.wikipedia.org/wiki/Vacuous_truth] returns true.

---

bool any(method: Callable) const 

Calls the given Callable on each element in the array and returns true if the Callable returns true for one or more elements in the array. If the Callable returns false for all elements in the array, this method returns false.

The method should take one Variant parameter (the current array element) and return a bool.

```gdscript
func greater_than_5(number):
    return number > 5
func _ready():
    print([6, 10, 6].any(greater_than_5)) # Prints true (3 elements evaluate to true).
    print([4, 10, 4].any(greater_than_5)) # Prints true (1 elements evaluate to true).
    print([4, 4, 4].any(greater_than_5))  # Prints false (0 elements evaluate to true).
    print([].any(greater_than_5))         # Prints false (0 elements evaluate to true).
    # Same as the first line above, but using a lambda function.
    print([6, 10, 6].any(func(number): return number > 5)) # Prints true
```

See also all(), filter(), map() and reduce().

Note: Unlike relying on the size of an array returned by filter(), this method will return as early as possible to improve performance (especially with large arrays).

Note: For an empty array, this method always returns false.

---

void append(value: Variant) 

Appends value at the end of the array (alias of push_back()).

---

void append_array(array: Array) 

Appends another array at the end of this array.

```gdscript
var numbers = [1, 2, 3]
var extra = [4, 5, 6]
numbers.append_array(extra)
print(numbers) # Prints [1, 2, 3, 4, 5, 6]
```

---

void assign(array: Array) 

Assigns elements of another array into the array. Resizes the array to match array. Performs type conversions if the array is typed.

---

Variant back() const 

Returns the last element of the array. If the array is empty, fails and returns null. See also front().

Note: Unlike with the [] operator (array[-1]), an error is generated without stopping project execution.

---

int bsearch(value: Variant, before: bool = true) const 

Returns the index of value in the sorted array. If it cannot be found, returns where value should be inserted to keep the array sorted. The algorithm used is binary search [https://en.wikipedia.org/wiki/Binary_search_algorithm].

If before is true (as by default), the returned index comes before all existing elements equal to value in the array.

```gdscript
var numbers = [2, 4, 8, 10]
var idx = numbers.bsearch(7)
numbers.insert(idx, 7)
print(numbers) # Prints [2, 4, 7, 8, 10]
var fruits = ["Apple", "Lemon", "Lemon", "Orange"]
print(fruits.bsearch("Lemon", true))  # Prints 1, points at the first "Lemon".
print(fruits.bsearch("Lemon", false)) # Prints 3, points at "Orange".
```

Note: Calling bsearch() on an unsorted array will result in unexpected behavior. Use sort() before calling this method.

---

int bsearch_custom(value: Variant, func: Callable, before: bool = true) const 

Returns the index of value in the sorted array. If it cannot be found, returns where value should be inserted to keep the array sorted (using func for the comparisons). The algorithm used is binary search [https://en.wikipedia.org/wiki/Binary_search_algorithm].

Similar to sort_custom(), func is called as many times as necessary, receiving one array element and value as arguments. The function should return true if the array element should be behind value, otherwise it should return false.

If before is true (as by default), the returned index comes before all existing elements equal to value in the array.

```gdscript
func sort_by_amount(a, b):
    if a[1] < b[1]:
        return true
    return false
func _ready():
    var my_items = [["Tomato", 2], ["Kiwi", 5], ["Rice", 9]]
    var apple = ["Apple", 5]
    # "Apple" is inserted before "Kiwi".
    my_items.insert(my_items.bsearch_custom(apple, sort_by_amount, true), apple)
    var banana = ["Banana", 5]
    # "Banana" is inserted after "Kiwi".
    my_items.insert(my_items.bsearch_custom(banana, sort_by_amount, false), banana)
    # Prints [["Tomato", 2], ["Apple", 5], ["Kiwi", 5], ["Banana", 5], ["Rice", 9]]
    print(my_items)
```

Note: Calling bsearch_custom() on an unsorted array will result in unexpected behavior. Use sort_custom() with func before calling this method.

---

void clear() 

Removes all elements from the array. This is equivalent to using resize() with a size of 0.

---

int count(value: Variant) const 

Returns the number of times an element is in the array.

To count how many elements in an array satisfy a condition, see reduce().

---

Array duplicate(deep: bool = false) const 

Returns a new copy of the array.

By default, a shallow copy is returned: all nested Array, Dictionary, and Resource elements are shared with the original array. Modifying any of those in one array will also affect them in the other.

If deep is true, a deep copy is returned: all nested arrays and dictionaries are also duplicated (recursively). Any Resource is still shared with the original array, though.

---

Array duplicate_deep(deep_subresources_mode: int = 1) const 

Duplicates this array, deeply, like duplicate() when passing true, with extra control over how subresources are handled.

deep_subresources_mode must be one of the values from DeepDuplicateMode. By default, only internal resources will be duplicated (recursively).

---

void erase(value: Variant) 

Finds and removes the first occurrence of value from the array. If value does not exist in the array, nothing happens. To remove an element by index, use remove_at() instead.

Note: This method shifts every element's index after the removed value back, which may have a noticeable performance cost, especially on larger arrays.

Note: Erasing elements while iterating over arrays is not supported and will result in unpredictable behavior.

---

void fill(value: Variant) 

Assigns the given value to all elements in the array.

This method can often be combined with resize() to create an array with a given size and initialized elements:

```
var array = []
array.resize(5)
array.fill(2)
print(array) # Prints [2, 2, 2, 2, 2]
```

```
Godot.Collections.Array array = [];
array.Resize(5);
array.Fill(2);
GD.Print(array); // Prints [2, 2, 2, 2, 2]
```

Note: If value is a Variant passed by reference (Object-derived, Array, Dictionary, etc.), the array will be filled with references to the same value, which are not duplicates.

---

Array filter(method: Callable) const 

Calls the given Callable on each element in the array and returns a new, filtered Array.

The method receives one of the array elements as an argument, and should return true to add the element to the filtered array, or false to exclude it.

```gdscript
func is_even(number):
    return number % 2 == 0
func _ready():
    print([1, 4, 5, 8].filter(is_even)) # Prints [4, 8]
    # Same as above, but using a lambda function.
    print([1, 4, 5, 8].filter(func(number): return number % 2 == 0))
```

See also any(), all(), map() and reduce().

---

int find(what: Variant, from: int = 0) const 

Returns the index of the first occurrence of what in this array, or -1 if there are none. The search's start can be specified with from, continuing to the end of the array.

Note: If you just want to know whether the array contains what, use has() (Contains in C#). In GDScript, you may also use the in operator.

Note: For performance reasons, the search is affected by what's Variant.Type. For example, 7 (int) and 7.0 (float) are not considered equal for this method.

---

int find_custom(method: Callable, from: int = 0) const 

Returns the index of the first element in the array that causes method to return true, or -1 if there are none. The search's start can be specified with from, continuing to the end of the array.

method is a callable that takes an element of the array, and returns a bool.

Note: If you just want to know whether the array contains anything that satisfies method, use any().

```
func is_even(number):
    return number % 2 == 0
func _ready():
    print([1, 3, 4, 7].find_custom(is_even.bind())) # Prints 2
# Another example using `bind()` to pass an additional parameter:
func is_specific_number(number, expected):
    return number == expected
func _ready():
    print([1, 3, 4, 7].find_custom(is_specific_number.bind(4))) # Prints 2
```

---

Variant front() const 

Returns the first element of the array. If the array is empty, fails and returns null. See also back().

Note: Unlike with the [] operator (array[0]), an error is generated without stopping project execution.

---

Variant get(index: int) const 

Returns the element at the given index in the array. If index is out-of-bounds or negative, this method fails and returns null.

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

int get_typed_builtin() const 

Returns the built-in Variant type of the typed array as a Variant.Type constant. If the array is not typed, returns @GlobalScope.TYPE_NIL. See also is_typed().

---

StringName get_typed_class_name() const 

Returns the built-in class name of the typed array, if the built-in Variant type @GlobalScope.TYPE_OBJECT. Otherwise, returns an empty StringName. See also is_typed() and Object.get_class().

---

Variant get_typed_script() const 

Returns the Script instance associated with this typed array, or null if it does not exist. See also is_typed().

---

bool has(value: Variant) const 

Returns true if the array contains the given value.

```
print(["inside", 7].has("inside"))  # Prints true
print(["inside", 7].has("outside")) # Prints false
print(["inside", 7].has(7))         # Prints true
print(["inside", 7].has("7"))       # Prints false
```

```
Godot.Collections.Array arr = ["inside", 7];
// By C# convention, this method is renamed to `Contains`.
GD.Print(arr.Contains("inside"));  // Prints True
GD.Print(arr.Contains("outside")); // Prints False
GD.Print(arr.Contains(7));         // Prints True
GD.Print(arr.Contains("7"));       // Prints False
```

In GDScript, this is equivalent to the in operator:

```gdscript
if 4 in [2, 4, 6, 8]:
    print("4 is here!") # Will be printed.
```

Note: For performance reasons, the search is affected by the value's Variant.Type. For example, 7 (int) and 7.0 (float) are not considered equal for this method.

---

int hash() const 

Returns a hashed 32-bit integer value representing the array and its contents.

Note: Arrays with equal hash values are not guaranteed to be the same, as a result of hash collisions. On the contrary, arrays with different hash values are guaranteed to be different.

---

int insert(position: int, value: Variant) 

Inserts a new element (value) at a given index (position) in the array. position should be between 0 and the array's size(). If negative, position is considered relative to the end of the array.

Returns @GlobalScope.OK on success, or one of the other Error constants if this method fails.

Note: Every element's index after position needs to be shifted forward, which may have a noticeable performance cost, especially on larger arrays.

---

bool is_empty() const 

Returns true if the array is empty ([]). See also size().

---

bool is_read_only() const 

Returns true if the array is read-only. See make_read_only().

In GDScript, arrays are automatically read-only if declared with the const keyword.

---

bool is_same_typed(array: Array) const 

Returns true if this array is typed the same as the given array. See also is_typed().

---

bool is_typed() const 

Returns true if the array is typed. Typed arrays can only contain elements of a specific type, as defined by the typed array constructor. The methods of a typed array are still expected to return a generic Variant.

In GDScript, it is possible to define a typed array with static typing:

```gdscript
var numbers: Array[float] = [0.2, 4.2, -2.0]
print(numbers.is_typed()) # Prints true
```

---

void make_read_only() 

Makes the array read-only. The array's elements cannot be overridden with different values, and their order cannot change. Does not apply to nested elements, such as dictionaries.

In GDScript, arrays are automatically read-only if declared with the const keyword.

---

Array map(method: Callable) const 

Calls the given Callable for each element in the array and returns a new array filled with values returned by the method.

The method should take one Variant parameter (the current array element) and can return any Variant.

```gdscript
func double(number):
    return number * 2
func _ready():
    print([1, 2, 3].map(double)) # Prints [2, 4, 6]
    # Same as above, but using a lambda function.
    print([1, 2, 3].map(func(element): return element * 2))
```

See also filter(), reduce(), any() and all().

---

Variant max() const 

Returns the maximum value contained in the array, if all elements can be compared. Otherwise, returns null. See also min().

To find the maximum value using a custom comparator, you can use reduce().

---

Variant min() const 

Returns the minimum value contained in the array, if all elements can be compared. Otherwise, returns null. See also max().

---

Variant pick_random() const 

Returns a random element from the array. Generates an error and returns null if the array is empty.

```
# May print 1, 2, 3.25, or "Hi".
print([1, 2, 3.25, "Hi"].pick_random())
```

```
Godot.Collections.Array array = [1, 2, 3.25f, "Hi"];
GD.Print(array.PickRandom()); // May print 1, 2, 3.25, or "Hi".
```

Note: Like many similar functions in the engine (such as @GlobalScope.randi() or shuffle()), this method uses a common, global random seed. To get a predictable outcome from this method, see @GlobalScope.seed().

---

Variant pop_at(position: int) 

Removes and returns the element of the array at index position. If negative, position is considered relative to the end of the array. Returns null if the array is empty. If position is out of bounds, an error message is also generated.

Note: This method shifts every element's index after position back, which may have a noticeable performance cost, especially on larger arrays.

---

Variant pop_back() 

Removes and returns the last element of the array. Returns null if the array is empty, without generating an error. See also pop_front().

---

Variant pop_front() 

Removes and returns the first element of the array. Returns null if the array is empty, without generating an error. See also pop_back().

Note: This method shifts every other element's index back, which may have a noticeable performance cost, especially on larger arrays.

---

void push_back(value: Variant) 

Appends an element at the end of the array. See also push_front().

---

void push_front(value: Variant) 

Adds an element at the beginning of the array. See also push_back().

Note: This method shifts every other element's index forward, which may have a noticeable performance cost, especially on larger arrays.

---

Variant reduce(method: Callable, accum: Variant = null) const 

Calls the given Callable for each element in array, accumulates the result in accum, then returns it.

The method takes two arguments: the current value of accum and the current array element. If accum is null (as by default), the iteration will start from the second element, with the first one used as initial value of accum.

```gdscript
func sum(accum, number):
    return accum + number
func _ready():
    print([1, 2, 3].reduce(sum, 0))  # Prints 6
    print([1, 2, 3].reduce(sum, 10)) # Prints 16
    # Same as above, but using a lambda function.
    print([1, 2, 3].reduce(func(accum, number): return accum + number, 10))
```

If max() is not desirable, this method may also be used to implement a custom comparator:

```gdscript
func _ready():
    var arr = [Vector2i(5, 0), Vector2i(3, 4), Vector2i(1, 2)]
    var longest_vec = arr.reduce(func(max, vec): return vec if is_length_greater(vec, max) else max)
    print(longest_vec) # Prints (3, 4)
func is_length_greater(a, b):
    return a.length() > b.length()
```

This method can also be used to count how many elements in an array satisfy a certain condition, similar to count():

```gdscript
func is_even(number):
    return number % 2 == 0
func _ready():
    var arr = [1, 2, 3, 4, 5]
    # If the current element is even, increment count, otherwise leave count the same.
    var even_count = arr.reduce(func(count, next): return count + 1 if is_even(next) else count, 0)
    print(even_count) # Prints 2
```

See also map(), filter(), any(), and all().

---

void remove_at(position: int) 

Removes the element from the array at the given index (position). If the index is out of bounds, this method fails. If the index is negative, position is considered relative to the end of the array.

If you need to return the removed element, use pop_at(). To remove an element by value, use erase() instead.

Note: This method shifts every element's index after position back, which may have a noticeable performance cost, especially on larger arrays.

---

int resize(size: int) 

Sets the array's number of elements to size. If size is smaller than the array's current size, the elements at the end are removed. If size is greater, new default elements (usually null) are added, depending on the array's type.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_LOCKED if the array is read-only, @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

Note: Calling this method once and assigning the new values is faster than calling append() for every new element.

---

void reverse() 

Reverses the order of all elements in the array.

---

int rfind(what: Variant, from: int = -1) const 

Returns the index of the last occurrence of what in this array, or -1 if there are none. The search's start can be specified with from, continuing to the beginning of the array. This method is the reverse of find().

---

int rfind_custom(method: Callable, from: int = -1) const 

Returns the index of the last element of the array that causes method to return true, or -1 if there are none. The search's start can be specified with from, continuing to the beginning of the array. This method is the reverse of find_custom().

---

void set(index: int, value: Variant) 

Sets the value of the element at the given index to the given value. This will not change the size of the array, it only changes the value at an index already in the array. This is the same as using the [] operator (array[index] = value).

---

void shuffle() 

Shuffles all elements of the array in a random order.

Note: Like many similar functions in the engine (such as @GlobalScope.randi() or pick_random()), this method uses a common, global random seed. To get a predictable outcome from this method, see @GlobalScope.seed().

---

int size() const 

Returns the number of elements in the array. Empty arrays ([]) always return 0. See also is_empty().

---

Array slice(begin: int, end: int = 2147483647, step: int = 1, deep: bool = false) const 

Returns a new Array containing this array's elements, from index begin (inclusive) to end (exclusive), every step elements.

If either begin or end are negative, their value is relative to the end of the array.

If step is negative, this method iterates through the array in reverse, returning a slice ordered backwards. For this to work, begin must be greater than end.

If deep is true, all nested Array and Dictionary elements in the slice are duplicated from the original, recursively. See also duplicate().

```gdscript
var letters = ["A", "B", "C", "D", "E", "F"]
print(letters.slice(0, 2))  # Prints ["A", "B"]
print(letters.slice(2, -2)) # Prints ["C", "D"]
print(letters.slice(-2, 6)) # Prints ["E", "F"]
print(letters.slice(0, 6, 2))  # Prints ["A", "C", "E"]
print(letters.slice(4, 1, -1)) # Prints ["E", "D", "C"]
```

---

void sort() 

Sorts the array in ascending order. The final order is dependent on the "less than" (<) comparison between elements.

```
var numbers = [10, 5, 2.5, 8]
numbers.sort()
print(numbers) # Prints [2.5, 5, 8, 10]
```

```
Godot.Collections.Array numbers = [10, 5, 2.5, 8];
numbers.Sort();
GD.Print(numbers); // Prints [2.5, 5, 8, 10]
```

Note: The sorting algorithm used is not stable [https://en.wikipedia.org/wiki/Sorting_algorithm#Stability]. This means that equivalent elements (such as 2 and 2.0) may have their order changed when calling sort().

---

void sort_custom(func: Callable) 

Sorts the array using a custom Callable.

func is called as many times as necessary, receiving two array elements as arguments. The function should return true if the first element should be moved before the second one, otherwise it should return false.

```gdscript
func sort_ascending(a, b):
    if a[1] < b[1]:
        return true
    return false
func _ready():
    var my_items = [["Tomato", 5], ["Apple", 9], ["Rice", 4]]
    my_items.sort_custom(sort_ascending)
    print(my_items) # Prints [["Rice", 4], ["Tomato", 5], ["Apple", 9]]
    # Sort descending, using a lambda function.
    my_items.sort_custom(func(a, b): return a[1] > b[1])
    print(my_items) # Prints [["Apple", 9], ["Tomato", 5], ["Rice", 4]]
```

It may also be necessary to use this method to sort strings by natural order, with String.naturalnocasecmp_to(), as in the following example:

```gdscript
var files = ["newfile1", "newfile2", "newfile10", "newfile11"]
files.sort_custom(func(a, b): return a.naturalnocasecmp_to(b) < 0)
print(files) # Prints ["newfile1", "newfile2", "newfile10", "newfile11"]
```

Note: In C#, this method is not supported.

Note: The sorting algorithm used is not stable [https://en.wikipedia.org/wiki/Sorting_algorithm#Stability]. This means that values considered equal may have their order changed when calling this method.

Note: You should not randomize the return value of func, as the heapsort algorithm expects a consistent result. Randomizing the return value will result in unexpected behavior.

---

## Operator Descriptions

bool operator !=(right: Array) 

Returns true if the array's size or its elements are different than right's.

---

Array operator +(right: Array) 

Appends the right array to the left operand, creating a new Array. This is also known as an array concatenation.

```
var array1 = ["One", 2]
var array2 = [3, "Four"]
print(array1 + array2) # Prints ["One", 2, 3, "Four"]
```

```
// Note that concatenation is not possible with C#'s native Array type.
Godot.Collections.Array array1 = ["One", 2];
Godot.Collections.Array array2 = [3, "Four"];
GD.Print(array1 + array2); // Prints ["One", 2, 3, "Four"]
```

Note: For existing arrays, append_array() is much more efficient than concatenation and assignment with the += operator.

---

bool operator <(right: Array) 

Compares the elements of both arrays in order, starting from index 0 and ending on the last index in common between both arrays. For each pair of elements, returns true if this array's element is less than right's, false if this element is greater. Otherwise, continues to the next pair.

If all searched elements are equal, returns true if this array's size is less than right's, otherwise returns false.

---

bool operator <=(right: Array) 

Compares the elements of both arrays in order, starting from index 0 and ending on the last index in common between both arrays. For each pair of elements, returns true if this array's element is less than right's, false if this element is greater. Otherwise, continues to the next pair.

If all searched elements are equal, returns true if this array's size is less or equal to right's, otherwise returns false.

---

bool operator ==(right: Array) 

Compares the left operand Array against the right Array. Returns true if the sizes and contents of the arrays are equal, false otherwise.

---

bool operator >(right: Array) 

Compares the elements of both arrays in order, starting from index 0 and ending on the last index in common between both arrays. For each pair of elements, returns true if this array's element is greater than right's, false if this element is less. Otherwise, continues to the next pair.

If all searched elements are equal, returns true if this array's size is greater than right's, otherwise returns false.

---

bool operator >=(right: Array) 

Compares the elements of both arrays in order, starting from index 0 and ending on the last index in common between both arrays. For each pair of elements, returns true if this array's element is greater than right's, false if this element is less. Otherwise, continues to the next pair.

If all searched elements are equal, returns true if this array's size is greater or equal to right's, otherwise returns false.

---

Variant operator [](index: int) 

Returns the Variant element at the specified index. Arrays start at index 0. If index is greater or equal to 0, the element is fetched starting from the beginning of the array. If index is a negative value, the element is fetched starting from the end. Accessing an array out-of-bounds will cause a run-time error, pausing the project execution if run from the editor.
# Basis

A 3×3 matrix for representing 3D rotation and scale.

## Description

The Basis built-in Variant type is a 3×3 matrix [https://en.wikipedia.org/wiki/Matrix_(mathematics)] used to represent 3D rotation, scale, and shear. It is frequently used within a Transform3D.

A Basis is composed by 3 axis vectors, each representing a column of the matrix: x, y, and z. The length of each axis (Vector3.length()) influences the basis's scale, while the direction of all axes influence the rotation. Usually, these axes are perpendicular to one another. However, when you rotate any axis individually, the basis becomes sheared. Applying a sheared basis to a 3D model will make the model appear distorted.

A Basis is:

- Orthogonal if its axes are perpendicular to each other.
- Normalized if the length of every axis is 1.0.
- Uniform if all axes share the same length (see get_scale()).
- Orthonormal if it is both orthogonal and normalized, which allows it to only represent rotations (see orthonormalized()).
- Conformal if it is both orthogonal and uniform, which ensures it is not distorted.

For a general introduction, see the Matrices and transforms tutorial.

Note: Godot uses a right-handed coordinate system [https://en.wikipedia.org/wiki/Right-hand_rule], which is a common standard. For directions, the convention for built-in types like Camera3D is for -Z to point forward (+X is right, +Y is up, and +Z is back). Other objects may use different direction conventions. For more information, see the 3D asset direction conventions tutorial.

Note: The basis matrices are exposed as column-major [https://www.mindcontrol.org/~hplus/graphics/matrix-layout.html] order, which is the same as OpenGL. However, they are stored internally in row-major order, which is the same as DirectX.

Note: In a boolean context, a basis will evaluate to false if it's equal to IDENTITY. Otherwise, a basis will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Math documentation index
- Matrices and transforms
- Using 3D transforms
- Matrix Transform Demo [https://godotengine.org/asset-library/asset/2787]
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]
- 2.5D Game Demo [https://godotengine.org/asset-library/asset/2783]

## Properties

Vector3 | x | Vector3(1, 0, 0)
Vector3 | y | Vector3(0, 1, 0)
Vector3 | z | Vector3(0, 0, 1)

## Constructors

Basis | Basis()
Basis | Basis(from: Basis)
Basis | Basis(axis: Vector3, angle: float)
Basis | Basis(from: Quaternion)
Basis | Basis(x_axis: Vector3, y_axis: Vector3, z_axis: Vector3)

## Methods

float | determinant() const
Basis | from_euler(euler: Vector3, order: int = 2) static
Basis | from_scale(scale: Vector3) static
Vector3 | get_euler(order: int = 2) const
Quaternion | get_rotation_quaternion() const
Vector3 | get_scale() const
Basis | inverse() const
bool | is_conformal() const
bool | is_equal_approx(b: Basis) const
bool | is_finite() const
bool | is_orthonormal() const
Basis | looking_at(target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false) static
Basis | orthonormalized() const
Basis | rotated(axis: Vector3, angle: float) const
Basis | scaled(scale: Vector3) const
Basis | scaled_local(scale: Vector3) const
Basis | slerp(to: Basis, weight: float) const
float | tdotx(with: Vector3) const
float | tdoty(with: Vector3) const
float | tdotz(with: Vector3) const
Basis | transposed() const

## Operators

bool | operator !=(right: Basis)
Basis | operator *(right: Basis)
Vector3 | operator *(right: Vector3)
Basis | operator *(right: float)
Basis | operator *(right: int)
Basis | operator /(right: float)
Basis | operator /(right: int)
bool | operator ==(right: Basis)
Vector3 | operator [](index: int)

---

## Constants

IDENTITY = Basis(1, 0, 0, 0, 1, 0, 0, 0, 1) 

The identity Basis. This is an orthonormal basis with no rotation, no shear, and a scale of Vector3.ONE. This also means that:

- The x points right (Vector3.RIGHT);
- The y points up (Vector3.UP);
- The z points back (Vector3.BACK).

```gdscript
var basis = Basis.IDENTITY
print("| X | Y | Z")
print("| %.f | %.f | %.f" % [basis.x.x, basis.y.x, basis.z.x])
print("| %.f | %.f | %.f" % [basis.x.y, basis.y.y, basis.z.y])
print("| %.f | %.f | %.f" % [basis.x.z, basis.y.z, basis.z.z])
# Prints:
# | X | Y | Z
# | 1 | 0 | 0
# | 0 | 1 | 0
# | 0 | 0 | 1
```

If a Vector3 or another Basis is transformed (multiplied) by this constant, no transformation occurs.

Note: In GDScript, this constant is equivalent to creating a Basis without any arguments. It can be used to make your code clearer, and for consistency with C#.

FLIP_X = Basis(-1, 0, 0, 0, 1, 0, 0, 0, 1) 

When any basis is multiplied by FLIP_X, it negates all components of the x axis (the X column).

When FLIP_X is multiplied by any basis, it negates the Vector3.x component of all axes (the X row).

FLIP_Y = Basis(1, 0, 0, 0, -1, 0, 0, 0, 1) 

When any basis is multiplied by FLIP_Y, it negates all components of the y axis (the Y column).

When FLIP_Y is multiplied by any basis, it negates the Vector3.y component of all axes (the Y row).

FLIP_Z = Basis(1, 0, 0, 0, 1, 0, 0, 0, -1) 

When any basis is multiplied by FLIP_Z, it negates all components of the z axis (the Z column).

When FLIP_Z is multiplied by any basis, it negates the Vector3.z component of all axes (the Z row).

---

## Property Descriptions

Vector3 x = Vector3(1, 0, 0) 

The basis's X axis, and the column 0 of the matrix.

On the identity basis, this vector points right (Vector3.RIGHT).

---

Vector3 y = Vector3(0, 1, 0) 

The basis's Y axis, and the column 1 of the matrix.

On the identity basis, this vector points up (Vector3.UP).

---

Vector3 z = Vector3(0, 0, 1) 

The basis's Z axis, and the column 2 of the matrix.

On the identity basis, this vector points back (Vector3.BACK).

---

## Constructor Descriptions

Basis Basis() 

Constructs a Basis identical to IDENTITY.

Note: In C#, this constructs a Basis with all of its components set to Vector3.ZERO.

---

Basis Basis(from: Basis)

Constructs a Basis as a copy of the given Basis.

---

Basis Basis(axis: Vector3, angle: float)

Constructs a Basis that only represents rotation, rotated around the axis by the given angle, in radians. The axis must be a normalized vector.

Note: This is the same as using rotated() on the IDENTITY basis. With more than one angle consider using from_euler(), instead.

---

Basis Basis(from: Quaternion)

Constructs a Basis that only represents rotation from the given Quaternion.

Note: Quaternions only store rotation, not scale. Because of this, conversions from Basis to Quaternion cannot always be reversed.

---

Basis Basis(x_axis: Vector3, y_axis: Vector3, z_axis: Vector3)

Constructs a Basis from 3 axis vectors. These are the columns of the basis matrix.

---

## Method Descriptions

float determinant() const 

Returns the determinant [https://en.wikipedia.org/wiki/Determinant] of this basis's matrix. For advanced math, this number can be used to determine a few attributes:

- If the determinant is exactly 0.0, the basis is not invertible (see inverse()).
- If the determinant is a negative number, the basis represents a negative scale.

Note: If the basis's scale is the same for every axis, its determinant is always that scale by the power of 3.

---

Basis from_euler(euler: Vector3, order: int = 2) static 

Constructs a new Basis that only represents rotation from the given Vector3 of Euler angles [https://en.wikipedia.org/wiki/Euler_angles], in radians.

- The Vector3.x should contain the angle around the x axis (pitch);
- The Vector3.y should contain the angle around the y axis (yaw);
- The Vector3.z should contain the angle around the z axis (roll).

```
# Creates a Basis whose z axis points down.
var my_basis = Basis.from_euler(Vector3(TAU / 4, 0, 0))
print(my_basis.z) # Prints (0.0, -1.0, 0.0)
```

```
// Creates a Basis whose z axis points down.
var myBasis = Basis.FromEuler(new Vector3(Mathf.Tau / 4.0f, 0.0f, 0.0f));
GD.Print(myBasis.Z); // Prints (0, -1, 0)
```

The order of each consecutive rotation can be changed with order (see EulerOrder constants). In Godot, Euler angles always use intrinsic order. By default, the intrinsic YXZ convention is used (@GlobalScope.EULER_ORDER_YXZ): the basis rotates first around the local Y axis (yaw), then local X (pitch), and lastly local Z (roll). When using the opposite method get_euler() to decompose a rotation, this order is reversed.

---

Basis from_scale(scale: Vector3) static 

Constructs a new Basis that only represents scale, with no rotation or shear, from the given scale vector.

```
var my_basis = Basis.from_scale(Vector3(2, 4, 8))
print(my_basis.x) # Prints (2.0, 0.0, 0.0)
print(my_basis.y) # Prints (0.0, 4.0, 0.0)
print(my_basis.z) # Prints (0.0, 0.0, 8.0)
```

```
var myBasis = Basis.FromScale(new Vector3(2.0f, 4.0f, 8.0f));
GD.Print(myBasis.X); // Prints (2, 0, 0)
GD.Print(myBasis.Y); // Prints (0, 4, 0)
GD.Print(myBasis.Z); // Prints (0, 0, 8)
```

Note: In linear algebra, the matrix of this basis is also known as a diagonal matrix [https://en.wikipedia.org/wiki/Diagonal_matrix].

---

Vector3 get_euler(order: int = 2) const 

Returns this basis's rotation as a Vector3 of Euler angles [https://en.wikipedia.org/wiki/Euler_angles], in radians. For the returned value:

- The Vector3.x contains the angle around the x axis (pitch);
- The Vector3.y contains the angle around the y axis (yaw);
- The Vector3.z contains the angle around the z axis (roll).

The order of each consecutive rotation can be changed with order (see EulerOrder constants). In Godot, Euler angles always use intrinsic order. By default, the intrinsic YXZ convention is used (@GlobalScope.EULER_ORDER_YXZ): since we are decomposing, local Z (roll) is calculated first, then local X (pitch), and lastly local Y (yaw). When using the opposite method from_euler() to compose a rotation, this order is reversed.

Note: For this method to return correctly, the basis needs to be orthonormal (see orthonormalized()).

Note: Euler angles are much more intuitive but are not suitable for 3D math. Because of this, consider using the get_rotation_quaternion() method instead, which returns a Quaternion.

Note: In the Inspector dock, a basis's rotation is often displayed in Euler angles (in degrees), as is the case with the Node3D.rotation property.

---

Quaternion get_rotation_quaternion() const 

Returns this basis's rotation as a Quaternion.

Note: Quaternions are much more suitable for 3D math but are less intuitive. For user interfaces, consider using the get_euler() method, which returns Euler angles.

---

Vector3 get_scale() const 

Returns the length of each axis of this basis, as a Vector3. If the basis is not sheared, this value is the scaling factor. It is not affected by rotation.

```
var my_basis = Basis(
    Vector3(2, 0, 0),
    Vector3(0, 4, 0),
    Vector3(0, 0, 8)
)
# Rotating the Basis in any way preserves its scale.
my_basis = my_basis.rotated(Vector3.UP, TAU / 2)
my_basis = my_basis.rotated(Vector3.RIGHT, TAU / 4)
print(my_basis.get_scale()) # Prints (2.0, 4.0, 8.0)
```

```
var myBasis = new Basis(
    Vector3(2.0f, 0.0f, 0.0f),
    Vector3(0.0f, 4.0f, 0.0f),
    Vector3(0.0f, 0.0f, 8.0f)
);
// Rotating the Basis in any way preserves its scale.
myBasis = myBasis.Rotated(Vector3.Up, Mathf.Tau / 2.0f);
myBasis = myBasis.Rotated(Vector3.Right, Mathf.Tau / 4.0f);
GD.Print(myBasis.Scale); // Prints (2, 4, 8)
```

Note: If the value returned by determinant() is negative, the scale is also negative.

---

Basis inverse() const 

Returns the inverse of this basis's matrix [https://en.wikipedia.org/wiki/Invertible_matrix].

---

bool is_conformal() const 

Returns true if this basis is conformal. A conformal basis is both orthogonal (the axes are perpendicular to each other) and uniform (the axes share the same length). This method can be especially useful during physics calculations.

---

bool is_equal_approx(b: Basis) const 

Returns true if this basis and b are approximately equal, by calling @GlobalScope.is_equal_approx() on all vector components.

---

bool is_finite() const 

Returns true if this basis is finite, by calling @GlobalScope.is_finite() on all vector components.

---

bool is_orthonormal() const 

Returns true if this basis is orthonormal. An orthonormal basis is both orthogonal (the axes are perpendicular to each other) and normalized (the length of every axis is 1.0). This method can be especially useful during physics calculations.

---

Basis looking_at(target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false) static 

Creates a new Basis with a rotation such that the forward axis (-Z) points towards the target position.

By default, the -Z axis (camera forward) is treated as forward (implies +X is right). If use_model_front is true, the +Z axis (asset front) is treated as forward (implies +X is left) and points toward the target position.

The up axis (+Y) points as close to the up vector as possible while staying perpendicular to the forward axis. The returned basis is orthonormalized (see orthonormalized()).

The target and the up cannot be Vector3.ZERO, and shouldn't be colinear to avoid unintended rotation around local Z axis.

---

Basis orthonormalized() const 

Returns the orthonormalized version of this basis. An orthonormal basis is both orthogonal (the axes are perpendicular to each other) and normalized (the axes have a length of 1.0), which also means it can only represent a rotation.

It is often useful to call this method to avoid rounding errors on a rotating basis:

```
# Rotate this Node3D every frame.
func _process(delta):
    basis = basis.rotated(Vector3.UP, TAU * delta)
    basis = basis.rotated(Vector3.RIGHT, TAU * delta)
    basis = basis.orthonormalized()
```

```
// Rotate this Node3D every frame.
public override void _Process(double delta)
{
    Basis = Basis.Rotated(Vector3.Up, Mathf.Tau * (float)delta)
            .Rotated(Vector3.Right, Mathf.Tau * (float)delta)
            .Orthonormalized();
}
```

---

Basis rotated(axis: Vector3, angle: float) const 

Returns a copy of this basis rotated around the given axis by the given angle (in radians).

The axis must be a normalized vector (see Vector3.normalized()). If angle is positive, the basis is rotated counter-clockwise around the axis.

```
var my_basis = Basis.IDENTITY
var angle = TAU / 2
my_basis = my_basis.rotated(Vector3.UP, angle)    # Rotate around the up axis (yaw).
my_basis = my_basis.rotated(Vector3.RIGHT, angle) # Rotate around the right axis (pitch).
my_basis = my_basis.rotated(Vector3.BACK, angle)  # Rotate around the back axis (roll).
```

```
var myBasis = Basis.Identity;
var angle = Mathf.Tau / 2.0f;
myBasis = myBasis.Rotated(Vector3.Up, angle);    // Rotate around the up axis (yaw).
myBasis = myBasis.Rotated(Vector3.Right, angle); // Rotate around the right axis (pitch).
myBasis = myBasis.Rotated(Vector3.Back, angle);  // Rotate around the back axis (roll).
```

---

Basis scaled(scale: Vector3) const 

Returns this basis with each axis's components scaled by the given scale's components.

The basis matrix's rows are multiplied by scale's components. This operation is a global scale (relative to the parent).

```
var my_basis = Basis(
    Vector3(1, 1, 1),
    Vector3(2, 2, 2),
    Vector3(3, 3, 3)
)
my_basis = my_basis.scaled(Vector3(0, 2, -2))
print(my_basis.x) # Prints (0.0, 2.0, -2.0)
print(my_basis.y) # Prints (0.0, 4.0, -4.0)
print(my_basis.z) # Prints (0.0, 6.0, -6.0)
```

```
var myBasis = new Basis(
    new Vector3(1.0f, 1.0f, 1.0f),
    new Vector3(2.0f, 2.0f, 2.0f),
    new Vector3(3.0f, 3.0f, 3.0f)
);
myBasis = myBasis.Scaled(new Vector3(0.0f, 2.0f, -2.0f));
GD.Print(myBasis.X); // Prints (0, 2, -2)
GD.Print(myBasis.Y); // Prints (0, 4, -4)
GD.Print(myBasis.Z); // Prints (0, 6, -6)
```

---

Basis scaled_local(scale: Vector3) const 

Returns this basis with each axis scaled by the corresponding component in the given scale.

The basis matrix's columns are multiplied by scale's components. This operation is a local scale (relative to self).

```
var my_basis = Basis(
    Vector3(1, 1, 1),
    Vector3(2, 2, 2),
    Vector3(3, 3, 3)
)
my_basis = my_basis.scaled_local(Vector3(0, 2, -2))
print(my_basis.x) # Prints (0.0, 0.0, 0.0)
print(my_basis.y) # Prints (4.0, 4.0, 4.0)
print(my_basis.z) # Prints (-6.0, -6.0, -6.0)
```

```
var myBasis = new Basis(
    new Vector3(1.0f, 1.0f, 1.0f),
    new Vector3(2.0f, 2.0f, 2.0f),
    new Vector3(3.0f, 3.0f, 3.0f)
);
myBasis = myBasis.ScaledLocal(new Vector3(0.0f, 2.0f, -2.0f));
GD.Print(myBasis.X); // Prints (0, 0, 0)
GD.Print(myBasis.Y); // Prints (4, 4, 4)
GD.Print(myBasis.Z); // Prints (-6, -6, -6)
```

---

Basis slerp(to: Basis, weight: float) const 

Performs a spherical-linear interpolation with the to basis, given a weight. Both this basis and to should represent a rotation.

Example: Smoothly rotate a Node3D to the target basis over time, with a Tween:

```gdscript
var start_basis = Basis.IDENTITY
var target_basis = Basis.IDENTITY.rotated(Vector3.UP, TAU / 2)
func _ready():
    create_tween().tween_method(interpolate, 0.0, 1.0, 5.0).set_trans(Tween.TRANS_EXPO)
func interpolate(weight):
    basis = start_basis.slerp(target_basis, weight)
```

---

float tdotx(with: Vector3) const 

Returns the transposed dot product between with and the x axis (see transposed()).

This is equivalent to basis.x.dot(vector).

---

float tdoty(with: Vector3) const 

Returns the transposed dot product between with and the y axis (see transposed()).

This is equivalent to basis.y.dot(vector).

---

float tdotz(with: Vector3) const 

Returns the transposed dot product between with and the z axis (see transposed()).

This is equivalent to basis.z.dot(vector).

---

Basis transposed() const 

Returns the transposed version of this basis. This turns the basis matrix's columns into rows, and its rows into columns.

```
var my_basis = Basis(
    Vector3(1, 2, 3),
    Vector3(4, 5, 6),
    Vector3(7, 8, 9)
)
my_basis = my_basis.transposed()
print(my_basis.x) # Prints (1.0, 4.0, 7.0)
print(my_basis.y) # Prints (2.0, 5.0, 8.0)
print(my_basis.z) # Prints (3.0, 6.0, 9.0)
```

```
var myBasis = new Basis(
    new Vector3(1.0f, 2.0f, 3.0f),
    new Vector3(4.0f, 5.0f, 6.0f),
    new Vector3(7.0f, 8.0f, 9.0f)
);
myBasis = myBasis.Transposed();
GD.Print(myBasis.X); // Prints (1, 4, 7)
GD.Print(myBasis.Y); // Prints (2, 5, 8)
GD.Print(myBasis.Z); // Prints (3, 6, 9)
```

---

## Operator Descriptions

bool operator !=(right: Basis) 

Returns true if the components of both Basis matrices are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Basis operator *(right: Basis) 

Transforms (multiplies) the right basis by this basis.

This is the operation performed between parent and child Node3Ds.

---

Vector3 operator *(right: Vector3) 

Transforms (multiplies) the right vector by this basis, returning a Vector3.

```
# Basis that swaps the X/Z axes and doubles the scale.
var my_basis = Basis(Vector3(0, 2, 0), Vector3(2, 0, 0), Vector3(0, 0, 2))
print(my_basis * Vector3(1, 2, 3)) # Prints (4.0, 2.0, 6.0)
```

```
// Basis that swaps the X/Z axes and doubles the scale.
var myBasis = new Basis(new Vector3(0, 2, 0), new Vector3(2, 0, 0), new Vector3(0, 0, 2));
GD.Print(myBasis * new Vector3(1, 2, 3)); // Prints (4, 2, 6)
```

---

Basis operator *(right: float) 

Multiplies all components of the Basis by the given float. This affects the basis's scale uniformly, resizing all 3 axes by the right value.

---

Basis operator *(right: int) 

Multiplies all components of the Basis by the given int. This affects the basis's scale uniformly, resizing all 3 axes by the right value.

---

Basis operator /(right: float) 

Divides all components of the Basis by the given float. This affects the basis's scale uniformly, resizing all 3 axes by the right value.

---

Basis operator /(right: int) 

Divides all components of the Basis by the given int. This affects the basis's scale uniformly, resizing all 3 axes by the right value.

---

bool operator ==(right: Basis) 

Returns true if the components of both Basis matrices are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Vector3 operator [](index: int) 

Accesses each axis (column) of this basis by their index. Index 0 is the same as x, index 1 is the same as y, and index 2 is the same as z.

Note: In C++, this operator accesses the rows of the basis matrix, not the columns. For the same behavior as scripting languages, use the set_column and get_column methods.
# bool

A built-in boolean type.

## Description

The bool is a built-in Variant type that may only store one of two values: true or false. You can imagine it as a switch that can be either turned on or off, or as a binary digit that can either be 1 or 0.

Booleans can be directly used in if, and other conditional statements:

```
var can_shoot = true
if can_shoot:
    launch_bullet()
```

```
bool canShoot = true;
if (canShoot)
{
    LaunchBullet();
}
```

All comparison operators return booleans (==, >, <=, etc.). As such, it is not necessary to compare booleans themselves. You do not need to add == true or == false.

Booleans can be combined with the logical operators and, or, not to create complex conditions:

```
if bullets > 0 and not is_reloading():
    launch_bullet()
if bullets == 0 or is_reloading():
    play_clack_sound()
```

```
if (bullets > 0 && !IsReloading())
{
    LaunchBullet();
}
if (bullets == 0 || IsReloading())
{
    PlayClackSound();
}
```

Note: In modern programming languages, logical operators are evaluated in order. All remaining conditions are skipped if their result would have no effect on the final value. This concept is known as short-circuit evaluation [https://en.wikipedia.org/wiki/Short-circuit_evaluation] and can be useful to avoid evaluating expensive conditions in some performance-critical cases.

Note: By convention, built-in methods and properties that return booleans are usually defined as yes-no questions, single adjectives, or similar (String.is_empty(), Node.can_process(), Camera2D.enabled, etc.).

## Constructors

bool | bool()
bool | bool(from: bool)
bool | bool(from: float)
bool | bool(from: int)

## Operators

bool | operator !=(right: bool)
bool | operator <(right: bool)
bool | operator ==(right: bool)
bool | operator >(right: bool)

---

## Constructor Descriptions

bool bool() 

Constructs a bool set to false.

---

bool bool(from: bool)

Constructs a bool as a copy of the given bool.

---

bool bool(from: float)

Casts a float value to a bool. Returns false if from is equal to 0.0 (including -0.0), and true for all other values (including @GDScript.INF and @GDScript.NAN).

---

bool bool(from: int)

Casts an int value to a bool. Returns false if from is equal to 0, and true for all other values.

---

## Operator Descriptions

bool operator !=(right: bool) 

Returns true if one bool is true and the other bool is false. Equivalent to logical XOR (NEQ).

---

bool operator <(right: bool) 

Returns true if the left bool is false and right is true.

---

bool operator ==(right: bool) 

Returns true if both bools are true, or if both bools are false. Equivalent to logical XNOR (EQ).

---

bool operator >(right: bool) 

Returns true if the left bool is true and right is false.
# Callable

A built-in type representing a method or a standalone function.

## Description

Callable is a built-in Variant type that represents a function. It can either be a method within an Object instance, or a custom callable used for different purposes (see is_custom()). Like all Variant types, it can be stored in variables and passed to other functions. It is most commonly used for signal callbacks.

```
func print_args(arg1, arg2, arg3 = ""):
    prints(arg1, arg2, arg3)
func test():
    var callable = Callable(self, "print_args")
    callable.call("hello", "world")  # Prints "hello world ".
    callable.call(Vector2.UP, 42, callable)  # Prints "(0.0, -1.0) 42 Node(node.gd)::print_args"
    callable.call("invalid")  # Invalid call, should have at least 2 arguments.
```

```
// Default parameter values are not supported.
public void PrintArgs(Variant arg1, Variant arg2, Variant arg3 = default)
{
    GD.PrintS(arg1, arg2, arg3);
}
public void Test()
{
    // Invalid calls fail silently.
    Callable callable = new Callable(this, MethodName.PrintArgs);
    callable.Call("hello", "world"); // Default parameter values are not supported, should have 3 arguments.
    callable.Call(Vector2.Up, 42, callable); // Prints "(0, -1) 42 Node(Node.cs)::PrintArgs"
    callable.Call("invalid"); // Invalid call, should have 3 arguments.
}
```

In GDScript, it's possible to create lambda functions within a method. Lambda functions are custom callables that are not associated with an Object instance. Optionally, lambda functions can also be named. The name will be displayed in the debugger, or when calling get_method().

```gdscript
func _init():
    var my_lambda = func (message):
        print(message)
    # Prints "Hello everyone!"
    my_lambda.call("Hello everyone!")
    # Prints "Attack!", when the button_pressed signal is emitted.
    button_pressed.connect(func(): print("Attack!"))
```

In GDScript, you can access methods and global functions as Callables:

```gdscript
tween.tween_callback(node.queue_free)  # Object methods.
tween.tween_callback(array.clear)  # Methods of built-in types.
tween.tween_callback(print.bind("Test"))  # Global functions.
```

Note: Dictionary does not support the above due to ambiguity with keys.

```gdscript
var dictionary = { "hello": "world" }
# This will not work, `clear` is treated as a key.
tween.tween_callback(dictionary.clear)
# This will work.
tween.tween_callback(Callable.create(dictionary, "clear"))
```

Note: In a boolean context, a callable will evaluate to false if it's null (see is_null()). Otherwise, a callable will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

Callable | Callable()
Callable | Callable(from: Callable)
Callable | Callable(object: Object, method: StringName)

## Methods

Callable | bind(...) vararg const
Callable | bindv(arguments: Array)
Variant | call(...) vararg const
void | call_deferred(...) vararg const
Variant | callv(arguments: Array) const
Callable | create(variant: Variant, method: StringName) static
int | get_argument_count() const
Array | get_bound_arguments() const
int | get_bound_arguments_count() const
StringName | get_method() const
Object | get_object() const
int | get_object_id() const
int | get_unbound_arguments_count() const
int | hash() const
bool | is_custom() const
bool | is_null() const
bool | is_standard() const
bool | is_valid() const
void | rpc(...) vararg const
void | rpc_id(peer_id: int, ...) vararg const
Callable | unbind(argcount: int) const

## Operators

bool | operator !=(right: Callable)
bool | operator ==(right: Callable)

---

## Constructor Descriptions

Callable Callable() 

Constructs an empty Callable, with no object nor method bound.

---

Callable Callable(from: Callable)

Constructs a Callable as a copy of the given Callable.

---

Callable Callable(object: Object, method: StringName)

Creates a new Callable for the method named method in the specified object.

Note: For methods of built-in Variant types, use create() instead.

---

## Method Descriptions

Callable bind(...) vararg const 

Returns a copy of this Callable with one or more arguments bound. When called, the bound arguments are passed after the arguments supplied by call(). See also unbind().

Note: When this method is chained with other similar methods, the order in which the argument list is modified is read from right to left.

---

Callable bindv(arguments: Array) 

Returns a copy of this Callable with one or more arguments bound, reading them from an array. When called, the bound arguments are passed after the arguments supplied by call(). See also unbind().

Note: When this method is chained with other similar methods, the order in which the argument list is modified is read from right to left.

---

Variant call(...) vararg const 

Calls the method represented by this Callable. Arguments can be passed and should match the method's signature.

---

void call_deferred(...) vararg const 

Calls the method represented by this Callable in deferred mode, i.e. at the end of the current frame. Arguments can be passed and should match the method's signature.

```
func _ready():
    grab_focus.call_deferred()
```

```
public override void _Ready()
{
    Callable.From(GrabFocus).CallDeferred();
}
```

Note: Deferred calls are processed at idle time. Idle time happens mainly at the end of process and physics frames. In it, deferred calls will be run until there are none left, which means you can defer calls from other deferred calls and they'll still be run in the current idle time cycle. This means you should not call a method deferred from itself (or from a method called by it), as this causes infinite recursion the same way as if you had called the method directly.

See also Object.call_deferred().

---

Variant callv(arguments: Array) const 

Calls the method represented by this Callable. Unlike call(), this method expects all arguments to be contained inside the arguments Array.

---

Callable create(variant: Variant, method: StringName) static 

Creates a new Callable for the method named method in the specified variant. To represent a method of a built-in Variant type, a custom callable is used (see is_custom()). If variant is Object, then a standard callable will be created instead.

Note: This method is always necessary for the Dictionary type, as property syntax is used to access its entries. You may also use this method when variant's type is not known in advance (for polymorphism).

---

int get_argument_count() const 

Returns the total number of arguments this Callable should take, including optional arguments. This means that any arguments bound with bind() are subtracted from the result, and any arguments unbound with unbind() are added to the result.

---

Array get_bound_arguments() const 

Returns the array of arguments bound via successive bind() or unbind() calls. These arguments will be added after the arguments passed to the call, from which get_unbound_arguments_count() arguments on the right have been previously excluded.

```gdscript
func get_effective_arguments(callable, call_args):
    assert(call_args.size() - callable.get_unbound_arguments_count() >= 0)
    var result = call_args.slice(0, call_args.size() - callable.get_unbound_arguments_count())
    result.append_array(callable.get_bound_arguments())
    return result
```

---

int get_bound_arguments_count() const 

Returns the total amount of arguments bound via successive bind() or unbind() calls. This is the same as the size of the array returned by get_bound_arguments(). See get_bound_arguments() for details.

Note: The get_bound_arguments_count() and get_unbound_arguments_count() methods can both return positive values.

---

StringName get_method() const 

Returns the name of the method represented by this Callable. If the callable is a GDScript lambda function, returns the function's name or "".

---

Object get_object() const 

Returns the object on which this Callable is called.

---

int get_object_id() const 

Returns the ID of this Callable's object (see Object.get_instance_id()).

---

int get_unbound_arguments_count() const 

Returns the total amount of arguments unbound via successive bind() or unbind() calls. See get_bound_arguments() for details.

Note: The get_bound_arguments_count() and get_unbound_arguments_count() methods can both return positive values.

---

int hash() const 

Returns the 32-bit hash value of this Callable's object.

Note: Callables with equal content will always produce identical hash values. However, the reverse is not true. Returning identical hash values does not imply the callables are equal, because different callables can have identical hash values due to hash collisions. The engine uses a 32-bit hash algorithm for hash().

---

bool is_custom() const 

Returns true if this Callable is a custom callable. Custom callables are used:

- for binding/unbinding arguments (see bind() and unbind());
- for representing methods of built-in Variant types (see create());
- for representing global, lambda, and RPC functions in GDScript;
- for other purposes in the core, GDExtension, and C#.

---

bool is_null() const 

Returns true if this Callable has no target to call the method on. Equivalent to callable == Callable().

Note: This is not the same as not is_valid() and using not is_null() will not guarantee that this callable can be called. Use is_valid() instead.

---

bool is_standard() const 

Returns true if this Callable is a standard callable. This method is the opposite of is_custom(). Returns false if this callable is a lambda function.

---

bool is_valid() const 

Returns true if the callable's object exists and has a valid method name assigned, or is a custom callable.

---

void rpc(...) vararg const 

Perform an RPC (Remote Procedure Call) on all connected peers. This is used for multiplayer and is normally not available, unless the function being called has been marked as RPC (using @GDScript.@rpc or Node.rpc_config()). Calling this method on unsupported functions will result in an error. See Node.rpc().

---

void rpc_id(peer_id: int, ...) vararg const 

Perform an RPC (Remote Procedure Call) on a specific peer ID (see multiplayer documentation for reference). This is used for multiplayer and is normally not available unless the function being called has been marked as RPC (using @GDScript.@rpc or Node.rpc_config()). Calling this method on unsupported functions will result in an error. See Node.rpc_id().

---

Callable unbind(argcount: int) const 

Returns a copy of this Callable with a number of arguments unbound. In other words, when the new callable is called the last few arguments supplied by the user are ignored, according to argcount. The remaining arguments are passed to the callable. This allows to use the original callable in a context that attempts to pass more arguments than this callable can handle, e.g. a signal with a fixed number of arguments. See also bind().

Note: When this method is chained with other similar methods, the order in which the argument list is modified is read from right to left.

```gdscript
func _ready():
    foo.unbind(1).call(1, 2) # Calls foo(1).
    foo.bind(3, 4).unbind(1).call(1, 2) # Calls foo(1, 3, 4), note that it does not change the arguments from bind.
```

---

## Operator Descriptions

bool operator !=(right: Callable) 

Returns true if both Callables invoke different targets.

---

bool operator ==(right: Callable) 

Returns true if both Callables invoke the same custom target.
# Color

A color represented in RGBA format.

## Description

A color represented in RGBA format by a red (r), green (g), blue (b), and alpha (a) component. Each component is a 32-bit floating-point value, usually ranging from 0.0 to 1.0. Some properties (such as CanvasItem.modulate) may support values greater than 1.0, for overbright or HDR (High Dynamic Range) colors.

Colors can be created in a number of ways: By the various Color constructors, by static methods such as from_hsv(), and by using a name from the set of standardized colors based on X11 color names [https://en.wikipedia.org/wiki/X11_color_names] with the addition of TRANSPARENT.

Color constants cheatsheet [https://raw.githubusercontent.com/godotengine/godot-docs/master/img/color_constants.png]

Although Color may be used to store values of any encoding, the red (r), green (g), and blue (b) properties of Color are expected by Godot to be encoded using the nonlinear sRGB transfer function [https://en.wikipedia.org/wiki/SRGB#Transfer_function_(%22gamma%22)] unless otherwise stated. This color encoding is used by many traditional art and web tools, making it easy to match colors between Godot and these tools. Godot uses Rec. ITU-R BT.709 [https://en.wikipedia.org/wiki/Rec._709] color primaries, which are used by the sRGB standard.

All physical simulation, such as lighting calculations, and colorimetry transformations, such as get_luminance(), must be performed on linearly encoded values to produce correct results. When performing these calculations, convert Color to and from linear encoding using srgb_to_linear() and linear_to_srgb().

Note: In a boolean context, a Color will evaluate to false if it is equal to Color(0, 0, 0, 1) (opaque black). Otherwise, a Color will always evaluate to true.

Note: In C#, color constants are defined in the Colors static class instead of Color. Additionally, named colors use PascalCase syntax instead of UPPER_SNAKE_CASE. For example, Color.ALICE_BLUE in GDScript is Colors.AliceBlue in C#.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- 2D GD Paint Demo [https://godotengine.org/asset-library/asset/2768]
- Tween Interpolation Demo [https://godotengine.org/asset-library/asset/2733]
- GUI Drag And Drop Demo [https://godotengine.org/asset-library/asset/2767]

## Properties

float | a | 1.0
int | a8 | 255
float | b | 0.0
int | b8 | 0
float | g | 0.0
int | g8 | 0
float | h | 0.0
float | ok_hsl_h | 0.0
float | ok_hsl_l | 0.0
float | ok_hsl_s | 0.0
float | r | 0.0
int | r8 | 0
float | s | 0.0
float | v | 0.0

## Constructors

Color | Color()
Color | Color(from: Color, alpha: float)
Color | Color(from: Color)
Color | Color(code: String)
Color | Color(code: String, alpha: float)
Color | Color(r: float, g: float, b: float)
Color | Color(r: float, g: float, b: float, a: float)

## Methods

Color | blend(over: Color) const
Color | clamp(min: Color = Color(0, 0, 0, 0), max: Color = Color(1, 1, 1, 1)) const
Color | darkened(amount: float) const
Color | from_hsv(h: float, s: float, v: float, alpha: float = 1.0) static
Color | from_ok_hsl(h: float, s: float, l: float, alpha: float = 1.0) static
Color | from_rgba8(r8: int, g8: int, b8: int, a8: int = 255) static
Color | from_rgbe9995(rgbe: int) static
Color | from_string(str: String, default: Color) static
float | get_luminance() const
Color | hex(hex: int) static
Color | hex64(hex: int) static
Color | html(rgba: String) static
bool | html_is_valid(color: String) static
Color | inverted() const
bool | is_equal_approx(to: Color) const
Color | lerp(to: Color, weight: float) const
Color | lightened(amount: float) const
Color | linear_to_srgb() const
Color | srgb_to_linear() const
int | to_abgr32() const
int | to_abgr64() const
int | to_argb32() const
int | to_argb64() const
String | to_html(with_alpha: bool = true) const
int | to_rgba32() const
int | to_rgba64() const

## Operators

bool | operator !=(right: Color)
Color | operator *(right: Color)
Color | operator *(right: float)
Color | operator *(right: int)
Color | operator +(right: Color)
Color | operator -(right: Color)
Color | operator /(right: Color)
Color | operator /(right: float)
Color | operator /(right: int)
bool | operator ==(right: Color)
float | operator [](index: int)
Color | operator unary+()
Color | operator unary-()

---

## Constants

ALICE_BLUE = Color(0.9411765, 0.972549, 1, 1) 

Alice blue color.

ANTIQUE_WHITE = Color(0.98039216, 0.92156863, 0.84313726, 1) 

Antique white color.

AQUA = Color(0, 1, 1, 1) 

Aqua color.

AQUAMARINE = Color(0.49803922, 1, 0.83137256, 1) 

Aquamarine color.

AZURE = Color(0.9411765, 1, 1, 1) 

Azure color.

BEIGE = Color(0.9607843, 0.9607843, 0.8627451, 1) 

Beige color.

BISQUE = Color(1, 0.89411765, 0.76862746, 1) 

Bisque color.

BLACK = Color(0, 0, 0, 1) 

Black color. In GDScript, this is the default value of any color.

BLANCHED_ALMOND = Color(1, 0.92156863, 0.8039216, 1) 

Blanched almond color.

BLUE = Color(0, 0, 1, 1) 

Blue color.

BLUE_VIOLET = Color(0.5411765, 0.16862746, 0.8862745, 1) 

Blue violet color.

BROWN = Color(0.64705884, 0.16470589, 0.16470589, 1) 

Brown color.

BURLYWOOD = Color(0.87058824, 0.72156864, 0.5294118, 1) 

Burlywood color.

CADET_BLUE = Color(0.37254903, 0.61960787, 0.627451, 1) 

Cadet blue color.

CHARTREUSE = Color(0.49803922, 1, 0, 1) 

Chartreuse color.

CHOCOLATE = Color(0.8235294, 0.4117647, 0.11764706, 1) 

Chocolate color.

CORAL = Color(1, 0.49803922, 0.3137255, 1) 

Coral color.

CORNFLOWER_BLUE = Color(0.39215687, 0.58431375, 0.92941177, 1) 

Cornflower blue color.

CORNSILK = Color(1, 0.972549, 0.8627451, 1) 

Cornsilk color.

CRIMSON = Color(0.8627451, 0.078431375, 0.23529412, 1) 

Crimson color.

CYAN = Color(0, 1, 1, 1) 

Cyan color.

DARK_BLUE = Color(0, 0, 0.54509807, 1) 

Dark blue color.

DARK_CYAN = Color(0, 0.54509807, 0.54509807, 1) 

Dark cyan color.

DARK_GOLDENROD = Color(0.72156864, 0.5254902, 0.043137256, 1) 

Dark goldenrod color.

DARK_GRAY = Color(0.6627451, 0.6627451, 0.6627451, 1) 

Dark gray color.

DARK_GREEN = Color(0, 0.39215687, 0, 1) 

Dark green color.

DARK_KHAKI = Color(0.7411765, 0.7176471, 0.41960785, 1) 

Dark khaki color.

DARK_MAGENTA = Color(0.54509807, 0, 0.54509807, 1) 

Dark magenta color.

DARK_OLIVE_GREEN = Color(0.33333334, 0.41960785, 0.18431373, 1) 

Dark olive green color.

DARK_ORANGE = Color(1, 0.54901963, 0, 1) 

Dark orange color.

DARK_ORCHID = Color(0.6, 0.19607843, 0.8, 1) 

Dark orchid color.

DARK_RED = Color(0.54509807, 0, 0, 1) 

Dark red color.

DARK_SALMON = Color(0.9137255, 0.5882353, 0.47843137, 1) 

Dark salmon color.

DARK_SEA_GREEN = Color(0.56078434, 0.7372549, 0.56078434, 1) 

Dark sea green color.

DARK_SLATE_BLUE = Color(0.28235295, 0.23921569, 0.54509807, 1) 

Dark slate blue color.

DARK_SLATE_GRAY = Color(0.18431373, 0.30980393, 0.30980393, 1) 

Dark slate gray color.

DARK_TURQUOISE = Color(0, 0.80784315, 0.81960785, 1) 

Dark turquoise color.

DARK_VIOLET = Color(0.5803922, 0, 0.827451, 1) 

Dark violet color.

DEEP_PINK = Color(1, 0.078431375, 0.5764706, 1) 

Deep pink color.

DEEP_SKY_BLUE = Color(0, 0.7490196, 1, 1) 

Deep sky blue color.

DIM_GRAY = Color(0.4117647, 0.4117647, 0.4117647, 1) 

Dim gray color.

DODGER_BLUE = Color(0.11764706, 0.5647059, 1, 1) 

Dodger blue color.

FIREBRICK = Color(0.69803923, 0.13333334, 0.13333334, 1) 

Firebrick color.

FLORAL_WHITE = Color(1, 0.98039216, 0.9411765, 1) 

Floral white color.

FOREST_GREEN = Color(0.13333334, 0.54509807, 0.13333334, 1) 

Forest green color.

FUCHSIA = Color(1, 0, 1, 1) 

Fuchsia color.

GAINSBORO = Color(0.8627451, 0.8627451, 0.8627451, 1) 

Gainsboro color.

GHOST_WHITE = Color(0.972549, 0.972549, 1, 1) 

Ghost white color.

GOLD = Color(1, 0.84313726, 0, 1) 

Gold color.

GOLDENROD = Color(0.85490197, 0.64705884, 0.1254902, 1) 

Goldenrod color.

GRAY = Color(0.74509805, 0.74509805, 0.74509805, 1) 

Gray color.

GREEN = Color(0, 1, 0, 1) 

Green color.

GREEN_YELLOW = Color(0.6784314, 1, 0.18431373, 1) 

Green yellow color.

HONEYDEW = Color(0.9411765, 1, 0.9411765, 1) 

Honeydew color.

HOT_PINK = Color(1, 0.4117647, 0.7058824, 1) 

Hot pink color.

INDIAN_RED = Color(0.8039216, 0.36078432, 0.36078432, 1) 

Indian red color.

INDIGO = Color(0.29411766, 0, 0.50980395, 1) 

Indigo color.

IVORY = Color(1, 1, 0.9411765, 1) 

Ivory color.

KHAKI = Color(0.9411765, 0.9019608, 0.54901963, 1) 

Khaki color.

LAVENDER = Color(0.9019608, 0.9019608, 0.98039216, 1) 

Lavender color.

LAVENDER_BLUSH = Color(1, 0.9411765, 0.9607843, 1) 

Lavender blush color.

LAWN_GREEN = Color(0.4862745, 0.9882353, 0, 1) 

Lawn green color.

LEMON_CHIFFON = Color(1, 0.98039216, 0.8039216, 1) 

Lemon chiffon color.

LIGHT_BLUE = Color(0.6784314, 0.84705883, 0.9019608, 1) 

Light blue color.

LIGHT_CORAL = Color(0.9411765, 0.5019608, 0.5019608, 1) 

Light coral color.

LIGHT_CYAN = Color(0.8784314, 1, 1, 1) 

Light cyan color.

LIGHT_GOLDENROD = Color(0.98039216, 0.98039216, 0.8235294, 1) 

Light goldenrod color.

LIGHT_GRAY = Color(0.827451, 0.827451, 0.827451, 1) 

Light gray color.

LIGHT_GREEN = Color(0.5647059, 0.93333334, 0.5647059, 1) 

Light green color.

LIGHT_PINK = Color(1, 0.7137255, 0.75686276, 1) 

Light pink color.

LIGHT_SALMON = Color(1, 0.627451, 0.47843137, 1) 

Light salmon color.

LIGHT_SEA_GREEN = Color(0.1254902, 0.69803923, 0.6666667, 1) 

Light sea green color.

LIGHT_SKY_BLUE = Color(0.5294118, 0.80784315, 0.98039216, 1) 

Light sky blue color.

LIGHT_SLATE_GRAY = Color(0.46666667, 0.53333336, 0.6, 1) 

Light slate gray color.

LIGHT_STEEL_BLUE = Color(0.6901961, 0.76862746, 0.87058824, 1) 

Light steel blue color.

LIGHT_YELLOW = Color(1, 1, 0.8784314, 1) 

Light yellow color.

LIME = Color(0, 1, 0, 1) 

Lime color.

LIME_GREEN = Color(0.19607843, 0.8039216, 0.19607843, 1) 

Lime green color.

LINEN = Color(0.98039216, 0.9411765, 0.9019608, 1) 

Linen color.

MAGENTA = Color(1, 0, 1, 1) 

Magenta color.

MAROON = Color(0.6901961, 0.1882353, 0.3764706, 1) 

Maroon color.

MEDIUM_AQUAMARINE = Color(0.4, 0.8039216, 0.6666667, 1) 

Medium aquamarine color.

MEDIUM_BLUE = Color(0, 0, 0.8039216, 1) 

Medium blue color.

MEDIUM_ORCHID = Color(0.7294118, 0.33333334, 0.827451, 1) 

Medium orchid color.

MEDIUM_PURPLE = Color(0.5764706, 0.4392157, 0.85882354, 1) 

Medium purple color.

MEDIUM_SEA_GREEN = Color(0.23529412, 0.7019608, 0.44313726, 1) 

Medium sea green color.

MEDIUM_SLATE_BLUE = Color(0.48235294, 0.40784314, 0.93333334, 1) 

Medium slate blue color.

MEDIUM_SPRING_GREEN = Color(0, 0.98039216, 0.6039216, 1) 

Medium spring green color.

MEDIUM_TURQUOISE = Color(0.28235295, 0.81960785, 0.8, 1) 

Medium turquoise color.

MEDIUM_VIOLET_RED = Color(0.78039217, 0.08235294, 0.52156866, 1) 

Medium violet red color.

MIDNIGHT_BLUE = Color(0.09803922, 0.09803922, 0.4392157, 1) 

Midnight blue color.

MINT_CREAM = Color(0.9607843, 1, 0.98039216, 1) 

Mint cream color.

MISTY_ROSE = Color(1, 0.89411765, 0.88235295, 1) 

Misty rose color.

MOCCASIN = Color(1, 0.89411765, 0.70980394, 1) 

Moccasin color.

NAVAJO_WHITE = Color(1, 0.87058824, 0.6784314, 1) 

Navajo white color.

NAVY_BLUE = Color(0, 0, 0.5019608, 1) 

Navy blue color.

OLD_LACE = Color(0.99215686, 0.9607843, 0.9019608, 1) 

Old lace color.

OLIVE = Color(0.5019608, 0.5019608, 0, 1) 

Olive color.

OLIVE_DRAB = Color(0.41960785, 0.5568628, 0.13725491, 1) 

Olive drab color.

ORANGE = Color(1, 0.64705884, 0, 1) 

Orange color.

ORANGE_RED = Color(1, 0.27058825, 0, 1) 

Orange red color.

ORCHID = Color(0.85490197, 0.4392157, 0.8392157, 1) 

Orchid color.

PALE_GOLDENROD = Color(0.93333334, 0.9098039, 0.6666667, 1) 

Pale goldenrod color.

PALE_GREEN = Color(0.59607846, 0.9843137, 0.59607846, 1) 

Pale green color.

PALE_TURQUOISE = Color(0.6862745, 0.93333334, 0.93333334, 1) 

Pale turquoise color.

PALE_VIOLET_RED = Color(0.85882354, 0.4392157, 0.5764706, 1) 

Pale violet red color.

PAPAYA_WHIP = Color(1, 0.9372549, 0.8352941, 1) 

Papaya whip color.

PEACH_PUFF = Color(1, 0.85490197, 0.7254902, 1) 

Peach puff color.

PERU = Color(0.8039216, 0.52156866, 0.24705882, 1) 

Peru color.

PINK = Color(1, 0.7529412, 0.79607844, 1) 

Pink color.

PLUM = Color(0.8666667, 0.627451, 0.8666667, 1) 

Plum color.

POWDER_BLUE = Color(0.6901961, 0.8784314, 0.9019608, 1) 

Powder blue color.

PURPLE = Color(0.627451, 0.1254902, 0.9411765, 1) 

Purple color.

REBECCA_PURPLE = Color(0.4, 0.2, 0.6, 1) 

Rebecca purple color.

RED = Color(1, 0, 0, 1) 

Red color.

ROSY_BROWN = Color(0.7372549, 0.56078434, 0.56078434, 1) 

Rosy brown color.

ROYAL_BLUE = Color(0.25490198, 0.4117647, 0.88235295, 1) 

Royal blue color.

SADDLE_BROWN = Color(0.54509807, 0.27058825, 0.07450981, 1) 

Saddle brown color.

SALMON = Color(0.98039216, 0.5019608, 0.44705883, 1) 

Salmon color.

SANDY_BROWN = Color(0.95686275, 0.6431373, 0.3764706, 1) 

Sandy brown color.

SEA_GREEN = Color(0.18039216, 0.54509807, 0.34117648, 1) 

Sea green color.

SEASHELL = Color(1, 0.9607843, 0.93333334, 1) 

Seashell color.

SIENNA = Color(0.627451, 0.32156864, 0.1764706, 1) 

Sienna color.

SILVER = Color(0.7529412, 0.7529412, 0.7529412, 1) 

Silver color.

SKY_BLUE = Color(0.5294118, 0.80784315, 0.92156863, 1) 

Sky blue color.

SLATE_BLUE = Color(0.41568628, 0.3529412, 0.8039216, 1) 

Slate blue color.

SLATE_GRAY = Color(0.4392157, 0.5019608, 0.5647059, 1) 

Slate gray color.

SNOW = Color(1, 0.98039216, 0.98039216, 1) 

Snow color.

SPRING_GREEN = Color(0, 1, 0.49803922, 1) 

Spring green color.

STEEL_BLUE = Color(0.27450982, 0.50980395, 0.7058824, 1) 

Steel blue color.

TAN = Color(0.8235294, 0.7058824, 0.54901963, 1) 

Tan color.

TEAL = Color(0, 0.5019608, 0.5019608, 1) 

Teal color.

THISTLE = Color(0.84705883, 0.7490196, 0.84705883, 1) 

Thistle color.

TOMATO = Color(1, 0.3882353, 0.2784314, 1) 

Tomato color.

TRANSPARENT = Color(1, 1, 1, 0) 

Transparent color (white with zero alpha).

TURQUOISE = Color(0.2509804, 0.8784314, 0.8156863, 1) 

Turquoise color.

VIOLET = Color(0.93333334, 0.50980395, 0.93333334, 1) 

Violet color.

WEB_GRAY = Color(0.5019608, 0.5019608, 0.5019608, 1) 

Web gray color.

WEB_GREEN = Color(0, 0.5019608, 0, 1) 

Web green color.

WEB_MAROON = Color(0.5019608, 0, 0, 1) 

Web maroon color.

WEB_PURPLE = Color(0.5019608, 0, 0.5019608, 1) 

Web purple color.

WHEAT = Color(0.9607843, 0.87058824, 0.7019608, 1) 

Wheat color.

WHITE = Color(1, 1, 1, 1) 

White color.

WHITE_SMOKE = Color(0.9607843, 0.9607843, 0.9607843, 1) 

White smoke color.

YELLOW = Color(1, 1, 0, 1) 

Yellow color.

YELLOW_GREEN = Color(0.6039216, 0.8039216, 0.19607843, 1) 

Yellow green color.

---

## Property Descriptions

float a = 1.0 

The color's alpha component, typically on the range of 0 to 1. A value of 0 means that the color is fully transparent. A value of 1 means that the color is fully opaque.

Note: The alpha channel is always stored with linear encoding, regardless of the encoding of the other color channels. The linear_to_srgb() and srgb_to_linear() methods do not affect the alpha channel.

---

int a8 = 255 

Wrapper for a that uses the range 0 to 255, instead of 0 to 1.

---

float b = 0.0 

The color's blue component, typically on the range of 0 to 1.

---

int b8 = 0 

Wrapper for b that uses the range 0 to 255, instead of 0 to 1.

---

float g = 0.0 

The color's green component, typically on the range of 0 to 1.

---

int g8 = 0 

Wrapper for g that uses the range 0 to 255, instead of 0 to 1.

---

float h = 0.0 

The HSV hue of this color, on the range 0 to 1.

---

float ok_hsl_h = 0.0 

The OKHSL hue of this color, on the range 0 to 1.

---

float ok_hsl_l = 0.0 

The OKHSL lightness of this color, on the range 0 to 1.

---

float ok_hsl_s = 0.0 

The OKHSL saturation of this color, on the range 0 to 1.

---

float r = 0.0 

The color's red component, typically on the range of 0 to 1.

---

int r8 = 0 

Wrapper for r that uses the range 0 to 255, instead of 0 to 1.

---

float s = 0.0 

The HSV saturation of this color, on the range 0 to 1.

---

float v = 0.0 

The HSV value (brightness) of this color, on the range 0 to 1.

---

## Constructor Descriptions

Color Color() 

Constructs a default Color from opaque black. This is the same as BLACK.

Note: In C#, this constructs a Color with all of its components set to 0.0 (transparent black).

---

Color Color(from: Color, alpha: float)

Constructs a Color from the existing color, with a set to the given alpha value.

```
var red = Color(Color.RED, 0.2) # 20% opaque red.
```

```
var red = new Color(Colors.Red, 0.2f); // 20% opaque red.
```

---

Color Color(from: Color)

Constructs a Color as a copy of the given Color.

---

Color Color(code: String)

Constructs a Color either from an HTML color code or from a standardized color name. The supported color names are the same as the constants.

---

Color Color(code: String, alpha: float)

Constructs a Color either from an HTML color code or from a standardized color name, with alpha on the range of 0.0 to 1.0. The supported color names are the same as the constants.

---

Color Color(r: float, g: float, b: float)

Constructs a Color from RGB values, typically between 0.0 and 1.0. a is set to 1.0.

```
var color = Color(0.2, 1.0, 0.7) # Similar to `Color.from_rgba8(51, 255, 178, 255)`
```

```
var color = new Color(0.2f, 1.0f, 0.7f); // Similar to `Color.Color8(51, 255, 178, 255)`
```

---

Color Color(r: float, g: float, b: float, a: float)

Constructs a Color from RGBA values, typically between 0.0 and 1.0.

```
var color = Color(0.2, 1.0, 0.7, 0.8) # Similar to `Color.from_rgba8(51, 255, 178, 204)`
```

```
var color = new Color(0.2f, 1.0f, 0.7f, 0.8f); // Similar to `Color.Color8(51, 255, 178, 255, 204)`
```

---

## Method Descriptions

Color blend(over: Color) const 

Returns a new color resulting from overlaying this color over the given color. In a painting program, you can imagine it as the over color painted over this color (including alpha).

```
var bg = Color(0.0, 1.0, 0.0, 0.5) # Green with alpha of 50%
var fg = Color(1.0, 0.0, 0.0, 0.5) # Red with alpha of 50%
var blended_color = bg.blend(fg) # Brown with alpha of 75%
```

```
var bg = new Color(0.0f, 1.0f, 0.0f, 0.5f); // Green with alpha of 50%
var fg = new Color(1.0f, 0.0f, 0.0f, 0.5f); // Red with alpha of 50%
Color blendedColor = bg.Blend(fg); // Brown with alpha of 75%
```

---

Color clamp(min: Color = Color(0, 0, 0, 0), max: Color = Color(1, 1, 1, 1)) const 

Returns a new color with all components clamped between the components of min and max, by running @GlobalScope.clamp() on each component.

---

Color darkened(amount: float) const 

Returns a new color resulting from making this color darker by the specified amount (ratio from 0.0 to 1.0). See also lightened().

```
var green = Color(0.0, 1.0, 0.0)
var darkgreen = green.darkened(0.2) # 20% darker than regular green
```

```
var green = new Color(0.0f, 1.0f, 0.0f);
Color darkgreen = green.Darkened(0.2f); // 20% darker than regular green
```

---

Color from_hsv(h: float, s: float, v: float, alpha: float = 1.0) static 

Constructs a color from an HSV profile [https://en.wikipedia.org/wiki/HSL_and_HSV]. The hue (h), saturation (s), and value (v) are typically between 0.0 and 1.0.

```
var color = Color.from_hsv(0.58, 0.5, 0.79, 0.8)
```

```
var color = Color.FromHsv(0.58f, 0.5f, 0.79f, 0.8f);
```

---

Color from_ok_hsl(h: float, s: float, l: float, alpha: float = 1.0) static 

Constructs a color from an OK HSL profile [https://bottosson.github.io/posts/colorpicker/]. The hue (h), saturation (s), and lightness (l) are typically between 0.0 and 1.0.

```
var color = Color.from_ok_hsl(0.58, 0.5, 0.79, 0.8)
```

```
var color = Color.FromOkHsl(0.58f, 0.5f, 0.79f, 0.8f);
```

---

Color from_rgba8(r8: int, g8: int, b8: int, a8: int = 255) static 

Returns a Color constructed from red (r8), green (g8), blue (b8), and optionally alpha (a8) integer channels, each divided by 255.0 for their final value.

```gdscript
var red = Color.from_rgba8(255, 0, 0)             # Same as Color(1, 0, 0).
var dark_blue = Color.from_rgba8(0, 0, 51)        # Same as Color(0, 0, 0.2).
var my_color = Color.from_rgba8(306, 255, 0, 102) # Same as Color(1.2, 1, 0, 0.4).
```

Note: Due to the lower precision of from_rgba8() compared to the standard Color constructor, a color created with from_rgba8() will generally not be equal to the same color created with the standard Color constructor. Use is_equal_approx() for comparisons to avoid issues with floating-point precision error.

---

Color from_rgbe9995(rgbe: int) static 

Decodes a Color from an RGBE9995 format integer. See Image.FORMAT_RGBE9995.

---

Color from_string(str: String, default: Color) static 

Creates a Color from the given string, which can be either an HTML color code or a named color (case-insensitive). Returns default if the color cannot be inferred from the string.

If you want to create a color from String in a constant expression, use the equivalent constructor instead (i.e. Color("color string")).

---

float get_luminance() const 

Returns the light intensity of the color, as a value between 0.0 and 1.0 (inclusive). This is useful when determining light or dark color. Colors with a luminance smaller than 0.5 can be generally considered dark.

Note: get_luminance() relies on the color using linear encoding to return an accurate relative luminance value. If the color uses the default nonlinear sRGB encoding, use srgb_to_linear() to convert it to linear encoding first.

---

Color hex(hex: int) static 

Returns the Color associated with the provided hex integer in 32-bit RGBA format (8 bits per channel). This method is the inverse of to_rgba32().

In GDScript and C#, the int is best visualized with hexadecimal notation ("0x" prefix, making it "0xRRGGBBAA").

```
var red = Color.hex(0xff0000ff)
var dark_cyan = Color.hex(0x008b8bff)
var my_color = Color.hex(0xbbefd2a4)
```

```
var red = new Color(0xff0000ff);
var dark_cyan = new Color(0x008b8bff);
var my_color = new Color(0xbbefd2a4);
```

If you want to use hex notation in a constant expression, use the equivalent constructor instead (i.e. Color(0xRRGGBBAA)).

---

Color hex64(hex: int) static 

Returns the Color associated with the provided hex integer in 64-bit RGBA format (16 bits per channel). This method is the inverse of to_rgba64().

In GDScript and C#, the int is best visualized with hexadecimal notation ("0x" prefix, making it "0xRRRRGGGGBBBBAAAA").

---

Color html(rgba: String) static 

Returns a new color from rgba, an HTML hexadecimal color string. rgba is not case-sensitive, and may be prefixed by a hash sign (#).

rgba must be a valid three-digit or six-digit hexadecimal color string, and may contain an alpha channel value. If rgba does not contain an alpha channel value, an alpha channel value of 1.0 is applied. If rgba is invalid, returns an empty color.

```
var blue = Color.html("#0000ff") # blue is Color(0.0, 0.0, 1.0, 1.0)
var green = Color.html("#0F0")   # green is Color(0.0, 1.0, 0.0, 1.0)
var col = Color.html("663399cc") # col is Color(0.4, 0.2, 0.6, 0.8)
```

```
var blue = Color.FromHtml("#0000ff"); // blue is Color(0.0, 0.0, 1.0, 1.0)
var green = Color.FromHtml("#0F0");   // green is Color(0.0, 1.0, 0.0, 1.0)
var col = Color.FromHtml("663399cc"); // col is Color(0.4, 0.2, 0.6, 0.8)
```

---

bool html_is_valid(color: String) static 

Returns true if color is a valid HTML hexadecimal color string. The string must be a hexadecimal value (case-insensitive) of either 3, 4, 6 or 8 digits, and may be prefixed by a hash sign (#). This method is identical to String.is_valid_html_color().

```
Color.html_is_valid("#55aaFF")   # Returns true
Color.html_is_valid("#55AAFF20") # Returns true
Color.html_is_valid("55AAFF")    # Returns true
Color.html_is_valid("#F2C")      # Returns true
Color.html_is_valid("#AABBC")    # Returns false
Color.html_is_valid("#55aaFF5")  # Returns false
```

```
Color.HtmlIsValid("#55AAFF");   // Returns true
Color.HtmlIsValid("#55AAFF20"); // Returns true
Color.HtmlIsValid("55AAFF");    // Returns true
Color.HtmlIsValid("#F2C");      // Returns true
Color.HtmlIsValid("#AABBC");    // Returns false
Color.HtmlIsValid("#55aaFF5");  // Returns false
```

---

Color inverted() const 

Returns the color with its r, g, and b components inverted ((1 - r, 1 - g, 1 - b, a)).

```
var black = Color.WHITE.inverted()
var color = Color(0.3, 0.4, 0.9)
var inverted_color = color.inverted() # Equivalent to `Color(0.7, 0.6, 0.1)`
```

```
var black = Colors.White.Inverted();
var color = new Color(0.3f, 0.4f, 0.9f);
Color invertedColor = color.Inverted(); // Equivalent to `new Color(0.7f, 0.6f, 0.1f)`
```

---

bool is_equal_approx(to: Color) const 

Returns true if this color and to are approximately equal, by running @GlobalScope.is_equal_approx() on each component.

---

Color lerp(to: Color, weight: float) const 

Returns the linear interpolation between this color's components and to's components. The interpolation factor weight should be between 0.0 and 1.0 (inclusive). See also @GlobalScope.lerp().

```
var red = Color(1.0, 0.0, 0.0)
var aqua = Color(0.0, 1.0, 0.8)
red.lerp(aqua, 0.2) # Returns Color(0.8, 0.2, 0.16)
red.lerp(aqua, 0.5) # Returns Color(0.5, 0.5, 0.4)
red.lerp(aqua, 1.0) # Returns Color(0.0, 1.0, 0.8)
```

```
var red = new Color(1.0f, 0.0f, 0.0f);
var aqua = new Color(0.0f, 1.0f, 0.8f);
red.Lerp(aqua, 0.2f); // Returns Color(0.8f, 0.2f, 0.16f)
red.Lerp(aqua, 0.5f); // Returns Color(0.5f, 0.5f, 0.4f)
red.Lerp(aqua, 1.0f); // Returns Color(0.0f, 1.0f, 0.8f)
```

---

Color lightened(amount: float) const 

Returns a new color resulting from making this color lighter by the specified amount, which should be a ratio from 0.0 to 1.0. See also darkened().

```
var green = Color(0.0, 1.0, 0.0)
var light_green = green.lightened(0.2) # 20% lighter than regular green
```

```
var green = new Color(0.0f, 1.0f, 0.0f);
Color lightGreen = green.Lightened(0.2f); // 20% lighter than regular green
```

---

Color linear_to_srgb() const 

Returns a copy of the color that is encoded using the nonlinear sRGB transfer function [https://en.wikipedia.org/wiki/SRGB]. This method requires the original color to use linear encoding. See also srgb_to_linear() which performs the opposite operation.

Note: The color's alpha channel (a) is not affected. The alpha channel is always stored with linear encoding, regardless of the color space of the other color channels.

---

Color srgb_to_linear() const 

Returns a copy of the color that uses linear encoding. This method requires the original color to be encoded using the nonlinear sRGB transfer function [https://en.wikipedia.org/wiki/SRGB]. See also linear_to_srgb() which performs the opposite operation.

Note: The color's alpha channel (a) is not affected. The alpha channel is always stored with linear encoding, regardless of the color space of the other color channels.

---

int to_abgr32() const 

Returns the color converted to a 32-bit integer in ABGR format (each component is 8 bits). ABGR is the reversed version of the default RGBA format.

```
var color = Color(1, 0.5, 0.2)
print(color.to_abgr32()) # Prints 4281565439
```

```
var color = new Color(1.0f, 0.5f, 0.2f);
GD.Print(color.ToAbgr32()); // Prints 4281565439
```

---

int to_abgr64() const 

Returns the color converted to a 64-bit integer in ABGR format (each component is 16 bits). ABGR is the reversed version of the default RGBA format.

```
var color = Color(1, 0.5, 0.2)
print(color.to_abgr64()) # Prints -225178692812801
```

```
var color = new Color(1.0f, 0.5f, 0.2f);
GD.Print(color.ToAbgr64()); // Prints -225178692812801
```

---

int to_argb32() const 

Returns the color converted to a 32-bit integer in ARGB format (each component is 8 bits). ARGB is more compatible with DirectX.

```
var color = Color(1, 0.5, 0.2)
print(color.to_argb32()) # Prints 4294934323
```

```
var color = new Color(1.0f, 0.5f, 0.2f);
GD.Print(color.ToArgb32()); // Prints 4294934323
```

---

int to_argb64() const 

Returns the color converted to a 64-bit integer in ARGB format (each component is 16 bits). ARGB is more compatible with DirectX.

```
var color = Color(1, 0.5, 0.2)
print(color.to_argb64()) # Prints -2147470541
```

```
var color = new Color(1.0f, 0.5f, 0.2f);
GD.Print(color.ToArgb64()); // Prints -2147470541
```

---

String to_html(with_alpha: bool = true) const 

Returns the color converted to an HTML hexadecimal color String in RGBA format, without the hash (#) prefix.

Setting with_alpha to false, excludes alpha from the hexadecimal string, using RGB format instead of RGBA format.

```
var white = Color(1, 1, 1, 0.5)
var with_alpha = white.to_html() # Returns "ffffff7f"
var without_alpha = white.to_html(false) # Returns "ffffff"
```

```
var white = new Color(1, 1, 1, 0.5f);
string withAlpha = white.ToHtml(); // Returns "ffffff7f"
string withoutAlpha = white.ToHtml(false); // Returns "ffffff"
```

---

int to_rgba32() const 

Returns the color converted to a 32-bit integer in RGBA format (each component is 8 bits). RGBA is Godot's default format. This method is the inverse of hex().

```
var color = Color(1, 0.5, 0.2)
print(color.to_rgba32()) # Prints 4286526463
```

```
var color = new Color(1, 0.5f, 0.2f);
GD.Print(color.ToRgba32()); // Prints 4286526463
```

---

int to_rgba64() const 

Returns the color converted to a 64-bit integer in RGBA format (each component is 16 bits). RGBA is Godot's default format. This method is the inverse of hex64().

```
var color = Color(1, 0.5, 0.2)
print(color.to_rgba64()) # Prints -140736629309441
```

```
var color = new Color(1, 0.5f, 0.2f);
GD.Print(color.ToRgba64()); // Prints -140736629309441
```

---

## Operator Descriptions

bool operator !=(right: Color) 

Returns true if the colors are not exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Color operator *(right: Color) 

Multiplies each component of the Color by the components of the given Color.

---

Color operator *(right: float) 

Multiplies each component of the Color by the given float.

---

Color operator *(right: int) 

Multiplies each component of the Color by the given int.

---

Color operator +(right: Color) 

Adds each component of the Color with the components of the given Color.

---

Color operator -(right: Color) 

Subtracts each component of the Color by the components of the given Color.

---

Color operator /(right: Color) 

Divides each component of the Color by the components of the given Color.

---

Color operator /(right: float) 

Divides each component of the Color by the given float.

---

Color operator /(right: int) 

Divides each component of the Color by the given int.

---

bool operator ==(right: Color) 

Returns true if the colors are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

float operator [](index: int) 

Access color components using their index. [0] is equivalent to r, [1] is equivalent to g, [2] is equivalent to b, and [3] is equivalent to a.

---

Color operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Color operator unary-() 

Inverts the given color. This is equivalent to Color.WHITE - c or Color(1 - c.r, 1 - c.g, 1 - c.b, 1 - c.a). Unlike with inverted(), the a component is inverted, too.
# Dictionary

A built-in data structure that holds key-value pairs.

## Description

Dictionaries are associative containers that contain values referenced by unique keys. Dictionaries will preserve the insertion order when adding new entries. In other programming languages, this data structure is often referred to as a hash map or an associative array.

You can define a dictionary by placing a comma-separated list of key: value pairs inside curly braces {}.

Creating a dictionary:

```
var my_dict = {} # Creates an empty dictionary.
var dict_variable_key = "Another key name"
var dict_variable_value = "value2"
var another_dict = {
    "Some key name": "value1",
    dict_variable_key: dict_variable_value,
}
var points_dict = { "White": 50, "Yellow": 75, "Orange": 100 }
# Alternative Lua-style syntax.
# Doesn't require quotes around keys, but only string constants can be used as key names.
# Additionally, key names must start with a letter or an underscore.
# Here, `some_key` is a string literal, not a variable!
another_dict = {
    some_key = 42,
}
```

```
var myDict = new Godot.Collections.Dictionary(); // Creates an empty dictionary.
var pointsDict = new Godot.Collections.Dictionary
{
    { "White", 50 },
    { "Yellow", 75 },
    { "Orange", 100 },
};
```

You can access a dictionary's value by referencing its corresponding key. In the above example, points_dict["White"] will return 50. You can also write points_dict.White, which is equivalent. However, you'll have to use the bracket syntax if the key you're accessing the dictionary with isn't a fixed string (such as a number or variable).

```
@export_enum("White", "Yellow", "Orange") var my_color: String
var points_dict = { "White": 50, "Yellow": 75, "Orange": 100 }
func _ready():
    # We can't use dot syntax here as `my_color` is a variable.
    var points = points_dict[my_color]
```

```
[Export(PropertyHint.Enum, "White,Yellow,Orange")]
public string MyColor { get; set; }
private Godot.Collections.Dictionary _pointsDict = new Godot.Collections.Dictionary
{
    { "White", 50 },
    { "Yellow", 75 },
    { "Orange", 100 },
};
public override void _Ready()
{
    int points = (int)_pointsDict[MyColor];
}
```

In the above code, points will be assigned the value that is paired with the appropriate color selected in my_color.

Dictionaries can contain more complex data:

```
var my_dict = {
    "First Array": [1, 2, 3, 4] # Assigns an Array to a String key.
}
```

```
var myDict = new Godot.Collections.Dictionary
{
    { "First Array", new Godot.Collections.Array { 1, 2, 3, 4 } }
};
```

To add a key to an existing dictionary, access it like an existing key and assign to it:

```
var points_dict = { "White": 50, "Yellow": 75, "Orange": 100 }
points_dict["Blue"] = 150 # Add "Blue" as a key and assign 150 as its value.
```

```
var pointsDict = new Godot.Collections.Dictionary
{
    { "White", 50 },
    { "Yellow", 75 },
    { "Orange", 100 },
};
pointsDict["Blue"] = 150; // Add "Blue" as a key and assign 150 as its value.
```

Finally, untyped dictionaries can contain different types of keys and values in the same dictionary:

```
# This is a valid dictionary.
# To access the string "Nested value" below, use `my_dict.sub_dict.sub_key` or `my_dict["sub_dict"]["sub_key"]`.
# Indexing styles can be mixed and matched depending on your needs.
var my_dict = {
    "String Key": 5,
    4: [1, 2, 3],
    7: "Hello",
    "sub_dict": { "sub_key": "Nested value" },
}
```

```
// This is a valid dictionary.
// To access the string "Nested value" below, use `((Godot.Collections.Dictionary)myDict["sub_dict"])["sub_key"]`.
var myDict = new Godot.Collections.Dictionary {
    { "String Key", 5 },
    { 4, new Godot.Collections.Array { 1, 2, 3 } },
    { 7, "Hello" },
    { "sub_dict", new Godot.Collections.Dictionary { { "sub_key", "Nested value" } } },
};
```

The keys of a dictionary can be iterated with the for keyword:

```
var groceries = { "Orange": 20, "Apple": 2, "Banana": 4 }
for fruit in groceries:
    var amount = groceries[fruit]
```

```
var groceries = new Godot.Collections.Dictionary { { "Orange", 20 }, { "Apple", 2 }, { "Banana", 4 } };
foreach (var (fruit, amount) in groceries)
{
    // `fruit` is the key, `amount` is the value.
}
```

To enforce a certain type for keys and values, you can create a typed dictionary. Typed dictionaries can only contain keys and values of the given types, or that inherit from the given classes:

```
# Creates a typed dictionary with String keys and int values.
# Attempting to use any other type for keys or values will result in an error.
var typed_dict: Dictionary[String, int] = {
    "some_key": 1,
    "some_other_key": 2,
}
# Creates a typed dictionary with String keys and values of any type.
# Attempting to use any other type for keys will result in an error.
var typed_dict_key_only: Dictionary[String, Variant] = {
    "some_key": 12.34,
    "some_other_key": "string",
}
```

```
// Creates a typed dictionary with String keys and int values.
// Attempting to use any other type for keys or values will result in an error.
var typedDict = new Godot.Collections.Dictionary {
    {"some_key", 1},
    {"some_other_key", 2},
};
// Creates a typed dictionary with String keys and values of any type.
// Attempting to use any other type for keys will result in an error.
var typedDictKeyOnly = new Godot.Collections.Dictionary {
    {"some_key", 12.34},
    {"some_other_key", "string"},
};
```

Note: Dictionaries are always passed by reference. To get a copy of a dictionary which can be modified independently of the original dictionary, use duplicate().

Note: Erasing elements while iterating over dictionaries is not supported and will result in unpredictable behavior.

Note: In a boolean context, a dictionary will evaluate to false if it's empty ({}). Otherwise, a dictionary will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- GDScript basics: Dictionary
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]
- Operating System Testing Demo [https://godotengine.org/asset-library/asset/2789]

## Constructors

Dictionary | Dictionary()
Dictionary | Dictionary(base: Dictionary, key_type: int, key_class_name: StringName, key_script: Variant, value_type: int, value_class_name: StringName, value_script: Variant)
Dictionary | Dictionary(from: Dictionary)

## Methods

void | assign(dictionary: Dictionary)
void | clear()
Dictionary | duplicate(deep: bool = false) const
Dictionary | duplicate_deep(deep_subresources_mode: int = 1) const
bool | erase(key: Variant)
Variant | find_key(value: Variant) const
Variant | get(key: Variant, default: Variant = null) const
Variant | get_or_add(key: Variant, default: Variant = null)
int | get_typed_key_builtin() const
StringName | get_typed_key_class_name() const
Variant | get_typed_key_script() const
int | get_typed_value_builtin() const
StringName | get_typed_value_class_name() const
Variant | get_typed_value_script() const
bool | has(key: Variant) const
bool | has_all(keys: Array) const
int | hash() const
bool | is_empty() const
bool | is_read_only() const
bool | is_same_typed(dictionary: Dictionary) const
bool | is_same_typed_key(dictionary: Dictionary) const
bool | is_same_typed_value(dictionary: Dictionary) const
bool | is_typed() const
bool | is_typed_key() const
bool | is_typed_value() const
Array | keys() const
void | make_read_only()
void | merge(dictionary: Dictionary, overwrite: bool = false)
Dictionary | merged(dictionary: Dictionary, overwrite: bool = false) const
bool | recursive_equal(dictionary: Dictionary, recursion_count: int) const
bool | set(key: Variant, value: Variant)
int | size() const
void | sort()
Array | values() const

## Operators

bool | operator !=(right: Dictionary)
bool | operator ==(right: Dictionary)
Variant | operator [](key: Variant)

---

## Constructor Descriptions

Dictionary Dictionary() 

Constructs an empty Dictionary.

---

Dictionary Dictionary(base: Dictionary, key_type: int, key_class_name: StringName, key_script: Variant, value_type: int, value_class_name: StringName, value_script: Variant)

Creates a typed dictionary from the base dictionary. A typed dictionary can only contain keys and values of the given types, or that inherit from the given classes, as described by this constructor's parameters.

---

Dictionary Dictionary(from: Dictionary)

Returns the same dictionary as from. If you need a copy of the dictionary, use duplicate().

---

## Method Descriptions

void assign(dictionary: Dictionary) 

Assigns elements of another dictionary into the dictionary. Resizes the dictionary to match dictionary. Performs type conversions if the dictionary is typed.

---

void clear() 

Clears the dictionary, removing all entries from it.

---

Dictionary duplicate(deep: bool = false) const 

Returns a new copy of the dictionary.

By default, a shallow copy is returned: all nested Array, Dictionary, and Resource keys and values are shared with the original dictionary. Modifying any of those in one dictionary will also affect them in the other.

If deep is true, a deep copy is returned: all nested arrays and dictionaries are also duplicated (recursively). Any Resource is still shared with the original dictionary, though.

---

Dictionary duplicate_deep(deep_subresources_mode: int = 1) const 

Duplicates this dictionary, deeply, like duplicate() when passing true, with extra control over how subresources are handled.

deep_subresources_mode must be one of the values from DeepDuplicateMode. By default, only internal resources will be duplicated (recursively).

---

bool erase(key: Variant) 

Removes the dictionary entry by key, if it exists. Returns true if the given key existed in the dictionary, otherwise false.

Note: Do not erase entries while iterating over the dictionary. You can iterate over the keys() array instead.

---

Variant find_key(value: Variant) const 

Finds and returns the first key whose associated value is equal to value, or null if it is not found.

Note: null is also a valid key. If inside the dictionary, find_key() may give misleading results.

---

Variant get(key: Variant, default: Variant = null) const 

Returns the corresponding value for the given key in the dictionary. If the key does not exist, returns default, or null if the parameter is omitted.

Note: If the default argument is computationally expensive or has unwanted side effects, consider using the has() method instead:

```gdscript
# Always calls `expensive_function()`.
dict.get("key", expensive_function())
# Calls `expensive_function()` only if the key does not exist.
dict.get("key") if dict.has("key") else expensive_function()
```

---

Variant get_or_add(key: Variant, default: Variant = null) 

Gets a value and ensures the key is set. If the key exists in the dictionary, this behaves like get(). Otherwise, the default value is inserted into the dictionary and returned.

---

int get_typed_key_builtin() const 

Returns the built-in Variant type of the typed dictionary's keys as a Variant.Type constant. If the keys are not typed, returns @GlobalScope.TYPE_NIL. See also is_typed_key().

---

StringName get_typed_key_class_name() const 

Returns the built-in class name of the typed dictionary's keys, if the built-in Variant type is @GlobalScope.TYPE_OBJECT. Otherwise, returns an empty StringName. See also is_typed_key() and Object.get_class().

---

Variant get_typed_key_script() const 

Returns the Script instance associated with this typed dictionary's keys, or null if it does not exist. See also is_typed_key().

---

int get_typed_value_builtin() const 

Returns the built-in Variant type of the typed dictionary's values as a Variant.Type constant. If the values are not typed, returns @GlobalScope.TYPE_NIL. See also is_typed_value().

---

StringName get_typed_value_class_name() const 

Returns the built-in class name of the typed dictionary's values, if the built-in Variant type is @GlobalScope.TYPE_OBJECT. Otherwise, returns an empty StringName. See also is_typed_value() and Object.get_class().

---

Variant get_typed_value_script() const 

Returns the Script instance associated with this typed dictionary's values, or null if it does not exist. See also is_typed_value().

---

bool has(key: Variant) const 

Returns true if the dictionary contains an entry with the given key.

```
var my_dict = {
    "Godot" : 4,
    210 : null,
}
print(my_dict.has("Godot")) # Prints true
print(my_dict.has(210))     # Prints true
print(my_dict.has(4))       # Prints false
```

```
var myDict = new Godot.Collections.Dictionary
{
    { "Godot", 4 },
    { 210, default },
};
GD.Print(myDict.ContainsKey("Godot")); // Prints True
GD.Print(myDict.ContainsKey(210));     // Prints True
GD.Print(myDict.ContainsKey(4));       // Prints False
```

In GDScript, this is equivalent to the in operator:

```gdscript
if "Godot" in { "Godot": 4 }:
    print("The key is here!") # Will be printed.
```

Note: This method returns true as long as the key exists, even if its corresponding value is null.

---

bool has_all(keys: Array) const 

Returns true if the dictionary contains all keys in the given keys array.

```gdscript
var data = { "width": 10, "height": 20 }
data.has_all(["height", "width"]) # Returns true
```

---

int hash() const 

Returns a hashed 32-bit integer value representing the dictionary contents.

```
var dict1 = { "A": 10, "B": 2 }
var dict2 = { "A": 10, "B": 2 }
print(dict1.hash() == dict2.hash()) # Prints true
```

```
var dict1 = new Godot.Collections.Dictionary { { "A", 10 }, { "B", 2 } };
var dict2 = new Godot.Collections.Dictionary { { "A", 10 }, { "B", 2 } };
// Godot.Collections.Dictionary has no Hash() method. Use GD.Hash() instead.
GD.Print(GD.Hash(dict1) == GD.Hash(dict2)); // Prints True
```

Note: Dictionaries with the same entries but in a different order will not have the same hash.

Note: Dictionaries with equal hash values are not guaranteed to be the same, because of hash collisions. On the contrary, dictionaries with different hash values are guaranteed to be different.

---

bool is_empty() const 

Returns true if the dictionary is empty (its size is 0). See also size().

---

bool is_read_only() const 

Returns true if the dictionary is read-only. See make_read_only(). Dictionaries are automatically read-only if declared with const keyword.

---

bool is_same_typed(dictionary: Dictionary) const 

Returns true if the dictionary is typed the same as dictionary.

---

bool is_same_typed_key(dictionary: Dictionary) const 

Returns true if the dictionary's keys are typed the same as dictionary's keys.

---

bool is_same_typed_value(dictionary: Dictionary) const 

Returns true if the dictionary's values are typed the same as dictionary's values.

---

bool is_typed() const 

Returns true if the dictionary is typed. Typed dictionaries can only store keys/values of their associated type and provide type safety for the [] operator. Methods of typed dictionary still return Variant.

---

bool is_typed_key() const 

Returns true if the dictionary's keys are typed.

---

bool is_typed_value() const 

Returns true if the dictionary's values are typed.

---

Array keys() const 

Returns the list of keys in the dictionary.

---

void make_read_only() 

Makes the dictionary read-only, i.e. disables modification of the dictionary's contents. Does not apply to nested content, e.g. content of nested dictionaries.

---

void merge(dictionary: Dictionary, overwrite: bool = false) 

Adds entries from dictionary to this dictionary. By default, duplicate keys are not copied over, unless overwrite is true.

```
var dict = { "item": "sword", "quantity": 2 }
var other_dict = { "quantity": 15, "color": "silver" }
# Overwriting of existing keys is disabled by default.
dict.merge(other_dict)
print(dict)  # { "item": "sword", "quantity": 2, "color": "silver" }
# With overwriting of existing keys enabled.
dict.merge(other_dict, true)
print(dict)  # { "item": "sword", "quantity": 15, "color": "silver" }
```

```
var dict = new Godot.Collections.Dictionary
{
    ["item"] = "sword",
    ["quantity"] = 2,
};
var otherDict = new Godot.Collections.Dictionary
{
    ["quantity"] = 15,
    ["color"] = "silver",
};
// Overwriting of existing keys is disabled by default.
dict.Merge(otherDict);
GD.Print(dict); // { "item": "sword", "quantity": 2, "color": "silver" }
// With overwriting of existing keys enabled.
dict.Merge(otherDict, true);
GD.Print(dict); // { "item": "sword", "quantity": 15, "color": "silver" }
```

Note: merge() is not recursive. Nested dictionaries are considered as keys that can be overwritten or not depending on the value of overwrite, but they will never be merged together.

---

Dictionary merged(dictionary: Dictionary, overwrite: bool = false) const 

Returns a copy of this dictionary merged with the other dictionary. By default, duplicate keys are not copied over, unless overwrite is true. See also merge().

This method is useful for quickly making dictionaries with default values:

```gdscript
var base = { "fruit": "apple", "vegetable": "potato" }
var extra = { "fruit": "orange", "dressing": "vinegar" }
# Prints { "fruit": "orange", "vegetable": "potato", "dressing": "vinegar" }
print(extra.merged(base))
# Prints { "fruit": "apple", "vegetable": "potato", "dressing": "vinegar" }
print(extra.merged(base, true))
```

---

bool recursive_equal(dictionary: Dictionary, recursion_count: int) const 

Returns true if the two dictionaries contain the same keys and values, inner Dictionary and Array keys and values are compared recursively.

---

bool set(key: Variant, value: Variant) 

Sets the value of the element at the given key to the given value. Returns true if the value is set successfully. Fails and returns false if the dictionary is read-only, or if key and value don't match the dictionary's types. This is the same as using the [] operator (dict[key] = value).

---

int size() const 

Returns the number of entries in the dictionary. Empty dictionaries ({ }) always return 0. See also is_empty().

---

void sort() 

Sorts the dictionary in ascending order, by key. The final order is dependent on the "less than" (<) comparison between keys.

```
var numbers = { "c": 2, "a": 0, "b": 1 }
numbers.sort()
print(numbers) # Prints { "a": 0, "b": 1, "c": 2 }
```

This method ensures that the dictionary's entries are ordered consistently when keys() or values() are called, or when the dictionary needs to be converted to a string through @GlobalScope.str() or JSON.stringify().

---

Array values() const 

Returns the list of values in this dictionary.

---

## Operator Descriptions

bool operator !=(right: Dictionary) 

Returns true if the two dictionaries do not contain the same keys and values.

---

bool operator ==(right: Dictionary) 

Returns true if the two dictionaries contain the same keys and values. The order of the entries does not matter.

Note: In C#, by convention, this operator compares by reference. If you need to compare by value, iterate over both dictionaries.

---

Variant operator [](key: Variant) 

Returns the corresponding value for the given key in the dictionary. If the entry does not exist, fails and returns null. For safe access, use get() or has().
# float

A built-in type for floating-point numbers.

## Description

The float built-in type is a 64-bit double-precision floating-point number, equivalent to double in C++. This type has 14 reliable decimal digits of precision. The maximum value of float is approximately 1.79769e308, and the minimum is approximately -1.79769e308.

Many methods and properties in the engine use 32-bit single-precision floating-point numbers instead, equivalent to float in C++, which have 6 reliable decimal digits of precision. For data structures such as Vector2 and Vector3, Godot uses 32-bit floating-point numbers by default, but it can be changed to use 64-bit doubles if Godot is compiled with the precision=double option.

Math done using the float type is not guaranteed to be exact and will often result in small errors. You should usually use the @GlobalScope.is_equal_approx() and @GlobalScope.is_zero_approx() methods instead of == to compare float values for equality.

Note: In a boolean context, a float will evaluate to false if it's exactly equal to 0.0, and to true otherwise.

## Tutorials

- Wikipedia: Double-precision floating-point format [https://en.wikipedia.org/wiki/Double-precision_floating-point_format]
- Wikipedia: Single-precision floating-point format [https://en.wikipedia.org/wiki/Single-precision_floating-point_format]

## Constructors

float | float()
float | float(from: float)
float | float(from: String)
float | float(from: bool)
float | float(from: int)

## Operators

bool | operator !=(right: float)
bool | operator !=(right: int)
Color | operator *(right: Color)
Quaternion | operator *(right: Quaternion)
Vector2 | operator *(right: Vector2)
Vector2 | operator *(right: Vector2i)
Vector3 | operator *(right: Vector3)
Vector3 | operator *(right: Vector3i)
Vector4 | operator *(right: Vector4)
Vector4 | operator *(right: Vector4i)
float | operator *(right: float)
float | operator *(right: int)
float | operator **(right: float)
float | operator **(right: int)
float | operator +(right: float)
float | operator +(right: int)
float | operator -(right: float)
float | operator -(right: int)
float | operator /(right: float)
float | operator /(right: int)
bool | operator <(right: float)
bool | operator <(right: int)
bool | operator <=(right: float)
bool | operator <=(right: int)
bool | operator ==(right: float)
bool | operator ==(right: int)
bool | operator >(right: float)
bool | operator >(right: int)
bool | operator >=(right: float)
bool | operator >=(right: int)
float | operator unary+()
float | operator unary-()

---

## Constructor Descriptions

float float() 

Constructs a default-initialized float set to 0.0.

---

float float(from: float)

Constructs a float as a copy of the given float.

---

float float(from: String)

Converts a String to a float, following the same rules as String.to_float().

---

float float(from: bool)

Cast a bool value to a floating-point value, float(true) will be equal to 1.0 and float(false) will be equal to 0.0.

---

float float(from: int)

Cast an int value to a floating-point value, float(1) will be equal to 1.0.

---

## Operator Descriptions

bool operator !=(right: float) 

Returns true if two floats are different from each other.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator !=(right: int) 

Returns true if the integer has different value than the float.

---

Color operator *(right: Color) 

Multiplies each component of the Color, including the alpha, by the given float.

```gdscript
print(1.5 * Color(0.5, 0.5, 0.5)) # Prints (0.75, 0.75, 0.75, 1.5)
```

---

Quaternion operator *(right: Quaternion) 

Multiplies each component of the Quaternion by the given float. This operation is not meaningful on its own, but it can be used as a part of a larger expression.

---

Vector2 operator *(right: Vector2) 

Multiplies each component of the Vector2 by the given float.

```gdscript
print(2.5 * Vector2(1, 3)) # Prints (2.5, 7.5)
```

---

Vector2 operator *(right: Vector2i) 

Multiplies each component of the Vector2i by the given float. Returns a Vector2.

```gdscript
print(0.9 * Vector2i(10, 15)) # Prints (9.0, 13.5)
```

---

Vector3 operator *(right: Vector3) 

Multiplies each component of the Vector3 by the given float.

---

Vector3 operator *(right: Vector3i) 

Multiplies each component of the Vector3i by the given float. Returns a Vector3.

```gdscript
print(0.9 * Vector3i(10, 15, 20)) # Prints (9.0, 13.5, 18.0)
```

---

Vector4 operator *(right: Vector4) 

Multiplies each component of the Vector4 by the given float.

---

Vector4 operator *(right: Vector4i) 

Multiplies each component of the Vector4i by the given float. Returns a Vector4.

```gdscript
print(0.9 * Vector4i(10, 15, 20, -10)) # Prints (9.0, 13.5, 18.0, -9.0)
```

---

float operator *(right: float) 

Multiplies two floats.

---

float operator *(right: int) 

Multiplies a float and an int. The result is a float.

---

float operator **(right: float) 

Raises a float to a power of a float.

```gdscript
print(39.0625**0.25) # 2.5
```

---

float operator **(right: int) 

Raises a float to a power of an int. The result is a float.

```gdscript
print(0.9**3) # 0.729
```

---

float operator +(right: float) 

Adds two floats.

---

float operator +(right: int) 

Adds a float and an int. The result is a float.

---

float operator -(right: float) 

Subtracts a float from a float.

---

float operator -(right: int) 

Subtracts an int from a float. The result is a float.

---

float operator /(right: float) 

Divides two floats.

---

float operator /(right: int) 

Divides a float by an int. The result is a float.

---

bool operator <(right: float) 

Returns true if the left float is less than the right one.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator <(right: int) 

Returns true if this float is less than the given int.

---

bool operator <=(right: float) 

Returns true if the left float is less than or equal to the right one.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator <=(right: int) 

Returns true if this float is less than or equal to the given int.

---

bool operator ==(right: float) 

Returns true if both floats are exactly equal.

Note: Due to floating-point precision errors, consider using @GlobalScope.is_equal_approx() or @GlobalScope.is_zero_approx() instead, which are more reliable.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator ==(right: int) 

Returns true if the float and the given int are equal.

---

bool operator >(right: float) 

Returns true if the left float is greater than the right one.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >(right: int) 

Returns true if this float is greater than the given int.

---

bool operator >=(right: float) 

Returns true if the left float is greater than or equal to the right one.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >=(right: int) 

Returns true if this float is greater than or equal to the given int.

---

float operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

float operator unary-() 

Returns the negative value of the float. If positive, turns the number negative. If negative, turns the number positive. With floats, the number zero can be either positive or negative.
# int

A built-in type for integers.

## Description

Signed 64-bit integer type. This means that it can take values from -2^63 to 2^63 - 1, i.e. from -9223372036854775808 to 9223372036854775807. When it exceeds these bounds, it will wrap around.

ints can be automatically converted to floats when necessary, for example when passing them as arguments in functions. The float will be as close to the original integer as possible.

Likewise, floats can be automatically converted into ints. This will truncate the float, discarding anything after the floating-point.

Note: In a boolean context, an int will evaluate to false if it equals 0, and to true otherwise.

```
var x: int = 1 # x is 1
x = 4.2 # x is 4, because 4.2 gets truncated
var max_int = 9223372036854775807 # Biggest value an int can store
max_int += 1 # max_int is -9223372036854775808, because it wrapped around
```

```
int x = 1; // x is 1
x = (int)4.2; // x is 4, because 4.2 gets truncated
// We use long below, because GDScript's int is 64-bit while C#'s int is 32-bit.
long maxLong = 9223372036854775807; // Biggest value a long can store
maxLong++; // maxLong is now -9223372036854775808, because it wrapped around.
// Alternatively with C#'s 32-bit int type, which has a smaller maximum value.
int maxInt = 2147483647; // Biggest value an int can store
maxInt++; // maxInt is now -2147483648, because it wrapped around
```

You can use the 0b literal for binary representation, the 0x literal for hexadecimal representation, and the _ symbol to separate long numbers and improve readability.

```
var x = 0b1001 # x is 9
var y = 0xF5 # y is 245
var z = 10_000_000 # z is 10000000
```

```
int x = 0b1001; // x is 9
int y = 0xF5; // y is 245
int z = 10_000_000; // z is 10000000
```

## Constructors

int | int()
int | int(from: int)
int | int(from: String)
int | int(from: bool)
int | int(from: float)

## Operators

bool | operator !=(right: float)
bool | operator !=(right: int)
int | operator %(right: int)
int | operator &(right: int)
Color | operator *(right: Color)
Quaternion | operator *(right: Quaternion)
Vector2 | operator *(right: Vector2)
Vector2i | operator *(right: Vector2i)
Vector3 | operator *(right: Vector3)
Vector3i | operator *(right: Vector3i)
Vector4 | operator *(right: Vector4)
Vector4i | operator *(right: Vector4i)
float | operator *(right: float)
int | operator *(right: int)
float | operator **(right: float)
int | operator **(right: int)
float | operator +(right: float)
int | operator +(right: int)
float | operator -(right: float)
int | operator -(right: int)
float | operator /(right: float)
int | operator /(right: int)
bool | operator <(right: float)
bool | operator <(right: int)
int | operator <<(right: int)
bool | operator <=(right: float)
bool | operator <=(right: int)
bool | operator ==(right: float)
bool | operator ==(right: int)
bool | operator >(right: float)
bool | operator >(right: int)
bool | operator >=(right: float)
bool | operator >=(right: int)
int | operator >>(right: int)
int | operator ^(right: int)
int | operator unary+()
int | operator unary-()
int | operator |(right: int)
int | operator ~()

---

## Constructor Descriptions

int int() 

Constructs an int set to 0.

---

int int(from: int)

Constructs an int as a copy of the given int.

---

int int(from: String)

Constructs a new int from a String, following the same rules as String.to_int().

---

int int(from: bool)

Constructs a new int from a bool. true is converted to 1 and false is converted to 0.

---

int int(from: float)

Constructs a new int from a float. This will truncate the float, discarding anything after the floating point.

---

## Operator Descriptions

bool operator !=(right: float) 

Returns true if the int is not equivalent to the float.

---

bool operator !=(right: int) 

Returns true if the ints are not equal.

---

int operator %(right: int) 

Returns the remainder after dividing two ints. Uses truncated division, which returns a negative number if the dividend is negative. If this is not desired, consider using @GlobalScope.posmod().

```gdscript
print(6 % 2) # Prints 0
print(11 % 4) # Prints 3
print(-5 % 3) # Prints -2
```

---

int operator &(right: int) 

Performs the bitwise AND operation.

```gdscript
print(0b1100 & 0b1010) # Prints 8 (binary 1000)
```

This is useful for retrieving binary flags from a variable.

```gdscript
var flags = 0b101
# Check if the first or second bit are enabled.
if flags & 0b011:
    do_stuff() # This line will run.
```

---

Color operator *(right: Color) 

Multiplies each component of the Color by the int.

---

Quaternion operator *(right: Quaternion) 

Multiplies each component of the Quaternion by the int. This operation is not meaningful on its own, but it can be used as a part of a larger expression.

---

Vector2 operator *(right: Vector2) 

Multiplies each component of the Vector2 by the int.

```gdscript
print(2 * Vector2(1, 4)) # Prints (2, 8)
```

---

Vector2i operator *(right: Vector2i) 

Multiplies each component of the Vector2i by the int.

---

Vector3 operator *(right: Vector3) 

Multiplies each component of the Vector3 by the int.

---

Vector3i operator *(right: Vector3i) 

Multiplies each component of the Vector3i by the int.

---

Vector4 operator *(right: Vector4) 

Multiplies each component of the Vector4 by the int.

---

Vector4i operator *(right: Vector4i) 

Multiplies each component of the Vector4i by the int.

---

float operator *(right: float) 

Multiplies the float by the int. The result is a float.

---

int operator *(right: int) 

Multiplies the two ints.

---

float operator **(right: float) 

Raises an int to a power of a float. The result is a float.

```gdscript
print(2 ** 0.5) # Prints 1.4142135623731
```

---

int operator **(right: int) 

Raises the left int to a power of the right int.

```gdscript
print(3 ** 4) # Prints 81
```

---

float operator +(right: float) 

Adds the int and the float. The result is a float.

---

int operator +(right: int) 

Adds the two ints.

---

float operator -(right: float) 

Subtracts the float from the int. The result is a float.

---

int operator -(right: int) 

Subtracts the two ints.

---

float operator /(right: float) 

Divides the int by the float. The result is a float.

```gdscript
print(10 / 3.0) # Prints 3.33333333333333
```

---

int operator /(right: int) 

Divides the two ints. The result is an int. This will truncate the float, discarding anything after the floating point.

```gdscript
print(6 / 2) # Prints 3
print(5 / 3) # Prints 1
```

---

bool operator <(right: float) 

Returns true if the int is less than the float.

---

bool operator <(right: int) 

Returns true if the left int is less than the right int.

---

int operator <<(right: int) 

Performs the bitwise shift left operation. Effectively the same as multiplying by a power of 2.

```gdscript
print(0b1010 << 1) # Prints 20 (binary 10100)
print(0b1010 << 3) # Prints 80 (binary 1010000)
```

---

bool operator <=(right: float) 

Returns true if the int is less than or equal to the float.

---

bool operator <=(right: int) 

Returns true if the left int is less than or equal to the right int.

---

bool operator ==(right: float) 

Returns true if the int is equal to the float.

---

bool operator ==(right: int) 

Returns true if the two ints are equal.

---

bool operator >(right: float) 

Returns true if the int is greater than the float.

---

bool operator >(right: int) 

Returns true if the left int is greater than the right int.

---

bool operator >=(right: float) 

Returns true if the int is greater than or equal to the float.

---

bool operator >=(right: int) 

Returns true if the left int is greater than or equal to the right int.

---

int operator >>(right: int) 

Performs the bitwise shift right operation. Effectively the same as dividing by a power of 2.

```gdscript
print(0b1010 >> 1) # Prints 5 (binary 101)
print(0b1010 >> 2) # Prints 2 (binary 10)
```

---

int operator ^(right: int) 

Performs the bitwise XOR operation.

```gdscript
print(0b1100 ^ 0b1010) # Prints 6 (binary 110)
```

---

int operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

int operator unary-() 

Returns the negated value of the int. If positive, turns the number negative. If negative, turns the number positive. If zero, does nothing.

---

int operator |(right: int) 

Performs the bitwise OR operation.

```gdscript
print(0b1100 | 0b1010) # Prints 14 (binary 1110)
```

This is useful for storing binary flags in a variable.

```gdscript
var flags = 0
flags |= 0b101 # Turn the first and third bits on.
```

---

int operator ~() 

Performs the bitwise NOT operation on the int. Due to 2's complement [https://en.wikipedia.org/wiki/Two%27s_complement], it's effectively equal to -(int + 1).

```gdscript
print(~4) # Prints -5
print(~(-7)) # Prints 6
```
# NodePath

A pre-parsed scene tree path.

## Description

The NodePath built-in Variant type represents a path to a node or property in a hierarchy of nodes. It is designed to be efficiently passed into many built-in methods (such as Node.get_node(), Object.set_indexed(), Tween.tween_property(), etc.) without a hard dependence on the node or property they point to.

A node path is represented as a String composed of slash-separated (/) node names and colon-separated (:) property names (also called "subnames"). Similar to a filesystem path, ".." and "." are special node names. They refer to the parent node and the current node, respectively.

The following examples are paths relative to the current node:

```gdscript
^"A"     # Points to the direct child A.
^"A/B"   # Points to A's child B.
^"."     # Points to the current node.
^".."    # Points to the parent node.
^"../C"  # Points to the sibling node C.
^"../.." # Points to the grandparent node.
```

A leading slash means the path is absolute, and begins from the SceneTree:

```gdscript
^"/root"            # Points to the SceneTree's root Window.
^"/root/Title"      # May point to the main scene's root node named "Title".
^"/root/Global"     # May point to an autoloaded node or scene named "Global".
```

Despite their name, node paths may also point to a property:

```gdscript
^":position"           # Points to this object's position.
^":position:x"         # Points to this object's position in the x axis.
^"Camera3D:rotation:y" # Points to the child Camera3D and its y rotation.
^"/root:size:x"        # Points to the root Window and its width.
```

In some situations, it's possible to omit the leading : when pointing to an object's property. As an example, this is the case with Object.set_indexed() and Tween.tween_property(), as those methods call get_as_property_path() under the hood. However, it's generally recommended to keep the : prefix.

Node paths cannot check whether they are valid and may point to nodes or properties that do not exist. Their meaning depends entirely on the context in which they're used.

You usually do not have to worry about the NodePath type, as strings are automatically converted to the type when necessary. There are still times when defining node paths is useful. For example, exported NodePath properties allow you to easily select any node within the currently edited scene. They are also automatically updated when moving, renaming or deleting nodes in the scene tree editor. See also @GDScript.@export_node_path.

See also StringName, which is a similar type designed for optimized strings.

Note: In a boolean context, a NodePath will evaluate to false if it is empty (NodePath("")). Otherwise, a NodePath will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- 2D Role Playing Game (RPG) Demo [https://godotengine.org/asset-library/asset/2729]

## Constructors

NodePath | NodePath()
NodePath | NodePath(from: NodePath)
NodePath | NodePath(from: String)

## Methods

NodePath | get_as_property_path() const
StringName | get_concatenated_names() const
StringName | get_concatenated_subnames() const
StringName | get_name(idx: int) const
int | get_name_count() const
StringName | get_subname(idx: int) const
int | get_subname_count() const
int | hash() const
bool | is_absolute() const
bool | is_empty() const
NodePath | slice(begin: int, end: int = 2147483647) const

## Operators

bool | operator !=(right: NodePath)
bool | operator ==(right: NodePath)

---

## Constructor Descriptions

NodePath NodePath() 

Constructs an empty NodePath.

---

NodePath NodePath(from: NodePath)

Constructs a NodePath as a copy of the given NodePath.

---

NodePath NodePath(from: String)

Constructs a NodePath from a String. The created path is absolute if prefixed with a slash (see is_absolute()).

The "subnames" optionally included after the path to the target node can point to properties, and can also be nested.

The following strings can be valid node paths:

```gdscript
# Points to the Sprite2D node.
"Level/RigidBody2D/Sprite2D"
# Points to the Sprite2D node and its "texture" resource.
# get_node() would retrieve the Sprite2D, while get_node_and_resource()
# would retrieve both the Sprite2D node and the "texture" resource.
"Level/RigidBody2D/Sprite2D:texture"
# Points to the Sprite2D node and its "position" property.
"Level/RigidBody2D/Sprite2D:position"
# Points to the Sprite2D node and the "x" component of its "position" property.
"Level/RigidBody2D/Sprite2D:position:x"
# Points to the RigidBody2D node as an absolute path beginning from the SceneTree.
"/root/Level/RigidBody2D"
```

Note: In GDScript, it's also possible to convert a constant string into a node path by prefixing it with ^. ^"path/to/node" is equivalent to NodePath("path/to/node").

---

## Method Descriptions

NodePath get_as_property_path() const 

Returns a copy of this node path with a colon character (:) prefixed, transforming it to a pure property path with no node names (relative to the current node).

```
# node_path points to the "x" property of the child node named "position".
var node_path = ^"position:x"
# property_path points to the "position" in the "x" axis of this node.
var property_path = node_path.get_as_property_path()
print(property_path) # Prints ":position:x"
```

```
// nodePath points to the "x" property of the child node named "position".
var nodePath = new NodePath("position:x");
// propertyPath points to the "position" in the "x" axis of this node.
NodePath propertyPath = nodePath.GetAsPropertyPath();
GD.Print(propertyPath); // Prints ":position:x"
```

---

StringName get_concatenated_names() const 

Returns all node names concatenated with a slash character (/) as a single StringName.

---

StringName get_concatenated_subnames() const 

Returns all property subnames concatenated with a colon character (:) as a single StringName.

```
var node_path = ^"Sprite2D:texture:resource_name"
print(node_path.get_concatenated_subnames()) # Prints "texture:resource_name"
```

```
var nodePath = new NodePath("Sprite2D:texture:resource_name");
GD.Print(nodePath.GetConcatenatedSubnames()); // Prints "texture:resource_name"
```

---

StringName get_name(idx: int) const 

Returns the node name indicated by idx, starting from 0. If idx is out of bounds, an error is generated. See also get_subname_count() and get_name_count().

```
var sprite_path = NodePath("../RigidBody2D/Sprite2D")
print(sprite_path.get_name(0)) # Prints ".."
print(sprite_path.get_name(1)) # Prints "RigidBody2D"
print(sprite_path.get_name(2)) # Prints "Sprite"
```

```
var spritePath = new NodePath("../RigidBody2D/Sprite2D");
GD.Print(spritePath.GetName(0)); // Prints ".."
GD.Print(spritePath.GetName(1)); // Prints "PathFollow2D"
GD.Print(spritePath.GetName(2)); // Prints "Sprite"
```

---

int get_name_count() const 

Returns the number of node names in the path. Property subnames are not included.

For example, "../RigidBody2D/Sprite2D:texture" contains 3 node names.

---

StringName get_subname(idx: int) const 

Returns the property name indicated by idx, starting from 0. If idx is out of bounds, an error is generated. See also get_subname_count().

```
var path_to_name = NodePath("Sprite2D:texture:resource_name")
print(path_to_name.get_subname(0)) # Prints "texture"
print(path_to_name.get_subname(1)) # Prints "resource_name"
```

```
var pathToName = new NodePath("Sprite2D:texture:resource_name");
GD.Print(pathToName.GetSubname(0)); // Prints "texture"
GD.Print(pathToName.GetSubname(1)); // Prints "resource_name"
```

---

int get_subname_count() const 

Returns the number of property names ("subnames") in the path. Each subname in the node path is listed after a colon character (:).

For example, "Level/RigidBody2D/Sprite2D:texture:resource_name" contains 2 subnames.

---

int hash() const 

Returns the 32-bit hash value representing the node path's contents.

Note: Node paths with equal hash values are not guaranteed to be the same, as a result of hash collisions. Node paths with different hash values are guaranteed to be different.

---

bool is_absolute() const 

Returns true if the node path is absolute. Unlike a relative path, an absolute path is represented by a leading slash character (/) and always begins from the SceneTree. It can be used to reliably access nodes from the root node (e.g. "/root/Global" if an autoload named "Global" exists).

---

bool is_empty() const 

Returns true if the node path has been constructed from an empty String ("").

---

NodePath slice(begin: int, end: int = 2147483647) const 

Returns the slice of the NodePath, from begin (inclusive) to end (exclusive), as a new NodePath.

The absolute value of begin and end will be clamped to the sum of get_name_count() and get_subname_count(), so the default value for end makes it slice to the end of the NodePath by default (i.e. path.slice(1) is a shorthand for path.slice(1, path.get_name_count() + path.get_subname_count())).

If either begin or end are negative, they will be relative to the end of the NodePath (i.e. path.slice(0, -2) is a shorthand for path.slice(0, path.get_name_count() + path.get_subname_count() - 2)).

---

## Operator Descriptions

bool operator !=(right: NodePath) 

Returns true if two node paths are not equal.

---

bool operator ==(right: NodePath) 

Returns true if two node paths are equal, that is, they are composed of the same node names and subnames in the same order.
# PackedByteArray

A packed array of bytes.

## Description

An array specifically designed to hold bytes. Packs data tightly, so it saves memory for large array sizes.

PackedByteArray also provides methods to encode/decode various types to/from bytes. The way values are encoded is an implementation detail and shouldn't be relied upon when interacting with external apps.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedByteArray | PackedByteArray()
PackedByteArray | PackedByteArray(from: PackedByteArray)
PackedByteArray | PackedByteArray(from: Array)

## Methods

bool | append(value: int)
void | append_array(array: PackedByteArray)
int | bsearch(value: int, before: bool = true) const
void | bswap16(offset: int = 0, count: int = -1)
void | bswap32(offset: int = 0, count: int = -1)
void | bswap64(offset: int = 0, count: int = -1)
void | clear()
PackedByteArray | compress(compression_mode: int = 0) const
int | count(value: int) const
float | decode_double(byte_offset: int) const
float | decode_float(byte_offset: int) const
float | decode_half(byte_offset: int) const
int | decode_s8(byte_offset: int) const
int | decode_s16(byte_offset: int) const
int | decode_s32(byte_offset: int) const
int | decode_s64(byte_offset: int) const
int | decode_u8(byte_offset: int) const
int | decode_u16(byte_offset: int) const
int | decode_u32(byte_offset: int) const
int | decode_u64(byte_offset: int) const
Variant | decode_var(byte_offset: int, allow_objects: bool = false) const
int | decode_var_size(byte_offset: int, allow_objects: bool = false) const
PackedByteArray | decompress(buffer_size: int, compression_mode: int = 0) const
PackedByteArray | decompress_dynamic(max_output_size: int, compression_mode: int = 0) const
PackedByteArray | duplicate() const
void | encode_double(byte_offset: int, value: float)
void | encode_float(byte_offset: int, value: float)
void | encode_half(byte_offset: int, value: float)
void | encode_s8(byte_offset: int, value: int)
void | encode_s16(byte_offset: int, value: int)
void | encode_s32(byte_offset: int, value: int)
void | encode_s64(byte_offset: int, value: int)
void | encode_u8(byte_offset: int, value: int)
void | encode_u16(byte_offset: int, value: int)
void | encode_u32(byte_offset: int, value: int)
void | encode_u64(byte_offset: int, value: int)
int | encode_var(byte_offset: int, value: Variant, allow_objects: bool = false)
bool | erase(value: int)
void | fill(value: int)
int | find(value: int, from: int = 0) const
int | get(index: int) const
String | get_string_from_ascii() const
String | get_string_from_multibyte_char(encoding: String = "") const
String | get_string_from_utf8() const
String | get_string_from_utf16() const
String | get_string_from_utf32() const
String | get_string_from_wchar() const
bool | has(value: int) const
bool | has_encoded_var(byte_offset: int, allow_objects: bool = false) const
String | hex_encode() const
int | insert(at_index: int, value: int)
bool | is_empty() const
bool | push_back(value: int)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: int, from: int = -1) const
void | set(index: int, value: int)
int | size() const
PackedByteArray | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedColorArray | to_color_array() const
PackedFloat32Array | to_float32_array() const
PackedFloat64Array | to_float64_array() const
PackedInt32Array | to_int32_array() const
PackedInt64Array | to_int64_array() const
PackedVector2Array | to_vector2_array() const
PackedVector3Array | to_vector3_array() const
PackedVector4Array | to_vector4_array() const

## Operators

bool | operator !=(right: PackedByteArray)
PackedByteArray | operator +(right: PackedByteArray)
bool | operator ==(right: PackedByteArray)
int | operator [](index: int)

---

## Constructor Descriptions

PackedByteArray PackedByteArray() 

Constructs an empty PackedByteArray.

---

PackedByteArray PackedByteArray(from: PackedByteArray)

Constructs a PackedByteArray as a copy of the given PackedByteArray.

---

PackedByteArray PackedByteArray(from: Array)

Constructs a new PackedByteArray. Optionally, you can pass in a generic Array that will be converted.

---

## Method Descriptions

bool append(value: int) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedByteArray) 

Appends a PackedByteArray at the end of this array.

---

int bsearch(value: int, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

---

void bswap16(offset: int = 0, count: int = -1) 

Swaps the byte order of count 16-bit segments of the array starting at offset. Swap is done in-place. If count is less than zero, all segments to the end of array are processed, if processed data size is not a multiple of 2, the byte after the last processed 16-bit segment is not modified.

---

void bswap32(offset: int = 0, count: int = -1) 

Swaps the byte order of count 32-bit segments of the array starting at offset. Swap is done in-place. If count is less than zero, all segments to the end of array are processed, if processed data size is not a multiple of 4, bytes after the last processed 32-bit segment are not modified.

---

void bswap64(offset: int = 0, count: int = -1) 

Swaps the byte order of count 64-bit segments of the array starting at offset. Swap is done in-place. If count is less than zero, all segments to the end of array are processed, if processed data size is not a multiple of 8, bytes after the last processed 64-bit segment are not modified.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

PackedByteArray compress(compression_mode: int = 0) const 

Returns a new PackedByteArray with the data compressed. Set the compression mode using one of CompressionMode's constants.

---

int count(value: int) const 

Returns the number of times an element is in the array.

---

float decode_double(byte_offset: int) const 

Decodes a 64-bit floating-point number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0.0 if a valid number can't be decoded.

---

float decode_float(byte_offset: int) const 

Decodes a 32-bit floating-point number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0.0 if a valid number can't be decoded.

---

float decode_half(byte_offset: int) const 

Decodes a 16-bit floating-point number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0.0 if a valid number can't be decoded.

---

int decode_s8(byte_offset: int) const 

Decodes a 8-bit signed integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

int decode_s16(byte_offset: int) const 

Decodes a 16-bit signed integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

int decode_s32(byte_offset: int) const 

Decodes a 32-bit signed integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

int decode_s64(byte_offset: int) const 

Decodes a 64-bit signed integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

int decode_u8(byte_offset: int) const 

Decodes a 8-bit unsigned integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

int decode_u16(byte_offset: int) const 

Decodes a 16-bit unsigned integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

int decode_u32(byte_offset: int) const 

Decodes a 32-bit unsigned integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

int decode_u64(byte_offset: int) const 

Decodes a 64-bit unsigned integer number from the bytes starting at byte_offset. Fails if the byte count is insufficient. Returns 0 if a valid number can't be decoded.

---

Variant decode_var(byte_offset: int, allow_objects: bool = false) const 

Decodes a Variant from the bytes starting at byte_offset. Returns null if a valid variant can't be decoded or the value is Object-derived and allow_objects is false.

---

int decode_var_size(byte_offset: int, allow_objects: bool = false) const 

Decodes a size of a Variant from the bytes starting at byte_offset. Requires at least 4 bytes of data starting at the offset, otherwise fails.

---

PackedByteArray decompress(buffer_size: int, compression_mode: int = 0) const 

Returns a new PackedByteArray with the data decompressed. Set buffer_size to the size of the uncompressed data. Set the compression mode using one of CompressionMode's constants.

Note: Decompression is not guaranteed to work with data not compressed by Godot, for example if data compressed with the deflate compression mode lacks a checksum or header.

---

PackedByteArray decompress_dynamic(max_output_size: int, compression_mode: int = 0) const 

Returns a new PackedByteArray with the data decompressed. Set the compression mode using one of CompressionMode's constants. This method only accepts brotli, gzip, and deflate compression modes.

This method is potentially slower than decompress(), as it may have to re-allocate its output buffer multiple times while decompressing, whereas decompress() knows it's output buffer size from the beginning.

GZIP has a maximal compression ratio of 1032:1, meaning it's very possible for a small compressed payload to decompress to a potentially very large output. To guard against this, you may provide a maximum size this function is allowed to allocate in bytes via max_output_size. Passing -1 will allow for unbounded output. If any positive value is passed, and the decompression exceeds that amount in bytes, then an error will be returned.

Note: Decompression is not guaranteed to work with data not compressed by Godot, for example if data compressed with the deflate compression mode lacks a checksum or header.

---

PackedByteArray duplicate() const 

Creates a copy of the array, and returns it.

---

void encode_double(byte_offset: int, value: float) 

Encodes a 64-bit floating-point number as bytes at the index of byte_offset bytes. The array must have at least 8 bytes of allocated space, starting at the offset.

---

void encode_float(byte_offset: int, value: float) 

Encodes a 32-bit floating-point number as bytes at the index of byte_offset bytes. The array must have at least 4 bytes of space, starting at the offset.

---

void encode_half(byte_offset: int, value: float) 

Encodes a 16-bit floating-point number as bytes at the index of byte_offset bytes. The array must have at least 2 bytes of space, starting at the offset.

---

void encode_s8(byte_offset: int, value: int) 

Encodes a 8-bit signed integer number (signed byte) at the index of byte_offset bytes. The array must have at least 1 byte of space, starting at the offset.

---

void encode_s16(byte_offset: int, value: int) 

Encodes a 16-bit signed integer number as bytes at the index of byte_offset bytes. The array must have at least 2 bytes of space, starting at the offset.

---

void encode_s32(byte_offset: int, value: int) 

Encodes a 32-bit signed integer number as bytes at the index of byte_offset bytes. The array must have at least 4 bytes of space, starting at the offset.

---

void encode_s64(byte_offset: int, value: int) 

Encodes a 64-bit signed integer number as bytes at the index of byte_offset bytes. The array must have at least 8 bytes of space, starting at the offset.

---

void encode_u8(byte_offset: int, value: int) 

Encodes a 8-bit unsigned integer number (byte) at the index of byte_offset bytes. The array must have at least 1 byte of space, starting at the offset.

---

void encode_u16(byte_offset: int, value: int) 

Encodes a 16-bit unsigned integer number as bytes at the index of byte_offset bytes. The array must have at least 2 bytes of space, starting at the offset.

---

void encode_u32(byte_offset: int, value: int) 

Encodes a 32-bit unsigned integer number as bytes at the index of byte_offset bytes. The array must have at least 4 bytes of space, starting at the offset.

---

void encode_u64(byte_offset: int, value: int) 

Encodes a 64-bit unsigned integer number as bytes at the index of byte_offset bytes. The array must have at least 8 bytes of space, starting at the offset.

---

int encode_var(byte_offset: int, value: Variant, allow_objects: bool = false) 

Encodes a Variant at the index of byte_offset bytes. A sufficient space must be allocated, depending on the encoded variant's size. If allow_objects is false, Object-derived values are not permitted and will instead be serialized as ID-only.

---

bool erase(value: int) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

---

void fill(value: int) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: int, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

---

int get(index: int) const 

Returns the byte at the given index in the array. If index is out-of-bounds or negative, this method fails and returns 0.

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

String get_string_from_ascii() const 

Converts ASCII/Latin-1 encoded array to String. Fast alternative to get_string_from_utf8() if the content is ASCII/Latin-1 only. Unlike the UTF-8 function this function maps every byte to a character in the array. Multibyte sequences will not be interpreted correctly. For parsing user input always use get_string_from_utf8(). This is the inverse of String.to_ascii_buffer().

---

String get_string_from_multibyte_char(encoding: String = "") const 

Converts system multibyte code page encoded array to String. If conversion fails, empty string is returned. This is the inverse of String.to_multibyte_char_buffer().

The values permitted for encoding are system dependent. If encoding is empty string, system default encoding is used.

- For Windows, see Code Page Identifiers [https://learn.microsoft.com/en-us/windows/win32/Intl/code-page-identifiers] .NET names.
- For macOS and Linux/BSD, see libiconv library documentation and iconv --list for a list of supported encodings.

---

String get_string_from_utf8() const 

Converts UTF-8 encoded array to String. Slower than get_string_from_ascii() but supports UTF-8 encoded data. Use this function if you are unsure about the source of the data. For user input this function should always be preferred. Returns empty string if source array is not valid UTF-8 string. This is the inverse of String.to_utf8_buffer().

---

String get_string_from_utf16() const 

Converts UTF-16 encoded array to String. If the BOM is missing, little-endianness is assumed. Returns empty string if source array is not valid UTF-16 string. This is the inverse of String.to_utf16_buffer().

---

String get_string_from_utf32() const 

Converts UTF-32 encoded array to String. Returns empty string if source array is not valid UTF-32 string. This is the inverse of String.to_utf32_buffer().

---

String get_string_from_wchar() const 

Converts wide character (wchar_t, UTF-16 on Windows, UTF-32 on other platforms) encoded array to String. Returns empty string if source array is not valid wide string. This is the inverse of String.to_wchar_buffer().

---

bool has(value: int) const 

Returns true if the array contains value.

---

bool has_encoded_var(byte_offset: int, allow_objects: bool = false) const 

Returns true if a valid Variant value can be decoded at the byte_offset. Returns false otherwise or when the value is Object-derived and allow_objects is false.

---

String hex_encode() const 

Returns a hexadecimal representation of this array as a String.

```
var array = PackedByteArray([11, 46, 255])
print(array.hex_encode()) # Prints "0b2eff"
```

```
byte[] array = [11, 46, 255];
GD.Print(array.HexEncode()); // Prints "0b2eff"
```

---

int insert(at_index: int, value: int) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: int) 

Appends an element at the end of the array.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: int, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

---

void set(index: int, value: int) 

Changes the byte at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedByteArray slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedByteArray, from begin (inclusive) to end (exclusive), as a new PackedByteArray.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

---

PackedColorArray to_color_array() const 

Returns a copy of the data converted to a PackedColorArray, where each block of 16 bytes has been converted to a Color variant.

Note: The size of the input array must be a multiple of 16 (size of four 32-bit float variables). The size of the new array will be byte_array.size() / 16. If the original data can't be converted to Color variants, the resulting data is undefined.

---

PackedFloat32Array to_float32_array() const 

Returns a copy of the data converted to a PackedFloat32Array, where each block of 4 bytes has been converted to a 32-bit float (C++ float).

The size of the input array must be a multiple of 4 (size of 32-bit float). The size of the new array will be byte_array.size() / 4.

If the original data can't be converted to 32-bit floats, the resulting data is undefined.

---

PackedFloat64Array to_float64_array() const 

Returns a copy of the data converted to a PackedFloat64Array, where each block of 8 bytes has been converted to a 64-bit float (C++ double, Godot float).

The size of the input array must be a multiple of 8 (size of 64-bit double). The size of the new array will be byte_array.size() / 8.

If the original data can't be converted to 64-bit floats, the resulting data is undefined.

---

PackedInt32Array to_int32_array() const 

Returns a copy of the data converted to a PackedInt32Array, where each block of 4 bytes has been converted to a signed 32-bit integer (C++ int32_t).

The size of the input array must be a multiple of 4 (size of 32-bit integer). The size of the new array will be byte_array.size() / 4.

If the original data can't be converted to signed 32-bit integers, the resulting data is undefined.

---

PackedInt64Array to_int64_array() const 

Returns a copy of the data converted to a PackedInt64Array, where each block of 8 bytes has been converted to a signed 64-bit integer (C++ int64_t, Godot int).

The size of the input array must be a multiple of 8 (size of 64-bit integer). The size of the new array will be byte_array.size() / 8.

If the original data can't be converted to signed 64-bit integers, the resulting data is undefined.

---

PackedVector2Array to_vector2_array() const 

Returns a copy of the data converted to a PackedVector2Array, where each block of 8 bytes or 16 bytes (32-bit or 64-bit) has been converted to a Vector2 variant.

Note: The size of the input array must be a multiple of 8 or 16 (depending on the build settings, see Vector2 for more details). The size of the new array will be byte_array.size() / (8 or 16). If the original data can't be converted to Vector2 variants, the resulting data is undefined.

---

PackedVector3Array to_vector3_array() const 

Returns a copy of the data converted to a PackedVector3Array, where each block of 12 or 24 bytes (32-bit or 64-bit) has been converted to a Vector3 variant.

Note: The size of the input array must be a multiple of 12 or 24 (depending on the build settings, see Vector3 for more details). The size of the new array will be byte_array.size() / (12 or 24). If the original data can't be converted to Vector3 variants, the resulting data is undefined.

---

PackedVector4Array to_vector4_array() const 

Returns a copy of the data converted to a PackedVector4Array, where each block of 16 or 32 bytes (32-bit or 64-bit) has been converted to a Vector4 variant.

Note: The size of the input array must be a multiple of 16 or 32 (depending on the build settings, see Vector4 for more details). The size of the new array will be byte_array.size() / (16 or 32). If the original data can't be converted to Vector4 variants, the resulting data is undefined.

---

## Operator Descriptions

bool operator !=(right: PackedByteArray) 

Returns true if contents of the arrays differ.

---

PackedByteArray operator +(right: PackedByteArray) 

Returns a new PackedByteArray with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedByteArray) 

Returns true if contents of both arrays are the same, i.e. they have all equal bytes at the corresponding indices.

---

int operator [](index: int) 

Returns the byte at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.

Note that the byte is returned as a 64-bit int.
# PackedColorArray

A packed array of Colors.

## Description

An array specifically designed to hold Color. Packs data tightly, so it saves memory for large array sizes.

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedColorArray versus Array[Color]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as Array.map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedColorArray | PackedColorArray()
PackedColorArray | PackedColorArray(from: PackedColorArray)
PackedColorArray | PackedColorArray(from: Array)

## Methods

bool | append(value: Color)
void | append_array(array: PackedColorArray)
int | bsearch(value: Color, before: bool = true) const
void | clear()
int | count(value: Color) const
PackedColorArray | duplicate() const
bool | erase(value: Color)
void | fill(value: Color)
int | find(value: Color, from: int = 0) const
Color | get(index: int) const
bool | has(value: Color) const
int | insert(at_index: int, value: Color)
bool | is_empty() const
bool | push_back(value: Color)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: Color, from: int = -1) const
void | set(index: int, value: Color)
int | size() const
PackedColorArray | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedColorArray)
PackedColorArray | operator +(right: PackedColorArray)
bool | operator ==(right: PackedColorArray)
Color | operator [](index: int)

---

## Constructor Descriptions

PackedColorArray PackedColorArray() 

Constructs an empty PackedColorArray.

---

PackedColorArray PackedColorArray(from: PackedColorArray)

Constructs a PackedColorArray as a copy of the given PackedColorArray.

---

PackedColorArray PackedColorArray(from: Array)

Constructs a new PackedColorArray. Optionally, you can pass in a generic Array that will be converted.

Note: When initializing a PackedColorArray with elements, it must be initialized with an Array of Color values:

```gdscript
var array = PackedColorArray([Color(0.1, 0.2, 0.3), Color(0.4, 0.5, 0.6)])
```

---

## Method Descriptions

bool append(value: Color) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedColorArray) 

Appends a PackedColorArray at the end of this array.

---

int bsearch(value: Color, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: Color) const 

Returns the number of times an element is in the array.

---

PackedColorArray duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: Color) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

---

void fill(value: Color) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: Color, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

---

Color get(index: int) const 

Returns the Color at the given index in the array. If index is out-of-bounds or negative, this method fails and returns Color(0, 0, 0, 1).

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: Color) const 

Returns true if the array contains value.

---

int insert(at_index: int, value: Color) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: Color) 

Appends a value to the array.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: Color, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

---

void set(index: int, value: Color) 

Changes the Color at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedColorArray slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedColorArray, from begin (inclusive) to end (exclusive), as a new PackedColorArray.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

---

PackedByteArray to_byte_array() const 

Returns a PackedByteArray with each color encoded as bytes.

---

## Operator Descriptions

bool operator !=(right: PackedColorArray) 

Returns true if contents of the arrays differ.

---

PackedColorArray operator +(right: PackedColorArray) 

Returns a new PackedColorArray with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedColorArray) 

Returns true if contents of both arrays are the same, i.e. they have all equal Colors at the corresponding indices.

---

Color operator [](index: int) 

Returns the Color at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.
# PackedFloat32Array

A packed array of 32-bit floating-point values.

## Description

An array specifically designed to hold 32-bit floating-point values (float). Packs data tightly, so it saves memory for large array sizes.

If you need to pack 64-bit floats tightly, see PackedFloat64Array.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedFloat32Array | PackedFloat32Array()
PackedFloat32Array | PackedFloat32Array(from: PackedFloat32Array)
PackedFloat32Array | PackedFloat32Array(from: Array)

## Methods

bool | append(value: float)
void | append_array(array: PackedFloat32Array)
int | bsearch(value: float, before: bool = true) const
void | clear()
int | count(value: float) const
PackedFloat32Array | duplicate() const
bool | erase(value: float)
void | fill(value: float)
int | find(value: float, from: int = 0) const
float | get(index: int) const
bool | has(value: float) const
int | insert(at_index: int, value: float)
bool | is_empty() const
bool | push_back(value: float)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: float, from: int = -1) const
void | set(index: int, value: float)
int | size() const
PackedFloat32Array | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedFloat32Array)
PackedFloat32Array | operator +(right: PackedFloat32Array)
bool | operator ==(right: PackedFloat32Array)
float | operator [](index: int)

---

## Constructor Descriptions

PackedFloat32Array PackedFloat32Array() 

Constructs an empty PackedFloat32Array.

---

PackedFloat32Array PackedFloat32Array(from: PackedFloat32Array)

Constructs a PackedFloat32Array as a copy of the given PackedFloat32Array.

---

PackedFloat32Array PackedFloat32Array(from: Array)

Constructs a new PackedFloat32Array. Optionally, you can pass in a generic Array that will be converted.

---

## Method Descriptions

bool append(value: float) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedFloat32Array) 

Appends a PackedFloat32Array at the end of this array.

---

int bsearch(value: float, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: float) const 

Returns the number of times an element is in the array.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedFloat32Array duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: float) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

void fill(value: float) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: float, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

float get(index: int) const 

Returns the 32-bit float at the given index in the array. If index is out-of-bounds or negative, this method fails and returns 0.0.

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: float) const 

Returns true if the array contains value.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

int insert(at_index: int, value: float) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: float) 

Appends an element at the end of the array.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: float, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

void set(index: int, value: float) 

Changes the float at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedFloat32Array slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedFloat32Array, from begin (inclusive) to end (exclusive), as a new PackedFloat32Array.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedByteArray to_byte_array() const 

Returns a copy of the data converted to a PackedByteArray, where each element has been encoded as 4 bytes.

The size of the new array will be float32_array.size() * 4.

---

## Operator Descriptions

bool operator !=(right: PackedFloat32Array) 

Returns true if contents of the arrays differ.

---

PackedFloat32Array operator +(right: PackedFloat32Array) 

Returns a new PackedFloat32Array with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedFloat32Array) 

Returns true if contents of both arrays are the same, i.e. they have all equal floats at the corresponding indices.

---

float operator [](index: int) 

Returns the float at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.

Note that float type is 64-bit, unlike the values stored in the array.
# PackedFloat64Array

A packed array of 64-bit floating-point values.

## Description

An array specifically designed to hold 64-bit floating-point values (double). Packs data tightly, so it saves memory for large array sizes.

If you only need to pack 32-bit floats tightly, see PackedFloat32Array for a more memory-friendly alternative.

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedFloat64Array versus Array[float]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as Array.map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedFloat64Array | PackedFloat64Array()
PackedFloat64Array | PackedFloat64Array(from: PackedFloat64Array)
PackedFloat64Array | PackedFloat64Array(from: Array)

## Methods

bool | append(value: float)
void | append_array(array: PackedFloat64Array)
int | bsearch(value: float, before: bool = true) const
void | clear()
int | count(value: float) const
PackedFloat64Array | duplicate() const
bool | erase(value: float)
void | fill(value: float)
int | find(value: float, from: int = 0) const
float | get(index: int) const
bool | has(value: float) const
int | insert(at_index: int, value: float)
bool | is_empty() const
bool | push_back(value: float)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: float, from: int = -1) const
void | set(index: int, value: float)
int | size() const
PackedFloat64Array | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedFloat64Array)
PackedFloat64Array | operator +(right: PackedFloat64Array)
bool | operator ==(right: PackedFloat64Array)
float | operator [](index: int)

---

## Constructor Descriptions

PackedFloat64Array PackedFloat64Array() 

Constructs an empty PackedFloat64Array.

---

PackedFloat64Array PackedFloat64Array(from: PackedFloat64Array)

Constructs a PackedFloat64Array as a copy of the given PackedFloat64Array.

---

PackedFloat64Array PackedFloat64Array(from: Array)

Constructs a new PackedFloat64Array. Optionally, you can pass in a generic Array that will be converted.

---

## Method Descriptions

bool append(value: float) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedFloat64Array) 

Appends a PackedFloat64Array at the end of this array.

---

int bsearch(value: float, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: float) const 

Returns the number of times an element is in the array.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedFloat64Array duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: float) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

void fill(value: float) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: float, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

float get(index: int) const 

Returns the 64-bit float at the given index in the array. If index is out-of-bounds or negative, this method fails and returns 0.0.

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: float) const 

Returns true if the array contains value.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

int insert(at_index: int, value: float) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: float) 

Appends an element at the end of the array.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: float, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

void set(index: int, value: float) 

Changes the float at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedFloat64Array slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedFloat64Array, from begin (inclusive) to end (exclusive), as a new PackedFloat64Array.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

Note: @GDScript.NAN doesn't behave the same as other numbers. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedByteArray to_byte_array() const 

Returns a copy of the data converted to a PackedByteArray, where each element has been encoded as 8 bytes.

The size of the new array will be float64_array.size() * 8.

---

## Operator Descriptions

bool operator !=(right: PackedFloat64Array) 

Returns true if contents of the arrays differ.

---

PackedFloat64Array operator +(right: PackedFloat64Array) 

Returns a new PackedFloat64Array with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedFloat64Array) 

Returns true if contents of both arrays are the same, i.e. they have all equal doubles at the corresponding indices.

---

float operator [](index: int) 

Returns the float at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.
# PackedInt32Array

A packed array of 32-bit integers.

## Description

An array specifically designed to hold 32-bit integer values. Packs data tightly, so it saves memory for large array sizes.

Note: This type stores signed 32-bit integers, which means it can take values in the interval [-2^31, 2^31 - 1], i.e. [-2147483648, 2147483647]. Exceeding those bounds will wrap around. In comparison, int uses signed 64-bit integers which can hold much larger values. If you need to pack 64-bit integers tightly, see PackedInt64Array.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedInt32Array | PackedInt32Array()
PackedInt32Array | PackedInt32Array(from: PackedInt32Array)
PackedInt32Array | PackedInt32Array(from: Array)

## Methods

bool | append(value: int)
void | append_array(array: PackedInt32Array)
int | bsearch(value: int, before: bool = true) const
void | clear()
int | count(value: int) const
PackedInt32Array | duplicate() const
bool | erase(value: int)
void | fill(value: int)
int | find(value: int, from: int = 0) const
int | get(index: int) const
bool | has(value: int) const
int | insert(at_index: int, value: int)
bool | is_empty() const
bool | push_back(value: int)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: int, from: int = -1) const
void | set(index: int, value: int)
int | size() const
PackedInt32Array | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedInt32Array)
PackedInt32Array | operator +(right: PackedInt32Array)
bool | operator ==(right: PackedInt32Array)
int | operator [](index: int)

---

## Constructor Descriptions

PackedInt32Array PackedInt32Array() 

Constructs an empty PackedInt32Array.

---

PackedInt32Array PackedInt32Array(from: PackedInt32Array)

Constructs a PackedInt32Array as a copy of the given PackedInt32Array.

---

PackedInt32Array PackedInt32Array(from: Array)

Constructs a new PackedInt32Array. Optionally, you can pass in a generic Array that will be converted.

---

## Method Descriptions

bool append(value: int) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedInt32Array) 

Appends a PackedInt32Array at the end of this array.

---

int bsearch(value: int, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: int) const 

Returns the number of times an element is in the array.

---

PackedInt32Array duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: int) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

---

void fill(value: int) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: int, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

---

int get(index: int) const 

Returns the 32-bit integer at the given index in the array. If index is out-of-bounds or negative, this method fails and returns 0.

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: int) const 

Returns true if the array contains value.

---

int insert(at_index: int, value: int) 

Inserts a new integer at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: int) 

Appends a value to the array.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: int, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

---

void set(index: int, value: int) 

Changes the integer at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedInt32Array slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedInt32Array, from begin (inclusive) to end (exclusive), as a new PackedInt32Array.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

---

PackedByteArray to_byte_array() const 

Returns a copy of the data converted to a PackedByteArray, where each element has been encoded as 4 bytes.

The size of the new array will be int32_array.size() * 4.

---

## Operator Descriptions

bool operator !=(right: PackedInt32Array) 

Returns true if contents of the arrays differ.

---

PackedInt32Array operator +(right: PackedInt32Array) 

Returns a new PackedInt32Array with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedInt32Array) 

Returns true if contents of both arrays are the same, i.e. they have all equal ints at the corresponding indices.

---

int operator [](index: int) 

Returns the int at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.

Note that int type is 64-bit, unlike the values stored in the array.
# PackedInt64Array

A packed array of 64-bit integers.

## Description

An array specifically designed to hold 64-bit integer values. Packs data tightly, so it saves memory for large array sizes.

Note: This type stores signed 64-bit integers, which means it can take values in the interval [-2^63, 2^63 - 1], i.e. [-9223372036854775808, 9223372036854775807]. Exceeding those bounds will wrap around. If you only need to pack 32-bit integers tightly, see PackedInt32Array for a more memory-friendly alternative.

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedInt64Array versus Array[int]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as Array.map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedInt64Array | PackedInt64Array()
PackedInt64Array | PackedInt64Array(from: PackedInt64Array)
PackedInt64Array | PackedInt64Array(from: Array)

## Methods

bool | append(value: int)
void | append_array(array: PackedInt64Array)
int | bsearch(value: int, before: bool = true) const
void | clear()
int | count(value: int) const
PackedInt64Array | duplicate() const
bool | erase(value: int)
void | fill(value: int)
int | find(value: int, from: int = 0) const
int | get(index: int) const
bool | has(value: int) const
int | insert(at_index: int, value: int)
bool | is_empty() const
bool | push_back(value: int)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: int, from: int = -1) const
void | set(index: int, value: int)
int | size() const
PackedInt64Array | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedInt64Array)
PackedInt64Array | operator +(right: PackedInt64Array)
bool | operator ==(right: PackedInt64Array)
int | operator [](index: int)

---

## Constructor Descriptions

PackedInt64Array PackedInt64Array() 

Constructs an empty PackedInt64Array.

---

PackedInt64Array PackedInt64Array(from: PackedInt64Array)

Constructs a PackedInt64Array as a copy of the given PackedInt64Array.

---

PackedInt64Array PackedInt64Array(from: Array)

Constructs a new PackedInt64Array. Optionally, you can pass in a generic Array that will be converted.

---

## Method Descriptions

bool append(value: int) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedInt64Array) 

Appends a PackedInt64Array at the end of this array.

---

int bsearch(value: int, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: int) const 

Returns the number of times an element is in the array.

---

PackedInt64Array duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: int) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

---

void fill(value: int) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: int, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

---

int get(index: int) const 

Returns the 64-bit integer at the given index in the array. If index is out-of-bounds or negative, this method fails and returns 0.

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: int) const 

Returns true if the array contains value.

---

int insert(at_index: int, value: int) 

Inserts a new integer at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: int) 

Appends a value to the array.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: int, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

---

void set(index: int, value: int) 

Changes the integer at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedInt64Array slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedInt64Array, from begin (inclusive) to end (exclusive), as a new PackedInt64Array.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

---

PackedByteArray to_byte_array() const 

Returns a copy of the data converted to a PackedByteArray, where each element has been encoded as 8 bytes.

The size of the new array will be int64_array.size() * 8.

---

## Operator Descriptions

bool operator !=(right: PackedInt64Array) 

Returns true if contents of the arrays differ.

---

PackedInt64Array operator +(right: PackedInt64Array) 

Returns a new PackedInt64Array with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedInt64Array) 

Returns true if contents of both arrays are the same, i.e. they have all equal ints at the corresponding indices.

---

int operator [](index: int) 

Returns the int at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.
# PackedStringArray

A packed array of Strings.

## Description

An array specifically designed to hold Strings. Packs data tightly, so it saves memory for large array sizes.

If you want to join the strings in the array, use String.join().

```gdscript
var string_array = PackedStringArray(["hello", "world"])
var string = " ".join(string_array)
print(string) # "hello world"
```

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedStringArray versus Array[String]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as Array.map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Operating System Testing Demo [https://godotengine.org/asset-library/asset/2789]

## Constructors

PackedStringArray | PackedStringArray()
PackedStringArray | PackedStringArray(from: PackedStringArray)
PackedStringArray | PackedStringArray(from: Array)

## Methods

bool | append(value: String)
void | append_array(array: PackedStringArray)
int | bsearch(value: String, before: bool = true) const
void | clear()
int | count(value: String) const
PackedStringArray | duplicate() const
bool | erase(value: String)
void | fill(value: String)
int | find(value: String, from: int = 0) const
String | get(index: int) const
bool | has(value: String) const
int | insert(at_index: int, value: String)
bool | is_empty() const
bool | push_back(value: String)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: String, from: int = -1) const
void | set(index: int, value: String)
int | size() const
PackedStringArray | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedStringArray)
PackedStringArray | operator +(right: PackedStringArray)
bool | operator ==(right: PackedStringArray)
String | operator [](index: int)

---

## Constructor Descriptions

PackedStringArray PackedStringArray() 

Constructs an empty PackedStringArray.

---

PackedStringArray PackedStringArray(from: PackedStringArray)

Constructs a PackedStringArray as a copy of the given PackedStringArray.

---

PackedStringArray PackedStringArray(from: Array)

Constructs a new PackedStringArray. Optionally, you can pass in a generic Array that will be converted.

---

## Method Descriptions

bool append(value: String) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedStringArray) 

Appends a PackedStringArray at the end of this array.

---

int bsearch(value: String, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: String) const 

Returns the number of times an element is in the array.

---

PackedStringArray duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: String) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

---

void fill(value: String) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: String, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

---

String get(index: int) const 

Returns the String at the given index in the array. If index is out-of-bounds or negative, this method fails and returns an empty string.

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: String) const 

Returns true if the array contains value.

---

int insert(at_index: int, value: String) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: String) 

Appends a string element at end of the array.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: String, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

---

void set(index: int, value: String) 

Changes the String at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedStringArray slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedStringArray, from begin (inclusive) to end (exclusive), as a new PackedStringArray.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

---

PackedByteArray to_byte_array() const 

Returns a PackedByteArray with each string encoded as UTF-8. Strings are null terminated.

---

## Operator Descriptions

bool operator !=(right: PackedStringArray) 

Returns true if contents of the arrays differ.

---

PackedStringArray operator +(right: PackedStringArray) 

Returns a new PackedStringArray with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedStringArray) 

Returns true if contents of both arrays are the same, i.e. they have all equal Strings at the corresponding indices.

---

String operator [](index: int) 

Returns the String at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.
# PackedVector2Array

A packed array of Vector2s.

## Description

An array specifically designed to hold Vector2. Packs data tightly, so it saves memory for large array sizes.

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedVector2Array versus Array[Vector2]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as Array.map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Grid-based Navigation with AStarGrid2D Demo [https://godotengine.org/asset-library/asset/2723]

## Constructors

PackedVector2Array | PackedVector2Array()
PackedVector2Array | PackedVector2Array(from: PackedVector2Array)
PackedVector2Array | PackedVector2Array(from: Array)

## Methods

bool | append(value: Vector2)
void | append_array(array: PackedVector2Array)
int | bsearch(value: Vector2, before: bool = true) const
void | clear()
int | count(value: Vector2) const
PackedVector2Array | duplicate() const
bool | erase(value: Vector2)
void | fill(value: Vector2)
int | find(value: Vector2, from: int = 0) const
Vector2 | get(index: int) const
bool | has(value: Vector2) const
int | insert(at_index: int, value: Vector2)
bool | is_empty() const
bool | push_back(value: Vector2)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: Vector2, from: int = -1) const
void | set(index: int, value: Vector2)
int | size() const
PackedVector2Array | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedVector2Array)
PackedVector2Array | operator *(right: Transform2D)
PackedVector2Array | operator +(right: PackedVector2Array)
bool | operator ==(right: PackedVector2Array)
Vector2 | operator [](index: int)

---

## Constructor Descriptions

PackedVector2Array PackedVector2Array() 

Constructs an empty PackedVector2Array.

---

PackedVector2Array PackedVector2Array(from: PackedVector2Array)

Constructs a PackedVector2Array as a copy of the given PackedVector2Array.

---

PackedVector2Array PackedVector2Array(from: Array)

Constructs a new PackedVector2Array. Optionally, you can pass in a generic Array that will be converted.

Note: When initializing a PackedVector2Array with elements, it must be initialized with an Array of Vector2 values:

```gdscript
var array = PackedVector2Array([Vector2(12, 34), Vector2(56, 78)])
```

---

## Method Descriptions

bool append(value: Vector2) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedVector2Array) 

Appends a PackedVector2Array at the end of this array.

---

int bsearch(value: Vector2, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: Vector2) const 

Returns the number of times an element is in the array.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedVector2Array duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: Vector2) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void fill(value: Vector2) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: Vector2, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

Vector2 get(index: int) const 

Returns the Vector2 at the given index in the array. If index is out-of-bounds or negative, this method fails and returns Vector2(0, 0).

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: Vector2) const 

Returns true if the array contains value.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

int insert(at_index: int, value: Vector2) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: Vector2) 

Inserts a Vector2 at the end.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: Vector2, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void set(index: int, value: Vector2) 

Changes the Vector2 at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedVector2Array slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedVector2Array, from begin (inclusive) to end (exclusive), as a new PackedVector2Array.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedByteArray to_byte_array() const 

Returns a PackedByteArray with each vector encoded as bytes.

---

## Operator Descriptions

bool operator !=(right: PackedVector2Array) 

Returns true if contents of the arrays differ.

---

PackedVector2Array operator *(right: Transform2D) 

Returns a new PackedVector2Array with all vectors in this array inversely transformed (multiplied) by the given Transform2D transformation matrix, under the assumption that the transformation basis is orthonormal (i.e. rotation/reflection is fine, scaling/skew is not).

array * transform is equivalent to transform.inverse() * array. See Transform2D.inverse().

For transforming by inverse of an affine transformation (e.g. with scaling) transform.affine_inverse() * array can be used instead. See Transform2D.affine_inverse().

---

PackedVector2Array operator +(right: PackedVector2Array) 

Returns a new PackedVector2Array with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedVector2Array) 

Returns true if contents of both arrays are the same, i.e. they have all equal Vector2s at the corresponding indices.

---

Vector2 operator [](index: int) 

Returns the Vector2 at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.
# PackedVector3Array

A packed array of Vector3s.

## Description

An array specifically designed to hold Vector3. Packs data tightly, so it saves memory for large array sizes.

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedVector3Array versus Array[Vector3]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as Array.map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedVector3Array | PackedVector3Array()
PackedVector3Array | PackedVector3Array(from: PackedVector3Array)
PackedVector3Array | PackedVector3Array(from: Array)

## Methods

bool | append(value: Vector3)
void | append_array(array: PackedVector3Array)
int | bsearch(value: Vector3, before: bool = true) const
void | clear()
int | count(value: Vector3) const
PackedVector3Array | duplicate() const
bool | erase(value: Vector3)
void | fill(value: Vector3)
int | find(value: Vector3, from: int = 0) const
Vector3 | get(index: int) const
bool | has(value: Vector3) const
int | insert(at_index: int, value: Vector3)
bool | is_empty() const
bool | push_back(value: Vector3)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: Vector3, from: int = -1) const
void | set(index: int, value: Vector3)
int | size() const
PackedVector3Array | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedVector3Array)
PackedVector3Array | operator *(right: Transform3D)
PackedVector3Array | operator +(right: PackedVector3Array)
bool | operator ==(right: PackedVector3Array)
Vector3 | operator [](index: int)

---

## Constructor Descriptions

PackedVector3Array PackedVector3Array() 

Constructs an empty PackedVector3Array.

---

PackedVector3Array PackedVector3Array(from: PackedVector3Array)

Constructs a PackedVector3Array as a copy of the given PackedVector3Array.

---

PackedVector3Array PackedVector3Array(from: Array)

Constructs a new PackedVector3Array. Optionally, you can pass in a generic Array that will be converted.

Note: When initializing a PackedVector3Array with elements, it must be initialized with an Array of Vector3 values:

```gdscript
var array = PackedVector3Array([Vector3(12, 34, 56), Vector3(78, 90, 12)])
```

---

## Method Descriptions

bool append(value: Vector3) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedVector3Array) 

Appends a PackedVector3Array at the end of this array.

---

int bsearch(value: Vector3, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: Vector3) const 

Returns the number of times an element is in the array.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedVector3Array duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: Vector3) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void fill(value: Vector3) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: Vector3, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

Vector3 get(index: int) const 

Returns the Vector3 at the given index in the array. If index is out-of-bounds or negative, this method fails and returns Vector3(0, 0, 0).

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: Vector3) const 

Returns true if the array contains value.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

int insert(at_index: int, value: Vector3) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: Vector3) 

Inserts a Vector3 at the end.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: Vector3, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void set(index: int, value: Vector3) 

Changes the Vector3 at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedVector3Array slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedVector3Array, from begin (inclusive) to end (exclusive), as a new PackedVector3Array.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedByteArray to_byte_array() const 

Returns a PackedByteArray with each vector encoded as bytes.

---

## Operator Descriptions

bool operator !=(right: PackedVector3Array) 

Returns true if contents of the arrays differ.

---

PackedVector3Array operator *(right: Transform3D) 

Returns a new PackedVector3Array with all vectors in this array inversely transformed (multiplied) by the given Transform3D transformation matrix, under the assumption that the transformation basis is orthonormal (i.e. rotation/reflection is fine, scaling/skew is not).

array * transform is equivalent to transform.inverse() * array. See Transform3D.inverse().

For transforming by inverse of an affine transformation (e.g. with scaling) transform.affine_inverse() * array can be used instead. See Transform3D.affine_inverse().

---

PackedVector3Array operator +(right: PackedVector3Array) 

Returns a new PackedVector3Array with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedVector3Array) 

Returns true if contents of both arrays are the same, i.e. they have all equal Vector3s at the corresponding indices.

---

Vector3 operator [](index: int) 

Returns the Vector3 at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.
# PackedVector4Array

A packed array of Vector4s.

## Description

An array specifically designed to hold Vector4. Packs data tightly, so it saves memory for large array sizes.

Differences between packed arrays, typed arrays, and untyped arrays: Packed arrays are generally faster to iterate on and modify compared to a typed array of the same type (e.g. PackedVector4Array versus Array[Vector4]). Also, packed arrays consume less memory. As a downside, packed arrays are less flexible as they don't offer as many convenience methods such as Array.map(). Typed arrays are in turn faster to iterate on and modify than untyped arrays.

Note: Packed arrays are always passed by reference. To get a copy of an array that can be modified independently of the original array, use duplicate(). This is not the case for built-in properties and methods. In these cases the returned packed array is a copy, and changing it will not affect the original value. To update a built-in property of this type, modify the returned array and then assign it to the property again.

Note: In a boolean context, a packed array will evaluate to false if it's empty. Otherwise, a packed array will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

PackedVector4Array | PackedVector4Array()
PackedVector4Array | PackedVector4Array(from: PackedVector4Array)
PackedVector4Array | PackedVector4Array(from: Array)

## Methods

bool | append(value: Vector4)
void | append_array(array: PackedVector4Array)
int | bsearch(value: Vector4, before: bool = true) const
void | clear()
int | count(value: Vector4) const
PackedVector4Array | duplicate() const
bool | erase(value: Vector4)
void | fill(value: Vector4)
int | find(value: Vector4, from: int = 0) const
Vector4 | get(index: int) const
bool | has(value: Vector4) const
int | insert(at_index: int, value: Vector4)
bool | is_empty() const
bool | push_back(value: Vector4)
void | remove_at(index: int)
int | resize(new_size: int)
void | reverse()
int | rfind(value: Vector4, from: int = -1) const
void | set(index: int, value: Vector4)
int | size() const
PackedVector4Array | slice(begin: int, end: int = 2147483647) const
void | sort()
PackedByteArray | to_byte_array() const

## Operators

bool | operator !=(right: PackedVector4Array)
PackedVector4Array | operator +(right: PackedVector4Array)
bool | operator ==(right: PackedVector4Array)
Vector4 | operator [](index: int)

---

## Constructor Descriptions

PackedVector4Array PackedVector4Array() 

Constructs an empty PackedVector4Array.

---

PackedVector4Array PackedVector4Array(from: PackedVector4Array)

Constructs a PackedVector4Array as a copy of the given PackedVector4Array.

---

PackedVector4Array PackedVector4Array(from: Array)

Constructs a new PackedVector4Array. Optionally, you can pass in a generic Array that will be converted.

Note: When initializing a PackedVector4Array with elements, it must be initialized with an Array of Vector4 values:

```gdscript
var array = PackedVector4Array([Vector4(12, 34, 56, 78), Vector4(90, 12, 34, 56)])
```

---

## Method Descriptions

bool append(value: Vector4) 

Appends an element at the end of the array (alias of push_back()).

---

void append_array(array: PackedVector4Array) 

Appends a PackedVector4Array at the end of this array.

---

int bsearch(value: Vector4, before: bool = true) const 

Finds the index of an existing value (or the insertion index that maintains sorting order, if the value is not yet present in the array) using binary search. Optionally, a before specifier can be passed. If false, the returned index comes after all existing entries of the value in the array.

Note: Calling bsearch() on an unsorted array results in unexpected behavior.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void clear() 

Clears the array. This is equivalent to using resize() with a size of 0.

---

int count(value: Vector4) const 

Returns the number of times an element is in the array.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedVector4Array duplicate() const 

Creates a copy of the array, and returns it.

---

bool erase(value: Vector4) 

Removes the first occurrence of a value from the array and returns true. If the value does not exist in the array, nothing happens and false is returned. To remove an element by index, use remove_at() instead.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void fill(value: Vector4) 

Assigns the given value to all elements in the array. This can typically be used together with resize() to create an array with a given size and initialized elements.

---

int find(value: Vector4, from: int = 0) const 

Searches the array for a value and returns its index or -1 if not found. Optionally, the initial search index can be passed.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

Vector4 get(index: int) const 

Returns the Vector4 at the given index in the array. If index is out-of-bounds or negative, this method fails and returns Vector4(0, 0, 0, 0).

This method is similar (but not identical) to the [] operator. Most notably, when this method fails, it doesn't pause project execution if run from the editor.

---

bool has(value: Vector4) const 

Returns true if the array contains value.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

int insert(at_index: int, value: Vector4) 

Inserts a new element at a given position in the array. The position must be valid, or at the end of the array (idx == size()).

---

bool is_empty() const 

Returns true if the array is empty.

---

bool push_back(value: Vector4) 

Inserts a Vector4 at the end.

---

void remove_at(index: int) 

Removes an element from the array by index.

---

int resize(new_size: int) 

Sets the size of the array. If the array is grown, reserves elements at the end of the array. If the array is shrunk, truncates the array to the new size. Calling resize() once and assigning the new values is faster than adding new elements one by one.

Returns @GlobalScope.OK on success, or one of the following Error constants if this method fails: @GlobalScope.ERR_INVALID_PARAMETER if the size is negative, or @GlobalScope.ERR_OUT_OF_MEMORY if allocations fail. Use size() to find the actual size of the array after resize.

---

void reverse() 

Reverses the order of the elements in the array.

---

int rfind(value: Vector4, from: int = -1) const 

Searches the array in reverse order. Optionally, a start search index can be passed. If negative, the start index is considered relative to the end of the array.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

void set(index: int, value: Vector4) 

Changes the Vector4 at the given index.

---

int size() const 

Returns the number of elements in the array.

---

PackedVector4Array slice(begin: int, end: int = 2147483647) const 

Returns the slice of the PackedVector4Array, from begin (inclusive) to end (exclusive), as a new PackedVector4Array.

The absolute value of begin and end will be clamped to the array size, so the default value for end makes it slice to the size of the array by default (i.e. arr.slice(1) is a shorthand for arr.slice(1, arr.size())).

If either begin or end are negative, they will be relative to the end of the array (i.e. arr.slice(0, -2) is a shorthand for arr.slice(0, arr.size() - 2)).

---

void sort() 

Sorts the elements of the array in ascending order.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this method may not be accurate if NaNs are included.

---

PackedByteArray to_byte_array() const 

Returns a PackedByteArray with each vector encoded as bytes.

---

## Operator Descriptions

bool operator !=(right: PackedVector4Array) 

Returns true if contents of the arrays differ.

---

PackedVector4Array operator +(right: PackedVector4Array) 

Returns a new PackedVector4Array with contents of right added at the end of this array. For better performance, consider using append_array() instead.

---

bool operator ==(right: PackedVector4Array) 

Returns true if contents of both arrays are the same, i.e. they have all equal Vector4s at the corresponding indices.

---

Vector4 operator [](index: int) 

Returns the Vector4 at index index. Negative indices can be used to access the elements starting from the end. Using index out of array's bounds will result in an error.
# Plane

A plane in Hessian normal form.

## Description

Represents a normalized plane equation. normal is the normal of the plane (a, b, c normalized), and d is the distance from the origin to the plane (in the direction of "normal"). "Over" or "Above" the plane is considered the side of the plane towards where the normal is pointing.

Note: In a boolean context, a plane will evaluate to false if all its components equal 0. Otherwise, a plane will always evaluate to true.

## Tutorials

- Math documentation index

## Properties

float | d | 0.0
Vector3 | normal | Vector3(0, 0, 0)
float | x | 0.0
float | y | 0.0
float | z | 0.0

## Constructors

Plane | Plane()
Plane | Plane(from: Plane)
Plane | Plane(a: float, b: float, c: float, d: float)
Plane | Plane(normal: Vector3)
Plane | Plane(normal: Vector3, d: float)
Plane | Plane(normal: Vector3, point: Vector3)
Plane | Plane(point1: Vector3, point2: Vector3, point3: Vector3)

## Methods

float | distance_to(point: Vector3) const
Vector3 | get_center() const
bool | has_point(point: Vector3, tolerance: float = 1e-05) const
Variant | intersect_3(b: Plane, c: Plane) const
Variant | intersects_ray(from: Vector3, dir: Vector3) const
Variant | intersects_segment(from: Vector3, to: Vector3) const
bool | is_equal_approx(to_plane: Plane) const
bool | is_finite() const
bool | is_point_over(point: Vector3) const
Plane | normalized() const
Vector3 | project(point: Vector3) const

## Operators

bool | operator !=(right: Plane)
Plane | operator *(right: Transform3D)
bool | operator ==(right: Plane)
Plane | operator unary+()
Plane | operator unary-()

---

## Constants

PLANE_YZ = Plane(1, 0, 0, 0) 

A plane that extends in the Y and Z axes (normal vector points +X).

PLANE_XZ = Plane(0, 1, 0, 0) 

A plane that extends in the X and Z axes (normal vector points +Y).

PLANE_XY = Plane(0, 0, 1, 0) 

A plane that extends in the X and Y axes (normal vector points +Z).

---

## Property Descriptions

float d = 0.0 

The distance from the origin to the plane, expressed in terms of normal (according to its direction and magnitude). Actual absolute distance from the origin to the plane can be calculated as abs(d) / normal.length() (if normal has zero length then this Plane does not represent a valid plane).

In the scalar equation of the plane ax + by + cz = d, this is d, while the (a, b, c) coordinates are represented by the normal property.

---

Vector3 normal = Vector3(0, 0, 0) 

The normal of the plane, typically a unit vector. Shouldn't be a zero vector as Plane with such normal does not represent a valid plane.

In the scalar equation of the plane ax + by + cz = d, this is the vector (a, b, c), where d is the d property.

---

float x = 0.0 

The X component of the plane's normal vector.

---

float y = 0.0 

The Y component of the plane's normal vector.

---

float z = 0.0 

The Z component of the plane's normal vector.

---

## Constructor Descriptions

Plane Plane() 

Constructs a default-initialized Plane with all components set to 0.

---

Plane Plane(from: Plane)

Constructs a Plane as a copy of the given Plane.

---

Plane Plane(a: float, b: float, c: float, d: float)

Creates a plane from the four parameters. The three components of the resulting plane's normal are a, b and c, and the plane has a distance of d from the origin.

---

Plane Plane(normal: Vector3)

Creates a plane from the normal vector. The plane will intersect the origin.

The normal of the plane must be a unit vector.

---

Plane Plane(normal: Vector3, d: float)

Creates a plane from the normal vector and the plane's distance from the origin.

The normal of the plane must be a unit vector.

---

Plane Plane(normal: Vector3, point: Vector3)

Creates a plane from the normal vector and a point on the plane.

The normal of the plane must be a unit vector.

---

Plane Plane(point1: Vector3, point2: Vector3, point3: Vector3)

Creates a plane from the three points, given in clockwise order.

---

## Method Descriptions

float distance_to(point: Vector3) const 

Returns the shortest distance from the plane to the position point. If the point is above the plane, the distance will be positive. If below, the distance will be negative.

---

Vector3 get_center() const 

Returns the center of the plane.

---

bool has_point(point: Vector3, tolerance: float = 1e-05) const 

Returns true if point is inside the plane. Comparison uses a custom minimum tolerance threshold.

---

Variant intersect_3(b: Plane, c: Plane) const 

Returns the intersection point of the three planes b, c and this plane. If no intersection is found, null is returned.

---

Variant intersects_ray(from: Vector3, dir: Vector3) const 

Returns the intersection point of a ray consisting of the position from and the direction normal dir with this plane. If no intersection is found, null is returned.

---

Variant intersects_segment(from: Vector3, to: Vector3) const 

Returns the intersection point of a segment from position from to position to with this plane. If no intersection is found, null is returned.

---

bool is_equal_approx(to_plane: Plane) const 

Returns true if this plane and to_plane are approximately equal, by running @GlobalScope.is_equal_approx() on each component.

---

bool is_finite() const 

Returns true if this plane is finite, by calling @GlobalScope.is_finite() on each component.

---

bool is_point_over(point: Vector3) const 

Returns true if point is located above the plane.

---

Plane normalized() const 

Returns a copy of the plane, with normalized normal (so it's a unit vector). Returns Plane(0, 0, 0, 0) if normal can't be normalized (it has zero length).

---

Vector3 project(point: Vector3) const 

Returns the orthogonal projection of point into a point in the plane.

---

## Operator Descriptions

bool operator !=(right: Plane) 

Returns true if the planes are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Plane operator *(right: Transform3D) 

Inversely transforms (multiplies) the Plane by the given Transform3D transformation matrix.

plane * transform is equivalent to transform.affine_inverse() * plane. See Transform3D.affine_inverse().

---

bool operator ==(right: Plane) 

Returns true if the planes are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Plane operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Plane operator unary-() 

Returns the negative value of the Plane. This is the same as writing Plane(-p.normal, -p.d). This operation flips the direction of the normal vector and also flips the distance value, resulting in a Plane that is in the same place, but facing the opposite direction.
# Projection

A 4×4 matrix for 3D projective transformations.

## Description

A 4×4 matrix used for 3D projective transformations. It can represent transformations such as translation, rotation, scaling, shearing, and perspective division. It consists of four Vector4 columns.

For purely linear transformations (translation, rotation, and scale), it is recommended to use Transform3D, as it is more performant and requires less memory.

Used internally as Camera3D's projection matrix.

Note: In a boolean context, a projection will evaluate to false if it's equal to IDENTITY. Otherwise, a projection will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Properties

Vector4 | w | Vector4(0, 0, 0, 1)
Vector4 | x | Vector4(1, 0, 0, 0)
Vector4 | y | Vector4(0, 1, 0, 0)
Vector4 | z | Vector4(0, 0, 1, 0)

## Constructors

Projection | Projection()
Projection | Projection(from: Projection)
Projection | Projection(from: Transform3D)
Projection | Projection(x_axis: Vector4, y_axis: Vector4, z_axis: Vector4, w_axis: Vector4)

## Methods

Projection | create_depth_correction(flip_y: bool) static
Projection | create_fit_aabb(aabb: AABB) static
Projection | create_for_hmd(eye: int, aspect: float, intraocular_dist: float, display_width: float, display_to_lens: float, oversample: float, z_near: float, z_far: float) static
Projection | create_frustum(left: float, right: float, bottom: float, top: float, z_near: float, z_far: float) static
Projection | create_frustum_aspect(size: float, aspect: float, offset: Vector2, z_near: float, z_far: float, flip_fov: bool = false) static
Projection | create_light_atlas_rect(rect: Rect2) static
Projection | create_orthogonal(left: float, right: float, bottom: float, top: float, z_near: float, z_far: float) static
Projection | create_orthogonal_aspect(size: float, aspect: float, z_near: float, z_far: float, flip_fov: bool = false) static
Projection | create_perspective(fovy: float, aspect: float, z_near: float, z_far: float, flip_fov: bool = false) static
Projection | create_perspective_hmd(fovy: float, aspect: float, z_near: float, z_far: float, flip_fov: bool, eye: int, intraocular_dist: float, convergence_dist: float) static
float | determinant() const
Projection | flipped_y() const
float | get_aspect() const
Vector2 | get_far_plane_half_extents() const
float | get_fov() const
float | get_fovy(fovx: float, aspect: float) static
float | get_lod_multiplier() const
int | get_pixels_per_meter(for_pixel_width: int) const
Plane | get_projection_plane(plane: int) const
Vector2 | get_viewport_half_extents() const
float | get_z_far() const
float | get_z_near() const
Projection | inverse() const
bool | is_orthogonal() const
Projection | jitter_offseted(offset: Vector2) const
Projection | perspective_znear_adjusted(new_znear: float) const

## Operators

bool | operator !=(right: Projection)
Projection | operator *(right: Projection)
Vector4 | operator *(right: Vector4)
bool | operator ==(right: Projection)
Vector4 | operator [](index: int)

---

## Enumerations

enum Planes
Planes PLANE_NEAR = 0

The index value of the projection's near clipping plane.

Planes PLANE_FAR = 1

The index value of the projection's far clipping plane.

Planes PLANE_LEFT = 2

The index value of the projection's left clipping plane.

Planes PLANE_TOP = 3

The index value of the projection's top clipping plane.

Planes PLANE_RIGHT = 4

The index value of the projection's right clipping plane.

Planes PLANE_BOTTOM = 5

The index value of the projection bottom clipping plane.

---

## Constants

IDENTITY = Projection(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1) 

A Projection with no transformation defined. When applied to other data structures, no transformation is performed.

ZERO = Projection(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) 

A Projection with all values initialized to 0. When applied to other data structures, they will be zeroed.

---

## Property Descriptions

Vector4 w = Vector4(0, 0, 0, 1) 

The projection matrix's W vector (column 3). Equivalent to array index 3.

---

Vector4 x = Vector4(1, 0, 0, 0) 

The projection matrix's X vector (column 0). Equivalent to array index 0.

---

Vector4 y = Vector4(0, 1, 0, 0) 

The projection matrix's Y vector (column 1). Equivalent to array index 1.

---

Vector4 z = Vector4(0, 0, 1, 0) 

The projection matrix's Z vector (column 2). Equivalent to array index 2.

---

## Constructor Descriptions

Projection Projection() 

Constructs a default-initialized Projection identical to IDENTITY.

Note: In C#, this constructs a Projection identical to ZERO.

---

Projection Projection(from: Projection)

Constructs a Projection as a copy of the given Projection.

---

Projection Projection(from: Transform3D)

Constructs a Projection as a copy of the given Transform3D.

---

Projection Projection(x_axis: Vector4, y_axis: Vector4, z_axis: Vector4, w_axis: Vector4)

Constructs a Projection from four Vector4 values (matrix columns).

---

## Method Descriptions

Projection create_depth_correction(flip_y: bool) static 

Creates a new Projection that projects positions from a depth range of -1 to 1 to one that ranges from 0 to 1, and flips the projected positions vertically, according to flip_y.

---

Projection create_fit_aabb(aabb: AABB) static 

Creates a new Projection that scales a given projection to fit around a given AABB in projection space.

---

Projection create_for_hmd(eye: int, aspect: float, intraocular_dist: float, display_width: float, display_to_lens: float, oversample: float, z_near: float, z_far: float) static 

Creates a new Projection for projecting positions onto a head-mounted display with the given X:Y aspect ratio, distance between eyes, display width, distance to lens, oversampling factor, and depth clipping planes.

eye creates the projection for the left eye when set to 1, or the right eye when set to 2.

---

Projection create_frustum(left: float, right: float, bottom: float, top: float, z_near: float, z_far: float) static 

Creates a new Projection that projects positions in a frustum with the given clipping planes.

---

Projection create_frustum_aspect(size: float, aspect: float, offset: Vector2, z_near: float, z_far: float, flip_fov: bool = false) static 

Creates a new Projection that projects positions in a frustum with the given size, X:Y aspect ratio, offset, and clipping planes.

flip_fov determines whether the projection's field of view is flipped over its diagonal.

---

Projection create_light_atlas_rect(rect: Rect2) static 

Creates a new Projection that projects positions into the given Rect2.

---

Projection create_orthogonal(left: float, right: float, bottom: float, top: float, z_near: float, z_far: float) static 

Creates a new Projection that projects positions using an orthogonal projection with the given clipping planes.

---

Projection create_orthogonal_aspect(size: float, aspect: float, z_near: float, z_far: float, flip_fov: bool = false) static 

Creates a new Projection that projects positions using an orthogonal projection with the given size, X:Y aspect ratio, and clipping planes.

flip_fov determines whether the projection's field of view is flipped over its diagonal.

---

Projection create_perspective(fovy: float, aspect: float, z_near: float, z_far: float, flip_fov: bool = false) static 

Creates a new Projection that projects positions using a perspective projection with the given Y-axis field of view (in degrees), X:Y aspect ratio, and clipping planes.

flip_fov determines whether the projection's field of view is flipped over its diagonal.

---

Projection create_perspective_hmd(fovy: float, aspect: float, z_near: float, z_far: float, flip_fov: bool, eye: int, intraocular_dist: float, convergence_dist: float) static 

Creates a new Projection that projects positions using a perspective projection with the given Y-axis field of view (in degrees), X:Y aspect ratio, and clipping distances. The projection is adjusted for a head-mounted display with the given distance between eyes and distance to a point that can be focused on.

eye creates the projection for the left eye when set to 1, or the right eye when set to 2.

flip_fov determines whether the projection's field of view is flipped over its diagonal.

---

float determinant() const 

Returns a scalar value that is the signed factor by which areas are scaled by this matrix. If the sign is negative, the matrix flips the orientation of the area.

The determinant can be used to calculate the invertibility of a matrix or solve linear systems of equations involving the matrix, among other applications.

---

Projection flipped_y() const 

Returns a copy of this Projection with the signs of the values of the Y column flipped.

---

float get_aspect() const 

Returns the X:Y aspect ratio of this Projection's viewport.

---

Vector2 get_far_plane_half_extents() const 

Returns the dimensions of the far clipping plane of the projection, divided by two.

---

float get_fov() const 

Returns the horizontal field of view of the projection (in degrees).

---

float get_fovy(fovx: float, aspect: float) static 

Returns the vertical field of view of the projection (in degrees) associated with the given horizontal field of view (in degrees) and aspect ratio.

Note: Unlike most methods of Projection, aspect is expected to be 1 divided by the X:Y aspect ratio.

---

float get_lod_multiplier() const 

Returns the factor by which the visible level of detail is scaled by this Projection.

---

int get_pixels_per_meter(for_pixel_width: int) const 

Returns for_pixel_width divided by the viewport's width measured in meters on the near plane, after this Projection is applied.

---

Plane get_projection_plane(plane: int) const 

Returns the clipping plane of this Projection whose index is given by plane.

plane should be equal to one of PLANE_NEAR, PLANE_FAR, PLANE_LEFT, PLANE_TOP, PLANE_RIGHT, or PLANE_BOTTOM.

---

Vector2 get_viewport_half_extents() const 

Returns the dimensions of the viewport plane that this Projection projects positions onto, divided by two.

---

float get_z_far() const 

Returns the distance for this Projection beyond which positions are clipped.

---

float get_z_near() const 

Returns the distance for this Projection before which positions are clipped.

---

Projection inverse() const 

Returns a Projection that performs the inverse of this Projection's projective transformation.

---

bool is_orthogonal() const 

Returns true if this Projection performs an orthogonal projection.

---

Projection jitter_offseted(offset: Vector2) const 

Returns a Projection with the X and Y values from the given Vector2 added to the first and second values of the final column respectively.

---

Projection perspective_znear_adjusted(new_znear: float) const 

Returns a Projection with the near clipping distance adjusted to be new_znear.

Note: The original Projection must be a perspective projection.

---

## Operator Descriptions

bool operator !=(right: Projection) 

Returns true if the projections are not equal.

Note: Due to floating-point precision errors, this may return true, even if the projections are virtually equal. An is_equal_approx method may be added in a future version of Godot.

---

Projection operator *(right: Projection) 

Returns a Projection that applies the combined transformations of this Projection and right.

---

Vector4 operator *(right: Vector4) 

Projects (multiplies) the given Vector4 by this Projection matrix.

---

bool operator ==(right: Projection) 

Returns true if the projections are equal.

Note: Due to floating-point precision errors, this may return false, even if the projections are virtually equal. An is_equal_approx method may be added in a future version of Godot.

---

Vector4 operator [](index: int) 

Returns the column of the Projection with the given index.

Indices are in the following order: x, y, z, w.
# Quaternion

A unit quaternion used for representing 3D rotations.

## Description

The Quaternion built-in Variant type is a 4D data structure that represents rotation in the form of a Hamilton convention quaternion [https://en.wikipedia.org/wiki/Quaternions_and_spatial_rotation]. Compared to the Basis type which can store both rotation and scale, quaternions can only store rotation.

A Quaternion is composed by 4 floating-point components: w, x, y, and z. These components are very compact in memory, and because of this some operations are more efficient and less likely to cause floating-point errors. Methods such as get_angle(), get_axis(), and slerp() are faster than their Basis counterparts.

For a great introduction to quaternions, see this video by 3Blue1Brown [https://www.youtube.com/watch?v=d4EgbgTm0Bg]. You do not need to know the math behind quaternions, as Godot provides several helper methods that handle it for you. These include slerp() and spherical_cubic_interpolate(), as well as the * operator.

Note: Quaternions must be normalized before being used for rotation (see normalized()).

Note: Similarly to Vector2 and Vector3, the components of a quaternion use 32-bit precision by default, unlike float which is always 64-bit. If double precision is needed, compile the engine with the option precision=double.

Note: In a boolean context, a quaternion will evaluate to false if it's equal to IDENTITY. Otherwise, a quaternion will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- 3Blue1Brown's video on Quaternions [https://www.youtube.com/watch?v=d4EgbgTm0Bg]
- Online Quaternion Visualization [https://quaternions.online/]
- Using 3D transforms
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]
- Advanced Quaternion Visualization [https://iwatake2222.github.io/rotation_master/rotation_master.html]

## Properties

float | w | 1.0
float | x | 0.0
float | y | 0.0
float | z | 0.0

## Constructors

Quaternion | Quaternion()
Quaternion | Quaternion(from: Quaternion)
Quaternion | Quaternion(arc_from: Vector3, arc_to: Vector3)
Quaternion | Quaternion(axis: Vector3, angle: float)
Quaternion | Quaternion(from: Basis)
Quaternion | Quaternion(x: float, y: float, z: float, w: float)

## Methods

float | angle_to(to: Quaternion) const
float | dot(with: Quaternion) const
Quaternion | exp() const
Quaternion | from_euler(euler: Vector3) static
float | get_angle() const
Vector3 | get_axis() const
Vector3 | get_euler(order: int = 2) const
Quaternion | inverse() const
bool | is_equal_approx(to: Quaternion) const
bool | is_finite() const
bool | is_normalized() const
float | length() const
float | length_squared() const
Quaternion | log() const
Quaternion | normalized() const
Quaternion | slerp(to: Quaternion, weight: float) const
Quaternion | slerpni(to: Quaternion, weight: float) const
Quaternion | spherical_cubic_interpolate(b: Quaternion, pre_a: Quaternion, post_b: Quaternion, weight: float) const
Quaternion | spherical_cubic_interpolate_in_time(b: Quaternion, pre_a: Quaternion, post_b: Quaternion, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const

## Operators

bool | operator !=(right: Quaternion)
Quaternion | operator *(right: Quaternion)
Vector3 | operator *(right: Vector3)
Quaternion | operator *(right: float)
Quaternion | operator *(right: int)
Quaternion | operator +(right: Quaternion)
Quaternion | operator -(right: Quaternion)
Quaternion | operator /(right: float)
Quaternion | operator /(right: int)
bool | operator ==(right: Quaternion)
float | operator [](index: int)
Quaternion | operator unary+()
Quaternion | operator unary-()

---

## Constants

IDENTITY = Quaternion(0, 0, 0, 1) 

The identity quaternion, representing no rotation. This has the same rotation as Basis.IDENTITY.

If a Vector3 is rotated (multiplied) by this quaternion, it does not change.

Note: In GDScript, this constant is equivalent to creating a Quaternion without any arguments. It can be used to make your code clearer, and for consistency with C#.

---

## Property Descriptions

float w = 1.0 

W component of the quaternion. This is the "real" part.

Note: Quaternion components should usually not be manipulated directly.

---

float x = 0.0 

X component of the quaternion. This is the value along the "imaginary" i axis.

Note: Quaternion components should usually not be manipulated directly.

---

float y = 0.0 

Y component of the quaternion. This is the value along the "imaginary" j axis.

Note: Quaternion components should usually not be manipulated directly.

---

float z = 0.0 

Z component of the quaternion. This is the value along the "imaginary" k axis.

Note: Quaternion components should usually not be manipulated directly.

---

## Constructor Descriptions

Quaternion Quaternion() 

Constructs a Quaternion identical to IDENTITY.

Note: In C#, this constructs a Quaternion with all of its components set to 0.0.

---

Quaternion Quaternion(from: Quaternion)

Constructs a Quaternion as a copy of the given Quaternion.

---

Quaternion Quaternion(arc_from: Vector3, arc_to: Vector3)

Constructs a Quaternion representing the shortest arc between arc_from and arc_to. These can be imagined as two points intersecting a sphere's surface, with a radius of 1.0.

---

Quaternion Quaternion(axis: Vector3, angle: float)

Constructs a Quaternion representing rotation around the axis by the given angle, in radians. The axis must be a normalized vector.

---

Quaternion Quaternion(from: Basis)

Constructs a Quaternion from the given rotation Basis.

This constructor is faster than Basis.get_rotation_quaternion(), but the given basis must be orthonormalized (see Basis.orthonormalized()). Otherwise, the constructor fails and returns IDENTITY.

---

Quaternion Quaternion(x: float, y: float, z: float, w: float)

Constructs a Quaternion defined by the given values.

Note: Only normalized quaternions represent rotation; if these values are not normalized, the new Quaternion will not be a valid rotation.

---

## Method Descriptions

float angle_to(to: Quaternion) const 

Returns the angle between this quaternion and to. This is the magnitude of the angle you would need to rotate by to get from one to the other.

Note: The magnitude of the floating-point error for this method is abnormally high, so methods such as is_zero_approx will not work reliably.

---

float dot(with: Quaternion) const 

Returns the dot product between this quaternion and with.

This is equivalent to (quat.x * with.x) + (quat.y * with.y) + (quat.z * with.z) + (quat.w * with.w).

---

Quaternion exp() const 

Returns the exponential of this quaternion. The rotation axis of the result is the normalized rotation axis of this quaternion, the angle of the result is the length of the vector part of this quaternion.

---

Quaternion from_euler(euler: Vector3) static 

Constructs a new Quaternion from the given Vector3 of Euler angles [https://en.wikipedia.org/wiki/Euler_angles], in radians. In Godot, Euler angles always use intrinsic order. This method always uses the intrinsic YXZ convention (@GlobalScope.EULER_ORDER_YXZ).

---

float get_angle() const 

Returns the angle of the rotation represented by this quaternion.

Note: The quaternion must be normalized.

---

Vector3 get_axis() const 

Returns the rotation axis of the rotation represented by this quaternion.

---

Vector3 get_euler(order: int = 2) const 

Returns this quaternion's rotation as a Vector3 of Euler angles [https://en.wikipedia.org/wiki/Euler_angles], in radians.

The order of each consecutive rotation can be changed with order (see EulerOrder constants). In Godot, Euler angles always use intrinsic order. By default, the intrinsic YXZ convention is used (@GlobalScope.EULER_ORDER_YXZ): since we are decomposing, local Z (roll) is calculated first, then local X (pitch), and lastly local Y (yaw). When using the opposite method from_euler() to compose a rotation, this order is reversed.

---

Quaternion inverse() const 

Returns the inverse version of this quaternion, inverting the sign of every component except w.

---

bool is_equal_approx(to: Quaternion) const 

Returns true if this quaternion and to are approximately equal, by calling @GlobalScope.is_equal_approx() on each component.

---

bool is_finite() const 

Returns true if this quaternion is finite, by calling @GlobalScope.is_finite() on each component.

---

bool is_normalized() const 

Returns true if this quaternion is normalized. See also normalized().

---

float length() const 

Returns this quaternion's length, also called magnitude.

---

float length_squared() const 

Returns this quaternion's length, squared.

Note: This method is faster than length(), so prefer it if you only need to compare quaternion lengths.

---

Quaternion log() const 

Returns the logarithm of this quaternion. Multiplies this quaternion's rotation axis by its rotation angle, and stores the result in the returned quaternion's vector part (x, y, and z). The returned quaternion's real part (w) is always 0.0.

---

Quaternion normalized() const 

Returns a copy of this quaternion, normalized so that its length is 1.0. See also is_normalized().

---

Quaternion slerp(to: Quaternion, weight: float) const 

Performs a spherical-linear interpolation with the to quaternion, given a weight and returns the result. Both this quaternion and to must be normalized.

---

Quaternion slerpni(to: Quaternion, weight: float) const 

Performs a spherical-linear interpolation with the to quaternion, given a weight and returns the result. Unlike slerp(), this method does not check if the rotation path is smaller than 90 degrees. Both this quaternion and to must be normalized.

---

Quaternion spherical_cubic_interpolate(b: Quaternion, pre_a: Quaternion, post_b: Quaternion, weight: float) const 

Performs a spherical cubic interpolation between quaternions pre_a, this vector, b, and post_b, by the given amount weight.

---

Quaternion spherical_cubic_interpolate_in_time(b: Quaternion, pre_a: Quaternion, post_b: Quaternion, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const 

Performs a spherical cubic interpolation between quaternions pre_a, this vector, b, and post_b, by the given amount weight.

It can perform smoother interpolation than spherical_cubic_interpolate() by the time values.

---

## Operator Descriptions

bool operator !=(right: Quaternion) 

Returns true if the components of both quaternions are not exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Quaternion operator *(right: Quaternion) 

Composes (multiplies) two quaternions. This rotates the right quaternion (the child) by this quaternion (the parent).

---

Vector3 operator *(right: Vector3) 

Rotates (multiplies) the right vector by this quaternion, returning a Vector3.

---

Quaternion operator *(right: float) 

Multiplies each component of the Quaternion by the right float value.

This operation is not meaningful on its own, but it can be used as a part of a larger expression.

---

Quaternion operator *(right: int) 

Multiplies each component of the Quaternion by the right int value.

This operation is not meaningful on its own, but it can be used as a part of a larger expression.

---

Quaternion operator +(right: Quaternion) 

Adds each component of the left Quaternion to the right Quaternion.

This operation is not meaningful on its own, but it can be used as a part of a larger expression, such as approximating an intermediate rotation between two nearby rotations.

---

Quaternion operator -(right: Quaternion) 

Subtracts each component of the left Quaternion by the right Quaternion.

This operation is not meaningful on its own, but it can be used as a part of a larger expression.

---

Quaternion operator /(right: float) 

Divides each component of the Quaternion by the right float value.

This operation is not meaningful on its own, but it can be used as a part of a larger expression.

---

Quaternion operator /(right: int) 

Divides each component of the Quaternion by the right int value.

This operation is not meaningful on its own, but it can be used as a part of a larger expression.

---

bool operator ==(right: Quaternion) 

Returns true if the components of both quaternions are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

float operator [](index: int) 

Accesses each component of this quaternion by their index.

Index 0 is the same as x, index 1 is the same as y, index 2 is the same as z, and index 3 is the same as w.

---

Quaternion operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Quaternion operator unary-() 

Returns the negative value of the Quaternion. This is the same as multiplying all components by -1. This operation results in a quaternion that represents the same rotation.
# Rect2

A 2D axis-aligned bounding box using floating-point coordinates.

## Description

The Rect2 built-in Variant type represents an axis-aligned rectangle in a 2D space. It is defined by its position and size, which are Vector2. It is frequently used for fast overlap tests (see intersects()). Although Rect2 itself is axis-aligned, it can be combined with Transform2D to represent a rotated or skewed rectangle.

For integer coordinates, use Rect2i. The 3D equivalent to Rect2 is AABB.

Note: Negative values for size are not supported. With negative size, most Rect2 methods do not work correctly. Use abs() to get an equivalent Rect2 with a non-negative size.

Note: In a boolean context, a Rect2 evaluates to false if both position and size are zero (equal to Vector2.ZERO). Otherwise, it always evaluates to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Math documentation index
- Vector math
- Advanced vector math

## Properties

Vector2 | end | Vector2(0, 0)
Vector2 | position | Vector2(0, 0)
Vector2 | size | Vector2(0, 0)

## Constructors

Rect2 | Rect2()
Rect2 | Rect2(from: Rect2)
Rect2 | Rect2(from: Rect2i)
Rect2 | Rect2(position: Vector2, size: Vector2)
Rect2 | Rect2(x: float, y: float, width: float, height: float)

## Methods

Rect2 | abs() const
bool | encloses(b: Rect2) const
Rect2 | expand(to: Vector2) const
float | get_area() const
Vector2 | get_center() const
Vector2 | get_support(direction: Vector2) const
Rect2 | grow(amount: float) const
Rect2 | grow_individual(left: float, top: float, right: float, bottom: float) const
Rect2 | grow_side(side: int, amount: float) const
bool | has_area() const
bool | has_point(point: Vector2) const
Rect2 | intersection(b: Rect2) const
bool | intersects(b: Rect2, include_borders: bool = false) const
bool | is_equal_approx(rect: Rect2) const
bool | is_finite() const
Rect2 | merge(b: Rect2) const

## Operators

bool | operator !=(right: Rect2)
Rect2 | operator *(right: Transform2D)
bool | operator ==(right: Rect2)

---

## Property Descriptions

Vector2 end = Vector2(0, 0) 

The ending point. This is usually the bottom-right corner of the rectangle, and is equivalent to position + size. Setting this point affects the size.

---

Vector2 position = Vector2(0, 0) 

The origin point. This is usually the top-left corner of the rectangle.

---

Vector2 size = Vector2(0, 0) 

The rectangle's width and height, starting from position. Setting this value also affects the end point.

Note: It's recommended setting the width and height to non-negative values, as most methods in Godot assume that the position is the top-left corner, and the end is the bottom-right corner. To get an equivalent rectangle with non-negative size, use abs().

---

## Constructor Descriptions

Rect2 Rect2() 

Constructs a Rect2 with its position and size set to Vector2.ZERO.

---

Rect2 Rect2(from: Rect2)

Constructs a Rect2 as a copy of the given Rect2.

---

Rect2 Rect2(from: Rect2i)

Constructs a Rect2 from a Rect2i.

---

Rect2 Rect2(position: Vector2, size: Vector2)

Constructs a Rect2 by position and size.

---

Rect2 Rect2(x: float, y: float, width: float, height: float)

Constructs a Rect2 by setting its position to (x, y), and its size to (width, height).

---

## Method Descriptions

Rect2 abs() const 

Returns a Rect2 equivalent to this rectangle, with its width and height modified to be non-negative values, and with its position being the top-left corner of the rectangle.

```
var rect = Rect2(25, 25, -100, -50)
var absolute = rect.abs() # absolute is Rect2(-75, -25, 100, 50)
```

```
var rect = new Rect2(25, 25, -100, -50);
var absolute = rect.Abs(); // absolute is Rect2(-75, -25, 100, 50)
```

Note: It's recommended to use this method when size is negative, as most other methods in Godot assume that the position is the top-left corner, and the end is the bottom-right corner.

---

bool encloses(b: Rect2) const 

Returns true if this rectangle completely encloses the b rectangle.

---

Rect2 expand(to: Vector2) const 

Returns a copy of this rectangle expanded to align the edges with the given to point, if necessary.

```
var rect = Rect2(0, 0, 5, 2)
rect = rect.expand(Vector2(10, 0)) # rect is Rect2(0, 0, 10, 2)
rect = rect.expand(Vector2(-5, 5)) # rect is Rect2(-5, 0, 15, 5)
```

```
var rect = new Rect2(0, 0, 5, 2);
rect = rect.Expand(new Vector2(10, 0)); // rect is Rect2(0, 0, 10, 2)
rect = rect.Expand(new Vector2(-5, 5)); // rect is Rect2(-5, 0, 15, 5)
```

---

float get_area() const 

Returns the rectangle's area. This is equivalent to size.x * size.y. See also has_area().

---

Vector2 get_center() const 

Returns the center point of the rectangle. This is the same as position + (size / 2.0).

---

Vector2 get_support(direction: Vector2) const 

Returns the vertex's position of this rect that's the farthest in the given direction. This point is commonly known as the support point in collision detection algorithms.

---

Rect2 grow(amount: float) const 

Returns a copy of this rectangle extended on all sides by the given amount. A negative amount shrinks the rectangle instead. See also grow_individual() and grow_side().

```
var a = Rect2(4, 4, 8, 8).grow(4) # a is Rect2(0, 0, 16, 16)
var b = Rect2(0, 0, 8, 4).grow(2) # b is Rect2(-2, -2, 12, 8)
```

```
var a = new Rect2(4, 4, 8, 8).Grow(4); // a is Rect2(0, 0, 16, 16)
var b = new Rect2(0, 0, 8, 4).Grow(2); // b is Rect2(-2, -2, 12, 8)
```

---

Rect2 grow_individual(left: float, top: float, right: float, bottom: float) const 

Returns a copy of this rectangle with its left, top, right, and bottom sides extended by the given amounts. Negative values shrink the sides, instead. See also grow() and grow_side().

---

Rect2 grow_side(side: int, amount: float) const 

Returns a copy of this rectangle with its side extended by the given amount (see Side constants). A negative amount shrinks the rectangle, instead. See also grow() and grow_individual().

---

bool has_area() const 

Returns true if this rectangle has positive width and height. See also get_area().

---

bool has_point(point: Vector2) const 

Returns true if the rectangle contains the given point. By convention, points on the right and bottom edges are not included.

Note: This method is not reliable for Rect2 with a negative size. Use abs() first to get a valid rectangle.

---

Rect2 intersection(b: Rect2) const 

Returns the intersection between this rectangle and b. If the rectangles do not intersect, returns an empty Rect2.

```
var rect1 = Rect2(0, 0, 5, 10)
var rect2 = Rect2(2, 0, 8, 4)
var a = rect1.intersection(rect2) # a is Rect2(2, 0, 3, 4)
```

```
var rect1 = new Rect2(0, 0, 5, 10);
var rect2 = new Rect2(2, 0, 8, 4);
var a = rect1.Intersection(rect2); // a is Rect2(2, 0, 3, 4)
```

Note: If you only need to know whether two rectangles are overlapping, use intersects(), instead.

---

bool intersects(b: Rect2, include_borders: bool = false) const 

Returns true if this rectangle overlaps with the b rectangle. The edges of both rectangles are excluded, unless include_borders is true.

---

bool is_equal_approx(rect: Rect2) const 

Returns true if this rectangle and rect are approximately equal, by calling Vector2.is_equal_approx() on the position and the size.

---

bool is_finite() const 

Returns true if this rectangle's values are finite, by calling Vector2.is_finite() on the position and the size.

---

Rect2 merge(b: Rect2) const 

Returns a Rect2 that encloses both this rectangle and b around the edges. See also encloses().

---

## Operator Descriptions

bool operator !=(right: Rect2) 

Returns true if the position or size of both rectangles are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Rect2 operator *(right: Transform2D) 

Inversely transforms (multiplies) the Rect2 by the given Transform2D transformation matrix, under the assumption that the transformation basis is orthonormal (i.e. rotation/reflection is fine, scaling/skew is not).

rect * transform is equivalent to transform.inverse() * rect. See Transform2D.inverse().

For transforming by inverse of an affine transformation (e.g. with scaling) transform.affine_inverse() * rect can be used instead. See Transform2D.affine_inverse().

---

bool operator ==(right: Rect2) 

Returns true if both position and size of the rectangles are exactly equal, respectively.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.
# Rect2i

A 2D axis-aligned bounding box using integer coordinates.

## Description

The Rect2i built-in Variant type represents an axis-aligned rectangle in a 2D space, using integer coordinates. It is defined by its position and size, which are Vector2i. Because it does not rotate, it is frequently used for fast overlap tests (see intersects()).

For floating-point coordinates, see Rect2.

Note: Negative values for size are not supported. With negative size, most Rect2i methods do not work correctly. Use abs() to get an equivalent Rect2i with a non-negative size.

Note: In a boolean context, a Rect2i evaluates to false if both position and size are zero (equal to Vector2i.ZERO). Otherwise, it always evaluates to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Math documentation index
- Vector math

## Properties

Vector2i | end | Vector2i(0, 0)
Vector2i | position | Vector2i(0, 0)
Vector2i | size | Vector2i(0, 0)

## Constructors

Rect2i | Rect2i()
Rect2i | Rect2i(from: Rect2i)
Rect2i | Rect2i(from: Rect2)
Rect2i | Rect2i(position: Vector2i, size: Vector2i)
Rect2i | Rect2i(x: int, y: int, width: int, height: int)

## Methods

Rect2i | abs() const
bool | encloses(b: Rect2i) const
Rect2i | expand(to: Vector2i) const
int | get_area() const
Vector2i | get_center() const
Rect2i | grow(amount: int) const
Rect2i | grow_individual(left: int, top: int, right: int, bottom: int) const
Rect2i | grow_side(side: int, amount: int) const
bool | has_area() const
bool | has_point(point: Vector2i) const
Rect2i | intersection(b: Rect2i) const
bool | intersects(b: Rect2i) const
Rect2i | merge(b: Rect2i) const

## Operators

bool | operator !=(right: Rect2i)
bool | operator ==(right: Rect2i)

---

## Property Descriptions

Vector2i end = Vector2i(0, 0) 

The ending point. This is usually the bottom-right corner of the rectangle, and is equivalent to position + size. Setting this point affects the size.

---

Vector2i position = Vector2i(0, 0) 

The origin point. This is usually the top-left corner of the rectangle.

---

Vector2i size = Vector2i(0, 0) 

The rectangle's width and height, starting from position. Setting this value also affects the end point.

Note: It's recommended setting the width and height to non-negative values, as most methods in Godot assume that the position is the top-left corner, and the end is the bottom-right corner. To get an equivalent rectangle with non-negative size, use abs().

---

## Constructor Descriptions

Rect2i Rect2i() 

Constructs a Rect2i with its position and size set to Vector2i.ZERO.

---

Rect2i Rect2i(from: Rect2i)

Constructs a Rect2i as a copy of the given Rect2i.

---

Rect2i Rect2i(from: Rect2)

Constructs a Rect2i from a Rect2. The floating-point coordinates are truncated.

---

Rect2i Rect2i(position: Vector2i, size: Vector2i)

Constructs a Rect2i by position and size.

---

Rect2i Rect2i(x: int, y: int, width: int, height: int)

Constructs a Rect2i by setting its position to (x, y), and its size to (width, height).

---

## Method Descriptions

Rect2i abs() const 

Returns a Rect2i equivalent to this rectangle, with its width and height modified to be non-negative values, and with its position being the top-left corner of the rectangle.

```
var rect = Rect2i(25, 25, -100, -50)
var absolute = rect.abs() # absolute is Rect2i(-75, -25, 100, 50)
```

```
var rect = new Rect2I(25, 25, -100, -50);
var absolute = rect.Abs(); // absolute is Rect2I(-75, -25, 100, 50)
```

Note: It's recommended to use this method when size is negative, as most other methods in Godot assume that the position is the top-left corner, and the end is the bottom-right corner.

---

bool encloses(b: Rect2i) const 

Returns true if this Rect2i completely encloses another one.

---

Rect2i expand(to: Vector2i) const 

Returns a copy of this rectangle expanded to align the edges with the given to point, if necessary.

```
var rect = Rect2i(0, 0, 5, 2)
rect = rect.expand(Vector2i(10, 0)) # rect is Rect2i(0, 0, 10, 2)
rect = rect.expand(Vector2i(-5, 5)) # rect is Rect2i(-5, 0, 15, 5)
```

```
var rect = new Rect2I(0, 0, 5, 2);
rect = rect.Expand(new Vector2I(10, 0)); // rect is Rect2I(0, 0, 10, 2)
rect = rect.Expand(new Vector2I(-5, 5)); // rect is Rect2I(-5, 0, 15, 5)
```

---

int get_area() const 

Returns the rectangle's area. This is equivalent to size.x * size.y. See also has_area().

---

Vector2i get_center() const 

Returns the center point of the rectangle. This is the same as position + (size / 2).

Note: If the size is odd, the result will be rounded towards position.

---

Rect2i grow(amount: int) const 

Returns a copy of this rectangle extended on all sides by the given amount. A negative amount shrinks the rectangle instead. See also grow_individual() and grow_side().

```
var a = Rect2i(4, 4, 8, 8).grow(4) # a is Rect2i(0, 0, 16, 16)
var b = Rect2i(0, 0, 8, 4).grow(2) # b is Rect2i(-2, -2, 12, 8)
```

```
var a = new Rect2I(4, 4, 8, 8).Grow(4); // a is Rect2I(0, 0, 16, 16)
var b = new Rect2I(0, 0, 8, 4).Grow(2); // b is Rect2I(-2, -2, 12, 8)
```

---

Rect2i grow_individual(left: int, top: int, right: int, bottom: int) const 

Returns a copy of this rectangle with its left, top, right, and bottom sides extended by the given amounts. Negative values shrink the sides, instead. See also grow() and grow_side().

---

Rect2i grow_side(side: int, amount: int) const 

Returns a copy of this rectangle with its side extended by the given amount (see Side constants). A negative amount shrinks the rectangle, instead. See also grow() and grow_individual().

---

bool has_area() const 

Returns true if this rectangle has positive width and height. See also get_area().

---

bool has_point(point: Vector2i) const 

Returns true if the rectangle contains the given point. By convention, points on the right and bottom edges are not included.

Note: This method is not reliable for Rect2i with a negative size. Use abs() first to get a valid rectangle.

---

Rect2i intersection(b: Rect2i) const 

Returns the intersection between this rectangle and b. If the rectangles do not intersect, returns an empty Rect2i.

```
var a = Rect2i(0, 0, 5, 10)
var b = Rect2i(2, 0, 8, 4)
var c = a.intersection(b) # c is Rect2i(2, 0, 3, 4)
```

```
var a = new Rect2I(0, 0, 5, 10);
var b = new Rect2I(2, 0, 8, 4);
var c = rect1.Intersection(rect2); // c is Rect2I(2, 0, 3, 4)
```

Note: If you only need to know whether two rectangles are overlapping, use intersects(), instead.

---

bool intersects(b: Rect2i) const 

Returns true if this rectangle overlaps with the b rectangle. The edges of both rectangles are excluded.

---

Rect2i merge(b: Rect2i) const 

Returns a Rect2i that encloses both this rectangle and b around the edges. See also encloses().

---

## Operator Descriptions

bool operator !=(right: Rect2i) 

Returns true if the position or size of both rectangles are not equal.

---

bool operator ==(right: Rect2i) 

Returns true if both position and size of the rectangles are equal, respectively.
# RID

A handle for a Resource's unique identifier.

## Description

The RID Variant type is used to access a low-level resource by its unique ID. RIDs are opaque, which means they do not grant access to the resource by themselves. They are used by the low-level server classes, such as DisplayServer, RenderingServer, TextServer, etc.

A low-level resource may correspond to a high-level Resource, such as Texture or Mesh.

Note: RIDs are only useful during the current session. It won't correspond to a similar resource if sent over a network, or loaded from a file at a later time.

Note: In a boolean context, an RID will evaluate to false if it has the invalid ID 0. Otherwise, an RID will always evaluate to true. This is equivalent to calling is_valid().

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

RID | RID()
RID | RID(from: RID)

## Methods

int | get_id() const
bool | is_valid() const

## Operators

bool | operator !=(right: RID)
bool | operator <(right: RID)
bool | operator <=(right: RID)
bool | operator ==(right: RID)
bool | operator >(right: RID)
bool | operator >=(right: RID)

---

## Constructor Descriptions

RID RID() 

Constructs an empty RID with the invalid ID 0.

---

RID RID(from: RID)

Constructs an RID as a copy of the given RID.

---

## Method Descriptions

int get_id() const 

Returns the ID of the referenced low-level resource.

---

bool is_valid() const 

Returns true if the RID is not 0.

---

## Operator Descriptions

bool operator !=(right: RID) 

Returns true if the RIDs are not equal.

---

bool operator <(right: RID) 

Returns true if the RID's ID is less than right's ID.

---

bool operator <=(right: RID) 

Returns true if the RID's ID is less than or equal to right's ID.

---

bool operator ==(right: RID) 

Returns true if both RIDs are equal, which means they both refer to the same low-level resource.

---

bool operator >(right: RID) 

Returns true if the RID's ID is greater than right's ID.

---

bool operator >=(right: RID) 

Returns true if the RID's ID is greater than or equal to right's ID.
# Signal

A built-in type representing a signal of an Object.

## Description

Signal is a built-in Variant type that represents a signal of an Object instance. Like all Variant types, it can be stored in variables and passed to functions. Signals allow all connected Callables (and by extension their respective objects) to listen and react to events, without directly referencing one another. This keeps the code flexible and easier to manage. You can check whether an Object has a given signal name using Object.has_signal().

In GDScript, signals can be declared with the signal keyword. In C#, you may use the [Signal] attribute on a delegate.

```
signal attacked
# Additional arguments may be declared.
# These arguments must be passed when the signal is emitted.
signal item_dropped(item_name, amount)
```

```
[Signal]
delegate void AttackedEventHandler();
// Additional arguments may be declared.
// These arguments must be passed when the signal is emitted.
[Signal]
delegate void ItemDroppedEventHandler(string itemName, int amount);
```

Connecting signals is one of the most common operations in Godot and the API gives many options to do so, which are described further down. The code block below shows the recommended approach.

```
func _ready():
    var button = Button.new()
    # `button_down` here is a Signal Variant type. We therefore call the Signal.connect() method, not Object.connect().
    # See discussion below for a more in-depth overview of the API.
    button.button_down.connect(_on_button_down)
    # This assumes that a `Player` class exists, which defines a `hit` signal.
    var player = Player.new()
    # We use Signal.connect() again, and we also use the Callable.bind() method,
    # which returns a new Callable with the parameter binds.
    player.hit.connect(_on_player_hit.bind("sword", 100))
func _on_button_down():
    print("Button down!")
func _on_player_hit(weapon_type, damage):
    print("Hit with weapon %s for %d damage." % [weapon_type, damage])
```

```
public override void _Ready()
{
    var button = new Button();
    // C# supports passing signals as events, so we can use this idiomatic construct:
    button.ButtonDown += OnButtonDown;
    // This assumes that a `Player` class exists, which defines a `Hit` signal.
    var player = new Player();
    // We can use lambdas when we need to bind additional parameters.
    player.Hit += () => OnPlayerHit("sword", 100);
}
private void OnButtonDown()
{
    GD.Print("Button down!");
}
private void OnPlayerHit(string weaponType, int damage)
{
    GD.Print($"Hit with weapon {weaponType} for {damage} damage.");
}
```

Object.connect() or Signal.connect()?

As seen above, the recommended method to connect signals is not Object.connect(). The code block below shows the four options for connecting signals, using either this legacy method or the recommended connect(), and using either an implicit Callable or a manually defined one.

```
func _ready():
    var button = Button.new()
    # Option 1: Object.connect() with an implicit Callable for the defined function.
    button.connect("button_down", _on_button_down)
    # Option 2: Object.connect() with a constructed Callable using a target object and method name.
    button.connect("button_down", Callable(self, "_on_button_down"))
    # Option 3: Signal.connect() with an implicit Callable for the defined function.
    button.button_down.connect(_on_button_down)
    # Option 4: Signal.connect() with a constructed Callable using a target object and method name.
    button.button_down.connect(Callable(self, "_on_button_down"))
func _on_button_down():
    print("Button down!")
```

```
public override void _Ready()
{
    var button = new Button();
    // Option 1: In C#, we can use signals as events and connect with this idiomatic syntax:
    button.ButtonDown += OnButtonDown;
    // Option 2: GodotObject.Connect() with a constructed Callable from a method group.
    button.Connect(Button.SignalName.ButtonDown, Callable.From(OnButtonDown));
    // Option 3: GodotObject.Connect() with a constructed Callable using a target object and method name.
    button.Connect(Button.SignalName.ButtonDown, new Callable(this, MethodName.OnButtonDown));
}
private void OnButtonDown()
{
    GD.Print("Button down!");
}
```

While all options have the same outcome (button's BaseButton.button_down signal will be connected to _on_button_down), option 3 offers the best validation: it will print a compile-time error if either the button_down Signal or the _on_button_down Callable are not defined. On the other hand, option 2 only relies on string names and will only be able to validate either names at runtime: it will generate an error at runtime if "button_down" is not a signal, or if "_on_button_down" is not a method in the object self. The main reason for using options 1, 2, or 4 would be if you actually need to use strings (e.g. to connect signals programmatically based on strings read from a configuration file). Otherwise, option 3 is the recommended (and fastest) method.

Binding and passing parameters:

The syntax to bind parameters is through Callable.bind(), which returns a copy of the Callable with its parameters bound.

When calling emit() or Object.emit_signal(), the signal parameters can be also passed. The examples below show the relationship between these signal parameters and bound parameters.

```
func _ready():
    # This assumes that a `Player` class exists, which defines a `hit` signal.
    var player = Player.new()
    # Using Callable.bind().
    player.hit.connect(_on_player_hit.bind("sword", 100))
    # Parameters added when emitting the signal are passed first.
    player.hit.emit("Dark lord", 5)
# We pass two arguments when emitting (`hit_by`, `level`),
# and bind two more arguments when connecting (`weapon_type`, `damage`).
func _on_player_hit(hit_by, level, weapon_type, damage):
    print("Hit by %s (level %d) with weapon %s for %d damage." % [hit_by, level, weapon_type, damage])
```

```
public override void _Ready()
{
    // This assumes that a `Player` class exists, which defines a `Hit` signal.
    var player = new Player();
    // Using lambda expressions that create a closure that captures the additional parameters.
    // The lambda only receives the parameters defined by the signal's delegate.
    player.Hit += (hitBy, level) => OnPlayerHit(hitBy, level, "sword", 100);
    // Parameters added when emitting the signal are passed first.
    player.EmitSignal(SignalName.Hit, "Dark lord", 5);
}
// We pass two arguments when emitting (`hit_by`, `level`),
// and bind two more arguments when connecting (`weapon_type`, `damage`).
private void OnPlayerHit(string hitBy, int level, string weaponType, int damage)
{
    GD.Print($"Hit by {hitBy} (level {level}) with weapon {weaponType} for {damage} damage.");
}
```

Note: In a boolean context, a signal will evaluate to false if it's null (see is_null()). Otherwise, a signal will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Using Signals
- GDScript Basics

## Constructors

Signal | Signal()
Signal | Signal(from: Signal)
Signal | Signal(object: Object, signal: StringName)

## Methods

int | connect(callable: Callable, flags: int = 0)
void | disconnect(callable: Callable)
void | emit(...) vararg const
Array | get_connections() const
StringName | get_name() const
Object | get_object() const
int | get_object_id() const
bool | has_connections() const
bool | is_connected(callable: Callable) const
bool | is_null() const

## Operators

bool | operator !=(right: Signal)
bool | operator ==(right: Signal)

---

## Constructor Descriptions

Signal Signal() 

Constructs an empty Signal with no object nor signal name bound.

---

Signal Signal(from: Signal)

Constructs a Signal as a copy of the given Signal.

---

Signal Signal(object: Object, signal: StringName)

Creates a Signal object referencing a signal named signal in the specified object.

---

## Method Descriptions

int connect(callable: Callable, flags: int = 0) 

Connects this signal to the specified callable. Optional flags can be also added to configure the connection's behavior (see ConnectFlags constants). You can provide additional arguments to the connected callable by using Callable.bind().

A signal can only be connected once to the same Callable. If the signal is already connected, this method returns @GlobalScope.ERR_INVALID_PARAMETER and generates an error, unless the signal is connected with Object.CONNECT_REFERENCE_COUNTED. To prevent this, use is_connected() first to check for existing connections.

```gdscript
for button in $Buttons.get_children():
    button.pressed.connect(_on_pressed.bind(button))
func _on_pressed(button):
    print(button.name, " was pressed")
```

Note: If the callable's object is freed, the connection will be lost.

---

void disconnect(callable: Callable) 

Disconnects this signal from the specified Callable. If the connection does not exist, generates an error. Use is_connected() to make sure that the connection exists.

---

void emit(...) vararg const 

Emits this signal. All Callables connected to this signal will be triggered. This method supports a variable number of arguments, so parameters can be passed as a comma separated list.

---

Array get_connections() const 

Returns an Array of connections for this signal. Each connection is represented as a Dictionary that contains three entries:

- signal is a reference to this signal;
- callable is a reference to the connected Callable;
- flags is a combination of ConnectFlags.

---

StringName get_name() const 

Returns the name of this signal.

---

Object get_object() const 

Returns the object emitting this signal.

---

int get_object_id() const 

Returns the ID of the object emitting this signal (see Object.get_instance_id()).

---

bool has_connections() const 

Returns true if any Callable is connected to this signal.

---

bool is_connected(callable: Callable) const 

Returns true if the specified Callable is connected to this signal.

---

bool is_null() const 

Returns true if this Signal has no object and the signal name is empty. Equivalent to signal == Signal().

---

## Operator Descriptions

bool operator !=(right: Signal) 

Returns true if the signals do not share the same object and name.

---

bool operator ==(right: Signal) 

Returns true if both signals share the same object and name.
# String

A built-in type for strings.

## Description

This is the built-in string Variant type (and the one used by GDScript). Strings may contain any number of Unicode characters, and expose methods useful for manipulating and generating strings. Strings are reference-counted and use a copy-on-write approach (every modification to a string returns a new String), so passing them around is cheap in resources.

Some string methods have corresponding variations. Variations suffixed with n (countn(), findn(), replacen(), etc.) are case-insensitive (they make no distinction between uppercase and lowercase letters). Method variations prefixed with r (rfind(), rsplit(), etc.) are reversed, and start from the end of the string, instead of the beginning.

To convert any Variant to or from a string, see @GlobalScope.str(), @GlobalScope.str_to_var(), and @GlobalScope.var_to_str().

Note: In a boolean context, a string will evaluate to false if it is empty (""). Otherwise, a string will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- GDScript format strings

## Constructors

String | String()
String | String(from: String)
String | String(from: NodePath)
String | String(from: StringName)

## Methods

bool | begins_with(text: String) const
PackedStringArray | bigrams() const
int | bin_to_int() const
String | c_escape() const
String | c_unescape() const
String | capitalize() const
int | casecmp_to(to: String) const
String | chr(code: int) static
bool | contains(what: String) const
bool | containsn(what: String) const
int | count(what: String, from: int = 0, to: int = 0) const
int | countn(what: String, from: int = 0, to: int = 0) const
String | dedent() const
bool | ends_with(text: String) const
String | erase(position: int, chars: int = 1) const
int | filecasecmp_to(to: String) const
int | filenocasecmp_to(to: String) const
int | find(what: String, from: int = 0) const
int | findn(what: String, from: int = 0) const
String | format(values: Variant, placeholder: String = "{_}") const
String | get_base_dir() const
String | get_basename() const
String | get_extension() const
String | get_file() const
String | get_slice(delimiter: String, slice: int) const
int | get_slice_count(delimiter: String) const
String | get_slicec(delimiter: int, slice: int) const
int | hash() const
PackedByteArray | hex_decode() const
int | hex_to_int() const
String | humanize_size(size: int) static
String | indent(prefix: String) const
String | insert(position: int, what: String) const
bool | is_absolute_path() const
bool | is_empty() const
bool | is_relative_path() const
bool | is_subsequence_of(text: String) const
bool | is_subsequence_ofn(text: String) const
bool | is_valid_ascii_identifier() const
bool | is_valid_filename() const
bool | is_valid_float() const
bool | is_valid_hex_number(with_prefix: bool = false) const
bool | is_valid_html_color() const
bool | is_valid_identifier() const
bool | is_valid_int() const
bool | is_valid_ip_address() const
bool | is_valid_unicode_identifier() const
String | join(parts: PackedStringArray) const
String | json_escape() const
String | left(length: int) const
int | length() const
String | lpad(min_length: int, character: String = " ") const
String | lstrip(chars: String) const
bool | match(expr: String) const
bool | matchn(expr: String) const
PackedByteArray | md5_buffer() const
String | md5_text() const
int | naturalcasecmp_to(to: String) const
int | naturalnocasecmp_to(to: String) const
int | nocasecmp_to(to: String) const
String | num(number: float, decimals: int = -1) static
String | num_int64(number: int, base: int = 10, capitalize_hex: bool = false) static
String | num_scientific(number: float) static
String | num_uint64(number: int, base: int = 10, capitalize_hex: bool = false) static
String | pad_decimals(digits: int) const
String | pad_zeros(digits: int) const
String | path_join(path: String) const
String | remove_char(what: int) const
String | remove_chars(chars: String) const
String | repeat(count: int) const
String | replace(what: String, forwhat: String) const
String | replace_char(key: int, with: int) const
String | replace_chars(keys: String, with: int) const
String | replacen(what: String, forwhat: String) const
String | reverse() const
int | rfind(what: String, from: int = -1) const
int | rfindn(what: String, from: int = -1) const
String | right(length: int) const
String | rpad(min_length: int, character: String = " ") const
PackedStringArray | rsplit(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const
String | rstrip(chars: String) const
PackedByteArray | sha1_buffer() const
String | sha1_text() const
PackedByteArray | sha256_buffer() const
String | sha256_text() const
float | similarity(text: String) const
String | simplify_path() const
PackedStringArray | split(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const
PackedFloat64Array | split_floats(delimiter: String, allow_empty: bool = true) const
String | strip_edges(left: bool = true, right: bool = true) const
String | strip_escapes() const
String | substr(from: int, len: int = -1) const
PackedByteArray | to_ascii_buffer() const
String | to_camel_case() const
float | to_float() const
int | to_int() const
String | to_kebab_case() const
String | to_lower() const
PackedByteArray | to_multibyte_char_buffer(encoding: String = "") const
String | to_pascal_case() const
String | to_snake_case() const
String | to_upper() const
PackedByteArray | to_utf8_buffer() const
PackedByteArray | to_utf16_buffer() const
PackedByteArray | to_utf32_buffer() const
PackedByteArray | to_wchar_buffer() const
String | trim_prefix(prefix: String) const
String | trim_suffix(suffix: String) const
int | unicode_at(at: int) const
String | uri_decode() const
String | uri_encode() const
String | uri_file_decode() const
String | validate_filename() const
String | validate_node_name() const
String | xml_escape(escape_quotes: bool = false) const
String | xml_unescape() const

## Operators

bool | operator !=(right: String)
bool | operator !=(right: StringName)
String | operator %(right: Variant)
String | operator +(right: String)
String | operator +(right: StringName)
bool | operator <(right: String)
bool | operator <=(right: String)
bool | operator ==(right: String)
bool | operator ==(right: StringName)
bool | operator >(right: String)
bool | operator >=(right: String)
String | operator [](index: int)

---

## Constructor Descriptions

String String() 

Constructs an empty String ("").

---

String String(from: String)

Constructs a String as a copy of the given String.

---

String String(from: NodePath)

Constructs a new String from the given NodePath.

---

String String(from: StringName)

Constructs a new String from the given StringName.

---

## Method Descriptions

bool begins_with(text: String) const 

Returns true if the string begins with the given text. See also ends_with().

---

PackedStringArray bigrams() const 

Returns an array containing the bigrams (pairs of consecutive characters) of this string.

```gdscript
print("Get up!".bigrams()) # Prints ["Ge", "et", "t ", " u", "up", "p!"]
```

---

int bin_to_int() const 

Converts the string representing a binary number into an int. The string may optionally be prefixed with "0b", and an additional - prefix for negative numbers.

```
print("101".bin_to_int())   # Prints 5
print("0b101".bin_to_int()) # Prints 5
print("-0b10".bin_to_int()) # Prints -2
```

```
GD.Print("101".BinToInt());   // Prints 5
GD.Print("0b101".BinToInt()); // Prints 5
GD.Print("-0b10".BinToInt()); // Prints -2
```

---

String c_escape() const 

Returns a copy of the string with special characters escaped using the C language standard.

---

String c_unescape() const 

Returns a copy of the string with escaped characters replaced by their meanings. Supported escape sequences are \', \", \\, \a, \b, \f, \n, \r, \t, \v.

Note: Unlike the GDScript parser, this method doesn't support the \uXXXX escape sequence.

---

String capitalize() const 

Returns a copy of the string with changed appearance. Replaces underscores (_) and hyphens (-) with spaces, adds spaces before uppercase letters in the middle of a word, converts all letters to lowercase, then converts the first one and each one following a space to uppercase.

```
"move_local_x".capitalize()   # Returns "Move Local X"
"sceneFile_path".capitalize() # Returns "Scene File Path"
"2D, FPS, PNG".capitalize()   # Returns "2d, Fps, Png"
"example-name".capitalize()   # Returns "Example Name"
```

```
"move_local_x".Capitalize();   // Returns "Move Local X"
"sceneFile_path".Capitalize(); // Returns "Scene File Path"
"2D, FPS, PNG".Capitalize();   // Returns "2d, Fps, Png"
"example-name".Capitalize();   // Returns "Example Name"
```

---

int casecmp_to(to: String) const 

Performs a case-sensitive comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" and "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order.

If the character comparison reaches the end of one string, but the other string contains more characters, then it will use length as the deciding factor: 1 will be returned if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also nocasecmp_to(), filecasecmp_to(), and naturalcasecmp_to().

---

String chr(code: int) static 

Returns a single Unicode character from the integer code. You may use unicodelookup.com [https://unicodelookup.com/] or unicode.org [https://www.unicode.org/charts/] as points of reference.

```gdscript
print(String.chr(65))     # Prints "A"
print(String.chr(129302)) # Prints "🤖" (robot face emoji)
```

See also unicode_at(), @GDScript.char(), and @GDScript.ord().

---

bool contains(what: String) const 

Returns true if the string contains what. In GDScript, this corresponds to the in operator.

```
print("Node".contains("de")) # Prints true
print("team".contains("I"))  # Prints false
print("I" in "team")         # Prints false
```

```
GD.Print("Node".Contains("de")); // Prints True
GD.Print("team".Contains("I"));  // Prints False
```

If you need to know where what is within the string, use find(). See also containsn().

---

bool containsn(what: String) const 

Returns true if the string contains what, ignoring case.

If you need to know where what is within the string, use findn(). See also contains().

---

int count(what: String, from: int = 0, to: int = 0) const 

Returns the number of occurrences of the substring what between from and to positions. If to is 0, the search continues until the end of the string.

---

int countn(what: String, from: int = 0, to: int = 0) const 

Returns the number of occurrences of the substring what between from and to positions, ignoring case. If to is 0, the search continues until the end of the string.

---

String dedent() const 

Returns a copy of the string with indentation (leading tabs and spaces) removed. See also indent() to add indentation.

---

bool ends_with(text: String) const 

Returns true if the string ends with the given text. See also begins_with().

---

String erase(position: int, chars: int = 1) const 

Returns a string with chars characters erased starting from position. If chars goes beyond the string's length given the specified position, fewer characters will be erased from the returned string. Returns an empty string if either position or chars is negative. Returns the original string unmodified if chars is 0.

---

int filecasecmp_to(to: String) const 

Like naturalcasecmp_to() but prioritizes strings that begin with periods (.) and underscores (_) before any other character. Useful when sorting folders or file names.

To get a bool result from a string comparison, use the == operator instead. See also filenocasecmp_to(), naturalcasecmp_to(), and casecmp_to().

---

int filenocasecmp_to(to: String) const 

Like naturalnocasecmp_to() but prioritizes strings that begin with periods (.) and underscores (_) before any other character. Useful when sorting folders or file names.

To get a bool result from a string comparison, use the == operator instead. See also filecasecmp_to(), naturalnocasecmp_to(), and nocasecmp_to().

---

int find(what: String, from: int = 0) const 

Returns the index of the first occurrence of what in this string, or -1 if there are none. The search's start can be specified with from, continuing to the end of the string.

```
print("Team".find("I")) # Prints -1
print("Potato".find("t"))    # Prints 2
print("Potato".find("t", 3)) # Prints 4
print("Potato".find("t", 5)) # Prints -1
```

```
GD.Print("Team".Find("I")); // Prints -1
GD.Print("Potato".Find("t"));    // Prints 2
GD.Print("Potato".Find("t", 3)); // Prints 4
GD.Print("Potato".Find("t", 5)); // Prints -1
```

Note: If you just want to know whether the string contains what, use contains(). In GDScript, you may also use the in operator.

Note: A negative value of from is converted to a starting index by counting back from the last possible index with enough space to find what.

---

int findn(what: String, from: int = 0) const 

Returns the index of the first case-insensitive occurrence of what in this string, or -1 if there are none. The starting search index can be specified with from, continuing to the end of the string.

---

String format(values: Variant, placeholder: String = "{_}") const 

Formats the string by replacing all occurrences of placeholder with the elements of values.

values can be a Dictionary, an Array, or an Object. Any underscores in placeholder will be replaced with the corresponding keys in advance. Array elements use their index as keys.

```gdscript
# Prints "Waiting for Godot is a play by Samuel Beckett, and Godot Engine is named after it."
var use_array_values = "Waiting for {0} is a play by {1}, and {0} Engine is named after it."
print(use_array_values.format(["Godot", "Samuel Beckett"]))
# Prints "User 42 is Godot."
print("User {id} is {name}.".format({"id": 42, "name": "Godot"}))
```

Some additional handling is performed when values is an Array. If placeholder does not contain an underscore, the elements of the values array will be used to replace one occurrence of the placeholder in order; If an element of values is another 2-element array, it'll be interpreted as a key-value pair.

```gdscript
# Prints "User 42 is Godot."
print("User {} is {}.".format([42, "Godot"], "{}"))
print("User {id} is {name}.".format([["id", 42], ["name", "Godot"]]))
```

When passing an Object, the property names from Object.get_property_list() are used as keys.

```gdscript
# Prints "Visible true, position (0, 0)"
var node = Node2D.new()
print("Visible {visible}, position {position}".format(node))
```

See also the GDScript format string tutorial.

Note: Each replacement is done sequentially for each element of values, not all at once. This means that if any element is inserted and it contains another placeholder, it may be changed by the next replacement. While this can be very useful, it often causes unexpected results. If not necessary, make sure values's elements do not contain placeholders.

```gdscript
print("{0} {1}".format(["{1}", "x"]))           # Prints "x x"
print("{0} {1}".format(["x", "{0}"]))           # Prints "x {0}"
print("{a} {b}".format({"a": "{b}", "b": "c"})) # Prints "c c"
print("{a} {b}".format({"b": "c", "a": "{b}"})) # Prints "{b} c"
```

Note: In C#, it's recommended to interpolate strings with "$" [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated], instead.

---

String get_base_dir() const 

If the string is a valid file path, returns the base directory name.

```gdscript
var dir_path = "/path/to/file.txt".get_base_dir() # dir_path is "/path/to"
```

---

String get_basename() const 

If the string is a valid file path, returns the full file path, without the extension.

```gdscript
var base = "/path/to/file.txt".get_basename() # base is "/path/to/file"
```

---

String get_extension() const 

If the string is a valid file name or path, returns the file extension without the leading period (.). Otherwise, returns an empty string.

```gdscript
var a = "/path/to/file.txt".get_extension() # a is "txt"
var b = "cool.txt".get_extension()          # b is "txt"
var c = "cool.font.tres".get_extension()    # c is "tres"
var d = ".pack1".get_extension()            # d is "pack1"
var e = "file.txt.".get_extension()  # e is ""
var f = "file.txt..".get_extension() # f is ""
var g = "txt".get_extension()        # g is ""
var h = "".get_extension()           # h is ""
```

---

String get_file() const 

If the string is a valid file path, returns the file name, including the extension.

```gdscript
var file = "/path/to/icon.png".get_file() # file is "icon.png"
```

---

String get_slice(delimiter: String, slice: int) const 

Splits the string using a delimiter and returns the substring at index slice. Returns the original string if delimiter does not occur in the string. Returns an empty string if the slice does not exist.

This is faster than split(), if you only need one or two substrings.

```gdscript
print("i/am/example/hi".get_slice("/", 2)) # Prints "example"
```

---

int get_slice_count(delimiter: String) const 

Returns the total number of slices when the string is split with the given delimiter (see split()).

Use get_slice() to extract a specific slice.

```gdscript
print("i/am/example/string".get_slice_count("/")) # Prints '4'.
print("i am example string".get_slice_count("/")) # Prints '1'.
```

---

String get_slicec(delimiter: int, slice: int) const 

Splits the string using a Unicode character with code delimiter and returns the substring at index slice. Returns an empty string if the slice does not exist.

This is faster than split(), if you only need one or two substrings.

This is a Unicode version of get_slice().

---

int hash() const 

Returns the 32-bit hash value representing the string's contents.

Note: Strings with equal hash values are not guaranteed to be the same, as a result of hash collisions. On the contrary, strings with different hash values are guaranteed to be different.

---

PackedByteArray hex_decode() const 

Decodes a hexadecimal string as a PackedByteArray.

```
var text = "hello world"
var encoded = text.to_utf8_buffer().hex_encode() # outputs "68656c6c6f20776f726c64"
print(encoded.hex_decode().get_string_from_utf8())
```

```
var text = "hello world";
var encoded = text.ToUtf8Buffer().HexEncode(); // outputs "68656c6c6f20776f726c64"
GD.Print(encoded.HexDecode().GetStringFromUtf8());
```

---

int hex_to_int() const 

Converts the string representing a hexadecimal number into an int. The string may be optionally prefixed with "0x", and an additional - prefix for negative numbers.

```
print("0xff".hex_to_int()) # Prints 255
print("ab".hex_to_int())   # Prints 171
```

```
GD.Print("0xff".HexToInt()); // Prints 255
GD.Print("ab".HexToInt());   // Prints 171
```

---

String humanize_size(size: int) static 

Converts size which represents a number of bytes into a human-readable form.

The result is in IEC prefix format [https://en.wikipedia.org/wiki/Binary_prefix#IEC_prefixes], which may end in either "B", "KiB", "MiB", "GiB", "TiB", "PiB", or "EiB".

---

String indent(prefix: String) const 

Indents every line of the string with the given prefix. Empty lines are not indented. See also dedent() to remove indentation.

For example, the string can be indented with two tabulations using "\t\t", or four spaces using "    ".

---

String insert(position: int, what: String) const 

Inserts what at the given position in the string.

---

bool is_absolute_path() const 

Returns true if the string is a path to a file or directory, and its starting point is explicitly defined. This method is the opposite of is_relative_path().

This includes all paths starting with "res://", "user://", "C:\", "/", etc.

---

bool is_empty() const 

Returns true if the string's length is 0 (""). See also length().

---

bool is_relative_path() const 

Returns true if the string is a path, and its starting point is dependent on context. The path could begin from the current directory, or the current Node (if the string is derived from a NodePath), and may sometimes be prefixed with "./". This method is the opposite of is_absolute_path().

---

bool is_subsequence_of(text: String) const 

Returns true if all characters of this string can be found in text in their original order. This is not the same as contains().

```gdscript
var text = "Wow, incredible!"
print("inedible".is_subsequence_of(text)) # Prints true
print("Word!".is_subsequence_of(text))    # Prints true
print("Window".is_subsequence_of(text))   # Prints false
print("".is_subsequence_of(text))         # Prints true
```

---

bool is_subsequence_ofn(text: String) const 

Returns true if all characters of this string can be found in text in their original order, ignoring case. This is not the same as containsn().

---

bool is_valid_ascii_identifier() const 

Returns true if this string is a valid ASCII identifier. A valid ASCII identifier may contain only letters, digits, and underscores (_), and the first character may not be a digit.

```gdscript
print("node_2d".is_valid_ascii_identifier())    # Prints true
print("TYPE_FLOAT".is_valid_ascii_identifier()) # Prints true
print("1st_method".is_valid_ascii_identifier()) # Prints false
print("MyMethod#2".is_valid_ascii_identifier()) # Prints false
```

See also is_valid_unicode_identifier().

---

bool is_valid_filename() const 

Returns true if this string is a valid file name. A valid file name cannot be empty, begin or end with space characters, or contain characters that are not allowed (: / \ ? * " | % < >).

---

bool is_valid_float() const 

Returns true if this string represents a valid floating-point number. A valid float may contain only digits, one decimal point (.), and the exponent letter (e). It may also be prefixed with a positive (+) or negative (-) sign. Any valid integer is also a valid float (see is_valid_int()). See also to_float().

```gdscript
print("1.7".is_valid_float())   # Prints true
print("24".is_valid_float())    # Prints true
print("7e3".is_valid_float())   # Prints true
print("Hello".is_valid_float()) # Prints false
```

---

bool is_valid_hex_number(with_prefix: bool = false) const 

Returns true if this string is a valid hexadecimal number. A valid hexadecimal number only contains digits or letters A to F (either uppercase or lowercase), and may be prefixed with a positive (+) or negative (-) sign.

If with_prefix is true, the hexadecimal number needs to prefixed by "0x" to be considered valid.

```gdscript
print("A08E".is_valid_hex_number())    # Prints true
print("-AbCdEf".is_valid_hex_number()) # Prints true
print("2.5".is_valid_hex_number())     # Prints false
print("0xDEADC0DE".is_valid_hex_number(true)) # Prints true
```

---

bool is_valid_html_color() const 

Returns true if this string is a valid color in hexadecimal HTML notation. The string must be a hexadecimal value (see is_valid_hex_number()) of either 3, 4, 6 or 8 digits, and may be prefixed by a hash sign (#). Other HTML notations for colors, such as names or hsl(), are not considered valid. See also Color.html().

---

bool is_valid_identifier() const 

Deprecated: Use is_valid_ascii_identifier() instead.

Returns true if this string is a valid identifier. A valid identifier may contain only letters, digits and underscores (_), and the first character may not be a digit.

```gdscript
print("node_2d".is_valid_identifier())    # Prints true
print("TYPE_FLOAT".is_valid_identifier()) # Prints true
print("1st_method".is_valid_identifier()) # Prints false
print("MyMethod#2".is_valid_identifier()) # Prints false
```

---

bool is_valid_int() const 

Returns true if this string represents a valid integer. A valid integer only contains digits, and may be prefixed with a positive (+) or negative (-) sign. See also to_int().

```gdscript
print("7".is_valid_int())    # Prints true
print("1.65".is_valid_int()) # Prints false
print("Hi".is_valid_int())   # Prints false
print("+3".is_valid_int())   # Prints true
print("-12".is_valid_int())  # Prints true
```

---

bool is_valid_ip_address() const 

Returns true if this string represents a well-formatted IPv4 or IPv6 address. This method considers reserved IP addresses [https://en.wikipedia.org/wiki/Reserved_IP_addresses] such as "0.0.0.0" and "ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff" as valid.

---

bool is_valid_unicode_identifier() const 

Returns true if this string is a valid Unicode identifier.

A valid Unicode identifier must begin with a Unicode character of class XID_Start or "_", and may contain Unicode characters of class XID_Continue in the other positions.

```gdscript
print("node_2d".is_valid_unicode_identifier())      # Prints true
print("1st_method".is_valid_unicode_identifier())   # Prints false
print("MyMethod#2".is_valid_unicode_identifier())   # Prints false
print("állóképesség".is_valid_unicode_identifier()) # Prints true
print("выносливость".is_valid_unicode_identifier()) # Prints true
print("体力".is_valid_unicode_identifier())         # Prints true
```

See also is_valid_ascii_identifier().

Note: This method checks identifiers the same way as GDScript. See TextServer.is_valid_identifier() for more advanced checks.

---

String join(parts: PackedStringArray) const 

Returns the concatenation of parts' elements, with each element separated by the string calling this method. This method is the opposite of split().

```
var fruits = ["Apple", "Orange", "Pear", "Kiwi"]
print(", ".join(fruits))  # Prints "Apple, Orange, Pear, Kiwi"
print("---".join(fruits)) # Prints "Apple---Orange---Pear---Kiwi"
```

```
string[] fruits = ["Apple", "Orange", "Pear", "Kiwi"];
// In C#, this method is static.
GD.Print(string.Join(", ", fruits));  // Prints "Apple, Orange, Pear, Kiwi"
GD.Print(string.Join("---", fruits)); // Prints "Apple---Orange---Pear---Kiwi"
```

---

String json_escape() const 

Returns a copy of the string with special characters escaped using the JSON standard. Because it closely matches the C standard, it is possible to use c_unescape() to unescape the string, if necessary.

---

String left(length: int) const 

Returns the first length characters from the beginning of the string. If length is negative, strips the last length characters from the string's end.

```gdscript
print("Hello World!".left(3))  # Prints "Hel"
print("Hello World!".left(-4)) # Prints "Hello Wo"
```

---

int length() const 

Returns the number of characters in the string. Empty strings ("") always return 0. See also is_empty().

---

String lpad(min_length: int, character: String = " ") const 

Formats the string to be at least min_length long by adding characters to the left of the string, if necessary. See also rpad().

---

String lstrip(chars: String) const 

Removes a set of characters defined in chars from the string's beginning. See also rstrip().

Note: chars is not a prefix. Use trim_prefix() to remove a single prefix, rather than a set of characters.

---

bool match(expr: String) const 

Does a simple expression match (also called "glob" or "globbing"), where * matches zero or more arbitrary characters and ? matches any single character except a period (.). An empty string or empty expression always evaluates to false.

---

bool matchn(expr: String) const 

Does a simple case-insensitive expression match, where * matches zero or more arbitrary characters and ? matches any single character except a period (.). An empty string or empty expression always evaluates to false.

---

PackedByteArray md5_buffer() const 

Returns the MD5 hash [https://en.wikipedia.org/wiki/MD5] of the string as a PackedByteArray.

---

String md5_text() const 

Returns the MD5 hash [https://en.wikipedia.org/wiki/MD5] of the string as another String.

---

int naturalcasecmp_to(to: String) const 

Performs a case-sensitive, natural order comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" or "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order.

When used for sorting, natural order comparison orders sequences of numbers by the combined value of each digit as is often expected, instead of the single digit's value. A sorted sequence of numbered strings will be ["1", "2", "3", ...], not ["1", "10", "2", "3", ...].

If the character comparison reaches the end of one string, but the other string contains more characters, then it will use length as the deciding factor: 1 will be returned if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also naturalnocasecmp_to(), filecasecmp_to(), and nocasecmp_to().

---

int naturalnocasecmp_to(to: String) const 

Performs a case-insensitive, natural order comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" or "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order. Internally, lowercase characters are converted to uppercase for the comparison.

When used for sorting, natural order comparison orders sequences of numbers by the combined value of each digit as is often expected, instead of the single digit's value. A sorted sequence of numbered strings will be ["1", "2", "3", ...], not ["1", "10", "2", "3", ...].

If the character comparison reaches the end of one string, but the other string contains more characters, then it will use length as the deciding factor: 1 will be returned if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also naturalcasecmp_to(), filenocasecmp_to(), and casecmp_to().

---

int nocasecmp_to(to: String) const 

Performs a case-insensitive comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" or "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order. Internally, lowercase characters are converted to uppercase for the comparison.

If the character comparison reaches the end of one string, but the other string contains more characters, then it will use length as the deciding factor: 1 will be returned if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also casecmp_to(), filenocasecmp_to(), and naturalnocasecmp_to().

---

String num(number: float, decimals: int = -1) static 

Converts a float to a string representation of a decimal number, with the number of decimal places specified in decimals.

If decimals is -1 as by default, the string representation may only have up to 14 significant digits, with digits before the decimal point having priority over digits after.

Trailing zeros are not included in the string. The last digit is rounded, not truncated.

```gdscript
String.num(3.141593)     # Returns "3.141593"
String.num(3.141593, 3)  # Returns "3.142"
String.num(3.14159300)   # Returns "3.141593"
# Here, the last digit will be rounded up,
# which reduces the total digit count, since trailing zeros are removed:
String.num(42.129999, 5) # Returns "42.13"
# If `decimals` is not specified, the maximum number of significant digits is 14:
String.num(-0.0000012345432123454321)     # Returns "-0.00000123454321"
String.num(-10000.0000012345432123454321) # Returns "-10000.0000012345"
```

---

String num_int64(number: int, base: int = 10, capitalize_hex: bool = false) static 

Converts the given number to a string representation, with the given base.

By default, base is set to decimal (10). Other common bases in programming include binary (2), octal [https://en.wikipedia.org/wiki/Octal] (8), hexadecimal (16).

If capitalize_hex is true, digits higher than 9 are represented in uppercase.

---

String num_scientific(number: float) static 

Converts the given number to a string representation, in scientific notation.

```
var n = -5.2e8
print(n)                        # Prints -520000000
print(String.num_scientific(n)) # Prints -5.2e+08
```

```
// This method is not implemented in C#.
// Use `string.ToString()` with "e" to achieve similar results.
var n = -5.2e8f;
GD.Print(n);                // Prints -520000000
GD.Print(n.ToString("e1")); // Prints -5.2e+008
```

Note: In C#, this method is not implemented. To achieve similar results, see C#'s Standard numeric format strings [https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings].

---

String num_uint64(number: int, base: int = 10, capitalize_hex: bool = false) static 

Converts the given unsigned int to a string representation, with the given base.

By default, base is set to decimal (10). Other common bases in programming include binary (2), octal [https://en.wikipedia.org/wiki/Octal] (8), hexadecimal (16).

If capitalize_hex is true, digits higher than 9 are represented in uppercase.

---

String pad_decimals(digits: int) const 

Formats the string representing a number to have an exact number of digits after the decimal point.

---

String pad_zeros(digits: int) const 

Formats the string representing a number to have an exact number of digits before the decimal point.

---

String path_join(path: String) const 

Concatenates path at the end of the string as a subpath, adding / if necessary.

Example: "this/is".path_join("path") == "this/is/path".

---

String remove_char(what: int) const 

Removes all occurrences of the Unicode character with code what. Faster version of replace() when the key is only one character long and the replacement is "".

---

String remove_chars(chars: String) const 

Removes all occurrences of the characters in chars. See also remove_char().

---

String repeat(count: int) const 

Repeats this string a number of times. count needs to be greater than 0. Otherwise, returns an empty string.

---

String replace(what: String, forwhat: String) const 

Replaces all occurrences of what inside the string with the given forwhat.

---

String replace_char(key: int, with: int) const 

Replaces all occurrences of the Unicode character with code key with the Unicode character with code with. Faster version of replace() when the key is only one character long. To get a single character use "X".unicode_at(0) (note that some strings, like compound letters and emoji, can be composed of multiple unicode codepoints, and will not work with this method, use length() to make sure).

---

String replace_chars(keys: String, with: int) const 

Replaces any occurrence of the characters in keys with the Unicode character with code with. See also replace_char().

---

String replacen(what: String, forwhat: String) const 

Replaces all case-insensitive occurrences of what inside the string with the given forwhat.

---

String reverse() const 

Returns the copy of this string in reverse order. This operation works on unicode codepoints, rather than sequences of codepoints, and may break things like compound letters or emojis.

---

int rfind(what: String, from: int = -1) const 

Returns the index of the last occurrence of what in this string, or -1 if there are none. The search's start can be specified with from, continuing to the beginning of the string. This method is the reverse of find().

Note: A negative value of from is converted to a starting index by counting back from the last possible index with enough space to find what.

Note: A value of from that is greater than the last possible index with enough space to find what is considered out-of-bounds, and returns -1.

---

int rfindn(what: String, from: int = -1) const 

Returns the index of the last case-insensitive occurrence of what in this string, or -1 if there are none. The starting search index can be specified with from, continuing to the beginning of the string. This method is the reverse of findn().

---

String right(length: int) const 

Returns the last length characters from the end of the string. If length is negative, strips the first length characters from the string's beginning.

```gdscript
print("Hello World!".right(3))  # Prints "ld!"
print("Hello World!".right(-4)) # Prints "o World!"
```

---

String rpad(min_length: int, character: String = " ") const 

Formats the string to be at least min_length long, by adding characters to the right of the string, if necessary. See also lpad().

---

PackedStringArray rsplit(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const 

Splits the string using a delimiter and returns an array of the substrings, starting from the end of the string. The splits in the returned array appear in the same order as the original string. If delimiter is an empty string, each substring will be a single character.

If allow_empty is false, empty strings between adjacent delimiters are excluded from the array.

If maxsplit is greater than 0, the number of splits may not exceed maxsplit. By default, the entire string is split, which is mostly identical to split().

```
var some_string = "One,Two,Three,Four"
var some_array = some_string.rsplit(",", true, 1)
print(some_array.size()) # Prints 2
print(some_array[0])     # Prints "One,Two,Three"
print(some_array[1])     # Prints "Four"
```

```
// In C#, there is no String.RSplit() method.
```

---

String rstrip(chars: String) const 

Removes a set of characters defined in chars from the string's end. See also lstrip().

Note: chars is not a suffix. Use trim_suffix() to remove a single suffix, rather than a set of characters.

---

PackedByteArray sha1_buffer() const 

Returns the SHA-1 [https://en.wikipedia.org/wiki/SHA-1] hash of the string as a PackedByteArray.

---

String sha1_text() const 

Returns the SHA-1 [https://en.wikipedia.org/wiki/SHA-1] hash of the string as another String.

---

PackedByteArray sha256_buffer() const 

Returns the SHA-256 [https://en.wikipedia.org/wiki/SHA-2] hash of the string as a PackedByteArray.

---

String sha256_text() const 

Returns the SHA-256 [https://en.wikipedia.org/wiki/SHA-2] hash of the string as another String.

---

float similarity(text: String) const 

Returns the similarity index (Sørensen-Dice coefficient [https://en.wikipedia.org/wiki/S%C3%B8rensen%E2%80%93Dice_coefficient]) of this string compared to another. A result of 1.0 means totally similar, while 0.0 means totally dissimilar.

```gdscript
print("ABC123".similarity("ABC123")) # Prints 1.0
print("ABC123".similarity("XYZ456")) # Prints 0.0
print("ABC123".similarity("123ABC")) # Prints 0.8
print("ABC123".similarity("abc123")) # Prints 0.4
```

---

String simplify_path() const 

If the string is a valid file path, converts the string into a canonical path. This is the shortest possible path, without "./", and all the unnecessary ".." and "/".

```gdscript
var simple_path = "./path/to///../file".simplify_path()
print(simple_path) # Prints "path/file"
```

---

PackedStringArray split(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const 

Splits the string using a delimiter and returns an array of the substrings. If delimiter is an empty string, each substring will be a single character. This method is the opposite of join().

If allow_empty is false, empty strings between adjacent delimiters are excluded from the array.

If maxsplit is greater than 0, the number of splits may not exceed maxsplit. By default, the entire string is split.

```
var some_array = "One,Two,Three,Four".split(",", true, 2)
print(some_array.size()) # Prints 3
print(some_array[0])     # Prints "One"
print(some_array[1])     # Prints "Two"
print(some_array[2])     # Prints "Three,Four"
```

```
// C#'s `Split()` does not support the `maxsplit` parameter.
var someArray = "One,Two,Three".Split(",");
GD.Print(someArray[0]); // Prints "One"
GD.Print(someArray[1]); // Prints "Two"
GD.Print(someArray[2]); // Prints "Three"
```

Note: If you only need one substring from the array, consider using get_slice() which is faster. If you need to split strings with more complex rules, use the RegEx class instead.

---

PackedFloat64Array split_floats(delimiter: String, allow_empty: bool = true) const 

Splits the string into floats by using a delimiter and returns a PackedFloat64Array.

If allow_empty is false, empty or invalid float conversions between adjacent delimiters are excluded.

```gdscript
var a = "1,2,4.5".split_floats(",")         # a is [1.0, 2.0, 4.5]
var c = "1| ||4.5".split_floats("|")        # c is [1.0, 0.0, 0.0, 4.5]
var b = "1| ||4.5".split_floats("|", false) # b is [1.0, 4.5]
```

---

String strip_edges(left: bool = true, right: bool = true) const 

Strips all non-printable characters from the beginning and the end of the string. These include spaces, tabulations (\t), and newlines (\n \r).

If left is false, ignores the string's beginning. Likewise, if right is false, ignores the string's end.

---

String strip_escapes() const 

Strips all escape characters from the string. These include all non-printable control characters of the first page of the ASCII table (values from 0 to 31), such as tabulation (\t) and newline (\n, \r) characters, but not spaces.

---

String substr(from: int, len: int = -1) const 

Returns part of the string from the position from with length len. If len is -1 (as by default), returns the rest of the string starting from the given position.

---

PackedByteArray to_ascii_buffer() const 

Converts the string to an ASCII [https://en.wikipedia.org/wiki/ASCII]/Latin-1 encoded PackedByteArray. This method is slightly faster than to_utf8_buffer(), but replaces all unsupported characters with spaces. This is the inverse of PackedByteArray.get_string_from_ascii().

---

String to_camel_case() const 

Returns the string converted to camelCase.

---

float to_float() const 

Converts the string representing a decimal number into a float. This method stops on the first non-number character, except the first decimal point (.) and the exponent letter (e). See also is_valid_float().

```gdscript
var a = "12.35".to_float()  # a is 12.35
var b = "1.2.3".to_float()  # b is 1.2
var c = "12xy3".to_float()  # c is 12.0
var d = "1e3".to_float()    # d is 1000.0
var e = "Hello!".to_float() # e is 0.0
```

---

int to_int() const 

Converts the string representing an integer number into an int. This method removes any non-number character and stops at the first decimal point (.). See also is_valid_int().

```gdscript
var a = "123".to_int()    # a is 123
var b = "x1y2z3".to_int() # b is 123
var c = "-1.2.3".to_int() # c is -1
var d = "Hello!".to_int() # d is 0
```

---

String to_kebab_case() const 

Returns the string converted to kebab-case.

Note: Numbers followed by a single letter are not separated in the conversion to keep some words (such as "2D") together.

```
"Node2D".to_kebab_case()               # Returns "node-2d"
"2nd place".to_kebab_case()            # Returns "2-nd-place"
"Texture3DAssetFolder".to_kebab_case() # Returns "texture-3d-asset-folder"
```

```
"Node2D".ToKebabCase();               // Returns "node-2d"
"2nd place".ToKebabCase();            // Returns "2-nd-place"
"Texture3DAssetFolder".ToKebabCase(); // Returns "texture-3d-asset-folder"
```

---

String to_lower() const 

Returns the string converted to lowercase.

---

PackedByteArray to_multibyte_char_buffer(encoding: String = "") const 

Converts the string to system multibyte code page encoded PackedByteArray. If conversion fails, empty array is returned.

The values permitted for encoding are system dependent. If encoding is empty string, system default encoding is used.

- For Windows, see Code Page Identifiers [https://learn.microsoft.com/en-us/windows/win32/Intl/code-page-identifiers] .NET names.
- For macOS and Linux/BSD, see libiconv library documentation and iconv --list for a list of supported encodings.

---

String to_pascal_case() const 

Returns the string converted to PascalCase.

---

String to_snake_case() const 

Returns the string converted to snake_case.

Note: Numbers followed by a single letter are not separated in the conversion to keep some words (such as "2D") together.

```
"Node2D".to_snake_case()               # Returns "node_2d"
"2nd place".to_snake_case()            # Returns "2_nd_place"
"Texture3DAssetFolder".to_snake_case() # Returns "texture_3d_asset_folder"
```

```
"Node2D".ToSnakeCase();               // Returns "node_2d"
"2nd place".ToSnakeCase();            // Returns "2_nd_place"
"Texture3DAssetFolder".ToSnakeCase(); // Returns "texture_3d_asset_folder"
```

---

String to_upper() const 

Returns the string converted to UPPERCASE.

---

PackedByteArray to_utf8_buffer() const 

Converts the string to a UTF-8 [https://en.wikipedia.org/wiki/UTF-8] encoded PackedByteArray. This method is slightly slower than to_ascii_buffer(), but supports all UTF-8 characters. For most cases, prefer using this method. This is the inverse of PackedByteArray.get_string_from_utf8().

---

PackedByteArray to_utf16_buffer() const 

Converts the string to a UTF-16 [https://en.wikipedia.org/wiki/UTF-16] encoded PackedByteArray. This is the inverse of PackedByteArray.get_string_from_utf16().

---

PackedByteArray to_utf32_buffer() const 

Converts the string to a UTF-32 [https://en.wikipedia.org/wiki/UTF-32] encoded PackedByteArray. This is the inverse of PackedByteArray.get_string_from_utf32().

---

PackedByteArray to_wchar_buffer() const 

Converts the string to a wide character [https://en.wikipedia.org/wiki/Wide_character] (wchar_t, UTF-16 on Windows, UTF-32 on other platforms) encoded PackedByteArray. This is the inverse of PackedByteArray.get_string_from_wchar().

---

String trim_prefix(prefix: String) const 

Removes the given prefix from the start of the string, or returns the string unchanged.

---

String trim_suffix(suffix: String) const 

Removes the given suffix from the end of the string, or returns the string unchanged.

---

int unicode_at(at: int) const 

Returns the character code at position at.

See also chr(), @GDScript.char(), and @GDScript.ord().

---

String uri_decode() const 

Decodes the string from its URL-encoded format. This method is meant to properly decode the parameters in a URL when receiving an HTTP request. See also uri_encode().

```
var url = "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
print(url.uri_decode()) # Prints "$DOCS_URL/?highlight=Godot Engine:docs"
```

```
var url = "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
GD.Print(url.URIDecode()) // Prints "$DOCS_URL/?highlight=Godot Engine:docs"
```

Note: This method decodes + as space.

---

String uri_encode() const 

Encodes the string to URL-friendly format. This method is meant to properly encode the parameters in a URL when sending an HTTP request. See also uri_decode().

```
var prefix = "$DOCS_URL/?highlight="
var url = prefix + "Godot Engine:docs".uri_encode()
print(url) # Prints "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
```

```
var prefix = "$DOCS_URL/?highlight=";
var url = prefix + "Godot Engine:docs".URIEncode();
GD.Print(url); // Prints "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
```

---

String uri_file_decode() const 

Decodes the file path from its URL-encoded format. Unlike uri_decode() this method leaves + as is.

---

String validate_filename() const 

Returns a copy of the string with all characters that are not allowed in is_valid_filename() replaced with underscores.

---

String validate_node_name() const 

Returns a copy of the string with all characters that are not allowed in Node.name (. : @ / " %) replaced with underscores.

---

String xml_escape(escape_quotes: bool = false) const 

Returns a copy of the string with special characters escaped using the XML standard. If escape_quotes is true, the single quote (') and double quote (") characters are also escaped.

---

String xml_unescape() const 

Returns a copy of the string with escaped characters replaced by their meanings according to the XML standard.

---

## Operator Descriptions

bool operator !=(right: String) 

Returns true if both strings do not contain the same sequence of characters.

---

bool operator !=(right: StringName) 

Returns true if this String is not equivalent to the given StringName.

---

String operator %(right: Variant) 

Formats the String, replacing the placeholders with one or more parameters. To pass multiple parameters, right needs to be an Array.

```gdscript
print("I caught %d fishes!" % 2) # Prints "I caught 2 fishes!"
var my_message = "Travelling to %s, at %2.2f km/h."
var location = "Deep Valley"
var speed = 40.3485
print(my_message % [location, speed]) # Prints "Travelling to Deep Valley, at 40.35 km/h."
```

For more information, see the GDScript format strings tutorial.

Note: In C#, this operator is not available. Instead, see how to interpolate strings with "$" [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated].

---

String operator +(right: String) 

Appends right at the end of this String, also known as a string concatenation.

---

String operator +(right: StringName) 

Appends right at the end of this String, returning a String. This is also known as a string concatenation.

---

bool operator <(right: String) 

Returns true if the left String comes before right in Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters], which roughly matches the alphabetical order. Useful for sorting.

---

bool operator <=(right: String) 

Returns true if the left String comes before right in Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters], which roughly matches the alphabetical order, or if both are equal.

---

bool operator ==(right: String) 

Returns true if both strings contain the same sequence of characters.

---

bool operator ==(right: StringName) 

Returns true if this String is equivalent to the given StringName.

---

bool operator >(right: String) 

Returns true if the left String comes after right in Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters], which roughly matches the alphabetical order. Useful for sorting.

---

bool operator >=(right: String) 

Returns true if the left String comes after right in Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters], which roughly matches the alphabetical order, or if both are equal.

---

String operator [](index: int) 

Returns a new String that only contains the character at index. Indices start from 0. If index is greater or equal to 0, the character is fetched starting from the beginning of the string. If index is a negative value, it is fetched starting from the end. Accessing a string out-of-bounds will cause a run-time error, pausing the project execution if run from the editor.
# StringName

A built-in type for unique strings.

## Description

StringNames are immutable strings designed for general-purpose representation of unique names (also called "string interning"). Two StringNames with the same value are the same object. Comparing them is extremely fast compared to regular Strings.

You will usually pass a String to methods expecting a StringName and it will be automatically converted (often at compile time), but in rare cases you can construct a StringName ahead of time with the StringName constructor or, in GDScript, the literal syntax &"example". Manually constructing a StringName allows you to control when the conversion from String occurs or to use the literal and prevent conversions entirely.

See also NodePath, which is a similar concept specifically designed to store pre-parsed scene tree paths.

All of String's methods are available in this class too. They convert the StringName into a string, and they also return a string. This is highly inefficient and should only be used if the string is desired.

Note: In C#, an explicit conversion to System.String is required to use the methods listed on this page. Use the ToString() method to cast a StringName to a string, and then use the equivalent methods in System.String or StringExtensions.

Note: In a boolean context, a StringName will evaluate to false if it is empty (StringName("")). Otherwise, a StringName will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Constructors

StringName | StringName()
StringName | StringName(from: StringName)
StringName | StringName(from: String)

## Methods

bool | begins_with(text: String) const
PackedStringArray | bigrams() const
int | bin_to_int() const
String | c_escape() const
String | c_unescape() const
String | capitalize() const
int | casecmp_to(to: String) const
bool | contains(what: String) const
bool | containsn(what: String) const
int | count(what: String, from: int = 0, to: int = 0) const
int | countn(what: String, from: int = 0, to: int = 0) const
String | dedent() const
bool | ends_with(text: String) const
String | erase(position: int, chars: int = 1) const
int | filecasecmp_to(to: String) const
int | filenocasecmp_to(to: String) const
int | find(what: String, from: int = 0) const
int | findn(what: String, from: int = 0) const
String | format(values: Variant, placeholder: String = "{_}") const
String | get_base_dir() const
String | get_basename() const
String | get_extension() const
String | get_file() const
String | get_slice(delimiter: String, slice: int) const
int | get_slice_count(delimiter: String) const
String | get_slicec(delimiter: int, slice: int) const
int | hash() const
PackedByteArray | hex_decode() const
int | hex_to_int() const
String | indent(prefix: String) const
String | insert(position: int, what: String) const
bool | is_absolute_path() const
bool | is_empty() const
bool | is_relative_path() const
bool | is_subsequence_of(text: String) const
bool | is_subsequence_ofn(text: String) const
bool | is_valid_ascii_identifier() const
bool | is_valid_filename() const
bool | is_valid_float() const
bool | is_valid_hex_number(with_prefix: bool = false) const
bool | is_valid_html_color() const
bool | is_valid_identifier() const
bool | is_valid_int() const
bool | is_valid_ip_address() const
bool | is_valid_unicode_identifier() const
String | join(parts: PackedStringArray) const
String | json_escape() const
String | left(length: int) const
int | length() const
String | lpad(min_length: int, character: String = " ") const
String | lstrip(chars: String) const
bool | match(expr: String) const
bool | matchn(expr: String) const
PackedByteArray | md5_buffer() const
String | md5_text() const
int | naturalcasecmp_to(to: String) const
int | naturalnocasecmp_to(to: String) const
int | nocasecmp_to(to: String) const
String | pad_decimals(digits: int) const
String | pad_zeros(digits: int) const
String | path_join(path: String) const
String | remove_char(what: int) const
String | remove_chars(chars: String) const
String | repeat(count: int) const
String | replace(what: String, forwhat: String) const
String | replace_char(key: int, with: int) const
String | replace_chars(keys: String, with: int) const
String | replacen(what: String, forwhat: String) const
String | reverse() const
int | rfind(what: String, from: int = -1) const
int | rfindn(what: String, from: int = -1) const
String | right(length: int) const
String | rpad(min_length: int, character: String = " ") const
PackedStringArray | rsplit(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const
String | rstrip(chars: String) const
PackedByteArray | sha1_buffer() const
String | sha1_text() const
PackedByteArray | sha256_buffer() const
String | sha256_text() const
float | similarity(text: String) const
String | simplify_path() const
PackedStringArray | split(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const
PackedFloat64Array | split_floats(delimiter: String, allow_empty: bool = true) const
String | strip_edges(left: bool = true, right: bool = true) const
String | strip_escapes() const
String | substr(from: int, len: int = -1) const
PackedByteArray | to_ascii_buffer() const
String | to_camel_case() const
float | to_float() const
int | to_int() const
String | to_kebab_case() const
String | to_lower() const
PackedByteArray | to_multibyte_char_buffer(encoding: String = "") const
String | to_pascal_case() const
String | to_snake_case() const
String | to_upper() const
PackedByteArray | to_utf8_buffer() const
PackedByteArray | to_utf16_buffer() const
PackedByteArray | to_utf32_buffer() const
PackedByteArray | to_wchar_buffer() const
String | trim_prefix(prefix: String) const
String | trim_suffix(suffix: String) const
int | unicode_at(at: int) const
String | uri_decode() const
String | uri_encode() const
String | uri_file_decode() const
String | validate_filename() const
String | validate_node_name() const
String | xml_escape(escape_quotes: bool = false) const
String | xml_unescape() const

## Operators

bool | operator !=(right: String)
bool | operator !=(right: StringName)
String | operator %(right: Variant)
String | operator +(right: String)
String | operator +(right: StringName)
bool | operator <(right: StringName)
bool | operator <=(right: StringName)
bool | operator ==(right: String)
bool | operator ==(right: StringName)
bool | operator >(right: StringName)
bool | operator >=(right: StringName)

---

## Constructor Descriptions

StringName StringName() 

Constructs an empty StringName.

---

StringName StringName(from: StringName)

Constructs a StringName as a copy of the given StringName.

---

StringName StringName(from: String)

Creates a new StringName from the given String. In GDScript, StringName("example") is equivalent to &"example".

---

## Method Descriptions

bool begins_with(text: String) const 

Returns true if the string begins with the given text. See also ends_with().

---

PackedStringArray bigrams() const 

Returns an array containing the bigrams (pairs of consecutive characters) of this string.

```gdscript
print("Get up!".bigrams()) # Prints ["Ge", "et", "t ", " u", "up", "p!"]
```

---

int bin_to_int() const 

Converts the string representing a binary number into an int. The string may optionally be prefixed with "0b", and an additional - prefix for negative numbers.

```
print("101".bin_to_int())   # Prints 5
print("0b101".bin_to_int()) # Prints 5
print("-0b10".bin_to_int()) # Prints -2
```

```
GD.Print("101".BinToInt());   // Prints 5
GD.Print("0b101".BinToInt()); // Prints 5
GD.Print("-0b10".BinToInt()); // Prints -2
```

---

String c_escape() const 

Returns a copy of the string with special characters escaped using the C language standard.

---

String c_unescape() const 

Returns a copy of the string with escaped characters replaced by their meanings. Supported escape sequences are \', \", \\, \a, \b, \f, \n, \r, \t, \v.

Note: Unlike the GDScript parser, this method doesn't support the \uXXXX escape sequence.

---

String capitalize() const 

Changes the appearance of the string: replaces underscores (_) with spaces, adds spaces before uppercase letters in the middle of a word, converts all letters to lowercase, then converts the first one and each one following a space to uppercase.

```
"move_local_x".capitalize()   # Returns "Move Local X"
"sceneFile_path".capitalize() # Returns "Scene File Path"
"2D, FPS, PNG".capitalize()   # Returns "2d, Fps, Png"
```

```
"move_local_x".Capitalize();   // Returns "Move Local X"
"sceneFile_path".Capitalize(); // Returns "Scene File Path"
"2D, FPS, PNG".Capitalize();   // Returns "2d, Fps, Png"
```

---

int casecmp_to(to: String) const 

Performs a case-sensitive comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" and "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order.

With different string lengths, returns 1 if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also nocasecmp_to(), filecasecmp_to(), and naturalcasecmp_to().

---

bool contains(what: String) const 

Returns true if the string contains what. In GDScript, this corresponds to the in operator.

```
print("Node".contains("de")) # Prints true
print("team".contains("I"))  # Prints false
print("I" in "team")         # Prints false
```

```
GD.Print("Node".Contains("de")); // Prints True
GD.Print("team".Contains("I"));  // Prints False
```

If you need to know where what is within the string, use find(). See also containsn().

---

bool containsn(what: String) const 

Returns true if the string contains what, ignoring case.

If you need to know where what is within the string, use findn(). See also contains().

---

int count(what: String, from: int = 0, to: int = 0) const 

Returns the number of occurrences of the substring what between from and to positions. If to is 0, the search continues until the end of the string.

---

int countn(what: String, from: int = 0, to: int = 0) const 

Returns the number of occurrences of the substring what between from and to positions, ignoring case. If to is 0, the search continues until the end of the string.

---

String dedent() const 

Returns a copy of the string with indentation (leading tabs and spaces) removed. See also indent() to add indentation.

---

bool ends_with(text: String) const 

Returns true if the string ends with the given text. See also begins_with().

---

String erase(position: int, chars: int = 1) const 

Returns a string with chars characters erased starting from position. If chars goes beyond the string's length given the specified position, fewer characters will be erased from the returned string. Returns an empty string if either position or chars is negative. Returns the original string unmodified if chars is 0.

---

int filecasecmp_to(to: String) const 

Like naturalcasecmp_to() but prioritizes strings that begin with periods (.) and underscores (_) before any other character. Useful when sorting folders or file names.

To get a bool result from a string comparison, use the == operator instead. See also filenocasecmp_to(), naturalcasecmp_to(), and casecmp_to().

---

int filenocasecmp_to(to: String) const 

Like naturalnocasecmp_to() but prioritizes strings that begin with periods (.) and underscores (_) before any other character. Useful when sorting folders or file names.

To get a bool result from a string comparison, use the == operator instead. See also filecasecmp_to(), naturalnocasecmp_to(), and nocasecmp_to().

---

int find(what: String, from: int = 0) const 

Returns the index of the first occurrence of what in this string, or -1 if there are none. The search's start can be specified with from, continuing to the end of the string.

```
print("Team".find("I")) # Prints -1
print("Potato".find("t"))    # Prints 2
print("Potato".find("t", 3)) # Prints 4
print("Potato".find("t", 5)) # Prints -1
```

```
GD.Print("Team".Find("I")); // Prints -1
GD.Print("Potato".Find("t"));    // Prints 2
GD.Print("Potato".Find("t", 3)); // Prints 4
GD.Print("Potato".Find("t", 5)); // Prints -1
```

Note: If you just want to know whether the string contains what, use contains(). In GDScript, you may also use the in operator.

Note: A negative value of from is converted to a starting index by counting back from the last possible index with enough space to find what.

---

int findn(what: String, from: int = 0) const 

Returns the index of the first case-insensitive occurrence of what in this string, or -1 if there are none. The starting search index can be specified with from, continuing to the end of the string.

---

String format(values: Variant, placeholder: String = "{_}") const 

Formats the string by replacing all occurrences of placeholder with the elements of values.

values can be a Dictionary, an Array, or an Object. Any underscores in placeholder will be replaced with the corresponding keys in advance. Array elements use their index as keys.

```gdscript
# Prints "Waiting for Godot is a play by Samuel Beckett, and Godot Engine is named after it."
var use_array_values = "Waiting for {0} is a play by {1}, and {0} Engine is named after it."
print(use_array_values.format(["Godot", "Samuel Beckett"]))
# Prints "User 42 is Godot."
print("User {id} is {name}.".format({"id": 42, "name": "Godot"}))
```

Some additional handling is performed when values is an Array. If placeholder does not contain an underscore, the elements of the values array will be used to replace one occurrence of the placeholder in order; If an element of values is another 2-element array, it'll be interpreted as a key-value pair.

```gdscript
# Prints "User 42 is Godot."
print("User {} is {}.".format([42, "Godot"], "{}"))
print("User {id} is {name}.".format([["id", 42], ["name", "Godot"]]))
```

When passing an Object, the property names from Object.get_property_list() are used as keys.

```gdscript
# Prints "Visible true, position (0, 0)"
var node = Node2D.new()
print("Visible {visible}, position {position}".format(node))
```

See also the GDScript format string tutorial.

Note: Each replacement is done sequentially for each element of values, not all at once. This means that if any element is inserted and it contains another placeholder, it may be changed by the next replacement. While this can be very useful, it often causes unexpected results. If not necessary, make sure values's elements do not contain placeholders.

```gdscript
print("{0} {1}".format(["{1}", "x"]))           # Prints "x x"
print("{0} {1}".format(["x", "{0}"]))           # Prints "x {0}"
print("{a} {b}".format({"a": "{b}", "b": "c"})) # Prints "c c"
print("{a} {b}".format({"b": "c", "a": "{b}"})) # Prints "{b} c"
```

Note: In C#, it's recommended to interpolate strings with "$" [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated], instead.

---

String get_base_dir() const 

If the string is a valid file path, returns the base directory name.

```gdscript
var dir_path = "/path/to/file.txt".get_base_dir() # dir_path is "/path/to"
```

---

String get_basename() const 

If the string is a valid file path, returns the full file path, without the extension.

```gdscript
var base = "/path/to/file.txt".get_basename() # base is "/path/to/file"
```

---

String get_extension() const 

If the string is a valid file name or path, returns the file extension without the leading period (.). Otherwise, returns an empty string.

```gdscript
var a = "/path/to/file.txt".get_extension() # a is "txt"
var b = "cool.txt".get_extension()          # b is "txt"
var c = "cool.font.tres".get_extension()    # c is "tres"
var d = ".pack1".get_extension()            # d is "pack1"
var e = "file.txt.".get_extension()  # e is ""
var f = "file.txt..".get_extension() # f is ""
var g = "txt".get_extension()        # g is ""
var h = "".get_extension()           # h is ""
```

---

String get_file() const 

If the string is a valid file path, returns the file name, including the extension.

```gdscript
var file = "/path/to/icon.png".get_file() # file is "icon.png"
```

---

String get_slice(delimiter: String, slice: int) const 

Splits the string using a delimiter and returns the substring at index slice. Returns the original string if delimiter does not occur in the string. Returns an empty string if the slice does not exist.

This is faster than split(), if you only need one substring.

```gdscript
print("i/am/example/hi".get_slice("/", 2)) # Prints "example"
```

---

int get_slice_count(delimiter: String) const 

Returns the total number of slices when the string is split with the given delimiter (see split()).

---

String get_slicec(delimiter: int, slice: int) const 

Splits the string using a Unicode character with code delimiter and returns the substring at index slice. Returns an empty string if the slice does not exist.

This is faster than split(), if you only need one substring.

---

int hash() const 

Returns the 32-bit hash value representing the string's contents.

Note: Strings with equal hash values are not guaranteed to be the same, as a result of hash collisions. On the contrary, strings with different hash values are guaranteed to be different.

---

PackedByteArray hex_decode() const 

Decodes a hexadecimal string as a PackedByteArray.

```
var text = "hello world"
var encoded = text.to_utf8_buffer().hex_encode() # outputs "68656c6c6f20776f726c64"
print(encoded.hex_decode().get_string_from_utf8())
```

```
var text = "hello world";
var encoded = text.ToUtf8Buffer().HexEncode(); // outputs "68656c6c6f20776f726c64"
GD.Print(encoded.HexDecode().GetStringFromUtf8());
```

---

int hex_to_int() const 

Converts the string representing a hexadecimal number into an int. The string may be optionally prefixed with "0x", and an additional - prefix for negative numbers.

```
print("0xff".hex_to_int()) # Prints 255
print("ab".hex_to_int())   # Prints 171
```

```
GD.Print("0xff".HexToInt()); // Prints 255
GD.Print("ab".HexToInt());   // Prints 171
```

---

String indent(prefix: String) const 

Indents every line of the string with the given prefix. Empty lines are not indented. See also dedent() to remove indentation.

For example, the string can be indented with two tabulations using "\t\t", or four spaces using "    ".

---

String insert(position: int, what: String) const 

Inserts what at the given position in the string.

---

bool is_absolute_path() const 

Returns true if the string is a path to a file or directory, and its starting point is explicitly defined. This method is the opposite of is_relative_path().

This includes all paths starting with "res://", "user://", "C:\", "/", etc.

---

bool is_empty() const 

Returns true if the string's length is 0 (""). See also length().

---

bool is_relative_path() const 

Returns true if the string is a path, and its starting point is dependent on context. The path could begin from the current directory, or the current Node (if the string is derived from a NodePath), and may sometimes be prefixed with "./". This method is the opposite of is_absolute_path().

---

bool is_subsequence_of(text: String) const 

Returns true if all characters of this string can be found in text in their original order. This is not the same as contains().

```gdscript
var text = "Wow, incredible!"
print("inedible".is_subsequence_of(text)) # Prints true
print("Word!".is_subsequence_of(text))    # Prints true
print("Window".is_subsequence_of(text))   # Prints false
print("".is_subsequence_of(text))         # Prints true
```

---

bool is_subsequence_ofn(text: String) const 

Returns true if all characters of this string can be found in text in their original order, ignoring case. This is not the same as containsn().

---

bool is_valid_ascii_identifier() const 

Returns true if this string is a valid ASCII identifier. A valid ASCII identifier may contain only letters, digits, and underscores (_), and the first character may not be a digit.

```gdscript
print("node_2d".is_valid_ascii_identifier())    # Prints true
print("TYPE_FLOAT".is_valid_ascii_identifier()) # Prints true
print("1st_method".is_valid_ascii_identifier()) # Prints false
print("MyMethod#2".is_valid_ascii_identifier()) # Prints false
```

See also is_valid_unicode_identifier().

---

bool is_valid_filename() const 

Returns true if this string is a valid file name. A valid file name cannot be empty, begin or end with space characters, or contain characters that are not allowed (: / \ ? * " | % < >).

---

bool is_valid_float() const 

Returns true if this string represents a valid floating-point number. A valid float may contain only digits, one decimal point (.), and the exponent letter (e). It may also be prefixed with a positive (+) or negative (-) sign. Any valid integer is also a valid float (see is_valid_int()). See also to_float().

```gdscript
print("1.7".is_valid_float())   # Prints true
print("24".is_valid_float())    # Prints true
print("7e3".is_valid_float())   # Prints true
print("Hello".is_valid_float()) # Prints false
```

---

bool is_valid_hex_number(with_prefix: bool = false) const 

Returns true if this string is a valid hexadecimal number. A valid hexadecimal number only contains digits or letters A to F (either uppercase or lowercase), and may be prefixed with a positive (+) or negative (-) sign.

If with_prefix is true, the hexadecimal number needs to prefixed by "0x" to be considered valid.

```gdscript
print("A08E".is_valid_hex_number())    # Prints true
print("-AbCdEf".is_valid_hex_number()) # Prints true
print("2.5".is_valid_hex_number())     # Prints false
print("0xDEADC0DE".is_valid_hex_number(true)) # Prints true
```

---

bool is_valid_html_color() const 

Returns true if this string is a valid color in hexadecimal HTML notation. The string must be a hexadecimal value (see is_valid_hex_number()) of either 3, 4, 6 or 8 digits, and may be prefixed by a hash sign (#). Other HTML notations for colors, such as names or hsl(), are not considered valid. See also Color.html().

---

bool is_valid_identifier() const 

Deprecated: Use is_valid_ascii_identifier() instead.

Returns true if this string is a valid identifier. A valid identifier may contain only letters, digits and underscores (_), and the first character may not be a digit.

```gdscript
print("node_2d".is_valid_identifier())    # Prints true
print("TYPE_FLOAT".is_valid_identifier()) # Prints true
print("1st_method".is_valid_identifier()) # Prints false
print("MyMethod#2".is_valid_identifier()) # Prints false
```

---

bool is_valid_int() const 

Returns true if this string represents a valid integer. A valid integer only contains digits, and may be prefixed with a positive (+) or negative (-) sign. See also to_int().

```gdscript
print("7".is_valid_int())    # Prints true
print("1.65".is_valid_int()) # Prints false
print("Hi".is_valid_int())   # Prints false
print("+3".is_valid_int())   # Prints true
print("-12".is_valid_int())  # Prints true
```

---

bool is_valid_ip_address() const 

Returns true if this string represents a well-formatted IPv4 or IPv6 address. This method considers reserved IP addresses [https://en.wikipedia.org/wiki/Reserved_IP_addresses] such as "0.0.0.0" and "ffff:ffff:ffff:ffff:ffff:ffff:ffff:ffff" as valid.

---

bool is_valid_unicode_identifier() const 

Returns true if this string is a valid Unicode identifier.

A valid Unicode identifier must begin with a Unicode character of class XID_Start or "_", and may contain Unicode characters of class XID_Continue in the other positions.

```gdscript
print("node_2d".is_valid_unicode_identifier())      # Prints true
print("1st_method".is_valid_unicode_identifier())   # Prints false
print("MyMethod#2".is_valid_unicode_identifier())   # Prints false
print("állóképesség".is_valid_unicode_identifier()) # Prints true
print("выносливость".is_valid_unicode_identifier()) # Prints true
print("体力".is_valid_unicode_identifier())         # Prints true
```

See also is_valid_ascii_identifier().

Note: This method checks identifiers the same way as GDScript. See TextServer.is_valid_identifier() for more advanced checks.

---

String join(parts: PackedStringArray) const 

Returns the concatenation of parts' elements, with each element separated by the string calling this method. This method is the opposite of split().

```
var fruits = ["Apple", "Orange", "Pear", "Kiwi"]
print(", ".join(fruits))  # Prints "Apple, Orange, Pear, Kiwi"
print("---".join(fruits)) # Prints "Apple---Orange---Pear---Kiwi"
```

```
string[] fruits = ["Apple", "Orange", "Pear", "Kiwi"];
// In C#, this method is static.
GD.Print(string.Join(", ", fruits));  // Prints "Apple, Orange, Pear, Kiwi"
GD.Print(string.Join("---", fruits)); // Prints "Apple---Orange---Pear---Kiwi"
```

---

String json_escape() const 

Returns a copy of the string with special characters escaped using the JSON standard. Because it closely matches the C standard, it is possible to use c_unescape() to unescape the string, if necessary.

---

String left(length: int) const 

Returns the first length characters from the beginning of the string. If length is negative, strips the last length characters from the string's end.

```gdscript
print("Hello World!".left(3))  # Prints "Hel"
print("Hello World!".left(-4)) # Prints "Hello Wo"
```

---

int length() const 

Returns the number of characters in the string. Empty strings ("") always return 0. See also is_empty().

---

String lpad(min_length: int, character: String = " ") const 

Formats the string to be at least min_length long by adding characters to the left of the string, if necessary. See also rpad().

---

String lstrip(chars: String) const 

Removes a set of characters defined in chars from the string's beginning. See also rstrip().

Note: chars is not a prefix. Use trim_prefix() to remove a single prefix, rather than a set of characters.

---

bool match(expr: String) const 

Does a simple expression match (also called "glob" or "globbing"), where * matches zero or more arbitrary characters and ? matches any single character except a period (.). An empty string or empty expression always evaluates to false.

---

bool matchn(expr: String) const 

Does a simple case-insensitive expression match, where * matches zero or more arbitrary characters and ? matches any single character except a period (.). An empty string or empty expression always evaluates to false.

---

PackedByteArray md5_buffer() const 

Returns the MD5 hash [https://en.wikipedia.org/wiki/MD5] of the string as a PackedByteArray.

---

String md5_text() const 

Returns the MD5 hash [https://en.wikipedia.org/wiki/MD5] of the string as another String.

---

int naturalcasecmp_to(to: String) const 

Performs a case-sensitive, natural order comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" or "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order.

When used for sorting, natural order comparison orders sequences of numbers by the combined value of each digit as is often expected, instead of the single digit's value. A sorted sequence of numbered strings will be ["1", "2", "3", ...], not ["1", "10", "2", "3", ...].

With different string lengths, returns 1 if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also naturalnocasecmp_to(), filecasecmp_to(), and nocasecmp_to().

---

int naturalnocasecmp_to(to: String) const 

Performs a case-insensitive, natural order comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" or "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order. Internally, lowercase characters are converted to uppercase for the comparison.

When used for sorting, natural order comparison orders sequences of numbers by the combined value of each digit as is often expected, instead of the single digit's value. A sorted sequence of numbered strings will be ["1", "2", "3", ...], not ["1", "10", "2", "3", ...].

With different string lengths, returns 1 if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also naturalcasecmp_to(), filenocasecmp_to(), and casecmp_to().

---

int nocasecmp_to(to: String) const 

Performs a case-insensitive comparison to another string. Returns -1 if less than, 1 if greater than, or 0 if equal. "Less than" or "greater than" are determined by the Unicode code points [https://en.wikipedia.org/wiki/List_of_Unicode_characters] of each string, which roughly matches the alphabetical order. Internally, lowercase characters are converted to uppercase for the comparison.

With different string lengths, returns 1 if this string is longer than the to string, or -1 if shorter. Note that the length of empty strings is always 0.

To get a bool result from a string comparison, use the == operator instead. See also casecmp_to(), filenocasecmp_to(), and naturalnocasecmp_to().

---

String pad_decimals(digits: int) const 

Formats the string representing a number to have an exact number of digits after the decimal point.

---

String pad_zeros(digits: int) const 

Formats the string representing a number to have an exact number of digits before the decimal point.

---

String path_join(path: String) const 

Concatenates path at the end of the string as a subpath, adding / if necessary.

Example: "this/is".path_join("path") == "this/is/path".

---

String remove_char(what: int) const 

Removes all occurrences of the Unicode character with code what. Faster version of replace() when the key is only one character long and the replacement is "".

---

String remove_chars(chars: String) const 

Removes all occurrences of the characters in chars. See also remove_char().

---

String repeat(count: int) const 

Repeats this string a number of times. count needs to be greater than 0. Otherwise, returns an empty string.

---

String replace(what: String, forwhat: String) const 

Replaces all occurrences of what inside the string with the given forwhat.

---

String replace_char(key: int, with: int) const 

Replaces all occurrences of the Unicode character with code key with the Unicode character with code with. Faster version of replace() when the key is only one character long. To get a single character use "X".unicode_at(0) (note that some strings, like compound letters and emoji, can be composed of multiple unicode codepoints, and will not work with this method, use length() to make sure).

---

String replace_chars(keys: String, with: int) const 

Replaces any occurrence of the characters in keys with the Unicode character with code with. See also replace_char().

---

String replacen(what: String, forwhat: String) const 

Replaces all case-insensitive occurrences of what inside the string with the given forwhat.

---

String reverse() const 

Returns the copy of this string in reverse order. This operation works on unicode codepoints, rather than sequences of codepoints, and may break things like compound letters or emojis.

---

int rfind(what: String, from: int = -1) const 

Returns the index of the last occurrence of what in this string, or -1 if there are none. The search's start can be specified with from, continuing to the beginning of the string. This method is the reverse of find().

Note: A negative value of from is converted to a starting index by counting back from the last possible index with enough space to find what.

Note: A value of from that is greater than the last possible index with enough space to find what is considered out-of-bounds, and returns -1.

---

int rfindn(what: String, from: int = -1) const 

Returns the index of the last case-insensitive occurrence of what in this string, or -1 if there are none. The starting search index can be specified with from, continuing to the beginning of the string. This method is the reverse of findn().

---

String right(length: int) const 

Returns the last length characters from the end of the string. If length is negative, strips the first length characters from the string's beginning.

```gdscript
print("Hello World!".right(3))  # Prints "ld!"
print("Hello World!".right(-4)) # Prints "o World!"
```

---

String rpad(min_length: int, character: String = " ") const 

Formats the string to be at least min_length long, by adding characters to the right of the string, if necessary. See also lpad().

---

PackedStringArray rsplit(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const 

Splits the string using a delimiter and returns an array of the substrings, starting from the end of the string. The splits in the returned array appear in the same order as the original string. If delimiter is an empty string, each substring will be a single character.

If allow_empty is false, empty strings between adjacent delimiters are excluded from the array.

If maxsplit is greater than 0, the number of splits may not exceed maxsplit. By default, the entire string is split, which is mostly identical to split().

```
var some_string = "One,Two,Three,Four"
var some_array = some_string.rsplit(",", true, 1)
print(some_array.size()) # Prints 2
print(some_array[0])     # Prints "One,Two,Three"
print(some_array[1])     # Prints "Four"
```

```
// In C#, there is no String.RSplit() method.
```

---

String rstrip(chars: String) const 

Removes a set of characters defined in chars from the string's end. See also lstrip().

Note: chars is not a suffix. Use trim_suffix() to remove a single suffix, rather than a set of characters.

---

PackedByteArray sha1_buffer() const 

Returns the SHA-1 [https://en.wikipedia.org/wiki/SHA-1] hash of the string as a PackedByteArray.

---

String sha1_text() const 

Returns the SHA-1 [https://en.wikipedia.org/wiki/SHA-1] hash of the string as another String.

---

PackedByteArray sha256_buffer() const 

Returns the SHA-256 [https://en.wikipedia.org/wiki/SHA-2] hash of the string as a PackedByteArray.

---

String sha256_text() const 

Returns the SHA-256 [https://en.wikipedia.org/wiki/SHA-2] hash of the string as another String.

---

float similarity(text: String) const 

Returns the similarity index (Sørensen-Dice coefficient [https://en.wikipedia.org/wiki/S%C3%B8rensen%E2%80%93Dice_coefficient]) of this string compared to another. A result of 1.0 means totally similar, while 0.0 means totally dissimilar.

```gdscript
print("ABC123".similarity("ABC123")) # Prints 1.0
print("ABC123".similarity("XYZ456")) # Prints 0.0
print("ABC123".similarity("123ABC")) # Prints 0.8
print("ABC123".similarity("abc123")) # Prints 0.4
```

---

String simplify_path() const 

If the string is a valid file path, converts the string into a canonical path. This is the shortest possible path, without "./", and all the unnecessary ".." and "/".

```gdscript
var simple_path = "./path/to///../file".simplify_path()
print(simple_path) # Prints "path/file"
```

---

PackedStringArray split(delimiter: String = "", allow_empty: bool = true, maxsplit: int = 0) const 

Splits the string using a delimiter and returns an array of the substrings. If delimiter is an empty string, each substring will be a single character. This method is the opposite of join().

If allow_empty is false, empty strings between adjacent delimiters are excluded from the array.

If maxsplit is greater than 0, the number of splits may not exceed maxsplit. By default, the entire string is split.

```
var some_array = "One,Two,Three,Four".split(",", true, 2)
print(some_array.size()) # Prints 3
print(some_array[0])     # Prints "One"
print(some_array[1])     # Prints "Two"
print(some_array[2])     # Prints "Three,Four"
```

```
// C#'s `Split()` does not support the `maxsplit` parameter.
var someArray = "One,Two,Three".Split(",");
GD.Print(someArray[0]); // Prints "One"
GD.Print(someArray[1]); // Prints "Two"
GD.Print(someArray[2]); // Prints "Three"
```

Note: If you only need one substring from the array, consider using get_slice() which is faster. If you need to split strings with more complex rules, use the RegEx class instead.

---

PackedFloat64Array split_floats(delimiter: String, allow_empty: bool = true) const 

Splits the string into floats by using a delimiter and returns a PackedFloat64Array.

If allow_empty is false, empty or invalid float conversions between adjacent delimiters are excluded.

```gdscript
var a = "1,2,4.5".split_floats(",")         # a is [1.0, 2.0, 4.5]
var c = "1| ||4.5".split_floats("|")        # c is [1.0, 0.0, 0.0, 4.5]
var b = "1| ||4.5".split_floats("|", false) # b is [1.0, 4.5]
```

---

String strip_edges(left: bool = true, right: bool = true) const 

Strips all non-printable characters from the beginning and the end of the string. These include spaces, tabulations (\t), and newlines (\n \r).

If left is false, ignores the string's beginning. Likewise, if right is false, ignores the string's end.

---

String strip_escapes() const 

Strips all escape characters from the string. These include all non-printable control characters of the first page of the ASCII table (values from 0 to 31), such as tabulation (\t) and newline (\n, \r) characters, but not spaces.

---

String substr(from: int, len: int = -1) const 

Returns part of the string from the position from with length len. If len is -1 (as by default), returns the rest of the string starting from the given position.

---

PackedByteArray to_ascii_buffer() const 

Converts the string to an ASCII [https://en.wikipedia.org/wiki/ASCII]/Latin-1 encoded PackedByteArray. This method is slightly faster than to_utf8_buffer(), but replaces all unsupported characters with spaces. This is the inverse of PackedByteArray.get_string_from_ascii().

---

String to_camel_case() const 

Returns the string converted to camelCase.

---

float to_float() const 

Converts the string representing a decimal number into a float. This method stops on the first non-number character, except the first decimal point (.) and the exponent letter (e). See also is_valid_float().

```gdscript
var a = "12.35".to_float()  # a is 12.35
var b = "1.2.3".to_float()  # b is 1.2
var c = "12xy3".to_float()  # c is 12.0
var d = "1e3".to_float()    # d is 1000.0
var e = "Hello!".to_float() # e is 0.0
```

---

int to_int() const 

Converts the string representing an integer number into an int. This method removes any non-number character and stops at the first decimal point (.). See also is_valid_int().

```gdscript
var a = "123".to_int()    # a is 123
var b = "x1y2z3".to_int() # b is 123
var c = "-1.2.3".to_int() # c is -1
var d = "Hello!".to_int() # d is 0
```

---

String to_kebab_case() const 

Returns the string converted to kebab-case.

Note: Numbers followed by a single letter are not separated in the conversion to keep some words (such as "2D") together.

```
"Node2D".to_kebab_case()               # Returns "node-2d"
"2nd place".to_kebab_case()            # Returns "2-nd-place"
"Texture3DAssetFolder".to_kebab_case() # Returns "texture-3d-asset-folder"
```

```
"Node2D".ToKebabCase();               // Returns "node-2d"
"2nd place".ToKebabCase();            // Returns "2-nd-place"
"Texture3DAssetFolder".ToKebabCase(); // Returns "texture-3d-asset-folder"
```

---

String to_lower() const 

Returns the string converted to lowercase.

---

PackedByteArray to_multibyte_char_buffer(encoding: String = "") const 

Converts the string to system multibyte code page encoded PackedByteArray. If conversion fails, empty array is returned.

The values permitted for encoding are system dependent. If encoding is empty string, system default encoding is used.

- For Windows, see Code Page Identifiers [https://learn.microsoft.com/en-us/windows/win32/Intl/code-page-identifiers] .NET names.
- For macOS and Linux/BSD, see libiconv library documentation and iconv --list for a list of supported encodings.

---

String to_pascal_case() const 

Returns the string converted to PascalCase.

---

String to_snake_case() const 

Returns the string converted to snake_case.

Note: Numbers followed by a single letter are not separated in the conversion to keep some words (such as "2D") together.

```
"Node2D".to_snake_case()               # Returns "node_2d"
"2nd place".to_snake_case()            # Returns "2_nd_place"
"Texture3DAssetFolder".to_snake_case() # Returns "texture_3d_asset_folder"
```

```
"Node2D".ToSnakeCase();               // Returns "node_2d"
"2nd place".ToSnakeCase();            // Returns "2_nd_place"
"Texture3DAssetFolder".ToSnakeCase(); // Returns "texture_3d_asset_folder"
```

---

String to_upper() const 

Returns the string converted to UPPERCASE.

---

PackedByteArray to_utf8_buffer() const 

Converts the string to a UTF-8 [https://en.wikipedia.org/wiki/UTF-8] encoded PackedByteArray. This method is slightly slower than to_ascii_buffer(), but supports all UTF-8 characters. For most cases, prefer using this method. This is the inverse of PackedByteArray.get_string_from_utf8().

---

PackedByteArray to_utf16_buffer() const 

Converts the string to a UTF-16 [https://en.wikipedia.org/wiki/UTF-16] encoded PackedByteArray. This is the inverse of PackedByteArray.get_string_from_utf16().

---

PackedByteArray to_utf32_buffer() const 

Converts the string to a UTF-32 [https://en.wikipedia.org/wiki/UTF-32] encoded PackedByteArray. This is the inverse of PackedByteArray.get_string_from_utf32().

---

PackedByteArray to_wchar_buffer() const 

Converts the string to a wide character [https://en.wikipedia.org/wiki/Wide_character] (wchar_t, UTF-16 on Windows, UTF-32 on other platforms) encoded PackedByteArray. This is the inverse of PackedByteArray.get_string_from_wchar().

---

String trim_prefix(prefix: String) const 

Removes the given prefix from the start of the string, or returns the string unchanged.

---

String trim_suffix(suffix: String) const 

Removes the given suffix from the end of the string, or returns the string unchanged.

---

int unicode_at(at: int) const 

Returns the character code at position at.

See also String.chr(), @GDScript.char(), and @GDScript.ord().

---

String uri_decode() const 

Decodes the string from its URL-encoded format. This method is meant to properly decode the parameters in a URL when receiving an HTTP request. See also uri_encode().

```
var url = "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
print(url.uri_decode()) # Prints "$DOCS_URL/?highlight=Godot Engine:docs"
```

```
var url = "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
GD.Print(url.URIDecode()) // Prints "$DOCS_URL/?highlight=Godot Engine:docs"
```

Note: This method decodes + as space.

---

String uri_encode() const 

Encodes the string to URL-friendly format. This method is meant to properly encode the parameters in a URL when sending an HTTP request. See also uri_decode().

```
var prefix = "$DOCS_URL/?highlight="
var url = prefix + "Godot Engine:docs".uri_encode()
print(url) # Prints "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
```

```
var prefix = "$DOCS_URL/?highlight=";
var url = prefix + "Godot Engine:docs".URIEncode();
GD.Print(url); // Prints "$DOCS_URL/?highlight=Godot%20Engine%3%docs"
```

---

String uri_file_decode() const 

Decodes the file path from its URL-encoded format. Unlike uri_decode() this method leaves + as is.

---

String validate_filename() const 

Returns a copy of the string with all characters that are not allowed in is_valid_filename() replaced with underscores.

---

String validate_node_name() const 

Returns a copy of the string with all characters that are not allowed in Node.name (. : @ / " %) replaced with underscores.

---

String xml_escape(escape_quotes: bool = false) const 

Returns a copy of the string with special characters escaped using the XML standard. If escape_quotes is true, the single quote (') and double quote (") characters are also escaped.

---

String xml_unescape() const 

Returns a copy of the string with escaped characters replaced by their meanings according to the XML standard.

---

## Operator Descriptions

bool operator !=(right: String) 

Returns true if this StringName is not equivalent to the given String.

---

bool operator !=(right: StringName) 

Returns true if the StringName and right do not refer to the same name. Comparisons between StringNames are much faster than regular String comparisons.

---

String operator %(right: Variant) 

Formats the StringName, replacing the placeholders with one or more parameters, returning a String. To pass multiple parameters, right needs to be an Array.

For more information, see the GDScript format strings tutorial.

Note: In C#, this operator is not available. Instead, see how to interpolate strings with "$" [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated].

---

String operator +(right: String) 

Appends right at the end of this StringName, returning a String. This is also known as a string concatenation.

---

String operator +(right: StringName) 

Appends right at the end of this StringName, returning a String. This is also known as a string concatenation.

---

bool operator <(right: StringName) 

Returns true if the left StringName's pointer comes before right. Note that this will not match their Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters].

---

bool operator <=(right: StringName) 

Returns true if the left StringName's pointer comes before right or if they are the same. Note that this will not match their Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters].

---

bool operator ==(right: String) 

Returns true if this StringName is equivalent to the given String.

---

bool operator ==(right: StringName) 

Returns true if the StringName and right refer to the same name. Comparisons between StringNames are much faster than regular String comparisons.

---

bool operator >(right: StringName) 

Returns true if the left StringName's pointer comes after right. Note that this will not match their Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters].

---

bool operator >=(right: StringName) 

Returns true if the left StringName's pointer comes after right or if they are the same. Note that this will not match their Unicode order [https://en.wikipedia.org/wiki/List_of_Unicode_characters].
# Transform2D

A 2×3 matrix representing a 2D transformation.

## Description

The Transform2D built-in Variant type is a 2×3 matrix [https://en.wikipedia.org/wiki/Matrix_(mathematics)] representing a transformation in 2D space. It contains three Vector2 values: x, y, and origin. Together, they can represent translation, rotation, scale, and skew.

The x and y axes form a 2×2 matrix, known as the transform's basis. The length of each axis (Vector2.length()) influences the transform's scale, while the direction of all axes influence the rotation. Usually, both axes are perpendicular to one another. However, when you rotate one axis individually, the transform becomes skewed. Applying a skewed transform to a 2D sprite will make the sprite appear distorted.

For a general introduction, see the Matrices and transforms tutorial.

Note: Unlike Transform3D, there is no 2D equivalent to the Basis type. All mentions of "basis" refer to the x and y components of Transform2D.

Note: In a boolean context, a Transform2D will evaluate to false if it's equal to IDENTITY. Otherwise, a Transform2D will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Math documentation index
- Matrices and transforms
- Matrix Transform Demo [https://godotengine.org/asset-library/asset/2787]
- 2.5D Game Demo [https://godotengine.org/asset-library/asset/2783]

## Properties

Vector2 | origin | Vector2(0, 0)
Vector2 | x | Vector2(1, 0)
Vector2 | y | Vector2(0, 1)

## Constructors

Transform2D | Transform2D()
Transform2D | Transform2D(from: Transform2D)
Transform2D | Transform2D(rotation: float, position: Vector2)
Transform2D | Transform2D(rotation: float, scale: Vector2, skew: float, position: Vector2)
Transform2D | Transform2D(x_axis: Vector2, y_axis: Vector2, origin: Vector2)

## Methods

Transform2D | affine_inverse() const
Vector2 | basis_xform(v: Vector2) const
Vector2 | basis_xform_inv(v: Vector2) const
float | determinant() const
Vector2 | get_origin() const
float | get_rotation() const
Vector2 | get_scale() const
float | get_skew() const
Transform2D | interpolate_with(xform: Transform2D, weight: float) const
Transform2D | inverse() const
bool | is_conformal() const
bool | is_equal_approx(xform: Transform2D) const
bool | is_finite() const
Transform2D | looking_at(target: Vector2 = Vector2(0, 0)) const
Transform2D | orthonormalized() const
Transform2D | rotated(angle: float) const
Transform2D | rotated_local(angle: float) const
Transform2D | scaled(scale: Vector2) const
Transform2D | scaled_local(scale: Vector2) const
Transform2D | translated(offset: Vector2) const
Transform2D | translated_local(offset: Vector2) const

## Operators

bool | operator !=(right: Transform2D)
PackedVector2Array | operator *(right: PackedVector2Array)
Rect2 | operator *(right: Rect2)
Transform2D | operator *(right: Transform2D)
Vector2 | operator *(right: Vector2)
Transform2D | operator *(right: float)
Transform2D | operator *(right: int)
Transform2D | operator /(right: float)
Transform2D | operator /(right: int)
bool | operator ==(right: Transform2D)
Vector2 | operator [](index: int)

---

## Constants

IDENTITY = Transform2D(1, 0, 0, 1, 0, 0) 

The identity Transform2D. This is a transform with no translation, no rotation, and a scale of Vector2.ONE. This also means that:

- The x points right (Vector2.RIGHT);
- The y points down (Vector2.DOWN).

```gdscript
var transform = Transform2D.IDENTITY
print("| X | Y | Origin")
print("| %.f | %.f | %.f" % [transform.x.x, transform.y.x, transform.origin.x])
print("| %.f | %.f | %.f" % [transform.x.y, transform.y.y, transform.origin.y])
# Prints:
# | X | Y | Origin
# | 1 | 0 | 0
# | 0 | 1 | 0
```

If a Vector2, a Rect2, a PackedVector2Array, or another Transform2D is transformed (multiplied) by this constant, no transformation occurs.

Note: In GDScript, this constant is equivalent to creating a Transform2D without any arguments. It can be used to make your code clearer, and for consistency with C#.

FLIP_X = Transform2D(-1, 0, 0, 1, 0, 0) 

When any transform is multiplied by FLIP_X, it negates all components of the x axis (the X column).

When FLIP_X is multiplied by any transform, it negates the Vector2.x component of all axes (the X row).

FLIP_Y = Transform2D(1, 0, 0, -1, 0, 0) 

When any transform is multiplied by FLIP_Y, it negates all components of the y axis (the Y column).

When FLIP_Y is multiplied by any transform, it negates the Vector2.y component of all axes (the Y row).

---

## Property Descriptions

Vector2 origin = Vector2(0, 0) 

The translation offset of this transform, and the column 2 of the matrix. In 2D space, this can be seen as the position.

---

Vector2 x = Vector2(1, 0) 

The transform basis's X axis, and the column 0 of the matrix. Combined with y, this represents the transform's rotation, scale, and skew.

On the identity transform, this vector points right (Vector2.RIGHT).

---

Vector2 y = Vector2(0, 1) 

The transform basis's Y axis, and the column 1 of the matrix. Combined with x, this represents the transform's rotation, scale, and skew.

On the identity transform, this vector points down (Vector2.DOWN).

---

## Constructor Descriptions

Transform2D Transform2D() 

Constructs a Transform2D identical to IDENTITY.

Note: In C#, this constructs a Transform2D with all of its components set to Vector2.ZERO.

---

Transform2D Transform2D(from: Transform2D)

Constructs a Transform2D as a copy of the given Transform2D.

---

Transform2D Transform2D(rotation: float, position: Vector2)

Constructs a Transform2D from a given angle (in radians) and position.

---

Transform2D Transform2D(rotation: float, scale: Vector2, skew: float, position: Vector2)

Constructs a Transform2D from a given angle (in radians), scale, skew (in radians), and position.

---

Transform2D Transform2D(x_axis: Vector2, y_axis: Vector2, origin: Vector2)

Constructs a Transform2D from 3 Vector2 values representing x, y, and the origin (the three matrix columns).

---

## Method Descriptions

Transform2D affine_inverse() const 

Returns the inverted version of this transform. Unlike inverse(), this method works with almost any basis, including non-uniform ones, but is slower.

Note: For this method to return correctly, the transform's basis needs to have a determinant that is not exactly 0.0 (see determinant()).

---

Vector2 basis_xform(v: Vector2) const 

Returns a copy of the v vector, transformed (multiplied) by the transform basis's matrix. Unlike the multiplication operator (*), this method ignores the origin.

---

Vector2 basis_xform_inv(v: Vector2) const 

Returns a copy of the v vector, transformed (multiplied) by the inverse transform basis's matrix (see inverse()). This method ignores the origin.

Note: This method assumes that this transform's basis is orthonormal (see orthonormalized()). If the basis is not orthonormal, transform.affine_inverse().basis_xform(vector) should be used instead (see affine_inverse()).

---

float determinant() const 

Returns the determinant [https://en.wikipedia.org/wiki/Determinant] of this transform basis's matrix. For advanced math, this number can be used to determine a few attributes:

- If the determinant is exactly 0.0, the basis is not invertible (see inverse()).
- If the determinant is a negative number, the basis represents a negative scale.

Note: If the basis's scale is the same for every axis, its determinant is always that scale by the power of 2.

---

Vector2 get_origin() const 

Returns this transform's translation. Equivalent to origin.

---

float get_rotation() const 

Returns this transform's rotation (in radians). This is equivalent to x's angle (see Vector2.angle()).

---

Vector2 get_scale() const 

Returns the length of both x and y, as a Vector2. If this transform's basis is not skewed, this value is the scaling factor. It is not affected by rotation.

```
var my_transform = Transform2D(
    Vector2(2, 0),
    Vector2(0, 4),
    Vector2(0, 0)
)
# Rotating the Transform2D in any way preserves its scale.
my_transform = my_transform.rotated(TAU / 2)
print(my_transform.get_scale()) # Prints (2.0, 4.0)
```

```
var myTransform = new Transform2D(
    Vector3(2.0f, 0.0f),
    Vector3(0.0f, 4.0f),
    Vector3(0.0f, 0.0f)
);
// Rotating the Transform2D in any way preserves its scale.
myTransform = myTransform.Rotated(Mathf.Tau / 2.0f);
GD.Print(myTransform.GetScale()); // Prints (2, 4)
```

Note: If the value returned by determinant() is negative, the scale is also negative.

---

float get_skew() const 

Returns this transform's skew (in radians).

---

Transform2D interpolate_with(xform: Transform2D, weight: float) const 

Returns the result of the linear interpolation between this transform and xform by the given weight.

The weight should be between 0.0 and 1.0 (inclusive). Values outside this range are allowed and can be used to perform extrapolation instead.

---

Transform2D inverse() const 

Returns the inverted version of this transform [https://en.wikipedia.org/wiki/Invertible_matrix].

Note: For this method to return correctly, the transform's basis needs to be orthonormal (see orthonormalized()). That means the basis should only represent a rotation. If it does not, use affine_inverse() instead.

---

bool is_conformal() const 

Returns true if this transform's basis is conformal. A conformal basis is both orthogonal (the axes are perpendicular to each other) and uniform (the axes share the same length). This method can be especially useful during physics calculations.

---

bool is_equal_approx(xform: Transform2D) const 

Returns true if this transform and xform are approximately equal, by running @GlobalScope.is_equal_approx() on each component.

---

bool is_finite() const 

Returns true if this transform is finite, by calling @GlobalScope.is_finite() on each component.

---

Transform2D looking_at(target: Vector2 = Vector2(0, 0)) const 

Returns a copy of the transform rotated such that the rotated X-axis points towards the target position, in global space.

---

Transform2D orthonormalized() const 

Returns a copy of this transform with its basis orthonormalized. An orthonormal basis is both orthogonal (the axes are perpendicular to each other) and normalized (the axes have a length of 1.0), which also means it can only represent a rotation.

---

Transform2D rotated(angle: float) const 

Returns a copy of this transform rotated by the given angle (in radians).

If angle is positive, the transform is rotated clockwise.

This method is an optimized version of multiplying the given transform X with a corresponding rotation transform R from the left, i.e., R * X.

This can be seen as transforming with respect to the global/parent frame.

---

Transform2D rotated_local(angle: float) const 

Returns a copy of the transform rotated by the given angle (in radians).

This method is an optimized version of multiplying the given transform X with a corresponding rotation transform R from the right, i.e., X * R.

This can be seen as transforming with respect to the local frame.

---

Transform2D scaled(scale: Vector2) const 

Returns a copy of the transform scaled by the given scale factor.

This method is an optimized version of multiplying the given transform X with a corresponding scaling transform S from the left, i.e., S * X.

This can be seen as transforming with respect to the global/parent frame.

---

Transform2D scaled_local(scale: Vector2) const 

Returns a copy of the transform scaled by the given scale factor.

This method is an optimized version of multiplying the given transform X with a corresponding scaling transform S from the right, i.e., X * S.

This can be seen as transforming with respect to the local frame.

---

Transform2D translated(offset: Vector2) const 

Returns a copy of the transform translated by the given offset.

This method is an optimized version of multiplying the given transform X with a corresponding translation transform T from the left, i.e., T * X.

This can be seen as transforming with respect to the global/parent frame.

---

Transform2D translated_local(offset: Vector2) const 

Returns a copy of the transform translated by the given offset.

This method is an optimized version of multiplying the given transform X with a corresponding translation transform T from the right, i.e., X * T.

This can be seen as transforming with respect to the local frame.

---

## Operator Descriptions

bool operator !=(right: Transform2D) 

Returns true if the components of both transforms are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

PackedVector2Array operator *(right: PackedVector2Array) 

Transforms (multiplies) every Vector2 element of the given PackedVector2Array by this transformation matrix.

On larger arrays, this operation is much faster than transforming each Vector2 individually.

---

Rect2 operator *(right: Rect2) 

Transforms (multiplies) the Rect2 by this transformation matrix.

---

Transform2D operator *(right: Transform2D) 

Transforms (multiplies) this transform by the right transform.

This is the operation performed between parent and child CanvasItem nodes.

Note: If you need to only modify one attribute of this transform, consider using one of the following methods, instead:

- For translation, see translated() or translated_local().
- For rotation, see rotated() or rotated_local().
- For scale, see scaled() or scaled_local().

---

Vector2 operator *(right: Vector2) 

Transforms (multiplies) the Vector2 by this transformation matrix.

---

Transform2D operator *(right: float) 

Multiplies all components of the Transform2D by the given float, including the origin. This affects the transform's scale uniformly.

---

Transform2D operator *(right: int) 

Multiplies all components of the Transform2D by the given int, including the origin. This affects the transform's scale uniformly.

---

Transform2D operator /(right: float) 

Divides all components of the Transform2D by the given float, including the origin. This affects the transform's scale uniformly.

---

Transform2D operator /(right: int) 

Divides all components of the Transform2D by the given int, including the origin. This affects the transform's scale uniformly.

---

bool operator ==(right: Transform2D) 

Returns true if the components of both transforms are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

Vector2 operator [](index: int) 

Accesses each axis (column) of this transform by their index. Index 0 is the same as x, index 1 is the same as y, and index 2 is the same as origin.
# Transform3D

A 3×4 matrix representing a 3D transformation.

## Description

The Transform3D built-in Variant type is a 3×4 matrix representing a transformation in 3D space. It contains a Basis, which on its own can represent rotation, scale, and shear. Additionally, combined with its own origin, the transform can also represent a translation.

For a general introduction, see the Matrices and transforms tutorial.

Note: Godot uses a right-handed coordinate system [https://en.wikipedia.org/wiki/Right-hand_rule], which is a common standard. For directions, the convention for built-in types like Camera3D is for -Z to point forward (+X is right, +Y is up, and +Z is back). Other objects may use different direction conventions. For more information, see the 3D asset direction conventions tutorial.

Note: In a boolean context, a Transform3D will evaluate to false if it's equal to IDENTITY. Otherwise, a Transform3D will always evaluate to true.

Note

There are notable differences when using this API with C#. See C# API differences to GDScript for more information.

## Tutorials

- Math documentation index
- Matrices and transforms
- Using 3D transforms
- Matrix Transform Demo [https://godotengine.org/asset-library/asset/2787]
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- 2.5D Game Demo [https://godotengine.org/asset-library/asset/2783]

## Properties

Basis | basis | Basis(1, 0, 0, 0, 1, 0, 0, 0, 1)
Vector3 | origin | Vector3(0, 0, 0)

## Constructors

Transform3D | Transform3D()
Transform3D | Transform3D(from: Transform3D)
Transform3D | Transform3D(basis: Basis, origin: Vector3)
Transform3D | Transform3D(from: Projection)
Transform3D | Transform3D(x_axis: Vector3, y_axis: Vector3, z_axis: Vector3, origin: Vector3)

## Methods

Transform3D | affine_inverse() const
Transform3D | interpolate_with(xform: Transform3D, weight: float) const
Transform3D | inverse() const
bool | is_equal_approx(xform: Transform3D) const
bool | is_finite() const
Transform3D | looking_at(target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false) const
Transform3D | orthonormalized() const
Transform3D | rotated(axis: Vector3, angle: float) const
Transform3D | rotated_local(axis: Vector3, angle: float) const
Transform3D | scaled(scale: Vector3) const
Transform3D | scaled_local(scale: Vector3) const
Transform3D | translated(offset: Vector3) const
Transform3D | translated_local(offset: Vector3) const

## Operators

bool | operator !=(right: Transform3D)
AABB | operator *(right: AABB)
PackedVector3Array | operator *(right: PackedVector3Array)
Plane | operator *(right: Plane)
Transform3D | operator *(right: Transform3D)
Vector3 | operator *(right: Vector3)
Transform3D | operator *(right: float)
Transform3D | operator *(right: int)
Transform3D | operator /(right: float)
Transform3D | operator /(right: int)
bool | operator ==(right: Transform3D)

---

## Constants

IDENTITY = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

The identity Transform3D. This is a transform with no translation, no rotation, and a scale of Vector3.ONE. Its basis is equal to Basis.IDENTITY. This also means that:

- Its Basis.x points right (Vector3.RIGHT);
- Its Basis.y points up (Vector3.UP);
- Its Basis.z points back (Vector3.BACK).

```gdscript
var transform = Transform3D.IDENTITY
var basis = transform.basis
print("| X | Y | Z | Origin")
print("| %.f | %.f | %.f | %.f" % [basis.x.x, basis.y.x, basis.z.x, transform.origin.x])
print("| %.f | %.f | %.f | %.f" % [basis.x.y, basis.y.y, basis.z.y, transform.origin.y])
print("| %.f | %.f | %.f | %.f" % [basis.x.z, basis.y.z, basis.z.z, transform.origin.z])
# Prints:
# | X | Y | Z | Origin
# | 1 | 0 | 0 | 0
# | 0 | 1 | 0 | 0
# | 0 | 0 | 1 | 0
```

If a Vector3, an AABB, a Plane, a PackedVector3Array, or another Transform3D is transformed (multiplied) by this constant, no transformation occurs.

Note: In GDScript, this constant is equivalent to creating a Transform3D without any arguments. It can be used to make your code clearer, and for consistency with C#.

FLIP_X = Transform3D(-1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

Transform3D with mirroring applied perpendicular to the YZ plane. Its basis is equal to Basis.FLIP_X.

FLIP_Y = Transform3D(1, 0, 0, 0, -1, 0, 0, 0, 1, 0, 0, 0) 

Transform3D with mirroring applied perpendicular to the XZ plane. Its basis is equal to Basis.FLIP_Y.

FLIP_Z = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, -1, 0, 0, 0) 

Transform3D with mirroring applied perpendicular to the XY plane. Its basis is equal to Basis.FLIP_Z.

---

## Property Descriptions

Basis basis = Basis(1, 0, 0, 0, 1, 0, 0, 0, 1) 

The Basis of this transform. It is composed by 3 axes (Basis.x, Basis.y, and Basis.z). Together, these represent the transform's rotation, scale, and shear.

---

Vector3 origin = Vector3(0, 0, 0) 

The translation offset of this transform. In 3D space, this can be seen as the position.

---

## Constructor Descriptions

Transform3D Transform3D() 

Constructs a Transform3D identical to IDENTITY.

Note: In C#, this constructs a Transform3D with its origin and the components of its basis set to Vector3.ZERO.

---

Transform3D Transform3D(from: Transform3D)

Constructs a Transform3D as a copy of the given Transform3D.

---

Transform3D Transform3D(basis: Basis, origin: Vector3)

Constructs a Transform3D from a Basis and Vector3.

---

Transform3D Transform3D(from: Projection)

Constructs a Transform3D from a Projection. Because Transform3D is a 3×4 matrix and Projection is a 4×4 matrix, this operation trims the last row of the projection matrix (from.x.w, from.y.w, from.z.w, and from.w.w are not included in the new transform).

---

Transform3D Transform3D(x_axis: Vector3, y_axis: Vector3, z_axis: Vector3, origin: Vector3)

Constructs a Transform3D from four Vector3 values (also called matrix columns).

The first three arguments are the basis's axes (Basis.x, Basis.y, and Basis.z).

---

## Method Descriptions

Transform3D affine_inverse() const 

Returns the inverted version of this transform. Unlike inverse(), this method works with almost any basis, including non-uniform ones, but is slower. See also Basis.inverse().

Note: For this method to return correctly, the transform's basis needs to have a determinant that is not exactly 0.0 (see Basis.determinant()).

---

Transform3D interpolate_with(xform: Transform3D, weight: float) const 

Returns the result of the linear interpolation between this transform and xform by the given weight.

The weight should be between 0.0 and 1.0 (inclusive). Values outside this range are allowed and can be used to perform extrapolation instead.

---

Transform3D inverse() const 

Returns the inverted version of this transform [https://en.wikipedia.org/wiki/Invertible_matrix]. See also Basis.inverse().

Note: For this method to return correctly, the transform's basis needs to be orthonormal (see orthonormalized()). That means the basis should only represent a rotation. If it does not, use affine_inverse() instead.

---

bool is_equal_approx(xform: Transform3D) const 

Returns true if this transform and xform are approximately equal, by running @GlobalScope.is_equal_approx() on each component.

---

bool is_finite() const 

Returns true if this transform is finite, by calling @GlobalScope.is_finite() on each component.

---

Transform3D looking_at(target: Vector3, up: Vector3 = Vector3(0, 1, 0), use_model_front: bool = false) const 

Returns a copy of this transform rotated so that the forward axis (-Z) points towards the target position.

The up axis (+Y) points as close to the up vector as possible while staying perpendicular to the forward axis. The resulting transform is orthonormalized. The existing rotation, scale, and skew information from the original transform is discarded. The target and up vectors cannot be zero, cannot be parallel to each other, and are defined in global/parent space.

If use_model_front is true, the +Z axis (asset front) is treated as forward (implies +X is left) and points toward the target position. By default, the -Z axis (camera forward) is treated as forward (implies +X is right).

---

Transform3D orthonormalized() const 

Returns a copy of this transform with its basis orthonormalized. An orthonormal basis is both orthogonal (the axes are perpendicular to each other) and normalized (the axes have a length of 1.0), which also means it can only represent a rotation. See also Basis.orthonormalized().

---

Transform3D rotated(axis: Vector3, angle: float) const 

Returns a copy of this transform rotated around the given axis by the given angle (in radians).

The axis must be a normalized vector (see Vector3.normalized()). If angle is positive, the basis is rotated counter-clockwise around the axis.

This method is an optimized version of multiplying the given transform X with a corresponding rotation transform R from the left, i.e., R * X.

This can be seen as transforming with respect to the global/parent frame.

---

Transform3D rotated_local(axis: Vector3, angle: float) const 

Returns a copy of this transform rotated around the given axis by the given angle (in radians).

The axis must be a normalized vector in the transform's local coordinate system. For example, to rotate around the local X-axis, use Vector3.RIGHT.

This method is an optimized version of multiplying the given transform X with a corresponding rotation transform R from the right, i.e., X * R.

This can be seen as transforming with respect to the local frame.

---

Transform3D scaled(scale: Vector3) const 

Returns a copy of this transform scaled by the given scale factor.

This method is an optimized version of multiplying the given transform X with a corresponding scaling transform S from the left, i.e., S * X.

This can be seen as transforming with respect to the global/parent frame.

---

Transform3D scaled_local(scale: Vector3) const 

Returns a copy of this transform scaled by the given scale factor.

This method is an optimized version of multiplying the given transform X with a corresponding scaling transform S from the right, i.e., X * S.

This can be seen as transforming with respect to the local frame.

---

Transform3D translated(offset: Vector3) const 

Returns a copy of this transform translated by the given offset.

This method is an optimized version of multiplying the given transform X with a corresponding translation transform T from the left, i.e., T * X.

This can be seen as transforming with respect to the global/parent frame.

---

Transform3D translated_local(offset: Vector3) const 

Returns a copy of this transform translated by the given offset.

This method is an optimized version of multiplying the given transform X with a corresponding translation transform T from the right, i.e., X * T.

This can be seen as transforming with respect to the local frame.

---

## Operator Descriptions

bool operator !=(right: Transform3D) 

Returns true if the components of both transforms are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

---

AABB operator *(right: AABB) 

Transforms (multiplies) the AABB by this transformation matrix.

---

PackedVector3Array operator *(right: PackedVector3Array) 

Transforms (multiplies) every Vector3 element of the given PackedVector3Array by this transformation matrix.

On larger arrays, this operation is much faster than transforming each Vector3 individually.

---

Plane operator *(right: Plane) 

Transforms (multiplies) the Plane by this transformation matrix.

---

Transform3D operator *(right: Transform3D) 

Transforms (multiplies) this transform by the right transform.

This is the operation performed between parent and child Node3Ds.

Note: If you need to only modify one attribute of this transform, consider using one of the following methods, instead:

- For translation, see translated() or translated_local().
- For rotation, see rotated() or rotated_local().
- For scale, see scaled() or scaled_local().

---

Vector3 operator *(right: Vector3) 

Transforms (multiplies) the Vector3 by this transformation matrix.

---

Transform3D operator *(right: float) 

Multiplies all components of the Transform3D by the given float, including the origin. This affects the transform's scale uniformly, scaling the basis.

---

Transform3D operator *(right: int) 

Multiplies all components of the Transform3D by the given int, including the origin. This affects the transform's scale uniformly, scaling the basis.

---

Transform3D operator /(right: float) 

Divides all components of the Transform3D by the given float, including the origin. This affects the transform's scale uniformly, scaling the basis.

---

Transform3D operator /(right: int) 

Divides all components of the Transform3D by the given int, including the origin. This affects the transform's scale uniformly, scaling the basis.

---

bool operator ==(right: Transform3D) 

Returns true if the components of both transforms are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.
# Vector2

A 2D vector using floating-point coordinates.

## Description

A 2-element structure that can be used to represent 2D coordinates or any other pair of numeric values.

It uses floating-point coordinates. By default, these floating-point values use 32-bit precision, unlike float which is always 64-bit. If double precision is needed, compile the engine with the option precision=double.

See Vector2i for its integer counterpart.

Note: In a boolean context, a Vector2 will evaluate to false if it's equal to Vector2(0, 0). Otherwise, a Vector2 will always evaluate to true.

## Tutorials

- Math documentation index
- Vector math
- Advanced vector math
- 3Blue1Brown Essence of Linear Algebra [https://www.youtube.com/playlist?list=PLZHQObOWTQDPD3MizzM2xVFitgF8hE_ab]
- Matrix Transform Demo [https://godotengine.org/asset-library/asset/2787]
- All 2D Demos [https://github.com/godotengine/godot-demo-projects/tree/master/2d]

## Properties

float | x | 0.0
float | y | 0.0

## Constructors

Vector2 | Vector2()
Vector2 | Vector2(from: Vector2)
Vector2 | Vector2(from: Vector2i)
Vector2 | Vector2(x: float, y: float)

## Methods

Vector2 | abs() const
float | angle() const
float | angle_to(to: Vector2) const
float | angle_to_point(to: Vector2) const
float | aspect() const
Vector2 | bezier_derivative(control_1: Vector2, control_2: Vector2, end: Vector2, t: float) const
Vector2 | bezier_interpolate(control_1: Vector2, control_2: Vector2, end: Vector2, t: float) const
Vector2 | bounce(n: Vector2) const
Vector2 | ceil() const
Vector2 | clamp(min: Vector2, max: Vector2) const
Vector2 | clampf(min: float, max: float) const
float | cross(with: Vector2) const
Vector2 | cubic_interpolate(b: Vector2, pre_a: Vector2, post_b: Vector2, weight: float) const
Vector2 | cubic_interpolate_in_time(b: Vector2, pre_a: Vector2, post_b: Vector2, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const
Vector2 | direction_to(to: Vector2) const
float | distance_squared_to(to: Vector2) const
float | distance_to(to: Vector2) const
float | dot(with: Vector2) const
Vector2 | floor() const
Vector2 | from_angle(angle: float) static
bool | is_equal_approx(to: Vector2) const
bool | is_finite() const
bool | is_normalized() const
bool | is_zero_approx() const
float | length() const
float | length_squared() const
Vector2 | lerp(to: Vector2, weight: float) const
Vector2 | limit_length(length: float = 1.0) const
Vector2 | max(with: Vector2) const
int | max_axis_index() const
Vector2 | maxf(with: float) const
Vector2 | min(with: Vector2) const
int | min_axis_index() const
Vector2 | minf(with: float) const
Vector2 | move_toward(to: Vector2, delta: float) const
Vector2 | normalized() const
Vector2 | orthogonal() const
Vector2 | posmod(mod: float) const
Vector2 | posmodv(modv: Vector2) const
Vector2 | project(b: Vector2) const
Vector2 | reflect(line: Vector2) const
Vector2 | rotated(angle: float) const
Vector2 | round() const
Vector2 | sign() const
Vector2 | slerp(to: Vector2, weight: float) const
Vector2 | slide(n: Vector2) const
Vector2 | snapped(step: Vector2) const
Vector2 | snappedf(step: float) const

## Operators

bool | operator !=(right: Vector2)
Vector2 | operator *(right: Transform2D)
Vector2 | operator *(right: Vector2)
Vector2 | operator *(right: float)
Vector2 | operator *(right: int)
Vector2 | operator +(right: Vector2)
Vector2 | operator -(right: Vector2)
Vector2 | operator /(right: Vector2)
Vector2 | operator /(right: float)
Vector2 | operator /(right: int)
bool | operator <(right: Vector2)
bool | operator <=(right: Vector2)
bool | operator ==(right: Vector2)
bool | operator >(right: Vector2)
bool | operator >=(right: Vector2)
float | operator [](index: int)
Vector2 | operator unary+()
Vector2 | operator unary-()

---

## Enumerations

enum Axis
Axis AXIS_X = 0

Enumerated value for the X axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Y = 1

Enumerated value for the Y axis. Returned by max_axis_index() and min_axis_index().

---

## Constants

ZERO = Vector2(0, 0) 

Zero vector, a vector with all components set to 0.

ONE = Vector2(1, 1) 

One vector, a vector with all components set to 1.

INF = Vector2(inf, inf) 

Infinity vector, a vector with all components set to @GDScript.INF.

LEFT = Vector2(-1, 0) 

Left unit vector. Represents the direction of left.

RIGHT = Vector2(1, 0) 

Right unit vector. Represents the direction of right.

UP = Vector2(0, -1) 

Up unit vector. Y is down in 2D, so this vector points -Y.

DOWN = Vector2(0, 1) 

Down unit vector. Y is down in 2D, so this vector points +Y.

---

## Property Descriptions

float x = 0.0 

The vector's X component. Also accessible by using the index position [0].

---

float y = 0.0 

The vector's Y component. Also accessible by using the index position [1].

---

## Constructor Descriptions

Vector2 Vector2() 

Constructs a default-initialized Vector2 with all components set to 0.

---

Vector2 Vector2(from: Vector2)

Constructs a Vector2 as a copy of the given Vector2.

---

Vector2 Vector2(from: Vector2i)

Constructs a new Vector2 from Vector2i.

---

Vector2 Vector2(x: float, y: float)

Constructs a new Vector2 from the given x and y.

---

## Method Descriptions

Vector2 abs() const 

Returns a new vector with all components in absolute values (i.e. positive).

---

float angle() const 

Returns this vector's angle with respect to the positive X axis, or (1, 0) vector, in radians.

For example, Vector2.RIGHT.angle() will return zero, Vector2.DOWN.angle() will return PI / 2 (a quarter turn, or 90 degrees), and Vector2(1, -1).angle() will return -PI / 4 (a negative eighth turn, or -45 degrees).

This is equivalent to calling @GlobalScope.atan2() with y and x.

Illustration of the returned angle. [https://raw.githubusercontent.com/godotengine/godot-docs/master/img/vector2_angle.png]

---

float angle_to(to: Vector2) const 

Returns the signed angle to the given vector, in radians. The result ranges from -PI to PI (inclusive).

Illustration of the returned angle. [https://raw.githubusercontent.com/godotengine/godot-docs/master/img/vector2_angle_to.png]

---

float angle_to_point(to: Vector2) const 

Returns the signed angle between the X axis and the line from this vector to point to, in radians. The result ranges from -PI to PI (inclusive).

a.angle_to_point(b) is equivalent to (b - a).angle(). See also angle().

Illustration of the returned angle. [https://raw.githubusercontent.com/godotengine/godot-docs/master/img/vector2_angle_to_point.png]

---

float aspect() const 

Returns this vector's aspect ratio, which is x divided by y.

---

Vector2 bezier_derivative(control_1: Vector2, control_2: Vector2, end: Vector2, t: float) const 

Returns the derivative at the given t on the Bézier curve [https://en.wikipedia.org/wiki/B%C3%A9zier_curve] defined by this vector and the given control_1, control_2, and end points.

---

Vector2 bezier_interpolate(control_1: Vector2, control_2: Vector2, end: Vector2, t: float) const 

Returns the point at the given t on the Bézier curve [https://en.wikipedia.org/wiki/B%C3%A9zier_curve] defined by this vector and the given control_1, control_2, and end points.

---

Vector2 bounce(n: Vector2) const 

Returns the vector "bounced off" from a line defined by the given normal n perpendicular to the line.

Note: bounce() performs the operation that most engines and frameworks call reflect().

---

Vector2 ceil() const 

Returns a new vector with all components rounded up (towards positive infinity).

---

Vector2 clamp(min: Vector2, max: Vector2) const 

Returns a new vector with all components clamped between the components of min and max, by running @GlobalScope.clamp() on each component.

---

Vector2 clampf(min: float, max: float) const 

Returns a new vector with all components clamped between min and max, by running @GlobalScope.clamp() on each component.

---

float cross(with: Vector2) const 

Returns the 2D analog of the cross product for this vector and with.

This is the signed area of the parallelogram formed by the two vectors. If the second vector is clockwise from the first vector, then the cross product is the positive area. If counter-clockwise, the cross product is the negative area. If the two vectors are parallel this returns zero, making it useful for testing if two vectors are parallel.

Note: Cross product is not defined in 2D mathematically. This method embeds the 2D vectors in the XY plane of 3D space and uses their cross product's Z component as the analog.

---

Vector2 cubic_interpolate(b: Vector2, pre_a: Vector2, post_b: Vector2, weight: float) const 

Performs a cubic interpolation between this vector and b using pre_a and post_b as handles, and returns the result at position weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

---

Vector2 cubic_interpolate_in_time(b: Vector2, pre_a: Vector2, post_b: Vector2, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const 

Performs a cubic interpolation between this vector and b using pre_a and post_b as handles, and returns the result at position weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

It can perform smoother interpolation than cubic_interpolate() by the time values.

---

Vector2 direction_to(to: Vector2) const 

Returns the normalized vector pointing from this vector to to.

a.direction_to(b) is equivalent to (b - a).normalized(). See also normalized().

---

float distance_squared_to(to: Vector2) const 

Returns the squared Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

This method runs faster than distance_to(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

float distance_to(to: Vector2) const 

Returns the Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

---

float dot(with: Vector2) const 

Returns the dot product of this vector and with. This can be used to compare the angle between two vectors. For example, this can be used to determine whether an enemy is facing the player.

The dot product will be 0 for a right angle (90 degrees), greater than 0 for angles narrower than 90 degrees and lower than 0 for angles wider than 90 degrees.

When using unit (normalized) vectors, the result will always be between -1.0 (180 degree angle) when the vectors are facing opposite directions, and 1.0 (0 degree angle) when the vectors are aligned.

Note: a.dot(b) is equivalent to b.dot(a).

---

Vector2 floor() const 

Returns a new vector with all components rounded down (towards negative infinity).

---

Vector2 from_angle(angle: float) static 

Creates a Vector2 rotated to the given angle in radians. This is equivalent to doing Vector2(cos(angle), sin(angle)) or Vector2.RIGHT.rotated(angle).

```gdscript
print(Vector2.from_angle(0)) # Prints (1.0, 0.0)
print(Vector2(1, 0).angle()) # Prints 0.0, which is the angle used above.
print(Vector2.from_angle(PI / 2)) # Prints (0.0, 1.0)
```

Note: The length of the returned Vector2 is approximately 1.0, but is is not guaranteed to be exactly 1.0 due to floating-point precision issues. Call normalized() on the returned Vector2 if you require a unit vector.

---

bool is_equal_approx(to: Vector2) const 

Returns true if this vector and to are approximately equal, by running @GlobalScope.is_equal_approx() on each component.

---

bool is_finite() const 

Returns true if this vector is finite, by calling @GlobalScope.is_finite() on each component.

---

bool is_normalized() const 

Returns true if the vector is normalized, i.e. its length is approximately equal to 1.

---

bool is_zero_approx() const 

Returns true if this vector's values are approximately zero, by running @GlobalScope.is_zero_approx() on each component.

This method is faster than using is_equal_approx() with one value as a zero vector.

---

float length() const 

Returns the length (magnitude) of this vector.

---

float length_squared() const 

Returns the squared length (squared magnitude) of this vector.

This method runs faster than length(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

Vector2 lerp(to: Vector2, weight: float) const 

Returns the result of the linear interpolation between this vector and to by amount weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

---

Vector2 limit_length(length: float = 1.0) const 

Returns the vector with a maximum length by limiting its length to length. If the vector is non-finite, the result is undefined.

---

Vector2 max(with: Vector2) const 

Returns the component-wise maximum of this and with, equivalent to Vector2(maxf(x, with.x), maxf(y, with.y)).

---

int max_axis_index() const 

Returns the axis of the vector's highest value. See AXIS_* constants. If all components are equal, this method returns AXIS_X.

---

Vector2 maxf(with: float) const 

Returns the component-wise maximum of this and with, equivalent to Vector2(maxf(x, with), maxf(y, with)).

---

Vector2 min(with: Vector2) const 

Returns the component-wise minimum of this and with, equivalent to Vector2(minf(x, with.x), minf(y, with.y)).

---

int min_axis_index() const 

Returns the axis of the vector's lowest value. See AXIS_* constants. If all components are equal, this method returns AXIS_Y.

---

Vector2 minf(with: float) const 

Returns the component-wise minimum of this and with, equivalent to Vector2(minf(x, with), minf(y, with)).

---

Vector2 move_toward(to: Vector2, delta: float) const 

Returns a new vector moved toward to by the fixed delta amount. Will not go past the final value.

---

Vector2 normalized() const 

Returns the result of scaling the vector to unit length. Equivalent to v / v.length(). Returns (0, 0) if v.length() == 0. See also is_normalized().

Note: This function may return incorrect values if the input vector length is near zero.

---

Vector2 orthogonal() const 

Returns a perpendicular vector rotated 90 degrees counter-clockwise compared to the original, with the same length.

---

Vector2 posmod(mod: float) const 

Returns a vector composed of the @GlobalScope.fposmod() of this vector's components and mod.

---

Vector2 posmodv(modv: Vector2) const 

Returns a vector composed of the @GlobalScope.fposmod() of this vector's components and modv's components.

---

Vector2 project(b: Vector2) const 

Returns a new vector resulting from projecting this vector onto the given vector b. The resulting new vector is parallel to b. See also slide().

Note: If the vector b is a zero vector, the components of the resulting new vector will be @GDScript.NAN.

---

Vector2 reflect(line: Vector2) const 

Returns the result of reflecting the vector from a line defined by the given direction vector line.

Note: reflect() differs from what other engines and frameworks call reflect(). In other engines, reflect() takes a normal direction which is a direction perpendicular to the line. In Godot, you specify the direction of the line directly. See also bounce() which does what most engines call reflect().

---

Vector2 rotated(angle: float) const 

Returns the result of rotating this vector by angle (in radians). See also @GlobalScope.deg_to_rad().

---

Vector2 round() const 

Returns a new vector with all components rounded to the nearest integer, with halfway cases rounded away from zero.

---

Vector2 sign() const 

Returns a new vector with each component set to 1.0 if it's positive, -1.0 if it's negative, and 0.0 if it's zero. The result is identical to calling @GlobalScope.sign() on each component.

---

Vector2 slerp(to: Vector2, weight: float) const 

Returns the result of spherical linear interpolation between this vector and to, by amount weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

This method also handles interpolating the lengths if the input vectors have different lengths. For the special case of one or both input vectors having zero length, this method behaves like lerp().

---

Vector2 slide(n: Vector2) const 

Returns a new vector resulting from sliding this vector along a line with normal n. The resulting new vector is perpendicular to n, and is equivalent to this vector minus its projection on n. See also project().

Note: The vector n must be normalized. See also normalized().

---

Vector2 snapped(step: Vector2) const 

Returns a new vector with each component snapped to the nearest multiple of the corresponding component in step. This can also be used to round the components to an arbitrary number of decimals.

---

Vector2 snappedf(step: float) const 

Returns a new vector with each component snapped to the nearest multiple of step. This can also be used to round the components to an arbitrary number of decimals.

---

## Operator Descriptions

bool operator !=(right: Vector2) 

Returns true if the vectors are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

Vector2 operator *(right: Transform2D) 

Inversely transforms (multiplies) the Vector2 by the given Transform2D transformation matrix, under the assumption that the transformation basis is orthonormal (i.e. rotation/reflection is fine, scaling/skew is not).

vector * transform is equivalent to transform.inverse() * vector. See Transform2D.inverse().

For transforming by inverse of an affine transformation (e.g. with scaling) transform.affine_inverse() * vector can be used instead. See Transform2D.affine_inverse().

---

Vector2 operator *(right: Vector2) 

Multiplies each component of the Vector2 by the components of the given Vector2.

```gdscript
print(Vector2(10, 20) * Vector2(3, 4)) # Prints (30.0, 80.0)
```

---

Vector2 operator *(right: float) 

Multiplies each component of the Vector2 by the given float.

---

Vector2 operator *(right: int) 

Multiplies each component of the Vector2 by the given int.

---

Vector2 operator +(right: Vector2) 

Adds each component of the Vector2 by the components of the given Vector2.

```gdscript
print(Vector2(10, 20) + Vector2(3, 4)) # Prints (13.0, 24.0)
```

---

Vector2 operator -(right: Vector2) 

Subtracts each component of the Vector2 by the components of the given Vector2.

```gdscript
print(Vector2(10, 20) - Vector2(3, 4)) # Prints (7.0, 16.0)
```

---

Vector2 operator /(right: Vector2) 

Divides each component of the Vector2 by the components of the given Vector2.

```gdscript
print(Vector2(10, 20) / Vector2(2, 5)) # Prints (5.0, 4.0)
```

---

Vector2 operator /(right: float) 

Divides each component of the Vector2 by the given float.

---

Vector2 operator /(right: int) 

Divides each component of the Vector2 by the given int.

---

bool operator <(right: Vector2) 

Compares two Vector2 vectors by first checking if the X value of the left vector is less than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator <=(right: Vector2) 

Compares two Vector2 vectors by first checking if the X value of the left vector is less than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator ==(right: Vector2) 

Returns true if the vectors are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >(right: Vector2) 

Compares two Vector2 vectors by first checking if the X value of the left vector is greater than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >=(right: Vector2) 

Compares two Vector2 vectors by first checking if the X value of the left vector is greater than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

float operator [](index: int) 

Access vector components using their index. v[0] is equivalent to v.x, and v[1] is equivalent to v.y.

---

Vector2 operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Vector2 operator unary-() 

Returns the negative value of the Vector2. This is the same as writing Vector2(-v.x, -v.y). This operation flips the direction of the vector while keeping the same magnitude. With floats, the number zero can be either positive or negative.
# Vector2i

A 2D vector using integer coordinates.

## Description

A 2-element structure that can be used to represent 2D grid coordinates or any other pair of integers.

It uses integer coordinates and is therefore preferable to Vector2 when exact precision is required. Note that the values are limited to 32 bits, and unlike Vector2 this cannot be configured with an engine build option. Use int or PackedInt64Array if 64-bit values are needed.

Note: In a boolean context, a Vector2i will evaluate to false if it's equal to Vector2i(0, 0). Otherwise, a Vector2i will always evaluate to true.

## Tutorials

- Math documentation index
- Vector math
- 3Blue1Brown Essence of Linear Algebra [https://www.youtube.com/playlist?list=PLZHQObOWTQDPD3MizzM2xVFitgF8hE_ab]

## Properties

int | x | 0
int | y | 0

## Constructors

Vector2i | Vector2i()
Vector2i | Vector2i(from: Vector2i)
Vector2i | Vector2i(from: Vector2)
Vector2i | Vector2i(x: int, y: int)

## Methods

Vector2i | abs() const
float | aspect() const
Vector2i | clamp(min: Vector2i, max: Vector2i) const
Vector2i | clampi(min: int, max: int) const
int | distance_squared_to(to: Vector2i) const
float | distance_to(to: Vector2i) const
float | length() const
int | length_squared() const
Vector2i | max(with: Vector2i) const
int | max_axis_index() const
Vector2i | maxi(with: int) const
Vector2i | min(with: Vector2i) const
int | min_axis_index() const
Vector2i | mini(with: int) const
Vector2i | sign() const
Vector2i | snapped(step: Vector2i) const
Vector2i | snappedi(step: int) const

## Operators

bool | operator !=(right: Vector2i)
Vector2i | operator %(right: Vector2i)
Vector2i | operator %(right: int)
Vector2i | operator *(right: Vector2i)
Vector2 | operator *(right: float)
Vector2i | operator *(right: int)
Vector2i | operator +(right: Vector2i)
Vector2i | operator -(right: Vector2i)
Vector2i | operator /(right: Vector2i)
Vector2 | operator /(right: float)
Vector2i | operator /(right: int)
bool | operator <(right: Vector2i)
bool | operator <=(right: Vector2i)
bool | operator ==(right: Vector2i)
bool | operator >(right: Vector2i)
bool | operator >=(right: Vector2i)
int | operator [](index: int)
Vector2i | operator unary+()
Vector2i | operator unary-()

---

## Enumerations

enum Axis
Axis AXIS_X = 0

Enumerated value for the X axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Y = 1

Enumerated value for the Y axis. Returned by max_axis_index() and min_axis_index().

---

## Constants

ZERO = Vector2i(0, 0) 

Zero vector, a vector with all components set to 0.

ONE = Vector2i(1, 1) 

One vector, a vector with all components set to 1.

MIN = Vector2i(-2147483648, -2147483648) 

Min vector, a vector with all components equal to INT32_MIN. Can be used as a negative integer equivalent of Vector2.INF.

MAX = Vector2i(2147483647, 2147483647) 

Max vector, a vector with all components equal to INT32_MAX. Can be used as an integer equivalent of Vector2.INF.

LEFT = Vector2i(-1, 0) 

Left unit vector. Represents the direction of left.

RIGHT = Vector2i(1, 0) 

Right unit vector. Represents the direction of right.

UP = Vector2i(0, -1) 

Up unit vector. Y is down in 2D, so this vector points -Y.

DOWN = Vector2i(0, 1) 

Down unit vector. Y is down in 2D, so this vector points +Y.

---

## Property Descriptions

int x = 0 

The vector's X component. Also accessible by using the index position [0].

---

int y = 0 

The vector's Y component. Also accessible by using the index position [1].

---

## Constructor Descriptions

Vector2i Vector2i() 

Constructs a default-initialized Vector2i with all components set to 0.

---

Vector2i Vector2i(from: Vector2i)

Constructs a Vector2i as a copy of the given Vector2i.

---

Vector2i Vector2i(from: Vector2)

Constructs a new Vector2i from the given Vector2 by truncating components' fractional parts (rounding towards zero). For a different behavior consider passing the result of Vector2.ceil(), Vector2.floor() or Vector2.round() to this constructor instead.

---

Vector2i Vector2i(x: int, y: int)

Constructs a new Vector2i from the given x and y.

---

## Method Descriptions

Vector2i abs() const 

Returns a new vector with all components in absolute values (i.e. positive).

---

float aspect() const 

Returns the aspect ratio of this vector, the ratio of x to y.

---

Vector2i clamp(min: Vector2i, max: Vector2i) const 

Returns a new vector with all components clamped between the components of min and max, by running @GlobalScope.clamp() on each component.

---

Vector2i clampi(min: int, max: int) const 

Returns a new vector with all components clamped between min and max, by running @GlobalScope.clamp() on each component.

---

int distance_squared_to(to: Vector2i) const 

Returns the squared Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

This method runs faster than distance_to(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

float distance_to(to: Vector2i) const 

Returns the Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

---

float length() const 

Returns the length (magnitude) of this vector.

---

int length_squared() const 

Returns the squared length (squared magnitude) of this vector.

This method runs faster than length(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

Vector2i max(with: Vector2i) const 

Returns the component-wise maximum of this and with, equivalent to Vector2i(maxi(x, with.x), maxi(y, with.y)).

---

int max_axis_index() const 

Returns the axis of the vector's highest value. See AXIS_* constants. If all components are equal, this method returns AXIS_X.

---

Vector2i maxi(with: int) const 

Returns the component-wise maximum of this and with, equivalent to Vector2i(maxi(x, with), maxi(y, with)).

---

Vector2i min(with: Vector2i) const 

Returns the component-wise minimum of this and with, equivalent to Vector2i(mini(x, with.x), mini(y, with.y)).

---

int min_axis_index() const 

Returns the axis of the vector's lowest value. See AXIS_* constants. If all components are equal, this method returns AXIS_Y.

---

Vector2i mini(with: int) const 

Returns the component-wise minimum of this and with, equivalent to Vector2i(mini(x, with), mini(y, with)).

---

Vector2i sign() const 

Returns a new vector with each component set to 1 if it's positive, -1 if it's negative, and 0 if it's zero. The result is identical to calling @GlobalScope.sign() on each component.

---

Vector2i snapped(step: Vector2i) const 

Returns a new vector with each component snapped to the closest multiple of the corresponding component in step.

---

Vector2i snappedi(step: int) const 

Returns a new vector with each component snapped to the closest multiple of step.

---

## Operator Descriptions

bool operator !=(right: Vector2i) 

Returns true if the vectors are not equal.

---

Vector2i operator %(right: Vector2i) 

Gets the remainder of each component of the Vector2i with the components of the given Vector2i. This operation uses truncated division, which is often not desired as it does not work well with negative numbers. Consider using @GlobalScope.posmod() instead if you want to handle negative numbers.

```gdscript
print(Vector2i(10, -20) % Vector2i(7, 8)) # Prints (3, -4)
```

---

Vector2i operator %(right: int) 

Gets the remainder of each component of the Vector2i with the given int. This operation uses truncated division, which is often not desired as it does not work well with negative numbers. Consider using @GlobalScope.posmod() instead if you want to handle negative numbers.

```gdscript
print(Vector2i(10, -20) % 7) # Prints (3, -6)
```

---

Vector2i operator *(right: Vector2i) 

Multiplies each component of the Vector2i by the components of the given Vector2i.

```gdscript
print(Vector2i(10, 20) * Vector2i(3, 4)) # Prints (30, 80)
```

---

Vector2 operator *(right: float) 

Multiplies each component of the Vector2i by the given float. Returns a Vector2.

```gdscript
print(Vector2i(10, 15) * 0.9) # Prints (9.0, 13.5)
```

---

Vector2i operator *(right: int) 

Multiplies each component of the Vector2i by the given int.

---

Vector2i operator +(right: Vector2i) 

Adds each component of the Vector2i by the components of the given Vector2i.

```gdscript
print(Vector2i(10, 20) + Vector2i(3, 4)) # Prints (13, 24)
```

---

Vector2i operator -(right: Vector2i) 

Subtracts each component of the Vector2i by the components of the given Vector2i.

```gdscript
print(Vector2i(10, 20) - Vector2i(3, 4)) # Prints (7, 16)
```

---

Vector2i operator /(right: Vector2i) 

Divides each component of the Vector2i by the components of the given Vector2i.

```gdscript
print(Vector2i(10, 20) / Vector2i(2, 5)) # Prints (5, 4)
```

---

Vector2 operator /(right: float) 

Divides each component of the Vector2i by the given float. Returns a Vector2.

```gdscript
print(Vector2i(1, 2) / 2.5) # Prints (0.4, 0.8)
```

---

Vector2i operator /(right: int) 

Divides each component of the Vector2i by the given int.

---

bool operator <(right: Vector2i) 

Compares two Vector2i vectors by first checking if the X value of the left vector is less than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

---

bool operator <=(right: Vector2i) 

Compares two Vector2i vectors by first checking if the X value of the left vector is less than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

---

bool operator ==(right: Vector2i) 

Returns true if the vectors are equal.

---

bool operator >(right: Vector2i) 

Compares two Vector2i vectors by first checking if the X value of the left vector is greater than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

---

bool operator >=(right: Vector2i) 

Compares two Vector2i vectors by first checking if the X value of the left vector is greater than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors. This operator is useful for sorting vectors.

---

int operator [](index: int) 

Access vector components using their index. v[0] is equivalent to v.x, and v[1] is equivalent to v.y.

---

Vector2i operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Vector2i operator unary-() 

Returns the negative value of the Vector2i. This is the same as writing Vector2i(-v.x, -v.y). This operation flips the direction of the vector while keeping the same magnitude.
# Vector3

A 3D vector using floating-point coordinates.

## Description

A 3-element structure that can be used to represent 3D coordinates or any other triplet of numeric values.

It uses floating-point coordinates. By default, these floating-point values use 32-bit precision, unlike float which is always 64-bit. If double precision is needed, compile the engine with the option precision=double.

See Vector3i for its integer counterpart.

Note: In a boolean context, a Vector3 will evaluate to false if it's equal to Vector3(0, 0, 0). Otherwise, a Vector3 will always evaluate to true.

## Tutorials

- Math documentation index
- Vector math
- Advanced vector math
- 3Blue1Brown Essence of Linear Algebra [https://www.youtube.com/playlist?list=PLZHQObOWTQDPD3MizzM2xVFitgF8hE_ab]
- Matrix Transform Demo [https://godotengine.org/asset-library/asset/2787]
- All 3D Demos [https://github.com/godotengine/godot-demo-projects/tree/master/3d]

## Properties

float | x | 0.0
float | y | 0.0
float | z | 0.0

## Constructors

Vector3 | Vector3()
Vector3 | Vector3(from: Vector3)
Vector3 | Vector3(from: Vector3i)
Vector3 | Vector3(x: float, y: float, z: float)

## Methods

Vector3 | abs() const
float | angle_to(to: Vector3) const
Vector3 | bezier_derivative(control_1: Vector3, control_2: Vector3, end: Vector3, t: float) const
Vector3 | bezier_interpolate(control_1: Vector3, control_2: Vector3, end: Vector3, t: float) const
Vector3 | bounce(n: Vector3) const
Vector3 | ceil() const
Vector3 | clamp(min: Vector3, max: Vector3) const
Vector3 | clampf(min: float, max: float) const
Vector3 | cross(with: Vector3) const
Vector3 | cubic_interpolate(b: Vector3, pre_a: Vector3, post_b: Vector3, weight: float) const
Vector3 | cubic_interpolate_in_time(b: Vector3, pre_a: Vector3, post_b: Vector3, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const
Vector3 | direction_to(to: Vector3) const
float | distance_squared_to(to: Vector3) const
float | distance_to(to: Vector3) const
float | dot(with: Vector3) const
Vector3 | floor() const
Vector3 | inverse() const
bool | is_equal_approx(to: Vector3) const
bool | is_finite() const
bool | is_normalized() const
bool | is_zero_approx() const
float | length() const
float | length_squared() const
Vector3 | lerp(to: Vector3, weight: float) const
Vector3 | limit_length(length: float = 1.0) const
Vector3 | max(with: Vector3) const
int | max_axis_index() const
Vector3 | maxf(with: float) const
Vector3 | min(with: Vector3) const
int | min_axis_index() const
Vector3 | minf(with: float) const
Vector3 | move_toward(to: Vector3, delta: float) const
Vector3 | normalized() const
Vector3 | octahedron_decode(uv: Vector2) static
Vector2 | octahedron_encode() const
Basis | outer(with: Vector3) const
Vector3 | posmod(mod: float) const
Vector3 | posmodv(modv: Vector3) const
Vector3 | project(b: Vector3) const
Vector3 | reflect(n: Vector3) const
Vector3 | rotated(axis: Vector3, angle: float) const
Vector3 | round() const
Vector3 | sign() const
float | signed_angle_to(to: Vector3, axis: Vector3) const
Vector3 | slerp(to: Vector3, weight: float) const
Vector3 | slide(n: Vector3) const
Vector3 | snapped(step: Vector3) const
Vector3 | snappedf(step: float) const

## Operators

bool | operator !=(right: Vector3)
Vector3 | operator *(right: Basis)
Vector3 | operator *(right: Quaternion)
Vector3 | operator *(right: Transform3D)
Vector3 | operator *(right: Vector3)
Vector3 | operator *(right: float)
Vector3 | operator *(right: int)
Vector3 | operator +(right: Vector3)
Vector3 | operator -(right: Vector3)
Vector3 | operator /(right: Vector3)
Vector3 | operator /(right: float)
Vector3 | operator /(right: int)
bool | operator <(right: Vector3)
bool | operator <=(right: Vector3)
bool | operator ==(right: Vector3)
bool | operator >(right: Vector3)
bool | operator >=(right: Vector3)
float | operator [](index: int)
Vector3 | operator unary+()
Vector3 | operator unary-()

---

## Enumerations

enum Axis
Axis AXIS_X = 0

Enumerated value for the X axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Y = 1

Enumerated value for the Y axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Z = 2

Enumerated value for the Z axis. Returned by max_axis_index() and min_axis_index().

---

## Constants

ZERO = Vector3(0, 0, 0) 

Zero vector, a vector with all components set to 0.

ONE = Vector3(1, 1, 1) 

One vector, a vector with all components set to 1.

INF = Vector3(inf, inf, inf) 

Infinity vector, a vector with all components set to @GDScript.INF.

LEFT = Vector3(-1, 0, 0) 

Left unit vector. Represents the local direction of left, and the global direction of west.

RIGHT = Vector3(1, 0, 0) 

Right unit vector. Represents the local direction of right, and the global direction of east.

UP = Vector3(0, 1, 0) 

Up unit vector.

DOWN = Vector3(0, -1, 0) 

Down unit vector.

FORWARD = Vector3(0, 0, -1) 

Forward unit vector. Represents the local direction of forward, and the global direction of north. Keep in mind that the forward direction for lights, cameras, etc is different from 3D assets like characters, which face towards the camera by convention. Use MODEL_FRONT and similar constants when working in 3D asset space.

BACK = Vector3(0, 0, 1) 

Back unit vector. Represents the local direction of back, and the global direction of south.

MODEL_LEFT = Vector3(1, 0, 0) 

Unit vector pointing towards the left side of imported 3D assets.

MODEL_RIGHT = Vector3(-1, 0, 0) 

Unit vector pointing towards the right side of imported 3D assets.

MODEL_TOP = Vector3(0, 1, 0) 

Unit vector pointing towards the top side (up) of imported 3D assets.

MODEL_BOTTOM = Vector3(0, -1, 0) 

Unit vector pointing towards the bottom side (down) of imported 3D assets.

MODEL_FRONT = Vector3(0, 0, 1) 

Unit vector pointing towards the front side (facing forward) of imported 3D assets.

MODEL_REAR = Vector3(0, 0, -1) 

Unit vector pointing towards the rear side (back) of imported 3D assets.

---

## Property Descriptions

float x = 0.0 

The vector's X component. Also accessible by using the index position [0].

---

float y = 0.0 

The vector's Y component. Also accessible by using the index position [1].

---

float z = 0.0 

The vector's Z component. Also accessible by using the index position [2].

---

## Constructor Descriptions

Vector3 Vector3() 

Constructs a default-initialized Vector3 with all components set to 0.

---

Vector3 Vector3(from: Vector3)

Constructs a Vector3 as a copy of the given Vector3.

---

Vector3 Vector3(from: Vector3i)

Constructs a new Vector3 from Vector3i.

---

Vector3 Vector3(x: float, y: float, z: float)

Returns a Vector3 with the given components.

---

## Method Descriptions

Vector3 abs() const 

Returns a new vector with all components in absolute values (i.e. positive).

---

float angle_to(to: Vector3) const 

Returns the unsigned minimum angle to the given vector, in radians.

---

Vector3 bezier_derivative(control_1: Vector3, control_2: Vector3, end: Vector3, t: float) const 

Returns the derivative at the given t on the Bézier curve [https://en.wikipedia.org/wiki/B%C3%A9zier_curve] defined by this vector and the given control_1, control_2, and end points.

---

Vector3 bezier_interpolate(control_1: Vector3, control_2: Vector3, end: Vector3, t: float) const 

Returns the point at the given t on the Bézier curve [https://en.wikipedia.org/wiki/B%C3%A9zier_curve] defined by this vector and the given control_1, control_2, and end points.

---

Vector3 bounce(n: Vector3) const 

Returns the vector "bounced off" from a plane defined by the given normal n.

Note: bounce() performs the operation that most engines and frameworks call reflect().

---

Vector3 ceil() const 

Returns a new vector with all components rounded up (towards positive infinity).

---

Vector3 clamp(min: Vector3, max: Vector3) const 

Returns a new vector with all components clamped between the components of min and max, by running @GlobalScope.clamp() on each component.

---

Vector3 clampf(min: float, max: float) const 

Returns a new vector with all components clamped between min and max, by running @GlobalScope.clamp() on each component.

---

Vector3 cross(with: Vector3) const 

Returns the cross product of this vector and with.

This returns a vector perpendicular to both this and with, which would be the normal vector of the plane defined by the two vectors. As there are two such vectors, in opposite directions, this method returns the vector defined by a right-handed coordinate system. If the two vectors are parallel this returns an empty vector, making it useful for testing if two vectors are parallel.

---

Vector3 cubic_interpolate(b: Vector3, pre_a: Vector3, post_b: Vector3, weight: float) const 

Performs a cubic interpolation between this vector and b using pre_a and post_b as handles, and returns the result at position weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

---

Vector3 cubic_interpolate_in_time(b: Vector3, pre_a: Vector3, post_b: Vector3, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const 

Performs a cubic interpolation between this vector and b using pre_a and post_b as handles, and returns the result at position weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

It can perform smoother interpolation than cubic_interpolate() by the time values.

---

Vector3 direction_to(to: Vector3) const 

Returns the normalized vector pointing from this vector to to. This is equivalent to using (b - a).normalized().

---

float distance_squared_to(to: Vector3) const 

Returns the squared Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

This method runs faster than distance_to(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

float distance_to(to: Vector3) const 

Returns the Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

---

float dot(with: Vector3) const 

Returns the dot product of this vector and with. This can be used to compare the angle between two vectors. For example, this can be used to determine whether an enemy is facing the player.

The dot product will be 0 for a right angle (90 degrees), greater than 0 for angles narrower than 90 degrees and lower than 0 for angles wider than 90 degrees.

When using unit (normalized) vectors, the result will always be between -1.0 (180 degree angle) when the vectors are facing opposite directions, and 1.0 (0 degree angle) when the vectors are aligned.

Note: a.dot(b) is equivalent to b.dot(a).

---

Vector3 floor() const 

Returns a new vector with all components rounded down (towards negative infinity).

---

Vector3 inverse() const 

Returns the inverse of the vector. This is the same as Vector3(1.0 / v.x, 1.0 / v.y, 1.0 / v.z).

---

bool is_equal_approx(to: Vector3) const 

Returns true if this vector and to are approximately equal, by running @GlobalScope.is_equal_approx() on each component.

---

bool is_finite() const 

Returns true if this vector is finite, by calling @GlobalScope.is_finite() on each component.

---

bool is_normalized() const 

Returns true if the vector is normalized, i.e. its length is approximately equal to 1.

---

bool is_zero_approx() const 

Returns true if this vector's values are approximately zero, by running @GlobalScope.is_zero_approx() on each component.

This method is faster than using is_equal_approx() with one value as a zero vector.

---

float length() const 

Returns the length (magnitude) of this vector.

---

float length_squared() const 

Returns the squared length (squared magnitude) of this vector.

This method runs faster than length(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

Vector3 lerp(to: Vector3, weight: float) const 

Returns the result of the linear interpolation between this vector and to by amount weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

---

Vector3 limit_length(length: float = 1.0) const 

Returns the vector with a maximum length by limiting its length to length. If the vector is non-finite, the result is undefined.

---

Vector3 max(with: Vector3) const 

Returns the component-wise maximum of this and with, equivalent to Vector3(maxf(x, with.x), maxf(y, with.y), maxf(z, with.z)).

---

int max_axis_index() const 

Returns the axis of the vector's highest value. See AXIS_* constants. If all components are equal, this method returns AXIS_X.

---

Vector3 maxf(with: float) const 

Returns the component-wise maximum of this and with, equivalent to Vector3(maxf(x, with), maxf(y, with), maxf(z, with)).

---

Vector3 min(with: Vector3) const 

Returns the component-wise minimum of this and with, equivalent to Vector3(minf(x, with.x), minf(y, with.y), minf(z, with.z)).

---

int min_axis_index() const 

Returns the axis of the vector's lowest value. See AXIS_* constants. If all components are equal, this method returns AXIS_Z.

---

Vector3 minf(with: float) const 

Returns the component-wise minimum of this and with, equivalent to Vector3(minf(x, with), minf(y, with), minf(z, with)).

---

Vector3 move_toward(to: Vector3, delta: float) const 

Returns a new vector moved toward to by the fixed delta amount. Will not go past the final value.

---

Vector3 normalized() const 

Returns the result of scaling the vector to unit length. Equivalent to v / v.length(). Returns (0, 0, 0) if v.length() == 0. See also is_normalized().

Note: This function may return incorrect values if the input vector length is near zero.

---

Vector3 octahedron_decode(uv: Vector2) static 

Returns the Vector3 from an octahedral-compressed form created using octahedron_encode() (stored as a Vector2).

---

Vector2 octahedron_encode() const 

Returns the octahedral-encoded (oct32) form of this Vector3 as a Vector2. Since a Vector2 occupies 1/3 less memory compared to Vector3, this form of compression can be used to pass greater amounts of normalized() Vector3s without increasing storage or memory requirements. See also octahedron_decode().

Note: octahedron_encode() can only be used for normalized() vectors. octahedron_encode() does not check whether this Vector3 is normalized, and will return a value that does not decompress to the original value if the Vector3 is not normalized.

Note: Octahedral compression is lossy, although visual differences are rarely perceptible in real world scenarios.

---

Basis outer(with: Vector3) const 

Returns the outer product with with.

---

Vector3 posmod(mod: float) const 

Returns a vector composed of the @GlobalScope.fposmod() of this vector's components and mod.

---

Vector3 posmodv(modv: Vector3) const 

Returns a vector composed of the @GlobalScope.fposmod() of this vector's components and modv's components.

---

Vector3 project(b: Vector3) const 

Returns a new vector resulting from projecting this vector onto the given vector b. The resulting new vector is parallel to b. See also slide().

Note: If the vector b is a zero vector, the components of the resulting new vector will be @GDScript.NAN.

---

Vector3 reflect(n: Vector3) const 

Returns the result of reflecting the vector through a plane defined by the given normal vector n.

Note: reflect() differs from what other engines and frameworks call reflect(). In other engines, reflect() returns the result of the vector reflected by the given plane. The reflection thus passes through the given normal. While in Godot the reflection passes through the plane and can be thought of as bouncing off the normal. See also bounce() which does what most engines call reflect().

---

Vector3 rotated(axis: Vector3, angle: float) const 

Returns the result of rotating this vector around a given axis by angle (in radians). The axis must be a normalized vector. See also @GlobalScope.deg_to_rad().

---

Vector3 round() const 

Returns a new vector with all components rounded to the nearest integer, with halfway cases rounded away from zero.

---

Vector3 sign() const 

Returns a new vector with each component set to 1.0 if it's positive, -1.0 if it's negative, and 0.0 if it's zero. The result is identical to calling @GlobalScope.sign() on each component.

---

float signed_angle_to(to: Vector3, axis: Vector3) const 

Returns the signed angle to the given vector, in radians. The sign of the angle is positive in a counter-clockwise direction and negative in a clockwise direction when viewed from the side specified by the axis.

---

Vector3 slerp(to: Vector3, weight: float) const 

Returns the result of spherical linear interpolation between this vector and to, by amount weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

This method also handles interpolating the lengths if the input vectors have different lengths. For the special case of one or both input vectors having zero length, this method behaves like lerp().

---

Vector3 slide(n: Vector3) const 

Returns a new vector resulting from sliding this vector along a plane with normal n. The resulting new vector is perpendicular to n, and is equivalent to this vector minus its projection on n. See also project().

Note: The vector n must be normalized. See also normalized().

---

Vector3 snapped(step: Vector3) const 

Returns a new vector with each component snapped to the nearest multiple of the corresponding component in step. This can also be used to round the components to an arbitrary number of decimals.

---

Vector3 snappedf(step: float) const 

Returns a new vector with each component snapped to the nearest multiple of step. This can also be used to round the components to an arbitrary number of decimals.

---

## Operator Descriptions

bool operator !=(right: Vector3) 

Returns true if the vectors are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

Vector3 operator *(right: Basis) 

Inversely transforms (multiplies) the Vector3 by the given Basis matrix, under the assumption that the basis is orthonormal (i.e. rotation/reflection is fine, scaling/skew is not).

vector * basis is equivalent to basis.transposed() * vector. See Basis.transposed().

For transforming by inverse of a non-orthonormal basis (e.g. with scaling) basis.inverse() * vector can be used instead. See Basis.inverse().

---

Vector3 operator *(right: Quaternion) 

Inversely transforms (multiplies) the Vector3 by the given Quaternion.

vector * quaternion is equivalent to quaternion.inverse() * vector. See Quaternion.inverse().

---

Vector3 operator *(right: Transform3D) 

Inversely transforms (multiplies) the Vector3 by the given Transform3D transformation matrix, under the assumption that the transformation basis is orthonormal (i.e. rotation/reflection is fine, scaling/skew is not).

vector * transform is equivalent to transform.inverse() * vector. See Transform3D.inverse().

For transforming by inverse of an affine transformation (e.g. with scaling) transform.affine_inverse() * vector can be used instead. See Transform3D.affine_inverse().

---

Vector3 operator *(right: Vector3) 

Multiplies each component of the Vector3 by the components of the given Vector3.

```gdscript
print(Vector3(10, 20, 30) * Vector3(3, 4, 5)) # Prints (30.0, 80.0, 150.0)
```

---

Vector3 operator *(right: float) 

Multiplies each component of the Vector3 by the given float.

---

Vector3 operator *(right: int) 

Multiplies each component of the Vector3 by the given int.

---

Vector3 operator +(right: Vector3) 

Adds each component of the Vector3 by the components of the given Vector3.

```gdscript
print(Vector3(10, 20, 30) + Vector3(3, 4, 5)) # Prints (13.0, 24.0, 35.0)
```

---

Vector3 operator -(right: Vector3) 

Subtracts each component of the Vector3 by the components of the given Vector3.

```gdscript
print(Vector3(10, 20, 30) - Vector3(3, 4, 5)) # Prints (7.0, 16.0, 25.0)
```

---

Vector3 operator /(right: Vector3) 

Divides each component of the Vector3 by the components of the given Vector3.

```gdscript
print(Vector3(10, 20, 30) / Vector3(2, 5, 3)) # Prints (5.0, 4.0, 10.0)
```

---

Vector3 operator /(right: float) 

Divides each component of the Vector3 by the given float.

---

Vector3 operator /(right: int) 

Divides each component of the Vector3 by the given int.

---

bool operator <(right: Vector3) 

Compares two Vector3 vectors by first checking if the X value of the left vector is less than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator <=(right: Vector3) 

Compares two Vector3 vectors by first checking if the X value of the left vector is less than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator ==(right: Vector3) 

Returns true if the vectors are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >(right: Vector3) 

Compares two Vector3 vectors by first checking if the X value of the left vector is greater than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >=(right: Vector3) 

Compares two Vector3 vectors by first checking if the X value of the left vector is greater than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

float operator [](index: int) 

Access vector components using their index. v[0] is equivalent to v.x, v[1] is equivalent to v.y, and v[2] is equivalent to v.z.

---

Vector3 operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Vector3 operator unary-() 

Returns the negative value of the Vector3. This is the same as writing Vector3(-v.x, -v.y, -v.z). This operation flips the direction of the vector while keeping the same magnitude. With floats, the number zero can be either positive or negative.
# Vector3i

A 3D vector using integer coordinates.

## Description

A 3-element structure that can be used to represent 3D grid coordinates or any other triplet of integers.

It uses integer coordinates and is therefore preferable to Vector3 when exact precision is required. Note that the values are limited to 32 bits, and unlike Vector3 this cannot be configured with an engine build option. Use int or PackedInt64Array if 64-bit values are needed.

Note: In a boolean context, a Vector3i will evaluate to false if it's equal to Vector3i(0, 0, 0). Otherwise, a Vector3i will always evaluate to true.

## Tutorials

- Math documentation index
- Vector math
- 3Blue1Brown Essence of Linear Algebra [https://www.youtube.com/playlist?list=PLZHQObOWTQDPD3MizzM2xVFitgF8hE_ab]

## Properties

int | x | 0
int | y | 0
int | z | 0

## Constructors

Vector3i | Vector3i()
Vector3i | Vector3i(from: Vector3i)
Vector3i | Vector3i(from: Vector3)
Vector3i | Vector3i(x: int, y: int, z: int)

## Methods

Vector3i | abs() const
Vector3i | clamp(min: Vector3i, max: Vector3i) const
Vector3i | clampi(min: int, max: int) const
int | distance_squared_to(to: Vector3i) const
float | distance_to(to: Vector3i) const
float | length() const
int | length_squared() const
Vector3i | max(with: Vector3i) const
int | max_axis_index() const
Vector3i | maxi(with: int) const
Vector3i | min(with: Vector3i) const
int | min_axis_index() const
Vector3i | mini(with: int) const
Vector3i | sign() const
Vector3i | snapped(step: Vector3i) const
Vector3i | snappedi(step: int) const

## Operators

bool | operator !=(right: Vector3i)
Vector3i | operator %(right: Vector3i)
Vector3i | operator %(right: int)
Vector3i | operator *(right: Vector3i)
Vector3 | operator *(right: float)
Vector3i | operator *(right: int)
Vector3i | operator +(right: Vector3i)
Vector3i | operator -(right: Vector3i)
Vector3i | operator /(right: Vector3i)
Vector3 | operator /(right: float)
Vector3i | operator /(right: int)
bool | operator <(right: Vector3i)
bool | operator <=(right: Vector3i)
bool | operator ==(right: Vector3i)
bool | operator >(right: Vector3i)
bool | operator >=(right: Vector3i)
int | operator [](index: int)
Vector3i | operator unary+()
Vector3i | operator unary-()

---

## Enumerations

enum Axis
Axis AXIS_X = 0

Enumerated value for the X axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Y = 1

Enumerated value for the Y axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Z = 2

Enumerated value for the Z axis. Returned by max_axis_index() and min_axis_index().

---

## Constants

ZERO = Vector3i(0, 0, 0) 

Zero vector, a vector with all components set to 0.

ONE = Vector3i(1, 1, 1) 

One vector, a vector with all components set to 1.

MIN = Vector3i(-2147483648, -2147483648, -2147483648) 

Min vector, a vector with all components equal to INT32_MIN. Can be used as a negative integer equivalent of Vector3.INF.

MAX = Vector3i(2147483647, 2147483647, 2147483647) 

Max vector, a vector with all components equal to INT32_MAX. Can be used as an integer equivalent of Vector3.INF.

LEFT = Vector3i(-1, 0, 0) 

Left unit vector. Represents the local direction of left, and the global direction of west.

RIGHT = Vector3i(1, 0, 0) 

Right unit vector. Represents the local direction of right, and the global direction of east.

UP = Vector3i(0, 1, 0) 

Up unit vector.

DOWN = Vector3i(0, -1, 0) 

Down unit vector.

FORWARD = Vector3i(0, 0, -1) 

Forward unit vector. Represents the local direction of forward, and the global direction of north.

BACK = Vector3i(0, 0, 1) 

Back unit vector. Represents the local direction of back, and the global direction of south.

---

## Property Descriptions

int x = 0 

The vector's X component. Also accessible by using the index position [0].

---

int y = 0 

The vector's Y component. Also accessible by using the index position [1].

---

int z = 0 

The vector's Z component. Also accessible by using the index position [2].

---

## Constructor Descriptions

Vector3i Vector3i() 

Constructs a default-initialized Vector3i with all components set to 0.

---

Vector3i Vector3i(from: Vector3i)

Constructs a Vector3i as a copy of the given Vector3i.

---

Vector3i Vector3i(from: Vector3)

Constructs a new Vector3i from the given Vector3 by truncating components' fractional parts (rounding towards zero). For a different behavior consider passing the result of Vector3.ceil(), Vector3.floor() or Vector3.round() to this constructor instead.

---

Vector3i Vector3i(x: int, y: int, z: int)

Returns a Vector3i with the given components.

---

## Method Descriptions

Vector3i abs() const 

Returns a new vector with all components in absolute values (i.e. positive).

---

Vector3i clamp(min: Vector3i, max: Vector3i) const 

Returns a new vector with all components clamped between the components of min and max, by running @GlobalScope.clamp() on each component.

---

Vector3i clampi(min: int, max: int) const 

Returns a new vector with all components clamped between min and max, by running @GlobalScope.clamp() on each component.

---

int distance_squared_to(to: Vector3i) const 

Returns the squared Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

This method runs faster than distance_to(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

float distance_to(to: Vector3i) const 

Returns the Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

---

float length() const 

Returns the length (magnitude) of this vector.

---

int length_squared() const 

Returns the squared length (squared magnitude) of this vector.

This method runs faster than length(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

Vector3i max(with: Vector3i) const 

Returns the component-wise maximum of this and with, equivalent to Vector3i(maxi(x, with.x), maxi(y, with.y), maxi(z, with.z)).

---

int max_axis_index() const 

Returns the axis of the vector's highest value. See AXIS_* constants. If all components are equal, this method returns AXIS_X.

---

Vector3i maxi(with: int) const 

Returns the component-wise maximum of this and with, equivalent to Vector3i(maxi(x, with), maxi(y, with), maxi(z, with)).

---

Vector3i min(with: Vector3i) const 

Returns the component-wise minimum of this and with, equivalent to Vector3i(mini(x, with.x), mini(y, with.y), mini(z, with.z)).

---

int min_axis_index() const 

Returns the axis of the vector's lowest value. See AXIS_* constants. If all components are equal, this method returns AXIS_Z.

---

Vector3i mini(with: int) const 

Returns the component-wise minimum of this and with, equivalent to Vector3i(mini(x, with), mini(y, with), mini(z, with)).

---

Vector3i sign() const 

Returns a new vector with each component set to 1 if it's positive, -1 if it's negative, and 0 if it's zero. The result is identical to calling @GlobalScope.sign() on each component.

---

Vector3i snapped(step: Vector3i) const 

Returns a new vector with each component snapped to the closest multiple of the corresponding component in step.

---

Vector3i snappedi(step: int) const 

Returns a new vector with each component snapped to the closest multiple of step.

---

## Operator Descriptions

bool operator !=(right: Vector3i) 

Returns true if the vectors are not equal.

---

Vector3i operator %(right: Vector3i) 

Gets the remainder of each component of the Vector3i with the components of the given Vector3i. This operation uses truncated division, which is often not desired as it does not work well with negative numbers. Consider using @GlobalScope.posmod() instead if you want to handle negative numbers.

```gdscript
print(Vector3i(10, -20, 30) % Vector3i(7, 8, 9)) # Prints (3, -4, 3)
```

---

Vector3i operator %(right: int) 

Gets the remainder of each component of the Vector3i with the given int. This operation uses truncated division, which is often not desired as it does not work well with negative numbers. Consider using @GlobalScope.posmod() instead if you want to handle negative numbers.

```gdscript
print(Vector3i(10, -20, 30) % 7) # Prints (3, -6, 2)
```

---

Vector3i operator *(right: Vector3i) 

Multiplies each component of the Vector3i by the components of the given Vector3i.

```gdscript
print(Vector3i(10, 20, 30) * Vector3i(3, 4, 5)) # Prints (30, 80, 150)
```

---

Vector3 operator *(right: float) 

Multiplies each component of the Vector3i by the given float. Returns a Vector3.

```gdscript
print(Vector3i(10, 15, 20) * 0.9) # Prints (9.0, 13.5, 18.0)
```

---

Vector3i operator *(right: int) 

Multiplies each component of the Vector3i by the given int.

---

Vector3i operator +(right: Vector3i) 

Adds each component of the Vector3i by the components of the given Vector3i.

```gdscript
print(Vector3i(10, 20, 30) + Vector3i(3, 4, 5)) # Prints (13, 24, 35)
```

---

Vector3i operator -(right: Vector3i) 

Subtracts each component of the Vector3i by the components of the given Vector3i.

```gdscript
print(Vector3i(10, 20, 30) - Vector3i(3, 4, 5)) # Prints (7, 16, 25)
```

---

Vector3i operator /(right: Vector3i) 

Divides each component of the Vector3i by the components of the given Vector3i.

```gdscript
print(Vector3i(10, 20, 30) / Vector3i(2, 5, 3)) # Prints (5, 4, 10)
```

---

Vector3 operator /(right: float) 

Divides each component of the Vector3i by the given float. Returns a Vector3.

```gdscript
print(Vector3i(1, 2, 3) / 2.5) # Prints (0.4, 0.8, 1.2)
```

---

Vector3i operator /(right: int) 

Divides each component of the Vector3i by the given int.

---

bool operator <(right: Vector3i) 

Compares two Vector3i vectors by first checking if the X value of the left vector is less than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

---

bool operator <=(right: Vector3i) 

Compares two Vector3i vectors by first checking if the X value of the left vector is less than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

---

bool operator ==(right: Vector3i) 

Returns true if the vectors are equal.

---

bool operator >(right: Vector3i) 

Compares two Vector3i vectors by first checking if the X value of the left vector is greater than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

---

bool operator >=(right: Vector3i) 

Compares two Vector3i vectors by first checking if the X value of the left vector is greater than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, and then with the Z values. This operator is useful for sorting vectors.

---

int operator [](index: int) 

Access vector components using their index. v[0] is equivalent to v.x, v[1] is equivalent to v.y, and v[2] is equivalent to v.z.

---

Vector3i operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Vector3i operator unary-() 

Returns the negative value of the Vector3i. This is the same as writing Vector3i(-v.x, -v.y, -v.z). This operation flips the direction of the vector while keeping the same magnitude.
# Vector4

A 4D vector using floating-point coordinates.

## Description

A 4-element structure that can be used to represent 4D coordinates or any other quadruplet of numeric values.

It uses floating-point coordinates. By default, these floating-point values use 32-bit precision, unlike float which is always 64-bit. If double precision is needed, compile the engine with the option precision=double.

See Vector4i for its integer counterpart.

Note: In a boolean context, a Vector4 will evaluate to false if it's equal to Vector4(0, 0, 0, 0). Otherwise, a Vector4 will always evaluate to true.

## Properties

float | w | 0.0
float | x | 0.0
float | y | 0.0
float | z | 0.0

## Constructors

Vector4 | Vector4()
Vector4 | Vector4(from: Vector4)
Vector4 | Vector4(from: Vector4i)
Vector4 | Vector4(x: float, y: float, z: float, w: float)

## Methods

Vector4 | abs() const
Vector4 | ceil() const
Vector4 | clamp(min: Vector4, max: Vector4) const
Vector4 | clampf(min: float, max: float) const
Vector4 | cubic_interpolate(b: Vector4, pre_a: Vector4, post_b: Vector4, weight: float) const
Vector4 | cubic_interpolate_in_time(b: Vector4, pre_a: Vector4, post_b: Vector4, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const
Vector4 | direction_to(to: Vector4) const
float | distance_squared_to(to: Vector4) const
float | distance_to(to: Vector4) const
float | dot(with: Vector4) const
Vector4 | floor() const
Vector4 | inverse() const
bool | is_equal_approx(to: Vector4) const
bool | is_finite() const
bool | is_normalized() const
bool | is_zero_approx() const
float | length() const
float | length_squared() const
Vector4 | lerp(to: Vector4, weight: float) const
Vector4 | max(with: Vector4) const
int | max_axis_index() const
Vector4 | maxf(with: float) const
Vector4 | min(with: Vector4) const
int | min_axis_index() const
Vector4 | minf(with: float) const
Vector4 | normalized() const
Vector4 | posmod(mod: float) const
Vector4 | posmodv(modv: Vector4) const
Vector4 | round() const
Vector4 | sign() const
Vector4 | snapped(step: Vector4) const
Vector4 | snappedf(step: float) const

## Operators

bool | operator !=(right: Vector4)
Vector4 | operator *(right: Projection)
Vector4 | operator *(right: Vector4)
Vector4 | operator *(right: float)
Vector4 | operator *(right: int)
Vector4 | operator +(right: Vector4)
Vector4 | operator -(right: Vector4)
Vector4 | operator /(right: Vector4)
Vector4 | operator /(right: float)
Vector4 | operator /(right: int)
bool | operator <(right: Vector4)
bool | operator <=(right: Vector4)
bool | operator ==(right: Vector4)
bool | operator >(right: Vector4)
bool | operator >=(right: Vector4)
float | operator [](index: int)
Vector4 | operator unary+()
Vector4 | operator unary-()

---

## Enumerations

enum Axis
Axis AXIS_X = 0

Enumerated value for the X axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Y = 1

Enumerated value for the Y axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Z = 2

Enumerated value for the Z axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_W = 3

Enumerated value for the W axis. Returned by max_axis_index() and min_axis_index().

---

## Constants

ZERO = Vector4(0, 0, 0, 0) 

Zero vector, a vector with all components set to 0.

ONE = Vector4(1, 1, 1, 1) 

One vector, a vector with all components set to 1.

INF = Vector4(inf, inf, inf, inf) 

Infinity vector, a vector with all components set to @GDScript.INF.

---

## Property Descriptions

float w = 0.0 

The vector's W component. Also accessible by using the index position [3].

---

float x = 0.0 

The vector's X component. Also accessible by using the index position [0].

---

float y = 0.0 

The vector's Y component. Also accessible by using the index position [1].

---

float z = 0.0 

The vector's Z component. Also accessible by using the index position [2].

---

## Constructor Descriptions

Vector4 Vector4() 

Constructs a default-initialized Vector4 with all components set to 0.

---

Vector4 Vector4(from: Vector4)

Constructs a Vector4 as a copy of the given Vector4.

---

Vector4 Vector4(from: Vector4i)

Constructs a new Vector4 from the given Vector4i.

---

Vector4 Vector4(x: float, y: float, z: float, w: float)

Returns a Vector4 with the given components.

---

## Method Descriptions

Vector4 abs() const 

Returns a new vector with all components in absolute values (i.e. positive).

---

Vector4 ceil() const 

Returns a new vector with all components rounded up (towards positive infinity).

---

Vector4 clamp(min: Vector4, max: Vector4) const 

Returns a new vector with all components clamped between the components of min and max, by running @GlobalScope.clamp() on each component.

---

Vector4 clampf(min: float, max: float) const 

Returns a new vector with all components clamped between min and max, by running @GlobalScope.clamp() on each component.

---

Vector4 cubic_interpolate(b: Vector4, pre_a: Vector4, post_b: Vector4, weight: float) const 

Performs a cubic interpolation between this vector and b using pre_a and post_b as handles, and returns the result at position weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

---

Vector4 cubic_interpolate_in_time(b: Vector4, pre_a: Vector4, post_b: Vector4, weight: float, b_t: float, pre_a_t: float, post_b_t: float) const 

Performs a cubic interpolation between this vector and b using pre_a and post_b as handles, and returns the result at position weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

It can perform smoother interpolation than cubic_interpolate() by the time values.

---

Vector4 direction_to(to: Vector4) const 

Returns the normalized vector pointing from this vector to to. This is equivalent to using (b - a).normalized().

---

float distance_squared_to(to: Vector4) const 

Returns the squared Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

This method runs faster than distance_to(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

float distance_to(to: Vector4) const 

Returns the Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

---

float dot(with: Vector4) const 

Returns the dot product of this vector and with.

---

Vector4 floor() const 

Returns a new vector with all components rounded down (towards negative infinity).

---

Vector4 inverse() const 

Returns the inverse of the vector. This is the same as Vector4(1.0 / v.x, 1.0 / v.y, 1.0 / v.z, 1.0 / v.w).

---

bool is_equal_approx(to: Vector4) const 

Returns true if this vector and to are approximately equal, by running @GlobalScope.is_equal_approx() on each component.

---

bool is_finite() const 

Returns true if this vector is finite, by calling @GlobalScope.is_finite() on each component.

---

bool is_normalized() const 

Returns true if the vector is normalized, i.e. its length is approximately equal to 1.

---

bool is_zero_approx() const 

Returns true if this vector's values are approximately zero, by running @GlobalScope.is_zero_approx() on each component.

This method is faster than using is_equal_approx() with one value as a zero vector.

---

float length() const 

Returns the length (magnitude) of this vector.

---

float length_squared() const 

Returns the squared length (squared magnitude) of this vector.

This method runs faster than length(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

Vector4 lerp(to: Vector4, weight: float) const 

Returns the result of the linear interpolation between this vector and to by amount weight. weight is on the range of 0.0 to 1.0, representing the amount of interpolation.

---

Vector4 max(with: Vector4) const 

Returns the component-wise maximum of this and with, equivalent to Vector4(maxf(x, with.x), maxf(y, with.y), maxf(z, with.z), maxf(w, with.w)).

---

int max_axis_index() const 

Returns the axis of the vector's highest value. See AXIS_* constants. If all components are equal, this method returns AXIS_X.

---

Vector4 maxf(with: float) const 

Returns the component-wise maximum of this and with, equivalent to Vector4(maxf(x, with), maxf(y, with), maxf(z, with), maxf(w, with)).

---

Vector4 min(with: Vector4) const 

Returns the component-wise minimum of this and with, equivalent to Vector4(minf(x, with.x), minf(y, with.y), minf(z, with.z), minf(w, with.w)).

---

int min_axis_index() const 

Returns the axis of the vector's lowest value. See AXIS_* constants. If all components are equal, this method returns AXIS_W.

---

Vector4 minf(with: float) const 

Returns the component-wise minimum of this and with, equivalent to Vector4(minf(x, with), minf(y, with), minf(z, with), minf(w, with)).

---

Vector4 normalized() const 

Returns the result of scaling the vector to unit length. Equivalent to v / v.length(). Returns (0, 0, 0, 0) if v.length() == 0. See also is_normalized().

Note: This function may return incorrect values if the input vector length is near zero.

---

Vector4 posmod(mod: float) const 

Returns a vector composed of the @GlobalScope.fposmod() of this vector's components and mod.

---

Vector4 posmodv(modv: Vector4) const 

Returns a vector composed of the @GlobalScope.fposmod() of this vector's components and modv's components.

---

Vector4 round() const 

Returns a new vector with all components rounded to the nearest integer, with halfway cases rounded away from zero.

---

Vector4 sign() const 

Returns a new vector with each component set to 1.0 if it's positive, -1.0 if it's negative, and 0.0 if it's zero. The result is identical to calling @GlobalScope.sign() on each component.

---

Vector4 snapped(step: Vector4) const 

Returns a new vector with each component snapped to the nearest multiple of the corresponding component in step. This can also be used to round the components to an arbitrary number of decimals.

---

Vector4 snappedf(step: float) const 

Returns a new vector with each component snapped to the nearest multiple of step. This can also be used to round the components to an arbitrary number of decimals.

---

## Operator Descriptions

bool operator !=(right: Vector4) 

Returns true if the vectors are not equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

Vector4 operator *(right: Projection) 

Transforms (multiplies) the Vector4 by the transpose of the given Projection matrix.

For transforming by inverse of a projection projection.inverse() * vector can be used instead. See Projection.inverse().

---

Vector4 operator *(right: Vector4) 

Multiplies each component of the Vector4 by the components of the given Vector4.

```gdscript
print(Vector4(10, 20, 30, 40) * Vector4(3, 4, 5, 6)) # Prints (30.0, 80.0, 150.0, 240.0)
```

---

Vector4 operator *(right: float) 

Multiplies each component of the Vector4 by the given float.

```gdscript
print(Vector4(10, 20, 30, 40) * 2) # Prints (20.0, 40.0, 60.0, 80.0)
```

---

Vector4 operator *(right: int) 

Multiplies each component of the Vector4 by the given int.

---

Vector4 operator +(right: Vector4) 

Adds each component of the Vector4 by the components of the given Vector4.

```gdscript
print(Vector4(10, 20, 30, 40) + Vector4(3, 4, 5, 6)) # Prints (13.0, 24.0, 35.0, 46.0)
```

---

Vector4 operator -(right: Vector4) 

Subtracts each component of the Vector4 by the components of the given Vector4.

```gdscript
print(Vector4(10, 20, 30, 40) - Vector4(3, 4, 5, 6)) # Prints (7.0, 16.0, 25.0, 34.0)
```

---

Vector4 operator /(right: Vector4) 

Divides each component of the Vector4 by the components of the given Vector4.

```gdscript
print(Vector4(10, 20, 30, 40) / Vector4(2, 5, 3, 4)) # Prints (5.0, 4.0, 10.0, 10.0)
```

---

Vector4 operator /(right: float) 

Divides each component of the Vector4 by the given float.

```gdscript
print(Vector4(10, 20, 30, 40) / 2) # Prints (5.0, 10.0, 15.0, 20.0)
```

---

Vector4 operator /(right: int) 

Divides each component of the Vector4 by the given int.

---

bool operator <(right: Vector4) 

Compares two Vector4 vectors by first checking if the X value of the left vector is less than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator <=(right: Vector4) 

Compares two Vector4 vectors by first checking if the X value of the left vector is less than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator ==(right: Vector4) 

Returns true if the vectors are exactly equal.

Note: Due to floating-point precision errors, consider using is_equal_approx() instead, which is more reliable.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >(right: Vector4) 

Compares two Vector4 vectors by first checking if the X value of the left vector is greater than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

bool operator >=(right: Vector4) 

Compares two Vector4 vectors by first checking if the X value of the left vector is greater than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

Note: Vectors with @GDScript.NAN elements don't behave the same as other vectors. Therefore, the results from this operator may not be accurate if NaNs are included.

---

float operator [](index: int) 

Access vector components using their index. v[0] is equivalent to v.x, v[1] is equivalent to v.y, v[2] is equivalent to v.z, and v[3] is equivalent to v.w.

---

Vector4 operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Vector4 operator unary-() 

Returns the negative value of the Vector4. This is the same as writing Vector4(-v.x, -v.y, -v.z, -v.w). This operation flips the direction of the vector while keeping the same magnitude. With floats, the number zero can be either positive or negative.
# Vector4i

A 4D vector using integer coordinates.

## Description

A 4-element structure that can be used to represent 4D grid coordinates or any other quadruplet of integers.

It uses integer coordinates and is therefore preferable to Vector4 when exact precision is required. Note that the values are limited to 32 bits, and unlike Vector4 this cannot be configured with an engine build option. Use int or PackedInt64Array if 64-bit values are needed.

Note: In a boolean context, a Vector4i will evaluate to false if it's equal to Vector4i(0, 0, 0, 0). Otherwise, a Vector4i will always evaluate to true.

## Properties

int | w | 0
int | x | 0
int | y | 0
int | z | 0

## Constructors

Vector4i | Vector4i()
Vector4i | Vector4i(from: Vector4i)
Vector4i | Vector4i(from: Vector4)
Vector4i | Vector4i(x: int, y: int, z: int, w: int)

## Methods

Vector4i | abs() const
Vector4i | clamp(min: Vector4i, max: Vector4i) const
Vector4i | clampi(min: int, max: int) const
int | distance_squared_to(to: Vector4i) const
float | distance_to(to: Vector4i) const
float | length() const
int | length_squared() const
Vector4i | max(with: Vector4i) const
int | max_axis_index() const
Vector4i | maxi(with: int) const
Vector4i | min(with: Vector4i) const
int | min_axis_index() const
Vector4i | mini(with: int) const
Vector4i | sign() const
Vector4i | snapped(step: Vector4i) const
Vector4i | snappedi(step: int) const

## Operators

bool | operator !=(right: Vector4i)
Vector4i | operator %(right: Vector4i)
Vector4i | operator %(right: int)
Vector4i | operator *(right: Vector4i)
Vector4 | operator *(right: float)
Vector4i | operator *(right: int)
Vector4i | operator +(right: Vector4i)
Vector4i | operator -(right: Vector4i)
Vector4i | operator /(right: Vector4i)
Vector4 | operator /(right: float)
Vector4i | operator /(right: int)
bool | operator <(right: Vector4i)
bool | operator <=(right: Vector4i)
bool | operator ==(right: Vector4i)
bool | operator >(right: Vector4i)
bool | operator >=(right: Vector4i)
int | operator [](index: int)
Vector4i | operator unary+()
Vector4i | operator unary-()

---

## Enumerations

enum Axis
Axis AXIS_X = 0

Enumerated value for the X axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Y = 1

Enumerated value for the Y axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_Z = 2

Enumerated value for the Z axis. Returned by max_axis_index() and min_axis_index().

Axis AXIS_W = 3

Enumerated value for the W axis. Returned by max_axis_index() and min_axis_index().

---

## Constants

ZERO = Vector4i(0, 0, 0, 0) 

Zero vector, a vector with all components set to 0.

ONE = Vector4i(1, 1, 1, 1) 

One vector, a vector with all components set to 1.

MIN = Vector4i(-2147483648, -2147483648, -2147483648, -2147483648) 

Min vector, a vector with all components equal to INT32_MIN. Can be used as a negative integer equivalent of Vector4.INF.

MAX = Vector4i(2147483647, 2147483647, 2147483647, 2147483647) 

Max vector, a vector with all components equal to INT32_MAX. Can be used as an integer equivalent of Vector4.INF.

---

## Property Descriptions

int w = 0 

The vector's W component. Also accessible by using the index position [3].

---

int x = 0 

The vector's X component. Also accessible by using the index position [0].

---

int y = 0 

The vector's Y component. Also accessible by using the index position [1].

---

int z = 0 

The vector's Z component. Also accessible by using the index position [2].

---

## Constructor Descriptions

Vector4i Vector4i() 

Constructs a default-initialized Vector4i with all components set to 0.

---

Vector4i Vector4i(from: Vector4i)

Constructs a Vector4i as a copy of the given Vector4i.

---

Vector4i Vector4i(from: Vector4)

Constructs a new Vector4i from the given Vector4 by truncating components' fractional parts (rounding towards zero). For a different behavior consider passing the result of Vector4.ceil(), Vector4.floor() or Vector4.round() to this constructor instead.

---

Vector4i Vector4i(x: int, y: int, z: int, w: int)

Returns a Vector4i with the given components.

---

## Method Descriptions

Vector4i abs() const 

Returns a new vector with all components in absolute values (i.e. positive).

---

Vector4i clamp(min: Vector4i, max: Vector4i) const 

Returns a new vector with all components clamped between the components of min and max, by running @GlobalScope.clamp() on each component.

---

Vector4i clampi(min: int, max: int) const 

Returns a new vector with all components clamped between min and max, by running @GlobalScope.clamp() on each component.

---

int distance_squared_to(to: Vector4i) const 

Returns the squared Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

This method runs faster than distance_to(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

float distance_to(to: Vector4i) const 

Returns the Euclidean distance [https://en.wikipedia.org/wiki/Euclidean_distance] between this vector and to.

---

float length() const 

Returns the length (magnitude) of this vector.

---

int length_squared() const 

Returns the squared length (squared magnitude) of this vector.

This method runs faster than length(), so prefer it if you need to compare vectors or need the squared distance for some formula.

---

Vector4i max(with: Vector4i) const 

Returns the component-wise maximum of this and with, equivalent to Vector4i(maxi(x, with.x), maxi(y, with.y), maxi(z, with.z), maxi(w, with.w)).

---

int max_axis_index() const 

Returns the axis of the vector's highest value. See AXIS_* constants. If all components are equal, this method returns AXIS_X.

---

Vector4i maxi(with: int) const 

Returns the component-wise maximum of this and with, equivalent to Vector4i(maxi(x, with), maxi(y, with), maxi(z, with), maxi(w, with)).

---

Vector4i min(with: Vector4i) const 

Returns the component-wise minimum of this and with, equivalent to Vector4i(mini(x, with.x), mini(y, with.y), mini(z, with.z), mini(w, with.w)).

---

int min_axis_index() const 

Returns the axis of the vector's lowest value. See AXIS_* constants. If all components are equal, this method returns AXIS_W.

---

Vector4i mini(with: int) const 

Returns the component-wise minimum of this and with, equivalent to Vector4i(mini(x, with), mini(y, with), mini(z, with), mini(w, with)).

---

Vector4i sign() const 

Returns a new vector with each component set to 1 if it's positive, -1 if it's negative, and 0 if it's zero. The result is identical to calling @GlobalScope.sign() on each component.

---

Vector4i snapped(step: Vector4i) const 

Returns a new vector with each component snapped to the closest multiple of the corresponding component in step.

---

Vector4i snappedi(step: int) const 

Returns a new vector with each component snapped to the closest multiple of step.

---

## Operator Descriptions

bool operator !=(right: Vector4i) 

Returns true if the vectors are not equal.

---

Vector4i operator %(right: Vector4i) 

Gets the remainder of each component of the Vector4i with the components of the given Vector4i. This operation uses truncated division, which is often not desired as it does not work well with negative numbers. Consider using @GlobalScope.posmod() instead if you want to handle negative numbers.

```gdscript
print(Vector4i(10, -20, 30, -40) % Vector4i(7, 8, 9, 10)) # Prints (3, -4, 3, 0)
```

---

Vector4i operator %(right: int) 

Gets the remainder of each component of the Vector4i with the given int. This operation uses truncated division, which is often not desired as it does not work well with negative numbers. Consider using @GlobalScope.posmod() instead if you want to handle negative numbers.

```gdscript
print(Vector4i(10, -20, 30, -40) % 7) # Prints (3, -6, 2, -5)
```

---

Vector4i operator *(right: Vector4i) 

Multiplies each component of the Vector4i by the components of the given Vector4i.

```gdscript
print(Vector4i(10, 20, 30, 40) * Vector4i(3, 4, 5, 6)) # Prints (30, 80, 150, 240)
```

---

Vector4 operator *(right: float) 

Multiplies each component of the Vector4i by the given float.

Returns a Vector4 value due to floating-point operations.

```gdscript
print(Vector4i(10, 20, 30, 40) * 2) # Prints (20.0, 40.0, 60.0, 80.0)
```

---

Vector4i operator *(right: int) 

Multiplies each component of the Vector4i by the given int.

---

Vector4i operator +(right: Vector4i) 

Adds each component of the Vector4i by the components of the given Vector4i.

```gdscript
print(Vector4i(10, 20, 30, 40) + Vector4i(3, 4, 5, 6)) # Prints (13, 24, 35, 46)
```

---

Vector4i operator -(right: Vector4i) 

Subtracts each component of the Vector4i by the components of the given Vector4i.

```gdscript
print(Vector4i(10, 20, 30, 40) - Vector4i(3, 4, 5, 6)) # Prints (7, 16, 25, 34)
```

---

Vector4i operator /(right: Vector4i) 

Divides each component of the Vector4i by the components of the given Vector4i.

```gdscript
print(Vector4i(10, 20, 30, 40) / Vector4i(2, 5, 3, 4)) # Prints (5, 4, 10, 10)
```

---

Vector4 operator /(right: float) 

Divides each component of the Vector4i by the given float.

Returns a Vector4 value due to floating-point operations.

```gdscript
print(Vector4i(1, 2, 3, 4) / 2.5) # Prints (0.4, 0.8, 1.2, 1.6)
```

---

Vector4i operator /(right: int) 

Divides each component of the Vector4i by the given int.

---

bool operator <(right: Vector4i) 

Compares two Vector4i vectors by first checking if the X value of the left vector is less than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

---

bool operator <=(right: Vector4i) 

Compares two Vector4i vectors by first checking if the X value of the left vector is less than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

---

bool operator ==(right: Vector4i) 

Returns true if the vectors are exactly equal.

---

bool operator >(right: Vector4i) 

Compares two Vector4i vectors by first checking if the X value of the left vector is greater than the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

---

bool operator >=(right: Vector4i) 

Compares two Vector4i vectors by first checking if the X value of the left vector is greater than or equal to the X value of the right vector. If the X values are exactly equal, then it repeats this check with the Y values of the two vectors, Z values of the two vectors, and then with the W values. This operator is useful for sorting vectors.

---

int operator [](index: int) 

Access vector components using their index. v[0] is equivalent to v.x, v[1] is equivalent to v.y, v[2] is equivalent to v.z, and v[3] is equivalent to v.w.

---

Vector4i operator unary+() 

Returns the same value as if the + was not there. Unary + does nothing, but sometimes it can make your code more readable.

---

Vector4i operator unary-() 

Returns the negative value of the Vector4i. This is the same as writing Vector4i(-v.x, -v.y, -v.z, -v.w). This operation flips the direction of the vector while keeping the same magnitude.
# Index

[A]()
 | [C]()
 | [E]()
 | [L]()
 | [M]()
 | [O]()
 | [U]()

## A

args (None attribute)

## C

canvas (None attribute) | canvasResizePolicy (None attribute)

## E

Engine() (class)

      Engine.isWebGLAvailable() (Engine method)

      Engine.load() (Engine method)

      Engine.prototype.copyToFS() (Engine.prototype method)

      Engine.prototype.init() (Engine.prototype method)

      Engine.prototype.preloadFile() (Engine.prototype method) | Engine.prototype.requestQuit() (Engine.prototype method)

      Engine.prototype.start() (Engine.prototype method)

      Engine.prototype.startGame() (Engine.prototype method)

      Engine.unload() (Engine method)

      EngineConfig (None attribute)

      executable (None attribute)

## L

locale (None attribute)

## M

mainPack (None attribute)

## O

onExecute() (built-in function)

      onExit() (built-in function) | onPrint() (built-in function)

      onPrintError() (built-in function)

      onProgress() (built-in function)

## U

unloadAfterInit (None attribute)
# Page not found

Sorry, we couldn't find that page. It may have been renamed or removed
    in the version of the documentation you're currently browsing.

If you're currently browsing the
    latest version of the documentation, try browsing the
    stable version of the documentation.

Alternatively, use the
    Search docs
    box on the left or go to the homepage.
