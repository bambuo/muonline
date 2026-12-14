# Godot Engine Best Practices

## Object-Oriented Principles in Godot

### How Scripts Work in the Engine

Scripts are not technically classes. They are resources that tell the engine a sequence of initializations to perform on a built-in class. Godot's internal classes register data with **ClassDB**, which provides runtime access to:
- Properties
- Methods
- Constants
- Signals

When accessing a property or calling a method, the object checks ClassDB records and base types' records. Attaching a Script extends the methods, properties, and signals available from ClassDB.

Scripts without the `extends` keyword implicitly extend `RefCounted`. They can be instantiated from code but cannot be attached to a Node.

### Scenes as Classes

Scenes are reusable, instantiable, and inheritable groups of nodes. They function similarly to classes:

- Define what nodes are available to the script
- Define node organization and initialization
- Define signal connections between nodes
- The scene is always an extension of the script attached to its root node

Object-oriented principles (single responsibility, encapsulation) apply to scenes because instances of scenes are objects.

---

## Scene Organization

### Building Relationships Effectively

**Core principle:** Design scenes to have no dependencies. Scenes should keep everything they need within themselves.

When a scene must interact with an external context, use **Dependency Injection** -- have a high-level API provide dependencies to the low-level API. This avoids hard references that break when scenes are reused.

### Five Dependency Injection Patterns

**1. Connect to a signal** (safest, for responding to behavior):

```gdscript
# Parent
$Child.signal_name.connect(method_on_the_object)

# Child
signal_name.emit()  # Triggers parent-specified behavior
```

```csharp
// Parent
GetNode("Child").Connect("SignalName", Callable.From(ObjectWithMethod.MethodOnTheObject));

// Child
EmitSignal("SignalName");
```

**2. Call a method** (for starting behavior):

```gdscript
# Parent
$Child.method_name = "do"

# Child -- assuming it has String property 'method_name' and method 'do'
call(method_name)  # Call parent-specified method (child must own it)
```

**3. Initialize a Callable property** (safer than method call, ownership unnecessary):

```gdscript
# Parent
$Child.func_property = object_with_method.method_on_the_object

# Child
func_property.call()  # Can come from anywhere
```

**4. Initialize a Node or Object reference:**

```gdscript
# Parent
$Child.target = self

# Child
print(target)  # Use parent-specified node
```

**5. Initialize a NodePath:**

```gdscript
# Parent
$Child.target_path = ".."

# Child
get_node(target_path)  # Use parent-specified NodePath
```

### Sibling Communication

Siblings should only be aware of their own hierarchies. An ancestor mediates communications:

```gdscript
# Parent
$Left.target = $Right.get_node("Receiver")

# Left
var target: Node
func execute():
    # Do something with 'target'.

# Right
func _init():
    var receiver = Receiver.new()
    add_child(receiver)
```

```csharp
// Parent
GetNode("Left").Target = GetNode("Right/Receiver");

public partial class Left : Node
{
    public Node Target = null;
    public void Execute()
    {
        // Do something with 'Target'.
    }
}
```

### Self-Documenting Scenes with Configuration Warnings

Convert dependent nodes into tool scripts implementing `_get_configuration_warnings()`. Returning a non-empty `PackedStringArray` generates a warning icon with tooltips in the Scene dock:

```gdscript
@tool
@export var const_script: Script:
    set(value):
        if Engine.is_editor_hint():
            const_script = value

func _get_configuration_warnings():
    if not const_script:
        return ["Must initialize property 'const_script'."]
    return []
```

### OOP Principles for Scenes and Scripts

- **SOLID:** Single responsibility, Open/closed, Liskov substitution, Interface segregation, Dependency inversion
- **DRY:** Don't Repeat Yourself
- **KISS:** Keep It Simple Stupid
- **YAGNI:** You Aren't Gonna Need It

### Recommended Node Tree Structure

```
Node "Main" (main.gd)
    Node2D/Node3D "World" (game_world.gd)
    Control "GUI" (gui.gd)
```

- `Main` serves as the primary controller
- Swap children of "World" when changing levels
- Use autoload singletons for systems that: (1) track data internally, (2) need global access, (3) exist in isolation

**For smaller games:** A "Game" singleton calling `SceneTree.change_scene_to_file()` is simpler.

### Parent-Child Relationship Rules

- Use parent-child only when children are effectively elements of their parents
- Ask: "Does removing the parent mean children should also be removed?"
- If not, the node belongs elsewhere in the hierarchy

