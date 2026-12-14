# Godot Engine Core Concepts

## Engine Overview

Godot is a general-purpose 2D and 3D game engine for creating games and applications deployable to desktop, mobile, and web platforms. Console exports require additional porting work or a developer with strong programming skills.

The engine features a fully-fledged editor with integrated code editor, animation editor, tilemap editor, shader editor, debugger, profiler, and hot-reload support. External tools like Blender, VSCode, Emacs, and Visual Studio are officially supported.

### Design Philosophy

**Object-oriented design and composition:** Godot's flexible scene system and Node hierarchy embrace OOP. Scenes can be composed/aggregated (nested prefabs) and inherited. A scene functions like a class -- it can be a Weapon, Character, Item, Level, or anything else. Unlike simple prefabs, scenes support inheritance (e.g., a Magician extends Character).

**Nodes are not components:** Godot's nodes inherit from their parents up to the Node class. Sprite2D is a Node2D, a CanvasItem, and a Node, inheriting all properties from the full chain. This is different from component-based architectures.

**All-inclusive package:** Godot provides its own scripting workspace, animation editor, tilemap editor, shader editor, debugger, profiler, and hot-reload. GDScript is designed specifically for game developers with built-in types like Vectors and Colors.

**Open source:** MIT license. Fully open codebase. No strings attached to the engine or anything made with it.

**The editor is a Godot game:** The editor runs on the game engine using the same UI system. The `@tool` annotation lets any GDScript run in the editor, enabling custom plugins and level editors.

**Separate 2D and 3D engines:** The base unit for 2D scenes is pixels. You can render 2D in 3D, 3D in 2D, and overlay 2D sprites/interfaces over 3D.

---

## Nodes and Scenes

### Nodes

Nodes are the fundamental building blocks. All nodes share these characteristics:

- A name
- Editable properties
- Receive callbacks to update every frame
- Can be extended with new properties and functions
- Can be added to another node as a child

Nodes form trees. Combining different nodes produces complex behavior. Example character setup:
- `CharacterBody2D` (root, named "Player")
  - `Sprite2D`
  - `Camera2D`
  - `CollisionShape2D`

Node names end with "2D" for 2D scenes and "3D" for 3D scenes. "Spatial" nodes are now called "Node3D" in Godot 4.

### Scenes

A scene is a tree of nodes with a single root node. Scenes:

1. Always have one root node
2. Can be saved to disk as `.tscn` (text scene) files
3. Can be instantiated as many times as needed
4. Act like new node types in the editor when saved
5. Can be nested (scenes containing instances of other scenes)

The engine requires one scene as the application's **main scene** (first loaded when the game runs). The main scene path is stored in `project.godot`.

**Creating a scene:** Use the Scene dock to add a root node:
- "2D Scene" adds `Node2D`
- "3D Scene" adds `Node3D`
- "User Interface" adds `Control`
- "Other Node" lets you select any node type

**Running scenes:**
- `F6` (Cmd+R on macOS): Run current scene
- `F5` (Cmd+B on macOS): Run project (main scene)
- `F8` (Cmd+. on macOS): Quit running scene

**File paths:** The `res://` path represents the project's root directory ("resource path"). Scene save dialogs only allow saving inside the project.

### The Scene Tree

All game scenes come together in the scene tree -- a tree of scenes (which are themselves trees of nodes).

---

## Creating Instances

Instancing is reproducing an object from a blueprint (a packed scene saved as `.tscn`). Key concepts:

- Scenes are saved as **Packed Scenes** (`.tscn` files)
- Each instance starts with the same structure/properties as the source scene
- Each instance can be modified independently
- Changing a property on an instance **overrides** the packed scene value (shown with a grey revert icon in the Inspector)
- Changing the source scene updates all instances (except overridden properties)

**In the editor:**
- Use the link icon at the top of the Scene dock to add a scene instance as a child
- `Ctrl+D` (Cmd+D on macOS) to duplicate an instance

**Resources in instances:** PhysicsMaterial and other Resources need to be **Made Unique** (right-click in Inspector) before editing in an instance to avoid modifying the original.

**Scene instances as a design language:** Design your game by imagining visible elements, then create a scene for each. Use instancing to build the scene tree. This approach is faster than abstract architectural patterns like MVC.

---

## Scripting Languages

Scripts attach to a node and extend its behavior, inheriting all functions and properties of the node.

### GDScript

Object-oriented and imperative language built for Godot:

