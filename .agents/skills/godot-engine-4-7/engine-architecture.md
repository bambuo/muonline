# Godot's architecture overview

The following diagram describes the most important aspects of Godot's architecture.
It's not designed to be exhaustive, with the purpose of just giving a high-level overview of
the main components and their relationships to each other.

![Diagram of Godot's Architecture; divided into three layers (from top to bottom: Scene layer, Server layer, and Drivers & Platform interface layer), with Core and Main separated on the right side since they interact with all layers.](../../_images/godot-architecture-diagram.png)

Credit: Hendrik Brucker [https://github.com/Geometror/godot-architecture-diagram]

## Scene Layer

The Scene layer is the highest level of Godot's architecture, providing the scene system, which is the main way to build and structure your applications or games.
See SceneTree / Using SceneTree and Node for more information.

Corresponding source code: /scene/* [https://github.com/godotengine/godot/tree/master/scene]

## Server Layer

Server components implement most of Godot's subsystems (rendering, audio, physics, etc.). They are singleton objects initialized at engine startup.

Why does Godot use servers and RIDs? [https://godotengine.org/article/why-does-godot-use-servers-and-rids]

Corresponding source code: /servers/* [https://github.com/godotengine/godot/tree/master/servers]

## Drivers / Platform Interface

This layer abstracts low-level platform-specific details, containing drivers for graphics APIs, audio backends and operating system interfaces
(all platform-specific OS and DisplayServer implementations).

Corresponding source code: /drivers/* [https://github.com/godotengine/godot/tree/master/drivers] and /platform/* [https://github.com/godotengine/godot/tree/master/platform]

## Core

The Engine's core contains essential functionality and data structures used throughout the engine,
like Object and ClassDB, memory management, containers, file I/O, Variant, and other utilities.

Corresponding source code: /core/* [https://github.com/godotengine/godot/tree/master/core]

## Main

The Main component is responsible for initializing and managing the engine lifecycle, including startup, shutdown, and the main loop. See MainLoop for more details.

Corresponding source code: /main/* [https://github.com/godotengine/godot/tree/master/main]
# Common engine methods and macros

Godot's C++ codebase makes use of dozens of custom methods and macros which are
used in almost every file. This page is geared towards beginner contributors,
but it can also be useful for those writing custom C++ modules.

## Print text

```cpp
// Prints a message to standard output.
print_line("Message");
// Non-String arguments are automatically converted to String for printing.
// If passing several arguments, they will be concatenated together with a
// space between each argument.
print_line("There are", 123, "nodes");
// Prints a message to standard output, but only when the engine
// is started with the `--verbose` command line argument.
print_verbose("Message");
// Prints a rich-formatted message using BBCode to standard output.
// This supports a subset of BBCode tags supported by RichTextLabel
// and will also appear formatted in the editor Output panel.
// On Windows, this requires Windows 10 or later to work in the terminal.
print_line_rich("[b]Bold[/b], [color=red]Red text[/color]")
// Prints a formatted error or warning message with a trace.
ERR_PRINT("Message");
WARN_PRINT("Message");
// Prints an error or warning message only once per session.
// This can be used to avoid spamming the console output.
ERR_PRINT_ONCE("Message");
WARN_PRINT_ONCE("Message");
```

If you need to add placeholders in your messages, use format strings as
described below.

## Format a string

The vformat() function returns a formatted String. It behaves
in a way similar to C's sprintf():

```cpp
vformat("My name is %s.", "Godette");
vformat("%d bugs on the wall!", 1234);
vformat("Pi is approximately %f.", 3.1416);
// Converts the resulting String into a `const char *`.
// You may need to do this if passing the result as an argument
// to a method that expects a `const char *` instead of a String.
vformat("My name is %s.", "Godette").utf8().get_data();
```

In most cases, try to use vformat() instead of string concatenation as it
makes for more readable code.

## Convert an integer or float to a string

This is not needed when printing numbers using print_line(), but you may
still need to perform manual conversion for some other use cases.

```cpp
// Stores the string "42" using integer-to-string conversion.
String int_to_string = itos(42);
// Stores the string "123.45" using real-to-string conversion.
String real_to_string = rtos(123.45);
```

## Internationalize a string

There are two types of internationalization in Godot's codebase:

- TTR(): Editor ("tools") translations will only be processed in the
editor. If a user uses the same text in one of their projects, it won't be
translated if they provide a translation for it. When contributing to the
engine, this is generally the macro you should use for localizable strings.
- RTR(): Runtime translations will be automatically localized in
projects if they provide a translation for the given string. This kind of
translation shouldn't be used in editor-only code.

```cpp
// Returns the translated string that matches the user's locale settings.
// Translations are located in `editor/translations`.
// The localization template is generated automatically; don't modify it.
TTR("Exit the editor?");
```

To insert placeholders in localizable strings, wrap the localization macro in a
vformat() call as follows:

```cpp
String file_path = "example.txt";
vformat(TTR("Couldn't open \"%s\" for reading."), file_path);
```

Note

When using vformat() and a translation macro together, always wrap the
translation macro in vformat(), not the other way around. Otherwise, the
string will never match the translation as it will have the placeholder
already replaced when it's passed to TranslationServer.

## Clamp a value

Godot provides macros for clamping a value with a lower bound (MAX), an
upper bound (MIN) or both (CLAMP):

```cpp
int a = 3;
int b = 5;
MAX(b, 6); // 6
MIN(2, a); // 2
CLAMP(a, 10, 30); // 10
```

This works with any type that can be compared to other values (like int and
float).

## Microbenchmarking

If you want to benchmark a piece of code but don't know how to use a profiler,
use this snippet:

```cpp
uint64_t begin = Time::get_singleton()->get_ticks_usec();
// Your code here...
uint64_t end = Time::get_singleton()->get_ticks_usec();
print_line(vformat("Snippet took %d microseconds", end - begin));
```

This will print the time spent between the begin declaration and the end
declaration.

Note

You may have to #include "core/os/time.h" if it's not present already.

When opening a pull request, make sure to remove this snippet as well as the
include if it wasn't there previously.

## Get project/editor settings

There are four macros available for this:

```cpp
// Returns the specified project setting's value,
// defaulting to `false` if it doesn't exist.
GLOBAL_DEF("section/subsection/value", false);
// Returns the specified editor setting's value,
// defaulting to "Untitled" if it doesn't exist.
EDITOR_DEF("section/subsection/value", "Untitled");
```

If a default value has been specified elsewhere, don't specify it again to avoid
repetition:

```cpp
// Returns the value of the project setting.
GLOBAL_GET("section/subsection/value");
// Returns the value of the editor setting.
EDITOR_GET("section/subsection/value");
```

It's recommended to use GLOBAL_DEF/EDITOR_DEF only once per setting and
use GLOBAL_GET/EDITOR_GET in all other places where it's referenced.

## Error macros

Godot features many error macros to make error reporting more convenient.

Warning

Conditions in error macros work in the opposite way of GDScript's
built-in assert() function. An error is reached if the condition inside
evaluates to true, not false.

Note

Only variants with custom messages are documented here, as these should
always be used in new contributions. Make sure the custom message provided
includes enough information for people to diagnose the issue, even if they
don't know C++. In case a method was passed invalid arguments, you can print
the invalid value in question to ease debugging.

For internal error checking where displaying a human-readable message isn't
necessary, remove _MSG at the end of the macro name and don't supply a
message argument.

Also, always try to return processable data so the engine can keep running
well.

```cpp
// Conditionally prints an error message and returns from the function.
// Use this in methods which don't return a value.
ERR_FAIL_COND_MSG(!mesh.is_valid(), vformat("Couldn't load mesh at: %s", path));
// Conditionally prints an error message and returns `0` from the function.
// Use this in methods which must return a value.
ERR_FAIL_COND_V_MSG(rect.x < 0 || rect.y < 0, 0,
        "Couldn't calculate the rectangle's area.");
// Prints an error message if `index` is < 0 or >= `SomeEnum::QUALITY_MAX`,
// then returns from the function.
ERR_FAIL_INDEX_MSG(index, SomeEnum::QUALITY_MAX,
        vformat("Invalid quality: %d. See SomeEnum for allowed values.", index));
// Prints an error message if `index` is < 0 >= `some_array.size()`,
// then returns `-1` from the function.
ERR_FAIL_INDEX_V_MSG(index, some_array.size(), -1,
        vformat("Item %d is out of bounds.", index));
// Unconditionally prints an error message and returns from the function.
// Only use this if you need to perform complex error checking.
if (!complex_error_checking_routine()) {
    ERR_FAIL_MSG("Couldn't reload the filesystem cache.");
}
// Unconditionally prints an error message and returns `false` from the function.
// Only use this if you need to perform complex error checking.
if (!complex_error_checking_routine()) {
    ERR_FAIL_V_MSG(false, "Couldn't parse the input arguments.");
}
// Crashes the engine. This should generally never be used
// except for testing crash handling code. Godot's philosophy
// is to never crash, both in the editor and in exported projects.
CRASH_NOW_MSG("Can't predict the future! Aborting.");
```

See also

See core/error/error_macros.h [https://github.com/godotengine/godot/blob/master/core/error/error_macros.h]
in Godot's codebase for more information about each error macro.

Some functions return an error code (materialized by a return type of
Error). This value can be returned directly from an error macro.
See the list of available error codes in
core/error/error_list.h [https://github.com/godotengine/godot/blob/master/core/error/error_list.h].
# Core types

Godot has a rich set of classes and templates that compose its core,
and everything is built upon them.

This reference will try to list them in order for their better
understanding.

## Allocating memory

Godot has many tricks for ensuring memory safety and tracking memory
usage. Because of this, the regular C and C++ library calls
should not be used. Instead, a few replacements are provided.

For C-style allocation, Godot provides a few macros:

```cpp
memalloc(size)
memrealloc(pointer)
memfree(pointer)
```

These are equivalent to the usual malloc(), realloc(), and free()
of the C standard library.

For C++-style allocation, special macros are provided:

```cpp
memnew(Class)
memnew(Class(args))
memdelete(instance)
memnew_arr(Class, amount)
memdelete_arr(pointer_to_array)
```

These are equivalent to new, delete, new[], and delete[]
respectively.

memnew/memdelete also use a little C++ magic to automatically call post-init
and pre-release functions. For example, this is used to notify Objects right after
they are created, and right before they are deleted.

- core/os/memory.h [https://github.com/godotengine/godot/blob/master/core/os/memory.h]

## Containers

Godot provides its own set of containers, which means STL containers like std::string
and std::vector are generally not used in the codebase. See Why does Godot not use STL (Standard Template Library)? for more information.

A 📜 icon denotes the type is part of Variant. This
means it can be used as a parameter or return value of a method exposed to the
scripting API.

Godot datatype | Closest C++ STL datatype | Comment
String [https://github.com/godotengine/godot/blob/master/core/string/ustring.h] 📜 | std::string | Use this as the "default" string type. String uses UTF-32 encoding
to simplify processing thanks to its fixed character size.
Vector [https://github.com/godotengine/godot/blob/master/core/templates/vector.h] | std::vector | Use this as the "default" vector type. Uses copy-on-write (COW) semantics.
This means it's generally slower but can be copied around almost for free.
Use LocalVector instead where COW isn't needed and performance matters.
HashSet [https://github.com/godotengine/godot/blob/master/core/templates/hash_set.h] | std::unordered_set | Use this as the "default" set type.
AHashMap [https://github.com/godotengine/godot/blob/master/core/templates/a_hash_map.h] | std::unordered_map | Use this as the "default" map type. Does not preserve insertion order.
Note that pointers into the map, as well as iterators, are not stable under mutations.
If either of these affordances are needed, use HashMap instead.
StringName [https://github.com/godotengine/godot/blob/master/core/string/string_name.h] 📜 | std::string | Uses string interning for fast comparisons. Use this for static strings that are
referenced frequently and used in multiple locations in the engine.
LocalVector [https://github.com/godotengine/godot/blob/master/core/templates/local_vector.h] | std::vector | Closer to std::vector in semantics, doesn't use copy-on-write (COW) thus it's
faster than Vector. Prefer it over Vector when copying it cheaply
is not needed.
Array [https://github.com/godotengine/godot/blob/master/core/variant/array.h] 📜 | std::vector | Values can be of any Variant type. No static typing is imposed.
Uses shared reference counting, similar to std::shared_ptr.
Uses Vector internally.
TypedArray [https://github.com/godotengine/godot/blob/master/core/variant/typed_array.h] 📜 | std::vector | Subclass of Array but with static typing for its elements.
Not to be confused with Packed*Array, which is internally a Vector.
Packed*Array [https://github.com/godotengine/godot/blob/master/core/variant/variant.h] 📜 | std::vector | Alias of Vector, e.g. PackedColorArray = Vector.
Only a limited list of packed array types are available
(use TypedArray otherwise).
List [https://github.com/godotengine/godot/blob/master/core/templates/list.h] | std::list | Linked list type. Generally slower than other array/vector types. Prefer using
other types in new code, unless using List avoids the need for type conversions.
FixedVector [https://github.com/godotengine/godot/blob/master/core/templates/fixed_vector.h] | std::array | Vector with a fixed capacity (more similar to boost::container::static_vector).
This container type is more efficient than other vector-like types because it makes
no heap allocations.
Span [https://github.com/godotengine/godot/blob/master/core/templates/span.h] | std::span | Represents read-only access to a contiguous array without needing to copy any data.
Note that Span is designed to be a high performance API: It does not perform
parameter correctness checks in the same way you might be used to with other Godot
containers. Use with care.
Span can be constructed from most array-like containers (e.g. vector.span()).
RBSet [https://github.com/godotengine/godot/blob/master/core/templates/rb_set.h] | std::set | Uses a red-black tree [https://en.wikipedia.org/wiki/Red-black_tree]
for faster access.
VSet [https://github.com/godotengine/godot/blob/master/core/templates/vset.h] | std::flat_set | Uses copy-on-write (COW) semantics.
This means it's generally slower but can be copied around almost for free.
The performance benefits of VSet aren't established, so prefer using other types.
HashMap [https://github.com/godotengine/godot/blob/master/core/templates/hash_map.h] | std::unordered_map | Defensive (robust but slow) map type. Preserves insertion order.
Pointers to keys and values, as well as iterators, are stable under mutation.
Use this map type when either of these affordances are needed. Use AHashMap
otherwise.
RBMap [https://github.com/godotengine/godot/blob/master/core/templates/rb_map.h] | std::map | Map type that uses a
red-black tree [https://en.wikipedia.org/wiki/Red-black_tree] to find keys.
The performance benefits of RBMap aren't established, so prefer using other types.
Dictionary [https://github.com/godotengine/godot/blob/master/core/variant/dictionary.h] 📜 | std::unordered_map | Keys and values can be of any Variant type. No static typing is imposed.
Uses shared reference counting, similar to std::shared_ptr.
Preserves insertion order. Uses HashMap internally.
TypedDictionary [https://github.com/godotengine/godot/blob/master/core/variant/typed_dictionary.h] 📜 | std::unordered_map | Subclass of Dictionary but with static typing for its keys and values.
Pair [https://github.com/godotengine/godot/blob/master/core/templates/pair.h] | std::pair | Stores a single pair. See also KeyValue in the same file, which uses read-only
keys.

### Relocation safety

Godot's containers assume their elements are trivially relocatable [https://open-std.org/JTC1/SC22/WG21/docs/papers/2020/p1144r5.html].

This means that, if you store data types in it that have pointers to themselves, or are otherwise
not trivially relocatable [https://open-std.org/JTC1/SC22/WG21/docs/papers/2020/p1144r5.html#non-trivial-samples],
Godot might crash. Note that storing pointers to objects that are not trivially relocatable, such as some Object
subclasses, is unproblematic and supported.

The reason to assume trivial relocatability is that it allows us to make use of important optimization techniques, such
as relocation by memcpy or realloc.

GH-100509 [https://github.com/godotengine/godot/issues/100509] tracks this decision.

## Multithreading / Concurrency

See also

You can find more information on multithreading strategies at Using multiple threads.

None of Godot's containers are thread-safe. When you expect multiple threads to access them, you must use multithread
protections.

Note that some of the types listed here are also available through the bindings, but the binding types are wrapped with
RefCounted (found in the CoreBind:: namespace). Prefer the primitives listed here when possible, for
efficiency reasons.

Godot datatype | Closest C++ STL datatype | Comment
Mutex [https://github.com/godotengine/godot/blob/master/core/os/mutex.h] | std::recursive_mutex | Recursive mutex type. Use MutexLock lock(mutex) to lock it.
BinaryMutex [https://github.com/godotengine/godot/blob/master/core/os/mutex.h] | std::mutex | Non-recursive mutex type. Use MutexLock lock(mutex) to lock it.
RWLock [https://github.com/godotengine/godot/blob/master/core/os/rw_lock.h] | std::shared_mutex | Read-write aware mutex type. Use RWLockRead lock(mutex) or
RWLockWrite lock(mutex) to lock it.
SafeBinaryMutex [https://github.com/godotengine/godot/blob/master/core/os/safe_binary_mutex.h] | std::mutex | Recursive mutex type that can be used with ConditionVariable.
Use MutexLock lock(mutex) to lock it.
ConditionVariable [https://github.com/godotengine/godot/blob/master/core/os/condition_variable.h] | std::condition_variable | Condition variable type, used with SafeBinaryMutex.
Semaphore [https://github.com/godotengine/godot/blob/master/core/os/semaphore.h] | std::counting_semaphore | Counting semaphore type.
SafeNumeric [https://github.com/godotengine/godot/blob/master/core/templates/safe_refcount.h] | std::atomic | Templated atomic type, designed for numbers.
SafeFlag [https://github.com/godotengine/godot/blob/master/core/templates/safe_refcount.h] | std::atomic_bool | Bool atomic type.
SafeRefCount [https://github.com/godotengine/godot/blob/master/core/templates/safe_refcount.h] | std::atomic | Atomic type designed for reference counting. Will refuse to increment the
reference count if it is 0.

## Math types

There are several linear math types available in the core/math
directory:

- core/math [https://github.com/godotengine/godot/tree/master/core/math]

## NodePath

This is a special datatype used for storing paths in a scene tree and
referencing them in an optimized manner:

- core/string/node_path.h [https://github.com/godotengine/godot/blob/master/core/string/node_path.h]

## RID

RIDs are Resource IDs. Servers use these to reference data stored in
them. RIDs are opaque, meaning that the data they reference can't be
accessed directly. RIDs are unique, even for different types of
referenced data:

- core/templates/rid.h [https://github.com/godotengine/godot/blob/master/core/templates/rid.h]
# Variant class

## About

Variant is the most important datatype in Godot. A Variant takes up only 24
bytes on 64-bit platforms (20 bytes on 32-bit platforms) and can store almost
any engine datatype inside of it. Variants are rarely used to hold information
for long periods of time, instead they are used mainly for communication,
editing, serialization and generally moving data around.

A Variant can:

- Store almost any datatype.
- Perform operations between many variants (GDScript uses Variant as
its atomic/native datatype).
- Be hashed, so it can be compared quickly to other variants.
- Be used to convert safely between datatypes.
- Be used to abstract calling methods and their arguments (Godot
exports all its functions through variants).
- Be used to defer calls or move data between threads.
- Be serialized as binary and stored to disk, or transferred via
network.
- Be serialized to text and use it for printing values and editable
settings.
- Work as an exported property, so the editor can edit it universally.
- Be used for dictionaries, arrays, parsers, etc.

Basically, thanks to the Variant class, writing Godot itself was a much,
much easier task, as it allows for highly dynamic constructs not common
of C++ with little effort. Become a friend of Variant today.

Note

All types within Variant except Nil and Object cannot be null and
must always store a valid value. These types within Variant are therefore
called non-nullable types.

One of the Variant types is Nil which can only store the value null.
Therefore, it is possible for a Variant to contain the value null, even
though all Variant types excluding Nil and Object are non-nullable.

### References

- core/variant/variant.h [https://github.com/godotengine/godot/blob/master/core/variant/variant.h]

## List of variant types

These types are available in Variant:

Type | Notes
Nil (can only store null) | Nullable type
bool |
int |
float |
String |
Vector2 |
Vector2i |
Rect2 | 2D counterpart of AABB
Rect2i |
Vector3 |
Vector3i |
Transform2D |
Vector4 |
Vector4i |
Plane |
Quaternion |
AABB | 3D counterpart of Rect2
Basis |
Transform3D |
Projection |
Color |
StringName |
NodePath |
RID |
Object | Nullable type
Callable |
Signal |
Dictionary |
Array |
PackedByteArray |
PackedInt32Array |
PackedInt64Array |
PackedFloat32Array |
PackedFloat64Array |
PackedStringArray |
PackedVector2Array |
PackedVector3Array |
PackedColorArray |
PackedVector4Array |

## Containers: Array and Dictionary

Both Array and Dictionary are implemented using
variants. A Dictionary can match any datatype used as key to any other datatype.
An Array just holds an array of Variants. Of course, a Variant can also hold a
Dictionary or an Array inside, making it even more flexible.

Modifications to a container will modify all references to
it. A Mutex should be created to lock it if
multi-threaded access is desired.

### References

- core/variant/dictionary.h [https://github.com/godotengine/godot/blob/master/core/variant/dictionary.h]
- core/variant/array.h [https://github.com/godotengine/godot/blob/master/core/variant/array.h]
# Object class

See also

This page describes the C++ implementation of objects in Godot.
Looking for the Object class reference? Have a look here.

## General definition

Object is the base class for almost everything. Most classes in Godot
inherit directly or indirectly from it. Declaring them is a matter of using a single
macro like this:

```cpp
class CustomObject : public Object {
    GDCLASS(CustomObject, Object); // This is required to inherit from Object.
};
```

Objects come with a lot of built-in functionality, like reflection and editable properties:

```cpp
CustomObject *obj = memnew(CustomObject);
print_line("Object class: ", obj->get_class()); // print object class
OtherClass *obj2 = Object::cast_to(obj); // Converting between classes, similar to dynamic_cast
```

### References:

- core/object/object.h [https://github.com/godotengine/godot/blob/master/core/object/object.h]

## Registering Object classes

Most Object subclasses are registered by calling GDREGISTER_CLASS.

```cpp
GDREGISTER_CLASS(MyCustomClass)
```

This will register it as a named, public class in the ClassDB, which will allow the class to be instantiated by
scripts, code, or by deserialization. Note that classes registered as GDREGISTER_CLASS should expect to be
instantiated or freed automatically, for example by the editor or the documentation system.

Besides GDREGISTER_CLASS, there are a few other modes of privateness:

```cpp
// Registers the class publicly, but prevents automatic instantiation through ClassDB.
GDREGISTER_VIRTUAL_CLASS(MyCustomClass);
// Registers the class publicly, but prevents all instantiation through ClassDB.
GDREGISTER_ABSTRACT_CLASS(MyCustomClass);
// Registers the class in ClassDB, but marks it as private,
// such that it is not visible to scripts or extensions.
// This is the same as not registering the class explicitly at all
// - in this case, the class is registered as internal automatically
// when it is first constructed.
GDREGISTER_INTERNAL_CLASS(MyCustomClass);
// Registers the class such that it is only available at runtime (but not in the editor).
GDREGISTER_RUNTIME_CLASS(MyCustomClass);
```

It is also possible to use GDSOFTCLASS(MyCustomClass, SuperClass) instead of GDCLASS(MyCustomClass, SuperClass).
Classes defined this way are not registered in the ClassDB at all. This is sometimes used for platform-specific
subclasses.

### Registering bindings

Object-derived classes can override the static function
static void _bind_methods(). When the class is registered, this
static function is called to register all the object methods,
properties, constants, etc. It's only called once.

Inside _bind_methods, there are a couple of things that can be done.
Registering functions is one:

```cpp
ClassDB::bind_method(D_METHOD("methodname", "arg1name", "arg2name", "arg3name"), &MyCustomType::method);
```

Default values for arguments can be passed as parameters at the end:

```cpp
ClassDB::bind_method(D_METHOD("methodname", "arg1name", "arg2name", "arg3name"), &MyCustomType::method, DEFVAL(-1), DEFVAL(-2)); // Default values for arg2name (-1) and arg3name (-2).
```

Default values must be provided in the same order as they are declared,
skipping required arguments and then providing default values for the optional ones.
This matches the syntax for declaring methods in C++.

D_METHOD is a macro that converts "methodname" to a StringName for more
efficiency. Argument names are used for introspection, but when
compiling on release, the macro ignores them, so the strings are unused
and optimized away.

Check _bind_methods of Control or Object for more examples.

If just adding modules and functionality that is not expected to be
documented as thoroughly, the D_METHOD() macro can safely be ignored and a
string passing the name can be passed for brevity.

#### References:

- core/object/class_db.h [https://github.com/godotengine/godot/blob/master/core/object/class_db.h]

### Constants

Classes often have enums such as:

```cpp
enum SomeMode {
   MODE_FIRST,
   MODE_SECOND
};
```

For these to work when binding to methods, the enum must be declared
convertible to int. A macro is provided to help with this:

```cpp
VARIANT_ENUM_CAST(MyClass::SomeMode); // now functions that take SomeMode can be bound.
```

The constants can also be bound inside _bind_methods, by using:

```cpp
BIND_CONSTANT(MODE_FIRST);
BIND_CONSTANT(MODE_SECOND);
```

### Properties (set/get)

Objects export properties, properties are useful for the following:

- Serializing and deserializing the object.
- Creating a list of editable values for the Object derived class.

Properties are usually defined by the PropertyInfo() class and
constructed as:

```cpp
PropertyInfo(type, name, hint, hint_string, usage_flags)
```

For example:

```cpp
PropertyInfo(Variant::INT, "amount", PROPERTY_HINT_RANGE, "0,49,1", PROPERTY_USAGE_EDITOR)
```

This is an integer property named "amount". The hint is a range, and the range
goes from 0 to 49 in steps of 1 (integers). It is only usable for the editor
(editing the value visually) but won't be serialized.

Another example:

```cpp
PropertyInfo(Variant::STRING, "modes", PROPERTY_HINT_ENUM, "Enabled,Disabled,Turbo")
```

This is a string property, can take any string but the editor will only
allow the defined hint ones. Since no usage flags were specified, the
default ones are PROPERTY_USAGE_STORAGE and PROPERTY_USAGE_EDITOR.

There are plenty of hints and usage flags available in object.h, give them a
check.

Properties can also work like C# properties and be accessed from script
using indexing, but this usage is generally discouraged, as using
functions is preferred for legibility. Many properties are also bound
with categories, such as "animation/frame" which also make indexing
impossible unless using operator [].

From _bind_methods(), properties can be created and bound as long as
set/get functions exist. Example:

```cpp
ADD_PROPERTY(PropertyInfo(Variant::INT, "amount"), "set_amount", "get_amount")
```

This creates the property using the setter and the getter.

### Binding properties using _set/_get/_get_property_list

An additional method of creating properties exists when more flexibility
is desired (i.e. adding or removing properties on context).

The following functions can be overridden in an Object derived class,
they are NOT virtual, DO NOT make them virtual, they are called for
every override and the previous ones are not invalidated (multilevel
call).

```cpp
protected:
     void _get_property_list(List *r_props) const;      // return list of properties
     bool _get(const StringName &p_property, Variant &r_value) const; // return true if property was found
     bool _set(const StringName &p_property, const Variant &p_value); // return true if property was found
```

This is also a little less efficient since p_property must be
compared against the desired names in serial order.

### Signals

Objects can have a set of signals defined (similar to Delegates in other
languages). This example shows how to connect to them:

```cpp
// This is the function signature:
//
// Error connect(const StringName &p_signal, const Callable &p_callable, uint32_t p_flags = 0)
//
// For example:
obj->connect("signal_name_here", callable_mp(this, &MyCustomType::method), CONNECT_DEFERRED);
```

callable_mp is a macro to create a custom callable function pointer to member functions.
For the values of p_flags, see ConnectFlags.

Adding signals to a class is done in _bind_methods, using the
ADD_SIGNAL macro, for example:

```cpp
ADD_SIGNAL(MethodInfo("been_killed"))
```

## Object ownership and casting

Objects are allocated on the heap. There are two different ownership models:

- Objects derived from RefCounted are reference counted.
- All other objects are manually memory managed.

The ownership models are fundamentally different. Refer to the section for each respectively to learn how to
create, store, and free the object.

When you do not know whether an object passed to you (via Object *) is RefCounted, and you need to store it,
you should store its ObjectID rather than a pointer (as explained below, in the manual memory management section).

When an object is passed to you via Variant, especially when using deferred callbacks, it is
possible that the contained Object * was already freed by the time your function runs.
Instead of converting directly to Object *, you should use get_validated_object:

```cpp
void do_something(Variant p_variant) {
    Object *object = p_variant.get_validated_object();
    ERR_FAIL_NULL(object);
}
```

### Manual memory management

Manually memory managed objects are created using memnew and freed using memdelete:

```cpp
Node *node = memnew(Node);
// ...
memdelete(node);
node = nullptr;
```

When you are not the sole owner of an object, storing a pointer to it is dangerous: The object may at any point be
freed through other references to it, causing your pointer to become a dangling pointer, which will eventually result in
a crash.

When storing objects you are not the only owner of, you should store its ObjectID rather than a pointer:

```cpp
Node *node = memnew(Node);
ObjectID node_id = node.get_instance_id();
// ...
Object *maybe_node = ObjectDB::get_instance(node_id);
ERR_FAIL_NULL(maybe_node); // The node may have been freed between calls.
```

### RefCounted memory management

RefCounted subclasses are memory managed with
reference counting semantics [https://en.wikipedia.org/wiki/Reference_counting].

They are constructed using memnew, and should be stored in Ref instances. When the last Ref instance is
dropped, the object automatically self-destructs.

```cpp
class MyRefCounted: public RefCounted {
    GDCLASS(MyReference, RefCounted);
};
Ref my_ref = memnew(MyRefCounted);
// ...
// Ref holds shared ownership over the object, so the object
// will not be freed. As long as you have a valid, non-null
// Ref, it can be safely assumed the object is still valid.
my_ref->get_class_name();
```

You should never call memdelete for RefCounted subclasses, because there may be other owners of it.

You should also never store RefCounted subclasses using raw pointers, for example
RefCounted *object = memnew(RefCounted). This is unsafe because other owners may destruct the object, leaving you
with a dangling pointer, which will eventually result in a crash.

#### References:

- core/object/ref_counted.h [https://github.com/godotengine/godot/blob/master/core/object/ref_counted.h]

### Dynamic casting

Godot provides dynamic casting between Object-derived classes, for example:

```cpp
void some_func(Object *p_object) {
     Button *button = Object::cast_to(p_object);
}
```

If the cast fails, nullptr is returned. This works the same as dynamic_cast, but does not use
C++ RTTI [https://en.wikipedia.org/wiki/Run-time_type_information].

## Notifications

All objects in Godot have a _notification
method that allows them to respond to engine-level callbacks that may relate to it.
More information can be found on the Godot notifications page.

## Resources

Resource inherits from RefCounted, so all resources
are reference counted. Resources can optionally contain a path, which
reference a file on disk. This can be set with resource.set_path(path),
though this is normally done by the resource loader. No two different
resources can have the same path; attempting to do so will result in an error.

Resources without a path are fine too.

### References:

- core/io/resource.h [https://github.com/godotengine/godot/blob/master/core/io/resource.h]

### Resource loading

Resources can be loaded with the ResourceLoader API, like this:

```cpp
Ref res = ResourceLoader::load("res://someresource.res")
```

If a reference to that resource has been loaded previously and is in
memory, the ResourceLoader will return that reference. This means that
there can be only one resource loaded from a file referenced on disk at
the same time.

#### References:

- core/io/resource_loader.h [https://github.com/godotengine/godot/blob/master/core/io/resource_loader.h]

### Resource saving

Saving a resource can be done with the resource saver API:

```cpp
ResourceSaver::save("res://someresource.res", instance)
```

The instance will be saved, and sub resources that have a path to a file will
be saved as a reference to that resource. Sub resources without a path will
be bundled with the saved resource and assigned sub-IDs, like
res://someresource.res::1. This also helps to cache them when loaded.

#### References:

- core/io/resource_saver.h [https://github.com/godotengine/godot/blob/master/core/io/resource_saver.h]
# Inheritance class tree

## Object

![../../_images/Object.png](../../_images/Object.png)

## Reference

![../../_images/RefCounted.png](../../_images/RefCounted.png)

## Control

![../../_images/Control.png](../../_images/Control.png)

## Node2D

![../../_images/Node2D.png](../../_images/Node2D.png)

## Node3D

![../../_images/Node3D.png](../../_images/Node3D.png)

Source files: class_tree.zip.
# Internal rendering architecture

This page is a high-level overview of Godot 4's internal renderer design.
It does not apply to previous Godot versions.

The goal of this page is to document design decisions taken to best suit
Godot's design philosophy [https://contributing.godotengine.org/en/latest/engine/guidelines/best_practices.html],
while providing a starting point for new rendering contributors.

If you have questions about rendering internals not answered here, feel free to
ask in the #rendering channel of the
Godot Contributors Chat [https://chat.godotengine.org/channel/rendering].

Note

If you have difficulty understanding concepts on this page, it is
recommended to go through an OpenGL tutorial such as
LearnOpenGL [https://learnopengl.com/].

Modern low-level APIs (Vulkan/Direct3D 12/Metal) require intermediate
knowledge of higher-level APIs (OpenGL/Direct3D 11) to be used
effectively. Thankfully, contributors rarely need to work directly with
low-level APIs. Godot's renderers are built entirely on OpenGL and
RenderingDevice, which is our abstraction over Vulkan/Direct3D 12/Metal.

## Rendering methods

### Forward+

This is a forward renderer that uses a clustered approach to lighting.

Clustered lighting uses a compute shader to group lights into a 3D frustum
aligned grid. Then, at render time, pixels can lookup what lights affect the
grid cell they are in and only run light calculations for lights that might
affect that pixel.

This approach can greatly speed up rendering performance on desktop hardware,
but is substantially less efficient on mobile.

### Mobile

This is a forward renderer that uses a traditional single-pass approach to lighting.
Internally, it is called Forward Mobile.

Intended for mobile platforms, but can also run on desktop platforms. This
rendering method is optimized to perform well on mobile GPUs. Mobile GPUs have a
very different architecture compared to desktop GPUs due to their unique
constraints around battery usage, heat, and overall bandwidth limitations of
reading and writing data. Compute shaders also have very limited support or
aren't supported at all. As a result, the mobile renderer purely uses
raster-based shaders (fragment/vertex).

Unlike desktop GPUs, mobile GPUs perform tile-based rendering. Instead of
rendering the whole image as a single unit, the image is divided in smaller
tiles that fit within the faster internal memory of the mobile GPU. Each tile is
rendered and then written out to the destination texture. This all happens
automatically on the graphics driver.

The problem is that this introduces bottlenecks in our traditional approach. For
desktop rendering, we render all opaque geometry, then handle the background,
then transparent geometry, then post-processing. Each pass will need to read the
current result into tile memory, perform its operations and then write it out
again. We then wait for all tiles to be completed before moving on to the next
pass.

The first important change in the mobile renderer is that the mobile renderer
does not use the RGBA16F texture formats that the desktop (Forward+) renderer does.
Instead, it uses an R10G10B10A2 UNORM texture format unless the
rendering/viewport/hdr_2d
project setting is enabled. This halves the bandwidth required and has further improvements,
as mobile hardware often further optimizes for 32-bit formats.
The tradeoff is that by default, the mobile renderer has limited HDR
capabilities due to the reduced precision and maximum values in the color data.

When the rendering/viewport/hdr_2d
project setting is enabled, the mobile renderer uses the same RGBA16F renderers as Forward+.
This allows for full HDR support, but also increases bandwidth usage and can reduce
performance on mobile GPUs or integrated graphics.

The second important change is the use of sub-passes whenever possible.
Sub-passes allows us to perform the rendering steps end-to-end per tile saving
on the overhead introduced by reading from and writing to the tiles between each
rendering pass. The ability to use sub-passes is limited by the inability to
read neighboring pixels, as we're constrained to working within a single tile.

This limitation of subpasses results in not being able to implement features
such as glow and depth of field efficiently. Similarly, if there is a
requirement to read from the screen texture or depth texture, we must fully
write out the rendering result limiting our ability to use sub-passes. When such
features are enabled, a mix of sub-passes and normal passes are used, and these
features result in a notable performance penalty.

On desktop platforms, the use of sub-passes won't have any impact on
performance. However, this rendering method can still perform better than
Forward+ in simple scenes thanks to its lower complexity and lower
bandwidth usage. This is especially noticeable on low-end GPUs, integrated
graphics or in VR applications.

Given its low-end focus, this rendering method does not provide high-end
rendering features such as SDFGI and Volumetric fog and fog volumes. Several
post-processing effects are also not available.

### Compatibility

Note

This is the only rendering method available when using the OpenGL driver.
This rendering method is not available when using Vulkan, Direct3D 12, or Metal.

This is a traditional (non-clustered) forward renderer. Internally, it is called
GL Compatibility. It's intended for old GPUs that don't have Vulkan support,
but still works very efficiently on newer hardware. Specifically, it is optimized
for older and lower-end mobile devices. However, many optimizations carry over
making it a good choice for older and lower-end desktop as well.

Like the Mobile renderer, the Compatibility renderer uses an R10G10B10A2 UNORM
texture for 3D rendering. Unlike the mobile renderer, colors are tonemapped and
stored in sRGB format so there is no HDR support. This avoids the need for a
tonemapping pass and allows us to use the lower bit texture without substantial
banding.

The Compatibility renderer uses a traditional forward single-pass approach to
drawing objects with lights, but it uses a multi-pass approach to draw lights
with shadows. Specifically, in the first pass, it can draw multiple lights
without shadows and up to one DirectionalLight3D with shadows. In each
subsequent pass, it can draw up to one OmniLight3D, one SpotLight3D and one
DirectionalLight3D with shadows. Lights with shadows will affect the scene
differently than lights without shadows, as the lighting is blended in sRGB space
instead of linear space. This difference in lighting will impact how the scene
looks and needs to be kept in mind when designing scenes for the Compatibility
renderer.

Given its low-end focus, this rendering method does not provide high-end
rendering features (even less so compared to Mobile). Most
post-processing effects are not available.

### Why not deferred rendering?

Forward rendering generally provides a better tradeoff for performance versus
flexibility, especially when a clustered approach to lighting is used. While
deferred rendering can be faster in some cases, it's also less flexible and
requires using hacks to be able to use MSAA. Since games with a less realistic
art style can benefit a lot from MSAA, we chose to go with forward rendering for
Godot 4 (like Godot 3).

That said, parts of the forward renderer are performed with a deferred approach
to allow for some optimizations when possible. This applies to VoxelGI and SDFGI
in particular.

A clustered deferred renderer may be developed in the future. This renderer
could be used in situations where performance is favored over flexibility.

## Rendering drivers

Godot 4 supports the following graphics APIs:

### Vulkan

This is the main driver in Godot 4, with most of the development focus going
towards this driver.

Vulkan 1.0 is required as a baseline, with optional Vulkan 1.1 and 1.2 features
used when available. volk [https://github.com/zeux/volk] is used as a Vulkan
loader, and
Vulkan Memory Allocator [https://github.com/GPUOpen-LibrariesAndSDKs/VulkanMemoryAllocator]
is used for memory management.

Both the Forward+ and Mobile
Rendering methods are supported when using the
Vulkan driver.

Vulkan context creation:

- drivers/vulkan/rendering_context_driver_vulkan.cpp [https://github.com/godotengine/godot/blob/4.6/drivers/vulkan/rendering_context_driver_vulkan.cpp]

Direct3D 12 context creation:

- drivers/d3d12/rendering_context_driver_d3d12.cpp [https://github.com/godotengine/godot/blob/4.6/drivers/d3d12/rendering_context_driver_d3d12.cpp]

### Direct3D 12

Like Vulkan, the Direct3D 12 driver targets modern platforms only. It is
designed to target both Windows and Xbox (whereas Vulkan can't be used directly on Xbox).

Both the Forward+ and Mobile Rendering methods can be
used with Direct3D 12.

Core shaders are shared with the
Vulkan renderer. Shaders are transpiled from
SPIR-V to
DXIL using
Mesa NIR (more information [https://godotengine.org/article/d3d12-adventures-in-shaderland/]).

This driver is still experimental and only available in Godot 4.3 and later.
While Direct3D 12 allows supporting Direct3D-exclusive features on Windows 11 such
as windowed optimizations and Auto HDR, Vulkan is still recommended for most projects.
See the pull request that introduced Direct3D 12 support [https://github.com/godotengine/godot/pull/70315]
for more information.

### Metal

Godot provides a native Metal driver that works on all Apple Silicon hardware
(macOS ARM). Compared to using the MoltenVK translation layer, this is
significantly faster, particularly in CPU-bound scenarios.

Both the Forward+ and Mobile Rendering methods can be
used with Metal.

Core shaders are shared with the
Vulkan renderer. Shaders are transpiled from GLSL to MSL
using SPIRV-Cross.

Godot also supports Metal rendering via MoltenVK [https://github.com/KhronosGroup/MoltenVK],
which is used as a fallback when native Metal support is not available (e.g. on x86 macOS).

Since Godot 4.7, Metal 4 is now used when supported. All Apple Silicon hardware
supports Metal 4, but it must be running macOS 26 or later, or iOS 26 or later.
Metal 3 is automatically used as a fallback on older macOS and iOS versions.
See the pull request that introduced Metal 4 support [https://github.com/godotengine/godot/pull/114484]
for more information.

### OpenGL

This driver uses OpenGL ES 3.0 and targets legacy and low-end devices that don't
support Vulkan. OpenGL 3.3 Core Profile is used on desktop platforms to run this
driver, as most graphics drivers on desktop don't support OpenGL ES.
WebGL 2.0 is used for web exports.

It is possible to use OpenGL ES 3.0 directly on desktop platforms
by passing the --rendering-driver opengl3_es command line argument, although this
will only work on graphics drivers that feature native OpenGL ES support (such
as Mesa).

Only the Compatibility rendering
method can be used with the OpenGL driver.

Core shaders are entirely different
from the Vulkan renderer.

Many advanced features are not supported with this driver, as it targets low-end
devices first and foremost.

### Summary of rendering drivers/methods

The following rendering API + rendering method combinations are currently possible:

- Vulkan + Forward+ (optionally through MoltenVK on macOS and iOS)
- Vulkan + Mobile (optionally through MoltenVK on macOS and iOS)
- Direct3D 12 + Forward+
- Direct3D 12 + Mobile
- Metal + Forward+
- Metal + Mobile
- OpenGL + Compatibility (optionally through ANGLE on Windows and macOS)

Each combination has its own limitations and performance characteristics. Make
sure to test your changes on all rendering methods if possible before opening a
pull request.

## RenderingDevice abstraction

Note

The OpenGL driver does not use the RenderingDevice abstraction.

To make the complexity of modern low-level graphics APIs more manageable,
Godot uses its own abstraction called RenderingDevice.

This means that when writing code for modern rendering methods, you don't
actually use the Vulkan, Direct3D 12, or Metal APIs directly. While this is still
lower-level than an API like OpenGL, this makes working on the renderer easier,
as RenderingDevice will abstract many API-specific quirks for you. The
RenderingDevice presents a similar level of abstraction as WebGPU.

Vulkan RenderingDevice implementation:

- drivers/vulkan/rendering_device_driver_vulkan.cpp [https://github.com/godotengine/godot/blob/4.6/drivers/vulkan/rendering_device_driver_vulkan.cpp]

Direct3D 12 RenderingDevice implementation:

- drivers/d3d12/rendering_device_driver_d3d12.cpp [https://github.com/godotengine/godot/blob/4.6/drivers/d3d12/rendering_device_driver_d3d12.cpp]

Metal RenderingDevice implementation:

- drivers/metal/rendering_device_driver_metal.cpp [https://github.com/godotengine/godot/blob/master/drivers/metal/rendering_device_driver_metal.cpp] - Metal 4
- drivers/metal/rendering_device_driver_metal3.cpp [https://github.com/godotengine/godot/blob/master/drivers/metal/rendering_device_driver_metal3.cpp] - Metal 3

## Core rendering classes architecture

This diagram represents the structure of rendering classes in Godot, including the RenderingDevice abstraction:

![../../_images/rendering_architecture_diagram.png](../../_images/rendering_architecture_diagram.png)

View at full size [https://raw.githubusercontent.com/godotengine/godot-docs/master/engine_details/architecture/img/rendering_architecture_diagram.webp]

## Core shaders

While shaders in Godot projects are written using a
custom language inspired by GLSL, core shaders are
written directly in GLSL.

These core shaders are embedded in the editor and export template binaries at
compile-time. To see any changes you've made to those GLSL shaders, you need to
recompile the editor or export template binary.

Some material features such as height mapping, refraction and proximity fade are
not part of core shaders, and are performed in the default BaseMaterial3D using
the Godot shader language instead (not GLSL). This is done by procedurally
generating the required shader code depending on the features enabled in the
material.

By convention, shader files with _inc in their name are included in other
GLSL files for better code reuse. Standard GLSL preprocessing is used to achieve
this.

Warning

Core material shaders will be used by every material in the scene – both
with the default BaseMaterial3D and custom shaders. As a result, these
shaders must be kept as simple as possible to avoid performance issues and
ensure shader compilation doesn't become too slow.

If you use if branching in a shader, performance may decrease as
VGPR usage will increase in the
shader. This happens even if all pixels evaluate to true or false in
a given frame.

If you use #if preprocessor branching, the number of required shader
versions will increase in the scene. In a worst-case scenario, adding a
single boolean #define can double the number of shader versions that
may need to be compiled in a given scene. In some cases, Vulkan
specialization constants can be used as a faster (but more limited)
alternative.

This means there is a high barrier to adding new built-in material features
in Godot, both in the core shaders and BaseMaterial3D. While BaseMaterial3D
can make use of dynamic code generation to only include the shader code if
the feature is enabled, it'll still require generating more shader versions
when these features are used in a project. This can make shader compilation
stutter more noticeable in complex 3D scenes.

See
The Shader Permutation Problem [https://therealmjp.github.io/posts/shader-permutations-part1/]
and
Branching on a GPU [https://medium.com/@jasonbooth_86226/branching-on-a-gpu-18bfc83694f2]
blog posts for more information.

Core GLSL material shaders:

- Forward+: servers/rendering/renderer_rd/shaders/forward_clustered/scene_forward_clustered.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/forward_clustered/scene_forward_clustered.glsl]
- Mobile: servers/rendering/renderer_rd/shaders/forward_mobile/scene_forward_mobile.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/forward_mobile/scene_forward_mobile.glsl]
- Compatibility: drivers/gles3/shaders/scene.glsl [https://github.com/godotengine/godot/blob/4.6/drivers/gles3/shaders/scene.glsl]

Material shader generation:

- scene/resources/material.cpp [https://github.com/godotengine/godot/blob/4.6/scene/resources/material.cpp]

Other GLSL shaders for Forward+ and Mobile rendering methods:

- servers/rendering/renderer_rd/shaders/ [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/]
- modules/lightmapper_rd/ [https://github.com/godotengine/godot/blob/4.6/modules/lightmapper_rd]

Other GLSL shaders for the Compatibility rendering method:

- drivers/gles3/shaders/ [https://github.com/godotengine/godot/blob/4.6/drivers/gles3/shaders/]

## 2D and 3D rendering separation

Note

The following is only applicable in the Forward+ and Mobile
rendering methods, not in Compatibility. Multiple Viewports can be used to
emulate this when using the Compatibility renderer, or to perform 2D
resolution scaling.

2D and 3D are rendered to separate buffers, as 2D rendering in Godot is performed
in LDR sRGB-space while 3D rendering uses
HDR linear space.

The color format used for 2D rendering is RGB8 (RGBA8 if the Transparent
property on the Viewport is enabled). 3D rendering uses a 24-bit unsigned
normalized integer depth buffer, or 32-bit signed floating-point if a 24-bit
depth buffer is not supported by the hardware. 2D rendering does not use a depth
buffer.

3D resolution scaling is performed differently depending on whether bilinear or
FSR 1.0 scaling is used. When bilinear scaling is used, no special upscaling
shader is run. Instead, the viewport's texture is stretched and displayed with a
linear sampler (which makes the filtering happen directly on the hardware). This
allows maximizing the performance of bilinear 3D scaling.

The configure() function in RenderSceneBuffersRD reallocates the 2D/3D
buffers when the resolution or scaling changes.

Dynamic resolution scaling isn't supported yet, but is planned in a future Godot
release.

2D and 3D rendering buffer configuration C++ code:

- servers/rendering/renderer_rd/storage_rd/render_scene_buffers_rd.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/storage_rd/render_scene_buffers_rd.cpp]

FSR 1.0:

- servers/rendering/renderer_rd/effects/fsr.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/effects/fsr.cpp]
- thirdparty/amd-fsr/ [https://github.com/godotengine/godot/tree/master/thirdparty/amd-fsr]

## 2D rendering techniques

2D light rendering is performed in a single pass to allow for better performance
with large amounts of lights.

All rendering methods feature 2D batching to improve performance, which is
especially noticeable with lots of text on screen.

MSAA can be enabled in 2D to provide "automatic" line and polygon antialiasing,
but FXAA does not affect 2D rendering as it's calculated before 2D rendering
begins. Godot's 2D drawing methods such as the Line2D node or some CanvasItem
draw_*() methods provide their own way of antialiasing based on triangle
strips and vertex colors, which don't require MSAA to work.

A 2D signed distance field representing LightOccluder2D nodes in the viewport is
automatically generated if a user shader requests it. This can be used for
various effects in custom shaders, such as 2D global illumination. It is also
used to calculate particle collisions in 2D.

2D SDF generation GLSL shader:

- servers/rendering/renderer_rd/shaders/canvas_sdf.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/canvas_sdf.glsl]

## 3D rendering techniques

### Reverse Z

All of Godot's renderers use reverse Z. This means that the depth buffer is
inverted, with 1.0 representing the near plane and 0.0 representing
the far plane. This allows for
better precision [https://developer.nvidia.com/content/depth-precision-visualized],
especially at long distances.

### Batching and instancing

In the Forward+ renderer, Vulkan instancing is used to group rendering of
identical opaque or alpha-tested objects for performance. (Alpha-blended objects
are never instanced.) This is not as fast as static mesh merging, but it still
allows instances to be culled individually.

### Light, decal and reflection probe rendering

Note

Decal rendering is currently not available in the Compatibility renderer.

The Forward+ renderer uses clustered lighting. This
allows using as many lights as you want; performance largely depends on screen
coverage. Shadow-less lights can be almost free if they don't occupy much space
on screen.

All rendering methods also support rendering up to 8 directional lights at the
same time (albeit with lower shadow quality when more than one light has shadows
enabled).

The Mobile renderer uses a single-pass lighting approach, with a
limitation of 8 OmniLights + 8 SpotLights affecting each Mesh resource (plus a
limitation of 256 OmniLights + 256 SpotLights in the camera view). These limits
are hardcoded and can't be adjusted in the project settings.

The Compatibility renderer uses a hybrid single-pass + multi-pass lighting
approach. Lights without shadows are rendered in a single pass. Lights with
shadows are rendered in multiple passes. This is required for performance
reasons on mobile devices. As a result, performance does not scale well with
many shadow-casting lights. It is recommended to only have a handful of lights
with shadows in the camera frustum at a time and for those lights to be spread
apart so that each object is only touched by 1 or 2 shadowed lights at a time.
The maximum number of lights visible at once can be adjusted in the project
settings.

In all 3 methods, lights without shadows are much cheaper than lights with
shadows. To improve performance, lights are only updated when the light is
modified or when objects in its radius are modified. Godot currently doesn't
separate static shadow rendering from dynamic shadow rendering, but this is
planned in a future release.

Clustering is also used for reflection probes and decal rendering in the
Forward+ renderer.

Area lights make use of the
Linearly Transformed Cosines [https://eheitzresearch.wordpress.com/757-2/]
technique.

### Shadow mapping

Both Forward+ and Mobile methods use
PCF to filter shadow maps and create a
soft penumbra. Instead of using a fixed PCF pattern, these methods use a vogel
disk pattern which allows for changing the number of samples and smoothly
changing the quality.

Godot also supports percentage-closer soft shadows (PCSS) for more realistic
shadow penumbra rendering. PCSS shadows are limited to the Forward+ renderer
as they're too demanding to be usable in the Mobile renderer.
PCSS also uses a vogel-disk shaped kernel.

Additionally, both shadow-mapping techniques rotate the kernel on a per-pixel
basis to help soften under-sampling artifacts.

The Compatibility renderer supports shadow mapping for DirectionalLight3D,
OmniLight3D, and SpotLight3D lights.

### Temporal antialiasing

Note

Only available in the Forward+ renderer, not the Mobile or Compatibility renderers.

Godot uses a custom TAA implementation based on the old TAA implementation from
Spartan Engine [https://github.com/PanosK92/SpartanEngine].

Temporal antialiasing requires motion vectors to work. If motion vectors
are not correctly generated, ghosting will occur when the camera or objects move.

Motion vectors are generated on the GPU in the main material shader. This is
done by running the vertex shader corresponding to the previous rendered frame
(with the previous camera transform) in addition to the vertex shader for the
current rendered frame, then storing the difference between them in a color buffer.

Alternatively, FSR 2.2 can be used as an upscaling solution that also provides
its own temporal antialiasing algorithm. FSR 2.2 is implemented on top of the
RenderingDevice abstraction as opposed to using AMD's reference code directly.

TAA resolve:

- servers/rendering/renderer_rd/shaders/effects/taa_resolve.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/taa_resolve.glsl]

FSR 2.2:

- servers/rendering/renderer_rd/effects/fsr2.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/effects/fsr2.cpp]
- servers/rendering/renderer_rd/shaders/effects/fsr2/ [https://github.com/godotengine/godot/tree/master/servers/rendering/renderer_rd/shaders/effects/fsr2]
- thirdparty/amd-fsr2/ [https://github.com/godotengine/godot/tree/master/thirdparty/amd-fsr2]

### Global illumination

Note

VoxelGI and SDFGI are only available in the Forward+ renderer, not the
Mobile or Compatibility renderers.

LightmapGI baking is only available in the Forward+ and Mobile renderers,
and can only be performed within the editor (not in an exported
project). LightmapGI rendering is supported by the Compatibility renderer.

Godot supports voxel-based GI (VoxelGI), signed distance field GI (SDFGI) and
lightmap baking and rendering (LightmapGI). These techniques can be used
simultaneously if desired.

Lightmap baking happens on the GPU using Vulkan compute shaders. The GPU-based
lightmapper is implemented in the LightmapperRD class, which inherits from the
Lightmapper class. This allows for implementing additional lightmappers, paving
the way for a future port of the CPU-based lightmapper present in Godot 3.x.
This would allow baking lightmaps while using the Compatibility renderer.

Core GI C++ code:

- servers/rendering/renderer_rd/environment/gi.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/environment/gi.cpp]
- scene/3d/voxel_gi.cpp [https://github.com/godotengine/godot/blob/4.6/scene/3d/voxel_gi.cpp] - VoxelGI node
- editor/scene/3d/voxel_gi_editor_plugin.cpp [https://github.com/godotengine/godot/blob/4.6/editor/scene/3d/voxel_gi_editor_plugin.cpp] - Editor UI for the VoxelGI node

Core GI GLSL shaders:

- servers/rendering/renderer_rd/shaders/environment/voxel_gi.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/voxel_gi.glsl]
- servers/rendering/renderer_rd/shaders/environment/voxel_gi_debug.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/voxel_gi_debug.glsl] - VoxelGI debug draw mode
- servers/rendering/renderer_rd/shaders/environment/sdfgi_debug.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/sdfgi_debug.glsl] - SDFGI Cascades debug draw mode
- servers/rendering/renderer_rd/shaders/environment/sdfgi_debug_probes.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/sdfgi_debug_probes.glsl] - SDFGI Probes debug draw mode
- servers/rendering/renderer_rd/shaders/environment/sdfgi_integrate.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/sdfgi_integrate.glsl]
- servers/rendering/renderer_rd/shaders/environment/sdfgi_preprocess.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/sdfgi_preprocess.glsl]
- servers/rendering/renderer_rd/shaders/environment/sdfgi_direct_light.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/sdfgi_direct_light.glsl]

Lightmapper C++ code:

- scene/3d/lightmap_gi.cpp [https://github.com/godotengine/godot/blob/4.6/scene/3d/lightmap_gi.cpp] - LightmapGI node
- editor/scene/3d/lightmap_gi_editor_plugin.cpp [https://github.com/godotengine/godot/blob/4.6/editor/scene/3d/lightmap_gi_editor_plugin.cpp] - Editor UI for the LightmapGI node
- scene/3d/lightmapper.cpp [https://github.com/godotengine/godot/blob/4.6/scene/3d/lightmapper.cpp] - Abstract class
- modules/lightmapper_rd/lightmapper_rd.cpp [https://github.com/godotengine/godot/blob/4.6/modules/lightmapper_rd/lightmapper_rd.cpp] - GPU-based lightmapper implementation

Lightmapper GLSL shaders:

- modules/lightmapper_rd/lm_raster.glsl [https://github.com/godotengine/godot/blob/4.6/modules/lightmapper_rd/lm_raster.glsl]
- modules/lightmapper_rd/lm_compute.glsl [https://github.com/godotengine/godot/blob/4.6/modules/lightmapper_rd/lm_compute.glsl]
- modules/lightmapper_rd/lm_blendseams.glsl [https://github.com/godotengine/godot/blob/4.6/modules/lightmapper_rd/lm_blendseams.glsl]

### Depth of field

Note

Only available in the Forward+ and Mobile renderers, not the
Compatibility renderer.

The Forward+ and Mobile renderers use different approaches to DOF rendering, with
different visual results. This is done to best match the performance characteristics
of the target hardware. In Forward+, DOF is performed using a compute shader. In
Mobile, DOF is performed using a fragment shader (raster).

Box, hexagon and circle bokeh shapes are available (from fastest to slowest).
Depth of field can optionally be jittered every frame to improve its appearance
when temporal antialiasing is enabled.

Depth of field C++ code:

- servers/rendering/renderer_rd/effects/bokeh_dof.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/effects/bokeh_dof.cpp]

Depth of field GLSL shader (compute - used for Forward+):

- servers/rendering/renderer_rd/shaders/effects/bokeh_dof.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/bokeh_dof.glsl]

Depth of field GLSL shader (raster - used for Mobile):

- servers/rendering/renderer_rd/shaders/effects/bokeh_dof_raster.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/bokeh_dof_raster.glsl]

### Screen-space effects (SSAO, SSIL, SSR, SSS)

Note

Only available in the Forward+ renderer, not the Mobile or Compatibility renderers.

The Forward+ renderer supports screen-space ambient occlusion,
screen-space indirect lighting, screen-space reflections and subsurface scattering.

SSAO uses an implementation derived from Intel's
ASSAO [https://www.intel.com/content/www/us/en/developer/articles/technical/adaptive-screen-space-ambient-occlusion.html]
(converted to Vulkan). SSIL is derived from SSAO to provide high-performance
indirect lighting.

When both SSAO and SSIL are enabled, parts of SSAO and SSIL are shared to reduce
the performance impact.

SSAO, SSIL, and SSR are performed at half resolution by default to improve performance.

SSR makes use of a Hi-Z buffer to improve performance. This Hi-Z buffer is generated
from the depth buffer in a compute shader. See the
pull request that overhauled SSR [https://github.com/godotengine/godot/pull/111210]
for more information.

Screen-space effects C++ code:

- servers/rendering/renderer_rd/effects/ss_effects.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/effects/ss_effects.cpp]

Screen-space ambient occlusion GLSL shader:

- servers/rendering/renderer_rd/shaders/effects/ssao.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssao.glsl]
- servers/rendering/renderer_rd/shaders/effects/ssao_blur.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssao_blur.glsl]
- servers/rendering/renderer_rd/shaders/effects/ssao_interleave.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssao_interleave.glsl]
- servers/rendering/renderer_rd/shaders/effects/ssao_importance_map.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssao_importance_map.glsl]

Screen-space indirect lighting GLSL shader:

- servers/rendering/renderer_rd/shaders/effects/ssil.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssil.glsl]
- servers/rendering/renderer_rd/shaders/effects/ssil_blur.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssil_blur.glsl]
- servers/rendering/renderer_rd/shaders/effects/ssil_interleave.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssil_interleave.glsl]
- servers/rendering/renderer_rd/shaders/effects/ssil_importance_map.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/ssil_importance_map.glsl]

Screen-space reflections GLSL shader:

- servers/rendering/renderer_rd/shaders/effects/screen_space_reflection.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/screen_space_reflection.glsl]
- servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_filter.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_filter.glsl]
- servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_resolve.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_resolve.glsl]
- servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_hiz.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_hiz.glsl]
- servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_downsample.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/screen_space_reflection_downsample.glsl]

Subsurface scattering GLSL:

- servers/rendering/renderer_rd/shaders/effects/subsurface_scattering.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/effects/subsurface_scattering.glsl]

### Sky rendering

See also

Sky shaders

Godot supports using shaders to render the sky background. The radiance map
(which is used to provide ambient light and reflections for PBR materials) is
automatically updated based on the sky shader.

The SkyMaterial resources such as ProceduralSkyMaterial, PhysicalSkyMaterial and
PanoramaSkyMaterial generate a built-in shader for sky rendering. This is
similar to what BaseMaterial3D provides for 3D scene materials.

A detailed technical implementation can be found in the
Custom sky shaders in Godot 4.0 [https://godotengine.org/article/custom-sky-shaders-godot-4-0]
article.

Sky rendering C++ code:

- servers/rendering/renderer_rd/environment/sky.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/environment/sky.cpp] - Sky rendering
- scene/resources/sky.cpp [https://github.com/godotengine/godot/blob/4.6/scene/resources/sky.cpp] - Sky resource (not to be confused with sky rendering)
- scene/resources/3d/sky_material.cpp [https://github.com/godotengine/godot/blob/4.6/scene/resources/3d/sky_material.cpp] SkyMaterial resources (used in the Sky resource)

Sky rendering GLSL shader:

### Volumetric fog

Note

Only available in the Forward+ renderer, not the Mobile or Compatibility renderers.

See also

Fog shaders

Godot supports a frustum-aligned voxel (froxel) approach to volumetric fog
rendering. As opposed to a post-processing filter, this approach is more
general-purpose as it can work with any light type. Fog can also use shaders for
custom behavior, which allows animating the fog or using a 3D texture to
represent density.

The FogMaterial resource generates a built-in shader for FogVolume nodes. This is
similar to what BaseMaterial3D provides for 3D scene materials.

A detailed technical explanation can be found in the
Fog Volumes arrive in Godot 4.0 [https://godotengine.org/article/fog-volumes-arrive-in-godot-4]
article.

Volumetric fog C++ code:

- servers/rendering/renderer_rd/environment/fog.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/environment/fog.cpp] - General volumetric fog
- scene/3d/fog_volume.cpp [https://github.com/godotengine/godot/blob/4.6/scene/3d/fog_volume.cpp] - FogVolume node
- scene/resources/3d/fog_material.cpp [https://github.com/godotengine/godot/blob/4.6/scene/resources/3d/fog_material.cpp] - FogMaterial resource (used by FogVolume)

Volumetric fog GLSL shaders:

- servers/rendering/renderer_rd/shaders/environment/volumetric_fog.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/volumetric_fog.glsl]
- servers/rendering/renderer_rd/shaders/environment/volumetric_fog_process.glsl [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_rd/shaders/environment/volumetric_fog_process.glsl]

### Occlusion culling

While modern GPUs can handle drawing a lot of triangles, the number of draw
calls in complex scenes can still be a bottleneck (even with Vulkan, Direct3D 12,
and Metal).

Godot 4 supports occlusion culling to reduce overdraw (when the depth prepass
is disabled) and reduce vertex throughput.
This is done by rasterizing a low-resolution buffer on the CPU using
Embree [https://github.com/embree/embree]. The buffer's resolution depends
on the number of CPU threads on the system, as this is done in parallel.
This buffer includes occluder shapes that were baked in the editor or created at
runtime. The occlusion culling buffer is jittered by a small amount every frame
to help reduce under-sampling artifacts, which would lead to false positives
(objects getting occluded when they shouldn't be).

As complex occluders can introduce a lot of strain on the CPU, baked occluders
can be simplified automatically when generated in the editor.

Godot's occlusion culling doesn't support dynamic occluders yet, but
OccluderInstance3D nodes can still have their visibility toggled or be moved.
However, this will be slow when updating complex occluders this way. Therefore,
updating occluders at runtime is best done only on simple occluder shapes such
as quads or cuboids.

This CPU-based approach has a few advantages over other solutions, such as
portals and rooms or a GPU-based culling solution:

- No manual setup required (but can be tweaked manually for best performance).
- No frame delay, which is problematic in cutscenes during camera cuts or when
the camera moves fast behind a wall.
- Works the same on all rendering drivers and methods, with no unpredictable
behavior depending on the driver or GPU hardware.

Occlusion culling is performed by registering occluder meshes, which is done
using OccluderInstance3D nodes (which themselves use Occluder3D resources).
RenderingServer then performs occlusion culling by calling Embree in
RendererSceneOcclusionCull.

Occlusion culling C++ code:

- scene/3d/occluder_instance_3d.cpp [https://github.com/godotengine/godot/blob/4.6/scene/3d/occluder_instance_3d.cpp]
- servers/rendering/renderer_scene_occlusion_cull.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_scene_occlusion_cull.cpp]

### Visibility range (LOD)

Godot supports manually authored hierarchical level of detail (HLOD), with
distances specified by the user in the inspector.

In RenderingSceneCull, the _scene_cull() and _render_scene() functions
are where most of the LOD determination happens. Each viewport can render the
same mesh with different LODs (to allow for split screen rendering to look correct).

Visibility range C++ code:

- servers/rendering/renderer_scene_cull.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_scene_cull.cpp]

### Automatic mesh LOD

The ImporterMesh class is used for the 3D mesh import workflow in the editor.
Its generate_lods() function handles generating using the
meshoptimizer [https://meshoptimizer.org/] library.

LOD mesh generation also generates shadow meshes at the same time. These are
meshes that have their vertices welded regardless of smoothing and materials.
This is used to improve shadow rendering performance by lowering the vertex
throughput required to render shadows.

The RenderingSceneCull class's _render_scene() function determines which
mesh LOD should be used when rendering. Each viewport can render the
same mesh with different LODs (to allow for split screen rendering to look correct).

The mesh LOD is automatically chosen based on a screen coverage metric. This
takes resolution and camera FOV changes into account without requiring user
intervention. The threshold multiplier can be adjusted in the project settings.

To improve performance, shadow rendering and reflection probe rendering also choose
their own mesh LOD thresholds (which can be different from the main scene rendering).

Mesh LOD generation on import C++ code:

- scene/resources/3d/importer_mesh.cpp [https://github.com/godotengine/godot/blob/4.6/scene/resources/3d/importer_mesh.cpp]

Mesh LOD determination C++ code:

- servers/rendering/renderer_scene_cull.cpp [https://github.com/godotengine/godot/blob/4.6/servers/rendering/renderer_scene_cull.cpp]
# 2D coordinate systems and 2D transforms

## Introduction

This is a detailed overview of the available 2D coordinate systems and 2D transforms that are
built in. The basic concepts are covered in Viewport and canvas transforms.

Transform2D are matrices that convert coordinates from one coordinate
system to another. In order to use them, it is beneficial to know which coordinate systems are
available in Godot. For a deeper understanding, the Matrices and transforms tutorial
offers insights to the underlying functionality.

## Godot 2D coordinate systems

The following graphic gives an overview of Godot 2D coordinate systems and the available
node-transforms, transform-functions and coordinate-system related functions. At the left
is the OS Window Manager screen, at the right are the CanvasItems. For
simplicity reasons this graphic doesn't include SubViewport,
SubViewportContainer, ParallaxLayer
and ParallaxBackground all of which also influence transforms.

The graphic is based on a node tree of the following form: Root Window (embed Windows) ⇒
Window (don't embed Windows) ⇒ CanvasLayer ⇒ CanvasItem ⇒ CanvasItem ⇒
CanvasItem. There are more complex combinations possible, like deeply nested Window and
SubViewports, however this example intends to provide an overview of the methodology in general.

../../_images/transforms_overview.png

Click graphic to enlarge.

- Item CoordinatesThis is the local coordinate system of a CanvasItem.
- Parent Item CoordinatesThis is the local coordinate system of the parent's CanvasItem. When positioning
CanvasItems in the Canvas, they usually inherit the transformations of their parent
CanvasItems. An exceptions is
CanvasItems.top_level.
- Canvas CoordinatesAs mentioned in the previous tutorial Canvas layers, there are two types of canvases
(Viewport canvas and CanvasLayer canvas) and both have a canvas coordinate system. These
are also called world coordinates. A Viewport can contain multiple Canvases with different
coordinate systems.
- Viewport CoordinatesThis is the coordinate system of the Viewport.
- Camera CoordinatesThis is only used internally for functionality like 3D-camera ray projections.
- Embedder Coordinates / Screen CoordinatesEvery Viewport (Window or SubViewport) in the scene tree is embedded either in a
different node or in the OS Window Manager. This coordinate system's origin is identical to the
top-left corner of the Window or SubViewport and its scale is the one of the embedder or
the OS Window Manager.
If the embedder is the OS Window Manager, then they are also called Screen Coordinates.
- Absolute Embedder Coordinates / Absolute Screen CoordinatesThe origin of this coordinate system is the top-left corner of the embedding node or the OS
Window Manager screen. Its scale is the one of the embedder or the OS Window Manager.
If the embedder is the OS Window Manager, then they are also called Absolute Screen
Coordinates.

## Node transforms

Each of the mentioned nodes have one or more transforms associated with them and the combination of
these nodes infer the transforms between the different coordinate systems. With a few exceptions,
the transforms are Transform2D and the following list shows details and
effects of each of them.

- CanvasItem transformCanvasItems are either Control-nodes or Node2D-nodes.
For Control nodes this transform consists of a position
relative to the parent's origin and a scale and
rotation around a
pivot point.
For Node2D nodes transform consists of
position, rotation,
scale and skew.
The transform affects the item itself and usually also child-CanvasItems and in the case of a
SubViewportContainer it affects the contained SubViewport.
- CanvasLayer transformThe CanvasLayer's transform affects all
CanvasItems within the CanvasLayer. It doesn't affect other CanvasLayers or Windows in
its Viewport.
- CanvasLayer follow viewport transformThe follow viewport transform is an automatically calculated transform, that is based on the
Viewport's canvas transform and the
CanvasLayer's follow viewport scale
and can be used, if enabled, to
achieve a pseudo-3D effect. It affects the same child nodes as the CanvasLayer transform.
- Viewport canvas transformThe canvas transform affects all
CanvasItems in the Viewport's default canvas. It also affects CanvasLayers, that have
follow viewport transform enabled. The Viewport's active Camera2D
works by changing this transform. It doesn't affect this Viewport's embedded Windows.
- Viewport global canvas transformViewports also have a global canvas transform.
This is the master transform and affects all individual Canvas Layer and embedded Window
transforms. This is primarily used in Godot's CanvasItem Editor.
- Viewport stretch transformFinally, Viewports have a stretch transform, which is used when resizing or stretching the
viewport. This transform is used for Windows as described in
Multiple resolutions, but can also be manually set on SubViewports by means of
size and
size_2d_override. Its
translation,
rotation and
skew are the default values and it can only have
non-default scale.
- Window transformIn order to scale and position the Window's content as described in
Multiple resolutions, each Window contains a
window transform. It is for example responsible for the black bars at the Window's sides so
that the Viewport is displayed with a fixed aspect ratio.
- Window positionEvery Window also has a position to describe its
position within its embedder. The embedder can be another Viewport or the OS Window Manager.
- SubViewportContainer shrink transformstretch together with
stretch_shrink declare for a
SubViewportContainer if and by what integer factor the contained SubViewport should be
scaled in comparison to the container's size.
# Unit testing

Godot Engine allows to write unit tests directly in C++. The engine integrates
the doctest [https://github.com/doctest/doctest] unit testing framework which
gives ability to write test suites and test cases next to production code, but
since the tests in Godot go through a different main entry point, the tests
reside in a dedicated tests/ directory instead, which is located at the root
of the engine source code.

## Platform and target support

C++ unit tests can be run on Linux, macOS, and Windows operating systems.

Tests can only be run with editor tools enabled, which means that export
templates cannot be tested currently.

## Running tests

Before tests can be actually run, the engine must be compiled with the tests
build option enabled (and any other build option you typically use), as the
tests are not compiled as part of the engine by default:

```
scons tests=yes
```

Once the build is done, run the tests with a --test command-line option:

```
./bin/ --test
```

The test run can be configured with the various doctest-specific command-line
options. To retrieve the full list of supported options, run the --test
command with the --help option:

```
./bin/ --test --help
```

Any other options and arguments after the --test command are treated as
arguments for doctest.

Note

Tests are compiled automatically if you use the dev_mode=yes SCons option.
dev_mode=yes is recommended if you plan on contributing to the engine
development as it will automatically treat compilation warnings as errors.
The continuous integration system will fail if any compilation warnings are
detected, so you should strive to fix all warnings before opening a pull
request.

### Filtering tests

By default, all tests are run if you don't supply any extra arguments after the
--test command. But if you're writing new tests or would like to see the
successful assertions output coming from those tests for debugging purposes, you
can run the tests of interest with the various filtering options provided by
doctest.

The wildcard syntax * is supported for matching any number of characters in
test suites, test cases, and source file names:

Filter options | Shorthand | Examples
--test-suite | -ts | -ts="*[GDScript]*"
--test-case | -tc | -tc="*[String]*"
--source-file | -sf | -sf="*test_color*"

For instance, to run only the String unit tests, run:

```
./bin/ --test --test-case="*[String]*"
```

Successful assertions output can be enabled with the --success (-s)
option, and can be combined with any combination of filtering options above,
for instance:

```
./bin/ --test --source-file="*test_color*" --success
```

Specific tests can be skipped with corresponding -exclude options. As of
now, some tests include random stress tests which take a while to execute. In
order to skip those kind of tests, run the following command:

```
./bin/ --test --test-case-exclude="*[Stress]*"
```

## Writing tests

Test suites represent C++ implementation files which must include the TEST_FORCE_LINK() macro.
Most test suites are located directly under tests/ directory.

All test files are prefixed with test_, and this is a naming convention
which the Godot build system relies on to detect tests throughout the engine.

Here's a minimal working test suite with a single test case written:

```cpp
#include "tests/test_macros.h"
TEST_FORCE_LINK(test_string)
namespace TestString {
TEST_CASE("[String] Hello World!") {
    String hello = "Hello World!";
    CHECK(hello == "Hello World!");
}
} // namespace TestString
```

Note

You can quickly generate new tests using the create_test.py script found in the tests/ directory.
This script automatically creates a new test file with the required boilerplate code in the appropriate location.
To view usage instructions, run the script with the -h flag.

The tests/test_macros.h header encapsulates everything which is needed for
writing C++ unit tests in Godot. It includes doctest assertion and logging
macros such as CHECK as seen above, and of course the definitions for
writing test cases themselves.

See also

tests/test_macros.h [https://github.com/godotengine/godot/blob/master/tests/test_macros.h]
source code for currently implemented macros and aliases for them.

Test cases are created using TEST_CASE function-like macro. Each test case
must have a brief description written in parentheses, optionally including
custom tags which allow to filter the tests at runtime, such as [String],
[Stress] etc.

Test cases are written in a dedicated namespace. This is not required, but
allows to prevent naming collisions for when other static helper functions are
written to accommodate the repeating testing procedures such as populating
common test data for each test, or writing parameterized tests.

Godot supports writing tests per C++ module. For instructions on how to write
module tests, refer to Writing custom unit tests.

### Subcases

In situations where you have a common setup for several test cases with only slight variations, subcases can be very helpful. Here's an example:

```cpp
TEST_CASE("[SceneTree][Node] Testing node operations with a very simple scene tree") {
    // ... common setup (e.g. creating a scene tree with a few nodes)
    SUBCASE("Move node to specific index") {
        // ... setup and checks for moving a node
    }
    SUBCASE("Remove node at specific index") {
        // ... setup and checks for removing a node
    }
}
```

Each SUBCASE causes the TEST_CASE to be executed from the beginning.
Subcases can be nested to an arbitrary depth, but it is advised to limit nesting to no more than one level deep.

### Assertions

A list of all commonly used assertions used throughout the Godot tests, sorted
by severity.

Assertion | Description
REQUIRE | Test if condition holds true. Fails the entire test immediately if the condition does not hold true.
REQUIRE_FALSE | Test if condition does not hold true. Fails the entire test immediately if the condition holds true.
CHECK | Test if condition holds true. Marks the test run as failing, but allow to run other assertions.
CHECK_FALSE | Test if condition does not hold true. Marks the test run as failing, but allow to run other assertions.
WARN | Test if condition holds true. Does not fail the test under any circumstance, but logs a warning if something does not hold true.
WARN_FALSE | Test if condition does not hold true. Does not fail the test under any circumstance, but logs a warning if something holds true.

All of the above assertions have corresponding *_MESSAGE macros, which allow
to print optional message with rationale of what should happen.

Prefer to use CHECK for self-explanatory assertions and CHECK_MESSAGE
for more complex ones if you think that it deserves a better explanation.

See also

doctest: Assertion macros [https://github.com/doctest/doctest/blob/master/doc/markdown/assertions.md].

### Logging

The test output is handled by doctest itself, and does not rely on Godot
printing or logging functionality at all, so it's recommended to use dedicated
macros which allow to log test output in a format written by doctest.

Macro | Description
MESSAGE | Prints a message.
FAIL_CHECK | Marks the test as failing, but continue the execution. Can be wrapped in conditionals for complex checks.
FAIL | Fails the test immediately. Can be wrapped in conditionals for complex checks.

Different reporters can be chosen at runtime. For instance, here's how the
output can be redirected to an XML file:

```
./bin/ --test --source-file="*test_validate*" --success --reporters=xml --out=doctest.txt
```

See also

doctest: Logging macros [https://github.com/doctest/doctest/blob/master/doc/markdown/logging.md].

### Testing failure paths

Sometimes, it's not always feasible to test for an expected result. With the
Godot development philosophy of that the engine should not crash and should
gracefully recover whenever a non-fatal error occurs, it's important to check
that those failure paths are indeed safe to execute without crashing the engine.

Unexpected behavior can be tested in the same way as anything else. The only
problem this creates is that the error printing shall unnecessarily pollute the
test output with errors coming from the engine itself (even if the end result is
successful).

To alleviate this problem, use ERR_PRINT_OFF and ERR_PRINT_ON macros
directly within test cases to temporarily disable the error output coming from
the engine, for instance:

```cpp
TEST_CASE("[Color] Constructor methods") {
    ERR_PRINT_OFF;
    Color html_invalid = Color::html("invalid");
    ERR_PRINT_ON; // Don't forget to re-enable!
    CHECK_MESSAGE(html_invalid.is_equal_approx(Color()),
        "Invalid HTML notation should result in a Color with the default values.");
}
```

### Special tags in test case names

These tags can be added to the test case name to modify or extend the test environment:

Tag | Description
[SceneTree] | Required for test cases that rely on a scene tree with MessageQueue to be available. It also enables a mock rendering server and ThemeDB.
[Editor] | Like [SceneTree], but with additional editor-related infrastructure available, such as EditorSettings.
[Audio] | Initializes the AudioServer using a mock audio driver.
[Navigation2D] | Creates the default 2D navigation server and makes it available for testing.
[Navigation3D] | Creates the default 3D navigation server and makes it available for testing.

You can use them together to combine multiple test environment extensions.

### Testing signals

The following macros can be use to test signals:

Macro | Description
SIGNAL_WATCH(object, "signal_name") | Starts watching the specified signal on the given object.
SIGNAL_UNWATCH(object, "signal_name") | Stops watching the specified signal on the given object.
SIGNAL_CHECK("signal_name", Vector>) | Checks the arguments of all fired signals. The outer vector contains each fired signal, while the inner vector contains the list of arguments for that signal. The order of signals is significant.
SIGNAL_CHECK_FALSE("signal_name") | Checks if the specified signal was not fired.
SIGNAL_DISCARD("signal_name") | Discards all records of the specified signal.

Below is an example demonstrating the use of these macros:

```cpp
//...
SUBCASE("[Timer] Timer process timeout signal must be emitted") {
    SIGNAL_WATCH(test_timer, SNAME("timeout"));
    test_timer->start(0.1);
    SceneTree::get_singleton()->process(0.2);
    Array signal_args;
    signal_args.push_back(Array());
    SIGNAL_CHECK(SNAME("timeout"), signal_args);
    SIGNAL_UNWATCH(test_timer, SNAME("timeout"));
}
//...
```

## Test tools

Test tools are advanced methods which allow you to run arbitrary procedures to
facilitate the process of manual testing and debugging the engine internals.

These tools can be run by supplying the name of a tool after the --test
command-line option. For instance, the GDScript module implements and registers
several tools to help the debugging of the tokenizer, parser, and compiler:

```
./bin/ --test gdscript-tokenizer test.gd
./bin/ --test gdscript-parser test.gd
./bin/ --test gdscript-compiler test.gd
```

If any such tool is detected, then the rest of the unit tests are skipped.

Test tools can be registered anywhere throughout the engine as the registering
mechanism closely resembles of what doctest provides while registering test
cases using dynamic initialization technique, but usually these can be
registered at corresponding register_types.cpp sources (per module or core).

Here's an example of how GDScript registers test tools in
modules/gdscript/register_types.cpp:

```cpp
#ifdef TESTS_ENABLED
void test_tokenizer() {
    TestGDScript::test(TestGDScript::TestType::TEST_TOKENIZER);
}
void test_parser() {
    TestGDScript::test(TestGDScript::TestType::TEST_PARSER);
}
void test_compiler() {
    TestGDScript::test(TestGDScript::TestType::TEST_COMPILER);
}
REGISTER_TEST_COMMAND("gdscript-tokenizer", &test_tokenizer);
REGISTER_TEST_COMMAND("gdscript-parser", &test_parser);
REGISTER_TEST_COMMAND("gdscript-compiler", &test_compiler);
#endif
```

The custom command-line parsing can be performed by a test tool itself with the
help of OS get_cmdline_args method.

## Integration tests for GDScript

Godot uses doctest to prevent regressions in GDScript during development. There
are several types of test scripts which can be written:

- tests for expected errors;
- tests for warnings;
- tests for features.

Therefore, the process of writing integration tests for GDScript is the following:

1. Pick a type of a test script you'd like to write, and create a new GDScript
file under the modules/gdscript/tests/scripts directory within
corresponding sub-directory.
2. Write GDScript code. The test script must have a function called test()
which takes no arguments. Such function will be called by the test runner.
The test should not have any dependency unless it's part of the test too.
Global classes (using class_name) are registered before the runner
starts, so those should work if needed.
Here's an example test script:
func test():
    if true # Missing colon here.
        print("true")
3. Change directory to the Godot source repository root.
cd godot
4. Generate *.out files to update the expected results from the output:
bin/ --gdscript-generate-tests modules/gdscript/tests/scripts

You may add the --print-filenames option to see filenames as their test
outputs are generated. If you are working on a new feature that is causing
hard crashes, you can use this option to quickly find which test file causes
the crash and debug from there.

1. Run GDScript tests with:
./bin/ --test --test-suite="*GDScript*"

This also accepts the --print-filenames option (see above).

If no errors are printed and everything goes well, you're done!

Warning

Make sure the output does have the expected values before submitting a pull
request. If --gdscript-generate-tests produces *.out files which are
unrelated to newly added tests, you should revert those files back and
only commit *.out files for new tests.

Note

The GDScript test runner is meant for testing the GDScript implementation,
not for testing user scripts nor testing the engine using scripts. We
recommend writing new tests for already resolved
issues related to GDScript at GitHub [https://github.com/godotengine/godot/issues?q=is%3Aissue+label%3Atopic%3Agdscript+is%3Aclosed],
or writing tests for currently working features.

Note

If your test case requires that there is no test()
function present inside the script file,
you can disable the runtime section of the test by naming the script file so that it matches the pattern *.notest.gd.
For example, "test_empty_file.notest.gd".
# Custom modules in C++

## Modules

Godot allows extending the engine in a modular way. New modules can be
created and then enabled/disabled. This allows for adding new engine
functionality at every level without modifying the core, which can be
split for use and reuse in different modules.

Modules are located in the modules/ subdirectory of the build system.
By default, dozens of modules are enabled, such as GDScript (which, yes,
is not part of the base engine), GridMap support, a regular expressions
module, and others. As many new modules as desired can be
created and combined. The SCons build system will take care of it
transparently.

## What for?

While it's recommended that most of a game be written in scripting (as
it is an enormous time saver), it's perfectly possible to use C++
instead. Adding C++ modules can be useful in the following scenarios:

- Binding an external library to Godot (like PhysX, FMOD, etc).
- Optimize critical parts of a game.
- Adding new functionality to the engine and/or editor.
- Porting an existing game to Godot.
- Write a whole, new game in C++ because you can't live without C++.

Note

While it is possible to use modules for custom game logic,
GDExtension is generally more suited as it doesn't
require recompiling the engine after every code change.

C++ modules are mainly needed when GDExtension doesn't suffice and deeper engine
integration is required.

## Creating a new module

Before creating a module, make sure to download the source code of Godot
and compile it.

To create a new module, the first step is creating a directory inside
modules/. If you want to maintain the module separately, you can checkout
a different VCS into modules and use it.

The example module will be called "summator" (godot/modules/summator).
Inside we will create a summator class:

godot/modules/summator/summator.h
```cpp
#pragma once
#include "core/object/ref_counted.h"
class Summator : public RefCounted {
    GDCLASS(Summator, RefCounted);
    int count;
protected:
    static void _bind_methods();
public:
    void add(int p_value);
    void reset();
    int get_total() const;
    Summator();
};
```

And then the cpp file.

godot/modules/summator/summator.cpp
```cpp
#include "summator.h"
#include "core/object/class_db.h"
void Summator::add(int p_value) {
    count += p_value;
}
void Summator::reset() {
    count = 0;
}
int Summator::get_total() const {
    return count;
}
void Summator::_bind_methods() {
    ClassDB::bind_method(D_METHOD("add", "value"), &Summator::add);
    ClassDB::bind_method(D_METHOD("reset"), &Summator::reset);
    ClassDB::bind_method(D_METHOD("get_total"), &Summator::get_total);
}
Summator::Summator() {
    count = 0;
}
```

Then, the new class needs to be registered somehow, so two more files
need to be created:

```
register_types.h
register_types.cpp
```

Important

These files must be in the top-level folder of your module (next to your
SCsub and config.py files) for the module to be registered properly.

These files should contain the following:

godot/modules/summator/register_types.h
```cpp
#include "modules/register_module_types.h"
void initialize_summator_module(ModuleInitializationLevel p_level);
void uninitialize_summator_module(ModuleInitializationLevel p_level);
/* yes, the word in the middle must be the same as the module folder name */
```

godot/modules/summator/register_types.cpp
```cpp
#include "register_types.h"
#include "core/object/class_db.h"
#include "summator.h"
void initialize_summator_module(ModuleInitializationLevel p_level) {
    if (p_level != MODULE_INITIALIZATION_LEVEL_SCENE) {
        return;
    }
    ClassDB::register_class();
}
void uninitialize_summator_module(ModuleInitializationLevel p_level) {
    if (p_level != MODULE_INITIALIZATION_LEVEL_SCENE) {
        return;
    }
   // Nothing to do here in this example.
}
```

Next, we need to create an SCsub file so the build system compiles
this module:

godot/modules/summator/SCsub
```python
# SCsub
Import('env')
env.add_source_files(env.modules_sources, "*.cpp") # Add all cpp files to the build
```

With multiple sources, you can also add each file individually to a Python
string list:

```python
src_list = ["summator.cpp", "other.cpp", "etc.cpp"]
env.add_source_files(env.modules_sources, src_list)
```

This allows for powerful possibilities using Python to construct the file list
using loops and logic statements. Look at some modules that ship with Godot by
default for examples.

To add include directories for the compiler to look at you can append it to the
environment's paths:

```python
env.Append(CPPPATH=["mylib/include"]) # this is a relative path
env.Append(CPPPATH=["#myotherlib/include"]) # this is an 'absolute' path
```

If you want to add custom compiler flags when building your module, you need to clone
env first, so it won't add those flags to whole Godot build (which can cause errors).
Example SCsub with custom flags:

godot/modules/summator/SCsub
```python
Import('env')
module_env = env.Clone()
module_env.add_source_files(env.modules_sources, "*.cpp")
# Append CCFLAGS flags for both C and C++ code.
module_env.Append(CCFLAGS=['-O2'])
# If you need to, you can:
# - Append CFLAGS for C code only.
# - Append CXXFLAGS for C++ code only.
```

And finally, the configuration file for the module, this is a
Python script that must be named config.py:

godot/modules/summator/config.py
```python
# config.py
def can_build(env, platform):
    return True
def configure(env):
    pass
```

The module is asked if it's OK to build for the specific platform (in
this case, True means it will build for every platform).

And that's it. Hope it was not too complex! Your module should look like
this:

```
godot/modules/summator/config.py
godot/modules/summator/summator.h
godot/modules/summator/summator.cpp
godot/modules/summator/register_types.h
godot/modules/summator/register_types.cpp
godot/modules/summator/SCsub
```

You can then zip it and share the module with everyone else. When
building for every platform (instructions in the previous sections),
your module will be included.

## Using the module

You can now use your newly created module from any script:

```
var s = Summator.new()
s.add(10)
s.add(20)
s.add(30)
print(s.get_total())
s.reset()
```

The output will be 60.

See also

The previous Summator example is great for small, custom modules,
but what if you want to use a larger, external library? Refer to
Binding to external libraries for details about binding to
external libraries.

Warning

If your module is meant to be accessed from the running project
(not just from the editor), you must also recompile every export
template you plan to use, then specify the path to the custom
template in each export preset. Otherwise, you'll get errors when
running the project as the module isn't compiled in the export
template. See the Compiling pages
for more information.

## Compiling a module externally

Compiling a module involves moving the module's sources directly under the
engine's modules/ directory. While this is the most straightforward way to
compile a module, there are a couple of reasons as to why this might not be a
practical thing to do:

1. Having to manually copy modules sources every time you want to compile the
engine with or without the module, or taking additional steps needed to
manually disable a module during compilation with a build option similar to
module_summator_enabled=no. Creating symbolic links may also be a solution,
but you may additionally need to overcome OS restrictions like needing the
symbolic link privilege if doing this via script.
2. Depending on whether you have to work with the engine's source code, the
module files added directly to modules/ changes the working tree to the
point where using a VCS (like git) proves to be cumbersome as you need to
make sure that only the engine-related code is committed by filtering
changes.

So if you feel like the independent structure of custom modules is needed, lets
take our "summator" module and move it to the engine's parent directory:

```
mkdir ../modules
mv modules/summator ../modules
```

Compile the engine with our module by providing custom_modules build option
which accepts a comma-separated list of directory paths containing custom C++
modules, similar to the following:

```
scons custom_modules=../modules
```

The build system shall detect all modules under the ../modules directory
and compile them accordingly, including our "summator" module.

Warning

Any path passed to custom_modules will be converted to an absolute path
internally as a way to distinguish between custom and built-in modules. It
means that things like generating module documentation may rely on a
specific path structure on your machine.

See also

Introduction to the buildsystem - Custom modules build option.

## Customizing module types initialization

Modules can interact with other built-in engine classes during runtime and even
affect the way core types are initialized. So far, we've been using
register_summator_types as a way to bring in module classes to be available
within the engine.

A crude order of the engine setup can be summarized as a list of the following
type registration methods:

```cpp
preregister_module_types();
preregister_server_types();
register_core_singletons();
register_server_types();
register_scene_types();
EditorNode::register_editor_types();
register_platform_apis();
register_module_types();
initialize_physics();
initialize_navigation_server();
register_server_singletons();
register_driver_types();
ScriptServer::init_languages();
```

Our Summator class is initialized during the register_module_types()
call. Imagine that we need to satisfy some common module runtime dependency
(like singletons), or allow us to override existing engine method callbacks
before they can be assigned by the engine itself. In that case, we want to
ensure that our module classes are registered before any other built-in type.

This is where we can define an optional preregister_summator_types()
method which will be called before anything else during the
preregister_module_types() engine setup stage.

We now need to add this method to register_types header and source files:

godot/modules/summator/register_types.h
```cpp
#define MODULE_SUMMATOR_HAS_PREREGISTER
void preregister_summator_types();
void register_summator_types();
void unregister_summator_types();
```

Note

Unlike other register methods, we have to explicitly define
MODULE_SUMMATOR_HAS_PREREGISTER to let the build system know what
relevant method calls to include at compile time. The module's name
has to be converted to uppercase as well.

godot/modules/summator/register_types.cpp
```cpp
#include "register_types.h"
#include "core/object/class_db.h"
#include "summator.h"
void preregister_summator_types() {
    // Called before any other core types are registered.
    // Nothing to do here in this example.
}
void register_summator_types() {
    ClassDB::register_class();
}
void unregister_summator_types() {
   // Nothing to do here in this example.
}
```

## Writing custom documentation

Writing documentation may seem like a boring task, but it is highly recommended
to document your newly created module to make it easier for users to benefit
from it. Not to mention that the code you've written one year ago may become
indistinguishable from the code that was written by someone else, so be kind to
your future self!

There are several steps in order to setup custom docs for the module:

1. Make a new directory in the root of the module. The directory name can be
anything, but we'll be using the doc_classes name throughout this section.
2. Now, we need to edit config.py, add the following snippet:
def get_doc_path():
    return "doc_classes"

def get_doc_classes():
    return [
        "Summator",
    ]

The get_doc_path() function is used by the build system to determine
the location of the docs. In this case, they will be located in the
modules/summator/doc_classes directory. If you don't define this,
the doc path for your module will fall back to the main doc/classes
directory.

The get_doc_classes() method is necessary for the build system to
know which registered classes belong to the module. You need to list all of your
classes here. The classes that you don't list will end up in the
main doc/classes directory.

Tip

You can use Git to check if you have missed some of your classes by checking the
untracked files with git status. For example:

```gdscript
git status
```

Example output:

```gdscript
Untracked files:
    (use "git add ..." to include in what will be committed)
    doc/classes/MyClass2D.xml
    doc/classes/MyClass4D.xml
    doc/classes/MyClass5D.xml
    doc/classes/MyClass6D.xml
    ...
```

1. Now we can generate the documentation:

We can do this via running Godot's doctool i.e. godot --doctool ,
which will dump the engine API reference to the given  in XML format.

In our case we'll point it to the root of the cloned repository. You can point it
to an another folder, and just copy over the files that you need.

Run command:

```gdscript
bin/ --doctool .
```

Now if you go to the godot/modules/summator/doc_classes folder, you will see
that it contains a Summator.xml file, or any other classes, that you referenced
in your get_doc_classes function.

Edit the file(s) following the class reference primer [https://docs.godotengine.org/en/latest/engine_details/class_reference/index.html] and recompile the engine.

Once the compilation process is finished, the docs will become accessible within
the engine's built-in documentation system.

In order to keep documentation up-to-date, all you'll have to do is simply modify
one of the XML files and recompile the engine from now on.

If you change your module's API, you can also re-extract the docs, they will contain
the things that you previously added. Of course if you point it to your godot
folder, make sure you don't lose work by extracting older docs from an older engine build
on top of the newer ones.

Note that if you don't have write access rights to your supplied ,
you might encounter an error similar to the following:

```
ERROR: Can't write doc file: docs/doc/classes/@GDScript.xml
   At: editor/doc/doc_data.cpp:956
```

## Writing custom unit tests

It's possible to write self-contained unit tests as part of a C++ module. If you
are not familiar with the unit testing process in Godot yet, please refer to
Unit testing.

The procedure is the following:

1. Create a new directory named tests/ under your module's root:

```
cd modules/summator
mkdir tests
cd tests
```

1. Create a new test suite: test_summator.h. The header must be prefixed
with test_ so that the build system can collect it and include it as part
of the tests/test_main.cpp where the tests are run.
2. Write some test cases. Here's an example:

godot/modules/summator/tests/test_summator.h
```cpp
#pragma once
#include "tests/test_macros.h"
#include "modules/summator/summator.h"
namespace TestSummator {
TEST_CASE("[Modules][Summator] Adding numbers") {
    Ref s = memnew(Summator);
    CHECK(s->get_total() == 0);
    s->add(10);
    CHECK(s->get_total() == 10);
    s->add(20);
    CHECK(s->get_total() == 30);
    s->add(30);
    CHECK(s->get_total() == 60);
    s->reset();
    CHECK(s->get_total() == 0);
}
} // namespace TestSummator
```

1. Compile the engine with scons tests=yes, and run the tests with the
following command:

```
./bin/ --test --source-file="*test_summator*" --success
```

You should see the passing assertions now.

## Adding custom editor icons

Similarly to how you can write self-contained documentation within a module,
you can also create your own custom icons for classes to appear in the editor.

For the actual process of creating editor icons to be integrated within the engine,
please refer to Editor icons first.

Once you've created your icon(s), proceed with the following steps:

1. Make a new directory in the root of the module named icons. This is the
default path for the engine to look for module's editor icons.
2. Move your newly created svg icons (optimized or not) into that folder.
3. Recompile the engine and run the editor. Now the icon(s) will appear in
editor's interface where appropriate.

If you'd like to store your icons somewhere else within your module,
add the following code snippet to config.py to override the default path:

> def get_icons_path():
>     return "path/to/icons"

## Summing up

Remember to:

- Use GDCLASS macro for inheritance, so Godot can wrap it.
- Use _bind_methods to bind your functions to scripting, and to
allow them to work as callbacks for signals.
- Avoid multiple inheritance for classes exposed to Godot, as GDCLASS
doesn't support this. You can still use multiple inheritance in your own
classes as long as they're not exposed to Godot's scripting API.

But this is not all, depending what you do, you will be greeted with
some (hopefully positive) surprises.

- If you inherit from Node (or any derived node type, such as
Sprite2D), your new class will appear in the editor, in the inheritance
tree in the "Add Node" dialog.
- If you inherit from Resource, it will appear in the resource
list, and all the exposed properties can be serialized when
saved/loaded.
- By this same logic, you can extend the Editor and almost any area of
the engine.
# Vendor Runtime Module

A Vendor Runtime Module is a Godot module
which is only applicable at runtime in a running project.
It is created like a regular custom C++ module, but is
packaged using an editor plugin to make the functionality
it provides easily accessible and usable within a stock Godot project.

## What for?

Vendor runtime modules provide developers with access to vendor-specific optimizations, features,
and/or platforms for their running projects.

This provides benefits to vendors who are able to expose their technologies to all developers,
and improve and refine them in a rapid, iterative, and frictionless manner.
This also provides benefits to developers and users who are able to access and use a diverse range of vendor
technologies to improve their games.

## Creating a vendor runtime module

### Generating export templates

Make sure to follow the instructions for creating a custom C++ module.

Since this is a runtime module whose functionality is meant to only be accessed from the running project, you must
generate an export template for every platform you plan to support.
See the Compiling pages for more information.

### Creating the wrapper editor plugin

Once the export templates are generated, you must create an editor plugin to package them and make them easily
accessible to end users via the Godot Asset Store [https://store.godotengine.org/].

Follow these instructions to start creating the plugin. Your base plugin script should look like the following:

```gdscript
@tool
extends EditorPlugin
func _enter_tree():
    # Initialization of the plugin goes here.
    pass
func _exit_tree():
    # Clean-up of the plugin goes here.
    pass
```

The next step is to define and instantiate an EditorExportPlugin instance.
The EditorExportPlugin instance is used to hook into the export flow and
replace the default export templates with the ones generated from the vendor runtime module.

Using our base editor plugin template code above, an example implementation looks like this:

```gdscript
@tool
extends EditorPlugin
# A class member to hold the editor export plugin during its lifecycle.
var export_plugin: VRMExportPlugin
func _enter_tree():
    # Initialization of the plugin goes here.
    export_plugin = VRMExportPlugin.new()
    add_export_plugin(export_plugin)
func _exit_tree():
    # Clean-up of the plugin goes here.
    remove_export_plugin(export_plugin)
    export_plugin = null
class VRMExportPlugin extends EditorExportPlugin:
    var _path_to_debug_export_template = ""
    var _path_to_release_export_template = ""
    # Return true for all supported platforms.
    func _supports_platform(platform):
        return platform is EditorExportPlatformAndroid
    # Overrides the default export templates.
    func _get_export_options_overrides(platform):
        var overrides = {}
        if not _supports_platform(platform):
            return overrides
        # Overrides Android export preset's "custom_template" options.
        overrides["custom_template/debug"] = _path_to_debug_export_template
        overrides["custom_template/release"] = _path_to_release_export_template
        return overrides
    # Optional: specify additional export preset options to customize the export template.
    func _get_export_options(platform):
        pass
    func _get_name():
        return "VRM Plugin"
```

Tip

This section covers the basics to wrap and expose a vendor runtime module via an editor plugin, but
editor plugins have a lot more functionality that can be used to customize the editor further.
Feel free to explore and leverage those functionalities to improve the
user experience for your vendor runtime module.
# Custom Godot servers

## Introduction

Godot implements multi-threading as servers. Servers are daemons which
manage data, process it, and push the result. Servers implement the
mediator pattern which interprets resource ID and process data for the
engine and other modules. In addition, the server claims ownership for
its RID allocations.

This guide assumes the reader knows how to create C++ modules and Godot
data types. If not, refer to Custom modules in C++.

### References

- Why does Godot use servers and RIDs? [https://godotengine.org/article/why-does-godot-use-servers-and-rids]
- Singleton pattern [https://en.wikipedia.org/wiki/Singleton_pattern]
- Mediator pattern [https://en.wikipedia.org/wiki/Mediator_pattern]

## What for?

- Adding artificial intelligence.
- Adding custom asynchronous threads.
- Adding support for a new input device.
- Adding writing threads.
- Adding a custom VoIP protocol.
- And more...

## Creating a Godot server

At minimum, a server must have a static instance, a sleep timer, a thread loop,
an initialization state and a cleanup procedure.

hilbert_hotel.h
```cpp
#pragma once
#include "core/object/object.h"
#include "core/os/thread.h"
#include "core/os/mutex.h"
#include "core/templates/list.h"
#include "core/templates/rid.h"
#include "core/templates/set.h"
#include "core/variant/variant.h"
class HilbertHotel : public Object {
    GDCLASS(HilbertHotel, Object);
    static HilbertHotel *singleton;
    static void thread_func(void *p_udata);
private:
    bool thread_exited;
    mutable bool exit_thread;
    Thread *thread;
    Mutex *mutex;
public:
    static HilbertHotel *get_singleton();
    Error init();
    void lock();
    void unlock();
    void finish();
protected:
    static void _bind_methods();
private:
    uint64_t counter;
    RID_Owner bus_owner;
    // https://github.com/godotengine/godot/blob/master/core/templates/rid.h
    Set buses;
    void _emit_occupy_room(uint64_t room, RID rid);
public:
    RID create_bus();
    Variant get_bus_info(RID id);
    bool empty();
    bool delete_bus(RID id);
    void clear();
    void register_rooms();
    HilbertHotel();
};
```

hilbert_hotel.cpp
```cpp
#include "hilbert_hotel.h"
#include "core/variant/dictionary.h"
#include "core/os/os.h"
#include "prime_225.h"
void HilbertHotel::thread_func(void *p_udata) {
    HilbertHotel *ac = (HilbertHotel *) p_udata;
    uint64_t msdelay = 1000;
    while (!ac->exit_thread) {
        if (!ac->empty()) {
            ac->lock();
            ac->register_rooms();
            ac->unlock();
        }
        OS::get_singleton()->delay_usec(msdelay * 1000);
    }
}
Error HilbertHotel::init() {
    thread_exited = false;
    counter = 0;
    mutex = Mutex::create();
    thread = Thread::create(HilbertHotel::thread_func, this);
    return OK;
}
HilbertHotel *HilbertHotel::singleton = NULL;
HilbertHotel *HilbertHotel::get_singleton() {
    return singleton;
}
void HilbertHotel::register_rooms() {
    for (Set::Element *e = buses.front(); e; e = e->next()) {
        auto bus = bus_owner.getornull(e->get());
        if (bus) {
            uint64_t room = bus->next_room();
            _emit_occupy_room(room, bus->get_self());
        }
    }
}
void HilbertHotel::unlock() {
    if (!thread || !mutex) {
        return;
    }
    mutex->unlock();
}
void HilbertHotel::lock() {
    if (!thread || !mutex) {
        return;
    }
    mutex->lock();
}
void HilbertHotel::_emit_occupy_room(uint64_t room, RID rid) {
    _HilbertHotel::get_singleton()->_occupy_room(room, rid);
}
Variant HilbertHotel::get_bus_info(RID id) {
    InfiniteBus *bus = bus_owner.getornull(id);
    if (bus) {
        Dictionary d;
        d["prime"] = bus->get_bus_num();
        d["current_room"] = bus->get_current_room();
        return d;
    }
    return Variant();
}
void HilbertHotel::finish() {
    if (!thread) {
        return;
    }
    exit_thread = true;
    Thread::wait_to_finish(thread);
    memdelete(thread);
    if (mutex) {
        memdelete(mutex);
    }
    thread = NULL;
}
RID HilbertHotel::create_bus() {
    lock();
    InfiniteBus *ptr = memnew(InfiniteBus(PRIME[counter++]));
    RID ret = bus_owner.make_rid(ptr);
    ptr->set_self(ret);
    buses.insert(ret);
    unlock();
    return ret;
}
// https://github.com/godotengine/godot/blob/master/core/templates/rid.h
bool HilbertHotel::delete_bus(RID id) {
    if (bus_owner.owns(id)) {
        lock();
        InfiniteBus *b = bus_owner.get(id);
        bus_owner.free(id);
        buses.erase(id);
        memdelete(b);
        unlock();
        return true;
    }
    return false;
}
void HilbertHotel::clear() {
    for (Set::Element *e = buses.front(); e; e = e->next()) {
        delete_bus(e->get());
    }
}
bool HilbertHotel::empty() {
    return buses.size() <= 0;
}
void HilbertHotel::_bind_methods() {
}
HilbertHotel::HilbertHotel() {
    singleton = this;
}
```

prime_255.h
```cpp
const uint64_t PRIME[225] = {
        2,3,5,7,11,13,17,19,23,
        29,31,37,41,43,47,53,59,61,
        67,71,73,79,83,89,97,101,103,
        107,109,113,127,131,137,139,149,151,
        157,163,167,173,179,181,191,193,197,
        199,211,223,227,229,233,239,241,251,
        257,263,269,271,277,281,283,293,307,
        311,313,317,331,337,347,349,353,359,
        367,373,379,383,389,397,401,409,419,
        421,431,433,439,443,449,457,461,463,
        467,479,487,491,499,503,509,521,523,
        541,547,557,563,569,571,577,587,593,
        599,601,607,613,617,619,631,641,643,
        647,653,659,661,673,677,683,691,701,
        709,719,727,733,739,743,751,757,761,
        769,773,787,797,809,811,821,823,827,
        829,839,853,857,859,863,877,881,883,
        887,907,911,919,929,937,941,947,953,
        967,971,977,983,991,997,1009,1013,1019,
        1021,1031,1033,1039,1049,1051,1061,1063,1069,
        1087,1091,1093,1097,1103,1109,1117,1123,1129,
        1151,1153,1163,1171,1181,1187,1193,1201,1213,
        1217,1223,1229,1231,1237,1249,1259,1277,1279,
        1283,1289,1291,1297,1301,1303,1307,1319,1321,
        1327,1361,1367,1373,1381,1399,1409,1423,1427
};
```

## Custom managed resource data

Godot servers implement a mediator pattern. All data types inherit RID_Data.
RID_Owner owns the object when make_rid is called. During debug mode only,
RID_Owner maintains a list of RIDs. In practice, RIDs are similar to writing
object-oriented C code.

infinite_bus.h
```cpp
class InfiniteBus : public RID_Data {
    RID self;
private:
    uint64_t prime_num;
    uint64_t num;
public:
    uint64_t next_room() {
        return prime_num * num++;
    }
    uint64_t get_bus_num() const {
        return prime_num;
    }
    uint64_t get_current_room() const {
        return prime_num * num;
    }
    _FORCE_INLINE_ void set_self(const RID &p_self) {
        self = p_self;
    }
    _FORCE_INLINE_ RID get_self() const {
        return self;
    }
    InfiniteBus(uint64_t prime) : prime_num(prime), num(1) {};
    ~InfiniteBus() {};
}
```

### References

- RID
- core/templates/rid.h [https://github.com/godotengine/godot/blob/master/core/templates/rid.h]

## Registering the class in GDScript

Servers are allocated in register_types.cpp. The constructor sets the static
instance and init() creates the managed thread; unregister_types.cpp
cleans up the server.

Since a Godot server class creates an instance and binds it to a static singleton,
binding the class might not reference the correct instance. Therefore, a dummy
class must be created to reference the proper Godot server.

In register_server_types(), Engine::get_singleton()->add_singleton
is used to register the dummy class in GDScript.

register_types.h
```cpp
/* Yes, the word in the middle must be the same as the module folder name */
void register_hilbert_hotel_types();
void unregister_hilbert_hotel_types();
```

register_types.cpp
```cpp
#include "register_types.h"
#include "core/object/class_db.h"
#include "core/config/engine.h"
#include "hilbert_hotel.h"
static HilbertHotel *hilbert_hotel = NULL;
static _HilbertHotel *_hilbert_hotel = NULL;
void register_hilbert_hotel_types() {
    hilbert_hotel = memnew(HilbertHotel);
    hilbert_hotel->init();
    _hilbert_hotel = memnew(_HilbertHotel);
    ClassDB::register_class<_HilbertHotel>();
    Engine::get_singleton()->add_singleton(Engine::Singleton("HilbertHotel", _HilbertHotel::get_singleton()));
}
void unregister_hilbert_hotel_types() {
    if (hilbert_hotel) {
        hilbert_hotel->finish();
        memdelete(hilbert_hotel);
    }
    if (_hilbert_hotel) {
        memdelete(_hilbert_hotel);
    }
}
```

- servers/register_server_types.cpp [https://github.com/godotengine/godot/blob/master/servers/register_server_types.cpp]

### Bind methods

The dummy class binds singleton methods to GDScript. In most cases, the dummy class methods wraps around.

```cpp
Variant _HilbertHotel::get_bus_info(RID id) {
    return HilbertHotel::get_singleton()->get_bus_info(id);
}
```

Binding Signals

It is possible to emit signals to GDScript by calling the GDScript dummy object.

```cpp
void HilbertHotel::_emit_occupy_room(uint64_t room, RID rid) {
    _HilbertHotel::get_singleton()->_occupy_room(room, rid);
}
```

```cpp
class _HilbertHotel : public Object {
    GDCLASS(_HilbertHotel, Object);
    friend class HilbertHotel;
    static _HilbertHotel *singleton;
protected:
    static void _bind_methods();
private:
    void _occupy_room(int room_number, RID bus);
public:
    RID create_bus();
    void connect_signals();
    bool delete_bus(RID id);
    static _HilbertHotel *get_singleton();
    Variant get_bus_info(RID id);
    _HilbertHotel();
    ~_HilbertHotel();
};
#endif
```

```cpp
_HilbertHotel *_HilbertHotel::singleton = NULL;
_HilbertHotel *_HilbertHotel::get_singleton() { return singleton; }
RID _HilbertHotel::create_bus() {
    return HilbertHotel::get_singleton()->create_bus();
}
bool _HilbertHotel::delete_bus(RID rid) {
    return HilbertHotel::get_singleton()->delete_bus(rid);
}
void _HilbertHotel::_occupy_room(int room_number, RID bus) {
    emit_signal("occupy_room", room_number, bus);
}
Variant _HilbertHotel::get_bus_info(RID id) {
    return HilbertHotel::get_singleton()->get_bus_info(id);
}
void _HilbertHotel::_bind_methods() {
    ClassDB::bind_method(D_METHOD("get_bus_info", "r_id"), &_HilbertHotel::get_bus_info);
    ClassDB::bind_method(D_METHOD("create_bus"), &_HilbertHotel::create_bus);
    ClassDB::bind_method(D_METHOD("delete_bus"), &_HilbertHotel::delete_bus);
    ADD_SIGNAL(MethodInfo("occupy_room", PropertyInfo(Variant::INT, "room_number"), PropertyInfo(Variant::_RID, "r_id")));
}
void _HilbertHotel::connect_signals() {
    HilbertHotel::get_singleton()->connect("occupy_room", _HilbertHotel::get_singleton(), "_occupy_room");
}
_HilbertHotel::_HilbertHotel() {
    singleton = this;
}
_HilbertHotel::~_HilbertHotel() {
}
```

## MessageQueue

In order to send commands into SceneTree, MessageQueue is a thread-safe buffer
to queue set and call methods for other threads. To queue a command, obtain
the target object RID and use either push_call, push_set, or push_notification
to execute the desired behavior. The queue will be flushed whenever either
SceneTree::idle or SceneTree::iteration is executed.

### References:

- core/object/message_queue.cpp [https://github.com/godotengine/godot/blob/master/core/object/message_queue.cpp]

## Summing it up

Here is the GDScript sample code:

```gdscript
extends Node
func _ready():
    print("Start debugging")
    HilbertHotel.occupy_room.connect(_print_occupy_room)
    var rid = HilbertHotel.create_bus()
    OS.delay_msec(2000)
    HilbertHotel.create_bus()
    OS.delay_msec(2000)
    HilbertHotel.create_bus()
    OS.delay_msec(2000)
    print(HilbertHotel.get_bus_info(rid))
    HilbertHotel.delete_bus(rid)
    print("Ready done")
func _print_occupy_room(room_number, r_id):
    print("Room number: "  + str(room_number) + ", RID: " + str(r_id))
    print(HilbertHotel.get_bus_info(r_id))
```

### Notes

- The actual Hilbert Hotel [https://en.wikipedia.org/wiki/Hilbert%27s_paradox_of_the_Grand_Hotel] is impossible.
- Connecting signal example code is pretty hacky.
# Custom resource format loaders

## Introduction

ResourceFormatLoader is a factory interface for loading file assets.
Resources are primary containers. When load is called on the same file
path again, the previous loaded Resource will be referenced. Naturally,
loaded resources must be stateless.

This guide assumes the reader knows how to create C++ modules and Godot
data types. If not, refer to this guide: Custom modules in C++

### References

- ResourceLoader
- core/io/resource_loader.cpp [https://github.com/godotengine/godot/blob/master/core/io/resource_loader.cpp]

## What for?

- Adding new support for many file formats
- Audio formats
- Video formats
- Machine learning models

## What not?

- Raster images

ImageFormatLoader should be used to load images.

### References

- core/io/image_loader.h [https://github.com/godotengine/godot/blob/master/core/io/image_loader.h]

## Creating a ResourceFormatLoader

Each file format consist of a data container and a ResourceFormatLoader.

ResourceFormatLoaders are classes which return all the
necessary metadata for supporting new extensions in Godot. The
class must return the format name and the extension string.

In addition, ResourceFormatLoaders must convert file paths into
resources with the load function. To load a resource, load must
read and handle data serialization.

resource_loader_json.h
```cpp
#pragma once
#include "core/io/resource_loader.h"
class ResourceFormatLoaderJson : public ResourceFormatLoader {
    GDCLASS(ResourceFormatLoaderJson, ResourceFormatLoader);
public:
    virtual RES load(const String &p_path, const String &p_original_path, Error *r_error = NULL);
    virtual void get_recognized_extensions(List *r_extensions) const;
    virtual bool handles_type(const String &p_type) const;
    virtual String get_resource_type(const String &p_path) const;
};
```

resource_loader_json.cpp
```cpp
#include "resource_loader_json.h"
#include "resource_json.h"
RES ResourceFormatLoaderJson::load(const String &p_path, const String &p_original_path, Error *r_error) {
Ref json = memnew(JsonResource);
    if (r_error) {
        *r_error = OK;
    }
    Error err = json->load_file(p_path);
    return json;
}
void ResourceFormatLoaderJson::get_recognized_extensions(List *r_extensions) const {
    if (!r_extensions->find("json")) {
        r_extensions->push_back("json");
    }
}
String ResourceFormatLoaderJson::get_resource_type(const String &p_path) const {
    return "Resource";
}
bool ResourceFormatLoaderJson::handles_type(const String &p_type) const {
    return ClassDB::is_parent_class(p_type, "Resource");
}
```

## Creating a ResourceFormatSaver

If you'd like to be able to edit and save a resource, you can implement a
ResourceFormatSaver:

resource_saver_json.h
```cpp
#pragma once
#include "core/io/resource_saver.h"
class ResourceFormatSaverJson : public ResourceFormatSaver {
    GDCLASS(ResourceFormatSaverJson, ResourceFormatSaver);
public:
    virtual Error save(const String &p_path, const RES &p_resource, uint32_t p_flags = 0);
    virtual bool recognize(const RES &p_resource) const;
    virtual void get_recognized_extensions(const RES &p_resource, List *r_extensions) const;
};
```

resource_saver_json.cpp
```cpp
#include "resource_saver_json.h"
#include "resource_json.h"
#include "scene/resources/resource_format_text.h"
Error ResourceFormatSaverJson::save(const String &p_path, const RES &p_resource, uint32_t p_flags) {
    Ref json = memnew(JsonResource);
    Error error = json->save_file(p_path, p_resource);
    return error;
}
bool ResourceFormatSaverJson::recognize(const RES &p_resource) const {
    return Object::cast_to(*p_resource) != NULL;
}
void ResourceFormatSaverJson::get_recognized_extensions(const RES &p_resource, List *r_extensions) const {
    if (Object::cast_to(*p_resource)) {
        r_extensions->push_back("json");
    }
}
```

## Creating custom data types

Godot may not have a proper substitute within its Core types
or managed resources. Godot needs a new registered data type to
understand additional binary formats such as machine learning models.

Here is an example of creating a custom datatype:

resource_json.h
```cpp
#pragma once
#include "core/io/json.h"
#include "core/variant_parser.h"
class JsonResource : public Resource {
    GDCLASS(JsonResource, Resource);
protected:
    static void _bind_methods() {
        ClassDB::bind_method(D_METHOD("set_dict", "dict"), &JsonResource::set_dict);
        ClassDB::bind_method(D_METHOD("get_dict"), &JsonResource::get_dict);
        ADD_PROPERTY(PropertyInfo(Variant::DICTIONARY, "content"), "set_dict", "get_dict");
    }
private:
    Dictionary content;
public:
    Error load_file(const String &p_path);
    Error save_file(const String &p_path, const RES &p_resource);
    void set_dict(const Dictionary &p_dict);
    Dictionary get_dict();
};
```

resource_json.cpp
```cpp
#include "resource_json.h"
Error JsonResource::load_file(const String &p_path) {
    Error error;
    FileAccess *file = FileAccess::open(p_path, FileAccess::READ, &error);
    if (error != OK) {
        if (file) {
            file->close();
        }
        return error;
    }
    String json_string = String("");
    while (!file->eof_reached()) {
        json_string += file->get_line();
    }
    file->close();
    String error_string;
    int error_line;
    JSON json;
    Variant result;
    error = json.parse(json_string, result, error_string, error_line);
    if (error != OK) {
        file->close();
        return error;
    }
    content = Dictionary(result);
    return OK;
}
Error JsonResource::save_file(const String &p_path, const RES &p_resource) {
    Error error;
    FileAccess *file = FileAccess::open(p_path, FileAccess::WRITE, &error);
    if (error != OK) {
        if (file) {
            file->close();
        }
        return error;
    }
    Ref json_ref = p_resource.get_ref_ptr();
    JSON json;
    file->store_string(json.print(json_ref->get_dict(), "    "));
    file->close();
    return OK;
}
void JsonResource::set_dict(const Dictionary &p_dict) {
    content = p_dict;
}
Dictionary JsonResource::get_dict() {
    return content;
}
```

### Considerations

Some libraries may not define certain common routines such as IO handling.
Therefore, Godot call translations are required.

For example, here is the code for translating FileAccess
calls into std::istream.

```cpp
#include "core/io/file_access.h"
#include 
#include 
class GodotFileInStreamBuf : public std::streambuf {
public:
    GodotFileInStreamBuf(FileAccess *fa) {
        _file = fa;
    }
    int underflow() {
        if (_file->eof_reached()) {
            return EOF;
        } else {
            size_t pos = _file->get_position();
            uint8_t ret = _file->get_8();
            _file->seek(pos); // Required since get_8() advances the read head.
            return ret;
        }
    }
    int uflow() {
        return _file->eof_reached() ? EOF : _file->get_8();
    }
private:
    FileAccess *_file;
};
```

### References

- istream [https://cplusplus.com/reference/istream/istream/]
- streambuf [https://cplusplus.com/reference/streambuf/streambuf/?kw=streambuf]
- core/io/file_access.h [https://github.com/godotengine/godot/blob/master/core/io/file_access.h]

## Registering the new file format

Godot registers ResourcesFormatLoader with a ResourceLoader
handler. The handler selects the proper loader automatically
when load is called.

register_types.h
```cpp
void register_json_types();
void unregister_json_types();
```

register_types.cpp
```cpp
#include "register_types.h"
#include "core/class_db.h"
#include "resource_loader_json.h"
#include "resource_saver_json.h"
#include "resource_json.h"
static Ref json_loader;
static Ref json_saver;
void register_json_types() {
    ClassDB::register_class();
    json_loader.instantiate();
    ResourceLoader::add_resource_format_loader(json_loader);
    json_saver.instantiate();
    ResourceSaver::add_resource_format_saver(json_saver);
}
void unregister_json_types() {
    ResourceLoader::remove_resource_format_loader(json_loader);
    json_loader.unref();
    ResourceSaver::remove_resource_format_saver(json_saver);
    json_saver.unref();
}
```

### References

- core/io/resource_loader.cpp [https://github.com/godotengine/godot/blob/master/core/io/resource_loader.cpp]

## Loading it on GDScript

Save a file called demo.json with the following contents and place it in the
project's root folder:

```javascript
{
  "savefilename": "demo.json",
  "demo": [
    "welcome",
    "to",
    "godot",
    "resource",
    "loaders"
  ]
}
```

Then attach the following script to any node:

```gdscript
extends Node
@onready var json_resource = load("res://demo.json")
func _ready():
    print(json_resource.get_dict())
```
# Custom AudioStreams

## Introduction

AudioStream is the base class of all audio emitting objects.
AudioStreamPlayer binds onto an AudioStream to emit PCM data
into an AudioServer which manages audio drivers.

All audio resources require two audio based classes: AudioStream
and AudioStreamPlayback. As a data container, AudioStream contains
the resource and exposes itself to GDScript. AudioStream references
its own internal custom AudioStreamPlayback which translates
AudioStream into PCM data.

This guide assumes the reader knows how to create C++ modules. If not, refer to this guide
Custom modules in C++.

### References:

- servers/audio/audio_stream.h [https://github.com/godotengine/godot/blob/master/servers/audio/audio_stream.h]
- scene/audio/audio_stream_player.cpp [https://github.com/godotengine/godot/blob/master/scene/audio/audio_stream_player.cpp]

## What for?

- Binding external libraries (like Wwise, FMOD, etc).
- Adding custom audio queues
- Adding support for more audio formats

## Create an AudioStream

An AudioStream consists of three components: data container, stream name,
and an AudioStreamPlayback friend class generator. Audio data can be
loaded in a number of ways such as with an internal counter for a tone generator,
internal/external buffer, or a file reference.

Some AudioStreams need to be stateless such as objects loaded from
ResourceLoader. ResourceLoader loads once and references the same
object regardless how many times load is called on a specific resource.
Therefore, playback state must be self-contained in AudioStreamPlayback.

audiostream_mytone.h
```cpp
#include "core/reference.h"
#include "core/resource.h"
#include "servers/audio/audio_stream.h"
class AudioStreamMyTone : public AudioStream {
    GDCLASS(AudioStreamMyTone, AudioStream)
private:
    friend class AudioStreamPlaybackMyTone;
    uint64_t pos;
    int mix_rate;
    bool stereo;
    int hz;
public:
    void reset();
    void set_position(uint64_t pos);
    virtual Ref instance_playback();
    virtual String get_stream_name() const;
    void gen_tone(int16_t *pcm_buf, int size);
    virtual float get_length() const { return 0; } // if supported, otherwise return 0
    AudioStreamMyTone();
protected:
    static void _bind_methods();
};
```

audiostream_mytone.cpp
```cpp
#include "audiostream_mytone.h"
AudioStreamMyTone::AudioStreamMyTone()
        : mix_rate(44100), stereo(false), hz(639) {
}
Ref AudioStreamMyTone::instance_playback() {
    Ref talking_tree;
    talking_tree.instantiate();
    talking_tree->base = Ref(this);
    return talking_tree;
}
String AudioStreamMyTone::get_stream_name() const {
    return "MyTone";
}
void AudioStreamMyTone::reset() {
    set_position(0);
}
void AudioStreamMyTone::set_position(uint64_t p) {
    pos = p;
}
void AudioStreamMyTone::gen_tone(int16_t *pcm_buf, int size) {
    for (int i = 0; i < size; i++) {
        pcm_buf[i] = 32767.0 * sin(2.0 * Math_PI * double(pos + i) / (double(mix_rate) / double(hz)));
    }
    pos += size;
}
void AudioStreamMyTone::_bind_methods() {
    ClassDB::bind_method(D_METHOD("reset"), &AudioStreamMyTone::reset);
    ClassDB::bind_method(D_METHOD("get_stream_name"), &AudioStreamMyTone::get_stream_name);
}
```

### References:

- servers/audio/audio_stream.h [https://github.com/godotengine/godot/blob/master/servers/audio/audio_stream.h]

## Create an AudioStreamPlayback

AudioStreamPlayer uses mix callback to obtain PCM data. The callback must match sample rate and fill the buffer.

Since AudioStreamPlayback is controlled by the audio thread, i/o and dynamic memory allocation are forbidden.

audiostreamplayer_mytone.h
```cpp
#include "core/reference.h"
#include "core/resource.h"
#include "servers/audio/audio_stream.h"
class AudioStreamPlaybackMyTone : public AudioStreamPlayback {
    GDCLASS(AudioStreamPlaybackMyTone, AudioStreamPlayback)
    friend class AudioStreamMyTone;
private:
    enum {
        PCM_BUFFER_SIZE = 4096
    };
    enum {
        MIX_FRAC_BITS = 13,
        MIX_FRAC_LEN = (1 << MIX_FRAC_BITS),
        MIX_FRAC_MASK = MIX_FRAC_LEN - 1,
    };
    void *pcm_buffer;
    Ref base;
    bool active;
public:
    virtual void start(float p_from_pos = 0.0);
    virtual void stop();
    virtual bool is_playing() const;
    virtual int get_loop_count() const; // times it looped
    virtual float get_playback_position() const;
    virtual void seek(float p_time);
    virtual void mix(AudioFrame *p_buffer, float p_rate_scale, int p_frames);
    virtual float get_length() const; // if supported, otherwise return 0
    AudioStreamPlaybackMyTone();
    ~AudioStreamPlaybackMyTone();
};
```

audiostreamplayer_mytone.cpp
```cpp
#include "audiostreamplayer_mytone.h"
#include "core/math/math_funcs.h"
#include "core/print_string.h"
AudioStreamPlaybackMyTone::AudioStreamPlaybackMyTone()
        : active(false) {
    AudioServer::get_singleton()->lock();
    pcm_buffer = AudioServer::get_singleton()->audio_data_alloc(PCM_BUFFER_SIZE);
    zeromem(pcm_buffer, PCM_BUFFER_SIZE);
    AudioServer::get_singleton()->unlock();
}
AudioStreamPlaybackMyTone::~AudioStreamPlaybackMyTone() {
    if(pcm_buffer) {
        AudioServer::get_singleton()->audio_data_free(pcm_buffer);
        pcm_buffer = NULL;
    }
}
void AudioStreamPlaybackMyTone::stop() {
    active = false;
    base->reset();
}
void AudioStreamPlaybackMyTone::start(float p_from_pos) {
    seek(p_from_pos);
    active = true;
}
void AudioStreamPlaybackMyTone::seek(float p_time) {
    float max = get_length();
    if (p_time < 0) {
            p_time = 0;
    }
    base->set_position(uint64_t(p_time * base->mix_rate) << MIX_FRAC_BITS);
}
void AudioStreamPlaybackMyTone::mix(AudioFrame *p_buffer, float p_rate, int p_frames) {
    ERR_FAIL_COND(!active);
    if (!active) {
            return;
    }
    zeromem(pcm_buffer, PCM_BUFFER_SIZE);
    int16_t *buf = (int16_t *)pcm_buffer;
    base->gen_tone(buf, p_frames);
    for(int i = 0; i < p_frames; i++) {
        float sample = float(buf[i]) / 32767.0;
        p_buffer[i] = AudioFrame(sample, sample);
    }
}
int AudioStreamPlaybackMyTone::get_loop_count() const {
    return 0;
}
float AudioStreamPlaybackMyTone::get_playback_position() const {
    return 0.0;
}
float AudioStreamPlaybackMyTone::get_length() const {
    return 0.0;
}
bool AudioStreamPlaybackMyTone::is_playing() const {
    return active;
}
```

### Resampling

Godot's AudioServer currently uses 44100 Hz sample rate. When other sample rates are
needed such as 48000, either provide one or use AudioStreamPlaybackResampled.
Godot provides cubic interpolation for audio resampling.

Instead of overloading mix, AudioStreamPlaybackResampled uses _mix_internal to
query AudioFrames and get_stream_sampling_rate to query current mix rate.

mytone_audiostream_resampled.h
```cpp
#include "core/reference.h"
#include "core/resource.h"
#include "servers/audio/audio_stream.h"
class AudioStreamMyToneResampled;
class AudioStreamPlaybackResampledMyTone : public AudioStreamPlaybackResampled {
    GDCLASS(AudioStreamPlaybackResampledMyTone, AudioStreamPlaybackResampled)
    friend class AudioStreamMyToneResampled;
private:
    enum {
        PCM_BUFFER_SIZE = 4096
    };
    enum {
        MIX_FRAC_BITS = 13,
        MIX_FRAC_LEN = (1 << MIX_FRAC_BITS),
        MIX_FRAC_MASK = MIX_FRAC_LEN - 1,
    };
    void *pcm_buffer;
    Ref base;
    bool active;
protected:
    virtual void _mix_internal(AudioFrame *p_buffer, int p_frames);
public:
    virtual void start(float p_from_pos = 0.0);
    virtual void stop();
    virtual bool is_playing() const;
    virtual int get_loop_count() const; // times it looped
    virtual float get_playback_position() const;
    virtual void seek(float p_time);
    virtual float get_length() const; // if supported, otherwise return 0
    virtual float get_stream_sampling_rate();
    AudioStreamPlaybackResampledMyTone();
    ~AudioStreamPlaybackResampledMyTone();
};
```

mytone_audiostream_resampled.cpp
```cpp
#include "mytone_audiostream_resampled.h"
#include "core/math/math_funcs.h"
#include "core/print_string.h"
AudioStreamPlaybackResampledMyTone::AudioStreamPlaybackResampledMyTone()
        : active(false) {
    AudioServer::get_singleton()->lock();
    pcm_buffer = AudioServer::get_singleton()->audio_data_alloc(PCM_BUFFER_SIZE);
    zeromem(pcm_buffer, PCM_BUFFER_SIZE);
    AudioServer::get_singleton()->unlock();
}
AudioStreamPlaybackResampledMyTone::~AudioStreamPlaybackResampledMyTone() {
    if (pcm_buffer) {
        AudioServer::get_singleton()->audio_data_free(pcm_buffer);
        pcm_buffer = NULL;
    }
}
void AudioStreamPlaybackResampledMyTone::stop() {
    active = false;
    base->reset();
}
void AudioStreamPlaybackResampledMyTone::start(float p_from_pos) {
    seek(p_from_pos);
    active = true;
}
void AudioStreamPlaybackResampledMyTone::seek(float p_time) {
    float max = get_length();
    if (p_time < 0) {
            p_time = 0;
    }
    base->set_position(uint64_t(p_time * base->mix_rate) << MIX_FRAC_BITS);
}
void AudioStreamPlaybackResampledMyTone::_mix_internal(AudioFrame *p_buffer, int p_frames) {
    ERR_FAIL_COND(!active);
    if (!active) {
        return;
    }
    zeromem(pcm_buffer, PCM_BUFFER_SIZE);
    int16_t *buf = (int16_t *)pcm_buffer;
    base->gen_tone(buf, p_frames);
    for(int i = 0;  i < p_frames; i++) {
        float sample = float(buf[i]) / 32767.0;
            p_buffer[i] = AudioFrame(sample, sample);
    }
}
float AudioStreamPlaybackResampledMyTone::get_stream_sampling_rate() {
    return float(base->mix_rate);
}
int AudioStreamPlaybackResampledMyTone::get_loop_count() const {
    return 0;
}
float AudioStreamPlaybackResampledMyTone::get_playback_position() const {
    return 0.0;
}
float AudioStreamPlaybackResampledMyTone::get_length() const {
    return 0.0;
}
bool AudioStreamPlaybackResampledMyTone::is_playing() const {
    return active;
}
```

### References:

- core/math/audio_frame.h [https://github.com/godotengine/godot/blob/master/core/math/audio_frame.h]
- servers/audio/audio_stream.h [https://github.com/godotengine/godot/blob/master/servers/audio/audio_stream.h]
- scene/audio/audio_stream_player.cpp [https://github.com/godotengine/godot/blob/master/scene/audio/audio_stream_player.cpp]
# Custom platform ports

Similar to Custom modules in C++, Godot's multi-platform architecture
is designed in a way that allows creating platform ports without modifying any
existing source code.

An example of a custom platform port distributed independently from the engine
is FRT [https://github.com/efornara/frt], which targets single-board
computers. Note that this platform port currently targets Godot 3.x; therefore,
it does not use the DisplayServer abstraction that is new in Godot 4.

Some reasons to create custom platform ports might be:

- You want to port your game to consoles
(see also the Godot website on console support [https://godotengine.org/consoles/]),
but wish to write the platform layer yourself. This is a long and arduous process, as it
requires signing NDAs with console manufacturers, but it allows you to have
full control over the console porting process.
- You want to port Godot to an exotic platform that isn't currently supported.

If you have questions about creating a custom platform port, feel free to ask in
the #platforms channel of the
Godot Contributors Chat [https://chat.godotengine.org/channel/platforms].

Note

Godot is a modern engine with modern requirements. Even if you only
intend to run simple 2D projects on the target platform, it still requires
an amount of memory that makes it unviable to run on most retro consoles.
For reference, in Godot 4, an empty project with nothing visible requires
about 100 MB of RAM to run on Linux (50 MB in headless mode).

If you want to run Godot on heavily memory-constrained platforms, older
Godot versions have lower memory requirements. The porting process is
similar, with the exception of DisplayServer not being split
from the OS singleton.

## Official platform ports

The official platform ports can be used as a reference when creating a custom platform port:

- Windows [https://github.com/godotengine/godot/tree/master/platform/windows]
- macOS [https://github.com/godotengine/godot/tree/master/platform/macos]
- Linux/*BSD [https://github.com/godotengine/godot/tree/master/platform/linuxbsd]
- Android [https://github.com/godotengine/godot/tree/master/platform/android]
- iOS [https://github.com/godotengine/godot/tree/master/platform/ios]
- Web [https://github.com/godotengine/godot/tree/master/platform/web]

While platform code is usually self-contained, there are exceptions to this
rule. For instance, audio drivers that are shared across several platforms and
rendering drivers are located in the
drivers/ folder [https://github.com/godotengine/godot/tree/master/drivers]
of the Godot source code.

## Creating a custom platform port

Creating a custom platform port is a large undertaking which requires prior
knowledge of the platform's SDKs. Depending on what features you need, the
amount of work needed varies:

### Required features of a platform port

At the very least, a platform port must have methods from the OS
singleton implemented to be buildable and usable for headless operation.
A logo.svg (32×32) vector image must also be present within the platform
folder. This logo is displayed in the Export dialog for each export preset
targeting the platform in question.

See this implementation [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/os_linuxbsd.cpp]
for the Linux/*BSD platform as an example. See also the
OS singleton header [https://github.com/godotengine/godot/blob/master/core/os/os.h]
for reference.

Note

If your target platform is UNIX-like, consider inheriting from the OS_Unix
class to get much of the work done automatically.

If the platform is not UNIX-like, you might use the
Windows port [https://github.com/godotengine/godot/blob/master/platform/windows/os_windows.cpp]
as a reference.

detect.py file

A detect.py file must be created within the platform's folder with all
methods implemented. This file is required for SCons to detect the platform as a
valid option for compiling. See the
detect.py file [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/detect.py]
for the Linux/*BSD platform as an example.

All methods should be implemented within detect.py as follows:

- is_active(): Can be used to temporarily disable building for a platform.
This should generally always return True.
- get_name(): Returns the platform's user-visible name as a string.
- can_build(): Return True if the host system is able to build for the
target platform, False otherwise. Do not put slow checks here, as this is
queried when the list of platforms is requested by the user. Use
configure() for extensive dependency checks instead.
- get_opts(): Returns the list of SCons build options that can be defined by
the user for this platform.
- get_flags(): Returns the list of overridden SCons flags for this platform.
- configure(): Perform build configuration, such as selecting compiler
options depending on SCons options chosen.

### Optional features of a platform port

In practice, headless operation doesn't suffice if you want to see anything on
screen and handle input devices. You may also want audio output for most
games.

Some links on this list point to the Linux/*BSD platform implementation as a reference.

- One or more DisplayServers [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/x11/display_server_x11.cpp],
with the windowing methods implemented. DisplayServer also covers features such
as mouse support, touchscreen support and tablet driver (for pen input).
See the
DisplayServer singleton header [https://github.com/godotengine/godot/blob/master/servers/display_server.h]
for reference.

For platforms not featuring full windowing support (or if it's not relevant
for the port you are making), most windowing functions can be left mostly
unimplemented. These functions can be made to only check if the window ID is
MAIN_WINDOW_ID and specific operations like resizing may be tied to the
platform's screen resolution feature (if relevant). Any attempt to create
or manipulate other window IDs can be rejected.
  - For platforms not featuring full windowing support (or if it's not relevant
for the port you are making), most windowing functions can be left mostly
unimplemented. These functions can be made to only check if the window ID is
MAIN_WINDOW_ID and specific operations like resizing may be tied to the
platform's screen resolution feature (if relevant). Any attempt to create
or manipulate other window IDs can be rejected.

- If the target platform supports the graphics APIs in question: Rendering
context for Vulkan [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/x11/rendering_context_driver_vulkan_x11.cpp],
Direct3D 12 [https://github.com/godotengine/godot/blob/master/drivers/d3d12/rendering_context_driver_d3d12.cpp]
OpenGL 3.3 or OpenGL ES 3.0 [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/x11/gl_manager_x11.cpp].
- Input handlers for keyboard [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/x11/key_mapping_x11.cpp]
and controller [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/joypad_linux.cpp].
- One or more audio drivers [https://github.com/godotengine/godot/blob/master/drivers/pulseaudio/audio_driver_pulseaudio.cpp].
The audio driver can be located in the platform/ folder (this is done for
the Android and Web platforms), or in the drivers/ folder if multiple
platforms may be using this audio driver. See the
AudioServer singleton header [https://github.com/godotengine/godot/blob/master/servers/audio_server.h]
for reference.
- Crash handler [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/crash_handler_linuxbsd.cpp],
for printing crash backtraces when the game crashes. This allows for easier
troubleshooting on platforms where logs aren't readily accessible.
- Text-to-speech driver [https://github.com/godotengine/godot/blob/master/platform/linuxbsd/tts_linux.cpp]
(for accessibility).
- Export handler [https://github.com/godotengine/godot/tree/master/platform/linuxbsd/export]
(for exporting from the editor, including One-click deploy).
Not required if you intend to export only a PCK from the editor, then run the
export template binary directly by renaming it to match the PCK file. See the
EditorExportPlatform header [https://github.com/godotengine/godot/blob/master/editor/export/editor_export_platform.h]
for reference.
run_icon.svg (16×16) should be present within the platform folder if
One-click deploy is implemented for the target platform. This icon
is displayed at the top of the editor when one-click deploy is set up for the
target platform.

If the target platform doesn't support running Vulkan, Direct3D 12, OpenGL 3.3,
or OpenGL ES 3.0, you have two options:

- Use a library at runtime to translate Vulkan or OpenGL calls to another graphics API.
For example, MoltenVK [https://moltengl.com/moltenvk/] is used on macOS
to translate Vulkan to Metal at runtime.
- Create a new renderer from scratch. This is a large undertaking, especially if
you want to support both 2D and 3D rendering with advanced features.

## Distributing a custom platform port

Danger

Before distributing a custom platform port, make sure you're allowed to
distribute all the code that is being linked against. Console SDKs are
typically under NDAs which prevent redistribution to the public.

Platform ports are designed to be as self-contained as possible. Most of the
code can be kept within a single folder located in platform/. Like
Custom modules in C++, this allows for streamlining the build process
by making it possible to git clone a platform folder within a Godot repository
clone's platform/ folder, then run scons platform=. No other steps are
necessary for building, unless third-party platform-specific dependencies need
to be installed first.

However, when a custom rendering driver is needed, another folder must be added
in drivers/. In this case, the platform port can be distributed as a fork of
the Godot repository, or as a collection of several folders that can be added
over a Godot Git repository clone.
# Getting the source

## Downloading the Godot source code

Before getting into the SCons build system
and compiling Godot, you need to actually download the Godot source code.

The source code is available on GitHub [https://github.com/godotengine/godot]
and while you can manually download it via the website, in general you want to
do it via the git version control system.

If you are compiling in order to make contributions or pull requests, you should
follow the instructions from the Pull Request workflow [https://contributing.godotengine.org/en/latest/organization/pull_requests/creating_pull_requests.html].

If you don't know much about git yet, there are a great number of
tutorials [https://git-scm.com/book] available on various websites.

In general, you need to install git and/or one of the various GUI clients.

Afterwards, to get the latest development version of the Godot source code
(the unstable master branch), you can use git clone.

If you are using the git command line client, this is done by entering
the following in a terminal:

```
git clone https://github.com/godotengine/godot.git
# You can add the --depth 1 argument to omit the commit history (shallow clone).
# A shallow clone is faster, but not all Git operations (like blame) will work.
```

For any stable release, visit the release page [https://github.com/godotengine/godot/releases]
and click on the link for the release you want.
You can then download and extract the source from the download link on the page.

With git, you can also clone a stable release by specifying its branch or tag
after the --branch (or just -b) argument:

```
# Clone the continuously maintained stable branch (`4.7` as of writing).
git clone https://github.com/godotengine/godot.git -b 4.7
# Clone the `4.7-stable` tag. This is a fixed revision that will never change.
git clone https://github.com/godotengine/godot.git -b 4.7-stable
# After cloning, optionally go to a specific commit.
# This can be used to access the source code at a specific point in time,
# e.g. for development snapshots, betas and release candidates.
cd godot
git checkout f4af8201bac157b9d47e336203d3e8a8ef729de2
```

The maintenance branches [https://github.com/godotengine/godot/branches/all]
are used to release further patches on each minor version.

You can get the source code for each release and pre-release in .tar.xz format from
godotengine/godot-builds on GitHub [https://github.com/godotengine/godot-builds/releases].
This lacks version control information but has a slightly smaller download size.

After downloading the Godot source code,
you can continue to compiling Godot.
# Introduction to the buildsystem

Godot is a primarily C++ project and it uses the SCons build system.
We love SCons for how maintainable and easy to set up it makes our buildsystem. And thanks to
that compiling Godot from source can be as simple as running:

```
scons
```

This produces an editor build for your current platform, operating system, and architecture.
You can change what gets built by specifying a target, a platform, and/or an architecture.
For example, to build an export template used for running exported games, you can run:

```
scons target=template_release
```

If you plan to debug or develop the engine, then you might want to enable the dev_build
option to enable dev-only debugging code:

```
scons dev_build=yes
```

Following sections in the article will explain these and other universal options in more detail. But
before you can compile Godot, you need to install a few prerequisites. Please refer to the platform
documentation to learn more:

- Compiling for Android
- Compiling for iOS
- Compiling for Linux, *BSD
- Compiling for macOS
- Compiling for the Web
- Compiling for Windows

These articles cover in great detail both how to setup your environment to compile Godot on a specific
platform, and how to compile for that platform. Please feel free to go back and forth between them and
this article to reference platform-specific and universal configuration options.

## Using multi-threading

The build process may take a while, depending on how powerful your system is. By default, Godot's
SCons setup is configured to use all CPU threads but one (to keep the system responsive during
compilation). If the system has 4 CPU threads or fewer, it will use all threads by default.

If you want to adjust how many CPU threads SCons will use, use the -j
parameter to specify how many threads will be used for the build.

Example for using 12 threads:

```
scons -j12
```

## Platform selection

Godot's build system will begin by detecting the platforms it can build
for. If not detected, the platform will simply not appear on the list of
available platforms. The build requirements for each platform are
described in the rest of this tutorial section.

SCons is invoked by just calling scons. If no platform is specified,
SCons will detect the target platform automatically based on the host platform.
It will then start building for the target platform right away.

To list the available target platforms, use scons platform=list:

```
scons platform=list
scons: Reading SConscript files ...
The following platforms are available:
    android
    ios
    linuxbsd
    macos
    web
    windows
Please run SCons again and select a valid platform: platform=
```

To build for a platform (for example, linuxbsd), run with the platform=
(or p= to make it short) argument:

```
scons platform=linuxbsd
```

## Resulting binary

The resulting binaries will be placed in the bin/ subdirectory,
generally with this naming convention:

```
godot..[.dev][.double].[.][.]
```

For the previous build attempt, the result would look like this:

```
ls bin
bin/godot.linuxbsd.editor.x86_64
```

This means that the binary is for Linux or *BSD (not both), is not optimized, has the
whole editor compiled in, and is meant for 64 bits.

A Windows binary with the same configuration will look like this:

```
C:\godot> dir bin/
godot.windows.editor.64.exe
```

Copy that binary to any location you like, as it contains the Project Manager,
editor and all means to execute the game. However, it lacks the data to export
it to the different platforms. For that the export templates are needed (which
can be either downloaded from godotengine.org [https://godotengine.org/], or
you can build them yourself).

Aside from that, there are a few standard options that can be set in all
build targets, and which will be explained below.

## Target

The target option controls if the editor is compiled and debug flags are used.
Optimization levels (optimize) and whether each build contains debug symbols
(debug_symbols) is controlled separately from the target. Each mode means:

- target=editor: Build an editor binary (defines TOOLS_ENABLED and DEBUG_ENABLED)
- target=template_debug: Build a debug export template (defines DEBUG_ENABLED)
- target=template_release: Build a release export template

The editor is enabled by default in all PC targets (Linux, Windows, macOS),
disabled for everything else. Disabling the editor produces a binary that can
run projects but does not include the editor or the Project Manager.

The list of command line arguments
available varies depending on the build type.

```
scons platform= target=editor|template_debug|template_release
```

## Development and production aliases

When creating builds for development (running debugging/profiling
tools), you often have different goals compared to production builds
(making binaries as fast and small as possible).

Godot provides two aliases for this purpose:

- dev_mode=yes is an alias for verbose=yes warnings=extra werror=yes
tests=yes. This enables warnings-as-errors behavior (similar to Godot's
continuous integration setup) and also builds unit tests so you can run them locally.
- production=yes is an alias for use_static_cpp=yes debug_symbols=no
lto=auto. Statically linking libstdc++ allows for better binary portability
when compiling for Linux. This alias also enables link-time optimization when
compiling for Linux, Web and Windows with MinGW, but keeps LTO disabled when
compiling for macOS, iOS or Windows with MSVC. This is because LTO on those
platforms is very slow to link or has issues with the generated code.

You can manually override options from those aliases by specifying them on the
same command line with different values. For example, you can use scons
production=yes debug_symbols=yes to create production-optimized binaries with
debugging symbols included.

## Dev build

Note

dev_build should not be confused with dev_mode, which is an
alias for several development-related options (see above).

When doing engine development the dev_build option can be used together
with target to enable dev-specific code. dev_build defines DEV_ENABLED,
disables optimization (-O0//0d), enables generating debug symbols, and
does not define NDEBUG (so assert() works in thirdparty libraries).

```
scons platform= dev_build=yes
```

This flag appends the .dev suffix (for development) to the generated
binary name.

See also

There are additional SCons options to enable sanitizers, which are tools
you can enable at compile-time to better debug certain engine issues.
See Using sanitizers for more information.

## Debugging symbols

By default, debug_symbols=no is used, which means no debugging symbols
are included in compiled binaries. Use debug_symbols=yes to include debug
symbols within compiled binaries, which allows debuggers and profilers to work
correctly. Debugging symbols are also required for Godot's crash stacktraces to
display with references to source code files and lines.

The downside is that debugging symbols are large files (significantly larger
than the binaries themselves). As a result, official binaries currently do not
include debugging symbols. This means you need to compile Godot yourself to have
access to debugging symbols.

When using debug_symbols=yes, you can also use
separate_debug_symbols=yes to put debug information in a separate file with
a .debug suffix. This allows distributing both files independently. Note
that on Windows, when compiling with MSVC, debugging information is always
written to a separate .pdb file regardless of separate_debug_symbols.

Tip

Use the strip  command to remove debugging symbols from
a binary you've already compiled.

## Optimization level

Several compiler optimization levels can be chosen from:

- optimize=speed_trace (default when targeting non-Web platforms): Favors
execution speed at the cost of larger binary size. Optimizations may sometimes
negatively impact debugger usage (stack traces may be less accurate. If this
occurs to you, use optimize=debug instead.
- optimize=speed: Favors even more execution speed, at the cost of even
larger binary size compared to optimize=speed_trace. Even less friendly to
debugging compared to optimize=debug, as this uses the most aggressive
optimizations available.
- optimize=size (default when targeting the Web platform): Favors small
binaries at the cost of slower execution speed.
- optimize=size_extra: Favors even smaller binaries, at the cost of even
slower execution speed compared to optimize=size.
- optimize=debug: Only enables optimizations that do not impact debugging in
any way. This results in faster binaries than optimize=none, but slower
binaries than optimize=speed_trace.
- optimize=none: Do not perform any optimization. This provides the fastest
build times, but the slowest execution times.
- optimize=custom (advanced users only): Do not pass optimization
arguments to the C/C++ compilers. You will have to pass arguments manually
using the cflags, ccflags and cxxflags SCons options.

## Architecture

The arch option is meant to control the CPU or OS version intended to run the
binaries. It is focused mostly on desktop platforms and ignored everywhere
else.

Supported values for the arch option are auto, x86_32, x86_64,
arm32, arm64, rv64, ppc32, ppc64 and wasm32.

```
scons platform= arch={auto|x86_32|x86_64|arm32|arm64|rv64|ppc32|ppc64|wasm32}
```

This flag appends the value of arch to resulting binaries when
relevant.  The default value arch=auto detects the architecture
that matches the host platform.

## Custom modules

It's possible to compile modules residing outside of Godot's directory
tree, along with the built-in modules.

A custom_modules build option can be passed to the command line before
compiling. The option represents a comma-separated list of directory paths
containing a collection of independent C++ modules that can be seen as C++
packages, just like the built-in modules/ directory.

For instance, it's possible to provide both relative, absolute, and user
directory paths containing such modules:

```
scons custom_modules="../modules,/abs/path/to/modules,~/src/godot_modules"
```

Note

If there's any custom module with the exact directory name as a built-in
module, the engine will only compile the custom one. This logic can be used
to override built-in module implementations.

See also

Custom modules in C++

## Cleaning generated files

Sometimes, you may encounter an error due to generated files being present. You
can remove them by using scons --clean , where  is the
list of build options you've used to build Godot previously.

Alternatively, you can use git clean -fixd which will clean build artifacts
for all platforms and configurations. Beware, as this will remove all untracked
and ignored files in the repository. Don't run this command if you have
uncommitted work!

## Other build options

There are several other build options that you can use to configure the
way Godot should be built (compiler, debug options, etc.) as well as the
features to include/disable.

Check the output of scons --help for details about each option for
the version you are willing to compile.

### Overriding the build options

#### Using a file

The default custom.py file can be created at the root of the Godot Engine
source to initialize any SCons build options passed via the command line:

custom.py
```python
optimize = "size"
module_mono_enabled = "yes"
use_llvm = "yes"
extra_suffix = "game_title"
```

You can also disable some of the built-in modules before compiling, saving some
time it takes to build the engine. See Optimizing a build for size page for more details.

See also

You can use the online
Godot build options generator [https://godot-build-options-generator.github.io/]
to generate a custom.py file containing SCons options.
You can then save this file and place it at the root of your Godot source directory.

Another custom file can be specified explicitly with the profile command
line option, both overriding the default build configuration:

```
scons profile=path/to/custom.py
```

Note

Build options set from the file can be overridden by the command line
options.

It's also possible to override the options conditionally:

custom.py
```python
import version
# Override options specific for Godot 3.x and 4.x versions.
if version.major == 3:
    pass
elif version.major == 4:
    pass
```

#### Using the SCONSFLAGS

SCONSFLAGS is an environment variable which is used by the SCons to set the
options automatically without having to supply them via the command line.

For instance, you may want to force a number of CPU threads with the
aforementioned -j option for all future builds:

```
export SCONSFLAGS="-j4"
```

```
set SCONSFLAGS=-j4
```

```
$env:SCONSFLAGS="-j4"
```

#### SCU (single compilation unit) build

Regular builds tend to be bottlenecked by including large numbers of headers
in each compilation translation unit. Primarily to speed up development (rather
than for production builds), Godot offers a "single compilation unit" build
(aka "Unity / Jumbo" build).

For the folders accelerated by this option, multiple .cpp files are
compiled in each translation unit, so headers can be shared between multiple
files, which can dramatically decrease build times.

To perform an SCU build, use the scu_build=yes SCons option.

Note

When developing a Pull Request using SCU builds, be sure to make a
regular build prior to submitting the PR. This is because SCU builds
by nature include headers from earlier .cpp files in the
translation unit, therefore won't catch all the includes you will
need in a regular build. The CI will catch these errors, but it will
usually be faster to catch them on a local build on your machine.

## Export templates

Official export templates are downloaded from the Godot Engine site:
godotengine.org [https://godotengine.org/]. However, you might want
to build them yourself (in case you want newer ones, you are using custom
modules, or simply don't trust your own shadow).

If you download the official export templates package and unzip it, you
will notice that most files are optimized binaries or packages for each
platform:

```
android_debug.apk
android_release.apk
android_source.zip
ios.zip
linux_debug.arm32
linux_debug.arm64
linux_debug.x86_32
linux_debug.x86_64
linux_release.arm32
linux_release.arm64
linux_release.x86_32
linux_release.x86_64
macos.zip
version.txt
web_debug.zip
web_dlink_debug.zip
web_dlink_nothreads_debug.zip
web_dlink_nothreads_release.zip
web_dlink_release.zip
web_nothreads_debug.zip
web_nothreads_release.zip
web_release.zip
windows_debug_x86_32_console.exe
windows_debug_x86_32.exe
windows_debug_x86_64_console.exe
windows_debug_x86_64.exe
windows_debug_arm64_console.exe
windows_debug_arm64.exe
windows_release_x86_32_console.exe
windows_release_x86_32.exe
windows_release_x86_64_console.exe
windows_release_x86_64.exe
windows_release_arm64_console.exe
windows_release_arm64.exe
```

To create those yourself, follow the instructions detailed for each
platform in this same tutorial section. Each platform explains how to
create its own template.

The version.txt file should contain the corresponding Godot version
identifier. This file is used to install export templates in a version-specific
directory to avoid conflicts. For instance, if you are building export templates
for Godot 4.4.1, version.txt should contain 4.4.1.stable on the first
line (and nothing else). This version identifier is based on the major,
minor, patch (if present) and status lines of the
version.py file in the Godot Git repository [https://github.com/godotengine/godot/blob/master/version.py].

If you are developing for multiple platforms, macOS is definitely the most
convenient host platform for cross-compilation, since you can cross-compile for
every target. Linux and Windows come in second place,
but Linux has the advantage of being the easier platform to set this up.
# Compiling for Windows

See also

This page describes how to compile Windows editor and export template binaries from source.
If you're looking to export your project to Windows instead, read Exporting for Windows.

## Requirements

For compiling under Windows, the following is required:

- A C++ compiler. Use one of the following:

Visual Studio Community [https://www.visualstudio.com/vs/community/],
version 2019 or later. Visual Studio 2022 is recommended.
During installation make sure to select C++ in the list of workflows, and select the following individual components:

Visaul Studio 2019

MSVC v142 - VS 2019 C++ {arch} build tools (Latest) for the target architectures.
Windows 11 SDK (10.0.22621.0) (exact version).

Visaul Studio 2022

MSVC v143 - VS 2022 C++ {arch} build tools (Latest) for the target architectures.
Windows 11 SDK (10.0.22621.0) or newer.

Visaul Studio 2026

MSVC Build Tools for {arch} (Latest) for the target architectures.
Windows 11 SDK (10.0.22621.0) or newer.

If you've already installed Visual Studio without C++ support for the target architecture,
or without the Windows SDK, run the installer again; it should present you a Modify button.
Supports x86_64, x86_32, and arm64.

MinGW-w64 [https://mingw-w64.org/] with GCC can be used as an alternative to
Visual Studio. Be sure to install/configure it to use the posix thread model.
Important: When using MinGW to compile the master branch, you need GCC 12 or later.
Supports x86_64 and x86_32 only.
MinGW-LLVM [https://github.com/mstorsjo/llvm-mingw/releases] with clang can be used as
an alternative to Visual Studio and MinGW-w64.
Important: When using MinGW to compile the master branch, you need clang 14 or later.
Supports x86_64, x86_32, and arm64.
- Python 3.9+ [https://www.python.org/downloads/windows/].
Make sure to enable the option to add Python to the PATH in the installer.
- SCons 4.4+ [https://scons.org/pages/download.html] build system. Using the
latest release is recommended, especially for proper support of recent Visual
Studio releases.
- Direct3D 12 dependencies
(can be skipped with the d3d12=no SCons option if Direct3D 12 support is not desired).

Note

If you have Scoop [https://scoop.sh/] installed, you can easily
install MinGW and other dependencies using the following command:

```
scoop install python mingw
```

Scons will still need to be installed via pip

Note

If you have MSYS2 [https://www.msys2.org/] installed, you can easily
install MinGW and other dependencies using the following command:

```
pacman -S mingw-w64-x86_64-gcc mingw-w64-i686-gcc make python-pip
```

For each MSYS2 MinGW subsystem, you should then run
pip3 install scons in its shell.

See also

To get the Godot source code for compiling, see
Getting the source.

For a general overview of SCons usage for Godot, see
Introduction to the buildsystem.

## Setting up SCons

To install SCons, open the command prompt and run the following command:

```
python -m pip install scons
```

If you are prompted with the message
Defaulting to user installation because normal site-packages is not
writeable, you may have to run that command again using elevated
permissions. Open a new command prompt as an Administrator then run the command
again to ensure that SCons is available from the PATH.

To check whether you have installed Python and SCons correctly, you can
type python --version and scons --version into a command prompt
(cmd.exe).

If the commands above don't work, make sure to add Python to your PATH
environment variable after installing it, then check again.
You can do so by running the Python installer again and enabling the option
to add Python to the PATH.

If SCons cannot detect your Visual Studio installation, it might be that your
SCons version is too old. Update it to the latest version with
python -m pip install --upgrade scons.

## Downloading Godot's source

Refer to Getting the source for detailed instructions.

The tutorial will assume from now on that you placed the source code in
C:\godot.

Warning

To prevent slowdowns caused by continuous virus scanning during compilation,
add the Godot source folder to the list of exceptions in your antivirus
software.

For Windows Defender, hit the Windows key, type "Windows Security"
then hit Enter. Click on Virus & threat protection on the left
panel. Under Virus & threat protection settings click on Manage Settings
and scroll down to Exclusions. Click Add or remove exclusions then
add the Godot source folder.

## Compiling

### Selecting a compiler

SCons will automatically find and use an existing Visual Studio installation.
If you do not have Visual Studio installed, it will attempt to use
MinGW instead. If you already have Visual Studio installed and want to
use MinGW-w64, pass use_mingw=yes to the SCons command line. Note that MSVC
builds cannot be performed from the MSYS2 or MinGW shells. Use either
cmd.exe or PowerShell instead. If you are using MinGW-LLVM, pass both
use_mingw=yes and use_llvm=yes to the SCons command line.

Tip

During development, using the Visual Studio compiler is usually a better
idea, as it links the Godot binary much faster than MinGW. However, MinGW
can produce more optimized binaries using link-time optimization (see
below), making it a better choice for production use. This is particularly
the case for the GDScript VM which performs much better with MinGW compared
to MSVC. Therefore, it's recommended to use MinGW to produce builds that you
distribute to players.

All official Godot binaries are built in
custom containers [https://github.com/godotengine/build-containers]
using MinGW.

### Running SCons

After opening a command prompt, change to the root directory of
the engine source code (using cd) and type:

```
C:\godot> scons platform=windows
```

Note

When compiling with multiple CPU threads, SCons may warn about
pywin32 being missing. You can safely ignore this warning.

Tip

If you are compiling Godot to make changes or contribute to the engine,
you may want to use the SCons options dev_build=yes or dev_mode=yes.
See Development and production aliases
for more info.

If all goes well, the resulting binary executable will be placed in
C:\godot\bin\ with the name godot.windows.editor.x86_32.exe or
godot.windows.editor.x86_64.exe. By default, SCons will build a binary matching
your CPU architecture, but this can be overridden using arch=x86_64,
arch=x86_32, or arch=arm64.

This executable file contains the whole engine and runs without any
dependencies. Running it will bring up the Project Manager.

Tip

If you are compiling Godot for production use, you can
make the final executable smaller and faster by adding the
SCons option production=yes. This enables additional compiler
optimizations and link-time optimization.

LTO takes some time to run and requires up to 30 GB of available RAM
while compiling (depending on toolchain). If you're running out of memory
with the above option, use production=yes lto=none or production=yes lto=thin
(LLVM only) for a lightweight but less effective form of LTO.

Note

If you want to use separate editor settings for your own Godot builds
and official releases, you can enable
Self-contained mode by creating a file called
._sc_ or _sc_ in the bin/ folder.

## Installing Direct3D 12 requirements

By default, Windows builds of Godot contain support for the Direct3D 12 graphics
API. Compiling with Direct3D 12 support requires additional dependencies
to be installed. If you wish to skip this step, you can use the d3d12=no
SCons option; Vulkan and OpenGL support will remain available if you do so.

You can install the required dependencies by running
python misc/scripts/install_d3d12_sdk_windows.py
in the Godot source repository. After running this script, compile Godot as usual.
This will use the default paths for the various dependencies, which match the
ones used in the script.

You can find the detailed steps below if you wish to set up dependencies
manually, but the above script handles everything for you (including the
optional PIX and Agility SDK components).

- godot-nir-static library [https://github.com/godotengine/godot-nir-static/releases/].
We compile the Mesa libraries you will need into a static library. Download it
anywhere, unzip it and remember the path to the unzipped folder, you will
need it below.

Note

You can optionally build the godot-nir-static libraries yourself with
the following steps:

1. Install the Python package mako [https://www.makotemplates.org]
which is needed to generate some files.
2. Clone the godot-nir-static [https://github.com/godotengine/godot-nir-static]
directory and navigate to it.
3. Run the following:

```
git submodule update --init
./update_mesa.sh
scons
```

If you are building with MinGW-w64, add use_mingw=yes to the scons
command, you can also specify the build architecture using arch={architecture}.
If you are building with MinGW-LLVM, add both use_mingw=yes and
use_llvm=yes to the scons command.

If you are building with MinGW and the binaries are not located in
the PATH, add mingw_prefix="/path/to/mingw" to the scons
command.

The Mesa static library should be built using the same compiler and the
same CRT (if you are building with MinGW) you are using for building
Godot.

Optionally, you can compile with the following for additional features:

- PIX [https://devblogs.microsoft.com/pix/download] is a performance tuning
and debugging application for Direct3D12 applications. If you compile-in
support for it, you can get much more detailed information through PIX that
will help you optimize your game and troubleshoot graphics bugs. To use it,
download the WinPixEventRuntime package. You will be taken to a NuGet package
page where you can click "Download package" to get it. Once downloaded, change
the file extension to .zip and unzip the file to some path.
- Agility SDK [https://devblogs.microsoft.com/directx/directx12agility] can
be used to provide access to the latest Direct3D 12 features without relying
on driver updates. To use it, download the latest Agility SDK package. You
will be taken to a NuGet package page where you can click "Download package"
to get it. Once downloaded, change the file extension to .zip and unzip the
file to some path.

Note

If you use a preview version of the Agility SDK, remember to enable
developer mode in Windows; otherwise it won't be used.

Note

If you want to use a PIX with MinGW build, navigate to PIX runtime
directory and use the following commands to generate import library:

```
# For x86-64:
gendef ./bin/x64/WinPixEventRuntime.dll
dlltool --machine i386:x86-64 --no-leading-underscore -d WinPixEventRuntime.def -D WinPixEventRuntime.dll -l ./bin/x64/libWinPixEventRuntime.a
# For ARM64:
gendef ./bin/ARM64/WinPixEventRuntime.dll
dlltool --machine arm64 --no-leading-underscore -d WinPixEventRuntime.def -D WinPixEventRuntime.dll -l ./bin/ARM64/libWinPixEventRuntime.a
```

When building Godot, you will need to tell SCons where to look for the additional libraries:

```
C:\godot> scons platform=windows mesa_libs=<...>
```

Or, with all options enabled:

```
C:\godot> scons platform=windows mesa_libs=<...> agility_sdk_path=<...> pix_path=<...>
```

Note

PIX support is disabled by default, even if you have it installed.
To enable it, pass use_pix=yes to SCons.

Note

For the Agility SDK's DLLs, you have to explicitly choose the kind of
workflow. Single-arch is the default (DLLs copied to bin/). If you pass
agility_sdk_multi_arch=yes to SCons, you'll opt-in for multi-arch.
DLLs will be copied to the appropriate bin// subdirectories
and at runtime, the right one will be loaded.

## Compiling with AccessKit support

AccessKit provides support for screen readers.

Compiling with AccessKit requires additional dependencies to be installed.
If you wish to skip this step, you can use the accesskit=no SCons option.

You can install the required dependencies by running
python misc/scripts/install_accesskit.py
in the Godot source repository. After running this script, compile Godot as usual.

Note

You can optionally build the AccessKit libraries yourself with
the following steps:

1. Clone the godot-accesskit-c-static [https://github.com/godotengine/godot-accesskit-c-static/]
directory and navigate to it.
2. Run the following command:

```
cd accesskit-c
cmake -S . -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build
cmake --install build
```

The AccessKit static library should be built using the same compiler and the
same CRT (if you are building with MinGW) you are using for building
Godot.

To compile Godot with a custom build of AccessKit, add accesskit_sdk_path={path} to
tell SCons where to look for the AccessKit libraries:

```
scons platform=windows accesskit_sdk_path=<...>
```

## Compiling with WinRT support

WinRT provides support for OneCore TTS (accessing Windows 10+ voices), HDR color information monitoring, and emoji picker.

If you are building with MinGW, compiling with WinRT requires additional dependencies to be installed.
If you wish to skip this step, you can use the winrt=no SCons option.

You can install the required dependencies by running
python misc/scripts/install_winrt.py
in the Godot source repository. After running this script, compile Godot as usual.

Note

You can optionally build the WinRT headers yourself with
the following steps:

1. Clone the winrt-mingw [https://github.com/godotengine/winrt-mingw]
directory and navigate to it.
2. Run the following command:

```
cmake -Bbuild -DCMAKE_BUILD_TYPE=Release -DCPPWINRT_BUILD_VERSION=2.0.250303.1 -DBUILD_TESTING=OFF cppwinrt/
echo "" > build/app.manifest.rc
cmake --build build
./build/cppwinrt.exe -input windows-rs/crates/libs/bindgen/default/ -output include/
```

To compile Godot with a custom build of WinRT, add winrt_path={path} to
tell SCons where to look for the AccessKit headers:

```
scons platform=windows winrt_path=<...>
```

## Compiling with ANGLE support

ANGLE provides a translation layer from OpenGL ES 3.x to Direct3D 11 and can be used
to improve support for the Compatibility renderer on some older GPUs with outdated
OpenGL drivers and on Windows for ARM.

Compiling with ANGLE requires additional dependencies to be installed.
If you wish to skip this step, you can use the angle=no SCons option.

You can install the required dependencies by running
python misc/scripts/install_angle.py
in the Godot source repository. After running this script, compile Godot as usual.

Note

You can optionally build the godot-angle-static libraries yourself with
the following steps:

1. Clone the godot-angle-static [https://github.com/godotengine/godot-angle-static]
directory and navigate to it.
2. Run the following command:

```
git submodule update --init
./update_angle.sh
scons
```

If you are buildng with MinGW, add use_mingw=yes to the command,
you can also specify the build architecture using arch={architecture}.
If you are building with MinGW-LLVM, add both use_mingw=yes and
use_llvm=yes to the scons command.

If you are building with MinGW and the binaries are not located in
the PATH, add mingw_prefix="/path/to/mingw" to the scons
command.

The ANGLE static library should be built using the same compiler and the
same CRT (if you are building with MinGW) you are using for building
Godot.

To compile Godot with a custom build of ANGLE, add angle_libs={path} to
tell SCons where to look for the ANGLE libraries:

```
scons platform=windows angle_libs=<...>
```

## Development in Visual Studio

Using an IDE is not required to compile Godot, as SCons takes care of everything.
But if you intend to do engine development or debugging of the engine's C++ code,
you may be interested in configuring a code editor or an IDE.

Folder-based editors don't require any particular setup to start working with Godot's
codebase. To edit projects with Visual Studio they need to be set up as a solution.

You can create a Visual Studio solution via SCons by running SCons with
the vsproj=yes parameter, like this:

```
scons platform=windows vsproj=yes
```

You will be able to open Godot's source in a Visual Studio solution now,
and able to build Godot using Visual Studio's Build button.

See also

See Visual Studio for further details.

### Troubleshooting

If you get a compilation failure when using MSVC, make sure to apply the
latest updates. You can do so by starting the Visual Studio IDE and using
Continue without code, then Help > Check for Updates in the
menu bar at the top. Install all updates, then try compiling again.

## Cross-compiling for Windows from other operating systems

If you are a Linux or macOS user, you need to install
MinGW-w64 [https://www.mingw-w64.org/], which typically comes in 32-bit
and 64-bit variants, or MinGW-LLVM [https://github.com/mstorsjo/llvm-mingw/releases],
which comes as a single archive for all target architectures.
The package names may differ based on your distribution, here are some known ones:

Arch Linux | pacman -S mingw-w64
Debian /
Ubuntu | apt install mingw-w64
Fedora | dnf install mingw64-gcc-c++ mingw64-winpthreads-static \
            mingw32-gcc-c++ mingw32-winpthreads-static
macOS | brew install mingw-w64
Mageia | urpmi mingw64-gcc-c++ mingw64-winpthreads-static \
      mingw32-gcc-c++ mingw32-winpthreads-static

Before attempting the compilation, SCons will check for
the following binaries in your PATH environment variable:

```
# for MinGW-w64
i686-w64-mingw32-gcc
x86_64-w64-mingw32-gcc
# for MinGW-LLVM
aarch64-w64-mingw32-clang
i686-w64-mingw32-clang
x86_64-w64-mingw32-clang
```

If the binaries are not located in the PATH (e.g. /usr/bin),
you can define the following environment variable to give a hint to
the build system:

```
export MINGW_PREFIX="/path/to/mingw"
```

Where /path/to/mingw is the path containing the bin directory where
i686-w64-mingw32-gcc and x86_64-w64-mingw32-gcc are located (e.g.
/opt/mingw-w64 if the binaries are located in /opt/mingw-w64/bin).

To make sure you are doing things correctly, executing the following in
the shell should result in a working compiler (the version output may
differ based on your system):

```
${MINGW_PREFIX}/bin/x86_64-w64-mingw32-gcc --version
# x86_64-w64-mingw32-gcc (GCC) 13.2.0
```

Note

If you are building with MinGW-LLVM, add use_llvm=yes to the scons command.

Note

When cross-compiling for Windows using MinGW-w64, keep in mind only
x86_64 and x86_32 architectures are supported. MinGW-LLVM supports
arm64 as well. Be sure to specify the right arch= option when
invoking SCons if building from a different architecture.

### Troubleshooting

Cross-compiling from some Ubuntu versions may lead to
this bug [https://github.com/godotengine/godot/issues/9258],
due to a default configuration lacking support for POSIX threading.

You can change that configuration following those instructions, for 64-bit:

```
sudo update-alternatives --config x86_64-w64-mingw32-gcc

sudo update-alternatives --config x86_64-w64-mingw32-g++

```

And for 32-bit:

```
sudo update-alternatives --config i686-w64-mingw32-gcc

sudo update-alternatives --config i686-w64-mingw32-g++

```

## Creating Windows export templates

Windows export templates are created by compiling Godot without the editor,
with the following flags:

```
C:\godot> scons platform=windows target=template_debug arch=x86_32
C:\godot> scons platform=windows target=template_release arch=x86_32
C:\godot> scons platform=windows target=template_debug arch=x86_64
C:\godot> scons platform=windows target=template_release arch=x86_64
C:\godot> scons platform=windows target=template_debug arch=arm64
C:\godot> scons platform=windows target=template_release arch=arm64
```

If you plan on replacing the standard export templates, copy these to the
following location, replacing  with the version identifier
(such as 4.2.1.stable or 4.3.dev):

```
%APPDATA%\Godot\export_templates\\
```

With the following names:

```
windows_debug_x86_32_console.exe
windows_debug_x86_32.exe
windows_debug_x86_64_console.exe
windows_debug_x86_64.exe
windows_debug_arm64_console.exe
windows_debug_arm64.exe
windows_release_x86_32_console.exe
windows_release_x86_32.exe
windows_release_x86_64_console.exe
windows_release_x86_64.exe
windows_release_arm64_console.exe
windows_release_arm64.exe
```

However, if you are using custom modules or custom engine code, you
may instead want to configure your binaries as custom export templates
in the project export menu. You must have Advanced Options enabled
to set this.

![../../../_images/wintemplates.png](../../../_images/wintemplates.png)

You don't need to copy them in this case, just reference the resulting
files in the bin\ directory of your Godot source folder, so the next
time you build, you will automatically have the custom templates referenced.
# Compiling for Linux, *BSD

See also

This page describes how to compile Linux editor and export template binaries from source.
If you're looking to export your project to Linux instead, read Exporting for Linux.

## Requirements

For compiling under Linux or other Unix variants, the following is
required:

- GCC 9+ or Clang 6+.
- Python 3.9+ [https://www.python.org/downloads/].
- SCons 4.4+ [https://scons.org/pages/download.html] build system.
- pkg-config (used to detect the development libraries listed below).
- Development libraries:

X11, Xcursor, Xinerama, Xi and XRandR.
Wayland and wayland-scanner.
Mesa.
ALSA.
PulseAudio.
  - X11, Xcursor, Xinerama, Xi and XRandR.
  - Wayland and wayland-scanner.
  - Mesa.
  - ALSA.
  - PulseAudio.

- Optional - libudev (build with udev=yes).

See also

To get the Godot source code for compiling, see Getting the source.

For a general overview of SCons usage for Godot, see Introduction to the buildsystem.

### Distro-specific one-liners

```
apk add \
  scons \
  pkgconf \
  gcc \
  g++ \
  libx11-dev \
  libxcursor-dev \
  libxinerama-dev \
  libxi-dev \
  libxrandr-dev \
  mesa-dev \
  eudev-dev \
  alsa-lib-dev \
  pulseaudio-dev
```

```
pacman -Sy --noconfirm --needed \
  scons \
  pkgconf \
  gcc \
  libxcursor \
  libxinerama \
  libxi \
  libxrandr \
  wayland-utils \
  mesa \
  glu \
  libglvnd \
  alsa-lib \
  pulseaudio
```

```
sudo apt-get update
sudo apt-get install -y \
  build-essential \
  scons \
  pkg-config \
  libx11-dev \
  libxcursor-dev \
  libxinerama-dev \
  libgl1-mesa-dev \
  libglu1-mesa-dev \
  libasound2-dev \
  libpulse-dev \
  libudev-dev \
  libxi-dev \
  libxrandr-dev \
  libwayland-dev
```

```
sudo dnf install -y \
  scons \
  pkgconfig \
  gcc-c++ \
  libstdc++-static \
  wayland-devel
```

```
pkg install -y \
  devel/scons \
  pkgconf \
  xorg-libraries \
  libXcursor \
  libXrandr \
  libXi \
  xorgproto \
  libGLU \
  alsa-lib \
  pulseaudio \
  wayland
```

```
emerge --sync
emerge -an \
  dev-build/scons \
  x11-libs/libX11 \
  x11-libs/libXcursor \
  x11-libs/libXinerama \
  x11-libs/libXi \
  dev-util/wayland-scanner \
  media-libs/mesa \
  media-libs/glu \
  media-libs/alsa-lib \
  media-sound/pulseaudio
```

```
sudo urpmi --auto \
  scons \
  task-c++-devel \
  wayland-devel \
  "pkgconfig(alsa)" \
  "pkgconfig(glu)" \
  "pkgconfig(libpulse)" \
  "pkgconfig(udev)" \
  "pkgconfig(x11)" \
  "pkgconfig(xcursor)" \
  "pkgconfig(xinerama)" \
  "pkgconfig(xi)" \
  "pkgconfig(xrandr)"
```

```
pkg_add pkgin
pkgin -y install \
  pkg-config \
  py313-scons \
  wayland \
  pulseaudio
```

```
pkg_add -I \
  scons \
  wayland \
  pulseaudio
```

```
sudo apt update
sudo apt install -y \
  python3-pip \
  build-essential \
  pkg-config \
  libx11-dev \
  libxcursor-dev \
  libxinerama-dev \
  libgl1-mesa-dev \
  libglu1-mesa-dev \
  libasound2-dev \
  libpulse-dev \
  libudev-dev \
  libxi-dev \
  libxrandr-dev \
  libwayland-dev
sudo pip install scons
```

```
sudo zypper install -y \
  scons \
  pkgconfig \
  libX11-devel \
  libXcursor-devel \
  libXrandr-devel \
  libXinerama-devel \
  libXi-devel \
  wayland-devel \
  Mesa-libGL-devel \
  alsa-devel \
  libpulse-devel \
  libudev-devel \
  gcc-c++ \
  libGLU1
```

```
eopkg install -y \
  -c system.devel \
  scons \
  libxcursor-devel \
  libxinerama-devel \
  libxi-devel \
  libxrandr-devel \
  wayland-devel \
  mesalib-devel \
  libglu \
  alsa-lib-devel \
  pulseaudio-devel
```

## Compiling

Start a terminal, go to the root dir of the engine source code and type:

```
scons platform=linuxbsd
```

Note

Prior to Godot 4.0, the Linux/*BSD target was called x11 instead of
linuxbsd. If you are looking to compile Godot 3.x, make sure to use the
3.x branch of this documentation [https://docs.godotengine.org/en/3.6/development/compiling/compiling_for_x11.html].

Tip

If you are compiling Godot to make changes or contribute to the engine,
you may want to use the SCons options dev_build=yes or dev_mode=yes.
See Development and production aliases
for more info.

If all goes well, the resulting binary executable will be placed in the
"bin" subdirectory. This executable file contains the whole engine and
runs without any dependencies. Executing it will bring up the Project
Manager.

Note

If you wish to compile using Clang rather than GCC, use this command:

```
scons platform=linuxbsd use_llvm=yes
```

Using Clang appears to be a requirement for OpenBSD, otherwise fonts
would not build.
For RISC-V architecture devices, use the Clang compiler instead of the GCC compiler.

Note

Compiling on some platforms such as OpenBSD may require more memory than
available by default.
To increase the memory limit on OpenBSD within the maximum for the current user,
run ulimit -d {new amount in kB}.

Tip

If you are compiling Godot for production use, you can
make the final executable smaller and faster by adding the
SCons option production=yes. This enables additional compiler
optimizations and link-time optimization.

LTO takes some time to run and requires about 7 GB of available RAM
while compiling. If you're running out of memory with the above option,
use production=yes lto=none or production=yes lto=thin for a
lightweight but less effective form of LTO.

Note

If you want to use separate editor settings for your own Godot builds
and official releases, you can enable
Self-contained mode by creating a file called
._sc_ or _sc_ in the bin/ folder.

## Compiling with AccessKit support

AccessKit provides support for screen readers.

By default, Godot is built with AccessKit dynamically linked. You can use it by placing
accesskit.so alongside the executable.

Note

You can use dynamically linked AccessKit with export templates as well, rename
the SO to accesskit.{architecture}.so
and place them alongside the export template executables, and the libraries will
be automatically copied during the export process.

To compile Godot with statically linked AccessKit:

- Download the pre-built static libraries from godot-accesskit-c-static library [https://github.com/godotengine/godot-accesskit-c-static/releases], and unzip them.
- When building Godot, add accesskit_sdk_path={path} to tell SCons where to look for the AccessKit libraries:

scons platform=linuxbsd accesskit_sdk_path=<...>

Note

You can optionally build the godot-angle-static libraries yourself with
the following steps:

1. Clone the godot-accesskit-c-static [https://github.com/godotengine/godot-accesskit-c-static/]
directory and navigate to it.
2. Run the following command:

```
cd accesskit-c
cmake -S . -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build
cmake --install build
```

The AccessKit static library should be built using the same compiler you are
using for building Godot.

## Running a headless/server build

To run in headless mode which provides editor functionality to export
projects in an automated manner, use the normal build:

```
scons platform=linuxbsd target=editor
```

And then use the --headless command line argument:

```
./bin/godot.linuxbsd.editor.x86_64 --headless
```

To compile a debug server build which can be used with
remote debugging tools, use:

```
scons platform=linuxbsd target=template_debug
```

To compile a server build which is optimized to run dedicated game servers, use:

```
scons platform=linuxbsd target=template_release production=yes
```

## Building export templates

Warning

Linux binaries usually won't run on distributions that are
older than the distribution they were built on. If you wish to
distribute binaries that work on most distributions,
you should build them on an old distribution such as Ubuntu 20.04.
You can use a virtual machine or a container to set up a suitable
build environment.

To build Linux or *BSD export templates, run the build system with the
following parameters:

- (32 bits)

```
scons platform=linuxbsd target=template_release arch=x86_32
scons platform=linuxbsd target=template_debug arch=x86_32
```

- (64 bits)

```
scons platform=linuxbsd target=template_release arch=x86_64
scons platform=linuxbsd target=template_debug arch=x86_64
```

Note that cross-compiling for the opposite bits (64/32) as your host
platform is not always straight-forward and might need a chroot environment.

To create standard export templates, the resulting files in the bin/ folder
must be copied to:

```
$HOME/.local/share/godot/export_templates//
```

and named like this (even for *BSD which is seen as "Linux/X11" by Godot):

```
linux_debug.arm32
linux_debug.arm64
linux_debug.x86_32
linux_debug.x86_64
linux_release.arm32
linux_release.arm64
linux_release.x86_32
linux_release.x86_64
```

However, if you are writing your custom modules or custom C++ code, you
might instead want to configure your binaries as custom export templates
in the project export menu. You must have Advanced Options enabled
to set this.

![../../../_images/lintemplates.png](../../../_images/lintemplates.png)

You don't even need to copy them, you can just reference the resulting
files in the bin/ directory of your Godot source folder, so the next
time you build, you automatically have the custom templates referenced.

## Cross-compiling for RISC-V devices

To cross-compile Godot for RISC-V devices, we need to setup the following items:

- riscv-gnu-toolchain [https://github.com/riscv-collab/riscv-gnu-toolchain/releases].
While we are not going to use this directly, it provides us with a sysroot, as well
as header and libraries files that we will need. There are many versions to choose
from, however, the older the toolchain, the more compatible our final binaries will be.
If in doubt, use this version [https://github.com/riscv-collab/riscv-gnu-toolchain/releases/tag/2023.07.07],
and download riscv64-glibc-ubuntu-20.04-gcc-nightly-2023.07.07-nightly.tar.gz. Extract
it somewhere and remember its path.
- mold [https://github.com/rui314/mold/releases]. This fast linker,
is the only one that correctly links the resulting binary. Download it, extract it,
and make sure to add its bin folder to your PATH. Run
mold --help | grep support to check if your version of Mold supports RISC-V.
If you don't see RISC-V, your Mold may need to be updated.

To make referencing our toolchain easier, we can set an environment
variable like this:

```
export RISCV_TOOLCHAIN_PATH="path to toolchain here"
```

This way, we won't have to manually set the directory location
each time we want to reference it.

With all the above setup, we are now ready to build Godot.

Go to the root of the source code, and execute the following build command:

```
PATH="$RISCV_TOOLCHAIN_PATH/bin:$PATH" \
scons arch=rv64 use_llvm=yes linker=mold lto=none target=editor \
    ccflags="--sysroot=$RISCV_TOOLCHAIN_PATH/sysroot --gcc-toolchain=$RISCV_TOOLCHAIN_PATH -target riscv64-unknown-linux-gnu" \
    linkflags="--sysroot=$RISCV_TOOLCHAIN_PATH/sysroot --gcc-toolchain=$RISCV_TOOLCHAIN_PATH -target riscv64-unknown-linux-gnu"
```

Note

RISC-V GCC has bugs with its atomic operations [https://github.com/riscv-collab/riscv-gcc/issues/15]
which prevent it from compiling Godot correctly. That's why Clang is used instead. Make sure that
it can compile to RISC-V. You can verify by executing this command clang -print-targets,
make sure you see riscv64 on the list of targets.

Warning

The code above includes adding $RISCV_TOOLCHAIN_PATH/bin to the PATH,
but only for the following scons command. Since riscv-gnu-toolchain uses
its own Clang located in the bin folder, adding $RISCV_TOOLCHAIN_PATH/bin
to your user's PATH environment variable may block you from accessing another
version of Clang if one is installed. For this reason it's not recommended to make
adding the bin folder permanent. You can also omit the PATH="$RISCV_TOOLCHAIN_PATH/bin:$PATH" line
if you want to use scons with self-installed version of Clang, but it may have
compatibility issues with riscv-gnu-toolchain.

The command is similar in nature, but with some key changes. ccflags and
linkflags append additional flags to the build. --sysroot points to
a folder simulating a Linux system, it contains all the headers, libraries,
and .so files Clang will use. --gcc-toolchain tells Clang where
the complete toolchain is, and -target riscv64-unknown-linux-gnu
indicates to Clang the target architecture, and OS we want to build for.

If all went well, you should now see a bin directory, and within it,
a binary similar to the following:

```
godot.linuxbsd.editor.rv64.llvm
```

You can now copy this executable to your favorite RISC-V device,
then launch it there by double-clicking, which should bring up
the project manager.

If you later decide to compile the export templates, copy the above
build command but change the value of target to template_debug for
a debug build, or template_release for a release build.

## Using Clang and LLD for faster development

You can also use Clang and LLD to build Godot. This has two upsides compared to
the default GCC + GNU ld setup:

- LLD links Godot significantly faster compared to GNU ld or gold. This leads to
faster iteration times.
- Clang tends to give more useful error messages compared to GCC.

To do so, install Clang and the lld package from your distribution's package manager
then use the following SCons command:

```
scons platform=linuxbsd use_llvm=yes linker=lld
```

After the build is completed, a new binary with a .llvm suffix will be
created in the bin/ folder.

It's still recommended to use GCC for production builds as it's the compiler used
for official builds and is more rigorously tested.

If this error occurs:

```
/usr/bin/ld: cannot find -l:libatomic.a: No such file or directory
```

There are two solutions:

- In your SCons command, add the parameter use_static_cpp=no.
- Follow these instructions [https://github.com/ivmai/libatomic_ops#installation-and-usage] to configure, build, and
install libatomic_ops. Then, copy /usr/lib/libatomic_ops.a to /usr/lib/libatomic.a, or create a soft link
to libatomic_ops by command ln -s /usr/lib/libatomic_ops.a /usr/lib/libatomic.a. The soft link can ensure the
latest libatomic_ops will be used without the need to copy it every time when it is updated.

## Using mold for faster development

For even faster linking compared to LLD, you can use mold [https://github.com/rui314/mold].
mold can be used with either GCC or Clang.

```
sudo apt-get update
sudo apt-get install -y mold
```

```
sudo dnf install -y mold
```

```
pacman -Sy --noconfirm --needed mold
```

Once mold is installed, use the following SCons command when compiling Godot:

> scons platform=linuxbsd linker=mold

## Using system libraries for faster development

Godot bundles the source code of various third-party libraries. [https://github.com/godotengine/godot/tree/master/thirdparty]
You can choose to use system versions of third-party libraries instead.
This makes the Godot binary faster to link, as third-party libraries are
dynamically linked. Therefore, they don't need to be statically linked
every time you build the engine (even on small incremental changes).

However, not all Linux distributions have packages for third-party libraries
available (or they may not be up-to-date).

Moving to system libraries can reduce linking times by several seconds on slow
CPUs, but it requires manual testing depending on your Linux distribution. Also,
you may not be able to use system libraries for everything due to bugs in the
system library packages (or in the build system, as this feature is less
tested).

To compile Godot with system libraries, install these dependencies on top of the ones
listed in the Distro-specific one-liners:

```
sudo apt-get update
sudo apt-get install -y \
  libembree-dev \
  libenet-dev \
  libfreetype-dev \
  libpng-dev \
  zlib1g-dev \
  libgraphite2-dev \
  libharfbuzz-dev \
  libogg-dev \
  libtheora-dev \
  libvorbis-dev \
  libwebp-dev \
  libmbedtls-dev \
  libminiupnpc-dev \
  libpcre2-dev \
  libsdl3-dev \
  libzstd-dev \
  libsquish-dev \
  libicu-dev
```

```
sudo dnf install -y \
  embree-devel \
  enet-devel \
  glslang-devel \
  graphite2-devel \
  harfbuzz-devel \
  libicu-devel \
  libsquish-devel \
  libtheora-devel \
  libvorbis-devel \
  libwebp-devel \
  libzstd-devel \
  mbedtls-devel \
  miniupnpc-devel \
  SDL3-devel
```

After installing all required packages, use the following command to build Godot:

```
scons platform=linuxbsd builtin_embree=no builtin_enet=no builtin_freetype=no builtin_graphite=no builtin_harfbuzz=no builtin_libogg=no builtin_libpng=no builtin_libtheora=no builtin_libvorbis=no builtin_libwebp=no builtin_mbedtls=no builtin_miniupnpc=no builtin_pcre2=no builtin_sdl=no builtin_zlib=no builtin_zstd=no
```

On Debian stable, you will need to remove builtin_embree=no as the system-provided
Embree version is too old to work with Godot's latest master branch
(which requires Embree 4).

You can view a list of all built-in libraries that have system alternatives by
running scons -h, then looking for options starting with builtin_.

Warning

When using system libraries, the resulting binary is not portable
across Linux distributions anymore. Do not use this approach for creating
binaries you intend to distribute to others, unless you're creating a
package for a Linux distribution.
# Compiling for macOS

Note

This page describes how to compile macOS editor and export template binaries from source.
If you're looking to export your project to macOS instead, read Exporting for macOS.

## Requirements

For compiling under macOS, the following is required:

- Python 3.9+ [https://www.python.org/downloads/macos/].
- SCons 4.4+ [https://scons.org/pages/download.html] build system.
- Xcode [https://apps.apple.com/us/app/xcode/id497799835]
(or the more lightweight Command Line Tools for Xcode).
- Vulkan SDK [https://sdk.lunarg.com/sdk/download/latest/mac/vulkan-sdk.dmg]
for MoltenVK (macOS doesn't support Vulkan out of the box).
The latest Vulkan SDK version can be installed quickly by running
misc/scripts/install_vulkan_sdk_macos.sh within the Godot source repository.

Note

If you have Homebrew [https://brew.sh/] installed, you can easily
install SCons using the following command:

```
brew install scons
```

Installing Homebrew will also fetch the Command Line Tools
for Xcode automatically if you don't have them already.

Similarly, if you have MacPorts [https://www.macports.org/]
installed, you can easily install SCons using the
following command:

```
sudo port install scons
```

See also

To get the Godot source code for compiling, see
Getting the source.

For a general overview of SCons usage for Godot, see
Introduction to the buildsystem.

## Compiling

Start a terminal, go to the root directory of the engine source code.

To compile for Intel (x86-64) powered Macs, use:

```
scons platform=macos arch=x86_64
```

To compile for Apple Silicon (ARM64) powered Macs, use:

```
scons platform=macos arch=arm64
```

Tip

If you are compiling Godot to make changes or contribute to the engine,
you may want to use the SCons options dev_build=yes or dev_mode=yes.
See Development and production aliases
for more info.

If all goes well, the resulting binary executable will be placed in the
bin/ subdirectory. This executable file contains the whole engine and
runs without any dependencies. Executing it will bring up the Project
Manager.

Note

Using a standalone editor executable is not recommended, it should be always packaged into a
.app bundle to avoid UI activation issues.

Note

If you want to use separate editor settings for your own Godot builds
and official releases, you can enable
Self-contained mode by creating a file called
._sc_ or _sc_ in the bin/ folder.

## Compiling with AccessKit support

AccessKit provides support for screen readers.

Compiling with AccessKit requires additional dependencies to be installed.
If you wish to skip this step, you can use the accesskit=no SCons option.

You can install the required dependencies by running
python misc/scripts/install_accesskit.py
in the Godot source repository. After running this script, compile Godot as usual.

Note

You can optionally build the godot-accesskit-static libraries yourself with
the following steps:

1. Clone the godot-accesskit-c-static [https://github.com/godotengine/godot-accesskit-c-static/]
directory and navigate to it.
2. Run the following command:

```
cd accesskit-c
cmake -S . -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build
cmake --install build
```

The AccessKit static library should be built using the same compiler you are
using for building Godot.

To compile Godot with a custom build of AccessKit, add accesskit_sdk_path={path} to
tell SCons where to look for the AccessKit libraries:

```
scons platform=macos accesskit_sdk_path=<...>
```

## Compiling with ANGLE support

ANGLE provides a translation layer from OpenGL ES 3.x to Metal and can be used
to improve support for the Compatibility renderer on some older GPUs with outdated
OpenGL drivers.

Compiling with ANGLE requires additional dependencies to be installed.
If you wish to skip this step, you can use the angle=no SCons option.

You can install the required dependencies by running
python misc/scripts/install_angle.py
in the Godot source repository. After running this script, compile Godot as usual.

Note

You can optionally build the godot-angle-static libraries yourself with
the following steps:

1. Clone the godot-angle-static [https://github.com/godotengine/godot-angle-static]
directory and navigate to it.
2. Run the following command:

```
git submodule update --init
./update_angle.sh
scons
```

You can also specify the build architecture using arch={architecture}.

The ANGLE static library should be built using the same compiler you are
using for building Godot.

To compile Godot with a custom build of ANGLE, add angle_libs={path} to
tell SCons where to look for the ANGLE libraries:

```
scons platform=macos angle_libs=<...>
```

### Automatic .app bundle creation

To automatically create a .app bundle like in the official builds, use the generate_bundle=yes option on the last
SCons command used to build editor:

```
scons platform=macos arch=x86_64
scons platform=macos arch=arm64 generate_bundle=yes
```

### Manual .app bundle creation

To support both architectures in a single "Universal 2" binary,
run the above two commands and then use lipo to bundle them together:

```
lipo -create bin/godot.macos.editor.x86_64 bin/godot.macos.editor.arm64 -output bin/godot.macos.editor.universal
```

To create a .app bundle, you need to use the template located in misc/dist/macos_tools.app. Typically, for an optimized
editor binary built with dev_build=yes:

```
cp -r misc/dist/macos_tools.app ./bin/Godot.app
mkdir -p bin/Godot.app/Contents/MacOS
cp bin/godot.macos.editor.universal bin/Godot.app/Contents/MacOS/Godot
chmod +x bin/Godot.app/Contents/MacOS/Godot
codesign --force --timestamp --options=runtime --entitlements misc/dist/macos/editor.entitlements -s - bin/Godot.app
```

Note

If you are building the master branch, you also need to include support
for the MoltenVK Vulkan portability library. By default, it will be linked
statically from your installation of the Vulkan SDK for macOS.
You can also choose to link it dynamically by passing use_volk=yes and
including the dynamic library in your .app bundle:

```
mkdir -p .app/Contents/Frameworks
cp /macOS/lib/libMoltenVK.dylib .app/Contents/Frameworks/libMoltenVK.dylib
```

## Running a headless/server build

To run in headless mode which provides editor functionality to export
projects in an automated manner, use the normal build:

```
scons platform=macos target=editor
```

And then use the --headless command line argument:

```
./bin/godot.macos.editor.x86_64 --headless
```

To compile a debug server build which can be used with
remote debugging tools, use:

```
scons platform=macos target=template_debug
```

To compile a release server build which is optimized to run dedicated game servers, use:

```
scons platform=macos target=template_release production=yes
```

## Building export templates

To build macOS export templates, you have to compile using the targets without
the editor: target=template_release (release template) and
target=template_debug.

Official templates are Universal 2 binaries which support both ARM64 and Intel
x86_64 architectures.

- To support ARM64 (Apple Silicon) + Intel x86_64:

scons platform=macos target=template_debug arch=arm64
scons platform=macos target=template_release arch=arm64
scons platform=macos target=template_debug arch=x86_64
scons platform=macos target=template_release arch=x86_64 generate_bundle=yes
- To support ARM64 (Apple Silicon) only (smaller file size, but less compatible with older hardware):

scons platform=macos target=template_debug arch=arm64
scons platform=macos target=template_release arch=arm64 generate_bundle=yes

To create a .app bundle like in the official builds, you need to use the
template located in misc/dist/macos_template.app. This process can be automated by using
the generate_bundle=yes option on the last SCons command used to build export templates
(so that all binaries can be included). This will create a godot_macos.zip file in bin/
and additionally takes care of calling lipo to create a Universal 2 binary from two separate
ARM64 and x86_64 binaries (if both were compiled beforehand).

Note

You also need to include support for the MoltenVK Vulkan portability
library. By default, it will be linked statically from your installation of
the Vulkan SDK for macOS. You can also choose to link it dynamically by
passing use_volk=yes and including the dynamic library in your .app
bundle:

```
mkdir -p macos_template.app/Contents/Frameworks
cp /macOS/libs/libMoltenVK.dylib macos_template.app/Contents/Frameworks/libMoltenVK.dylib
```

In most cases, static linking should be preferred as it makes distribution
easier. The main upside of dynamic linking is that it allows updating
MoltenVK without having to recompile export templates.

If you created the .app manually, you can zip the macos_template.app folder
to reproduce the macos.zip template from the official Godot distribution:

```
zip -r9 macos.zip macos_template.app
```

To use your custom export templates, you can select the godot_macos.zip file in
the advanced options of your export presets:

![../../../_images/mactemplates.png](../../../_images/mactemplates.png)

Alternatively, if you want all your presets to use your custom export template, you
can rename the godot_macos.zip file to macos.zip and move it to the default
location for export templates:

**::**
  ~/Library/Application Support/Godot/export_templates//macos.zip

## Cross-compiling for macOS from Linux

It is possible to compile for macOS in a Linux environment (and maybe also in
Windows using the Windows Subsystem for Linux). For that, you'll need to install
OSXCross [https://github.com/tpoechtrager/osxcross] to be able to use macOS
as a target. First, follow the instructions to install it:

Clone the OSXCross repository [https://github.com/tpoechtrager/osxcross]
somewhere on your machine (or download a ZIP file and extract it somewhere), e.g.:

```
git clone --depth=1 https://github.com/tpoechtrager/osxcross.git "$HOME/osxcross"
```

1. Follow the instructions to package the SDK:
https://github.com/tpoechtrager/osxcross#packaging-the-sdk
2. Follow the instructions to install OSXCross:
https://github.com/tpoechtrager/osxcross#installation

After that, you will need to define the OSXCROSS_ROOT as the path to
the OSXCross installation (the same place where you cloned the
repository/extracted the zip), e.g.:

```
export OSXCROSS_ROOT="$HOME/osxcross"
```

Now you can compile with SCons like you normally would:

```
scons platform=macos
```

If you have an OSXCross SDK version different from the one expected by the SCons buildsystem, you can specify a custom one with the osxcross_sdk argument:

```
scons platform=macos osxcross_sdk=darwin15
```

## Troubleshooting

### Fatal error: 'cstdint' file not found

If you get a compilation error of this form early on, it's likely because
the Xcode command line tools installation needs to be repaired after
a macOS or Xcode update:

```
./core/typedefs.h:45:10: fatal error: 'cstdint' file not found
45 | #include 
   |          ^~~~~~~~~
```

Run these two commands to reinstall Xcode command line tools
(enter your administrator password as needed):

```
sudo rm -rf /Library/Developer/CommandLineTools
sudo xcode-select --install
```

If it still does not work, try updating Xcode from the Mac App Store and try again.
# Compiling for Android

See also

This page describes how to compile Android export template binaries from source.
If you're looking to export your project to Android instead, read Exporting for Android.

## Note

In most cases, using the built-in deployer and export templates is good
enough. Compiling the Android APK manually is mostly useful for custom
builds or custom packages for the deployer.

Also, you still need to follow the steps mentioned in the
Exporting for Android tutorial before attempting to build
a custom export template.

## Requirements

For compiling under Windows, Linux or macOS, the following is required:

- Python 3.9+ [https://www.python.org/downloads/].
- SCons 4.4+ [https://scons.org/pages/download.html] build system.
- Android SDK

To install the Android SDK, follow the steps here [https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_android.html].
On Linux, do not use an Android SDK provided by your distribution's repositories as it will often be outdated.
On macOS, do not use an Android SDK provided by Homebrew as it will not be installed in a unified location.
- Gradle (will be downloaded and installed automatically if missing).
- JDK 17 (either OpenJDK or Oracle JDK).

You can download a build from Adoptium [https://adoptium.net/temurin/releases?variant=openjdk17&version=17&os=any&arch=any].

See also

To get the Godot source code for compiling, see
Getting the source.

For a general overview of SCons usage for Godot, see
Introduction to the buildsystem.

## Setting up the buildsystem

- Set the environment variable ANDROID_HOME to point to the Android
SDK. If you downloaded the Android command-line tools, this would be
the folder where you extracted the contents of the ZIP archive.

Windows: Press Windows + R, type "control system",
then click on Advanced system settings in the left pane,
then click on Environment variables on the window that appears.
Linux or macOS: Add the text export ANDROID_HOME="/path/to/android-sdk"
to your .bashrc or .zshrc where /path/to/android-sdk points to
the root of the SDK directories.
- After setting up the SDK and environment variables, be sure to
restart your terminal to apply the changes. If you are using
an IDE with an integrated terminal, you need to restart the IDE.
- Run scons platform=android. If this fails, go back and check the steps.
If you completed the setup correctly, the NDK will begin downloading.
If you are trying to compile GDExtension, you need to first compile
the engine to download the NDK, then you can compile GDExtension.

## Building the export templates

Godot needs three export templates for Android: the optimized "release"
template (android_release.apk), the debug template (android_debug.apk),
and the Gradle build template (android_source.zip).
As Google requires all APKs to include ARMv8 (64-bit) libraries since August 2019,
the commands below build templates containing both ARMv7 and ARMv8 libraries.

Compiling the standard export templates is done by calling SCons from the Godot
root directory with the following arguments:

- Release template (used when exporting with Debugging Enabled unchecked)

```
scons platform=android target=template_release arch=arm32
scons platform=android target=template_release arch=arm64 generate_android_binaries=yes
```

- Debug template (used when exporting with Debugging Enabled checked)

```
scons platform=android target=template_debug arch=arm32
scons platform=android target=template_debug arch=arm64 generate_android_binaries=yes
```

The resulting templates will be located under the bin directory:

- bin/android_release.apk for the release template
- bin/android_debug.apk for the debug template
- bin/android_source.zip for the Gradle build template

Note

- If you are changing the list of architectures you're building, remember to add generate_android_binaries=yes to the last architecture you're building, so that the template files are generated after the build.
- To enable dev build (for use when troubleshooting) in the generated templates, add the dev_build=yes parameters to the SCons command.
- To include debug symbols in the generated templates, add the debug_symbols=yes parameters to the SCons command.

Note that you can include separate_debug_symbols=yes to generate the debug symbols in a separate *-native-debug-symbols.zip file.

See also

If you want to enable Vulkan validation layers, see
Vulkan validation layers on Android.

### Adding support for x86 devices

If you also want to include support for x86 and x86_64 devices, run the SCons
command a third and fourth time with the arch=x86_32, and
arch=x86_64 arguments before building the APK with Gradle. For
example, for the release template:

```
scons platform=android target=template_release arch=arm32
scons platform=android target=template_release arch=arm64
scons platform=android target=template_release arch=x86_32
scons platform=android target=template_release arch=x86_64 generate_android_binaries=yes
```

This will create template binaries that works on all platforms.
The final binary size of exported projects will depend on the platforms you choose
to support when exporting; in other words, unused platforms will be removed from
the binary.

### Cleaning the generated export templates

You can use the following commands to remove the generated export templates:

```
cd platform/android/java
# On Windows
.\gradlew clean
# On Linux and macOS
./gradlew clean
```

## Using the export templates

Godot needs release and debug binaries that were compiled against the same
version/commit as the editor. If you are using official binaries
for the editor, make sure to install the matching export templates,
or build your own from the same version.

When exporting your game, Godot uses the templates as a base, and updates their content as needed.

### Installing the templates

The newly-compiled templates (android_debug.apk
, android_release.apk, and android_source.zip) must be copied to Godot's templates folder
with their respective names. The templates folder can be located in:

- Windows: %APPDATA%\Godot\export_templates\\
- Linux: $HOME/.local/share/godot/export_templates//
- macOS: $HOME/Library/Application Support/Godot/export_templates//

 is of the form major.minor[.patch].status using values from
version.py in your Godot source repository (e.g. 4.1.3.stable or 4.2.dev).
You also need to write this same version string to a version.txt file located
next to your export templates.

However, if you are writing your custom modules or custom C++ code, you
might instead want to configure your template binaries as custom export templates
in the project export menu. You must have Advanced Options enabled to set this.

![../../../_images/andtemplates.png](../../../_images/andtemplates.png)

You don't even need to copy them, you can just reference the resulting
file in the bin\ directory of your Godot source folder, so that the
next time you build you will automatically have the custom templates
referenced.

## Building the Godot editor

Compiling the editor is done by calling SCons from the Godot
root directory with the following arguments:

```
scons platform=android arch=arm32 production=yes target=editor
scons platform=android arch=arm64 production=yes target=editor
scons platform=android arch=x86_32 production=yes target=editor
scons platform=android arch=x86_64 production=yes target=editor generate_android_binaries=yes
```

- You can add the dev_build=yes parameter to generate a dev build of the Godot editor.
- You can add the debug_symbols=yes parameters to include the debug symbols in the generated build.

Note that you can include separate_debug_symbols=yes to the last architecture you're building, to generate the debug symbols in a separate *-native-debug-symbols.zip file.
- You can skip certain architectures depending on your target device to speed up compilation.

Remember to add generate_android_binaries=yes to the last architecture you're building, so that binaries are generated after the build.

The resulting binaries will be located under bin/android_editor_builds/.

## Removing the Editor binaries

You can use the following commands to remove the generated editor binaries:

```
 cd platform/android/java
 # On Windows
.\gradlew clean
# On Linux and macOS
./gradlew clean
```

## Installing the Godot editor APK

With an Android device with Developer Options enabled, connect the Android device to your computer via its charging cable to a USB/USB-C port.
Open up a Terminal/Command Prompt and run the following commands from the root directory with the following arguments:

```
adb install ./bin/android_editor_builds/android_editor-android-debug.apk
```

## Troubleshooting

### Platform doesn't appear in SCons

Double-check that you've set the ANDROID_HOME
environment variable. This is required for the platform to appear in SCons'
list of detected platforms.
See Setting up the buildsystem
for more information.

### Application not installed

Android might complain the application is not correctly installed.
If so:

- Check that the debug keystore is properly generated.
- Check that the jarsigner executable is from JDK 8.

If it still fails, open a command line and run logcat [https://developer.android.com/studio/command-line/logcat]:

```
adb logcat
```

Then check the output while the application is installed;
the error message should be presented there.
Seek assistance if you can't figure it out.

### Application exits immediately

If the application runs but exits immediately, this might be due to
one of the following reasons:

- Make sure to use export templates that match your editor version; if
you use a new Godot version, you have to update the templates too.
- libgodot_android.so is not in libs//
where  is the device's architecture.
- The device's architecture does not match the exported one(s).
Make sure your templates were built for that device's architecture,
and that the export settings included support for that architecture.

In any case, adb logcat should also show the cause of the error.
# Compiling for iOS

See also

This page describes how to compile iOS export template binaries from source.
If you're looking to export your project to iOS instead, read Exporting for iOS.

## Requirements

- Python 3.9+ [https://www.python.org/downloads/macos/].
- SCons 4.4+ [https://scons.org/pages/download.html] build system.
- Xcode [https://apps.apple.com/us/app/xcode/id497799835].
Launch Xcode once and install iOS support. If you have already launched
Xcode and need to install iOS support, go to Xcode -> Settings... -> Platforms.
Go to Xcode -> Settings... -> Locations -> Command Line Tools and select
an installed version. Even if one is already selected, re-select it.
- Download and follow README instructions to build a static .xcframework
from the MoltenVK SDK [https://github.com/KhronosGroup/MoltenVK#fetching-moltenvk-source-code].

Note

If you have Homebrew [https://brew.sh/] installed, you can easily
install SCons using the following command:

```
brew install scons
```

Installing Homebrew will also fetch the Command Line Tools
for Xcode automatically if you don't have them already.

Similarly, if you have MacPorts [https://www.macports.org/]
installed, you can easily install SCons using the
following command:

```
sudo port install scons
```

See also

To get the Godot source code for compiling, see
Getting the source.

For a general overview of SCons usage for Godot, see
Introduction to the buildsystem.

## Compiling

Open a Terminal, go to the root folder of the engine source code and type
the following to compile a debug build:

```
scons platform=ios target=template_debug generate_bundle=yes
```

To compile a release build:

```
scons platform=ios target=template_release generate_bundle=yes
```

To create an Xcode project like in the official builds, you need to use the
template located in misc/dist/ios_xcode. The release and debug libraries
should be placed in libgodot.ios.debug.xcframework and
libgodot.ios.release.xcframework respectively. This process can be automated
by using the generate_bundle=yes option on the last SCons command used to
build export templates (so that all binaries can be included).

The MoltenVK static .xcframework folder must also be placed in the
ios_xcode folder once it has been created. MoltenVK is always statically
linked on iOS; there is no dynamic linking option available, unlike macOS.

Warning

The iOS simulator only supports the Compatibility renderer.

Apple Silicon Macs can run iOS apps natively, so you can run exported iOS projects
directly on an Apple Silicon Mac without iOS simulator limitations.

## Run

To run on a device, follow these instructions:
Exporting for iOS.

iOS exports can run directly on an Apple Silicon Mac. To run exported iOS project
on Mac, open exported project in Xcode and select My Mac in the Run Destinations
dropdown.

## Troubleshooting

### Fatal error: 'cstdint' file not found

If you get a compilation error of this form early on, it's likely because
the Xcode command line tools installation needs to be repaired after
a macOS or Xcode update:

```
./core/typedefs.h:45:10: fatal error: 'cstdint' file not found
45 | #include 
   |          ^~~~~~~~~
```

Run these two commands to reinstall Xcode command line tools
(enter your administrator password as needed):

```
sudo rm -rf /Library/Developer/CommandLineTools
sudo xcode-select --install
```

If it still does not work, try updating Xcode from the Mac App Store and try again.
# Compiling for visionOS

See also

This page describes how to compile visionOS export template binaries from source.
If you're looking to export your project to visionOS instead, see Exporting for visionOS.

Compiling instructions for visionOS are currently identical to
Compiling for iOS, except you should replace instances of
platform=ios with platform=visionos in the SCons options.
See the linked page for details.
# Compiling for the Web

See also

This page describes how to compile HTML5 editor and export template binaries from source.
If you're looking to export your project to HTML5 instead, read Exporting for the Web.

## Requirements

To compile export templates for the Web, the following is required:

- Emscripten 4.0.0+ [https://emscripten.org].
- Python 3.9+ [https://www.python.org/].
- SCons 4.4+ [https://scons.org/pages/download.html] build system.

See also

To get the Godot source code for compiling, see
Getting the source.

For a general overview of SCons usage for Godot, see
Introduction to the buildsystem.

## Building export templates

Before starting, confirm that emcc is available in your PATH. This is
usually configured by the Emscripten SDK, e.g. when invoking emsdk activate
and source ./emsdk_env.sh/emsdk_env.bat.

Open a terminal and navigate to the root directory of the engine source code.
Then instruct SCons to build the Web platform. Specify target as
either template_release for a release build or template_debug for a debug build:

```
scons platform=web target=template_release
scons platform=web target=template_debug
```

By default, the JavaScriptBridge singleton will be built
into the engine. Official export templates also have the JavaScript singleton
enabled. Since eval() calls can be a security concern, the
javascript_eval option can be used to build without the singleton:

```
scons platform=web target=template_release javascript_eval=no
scons platform=web target=template_debug javascript_eval=no
```

By default, WebWorker threads support is enabled. To disable it and only use a single thread,
the threads option can be used to build the web template without threads support:

```
scons platform=web target=template_release threads=no
scons platform=web target=template_debug threads=no
```

The engine will now be compiled to WebAssembly by Emscripten. Once finished,
the resulting file will be placed in the bin subdirectory. Its name is
godot.web.template_release.wasm32.zip for release or godot.web.template_debug.wasm32.zip
for debug.

Finally, rename the zip archive to web_release.zip for the
release template:

```
mv bin/godot.web.template_release.wasm32.zip bin/web_release.zip
```

And web_debug.zip for the debug template:

```
mv bin/godot.web.template_debug.wasm32.zip bin/web_debug.zip
```

## GDExtension

The default export templates do not include GDExtension support for
performance and compatibility reasons. See the
export page for more info.

You can build the export templates using the option dlink_enabled=yes
to enable GDExtension support:

```
scons platform=web dlink_enabled=yes target=template_release
scons platform=web dlink_enabled=yes target=template_debug
```

Once finished, the resulting file will be placed in the bin subdirectory.
Its name will have _dlink added.

Finally, rename the zip archives to web_dlink_release.zip and
web_dlink_release.zip for the release template:

```
mv bin/godot.web.template_release.wasm32.dlink.zip bin/web_dlink_release.zip
mv bin/godot.web.template_debug.wasm32.dlink.zip bin/web_dlink_debug.zip
```

## Building the editor

It is also possible to build a version of the Godot editor that can run in the
browser. The editor version is not recommended
over the native build. You can build the editor with:

```
scons platform=web target=editor
```

Once finished, the resulting file will be placed in the bin subdirectory.
Its name will be godot.web.editor.wasm32.zip. You can upload the
zip content to your web server and visit it with your browser to use the editor.

Refer to the export page for the web
server requirements.

Tip

The Godot repository includes a
Python script to host a local web server [https://raw.githubusercontent.com/godotengine/godot/master/platform/web/serve.py].
This can be used to test the web editor locally.

After compiling the editor, extract the ZIP archive that was created in the
bin/ folder, then run the following command in the Godot repository
root:

```
# You may need to replace `python` with `python3` on some platforms.
python platform/web/serve.py
```

This will serve the contents of the bin/ folder and open the default web
browser automatically. In the page that opens, access godot.editor.html
and you should be able to test the web editor this way.

Note that for production use cases, this Python-based web server should not
be used. Instead, you should use an established web server such as Apache or
nginx.
# Cross-compiling for iOS on Linux

The procedure for this is somewhat complex and requires a lot of steps,
but once you have the environment properly configured you can
compile Godot for iOS anytime you want.

## Disclaimer

While it is possible to compile for iOS on a Linux environment, Apple is
very restrictive about the tools to be used (especially hardware-wise),
allowing pretty much only their products to be used for development. So
this is not official. However, in 2010 Apple said they relaxed some of the
App Store review guidelines [https://developer.apple.com/app-store/review/guidelines/]
to allow any tool to be used, as long as the resulting binary does not
download any code, which means it should be OK to use the procedure
described here and cross-compiling the binary.

## Requirements

- XCode with the iOS SDK [https://developer.apple.com/download/all/?q=Xcode]
(you must be logged into an Apple ID to download Xcode).
- Clang >= 3.5 [https://clang.llvm.org] for your development
machine installed and in the PATH. It has to be version >= 3.5
to target arm64 architecture.
- xar [https://mackyle.github.io/xar/] and pbzx [https://github.com/NiklasRosenstein/pbzx]
(required to extract the .xip archive Xcode comes in).

For building xar and pbzx, you may want to follow
this guide [https://gist.github.com/phracker/1944ce190e01963c550566b749bd2b54].
  - For building xar and pbzx, you may want to follow
this guide [https://gist.github.com/phracker/1944ce190e01963c550566b749bd2b54].

- cctools-port [https://github.com/tpoechtrager/cctools-port]
for the needed build tools. The procedure for building is quite
peculiar and is described below.

This also has some extra dependencies: automake, autogen, libtool.
  - This also has some extra dependencies: automake, autogen, libtool.

## Configuring the environment

### Preparing the SDK

Extract the Xcode .xip file you downloaded from Apple's developer website:

```
mkdir xcode
xar -xf /path/to/Xcode_X.x.xip -C xcode
pbzx -n Content | cpio -i
[...]
######### Blocks
```

Note that for the commands below, you will need to replace the version (x.x)
with whatever iOS SDK version you're using. If you don't know your iPhone SDK
version, you can see the JSON file inside of
Xcode.app/Contents/Developer/Platforms/iPhoneOS.platform/Developer/SDKs.

Extract the iOS SDK:

```
export IOS_SDK_VERSION="x.x"
mkdir -p iPhoneSDK/iPhoneOS${IOS_SDK_VERSION}.sdk
cp -r xcode/Xcode.app/Contents/Developer/Platforms/iPhoneOS.platform/Developer/SDKs/iPhoneOS.sdk/* iPhoneSDK/iPhoneOS${IOS_SDK_VERSION}.sdk
cp -r xcode/Xcode.app/Contents/Developer/Toolchains/XcodeDefault.xctoolchain/usr/include/c++/* iPhoneSDK/iPhoneOS${IOS_SDK_VERSION}.sdk/usr/include/c++
fusermount -u xcode
```

Pack the SDK so that cctools can use it:

```
cd iPhoneSDK
tar -cf - * | xz -9 -c - > iPhoneOS${IOS_SDK_VERSION}.sdk.tar.xz
```

### Toolchain

Build cctools:

```
git clone https://github.com/tpoechtrager/cctools-port.git
cd cctools-port/usage_examples/ios_toolchain
./build.sh /path/iPhoneOS${IOS_SDK_VERSION}.sdk.tar.xz arm64
```

Copy the tools to a nicer place. Note that the SCons scripts for
building will look under usr/bin inside the directory you provide
for the toolchain binaries, so you must copy to such subdirectory, akin
to the following commands:

```
mkdir -p "$HOME/iostoolchain/usr"
cp -r target/bin "$HOME/iostoolchain/usr/"
```

Now you should have the iOS toolchain binaries in
$HOME/iostoolchain/usr/bin.

## Compiling Godot for iPhone

Once you've done the above steps, you should keep two things in your
environment: the built toolchain and the iPhoneOS SDK directory. Those
can stay anywhere you want since you have to provide their paths to the
SCons build command.

For the iPhone platform to be detected, you need the OSXCROSS_IOS
environment variable defined to anything.

```
export OSXCROSS_IOS="anything"
```

Now you can compile for iPhone using SCons like the standard Godot
way, with some additional arguments to provide the correct paths:

```
scons platform=ios arch=arm64 target=template_release IOS_SDK_PATH="/path/to/iPhoneSDK" IOS_TOOLCHAIN_PATH="/path/to/iostoolchain" ios_triple="arm-apple-darwin11-"
```
# Compiling with .NET

## Requirements

- .NET SDK 8.0+ [https://dotnet.microsoft.com/download]
You can use dotnet --info to check which .NET SDK versions are installed.

## Enable the .NET module

Note

C# support for Godot has historically used the
Mono [https://www.mono-project.com/] runtime instead of the
.NET Runtime [https://github.com/dotnet/runtime] and internally
many things are still named mono instead of dotnet or
otherwise referred to as mono.

By default, the .NET module is disabled when building. To enable it, add the
option module_mono_enabled=yes to the SCons command line, while otherwise
following the instructions for building the desired Godot binaries.

## Generate the glue

Parts of the sources of the managed libraries are generated from the ClassDB.
These source files must be generated before building the managed libraries.
They can be generated by any .NET-enabled Godot editor binary by running it with
the parameters --headless --generate-mono-glue followed by the path to an
output directory.
This path must be modules/mono/glue in the Godot directory:

```
 --headless --generate-mono-glue modules/mono/glue
```

This command will tell Godot to generate the C# bindings for the Godot API at
modules/mono/glue/GodotSharp/GodotSharp/Generated, and the C# bindings for
the editor tools at modules/mono/glue/GodotSharp/GodotSharpEditor/Generated.
Once these files are generated, you can build Godot's managed libraries for all
the desired targets without having to repeat this process.

 refers to the editor binary you compiled with the .NET module
enabled. Its exact name will differ based on your system and configuration, but
should be of the form bin/godot..editor..mono, e.g.
bin/godot.linuxbsd.editor.x86_64.mono or
bin/godot.windows.editor.x86_32.mono.exe. Be especially aware of the
.mono suffix! If you've previously compiled Godot without .NET support, you
might have similarly named binaries without this suffix. These binaries can't be
used to generate the .NET glue.

Note

The glue sources must be regenerated every time the ClassDB-registered
API changes. That is, for example, when a new method is registered to
the scripting API or one of the parameters of such a method changes.
Godot will print an error at startup if there is an API mismatch
between ClassDB and the glue sources.

## Building the managed libraries

Once you have generated the .NET glue, you can build the managed libraries with
the build_assemblies.py script:

```
./modules/mono/build_scripts/build_assemblies.py --godot-output-dir=./bin
```

If everything went well, the GodotSharp directory, containing the managed
libraries, should have been created in the bin directory.

Note

By default, all development builds share a version number, which can
cause some issues with caching of the NuGet packages. To solve this
issue either use GODOT_VERSION_STATUS to give every build a unique
version or delete GodotNuGetFallbackFolder after every build to
clear the package cache.

Unlike "classical" Godot builds, when building with the .NET module enabled
(and depending on the target platform), a data directory may be created both
for the editor and for exported projects. This directory is important for
proper functioning and must be distributed together with Godot.
More details about this directory in
Data directory.

### Build Platform

Provide the --godot-platform= argument to control for which
platform specific the libraries are built. Omit this argument to build for the
current system.

This currently only controls the inclusion of the support for Visual Studio as
an external editor, the libraries are otherwise identical.

### NuGet packages

The API assemblies, source generators, and custom MSBuild project SDK are
distributed as NuGet packages. This is all transparent to the user, but it can
make things complicated during development.

In order to use Godot with a development version of those packages, a local
NuGet source must be created where MSBuild can find them.

First, pick a location for the local NuGet source. If you don't have a
preference, create an empty directory at one of these recommended locations:

- On Windows, C:\Users\\MyLocalNugetSource
- On Linux, *BSD, etc., ~/MyLocalNugetSource

This path is referred to later as .

After picking a directory, run this .NET CLI command to configure NuGet to use
your local source:

```
dotnet nuget add source  --name MyLocalNugetSource
```

When you run the build_assemblies.py script, pass  to
the --push-nupkgs-local option:

```
./modules/mono/build_scripts/build_assemblies.py --godot-output-dir ./bin --push-nupkgs-local 
```

This option ensures the packages will be added to the specified local NuGet
source and that conflicting versions of the package are removed from the NuGet
cache. It's recommended to always use this option when building the C# solutions
during development to avoid mistakes.

### Building without depending on deprecated features (NO_DEPRECATED)

When building Godot without deprecated classes and functions, i.e. the deprecated=no
argument for scons, the managed libraries must also be built without dependencies to deprecated code.
This is done by passing the --no-deprecated argument:

```
./modules/mono/build_scripts/build_assemblies.py --godot-output-dir ./bin --push-nupkgs-local  --no-deprecated
```

### Double Precision Support (REAL_T_IS_DOUBLE)

When building Godot with double precision support, i.e. the precision=double
argument for scons, the managed libraries must be adjusted to match by passing
the --precision=double argument:

```
./modules/mono/build_scripts/build_assemblies.py --godot-output-dir ./bin --push-nupkgs-local  --precision=double
```

## Examples

### Example (Windows)

```
# Build editor binary
scons platform=windows target=editor module_mono_enabled=yes
# Build export templates
scons platform=windows target=template_debug module_mono_enabled=yes
scons platform=windows target=template_release module_mono_enabled=yes
# Generate glue sources
bin/godot.windows.editor.x86_64.mono --headless --generate-mono-glue modules/mono/glue
# Build .NET assemblies
./modules/mono/build_scripts/build_assemblies.py --godot-output-dir ./bin --push-nupkgs-local  --godot-platform=windows
```

### Example (Linux, *BSD)

```
# Build editor binary
scons platform=linuxbsd target=editor module_mono_enabled=yes
# Build export templates
scons platform=linuxbsd target=template_debug module_mono_enabled=yes
scons platform=linuxbsd target=template_release module_mono_enabled=yes
# Generate glue sources
bin/godot.linuxbsd.editor.x86_64.mono --headless --generate-mono-glue modules/mono/glue
# Generate binaries
./modules/mono/build_scripts/build_assemblies.py --godot-output-dir ./bin --push-nupkgs-local  --godot-platform=linuxbsd
```

## Data directory

The data directory is a dependency for Godot binaries built with the .NET module
enabled. It contains important files for the correct functioning of Godot. It
must be distributed together with the Godot executable.

### Editor

The name of the data directory for the Godot editor will always be
GodotSharp. This directory contains an Api subdirectory with the Godot
API assemblies and a Tools subdirectory with the tools required by the
editor, like the GodotTools assemblies and its dependencies.

On macOS, if the Godot editor is distributed as a bundle, the GodotSharp
directory may be placed in the .app/Contents/Resources/
directory inside the bundle.

### Export templates

The data directory for exported projects is generated by the editor during the
export. It is named data__, where  is the
application name as specified in the project setting application/config/name
and  is the current architecture of the export.

In the case of multi-architecture exports multiple such data directories will be
generated.

## Command-line options

The following is the list of command-line options available when building with
the .NET module:

- module_mono_enabled=yes | no

Build Godot with the .NET module enabled.
  - Build Godot with the .NET module enabled.
# Compiling with PCK encryption key

The export dialog gives you the option to encrypt your PCK file with a 256-bit
AES key when releasing your project. This will make sure your scenes, scripts
and other resources are not stored in plain text and can not easily be ripped
by some script kiddie.

Of course, the key needs to be stored in the binary, but if it's compiled,
optimized and without symbols, it would take some effort to find it.

For this to work, you need to build the export templates from source,
with that same key.

Warning

This will not work if you use official, precompiled export templates.
It is absolutely required to compile your own export templates to use
PCK encryption.

## Step by step

1. Generate a 256-bit AES key in hexadecimal format. You can use the aes-256-cbc variant from
this service [https://asecuritysite.com/encryption/keygen].
Alternatively, you can generate it yourself using
OpenSSL [https://www.openssl.org/] command-line tools:
openssl rand -hex 32 > godot.gdkey

The output in godot.gdkey should be similar to:
# NOTE: Do not use the key below! Generate your own key instead.
aeb1bc56aaf580cc31784e9c41551e9ed976ecba10d315db591e749f3f64890f

You can generate the key without redirecting the output to a file, but
that way you can minimize the risk of exposing the key.
2. Set this key as environment variable in the console that you will use to
compile Godot, like this:

Linux/macOS

export SCRIPT_AES256_ENCRYPTION_KEY="your_generated_key"

Windows (cmd)

set SCRIPT_AES256_ENCRYPTION_KEY=your_generated_key

Windows (PowerShell)

$env:SCRIPT_AES256_ENCRYPTION_KEY="your_generated_key"

Note that the commands suggested above do not persist the variables
across terminal sessions.
3. Compile Godot export templates and set them as custom export templates
in the export preset options. If the environment variable is set correctly,
the following message is printed at the beginning of compilation:
*** IMPORTANT: Compiling Godot with custom `SCRIPT_AES256_ENCRYPTION_KEY` set as environment variable.
*** Make sure to use templates compiled with this key when exporting a project with encryption.
4. Set the encryption key in the Encryption tab of the export preset:
5. Add filters for the files/folders to encrypt. By default, include filters
are empty and nothing will be encrypted.
6. Export the project. The project should run with the files encrypted now.

## Troubleshooting

If you get an error like below, it means the key wasn't properly included in
your Godot build. Godot is encrypting PCK file during export, but can't read
it at runtime.

```
ERROR: open_and_parse: Condition "String::md5(md5.digest) != String::md5(md5d)" is true. Returning: ERR_FILE_CORRUPT
   At: core/io/file_access_encrypted.cpp:103
```
# Optimizing a build for size

## Rationale

Sometimes, it is desired to optimize a build for size rather than speed.
This means not compiling unused functions from the engine, as well as using
specific compiler flags to aid on decreasing build size.
Common situations include creating builds for mobile and Web platforms.

This tutorial aims to give an overview on different methods to create
a smaller binary. Before continuing, it is recommended to read the previous tutorials
on compiling Godot for each platform.

The options below are listed from the most important (greatest size savings)
to the least important (lowest size savings).

## Stripping binaries

- Space savings: Very high
- Difficulty: Easy
- Performed in official builds: Yes

If you build Windows (MinGW), Linux or macOS binaries from source, remember to
strip debug symbols from binaries by installing the strip package from your
distribution then running:

```
strip path/to/godot.binary
```

On Windows, strip.exe is included in most MinGW toolchain setups.

This will reduce the size of compiled binaries by a factor between 5× and 10×.
The downside is that crash backtraces will no longer provide accurate information
(which is useful for troubleshooting the cause of a crash).
C++ profilers will also no longer be able to display
function names (this does not affect the built-in GDScript profiler).

Note

The above command will not work on Windows binaries compiled with MSVC
and platforms such as Android and Web. Instead, pass debug_symbols=no
on the SCons command line when compiling.

## Compiling with link-time optimization

- Space savings: High
- Difficulty: Easy
- Performed in official builds: Yes

Enabling link-time optimization produces more efficient binaries, both in
terms of performance and file size. It works by eliminating duplicate
template functions and unused code. It can currently be used with the GCC
and MSVC compilers:

```
scons target=template_release lto=full
```

Linking becomes much slower and more RAM-consuming with this option,
so it should be used only for release builds. You need to have at least
8 GB of RAM available for successful linking with LTO enabled. Since the operating
system and programs will take up some RAM, in practice, you need 12 GB of RAM
installed in your system (preferably 16 GB) to compile Godot with LTO enabled.

## Optimizing for size instead of speed

- Space savings: High
- Difficulty: Easy
- Performed in official builds: Yes, but only for web builds

It is possible to compile Godot using size optimizations (instead of speed).
To enable this, set the optimize flag to size:

```
scons target=template_release optimize=size
```

Some platforms such as WebAssembly already use this mode by default.

Godot 4.5 introduced the size_extra option, which can further reduce size.

```
scons target=template_release optimize=size_extra
```

## Detecting used features from the current project and disabling unused features

- Space savings: Moderate to high depending on project
- Difficulty: Easy to medium depending on project
- Performed in official builds: No

Godot features an Using the engine compilation configuration editor tool that can detect
the features used in the current project and create a build profile. Once saved,
this build profile can then be passed to SCons when compiling custom export templates:

```
scons target=template_release build_profile=/path/to/profile.gdbuild
```

Note that for certain projects, the feature detection may be too aggressive and disable
features that are actually needed at runtime. This can occur if certain features are used
in a way that their usage cannot be detected statically (such as a script being procedurally
created and run at runtime).

More specific features can be disabled by following the sections below, but remember
that many of them are automatically detected by the engine compilation configuration detector.

## Disabling advanced text server

- Space savings: High
- Difficulty: Easy
- Performed in official builds: No

By default, Godot uses an advanced text server with the support for the
following features:

- Right-to-left typesetting and complex scripts, required to write languages
such as Arabic and Hebrew.
- Font ligatures and OpenType features (such as small capitals, fractions and
slashed zero).

Godot provides a fallback text server that isn't compiled by default. This text
server can be used as a lightweight alternative to the default advanced text
server:

```
scons target=template_release module_text_server_adv_enabled=no module_text_server_fb_enabled=yes
```

If you only intend on supporting Latin, Greek and Cyrillic-based languages in
your project, the fallback text server should suffice.

This fallback text server can also process large amounts of text more quickly
than the advanced text server. This makes the fallback text server a good fit
for mobile/web projects.

Note

Remember to always pass module_text_server_fb_enabled=yes when using
module_text_server_adv_enabled=no. Otherwise, the compiled binary won't
contain any text server, which means no text will be displayed at all when
running the project.

## Disabling 3D

- Space savings: Moderate
- Difficulty: Easy
- Performed in official builds: No

For 2D games, having the whole 3D engine available usually makes no sense.
Because of this, there is a build flag to disable it:

```
scons target=template_release disable_3d=yes
```

Tools must be disabled in order to use this flag, as the editor is not designed
to operate without 3D support. Without it, the binary size can be reduced
by about 15%.

## Disabling advanced GUI objects

- Space savings: Moderate
- Difficulty: Easy
- Performed in official builds: No

Most small games don't require complex GUI controls such as Tree, ItemList,
TextEdit or GraphEdit. They can be disabled using a build flag:

```
scons target=template_release disable_advanced_gui=yes
```

This is everything that will be disabled:

- AcceptDialog
- CharFXTransform
- CodeEdit
- CodeHighlighter
- ColorPicker
- ColorPickerButton
- ConfirmationDialog
- FileDialog
- FoldableContainer
- FoldableGroup
- GraphEdit
- GraphElement
- GraphFrame
- GraphNode
- HSplitContainer
- MenuBar
- MenuButton
- OptionButton
- PopupMenu (will make all popup menus unavailable in code for classes that use them,
like LineEdit, even though those classes are still available)
- RichTextEffect
- RichTextLabel
- SpinBox
- SplitContainer
- SubViewportContainer
- SyntaxHighlighter
- TextEdit
- Tree
- TreeItem
- VSplitContainer

## Disabling physics engines

- Space savings: Low to moderate
- Difficulty: Easy
- Performed in official builds: No

If your 3D project uses Jolt Physics, you can disable GodotPhysics3D at compile-time as
it will never be used:

```
scons target=template_release module_godot_physics_3d_enabled=no
```

Inversely, if your 3D project uses GodotPhysics3D, you can disable Jolt Physics at compile-time:

```
scons target=template_release module_jolt_enabled=no
```

If your project uses 3D rendering but not physics (or 2D rendering but not physics),
you can also disable 2D or 3D physics entirely. Most 3D projects can take advantage
of this, as they don't make use of 2D physics:

```
scons target=template_release disable_physics_2d=yes
```

```
scons target=template_release disable_physics_3d=yes
```

## Disabling unwanted modules

- Space savings: Very low to moderate depending on modules
- Difficulty: Medium to hard depending on modules
- Performed in official builds: No

A lot of Godot's functions are offered as modules.
You can see a list of modules with the following command:

```
scons --help
```

The list of modules that can be disabled will appear, together with all
build options. If you are working on a simple 2D game, you could disable
a lot of them:

```
scons target=template_release module_astcenc_enabled=no module_basis_universal_enabled=no module_bcdec_enabled=no module_bmp_enabled=no module_camera_enabled=no module_csg_enabled=no module_dds_enabled=no module_enet_enabled=no module_etcpak_enabled=no module_fbx_enabled=no module_gltf_enabled=no module_gridmap_enabled=no module_hdr_enabled=no module_interactive_music_enabled=no module_jsonrpc_enabled=no module_ktx_enabled=no module_mbedtls_enabled=no module_meshoptimizer_enabled=no module_mp3_enabled=no module_mobile_vr_enabled=no module_msdfgen_enabled=no module_multiplayer_enabled=no module_noise_enabled=no module_navigation_2d_enabled=no module_navigation_3d_enabled=no module_ogg_enabled=no module_openxr_enabled=no module_raycast_enabled=no module_regex_enabled=no module_svg_enabled=no module_tga_enabled=no module_theora_enabled=no module_tinyexr_enabled=no module_upnp_enabled=no module_vhacd_enabled=no module_vorbis_enabled=no module_webrtc_enabled=no module_websocket_enabled=no module_webxr_enabled=no module_zip_enabled=no
```

If this proves not to work for your use case, you should review the list of
modules and see which ones you actually still need for your game (e.g. you might
want to keep networking-related modules, regex support,
mp3/ogg/vorbis to play music, or theora to play videos).

Alternatively, you can supply a list of disabled modules by creating
custom.py at the root of the source, with the contents similar to the
following:

custom.py
```python
module_astcenc_enabled = "no"
module_basis_universal_enabled = "no"
module_bcdec_enabled = "no"
module_bmp_enabled = "no"
module_camera_enabled = "no"
module_csg_enabled = "no"
module_dds_enabled = "no"
module_enet_enabled = "no"
module_etcpak_enabled = "no"
module_fbx_enabled = "no"
module_gltf_enabled = "no"
module_gridmap_enabled = "no"
module_hdr_enabled = "no"
module_interactive_music_enabled = "no"
module_jsonrpc_enabled = "no"
module_ktx_enabled = "no"
module_mbedtls_enabled = "no"
module_meshoptimizer_enabled = "no"
module_mp3_enabled = "no"
module_mobile_vr_enabled = "no"
module_msdfgen_enabled = "no"
module_multiplayer_enabled = "no"
module_noise_enabled = "no"
module_navigation_2d_enabled = "no"
module_navigation_3d_enabled = "no"
module_ogg_enabled = "no"
module_openxr_enabled = "no"
module_raycast_enabled = "no"
module_regex_enabled = "no"
module_svg_enabled = "no"
module_tga_enabled = "no"
module_theora_enabled = "no"
module_tinyexr_enabled = "no"
module_upnp_enabled = "no"
module_vhacd_enabled = "no"
module_vorbis_enabled = "no"
module_webrtc_enabled = "no"
module_websocket_enabled = "no"
module_webxr_enabled = "no"
module_zip_enabled = "no"
```

See also

Overriding the build options.

## Optimizing the distribution of your project

### Desktop

Note

This section is only relevant when distributing the files on a desktop
platform that doesn't perform its own compression or packing. As such, this
advice is relevant when you distribute ZIP archives on itch.io or GitHub
Releases.

Platforms like Steam already apply their own compression scheme, so you
don't need to create a ZIP archive to distribute files in the first place.

As an aside, you can look into optimizing the distribution of your project itself.
This can be done even without recompiling the export template.

7-Zip [https://7-zip.org/] can be used to create ZIP archives that are more
efficient than usual, while remaining compatible with every ZIP extractor
(including Windows' own built-in extractor). ZIP size reduction in a large
project can reach dozens of megabytes compared to a typical ZIP compressor,
although average savings are in the 1-5 MB range. Creating this ZIP archive will
take longer than usual, but it will extract just as fast as any other ZIP
archive.

When using the 7-Zip GUI, this is done by creating a ZIP archive with the Ultra
compression mode. When using the command line, this is done using the following
command:

```
7z a -mx9 my_project.zip folder_containing_executable_and_pck
```

### Web

Enabling gzip or Brotli compression for all file types from the web export
(especially the .wasm and .pck) can reduce the download size
significantly, leading to faster loading times, especially on slow connections.

Creating precompressed gzip or Brotli files with a high compression level can be
even more efficient, as long as the web server is configured to serve those
files when they exist. When supported, Brotli should be preferred over gzip as
it has a greater potential for file size reduction.

See Serving the files for instructions.
# Debugging

This section contains pages that provide guidance if you're looking at the
engine code trying to find an underlying issue or an optimization possibility.

- Using sanitizers
- Debugging on macOS
- Vulkan

## Debugging the editor

When working on the Godot editor keep in mind that by default the executable
will start in the Project Manager mode. Opening a project from the Project
Manager spawns a new process, which stops the debugging session. To avoid that
you should launch directly into the project using -e and --path launch
options.

For example, using gdb directly, you may do this:

```
gdb godot
> run -e --path ~/myproject
```

You can also run the editor directly from your project's folder. In that case,
only the -e option is required.

```
cd ~/myproject
gdb godot
> run -e
```

You can learn more about these launch options and other command line arguments
in the command line tutorial.

If you're using a code editor or an IDE to debug Godot, check out our
configuration guides, which cover the setup
process for building and debugging with your particular editor.
# Using sanitizers

## What are sanitizers?

Sanitizers are static instrumentation tools that help find bugs that traditional
debuggers usually cannot catch. This is particularly useful when combined with
Unit testing in continuous integration.

Sanitizers can be used on Windows, macOS and Linux by using the Clang (LLVM),
GCC or Visual Studio compilers.
Certain platforms
may also have their own sanitizers available.
In situations where a single sanitizer is provided by several different compilers,
remember that their output and behavior will differ slightly.

## Using sanitizers on Godot

Sanitizers require recompiling the binary. This means you cannot use
official Godot binaries to run sanitizers.

When compiling with any of the sanitizers enabled,
the resulting binary will have the .san suffix added to its name to
distinguish it from a binary without sanitizers.

There is a performance impact as many additional runtime checks need to be
performed. Memory utilization will also increase. It is possible to enable
certain combinations of multiple sanitizers in a single build. Beware of the
performance impact when using multiple sanitizers at once though, as the
resulting binary may be excessively slow.

Certain options can be passed to sanitizers without having to recompile the
binary using environment variables.

## Address sanitizer (ASAN)

- Available in Clang and GCC.
- Supported platforms: Linux, macOS, Windows (Visual Studio), Web
- Clang ASAN documentation [https://clang.llvm.org/docs/AddressSanitizer.html]

The address sanitizer is generally the most frequently used sanitizer. It can
diagnose issues such as buffer overruns and out-of-bounds access. If the engine
crashes with a message such as free(): invalid pointer, this is typically
the result of a buffer overrun. (This message is printed by the C runtime, not
Godot.)

In certain situations (such as detecting uninitialized memory reads),
the address sanitizer doesn't suffice. The Memory sanitizer (MSAN)
should be used instead.

It is also possible to detect use-after-return situations by specifying the
ASAN_OPTIONS=detect_stack_use_after_return=1 environment variable before
running Godot (not when compiling it). This increases the address sanitizer's
runtime overhead, so only enable this feature when you actually need it.

To enable the address sanitizer in a Godot build, pass the use_asan=yes
SCons option when compiling. Enabling ASAN generally makes the resulting binary
about 2× slower.

Warning

Due to a design decision [https://stackoverflow.com/questions/36971902/why-cant-clang-enable-all-sanitizers/],
the address, memory and thread sanitizers are mutually exclusive. This means
you can only use one of those sanitizers in a given binary.

## Leak sanitizer (LSAN)

- Available in Clang and GCC.
- Supported platforms: Linux, Web
- Clang LSAN documentation [https://clang.llvm.org/docs/LeakSanitizer.html]

The leak sanitizer can detect memory leaks, which are situations where memory
that is no longer in use is never freed by the running program. This can
potentially lead to out-of-memory situations if the program runs for long
enough. Since Godot may run on
dedicated servers for months or
even years without a restart, it's important to fix memory leaks when they occur.

To enable the leak sanitizer in a Godot build, pass the use_lsan=yes SCons
option when compiling. Enabling LSAN only has a small performance overhead, but
the program will be much slower to exit as leak detection occurs when the
program exits.

## Memory sanitizer (MSAN)

- Available in Clang only, not GCC.
- Supported platforms: Linux
- Clang MSAN documentation [https://clang.llvm.org/docs/MemorySanitizer.html]

The memory sanitizer complements the
Address sanitizer (ASAN). Unlike the address sanitizer,
the memory sanitizer can detect uninitialized memory reads.

To enable the memory sanitizer in a Godot build, pass the use_msan=yes
SCons option when compiling. Enabling MSAN generally makes the resulting binary
about 3× slower.

Warning

Due to a design decision [https://stackoverflow.com/questions/36971902/why-cant-clang-enable-all-sanitizers/],
the address, memory and thread sanitizers are mutually exclusive. This means
you can only use one of those sanitizers in a given binary.

## Thread sanitizer (TSAN)

- Available in Clang and GCC.
- Supported platforms: Linux, macOS
- Clang TSAN documentation [https://clang.llvm.org/docs/ThreadSanitizer.html]

The thread sanitizer is used to track down race conditions related to
multithreading. A race condition is when multiple threads try to modify the same
data at the same time. Since thread scheduling can be ordered in any fashion by
the operating system, this leads to incorrect behavior that only occurs
occasionally (and can be difficult to track as a result). To prevent a race
condition, you need to add a lock to ensure only one thread can access the
shared data at a given time.

To enable the thread sanitizer in a Godot build, pass the use_tsan=yes SCons
option when compiling. Enabling TSAN generally makes the resulting binary 10×
slower, while also multiplying memory usage by an approximately 8× factor.

Warning

Due to a design decision [https://stackoverflow.com/questions/36971902/why-cant-clang-enable-all-sanitizers/],
the address, memory and thread sanitizers are mutually exclusive. This means
you can only use one of those sanitizers in a given binary.

Note

On Linux, if you stumble upon the following error:

FATAL: ThreadSanitizer: unexpected memory mapping

You may need to temporarily lower the Address Space Layout Randomization (ASLR) entropy in your system with:

```
sudo sysctl vm.mmap_rnd_bits=28
```

Or preferably disable it entirely with:

```
sudo sysctl kernel.randomize_va_space=0
```

And as soon as you are done with the thread sanitizer, increase the ASLR entropy with:

```
sudo sysctl vm.mmap_rnd_bits=32
```

Or re-enable ASLR with:

```
sudo sysctl kernel.randomize_va_space=2
```

Rebooting your machine will also revert the ASLR state to its default values.

It's important to revert the changes as soon as possible because lowering the ASLR entropy or disabling ASLR entirely can be a security risk.

## Undefined behavior sanitizer (UBSAN)

- Available in Clang and GCC.
- Supported platforms: Linux, macOS, Web
- Clang UBSAN documentation [https://clang.llvm.org/docs/UndefinedBehaviorSanitizer.html]

The undefined behavior sanitizer is used to track down situations where the
program exhibits random and unpredictable behavior. This is due to C/C++ code
that is accepted by the compiler, but is not correct. Compiling with a
different set of optimizations can also change the observed results of undefined
behavior.

To enable the undefined behavior sanitizer in a Godot build, pass the
use_ubsan=yes SCons option when compiling. Enabling UBSAN only has a small
performance overhead.

## Platform-specific sanitizers

### Web

When compiling for the Web,
there are 2 additional sanitizer SCons options available:

- use_assertions=yes enables runtime Emscripten assertions, which can catch
various issues.
- use_safe_heap=yes enables Emscripten's SAFE_HEAP sanitizer [https://emscripten.org/docs/debugging/Sanitizers.html].
It provides similar functionality to ASAN, but it focuses on issues that
are specific to WebAssembly. SAFE_HEAP is not guaranteed to be compatible
with ASAN and UBSAN in the same binary, so you may have to build it separately.
# Debugging on macOS

## Debugging Godot editor

Attaching a debugger to the signed macOS process requires the "com.apple.security.get-task-allow" entitlement, which is not enabled by default, since apps can't be notarized as long as it is enabled.
If you want to debug an official build of the editor it should be re-signed with the proper entitlements.

Create an editor.entitlements text file with the following contents:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">

    
        com.apple.security.cs.allow-dyld-environment-variables
        
        com.apple.security.cs.allow-jit
        
        com.apple.security.cs.allow-unsigned-executable-memory
        
        com.apple.security.cs.disable-executable-page-protection
        
        com.apple.security.cs.disable-library-validation
        
        com.apple.security.device.audio-input
        
        com.apple.security.device.camera
        
        com.apple.security.get-task-allow
        
    

```

Then use the following command to re-sign the editor:

```gdscript
codesign -s - --deep --force --options=runtime --entitlements ./editor.entitlements ./path/to/Godot.app
```

## Debugging exported project

To allow debugging, select the codesign\debugging (com.apple.security.get-task-allow) entitlement during the export. When it is selected, notarization is not supported and should be disabled.
# Vulkan

- Validation layers
# Validation layers

Validation layers enable developers to verify their application's correct use of
the Vulkan API. Validation layers can be enabled in both debug and release
builds, including in exported projects.

Note

Enabling validation layers has a performance impact, so only enable them
when you actually need the output to debug the application.

## Windows

Install the Vulkan SDK https://vulkan.lunarg.com/sdk/home, which contains
validation layers as part of its default installation. No need to enable any
optional features in the installer; installing the core Vulkan SDK suffices. You
don't need to reboot after installing the SDK, but you may need to close and
reopen your current terminal.

After installing the Vulkan SDK, run Godot with the --gpu-validation
command line argument. You can also specify
--gpu-abort which will make Godot quit as soon as a validation error happens.
This can prevent your system from freezing if a validation error occurs.

## macOS

Warning

Official Godot macOS builds do not support validation layers, as these
are statically linked against the Vulkan SDK. Dynamic linking must be used
instead.

In practice, this means that using validation layers on macOS requires
you to use a Godot build compiled with the use_volk=yes SCons option.
Compiling for macOS. If testing validation layers on an exported
project, you must recompile the export template and specify it as a custom
export template in your project's macOS export preset.

Install the Vulkan SDK https://vulkan.lunarg.com/sdk/home, which contains
validation layers as part of its default installation. No need to enable any
optional features in the installer; installing the core Vulkan SDK suffices. You
don't need to reboot after installing the SDK, but you may need to close and
reopen your current terminal.

After installing the Vulkan SDK, run a Godot binary that was compiled with
use_volk=yes SCons option. Specify the --gpu-validation
command line argument.
You can also specify --gpu-abort which will make Godot quit as soon
as a validation error happens. This can prevent your system from freezing
if a validation error occurs.

## Linux, *BSD

Install Vulkan validation layers from your distribution's repositories:

```
vulkan-validation-layers
```

```
pacman -S vulkan-validation-layers
```

```
apt install vulkan-validationlayers
```

```
dnf install vulkan-validation-layers
```

```
pkg install graphics/vulkan-validation-layers
```

```
emerge -an media-libs/vulkan-layers
```

```
urpmi vulkan-validation-layers
```

```
pkg_add graphics/vulkan-validation-layers
```

```
zypper install vulkan-validationlayers
```

```
eopkg install -c vulkan-validation-layers
```

You don't need to reboot after installing the validation layers, but you may
need to close and reopen your current terminal.

After installing the package, run Godot with the --gpu-validation
command line argument. You can also specify
--gpu-abort which will make Godot quit as soon as a validation error happens.
This can prevent your system from freezing if a validation error occurs.

## iOS

Validation layers are currently not supported on iOS.

## Web

Validation layers are not supported on the web platform, as there is no support
for Vulkan there.

## Android

After enabling validation layers on Android, a developer can see errors and
warning messages in the adb logcat output.

### Enabling validation layers

#### Build validation layers from official sources

To build Android libraries, follow the instructions on
Khronos' repository [https://github.com/KhronosGroup/Vulkan-ValidationLayers/blob/master/BUILD.md#building-on-android].
After a successful build, the libraries will be located in Vulkan-ValidationLayers/build-android/libs.

#### Copy libraries

Copy libraries from Vulkan-ValidationLayers/build-android/libs to
godot/platform/android/java/app/libs/debug/vulkan_validation_layers.

Your Godot source directory tree should look like on the example below:

```gdscript
godot
|-- platform
    |-- android
        |-- java
            |-- app
                |-- libs
                    |-- debug
                        |-- vulkan_validation_layers
                            |-- arm64-v8a
                            |-- armeabi-v7a
                            |-- x86
                            |-- x86_64
```

If the subdirectory libs/debug/vulkan_validation_layers doesn't exist, create it.

#### Compile and run the Android app

Linked validation layers are automatically loaded and enabled in Android debug builds.
You can use Godot's One-click deploy feature to quickly test your project with the validation layers enabled.
# Using C++ profilers

To optimize Godot's performance, you need to know what to optimize first.
To this end, profilers are useful tools.

Note

There is a built-in GDScript profiler in the editor,
but using a C++ profiler may be useful in cases where the GDScript profiler
is not accurate enough or is missing information due to bugs in the profiler.

There are two main types of profilers: sampling profilers and tracing profilers.

Sampling profilers periodically interrupt the running program and take a "sample",
which records which functions are running. Using this information, the profiler
estimates which functions the program spent the most time in.

Tracing profilers work by recording application-specific events (such as the
start and end of a single frame), producing a log called a "trace". The profiler
can use the trace to produce a graph showing an accurate high-level timeline of
what happened. However, any code that is not explicitly instrumented will not
appear in a tracing profiler's timeline!

Godot supports both sampling profilers and tracing profilers, and already
includes the logging code for common Godot events for use with a tracing profiler!

Different problems may be easier to debug with one kind of profiler over the other,
but it's difficult to provide a set of rules for which to use. Give both a try,
and see what you can learn from them!

## Sampling profilers

We recommend the following sampling profilers:

- VerySleepy (Windows only)
- Hotspot (Linux only)
- Instruments (Apple only)

These profilers may not be the most powerful or flexible options, but their
standalone operation and limited feature set tends to make them easier to use.

### Setting up Godot

To get useful profiling information, it is absolutely required to use a Godot
build that includes debugging symbols. Official binaries do not include debugging
symbols, since these would make the download size significantly larger.

To get profiling data that best matches the production environment (but with debugging symbols),
you should compile binaries with the production=yes debug_symbols=yes SCons options.

It is possible to run a profiler on less optimized builds (e.g. target=template_debug without LTO),
but results will naturally be less representative of real world conditions.

Warning

Do not strip debugging symbols on the binaries using the strip command
after compiling the binaries. Otherwise, you will no longer get useful
profiling information when running a profiler.

### Benchmarking startup/shutdown times

If you're looking into optimizing Godot's startup/shutdown performance,
you can tell the profiler to use the --quit command line option on the Godot binary.
This will exit Godot just after it's done starting.
The --quit option works with --editor, --project-manager, and
--path  (which runs a project directly).

See also

See Command line tutorial for more command line arguments
supported by Godot.

## Tracing profilers

Godot currently supports three tracing profilers:

- Tracy
- Perfetto
- Instruments (Apple only)

Note

Perfetto is the default tracing system for Android, so pre-built export templates
with Perfetto built-in and enabled are provided from
the GitHub Releases page [https://github.com/godotengine/godot-builds/releases].

In order to use either of them, you'll need to build the engine from source.
If you've never done this before, please read
these docs for the platform you want to profile on.
You'll need to perform the same steps here, but with some additional arguments
for scons.

## All recommended profilers

- Hotspot
- Instruments
- Perfetto
- Tracy
- VerySleepy
# Hotspot

See also

Please see the sampling profiler instructions for more information.

- Open Hotspot [https://github.com/KDAB/hotspot]. Click Record Data:

![../../../_images/cpp_profiler_hotspot_welcome.png](../../../_images/cpp_profiler_hotspot_welcome.png)

- In the next window, specify the path to the Godot binary that includes debug symbols.
- Specify command line arguments to run a specific project, with or without the editor.
- The path to the working directory can be anything if an absolute path is used
for the --path command line argument. Otherwise, it must be set so that
the relative path to the project is valid.
- Make sure Elevate Privileges is checked if you have administrative privileges.
While not essential for profiling Godot, this will ensure all events can be captured.
Otherwise, some events may be missing from the capture.
Your settings should now look something like this:

![../../../_images/cpp_profiler_hotspot_record.png](../../../_images/cpp_profiler_hotspot_record.png)

- Click Start Recording and perform the actions you wish to profile in the editor/project.
- Quit the editor/project normally or use the Stop Profiling button in Hotspot
to stop profiling early. Stopping profiling early can result in cleaner profiles
if you're not interested in the engine's shutdown procedure.
- Click View Results and wait for the profiling visualization to be generated:

![../../../_images/cpp_profiler_hotspot_view_results.png](../../../_images/cpp_profiler_hotspot_view_results.png)

- Use the tabs at the top to navigate between the different views. These views
show the same data, but in different ways. The Flame Graph tab is a good
way to see which functions take up the most time at a glance. These functions
are therefore the most important ones to optimize, since optimizing them will
improve performance the most.
- At the bottom of all tabs except Summary, you will also see a list of CPU threads
started by the engine along with the CPU utilization for each thread.
This lets you see threads that can be a bottleneck at a given point in time.

![../../../_images/cpp_profiler_hotspot_flame_graph.png](../../../_images/cpp_profiler_hotspot_flame_graph.png)

Note

If you don't want the startup procedure to be included in the profile, you
can also attach Hotspot to a running process by clicking Record Data
then setting the Launch Application dropdown option to Attach To
Process(es).

This process attachment-based workflow is similar to the one used by VerySleepy.
# Instruments

See also

Please see the sampling profiler instructions
and the tracing profiler instructions for
more information.

- Open Xcode [https://developer.apple.com/xcode/].
Select Open Developer Tool - Instruments from the Xcode app menu:
- Double-click on Time Profiler in the Instruments window:

![../../../_images/cpp_profiler_xcode_menu.png](../../../_images/cpp_profiler_xcode_menu.png)

- In the Time Profiler window, click on the Target menu, select Choose target...
and specify the path to the Godot binary, command line arguments, and environment variables
in the next window.

![../../../_images/cpp_profiler_time_profiler.png](../../../_images/cpp_profiler_time_profiler.png)

- You can also attach the Time Profiler to a running process by selecting it from the Target
menu.
- Click the Start an immediate mode recording button to start profiling.

![../../../_images/cpp_profiler_time_profiler_record.png](../../../_images/cpp_profiler_time_profiler_record.png)

- Perform the actions you wish to profile in the editor or project. When you're done,
click the Stop button.
- Wait for the results to appear.
- At the bottom of the window you will see a call tree for all CPU threads started, and
the Heaviest Stack Trace overview.
- Select Hide system libraries in the Call Tree menu (at the bottom of the window) to
remove external modules.
- You can use the timeline at the top of the window to display details for the specific time period.

![../../../_images/cpp_profiler_time_profiler_result.png](../../../_images/cpp_profiler_time_profiler_result.png)
# Perfetto

See also

Please see the tracing profiler instructions for more information.

Perfetto [https://perfetto.dev] is the default tracing system for Android. In fact, its system tracing
service has been built into the platform since Android 9.

## Using official Perfetto templates

Starting with Godot 4.7, Perfetto export templates are provided for every stable Godot release and can be
downloaded from the GitHub Releases page [https://github.com/godotengine/godot/releases/].

### Using the Gradle build template

- Navigate to the release page and download the Godot_v_android_source.perfetto.zip
release artifact where godot_version corresponds to the version of the engine being used.
- In the Project > Export dialog, Advanced Options and Use Gradle Build must be enabled.
- Point Android Source Template to the downloaded export template.

![../../../_images/cpp_profiler_perfetto_gradle_build_config.png](../../../_images/cpp_profiler_perfetto_gradle_build_config.png)

Follow the instructions in the Configuration section to
learn how to configure and create a trace.

### Using non-gradle build templates

- Navigate to the release page and download the following release artifacts
where godot_version corresponds to the version of the engine being used:

Godot_v_android_debug.perfetto.apk (for debug builds)
Godot_v_android_release.perfetto.apk (for release builds)
  - Godot_v_android_debug.perfetto.apk (for debug builds)
  - Godot_v_android_release.perfetto.apk (for release builds)

- In the Project > Export dialog:

Advanced Options must be enabled
Use Gradle Build must be disabled
  - Advanced Options must be enabled
  - Use Gradle Build must be disabled

- Point Custom Template to the downloaded export templates.

![../../../_images/cpp_profiler_perfetto_non_gradle_build_config.png](../../../_images/cpp_profiler_perfetto_non_gradle_build_config.png)

Follow the instructions in the Configuration section to
learn how to configure and create a trace.

## Custom Godot builds with Perfetto support

From the godot root directory, run the following python script to install
the latest version of the Perfetto SDK under thirdparty/perfetto:

```
python misc/scripts/install_perfetto.py
```

Next, build the Android debug or release templates for your architecture using
scons (per Compiling for Android), but
adding the profiler=perfetto argument.

Note

It's generally recommended to profile release templates, because that is
the version your players will use, and it will perform differently than
other types of builds. However, in the case of Android, it can sometimes
be useful to use debug templates, because Godot can only do remote
debugging of games exported from debug templates.

For example, to build the release templates for arm64:

```
scons platform=android target=template_release arch=arm64 generate_android_binaries=yes profiler=perfetto
```

## Configuration

Perfetto requires a configuration file to tell it which events to track.

Create a file called godot.config with this content:

```
# Trace for 10 seconds.
duration_ms: 10000
buffers {
    size_kb: 32768
    fill_policy: RING_BUFFER
}
# Write to file once every second to prevent overflowing the buffer.
write_into_file: true
file_write_period_ms: 1000
# Track events in the "godot" category.
data_sources {
    config {
        name: "track_event"
        track_event_config {
            enabled_categories: "godot"
        }
    }
}
```

Note

Godot records two categories of track events:

- godot: Used to record Godot engine events. This is used for performance analysis.
Event tracing overhead should not significantly impact performance.
This should be the typical tracing mode for most developers.
- godot_scripting: Used to record Godot scripting events.
This is a slow category as it profiles the entire game scripting logic.
This is used for code understanding / debugging / finding what caused a frame hitch.
Performance is much slower, but it helps to find that one problematic function call that was otherwise hidden.

## Record a trace

Finally, launch your game on an Android device using the export templates you
built earlier.

When you're ready to record a trace (for example, when you've hit the part of
your game that is exhibiting performance issues), you can
use this script from the Perfetto GitHub repository [https://github.com/google/perfetto/blob/main/tools/record_android_trace].

```
./record_android_trace -c /path/to/godot.config
```

This will record for 10 seconds (per the configuration), or until you press
Ctrl + C.

## Examining the trace

As soon as that script exits, it will launch the Perfetto UI in a web browser.

To see the Godot events, expand the row for your application by clicking on its
Android Unique Name / Package Name / App ID (Perfetto will also include some events from system
services in the trace).

![../../../_images/cpp_profiler_perfetto.png](../../../_images/cpp_profiler_perfetto.png)

Then you can use the WASD keys to navigate the graph:

- Press A or D to navigate forward or backward along the timeline
- Press W or S to zoom in or out

You'll probably need to zoom a bit before you're able to see the individual
events from Godot.

To learn more, see the
Perfetto UI documentation [https://perfetto.dev/docs/visualization/perfetto-ui].
# Tracy

See also

Please see the tracing profiler instructions for more information.

Tracy [https://github.com/wolfpld/tracy] is an Open Source profiler that runs on a wide variety of platforms,
including Windows, Linux, and macOS. While it is primarily a tracing profiler,
it can also periodically sample data like a
sampling profiler, giving some of the benefits
of both approaches.

## Build Godot with Tracy support

First, clone the latest version of the Tracy source code ("0.13.0" at the
time of writing) using Git:

```
git clone -b v0.13.0 --single-branch https://github.com/wolfpld/tracy.git
```

This will create a tracy directory - you can place this anywhere.

Next, build the release templates for your platform using scons, but adding
the profiler=tracy profiler_path=path/to/tracy arguments with the real path
to the tracy directory, as well as debug_symbols=yes to allow Tracy's
sampling features to work.

Note

You don't have to build release templates, you could also build debug
templates, or even the editor. However, it's generally recommended to
profile release templates, because that is the version your players will
use, and it will perform differently than other types of builds.

For example, to build release templates for Windows:

```
scons platform=windows target=template_release debug_symbols=yes profiler=tracy profiler_path=path/to/tracy
```

## Get the Tracy "server"

In Tracy terminology, the application you are profiling is the "client", and
the one receiving the data is the "server".

If you are on Windows, you can download a pre-built tracy-profiler.exe
from the Tracy releases page [https://github.com/wolfpld/tracy/releases].

However, if you're on Linux or macOS, you'll either need to find a pre-built
binary from a package manager (like brew or nix), or build it from
source yourself.

Note

If you do use a pre-built binary, be sure to use the same version that
you used when building Godot.

### Build the Tracy server from source

In order to build Tracy, you'll need to install cmake, which can be
downloaded from the CMake website [https://cmake.org/download/], or
possibly installed via a package manager (like brew or nix).

The full instructions for building Tracy from source can be found in the
Tracy manual [https://github.com/wolfpld/tracy/releases/latest/download/tracy.pdf],
but here is the TL;DR:

```
# On Linux, Tracy uses Wayland by default, so if you use X11 add -DLEGACY=1
cmake -B profiler/build -S profiler -DCMAKE_BUILD_TYPE=Release
cmake --build profiler/build --config Release --parallel
```

This will place the binary at tracy/profiler/build/tracy-profiler or
tracy/profiler/build/tracy-profiler.exe (on Windows).

## Record a trace

Launch the Tracy server - you'll see something like this:

![../../../_images/cpp_profiler_tracy_start.png](../../../_images/cpp_profiler_tracy_start.png)

Press "connect". This will ensure tracy makes a connection immediately when
the game launches. If you forget to press "connect", Tracy will store system
events in RAM, which can quickly blow up your memory usage (see the
TRACY_ON_DEMAND documentation).

Now, export your game using the release templates you built above, and run it.
As soon as both are running, and you have pressed the "Connect" button in
Tracy, you'll see data coming in:

![../../../_images/cpp_profiler_tracy_recording.png](../../../_images/cpp_profiler_tracy_recording.png)

When you think you've gathered enough data, press the "Stop" button. If you
clicked somewhere and the box with the "Stop" button disappeared, you can
click the top-left most icon to bring it back.

## Examining the trace

Here are some of the basic controls:

- Zoom in/out with the mouse wheel
- Right click and drag to move forward/backward on the timeline
- In the top bar, click the left and right arrow buttons by "Frames" to move a single frame on the timeline

To learn more, see the
Tracy manual [https://github.com/wolfpld/tracy/releases/latest/download/tracy.pdf].
# VerySleepy

See also

Please see the sampling profiler instructions for more information.

- Start the Godot editor or your project first.
If you start the Project Manager, make sure to edit or run a project first.
Otherwise, the profiler will not track the child process since the Project Manager
will spawn a child process for every project edited or run.
- Open VerySleepy [https://github.com/VerySleepy/verysleepy] and
select the Godot executable in the list of processes on the left:

![../../../_images/cpp_profiler_verysleepy_select_process.png](../../../_images/cpp_profiler_verysleepy_select_process.png)

- Click the Profile All button on the right to start profiling.
- Perform the actions you wish to profile in the editor or project. When you're done, click Stop (not Abort).
- Wait for the results window to appear.
- Once the results window appears, filter the view to remove external modules (such as the graphics driver).
You can filter by module by finding a line whose Module matches the Godot
executable name, right-clicking that line then choosing
Filter Module to  in the dropdown that appears.
- Your results window should now look something like this:

![../../../_images/cpp_profiler_verysleepy_results_filtered.png](../../../_images/cpp_profiler_verysleepy_results_filtered.png)
# Handling compatibility breakages

So you've added a new parameter to a method, changed the return type,
changed the type of a parameter, or changed its default value,
and now the automated testing is complaining about compatibility breakages?

Breaking compatibility should be avoided, but when necessary there are systems in place
to handle this in a way that makes the transition as smooth as possible.

## A practical example

These changes are taken from pull request #88047 [https://github.com/godotengine/godot/pull/88047], which added
new pathing options to AStarGrid2D and other AStar classes.
Among other changes, these methods were modified in core/math/a_star_grid_2d.h:

```cpp
Vector get_point_path(const Vector2i &p_from, const Vector2i &p_to);
TypedArray get_id_path(const Vector2i &p_from, const Vector2i &p_to);
```

To:

```cpp
Vector get_point_path(const Vector2i &p_from, const Vector2i &p_to, bool p_allow_partial_path = false);
TypedArray get_id_path(const Vector2i &p_from, const Vector2i &p_to, bool p_allow_partial_path = false);
```

This meant adding new compatibility method bindings to the file, which should be in the protected section of
the code, usually placed next to _bind_methods():

```cpp
#ifndef DISABLE_DEPRECATED
    TypedArray _get_id_path_bind_compat_88047(const Vector2i &p_from, const Vector2i &p_to);
    Vector _get_point_path_bind_compat_88047(const Vector2i &p_from, const Vector2i &p_to);
    static void _bind_compatibility_methods();
#endif
```

They should start with an _ to indicate that they are internal, and end with _bind_compat_ followed by the PR number
that introduced the change (88047 in this example). These compatibility methods need to be implemented in a dedicated file,
like core/math/a_star_grid_2d.compat.inc in this case:

core/math/a_star_grid_2d.compat.inc
```cpp
/**************************************************************************/
/*  a_star_grid_2d.compat.inc                                             */
/**************************************************************************/
/*                         This file is part of:                          */
/*                             GODOT ENGINE                               */
/*                        https://godotengine.org                         */
/**************************************************************************/
/* Copyright (c) 2014-present Godot Engine contributors (see AUTHORS.md). */
/* Copyright (c) 2007-2014 Juan Linietsky, Ariel Manzur.                  */
/*                                                                        */
/* Permission is hereby granted, free of charge, to any person obtaining  */
/* a copy of this software and associated documentation files (the        */
/* "Software"), to deal in the Software without restriction, including    */
/* without limitation the rights to use, copy, modify, merge, publish,    */
/* distribute, sublicense, and/or sell copies of the Software, and to     */
/* permit persons to whom the Software is furnished to do so, subject to  */
/* the following conditions:                                              */
/*                                                                        */
/* The above copyright notice and this permission notice shall be         */
/* included in all copies or substantial portions of the Software.        */
/*                                                                        */
/* THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,        */
/* EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF     */
/* MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. */
/* IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY   */
/* CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT,   */
/* TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE      */
/* SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.                 */
/**************************************************************************/
#ifndef DISABLE_DEPRECATED
#include "core/variant/typed_array.h"
TypedArray AStarGrid2D::_get_id_path_bind_compat_88047(const Vector2i &p_from_id, const Vector2i &p_to_id) {
    return get_id_path(p_from_id, p_to_id, false);
}
Vector AStarGrid2D::_get_point_path_bind_compat_88047(const Vector2i &p_from_id, const Vector2i &p_to_id) {
    return get_point_path(p_from_id, p_to_id, false);
}
void AStarGrid2D::_bind_compatibility_methods() {
    ClassDB::bind_compatibility_method(D_METHOD("get_id_path", "from_id", "to_id"), &AStarGrid2D::_get_id_path_bind_compat_88047);
    ClassDB::bind_compatibility_method(D_METHOD("get_point_path", "from_id", "to_id"), &AStarGrid2D::_get_point_path_bind_compat_88047);
}
#endif // DISABLE_DEPRECATED
```

Unless the change in compatibility is complex, the compatibility method should call the modified method directly,
instead of duplicating that method. Make sure to match the default arguments for that method (in the example above this would be false).

This file should always be placed next to the original file, and have .compat.inc at the end instead of .cpp or .h.
Next, this should be included in the .cpp file we're adding compatibility methods to, so core/math/a_star_grid_2d.cpp:

core/math/a_star_grid_2d.cpp
```cpp
#include "a_star_grid_2d.h"
#include "a_star_grid_2d.compat.inc"
#include "core/variant/typed_array.h"
```

Finally, the GDExtension API changes need to be recorded. To do this, first compile Godot on the master branch, and
then run it with the --dump-extension-api flag:

```
git switch master
scons
godot --dump-extension-api
```

This will create a file named extension_api.json in your current directory. Switch to your feature branch, recompile Godot,
and then run it with the --validate-extension-api flag followed by the path to the extension_api.json file you just generated:

```
git switch my-feature-branch
scons
godot --validate-extension-api /path/to/extension_api.json
```

This will generate some lines starting with Validate extension JSON like so:

```
Validate extension JSON: Error: Field 'classes/AStar2D/methods/get_id_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStar2D/methods/get_point_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStar3D/methods/get_id_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStar3D/methods/get_point_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStarGrid2D/methods/get_id_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStarGrid2D/methods/get_point_path/arguments': size changed value in new API, from 2 to 3.
```

Attention

If you get a Hash changed error for a method, it means that the compatibility binding is missing or incorrect.
Such lines shouldn't be added to the validation file, but fixed by binding the proper compatibility method.
Make sure to double-check the following:

- For the compatibility method (the one whose name ends with the PR number), the argument types, names, and default
values must be identical to the version of the method from before your changes.
- In _bind_compatibility_methods(), argument names provided to the D_METHOD() macro in ClassDB::bind_compatibility_method()
must be identical to those from the ClassDB::bind_method() call for the original method.

Add these lines, followed by a comment explaining what the API change was and the actions taken to prevent breakage,
to a validation file named after the GitHub pull request ID and placed in the folder of the Godot version it would have broken compatibility for.

Since this example was for PR #88047, its file name would be GH-88047.txt, and because this was done during
the development of 4.3 (thus changing from 4.2), the file would be in the misc/extension_api_validation/4.2-stable/ folder.

See below for a complete example of such a file for this PR:

misc/extension_api_validation/4.2-stable/GH-88047.txt
```
GH-88047
--------
Validate extension JSON: Error: Field 'classes/AStar2D/methods/get_id_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStar2D/methods/get_point_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStar3D/methods/get_id_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStar3D/methods/get_point_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStarGrid2D/methods/get_id_path/arguments': size changed value in new API, from 2 to 3.
Validate extension JSON: Error: Field 'classes/AStarGrid2D/methods/get_point_path/arguments': size changed value in new API, from 2 to 3.
Added optional "allow_partial_path" argument to get_id_path and get_point_path methods in AStar classes.
Compatibility methods registered.
```

And that's it! You might run into a bit more complicated cases, like rearranging arguments,
changing return types, etc., but this covers the basics on how to use this system.

For more information, see pull request #76446 [https://github.com/godotengine/godot/pull/76446].
# Editor development

This section documents how to work with the source code of the Godot editor.
When contributing to the Godot engine, you should also read the
editor style guide [https://contributing.godotengine.org/en/latest/engine/guidelines/editor_style_guide.html].

- Introduction to editor development
- Editor icons
# Introduction to editor development

On this page, you will learn:

- The design decisions behind the Godot editor.
- How to work efficiently on the Godot editor's C++ code.

This guide is aimed at current or future engine contributors.
To create editor plugins in GDScript, see Making plugins instead.

See also

If you are new to Godot, we recommended you to read
Godot's design philosophy before continuing. Since the Godot editor
is a Godot project written in C++, much of the engine's philosophy applies
to the editor.

## Technical choices

The Godot editor is drawn using Godot's renderer and
UI system. It does not rely on a toolkit
such as GTK or Qt. This is similar in spirit to software like Blender.
While using toolkits makes it easier to achieve a "native" appearance, they are
also quite heavy and their licensing is not compatible with Godot's.

The editor is fully written in C++. It can't contain any GDScript or C# code.

## Directory structure

The editor's code is fully self-contained in the
editor/ [https://github.com/godotengine/godot/tree/master/editor] folder
of the Godot source repository.

Some editor functionality is also implemented via
modules. Some of these are only enabled in
editor builds to decrease the binary size of export templates. See the
modules/ [https://github.com/godotengine/godot/tree/master/modules] folder
in the Godot source repository.

Some important files in the editor are:

- editor/editor_node.cpp [https://github.com/godotengine/godot/blob/master/editor/editor_node.cpp]:
Main editor initialization file. Effectively the "main scene" of the editor.
- editor/project_manager/project_manager.cpp [https://github.com/godotengine/godot/blob/master/editor/project_manager/project_manager.cpp]:
Main Project Manager initialization file. Effectively the "main scene" of the Project Manager.
- editor/scene/canvas_item_editor_plugin.cpp [https://github.com/godotengine/godot/blob/master/editor/scene/canvas_item_editor_plugin.cpp]:
The 2D editor viewport and related functionality (toolbar at the top, editing modes, overlaid helpers/panels, …).
- editor/scene/3d/node_3d_editor_plugin.cpp [https://github.com/godotengine/godot/blob/master/editor/scene/3d/node_3d_editor_plugin.cpp]:
The 3D editor viewport and related functionality (toolbar at the top, editing modes, overlaid panels, …).
- editor/scene/3d/node_3d_editor_gizmos.cpp [https://github.com/godotengine/godot/blob/master/editor/scene/3d/node_3d_editor_gizmos.cpp]:
Where the 3D editor gizmos are defined and drawn.
This file doesn't have a 2D counterpart as 2D gizmos are drawn by the nodes themselves.

## Editor dependencies in scene/ files

When working on an editor feature, you may have to modify files in
Godot's GUI nodes, which you can find in the scene/ folder.

One rule to keep in mind is that you must not introduce new dependencies to
editor/ includes in other folders such as scene/. This applies even if
you use #ifdef TOOLS_ENABLED.

To make the codebase easier to follow and more self-contained, the allowed
dependency order is:

- editor/ -> scene/ -> servers/ -> core/

This means that files in editor/ can depend on includes from scene/,
servers/, and core/. But, for example, while scene/ can depend on includes
from servers/ and core/, it cannot depend on includes from editor/.

Currently, there are some dependencies to editor/ includes in scene/
files, but
they are in the process of being removed [https://github.com/godotengine/godot/issues/53295].

## Development tips

To iterate quickly on the editor, we recommend to set up a test project and
open it from the command line after compiling
the editor. This way, you don't have to go through the Project Manager every
time you start Godot.
# Editor icons

When a new class is created and exposed to scripting, the editor's interface
will display it with a default icon representing the base class it inherits
from. In most cases, it's still recommended to create icons for new classes to
improve the user experience.

## Creating icons

To create new icons, you first need a vector graphics editor installed.
For instance, you can use the open source Inkscape [https://inkscape.org/] editor.

Clone the godot repository containing all the editor icons:

```
git clone https://github.com/godotengine/godot.git
```

The icons must be created in a vector graphics editor in SVG format. There are
three main requirements to follow:

- Icons must be 16×16. In Inkscape, you can configure the document size in
File > Document Properties.
- Lines should be snapped to pixels whenever possible to remain crisp at lower DPI.
You can create a 16×16 grid in Inkscape to make this easier.
- If the user has configured their editor to use a light theme, Godot will
convert the icon's colors based on a
set of predefined color mappings [https://github.com/godotengine/godot/blob/master/editor/themes/editor_color_map.cpp].
This is to ensure the icon always displays with a sufficient contrast rate.
Try to restrict your icon's color palette to colors found in the list above.
Otherwise, your icon may become difficult to read on a light background.

Once you're satisfied with the icon's design, save the icon in the cloned
repository's editor/icons folder. The icon name should match the intended
name in a case-sensitive manner. For example, to create an icon for
CPUParticles2D, name the file CPUParticles2D.svg.

Tip

You can also browse all existing icons on the
Godot editor icons [https://godotengine.github.io/editor-icons/]
website.

## Import options for custom icons

For custom icons that are present in projects (as opposed to the engine source code),
there are two import options you should enable:

### Scaling for hiDPI displays

Icons need to be scaled properly on hiDPI displays to ensure they remain
crisp and large enough to be readable.

To ensure the icon is rendered at a correct scale on hiDPI displays, select the
SVG file in the FileSystem dock, enable the Editor > Scale with Editor Scale
option in the Import dock and click Reimport. Note that this option is
only available for icons in SVG format, as it requires the use of a vector
format to work.

### Color conversion for light editor themes

To ensure the icon has its colors converted when the user is using a light
theme, select the SVG file in the FileSystem dock, enable the Editor > Convert
Colors with Editor Theme option in the Import dock and click
Reimport. Note that this option is only available for icons in SVG
format, as it requires the use of a vector format to work.

## Icon optimization

Because the editor renders SVGs once at load time, they need to be small
in size so they can be efficiently parsed. When the
pre-commit hook [https://contributing.godotengine.org/en/latest/engine/guidelines/code_style.html#pre-commit-hook] runs, it automatically optimizes
the SVG using svgo [https://github.com/svg/svgo].

Note

While this optimization step won't impact the icon's quality noticeably, it
will still remove editor-only information such as guides. Therefore, it's
recommended to keep the source SVG around if you need to make further
changes.

## Integrating and sharing the icons

If you're contributing to the engine itself, you should make a pull request to
add optimized icons to editor/icons in the main repository. Recompile the
engine to make it pick up new icons for classes.

It's also possible to create custom icons within a module. If you're creating
your own module and don't plan to integrate it with Godot, you don't need to
make a separate pull request for your icons to be available within the editor
as they can be self-contained.

For specific instructions on how to create module icons, refer to
Creating custom module icons.

## Troubleshooting

If icons don't appear in the editor, make sure that:

1. Each icon's filename matches the naming requirement as described previously.
2. The svg module is enabled at compile-time (it is enabled by default).
Without this module, icons won't appear in the editor at all.

## References

- editor/icons [https://github.com/godotengine/godot/tree/master/editor/icons]
# Class reference primer

This page explains how to write the class reference. You will learn where to
write new descriptions for the classes, methods, and properties for Godot's
built-in node types.

See also

To learn to submit your changes to the Godot project using the Git version
control system, see Class reference contribution documentation [https://contributing.godotengine.org/en/latest/documentation/class_reference.html].

The reference for each class is contained in an XML file like the one below:

```xml

    
        A 2D game object, inherited by all 2D-related nodes. Has a position, rotation, scale, and Z index.
    
    
        A 2D game object, with a transform (position, rotation, and scale). All 2D nodes, including physics objects and sprites, inherit from Node2D. Use Node2D as a parent node to move, scale and rotate children in a 2D project. Also gives control of the node's render order.
    
    
        https://docs.godotengine.org/en/latest/tutorials/2d/custom_drawing_in_2d.html
        https://github.com/godotengine/godot-demo-projects/tree/master/2d
    
    
        
            
            
            
            
            
                Multiplies the current scale by the [code]ratio[/code] vector.
            
        
        [...]
        
            
            
            
            
            
                Translates the node by the given [code]offset[/code] in local coordinates.
            
        
    
    
        
            Global position.
        
        [...]
        
            Z index. Controls the order in which the nodes render. A node with a higher Z index will display in front of others.
        
    
    
    

```

It starts with brief and long descriptions. In the generated docs, the brief
description is always at the top of the page, while the long description lies
below the list of methods, variables, and constants. You can find methods,
member variables, constants, and signals in separate XML nodes.

For each, you want to learn how they work in Godot's source code. Then, fill
their documentation by completing or improving the text in these tags:

- 
- 
- 
-  (in its  tag; return types and arguments don't take separate
documentation strings)
- 
-  (in its  tag; arguments don't take separate documentation strings)
- 

Write in a clear and simple language. Always follow the writing guidelines [https://contributing.godotengine.org/en/latest/documentation/guidelines/docs_writing_guidelines.html]
to keep your descriptions short and easy to read.
Do not leave empty lines in the descriptions: each line in the XML file will
result in a new paragraph, even if it is empty.

## How to edit class XML

Edit the file for your chosen class in doc/classes/ to update the class
reference. The folder contains an XML file for each class. The XML lists the
constants and methods you will find in the class reference. Godot generates and
updates the XML automatically.

Note

For some modules in the engine's source code, you'll find the XML
files in the modules//doc_classes/ directory instead.

Edit it using your favorite text editor. If you use a code editor, make sure
that it doesn't change the indent style: you should use tabs for the XML and
four spaces inside BBCode-style blocks. More on that below.

To check that the modifications you've made are correct in the generated
documentation, navigate to the doc/ folder and run the command make rst.
This will convert the XML files to the online documentation's format and output
errors if anything's wrong.

Alternatively, you can build Godot and open the modified page in the built-in
code reference. To learn how to compile the engine, read the compilation
guide.

We recommend using a code editor that supports XML files like Vim, Atom, Visual Studio Code,
Notepad++, or another to comfortably edit the file. You can also use their
search feature to find classes and properties quickly.

Tip

If you use Visual Studio Code, you can install the
vscode-xml extension [https://marketplace.visualstudio.com/items?itemName=redhat.vscode-xml]
to get linting for class reference XML files.

### Improve formatting with BBCode style tags

Godot's XML class reference supports BBCode-like tags for linking as well as formatting text and code.
In the tables below you can find the available tags, usage examples and the results after conversion to reStructuredText.

#### Linking

Whenever you link to a member of another class, you need to specify the class name.
For links to the same class, the class name is optional and can be omitted.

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
Link to member | Get [member Node2D.scale]. | Get Node2D.scale.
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

Note

Currently only @GDScript has annotations.

#### Formatting text

Tag and Description | Example | Result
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
 
Hyperlink | https://example.com
Website | https://example.com
Website [https://example.com]
[center] [/center]
Horizontal centering | [center]2 + 2 = 4[/center] | 2 + 2 = 4
[kbd] [/kbd]
Keyboard/mouse shortcut | Press [kbd]Ctrl + C[/kbd]. | Press Ctrl + C.
[code] [/code]
Inline code fragment | Returns [code]true[/code]. | Returns true.

Note

1. Some supported tags like [color] and [font] are not listed here because they are not recommended in the engine documentation.
2. [kbd] disables BBCode until the parser encounters [/kbd].
3. [code] disables BBCode until the parser encounters [/code].

#### Formatting code blocks

There are two options for formatting code blocks:

1. Use [codeblock] if you want to add an example for a specific language.
2. Use [codeblocks], [gdscript], and [csharp] if you want to add the same example for both languages, GDScript and C#.

By default, [codeblock] highlights GDScript syntax. You can change it using
the lang attribute. Currently supported options are:

- [codeblock lang=text] disables syntax highlighting;
- [codeblock lang=gdscript] highlights GDScript syntax;
- [codeblock lang=csharp] highlights C# syntax (only in .NET version).

Note

[codeblock] disables BBCode until the parser encounters [/codeblock].

Warning

Use [codeblock] for pre-formatted code blocks. Since Godot 4.5,
tabs should be used for indentation.

For example:

```
[codeblock]
func _ready():
    var sprite = get_node("Sprite2D")
    print(sprite.get_pos())
[/codeblock]
```

Will display as:

```gdscript
func _ready():
    var sprite = get_node("Sprite2D")
    print(sprite.get_pos())
```

If you need to have different code version in GDScript and C#, use
[codeblocks] instead. If you use [codeblocks], you also need to have at
least one of the language-specific tags, [gdscript] and [csharp].

Always write GDScript code examples first! You can use this experimental code
translation tool [https://github.com/HaSa1002/codetranslator] to speed up your
workflow.

```
[codeblocks]
[gdscript]
func _ready():
    var sprite = get_node("Sprite2D")
    print(sprite.get_pos())
[/gdscript]
[csharp]
public override void _Ready()
{
    var sprite = GetNode("Sprite2D");
    GD.Print(sprite.GetPos());
}
[/csharp]
[/codeblocks]
```

The above will display as:

```
func _ready():
    var sprite = get_node("Sprite2D")
    print(sprite.get_pos())
```

```
public override void _Ready()
{
    var sprite = GetNode("Sprite2D");
    GD.Print(sprite.GetPos());
}
```

#### Formatting notes and warnings

To denote important information, add a paragraph starting with "[b]Note:[/b]" at
the end of the description:

```
[b]Note:[/b] Only available when using the Forward+ renderer.
```

To denote crucial information that could cause security issues or loss of data
if not followed carefully, add a paragraph starting with "[b]Warning:[/b]" at
the end of the description:

```
[b]Warning:[/b] If this property is set to [code]true[/code], it allows clients to execute arbitrary code on the server.
```

In all the paragraphs described above, make sure the punctuation is part of the
BBCode tags for consistency.

### Marking API as deprecated/experimental

To mark an API as deprecated or experimental, you need to add the corresponding XML attribute. The attribute value must be a message
explaining why the API is not recommended (BBCode markup is supported) or an empty string (the default message will be used).
If an API element is marked as deprecated/experimental, then it is considered documented even if the description is empty.

```xml

    [...]

    HTTP status code [code]305 Use Proxy[/code].

    Toggles if any text should automatically change to its translated version depending on the current locale.

    
    
        Returns the call mode used for "Call Method" tracks.
    

```
# Godot file formats

- TSCN file format
# TSCN file format

The TSCN (text scene) file format represents a single scene tree inside
Godot. Unlike binary SCN files, TSCN files have the advantage of being mostly
human-readable and easy for version control systems to manage.

The ESCN (exported scene) file format is identical to the TSCN file format, but
is used to indicate to Godot that the file has been exported from another
program and should not be edited by the user from within Godot.
Unlike SCN and TSCN files, during import, ESCN files are compiled to binary
SCN files stored inside the .godot/imported/ folder.
This reduces the data size and speeds up loading, as binary formats are faster
to load compared to text-based formats.

To make files more compact, properties equal to the default value are not stored
in scene/resource files. It is possible to write them manually, but they will be
discarded when saving the file.

For those looking for a complete description, the parsing is handled in the file
resource_format_text.cpp [https://github.com/godotengine/godot/blob/master/scene/resources/resource_format_text.cpp]
in the ResourceFormatLoaderText class.

Note

The scene and resource file formats have changed significantly in Godot 4,
with the introduction of string-based UIDs to replace incremental integer
IDs.

Mesh, skeleton and animation data is also stored differently compared to Godot 3.
You can read about some of the changes in this article:
Animation data rework for 4.0 [https://godotengine.org/article/animation-data-redesign-40/]

Scenes and resources saved with Godot 4.x contain format=3 in their
header, whereas Godot 3.x uses format=2 instead.

## File structure

There are five main sections inside the TSCN file:

1. File descriptor
2. External resources
3. Internal resources
4. Nodes
5. Connections

The file descriptor looks like [gd_scene format=3 uid="uid://cecaux1sm7mo0"]
and should be the first entry in the file. Note that scenes saved before Godot 4.6
will also have a load_steps= attribute in the file descriptor. This
attribute is now deprecated and should be ignored if present.

uid is a unique string-based identifier representing the scene. This is
used by the engine to track files that are moved around, even while the editor
is closed. Scripts can also load UID-based resources using the uid:// path
prefix to avoid relying on filesystem paths. This makes it possible to move
around a file in the project, but still be able to load it in scripts without
having to modify the script. Godot does not use external files to keep track of
IDs, which means no central metadata storage location is required within the
project. See this pull request [https://github.com/godotengine/godot/pull/50786]
for detailed information.

These sections should appear in order, but it can be hard to distinguish them.
The only difference between them is the first element in the heading for all of
the items in the section. For example, the heading of all external resources
should start with [ext_resource ...].

A TSCN file may contain single-line comments starting with a semicolon (;).
However, comments will be discarded when saving the file using the Godot editor.
Whitespace within a TSCN file is not significant (except within strings), but
extraneous whitespace will be discarded when saving the file.

### Entries inside the file

A heading looks like
[ key1=value1 key2=value2 key3=value3 ...]
where resource_type is one of:

- ext_resource
- sub_resource
- node
- connection

Below every heading comes zero or more key = value pairs. The
values can be complex datatypes such as Arrays, Transforms, Colors, and
so on. For example, a Node3D looks like:

```gdscript
[node name="Cube" type="Node3D" unique_id=224283918]
transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 1, 2, 3)
```

## The scene tree

The scene tree is made up of… nodes! The heading of each node consists of its
name, parent, a unique ID (used to track nodes even if they are moved or
renamed), and most of the time, a type. For example: [node name="PlayerCamera"
type="Camera" parent="Player/Head" unique_id=1697057368]

Note that unique_id is only present in scenes saved with Godot 4.6 or later.
Therefore, it is not guaranteed to be present.

Other valid keywords include:

> instance
> instance_placeholder
> owner
> index (sets the order of appearance in the tree; if absent, inherited nodes will take precedence over plain ones)
> groups
> node_paths (lists names of properties exported as a Node type, but referenced as a NodePath in the file)

The first node in the file, which is also the scene root, must not have a
parent="Path/To/Node" entry in its heading. All scene files should have
exactly one scene root. If it doesn't, Godot will fail to import the file.
The parent path of other nodes should be absolute, but shouldn't contain
the scene root's name. If the node is a direct child of the scene root,
the path should be ".". Here is an example scene tree
(but without any node content):

```gdscript
[node name="Player" type="Node3D" unique_id=1155673912]                    ; The scene root
[node name="Arm" type="Node3D" parent="." unique_id=1010797352]            ; Parented to the scene root
[node name="Hand" type="Node3D" parent="Arm" unique_id=536436825]          ; Child of "Arm"
[node name="Finger" type="Node3D" parent="Arm/Hand" unique_id=1732647084]  ; Child of "Hand"
```

Tip

To make the file structure easier to grasp, you can save a file with any
given node or resource and then inspect it yourself in an external editor. You
can also make incremental changes in the Godot editor, and keep an external
text editor open on the .tscn or .tres file with auto-reload enabled
to see what changes.

Here is an example of a scene containing a RigidBody3D-based ball with
collision, visuals (mesh + light) and a camera parented to the RigidBody3D:

```gdscript
[gd_scene format=3 uid="uid://cecaux1sm7mo0"]
[sub_resource type="SphereShape3D" id="SphereShape3D_tj6p1"]
[sub_resource type="SphereMesh" id="SphereMesh_4w3ye"]
[sub_resource type="StandardMaterial3D" id="StandardMaterial3D_k54se"]
albedo_color = Color(1, 0.639216, 0.309804, 1)
[node name="Ball" type="RigidBody3D" unique_id=1358867382]
[node name="CollisionShape3D" type="CollisionShape3D" parent="." unique_id=1279975976]
shape = SubResource("SphereShape3D_tj6p1")
[node name="MeshInstance3D" type="MeshInstance3D" parent="." unique_id=558852834]
mesh = SubResource("SphereMesh_4w3ye")
surface_material_override/0 = SubResource("StandardMaterial3D_k54se")
[node name="OmniLight3D" type="OmniLight3D" parent="." unique_id=1581292810 node_paths=PackedStringArray("follow_node")]
light_color = Color(1, 0.698039, 0.321569, 1)
omni_range = 10.0
follow_node = NodePath("..")
[node name="Camera3D" type="Camera3D" parent="." unique_id=795715540]
transform = Transform3D(1, 0, 0, 0, 0.939693, 0.34202, 0, -0.34202, 0.939693, 0, 1, 3)
```

### NodePath

A tree structure is not enough to represent the whole scene. Godot uses a
NodePath(Path/To/Node) structure to refer to another node or attribute of
the node anywhere in the scene tree. Paths are relative to the current node,
with NodePath(".") pointing to the current node and NodePath("")
pointing to no node at all.

For instance, MeshInstance3D uses NodePath() to point to its skeleton.
Likewise, Animation tracks use NodePath() to point to node properties to
animate.

NodePath can also point to a property using a :property_name suffix, and
even point to a specific component for vector, transform and color types. This
is used by Animation resources to point to specific properties to animate. For
example, NodePath("MeshInstance3D:scale.x") points to the x component of
the scale Vector3 property in MeshInstance3D.

For example, the skeleton property in the MeshInstance3D node called
mesh points to its parent, Armature01:

```gdscript
[node name="mesh" type="MeshInstance3D" parent="Armature01" unique_id=1638249225]
skeleton = NodePath("..")
```

### Skeleton3D

The Skeleton3D node inherits the Node3D node, but may also have a
list of bones described in key-value pairs in the format
bones// = value. The bone attributes consist of:

- position: Vector3
- rotation: Quaternion
- scale: Vector3

These attributes are all optional. For instance, a bone may only define
position or rotation without defining the other properties.

Here's an example of a skeleton node with two bones:

```gdscript
[node name="Skeleton3D" type="Skeleton3D" parent="PlayerModel/Robot_Skeleton" index="0" unique_id=542985694]
bones/1/position = Vector3(0.114471, 2.19771, -0.197845)
bones/1/rotation = Quaternion(0.191422, -0.0471201, -0.00831942, 0.980341)
bones/2/position = Vector3(-2.59096e-05, 0.236002, 0.000347473)
bones/2/rotation = Quaternion(-0.0580488, 0.0310587, -0.0085914, 0.997794)
bones/2/scale = Vector3(0.9276, 0.9276, 0.9276)
```

### BoneAttachment3D

The BoneAttachment3D node is an intermediate node to describe some
node being parented to a single bone in a Skeleton node. The BoneAttachment has
a bone_name = "name of bone" property, as well as a property for the matching
bone index.

An example of a Marker3D node parented to a bone in Skeleton:

```gdscript
[node name="GunBone" type="BoneAttachment3D" parent="PlayerModel/Robot_Skeleton/Skeleton3D" index="5" unique_id=63481392]
transform = Transform3D(0.333531, 0.128981, -0.933896, 0.567174, 0.763886, 0.308015, 0.753209, -0.632331, 0.181604, -0.323915, 1.07098, 0.0497144)
bone_name = "hand.R"
bone_idx = 55
[node name="ShootFrom" type="Marker3D" parent="PlayerModel/Robot_Skeleton/Skeleton3D/GunBone" unique_id=679926736]
transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0.4, 0)
```

### AnimationPlayer

The AnimationPlayer node works with one or more animation libraries
stored in AnimationLibrary resources. An animation library is a
collection of individual Animation resources, whose structure is
documented here.

This split between animations themselves and animation libraries was done in
Godot 4, so that animations can be imported separately from 3D meshes, which is
a common workflow in 3D animation software. See the original pull request [https://github.com/godotengine/godot/pull/59980] for details.

If the library name is empty, then it acts as the unique source of animations
for this AnimationPlayer. This allows using  directly to
play animations from script. If you name the library, then you must play it as
/. This ensures backwards compatibility and
keeps the existing workflow if you don't want to use multiple animation
libraries.

## Resources

Resources are components that make up the nodes. For example, a MeshInstance3D
node will have an accompanying ArrayMesh resource. The ArrayMesh resource
may be either internal or external to the TSCN file.

References to the resources are handled by unique string-based IDs in the
resource's heading. This is different from the uid property, which each
external resource also has (but subresources don't).

External resources and internal resources are referred to with
ExtResource("id") and SubResource("id"), respectively. Because there
are different methods to refer to internal and external resources, you can have
the same ID for both an internal and external resource.

For example, to refer to the resource
[ext_resource type="Material" uid="uid://c4cp0al3ljsjv" path="res://material.tres" id="1_7bt6s"],
you would use ExtResource("1_7bt6s").

### External resources

External resources are links to resources not contained within the TSCN file
itself. An external resource consists of a path, a type, a UID (used to map its
filesystem location to a unique identifier) and an ID (used to refer to the
resource in the scene file).

Godot always generates absolute paths relative to the resource directory and
thus prefixed with res://, but paths relative to the TSCN file's location
are also valid.

Some example external resources are:

```gdscript
[ext_resource type="Texture2D" uid="uid://ccbm14ebjmpy1" path="res://gradient.tres" id="2_eorut"]
[ext_resource type="Material" uid="uid://c4cp0al3ljsjv" path="material.tres" id="1_7bt6s"]
```

Like TSCN files, a TRES file may contain single-line comments starting with a
semicolon (;). However, comments will be discarded when saving the resource
using the Godot editor.
Whitespace within a TRES file is not significant (except within strings), but
extraneous whitespace will be discarded when saving the file.

### Internal resources

A TSCN file can contain meshes, materials and other data. These are contained in
the internal resources section of the file. The heading for an internal
resource looks similar to those of external resources, except that it doesn't
have a path. Internal resources also have key=value pairs under each
heading. For example, a capsule collision shape looks like:

```gdscript
[sub_resource type="CapsuleShape3D" id="CapsuleShape3D_fdxgg"]
radius = 1.0
height = 3.0
```

Some internal resources contain links to other internal resources (such as a
mesh having a material). In this case, the referring resource must appear
before the reference to it. This means that order matters in the file's
internal resources section.

### ArrayMesh

An ArrayMesh consists of several surfaces contained in the _surfaces array
(notice the leading underscore). Each surface's data is stored in a dictionary
with the following keys:

- aabb: The computed axis-aligned bounding box for visibility.
- attribute_data: Vertex attribute data, such as normals, tangents, vertex
colors, UV1, UV2 and custom vertex data.
- bone_aabbs: The axis-aligned bounding box of each bone for visibility.
- format: The surface's buffer format.
- index_count: The number of indices in the surface. This must match
index_data's size.
- index_data: The index data, which determines which vertices from
vertex_data are drawn.
- lods: Level of detail variations, stored as an array. Each LOD level
represents two values in the array. The first value is the percentage of
screen space the LOD level is most suited for (edge length); the second value
is the list of indices that should be drawn for the given LOD level.
- material: The material used when drawing the surface.
- name: The surface's name. This can be used in scripts and is imported from
3D DCCs.
- primitive: The surface's primitive type, matching the Mesh.PrimitiveType Godot enum. 0 = points, 1 = lines, 2 = line
strip, 3 = triangles (most common), 4 = triangle strip.
- skin_data: Bone weight data.
- vertex_count: Number of vertices in the surface. This must match vertex_data's size.
- vertex_data: The vertex position data.

Here's an example of an ArrayMesh saved to its own .tres file. Some fields were shortened with ... for brevity:

```gdscript
[gd_resource type="ArrayMesh" format=3 uid="uid://dww8o7hsqrhx5"]
[ext_resource type="Material" path="res://player/model/playerobot.tres" id="1_r3bjq"]
[resource]
resource_name = "player_Sphere_016"
_surfaces = [{
"aabb": AABB(-0.207928, 1.21409, -0.14545, 0.415856, 0.226569, 0.223374),
"attribute_data": PackedByteArray(63, 121, ..., 117, 63),
"bone_aabbs": [AABB(0, 0, 0, -1, -1, -1), ..., AABB(-0.207928, 1.21409, -0.14545, 0.134291, 0.226569, 0.223374)],
"format": 7191,
"index_count": 1224,
"index_data": PackedByteArray(30, 0, ..., 150, 4),
"lods": [0.0382013, PackedByteArray(33, 1, ..., 150, 4)],
"material": ExtResource("1_r3bjq"),
"name": "playerobot",
"primitive": 3,
"skin_data": PackedByteArray(15, 0, ..., 0, 0),
"vertex_count": 1250,
"vertex_data": PackedByteArray(196, 169, ..., 11, 38)
}]
blend_shape_mode = 0
```

### Animation

Each animation has the following properties:

- length: The animation's length in seconds. Note that keyframes may be
placed outside the [0; length] interval, but they may have no effect
depending on the interpolation mode chosen.
- loop_mode: 0 = no looping, 1 = wrap-around looping, 2 =
clamped looping.
- step: The step size to use when editing this animation in the editor.
This is only used in the editor; it doesn't affect animation playback in any way.

Each track is described by a list of key-value pairs in the format
tracks//. Each track includes:

- type: The track's type. This defines what kind of properties may be
animated by this track, and how it'll be exposed to the user in the editor.
Valid types are value (generic property track), position_3d,
rotation_3d, scale_3d, blend_shape (optimized 3D animation
tracks), method (method call tracks), bezier (Bezier curve tracks),
audio (audio playback tracks), animation (tracks that play other
animations).
- imported: true if the track was created from an imported 3D scene,
false if it was manually created by the user in the Godot editor or using
a script.
- enabled: true if the track is effective, false if it was disabled
in the editor.
- path: Path to the node property that will be affected by the track. The
property is written after the node path with a : separator.
- interp: The interpolation mode to use. 0 = nearest, 1 = linear,
2 = cubic, 3 = linear angle, 4 = cubic angle.
- loop_wrap: true if the track is designed to wrap around when the
animation is looping, false if the track clamps to the first/last
keyframes.
- keys: The animation track's values. This attribute's structure depends on the type.

Here is a scene containing an AnimationPlayer that scales down a cube over time
using a generic property track. The AnimationLibrary workflow was not used, so
the animation library has an empty name (but the animation is still given a
scale_down name). Note that the RESET track was not created in this
AnimationPlayer for brevity:

```gdscript
[gd_scene format=3 uid="uid://cdyt3nktp6y6"]
[sub_resource type="Animation" id="Animation_r2qdp"]
resource_name = "scale_down"
length = 1.5
loop_mode = 2
step = 0.05
tracks/0/type = "value"
tracks/0/imported = false
tracks/0/enabled = true
tracks/0/path = NodePath("Box:scale")
tracks/0/interp = 1
tracks/0/loop_wrap = true
tracks/0/keys = {
"times": PackedFloat32Array(0, 1),
"transitions": PackedFloat32Array(1, 1),
"update": 0,
"values": [Vector3(1, 1, 1), Vector3(0, 0, 0)]
}
[sub_resource type="AnimationLibrary" id="AnimationLibrary_4qx36"]
_data = {
"scale_down": SubResource("Animation_r2qdp")
}
[sub_resource type="BoxMesh" id="BoxMesh_u688r"]
[node name="Node3D" type="Node3D" unique_id=2076735200]
[node name="AnimationPlayer" type="AnimationPlayer" parent="." unique_id=2139773137]
autoplay = "scale_down"
libraries = {
"": SubResource("AnimationLibrary_4qx36")
}
[node name="Box" type="MeshInstance3D" parent="." unique_id=711004519]
mesh = SubResource("BoxMesh_u688r")
```

For generic property value tracks, keys is a dictionary containing 3
arrays with positions in times (PackedFloat32Array), easing values in
transitions (PackedFloat32Array) and values in values (Array). There is
an additional update property, which is an integer with the values 0 =
continuous, 1 = discrete, 2 = capture.

Here is a second Animation resource that makes use of the 3D Position and 3D
Rotation tracks. These tracks (in addition to the 3D Scale track) replace
Transform tracks from Godot 3. They are optimized for fast playback and can
optionally be compressed.

The downside of these optimized track types is that they can't use custom easing
values. Instead, all keyframes use linear interpolation. That said, you can
still opt for using nearest or cubic interpolation for all keyframes in a given
track by changing the track's interpolation mode.

```gdscript
[sub_resource type="Animation" id="Animation_r2qdp"]
resource_name = "move_and_rotate"
length = 1.5
loop_mode = 2
step = 0.05
tracks/0/type = "position_3d"
tracks/0/imported = false
tracks/0/enabled = true
tracks/0/path = NodePath("Box")
tracks/0/interp = 1
tracks/0/loop_wrap = true
tracks/0/keys = PackedFloat32Array(0, 1, 0, 0, 0, 1.5, 1, 1.5, 1, 0)
tracks/1/type = "rotation_3d"
tracks/1/imported = false
tracks/1/enabled = true
tracks/1/path = NodePath("Box")
tracks/1/interp = 1
tracks/1/loop_wrap = true
tracks/1/keys = PackedFloat32Array(0, 1, 0.211, -0.047, 0.211, 0.953, 1.5, 1, 0.005, 0.976, -0.216, 0.022)
```

For 3D position, rotation and scale tracks, keys is a PackedFloat32Array
with all values stored in a sequence.

In the visual guide below, T is the keyframe's time in seconds since the
start of the animation, E is the keyframe's transition (currently always
1). For 3D position and scale tracks, X, Y, Z are the Vector3's
coordinates. For 3D rotation tracks, X, Y, Z and W are the
Quaternion's coordinates.

```gdscript
# For 3D position and scale, which use Vector3:
tracks//keys = PackedFloat32Array(T, E,   X, Y, Z,      T, E,   X, Y, Z, ...)
# For 3D rotation, which use Quaternion:
tracks//keys = PackedFloat32Array(T, E,   X, Y, Z, W,      T, E,   X, Y, Z, W, ...)
```
# Asset Library

- About the Asset Library
- Using the Asset Library
- Submitting to the Asset Library
