# C# basics

## Introduction

This page provides a brief introduction to C#, both what it is and
how to use it in Godot. Afterwards, you may want to look at
how to use specific features, read about the
differences between the C# and the GDScript API,
and (re)visit the Scripting section of the
step-by-step tutorial.

C# is a high-level programming language developed by Microsoft. In Godot,
it is implemented with the modern .NET runtime.

Attention

Projects written in C# using Godot 4 currently cannot be exported to the web
platform. To use C# on the web platform, consider Godot 3 instead.
Android and iOS platform support is available as of Godot 4.2, but is
experimental and some limitations apply.

Note

This is not a full-scale tutorial on the C# language as a whole.
If you aren't already familiar with its syntax or features, see the
Microsoft C# guide [https://docs.microsoft.com/en-us/dotnet/csharp/index]
or look for a suitable introduction elsewhere.

## Prerequisites

Godot bundles the parts of .NET needed to run already-compiled games.
However, Godot does not bundle the tools required to build and compile
games, such as MSBuild and the C# compiler. These are
included in the .NET SDK, and need to be installed separately.

In summary, you must have installed the .NET SDK and the .NET-enabled
version of Godot.

Download and install the latest stable version of the SDK from the
.NET download page [https://dotnet.microsoft.com/download].
Godot 4.5 requires .NET 8 or later, but exporting to Android requires .NET 9 or later.

Important

Be sure to install the 64-bit version of the SDK(s)
if you are using the 64-bit version of Godot.

If you are building Godot from source, make sure to follow the steps to enable
.NET support in your build as outlined in the Compiling with .NET
page.

## Configuring an external editor

C# support in Godot's built-in script editor is minimal. Consider using an
external IDE or editor, such as  Visual Studio Code [https://code.visualstudio.com/]
or Visual Studio [https://visualstudio.microsoft.com/]. These provide autocompletion, debugging, and other
useful features for C#. To select an external editor in Godot,
click on Editor → Editor Settings and scroll down to
Dotnet. Under Dotnet, click on Editor, and select your
external editor of choice. Godot currently supports the following
external editors:

- Visual Studio 2022
- Visual Studio Code
- MonoDevelop
- Visual Studio for Mac
- JetBrains Rider

See the following sections for how to configure an external editor:

### JetBrains Rider

After reading the "Prerequisites" section, you can download and install
JetBrains Rider [https://www.jetbrains.com/rider/download].

In Godot's Editor → Editor Settings menu:

- Set Dotnet -> Editor -> External Editor to JetBrains Rider.

In Rider:

- Set MSBuild version to .NET Core.
- If you are using a Rider version below 2024.2, install the Godot support plugin. This functionality is now built into Rider.

### Visual Studio Code

After reading the "Prerequisites" section, you can download and install
Visual Studio Code [https://code.visualstudio.com/download] (aka VS Code).

In Godot's Editor → Editor Settings menu:

- Set Dotnet -> Editor -> External Editor to Visual Studio Code.

In Visual Studio Code:

- Install the C# [https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp] extension.

To configure a project for debugging, you need a tasks.json and launch.json file in
the .vscode folder with the necessary configuration.

Here is an example launch.json:

```javascript
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": "Play",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build",
            "program": "${env:GODOT4}",
            "args": [],
            "cwd": "${workspaceFolder}",
            "stopAtEntry": false,
        }
    ]
}
```

For this launch configuration to work, you need to either setup a GODOT4
environment variable that points to the Godot executable, or replace program
parameter with the path to the Godot executable.

Here is an example tasks.json:

```javascript
{
    "version": "2.0.0",
    "tasks": [
        {
            "label": "build",
            "command": "dotnet",
            "type": "process",
            "args": [
                "build"
            ],
            "problemMatcher": "$msCompile"
        }
    ]
}
```

Now, when you start the debugger in Visual Studio Code, your Godot project will run.

### Visual Studio (Windows only)

Download and install the latest version of
Visual Studio [https://visualstudio.microsoft.com/downloads/].
Visual Studio will include the required SDKs if you have the correct
workloads selected, so you don't need to manually install the things
listed in the "Prerequisites" section.

While installing Visual Studio, select this workload:

- .NET desktop development

In Godot's Editor → Editor Settings menu:

- Set Dotnet -> Editor -> External Editor to Visual Studio.

Note

If you see an error like "Unable to find package Godot.NET.Sdk",
your NuGet configuration may be incorrect and need to be fixed.

A simple way to fix the NuGet configuration file is to regenerate it.
In a file explorer window, go to %AppData%\NuGet. Rename or delete
the NuGet.Config file. When you build your Godot project again,
the file will be automatically created with default values.

To debug your C# scripts using Visual Studio, open the .sln file that is generated
after opening the first C# script in the editor. In the Debug menu, go to the
Debug Properties menu item for your project. Click the Create a new profile
button and choose Executable. In the Executable field, browse to the path
of the C# version of the Godot editor, or type %GODOT4% if you have created an
environment variable for the Godot executable path. It must be the path to the main Godot
executable, not the 'console' version. For the Working Directory, type a single period,
., meaning the current directory. Also check the Enable native code debugging
checkbox. You may now close this window, click downward arrow on the debug profile
dropdown, and select your new launch profile. Hit the green start button, and your
game will begin playing in debug mode.

## Creating a C# script

After you successfully set up C# for Godot, you should see the following option
when selecting Attach Script in the context menu of a node in your scene:

![../../../_images/attachcsharpscript.png](../../../_images/attachcsharpscript.png)

Note that while some specifics change, most concepts work the same
when using C# for scripting. If you're new to Godot, you may want to follow
the tutorials on Scripting languages at this point.
While some documentation pages still lack C# examples, most notions
can be transferred from GDScript.

## Project setup and workflow

When you create the first C# script, Godot initializes the C# project files
for your Godot project. This includes generating a C# solution (.sln)
and a project file (.csproj), as well as some utility files and folders
(.godot/mono).
All of these but .godot/mono are important and should be committed to your
version control system. Everything under .godot can be safely added to the
ignore list of your VCS.
When troubleshooting, it can sometimes help to delete the .godot/mono folder
and let it regenerate.

## Example

Here's a blank C# script with some comments to demonstrate how it works.

```csharp
using Godot;
public partial class YourCustomClass : Node
{
    // Member variables here, example:
    private int _a = 2;
    private string _b = "textvar";
    public override void _Ready()
    {
        // Called every time the node is added to the scene.
        // Initialization here.
        GD.Print("Hello from C# to Godot :)");
    }
    public override void _Process(double delta)
    {
        // Called every frame. Delta is time since the last frame.
        // Update game logic here.
    }
}
```

As you can see, functions normally in global scope in GDScript like Godot's
print function are available in the GD static class which is part of
the Godot namespace. For a full list of methods in the GD class, see the
class reference pages for
@GDScript and @GlobalScope.

Note

Keep in mind that the class you wish to attach to your node should have the same
name as the .cs file. Otherwise, you will get the following error:

"Cannot find class XXX for script res://XXX.cs"

## General differences between C# and GDScript

The C# API uses PascalCase instead of snake_case in GDScript/C++.
Where possible, fields and getters/setters have been converted to properties.
In general, the C# Godot API strives to be as idiomatic as is reasonably possible.

For more information, see the C# API differences to GDScript page.

Warning

You need to (re)build the project assemblies whenever you want to see new
exported variables or signals in the editor. This build can be manually
triggered by clicking the Build button in the top right corner of the
editor.

![../../../_images/build_dotnet.png](../../../_images/build_dotnet.png)

You will also need to rebuild the project assemblies to apply changes in
"tool" scripts.

## Current gotchas and known issues

As C# support is quite new in Godot, there are some growing pains and things
that need to be ironed out. Below is a list of the most important issues
you should be aware of when diving into C# in Godot, but if in doubt, also
take a look over the official
issue tracker for .NET issues [https://github.com/godotengine/godot/labels/topic%3Adotnet].

- Writing editor plugins is possible, but it is currently quite convoluted.
- State is currently not saved and restored when hot-reloading,
with the exception of exported variables.
- Attached C# scripts should refer to a class that has a class name
that matches the file name.
- There are some methods such as Get()/Set(), Call()/CallDeferred()
and signal connection method Connect() that rely on Godot's snake_case API
naming conventions.
So when using e.g. CallDeferred("AddChild"), AddChild will not work because
the API is expecting the original snake_case version add_child. However, you
can use any custom properties or methods without this limitation.
Prefer using the exposed StringName in the PropertyName, MethodName and
SignalName to avoid extra StringName allocations and worrying about snake_case naming.

As of Godot 4.0, exporting .NET projects is supported for desktop platforms
(Linux, Windows and macOS). Other platforms will gain support in future 4.x
releases.

## Common pitfalls

You might encounter the following error when trying to modify some values in Godot
objects, e.g. when trying to change the X coordinate of a Node2D:

```csharp
public partial class MyNode2D : Node2D
{
    public override void _Ready()
    {
        Position.X = 100.0f;
        // CS1612: Cannot modify the return value of 'Node2D.Position' because
        // it is not a variable.
    }
}
```

This is perfectly normal. Structs (in this example, a Vector2) in C# are
copied on assignment, meaning that when you retrieve such an object from a
property or an indexer, you get a copy of it, not the object itself. Modifying
said copy without reassigning it afterwards won't achieve anything.

The workaround is simple: retrieve the entire struct, modify the value you want
to modify, and reassign the property.

```csharp
var newPosition = Position;
newPosition.X = 100.0f;
Position = newPosition;
```

Since C# 10, it is also possible to use with expressions [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/with-expression]
on structs, allowing you to do the same thing in a single line.

```csharp
Position = Position with { X = 100.0f };
```

You can read more about this error on the C# language reference [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/cs1612].

## Performance of C# in Godot

See also

For a performance comparison of the languages Godot supports,
see Which programming language is fastest?.

Most properties of Godot C# objects that are based on GodotObject
(e.g. any Node like Control or Node3D like Camera3D) require native (interop) calls as they talk to
Godot's C++ core.
Consider assigning values of such properties into a local variable if you need to modify or read them multiple times at
a single code location:

```csharp
using Godot;
public partial class YourCustomClass : Node3D
{
    private void ExpensiveReposition()
    {
        for (var i = 0; i < 10; i++)
        {
            // Position is read and set 10 times which incurs native interop.
            // Furthermore the object is repositioned 10 times in 3D space which
            // takes additional time.
            Position += new Vector3(i, i);
        }
    }
    private void Reposition()
    {
        // A variable is used to avoid native interop for Position on every loop.
        var newPosition = Position;
        for (var i = 0; i < 10; i++)
        {
            newPosition += new Vector3(i, i);
        }
        // Setting Position only once avoids native interop and repositioning in 3D space.
        Position = newPosition;
    }
}
```

Passing raw arrays (such as byte[]) or string to Godot's C# API requires marshalling which is
comparatively pricey.

The implicit conversion from string to NodePath or StringName incur both the native interop and marshalling
costs as the string has to be marshalled and passed to the respective native constructor.

## Using NuGet packages in Godot

NuGet [https://www.nuget.org/] packages can be installed and used with Godot,
as with any C# project. Many IDEs are able to add packages directly.
They can also be added manually by adding the package reference in
the .csproj file located in the project root:

```xml
    
        
    
    ...

```

Godot automatically downloads and sets up newly added NuGet packages
the next time it builds the project.

## Profiling your C# code

The following tools may be used for performance and memory profiling of your managed code:

- JetBrains Rider with dotTrace/dotMemory plugin.
- Standalone JetBrains dotTrace/dotMemory.
- Visual Studio.

Profiling managed and unmanaged code at once is possible with both JetBrains tools and Visual Studio, but limited to Windows.
# C# language features

This page provides an overview of the commonly used features of both C# and Godot
and how they are used together.

## Type conversion and casting

C# is a statically typed language. Therefore, you can't do the following:

```csharp
var mySprite = GetNode("MySprite");
mySprite.SetFrame(0);
```

The method GetNode() returns a Node instance.
You must explicitly convert it to the desired derived type, Sprite2D in this case.

For this, you have various options in C#.

Casting and Type Checking

Throws InvalidCastException if the returned node cannot be cast to Sprite2D.
You would use it instead of the as operator if you are pretty sure it won't fail.

```csharp
Sprite2D mySprite = (Sprite2D)GetNode("MySprite");
mySprite.SetFrame(0);
```

Using the AS operator

The as operator returns null if the node cannot be cast to Sprite2D,
and for that reason, it cannot be used with value types.

```csharp
Sprite2D mySprite = GetNode("MySprite") as Sprite2D;
// Only call SetFrame() if mySprite is not null
mySprite?.SetFrame(0);
```

Using the generic methods

Generic methods are also provided to make this type conversion transparent.

GetNode() casts the node before returning it. It will throw an InvalidCastException if the node cannot be cast to the desired type.

```csharp
Sprite2D mySprite = GetNode("MySprite");
mySprite.SetFrame(0);
```

GetNodeOrNull() uses the as operator and will return null if the node cannot be cast to the desired type.

```csharp
Sprite2D mySprite = GetNodeOrNull("MySprite");
// Only call SetFrame() if mySprite is not null
mySprite?.SetFrame(0);
```

Type checking using the IS operator

To check if the node can be cast to Sprite2D, you can use the is operator.
The is operator returns false if the node cannot be cast to Sprite2D,
otherwise it returns true. Note that when the is operator is used against null
the result is always going to be false.

```csharp
if (GetNode("MySprite") is Sprite2D)
{
    // Yup, it's a Sprite2D!
}
if (null is Sprite2D)
{
    // This block can never happen.
}
```

You can also declare a new variable to conditionally store the result of the cast
if the is operator returns true.

```csharp
if (GetNode("MySprite") is Sprite2D mySprite)
{
    // The mySprite variable only exists inside this block, and it's never null.
    mySprite.SetFrame(0);
}
```

For more advanced type checking, you can look into Pattern Matching [https://docs.microsoft.com/en-us/dotnet/csharp/pattern-matching].

## Preprocessor defines

Godot has a set of defines that allow you to change your C# code
depending on the environment you are compiling to.

### Examples

For example, you can change code based on the platform:

```csharp
    public override void _Ready()
    {
#if (GODOT_MOBILE || GODOT_WEB)
        // Use simple objects when running on less powerful systems.
        SpawnSimpleObjects();
#else
        SpawnComplexObjects();
#endif
    }
```

Or you can detect which engine your code is in, useful for making cross-engine libraries:

```csharp
    public void MyPlatformPrinter()
    {
#if GODOT
        GD.Print("This is Godot.");
#elif UNITY_5_3_OR_NEWER
        print("This is Unity.");
#else
        throw new NotSupportedException("Only Godot and Unity are supported.");
#endif
    }
```

Or you can write scripts that target multiple Godot versions and take
advantage of features that are only available on some of those versions:

```csharp
    public void UseCoolFeature()
    {
#if GODOT4_3_OR_GREATER || GODOT4_2_2_OR_GREATER
        // Use CoolFeature, that was added to Godot in 4.3 and cherry-picked into 4.2.2, here.
#else
        // Use a workaround for the absence of CoolFeature here.
#endif
    }
```

### Full list of defines

- GODOT is always defined for Godot projects.
- TOOLS is defined when building with the Debug configuration (editor and editor player).
- GODOT_REAL_T_IS_DOUBLE is defined when the GodotFloat64 property is set to true.
- One of GODOT_LINUXBSD, GODOT_WINDOWS, GODOT_OSX,
GODOT_ANDROID, GODOT_IOS, GODOT_WEB
depending on the OS. These names may change in the future.
These are created from the get_name() method of the
OS singleton, but not every possible OS
the method returns is an OS that Godot with .NET runs on.
- GODOTX, GODOTX_Y, GODOTX_Y_Z, GODOTx_OR_GREATER,
GODOTX_y_OR_GREATER, and GODOTX_Y_z_OR_GREATER, where X, Y,
and Z are replaced by the current major, minor and patch version of Godot.
x, y, and z are replaced by all values from 0 to the current version number for that
component.

Note
These defines were first added in Godot 4.0.4 and 4.1. Version defines for
prior versions do not exist, regardless of the current Godot version.

For example: Godot 4.0.5 defines GODOT4, GODOT4_OR_GREATER,
GODOT4_0, GODOT4_0_OR_GREATER, GODOT4_0_5,
GODOT4_0_4_OR_GREATER, and GODOT4_0_5_OR_GREATER. Godot 4.3.2 defines
GODOT4, GODOT4_OR_GREATER, GODOT4_3, GODOT4_0_OR_GREATER,
GODOT4_1_OR_GREATER, GODOT4_2_OR_GREATER, GODOT4_3_OR_GREATER,
GODOT4_3_2, GODOT4_3_0_OR_GREATER, GODOT4_3_1_OR_GREATER, and
GODOT4_3_2_OR_GREATER.

When exporting, the following may also be defined depending on the export features:

- One of GODOT_PC, GODOT_MOBILE, or GODOT_WEB depending on the platform type.
- One of GODOT_WINDOWS, GODOT_LINUXBSD, GODOT_MACOS, GODOT_ANDROID, GODOT_IOS, or GODOT_WEB depending on the platform.

To see an example project, see the OS testing demo:
https://github.com/godotengine/godot-demo-projects/tree/master/misc/os_test
# C# style guide

Having well-defined and consistent coding conventions is important for every project, and Godot
is no exception to this rule.

This page contains a coding style guide, which is followed by developers of and contributors to Godot
itself. As such, it is mainly intended for those who want to contribute to the project, but since
the conventions and guidelines mentioned in this article are those most widely adopted by the users
of the language, we encourage you to do the same, especially if you do not have such a guide yet.

Note

This article is by no means an exhaustive guide on how to follow the standard coding
conventions or best practices. If you feel unsure of an aspect which is not covered here,
please refer to more comprehensive documentation, such as
C# Coding Conventions [https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/inside-a-program/coding-conventions] or
Framework Design Guidelines [https://docs.microsoft.com/en-us/dotnet/standard/design-guidelines/naming-guidelines].

## Language specification

Godot currently uses C# version 12.0 in its engine and example source code,
as this is the version supported by .NET 8.0 (the current baseline requirement).
So, before we move to a newer version, care must be taken to avoid mixing
language features only available in C# 13.0 or later.

For detailed information on C# features in different versions, please see
What's New in C# [https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/].

## Formatting

### General guidelines

- Use line feed (LF) characters to break lines, not CRLF or CR.
- Use one line feed character at the end of each file, except for csproj files.
- Use UTF-8 encoding without a byte order mark [https://en.wikipedia.org/wiki/Byte_order_mark].
- Use 4 spaces instead of tabs for indentation (which is referred to as "soft tabs").
- Consider breaking a line into several if it's longer than 100 characters.

### Line breaks and blank lines

For a general indentation rule, follow the "Allman Style" [https://en.wikipedia.org/wiki/Indentation_style#Allman_style]
which recommends placing the brace associated with a control statement on the next line, indented to
the same level:

```csharp
// Use this style:
if (x > 0)
{
    DoSomething();
}
// NOT this:
if (x > 0) {
    DoSomething();
}
```

However, you may choose to omit line breaks inside brackets:

- For simple property accessors.
- For simple object, array, or collection initializers.
- For abstract auto property, indexer, or event declarations.

```csharp
// You may put the brackets in a single line in following cases:
public interface MyInterface
{
    int MyProperty { get; set; }
}
public class MyClass : ParentClass
{
    public int Value
    {
        get { return 0; }
        set
        {
            ArrayValue = new [] {value};
        }
    }
}
```

Insert a blank line:

- After a list of using statements.
- Between method, properties, and inner type declarations.
- At the end of each file.

Field and constant declarations can be grouped together according to relevance. In that case, consider
inserting a blank line between the groups for easier reading.

Avoid inserting a blank line:

- After {, the opening brace.
- Before }, the closing brace.
- After a comment block or a single-line comment.
- Adjacent to another blank line.

```csharp
using System;
using Godot;
                                          // Blank line after `using` list.
public class MyClass
{                                         // No blank line after `{`.
    public enum MyEnum
    {
        Value,
        AnotherValue                      // No blank line before `}`.
    }
                                          // Blank line around inner types.
    public const int SomeConstant = 1;
    public const int AnotherConstant = 2;
    private Vector3 _x;                  // Related constants or fields can be
    private Vector3 _y;                  // grouped together.
    private float _width;
    private float _height;
    public int MyProperty { get; set; }
                                          // Blank line around properties.
    public void MyMethod()
    {
        // Some comment.
        AnotherMethod();                  // No blank line after a comment.
    }
                                          // Blank line around methods.
    public void AnotherMethod()
    {
    }
}
```

### Using spaces

Insert a space:

- Around a binary and ternary operator.
- Between an opening parenthesis and if, for, foreach, catch, while, lock or using keywords.
- Before and within a single line accessor block.
- Between accessors in a single line accessor block.
- After a comma which is not at the end of a line.
- After a semicolon in a for statement.
- After a colon in a single line case statement.
- Around a colon in a type declaration.
- Around a lambda arrow.
- After a single-line comment symbol (//), and before it if used at the end of a line.
- After the opening brace, and before the closing brace in a single line initializer.

Do not use a space:

- After type cast parentheses.

The following example shows a proper use of spaces, according to some of the above mentioned conventions:

```csharp
public class MyClass : Parent
{
    public float MyProperty { get; set; }
    public float AnotherProperty
    {
        get { return MyProperty; }
    }
    public void MyMethod()
    {
        int[] values = { 1, 2, 3, 4 };
        int sum = 0;
        // Single line comment.
        for (int i = 0; i < values.Length; i++)
        {
            switch (i)
            {
                case 3: return;
                default:
                    sum += i > 2 ? 0 : 1;
                    break;
            }
        }
        i += (int)MyProperty; // No space after a type cast.
    }
}
```

## Naming conventions

Use PascalCase for all namespaces, type names and member level identifiers (i.e. methods, properties,
constants, events), except for private fields:

```csharp
namespace ExampleProject
{
    public class PlayerCharacter
    {
        public const float DefaultSpeed = 10f;
        public float CurrentSpeed { get; set; }
        protected int HitPoints;
        private void CalculateWeaponDamage()
        {
        }
    }
}
```

Use camelCase for all other identifiers (i.e. local variables, method arguments), and use
an underscore (_) as a prefix for private fields (but not for methods or properties, as explained above):

```csharp
private Vector3 _aimingAt; // Use an `_` prefix for private fields.
private void Attack(float attackStrength)
{
    Enemy targetFound = FindTarget(_aimingAt);
    targetFound?.Hit(attackStrength);
}
```

There's an exception with acronyms which consist of two letters, like UI, which should be written in
uppercase letters where PascalCase would be expected, and in lowercase letters otherwise.

Note that id is not an acronym, so it should be treated as a normal identifier:

```csharp
public string Id { get; }
public UIManager UI
{
    get { return uiManager; }
}
```

It is generally discouraged to use a type name as a prefix of an identifier, like string strText
or float fPower, for example. An exception is made, however, for interfaces, which
should, in fact, have an uppercase letter I prefixed to their names, like IInventoryHolder or IDamageable.

Lastly, consider choosing descriptive names and do not try to shorten them too much if it affects
readability.

For instance, if you want to write code to find a nearby enemy and hit it with a weapon, prefer:

```csharp
FindNearbyEnemy()?.Damage(weaponDamage);
```

Rather than:

```csharp
FindNode()?.Change(wpnDmg);
```

## Member variables

Don't declare member variables if they are only used locally in a method, as it
makes the code more difficult to follow. Instead, declare them as local
variables in the method's body.

## Local variables

Declare local variables as close as possible to their first use. This makes it
easier to follow the code, without having to scroll too much to find where the
variable was declared.

## Implicitly typed local variables

Consider using implicitly typing (var) for declaration of a local variable, but do so
only when the type is evident from the right side of the assignment:

```csharp
// You can use `var` for these cases:
var direction = new Vector2(1, 0);
var value = (int)speed;
var text = "Some value";
for (var i = 0; i < 10; i++)
{
}
// But not for these:
var value = GetValue();
var velocity = direction * 1.5;
// It's generally a better idea to use explicit typing for numeric values, especially with
// the existence of the `real_t` alias in Godot, which can either be double or float
// depending on the build configuration.
var value = 1.5;
```

## Other considerations

> Use explicit access modifiers.
> Use properties instead of non-private fields.
> Use modifiers in this order:
> public/protected/private/internal/virtual/override/abstract/new/static/readonly.
> Avoid using fully-qualified names or this. prefix for members when it's not necessary.
> Remove unused using statements and unnecessary parentheses.
> Consider omitting the default initial value for a type.
> Consider using null-conditional operators or type initializers to make the code more compact.
> Use safe cast when there is a possibility of the value being a different type, and use direct cast otherwise.
# C# diagnostics

Godot includes analyzers that inspect your C# source code to check for invalid
or unsupported code and let you know that something is wrong during build time.

## Rules

- GD0001: Missing partial modifier on declaration of type that derives from GodotObject
- GD0002: Missing partial modifier on declaration of type which contains nested classes that derive from GodotObject
- GD0003: Found multiple classes with the same name in the same script file
- GD0101: The exported member is static
- GD0102: The type of the exported member is not supported
- GD0103: The exported member is read-only
- GD0104: The exported property is write-only
- GD0105: The exported property is an indexer
- GD0106: The exported property is an explicit interface implementation
- GD0107: Types not derived from Node should not export Node members
- GD0108: The exported tool button is not in a tool class
- GD0109: The '[ExportToolButton]' attribute cannot be used with another '[Export]' attribute
- GD0110: The exported tool button is not a Callable
- GD0111: The exported tool button must be an expression-bodied property
- GD0201: The name of the delegate must end with 'EventHandler'
- GD0202: The parameter of the delegate signature of the signal is not supported
- GD0203: The delegate signature of the signal must return void
- GD0301: The generic type argument must be a Variant compatible type
- GD0302: The generic type parameter must be annotated with the '[MustBeVariant]' attribute
- GD0303: The parent symbol of a type argument that must be Variant compatible was not handled
- GD0401: The class must derive from Godot.GodotObject or a derived class
- GD0402: The class must not be generic
# GD0001: Missing partial modifier on declaration of type that derives from GodotObject

 |
Rule ID | GD0001
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A type that derives from GodotObject is not declared partial.

## Rule description

Godot source generators add generated code to user-defined types to implement
the integration with the engine. Source generators can't add generated code to
types that aren't declared partial.

```csharp
// The source generators can't enhance this type to work with Godot.
public class InvalidNode : Node { }
// The source generators can enhance this type to work with Godot.
public partial class ValidNode : Node { }
```

## How to fix violations

To fix a violation of this rule, add the partial keyword to the type
declaration.

## When to suppress warnings

Do not suppress a warning from this rule. Types that derive from GodotObject
but aren't partial can't be enhanced by the source generators, resulting in
unexpected runtime errors.
# GD0002: Missing partial modifier on declaration of type which contains nested classes that derive from GodotObject

 |
Rule ID | GD0002
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A type that derives from GodotObject is contained in a non-partial type declaration.

## Rule description

Godot source generators add generated code to user-defined types to implement
the integration with the engine. Source generators can't add generated code to
types that aren't declared partial.

```csharp
public class InvalidParentType
{
    // MyNode is contained in a non-partial type so the source generators
    // can't enhance this type to work with Godot.
    public partial class MyNode : Node { }
}
public partial class ValidParentType
{
    // MyNode is contained in a partial type so the source generators
    // can enhance this type to work with Godot.
    public partial class MyNode : Node { }
}
```

## How to fix violations

To fix a violation of this rule, add the partial keyword to the type
declaration.

## When to suppress warnings

Do not suppress a warning from this rule. Types that derive from GodotObject
but aren't partial can't be enhanced by the source generators, resulting in
unexpected runtime errors.
# GD0003: Found multiple classes with the same name in the same script file

 |
Rule ID | GD0003
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A script file contains multiple types that derives from GodotObject with
a name that matches the script file. Only one type in the script file should
match the file name.

## Rule description

Godot requires scripts to have a unique path so every type must be defined on its
own file and the type name must match the file name.

```csharp
public partial class MyNode : Node { }
namespace DifferentNamespace
{
    // Invalid because there's already a type with the name MyNode in this file.
    public partial class MyNode : Node { }
}
// Invalid because there's already a type with the name MyNode in this file.
public partial class MyNode : Node { }
```

## How to fix violations

To fix a violation of this rule, move each type declaration to a different file.

## When to suppress warnings

Do not suppress a warning from this rule. Types that derive from GodotObject
must have a unique path otherwise the engine can't load the script by path,
resulting in unexpected runtime errors.
# GD0101: The exported member is static

 |
Rule ID | GD0101
Category | Usage
Fix is breaking or non-breaking | Breaking - If the static keyword is removed
Non-breaking - If the [Export] attribute is removed
Enabled by default | Yes

## Cause

A static member is annotated with the [Export] attribute. Static members
can't be exported.

## Rule description

Godot doesn't allow exporting static members.

```csharp
// Static members can't be exported.
[Export]
public static int InvalidProperty { get; set; }
// Instance members can be exported.
[Export]
public int ValidProperty { get; set; }
```

## How to fix violations

To fix a violation of this rule, remove the [Export] attribute or remove the
static keyword.

## When to suppress warnings

Do not suppress a warning from this rule. Static members can't be exported so
they will be ignored by Godot, resulting in runtime errors.
# GD0102: The type of the exported member is not supported

 |
Rule ID | GD0102
Category | Usage
Fix is breaking or non-breaking | Breaking - If the member type is changed
Non-breaking - If the [Export] attribute is removed
Enabled by default | Yes

## Cause

An unsupported type is specified for a member annotated with the [Export]
attribute when a
Variant-compatible type is expected.

## Rule description

Every exported member must be Variant-compatible so it can be marshalled by
the engine.

```csharp
class SomeType { }
// SomeType is not a valid member type because it doesn't derive from GodotObject,
// so it's not compatible with Variant.
[Export]
public SomeType InvalidProperty { get; set; }
// System.Int32 is a valid type because it's compatible with Variant.
[Export]
public int ValidProperty { get; set; }
```

## How to fix violations

To fix a violation of this rule, change the member's type to be Variant-compatible
or remove the [Export] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Members with types that can't be marshalled
will result in runtime errors.
# GD0103: The exported member is read-only

 |
Rule ID | GD0103
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A read-only member is annotated with the [Export] attribute. Read-only members
can't be exported.

## Rule description

Godot doesn't allow exporting read-only members.

```csharp
// Read-only fields can't be exported.
[Export]
public readonly int invalidField;
// This field can be exported because it's not declared 'readonly'.
[Export]
public int validField;
// Read-only properties can't be exported.
[Export]
public int InvalidProperty { get; }
// This property can be exported because it has both a getter and a setter.
[Export]
public int ValidProperty { get; set; }
```

## How to fix violations

To fix a violation of this rule for fields, remove the readonly keyword or
remove the [Export] attribute.

To fix a violation of this rule for properties, make sure the property declares
both a getter and a setter, or remove the [Export] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Read-only members can't be exported so
they will be ignored by Godot, resulting in runtime errors.
# GD0104: The exported property is write-only

 |
Rule ID | GD0104
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A write-only property is annotated with the [Export] attribute. Write-only properties
can't be exported.

## Rule description

Godot doesn't allow exporting write-only properties.

```csharp
private int _backingField;
// Write-only properties can't be exported.
[Export]
public int InvalidProperty { set => _backingField = value; }
// This property can be exported because it has both a getter and a setter.
[Export]
public int ValidProperty { get; set; }
```

## How to fix violations

To fix a violation of this rule, make sure the property declares
both a getter and a setter, or remove the [Export] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Write-only members can't be exported so
they will be ignored by Godot, resulting in runtime errors.
# GD0105: The exported property is an indexer

 |
Rule ID | GD0105
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

An indexer is annotated with the [Export] attribute. Indexers can't be exported.

## Rule description

Godot doesn't allow exporting indexer properties.

```csharp
private int[] _backingField;
// Indexers can't be exported.
[Export]
public int this[int index]
{
    get => _backingField[index];
    set => _backingField[index] = value;
}
```

## How to fix violations

To fix a violation of this rule, remove the [Export] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Indexers can't be exported so
they will be ignored by Godot, resulting in runtime errors.
# GD0106: The exported property is an explicit interface implementation

 |
Rule ID | GD0106
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

An explicit interface property implementation is annotated with the [Export]
attribute. Properties that implement an interface explicitly can't be exported.

## Rule description

Godot doesn't allow exporting explicit interface property implementations.
When an interface member is implemented explicitly, the member is hidden and
consumers can't access them unless the type is converted to the interface first.
Explicitly implemented members can also share the same name of other members in
the type, so it could create naming conflicts with other exported members.

```csharp
public interface MyInterface
{
    public int MyProperty { get; set; }
}
public class MyNode1 : Node, MyInterface
{
    // The property can be exported because it implements the interface implicitly.
    [Export]
    public int MyProperty { get; set; }
}
public class MyNode2 : Node, MyInterface
{
    // The property can't be exported because it implements the interface explicitly.
    [Export]
    int MyInterface.MyProperty { get; set; }
}
```

## How to fix violations

To fix a violation of this rule, implement the interface implicitly or remove
the [Export] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Explicit interface property implementations
can't be exported so they will be ignored by Godot, resulting in runtime errors.
# GD0107: Types not derived from Node should not export Node members

 |
Rule ID | GD0107
Category | Usage
Fix is breaking or non-breaking | Breaking
Enabled by default | Yes

## Cause

A type that doesn't derive from Node contains an exported field or property
of a type that derives from Node.

## Rule description

Exported nodes are serialized as NodePath. Only types derived from Node
are able to get the node instance from the NodePath.

## How to fix violations

To fix a violation of this rule, avoid exporting Node members on a type that
doesn't derive from Node, or consider exporting a NodePath.

## When to suppress warnings

Do not suppress a warning from this rule. Types that don't derive from Node
will be unable to retrieve the right node instance for exported Node members,
resulting in unexpected runtime errors.
# GD0108: The exported tool button is not in a tool class

 |
Rule ID | GD0108
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A property is annotated with the [ExportToolButton] attribute in a class that
is not annotated with the [Tool] attribute.

## Rule description

The [ExportToolButton] is used to create clickable buttons in the inspector so,
like every other script that runs in the editor, it needs to be annotated with the
[Tool] attribute.

```csharp
[Tool]
public partial class MyNode : Node
{
    [ExportToolButton("Click me!")]
    public Callable ClickMeButton => Callable.From(ClickMe);
    private static void ClickMe()
    {
        GD.Print("Hello world!");
    }
}
```

## How to fix violations

To fix a violation of this rule, add the [Tool] attribute to the class that
contains the member annotated with the [ExportToolButton] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. The clickable buttons in the inspector
won't be functional if their script is not annotated with the [Tool] attribute.
# GD0109: The '[ExportToolButton]' attribute cannot be used with another '[Export]' attribute

 |
Rule ID | GD0109
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A property is annotated with both the [ExportToolButton] and the [Export]
attributes.

## Rule description

The [ExportToolButton] attribute already implies exporting the member, so
the [Export] is unnecessary.

## How to fix violations

To fix a violation of this rule, remove the [Export] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Multiple export attributes may lead
to duplicated members, resulting in unexpected runtime errors.
# GD0110: The exported tool button is not a Callable

 |
Rule ID | GD0110
Category | Usage
Fix is breaking or non-breaking | Breaking - If the property's type is changed to Callable
Non-breaking - If the [ExportToolButton] is replaced with [Export]
Enabled by default | Yes

## Cause

A property of a type different from Callable is annotated with the
[ExportToolButton] attribute.

## Rule description

The [ExportToolButton] attribute is used to create clickable buttons in the inspector so,
the property must be a Callable that will be executed when clicking the button.

## How to fix violations

To fix a violation of this rule, change the type of the property to Callable.
Alternatively, if you intended to export a normal property, replace the
[ExportToolButton] attribute with [Export].

## When to suppress warnings

Do not suppress a warning from this rule. The exported property must be a Callable
so it can executed in the editor when clicking the button in the inspector.
# GD0111: The exported tool button must be an expression-bodied property

 |
Rule ID | GD0111
Category | Usage
Fix is breaking or non-breaking | Non-breaking
Enabled by default | Yes

## Cause

A property is annotated with the [ExportToolButton] attribute but it's not
an expression-bodied property [https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/statements-expressions-operators/expression-bodied-members#properties].

## Rule description

When reloading the .NET assembly, Godot will attempt to serialize exported
members to preserve their values. A field or a property with a backing field
that stores a Callable may prevent the unloading of the assembly.

An expression-bodied property doesn't have a backing field and won't store
the Callable, so Godot won't attempt to serialize it, which should result
in the successful reloading of the .NET assembly.

```csharp
[ExportToolButton("Click me!")]
public Callable ValidClickMeButton => Callable.From(ClickMe);
// Invalid because the Callable will be stored in the property's backing field.
[ExportToolButton("Click me!")]
public Callable InvalidClickMeButton { get; } = Callable.From(ClickMe);
```

## How to fix violations

To fix a violation of this rule, replace the property implementation with an
expression-bodied property [https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/statements-expressions-operators/expression-bodied-members#properties].

## When to suppress warnings

Do not suppress a warning from this rule. Callable instances may prevent
the .NET assembly from unloading.
# GD0201: The name of the delegate must end with 'EventHandler'

 |
Rule ID | GD0201
Category | Usage
Fix is breaking or non-breaking | Breaking
Enabled by default | Yes

## Cause

A delegate annotated with the [Signal] attribute has a name that doesn't
end with 'EventHandler'.

## Rule description

Godot source generators will generate C# events using the name of the delegate
with the 'EventHandler' suffix removed. Adding the 'EventHandler' suffix to the
name of delegates used in events is a .NET naming convention [https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/names-of-classes-structs-and-interfaces#names-of-common-types].

Using a suffix for the delegate allows the generated event to use the name without
the suffix avoiding a naming conflict.

```csharp
// This delegate is invalid since the name doesn't end with 'EventHandler'.
[Signal]
public void InvalidSignal();
// This delegate is valid since the name ends with 'EventHandler'.
[Signal]
public void ValidSignalEventHandler();
```

Take a look at the C# signals documentation for more
information about how to declare and use signals.

## How to fix violations

To fix a violation of this rule, add 'EventHandler' to the end of the delegate name.

## When to suppress warnings

Do not suppress a warning from this rule. Signal delegates without the suffix
will be ignored by the source generator, so the signal won't be registered.
# GD0202: The parameter of the delegate signature of the signal is not supported

 |
Rule ID | GD0202
Category | Usage
Fix is breaking or non-breaking | Breaking - If the parameter type is changed
Non-breaking - If the [Signal] attribute is removed
Enabled by default | Yes

## Cause

An unsupported type is specified for a parameter of a delegate annotated with
the [Signal] attribute when a
Variant-compatible type is expected.

## Rule description

Every signal parameter must be Variant-compatible so it can be marshalled when
emitting the signal and invoking the callbacks.

```csharp
class SomeType { }
// SomeType is not a valid parameter type because it doesn't derive from GodotObject,
// so it's not compatible with Variant.
public void InvalidSignalEventHandler(SomeType someType);
// System.Int32 is a valid type because it's compatible with Variant.
public void ValidSignalEventHandler(int someInt);
```

Take a look at the C# signals documentation for more
information about how to declare and use signals.

## How to fix violations

To fix a violation of this rule, change the parameter type to be Variant-compatible
or remove the [Signal] attribute from the delegate. Note that removing the
attribute will mean the signal is not registered.

Tip

If the signal doesn't need to interact with Godot, consider using
C# events [https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/]
directly. Pure C# events allow you to use any C# type for its parameters.

## When to suppress warnings

Do not suppress a warning from this rule. Signal delegates with parameters that
can't be marshalled will result in runtime errors when emitting the signal or
invoking the callbacks.
# GD0203: The delegate signature of the signal must return void

 |
Rule ID | GD0203
Category | Usage
Fix is breaking or non-breaking | Breaking - If the return type is changed
Non-breaking - If the [Signal] attribute is removed
Enabled by default | Yes

## Cause

A delegate annotated with the [Signal] attribute has a return type when
void was expected.

## Rule description

Every signal must return void. There can be multiple callbacks registered
for each signal, if signal callbacks could return something it wouldn't be
possible to determine which of the returned values to use.

```csharp
// This signal delegate is invalid because it doesn't return void.
public int InvalidSignalEventHandler();
// This signal delegate is valid because it returns void.
public void ValidSignalEventHandler();
```

Take a look at the C# signals documentation for more
information about how to declare and use signals.

## How to fix violations

To fix a violation of this rule, change the delegate to return void or
remove the [Signal] attribute from the delegate. Note that removing the
attribute will mean the signal is not registered.

Tip

If the signal doesn't need to interact with Godot, consider using
C# events [https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/]
directly. Pure C# events allow you to use any C# type for its parameters.

## When to suppress warnings

Do not suppress a warning from this rule. Signal delegates that return something
will result in unexpected runtime errors.
# GD0301: The generic type argument must be a Variant compatible type

 |
Rule ID | GD0301
Category | Usage
Fix is breaking or non-breaking | Breaking
Enabled by default | Yes

## Cause

An unsupported type is specified for a generic type argument when a
Variant-compatible type is expected.

## Rule description

When a generic type parameter is annotated with the [MustBeVariant] attribute,
the generic type is required to be a Variant-compatible type. For example,
the generic Godot.Collections.Array type only supports items of a type
that can be converted to Variant.

```csharp
class SomeType { }
// SomeType is not a valid type because it doesn't derive from GodotObject,
// so it's not compatible with Variant.
var invalidArray = new Godot.Collections.Array();
// System.Int32 is a valid type because it's compatible with Variant.
var validArray = new Godot.Collections.Array();
```

## How to fix violations

To fix a violation of this rule, change the generic type argument to be a
Variant-compatible type or use a different API that doesn't require the generic
type argument to be a Variant-compatible type.

## When to suppress warnings

Do not suppress a warning from this rule. API that contains generic type arguments
annotated with the [MustBeVariant] attribute usually has this requirement
because the values will be passed to the engine, if the type can't be marshalled
it will result in runtime errors.
# GD0302: The generic type parameter must be annotated with the '[MustBeVariant]' attribute

 |
Rule ID | GD0302
Category | Usage
Fix is breaking or non-breaking | Breaking
Enabled by default | Yes

## Cause

A generic type is specified for a generic type argument when a
Variant-compatible type is expected,
but the specified generic type is not annotated with the [MustBeVariant]
attribute.

## Rule description

When a generic type parameter is annotated with the [MustBeVariant] attribute,
the generic type is required to be a Variant-compatible type. When the type used
is also a generic type, this generic type must be annotated with the [MustBeVariant]
attribute as well. For example, the generic Godot.Collections.Array type
only supports items of a type that can be converted to Variant, a generic type
can be specified if it's properly annotated.

```csharp
public void Method1()
{
    // T is not valid here because it may not a Variant-compatible type.
    var invalidArray = new Godot.Collections.Array();
}
public void Method2<[MustBeVariant] T>()
{
    // T is guaranteed to be a Variant-compatible type because it's annotated
    // with the [MustBeVariant] attribute, so it can be used here.
    var validArray = new Godot.Collections.Array();
}
```

## How to fix violations

To fix a violation of this rule, add the [MustBeVariant] attribute to the
generic type that is used as a generic type argument that must be Variant-compatible.

## When to suppress warnings

Do not suppress a warning from this rule. API that contains generic type arguments
annotated with the [MustBeVariant] attribute usually has this requirement
because the values will be passed to the engine, if the type can't be marshalled
it will result in runtime errors.
# GD0303: The parent symbol of a type argument that must be Variant compatible was not handled

 |
Rule ID | GD0303
Category | Usage
Fix is breaking or non-breaking | Not fixable
Enabled by default | Yes

## Cause

This is a bug in the engine and must be reported.

## Rule description

The MustBeVariantAnalyzer has found an unhandled case in the user source
code. Please, open an issue [https://github.com/godotengine/godot/issues]
and attach a minimal reproduction project so it can be fixed.

## How to fix violations

Violations of this rule can't be fixed.

## When to suppress warnings

Suppressing a warning from this rule may result in unexpected errors, since the
case found by the analyzer may need to be handled by the user to prevent
types that are not Variant-compatible from reaching the engine. Attempting to
marshal incompatible types will result in runtime errors.
# GD0401: The class must derive from Godot.GodotObject or a derived class

 |
Rule ID | GD0401
Category | Usage
Fix is breaking or non-breaking | Breaking - If changing the inheritance chain
Non-breaking - If removing the [GlobalClass] attribute
Enabled by default | Yes

## Cause

A type annotated with the [GlobalClass] attribute does not derive from
GodotObject.

## Rule description

The [GlobalClass] has no effect for types that don't derive from GodotObject.
Every global class must ultimately derive from
GodotObject so it can be marshalled.

```csharp
// This type is not registered as a global class because it doesn't derive from GodotObject.
[GlobalClass]
class SomeType { }
// This type is a global class because it derives from Godot.Node
// which ultimately derives from GodotObject.
[GlobalClass]
class MyNode : Node { }
// This type is a global class because it derives from Godot.Resource
// which ultimately derives from GodotObject.
[GlobalClass]
class MyResource : Resource { }
```

## How to fix violations

To fix a violation of this rule, change the type to derive from GodotObject
or remove the [GlobalClass] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Adding the [GlobalClass] to a type
that doesn't derive from GodotObject is an easy mistake to make and this
warning helps users realize that it may result in unexpected errors.
# GD0402: The class must not be generic

 |
Rule ID | GD0402
Category | Usage
Fix is breaking or non-breaking | Breaking
Enabled by default | Yes

## Cause

A generic type is annotated with the [GlobalClass] attribute.

## Rule description

The Godot editor assumes every global class
is instantiable, but generic types can't be instantiated because the type
parameters are unbound.

```csharp
// This type is a valid global class because it's not generic.
[GlobalClass]
class SomeType : Node { }
// This type is not a valid global class because it's generic.
[GlobalClass]
class SomeGenericType { }
```

## How to fix violations

To fix a violation of this rule, change the type to remove the generic type parameters
or remove the [GlobalClass] attribute.

## When to suppress warnings

Do not suppress a warning from this rule. Adding the [GlobalClass] to a
generic type is an easy mistake to make and this warning helps users realize
that it may result in unexpected errors.
# C# API differences to GDScript

This is an (incomplete) list of API differences between C# and GDScript.

## General differences

As explained in General differences between C# and GDScript, PascalCase is used
to access Godot APIs in C# instead of the snake_case used by GDScript and
C++. Where possible, fields and getters/setters have been converted to
properties. In general, the C# Godot API strives to be as idiomatic as is
reasonably possible. See the C# style guide, which we encourage
you to also use for your own C# code.

In GDScript, the setters/getters of a property can be called directly, although
this is not encouraged. In C#, only the property is defined. For example, to
translate the GDScript code x.set_name("Friend") to C#, write
x.Name = "Friend";.

A C# IDE will provide intellisense, which is extremely useful when figuring out
renamed C# APIs. The built-in Godot script editor has no support for C#
intellisense, and it also doesn't provide many other C# development tools that
are considered essential. See Configuring an external editor.

## Global scope

Global functions and some constants had to be moved to classes, since C#
does not allow declaring them in namespaces.
Most global constants were moved to their own enums.

### Constants

In C#, only primitive types can be constant. For example, the TAU constant
is replaced by the Mathf.Tau constant, but the Vector2.RIGHT constant
is replaced by the Vector2.Right read-only property. This behaves similarly
to a constant, but can't be used in some contexts like switch statements.

Global enum constants were moved to their own enums.
For example, ERR_* constants were moved to the Error enum.

Special cases:

GDScript | C#
TYPE_* | Variant.Type enum
OP_* | Variant.Operator enum

### Math functions

Math global functions, like abs, acos, asin, atan and atan2, are
located under Mathf as Abs, Acos, Asin, Atan and Atan2.
The PI constant can be found as Mathf.Pi.

C# also provides static System.Math [https://learn.microsoft.com/en-us/dotnet/api/system.math] and System.MathF [https://learn.microsoft.com/en-us/dotnet/api/system.mathf] classes that may
contain other useful mathematical operations.

### Random functions

Random global functions, like rand_range and rand_seed, are located under GD.
Example: GD.RandRange and GD.RandSeed.

Consider using System.Random [https://learn.microsoft.com/en-us/dotnet/api/system.random] or, if you need cryptographically strong randomness,
System.Security.Cryptography.RandomNumberGenerator [https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.randomnumbergenerator].

### Other functions

Many other global functions like print and var_to_str are located under GD.
Example: GD.Print and GD.VarToStr.

Exceptions:

GDScript | C#
weakref(obj) | GodotObject.WeakRef(obj)
instance_from_id(id) | GodotObject.InstanceFromId(id)
is_instance_id_valid(id) | GodotObject.IsInstanceIdValid(id)
is_instance_valid(obj) | GodotObject.IsInstanceValid(obj)

### Tips

Sometimes it can be useful to use the using static directive. This directive allows
to access the members and nested types of a class without specifying the class name.

Example:

```csharp
using static Godot.GD;
public class Test
{
    static Test()
    {
        Print("Hello"); // Instead of GD.Print("Hello");
    }
}
```

### Full list of equivalences

List of Godot's global scope functions and their equivalent in C#:

GDScript | C#
abs | Mathf.Abs
absf | Mathf.Abs
absi | Mathf.Abs
acos | Mathf.Acos
acosh | Mathf.Acosh
angle_difference | Mathf.AngleDifference
asin | Mathf.Asin
asinh | Mathf.Asinh
atan | Mathf.Atan
atan2 | Mathf.Atan2
atanh | Mathf.Atanh
bezier_derivative | Mathf.BezierDerivative
bezier_interpolate | Mathf.BezierInterpolate
bytes_to_var | GD.BytesToVar
bytes_to_var_with_objects | GD.BytesToVarWithObjects
ceil | Mathf.Ceil
ceilf | Mathf.Ceil
ceili | Mathf.CeilToInt
clamp | Mathf.Clamp
clampf | Mathf.Clamp
clampi | Mathf.Clamp
cos | Mathf.Cos
cosh | Mathf.Cosh
cubic_interpolate | Mathf.CubicInterpolate
cubic_interpolate_angle | Mathf.CubicInterpolateAngle
cubic_interpolate_angle_in_time | Mathf.CubicInterpolateInTime
cubic_interpolate_in_time | Mathf.CubicInterpolateAngleInTime
db_to_linear | Mathf.DbToLinear
deg_to_rad | Mathf.DegToRad
ease | Mathf.Ease
error_string | Error.ToString
exp | Mathf.Exp
floor | Mathf.Floor
floorf | Mathf.Floor
floori | Mathf.FloorToInt
fmod | operator %
fposmod | Mathf.PosMod
hash | GD.Hash
instance_from_id | GodotObject.InstanceFromId
inverse_lerp | Mathf.InverseLerp
is_equal_approx | Mathf.IsEqualApprox
is_finite | Mathf.IsFinite or float.IsFinite [https://learn.microsoft.com/en-us/dotnet/api/system.single.isfinite] or double.IsFinite [https://learn.microsoft.com/en-us/dotnet/api/system.double.isfinite]
is_inf | Mathf.IsInf or float.IsInfinity [https://learn.microsoft.com/en-us/dotnet/api/system.single.isinfinity] or double.IsInfinity [https://learn.microsoft.com/en-us/dotnet/api/system.double.isinfinity]
is_instance_id_valid | GodotObject.IsInstanceIdValid
is_instance_valid | GodotObject.IsInstanceValid
is_nan | Mathf.IsNaN or float.IsNaN [https://learn.microsoft.com/en-us/dotnet/api/system.single.isnan] or double.IsNaN [https://learn.microsoft.com/en-us/dotnet/api/system.double.isnan]
is_same | operator == or object.ReferenceEquals [https://learn.microsoft.com/en-us/dotnet/api/system.object.referenceequals]
is_zero_approx | Mathf.IsZeroApprox
lerp | Mathf.Lerp
lerp_angle | Mathf.LerpAngle
lerpf | Mathf.Lerp
linear_to_db | Mathf.LinearToDb
log | Mathf.Log
max | Mathf.Max
maxf | Mathf.Max
maxi | Mathf.Max
min | Mathf.Min
minf | Mathf.Min
mini | Mathf.Min
move_toward | Mathf.MoveToward
nearest_po2 | Mathf.NearestPo2
pingpong | Mathf.PingPong
posmod | Mathf.PosMod
pow | Mathf.Pow
print | GD.Print
print_rich | GD.PrintRich
print_verbose | Use OS.IsStdoutVerbose and GD.Print
printerr | GD.PrintErr
printraw | GD.PrintRaw
prints | GD.PrintS
printt | GD.PrintT
push_error | GD.PushError
push_warning | GD.PushWarning
rad_to_deg | Mathf.RadToDeg
rand_from_seed | GD.RandFromSeed
randf | GD.Randf
randf_range | GD.RandRange
randfn | GD.Randfn
randi | GD.Randi
randi_range | GD.RandRange
randomize | GD.Randomize
remap | Mathf.Remap
rid_allocate_id | N/A
rid_from_int64 | N/A
rotate_toward | Mathf.RotateToward
round | Mathf.Round
roundf | Mathf.Round
roundi | Mathf.RoundToInt
seed | GD.Seed
sign | Mathf.Sign
signf | Mathf.Sign
signi | Mathf.Sign
sin | Mathf.Sin
sinh | Mathf.Sinh
smoothstep | Mathf.SmoothStep
snapped | Mathf.Snapped
snappedf | Mathf.Snapped
snappedi | Mathf.Snapped
sqrt | Mathf.Sqrt
step_decimals | Mathf.StepDecimals
str | Use $ string interpolation [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated]
str_to_var | GD.StrToVar
tan | Mathf.Tan
tanh | Mathf.Tanh
type_convert | Variant.As or GD.Convert
type_string | Variant.Type.ToString
typeof | Variant.VariantType
var_to_bytes | GD.VarToBytes
var_to_bytes_with_objects | GD.VarToBytesWithObjects
var_to_str | GD.VarToStr
weakref | GodotObject.WeakRef
wrap | Mathf.Wrap
wrapf | Mathf.Wrap
wrapi | Mathf.Wrap

List of GDScript utility functions and their equivalent in C#:

GDScript | C#
assert | System.Diagnostics.Debug.Assert [https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.debug.assert]
char | Use explicit conversion: (char)65
convert | GD.Convert
dict_to_inst | N/A
get_stack | System.Environment.StackTrace [https://learn.microsoft.com/en-us/dotnet/api/system.environment.stacktrace]
inst_to_dict | N/A
len | N/A
load | GD.Load
preload | N/A
print_debug | N/A
print_stack | GD.Print(System.Environment.StackTrace [https://learn.microsoft.com/en-us/dotnet/api/system.environment.stacktrace])
range | GD.Range or System.Linq.Enumerable.Range [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.range]
type_exists | ClassDB.ClassExists(type)

preload, as it works in GDScript, is not available in C#.
Use GD.Load or ResourceLoader.Load instead.

## @export annotation

Use the [Export] attribute instead of the GDScript @export annotation.
This attribute can also be provided with optional PropertyHint and hintString parameters.
Default values can be set by assigning a value.

Example:

```csharp
using Godot;
public partial class MyNode : Node
{
    [Export]
    private NodePath _nodePath;
    [Export]
    private string _name = "default";
    [Export(PropertyHint.Range, "0,100000,1000,or_greater")]
    private int _income;
    [Export(PropertyHint.File, "*.png,*.jpg")]
    private string _icon;
}
```

See also: C# exported properties.

## signal keyword

Use the [Signal] attribute to declare a signal instead of the GDScript signal keyword.
This attribute should be used on a delegate, whose name signature will be used to define the signal.
The delegate must have the EventHandler suffix, an event will be generated in the class with the same name but without the suffix, use that event's name with EmitSignal.

```csharp
[Signal]
delegate void MySignalEventHandler(string willSendAString);
```

See also: C# signals.

## @onready annotation

GDScript has the ability to defer the initialization of a member variable until the ready function
is called with @onready (cf. @onready annotation).
For example:

```gdscript
@onready var my_label = get_node("MyLabel")
```

However C# does not have this ability. To achieve the same effect you need to do this.

```csharp
private Label _myLabel;
public override void _Ready()
{
    _myLabel = GetNode("MyLabel");
}
```

## Singletons

Singletons are available as static classes rather than using the singleton pattern.
This is to make code less verbose than it would be with an Instance property.

Example:

```csharp
Input.IsActionPressed("ui_down")
```

However, in some very rare cases this is not enough. For example, you may want
to access a member from the base class GodotObject, like Connect.
For such use cases we provide a static property named Singleton that returns
the singleton instance. The type of this instance is GodotObject.

Example:

```csharp
Input.Singleton.JoyConnectionChanged += Input_JoyConnectionChanged;
```

If you are developing main screen plugins, it is essential to note that
EditorInterface is not a static class in C#, unlike in GDScript.
Therefore, you must use the singleton pattern to obtain an instance of the
EditorInterface:

GDScript | C#
EditorInterface | EditorInterface.Singleton

## String

Use System.String (string). Most of Godot's String methods have an
equivalent in System.String or are provided by the StringExtensions
class as extension methods.

Note that C# strings use UTF-16 encoding, while Godot Strings use UTF-32 encoding.

Example:

```csharp
string text = "Get up!";
string[] bigrams = text.Bigrams(); // ["Ge", "et", "t ", " u", "up", "p!"]
```

Strings are immutable in .NET, so all methods that manipulate a string don't
modify the original string and return a newly created string with the
modifications applied. To avoid creating multiple string allocations consider
using a StringBuilder [https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder].

List of Godot's String methods and their equivalent in C#:

GDScript | C#
begins_with | string.StartsWith [https://learn.microsoft.com/en-us/dotnet/api/system.string.startswith]
bigrams | StringExtensions.Bigrams
bin_to_int | StringExtensions.BinToInt
c_escape | StringExtensions.CEscape
c_unescape | StringExtensions.CUnescape
capitalize | StringExtensions.Capitalize
casecmp_to | StringExtensions.CasecmpTo or StringExtensions.CompareTo (Consider using string.Equals [https://learn.microsoft.com/en-us/dotnet/api/system.string.equals] or string.Compare [https://learn.microsoft.com/en-us/dotnet/api/system.string.compare])
chr | N/A
contains | string.Contains [https://learn.microsoft.com/en-us/dotnet/api/system.string.contains]
count | StringExtensions.Count (Consider using RegEx [https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions])
countn | StringExtensions.CountN (Consider using RegEx [https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions])
dedent | StringExtensions.Dedent
ends_with | string.EndsWith [https://learn.microsoft.com/en-us/dotnet/api/system.string.endswith]
erase | string.Remove [https://learn.microsoft.com/en-us/dotnet/api/system.string.remove] (Consider using StringBuilder [https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder] to manipulate strings)
find | StringExtensions.Find (Consider using string.IndexOf [https://learn.microsoft.com/en-us/dotnet/api/system.string.indexof] or string.IndexOfAny [https://learn.microsoft.com/en-us/dotnet/api/system.string.indexofany])
findn | StringExtensions.FindN (Consider using string.IndexOf [https://learn.microsoft.com/en-us/dotnet/api/system.string.indexof] or string.IndexOfAny [https://learn.microsoft.com/en-us/dotnet/api/system.string.indexofany])
format | Use $ string interpolation [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated]
get_base_dir | StringExtensions.GetBaseDir
get_basename | StringExtensions.GetBaseName
get_extension | StringExtensions.GetExtension
get_file | StringExtensions.GetFile
get_slice | N/A
get_slice_count | N/A
get_slicec | N/A
hash | StringExtensions.Hash (Consider using object.GetHashCode [https://learn.microsoft.com/en-us/dotnet/api/system.object.gethashcode] unless you need to guarantee the same behavior as in GDScript)
hex_decode | StringExtensions.HexDecode (Consider using System.Convert.FromHexString [https://learn.microsoft.com/en-us/dotnet/api/system.convert.fromhexstring])
hex_to_int | StringExtensions.HexToInt (Consider using int.Parse [https://learn.microsoft.com/en-us/dotnet/api/system.int32.parse] or long.Parse [https://learn.microsoft.com/en-us/dotnet/api/system.int64.parse] with System.Globalization.NumberStyles.HexNumber [https://learn.microsoft.com/en-us/dotnet/api/system.globalization.numberstyles#system-globalization-numberstyles-hexnumber])
humanize_size | N/A
indent | StringExtensions.Indent
insert | string.Insert [https://learn.microsoft.com/en-us/dotnet/api/system.string.insert] (Consider using StringBuilder [https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder] to manipulate strings)
is_absolute_path | StringExtensions.IsAbsolutePath
is_empty | string.IsNullOrEmpty [https://learn.microsoft.com/en-us/dotnet/api/system.string.isnullorempty] or string.IsNullOrWhiteSpace [https://learn.microsoft.com/en-us/dotnet/api/system.string.isnullorwhitespace]
is_relative_path | StringExtensions.IsRelativePath
is_subsequence_of | StringExtensions.IsSubsequenceOf
is_subsequence_ofn | StringExtensions.IsSubsequenceOfN
is_valid_filename | StringExtensions.IsValidFileName
is_valid_float | StringExtensions.IsValidFloat (Consider using float.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.single.tryparse] or double.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.double.tryparse])
is_valid_hex_number | StringExtensions.IsValidHexNumber
is_valid_html_color | StringExtensions.IsValidHtmlColor
is_valid_identifier | StringExtensions.IsValidIdentifier
is_valid_int | StringExtensions.IsValidInt (Consider using int.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.int32.tryparse] or long.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.int64.tryparse])
is_valid_ip_address | StringExtensions.IsValidIPAddress
join | string.Join [https://learn.microsoft.com/en-us/dotnet/api/system.string.join]
json_escape | StringExtensions.JSONEscape
left | StringExtensions.Left (Consider using string.Substring [https://learn.microsoft.com/en-us/dotnet/api/system.string.substring] or string.AsSpan [https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.asspan])
length | string.Length [https://learn.microsoft.com/en-us/dotnet/api/system.string.length]
lpad | string.PadLeft [https://learn.microsoft.com/en-us/dotnet/api/system.string.padleft]
lstrip | string.TrimStart [https://learn.microsoft.com/en-us/dotnet/api/system.string.trimstart]
match | StringExtensions.Match (Consider using RegEx [https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions])
matchn | StringExtensions.MatchN (Consider using RegEx [https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions])
md5_buffer | StringExtensions.Md5Buffer (Consider using System.Security.Cryptography.MD5.HashData [https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.md5.hashdata])
md5_text | StringExtensions.Md5Text (Consider using System.Security.Cryptography.MD5.HashData [https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.md5.hashdata] with StringExtensions.HexEncode)
naturalnocasecmp_to | N/A (Consider using string.Equals [https://learn.microsoft.com/en-us/dotnet/api/system.string.equals] or string.Compare [https://learn.microsoft.com/en-us/dotnet/api/system.string.compare])
nocasecmp_to | StringExtensions.NocasecmpTo or StringExtensions.CompareTo (Consider using string.Equals [https://learn.microsoft.com/en-us/dotnet/api/system.string.equals] or string.Compare [https://learn.microsoft.com/en-us/dotnet/api/system.string.compare])
num | float.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.single.tostring] or double.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.double.tostring]
num_int64 | int.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.int32.tostring] or long.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.int64.tostring]
num_scientific | float.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.single.tostring] or double.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.double.tostring]
num_uint64 | uint.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.uint32.tostring] or ulong.ToString [https://learn.microsoft.com/en-us/dotnet/api/system.uint64.tostring]
pad_decimals | StringExtensions.PadDecimals
pad_zeros | StringExtensions.PadZeros
path_join | StringExtensions.PathJoin
repeat | Use string constructor [https://learn.microsoft.com/en-us/dotnet/api/system.string.-ctor] or a StringBuilder [https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder]
replace | string.Replace [https://learn.microsoft.com/en-us/dotnet/api/system.string.replace] or RegEx [https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions]
replacen | StringExtensions.ReplaceN (Consider using string.Replace [https://learn.microsoft.com/en-us/dotnet/api/system.string.replace] or RegEx [https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions])
reverse | N/A
rfind | StringExtensions.RFind (Consider using string.LastIndexOf [https://learn.microsoft.com/en-us/dotnet/api/system.string.lastindexof] or string.LastIndexOfAny [https://learn.microsoft.com/en-us/dotnet/api/system.string.lastindexofany])
rfindn | StringExtensions.RFindN (Consider using string.LastIndexOf [https://learn.microsoft.com/en-us/dotnet/api/system.string.lastindexof] or string.LastIndexOfAny [https://learn.microsoft.com/en-us/dotnet/api/system.string.lastindexofany])
right | StringExtensions.Right (Consider using string.Substring [https://learn.microsoft.com/en-us/dotnet/api/system.string.substring] or string.AsSpan [https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.asspan])
rpad | string.PadRight [https://learn.microsoft.com/en-us/dotnet/api/system.string.padright]
rsplit | N/A
rstrip | string.TrimEnd [https://learn.microsoft.com/en-us/dotnet/api/system.string.trimend]
sha1_buffer | StringExtensions.Sha1Buffer (Consider using System.Security.Cryptography.SHA1.HashData [https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.sha1.hashdata])
sha1_text | StringExtensions.Sha1Text (Consider using System.Security.Cryptography.SHA1.HashData [https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.sha1.hashdata] with StringExtensions.HexEncode)
sha256_buffer | StringExtensions.Sha256Buffer (Consider using System.Security.Cryptography.SHA256.HashData [https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.sha256.hashdata])
sha256_text | StringExtensions.Sha256Text (Consider using System.Security.Cryptography.SHA256.HashData [https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.sha256.hashdata] with StringExtensions.HexEncode)
similarity | StringExtensions.Similarity
simplify_path | StringExtensions.SimplifyPath
split | StringExtensions.Split (Consider using string.Split [https://learn.microsoft.com/en-us/dotnet/api/system.string.split])
split_floats | StringExtensions.SplitFloat
strip_edges | StringExtensions.StripEdges (Consider using string.Trim [https://learn.microsoft.com/en-us/dotnet/api/system.string.trim], string.TrimStart [https://learn.microsoft.com/en-us/dotnet/api/system.string.trimstart] or string.TrimEnd [https://learn.microsoft.com/en-us/dotnet/api/system.string.trimend])
strip_escapes | StringExtensions.StripEscapes
substr | StringExtensions.Substr (Consider using string.Substring [https://learn.microsoft.com/en-us/dotnet/api/system.string.substring] or string.AsSpan [https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.asspan])
to_ascii_buffer | StringExtensions.ToAsciiBuffer (Consider using System.Text.Encoding.ASCII.GetBytes [https://learn.microsoft.com/en-us/dotnet/api/system.text.asciiencoding.getbytes])
to_camel_case | StringExtensions.ToCamelCase
to_float | StringExtensions.ToFloat (Consider using float.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.single.tryparse] or double.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.double.tryparse])
to_int | StringExtensions.ToInt (Consider using int.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.int32.tryparse] or long.TryParse [https://learn.microsoft.com/en-us/dotnet/api/system.int64.tryparse])
to_lower | string.ToLower [https://learn.microsoft.com/en-us/dotnet/api/system.string.tolower]
to_pascal_case | StringExtensions.ToPascalCase
to_snake_case | StringExtensions.ToSnakeCase
to_upper | string.ToUpper [https://learn.microsoft.com/en-us/dotnet/api/system.string.toupper]
to_utf16_buffer | StringExtensions.ToUtf16Buffer (Consider using System.Text.Encoding.UTF16.GetBytes [https://learn.microsoft.com/en-us/dotnet/api/system.text.unicodeencoding.getbytes])
to_utf32_buffer | StringExtensions.ToUtf32Buffer (Consider using System.Text.Encoding.UTF32.GetBytes [https://learn.microsoft.com/en-us/dotnet/api/system.text.utf32encoding.getbytes])
to_utf8_buffer | StringExtensions.ToUtf8Buffer (Consider using System.Text.Encoding.UTF8.GetBytes [https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.getbytes])
to_wchar_buffer | StringExtensions.ToUtf16Buffer in Windows and StringExtensions.ToUtf32Buffer in other platforms
trim_prefix | StringExtensions.TrimPrefix
trim_suffix | StringExtensions.TrimSuffix
unicode_at | string[int] [https://learn.microsoft.com/en-us/dotnet/api/system.string.chars] indexer
uri_decode | StringExtensions.URIDecode (Consider using System.Uri.UnescapeDataString [https://learn.microsoft.com/en-us/dotnet/api/system.uri.unescapedatastring])
uri_encode | StringExtensions.URIEncode (Consider using System.Uri.EscapeDataString [https://learn.microsoft.com/en-us/dotnet/api/system.uri.escapedatastring])
validate_node_name | StringExtensions.ValidateNodeName
xml_escape | StringExtensions.XMLEscape
xml_unescape | StringExtensions.XMLUnescape

List of Godot's PackedByteArray methods that create a String and their C# equivalent:

GDScript | C#
get_string_from_ascii | StringExtensions.GetStringFromAscii (Consider using System.Text.Encoding.ASCII.GetString [https://learn.microsoft.com/en-us/dotnet/api/system.text.asciiencoding.getstring])
get_string_from_utf16 | StringExtensions.GetStringFromUtf16 (Consider using System.Text.Encoding.UTF16.GetString [https://learn.microsoft.com/en-us/dotnet/api/system.text.unicodeencoding.getstring])
get_string_from_utf32 | StringExtensions.GetStringFromUtf32 (Consider using System.Text.Encoding.UTF32.GetString [https://learn.microsoft.com/en-us/dotnet/api/system.text.utf32encoding.getstring])
get_string_from_utf8 | StringExtensions.GetStringFromUtf8 (Consider using System.Text.Encoding.UTF8.GetString [https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.getstring])
hex_encode | StringExtensions.HexEncode (Consider using System.Convert.ToHexString [https://learn.microsoft.com/en-us/dotnet/api/system.convert.tohexstring])

Note

.NET provides path utility methods under the
System.IO.Path [https://learn.microsoft.com/en-us/dotnet/api/system.io.path]
class. They can only be used with native OS paths, not Godot paths
(paths that start with res:// or user://).
See File paths in Godot projects.

## NodePath

The following method was converted to a property with a different name:

GDScript | C#
is_empty() | IsEmpty

## Signal

The following methods were converted to properties with their respective names changed:

GDScript | C#
get_name() | Name
get_object() | Owner

The Signal type implements the awaitable pattern which means it can be used with
the await keyword. See await keyword.

Instead of using the Signal type, the recommended way to use Godot signals in C# is
to use the generated C# events. See C# signals.

## Callable

The following methods were converted to properties with their respective names changed:

GDScript | C#
get_object() | Target
get_method() | Method

Currently C# supports Callable if one of the following holds:

- Callable was created using the C# Callable type.
- Callable is a basic version of the engine's Callable. Custom Callables
are unsupported. A Callable is custom when any of the following holds:

Callable has bound information (Callables created with bind/unbind are unsupported).
Callable was created from other languages through the GDExtension API.
  - Callable has bound information (Callables created with bind/unbind are unsupported).
  - Callable was created from other languages through the GDExtension API.

Some methods such as bind and unbind are not implemented, use lambdas instead:

```csharp
string name = "John Doe";
Callable callable = Callable.From(() => SayHello(name));
void SayHello(string name)
{
    GD.Print($"Hello {name}");
}
```

The lambda captures the name variable so it can be bound to the SayHello method.

## RID

This type is named Rid in C# to follow the .NET naming convention.

The following methods were converted to properties with their respective names changed:

GDScript | C#
get_id() | Id
is_valid() | IsValid

## Basis

Structs cannot have parameterless constructors in C#. Therefore, new Basis()
initializes all primitive members to their default value. Use Basis.Identity
for the equivalent of Basis() in GDScript and C++.

The following method was converted to a property with a different name:

GDScript | C#
get_scale() | Scale

## Transform2D

Structs cannot have parameterless constructors in C#. Therefore, new Transform2D()
initializes all primitive members to their default value.
Please use Transform2D.Identity for the equivalent of Transform2D() in GDScript and C++.

The following methods were converted to properties with their respective names changed:

GDScript | C#
get_rotation() | Rotation
get_scale() | Scale
get_skew() | Skew

## Transform3D

Structs cannot have parameterless constructors in C#. Therefore, new Transform3D()
initializes all primitive members to their default value.
Please use Transform3D.Identity for the equivalent of Transform3D() in GDScript and C++.

The following methods were converted to properties with their respective names changed:

GDScript | C#
get_rotation() | Rotation
get_scale() | Scale

## Rect2

The following field was converted to a property with a slightly different name:

GDScript | C#
end | End

The following method was converted to a property with a different name:

GDScript | C#
get_area() | Area

## Rect2i

This type is named Rect2I in C# to follow the .NET naming convention.

The following field was converted to a property with a slightly different name:

GDScript | C#
end | End

The following method was converted to a property with a different name:

GDScript | C#
get_area() | Area

## AABB

This type is named Aabb in C# to follow the .NET naming convention.

The following method was converted to a property with a different name:

GDScript | C#
get_volume() | Volume

## Quaternion

Structs cannot have parameterless constructors in C#. Therefore, new Quaternion()
initializes all primitive members to their default value.
Please use Quaternion.Identity for the equivalent of Quaternion() in GDScript and C++.

## Projection

Structs cannot have parameterless constructors in C#. Therefore, new Projection()
initializes all primitive members to their default value.
Please use Projection.Identity for the equivalent of Projection() in GDScript and C++.

## Color

Structs cannot have parameterless constructors in C#. Therefore, new Color()
initializes all primitive members to their default value (which represents the transparent black color).
Please use Colors.Black for the equivalent of Color() in GDScript and C++.

The global Color8 method to construct a Color from bytes is available as a static method
in the Color type.

The Color constants are available in the Colors static class as readonly properties.

The following method was converted to a property with a different name:

GDScript | C#
get_luminance() | Luminance

The following method was converted to a method with a different name:

GDScript | C#
html(String) | FromHtml(ReadOnlySpan)

The following methods are available as constructors:

GDScript | C#
hex(int) | Color(uint)
hex64(int) | Color(ulong)

## Array

The equivalent of packed arrays are System.Array.

See also PackedArray in C#.

Use Godot.Collections.Array for an untyped Variant array.
Godot.Collections.Array is a type-safe wrapper around Godot.Collections.Array.

See also Array in C#.

## Dictionary

Use Godot.Collections.Dictionary for an untyped Variant dictionary.
Godot.Collections.Dictionary is a type-safe wrapper around Godot.Collections.Dictionary.

See also Dictionary in C#.

## Variant

Godot.Variant is used to represent Godot's native Variant type.
Any Variant-compatible type can be converted from/to it.

See also: C# Variant.

## Communicating with other scripting languages

This is explained extensively in Cross-language scripting.

## await keyword

Something similar to GDScript's await keyword can be achieved with C#'s
await keyword [https://docs.microsoft.com/en-US/dotnet/csharp/language-reference/keywords/await].

The await keyword in C# can be used with any awaitable expression. It's commonly
used with operands of the types Task [https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task], Task [https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1], ValueTask [https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask], or ValueTask [https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1].

An expression t is awaitable if one of the following holds:

- t is of compile-time type dynamic.
- t has an accessible instance or extension method called GetAwaiter with no
parameters and no type parameters, and a return type A for which all of the
following hold:

A implements the interface System.Runtime.CompilerServices.INotifyCompletion.
A has an accessible, readable instance property IsCompleted of type bool.
A has an accessible instance method GetResult with no parameters and no type
parameters.
  - A implements the interface System.Runtime.CompilerServices.INotifyCompletion.
  - A has an accessible, readable instance property IsCompleted of type bool.
  - A has an accessible instance method GetResult with no parameters and no type
parameters.

An equivalent of awaiting a signal in GDScript can be achieved with the await keyword and
GodotObject.ToSignal.

Example:

```csharp
public async Task SomeFunction()
{
    await ToSignal(timer, Timer.SignalName.Timeout);
    GD.Print("After timeout");
}
```
# C# collections

The .NET base class library contains multiple collection types that can be
used to store and manipulate data. Godot also provide some collection types
that are tightly integrated with the rest of the engine.

## Choose a collection

The main difference between the .NET collections [https://learn.microsoft.com/en-us/dotnet/standard/collections/]
and the Godot collections is that the .NET collections are implemented in C# while
the Godot collections are implemented in C++ and the Godot C# API is a wrapper over it,
this is an important distinction since it means every operation on a Godot collection
requires marshaling which can be expensive especially inside a loop.

Due to the performance implications, using Godot collections is only recommended
when absolutely necessary (such as interacting with the Godot API). Godot only
understands its own collection types, so it's required to use them when talking
to the engine.

If you have a collection of elements that don't need to be passed to a Godot API,
using a .NET collection would be more performant.

Tip

It's also possible to convert between .NET collections and Godot collections.
The Godot collections contain constructors from generic .NET collection interfaces
that copy their elements, and the Godot collections can be used with the
LINQ [https://learn.microsoft.com/en-us/dotnet/standard/linq]
ToList, ToArray and ToDictionary methods. But keep in mind this conversion
requires marshaling every element in the collection and copies it to a new collection
so it can be expensive.

Despite this, the Godot collections are optimized to try and avoid unnecessary
marshaling, so methods like Sort or Reverse are implemented with a single
interop call and don't need to marshal every element. Keep an eye out for generic APIs
that take collection interfaces like LINQ [https://learn.microsoft.com/en-us/dotnet/standard/linq]
because every method requires iterating the collection and, therefore, marshaling
every element. Prefer using the instance methods of the Godot collections when possible.

To choose which collection type to use for each situation, consider the following questions:

- Does your collection need to interact with the Godot engine?
(e.g.: the type of an exported property, calling a Godot method).

If yes, since Godot only supports Variant-compatible types,
use a Godot collection.
If not, consider choosing an appropriate .NET collection [https://learn.microsoft.com/en-us/dotnet/standard/collections/selecting-a-collection-class].
- Do you need a Godot collection that represents a list or sequential set of data?

Godot arrays are similar to the C# collection List.
Godot packed arrays are more memory-efficient arrays,
in C# use one of the supported System.Array types.
- Do you need a Godot collection that maps a set of keys to a set of values?

Godot dictionaries store pairs of keys and values
and allow easy access to the values by their associated key.

## Godot collections

### PackedArray

Godot packed arrays are implemented as an array of a specific type, allowing it to be
more tightly packed as each element has the size of the specific type, not Variant.

In C#, packed arrays are replaced by System.Array:

GDScript | C#
PackedByteArray | byte[]
PackedInt32Array | int[]
PackedInt64Array | long[]
PackedFloat32Array | float[]
PackedFloat64Array | double[]
PackedStringArray | string[]
PackedVector2Array | Vector2[]
PackedVector3Array | Vector3[]
PackedVector4Array | Vector4[]
PackedColorArray | Color[]

Other C# arrays are not supported by the Godot C# API since a packed array equivalent
does not exist. See the list of Variant-compatible types.

### Array

Godot arrays are implemented as an array of Variant and can contain several elements
of any type. In C#, the equivalent type is Godot.Collections.Array.

The generic Godot.Collections.Array type allows restricting the element type to
a Variant-compatible type.

An untyped Godot.Collections.Array can be converted to a typed array using the
Godot.Collections.Array(Godot.Collections.Array) constructor.

Note

Despite the name, Godot arrays are more similar to the C# collection
List than System.Array. Their size is not fixed and can grow
or shrink as elements are added/removed from the collection.

List of Godot's Array methods and their equivalent in C#:

GDScript | C#
all | System.Linq.Enumerable.All [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.all]
any | System.Linq.Enumerable.Any [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.any]
append | Add
append_array | AddRange
assign | Clear and AddRange
back | Array[^1] or System.Linq.Enumerable.Last [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.last] or System.Linq.Enumerable.LastOrDefault [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.lastordefault]
bsearch | BinarySearch
bsearch_custom | N/A
clear | Clear
count | System.Linq.Enumerable.Count [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.count]
duplicate | Duplicate
erase | Remove
fill | Fill
filter | Use System.Linq.Enumerable.Where [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.where]
find | IndexOf
front | Array[0] or System.Linq.Enumerable.First [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.first] or System.Linq.Enumerable.FirstOrDefault [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.firstordefault]
get_typed_builtin | N/A
get_typed_class_name | N/A
get_typed_script | N/A
has | Contains
hash | GD.Hash
insert | Insert
is_empty | Use Count == 0
is_read_only | IsReadOnly
is_same_typed | N/A
is_typed | N/A
make_read_only | MakeReadOnly
map | System.Linq.Enumerable.Select [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.select]
max | Max
min | Min
pick_random | PickRandom (Consider using System.Random [https://learn.microsoft.com/en-us/dotnet/api/system.random])
pop_at | Array[i] with RemoveAt(i)
pop_back | Array[^1] with RemoveAt(Count - 1)
pop_front | Array[0] with RemoveAt(0)
push_back | Insert(Count, item)
push_front | Insert(0, item)
reduce | System.Linq.Enumerable.Aggregate [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.aggregate]
remove_at | RemoveAt
resize | Resize
reverse | Reverse
rfind | LastIndexOf
shuffle | Shuffle
size | Count
slice | Slice
sort | Sort
sort_custom | System.Linq.Enumerable.OrderBy [https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.orderby]
operator != | !RecursiveEqual
operator + | operator +
operator < | N/A
operator <= | N/A
operator == | RecursiveEqual
operator > | N/A
operator >= | N/A
operator [] | Array[int] indexer

### Dictionary

Godot dictionaries are implemented as a dictionary with Variant keys and values.
In C#, the equivalent type is Godot.Collections.Dictionary.

The generic Godot.Collections.Dictionary type allows restricting the key
and value types to a Variant-compatible type.

An untyped Godot.Collections.Dictionary can be converted to a typed dictionary using the
Godot.Collections.Dictionary(Godot.Collections.Dictionary) constructor.

Tip

If you need a dictionary where the key is typed but not the value, use
Variant as the TValue generic parameter of the typed dictionary.

```csharp
// The keys must be string, but the values can be any Variant-compatible type.
var dictionary = new Godot.Collections.Dictionary();
```

List of Godot's Dictionary methods and their equivalent in C#:

GDScript | C#
clear | Clear
duplicate | Duplicate
erase | Remove
find_key | N/A
get | Dictionary[Variant] indexer or TryGetValue
has | ContainsKey
has_all | N/A
hash | GD.Hash
is_empty | Use Count == 0
is_read_only | IsReadOnly
keys | Keys
make_read_only | MakeReadOnly
merge | Merge
size | Count
values | Values
operator != | !RecursiveEqual
operator == | RecursiveEqual
operator [] | Dictionary[Variant] indexer, Add or TryGetValue
# C# Variant

For a detailed explanation of Variant in general, see the Variant documentation page.

Godot.Variant is used to represent Godot's native Variant type. Any
Variant-compatible type can be converted from/to it.
We recommend avoiding Godot.Variant unless it is necessary to interact with untyped engine APIs.
Take advantage of C#'s type safety when possible.

Converting from a Variant-compatible C# type to Godot.Variant can be done using implicit
conversions. There are also CreateFrom method overloads and the generic Variant.From
methods. Only the syntax is different: the behavior is the same.

```csharp
int x = 42;
Variant numberVariant = x;
Variant helloVariant = "Hello, World!";
Variant numberVariant2 = Variant.CreateFrom(x);
Variant numberVariant3 = Variant.From(x);
```

Implicit conversions to Godot.Variant make passing variants as method arguments very convenient.
For example, the third argument of tween_property
specifying the final color of the tween is a Godot.Variant.

```csharp
Tween tween = CreateTween();
tween.TweenProperty(GetNode("Sprite"), "modulate", Colors.Red, 1.0f);
```

Converting from Godot.Variant to a C# type can be done using explicit conversions. There are
also Variant.As{TYPE} methods and the generic Variant.As method. All of these behave the
same.

```csharp
int number = (int)numberVariant;
string hello = (string)helloVariant;
int number2 = numberVariant.As();
int number3 = numberVariant.AsInt32();
```

Note

The Variant.As{TYPE} methods are typically named after C# types (Int32), not C# keywords
(int).

If the Variant type doesn't match the conversion target type, the consequences vary depending on the
source and target values.

- The conversion may examine the value and return a similar but potentially unexpected value of the
target type. For example, the string "42a" may be converted to the integer 42.
- The default value of the target type may be returned.
- An empty array may be returned.
- An exception may be thrown.

Converting to the correct type avoids complicated behavior and should be preferred.

The Variant.Obj property returns a C# object with the correct value for any variant. This
may be useful when the type of Variant is completely unknown. However, when possible, prefer more
specific conversions. Variant.Obj evaluates a switch on Variant.VariantType and it may
not be necessary. Also, if the result is a value type, it is boxed.

For example, if the potential for Variant.As() to throw an invalid cast exception isn't
acceptable, consider using a Variant.As() is MyNode n type pattern instead.

Note

Since the Variant type in C# is a struct, it can't be null. To create a "null"
Variant, use the default keyword or the Godot.Variant parameterless constructor.

## Variant-compatible types

A Variant-compatible type can be converted to and from a Godot.Variant.
These C# types are Variant-compatible:

- All the built-in value types [https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/built-in-types-table],
except decimal, nint and nuint.
- string.
- Classes derived from GodotObject.
- Collections types defined in the Godot.Collections namespace.

Full list of Variant types and their equivalent C# type:

Variant.Type | C# Type
Nil | null (Not a type)
Bool | bool
Int | long (Godot stores 64-bit integers in Variant)
Float | double (Godot stores 64-bit floats in Variant)
String | string
Vector2 | Godot.Vector2
Vector2I | Godot.Vector2I
Rect2 | Godot.Rect2
Rect2I | Godot.Rect2I
Vector3 | Godot.Vector3
Vector3I | Godot.Vector3I
Transform2D | Godot.Transform2D
Vector4 | Godot.Vector4
Vector4I | Godot.Vector4I
Plane | Godot.Plane
Quaternion | Godot.Quaternion
Aabb | Godot.Aabb
Basis | Godot.Basis
Transform3D | Godot.Transform3D
Projection | Godot.Projection
Color | Godot.Color
StringName | Godot.StringName
NodePath | Godot.NodePath
Rid | Godot.Rid
Object | Godot.GodotObject or any derived type.
Callable | Godot.Callable
Signal | Godot.Signal
Dictionary | Godot.Collections.Dictionary
Array | Godot.Collections.Array
PackedByteArray | byte[]
PackedInt32Array | int[]
PackedInt64Array | long[]
PackedFloat32Array | float[]
PackedFloat64Array | double[]
PackedStringArray | string[]
PackedVector2Array | Godot.Vector2[]
PackedVector3Array | Godot.Vector3[]
PackedVector4Array | Godot.Vector4[]
PackedColorArray | Godot.Color[]

Warning

Godot uses 64-bit integers and floats in Variant. Smaller integer and float types
such as int, short and float are supported since they can fit in the
bigger type. Be aware that when a conversion is performed, using the wrong
type will result in potential precision loss.

Warning

Enums are supported by Godot.Variant since their underlying type is an integer
type which are all compatible. However, implicit conversions don't exist, enums must
be manually converted to their underlying integer type before they can converted to/from
Godot.Variant or use the generic Variant.As and Variant.From methods
to convert them.

```csharp
enum MyEnum { A, B, C }
Variant variant1 = (int)MyEnum.A;
MyEnum enum1 = (MyEnum)(int)variant1;
Variant variant2 = Variant.From(MyEnum.A);
MyEnum enum2 = variant2.As();
```

## Using Variant in a generic context

When using generics, you may be interested in restricting the generic T type to be
only one of the Variant-compatible types. This can be achieved using the [MustBeVariant]
attribute.

```csharp
public void MethodThatOnlySupportsVariants<[MustBeVariant] T>(T onlyVariant)
{
    // Do something with the Variant-compatible value.
}
```

Combined with the generic Variant.From allows you to obtain an instance of Godot.Variant
from an instance of a generic T type. Then it can be used in any API that only supports the
Godot.Variant struct.

```csharp
public void Method1<[MustBeVariant] T>(T variantCompatible)
{
    Variant variant = Variant.From(variantCompatible);
    Method2(variant);
}
public void Method2(Variant variant)
{
    // Do something with variant.
}
```

In order to invoke a method with a generic parameter annotated with the [MustBeVariant]
attribute, the value must be a Variant-compatible type or a generic T type annotated
with the [MustBeVariant] attribute as well.

```csharp
public class ObjectDerivedClass : GodotObject { }
public class NonObjectDerivedClass { }
public void Main<[MustBeVariant] T1, T2>(T1 someGeneric1, T2 someGeneric2)
{
    MyMethod(42); // Works because `int` is a Variant-compatible type.
    MyMethod(new ObjectDerivedClass()); // Works because any type that derives from `GodotObject` is a Variant-compatible type.
    MyMethod(new NonObjectDerivedClass()); // Does NOT work because the type is not Variant-compatible.
    MyMethod(someGeneric1); // Works because `T1` is annotated with the `[MustBeVariant]` attribute.
    MyMethod(someGeneric2); // Does NOT work because `T2` is NOT annotated with the `[MustBeVariant]` attribute.
}
public void MyMethod<[MustBeVariant] T>(T variant)
{
    // Do something with variant.
}
```
# C# signals

For a detailed explanation of signals in general, see the Using signals section in the step
by step tutorial.

Signals are implemented using C# events, the idiomatic way to represent
the observer pattern in C#. This is the
recommended way to use signals in C# and the focus of this page.

In some cases it's necessary to use the older
Connect() and
Disconnect() APIs.
See Using Connect and Disconnect for more details.

If you encounter a System.ObjectDisposedException while handling a signal,
you might be missing a signal disconnection. See
Disconnecting automatically when the receiver is freed for more details.

## Signals as C# events

To provide more type-safety, Godot signals are also all available through events [https://learn.microsoft.com/en-us/dotnet/csharp/events-overview].
You can handle these events, as any other event, with the += and -= operators.

```csharp
Timer myTimer = GetNode("Timer");
myTimer.Timeout += () => GD.Print("Timeout!");
```

In addition, you can always access signal names associated with a node type through its nested
SignalName class. This is useful when, for example, you want to await on a signal (see await keyword).

```csharp
await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
```

## Custom signals as C# events

To declare a custom event in your C# script, use the [Signal] attribute on a public delegate type.
Note that the name of this delegate needs to end with EventHandler.

```csharp
[Signal]
public delegate void MySignalEventHandler();
[Signal]
public delegate void MySignalWithArgumentEventHandler(string myString);
```

Once this is done, Godot will create the appropriate events automatically behind the scenes. You
can then use said events as you'd do for any other Godot signal. Note that events are named using
your delegate's name minus the final EventHandler part.

```csharp
public override void _Ready()
{
    MySignal += () => GD.Print("Hello!");
    MySignalWithArgument += SayHelloTo;
}
private void SayHelloTo(string name)
{
    GD.Print($"Hello {name}!");
}
```

Warning

If you want to connect to these signals in the editor, you will need to (re)build the project
to see them appear.

You can click the Build button in the upper-right corner of the editor to do so.

## Signal emission

To emit signals, use the EmitSignal method. Note that, as for signals defined by the engine,
your custom signal names are listed under the nested SignalName class.

```csharp
public void MyMethodEmittingSignals()
{
    EmitSignal(SignalName.MySignal);
    EmitSignal(SignalName.MySignalWithArgument, "World");
}
```

In contrast with other C# events, you cannot use Invoke to raise events tied to Godot signals.

Signals support arguments of any Variant-compatible type.

Consequently, any Node or RefCounted will be compatible automatically, but custom data objects will need
to inherit from GodotObject or one of its subclasses.

```csharp
using Godot;
public partial class DataObject : GodotObject
{
    public string MyFirstString { get; set; }
    public string MySecondString { get; set; }
}
```

## Bound values

Sometimes you'll want to bind values to a signal when the connection is established, rather than
(or in addition to) when the signal is emitted. To do so, you can use an anonymous function like in
the following example.

Here, the Button.Pressed signal does not take any argument. But we
want to use the same ModifyValue for both the "plus" and "minus" buttons. So we bind the
modifier value at the time we're connecting the signals.

```csharp
public int Value { get; private set; } = 1;
public override void _Ready()
{
    Button plusButton = GetNode("PlusButton");
    plusButton.Pressed += () => ModifyValue(1);
    Button minusButton = GetNode("MinusButton");
    minusButton.Pressed += () => ModifyValue(-1);
}
private void ModifyValue(int modifier)
{
    Value += modifier;
}
```

## Signal creation at runtime

Finally, you can create custom signals directly while your game is running. Use the AddUserSignal
method for that. Be aware that it should be executed before any use of said signals (either
connecting to them or emitting them). Also, note that signals created this way won't be visible through the
SignalName nested class.

```csharp
public override void _Ready()
{
    AddUserSignal("MyCustomSignal");
    EmitSignal("MyCustomSignal");
}
```

## Using Connect and Disconnect

In general, it isn't recommended to use
Connect() and
Disconnect(). These APIs don't provide as
much type safety as the events. However, they're necessary for
connecting to signals defined by GDScript
and passing ConnectFlags.

In the following example, pressing the button for the first time prints
Greetings!. OneShot disconnects the signal, so pressing the button again
does nothing.

```csharp
public override void _Ready()
{
    Button button = GetNode("GreetButton");
    button.Connect(Button.SignalName.Pressed, Callable.From(OnButtonPressed), (uint)GodotObject.ConnectFlags.OneShot);
}
public void OnButtonPressed()
{
    GD.Print("Greetings!");
}
```

## Disconnecting automatically when the receiver is freed

Normally, when any GodotObject is freed (such as any Node), Godot
automatically disconnects all connections associated with that object. This
happens for both signal emitters and signal receivers.

For example, a node with this code will print "Hello!" when the button is
pressed, then free itself. Freeing the node disconnects the signal, so pressing
the button again doesn't do anything:

```csharp
public override void _Ready()
{
    Button myButton = GetNode("../MyButton");
    myButton.Pressed += SayHello;
}
private void SayHello()
{
    GD.Print("Hello!");
    Free();
}
```

When a signal receiver is freed while the signal emitter is still alive, in some
cases automatic disconnection won't happen:

- The signal is connected to a lambda expression that captures a variable.
- The signal is a custom signal.

The following sections explain these cases in more detail and include
suggestions for how to disconnect manually.

Note

Automatic disconnection is totally reliable if a signal emitter is freed
before any of its receivers are freed. With a project style that prefers
this pattern, the above limits may not be a concern.

### No automatic disconnection: a lambda expression that captures a variable

If you connect to a lambda expression that captures variables, Godot can't tell
that the lambda is associated with the instance that created it. This causes
this example to have potentially unexpected behavior:

```csharp
Timer myTimer = GetNode("../Timer");
int x = 0;
myTimer.Timeout += () =>
{
    x++; // This lambda expression captures x.
    GD.Print($"Tick {x} my name is {Name}");
    if (x == 3)
    {
        GD.Print("Time's up!");
        Free();
    }
};
```

```
Tick 1, my name is ExampleNode
Tick 2, my name is ExampleNode
Tick 3, my name is ExampleNode
Time's up!
[...] System.ObjectDisposedException: Cannot access a disposed object.
```

On tick 4, the lambda expression tries to access the Name property of the
node, but the node has already been freed. This causes the exception.

To disconnect, keep a reference to the delegate created by the lambda expression
and pass that to -=. For example, this node connects and disconnects using
the _EnterTree and _ExitTree lifecycle methods:

```csharp
[Export]
public Timer MyTimer { get; set; }
private Action _tick;
public override void _EnterTree()
{
    int x = 0;
    _tick = () =>
    {
        x++;
        GD.Print($"Tick {x} my name is {Name}");
        if (x == 3)
        {
            GD.Print("Time's up!");
            Free();
        }
    };
    MyTimer.Timeout += _tick;
}
public override void _ExitTree()
{
    MyTimer.Timeout -= _tick;
}
```

In this example, Free causes the node to leave the tree, which calls
_ExitTree. _ExitTree disconnects the signal, so _tick is never
called again.

The lifecycle methods to use depend on what the node does. Another option is to
connect to signals in _Ready and disconnect in Dispose.

Note

Godot uses Delegate.Target [https://learn.microsoft.com/en-us/dotnet/api/system.delegate.target]
to determine what instance a delegate is associated with. When a lambda
expression doesn't capture a variable, the generated delegate's Target
is the instance that created the delegate. When a variable is captured, the
Target instead points at a generated type that stores the captured
variable. This is what breaks the association. If you want to see if a
delegate will be automatically cleaned up, try checking its Target.

Callable.From doesn't affect the Delegate.Target, so connecting a
lambda that captures variables using Connect doesn't work any better
than +=.

### No automatic disconnection: a custom signal

Connecting to a custom signal using += doesn't disconnect automatically when
the receiving node is freed.

To disconnect, use -= at an appropriate time. For example:

```csharp
[Export]
public MyClass Target { get; set; }
public override void _EnterTree()
{
    Target.MySignal += OnMySignal;
}
public override void _ExitTree()
{
    Target.MySignal -= OnMySignal;
}
```

Another solution is to use Connect, which does disconnect automatically with
custom signals:

```csharp
[Export]
public MyClass Target { get; set; }
public override void _EnterTree()
{
    Target.Connect(MyClass.SignalName.MySignal, Callable.From(OnMySignal));
}
```
# C# exported properties

In Godot, class members can be exported. This means their value gets saved along
with the resource (such as the scene) they're
attached to. They will also be available for editing in the property editor.
Exporting is done by using the [Export] attribute.

```csharp
using Godot;
public partial class ExportExample : Node3D
{
    [Export]
    public int Number { get; set; } = 5;
}
```

In that example the value 5 will be saved, and after building the current project
it will be visible in the property editor.

One of the fundamental benefits of exporting member variables is to have
them visible and editable in the editor. This way, artists and game designers
can modify values that later influence how the program runs. For this, a
special export syntax is provided.

Exporting can only be done with Variant-compatible types.

Note

Exporting properties can also be done in GDScript, for information on that
see GDScript exported properties.

## Basic use

Exporting works with fields and properties. They can have any access modifier.

```csharp
[Export]
private int _number;
[Export]
public int Number { get; set; }
```

Exported members can specify a default value; otherwise, the default value of the type [https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/default-values] is used instead.

An int like Number defaults to 0. Text defaults to null because
string is a reference type.

```csharp
[Export]
public int Number { get; set; }
[Export]
public string Text { get; set; }
```

Default values can be specified for fields and properties.

```csharp
[Export]
private string _greeting = "Hello World";
[Export]
public string Greeting { get; set; } = "Hello World";
```

Properties with a backing field use the default value of the backing field.

```csharp
private int _number = 2;
[Export]
public int NumberWithBackingField
{
    get => _number;
    set => _number = value;
}
```

Note

A property's get is not actually executed to determine the default
value. Instead, Godot analyzes the C# source code. This works fine for most
cases, such as the examples on this page. However, some properties are too
complex for the analyzer to understand.

For example, the following property attempts to use math to display the
default value as 5 in the property editor, but it doesn't work:

```csharp
[Export]
public int NumberWithBackingField
{
    get => _number + 3;
    set => _number = value - 3;
}
private int _number = 2;
```

The analyzer doesn't understand this code and falls back to the default
value for int, 0. However, when running the scene or inspecting a
node with an attached tool script, _number will be 2, and
NumberWithBackingField will return 5. This difference may cause
confusing behavior. To avoid this, don't use complex properties. Alternatively,
if the default value can be explicitly specified, it can be overridden with the
_PropertyCanRevert() and
_PropertyGetRevert() methods.

Any type of Resource or Node can be exported. The property editor shows
a user-friendly assignment dialog for these types. This can be used instead of
GD.Load and GetNode. See Nodes and Resources.

```csharp
[Export]
public PackedScene PackedScene { get; set; }
[Export]
public RigidBody2D RigidBody2D { get; set; }
```

## Grouping exports

It is possible to group your exported properties inside the Inspector with the [ExportGroup]
attribute. Every exported property after this attribute will be added to the group. Start a new
group or use [ExportGroup("")] to break out.

```csharp
[ExportGroup("My Properties")]
[Export]
public int Number { get; set; } = 3;
```

The second argument of the attribute can be used to only group properties with the specified prefix.

Groups cannot be nested, use [ExportSubgroup] to create subgroups within a group.

```csharp
[ExportSubgroup("Extra Properties")]
[Export]
public string Text { get; set; } = "";
[Export]
public bool Flag { get; set; } = false;
```

You can also change the name of your main category, or create additional categories in the property
list with the [ExportCategory] attribute.

```csharp
[ExportCategory("Main Category")]
[Export]
public int Number { get; set; } = 3;
[Export]
public string Text { get; set; } = "";
[ExportCategory("Extra Category")]
[Export]
public bool Flag { get; set; } = false;
```

Note

The list of properties is organized based on the class inheritance, and new categories break
that expectation. Use them carefully, especially when creating projects for public use.

## Strings as paths

Property hints can be used to export strings as paths

String as a path to a file.

```csharp
[Export(PropertyHint.File)]
public string GameFile { get; set; }
```

String as a path to a directory.

```csharp
[Export(PropertyHint.Dir)]
public string GameDirectory { get; set; }
```

String as a path to a file, custom filter provided as hint.

```csharp
[Export(PropertyHint.File, "*.txt,")]
public string GameFile { get; set; }
```

Using paths in the global filesystem is also possible,
but only in scripts in tool mode.

String as a path to a PNG file in the global filesystem.

```csharp
[Export(PropertyHint.GlobalFile, "*.png")]
public string ToolImage { get; set; }
```

String as a path to a directory in the global filesystem.

```csharp
[Export(PropertyHint.GlobalDir)]
public string ToolDir { get; set; }
```

The multiline annotation tells the editor to show a large input
field for editing over multiple lines.

```csharp
[Export(PropertyHint.MultilineText)]
public string Text { get; set; }
```

## Limiting editor input ranges

Using the range property hint allows you to limit what can be
input as a value using the editor.

Allow integer values from 0 to 20.

```csharp
[Export(PropertyHint.Range, "0,20,")]
public int Number { get; set; }
```

Allow integer values from -10 to 20.

```csharp
[Export(PropertyHint.Range, "-10,20,")]
public int Number { get; set; }
```

Allow floats from -10 to 20 and snap the value to multiples of 0.2.

```csharp
[Export(PropertyHint.Range, "-10,20,0.2")]
public float Number { get; set; }
```

If you add the hints "or_greater" and/or "or_less" you can go above
or below the limits when adjusting the value by typing it instead of using
the slider.

```csharp
[Export(PropertyHint.Range, "0,100,1,or_greater,or_less")]
public int Number { get; set; }
```

## Floats with easing hint

Display a visual representation of the ease
function when editing.

```csharp
[Export(PropertyHint.ExpEasing)]
public float TransitionSpeed { get; set; }
```

## Export with suffix hint

Display a unit hint suffix for exported variables. Works with numeric types,
such as floats or vectors:

```csharp
[Export(PropertyHint.None, "suffix:m/s\u00b2")]
public float Gravity { get; set; } = 9.8f;
[Export(PropertyHint.None, "suffix:m/s")]
public Vector3 Velocity { get; set; }
```

In the above example, \u00b2 is used to write the "squared" character
(²).

## Colors

Regular color given as red-green-blue-alpha value.

```csharp
[Export]
public Color Color { get; set; }
```

Color given as red-green-blue value (alpha will always be 1).

```csharp
[Export(PropertyHint.ColorNoAlpha)]
public Color Color { get; set; }
```

## Nodes

Nodes can also be directly exported without having to use NodePaths.

```csharp
[Export]
public Node Node { get; set; }
```

A specific type of node can also be directly exported. The list of nodes shown
after pressing "Assign" in the inspector is filtered to the specified type, and
only a correct node can be assigned.

```csharp
[Export]
public Sprite2D Sprite2D { get; set; }
```

Custom node classes can also be exported directly. The filtering behavior
depends on whether the custom class is a
global class.

Exporting NodePaths like in Godot 3.x is still possible, in case you need it:

```csharp
[Export]
public NodePath NodePath { get; set; }
public override void _Ready()
{
    var node = GetNode(NodePath);
}
```

## Resources

```csharp
[Export]
public Resource Resource { get; set; }
```

In the Inspector, you can then drag and drop a resource file
from the FileSystem dock into the variable slot.

Opening the inspector dropdown may result in an
extremely long list of possible classes to create, however.
Therefore, if you specify a type derived from Resource such as:

```csharp
[Export]
public AnimationNode AnimationNode { get; set; }
```

The drop-down menu will be limited to AnimationNode and all
its derived classes. Custom resource classes can also be used,
see C# global classes.

It must be noted that even if the script is not being run while in the
editor, the exported properties are still editable. This can be used
in conjunction with a script in "tool" mode.

## Exporting bit flags

Members whose type is an enum with the [Flags] attribute can be exported and
their values are limited to the members of the enum type.
The editor will create a widget in the Inspector, allowing to select none, one,
or multiple of the enum members. The value will be stored as an integer.

A flags enum uses powers of 2 for the values of the enum members. Members that
combine multiple flags using logical OR (|) are also possible.

```csharp
[Flags]
public enum SpellElements
{
    Fire = 1 << 1,
    Water = 1 << 2,
    Earth = 1 << 3,
    Wind = 1 << 4,
    FireAndWater = Fire | Water,
}
[Export]
public SpellElements MySpellElements { get; set; }
```

Integers used as bit flags can store multiple true/false (boolean)
values in one property. By using the Flags property hint, any of the given
flags can be set from the editor.

```csharp
[Export(PropertyHint.Flags, "Fire,Water,Earth,Wind")]
public int SpellElements { get; set; } = 0;
```

You must provide a string description for each flag. In this example, Fire
has value 1, Water has value 2, Earth has value 4 and Wind
corresponds to value 8. Usually, constants should be defined accordingly (e.g.
private const int ElementWind = 8 and so on).

You can add explicit values using a colon:

```csharp
[Export(PropertyHint.Flags, "Self:4,Allies:8,Foes:16")]
public int SpellTargets { get; set; } = 0;
```

Only power of 2 values are valid as bit flags options. The lowest allowed value
is 1, as 0 means that nothing is selected. You can also add options that are a
combination of other flags:

```csharp
[Export(PropertyHint.Flags, "Self:4,Allies:8,Self and Allies:12,Foes:16")]
public int SpellTargets { get; set; } = 0;
```

Export annotations are also provided for the physics and render layers defined in the project settings.

```csharp
[Export(PropertyHint.Layers2DPhysics)]
public uint Layers2DPhysics { get; set; }
[Export(PropertyHint.Layers2DRender)]
public uint Layers2DRender { get; set; }
[Export(PropertyHint.Layers3DPhysics)]
public uint Layers3DPhysics { get; set; }
[Export(PropertyHint.Layers3DRender)]
public uint Layers3DRender { get; set; }
```

Using bit flags requires some understanding of bitwise operations.
If in doubt, use boolean variables instead.

## Exporting enums

Members whose type is an enum can be exported and their values are limited to the members
of the enum type. The editor will create a widget in the Inspector, enumerating the
following as "Thing 1", "Thing 2", "Another Thing". The value will be stored as an integer.

```csharp
public enum MyEnum
{
    Thing1,
    Thing2,
    AnotherThing = -1,
}
[Export]
public MyEnum MyEnumCurrent { get; set; }
```

Integer and string members can also be limited to a specific list of values using the
[Export] annotation with the PropertyHint.Enum hint.
The editor will create a widget in the Inspector, enumerating the following as Warrior,
Magician, Thief. The value will be stored as an integer, corresponding to the index
of the selected option (i.e. 0, 1, or 2).

```csharp
[Export(PropertyHint.Enum, "Warrior,Magician,Thief")]
public int CharacterClass { get; set; }
```

You can add explicit values using a colon:

```csharp
[Export(PropertyHint.Enum, "Slow:30,Average:60,Very Fast:200")]
public int CharacterSpeed { get; set; }
```

If the type is string, the value will be stored as a string.

```csharp
[Export(PropertyHint.Enum, "Rebecca,Mary,Leah")]
public string CharacterName { get; set; }
```

If you want to set an initial value, you must specify it explicitly:

```csharp
[Export(PropertyHint.Enum, "Rebecca,Mary,Leah")]
public string CharacterName { get; set; } = "Rebecca";
```

## Exporting inspector buttons with [ExportToolButton]

If you want to create a clickable button in the inspector, you can use the
[ExportToolButton] attribute.  This exports a Callable property or field as
a clickable button. Since this runs in the editor, usage of the [Tool] attribute is required. When the button is
pressed, the callable is called:

```csharp
[Tool]
public partial class MyNode : Node
{
    [ExportToolButton("Click me!")]
    public Callable ClickMeButton => Callable.From(ClickMe);
    public void ClickMe()
    {
        GD.Print("Hello world!");
    }
}
```

You can also set an icon for the button with a second argument. If specified, an
icon will be fetched via GetThemeIcon(),
from the "EditorIcons" theme type.

```csharp
[ExportToolButton("Click me!", Icon = "CharacterBody2D")]
public Callable ClickMeButton => Callable.From(ClickMe);
```

## Exporting collections

As explained in the C# Variant documentation, only
certain C# arrays and the collection types defined in the Godot.Collections
namespace are Variant-compatible, therefore, only those types can be exported.

### Exporting Godot arrays

```csharp
[Export]
public Godot.Collections.Array Array { get; set; }
```

Using the generic Godot.Collections.Array allows specifying the type of the
array elements, which will be used as a hint for the editor. The Inspector will
restrict the elements to the specified type.

```csharp
[Export]
public Godot.Collections.Array Array { get; set; }
```

The default value of Godot arrays is null. A different default can be specified:

```csharp
[Export]
public Godot.Collections.Array CharacterNames { get; set; } =
[
    "Rebecca",
    "Mary",
    "Leah",
];
```

Arrays with specified types which inherit from resource can be set by
drag-and-dropping multiple files from the FileSystem dock.

```csharp
[Export]
public Godot.Collections.Array Textures { get; set; }
[Export]
public Godot.Collections.Array Scenes { get; set; }
```

### Exporting Godot dictionaries

```csharp
[Export]
public Godot.Collections.Dictionary Dictionary { get; set; }
```

Using the generic Godot.Collections.Dictionary allows specifying
the types of the key and value elements of the dictionary.

```csharp
[Export]
public Godot.Collections.Dictionary Dictionary { get; set; }
```

The default value of Godot dictionaries is null. A different default can be specified:

```csharp
[Export]
public Godot.Collections.Dictionary CharacterLives { get; set; } = new Godot.Collections.Dictionary
{
    ["Rebecca"] = 10,
    ["Mary"] = 42,
    ["Leah"] = 0,
};
```

### Exporting C# arrays

C# arrays can exported as long as the element type is a Variant-compatible type.

```csharp
[Export]
public Vector3[] Vectors { get; set; }
[Export]
public NodePath[] NodePaths { get; set; }
```

The default value of C# arrays is null. A different default can be specified:

```csharp
[Export]
public Vector3[] Vectors { get; set; } =
[
    new Vector3(1, 2, 3),
    new Vector3(3, 2, 1),
];
```

## Setting exported variables from a tool script

When changing an exported variable's value from a script in
Tool mode, the value in the inspector won't be updated
automatically. To update it, call
NotifyPropertyListChanged()
after setting the exported variable's value.

## Advanced exports

Not every type of export can be provided on the level of the language itself to
avoid unnecessary design complexity. The following describes some more or less
common exporting features which can be implemented with a low-level API.

Before reading further, you should get familiar with the way properties are
handled and how they can be customized with
_Set(),
_Get(), and
_GetPropertyList() methods as
described in Accessing data or logic from an object.

See also

For binding properties using the above methods in C++, see
Binding properties using _set/_get/_get_property_list.

Warning

The script must operate in the tool mode so the above methods
can work from within the editor.
# C# global classes

Global classes (also known as named scripts) are types registered in Godot's
editor so they can be used more conveniently.
In GDScript, this is achieved
using the class_name keyword at the top of a script. This page describes how
to achieve the same effect in C#.

- Global classes show up in the Add Node and Create Resource dialogs.
- If an exported property is a global class, the
inspector restricts assignment, allowing only instances of that global class
or any derived classes.

Global classes are registered with the [GlobalClass] attribute.

```csharp
using Godot;
[GlobalClass]
public partial class MyNode : Node
{
}
```

Warning

The file name must match the class name in case-sensitive fashion.
For example, a global class named "MyNode" must have a file name of
MyNode.cs, not myNode.cs.

The MyNode type will be registered as a global class with the same name as the type's name.

![../../../_images/globalclasses_addnode.png](../../../_images/globalclasses_addnode.png)

The Select a Node window for the MyNode exported property filters the list
of nodes in the scene to match the assignment restriction.

```csharp
public partial class Main : Node
{
    [Export]
    public MyNode MyNode { get; set; }
}
```

![../../../_images/globalclasses_exportednode.png](../../../_images/globalclasses_exportednode.png)

If a custom type isn't registered as a global class, the assignment is
restricted to the Godot type the custom type is based on. For example, inspector
assignments to an export of the type MySimpleSprite2D are restricted to
Sprite2D and derived types.

```csharp
public partial class MySimpleSprite2D : Sprite2D
{
}
```

When combined with the [GlobalClass] attribute, the [Icon] attribute
allows providing a path to an icon to show when the class is displayed in the
editor.

```csharp
using Godot;
[GlobalClass, Icon("res://Stats/StatsIcon.svg")]
public partial class Stats : Resource
{
    [Export]
    public int Strength { get; set; }
    [Export]
    public int Defense { get; set; }
    [Export]
    public int Speed { get; set; }
}
```

![../../../_images/globalclasses_createresource.png](../../../_images/globalclasses_createresource.png)

The Stats class is a custom resource registered as a global class. Exporting properties of the
type Stats will only allow instances of this resource type to be assigned, and the inspector
will let you create and load instances of this type easily.

![../../../_images/globalclasses_exportedproperty1.png](../../../_images/globalclasses_exportedproperty1.png)

![../../../_images/globalclasses_exportedproperty2.png](../../../_images/globalclasses_exportedproperty2.png)

Warning

The Godot editor will hide these custom classes with names that begin with the prefix
"Editor" in the "Create New Node" or "Create New Scene" dialog windows. The classes
are available for instantiation at runtime via their class names, but are
automatically hidden by the editor windows along with the built-in editor nodes used
by the Godot editor.