- Simple syntax leading to short files
- Blazing fast compilation and loading
- Tight editor integration (code completion for nodes, signals, etc.)
- Built-in vector and transform types
- Multi-threading support
- Reference counting instead of garbage collection
- Gradual typing (dynamic by default, optional type hints)
- Indentation-based syntax (inspired by Python, Squirrel, Lua)

### C# (.NET)

- Requires the .NET edition of the Godot editor
- Uses .NET 8, supports C# 12.0
- Supports Windows, Linux, macOS; experimental Android/iOS (since 4.2)
- Web platform export currently unsupported in Godot 4
- Needs external code editor (VSCode, Visual Studio)
- Garbage collector can cause stuttering in complex projects

### C++ via GDExtension

- Write game code in C++ without recompiling Godot
- Uses an internal C API Bridge (mix compiler brands/versions)
- Best choice for performance-critical code
- Available types/functions closely resemble Godot's C++ API

### Performance Comparison

- GDScript and C# performance are within the same order of magnitude
- C++ is faster than both
- C# can be faster in computation-heavy code but slower when making many Godot API calls (marshalling cost)
- Most script code calls C++ engine functions, so scripting language choice rarely impacts performance significantly

---

## Creating Your First Script

### Script Basics

Every GDScript file is implicitly a class. The `extends` keyword defines inheritance:

```gdscript
extends Sprite2D
```

```csharp
using Godot;
public partial class MySprite2D : Sprite2D
{
}
```

If `extends` is omitted in GDScript, the class implicitly extends `RefCounted`.

**Property naming:** Inspector shows properties in "Title Case"; GDScript uses `snake_case`. Hover over properties in the Inspector to see the code identifier.

### Virtual Functions

- `_init()`: Constructor, called when object is created in memory
- `_process(delta)`: Called every frame; `delta` is time elapsed since last frame
- `_physics_process(delta)`: Called at fixed physics intervals
- `_ready()`: Called when node and all children are fully instantiated
- `_unhandled_input(event)`: Called on input events

Virtual functions start with an underscore by convention.

### Movement Example

```gdscript
extends Sprite2D

var speed = 400
var angular_speed = PI

func _process(delta):
    rotation += angular_speed * delta
    var velocity = Vector2.UP.rotated(rotation) * speed
    position += velocity * delta
```

```csharp
using Godot;
public partial class MySprite2D : Sprite2D
{
    private int _speed = 400;
    private float _angularSpeed = Mathf.Pi;

    public override void _Process(double delta)
    {
        Rotation += _angularSpeed * (float)delta;
        var velocity = Vector2.Up.Rotated(Rotation) * _speed;
        Position += velocity * (float)delta;
    }
}
```

Key points:
- `rotation` is inherited from `Node2D` (works in radians)
- `Vector2.UP` is a constant pointing up
- `rotated()` rotates a vector
- `delta` makes motion framerate-independent
- Angles in Godot work in radians by default

---

## Player Input

Two main tools for input processing:

### 1. Input Callbacks

`_unhandled_input(event)`: Triggers only when input is detected. Best for events that don't happen every frame (e.g., pressing Space to jump).

### 2. Input Singleton

`Input` is a globally accessible singleton. Best for checking input every frame.

```gdscript
extends Sprite2D

var speed = 400
var angular_speed = PI

func _process(delta):
    var direction = 0
    if Input.is_action_pressed("ui_left"):
        direction = -1
    if Input.is_action_pressed("ui_right"):
        direction = 1
    rotation += angular_speed * direction * delta

    var velocity = Vector2.ZERO
    if Input.is_action_pressed("ui_up"):
        velocity = Vector2.UP.rotated(rotation) * speed
    position += velocity * delta
```

```csharp
using Godot;
public partial class MySprite2D : Sprite2D
{
    private float _speed = 400;
    private float _angularSpeed = Mathf.Pi;

    public override void _Process(double delta)
    {
        var direction = 0;
        if (Input.IsActionPressed("ui_left"))
            direction = -1;
        if (Input.IsActionPressed("ui_right"))
            direction = 1;
        Rotation += _angularSpeed * direction * (float)delta;

        var velocity = Vector2.Zero;
        if (Input.IsActionPressed("ui_up"))
            velocity = Vector2.Up.Rotated(Rotation) * _speed;
        Position += velocity * (float)delta;
    }
}
```

**Input actions:** `"ui_left"`, `"ui_right"`, `"ui_up"` are predefined actions. Custom actions are configured in **Project > Project Settings > Input Map**.

---

## Signals