**Transform inheritance workarounds:**
1. **Declarative:** Place a `Node` in between (no transform to pass down)
2. **Imperative:** Use `top_level` property on `CanvasItem` or `Node3D`

**Player in rooms pattern:** For complex games, keep the player elsewhere in the SceneTree to avoid "special case" room-transition logic.

**Networked games:** Separate nodes relevant to all players from those pertinent only to the authoritative server.

---

## When to Use Scenes versus Scripts

### Anonymous Types

Scripts and scenes have different instantiation APIs:

```gdscript
const MyNode = preload("my_node.gd")
const MyScene = preload("my_scene.tscn")

var node = Node.new()
var my_node = MyNode.new()                    # Same as engine class
var my_scene = MyScene.instantiate()          # Different method
var my_inherited = MyScene.instantiate(PackedScene.GEN_EDIT_STATE_MAIN)  # Scene inheritance
```

```csharp
public static CSharpScript MyNode = GD.Load("res://Path/To/MyNode.cs");
public static PackedScene MyScene = GD.Load("res://Path/To/MyScene.tscn");

_node = new Node();
_myNode = MyNode.New().As();
_myScene = MyScene.Instantiate();
_myInheritedScene = MyScene.Instantiate(PackedScene.GenEditState.Main);
```

Scripts operate slower than scenes due to speed differences between engine and script code.

### Named Types (Script Classes)

Two registration systems:

**Custom Types** (editor-only):
- Not accessible at runtime
- No inherited custom types
- Set up via `EditorPlugin.add_custom_type`

**Script Classes** (editor + runtime):
- Full inheritance display
- Type-awareness in editor
- Runtime accessible (create instances, access constants/static methods)
- Language must implement support

### Performance: Script vs. PackedScene

Creating node hierarchies via script is much slower than using PackedScene:

```gdscript
# Slow -- each instruction makes scripting API calls
extends Node
func _init():
    var child = Node.new()
    child.name = "Child"
    child.script = preload("child.gd")
    add_child(child)
    child.owner = self
```

PackedScene uses serialized data processed in batches on the back-end, providing much better performance.

### Decision Guide

- **Basic reusable tools** for multiple projects (all skill levels) -> **Script** (with custom name/icon)
- **Game-specific concepts** -> **Scene** (easier to track/edit, more security)
- **Named scenes** -> Script class with scene constant as namespace:

```gdscript
# game.gd
class_name Game
extends RefCounted
const MyScene = preload("my_scene.tscn")

# main.gd
extends Node
func _ready():
    add_child(Game.MyScene.instantiate())
```

---

## Autoloads versus Regular Nodes

### The Cutting Audio Problem

Using a global `Sound` autoload manager causes:
1. **Global state:** One object responsible for all data; errors affect everything
2. **Global access:** No easy way to trace bug sources
3. **Global resource allocation:** Fixed pool may be too few or too many

**Better approach:** Each scene manages its own `AudioStreamPlayer` nodes internally.

### Managing Shared Functionality or Data

Instead of autoloads:
- **Functions:** Create a new node type using `class_name`
- **Data:** Create a new `Resource` type, or store data on the scene root (accessible via `owner`)

### When Autoloads ARE Appropriate

- GDScript `static func` and `static var` (since 4.1) can share functions/variables across instances without autoloads
- Autoloads are appropriate for systems with **wide scope** that manage their own information without invading other objects' data (e.g., quest system, dialogue system)

**Key insight:** An autoload is NOT necessarily a singleton. It's a tool that makes a node load automatically as a child of `/root/`. Access via `get_node("/root/Sound")`.

---

## Avoiding Nodes for Everything

Nodes are cheap but have limits at tens of thousands. Lighter alternatives:

### 1. Object

The ultimate lightweight object. Requires manual memory management.

```gdscript
class_name TreeNode
extends Object

var _parent: TreeNode = null
var _children := []

func _notification(p_what):
    match p_what:
        NOTIFICATION_PREDELETE:
            for a_child in _children:
                a_child.free()
```

```csharp
public partial class TreeNode : GodotObject
{
    private TreeNode _parent = null;
    private List _children = [];

    public override void _Notification(int what)
    {
        switch (what)
        {
            case NotificationPredelete:
                foreach (TreeNode child in _children)
                    node.Free();
                break;
        }
    }
}
```

**Example:** `Tree` node uses `TreeItem` Objects (not nodes) for data.

**Warning:** Object references can become invalid without warning if the creator deletes them.

### 2. RefCounted

Tracks references, auto-deletes when no references remain. Suitable for most custom data classes.

