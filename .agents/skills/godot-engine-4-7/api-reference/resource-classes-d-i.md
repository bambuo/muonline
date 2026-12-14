# Curve

Inherits: Resource < RefCounted < Object

A mathematical curve.

## Description

This resource describes a mathematical curve by defining a set of points and tangents at each point. By default, it ranges between 0 and 1 on the X and Y axes, but these ranges can be changed.

Please note that many resources and nodes assume they are given unit curves. A unit curve is a curve whose domain (the X axis) is between 0 and 1. Some examples of unit curve usage are CPUParticles2D.angle_curve and Line2D.width_curve.

## Properties

int | bake_resolution | 100
float | max_domain | 1.0
float | max_value | 1.0
float | min_domain | 0.0
float | min_value | 0.0
int | point_count | 0
int | point_{index}/left_mode | 0
float | point_{index}/left_tangent | 0.0
Vector2 | point_{index}/position | Vector2(0, 0)
int | point_{index}/right_mode | 0
float | point_{index}/right_tangent | 0.0

## Methods

int | add_point(position: Vector2, left_tangent: float = 0, right_tangent: float = 0, left_mode: TangentMode = 0, right_mode: TangentMode = 0)
void | bake()
void | clean_dupes()
void | clear_points()
float | get_domain_range() const
TangentMode | get_point_left_mode(index: int) const
float | get_point_left_tangent(index: int) const
Vector2 | get_point_position(index: int) const
TangentMode | get_point_right_mode(index: int) const
float | get_point_right_tangent(index: int) const
float | get_value_range() const
void | remove_point(index: int)
float | sample(offset: float) const
float | sample_baked(offset: float) const
void | set_point_left_mode(index: int, mode: TangentMode)
void | set_point_left_tangent(index: int, tangent: float)
int | set_point_offset(index: int, offset: float)
void | set_point_right_mode(index: int, mode: TangentMode)
void | set_point_right_tangent(index: int, tangent: float)
void | set_point_value(index: int, y: float)

---

## Signals

domain_changed() 

Emitted when max_domain or min_domain is changed.

---

range_changed() 

Emitted when max_value or min_value is changed.

---

## Enumerations

enum TangentMode
TangentMode TANGENT_FREE = 0

The tangent on this side of the point is user-defined.

TangentMode TANGENT_LINEAR = 1

The curve calculates the tangent on this side of the point as the slope halfway towards the adjacent point.

TangentMode TANGENT_MODE_COUNT = 2

The total number of available tangent modes.

---

## Property Descriptions

int bake_resolution = 100 

- void set_bake_resolution(value: int)
- int get_bake_resolution()

The number of points to include in the baked (i.e. cached) curve data.

---

float max_domain = 1.0 

- void set_max_domain(value: float)
- float get_max_domain()

The maximum domain (x-coordinate) that points can have.

---

float max_value = 1.0 

- void set_max_value(value: float)
- float get_max_value()

The maximum value (y-coordinate) that points can have. Tangents can cause higher values between points.

---

float min_domain = 0.0 

- void set_min_domain(value: float)
- float get_min_domain()

The minimum domain (x-coordinate) that points can have.

---

float min_value = 0.0 

- void set_min_value(value: float)
- float get_min_value()

The minimum value (y-coordinate) that points can have. Tangents can cause lower values between points.

---

int point_count = 0 

- void set_point_count(value: int)
- int get_point_count()

The number of points describing the curve.

---

int point_{index}/left_mode = 0 

The left TangentMode for the point at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

float point_{index}/left_tangent = 0.0 

The left tangent angle (in degrees) for the point at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

Vector2 point_{index}/position = Vector2(0, 0) 

The position of the point at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

int point_{index}/right_mode = 0 

The right TangentMode for the point at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

float point_{index}/right_tangent = 0.0 

The right tangent angle (in degrees) for the point at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

## Method Descriptions

int add_point(position: Vector2, left_tangent: float = 0, right_tangent: float = 0, left_mode: TangentMode = 0, right_mode: TangentMode = 0) 

Adds a point to the curve. For each side, if the *_mode is TANGENT_LINEAR, the *_tangent angle (in degrees) uses the slope of the curve halfway to the adjacent point. Allows custom assignments to the *_tangent angle if *_mode is set to TANGENT_FREE.

---

void bake() 

Recomputes the baked cache of points for the curve.

---

void clean_dupes() 

Removes duplicate points, i.e. points that are less than 0.00001 units (engine epsilon value) away from their neighbor on the curve.

---

void clear_points() 

Removes all points from the curve.

---

float get_domain_range() const 

Returns the difference between min_domain and max_domain.

---

TangentMode get_point_left_mode(index: int) const 

Returns the left TangentMode for the point at index.

---

float get_point_left_tangent(index: int) const 

Returns the left tangent angle (in degrees) for the point at index.

---

Vector2 get_point_position(index: int) const 

Returns the curve coordinates for the point at index.

---

TangentMode get_point_right_mode(index: int) const 

Returns the right TangentMode for the point at index.

---

float get_point_right_tangent(index: int) const 

Returns the right tangent angle (in degrees) for the point at index.

---

float get_value_range() const 

Returns the difference between min_value and max_value.

---

void remove_point(index: int) 

Removes the point at index from the curve.

---

float sample(offset: float) const 

Returns the Y value for the point that would exist at the X position offset along the curve.

---

float sample_baked(offset: float) const 

Returns the Y value for the point that would exist at the X position offset along the curve using the baked cache. Bakes the curve's points if not already baked.

---

void set_point_left_mode(index: int, mode: TangentMode) 

Sets the left TangentMode for the point at index to mode.

---

void set_point_left_tangent(index: int, tangent: float) 

Sets the left tangent angle for the point at index to tangent.

---

int set_point_offset(index: int, offset: float) 

Assigns the horizontal position offset to the point at index.

---

void set_point_right_mode(index: int, mode: TangentMode) 

Sets the right TangentMode for the point at index to mode.

---

void set_point_right_tangent(index: int, tangent: float) 

Sets the right tangent angle for the point at index to tangent.

---

void set_point_value(index: int, y: float) 

Assigns the vertical position y to the point at index.
# Curve2D

Inherits: Resource < RefCounted < Object

Describes a Bézier curve in 2D space.

## Description

This class describes a Bézier curve in 2D space. It is mainly used to give a shape to a Path2D, but can be manually sampled for other purposes.

It keeps a cache of precalculated points along the curve, to speed up further calculations.

## Properties

float | bake_interval | 5.0
int | point_count | 0
Vector2 | point_{index}/in | Vector2(0, 0)
Vector2 | point_{index}/out | Vector2(0, 0)
Vector2 | point_{index}/position | Vector2(0, 0)

## Methods

void | add_point(position: Vector2, in: Vector2 = Vector2(0, 0), out: Vector2 = Vector2(0, 0), index: int = -1)
void | clear_points()
float | get_baked_length() const
PackedVector2Array | get_baked_points() const
float | get_closest_offset(to_point: Vector2) const
Vector2 | get_closest_point(to_point: Vector2) const
Vector2 | get_point_in(idx: int) const
Vector2 | get_point_out(idx: int) const
Vector2 | get_point_position(idx: int) const
void | remove_point(idx: int)
Vector2 | sample(idx: int, t: float) const
Vector2 | sample_baked(offset: float = 0.0, cubic: bool = false) const
Transform2D | sample_baked_with_rotation(offset: float = 0.0, cubic: bool = false) const
Vector2 | samplef(fofs: float) const
void | set_point_in(idx: int, position: Vector2)
void | set_point_out(idx: int, position: Vector2)
void | set_point_position(idx: int, position: Vector2)
PackedVector2Array | tessellate(max_stages: int = 5, tolerance_degrees: float = 4) const
PackedVector2Array | tessellate_even_length(max_stages: int = 5, tolerance_length: float = 20.0) const

---

## Property Descriptions

float bake_interval = 5.0 

- void set_bake_interval(value: float)
- float get_bake_interval()

The distance in pixels between two adjacent cached points. Changing it forces the cache to be recomputed the next time the get_baked_points() or get_baked_length() function is called. The smaller the distance, the more points in the cache and the more memory it will consume, so use with care.

---

int point_count = 0 

- void set_point_count(value: int)
- int get_point_count()

The number of points describing the curve.

---

Vector2 point_{index}/in = Vector2(0, 0) 

The position of the control point leading to the vertex at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

Vector2 point_{index}/out = Vector2(0, 0) 

The position of the control point leading out of the vertex at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

Vector2 point_{index}/position = Vector2(0, 0) 

The position of for the vertex at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

## Method Descriptions

void add_point(position: Vector2, in: Vector2 = Vector2(0, 0), out: Vector2 = Vector2(0, 0), index: int = -1) 

Adds a point with the specified position relative to the curve's own position, with control points in and out. Appends the new point at the end of the point list.

If index is given, the new point is inserted before the existing point identified by index index. Every existing point starting from index is shifted further down the list of points. The index must be greater than or equal to 0 and must not exceed the number of existing points in the line. See point_count.

---

void clear_points() 

Removes all points from the curve.

---

float get_baked_length() const 

Returns the total length of the curve, based on the cached points. Given enough density (see bake_interval), it should be approximate enough.

---

PackedVector2Array get_baked_points() const 

Returns the cache of points as a PackedVector2Array.

---

float get_closest_offset(to_point: Vector2) const 

Returns the closest offset to to_point. This offset is meant to be used in sample_baked().

to_point must be in this curve's local space.

---

Vector2 get_closest_point(to_point: Vector2) const 

Returns the closest point on baked segments (in curve's local space) to to_point.

to_point must be in this curve's local space.

---

Vector2 get_point_in(idx: int) const 

Returns the position of the control point leading to the vertex idx. The returned position is relative to the vertex idx. If the index is out of bounds, the function sends an error to the console, and returns (0, 0).

---

Vector2 get_point_out(idx: int) const 

Returns the position of the control point leading out of the vertex idx. The returned position is relative to the vertex idx. If the index is out of bounds, the function sends an error to the console, and returns (0, 0).

---

Vector2 get_point_position(idx: int) const 

Returns the position of the vertex idx. If the index is out of bounds, the function sends an error to the console, and returns (0, 0).

---

void remove_point(idx: int) 

Deletes the point idx from the curve. Sends an error to the console if idx is out of bounds.

---

Vector2 sample(idx: int, t: float) const 

Returns the position between the vertex idx and the vertex idx + 1, where t controls if the point is the first vertex (t = 0.0), the last vertex (t = 1.0), or in between. Values of t outside the range (0.0 <= t <= 1.0) give strange, but predictable results.

If idx is out of bounds it is truncated to the first or last vertex, and t is ignored. If the curve has no points, the function sends an error to the console, and returns (0, 0).

---

Vector2 sample_baked(offset: float = 0.0, cubic: bool = false) const 

Returns a point within the curve at position offset, where offset is measured as a pixel distance along the curve.

To do that, it finds the two cached points where the offset lies between, then interpolates the values. This interpolation is cubic if cubic is set to true, or linear if set to false.

Cubic interpolation tends to follow the curves better, but linear is faster (and often, precise enough).

---

Transform2D sample_baked_with_rotation(offset: float = 0.0, cubic: bool = false) const 

Similar to sample_baked(), but returns Transform2D that includes a rotation along the curve, with Transform2D.origin as the point position and the Transform2D.x vector pointing in the direction of the path at that point. Returns an empty transform if the length of the curve is 0.

```gdscript
var baked = curve.sample_baked_with_rotation(offset)
# The returned Transform2D can be set directly.
transform = baked
# You can also read the origin and rotation separately from the returned Transform2D.
position = baked.get_origin()
rotation = baked.get_rotation()
```

---

Vector2 samplef(fofs: float) const 

Returns the position at the vertex fofs. It calls sample() using the integer part of fofs as idx, and its fractional part as t.

---

void set_point_in(idx: int, position: Vector2) 

Sets the position of the control point leading to the vertex idx. If the index is out of bounds, the function sends an error to the console. The position is relative to the vertex.

---

void set_point_out(idx: int, position: Vector2) 

Sets the position of the control point leading out of the vertex idx. If the index is out of bounds, the function sends an error to the console. The position is relative to the vertex.

---

void set_point_position(idx: int, position: Vector2) 

Sets the position for the vertex idx. If the index is out of bounds, the function sends an error to the console.

---

PackedVector2Array tessellate(max_stages: int = 5, tolerance_degrees: float = 4) const 

Returns a list of points along the curve, with a curvature controlled point density. That is, the curvier parts will have more points than the straighter parts.

This approximation makes straight segments between each point, then subdivides those segments until the resulting shape is similar enough.

max_stages controls how many subdivisions a curve segment may face before it is considered approximate enough. Each subdivision splits the segment in half, so the default 5 stages may mean up to 32 subdivisions per curve segment. Increase with care!

tolerance_degrees controls how many degrees the midpoint of a segment may deviate from the real curve, before the segment has to be subdivided.

---

PackedVector2Array tessellate_even_length(max_stages: int = 5, tolerance_length: float = 20.0) const 

Returns a list of points along the curve, with almost uniform density. max_stages controls how many subdivisions a curve segment may face before it is considered approximate enough. Each subdivision splits the segment in half, so the default 5 stages may mean up to 32 subdivisions per curve segment. Increase with care!

tolerance_length controls the maximal distance between two neighboring points, before the segment has to be subdivided.
# Curve3D

Inherits: Resource < RefCounted < Object

Describes a Bézier curve in 3D space.

## Description

This class describes a Bézier curve in 3D space. It is mainly used to give a shape to a Path3D, but can be manually sampled for other purposes.

It keeps a cache of precalculated points along the curve, to speed up further calculations.

## Properties

float | bake_interval | 0.2
bool | closed | false
int | point_count | 0
Vector3 | point_{index}/in | Vector3(0, 0, 0)
Vector3 | point_{index}/out | Vector3(0, 0, 0)
Vector3 | point_{index}/position | Vector3(0, 0, 0)
float | point_{index}/tilt | 0.0
bool | up_vector_enabled | true

## Methods

void | add_point(position: Vector3, in: Vector3 = Vector3(0, 0, 0), out: Vector3 = Vector3(0, 0, 0), index: int = -1)
void | clear_points()
float | get_baked_length() const
PackedVector3Array | get_baked_points() const
PackedFloat32Array | get_baked_tilts() const
PackedVector3Array | get_baked_up_vectors() const
float | get_closest_offset(to_point: Vector3) const
Vector3 | get_closest_point(to_point: Vector3) const
Vector3 | get_point_in(idx: int) const
Vector3 | get_point_out(idx: int) const
Vector3 | get_point_position(idx: int) const
float | get_point_tilt(idx: int) const
void | remove_point(idx: int)
Vector3 | sample(idx: int, t: float) const
Vector3 | sample_baked(offset: float = 0.0, cubic: bool = false) const
Vector3 | sample_baked_up_vector(offset: float, apply_tilt: bool = false) const
Transform3D | sample_baked_with_rotation(offset: float = 0.0, cubic: bool = false, apply_tilt: bool = false) const
Vector3 | samplef(fofs: float) const
void | set_point_in(idx: int, position: Vector3)
void | set_point_out(idx: int, position: Vector3)
void | set_point_position(idx: int, position: Vector3)
void | set_point_tilt(idx: int, tilt: float)
PackedVector3Array | tessellate(max_stages: int = 5, tolerance_degrees: float = 4) const
PackedVector3Array | tessellate_even_length(max_stages: int = 5, tolerance_length: float = 0.2) const

---

## Property Descriptions

float bake_interval = 0.2 

- void set_bake_interval(value: float)
- float get_bake_interval()

The distance in meters between two adjacent cached points. Changing it forces the cache to be recomputed the next time the get_baked_points() or get_baked_length() function is called. The smaller the distance, the more points in the cache and the more memory it will consume, so use with care.

---

bool closed = false 

- void set_closed(value: bool)
- bool is_closed()

If true, and the curve has more than 2 control points, the last point and the first one will be connected in a loop.

---

int point_count = 0 

- void set_point_count(value: int)
- int get_point_count()

The number of points describing the curve.

---

Vector3 point_{index}/in = Vector3(0, 0, 0) 

The position of the control point leading to the vertex at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

Vector3 point_{index}/out = Vector3(0, 0, 0) 

The position of the control point leading out of the vertex at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

Vector3 point_{index}/position = Vector3(0, 0, 0) 

The position of for the vertex at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

float point_{index}/tilt = 0.0 

The tilt angle in radians for the point at index.

Note: index is a value in the 0 .. point_count - 1 range.

---

bool up_vector_enabled = true 

- void set_up_vector_enabled(value: bool)
- bool is_up_vector_enabled()

If true, the curve will bake up vectors used for orientation. This is used when PathFollow3D.rotation_mode is set to PathFollow3D.ROTATION_ORIENTED. Changing it forces the cache to be recomputed.

---

## Method Descriptions

void add_point(position: Vector3, in: Vector3 = Vector3(0, 0, 0), out: Vector3 = Vector3(0, 0, 0), index: int = -1) 

Adds a point with the specified position relative to the curve's own position, with control points in and out. Appends the new point at the end of the point list.

If index is given, the new point is inserted before the existing point identified by index index. Every existing point starting from index is shifted further down the list of points. The index must be greater than or equal to 0 and must not exceed the number of existing points in the line. See point_count.

---

void clear_points() 

Removes all points from the curve.

---

float get_baked_length() const 

Returns the total length of the curve, based on the cached points. Given enough density (see bake_interval), it should be approximate enough.

---

PackedVector3Array get_baked_points() const 

Returns the cache of points as a PackedVector3Array.

---

PackedFloat32Array get_baked_tilts() const 

Returns the cache of tilts as a PackedFloat32Array.

---

PackedVector3Array get_baked_up_vectors() const 

Returns the cache of up vectors as a PackedVector3Array.

If up_vector_enabled is false, the cache will be empty.

---

float get_closest_offset(to_point: Vector3) const 

Returns the closest offset to to_point. This offset is meant to be used in sample_baked() or sample_baked_up_vector().

to_point must be in this curve's local space.

---

Vector3 get_closest_point(to_point: Vector3) const 

Returns the closest point on baked segments (in curve's local space) to to_point.

to_point must be in this curve's local space.

---

Vector3 get_point_in(idx: int) const 

Returns the position of the control point leading to the vertex idx. The returned position is relative to the vertex idx. If the index is out of bounds, the function sends an error to the console, and returns (0, 0, 0).

---

Vector3 get_point_out(idx: int) const 

Returns the position of the control point leading out of the vertex idx. The returned position is relative to the vertex idx. If the index is out of bounds, the function sends an error to the console, and returns (0, 0, 0).

---

Vector3 get_point_position(idx: int) const 

Returns the position of the vertex idx. If the index is out of bounds, the function sends an error to the console, and returns (0, 0, 0).

---

float get_point_tilt(idx: int) const 

Returns the tilt angle in radians for the point idx. If the index is out of bounds, the function sends an error to the console, and returns 0.

---

void remove_point(idx: int) 

Deletes the point idx from the curve. Sends an error to the console if idx is out of bounds.

---

Vector3 sample(idx: int, t: float) const 

Returns the position between the vertex idx and the vertex idx + 1, where t controls if the point is the first vertex (t = 0.0), the last vertex (t = 1.0), or in between. Values of t outside the range (0.0 >= t <=1) give strange, but predictable results.

If idx is out of bounds it is truncated to the first or last vertex, and t is ignored. If the curve has no points, the function sends an error to the console, and returns (0, 0, 0).

---

Vector3 sample_baked(offset: float = 0.0, cubic: bool = false) const 

Returns a point within the curve at position offset, where offset is measured as a distance in 3D units along the curve. To do that, it finds the two cached points where the offset lies between, then interpolates the values. This interpolation is cubic if cubic is set to true, or linear if set to false.

Cubic interpolation tends to follow the curves better, but linear is faster (and often, precise enough).

---

Vector3 sample_baked_up_vector(offset: float, apply_tilt: bool = false) const 

Returns an up vector within the curve at position offset, where offset is measured as a distance in 3D units along the curve. To do that, it finds the two cached up vectors where the offset lies between, then interpolates the values. If apply_tilt is true, an interpolated tilt is applied to the interpolated up vector.

If the curve has no up vectors, the function sends an error to the console, and returns (0, 1, 0).

---

Transform3D sample_baked_with_rotation(offset: float = 0.0, cubic: bool = false, apply_tilt: bool = false) const 

Returns a Transform3D with origin as point position, basis.x as sideway vector, basis.y as up vector, basis.z as forward vector. When the curve length is 0, there is no reasonable way to calculate the rotation, all vectors aligned with global space axes. See also sample_baked().

---

Vector3 samplef(fofs: float) const 

Returns the position at the vertex fofs. It calls sample() using the integer part of fofs as idx, and its fractional part as t.

---

void set_point_in(idx: int, position: Vector3) 

Sets the position of the control point leading to the vertex idx. If the index is out of bounds, the function sends an error to the console. The position is relative to the vertex.

---

void set_point_out(idx: int, position: Vector3) 

Sets the position of the control point leading out of the vertex idx. If the index is out of bounds, the function sends an error to the console. The position is relative to the vertex.

---

void set_point_position(idx: int, position: Vector3) 

Sets the position for the vertex idx. If the index is out of bounds, the function sends an error to the console.

---

void set_point_tilt(idx: int, tilt: float) 

Sets the tilt angle in radians for the point idx. If the index is out of bounds, the function sends an error to the console.

The tilt controls the rotation along the look-at axis an object traveling the path would have. In the case of a curve controlling a PathFollow3D, this tilt is an offset over the natural tilt the PathFollow3D calculates.

---

PackedVector3Array tessellate(max_stages: int = 5, tolerance_degrees: float = 4) const 

Returns a list of points along the curve, with a curvature controlled point density. That is, the curvier parts will have more points than the straighter parts.

This approximation makes straight segments between each point, then subdivides those segments until the resulting shape is similar enough.

max_stages controls how many subdivisions a curve segment may face before it is considered approximate enough. Each subdivision splits the segment in half, so the default 5 stages may mean up to 32 subdivisions per curve segment. Increase with care!

tolerance_degrees controls how many degrees the midpoint of a segment may deviate from the real curve, before the segment has to be subdivided.

---

PackedVector3Array tessellate_even_length(max_stages: int = 5, tolerance_length: float = 0.2) const 

Returns a list of points along the curve, with almost uniform density. max_stages controls how many subdivisions a curve segment may face before it is considered approximate enough. Each subdivision splits the segment in half, so the default 5 stages may mean up to 32 subdivisions per curve segment. Increase with care!

tolerance_length controls the maximal distance between two neighboring points, before the segment has to be subdivided.
# CurveTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A 1D texture where pixel brightness corresponds to points on a curve.

## Description

A 1D texture where pixel brightness corresponds to points on a unit Curve resource, either in grayscale or in red. This visual representation simplifies the task of saving curves as image files.

If you need to store up to 3 curves within a single texture, use CurveXYZTexture instead. See also GradientTexture1D and GradientTexture2D.

## Properties

Curve | curve |
bool | resource_local_to_scene | false (overrides Resource)
TextureMode | texture_mode | 0
int | width | 256

---

## Enumerations

enum TextureMode
TextureMode TEXTURE_MODE_RGB = 0

Store the curve equally across the red, green and blue channels. This uses more video memory, but is more compatible with shaders that only read the green and blue values.

TextureMode TEXTURE_MODE_RED = 1

Store the curve only in the red channel. This saves video memory, but some custom shaders may not be able to work with this.

---

## Property Descriptions

Curve curve 

- void set_curve(value: Curve)
- Curve get_curve()

The Curve that is rendered onto the texture. Should be a unit Curve.

---

TextureMode texture_mode = 0 

- void set_texture_mode(value: TextureMode)
- TextureMode get_texture_mode()

The format the texture should be generated with. When passing a CurveTexture as an input to a Shader, this may need to be adjusted.

---

int width = 256 

- void set_width(value: int)
- int get_width()

The width of the texture (in pixels). Higher values make it possible to represent high-frequency data better (such as sudden direction changes), at the cost of increased generation time and memory usage.
# CurveXYZTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A 1D texture where the red, green, and blue color channels correspond to points on 3 curves.

## Description

A 1D texture where the red, green, and blue color channels correspond to points on 3 unit Curve resources. Compared to using separate CurveTextures, this further simplifies the task of saving curves as image files.

If you only need to store one curve within a single texture, use CurveTexture instead. See also GradientTexture1D and GradientTexture2D.

## Properties

Curve | curve_x |
Curve | curve_y |
Curve | curve_z |
bool | resource_local_to_scene | false (overrides Resource)
int | width | 256

---

## Property Descriptions

Curve curve_x 

- void set_curve_x(value: Curve)
- Curve get_curve_x()

The Curve that is rendered onto the texture's red channel. Should be a unit Curve.

---

Curve curve_y 

- void set_curve_y(value: Curve)
- Curve get_curve_y()

The Curve that is rendered onto the texture's green channel. Should be a unit Curve.

---

Curve curve_z 

- void set_curve_z(value: Curve)
- Curve get_curve_z()

The Curve that is rendered onto the texture's blue channel. Should be a unit Curve.

---

int width = 256 

- void set_width(value: int)
- int get_width()

The width of the texture (in pixels). Higher values make it possible to represent high-frequency data better (such as sudden direction changes), at the cost of increased generation time and memory usage.
# CylinderMesh

Inherits: PrimitiveMesh < Mesh < Resource < RefCounted < Object

Class representing a cylindrical PrimitiveMesh.

## Description

Class representing a cylindrical PrimitiveMesh. This class can be used to create cones by setting either the top_radius or bottom_radius properties to 0.0.

## Properties

float | bottom_radius | 0.5
bool | cap_bottom | true
bool | cap_top | true
float | height | 2.0
int | radial_segments | 64
int | rings | 4
float | top_radius | 0.5

---

## Property Descriptions

float bottom_radius = 0.5 

- void set_bottom_radius(value: float)
- float get_bottom_radius()

Bottom radius of the cylinder. If set to 0.0, the bottom faces will not be generated, resulting in a conic shape. See also cap_bottom.

---

bool cap_bottom = true 

- void set_cap_bottom(value: bool)
- bool is_cap_bottom()

If true, generates a cap at the bottom of the cylinder. This can be set to false to speed up generation and rendering when the cap is never seen by the camera. See also bottom_radius.

Note: If bottom_radius is 0.0, cap generation is always skipped even if cap_bottom is true.

---

bool cap_top = true 

- void set_cap_top(value: bool)
- bool is_cap_top()

If true, generates a cap at the top of the cylinder. This can be set to false to speed up generation and rendering when the cap is never seen by the camera. See also top_radius.

Note: If top_radius is 0.0, cap generation is always skipped even if cap_top is true.

---

float height = 2.0 

- void set_height(value: float)
- float get_height()

Full height of the cylinder.

---

int radial_segments = 64 

- void set_radial_segments(value: int)
- int get_radial_segments()

Number of radial segments on the cylinder. Higher values result in a more detailed cylinder/cone at the cost of performance.

---

int rings = 4 

- void set_rings(value: int)
- int get_rings()

Number of edge rings along the height of the cylinder. Changing rings does not have any visual impact unless a shader or procedural mesh tool is used to alter the vertex data. Higher values result in more subdivisions, which can be used to create smoother-looking effects with shaders or procedural mesh tools (at the cost of performance). When not altering the vertex data using a shader or procedural mesh tool, rings should be kept to its default value.

---

float top_radius = 0.5 

- void set_top_radius(value: float)
- float get_top_radius()

Top radius of the cylinder. If set to 0.0, the top faces will not be generated, resulting in a conic shape. See also cap_top.
# CylinderShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D cylinder shape used for physics collision.

## Description

A 3D cylinder shape, intended for use in physics. Usually used to provide a shape for a CollisionShape3D.

Note: There are several known bugs with cylinder collision shapes. Using CapsuleShape3D or BoxShape3D instead is recommended.

Performance: CylinderShape3D is fast to check collisions against, but it is slower than CapsuleShape3D, BoxShape3D, and SphereShape3D.

## Tutorials

- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]
- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

float | height | 2.0
float | radius | 0.5

---

## Property Descriptions

float height = 2.0 

- void set_height(value: float)
- float get_height()

The cylinder's height.

---

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

The cylinder's radius.
# DPITexture

Experimental: This class may be changed or removed in future versions.

Inherits: Texture2D < Texture < Resource < RefCounted < Object

An automatically scalable Texture2D based on an SVG image.

## Description

An automatically scalable Texture2D based on an SVG image. DPITextures are used to automatically re-rasterize icons and other texture based UI theme elements to match viewport scale and font oversampling. See also ProjectSettings.display/window/stretch/mode ("canvas_items" mode) and Viewport.oversampling_override.

## Properties

float | base_scale | 1.0
Dictionary | color_map | {}
bool | fix_alpha_border | false
bool | premult_alpha | false
bool | resource_local_to_scene | false (overrides Resource)
float | saturation | 1.0

## Methods

DPITexture | create_from_string(source: String, scale: float = 1.0, saturation: float = 1.0, color_map: Dictionary = {}) static
RID | get_scaled_rid() const
String | get_source() const
void | set_size_override(size: Vector2i)
void | set_source(source: String)

---

## Property Descriptions

float base_scale = 1.0 

- void set_base_scale(value: float)
- float get_base_scale()

Texture scale. 1.0 is the original SVG size. Higher values result in a larger image.

---

Dictionary color_map = {} 

- void set_color_map(value: Dictionary)
- Dictionary get_color_map()

If set, remaps texture colors according to Color-Color map.

---

bool fix_alpha_border = false 

- void set_fix_alpha_border(value: bool)
- bool get_fix_alpha_border()

If true, puts pixels of the same surrounding color in transition from transparent to opaque areas. For textures displayed with bilinear filtering, this helps to reduce the outline effect when exporting images from an image editor.

---

bool premult_alpha = false 

- void set_premult_alpha(value: bool)
- bool get_premult_alpha()

An alternative to fixing darkened borders with fix_alpha_border is to use premultiplied alpha. By enabling this option, the texture will be converted to this format. A premultiplied alpha texture requires specific materials to be displayed correctly:

- In 2D, a CanvasItemMaterial will need to be created and configured to use the CanvasItemMaterial.BLEND_MODE_PREMULT_ALPHA blend mode on CanvasItems that use this texture. In custom canvas_item shaders, render_mode blend_premul_alpha; should be used.
- In 3D, a BaseMaterial3D will need to be created and configured to use the BaseMaterial3D.BLEND_MODE_PREMULT_ALPHA blend mode on materials that use this texture. In custom spatial shaders, render_mode blend_premul_alpha; should be used.

---

float saturation = 1.0 

- void set_saturation(value: float)
- float get_saturation()

Overrides texture saturation.

---

## Method Descriptions

DPITexture create_from_string(source: String, scale: float = 1.0, saturation: float = 1.0, color_map: Dictionary = {}) static 

Creates a new DPITexture and initializes it by allocating and setting the SVG data to source.

---

RID get_scaled_rid() const 

Returns the RID of the texture rasterized to match the oversampling of the currently drawn canvas item.

---

String get_source() const 

Returns this SVG texture's source code.

---

void set_size_override(size: Vector2i) 

Resizes the texture to the specified dimensions.

---

void set_source(source: String) 

Sets this SVG texture's source code.
# DrawableTexture2D

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A 2D texture that supports drawing to itself via Blit calls.

## Description

A 2D texture that can be modified via blit calls, copying from a target texture to itself. Primarily intended to be managed in code, a user must call setup() to initialize the state before drawing. Each blit_rect() call takes at least a rectangle, the area to draw to, and another texture, what to be drawn. The draw calls use a Texture_Blit Shader to process and calculate the result, pixel by pixel. Users can supply their own ShaderMaterial with custom Texture_Blit shaders for more complex behaviors.

## Properties

bool | resource_local_to_scene | false (overrides Resource)

## Methods

void | blit_rect(rect: Rect2i, source: Texture2D, modulate: Color = Color(1, 1, 1, 1), mipmap: int = 0, material: Material = null)
void | blit_rect_multi(rect: Rect2i, sources: Array[Texture2D], extra_targets: Array[DrawableTexture2D], modulate: Color = Color(1, 1, 1, 1), mipmap: int = 0, material: Material = null)
void | generate_mipmaps()
bool | get_use_mipmaps() const
void | set_format(format: DrawableFormat)
void | set_use_mipmaps(mipmaps: bool)
void | setup(width: int, height: int, format: DrawableFormat, color: Color = Color(1, 1, 1, 1), use_mipmaps: bool = false)

---

## Enumerations

enum DrawableFormat
DrawableFormat DRAWABLE_FORMAT_RGBA8 = 0

OpenGL texture format RGBA with four components, each with a bitdepth of 8.

DrawableFormat DRAWABLE_FORMAT_RGBA8_SRGB = 1

OpenGL texture format RGBA with four components, each with a bitdepth of 8.

When drawn to, an sRGB to linear color space conversion is performed.

DrawableFormat DRAWABLE_FORMAT_RGBAH = 2

OpenGL texture format GL_RGBA16F where there are four components, each a 16-bit "half-precision" floating-point value.

DrawableFormat DRAWABLE_FORMAT_RGBAF = 3

OpenGL texture format GL_RGBA32F where there are four components, each a 32-bit floating-point value.

---

## Method Descriptions

void blit_rect(rect: Rect2i, source: Texture2D, modulate: Color = Color(1, 1, 1, 1), mipmap: int = 0, material: Material = null) 

Experimental: This method may be changed or removed in future versions.

Draws to given rect on this texture by copying from the given source. A modulate color can be passed in for the shader to use, but defaults to White. The mipmap value can specify a draw to a lower mipmap level. The material parameter can take a ShaderMaterial with a TextureBlit Shader for custom drawing behavior.

---

void blit_rect_multi(rect: Rect2i, sources: Array[Texture2D], extra_targets: Array[DrawableTexture2D], modulate: Color = Color(1, 1, 1, 1), mipmap: int = 0, material: Material = null) 

Experimental: This method may be changed or removed in future versions.

Draws to the given rect on this texture, as well as on up to 3 DrawableTexture extra_targets. All extra_targets must be the same size and DrawableFormat as the original target, otherwise the Shader may fail. Expects up to 4 Texture sources, but will replace missing sources with default Black Textures.

---

void generate_mipmaps() 

Re-calculates the mipmaps for this texture on demand.

---

bool get_use_mipmaps() const 

Returns true if mipmaps are set to be used on this DrawableTexture.

---

void set_format(format: DrawableFormat) 

Sets the format of this DrawableTexture.

---

void set_use_mipmaps(mipmaps: bool) 

Sets if mipmaps should be used on this DrawableTexture.

---

void setup(width: int, height: int, format: DrawableFormat, color: Color = Color(1, 1, 1, 1), use_mipmaps: bool = false) 

Experimental: This method may be changed or removed in future versions.

Initializes the DrawableTexture to a White texture of the given width, height, and format.
# EditorNode3DGizmoPlugin

Inherits: Resource < RefCounted < Object

A class used by the editor to define Node3D gizmo types.

## Description

EditorNode3DGizmoPlugin allows you to define a new type of Gizmo. There are two main ways to do so: extending EditorNode3DGizmoPlugin for the simpler gizmos, or creating a new EditorNode3DGizmo type. See the tutorial in the documentation for more info.

To use EditorNode3DGizmoPlugin, register it using the EditorPlugin.add_node_3d_gizmo_plugin() method first.

## Tutorials

- Node3D gizmo plugins

## Methods

void | _begin_handle_action(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual
bool | _can_be_hidden() virtual const
bool | _can_commit_handle_on_click() virtual const
void | _commit_handle(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool, restore: Variant, cancel: bool) virtual
void | _commit_subgizmos(gizmo: EditorNode3DGizmo, ids: PackedInt32Array, restores: Array[Transform3D], cancel: bool) virtual
EditorNode3DGizmo | _create_gizmo(for_node_3d: Node3D) virtual const
String | _get_gizmo_name() virtual const
String | _get_handle_name(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual const
Variant | _get_handle_value(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual const
int | _get_priority() virtual const
Transform3D | _get_subgizmo_transform(gizmo: EditorNode3DGizmo, subgizmo_id: int) virtual const
bool | _has_gizmo(for_node_3d: Node3D) virtual const
bool | _is_handle_highlighted(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual const
bool | _is_selectable_when_hidden() virtual const
void | _redraw(gizmo: EditorNode3DGizmo) virtual
void | _set_handle(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool, camera: Camera3D, screen_pos: Vector2) virtual
void | _set_subgizmo_transform(gizmo: EditorNode3DGizmo, subgizmo_id: int, transform: Transform3D) virtual
PackedInt32Array | _subgizmos_intersect_frustum(gizmo: EditorNode3DGizmo, camera: Camera3D, frustum_planes: Array[Plane]) virtual const
int | _subgizmos_intersect_ray(gizmo: EditorNode3DGizmo, camera: Camera3D, screen_pos: Vector2) virtual const
void | add_material(name: String, material: StandardMaterial3D)
void | create_handle_material(name: String, billboard: bool = false, texture: Texture2D = null)
void | create_icon_material(name: String, texture: Texture2D, on_top: bool = false, color: Color = Color(1, 1, 1, 1))
void | create_material(name: String, color: Color, billboard: bool = false, on_top: bool = false, use_vertex_color: bool = false)
StandardMaterial3D | get_material(name: String, gizmo: EditorNode3DGizmo = null)

---

## Method Descriptions

void _begin_handle_action(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _can_be_hidden() virtual const 

Override this method to define whether the gizmos handled by this plugin can be hidden or not. Returns true if not overridden.

---

bool _can_commit_handle_on_click() virtual const 

Override this method to define whether the gizmos should commit when the final handle position is the same as the initial one. Returns false if not overridden.

---

void _commit_handle(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool, restore: Variant, cancel: bool) virtual 

Override this method to commit a handle being edited (handles must have been previously added by EditorNode3DGizmo.add_handles() during _redraw()). This usually means creating an UndoRedo action for the change, using the current handle value as "do" and the restore argument as "undo".

If the cancel argument is true, the restore value should be directly set, without any UndoRedo action.

The secondary argument is true when the committed handle is secondary (see EditorNode3DGizmo.add_handles() for more information).

Called for this plugin's active gizmos.

---

void _commit_subgizmos(gizmo: EditorNode3DGizmo, ids: PackedInt32Array, restores: Array[Transform3D], cancel: bool) virtual 

Override this method to commit a group of subgizmos being edited (see _subgizmos_intersect_ray() and _subgizmos_intersect_frustum()). This usually means creating an UndoRedo action for the change, using the current transforms as "do" and the restores transforms as "undo".

If the cancel argument is true, the restores transforms should be directly set, without any UndoRedo action. As with all subgizmo methods, transforms are given in local space respect to the gizmo's Node3D. Called for this plugin's active gizmos.

---

EditorNode3DGizmo _create_gizmo(for_node_3d: Node3D) virtual const 

Override this method to return a custom EditorNode3DGizmo for the 3D nodes of your choice, return null for the rest of nodes. See also _has_gizmo().

---

String _get_gizmo_name() virtual const 

Override this method to provide the name that will appear in the gizmo visibility menu.

---

String _get_handle_name(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual const 

Override this method to provide gizmo's handle names. The secondary argument is true when the requested handle is secondary (see EditorNode3DGizmo.add_handles() for more information). Called for this plugin's active gizmos.

---

Variant _get_handle_value(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual const 

Override this method to return the current value of a handle. This value will be requested at the start of an edit and used as the restore argument in _commit_handle().

The secondary argument is true when the requested handle is secondary (see EditorNode3DGizmo.add_handles() for more information).

Called for this plugin's active gizmos.

---

int _get_priority() virtual const 

Override this method to set the gizmo's priority. Gizmos with higher priority will have precedence when processing inputs like handles or subgizmos selection.

All built-in editor gizmos return a priority of -1. If not overridden, this method will return 0, which means custom gizmos will automatically get higher priority than built-in gizmos.

---

Transform3D _get_subgizmo_transform(gizmo: EditorNode3DGizmo, subgizmo_id: int) virtual const 

Override this method to return the current transform of a subgizmo. As with all subgizmo methods, the transform should be in local space respect to the gizmo's Node3D. This transform will be requested at the start of an edit and used in the restore argument in _commit_subgizmos(). Called for this plugin's active gizmos.

---

bool _has_gizmo(for_node_3d: Node3D) virtual const 

Override this method to define which Node3D nodes have a gizmo from this plugin. Whenever a Node3D node is added to a scene this method is called, if it returns true the node gets a generic EditorNode3DGizmo assigned and is added to this plugin's list of active gizmos.

---

bool _is_handle_highlighted(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool) virtual const 

Override this method to return true whenever to given handle should be highlighted in the editor. The secondary argument is true when the requested handle is secondary (see EditorNode3DGizmo.add_handles() for more information). Called for this plugin's active gizmos.

---

bool _is_selectable_when_hidden() virtual const 

Override this method to define whether Node3D with this gizmo should be selectable even when the gizmo is hidden.

---

void _redraw(gizmo: EditorNode3DGizmo) virtual 

Override this method to add all the gizmo elements whenever a gizmo update is requested. It's common to call EditorNode3DGizmo.clear() at the beginning of this method and then add visual elements depending on the node's properties.

---

void _set_handle(gizmo: EditorNode3DGizmo, handle_id: int, secondary: bool, camera: Camera3D, screen_pos: Vector2) virtual 

Override this method to update the node's properties when the user drags a gizmo handle (previously added with EditorNode3DGizmo.add_handles()). The provided screen_pos is the mouse position in screen coordinates and the camera can be used to convert it to raycasts.

The secondary argument is true when the edited handle is secondary (see EditorNode3DGizmo.add_handles() for more information).

Called for this plugin's active gizmos.

---

void _set_subgizmo_transform(gizmo: EditorNode3DGizmo, subgizmo_id: int, transform: Transform3D) virtual 

Override this method to update the node properties during subgizmo editing (see _subgizmos_intersect_ray() and _subgizmos_intersect_frustum()). The transform is given in the Node3D's local coordinate system. Called for this plugin's active gizmos.

---

PackedInt32Array _subgizmos_intersect_frustum(gizmo: EditorNode3DGizmo, camera: Camera3D, frustum_planes: Array[Plane]) virtual const 

Override this method to allow selecting subgizmos using mouse drag box selection. Given a camera and frustum_planes, this method should return which subgizmos are contained within the frustums. The frustum_planes argument consists of an array with all the Planes that make up the selection frustum. The returned value should contain a list of unique subgizmo identifiers, these identifiers can have any non-negative value and will be used in other virtual methods like _get_subgizmo_transform() or _commit_subgizmos(). Called for this plugin's active gizmos.

---

int _subgizmos_intersect_ray(gizmo: EditorNode3DGizmo, camera: Camera3D, screen_pos: Vector2) virtual const 

Override this method to allow selecting subgizmos using mouse clicks. Given a camera and a screen_pos in screen coordinates, this method should return which subgizmo should be selected. The returned value should be a unique subgizmo identifier, which can have any non-negative value and will be used in other virtual methods like _get_subgizmo_transform() or _commit_subgizmos(). Called for this plugin's active gizmos.

---

void add_material(name: String, material: StandardMaterial3D) 

Adds a new material to the internal material list for the plugin. It can then be accessed with get_material(). Should not be overridden.

---

void create_handle_material(name: String, billboard: bool = false, texture: Texture2D = null) 

Creates a handle material with its variants (selected and/or editable) and adds them to the internal material list. They can then be accessed with get_material() and used in EditorNode3DGizmo.add_handles(). Should not be overridden.

You can optionally provide a texture to use instead of the default icon.

---

void create_icon_material(name: String, texture: Texture2D, on_top: bool = false, color: Color = Color(1, 1, 1, 1)) 

Creates an icon material with its variants (selected and/or editable) and adds them to the internal material list. They can then be accessed with get_material() and used in EditorNode3DGizmo.add_unscaled_billboard(). Should not be overridden.

---

void create_material(name: String, color: Color, billboard: bool = false, on_top: bool = false, use_vertex_color: bool = false) 

Creates an unshaded material with its variants (selected and/or editable) and adds them to the internal material list. They can then be accessed with get_material() and used in EditorNode3DGizmo.add_mesh() and EditorNode3DGizmo.add_lines(). Should not be overridden.

---

StandardMaterial3D get_material(name: String, gizmo: EditorNode3DGizmo = null) 

Gets material from the internal list of materials. If an EditorNode3DGizmo is provided, it will try to get the corresponding variant (selected and/or editable).
# EditorSettings

Inherits: Resource < RefCounted < Object

Object that holds the project-independent editor settings.

## Description

Object that holds the project-independent editor settings. These settings are generally visible in the Editor > Editor Settings menu.

Property names use slash delimiters to distinguish sections. Setting values can be of any Variant type. It's recommended to use snake_case for editor settings to be consistent with the Godot editor itself.

Editor settings are saved automatically when changed.

Accessing the settings can be done using the following methods, such as:

```
var settings = EditorInterface.get_editor_settings()
# `settings.set("some/property", 10)` also works as this class overrides `_set()` internally.
settings.set_setting("some/property", 10)
# `settings.get("some/property")` also works as this class overrides `_get()` internally.
settings.get_setting("some/property")
var list_of_settings = settings.get_property_list()
```

```
EditorSettings settings = EditorInterface.Singleton.GetEditorSettings();
// `settings.set("some/property", value)` also works as this class overrides `_set()` internally.
settings.SetSetting("some/property", Value);
// `settings.get("some/property", value)` also works as this class overrides `_get()` internally.
settings.GetSetting("some/property");
Godot.Collections.Array listOfSettings = settings.GetPropertyList();
```

Note: This class shouldn't be instantiated directly. Instead, access the singleton using EditorInterface.get_editor_settings().

## Properties

Dictionary | asset_store/available_urls
bool | asset_store/use_threads
bool | debugger/auto_switch_to_remote_scene_tree
bool | debugger/auto_switch_to_stack_trace
int | debugger/max_node_selection
bool | debugger/profile_native_calls
int | debugger/profiler_frame_history_size
int | debugger/profiler_frame_max_functions
int | debugger/profiler_target_fps
float | debugger/remote_inspect_refresh_interval
float | debugger/remote_scene_tree_refresh_interval
bool | docks/filesystem/always_show_folders
bool | docks/filesystem/ask_before_moving_files
bool | docks/filesystem/automatically_open_created_scripts
String | docks/filesystem/other_file_extensions
String | docks/filesystem/textfile_extensions
int | docks/filesystem/thumbnail_size
float | docks/property_editor/auto_refresh_interval
float | docks/property_editor/subresource_hue_tint
bool | docks/scene_tree/accessibility_warnings
bool | docks/scene_tree/ask_before_deleting_related_animation_tracks
bool | docks/scene_tree/ask_before_revoking_unique_name
bool | docks/scene_tree/auto_expand_to_selected
bool | docks/scene_tree/center_node_on_reparent
bool | docks/scene_tree/hide_filtered_out_parents
bool | docks/scene_tree/start_create_dialog_fully_expanded
float | editors/2d/auto_resample_delay
Color | editors/2d/bone_color1
Color | editors/2d/bone_color2
Color | editors/2d/bone_ik_color
Color | editors/2d/bone_outline_color
float | editors/2d/bone_outline_size
Color | editors/2d/bone_selected_color
float | editors/2d/bone_width
Color | editors/2d/grid_color
Color | editors/2d/guides_color
Color | editors/2d/locked_selection_rectangle_color
float | editors/2d/ruler_width
Color | editors/2d/selection_rectangle_color
Color | editors/2d/smart_snapping_line_color
bool | editors/2d/use_integer_zoom_by_default
Color | editors/2d/viewport_border_color
float | editors/2d/zoom_speed_factor
Color | editors/3d/active_selection_box_color
float | editors/3d/default_fov
float | editors/3d/default_z_far
float | editors/3d/default_z_near
int | editors/3d/freelook/freelook_activation_modifier
float | editors/3d/freelook/freelook_base_speed
float | editors/3d/freelook/freelook_inertia
bool | editors/3d/freelook/freelook_invert_y_axis
int | editors/3d/freelook/freelook_navigation_scheme
float | editors/3d/freelook/freelook_sensitivity
bool | editors/3d/freelook/freelook_speed_zoom_link
float | editors/3d/grid_division_level_bias
int | editors/3d/grid_division_level_max
int | editors/3d/grid_division_level_min
int | editors/3d/grid_size
bool | editors/3d/grid_xy_plane
bool | editors/3d/grid_xz_plane
bool | editors/3d/grid_yz_plane
float | editors/3d/manipulator_gizmo_opacity
int | editors/3d/manipulator_gizmo_size
bool | editors/3d/navigation/emulate_3_button_mouse
bool | editors/3d/navigation/emulate_numpad
bool | editors/3d/navigation/invert_x_axis
bool | editors/3d/navigation/invert_y_axis
int | editors/3d/navigation/navigation_scheme
int | editors/3d/navigation/orbit_mouse_button
int | editors/3d/navigation/pan_mouse_button
bool | editors/3d/navigation/show_viewport_navigation_gizmo
bool | editors/3d/navigation/show_viewport_rotation_gizmo
bool | editors/3d/navigation/warped_mouse_panning
int | editors/3d/navigation/zoom_mouse_button
int | editors/3d/navigation/zoom_style
float | editors/3d/navigation_feel/angle_snap_threshold
float | editors/3d/navigation_feel/orbit_inertia
float | editors/3d/navigation_feel/orbit_sensitivity
float | editors/3d/navigation_feel/translation_inertia
float | editors/3d/navigation_feel/translation_sensitivity
float | editors/3d/navigation_feel/zoom_inertia
Color | editors/3d/primary_grid_color
int | editors/3d/primary_grid_steps
Color | editors/3d/secondary_grid_color
Color | editors/3d/selection_box_color
int | editors/3d/show_gizmo_during_rotation
float | editors/3d/view_plane_rotation_gizmo_scale
Color | editors/3d_gizmos/gizmo_colors/aabb
Color | editors/3d_gizmos/gizmo_colors/camera
Color | editors/3d_gizmos/gizmo_colors/csg
Color | editors/3d_gizmos/gizmo_colors/decal
Color | editors/3d_gizmos/gizmo_colors/fog_volume
Color | editors/3d_gizmos/gizmo_colors/gridmap_grid
Color | editors/3d_gizmos/gizmo_colors/ik_chain
Color | editors/3d_gizmos/gizmo_colors/instantiated
Color | editors/3d_gizmos/gizmo_colors/joint
Color | editors/3d_gizmos/gizmo_colors/joint_body_a
Color | editors/3d_gizmos/gizmo_colors/joint_body_b
Color | editors/3d_gizmos/gizmo_colors/lightmap_lines
Color | editors/3d_gizmos/gizmo_colors/lightprobe_lines
Color | editors/3d_gizmos/gizmo_colors/occluder
Color | editors/3d_gizmos/gizmo_colors/particle_attractor
Color | editors/3d_gizmos/gizmo_colors/particle_collision
Color | editors/3d_gizmos/gizmo_colors/particles
Color | editors/3d_gizmos/gizmo_colors/path_tilt
Color | editors/3d_gizmos/gizmo_colors/reflection_probe
Color | editors/3d_gizmos/gizmo_colors/selected_bone
Color | editors/3d_gizmos/gizmo_colors/skeleton
Color | editors/3d_gizmos/gizmo_colors/spring_bone_collision
Color | editors/3d_gizmos/gizmo_colors/spring_bone_inside_collision
Color | editors/3d_gizmos/gizmo_colors/spring_bone_joint
Color | editors/3d_gizmos/gizmo_colors/stream_player_3d
Color | editors/3d_gizmos/gizmo_colors/visibility_notifier
Color | editors/3d_gizmos/gizmo_colors/voxel_gi
float | editors/3d_gizmos/gizmo_settings/bone_axis_length
int | editors/3d_gizmos/gizmo_settings/bone_shape
float | editors/3d_gizmos/gizmo_settings/lightmap_gi_probe_size
float | editors/3d_gizmos/gizmo_settings/path3d_tilt_disk_size
bool | editors/3d_gizmos/gizmo_settings/show_collision_shapes_only_when_selected
bool | editors/animation/autorename_animation_tracks
bool | editors/animation/confirm_insert_track
float | editors/animation/default_animation_step
bool | editors/animation/default_create_bezier_tracks
bool | editors/animation/default_create_reset_tracks
bool | editors/animation/default_fps_compatibility
int | editors/animation/default_fps_mode
bool | editors/animation/insert_at_current_time
Color | editors/animation/onion_layers_future_color
Color | editors/animation/onion_layers_past_color
Color | editors/audio_buses/active_max_db_color
Color | editors/audio_buses/active_min_db_color
Color | editors/audio_buses/active_normalized_db_color
Color | editors/audio_buses/inactive_max_db_color
Color | editors/audio_buses/inactive_min_db_color
Color | editors/audio_buses/inactive_normalized_db_color
Color | editors/audio_buses/tint_over_color
Color | editors/audio_buses/tint_under_color
Color | editors/bone_mapper/handle_colors/error
Color | editors/bone_mapper/handle_colors/missing
Color | editors/bone_mapper/handle_colors/set
Color | editors/bone_mapper/handle_colors/unset
float | editors/grid_map/pick_distance
int | editors/grid_map/preview_size
int | editors/panning/2d_editor_pan_speed
int | editors/panning/2d_editor_panning_scheme
int | editors/panning/animation_editors_panning_scheme
bool | editors/panning/simple_panning
int | editors/panning/sub_editors_panning_scheme
bool | editors/panning/warped_mouse_panning
int | editors/panning/zoom_style
float | editors/polygon_editor/auto_bake_delay
int | editors/polygon_editor/point_grab_radius
bool | editors/polygon_editor/show_previous_outline
bool | editors/shader_editor/behavior/files/restore_shaders_on_load
bool | editors/tiles_editor/display_grid
Color | editors/tiles_editor/grid_color
bool | editors/tiles_editor/highlight_selected_layer
Color | editors/visual_editors/category_colors/color_color
Color | editors/visual_editors/category_colors/conditional_color
Color | editors/visual_editors/category_colors/input_color
Color | editors/visual_editors/category_colors/output_color
Color | editors/visual_editors/category_colors/particle_color
Color | editors/visual_editors/category_colors/scalar_color
Color | editors/visual_editors/category_colors/special_color
Color | editors/visual_editors/category_colors/textures_color
Color | editors/visual_editors/category_colors/transform_color
Color | editors/visual_editors/category_colors/utility_color
Color | editors/visual_editors/category_colors/vector_color
String | editors/visual_editors/color_theme
Color | editors/visual_editors/connection_colors/boolean_color
Color | editors/visual_editors/connection_colors/sampler_color
Color | editors/visual_editors/connection_colors/scalar_color
Color | editors/visual_editors/connection_colors/transform_color
Color | editors/visual_editors/connection_colors/vector2_color
Color | editors/visual_editors/connection_colors/vector3_color
Color | editors/visual_editors/connection_colors/vector4_color
int | editors/visual_editors/grid_pattern
float | editors/visual_editors/lines_curvature
float | editors/visual_editors/minimap_opacity
int | editors/visual_editors/visual_shader/port_preview_size
String | export/ssh/scp
String | export/ssh/ssh
String | filesystem/directories/autoscan_project_path
String | filesystem/directories/default_project_path
String | filesystem/external_programs/3d_model_editor
String | filesystem/external_programs/audio_editor
String | filesystem/external_programs/raster_image_editor
String | filesystem/external_programs/terminal_emulator
String | filesystem/external_programs/terminal_emulator_flags
String | filesystem/external_programs/vector_image_editor
int | filesystem/file_dialog/display_mode
bool | filesystem/file_dialog/show_hidden_files
int | filesystem/file_dialog/thumbnail_size
String | filesystem/file_server/password
int | filesystem/file_server/port
String | filesystem/import/blender/blender_path
int | filesystem/import/blender/rpc_port
float | filesystem/import/blender/rpc_server_uptime
String | filesystem/import/fbx/fbx2gltf_path
bool | filesystem/on_save/compress_binary_resources
bool | filesystem/on_save/safe_save_on_backup_then_rename
bool | filesystem/on_save/warn_on_saving_large_text_resources
int | filesystem/quick_open_dialog/default_display_mode
bool | filesystem/quick_open_dialog/enable_fuzzy_matching
bool | filesystem/quick_open_dialog/include_addons
bool | filesystem/quick_open_dialog/instant_preview
int | filesystem/quick_open_dialog/max_fuzzy_misses
int | filesystem/quick_open_dialog/max_results
bool | filesystem/quick_open_dialog/show_search_highlight
String | filesystem/tools/oidn/oidn_denoise_path
bool | input/buffering/agile_event_flushing
bool | input/buffering/use_accumulated_input
int | interface/accessibility/accessibility_support
bool | interface/accessibility/property_descriptions
int | interface/editor/appearance/accept_dialog_cancel_ok_buttons
bool | interface/editor/appearance/collapse_main_menu
float | interface/editor/appearance/custom_display_scale
int | interface/editor/appearance/display_scale
int | interface/editor/appearance/editor_screen
bool | interface/editor/appearance/expand_to_title
int | interface/editor/appearance/project_manager_screen
bool | interface/editor/appearance/show_renderer_selector
int | interface/editor/appearance/show_update_spinner
bool | interface/editor/appearance/use_embedded_menu
bool | interface/editor/appearance/use_native_file_dialogs
bool | interface/editor/behavior/automatically_open_screenshots
bool | interface/editor/behavior/import_resources_when_unfocused
bool | interface/editor/behavior/save_each_scene_on_quit
bool | interface/editor/behavior/save_on_focus_loss
bool | interface/editor/behavior/separate_distraction_mode
int | interface/editor/behavior/show_internal_errors_in_toast_notifications
bool | interface/editor/display/keep_screen_on
bool | interface/editor/display/single_window_mode
bool | interface/editor/display/update_continuously
int | interface/editor/display/vsync_mode
int | interface/editor/docks/bottom_dock_tab_style
int | interface/editor/docks/dock_tab_style
String | interface/editor/fonts/code_font
int | interface/editor/fonts/code_font_contextual_ligatures
String | interface/editor/fonts/code_font_custom_opentype_features
String | interface/editor/fonts/code_font_custom_variations
int | interface/editor/fonts/code_font_size
bool | interface/editor/fonts/font_allow_msdf
int | interface/editor/fonts/font_antialiasing
bool | interface/editor/fonts/font_disable_embedded_bitmaps
int | interface/editor/fonts/font_hinting
int | interface/editor/fonts/font_subpixel_positioning
String | interface/editor/fonts/main_font
String | interface/editor/fonts/main_font_bold
String | interface/editor/fonts/main_font_custom_opentype_features
int | interface/editor/fonts/main_font_size
bool | interface/editor/input/mouse_extra_buttons_navigate_history
int | interface/editor/input/tablet_driver
String | interface/editor/localization/editor_language
bool | interface/editor/localization/localize_settings
int | interface/editor/localization/ui_layout_direction
float | interface/editor/timers/dragging_hover_wait_seconds
int | interface/editor/timers/low_processor_mode_sleep_usec
int | interface/editor/timers/unfocused_low_processor_mode_sleep_usec
bool | interface/editors/derive_script_globals_by_name
bool | interface/inspector/auto_unfold_foreign_scenes
bool | interface/inspector/color_picker_show_intensity
int | interface/inspector/default_color_picker_mode
int | interface/inspector/default_color_picker_shape
float | interface/inspector/default_float_step
int | interface/inspector/default_property_name_style
bool | interface/inspector/delimitate_all_container_and_resources
bool | interface/inspector/disable_folding
float | interface/inspector/float_drag_speed
bool | interface/inspector/horizontal_vector2_editing
bool | interface/inspector/horizontal_vector_types_editing
float | interface/inspector/integer_drag_speed
int | interface/inspector/max_array_dictionary_items_per_page
int | interface/inspector/nested_color_mode
bool | interface/inspector/open_resources_in_current_inspector
PackedStringArray | interface/inspector/resources_to_open_in_new_inspector
bool | interface/inspector/show_low_level_opentype_features
bool | interface/multi_window/enable
bool | interface/multi_window/maximize_window
bool | interface/multi_window/restore_windows_on_load
bool | interface/scene_tabs/auto_select_current_scene_file
int | interface/scene_tabs/display_close_button
int | interface/scene_tabs/maximum_width
bool | interface/scene_tabs/restore_scenes_on_load
bool | interface/scene_tabs/show_script_button
bool | interface/scene_tabs/show_thumbnail_on_hover
Color | interface/theme/accent_color
int | interface/theme/additional_spacing
Color | interface/theme/base_color
int | interface/theme/base_spacing
int | interface/theme/border_size
String | interface/theme/color_preset
float | interface/theme/contrast
int | interface/theme/corner_radius
String | interface/theme/custom_theme
bool | interface/theme/draw_extra_borders
int | interface/theme/draw_relationship_lines
bool | interface/theme/follow_system_theme
int | interface/theme/icon_and_font_color
float | interface/theme/icon_saturation
float | interface/theme/relationship_line_opacity
String | interface/theme/spacing_preset
String | interface/theme/style
bool | interface/theme/use_monospace_font_for_editor_symbols
bool | interface/theme/use_system_accent_color
bool | interface/touchscreen/enable_long_press_as_right_click
bool | interface/touchscreen/enable_pan_and_scale_gestures
bool | interface/touchscreen/enable_touch_optimizations
bool | interface/touchscreen/haptic_on_long_press
float | interface/touchscreen/scale_gizmo_handles
int | interface/touchscreen/touch_actions_panel
int | network/connection/check_for_updates
int | network/connection/network_mode
String | network/debug/remote_host
int | network/debug/remote_port
String | network/http_proxy/host
int | network/http_proxy/port
bool | network/language_server/enable_smart_resolve
int | network/language_server/poll_limit_usec
String | network/language_server/remote_host
int | network/language_server/remote_port
bool | network/language_server/show_native_symbols_in_editor
bool | network/language_server/use_thread
String | network/tls/editor_tls_certificates
bool | network/tls/enable_tls_v1.3
String | project_manager/default_renderer
int | project_manager/directory_naming_convention
int | project_manager/sorting_order
bool | run/auto_save/save_before_running
int | run/bottom_panel/action_on_play
int | run/bottom_panel/action_on_stop
bool | run/output/always_clear_output_on_play
int | run/output/font_size
int | run/output/max_lines
bool | run/platforms/linuxbsd/prefer_wayland
int | run/window_placement/android_window
int | run/window_placement/game_embed_mode
int | run/window_placement/rect
Vector2 | run/window_placement/rect_custom_position
int | run/window_placement/screen
bool | text_editor/appearance/caret/caret_blink
float | text_editor/appearance/caret/caret_blink_interval
bool | text_editor/appearance/caret/highlight_all_occurrences
bool | text_editor/appearance/caret/highlight_current_line
int | text_editor/appearance/caret/type
bool | text_editor/appearance/drag_and_drop_info/show_drag_and_drop_info
bool | text_editor/appearance/enable_inline_color_picker
int | text_editor/appearance/guidelines/line_length_guideline_hard_column
int | text_editor/appearance/guidelines/line_length_guideline_soft_column
bool | text_editor/appearance/guidelines/show_line_length_guidelines
bool | text_editor/appearance/gutters/highlight_type_safe_lines
bool | text_editor/appearance/gutters/line_numbers_zero_padded
bool | text_editor/appearance/gutters/show_info_gutter
bool | text_editor/appearance/gutters/show_line_numbers
int | text_editor/appearance/lines/autowrap_mode
bool | text_editor/appearance/lines/code_folding
int | text_editor/appearance/lines/word_wrap
int | text_editor/appearance/minimap/minimap_width
bool | text_editor/appearance/minimap/show_minimap
bool | text_editor/appearance/whitespace/draw_spaces
bool | text_editor/appearance/whitespace/draw_tabs
int | text_editor/appearance/whitespace/line_spacing
bool | text_editor/behavior/documentation/enable_tooltips
bool | text_editor/behavior/files/auto_reload_and_parse_scripts_on_save
bool | text_editor/behavior/files/auto_reload_scripts_on_external_change
int | text_editor/behavior/files/autosave_interval_secs
bool | text_editor/behavior/files/convert_indent_on_save
bool | text_editor/behavior/files/drop_preload_resources_as_uid
bool | text_editor/behavior/files/open_dominant_script_on_scene_change
bool | text_editor/behavior/files/restore_scripts_on_load
bool | text_editor/behavior/files/trim_final_newlines_on_save
bool | text_editor/behavior/files/trim_trailing_whitespace_on_save
bool | text_editor/behavior/general/empty_selection_clipboard
bool | text_editor/behavior/indent/auto_indent
bool | text_editor/behavior/indent/indent_wrapped_lines
int | text_editor/behavior/indent/size
int | text_editor/behavior/indent/type
String | text_editor/behavior/navigation/custom_word_separators
bool | text_editor/behavior/navigation/drag_and_drop_selection
bool | text_editor/behavior/navigation/move_caret_on_right_click
bool | text_editor/behavior/navigation/open_script_when_connecting_signal_to_existing_method
bool | text_editor/behavior/navigation/scroll_past_end_of_file
bool | text_editor/behavior/navigation/smooth_scrolling
bool | text_editor/behavior/navigation/stay_in_script_editor_on_node_selected
bool | text_editor/behavior/navigation/use_custom_word_separators
bool | text_editor/behavior/navigation/use_default_word_separators
int | text_editor/behavior/navigation/v_scroll_speed
bool | text_editor/completion/add_node_path_literals
bool | text_editor/completion/add_string_name_literals
bool | text_editor/completion/add_type_hints
bool | text_editor/completion/auto_brace_complete
float | text_editor/completion/code_complete_delay
bool | text_editor/completion/code_complete_enabled
bool | text_editor/completion/colorize_suggestions
bool | text_editor/completion/complete_file_paths
float | text_editor/completion/idle_parse_delay
float | text_editor/completion/idle_parse_delay_with_errors_found
bool | text_editor/completion/put_callhint_tooltip_below_current_line
bool | text_editor/completion/use_single_quotes
String | text_editor/external/exec_flags
String | text_editor/external/exec_path
bool | text_editor/external/use_external_editor
int | text_editor/help/class_reference_examples
int | text_editor/help/help_font_size
int | text_editor/help/help_source_font_size
int | text_editor/help/help_title_font_size
bool | text_editor/help/show_help_index
bool | text_editor/help/sort_functions_alphabetically
bool | text_editor/script_list/group_help_pages
bool | text_editor/script_list/highlight_scene_scripts
int | text_editor/script_list/list_script_names_as
bool | text_editor/script_list/script_temperature_enabled
int | text_editor/script_list/script_temperature_history_size
bool | text_editor/script_list/show_members_overview
bool | text_editor/script_list/sort_members_outline_alphabetically
int | text_editor/script_list/sort_scripts_by
String | text_editor/theme/color_theme
Color | text_editor/theme/highlighting/background_color
Color | text_editor/theme/highlighting/base_type_color
Color | text_editor/theme/highlighting/bookmark_color
Color | text_editor/theme/highlighting/brace_mismatch_color
Color | text_editor/theme/highlighting/breakpoint_color
Color | text_editor/theme/highlighting/caret_background_color
Color | text_editor/theme/highlighting/caret_color
Color | text_editor/theme/highlighting/code_folding_color
Color | text_editor/theme/highlighting/comment_color
Color | text_editor/theme/highlighting/comment_markers/critical_color
String | text_editor/theme/highlighting/comment_markers/critical_list
Color | text_editor/theme/highlighting/comment_markers/notice_color
String | text_editor/theme/highlighting/comment_markers/notice_list
Color | text_editor/theme/highlighting/comment_markers/warning_color
String | text_editor/theme/highlighting/comment_markers/warning_list
Color | text_editor/theme/highlighting/completion_background_color
Color | text_editor/theme/highlighting/completion_existing_color
Color | text_editor/theme/highlighting/completion_font_color
Color | text_editor/theme/highlighting/completion_scroll_color
Color | text_editor/theme/highlighting/completion_scroll_hovered_color
Color | text_editor/theme/highlighting/completion_selected_color
Color | text_editor/theme/highlighting/control_flow_keyword_color
Color | text_editor/theme/highlighting/current_line_color
Color | text_editor/theme/highlighting/doc_comment_color
Color | text_editor/theme/highlighting/engine_type_color
Color | text_editor/theme/highlighting/executing_line_color
Color | text_editor/theme/highlighting/folded_code_region_color
Color | text_editor/theme/highlighting/function_color
Color | text_editor/theme/highlighting/gdscript/annotation_color
Color | text_editor/theme/highlighting/gdscript/function_definition_color
Color | text_editor/theme/highlighting/gdscript/global_function_color
Color | text_editor/theme/highlighting/gdscript/node_path_color
Color | text_editor/theme/highlighting/gdscript/node_reference_color
Color | text_editor/theme/highlighting/gdscript/string_name_color
Color | text_editor/theme/highlighting/keyword_color
Color | text_editor/theme/highlighting/line_length_guideline_color
Color | text_editor/theme/highlighting/line_number_color
Color | text_editor/theme/highlighting/mark_color
Color | text_editor/theme/highlighting/member_variable_color
Color | text_editor/theme/highlighting/number_color
Color | text_editor/theme/highlighting/safe_line_number_color
Color | text_editor/theme/highlighting/search_result_border_color
Color | text_editor/theme/highlighting/search_result_color
Color | text_editor/theme/highlighting/selection_color
Color | text_editor/theme/highlighting/string_color
Color | text_editor/theme/highlighting/string_placeholder_color
Color | text_editor/theme/highlighting/symbol_color
Color | text_editor/theme/highlighting/text_color
Color | text_editor/theme/highlighting/text_selected_color
Color | text_editor/theme/highlighting/user_type_color
Color | text_editor/theme/highlighting/warning_color
Color | text_editor/theme/highlighting/word_highlighted_color
String | version_control/ssh_private_key_path
String | version_control/ssh_public_key_path
String | version_control/username

## Methods

void | add_property_info(info: Dictionary)
void | add_shortcut(path: String, shortcut: Shortcut)
bool | check_changed_settings_in_group(setting_prefix: String) const
void | erase(property: String)
PackedStringArray | get_changed_settings() const
PackedStringArray | get_favorites() const
Variant | get_project_metadata(section: String, key: String, default: Variant = null) const
PackedStringArray | get_recent_dirs() const
Variant | get_setting(name: String) const
Shortcut | get_shortcut(path: String) const
PackedStringArray | get_shortcut_list()
bool | has_setting(name: String) const
bool | has_shortcut(path: String) const
bool | is_shortcut(path: String, event: InputEvent) const
void | mark_setting_changed(setting: String)
void | remove_shortcut(path: String)
void | set_builtin_action_override(name: String, actions_list: Array[InputEvent])
void | set_favorites(dirs: PackedStringArray)
void | set_initial_value(name: StringName, value: Variant, update_current: bool)
void | set_project_metadata(section: String, key: String, data: Variant)
void | set_recent_dirs(dirs: PackedStringArray)
void | set_setting(name: String, value: Variant)

---

## Signals

settings_changed() 

Emitted after any editor setting has changed.

---

## Constants

NOTIFICATION_EDITOR_SETTINGS_CHANGED = 10000 

Emitted after any editor setting has changed. It's used by various editor plugins to update their visuals on theme changes or logic on configuration changes.

---

## Property Descriptions

Dictionary asset_store/available_urls 

A list of the available URLs that can be chosen in the Asset Store to fetch asset data. With the key being the name, and the value being the URL.

---

bool asset_store/use_threads 

If true, the Asset Store uses multiple threads for its HTTP requests. This prevents the Asset Store from blocking the main thread for every loaded asset.

---

bool debugger/auto_switch_to_remote_scene_tree 

If true, automatically switches to the Remote scene tree when running the project from the editor. If false, stays on the Local scene tree when running the project from the editor.

Warning: Enabling this setting can cause stuttering when running a project with a large amount of nodes (typically a few thousands of nodes or more), even if the editor window isn't focused. This is due to the remote scene tree being updated every second regardless of whether the editor is focused.

---

bool debugger/auto_switch_to_stack_trace 

If true, automatically switches to the Stack Trace panel when the debugger hits a breakpoint or steps.

---

int debugger/max_node_selection 

The limit of how many remote nodes can be selected at once.

Warning: Increasing this value is not recommended, as selecting too many can make the editing and inspection of remote properties unreliable.

---

bool debugger/profile_native_calls 

If true, enables collection of profiling data from non-GDScript Godot functions, such as engine class methods. Enabling this slows execution while profiling further.

---

int debugger/profiler_frame_history_size 

The size of the profiler's frame history. The default value (3600) allows seeing up to 60 seconds of profiling if the project renders at a constant 60 FPS. Higher values allow viewing longer periods of profiling in the graphs, especially when the project is running at high framerates.

---

int debugger/profiler_frame_max_functions 

The maximum number of script functions that can be displayed per frame in the profiler. If there are more script functions called in a given profiler frame, these functions will be discarded from the profiling results entirely.

Note: This setting is only read when the profiler is first started, so changing it during profiling will have no effect.

---

int debugger/profiler_target_fps 

The target frame rate shown in the visual profiler graph, in frames per second.

---

float debugger/remote_inspect_refresh_interval 

The refresh interval for the remote inspector's properties (in seconds). Lower values are more reactive, but may cause stuttering while the project is running from the editor and the Remote scene tree is selected in the Scene tree dock.

---

float debugger/remote_scene_tree_refresh_interval 

The refresh interval for the remote scene tree (in seconds). Lower values are more reactive, but may cause stuttering while the project is running from the editor and the Remote scene tree is selected in the Scene tree dock.

---

bool docks/filesystem/always_show_folders 

If true, displays folders in the FileSystem dock's bottom pane when split mode is enabled. If false, only files will be displayed in the bottom pane. Split mode can be toggled by pressing the icon next to the res:// folder path.

Note: This setting has no effect when split mode is disabled (which is the default).

---

bool docks/filesystem/ask_before_moving_files 

If true, displays a confirmation dialog when moving or duplicating items in the FileSystem dock. This dialog can also be bypassed by holding Shift.

---

bool docks/filesystem/automatically_open_created_scripts 

If true, scripts created in FileSystem dock will be automatically edited.

---

String docks/filesystem/other_file_extensions 

A comma separated list of unsupported file extensions to show in the FileSystem dock, e.g. "ico,icns".

---

String docks/filesystem/textfile_extensions 

A comma separated list of file extensions to consider as editable text files in the FileSystem dock (by double-clicking on the files), e.g. "txt,md,cfg,ini,log,json,yml,yaml,toml,xml".

---

int docks/filesystem/thumbnail_size 

The thumbnail size to use in the FileSystem dock (in pixels). See also filesystem/file_dialog/thumbnail_size.

---

float docks/property_editor/auto_refresh_interval 

The refresh interval to use for the Inspector dock's properties. The effect of this setting is mainly noticeable when adjusting gizmos in the 2D/3D editor and looking at the inspector at the same time. Lower values make the inspector refresh more often, but take up more CPU time.

---

float docks/property_editor/subresource_hue_tint 

The tint intensity to use for the subresources background in the Inspector dock. The tint is used to distinguish between different subresources in the inspector. Higher values result in a more noticeable background color difference.

---

bool docks/scene_tree/accessibility_warnings 

If true, accessibility related warnings are displayed alongside other configuration warnings.

---

bool docks/scene_tree/ask_before_deleting_related_animation_tracks 

If true, when a node is deleted with animation tracks referencing it, a confirmation dialog appears before the tracks are deleted. The dialog will appear even when using the "Delete (No Confirm)" shortcut.

---

bool docks/scene_tree/ask_before_revoking_unique_name 

If true, displays a confirmation dialog after left-clicking the "percent" icon next to a node name in the Scene tree dock. When clicked, this icon revokes the node's scene-unique name, which can impact the behavior of scripts that rely on this scene-unique name due to identifiers not being found anymore.

---

bool docks/scene_tree/auto_expand_to_selected 

If true, the scene tree dock will automatically unfold nodes when a node that has folded parents is selected.

---

bool docks/scene_tree/center_node_on_reparent 

If true, new node created when reparenting node(s) will be positioned at the average position of the selected node(s).

---

bool docks/scene_tree/hide_filtered_out_parents 

If true, the scene tree dock will only show nodes that match the filter, without showing parents that don't. This settings can also be changed in the Scene dock's top menu.

---

bool docks/scene_tree/start_create_dialog_fully_expanded 

If true, the Create dialog (Create New Node/Create New Resource) will start with all its sections expanded. Otherwise, sections will be collapsed until the user starts searching (which will automatically expand sections as needed).

---

float editors/2d/auto_resample_delay 

Delay time for automatic resampling in the 2D editor (in seconds).

---

Color editors/2d/bone_color1 

The "start" stop of the color gradient to use for bones in the 2D skeleton editor.

---

Color editors/2d/bone_color2 

The "end" stop of the color gradient to use for bones in the 2D skeleton editor.

---

Color editors/2d/bone_ik_color 

The color to use for inverse kinematics-enabled bones in the 2D skeleton editor.

---

Color editors/2d/bone_outline_color 

The outline color to use for non-selected bones in the 2D skeleton editor. See also editors/2d/bone_selected_color.

---

float editors/2d/bone_outline_size 

The outline size in the 2D skeleton editor (in pixels). See also editors/2d/bone_width.

Note: Changes to this value only apply after modifying a Bone2D node in any way, or closing and reopening the scene.

---

Color editors/2d/bone_selected_color 

The color to use for selected bones in the 2D skeleton editor. See also editors/2d/bone_outline_color.

---

float editors/2d/bone_width 

The bone width in the 2D skeleton editor (in pixels). See also editors/2d/bone_outline_size.

Note: Changes to this value only apply after modifying a Bone2D node in any way, or closing and reopening the scene.

---

Color editors/2d/grid_color 

The grid color to use in the 2D editor.

---

Color editors/2d/guides_color 

The guides color to use in the 2D editor. Guides can be created by dragging the mouse cursor from the rulers.

---

Color editors/2d/locked_selection_rectangle_color 

The color to use for the selection rectangle that surrounds selected locked nodes in the 2D editor viewport.

---

float editors/2d/ruler_width 

The thickness of the coordinate ruler in the 2D editor. Increasing this will also increase the size of the ruler font, improving readability when using a lower editor scale. The editor may force a minimum size to keep the ruler numbers legible.

---

Color editors/2d/selection_rectangle_color 

The color to use for the selection rectangle outlines that surrounds selected nodes in the 2D editor viewport.

---

Color editors/2d/smart_snapping_line_color 

The color to use when drawing smart snapping lines in the 2D editor. The smart snapping lines will automatically display when moving 2D nodes if smart snapping is enabled in the Snapping Options menu at the top of the 2D editor viewport.

---

bool editors/2d/use_integer_zoom_by_default 

If true, the 2D editor will snap to integer zoom values when not holding the Alt key. If false, this behavior is swapped.

---

Color editors/2d/viewport_border_color 

The color of the viewport border in the 2D editor. This border represents the viewport's size at the base resolution defined in the Project Settings. Objects placed outside this border will not be visible unless a Camera2D node is used, or unless the window is resized and the stretch mode is set to disabled.

---

float editors/2d/zoom_speed_factor 

The factor to use when zooming in or out in the 2D editor. For example, 1.1 will zoom in by 10% with every step. If set to 2.0, zooming will only cycle through powers of two.

---

Color editors/3d/active_selection_box_color 

The color to use for the active selection box that surrounds selected nodes in the 3D editor viewport.

Note: The term "active" indicates that this object is the primary selection used as the basis for certain operations. This is the last selected Node3D, which can be reordered with Shift + Left mouse button.

---

float editors/3d/default_fov 

The default camera vertical field of view to use in the 3D editor (in degrees). The camera field of view can be adjusted on a per-scene basis using the View menu at the top of the 3D editor. If a scene had its camera field of view adjusted using the View menu, this setting is ignored in the scene in question. This setting is also ignored while a Camera3D node is being previewed in the editor.

Note: The editor camera always uses the Keep Height aspect mode.

---

float editors/3d/default_z_far 

The default camera far clip distance to use in the 3D editor (in degrees). Higher values make it possible to view objects placed further away from the camera, at the cost of lower precision in the depth buffer (which can result in visible Z-fighting in the distance). The camera far clip distance can be adjusted on a per-scene basis using the View menu at the top of the 3D editor. If a scene had its camera far clip distance adjusted using the View menu, this setting is ignored in the scene in question. This setting is also ignored while a Camera3D node is being previewed in the editor.

---

float editors/3d/default_z_near 

The default camera near clip distance to use in the 3D editor (in degrees). Lower values make it possible to view objects placed closer to the camera, at the cost of lower precision in the depth buffer (which can result in visible Z-fighting in the distance). The camera near clip distance can be adjusted on a per-scene basis using the View menu at the top of the 3D editor. If a scene had its camera near clip distance adjusted using the View menu, this setting is ignored in the scene in question. This setting is also ignored while a Camera3D node is being previewed in the editor.

---

int editors/3d/freelook/freelook_activation_modifier 

The modifier key to use to enable freelook in the 3D editor (on top of pressing the right mouse button).

Note: Regardless of this setting, the freelook toggle keyboard shortcut (Shift + F by default) is always available.

Note: On certain window managers on Linux, the Alt key will be intercepted by the window manager when clicking a mouse button at the same time. This means Godot will not see the modifier key as being pressed.

---

float editors/3d/freelook/freelook_base_speed 

The base 3D freelook speed in units per second. This can be adjusted by using the mouse wheel while in freelook mode, or by holding down the "fast" or "slow" modifier keys (Shift and Alt by default, respectively).

---

float editors/3d/freelook/freelook_inertia 

The inertia of the 3D freelook camera. Higher values make the camera start and stop slower, which looks smoother but adds latency.

---

bool editors/3d/freelook/freelook_invert_y_axis 

If true, invert the vertical mouse axis when using freelook mode in the 3D editor.

---

int editors/3d/freelook/freelook_navigation_scheme 

The navigation scheme to use when freelook is enabled in the 3D editor. Some of the navigation schemes below may be more convenient when designing specific levels in the 3D editor.

- Default: The "Freelook Forward", "Freelook Backward", "Freelook Up" and "Freelook Down" keys will move relative to the camera, taking its pitch angle into account for the movement.
- Partially Axis-Locked: The "Freelook Forward" and "Freelook Backward" keys will move relative to the camera, taking its pitch angle into account for the movement. The "Freelook Up" and "Freelook Down" keys will move in an "absolute" manner, not taking the camera's pitch angle into account for the movement.
- Fully Axis-Locked: The "Freelook Forward", "Freelook Backward", "Freelook Up" and "Freelook Down" keys will move in an "absolute" manner, not taking the camera's pitch angle into account for the movement.

See also editors/3d/navigation/navigation_scheme.

---

float editors/3d/freelook/freelook_sensitivity 

The mouse sensitivity to use while freelook mode is active in the 3D editor. See also editors/3d/navigation_feel/orbit_sensitivity.

---

bool editors/3d/freelook/freelook_speed_zoom_link 

If true, freelook speed is linked to the zoom value used in the camera orbit mode in the 3D editor.

---

float editors/3d/grid_division_level_bias 

The grid division bias to use in the 3D editor. Negative values will cause small grid divisions to appear earlier, whereas positive values will cause small grid divisions to appear later.

---

int editors/3d/grid_division_level_max 

The largest grid division to use in the 3D editor. Together with editors/3d/primary_grid_steps, this determines how large the grid divisions can be. The grid divisions will not be able to get larger than primary_grid_steps ^ grid_division_level_max units. By default, when editors/3d/primary_grid_steps is 8, this means grid divisions cannot get larger than 64 units each (so primary grid lines are 512 units apart), no matter how far away the camera is from the grid.

---

int editors/3d/grid_division_level_min 

The smallest grid division to use in the 3D editor. Together with editors/3d/primary_grid_steps, this determines how small the grid divisions can be. The grid divisions will not be able to get smaller than primary_grid_steps ^ grid_division_level_min units. By default, this means grid divisions cannot get smaller than 1 unit each, no matter how close the camera is from the grid.

---

int editors/3d/grid_size 

The grid size in units. Higher values prevent the grid from appearing "cut off" at certain angles, but make the grid more demanding to render. Depending on the camera's position, the grid may not be fully visible since a shader is used to fade it progressively.

---

bool editors/3d/grid_xy_plane 

If true, renders the grid on the XY plane in perspective view. This can be useful for 3D side-scrolling games.

---

bool editors/3d/grid_xz_plane 

If true, renders the grid on the XZ plane in perspective view.

---

bool editors/3d/grid_yz_plane 

If true, renders the grid on the YZ plane in perspective view. This can be useful for 3D side-scrolling games.

---

float editors/3d/manipulator_gizmo_opacity 

Opacity of the default gizmo for moving, rotating, and scaling 3D nodes.

---

int editors/3d/manipulator_gizmo_size 

Size of the default gizmo for moving, rotating, and scaling 3D nodes.

---

bool editors/3d/navigation/emulate_3_button_mouse 

If true, enables 3-button mouse emulation mode. This is useful on laptops when using a trackpad.

When 3-button mouse emulation mode is enabled, the pan, zoom and orbit modifiers can always be used in the 3D editor viewport, even when not holding down any mouse button.

---

bool editors/3d/navigation/emulate_numpad 

If true, allows using the top row 0-9 keys to function as their equivalent numpad keys for 3D editor navigation. This should be enabled on keyboards that have no numeric keypad available.

---

bool editors/3d/navigation/invert_x_axis 

If true, invert the horizontal mouse axis when panning or orbiting in the 3D editor. This setting does not apply to freelook mode.

---

bool editors/3d/navigation/invert_y_axis 

If true, invert the vertical mouse axis when panning or orbiting in the 3D editor.

---

int editors/3d/navigation/navigation_scheme 

The navigation scheme preset to use in the 3D editor. Changing this setting will affect the mouse button and modifier keys used to navigate the 3D editor viewport.

All schemes can use Mouse wheel to zoom.

- Godot: Middle mouse button to orbit. Shift + Middle mouse button to pan. Ctrl + Middle mouse button to zoom.
- Maya: Alt + Left mouse button to orbit. Middle mouse button to pan, Shift + Middle mouse button to pan 10 times faster. Alt + Right mouse button to zoom.
- Modo: Alt + Left mouse button to orbit. Alt + Shift + Left mouse button to pan. Ctrl + Alt + Left mouse button to zoom.
- Tablet/Trackpad: Alt to orbit. Shift to pan. Ctrl to zoom. Enables 3-button mouse emulation mode.

See also editors/3d/navigation/orbit_mouse_button, editors/3d/navigation/pan_mouse_button, editors/3d/navigation/zoom_mouse_button, editors/3d/freelook/freelook_navigation_scheme, and editors/3d/navigation/emulate_3_button_mouse.

Note: On certain window managers on Linux, the Alt key will be intercepted by the window manager when clicking a mouse button at the same time. This means Godot will not see the modifier key as being pressed.

---

int editors/3d/navigation/orbit_mouse_button 

The mouse button that needs to be held down to orbit in the 3D editor viewport.

---

int editors/3d/navigation/pan_mouse_button 

The mouse button that needs to be held down to pan in the 3D editor viewport.

---

bool editors/3d/navigation/show_viewport_navigation_gizmo 

If true, shows gizmos for moving and rotating the camera in the bottom corners of the 3D editor's viewport. Useful for devices that use touch screen.

---

bool editors/3d/navigation/show_viewport_rotation_gizmo 

If true, shows a small orientation gizmo in the top-right corner of the 3D editor's viewports.

---

bool editors/3d/navigation/warped_mouse_panning 

If true, warps the mouse around the 3D viewport while panning in the 3D editor. This makes it possible to pan over a large area without having to exit panning and adjust the mouse cursor.

---

int editors/3d/navigation/zoom_mouse_button 

The mouse button that needs to be held down to zoom in the 3D editor viewport.

---

int editors/3d/navigation/zoom_style 

The mouse cursor movement direction to use when zooming by moving the mouse. This does not affect zooming with the mouse wheel.

---

float editors/3d/navigation_feel/angle_snap_threshold 

The angle threshold for snapping camera rotation to 45-degree angles while orbiting with Alt held.

---

float editors/3d/navigation_feel/orbit_inertia 

The inertia to use when orbiting in the 3D editor. Higher values make the camera start and stop slower, which looks smoother but adds latency.

---

float editors/3d/navigation_feel/orbit_sensitivity 

The mouse sensitivity to use when orbiting in the 3D editor. See also editors/3d/freelook/freelook_sensitivity.

---

float editors/3d/navigation_feel/translation_inertia 

The inertia to use when panning in the 3D editor. Higher values make the camera start and stop slower, which looks smoother but adds latency.

---

float editors/3d/navigation_feel/translation_sensitivity 

The mouse sensitivity to use when panning in the 3D editor.

---

float editors/3d/navigation_feel/zoom_inertia 

The inertia to use when zooming in the 3D editor. Higher values make the camera start and stop slower, which looks smoother but adds latency.

---

Color editors/3d/primary_grid_color 

The color to use for the primary 3D grid. The color's alpha channel affects the grid's opacity.

---

int editors/3d/primary_grid_steps 

If set above 0, where a primary grid line should be drawn. By default, primary lines are configured to be more visible than secondary lines. This helps with measurements in the 3D editor. See also editors/3d/primary_grid_color and editors/3d/secondary_grid_color.

---

Color editors/3d/secondary_grid_color 

The color to use for the secondary 3D grid. This is generally a less visible color than editors/3d/primary_grid_color. The color's alpha channel affects the grid's opacity.

---

Color editors/3d/selection_box_color 

The color to use for the selection box that surrounds selected nodes in the 3D editor viewport.

---

int editors/3d/show_gizmo_during_rotation 

If checked, the transform gizmo remains visible during rotation in that transform mode.

---

float editors/3d/view_plane_rotation_gizmo_scale 

The scale of the outer circle of the rotation gizmo as view plane rotation in the 3D editor. If set to 2.0, the outer circle has twice the radius of the XYZ rotation gizmo sphere.

---

Color editors/3d_gizmos/gizmo_colors/aabb 

The color to use for the AABB gizmo that displays the GeometryInstance3D's custom AABB.

---

Color editors/3d_gizmos/gizmo_colors/camera 

The 3D editor gizmo color for Camera3Ds.

---

Color editors/3d_gizmos/gizmo_colors/csg 

The 3D editor gizmo color for CSG nodes (such as CSGShape3D or CSGBox3D).

---

Color editors/3d_gizmos/gizmo_colors/decal 

The 3D editor gizmo color for Decal nodes.

---

Color editors/3d_gizmos/gizmo_colors/fog_volume 

The 3D editor gizmo color for FogVolume nodes.

---

Color editors/3d_gizmos/gizmo_colors/gridmap_grid 

The 3D editor gizmo color for the GridMap grid.

---

Color editors/3d_gizmos/gizmo_colors/ik_chain 

The 3D editor gizmo color for the IKModifier3D guides.

---

Color editors/3d_gizmos/gizmo_colors/instantiated 

The color override to use for 3D editor gizmos if the Node3D in question is part of an instantiated scene file (from the perspective of the current scene).

---

Color editors/3d_gizmos/gizmo_colors/joint 

The 3D editor gizmo color for Joint3Ds and PhysicalBone3Ds.

---

Color editors/3d_gizmos/gizmo_colors/joint_body_a 

Color for representing Joint3D.node_a for some Joint3D types.

---

Color editors/3d_gizmos/gizmo_colors/joint_body_b 

Color for representing Joint3D.node_b for some Joint3D types.

---

Color editors/3d_gizmos/gizmo_colors/lightmap_lines 

Color of lines displayed in baked LightmapGI node's grid.

---

Color editors/3d_gizmos/gizmo_colors/lightprobe_lines 

The 3D editor gizmo color used for LightmapProbe nodes.

---

Color editors/3d_gizmos/gizmo_colors/occluder 

The 3D editor gizmo color used for OccluderInstance3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/particle_attractor 

The 3D editor gizmo color used for GPUParticlesAttractor3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/particle_collision 

The 3D editor gizmo color used for GPUParticlesCollision3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/particles 

The 3D editor gizmo color used for CPUParticles3D and GPUParticles3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/path_tilt 

The 3D editor gizmo color used for Path3D tilt circles, which indicate the direction the Curve3D is tilted towards.

---

Color editors/3d_gizmos/gizmo_colors/reflection_probe 

The 3D editor gizmo color used for ReflectionProbe nodes.

---

Color editors/3d_gizmos/gizmo_colors/selected_bone 

The 3D editor gizmo color used for the currently selected Skeleton3D bone.

---

Color editors/3d_gizmos/gizmo_colors/skeleton 

The 3D editor gizmo color used for Skeleton3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/spring_bone_collision 

The 3D editor gizmo color used for SpringBoneCollision3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/spring_bone_inside_collision 

The 3D editor gizmo color used for SpringBoneCollision3D nodes with inside mode.

---

Color editors/3d_gizmos/gizmo_colors/spring_bone_joint 

The 3D editor gizmo color used for SpringBoneSimulator3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/stream_player_3d 

The 3D editor gizmo color used for AudioStreamPlayer3D's emission angle.

---

Color editors/3d_gizmos/gizmo_colors/visibility_notifier 

The 3D editor gizmo color used for VisibleOnScreenNotifier3D and VisibleOnScreenEnabler3D nodes.

---

Color editors/3d_gizmos/gizmo_colors/voxel_gi 

The 3D editor gizmo color used for VoxelGI nodes.

---

float editors/3d_gizmos/gizmo_settings/bone_axis_length 

The length of Skeleton3D bone gizmos in the 3D editor.

---

int editors/3d_gizmos/gizmo_settings/bone_shape 

The shape of Skeleton3D bone gizmos in the 3D editor. Wire is a thin line, while Octahedron is a set of lines that represent a thicker hollow line pointing in a specific direction (similar to most 3D animation software).

---

float editors/3d_gizmos/gizmo_settings/lightmap_gi_probe_size 

Size of probe gizmos displayed when editing LightmapGI and LightmapProbe nodes. Setting this to 0.0 will hide the probe spheres of LightmapGI and wireframes of LightmapProbe nodes, but will keep the wireframes linking probes from LightmapGI and billboard icons from LightmapProbe intact.

---

float editors/3d_gizmos/gizmo_settings/path3d_tilt_disk_size 

Size of the disk gizmo displayed when editing Path3D's tilt handles.

---

bool editors/3d_gizmos/gizmo_settings/show_collision_shapes_only_when_selected 

If true, collision shapes in the 3D editor are visible only when selected. If false, collision shapes are always visible.

---

bool editors/animation/autorename_animation_tracks 

If true, automatically updates animation tracks' target paths when renaming or reparenting nodes in the Scene tree dock.

---

bool editors/animation/confirm_insert_track 

If true, display a confirmation dialog when adding a new track to an animation by pressing the "key" icon next to a property. Holding Shift will bypass the dialog.

If false, the behavior is reversed, i.e. the dialog only appears when Shift is held.

---

float editors/animation/default_animation_step 

Default step used when creating a new Animation in the Animation bottom panel. Only affects the first animation created in the AnimationPlayer. By default, other newly created animations will use the step from the previous ones.

This value is always expressed in seconds. If you want e.g. 10 FPS to be the default, you need to set the default step to 0.1.

---

bool editors/animation/default_create_bezier_tracks 

If true, create a Bezier track instead of a standard track when pressing the "key" icon next to a property. Bezier tracks provide more control over animation curves, but are more difficult to adjust quickly.

---

bool editors/animation/default_create_reset_tracks 

If true, create a RESET track when creating a new animation track. This track can be used to restore the animation to a "default" state.

---

bool editors/animation/default_fps_compatibility 

Controls whether AnimationPlayer will apply snapping to nearest integer FPS when snapping is in Seconds mode. The option is remembered locally for a scene and this option only determines the default value when scene doesn't have local state yet.

---

int editors/animation/default_fps_mode 

Default step mode for AnimationPlayer (seconds or FPS). The option is remembered locally for a scene and this option only determines the default value when scene doesn't have local state yet.

---

bool editors/animation/insert_at_current_time 

If true, animation keys and markers are inserted at the current time in the animation.

If false, they are inserted at the mouse cursor's position.

---

Color editors/animation/onion_layers_future_color 

The modulate color to use for "future" frames displayed in the animation editor's onion skinning feature.

---

Color editors/animation/onion_layers_past_color 

The modulate color to use for "past" frames displayed in the animation editor's onion skinning feature.

---

Color editors/audio_buses/active_max_db_color 

The color at the top of the VU meter gradient when it is active.

---

Color editors/audio_buses/active_min_db_color 

The color at the bottom of the VU meter gradient when it is active.

---

Color editors/audio_buses/active_normalized_db_color 

The color at 0 dB of the VU meter gradient when it is active.

---

Color editors/audio_buses/inactive_max_db_color 

The color at the top of the VU meter gradient when it is inactive.

---

Color editors/audio_buses/inactive_min_db_color 

The color at the bottom of the VU meter gradient when it is inactive.

---

Color editors/audio_buses/inactive_normalized_db_color 

The color at 0 dB of the VU meter gradient when it is inactive.

---

Color editors/audio_buses/tint_over_color 

The multiplier color for the VU meter gradient when it is inactive.

---

Color editors/audio_buses/tint_under_color 

The multiplier color for the VU meter gradient where audio is not reaching.

---

Color editors/bone_mapper/handle_colors/error 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Color editors/bone_mapper/handle_colors/missing 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Color editors/bone_mapper/handle_colors/set 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Color editors/bone_mapper/handle_colors/unset 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float editors/grid_map/pick_distance 

The maximum distance at which tiles can be placed on a GridMap, relative to the camera position (in 3D units).

---

int editors/grid_map/preview_size 

Texture size of mesh previews generated for GridMap's MeshLibrary.

---

int editors/panning/2d_editor_pan_speed 

The panning speed when using the mouse wheel or touchscreen events in the 2D editor. This setting does not apply to panning by holding down the middle or right mouse buttons.

---

int editors/panning/2d_editor_panning_scheme 

Controls whether the mouse wheel scroll zooms or pans in the 2D editor. See also editors/panning/sub_editors_panning_scheme and editors/panning/animation_editors_panning_scheme.

---

int editors/panning/animation_editors_panning_scheme 

Controls whether the mouse wheel scroll zooms or pans in the animation track and Bezier editors. See also editors/panning/2d_editor_panning_scheme and editors/panning/sub_editors_panning_scheme (which controls the animation blend tree editor's pan behavior).

---

bool editors/panning/simple_panning 

If true, allows panning by holding down Space in the 2D editor viewport (in addition to panning with the middle or right mouse buttons). If false, the left mouse button must be held down while holding down Space to pan in the 2D editor viewport.

---

int editors/panning/sub_editors_panning_scheme 

Controls whether the mouse wheel scroll zooms or pans in subeditors. The list of affected subeditors is: animation blend tree editor, Polygon2D editor, tileset editor, texture region editor and visual shader editor. See also editors/panning/2d_editor_panning_scheme and editors/panning/animation_editors_panning_scheme.

---

bool editors/panning/warped_mouse_panning 

If true, warps the mouse around the 2D viewport while panning in the 2D editor. This makes it possible to pan over a large area without having to exit panning and adjust the mouse cursor.

---

int editors/panning/zoom_style 

The mouse cursor movement direction to use when drag-zooming in any editor (except 3D scene editor) by moving the mouse. This does not affect zooming with the mouse wheel.

---

float editors/polygon_editor/auto_bake_delay 

The delay in seconds until more complex and performance costly polygon editors commit their outlines, e.g. the 2D navigation polygon editor rebakes the navigation mesh polygons. A negative value stops the auto bake.

---

int editors/polygon_editor/point_grab_radius 

The radius in which points can be selected in the Polygon2D and CollisionPolygon2D editors (in pixels). Higher values make it easier to select points quickly, but can make it more difficult to select the expected point when several points are located close to each other.

---

bool editors/polygon_editor/show_previous_outline 

If true, displays the polygon's previous shape in the 2D polygon editors with an opaque gray outline. This outline is displayed while dragging a point until the left mouse button is released.

---

bool editors/shader_editor/behavior/files/restore_shaders_on_load 

If true, reopens shader files that were open in the shader editor when the project was last closed.

---

bool editors/tiles_editor/display_grid 

If true, displays a grid while the TileMap editor is active. See also editors/tiles_editor/grid_color.

---

Color editors/tiles_editor/grid_color 

The color to use for the TileMap editor's grid.

Note: Only effective if editors/tiles_editor/display_grid is true.

---

bool editors/tiles_editor/highlight_selected_layer 

Highlight the currently selected TileMapLayer by dimming the other ones in the scene.

---

Color editors/visual_editors/category_colors/color_color 

The color of a graph node's header when it belongs to the "Color" category.

---

Color editors/visual_editors/category_colors/conditional_color 

The color of a graph node's header when it belongs to the "Conditional" category.

---

Color editors/visual_editors/category_colors/input_color 

The color of a graph node's header when it belongs to the "Input" category.

---

Color editors/visual_editors/category_colors/output_color 

The color of a graph node's header when it belongs to the "Output" category.

---

Color editors/visual_editors/category_colors/particle_color 

The color of a graph node's header when it belongs to the "Particle" category.

---

Color editors/visual_editors/category_colors/scalar_color 

The color of a graph node's header when it belongs to the "Scalar" category.

---

Color editors/visual_editors/category_colors/special_color 

The color of a graph node's header when it belongs to the "Special" category.

---

Color editors/visual_editors/category_colors/textures_color 

The color of a graph node's header when it belongs to the "Textures" category.

---

Color editors/visual_editors/category_colors/transform_color 

The color of a graph node's header when it belongs to the "Transform" category.

---

Color editors/visual_editors/category_colors/utility_color 

The color of a graph node's header when it belongs to the "Utility" category.

---

Color editors/visual_editors/category_colors/vector_color 

The color of a graph node's header when it belongs to the "Vector" category.

---

String editors/visual_editors/color_theme 

The color theme to use in the visual shader editor.

---

Color editors/visual_editors/connection_colors/boolean_color 

The color of a port/connection of boolean type.

---

Color editors/visual_editors/connection_colors/sampler_color 

The color of a port/connection of sampler type.

---

Color editors/visual_editors/connection_colors/scalar_color 

The color of a port/connection of scalar type (float, int, unsigned int).

---

Color editors/visual_editors/connection_colors/transform_color 

The color of a port/connection of transform type.

---

Color editors/visual_editors/connection_colors/vector2_color 

The color of a port/connection of Vector2 type.

---

Color editors/visual_editors/connection_colors/vector3_color 

The color of a port/connection of Vector3 type.

---

Color editors/visual_editors/connection_colors/vector4_color 

The color of a port/connection of Vector4 type.

---

int editors/visual_editors/grid_pattern 

The pattern used for the background grid.

---

float editors/visual_editors/lines_curvature 

The curvature to use for connection lines in the visual shader editor. Higher values will make connection lines appear more curved, with values above 0.5 resulting in more "angular" turns in the middle of connection lines.

---

float editors/visual_editors/minimap_opacity 

The opacity of the minimap displayed in the bottom-right corner of the visual shader editor.

---

int editors/visual_editors/visual_shader/port_preview_size 

The size to use for port previews in the visual shader uniforms (toggled by clicking the "eye" icon next to an output). The value is defined in pixels at 100% zoom, and will scale with zoom automatically.

---

String export/ssh/scp 

Path to the SCP (secure copy) executable (used for remote deploy to desktop platforms). If left empty, the editor will attempt to run scp from PATH.

Note: SCP is not the same as SFTP. Specifying the SFTP executable here will not work.

---

String export/ssh/ssh 

Path to the SSH executable (used for remote deploy to desktop platforms). If left empty, the editor will attempt to run ssh from PATH.

---

String filesystem/directories/autoscan_project_path 

The folder where projects should be scanned for (recursively), in a way similar to the project manager's Scan button. This can be set to the same value as filesystem/directories/default_project_path for convenience.

Note: Setting this path to a folder with very large amounts of files/folders can slow down the project manager startup significantly. To keep the project manager quick to start up, it is recommended to set this value to a folder as "specific" as possible.

---

String filesystem/directories/default_project_path 

The folder where new projects should be created by default when clicking the project manager's New Project button. This can be set to the same value as filesystem/directories/autoscan_project_path for convenience.

---

String filesystem/external_programs/3d_model_editor 

The program that opens 3D model scene files when clicking "Open in External Program" option in Filesystem Dock. If not specified, the file will be opened in the system's default program.

---

String filesystem/external_programs/audio_editor 

The program that opens audio files when clicking "Open in External Program" option in Filesystem Dock. If not specified, the file will be opened in the system's default program.

---

String filesystem/external_programs/raster_image_editor 

The program that opens raster image files when clicking "Open in External Program" option in Filesystem Dock. If not specified, the file will be opened in the system's default program.

---

String filesystem/external_programs/terminal_emulator 

The terminal emulator program to use when using Open in Terminal context menu action in the FileSystem dock. You can enter an absolute path to a program binary, or a path to a program that is present in the PATH environment variable.

If left empty, Godot will use the default terminal emulator for the system:

- Windows: PowerShell
- macOS: Terminal.app
- Linux: The first terminal found on the system in this order: gnome-terminal, konsole, xfce4-terminal, lxterminal, kitty, alacritty, urxvt, xterm.

To use Command Prompt (cmd) instead of PowerShell on Windows, enter cmd in this field and the correct flags will automatically be used.

On macOS, make sure to point to the actual program binary located within the Programs/MacOS folder of the .app bundle, rather than the .app bundle directory.

If specifying a custom terminal emulator, you may need to override filesystem/external_programs/terminal_emulator_flags so it opens in the correct folder.

---

String filesystem/external_programs/terminal_emulator_flags 

The command-line arguments to pass to the terminal emulator that is run when using Open in Terminal context menu action in the FileSystem dock. See also filesystem/external_programs/terminal_emulator.

If left empty, the default flags are {directory}, which is replaced by the absolute path to the directory that is being opened in the terminal.

Note: If the terminal emulator is set to PowerShell, cmd, or Konsole, Godot will automatically prepend arguments to this list, as these terminals require nonstandard arguments to open in the correct folder.

---

String filesystem/external_programs/vector_image_editor 

The program that opens vector image files when clicking "Open in External Program" option in Filesystem Dock. If not specified, the file will be opened in the system's default program.

---

int filesystem/file_dialog/display_mode 

The display mode to use in the editor's file dialogs.

- Thumbnails takes more space, but displays dynamic resource thumbnails, making resources easier to preview without having to open them.
- List is more compact but doesn't display dynamic resource thumbnails. Instead, it displays static icons based on the file extension.

---

bool filesystem/file_dialog/show_hidden_files 

If true, display hidden files in the editor's file dialogs. Files that have names starting with . are considered hidden (e.g. .hidden_file).

---

int filesystem/file_dialog/thumbnail_size 

The thumbnail size to use in the editor's file dialogs (in pixels). See also docks/filesystem/thumbnail_size.

---

String filesystem/file_server/password 

Password used for file server when exporting project with remote file system.

---

int filesystem/file_server/port 

Port used for file server when exporting project with remote file system.

---

String filesystem/import/blender/blender_path 

The path to the Blender executable used for converting the Blender 3D scene files .blend to glTF 2.0 format during import. Blender 3.0 or later is required.

To enable this feature for your specific project, use ProjectSettings.filesystem/import/blender/enabled.

If this setting is empty, Blender's default paths will be detected and used automatically if present in this order:

Windows:

```
- C:\Program Files\Blender Foundation\blender.exe
- C:\Program Files (x86)\Blender Foundation\blender.exe
```

macOS:

```
- /opt/homebrew/bin/blender
- /opt/local/bin/blender
- /usr/local/bin/blender
- /usr/local/opt/blender
- /Applications/Blender.app/Contents/MacOS/Blender
```

Linux/*BSD:

```
- /usr/bin/blender
- /usr/local/bin/blender
- /opt/blender/bin/blender
```

---

int filesystem/import/blender/rpc_port 

The port number used for Remote Procedure Call (RPC) communication with Godot's created process of the blender executable.

Setting this to 0 effectively disables communication with Godot and the blender process, making performance slower.

---

float filesystem/import/blender/rpc_server_uptime 

The maximum idle uptime (in seconds) of the Blender process.

This prevents Godot from having to create a new process for each import within the given seconds.

---

String filesystem/import/fbx/fbx2gltf_path 

The path to the FBX2glTF executable used for converting Autodesk FBX 3D scene files .fbx to glTF 2.0 format during import.

To enable this feature for your specific project, use ProjectSettings.filesystem/import/fbx2gltf/enabled.

---

bool filesystem/on_save/compress_binary_resources 

If true, uses lossless compression for binary resources.

---

bool filesystem/on_save/safe_save_on_backup_then_rename 

If true, when saving a file, the editor will rename the old file to a different name, save a new file, then only remove the old file once the new file has been saved. This makes loss of data less likely to happen if the editor or operating system exits unexpectedly while saving (e.g. due to a crash or power outage).

Note: On Windows, this feature can interact negatively with certain antivirus programs. In this case, you may have to set this to false to prevent file locking issues.

---

bool filesystem/on_save/warn_on_saving_large_text_resources 

If true, displays a warning toast message when saving a text-based scene or resource that is larger than 500 KiB on disk. This is typically caused by binary subresources being embedded as text, which results in slow and inefficient conversion to text. This in turn impacts scene saving and loading times.

This should usually be resolved by moving the embedded binary subresource to its own binary resource file (.res extension instead of .tres). This is the preferred approach. Alternatively, the entire scene can be saved with the binary .scn format as opposed to .tscn, but this will make it less friendly to version control systems.

---

int filesystem/quick_open_dialog/default_display_mode 

If set to Adaptive, the dialog opens in list view or grid view depending on the requested type. If set to Last Used, the display mode will always open the way you last used it.

---

bool filesystem/quick_open_dialog/enable_fuzzy_matching 

If true, together with exact matches of a filename, the dialog includes approximate matches.

This is useful for finding the correct files even when there are typos in the search query; for example, searching "nprmal" will find "normal". Additionally, it allows you to write shorter search queries; for example, searching "nml" will also find "normal".

See also filesystem/quick_open_dialog/max_fuzzy_misses.

---

bool filesystem/quick_open_dialog/include_addons 

If true, results will include files located in the addons folder.

---

bool filesystem/quick_open_dialog/instant_preview 

If true, highlighting a resource will preview it quickly without confirming the selection or closing the dialog.

---

int filesystem/quick_open_dialog/max_fuzzy_misses 

The number of missed query characters allowed in a match when fuzzy matching is enabled. For example, with the default value of 2, "normal" would match "narmal" and "norma" but not "nor".

---

int filesystem/quick_open_dialog/max_results 

Maximum number of matches to show in dialog.

---

bool filesystem/quick_open_dialog/show_search_highlight 

If true, results will be highlighted with their search matches.

---

String filesystem/tools/oidn/oidn_denoise_path 

The path to the directory containing the Open Image Denoise (OIDN) executable, used optionally for denoising lightmaps. It can be downloaded from openimagedenoise.org [https://www.openimagedenoise.org/downloads.html].

To enable this feature for your specific project, use ProjectSettings.rendering/lightmapping/denoising/denoiser.

---

bool input/buffering/agile_event_flushing 

If true, input events will be flushed just before every idle and physics frame.

If false, these events will be flushed only once per process frame, between iterations of the engine.

Enabling this setting can greatly improve input responsiveness, especially in devices that struggle to run at the project's intended frame rate.

---

bool input/buffering/use_accumulated_input 

If true, similar input events sent by the operating system are accumulated. When input accumulation is enabled, all input events generated during a frame will be merged and emitted when the frame is done rendering. Therefore, this limits the number of input method calls per second to the rendering FPS.

Input accumulation can be disabled to get slightly more precise/reactive input at the cost of increased CPU usage.

Note: Input accumulation is enabled by default.

---

int interface/accessibility/accessibility_support 

Editor accessibility support mode:

- Auto (0): Accessibility support is enabled, but updates to the accessibility information are processed only if an assistive app (such as a screen reader or a Braille display) is active (default).
- Always Active (1): Accessibility support is enabled, and updates to the accessibility information are always processed, regardless of the status of assistive apps.
- Disabled (2): Accessibility support is fully disabled.

Note: Accessibility debugging tools, such as Accessibility Insights for Windows, Accessibility Inspector (macOS), or AT-SPI Browser (Linux/BSD), do not count as assistive apps. To test the editor with these tools, use Always Active.

---

bool interface/accessibility/property_descriptions 

If true, editor inspector uses property documentation as an accessible description of the property.

---

int interface/editor/appearance/accept_dialog_cancel_ok_buttons 

How to position the Cancel and OK buttons in the editor's AcceptDialog windows. Different platforms have different conventions for this, which can be overridden through this setting to avoid accidental clicks when using Godot on multiple platforms.

- Auto follows the platform convention: OK first on Windows, KDE, and LXQt; Cancel first on macOS and other Linux desktop environments.
- Cancel First forces the Cancel/OK ordering.
- OK First forces the OK/Cancel ordering.

To check if these buttons are swapped at runtime, use DisplayServer.get_swap_cancel_ok().

---

bool interface/editor/appearance/collapse_main_menu 

If true, the main menu collapses into a MenuButton.

Note: This setting is only applicable on macOS when interface/editor/appearance/use_embedded_menu is true.

Note: Defaults to true on the Android editor.

---

float interface/editor/appearance/custom_display_scale 

The custom editor scale factor to use. This can be used for displays with very high DPI where a scale factor of 200% is not sufficient.

Note: Only effective if interface/editor/appearance/display_scale is set to Custom.

---

int interface/editor/appearance/display_scale 

The display scale factor to use for the editor interface. Higher values are more suited to hiDPI/Retina displays.

If set to Auto, the editor scale is automatically determined based on the screen resolution and reported display DPI. This heuristic is not always ideal, which means you can get better results by setting the editor scale manually.

If set to Custom, the scaling value in interface/editor/appearance/custom_display_scale will be used.

---

int interface/editor/appearance/editor_screen 

The preferred monitor to display the editor. If Auto, the editor will remember the last screen it was displayed on across multiple sessions.

---

bool interface/editor/appearance/expand_to_title 

Expanding main editor window content to the title, if supported by DisplayServer. See DisplayServer.WINDOW_FLAG_EXTEND_TO_TITLE.

Specific to the macOS platform.

---

int interface/editor/appearance/project_manager_screen 

The preferred monitor to display the project manager.

---

bool interface/editor/appearance/show_renderer_selector 

If true, a renderer selector that can be used to change the ProjectSettings.rendering/renderer/rendering_method project setting will be shown in the top right of the main editor window.

---

int interface/editor/appearance/show_update_spinner 

If enabled, displays an icon in the top-right corner of the editor that spins when the editor redraws a frame. This can be used to diagnose situations where the engine is constantly redrawing, which should be avoided as this increases CPU and GPU utilization for no good reason. To further troubleshoot these situations, start the editor with the --debug-canvas-item-redraw command line argument.

Consider enabling this if you are developing editor plugins to ensure they only make the editor redraw when required.

The default Auto value will only enable this if the editor was compiled with the dev_build=yes SCons option (the default is dev_build=no).

Note: If interface/editor/display/update_continuously is true, the spinner icon displays in red.

Note: If the editor was started with the --debug-canvas-item-redraw command line argument, the update spinner will never display regardless of this setting's value. This is to avoid confusion with what would cause redrawing in real world scenarios.

---

bool interface/editor/appearance/use_embedded_menu 

If true, editor main menu is using embedded MenuBar instead of system global menu.

Specific to the macOS platform.

---

bool interface/editor/appearance/use_native_file_dialogs 

If true, editor UI uses OS native file/directory selection dialogs.

---

bool interface/editor/behavior/automatically_open_screenshots 

If true, automatically opens screenshots with the default program associated to .png files after a screenshot is taken using the Editor > Take Screenshot action.

---

bool interface/editor/behavior/import_resources_when_unfocused 

If true, (re)imports resources even if the editor window is unfocused or minimized. If false, resources are only (re)imported when the editor window is focused. This can be set to true to speed up iteration by starting the import process earlier when saving files in the project folder. This also allows getting visual feedback on changes without having to click the editor window, which is useful with multi-monitor setups. The downside of setting this to true is that it increases idle CPU usage and may steal CPU time from other applications when importing resources.

---

bool interface/editor/behavior/save_each_scene_on_quit 

If false, the editor will save all scenes when confirming the Save action when quitting the editor or quitting to the project list. If true, the editor will ask to save each scene individually.

---

bool interface/editor/behavior/save_on_focus_loss 

If true, scenes and scripts are saved when the editor loses focus. Depending on the work flow, this behavior can be less intrusive than text_editor/behavior/files/autosave_interval_secs or remembering to save manually.

---

bool interface/editor/behavior/separate_distraction_mode 

If true, the editor's Script tab will have a separate distraction mode setting from the 2D/3D/Game/AssetLib tabs. If false, the distraction-free mode toggle is shared between all tabs.

---

int interface/editor/behavior/show_internal_errors_in_toast_notifications 

If enabled, displays internal engine errors in toast notifications (toggleable by clicking the "bell" icon at the bottom of the editor). No matter the value of this setting, non-internal engine errors will always be visible in toast notifications.

The default Auto value will only enable this if the editor was compiled with the dev_build=yes SCons option (the default is dev_build=no).

---

bool interface/editor/display/keep_screen_on 

If true, keeps the screen on (even in case of inactivity), so the screensaver does not take over. Works on desktop and mobile platforms.

---

bool interface/editor/display/single_window_mode 

If true, embed modal windows such as docks inside the main editor window. When single-window mode is enabled, tooltips will also be embedded inside the main editor window, which means they can't be displayed outside of the editor window. Single-window mode can be faster as it does not need to create a separate window for every popup and tooltip, which can be a slow operation depending on the operating system and rendering method in use.

This is equivalent to ProjectSettings.display/window/subwindows/embed_subwindows in the running project, except the setting's value is inverted.

Note: To query whether the editor can use multiple windows in an editor plugin, use EditorInterface.is_multi_window_enabled() instead of querying the value of this editor setting.

Note: If true, game embedding is disabled.

---

bool interface/editor/display/update_continuously 

If true, redraws the editor every frame even if nothing has changed on screen. When this setting is enabled, the update spinner displays in red (see interface/editor/appearance/show_update_spinner).

Warning: This greatly increases CPU and GPU utilization, leading to increased power usage. This should only be enabled for troubleshooting purposes.

---

int interface/editor/display/vsync_mode 

Sets the V-Sync mode for the editor. Does not affect the project when run from the editor (this is controlled by ProjectSettings.display/window/vsync/vsync_mode).

Depending on the platform and used renderer, the engine will fall back to Enabled if the desired mode is not supported.

Note: V-Sync modes other than Enabled are only supported in the Forward+ and Mobile rendering methods, not Compatibility.

---

int interface/editor/docks/bottom_dock_tab_style 

Tab style of editor docks located at the bottom.

---

int interface/editor/docks/dock_tab_style 

Tab style of editor docks, except bottom docks.

---

String interface/editor/fonts/code_font 

The font to use for the script editor. Must be a resource of a Font type such as a .ttf or .otf font file.

---

int interface/editor/fonts/code_font_contextual_ligatures 

The font ligatures to enable for the currently configured code font. Not all fonts include support for ligatures.

Note: The default editor code font (JetBrains Mono [https://www.jetbrains.com/lp/mono/]) has contextual ligatures in its font file.

---

String interface/editor/fonts/code_font_custom_opentype_features 

List of custom OpenType features to use, if supported by the currently configured code font. Not all fonts include support for custom OpenType features. The string should follow the OpenType specification.

Note: The default editor code font (JetBrains Mono [https://www.jetbrains.com/lp/mono/]) has custom OpenType features in its font file, but there is no documented list yet.

---

String interface/editor/fonts/code_font_custom_variations 

List of alternative characters to use, if supported by the currently configured code font. Not all fonts include support for custom variations. The string should follow the OpenType specification.

Note: The default editor code font (JetBrains Mono [https://www.jetbrains.com/lp/mono/]) has alternate characters in its font file, but there is no documented list yet.

---

int interface/editor/fonts/code_font_size 

The size of the font in the script editor. This setting does not impact the font size of the Output panel (see run/output/font_size).

---

bool interface/editor/fonts/font_allow_msdf 

If set to true, MSDF font rendering will be used for the visual shader graph editor. You may need to set this to false when using a custom main font, as some fonts will look broken due to the use of self-intersecting outlines in their font data. Downloading the font from the font maker's official website as opposed to a service like Google Fonts can help resolve this issue.

---

int interface/editor/fonts/font_antialiasing 

FreeType's font anti-aliasing mode used to render the editor fonts. Most fonts are not designed to look good with anti-aliasing disabled, so it's recommended to leave this enabled unless you're using a pixel art font.

---

bool interface/editor/fonts/font_disable_embedded_bitmaps 

If set to true, embedded font bitmap loading is disabled (bitmap-only and color fonts ignore this property).

---

int interface/editor/fonts/font_hinting 

The font hinting mode to use for the editor fonts. FreeType supports the following font hinting modes:

- None: Don't use font hinting when rasterizing the font. This results in a smooth font, but it can look blurry.
- Light: Use hinting on the X axis only. This is a compromise between font sharpness and smoothness.
- Normal: Use hinting on both X and Y axes. This results in a sharp font, but it doesn't look very smooth.

If set to Auto, the font hinting mode will be set to match the current operating system in use. This means the Light hinting mode will be used on Windows and Linux, and the None hinting mode will be used on macOS.

---

int interface/editor/fonts/font_subpixel_positioning 

The subpixel positioning mode to use when rendering editor font glyphs. This affects both the main and code fonts. Disabled is the fastest to render and uses the least memory. Auto only uses subpixel positioning for small font sizes (where the benefit is the most noticeable). One Half of a Pixel and One Quarter of a Pixel force the same subpixel positioning mode for all editor fonts, regardless of their size (with One Quarter of a Pixel being the highest-quality option).

---

String interface/editor/fonts/main_font 

The font to use for the editor interface. Must be a resource of a Font type such as a .ttf or .otf font file.

Note: If the provided font is variable, a weight of 400 (normal) will be used.

---

String interface/editor/fonts/main_font_bold 

The font to use for bold text in the editor interface. Must be a resource of a Font type such as a .ttf or .otf font file.

Note: If the provided font is variable, a weight of 700 (bold) will be used.

---

String interface/editor/fonts/main_font_custom_opentype_features 

List of custom OpenType features to use, if supported by the currently configured main font. Check what OpenType features are supported by your font first.

The string should follow the OpenType specification, e.g. ss01,tnum,calt=false. Microsoft's documentation contains a list of all registered features [https://learn.microsoft.com/en-us/typography/opentype/spec/featurelist].

Note: The default editor main font (Inter [https://rsms.me/inter]) has custom OpenType features in its font file, with ss04 and tnum enabled and calt disabled by default. Supported features can be found at its website.

---

int interface/editor/fonts/main_font_size 

The size of the font in the editor interface.

---

bool interface/editor/input/mouse_extra_buttons_navigate_history 

If true, the mouse's additional side buttons will be usable to navigate in the script editor's file history. Set this to false if you're using the side buttons for other purposes (such as a push-to-talk button in a VoIP program).

---

int interface/editor/input/tablet_driver 

Overrides the tablet driver used by the editor.

---

String interface/editor/localization/editor_language 

The language to use for the editor interface. If set to Auto, the language is automatically determined based on the system locale. See also EditorInterface.get_editor_language().

Translations are provided by the community. If you spot a mistake, contribute to editor translations on Weblate! [https://contributing.godotengine.org/en/latest/documentation/translation/index.html]

---

bool interface/editor/localization/localize_settings 

If true, setting names in the editor are localized when possible.

Note: This setting affects most EditorInspectors in the editor UI, primarily Project Settings and Editor Settings. To control names displayed in the Inspector dock, use interface/inspector/default_property_name_style instead.

---

int interface/editor/localization/ui_layout_direction 

Editor UI default layout direction.

---

float interface/editor/timers/dragging_hover_wait_seconds 

During a drag-and-drop, this is how long to wait over a UI element before it triggers a reaction (e.g. a section unfolds to show nested items).

---

int interface/editor/timers/low_processor_mode_sleep_usec 

The amount of sleeping between frames in the editor (in microseconds). Higher values will result in lower CPU/GPU usage, which can improve battery life on laptops. However, higher values will result in a less responsive editor. The default value is set to allow for maximum smoothness on monitors up to 144 Hz. See also interface/editor/timers/unfocused_low_processor_mode_sleep_usec.

Note: This setting is ignored if interface/editor/display/update_continuously is true, as enabling that setting disables low-processor mode.

---

int interface/editor/timers/unfocused_low_processor_mode_sleep_usec 

When the editor window is unfocused, the amount of sleeping between frames when the low-processor usage mode is enabled (in microseconds). Higher values will result in lower CPU/GPU usage, which can improve battery life on laptops (in addition to improving the running project's performance if the editor has to redraw continuously). However, higher values will result in a less responsive editor. The default value is set to limit the editor to 10 FPS when the editor window is unfocused. See also interface/editor/timers/low_processor_mode_sleep_usec.

Note: This setting is ignored if interface/editor/display/update_continuously is true, as enabling that setting disables low-processor mode.

---

bool interface/editors/derive_script_globals_by_name 

If true, when extending a script, the global class name of the script is inserted in the script creation dialog, if it exists. If false, the script's file path is always inserted.

---

bool interface/inspector/auto_unfold_foreign_scenes 

If true, automatically unfolds Inspector property groups containing modified values when opening a scene for the first time. Only affects scenes without saved folding preferences and only unfolds groups with properties that have been changed from their default values.

Note: This setting only works in specific scenarios: when opening a scene brought in from another project, or when opening a new scene that already has modified properties (e.g., from version control). Duplicated scenes are not considered foreign, so this setting will not affect them.

---

bool interface/inspector/color_picker_show_intensity 

If true, show the intensity slider in the ColorPickers opened in the editor.

---

int interface/inspector/default_color_picker_mode 

The default color picker mode to use when opening ColorPickers in the editor. This mode can be temporarily adjusted on the color picker itself.

---

int interface/inspector/default_color_picker_shape 

The default color picker shape to use when opening ColorPickers in the editor. This shape can be temporarily adjusted on the color picker itself.

---

float interface/inspector/default_float_step 

The floating-point precision to use for properties that don't define an explicit precision step. Lower values allow entering more precise values.

---

int interface/inspector/default_property_name_style 

The default property name style to display in the Inspector dock. This style can be temporarily adjusted in the Inspector dock's menu.

- Raw: Displays properties in snake_case.
- Capitalized: Displays properties capitalized.
- Localized: Displays the localized string for the current editor language if a translation is available for the given property. If no translation is available, falls back to Capitalized.

Note: To display translated setting names in Project Settings and Editor Settings, use interface/editor/localization/localize_settings instead.

---

bool interface/inspector/delimitate_all_container_and_resources 

If true, add a margin around Array, Dictionary, and Resource Editors that are not already colored.

Note: If interface/inspector/nested_color_mode is set to Containers & Resources this parameter will have no effect since those editors will already be colored.

---

bool interface/inspector/disable_folding 

If true, forces all property groups to be expanded in the Inspector dock and prevents collapsing them.

---

float interface/inspector/float_drag_speed 

Base speed for increasing/decreasing float values by dragging them in the inspector.

---

bool interface/inspector/horizontal_vector2_editing 

If true, Vector2 and Vector2i properties are shown on a single line in the inspector instead of two lines. This is overall more compact, but it can be harder to view and edit large values without expanding the inspector horizontally.

---

bool interface/inspector/horizontal_vector_types_editing 

If true, Vector3, Vector3i, Vector4, Vector4i, Rect2, Rect2i, Plane, and Quaternion properties are shown on a single line in the inspector instead of multiple lines. This is overall more compact, but it can be harder to view and edit large values without expanding the inspector horizontally.

---

float interface/inspector/integer_drag_speed 

Base speed for increasing/decreasing integer values by dragging them in the inspector.

---

int interface/inspector/max_array_dictionary_items_per_page 

The number of Array or Dictionary items to display on each "page" in the inspector. Higher values allow viewing more values per page, but take more time to load. This increased load time is noticeable when selecting nodes that have array or dictionary properties in the editor.

---

int interface/inspector/nested_color_mode 

Control which property editors are colored when they are opened.

- Containers & Resources: Color all Array, Dictionary, and Resource Editors.
- Resources: Color all Resource Editors.
- External Resources: Color Resource Editors that edits an external resource.

---

bool interface/inspector/open_resources_in_current_inspector 

If true, subresources can be edited in the current inspector view. If the resource type is defined in interface/inspector/resources_to_open_in_new_inspector or if this setting is false, attempting to edit a subresource always opens a new inspector view.

---

PackedStringArray interface/inspector/resources_to_open_in_new_inspector 

List of resources that should always be opened in a new inspector view, even if interface/inspector/open_resources_in_current_inspector is true.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

bool interface/inspector/show_low_level_opentype_features 

If true, display OpenType features marked as hidden by the font file in the Font editor.

---

bool interface/multi_window/enable 

If true, multiple window support in editor is enabled. The following panels can become dedicated windows (i.e. made floating): Docks, Script editor, Shader editor, and Game Workspace.

Note: When interface/editor/display/single_window_mode is true, the multi window support is always disabled.

Note: To query whether the editor can use multiple windows in an editor plugin, use EditorInterface.is_multi_window_enabled() instead of querying the value of this editor setting.

---

bool interface/multi_window/maximize_window 

If true, when panels are made floating they will be maximized.

If false, when panels are made floating their position and size will match the ones when they are attached (excluding window border) to the editor window.

---

bool interface/multi_window/restore_windows_on_load 

If true, the floating panel position, size, and screen will be saved on editor exit. On next launch the panels that were floating will be made floating in the saved positions, sizes and screens, if possible.

---

bool interface/scene_tabs/auto_select_current_scene_file 

If true, the FileSystem dock will automatically navigate to the currently selected scene tab.

---

int interface/scene_tabs/display_close_button 

Controls when the Close (X) button is displayed on scene tabs at the top of the editor.

---

int interface/scene_tabs/maximum_width 

The maximum width of each scene tab at the top editor (in pixels).

---

bool interface/scene_tabs/restore_scenes_on_load 

If true, when a project is loaded, restores scenes that were opened on the last editor session.

Note: With many opened scenes, the editor may take longer to become usable. If starting the editor quickly is necessary, consider setting this to false.

---

bool interface/scene_tabs/show_script_button 

If true, show a button next to each scene tab that opens the scene's "dominant" script when clicked. The "dominant" script is the one that is at the highest level in the scene's hierarchy.

---

bool interface/scene_tabs/show_thumbnail_on_hover 

If true, display an automatically-generated thumbnail when hovering scene tabs with the mouse. Scene thumbnails are generated when saving the scene.

---

Color interface/theme/accent_color 

The color to use for "highlighted" user interface elements in the editor (pressed and hovered items).

---

int interface/theme/additional_spacing 

The extra spacing to add to various GUI elements in the editor (in pixels). Increasing this value is useful to improve usability on touch screens, at the cost of reducing the amount of usable screen real estate.

See also interface/theme/spacing_preset.

---

Color interface/theme/base_color 

The base color to use for user interface elements in the editor. Secondary colors (such as darker/lighter variants) are derived from this color.

---

int interface/theme/base_spacing 

The base spacing used by various GUI elements in the editor (in pixels). See also interface/theme/spacing_preset.

---

int interface/theme/border_size 

The border size to use for interface elements (in pixels).

---

String interface/theme/color_preset 

The editor color preset to use.

---

float interface/theme/contrast 

The contrast factor to use when deriving the editor theme's base color (see interface/theme/base_color). When using positive values, the derived colors will be darker than the base color. This contrast factor can be set to a negative value, which will make the derived colors brighter than the base color. Negative contrast rates often look better for light themes.

---

int interface/theme/corner_radius 

The corner radius to use for interface elements (in pixels). 0 is square.

---

String interface/theme/custom_theme 

The custom theme resource to use for the editor. Must be a Godot theme resource in .tres or .res format.

---

bool interface/theme/draw_extra_borders 

If true, draws additional borders around interactive UI elements in the editor. This is automatically enabled when using the Black (OLED) theme preset, as this theme preset uses a fully black background.

---

int interface/theme/draw_relationship_lines 

What relationship lines to draw in the editor's Tree-based GUIs (such as the Scene tree dock).

- None will make it so that no relationship lines are drawn.
- Selected Only will only draw them for selected items.
- All will always draw them for all items.

---

bool interface/theme/follow_system_theme 

If true, the editor theme preset will attempt to automatically match the system theme.

---

int interface/theme/icon_and_font_color 

The icon and font color scheme to use in the editor.

- Auto determines the color scheme to use automatically based on interface/theme/base_color.
- Dark makes fonts and icons dark (suitable for light themes). Icon colors are automatically converted by the editor following the set of rules defined in this file [https://github.com/godotengine/godot/blob/master/editor/themes/editor_theme_manager.cpp].
- Light makes fonts and icons light (suitable for dark themes).

---

float interface/theme/icon_saturation 

The saturation to use for editor icons. Higher values result in more vibrant colors.

Note: The default editor icon saturation was increased by 30% in Godot 4.0 and later. To get Godot 3.x's icon saturation back, set interface/theme/icon_saturation to 0.77.

---

float interface/theme/relationship_line_opacity 

The opacity to use when drawing relationship lines in the editor's Tree-based GUIs (such as the Scene tree dock).

---

String interface/theme/spacing_preset 

The editor theme spacing preset to use. See also interface/theme/base_spacing and interface/theme/additional_spacing.

---

String interface/theme/style 

The editor theme style to use.

---

bool interface/theme/use_monospace_font_for_editor_symbols 

If true, use the monospace font for some labels in the editor that display code symbols, such as signals, properties, and methods.

---

bool interface/theme/use_system_accent_color 

If true, set accent color based on system settings.

Note: This setting is effective on Windows, macOS, Linux, and Android.

---

bool interface/touchscreen/enable_long_press_as_right_click 

If true, long press on touchscreen is treated as right click.

Note: Defaults to true on touchscreen devices.

---

bool interface/touchscreen/enable_pan_and_scale_gestures 

If true, enable two finger pan and scale gestures on touchscreen devices.

Note: Defaults to true on touchscreen devices.

---

bool interface/touchscreen/enable_touch_optimizations 

If true, increases the scrollbar touch area, enables a larger dragger for split containers, and increases PopupMenu vertical separation to improve usability on touchscreen devices.

Note: Defaults to true on touchscreen devices.

---

bool interface/touchscreen/haptic_on_long_press 

If true, the device will vibrate when a long-press gesture triggers a right-click context menu in the editor.

Note: Only has an effect on devices with haptic feedback hardware. Defaults to true on touchscreen devices.

---

float interface/touchscreen/scale_gizmo_handles 

Specify the multiplier to apply to the scale for the editor gizmo handles to improve usability on touchscreen devices.

Note: Defaults to 1 on non-touchscreen devices.

---

int interface/touchscreen/touch_actions_panel 

A touch-friendly panel that provides easy access to common actions such as save, delete, undo, and redo without requiring a keyboard.

Note: Only available in the Android and XR editor.

---

int network/connection/check_for_updates 

Specifies how the engine should check for updates.

- Disable Update Checks will block the engine from checking updates (see also network/connection/network_mode).
- Auto (default) will check for newest stable or unstable version, depending on which version are you currently using. Switch to another option if you want to lock in.
- Check Newest Preview will check for the newest available development snapshot.
- Check Newest Stable will check for the newest available stable version.
- Check Newest Patch will check for the latest available stable version, but only within the same minor version. E.g. if your version is 4.3.stable, you will be notified about 4.3.1.stable, but not 4.4.stable.

All update modes will ignore builds with different major versions (e.g. Godot 4 -> Godot 5).

---

int network/connection/network_mode 

Determines whether online features, such as the Asset Store or update checks, are enabled in the editor. If this is a privacy concern, disabling these online features prevents the editor from making HTTP requests to the Godot website or third-party platforms hosting assets from the Asset Store.

Editor plugins and tool scripts are recommended to follow this setting. However, Godot can't prevent them from violating this rule.

---

String network/debug/remote_host 

The address to listen to when starting the remote debugger. This can be set to this device's local IP address to allow external clients to connect to the remote debugger (instead of restricting the remote debugger to connections from localhost).

---

int network/debug/remote_port 

The port to listen to when starting the remote debugger. Godot will try to use port numbers above the configured number if the configured number is already taken by another application.

---

String network/http_proxy/host 

The host to use to contact the HTTP and HTTPS proxy in the editor (for the asset store and export template downloads). See also network/http_proxy/port.

Note: Godot currently doesn't automatically use system proxy settings, so you have to enter them manually here if needed.

---

int network/http_proxy/port 

The port number to use to contact the HTTP and HTTPS proxy in the editor (for the asset store and export template downloads). See also network/http_proxy/host.

Note: Godot currently doesn't automatically use system proxy settings, so you have to enter them manually here if needed.

---

bool network/language_server/enable_smart_resolve 

If true the language server will try to provide additional results when resolving symbols at the cost of showing wrong results. All symbols in the project are checked and resolved just based on their name, without taking context into account.

```gdscript
func untyped(param):
    param.print() # Will resolve to the global print method for e.g. hover hints.
```

When using static typing it is recommended to disable this setting, since it will mostly add false positives for typed code.

Note: This setting also influences how symbols are resolved when using renaming capabilities.

Note: The default value of this setting might change in future versions.

---

int network/language_server/poll_limit_usec 

The upper limit of time, that the language server spends for IO each poll.

---

String network/language_server/remote_host 

The host used to listen for language server clients.

---

int network/language_server/remote_port 

The port used to listen for language server clients.

Note: A port configured with command-line options will take priority over this setting: --lsp-port .

---

bool network/language_server/show_native_symbols_in_editor 

The declaration of native symbols can't be resolved to a position in the file system. If true the language server will instead open the documentation for native symbols in the editor.

Note: The VSCode plugin adds additional functionality which allows viewing Godot documentation directly in VSCode, so this option is usually not needed in VSCode.

---

bool network/language_server/use_thread 

If true the language server will run in a separate thread, if false it will run on the main thread.

---

String network/tls/editor_tls_certificates 

The TLS certificate bundle to use for HTTP requests made within the editor (e.g. from the Asset Store tab). If left empty, the included Mozilla certificate bundle [https://github.com/godotengine/godot/blob/master/thirdparty/certs/ca-bundle.crt] will be used.

---

bool network/tls/enable_tls_v1.3 

If true, enable TLSv1.3 negotiation.

Note: Only supported when using Mbed TLS 3.0 or later (Linux distribution packages may be compiled against older system Mbed TLS packages), otherwise the maximum supported TLS version is always TLSv1.2.

---

String project_manager/default_renderer 

The renderer type that will be checked off by default when creating a new project. Accepted strings are "forward_plus", "mobile" or "gl_compatibility".

---

int project_manager/directory_naming_convention 

Directory naming convention for the project manager. Options are "No Convention" (project name is directory name), "kebab-case" (default), "snake_case", "camelCase", "PascalCase", or "Title Case".

---

int project_manager/sorting_order 

The sorting order to use in the project manager. When changing the sorting order in the project manager, this setting is set permanently in the editor settings.

---

bool run/auto_save/save_before_running 

If true, saves all scenes and scripts automatically before running the project. Setting this to false prevents the editor from saving if there are no changes which can speed up the project startup slightly, but it makes it possible to run a project that has unsaved changes. (Unsaved changes will not be visible in the running project.)

---

int run/bottom_panel/action_on_play 

The action to execute on the bottom panel when running the project.

Note: This option won't do anything if the bottom panel switching is locked using the pin button in the corner of the bottom panel.

---

int run/bottom_panel/action_on_stop 

The action to execute on the bottom panel when stopping the project.

Note: This option won't do anything if the bottom panel switching is locked using the pin button in the corner of the bottom panel.

---

bool run/output/always_clear_output_on_play 

If true, the editor will clear the Output panel when running the project.

---

int run/output/font_size 

The size of the font in the Output panel at the bottom of the editor. This setting does not impact the font size of the script editor (see interface/editor/fonts/code_font_size).

---

int run/output/max_lines 

Maximum number of lines to show at any one time in the Output panel.

---

bool run/platforms/linuxbsd/prefer_wayland 

If true, on Linux/BSD, the editor will check for Wayland first instead of X11 (if available).

---

int run/window_placement/android_window 

Specifies how the Play window is launched relative to the Android editor.

- Auto (based on screen size) (default) will automatically choose how to launch the Play window based on the device and screen metrics. Defaults to Same as Editor on phones and Side-by-side with Editor on tablets.
- Same as Editor will launch the Play window in the same window as the Editor.
- Side-by-side with Editor will launch the Play window side-by-side with the Editor window.

Note: Only available in the Android editor.

---

int run/window_placement/game_embed_mode 

Overrides game embedding setting for all newly opened projects. If enabled, game embedding settings are not saved.

---

int run/window_placement/rect 

The window mode to use to display the project when starting the project from the editor.

Note: Game embedding is not available for "Force Maximized" or "Force Fullscreen".

---

Vector2 run/window_placement/rect_custom_position 

The custom position to use when starting the project from the editor (in pixels from the top-left corner). Only effective if run/window_placement/rect is set to Custom Position.

---

int run/window_placement/screen 

The monitor to display the project on when starting the project from the editor.

---

bool text_editor/appearance/caret/caret_blink 

If true, makes the caret blink according to text_editor/appearance/caret/caret_blink_interval. Disabling this setting can improve battery life on laptops if you spend long amounts of time in the script editor, since it will reduce the frequency at which the editor needs to be redrawn.

---

float text_editor/appearance/caret/caret_blink_interval 

The interval at which the caret will blink (in seconds). See also text_editor/appearance/caret/caret_blink.

---

bool text_editor/appearance/caret/highlight_all_occurrences 

If true, highlights all occurrences of the currently selected text in the script editor. See also text_editor/theme/highlighting/word_highlighted_color.

---

bool text_editor/appearance/caret/highlight_current_line 

If true, colors the background of the line the caret is currently on with text_editor/theme/highlighting/current_line_color.

---

int text_editor/appearance/caret/type 

The shape of the caret to use in the script editor. Line displays a vertical line to the left of the current character, whereas Block displays an outline over the current character.

---

bool text_editor/appearance/drag_and_drop_info/show_drag_and_drop_info 

If true, shows an info label listing available drop options when dragging an object into the script text editor.

---

bool text_editor/appearance/enable_inline_color_picker 

If true, displays a colored button before any Color constructor in the script editor. Clicking on them allows the color to be modified through a color picker.

---

int text_editor/appearance/guidelines/line_length_guideline_hard_column 

The column at which to display a subtle line as a line length guideline for scripts. This should generally be greater than text_editor/appearance/guidelines/line_length_guideline_soft_column.

---

int text_editor/appearance/guidelines/line_length_guideline_soft_column 

The column at which to display a very subtle line as a line length guideline for scripts. This should generally be lower than text_editor/appearance/guidelines/line_length_guideline_hard_column.

---

bool text_editor/appearance/guidelines/show_line_length_guidelines 

If true, displays line length guidelines to help you keep line lengths in check. See also text_editor/appearance/guidelines/line_length_guideline_soft_column and text_editor/appearance/guidelines/line_length_guideline_hard_column.

---

bool text_editor/appearance/gutters/highlight_type_safe_lines 

If true, highlights type-safe lines by displaying their line number color with text_editor/theme/highlighting/safe_line_number_color instead of text_editor/theme/highlighting/line_number_color. Type-safe lines are lines of code where the type of all variables is known at compile-time. These type-safe lines may run faster thanks to typed instructions.

---

bool text_editor/appearance/gutters/line_numbers_zero_padded 

If true, displays line numbers with zero padding (e.g. 007 instead of 7).

---

bool text_editor/appearance/gutters/show_info_gutter 

If true, displays a gutter at the left containing icons for methods with signal connections and for overridden methods.

---

bool text_editor/appearance/gutters/show_line_numbers 

If true, displays line numbers in a gutter at the left.

---

int text_editor/appearance/lines/autowrap_mode 

If text_editor/appearance/lines/word_wrap is set to 1, sets text wrapping mode. To see how each mode behaves, see AutowrapMode.

---

bool text_editor/appearance/lines/code_folding 

If true, displays the folding arrows next to indented code sections and allows code folding. If false, hides the folding arrows next to indented code sections and disallows code folding.

---

int text_editor/appearance/lines/word_wrap 

If true, wraps long lines over multiple lines to avoid horizontal scrolling. This is a display-only feature; it does not actually insert line breaks in your scripts.

---

int text_editor/appearance/minimap/minimap_width 

The width of the minimap in the script editor (in pixels).

---

bool text_editor/appearance/minimap/show_minimap 

If true, draws an overview of the script near the scroll bar. The minimap can be left-clicked to scroll directly to a location in an "absolute" manner.

---

bool text_editor/appearance/whitespace/draw_spaces 

If true, draws space characters as centered points.

---

bool text_editor/appearance/whitespace/draw_tabs 

If true, draws tab characters as chevrons.

---

int text_editor/appearance/whitespace/line_spacing 

The space to add between lines (in pixels). Greater line spacing can help improve readability at the cost of displaying fewer lines on screen. Negative values allow for even more compact text, but may look broken with certain fonts.

---

bool text_editor/behavior/documentation/enable_tooltips 

If true, documentation tooltips will appear when hovering over a symbol.

---

bool text_editor/behavior/files/auto_reload_and_parse_scripts_on_save 

If true, tool scripts will be automatically soft-reloaded after they are saved.

---

bool text_editor/behavior/files/auto_reload_scripts_on_external_change 

If true, automatically reloads scripts and text-based shaders in the editor when they have been modified and saved by external editors or tools and the editor regains focus. External changes can be discarded by using the Undo function after they've been loaded in the editor.

If false, a file conflict dialog will always be displayed when the editor regains focus. This dialog allows you to choose whether to keep local changes or discard them.

Note: Even when this setting is true, a file conflict dialog is still displayed in certain situations. For instance, it will display when the script editor has unsaved changes that the external editor did not account for.

---

int text_editor/behavior/files/autosave_interval_secs 

If set to a value greater than 0, automatically saves the current script following the specified interval (in seconds). This can be used to prevent data loss if the editor crashes.

---

bool text_editor/behavior/files/convert_indent_on_save 

If true, converts indentation to match the script editor's indentation settings when saving a script. See also text_editor/behavior/indent/type.

---

bool text_editor/behavior/files/drop_preload_resources_as_uid 

If true, when dropping a Resource file to script editor while Ctrl is held, the resource will be preloaded with a UID. If false, the resource will be preloaded with a path.

When you hold Ctrl+Shift, the behavior is reversed.

---

bool text_editor/behavior/files/open_dominant_script_on_scene_change 

If true, opening a scene automatically opens the script attached to the root node, or the topmost node if the root has no script.

---

bool text_editor/behavior/files/restore_scripts_on_load 

If true, reopens scripts that were opened in the last session when the editor is reopened on a given project.

---

bool text_editor/behavior/files/trim_final_newlines_on_save 

If true, trims all empty newlines after the final newline when saving a script. Final newlines refer to the empty newlines found at the end of files. Since these serve no practical purpose, they can and should be removed to make version control diffs less noisy.

---

bool text_editor/behavior/files/trim_trailing_whitespace_on_save 

If true, trims trailing whitespace when saving a script. Trailing whitespace refers to tab and space characters placed at the end of lines. Since these serve no practical purpose, they can and should be removed to make version control diffs less noisy.

---

bool text_editor/behavior/general/empty_selection_clipboard 

If true, copying or cutting without a selection is performed on all lines with a caret. Otherwise, copy and cut require a selection.

---

bool text_editor/behavior/indent/auto_indent 

If true, automatically indents code when pressing the Enter key based on blocks above the new line.

---

bool text_editor/behavior/indent/indent_wrapped_lines 

If true, all wrapped lines are indented to the same amount as the unwrapped line.

---

int text_editor/behavior/indent/size 

When using tab indentation, determines the length of each tab. When using space indentation, determines how many spaces are inserted when pressing Tab and when automatic indentation is performed.

---

int text_editor/behavior/indent/type 

The indentation style to use (tabs or spaces).

Note: The GDScript style guide recommends using tabs for indentation. It is advised to change this setting only if you need to work on a project that currently uses spaces for indentation.

---

String text_editor/behavior/navigation/custom_word_separators 

The characters to consider as word delimiters if text_editor/behavior/navigation/use_custom_word_separators is true. This is in addition to default characters if text_editor/behavior/navigation/use_default_word_separators is true. The characters should be defined without separation, for example _♥=.

---

bool text_editor/behavior/navigation/drag_and_drop_selection 

If true, allows drag-and-dropping text in the script editor to move text. Disable this if you find yourself accidentally drag-and-dropping text in the script editor.

---

bool text_editor/behavior/navigation/move_caret_on_right_click 

If true, the caret will be moved when right-clicking somewhere in the script editor (like when left-clicking or middle-clicking). If false, the caret will only be moved when left-clicking or middle-clicking somewhere.

---

bool text_editor/behavior/navigation/open_script_when_connecting_signal_to_existing_method 

If true, opens the script editor when connecting a signal to an existing script method from the Signals dock.

---

bool text_editor/behavior/navigation/scroll_past_end_of_file 

If true, allows scrolling past the end of the file.

---

bool text_editor/behavior/navigation/smooth_scrolling 

If true, enables a smooth scrolling animation when using the mouse wheel to scroll. See text_editor/behavior/navigation/v_scroll_speed for the speed of this animation.

Note: text_editor/behavior/navigation/smooth_scrolling currently behaves poorly in projects where ProjectSettings.physics/common/physics_ticks_per_second has been increased significantly from its default value (60). In this case, it is recommended to disable this setting.

---

bool text_editor/behavior/navigation/stay_in_script_editor_on_node_selected 

If true, prevents automatically switching between the Script and 2D/3D screens when selecting a node in the Scene tree dock.

---

bool text_editor/behavior/navigation/use_custom_word_separators 

If true, uses the characters in text_editor/behavior/navigation/custom_word_separators as word separators for word navigation and operations. This is in addition to the default characters if text_editor/behavior/navigation/use_default_word_separators is also enabled. Word navigation and operations include double-clicking on a word or holding Ctrl (Cmd on macOS) while pressing left, right, backspace, or delete.

---

bool text_editor/behavior/navigation/use_default_word_separators 

If true, uses the characters in `!"#$%&'()*+,-./:;<=>?@[\]^`{|}~, the Unicode General Punctuation table, and the Unicode CJK Punctuation table as word separators for word navigation and operations. If false, a subset of these characters are used and does not include the characters <>$~^=+|. This is in addition to custom characters if text_editor/behavior/navigation/use_custom_word_separators is also enabled. These characters are used to determine where a word stops. Word navigation and operations include double-clicking on a word or holding Ctrl (Cmd on macOS) while pressing left, right, backspace, or delete.

---

int text_editor/behavior/navigation/v_scroll_speed 

The speed of scrolling in lines per second when text_editor/behavior/navigation/smooth_scrolling is true. Higher values make the script scroll by faster when using the mouse wheel.

Note: You can hold down Alt while using the mouse wheel to temporarily scroll 5 times faster.

---

bool text_editor/completion/add_node_path_literals 

If true, uses NodePath instead of String when appropriate for code autocompletion or for drag and dropping object properties into the script editor.

---

bool text_editor/completion/add_string_name_literals 

If true, uses StringName instead of String when appropriate for code autocompletion.

---

bool text_editor/completion/add_type_hints 

If true, automatically adds GDScript static typing (such as -> void and : int) in many situations where it's possible to, including when:

- Accepting a suggestion from code autocompletion;
- Creating a new script from a template;
- Connecting signals from the Signals dock;
- Creating variables prefixed with @GDScript.@onready, by dropping nodes from the Scene dock into the script editor while holding Ctrl.

---

bool text_editor/completion/auto_brace_complete 

If true, automatically inserts the matching closing brace when the opening brace is inserted by typing or autocompletion. Also automatically removes the closing brace when pressing Backspace on the opening brace. This includes brackets ((), [], {}), string quotation marks ('', ""), and comments (/**/) if the language supports it.

---

float text_editor/completion/code_complete_delay 

The delay in seconds after which autocompletion suggestions should be displayed when the user stops typing.

---

bool text_editor/completion/code_complete_enabled 

If true, code completion will be triggered automatically after text_editor/completion/code_complete_delay. Even if false, code completion can be triggered manually with the ui_text_completion_query action (by default Ctrl + Space or Cmd + Space on macOS).

---

bool text_editor/completion/colorize_suggestions 

If true enables the coloring for some items in the autocompletion suggestions, like vector components.

---

bool text_editor/completion/complete_file_paths 

If true, provides autocompletion suggestions for file paths in methods such as load() and preload().

---

float text_editor/completion/idle_parse_delay 

The delay in seconds after which the script editor should check for errors when the user stops typing.

---

float text_editor/completion/idle_parse_delay_with_errors_found 

The delay used instead of text_editor/completion/idle_parse_delay, when the parser has found errors. A lower value should feel more responsive while fixing code, but may cause notable stuttering and increase CPU usage.

---

bool text_editor/completion/put_callhint_tooltip_below_current_line 

If true, the code completion tooltip will appear below the current line unless there is no space on screen below the current line. If false, the code completion tooltip will appear above the current line.

---

bool text_editor/completion/use_single_quotes 

If true, performs string autocompletion with single quotes. If false, performs string autocompletion with double quotes (which matches the GDScript style guide).

---

String text_editor/external/exec_flags 

The command-line arguments to pass to the external text editor that is run when text_editor/external/use_external_editor is true. See also text_editor/external/exec_path.

---

String text_editor/external/exec_path 

The path to the text editor executable used to edit text files if text_editor/external/use_external_editor is true.

---

bool text_editor/external/use_external_editor 

If true, uses an external editor instead of the built-in Script Editor. See also text_editor/external/exec_path and text_editor/external/exec_flags.

---

int text_editor/help/class_reference_examples 

Controls which multi-line code blocks should be displayed in the editor help. This setting does not affect single-line code literals in the editor help.

---

int text_editor/help/help_font_size 

The font size to use for the editor help (built-in class reference).

---

int text_editor/help/help_source_font_size 

The font size to use for code samples in the editor help (built-in class reference).

---

int text_editor/help/help_title_font_size 

The font size to use for headings in the editor help (built-in class reference).

---

bool text_editor/help/show_help_index 

If true, displays a table of contents at the left of the editor help (at the location where the members overview would appear when editing a script).

---

bool text_editor/help/sort_functions_alphabetically 

If true, the script's method list in the Script Editor is sorted alphabetically.

---

bool text_editor/script_list/group_help_pages 

If true, class reference pages are grouped together at the bottom of the Script Editor's script list.

---

bool text_editor/script_list/highlight_scene_scripts 

If true, the scripts that are used by the current scene are highlighted in the Script Editor's script list.

---

int text_editor/script_list/list_script_names_as 

Specifies how script paths should be displayed in Script Editor's script list. If using the "Name" option and some scripts share the same file name, more parts of their paths are revealed to avoid conflicts.

---

bool text_editor/script_list/script_temperature_enabled 

If true, the names of recently opened scripts in the Script Editor are highlighted with the accent color, with its intensity based on how recently they were opened.

---

int text_editor/script_list/script_temperature_history_size 

How many script names can be highlighted at most, if text_editor/script_list/script_temperature_enabled is true. Scripts older than this value use the default font color.

---

bool text_editor/script_list/show_members_overview 

If true, displays an overview of the current script's member functions at the left of the script editor. See also text_editor/script_list/sort_members_outline_alphabetically.

---

bool text_editor/script_list/sort_members_outline_alphabetically 

If true, sorts the members outline (located at the left of the script editor) using alphabetical order. If false, sorts the members outline depending on the order in which members are found in the script.

Note: Only effective if text_editor/script_list/show_members_overview is true.

---

int text_editor/script_list/sort_scripts_by 

Specifies sorting used for Script Editor's open script list.

---

String text_editor/theme/color_theme 

The syntax theme to use in the script editor.

You can save your own syntax theme from your current settings by using File > Theme > Save As... at the top of the script editor. The syntax theme will then be available locally in the list of color themes.

You can find additional syntax themes to install in the godot-syntax-themes [https://github.com/godotengine/godot-syntax-themes] repository.

---

Color text_editor/theme/highlighting/background_color 

The script editor's background color. If set to a translucent color, the editor theme's base color will be visible behind.

---

Color text_editor/theme/highlighting/base_type_color 

The script editor's base type color (used for types like Vector2, Vector3, Color, ...).

---

Color text_editor/theme/highlighting/bookmark_color 

The script editor's bookmark icon color (displayed in the gutter).

---

Color text_editor/theme/highlighting/brace_mismatch_color 

The script editor's brace mismatch color. Used when the caret is currently on a mismatched brace, parenthesis or bracket character.

---

Color text_editor/theme/highlighting/breakpoint_color 

The script editor's breakpoint icon color (displayed in the gutter).

---

Color text_editor/theme/highlighting/caret_background_color 

The script editor's caret background color.

Note: This setting has no effect as it's currently unused.

---

Color text_editor/theme/highlighting/caret_color 

The script editor's caret color.

---

Color text_editor/theme/highlighting/code_folding_color 

The script editor's color for the code folding icon (displayed in the gutter).

---

Color text_editor/theme/highlighting/comment_color 

The script editor's comment color.

Note: In GDScript, unlike Python, multiline strings are not considered to be comments, and will use the string highlighting color instead.

---

Color text_editor/theme/highlighting/comment_markers/critical_color 

The script editor's critical comment marker text color. These markers are determined by text_editor/theme/highlighting/comment_markers/critical_list.

---

String text_editor/theme/highlighting/comment_markers/critical_list 

A comma-separated list of case-sensitive words to highlight in comments. The text will be highlighted in the script editor with the text_editor/theme/highlighting/comment_markers/critical_color color. These must not include spaces or symbols or they will not be highlighted.

Note: This is only implemented in the GDScript syntax highlighter.

---

Color text_editor/theme/highlighting/comment_markers/notice_color 

The script editor's notice comment marker text color. These markers are determined by text_editor/theme/highlighting/comment_markers/notice_list.

---

String text_editor/theme/highlighting/comment_markers/notice_list 

A comma-separated list of case-sensitive words to highlight in comments. The text will be highlighted in the script editor with the text_editor/theme/highlighting/comment_markers/notice_color color. These must not include spaces or symbols or they will not be highlighted.

Note: This is only implemented in the GDScript syntax highlighter.

---

Color text_editor/theme/highlighting/comment_markers/warning_color 

The script editor's warning comment marker text color. These markers are determined by text_editor/theme/highlighting/comment_markers/warning_list.

---

String text_editor/theme/highlighting/comment_markers/warning_list 

A comma-separated list of case-sensitive words to highlight in comments. The text will be highlighted in the script editor with the text_editor/theme/highlighting/comment_markers/warning_color color. These must not include spaces or symbols or they will not be highlighted.

Note: This is only implemented in the GDScript syntax highlighter.

---

Color text_editor/theme/highlighting/completion_background_color 

The script editor's autocompletion box background color.

---

Color text_editor/theme/highlighting/completion_existing_color 

The script editor's autocompletion box background color to highlight existing characters in the completion results. This should be a translucent color so that text_editor/theme/highlighting/completion_selected_color can be seen behind.

---

Color text_editor/theme/highlighting/completion_font_color 

The script editor's autocompletion box text color.

---

Color text_editor/theme/highlighting/completion_scroll_color 

The script editor's autocompletion box scroll bar color.

---

Color text_editor/theme/highlighting/completion_scroll_hovered_color 

The script editor's autocompletion box scroll bar color when hovered or pressed with the mouse.

---

Color text_editor/theme/highlighting/completion_selected_color 

The script editor's autocompletion box background color for the currently selected line.

---

Color text_editor/theme/highlighting/control_flow_keyword_color 

The script editor's control flow keyword color (used for keywords like if, for, return, ...).

---

Color text_editor/theme/highlighting/current_line_color 

The script editor's background color for the line the caret is currently on. This should be set to a translucent color so that it can display on top of other line color modifiers such as text_editor/theme/highlighting/mark_color.

---

Color text_editor/theme/highlighting/doc_comment_color 

The script editor's documentation comment color. In GDScript, this is used for comments starting with ##. In C#, this is used for comments starting with /// or /**.

---

Color text_editor/theme/highlighting/engine_type_color 

The script editor's engine type color (Object, Mesh, Node, ...).

---

Color text_editor/theme/highlighting/executing_line_color 

The script editor's color for the debugger's executing line icon (displayed in the gutter).

---

Color text_editor/theme/highlighting/folded_code_region_color 

The script editor's background line highlighting color for folded code region.

---

Color text_editor/theme/highlighting/function_color 

The script editor's function call color.

Note: When using the GDScript syntax highlighter, this is only used when calling some functions since function definitions and global functions have their own colors text_editor/theme/highlighting/gdscript/function_definition_color and text_editor/theme/highlighting/gdscript/global_function_color.

---

Color text_editor/theme/highlighting/gdscript/annotation_color 

The GDScript syntax highlighter text color for annotations (e.g. @export).

---

Color text_editor/theme/highlighting/gdscript/function_definition_color 

The GDScript syntax highlighter text color for function definitions (e.g. the _ready in func _ready():).

---

Color text_editor/theme/highlighting/gdscript/global_function_color 

The GDScript syntax highlighter text color for global functions, such as the ones in @GlobalScope (e.g. preload()).

---

Color text_editor/theme/highlighting/gdscript/node_path_color 

The GDScript syntax highlighter text color for NodePath literals (e.g. ^"position:x").

---

Color text_editor/theme/highlighting/gdscript/node_reference_color 

The GDScript syntax highlighter text color for node reference literals (e.g. $"Sprite" and %"Sprite"]).

---

Color text_editor/theme/highlighting/gdscript/string_name_color 

The GDScript syntax highlighter text color for StringName literals (e.g. &"example").

---

Color text_editor/theme/highlighting/keyword_color 

The script editor's non-control flow keyword color (used for keywords like var, func, extends, ...).

---

Color text_editor/theme/highlighting/line_length_guideline_color 

The script editor's color for the line length guideline. The "hard" line length guideline will be drawn with this color, whereas the "soft" line length guideline will be drawn with half of its opacity.

---

Color text_editor/theme/highlighting/line_number_color 

The script editor's color for line numbers. See also text_editor/theme/highlighting/safe_line_number_color.

---

Color text_editor/theme/highlighting/mark_color 

The script editor's background color for lines with errors. This should be set to a translucent color so that it can display on top of other line color modifiers such as text_editor/theme/highlighting/current_line_color.

---

Color text_editor/theme/highlighting/member_variable_color 

The script editor's color for member variables on objects (e.g. self.some_property).

Note: This color is not used for local variable declaration and access.

---

Color text_editor/theme/highlighting/number_color 

The script editor's color for numbers (integer and floating-point).

---

Color text_editor/theme/highlighting/safe_line_number_color 

The script editor's color for type-safe line numbers. See also text_editor/theme/highlighting/line_number_color.

Note: Only displayed if text_editor/appearance/gutters/highlight_type_safe_lines is true.

---

Color text_editor/theme/highlighting/search_result_border_color 

The script editor's color for the border of search results. This border helps bring further attention to the search result. Set this color's opacity to 0 to disable the border.

---

Color text_editor/theme/highlighting/search_result_color 

The script editor's background color for search results.

---

Color text_editor/theme/highlighting/selection_color 

The script editor's background color for the currently selected text.

---

Color text_editor/theme/highlighting/string_color 

The script editor's color for strings (single-line and multi-line).

---

Color text_editor/theme/highlighting/string_placeholder_color 

The script editor's color for string placeholders, such as %s and {_}. Refer to the GDScript format strings documentation for more details.

Note: Only the default {_} placeholder patterns are highlighted for the String.format() method. Custom patterns still appear as plain strings.

---

Color text_editor/theme/highlighting/symbol_color 

The script editor's color for operators (( ) [ ] { } + - * /, ...).

---

Color text_editor/theme/highlighting/text_color 

The script editor's color for text not highlighted by any syntax highlighting rule.

---

Color text_editor/theme/highlighting/text_selected_color 

The script editor's background color for text. This should be set to a translucent color so that it can display on top of other line color modifiers such as text_editor/theme/highlighting/current_line_color.

---

Color text_editor/theme/highlighting/user_type_color 

The script editor's color for user-defined types (using class_name).

---

Color text_editor/theme/highlighting/warning_color 

The script editor's background color for lines with warnings. This should be set to a translucent color so that it can display on top of other line color modifiers such as text_editor/theme/highlighting/current_line_color.

---

Color text_editor/theme/highlighting/word_highlighted_color 

The script editor's color for words highlighted by selecting them. Only visible if text_editor/appearance/caret/highlight_all_occurrences is true.

---

String version_control/ssh_private_key_path 

Path to private SSH key file for the editor's Version Control integration credentials.

---

String version_control/ssh_public_key_path 

Path to public SSH key file for the editor's Version Control integration credentials.

---

String version_control/username 

Default username for editor's Version Control integration.

---

## Method Descriptions

void add_property_info(info: Dictionary) 

Adds a custom property info to a property. The dictionary must contain:

- name: String (the name of the property)
- type: int (see Variant.Type)
- optionally hint: int (see PropertyHint) and hint_string: String

```
var settings = EditorInterface.get_editor_settings()
settings.set("category/property_name", 0)
var property_info = {
    "name": "category/property_name",
    "type": TYPE_INT,
    "hint": PROPERTY_HINT_ENUM,
    "hint_string": "one,two,three"
}
settings.add_property_info(property_info)
```

```
var settings = GetEditorInterface().GetEditorSettings();
settings.Set("category/property_name", 0);
var propertyInfo = new Godot.Collections.Dictionary
{
    { "name", "category/propertyName" },
    { "type", Variant.Type.Int },
    { "hint", PropertyHint.Enum },
    { "hint_string", "one,two,three" },
};
settings.AddPropertyInfo(propertyInfo);
```

---

void add_shortcut(path: String, shortcut: Shortcut) 

Adds a shortcut whose path is specified by path.

The path determines how the shortcut is organized and displayed in the editor's shortcut settings. The path format affects the display as follows:

- "name" (no slash): Creates a category named name with the shortcut displayed as name.
- "category/name" (single slash): Displays as name in the category section.
- "category/name/extra" (multiple slashes): Extra path components are ignored, so this behaves the same as "category/name".

Note: Shortcuts are only saved to the editor settings if they differ from their original/default state. This means empty shortcuts that were originally empty will not persist between editor sessions and must be re-added. If a shortcut with the same path already exists, this method will update it with the new shortcut instead of creating a duplicate.

```gdscript
# Add a custom shortcut for a plugin action.
var my_shortcut = Shortcut.new()
var input_event = InputEventKey.new()
input_event.keycode = KEY_F5
input_event.ctrl_pressed = true
my_shortcut.events.append(input_event)
# This will appear under the "My Plugin" category as "Reload Data".
EditorInterface.get_editor_settings().add_shortcut("my_plugin/reload_data", my_shortcut)
# This will appear under the "Test Action" category as "Test Action".
EditorInterface.get_editor_settings().add_shortcut("test_action", my_shortcut)
```

---

bool check_changed_settings_in_group(setting_prefix: String) const 

Checks if any settings with the prefix setting_prefix exist in the set of changed settings. See also get_changed_settings().

---

void erase(property: String) 

Erases the setting whose name is specified by property.

---

PackedStringArray get_changed_settings() const 

Gets an array of the settings which have been changed since the last save. Note that internally changed_settings is cleared after a successful save, so generally the most appropriate place to use this method is when processing NOTIFICATION_EDITOR_SETTINGS_CHANGED.

---

PackedStringArray get_favorites() const 

Returns the list of favorite files and directories for this project.

---

Variant get_project_metadata(section: String, key: String, default: Variant = null) const 

Returns project-specific metadata for the section and key specified. If the metadata doesn't exist, default will be returned instead. See also set_project_metadata().

---

PackedStringArray get_recent_dirs() const 

Returns the list of recently visited folders in the file dialog for this project.

---

Variant get_setting(name: String) const 

Returns the value of the setting specified by name. This is equivalent to using Object.get() on the EditorSettings instance.

---

Shortcut get_shortcut(path: String) const 

Returns the shortcut specified by path. Tries to find a built-in action if no shortcut with the provided path is found in the shortcut list. If found, adds it to the list and returns it, otherwise returns null.

---

PackedStringArray get_shortcut_list() 

Returns the list of stored shortcut paths.

---

bool has_setting(name: String) const 

Returns true if the setting specified by name exists, false otherwise.

---

bool has_shortcut(path: String) const 

Returns true if the shortcut specified by path exists, false otherwise.

---

bool is_shortcut(path: String, event: InputEvent) const 

Returns true if the shortcut specified by path matches the event specified by event, false otherwise.

---

void mark_setting_changed(setting: String) 

Marks the passed editor setting as being changed, see get_changed_settings(). Only settings which exist (see has_setting()) will be accepted.

---

void remove_shortcut(path: String) 

Removes the shortcut specified by path.

---

void set_builtin_action_override(name: String, actions_list: Array[InputEvent]) 

Overrides the built-in editor action name with the input actions defined in actions_list.

---

void set_favorites(dirs: PackedStringArray) 

Sets the list of favorite files and directories for this project.

---

void set_initial_value(name: StringName, value: Variant, update_current: bool) 

Sets the initial value of the setting specified by name to value. This is used to provide a value for the Revert button in the Editor Settings. If update_current is true, the setting is reset to value as well.

---

void set_project_metadata(section: String, key: String, data: Variant) 

Sets project-specific metadata with the section, key and data specified. This metadata is stored outside the project folder and therefore won't be checked into version control. See also get_project_metadata().

---

void set_recent_dirs(dirs: PackedStringArray) 

Sets the list of recently visited folders in the file dialog for this project.

---

void set_setting(name: String, value: Variant) 

Sets the value of the setting specified by name. This is equivalent to using Object.set() on the EditorSettings instance.
# EditorSyntaxHighlighter

Inherits: SyntaxHighlighter < Resource < RefCounted < Object

Inherited By: GDScriptSyntaxHighlighter

Base class for SyntaxHighlighter used by the ScriptEditor.

## Description

Base class that all SyntaxHighlighters used by the ScriptEditor extend from.

Add a syntax highlighter to an individual script by calling ScriptEditorBase.add_syntax_highlighter(). To apply to all scripts on open, call ScriptEditor.register_syntax_highlighter().

## Methods

EditorSyntaxHighlighter | _create() virtual const
String | _get_name() virtual const
PackedStringArray | _get_supported_languages() virtual const

---

## Method Descriptions

EditorSyntaxHighlighter _create() virtual const 

Virtual method which creates a new instance of the syntax highlighter.

---

String _get_name() virtual const 

Virtual method which can be overridden to return the syntax highlighter name.

---

PackedStringArray _get_supported_languages() virtual const 

Virtual method which can be overridden to return the supported language names.
# Environment

Inherits: Resource < RefCounted < Object

Resource for environment nodes (like WorldEnvironment) that define multiple rendering options.

## Description

Resource for environment nodes (like WorldEnvironment) that define multiple environment operations (such as background Sky or Color, ambient light, fog, depth-of-field...). These parameters affect the final render of the scene. The order of these operations is:

- Depth of Field Blur
- Auto Exposure
- Glow
- Tonemap
- Adjustments

## Tutorials

- Environment and post-processing
- High dynamic range lighting
- 3D Material Testers Demo [https://godotengine.org/asset-library/asset/2742]
- Third Person Shooter (TPS) Demo [https://godotengine.org/asset-library/asset/2710]

## Properties

float | adjustment_brightness | 1.0
Texture | adjustment_color_correction |
float | adjustment_contrast | 1.0
bool | adjustment_enabled | false
float | adjustment_saturation | 1.0
Color | ambient_light_color | Color(0, 0, 0, 1)
float | ambient_light_energy | 1.0
float | ambient_light_sky_contribution | 1.0
AmbientSource | ambient_light_source | 0
int | background_camera_feed_id | 1
int | background_canvas_max_layer | 0
Color | background_color | Color(0, 0, 0, 1)
float | background_energy_multiplier | 1.0
float | background_intensity | 30000.0
BGMode | background_mode | 0
float | fog_aerial_perspective | 0.0
float | fog_density | 0.01
float | fog_depth_begin | 10.0
float | fog_depth_curve | 1.0
float | fog_depth_end | 100.0
bool | fog_enabled | false
float | fog_height | 0.0
float | fog_height_density | 0.0
Color | fog_light_color | Color(0.518, 0.553, 0.608, 1)
float | fog_light_energy | 1.0
FogMode | fog_mode | 0
float | fog_sky_affect | 1.0
float | fog_sun_scatter | 0.0
GlowBlendMode | glow_blend_mode | 1
float | glow_bloom | 0.0
bool | glow_enabled | false
float | glow_hdr_luminance_cap | 12.0
float | glow_hdr_scale | 2.0
float | glow_hdr_threshold | 1.0
float | glow_intensity | 0.3
float | glow_levels/1 | 0.0
float | glow_levels/2 | 0.8
float | glow_levels/3 | 0.4
float | glow_levels/4 | 0.1
float | glow_levels/5 | 0.0
float | glow_levels/6 | 0.0
float | glow_levels/7 | 0.0
Texture | glow_map |
float | glow_map_strength | 0.8
float | glow_mix | 0.05
bool | glow_normalized | false
float | glow_strength | 1.0
ReflectionSource | reflected_light_source | 0
float | sdfgi_bounce_feedback | 0.5
float | sdfgi_cascade0_distance | 12.8
int | sdfgi_cascades | 4
bool | sdfgi_enabled | false
float | sdfgi_energy | 1.0
float | sdfgi_max_distance | 204.8
float | sdfgi_min_cell_size | 0.2
float | sdfgi_normal_bias | 1.1
float | sdfgi_probe_bias | 1.1
bool | sdfgi_read_sky_light | true
bool | sdfgi_use_occlusion | false
SDFGIYScale | sdfgi_y_scale | 1
Sky | sky |
float | sky_custom_fov | 0.0
Vector3 | sky_rotation | Vector3(0, 0, 0)
float | ssao_ao_channel_affect | 0.0
float | ssao_detail | 0.5
bool | ssao_enabled | false
float | ssao_horizon | 0.06
float | ssao_intensity | 2.0
float | ssao_light_affect | 0.0
float | ssao_power | 1.5
float | ssao_radius | 1.0
float | ssao_sharpness | 0.98
bool | ssil_enabled | false
float | ssil_intensity | 1.0
float | ssil_normal_rejection | 1.0
float | ssil_radius | 5.0
float | ssil_sharpness | 0.98
float | ssr_depth_tolerance | 0.5
bool | ssr_enabled | false
float | ssr_fade_in | 0.15
float | ssr_fade_out | 2.0
int | ssr_max_steps | 64
float | tonemap_agx_contrast | 1.25
float | tonemap_agx_white | 16.29
float | tonemap_exposure | 1.0
ToneMapper | tonemap_mode | 0
float | tonemap_white | 1.0
Color | volumetric_fog_albedo | Color(1, 1, 1, 1)
float | volumetric_fog_ambient_inject | 0.0
float | volumetric_fog_anisotropy | 0.2
float | volumetric_fog_density | 0.05
float | volumetric_fog_detail_spread | 2.0
Color | volumetric_fog_emission | Color(0, 0, 0, 1)
float | volumetric_fog_emission_energy | 1.0
bool | volumetric_fog_enabled | false
float | volumetric_fog_gi_inject | 1.0
float | volumetric_fog_length | 64.0
float | volumetric_fog_sky_affect | 1.0
float | volumetric_fog_temporal_reprojection_amount | 0.9
bool | volumetric_fog_temporal_reprojection_enabled | true

## Methods

float | get_glow_level(idx: int) const
void | set_glow_level(idx: int, intensity: float)

---

## Enumerations

enum BGMode
BGMode BG_CLEAR_COLOR = 0

Clears the background using the clear color defined in ProjectSettings.rendering/environment/defaults/default_clear_color.

BGMode BG_COLOR = 1

Clears the background using a custom clear color.

BGMode BG_SKY = 2

Displays a user-defined sky in the background.

BGMode BG_CANVAS = 3

Displays a CanvasLayer in the background.

BGMode BG_KEEP = 4

Keeps on screen every pixel drawn in the background. This is the fastest background mode, but it can only be safely used in fully-interior scenes (no visible sky or sky reflections). If enabled in a scene where the background is visible, "ghost trail" artifacts will be visible when moving the camera.

BGMode BG_CAMERA_FEED = 5

Displays a camera feed in the background.

BGMode BG_MAX = 6

Represents the size of the BGMode enum.

---

enum AmbientSource
AmbientSource AMBIENT_SOURCE_BG = 0

Gather ambient light from whichever source is specified as the background.

AmbientSource AMBIENT_SOURCE_DISABLED = 1

Disable ambient light. This provides a slight performance boost over AMBIENT_SOURCE_SKY.

AmbientSource AMBIENT_SOURCE_COLOR = 2

Specify a specific Color for ambient light. This provides a slight performance boost over AMBIENT_SOURCE_SKY.

AmbientSource AMBIENT_SOURCE_SKY = 3

Gather ambient light from the Sky regardless of what the background is.

---

enum ReflectionSource
ReflectionSource REFLECTION_SOURCE_BG = 0

Use the background for reflections.

ReflectionSource REFLECTION_SOURCE_DISABLED = 1

Disable reflections. This provides a slight performance boost over other options.

ReflectionSource REFLECTION_SOURCE_SKY = 2

Use the Sky for reflections regardless of what the background is.

---

enum ToneMapper
ToneMapper TONE_MAPPER_LINEAR = 0

Does not modify color data, resulting in a linear tonemapping curve which unnaturally clips bright values, causing bright lighting to look blown out. The simplest and fastest tonemapper.

ToneMapper TONE_MAPPER_REINHARDT = 1

A simple tonemapping curve that rolls off bright values to prevent clipping. This results in an image that can appear dull and low contrast. Slower than TONE_MAPPER_LINEAR.

Note: When tonemap_white is left at the default value of 1.0, TONE_MAPPER_REINHARDT produces an identical image to TONE_MAPPER_LINEAR.

ToneMapper TONE_MAPPER_FILMIC = 2

Uses a film-like tonemapping curve to prevent clipping of bright values and provide better contrast than TONE_MAPPER_REINHARDT. Slightly slower than TONE_MAPPER_REINHARDT.

Note: This tonemapper does not support HDR output because it produces output in the SDR range. It is recommended to use a different tonemapper when rendering to an HDR screen.

ToneMapper TONE_MAPPER_ACES = 3

Uses a high-contrast film-like tonemapping curve and desaturates bright values for a more realistic appearance. Slightly slower than TONE_MAPPER_FILMIC.

Note: This tonemapping operator is called "ACES Fitted" in Godot 3.x.

Note: This tonemapper does not support HDR output because it produces output in the SDR range. It is recommended to use a different tonemapper when rendering to an HDR screen.

ToneMapper TONE_MAPPER_AGX = 4

Uses an adjustable film-like tonemapping curve and desaturates bright values for a more realistic appearance. Better than other tonemappers at maintaining the hue of colors as they become brighter. The slowest tonemapping option.

---

enum GlowBlendMode
GlowBlendMode GLOW_BLEND_MODE_ADDITIVE = 0

Adds the glow effect to the scene.

GlowBlendMode GLOW_BLEND_MODE_SCREEN = 1

Adds the glow effect to the scene after modifying the glow influence based on the scene value; dark values will be highly influenced by glow and bright values will not be influenced by glow. This approach avoids bright values becoming overly bright from the glow effect. tonemap_white is used to determine the maximum scene value where the glow should have no influence. When tonemap_mode is set to TONE_MAPPER_LINEAR and Viewport.use_hdr_2d is true, the parent window's Window.get_output_max_linear_value() will be used as the maximum scene value.

GlowBlendMode GLOW_BLEND_MODE_SOFTLIGHT = 2

Adds the glow effect to the tonemapped image after modifying the glow influence based on the image value; dark values and bright values will not be influenced by glow and mid-range values will be highly influenced by glow. This approach avoids bright values becoming overly bright from the glow effect. The glow will have the largest influence on image values of 0.25 and will have no influence when applied to image values greater than 1.0.

Note: This blend mode does not support HDR output because expects a maximum output value of 1.0. It is recommended to use a different blend mode when rendering to an HDR screen.

GlowBlendMode GLOW_BLEND_MODE_REPLACE = 3

Replaces all pixels' color by the glow effect. This can be used to simulate a full-screen blur effect by tweaking the glow parameters to match the original image's brightness or to preview glow configuration in the editor.

GlowBlendMode GLOW_BLEND_MODE_MIX = 4

Mixes the glow image with the scene image. Best used with glow_bloom to avoid darkening the scene.

---

enum FogMode
FogMode FOG_MODE_EXPONENTIAL = 0

Use a physically-based fog model defined primarily by fog density.

FogMode FOG_MODE_DEPTH = 1

Use a simple fog model defined by start and end positions and a custom curve. While not physically accurate, this model can be useful when you need more artistic control.

---

enum SDFGIYScale
SDFGIYScale SDFGI_Y_SCALE_50_PERCENT = 0

Use 50% scale for SDFGI on the Y (vertical) axis. SDFGI cells will be twice as short as they are wide. This allows providing increased GI detail and reduced light leaking with thin floors and ceilings. This is usually the best choice for scenes that don't feature much verticality.

SDFGIYScale SDFGI_Y_SCALE_75_PERCENT = 1

Use 75% scale for SDFGI on the Y (vertical) axis. This is a balance between the 50% and 100% SDFGI Y scales.

SDFGIYScale SDFGI_Y_SCALE_100_PERCENT = 2

Use 100% scale for SDFGI on the Y (vertical) axis. SDFGI cells will be as tall as they are wide. This is usually the best choice for highly vertical scenes. The downside is that light leaking may become more noticeable with thin floors and ceilings.

---

## Property Descriptions

float adjustment_brightness = 1.0 

- void set_adjustment_brightness(value: float)
- float get_adjustment_brightness()

Applies a simple brightness adjustment to the rendered image after tonemaping. To adjust scene brightness use tonemap_exposure instead, which is applied before tonemapping and thus less prone to issues with bright colors. Effective only if adjustment_enabled is true.

---

Texture adjustment_color_correction 

- void set_adjustment_color_correction(value: Texture)
- Texture get_adjustment_color_correction()

The Texture2D or Texture3D lookup table (LUT) to use for the built-in post-process color grading. Can use a GradientTexture1D for a 1-dimensional LUT, or a Texture3D for a more complex LUT. Effective only if adjustment_enabled is true.

Note: Color correction does not currently support HDR output due to only supporting values in the SDR (0.0 to 1.0) range.

---

float adjustment_contrast = 1.0 

- void set_adjustment_contrast(value: float)
- float get_adjustment_contrast()

Increasing adjustment_contrast will make dark values darker and bright values brighter. This simple adjustment is applied to the rendered image after tonemaping. When set to a value greater than 1.0, adjustment_contrast is prone to clipping colors that become too bright or too dark. Effective only if adjustment_enabled is true.

---

bool adjustment_enabled = false 

- void set_adjustment_enabled(value: bool)
- bool is_adjustment_enabled()

If true, enables the adjustment_* properties provided by this resource. If false, modifications to the adjustment_* properties will have no effect on the rendered scene.

---

float adjustment_saturation = 1.0 

- void set_adjustment_saturation(value: float)
- float get_adjustment_saturation()

Applies a simple saturation adjustment to the rendered image after tonemaping. When adjustment_saturation is set to 0.0, the rendered image will be fully converted to a grayscale image. Effective only if adjustment_enabled is true.

---

Color ambient_light_color = Color(0, 0, 0, 1) 

- void set_ambient_light_color(value: Color)
- Color get_ambient_light_color()

The ambient light's Color. Only effective if ambient_light_sky_contribution is lower than 1.0 (exclusive).

---

float ambient_light_energy = 1.0 

- void set_ambient_light_energy(value: float)
- float get_ambient_light_energy()

The ambient light's energy. The higher the value, the stronger the light. Only effective if ambient_light_sky_contribution is lower than 1.0 (exclusive).

---

float ambient_light_sky_contribution = 1.0 

- void set_ambient_light_sky_contribution(value: float)
- float get_ambient_light_sky_contribution()

Defines the amount of light that the sky brings on the scene. A value of 0.0 means that the sky's light emission has no effect on the scene illumination, thus all ambient illumination is provided by the ambient light. On the contrary, a value of 1.0 means that all the light that affects the scene is provided by the sky, thus the ambient light parameter has no effect on the scene.

Note: ambient_light_sky_contribution is internally clamped between 0.0 and 1.0 (inclusive).

---

AmbientSource ambient_light_source = 0 

- void set_ambient_source(value: AmbientSource)
- AmbientSource get_ambient_source()

The ambient light source to use for rendering materials and global illumination.

---

int background_camera_feed_id = 1 

- void set_camera_feed_id(value: int)
- int get_camera_feed_id()

The ID of the camera feed to show in the background.

---

int background_canvas_max_layer = 0 

- void set_canvas_max_layer(value: int)
- int get_canvas_max_layer()

The maximum layer ID to display. Only effective when using the BG_CANVAS background mode.

---

Color background_color = Color(0, 0, 0, 1) 

- void set_bg_color(value: Color)
- Color get_bg_color()

The Color displayed for clear areas of the scene. Only effective when using the BG_COLOR background mode.

---

float background_energy_multiplier = 1.0 

- void set_bg_energy_multiplier(value: float)
- float get_bg_energy_multiplier()

Multiplier for background energy. Increase to make background brighter, decrease to make background dimmer.

---

float background_intensity = 30000.0 

- void set_bg_intensity(value: float)
- float get_bg_intensity()

Luminance of background measured in nits (candela per square meter). Only used when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is enabled. The default value is roughly equivalent to the sky at midday.

---

BGMode background_mode = 0 

- void set_background(value: BGMode)
- BGMode get_background()

The background mode.

---

float fog_aerial_perspective = 0.0 

- void set_fog_aerial_perspective(value: float)
- float get_fog_aerial_perspective()

If set above 0.0 (exclusive), blends between the fog's color and the color of the background Sky, as read from the radiance cubemap. This has a small performance cost when set above 0.0. Must have background_mode set to BG_SKY.

This is useful to simulate aerial perspective [https://en.wikipedia.org/wiki/Aerial_perspective] in large scenes with low density fog. However, it is not very useful for high-density fog, as the sky will shine through. When set to 1.0, the fog color comes completely from the Sky. If set to 0.0, aerial perspective is disabled.

Notice that this does not sample the Sky directly, but rather the radiance cubemap. The cubemap is sampled at a mipmap level depending on the depth of the rendered pixel; the farther away, the higher the resolution of the sampled mipmap. This results in the actual color being a blurred version of the sky, with more blur closer to the camera. The highest mipmap resolution is used at a depth of Camera3D.far.

---

float fog_density = 0.01 

- void set_fog_density(value: float)
- float get_fog_density()

The fog density to be used. This is demonstrated in different ways depending on the fog_mode mode chosen:

Exponential Fog Mode: Higher values result in denser fog. The fog rendering is exponential like in real life.

Depth Fog mode: The maximum intensity of the deep fog, effect will appear in the distance (relative to the camera). At 1.0 the fog will fully obscure the scene, at 0.0 the fog will not be visible.

---

float fog_depth_begin = 10.0 

- void set_fog_depth_begin(value: float)
- float get_fog_depth_begin()

The fog's depth starting distance from the camera. Only available when fog_mode is set to FOG_MODE_DEPTH.

---

float fog_depth_curve = 1.0 

- void set_fog_depth_curve(value: float)
- float get_fog_depth_curve()

The fog depth's intensity curve. A number of presets are available in the Inspector by right-clicking the curve. Only available when fog_mode is set to FOG_MODE_DEPTH.

---

float fog_depth_end = 100.0 

- void set_fog_depth_end(value: float)
- float get_fog_depth_end()

The fog's depth end distance from the camera. If this value is set to 0, it will be equal to the current camera's Camera3D.far value. Only available when fog_mode is set to FOG_MODE_DEPTH.

---

bool fog_enabled = false 

- void set_fog_enabled(value: bool)
- bool is_fog_enabled()

If true, fog effects are enabled.

---

float fog_height = 0.0 

- void set_fog_height(value: float)
- float get_fog_height()

The height at which the height fog effect begins.

---

float fog_height_density = 0.0 

- void set_fog_height_density(value: float)
- float get_fog_height_density()

The density used to increase fog as height decreases. To make fog increase as height increases, use a negative value.

---

Color fog_light_color = Color(0.518, 0.553, 0.608, 1) 

- void set_fog_light_color(value: Color)
- Color get_fog_light_color()

The fog's color.

---

float fog_light_energy = 1.0 

- void set_fog_light_energy(value: float)
- float get_fog_light_energy()

The fog's brightness. Higher values result in brighter fog.

---

FogMode fog_mode = 0 

- void set_fog_mode(value: FogMode)
- FogMode get_fog_mode()

The fog mode.

---

float fog_sky_affect = 1.0 

- void set_fog_sky_affect(value: float)
- float get_fog_sky_affect()

The factor to use when affecting the sky with non-volumetric fog. 1.0 means that fog can fully obscure the sky. Lower values reduce the impact of fog on sky rendering, with 0.0 not affecting sky rendering at all.

Note: fog_sky_affect has no visual effect if fog_aerial_perspective is 1.0.

---

float fog_sun_scatter = 0.0 

- void set_fog_sun_scatter(value: float)
- float get_fog_sun_scatter()

If set above 0.0, renders the scene's directional light(s) in the fog color depending on the view angle. This can be used to give the impression that the sun is "piercing" through the fog.

---

GlowBlendMode glow_blend_mode = 1 

- void set_glow_blend_mode(value: GlowBlendMode)
- GlowBlendMode get_glow_blend_mode()

The glow blending mode.

Note: The Compatibility renderer always uses GLOW_BLEND_MODE_SCREEN and glow_blend_mode will have no effect.

---

float glow_bloom = 0.0 

- void set_glow_bloom(value: float)
- float get_glow_bloom()

The bloom's intensity. If set to a value higher than 0, this will make glow visible in areas darker than the glow_hdr_threshold.

---

bool glow_enabled = false 

- void set_glow_enabled(value: bool)
- bool is_glow_enabled()

If true, the glow effect is enabled. This simulates real world atmosphere and eye/camera behavior by causing bright pixels to bleed onto surrounding pixels.

Note: When using the Mobile rendering method, glow looks different due to the lower dynamic range available in the Mobile rendering method.

Note: When using the Compatibility rendering method, glow uses a different implementation with some properties being unavailable and hidden from the inspector: glow_levels/*, glow_normalized, glow_strength, glow_blend_mode, glow_mix, glow_map, and glow_map_strength. This implementation is optimized to run on low-end devices and is less flexible as a result.

---

float glow_hdr_luminance_cap = 12.0 

- void set_glow_hdr_luminance_cap(value: float)
- float get_glow_hdr_luminance_cap()

The higher threshold of the HDR glow. Areas brighter than this threshold will be clamped for the purposes of the glow effect.

---

float glow_hdr_scale = 2.0 

- void set_glow_hdr_bleed_scale(value: float)
- float get_glow_hdr_bleed_scale()

Smooths the transition between values that are below and above glow_hdr_threshold by reducing the amount of glow generated by values that are close to glow_hdr_threshold. Values above glow_hdr_threshold + glow_hdr_scale will not have glow reduced in this way.

---

float glow_hdr_threshold = 1.0 

- void set_glow_hdr_bleed_threshold(value: float)
- float get_glow_hdr_bleed_threshold()

The lower threshold of the HDR glow. When using the Mobile rendering method (which only supports a lower dynamic range up to 2.0), this may need to be below 1.0 for glow to be visible. A value of 0.9 works well in this case. This value also needs to be decreased below 1.0 when using glow in 2D, as 2D rendering is performed in SDR.

---

float glow_intensity = 0.3 

- void set_glow_intensity(value: float)
- float get_glow_intensity()

The overall brightness multiplier that is applied to the glow effect just before it is blended with the scene. When using the Mobile rendering method (which only supports a lower dynamic range up to 2.0), this should be increased to 1.5 to compensate.

---

float glow_levels/1 = 0.0 

- void set_glow_level(idx: int, intensity: float)
- float get_glow_level(idx: int) const

The intensity of the 1st level of glow. This is the most "local" level (least blurry).

Note: glow_levels/1 has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_levels/2 = 0.8 

- void set_glow_level(idx: int, intensity: float)
- float get_glow_level(idx: int) const

The intensity of the 2nd level of glow.

Note: glow_levels/2 has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_levels/3 = 0.4 

- void set_glow_level(idx: int, intensity: float)
- float get_glow_level(idx: int) const

The intensity of the 3rd level of glow.

Note: glow_levels/3 has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_levels/4 = 0.1 

- void set_glow_level(idx: int, intensity: float)
- float get_glow_level(idx: int) const

The intensity of the 4th level of glow.

Note: glow_levels/4 has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_levels/5 = 0.0 

- void set_glow_level(idx: int, intensity: float)
- float get_glow_level(idx: int) const

The intensity of the 5th level of glow.

Note: glow_levels/5 has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_levels/6 = 0.0 

- void set_glow_level(idx: int, intensity: float)
- float get_glow_level(idx: int) const

The intensity of the 6th level of glow.

Note: glow_levels/6 has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_levels/7 = 0.0 

- void set_glow_level(idx: int, intensity: float)
- float get_glow_level(idx: int) const

The intensity of the 7th level of glow. This is the most "global" level (blurriest).

Note: glow_levels/7 has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

Texture glow_map 

- void set_glow_map(value: Texture)
- Texture get_glow_map()

The texture that should be used as a glow map to multiply the resulting glow color according to glow_map_strength. This can be used to create a "lens dirt" effect. The texture's RGB color channels are used for modulation, but the alpha channel is ignored.

Note: The texture will be stretched to fit the screen. Therefore, it's recommended to use a texture with an aspect ratio that matches your project's base aspect ratio (typically 16:9).

Note: glow_map has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_map_strength = 0.8 

- void set_glow_map_strength(value: float)
- float get_glow_map_strength()

How strong of an influence the glow_map should have on the overall glow effect. A strength of 0.0 means the glow map has no influence, while a strength of 1.0 means the glow map has full influence.

Note: If the glow map has black areas, a value of 1.0 can also turn off the glow effect entirely in specific areas of the screen.

Note: glow_map_strength has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_mix = 0.05 

- void set_glow_mix(value: float)
- float get_glow_mix()

When using the GLOW_BLEND_MODE_MIX glow_blend_mode, this controls how much the source image is blended with the glow layer. A value of 0.0 makes the glow rendering invisible, while a value of 1.0 is equivalent to GLOW_BLEND_MODE_REPLACE.

Note: glow_mix has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

bool glow_normalized = false 

- void set_glow_normalized(value: bool)
- bool is_glow_normalized()

If true, glow levels will be normalized so that summed together their intensities equal 1.0.

Note: glow_normalized has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

float glow_strength = 1.0 

- void set_glow_strength(value: float)
- float get_glow_strength()

The strength that is used when blurring across the screen to generate the glow effect. This affects the distance and intensity of the blur. When using the Mobile rendering method, this should be increased to compensate for the lower dynamic range.

Note: glow_strength has no effect when using the Compatibility rendering method, due to this rendering method using a simpler glow implementation optimized for low-end devices.

---

ReflectionSource reflected_light_source = 0 

- void set_reflection_source(value: ReflectionSource)
- ReflectionSource get_reflection_source()

The reflected (specular) light source.

---

float sdfgi_bounce_feedback = 0.5 

- void set_sdfgi_bounce_feedback(value: float)
- float get_sdfgi_bounce_feedback()

The energy multiplier applied to light every time it bounces from a surface when using SDFGI. Values greater than 0.0 will simulate multiple bounces, resulting in a more realistic appearance. Increasing sdfgi_bounce_feedback generally has no performance impact. See also sdfgi_energy.

Note: Values greater than 0.5 can cause infinite feedback loops and should be avoided in scenes with bright materials.

Note: If sdfgi_bounce_feedback is 0.0, indirect lighting will not be represented in reflections as light will only bounce one time.

---

float sdfgi_cascade0_distance = 12.8 

- void set_sdfgi_cascade0_distance(value: float)
- float get_sdfgi_cascade0_distance()

Note: This property is linked to sdfgi_min_cell_size and sdfgi_max_distance. Changing its value will automatically change those properties as well.

---

int sdfgi_cascades = 4 

- void set_sdfgi_cascades(value: int)
- int get_sdfgi_cascades()

The number of cascades to use for SDFGI (between 1 and 8). A higher number of cascades allows displaying SDFGI further away while preserving detail up close, at the cost of performance. When using SDFGI on small-scale levels, sdfgi_cascades can often be decreased between 1 and 4 to improve performance.

---

bool sdfgi_enabled = false 

- void set_sdfgi_enabled(value: bool)
- bool is_sdfgi_enabled()

If true, enables signed distance field global illumination for meshes that have their GeometryInstance3D.gi_mode set to GeometryInstance3D.GI_MODE_STATIC. SDFGI is a real-time global illumination technique that works well with procedurally generated and user-built levels, including in situations where geometry is created during gameplay. The signed distance field is automatically generated around the camera as it moves. Dynamic lights are supported, but dynamic occluders and emissive surfaces are not.

Note: SDFGI is only supported in the Forward+ rendering method, not Mobile or Compatibility.

Performance: SDFGI is relatively demanding on the GPU and is not suited to low-end hardware such as integrated graphics (consider LightmapGI instead). To improve SDFGI performance, enable ProjectSettings.rendering/global_illumination/gi/use_half_resolution in the Project Settings.

Note: Meshes should have sufficiently thick walls to avoid light leaks (avoid one-sided walls). For interior levels, enclose your level geometry in a sufficiently large box and bridge the loops to close the mesh.

---

float sdfgi_energy = 1.0 

- void set_sdfgi_energy(value: float)
- float get_sdfgi_energy()

The energy multiplier to use for SDFGI. Higher values will result in brighter indirect lighting and reflections. See also sdfgi_bounce_feedback.

---

float sdfgi_max_distance = 204.8 

- void set_sdfgi_max_distance(value: float)
- float get_sdfgi_max_distance()

The maximum distance at which SDFGI is visible. Beyond this distance, environment lighting or other sources of GI such as ReflectionProbe will be used as a fallback.

Note: This property is linked to sdfgi_min_cell_size and sdfgi_cascade0_distance. Changing its value will automatically change those properties as well.

---

float sdfgi_min_cell_size = 0.2 

- void set_sdfgi_min_cell_size(value: float)
- float get_sdfgi_min_cell_size()

The cell size to use for the closest SDFGI cascade (in 3D units). Lower values allow SDFGI to be more precise up close, at the cost of making SDFGI updates more demanding. This can cause stuttering when the camera moves fast. Higher values allow SDFGI to cover more ground, while also reducing the performance impact of SDFGI updates.

Note: This property is linked to sdfgi_max_distance and sdfgi_cascade0_distance. Changing its value will automatically change those properties as well.

---

float sdfgi_normal_bias = 1.1 

- void set_sdfgi_normal_bias(value: float)
- float get_sdfgi_normal_bias()

The normal bias to use for SDFGI probes. Increasing this value can reduce visible streaking artifacts on sloped surfaces, at the cost of increased light leaking.

---

float sdfgi_probe_bias = 1.1 

- void set_sdfgi_probe_bias(value: float)
- float get_sdfgi_probe_bias()

The constant bias to use for SDFGI probes. Increasing this value can reduce visible streaking artifacts on sloped surfaces, at the cost of increased light leaking.

---

bool sdfgi_read_sky_light = true 

- void set_sdfgi_read_sky_light(value: bool)
- bool is_sdfgi_reading_sky_light()

If true, SDFGI takes the environment lighting into account. This should be set to false for interior scenes.

---

bool sdfgi_use_occlusion = false 

- void set_sdfgi_use_occlusion(value: bool)
- bool is_sdfgi_using_occlusion()

If true, SDFGI uses an occlusion detection approach to reduce light leaking. Occlusion may however introduce dark blotches in certain spots, which may be undesired in mostly outdoor scenes. sdfgi_use_occlusion has a performance impact and should only be enabled when needed.

---

SDFGIYScale sdfgi_y_scale = 1 

- void set_sdfgi_y_scale(value: SDFGIYScale)
- SDFGIYScale get_sdfgi_y_scale()

The Y scale to use for SDFGI cells. Lower values will result in SDFGI cells being packed together more closely on the Y axis. This is used to balance between quality and covering a lot of vertical ground. sdfgi_y_scale should be set depending on how vertical your scene is (and how fast your camera may move on the Y axis).

---

Sky sky 

- void set_sky(value: Sky)
- Sky get_sky()

The Sky resource used for this Environment.

---

float sky_custom_fov = 0.0 

- void set_sky_custom_fov(value: float)
- float get_sky_custom_fov()

If set to a value greater than 0.0, overrides the field of view to use for sky rendering. If set to 0.0, the same FOV as the current Camera3D is used for sky rendering.

---

Vector3 sky_rotation = Vector3(0, 0, 0) 

- void set_sky_rotation(value: Vector3)
- Vector3 get_sky_rotation()

The rotation to use for sky rendering.

---

float ssao_ao_channel_affect = 0.0 

- void set_ssao_ao_channel_affect(value: float)
- float get_ssao_ao_channel_affect()

The screen-space ambient occlusion intensity on materials that have an AO texture defined. Values higher than 0 will make the SSAO effect visible in areas darkened by AO textures.

---

float ssao_detail = 0.5 

- void set_ssao_detail(value: float)
- float get_ssao_detail()

Sets the strength of the additional level of detail for the screen-space ambient occlusion effect. A high value makes the detail pass more prominent, but it may contribute to aliasing in your final image.

---

bool ssao_enabled = false 

- void set_ssao_enabled(value: bool)
- bool is_ssao_enabled()

If true, the screen-space ambient occlusion effect is enabled. This darkens objects' corners and cavities to simulate ambient light not reaching the entire object as in real life. This works well for small, dynamic objects, but baked lighting or ambient occlusion textures will do a better job at displaying ambient occlusion on large static objects. Godot uses a form of SSAO called Adaptive Screen Space Ambient Occlusion which is itself a form of Horizon Based Ambient Occlusion.

Note: SSAO is only supported in the Forward+ and Compatibility rendering methods, not Mobile.

---

float ssao_horizon = 0.06 

- void set_ssao_horizon(value: float)
- float get_ssao_horizon()

The threshold for considering whether a given point on a surface is occluded or not represented as an angle from the horizon mapped into the 0.0-1.0 range. A value of 1.0 results in no occlusion.

---

float ssao_intensity = 2.0 

- void set_ssao_intensity(value: float)
- float get_ssao_intensity()

The primary screen-space ambient occlusion intensity. Acts as a multiplier for the screen-space ambient occlusion effect. A higher value results in darker occlusion.

---

float ssao_light_affect = 0.0 

- void set_ssao_direct_light_affect(value: float)
- float get_ssao_direct_light_affect()

The screen-space ambient occlusion intensity in direct light. In real life, ambient occlusion only applies to indirect light, which means its effects can't be seen in direct light. Values higher than 0 will make the SSAO effect visible in direct light.

---

float ssao_power = 1.5 

- void set_ssao_power(value: float)
- float get_ssao_power()

The distribution of occlusion. A higher value results in darker occlusion, similar to ssao_intensity, but with a sharper falloff.

---

float ssao_radius = 1.0 

- void set_ssao_radius(value: float)
- float get_ssao_radius()

The distance at which objects can occlude each other when calculating screen-space ambient occlusion. Higher values will result in occlusion over a greater distance at the cost of performance and quality.

---

float ssao_sharpness = 0.98 

- void set_ssao_sharpness(value: float)
- float get_ssao_sharpness()

The amount that the screen-space ambient occlusion effect is allowed to blur over the edges of objects. Setting too high will result in aliasing around the edges of objects. Setting too low will make object edges appear blurry.

---

bool ssil_enabled = false 

- void set_ssil_enabled(value: bool)
- bool is_ssil_enabled()

If true, the screen-space indirect lighting effect is enabled. Screen space indirect lighting is a form of indirect lighting that allows diffuse light to bounce between nearby objects. Screen-space indirect lighting works very similarly to screen-space ambient occlusion, in that it only affects a limited range. It is intended to be used along with a form of proper global illumination like SDFGI or VoxelGI. Screen-space indirect lighting is not affected by individual light's Light3D.light_indirect_energy.

Note: SSIL is only supported in the Forward+ rendering method, not Mobile or Compatibility.

---

float ssil_intensity = 1.0 

- void set_ssil_intensity(value: float)
- float get_ssil_intensity()

The brightness multiplier for the screen-space indirect lighting effect. A higher value will result in brighter light.

---

float ssil_normal_rejection = 1.0 

- void set_ssil_normal_rejection(value: float)
- float get_ssil_normal_rejection()

Amount of normal rejection used when calculating screen-space indirect lighting. Normal rejection uses the normal of a given sample point to reject samples that are facing away from the current pixel. Normal rejection is necessary to avoid light leaking when only one side of an object is illuminated. However, normal rejection can be disabled if light leaking is desirable, such as when the scene mostly contains emissive objects that emit light from faces that cannot be seen from the camera.

---

float ssil_radius = 5.0 

- void set_ssil_radius(value: float)
- float get_ssil_radius()

The distance that bounced lighting can travel when using the screen space indirect lighting effect. A larger value will result in light bouncing further in a scene, but may result in under-sampling artifacts which look like long spikes surrounding light sources.

---

float ssil_sharpness = 0.98 

- void set_ssil_sharpness(value: float)
- float get_ssil_sharpness()

The amount that the screen-space indirect lighting effect is allowed to blur over the edges of objects. Setting too high will result in aliasing around the edges of objects. Setting too low will make object edges appear blurry.

---

float ssr_depth_tolerance = 0.5 

- void set_ssr_depth_tolerance(value: float)
- float get_ssr_depth_tolerance()

The depth tolerance for screen-space reflections.

---

bool ssr_enabled = false 

- void set_ssr_enabled(value: bool)
- bool is_ssr_enabled()

If true, screen-space reflections are enabled. Screen-space reflections are more accurate than reflections from VoxelGIs or ReflectionProbes, but are slower and can't reflect surfaces occluded by others.

Note: SSR is only supported in the Forward+ rendering method, not Mobile or Compatibility.

Note: SSR is not supported on viewports that have a transparent background (where Viewport.transparent_bg is true).

---

float ssr_fade_in = 0.15 

- void set_ssr_fade_in(value: float)
- float get_ssr_fade_in()

The fade-in distance for screen-space reflections. Affects the area from the reflected material to the screen-space reflection. Only positive values are valid (negative values will be clamped to 0.0).

---

float ssr_fade_out = 2.0 

- void set_ssr_fade_out(value: float)
- float get_ssr_fade_out()

The fade-out distance for screen-space reflections. Affects the area from the screen-space reflection to the "global" reflection. Only positive values are valid (negative values will be clamped to 0.0).

---

int ssr_max_steps = 64 

- void set_ssr_max_steps(value: int)
- int get_ssr_max_steps()

The maximum number of steps for screen-space reflections. Higher values are slower.

---

float tonemap_agx_contrast = 1.25 

- void set_tonemap_agx_contrast(value: float)
- float get_tonemap_agx_contrast()

Increasing tonemap_agx_contrast will make dark values darker and bright values brighter. Produces a higher quality result than adjustment_contrast without any additional performance cost, but is only available when using the TONE_MAPPER_AGX tonemapper.

---

float tonemap_agx_white = 16.29 

- void set_tonemap_agx_white(value: float)
- float get_tonemap_agx_white()

The white reference value for tonemapping, which indicates where bright white is located in the scale of values provided to the tonemapper. For photorealistic lighting, it is recommended to set tonemap_agx_white to at least 6.0. Higher values result in less blown out highlights, but may make the scene appear lower contrast. tonemap_agx_white is the same as tonemap_white, but is only effective with the TONE_MAPPER_AGX tonemapper. See also tonemap_exposure.

Note: When using the Mobile renderer with Viewport.use_hdr_2d disabled, tonemap_agx_white is ignored and a white value of 2.0 will always be used instead. Otherwise, tonemap_agx_white will be dynamically adjusted at runtime by multiplying it by the parent window's Window.get_output_max_linear_value() when using Viewport.use_hdr_2d to ensure good behavior with both SDR and HDR output.

---

float tonemap_exposure = 1.0 

- void set_tonemap_exposure(value: float)
- float get_tonemap_exposure()

Adjusts the brightness of values before they are provided to the tonemapper. Higher tonemap_exposure values result in a brighter image. See also tonemap_white.

Note: Values provided to the tonemapper will also be multiplied by 2.0 and 1.8 for TONE_MAPPER_FILMIC and TONE_MAPPER_ACES respectively to produce a similar apparent brightness as TONE_MAPPER_LINEAR.

---

ToneMapper tonemap_mode = 0 

- void set_tonemapper(value: ToneMapper)
- ToneMapper get_tonemapper()

The tonemapping mode to use. Tonemapping is the process that "converts" HDR values to be suitable for rendering on an LDR display. (Godot doesn't support rendering on HDR displays yet.)

---

float tonemap_white = 1.0 

- void set_tonemap_white(value: float)
- float get_tonemap_white()

The white reference value for tonemapping, which indicates where bright white is located in the scale of values provided to the tonemapper. For photorealistic lighting, it is recommended to set tonemap_white to at least 6.0. Higher values result in less blown out highlights, but may make the scene appear lower contrast. tonemap_agx_white will be used instead when using the TONE_MAPPER_AGX tonemapper. See also tonemap_exposure.

Note: tonemap_white must be set to 2.0 or lower on the Mobile renderer to produce bright images.

Note: tonemap_white is ignored when using TONE_MAPPER_LINEAR and will be dynamically adjusted at runtime to never be less than the parent window's Window.get_output_max_linear_value() when using TONE_MAPPER_REINHARDT with Viewport.use_hdr_2d.

---

Color volumetric_fog_albedo = Color(1, 1, 1, 1) 

- void set_volumetric_fog_albedo(value: Color)
- Color get_volumetric_fog_albedo()

The Color of the volumetric fog when interacting with lights. Mist and fog have an albedo close to Color(1, 1, 1, 1) while smoke has a darker albedo.

---

float volumetric_fog_ambient_inject = 0.0 

- void set_volumetric_fog_ambient_inject(value: float)
- float get_volumetric_fog_ambient_inject()

Scales the strength of ambient light used in the volumetric fog. A value of 0.0 means that ambient light will not impact the volumetric fog. volumetric_fog_ambient_inject has a small performance cost when set above 0.0.

Note: This has no visible effect if volumetric_fog_density is 0.0 or if volumetric_fog_albedo is a fully black color.

---

float volumetric_fog_anisotropy = 0.2 

- void set_volumetric_fog_anisotropy(value: float)
- float get_volumetric_fog_anisotropy()

The direction of scattered light as it goes through the volumetric fog. A value close to 1.0 means almost all light is scattered forward. A value close to 0.0 means light is scattered equally in all directions. A value close to -1.0 means light is scattered mostly backward. Fog and mist scatter light slightly forward, while smoke scatters light equally in all directions.

---

float volumetric_fog_density = 0.05 

- void set_volumetric_fog_density(value: float)
- float get_volumetric_fog_density()

The base exponential density of the volumetric fog. Set this to the lowest density you want to have globally. FogVolumes can be used to add to or subtract from this density in specific areas. Fog rendering is exponential as in real life.

A value of 0.0 disables global volumetric fog while allowing FogVolumes to display volumetric fog in specific areas.

To make volumetric fog work as a volumetric lighting solution, set volumetric_fog_density to the lowest non-zero value (0.0001) then increase lights' Light3D.light_volumetric_fog_energy to values between 10000 and 100000 to compensate for the very low density.

---

float volumetric_fog_detail_spread = 2.0 

- void set_volumetric_fog_detail_spread(value: float)
- float get_volumetric_fog_detail_spread()

The distribution of size down the length of the froxel buffer. A higher value compresses the froxels closer to the camera and places more detail closer to the camera.

---

Color volumetric_fog_emission = Color(0, 0, 0, 1) 

- void set_volumetric_fog_emission(value: Color)
- Color get_volumetric_fog_emission()

The emitted light from the volumetric fog. Even with emission, volumetric fog will not cast light onto other surfaces. Emission is useful to establish an ambient color. As the volumetric fog effect uses single-scattering only, fog tends to need a little bit of emission to soften the harsh shadows.

---

float volumetric_fog_emission_energy = 1.0 

- void set_volumetric_fog_emission_energy(value: float)
- float get_volumetric_fog_emission_energy()

The brightness of the emitted light from the volumetric fog.

---

bool volumetric_fog_enabled = false 

- void set_volumetric_fog_enabled(value: bool)
- bool is_volumetric_fog_enabled()

Enables the volumetric fog effect. Volumetric fog uses a screen-aligned froxel buffer to calculate accurate volumetric scattering in the short to medium range. Volumetric fog interacts with FogVolumes and lights to calculate localized and global fog. Volumetric fog uses a PBR single-scattering model based on extinction, scattering, and emission which it exposes to users as density, albedo, and emission.

Note: Volumetric fog is only supported in the Forward+ rendering method, not Mobile or Compatibility.

---

float volumetric_fog_gi_inject = 1.0 

- void set_volumetric_fog_gi_inject(value: float)
- float get_volumetric_fog_gi_inject()

Scales the strength of Global Illumination used in the volumetric fog's albedo color. A value of 0.0 means that Global Illumination will not impact the volumetric fog. volumetric_fog_gi_inject has a small performance cost when set above 0.0.

Note: This has no visible effect if volumetric_fog_density is 0.0 or if volumetric_fog_albedo is a fully black color.

Note: Only VoxelGI and SDFGI (sdfgi_enabled) are taken into account when using volumetric_fog_gi_inject. Global illumination from LightmapGI, ReflectionProbe and SSIL (see ssil_enabled) will be ignored by volumetric fog.

---

float volumetric_fog_length = 64.0 

- void set_volumetric_fog_length(value: float)
- float get_volumetric_fog_length()

The distance over which the volumetric fog is computed. Increase to compute fog over a greater range, decrease to add more detail when a long range is not needed. For best quality fog, keep this as low as possible. See also ProjectSettings.rendering/environment/volumetric_fog/volume_depth.

---

float volumetric_fog_sky_affect = 1.0 

- void set_volumetric_fog_sky_affect(value: float)
- float get_volumetric_fog_sky_affect()

The factor to use when affecting the sky with volumetric fog. 1.0 means that volumetric fog can fully obscure the sky. Lower values reduce the impact of volumetric fog on sky rendering, with 0.0 not affecting sky rendering at all.

Note: volumetric_fog_sky_affect also affects FogVolumes, even if volumetric_fog_density is 0.0. If you notice FogVolumes are disappearing when looking towards the sky, set volumetric_fog_sky_affect to 1.0.

---

float volumetric_fog_temporal_reprojection_amount = 0.9 

- void set_volumetric_fog_temporal_reprojection_amount(value: float)
- float get_volumetric_fog_temporal_reprojection_amount()

The amount by which to blend the last frame with the current frame. A higher number results in smoother volumetric fog, but makes "ghosting" much worse. A lower value reduces ghosting but can result in the per-frame temporal jitter becoming visible.

---

bool volumetric_fog_temporal_reprojection_enabled = true 

- void set_volumetric_fog_temporal_reprojection_enabled(value: bool)
- bool is_volumetric_fog_temporal_reprojection_enabled()

Enables temporal reprojection in the volumetric fog. Temporal reprojection blends the current frame's volumetric fog with the last frame's volumetric fog to smooth out jagged edges. The performance cost is minimal; however, it leads to moving FogVolumes and Light3Ds "ghosting" and leaving a trail behind them. When temporal reprojection is enabled, try to avoid moving FogVolumes or Light3Ds too fast. Short-lived dynamic lighting effects should have Light3D.light_volumetric_fog_energy set to 0.0 to avoid ghosting.

---

## Method Descriptions

float get_glow_level(idx: int) const 

Returns the intensity of the glow level idx.

---

void set_glow_level(idx: int, intensity: float) 

Sets the intensity of the glow level idx. A value above 0.0 enables the level. Each level relies on the previous level. This means that enabling higher glow levels will slow down the glow effect rendering, even if previous levels aren't enabled.
# ExternalTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

Texture which displays the content of an external buffer.

## Description

Displays the content of an external buffer provided by the platform.

Requires the OES_EGL_image_external [https://registry.khronos.org/OpenGL/extensions/OES/OES_EGL_image_external.txt] extension (OpenGL) or VK_ANDROID_external_memory_android_hardware_buffer [https://registry.khronos.org/vulkan/specs/1.1-extensions/html/vkspec.html#VK_ANDROID_external_memory_android_hardware_buffer] extension (Vulkan).

Note: This is currently only supported in Android builds.

## Properties

bool | resource_local_to_scene | false (overrides Resource)
Vector2 | size | Vector2(256, 256)

## Methods

int | get_external_texture_id() const
void | set_external_buffer_id(external_buffer_id: int)

---

## Property Descriptions

Vector2 size = Vector2(256, 256) 

- void set_size(value: Vector2)
- Vector2 get_size()

External texture size.

---

## Method Descriptions

int get_external_texture_id() const 

Returns the external texture ID.

Depending on your use case, you may need to pass this to platform APIs, for example, when creating an android.graphics.SurfaceTexture on Android.

---

void set_external_buffer_id(external_buffer_id: int) 

Sets the external buffer ID.

Depending on your use case, you may need to call this with data received from a platform API, for example, SurfaceTexture.getHardwareBuffer() on Android.
# FastNoiseLite

Inherits: Noise < Resource < RefCounted < Object

Generates noise using the FastNoiseLite library.

## Description

This class generates noise using the FastNoiseLite library, which is a collection of several noise algorithms including Cellular, Perlin, Value, and more.

Most generated noise values are in the range of [-1, 1], but not always. Some of the cellular noise algorithms return results above 1.

## Properties

CellularDistanceFunction | cellular_distance_function | 0
float | cellular_jitter | 1.0
CellularReturnType | cellular_return_type | 1
float | domain_warp_amplitude | 30.0
bool | domain_warp_enabled | false
float | domain_warp_fractal_gain | 0.5
float | domain_warp_fractal_lacunarity | 6.0
int | domain_warp_fractal_octaves | 5
DomainWarpFractalType | domain_warp_fractal_type | 1
float | domain_warp_frequency | 0.05
DomainWarpType | domain_warp_type | 0
float | fractal_gain | 0.5
float | fractal_lacunarity | 2.0
int | fractal_octaves | 5
float | fractal_ping_pong_strength | 2.0
FractalType | fractal_type | 1
float | fractal_weighted_strength | 0.0
float | frequency | 0.01
NoiseType | noise_type | 1
Vector3 | offset | Vector3(0, 0, 0)
int | seed | 0

---

## Enumerations

enum NoiseType
NoiseType TYPE_VALUE = 5

A lattice of points are assigned random values then interpolated based on neighboring values.

NoiseType TYPE_VALUE_CUBIC = 4

Similar to value noise (TYPE_VALUE), but slower. Has more variance in peaks and valleys.

Cubic noise can be used to avoid certain artifacts when using value noise to create a bumpmap. In general, you should always use this mode if the value noise is being used for a heightmap or bumpmap.

NoiseType TYPE_PERLIN = 3

A lattice of random gradients. Their dot products are interpolated to obtain values in between the lattices.

NoiseType TYPE_CELLULAR = 2

Cellular includes both Worley noise and Voronoi diagrams which creates various regions of the same value.

NoiseType TYPE_SIMPLEX = 0

As opposed to TYPE_PERLIN, gradients exist in a simplex lattice rather than a grid lattice, avoiding directional artifacts. Internally uses FastNoiseLite's OpenSimplex2 noise type.

NoiseType TYPE_SIMPLEX_SMOOTH = 1

Modified, higher quality version of TYPE_SIMPLEX, but slower. Internally uses FastNoiseLite's OpenSimplex2S noise type.

---

enum FractalType
FractalType FRACTAL_NONE = 0

No fractal noise.

FractalType FRACTAL_FBM = 1

Method using Fractional Brownian Motion to combine octaves into a fractal.

FractalType FRACTAL_RIDGED = 2

Method of combining octaves into a fractal resulting in a "ridged" look.

FractalType FRACTAL_PING_PONG = 3

Method of combining octaves into a fractal with a ping pong effect.

---

enum CellularDistanceFunction
CellularDistanceFunction DISTANCE_EUCLIDEAN = 0

Euclidean distance to the nearest point.

CellularDistanceFunction DISTANCE_EUCLIDEAN_SQUARED = 1

Squared Euclidean distance to the nearest point.

CellularDistanceFunction DISTANCE_MANHATTAN = 2

Manhattan distance (taxicab metric) to the nearest point.

CellularDistanceFunction DISTANCE_HYBRID = 3

Blend of DISTANCE_EUCLIDEAN and DISTANCE_MANHATTAN to give curved cell boundaries.

---

enum CellularReturnType
CellularReturnType RETURN_CELL_VALUE = 0

The cellular distance function will return the same value for all points within a cell.

CellularReturnType RETURN_DISTANCE = 1

The cellular distance function will return a value determined by the distance to the nearest point.

CellularReturnType RETURN_DISTANCE2 = 2

The cellular distance function returns the distance to the second-nearest point.

CellularReturnType RETURN_DISTANCE2_ADD = 3

The distance to the nearest point is added to the distance to the second-nearest point.

CellularReturnType RETURN_DISTANCE2_SUB = 4

The distance to the nearest point is subtracted from the distance to the second-nearest point.

CellularReturnType RETURN_DISTANCE2_MUL = 5

The distance to the nearest point is multiplied with the distance to the second-nearest point.

CellularReturnType RETURN_DISTANCE2_DIV = 6

The distance to the nearest point is divided by the distance to the second-nearest point.

---

enum DomainWarpType
DomainWarpType DOMAIN_WARP_SIMPLEX = 0

The domain is warped using the simplex noise algorithm.

DomainWarpType DOMAIN_WARP_SIMPLEX_REDUCED = 1

The domain is warped using a simplified version of the simplex noise algorithm.

DomainWarpType DOMAIN_WARP_BASIC_GRID = 2

The domain is warped using a simple noise grid (not as smooth as the other methods, but more performant).

---

enum DomainWarpFractalType
DomainWarpFractalType DOMAIN_WARP_FRACTAL_NONE = 0

No fractal noise for warping the space.

DomainWarpFractalType DOMAIN_WARP_FRACTAL_PROGRESSIVE = 1

Warping the space progressively, octave for octave, resulting in a more "liquified" distortion.

DomainWarpFractalType DOMAIN_WARP_FRACTAL_INDEPENDENT = 2

Warping the space independently for each octave, resulting in a more chaotic distortion.

---

## Property Descriptions

CellularDistanceFunction cellular_distance_function = 0 

- void set_cellular_distance_function(value: CellularDistanceFunction)
- CellularDistanceFunction get_cellular_distance_function()

Determines how the distance to the nearest/second-nearest point is computed.

---

float cellular_jitter = 1.0 

- void set_cellular_jitter(value: float)
- float get_cellular_jitter()

Maximum distance a point can move off of its grid position. Set to 0 for an even grid.

---

CellularReturnType cellular_return_type = 1 

- void set_cellular_return_type(value: CellularReturnType)
- CellularReturnType get_cellular_return_type()

Return type from cellular noise calculations.

---

float domain_warp_amplitude = 30.0 

- void set_domain_warp_amplitude(value: float)
- float get_domain_warp_amplitude()

Sets the maximum warp distance from the origin.

---

bool domain_warp_enabled = false 

- void set_domain_warp_enabled(value: bool)
- bool is_domain_warp_enabled()

If enabled, another FastNoiseLite instance is used to warp the space, resulting in a distortion of the noise.

---

float domain_warp_fractal_gain = 0.5 

- void set_domain_warp_fractal_gain(value: float)
- float get_domain_warp_fractal_gain()

Determines the strength of each subsequent layer of the noise which is used to warp the space.

A low value places more emphasis on the lower frequency base layers, while a high value puts more emphasis on the higher frequency layers.

---

float domain_warp_fractal_lacunarity = 6.0 

- void set_domain_warp_fractal_lacunarity(value: float)
- float get_domain_warp_fractal_lacunarity()

The change in frequency between octaves, also known as "lacunarity", of the fractal noise which warps the space. Increasing this value results in higher octaves, producing noise with finer details and a rougher appearance.

---

int domain_warp_fractal_octaves = 5 

- void set_domain_warp_fractal_octaves(value: int)
- int get_domain_warp_fractal_octaves()

The number of noise layers that are sampled to get the final value for the fractal noise which warps the space.

---

DomainWarpFractalType domain_warp_fractal_type = 1 

- void set_domain_warp_fractal_type(value: DomainWarpFractalType)
- DomainWarpFractalType get_domain_warp_fractal_type()

The method for combining octaves into a fractal which is used to warp the space.

---

float domain_warp_frequency = 0.05 

- void set_domain_warp_frequency(value: float)
- float get_domain_warp_frequency()

Frequency of the noise which warps the space. Low frequency results in smooth noise while high frequency results in rougher, more granular noise.

---

DomainWarpType domain_warp_type = 0 

- void set_domain_warp_type(value: DomainWarpType)
- DomainWarpType get_domain_warp_type()

The warp algorithm.

---

float fractal_gain = 0.5 

- void set_fractal_gain(value: float)
- float get_fractal_gain()

Determines the strength of each subsequent layer of noise in fractal noise.

A low value places more emphasis on the lower frequency base layers, while a high value puts more emphasis on the higher frequency layers.

---

float fractal_lacunarity = 2.0 

- void set_fractal_lacunarity(value: float)
- float get_fractal_lacunarity()

Frequency multiplier between subsequent octaves. Increasing this value results in higher octaves producing noise with finer details and a rougher appearance.

---

int fractal_octaves = 5 

- void set_fractal_octaves(value: int)
- int get_fractal_octaves()

The number of noise layers that are sampled to get the final value for fractal noise types.

---

float fractal_ping_pong_strength = 2.0 

- void set_fractal_ping_pong_strength(value: float)
- float get_fractal_ping_pong_strength()

Sets the strength of the fractal ping pong type.

---

FractalType fractal_type = 1 

- void set_fractal_type(value: FractalType)
- FractalType get_fractal_type()

The method for combining octaves into a fractal.

---

float fractal_weighted_strength = 0.0 

- void set_fractal_weighted_strength(value: float)
- float get_fractal_weighted_strength()

Higher weighting means higher octaves have less impact if lower octaves have a large impact.

---

float frequency = 0.01 

- void set_frequency(value: float)
- float get_frequency()

The frequency for all noise types. Low frequency results in smooth noise while high frequency results in rougher, more granular noise.

---

NoiseType noise_type = 1 

- void set_noise_type(value: NoiseType)
- NoiseType get_noise_type()

The noise algorithm used.

---

Vector3 offset = Vector3(0, 0, 0) 

- void set_offset(value: Vector3)
- Vector3 get_offset()

Translate the noise input coordinates by the given Vector3.

---

int seed = 0 

- void set_seed(value: int)
- int get_seed()

The random number seed for all noise types.
# FBXDocument

Experimental: This class may be changed or removed in future versions.

Inherits: GLTFDocument < Resource < RefCounted < Object

Handles FBX documents.

## Description

The FBXDocument handles FBX documents. It provides methods to append data from buffers or files, generate scenes, and register/unregister document extensions.

When exporting FBX from Blender, use the "FBX Units Scale" option. The "FBX Units Scale" option sets the correct scale factor and avoids manual adjustments when re-importing into Blender, such as through glTF export.
# FBXState

Experimental: This class may be changed or removed in future versions.

Inherits: GLTFState < Resource < RefCounted < Object

## Description

The FBXState handles the state data imported from FBX files.

## Properties

bool | allow_geometry_helper_nodes | false

---

## Property Descriptions

bool allow_geometry_helper_nodes = false 

- void set_allow_geometry_helper_nodes(value: bool)
- bool get_allow_geometry_helper_nodes()

If true, the import process used auxiliary nodes called geometry helper nodes. These nodes help preserve the pivots and transformations of the original 3D model during import.
# FogMaterial

Inherits: Material < Resource < RefCounted < Object

A material that controls how volumetric fog is rendered, to be assigned to a FogVolume.

## Description

A Material resource that can be used by FogVolumes to draw volumetric effects.

If you need more advanced effects, use a custom fog shader.

## Properties

Color | albedo | Color(1, 1, 1, 1)
float | density | 1.0
Texture3D | density_texture |
float | edge_fade | 0.1
Color | emission | Color(0, 0, 0, 1)
float | height_falloff | 0.0

---

## Property Descriptions

Color albedo = Color(1, 1, 1, 1) 

- void set_albedo(value: Color)
- Color get_albedo()

The single-scattering Color of the FogVolume. Internally, albedo is converted into single-scattering, which is additively blended with other FogVolumes and the Environment.volumetric_fog_albedo.

---

float density = 1.0 

- void set_density(value: float)
- float get_density()

The density of the FogVolume. Denser objects are more opaque, but may suffer from under-sampling artifacts that look like stripes. Negative values can be used to subtract fog from other FogVolumes or global volumetric fog.

Note: Due to limited precision, density values between -0.001 and 0.001 (exclusive) act like 0.0. This does not apply to Environment.volumetric_fog_density.

---

Texture3D density_texture 

- void set_density_texture(value: Texture3D)
- Texture3D get_density_texture()

The 3D texture that is used to scale the density of the FogVolume. This can be used to vary fog density within the FogVolume with any kind of static pattern. For animated effects, consider using a custom fog shader.

---

float edge_fade = 0.1 

- void set_edge_fade(value: float)
- float get_edge_fade()

The hardness of the edges of the FogVolume. A higher value will result in softer edges, while a lower value will result in harder edges.

---

Color emission = Color(0, 0, 0, 1) 

- void set_emission(value: Color)
- Color get_emission()

The Color of the light emitted by the FogVolume. Emitted light will not cast light or shadows on other objects, but can be useful for modulating the Color of the FogVolume independently from light sources.

---

float height_falloff = 0.0 

- void set_height_falloff(value: float)
- float get_height_falloff()

The rate by which the height-based fog decreases in density as height increases in world space. A high falloff will result in a sharp transition, while a low falloff will result in a smoother transition. A value of 0.0 results in uniform-density fog. The height threshold is determined by the height of the associated FogVolume.
# FoldableGroup

Inherits: Resource < RefCounted < Object

A group of foldable containers that doesn't allow more than one container to be expanded at a time.

## Description

A group of FoldableContainer-derived nodes. Only one container can be expanded at a time.

## Properties

bool | allow_folding_all | false
bool | resource_local_to_scene | true (overrides Resource)

## Methods

Array[FoldableContainer] | get_containers() const
FoldableContainer | get_expanded_container() const

---

## Signals

expanded(container: FoldableContainer) 

Emitted when one of the containers of the group is expanded.

---

## Property Descriptions

bool allow_folding_all = false 

- void set_allow_folding_all(value: bool)
- bool is_allow_folding_all()

If true, it is possible to fold all containers in this FoldableGroup.

---

## Method Descriptions

Array[FoldableContainer] get_containers() const 

Returns an Array of FoldableContainers that have this as their FoldableGroup (see FoldableContainer.foldable_group). This is equivalent to ButtonGroup but for FoldableContainers.

---

FoldableContainer get_expanded_container() const 

Returns the current expanded container.
# Font

Inherits: Resource < RefCounted < Object

Inherited By: FontFile, FontVariation, SystemFont

Abstract base class for fonts and font variations.

## Description

Abstract base class for different font types. It has methods for drawing text and font character introspection.

## Properties

Array[Font] | fallbacks | []

## Methods

float | draw_char(canvas_item: RID, pos: Vector2, char: int, font_size: int, modulate: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
float | draw_char_outline(canvas_item: RID, pos: Vector2, char: int, font_size: int, size: int = -1, modulate: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | draw_multiline_string(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, max_lines: int = -1, modulate: Color = Color(1, 1, 1, 1), brk_flags: BitField[LineBreakFlag] = 3, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const
void | draw_multiline_string_outline(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, max_lines: int = -1, size: int = 1, modulate: Color = Color(1, 1, 1, 1), brk_flags: BitField[LineBreakFlag] = 3, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const
void | draw_string(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, modulate: Color = Color(1, 1, 1, 1), justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const
void | draw_string_outline(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, size: int = 1, modulate: Color = Color(1, 1, 1, 1), justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const
RID | find_variation(variation_coordinates: Dictionary, face_index: int = 0, strength: float = 0.0, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), spacing_top: int = 0, spacing_bottom: int = 0, spacing_space: int = 0, spacing_glyph: int = 0, baseline_offset: float = 0.0, palette_index: int = 0, custom_colors: PackedColorArray = PackedColorArray()) const
float | get_ascent(font_size: int = 16) const
Vector2 | get_char_size(char: int, font_size: int) const
float | get_descent(font_size: int = 16) const
int | get_face_count() const
String | get_font_name() const
int | get_font_stretch() const
BitField[FontStyle] | get_font_style() const
String | get_font_style_name() const
int | get_font_weight() const
float | get_height(font_size: int = 16) const
Vector2 | get_multiline_string_size(text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, max_lines: int = -1, brk_flags: BitField[LineBreakFlag] = 3, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0) const
Dictionary | get_opentype_features() const
Dictionary | get_ot_name_strings() const
PackedColorArray | get_palette_colors(index: int) const
int | get_palette_count() const
String | get_palette_name(index: int) const
Array[RID] | get_rids() const
int | get_spacing(spacing: SpacingType) const
Vector2 | get_string_size(text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0) const
String | get_supported_chars() const
Dictionary | get_supported_feature_list() const
Dictionary | get_supported_variation_list() const
float | get_underline_position(font_size: int = 16) const
float | get_underline_thickness(font_size: int = 16) const
bool | has_char(char: int) const
bool | is_language_supported(language: String) const
bool | is_script_supported(script: String) const
void | set_cache_capacity(single_line: int, multi_line: int)

---

## Property Descriptions

Array[Font] fallbacks = [] 

- void set_fallbacks(value: Array[Font])
- Array[Font] get_fallbacks()

Array of fallback Fonts to use as a substitute if a glyph is not found in this current Font.

If this array is empty in a FontVariation, the FontVariation.base_font's fallbacks are used instead.

---

## Method Descriptions

float draw_char(canvas_item: RID, pos: Vector2, char: int, font_size: int, modulate: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw a single Unicode character char into a canvas item using the font, at a given position, with modulate color. pos specifies the baseline, not the top. To draw from the top, ascent must be added to the Y axis. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

Note: Do not use this function to draw strings character by character, use draw_string() or TextLine instead.

---

float draw_char_outline(canvas_item: RID, pos: Vector2, char: int, font_size: int, size: int = -1, modulate: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw a single Unicode character char outline into a canvas item using the font, at a given position, with modulate color and size outline size. pos specifies the baseline, not the top. To draw from the top, ascent must be added to the Y axis. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

Note: Do not use this function to draw strings character by character, use draw_string() or TextLine instead.

---

void draw_multiline_string(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, max_lines: int = -1, modulate: Color = Color(1, 1, 1, 1), brk_flags: BitField[LineBreakFlag] = 3, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const 

Breaks text into lines using rules specified by brk_flags and draws it into a canvas item using the font, at a given position, with modulate color, optionally clipping the width and aligning horizontally. pos specifies the baseline of the first line, not the top. To draw from the top, ascent must be added to the Y axis. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

See also CanvasItem.draw_multiline_string().

---

void draw_multiline_string_outline(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, max_lines: int = -1, size: int = 1, modulate: Color = Color(1, 1, 1, 1), brk_flags: BitField[LineBreakFlag] = 3, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const 

Breaks text to the lines using rules specified by brk_flags and draws text outline into a canvas item using the font, at a given position, with modulate color and size outline size, optionally clipping the width and aligning horizontally. pos specifies the baseline of the first line, not the top. To draw from the top, ascent must be added to the Y axis. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

See also CanvasItem.draw_multiline_string_outline().

---

void draw_string(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, modulate: Color = Color(1, 1, 1, 1), justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const 

Draw text into a canvas item using the font, at a given position, with modulate color, optionally clipping the width and aligning horizontally. pos specifies the baseline, not the top. To draw from the top, ascent must be added to the Y axis. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

See also CanvasItem.draw_string().

---

void draw_string_outline(canvas_item: RID, pos: Vector2, text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, size: int = 1, modulate: Color = Color(1, 1, 1, 1), justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0, oversampling: float = 0.0) const 

Draw text outline into a canvas item using the font, at a given position, with modulate color and size outline size, optionally clipping the width and aligning horizontally. pos specifies the baseline, not the top. To draw from the top, ascent must be added to the Y axis. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

See also CanvasItem.draw_string_outline().

---

RID find_variation(variation_coordinates: Dictionary, face_index: int = 0, strength: float = 0.0, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), spacing_top: int = 0, spacing_bottom: int = 0, spacing_space: int = 0, spacing_glyph: int = 0, baseline_offset: float = 0.0, palette_index: int = 0, custom_colors: PackedColorArray = PackedColorArray()) const 

Returns TextServer RID of the font cache for specific variation.

---

float get_ascent(font_size: int = 16) const 

Returns the maximum font ascent (number of pixels above the baseline) of this font and all fallback fonts.

Note: Real ascent of the string is context-dependent and can be significantly different from the value returned by this function. Use it only as rough estimate (e.g. as the ascent of empty line).

---

Vector2 get_char_size(char: int, font_size: int) const 

Returns the size of a character. Does not take kerning into account.

Note: Do not use this function to calculate width of the string character by character, use get_string_size() or TextLine instead. The height returned is the font height (see also get_height()) and has no relation to the glyph height.

---

float get_descent(font_size: int = 16) const 

Returns the maximum font descent (number of pixels below the baseline) of this font and all fallback fonts.

Note: Real descent of the string is context-dependent and can be significantly different from the value returned by this function. Use it only as rough estimate (e.g. as the descent of empty line).

---

int get_face_count() const 

Returns number of faces in the TrueType / OpenType collection.

---

String get_font_name() const 

Returns font family name.

---

int get_font_stretch() const 

Returns font stretch amount, compared to a normal width. A percentage value between 50% and 200%.

---

BitField[FontStyle] get_font_style() const 

Returns font style flags.

---

String get_font_style_name() const 

Returns font style name.

---

int get_font_weight() const 

Returns weight (boldness) of the font. A value in the 100...999 range, normal font weight is 400, bold font weight is 700.

---

float get_height(font_size: int = 16) const 

Returns the total average font height (ascent plus descent) in pixels.

Note: Real height of the string is context-dependent and can be significantly different from the value returned by this function. Use it only as rough estimate (e.g. as the height of empty line).

---

Vector2 get_multiline_string_size(text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, max_lines: int = -1, brk_flags: BitField[LineBreakFlag] = 3, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0) const 

Returns the size of a bounding box of a string broken into the lines, taking kerning and advance into account.

See also draw_multiline_string().

---

Dictionary get_opentype_features() const 

Returns a set of OpenType feature tags. More info: OpenType feature tags [https://docs.microsoft.com/en-us/typography/opentype/spec/featuretags].

---

Dictionary get_ot_name_strings() const 

Returns Dictionary with OpenType font name strings (localized font names, version, description, license information, sample text, etc.).

---

PackedColorArray get_palette_colors(index: int) const 

Returns the array in the predefined color palette at index. Palette contains all colors used to render font glyphs. Each palette has the same number of colors. Colors can be overridden using FontVariation.

---

int get_palette_count() const 

Returns the number of predefined color palettes. Palette contains all colors used to render font glyphs. Each palette has the same number of colors.

---

String get_palette_name(index: int) const 

Returns the name of the predefined color palette at index. Palette contains all colors used to render font glyphs. Each palette has the same number of colors.

---

Array[RID] get_rids() const 

Returns Array of valid Font RIDs, which can be passed to the TextServer methods.

---

int get_spacing(spacing: SpacingType) const 

Returns the amount of spacing for the given spacing type.

---

Vector2 get_string_size(text: String, alignment: HorizontalAlignment = 0, width: float = -1, font_size: int = 16, justification_flags: BitField[JustificationFlag] = 3, direction: Direction = 0, orientation: Orientation = 0) const 

Returns the size of a bounding box of a single-line string, taking kerning, advance and subpixel positioning into account. See also get_multiline_string_size() and draw_string().

For example, to get the string size as displayed by a single-line Label, use:

```
var string_size = $Label.get_theme_font("font").get_string_size($Label.text, HORIZONTAL_ALIGNMENT_LEFT, -1, $Label.get_theme_font_size("font_size"))
```

```
Label label = GetNode("Label");
Vector2 stringSize = label.GetThemeFont("font").GetStringSize(label.Text, HorizontalAlignment.Left, -1, label.GetThemeFontSize("font_size"));
```

Note: Since kerning, advance and subpixel positioning are taken into account by get_string_size(), using separate get_string_size() calls on substrings of a string then adding the results together will return a different result compared to using a single get_string_size() call on the full string.

Note: Real height of the string is context-dependent and can be significantly different from the value returned by get_height().

---

String get_supported_chars() const 

Returns a string containing all the characters available in the font.

If a given character is included in more than one font data source, it appears only once in the returned string.

---

Dictionary get_supported_feature_list() const 

Returns list of OpenType features supported by font.

---

Dictionary get_supported_variation_list() const 

Returns list of supported variation coordinates [https://docs.microsoft.com/en-us/typography/opentype/spec/dvaraxisreg], each coordinate is returned as tag: Vector3i(min_value,max_value,default_value).

Font variations allow for continuous change of glyph characteristics along some given design axis, such as weight, width or slant.

To print available variation axes of a variable font:

```gdscript
var fv = FontVariation.new()
fv.base_font = load("res://RobotoFlex.ttf")
var variation_list = fv.get_supported_variation_list()
for tag in variation_list:
    var name = TextServerManager.get_primary_interface().tag_to_name(tag)
    var values = variation_list[tag]
    print("variation axis: %s (%d)\n\tmin, max, default: %s" % [name, tag, values])
```

Note: To set and get variation coordinates of a FontVariation, use FontVariation.variation_opentype.

---

float get_underline_position(font_size: int = 16) const 

Returns average pixel offset of the underline below the baseline.

Note: Real underline position of the string is context-dependent and can be significantly different from the value returned by this function. Use it only as rough estimate.

---

float get_underline_thickness(font_size: int = 16) const 

Returns average thickness of the underline.

Note: Real underline thickness of the string is context-dependent and can be significantly different from the value returned by this function. Use it only as rough estimate.

---

bool has_char(char: int) const 

Returns true if a Unicode char is available in the font.

---

bool is_language_supported(language: String) const 

Returns true if the font supports the given language (as a ISO 639 [https://en.wikipedia.org/wiki/ISO_639-1] code).

---

bool is_script_supported(script: String) const 

Returns true if the font supports the given script (as a ISO 15924 [https://en.wikipedia.org/wiki/ISO_15924] code).

---

void set_cache_capacity(single_line: int, multi_line: int) 

Sets LRU cache capacity for draw_* methods.
# FontFile

Inherits: Font < Resource < RefCounted < Object

Holds font source data and prerendered glyph cache, imported from a dynamic or a bitmap font.

## Description

FontFile contains a set of glyphs to represent Unicode characters imported from a font file, as well as a cache of rasterized glyphs, and a set of fallback Fonts to use.

Use FontVariation to access specific OpenType variation of the font, create simulated bold / slanted version, and draw lines of text.

For more complex text processing, use FontVariation in conjunction with TextLine or TextParagraph.

Supported font formats:

- Dynamic font importer: TrueType (.ttf), TrueType collection (.ttc), OpenType (.otf), OpenType collection (.otc), WOFF (.woff), WOFF2 (.woff2), Type 1 (.pfb, .pfm).
- Bitmap font importer: AngelCode BMFont (.fnt, .font), text and binary (version 3) format variants.
- Monospace image font importer: All supported image formats.

Note: A character is a symbol that represents an item (letter, digit etc.) in an abstract way.

Note: A glyph is a bitmap or a shape used to draw one or more characters in a context-dependent manner. Glyph indices are bound to the specific font data source.

Note: If none of the font data sources contain glyphs for a character used in a string, the character in question will be replaced with a box displaying its hexadecimal code.

```
var f = load("res://BarlowCondensed-Bold.ttf")
$Label.add_theme_font_override("font", f)
$Label.add_theme_font_size_override("font_size", 64)
```

```
var f = ResourceLoader.Load("res://BarlowCondensed-Bold.ttf");
GetNode("Label").AddThemeFontOverride("font", f);
GetNode("Label").AddThemeFontSizeOverride("font_size", 64);
```

## Tutorials

- Runtime file loading and saving

## Properties

bool | allow_system_fallback | true
FontAntialiasing | antialiasing | 1
PackedByteArray | data | PackedByteArray()
bool | disable_embedded_bitmaps | true
int | fixed_size | 0
FixedSizeScaleMode | fixed_size_scale_mode | 0
String | font_name | ""
int | font_stretch | 100
BitField[FontStyle] | font_style | 0
int | font_weight | 400
bool | force_autohinter | false
bool | generate_mipmaps | false
Hinting | hinting | 1
bool | keep_rounding_remainders | true
bool | modulate_color_glyphs | false
int | msdf_pixel_range | 16
int | msdf_size | 48
bool | multichannel_signed_distance_field | false
Dictionary | opentype_feature_overrides | {}
float | oversampling | 0.0
String | style_name | ""
SubpixelPositioning | subpixel_positioning | 1

## Methods

void | clear_cache()
void | clear_glyphs(cache_index: int, size: Vector2i)
void | clear_kerning_map(cache_index: int, size: int)
void | clear_size_cache(cache_index: int)
void | clear_textures(cache_index: int, size: Vector2i)
float | get_cache_ascent(cache_index: int, size: int) const
int | get_cache_count() const
float | get_cache_descent(cache_index: int, size: int) const
float | get_cache_scale(cache_index: int, size: int) const
float | get_cache_underline_position(cache_index: int, size: int) const
float | get_cache_underline_thickness(cache_index: int, size: int) const
int | get_char_from_glyph_index(size: int, glyph_index: int) const
float | get_embolden(cache_index: int) const
float | get_extra_baseline_offset(cache_index: int) const
int | get_extra_spacing(cache_index: int, spacing: SpacingType) const
int | get_face_index(cache_index: int) const
Vector2 | get_glyph_advance(cache_index: int, size: int, glyph: int) const
int | get_glyph_index(size: int, char: int, variation_selector: int) const
PackedInt32Array | get_glyph_list(cache_index: int, size: Vector2i) const
Vector2 | get_glyph_offset(cache_index: int, size: Vector2i, glyph: int) const
Vector2 | get_glyph_size(cache_index: int, size: Vector2i, glyph: int) const
int | get_glyph_texture_idx(cache_index: int, size: Vector2i, glyph: int) const
Rect2 | get_glyph_uv_rect(cache_index: int, size: Vector2i, glyph: int) const
Vector2 | get_kerning(cache_index: int, size: int, glyph_pair: Vector2i) const
Array[Vector2i] | get_kerning_list(cache_index: int, size: int) const
bool | get_language_support_override(language: String) const
PackedStringArray | get_language_support_overrides() const
bool | get_script_support_override(script: String) const
PackedStringArray | get_script_support_overrides() const
Array[Vector2i] | get_size_cache_list(cache_index: int) const
int | get_texture_count(cache_index: int, size: Vector2i) const
Image | get_texture_image(cache_index: int, size: Vector2i, texture_index: int) const
PackedInt32Array | get_texture_offsets(cache_index: int, size: Vector2i, texture_index: int) const
Transform2D | get_transform(cache_index: int) const
Dictionary | get_variation_coordinates(cache_index: int) const
Error | load_bitmap_font(path: String)
Error | load_dynamic_font(path: String)
void | remove_cache(cache_index: int)
void | remove_glyph(cache_index: int, size: Vector2i, glyph: int)
void | remove_kerning(cache_index: int, size: int, glyph_pair: Vector2i)
void | remove_language_support_override(language: String)
void | remove_script_support_override(script: String)
void | remove_size_cache(cache_index: int, size: Vector2i)
void | remove_texture(cache_index: int, size: Vector2i, texture_index: int)
void | render_glyph(cache_index: int, size: Vector2i, index: int)
void | render_range(cache_index: int, size: Vector2i, start: int, end: int)
void | set_cache_ascent(cache_index: int, size: int, ascent: float)
void | set_cache_descent(cache_index: int, size: int, descent: float)
void | set_cache_scale(cache_index: int, size: int, scale: float)
void | set_cache_underline_position(cache_index: int, size: int, underline_position: float)
void | set_cache_underline_thickness(cache_index: int, size: int, underline_thickness: float)
void | set_embolden(cache_index: int, strength: float)
void | set_extra_baseline_offset(cache_index: int, baseline_offset: float)
void | set_extra_spacing(cache_index: int, spacing: SpacingType, value: int)
void | set_face_index(cache_index: int, face_index: int)
void | set_glyph_advance(cache_index: int, size: int, glyph: int, advance: Vector2)
void | set_glyph_offset(cache_index: int, size: Vector2i, glyph: int, offset: Vector2)
void | set_glyph_size(cache_index: int, size: Vector2i, glyph: int, gl_size: Vector2)
void | set_glyph_texture_idx(cache_index: int, size: Vector2i, glyph: int, texture_idx: int)
void | set_glyph_uv_rect(cache_index: int, size: Vector2i, glyph: int, uv_rect: Rect2)
void | set_kerning(cache_index: int, size: int, glyph_pair: Vector2i, kerning: Vector2)
void | set_language_support_override(language: String, supported: bool)
void | set_script_support_override(script: String, supported: bool)
void | set_texture_image(cache_index: int, size: Vector2i, texture_index: int, image: Image)
void | set_texture_offsets(cache_index: int, size: Vector2i, texture_index: int, offset: PackedInt32Array)
void | set_transform(cache_index: int, transform: Transform2D)
void | set_variation_coordinates(cache_index: int, variation_coordinates: Dictionary)

---

## Property Descriptions

bool allow_system_fallback = true 

- void set_allow_system_fallback(value: bool)
- bool is_allow_system_fallback()

If set to true, system fonts can be automatically used as fallbacks.

---

FontAntialiasing antialiasing = 1 

- void set_antialiasing(value: FontAntialiasing)
- FontAntialiasing get_antialiasing()

Font anti-aliasing mode.

---

PackedByteArray data = PackedByteArray() 

- void set_data(value: PackedByteArray)
- PackedByteArray get_data()

Contents of the dynamic font source file.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

bool disable_embedded_bitmaps = true 

- void set_disable_embedded_bitmaps(value: bool)
- bool get_disable_embedded_bitmaps()

If set to true, embedded font bitmap loading is disabled (bitmap-only and color fonts ignore this property).

---

int fixed_size = 0 

- void set_fixed_size(value: int)
- int get_fixed_size()

Font size, used only for the bitmap fonts.

---

FixedSizeScaleMode fixed_size_scale_mode = 0 

- void set_fixed_size_scale_mode(value: FixedSizeScaleMode)
- FixedSizeScaleMode get_fixed_size_scale_mode()

Scaling mode, used only for the bitmap fonts with fixed_size greater than zero.

---

String font_name = "" 

- void set_font_name(value: String)
- String get_font_name()

Font family name.

---

int font_stretch = 100 

- void set_font_stretch(value: int)
- int get_font_stretch()

Font stretch amount, compared to a normal width. A percentage value between 50% and 200%.

---

BitField[FontStyle] font_style = 0 

- void set_font_style(value: BitField[FontStyle])
- BitField[FontStyle] get_font_style()

Font style flags.

---

int font_weight = 400 

- void set_font_weight(value: int)
- int get_font_weight()

Weight (boldness) of the font. A value in the 100...999 range, normal font weight is 400, bold font weight is 700.

---

bool force_autohinter = false 

- void set_force_autohinter(value: bool)
- bool is_force_autohinter()

If set to true, auto-hinting is supported and preferred over font built-in hinting. Used by dynamic fonts only (MSDF fonts don't support hinting).

---

bool generate_mipmaps = false 

- void set_generate_mipmaps(value: bool)
- bool get_generate_mipmaps()

If set to true, generate mipmaps for the font textures.

---

Hinting hinting = 1 

- void set_hinting(value: Hinting)
- Hinting get_hinting()

Font hinting mode. Used by dynamic fonts only.

---

bool keep_rounding_remainders = true 

- void set_keep_rounding_remainders(value: bool)
- bool get_keep_rounding_remainders()

If set to true, when aligning glyphs to the pixel boundaries rounding remainders are accumulated to ensure more uniform glyph distribution. This setting has no effect if subpixel positioning is enabled.

---

bool modulate_color_glyphs = false 

- void set_modulate_color_glyphs(value: bool)
- bool is_modulate_color_glyphs()

If set to true, color modulation is applied when drawing colored glyphs, otherwise it's applied to the monochrome glyphs only.

---

int msdf_pixel_range = 16 

- void set_msdf_pixel_range(value: int)
- int get_msdf_pixel_range()

The width of the range around the shape between the minimum and maximum representable signed distance. If using font outlines, msdf_pixel_range must be set to at least twice the size of the largest font outline. The default msdf_pixel_range value of 16 allows outline sizes up to 8 to look correct.

---

int msdf_size = 48 

- void set_msdf_size(value: int)
- int get_msdf_size()

Source font size used to generate MSDF textures. Higher values allow for more precision, but are slower to render and require more memory. Only increase this value if you notice a visible lack of precision in glyph rendering.

---

bool multichannel_signed_distance_field = false 

- void set_multichannel_signed_distance_field(value: bool)
- bool is_multichannel_signed_distance_field()

If set to true, glyphs of all sizes are rendered using single multichannel signed distance field (MSDF) generated from the dynamic font vector data. Since this approach does not rely on rasterizing the font every time its size changes, this allows for resizing the font in real-time without any performance penalty. Text will also not look grainy for Controls that are scaled down (or for Label3Ds viewed from a long distance). As a downside, font hinting is not available with MSDF. The lack of font hinting may result in less crisp and less readable fonts at small sizes.

Note: If using font outlines, msdf_pixel_range must be set to at least twice the size of the largest font outline.

Note: MSDF font rendering does not render glyphs with overlapping shapes correctly. Overlapping shapes are not valid per the OpenType standard, but are still commonly found in many font files, especially those converted by Google Fonts. To avoid issues with overlapping glyphs, consider downloading the font file directly from the type foundry instead of relying on Google Fonts.

---

Dictionary opentype_feature_overrides = {} 

- void set_opentype_feature_overrides(value: Dictionary)
- Dictionary get_opentype_feature_overrides()

Font OpenType feature set override.

---

float oversampling = 0.0 

- void set_oversampling(value: float)
- float get_oversampling()

If set to a positive value, overrides the oversampling factor of the viewport this font is used in. See Viewport.oversampling. This value doesn't override the oversampling parameter of draw_* methods.

---

String style_name = "" 

- void set_font_style_name(value: String)
- String get_font_style_name()

Font style name.

---

SubpixelPositioning subpixel_positioning = 1 

- void set_subpixel_positioning(value: SubpixelPositioning)
- SubpixelPositioning get_subpixel_positioning()

Font glyph subpixel positioning mode. Subpixel positioning provides shaper text and better kerning for smaller font sizes, at the cost of higher memory usage and lower font rasterization speed. Use TextServer.SUBPIXEL_POSITIONING_AUTO to automatically enable it based on the font size.

---

## Method Descriptions

void clear_cache() 

Removes all font cache entries.

---

void clear_glyphs(cache_index: int, size: Vector2i) 

Removes all rendered glyph information from the cache entry.

Note: This function will not remove textures associated with the glyphs, use remove_texture() to remove them manually.

---

void clear_kerning_map(cache_index: int, size: int) 

Removes all kerning overrides.

---

void clear_size_cache(cache_index: int) 

Removes all font sizes from the cache entry.

---

void clear_textures(cache_index: int, size: Vector2i) 

Removes all textures from font cache entry.

Note: This function will not remove glyphs associated with the texture, use remove_glyph() to remove them manually.

---

float get_cache_ascent(cache_index: int, size: int) const 

Returns the font ascent (number of pixels above the baseline).

---

int get_cache_count() const 

Returns number of the font cache entries.

---

float get_cache_descent(cache_index: int, size: int) const 

Returns the font descent (number of pixels below the baseline).

---

float get_cache_scale(cache_index: int, size: int) const 

Returns scaling factor of the color bitmap font.

---

float get_cache_underline_position(cache_index: int, size: int) const 

Returns pixel offset of the underline below the baseline.

---

float get_cache_underline_thickness(cache_index: int, size: int) const 

Returns thickness of the underline in pixels.

---

int get_char_from_glyph_index(size: int, glyph_index: int) const 

Returns character code associated with glyph_index, or 0 if glyph_index is invalid. See get_glyph_index().

---

float get_embolden(cache_index: int) const 

Returns embolden strength, if is not equal to zero, emboldens the font outlines. Negative values reduce the outline thickness.

---

float get_extra_baseline_offset(cache_index: int) const 

Returns extra baseline offset (as a fraction of font height).

---

int get_extra_spacing(cache_index: int, spacing: SpacingType) const 

Returns spacing for spacing in pixels (not relative to the font size).

---

int get_face_index(cache_index: int) const 

Returns an active face index in the TrueType / OpenType collection.

---

Vector2 get_glyph_advance(cache_index: int, size: int, glyph: int) const 

Returns glyph advance (offset of the next glyph).

Note: Advance for glyphs outlines is the same as the base glyph advance and is not saved.

---

int get_glyph_index(size: int, char: int, variation_selector: int) const 

Returns the glyph index of a char, optionally modified by the variation_selector.

---

PackedInt32Array get_glyph_list(cache_index: int, size: Vector2i) const 

Returns list of rendered glyphs in the cache entry.

---

Vector2 get_glyph_offset(cache_index: int, size: Vector2i, glyph: int) const 

Returns glyph offset from the baseline.

---

Vector2 get_glyph_size(cache_index: int, size: Vector2i, glyph: int) const 

Returns glyph size.

---

int get_glyph_texture_idx(cache_index: int, size: Vector2i, glyph: int) const 

Returns index of the cache texture containing the glyph.

---

Rect2 get_glyph_uv_rect(cache_index: int, size: Vector2i, glyph: int) const 

Returns rectangle in the cache texture containing the glyph.

---

Vector2 get_kerning(cache_index: int, size: int, glyph_pair: Vector2i) const 

Returns kerning for the pair of glyphs.

---

Array[Vector2i] get_kerning_list(cache_index: int, size: int) const 

Returns list of the kerning overrides.

---

bool get_language_support_override(language: String) const 

Returns true if support override is enabled for the language.

---

PackedStringArray get_language_support_overrides() const 

Returns list of language support overrides.

---

bool get_script_support_override(script: String) const 

Returns true if support override is enabled for the script.

---

PackedStringArray get_script_support_overrides() const 

Returns list of script support overrides.

---

Array[Vector2i] get_size_cache_list(cache_index: int) const 

Returns list of the font sizes in the cache. Each size is Vector2i with font size and outline size.

---

int get_texture_count(cache_index: int, size: Vector2i) const 

Returns number of textures used by font cache entry.

---

Image get_texture_image(cache_index: int, size: Vector2i, texture_index: int) const 

Returns a copy of the font cache texture image.

---

PackedInt32Array get_texture_offsets(cache_index: int, size: Vector2i, texture_index: int) const 

Returns a copy of the array containing glyph packing data.

---

Transform2D get_transform(cache_index: int) const 

Returns 2D transform, applied to the font outlines, can be used for slanting, flipping and rotating glyphs.

---

Dictionary get_variation_coordinates(cache_index: int) const 

Returns variation coordinates for the specified font cache entry. See Font.get_supported_variation_list() for more info.

---

Error load_bitmap_font(path: String) 

Loads an AngelCode BMFont (.fnt, .font) bitmap font from file path.

Warning: This method should only be used in the editor or in cases when you need to load external fonts at run-time, such as fonts located at the user:// directory.

---

Error load_dynamic_font(path: String) 

Loads a TrueType (.ttf), OpenType (.otf), WOFF (.woff), WOFF2 (.woff2) or Type 1 (.pfb, .pfm) dynamic font from file path.

Warning: This method should only be used in the editor or in cases when you need to load external fonts at run-time, such as fonts located at the user:// directory.

---

void remove_cache(cache_index: int) 

Removes specified font cache entry.

---

void remove_glyph(cache_index: int, size: Vector2i, glyph: int) 

Removes specified rendered glyph information from the cache entry.

Note: This function will not remove textures associated with the glyphs, use remove_texture() to remove them manually.

---

void remove_kerning(cache_index: int, size: int, glyph_pair: Vector2i) 

Removes kerning override for the pair of glyphs.

---

void remove_language_support_override(language: String) 

Remove language support override.

---

void remove_script_support_override(script: String) 

Removes script support override.

---

void remove_size_cache(cache_index: int, size: Vector2i) 

Removes specified font size from the cache entry.

---

void remove_texture(cache_index: int, size: Vector2i, texture_index: int) 

Removes specified texture from the cache entry.

Note: This function will not remove glyphs associated with the texture. Remove them manually using remove_glyph().

---

void render_glyph(cache_index: int, size: Vector2i, index: int) 

Renders specified glyph to the font cache texture.

---

void render_range(cache_index: int, size: Vector2i, start: int, end: int) 

Renders the range of characters to the font cache texture.

---

void set_cache_ascent(cache_index: int, size: int, ascent: float) 

Sets the font ascent (number of pixels above the baseline).

---

void set_cache_descent(cache_index: int, size: int, descent: float) 

Sets the font descent (number of pixels below the baseline).

---

void set_cache_scale(cache_index: int, size: int, scale: float) 

Sets scaling factor of the color bitmap font.

---

void set_cache_underline_position(cache_index: int, size: int, underline_position: float) 

Sets pixel offset of the underline below the baseline.

---

void set_cache_underline_thickness(cache_index: int, size: int, underline_thickness: float) 

Sets thickness of the underline in pixels.

---

void set_embolden(cache_index: int, strength: float) 

Sets embolden strength, if is not equal to zero, emboldens the font outlines. Negative values reduce the outline thickness.

---

void set_extra_baseline_offset(cache_index: int, baseline_offset: float) 

Sets extra baseline offset (as a fraction of font height).

---

void set_extra_spacing(cache_index: int, spacing: SpacingType, value: int) 

Sets the spacing for spacing to value in pixels (not relative to the font size).

---

void set_face_index(cache_index: int, face_index: int) 

Sets an active face index in the TrueType / OpenType collection.

---

void set_glyph_advance(cache_index: int, size: int, glyph: int, advance: Vector2) 

Sets glyph advance (offset of the next glyph).

Note: Advance for glyphs outlines is the same as the base glyph advance and is not saved.

---

void set_glyph_offset(cache_index: int, size: Vector2i, glyph: int, offset: Vector2) 

Sets glyph offset from the baseline.

---

void set_glyph_size(cache_index: int, size: Vector2i, glyph: int, gl_size: Vector2) 

Sets glyph size.

---

void set_glyph_texture_idx(cache_index: int, size: Vector2i, glyph: int, texture_idx: int) 

Sets index of the cache texture containing the glyph.

---

void set_glyph_uv_rect(cache_index: int, size: Vector2i, glyph: int, uv_rect: Rect2) 

Sets rectangle in the cache texture containing the glyph.

---

void set_kerning(cache_index: int, size: int, glyph_pair: Vector2i, kerning: Vector2) 

Sets kerning for the pair of glyphs.

---

void set_language_support_override(language: String, supported: bool) 

Adds override for Font.is_language_supported().

---

void set_script_support_override(script: String, supported: bool) 

Adds override for Font.is_script_supported().

---

void set_texture_image(cache_index: int, size: Vector2i, texture_index: int, image: Image) 

Sets font cache texture image.

---

void set_texture_offsets(cache_index: int, size: Vector2i, texture_index: int, offset: PackedInt32Array) 

Sets array containing glyph packing data.

---

void set_transform(cache_index: int, transform: Transform2D) 

Sets 2D transform, applied to the font outlines, can be used for slanting, flipping, and rotating glyphs.

---

void set_variation_coordinates(cache_index: int, variation_coordinates: Dictionary) 

Sets variation coordinates for the specified font cache entry. See Font.get_supported_variation_list() for more info.
# FontVariation

Inherits: Font < Resource < RefCounted < Object

A variation of a font with additional settings.

## Description

Provides OpenType variations, simulated bold / slant, and additional font settings like OpenType features and extra spacing.

To use simulated bold font variant:

```
var fv = FontVariation.new()
fv.base_font = load("res://BarlowCondensed-Regular.ttf")
fv.variation_embolden = 1.2
$Label.add_theme_font_override("font", fv)
$Label.add_theme_font_size_override("font_size", 64)
```

```
var fv = new FontVariation();
fv.SetBaseFont(ResourceLoader.Load("res://BarlowCondensed-Regular.ttf"));
fv.SetVariationEmbolden(1.2);
GetNode("Label").AddThemeFontOverride("font", fv);
GetNode("Label").AddThemeFontSizeOverride("font_size", 64);
```

To set the coordinate of multiple variation axes:

```gdscript
var fv = FontVariation.new();
var ts = TextServerManager.get_primary_interface()
fv.base_font = load("res://BarlowCondensed-Regular.ttf")
fv.variation_opentype = { ts.name_to_tag("wght"): 900, ts.name_to_tag("custom_hght"): 900 }
```

## Properties

Font | base_font |
float | baseline_offset | 0.0
Dictionary | opentype_features | {}
PackedColorArray | palette_custom_colors | PackedColorArray()
int | palette_index | 0
int | spacing_bottom | 0
int | spacing_glyph | 0
int | spacing_space | 0
int | spacing_top | 0
float | variation_embolden | 0.0
int | variation_face_index | 0
Dictionary | variation_opentype | {}
Transform2D | variation_transform | Transform2D(1, 0, 0, 1, 0, 0)

## Methods

void | set_spacing(spacing: SpacingType, value: int)

---

## Property Descriptions

Font base_font 

- void set_base_font(value: Font)
- Font get_base_font()

Base font used to create a variation. If not set, default Theme font is used.

---

float baseline_offset = 0.0 

- void set_baseline_offset(value: float)
- float get_baseline_offset()

Extra baseline offset (as a fraction of font height).

---

Dictionary opentype_features = {} 

- void set_opentype_features(value: Dictionary)
- Dictionary get_opentype_features()

A set of OpenType feature tags. More info: OpenType feature tags [https://docs.microsoft.com/en-us/typography/opentype/spec/featuretags].

---

PackedColorArray palette_custom_colors = PackedColorArray() 

- void set_palette_custom_colors(value: PackedColorArray)
- PackedColorArray get_palette_custom_colors()

An array of colors to override predefined palette. Use Color(0, 0, 0, 0), to keep predefined palette color at specific position.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedColorArray for more details.

---

int palette_index = 0 

- void set_palette_index(value: int)
- int get_palette_index()

A palette index.

---

int spacing_bottom = 0 

- void set_spacing(spacing: SpacingType, value: int)
- int get_spacing()

Extra spacing at the bottom of the line in pixels.

---

int spacing_glyph = 0 

- void set_spacing(spacing: SpacingType, value: int)
- int get_spacing()

Extra spacing between graphical glyphs.

---

int spacing_space = 0 

- void set_spacing(spacing: SpacingType, value: int)
- int get_spacing()

Extra width of the space glyphs.

---

int spacing_top = 0 

- void set_spacing(spacing: SpacingType, value: int)
- int get_spacing()

Extra spacing at the top of the line in pixels.

---

float variation_embolden = 0.0 

- void set_variation_embolden(value: float)
- float get_variation_embolden()

If is not equal to zero, emboldens the font outlines. Negative values reduce the outline thickness.

Note: Emboldened fonts might have self-intersecting outlines, which will prevent MSDF fonts and TextMesh from working correctly.

---

int variation_face_index = 0 

- void set_variation_face_index(value: int)
- int get_variation_face_index()

Active face index in the TrueType / OpenType collection file.

---

Dictionary variation_opentype = {} 

- void set_variation_opentype(value: Dictionary)
- Dictionary get_variation_opentype()

Font OpenType variation coordinates. More info: OpenType variation tags [https://docs.microsoft.com/en-us/typography/opentype/spec/dvaraxisreg].

Note: This Dictionary uses OpenType tags as keys. Variation axes can be identified both by tags (int, e.g. 0x77678674) and names (String, e.g. wght). Some axes might be accessible by multiple names. For example, wght refers to the same axis as weight. Tags on the other hand are unique. To convert between names and tags, use TextServer.name_to_tag() and TextServer.tag_to_name().

Note: To get available variation axes of a font, use Font.get_supported_variation_list().

---

Transform2D variation_transform = Transform2D(1, 0, 0, 1, 0, 0) 

- void set_variation_transform(value: Transform2D)
- Transform2D get_variation_transform()

2D transform, applied to the font outlines, can be used for slanting, flipping and rotating glyphs.

For example, to simulate italic typeface by slanting, apply the following transform Transform2D(1.0, slant, 0.0, 1.0, 0.0, 0.0).

---

## Method Descriptions

void set_spacing(spacing: SpacingType, value: int) 

Sets the spacing for spacing to value in pixels (not relative to the font size).
# GDExtension

Inherits: Resource < RefCounted < Object

A native library for GDExtension.

## Description

The GDExtension resource type represents a shared library [https://en.wikipedia.org/wiki/Shared_library] which can expand the functionality of the engine. The GDExtensionManager singleton is responsible for loading, reloading, and unloading GDExtension resources.

Note: GDExtension itself is not a scripting language and has no relation to GDScript resources.

## Tutorials

- GDExtension overview
- GDExtension example in C++

## Methods

InitializationLevel | get_minimum_library_initialization_level() const
bool | is_library_open() const

---

## Enumerations

enum InitializationLevel
InitializationLevel INITIALIZATION_LEVEL_CORE = 0

The library is initialized at the same time as the core features of the engine.

InitializationLevel INITIALIZATION_LEVEL_SERVERS = 1

The library is initialized at the same time as the engine's servers (such as RenderingServer or PhysicsServer3D).

InitializationLevel INITIALIZATION_LEVEL_SCENE = 2

The library is initialized at the same time as the engine's scene-related classes.

InitializationLevel INITIALIZATION_LEVEL_EDITOR = 3

The library is initialized at the same time as the engine's editor classes. Only happens when loading the GDExtension in the editor.

---

## Method Descriptions

InitializationLevel get_minimum_library_initialization_level() const 

Returns the lowest level required for this extension to be properly initialized (see the InitializationLevel enum).

---

bool is_library_open() const 

Returns true if this extension's library has been opened.
# GDScript

Inherits: Script < Resource < RefCounted < Object

A script implemented in the GDScript programming language.

## Description

A script implemented in the GDScript programming language, saved with the .gd extension. The script extends the functionality of all objects that instantiate it.

Calling new() creates a new instance of the script. Object.set_script() extends an existing object, if that object's class matches one of the script's base classes.

If you are looking for GDScript's built-in functions, see @GDScript instead.

## Tutorials

- GDScript documentation index

## Methods

Variant | new(...) vararg

---

## Method Descriptions

Variant new(...) vararg 

Returns a new instance of the script.

```gdscript
var MyClass = load("myclass.gd")
var instance = MyClass.new()
print(instance.get_script() == MyClass) # Prints true
```
# GDScriptSyntaxHighlighter

Inherits: EditorSyntaxHighlighter < SyntaxHighlighter < Resource < RefCounted < Object

A GDScript syntax highlighter that can be used with TextEdit and CodeEdit nodes.

## Description

Note: This class can only be used for editor plugins because it relies on editor settings.

```
var code_preview = TextEdit.new()
var highlighter = GDScriptSyntaxHighlighter.new()
code_preview.syntax_highlighter = highlighter
```

```
var codePreview = new TextEdit();
var highlighter = new GDScriptSyntaxHighlighter();
codePreview.SyntaxHighlighter = highlighter;
```
# GLTFAccessor

Inherits: Resource < RefCounted < Object

Represents a glTF accessor.

## Description

GLTFAccessor is a data structure representing a glTF accessor that would be found in the "accessors" array. A buffer is a blob of binary data. A buffer view is a slice of a buffer. An accessor is a typed interpretation of the data in a buffer view.

Most custom data stored in glTF does not need accessors, only buffer views (see GLTFBufferView). Accessors are for more advanced use cases such as interleaved mesh data encoded for the GPU.

## Tutorials

- Buffers, BufferViews, and Accessors in Khronos glTF specification [https://github.com/KhronosGroup/glTF-Tutorials/blob/master/gltfTutorial/gltfTutorial_005_BuffersBufferViewsAccessors.md]
- Runtime file loading and saving

## Properties

GLTFAccessorType | accessor_type | 0
int | buffer_view | -1
int | byte_offset | 0
GLTFComponentType | component_type | 0
int | count | 0
PackedFloat64Array | max | PackedFloat64Array()
PackedFloat64Array | min | PackedFloat64Array()
bool | normalized | false
int | sparse_count | 0
int | sparse_indices_buffer_view | 0
int | sparse_indices_byte_offset | 0
GLTFComponentType | sparse_indices_component_type | 0
int | sparse_values_buffer_view | 0
int | sparse_values_byte_offset | 0
int | type |

## Methods

GLTFAccessor | from_dictionary(dictionary: Dictionary) static
Dictionary | to_dictionary() const

---

## Enumerations

enum GLTFAccessorType
GLTFAccessorType TYPE_SCALAR = 0

Accessor type "SCALAR". For the glTF object model, this can be used to map to a single float, int, or bool value, or a float array.

GLTFAccessorType TYPE_VEC2 = 1

Accessor type "VEC2". For the glTF object model, this maps to "float2", represented in the glTF JSON as an array of two floats.

GLTFAccessorType TYPE_VEC3 = 2

Accessor type "VEC3". For the glTF object model, this maps to "float3", represented in the glTF JSON as an array of three floats.

GLTFAccessorType TYPE_VEC4 = 3

Accessor type "VEC4". For the glTF object model, this maps to "float4", represented in the glTF JSON as an array of four floats.

GLTFAccessorType TYPE_MAT2 = 4

Accessor type "MAT2". For the glTF object model, this maps to "float2x2", represented in the glTF JSON as an array of four floats.

GLTFAccessorType TYPE_MAT3 = 5

Accessor type "MAT3". For the glTF object model, this maps to "float3x3", represented in the glTF JSON as an array of nine floats.

GLTFAccessorType TYPE_MAT4 = 6

Accessor type "MAT4". For the glTF object model, this maps to "float4x4", represented in the glTF JSON as an array of sixteen floats.

---

enum GLTFComponentType
GLTFComponentType COMPONENT_TYPE_NONE = 0

Component type "NONE". This is not a valid component type, and is used to indicate that the component type is not set.

GLTFComponentType COMPONENT_TYPE_SIGNED_BYTE = 5120

Component type "BYTE". The value is 0x1400 which comes from OpenGL. This indicates data is stored in 1-byte or 8-bit signed integers. This is a core part of the glTF specification.

GLTFComponentType COMPONENT_TYPE_UNSIGNED_BYTE = 5121

Component type "UNSIGNED_BYTE". The value is 0x1401 which comes from OpenGL. This indicates data is stored in 1-byte or 8-bit unsigned integers. This is a core part of the glTF specification.

GLTFComponentType COMPONENT_TYPE_SIGNED_SHORT = 5122

Component type "SHORT". The value is 0x1402 which comes from OpenGL. This indicates data is stored in 2-byte or 16-bit signed integers. This is a core part of the glTF specification.

GLTFComponentType COMPONENT_TYPE_UNSIGNED_SHORT = 5123

Component type "UNSIGNED_SHORT". The value is 0x1403 which comes from OpenGL. This indicates data is stored in 2-byte or 16-bit unsigned integers. This is a core part of the glTF specification.

GLTFComponentType COMPONENT_TYPE_SIGNED_INT = 5124

Component type "INT". The value is 0x1404 which comes from OpenGL. This indicates data is stored in 4-byte or 32-bit signed integers. This is NOT a core part of the glTF specification, and may not be supported by all glTF importers. May be used by some extensions including KHR_interactivity.

GLTFComponentType COMPONENT_TYPE_UNSIGNED_INT = 5125

Component type "UNSIGNED_INT". The value is 0x1405 which comes from OpenGL. This indicates data is stored in 4-byte or 32-bit unsigned integers. This is a core part of the glTF specification.

GLTFComponentType COMPONENT_TYPE_SINGLE_FLOAT = 5126

Component type "FLOAT". The value is 0x1406 which comes from OpenGL. This indicates data is stored in 4-byte or 32-bit floating-point numbers. This is a core part of the glTF specification.

GLTFComponentType COMPONENT_TYPE_DOUBLE_FLOAT = 5130

Component type "DOUBLE". The value is 0x140A which comes from OpenGL. This indicates data is stored in 8-byte or 64-bit floating-point numbers. This is NOT a core part of the glTF specification, and may not be supported by all glTF importers. May be used by some extensions including KHR_interactivity.

GLTFComponentType COMPONENT_TYPE_HALF_FLOAT = 5131

Component type "HALF_FLOAT". The value is 0x140B which comes from OpenGL. This indicates data is stored in 2-byte or 16-bit floating-point numbers. This is NOT a core part of the glTF specification, and may not be supported by all glTF importers. May be used by some extensions including KHR_interactivity.

GLTFComponentType COMPONENT_TYPE_SIGNED_LONG = 5134

Component type "LONG". The value is 0x140E which comes from OpenGL. This indicates data is stored in 8-byte or 64-bit signed integers. This is NOT a core part of the glTF specification, and may not be supported by all glTF importers. May be used by some extensions including KHR_interactivity.

GLTFComponentType COMPONENT_TYPE_UNSIGNED_LONG = 5135

Component type "UNSIGNED_LONG". The value is 0x140F which comes from OpenGL. This indicates data is stored in 8-byte or 64-bit unsigned integers. This is NOT a core part of the glTF specification, and may not be supported by all glTF importers. May be used by some extensions including KHR_interactivity.

---

## Property Descriptions

GLTFAccessorType accessor_type = 0 

- void set_accessor_type(value: GLTFAccessorType)
- GLTFAccessorType get_accessor_type()

The glTF accessor type, as an enum.

---

int buffer_view = -1 

- void set_buffer_view(value: int)
- int get_buffer_view()

The index of the buffer view this accessor is referencing. If -1, this accessor is not referencing any buffer view.

---

int byte_offset = 0 

- void set_byte_offset(value: int)
- int get_byte_offset()

The offset relative to the start of the buffer view in bytes.

---

GLTFComponentType component_type = 0 

- void set_component_type(value: GLTFComponentType)
- GLTFComponentType get_component_type()

The glTF component type as an enum. See GLTFComponentType for possible values. Within the core glTF specification, a value of 5125 or "UNSIGNED_INT" must not be used for any accessor that is not referenced by mesh.primitive.indices.

---

int count = 0 

- void set_count(value: int)
- int get_count()

The number of elements referenced by this accessor.

---

PackedFloat64Array max = PackedFloat64Array() 

- void set_max(value: PackedFloat64Array)
- PackedFloat64Array get_max()

Maximum value of each component in this accessor.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat64Array for more details.

---

PackedFloat64Array min = PackedFloat64Array() 

- void set_min(value: PackedFloat64Array)
- PackedFloat64Array get_min()

Minimum value of each component in this accessor.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat64Array for more details.

---

bool normalized = false 

- void set_normalized(value: bool)
- bool get_normalized()

Specifies whether integer data values are normalized before usage.

---

int sparse_count = 0 

- void set_sparse_count(value: int)
- int get_sparse_count()

Number of deviating accessor values stored in the sparse array.

---

int sparse_indices_buffer_view = 0 

- void set_sparse_indices_buffer_view(value: int)
- int get_sparse_indices_buffer_view()

The index of the buffer view with sparse indices. The referenced buffer view MUST NOT have its target or byteStride properties defined. The buffer view and the optional byteOffset MUST be aligned to the componentType byte length.

---

int sparse_indices_byte_offset = 0 

- void set_sparse_indices_byte_offset(value: int)
- int get_sparse_indices_byte_offset()

The offset relative to the start of the buffer view in bytes.

---

GLTFComponentType sparse_indices_component_type = 0 

- void set_sparse_indices_component_type(value: GLTFComponentType)
- GLTFComponentType get_sparse_indices_component_type()

The indices component data type as an enum. Possible values are 5121 for "UNSIGNED_BYTE", 5123 for "UNSIGNED_SHORT", and 5125 for "UNSIGNED_INT".

---

int sparse_values_buffer_view = 0 

- void set_sparse_values_buffer_view(value: int)
- int get_sparse_values_buffer_view()

The index of the bufferView with sparse values. The referenced buffer view MUST NOT have its target or byteStride properties defined.

---

int sparse_values_byte_offset = 0 

- void set_sparse_values_byte_offset(value: int)
- int get_sparse_values_byte_offset()

The offset relative to the start of the bufferView in bytes.

---

int type 

- void set_type(value: int)
- int get_type()

Deprecated: Use accessor_type instead.

The glTF accessor type, as an int. Possible values are 0 for "SCALAR", 1 for "VEC2", 2 for "VEC3", 3 for "VEC4", 4 for "MAT2", 5 for "MAT3", and 6 for "MAT4".

---

## Method Descriptions

GLTFAccessor from_dictionary(dictionary: Dictionary) static 

Creates a new GLTFAccessor instance by parsing the given Dictionary.

---

Dictionary to_dictionary() const 

Serializes this GLTFAccessor instance into a Dictionary.
# GLTFAnimation

Inherits: Resource < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Tutorials

- Runtime file loading and saving

## Properties

bool | loop | false
String | original_name | ""

## Methods

Variant | get_additional_data(extension_name: StringName)
void | set_additional_data(extension_name: StringName, additional_data: Variant)

---

## Property Descriptions

bool loop = false 

- void set_loop(value: bool)
- bool get_loop()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String original_name = "" 

- void set_original_name(value: String)
- String get_original_name()

The original name of the animation.

---

## Method Descriptions

Variant get_additional_data(extension_name: StringName) 

Gets additional arbitrary data in this GLTFAnimation instance. This can be used to keep per-node state data in GLTFDocumentExtension classes, which is important because they are stateless.

The argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the return value can be anything you set. If nothing was set, the return value is null.

---

void set_additional_data(extension_name: StringName, additional_data: Variant) 

Sets additional arbitrary data in this GLTFAnimation instance. This can be used to keep per-node state data in GLTFDocumentExtension classes, which is important because they are stateless.

The first argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the second argument can be anything you want.
# GLTFBufferView

Inherits: Resource < RefCounted < Object

Represents a glTF buffer view.

## Description

GLTFBufferView is a data structure representing a glTF bufferView that would be found in the "bufferViews" array. A buffer is a blob of binary data. A buffer view is a slice of a buffer that can be used to identify and extract data from the buffer.

Most custom uses of buffers only need to use the buffer, byte_length, and byte_offset. The byte_stride and indices properties are for more advanced use cases such as interleaved mesh data encoded for the GPU.

## Tutorials

- Buffers, BufferViews, and Accessors in Khronos glTF specification [https://github.com/KhronosGroup/glTF-Tutorials/blob/master/gltfTutorial/gltfTutorial_005_BuffersBufferViewsAccessors.md]
- Runtime file loading and saving

## Properties

int | buffer | -1
int | byte_length | 0
int | byte_offset | 0
int | byte_stride | -1
bool | indices | false
bool | vertex_attributes | false

## Methods

GLTFBufferView | from_dictionary(dictionary: Dictionary) static
PackedByteArray | load_buffer_view_data(state: GLTFState) const
Dictionary | to_dictionary() const

---

## Property Descriptions

int buffer = -1 

- void set_buffer(value: int)
- int get_buffer()

The index of the buffer this buffer view is referencing. If -1, this buffer view is not referencing any buffer.

---

int byte_length = 0 

- void set_byte_length(value: int)
- int get_byte_length()

The length, in bytes, of this buffer view. If 0, this buffer view is empty.

---

int byte_offset = 0 

- void set_byte_offset(value: int)
- int get_byte_offset()

The offset, in bytes, from the start of the buffer to the start of this buffer view.

---

int byte_stride = -1 

- void set_byte_stride(value: int)
- int get_byte_stride()

The stride, in bytes, between interleaved data. If -1, this buffer view is not interleaved.

---

bool indices = false 

- void set_indices(value: bool)
- bool get_indices()

true if the GLTFBufferView's OpenGL GPU buffer type is an ELEMENT_ARRAY_BUFFER used for vertex indices (integer constant 34963). false if the buffer type is any other value. See Buffers, BufferViews, and Accessors [https://github.com/KhronosGroup/glTF-Tutorials/blob/master/gltfTutorial/gltfTutorial_005_BuffersBufferViewsAccessors.md] for possible values. This property is set on import and used on export.

---

bool vertex_attributes = false 

- void set_vertex_attributes(value: bool)
- bool get_vertex_attributes()

true if the GLTFBufferView's OpenGL GPU buffer type is an ARRAY_BUFFER used for vertex attributes (integer constant 34962). false if the buffer type is any other value. See Buffers, BufferViews, and Accessors [https://github.com/KhronosGroup/glTF-Tutorials/blob/master/gltfTutorial/gltfTutorial_005_BuffersBufferViewsAccessors.md] for possible values. This property is set on import and used on export.

---

## Method Descriptions

GLTFBufferView from_dictionary(dictionary: Dictionary) static 

Creates a new GLTFBufferView instance by parsing the given Dictionary.

---

PackedByteArray load_buffer_view_data(state: GLTFState) const 

Loads the buffer view data from the buffer referenced by this buffer view in the given GLTFState. Interleaved data with a byte stride is not yet supported by this method. The data is returned as a PackedByteArray.

---

Dictionary to_dictionary() const 

Serializes this GLTFBufferView instance into a Dictionary.
# GLTFCamera

Inherits: Resource < RefCounted < Object

Represents a glTF camera.

## Description

Represents a camera as defined by the base glTF spec.

## Tutorials

- Runtime file loading and saving
- glTF camera detailed specification [https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html#reference-camera]
- glTF camera spec and example file [https://github.com/KhronosGroup/glTF-Tutorials/blob/master/gltfTutorial/gltfTutorial_015_SimpleCameras.md]

## Properties

float | depth_far | 4000.0
float | depth_near | 0.05
float | fov | 1.3089969
bool | perspective | true
float | size_mag | 0.5

## Methods

GLTFCamera | from_dictionary(dictionary: Dictionary) static
GLTFCamera | from_node(camera_node: Camera3D) static
Dictionary | to_dictionary() const
Camera3D | to_node() const

---

## Property Descriptions

float depth_far = 4000.0 

- void set_depth_far(value: float)
- float get_depth_far()

The distance to the far culling boundary for this camera relative to its local Z axis, in meters. This maps to glTF's zfar property.

---

float depth_near = 0.05 

- void set_depth_near(value: float)
- float get_depth_near()

The distance to the near culling boundary for this camera relative to its local Z axis, in meters. This maps to glTF's znear property.

---

float fov = 1.3089969 

- void set_fov(value: float)
- float get_fov()

The FOV of the camera. This class and glTF define the camera FOV in radians, while Godot uses degrees. This maps to glTF's yfov property. This value is only used for perspective cameras, when perspective is true.

---

bool perspective = true 

- void set_perspective(value: bool)
- bool get_perspective()

If true, the camera is in perspective mode. Otherwise, the camera is in orthographic/orthogonal mode. This maps to glTF's camera type property. See Camera3D.projection and the glTF spec for more information.

---

float size_mag = 0.5 

- void set_size_mag(value: float)
- float get_size_mag()

The size of the camera. This class and glTF define the camera size magnitude as a radius in meters, while Godot defines it as a diameter in meters. This maps to glTF's ymag property. This value is only used for orthographic/orthogonal cameras, when perspective is false.

---

## Method Descriptions

GLTFCamera from_dictionary(dictionary: Dictionary) static 

Creates a new GLTFCamera instance by parsing the given Dictionary.

---

GLTFCamera from_node(camera_node: Camera3D) static 

Create a new GLTFCamera instance from the given Godot Camera3D node.

---

Dictionary to_dictionary() const 

Serializes this GLTFCamera instance into a Dictionary.

---

Camera3D to_node() const 

Converts this GLTFCamera instance into a Godot Camera3D node.
# GLTFDocument

Inherits: Resource < RefCounted < Object

Inherited By: FBXDocument

Class for importing and exporting glTF files in and out of Godot.

## Description

GLTFDocument supports reading data from a glTF file, buffer, or Godot scene. This data can then be written to the filesystem, buffer, or used to create a Godot scene.

All of the data in a glTF scene is stored in the GLTFState class. GLTFDocument processes state objects, but does not contain any scene data itself. GLTFDocument has member variables to store export configuration settings such as the image format, but is otherwise stateless. Multiple scenes can be processed with the same settings using the same GLTFDocument object and different GLTFState objects.

GLTFDocument can be extended with arbitrary functionality by extending the GLTFDocumentExtension class and registering it with GLTFDocument via register_gltf_document_extension(). This allows for custom data to be imported and exported.

## Tutorials

- Runtime file loading and saving
- glTF 'What the duck?' guide [https://www.khronos.org/files/gltf20-reference-guide.pdf]
- Khronos glTF specification [https://registry.khronos.org/glTF/]

## Properties

String | fallback_image_format | "None"
float | fallback_image_quality | 0.25
String | image_format | "PNG"
float | lossy_quality | 0.75
RootNodeMode | root_node_mode | 0
TextureMapMode | texture_map_mode | 1
VisibilityMode | visibility_mode | 0

## Methods

Error | append_from_buffer(bytes: PackedByteArray, base_path: String, state: GLTFState, flags: int = 0)
Error | append_from_file(path: String, state: GLTFState, flags: int = 0, base_path: String = "")
Error | append_from_scene(node: Node, state: GLTFState, flags: int = 0)
GLTFObjectModelProperty | export_object_model_property(state: GLTFState, node_path: NodePath, godot_node: Node, gltf_node_index: int) static
PackedByteArray | generate_buffer(state: GLTFState)
Node | generate_scene(state: GLTFState, bake_fps: float = 30, trimming: bool = false, remove_immutable_tracks: bool = true)
PackedStringArray | get_supported_gltf_extensions() static
GLTFObjectModelProperty | import_object_model_property(state: GLTFState, json_pointer: String) static
void | register_gltf_document_extension(extension: GLTFDocumentExtension, first_priority: bool = false) static
void | unregister_gltf_document_extension(extension: GLTFDocumentExtension) static
Error | write_to_filesystem(state: GLTFState, path: String)

---

## Enumerations

enum RootNodeMode
RootNodeMode ROOT_NODE_MODE_SINGLE_ROOT = 0

Treat the Godot scene's root node as the root node of the glTF file, and mark it as the single root node via the GODOT_single_root glTF extension. This will be parsed the same as ROOT_NODE_MODE_KEEP_ROOT if the implementation does not support GODOT_single_root.

RootNodeMode ROOT_NODE_MODE_KEEP_ROOT = 1

Treat the Godot scene's root node as the root node of the glTF file, but do not mark it as anything special. An extra root node will be generated when importing into Godot. This uses only vanilla glTF features. This is equivalent to the behavior in Godot 4.1 and earlier.

RootNodeMode ROOT_NODE_MODE_MULTI_ROOT = 2

Treat the Godot scene's root node as the name of the glTF scene, and add all of its children as root nodes of the glTF file. This uses only vanilla glTF features. This avoids an extra root node, but only the name of the Godot scene's root node will be preserved, as it will not be saved as a node.

---

enum TextureMapMode
TextureMapMode TEXTURE_MAP_MODE_DO_NOT_REMAP = 0

Import the texture maps in the glTF file as they are, without trying to fit them into specific texture slots suitable for Godot's built-in materials. This may be desirable if using the glTF file with custom shaders, but may not display correctly with Godot's built-in materials. This is equivalent to the behavior in Godot 4.6 and earlier.

TextureMapMode TEXTURE_MAP_MODE_REMAP_TO_STANDARD_MATERIAL = 1

Import the texture maps in the glTF file remapped to the most suitable texture slots based on Godot's StandardMaterial3D class. This is the default behavior.

---

enum VisibilityMode
VisibilityMode VISIBILITY_MODE_INCLUDE_REQUIRED = 0

If the scene contains any non-visible nodes, include them, mark them as non-visible with KHR_node_visibility, and require that importers respect their non-visibility. Downside: If the importer does not support KHR_node_visibility, the file cannot be imported.

VisibilityMode VISIBILITY_MODE_INCLUDE_OPTIONAL = 1

If the scene contains any non-visible nodes, include them, mark them as non-visible with KHR_node_visibility, and do not impose any requirements on importers. Downside: If the importer does not support KHR_node_visibility, invisible objects will be visible.

VisibilityMode VISIBILITY_MODE_EXCLUDE = 2

If the scene contains any non-visible nodes, do not include them in the export. This is the same as the behavior in Godot 4.4 and earlier. Downside: Invisible nodes will not exist in the exported file.

---

flags ImportFlags: 

ImportFlags IMPORT_FLAG_GENERATE_TANGENT_ARRAYS = 8

If true, generate vertex tangents using Mikktspace [http://www.mikktspace.com/] if the input meshes don't have tangent data. When possible, it's recommended to let the 3D modeling software generate tangents on export instead of relying on this option. Tangents are required for correct display of normal and height maps, along with any material/shader features that require tangents.

If you don't need material features that require tangents, disabling this can reduce output file size and speed up importing if the source 3D file doesn't contain tangents.

ImportFlags IMPORT_FLAG_USE_NAMED_SKIN_BINDS = 16

If checked, use named Skins for animation. The MeshInstance3D node contains 3 properties of relevance here: a skeleton NodePath pointing to the Skeleton3D node (usually ..), a mesh, and a skin:

- The Skeleton3D node contains a list of bones with names, their pose and rest, a name, and a parent bone.
- The mesh is all of the raw vertex data needed to display a mesh. In terms of the mesh, it knows how vertices are weight-painted and uses some internal numbering often imported from 3D modeling software.
- The skin contains the information necessary to bind this mesh onto this Skeleton3D. For each of the internal bone IDs chosen by the 3D modeling software, it contains two things. Firstly, a matrix known as the Bind Pose Matrix, Inverse Bind Matrix, or IBM for short. Secondly, the Skin contains each bone's name (if this flag is enabled), or the bone's index within the Skeleton3D list (if this flag is disabled).

Together, this information is enough to tell Godot how to use the bone poses in the Skeleton3D node to render the mesh from each MeshInstance3D. Note that each MeshInstance3D may share binds, as is common in models exported from Blender, or each MeshInstance3D may use a separate Skin object, as is common in models exported from other tools such as Maya.

ImportFlags IMPORT_FLAG_DISCARD_MESHES_AND_MATERIALS = 32

Ignore meshes and materials on import. When importing a scene as an AnimationLibrary, this flag is always enabled.

ImportFlags IMPORT_FLAG_FORCE_DISABLE_MESH_COMPRESSION = 64

If true, mesh compression will not be used. Consider enabling if you notice blocky artifacts in your mesh normals or UVs, or if you have meshes that are larger than a few thousand meters in each direction.

---

## Property Descriptions

String fallback_image_format = "None" 

- void set_fallback_image_format(value: String)
- String get_fallback_image_format()

The user-friendly name of the fallback image format. This is used when exporting the glTF file, including writing to a file and writing to a byte array.

This property may only be one of "None", "PNG", or "JPEG", and is only used when the image_format is not one of "None", "PNG", or "JPEG". If having multiple extension image formats is desired, that can be done using a GLTFDocumentExtension class - this property only covers the use case of providing a base glTF fallback image when using a custom image format.

---

float fallback_image_quality = 0.25 

- void set_fallback_image_quality(value: float)
- float get_fallback_image_quality()

The quality of the fallback image, if any. For PNG files, this downscales the image on both dimensions by this factor. For JPEG files, this is the lossy quality of the image. A low value is recommended, since including multiple high quality images in a glTF file defeats the file size gains of using a more efficient image format.

---

String image_format = "PNG" 

- void set_image_format(value: String)
- String get_image_format()

The user-friendly name of the export image format. This is used when exporting the glTF file, including writing to a file and writing to a byte array.

By default, Godot allows the following options: "None", "PNG", "JPEG", "Lossless WebP", and "Lossy WebP". Support for more image formats can be added in GLTFDocumentExtension classes. A single extension class can provide multiple options for the specific format to use, or even an option that uses multiple formats at once.

---

float lossy_quality = 0.75 

- void set_lossy_quality(value: float)
- float get_lossy_quality()

If image_format is a lossy image format, this determines the lossy quality of the image. On a range of 0.0 to 1.0, where 0.0 is the lowest quality and 1.0 is the highest quality. A lossy quality of 1.0 is not the same as lossless.

---

RootNodeMode root_node_mode = 0 

- void set_root_node_mode(value: RootNodeMode)
- RootNodeMode get_root_node_mode()

How to process the root node during export. The default and recommended value is ROOT_NODE_MODE_SINGLE_ROOT.

Note: Regardless of how the glTF file is exported, when importing, the root node type and name can be overridden in the scene import settings tab.

---

TextureMapMode texture_map_mode = 1 

- void set_texture_map_mode(value: TextureMapMode)
- TextureMapMode get_texture_map_mode()

How to handle texture maps during import. The default and recommended value is TEXTURE_MAP_MODE_REMAP_TO_STANDARD_MATERIAL, which automatically remaps from glTF's flexible texture map system to the more specific texture map slots in Godot's StandardMaterial3D class. Alternatively, TEXTURE_MAP_MODE_DO_NOT_REMAP can be used to preserve the original texture maps from the glTF file, which may be desirable if using the glTF file with custom shaders, but may not display correctly with Godot's built-in materials.

---

VisibilityMode visibility_mode = 0 

- void set_visibility_mode(value: VisibilityMode)
- VisibilityMode get_visibility_mode()

How to deal with node visibility during export. This setting does nothing if all nodes are visible. The default and recommended value is VISIBILITY_MODE_INCLUDE_REQUIRED, which uses the KHR_node_visibility extension.

---

## Method Descriptions

Error append_from_buffer(bytes: PackedByteArray, base_path: String, state: GLTFState, flags: int = 0) 

Takes a PackedByteArray defining a glTF and imports the data to the given GLTFState object through the state parameter.

Note: The base_path tells append_from_buffer() where to find dependencies and can be empty.

---

Error append_from_file(path: String, state: GLTFState, flags: int = 0, base_path: String = "") 

Takes a path to a glTF file and imports the data at that file path to the given GLTFState object through the state parameter.

Note: The base_path tells append_from_file() where to find dependencies and can be empty.

---

Error append_from_scene(node: Node, state: GLTFState, flags: int = 0) 

Takes a Godot Engine scene node and exports it and its descendants to the given GLTFState object through the state parameter.

---

GLTFObjectModelProperty export_object_model_property(state: GLTFState, node_path: NodePath, godot_node: Node, gltf_node_index: int) static 

Determines a mapping between the given Godot node_path and the corresponding glTF Object Model JSON pointer(s) in the generated glTF file. The details of this mapping are returned in a GLTFObjectModelProperty object. Additional mappings can be supplied via the GLTFDocumentExtension._import_object_model_property() callback method.

---

PackedByteArray generate_buffer(state: GLTFState) 

Takes a GLTFState object through the state parameter and returns a glTF PackedByteArray.

---

Node generate_scene(state: GLTFState, bake_fps: float = 30, trimming: bool = false, remove_immutable_tracks: bool = true) 

Takes a GLTFState object through the state parameter and returns a Godot Engine scene node.

The bake_fps parameter overrides the bake_fps in state.

---

PackedStringArray get_supported_gltf_extensions() static 

Returns a list of all support glTF extensions, including extensions supported directly by the engine, and extensions supported by user plugins registering GLTFDocumentExtension classes.

Note: If this method is run before a GLTFDocumentExtension is registered, its extensions won't be included in the list. Be sure to only run this method after all extensions are registered. If you run this when the engine starts, consider waiting a frame before calling this method to ensure all extensions are registered.

---

GLTFObjectModelProperty import_object_model_property(state: GLTFState, json_pointer: String) static 

Determines a mapping between the given glTF Object Model json_pointer and the corresponding Godot node path(s) in the generated Godot scene. The details of this mapping are returned in a GLTFObjectModelProperty object. Additional mappings can be supplied via the GLTFDocumentExtension._export_object_model_property() callback method.

---

void register_gltf_document_extension(extension: GLTFDocumentExtension, first_priority: bool = false) static 

Registers the given GLTFDocumentExtension instance with GLTFDocument. If first_priority is true, this extension will be run first. Otherwise, it will be run last.

Note: Like GLTFDocument itself, all GLTFDocumentExtension classes must be stateless in order to function properly. If you need to store data, use the set_additional_data and get_additional_data methods in GLTFState or GLTFNode.

---

void unregister_gltf_document_extension(extension: GLTFDocumentExtension) static 

Unregisters the given GLTFDocumentExtension instance.

---

Error write_to_filesystem(state: GLTFState, path: String) 

Takes a GLTFState object through the state parameter and writes a glTF file to the filesystem.

Note: The extension of the glTF file determines if it is a .glb binary file or a .gltf text file.
# GLTFDocumentExtension

Inherits: Resource < RefCounted < Object

Inherited By: GLTFDocumentExtensionConvertImporterMesh

GLTFDocument extension class.

## Description

Extends the functionality of the GLTFDocument class by allowing you to run arbitrary code at various stages of glTF import or export.

To use, make a new class extending GLTFDocumentExtension, override any methods you need, make an instance of your class, and register it using GLTFDocument.register_gltf_document_extension().

Note: All GLTFDocumentExtension classes are duplicated when beginning the import or export process. Except for configuration values, these classes must be stateless in order to function properly. If you need to store data, use the set_additional_data and get_additional_data methods in GLTFState or GLTFNode.

## Tutorials

- Runtime file loading and saving

## Methods

void | _convert_scene_node(state: GLTFState, gltf_node: GLTFNode, scene_node: Node) virtual
Array[Dictionary] | _export_get_property_list(root_node: Node) virtual
Error | _export_node(state: GLTFState, gltf_node: GLTFNode, json: Dictionary, node: Node) virtual
GLTFObjectModelProperty | _export_object_model_property(state: GLTFState, node_path: NodePath, godot_node: Node, gltf_node_index: int, target_object: Object, target_depth: int) virtual
Error | _export_post(state: GLTFState) virtual
Error | _export_post_convert(state: GLTFState, root: Node) virtual
Error | _export_preflight(state: GLTFState, root: Node) virtual
Error | _export_preserialize(state: GLTFState) virtual
Node3D | _generate_scene_node(state: GLTFState, gltf_node: GLTFNode, scene_parent: Node) virtual
String | _get_image_file_extension() virtual
PackedStringArray | _get_saveable_image_formats() virtual
PackedStringArray | _get_supported_extensions() virtual
Error | _import_node(state: GLTFState, gltf_node: GLTFNode, json: Dictionary, node: Node) virtual
GLTFObjectModelProperty | _import_object_model_property(state: GLTFState, split_json_pointer: PackedStringArray, partial_paths: Array[NodePath]) virtual
Error | _import_post(state: GLTFState, root: Node) virtual
Error | _import_post_parse(state: GLTFState) virtual
Error | _import_pre_generate(state: GLTFState) virtual
Error | _import_preflight(state: GLTFState, extensions: PackedStringArray) virtual
Error | _parse_image_data(state: GLTFState, image_data: PackedByteArray, mime_type: String, ret_image: Image) virtual
Error | _parse_node_extensions(state: GLTFState, gltf_node: GLTFNode, extensions: Dictionary) virtual
Error | _parse_texture_json(state: GLTFState, texture_json: Dictionary, ret_gltf_texture: GLTFTexture) virtual
Error | _save_image_at_path(state: GLTFState, image: Image, file_path: String, image_format: String, lossy_quality: float) virtual
PackedByteArray | _serialize_image_to_bytes(state: GLTFState, image: Image, image_dict: Dictionary, image_format: String, lossy_quality: float) virtual
Error | _serialize_texture_json(state: GLTFState, texture_json: Dictionary, gltf_texture: GLTFTexture, image_format: String) virtual

---

## Method Descriptions

void _convert_scene_node(state: GLTFState, gltf_node: GLTFNode, scene_node: Node) virtual 

Part of the export process. This method is run after _export_preflight() and before _export_post_convert().

Runs when converting the data from a Godot scene node. This method can be used to process the Godot scene node data into a format that can be used by _export_node().

---

Array[Dictionary] _export_get_property_list(root_node: Node) virtual 

Runs prior to the export process. This method is run before _export_preflight() when exporting a scene from the editor, or it may not be run at all in other situations.

Unlike the rest of the export methods, this does not run when calling a GLTFDocument's export methods in sequence with everything else, but rather runs before that entire process occurs, allowing configuration to occur beforehand, potentially minutes or hours in advance of _export_preflight(). This allows extensions to decide which properties to show in the editor export settings dialog based on the contents of the scene, hiding any settings that are not relevant for that scene. The root_node parameter may be null, in which case all properties should be shown.

---

Error _export_node(state: GLTFState, gltf_node: GLTFNode, json: Dictionary, node: Node) virtual 

Part of the export process. This method is run after _get_saveable_image_formats() and before _export_post(). If this GLTFDocumentExtension is used for exporting images, this runs after _serialize_texture_json().

This method can be used to modify the final JSON of each node. Data should be primarily stored in gltf_node prior to serializing the JSON, but the original Godot Node is also provided if available. node may be null if not available, such as when exporting glTF data not generated from a Godot scene.

---

GLTFObjectModelProperty _export_object_model_property(state: GLTFState, node_path: NodePath, godot_node: Node, gltf_node_index: int, target_object: Object, target_depth: int) virtual 

Part of the export process. Allows GLTFDocumentExtension classes to provide mappings for properties of nodes in the Godot scene tree, to JSON pointers to glTF properties, as defined by the glTF object model.

Returns a GLTFObjectModelProperty instance that defines how the property should be mapped. If your extension can't handle the property, return null or an instance without any JSON pointers (see GLTFObjectModelProperty.has_json_pointers()). You should use GLTFObjectModelProperty.set_types() to set the types, and set the JSON pointer(s) using the GLTFObjectModelProperty.json_pointers property.

The parameters provide context for the property, including the NodePath, the Godot node, the GLTF node index, and the target object. The target_object will be equal to godot_node if no sub-object can be found, otherwise it will point to a sub-object. For example, if the path is ^"A/B/C/MeshInstance3D:mesh:surface_0/material:emission_intensity", it will get the node, then the mesh, and then the material, so target_object will be the Material resource, and target_depth will be 2 because 2 levels were traversed to get to the target.

---

Error _export_post(state: GLTFState) virtual 

Part of the export process. This method is run last, after all other parts of the export process.

This method can be used to modify the final JSON of the generated glTF file.

---

Error _export_post_convert(state: GLTFState, root: Node) virtual 

Part of the export process. This method is run after _convert_scene_node() and before _export_preserialize().

This method can be used to modify the converted node data structures before serialization with any additional data from the scene tree.

---

Error _export_preflight(state: GLTFState, root: Node) virtual 

Part of the export process. This method is run first, before all other parts of the export process.

The return value is used to determine if this GLTFDocumentExtension instance should be used for exporting a given glTF file. If @GlobalScope.OK, the export will use this GLTFDocumentExtension instance. If not overridden, @GlobalScope.OK is returned.

---

Error _export_preserialize(state: GLTFState) virtual 

Part of the export process. This method is run after _export_post_convert() and before _get_saveable_image_formats().

This method can be used to alter the state before performing serialization. It runs every time when generating a buffer with GLTFDocument.generate_buffer() or writing to the file system with GLTFDocument.write_to_filesystem().

---

Node3D _generate_scene_node(state: GLTFState, gltf_node: GLTFNode, scene_parent: Node) virtual 

Part of the import process. This method is run after _import_pre_generate() and before _import_node().

Runs when generating a Godot scene node from a GLTFNode. The returned node will be added to the scene tree. Multiple nodes can be generated in this step if they are added as a child of the returned node.

Note: The scene_parent parameter may be null if this is the single root node.

---

String _get_image_file_extension() virtual 

Returns the file extension to use for saving image data into, for example, ".png". If defined, when this extension is used to handle images, and the images are saved to a separate file, the image bytes will be copied to a file with this extension. If this is set, there should be a ResourceImporter class able to import the file. If not defined or empty, Godot will save the image into a PNG file.

---

PackedStringArray _get_saveable_image_formats() virtual 

Part of the export process. This method is run after _convert_scene_node() and before _export_node().

Returns an array of the image formats that can be saved/exported by this extension. This extension will only be selected as the image exporter if the GLTFDocument's GLTFDocument.image_format is in this array. If this GLTFDocumentExtension is selected as the image exporter, one of the _save_image_at_path() or _serialize_image_to_bytes() methods will run next, otherwise _export_node() will run next. If the format name contains "Lossy", the lossy quality slider will be displayed.

---

PackedStringArray _get_supported_extensions() virtual 

Part of the import process. This method is run after _import_preflight() and before _parse_node_extensions().

Returns an array of the glTF extensions supported by this GLTFDocumentExtension class. This is used to validate if a glTF file with required extensions can be loaded.

---

Error _import_node(state: GLTFState, gltf_node: GLTFNode, json: Dictionary, node: Node) virtual 

Part of the import process. This method is run after _generate_scene_node() and before _import_post().

This method can be used to make modifications to each of the generated Godot scene nodes.

---

GLTFObjectModelProperty _import_object_model_property(state: GLTFState, split_json_pointer: PackedStringArray, partial_paths: Array[NodePath]) virtual 

Part of the import process. Allows GLTFDocumentExtension classes to provide mappings for JSON pointers to glTF properties, as defined by the glTF object model, to properties of nodes in the Godot scene tree.

Returns a GLTFObjectModelProperty instance that defines how the property should be mapped. If your extension can't handle the property, return null or an instance without any NodePaths (see GLTFObjectModelProperty.has_node_paths()). You should use GLTFObjectModelProperty.set_types() to set the types, and GLTFObjectModelProperty.append_path_to_property() function is useful for most simple cases.

In many cases, partial_paths will contain the start of a path, allowing the extension to complete the path. For example, for /nodes/3/extensions/MY_ext/prop, Godot will pass you a NodePath that leads to node 3, so the GLTFDocumentExtension class only needs to resolve the last MY_ext/prop part of the path. In this example, the extension should check split.size() > 4 and split[0] == "nodes" and split[2] == "extensions" and split[3] == "MY_ext" at the start of the function to check if this JSON pointer applies to it, then it can use partial_paths and handle split[4].

---

Error _import_post(state: GLTFState, root: Node) virtual 

Part of the import process. This method is run last, after all other parts of the import process.

This method can be used to modify the final Godot scene generated by the import process.

---

Error _import_post_parse(state: GLTFState) virtual 

Part of the import process. This method is run after _parse_node_extensions() and before _import_pre_generate().

This method can be used to modify any of the data imported so far after parsing each node, but before generating the scene or any of its nodes.

---

Error _import_pre_generate(state: GLTFState) virtual 

Part of the import process. This method is run after _import_post_parse() and before _generate_scene_node().

This method can be used to modify or read from any of the processed data structures, before generating the nodes and then running the final per-node import step.

---

Error _import_preflight(state: GLTFState, extensions: PackedStringArray) virtual 

Part of the import process. This method is run first, before all other parts of the import process.

The return value is used to determine if this GLTFDocumentExtension instance should be used for importing a given glTF file. If @GlobalScope.OK, the import will use this GLTFDocumentExtension instance. If not overridden, @GlobalScope.OK is returned.

---

Error _parse_image_data(state: GLTFState, image_data: PackedByteArray, mime_type: String, ret_image: Image) virtual 

Part of the import process. This method is run after _parse_node_extensions() and before _parse_texture_json().

Runs when parsing image data from a glTF file. The data could be sourced from a separate file, a URI, or a buffer, and then is passed as a byte array.

---

Error _parse_node_extensions(state: GLTFState, gltf_node: GLTFNode, extensions: Dictionary) virtual 

Part of the import process. This method is run after _get_supported_extensions() and before _import_post_parse().

Runs when parsing the node extensions of a GLTFNode. This method can be used to process the extension JSON data into a format that can be used by _generate_scene_node(). The return value should be a member of the Error enum.

---

Error _parse_texture_json(state: GLTFState, texture_json: Dictionary, ret_gltf_texture: GLTFTexture) virtual 

Part of the import process. This method is run after _parse_image_data() and before _generate_scene_node().

Runs when parsing the texture JSON from the glTF textures array. This can be used to set the source image index to use as the texture.

---

Error _save_image_at_path(state: GLTFState, image: Image, file_path: String, image_format: String, lossy_quality: float) virtual 

Part of the export process. This method is run after _get_saveable_image_formats() and before _serialize_texture_json().

This method is run when saving images separately from the glTF file. When images are embedded, _serialize_image_to_bytes() runs instead. Note that these methods only run when this GLTFDocumentExtension is selected as the image exporter.

---

PackedByteArray _serialize_image_to_bytes(state: GLTFState, image: Image, image_dict: Dictionary, image_format: String, lossy_quality: float) virtual 

Part of the export process. This method is run after _get_saveable_image_formats() and before _serialize_texture_json().

This method is run when embedding images in the glTF file. When images are saved separately, _save_image_at_path() runs instead. Note that these methods only run when this GLTFDocumentExtension is selected as the image exporter.

This method must set the image MIME type in the image_dict with the "mimeType" key. For example, for a PNG image, it would be set to "image/png". The return value must be a PackedByteArray containing the image data.

---

Error _serialize_texture_json(state: GLTFState, texture_json: Dictionary, gltf_texture: GLTFTexture, image_format: String) virtual 

Part of the export process. This method is run after _save_image_at_path() or _serialize_image_to_bytes(), and before _export_node(). Note that this method only runs when this GLTFDocumentExtension is selected as the image exporter.

This method can be used to set up the extensions for the texture JSON by editing texture_json. The extension must also be added as used extension with GLTFState.add_used_extension(), be sure to set required to true if you are not providing a fallback.
# GLTFDocumentExtensionConvertImporterMesh

Inherits: GLTFDocumentExtension < Resource < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Tutorials

- Runtime file loading and saving
# GLTFLight

Inherits: Resource < RefCounted < Object

Represents a glTF light.

## Description

Represents a light as defined by the KHR_lights_punctual glTF extension.

## Tutorials

- Runtime file loading and saving
- KHR_lights_punctual glTF extension spec [https://github.com/KhronosGroup/glTF/blob/main/extensions/2.0/Khronos/KHR_lights_punctual]

## Properties

Color | color | Color(1, 1, 1, 1)
float | inner_cone_angle | 0.0
float | intensity | 1.0
String | light_type | ""
float | outer_cone_angle | 0.7853982
float | range | inf

## Methods

GLTFLight | from_dictionary(dictionary: Dictionary) static
GLTFLight | from_node(light_node: Light3D) static
Variant | get_additional_data(extension_name: StringName)
void | set_additional_data(extension_name: StringName, additional_data: Variant)
Dictionary | to_dictionary() const
Light3D | to_node() const

---

## Property Descriptions

Color color = Color(1, 1, 1, 1) 

- void set_color(value: Color)
- Color get_color()

The Color of the light in linear space. Defaults to white. A black color causes the light to have no effect.

This value is linear to match glTF, but will be converted to nonlinear sRGB when creating a Godot Light3D node upon import, or converted to linear when exporting a Godot Light3D to glTF.

---

float inner_cone_angle = 0.0 

- void set_inner_cone_angle(value: float)
- float get_inner_cone_angle()

The inner angle of the cone in a spotlight. Must be less than or equal to the outer cone angle.

Within this angle, the light is at full brightness. Between the inner and outer cone angles, there is a transition from full brightness to zero brightness. When creating a Godot SpotLight3D, the ratio between the inner and outer cone angles is used to calculate the attenuation of the light.

---

float intensity = 1.0 

- void set_intensity(value: float)
- float get_intensity()

The intensity of the light. This is expressed in candelas (lumens per steradian) for point and spot lights, and lux (lumens per m²) for directional lights. When creating a Godot light, this value is converted to a unitless multiplier.

---

String light_type = "" 

- void set_light_type(value: String)
- String get_light_type()

The type of the light. The values accepted by Godot are "point", "spot", and "directional", which correspond to Godot's OmniLight3D, SpotLight3D, and DirectionalLight3D respectively.

---

float outer_cone_angle = 0.7853982 

- void set_outer_cone_angle(value: float)
- float get_outer_cone_angle()

The outer angle of the cone in a spotlight. Must be greater than or equal to the inner angle.

At this angle, the light drops off to zero brightness. Between the inner and outer cone angles, there is a transition from full brightness to zero brightness. If this angle is a half turn, then the spotlight emits in all directions. When creating a Godot SpotLight3D, the outer cone angle is used as the angle of the spotlight.

---

float range = inf 

- void set_range(value: float)
- float get_range()

The range of the light, beyond which the light has no effect. glTF lights with no range defined behave like physical lights (which have infinite range). When creating a Godot light, the range is clamped to 4096.0.

---

## Method Descriptions

GLTFLight from_dictionary(dictionary: Dictionary) static 

Creates a new GLTFLight instance by parsing the given Dictionary.

---

GLTFLight from_node(light_node: Light3D) static 

Create a new GLTFLight instance from the given Godot Light3D node.

---

Variant get_additional_data(extension_name: StringName) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_additional_data(extension_name: StringName, additional_data: Variant) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary to_dictionary() const 

Serializes this GLTFLight instance into a Dictionary.

---

Light3D to_node() const 

Converts this GLTFLight instance into a Godot Light3D node.
# GLTFMesh

Inherits: Resource < RefCounted < Object

GLTFMesh represents a glTF mesh.

## Description

GLTFMesh handles 3D mesh data imported from glTF files. It includes properties for blend channels, blend weights, instance materials, and the mesh itself.

## Tutorials

- Runtime file loading and saving

## Properties

PackedFloat32Array | blend_weights | PackedFloat32Array()
Array[Material] | instance_materials | []
ImporterMesh | mesh |
String | original_name | ""

## Methods

Variant | get_additional_data(extension_name: StringName)
void | set_additional_data(extension_name: StringName, additional_data: Variant)

---

## Property Descriptions

PackedFloat32Array blend_weights = PackedFloat32Array() 

- void set_blend_weights(value: PackedFloat32Array)
- PackedFloat32Array get_blend_weights()

An array of floats representing the blend weights of the mesh.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat32Array for more details.

---

Array[Material] instance_materials = [] 

- void set_instance_materials(value: Array[Material])
- Array[Material] get_instance_materials()

An array of Material objects representing the materials used in the mesh.

---

ImporterMesh mesh 

- void set_mesh(value: ImporterMesh)
- ImporterMesh get_mesh()

The ImporterMesh object representing the mesh itself.

---

String original_name = "" 

- void set_original_name(value: String)
- String get_original_name()

The original name of the mesh.

---

## Method Descriptions

Variant get_additional_data(extension_name: StringName) 

Gets additional arbitrary data in this GLTFMesh instance. This can be used to keep per-node state data in GLTFDocumentExtension classes, which is important because they are stateless.

The argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the return value can be anything you set. If nothing was set, the return value is null.

---

void set_additional_data(extension_name: StringName, additional_data: Variant) 

Sets additional arbitrary data in this GLTFMesh instance. This can be used to keep per-node state data in GLTFDocumentExtension classes, which is important because they are stateless.

The first argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the second argument can be anything you want.
# GLTFNode

Inherits: Resource < RefCounted < Object

glTF node class.

## Description

Represents a glTF node. glTF nodes may have names, transforms, children (other glTF nodes), and more specialized properties (represented by their own classes).

glTF nodes generally exist inside of GLTFState which represents all data of a glTF file. Most of GLTFNode's properties are indices of other data in the glTF file. You can extend a glTF node with additional properties by using get_additional_data() and set_additional_data().

## Tutorials

- Runtime file loading and saving
- glTF scene and node spec [https://github.com/KhronosGroup/glTF-Tutorials/blob/master/gltfTutorial/gltfTutorial_004_ScenesNodes.md"]

## Properties

int | camera | -1
PackedInt32Array | children | PackedInt32Array()
int | height | -1
int | light | -1
int | mesh | -1
String | original_name | ""
int | parent | -1
Vector3 | position | Vector3(0, 0, 0)
Quaternion | rotation | Quaternion(0, 0, 0, 1)
Vector3 | scale | Vector3(1, 1, 1)
int | skeleton | -1
int | skin | -1
bool | visible | true
Transform3D | xform | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)

## Methods

void | append_child_index(child_index: int)
Variant | get_additional_data(extension_name: StringName)
NodePath | get_scene_node_path(gltf_state: GLTFState, handle_skeletons: bool = true)
void | set_additional_data(extension_name: StringName, additional_data: Variant)

---

## Property Descriptions

int camera = -1 

- void set_camera(value: int)
- int get_camera()

If this glTF node is a camera, the index of the GLTFCamera in the GLTFState that describes the camera's properties. If -1, this node is not a camera.

---

PackedInt32Array children = PackedInt32Array() 

- void set_children(value: PackedInt32Array)
- PackedInt32Array get_children()

The indices of the child nodes in the GLTFState. If this glTF node has no children, this will be an empty array.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

int height = -1 

- void set_height(value: int)
- int get_height()

How deep into the node hierarchy this node is. A root node will have a height of 0, its children will have a height of 1, and so on. If -1, the height has not been calculated.

---

int light = -1 

- void set_light(value: int)
- int get_light()

If this glTF node is a light, the index of the GLTFLight in the GLTFState that describes the light's properties. If -1, this node is not a light.

---

int mesh = -1 

- void set_mesh(value: int)
- int get_mesh()

If this glTF node is a mesh, the index of the GLTFMesh in the GLTFState that describes the mesh's properties. If -1, this node is not a mesh.

---

String original_name = "" 

- void set_original_name(value: String)
- String get_original_name()

The original name of the node.

---

int parent = -1 

- void set_parent(value: int)
- int get_parent()

The index of the parent node in the GLTFState. If -1, this node is a root node.

---

Vector3 position = Vector3(0, 0, 0) 

- void set_position(value: Vector3)
- Vector3 get_position()

The position of the glTF node relative to its parent.

---

Quaternion rotation = Quaternion(0, 0, 0, 1) 

- void set_rotation(value: Quaternion)
- Quaternion get_rotation()

The rotation of the glTF node relative to its parent.

---

Vector3 scale = Vector3(1, 1, 1) 

- void set_scale(value: Vector3)
- Vector3 get_scale()

The scale of the glTF node relative to its parent.

---

int skeleton = -1 

- void set_skeleton(value: int)
- int get_skeleton()

If this glTF node has a skeleton, the index of the GLTFSkeleton in the GLTFState that describes the skeleton's properties. If -1, this node does not have a skeleton.

---

int skin = -1 

- void set_skin(value: int)
- int get_skin()

If this glTF node has a skin, the index of the GLTFSkin in the GLTFState that describes the skin's properties. If -1, this node does not have a skin.

---

bool visible = true 

- void set_visible(value: bool)
- bool get_visible()

If true, the GLTF node is visible. If false, the GLTF node is not visible. This is converted to the Node3D.visible property in the Godot scene, and is exported to KHR_node_visibility when false.

---

Transform3D xform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_xform(value: Transform3D)
- Transform3D get_xform()

The transform of the glTF node relative to its parent. This property is usually unused since the position, rotation, and scale properties are preferred.

---

## Method Descriptions

void append_child_index(child_index: int) 

Appends the given child node index to the children array.

---

Variant get_additional_data(extension_name: StringName) 

Gets additional arbitrary data in this GLTFNode instance. This can be used to keep per-node state data in GLTFDocumentExtension classes, which is important because they are stateless.

The argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the return value can be anything you set. If nothing was set, the return value is null.

---

NodePath get_scene_node_path(gltf_state: GLTFState, handle_skeletons: bool = true) 

Returns the NodePath that this GLTF node will have in the Godot scene tree after being imported. This is useful when importing glTF object model pointers with GLTFObjectModelProperty, for handling extensions such as KHR_animation_pointer or KHR_interactivity.

If handle_skeletons is true, paths to skeleton bone glTF nodes will be resolved properly. For example, a path that would be ^"A/B/C/Bone1/Bone2/Bone3" if false will become ^"A/B/C/Skeleton3D:Bone3".

---

void set_additional_data(extension_name: StringName, additional_data: Variant) 

Sets additional arbitrary data in this GLTFNode instance. This can be used to keep per-node state data in GLTFDocumentExtension classes, which is important because they are stateless.

The first argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the second argument can be anything you want.
# GLTFPhysicsBody

Inherits: Resource < RefCounted < Object

Represents a glTF physics body.

## Description

Represents a physics body as an intermediary between the OMI_physics_body glTF data and Godot's nodes, and it's abstracted in a way that allows adding support for different glTF physics extensions in the future.

## Tutorials

- Runtime file loading and saving
- OMI_physics_body glTF extension [https://github.com/omigroup/gltf-extensions/tree/main/extensions/2.0/OMI_physics_body]

## Properties

Vector3 | angular_velocity | Vector3(0, 0, 0)
String | body_type | "rigid"
Vector3 | center_of_mass | Vector3(0, 0, 0)
Vector3 | inertia_diagonal | Vector3(0, 0, 0)
Quaternion | inertia_orientation | Quaternion(0, 0, 0, 1)
Basis | inertia_tensor | Basis(0, 0, 0, 0, 0, 0, 0, 0, 0)
Vector3 | linear_velocity | Vector3(0, 0, 0)
float | mass | 1.0

## Methods

GLTFPhysicsBody | from_dictionary(dictionary: Dictionary) static
GLTFPhysicsBody | from_node(body_node: CollisionObject3D) static
Dictionary | to_dictionary() const
CollisionObject3D | to_node() const

---

## Property Descriptions

Vector3 angular_velocity = Vector3(0, 0, 0) 

- void set_angular_velocity(value: Vector3)
- Vector3 get_angular_velocity()

The angular velocity of the physics body, in radians per second. This is only used when the body type is "rigid" or "vehicle".

---

String body_type = "rigid" 

- void set_body_type(value: String)
- String get_body_type()

The type of the body.

When importing, this controls what type of CollisionObject3D node Godot should generate. Valid values are "static", "animatable", "character", "rigid", "vehicle", and "trigger".

When exporting, this will be squashed down to one of "static", "kinematic", or "dynamic" motion types, or the "trigger" property.

---

Vector3 center_of_mass = Vector3(0, 0, 0) 

- void set_center_of_mass(value: Vector3)
- Vector3 get_center_of_mass()

The center of mass of the body, in meters. This is in local space relative to the body. By default, the center of the mass is the body's origin.

---

Vector3 inertia_diagonal = Vector3(0, 0, 0) 

- void set_inertia_diagonal(value: Vector3)
- Vector3 get_inertia_diagonal()

The inertia strength of the physics body, in kilogram meter squared (kg⋅m²). This represents the inertia around the principle axes, the diagonal of the inertia tensor matrix. This is only used when the body type is "rigid" or "vehicle".

When converted to a Godot RigidBody3D node, if this value is zero, then the inertia will be calculated automatically.

---

Quaternion inertia_orientation = Quaternion(0, 0, 0, 1) 

- void set_inertia_orientation(value: Quaternion)
- Quaternion get_inertia_orientation()

The inertia orientation of the physics body. This defines the rotation of the inertia's principle axes relative to the object's local axes. This is only used when the body type is "rigid" or "vehicle" and inertia_diagonal is set to a non-zero value.

---

Basis inertia_tensor = Basis(0, 0, 0, 0, 0, 0, 0, 0, 0) 

- void set_inertia_tensor(value: Basis)
- Basis get_inertia_tensor()

Deprecated: This property may be changed or removed in future versions.

The inertia tensor of the physics body, in kilogram meter squared (kg⋅m²). This is only used when the body type is "rigid" or "vehicle".

When converted to a Godot RigidBody3D node, if this value is zero, then the inertia will be calculated automatically.

---

Vector3 linear_velocity = Vector3(0, 0, 0) 

- void set_linear_velocity(value: Vector3)
- Vector3 get_linear_velocity()

The linear velocity of the physics body, in meters per second. This is only used when the body type is "rigid" or "vehicle".

---

float mass = 1.0 

- void set_mass(value: float)
- float get_mass()

The mass of the physics body, in kilograms. This is only used when the body type is "rigid" or "vehicle".

---

## Method Descriptions

GLTFPhysicsBody from_dictionary(dictionary: Dictionary) static 

Creates a new GLTFPhysicsBody instance by parsing the given Dictionary in the OMI_physics_body glTF extension format.

---

GLTFPhysicsBody from_node(body_node: CollisionObject3D) static 

Creates a new GLTFPhysicsBody instance from the given Godot CollisionObject3D node.

---

Dictionary to_dictionary() const 

Serializes this GLTFPhysicsBody instance into a Dictionary. It will be in the format expected by the OMI_physics_body glTF extension.

---

CollisionObject3D to_node() const 

Converts this GLTFPhysicsBody instance into a Godot CollisionObject3D node.
# GLTFPhysicsShape

Inherits: Resource < RefCounted < Object

Represents a glTF physics shape.

## Description

Represents a physics shape as defined by the OMI_physics_shape or OMI_collider glTF extensions. This class is an intermediary between the glTF data and Godot's nodes, and it's abstracted in a way that allows adding support for different glTF physics extensions in the future.

## Tutorials

- Runtime file loading and saving
- OMI_physics_shape glTF extension [https://github.com/omigroup/gltf-extensions/tree/main/extensions/2.0/OMI_physics_shape]
- OMI_collider glTF extension [https://github.com/omigroup/gltf-extensions/tree/main/extensions/2.0/Archived/OMI_collider]

## Properties

float | height | 2.0
ImporterMesh | importer_mesh |
bool | is_trigger | false
int | mesh_index | -1
float | radius | 0.5
String | shape_type | ""
Vector3 | size | Vector3(1, 1, 1)

## Methods

GLTFPhysicsShape | from_dictionary(dictionary: Dictionary) static
GLTFPhysicsShape | from_node(shape_node: CollisionShape3D) static
GLTFPhysicsShape | from_resource(shape_resource: Shape3D) static
Dictionary | to_dictionary() const
CollisionShape3D | to_node(cache_shapes: bool = false)
Shape3D | to_resource(cache_shapes: bool = false)

---

## Property Descriptions

float height = 2.0 

- void set_height(value: float)
- float get_height()

The height of the shape, in meters. This is only used when the shape type is "capsule" or "cylinder". This value should not be negative, and for "capsule" it should be at least twice the radius.

---

ImporterMesh importer_mesh 

- void set_importer_mesh(value: ImporterMesh)
- ImporterMesh get_importer_mesh()

The ImporterMesh resource of the shape. This is only used when the shape type is "hull" (convex hull) or "trimesh" (concave trimesh).

---

bool is_trigger = false 

- void set_is_trigger(value: bool)
- bool get_is_trigger()

If true, indicates that this shape is a trigger. For Godot, this means that the shape should be a child of an Area3D node.

This is the only variable not used in the to_node() method, it's intended to be used alongside when deciding where to add the generated node as a child.

---

int mesh_index = -1 

- void set_mesh_index(value: int)
- int get_mesh_index()

The index of the shape's mesh in the glTF file. This is only used when the shape type is "hull" (convex hull) or "trimesh" (concave trimesh).

---

float radius = 0.5 

- void set_radius(value: float)
- float get_radius()

The radius of the shape, in meters. This is only used when the shape type is "capsule", "cylinder", or "sphere". This value should not be negative.

---

String shape_type = "" 

- void set_shape_type(value: String)
- String get_shape_type()

The type of shape this shape represents. Valid values are "box", "capsule", "cylinder", "sphere", "hull", and "trimesh".

---

Vector3 size = Vector3(1, 1, 1) 

- void set_size(value: Vector3)
- Vector3 get_size()

The size of the shape, in meters. This is only used when the shape type is "box", and it represents the "diameter" of the box. This value should not be negative.

---

## Method Descriptions

GLTFPhysicsShape from_dictionary(dictionary: Dictionary) static 

Creates a new GLTFPhysicsShape instance by parsing the given Dictionary.

---

GLTFPhysicsShape from_node(shape_node: CollisionShape3D) static 

Creates a new GLTFPhysicsShape instance from the given Godot CollisionShape3D node.

---

GLTFPhysicsShape from_resource(shape_resource: Shape3D) static 

Creates a new GLTFPhysicsShape instance from the given Godot Shape3D resource.

---

Dictionary to_dictionary() const 

Serializes this GLTFPhysicsShape instance into a Dictionary in the format defined by OMI_physics_shape.

---

CollisionShape3D to_node(cache_shapes: bool = false) 

Converts this GLTFPhysicsShape instance into a Godot CollisionShape3D node.

---

Shape3D to_resource(cache_shapes: bool = false) 

Converts this GLTFPhysicsShape instance into a Godot Shape3D resource.
# GLTFSkeleton

Inherits: Resource < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Tutorials

- Runtime file loading and saving

## Properties

PackedInt32Array | joints | PackedInt32Array()
PackedInt32Array | roots | PackedInt32Array()

## Methods

BoneAttachment3D | get_bone_attachment(idx: int)
int | get_bone_attachment_count()
Dictionary | get_godot_bone_node()
Skeleton3D | get_godot_skeleton()
Array[String] | get_unique_names()
void | set_godot_bone_node(godot_bone_node: Dictionary)
void | set_unique_names(unique_names: Array[String])

---

## Property Descriptions

PackedInt32Array joints = PackedInt32Array() 

- void set_joints(value: PackedInt32Array)
- PackedInt32Array get_joints()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

PackedInt32Array roots = PackedInt32Array() 

- void set_roots(value: PackedInt32Array)
- PackedInt32Array get_roots()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

## Method Descriptions

BoneAttachment3D get_bone_attachment(idx: int) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int get_bone_attachment_count() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary get_godot_bone_node() 

Returns a Dictionary that maps skeleton bone indices to the indices of glTF nodes. This property is unused during import, and only set during export. In a glTF file, a bone is a node, so Godot converts skeleton bones to glTF nodes.

---

Skeleton3D get_godot_skeleton() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[String] get_unique_names() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_godot_bone_node(godot_bone_node: Dictionary) 

Sets a Dictionary that maps skeleton bone indices to the indices of glTF nodes. This property is unused during import, and only set during export. In a glTF file, a bone is a node, so Godot converts skeleton bones to glTF nodes.

---

void set_unique_names(unique_names: Array[String]) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# GLTFSkin

Inherits: Resource < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Tutorials

- Runtime file loading and saving

## Properties

Skin | godot_skin |
PackedInt32Array | joints | PackedInt32Array()
PackedInt32Array | joints_original | PackedInt32Array()
PackedInt32Array | non_joints | PackedInt32Array()
PackedInt32Array | roots | PackedInt32Array()
int | skeleton | -1
int | skin_root | -1

## Methods

Array[Transform3D] | get_inverse_binds()
Dictionary | get_joint_i_to_bone_i()
Dictionary | get_joint_i_to_name()
void | set_inverse_binds(inverse_binds: Array[Transform3D])
void | set_joint_i_to_bone_i(joint_i_to_bone_i: Dictionary)
void | set_joint_i_to_name(joint_i_to_name: Dictionary)

---

## Property Descriptions

Skin godot_skin 

- void set_godot_skin(value: Skin)
- Skin get_godot_skin()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedInt32Array joints = PackedInt32Array() 

- void set_joints(value: PackedInt32Array)
- PackedInt32Array get_joints()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

PackedInt32Array joints_original = PackedInt32Array() 

- void set_joints_original(value: PackedInt32Array)
- PackedInt32Array get_joints_original()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

PackedInt32Array non_joints = PackedInt32Array() 

- void set_non_joints(value: PackedInt32Array)
- PackedInt32Array get_non_joints()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

PackedInt32Array roots = PackedInt32Array() 

- void set_roots(value: PackedInt32Array)
- PackedInt32Array get_roots()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

int skeleton = -1 

- void set_skeleton(value: int)
- int get_skeleton()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int skin_root = -1 

- void set_skin_root(value: int)
- int get_skin_root()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

Array[Transform3D] get_inverse_binds() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary get_joint_i_to_bone_i() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary get_joint_i_to_name() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_inverse_binds(inverse_binds: Array[Transform3D]) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_joint_i_to_bone_i(joint_i_to_bone_i: Dictionary) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_joint_i_to_name(joint_i_to_name: Dictionary) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# GLTFSpecGloss

Inherits: Resource < RefCounted < Object

Archived glTF extension for specular/glossy materials.

## Description

KHR_materials_pbrSpecularGlossiness is an archived glTF extension. This means that it is deprecated and not recommended for new files. However, it is still supported for loading old files.

## Tutorials

- Runtime file loading and saving
- KHR_materials_pbrSpecularGlossiness glTF extension spec [https://github.com/KhronosGroup/glTF/blob/main/extensions/2.0/Archived/KHR_materials_pbrSpecularGlossiness]

## Properties

Color | diffuse_factor | Color(1, 1, 1, 1)
Image | diffuse_img |
float | gloss_factor | 1.0
Image | spec_gloss_img |
Color | specular_factor | Color(1, 1, 1, 1)

---

## Property Descriptions

Color diffuse_factor = Color(1, 1, 1, 1) 

- void set_diffuse_factor(value: Color)
- Color get_diffuse_factor()

The reflected diffuse factor of the material.

---

Image diffuse_img 

- void set_diffuse_img(value: Image)
- Image get_diffuse_img()

The diffuse texture.

---

float gloss_factor = 1.0 

- void set_gloss_factor(value: float)
- float get_gloss_factor()

The glossiness or smoothness of the material.

---

Image spec_gloss_img 

- void set_spec_gloss_img(value: Image)
- Image get_spec_gloss_img()

The specular-glossiness texture.

---

Color specular_factor = Color(1, 1, 1, 1) 

- void set_specular_factor(value: Color)
- Color get_specular_factor()

The specular RGB color of the material. The alpha channel is unused.
# GLTFState

Inherits: Resource < RefCounted < Object

Inherited By: FBXState

Represents all data of a glTF file.

## Description

Contains all nodes and resources of a glTF file. This is used by GLTFDocument as data storage, which allows GLTFDocument and all GLTFDocumentExtension classes to remain stateless.

GLTFState can be populated by GLTFDocument reading a file or by converting a Godot scene. Then the data can either be used to create a Godot scene or save to a glTF file. The code that converts to/from a Godot scene can be intercepted at arbitrary points by GLTFDocumentExtension classes. This allows for custom data to be stored in the glTF file or for custom data to be converted to/from Godot nodes.

## Tutorials

- Runtime file loading and saving
- glTF asset header schema [https://github.com/KhronosGroup/glTF/blob/main/specification/2.0/schema/asset.schema.json]

## Properties

float | bake_fps | 30.0
String | base_path | ""
Array[PackedByteArray] | buffers | []
String | copyright | ""
bool | create_animations | true
String | filename | ""
PackedByteArray | glb_data | PackedByteArray()
HandleBinaryImageMode | handle_binary_image_mode | 1
bool | import_as_skeleton_bones | false
Dictionary | json | {}
int | major_version | 0
int | minor_version | 0
PackedInt32Array | root_nodes | PackedInt32Array()
String | scene_name | ""
bool | use_named_skin_binds | false

## Methods

void | add_used_extension(extension_name: String, required: bool)
int | append_data_to_buffers(data: PackedByteArray, deduplication: bool)
int | append_gltf_node(gltf_node: GLTFNode, godot_scene_node: Node, parent_node_index: int)
Array[GLTFAccessor] | get_accessors() const
Variant | get_additional_data(extension_name: StringName) const
AnimationPlayer | get_animation_player(anim_player_index: int) const
int | get_animation_players_count(anim_player_index: int) const
Array[GLTFAnimation] | get_animations() const
Array[GLTFBufferView] | get_buffer_views() const
Array[GLTFCamera] | get_cameras() const
int | get_handle_binary_image() const
Array[Texture2D] | get_images() const
Array[GLTFLight] | get_lights() const
Array[Material] | get_materials() const
Array[GLTFMesh] | get_meshes() const
int | get_node_index(scene_node: Node) const
Array[GLTFNode] | get_nodes() const
Node | get_scene_node(gltf_node_index: int) const
Array[GLTFSkeleton] | get_skeletons() const
Array[GLTFSkin] | get_skins() const
Array[GLTFTextureSampler] | get_texture_samplers() const
Array[GLTFTexture] | get_textures() const
Array[String] | get_unique_animation_names() const
Array[String] | get_unique_names() const
void | set_accessors(accessors: Array[GLTFAccessor])
void | set_additional_data(extension_name: StringName, additional_data: Variant)
void | set_animations(animations: Array[GLTFAnimation])
void | set_buffer_views(buffer_views: Array[GLTFBufferView])
void | set_cameras(cameras: Array[GLTFCamera])
void | set_handle_binary_image(method: int)
void | set_images(images: Array[Texture2D])
void | set_lights(lights: Array[GLTFLight])
void | set_materials(materials: Array[Material])
void | set_meshes(meshes: Array[GLTFMesh])
void | set_nodes(nodes: Array[GLTFNode])
void | set_skeletons(skeletons: Array[GLTFSkeleton])
void | set_skins(skins: Array[GLTFSkin])
void | set_texture_samplers(texture_samplers: Array[GLTFTextureSampler])
void | set_textures(textures: Array[GLTFTexture])
void | set_unique_animation_names(unique_animation_names: Array[String])
void | set_unique_names(unique_names: Array[String])

---

## Enumerations

enum HandleBinaryImageMode
HandleBinaryImageMode HANDLE_BINARY_IMAGE_MODE_DISCARD_TEXTURES = 0

When importing a glTF file with embedded binary images, discards all images and uses untextured materials in their place. Images stored as separate files in the res:// folder are not affected by this; those will be used as Godot imported them.

HandleBinaryImageMode HANDLE_BINARY_IMAGE_MODE_EXTRACT_TEXTURES = 1

When importing a glTF file with embedded binary images, extracts them and saves them to their own files. This allows the image to be imported by Godot's image importer, which can then have their import options customized by the user, including optionally compressing the image to VRAM texture formats.

This will save the images's bytes exactly as-is, without recompression. For image formats supplied by glTF extensions, the file will have a filename ending with the file extension supplied by GLTFDocumentExtension._get_image_file_extension() of the extension class.

Note: This option is editor-only. At runtime, this acts the same as HANDLE_BINARY_IMAGE_MODE_EMBED_AS_UNCOMPRESSED.

HandleBinaryImageMode HANDLE_BINARY_IMAGE_MODE_EMBED_AS_BASISU = 2

When importing a glTF file with embedded binary images, embeds textures VRAM compressed with Basis Universal into the generated scene. Images stored as separate files in the res:// folder are not affected by this; those will be used as Godot imported them.

HandleBinaryImageMode HANDLE_BINARY_IMAGE_MODE_EMBED_AS_UNCOMPRESSED = 3

When importing a glTF file with embedded binary images, embeds textures compressed losslessly into the generated scene. Images stored as separate files in the res:// folder are not affected by this; those will be used as Godot imported them.

---

## Constants

HANDLE_BINARY_DISCARD_TEXTURES = 0 

Deprecated: Use HANDLE_BINARY_IMAGE_MODE_DISCARD_TEXTURES instead.

Discards all embedded textures and uses untextured materials.

HANDLE_BINARY_EXTRACT_TEXTURES = 1 

Deprecated: Use HANDLE_BINARY_IMAGE_MODE_EXTRACT_TEXTURES instead.

Extracts embedded textures to be reimported and compressed. Editor only. Acts as uncompressed at runtime.

HANDLE_BINARY_EMBED_AS_BASISU = 2 

Deprecated: Use HANDLE_BINARY_IMAGE_MODE_EMBED_AS_BASISU instead.

Embeds textures VRAM compressed with Basis Universal into the generated scene.

HANDLE_BINARY_EMBED_AS_UNCOMPRESSED = 3 

Deprecated: Use HANDLE_BINARY_IMAGE_MODE_EMBED_AS_UNCOMPRESSED instead.

Embeds textures compressed losslessly into the generated scene, matching old behavior.

---

## Property Descriptions

float bake_fps = 30.0 

- void set_bake_fps(value: float)
- float get_bake_fps()

The baking fps of the animation for either import or export.

---

String base_path = "" 

- void set_base_path(value: String)
- String get_base_path()

The folder path associated with this glTF data. This is used to find other files the glTF file references, like images or binary buffers. This will be set during import when appending from a file, and will be set during export when writing to a file.

---

Array[PackedByteArray] buffers = [] 

- void set_buffers(value: Array[PackedByteArray])
- Array[PackedByteArray] get_buffers()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String copyright = "" 

- void set_copyright(value: String)
- String get_copyright()

The copyright string in the asset header of the glTF file. This is set during import if present and export if non-empty. See the glTF asset header documentation for more information.

---

bool create_animations = true 

- void set_create_animations(value: bool)
- bool get_create_animations()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String filename = "" 

- void set_filename(value: String)
- String get_filename()

The file name associated with this glTF data. If it ends with .gltf, this is text-based glTF, otherwise this is binary GLB. This will be set during import when appending from a file, and will be set during export when writing to a file. If writing to a buffer, this will be an empty string.

---

PackedByteArray glb_data = PackedByteArray() 

- void set_glb_data(value: PackedByteArray)
- PackedByteArray get_glb_data()

The binary buffer attached to a .glb file.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

HandleBinaryImageMode handle_binary_image_mode = 1 

- void set_handle_binary_image_mode(value: HandleBinaryImageMode)
- HandleBinaryImageMode get_handle_binary_image_mode()

When importing a glTF file with unimported raw binary images embedded inside of binary blob buffers, in data URIs, or separate files not imported by Godot, this controls how the images are handled. Images can be discarded, saved as separate files, or embedded in the scene lossily or losslessly. See HandleBinaryImageMode for options.

This property does nothing for image files in the res:// folder imported by Godot, as those are handled by Godot's image importer directly, and then the Godot scene generated from the glTF file will use the images as Godot imported them.

---

bool import_as_skeleton_bones = false 

- void set_import_as_skeleton_bones(value: bool)
- bool get_import_as_skeleton_bones()

If true, forces all GLTFNodes in the document to be bones of a single Skeleton3D Godot node.

---

Dictionary json = {} 

- void set_json(value: Dictionary)
- Dictionary get_json()

The original raw JSON document corresponding to this GLTFState.

---

int major_version = 0 

- void set_major_version(value: int)
- int get_major_version()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int minor_version = 0 

- void set_minor_version(value: int)
- int get_minor_version()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedInt32Array root_nodes = PackedInt32Array() 

- void set_root_nodes(value: PackedInt32Array)
- PackedInt32Array get_root_nodes()

The root nodes of the glTF file. Typically, a glTF file will only have one scene, and therefore one root node. However, a glTF file may have multiple scenes and therefore multiple root nodes, which will be generated as siblings of each other and as children of the root node of the generated Godot scene.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

String scene_name = "" 

- void set_scene_name(value: String)
- String get_scene_name()

The name of the scene. When importing, if not specified, this will be the file name. When exporting, if specified, the scene name will be saved to the glTF file.

---

bool use_named_skin_binds = false 

- void set_use_named_skin_binds(value: bool)
- bool get_use_named_skin_binds()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

void add_used_extension(extension_name: String, required: bool) 

Appends an extension to the list of extensions used by this glTF file during serialization. If required is true, the extension will also be added to the list of required extensions. Do not run this in GLTFDocumentExtension._export_post(), as that stage is too late to add extensions. The final list is sorted alphabetically.

---

int append_data_to_buffers(data: PackedByteArray, deduplication: bool) 

Appends the given byte array data to the buffers and creates a GLTFBufferView for it. The index of the destination GLTFBufferView is returned. If deduplication is true, the buffers are first searched for duplicate data, otherwise new bytes are always appended.

---

int append_gltf_node(gltf_node: GLTFNode, godot_scene_node: Node, parent_node_index: int) 

Appends the given GLTFNode to the state, and returns its new index. This can be used to export one Godot node as multiple glTF nodes, or inject new glTF nodes at import time. On import, this must be called before GLTFDocumentExtension._generate_scene_node() finishes for the parent node. On export, this must be called before GLTFDocumentExtension._export_node() runs for the parent node.

The godot_scene_node parameter is the Godot scene node that corresponds to this glTF node. This is highly recommended to be set to a valid node, but may be null if there is no corresponding Godot scene node. One Godot scene node may be used for multiple glTF nodes, so if exporting multiple glTF nodes for one Godot scene node, use the same Godot scene node for each.

The parent_node_index parameter is the index of the parent GLTFNode in the state. If -1, the node will be a root node, otherwise the new node will be added to the parent's list of children. The index will also be written to the GLTFNode.parent property of the new node.

---

Array[GLTFAccessor] get_accessors() const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant get_additional_data(extension_name: StringName) const 

Gets additional arbitrary data in this GLTFState instance. This can be used to keep per-file state data in GLTFDocumentExtension classes, which is important because they are stateless.

The argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the return value can be anything you set. If nothing was set, the return value is null.

---

AnimationPlayer get_animation_player(anim_player_index: int) const 

Returns the AnimationPlayer node with the given index. These nodes are only used during the export process when converting Godot AnimationPlayer nodes to glTF animations.

---

int get_animation_players_count(anim_player_index: int) const 

Returns the number of AnimationPlayer nodes in this GLTFState. These nodes are only used during the export process when converting Godot AnimationPlayer nodes to glTF animations.

---

Array[GLTFAnimation] get_animations() const 

Returns an array of all GLTFAnimations in the glTF file. When importing, these will be generated as animations in an AnimationPlayer node. When exporting, these will be generated from Godot AnimationPlayer nodes.

---

Array[GLTFBufferView] get_buffer_views() const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[GLTFCamera] get_cameras() const 

Returns an array of all GLTFCameras in the glTF file. These are the cameras that the GLTFNode.camera index refers to.

---

int get_handle_binary_image() const 

Deprecated: Use handle_binary_image_mode instead.

Deprecated untyped alias for handle_binary_image_mode. When importing a glTF file with unimported raw binary images embedded inside of binary blob buffers, in data URIs, or separate files not imported by Godot, this controls how the images are handled.

---

Array[Texture2D] get_images() const 

Gets the images of the glTF file as an array of Texture2Ds. These are the images that the GLTFTexture.src_image index refers to.

---

Array[GLTFLight] get_lights() const 

Returns an array of all GLTFLights in the glTF file. These are the lights that the GLTFNode.light index refers to.

---

Array[Material] get_materials() const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[GLTFMesh] get_meshes() const 

Returns an array of all GLTFMeshes in the glTF file. These are the meshes that the GLTFNode.mesh index refers to.

---

int get_node_index(scene_node: Node) const 

Returns the index of the GLTFNode corresponding to this Godot scene node. This is the inverse of get_scene_node(). Useful during the export process.

Note: Not every Godot scene node will have a corresponding GLTFNode, and not every GLTFNode will have a scene node generated. If there is no GLTFNode index for this scene node, -1 is returned.

---

Array[GLTFNode] get_nodes() const 

Returns an array of all GLTFNodes in the glTF file. These are the nodes that GLTFNode.children and root_nodes refer to. This includes nodes that may not be generated in the Godot scene, or nodes that may generate multiple Godot scene nodes.

---

Node get_scene_node(gltf_node_index: int) const 

Returns the Godot scene node that corresponds to the same index as the GLTFNode it was generated from. This is the inverse of get_node_index(). Useful during the import process.

Note: Not every GLTFNode will have a scene node generated, and not every generated scene node will have a corresponding GLTFNode. If there is no scene node for this GLTFNode index, null is returned.

---

Array[GLTFSkeleton] get_skeletons() const 

Returns an array of all GLTFSkeletons in the glTF file. These are the skeletons that the GLTFNode.skeleton index refers to.

---

Array[GLTFSkin] get_skins() const 

Returns an array of all GLTFSkins in the glTF file. These are the skins that the GLTFNode.skin index refers to.

---

Array[GLTFTextureSampler] get_texture_samplers() const 

Retrieves the array of texture samplers that are used by the textures contained in the glTF.

---

Array[GLTFTexture] get_textures() const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[String] get_unique_animation_names() const 

Returns an array of unique animation names. This is only used during the import process.

---

Array[String] get_unique_names() const 

Returns an array of unique node names. This is used in both the import process and export process.

---

void set_accessors(accessors: Array[GLTFAccessor]) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_additional_data(extension_name: StringName, additional_data: Variant) 

Sets additional arbitrary data in this GLTFState instance. This can be used to keep per-file state data in GLTFDocumentExtension classes, which is important because they are stateless.

The first argument should be the GLTFDocumentExtension name (does not have to match the extension name in the glTF file), and the second argument can be anything you want.

---

void set_animations(animations: Array[GLTFAnimation]) 

Sets the GLTFAnimations in the state. When importing, these will be generated as animations in an AnimationPlayer node. When exporting, these will be generated from Godot AnimationPlayer nodes.

---

void set_buffer_views(buffer_views: Array[GLTFBufferView]) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_cameras(cameras: Array[GLTFCamera]) 

Sets the GLTFCameras in the state. These are the cameras that the GLTFNode.camera index refers to.

---

void set_handle_binary_image(method: int) 

Deprecated: Use handle_binary_image_mode instead.

Deprecated untyped alias for handle_binary_image_mode. When importing a glTF file with unimported raw binary images embedded inside of binary blob buffers, in data URIs, or separate files not imported by Godot, this controls how the images are handled.

---

void set_images(images: Array[Texture2D]) 

Sets the images in the state stored as an array of Texture2Ds. This can be used during export. These are the images that the GLTFTexture.src_image index refers to.

---

void set_lights(lights: Array[GLTFLight]) 

Sets the GLTFLights in the state. These are the lights that the GLTFNode.light index refers to.

---

void set_materials(materials: Array[Material]) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_meshes(meshes: Array[GLTFMesh]) 

Sets the GLTFMeshes in the state. These are the meshes that the GLTFNode.mesh index refers to.

---

void set_nodes(nodes: Array[GLTFNode]) 

Sets the GLTFNodes in the state. These are the nodes that GLTFNode.children and root_nodes refer to. Some of the nodes set here may not be generated in the Godot scene, or may generate multiple Godot scene nodes.

---

void set_skeletons(skeletons: Array[GLTFSkeleton]) 

Sets the GLTFSkeletons in the state. These are the skeletons that the GLTFNode.skeleton index refers to.

---

void set_skins(skins: Array[GLTFSkin]) 

Sets the GLTFSkins in the state. These are the skins that the GLTFNode.skin index refers to.

---

void set_texture_samplers(texture_samplers: Array[GLTFTextureSampler]) 

Sets the array of texture samplers that are used by the textures contained in the glTF.

---

void set_textures(textures: Array[GLTFTexture]) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_unique_animation_names(unique_animation_names: Array[String]) 

Sets the unique animation names in the state. This is only used during the import process.

---

void set_unique_names(unique_names: Array[String]) 

Sets the unique node names in the state. This is used in both the import process and export process.
# GLTFTexture

Inherits: Resource < RefCounted < Object

GLTFTexture represents a texture in a glTF file.

## Tutorials

- Runtime file loading and saving

## Properties

int | sampler | -1
int | src_image | -1

---

## Property Descriptions

int sampler = -1 

- void set_sampler(value: int)
- int get_sampler()

ID of the texture sampler to use when sampling the image. If -1, then the default texture sampler is used (linear filtering, and repeat wrapping in both axes).

---

int src_image = -1 

- void set_src_image(value: int)
- int get_src_image()

The index of the image associated with this texture, see GLTFState.get_images(). If -1, then this texture does not have an image assigned.
# GLTFTextureSampler

Inherits: Resource < RefCounted < Object

Represents a glTF texture sampler

## Description

Represents a texture sampler as defined by the base glTF spec. Texture samplers in glTF specify how to sample data from the texture's base image, when rendering the texture on an object.

## Tutorials

- Runtime file loading and saving

## Properties

int | mag_filter | 9729
int | min_filter | 9987
int | wrap_s | 10497
int | wrap_t | 10497

---

## Property Descriptions

int mag_filter = 9729 

- void set_mag_filter(value: int)
- int get_mag_filter()

Texture's magnification filter, used when texture appears larger on screen than the source image.

---

int min_filter = 9987 

- void set_min_filter(value: int)
- int get_min_filter()

Texture's minification filter, used when the texture appears smaller on screen than the source image.

---

int wrap_s = 10497 

- void set_wrap_s(value: int)
- int get_wrap_s()

Wrapping mode to use for S-axis (horizontal) texture coordinates.

---

int wrap_t = 10497 

- void set_wrap_t(value: int)
- int get_wrap_t()

Wrapping mode to use for T-axis (vertical) texture coordinates.
# Gradient

Inherits: Resource < RefCounted < Object

A color transition.

## Description

This resource describes a color transition by defining a set of colored points and how to interpolate between them.

See also Curve which supports more complex easing methods, but does not support colors.

## Properties

PackedColorArray | colors | PackedColorArray(0, 0, 0, 1, 1, 1, 1, 1)
ColorSpace | interpolation_color_space | 0
InterpolationMode | interpolation_mode | 0
PackedFloat32Array | offsets | PackedFloat32Array(0, 1)

## Methods

void | add_point(offset: float, color: Color)
Color | get_color(point: int)
float | get_offset(point: int)
int | get_point_count() const
void | remove_point(point: int)
void | reverse()
Color | sample(offset: float)
void | set_color(point: int, color: Color)
void | set_offset(point: int, offset: float)

---

## Enumerations

enum InterpolationMode
InterpolationMode GRADIENT_INTERPOLATE_LINEAR = 0

Linear interpolation.

InterpolationMode GRADIENT_INTERPOLATE_CONSTANT = 1

Constant interpolation, color changes abruptly at each point and stays uniform between. This might cause visible aliasing when used for a gradient texture in some cases.

InterpolationMode GRADIENT_INTERPOLATE_CUBIC = 2

Cubic interpolation.

---

enum ColorSpace
ColorSpace GRADIENT_COLOR_SPACE_SRGB = 0

sRGB color space.

ColorSpace GRADIENT_COLOR_SPACE_LINEAR_SRGB = 1

Linear sRGB color space.

ColorSpace GRADIENT_COLOR_SPACE_OKLAB = 2

Oklab [https://bottosson.github.io/posts/oklab/] color space. This color space provides a smooth and uniform-looking transition between colors.

---

## Property Descriptions

PackedColorArray colors = PackedColorArray(0, 0, 0, 1, 1, 1, 1, 1) 

- void set_colors(value: PackedColorArray)
- PackedColorArray get_colors()

Gradient's colors as a PackedColorArray.

Note: Setting this property updates all colors at once. To update any color individually use set_color().

Note: The returned array is copied and any changes to it will not update the original property value. See PackedColorArray for more details.

---

ColorSpace interpolation_color_space = 0 

- void set_interpolation_color_space(value: ColorSpace)
- ColorSpace get_interpolation_color_space()

The color space used to interpolate between points of the gradient. It does not affect the returned colors, which will always use nonlinear sRGB encoding.

Note: This setting has no effect when interpolation_mode is set to GRADIENT_INTERPOLATE_CONSTANT.

---

InterpolationMode interpolation_mode = 0 

- void set_interpolation_mode(value: InterpolationMode)
- InterpolationMode get_interpolation_mode()

The algorithm used to interpolate between points of the gradient.

---

PackedFloat32Array offsets = PackedFloat32Array(0, 1) 

- void set_offsets(value: PackedFloat32Array)
- PackedFloat32Array get_offsets()

Gradient's offsets as a PackedFloat32Array.

Note: Setting this property updates all offsets at once. To update any offset individually use set_offset().

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat32Array for more details.

---

## Method Descriptions

void add_point(offset: float, color: Color) 

Adds the specified color to the gradient, with the specified offset.

---

Color get_color(point: int) 

Returns the color of the gradient color at index point.

---

float get_offset(point: int) 

Returns the offset of the gradient color at index point.

---

int get_point_count() const 

Returns the number of colors in the gradient.

---

void remove_point(point: int) 

Removes the color at index point.

---

void reverse() 

Reverses/mirrors the gradient.

Note: This method mirrors all points around the middle of the gradient, which may produce unexpected results when interpolation_mode is set to GRADIENT_INTERPOLATE_CONSTANT.

---

Color sample(offset: float) 

Returns the interpolated color specified by offset. offset should be between 0.0 and 1.0 (inclusive). Using a value lower than 0.0 will return the same color as 0.0, and using a value higher than 1.0 will return the same color as 1.0. If your input value is not within this range, consider using @GlobalScope.remap() on the input value with output values set to 0.0 and 1.0.

---

void set_color(point: int, color: Color) 

Sets the color of the gradient color at index point.

---

void set_offset(point: int, offset: float) 

Sets the offset for the gradient color at index point.
# GradientTexture1D

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A 1D texture that uses colors obtained from a Gradient.

## Description

A 1D texture that obtains colors from a Gradient to fill the texture data. The texture is filled by sampling the gradient for each pixel. Therefore, the texture does not necessarily represent an exact copy of the gradient, as it may miss some colors if there are not enough pixels. See also GradientTexture2D, CurveTexture and CurveXYZTexture.

## Properties

Gradient | gradient |
bool | resource_local_to_scene | false (overrides Resource)
bool | use_hdr | false
int | width | 256

---

## Property Descriptions

Gradient gradient 

- void set_gradient(value: Gradient)
- Gradient get_gradient()

The Gradient used to fill the texture.

---

bool use_hdr = false 

- void set_use_hdr(value: bool)
- bool is_using_hdr()

If true, the generated texture will support high dynamic range (Image.FORMAT_RGBAF format). This allows for glow effects to work if Environment.glow_enabled is true. If false, the generated texture will use low dynamic range; overbright colors will be clamped (Image.FORMAT_RGBA8 format).

---

int width = 256 

- void set_width(value: int)
- int get_width()

The number of color samples that will be obtained from the Gradient.
# GradientTexture2D

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A 2D texture that creates a pattern with colors obtained from a Gradient.

## Description

A 2D texture that obtains colors from a Gradient to fill the texture data. This texture is able to transform a color transition into different patterns such as a linear or a radial gradient. The texture is filled by interpolating colors starting from fill_from to fill_to offsets by default, but the gradient fill can be repeated to cover the entire texture.

The gradient is sampled individually for each pixel so it does not necessarily represent an exact copy of the gradient (see width and height). See also GradientTexture1D, CurveTexture and CurveXYZTexture.

## Properties

Fill | fill | 0
Vector2 | fill_from | Vector2(0, 0)
Vector2 | fill_to | Vector2(1, 0)
Gradient | gradient |
int | height | 64
Repeat | repeat | 0
bool | resource_local_to_scene | false (overrides Resource)
bool | use_hdr | false
int | width | 64

---

## Enumerations

enum Fill
Fill FILL_LINEAR = 0

The colors are linearly interpolated in a straight line.

Fill FILL_RADIAL = 1

The colors are linearly interpolated in a circular pattern.

Fill FILL_SQUARE = 2

The colors are linearly interpolated in a square pattern.

Fill FILL_CONIC = 3

The colors are linearly interpolated in a cone pattern.

---

enum Repeat
Repeat REPEAT_NONE = 0

The gradient fill is restricted to the range defined by fill_from to fill_to offsets.

Repeat REPEAT = 1

The texture is filled starting from fill_from to fill_to offsets, repeating the same pattern in both directions.

Repeat REPEAT_MIRROR = 2

The texture is filled starting from fill_from to fill_to offsets, mirroring the pattern in both directions.

---

## Property Descriptions

Fill fill = 0 

- void set_fill(value: Fill)
- Fill get_fill()

The gradient's fill type.

---

Vector2 fill_from = Vector2(0, 0) 

- void set_fill_from(value: Vector2)
- Vector2 get_fill_from()

The initial offset used to fill the texture specified in UV coordinates.

---

Vector2 fill_to = Vector2(1, 0) 

- void set_fill_to(value: Vector2)
- Vector2 get_fill_to()

The final offset used to fill the texture specified in UV coordinates.

---

Gradient gradient 

- void set_gradient(value: Gradient)
- Gradient get_gradient()

The Gradient used to fill the texture.

---

int height = 64 

- void set_height(value: int)
- int get_height()

The number of vertical color samples that will be obtained from the Gradient, which also represents the texture's height.

---

Repeat repeat = 0 

- void set_repeat(value: Repeat)
- Repeat get_repeat()

The gradient's repeat type.

---

bool use_hdr = false 

- void set_use_hdr(value: bool)
- bool is_using_hdr()

If true, the generated texture will support high dynamic range (Image.FORMAT_RGBAF format). This allows for glow effects to work if Environment.glow_enabled is true. If false, the generated texture will use low dynamic range; overbright colors will be clamped (Image.FORMAT_RGBA8 format).

---

int width = 64 

- void set_width(value: int)
- int get_width()

The number of horizontal color samples that will be obtained from the Gradient, which also represents the texture's width.
# HeightMapShape3D

Inherits: Shape3D < Resource < RefCounted < Object

A 3D heightmap shape used for physics collision.

## Description

A 3D heightmap shape, intended for use in physics to provide a shape for a CollisionShape3D. This type is most commonly used for terrain with vertices placed in a fixed-width grid.

The heightmap is represented as a 2D grid of height values, which represent the position of grid points on the Y axis. Grid points are spaced 1 unit apart on the X and Z axes, and the grid is centered on the origin of the CollisionShape3D node. Internally, each grid square is divided into two triangles.

Due to the nature of the heightmap, it cannot be used to model overhangs or caves, which would require multiple vertices at the same vertical location. Holes can be punched through the collision by assigning @GDScript.NAN to the height of the desired vertices (this is supported in both GodotPhysics3D and Jolt Physics). You could then insert meshes with their own separate collision to provide overhangs, caves, and so on.

Performance: HeightMapShape3D is faster to check collisions against than ConcavePolygonShape3D, but it is significantly slower than primitive shapes like BoxShape3D.

A heightmap collision shape can also be built by using an Image reference:

```
var heightmap_texture = ResourceLoader.load("res://heightmap_image.exr")
var heightmap_image = heightmap_texture.get_image()
heightmap_image.convert(Image.FORMAT_RF)
var height_min = 0.0
var height_max = 10.0
update_map_data_from_image(heightmap_image, height_min, height_max)
```

Note: If you need to use a spacing different than 1 unit, you can adjust the Node3D.scale of the shape. However, keep in mind that GodotPhysics3D does not support non-uniform scaling: you'll need to scale the Y axis by the same amount as the X and Z axes, which means the values in map_data will need to be pre-scaled by the inverse of that scale. Also note that GodotPhysics3D does not support scaling at all for dynamic bodies (that is, non-frozen RigidBody3D nodes); to use a scaled HeightMapShape3D with those, you will need to use Jolt Physics.

## Properties

PackedFloat32Array | map_data | PackedFloat32Array(0, 0, 0, 0)
int | map_depth | 2
int | map_width | 2

## Methods

float | get_max_height() const
float | get_min_height() const
void | update_map_data_from_image(image: Image, height_min: float, height_max: float)

---

## Property Descriptions

PackedFloat32Array map_data = PackedFloat32Array(0, 0, 0, 0) 

- void set_map_data(value: PackedFloat32Array)
- PackedFloat32Array get_map_data()

Heightmap data. The array's size must be equal to map_width multiplied by map_depth.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat32Array for more details.

---

int map_depth = 2 

- void set_map_depth(value: int)
- int get_map_depth()

Number of vertices in the depth of the heightmap. Changing this will resize the map_data.

---

int map_width = 2 

- void set_map_width(value: int)
- int get_map_width()

Number of vertices in the width of the heightmap. Changing this will resize the map_data.

---

## Method Descriptions

float get_max_height() const 

Returns the largest height value found in map_data. Recalculates only when map_data changes.

---

float get_min_height() const 

Returns the smallest height value found in map_data. Recalculates only when map_data changes.

---

void update_map_data_from_image(image: Image, height_min: float, height_max: float) 

Updates map_data with data read from an Image reference. Automatically resizes heightmap map_width and map_depth to fit the full image width and height.

The image needs to be in either Image.FORMAT_RF (32 bit), Image.FORMAT_RH (16 bit), or Image.FORMAT_R8 (8 bit).

Each image pixel is read in as a float on the range from 0.0 (black pixel) to 1.0 (white pixel). This range value gets remapped to height_min and height_max to form the final height value.

Note: Using a heightmap with 16-bit or 32-bit data, stored in EXR or HDR format is recommended. Using 8-bit height data, or a format like PNG that Godot imports as 8-bit, will result in a terraced terrain.
# Image

Inherits: Resource < RefCounted < Object

Image datatype.

## Description

Native image datatype. Contains image data which can be converted to an ImageTexture and provides commonly used image processing methods. The maximum width and height for an Image are MAX_WIDTH and MAX_HEIGHT.

An Image cannot be assigned to a texture property of an object directly (such as Sprite2D.texture), and has to be converted manually to an ImageTexture first.

Note: Methods that modify the image data cannot be used on VRAM-compressed images. Use decompress() to convert the image to an uncompressed format first.

Note: The maximum image size is 16384×16384 pixels due to graphics hardware limitations. Larger images may fail to import.

## Tutorials

- Importing images
- Runtime file loading and saving

## Properties

Dictionary | data | { "data": PackedByteArray(), "format": "Lum8", "height": 0, "mipmaps": false, "width": 0 }

## Methods

void | adjust_bcs(brightness: float, contrast: float, saturation: float)
void | blend_rect(src: Image, src_rect: Rect2i, dst: Vector2i)
void | blend_rect_mask(src: Image, mask: Image, src_rect: Rect2i, dst: Vector2i)
void | blit_rect(src: Image, src_rect: Rect2i, dst: Vector2i)
void | blit_rect_mask(src: Image, mask: Image, src_rect: Rect2i, dst: Vector2i)
void | bump_map_to_normal_map(bump_scale: float = 1.0)
void | clear_mipmaps()
Error | compress(mode: CompressMode, source: CompressSource = 0, astc_format: ASTCFormat = 0)
Error | compress_from_channels(mode: CompressMode, channels: UsedChannels, astc_format: ASTCFormat = 0)
Dictionary | compute_image_metrics(compared_image: Image, use_luma: bool)
void | convert(format: Format)
void | copy_from(src: Image)
Image | create(width: int, height: int, use_mipmaps: bool, format: Format) static
Image | create_empty(width: int, height: int, use_mipmaps: bool, format: Format) static
Image | create_from_data(width: int, height: int, use_mipmaps: bool, format: Format, data: PackedByteArray) static
void | crop(width: int, height: int)
Error | decompress()
AlphaMode | detect_alpha() const
UsedChannels | detect_used_channels(source: CompressSource = 0) const
void | fill(color: Color)
void | fill_rect(rect: Rect2i, color: Color)
void | fix_alpha_edges()
void | flip_x()
void | flip_y()
Error | generate_mipmaps(renormalize: bool = false)
PackedByteArray | get_data() const
int | get_data_size() const
Format | get_format() const
int | get_height() const
int | get_mipmap_count() const
int | get_mipmap_offset(mipmap: int) const
Color | get_pixel(x: int, y: int) const
Color | get_pixelv(point: Vector2i) const
Image | get_region(region: Rect2i) const
Vector2i | get_size() const
Rect2i | get_used_rect() const
int | get_width() const
bool | has_mipmaps() const
bool | is_compressed() const
bool | is_empty() const
bool | is_invisible() const
void | linear_to_srgb()
Error | load(path: String)
Error | load_bmp_from_buffer(buffer: PackedByteArray)
Error | load_dds_from_buffer(buffer: PackedByteArray)
Error | load_exr_from_buffer(buffer: PackedByteArray)
Image | load_from_file(path: String) static
Error | load_jpg_from_buffer(buffer: PackedByteArray)
Error | load_ktx_from_buffer(buffer: PackedByteArray)
Error | load_png_from_buffer(buffer: PackedByteArray)
Error | load_svg_from_buffer(buffer: PackedByteArray, scale: float = 1.0)
Error | load_svg_from_string(svg_str: String, scale: float = 1.0)
Error | load_tga_from_buffer(buffer: PackedByteArray)
Error | load_webp_from_buffer(buffer: PackedByteArray)
void | normal_map_to_xy()
void | premultiply_alpha()
void | resize(width: int, height: int, interpolation: Interpolation = 1)
void | resize_to_po2(square: bool = false, interpolation: Interpolation = 1)
Image | rgbe_to_srgb()
void | rotate_90(direction: ClockDirection)
void | rotate_180()
Error | save_dds(path: String) const
PackedByteArray | save_dds_to_buffer() const
Error | save_exr(path: String, grayscale: bool = false, color_image: bool = false, max_linear_value: float = -1.0) const
PackedByteArray | save_exr_to_buffer(grayscale: bool = false, color_image: bool = false, max_linear_value: float = -1.0) const
Error | save_jpg(path: String, quality: float = 0.75) const
PackedByteArray | save_jpg_to_buffer(quality: float = 0.75) const
Error | save_png(path: String) const
PackedByteArray | save_png_to_buffer() const
Error | save_webp(path: String, lossy: bool = false, quality: float = 0.75) const
PackedByteArray | save_webp_to_buffer(lossy: bool = false, quality: float = 0.75) const
void | set_data(width: int, height: int, use_mipmaps: bool, format: Format, data: PackedByteArray)
void | set_pixel(x: int, y: int, color: Color)
void | set_pixelv(point: Vector2i, color: Color)
void | shrink_x2()
void | srgb_to_linear()

---

## Enumerations

enum Format
Format FORMAT_L8 = 0

Texture format with a single 8-bit depth representing luminance.

Format FORMAT_LA8 = 1

OpenGL texture format with two values, luminance and alpha each stored with 8 bits.

Format FORMAT_R8 = 2

OpenGL texture format RED with a single component and a bitdepth of 8.

Format FORMAT_RG8 = 3

OpenGL texture format RG with two components and a bitdepth of 8 for each.

Format FORMAT_RGB8 = 4

OpenGL texture format RGB with three components, each with a bitdepth of 8.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_RGBA8 = 5

OpenGL texture format RGBA with four components, each with a bitdepth of 8.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_RGBA4444 = 6

OpenGL texture format RGBA with four components, each with a bitdepth of 4.

Format FORMAT_RGB565 = 7

OpenGL texture format RGB with three components. Red and blue have a bitdepth of 5, and green has a bitdepth of 6.

Format FORMAT_RF = 8

OpenGL texture format GL_R32F where there's one component, a 32-bit floating-point value.

Format FORMAT_RGF = 9

OpenGL texture format GL_RG32F where there are two components, each a 32-bit floating-point values.

Format FORMAT_RGBF = 10

OpenGL texture format GL_RGB32F where there are three components, each a 32-bit floating-point values.

Format FORMAT_RGBAF = 11

OpenGL texture format GL_RGBA32F where there are four components, each a 32-bit floating-point values.

Format FORMAT_RH = 12

OpenGL texture format GL_R16F where there's one component, a 16-bit "half-precision" floating-point value.

Format FORMAT_RGH = 13

OpenGL texture format GL_RG16F where there are two components, each a 16-bit "half-precision" floating-point value.

Format FORMAT_RGBH = 14

OpenGL texture format GL_RGB16F where there are three components, each a 16-bit "half-precision" floating-point value.

Format FORMAT_RGBAH = 15

OpenGL texture format GL_RGBA16F where there are four components, each a 16-bit "half-precision" floating-point value.

Format FORMAT_RGBE9995 = 16

A special OpenGL texture format where the three color components have 9 bits of precision and all three share a single 5-bit exponent.

Format FORMAT_DXT1 = 17

The S3TC [https://en.wikipedia.org/wiki/S3_Texture_Compression] texture format that uses Block Compression 1, and is the smallest variation of S3TC, only providing 1 bit of alpha and color data being premultiplied with alpha.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_DXT3 = 18

The S3TC [https://en.wikipedia.org/wiki/S3_Texture_Compression] texture format that uses Block Compression 2, and color data is interpreted as not having been premultiplied by alpha. Well suited for images with sharp alpha transitions between translucent and opaque areas.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_DXT5 = 19

The S3TC [https://en.wikipedia.org/wiki/S3_Texture_Compression] texture format also known as Block Compression 3 or BC3 that contains 64 bits of alpha channel data followed by 64 bits of DXT1-encoded color data. Color data is not premultiplied by alpha, same as DXT3. DXT5 generally produces superior results for transparent gradients compared to DXT3.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_RGTC_R = 20

Texture format that uses Red Green Texture Compression [https://www.khronos.org/opengl/wiki/Red_Green_Texture_Compression], normalizing the red channel data using the same compression algorithm that DXT5 uses for the alpha channel.

Format FORMAT_RGTC_RG = 21

Texture format that uses Red Green Texture Compression [https://www.khronos.org/opengl/wiki/Red_Green_Texture_Compression], normalizing the red and green channel data using the same compression algorithm that DXT5 uses for the alpha channel.

Format FORMAT_BPTC_RGBA = 22

Texture format that uses BPTC [https://www.khronos.org/opengl/wiki/BPTC_Texture_Compression] compression with unsigned normalized RGBA components.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_BPTC_RGBF = 23

Texture format that uses BPTC [https://www.khronos.org/opengl/wiki/BPTC_Texture_Compression] compression with signed floating-point RGB components.

Format FORMAT_BPTC_RGBFU = 24

Texture format that uses BPTC [https://www.khronos.org/opengl/wiki/BPTC_Texture_Compression] compression with unsigned floating-point RGB components.

Format FORMAT_ETC = 25

Ericsson Texture Compression format 1 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC1], also referred to as "ETC1", and is part of the OpenGL ES graphics standard. This format cannot store an alpha channel.

Format FORMAT_ETC2_R11 = 26

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (R11_EAC variant), which provides one channel of unsigned data.

Format FORMAT_ETC2_R11S = 27

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (SIGNED_R11_EAC variant), which provides one channel of signed data.

Format FORMAT_ETC2_RG11 = 28

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (RG11_EAC variant), which provides two channels of unsigned data.

Format FORMAT_ETC2_RG11S = 29

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (SIGNED_RG11_EAC variant), which provides two channels of signed data.

Format FORMAT_ETC2_RGB8 = 30

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (RGB8 variant), which is a follow-up of ETC1 and compresses RGB888 data.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_ETC2_RGBA8 = 31

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (RGBA8variant), which compresses RGBA8888 data with full alpha support.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_ETC2_RGB8A1 = 32

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (RGB8_PUNCHTHROUGH_ALPHA1 variant), which compresses RGBA data to make alpha either fully transparent or fully opaque.

Note: When creating an ImageTexture, a nonlinear sRGB to linear encoding conversion is performed.

Format FORMAT_ETC2_RA_AS_RG = 33

Ericsson Texture Compression format 2 [https://en.wikipedia.org/wiki/Ericsson_Texture_Compression#ETC2_and_EAC] (RGBA8 variant), which compresses RA data and interprets it as two channels (red and green). See also FORMAT_ETC2_RGBA8.

Format FORMAT_DXT5_RA_AS_RG = 34

The S3TC [https://en.wikipedia.org/wiki/S3_Texture_Compression] texture format also known as Block Compression 3 or BC3, which compresses RA data and interprets it as two channels (red and green). See also FORMAT_DXT5.

Format FORMAT_ASTC_4x4 = 35

Adaptive Scalable Texture Compression [https://en.wikipedia.org/wiki/Adaptive_scalable_texture_compression]. This implements the 4×4 (high quality) mode.

Format FORMAT_ASTC_4x4_HDR = 36

Same format as FORMAT_ASTC_4x4, but with the hint to let the GPU know it is used for HDR.

Format FORMAT_ASTC_8x8 = 37

Adaptive Scalable Texture Compression [https://en.wikipedia.org/wiki/Adaptive_scalable_texture_compression]. This implements the 8×8 (low quality) mode.

Format FORMAT_ASTC_8x8_HDR = 38

Same format as FORMAT_ASTC_8x8, but with the hint to let the GPU know it is used for HDR.

Format FORMAT_R16 = 39

OpenGL texture format GL_R16 where there's one component, a 16-bit unsigned normalized integer value. Since the value is normalized, each component is clamped between 0.0 and 1.0 (inclusive).

Note: Due to limited hardware support, it is mainly recommended to be used on desktop or console devices. It may be unsupported on mobile or web, and will consequently be converted to FORMAT_RF.

Format FORMAT_RG16 = 40

OpenGL texture format GL_RG16 where there are two components, each a 16-bit unsigned normalized integer value. Since the value is normalized, each component is clamped between 0.0 and 1.0 (inclusive).

Note: Due to limited hardware support, it is mainly recommended to be used on desktop or console devices. It may be unsupported on mobile or web, and will consequently be converted to FORMAT_RGF.

Format FORMAT_RGB16 = 41

OpenGL texture format GL_RGB16 where there are three components, each a 16-bit unsigned normalized integer value. Since the value is normalized, each component is clamped between 0.0 and 1.0 (inclusive).

Note: Due to limited hardware support, it is mainly recommended to be used on desktop or console devices. It may be unsupported on mobile or web, and will consequently be converted to FORMAT_RGBF.

Format FORMAT_RGBA16 = 42

OpenGL texture format GL_RGBA16 where there are four components, each a 16-bit unsigned normalized integer value. Since the value is normalized, each component is clamped between 0.0 and 1.0 (inclusive).

Note: Due to limited hardware support, it is mainly recommended to be used on desktop or console devices. It may be unsupported on mobile or web, and will consequently be converted to FORMAT_RGBAF.

Format FORMAT_R16I = 43

OpenGL texture format GL_R16UI where there's one component, a 16-bit unsigned integer value. Each component is clamped between 0 and 65535 (inclusive).

Note: When used in a shader, the texture requires usage of usampler samplers. Additionally, it only supports nearest-neighbor filtering under the Compatibility renderer.

Note: When sampling using get_pixel(), returned Colors have to be divided by 65535 to get the correct color value.

Format FORMAT_RG16I = 44

OpenGL texture format GL_RG16UI where there are two components, each a 16-bit unsigned integer value. Each component is clamped between 0 and 65535 (inclusive).

Note: When used in a shader, the texture requires usage of usampler samplers. Additionally, it only supports nearest-neighbor filtering under the Compatibility renderer.

Note: When sampling using get_pixel(), returned Colors have to be divided by 65535 to get the correct color value.

Format FORMAT_RGB16I = 45

OpenGL texture format GL_RGB16UI where there are three components, each a 16-bit unsigned integer value. Each component is clamped between 0 and 65535 (inclusive).

Note: When used in a shader, the texture requires usage of usampler samplers. Additionally, it only supports nearest-neighbor filtering under the Compatibility renderer.

Note: When sampling using get_pixel(), returned Colors have to be divided by 65535 to get the correct color value.

Format FORMAT_RGBA16I = 46

OpenGL texture format GL_RGBA16UI where there are four components, each a 16-bit unsigned integer value. Each component is clamped between 0 and 65535 (inclusive).

Note: When used in a shader, the texture requires usage of usampler samplers. Additionally, it only supports nearest-neighbor filtering under the Compatibility renderer.

Note: When sampling using get_pixel(), returned Colors have to be divided by 65535 to get the correct color value.

Format FORMAT_MAX = 47

Represents the size of the Format enum.

---

enum Interpolation
Interpolation INTERPOLATE_NEAREST = 0

Performs nearest-neighbor interpolation. If the image is resized, it will be pixelated.

Interpolation INTERPOLATE_BILINEAR = 1

Performs bilinear interpolation. If the image is resized, it will be blurry. This mode is faster than INTERPOLATE_CUBIC, but it results in lower quality.

Interpolation INTERPOLATE_CUBIC = 2

Performs cubic interpolation. If the image is resized, it will be blurry. This mode often gives better results compared to INTERPOLATE_BILINEAR, at the cost of being slower.

Interpolation INTERPOLATE_TRILINEAR = 3

Performs bilinear separately on the two most-suited mipmap levels, then linearly interpolates between them.

It's slower than INTERPOLATE_BILINEAR, but produces higher-quality results with far fewer aliasing artifacts.

If the image does not have mipmaps, they will be generated and used internally, but no mipmaps will be generated on the resulting image.

Note: If you intend to scale multiple copies of the original image, it's better to call generate_mipmaps()] on it in advance, to avoid wasting processing power in generating them again and again.

On the other hand, if the image already has mipmaps, they will be used, and a new set will be generated for the resulting image.

Interpolation INTERPOLATE_LANCZOS = 4

Performs Lanczos interpolation. This is the slowest image resizing mode, but it typically gives the best results, especially when downscaling images.

---

enum AlphaMode
AlphaMode ALPHA_NONE = 0

Image is fully opaque. It does not store alpha data.

AlphaMode ALPHA_BIT = 1

Image stores either fully opaque or fully transparent pixels. Also known as punchthrough alpha.

AlphaMode ALPHA_BLEND = 2

Image stores alpha data with values varying between 0.0 and 1.0.

---

enum CompressMode
CompressMode COMPRESS_S3TC = 0

Use S3TC compression.

CompressMode COMPRESS_ETC = 1

Use ETC compression.

CompressMode COMPRESS_ETC2 = 2

Use ETC2 compression.

CompressMode COMPRESS_BPTC = 3

Use BPTC compression.

CompressMode COMPRESS_ASTC = 4

Use ASTC compression.

CompressMode COMPRESS_MAX = 5

Represents the size of the CompressMode enum.

---

enum UsedChannels
UsedChannels USED_CHANNELS_L = 0

The image only uses one channel for luminance (grayscale).

UsedChannels USED_CHANNELS_LA = 1

The image uses two channels for luminance and alpha, respectively.

UsedChannels USED_CHANNELS_R = 2

The image only uses the red channel.

UsedChannels USED_CHANNELS_RG = 3

The image uses two channels for red and green.

UsedChannels USED_CHANNELS_RGB = 4

The image uses three channels for red, green, and blue.

UsedChannels USED_CHANNELS_RGBA = 5

The image uses four channels for red, green, blue, and alpha.

---

enum CompressSource
CompressSource COMPRESS_SOURCE_GENERIC = 0

Source texture (before compression) is a regular texture. Default for all textures.

CompressSource COMPRESS_SOURCE_SRGB = 1

Source texture (before compression) uses nonlinear sRGB encoding.

CompressSource COMPRESS_SOURCE_NORMAL = 2

Source texture (before compression) is a normal texture (e.g. it can be compressed into two channels).

---

enum ASTCFormat
ASTCFormat ASTC_FORMAT_4x4 = 0

Hint to indicate that the high quality 4×4 ASTC compression format should be used.

ASTCFormat ASTC_FORMAT_8x8 = 1

Hint to indicate that the low quality 8×8 ASTC compression format should be used.

---

## Constants

MAX_WIDTH = 16777216 

The maximal width allowed for Image resources.

MAX_HEIGHT = 16777216 

The maximal height allowed for Image resources.

---

## Property Descriptions

Dictionary data = { "data": PackedByteArray(), "format": "Lum8", "height": 0, "mipmaps": false, "width": 0 } 

Holds all the image's color data in a given format. See Format constants.

---

## Method Descriptions

void adjust_bcs(brightness: float, contrast: float, saturation: float) 

Adjusts this image's brightness, contrast, and saturation by the given values. Does not work if the image is compressed (see is_compressed()).

---

void blend_rect(src: Image, src_rect: Rect2i, dst: Vector2i) 

Alpha-blends src_rect from src image to this image at coordinates dst, clipped accordingly to both image bounds. This image and src image must have the same format. src_rect with non-positive size is treated as empty.

---

void blend_rect_mask(src: Image, mask: Image, src_rect: Rect2i, dst: Vector2i) 

Alpha-blends src_rect from src image to this image using mask image at coordinates dst, clipped accordingly to both image bounds. Alpha channels are required for both src and mask. dst pixels and src pixels will blend if the corresponding mask pixel's alpha value is not 0. This image and src image must have the same format. src image and mask image must have the same size (width and height) but they can have different formats. src_rect with non-positive size is treated as empty.

---

void blit_rect(src: Image, src_rect: Rect2i, dst: Vector2i) 

Copies src_rect from src image to this image at coordinates dst, clipped accordingly to both image bounds. This image and src image must have the same format. src_rect with non-positive size is treated as empty.

Note: The alpha channel data in src will overwrite the corresponding data in this image at the target position. To blend alpha channels, use blend_rect() instead.

---

void blit_rect_mask(src: Image, mask: Image, src_rect: Rect2i, dst: Vector2i) 

Blits src_rect area from src image to this image at the coordinates given by dst, clipped accordingly to both image bounds. src pixel is copied onto dst if the corresponding mask pixel's alpha value is not 0. This image and src image must have the same format. src image and mask image must have the same size (width and height) but they can have different formats. src_rect with non-positive size is treated as empty.

---

void bump_map_to_normal_map(bump_scale: float = 1.0) 

Converts a bump map to a normal map. A bump map provides a height offset per-pixel, while a normal map provides a normal direction per pixel.

---

void clear_mipmaps() 

Removes the image's mipmaps.

---

Error compress(mode: CompressMode, source: CompressSource = 0, astc_format: ASTCFormat = 0) 

Compresses the image with a VRAM-compressed format to use less memory. Can not directly access pixel data while the image is compressed. Returns error if the chosen compression mode is not available.

The source parameter helps to pick the best compression method for DXT and ETC2 formats. It is ignored for ASTC compression.

The astc_format parameter is only taken into account when using ASTC compression; it is ignored for all other formats.

Note: compress() is only supported in editor builds. When run in an exported project, this method always returns @GlobalScope.ERR_UNAVAILABLE.

---

Error compress_from_channels(mode: CompressMode, channels: UsedChannels, astc_format: ASTCFormat = 0) 

Compresses the image with a VRAM-compressed format to use less memory. Can not directly access pixel data while the image is compressed. Returns error if the chosen compression mode is not available.

This is an alternative to compress() that lets the user supply the channels used in order for the compressor to pick the best DXT and ETC2 formats. For other formats (non DXT or ETC2), this argument is ignored.

The astc_format parameter is only taken into account when using ASTC compression; it is ignored for all other formats.

Note: compress_from_channels() is only supported in editor builds. When run in an exported project, this method always returns @GlobalScope.ERR_UNAVAILABLE.

---

Dictionary compute_image_metrics(compared_image: Image, use_luma: bool) 

Compute image metrics on the current image and the compared image. This can be used to calculate the similarity between two images.

The dictionary contains max, mean, mean_squared, root_mean_squared and peak_snr.

---

void convert(format: Format) 

Converts this image's format to the given format.

---

void copy_from(src: Image) 

Copies src image to this image.

---

Image create(width: int, height: int, use_mipmaps: bool, format: Format) static 

Deprecated: Use create_empty().

Creates an empty image of the given size and format. If use_mipmaps is true, generates mipmaps for this image (see generate_mipmaps()).

---

Image create_empty(width: int, height: int, use_mipmaps: bool, format: Format) static 

Creates an empty image of the given size and format. If use_mipmaps is true, generates mipmaps for this image (see generate_mipmaps()).

---

Image create_from_data(width: int, height: int, use_mipmaps: bool, format: Format, data: PackedByteArray) static 

Creates a new image of the given size and format. Fills the image with the given raw data. If use_mipmaps is true, loads the mipmaps for this image from data. See generate_mipmaps().

---

void crop(width: int, height: int) 

Crops the image to the given width and height. If the specified size is larger than the current size, the extra area is filled with black pixels.

---

Error decompress() 

Decompresses the image if it is VRAM-compressed in a supported format. This increases memory utilization, but allows modifying the image. Returns @GlobalScope.OK if the format is supported, otherwise @GlobalScope.ERR_UNAVAILABLE. All VRAM-compressed formats supported by Godot can be decompressed with this method, except FORMAT_ETC2_R11S, FORMAT_ETC2_RG11S, and FORMAT_ETC2_RGB8A1.

---

AlphaMode detect_alpha() const 

Returns ALPHA_BLEND if the image has data for alpha values. Returns ALPHA_BIT if all the alpha values are stored in a single bit. Returns ALPHA_NONE if no data for alpha values is found.

---

UsedChannels detect_used_channels(source: CompressSource = 0) const 

Returns the color channels used by this image. If the image is compressed, the original source must be specified.

---

void fill(color: Color) 

Fills the image with color.

---

void fill_rect(rect: Rect2i, color: Color) 

Fills rect with color.

---

void fix_alpha_edges() 

Blends low-alpha pixels with nearby pixels.

---

void flip_x() 

Flips the image horizontally.

---

void flip_y() 

Flips the image vertically.

---

Error generate_mipmaps(renormalize: bool = false) 

Generates mipmaps for the image. Mipmaps are precalculated lower-resolution copies of the image that are automatically used if the image needs to be scaled down when rendered. They help improve image quality and performance when rendering. This method returns an error if the image is compressed, in a custom format, or if the image's width/height is 0. Enabling renormalize when generating mipmaps for normal map textures will make sure all resulting vector values are normalized.

It is possible to check if the image has mipmaps by calling has_mipmaps() or get_mipmap_count(). Calling generate_mipmaps() on an image that already has mipmaps will replace existing mipmaps in the image.

---

PackedByteArray get_data() const 

Returns a copy of the image's raw data.

---

int get_data_size() const 

Returns size (in bytes) of the image's raw data.

---

Format get_format() const 

Returns this image's format.

---

int get_height() const 

Returns the image's height.

---

int get_mipmap_count() const 

Returns the number of mipmap levels or 0 if the image has no mipmaps. The largest main level image is not counted as a mipmap level by this method, so if you want to include it you can add 1 to this count.

---

int get_mipmap_offset(mipmap: int) const 

Returns the offset where the image's mipmap with index mipmap is stored in the data dictionary.

---

Color get_pixel(x: int, y: int) const 

Returns the color of the pixel at (x, y).

This is the same as get_pixelv(), but with two integer arguments instead of a Vector2i argument.

---

Color get_pixelv(point: Vector2i) const 

Returns the color of the pixel at point.

This is the same as get_pixel(), but with a Vector2i argument instead of two integer arguments.

---

Image get_region(region: Rect2i) const 

Returns a new Image that is a copy of this Image's area specified with region.

---

Vector2i get_size() const 

Returns the image's size (width and height).

---

Rect2i get_used_rect() const 

Returns a Rect2i enclosing the visible portion of the image, considering each pixel with a non-zero alpha channel as visible.

---

int get_width() const 

Returns the image's width.

---

bool has_mipmaps() const 

Returns true if the image has generated mipmaps.

---

bool is_compressed() const 

Returns true if the image is compressed.

---

bool is_empty() const 

Returns true if the image has no data.

---

bool is_invisible() const 

Returns true if all the image's pixels have an alpha value of 0. Returns false if any pixel has an alpha value higher than 0.

---

void linear_to_srgb() 

Converts the entire image from linear encoding to nonlinear sRGB encoding by using a lookup table. Only works on images with FORMAT_RGB8 or FORMAT_RGBA8 formats.

---

Error load(path: String) 

Loads an image from file path. See Supported image formats for a list of supported image formats and limitations.

Warning: This method should only be used in the editor or in cases when you need to load external images at run-time, such as images located at the user:// directory, and may not work in exported projects.

See also ImageTexture description for usage examples.

---

Error load_bmp_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of a BMP file.

Note: Godot's BMP module doesn't support 16-bit per pixel images. Only 1-bit, 4-bit, 8-bit, 24-bit, and 32-bit per pixel images are supported.

Note: This method is only available in engine builds with the BMP module enabled. By default, the BMP module is enabled, but it can be disabled at build-time using the module_bmp_enabled=no SCons option.

---

Error load_dds_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of a DDS file.

Note: This method is only available in engine builds with the DDS module enabled. By default, the DDS module is enabled, but it can be disabled at build-time using the module_dds_enabled=no SCons option.

---

Error load_exr_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of an OpenEXR file.

---

Image load_from_file(path: String) static 

Creates a new Image and loads data from the specified file.

---

Error load_jpg_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of a JPEG file.

---

Error load_ktx_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of a KTX [https://github.com/KhronosGroup/KTX-Software] file. Unlike most image formats, KTX can store VRAM-compressed data and embed mipmaps.

Note: Godot's libktx implementation only supports 2D images. Cubemaps, texture arrays, and de-padding are not supported.

Note: This method is only available in engine builds with the KTX module enabled. By default, the KTX module is enabled, but it can be disabled at build-time using the module_ktx_enabled=no SCons option.

---

Error load_png_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of a PNG file.

---

Error load_svg_from_buffer(buffer: PackedByteArray, scale: float = 1.0) 

Loads an image from the UTF-8 binary contents of an uncompressed SVG file (.svg).

Note: Beware when using compressed SVG files (like .svgz), they need to be decompressed before loading.

Note: This method is only available in engine builds with the SVG module enabled. By default, the SVG module is enabled, but it can be disabled at build-time using the module_svg_enabled=no SCons option.

---

Error load_svg_from_string(svg_str: String, scale: float = 1.0) 

Loads an image from the string contents of an SVG file (.svg).

Note: This method is only available in engine builds with the SVG module enabled. By default, the SVG module is enabled, but it can be disabled at build-time using the module_svg_enabled=no SCons option.

---

Error load_tga_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of a TGA file.

Note: This method is only available in engine builds with the TGA module enabled. By default, the TGA module is enabled, but it can be disabled at build-time using the module_tga_enabled=no SCons option.

---

Error load_webp_from_buffer(buffer: PackedByteArray) 

Loads an image from the binary contents of a WebP file.

---

void normal_map_to_xy() 

Converts the image's data to represent coordinates on a 3D plane. This is used when the image represents a normal map. A normal map can add lots of detail to a 3D surface without increasing the polygon count.

---

void premultiply_alpha() 

Multiplies color values with alpha values. Resulting color values for a pixel are (color * alpha)/256. See also CanvasItemMaterial.blend_mode.

---

void resize(width: int, height: int, interpolation: Interpolation = 1) 

Resizes the image to the given width and height. New pixels are calculated using the interpolation mode defined via Interpolation constants.

Note: If the image's format is FORMAT_RGBA4444, FORMAT_RGB565, or FORMAT_RGBE9995, it will be temporarily converted to either FORMAT_RGBA8 or FORMAT_RGBAH. This can affect the quality of the resized image.

---

void resize_to_po2(square: bool = false, interpolation: Interpolation = 1) 

Resizes the image to the nearest power of 2 for the width and height. If square is true, sets width and height to be the same. New pixels are calculated using the interpolation mode defined via Interpolation constants.

---

Image rgbe_to_srgb() 

Converts a standard linear RGBE (Red Green Blue Exponent) image to an image that uses nonlinear sRGB encoding.

---

void rotate_90(direction: ClockDirection) 

Rotates the image in the specified direction by 90 degrees. The width and height of the image must be greater than 1. If the width and height are not equal, the image will be resized.

---

void rotate_180() 

Rotates the image by 180 degrees. The width and height of the image must be greater than 1.

---

Error save_dds(path: String) const 

Saves the image as a DDS (DirectDraw Surface) file to path. DDS is a container format that can store textures in various compression formats, such as DXT1, DXT5, or BC7. This function will return @GlobalScope.ERR_UNAVAILABLE if Godot was compiled without the DDS module.

Note: The DDS module may be disabled in certain builds, which means save_dds() will return @GlobalScope.ERR_UNAVAILABLE when it is called from an exported project.

---

PackedByteArray save_dds_to_buffer() const 

Saves the image as a DDS (DirectDraw Surface) file to a byte array. DDS is a container format that can store textures in various compression formats, such as DXT1, DXT5, or BC7. This function will return an empty byte array if Godot was compiled without the DDS module.

Note: The DDS module may be disabled in certain builds, which means save_dds_to_buffer() will return an empty byte array when it is called from an exported project.

---

Error save_exr(path: String, grayscale: bool = false, color_image: bool = false, max_linear_value: float = -1.0) const 

Saves the image as an EXR file to path. If grayscale is true and the image has only one channel, it will be saved explicitly as monochrome rather than one red channel. Set color_image to true when saving a color image, such as a screenshot. Negative values will be included when color_image is false, which may be useful for saving raw floating point data such as a lightmap that includes negative light information. Color component values in the resulting EXR file will not exceed max_linear_value if max_linear_value is not negative. This function will return @GlobalScope.ERR_UNAVAILABLE if Godot was compiled without the TinyEXR module.

When saving screenshots of a project that uses HDR output, use Window.get_output_max_linear_value() for max_linear_value.

---

PackedByteArray save_exr_to_buffer(grayscale: bool = false, color_image: bool = false, max_linear_value: float = -1.0) const 

Saves the image as an EXR file to a byte array. If grayscale is true and the image has only one channel, it will be saved explicitly as monochrome rather than one red channel. Set color_image to true when saving a color image, such as a screenshot. Negative values will be included when color_image is false, which may be useful for saving raw floating point data such as a lightmap that includes negative light information. Color component values in the resulting EXR file will not exceed max_linear_value if max_linear_value is not negative. This function will return an empty byte array if Godot was compiled without the TinyEXR module.

When saving screenshots of a project that uses HDR output, use Window.get_output_max_linear_value() for max_linear_value.

---

Error save_jpg(path: String, quality: float = 0.75) const 

Saves the image as a JPEG file to path with the specified quality between 0.01 and 1.0 (inclusive). Higher quality values result in better-looking output at the cost of larger file sizes. Recommended quality values are between 0.75 and 0.90. Even at quality 1.00, JPEG compression remains lossy.

Note: JPEG does not save an alpha channel. If the Image contains an alpha channel, the image will still be saved, but the resulting JPEG file won't contain the alpha channel.

---

PackedByteArray save_jpg_to_buffer(quality: float = 0.75) const 

Saves the image as a JPEG file to a byte array with the specified quality between 0.01 and 1.0 (inclusive). Higher quality values result in better-looking output at the cost of larger byte array sizes (and therefore memory usage). Recommended quality values are between 0.75 and 0.90. Even at quality 1.00, JPEG compression remains lossy.

Note: JPEG does not save an alpha channel. If the Image contains an alpha channel, the image will still be saved, but the resulting byte array won't contain the alpha channel.

---

Error save_png(path: String) const 

Saves the image as a PNG file to the file at path.

---

PackedByteArray save_png_to_buffer() const 

Saves the image as a PNG file to a byte array.

---

Error save_webp(path: String, lossy: bool = false, quality: float = 0.75) const 

Saves the image as a WebP (Web Picture) file to the file at path. By default it will save lossless. If lossy is true, the image will be saved lossy, using the quality setting between 0.0 and 1.0 (inclusive). Lossless WebP offers more efficient compression than PNG.

Note: The WebP format is limited to a size of 16383×16383 pixels, while PNG can save larger images.

---

PackedByteArray save_webp_to_buffer(lossy: bool = false, quality: float = 0.75) const 

Saves the image as a WebP (Web Picture) file to a byte array. By default it will save lossless. If lossy is true, the image will be saved lossy, using the quality setting between 0.0 and 1.0 (inclusive). Lossless WebP offers more efficient compression than PNG.

Note: The WebP format is limited to a size of 16383×16383 pixels, while PNG can save larger images.

---

void set_data(width: int, height: int, use_mipmaps: bool, format: Format, data: PackedByteArray) 

Overwrites data of an existing Image. Non-static equivalent of create_from_data().

---

void set_pixel(x: int, y: int, color: Color) 

Sets the Color of the pixel at (x, y) to color.

```
var img_width = 10
var img_height = 5
var img = Image.create(img_width, img_height, false, Image.FORMAT_RGBA8)
img.set_pixel(1, 2, Color.RED) # Sets the color at (1, 2) to red.
```

```
int imgWidth = 10;
int imgHeight = 5;
var img = Image.Create(imgWidth, imgHeight, false, Image.Format.Rgba8);
img.SetPixel(1, 2, Colors.Red); // Sets the color at (1, 2) to red.
```

This is the same as set_pixelv(), but with a two integer arguments instead of a Vector2i argument.

Note: Depending on the image's format, the color set here may be clamped or lose precision. Do not assume the color returned by get_pixel() to be identical to the one set here; any comparisons will likely need to use an approximation like Color.is_equal_approx().

Note: On grayscale image formats, only the red channel of color is used (and alpha if relevant). The green and blue channels are ignored.

---

void set_pixelv(point: Vector2i, color: Color) 

Sets the Color of the pixel at point to color.

```
var img_width = 10
var img_height = 5
var img = Image.create(img_width, img_height, false, Image.FORMAT_RGBA8)
img.set_pixelv(Vector2i(1, 2), Color.RED) # Sets the color at (1, 2) to red.
```

```
int imgWidth = 10;
int imgHeight = 5;
var img = Image.Create(imgWidth, imgHeight, false, Image.Format.Rgba8);
img.SetPixelv(new Vector2I(1, 2), Colors.Red); // Sets the color at (1, 2) to red.
```

This is the same as set_pixel(), but with a Vector2i argument instead of two integer arguments.

Note: Depending on the image's format, the color set here may be clamped or lose precision. Do not assume the color returned by get_pixelv() to be identical to the one set here; any comparisons will likely need to use an approximation like Color.is_equal_approx().

Note: On grayscale image formats, only the red channel of color is used (and alpha if relevant). The green and blue channels are ignored.

---

void shrink_x2() 

Shrinks the image by a factor of 2 on each axis (this divides the pixel count by 4).

---

void srgb_to_linear() 

Converts the raw data from nonlinear sRGB encoding to linear encoding using a lookup table. Only works on images with FORMAT_RGB8 or FORMAT_RGBA8 formats.

Note: The 8-bit formats required by this method are not suitable for storing linearly encoded values; a significant amount of color information will be lost in darker values. To maintain image quality, this method should not be used.
# ImageTexture

Inherits: Texture2D < Texture < Resource < RefCounted < Object

A Texture2D based on an Image.

## Description

A Texture2D based on an Image. For an image to be displayed, an ImageTexture has to be created from it using the create_from_image() method:

```gdscript
var image = Image.load_from_file("res://icon.svg")
var texture = ImageTexture.create_from_image(image)
$Sprite2D.texture = texture
```

This way, textures can be created at run-time by loading images both from within the editor and externally.

Warning: Prefer to load imported textures with @GDScript.load() over loading them from within the filesystem dynamically with Image.load(), as it may not work in exported projects:

```gdscript
var texture = load("res://icon.svg")
$Sprite2D.texture = texture
```

This is because images have to be imported as a CompressedTexture2D first to be loaded with @GDScript.load(). If you'd still like to load an image file just like any other Resource, import it as an Image resource instead, and then load it normally using the @GDScript.load() method.

Note: The image can be retrieved from an imported texture using the Texture2D.get_image() method, which returns a copy of the image:

```gdscript
var texture = load("res://icon.svg")
var image = texture.get_image()
```

An ImageTexture is not meant to be operated from within the editor interface directly, and is mostly useful for rendering images on screen dynamically via code. If you need to generate images procedurally from within the editor, consider saving and importing images as custom texture resources implementing a new EditorImportPlugin.

Note: The maximum texture size is 16384×16384 pixels due to graphics hardware limitations.

## Tutorials

- Importing images

## Properties

bool | resource_local_to_scene | false (overrides Resource)

## Methods

ImageTexture | create_from_image(image: Image) static
void | set_image(image: Image)
void | set_size_override(size: Vector2i)
void | update(image: Image)

---

## Method Descriptions

ImageTexture create_from_image(image: Image) static 

Creates a new ImageTexture and initializes it by allocating and setting the data from an Image.

---

void set_image(image: Image) 

Replaces the texture's data with a new Image. This will re-allocate new memory for the texture.

If you want to update the image, but don't need to change its parameters (format, size), use update() instead for better performance.

---

void set_size_override(size: Vector2i) 

Resizes the texture to the specified dimensions.

---

void update(image: Image) 

Replaces the texture's data with a new Image.

Note: The texture has to be created using create_from_image() or initialized first with the set_image() method before it can be updated. The new image dimensions, format, and mipmaps configuration should match the existing texture's image configuration.

Use this method over set_image() if you need to update the texture frequently, which is faster than allocating additional memory for a new texture each time.
# ImageTexture3D

Inherits: Texture3D < Texture < Resource < RefCounted < Object

Texture with 3 dimensions.

## Description

ImageTexture3D is a 3-dimensional ImageTexture that has a width, height, and depth. See also ImageTextureLayered.

3D textures are typically used to store density maps for FogMaterial, color correction LUTs for Environment, vector fields for GPUParticlesAttractorVectorField3D and collision maps for GPUParticlesCollisionSDF3D. 3D textures can also be used in custom shaders.

## Methods

Error | create(format: Format, width: int, height: int, depth: int, use_mipmaps: bool, data: Array[Image])
void | update(data: Array[Image])

---

## Method Descriptions

Error create(format: Format, width: int, height: int, depth: int, use_mipmaps: bool, data: Array[Image]) 

Creates the ImageTexture3D with specified format, width, height, and depth. If use_mipmaps is true, generates mipmaps for the ImageTexture3D.

---

void update(data: Array[Image]) 

Replaces the texture's existing data with the layers specified in data. The size of data must match the parameters that were used for create(). In other words, the texture cannot be resized or have its format changed by calling update().
# ImageTextureLayered

Inherits: TextureLayered < Texture < Resource < RefCounted < Object

Inherited By: Cubemap, CubemapArray, Texture2DArray

Base class for texture types which contain the data of multiple ImageTextures. Each image is of the same size and format.

## Description

Base class for Texture2DArray, Cubemap and CubemapArray. Cannot be used directly, but contains all the functions necessary for accessing the derived resource types. See also Texture3D.

## Methods

Error | create_from_images(images: Array[Image])
void | update_layer(image: Image, layer: int)

---

## Method Descriptions

Error create_from_images(images: Array[Image]) 

Creates an ImageTextureLayered from an array of Images. See Image.create() for the expected data format. The first image decides the width, height, image format and mipmapping setting. The other images must have the same width, height, image format and mipmapping setting.

Each Image represents one layer.

```gdscript
# Fill in an array of Images with different colors.
var images = []
const LAYERS = 6
for i in LAYERS:
    var image = Image.create_empty(128, 128, false, Image.FORMAT_RGB8)
    if i % 3 == 0:
        image.fill(Color.RED)
    elif i % 3 == 1:
        image.fill(Color.GREEN)
    else:
        image.fill(Color.BLUE)
    images.push_back(image)
# Create and save a 2D texture array. The array of images must have at least 1 Image.
var texture_2d_array = Texture2DArray.new()
texture_2d_array.create_from_images(images)
ResourceSaver.save(texture_2d_array, "res://texture_2d_array.res", ResourceSaver.FLAG_COMPRESS)
# Create and save a cubemap. The array of images must have exactly 6 Images.
# The cubemap's images are specified in this order: X+, X-, Y+, Y-, Z+, Z-
# (in Godot's coordinate system, so Y+ is "up" and Z- is "forward").
var cubemap = Cubemap.new()
cubemap.create_from_images(images)
ResourceSaver.save(cubemap, "res://cubemap.res", ResourceSaver.FLAG_COMPRESS)
# Create and save a cubemap array. The array of images must have a multiple of 6 Images.
# Each cubemap's images are specified in this order: X+, X-, Y+, Y-, Z+, Z-
# (in Godot's coordinate system, so Y+ is "up" and Z- is "forward").
var cubemap_array = CubemapArray.new()
cubemap_array.create_from_images(images)
ResourceSaver.save(cubemap_array, "res://cubemap_array.res", ResourceSaver.FLAG_COMPRESS)
```

---

void update_layer(image: Image, layer: int) 

Replaces the existing Image data at the given layer with this new image.

The given Image must have the same width, height, image format, and mipmapping flag as the rest of the referenced images.

If the image format is unsupported, it will be decompressed and converted to a similar and supported Format.

The update is immediate: it's synchronized with drawing.
# ImmediateMesh

Inherits: Mesh < Resource < RefCounted < Object

Mesh optimized for creating geometry manually.

## Description

A mesh type optimized for creating geometry manually, similar to OpenGL 1.x immediate mode.

Here's a sample on how to generate a triangular face:

```
var mesh = ImmediateMesh.new()
mesh.surface_begin(Mesh.PRIMITIVE_TRIANGLES)
mesh.surface_add_vertex(Vector3.LEFT)
mesh.surface_add_vertex(Vector3.FORWARD)
mesh.surface_add_vertex(Vector3.ZERO)
mesh.surface_end()
```

```
var mesh = new ImmediateMesh();
mesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
mesh.SurfaceAddVertex(Vector3.Left);
mesh.SurfaceAddVertex(Vector3.Forward);
mesh.SurfaceAddVertex(Vector3.Zero);
mesh.SurfaceEnd();
```

Note: Generating complex geometries with ImmediateMesh is highly inefficient. Instead, it is designed to generate simple geometry that changes often.

## Tutorials

- Using ImmediateMesh

## Methods

void | clear_surfaces()
void | surface_add_vertex(vertex: Vector3)
void | surface_add_vertex_2d(vertex: Vector2)
void | surface_begin(primitive: PrimitiveType, material: Material = null)
void | surface_end()
void | surface_set_color(color: Color)
void | surface_set_normal(normal: Vector3)
void | surface_set_tangent(tangent: Plane)
void | surface_set_uv(uv: Vector2)
void | surface_set_uv2(uv2: Vector2)

---

## Method Descriptions

void clear_surfaces() 

Clear all surfaces.

---

void surface_add_vertex(vertex: Vector3) 

Add a 3D vertex using the current attributes previously set.

---

void surface_add_vertex_2d(vertex: Vector2) 

Add a 2D vertex using the current attributes previously set.

---

void surface_begin(primitive: PrimitiveType, material: Material = null) 

Begin a new surface.

---

void surface_end() 

End and commit current surface. Note that surface being created will not be visible until this function is called.

---

void surface_set_color(color: Color) 

Set the color attribute that will be pushed with the next vertex.

---

void surface_set_normal(normal: Vector3) 

Set the normal attribute that will be pushed with the next vertex.

---

void surface_set_tangent(tangent: Plane) 

Set the tangent attribute that will be pushed with the next vertex.

Note: Even though tangent is a Plane, it does not directly represent the tangent plane. Its Plane.x, Plane.y, and Plane.z represent the tangent vector and Plane.d should be either -1 or 1. See also Mesh.ARRAY_TANGENT.

---

void surface_set_uv(uv: Vector2) 

Set the UV attribute that will be pushed with the next vertex.

---

void surface_set_uv2(uv2: Vector2) 

Set the UV2 attribute that will be pushed with the next vertex.
# ImporterMesh

Inherits: Resource < RefCounted < Object

A Resource that contains vertex array-based geometry during the import process.

## Description

ImporterMesh is a type of Resource analogous to ArrayMesh. It contains vertex array-based geometry, divided in surfaces. Each surface contains a completely separate array and a material used to draw it. Design wise, a mesh with multiple surfaces is preferred to a single surface, because objects created in 3D editing software commonly contain multiple materials.

Unlike its runtime counterpart, ImporterMesh contains mesh data before various import steps, such as LOD and shadow mesh generation, have taken place. Modify surface data by calling clear(), followed by add_surface() for each surface.

## Methods

void | add_blend_shape(name: String)
void | add_surface(primitive: PrimitiveType, arrays: Array, blend_shapes: Array[Array] = [], lods: Dictionary = {}, material: Material = null, name: String = "", flags: int = 0)
void | clear()
ImporterMesh | from_mesh(mesh: Mesh) static
void | generate_lods(normal_merge_angle: float, normal_split_angle: float, bone_transform_array: Array)
int | get_blend_shape_count() const
BlendShapeMode | get_blend_shape_mode() const
String | get_blend_shape_name(blend_shape_idx: int) const
Vector2i | get_lightmap_size_hint() const
ArrayMesh | get_mesh(base_mesh: ArrayMesh = null)
Array | get_surface_arrays(surface_idx: int) const
Array | get_surface_blend_shape_arrays(surface_idx: int, blend_shape_idx: int) const
int | get_surface_count() const
int | get_surface_format(surface_idx: int) const
int | get_surface_lod_count(surface_idx: int) const
PackedInt32Array | get_surface_lod_indices(surface_idx: int, lod_idx: int) const
float | get_surface_lod_size(surface_idx: int, lod_idx: int) const
Material | get_surface_material(surface_idx: int) const
String | get_surface_name(surface_idx: int) const
PrimitiveType | get_surface_primitive_type(surface_idx: int)
ImporterMesh | merge_importer_meshes(importer_meshes: Array[ImporterMesh], relative_transforms: Array[Transform3D], deduplicate_surfaces: bool = true) static
void | set_blend_shape_mode(mode: BlendShapeMode)
void | set_lightmap_size_hint(size: Vector2i)
void | set_surface_material(surface_idx: int, material: Material)
void | set_surface_name(surface_idx: int, name: String)

---

## Method Descriptions

void add_blend_shape(name: String) 

Adds name for a blend shape that will be added with add_surface(). Must be called before surface is added.

---

void add_surface(primitive: PrimitiveType, arrays: Array, blend_shapes: Array[Array] = [], lods: Dictionary = {}, material: Material = null, name: String = "", flags: int = 0) 

Creates a new surface. Mesh.get_surface_count() will become the surf_idx for this new surface.

Surfaces are created to be rendered using a primitive, which may be any of the values defined in PrimitiveType.

The arrays argument is an array of arrays. Each of the Mesh.ARRAY_MAX elements contains an array with some of the mesh data for this surface as described by the corresponding member of ArrayType or null if it is not used by the surface. For example, arrays[0] is the array of vertices. That first vertex sub-array is always required; the others are optional. Adding an index array puts this surface into "index mode" where the vertex and other arrays become the sources of data and the index array defines the vertex order. All sub-arrays must have the same length as the vertex array (or be an exact multiple of the vertex array's length, when multiple elements of a sub-array correspond to a single vertex) or be empty, except for Mesh.ARRAY_INDEX if it is used.

The blend_shapes argument is an array of vertex data for each blend shape. Each element is an array of the same structure as arrays, but Mesh.ARRAY_VERTEX, Mesh.ARRAY_NORMAL, and Mesh.ARRAY_TANGENT are set if and only if they are set in arrays and all other entries are null.

The lods argument is a dictionary with float keys and PackedInt32Array values. Each entry in the dictionary represents an LOD level of the surface, where the value is the Mesh.ARRAY_INDEX array to use for the LOD level and the key is roughly proportional to the distance at which the LOD stats being used. I.e., increasing the key of an LOD also increases the distance that the objects has to be from the camera before the LOD is used.

The flags argument is the bitwise OR of, as required: One value of ArrayCustomFormat left shifted by ARRAY_FORMAT_CUSTOMn_SHIFT for each custom channel in use, Mesh.ARRAY_FLAG_USE_DYNAMIC_UPDATE, Mesh.ARRAY_FLAG_USE_8_BONE_WEIGHTS, or Mesh.ARRAY_FLAG_USES_EMPTY_VERTEX_ARRAY.

Note: When using indices, it is recommended to only use points, lines, or triangles.

---

void clear() 

Removes all surfaces and blend shapes from this ImporterMesh.

---

ImporterMesh from_mesh(mesh: Mesh) static 

Converts the given Mesh into an ImporterMesh by copying all its surfaces, blend shapes, materials, and metadata into a new ImporterMesh object.

---

void generate_lods(normal_merge_angle: float, normal_split_angle: float, bone_transform_array: Array) 

Generates all lods for this ImporterMesh.

normal_merge_angle is in degrees and used in the same way as the importer settings in lods.

normal_split_angle is not used and only remains for compatibility with older versions of the API.

The number of generated lods can be accessed using get_surface_lod_count(), and each LOD is available in get_surface_lod_size() and get_surface_lod_indices().

bone_transform_array is an Array which can be either empty or contain Transform3Ds which, for each of the mesh's bone IDs, will apply mesh skinning when generating the LOD mesh variations. This is usually used to account for discrepancies in scale between the mesh itself and its skinning data.

---

int get_blend_shape_count() const 

Returns the number of blend shapes that the mesh holds.

---

BlendShapeMode get_blend_shape_mode() const 

Returns the blend shape mode for this Mesh.

---

String get_blend_shape_name(blend_shape_idx: int) const 

Returns the name of the blend shape at this index.

---

Vector2i get_lightmap_size_hint() const 

Returns the size hint of this mesh for lightmap-unwrapping in UV-space.

---

ArrayMesh get_mesh(base_mesh: ArrayMesh = null) 

Returns the mesh data represented by this ImporterMesh as a usable ArrayMesh.

This method caches the returned mesh, and subsequent calls will return the cached data until clear() is called.

If not yet cached and base_mesh is provided, base_mesh will be used and mutated.

---

Array get_surface_arrays(surface_idx: int) const 

Returns the arrays for the vertices, normals, UVs, etc. that make up the requested surface. See add_surface().

---

Array get_surface_blend_shape_arrays(surface_idx: int, blend_shape_idx: int) const 

Returns a single set of blend shape arrays for the requested blend shape index for a surface.

---

int get_surface_count() const 

Returns the number of surfaces that the mesh holds.

---

int get_surface_format(surface_idx: int) const 

Returns the format of the surface that the mesh holds.

---

int get_surface_lod_count(surface_idx: int) const 

Returns the number of lods that the mesh holds on a given surface.

---

PackedInt32Array get_surface_lod_indices(surface_idx: int, lod_idx: int) const 

Returns the index buffer of a lod for a surface.

---

float get_surface_lod_size(surface_idx: int, lod_idx: int) const 

Returns the screen ratio which activates a lod for a surface.

---

Material get_surface_material(surface_idx: int) const 

Returns a Material in a given surface. Surface is rendered using this material.

---

String get_surface_name(surface_idx: int) const 

Gets the name assigned to this surface.

---

PrimitiveType get_surface_primitive_type(surface_idx: int) 

Returns the primitive type of the requested surface (see add_surface()).

---

ImporterMesh merge_importer_meshes(importer_meshes: Array[ImporterMesh], relative_transforms: Array[Transform3D], deduplicate_surfaces: bool = true) static 

Merges multiple ImporterMeshes into a single ImporterMesh. Each input mesh is transformed by the corresponding Transform3D in the relative_transforms array, which must be the same size as importer_meshes. Negative scales are supported, and the winding order in the mesh data will be corrected to account for this.

If deduplicate_surfaces is true and multiple meshes have surfaces with the same names and formats, the surfaces will be merged together when the meshes are merged, and will use the material from the first matching surface. This is useful for reducing the number of surfaces in the resulting mesh, and avoids duplicating materials. Surfaces with bone weights will never be deduplicated. If deduplicate_surfaces is false, the surfaces will always be kept separate, and will be given unique names.

Warning: Blend shapes and LODs are not supported and will be discarded. Do not use this function to discard blend shapes and LODs, as support for these may be added in the future.

---

void set_blend_shape_mode(mode: BlendShapeMode) 

Sets the blend shape mode.

---

void set_lightmap_size_hint(size: Vector2i) 

Sets the size hint of this mesh for lightmap-unwrapping in UV-space.

---

void set_surface_material(surface_idx: int, material: Material) 

Sets a Material for a given surface. Surface will be rendered using this material.

---

void set_surface_name(surface_idx: int, name: String) 

Sets a name for a given surface.
# InputEvent

Inherits: Resource < RefCounted < Object

Inherited By: InputEventAction, InputEventFromWindow, InputEventJoypadButton, InputEventJoypadMotion, InputEventMIDI, InputEventShortcut

Abstract base class for input events.

## Description

Abstract base class of all types of input events. See Node._input().

## Tutorials

- Using InputEvent
- Viewport and canvas transforms
- 2D Dodge The Creeps Demo [https://godotengine.org/asset-library/asset/2712]
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

int | device | 0

## Methods

bool | accumulate(with_event: InputEvent)
String | as_text() const
float | get_action_strength(action: StringName, exact_match: bool = false) const
bool | is_action(action: StringName, exact_match: bool = false) const
bool | is_action_pressed(action: StringName, allow_echo: bool = false, exact_match: bool = false) const
bool | is_action_released(action: StringName, exact_match: bool = false) const
bool | is_action_type() const
bool | is_canceled() const
bool | is_echo() const
bool | is_match(event: InputEvent, exact_match: bool = true) const
bool | is_pressed() const
bool | is_released() const
InputEvent | xformed_by(xform: Transform2D, local_ofs: Vector2 = Vector2(0, 0)) const

---

## Constants

DEVICE_ID_EMULATION = -1 

Device ID used for emulated mouse input from a touchscreen, or for emulated touch input from a mouse. This can be used to distinguish emulated mouse input from physical mouse input, or emulated touch input from physical touch input.

DEVICE_ID_KEYBOARD = 16 

Device ID used for input from a keyboard. This can be used to distinguish keyboard input events from joypad input events.

DEVICE_ID_MOUSE = 32 

Device ID used for input from a mouse. This can be used to distinguish mouse input events from joypad input events.

---

## Property Descriptions

int device = 0 

- void set_device(value: int)
- int get_device()

The event's device ID.

Note: device can be negative for special use cases that don't refer to devices physically present on the system. See DEVICE_ID_EMULATION.

---

## Method Descriptions

bool accumulate(with_event: InputEvent) 

Returns true if the given input event and this input event can be added together (only for events of type InputEventMouseMotion).

The given input event's position, global position and speed will be copied. The resulting relative is a sum of both events. Both events' modifiers have to be identical.

---

String as_text() const 

Returns a String representation of the event.

---

float get_action_strength(action: StringName, exact_match: bool = false) const 

Returns a value between 0.0 and 1.0 depending on the given actions' state. Useful for getting the value of events of type InputEventJoypadMotion.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

---

bool is_action(action: StringName, exact_match: bool = false) const 

Returns true if this input event matches a pre-defined action of any type.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

---

bool is_action_pressed(action: StringName, allow_echo: bool = false, exact_match: bool = false) const 

Returns true if the given action matches this event and is being pressed (and is not an echo event for InputEventKey events, unless allow_echo is true). Not relevant for events of type InputEventMouseMotion or InputEventScreenDrag.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

Note: Due to keyboard ghosting, is_action_pressed() may return false even if one of the action's keys is pressed. See Input examples in the documentation for more information.

---

bool is_action_released(action: StringName, exact_match: bool = false) const 

Returns true if the given action matches this event and is released (i.e. not pressed). Not relevant for events of type InputEventMouseMotion or InputEventScreenDrag.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

---

bool is_action_type() const 

Returns true if this input event's type is one that can be assigned to an input action: InputEventKey, InputEventMouseButton, InputEventJoypadButton, InputEventJoypadMotion, InputEventAction. Returns false for all other input event types.

---

bool is_canceled() const 

Returns true if this input event has been canceled.

---

bool is_echo() const 

Returns true if this input event is an echo event (only for events of type InputEventKey). An echo event is a repeated key event sent when the user is holding down the key. Any other event type returns false.

Note: The rate at which echo events are sent is typically around 20 events per second (after holding down the key for roughly half a second). However, the key repeat delay/speed can be changed by the user or disabled entirely in the operating system settings. To ensure your project works correctly on all configurations, do not assume the user has a specific key repeat configuration in your project's behavior.

---

bool is_match(event: InputEvent, exact_match: bool = true) const 

Returns true if the specified event matches this event. Only valid for action events, which include key (InputEventKey), button (InputEventMouseButton or InputEventJoypadButton), axis InputEventJoypadMotion, and action (InputEventAction) events.

If exact_match is false, the check ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

Note: This method only considers the event configuration (such as the keyboard key or the joypad axis), not state information like is_pressed(), is_released(), is_echo(), or is_canceled().

---

bool is_pressed() const 

Returns true if this input event is pressed. Not relevant for events of type InputEventMouseMotion or InputEventScreenDrag.

Note: Due to keyboard ghosting, is_pressed() may return false even if one of the action's keys is pressed. See Input examples in the documentation for more information.

---

bool is_released() const 

Returns true if this input event is released. Not relevant for events of type InputEventMouseMotion or InputEventScreenDrag.

---

InputEvent xformed_by(xform: Transform2D, local_ofs: Vector2 = Vector2(0, 0)) const 

Returns a copy of the given input event which has been offset by local_ofs and transformed by xform. Relevant for events of type InputEventMouseButton, InputEventMouseMotion, InputEventScreenTouch, InputEventScreenDrag, InputEventMagnifyGesture and InputEventPanGesture.
# InputEventAction

Inherits: InputEvent < Resource < RefCounted < Object

An input event type for actions.

## Description

Contains a generic action which can be targeted from several types of inputs. Actions and their events can be set in the Input Map tab in Project > Project Settings, or with the InputMap class.

Note: Unlike the other InputEvent subclasses which map to unique physical events, this virtual one is not emitted by the engine. This class is useful to emit actions manually with Input.parse_input_event(), which are then received in Node._input(). To check if a physical event matches an action from the Input Map, use InputEvent.is_action() and InputEvent.is_action_pressed().

## Tutorials

- Using InputEvent: Actions
- 2D Dodge The Creeps Demo [https://godotengine.org/asset-library/asset/2712]
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

StringName | action | &""
int | event_index | -1
bool | pressed | false
float | strength | 1.0

---

## Property Descriptions

StringName action = &"" 

- void set_action(value: StringName)
- StringName get_action()

The action's name. This is usually the name of an existing action in the InputMap which you want this custom event to match.

---

int event_index = -1 

- void set_event_index(value: int)
- int get_event_index()

The real event index in action this event corresponds to (from events defined for this action in the InputMap). If -1, a unique ID will be used and actions pressed with this ID will need to be released with another InputEventAction.

---

bool pressed = false 

- void set_pressed(value: bool)
- bool is_pressed()

If true, the action's state is pressed. If false, the action's state is released.

---

float strength = 1.0 

- void set_strength(value: float)
- float get_strength()

The action's strength between 0 and 1. This value is considered as equal to 0 if pressed is false. The event strength allows faking analog joypad motion events, by specifying how strongly the joypad axis is bent or pressed.
# InputEventFromWindow

Inherits: InputEvent < Resource < RefCounted < Object

Inherited By: InputEventScreenDrag, InputEventScreenTouch, InputEventWithModifiers

Abstract base class for Viewport-based input events.

## Description

InputEventFromWindow represents events specifically received by windows. This includes mouse events, keyboard events in focused windows or touch screen actions.

## Properties

int | window_id | 0

---

## Property Descriptions

int window_id = 0 

- void set_window_id(value: int)
- int get_window_id()

The ID of a Window that received this event.
# InputEventGesture

Inherits: InputEventWithModifiers < InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Inherited By: InputEventMagnifyGesture, InputEventPanGesture

Abstract base class for touch gestures.

## Description

InputEventGestures are sent when a user performs a supported gesture on a touch screen. Gestures can't be emulated using mouse, because they typically require multi-touch.

## Tutorials

- Using InputEvent

## Properties

int | device | 0 (overrides InputEvent)
Vector2 | position | Vector2(0, 0)

---

## Property Descriptions

Vector2 position = Vector2(0, 0) 

- void set_position(value: Vector2)
- Vector2 get_position()

The local gesture position relative to the Viewport. If used in Control._gui_input(), the position is relative to the current Control that received this gesture.
# InputEventJoypadButton

Inherits: InputEvent < Resource < RefCounted < Object

Represents a gamepad button being pressed or released.

## Description

Input event type for gamepad buttons. For gamepad analog sticks and joysticks, see InputEventJoypadMotion.

## Tutorials

- Using InputEvent

## Properties

JoyButton | button_index | 0
bool | pressed | false
float | pressure | 0.0

---

## Property Descriptions

JoyButton button_index = 0 

- void set_button_index(value: JoyButton)
- JoyButton get_button_index()

Button identifier. One of the JoyButton button constants.

---

bool pressed = false 

- void set_pressed(value: bool)
- bool is_pressed()

If true, the button's state is pressed. If false, the button's state is released.

---

float pressure = 0.0 

- void set_pressure(value: float)
- float get_pressure()

Deprecated: This property is never set by the engine and is always 0.
# InputEventJoypadMotion

Inherits: InputEvent < Resource < RefCounted < Object

Represents axis motions (such as joystick or analog triggers) from a gamepad.

## Description

Stores information about joystick motions. One InputEventJoypadMotion represents one axis at a time. For gamepad buttons, see InputEventJoypadButton.

## Tutorials

- Using InputEvent

## Properties

JoyAxis | axis | 0
float | axis_value | 0.0

---

## Property Descriptions

JoyAxis axis = 0 

- void set_axis(value: JoyAxis)
- JoyAxis get_axis()

Axis identifier.

---

float axis_value = 0.0 

- void set_axis_value(value: float)
- float get_axis_value()

Current position of the joystick on the given axis. The value ranges from -1.0 to 1.0. A value of 0 means the axis is in its resting position.
# InputEventKey

Inherits: InputEventWithModifiers < InputEventFromWindow < InputEvent < Resource < RefCounted < Object

Represents a key on a keyboard being pressed or released.

## Description

An input event for keys on a keyboard. Supports key presses, key releases and echo events. It can also be received in Node._unhandled_key_input().

Note: Events received from the keyboard usually have all properties set. Event mappings should have only one of the keycode, physical_keycode or unicode set.

When events are compared, properties are checked in the following priority - keycode, physical_keycode and unicode. Events with the first matching value will be considered equal.

## Tutorials

- Using InputEvent

## Properties

bool | echo | false
Key | key_label | 0
Key | keycode | 0
KeyLocation | location | 0
Key | physical_keycode | 0
bool | pressed | false
int | unicode | 0

## Methods

String | as_text_key_label() const
String | as_text_keycode() const
String | as_text_location() const
String | as_text_physical_keycode() const
Key | get_key_label_with_modifiers() const
Key | get_keycode_with_modifiers() const
Key | get_physical_keycode_with_modifiers() const

---

## Property Descriptions

bool echo = false 

- void set_echo(value: bool)
- bool is_echo()

If true, the key was already pressed before this event. An echo event is a repeated key event sent when the user is holding down the key.

Note: The rate at which echo events are sent is typically around 20 events per second (after holding down the key for roughly half a second). However, the key repeat delay/speed can be changed by the user or disabled entirely in the operating system settings. To ensure your project works correctly on all configurations, do not assume the user has a specific key repeat configuration in your project's behavior.

---

Key key_label = 0 

- void set_key_label(value: Key)
- Key get_key_label()

Represents the localized label printed on the key in the current keyboard layout, which corresponds to one of the Key constants or any valid Unicode character. Key labels are meant for key prompts.

For keyboard layouts with a single label on the key, it is equivalent to keycode.

To get a human-readable representation of the InputEventKey, use OS.get_keycode_string(event.key_label) where event is the InputEventKey.

```
+-----+ +-----+
| Q   | | Q   | - "Q" - keycode
|   Й | |  ض | - "Й" and "ض" - key_label
+-----+ +-----+
```

---

Key keycode = 0 

- void set_keycode(value: Key)
- Key get_keycode()

Latin label printed on the key in the current keyboard layout, which corresponds to one of the Key constants. Key codes are meant for shortcuts expressed with a standard Latin keyboard, such as Ctrl + S for a "Save" shortcut.

To get a human-readable representation of the InputEventKey, use OS.get_keycode_string(event.keycode) where event is the InputEventKey.

```
+-----+ +-----+
| Q   | | Q   | - "Q" - keycode
|   Й | |  ض | - "Й" and "ض" - key_label
+-----+ +-----+
```

---

KeyLocation location = 0 

- void set_location(value: KeyLocation)
- KeyLocation get_location()

Represents the location of a key which has both left and right versions, such as Shift or Alt.

---

Key physical_keycode = 0 

- void set_physical_keycode(value: Key)
- Key get_physical_keycode()

Represents the physical location of a key on the 101/102-key US QWERTY keyboard, which corresponds to one of the Key constants. Physical key codes meant for game input, such as WASD movement, where only the location of the keys is important.

To get a human-readable representation of the InputEventKey, use OS.get_keycode_string() in combination with DisplayServer.keyboard_get_keycode_from_physical() or DisplayServer.keyboard_get_label_from_physical():

```
func _input(event):
    if event is InputEventKey:
        var keycode = DisplayServer.keyboard_get_keycode_from_physical(event.physical_keycode)
        var label = DisplayServer.keyboard_get_label_from_physical(event.physical_keycode)
        print(OS.get_keycode_string(keycode))
        print(OS.get_keycode_string(label))
```

```
public override void _Input(InputEvent @event)
{
    if (@event is InputEventKey inputEventKey)
    {
        var keycode = DisplayServer.KeyboardGetKeycodeFromPhysical(inputEventKey.PhysicalKeycode);
        var label = DisplayServer.KeyboardGetLabelFromPhysical(inputEventKey.PhysicalKeycode);
        GD.Print(OS.GetKeycodeString(keycode));
        GD.Print(OS.GetKeycodeString(label));
    }
}
```

---

bool pressed = false 

- void set_pressed(value: bool)
- bool is_pressed()

If true, the key's state is pressed. If false, the key's state is released.

---

int unicode = 0 

- void set_unicode(value: int)
- int get_unicode()

The key Unicode character code (when relevant), shifted by modifier keys. Unicode character codes for composite characters and complex scripts may not be available unless IME input mode is active. See Window.set_ime_active() for more information. Unicode character codes are meant for text input.

Note: This property is set by the engine only for a pressed event. If the event is sent by an IME or a virtual keyboard, no corresponding key released event is sent.

---

## Method Descriptions

String as_text_key_label() const 

Returns a String representation of the event's key_label and modifiers.

---

String as_text_keycode() const 

Returns a String representation of the event's keycode and modifiers.

---

String as_text_location() const 

Returns a String representation of the event's location. This will be a blank string if the event is not specific to a location.

---

String as_text_physical_keycode() const 

Returns a String representation of the event's physical_keycode and modifiers.

---

Key get_key_label_with_modifiers() const 

Returns the localized key label combined with modifier keys such as Shift or Alt. See also InputEventWithModifiers.

To get a human-readable representation of the InputEventKey with modifiers, use OS.get_keycode_string(event.get_key_label_with_modifiers()) where event is the InputEventKey.

---

Key get_keycode_with_modifiers() const 

Returns the Latin keycode combined with modifier keys such as Shift or Alt. See also InputEventWithModifiers.

To get a human-readable representation of the InputEventKey with modifiers, use OS.get_keycode_string(event.get_keycode_with_modifiers()) where event is the InputEventKey.

---

Key get_physical_keycode_with_modifiers() const 

Returns the physical keycode combined with modifier keys such as Shift or Alt. See also InputEventWithModifiers.

To get a human-readable representation of the InputEventKey with modifiers, use OS.get_keycode_string(event.get_physical_keycode_with_modifiers()) where event is the InputEventKey.
