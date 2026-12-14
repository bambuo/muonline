# Resource

Inherits: RefCounted < Object

Inherited By: Animation, AnimationLibrary, AnimationNode, AnimationNodeStateMachinePlayback, AnimationNodeStateMachineTransition, AudioBusLayout, AudioEffect, AudioStream, BitMap, BoneMap, ButtonGroup, CameraAttributes, ColorPalette, Compositor, CompositorEffect, CryptoKey, Curve, Curve2D, Curve3D, EditorNode3DGizmoPlugin, EditorSettings, Environment, FoldableGroup, Font, GDExtension, GLTFAccessor, GLTFAnimation, GLTFBufferView, GLTFCamera, GLTFDocument, GLTFDocumentExtension, GLTFLight, GLTFMesh, GLTFNode, GLTFPhysicsBody, GLTFPhysicsShape, GLTFSkeleton, GLTFSkin, GLTFSpecGloss, GLTFState, GLTFTexture, GLTFTextureSampler, Gradient, Image, ImporterMesh, InputEvent, JointLimitation3D, JSON, LabelSettings, LightmapGIData, Material, Mesh, MeshLibrary, MissingResource, MultiMesh, NavigationMesh, NavigationMeshSourceGeometryData2D, NavigationMeshSourceGeometryData3D, NavigationPolygon, Noise, Occluder3D, OccluderPolygon2D, OggPacketSequence, OpenXRAction, OpenXRActionMap, OpenXRActionSet, OpenXRBindingModifier, OpenXRHapticBase, OpenXRInteractionProfile, OpenXRIPBinding, PackedDataContainer, PackedScene, PhysicsMaterial, PolygonPathFinder, RDShaderFile, RDShaderSPIRV, RichTextEffect, SceneReplicationConfig, Script, Shader, ShaderInclude, Shape2D, Shape3D, Shortcut, SkeletonModification2D, SkeletonModificationStack2D, SkeletonProfile, Skin, Sky, SpriteFrames, StyleBox, SyntaxHighlighter, Texture, Theme, TileMapPattern, TileSet, TileSetSource, Translation, VideoStream, VideoStreamPlayback, VisualShaderNode, VoxelGIData, World2D, World3D, X509Certificate

Base class for serializable objects.

## Description

Resource is the base class for all Godot-specific resource types, serving primarily as data containers. Since they inherit from RefCounted, resources are reference-counted and freed when no longer in use. They can also be nested within other resources, and saved on disk. PackedScene, one of the most common Objects in a Godot project, is also a resource, uniquely capable of storing and instantiating the Nodes it contains as many times as desired.

In GDScript, resources can loaded from disk by their resource_path using @GDScript.load() or @GDScript.preload().

The engine keeps a global cache of all loaded resources, referenced by paths (see ResourceLoader.has_cached()). A resource will be cached when loaded for the first time and removed from cache once all references are released. When a resource is cached, subsequent loads using its path will return the cached reference.

Note: In C#, resources will not be freed instantly after they are no longer in use. Instead, garbage collection will run periodically and will free resources that are no longer in use. This means that unused resources will remain in memory for a while before being removed.

## Tutorials

- Resources
- When and how to avoid using nodes for everything

## Properties

bool | resource_local_to_scene | false
String | resource_name | ""
String | resource_path | ""
String | resource_scene_unique_id |

## Methods

RID | _get_rid() virtual const
void | _reset_state() virtual
void | _set_path_cache(path: String) virtual const
void | _setup_local_to_scene() virtual
Error | copy_from_resource(resource: Resource)
Resource | duplicate(deep: bool = false) const
Resource | duplicate_deep(deep_subresources_mode: DeepDuplicateMode = 1) const
void | emit_changed()
String | generate_scene_unique_id() static
String | get_id_for_path(path: String) const
Node | get_local_scene() const
RID | get_rid() const
bool | is_built_in() const
void | reset_state()
void | set_id_for_path(path: String, id: String)
void | set_path_cache(path: String)
void | setup_local_to_scene()
void | take_over_path(path: String)

---

## Signals

changed() 

Emitted when the resource changes, usually when one of its properties is modified. See also emit_changed().

Note: This signal is not emitted automatically for properties of custom resources. If necessary, a setter needs to be created to emit the signal.

---

setup_local_to_scene_requested() 

Deprecated: This signal is only emitted when the resource is created. Override _setup_local_to_scene() instead.

Emitted by a newly duplicated resource with resource_local_to_scene set to true.

---

## Enumerations

enum DeepDuplicateMode
DeepDuplicateMode DEEP_DUPLICATE_NONE = 0

No subresources at all are duplicated. This is useful even in a deep duplication to have all the arrays and dictionaries duplicated but still pointing to the original resources.

DeepDuplicateMode DEEP_DUPLICATE_INTERNAL = 1

Only subresources without a path or with a scene-local path will be duplicated.

DeepDuplicateMode DEEP_DUPLICATE_ALL = 2

Every subresource found will be duplicated, even if it has a non-local path. In other words, even potentially big resources stored separately will be duplicated.

---

## Property Descriptions

bool resource_local_to_scene = false 

- void set_local_to_scene(value: bool)
- bool is_local_to_scene()

If true, the resource is duplicated for each instance of all scenes using it. At run-time, the resource can be modified in one scene without affecting other instances (see PackedScene.instantiate()).

Note: Changing this property at run-time has no effect on already created duplicate resources.

---

String resource_name = "" 

- void set_name(value: String)
- String get_name()

An optional name for this resource. When defined, its value is displayed to represent the resource in the Inspector dock. For built-in scripts, the name is displayed as part of the tab name in the script editor.

Note: Some resource formats do not support resource names. You can still set the name in the editor or via code, but it will be lost when the resource is reloaded. For example, only built-in scripts can have a resource name, while scripts stored in separate files cannot.

---

String resource_path = "" 

- void set_path(value: String)
- String get_path()

The unique path to this resource. If it has been saved to disk, the value will be its filepath. If the resource is exclusively contained within a scene, the value will be the PackedScene's filepath, followed by a unique identifier.

Note: Setting this property manually may fail if a resource with the same path has already been previously loaded. If necessary, use take_over_path().

---

String resource_scene_unique_id 

- void set_scene_unique_id(value: String)
- String get_scene_unique_id()

A unique identifier relative to this resource's scene. If left empty, the ID is automatically generated when this resource is saved inside a PackedScene. If the resource is not inside a scene, this property is empty by default.

Note: When the PackedScene is saved, if multiple resources in the same scene use the same ID, only the earliest resource in the scene hierarchy keeps the original ID. The other resources are assigned new IDs from generate_scene_unique_id().

Note: Setting this property does not emit the changed signal.

Warning: When setting, the ID must only consist of letters, numbers, and underscores. Otherwise, it will fail and default to a randomly generated ID.

---

## Method Descriptions

RID _get_rid() virtual const 

Override this method to return a custom RID when get_rid() is called.

---

void _reset_state() virtual 

For resources that store state in non-exported properties, such as via Object._validate_property() or Object._get_property_list(), this method must be implemented to clear them.

---

void _set_path_cache(path: String) virtual const 

Override this method to execute additional logic after set_path_cache() is called on this object.

---

void _setup_local_to_scene() virtual 

Override this method to customize the newly duplicated resource created from PackedScene.instantiate(), if the original's resource_local_to_scene is set to true.

Example: Set a random damage value to every local resource from an instantiated scene:

```gdscript
extends Resource
var damage = 0
func _setup_local_to_scene():
    damage = randi_range(10, 40)
```

---

Error copy_from_resource(resource: Resource) 

Copies the data from resource into this resource. Both resources must share the same class.

---

Resource duplicate(deep: bool = false) const 

Duplicates this resource, returning a new resource with its exported or @GlobalScope.PROPERTY_USAGE_STORAGE properties copied from the original.

If deep is false, a shallow copy is returned: nested Array, Dictionary, and Resource properties are not duplicated and are shared with the original resource.

If deep is true, a deep copy is returned: all nested arrays, dictionaries, and packed arrays are also duplicated (recursively). Any Resource found inside will only be duplicated if it's local, like DEEP_DUPLICATE_INTERNAL used with duplicate_deep().

The following exceptions apply:

- Subresource properties with the @GlobalScope.PROPERTY_USAGE_ALWAYS_DUPLICATE flag are always duplicated (recursively or not, depending on deep).
- Subresource properties with the @GlobalScope.PROPERTY_USAGE_NEVER_DUPLICATE flag are never duplicated.

Note: For custom resources, this method will fail if Object._init() has been defined with required parameters.

Note: When duplicating with deep set to true, each resource found, including the one on which this method is called, will be only duplicated once and referenced as many times as needed in the duplicate. For instance, if you are duplicating resource A that happens to have resource B referenced twice, you'll get a new resource A' referencing a new resource B' twice.

---

Resource duplicate_deep(deep_subresources_mode: DeepDuplicateMode = 1) const 

Duplicates this resource, deeply, like duplicate() when passing true, with extra control over how subresources are handled.

---

void emit_changed() 

Emits the changed signal. This method is called automatically for some built-in resources.

Note: For custom resources, it's recommended to call this method whenever a meaningful change occurs, such as a modified property. This ensures that custom Objects depending on the resource are properly updated.

```gdscript
var damage:
    set(new_value):
        if damage != new_value:
            damage = new_value
            emit_changed()
```

---

String generate_scene_unique_id() static 

Generates a unique identifier for a resource to be contained inside a PackedScene, based on the current date, time, and a random value. The returned string is only composed of letters (a to y) and numbers (0 to 8). See also resource_scene_unique_id.

---

String get_id_for_path(path: String) const 

From the internal cache for scene-unique IDs, returns the ID of this resource for the scene at path. If there is no entry, an empty string is returned. Useful to keep scene-unique IDs the same when implementing a VCS-friendly custom resource format by extending ResourceFormatLoader and ResourceFormatSaver.

Note: This method is only implemented when running in an editor context. At runtime, it returns an empty string.

---

Node get_local_scene() const 

If resource_local_to_scene is set to true and the resource has been loaded from a PackedScene instantiation, returns the root Node of the scene where this resource is used. Otherwise, returns null.

---

RID get_rid() const 

Returns the RID of this resource (or an empty RID). Many resources (such as Texture2D, Mesh, and so on) are high-level abstractions of resources stored in a specialized server (DisplayServer, RenderingServer, etc.), so this function will return the original RID.

---

bool is_built_in() const 

Returns true if the resource is saved on disk as a part of another resource's file.

---

void reset_state() 

Makes the resource clear its non-exported properties. See also _reset_state(). Useful when implementing a custom resource format by extending ResourceFormatLoader and ResourceFormatSaver.

---

void set_id_for_path(path: String, id: String) 

In the internal cache for scene-unique IDs, sets the ID of this resource to id for the scene at path. If id is empty, the cache entry for path is cleared. Useful to keep scene-unique IDs the same when implementing a VCS-friendly custom resource format by extending ResourceFormatLoader and ResourceFormatSaver.

Note: This method is only implemented when running in an editor context.

---

void set_path_cache(path: String) 

Sets the resource's path to path without involving the resource cache. Useful for handling CacheMode values when implementing a custom resource format by extending ResourceFormatLoader and ResourceFormatSaver.

---

void setup_local_to_scene() 

Deprecated: This method should only be called internally.

Calls _setup_local_to_scene(). If resource_local_to_scene is set to true, this method is automatically called from PackedScene.instantiate() by the newly duplicated resource within the scene instance.

---

void take_over_path(path: String) 

Sets the resource_path to path, potentially overriding an existing cache entry for this path. Further attempts to load an overridden resource by path will instead return this resource.
# AnimatedTexture

Deprecated: This class does not work properly in current versions and may be removed in the future. There is currently no equivalent workaround.

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Proxy texture for simple frame-based animations.

## Description

AnimatedTexture is a resource format for frame-based animations, where multiple textures can be chained automatically with a predefined delay for each frame. Unlike AnimationPlayer or AnimatedSprite2D, it isn't a Node, but has the advantage of being usable anywhere a Texture2D resource can be used, e.g. in a TileSet.

The playback of the animation is controlled by the speed_scale property, as well as each frame's duration (see set_frame_duration()). The animation loops, i.e. it will restart at frame 0 automatically after playing the last frame.

AnimatedTexture currently requires all frame textures to have the same size, otherwise the bigger ones will be cropped to match the smallest one.

Note: AnimatedTexture doesn't support using AtlasTextures. Each frame needs to be a separate Texture2D.

Warning: The current implementation is not efficient for the modern renderers.

## Properties

int | current_frame |
int | frames | 1
bool | one_shot | false
bool | pause | false
bool | resource_local_to_scene | false (overrides Resource)
float | speed_scale | 1.0

## Methods

float | get_frame_duration(frame: int) const
Texture2D | get_frame_texture(frame: int) const
void | set_frame_duration(frame: int, duration: float)
void | set_frame_texture(frame: int, texture: Texture2D)

---

## Constants

MAX_FRAMES = 256 

The maximum number of frames supported by AnimatedTexture. If you need more frames in your animation, use AnimationPlayer or AnimatedSprite2D.

---

## Property Descriptions

int current_frame 

- void set_current_frame(value: int)
- int get_current_frame()

Sets the currently visible frame of the texture. Setting this frame while playing resets the current frame time, so the newly selected frame plays for its whole configured frame duration.

---

int frames = 1 

- void set_frames(value: int)
- int get_frames()

Number of frames to use in the animation. While you can create the frames independently with set_frame_texture(), you need to set this value for the animation to take new frames into account. The maximum number of frames is MAX_FRAMES.

---

bool one_shot = false 

- void set_one_shot(value: bool)
- bool get_one_shot()

If true, the animation will only play once and will not loop back to the first frame after reaching the end. Note that reaching the end will not set pause to true.

---

bool pause = false 

- void set_pause(value: bool)
- bool get_pause()

If true, the animation will pause where it currently is (i.e. at current_frame). The animation will continue from where it was paused when changing this property to false.

---

float speed_scale = 1.0 

- void set_speed_scale(value: float)
- float get_speed_scale()

The animation speed is multiplied by this value. If set to a negative value, the animation is played in reverse.

---

## Method Descriptions

float get_frame_duration(frame: int) const 

Returns the given frame's duration, in seconds.

---

Texture2D get_frame_texture(frame: int) const 

Returns the given frame's Texture2D.

---

void set_frame_duration(frame: int, duration: float) 

Sets the duration of any given frame. The final duration is affected by the speed_scale. If set to 0, the frame is skipped during playback.

---

void set_frame_texture(frame: int, texture: Texture2D) 

Assigns a Texture2D to the given frame. Frame IDs start at 0, so the first frame has ID 0, and the last frame of the animation has ID frames - 1.

You can define any number of textures up to MAX_FRAMES, but keep in mind that only frames from 0 to frames - 1 will be part of the animation.
# Animation

Inherits: Resource < RefCounted < Object

Holds data that can be used to animate anything in the engine.

## Description

This resource holds data that can be used to animate anything in the engine. Animations are divided into tracks and each track must be linked to a node. The state of that node can be changed through time, by adding timed keys (events) to the track.

```
# This creates an animation that makes the node "Enemy" move to the right by
# 100 pixels in 2.0 seconds.
var animation = Animation.new()
var track_index = animation.add_track(Animation.TYPE_VALUE)
animation.track_set_path(track_index, "Enemy:position:x")
animation.track_insert_key(track_index, 0.0, 0)
animation.track_insert_key(track_index, 2.0, 100)
animation.length = 2.0
```

```
// This creates an animation that makes the node "Enemy" move to the right by
// 100 pixels in 2.0 seconds.
var animation = new Animation();
int trackIndex = animation.AddTrack(Animation.TrackType.Value);
animation.TrackSetPath(trackIndex, "Enemy:position:x");
animation.TrackInsertKey(trackIndex, 0.0f, 0);
animation.TrackInsertKey(trackIndex, 2.0f, 100);
animation.Length = 2.0f;
```

Animations are just data containers, and must be added to nodes such as an AnimationPlayer to be played back. Animation tracks have different types, each with its own set of dedicated methods. Check TrackType to see available types.

Note: For 3D position/rotation/scale, using the dedicated TYPE_POSITION_3D, TYPE_ROTATION_3D and TYPE_SCALE_3D track types instead of TYPE_VALUE is recommended for performance reasons.

## Tutorials

- Animation documentation index

## Properties

bool | capture_included | false
float | length | 1.0
LoopMode | loop_mode | 0
float | step | 0.033333335

## Methods

void | add_marker(name: StringName, time: float)
int | add_track(type: TrackType, at_position: int = -1)
StringName | animation_track_get_key_animation(track_idx: int, key_idx: int) const
int | animation_track_insert_key(track_idx: int, time: float, animation: StringName)
void | animation_track_set_key_animation(track_idx: int, key_idx: int, animation: StringName)
float | audio_track_get_key_end_offset(track_idx: int, key_idx: int) const
float | audio_track_get_key_start_offset(track_idx: int, key_idx: int) const
Resource | audio_track_get_key_stream(track_idx: int, key_idx: int) const
int | audio_track_insert_key(track_idx: int, time: float, stream: Resource, start_offset: float = 0, end_offset: float = 0)
bool | audio_track_is_use_blend(track_idx: int) const
void | audio_track_set_key_end_offset(track_idx: int, key_idx: int, offset: float)
void | audio_track_set_key_start_offset(track_idx: int, key_idx: int, offset: float)
void | audio_track_set_key_stream(track_idx: int, key_idx: int, stream: Resource)
void | audio_track_set_use_blend(track_idx: int, enable: bool)
Vector2 | bezier_track_get_key_in_handle(track_idx: int, key_idx: int) const
Vector2 | bezier_track_get_key_out_handle(track_idx: int, key_idx: int) const
float | bezier_track_get_key_value(track_idx: int, key_idx: int) const
int | bezier_track_insert_key(track_idx: int, time: float, value: float, in_handle: Vector2 = Vector2(0, 0), out_handle: Vector2 = Vector2(0, 0))
float | bezier_track_interpolate(track_idx: int, time: float) const
void | bezier_track_set_key_in_handle(track_idx: int, key_idx: int, in_handle: Vector2, balanced_value_time_ratio: float = 1.0)
void | bezier_track_set_key_out_handle(track_idx: int, key_idx: int, out_handle: Vector2, balanced_value_time_ratio: float = 1.0)
void | bezier_track_set_key_value(track_idx: int, key_idx: int, value: float)
int | blend_shape_track_insert_key(track_idx: int, time: float, amount: float)
float | blend_shape_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const
void | clear()
void | compress(page_size: int = 8192, fps: int = 120, split_tolerance: float = 4.0)
void | copy_track(track_idx: int, to_animation: Animation)
int | find_track(path: NodePath, type: TrackType) const
StringName | get_marker_at_time(time: float) const
Color | get_marker_color(name: StringName) const
PackedStringArray | get_marker_names() const
float | get_marker_time(name: StringName) const
StringName | get_next_marker(time: float) const
StringName | get_prev_marker(time: float) const
int | get_track_count() const
bool | has_marker(name: StringName) const
StringName | method_track_get_name(track_idx: int, key_idx: int) const
Array | method_track_get_params(track_idx: int, key_idx: int) const
void | optimize(allowed_velocity_err: float = 0.01, allowed_angular_err: float = 0.01, precision: int = 3)
int | position_track_insert_key(track_idx: int, time: float, position: Vector3)
Vector3 | position_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const
void | remove_marker(name: StringName)
void | remove_track(track_idx: int)
int | rotation_track_insert_key(track_idx: int, time: float, rotation: Quaternion)
Quaternion | rotation_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const
int | scale_track_insert_key(track_idx: int, time: float, scale: Vector3)
Vector3 | scale_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const
void | set_marker_color(name: StringName, color: Color)
int | track_find_key(track_idx: int, time: float, find_mode: FindMode = 0, limit: bool = false, backward: bool = false) const
bool | track_get_interpolation_loop_wrap(track_idx: int) const
InterpolationType | track_get_interpolation_type(track_idx: int) const
int | track_get_key_count(track_idx: int) const
float | track_get_key_time(track_idx: int, key_idx: int) const
float | track_get_key_transition(track_idx: int, key_idx: int) const
Variant | track_get_key_value(track_idx: int, key_idx: int) const
NodePath | track_get_path(track_idx: int) const
TrackType | track_get_type(track_idx: int) const
int | track_insert_key(track_idx: int, time: float, key: Variant, transition: float = 1)
bool | track_is_compressed(track_idx: int) const
bool | track_is_enabled(track_idx: int) const
bool | track_is_imported(track_idx: int) const
void | track_move_down(track_idx: int)
void | track_move_to(track_idx: int, to_idx: int)
void | track_move_up(track_idx: int)
void | track_remove_key(track_idx: int, key_idx: int)
void | track_remove_key_at_time(track_idx: int, time: float)
void | track_set_enabled(track_idx: int, enabled: bool)
void | track_set_imported(track_idx: int, imported: bool)
void | track_set_interpolation_loop_wrap(track_idx: int, interpolation: bool)
void | track_set_interpolation_type(track_idx: int, interpolation: InterpolationType)
void | track_set_key_time(track_idx: int, key_idx: int, time: float)
void | track_set_key_transition(track_idx: int, key_idx: int, transition: float)
void | track_set_key_value(track_idx: int, key: int, value: Variant)
void | track_set_path(track_idx: int, path: NodePath)
void | track_swap(track_idx: int, with_idx: int)
UpdateMode | value_track_get_update_mode(track_idx: int) const
Variant | value_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const
void | value_track_set_update_mode(track_idx: int, mode: UpdateMode)

---

## Enumerations

enum TrackType
TrackType TYPE_VALUE = 0

Value tracks set values in node properties, but only those which can be interpolated. For 3D position/rotation/scale, using the dedicated TYPE_POSITION_3D, TYPE_ROTATION_3D and TYPE_SCALE_3D track types instead of TYPE_VALUE is recommended for performance reasons.

TrackType TYPE_POSITION_3D = 1

3D position track (values are stored in Vector3s).

TrackType TYPE_ROTATION_3D = 2

3D rotation track (values are stored in Quaternions).

TrackType TYPE_SCALE_3D = 3

3D scale track (values are stored in Vector3s).

TrackType TYPE_BLEND_SHAPE = 4

Blend shape track.

TrackType TYPE_METHOD = 5

Method tracks call functions with given arguments per key.

TrackType TYPE_BEZIER = 6

Bezier tracks are used to interpolate a value using custom curves. They can also be used to animate sub-properties of vectors and colors (e.g. alpha value of a Color).

TrackType TYPE_AUDIO = 7

Audio tracks are used to play an audio stream with either type of AudioStreamPlayer. The stream can be trimmed and previewed in the animation.

TrackType TYPE_ANIMATION = 8

Animation tracks play animations in other AnimationPlayer nodes.

---

enum InterpolationType
InterpolationType INTERPOLATION_NEAREST = 0

No interpolation (nearest value).

InterpolationType INTERPOLATION_LINEAR = 1

Linear interpolation.

InterpolationType INTERPOLATION_CUBIC = 2

Cubic interpolation. This looks smoother than linear interpolation, but is more expensive to interpolate. Stick to INTERPOLATION_LINEAR for complex 3D animations imported from external software, even if it requires using a higher animation framerate in return.

InterpolationType INTERPOLATION_LINEAR_ANGLE = 3

Linear interpolation with shortest path rotation.

Note: The result value is always normalized and may not match the key value.

InterpolationType INTERPOLATION_CUBIC_ANGLE = 4

Cubic interpolation with shortest path rotation.

Note: The result value is always normalized and may not match the key value.

---

enum UpdateMode
UpdateMode UPDATE_CONTINUOUS = 0

Update between keyframes and hold the value.

UpdateMode UPDATE_DISCRETE = 1

Update at the keyframes.

UpdateMode UPDATE_CAPTURE = 2

Same as UPDATE_CONTINUOUS but works as a flag to capture the value of the current object and perform interpolation in some methods. See also AnimationMixer.capture(), AnimationPlayer.playback_auto_capture, and AnimationPlayer.play_with_capture().

---

enum LoopMode
LoopMode LOOP_NONE = 0

At both ends of the animation, the animation will stop playing.

LoopMode LOOP_LINEAR = 1

At both ends of the animation, the animation will be repeated without changing the playback direction.

LoopMode LOOP_PINGPONG = 2

Repeats playback and reverse playback at both ends of the animation.

---

enum LoopedFlag
LoopedFlag LOOPED_FLAG_NONE = 0

This flag indicates that the animation proceeds without any looping.

LoopedFlag LOOPED_FLAG_END = 1

This flag indicates that the animation has reached the end of the animation and just after loop processed.

LoopedFlag LOOPED_FLAG_START = 2

This flag indicates that the animation has reached the start of the animation and just after loop processed.

---

enum FindMode
FindMode FIND_MODE_NEAREST = 0

Finds the nearest time key.

FindMode FIND_MODE_APPROX = 1

Finds only the key with approximating the time.

FindMode FIND_MODE_EXACT = 2

Finds only the key with matching the time.

---

## Property Descriptions

bool capture_included = false 

- bool is_capture_included()

Returns true if the capture track is included. This is a cached readonly value for performance.

---

float length = 1.0 

- void set_length(value: float)
- float get_length()

The total length of the animation (in seconds).

Note: Length is not delimited by the last key, as this one may be before or after the end to ensure correct interpolation and looping.

---

LoopMode loop_mode = 0 

- void set_loop_mode(value: LoopMode)
- LoopMode get_loop_mode()

Determines the behavior of both ends of the animation timeline during animation playback. This indicates whether and how the animation should be restarted, and is also used to correctly interpolate animation cycles.

---

float step = 0.033333335 

- void set_step(value: float)
- float get_step()

The animation step value.

---

## Method Descriptions

void add_marker(name: StringName, time: float) 

Adds a marker to this Animation.

---

int add_track(type: TrackType, at_position: int = -1) 

Adds a track to the Animation.

---

StringName animation_track_get_key_animation(track_idx: int, key_idx: int) const 

Returns the animation name at the key identified by key_idx. The track_idx must be the index of an Animation Track.

---

int animation_track_insert_key(track_idx: int, time: float, animation: StringName) 

Inserts a key with value animation at the given time (in seconds). The track_idx must be the index of an Animation Track.

---

void animation_track_set_key_animation(track_idx: int, key_idx: int, animation: StringName) 

Sets the key identified by key_idx to value animation. The track_idx must be the index of an Animation Track.

---

float audio_track_get_key_end_offset(track_idx: int, key_idx: int) const 

Returns the end offset of the key identified by key_idx. The track_idx must be the index of an Audio Track.

End offset is the number of seconds cut off at the ending of the audio stream.

---

float audio_track_get_key_start_offset(track_idx: int, key_idx: int) const 

Returns the start offset of the key identified by key_idx. The track_idx must be the index of an Audio Track.

Start offset is the number of seconds cut off at the beginning of the audio stream.

---

Resource audio_track_get_key_stream(track_idx: int, key_idx: int) const 

Returns the audio stream of the key identified by key_idx. The track_idx must be the index of an Audio Track.

---

int audio_track_insert_key(track_idx: int, time: float, stream: Resource, start_offset: float = 0, end_offset: float = 0) 

Inserts an Audio Track key at the given time in seconds. The track_idx must be the index of an Audio Track.

stream is the AudioStream resource to play. start_offset is the number of seconds cut off at the beginning of the audio stream, while end_offset is at the ending.

---

bool audio_track_is_use_blend(track_idx: int) const 

Returns true if the track at track_idx will be blended with other animations.

---

void audio_track_set_key_end_offset(track_idx: int, key_idx: int, offset: float) 

Sets the end offset of the key identified by key_idx to value offset. The track_idx must be the index of an Audio Track.

---

void audio_track_set_key_start_offset(track_idx: int, key_idx: int, offset: float) 

Sets the start offset of the key identified by key_idx to value offset. The track_idx must be the index of an Audio Track.

---

void audio_track_set_key_stream(track_idx: int, key_idx: int, stream: Resource) 

Sets the stream of the key identified by key_idx to value stream. The track_idx must be the index of an Audio Track.

---

void audio_track_set_use_blend(track_idx: int, enable: bool) 

Sets whether the track will be blended with other animations. If true, the audio playback volume changes depending on the blend value.

---

Vector2 bezier_track_get_key_in_handle(track_idx: int, key_idx: int) const 

Returns the in handle of the key identified by key_idx. The track_idx must be the index of a Bezier Track.

---

Vector2 bezier_track_get_key_out_handle(track_idx: int, key_idx: int) const 

Returns the out handle of the key identified by key_idx. The track_idx must be the index of a Bezier Track.

---

float bezier_track_get_key_value(track_idx: int, key_idx: int) const 

Returns the value of the key identified by key_idx. The track_idx must be the index of a Bezier Track.

---

int bezier_track_insert_key(track_idx: int, time: float, value: float, in_handle: Vector2 = Vector2(0, 0), out_handle: Vector2 = Vector2(0, 0)) 

Inserts a Bezier Track key at the given time in seconds. The track_idx must be the index of a Bezier Track.

in_handle is the left-side weight of the added Bezier curve point, out_handle is the right-side one, while value is the actual value at this point.

---

float bezier_track_interpolate(track_idx: int, time: float) const 

Returns the interpolated value at the given time (in seconds). The track_idx must be the index of a Bezier Track.

---

void bezier_track_set_key_in_handle(track_idx: int, key_idx: int, in_handle: Vector2, balanced_value_time_ratio: float = 1.0) 

Sets the in handle of the key identified by key_idx to value in_handle. The track_idx must be the index of a Bezier Track.

---

void bezier_track_set_key_out_handle(track_idx: int, key_idx: int, out_handle: Vector2, balanced_value_time_ratio: float = 1.0) 

Sets the out handle of the key identified by key_idx to value out_handle. The track_idx must be the index of a Bezier Track.

---

void bezier_track_set_key_value(track_idx: int, key_idx: int, value: float) 

Sets the value of the key identified by key_idx to the given value. The track_idx must be the index of a Bezier Track.

---

int blend_shape_track_insert_key(track_idx: int, time: float, amount: float) 

Inserts a key in a given blend shape track. Returns the key index.

---

float blend_shape_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const 

Returns the interpolated blend shape value at the given time (in seconds). The track_idx must be the index of a blend shape track.

---

void clear() 

Clear the animation (clear all tracks and reset all).

---

void compress(page_size: int = 8192, fps: int = 120, split_tolerance: float = 4.0) 

Compress the animation and all its tracks in-place. This will make track_is_compressed() return true once called on this Animation. Compressed tracks require less memory to be played, and are designed to be used for complex 3D animations (such as cutscenes) imported from external 3D software. Compression is lossy, but the difference is usually not noticeable in real world conditions.

Note: Compressed tracks have various limitations (such as not being editable from the editor), so only use compressed animations if you actually need them.

---

void copy_track(track_idx: int, to_animation: Animation) 

Adds a new track to to_animation that is a copy of the given track from this animation.

---

int find_track(path: NodePath, type: TrackType) const 

Returns the index of the specified track. If the track is not found, return -1.

---

StringName get_marker_at_time(time: float) const 

Returns the name of the marker located at the given time.

---

Color get_marker_color(name: StringName) const 

Returns the given marker's color.

---

PackedStringArray get_marker_names() const 

Returns every marker in this Animation, sorted ascending by time.

---

float get_marker_time(name: StringName) const 

Returns the given marker's time.

---

StringName get_next_marker(time: float) const 

Returns the closest marker that comes after the given time. If no such marker exists, an empty string is returned.

---

StringName get_prev_marker(time: float) const 

Returns the closest marker that comes before the given time. If no such marker exists, an empty string is returned.

---

int get_track_count() const 

Returns the amount of tracks in the animation.

---

bool has_marker(name: StringName) const 

Returns true if this Animation contains a marker with the given name.

---

StringName method_track_get_name(track_idx: int, key_idx: int) const 

Returns the method name of a method track.

---

Array method_track_get_params(track_idx: int, key_idx: int) const 

Returns the arguments values to be called on a method track for a given key in a given track.

---

void optimize(allowed_velocity_err: float = 0.01, allowed_angular_err: float = 0.01, precision: int = 3) 

Optimize the animation and all its tracks in-place. This will preserve only as many keys as are necessary to keep the animation within the specified bounds.

---

int position_track_insert_key(track_idx: int, time: float, position: Vector3) 

Inserts a key in a given 3D position track. Returns the key index.

---

Vector3 position_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const 

Returns the interpolated position value at the given time (in seconds). The track_idx must be the index of a 3D position track.

---

void remove_marker(name: StringName) 

Removes the marker with the given name from this Animation.

---

void remove_track(track_idx: int) 

Removes a track by specifying the track index.

---

int rotation_track_insert_key(track_idx: int, time: float, rotation: Quaternion) 

Inserts a key in a given 3D rotation track. Returns the key index.

---

Quaternion rotation_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const 

Returns the interpolated rotation value at the given time (in seconds). The track_idx must be the index of a 3D rotation track.

---

int scale_track_insert_key(track_idx: int, time: float, scale: Vector3) 

Inserts a key in a given 3D scale track. Returns the key index.

---

Vector3 scale_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const 

Returns the interpolated scale value at the given time (in seconds). The track_idx must be the index of a 3D scale track.

---

void set_marker_color(name: StringName, color: Color) 

Sets the given marker's color.

---

int track_find_key(track_idx: int, time: float, find_mode: FindMode = 0, limit: bool = false, backward: bool = false) const 

Finds the key index by time in a given track. Optionally, only find it if the approx/exact time is given.

If limit is true, it does not return keys outside the animation range.

If backward is true, the direction is reversed in methods that rely on one directional processing.

For example, in case find_mode is FIND_MODE_NEAREST, if there is no key in the current position just after seeked, the first key found is retrieved by searching before the position, but if backward is true, the first key found is retrieved after the position.

---

bool track_get_interpolation_loop_wrap(track_idx: int) const 

Returns true if the track at track_idx wraps the interpolation loop. New tracks wrap the interpolation loop by default.

---

InterpolationType track_get_interpolation_type(track_idx: int) const 

Returns the interpolation type of a given track.

---

int track_get_key_count(track_idx: int) const 

Returns the number of keys in a given track.

---

float track_get_key_time(track_idx: int, key_idx: int) const 

Returns the time at which the key is located.

---

float track_get_key_transition(track_idx: int, key_idx: int) const 

Returns the transition curve (easing) for a specific key (see the built-in math function @GlobalScope.ease()).

---

Variant track_get_key_value(track_idx: int, key_idx: int) const 

Returns the value of a given key in a given track.

---

NodePath track_get_path(track_idx: int) const 

Gets the path of a track. For more information on the path format, see track_set_path().

---

TrackType track_get_type(track_idx: int) const 

Gets the type of a track.

---

int track_insert_key(track_idx: int, time: float, key: Variant, transition: float = 1) 

Inserts a generic key in a given track. Returns the key index.

---

bool track_is_compressed(track_idx: int) const 

Returns true if the track is compressed, false otherwise. See also compress().

---

bool track_is_enabled(track_idx: int) const 

Returns true if the track at index track_idx is enabled.

---

bool track_is_imported(track_idx: int) const 

Returns true if the given track is imported. Else, return false.

---

void track_move_down(track_idx: int) 

Moves a track down.

---

void track_move_to(track_idx: int, to_idx: int) 

Changes the index position of track track_idx to the one defined in to_idx.

---

void track_move_up(track_idx: int) 

Moves a track up.

---

void track_remove_key(track_idx: int, key_idx: int) 

Removes a key by index in a given track.

---

void track_remove_key_at_time(track_idx: int, time: float) 

Removes a key at time in a given track.

---

void track_set_enabled(track_idx: int, enabled: bool) 

Enables/disables the given track. Tracks are enabled by default.

---

void track_set_imported(track_idx: int, imported: bool) 

Sets the given track as imported or not.

---

void track_set_interpolation_loop_wrap(track_idx: int, interpolation: bool) 

If true, the track at track_idx wraps the interpolation loop.

---

void track_set_interpolation_type(track_idx: int, interpolation: InterpolationType) 

Sets the interpolation type of a given track.

---

void track_set_key_time(track_idx: int, key_idx: int, time: float) 

Sets the time of an existing key.

---

void track_set_key_transition(track_idx: int, key_idx: int, transition: float) 

Sets the transition curve (easing) for a specific key (see the built-in math function @GlobalScope.ease()).

---

void track_set_key_value(track_idx: int, key: int, value: Variant) 

Sets the value of an existing key.

---

void track_set_path(track_idx: int, path: NodePath) 

Sets the path of a track. Paths must be valid scene-tree paths to a node and must be specified starting from the AnimationMixer.root_node that will reproduce the animation. Tracks that control properties or bones must append their name after the path, separated by ":".

For example, "character/skeleton:ankle" or "character/mesh:transform/local".

---

void track_swap(track_idx: int, with_idx: int) 

Swaps the track track_idx's index position with the track with_idx.

---

UpdateMode value_track_get_update_mode(track_idx: int) const 

Returns the update mode of a value track.

---

Variant value_track_interpolate(track_idx: int, time_sec: float, backward: bool = false) const 

Returns the interpolated value at the given time (in seconds). The track_idx must be the index of a value track.

A backward mainly affects the direction of key retrieval of the track with UPDATE_DISCRETE converted by AnimationMixer.ANIMATION_CALLBACK_MODE_DISCRETE_FORCE_CONTINUOUS to match the result with track_find_key().

---

void value_track_set_update_mode(track_idx: int, mode: UpdateMode) 

Sets the update mode of a value track.
# AnimationLibrary

Inherits: Resource < RefCounted < Object

Container for Animation resources.

## Description

An animation library stores a set of animations accessible through StringName keys, for use with AnimationPlayer nodes.

## Tutorials

- Animation tutorial index

## Methods

Error | add_animation(name: StringName, animation: Animation)
Animation | get_animation(name: StringName) const
Array[StringName] | get_animation_list() const
int | get_animation_list_size() const
bool | has_animation(name: StringName) const
void | remove_animation(name: StringName)
void | rename_animation(name: StringName, newname: StringName)

---

## Signals

animation_added(anim_name: StringName) 

Emitted when an Animation is added, under the key anim_name.

---

animation_changed(anim_name: StringName) 

Emitted when there's a change in one of the animations, e.g. tracks are added, moved or have changed paths. anim_name is the key of the animation that was changed.

See also Resource.changed, which this acts as a relay for.

---

animation_removed(anim_name: StringName) 

Emitted when an Animation stored with the key anim_name is removed.

---

animation_renamed(old_name: StringName, new_name: StringName) 

Emitted when the key for an Animation is changed, from old_name to new_name.

---

## Method Descriptions

Error add_animation(name: StringName, animation: Animation) 

Adds the animation to the library, accessible by the key name.

---

Animation get_animation(name: StringName) const 

Returns the Animation with the key name. If the animation does not exist, null is returned and an error is logged.

---

Array[StringName] get_animation_list() const 

Returns the keys for the Animations stored in the library.

---

int get_animation_list_size() const 

Returns the key count for the Animations stored in the library.

---

bool has_animation(name: StringName) const 

Returns true if the library stores an Animation with name as the key.

---

void remove_animation(name: StringName) 

Removes the Animation with the key name.

---

void rename_animation(name: StringName, newname: StringName) 

Changes the key of the Animation associated with the key name to newname.
# AnimationNode

Inherits: Resource < RefCounted < Object

Inherited By: AnimationNodeExtension, AnimationNodeOutput, AnimationNodeSync, AnimationNodeTimeScale, AnimationNodeTimeSeek, AnimationRootNode

Base class for AnimationTree nodes. Not related to scene nodes.

## Description

Base resource for AnimationTree nodes. In general, it's not used directly, but you can create custom ones with custom blending formulas.

Inherit this when creating animation nodes mainly for use in AnimationNodeBlendTree, otherwise AnimationRootNode should be used instead.

You can access the time information as read-only parameter which is processed and stored in the previous frame for all nodes except AnimationNodeOutput.

Note: If multiple inputs exist in the AnimationNode, which time information takes precedence depends on the type of AnimationNode.

```gdscript
var current_length = $AnimationTree["parameters/AnimationNodeName/current_length"]
var current_position = $AnimationTree["parameters/AnimationNodeName/current_position"]
var current_delta = $AnimationTree["parameters/AnimationNodeName/current_delta"]
```

## Tutorials

- Using AnimationTree

## Properties

bool | filter_enabled

## Methods

String | _get_caption() virtual const
AnimationNode | _get_child_by_name(name: StringName) virtual const
Dictionary | _get_child_nodes() virtual const
Variant | _get_parameter_default_value(parameter: StringName) virtual const
Array | _get_parameter_list() virtual const
bool | _has_filter() virtual const
bool | _is_parameter_read_only(parameter: StringName) virtual const
float | _process(time: float, seek: bool, is_external_seeking: bool, test_only: bool) virtual
bool | add_input(name: String)
void | blend_animation(animation: StringName, time: float, delta: float, seeked: bool, is_external_seeking: bool, blend: float, looped_flag: LoopedFlag = 0)
float | blend_input(input_index: int, time: float, seek: bool, is_external_seeking: bool, blend: float, filter: FilterAction = 0, sync: bool = true, test_only: bool = false)
float | blend_node(name: StringName, node: AnimationNode, time: float, seek: bool, is_external_seeking: bool, blend: float, filter: FilterAction = 0, sync: bool = true, test_only: bool = false)
int | find_input(name: String) const
int | get_input_count() const
String | get_input_name(input: int) const
Variant | get_parameter(name: StringName) const
int | get_processing_animation_tree_instance_id() const
bool | is_path_filtered(path: NodePath) const
bool | is_process_testing() const
void | remove_input(index: int)
void | set_filter_path(path: NodePath, enable: bool)
bool | set_input_name(input: int, name: String)
void | set_parameter(name: StringName, value: Variant)

---

## Signals

animation_node_removed(object_id: int, node_name: String) 

Emitted by nodes that inherit from this class and that have an internal tree when one of their animation nodes removes. The animation nodes that emit this signal are AnimationNodeBlendSpace1D, AnimationNodeBlendSpace2D, AnimationNodeStateMachine, and AnimationNodeBlendTree.

---

animation_node_renamed(object_id: int, old_name: String, new_name: String) 

Emitted by nodes that inherit from this class and that have an internal tree when one of their animation node names changes. The animation nodes that emit this signal are AnimationNodeBlendSpace1D, AnimationNodeBlendSpace2D, AnimationNodeStateMachine, and AnimationNodeBlendTree.

---

node_updated(object_id: int) 

Experimental: This signal may be changed or removed in future versions.

Emitted by AnimationNodeAnimation when its AnimationNodeAnimation.animation resource is changed, or by AnimationNodeBlendTree when its connections change.

---

tree_changed() 

Emitted by nodes that inherit from this class and that have an internal tree when one of their animation nodes changes. The animation nodes that emit this signal are AnimationNodeBlendSpace1D, AnimationNodeBlendSpace2D, AnimationNodeStateMachine, AnimationNodeBlendTree and AnimationNodeTransition.

---

## Enumerations

enum FilterAction
FilterAction FILTER_IGNORE = 0

Do not use filtering.

FilterAction FILTER_PASS = 1

Paths matching the filter will be allowed to pass.

FilterAction FILTER_STOP = 2

Paths matching the filter will be discarded.

FilterAction FILTER_BLEND = 3

Paths matching the filter will be blended (by the blend value).

---

## Property Descriptions

bool filter_enabled 

- void set_filter_enabled(value: bool)
- bool is_filter_enabled()

If true, filtering is enabled.

---

## Method Descriptions

String _get_caption() virtual const 

When inheriting from AnimationRootNode, implement this virtual method to override the text caption for this animation node.

---

AnimationNode _get_child_by_name(name: StringName) virtual const 

When inheriting from AnimationRootNode, implement this virtual method to return a child animation node by its name.

---

Dictionary _get_child_nodes() virtual const 

When inheriting from AnimationRootNode, implement this virtual method to return all child animation nodes in order as a name: node dictionary.

---

Variant _get_parameter_default_value(parameter: StringName) virtual const 

When inheriting from AnimationRootNode, implement this virtual method to return the default value of a parameter. Parameters are custom local memory used for your animation nodes, given a resource can be reused in multiple trees.

---

Array _get_parameter_list() virtual const 

When inheriting from AnimationRootNode, implement this virtual method to return a list of the properties on this animation node. Parameters are custom local memory used for your animation nodes, given a resource can be reused in multiple trees. Format is similar to Object.get_property_list().

---

bool _has_filter() virtual const 

When inheriting from AnimationRootNode, implement this virtual method to return whether the blend tree editor should display filter editing on this animation node.

---

bool _is_parameter_read_only(parameter: StringName) virtual const 

When inheriting from AnimationRootNode, implement this virtual method to return whether the parameter is read-only. Parameters are custom local memory used for your animation nodes, given a resource can be reused in multiple trees.

---

float _process(time: float, seek: bool, is_external_seeking: bool, test_only: bool) virtual 

Deprecated: Currently this is mostly useless as there is a lack of many APIs to extend AnimationNode by GDScript. It is planned that a more flexible API using structures will be provided in the future.

When inheriting from AnimationRootNode, implement this virtual method to run some code when this animation node is processed. The time parameter is a relative delta, unless seek is true, in which case it is absolute.

Here, call the blend_input(), blend_node() or blend_animation() functions. You can also use get_parameter() and set_parameter() to modify local memory.

This function should return the delta.

---

bool add_input(name: String) 

Adds an input to the animation node. This is only useful for animation nodes created for use in an AnimationNodeBlendTree. If the addition fails, returns false.

---

void blend_animation(animation: StringName, time: float, delta: float, seeked: bool, is_external_seeking: bool, blend: float, looped_flag: LoopedFlag = 0) 

Blends an animation by blend amount (name must be valid in the linked AnimationPlayer). A time and delta may be passed, as well as whether seeked happened.

A looped_flag is used by internal processing immediately after the loop.

---

float blend_input(input_index: int, time: float, seek: bool, is_external_seeking: bool, blend: float, filter: FilterAction = 0, sync: bool = true, test_only: bool = false) 

Blends an input. This is only useful for animation nodes created for an AnimationNodeBlendTree. The time parameter is a relative delta, unless seek is true, in which case it is absolute. A filter mode may be optionally passed.

---

float blend_node(name: StringName, node: AnimationNode, time: float, seek: bool, is_external_seeking: bool, blend: float, filter: FilterAction = 0, sync: bool = true, test_only: bool = false) 

Blend another animation node (in case this animation node contains child animation nodes). This function is only useful if you inherit from AnimationRootNode instead, otherwise editors will not display your animation node for addition.

---

int find_input(name: String) const 

Returns the input index which corresponds to name. If not found, returns -1.

---

int get_input_count() const 

Amount of inputs in this animation node, only useful for animation nodes that go into AnimationNodeBlendTree.

---

String get_input_name(input: int) const 

Gets the name of an input by index.

---

Variant get_parameter(name: StringName) const 

Gets the value of a parameter. Parameters are custom local memory used for your animation nodes, given a resource can be reused in multiple trees.

---

int get_processing_animation_tree_instance_id() const 

Returns the object id of the AnimationTree that owns this node.

Note: This method should only be called from within the AnimationNodeExtension._process_animation_node() method, and will return an invalid id otherwise.

---

bool is_path_filtered(path: NodePath) const 

Returns true if the given path is filtered.

---

bool is_process_testing() const 

Returns true if this animation node is being processed in test-only mode.

---

void remove_input(index: int) 

Removes an input, call this only when inactive.

---

void set_filter_path(path: NodePath, enable: bool) 

Adds or removes a path for the filter.

---

bool set_input_name(input: int, name: String) 

Sets the name of the input at the given input index. If the setting fails, returns false.

---

void set_parameter(name: StringName, value: Variant) 

Sets a custom parameter. These are used as local memory, because resources can be reused across the tree or scenes.
# AnimationNodeAdd2

Inherits: AnimationNodeSync < AnimationNode < Resource < RefCounted < Object

Blends two animations additively inside of an AnimationNodeBlendTree.

## Description

A resource to add to an AnimationNodeBlendTree. Blends two animations additively based on the amount value.

If the amount is greater than 1.0, the animation connected to "in" port is blended with the amplified animation connected to "add" port.

If the amount is less than 0.0, the animation connected to "in" port is blended with the inverted animation connected to "add" port.

## Tutorials

- Using AnimationTree
# AnimationNodeAdd3

Inherits: AnimationNodeSync < AnimationNode < Resource < RefCounted < Object

Blends two of three animations additively inside of an AnimationNodeBlendTree.

## Description

A resource to add to an AnimationNodeBlendTree. Blends two animations out of three additively out of three based on the amount value.

This animation node has three inputs:

- The base animation to add to
- A "-add" animation to blend with when the blend amount is negative
- A "+add" animation to blend with when the blend amount is positive

If the absolute value of the amount is greater than 1.0, the animation connected to "in" port is blended with the amplified animation connected to "-add"/"+add" port.

Note: The signs are only used to distinguish ports, and additive blending occurs based on absolute values always, meaning the animation of a "-add" port does not subtract from the animation of an "in" port.

## Tutorials

- Using AnimationTree
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]
# AnimationNodeAnimation

Inherits: AnimationRootNode < AnimationNode < Resource < RefCounted < Object

An input animation for an AnimationNodeBlendTree.

## Description

A resource to add to an AnimationNodeBlendTree. Only has one output port using the animation property. Used as an input for AnimationNodes that blend animations together.

## Tutorials

- Using AnimationTree
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

bool | advance_on_start | false
StringName | animation | &""
LoopMode | loop_mode |
PlayMode | play_mode | 0
float | start_offset |
bool | stretch_time_scale |
float | timeline_length |
bool | use_custom_timeline | false

---

## Enumerations

enum PlayMode
PlayMode PLAY_MODE_FORWARD = 0

Plays animation in forward direction.

PlayMode PLAY_MODE_BACKWARD = 1

Plays animation in backward direction.

---

## Property Descriptions

bool advance_on_start = false 

- void set_advance_on_start(value: bool)
- bool is_advance_on_start()

If true, on receiving a request to play an animation from the start, the first frame is not drawn, but only processed, and playback starts from the next frame.

See also the notes of AnimationPlayer.play().

---

StringName animation = &"" 

- void set_animation(value: StringName)
- StringName get_animation()

Animation to use as an output. It is one of the animations provided by AnimationTree.anim_player.

---

LoopMode loop_mode 

- void set_loop_mode(value: LoopMode)
- LoopMode get_loop_mode()

If use_custom_timeline is true, override the loop settings of the original Animation resource with the value.

Note: If the Animation.loop_mode isn't set to looping, the Animation.track_set_interpolation_loop_wrap() option will not be respected. If you cannot get the expected behavior, consider duplicating the Animation resource and changing the loop settings.

---

PlayMode play_mode = 0 

- void set_play_mode(value: PlayMode)
- PlayMode get_play_mode()

Determines the playback direction of the animation.

---

float start_offset 

- void set_start_offset(value: float)
- float get_start_offset()

If use_custom_timeline is true, offset the start position of the animation.

This is useful for adjusting which foot steps first in 3D walking animations.

---

bool stretch_time_scale 

- void set_stretch_time_scale(value: bool)
- bool is_stretching_time_scale()

If true, scales the time so that the length specified in timeline_length is one cycle.

This is useful for matching the periods of walking and running animations.

If false, the original animation length is respected. If you set the loop to loop_mode, the animation will loop in timeline_length.

---

float timeline_length 

- void set_timeline_length(value: float)
- float get_timeline_length()

The length of the custom timeline.

If stretch_time_scale is true, scales the animation to this length.

---

bool use_custom_timeline = false 

- void set_use_custom_timeline(value: bool)
- bool is_using_custom_timeline()

If true, AnimationNode provides an animation based on the Animation resource with some parameters adjusted.
# AnimationNodeBlend2

Inherits: AnimationNodeSync < AnimationNode < Resource < RefCounted < Object

Blends two animations linearly inside of an AnimationNodeBlendTree.

## Description

A resource to add to an AnimationNodeBlendTree. Blends two animations linearly based on the amount value.

In general, the blend value should be in the [0.0, 1.0] range. Values outside of this range can blend amplified or inverted animations, however, AnimationNodeAdd2 works better for this purpose.

## Tutorials

- Using AnimationTree
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]
# AnimationNodeBlend3

Inherits: AnimationNodeSync < AnimationNode < Resource < RefCounted < Object

Blends two of three animations linearly inside of an AnimationNodeBlendTree.

## Description

A resource to add to an AnimationNodeBlendTree. Blends two animations out of three linearly out of three based on the amount value.

This animation node has three inputs:

- The base animation to blend with
- A "-blend" animation to blend with when the blend amount is negative value
- A "+blend" animation to blend with when the blend amount is positive value

In general, the blend value should be in the [-1.0, 1.0] range. Values outside of this range can blend amplified animations, however, AnimationNodeAdd3 works better for this purpose.

## Tutorials

- Using AnimationTree
# AnimationNodeBlendSpace1D

Inherits: AnimationRootNode < AnimationNode < Resource < RefCounted < Object

A set of AnimationRootNodes placed on a virtual axis, crossfading between the two adjacent ones. Used by AnimationTree.

## Description

A resource used by AnimationNodeBlendTree.

AnimationNodeBlendSpace1D represents a virtual axis on which any type of AnimationRootNodes can be added using add_blend_point(). Outputs the linear blend of the two AnimationRootNodes adjacent to the current value.

You can set the extents of the axis with min_space and max_space.

## Tutorials

- Using AnimationTree

## Properties

BlendMode | blend_mode | 0
float | cyclic_length | 0.0
float | max_space | 1.0
float | min_space | -1.0
float | snap | 0.1
bool | sync |
SyncMode | sync_mode | 0
String | value_label | "value"

## Methods

void | add_blend_point(node: AnimationRootNode, pos: float, at_index: int = -1, name: StringName = &"")
int | find_blend_point_by_name(name: StringName) const
int | get_blend_point_count() const
StringName | get_blend_point_name(point: int) const
AnimationRootNode | get_blend_point_node(point: int) const
float | get_blend_point_position(point: int) const
void | remove_blend_point(point: int)
void | reorder_blend_point(from_index: int, to_index: int)
void | set_blend_point_name(point: int, name: StringName)
void | set_blend_point_node(point: int, node: AnimationRootNode)
void | set_blend_point_position(point: int, pos: float)

---

## Enumerations

enum BlendMode
BlendMode BLEND_MODE_INTERPOLATED = 0

The interpolation between animations is linear.

BlendMode BLEND_MODE_DISCRETE = 1

The blend space plays the animation of the animation node which blending position is closest to. Useful for frame-by-frame 2D animations.

BlendMode BLEND_MODE_DISCRETE_CARRY = 2

Similar to BLEND_MODE_DISCRETE, but starts the new animation at the last animation's playback position.

---

enum SyncMode
SyncMode SYNC_MODE_NONE = 0

Inactive animations are frozen and do not advance.

SyncMode SYNC_MODE_INDEPENDENT = 1

Inactive animations advance with a weight of 0. This is equivalent to the previous sync = true behavior.

SyncMode SYNC_MODE_CYCLIC_MUTABLE = 2

All animations are time-scaled so they stay in sync, with the cycle length dynamically computed from active blend weights. This is self-normalizing: a solo animation plays at normal speed.

Note: If you apply AnimationNodeTimeSeek to the result when handling animations of different lengths, synchronization will be broken. In such cases, it is recommended to use AnimationNodeAnimation.use_custom_timeline to align the animation lengths.

SyncMode SYNC_MODE_CYCLIC_CONSTANT = 3

All animations are time-scaled so they complete one cycle in cyclic_length seconds, keeping them in sync regardless of their individual lengths.

Note: If you apply AnimationNodeTimeSeek to the result when handling animations of different lengths, synchronization will be broken. In such cases, it is recommended to use AnimationNodeAnimation.use_custom_timeline to align the animation lengths.

---

## Property Descriptions

BlendMode blend_mode = 0 

- void set_blend_mode(value: BlendMode)
- BlendMode get_blend_mode()

Controls the interpolation between animations.

---

float cyclic_length = 0.0 

- void set_cyclic_length(value: float)
- float get_cyclic_length()

The cycle length in seconds used by SYNC_MODE_CYCLIC_CONSTANT. All animations are time-scaled so they complete one full cycle in this duration. Must be greater than 0 for cyclic sync to take effect.

---

float max_space = 1.0 

- void set_max_space(value: float)
- float get_max_space()

The blend space's axis's upper limit for the points' position. See add_blend_point().

---

float min_space = -1.0 

- void set_min_space(value: float)
- float get_min_space()

The blend space's axis's lower limit for the points' position. See add_blend_point().

---

float snap = 0.1 

- void set_snap(value: float)
- float get_snap()

Position increment to snap to when moving a point on the axis.

---

bool sync 

- void set_use_sync(value: bool)
- bool is_using_sync()

Deprecated: Use sync_mode instead.

If true, sync mode is enabled (equivalent to SYNC_MODE_INDEPENDENT). This property is kept for backward compatibility.

---

SyncMode sync_mode = 0 

- void set_sync_mode(value: SyncMode)
- SyncMode get_sync_mode()

Controls how animations are synced when blended. See SyncMode for available options.

---

String value_label = "value" 

- void set_value_label(value: String)
- String get_value_label()

Label of the virtual axis of the blend space.

---

## Method Descriptions

void add_blend_point(node: AnimationRootNode, pos: float, at_index: int = -1, name: StringName = &"") 

Adds a new point with name that represents a node on the virtual axis at a given position set by pos. You can insert it at a specific index using the at_index argument. If you use the default value for at_index, the point is inserted at the end of the blend points array.

Note: If no name is provided, safe index is used as reference. In the future, empty names will be deprecated, so explicitly passing a name is recommended.

---

int find_blend_point_by_name(name: StringName) const 

Returns the index of the blend point with the given name. Returns -1 if no blend point with that name is found.

---

int get_blend_point_count() const 

Returns the number of points on the blend axis.

---

StringName get_blend_point_name(point: int) const 

Returns the name of the blend point at index point.

---

AnimationRootNode get_blend_point_node(point: int) const 

Returns the AnimationNode referenced by the point at index point.

---

float get_blend_point_position(point: int) const 

Returns the position of the point at index point.

---

void remove_blend_point(point: int) 

Removes the point at index point from the blend axis.

---

void reorder_blend_point(from_index: int, to_index: int) 

Swaps the blend points at indices from_index and to_index, exchanging their positions and properties.

---

void set_blend_point_name(point: int, name: StringName) 

Sets the name of the blend point at index point. If the name conflicts with an existing point, a unique name will be generated automatically.

---

void set_blend_point_node(point: int, node: AnimationRootNode) 

Changes the AnimationNode referenced by the point at index point.

---

void set_blend_point_position(point: int, pos: float) 

Updates the position of the point at index point on the blend axis.
# AnimationNodeBlendSpace2D

Inherits: AnimationRootNode < AnimationNode < Resource < RefCounted < Object

A set of AnimationRootNodes placed on 2D coordinates, crossfading between the three adjacent ones. Used by AnimationTree.

## Description

A resource used by AnimationNodeBlendTree.

AnimationNodeBlendSpace2D represents a virtual 2D space on which AnimationRootNodes are placed. Outputs the linear blend of the three adjacent animations using a Vector2 weight. Adjacent in this context means the three AnimationRootNodes making up the triangle that contains the current value.

You can add vertices to the blend space with add_blend_point() and automatically triangulate it by setting auto_triangles to true. Otherwise, use add_triangle() and remove_triangle() to triangulate the blend space by hand.

## Tutorials

- Using AnimationTree
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

bool | auto_triangles | true
BlendMode | blend_mode | 0
float | cyclic_length | 0.0
Vector2 | max_space | Vector2(1, 1)
Vector2 | min_space | Vector2(-1, -1)
Vector2 | snap | Vector2(0.1, 0.1)
bool | sync |
SyncMode | sync_mode | 0
String | x_label | "x"
String | y_label | "y"

## Methods

void | add_blend_point(node: AnimationRootNode, pos: Vector2, at_index: int = -1, name: StringName = &"")
void | add_triangle(x: int, y: int, z: int, at_index: int = -1)
int | find_blend_point_by_name(name: StringName) const
int | get_blend_point_count() const
StringName | get_blend_point_name(point: int) const
AnimationRootNode | get_blend_point_node(point: int) const
Vector2 | get_blend_point_position(point: int) const
int | get_triangle_count() const
int | get_triangle_point(triangle: int, point: int)
void | remove_blend_point(point: int)
void | remove_triangle(triangle: int)
void | reorder_blend_point(from_index: int, to_index: int)
void | set_blend_point_name(point: int, name: StringName)
void | set_blend_point_node(point: int, node: AnimationRootNode)
void | set_blend_point_position(point: int, pos: Vector2)

---

## Signals

triangles_updated() 

Emitted every time the blend space's triangles are created, removed, or when one of their vertices changes position.

---

## Enumerations

enum BlendMode
BlendMode BLEND_MODE_INTERPOLATED = 0

The interpolation between animations is linear.

BlendMode BLEND_MODE_DISCRETE = 1

The blend space plays the animation of the animation node which blending position is closest to. Useful for frame-by-frame 2D animations.

BlendMode BLEND_MODE_DISCRETE_CARRY = 2

Similar to BLEND_MODE_DISCRETE, but starts the new animation at the last animation's playback position.

---

enum SyncMode
SyncMode SYNC_MODE_NONE = 0

Inactive animations are frozen and do not advance.

SyncMode SYNC_MODE_INDEPENDENT = 1

Inactive animations advance with a weight of 0. This is equivalent to the previous sync = true behavior.

SyncMode SYNC_MODE_CYCLIC_MUTABLE = 2

All animations are time-scaled so they stay in sync, with the cycle length dynamically computed from active blend weights. This is self-normalizing: a solo animation plays at normal speed.

Note: If you apply AnimationNodeTimeSeek to the result when handling animations of different lengths, synchronization will be broken. In such cases, it is recommended to use AnimationNodeAnimation.use_custom_timeline to align the animation lengths.

SyncMode SYNC_MODE_CYCLIC_CONSTANT = 3

All animations are time-scaled so they complete one cycle in cyclic_length seconds, keeping them in sync regardless of their individual lengths.

Note: If you apply AnimationNodeTimeSeek to the result when handling animations of different lengths, synchronization will be broken. In such cases, it is recommended to use AnimationNodeAnimation.use_custom_timeline to align the animation lengths.

---

## Property Descriptions

bool auto_triangles = true 

- void set_auto_triangles(value: bool)
- bool get_auto_triangles()

If true, the blend space is triangulated automatically. The mesh updates every time you add or remove points with add_blend_point() and remove_blend_point().

---

BlendMode blend_mode = 0 

- void set_blend_mode(value: BlendMode)
- BlendMode get_blend_mode()

Controls the interpolation between animations.

---

float cyclic_length = 0.0 

- void set_cyclic_length(value: float)
- float get_cyclic_length()

The cycle length in seconds used by SYNC_MODE_CYCLIC_CONSTANT. All animations are time-scaled so they complete one full cycle in this duration. Must be greater than 0 for cyclic sync to take effect.

---

Vector2 max_space = Vector2(1, 1) 

- void set_max_space(value: Vector2)
- Vector2 get_max_space()

The blend space's X and Y axes' upper limit for the points' position. See add_blend_point().

---

Vector2 min_space = Vector2(-1, -1) 

- void set_min_space(value: Vector2)
- Vector2 get_min_space()

The blend space's X and Y axes' lower limit for the points' position. See add_blend_point().

---

Vector2 snap = Vector2(0.1, 0.1) 

- void set_snap(value: Vector2)
- Vector2 get_snap()

Position increment to snap to when moving a point.

---

bool sync 

- void set_use_sync(value: bool)
- bool is_using_sync()

Deprecated: Use sync_mode instead.

If true, sync mode is enabled (equivalent to SYNC_MODE_INDEPENDENT). This property is kept for backward compatibility.

---

SyncMode sync_mode = 0 

- void set_sync_mode(value: SyncMode)
- SyncMode get_sync_mode()

Controls how animations are synced when blended. See SyncMode for available options.

---

String x_label = "x" 

- void set_x_label(value: String)
- String get_x_label()

Name of the blend space's X axis.

---

String y_label = "y" 

- void set_y_label(value: String)
- String get_y_label()

Name of the blend space's Y axis.

---

## Method Descriptions

void add_blend_point(node: AnimationRootNode, pos: Vector2, at_index: int = -1, name: StringName = &"") 

Adds a new point with name that represents a node at the position set by pos. You can insert it at a specific index using the at_index argument. If you use the default value for at_index, the point is inserted at the end of the blend points array.

Note: If no name is provided, safe index is used as reference. In the future, empty names will be deprecated, so explicitly passing a name is recommended.

---

void add_triangle(x: int, y: int, z: int, at_index: int = -1) 

Creates a new triangle using three points x, y, and z. Triangles can overlap. You can insert the triangle at a specific index using the at_index argument. If you use the default value for at_index, the point is inserted at the end of the blend points array.

---

int find_blend_point_by_name(name: StringName) const 

Returns the index of the blend point with the given name. Returns -1 if no blend point with that name is found.

---

int get_blend_point_count() const 

Returns the number of points in the blend space.

---

StringName get_blend_point_name(point: int) const 

Returns the name of the blend point at index point.

---

AnimationRootNode get_blend_point_node(point: int) const 

Returns the AnimationRootNode referenced by the point at index point.

---

Vector2 get_blend_point_position(point: int) const 

Returns the position of the point at index point.

---

int get_triangle_count() const 

Returns the number of triangles in the blend space.

---

int get_triangle_point(triangle: int, point: int) 

Returns the position of the point at index point in the triangle of index triangle.

---

void remove_blend_point(point: int) 

Removes the point at index point from the blend space.

---

void remove_triangle(triangle: int) 

Removes the triangle at index triangle from the blend space.

---

void reorder_blend_point(from_index: int, to_index: int) 

Swaps the blend points at indices from_index and to_index, exchanging their positions and properties.

---

void set_blend_point_name(point: int, name: StringName) 

Sets the name of the blend point at index point. If the name conflicts with an existing point, a unique name will be generated automatically.

---

void set_blend_point_node(point: int, node: AnimationRootNode) 

Changes the AnimationNode referenced by the point at index point.

---

void set_blend_point_position(point: int, pos: Vector2) 

Updates the position of the point at index point in the blend space.
# AnimationNodeBlendTree

Inherits: AnimationRootNode < AnimationNode < Resource < RefCounted < Object

A sub-tree of many type AnimationNodes used for complex animations. Used by AnimationTree.

## Description

This animation node may contain a sub-tree of any other type animation nodes, such as AnimationNodeTransition, AnimationNodeBlend2, AnimationNodeBlend3, AnimationNodeOneShot, etc. This is one of the most commonly used animation node roots.

An AnimationNodeOutput node named output is created by default.

## Tutorials

- Using AnimationTree

## Properties

Vector2 | graph_offset | Vector2(0, 0)

## Methods

void | add_node(name: StringName, node: AnimationNode, position: Vector2 = Vector2(0, 0))
void | connect_node(input_node: StringName, input_index: int, output_node: StringName)
void | disconnect_node(input_node: StringName, input_index: int)
AnimationNode | get_node(name: StringName) const
Array[StringName] | get_node_list() const
Vector2 | get_node_position(name: StringName) const
bool | has_node(name: StringName) const
void | remove_node(name: StringName)
void | rename_node(name: StringName, new_name: StringName)
void | set_node_position(name: StringName, position: Vector2)

---

## Signals

node_changed(node_name: StringName) 

Emitted when the input port information is changed.

---

## Constants

CONNECTION_OK = 0 

The connection was successful.

CONNECTION_ERROR_NO_INPUT = 1 

The input node is null.

CONNECTION_ERROR_NO_INPUT_INDEX = 2 

The specified input port is out of range.

CONNECTION_ERROR_NO_OUTPUT = 3 

The output node is null.

CONNECTION_ERROR_SAME_NODE = 4 

Input and output nodes are the same.

CONNECTION_ERROR_CONNECTION_EXISTS = 5 

The specified connection already exists.

---

## Property Descriptions

Vector2 graph_offset = Vector2(0, 0) 

- void set_graph_offset(value: Vector2)
- Vector2 get_graph_offset()

The global offset of all sub animation nodes.

---

## Method Descriptions

void add_node(name: StringName, node: AnimationNode, position: Vector2 = Vector2(0, 0)) 

Adds an AnimationNode at the given position. The name is used to identify the created sub animation node later.

---

void connect_node(input_node: StringName, input_index: int, output_node: StringName) 

Connects the output of an AnimationNode as input for another AnimationNode, at the input port specified by input_index.

---

void disconnect_node(input_node: StringName, input_index: int) 

Disconnects the animation node connected to the specified input.

---

AnimationNode get_node(name: StringName) const 

Returns the sub animation node with the specified name.

---

Array[StringName] get_node_list() const 

Returns a list containing the names of all sub animation nodes in this blend tree.

---

Vector2 get_node_position(name: StringName) const 

Returns the position of the sub animation node with the specified name.

---

bool has_node(name: StringName) const 

Returns true if a sub animation node with specified name exists.

---

void remove_node(name: StringName) 

Removes a sub animation node.

---

void rename_node(name: StringName, new_name: StringName) 

Changes the name of a sub animation node.

---

void set_node_position(name: StringName, position: Vector2) 

Modifies the position of a sub animation node.
# AnimationNodeExtension

Experimental: This class may be changed or removed in future versions.

Inherits: AnimationNode < Resource < RefCounted < Object

Base class for extending AnimationRootNodes from GDScript, C#, or C++.

## Description

AnimationNodeExtension exposes the APIs of AnimationRootNode to allow users to extend it from GDScript, C#, or C++. This class is not meant to be used directly, but to be extended by other classes. It is used to create custom nodes for the AnimationTree system.

## Methods

PackedFloat32Array | _process_animation_node(playback_info: PackedFloat64Array, test_only: bool) virtual required
float | get_remaining_time(node_info: PackedFloat32Array, break_loop: bool) static
bool | is_looping(node_info: PackedFloat32Array) static

---

## Method Descriptions

PackedFloat32Array _process_animation_node(playback_info: PackedFloat64Array, test_only: bool) virtual required 

A version of the AnimationNode._process() method that is meant to be overridden by custom nodes. It returns a PackedFloat32Array with the processed animation data.

The PackedFloat64Array parameter contains the playback information, containing the following values encoded as floating point numbers (in order): playback time and delta, start and end times, whether a seek was requested (encoded as a float greater than 0), whether the seek request was externally requested (encoded as a float greater than 0), the current LoopedFlag (encoded as a float), and the current blend weight.

The function must return a PackedFloat32Array of the node's time info, containing the following values (in order): animation length, time position, delta, LoopMode (encoded as a float), whether the animation is about to end (encoded as a float greater than 0) and whether the animation is infinite (encoded as a float greater than 0). All values must be included in the returned array.

---

float get_remaining_time(node_info: PackedFloat32Array, break_loop: bool) static 

Returns the animation's remaining time for the given node info. For looping animations, it will only return the remaining time if break_loop is true, a large integer value will be returned otherwise.

---

bool is_looping(node_info: PackedFloat32Array) static 

Returns true if the animation for the given node_info is looping.
# AnimationNodeOneShot

Inherits: AnimationNodeSync < AnimationNode < Resource < RefCounted < Object

Plays an animation once in an AnimationNodeBlendTree.

## Description

A resource to add to an AnimationNodeBlendTree. This animation node will execute a sub-animation and return once it finishes. Blend times for fading in and out can be customized, as well as filters.

After setting the request and changing the animation playback, the one-shot node automatically clears the request on the next process frame by setting its request value to ONE_SHOT_REQUEST_NONE.

```
# Play child animation connected to "shot" port.
animation_tree.set("parameters/OneShot/request", AnimationNodeOneShot.ONE_SHOT_REQUEST_FIRE)
# Alternative syntax (same result as above).
animation_tree["parameters/OneShot/request"] = AnimationNodeOneShot.ONE_SHOT_REQUEST_FIRE
# Abort child animation connected to "shot" port.
animation_tree.set("parameters/OneShot/request", AnimationNodeOneShot.ONE_SHOT_REQUEST_ABORT)
# Alternative syntax (same result as above).
animation_tree["parameters/OneShot/request"] = AnimationNodeOneShot.ONE_SHOT_REQUEST_ABORT
# Abort child animation with fading out connected to "shot" port.
animation_tree.set("parameters/OneShot/request", AnimationNodeOneShot.ONE_SHOT_REQUEST_FADE_OUT)
# Alternative syntax (same result as above).
animation_tree["parameters/OneShot/request"] = AnimationNodeOneShot.ONE_SHOT_REQUEST_FADE_OUT
# Get current state (read-only).
animation_tree.get("parameters/OneShot/active")
# Alternative syntax (same result as above).
animation_tree["parameters/OneShot/active"]
# Get current internal state (read-only).
animation_tree.get("parameters/OneShot/internal_active")
# Alternative syntax (same result as above).
animation_tree["parameters/OneShot/internal_active"]
```

```
// Play child animation connected to "shot" port.
animationTree.Set("parameters/OneShot/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
// Abort child animation connected to "shot" port.
animationTree.Set("parameters/OneShot/request", (int)AnimationNodeOneShot.OneShotRequest.Abort);
// Abort child animation with fading out connected to "shot" port.
animationTree.Set("parameters/OneShot/request", (int)AnimationNodeOneShot.OneShotRequest.FadeOut);
// Get current state (read-only).
animationTree.Get("parameters/OneShot/active");
// Get current internal state (read-only).
animationTree.Get("parameters/OneShot/internal_active");
```

## Tutorials

- Using AnimationTree
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

bool | abort_on_reset | false
bool | autorestart | false
float | autorestart_delay | 1.0
float | autorestart_random_delay | 0.0
bool | break_loop_at_end | false
Curve | fadein_curve |
float | fadein_time | 0.0
Curve | fadeout_curve |
float | fadeout_time | 0.0
MixMode | mix_mode | 0

---

## Enumerations

enum OneShotRequest
OneShotRequest ONE_SHOT_REQUEST_NONE = 0

The default state of the request. Nothing is done.

OneShotRequest ONE_SHOT_REQUEST_FIRE = 1

The request to play the animation connected to "shot" port.

OneShotRequest ONE_SHOT_REQUEST_ABORT = 2

The request to stop the animation connected to "shot" port.

OneShotRequest ONE_SHOT_REQUEST_FADE_OUT = 3

The request to fade out the animation connected to "shot" port.

---

enum MixMode
MixMode MIX_MODE_BLEND = 0

Blends two animations. See also AnimationNodeBlend2.

MixMode MIX_MODE_ADD = 1

Blends two animations additively. See also AnimationNodeAdd2.

---

## Property Descriptions

bool abort_on_reset = false 

- void set_abort_on_reset(value: bool)
- bool is_aborted_on_reset()

If true, the sub-animation will abort if resumed with a reset after a prior interruption.

---

bool autorestart = false 

- void set_autorestart(value: bool)
- bool has_autorestart()

If true, the sub-animation will restart automatically after finishing.

In other words, to start auto restarting, the animation must be played once with the ONE_SHOT_REQUEST_FIRE request. The ONE_SHOT_REQUEST_ABORT request stops the auto restarting, but it does not disable the autorestart itself. So, the ONE_SHOT_REQUEST_FIRE request will start auto restarting again.

---

float autorestart_delay = 1.0 

- void set_autorestart_delay(value: float)
- float get_autorestart_delay()

The delay after which the automatic restart is triggered, in seconds.

---

float autorestart_random_delay = 0.0 

- void set_autorestart_random_delay(value: float)
- float get_autorestart_random_delay()

If autorestart is true, a random additional delay (in seconds) between 0 and this value will be added to autorestart_delay.

---

bool break_loop_at_end = false 

- void set_break_loop_at_end(value: bool)
- bool is_loop_broken_at_end()

If true, breaks the loop at the end of the loop cycle for transition, even if the animation is looping.

---

Curve fadein_curve 

- void set_fadein_curve(value: Curve)
- Curve get_fadein_curve()

Determines how cross-fading between animations is eased. If empty, the transition will be linear. Should be a unit Curve.

---

float fadein_time = 0.0 

- void set_fadein_time(value: float)
- float get_fadein_time()

The fade-in duration. For example, setting this to 1.0 for a 5 second length animation will produce a cross-fade that starts at 0 second and ends at 1 second during the animation.

Note: AnimationNodeOneShot transitions the current state after the fading has finished.

---

Curve fadeout_curve 

- void set_fadeout_curve(value: Curve)
- Curve get_fadeout_curve()

Determines how cross-fading between animations is eased. If empty, the transition will be linear. Should be a unit Curve.

---

float fadeout_time = 0.0 

- void set_fadeout_time(value: float)
- float get_fadeout_time()

The fade-out duration. For example, setting this to 1.0 for a 5 second length animation will produce a cross-fade that starts at 4 second and ends at 5 second during the animation.

Note: AnimationNodeOneShot transitions the current state after the fading has finished.

---

MixMode mix_mode = 0 

- void set_mix_mode(value: MixMode)
- MixMode get_mix_mode()

The blend type.
# AnimationNodeOutput

Inherits: AnimationNode < Resource < RefCounted < Object

The animation output node of an AnimationNodeBlendTree.

## Description

A node created automatically in an AnimationNodeBlendTree that outputs the final animation.

## Tutorials

- Using AnimationTree
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]
# AnimationNodeStateMachine

Inherits: AnimationRootNode < AnimationNode < Resource < RefCounted < Object

A state machine with multiple AnimationRootNodes, used by AnimationTree.

## Description

Contains multiple AnimationRootNodes representing animation states, connected in a graph. State transitions can be configured to happen automatically or via code, using a shortest-path algorithm. Retrieve the AnimationNodeStateMachinePlayback object from the AnimationTree node to control it programmatically.

```
var state_machine = $AnimationTree.get("parameters/playback")
state_machine.travel("some_state")
```

```
var stateMachine = GetNode("AnimationTree").Get("parameters/playback") as AnimationNodeStateMachinePlayback;
stateMachine.Travel("some_state");
```

## Tutorials

- Using AnimationTree

## Properties

bool | allow_transition_to_self | false
bool | reset_ends | false
StateMachineType | state_machine_type | 0

## Methods

void | add_node(name: StringName, node: AnimationNode, position: Vector2 = Vector2(0, 0))
void | add_transition(from: StringName, to: StringName, transition: AnimationNodeStateMachineTransition)
Vector2 | get_graph_offset() const
AnimationNode | get_node(name: StringName) const
Array[StringName] | get_node_list() const
StringName | get_node_name(node: AnimationNode) const
Vector2 | get_node_position(name: StringName) const
AnimationNodeStateMachineTransition | get_transition(idx: int) const
int | get_transition_count() const
StringName | get_transition_from(idx: int) const
StringName | get_transition_to(idx: int) const
bool | has_node(name: StringName) const
bool | has_transition(from: StringName, to: StringName) const
void | remove_node(name: StringName)
void | remove_transition(from: StringName, to: StringName)
void | remove_transition_by_index(idx: int)
void | rename_node(name: StringName, new_name: StringName)
void | replace_node(name: StringName, node: AnimationNode)
void | set_graph_offset(offset: Vector2)
void | set_node_position(name: StringName, position: Vector2)

---

## Enumerations

enum StateMachineType
StateMachineType STATE_MACHINE_TYPE_ROOT = 0

Seeking to the beginning is treated as playing from the start state. Transition to the end state is treated as exiting the state machine.

StateMachineType STATE_MACHINE_TYPE_NESTED = 1

Seeking to the beginning is treated as seeking to the beginning of the animation in the current state. Transition to the end state, or the absence of transitions in each state, is treated as exiting the state machine.

StateMachineType STATE_MACHINE_TYPE_GROUPED = 2

This is a grouped state machine that can be controlled from a parent state machine. It does not work independently. There must be a state machine with state_machine_type of STATE_MACHINE_TYPE_ROOT or STATE_MACHINE_TYPE_NESTED in the parent or ancestor.

---

## Property Descriptions

bool allow_transition_to_self = false 

- void set_allow_transition_to_self(value: bool)
- bool is_allow_transition_to_self()

If true, allows teleport to the self state with AnimationNodeStateMachinePlayback.travel(). When the reset option is enabled in AnimationNodeStateMachinePlayback.travel(), the animation is restarted. If false, nothing happens on the teleportation to the self state.

---

bool reset_ends = false 

- void set_reset_ends(value: bool)
- bool are_ends_reset()

If true, treat the cross-fade to the start and end nodes as a blend with the RESET animation.

In most cases, when additional cross-fades are performed in the parent AnimationNode of the state machine, setting this property to false and matching the cross-fade time of the parent AnimationNode and the state machine's start node and end node gives good results.

---

StateMachineType state_machine_type = 0 

- void set_state_machine_type(value: StateMachineType)
- StateMachineType get_state_machine_type()

This property can define the process of transitions for different use cases. See also StateMachineType.

---

## Method Descriptions

void add_node(name: StringName, node: AnimationNode, position: Vector2 = Vector2(0, 0)) 

Adds a new animation node to the graph. The position is used for display in the editor.

---

void add_transition(from: StringName, to: StringName, transition: AnimationNodeStateMachineTransition) 

Adds a transition between the given animation nodes.

---

Vector2 get_graph_offset() const 

Returns the draw offset of the graph. Used for display in the editor.

---

AnimationNode get_node(name: StringName) const 

Returns the animation node with the given name.

---

Array[StringName] get_node_list() const 

Returns a list containing the names of all animation nodes in this state machine.

---

StringName get_node_name(node: AnimationNode) const 

Returns the given animation node's name.

---

Vector2 get_node_position(name: StringName) const 

Returns the given animation node's coordinates. Used for display in the editor.

---

AnimationNodeStateMachineTransition get_transition(idx: int) const 

Returns the given transition.

---

int get_transition_count() const 

Returns the number of connections in the graph.

---

StringName get_transition_from(idx: int) const 

Returns the given transition's start node.

---

StringName get_transition_to(idx: int) const 

Returns the given transition's end node.

---

bool has_node(name: StringName) const 

Returns true if the graph contains the given animation node.

---

bool has_transition(from: StringName, to: StringName) const 

Returns true if there is a transition between the given animation nodes.

---

void remove_node(name: StringName) 

Deletes the given animation node from the graph.

---

void remove_transition(from: StringName, to: StringName) 

Deletes the transition between the two specified animation nodes.

---

void remove_transition_by_index(idx: int) 

Deletes the given transition by index.

---

void rename_node(name: StringName, new_name: StringName) 

Renames the given animation node.

---

void replace_node(name: StringName, node: AnimationNode) 

Replaces the given animation node with a new animation node.

---

void set_graph_offset(offset: Vector2) 

Sets the draw offset of the graph. Used for display in the editor.

---

void set_node_position(name: StringName, position: Vector2) 

Sets the animation node's coordinates. Used for display in the editor.
# AnimationNodeStateMachinePlayback

Inherits: Resource < RefCounted < Object

Provides playback control for an AnimationNodeStateMachine.

## Description

Allows control of AnimationTree state machines created with AnimationNodeStateMachine. Retrieve with $AnimationTree.get("parameters/playback").

```
var state_machine = $AnimationTree.get("parameters/playback")
state_machine.travel("some_state")
```

```
var stateMachine = GetNode("AnimationTree").Get("parameters/playback").As();
stateMachine.Travel("some_state");
```

## Tutorials

- Using AnimationTree

## Properties

bool | resource_local_to_scene | true (overrides Resource)

## Methods

float | get_current_length() const
StringName | get_current_node() const
float | get_current_play_position() const
float | get_fading_from_length() const
StringName | get_fading_from_node() const
float | get_fading_from_play_position() const
float | get_fading_length() const
float | get_fading_position() const
Array[StringName] | get_travel_path() const
bool | is_playing() const
void | next()
void | start(node: StringName, reset: bool = true)
void | stop()
void | travel(to_node: StringName, reset_on_teleport: bool = true)

---

## Signals

state_finished(state: StringName) 

Emitted when the state finishes playback. If state is a state machine set to grouped mode, its signals are passed through with its name prefixed.

If there is a crossfade, this will be fired when the influence of the get_fading_from_node() animation is no longer present.

---

state_started(state: StringName) 

Emitted when the state starts playback. If state is a state machine set to grouped mode, its signals are passed through with its name prefixed.

---

## Method Descriptions

float get_current_length() const 

Returns the current state length.

Note: It is possible that any AnimationRootNode can be nodes as well as animations. This means that there can be multiple animations within a single state. Which animation length has priority depends on the nodes connected inside it. Also, if a transition does not reset, the remaining length at that point will be returned.

---

StringName get_current_node() const 

Returns the currently playing animation state.

Note: When using a cross-fade, the current state changes to the next state immediately after the cross-fade begins.

---

float get_current_play_position() const 

Returns the playback position within the current animation state.

---

float get_fading_from_length() const 

Returns the playback state length of the node from get_fading_from_node(). Returns 0 if no animation fade is occurring.

---

StringName get_fading_from_node() const 

Returns the starting state of currently fading animation.

---

float get_fading_from_play_position() const 

Returns the playback position of the node from get_fading_from_node(). Returns 0 if no animation fade is occurring.

---

float get_fading_length() const 

Returns the length of the current fade animation. Returns 0 if no animation fade is occurring.

---

float get_fading_position() const 

Returns the playback position of the current fade animation. Returns 0 if no animation fade is occurring.

---

Array[StringName] get_travel_path() const 

Returns the current travel path as computed internally by the A* algorithm.

---

bool is_playing() const 

Returns true if an animation is playing.

---

void next() 

If there is a next path by travel or auto advance, immediately transitions from the current state to the next state.

---

void start(node: StringName, reset: bool = true) 

Starts playing the given animation.

If reset is true, the animation is played from the beginning.

---

void stop() 

Stops the currently playing animation.

---

void travel(to_node: StringName, reset_on_teleport: bool = true) 

Transitions from the current state to another one, following the shortest path.

If the path does not connect from the current state, the animation will play after the state teleports.

If reset_on_teleport is true, the animation is played from the beginning when the travel cause a teleportation.
# AnimationNodeStateMachineTransition

Inherits: Resource < RefCounted < Object

A transition within an AnimationNodeStateMachine connecting two AnimationRootNodes.

## Description

The path generated when using AnimationNodeStateMachinePlayback.travel() is limited to the nodes connected by AnimationNodeStateMachineTransition.

You can set the timing and conditions of the transition in detail.

## Tutorials

- Using AnimationTree

## Properties

StringName | advance_condition | &""
String | advance_expression | ""
AdvanceMode | advance_mode | 1
bool | break_loop_at_end | false
int | priority | 1
bool | reset | true
SwitchMode | switch_mode | 0
Curve | xfade_curve |
float | xfade_time | 0.0

---

## Signals

advance_condition_changed() 

Emitted when advance_condition is changed.

---

## Enumerations

enum SwitchMode
SwitchMode SWITCH_MODE_IMMEDIATE = 0

Switch to the next state immediately. The current state will end and blend into the beginning of the new one.

SwitchMode SWITCH_MODE_SYNC = 1

Switch to the next state immediately, but will seek the new state to the playback position of the old state.

SwitchMode SWITCH_MODE_AT_END = 2

Wait for the current state playback to end, then switch to the beginning of the next state animation.

---

enum AdvanceMode
AdvanceMode ADVANCE_MODE_DISABLED = 0

Don't use this transition.

AdvanceMode ADVANCE_MODE_ENABLED = 1

Only use this transition during AnimationNodeStateMachinePlayback.travel().

AdvanceMode ADVANCE_MODE_AUTO = 2

Automatically use this transition if the advance_condition and advance_expression checks are true (if assigned).

---

## Property Descriptions

StringName advance_condition = &"" 

- void set_advance_condition(value: StringName)
- StringName get_advance_condition()

Turn on auto advance when this condition is set. The provided name will become a boolean parameter on the AnimationTree that can be controlled from code (see Using AnimationTree). For example, if AnimationTree.tree_root is an AnimationNodeStateMachine and advance_condition is set to "idle":

```
$animation_tree.set("parameters/conditions/idle", is_on_floor and (linear_velocity.x == 0))
```

```
GetNode("animation_tree").Set("parameters/conditions/idle", IsOnFloor && (LinearVelocity.X == 0));
```

---

String advance_expression = "" 

- void set_advance_expression(value: String)
- String get_advance_expression()

Use an expression as a condition for state machine transitions. It is possible to create complex animation advance conditions for switching between states and gives much greater flexibility for creating complex state machines by directly interfacing with the script code.

---

AdvanceMode advance_mode = 1 

- void set_advance_mode(value: AdvanceMode)
- AdvanceMode get_advance_mode()

Determines whether the transition should be disabled, enabled when using AnimationNodeStateMachinePlayback.travel(), or traversed automatically if the advance_condition and advance_expression checks are true (if assigned).

---

bool break_loop_at_end = false 

- void set_break_loop_at_end(value: bool)
- bool is_loop_broken_at_end()

If true, breaks the loop at the end of the loop cycle for transition, even if the animation is looping.

---

int priority = 1 

- void set_priority(value: int)
- int get_priority()

Lower priority transitions are preferred when travelling through the tree via AnimationNodeStateMachinePlayback.travel() or advance_mode is set to ADVANCE_MODE_AUTO.

---

bool reset = true 

- void set_reset(value: bool)
- bool is_reset()

If true, the destination animation is played back from the beginning when switched.

---

SwitchMode switch_mode = 0 

- void set_switch_mode(value: SwitchMode)
- SwitchMode get_switch_mode()

The transition type.

---

Curve xfade_curve 

- void set_xfade_curve(value: Curve)
- Curve get_xfade_curve()

Ease curve for better control over cross-fade between this state and the next. Should be a unit Curve.

---

float xfade_time = 0.0 

- void set_xfade_time(value: float)
- float get_xfade_time()

The time to cross-fade between this state and the next.

Note: AnimationNodeStateMachine transitions the current state immediately after the start of the fading. The precise remaining time can only be inferred from the main animation. When AnimationNodeOutput is considered as the most upstream, so the xfade_time is not scaled depending on the downstream delta. See also AnimationNodeOneShot.fadeout_time.
# AnimationNodeSub2

Inherits: AnimationNodeSync < AnimationNode < Resource < RefCounted < Object

Blends two animations subtractively inside of an AnimationNodeBlendTree.

## Description

A resource to add to an AnimationNodeBlendTree. Blends two animations subtractively based on the amount value.

This animation node is usually used for pre-calculation to cancel out any extra poses from the animation for the "add" animation source in AnimationNodeAdd2 or AnimationNodeAdd3.

In general, the blend value should be in the [0.0, 1.0] range, but values outside of this range can be used for amplified or inverted animations.

Note: This calculation is different from using a negative value in AnimationNodeAdd2, since the transformation matrices do not satisfy the commutative law. AnimationNodeSub2 multiplies the transformation matrix of the inverted animation from the left side, while negative AnimationNodeAdd2 multiplies it from the right side.

## Tutorials

- AnimationTree
# AnimationNodeSync

Inherits: AnimationNode < Resource < RefCounted < Object

Inherited By: AnimationNodeAdd2, AnimationNodeAdd3, AnimationNodeBlend2, AnimationNodeBlend3, AnimationNodeOneShot, AnimationNodeSub2, AnimationNodeTransition

Base class for AnimationNodes with multiple input ports that must be synchronized.

## Description

An animation node used to combine, mix, or blend two or more animations together while keeping them synchronized within an AnimationTree.

## Tutorials

- Using AnimationTree

## Properties

bool | sync | false

---

## Property Descriptions

bool sync = false 

- void set_use_sync(value: bool)
- bool is_using_sync()

If false, the blended animations' frame are stopped when the blend value is 0.

If true, forcing the blended animations to advance frame.
# AnimationNodeTimeScale

Inherits: AnimationNode < Resource < RefCounted < Object

A time-scaling animation node used in AnimationTree.

## Description

Allows to scale the speed of the animation (or reverse it) in any child AnimationNodes. Setting it to 0.0 will pause the animation.

## Tutorials

- Using AnimationTree
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
# AnimationNodeTimeSeek

Inherits: AnimationNode < Resource < RefCounted < Object

A time-seeking animation node used in AnimationTree.

## Description

This animation node can be used to cause a seek command to happen to any sub-children of the animation graph. Use to play an Animation from the start or a certain playback position inside the AnimationNodeBlendTree.

After setting the time and changing the animation playback, the time seek node automatically goes into sleep mode on the next process frame by setting its seek_request value to -1.0.

```
# Play child animation from the start.
animation_tree.set("parameters/TimeSeek/seek_request", 0.0)
# Alternative syntax (same result as above).
animation_tree["parameters/TimeSeek/seek_request"] = 0.0
# Play child animation from 12 second timestamp.
animation_tree.set("parameters/TimeSeek/seek_request", 12.0)
# Alternative syntax (same result as above).
animation_tree["parameters/TimeSeek/seek_request"] = 12.0
```

```
// Play child animation from the start.
animationTree.Set("parameters/TimeSeek/seek_request", 0.0);
// Play child animation from 12 second timestamp.
animationTree.Set("parameters/TimeSeek/seek_request", 12.0);
```

## Tutorials

- Using AnimationTree

## Properties

bool | explicit_elapse | true

---

## Property Descriptions

bool explicit_elapse = true 

- void set_explicit_elapse(value: bool)
- bool is_explicit_elapse()

If true, some processes are executed to handle keys between seeks, such as calculating root motion and finding the nearest discrete key.
# AnimationNodeTransition

Inherits: AnimationNodeSync < AnimationNode < Resource < RefCounted < Object

A transition within an AnimationTree connecting two AnimationNodes.

## Description

Simple state machine for cases which don't require a more advanced AnimationNodeStateMachine. Animations can be connected to the inputs and transition times can be specified.

After setting the request and changing the animation playback, the transition node automatically clears the request on the next process frame by setting its transition_request value to empty.

Note: When using a cross-fade, current_state and current_index change to the next state immediately after the cross-fade begins.

```
# Play child animation connected to "state_2" port.
animation_tree.set("parameters/Transition/transition_request", "state_2")
# Alternative syntax (same result as above).
animation_tree["parameters/Transition/transition_request"] = "state_2"
# Get current state name (read-only).
animation_tree.get("parameters/Transition/current_state")
# Alternative syntax (same result as above).
animation_tree["parameters/Transition/current_state"]
# Get current state index (read-only).
animation_tree.get("parameters/Transition/current_index")
# Alternative syntax (same result as above).
animation_tree["parameters/Transition/current_index"]
```

```
// Play child animation connected to "state_2" port.
animationTree.Set("parameters/Transition/transition_request", "state_2");
// Get current state name (read-only).
animationTree.Get("parameters/Transition/current_state");
// Get current state index (read-only).
animationTree.Get("parameters/Transition/current_index");
```

## Tutorials

- Using AnimationTree
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

bool | allow_transition_to_self | false
int | input_count | 0
Curve | xfade_curve |
float | xfade_time | 0.0

## Methods

bool | is_input_loop_broken_at_end(input: int) const
bool | is_input_reset(input: int) const
bool | is_input_set_as_auto_advance(input: int) const
void | set_input_as_auto_advance(input: int, enable: bool)
void | set_input_break_loop_at_end(input: int, enable: bool)
void | set_input_reset(input: int, enable: bool)

---

## Property Descriptions

bool allow_transition_to_self = false 

- void set_allow_transition_to_self(value: bool)
- bool is_allow_transition_to_self()

If true, allows transition to the self state. When the reset option is enabled in input, the animation is restarted. If false, nothing happens on the transition to the self state.

---

int input_count = 0 

- void set_input_count(value: int)
- int get_input_count()

The number of enabled input ports for this animation node.

---

Curve xfade_curve 

- void set_xfade_curve(value: Curve)
- Curve get_xfade_curve()

Determines how cross-fading between animations is eased. If empty, the transition will be linear. Should be a unit Curve.

---

float xfade_time = 0.0 

- void set_xfade_time(value: float)
- float get_xfade_time()

Cross-fading time (in seconds) between each animation connected to the inputs.

Note: AnimationNodeTransition transitions the current state immediately after the start of the fading. The precise remaining time can only be inferred from the main animation. When AnimationNodeOutput is considered as the most upstream, so the xfade_time is not scaled depending on the downstream delta. See also AnimationNodeOneShot.fadeout_time.

---

## Method Descriptions

bool is_input_loop_broken_at_end(input: int) const 

Returns whether the animation breaks the loop at the end of the loop cycle for transition.

---

bool is_input_reset(input: int) const 

Returns whether the animation restarts when the animation transitions from the other animation.

---

bool is_input_set_as_auto_advance(input: int) const 

Returns true if auto-advance is enabled for the given input index.

---

void set_input_as_auto_advance(input: int, enable: bool) 

Enables or disables auto-advance for the given input index. If enabled, state changes to the next input after playing the animation once. If enabled for the last input state, it loops to the first.

---

void set_input_break_loop_at_end(input: int, enable: bool) 

If true, breaks the loop at the end of the loop cycle for transition, even if the animation is looping.

---

void set_input_reset(input: int, enable: bool) 

If true, the destination animation is restarted when the animation transitions.
# AnimationRootNode

Inherits: AnimationNode < Resource < RefCounted < Object

Inherited By: AnimationNodeAnimation, AnimationNodeBlendSpace1D, AnimationNodeBlendSpace2D, AnimationNodeBlendTree, AnimationNodeStateMachine

Base class for AnimationNodes that hold one or multiple composite animations. Usually used for AnimationTree.tree_root.

## Description

AnimationRootNode is a base class for AnimationNodes that hold a complete animation. A complete animation refers to the output of an AnimationNodeOutput in an AnimationNodeBlendTree or the output of another AnimationRootNode. Used for AnimationTree.tree_root or in other AnimationRootNodes.

Examples of built-in root nodes include AnimationNodeBlendTree (allows blending nodes between each other using various modes), AnimationNodeStateMachine (allows to configure blending and transitions between nodes using a state machine pattern), AnimationNodeBlendSpace2D (allows linear blending between three AnimationNodes), AnimationNodeBlendSpace1D (allows linear blending only between two AnimationNodes).

## Tutorials

- Using AnimationTree
# ArrayMesh

Inherits: Mesh < Resource < RefCounted < Object

Mesh type that provides utility for constructing a surface from arrays.

## Description

The ArrayMesh is used to construct a Mesh by specifying the attributes as arrays.

The most basic example is the creation of a single triangle:

```
var vertices = PackedVector3Array()
vertices.push_back(Vector3(0, 1, 0))
vertices.push_back(Vector3(1, 0, 0))
vertices.push_back(Vector3(0, 0, 1))
# Initialize the ArrayMesh.
var arr_mesh = ArrayMesh.new()
var arrays = []
arrays.resize(Mesh.ARRAY_MAX)
arrays[Mesh.ARRAY_VERTEX] = vertices
# Create the Mesh.
arr_mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)
var m = MeshInstance3D.new()
m.mesh = arr_mesh
```

```
Vector3[] vertices =
[
    new Vector3(0, 1, 0),
    new Vector3(1, 0, 0),
    new Vector3(0, 0, 1),
];
// Initialize the ArrayMesh.
var arrMesh = new ArrayMesh();
Godot.Collections.Array arrays = [];
arrays.Resize((int)Mesh.ArrayType.Max);
arrays[(int)Mesh.ArrayType.Vertex] = vertices;
// Create the Mesh.
arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
var m = new MeshInstance3D();
m.Mesh = arrMesh;
```

The MeshInstance3D is ready to be added to the SceneTree to be shown.

See also ImmediateMesh, MeshDataTool and SurfaceTool for procedural geometry generation.

Note: Godot uses clockwise winding order [https://learnopengl.com/Advanced-OpenGL/Face-culling] for front faces of triangle primitive modes.

## Tutorials

- Procedural geometry using the ArrayMesh

## Properties

BlendShapeMode | blend_shape_mode | 1
AABB | custom_aabb | AABB(0, 0, 0, 0, 0, 0)
ArrayMesh | shadow_mesh |

## Methods

void | add_blend_shape(name: StringName)
void | add_surface_from_arrays(primitive: PrimitiveType, arrays: Array, blend_shapes: Array[Array] = [], lods: Dictionary = {}, flags: BitField[ArrayFormat] = 0)
void | clear_blend_shapes()
void | clear_surfaces()
int | get_blend_shape_count() const
StringName | get_blend_shape_name(index: int) const
Error | lightmap_unwrap(transform: Transform3D, texel_size: float)
void | regen_normal_maps()
void | set_blend_shape_name(index: int, name: StringName)
int | surface_find_by_name(name: String) const
int | surface_get_array_index_len(surf_idx: int) const
int | surface_get_array_len(surf_idx: int) const
BitField[ArrayFormat] | surface_get_format(surf_idx: int) const
String | surface_get_name(surf_idx: int) const
PrimitiveType | surface_get_primitive_type(surf_idx: int) const
void | surface_remove(surf_idx: int)
void | surface_set_name(surf_idx: int, name: String)
void | surface_update_attribute_region(surf_idx: int, offset: int, data: PackedByteArray)
void | surface_update_skin_region(surf_idx: int, offset: int, data: PackedByteArray)
void | surface_update_vertex_region(surf_idx: int, offset: int, data: PackedByteArray)

---

## Property Descriptions

BlendShapeMode blend_shape_mode = 1 

- void set_blend_shape_mode(value: BlendShapeMode)
- BlendShapeMode get_blend_shape_mode()

The blend shape mode.

---

AABB custom_aabb = AABB(0, 0, 0, 0, 0, 0) 

- void set_custom_aabb(value: AABB)
- AABB get_custom_aabb()

Overrides the AABB with one defined by user for use with frustum culling. Especially useful to avoid unexpected culling when using a shader to offset vertices.

---

ArrayMesh shadow_mesh 

- void set_shadow_mesh(value: ArrayMesh)
- ArrayMesh get_shadow_mesh()

An optional mesh which can be used for rendering shadows and the depth prepass. Can be used to increase performance by supplying a mesh with fused vertices and only vertex position data (without normals, UVs, colors, etc.).

Note: This mesh must have exactly the same vertex positions as the source mesh (including the source mesh's LODs, if present). If vertex positions differ, then the mesh will not draw correctly.

---

## Method Descriptions

void add_blend_shape(name: StringName) 

Adds name for a blend shape that will be added with add_surface_from_arrays(). Must be called before surface is added.

---

void add_surface_from_arrays(primitive: PrimitiveType, arrays: Array, blend_shapes: Array[Array] = [], lods: Dictionary = {}, flags: BitField[ArrayFormat] = 0) 

Creates a new surface. Mesh.get_surface_count() will become the surf_idx for this new surface.

Surfaces are created to be rendered using a primitive, which may be any of the values defined in PrimitiveType.

The arrays argument is an array of arrays. Each of the Mesh.ARRAY_MAX elements contains an array with some of the mesh data for this surface as described by the corresponding member of ArrayType or null if it is not used by the surface. For example, arrays[0] is the array of vertices. That first vertex sub-array is always required; the others are optional. Adding an index array puts this surface into "index mode" where the vertex and other arrays become the sources of data and the index array defines the vertex order. All sub-arrays must have the same length as the vertex array (or be an exact multiple of the vertex array's length, when multiple elements of a sub-array correspond to a single vertex) or be empty, except for Mesh.ARRAY_INDEX if it is used.

The blend_shapes argument is an array of vertex data for each blend shape. Each element is an array of the same structure as arrays, but Mesh.ARRAY_VERTEX, Mesh.ARRAY_NORMAL, and Mesh.ARRAY_TANGENT are set if and only if they are set in arrays and all other entries are null.

The lods argument is a dictionary with float keys and PackedInt32Array values. Each entry in the dictionary represents an LOD level of the surface, where the value is the Mesh.ARRAY_INDEX array to use for the LOD level and the key is roughly proportional to the distance at which the LOD stats being used. I.e., increasing the key of an LOD also increases the distance that the objects has to be from the camera before the LOD is used.

The flags argument is the bitwise OR of, as required: One value of ArrayCustomFormat left shifted by ARRAY_FORMAT_CUSTOMn_SHIFT for each custom channel in use, Mesh.ARRAY_FLAG_USE_DYNAMIC_UPDATE, Mesh.ARRAY_FLAG_USE_8_BONE_WEIGHTS, or Mesh.ARRAY_FLAG_USES_EMPTY_VERTEX_ARRAY.

Note: When using indices, it is recommended to only use points, lines, or triangles.

---

void clear_blend_shapes() 

Removes all blend shapes from this ArrayMesh.

---

void clear_surfaces() 

Removes all surfaces from this ArrayMesh.

---

int get_blend_shape_count() const 

Returns the number of blend shapes that the ArrayMesh holds.

---

StringName get_blend_shape_name(index: int) const 

Returns the name of the blend shape at this index.

---

Error lightmap_unwrap(transform: Transform3D, texel_size: float) 

Performs a UV unwrap on the ArrayMesh to prepare the mesh for lightmapping.

---

void regen_normal_maps() 

Regenerates tangents for each of the ArrayMesh's surfaces.

---

void set_blend_shape_name(index: int, name: StringName) 

Sets the name of the blend shape at this index.

---

int surface_find_by_name(name: String) const 

Returns the index of the first surface with this name held within this ArrayMesh. If none are found, -1 is returned.

---

int surface_get_array_index_len(surf_idx: int) const 

Returns the length in indices of the index array in the requested surface (see add_surface_from_arrays()).

---

int surface_get_array_len(surf_idx: int) const 

Returns the length in vertices of the vertex array in the requested surface (see add_surface_from_arrays()).

---

BitField[ArrayFormat] surface_get_format(surf_idx: int) const 

Returns the format mask of the requested surface (see add_surface_from_arrays()).

---

String surface_get_name(surf_idx: int) const 

Gets the name assigned to this surface.

---

PrimitiveType surface_get_primitive_type(surf_idx: int) const 

Returns the primitive type of the requested surface (see add_surface_from_arrays()).

---

void surface_remove(surf_idx: int) 

Removes the surface at the given index from the Mesh, shifting surfaces with higher index down by one.

---

void surface_set_name(surf_idx: int, name: String) 

Sets a name for a given surface.

---

void surface_update_attribute_region(surf_idx: int, offset: int, data: PackedByteArray) 

Updates the attribute buffer of this mesh's surface with the given data. The expected data per attribute is 12 or 8 bytes (4 bytes per float, 2 floats per Vector2, and 3 floats per Vector3) depending on if the mesh is using Vector3 or Vector2 vertices. This value can be determined with RenderingServer.mesh_surface_get_format_attribute_stride().

The starting point of the updates can be changed with offset. The value of offset should be a multiple of 12 bytes in most cases to align to each attribute.

A PackedVector3Array of attribute locations can be converted into a PackedByteArray using PackedVector3Array.to_byte_array() for use in data.

---

void surface_update_skin_region(surf_idx: int, offset: int, data: PackedByteArray) 

Updates the skin buffer of this mesh's surface with the given data. The expected data per skin is 12 or 8 bytes (4 bytes per float, 2 floats per Vector2, and 3 floats per Vector3) depending on if the mesh is using Vector3 or Vector2 vertices. This value can be determined with RenderingServer.mesh_surface_get_format_skin_stride().

The starting point of the updates can be changed with offset. The value of offset should be a multiple of 12 bytes in most cases to align to each skin.

A PackedVector3Array of skin locations can be converted into a PackedByteArray using PackedVector3Array.to_byte_array() for use in data.

---

void surface_update_vertex_region(surf_idx: int, offset: int, data: PackedByteArray) 

Updates the vertex buffer of this mesh's surface with the given data. The expected data per vertex is 12 or 8 bytes (4 bytes per float, 2 floats per Vector2, and 3 floats per Vector3) depending on if the mesh is using Vector3 or Vector2 vertices. This value can be determined with RenderingServer.mesh_surface_get_format_vertex_stride().

The starting point of the updates can be changed with offset. The value of offset should be a multiple of 12 bytes in most cases to align to each vertex.

A PackedVector3Array of vertex locations can be converted into a PackedByteArray using PackedVector3Array.to_byte_array() for use in data.
# ArrayOccluder3D

Inherits: Occluder3D < Resource < RefCounted < Object

3D polygon shape for use with occlusion culling in OccluderInstance3D.

## Description

ArrayOccluder3D stores an arbitrary 3D polygon shape that can be used by the engine's occlusion culling system. This is analogous to ArrayMesh, but for occluders.

See OccluderInstance3D's documentation for instructions on setting up occlusion culling.

## Tutorials

- Occlusion culling

## Properties

PackedInt32Array | indices | PackedInt32Array()
PackedVector3Array | vertices | PackedVector3Array()

## Methods

void | set_arrays(vertices: PackedVector3Array, indices: PackedInt32Array)

---

## Property Descriptions

PackedInt32Array indices = PackedInt32Array() 

- void set_indices(value: PackedInt32Array)
- PackedInt32Array get_indices()

The occluder's index position. Indices determine which points from the vertices array should be drawn, and in which order.

Note: The occluder is always updated after setting this value. If creating occluders procedurally, consider using set_arrays() instead to avoid updating the occluder twice when it's created.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

PackedVector3Array vertices = PackedVector3Array() 

- void set_vertices(value: PackedVector3Array)
- PackedVector3Array get_vertices()

The occluder's vertex positions in local 3D coordinates.

Note: The occluder is always updated after setting this value. If creating occluders procedurally, consider using set_arrays() instead to avoid updating the occluder twice when it's created.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector3Array for more details.

---

## Method Descriptions

void set_arrays(vertices: PackedVector3Array, indices: PackedInt32Array) 

Sets indices and vertices, while updating the final occluder only once after both values are set.
# AtlasTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A texture that crops out part of another Texture2D.

## Description

Texture2D resource that draws only part of its atlas texture, as defined by the region. An additional margin can also be set, which is useful for small adjustments.

Multiple AtlasTexture resources can be cropped from the same atlas. Packing many smaller textures into a singular large texture helps to optimize video memory costs and render calls.

Note: AtlasTexture cannot be used in an AnimatedTexture, and will not tile properly in nodes such as TextureRect or Sprite2D. To tile an AtlasTexture, modify its region instead.

## Properties

Texture2D | atlas |
bool | filter_clip | false
Rect2 | margin | Rect2(0, 0, 0, 0)
Rect2 | region | Rect2(0, 0, 0, 0)
bool | resource_local_to_scene | false (overrides Resource)

---

## Property Descriptions

Texture2D atlas 

- void set_atlas(value: Texture2D)
- Texture2D get_atlas()

The texture that contains the atlas. Can be any type inheriting from Texture2D, including another AtlasTexture.

---

bool filter_clip = false 

- void set_filter_clip(value: bool)
- bool has_filter_clip()

If true, the area outside of the region is clipped to avoid bleeding of the surrounding texture pixels.

---

Rect2 margin = Rect2(0, 0, 0, 0) 

- void set_margin(value: Rect2)
- Rect2 get_margin()

The margin around the region. Useful for small adjustments. If the Rect2.size of this property ("w" and "h" in the editor) is set, the drawn texture is resized to fit within the margin.

---

Rect2 region = Rect2(0, 0, 0, 0) 

- void set_region(value: Rect2)
- Rect2 get_region()

The region used to draw the atlas. If either dimension of the region's size is 0, the value from atlas size will be used for that axis instead.

Note: The image size is always an integer, so the actual region size is rounded down.
# AudioBusLayout

Inherits: Resource < RefCounted < Object

Stores information about the audio buses.

## Description

Stores position, muting, solo, bypass, effects, effect position, volume, and the connections between buses. See AudioServer for usage.
# AudioEffect

Inherits: Resource < RefCounted < Object

Inherited By: AudioEffectAmplify, AudioEffectCapture, AudioEffectChorus, AudioEffectCompressor, AudioEffectDelay, AudioEffectDistortion, AudioEffectEQ, AudioEffectFilter, AudioEffectHardLimiter, AudioEffectLimiter, AudioEffectPanner, AudioEffectPhaser, AudioEffectPitchShift, AudioEffectRecord, AudioEffectReverb, AudioEffectSpectrumAnalyzer, AudioEffectStereoEnhance

Base class for audio effect resources.

## Description

The base Resource for every audio effect. In the editor, an audio effect can be added to the current bus layout through the Audio panel. At run-time, it is also possible to manipulate audio effects through AudioServer.add_bus_effect(), AudioServer.remove_bus_effect(), and AudioServer.get_bus_effect().

When applied on a bus, an audio effect creates a corresponding AudioEffectInstance. The instance is directly responsible for manipulating sound, based on the original audio effect's properties.

## Tutorials

- Audio buses
- Audio effects
- Audio Microphone Record Demo [https://godotengine.org/asset-library/asset/2760]

## Methods

AudioEffectInstance | _instantiate() virtual required

---

## Method Descriptions

AudioEffectInstance _instantiate() virtual required 

Override this method to customize the AudioEffectInstance created when this effect is applied on a bus in the editor's Audio panel, or through AudioServer.add_bus_effect().

```gdscript
extends AudioEffect
@export var strength = 4.0
func _instantiate():
    var effect = CustomAudioEffectInstance.new()
    effect.base = self
    return effect
```

Note: It is recommended to keep a reference to the original AudioEffect in the new instance. Depending on the implementation this allows the effect instance to listen for changes at run-time and be modified accordingly.
# AudioEffectAmplify

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a volume manipulation audio effect to an audio bus.

## Description

Increases or decreases the volume being routed through the audio bus.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | volume_db | 0.0
float | volume_linear |

---

## Property Descriptions

float volume_db = 0.0 

- void set_volume_db(value: float)
- float get_volume_db()

Amount of amplification in dB. Positive values make the sound louder, negative values make it quieter. Value can range from -80 to 24.

---

float volume_linear 

- void set_volume_linear(value: float)
- float get_volume_linear()

Amount of amplification as a linear value.

Note: This member modifies volume_db for convenience. The returned value is equivalent to the result of @GlobalScope.db_to_linear() on volume_db. Setting this member is equivalent to setting volume_db to the result of @GlobalScope.linear_to_db() on a value.
# AudioEffectBandLimitFilter

Inherits: AudioEffectFilter < AudioEffect < Resource < RefCounted < Object

Adds a band-limit filter to an audio bus.

## Description

A "band-limit" filter attenuates the frequencies at AudioEffectFilter.cutoff_hz, and allows frequencies outside the frequency threshold to pass unchanged. It is a wider and weaker version of AudioEffectNotchFilter, and is the opposite of AudioEffectBandPassFilter.

This filter can be used to give more room for other sounds to play at that frequency.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectBandPassFilter

Inherits: AudioEffectFilter < AudioEffect < Resource < RefCounted < Object

Adds a band-pass filter to an audio bus.

## Description

A "band-pass" filter allows the frequencies at AudioEffectFilter.cutoff_hz to pass unchanged, and attenuates frequencies outside the frequency threshold. It is the opposite of AudioEffectBandLimitFilter and AudioEffectNotchFilter.

This filter can be used to emulate sounds coming from weak speakers.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectCapture

Inherits: AudioEffect < Resource < RefCounted < Object

Exposes audio samples from an audio bus in real-time, such that it can be accessed as data.

## Description

Copies all audio frames, also known as "samples" or "audio samples", from the attached audio bus into its internal ring buffer. This effect does not alter the audio. Can be used for storing real-time audio data for playback, and for creating real-time audio visualizations, like an oscilloscope.

Application code should consume these audio frames from this ring buffer using get_buffer() and process it as needed, for example to capture data from an AudioStreamMicrophone, implement application-defined effects, or to transmit audio over the network. When capturing audio data from a microphone, the format of the samples will be stereo 32-bit floating-point PCM.

Unlike AudioEffectRecord, this effect only returns the raw audio samples instead of encoding them into an AudioStream.

## Tutorials

- Audio buses

## Properties

float | buffer_length | 0.1

## Methods

bool | can_get_buffer(frames: int) const
void | clear_buffer()
PackedVector2Array | get_buffer(frames: int)
int | get_buffer_length_frames() const
int | get_discarded_frames() const
int | get_frames_available() const
int | get_pushed_frames() const

---

## Property Descriptions

float buffer_length = 0.1 

- void set_buffer_length(value: float)
- float get_buffer_length()

Length of the internal ring buffer, in seconds. Higher values keep data around for longer, but require more memory. Value can range from 0.01 to 10.

Note: Setting the buffer length will have no effect if already initialized.

---

## Method Descriptions

bool can_get_buffer(frames: int) const 

Returns true if at least frames samples are available to read in the internal ring buffer.

---

void clear_buffer() 

Clears the internal ring buffer.

Note: Calling this during a capture can cause the loss of samples which causes popping in the playback.

---

PackedVector2Array get_buffer(frames: int) 

Gets the next frames samples from the internal ring buffer.

Returns a PackedVector2Array containing exactly frames samples if available, or an empty PackedVector2Array if insufficient data was available.

The samples are signed floating-point PCM between -1 and 1. You will have to scale them if you want to use them as 8 or 16-bit integer samples. (v = 0x7fff * samples[0].x)

---

int get_buffer_length_frames() const 

Returns the total size of the internal ring buffer in number of samples.

---

int get_discarded_frames() const 

Returns the number of samples discarded from the audio bus due to full buffer.

---

int get_frames_available() const 

Returns the number of samples available to read using get_buffer().

---

int get_pushed_frames() const 

Returns the number of samples inserted from the audio bus.
# AudioEffectChorus

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a chorus audio effect to an audio bus.

Gives the impression of multiple audio sources.

## Description

A "chorus" effect creates multiple copies of the original audio (called "voices") with variations in pitch, and layers on top of the original, giving the impression that the sound comes from multiple sources. This creates spectral and spatial movement.

Each voice is played a short period of time after the original audio, controlled by delay. An internal low-frequency oscillator (LFO) controls their pitch, and depth controls the LFO's maximum amount.

In the real world, this kind of effect is found in pianos, choirs, and instrument ensembles.

This effect can also be used to widen mono audio and make digital sounds have a more natural or analog quality.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | dry | 1.0
float | voice/1/cutoff_hz | 8000.0
float | voice/1/delay_ms | 15.0
float | voice/1/depth_ms | 2.0
float | voice/1/level_db | 0.0
float | voice/1/pan | -0.5
float | voice/1/rate_hz | 0.8
float | voice/2/cutoff_hz | 8000.0
float | voice/2/delay_ms | 20.0
float | voice/2/depth_ms | 3.0
float | voice/2/level_db | 0.0
float | voice/2/pan | 0.5
float | voice/2/rate_hz | 1.2
float | voice/3/cutoff_hz |
float | voice/3/delay_ms |
float | voice/3/depth_ms |
float | voice/3/level_db |
float | voice/3/pan |
float | voice/3/rate_hz |
float | voice/4/cutoff_hz |
float | voice/4/delay_ms |
float | voice/4/depth_ms |
float | voice/4/level_db |
float | voice/4/pan |
float | voice/4/rate_hz |
int | voice_count | 2
float | wet | 0.5

## Methods

float | get_voice_cutoff_hz(voice_idx: int) const
float | get_voice_delay_ms(voice_idx: int) const
float | get_voice_depth_ms(voice_idx: int) const
float | get_voice_level_db(voice_idx: int) const
float | get_voice_pan(voice_idx: int) const
float | get_voice_rate_hz(voice_idx: int) const
void | set_voice_cutoff_hz(voice_idx: int, cutoff_hz: float)
void | set_voice_delay_ms(voice_idx: int, delay_ms: float)
void | set_voice_depth_ms(voice_idx: int, depth_ms: float)
void | set_voice_level_db(voice_idx: int, level_db: float)
void | set_voice_pan(voice_idx: int, pan: float)
void | set_voice_rate_hz(voice_idx: int, rate_hz: float)

---

## Property Descriptions

float dry = 1.0 

- void set_dry(value: float)
- float get_dry()

The volume ratio of the original audio. Value can range from 0 to 1.

---

float voice/1/cutoff_hz = 8000.0 

- void set_voice_cutoff_hz(voice_idx: int, cutoff_hz: float)
- float get_voice_cutoff_hz(voice_idx: int) const

The frequency threshold of the voice's low-pass filter in Hz.

---

float voice/1/delay_ms = 15.0 

- void set_voice_delay_ms(voice_idx: int, delay_ms: float)
- float get_voice_delay_ms(voice_idx: int) const

The delay of the voice in milliseconds, compared to the original audio.

---

float voice/1/depth_ms = 2.0 

- void set_voice_depth_ms(voice_idx: int, depth_ms: float)
- float get_voice_depth_ms(voice_idx: int) const

The depth of the voice's low-frequency oscillator in milliseconds.

---

float voice/1/level_db = 0.0 

- void set_voice_level_db(voice_idx: int, level_db: float)
- float get_voice_level_db(voice_idx: int) const

The gain of the voice in dB.

---

float voice/1/pan = -0.5 

- void set_voice_pan(voice_idx: int, pan: float)
- float get_voice_pan(voice_idx: int) const

The pan position of the voice.

---

float voice/1/rate_hz = 0.8 

- void set_voice_rate_hz(voice_idx: int, rate_hz: float)
- float get_voice_rate_hz(voice_idx: int) const

The rate of the voice's low-frequency oscillator in Hz.

---

float voice/2/cutoff_hz = 8000.0 

- void set_voice_cutoff_hz(voice_idx: int, cutoff_hz: float)
- float get_voice_cutoff_hz(voice_idx: int) const

The frequency threshold of the voice's low-pass filter in Hz.

---

float voice/2/delay_ms = 20.0 

- void set_voice_delay_ms(voice_idx: int, delay_ms: float)
- float get_voice_delay_ms(voice_idx: int) const

The delay of the voice in milliseconds, compared to the original audio.

---

float voice/2/depth_ms = 3.0 

- void set_voice_depth_ms(voice_idx: int, depth_ms: float)
- float get_voice_depth_ms(voice_idx: int) const

The depth of the voice's low-frequency oscillator in milliseconds.

---

float voice/2/level_db = 0.0 

- void set_voice_level_db(voice_idx: int, level_db: float)
- float get_voice_level_db(voice_idx: int) const

The gain of the voice in dB.

---

float voice/2/pan = 0.5 

- void set_voice_pan(voice_idx: int, pan: float)
- float get_voice_pan(voice_idx: int) const

The pan position of the voice.

---

float voice/2/rate_hz = 1.2 

- void set_voice_rate_hz(voice_idx: int, rate_hz: float)
- float get_voice_rate_hz(voice_idx: int) const

The rate of the voice's low-frequency oscillator in Hz.

---

float voice/3/cutoff_hz 

- void set_voice_cutoff_hz(voice_idx: int, cutoff_hz: float)
- float get_voice_cutoff_hz(voice_idx: int) const

The frequency threshold of the voice's low-pass filter in Hz.

---

float voice/3/delay_ms 

- void set_voice_delay_ms(voice_idx: int, delay_ms: float)
- float get_voice_delay_ms(voice_idx: int) const

The delay of the voice in milliseconds, compared to the original audio.

---

float voice/3/depth_ms 

- void set_voice_depth_ms(voice_idx: int, depth_ms: float)
- float get_voice_depth_ms(voice_idx: int) const

The depth of the voice's low-frequency oscillator in milliseconds.

---

float voice/3/level_db 

- void set_voice_level_db(voice_idx: int, level_db: float)
- float get_voice_level_db(voice_idx: int) const

The gain of the voice in dB.

---

float voice/3/pan 

- void set_voice_pan(voice_idx: int, pan: float)
- float get_voice_pan(voice_idx: int) const

The pan position of the voice.

---

float voice/3/rate_hz 

- void set_voice_rate_hz(voice_idx: int, rate_hz: float)
- float get_voice_rate_hz(voice_idx: int) const

The rate of the voice's low-frequency oscillator in Hz.

---

float voice/4/cutoff_hz 

- void set_voice_cutoff_hz(voice_idx: int, cutoff_hz: float)
- float get_voice_cutoff_hz(voice_idx: int) const

The frequency threshold of the voice's low-pass filter in Hz.

---

float voice/4/delay_ms 

- void set_voice_delay_ms(voice_idx: int, delay_ms: float)
- float get_voice_delay_ms(voice_idx: int) const

The delay of the voice in milliseconds, compared to the original audio.

---

float voice/4/depth_ms 

- void set_voice_depth_ms(voice_idx: int, depth_ms: float)
- float get_voice_depth_ms(voice_idx: int) const

The depth of the voice's low-frequency oscillator in milliseconds.

---

float voice/4/level_db 

- void set_voice_level_db(voice_idx: int, level_db: float)
- float get_voice_level_db(voice_idx: int) const

The gain of the voice in dB.

---

float voice/4/pan 

- void set_voice_pan(voice_idx: int, pan: float)
- float get_voice_pan(voice_idx: int) const

The pan position of the voice.

---

float voice/4/rate_hz 

- void set_voice_rate_hz(voice_idx: int, rate_hz: float)
- float get_voice_rate_hz(voice_idx: int) const

The rate of the voice's low-frequency oscillator in Hz.

---

int voice_count = 2 

- void set_voice_count(value: int)
- int get_voice_count()

The number of voices in the effect. Value can range from 1 to 4.

---

float wet = 0.5 

- void set_wet(value: float)
- float get_wet()

The volume ratio of all voices. Value can range from 0 to 1.

---

## Method Descriptions

float get_voice_cutoff_hz(voice_idx: int) const 

Returns the frequency threshold of a given voice_idx's low-pass filter in Hz. Frequencies above this value are removed from the voice.

---

float get_voice_delay_ms(voice_idx: int) const 

Returns the delay of a given voice_idx in milliseconds, compared to the original audio.

---

float get_voice_depth_ms(voice_idx: int) const 

Returns the depth of a given voice_idx's low-frequency oscillator in milliseconds.

---

float get_voice_level_db(voice_idx: int) const 

Returns the gain of a given voice_idx in dB.

---

float get_voice_pan(voice_idx: int) const 

Returns the pan position of a given voice_idx. Negative values mean the left channel, positive mean the right.

---

float get_voice_rate_hz(voice_idx: int) const 

Returns the rate of a given voice_idx's low-frequency oscillator in Hz.

---

void set_voice_cutoff_hz(voice_idx: int, cutoff_hz: float) 

Sets the frequency threshold of a given voice_idx's low-pass filter in Hz. Frequencies above cutoff_hz are removed from voice_idx. Value can range from 1 to 20500.

---

void set_voice_delay_ms(voice_idx: int, delay_ms: float) 

Sets the delay of a given voice_idx in milliseconds, compared to the original audio. Value can range from 0 to 50.

---

void set_voice_depth_ms(voice_idx: int, depth_ms: float) 

Sets the depth of a given voice_idx's low-frequency oscillator in milliseconds. Value can range from 0 to 20.

---

void set_voice_level_db(voice_idx: int, level_db: float) 

Sets the gain of a given voice_idx in dB. Value can range from -60 to 24.

---

void set_voice_pan(voice_idx: int, pan: float) 

Sets the pan position of a given voice_idx. Negative values pan the sound to the left, positive pan to the right. Value can range from -1 to 1.

---

void set_voice_rate_hz(voice_idx: int, rate_hz: float) 

Sets the rate of a given voice_idx's low-frequency oscillator in Hz. Value can range from 0.1 to 20.
# AudioEffectCompressor

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a downward compressor audio effect to an audio bus.

Allows control of the dynamic range via a volume threshold and timing controls.

## Description

A "compressor" decreases the volume of sounds when it exceeds a certain volume threshold level.

A compressor can have many uses in a mix:

- To compress the whole volume in the Master bus (although an AudioEffectHardLimiter is probably better).
- To ensure balance of voice audio clips.
- To sidechain, using another bus as a trigger. This decreases the volume of the bus it is attached to, by using the volume from another audio bus for threshold detection. This technique is common in video game mixing to decrease the volume of music and SFX while voices are being heard. This effect is also known as "ducking".
- To accentuate transients by using a long attack, letting sounds exceed the volume threshold level for a short period before compressing them. This can be used to make SFX more punchy.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | attack_us | 20.0
float | gain | 0.0
float | mix | 1.0
float | ratio | 4.0
float | release_ms | 250.0
StringName | sidechain | &""
float | threshold | 0.0

---

## Property Descriptions

float attack_us = 20.0 

- void set_attack_us(value: float)
- float get_attack_us()

Compressor's reaction time when the audio exceeds the volume threshold level, in microseconds. Value can range from 20 to 2000.

---

float gain = 0.0 

- void set_gain(value: float)
- float get_gain()

Gain of the audio signal, in dB. Value can range from -20 to 20.

---

float mix = 1.0 

- void set_mix(value: float)
- float get_mix()

Balance between the original audio and the compressed audio. Value can range from 0 (totally dry) to 1 (totally wet).

---

float ratio = 4.0 

- void set_ratio(value: float)
- float get_ratio()

Amount of compression applied to the audio once it passes the volume threshold level. The higher the ratio, the stronger the compression applied to audio signals that pass the volume threshold level. Value can range from 1 to 48.

---

float release_ms = 250.0 

- void set_release_ms(value: float)
- float get_release_ms()

Compressor's delay time to stop decreasing the volume after the it falls below the volume threshold level, in milliseconds. Value can range from 20 to 2000.

---

StringName sidechain = &"" 

- void set_sidechain(value: StringName)
- StringName get_sidechain()

Audio bus to use for the volume threshold detection.

---

float threshold = 0.0 

- void set_threshold(value: float)
- float get_threshold()

The volume level above which compression is applied to the audio, in dB. Value can range from -60 to 0.
# AudioEffectDelay

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a delay audio effect to an audio bus.

Emulates an echo by playing the input audio back after a period of time.

## Description

A "delay" effect plays the input audio signal back after a period of time. Each repetition is called a "delay tap" or simply "tap". Delay taps may be played back multiple times to create the sound of a repeating, decaying echo. Delay effects range from a subtle echo to a pronounced blending of previous sounds with new sounds.

See also AudioEffectReverb for a blurry, continuous echo.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | dry | 1.0
bool | feedback_active | false
float | feedback_delay_ms | 340.0
float | feedback_level_db | -6.0
float | feedback_lowpass | 16000.0
bool | tap1_active | true
float | tap1_delay_ms | 250.0
float | tap1_level_db | -6.0
float | tap1_pan | 0.2
bool | tap2_active | true
float | tap2_delay_ms | 500.0
float | tap2_level_db | -12.0
float | tap2_pan | -0.4

---

## Property Descriptions

float dry = 1.0 

- void set_dry(value: float)
- float get_dry()

The volume ratio of the original audio. Value can range from 0 to 1.

---

bool feedback_active = false 

- void set_feedback_active(value: bool)
- bool is_feedback_active()

If true, feedback is enabled, repeating taps after they are played.

---

float feedback_delay_ms = 340.0 

- void set_feedback_delay_ms(value: float)
- float get_feedback_delay_ms()

Feedback delay time in milliseconds. Value can range from 0 to 1500.

---

float feedback_level_db = -6.0 

- void set_feedback_level_db(value: float)
- float get_feedback_level_db()

Gain for feedback, in dB. Value can range from -60 to 0.

---

float feedback_lowpass = 16000.0 

- void set_feedback_lowpass(value: float)
- float get_feedback_lowpass()

Low-pass filter for feedback, in Hz. Frequencies above this value are filtered out. Value can range from 1 to 16000.

---

bool tap1_active = true 

- void set_tap1_active(value: bool)
- bool is_tap1_active()

If true, the first tap will be enabled.

---

float tap1_delay_ms = 250.0 

- void set_tap1_delay_ms(value: float)
- float get_tap1_delay_ms()

First tap delay time in milliseconds, compared to the original audio. Value can range from 0 to 1500.

---

float tap1_level_db = -6.0 

- void set_tap1_level_db(value: float)
- float get_tap1_level_db()

Gain for the first tap, in dB. Value can range from -60 to 0.

---

float tap1_pan = 0.2 

- void set_tap1_pan(value: float)
- float get_tap1_pan()

Pan position for the first tap. Negative values pan the sound to the left, positive pan to the right. Value can range from -1 to 1.

---

bool tap2_active = true 

- void set_tap2_active(value: bool)
- bool is_tap2_active()

If true, the second tap will be enabled.

---

float tap2_delay_ms = 500.0 

- void set_tap2_delay_ms(value: float)
- float get_tap2_delay_ms()

Second tap delay time in milliseconds, compared to the original audio. Value can range from 0 to 1500.

---

float tap2_level_db = -12.0 

- void set_tap2_level_db(value: float)
- float get_tap2_level_db()

Gain for the second tap, in dB. Value can range from -60 to 0.

---

float tap2_pan = -0.4 

- void set_tap2_pan(value: float)
- float get_tap2_pan()

Pan position for the second tap. Negative values pan the sound to the left, positive pan to the right. Value can range from -1 to 1.
# AudioEffectDistortion

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a distortion audio effect to an audio bus.

Remaps audio samples using a nonlinear function to achieve a distorted sound.

## Description

A "distortion" effect modifies the waveform via a nonlinear mathematical function (see available ones in Mode), based on the amplitude of the waveform's samples.

Note: In a nonlinear function, an input sample at x amplitude value, will either have its amplitude increased or decreased to a y value, based on the function value at x, which is why even at the same drive, the output sound will vary depending on the input's volume. To change the volume while maintaining the output waveform, use post_gain.

In this effect, each type is a different nonlinear function. The different types available are: clip, atan, lofi (bitcrush), overdrive, and waveshape. Every distortion type available here is symmetric: negative amplitude values are affected the same way as positive ones.

Although distortion will always change frequency content, usually by introducing high harmonics, different distortion types offer a range of sound qualities; from "soft" and "warm", to "crunchy" and "abrasive".

For games, it can help simulate sound coming from some saturated device or speaker very efficiently. It can also help the audio stand out in a mix, by introducing higher frequencies and increasing the volume.

Note: Although usually imperceptible, an enabled distortion effect still changes the sound even when drive is set to 0. This is not a bug. If this behavior is undesirable, consider disabling the effect using AudioServer.set_bus_effect_enabled().

## Tutorials

- Audio buses
- Audio effects

## Properties

float | drive | 0.0
float | keep_hf_hz | 16000.0
Mode | mode | 0
float | post_gain | 0.0
float | pre_gain | 0.0

---

## Enumerations

enum Mode
Mode MODE_CLIP = 0

Flattens the waveform at 0 dB in a sharp manner. drive increases amplitude of samples exponentially. This mode functions as a hard clipper if drive is set to 0, and is the only mode that clips audio signals at 0 dB.

Mode MODE_ATAN = 1

Flattens the waveform in a smooth manner, following an arctangent curve. The audio decreases in volume, before flattening peaks to PI * 4.0 (linear value), if it was normalized beforehand.

Mode MODE_LOFI = 2

Decreases audio bit depth to achieve a low-resolution audio signal, going from 16-bit to 2-bit. Can be used to emulate the sound of early digital audio devices.

Mode MODE_OVERDRIVE = 3

Emulates the warm distortion produced by a field effect transistor, which is commonly used in solid-state musical instrument amplifiers. drive has no effect in this mode.

Mode MODE_WAVESHAPE = 4

Flattens the waveform in a smooth manner, until it reaches a sharp peak at drive = 1, following a generic absolute sigmoid function.

---

## Property Descriptions

float drive = 0.0 

- void set_drive(value: float)
- float get_drive()

Distortion intensity. Controls how much of the input audio is affected by the distortion curve by moving from a linear function to a nonlinear one. Value can range from 0 to 1.

---

float keep_hf_hz = 16000.0 

- void set_keep_hf_hz(value: float)
- float get_keep_hf_hz()

High-pass filter, in Hz. Frequencies higher than this value will not be affected by the distortion. Value can range from 1 to 20000.

---

Mode mode = 0 

- void set_mode(value: Mode)
- Mode get_mode()

Distortion type. Changes the nonlinear function used to distort the waveform. See Mode.

---

float post_gain = 0.0 

- void set_post_gain(value: float)
- float get_post_gain()

Gain after the effect, in dB. Value can range from -80 to 24.

---

float pre_gain = 0.0 

- void set_pre_gain(value: float)
- float get_pre_gain()

Gain before the effect, in dB. Value can range from -60 to 60.
# AudioEffectEQ

Inherits: AudioEffect < Resource < RefCounted < Object

Inherited By: AudioEffectEQ10, AudioEffectEQ21, AudioEffectEQ6

Base class for audio equalizers (EQ). Gives you control over frequencies.

Use it to create a custom equalizer if AudioEffectEQ6, AudioEffectEQ10, or AudioEffectEQ21 don't fit your needs.

## Description

An "equalizer" gives you control over the gain of frequencies in the entire spectrum, by allowing their adjustment through bands. A band is a point in the frequency spectrum, and each band means a division of the spectrum that can be adjusted.

Use equalizers to compensate for existing deficiencies in the audio, make room for other elements, or remove undesirable frequencies. AudioEffectEQs are useful on the Master bus to balance the entire mix or give it more character. They are also useful when a game is run on a mobile device, to adjust the mix to that kind of speakers (it can be disabled when headphones are plugged in).

## Tutorials

- Audio buses
- Audio effects

## Methods

int | get_band_count() const
float | get_band_gain_db(band_idx: int) const
void | set_band_gain_db(band_idx: int, volume_db: float)

---

## Method Descriptions

int get_band_count() const 

Returns the number of bands of the equalizer.

---

float get_band_gain_db(band_idx: int) const 

Returns the band's gain at the specified index, in dB.

---

void set_band_gain_db(band_idx: int, volume_db: float) 

Sets band's gain at the specified index, in dB.
# AudioEffectEQ10

Inherits: AudioEffectEQ < AudioEffect < Resource < RefCounted < Object

Adds a 10-band equalizer audio effect to an audio bus.

Gives you control over frequencies from 31 Hz to 16000 Hz. Each frequency can be modulated between -60/+24 dB.

## Description

Frequency bands:

Band 1: 31 Hz

Band 2: 62 Hz

Band 3: 125 Hz

Band 4: 250 Hz

Band 5: 500 Hz

Band 6: 1000 Hz

Band 7: 2000 Hz

Band 8: 4000 Hz

Band 9: 8000 Hz

Band 10: 16000 Hz

See also AudioEffectEQ, AudioEffectEQ6, AudioEffectEQ21.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectEQ21

Inherits: AudioEffectEQ < AudioEffect < Resource < RefCounted < Object

Adds a 21-band equalizer audio effect to an audio bus.

Gives you control over frequencies from 22 Hz to 22000 Hz. Each frequency can be modulated between -60/+24 dB.

## Description

Frequency bands:

Band 1: 22 Hz

Band 2: 32 Hz

Band 3: 44 Hz

Band 4: 63 Hz

Band 5: 90 Hz

Band 6: 125 Hz

Band 7: 175 Hz

Band 8: 250 Hz

Band 9: 350 Hz

Band 10: 500 Hz

Band 11: 700 Hz

Band 12: 1000 Hz

Band 13: 1400 Hz

Band 14: 2000 Hz

Band 15: 2800 Hz

Band 16: 4000 Hz

Band 17: 5600 Hz

Band 18: 8000 Hz

Band 19: 11000 Hz

Band 20: 16000 Hz

Band 21: 22000 Hz

See also AudioEffectEQ, AudioEffectEQ6, AudioEffectEQ10.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectEQ6

Inherits: AudioEffectEQ < AudioEffect < Resource < RefCounted < Object

Adds a 6-band equalizer audio effect to an audio bus.

Gives you control over frequencies from 32 Hz to 10000 Hz. Each frequency can be modulated between -60/+24 dB.

## Description

Frequency bands:

Band 1: 32 Hz

Band 2: 100 Hz

Band 3: 320 Hz

Band 4: 1000 Hz

Band 5: 3200 Hz

Band 6: 10000 Hz

See also AudioEffectEQ, AudioEffectEQ10, AudioEffectEQ21.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectFilter

Inherits: AudioEffect < Resource < RefCounted < Object

Inherited By: AudioEffectBandLimitFilter, AudioEffectBandPassFilter, AudioEffectHighPassFilter, AudioEffectHighShelfFilter, AudioEffectLowPassFilter, AudioEffectLowShelfFilter, AudioEffectNotchFilter

Base class for filters. Use effects that inherit this class instead of using it directly.

## Description

A "filter" controls the gain of frequencies, using cutoff_hz as a frequency threshold. Filters can help to give room for each sound, and create interesting effects.

There are different types of filter that inherit this class:

Shelf filters: AudioEffectLowShelfFilter and AudioEffectHighShelfFilter

Band-pass and notch filters: AudioEffectBandPassFilter, AudioEffectBandLimitFilter, and AudioEffectNotchFilter

Low/high-pass filters: AudioEffectLowPassFilter and AudioEffectHighPassFilter

## Tutorials

- Audio buses
- Audio effects

## Properties

float | cutoff_hz | 2000.0
FilterDB | db | 0
float | gain | 1.0
float | resonance | 0.5

---

## Enumerations

enum FilterDB
FilterDB FILTER_6DB = 0

Cutting off at 6 dB per octave. One octave is twice the frequency above cutoff_hz, or half the frequency below cutoff_hz.

FilterDB FILTER_12DB = 1

Cutting off at 12 dB per octave. One octave is twice the frequency above cutoff_hz, or half the frequency below cutoff_hz.

FilterDB FILTER_18DB = 2

Cutting off at 18 dB per octave. One octave is twice the frequency above cutoff_hz, or half the frequency below cutoff_hz.

FilterDB FILTER_24DB = 3

Cutting off at 24 dB per octave. One octave is twice the frequency above cutoff_hz, or half the frequency below cutoff_hz.

---

## Property Descriptions

float cutoff_hz = 2000.0 

- void set_cutoff(value: float)
- float get_cutoff()

Frequency threshold for the filter, in Hz. Value can range from 1 to 20500.

---

FilterDB db = 0 

- void set_db(value: FilterDB)
- FilterDB get_db()

Steepness of the cutoff curve in dB per octave (twice the frequency above cutoff_hz, or half the frequency below cutoff_hz), also known as the "order" of the filter. Higher orders have a more aggressive cutoff.

---

float gain = 1.0 

- void set_gain(value: float)
- float get_gain()

Gain of the frequencies affected by the filter. This property is only available for AudioEffectLowShelfFilter and AudioEffectHighShelfFilter. Value can range from 0 to 4.

---

float resonance = 0.5 

- void set_resonance(value: float)
- float get_resonance()

Gain at or directly next to the cutoff_hz frequency threshold. Value can range from 0 to 1.

Its exact behavior depends on the selected filter type:

- For shelf filters, it accentuates or masks the order by increasing frequencies right next to the cutoff_hz frequency and decreasing frequencies on the opposite side.
- For the band-pass and notch filters, it widens or narrows the filter at the cutoff_hz frequency threshold.
- For low/high-pass filters, it increases or decreases frequencies at the cutoff_hz frequency threshold.
# AudioEffectHardLimiter

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a limiter audio effect to an audio bus.

Prevents audio signals from exceeding a specified volume level.

## Description

A "limiter" disallows audio signals from exceeding a given volume threshold level in dB. Hard limiters predict volume peaks, and will smoothly apply gain reduction when a peak crosses the ceiling threshold level to prevent clipping. It preserves the waveform and prevents it from crossing the ceiling threshold level. Adding one in the Master bus is recommended as a safety measure to prevent sudden volume peaks from occurring, and to prevent distortion caused by clipping, when the volume exceeds 0 dB.

If clipping is desired, consider AudioEffectDistortion.MODE_CLIP.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | ceiling_db | -0.3
float | pre_gain_db | 0.0
float | release | 0.1

---

## Property Descriptions

float ceiling_db = -0.3 

- void set_ceiling_db(value: float)
- float get_ceiling_db()

The waveform's maximum allowed value, in dB. This value can range from -24 to 0.

The default value of -0.3 prevents potential inter-sample peaks (ISP) from crossing over 0 dB, which can cause slight distortion on some older hardware.

---

float pre_gain_db = 0.0 

- void set_pre_gain_db(value: float)
- float get_pre_gain_db()

Gain before limiting, in dB. Value can range from -24 to 24.

---

float release = 0.1 

- void set_release(value: float)
- float get_release()

Time it takes in seconds for the gain reduction to fully release. Value can range from 0.01 to 3.
# AudioEffectHighPassFilter

Inherits: AudioEffectFilter < AudioEffect < Resource < RefCounted < Object

Adds a high-pass filter to an audio bus.

## Description

A "high-pass" filter attenuates frequencies lower than AudioEffectFilter.cutoff_hz and allows higher frequencies to pass unchanged.

This filter can be used to remove "strength" from a sound, and give low-end space for basses and impact sounds.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectHighShelfFilter

Inherits: AudioEffectFilter < AudioEffect < Resource < RefCounted < Object

Adds a high-shelf filter to an audio bus.

## Description

A "high-shelf" filter controls the gain of all frequencies above AudioEffectFilter.cutoff_hz.

This filter can be used to increase or decrease clarity of a sound.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectLimiter

Deprecated: Use AudioEffectHardLimiter instead.

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a soft-clip limiter audio effect to an audio bus.

## Description

A "limiter" is an audio effect designed to stop audio signals from exceeding a specified volume threshold level, and usually works by decreasing the volume or soft-clipping the audio. Adding one in the Master bus is always recommended to prevent clipping when the volume goes above 0 dB.

Soft clipping starts to decrease the peaks a little below the volume threshold level and progressively increases its effect as the input volume increases such that the threshold level is never exceeded.

If hard clipping is desired, consider AudioEffectDistortion.MODE_CLIP.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | ceiling_db | -0.1
float | soft_clip_db | 2.0
float | soft_clip_ratio | 10.0
float | threshold_db | 0.0

---

## Property Descriptions

float ceiling_db = -0.1 

- void set_ceiling_db(value: float)
- float get_ceiling_db()

The waveform's maximum allowed value, in dB. Value can range from -20 to -0.1.

---

float soft_clip_db = 2.0 

- void set_soft_clip_db(value: float)
- float get_soft_clip_db()

Modifies the volume of the limited waves, in dB. Value can range from 0 to 6.

---

float soft_clip_ratio = 10.0 

- void set_soft_clip_ratio(value: float)
- float get_soft_clip_ratio()

This property has no effect on the audio. Use AudioEffectHardLimiter instead, as this Limiter effect is deprecated.

---

float threshold_db = 0.0 

- void set_threshold_db(value: float)
- float get_threshold_db()

The volume threshold level from which the limiter begins to be active, in dB. Value can range from -30 to 0.
# AudioEffectLowPassFilter

Inherits: AudioEffectFilter < AudioEffect < Resource < RefCounted < Object

Adds a low-pass filter to an audio bus.

## Description

A "low-pass" filter attenuates frequencies higher than AudioEffectFilter.cutoff_hz and allows lower frequencies to pass unchanged.

This filter can be used to muffle sounds.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectLowShelfFilter

Inherits: AudioEffectFilter < AudioEffect < Resource < RefCounted < Object

Adds a low-shelf filter to an audio bus.

## Description

A "low-shelf" filter controls the gain of all frequencies below AudioEffectFilter.cutoff_hz.

This filter can be used to adjust the "strength" of a sound, by increasing or decreasing its low-end.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectNotchFilter

Inherits: AudioEffectFilter < AudioEffect < Resource < RefCounted < Object

Adds a notch filter to an audio bus.

## Description

A "notch" filter attenuates frequencies at AudioEffectFilter.cutoff_hz and allows frequencies outside the frequency threshold to pass unchanged. It is a narrower and stronger version of AudioEffectBandLimitFilter, and is the opposite of AudioEffectBandPassFilter.

This filter can be used to give more room for other sounds to play at that frequency. Because of how much it attenuates frequencies, it can also be used to completely remove undesired frequencies.

## Tutorials

- Audio buses
- Audio effects
# AudioEffectPanner

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a panner audio effect to an audio bus.

Pans the sound left or right.

## Description

Determines how much of the audio signal is sent to the left and right channels. This helps with audio spatialization, giving sounds distinct places in a mix.

AudioStreamPlayer2D and AudioStreamPlayer3D handle panning automatically, following where the source of the sound is on the screen.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | pan | 0.0

---

## Property Descriptions

float pan = 0.0 

- void set_pan(value: float)
- float get_pan()

Pan position. Negative values pan the sound to the left, positive pan to the right. Value can range from -1 to 1.
# AudioEffectPhaser

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a phaser audio effect to an audio bus.

Creates several notch and peak filters that sweep across the spectrum.

## Description

A "phaser" effect creates a copy of the original audio that phase-rotates differently across the entire frequency spectrum, with the use of a series of all-pass filter stages (6 in this effect). This copy modulates with a low-frequency oscillator and combines with the original audio, resulting in peaks and troughs that sweep across the spectrum.

This effect can be used to create a "glassy" or "bubbly" sound.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | depth | 1.0
float | feedback | 0.7
float | range_max_hz | 1600.0
float | range_min_hz | 440.0
float | rate_hz | 0.5

---

## Property Descriptions

float depth = 1.0 

- void set_depth(value: float)
- float get_depth()

Intensity of the effect. Value can range from 0.1 to 4.0.

---

float feedback = 0.7 

- void set_feedback(value: float)
- float get_feedback()

The volume ratio of the filtered audio that is fed back to the all-pass filters. The higher the value, the sharper and louder the peak filters created by the effect. Value can range from 0.1 to 0.9.

---

float range_max_hz = 1600.0 

- void set_range_max_hz(value: float)
- float get_range_max_hz()

Determines the maximum frequency affected by the low-frequency oscillator modulations, in Hz. Value can range from 10 to 10000.

---

float range_min_hz = 440.0 

- void set_range_min_hz(value: float)
- float get_range_min_hz()

Determines the minimum frequency affected by the low-frequency oscillator modulations, in Hz. Value can range from 10 to 10000.

---

float rate_hz = 0.5 

- void set_rate_hz(value: float)
- float get_rate_hz()

Adjusts the rate in Hz at which the effect sweeps up and down across the frequency range. Value can range from 0.01 to 20.
# AudioEffectPitchShift

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a pitch-shifting audio effect to an audio bus.

Raises or lowers the pitch of the input audio.

## Description

Allows modulation of pitch without modifying speed. All frequencies can be raised or lowered with minimal effect on transients.

## Tutorials

- Audio buses
- Audio effects

## Properties

FFTSize | fft_size | 3
int | oversampling | 4
float | pitch_scale | 1.0

---

## Enumerations

enum FFTSize
FFTSize FFT_SIZE_256 = 0

Use a buffer of 256 samples for the Fast Fourier transform. Lowest latency, but least stable over time.

FFTSize FFT_SIZE_512 = 1

Use a buffer of 512 samples for the Fast Fourier transform. Low latency, but less stable over time.

FFTSize FFT_SIZE_1024 = 2

Use a buffer of 1024 samples for the Fast Fourier transform. This is a compromise between latency and stability over time.

FFTSize FFT_SIZE_2048 = 3

Use a buffer of 2048 samples for the Fast Fourier transform. High latency, but stable over time.

FFTSize FFT_SIZE_4096 = 4

Use a buffer of 4096 samples for the Fast Fourier transform. Highest latency, but most stable over time.

FFTSize FFT_SIZE_MAX = 5

Represents the size of the FFTSize enum.

---

## Property Descriptions

FFTSize fft_size = 3 

- void set_fft_size(value: FFTSize)
- FFTSize get_fft_size()

The size of the Fast Fourier transform [https://en.wikipedia.org/wiki/Fast_Fourier_transform] buffer. Higher values smooth out the effect over time, but have greater latency. The effects of this higher latency are especially noticeable on audio signals that have sudden amplitude changes.

---

int oversampling = 4 

- void set_oversampling(value: int)
- int get_oversampling()

The oversampling factor to use. Higher values result in better quality, but are more demanding on the CPU and may cause audio cracking if the CPU can't keep up.

---

float pitch_scale = 1.0 

- void set_pitch_scale(value: float)
- float get_pitch_scale()

The pitch scale to use. 1.0 is the default pitch and plays sounds unaffected. pitch_scale can range from 0 (infinitely low pitch, inaudible) to 16 (16 times higher than the initial pitch).
# AudioEffectRecord

Inherits: AudioEffect < Resource < RefCounted < Object

Audio effect used for recording the sound from an audio bus.

## Description

Allows the user to record the sound from an audio bus into an AudioStreamWAV. When used on the Master audio bus, this includes all audio output by Godot.

Unlike AudioEffectCapture, this effect encodes the recording with the given format (8-bit, 16-bit, or compressed) instead of giving access to the raw audio samples.

Can be used (with an AudioStreamMicrophone) to record from a microphone.

Note: ProjectSettings.audio/driver/enable_input must be true for audio input to work. See also that setting's description for caveats related to permissions and operating system privacy settings.

## Tutorials

- Recording with microphone
- Audio Microphone Record Demo [https://godotengine.org/asset-library/asset/2760]

## Properties

Format | format | 1

## Methods

AudioStreamWAV | get_recording() const
bool | is_recording_active() const
void | set_recording_active(record: bool)

---

## Property Descriptions

Format format = 1 

- void set_format(value: Format)
- Format get_format()

Specifies the format in which the sample will be recorded.

---

## Method Descriptions

AudioStreamWAV get_recording() const 

Returns the recorded sample.

---

bool is_recording_active() const 

Returns whether the recording is active or not.

---

void set_recording_active(record: bool) 

If true, the sound will be recorded. Note that restarting the recording will remove the previously recorded sample.
# AudioEffectReverb

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a reverberation audio effect to an audio bus.

Emulates an echo by playing a blurred version of the input audio.

## Description

A "reverb" effect plays the input audio back continuously, decaying over a period of time. It simulates sounds in different kinds of spaces, ranging from small rooms, to big caverns.

See also AudioEffectDelay for a non-blurry type of echo.

## Tutorials

- Audio buses
- Audio effects
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

float | damping | 0.5
float | dry | 1.0
float | hipass | 0.0
float | predelay_feedback | 0.4
float | predelay_msec | 150.0
float | room_size | 0.8
float | spread | 1.0
float | wet | 0.5

---

## Property Descriptions

float damping = 0.5 

- void set_damping(value: float)
- float get_damping()

Defines how reflective the imaginary room's walls are. The more reflective, the more high frequency content the reverb has. Value can range from 0 to 1.

---

float dry = 1.0 

- void set_dry(value: float)
- float get_dry()

The volume ratio of the original audio. At 0, only the modified audio is outputted. Value can range from 0 to 1.

---

float hipass = 0.0 

- void set_hpf(value: float)
- float get_hpf()

High-pass filter allows frequencies higher than a certain cutoff threshold and attenuates frequencies lower than the cutoff threshold. Value can range from 0 to 1.

---

float predelay_feedback = 0.4 

- void set_predelay_feedback(value: float)
- float get_predelay_feedback()

Gain of early reflection copies. At higher values, early reflection copies are louder and ring out for longer. Value can range from 0 to 1.

---

float predelay_msec = 150.0 

- void set_predelay_msec(value: float)
- float get_predelay_msec()

Time between the original audio and the early reflections of the reverb signal, in milliseconds. Value can range from 20 to 500.

---

float room_size = 0.8 

- void set_room_size(value: float)
- float get_room_size()

Dimensions of simulated room. Bigger means more echoes. Value can range from 0 to 1.

---

float spread = 1.0 

- void set_spread(value: float)
- float get_spread()

Widens or narrows the stereo image of the reverb tail. At 1, it fully widens. Value can range from 0 to 1.

---

float wet = 0.5 

- void set_wet(value: float)
- float get_wet()

The volume ratio of the modified audio. At 0, only the original audio is outputted. Value can range from 0 to 1.
# AudioEffectSpectrumAnalyzer

Inherits: AudioEffect < Resource < RefCounted < Object

Creates an AudioEffectInstance which performs frequency analysis and exposes results to be accessed in real-time.

## Description

Calculates a Fourier Transform of the audio signal. This effect does not alter the audio. Can be used for creating real-time audio visualizations, like a spectrogram.

This resource configures an AudioEffectSpectrumAnalyzerInstance, which performs the actual analysis at runtime. An instance should be obtained with AudioServer.get_bus_effect_instance() to make use of this effect.

## Tutorials

- Audio buses
- Audio effects
- Audio Spectrum Visualizer Demo [https://godotengine.org/asset-library/asset/2762]

## Properties

float | buffer_length | 2.0
FFTSize | fft_size | 2

---

## Enumerations

enum FFTSize
FFTSize FFT_SIZE_256 = 0

Use a buffer of 256 samples for the Fast Fourier transform. Lowest latency, but least stable over time.

FFTSize FFT_SIZE_512 = 1

Use a buffer of 512 samples for the Fast Fourier transform. Low latency, but less stable over time.

FFTSize FFT_SIZE_1024 = 2

Use a buffer of 1024 samples for the Fast Fourier transform. This is a compromise between latency and stability over time.

FFTSize FFT_SIZE_2048 = 3

Use a buffer of 2048 samples for the Fast Fourier transform. High latency, but stable over time.

FFTSize FFT_SIZE_4096 = 4

Use a buffer of 4096 samples for the Fast Fourier transform. Highest latency, but most stable over time.

FFTSize FFT_SIZE_MAX = 5

Represents the size of the FFTSize enum.

---

## Property Descriptions

float buffer_length = 2.0 

- void set_buffer_length(value: float)
- float get_buffer_length()

The length of the buffer to keep, in seconds. Higher values keep data around for longer, but require more memory. Value can range from 0.1 to 4.

---

FFTSize fft_size = 2 

- void set_fft_size(value: FFTSize)
- FFTSize get_fft_size()

The size of the Fast Fourier transform [https://en.wikipedia.org/wiki/Fast_Fourier_transform] buffer. Higher values smooth out the spectrum analysis over time, but have greater latency. The effects of this higher latency are especially noticeable with sudden amplitude changes.
# AudioEffectStereoEnhance

Inherits: AudioEffect < Resource < RefCounted < Object

Adds a stereo manipulation audio effect to an audio bus.

Controls gain of the side channels, and widens the stereo image.

## Description

Adjusts gain of the left and right channels, and makes mono sounds stereo through phase shifting.

## Tutorials

- Audio buses
- Audio effects

## Properties

float | pan_pullout | 1.0
float | surround | 0.0
float | time_pullout_ms | 0.0

---

## Property Descriptions

float pan_pullout = 1.0 

- void set_pan_pullout(value: float)
- float get_pan_pullout()

Gain of the side channels, if they exist. A value of 0 will downmix stereo to mono. Value can range from 0 to 4.

---

float surround = 0.0 

- void set_surround(value: float)
- float get_surround()

Widens the stereo image through phase shifting in conjunction with time_pullout_ms. Just pans sound to the left channel if time_pullout_ms is 0. Value can range from 0 to 1.

---

float time_pullout_ms = 0.0 

- void set_time_pullout(value: float)
- float get_time_pullout()

Widens the stereo image through phase shifting in conjunction with surround. Just delays the right channel if surround is 0. Value is in milliseconds, and can range from 0 to 50.
# AudioStream

Inherits: Resource < RefCounted < Object

Inherited By: AudioStreamGenerator, AudioStreamInteractive, AudioStreamMicrophone, AudioStreamMP3, AudioStreamOggVorbis, AudioStreamPlaylist, AudioStreamPolyphonic, AudioStreamRandomizer, AudioStreamSynchronized, AudioStreamWAV

Base class for audio streams.

## Description

Base class for audio streams. Audio streams are used for sound effects and music playback, and support WAV (via AudioStreamWAV), Ogg (via AudioStreamOggVorbis), and MP3 (via AudioStreamMP3) file formats.

## Tutorials

- Audio streams
- Audio Generator Demo [https://godotengine.org/asset-library/asset/2759]
- Audio Microphone Record Demo [https://godotengine.org/asset-library/asset/2760]
- Audio Spectrum Visualizer Demo [https://godotengine.org/asset-library/asset/2762]

## Methods

int | _get_bar_beats() virtual const
int | _get_beat_count() virtual const
float | _get_bpm() virtual const
float | _get_length() virtual const
Array[Dictionary] | _get_parameter_list() virtual const
String | _get_stream_name() virtual const
Dictionary | _get_tags() virtual const
bool | _has_loop() virtual const
AudioStreamPlayback | _instantiate_playback() virtual required const
bool | _is_monophonic() virtual const
bool | can_be_sampled() const
AudioSample | generate_sample() const
float | get_length() const
AudioStreamPlayback | instantiate_playback()
bool | is_meta_stream() const
bool | is_monophonic() const

---

## Signals

parameter_list_changed() 

Signal to be emitted to notify when the parameter list changed.

---

## Method Descriptions

int _get_bar_beats() virtual const 

Override this method to return the bar beats of this stream.

---

int _get_beat_count() virtual const 

Overridable method. Should return the total number of beats of this audio stream. Used by the engine to determine the position of every beat.

Ideally, the returned value should be based off the stream's sample rate (AudioStreamWAV.mix_rate, for example).

---

float _get_bpm() virtual const 

Overridable method. Should return the tempo of this audio stream, in beats per minute (BPM). Used by the engine to determine the position of every beat.

Ideally, the returned value should be based off the stream's sample rate (AudioStreamWAV.mix_rate, for example).

---

float _get_length() virtual const 

Override this method to customize the returned value of get_length(). Should return the length of this audio stream, in seconds.

---

Array[Dictionary] _get_parameter_list() virtual const 

Return the controllable parameters of this stream. This array contains dictionaries with a property info description format (see Object.get_property_list()). Additionally, the default value for this parameter must be added tho each dictionary in "default_value" field.

---

String _get_stream_name() virtual const 

Override this method to customize the name assigned to this audio stream. Unused by the engine.

---

Dictionary _get_tags() virtual const 

Override this method to customize the tags for this audio stream. Should return a Dictionary of strings with the tag as the key and its content as the value.

Commonly used tags include title, artist, album, tracknumber, and date.

---

bool _has_loop() virtual const 

Override this method to return true if this stream has a loop.

---

AudioStreamPlayback _instantiate_playback() virtual required const 

Override this method to customize the returned value of instantiate_playback(). Should return a new AudioStreamPlayback created when the stream is played (such as by an AudioStreamPlayer).

---

bool _is_monophonic() virtual const 

Override this method to customize the returned value of is_monophonic(). Should return true if this audio stream only supports one channel.

---

bool can_be_sampled() const 

Experimental: This method may be changed or removed in future versions.

Returns if the current AudioStream can be used as a sample. Only static streams can be sampled.

---

AudioSample generate_sample() const 

Experimental: This method may be changed or removed in future versions.

Generates an AudioSample based on the current stream.

---

float get_length() const 

Returns the length of the audio stream in seconds. If this stream is an AudioStreamRandomizer, returns the length of the last played stream. If this stream has an indefinite length (such as for AudioStreamGenerator and AudioStreamMicrophone), returns 0.0.

---

AudioStreamPlayback instantiate_playback() 

Returns a newly created AudioStreamPlayback intended to play this audio stream. Useful for when you want to extend _instantiate_playback() but call instantiate_playback() from an internally held AudioStream subresource. An example of this can be found in the source code for AudioStreamRandomPitch::instantiate_playback.

---

bool is_meta_stream() const 

Returns true if the stream is a collection of other streams, false otherwise.

---

bool is_monophonic() const 

Returns true if this audio stream only supports one channel (monophony), or false if the audio stream supports two or more channels (polyphony).
# AudioStreamGenerator

Inherits: AudioStream < Resource < RefCounted < Object

An audio stream with utilities for procedural sound generation.

## Description

AudioStreamGenerator is a type of audio stream that does not play back sounds on its own; instead, it expects a script to generate audio data for it. See also AudioStreamGeneratorPlayback.

Here's a sample on how to use it to generate a sine wave:

```
var playback # Will hold the AudioStreamGeneratorPlayback.
@onready var sample_hz = $AudioStreamPlayer.stream.mix_rate
var pulse_hz = 440.0 # The frequency of the sound wave.
var phase = 0.0
func _ready():
    $AudioStreamPlayer.play()
    playback = $AudioStreamPlayer.get_stream_playback()
    fill_buffer()
func fill_buffer():
    var increment = pulse_hz / sample_hz
    var frames_available = playback.get_frames_available()
    for i in range(frames_available):
        playback.push_frame(Vector2.ONE * sin(phase * TAU))
        phase = fmod(phase + increment, 1.0)
```

```
[Export] public AudioStreamPlayer Player { get; set; }
private AudioStreamGeneratorPlayback _playback; // Will hold the AudioStreamGeneratorPlayback.
private float _sampleHz;
private float _pulseHz = 440.0f; // The frequency of the sound wave.
private double phase = 0.0;
public override void _Ready()
{
    if (Player.Stream is AudioStreamGenerator generator) // Type as a generator to access MixRate.
    {
        _sampleHz = generator.MixRate;
        Player.Play();
        _playback = (AudioStreamGeneratorPlayback)Player.GetStreamPlayback();
        FillBuffer();
    }
}
public void FillBuffer()
{
    float increment = _pulseHz / _sampleHz;
    int framesAvailable = _playback.GetFramesAvailable();
    for (int i = 0; i < framesAvailable; i++)
    {
        _playback.PushFrame(Vector2.One * (float)Mathf.Sin(phase * Mathf.Tau));
        phase = Mathf.PosMod(phase + increment, 1.0);
    }
}
```

In the example above, the "AudioStreamPlayer" node must use an AudioStreamGenerator as its stream. The fill_buffer function provides audio data for approximating a sine wave.

See also AudioEffectSpectrumAnalyzer for performing real-time audio spectrum analysis.

Note: Due to performance constraints, this class is best used from C# or from a compiled language via GDExtension. If you still want to use this class from GDScript, consider using a lower mix_rate such as 11,025 Hz or 22,050 Hz.

## Tutorials

- Audio streams
- Audio Generator Demo [https://godotengine.org/asset-library/asset/2759]

## Properties

float | buffer_length | 0.5
float | mix_rate | 44100.0
AudioStreamGeneratorMixRate | mix_rate_mode | 2

---

## Enumerations

enum AudioStreamGeneratorMixRate
AudioStreamGeneratorMixRate MIX_RATE_OUTPUT = 0

Current AudioServer output mixing rate.

AudioStreamGeneratorMixRate MIX_RATE_INPUT = 1

Current AudioServer input mixing rate.

AudioStreamGeneratorMixRate MIX_RATE_CUSTOM = 2

Custom mixing rate, specified by mix_rate.

AudioStreamGeneratorMixRate MIX_RATE_MAX = 3

Maximum value for the mixing rate mode enum.

---

## Property Descriptions

float buffer_length = 0.5 

- void set_buffer_length(value: float)
- float get_buffer_length()

The length of the buffer to generate (in seconds). Lower values result in less latency, but require the script to generate audio data faster, resulting in increased CPU usage and more risk for audio cracking if the CPU can't keep up.

---

float mix_rate = 44100.0 

- void set_mix_rate(value: float)
- float get_mix_rate()

The sample rate to use (in Hz). Higher values are more demanding for the CPU to generate, but result in better quality.

In games, common sample rates in use are 11025, 16000, 22050, 32000, 44100, and 48000.

According to the Nyquist-Shannon sampling theorem [https://en.wikipedia.org/wiki/Nyquist%E2%80%93Shannon_sampling_theorem], there is no quality difference to human hearing when going past 40,000 Hz (since most humans can only hear up to ~20,000 Hz, often less). If you are generating lower-pitched sounds such as voices, lower sample rates such as 32000 or 22050 may be usable with no loss in quality.

Note: AudioStreamGenerator is not automatically resampling input data, to produce expected result mix_rate_mode should match the sampling rate of input data.

Note: If you are using AudioEffectCapture as the source of your data, set mix_rate_mode to MIX_RATE_INPUT or MIX_RATE_OUTPUT to automatically match current AudioServer mixing rate.

---

AudioStreamGeneratorMixRate mix_rate_mode = 2 

- void set_mix_rate_mode(value: AudioStreamGeneratorMixRate)
- AudioStreamGeneratorMixRate get_mix_rate_mode()

Mixing rate mode. If set to MIX_RATE_CUSTOM, mix_rate is used, otherwise current AudioServer mixing rate is used.
# AudioStreamInteractive

Inherits: AudioStream < Resource < RefCounted < Object

Audio stream that can playback music interactively, combining clips and a transition table.

## Description

This is an audio stream that can playback music interactively, combining clips and a transition table. Clips must be added first, and then the transition rules via the add_transition(). Additionally, this stream exports a property parameter to control the playback via AudioStreamPlayer, AudioStreamPlayer2D, or AudioStreamPlayer3D.

The way this is used is by filling a number of clips, then configuring the transition table. From there, clips are selected for playback and the music will smoothly go from the current to the new one while using the corresponding transition rule defined in the transition table.

## Tutorials

- Audio streams

## Properties

int | clip_count | 0
int | initial_clip | 0

## Methods

void | add_transition(from_clip: int, to_clip: int, from_time: TransitionFromTime, to_time: TransitionToTime, fade_mode: FadeMode, fade_beats: float, use_filler_clip: bool = false, filler_clip: int = -1, hold_previous: bool = false)
void | erase_transition(from_clip: int, to_clip: int)
AutoAdvanceMode | get_clip_auto_advance(clip_index: int) const
int | get_clip_auto_advance_next_clip(clip_index: int) const
StringName | get_clip_name(clip_index: int) const
AudioStream | get_clip_stream(clip_index: int) const
float | get_transition_fade_beats(from_clip: int, to_clip: int) const
FadeMode | get_transition_fade_mode(from_clip: int, to_clip: int) const
int | get_transition_filler_clip(from_clip: int, to_clip: int) const
TransitionFromTime | get_transition_from_time(from_clip: int, to_clip: int) const
PackedInt32Array | get_transition_list() const
TransitionToTime | get_transition_to_time(from_clip: int, to_clip: int) const
bool | has_transition(from_clip: int, to_clip: int) const
bool | is_transition_holding_previous(from_clip: int, to_clip: int) const
bool | is_transition_using_filler_clip(from_clip: int, to_clip: int) const
void | set_clip_auto_advance(clip_index: int, mode: AutoAdvanceMode)
void | set_clip_auto_advance_next_clip(clip_index: int, auto_advance_next_clip: int)
void | set_clip_name(clip_index: int, name: StringName)
void | set_clip_stream(clip_index: int, stream: AudioStream)

---

## Enumerations

enum TransitionFromTime
TransitionFromTime TRANSITION_FROM_TIME_IMMEDIATE = 0

Start transition as soon as possible, don't wait for any specific time position.

TransitionFromTime TRANSITION_FROM_TIME_NEXT_BEAT = 1

Transition when the clip playback position reaches the next beat.

TransitionFromTime TRANSITION_FROM_TIME_NEXT_BAR = 2

Transition when the clip playback position reaches the next bar.

TransitionFromTime TRANSITION_FROM_TIME_END = 3

Transition when the current clip finished playing.

---

enum TransitionToTime
TransitionToTime TRANSITION_TO_TIME_SAME_POSITION = 0

Transition to the same position in the destination clip. This is useful when both clips have exactly the same length and the music should fade between them.

TransitionToTime TRANSITION_TO_TIME_START = 1

Transition to the start of the destination clip.

TransitionToTime TRANSITION_TO_TIME_PREVIOUS_POSITION = 2

Transition to the last played position in the destination clip, if there was a previous transition from that clip. Otherwise, plays from the start of the destination clip.

---

enum FadeMode
FadeMode FADE_DISABLED = 0

Do not use fade for the transition. This is useful when transitioning from a clip-end to clip-beginning, and each clip has their begin/end.

FadeMode FADE_IN = 1

Use a fade-in in the next clip, let the current clip finish.

FadeMode FADE_OUT = 2

Use a fade-out in the current clip, the next clip will start by itself.

FadeMode FADE_CROSS = 3

Use a cross-fade between clips.

FadeMode FADE_AUTOMATIC = 4

Use automatic fade logic depending on the transition from/to. It is recommended to use this by default.

---

enum AutoAdvanceMode
AutoAdvanceMode AUTO_ADVANCE_DISABLED = 0

Disable auto-advance (default).

AutoAdvanceMode AUTO_ADVANCE_ENABLED = 1

Enable auto-advance, a clip must be specified.

AutoAdvanceMode AUTO_ADVANCE_RETURN_TO_HOLD = 2

Enable auto-advance, but instead of specifying a clip, the playback will return to hold (see add_transition()).

---

## Constants

CLIP_ANY = -1 

This constant describes that any clip is valid for a specific transition as either source or destination.

---

## Property Descriptions

int clip_count = 0 

- void set_clip_count(value: int)
- int get_clip_count()

Amount of clips contained in this interactive player.

---

int initial_clip = 0 

- void set_initial_clip(value: int)
- int get_initial_clip()

Index of the initial clip, which will be played first when this stream is played.

---

## Method Descriptions

void add_transition(from_clip: int, to_clip: int, from_time: TransitionFromTime, to_time: TransitionToTime, fade_mode: FadeMode, fade_beats: float, use_filler_clip: bool = false, filler_clip: int = -1, hold_previous: bool = false) 

Add a transition between two clips. Provide the indices of the source and destination clips, or use the CLIP_ANY constant to indicate that transition happens to/from any clip to this one.

* from_time indicates the moment in the current clip the transition will begin after triggered.

* to_time indicates the time in the next clip that the playback will start from.

* fade_mode indicates how the fade will happen between clips. If unsure, just use FADE_AUTOMATIC which uses the most common type of fade for each situation.

* fade_beats indicates how many beats the fade will take. Using decimals is allowed.

* use_filler_clip indicates that there will be a filler clip used between the source and destination clips.

* filler_clip the index of the filler clip.

* If hold_previous is used, then this clip will be remembered. This can be used together with AUTO_ADVANCE_RETURN_TO_HOLD to return to this clip after another is done playing.

---

void erase_transition(from_clip: int, to_clip: int) 

Erase a transition by providing from_clip and to_clip clip indices. CLIP_ANY can be used for either argument or both.

---

AutoAdvanceMode get_clip_auto_advance(clip_index: int) const 

Return whether a clip has auto-advance enabled. See set_clip_auto_advance().

---

int get_clip_auto_advance_next_clip(clip_index: int) const 

Return the clip towards which the clip referenced by clip_index will auto-advance to.

---

StringName get_clip_name(clip_index: int) const 

Return the name of a clip.

---

AudioStream get_clip_stream(clip_index: int) const 

Return the AudioStream associated with a clip.

---

float get_transition_fade_beats(from_clip: int, to_clip: int) const 

Return the time (in beats) for a transition (see add_transition()).

---

FadeMode get_transition_fade_mode(from_clip: int, to_clip: int) const 

Return the mode for a transition (see add_transition()).

---

int get_transition_filler_clip(from_clip: int, to_clip: int) const 

Return the filler clip for a transition (see add_transition()).

---

TransitionFromTime get_transition_from_time(from_clip: int, to_clip: int) const 

Return the source time position for a transition (see add_transition()).

---

PackedInt32Array get_transition_list() const 

Return the list of transitions (from, to interleaved).

---

TransitionToTime get_transition_to_time(from_clip: int, to_clip: int) const 

Return the destination time position for a transition (see add_transition()).

---

bool has_transition(from_clip: int, to_clip: int) const 

Returns true if a given transition exists (was added via add_transition()).

---

bool is_transition_holding_previous(from_clip: int, to_clip: int) const 

Return whether a transition uses the hold previous functionality (see add_transition()).

---

bool is_transition_using_filler_clip(from_clip: int, to_clip: int) const 

Return whether a transition uses the filler clip functionality (see add_transition()).

---

void set_clip_auto_advance(clip_index: int, mode: AutoAdvanceMode) 

Set whether a clip will auto-advance by changing the auto-advance mode.

---

void set_clip_auto_advance_next_clip(clip_index: int, auto_advance_next_clip: int) 

Set the index of the next clip towards which this clip will auto advance to when finished. If the clip being played loops, then auto-advance will be ignored.

---

void set_clip_name(clip_index: int, name: StringName) 

Set the name of the current clip (for easier identification).

---

void set_clip_stream(clip_index: int, stream: AudioStream) 

Set the AudioStream associated with the current clip.
# AudioStreamMicrophone

Inherits: AudioStream < Resource < RefCounted < Object

Plays real-time audio input data.

## Description

When used directly in an AudioStreamPlayer node, AudioStreamMicrophone plays back microphone input in real-time. This can be used in conjunction with AudioEffectCapture to process the data or save it.

Note: ProjectSettings.audio/driver/enable_input must be true for audio input to work. See also that setting's description for caveats related to permissions and operating system privacy settings.

## Tutorials

- Audio streams
- Recording with microphone
- Audio Mic Record Demo [https://github.com/godotengine/godot-demo-projects/tree/master/audio/mic_record]
# AudioStreamMP3

Inherits: AudioStream < Resource < RefCounted < Object

MP3 audio stream driver.

## Description

MP3 audio stream driver. See data if you want to load an MP3 file at run-time. More info can be found in ResourceImporterMP3.

Note: This class can optionally support legacy MP1 and MP2 formats, provided that the engine is compiled with the minimp3_extra_formats=yes SCons option. These extra formats are not enabled by default.

## Tutorials

- Audio streams
- Runtime file loading and saving

## Properties

int | bar_beats | 4
int | beat_count | 0
float | bpm | 0.0
PackedByteArray | data | PackedByteArray()
bool | loop | false
float | loop_offset | 0.0

## Methods

AudioStreamMP3 | load_from_buffer(stream_data: PackedByteArray) static
AudioStreamMP3 | load_from_file(path: String) static

---

## Property Descriptions

int bar_beats = 4 

- void set_bar_beats(value: int)
- int get_bar_beats()

The number of beats within a single bar in the audio track.

---

int beat_count = 0 

- void set_beat_count(value: int)
- int get_beat_count()

The length of the audio track, in beats. The actual duration of the audio file might be longer than what is indicated by this property. It defines the end of the audio for looping, AudioStreamPlaylist, and AudioStreamInteractive.

---

float bpm = 0.0 

- void set_bpm(value: float)
- float get_bpm()

The tempo of the audio track, measured in beats per minute.

---

PackedByteArray data = PackedByteArray() 

- void set_data(value: PackedByteArray)
- PackedByteArray get_data()

Contains the audio data in bytes.

You can load a file without having to import it beforehand using the code snippet below. Keep in mind that this snippet loads the whole file into memory and may not be ideal for huge files (hundreds of megabytes or more).

```
func load_mp3(path):
    var file = FileAccess.open(path, FileAccess.READ)
    var sound = AudioStreamMP3.new()
    sound.data = file.get_buffer(file.get_length())
    return sound
```

```
public AudioStreamMP3 LoadMP3(string path)
{
    using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
    var sound = new AudioStreamMP3();
    sound.Data = file.GetBuffer(file.GetLength());
    return sound;
}
```

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

bool loop = false 

- void set_loop(value: bool)
- bool has_loop()

If true, the stream will play again from the specified loop_offset once it reaches the end of the audio track, or once it reaches the end of the last beat according to the amount specified in beat_count. Useful for ambient sounds and background music.

---

float loop_offset = 0.0 

- void set_loop_offset(value: float)
- float get_loop_offset()

Time in seconds at which the stream starts after being looped.

---

## Method Descriptions

AudioStreamMP3 load_from_buffer(stream_data: PackedByteArray) static 

Creates a new AudioStreamMP3 instance from the given buffer. The buffer must contain MP3 data.

---

AudioStreamMP3 load_from_file(path: String) static 

Creates a new AudioStreamMP3 instance from the given file path. The file must be in MP3 format.
# AudioStreamOggVorbis

Inherits: AudioStream < Resource < RefCounted < Object

A class representing an Ogg Vorbis audio stream.

## Description

The AudioStreamOggVorbis class is a specialized AudioStream for handling Ogg Vorbis file formats. It offers functionality for loading and playing back Ogg Vorbis files, as well as managing looping and other playback properties. More info can be found in ResourceImporterOggVorbis.

This class is part of the audio stream system, which also supports WAV files through the AudioStreamWAV class, and MP3 files through the AudioStreamMP3 class.

## Tutorials

- Audio streams
- Runtime file loading and saving

## Properties

int | bar_beats | 4
int | beat_count | 0
float | bpm | 0.0
bool | loop | false
float | loop_offset | 0.0
OggPacketSequence | packet_sequence |
Dictionary | tags | {}

## Methods

AudioStreamOggVorbis | load_from_buffer(stream_data: PackedByteArray) static
AudioStreamOggVorbis | load_from_file(path: String) static

---

## Property Descriptions

int bar_beats = 4 

- void set_bar_beats(value: int)
- int get_bar_beats()

The number of beats within a single bar in the audio track.

---

int beat_count = 0 

- void set_beat_count(value: int)
- int get_beat_count()

The length of the audio track, in beats. The actual duration of the audio file might be longer than what is indicated by this property. It defines the end of the audio for looping, AudioStreamPlaylist, and AudioStreamInteractive.

---

float bpm = 0.0 

- void set_bpm(value: float)
- float get_bpm()

The tempo of the audio track, measured in beats per minute.

---

bool loop = false 

- void set_loop(value: bool)
- bool has_loop()

If true, the stream will play again from the specified loop_offset once it reaches the end of the audio track, or once it reaches the end of the last beat according to the amount specified in beat_count. Useful for ambient sounds and background music.

---

float loop_offset = 0.0 

- void set_loop_offset(value: float)
- float get_loop_offset()

Time in seconds at which the stream starts after being looped.

---

OggPacketSequence packet_sequence 

- void set_packet_sequence(value: OggPacketSequence)
- OggPacketSequence get_packet_sequence()

Contains the raw Ogg data for this stream.

---

Dictionary tags = {} 

- void set_tags(value: Dictionary)
- Dictionary get_tags()

Contains user-defined tags if found in the Ogg Vorbis data.

Commonly used tags include title, artist, album, tracknumber, and date (date does not have a standard date format).

Note: No tag is guaranteed to be present in every file, so make sure to account for the keys not always existing.

---

## Method Descriptions

AudioStreamOggVorbis load_from_buffer(stream_data: PackedByteArray) static 

Creates a new AudioStreamOggVorbis instance from the given buffer. The buffer must contain Ogg Vorbis data.

---

AudioStreamOggVorbis load_from_file(path: String) static 

Creates a new AudioStreamOggVorbis instance from the given file path. The file must be in Ogg Vorbis format.
# AudioStreamPlaylist

Inherits: AudioStream < Resource < RefCounted < Object

AudioStream that includes sub-streams and plays them back like a playlist.

## Description

An audio stream that can play back sub-streams in sequence. Streams can be added to the Playlist with set_list_stream(), and shuffled with shuffle.

## Tutorials

- Audio streams

## Properties

float | fade_time | 0.3
bool | loop | true
bool | shuffle | false
int | stream_count | 0

## Methods

float | get_bpm() const
AudioStream | get_list_stream(stream_index: int) const
void | set_list_stream(stream_index: int, audio_stream: AudioStream)

---

## Constants

MAX_STREAMS = 64 

Maximum amount of streams supported in the playlist.

---

## Property Descriptions

float fade_time = 0.3 

- void set_fade_time(value: float)
- float get_fade_time()

Fade time used when a stream ends, when going to the next one. Streams are expected to have an extra bit of audio after the end to help with fading.

---

bool loop = true 

- void set_loop(value: bool)
- bool has_loop()

If true, the playlist will loop, otherwise the playlist will end when the last stream is finished.

---

bool shuffle = false 

- void set_shuffle(value: bool)
- bool get_shuffle()

If true, the playlist will shuffle each time playback starts and each time it loops.

---

int stream_count = 0 

- void set_stream_count(value: int)
- int get_stream_count()

Amount of streams in the playlist.

---

## Method Descriptions

float get_bpm() const 

Returns the BPM of the playlist, which can vary depending on the clip being played.

---

AudioStream get_list_stream(stream_index: int) const 

Returns the stream at playback position index.

---

void set_list_stream(stream_index: int, audio_stream: AudioStream) 

Sets the stream at playback position index.
# AudioStreamPolyphonic

Inherits: AudioStream < Resource < RefCounted < Object

AudioStream that lets the user play custom streams at any time from code, simultaneously using a single player.

## Description

AudioStream that lets the user play custom streams at any time from code, simultaneously using a single player.

Playback control is done via the AudioStreamPlaybackPolyphonic instance set inside the player, which can be obtained via AudioStreamPlayer.get_stream_playback(), AudioStreamPlayer2D.get_stream_playback() or AudioStreamPlayer3D.get_stream_playback() methods. Obtaining the playback instance is only valid after the stream property is set as an AudioStreamPolyphonic in those players.

## Tutorials

- Audio streams

## Properties

int | polyphony | 32

---

## Property Descriptions

int polyphony = 32 

- void set_polyphony(value: int)
- int get_polyphony()

Maximum amount of simultaneous streams that can be played.
# AudioStreamRandomizer

Inherits: AudioStream < Resource < RefCounted < Object

Wraps a pool of audio streams with pitch and volume shifting.

## Description

Picks a random AudioStream from the pool, depending on the playback mode, and applies random pitch shifting and volume shifting during playback.

## Tutorials

- Audio streams

## Properties

PlaybackMode | playback_mode | 0
float | random_pitch | 1.0
float | random_pitch_semitones | 0.0
float | random_volume_offset_db | 0.0
AudioStream | stream_{index}/stream |
float | stream_{index}/weight | 1.0
int | streams_count | 0

## Methods

void | add_stream(index: int, stream: AudioStream, weight: float = 1.0)
AudioStream | get_stream(index: int) const
float | get_stream_probability_weight(index: int) const
void | move_stream(index_from: int, index_to: int)
void | remove_stream(index: int)
void | set_stream(index: int, stream: AudioStream)
void | set_stream_probability_weight(index: int, weight: float)

---

## Enumerations

enum PlaybackMode
PlaybackMode PLAYBACK_RANDOM_NO_REPEATS = 0

Pick a stream at random according to the probability weights chosen for each stream, but avoid playing the same stream twice in a row whenever possible. If only 1 sound is present in the pool, the same sound will always play, effectively allowing repeats to occur.

PlaybackMode PLAYBACK_RANDOM = 1

Pick a stream at random according to the probability weights chosen for each stream. If only 1 sound is present in the pool, the same sound will always play.

PlaybackMode PLAYBACK_SEQUENTIAL = 2

Play streams in the order they appear in the stream pool. If only 1 sound is present in the pool, the same sound will always play.

---

## Property Descriptions

PlaybackMode playback_mode = 0 

- void set_playback_mode(value: PlaybackMode)
- PlaybackMode get_playback_mode()

Controls how this AudioStreamRandomizer picks which AudioStream to play next.

---

float random_pitch = 1.0 

- void set_random_pitch(value: float)
- float get_random_pitch()

The largest possible frequency multiplier of the random pitch variation. Pitch will be randomly chosen within a range of 1.0 / random_pitch and random_pitch. A value of 1.0 means no variation. A value of 2.0 means pitch will be randomized between double and half.

Note: Setting this property also sets random_pitch_semitones.

---

float random_pitch_semitones = 0.0 

- void set_random_pitch_semitones(value: float)
- float get_random_pitch_semitones()

The largest possible distance, in semitones, of the random pitch variation. A value of 0.0 means no variation.

Note: Setting this property also sets random_pitch.

---

float random_volume_offset_db = 0.0 

- void set_random_volume_offset_db(value: float)
- float get_random_volume_offset_db()

The intensity of random volume variation. Volume will be increased or decreased by a random value up to random_volume_offset_db. A value of 0.0 means no variation. A value of 3.0 means volume will be randomized between -3.0 dB and +3.0 dB.

---

AudioStream stream_{index}/stream 

The AudioStream at index.

Note: index is a value in the 0 .. streams_count - 1 range.

---

float stream_{index}/weight = 1.0 

The probability weight of the AudioStream at index.

Note: index is a value in the 0 .. streams_count - 1 range.

---

int streams_count = 0 

- void set_streams_count(value: int)
- int get_streams_count()

The number of streams in the stream pool.

---

## Method Descriptions

void add_stream(index: int, stream: AudioStream, weight: float = 1.0) 

Insert a stream at the specified index. If the index is less than zero, the insertion occurs at the end of the underlying pool.

---

AudioStream get_stream(index: int) const 

Returns the stream at the specified index.

---

float get_stream_probability_weight(index: int) const 

Returns the probability weight associated with the stream at the given index.

---

void move_stream(index_from: int, index_to: int) 

Move a stream from one index to another.

---

void remove_stream(index: int) 

Remove the stream at the specified index.

---

void set_stream(index: int, stream: AudioStream) 

Set the AudioStream at the specified index.

---

void set_stream_probability_weight(index: int, weight: float) 

Set the probability weight of the stream at the specified index. The higher this value, the more likely that the randomizer will choose this stream during random playback modes.
# AudioStreamSynchronized

Inherits: AudioStream < Resource < RefCounted < Object

Stream that can be fitted with sub-streams, which will be played in-sync.

## Description

This is a stream that can be fitted with sub-streams, which will be played in-sync. The streams begin at exactly the same time when play is pressed, and will end when the last of them ends. If one of the sub-streams loops, then playback will continue.

## Tutorials

- Audio streams

## Properties

int | stream_count | 0

## Methods

AudioStream | get_sync_stream(stream_index: int) const
float | get_sync_stream_volume(stream_index: int) const
void | set_sync_stream(stream_index: int, audio_stream: AudioStream)
void | set_sync_stream_volume(stream_index: int, volume_db: float)

---

## Constants

MAX_STREAMS = 32 

Maximum amount of streams that can be synchronized.

---

## Property Descriptions

int stream_count = 0 

- void set_stream_count(value: int)
- int get_stream_count()

Set the total amount of streams that will be played back synchronized.

---

## Method Descriptions

AudioStream get_sync_stream(stream_index: int) const 

Get one of the synchronized streams, by index.

---

float get_sync_stream_volume(stream_index: int) const 

Get the volume of one of the synchronized streams, by index.

---

void set_sync_stream(stream_index: int, audio_stream: AudioStream) 

Set one of the synchronized streams, by index.

---

void set_sync_stream_volume(stream_index: int, volume_db: float) 

Set the volume of one of the synchronized streams, by index.
# AudioStreamWAV

Inherits: AudioStream < Resource < RefCounted < Object

Stores audio data loaded from WAV files.

## Description

AudioStreamWAV stores sound samples loaded from WAV files. To play the stored sound, use an AudioStreamPlayer (for non-positional audio) or AudioStreamPlayer2D/AudioStreamPlayer3D (for positional audio). The sound can be looped.

This class can also be used to store dynamically-generated PCM audio data. See also AudioStreamGenerator for procedural audio generation.

## Tutorials

- Audio streams
- Runtime file loading and saving

## Properties

PackedByteArray | data | PackedByteArray()
Format | format | 0
int | loop_begin | 0
int | loop_end | 0
LoopMode | loop_mode | 0
int | mix_rate | 44100
bool | stereo | false
Dictionary | tags | {}

## Methods

AudioStreamWAV | load_from_buffer(stream_data: PackedByteArray, options: Dictionary = {}) static
AudioStreamWAV | load_from_file(path: String, options: Dictionary = {}) static
Error | save_to_wav(path: String)

---

## Enumerations

enum Format
Format FORMAT_8_BITS = 0

8-bit PCM audio codec.

Format FORMAT_16_BITS = 1

16-bit PCM audio codec.

Format FORMAT_IMA_ADPCM = 2

Audio is lossily compressed as IMA ADPCM.

Format FORMAT_QOA = 3

Audio is lossily compressed as Quite OK Audio [https://qoaformat.org/].

---

enum LoopMode
LoopMode LOOP_DISABLED = 0

Audio does not loop.

LoopMode LOOP_FORWARD = 1

Audio loops the data between loop_begin and loop_end, playing forward only.

LoopMode LOOP_PINGPONG = 2

Audio loops the data between loop_begin and loop_end, playing back and forth.

LoopMode LOOP_BACKWARD = 3

Audio loops the data between loop_begin and loop_end, playing backward only.

---

## Property Descriptions

PackedByteArray data = PackedByteArray() 

- void set_data(value: PackedByteArray)
- PackedByteArray get_data()

Contains the audio data in bytes.

Note: If format is set to FORMAT_8_BITS, this property expects signed 8-bit PCM data. To convert from unsigned 8-bit PCM, subtract 128 from each byte.

Note: If format is set to FORMAT_QOA, this property expects data from a full QOA file.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

Format format = 0 

- void set_format(value: Format)
- Format get_format()

Audio format.

---

int loop_begin = 0 

- void set_loop_begin(value: int)
- int get_loop_begin()

The loop start point (in number of samples, relative to the beginning of the stream).

---

int loop_end = 0 

- void set_loop_end(value: int)
- int get_loop_end()

The loop end point (in number of samples, relative to the beginning of the stream).

---

LoopMode loop_mode = 0 

- void set_loop_mode(value: LoopMode)
- LoopMode get_loop_mode()

The loop mode.

---

int mix_rate = 44100 

- void set_mix_rate(value: int)
- int get_mix_rate()

The sample rate for mixing this audio. Higher values require more storage space, but result in better quality.

In games, common sample rates in use are 11025, 16000, 22050, 32000, 44100, and 48000.

According to the Nyquist-Shannon sampling theorem [https://en.wikipedia.org/wiki/Nyquist%E2%80%93Shannon_sampling_theorem], there is no quality difference to human hearing when going past 40,000 Hz (since most humans can only hear up to ~20,000 Hz, often less). If you are using lower-pitched sounds such as voices, lower sample rates such as 32000 or 22050 may be usable with no loss in quality.

---

bool stereo = false 

- void set_stereo(value: bool)
- bool is_stereo()

If true, audio is stereo.

---

Dictionary tags = {} 

- void set_tags(value: Dictionary)
- Dictionary get_tags()

Contains user-defined tags if found in the WAV data.

Commonly used tags include title, artist, album, tracknumber, and date (date does not have a standard date format).

Note: No tag is guaranteed to be present in every file, so make sure to account for the keys not always existing.

Note: Only WAV files using a LIST chunk with an identifier of INFO to encode the tags are currently supported.

---

## Method Descriptions

AudioStreamWAV load_from_buffer(stream_data: PackedByteArray, options: Dictionary = {}) static 

Creates a new AudioStreamWAV instance from the given buffer. The buffer must contain WAV data.

The keys and values of options match the properties of ResourceImporterWAV. The usage of options is identical to load_from_file().

---

AudioStreamWAV load_from_file(path: String, options: Dictionary = {}) static 

Creates a new AudioStreamWAV instance from the given file path. The file must be in WAV format.

The keys and values of options match the properties of ResourceImporterWAV.

Example: Load the first file dropped as a WAV and play it:

```gdscript
@onready var audio_player = $AudioStreamPlayer
func _ready():
    get_window().files_dropped.connect(_on_files_dropped)
func _on_files_dropped(files):
    if files[0].get_extension() == "wav":
        audio_player.stream = AudioStreamWAV.load_from_file(files[0], {
                "force/max_rate": true,
                "force/max_rate_hz": 11025
            })
        audio_player.play()
```

---

Error save_to_wav(path: String) 

Saves the AudioStreamWAV as a WAV file to path. Samples with IMA ADPCM or Quite OK Audio formats can't be saved.

Note: A .wav extension is automatically appended to path if it is missing.
# BaseMaterial3D

Inherits: Material < Resource < RefCounted < Object

Inherited By: ORMMaterial3D, StandardMaterial3D

Abstract base class for defining the 3D rendering properties of meshes.

## Description

This class serves as a default material with a wide variety of rendering features and properties without the need to write shader code. See the tutorial below for details.

## Tutorials

- Standard Material 3D and ORM Material 3D

## Properties

Color | albedo_color | Color(1, 1, 1, 1)
Texture2D | albedo_texture |
bool | albedo_texture_force_srgb | false
bool | albedo_texture_msdf | false
float | alpha_antialiasing_edge |
AlphaAntiAliasing | alpha_antialiasing_mode |
float | alpha_hash_scale |
float | alpha_scissor_threshold |
float | anisotropy | 0.0
bool | anisotropy_enabled | false
Texture2D | anisotropy_flowmap |
bool | ao_enabled | false
float | ao_light_affect | 0.0
bool | ao_on_uv2 | false
Texture2D | ao_texture |
TextureChannel | ao_texture_channel | 0
Color | backlight | Color(0, 0, 0, 1)
bool | backlight_enabled | false
Texture2D | backlight_texture |
bool | bent_normal_enabled | false
Texture2D | bent_normal_texture |
bool | billboard_keep_scale | false
BillboardMode | billboard_mode | 0
BlendMode | blend_mode | 0
float | clearcoat | 1.0
bool | clearcoat_enabled | false
float | clearcoat_roughness | 0.5
Texture2D | clearcoat_texture |
CullMode | cull_mode | 0
DepthDrawMode | depth_draw_mode | 0
DepthTest | depth_test | 0
Texture2D | detail_albedo |
BlendMode | detail_blend_mode | 0
bool | detail_enabled | false
Texture2D | detail_mask |
Texture2D | detail_normal |
DetailUV | detail_uv_layer | 0
DiffuseMode | diffuse_mode | 0
bool | disable_ambient_light | false
bool | disable_fog | false
bool | disable_receive_shadows | false
bool | disable_specular_occlusion | false
float | distance_fade_max_distance | 10.0
float | distance_fade_min_distance | 0.0
DistanceFadeMode | distance_fade_mode | 0
Color | emission | Color(0, 0, 0, 1)
bool | emission_enabled | false
float | emission_energy_multiplier | 1.0
float | emission_intensity |
bool | emission_on_uv2 | false
EmissionOperator | emission_operator | 0
Texture2D | emission_texture |
bool | fixed_size | false
float | fov_override | 75.0
bool | grow | false
float | grow_amount | 0.0
bool | heightmap_deep_parallax | false
bool | heightmap_enabled | false
bool | heightmap_flip_binormal | false
bool | heightmap_flip_tangent | false
bool | heightmap_flip_texture | false
int | heightmap_max_layers |
int | heightmap_min_layers |
float | heightmap_scale | 5.0
Texture2D | heightmap_texture |
float | metallic | 0.0
float | metallic_specular | 0.5
Texture2D | metallic_texture |
TextureChannel | metallic_texture_channel | 0
float | msdf_outline_size | 0.0
float | msdf_pixel_range | 4.0
bool | no_depth_test | false
bool | normal_enabled | false
float | normal_scale | 1.0
Texture2D | normal_texture |
Texture2D | orm_texture |
int | particles_anim_h_frames |
bool | particles_anim_loop |
int | particles_anim_v_frames |
float | point_size | 1.0
float | proximity_fade_distance | 1.0
bool | proximity_fade_enabled | false
bool | refraction_enabled | false
float | refraction_scale | 0.05
Texture2D | refraction_texture |
TextureChannel | refraction_texture_channel | 0
float | rim | 1.0
bool | rim_enabled | false
Texture2D | rim_texture |
float | rim_tint | 0.5
float | roughness | 1.0
Texture2D | roughness_texture |
TextureChannel | roughness_texture_channel | 0
ShadingMode | shading_mode | 1
bool | shadow_to_opacity | false
SpecularMode | specular_mode | 0
Color | stencil_color | Color(0, 0, 0, 1)
StencilCompare | stencil_compare | 0
int | stencil_flags | 0
StencilMode | stencil_mode | 0
float | stencil_outline_thickness | 0.01
int | stencil_reference | 1
bool | subsurf_scatter_enabled | false
bool | subsurf_scatter_skin_mode | false
float | subsurf_scatter_strength | 0.0
Texture2D | subsurf_scatter_texture |
float | subsurf_scatter_transmittance_boost | 0.0
Color | subsurf_scatter_transmittance_color | Color(1, 1, 1, 1)
float | subsurf_scatter_transmittance_depth | 0.1
bool | subsurf_scatter_transmittance_enabled | false
Texture2D | subsurf_scatter_transmittance_texture |
TextureFilter | texture_filter | 3
bool | texture_repeat | true
Transparency | transparency | 0
bool | use_fov_override | false
bool | use_particle_trails | false
bool | use_point_size | false
bool | use_z_clip_scale | false
Vector3 | uv1_offset | Vector3(0, 0, 0)
Vector3 | uv1_scale | Vector3(1, 1, 1)
bool | uv1_triplanar | false
float | uv1_triplanar_sharpness | 1.0
bool | uv1_world_triplanar | false
Vector3 | uv2_offset | Vector3(0, 0, 0)
Vector3 | uv2_scale | Vector3(1, 1, 1)
bool | uv2_triplanar | false
float | uv2_triplanar_sharpness | 1.0
bool | uv2_world_triplanar | false
bool | vertex_color_is_srgb | false
bool | vertex_color_use_as_albedo | false
float | z_clip_scale | 1.0

## Methods

bool | get_feature(feature: Feature) const
bool | get_flag(flag: Flags) const
Texture2D | get_texture(param: TextureParam) const
void | set_feature(feature: Feature, enable: bool)
void | set_flag(flag: Flags, enable: bool)
void | set_texture(param: TextureParam, texture: Texture2D)

---

## Enumerations

enum TextureParam
TextureParam TEXTURE_ALBEDO = 0

Texture specifying per-pixel color.

TextureParam TEXTURE_METALLIC = 1

Texture specifying per-pixel metallic value.

TextureParam TEXTURE_ROUGHNESS = 2

Texture specifying per-pixel roughness value.

TextureParam TEXTURE_EMISSION = 3

Texture specifying per-pixel emission color.

TextureParam TEXTURE_NORMAL = 4

Texture specifying per-pixel normal vector.

TextureParam TEXTURE_BENT_NORMAL = 18

Texture specifying per-pixel bent normal vector.

TextureParam TEXTURE_RIM = 5

Texture specifying per-pixel rim value.

TextureParam TEXTURE_CLEARCOAT = 6

Texture specifying per-pixel clearcoat value.

TextureParam TEXTURE_FLOWMAP = 7

Texture specifying per-pixel flowmap direction for use with anisotropy.

TextureParam TEXTURE_AMBIENT_OCCLUSION = 8

Texture specifying per-pixel ambient occlusion value.

TextureParam TEXTURE_HEIGHTMAP = 9

Texture specifying per-pixel height.

TextureParam TEXTURE_SUBSURFACE_SCATTERING = 10

Texture specifying per-pixel subsurface scattering.

TextureParam TEXTURE_SUBSURFACE_TRANSMITTANCE = 11

Texture specifying per-pixel transmittance for subsurface scattering.

TextureParam TEXTURE_BACKLIGHT = 12

Texture specifying per-pixel backlight color.

TextureParam TEXTURE_REFRACTION = 13

Texture specifying per-pixel refraction strength.

TextureParam TEXTURE_DETAIL_MASK = 14

Texture specifying per-pixel detail mask blending value.

TextureParam TEXTURE_DETAIL_ALBEDO = 15

Texture specifying per-pixel detail color.

TextureParam TEXTURE_DETAIL_NORMAL = 16

Texture specifying per-pixel detail normal.

TextureParam TEXTURE_ORM = 17

Texture holding ambient occlusion, roughness, and metallic.

TextureParam TEXTURE_MAX = 19

Represents the size of the TextureParam enum.

---

enum TextureFilter
TextureFilter TEXTURE_FILTER_NEAREST = 0

The texture filter reads from the nearest pixel only. This makes the texture look pixelated from up close, and grainy from a distance (due to mipmaps not being sampled).

TextureFilter TEXTURE_FILTER_LINEAR = 1

The texture filter blends between the nearest 4 pixels. This makes the texture look smooth from up close, and grainy from a distance (due to mipmaps not being sampled).

TextureFilter TEXTURE_FILTER_NEAREST_WITH_MIPMAPS = 2

The texture filter reads from the nearest pixel and blends between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look pixelated from up close, and smooth from a distance.

TextureFilter TEXTURE_FILTER_LINEAR_WITH_MIPMAPS = 3

The texture filter blends between the nearest 4 pixels and between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look smooth from up close, and smooth from a distance.

TextureFilter TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC = 4

The texture filter reads from the nearest pixel and blends between 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true) based on the angle between the surface and the camera view. This makes the texture look pixelated from up close, and smooth from a distance. Anisotropic filtering improves texture quality on surfaces that are almost in line with the camera, but is slightly slower. The anisotropic filtering level can be changed by adjusting ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

TextureFilter TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC = 5

The texture filter blends between the nearest 4 pixels and blends between 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true) based on the angle between the surface and the camera view. This makes the texture look smooth from up close, and smooth from a distance. Anisotropic filtering improves texture quality on surfaces that are almost in line with the camera, but is slightly slower. The anisotropic filtering level can be changed by adjusting ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

TextureFilter TEXTURE_FILTER_MAX = 6

Represents the size of the TextureFilter enum.

---

enum DetailUV
DetailUV DETAIL_UV_1 = 0

Use UV with the detail texture.

DetailUV DETAIL_UV_2 = 1

Use UV2 with the detail texture.

---

enum Transparency
Transparency TRANSPARENCY_DISABLED = 0

The material will not use transparency. This is the fastest to render.

Transparency TRANSPARENCY_ALPHA = 1

The material will use the texture's alpha values for transparency. This is the slowest to render, and disables shadow casting.

Transparency TRANSPARENCY_ALPHA_SCISSOR = 2

The material will cut off all values below a threshold, the rest will remain opaque. The opaque portions will be rendered in the depth prepass. This is faster to render than alpha blending, but slower than opaque rendering. This also supports casting shadows.

Transparency TRANSPARENCY_ALPHA_HASH = 3

The material will cut off all values below a spatially-deterministic threshold, the rest will remain opaque. This is faster to render than alpha blending, but slower than opaque rendering. This also supports casting shadows. Alpha hashing is suited for hair rendering.

Transparency TRANSPARENCY_ALPHA_DEPTH_PRE_PASS = 4

The material will use the texture's alpha value for transparency, but will discard fragments with an alpha of less than 0.99 during the depth prepass and fragments with an alpha less than 0.1 during the shadow pass. This also supports casting shadows.

Transparency TRANSPARENCY_MAX = 5

Represents the size of the Transparency enum.

---

enum ShadingMode
ShadingMode SHADING_MODE_UNSHADED = 0

The object will not receive shadows. This is the fastest to render, but it disables all interactions with lights.

ShadingMode SHADING_MODE_PER_PIXEL = 1

The object will be shaded per pixel. Useful for realistic shading effects.

ShadingMode SHADING_MODE_PER_VERTEX = 2

The object will be shaded per vertex. Useful when you want cheaper shaders and do not care about visual quality.

ShadingMode SHADING_MODE_MAX = 3

Represents the size of the ShadingMode enum.

---

enum Feature
Feature FEATURE_EMISSION = 0

Constant for setting emission_enabled.

Feature FEATURE_NORMAL_MAPPING = 1

Constant for setting normal_enabled.

Feature FEATURE_RIM = 2

Constant for setting rim_enabled.

Feature FEATURE_CLEARCOAT = 3

Constant for setting clearcoat_enabled.

Feature FEATURE_ANISOTROPY = 4

Constant for setting anisotropy_enabled.

Feature FEATURE_AMBIENT_OCCLUSION = 5

Constant for setting ao_enabled.

Feature FEATURE_HEIGHT_MAPPING = 6

Constant for setting heightmap_enabled.

Feature FEATURE_SUBSURFACE_SCATTERING = 7

Constant for setting subsurf_scatter_enabled.

Feature FEATURE_SUBSURFACE_TRANSMITTANCE = 8

Constant for setting subsurf_scatter_transmittance_enabled.

Feature FEATURE_BACKLIGHT = 9

Constant for setting backlight_enabled.

Feature FEATURE_REFRACTION = 10

Constant for setting refraction_enabled.

Feature FEATURE_DETAIL = 11

Constant for setting detail_enabled.

Feature FEATURE_BENT_NORMAL_MAPPING = 12

Constant for setting bent_normal_enabled.

Feature FEATURE_MAX = 13

Represents the size of the Feature enum.

---

enum BlendMode
BlendMode BLEND_MODE_MIX = 0

Default blend mode. The color of the object is blended over the background based on the object's alpha value.

BlendMode BLEND_MODE_ADD = 1

The color of the object is added to the background.

BlendMode BLEND_MODE_SUB = 2

The color of the object is subtracted from the background.

BlendMode BLEND_MODE_MUL = 3

The color of the object is multiplied by the background.

BlendMode BLEND_MODE_PREMULT_ALPHA = 4

The color of the object is added to the background and the alpha channel is used to mask out the background. This is effectively a hybrid of the blend mix and add modes, useful for effects like fire where you want the flame to add but the smoke to mix. By default, this works with unshaded materials using premultiplied textures. For shaded materials, use the PREMUL_ALPHA_FACTOR built-in so that lighting can be modulated as well.

---

enum AlphaAntiAliasing
AlphaAntiAliasing ALPHA_ANTIALIASING_OFF = 0

Disables Alpha AntiAliasing for the material.

AlphaAntiAliasing ALPHA_ANTIALIASING_ALPHA_TO_COVERAGE = 1

Enables AlphaToCoverage. Alpha values in the material are passed to the AntiAliasing sample mask.

AlphaAntiAliasing ALPHA_ANTIALIASING_ALPHA_TO_COVERAGE_AND_TO_ONE = 2

Enables AlphaToCoverage and forces all non-zero alpha values to 1. Alpha values in the material are passed to the AntiAliasing sample mask.

---

enum DepthDrawMode
DepthDrawMode DEPTH_DRAW_OPAQUE_ONLY = 0

Default depth draw mode. Depth is drawn only for opaque objects during the opaque prepass (if any) and during the opaque pass.

DepthDrawMode DEPTH_DRAW_ALWAYS = 1

Objects will write to depth during the opaque and the transparent passes. Transparent objects that are close to the camera may obscure other transparent objects behind them.

Note: This does not influence whether transparent objects are included in the depth prepass or not. For that, see Transparency.

DepthDrawMode DEPTH_DRAW_DISABLED = 2

Objects will not write their depth to the depth buffer, even during the depth prepass (if enabled).

---

enum DepthTest
DepthTest DEPTH_TEST_DEFAULT = 0

Depth test will discard the pixel if it is behind other pixels.

DepthTest DEPTH_TEST_INVERTED = 1

Depth test will discard the pixel if it is in front of other pixels. Useful for stencil effects.

---

enum CullMode
CullMode CULL_BACK = 0

Default cull mode. The back of the object is culled when not visible. Back face triangles will be culled when facing the camera. This results in only the front side of triangles being drawn. For closed-surface meshes, this means that only the exterior of the mesh will be visible.

CullMode CULL_FRONT = 1

Front face triangles will be culled when facing the camera. This results in only the back side of triangles being drawn. For closed-surface meshes, this means that the interior of the mesh will be drawn instead of the exterior.

CullMode CULL_DISABLED = 2

No face culling is performed; both the front face and back face will be visible.

---

enum Flags
Flags FLAG_DISABLE_DEPTH_TEST = 0

Disables the depth test, so this object is drawn on top of all others drawn before it. This puts the object in the transparent draw pass where it is sorted based on distance to camera. Objects drawn after it in the draw order may cover it. This also disables writing to depth.

Flags FLAG_ALBEDO_FROM_VERTEX_COLOR = 1

Set ALBEDO to the per-vertex color specified in the mesh.

Flags FLAG_SRGB_VERTEX_COLOR = 2

Vertex colors are considered to be stored in nonlinear sRGB encoding and are converted to linear encoding during rendering. See also vertex_color_is_srgb.

Note: Only effective when using the Forward+ and Mobile rendering methods.

Flags FLAG_USE_POINT_SIZE = 3

Uses point size to alter the size of primitive points. Also changes the albedo texture lookup to use POINT_COORD instead of UV.

Flags FLAG_FIXED_SIZE = 4

Object is scaled by depth so that it always appears the same size on screen.

Flags FLAG_BILLBOARD_KEEP_SCALE = 5

Shader will keep the scale set for the mesh. Otherwise the scale is lost when billboarding. Only applies when billboard_mode is BILLBOARD_ENABLED.

Flags FLAG_UV1_USE_TRIPLANAR = 6

Use triplanar texture lookup for all texture lookups that would normally use UV.

Flags FLAG_UV2_USE_TRIPLANAR = 7

Use triplanar texture lookup for all texture lookups that would normally use UV2.

Flags FLAG_UV1_USE_WORLD_TRIPLANAR = 8

Use triplanar texture lookup for all texture lookups that would normally use UV.

Flags FLAG_UV2_USE_WORLD_TRIPLANAR = 9

Use triplanar texture lookup for all texture lookups that would normally use UV2.

Flags FLAG_AO_ON_UV2 = 10

Use UV2 coordinates to look up from the ao_texture.

Flags FLAG_EMISSION_ON_UV2 = 11

Use UV2 coordinates to look up from the emission_texture.

Flags FLAG_ALBEDO_TEXTURE_FORCE_SRGB = 12

Forces the shader to convert albedo from nonlinear sRGB encoding to linear encoding. See also albedo_texture_force_srgb.

Flags FLAG_DONT_RECEIVE_SHADOWS = 13

Disables receiving shadows from other objects.

Flags FLAG_DISABLE_AMBIENT_LIGHT = 14

Disables receiving ambient light.

Flags FLAG_USE_SHADOW_TO_OPACITY = 15

Enables the shadow to opacity feature.

Flags FLAG_USE_TEXTURE_REPEAT = 16

Enables the texture to repeat when UV coordinates are outside the 0-1 range. If using one of the linear filtering modes, this can result in artifacts at the edges of a texture when the sampler filters across the edges of the texture.

Flags FLAG_INVERT_HEIGHTMAP = 17

Invert values read from a depth texture to convert them to height values (heightmap).

Flags FLAG_SUBSURFACE_MODE_SKIN = 18

Enables the skin mode for subsurface scattering which is used to improve the look of subsurface scattering when used for human skin.

Flags FLAG_PARTICLE_TRAILS_MODE = 19

Enables parts of the shader required for GPUParticles3D trails to function. This also requires using a mesh with appropriate skinning, such as RibbonTrailMesh or TubeTrailMesh. Enabling this feature outside of materials used in GPUParticles3D meshes will break material rendering.

Flags FLAG_ALBEDO_TEXTURE_MSDF = 20

Enables multichannel signed distance field rendering shader.

Flags FLAG_DISABLE_FOG = 21

Disables receiving depth-based or volumetric fog.

Flags FLAG_DISABLE_SPECULAR_OCCLUSION = 22

Disables specular occlusion.

Flags FLAG_USE_Z_CLIP_SCALE = 23

Enables using z_clip_scale.

Flags FLAG_USE_FOV_OVERRIDE = 24

Enables using fov_override.

Flags FLAG_MAX = 25

Represents the size of the Flags enum.

---

enum DiffuseMode
DiffuseMode DIFFUSE_BURLEY = 0

Default diffuse scattering algorithm.

DiffuseMode DIFFUSE_LAMBERT = 1

Diffuse scattering ignores roughness.

DiffuseMode DIFFUSE_LAMBERT_WRAP = 2

Extends Lambert to cover more than 90 degrees when roughness increases.

DiffuseMode DIFFUSE_TOON = 3

Uses a hard cut for lighting, with smoothing affected by roughness.

---

enum SpecularMode
SpecularMode SPECULAR_SCHLICK_GGX = 0

Default specular blob.

Note: Forward+ uses multiscattering for more accurate reflections, although the impact of multiscattering is more noticeable on rough metallic surfaces than on smooth, non-metallic surfaces.

Note: Mobile and Compatibility don't perform multiscattering for performance reasons. Instead, they perform single scattering, which means rough metallic surfaces may look slightly darker than intended.

SpecularMode SPECULAR_TOON = 1

Toon blob which changes size based on roughness.

SpecularMode SPECULAR_DISABLED = 2

No specular blob. This is slightly faster to render than other specular modes.

---

enum BillboardMode
BillboardMode BILLBOARD_DISABLED = 0

Billboard mode is disabled.

BillboardMode BILLBOARD_ENABLED = 1

The object's Z axis will always face the camera.

BillboardMode BILLBOARD_FIXED_Y = 2

The object's X axis will always face the camera.

BillboardMode BILLBOARD_PARTICLES = 3

Used for particle systems when assigned to GPUParticles3D and CPUParticles3D nodes (flipbook animation). Enables particles_anim_* properties.

The ParticleProcessMaterial.anim_speed_min or CPUParticles3D.anim_speed_min should also be set to a value bigger than zero for the animation to play.

---

enum TextureChannel
TextureChannel TEXTURE_CHANNEL_RED = 0

Used to read from the red channel of a texture.

TextureChannel TEXTURE_CHANNEL_GREEN = 1

Used to read from the green channel of a texture.

TextureChannel TEXTURE_CHANNEL_BLUE = 2

Used to read from the blue channel of a texture.

TextureChannel TEXTURE_CHANNEL_ALPHA = 3

Used to read from the alpha channel of a texture.

TextureChannel TEXTURE_CHANNEL_GRAYSCALE = 4

Used to read from the linear (non-perceptual) average of the red, green and blue channels of a texture.

---

enum EmissionOperator
EmissionOperator EMISSION_OP_ADD = 0

Adds the emission color to the color from the emission texture.

EmissionOperator EMISSION_OP_MULTIPLY = 1

Multiplies the emission color by the color from the emission texture.

---

enum DistanceFadeMode
DistanceFadeMode DISTANCE_FADE_DISABLED = 0

Do not use distance fade.

DistanceFadeMode DISTANCE_FADE_PIXEL_ALPHA = 1

Smoothly fades the object out based on each pixel's distance from the camera using the alpha channel.

DistanceFadeMode DISTANCE_FADE_PIXEL_DITHER = 2

Smoothly fades the object out based on each pixel's distance from the camera using a dithering approach. Dithering discards pixels based on a set pattern to smoothly fade without enabling transparency. On certain hardware, this can be faster than DISTANCE_FADE_PIXEL_ALPHA.

DistanceFadeMode DISTANCE_FADE_OBJECT_DITHER = 3

Smoothly fades the object out based on the object's distance from the camera using a dithering approach. Dithering discards pixels based on a set pattern to smoothly fade without enabling transparency. On certain hardware, this can be faster than DISTANCE_FADE_PIXEL_ALPHA and DISTANCE_FADE_PIXEL_DITHER.

---

enum StencilMode
StencilMode STENCIL_MODE_DISABLED = 0

Disables stencil operations.

StencilMode STENCIL_MODE_OUTLINE = 1

Stencil preset which applies an outline to the object.

Note: Requires a Material.next_pass material which will be automatically applied. Any manual changes made to Material.next_pass will be lost when the stencil properties are modified or the scene is reloaded. To safely apply a Material.next_pass material on a material that uses stencil presets, use GeometryInstance3D.material_overlay instead.

StencilMode STENCIL_MODE_XRAY = 2

Stencil preset which shows a silhouette of the object behind walls.

Note: Requires a Material.next_pass material which will be automatically applied. Any manual changes made to Material.next_pass will be lost when the stencil properties are modified or the scene is reloaded. To safely apply a Material.next_pass material on a material that uses stencil presets, use GeometryInstance3D.material_overlay instead.

StencilMode STENCIL_MODE_CUSTOM = 3

Enables stencil operations without a preset.

---

enum StencilFlags
StencilFlags STENCIL_FLAG_READ = 1

The material will only be rendered where it passes a stencil comparison with existing stencil buffer values.

StencilFlags STENCIL_FLAG_WRITE = 2

The material will write the reference value to the stencil buffer where it passes the depth test.

StencilFlags STENCIL_FLAG_WRITE_DEPTH_FAIL = 4

The material will write the reference value to the stencil buffer where it fails the depth test.

---

enum StencilCompare
StencilCompare STENCIL_COMPARE_ALWAYS = 0

Always passes the stencil test.

StencilCompare STENCIL_COMPARE_LESS = 1

Passes the stencil test when the reference value is less than the existing stencil value.

StencilCompare STENCIL_COMPARE_EQUAL = 2

Passes the stencil test when the reference value is equal to the existing stencil value.

StencilCompare STENCIL_COMPARE_LESS_OR_EQUAL = 3

Passes the stencil test when the reference value is less than or equal to the existing stencil value.

StencilCompare STENCIL_COMPARE_GREATER = 4

Passes the stencil test when the reference value is greater than the existing stencil value.

StencilCompare STENCIL_COMPARE_NOT_EQUAL = 5

Passes the stencil test when the reference value is not equal to the existing stencil value.

StencilCompare STENCIL_COMPARE_GREATER_OR_EQUAL = 6

Passes the stencil test when the reference value is greater than or equal to the existing stencil value.

---

## Property Descriptions

Color albedo_color = Color(1, 1, 1, 1) 

- void set_albedo(value: Color)
- Color get_albedo()

The material's base color.

Note: If detail_enabled is true and a detail_albedo texture is specified, albedo_color will not modulate the detail texture. This can be used to color partial areas of a material by not specifying an albedo texture and using a transparent detail_albedo texture instead.

---

Texture2D albedo_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture to multiply by albedo_color. Used for basic texturing of objects.

If the texture appears unexpectedly too dark or too bright, check albedo_texture_force_srgb.

---

bool albedo_texture_force_srgb = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, forces a conversion of the albedo_texture from nonlinear sRGB encoding to linear encoding. See also vertex_color_is_srgb.

This should only be enabled when needed (typically when using a ViewportTexture as albedo_texture). If albedo_texture_force_srgb is true when it shouldn't be, the texture will appear to be too dark. If albedo_texture_force_srgb is false when it shouldn't be, the texture will appear to be too bright.

---

bool albedo_texture_msdf = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

Enables multichannel signed distance field rendering shader. Use msdf_pixel_range and msdf_outline_size to configure MSDF parameters.

---

float alpha_antialiasing_edge 

- void set_alpha_antialiasing_edge(value: float)
- float get_alpha_antialiasing_edge()

Threshold at which antialiasing will be applied on the alpha channel.

---

AlphaAntiAliasing alpha_antialiasing_mode 

- void set_alpha_antialiasing(value: AlphaAntiAliasing)
- AlphaAntiAliasing get_alpha_antialiasing()

The type of alpha antialiasing to apply.

---

float alpha_hash_scale 

- void set_alpha_hash_scale(value: float)
- float get_alpha_hash_scale()

The hashing scale for Alpha Hash. Recommended values between 0 and 2.

---

float alpha_scissor_threshold 

- void set_alpha_scissor_threshold(value: float)
- float get_alpha_scissor_threshold()

Threshold at which the alpha scissor will discard values. Higher values will result in more pixels being discarded. If the material becomes too opaque at a distance, try increasing alpha_scissor_threshold. If the material disappears at a distance, try decreasing alpha_scissor_threshold.

---

float anisotropy = 0.0 

- void set_anisotropy(value: float)
- float get_anisotropy()

The strength of the anisotropy effect. This is multiplied by anisotropy_flowmap's alpha channel if a texture is defined there and the texture contains an alpha channel.

---

bool anisotropy_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, anisotropy is enabled. Anisotropy changes the shape of the specular blob and aligns it to tangent space. This is useful for brushed aluminum and hair reflections.

Note: Mesh tangents are needed for anisotropy to work. If the mesh does not contain tangents, the anisotropy effect will appear broken.

Note: Material anisotropy should not to be confused with anisotropic texture filtering, which can be enabled by setting texture_filter to TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC.

---

Texture2D anisotropy_flowmap 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that offsets the tangent map for anisotropy calculations and optionally controls the anisotropy effect (if an alpha channel is present). The flowmap texture is expected to be a derivative map, with the red channel representing distortion on the X axis and green channel representing distortion on the Y axis. Values below 0.5 will result in negative distortion, whereas values above 0.5 will result in positive distortion.

If present, the texture's alpha channel will be used to multiply the strength of the anisotropy effect. Fully opaque pixels will keep the anisotropy effect's original strength while fully transparent pixels will disable the anisotropy effect entirely. The flowmap texture's blue channel is ignored.

---

bool ao_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, ambient occlusion is enabled. Ambient occlusion darkens areas based on the ao_texture.

---

float ao_light_affect = 0.0 

- void set_ao_light_affect(value: float)
- float get_ao_light_affect()

Amount that ambient occlusion affects lighting from lights. If 0, ambient occlusion only affects ambient light. If 1, ambient occlusion affects lights just as much as it affects ambient light. This can be used to impact the strength of the ambient occlusion effect, but typically looks unrealistic.

---

bool ao_on_uv2 = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, use UV2 coordinates to look up from the ao_texture.

---

Texture2D ao_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that defines the amount of ambient occlusion for a given point on the object.

---

TextureChannel ao_texture_channel = 0 

- void set_ao_texture_channel(value: TextureChannel)
- TextureChannel get_ao_texture_channel()

Specifies the channel of the ao_texture in which the ambient occlusion information is stored. This is useful when you store the information for multiple effects in a single texture. For example if you stored metallic in the red channel, roughness in the blue, and ambient occlusion in the green you could reduce the number of textures you use.

---

Color backlight = Color(0, 0, 0, 1) 

- void set_backlight(value: Color)
- Color get_backlight()

The color used by the backlight effect. Represents the light passing through an object.

---

bool backlight_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, the backlight effect is enabled. See also subsurf_scatter_transmittance_enabled.

---

Texture2D backlight_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture used to control the backlight effect per-pixel. Added to backlight.

---

bool bent_normal_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, the bent normal map is enabled. This allows for more accurate indirect lighting and specular occlusion.

---

Texture2D bent_normal_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that specifies the average direction of incoming ambient light at a given pixel. The bent_normal_texture only uses the red and green channels; the blue and alpha channels are ignored. The normal read from bent_normal_texture is oriented around the surface normal provided by the Mesh.

Note: A bent normal map is different from a regular normal map. When baking a bent normal map make sure to use a cosine distribution for the bent normal map to work correctly.

Note: The mesh must have both normals and tangents defined in its vertex data. Otherwise, the shading produced by the bent normal map will not look correct. If creating geometry with SurfaceTool, you can use SurfaceTool.generate_normals() and SurfaceTool.generate_tangents() to automatically generate normals and tangents respectively.

Note: Godot expects the bent normal map to use X+, Y+, and Z+ coordinates. See this page [http://wiki.polycount.com/wiki/Normal_Map_Technical_Details#Common_Swizzle_Coordinates] for a comparison of normal map coordinates expected by popular engines.

---

bool billboard_keep_scale = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, the shader will keep the scale set for the mesh. Otherwise, the scale is lost when billboarding. Only applies when billboard_mode is not BILLBOARD_DISABLED.

---

BillboardMode billboard_mode = 0 

- void set_billboard_mode(value: BillboardMode)
- BillboardMode get_billboard_mode()

Controls how the object faces the camera.

Note: Billboard mode is not suitable for VR because the left-right vector of the camera is not horizontal when the screen is attached to your head instead of on the table. See GitHub issue #41567 [https://github.com/godotengine/godot/issues/41567] for details.

---

BlendMode blend_mode = 0 

- void set_blend_mode(value: BlendMode)
- BlendMode get_blend_mode()

The material's blend mode.

Note: Values other than Mix force the object into the transparent pipeline.

---

float clearcoat = 1.0 

- void set_clearcoat(value: float)
- float get_clearcoat()

Sets the strength of the clearcoat effect. Setting to 0 looks the same as disabling the clearcoat effect.

---

bool clearcoat_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, clearcoat rendering is enabled. Adds a secondary transparent pass to the lighting calculation resulting in an added specular blob. This makes materials appear as if they have a clear layer on them that can be either glossy or rough.

Note: Clearcoat rendering is not visible if the material's shading_mode is SHADING_MODE_UNSHADED.

---

float clearcoat_roughness = 0.5 

- void set_clearcoat_roughness(value: float)
- float get_clearcoat_roughness()

Sets the roughness of the clearcoat pass. A higher value results in a rougher clearcoat while a lower value results in a smoother clearcoat.

---

Texture2D clearcoat_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that defines the strength of the clearcoat effect and the glossiness of the clearcoat. Strength is specified in the red channel while glossiness is specified in the green channel.

---

CullMode cull_mode = 0 

- void set_cull_mode(value: CullMode)
- CullMode get_cull_mode()

Determines which side of the triangle to cull depending on whether the triangle faces towards or away from the camera.

---

DepthDrawMode depth_draw_mode = 0 

- void set_depth_draw_mode(value: DepthDrawMode)
- DepthDrawMode get_depth_draw_mode()

Determines when depth rendering takes place. See also transparency.

---

DepthTest depth_test = 0 

- void set_depth_test(value: DepthTest)
- DepthTest get_depth_test()

Experimental: May be affected by future rendering pipeline changes.

Determines which comparison operator is used when testing depth.

Note: Changing depth_test to a non-default value only has a visible effect when used on a transparent material, or a material that has depth_draw_mode set to DEPTH_DRAW_DISABLED.

---

Texture2D detail_albedo 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that specifies the color of the detail overlay. detail_albedo's alpha channel is used as a mask, even when the material is opaque. To use a dedicated texture as a mask, see detail_mask.

Note: detail_albedo is not modulated by albedo_color.

---

BlendMode detail_blend_mode = 0 

- void set_detail_blend_mode(value: BlendMode)
- BlendMode get_detail_blend_mode()

Specifies how the detail_albedo should blend with the current ALBEDO.

---

bool detail_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, enables the detail overlay. Detail is a second texture that gets mixed over the surface of the object based on detail_mask and detail_albedo's alpha channel. This can be used to add variation to objects, or to blend between two different albedo/normal textures.

---

Texture2D detail_mask 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture used to specify how the detail textures get blended with the base textures. detail_mask can be used together with detail_albedo's alpha channel (if any).

---

Texture2D detail_normal 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that specifies the per-pixel normal of the detail overlay. The detail_normal texture only uses the red and green channels; the blue and alpha channels are ignored. The normal read from detail_normal is oriented around the surface normal provided by the Mesh.

Note: Godot expects the normal map to use X+, Y+, and Z+ coordinates. See this page [http://wiki.polycount.com/wiki/Normal_Map_Technical_Details#Common_Swizzle_Coordinates] for a comparison of normal map coordinates expected by popular engines.

---

DetailUV detail_uv_layer = 0 

- void set_detail_uv(value: DetailUV)
- DetailUV get_detail_uv()

Specifies whether to use UV or UV2 for the detail layer.

---

DiffuseMode diffuse_mode = 0 

- void set_diffuse_mode(value: DiffuseMode)
- DiffuseMode get_diffuse_mode()

The algorithm used for diffuse light scattering.

---

bool disable_ambient_light = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, the object receives no ambient light.

---

bool disable_fog = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, the object will not be affected by fog (neither volumetric nor depth fog). This is useful for unshaded or transparent materials (e.g. particles), which without this setting will be affected even if fully transparent.

---

bool disable_receive_shadows = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, the object receives no shadow that would otherwise be cast onto it.

---

bool disable_specular_occlusion = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, disables specular occlusion even if ProjectSettings.rendering/reflections/specular_occlusion/enabled is false.

---

float distance_fade_max_distance = 10.0 

- void set_distance_fade_max_distance(value: float)
- float get_distance_fade_max_distance()

Distance at which the object appears fully opaque.

Note: If distance_fade_max_distance is less than distance_fade_min_distance, the behavior will be reversed. The object will start to fade away at distance_fade_max_distance and will fully disappear once it reaches distance_fade_min_distance.

---

float distance_fade_min_distance = 0.0 

- void set_distance_fade_min_distance(value: float)
- float get_distance_fade_min_distance()

Distance at which the object starts to become visible. If the object is less than this distance away, it will be invisible.

Note: If distance_fade_min_distance is greater than distance_fade_max_distance, the behavior will be reversed. The object will start to fade away at distance_fade_max_distance and will fully disappear once it reaches distance_fade_min_distance.

---

DistanceFadeMode distance_fade_mode = 0 

- void set_distance_fade(value: DistanceFadeMode)
- DistanceFadeMode get_distance_fade()

Specifies which type of fade to use. Can be any of the DistanceFadeModes.

---

Color emission = Color(0, 0, 0, 1) 

- void set_emission(value: Color)
- Color get_emission()

The emitted light's color. See emission_enabled.

---

bool emission_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, the body emits light. Emitting light makes the object appear brighter. The object can also cast light on other objects if a VoxelGI, SDFGI, or LightmapGI is used and this object is used in baked lighting.

---

float emission_energy_multiplier = 1.0 

- void set_emission_energy_multiplier(value: float)
- float get_emission_energy_multiplier()

Multiplier for emitted light. See emission_enabled.

---

float emission_intensity 

- void set_emission_intensity(value: float)
- float get_emission_intensity()

Luminance of emitted light, measured in nits (candela per square meter). Only available when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is enabled. The default is roughly equivalent to an indoor lightbulb.

---

bool emission_on_uv2 = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

Use UV2 to read from the emission_texture.

---

EmissionOperator emission_operator = 0 

- void set_emission_operator(value: EmissionOperator)
- EmissionOperator get_emission_operator()

Sets how emission interacts with emission_texture. Can either add or multiply.

---

Texture2D emission_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that specifies how much surface emits light at a given point.

---

bool fixed_size = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, the object is rendered at the same size regardless of distance. The object's size on screen is the same as if the camera was 1.0 units away from the object's origin, regardless of the actual distance from the camera. The Camera3D's field of view (or Camera3D.size when in orthogonal/frustum mode) still affects the size the object is drawn at.

---

float fov_override = 75.0 

- void set_fov_override(value: float)
- float get_fov_override()

Overrides the Camera3D's field of view angle (in degrees).

Note: This behaves as if the field of view is set on a Camera3D with Camera3D.keep_aspect set to Camera3D.KEEP_HEIGHT. Additionally, it may not look correct on a non-perspective camera where the field of view setting is ignored.

---

bool grow = false 

- void set_grow_enabled(value: bool)
- bool is_grow_enabled()

If true, enables the vertex grow setting. This can be used to create mesh-based outlines using a second material pass and its cull_mode set to CULL_FRONT. See also grow_amount.

Note: Vertex growth cannot create new vertices, which means that visible gaps may occur in sharp corners. This can be alleviated by designing the mesh to use smooth normals exclusively using face weighted normals [http://wiki.polycount.com/wiki/Face_weighted_normals] in the 3D authoring software. In this case, grow will be able to join every outline together, just like in the original mesh.

---

float grow_amount = 0.0 

- void set_grow(value: float)
- float get_grow()

Grows object vertices in the direction of their normals. Only effective if grow is true.

---

bool heightmap_deep_parallax = false 

- void set_heightmap_deep_parallax(value: bool)
- bool is_heightmap_deep_parallax_enabled()

If true, uses parallax occlusion mapping to represent depth in the material instead of simple offset mapping (see heightmap_enabled). This results in a more convincing depth effect, but is much more expensive on the GPU. Only enable this on materials where it makes a significant visual difference.

---

bool heightmap_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, height mapping is enabled (also called "parallax mapping" or "depth mapping"). See also normal_enabled. Height mapping is a demanding feature on the GPU, so it should only be used on materials where it makes a significant visual difference.

Note: Height mapping is not supported if triplanar mapping is used on the same material. The value of heightmap_enabled will be ignored if uv1_triplanar is enabled.

---

bool heightmap_flip_binormal = false 

- void set_heightmap_deep_parallax_flip_binormal(value: bool)
- bool get_heightmap_deep_parallax_flip_binormal()

If true, flips the mesh's binormal vectors when interpreting the height map. If the heightmap effect looks strange when the camera moves (even with a reasonable heightmap_scale), try setting this to true.

---

bool heightmap_flip_tangent = false 

- void set_heightmap_deep_parallax_flip_tangent(value: bool)
- bool get_heightmap_deep_parallax_flip_tangent()

If true, flips the mesh's tangent vectors when interpreting the height map. If the heightmap effect looks strange when the camera moves (even with a reasonable heightmap_scale), try setting this to true.

---

bool heightmap_flip_texture = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, interprets the height map texture as a depth map, with brighter values appearing to be "lower" in altitude compared to darker values.

This can be enabled for compatibility with some materials authored for Godot 3.x. This is not necessary if the Invert import option was used to invert the depth map in Godot 3.x, in which case heightmap_flip_texture should remain false.

---

int heightmap_max_layers 

- void set_heightmap_deep_parallax_max_layers(value: int)
- int get_heightmap_deep_parallax_max_layers()

The number of layers to use for parallax occlusion mapping when the camera is up close to the material. Higher values result in a more convincing depth effect, especially in materials that have steep height changes. Higher values have a significant cost on the GPU, so it should only be increased on materials where it makes a significant visual difference.

Note: Only effective if heightmap_deep_parallax is true.

---

int heightmap_min_layers 

- void set_heightmap_deep_parallax_min_layers(value: int)
- int get_heightmap_deep_parallax_min_layers()

The number of layers to use for parallax occlusion mapping when the camera is far away from the material. Higher values result in a more convincing depth effect, especially in materials that have steep height changes. Higher values have a significant cost on the GPU, so it should only be increased on materials where it makes a significant visual difference.

Note: Only effective if heightmap_deep_parallax is true.

---

float heightmap_scale = 5.0 

- void set_heightmap_scale(value: float)
- float get_heightmap_scale()

The heightmap scale to use for the parallax effect (see heightmap_enabled). The default value is tuned so that the highest point (value = 255) appears to be 5 cm higher than the lowest point (value = 0). Higher values result in a deeper appearance, but may result in artifacts appearing when looking at the material from oblique angles, especially when the camera moves. Negative values can be used to invert the parallax effect, but this is different from inverting the texture using heightmap_flip_texture as the material will also appear to be "closer" to the camera. In most cases, heightmap_scale should be kept to a positive value.

Note: If the height map effect looks strange regardless of this value, try adjusting heightmap_flip_binormal and heightmap_flip_tangent. See also heightmap_texture for recommendations on authoring heightmap textures, as the way the heightmap texture is authored affects how heightmap_scale behaves.

---

Texture2D heightmap_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

The texture to use as a height map. See also heightmap_enabled.

For best results, the texture should be normalized (with heightmap_scale reduced to compensate). In GIMP [https://gimp.org], this can be done using Colors > Auto > Equalize. If the texture only uses a small part of its available range, the parallax effect may look strange, especially when the camera moves.

Note: To reduce memory usage and improve loading times, you may be able to use a lower-resolution heightmap texture as most heightmaps are only comprised of low-frequency data.

---

float metallic = 0.0 

- void set_metallic(value: float)
- float get_metallic()

A high value makes the material appear more like a metal. Non-metals use their albedo as the diffuse color and add diffuse to the specular reflection. With non-metals, the reflection appears on top of the albedo color. Metals use their albedo as a multiplier to the specular reflection and set the diffuse color to black resulting in a tinted reflection. Materials work better when fully metal or fully non-metal, values between 0 and 1 should only be used for blending between metal and non-metal sections. To alter the amount of reflection use roughness.

---

float metallic_specular = 0.5 

- void set_specular(value: float)
- float get_specular()

Adjusts the strength of specular reflections. Specular reflections are composed of scene reflections and the specular lobe which is the bright spot that is reflected from light sources. When set to 0.0, no specular reflections will be visible. This differs from the SPECULAR_DISABLED SpecularMode as SPECULAR_DISABLED only applies to the specular lobe from the light source.

Note: Unlike metallic, this is not energy-conserving, so it should be left at 0.5 in most cases. See also roughness.

---

Texture2D metallic_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture used to specify metallic for an object. This is multiplied by metallic.

---

TextureChannel metallic_texture_channel = 0 

- void set_metallic_texture_channel(value: TextureChannel)
- TextureChannel get_metallic_texture_channel()

Specifies the channel of the metallic_texture in which the metallic information is stored. This is useful when you store the information for multiple effects in a single texture. For example if you stored metallic in the red channel, roughness in the blue, and ambient occlusion in the green you could reduce the number of textures you use.

---

float msdf_outline_size = 0.0 

- void set_msdf_outline_size(value: float)
- float get_msdf_outline_size()

The width of the shape outline.

---

float msdf_pixel_range = 4.0 

- void set_msdf_pixel_range(value: float)
- float get_msdf_pixel_range()

The width of the range around the shape between the minimum and maximum representable signed distance.

---

bool no_depth_test = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, depth testing is disabled and the object will be drawn in render order.

---

bool normal_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, normal mapping is enabled. This has a slight performance cost, especially on mobile GPUs.

---

float normal_scale = 1.0 

- void set_normal_scale(value: float)
- float get_normal_scale()

The strength of the normal map's effect.

---

Texture2D normal_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture used to specify the normal at a given pixel. The normal_texture only uses the red and green channels; the blue and alpha channels are ignored. The normal read from normal_texture is oriented around the surface normal provided by the Mesh.

Note: The mesh must have both normals and tangents defined in its vertex data. Otherwise, the normal map won't render correctly and will only appear to darken the whole surface. If creating geometry with SurfaceTool, you can use SurfaceTool.generate_normals() and SurfaceTool.generate_tangents() to automatically generate normals and tangents respectively.

Note: Godot expects the normal map to use X+, Y+, and Z+ coordinates. See this page [http://wiki.polycount.com/wiki/Normal_Map_Technical_Details#Common_Swizzle_Coordinates] for a comparison of normal map coordinates expected by popular engines.

Note: If detail_enabled is true, the detail_albedo texture is drawn below the normal_texture. To display a normal map above the detail_albedo texture, use detail_normal instead.

---

Texture2D orm_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

The Occlusion/Roughness/Metallic texture to use. This is a more efficient replacement of ao_texture, roughness_texture and metallic_texture in ORMMaterial3D. Ambient occlusion is stored in the red channel. Roughness map is stored in the green channel. Metallic map is stored in the blue channel. The alpha channel is ignored.

---

int particles_anim_h_frames 

- void set_particles_anim_h_frames(value: int)
- int get_particles_anim_h_frames()

The number of horizontal frames in the particle sprite sheet. Only enabled when using BILLBOARD_PARTICLES. See billboard_mode.

---

bool particles_anim_loop 

- void set_particles_anim_loop(value: bool)
- bool get_particles_anim_loop()

If true, particle animations are looped. Only enabled when using BILLBOARD_PARTICLES. See billboard_mode.

---

int particles_anim_v_frames 

- void set_particles_anim_v_frames(value: int)
- int get_particles_anim_v_frames()

The number of vertical frames in the particle sprite sheet. Only enabled when using BILLBOARD_PARTICLES. See billboard_mode.

---

float point_size = 1.0 

- void set_point_size(value: float)
- float get_point_size()

The point size in pixels. See use_point_size.

---

float proximity_fade_distance = 1.0 

- void set_proximity_fade_distance(value: float)
- float get_proximity_fade_distance()

Distance over which the fade effect takes place. The larger the distance the longer it takes for an object to fade.

---

bool proximity_fade_enabled = false 

- void set_proximity_fade_enabled(value: bool)
- bool is_proximity_fade_enabled()

If true, the proximity fade effect is enabled. The proximity fade effect fades out each pixel based on its distance to another object.

---

bool refraction_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, the refraction effect is enabled. Distorts transparency based on light from behind the object.

Note: Refraction is implemented using the screen texture. Only opaque materials will appear in the refraction, since transparent materials do not appear in the screen texture.

---

float refraction_scale = 0.05 

- void set_refraction(value: float)
- float get_refraction()

The strength of the refraction effect.

---

Texture2D refraction_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture that controls the strength of the refraction per-pixel. Multiplied by refraction_scale.

---

TextureChannel refraction_texture_channel = 0 

- void set_refraction_texture_channel(value: TextureChannel)
- TextureChannel get_refraction_texture_channel()

Specifies the channel of the refraction_texture in which the refraction information is stored. This is useful when you store the information for multiple effects in a single texture. For example if you stored refraction in the red channel, roughness in the blue, and ambient occlusion in the green you could reduce the number of textures you use.

---

float rim = 1.0 

- void set_rim(value: float)
- float get_rim()

Sets the strength of the rim lighting effect.

---

bool rim_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, rim effect is enabled. Rim lighting increases the brightness at glancing angles on an object.

Note: Rim lighting is not visible if the material's shading_mode is SHADING_MODE_UNSHADED.

---

Texture2D rim_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture used to set the strength of the rim lighting effect per-pixel. Multiplied by rim.

---

float rim_tint = 0.5 

- void set_rim_tint(value: float)
- float get_rim_tint()

The amount of to blend light and albedo color when rendering rim effect. If 0 the light color is used, while 1 means albedo color is used. An intermediate value generally works best.

---

float roughness = 1.0 

- void set_roughness(value: float)
- float get_roughness()

Surface reflection. A value of 0 represents a perfect mirror while a value of 1 completely blurs the reflection. See also metallic.

---

Texture2D roughness_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture used to control the roughness per-pixel. Multiplied by roughness.

---

TextureChannel roughness_texture_channel = 0 

- void set_roughness_texture_channel(value: TextureChannel)
- TextureChannel get_roughness_texture_channel()

Specifies the channel of the roughness_texture in which the roughness information is stored. This is useful when you store the information for multiple effects in a single texture. For example if you stored metallic in the red channel, roughness in the blue, and ambient occlusion in the green you could reduce the number of textures you use.

---

ShadingMode shading_mode = 1 

- void set_shading_mode(value: ShadingMode)
- ShadingMode get_shading_mode()

Sets whether the shading takes place, per-pixel, per-vertex or unshaded. Per-vertex lighting is faster, making it the best choice for mobile applications, however it looks considerably worse than per-pixel. Unshaded rendering is the fastest, but disables all interactions with lights.

---

bool shadow_to_opacity = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, enables the "shadow to opacity" render mode where lighting modifies the alpha so shadowed areas are opaque and non-shadowed areas are transparent. Useful for overlaying shadows onto a camera feed in AR.

---

SpecularMode specular_mode = 0 

- void set_specular_mode(value: SpecularMode)
- SpecularMode get_specular_mode()

The method for rendering the specular blob.

Note: specular_mode only applies to the specular blob. It does not affect specular reflections from the sky, screen-space reflections, VoxelGI, SDFGI or ReflectionProbes. To disable reflections from these sources as well, set metallic_specular to 0.0 instead.

---

Color stencil_color = Color(0, 0, 0, 1) 

- void set_stencil_effect_color(value: Color)
- Color get_stencil_effect_color()

Experimental: May be affected by future rendering pipeline changes.

The primary color of the stencil effect.

---

StencilCompare stencil_compare = 0 

- void set_stencil_compare(value: StencilCompare)
- StencilCompare get_stencil_compare()

Experimental: May be affected by future rendering pipeline changes.

The comparison operator to use for stencil masking operations.

---

int stencil_flags = 0 

- void set_stencil_flags(value: int)
- int get_stencil_flags()

Experimental: May be affected by future rendering pipeline changes.

The flags dictating how the stencil operation behaves.

---

StencilMode stencil_mode = 0 

- void set_stencil_mode(value: StencilMode)
- StencilMode get_stencil_mode()

Experimental: May be affected by future rendering pipeline changes.

The stencil effect mode.

---

float stencil_outline_thickness = 0.01 

- void set_stencil_effect_outline_thickness(value: float)
- float get_stencil_effect_outline_thickness()

Experimental: May be affected by future rendering pipeline changes.

The outline thickness for STENCIL_MODE_OUTLINE.

---

int stencil_reference = 1 

- void set_stencil_reference(value: int)
- int get_stencil_reference()

Experimental: May be affected by future rendering pipeline changes.

The stencil reference value (0-255). Typically a power of 2.

---

bool subsurf_scatter_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, subsurface scattering is enabled. Emulates light that penetrates an object's surface, is scattered, and then emerges. Subsurface scattering quality is controlled by ProjectSettings.rendering/environment/subsurface_scattering/subsurface_scattering_quality.

Note: Subsurface scattering is not supported on viewports that have a transparent background (where Viewport.transparent_bg is true).

---

bool subsurf_scatter_skin_mode = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, subsurface scattering will use a special mode optimized for the color and density of human skin, such as boosting the intensity of the red channel in subsurface scattering.

---

float subsurf_scatter_strength = 0.0 

- void set_subsurface_scattering_strength(value: float)
- float get_subsurface_scattering_strength()

The strength of the subsurface scattering effect. The depth of the effect is also controlled by ProjectSettings.rendering/environment/subsurface_scattering/subsurface_scattering_scale, which is set globally.

---

Texture2D subsurf_scatter_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

Texture used to control the subsurface scattering strength. Stored in the red texture channel. Multiplied by subsurf_scatter_strength.

---

float subsurf_scatter_transmittance_boost = 0.0 

- void set_transmittance_boost(value: float)
- float get_transmittance_boost()

The intensity of the subsurface scattering transmittance effect.

---

Color subsurf_scatter_transmittance_color = Color(1, 1, 1, 1) 

- void set_transmittance_color(value: Color)
- Color get_transmittance_color()

The color to multiply the subsurface scattering transmittance effect with. Ignored if subsurf_scatter_skin_mode is true.

---

float subsurf_scatter_transmittance_depth = 0.1 

- void set_transmittance_depth(value: float)
- float get_transmittance_depth()

The depth of the subsurface scattering transmittance effect.

---

bool subsurf_scatter_transmittance_enabled = false 

- void set_feature(feature: Feature, enable: bool)
- bool get_feature(feature: Feature) const

If true, enables subsurface scattering transmittance. Only effective if subsurf_scatter_enabled is true. See also backlight_enabled.

---

Texture2D subsurf_scatter_transmittance_texture 

- void set_texture(param: TextureParam, texture: Texture2D)
- Texture2D get_texture(param: TextureParam) const

The texture to use for multiplying the intensity of the subsurface scattering transmittance intensity. See also subsurf_scatter_texture. Ignored if subsurf_scatter_skin_mode is true.

---

TextureFilter texture_filter = 3 

- void set_texture_filter(value: TextureFilter)
- TextureFilter get_texture_filter()

Filter flags for the texture.

Note: heightmap_texture is always sampled with linear filtering, even if nearest-neighbor filtering is selected here. This is to ensure the heightmap effect looks as intended. If you need sharper height transitions between pixels, resize the heightmap texture in an image editor with nearest-neighbor filtering.

---

bool texture_repeat = true 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, the texture repeats when exceeding the texture's size. See FLAG_USE_TEXTURE_REPEAT.

---

Transparency transparency = 0 

- void set_transparency(value: Transparency)
- Transparency get_transparency()

The material's transparency mode. Some transparency modes will disable shadow casting. Any transparency mode other than TRANSPARENCY_DISABLED has a greater performance impact compared to opaque rendering. See also blend_mode.

---

bool use_fov_override = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true use fov_override to override the Camera3D's field of view angle.

---

bool use_particle_trails = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, enables parts of the shader required for GPUParticles3D trails to function. This also requires using a mesh with appropriate skinning, such as RibbonTrailMesh or TubeTrailMesh. Enabling this feature outside of materials used in GPUParticles3D meshes will break material rendering.

---

bool use_point_size = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, render point size can be changed.

Note: This is only effective for objects whose geometry is point-based rather than triangle-based. See also point_size.

---

bool use_z_clip_scale = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true use z_clip_scale to scale the object being rendered towards the camera to avoid clipping into things like walls.

---

Vector3 uv1_offset = Vector3(0, 0, 0) 

- void set_uv1_offset(value: Vector3)
- Vector3 get_uv1_offset()

How much to offset the UV coordinates. This amount will be added to UV in the vertex function. This can be used to offset a texture. The Z component is used when uv1_triplanar is enabled, but it is not used anywhere else.

---

Vector3 uv1_scale = Vector3(1, 1, 1) 

- void set_uv1_scale(value: Vector3)
- Vector3 get_uv1_scale()

How much to scale the UV coordinates. This is multiplied by UV in the vertex function. The Z component is used when uv1_triplanar is enabled, but it is not used anywhere else.

---

bool uv1_triplanar = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, instead of using UV textures will use a triplanar texture lookup to determine how to apply textures. Triplanar uses the orientation of the object's surface to blend between texture coordinates. It reads from the source texture 3 times, once for each axis and then blends between the results based on how closely the pixel aligns with each axis. This is often used for natural features to get a realistic blend of materials. Because triplanar texturing requires many more texture reads per-pixel it is much slower than normal UV texturing. Additionally, because it is blending the texture between the three axes, it is unsuitable when you are trying to achieve crisp texturing.

---

float uv1_triplanar_sharpness = 1.0 

- void set_uv1_triplanar_blend_sharpness(value: float)
- float get_uv1_triplanar_blend_sharpness()

A lower number blends the texture more softly while a higher number blends the texture more sharply.

Note: uv1_triplanar_sharpness is clamped between 0.0 and 150.0 (inclusive) as values outside that range can look broken depending on the mesh.

---

bool uv1_world_triplanar = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, triplanar mapping for UV is calculated in world space rather than object local space. See also uv1_triplanar.

---

Vector3 uv2_offset = Vector3(0, 0, 0) 

- void set_uv2_offset(value: Vector3)
- Vector3 get_uv2_offset()

How much to offset the UV2 coordinates. This amount will be added to UV2 in the vertex function. This can be used to offset a texture. The Z component is used when uv2_triplanar is enabled, but it is not used anywhere else.

---

Vector3 uv2_scale = Vector3(1, 1, 1) 

- void set_uv2_scale(value: Vector3)
- Vector3 get_uv2_scale()

How much to scale the UV2 coordinates. This is multiplied by UV2 in the vertex function. The Z component is used when uv2_triplanar is enabled, but it is not used anywhere else.

---

bool uv2_triplanar = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, instead of using UV2 textures will use a triplanar texture lookup to determine how to apply textures. Triplanar uses the orientation of the object's surface to blend between texture coordinates. It reads from the source texture 3 times, once for each axis and then blends between the results based on how closely the pixel aligns with each axis. This is often used for natural features to get a realistic blend of materials. Because triplanar texturing requires many more texture reads per-pixel it is much slower than normal UV texturing. Additionally, because it is blending the texture between the three axes, it is unsuitable when you are trying to achieve crisp texturing.

---

float uv2_triplanar_sharpness = 1.0 

- void set_uv2_triplanar_blend_sharpness(value: float)
- float get_uv2_triplanar_blend_sharpness()

A lower number blends the texture more softly while a higher number blends the texture more sharply.

Note: uv2_triplanar_sharpness is clamped between 0.0 and 150.0 (inclusive) as values outside that range can look broken depending on the mesh.

---

bool uv2_world_triplanar = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, triplanar mapping for UV2 is calculated in world space rather than object local space. See also uv2_triplanar.

---

bool vertex_color_is_srgb = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, vertex colors are considered to be stored in nonlinear sRGB encoding and are converted to linear encoding during rendering. If false, vertex colors are considered to be stored in linear encoding and are rendered as-is. See also albedo_texture_force_srgb.

Note: Only effective when using the Forward+ and Mobile rendering methods, not Compatibility.

---

bool vertex_color_use_as_albedo = false 

- void set_flag(flag: Flags, enable: bool)
- bool get_flag(flag: Flags) const

If true, the vertex color is used as albedo color.

---

float z_clip_scale = 1.0 

- void set_z_clip_scale(value: float)
- float get_z_clip_scale()

Scales the object being rendered towards the camera to avoid clipping into things like walls. This is intended to be used for objects that are fixed with respect to the camera like player arms, tools, etc. Lighting and shadows will continue to work correctly when this setting is adjusted, but screen-space effects like SSAO and SSR may break with lower scales. Therefore, try to keep this setting as close to 1.0 as possible.

---

## Method Descriptions

bool get_feature(feature: Feature) const 

Returns true if the specified feature is enabled.

---

bool get_flag(flag: Flags) const 

Returns true if the specified flag is enabled.

---

Texture2D get_texture(param: TextureParam) const 

Returns the Texture2D associated with the specified texture param.

---

void set_feature(feature: Feature, enable: bool) 

If enable is true, enables the specified feature. Many features that are available in BaseMaterial3D need to be enabled before use. This way, the cost for using the feature is only incurred when specified. Features can also be enabled by setting their corresponding property to true.

---

void set_flag(flag: Flags, enable: bool) 

If enable is true, enables the specified flag. Flags are optional behavior that can be turned on and off. Only one flag can be enabled at a time with this function, the flag enumerators cannot be bit-masked together to enable or disable multiple flags at once. Flags can also be enabled by setting their corresponding property to true.

---

void set_texture(param: TextureParam, texture: Texture2D) 

Sets the texture for the slot specified by param.
# BitMap

Inherits: Resource < RefCounted < Object

Boolean matrix.

## Description

A two-dimensional array of boolean values, can be used to efficiently store a binary matrix (every matrix element takes only one bit) and query the values using natural cartesian coordinates.

## Methods

Image | convert_to_image() const
void | create(size: Vector2i)
void | create_from_image_alpha(image: Image, threshold: float = 0.1)
bool | get_bit(x: int, y: int) const
bool | get_bitv(position: Vector2i) const
Vector2i | get_size() const
int | get_true_bit_count() const
void | grow_mask(pixels: int, rect: Rect2i)
Array[PackedVector2Array] | opaque_to_polygons(rect: Rect2i, epsilon: float = 2.0) const
void | resize(new_size: Vector2i)
void | set_bit(x: int, y: int, bit: bool)
void | set_bit_rect(rect: Rect2i, bit: bool)
void | set_bitv(position: Vector2i, bit: bool)

---

## Method Descriptions

Image convert_to_image() const 

Returns an image of the same size as the bitmap and with an Format of type Image.FORMAT_L8. true bits of the bitmap are being converted into white pixels, and false bits into black.

---

void create(size: Vector2i) 

Creates a bitmap with the specified size, filled with false.

---

void create_from_image_alpha(image: Image, threshold: float = 0.1) 

Creates a bitmap that matches the given image dimensions, every element of the bitmap is set to false if the alpha value of the image at that position is equal to threshold or less, and true in other case.

---

bool get_bit(x: int, y: int) const 

Returns bitmap's value at the specified position.

---

bool get_bitv(position: Vector2i) const 

Returns bitmap's value at the specified position.

---

Vector2i get_size() const 

Returns bitmap's dimensions.

---

int get_true_bit_count() const 

Returns the number of bitmap elements that are set to true.

---

void grow_mask(pixels: int, rect: Rect2i) 

Applies morphological dilation or erosion to the bitmap. If pixels is positive, dilation is applied to the bitmap. If pixels is negative, erosion is applied to the bitmap. rect defines the area where the morphological operation is applied. Pixels located outside the rect are unaffected by grow_mask().

---

Array[PackedVector2Array] opaque_to_polygons(rect: Rect2i, epsilon: float = 2.0) const 

Creates an Array of polygons covering a rectangular portion of the bitmap. It uses a marching squares algorithm, followed by Ramer-Douglas-Peucker (RDP) reduction of the number of vertices. Each polygon is described as a PackedVector2Array of its vertices.

To get polygons covering the whole bitmap, pass:

```gdscript
Rect2(Vector2(), get_size())
```

epsilon is passed to RDP to control how accurately the polygons cover the bitmap: a lower epsilon corresponds to more points in the polygons.

---

void resize(new_size: Vector2i) 

Resizes the image to new_size.

---

void set_bit(x: int, y: int, bit: bool) 

Sets the bitmap's element at the specified position, to the specified value.

---

void set_bit_rect(rect: Rect2i, bit: bool) 

Sets a rectangular portion of the bitmap to the specified value.

---

void set_bitv(position: Vector2i, bit: bool) 

Sets the bitmap's element at the specified position, to the specified value.
# BlitMaterial

Inherits: Material < Resource < RefCounted < Object

A material that processes blit calls to a DrawableTexture.

## Description

A material resource that can be used by DrawableTextures when processing blit calls to draw.

## Properties

BlendMode | blend_mode | 0

---

## Enumerations

enum BlendMode
BlendMode BLEND_MODE_MIX = 0

Mix blending mode. Colors are assumed to be independent of the alpha (opacity) value.

BlendMode BLEND_MODE_ADD = 1

Additive blending mode.

BlendMode BLEND_MODE_SUB = 2

Subtractive blending mode.

BlendMode BLEND_MODE_MUL = 3

Multiplicative blending mode.

BlendMode BLEND_MODE_DISABLED = 4

No blending mode, direct color copy.

---

## Property Descriptions

BlendMode blend_mode = 0 

- void set_blend_mode(value: BlendMode)
- BlendMode get_blend_mode()

The manner in which the newly blitted texture is blended with the original DrawableTexture.
# BoneMap

Inherits: Resource < RefCounted < Object

Describes a mapping of bone names for retargeting Skeleton3D into common names defined by a SkeletonProfile.

## Description

This class contains a dictionary that uses a list of bone names in SkeletonProfile as key names.

By assigning the actual Skeleton3D bone name as the key value, it maps the Skeleton3D to the SkeletonProfile.

## Tutorials

- Retargeting 3D Skeletons

## Properties

SkeletonProfile | profile

## Methods

StringName | find_profile_bone_name(skeleton_bone_name: StringName) const
StringName | get_skeleton_bone_name(profile_bone_name: StringName) const
void | set_skeleton_bone_name(profile_bone_name: StringName, skeleton_bone_name: StringName)

---

## Signals

bone_map_updated() 

This signal is emitted when change the key value in the BoneMap. This is used to validate mapping and to update BoneMap editor.

---

profile_updated() 

This signal is emitted when change the value in profile or change the reference of profile. This is used to update key names in the BoneMap and to redraw the BoneMap editor.

---

## Property Descriptions

SkeletonProfile profile 

- void set_profile(value: SkeletonProfile)
- SkeletonProfile get_profile()

A SkeletonProfile of the mapping target. Key names in the BoneMap are synchronized with it.

---

## Method Descriptions

StringName find_profile_bone_name(skeleton_bone_name: StringName) const 

Returns a profile bone name having skeleton_bone_name. If not found, an empty StringName will be returned.

In the retargeting process, the returned bone name is the bone name of the target skeleton.

---

StringName get_skeleton_bone_name(profile_bone_name: StringName) const 

Returns a skeleton bone name is mapped to profile_bone_name.

In the retargeting process, the returned bone name is the bone name of the source skeleton.

---

void set_skeleton_bone_name(profile_bone_name: StringName, skeleton_bone_name: StringName) 

Maps a skeleton bone name to profile_bone_name.

In the retargeting process, the setting bone name is the bone name of the source skeleton.
# BoxMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Generate an axis-aligned box PrimitiveMesh.

## Description

Generate an axis-aligned box PrimitiveMesh.

The box's UV layout is arranged in a 3×2 layout that allows texturing each face individually. To apply the same texture on all faces, change the material's UV property to Vector3(3, 2, 1). This is equivalent to adding UV *= vec2(3.0, 2.0) in a vertex shader.

Note: When using a large textured BoxMesh (e.g. as a floor), you may stumble upon UV jittering issues depending on the camera angle. To solve this, increase subdivide_depth, subdivide_height and subdivide_width until you no longer notice UV jittering.

## Properties

Vector3 | size | Vector3(1, 1, 1)
int | subdivide_depth | 0
int | subdivide_height | 0
int | subdivide_width | 0

---

## Property Descriptions

Vector3 size = Vector3(1, 1, 1) 

- void set_size(value: Vector3)
- Vector3 get_size()

The box's width, height and depth.

---

int subdivide_depth = 0 

- void set_subdivide_depth(value: int)
- int get_subdivide_depth()

Number of extra edge loops inserted along the Z axis.

---

int subdivide_height = 0 

- void set_subdivide_height(value: int)
- int get_subdivide_height()

Number of extra edge loops inserted along the Y axis.

---

int subdivide_width = 0 

- void set_subdivide_width(value: int)
- int get_subdivide_width()

Number of extra edge loops inserted along the X axis.
# BoxOccluder3D

Inherits: Occluder3D < Resource < RefCounted < Object

Cuboid shape for use with occlusion culling in OccluderInstance3D.

## Description

BoxOccluder3D stores a cuboid shape that can be used by the engine's occlusion culling system.

See OccluderInstance3D's documentation for instructions on setting up occlusion culling.

## Tutorials

- Occlusion culling

## Properties

Vector3 | size | Vector3(1, 1, 1)

---

## Property Descriptions

Vector3 size = Vector3(1, 1, 1) 

- void set_size(value: Vector3)
- Vector3 get_size()

The box's size in 3D units.
# BoxShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D box shape used for physics collision.

## Description

A 3D box shape, intended for use in physics. Usually used to provide a shape for a CollisionShape3D.

Performance: BoxShape3D is fast to check collisions against. It is faster than CapsuleShape3D and CylinderShape3D, but slower than SphereShape3D.

## Tutorials

- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]
- 3D Kinematic Character Demo [https://godotengine.org/asset-library/asset/2739]
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]

## Properties

Vector3 | size | Vector3(1, 1, 1)

---

## Property Descriptions

Vector3 size = Vector3(1, 1, 1) 

- void set_size(value: Vector3)
- Vector3 get_size()

The box's width, height and depth.
# ButtonGroup

Inherits: Resource < RefCounted < Object

A group of buttons that doesn't allow more than one button to be pressed at a time.

## Description

A group of BaseButton-derived buttons. The buttons in a ButtonGroup are treated like radio buttons: No more than one button can be pressed at a time. Some types of buttons (such as CheckBox) may have a special appearance in this state.

Every member of a ButtonGroup should have BaseButton.toggle_mode set to true.

## Properties

bool | allow_unpress | false
bool | resource_local_to_scene | true (overrides Resource)

## Methods

Array[BaseButton] | get_buttons()
BaseButton | get_pressed_button()

---

## Signals

pressed(button: BaseButton) 

Emitted when one of the buttons of the group is pressed.

---

## Property Descriptions

bool allow_unpress = false 

- void set_allow_unpress(value: bool)
- bool is_allow_unpress()

If true, it is possible to unpress all buttons in this ButtonGroup.

---

## Method Descriptions

Array[BaseButton] get_buttons() 

Returns an Array of Buttons who have this as their ButtonGroup (see BaseButton.button_group).

---

BaseButton get_pressed_button() 

Returns the current pressed button.
# CameraAttributes

Inherits: Resource < RefCounted < Object

Inherited By: CameraAttributesPhysical, CameraAttributesPractical

Parent class for camera settings.

## Description

Controls camera-specific attributes such as depth of field and exposure override.

When used in a WorldEnvironment it provides default settings for exposure, auto-exposure, and depth of field that will be used by all cameras without their own CameraAttributes, including the editor camera. When used in a Camera3D it will override any CameraAttributes set in the WorldEnvironment. When used in VoxelGI or LightmapGI, only the exposure settings will be used.

See also Environment for general 3D environment settings.

This is a pure virtual class that is inherited by CameraAttributesPhysical and CameraAttributesPractical.

## Properties

bool | auto_exposure_enabled | false
float | auto_exposure_scale | 0.4
float | auto_exposure_speed | 0.5
float | exposure_multiplier | 1.0
float | exposure_sensitivity | 100.0

---

## Property Descriptions

bool auto_exposure_enabled = false 

- void set_auto_exposure_enabled(value: bool)
- bool is_auto_exposure_enabled()

If true, enables the tonemapping auto exposure mode of the scene renderer. If true, the renderer will automatically determine the exposure setting to adapt to the scene's illumination and the observed light.

Note: Auto-exposure is only supported in the Forward+ rendering method, not Mobile or Compatibility.

---

float auto_exposure_scale = 0.4 

- void set_auto_exposure_scale(value: float)
- float get_auto_exposure_scale()

The scale of the auto exposure effect. Affects the intensity of auto exposure.

---

float auto_exposure_speed = 0.5 

- void set_auto_exposure_speed(value: float)
- float get_auto_exposure_speed()

The speed of the auto exposure effect. Affects the time needed for the camera to perform auto exposure.

---

float exposure_multiplier = 1.0 

- void set_exposure_multiplier(value: float)
- float get_exposure_multiplier()

Multiplier for the exposure amount. A higher value results in a brighter image.

---

float exposure_sensitivity = 100.0 

- void set_exposure_sensitivity(value: float)
- float get_exposure_sensitivity()

Sensitivity of camera sensors, measured in ISO. A higher sensitivity results in a brighter image.

If auto_exposure_enabled is true, this can be used as a method of exposure compensation, doubling the value will increase the exposure value (measured in EV100) by 1 stop.

Note: Only available when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is enabled.
# CameraAttributesPhysical

Inherits: CameraAttributes < Resource < RefCounted < Object

Physically-based camera settings.

## Description

CameraAttributesPhysical is used to set rendering settings based on a physically-based camera's settings. It is responsible for exposure, auto-exposure, and depth of field.

When used in a WorldEnvironment it provides default settings for exposure, auto-exposure, and depth of field that will be used by all cameras without their own CameraAttributes, including the editor camera. When used in a Camera3D it will override any CameraAttributes set in the WorldEnvironment and will override the Camera3Ds Camera3D.far, Camera3D.near, Camera3D.fov, and Camera3D.keep_aspect properties. When used in VoxelGI or LightmapGI, only the exposure settings will be used.

The default settings are intended for use in an outdoor environment, tips for settings for use in an indoor environment can be found in each setting's documentation.

Note: Depth of field blur is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: Auto-exposure is only supported in the Forward+ rendering method, not Mobile or Compatibility.

## Tutorials

- Physical light and camera units

## Properties

float | auto_exposure_max_exposure_value | 10.0
float | auto_exposure_min_exposure_value | -8.0
float | exposure_aperture | 16.0
float | exposure_shutter_speed | 100.0
float | frustum_far | 4000.0
float | frustum_focal_length | 35.0
float | frustum_focus_distance | 10.0
float | frustum_near | 0.05

## Methods

float | get_fov() const

---

## Property Descriptions

float auto_exposure_max_exposure_value = 10.0 

- void set_auto_exposure_max_exposure_value(value: float)
- float get_auto_exposure_max_exposure_value()

The maximum luminance (in EV100) used when calculating auto exposure. When calculating scene average luminance, color values will be clamped to at least this value. This limits the auto-exposure from exposing below a certain brightness, resulting in a cut off point where the scene will remain bright.

---

float auto_exposure_min_exposure_value = -8.0 

- void set_auto_exposure_min_exposure_value(value: float)
- float get_auto_exposure_min_exposure_value()

The minimum luminance (in EV100) used when calculating auto exposure. When calculating scene average luminance, color values will be clamped to at least this value. This limits the auto-exposure from exposing above a certain brightness, resulting in a cut off point where the scene will remain dark.

---

float exposure_aperture = 16.0 

- void set_aperture(value: float)
- float get_aperture()

Size of the aperture of the camera, measured in f-stops. An f-stop is a unitless ratio between the focal length of the camera and the diameter of the aperture. A high aperture setting will result in a smaller aperture which leads to a dimmer image and sharper focus. A low aperture results in a wide aperture which lets in more light resulting in a brighter, less-focused image. Default is appropriate for outdoors at daytime (i.e. for use with a default DirectionalLight3D), for indoor lighting, a value between 2 and 4 is more appropriate.

Only available when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is enabled.

---

float exposure_shutter_speed = 100.0 

- void set_shutter_speed(value: float)
- float get_shutter_speed()

Time for shutter to open and close, evaluated as 1 / shutter_speed seconds. A higher value will allow less light (leading to a darker image), while a lower value will allow more light (leading to a brighter image).

Only available when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is enabled.

---

float frustum_far = 4000.0 

- void set_far(value: float)
- float get_far()

Override value for Camera3D.far. Used internally when calculating depth of field. When attached to a Camera3D as its Camera3D.attributes, it will override the Camera3D.far property.

---

float frustum_focal_length = 35.0 

- void set_focal_length(value: float)
- float get_focal_length()

Distance between camera lens and camera aperture, measured in millimeters. Controls field of view and depth of field. A larger focal length will result in a smaller field of view and a narrower depth of field meaning fewer objects will be in focus. A smaller focal length will result in a wider field of view and a larger depth of field meaning more objects will be in focus. When attached to a Camera3D as its Camera3D.attributes, it will override the Camera3D.fov property and the Camera3D.keep_aspect property.

---

float frustum_focus_distance = 10.0 

- void set_focus_distance(value: float)
- float get_focus_distance()

Distance from camera of object that will be in focus, measured in meters. Internally this will be clamped to be at least 1 millimeter larger than frustum_focal_length.

---

float frustum_near = 0.05 

- void set_near(value: float)
- float get_near()

Override value for Camera3D.near. Used internally when calculating depth of field. When attached to a Camera3D as its Camera3D.attributes, it will override the Camera3D.near property.

---

## Method Descriptions

float get_fov() const 

Returns the vertical field of view that corresponds to the frustum_focal_length. This value is calculated internally whenever frustum_focal_length is changed.
# CameraAttributesPractical

Inherits: CameraAttributes < Resource < RefCounted < Object

Camera settings in an easy to use format.

## Description

Controls camera-specific attributes such as auto-exposure, depth of field, and exposure override.

When used in a WorldEnvironment it provides default settings for exposure, auto-exposure, and depth of field that will be used by all cameras without their own CameraAttributes, including the editor camera. When used in a Camera3D it will override any CameraAttributes set in the WorldEnvironment. When used in VoxelGI or LightmapGI, only the exposure settings will be used.

Note: Depth of field blur is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: Auto-exposure is only supported in the Forward+ rendering method, not Mobile or Compatibility.

## Properties

float | auto_exposure_max_sensitivity | 800.0
float | auto_exposure_min_sensitivity | 0.0
float | dof_blur_amount | 0.1
float | dof_blur_far_distance | 10.0
bool | dof_blur_far_enabled | false
float | dof_blur_far_transition | 5.0
float | dof_blur_near_distance | 2.0
bool | dof_blur_near_enabled | false
float | dof_blur_near_transition | 1.0

---

## Property Descriptions

float auto_exposure_max_sensitivity = 800.0 

- void set_auto_exposure_max_sensitivity(value: float)
- float get_auto_exposure_max_sensitivity()

The maximum sensitivity (in ISO) used when calculating auto exposure. When calculating scene average luminance, color values will be clamped to at least this value. This limits the auto-exposure from exposing below a certain brightness, resulting in a cut off point where the scene will remain bright.

---

float auto_exposure_min_sensitivity = 0.0 

- void set_auto_exposure_min_sensitivity(value: float)
- float get_auto_exposure_min_sensitivity()

The minimum sensitivity (in ISO) used when calculating auto exposure. When calculating scene average luminance, color values will be clamped to at least this value. This limits the auto-exposure from exposing above a certain brightness, resulting in a cut off point where the scene will remain dark.

---

float dof_blur_amount = 0.1 

- void set_dof_blur_amount(value: float)
- float get_dof_blur_amount()

Sets the maximum amount of blur. When using physically-based blur amounts, will instead act as a multiplier. High values lead to an increased amount of blurriness, but can be much more expensive to calculate. It is best to keep this as low as possible for a given art style.

---

float dof_blur_far_distance = 10.0 

- void set_dof_blur_far_distance(value: float)
- float get_dof_blur_far_distance()

Objects further from the Camera3D by this amount will be blurred by the depth of field effect. Measured in meters.

---

bool dof_blur_far_enabled = false 

- void set_dof_blur_far_enabled(value: bool)
- bool is_dof_blur_far_enabled()

Enables depth of field blur for objects further than dof_blur_far_distance. Strength of blur is controlled by dof_blur_amount and modulated by dof_blur_far_transition.

Note: Depth of field blur is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: Depth of field blur is not supported on viewports that have a transparent background (where Viewport.transparent_bg is true).

---

float dof_blur_far_transition = 5.0 

- void set_dof_blur_far_transition(value: float)
- float get_dof_blur_far_transition()

When positive, distance over which (starting from dof_blur_far_distance) blur effect will scale from 0 to dof_blur_amount. When negative, uses physically-based scaling so depth of field effect will scale from 0 at dof_blur_far_distance and will increase in a physically accurate way as objects get further from the Camera3D.

---

float dof_blur_near_distance = 2.0 

- void set_dof_blur_near_distance(value: float)
- float get_dof_blur_near_distance()

Objects closer from the Camera3D by this amount will be blurred by the depth of field effect. Measured in meters.

---

bool dof_blur_near_enabled = false 

- void set_dof_blur_near_enabled(value: bool)
- bool is_dof_blur_near_enabled()

Enables depth of field blur for objects closer than dof_blur_near_distance. Strength of blur is controlled by dof_blur_amount and modulated by dof_blur_near_transition.

Note: Depth of field blur is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: Depth of field blur is not supported on viewports that have a transparent background (where Viewport.transparent_bg is true).

---

float dof_blur_near_transition = 1.0 

- void set_dof_blur_near_transition(value: float)
- float get_dof_blur_near_transition()

When positive, distance over which blur effect will scale from 0 to dof_blur_amount, ending at dof_blur_near_distance. When negative, uses physically-based scaling so depth of field effect will scale from 0 at dof_blur_near_distance and will increase in a physically accurate way as objects get closer to the Camera3D.
# CameraTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Texture provided by a CameraFeed.

## Description

This texture gives access to the camera texture provided by a CameraFeed.

Note: Many cameras supply YCbCr images which need to be converted in a shader.

## Properties

int | camera_feed_id | 0
bool | camera_is_active | false
bool | resource_local_to_scene | false (overrides Resource)
FeedImage | which_feed | 0

---

## Property Descriptions

int camera_feed_id = 0 

- void set_camera_feed_id(value: int)
- int get_camera_feed_id()

The ID of the CameraFeed for which we want to display the image.

---

bool camera_is_active = false 

- void set_camera_active(value: bool)
- bool get_camera_active()

Convenience property that gives access to the active property of the CameraFeed.

---

FeedImage which_feed = 0 

- void set_which_feed(value: FeedImage)
- FeedImage get_which_feed()

Which image within the CameraFeed we want access to, important if the camera image is split in a Y and CbCr component.
# CanvasItemMaterial

Inherits: Material < Resource < RefCounted < Object

A material for CanvasItems.

## Description

CanvasItemMaterials provide a means of modifying the textures associated with a CanvasItem. They specialize in describing blend and lighting behaviors for textures. Use a ShaderMaterial to more fully customize a material's interactions with a CanvasItem.

## Properties

BlendMode | blend_mode | 0
LightMode | light_mode | 0
int | particles_anim_h_frames |
bool | particles_anim_loop |
int | particles_anim_v_frames |
bool | particles_animation | false

---

## Enumerations

enum BlendMode
BlendMode BLEND_MODE_MIX = 0

Mix blending mode. Colors are assumed to be independent of the alpha (opacity) value.

BlendMode BLEND_MODE_ADD = 1

Additive blending mode.

BlendMode BLEND_MODE_SUB = 2

Subtractive blending mode.

BlendMode BLEND_MODE_MUL = 3

Multiplicative blending mode.

BlendMode BLEND_MODE_PREMULT_ALPHA = 4

Mix blending mode. Colors are assumed to be premultiplied by the alpha (opacity) value.

---

enum LightMode
LightMode LIGHT_MODE_NORMAL = 0

Render the material using both light and non-light sensitive material properties.

LightMode LIGHT_MODE_UNSHADED = 1

Render the material as if there were no light.

LightMode LIGHT_MODE_LIGHT_ONLY = 2

Render the material as if there were only light.

---

## Property Descriptions

BlendMode blend_mode = 0 

- void set_blend_mode(value: BlendMode)
- BlendMode get_blend_mode()

The manner in which a material's rendering is applied to underlying textures.

---

LightMode light_mode = 0 

- void set_light_mode(value: LightMode)
- LightMode get_light_mode()

The manner in which material reacts to lighting.

---

int particles_anim_h_frames 

- void set_particles_anim_h_frames(value: int)
- int get_particles_anim_h_frames()

The number of columns in the spritesheet assigned as Texture2D for a GPUParticles2D or CPUParticles2D.

Note: This property is only used and visible in the editor if particles_animation is true.

---

bool particles_anim_loop 

- void set_particles_anim_loop(value: bool)
- bool get_particles_anim_loop()

If true, the particles animation will loop.

Note: This property is only used and visible in the editor if particles_animation is true.

---

int particles_anim_v_frames 

- void set_particles_anim_v_frames(value: int)
- int get_particles_anim_v_frames()

The number of rows in the spritesheet assigned as Texture2D for a GPUParticles2D or CPUParticles2D.

Note: This property is only used and visible in the editor if particles_animation is true.

---

bool particles_animation = false 

- void set_particles_animation(value: bool)
- bool get_particles_animation()

If true, enable spritesheet-based animation features when assigned to GPUParticles2D and CPUParticles2D nodes. The ParticleProcessMaterial.anim_speed_max or CPUParticles2D.anim_speed_max should also be set to a positive value for the animation to play.

This property (and other particles_anim_* properties that depend on it) has no effect on other types of nodes.
# CanvasTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Texture with optional normal and specular maps for use in 2D rendering.

## Description

CanvasTexture is an alternative to ImageTexture for 2D rendering. It allows using normal maps and specular maps in any node that inherits from CanvasItem. CanvasTexture also allows overriding the texture's filter and repeat mode independently of the node's properties (or the project settings).

Note: CanvasTexture cannot be used in 3D. It will not display correctly when applied to any VisualInstance3D, such as Sprite3D or Decal. For physically-based materials in 3D, use BaseMaterial3D instead.

## Tutorials

- 2D Lights and Shadows

## Properties

Texture2D | diffuse_texture |
Texture2D | normal_texture |
bool | resource_local_to_scene | false (overrides Resource)
Color | specular_color | Color(1, 1, 1, 1)
float | specular_shininess | 1.0
Texture2D | specular_texture |
TextureFilter | texture_filter | 0
TextureRepeat | texture_repeat | 0

---

## Property Descriptions

Texture2D diffuse_texture 

- void set_diffuse_texture(value: Texture2D)
- Texture2D get_diffuse_texture()

The diffuse (color) texture to use. This is the main texture you want to set in most cases.

---

Texture2D normal_texture 

- void set_normal_texture(value: Texture2D)
- Texture2D get_normal_texture()

The normal map texture to use. Only has a visible effect if Light2Ds are affecting this CanvasTexture.

Note: Godot expects the normal map to use X+, Y+, and Z+ coordinates. See this page [http://wiki.polycount.com/wiki/Normal_Map_Technical_Details#Common_Swizzle_Coordinates] for a comparison of normal map coordinates expected by popular engines.

---

Color specular_color = Color(1, 1, 1, 1) 

- void set_specular_color(value: Color)
- Color get_specular_color()

The multiplier for specular reflection colors. The Light2D's color is also taken into account when determining the reflection color. Only has a visible effect if Light2Ds are affecting this CanvasTexture.

---

float specular_shininess = 1.0 

- void set_specular_shininess(value: float)
- float get_specular_shininess()

The specular exponent for Light2D specular reflections. Higher values result in a more glossy/"wet" look, with reflections becoming more localized and less visible overall. The default value of 1.0 disables specular reflections entirely. Only has a visible effect if Light2Ds are affecting this CanvasTexture.

---

Texture2D specular_texture 

- void set_specular_texture(value: Texture2D)
- Texture2D get_specular_texture()

The specular map to use for Light2D specular reflections. This should be a grayscale or colored texture, with brighter areas resulting in a higher specular_shininess value. Using a colored specular_texture allows controlling specular shininess on a per-channel basis. Only has a visible effect if Light2Ds are affecting this CanvasTexture.

---

TextureFilter texture_filter = 0 

- void set_texture_filter(value: TextureFilter)
- TextureFilter get_texture_filter()

The texture filtering mode to use when drawing this CanvasTexture.

---

TextureRepeat texture_repeat = 0 

- void set_texture_repeat(value: TextureRepeat)
- TextureRepeat get_texture_repeat()

The texture repeat mode to use when drawing this CanvasTexture.
# CapsuleMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Class representing a capsule-shaped PrimitiveMesh.

## Description

Class representing a capsule-shaped PrimitiveMesh.

## Properties

float | height | 2.0
int | radial_segments | 64
float | radius | 0.5
int | rings | 8

---

## Property Descriptions

float height = 2.0 

- void set_height(value: float)
- float get_height()

Total height of the capsule mesh (including the hemispherical ends).

Note: The height of a capsule must be at least twice its radius. Otherwise, the capsule becomes a circle. If the height is less than twice the radius, the properties adjust to a valid value.

---

int radial_segments = 64 

- void set_radial_segments(value: int)
- int get_radial_segments()

Number of radial segments on the capsule mesh.

---

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

Radius of the capsule mesh.

Note: The radius of a capsule cannot be greater than half of its height. Otherwise, the capsule becomes a circle. If the radius is greater than half of the height, the properties adjust to a valid value.

---

int rings = 8 

- void set_rings(value: int)
- int get_rings()

Number of rings along the height of the capsule.
# CapsuleShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D capsule shape used for physics collision.

## Description

A 2D capsule shape, intended for use in physics. Usually used to provide a shape for a CollisionShape2D.

Performance: CapsuleShape2D is fast to check collisions against, but it is slower than RectangleShape2D and CircleShape2D.

## Properties

float | height | 30.0
float | mid_height |
float | radius | 10.0

---

## Property Descriptions

float height = 30.0 

- void set_height(value: float)
- float get_height()

The capsule's full height, including the semicircles.

Note: The height of a capsule must be at least twice its radius. Otherwise, the capsule becomes a circle. If the height is less than twice the radius, the properties adjust to a valid value.

---

float mid_height 

- void set_mid_height(value: float)
- float get_mid_height()

The capsule's height, excluding the semicircles. This is the height of the central rectangular part in the middle of the capsule, and is the distance between the centers of the two semicircles. This is a wrapper for height.

---

float radius = 10.0 

- void set_radius(value: float)
- float get_radius()

The capsule's radius.

Note: The radius of a capsule cannot be greater than half of its height. Otherwise, the capsule becomes a circle. If the radius is greater than half of the height, the properties adjust to a valid value.
# CapsuleShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D capsule shape used for physics collision.

## Description

A 3D capsule shape, intended for use in physics. Usually used to provide a shape for a CollisionShape3D.

Performance: CapsuleShape3D is fast to check collisions against. It is faster than CylinderShape3D, but slower than SphereShape3D and BoxShape3D.

## Tutorials

- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]

## Properties

float | height | 2.0
float | mid_height |
float | radius | 0.5

---

## Property Descriptions

float height = 2.0 

- void set_height(value: float)
- float get_height()

The capsule's full height, including the hemispheres.

Note: The height of a capsule must be at least twice its radius. Otherwise, the capsule becomes a sphere. If the height is less than twice the radius, the properties adjust to a valid value.

---

float mid_height 

- void set_mid_height(value: float)
- float get_mid_height()

The capsule's height, excluding the hemispheres. This is the height of the central cylindrical part in the middle of the capsule, and is the distance between the centers of the two hemispheres. This is a wrapper for height.

---

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

The capsule's radius.

Note: The radius of a capsule cannot be greater than half of its height. Otherwise, the capsule becomes a sphere. If the radius is greater than half of the height, the properties adjust to a valid value.
# CircleShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D circle shape used for physics collision.

## Description

A 2D circle shape, intended for use in physics. Usually used to provide a shape for a CollisionShape2D.

Performance: CircleShape2D is fast to check collisions against. It is faster than RectangleShape2D and CapsuleShape2D.

## Properties

float | radius | 10.0

---

## Property Descriptions

float radius = 10.0 

- void set_radius(value: float)
- float get_radius()

The circle's radius.
# CodeHighlighter

Inherits: SyntaxHighlighter < Resource < RefCounted < Object

A syntax highlighter intended for code.

## Description

By adjusting various properties of this resource, you can change the colors of strings, comments, numbers, and other text patterns inside a TextEdit control.

## Properties

Dictionary | color_regions | {}
Color | function_color | Color(0, 0, 0, 1)
Dictionary | keyword_colors | {}
Dictionary | member_keyword_colors | {}
Color | member_variable_color | Color(0, 0, 0, 1)
Color | number_color | Color(0, 0, 0, 1)
Color | symbol_color | Color(0, 0, 0, 1)

## Methods

void | add_color_region(start_key: String, end_key: String, color: Color, line_only: bool = false)
void | add_keyword_color(keyword: String, color: Color)
void | add_member_keyword_color(member_keyword: String, color: Color)
void | clear_color_regions()
void | clear_keyword_colors()
void | clear_member_keyword_colors()
Color | get_keyword_color(keyword: String) const
Color | get_member_keyword_color(member_keyword: String) const
bool | has_color_region(start_key: String) const
bool | has_keyword_color(keyword: String) const
bool | has_member_keyword_color(member_keyword: String) const
void | remove_color_region(start_key: String)
void | remove_keyword_color(keyword: String)
void | remove_member_keyword_color(member_keyword: String)

---

## Property Descriptions

Dictionary color_regions = {} 

- void set_color_regions(value: Dictionary)
- Dictionary get_color_regions()

Sets the color regions. All existing regions will be removed. The Dictionary key is the region start and end key, separated by a space. The value is the region color.

---

Color function_color = Color(0, 0, 0, 1) 

- void set_function_color(value: Color)
- Color get_function_color()

Sets color for functions. A function is a non-keyword string followed by a '('.

---

Dictionary keyword_colors = {} 

- void set_keyword_colors(value: Dictionary)
- Dictionary get_keyword_colors()

Sets the keyword colors. All existing keywords will be removed. The Dictionary key is the keyword. The value is the keyword color.

---

Dictionary member_keyword_colors = {} 

- void set_member_keyword_colors(value: Dictionary)
- Dictionary get_member_keyword_colors()

Sets the member keyword colors. All existing member keyword will be removed. The Dictionary key is the member keyword. The value is the member keyword color.

---

Color member_variable_color = Color(0, 0, 0, 1) 

- void set_member_variable_color(value: Color)
- Color get_member_variable_color()

Sets color for member variables. A member variable is non-keyword, non-function string proceeded with a '.'.

---

Color number_color = Color(0, 0, 0, 1) 

- void set_number_color(value: Color)
- Color get_number_color()

Sets the color for numbers.

---

Color symbol_color = Color(0, 0, 0, 1) 

- void set_symbol_color(value: Color)
- Color get_symbol_color()

Sets the color for symbols.

---

## Method Descriptions

void add_color_region(start_key: String, end_key: String, color: Color, line_only: bool = false) 

Adds a color region (such as for comments or strings) from start_key to end_key. Both keys should be symbols, and start_key must not be shared with other delimiters.

If line_only is true or end_key is an empty String, the region does not carry over to the next line.

---

void add_keyword_color(keyword: String, color: Color) 

Sets the color for a keyword.

The keyword cannot contain any symbols except '_'.

---

void add_member_keyword_color(member_keyword: String, color: Color) 

Sets the color for a member keyword.

The member keyword cannot contain any symbols except '_'.

It will not be highlighted if preceded by a '.'.

---

void clear_color_regions() 

Removes all color regions.

---

void clear_keyword_colors() 

Removes all keywords.

---

void clear_member_keyword_colors() 

Removes all member keywords.

---

Color get_keyword_color(keyword: String) const 

Returns the color for a keyword.

---

Color get_member_keyword_color(member_keyword: String) const 

Returns the color for a member keyword.

---

bool has_color_region(start_key: String) const 

Returns true if the start key exists, else false.

---

bool has_keyword_color(keyword: String) const 

Returns true if the keyword exists, else false.

---

bool has_member_keyword_color(member_keyword: String) const 

Returns true if the member keyword exists, else false.

---

void remove_color_region(start_key: String) 

Removes the color region that uses that start key.

---

void remove_keyword_color(keyword: String) 

Removes the keyword.

---

void remove_member_keyword_color(member_keyword: String) 

Removes the member keyword.
# ColorPalette

Inherits: Resource < RefCounted < Object

A resource class for managing a palette of colors, which can be loaded and saved using ColorPicker.

## Description

The ColorPalette resource is designed to store and manage a collection of colors. This resource is useful in scenarios where a predefined set of colors is required, such as for creating themes, designing user interfaces, or managing game assets. The built-in ColorPicker control can also make use of ColorPalette without additional code.

## Properties

PackedColorArray | colors | PackedColorArray()

---

## Property Descriptions

PackedColorArray colors = PackedColorArray() 

- void set_colors(value: PackedColorArray)
- PackedColorArray get_colors()

A PackedColorArray containing the colors in the palette.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedColorArray for more details.
# Compositor

Experimental: More customization of the rendering pipeline will be added in the future.

Inherits: Resource < RefCounted < Object

Stores attributes used to customize how a Viewport is rendered.

## Description

The compositor resource stores attributes used to customize how a Viewport is rendered.

## Tutorials

- The Compositor

## Properties

Array[CompositorEffect] | compositor_effects | []

---

## Property Descriptions

Array[CompositorEffect] compositor_effects = [] 

- void set_compositor_effects(value: Array[CompositorEffect])
- Array[CompositorEffect] get_compositor_effects()

The custom CompositorEffects that are applied during rendering of viewports using this compositor.
# CompositorEffect

Experimental: The implementation may change as more of the rendering internals are exposed over time.

Inherits: Resource < RefCounted < Object

This resource allows for creating a custom rendering effect.

## Description

This resource defines a custom rendering effect that can be applied to Viewports through the viewports' Environment. You can implement a callback that is called during rendering at a given stage of the rendering pipeline and allows you to insert additional passes. Note that this callback happens on the rendering thread. CompositorEffect is an abstract base class and must be extended to implement specific rendering logic.

## Tutorials

- The Compositor

## Properties

bool | access_resolved_color
bool | access_resolved_depth
EffectCallbackType | effect_callback_type
bool | enabled
bool | needs_motion_vectors
bool | needs_normal_roughness
bool | needs_separate_specular

## Methods

void | _render_callback(effect_callback_type: int, render_data: RenderData) virtual

---

## Enumerations

enum EffectCallbackType
EffectCallbackType EFFECT_CALLBACK_TYPE_PRE_OPAQUE = 0

The callback is called before our opaque rendering pass, but after depth prepass (if applicable).

EffectCallbackType EFFECT_CALLBACK_TYPE_POST_OPAQUE = 1

The callback is called after our opaque rendering pass, but before our sky is rendered.

EffectCallbackType EFFECT_CALLBACK_TYPE_POST_SKY = 2

The callback is called after our sky is rendered, but before our back buffers are created (and if enabled, before subsurface scattering and/or screen space reflections).

EffectCallbackType EFFECT_CALLBACK_TYPE_PRE_TRANSPARENT = 3

The callback is called before our transparent rendering pass, but after our sky is rendered and we've created our back buffers.

EffectCallbackType EFFECT_CALLBACK_TYPE_POST_TRANSPARENT = 4

The callback is called after our transparent rendering pass, but before any built-in post-processing effects and output to our render target.

EffectCallbackType EFFECT_CALLBACK_TYPE_MAX = 5

Represents the size of the EffectCallbackType enum.

---

## Property Descriptions

bool access_resolved_color 

- void set_access_resolved_color(value: bool)
- bool get_access_resolved_color()

If true and MSAA is enabled, this will trigger a color buffer resolve before the effect is run.

Note: In _render_callback(), to access the resolved buffer use:

```gdscript
var render_scene_buffers = render_data.get_render_scene_buffers()
var color_buffer = render_scene_buffers.get_texture("render_buffers", "color")
```

---

bool access_resolved_depth 

- void set_access_resolved_depth(value: bool)
- bool get_access_resolved_depth()

If true and MSAA is enabled, this will trigger a depth buffer resolve before the effect is run.

Note: In _render_callback(), to access the resolved buffer use:

```gdscript
var render_scene_buffers = render_data.get_render_scene_buffers()
var depth_buffer = render_scene_buffers.get_texture("render_buffers", "depth")
```

---

EffectCallbackType effect_callback_type 

- void set_effect_callback_type(value: EffectCallbackType)
- EffectCallbackType get_effect_callback_type()

The type of effect that is implemented, determines at what stage of rendering the callback is called.

---

bool enabled 

- void set_enabled(value: bool)
- bool get_enabled()

If true this rendering effect is applied to any viewport it is added to.

---

bool needs_motion_vectors 

- void set_needs_motion_vectors(value: bool)
- bool get_needs_motion_vectors()

If true this triggers motion vectors being calculated during the opaque render state.

Note: In _render_callback(), to access the motion vector buffer use:

```gdscript
var render_scene_buffers = render_data.get_render_scene_buffers()
var motion_buffer = render_scene_buffers.get_velocity_texture()
```

---

bool needs_normal_roughness 

- void set_needs_normal_roughness(value: bool)
- bool get_needs_normal_roughness()

If true this triggers normal and roughness data to be output during our depth pre-pass, only applicable for the Forward+ renderer.

Note: In _render_callback(), to access the roughness buffer use:

```gdscript
var render_scene_buffers = render_data.get_render_scene_buffers()
var roughness_buffer = render_scene_buffers.get_texture("forward_clustered", "normal_roughness")
```

The raw normal and roughness buffer is stored in an optimized format, different than the one available in Spatial shaders. When sampling the buffer, a conversion function must be applied. Use this function, copied from here [https://github.com/godotengine/godot/blob/da5f39889f155658cef7f7ec3cc1abb94e17d815/servers/rendering/renderer_rd/shaders/forward_clustered/scene_forward_clustered_inc.glsl#L334-L341]:

```gdscript
vec4 normal_roughness_compatibility(vec4 p_normal_roughness) {
    float roughness = p_normal_roughness.w;
    if (roughness > 0.5) {
        roughness = 1.0 - roughness;
    }
    roughness /= (127.0 / 255.0);
    return vec4(normalize(p_normal_roughness.xyz * 2.0 - 1.0) * 0.5 + 0.5, roughness);
}
```

---

bool needs_separate_specular 

- void set_needs_separate_specular(value: bool)
- bool get_needs_separate_specular()

If true this triggers specular data being rendered to a separate buffer and combined after effects have been applied, only applicable for the Forward+ renderer.

---

## Method Descriptions

void _render_callback(effect_callback_type: int, render_data: RenderData) virtual 

Implement this function with your custom rendering code. effect_callback_type should always match the effect callback type you've specified in effect_callback_type. render_data provides access to the rendering state, it is only valid during rendering and should not be stored.
# CompressedCubemap

Inherits: CompressedTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

An optionally compressed Cubemap.

## Description

A cubemap that is loaded from a .ccube file. This file format is internal to Godot; it is created by importing other image formats with the import system. CompressedCubemap can use one of 4 compression methods:

- Lossless (WebP or PNG, uncompressed on the GPU)
- Lossy (WebP, uncompressed on the GPU)
- VRAM Compressed (compressed on the GPU)
- VRAM Uncompressed (uncompressed on the GPU)
- Basis Universal (compressed on the GPU. Lower file sizes than VRAM Compressed, but slower to compress and lower quality than VRAM Compressed)

Only VRAM Compressed actually reduces the memory usage on the GPU. The Lossless and Lossy compression methods will reduce the required storage on disk, but they will not reduce memory usage on the GPU as the texture is sent to the GPU uncompressed.

Using VRAM Compressed also improves loading times, as VRAM-compressed textures are faster to load compared to textures using lossless or lossy compression. VRAM compression can exhibit noticeable artifacts and is intended to be used for 3D rendering, not 2D.

See Cubemap for a general description of cubemaps.
# CompressedCubemapArray

Inherits: CompressedTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

An optionally compressed CubemapArray.

## Description

A cubemap array that is loaded from a .ccubearray file. This file format is internal to Godot; it is created by importing other image formats with the import system. CompressedCubemapArray can use one of 4 compression methods:

- Lossless (WebP or PNG, uncompressed on the GPU)
- Lossy (WebP, uncompressed on the GPU)
- VRAM Compressed (compressed on the GPU)
- VRAM Uncompressed (uncompressed on the GPU)
- Basis Universal (compressed on the GPU. Lower file sizes than VRAM Compressed, but slower to compress and lower quality than VRAM Compressed)

Only VRAM Compressed actually reduces the memory usage on the GPU. The Lossless and Lossy compression methods will reduce the required storage on disk, but they will not reduce memory usage on the GPU as the texture is sent to the GPU uncompressed.

Using VRAM Compressed also improves loading times, as VRAM-compressed textures are faster to load compared to textures using lossless or lossy compression. VRAM compression can exhibit noticeable artifacts and is intended to be used for 3D rendering, not 2D.

See CubemapArray for a general description of cubemap arrays.
# CompressedTexture2D

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Texture with 2 dimensions, optionally compressed.

## Description

A texture that is loaded from a .ctex file. This file format is internal to Godot; it is created by importing other image formats with the import system. CompressedTexture2D can use one of 4 compression methods (including a lack of any compression):

- Lossless (WebP or PNG, uncompressed on the GPU)
- Lossy (WebP, uncompressed on the GPU)
- VRAM Compressed (compressed on the GPU)
- VRAM Uncompressed (uncompressed on the GPU)
- Basis Universal (compressed on the GPU. Lower file sizes than VRAM Compressed, but slower to compress and lower quality than VRAM Compressed)

Only VRAM Compressed actually reduces the memory usage on the GPU. The Lossless and Lossy compression methods will reduce the required storage on disk, but they will not reduce memory usage on the GPU as the texture is sent to the GPU uncompressed.

Using VRAM Compressed also improves loading times, as VRAM-compressed textures are faster to load compared to textures using lossless or lossy compression. VRAM compression can exhibit noticeable artifacts and is intended to be used for 3D rendering, not 2D.

## Properties

String | load_path | ""
bool | resource_local_to_scene | false (overrides Resource)

## Methods

Error | load(path: String)

---

## Property Descriptions

String load_path = "" 

- Error load(path: String)
- String get_load_path()

The CompressedTexture2D's file path to a .ctex file.

---

## Method Descriptions

Error load(path: String) 

Loads the texture from the specified path.
# CompressedTexture2DArray

Inherits: CompressedTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

Array of 2-dimensional textures, optionally compressed.

## Description

A texture array that is loaded from a .ctexarray file. This file format is internal to Godot; it is created by importing other image formats with the import system. CompressedTexture2DArray can use one of 4 compression methods:

- Lossless (WebP or PNG, uncompressed on the GPU)
- Lossy (WebP, uncompressed on the GPU)
- VRAM Compressed (compressed on the GPU)
- VRAM Uncompressed (uncompressed on the GPU)
- Basis Universal (compressed on the GPU. Lower file sizes than VRAM Compressed, but slower to compress and lower quality than VRAM Compressed)

Only VRAM Compressed actually reduces the memory usage on the GPU. The Lossless and Lossy compression methods will reduce the required storage on disk, but they will not reduce memory usage on the GPU as the texture is sent to the GPU uncompressed.

Using VRAM Compressed also improves loading times, as VRAM-compressed textures are faster to load compared to textures using lossless or lossy compression. VRAM compression can exhibit noticeable artifacts and is intended to be used for 3D rendering, not 2D.

See Texture2DArray for a general description of texture arrays.
# CompressedTexture3D

Inherits: Texture3D < Texture < Resource < RefCounted < Object

Texture with 3 dimensions, optionally compressed.

## Description

CompressedTexture3D is the VRAM-compressed counterpart of ImageTexture3D. The file extension for CompressedTexture3D files is .ctex3d. This file format is internal to Godot; it is created by importing other image formats with the import system.

CompressedTexture3D uses VRAM compression, which allows to reduce memory usage on the GPU when rendering the texture. This also improves loading times, as VRAM-compressed textures are faster to load compared to textures using lossless compression. VRAM compression can exhibit noticeable artifacts and is intended to be used for 3D rendering, not 2D.

See Texture3D for a general description of 3D textures.

## Properties

String | load_path | ""

## Methods

Error | load(path: String)

---

## Property Descriptions

String load_path = "" 

- Error load(path: String)
- String get_load_path()

The CompressedTexture3D's file path to a .ctex3d file.

---

## Method Descriptions

Error load(path: String) 

Loads the texture from the specified path.
# CompressedTextureLayered

Inherits: TextureLayered < Texture < Resource < RefCounted < Object

Inherited By: CompressedCubemap, CompressedCubemapArray, CompressedTexture2DArray

Base class for texture arrays that can optionally be compressed.

## Description

Base class for CompressedTexture2DArray and CompressedTexture3D. Cannot be used directly, but contains all the functions necessary for accessing the derived resource types. See also TextureLayered.

## Properties

String | load_path | ""

## Methods

Error | load(path: String)

---

## Property Descriptions

String load_path = "" 

- Error load(path: String)
- String get_load_path()

The path the texture should be loaded from.

---

## Method Descriptions

Error load(path: String) 

Loads the texture at path.
# ConcavePolygonShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D polyline shape used for physics collision.

## Description

A 2D polyline shape, intended for use in physics. Used internally in CollisionPolygon2D when it's in CollisionPolygon2D.BUILD_SEGMENTS mode.

Being just a collection of interconnected line segments, ConcavePolygonShape2D is the most freely configurable single 2D shape. It can be used to form polygons of any nature, or even shapes that don't enclose an area. However, ConcavePolygonShape2D is hollow even if the interconnected line segments do enclose an area, which often makes it unsuitable for physics or detection.

Note: When used for collision, ConcavePolygonShape2D is intended to work with static CollisionShape2D nodes like StaticBody2D and will likely not behave well for CharacterBody2Ds or RigidBody2Ds in a mode other than Static.

Warning: Physics bodies that are small have a chance to clip through this shape when moving fast. This happens because on one frame, the physics body may be on the "outside" of the shape, and on the next frame it may be "inside" it. ConcavePolygonShape2D is hollow, so it won't detect a collision.

Performance: Due to its complexity, ConcavePolygonShape2D is the slowest 2D collision shape to check collisions against. Its use should generally be limited to level geometry. If the polyline is closed, CollisionPolygon2D's CollisionPolygon2D.BUILD_SOLIDS mode can be used, which decomposes the polygon into convex ones; see ConvexPolygonShape2D's documentation for instructions.

## Properties

PackedVector2Array | segments | PackedVector2Array()

---

## Property Descriptions

PackedVector2Array segments = PackedVector2Array() 

- void set_segments(value: PackedVector2Array)
- PackedVector2Array get_segments()

The array of points that make up the ConcavePolygonShape2D's line segments. The array (of length divisible by two) is naturally divided into pairs (one pair for each segment); each pair consists of the starting point of a segment and the endpoint of a segment.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.
# ConcavePolygonShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D trimesh shape used for physics collision.

## Description

A 3D trimesh shape, intended for use in physics. Usually used to provide a shape for a CollisionShape3D.

Being just a collection of interconnected triangles, ConcavePolygonShape3D is the most freely configurable single 3D shape. It can be used to form polyhedra of any nature, or even shapes that don't enclose a volume. However, ConcavePolygonShape3D is hollow even if the interconnected triangles do enclose a volume, which often makes it unsuitable for physics or detection.

Note: When used for collision, ConcavePolygonShape3D is intended to work with static CollisionShape3D nodes like StaticBody3D and will likely not behave well for CharacterBody3Ds or RigidBody3Ds in a mode other than Static.

Warning: Physics bodies that are small have a chance to clip through this shape when moving fast. This happens because on one frame, the physics body may be on the "outside" of the shape, and on the next frame it may be "inside" it. ConcavePolygonShape3D is hollow, so it won't detect a collision.

Performance: Due to its complexity, ConcavePolygonShape3D is the slowest 3D collision shape to check collisions against. Its use should generally be limited to level geometry. For convex geometry, ConvexPolygonShape3D should be used. For dynamic physics bodies that need concave collision, several ConvexPolygonShape3Ds can be used to represent its collision by using convex decomposition; see ConvexPolygonShape3D's documentation for instructions.

## Tutorials

- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]

## Properties

bool | backface_collision | false

## Methods

PackedVector3Array | get_faces() const
void | set_faces(faces: PackedVector3Array)

---

## Property Descriptions

bool backface_collision = false 

- void set_backface_collision_enabled(value: bool)
- bool is_backface_collision_enabled()

If set to true, collisions occur on both sides of the concave shape faces. Otherwise they occur only along the face normals.

---

## Method Descriptions

PackedVector3Array get_faces() const 

Returns the faces of the trimesh shape as an array of vertices. The array (of length divisible by three) is naturally divided into triples; each triple of vertices defines a triangle.

---

void set_faces(faces: PackedVector3Array) 

Sets the faces of the trimesh shape from an array of vertices. The faces array should be composed of triples such that each triple of vertices defines a triangle.
# ConvexPolygonShape2D

Inherits: Shape2D < Resource < RefCounted < Object

A 2D convex polygon shape used for physics collision.

## Description

A 2D convex polygon shape, intended for use in physics. Used internally in CollisionPolygon2D when it's in CollisionPolygon2D.BUILD_SOLIDS mode.

ConvexPolygonShape2D is solid, which means it detects collisions from objects that are fully inside it, unlike ConcavePolygonShape2D which is hollow. This makes it more suitable for both detection and physics.

Convex decomposition: A concave polygon can be split up into several convex polygons. This allows dynamic physics bodies to have complex concave collisions (at a performance cost) and can be achieved by using several ConvexPolygonShape2D nodes or by using the CollisionPolygon2D node in CollisionPolygon2D.BUILD_SOLIDS mode. To generate a collision polygon from a sprite, select the Sprite2D node, go to the Sprite2D menu that appears above the viewport, and choose Create Polygon2D Sibling.

Performance: ConvexPolygonShape2D is faster to check collisions against compared to ConcavePolygonShape2D, but it is slower than primitive collision shapes such as CircleShape2D and RectangleShape2D. Its use should generally be limited to medium-sized objects that cannot have their collision accurately represented by primitive shapes.

## Properties

PackedVector2Array | points | PackedVector2Array()

## Methods

void | set_point_cloud(point_cloud: PackedVector2Array)

---

## Property Descriptions

PackedVector2Array points = PackedVector2Array() 

- void set_points(value: PackedVector2Array)
- PackedVector2Array get_points()

The polygon's list of vertices that form a convex hull. Can be in either clockwise or counterclockwise order.

Warning: Only set this property to a list of points that actually form a convex hull. Use set_point_cloud() to generate the convex hull of an arbitrary set of points.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

## Method Descriptions

void set_point_cloud(point_cloud: PackedVector2Array) 

Based on the set of points provided, this assigns the points property using the convex hull algorithm, removing all unneeded points. See Geometry2D.convex_hull() for details.
# ConvexPolygonShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D convex polyhedron shape used for physics collision.

## Description

A 3D convex polyhedron shape, intended for use in physics. Usually used to provide a shape for a CollisionShape3D.

ConvexPolygonShape3D is solid, which means it detects collisions from objects that are fully inside it, unlike ConcavePolygonShape3D which is hollow. This makes it more suitable for both detection and physics.

Convex decomposition: A concave polyhedron can be split up into several convex polyhedra. This allows dynamic physics bodies to have complex concave collisions (at a performance cost) and can be achieved by using several ConvexPolygonShape3D nodes. To generate a convex decomposition from a mesh, select the MeshInstance3D node, go to the Mesh menu that appears above the viewport, and choose Create Multiple Convex Collision Siblings. Alternatively, MeshInstance3D.create_multiple_convex_collisions() can be called in a script to perform this decomposition at run-time.

Performance: ConvexPolygonShape3D is faster to check collisions against compared to ConcavePolygonShape3D, but it is slower than primitive collision shapes such as SphereShape3D and BoxShape3D. Its use should generally be limited to medium-sized objects that cannot have their collision accurately represented by primitive shapes.

## Tutorials

- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]

## Properties

PackedVector3Array | points | PackedVector3Array()

---

## Property Descriptions

PackedVector3Array points = PackedVector3Array() 

- void set_points(value: PackedVector3Array)
- PackedVector3Array get_points()

The list of 3D points forming the convex polygon shape.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector3Array for more details.
# CryptoKey

Inherits: Resource < RefCounted < Object

A cryptographic key (RSA or elliptic-curve).

## Description

The CryptoKey class represents a cryptographic key. Keys can be loaded and saved like any other Resource.

They can be used to generate a self-signed X509Certificate via Crypto.generate_self_signed_certificate() and as private key in StreamPeerTLS.accept_stream() along with the appropriate certificate.

## Tutorials

- SSL certificates

## Methods

bool | is_public_only() const
Error | load(path: String, public_only: bool = false)
Error | load_from_string(string_key: String, public_only: bool = false)
Error | save(path: String, public_only: bool = false)
String | save_to_string(public_only: bool = false)

---

## Method Descriptions

bool is_public_only() const 

Returns true if this CryptoKey only has the public part, and not the private one.

---

Error load(path: String, public_only: bool = false) 

Loads a key from path. If public_only is true, only the public key will be loaded.

Note: path should be a "*.pub" file if public_only is true, a "*.key" file otherwise.

---

Error load_from_string(string_key: String, public_only: bool = false) 

Loads a key from the given string_key. If public_only is true, only the public key will be loaded.

---

Error save(path: String, public_only: bool = false) 

Saves a key to the given path. If public_only is true, only the public key will be saved.

Note: path should be a "*.pub" file if public_only is true, a "*.key" file otherwise.

---

String save_to_string(public_only: bool = false) 

Returns a string containing the key in PEM format. If public_only is true, only the public key will be included.
# CSharpScript

Inherits: Script < Resource < RefCounted < Object

A script implemented in the C# programming language, saved with the .cs extension (Mono-enabled builds only).

## Description

This class represents a C# script. It is the C# equivalent of the GDScript class and is only available in Mono-enabled Godot builds.

## Tutorials

- C# documentation index

## Methods

Variant | new(...) vararg

---

## Method Descriptions

Variant new(...) vararg 

Returns a new instance of the script.
# Cubemap

Inherits: ImageTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

Six square textures representing the faces of a cube. Commonly used as a skybox.

## Description

A cubemap is made of 6 textures organized in layers. They are typically used for faking reflections in 3D rendering (see ReflectionProbe). It can be used to make an object look as if it's reflecting its surroundings. This usually delivers much better performance than other reflection methods.

This resource is typically used as a uniform in custom shaders. Few core Godot methods make use of Cubemap resources.

To create such a texture file yourself, reimport your image files using the Godot Editor import presets. To create a Cubemap from code, use ImageTextureLayered.create_from_images() on an instance of the Cubemap class.

The expected image order is X+, X-, Y+, Y-, Z+, Z- (in Godot's coordinate system, so Y+ is "up" and Z- is "forward"). You can use one of the following templates as a base:

- 2×3 cubemap template (default layout option) [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_2x3.webp]
- 3×2 cubemap template [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_3x2.webp]
- 1×6 cubemap template [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_1x6.webp]
- 6×1 cubemap template [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_6x1.webp]

Note: Godot doesn't support using cubemaps in a PanoramaSkyMaterial. To use a cubemap as a skybox, convert the default PanoramaSkyMaterial to a ShaderMaterial using the Convert to ShaderMaterial resource dropdown option, then replace its code with the following:

```
shader_type sky;
uniform samplerCube source_panorama : filter_linear, source_color, hint_default_black;
uniform float exposure : hint_range(0, 128) = 1.0;
void sky() {
    // If importing a cubemap from another engine, you may need to flip one of the `EYEDIR` components below
    // by replacing it with `-EYEDIR`.
    vec3 eyedir = vec3(EYEDIR.x, EYEDIR.y, EYEDIR.z);
    COLOR = texture(source_panorama, eyedir).rgb * exposure;
}
```

After replacing the shader code and saving, specify the imported Cubemap resource in the Shader Parameters section of the ShaderMaterial in the inspector.

Alternatively, you can use this tool [https://danilw.github.io/GLSL-howto/cubemap_to_panorama_js/cubemap_to_panorama.html] to convert a cubemap to an equirectangular sky map and use PanoramaSkyMaterial as usual.

## Methods

Resource | create_placeholder() const

---

## Method Descriptions

Resource create_placeholder() const 

Creates a placeholder version of this resource (PlaceholderCubemap).
# CubemapArray

Inherits: ImageTextureLayered < TextureLayered < Texture < Resource < RefCounted < Object

An array of Cubemaps, stored together and with a single reference.

## Description

CubemapArrays are made of an array of Cubemaps. Like Cubemaps, they are made of multiple textures, the amount of which must be divisible by 6 (one for each face of the cube).

The primary benefit of CubemapArrays is that they can be accessed in shader code using a single texture reference. In other words, you can pass multiple Cubemaps into a shader using a single CubemapArray. Cubemaps are allocated in adjacent cache regions on the GPU, which makes CubemapArrays the most efficient way to store multiple Cubemaps.

Godot uses CubemapArrays internally for many effects, including the Sky if you set ProjectSettings.rendering/reflections/sky_reflections/texture_array_reflections to true.

To create such a texture file yourself, reimport your image files using the Godot Editor import presets. To create a CubemapArray from code, use ImageTextureLayered.create_from_images() on an instance of the CubemapArray class.

The expected image order is X+, X-, Y+, Y-, Z+, Z- (in Godot's coordinate system, so Y+ is "up" and Z- is "forward"). You can use one of the following templates as a base:

- 2×3 cubemap template (default layout option) [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_2x3.webp]
- 3×2 cubemap template [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_3x2.webp]
- 1×6 cubemap template [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_1x6.webp]
- 6×1 cubemap template [https://raw.githubusercontent.com/godotengine/godot-docs/master/tutorials/assets_pipeline/img/cubemap_template_6x1.webp]

Multiple layers are stacked on top of each other when using the default vertical import option (with the first layer at the top). Alternatively, you can choose a horizontal layout in the import options (with the first layer at the left).

Note: CubemapArray is not supported in the Compatibility renderer due to graphics API limitations.

## Methods

Resource | create_placeholder() const

---

## Method Descriptions

Resource create_placeholder() const 

Creates a placeholder version of this resource (PlaceholderCubemapArray).