**Example:** `FileAccess` -- works like Object but doesn't need manual deletion.

### 3. Resource

Extends RefCounted with serialization (save/load to Godot resource files). Inspector-compatible (can display/export properties).

**Example:** Scripts, PackedScene, AudioEffect classes.

**Key advantage over Nodes:** Nearly as lightweight as Object/RefCounted, but with Inspector support. Use instead of sub-Nodes when you need many instances for better performance.

---

## Data Preferences

### Array vs. Dictionary vs. Object

**Array** (implemented as contiguous-memory Vector):

| Operation | Performance | Details |
|---|---|---|
| Iterate | Fastest | Just increment a counter |
| Insert/Erase/Move | Position-dependent | Fast from end, slow from front. For front operations: invert, process, re-invert |
| Get/Set by index | Fastest | Single addition from start position |
| Find by value | Slowest | Must iterate and compare (linear-time). Can use binary search if kept sorted |

**Dictionary** (implemented as HashMap, initialized at 2^3=8, grows by powers of 2):

| Operation | Performance | Details |
|---|---|---|
| Iterate | Fast | Iterate internal hash vector, return keys |
| Insert/Erase/Move | Fastest | Hash key + offset lookup. Maintains ordered list |
| Get/Set by key | Fastest | Same as insert |
| Find by value | Slowest | Must iterate and compare (not provided out-of-box) |

**Object** (dynamic containers querying multiple sources):

Queries go through: current class script -> ClassDB -> base classes (linear-time based on inheritance depth).

Choose Object when you need:
1. **Control:** Sophisticated structures with abstractions, signals, reactive behavior
2. **Clarity:** Reliable data source with guaranteed property existence
3. **Convenience:** Extending existing classes for custom data structures (List, BST, Heap, Graph, etc.)

### Enumerations: int vs. string

- **Integer:** Constant-time comparison, conventional, but requires a Dictionary to print meaningful names
- **String:** Linear-time comparison, but directly printable; useful when the primary purpose is display

### Animation Classes Guide

| Class | Use Case |
|---|---|
| **AnimatedTexture** | Resource (not Node). Auto-animating texture loops. Can be used in TileSet for batched animated backgrounds. Minimal control. |
| **AnimatedSprite2D** | Frame-based 2D animations with SpriteFrames. Speed/offset/orientation control. |
| **AnimationPlayer** | Complex 2D animation: cut-out, 2D mesh, method calls, particle effects, sound triggers. |
| **AnimationTree** | Animation blending, smooth transitions, hierarchical animation structures. |

---

## Logic Preferences

### Adding Nodes: Set Properties Before Adding to Scene Tree

Setting properties before adding to the scene tree is best practice. Some property setters trigger expensive update code (e.g., recalculating layouts). Exception: some values like `global_position` require being in the tree.

### Loading vs. Preloading

**`preload(path)`:** Loads resource when the script loads. Compile-time, enables editor autocompletion. Must use static paths.

**`load(path)`:** Loads resource at the statement execution point. Runtime. Alias for `ResourceLoader.load(path)`.

```gdscript
# Preload into constant -- loads when script loads
const BuildingScn = preload("res://building.tscn")

# Preload into exported var -- wasteful if scene overwrites the value
@export var a_building: PackedScene = preload("office.tscn")

# ERROR: load() cannot initialize constants
const OfficeScn = load("res://office.tscn")

# OK: load() into variable -- loads at instantiation
var office_scn = load("res://office.tscn")
```

```csharp
// C# has no preload concept
public readonly PackedScene Building = ResourceLoader.Load("res://building.tscn");

public override void _Ready()
{
    ABuilding = GD.Load("res://Office.tscn");
}
```

**When NOT to preload:**
1. When the script's load timing is unpredictable (causes unexpected load chains)
2. When exported values will overwrite the preloaded value anyway
3. When managing many dependencies and memory is a concern (set properties to `null` to unload)

**When to preload:**
- Importing another class resource (script or scene) as a constant -- best default choice

### Large Levels: Static vs. Dynamic

| Approach | When to Use |
|---|---|
| **Static** (load everything at once) | Smaller games; simpler code |
| **Dynamic** (load/unload at runtime) | Medium/large games with large/varied environments or procedural generation |

Best practices:
1. Always break large scenes into smaller reusable ones
2. For medium/large games, build a node manager system for runtime loading/unloading
3. Accept increased complexity of dynamic systems only when performance requires it

---

## Project Organization

### Filesystem Structure

Godot is scene-based with no metadata or asset database. Resources are contained within scenes, reducing file count.