Signals are messages nodes emit when something specific happens -- Godot's version of the observer pattern. They enable loose coupling between nodes.

Signals are first-class types since Godot 4.0 (can be passed as arguments, autocompletion support).

### Connecting Signals in the Editor

1. Select the emitting node
2. Open the **Signals** dock (next to Inspector)
3. Double-click the signal to open the connection window
4. Select the target node and method name
5. Convention: `_on_node_name_signal_name` (GDScript) / `OnNodeNameSignalName` (C#)

### Connecting Signals via Code

```gdscript
func _ready():
    var timer = get_node("Timer")
    timer.timeout.connect(_on_timer_timeout)

func _on_timer_timeout():
    visible = not visible
```

```csharp
public override void _Ready()
{
    var timer = GetNode("Timer");
    timer.Timeout += OnTimerTimeout;
}

private void OnTimerTimeout()
{
    Visible = !Visible;
}
```

Key methods:
- `get_node("NodeName")` or `$NodeName` (GDScript shorthand)
- `signal.connect(callable)` to connect
- `set_process(bool)` to toggle `_process()` execution
- `is_processing()` to check if processing is active

### Custom Signals

```gdscript
extends Node2D
signal health_depleted
signal health_changed(old_value, new_value)

var health = 10

func take_damage(amount):
    var old_health = health
    health -= amount
    health_changed.emit(old_health, health)
    if health <= 0:
        health_depleted.emit()
```

```csharp
using Godot;
public partial class MyNode2D : Node2D
{
    [Signal]
    public delegate void HealthDepletedEventHandler();

    [Signal]
    public delegate void HealthChangedEventHandler(int oldValue, int newValue);

    private int _health = 10;

    public void TakeDamage(int amount)
    {
        int oldHealth = _health;
        _health -= amount;
        EmitSignal(SignalName.HealthChanged, oldHealth, _health);
        if (_health <= 0)
            EmitSignal(SignalName.HealthDepleted);
    }
}
```

Convention: signal names use past-tense verbs (e.g., `entered`, `skill_activated`, `item_collected`).

---

## Godot Interfaces (Accessing Objects)

### Acquiring Object References

**Resource loading:**

```gdscript
@tool
var preres = preload(path)           # Load during scene load
var res = load(path)                 # Load at statement execution
const MyScene = preload("my_scene.tscn")  # Static load into constant
const MyScript = preload("my_script.gd")

@export var script_type: Script      # Editable in Inspector
```

```csharp
public Script MyScript = GD.Load("res://Path/To/MyScript.cs");
public readonly Script MyConstScript = GD.Load("res://Path/To/MyScript.cs");
```

Loading a resource fetches the cached instance. Use `duplicate()` or `new()` for a new object.

**Node access patterns (fastest to slowest):**

```gdscript
# Fastest - exported property, set in Inspector
@export var child: Node

# Fastest - cached with @onready
@onready var child = $Child

# Faster - cached NodePath (GDScript only)
$Child

# Slowest - dynamic lookup
get_node("Child")
```

### Accessing Data or Logic

Godot's scripting API is **duck-typed**. Property access resolution order:
1. Script (allows overriding base properties)
2. ClassDB HashMap lookup for the class and inherited types
3. Check for "script" or "meta" properties
4. `_set`/`_get` implementation check

**Runtime type checking methods:**

```gdscript
# Duck-typed property access
get_parent().set("visible", false)
get_parent().visible = false

# Method check
if child.has_method("set_visible"):
    child.set_visible(false)

# Type check
if child is CanvasItem:
    child.set_visible(false)

# Assertion
assert(child.has_method("set_visible"))
assert(child is CanvasItem)

# Group-based interface
if a_child.is_in_group("quest"):
    a_child.complete()
```

**Callable delegation:**

```gdscript
# child.gd
var fn = null
func my_method():
    if fn:
        fn.call()

# parent.gd
@onready var child = $Child
func _ready():
    child.fn = print_me
    child.my_method()
func print_me():
    print(name)
```

---

## Godot Notifications

Every Object implements `_notification(what)` to respond to engine-level callbacks.

### Common Notifications with Dedicated Functions

| Notification | Dedicated Function |
|---|---|
| `NOTIFICATION_READY` | `_ready()` |
| `NOTIFICATION_ENTER_TREE` | `_enter_tree()` |
| `NOTIFICATION_EXIT_TREE` | `_exit_tree()` |
| `NOTIFICATION_PROCESS` | `_process(delta)` |
| `NOTIFICATION_PHYSICS_PROCESS` | `_physics_process(delta)` |
| `NOTIFICATION_DRAW` | `_draw()` |

### Non-Node Notifications

- `Object::NOTIFICATION_POSTINITIALIZE`: During object initialization (not accessible to scripts)
- `Object::NOTIFICATION_PREDELETE`: Before engine deletes an Object ("destructor")

### Node-Only Notifications (No Dedicated Methods)

- `NOTIFICATION_PARENTED`: When a child is added to another node
- `NOTIFICATION_UNPARENTED`: When a child is removed

### _process vs. _physics_process vs. *_input

**`_process(delta)`:** Framerate-dependent. Use for recurring logic checks, data caching, visual updates. Triggers every frame.

**`_physics_process(delta)`:** Framerate-independent. Use for kinematic/transform operations. Triggers at fixed intervals.

**`*_input` callbacks:** Trigger only on frames with actual input. More performant for input handling than checking in `_process`.

```gdscript
# Timer-based alternative to _process for non-frame-critical operations
func _ready():
    var timer = Timer.new()
    timer.autostart = true
    timer.wait_time = 0.5
    add_child(timer)
    timer.timeout.connect(func():
        print("This block runs every 0.5 seconds")
    )
```

### _init vs. initialization vs. export

Property initialization sequence when instantiating a scene:

1. **Initial value assignment:** Property gets its declared default value (setter NOT called)
2. **`_init()` assignment:** Assignments in `_init()` replace values (setter IS called)
3. **Exported value assignment:** Inspector values replace again (setter IS called)

```gdscript
@export var test: String = "one":
    set(value):
        test = value + "!"

func _init():
    test = "two"  # Triggers setter -> "two!"
# If Inspector sets "three" -> setter -> "three!"
```

### _ready vs. _enter_tree vs. NOTIFICATION_PARENTED

**Instantiation order for a connected scene:**
1. `_init()` calls cascade down the tree
2. `_enter_tree()` calls cascade down from root
3. `_ready()` calls cascade up from leaf nodes (called after all children are ready)

**Standalone script/scene instantiation:**
- Only `_init()` occurs at creation
- `_enter_tree()` and `_ready()` occur when added to the SceneTree

**PARENTED notification:** Triggers anytime a node is parented, regardless of SceneTree connection. Useful for data-centric nodes created at runtime.

```gdscript
extends Node
var parent_cache

func _notification(what):
    match what:
        NOTIFICATION_PARENTED:
            parent_cache = get_parent()
            if parent_cache.has_user_signal("interacted_with"):
                parent_cache.interacted_with.connect(_on_parent_interacted_with)
        NOTIFICATION_UNPARENTED:
            if parent_cache.has_user_signal("interacted_with"):
                parent_cache.interacted_with.disconnect(_on_parent_interacted_with)

func _on_parent_interacted_with():
    print("I'm reacting to my parent's interaction!")
```

---

## Platform Support

### Editor Platforms
- Windows (x86/ARM, 64-bit/32-bit)
- macOS (x86/ARM, 64-bit)
- Linux (x86/ARM, 64-bit/32-bit)
- Android (experimental)
- Web (experimental)

### Export Platforms
- Windows, macOS, Linux, Android, iOS, Web

C# projects in Godot 4 cannot export to web. Android/iOS C# support is experimental since 4.2.

---

## System Requirements

### Editor - Minimum

| Component | Requirement |
|---|---|
| CPU | Windows: x86_32 SSE2, x86_64 SSE4.2, or ARMv8; macOS: x86_64 or ARM; Linux: x86_32 SSE2, x86_64 SSE4.2, ARMv7/ARMv8 |
| GPU | Forward+/Mobile: Vulkan 1.0; Compatibility: OpenGL 3.3 |
| RAM | Native: 4 GB; Web: 8 GB |
| Storage | 200 MB (editor + project); 1.3 GB for export templates |
| OS | Windows 10, macOS 10.13 (Compat) / 10.15 (Forward+), Linux 2018+ |

### Editor - Recommended

| Component | Requirement |
|---|---|
| CPU | x86_64 SSE4.2, 4+ physical cores |
| GPU | Forward+/Mobile: Vulkan 1.2 dedicated GPU; Compatibility: OpenGL 4.6 dedicated GPU |
| RAM | Native: 8 GB; Web: 12 GB |
| Storage | 1.5 GB |

### Exported Projects - Minimum

| Component | Requirement |
|---|---|
| CPU | Same as editor |
| GPU | Forward+/Mobile: Vulkan 1.0, Metal 3, or D3D12; Compatibility: OpenGL 3.3 or D3D11 |
| RAM | Native: 2 GB; Web: 4 GB |
| Storage | 150 MB |

---

## Renderers

Godot 4 includes three renderers:

1. **Forward+:** Most advanced, desktop only (default on desktop). Uses Vulkan, D3D12, or Metal via RenderingDevice backend.
2. **Mobile:** Fewer features, renders simple scenes faster. Desktop and mobile (default on mobile). Uses Vulkan, D3D12, or Metal via RenderingDevice backend.
3. **Compatibility (GL Compatibility):** Least advanced, low-end desktop and mobile (default on web). Uses OpenGL.

---

## Feature Highlights

### 2D Graphics
- Sprite, polygon, line rendering (Polygon2D, Line2D)
- AnimatedSprite2D
- Parallax layers with pseudo-3D support
- 2D lighting with normal maps, specular maps, SDF-based GI
- Font rendering: bitmap, FreeType, MSDF; formats: TTF, OTF, WOFF1, WOFF2
- GPU and CPU particles
- Optional 2D HDR rendering

### 3D Graphics
- PBR materials (Disney PBR model, roughness-metallic workflow)
- Real-time lighting: directional, omni, spot, rectangular area lights
- Shadow mapping: PSSM, dual paraboloid, cubemap, PCSS-like blur
- Global illumination: baked lightmaps, VoxelGI, SDFGI, SSIL
- Reflections: VoxelGI, SDF, ReflectionProbe, SSR
- Decals, sky shaders, fog, volumetric fog
- Post-processing: tonemapping (Linear/Reinhard/Filmic/ACES/AgX), DOF, SSAO, glow, color correction
- Antialiasing: TAA, FSR2, MSAA, FXAA, SSAA
- Resolution scaling with FSR1/FSR2

### Scripting
- GDScript with optional static typing
- C# (.NET 8, C# 12.0)
- GDExtension (C, C++, Rust, D, Swift)
- Cross-language scripting support
- Signals and groups for communication

### Audio
- Mono, stereo, 5.1, 7.1 output
- 2D/3D positional audio with Doppler effect
- Audio buses with effects
- Polyphony, random volume/pitch, real-time pitch scaling
- Procedural audio generation, mic input, TTS, MIDI input

### Networking
- TCP/UDP, HTTP/HTTPS
- High-level multiplayer API with RPCs (ENet)
- WebSocket, WebRTC
- UPnP support

### GUI System
- Buttons, checkboxes, text entry, dropdowns, scrollbars, labels
- RichTextLabel with BBCode
- Trees, color picker, drag-and-drop
- Anchor/container-based layout
- Theme editor with procedural (StyleBoxFlat) and texture-based theming
- Multiple resolution support via stretch modes

### Animation
- Direct/inverse kinematics
- AnimationPlayer: animate any property, call methods, play sounds, Bezier curves
- AnimationTree for blending and state machines

### Import Formats
- Images, audio (WAV/Ogg/MP3)
- 3D scenes: glTF 2.0, .blend, FBX, Collada, Wavefront OBJ
- Runtime glTF 2.0 loading

### File Formats
- Text-based (.tscn, .tres) and binary (.scn, .res) scene/resource formats
- FileAccess for reading/writing files (with optional compression/encryption)
- JSON, INI (ConfigFile), XML support
- PCK packaging for distribution

---

## Frequently Asked Questions

### License
Godot uses the MIT license. Free for any purpose (personal, commercial, non-profit). No restrictions on what you create.

### Architecture
- Godot does NOT use ECS; relies on inheritance with optional composition via child nodes
- Does NOT force DOD (Data-Oriented Design); DOD only matters with tens of thousands of objects
- Does NOT use STL (custom containers with memory tracking)
- Does NOT use exceptions (games should not crash; errors are printed and recovered from)
- Uses SCons build system (handles 12+ platforms, never breaks builds)

### Non-game Applications
Godot can create non-game applications. Its small distribution size makes it a suitable alternative to Electron or Qt.

### LibGodot
Since Godot 4.6, experimental support exists for using Godot as a static or shared library (Windows, macOS, Linux).

### Multiple Resolutions
1. Choose a single base resolution (1080p or 720p)
2. Use stretch options (canvas_items with aspect ratio preservation)
3. Determine minimum resolution and stretch behavior
4. Use anchoring/containers for UI
