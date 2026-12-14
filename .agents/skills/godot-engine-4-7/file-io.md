# Godot 4.7 File I/O System

## File Paths in Godot Projects

### Path Separators

Godot uses UNIX-style forward slashes (`/`) on all platforms, including Windows. Backslashes are supported but must be doubled (`\\`). Always use forward slashes in your own code.

### String Path Methods

`String` class provides: `get_base_dir()`, `get_basename()`, `get_extension()`, `get_file()`, `is_absolute_path()`, `is_relative_path()`, `is_valid_filename()`, `path_join()`, `simplify_path()`, `validate_filename()`, `filecasecmp_to()`, `filenocasecmp_to()`.

### res:// (Project Resources)

A project exists in any folder containing a `project.godot` file. Access files relative to project root with `res://`:

```
res://character.png
res://scenes/main.tscn
```

### user:// (Persistent User Data)

For persistent data (saves, settings). Always writable, even in exported projects. Created automatically.

Default location: `{editor_data_path}/app_userdata/[project_name]`

Platform-specific paths:
- **Windows**: `%APPDATA%\Godot\app_userdata\[project_name]` (default) or `%APPDATA%\[project_name]` (custom dir)
- **macOS**: `~/Library/Application Support/Godot/app_userdata/[project_name]`
- **Linux**: `~/.local/share/godot/app_userdata/[project_name]`
- **HTML5**: Virtual filesystem via IndexedDB

Enable custom user dir: `application/config/use_custom_user_dir` in Project Settings. Customize folder name: `application/config/custom_user_dir_name`.

### Path Conversion

```gdscript
# Convert res:// or user:// to absolute OS path
var absolute = ProjectSettings.globalize_path("res://file.txt")

# Convert absolute path to res:// or user://
var local = ProjectSettings.localize_path("/absolute/path/file.txt")
```

### Self-Contained Mode

Create `._sc_` or `_sc_` file next to the editor binary. All editor data writes to `editor_data/` in the same directory. Steam release uses this by default.

---

## FileAccess and DirAccess

### Reading and Writing Files

```gdscript
# Write a text file
func save_file(content):
    var file = FileAccess.open("/path/to/file.txt", FileAccess.WRITE)
    file.store_string(content)

# Read a text file
func load_file():
    var file = FileAccess.open("/path/to/file.txt", FileAccess.READ)
    var content = file.get_as_text()
    return content
```

```csharp
private void SaveFile(string content)
{
    using var file = FileAccess.Open("/Path/To/File.txt", FileAccess.ModeFlags.Write);
    file.StoreString(content);
}

private string LoadFile()
{
    using var file = FileAccess.Open("/Path/To/File.txt", FileAccess.ModeFlags.Read);
    string content = file.GetAsText();
    return content;
}
```

For binary formats, FileAccess provides `get_*` and `store_*` methods for integers, floats, strings, etc. PackedByteArray provides `decode_*` and `encode_*` methods for byte-level operations.

---

## Saving Games

### Pattern: Group-Based Persistence

1. Add objects to save to the "Persist" group (via GUI or script)
2. Each persistent object implements a `save()` function returning a dictionary
3. Serialize to JSON, store one object per line in save file

### Save Function on Persistent Objects

```gdscript
func save():
    var save_dict = {
        "filename" : get_scene_file_path(),
        "parent" : get_parent().get_path(),
        "pos_x" : position.x,
        "pos_y" : position.y,
        "attack" : attack,
        "defense" : defense,
        "current_health" : current_health,
        "max_health" : max_health,
    }
    return save_dict
```

### Saving All Persistent Objects

```gdscript
func save_game():
    var save_file = FileAccess.open("user://savegame.save", FileAccess.WRITE)
    var save_nodes = get_tree().get_nodes_in_group("Persist")
    for node in save_nodes:
        if node.scene_file_path.is_empty():
            print("persistent node '%s' is not an instanced scene, skipped" % node.name)
            continue
        if !node.has_method("save"):
            print("persistent node '%s' is missing a save() function, skipped" % node.name)
            continue
        var node_data = node.call("save")
        var json_string = JSON.stringify(node_data)
        save_file.store_line(json_string)
```

### Loading Saved Game

```gdscript
func load_game():
    if not FileAccess.file_exists("user://savegame.save"):
        return

    var save_nodes = get_tree().get_nodes_in_group("Persist")
    for i in save_nodes:
        i.queue_free()

    var save_file = FileAccess.open("user://savegame.save", FileAccess.READ)
    while save_file.get_position() < save_file.get_length():
        var json_string = save_file.get_line()
        var json = JSON.new()
        var parse_result = json.parse(json_string)
        if not parse_result == OK:
            print("JSON Parse Error: ", json.get_error_message(), " in ", json_string, " at line ", json.get_error_line())
            continue

        var node_data = json.data
        var new_object = load(node_data["filename"]).instantiate()
        get_node(node_data["parent"]).add_child(new_object)
        new_object.position = Vector2(node_data["pos_x"], node_data["pos_y"])

        for i in node_data.keys():
            if i == "filename" or i == "parent" or i == "pos_x" or i == "pos_y":
                continue
            new_object.set(i, node_data[i])
```

### JSON vs Binary Serialization

**JSON limitations:**
- Larger file size (text format)
- Limited data types (no Vector2, Vector3, Color, Rect2, Quaternion)
- Custom encoding/decoding needed for custom classes

**Binary serialization** (`FileAccess.get_var` / `FileAccess.store_var`):
- Smaller files
- Handles most common data types natively
- Less custom logic needed
- Only properties with `PROPERTY_USAGE_STORAGE` flag are serialized