**Recommended approach:** Group assets close to scenes. Separate folders for basic assets and built levels:

```
/project.godot
/docs/.gdignore
/docs/learning.html
/models/town/house/house.dae
/models/town/house/window.png
/models/town/house/door.png
/characters/player/cubio.dae
/characters/player/cubio.png
/characters/enemies/goblin/goblin.dae
/characters/enemies/goblin/goblin.png
/characters/npcs/suzanne/suzanne.dae
/characters/npcs/suzanne/suzanne.png
/levels/riverdale/riverdale.scn
```

### Style Guide

- **Files and folders:** `snake_case` (exception: C# scripts use `PascalCase` matching class name)
- **Node names:** `PascalCase` (matches built-in node casing)
- **Third-party resources:** Keep in top-level `addons/` folder (even non-plugins), unless they are game assets tied to specific characters/scenes

### Ignoring Folders

Create an empty `.gdignore` file in a folder to prevent Godot from importing its contents. The folder is also hidden from the FileSystem dock.

On Windows, create with: `type nul > .gdignore` or name the file `.gdignore.` (trailing dot auto-removed).

Resources in ignored folders cannot be loaded with `load()` or `preload()`.

### Case Sensitivity

Godot's PCK virtual filesystem is case-sensitive. Windows/macOS use case-insensitive filesystems. Always use `snake_case` and lowercase characters to avoid cross-platform issues.

On Windows 10+, optionally make the project folder case-sensitive:
```
fsutil file setcasesensitiveinfo <path> enable
```
Requires Windows Subsystem for Linux feature.

---

## Version Control Systems

### General Principles

Godot generates mostly readable and mergeable files. Text-based formats (`.tscn`, `.tres`) are VCS-friendly.

### Files to Exclude from VCS

For Godot 4.1+:
- `.godot/` folder (project cache data)
- `*.translation` (binary imported translations from CSV)

Generate `.gitignore` and `.gitattributes` automatically:
- **New project:** Select Git option in the Project Manager
- **Existing project:** Project > Version Control > Generate Version Control Metadata

### Official Git Plugin

Git integration available in-editor via official plugin from [GitHub](https://github.com/godotengine/godot-git-plugin/releases).

### Git on Windows

Set `core.autocrlf` to avoid unnecessary file modifications:
```
git config --global core.autocrlf input
```

Generated `.gitattributes` enforces LF line endings automatically.

### Git LFS

Set up Git LFS **before** committing any files:

```bash
git lfs install
git lfs track "*.glb"
```

**Recommended `.gitattributes` for LFS:**

```
# Normalize EOL for all files that Git considers text files.
* text=auto eol=lf

# 3D Models
*.fbx filter=lfs diff=lfs merge=lfs -text
*.gltf filter=lfs diff=lfs merge=lfs -text
*.glb filter=lfs diff=lfs merge=lfs -text
*.blend filter=lfs diff=lfs merge=lfs -text
*.obj filter=lfs diff=lfs merge=lfs -text

# Images
*.png filter=lfs diff=lfs merge=lfs -text
*.svg filter=lfs diff=lfs merge=lfs -text
*.jpg filter=lfs diff=lfs merge=lfs -text
*.jpeg filter=lfs diff=lfs merge=lfs -text
*.gif filter=lfs diff=lfs merge=lfs -text
*.tga filter=lfs diff=lfs merge=lfs -text
*.webp filter=lfs diff=lfs merge=lfs -text
*.exr filter=lfs diff=lfs merge=lfs -text
*.hdr filter=lfs diff=lfs merge=lfs -text
*.dds filter=lfs diff=lfs merge=lfs -text

# Audio
*.mp3 filter=lfs diff=lfs merge=lfs -text
*.wav filter=lfs diff=lfs merge=lfs -text
*.ogg filter=lfs diff=lfs merge=lfs -text

# Font & Icon
*.ttf filter=lfs diff=lfs merge=lfs -text
*.otf filter=lfs diff=lfs merge=lfs -text
*.ico filter=lfs diff=lfs merge=lfs -text

# Godot LFS Specific
*.scn filter=lfs diff=lfs merge=lfs -text
*.res filter=lfs diff=lfs merge=lfs -text
*.material filter=lfs diff=lfs merge=lfs -text
*.anim filter=lfs diff=lfs merge=lfs -text
*.mesh filter=lfs diff=lfs merge=lfs -text
*.lmbake filter=lfs diff=lfs merge=lfs -text
```

If files were already committed without LFS, use `git lfs migrate` or create a new repository with LFS configured from the start.