Use `ConfigFile` class for user configuration/settings.

---

## Background Loading

### ResourceLoader Threaded Loading

Use `ResourceLoader` for asynchronous resource loading without blocking the main thread.

```gdscript
const ENEMY_SCENE_PATH : String = "Enemy.tscn"

func _ready():
    ResourceLoader.load_threaded_request(ENEMY_SCENE_PATH)
    self.pressed.connect(_on_button_pressed)

func _on_button_pressed():
    var enemy_scene = ResourceLoader.load_threaded_get(ENEMY_SCENE_PATH)
    var enemy = enemy_scene.instantiate()
    add_child(enemy)
```

### Key Methods

- `ResourceLoader.load_threaded_request(path)`: Queue a resource for background loading
- `ResourceLoader.load_threaded_get_status(path, progress)`: Check status; pass an array to get progress percentage (0.0-1.0)
- `ResourceLoader.load_threaded_get(path)`: Retrieve the loaded resource (blocks if not yet complete)

---

## Runtime File Loading and Saving

For user-generated content, mods, and files not part of the project.

### Images

```gdscript
var image = Image.load_from_file(path)
$TextureRect.texture = ImageTexture.create_from_image(image)
image.save_png("/path/to/file.png")
```

Supported load formats: JPG, KTX, PNG, SVG, TGA, WebP, EXR. Supported save formats: PNG, WebP, JPG, EXR (also to buffer with `save_*_to_buffer`).

### Audio/Video

```gdscript
$AudioStreamPlayer.stream = AudioStreamOggVorbis.load_from_file(path)

var video_stream_theora = VideoStreamTheora.new()
video_stream_theora.file = "/path/to/file.ogv"
$VideoStreamPlayer.stream = video_stream_theora
$VideoStreamPlayer.play()
```

Supported audio: Ogg Vorbis, MP3, WAV.

### 3D Scenes (glTF/FBX)

```gdscript
var gltf_document_load = GLTFDocument.new()
var gltf_state_load = GLTFState.new()
var error = gltf_document_load.append_from_file("/path/to/file.gltf", gltf_state_load)
if error == OK:
    var gltf_scene_root_node = gltf_document_load.generate_scene(gltf_state_load)
    add_child(gltf_scene_root_node)

var gltf_document_save := GLTFDocument.new()
var gltf_state_save := GLTFState.new()
gltf_document_save.append_from_scene(gltf_scene_root_node, gltf_state_save)
gltf_document_save.write_to_filesystem(gltf_state_save, path)
```

Since Godot 4.3, FBX loading also supported via `FBXDocument` and `FBXState` (same API pattern, load only).

### Fonts

```gdscript
var font_file = FontFile.new()
font_file.load_dynamic_font(path)  # TTF, OTF, WOFF, WOFF2, PFB, PFM
font_file.load_bitmap_font(path)   # BMFont (.fnt or .font)
$Label.add_theme_font_override("font", font_file)
```

### ZIP Archives

```gdscript
var zip_reader = ZIPReader.new()
zip_reader.open(path)
var files = zip_reader.get_files()

var zip_packer = ZIPPacker.new()
zip_packer.open(path)
for file in zip_reader.get_files():
    zip_packer.start_file(file)
    zip_packer.write_file(zip_reader.read_file(file))
    zip_packer.close_file()
zip_packer.close()
```

Use `ProjectSettings.load_resource_pack` for PCK/ZIP files exported by Godot (preferred for DLCs).

---

## Binary Serialization API

### Overview

Godot's binary serialization API converts Variant data types to byte arrays efficiently. Exposed via:
- Global functions: `bytes_to_var()` and `var_to_bytes()`
- FileAccess: `get_var` and `store_var`
- PacketPeer packet APIs

### Full Objects vs Instance IDs

- `full_objects = true`: Entire objects serialized recursively
- `full_objects = false`: Only instance IDs serialized

### Packet Format

All packets padded to 4 bytes, little-endian encoded. 4-byte header specifies type:

```gdscript
base_type = val & 0xFFFF
flags = val >> 16
```

### Supported Types

| Type ID | Type | Notes |
|---|---|---|
| 0 | null | |
| 1 | bool | 4 bytes: 0=False, 1=True |
| 2 | int | 32-bit default; 64-bit with ENCODE_FLAG_64 |
| 3 | float | 32-bit single precision default; 64-bit double with ENCODE_FLAG_64 |
| 4 | String | Length-prefixed UTF-8, padded to 4 bytes |
| 5-7 | Vector2, Rect2, Vector3 | Component floats |
| 8-13 | Transform2D, Plane, Quaternion, AABB, Basis, Transform3D | Component floats |
| 14 | Color | 4 floats (R, G, B, A) |
| 15 | NodePath | String or structured format |
| 16 | RID | Unsupported |
| 17 | Object | Null, instance ID (64-bit), or full serialization |
| 18-19 | Dictionary, Array | Element count + key-value pairs or values |
| 20-28 | Packed Arrays | ByteArray, Int32/64Array, Float32/64Array, StringArray, Vector2/3Array, ColorArray |

### Object Serialization Modes

**Null value**: 4-byte zero integer.
**Instance ID only** (`full_objects = false`): 8-byte instance ID.
**Full serialization** (`full_objects = true`): Class name string + property count + serialized properties (only `PROPERTY_USAGE_STORAGE` flagged properties).

### Notes

- Not used for binary scenes and resources
- Assumes single-precision floats by default (double-precision changes field lengths)
- Override property storage flags via `_get_property_list` method
