# Thread

Inherits: RefCounted < Object

A unit of execution in a process.

## Description

A unit of execution in a process. Can run methods on Objects simultaneously. The use of synchronization via Mutex or Semaphore is advised if working with shared objects.

Warning: To ensure proper cleanup without crashes or deadlocks, when a Thread's reference count reaches zero and it is therefore destroyed, the following conditions must be met:

- It must not have any Mutex objects locked.
- It must not be waiting on any Semaphore objects.
- wait_to_finish() should have been called on it.

## Tutorials

- Using multiple threads
- Thread-safe APIs
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Methods

String | get_id() const
bool | is_alive() const
bool | is_main_thread() static
bool | is_started() const
void | set_thread_safety_checks_enabled(enabled: bool) static
Error | start(callable: Callable, priority: Priority = 1)
Variant | wait_to_finish()

---

## Enumerations

enum Priority
Priority PRIORITY_LOW = 0

A thread running with lower priority than normally.

Priority PRIORITY_NORMAL = 1

A thread with a standard priority.

Priority PRIORITY_HIGH = 2

A thread running with higher priority than normally.

---

## Method Descriptions

String get_id() const 

Returns the current Thread's ID, uniquely identifying it among all threads. If the Thread has not started running or if wait_to_finish() has been called, this returns an empty string.

---

bool is_alive() const 

Returns true if this Thread is currently running the provided function. This is useful for determining if wait_to_finish() can be called without blocking the calling thread.

To check if a Thread is joinable, use is_started().

---

bool is_main_thread() static 

Returns true if the thread this method was called from is the main thread.

Note: This is a static method and isn't associated with a specific Thread object.

---

bool is_started() const 

Returns true if this Thread has been started. Once started, this will return true until it is joined using wait_to_finish(). For checking if a Thread is still executing its task, use is_alive().

---

void set_thread_safety_checks_enabled(enabled: bool) static 

Sets whether the thread safety checks the engine normally performs in methods of certain classes (e.g., Node) should happen on the current thread.

The default, for every thread, is that they are enabled (as if called with enabled being true).

Those checks are conservative. That means that they will only succeed in considering a call thread-safe (and therefore allow it to happen) if the engine can guarantee such safety.

Because of that, there may be cases where the user may want to disable them (enabled being false) to make certain operations allowed again. By doing so, it becomes the user's responsibility to ensure thread safety (e.g., by using Mutex) for those objects that are otherwise protected by the engine.

Note: This is an advanced usage of the engine. You are advised to use it only if you know what you are doing and there is no safer way.

Note: This is useful for scripts running on either arbitrary Thread objects or tasks submitted to the WorkerThreadPool. It doesn't apply to code running during Node group processing, where the checks will be always performed.

Note: Even in the case of having disabled the checks in a WorkerThreadPool task, there's no need to re-enable them at the end. The engine will do so.

---

Error start(callable: Callable, priority: Priority = 1) 

Starts a new Thread that calls callable.

If the method takes some arguments, you can pass them using Callable.bind().

The priority of the Thread can be changed by passing a value from the Priority enum.

Returns @GlobalScope.OK on success, or @GlobalScope.ERR_CANT_CREATE on failure.

---

Variant wait_to_finish() 

Joins the Thread and waits for it to finish. Returns the output of the Callable passed to start().

Should either be used when you want to retrieve the value returned from the method called by the Thread or before freeing the instance that contains the Thread.

To determine if this can be called without blocking the calling thread, check if is_alive() is false.
# TileData

Inherits: Object

Settings for a single tile in a TileSet.

## Description

TileData object represents a single tile in a TileSet. It is usually edited using the tileset editor, but it can be modified at runtime using TileMapLayer._tile_data_runtime_update().

## Properties

bool | flip_h | false
bool | flip_v | false
Material | material |
Color | modulate | Color(1, 1, 1, 1)
float | probability | 1.0
int | terrain | -1
int | terrain_set | -1
Vector2i | texture_origin | Vector2i(0, 0)
bool | transpose | false
int | y_sort_origin | 0
int | z_index | 0

## Methods

void | add_collision_polygon(layer_id: int)
void | add_occluder_polygon(layer_id: int)
float | get_collision_polygon_one_way_margin(layer_id: int, polygon_index: int) const
PackedVector2Array | get_collision_polygon_points(layer_id: int, polygon_index: int) const
int | get_collision_polygons_count(layer_id: int) const
float | get_constant_angular_velocity(layer_id: int) const
Vector2 | get_constant_linear_velocity(layer_id: int) const
Variant | get_custom_data(layer_name: String) const
Variant | get_custom_data_by_layer_id(layer_id: int) const
NavigationPolygon | get_navigation_polygon(layer_id: int, flip_h: bool = false, flip_v: bool = false, transpose: bool = false) const
OccluderPolygon2D | get_occluder(layer_id: int, flip_h: bool = false, flip_v: bool = false, transpose: bool = false) const
OccluderPolygon2D | get_occluder_polygon(layer_id: int, polygon_index: int, flip_h: bool = false, flip_v: bool = false, transpose: bool = false) const
int | get_occluder_polygons_count(layer_id: int) const
int | get_terrain_peering_bit(peering_bit: CellNeighbor) const
bool | has_custom_data(layer_name: String) const
bool | is_collision_polygon_one_way(layer_id: int, polygon_index: int) const
bool | is_valid_terrain_peering_bit(peering_bit: CellNeighbor) const
void | remove_collision_polygon(layer_id: int, polygon_index: int)
void | remove_occluder_polygon(layer_id: int, polygon_index: int)
void | set_collision_polygon_one_way(layer_id: int, polygon_index: int, one_way: bool)
void | set_collision_polygon_one_way_margin(layer_id: int, polygon_index: int, one_way_margin: float)
void | set_collision_polygon_points(layer_id: int, polygon_index: int, polygon: PackedVector2Array)
void | set_collision_polygons_count(layer_id: int, polygons_count: int)
void | set_constant_angular_velocity(layer_id: int, velocity: float)
void | set_constant_linear_velocity(layer_id: int, velocity: Vector2)
void | set_custom_data(layer_name: String, value: Variant)
void | set_custom_data_by_layer_id(layer_id: int, value: Variant)
void | set_navigation_polygon(layer_id: int, navigation_polygon: NavigationPolygon)
void | set_occluder(layer_id: int, occluder_polygon: OccluderPolygon2D)
void | set_occluder_polygon(layer_id: int, polygon_index: int, polygon: OccluderPolygon2D)
void | set_occluder_polygons_count(layer_id: int, polygons_count: int)
void | set_terrain_peering_bit(peering_bit: CellNeighbor, terrain: int)

---

## Signals

changed() 

Emitted when any of the properties are changed.

---

## Property Descriptions

bool flip_h = false 

- void set_flip_h(value: bool)
- bool get_flip_h()

If true, the tile will have its texture flipped horizontally.

---

bool flip_v = false 

- void set_flip_v(value: bool)
- bool get_flip_v()

If true, the tile will have its texture flipped vertically.

---

Material material 

- void set_material(value: Material)
- Material get_material()

The Material to use for this TileData. This can be a CanvasItemMaterial to use the default shader, or a ShaderMaterial to use a custom shader.

---

Color modulate = Color(1, 1, 1, 1) 

- void set_modulate(value: Color)
- Color get_modulate()

Color modulation of the tile.

---

float probability = 1.0 

- void set_probability(value: float)
- float get_probability()

Relative probability of this tile being selected when drawing a pattern of random tiles.

---

int terrain = -1 

- void set_terrain(value: int)
- int get_terrain()

ID of the terrain from the terrain set that the tile uses.

---

int terrain_set = -1 

- void set_terrain_set(value: int)
- int get_terrain_set()

ID of the terrain set that the tile uses.

---

Vector2i texture_origin = Vector2i(0, 0) 

- void set_texture_origin(value: Vector2i)
- Vector2i get_texture_origin()

Offsets the position of where the tile is drawn.

---

bool transpose = false 

- void set_transpose(value: bool)
- bool get_transpose()

If true, the tile will display transposed, i.e. with horizontal and vertical texture UVs swapped.

---

int y_sort_origin = 0 

- void set_y_sort_origin(value: int)
- int get_y_sort_origin()

Vertical point of the tile used for determining y-sorted order.

---

int z_index = 0 

- void set_z_index(value: int)
- int get_z_index()

Ordering index of this tile, relative to TileMapLayer.

---

## Method Descriptions

void add_collision_polygon(layer_id: int) 

Adds a collision polygon to the tile on the given TileSet physics layer.

---

void add_occluder_polygon(layer_id: int) 

Adds an occlusion polygon to the tile on the TileSet occlusion layer with index layer_id.

---

float get_collision_polygon_one_way_margin(layer_id: int, polygon_index: int) const 

Returns the one-way margin (for one-way platforms) of the polygon at index polygon_index for TileSet physics layer with index layer_id.

---

PackedVector2Array get_collision_polygon_points(layer_id: int, polygon_index: int) const 

Returns the points of the polygon at index polygon_index for TileSet physics layer with index layer_id.

---

int get_collision_polygons_count(layer_id: int) const 

Returns how many polygons the tile has for TileSet physics layer with index layer_id.

---

float get_constant_angular_velocity(layer_id: int) const 

Returns the constant angular velocity applied to objects colliding with this tile.

---

Vector2 get_constant_linear_velocity(layer_id: int) const 

Returns the constant linear velocity applied to objects colliding with this tile.

---

Variant get_custom_data(layer_name: String) const 

Returns the custom data value for custom data layer named layer_name. To check if a custom data layer exists, use has_custom_data().

---

Variant get_custom_data_by_layer_id(layer_id: int) const 

Returns the custom data value for custom data layer with index layer_id.

---

NavigationPolygon get_navigation_polygon(layer_id: int, flip_h: bool = false, flip_v: bool = false, transpose: bool = false) const 

Returns the navigation polygon of the tile for the TileSet navigation layer with index layer_id.

flip_h, flip_v, and transpose allow transforming the returned polygon.

---

OccluderPolygon2D get_occluder(layer_id: int, flip_h: bool = false, flip_v: bool = false, transpose: bool = false) const 

Deprecated: Use get_occluder_polygon() instead.

Returns the occluder polygon of the tile for the TileSet occlusion layer with index layer_id.

flip_h, flip_v, and transpose allow transforming the returned polygon.

---

OccluderPolygon2D get_occluder_polygon(layer_id: int, polygon_index: int, flip_h: bool = false, flip_v: bool = false, transpose: bool = false) const 

Returns the occluder polygon at index polygon_index from the TileSet occlusion layer with index layer_id.

The flip_h, flip_v, and transpose parameters can be true to transform the returned polygon.

---

int get_occluder_polygons_count(layer_id: int) const 

Returns the number of occluder polygons of the tile in the TileSet occlusion layer with index layer_id.

---

int get_terrain_peering_bit(peering_bit: CellNeighbor) const 

Returns the tile's terrain bit for the given peering_bit direction. To check that a direction is valid, use is_valid_terrain_peering_bit().

---

bool has_custom_data(layer_name: String) const 

Returns whether there exists a custom data layer named layer_name.

---

bool is_collision_polygon_one_way(layer_id: int, polygon_index: int) const 

Returns whether one-way collisions are enabled for the polygon at index polygon_index for TileSet physics layer with index layer_id.

---

bool is_valid_terrain_peering_bit(peering_bit: CellNeighbor) const 

Returns whether the given peering_bit direction is valid for this tile.

---

void remove_collision_polygon(layer_id: int, polygon_index: int) 

Removes the polygon at index polygon_index for TileSet physics layer with index layer_id.

---

void remove_occluder_polygon(layer_id: int, polygon_index: int) 

Removes the polygon at index polygon_index for TileSet occlusion layer with index layer_id.

---

void set_collision_polygon_one_way(layer_id: int, polygon_index: int, one_way: bool) 

Enables/disables one-way collisions on the polygon at index polygon_index for TileSet physics layer with index layer_id.

---

void set_collision_polygon_one_way_margin(layer_id: int, polygon_index: int, one_way_margin: float) 

Sets the one-way margin (for one-way platforms) of the polygon at index polygon_index for TileSet physics layer with index layer_id.

---

void set_collision_polygon_points(layer_id: int, polygon_index: int, polygon: PackedVector2Array) 

Sets the points of the polygon at index polygon_index for TileSet physics layer with index layer_id.

---

void set_collision_polygons_count(layer_id: int, polygons_count: int) 

Sets the polygons count for TileSet physics layer with index layer_id.

---

void set_constant_angular_velocity(layer_id: int, velocity: float) 

Sets the constant angular velocity. This does not rotate the tile. This angular velocity is applied to objects colliding with this tile.

---

void set_constant_linear_velocity(layer_id: int, velocity: Vector2) 

Sets the constant linear velocity. This does not move the tile. This linear velocity is applied to objects colliding with this tile. This is useful to create conveyor belts.

---

void set_custom_data(layer_name: String, value: Variant) 

Sets the tile's custom data value for the TileSet custom data layer with name layer_name.

---

void set_custom_data_by_layer_id(layer_id: int, value: Variant) 

Sets the tile's custom data value for the TileSet custom data layer with index layer_id.

---

void set_navigation_polygon(layer_id: int, navigation_polygon: NavigationPolygon) 

Sets the navigation polygon for the TileSet navigation layer with index layer_id.

---

void set_occluder(layer_id: int, occluder_polygon: OccluderPolygon2D) 

Deprecated: Use set_occluder_polygon() instead.

Sets the occluder for the TileSet occlusion layer with index layer_id.

---

void set_occluder_polygon(layer_id: int, polygon_index: int, polygon: OccluderPolygon2D) 

Sets the occluder for polygon with index polygon_index in the TileSet occlusion layer with index layer_id.

---

void set_occluder_polygons_count(layer_id: int, polygons_count: int) 

Sets the occluder polygon count in the TileSet occlusion layer with index layer_id.

---

void set_terrain_peering_bit(peering_bit: CellNeighbor, terrain: int) 

Sets the tile's terrain bit for the given peering_bit direction. To check that a direction is valid, use is_valid_terrain_peering_bit().
# Time

Inherits: Object

A singleton for working with time data.

## Description

The Time singleton allows converting time between various formats and also getting time information from the system.

This class conforms with as many of the ISO 8601 standards as possible. All dates follow the Proleptic Gregorian calendar. As such, the day before 1582-10-15 is 1582-10-14, not 1582-10-04. The year before 1 AD (aka 1 BC) is number 0, with the year before that (2 BC) being -1, etc.

Conversion methods assume "the same timezone", and do not handle timezone conversions or DST automatically. Leap seconds are also not handled, they must be done manually if desired. Suffixes such as "Z" are not handled, you need to strip them away manually.

When getting time information from the system, the time can either be in the local timezone or UTC depending on the utc parameter. However, the get_unix_time_from_system() method always uses UTC as it returns the seconds passed since the Unix epoch [https://en.wikipedia.org/wiki/Unix_time].

Important: The _from_system methods use the system clock that the user can manually set. Never use this method for precise time calculation since its results are subject to automatic adjustments by the user or the operating system. Always use get_ticks_usec() or get_ticks_msec() for precise time calculation instead, since they are guaranteed to be monotonic (i.e. never decrease).

## Methods

Dictionary | get_date_dict_from_system(utc: bool = false) const
Dictionary | get_date_dict_from_unix_time(unix_time_val: int) const
String | get_date_string_from_system(utc: bool = false) const
String | get_date_string_from_unix_time(unix_time_val: int) const
Dictionary | get_datetime_dict_from_datetime_string(datetime: String, weekday: bool) const
Dictionary | get_datetime_dict_from_system(utc: bool = false) const
Dictionary | get_datetime_dict_from_unix_time(unix_time_val: int) const
String | get_datetime_string_from_datetime_dict(datetime: Dictionary, use_space: bool) const
String | get_datetime_string_from_system(utc: bool = false, use_space: bool = false) const
String | get_datetime_string_from_unix_time(unix_time_val: int, use_space: bool = false) const
String | get_offset_string_from_offset_minutes(offset_minutes: int) const
int | get_ticks_msec() const
int | get_ticks_usec() const
Dictionary | get_time_dict_from_system(utc: bool = false) const
Dictionary | get_time_dict_from_unix_time(unix_time_val: int) const
String | get_time_string_from_system(utc: bool = false) const
String | get_time_string_from_unix_time(unix_time_val: int) const
Dictionary | get_time_zone_from_system() const
int | get_unix_time_from_datetime_dict(datetime: Dictionary) const
int | get_unix_time_from_datetime_string(datetime: String) const
float | get_unix_time_from_system() const

---

## Enumerations

enum Month
Month MONTH_JANUARY = 1

The month of January, represented numerically as 01.

Month MONTH_FEBRUARY = 2

The month of February, represented numerically as 02.

Month MONTH_MARCH = 3

The month of March, represented numerically as 03.

Month MONTH_APRIL = 4

The month of April, represented numerically as 04.

Month MONTH_MAY = 5

The month of May, represented numerically as 05.

Month MONTH_JUNE = 6

The month of June, represented numerically as 06.

Month MONTH_JULY = 7

The month of July, represented numerically as 07.

Month MONTH_AUGUST = 8

The month of August, represented numerically as 08.

Month MONTH_SEPTEMBER = 9

The month of September, represented numerically as 09.

Month MONTH_OCTOBER = 10

The month of October, represented numerically as 10.

Month MONTH_NOVEMBER = 11

The month of November, represented numerically as 11.

Month MONTH_DECEMBER = 12

The month of December, represented numerically as 12.

---

enum Weekday
Weekday WEEKDAY_SUNDAY = 0

The day of the week Sunday, represented numerically as 0.

Weekday WEEKDAY_MONDAY = 1

The day of the week Monday, represented numerically as 1.

Weekday WEEKDAY_TUESDAY = 2

The day of the week Tuesday, represented numerically as 2.

Weekday WEEKDAY_WEDNESDAY = 3

The day of the week Wednesday, represented numerically as 3.

Weekday WEEKDAY_THURSDAY = 4

The day of the week Thursday, represented numerically as 4.

Weekday WEEKDAY_FRIDAY = 5

The day of the week Friday, represented numerically as 5.

Weekday WEEKDAY_SATURDAY = 6

The day of the week Saturday, represented numerically as 6.

---

## Method Descriptions

Dictionary get_date_dict_from_system(utc: bool = false) const 

Returns the current date as a dictionary of keys: year, month, day, and weekday.

The returned values are in the system's local time when utc is false, otherwise they are in UTC.

---

Dictionary get_date_dict_from_unix_time(unix_time_val: int) const 

Converts the given Unix timestamp to a dictionary of keys: year, month, day, and weekday.

---

String get_date_string_from_system(utc: bool = false) const 

Returns the current date as an ISO 8601 date string (YYYY-MM-DD).

The returned values are in the system's local time when utc is false, otherwise they are in UTC.

---

String get_date_string_from_unix_time(unix_time_val: int) const 

Converts the given Unix timestamp to an ISO 8601 date string (YYYY-MM-DD).

---

Dictionary get_datetime_dict_from_datetime_string(datetime: String, weekday: bool) const 

Converts the given ISO 8601 date and time string (YYYY-MM-DDTHH:MM:SS) to a dictionary of keys: year, month, day, weekday, hour, minute, and second.

If weekday is false, then the weekday entry is excluded (the calculation is relatively expensive).

Note: Any decimal fraction in the time string will be ignored silently.

---

Dictionary get_datetime_dict_from_system(utc: bool = false) const 

Returns the current date as a dictionary of keys: year, month, day, weekday, hour, minute, second, and dst (Daylight Savings Time).

---

Dictionary get_datetime_dict_from_unix_time(unix_time_val: int) const 

Converts the given Unix timestamp to a dictionary of keys: year, month, day, weekday, hour, minute, and second.

The returned Dictionary's values will be the same as the get_datetime_dict_from_system() if the Unix timestamp is the current time, with the exception of Daylight Savings Time as it cannot be determined from the epoch.

---

String get_datetime_string_from_datetime_dict(datetime: Dictionary, use_space: bool) const 

Converts the given dictionary of keys to an ISO 8601 date and time string (YYYY-MM-DDTHH:MM:SS).

The given dictionary can be populated with the following keys: year, month, day, hour, minute, and second. Any other entries (including dst) are ignored.

If the dictionary is empty, 0 is returned. If some keys are omitted, they default to the equivalent values for the Unix epoch timestamp 0 (1970-01-01 at 00:00:00).

If use_space is true, the date and time bits are separated by an empty space character instead of the letter T.

---

String get_datetime_string_from_system(utc: bool = false, use_space: bool = false) const 

Returns the current date and time as an ISO 8601 date and time string (YYYY-MM-DDTHH:MM:SS).

The returned values are in the system's local time when utc is false, otherwise they are in UTC.

If use_space is true, the date and time bits are separated by an empty space character instead of the letter T.

---

String get_datetime_string_from_unix_time(unix_time_val: int, use_space: bool = false) const 

Converts the given Unix timestamp to an ISO 8601 date and time string (YYYY-MM-DDTHH:MM:SS).

If use_space is true, the date and time bits are separated by an empty space character instead of the letter T.

---

String get_offset_string_from_offset_minutes(offset_minutes: int) const 

Converts the given timezone offset in minutes to a timezone offset string. For example, -480 returns "-08:00", 345 returns "+05:45", and 0 returns "+00:00".

---

int get_ticks_msec() const 

Returns the amount of time passed in milliseconds since the engine started.

Will always be positive or 0 and uses a 64-bit value (it will wrap after roughly 500 million years).

---

int get_ticks_usec() const 

Returns the amount of time passed in microseconds since the engine started.

Will always be positive or 0 and uses a 64-bit value (it will wrap after roughly half a million years).

---

Dictionary get_time_dict_from_system(utc: bool = false) const 

Returns the current time as a dictionary of keys: hour, minute, and second.

The returned values are in the system's local time when utc is false, otherwise they are in UTC.

---

Dictionary get_time_dict_from_unix_time(unix_time_val: int) const 

Converts the given time to a dictionary of keys: hour, minute, and second.

---

String get_time_string_from_system(utc: bool = false) const 

Returns the current time as an ISO 8601 time string (HH:MM:SS).

The returned values are in the system's local time when utc is false, otherwise they are in UTC.

---

String get_time_string_from_unix_time(unix_time_val: int) const 

Converts the given Unix timestamp to an ISO 8601 time string (HH:MM:SS).

---

Dictionary get_time_zone_from_system() const 

Returns the current time zone as a dictionary of keys: bias and name.

- bias is the offset from UTC in minutes, since not all time zones are multiples of an hour from UTC.
- name is the localized name of the time zone, according to the OS locale settings of the current user.

---

int get_unix_time_from_datetime_dict(datetime: Dictionary) const 

Converts a dictionary of time values to a Unix timestamp.

The given dictionary can be populated with the following keys: year, month, day, hour, minute, and second. Any other entries (including dst) are ignored.

If the dictionary is empty, 0 is returned. If some keys are omitted, they default to the equivalent values for the Unix epoch timestamp 0 (1970-01-01 at 00:00:00).

You can pass the output from get_datetime_dict_from_unix_time() directly into this function and get the same as what was put in.

Note: Unix timestamps are often in UTC. This method does not do any timezone conversion, so the timestamp will be in the same timezone as the given datetime dictionary.

---

int get_unix_time_from_datetime_string(datetime: String) const 

Converts the given ISO 8601 date and/or time string to a Unix timestamp. The string can contain a date only, a time only, or both.

Note: Unix timestamps are often in UTC. This method does not do any timezone conversion, so the timestamp will be in the same timezone as the given datetime string.

Note: Any decimal fraction in the time string will be ignored silently.

---

float get_unix_time_from_system() const 

Returns the current Unix timestamp in seconds based on the system time in UTC. This method is implemented by the operating system and always returns the time in UTC. The Unix timestamp is the number of seconds passed since 1970-01-01 at 00:00:00, the Unix epoch [https://en.wikipedia.org/wiki/Unix_time].

Note: Unlike other methods that use integer timestamps, this method returns the timestamp as a float for sub-second precision.
# TLSOptions

Inherits: RefCounted < Object

TLS configuration for clients and servers.

## Description

TLSOptions abstracts the configuration options for the StreamPeerTLS and PacketPeerDTLS classes.

Objects of this class cannot be instantiated directly, and one of the static methods client(), client_unsafe(), or server() should be used instead.

```
# Create a TLS client configuration which uses our custom trusted CA chain.
var client_trusted_cas = load("res://my_trusted_cas.crt")
var client_tls_options = TLSOptions.client(client_trusted_cas)
# Create a TLS server configuration.
var server_certs = load("res://my_server_cas.crt")
var server_key = load("res://my_server_key.key")
var server_tls_options = TLSOptions.server(server_key, server_certs)
```

## Methods

TLSOptions | client(trusted_chain: X509Certificate = null, common_name_override: String = "") static
TLSOptions | client_unsafe(trusted_chain: X509Certificate = null) static
String | get_common_name_override() const
X509Certificate | get_own_certificate() const
CryptoKey | get_private_key() const
X509Certificate | get_trusted_ca_chain() const
bool | is_server() const
bool | is_unsafe_client() const
TLSOptions | server(key: CryptoKey, certificate: X509Certificate) static

---

## Method Descriptions

TLSOptions client(trusted_chain: X509Certificate = null, common_name_override: String = "") static 

Creates a TLS client configuration which validates certificates and their common names (fully qualified domain names).

You can specify a custom trusted_chain of certification authorities (the default CA list will be used if null), and optionally provide a common_name_override if you expect the certificate to have a common name other than the server FQDN.

Note: On the Web platform, TLS verification is always enforced against the CA list of the web browser. This is considered a security feature.

---

TLSOptions client_unsafe(trusted_chain: X509Certificate = null) static 

Creates an unsafe TLS client configuration where certificate validation is optional. You can optionally provide a valid trusted_chain, but the common name of the certificates will never be checked. Using this configuration for purposes other than testing is not recommended.

Note: On the Web platform, TLS verification is always enforced against the CA list of the web browser. This is considered a security feature.

---

String get_common_name_override() const 

Returns the common name (domain name) override specified when creating with client().

---

X509Certificate get_own_certificate() const 

Returns the X509Certificate specified when creating with server().

---

CryptoKey get_private_key() const 

Returns the CryptoKey specified when creating with server().

---

X509Certificate get_trusted_ca_chain() const 

Returns the CA X509Certificate chain specified when creating with client() or client_unsafe().

---

bool is_server() const 

Returns true if created with server(), false otherwise.

---

bool is_unsafe_client() const 

Returns true if created with client_unsafe(), false otherwise.

---

TLSOptions server(key: CryptoKey, certificate: X509Certificate) static 

Creates a TLS server configuration using the provided key and certificate.

Note: The certificate should include the full certificate chain up to the signing CA (certificates file can be concatenated using a general purpose text editor).
# TranslationDomain

Inherits: RefCounted < Object

A self-contained collection of Translation resources.

## Description

TranslationDomain is a self-contained collection of Translation resources. Translations can be added to or removed from it.

If you're working with the main translation domain, it is more convenient to use the wrap methods on TranslationServer.

## Properties

bool | enabled | true
bool | pseudolocalization_accents_enabled | true
bool | pseudolocalization_double_vowels_enabled | false
bool | pseudolocalization_enabled | false
float | pseudolocalization_expansion_ratio | 0.0
bool | pseudolocalization_fake_bidi_enabled | false
bool | pseudolocalization_override_enabled | false
String | pseudolocalization_prefix | "["
bool | pseudolocalization_skip_placeholders_enabled | true
String | pseudolocalization_suffix | "]"

## Methods

void | add_translation(translation: Translation)
void | clear()
Array[Translation] | find_translations(locale: String, exact: bool) const
String | get_locale_override() const
Translation | get_translation_object(locale: String) const
Array[Translation] | get_translations() const
bool | has_translation(translation: Translation) const
bool | has_translation_for_locale(locale: String, exact: bool) const
StringName | pseudolocalize(message: StringName) const
void | remove_translation(translation: Translation)
void | set_locale_override(locale: String)
StringName | translate(message: StringName, context: StringName = &"") const
StringName | translate_plural(message: StringName, message_plural: StringName, n: int, context: StringName = &"") const

---

## Property Descriptions

bool enabled = true 

- void set_enabled(value: bool)
- bool is_enabled()

If true, translation is enabled. Otherwise, translate() and translate_plural() will return the input message unchanged regardless of the current locale.

---

bool pseudolocalization_accents_enabled = true 

- void set_pseudolocalization_accents_enabled(value: bool)
- bool is_pseudolocalization_accents_enabled()

Replace all characters with their accented variants during pseudolocalization.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

bool pseudolocalization_double_vowels_enabled = false 

- void set_pseudolocalization_double_vowels_enabled(value: bool)
- bool is_pseudolocalization_double_vowels_enabled()

Double vowels in strings during pseudolocalization to simulate the lengthening of text due to localization.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

bool pseudolocalization_enabled = false 

- void set_pseudolocalization_enabled(value: bool)
- bool is_pseudolocalization_enabled()

If true, enables pseudolocalization for the project. This can be used to spot untranslatable strings or layout issues that may occur once the project is localized to languages that have longer strings than the source language.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

float pseudolocalization_expansion_ratio = 0.0 

- void set_pseudolocalization_expansion_ratio(value: float)
- float get_pseudolocalization_expansion_ratio()

The expansion ratio to use during pseudolocalization. A value of 0.3 is sufficient for most practical purposes, and will increase the length of each string by 30%.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

bool pseudolocalization_fake_bidi_enabled = false 

- void set_pseudolocalization_fake_bidi_enabled(value: bool)
- bool is_pseudolocalization_fake_bidi_enabled()

If true, emulate bidirectional (right-to-left) text when pseudolocalization is enabled. This can be used to spot issues with RTL layout and UI mirroring that will crop up if the project is localized to RTL languages such as Arabic or Hebrew.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

bool pseudolocalization_override_enabled = false 

- void set_pseudolocalization_override_enabled(value: bool)
- bool is_pseudolocalization_override_enabled()

Replace all characters in the string with *. Useful for finding non-localizable strings.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

String pseudolocalization_prefix = "[" 

- void set_pseudolocalization_prefix(value: String)
- String get_pseudolocalization_prefix()

Prefix that will be prepended to the pseudolocalized string.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

bool pseudolocalization_skip_placeholders_enabled = true 

- void set_pseudolocalization_skip_placeholders_enabled(value: bool)
- bool is_pseudolocalization_skip_placeholders_enabled()

Skip placeholders for string formatting like %s or %f during pseudolocalization. Useful to identify strings which need additional control characters to display correctly.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

String pseudolocalization_suffix = "]" 

- void set_pseudolocalization_suffix(value: String)
- String get_pseudolocalization_suffix()

Suffix that will be appended to the pseudolocalized string.

Note: Updating this property does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED notification manually after you have finished modifying pseudolocalization related options.

---

## Method Descriptions

void add_translation(translation: Translation) 

Adds a translation.

---

void clear() 

Removes all translations.

---

Array[Translation] find_translations(locale: String, exact: bool) const 

Returns the Translation instances that match locale (see TranslationServer.compare_locales()). If exact is true, only instances whose locale exactly equals locale will be returned.

---

String get_locale_override() const 

Returns the locale override of the domain. Returns an empty string if locale override is disabled.

---

Translation get_translation_object(locale: String) const 

Deprecated: Use find_translations() instead.

Returns the Translation instance that best matches locale. Returns null if there are no matches.

---

Array[Translation] get_translations() const 

Returns all available Translation instances as added by add_translation().

---

bool has_translation(translation: Translation) const 

Returns true if this translation domain contains the given translation.

---

bool has_translation_for_locale(locale: String, exact: bool) const 

Returns true if there are any Translation instances that match locale (see TranslationServer.compare_locales()). If exact is true, only instances whose locale exactly equals locale are considered.

---

StringName pseudolocalize(message: StringName) const 

Returns the pseudolocalized string based on the message passed in.

---

void remove_translation(translation: Translation) 

Removes the given translation.

---

void set_locale_override(locale: String) 

Sets the locale override of the domain.

If locale is an empty string, locale override is disabled. Otherwise, locale will be standardized to match known locales (e.g. en-US would be matched to en_US).

Note: Calling this method does not automatically update texts in the scene tree. Please propagate the MainLoop.NOTIFICATION_TRANSLATION_CHANGED signal manually.

---

StringName translate(message: StringName, context: StringName = &"") const 

Returns the current locale's translation for the given message and context.

---

StringName translate_plural(message: StringName, message_plural: StringName, n: int, context: StringName = &"") const 

Returns the current locale's translation for the given message, plural message and context.

The number n is the number or quantity of the plural object. It will be used to guide the translation system to fetch the correct plural form for the selected language.
# TranslationServer

Inherits: Object

The server responsible for language translations.

## Description

The translation server is the API backend that manages all language translations.

Translations are stored in TranslationDomains, which can be accessed by name. The most commonly used translation domain is the main translation domain. It always exists and can be accessed using an empty StringName. The translation server provides wrapper methods for accessing the main translation domain directly, without having to fetch the translation domain first. Custom translation domains are mainly for advanced usages like editor plugins. Names starting with godot. are reserved for engine internals.

## Tutorials

- Internationalizing games
- Locales

## Properties

bool | pseudolocalization_enabled | false

## Methods

void | add_translation(translation: Translation)
void | clear()
int | compare_locales(locale_a: String, locale_b: String) const
Array[Translation] | find_translations(locale: String, exact: bool) const
String | format_number(number: String, locale: String) const
PackedStringArray | get_all_countries() const
PackedStringArray | get_all_languages() const
PackedStringArray | get_all_scripts() const
String | get_country_name(country: String) const
String | get_language_name(language: String) const
PackedStringArray | get_loaded_locales() const
String | get_locale() const
String | get_locale_name(locale: String) const
TranslationDomain | get_or_add_domain(domain: StringName)
String | get_percent_sign(locale: String) const
String | get_plural_rules(locale: String) const
String | get_script_name(script: String) const
String | get_tool_locale()
Translation | get_translation_object(locale: String)
Array[Translation] | get_translations() const
bool | has_domain(domain: StringName) const
bool | has_translation(translation: Translation) const
bool | has_translation_for_locale(locale: String, exact: bool) const
String | parse_number(number: String, locale: String) const
StringName | pseudolocalize(message: StringName) const
void | reload_pseudolocalization()
void | remove_domain(domain: StringName)
void | remove_translation(translation: Translation)
void | set_locale(locale: String)
String | standardize_locale(locale: String, add_defaults: bool = false) const
StringName | translate(message: StringName, context: StringName = &"") const
StringName | translate_plural(message: StringName, plural_message: StringName, n: int, context: StringName = &"") const

---

## Property Descriptions

bool pseudolocalization_enabled = false 

- void set_pseudolocalization_enabled(value: bool)
- bool is_pseudolocalization_enabled()

If true, enables the use of pseudolocalization on the main translation domain. See ProjectSettings.internationalization/pseudolocalization/use_pseudolocalization for details.

---

## Method Descriptions

void add_translation(translation: Translation) 

Adds a translation to the main translation domain.

---

void clear() 

Removes all translations from the main translation domain.

---

int compare_locales(locale_a: String, locale_b: String) const 

Compares two locales and returns a similarity score between 0 (no match) and 10 (full match).

---

Array[Translation] find_translations(locale: String, exact: bool) const 

Returns the Translation instances in the main translation domain that match locale (see compare_locales()). If exact is true, only instances whose locale exactly equals locale will be returned.

---

String format_number(number: String, locale: String) const 

Converts a number from Western Arabic (0..9) to the numeral system used in the given locale.

---

PackedStringArray get_all_countries() const 

Returns an array of known country codes.

---

PackedStringArray get_all_languages() const 

Returns array of known language codes.

---

PackedStringArray get_all_scripts() const 

Returns an array of known script codes.

---

String get_country_name(country: String) const 

Returns a readable country name for the country code.

---

String get_language_name(language: String) const 

Returns a readable language name for the language code.

---

PackedStringArray get_loaded_locales() const 

Returns an array of all loaded locales of the project.

---

String get_locale() const 

Returns the current locale of the project.

See also OS.get_locale() and OS.get_locale_language() to query the locale of the user system.

---

String get_locale_name(locale: String) const 

Returns a locale's language and its variant (e.g. "en_US" would return "English (United States)").

---

TranslationDomain get_or_add_domain(domain: StringName) 

Returns the translation domain with the specified name. An empty translation domain will be created and added if it does not exist.

---

String get_percent_sign(locale: String) const 

Returns the percent sign used in the given locale.

---

String get_plural_rules(locale: String) const 

Returns the default plural rules for the locale.

---

String get_script_name(script: String) const 

Returns a readable script name for the script code.

---

String get_tool_locale() 

Returns the current locale of the editor.

Note: When called from an exported project returns the same value as get_locale().

---

Translation get_translation_object(locale: String) 

Deprecated: Use find_translations() instead.

Returns the Translation instance that best matches locale in the main translation domain. Returns null if there are no matches.

---

Array[Translation] get_translations() const 

Returns all available Translation instances in the main translation domain as added by add_translation().

---

bool has_domain(domain: StringName) const 

Returns true if a translation domain with the specified name exists.

---

bool has_translation(translation: Translation) const 

Returns true if the main translation domain contains the given translation.

---

bool has_translation_for_locale(locale: String, exact: bool) const 

Returns true if there are any Translation instances in the main translation domain that match locale (see compare_locales()). If exact is true, only instances whose locale exactly equals locale are considered.

---

String parse_number(number: String, locale: String) const 

Converts number from the numeral system used in the given locale to Western Arabic (0..9).

---

StringName pseudolocalize(message: StringName) const 

Returns the pseudolocalized string based on the message passed in.

Note: This method always uses the main translation domain.

---

void reload_pseudolocalization() 

Reparses the pseudolocalization options and reloads the translation for the main translation domain.

---

void remove_domain(domain: StringName) 

Removes the translation domain with the specified name.

Note: Trying to remove the main translation domain is an error.

---

void remove_translation(translation: Translation) 

Removes the given translation from the main translation domain.

---

void set_locale(locale: String) 

Sets the locale of the project. The locale string will be standardized to match known locales (e.g. en-US would be matched to en_US).

If translations have been loaded beforehand for the new locale, they will be applied.

---

String standardize_locale(locale: String, add_defaults: bool = false) const 

Returns a locale string standardized to match known locales (e.g. en-US would be matched to en_US). If add_defaults is true, the locale may have a default script or country added.

---

StringName translate(message: StringName, context: StringName = &"") const 

Returns the current locale's translation for the given message and context.

Note: This method always uses the main translation domain.

---

StringName translate_plural(message: StringName, plural_message: StringName, n: int, context: StringName = &"") const 

Returns the current locale's translation for the given message, plural message and context.

The number n is the number or quantity of the plural object. It will be used to guide the translation system to fetch the correct plural form for the selected language.

Note: This method always uses the main translation domain.
# TreeItem

Inherits: Object

An internal control for a single item inside Tree.

## Description

A single item of a Tree control. It can contain other TreeItems as children, which allows it to create a hierarchy. It can also contain text and buttons. TreeItem is not a Node, it is internal to the Tree.

To create a TreeItem, use Tree.create_item() or create_child(). To remove a TreeItem, use Object.free().

Note: The ID values used for buttons are 32-bit, unlike int which is always 64-bit. They go from -2147483648 to 2147483647.

## Properties

bool | collapsed
int | custom_minimum_height
bool | disable_folding
bool | visible

## Methods

void | add_button(column: int, button: Texture2D, id: int = -1, disabled: bool = false, tooltip_text: String = "", description: String = "")
void | add_child(child: TreeItem)
void | call_recursive(method: StringName, ...) vararg
void | clear_buttons()
void | clear_custom_bg_color(column: int)
void | clear_custom_color(column: int)
TreeItem | create_child(index: int = -1)
void | deselect(column: int)
void | erase_button(column: int, button_index: int)
AutoTranslateMode | get_auto_translate_mode(column: int) const
AutowrapMode | get_autowrap_mode(column: int) const
BitField[LineBreakFlag] | get_autowrap_trim_flags(column: int) const
Texture2D | get_button(column: int, button_index: int) const
int | get_button_by_id(column: int, id: int) const
Color | get_button_color(column: int, id: int) const
int | get_button_count(column: int) const
int | get_button_id(column: int, button_index: int) const
String | get_button_tooltip_text(column: int, button_index: int) const
TreeCellMode | get_cell_mode(column: int) const
TreeItem | get_child(index: int)
int | get_child_count()
Array[TreeItem] | get_children()
Color | get_custom_bg_color(column: int) const
Color | get_custom_color(column: int) const
Callable | get_custom_draw_callback(column: int) const
Font | get_custom_font(column: int) const
int | get_custom_font_size(column: int) const
StyleBox | get_custom_stylebox(column: int) const
String | get_description(column: int) const
bool | get_expand_right(column: int) const
TreeItem | get_first_child() const
Texture2D | get_icon(column: int) const
int | get_icon_max_width(column: int) const
Color | get_icon_modulate(column: int) const
Texture2D | get_icon_overlay(column: int) const
Rect2 | get_icon_region(column: int) const
int | get_index()
String | get_language(column: int) const
Variant | get_metadata(column: int) const
TreeItem | get_next() const
TreeItem | get_next_in_tree(wrap: bool = false)
TreeItem | get_next_visible(wrap: bool = false)
TreeItem | get_parent() const
TreeItem | get_prev()
TreeItem | get_prev_in_tree(wrap: bool = false)
TreeItem | get_prev_visible(wrap: bool = false)
float | get_range(column: int) const
Dictionary | get_range_config(column: int)
StructuredTextParser | get_structured_text_bidi_override(column: int) const
Array | get_structured_text_bidi_override_options(column: int) const
String | get_suffix(column: int) const
String | get_text(column: int) const
HorizontalAlignment | get_text_alignment(column: int) const
TextDirection | get_text_direction(column: int) const
OverrunBehavior | get_text_overrun_behavior(column: int) const
String | get_tooltip_text(column: int) const
Tree | get_tree() const
bool | is_accepting_children() const
bool | is_any_collapsed(only_visible: bool = false)
bool | is_button_disabled(column: int, button_index: int) const
bool | is_checked(column: int) const
bool | is_custom_set_as_button(column: int) const
bool | is_edit_multiline(column: int) const
bool | is_editable(column: int)
bool | is_indeterminate(column: int) const
bool | is_selectable(column: int) const
bool | is_selected(column: int)
bool | is_visible_in_tree() const
void | move_after(item: TreeItem)
void | move_before(item: TreeItem)
void | propagate_check(column: int, emit_signal: bool = true)
void | remove_child(child: TreeItem)
void | select(column: int, set_as_cursor: bool = true)
void | set_accept_children(allowed: bool)
void | set_auto_translate_mode(column: int, mode: AutoTranslateMode)
void | set_autowrap_mode(column: int, autowrap_mode: AutowrapMode)
void | set_autowrap_trim_flags(column: int, flags: BitField[LineBreakFlag])
void | set_button(column: int, button_index: int, button: Texture2D)
void | set_button_color(column: int, button_index: int, color: Color)
void | set_button_description(column: int, button_index: int, description: String)
void | set_button_disabled(column: int, button_index: int, disabled: bool)
void | set_button_tooltip_text(column: int, button_index: int, tooltip: String)
void | set_cell_mode(column: int, mode: TreeCellMode)
void | set_checked(column: int, checked: bool)
void | set_collapsed_recursive(enable: bool)
void | set_custom_as_button(column: int, enable: bool)
void | set_custom_bg_color(column: int, color: Color, just_outline: bool = false)
void | set_custom_color(column: int, color: Color)
void | set_custom_draw(column: int, object: Object, callback: StringName)
void | set_custom_draw_callback(column: int, callback: Callable)
void | set_custom_font(column: int, font: Font)
void | set_custom_font_size(column: int, font_size: int)
void | set_custom_stylebox(column: int, stylebox: StyleBox)
void | set_description(column: int, description: String)
void | set_edit_multiline(column: int, multiline: bool)
void | set_editable(column: int, enabled: bool)
void | set_expand_right(column: int, enable: bool)
void | set_icon(column: int, texture: Texture2D)
void | set_icon_max_width(column: int, width: int)
void | set_icon_modulate(column: int, modulate: Color)
void | set_icon_overlay(column: int, texture: Texture2D)
void | set_icon_region(column: int, region: Rect2)
void | set_indeterminate(column: int, indeterminate: bool)
void | set_language(column: int, language: String)
void | set_metadata(column: int, meta: Variant)
void | set_range(column: int, value: float)
void | set_range_config(column: int, min: float, max: float, step: float, expr: bool = false)
void | set_selectable(column: int, selectable: bool)
void | set_structured_text_bidi_override(column: int, parser: StructuredTextParser)
void | set_structured_text_bidi_override_options(column: int, args: Array)
void | set_suffix(column: int, text: String)
void | set_text(column: int, text: String)
void | set_text_alignment(column: int, text_alignment: HorizontalAlignment)
void | set_text_direction(column: int, direction: TextDirection)
void | set_text_overrun_behavior(column: int, overrun_behavior: OverrunBehavior)
void | set_tooltip_text(column: int, tooltip: String)
void | uncollapse_tree()

---

## Enumerations

enum TreeCellMode
TreeCellMode CELL_MODE_STRING = 0

Cell shows a string label, optionally with an icon. When editable, the text can be edited using a LineEdit, or a TextEdit popup if set_edit_multiline() is used.

TreeCellMode CELL_MODE_CHECK = 1

Cell shows a checkbox, optionally with text and an icon. The checkbox can be pressed, released, or indeterminate (via set_indeterminate()). The checkbox can't be clicked unless the cell is editable.

TreeCellMode CELL_MODE_RANGE = 2

Cell shows a numeric range. When editable, it can be edited using a range slider. Use set_range() to set the value and set_range_config() to configure the range.

This cell can also be used in a text dropdown mode when you assign a text with set_text(). Separate options with a comma, e.g. "Option1,Option2,Option3".

TreeCellMode CELL_MODE_ICON = 3

Cell shows an icon. It can't be edited nor display text. The icon is always centered within the cell.

TreeCellMode CELL_MODE_CUSTOM = 4

Cell shows as a clickable button. It will display an arrow similar to OptionButton, but doesn't feature a dropdown (for that you can use CELL_MODE_RANGE). Clicking the button emits the Tree.item_edited signal. The button is flat by default, you can use set_custom_as_button() to display it with a StyleBox.

This mode also supports custom drawing using set_custom_draw_callback().

---

## Property Descriptions

bool collapsed 

- void set_collapsed(value: bool)
- bool is_collapsed()

If true, the TreeItem is collapsed.

---

int custom_minimum_height 

- void set_custom_minimum_height(value: int)
- int get_custom_minimum_height()

The custom minimum height.

---

bool disable_folding 

- void set_disable_folding(value: bool)
- bool is_folding_disabled()

If true, folding is disabled for this TreeItem.

---

bool visible 

- void set_visible(value: bool)
- bool is_visible()

If true, the TreeItem is visible (default).

Note that if a TreeItem is set to not be visible, none of its children will be visible either.

---

## Method Descriptions

void add_button(column: int, button: Texture2D, id: int = -1, disabled: bool = false, tooltip_text: String = "", description: String = "") 

Adds a button with Texture2D button to the end of the cell at column column. The id is used to identify the button in the according Tree.button_clicked signal and can be different from the buttons index. If not specified, the next available index is used, which may be retrieved by calling get_button_count() immediately before this method. Optionally, the button can be disabled and have a tooltip_text. description is used as the button description for assistive apps.

---

void add_child(child: TreeItem) 

Adds a previously unparented TreeItem as a direct child of this one. The child item must not be a part of any Tree or parented to any TreeItem. See also remove_child().

---

void call_recursive(method: StringName, ...) vararg 

Calls the method on the actual TreeItem and its children recursively. Pass parameters as a comma separated list.

---

void clear_buttons() 

Removes all buttons from all columns of this item.

---

void clear_custom_bg_color(column: int) 

Resets the background color for the given column to default.

---

void clear_custom_color(column: int) 

Resets the color for the given column to default.

---

TreeItem create_child(index: int = -1) 

Creates an item and adds it as a child.

The new item will be inserted as position index (the default value -1 means the last position), or it will be the last child if index is higher than the child count.

---

void deselect(column: int) 

Deselects the given column.

---

void erase_button(column: int, button_index: int) 

Removes the button at index button_index in column column.

---

AutoTranslateMode get_auto_translate_mode(column: int) const 

Returns the column's auto translate mode.

---

AutowrapMode get_autowrap_mode(column: int) const 

Returns the text autowrap mode in the given column. By default it is TextServer.AUTOWRAP_OFF.

---

BitField[LineBreakFlag] get_autowrap_trim_flags(column: int) const 

Returns the autowrap trim flags for the given column. By default, both TextServer.BREAK_TRIM_START_EDGE_SPACES and TextServer.BREAK_TRIM_END_EDGE_SPACES are enabled.

---

Texture2D get_button(column: int, button_index: int) const 

Returns the Texture2D of the button at index button_index in column column.

---

int get_button_by_id(column: int, id: int) const 

Returns the button index if there is a button with ID id in column column, otherwise returns -1.

---

Color get_button_color(column: int, id: int) const 

Returns the color of the button with ID id in column column. If the specified button does not exist, returns Color.BLACK.

---

int get_button_count(column: int) const 

Returns the number of buttons in column column.

---

int get_button_id(column: int, button_index: int) const 

Returns the ID for the button at index button_index in column column.

---

String get_button_tooltip_text(column: int, button_index: int) const 

Returns the tooltip text for the button at index button_index in column column.

---

TreeCellMode get_cell_mode(column: int) const 

Returns the column's cell mode.

---

TreeItem get_child(index: int) 

Returns a child item by its index (see get_child_count()). This method is often used for iterating all children of an item.

Negative indices access the children from the last one.

---

int get_child_count() 

Returns the number of child items.

---

Array[TreeItem] get_children() 

Returns an array of references to the item's children.

---

Color get_custom_bg_color(column: int) const 

Returns the custom background color of column column.

---

Color get_custom_color(column: int) const 

Returns the custom color of column column.

---

Callable get_custom_draw_callback(column: int) const 

Returns the custom callback of column column.

---

Font get_custom_font(column: int) const 

Returns custom font used to draw text in the column column.

---

int get_custom_font_size(column: int) const 

Returns custom font size used to draw text in the column column.

---

StyleBox get_custom_stylebox(column: int) const 

Returns the given column's custom StyleBox used to draw the background.

---

String get_description(column: int) const 

Returns the given column's description for assistive apps.

---

bool get_expand_right(column: int) const 

Returns true if expand_right is set.

---

TreeItem get_first_child() const 

Returns the TreeItem's first child.

---

Texture2D get_icon(column: int) const 

Returns the given column's icon Texture2D. Error if no icon is set.

---

int get_icon_max_width(column: int) const 

Returns the maximum allowed width of the icon in the given column.

---

Color get_icon_modulate(column: int) const 

Returns the Color modulating the column's icon.

---

Texture2D get_icon_overlay(column: int) const 

Returns the given column's icon overlay Texture2D.

---

Rect2 get_icon_region(column: int) const 

Returns the icon Texture2D region as Rect2.

---

int get_index() 

Returns the node's order in the tree. For example, if called on the first child item the position is 0.

---

String get_language(column: int) const 

Returns item's text language code.

---

Variant get_metadata(column: int) const 

Returns the metadata value that was set for the given column using set_metadata().

---

TreeItem get_next() const 

Returns the next sibling TreeItem in the tree or a null object if there is none.

---

TreeItem get_next_in_tree(wrap: bool = false) 

Returns the next TreeItem in the tree (in the context of a depth-first search) or a null object if there is none.

If wrap is enabled, the method will wrap around to the first element in the tree when called on the last element, otherwise it returns null.

---

TreeItem get_next_visible(wrap: bool = false) 

Returns the next visible TreeItem in the tree (in the context of a depth-first search) or a null object if there is none.

If wrap is enabled, the method will wrap around to the first visible element in the tree when called on the last visible element, otherwise it returns null.

---

TreeItem get_parent() const 

Returns the parent TreeItem or a null object if there is none.

---

TreeItem get_prev() 

Returns the previous sibling TreeItem in the tree or a null object if there is none.

---

TreeItem get_prev_in_tree(wrap: bool = false) 

Returns the previous TreeItem in the tree (in the context of a depth-first search) or a null object if there is none.

If wrap is enabled, the method will wrap around to the last element in the tree when called on the first visible element, otherwise it returns null.

---

TreeItem get_prev_visible(wrap: bool = false) 

Returns the previous visible sibling TreeItem in the tree (in the context of a depth-first search) or a null object if there is none.

If wrap is enabled, the method will wrap around to the last visible element in the tree when called on the first visible element, otherwise it returns null.

---

float get_range(column: int) const 

Returns the value of a CELL_MODE_RANGE column.

---

Dictionary get_range_config(column: int) 

Returns a dictionary containing the range parameters for a given column. The keys are "min", "max", "step", and "expr".

---

StructuredTextParser get_structured_text_bidi_override(column: int) const 

Returns the BiDi algorithm override set for this cell.

---

Array get_structured_text_bidi_override_options(column: int) const 

Returns the additional BiDi options set for this cell.

---

String get_suffix(column: int) const 

Gets the suffix string shown after the column value.

---

String get_text(column: int) const 

Returns the given column's text.

---

HorizontalAlignment get_text_alignment(column: int) const 

Returns the given column's text alignment.

---

TextDirection get_text_direction(column: int) const 

Returns item's text base writing direction.

---

OverrunBehavior get_text_overrun_behavior(column: int) const 

Returns the clipping behavior when the text exceeds the item's bounding rectangle in the given column. By default it is TextServer.OVERRUN_TRIM_ELLIPSIS.

---

String get_tooltip_text(column: int) const 

Returns the given column's tooltip text.

---

Tree get_tree() const 

Returns the Tree that owns this TreeItem.

---

bool is_accepting_children() const 

Returns true if this TreeItem is allowed to accept children.

---

bool is_any_collapsed(only_visible: bool = false) 

Returns true if this TreeItem, or any of its descendants, is collapsed.

If only_visible is true it ignores non-visible TreeItems.

---

bool is_button_disabled(column: int, button_index: int) const 

Returns true if the button at index button_index for the given column is disabled.

---

bool is_checked(column: int) const 

Returns true if the given column is checked.

---

bool is_custom_set_as_button(column: int) const 

Returns true if the cell was made into a button with set_custom_as_button().

---

bool is_edit_multiline(column: int) const 

Returns true if the given column is multiline editable.

---

bool is_editable(column: int) 

Returns true if the given column is editable.

---

bool is_indeterminate(column: int) const 

Returns true if the given column is indeterminate.

---

bool is_selectable(column: int) const 

Returns true if the given column is selectable.

---

bool is_selected(column: int) 

Returns true if the given column is selected.

---

bool is_visible_in_tree() const 

Returns true if visible is true and all its ancestors are also visible.

---

void move_after(item: TreeItem) 

Moves this TreeItem right after the given item.

Note: You can't move to the root or move the root.

---

void move_before(item: TreeItem) 

Moves this TreeItem right before the given item.

Note: You can't move to the root or move the root.

---

void propagate_check(column: int, emit_signal: bool = true) 

Propagates this item's checked status to its children and parents for the given column. It is possible to process the items affected by this method call by connecting to Tree.check_propagated_to_item. The order that the items affected will be processed is as follows: the item invoking this method, children of that item, and finally parents of that item. If emit_signal is false, then Tree.check_propagated_to_item will not be emitted.

---

void remove_child(child: TreeItem) 

Removes the given child TreeItem and all its children from the Tree. Note that it doesn't free the item from memory, so it can be reused later (see add_child()). To completely remove a TreeItem use Object.free().

Note: If you want to move a child from one Tree to another, then instead of removing and adding it manually you can use move_before() or move_after().

---

void select(column: int, set_as_cursor: bool = true) 

Selects the given column. If set_as_cursor is true, the Tree's cursor will be moved to this item (only matters if Tree.select_mode is set to Tree.SELECT_MULTI).

---

void set_accept_children(allowed: bool) 

Sets TreeItem's ability to accept children.

---

void set_auto_translate_mode(column: int, mode: AutoTranslateMode) 

Sets the given column's auto translate mode to mode.

All columns use Node.AUTO_TRANSLATE_MODE_INHERIT by default, which uses the same auto translate mode as the Tree itself.

---

void set_autowrap_mode(column: int, autowrap_mode: AutowrapMode) 

Sets the autowrap mode in the given column. If set to something other than TextServer.AUTOWRAP_OFF, the text gets wrapped inside the cell's bounding rectangle.

---

void set_autowrap_trim_flags(column: int, flags: BitField[LineBreakFlag]) 

Sets the autowrap trim flags for the given column. These flags control whether leading and trailing spaces are trimmed on wrapped lines. Set to 0 to disable all trimming.

---

void set_button(column: int, button_index: int, button: Texture2D) 

Sets the given column's button Texture2D at index button_index to button.

---

void set_button_color(column: int, button_index: int, color: Color) 

Sets the given column's button color at index button_index to color.

---

void set_button_description(column: int, button_index: int, description: String) 

Sets the given column's button description at index button_index for assistive apps.

---

void set_button_disabled(column: int, button_index: int, disabled: bool) 

If true, disables the button at index button_index in the given column.

---

void set_button_tooltip_text(column: int, button_index: int, tooltip: String) 

Sets the tooltip text for the button at index button_index in the given column.

---

void set_cell_mode(column: int, mode: TreeCellMode) 

Sets the given column's cell mode to mode. This determines how the cell is displayed and edited.

---

void set_checked(column: int, checked: bool) 

If checked is true, the given column is checked. Clears column's indeterminate status.

---

void set_collapsed_recursive(enable: bool) 

Collapses or uncollapses this TreeItem and all the descendants of this item.

---

void set_custom_as_button(column: int, enable: bool) 

Makes a cell with CELL_MODE_CUSTOM display as a non-flat button with a StyleBox.

---

void set_custom_bg_color(column: int, color: Color, just_outline: bool = false) 

Sets the given column's custom background color and whether to just use it as an outline.

Note: If a custom StyleBox is set, the background color will be drawn behind it.

---

void set_custom_color(column: int, color: Color) 

Sets the given column's custom color.

---

void set_custom_draw(column: int, object: Object, callback: StringName) 

Deprecated: Use set_custom_draw_callback() instead.

Sets the given column's custom draw callback to the callback method on object.

The method named callback should accept two arguments: the TreeItem that is drawn and its position and size as a Rect2.

---

void set_custom_draw_callback(column: int, callback: Callable) 

Sets the given column's custom draw callback. Use an empty Callable (Callable()) to clear the custom callback. The cell has to be in CELL_MODE_CUSTOM to use this feature.

The callback should accept two arguments: the TreeItem that is drawn and its position and size as a Rect2.

To draw custom content over the native style, please use Tree.get_custom_drawing_canvas_item().

---

void set_custom_font(column: int, font: Font) 

Sets custom font used to draw text in the given column.

---

void set_custom_font_size(column: int, font_size: int) 

Sets custom font size used to draw text in the given column.

---

void set_custom_stylebox(column: int, stylebox: StyleBox) 

Sets the given column's custom StyleBox used to draw the background.

Note: If a custom background color is set, the StyleBox will be drawn in front of it.

---

void set_description(column: int, description: String) 

Sets the given column's description for assistive apps.

---

void set_edit_multiline(column: int, multiline: bool) 

If multiline is true, the given column is multiline editable.

Note: This option only affects the type of control (LineEdit or TextEdit) that appears when editing the column. You can set multiline values with set_text() even if the column is not multiline editable.

---

void set_editable(column: int, enabled: bool) 

If enabled is true, the given column is editable.

---

void set_expand_right(column: int, enable: bool) 

If enable is true, the given column is expanded to the right.

---

void set_icon(column: int, texture: Texture2D) 

Sets the given cell's icon Texture2D. If the cell is in CELL_MODE_ICON mode, the icon is displayed in the center of the cell. Otherwise, the icon is displayed before the cell's text. CELL_MODE_RANGE does not display an icon.

---

void set_icon_max_width(column: int, width: int) 

Sets the maximum allowed width of the icon in the given column. This limit is applied on top of the default size of the icon and on top of Tree.icon_max_width. The height is adjusted according to the icon's ratio.

---

void set_icon_modulate(column: int, modulate: Color) 

Modulates the given column's icon with modulate.

---

void set_icon_overlay(column: int, texture: Texture2D) 

Sets the given cell's icon overlay Texture2D. The cell has to be in CELL_MODE_ICON mode, and icon has to be set. Overlay is drawn on top of icon, in the bottom left corner.

---

void set_icon_region(column: int, region: Rect2) 

Sets the given column's icon's texture region.

---

void set_indeterminate(column: int, indeterminate: bool) 

If indeterminate is true, the given column is marked indeterminate.

Note: If set true from false, then column is cleared of checked status.

---

void set_language(column: int, language: String) 

Sets the language code of the given column's text to language. This is used for line-breaking and text shaping algorithms. If language is empty, the current locale is used.

---

void set_metadata(column: int, meta: Variant) 

Sets the metadata value for the given column, which can be retrieved later using get_metadata(). This can be used, for example, to store a reference to the original data.

---

void set_range(column: int, value: float) 

Sets the value of a CELL_MODE_RANGE column.

---

void set_range_config(column: int, min: float, max: float, step: float, expr: bool = false) 

Sets the range of accepted values for a column. The column must be in the CELL_MODE_RANGE mode.

If expr is true, the edit mode slider will use an exponential scale as with Range.exp_edit.

---

void set_selectable(column: int, selectable: bool) 

If selectable is true, the given column is selectable.

---

void set_structured_text_bidi_override(column: int, parser: StructuredTextParser) 

Set BiDi algorithm override for the structured text. Has effect for cells that display text.

---

void set_structured_text_bidi_override_options(column: int, args: Array) 

Set additional options for BiDi override. Has effect for cells that display text.

---

void set_suffix(column: int, text: String) 

Sets a string to be shown after a column's value (for example, a unit abbreviation).

---

void set_text(column: int, text: String) 

Sets the given column's text value.

---

void set_text_alignment(column: int, text_alignment: HorizontalAlignment) 

Sets the given column's text alignment to text_alignment.

---

void set_text_direction(column: int, direction: TextDirection) 

Sets item's text base writing direction.

---

void set_text_overrun_behavior(column: int, overrun_behavior: OverrunBehavior) 

Sets the clipping behavior when the text exceeds the item's bounding rectangle in the given column.

---

void set_tooltip_text(column: int, tooltip: String) 

Sets the given column's tooltip text.

---

void uncollapse_tree() 

Uncollapses all TreeItems necessary to reveal this TreeItem, i.e. all ancestor TreeItems.
# TriangleMesh

Inherits: RefCounted < Object

Triangle geometry for efficient, physicsless intersection queries.

## Description

Creates a bounding volume hierarchy (BVH) tree structure around triangle geometry.

The triangle BVH tree can be used for efficient intersection queries without involving a physics engine.

For example, this can be used in editor tools to select objects with complex shapes based on the mouse cursor position.

Performance: Creating the BVH tree for complex geometry is a slow process and best done in a background thread.

## Methods

bool | create_from_faces(faces: PackedVector3Array)
PackedVector3Array | get_faces() const
Dictionary | intersect_ray(begin: Vector3, dir: Vector3) const
Dictionary | intersect_segment(begin: Vector3, end: Vector3) const

---

## Method Descriptions

bool create_from_faces(faces: PackedVector3Array) 

Creates the BVH tree from an array of faces. Each 3 vertices of the input faces array represent one triangle (face).

Returns true if the tree is successfully built, false otherwise.

---

PackedVector3Array get_faces() const 

Returns a copy of the geometry faces. Each 3 vertices of the array represent one triangle (face).

---

Dictionary intersect_ray(begin: Vector3, dir: Vector3) const 

Tests for intersection with a ray starting at begin and facing dir and extending toward infinity.

If an intersection with a triangle happens, returns a Dictionary with the following fields:

position: The position on the intersected triangle.

normal: The normal of the intersected triangle.

face_index: The index of the intersected triangle.

Returns an empty Dictionary if no intersection happens.

See also intersect_segment(), which is similar but uses a finite-length segment.

---

Dictionary intersect_segment(begin: Vector3, end: Vector3) const 

Tests for intersection with a segment going from begin to end.

If an intersection with a triangle happens returns a Dictionary with the following fields:

position: The position on the intersected triangle.

normal: The normal of the intersected triangle.

face_index: The index of the intersected triangle.

Returns an empty Dictionary if no intersection happens.

See also intersect_ray(), which is similar but uses an infinite-length ray.
# Tween

Inherits: RefCounted < Object

Lightweight object used for general-purpose animation via script, using Tweeners.

## Description

Tweens are mostly useful for animations requiring a numerical property to be interpolated over a range of values. The name tween comes from in-betweening, an animation technique where you specify keyframes and the computer interpolates the frames that appear between them. Animating something with a Tween is called tweening.

Tween is more suited than AnimationPlayer for animations where you don't know the final values in advance. For example, interpolating a dynamically-chosen camera zoom value is best done with a Tween; it would be difficult to do the same thing with an AnimationPlayer node. Tweens are also more light-weight than AnimationPlayer, so they are very much suited for simple animations or general tasks that don't require visual tweaking provided by the editor. They can be used in a "fire-and-forget" manner for some logic that normally would be done by code. You can e.g. make something shoot periodically by using a looped CallbackTweener with a delay.

A Tween can be created by using either SceneTree.create_tween() or Node.create_tween(). Tweens created manually (i.e. by using Tween.new()) are invalid and can't be used for tweening values.

A tween animation is created by adding Tweeners to the Tween object, using tween_property(), tween_interval(), tween_callback(), tween_method(), tween_subtween(), or tween_await():

```
var tween = get_tree().create_tween()
tween.tween_property($Sprite, "modulate", Color.RED, 1.0)
tween.tween_property($Sprite, "scale", Vector2(), 1.0)
tween.tween_callback($Sprite.queue_free)
```

```
Tween tween = GetTree().CreateTween();
tween.TweenProperty(GetNode("Sprite"), "modulate", Colors.Red, 1.0f);
tween.TweenProperty(GetNode("Sprite"), "scale", Vector2.Zero, 1.0f);
tween.TweenCallback(Callable.From(GetNode("Sprite").QueueFree));
```

This sequence will make the $Sprite node turn red, then shrink, before finally calling Node.queue_free() to free the sprite. Tweeners are executed one after another by default. This behavior can be changed using parallel() and set_parallel().

When a Tweener is created with one of the tween_* methods, a chained method call can be used to tweak the properties of this Tweener. For example, if you want to set a different transition type in the above example, you can use set_trans():

```
var tween = get_tree().create_tween()
tween.tween_property($Sprite, "modulate", Color.RED, 1.0).set_trans(Tween.TRANS_SINE)
tween.tween_property($Sprite, "scale", Vector2(), 1.0).set_trans(Tween.TRANS_BOUNCE)
tween.tween_callback($Sprite.queue_free)
```

```
Tween tween = GetTree().CreateTween();
tween.TweenProperty(GetNode("Sprite"), "modulate", Colors.Red, 1.0f).SetTrans(Tween.TransitionType.Sine);
tween.TweenProperty(GetNode("Sprite"), "scale", Vector2.Zero, 1.0f).SetTrans(Tween.TransitionType.Bounce);
tween.TweenCallback(Callable.From(GetNode("Sprite").QueueFree));
```

Most of the Tween methods can be chained this way too. In the following example the Tween is bound to the running script's node and a default transition is set for its Tweeners:

```
var tween = get_tree().create_tween().bind_node(self).set_trans(Tween.TRANS_ELASTIC)
tween.tween_property($Sprite, "modulate", Color.RED, 1.0)
tween.tween_property($Sprite, "scale", Vector2(), 1.0)
tween.tween_callback($Sprite.queue_free)
```

```
var tween = GetTree().CreateTween().BindNode(this).SetTrans(Tween.TransitionType.Elastic);
tween.TweenProperty(GetNode("Sprite"), "modulate", Colors.Red, 1.0f);
tween.TweenProperty(GetNode("Sprite"), "scale", Vector2.Zero, 1.0f);
tween.TweenCallback(Callable.From(GetNode("Sprite").QueueFree));
```

Another interesting use for Tweens is animating arbitrary sets of objects:

```
var tween = create_tween()
for sprite in get_children():
    tween.tween_property(sprite, "position", Vector2(0, 0), 1.0)
```

```
Tween tween = CreateTween();
foreach (Node sprite in GetChildren())
    tween.TweenProperty(sprite, "position", Vector2.Zero, 1.0f);
```

In the example above, all children of a node are moved one after another to position (0, 0).

You should avoid using more than one Tween per object's property. If two or more tweens animate one property at the same time, the last one created will take priority and assign the final value. If you want to interrupt and restart an animation, consider assigning the Tween to a variable:

```
var tween
func animate():
    if tween:
        tween.kill() # Abort the previous animation.
    tween = create_tween()
```

```
private Tween _tween;
public void Animate()
{
    if (_tween != null)
        _tween.Kill(); // Abort the previous animation
    _tween = CreateTween();
}
```

Some Tweeners use transitions and eases. The first accepts a TransitionType constant, and refers to the way the timing of the animation is handled (see easings.net [https://easings.net/] for some examples). The second accepts an EaseType constant, and controls where the trans_type is applied to the interpolation (in the beginning, the end, or both). If you don't know which transition and easing to pick, you can try different TransitionType constants with EASE_IN_OUT, and use the one that looks best.

Tween easing and transition types cheatsheet [https://raw.githubusercontent.com/godotengine/godot-docs/master/img/tween_cheatsheet.webp]

Note: Tweens are not designed to be reused and trying to do so results in an undefined behavior. Create a new Tween for each animation and every time you replay an animation from start. Keep in mind that Tweens start immediately, so only create a Tween when you want to start animating.

Note: The tween is processed after all of the nodes in the current frame, i.e. node's Node._process() method would be called before the tween (or Node._physics_process() depending on the value passed to set_process_mode()).

## Methods

Tween | bind_node(node: Node)
Tween | chain()
bool | custom_step(delta: float)
int | get_loops_left() const
float | get_total_elapsed_time() const
bool | has_tweeners() const
Variant | interpolate_value(initial_value: Variant, delta_value: Variant, elapsed_time: float, duration: float, trans_type: TransitionType, ease_type: EaseType) static
bool | is_running()
bool | is_valid()
void | kill()
Tween | parallel()
void | pause()
void | play()
Tween | set_ease(ease: EaseType)
Tween | set_ignore_time_scale(ignore: bool = true)
Tween | set_loops(loops: int = 0)
Tween | set_parallel(parallel: bool = true)
Tween | set_pause_mode(mode: TweenPauseMode)
Tween | set_process_mode(mode: TweenProcessMode)
Tween | set_speed_scale(speed: float)
Tween | set_trans(trans: TransitionType)
void | stop()
AwaitTweener | tween_await(signal: Signal)
CallbackTweener | tween_callback(callback: Callable)
IntervalTweener | tween_interval(time: float)
MethodTweener | tween_method(method: Callable, from: Variant, to: Variant, duration: float)
PropertyTweener | tween_property(object: Object, property: NodePath, final_val: Variant, duration: float)
SubtweenTweener | tween_subtween(subtween: Tween)

---

## Signals

finished() 

Emitted when the Tween has finished all tweening. Never emitted when the Tween is set to infinite looping (see set_loops()).

---

loop_finished(loop_count: int) 

Emitted when a full loop is complete (see set_loops()), providing the loop index. This signal is not emitted after the final loop, use finished instead for this case.

---

step_finished(idx: int) 

Emitted when one step of the Tween is complete, providing the step index. One step is either a single Tweener or a group of Tweeners running in parallel.

---

## Enumerations

enum TweenProcessMode
TweenProcessMode TWEEN_PROCESS_PHYSICS = 0

The Tween updates after each physics frame (see Node._physics_process()).

TweenProcessMode TWEEN_PROCESS_IDLE = 1

The Tween updates after each process frame (see Node._process()).

---

enum TweenPauseMode
TweenPauseMode TWEEN_PAUSE_BOUND = 0

If the Tween has a bound node, it will process when that node can process (see Node.process_mode). Otherwise it's the same as TWEEN_PAUSE_STOP.

TweenPauseMode TWEEN_PAUSE_STOP = 1

If SceneTree is paused, the Tween will also pause.

TweenPauseMode TWEEN_PAUSE_PROCESS = 2

The Tween will process regardless of whether SceneTree is paused.

---

enum TransitionType
TransitionType TRANS_LINEAR = 0

The animation is interpolated linearly.

TransitionType TRANS_SINE = 1

The animation is interpolated using a sine function.

TransitionType TRANS_QUINT = 2

The animation is interpolated with a quintic (to the power of 5) function.

TransitionType TRANS_QUART = 3

The animation is interpolated with a quartic (to the power of 4) function.

TransitionType TRANS_QUAD = 4

The animation is interpolated with a quadratic (to the power of 2) function.

TransitionType TRANS_EXPO = 5

The animation is interpolated with an exponential (to the power of x) function.

TransitionType TRANS_ELASTIC = 6

The animation is interpolated with elasticity, wiggling around the edges.

TransitionType TRANS_CUBIC = 7

The animation is interpolated with a cubic (to the power of 3) function.

TransitionType TRANS_CIRC = 8

The animation is interpolated with a function using square roots.

TransitionType TRANS_BOUNCE = 9

The animation is interpolated by bouncing at the end.

TransitionType TRANS_BACK = 10

The animation is interpolated backing out at ends.

TransitionType TRANS_SPRING = 11

The animation is interpolated like a spring towards the end.

---

enum EaseType
EaseType EASE_IN = 0

The interpolation starts slowly and speeds up towards the end.

EaseType EASE_OUT = 1

The interpolation starts quickly and slows down towards the end.

EaseType EASE_IN_OUT = 2

A combination of EASE_IN and EASE_OUT. The interpolation is slowest at both ends.

EaseType EASE_OUT_IN = 3

A combination of EASE_IN and EASE_OUT. The interpolation is fastest at both ends.

---

## Method Descriptions

Tween bind_node(node: Node) 

Binds this Tween with the given node. Tweens are processed directly by the SceneTree, so they run independently of the animated nodes. When you bind a Node with the Tween, the Tween will halt the animation when the object is not inside tree and the Tween will be automatically killed when the bound object is freed. Also TWEEN_PAUSE_BOUND will make the pausing behavior dependent on the bound node.

For a shorter way to create and bind a Tween, you can use Node.create_tween().

---

Tween chain() 

Used to chain two Tweeners after set_parallel() is called with true.

```
var tween = create_tween().set_parallel(true)
tween.tween_property(...)
tween.tween_property(...) # Will run parallelly with above.
tween.chain().tween_property(...) # Will run after two above are finished.
```

```
Tween tween = CreateTween().SetParallel(true);
tween.TweenProperty(...);
tween.TweenProperty(...); // Will run parallelly with above.
tween.Chain().TweenProperty(...); // Will run after two above are finished.
```

---

bool custom_step(delta: float) 

Processes the Tween by the given delta value, in seconds. This is mostly useful for manual control when the Tween is paused. It can also be used to end the Tween animation immediately, by setting delta longer than the whole duration of the Tween animation.

Returns true if the Tween still has Tweeners that haven't finished.

---

int get_loops_left() const 

Returns the number of remaining loops for this Tween (see set_loops()). A return value of -1 indicates an infinitely looping Tween, and a return value of 0 indicates that the Tween has already finished.

---

float get_total_elapsed_time() const 

Returns the total time in seconds the Tween has been animating (i.e. the time since it started, not counting pauses etc.). The time is affected by set_speed_scale(), and stop() will reset it to 0.

Note: As it results from accumulating frame deltas, the time returned after the Tween has finished animating will be slightly greater than the actual Tween duration.

---

bool has_tweeners() const 

Returns true if any Tweener has been added to the Tween and the Tween is valid. Useful when tweeners are added dynamically and the tween can end up empty. Killing an empty tween before it starts will prevent errors.

---

Variant interpolate_value(initial_value: Variant, delta_value: Variant, elapsed_time: float, duration: float, trans_type: TransitionType, ease_type: EaseType) static 

This method can be used for manual interpolation of a value, when you don't want Tween to do animating for you. It's similar to @GlobalScope.lerp(), but with support for custom transition and easing.

initial_value is the starting value of the interpolation.

delta_value is the change of the value in the interpolation, i.e. it's equal to final_value - initial_value.

elapsed_time is the time in seconds that passed after the interpolation started and it's used to control the position of the interpolation. E.g. when it's equal to half of the duration, the interpolated value will be halfway between initial and final values. This value can also be greater than duration or lower than 0, which will extrapolate the value.

duration is the total time of the interpolation.

Note: If duration is equal to 0, the method will always return the final value, regardless of elapsed_time provided.

---

bool is_running() 

Returns whether the Tween is currently running, i.e. it wasn't paused and it's not finished.

---

bool is_valid() 

Returns whether the Tween is valid. A valid Tween is a Tween contained by the scene tree (i.e. the array from SceneTree.get_processed_tweens() will contain this Tween). A Tween might become invalid when it has finished tweening, is killed, or when created with Tween.new(). Invalid Tweens can't have Tweeners appended.

---

void kill() 

Aborts all tweening operations and invalidates the Tween.

---

Tween parallel() 

Makes the next Tweener run parallelly to the previous one.

```
var tween = create_tween()
tween.tween_property(...)
tween.parallel().tween_property(...)
tween.parallel().tween_property(...)
```

```
Tween tween = CreateTween();
tween.TweenProperty(...);
tween.Parallel().TweenProperty(...);
tween.Parallel().TweenProperty(...);
```

All Tweeners in the example will run at the same time.

You can make the Tween parallel by default by using set_parallel().

---

void pause() 

Pauses the tweening. The animation can be resumed by using play().

Note: If a Tween is paused and not bound to any node, it will exist indefinitely until manually started or invalidated. If you lose a reference to such Tween, you can retrieve it using SceneTree.get_processed_tweens().

---

void play() 

Resumes a paused or stopped Tween.

---

Tween set_ease(ease: EaseType) 

Sets the default ease type for PropertyTweeners and MethodTweeners appended after this method.

Before this method is called, the default ease type is EASE_IN_OUT.

```
var tween = create_tween()
tween.tween_property(self, "position", Vector2(300, 0), 0.5) # Uses EASE_IN_OUT.
tween.set_ease(Tween.EASE_IN)
tween.tween_property(self, "rotation_degrees", 45.0, 0.5) # Uses EASE_IN.
```

```
Tween tween = CreateTween();
tween.TweenProperty(this, "position", new Vector2(300, 0), 0.5); // Uses EaseType.InOut.
tween.SetEase(Tween.EaseType.In);
tween.TweenProperty(this, "rotation_degrees", 45.0, 0.5); // Uses EaseType.In.
```

---

Tween set_ignore_time_scale(ignore: bool = true) 

If ignore is true, the tween will ignore Engine.time_scale and update with the real, elapsed time. This affects all Tweeners and their delays. Default value is false.

---

Tween set_loops(loops: int = 0) 

Sets the number of times the tweening sequence will be repeated, i.e. set_loops(2) will run the animation twice.

Calling this method without arguments will make the Tween run infinitely, until either it is killed with kill(), the Tween's bound node is freed, or all the animated objects have been freed (which makes further animation impossible).

Warning: Make sure to always add some duration/delay when using infinite loops. To prevent the game freezing, 0-duration looped animations (e.g. a single CallbackTweener with no delay) are stopped after a small number of loops, which may produce unexpected results. If a Tween's lifetime depends on some node, always use bind_node().

---

Tween set_parallel(parallel: bool = true) 

If parallel is true, the Tweeners appended after this method will by default run simultaneously, as opposed to sequentially.

Note: Just like with parallel(), the tweener added right before this method will also be part of the parallel step.

```gdscript
tween.tween_property(self, "position", Vector2(300, 0), 0.5)
tween.set_parallel()
tween.tween_property(self, "modulate", Color.GREEN, 0.5) # Runs together with the position tweener.
```

---

Tween set_pause_mode(mode: TweenPauseMode) 

Determines the behavior of the Tween when the SceneTree is paused.

Default value is TWEEN_PAUSE_BOUND.

---

Tween set_process_mode(mode: TweenProcessMode) 

Determines whether the Tween should run after process frames (see Node._process()) or physics frames (see Node._physics_process()).

Default value is TWEEN_PROCESS_IDLE.

---

Tween set_speed_scale(speed: float) 

Scales the speed of tweening. This affects all Tweeners and their delays.

---

Tween set_trans(trans: TransitionType) 

Sets the default transition type for PropertyTweeners and MethodTweeners appended after this method.

Before this method is called, the default transition type is TRANS_LINEAR.

```gdscript
var tween = create_tween()
tween.tween_property(self, "position", Vector2(300, 0), 0.5) # Uses TRANS_LINEAR.
tween.set_trans(Tween.TRANS_SINE)
tween.tween_property(self, "rotation_degrees", 45.0, 0.5) # Uses TRANS_SINE.
```

---

void stop() 

Stops the tweening and resets the Tween to its initial state. This will not remove any appended Tweeners.

Note: This does not reset targets of PropertyTweeners to their values when the Tween first started.

```gdscript
var tween = create_tween()
# Will move from 0 to 500 over 1 second.
position.x = 0.0
tween.tween_property(self, "position:x", 500, 1.0)
# Will be at (about) 250 when the timer finishes.
await get_tree().create_timer(0.5).timeout
# Will now move from (about) 250 to 500 over 1 second,
# thus at half the speed as before.
tween.stop()
tween.play()
```

Note: If a Tween is stopped and not bound to any node, it will exist indefinitely until manually started or invalidated. If you lose a reference to such Tween, you can retrieve it using SceneTree.get_processed_tweens().

---

AwaitTweener tween_await(signal: Signal) 

Creates and appends an AwaitTweener. This method can be used to await a signal to be emitted and create asynchronous animations or cutscenes.

The animation will not progress to the next step until the awaited signal is emitted or the connection becomes invalid (e.g. as a result of freeing the target object). If you know that the emission may not happen, use AwaitTweener.set_timeout().

Note: The awaited signal should be emitted during the step when AwaitTweener is active.

Example: An object launches itself and explodes upon collision or after 4 seconds.

```gdscript
var tween = create_tween()
tween.tween_callback(launch)
tween.tween_await(collided).set_timeout(4.0)
tween.tween_callback(explode)
```

Example: A character walks to a specific point, says some lines and walks back when the player closes the message box.

```gdscript
var tween = create_tween()
tween.tween_callback(walk_to.bind(600.0))
tween.tween_await(destination_reached)
tween.tween_callback(say_dialogue.bind("Good day, sir!"))
tween.tween_await(dialogue_closed)
tween.tween_callback(walk_to.bind(0.0))
```

Note: If you are awaiting a signal from a callback called in the same Tween, make sure the signal is emitted after the await starts. If it can't be reasonably guaranteed, you can await and emit in the same step:

```gdscript
var tween = create_tween()
tween.tween_await(signal)
tween.parallel().tween_callback(method_that_emits_signal)
```

---

CallbackTweener tween_callback(callback: Callable) 

Creates and appends a CallbackTweener. This method can be used to call an arbitrary method in any object. Use Callable.bind() to bind additional arguments for the call.

Example: Object that keeps shooting every 1 second:

```
var tween = get_tree().create_tween().set_loops()
tween.tween_callback(shoot).set_delay(1.0)
```

```
Tween tween = GetTree().CreateTween().SetLoops();
tween.TweenCallback(Callable.From(Shoot)).SetDelay(1.0f);
```

Example: Turning a sprite red and then blue, with 2 second delay:

```
var tween = get_tree().create_tween()
tween.tween_callback($Sprite.set_modulate.bind(Color.RED)).set_delay(2)
tween.tween_callback($Sprite.set_modulate.bind(Color.BLUE)).set_delay(2)
```

```
Tween tween = GetTree().CreateTween();
Sprite2D sprite = GetNode("Sprite");
tween.TweenCallback(Callable.From(() => sprite.Modulate = Colors.Red)).SetDelay(2.0f);
tween.TweenCallback(Callable.From(() => sprite.Modulate = Colors.Blue)).SetDelay(2.0f);
```

---

IntervalTweener tween_interval(time: float) 

Creates and appends an IntervalTweener. This method can be used to create delays in the tween animation, as an alternative to using the delay in other Tweeners, or when there's no animation (in which case the Tween acts as a timer). time is the length of the interval, in seconds.

Example: Creating an interval in code execution:

```
# ... some code
await create_tween().tween_interval(2).finished
# ... more code
```

```
// ... some code
await ToSignal(CreateTween().TweenInterval(2.0f), Tween.SignalName.Finished);
// ... more code
```

Example: Creating an object that moves back and forth and jumps every few seconds:

```
var tween = create_tween().set_loops()
tween.tween_property($Sprite, "position:x", 200.0, 1.0).as_relative()
tween.tween_callback(jump)
tween.tween_interval(2)
tween.tween_property($Sprite, "position:x", -200.0, 1.0).as_relative()
tween.tween_callback(jump)
tween.tween_interval(2)
```

```
Tween tween = CreateTween().SetLoops();
tween.TweenProperty(GetNode("Sprite"), "position:x", 200.0f, 1.0f).AsRelative();
tween.TweenCallback(Callable.From(Jump));
tween.TweenInterval(2.0f);
tween.TweenProperty(GetNode("Sprite"), "position:x", -200.0f, 1.0f).AsRelative();
tween.TweenCallback(Callable.From(Jump));
tween.TweenInterval(2.0f);
```

---

MethodTweener tween_method(method: Callable, from: Variant, to: Variant, duration: float) 

Creates and appends a MethodTweener. This method is similar to a combination of tween_callback() and tween_property(). It calls a method over time with a tweened value provided as an argument. The value is tweened between from and to over the time specified by duration, in seconds. Use Callable.bind() to bind additional arguments for the call. You can use MethodTweener.set_ease() and MethodTweener.set_trans() to tweak the easing and transition of the value or MethodTweener.set_delay() to delay the tweening.

Example: Making a 3D object look from one point to another point:

```
var tween = create_tween()
tween.tween_method(look_at.bind(Vector3.UP), Vector3(-1, 0, -1), Vector3(1, 0, -1), 1.0) # The look_at() method takes up vector as second argument.
```

```
Tween tween = CreateTween();
tween.TweenMethod(Callable.From((Vector3 target) => LookAt(target, Vector3.Up)), new Vector3(-1.0f, 0.0f, -1.0f), new Vector3(1.0f, 0.0f, -1.0f), 1.0f); // Use lambdas to bind additional arguments for the call.
```

Example: Setting the text of a Label, using an intermediate method and after a delay:

```
func _ready():
    var tween = create_tween()
    tween.tween_method(set_label_text, 0, 10, 1.0).set_delay(1.0)
func set_label_text(value: int):
    $Label.text = "Counting " + str(value)
```

```
public override void _Ready()
{
    base._Ready();
    Tween tween = CreateTween();
    tween.TweenMethod(Callable.From(SetLabelText), 0.0f, 10.0f, 1.0f).SetDelay(1.0f);
}
private void SetLabelText(int value)
{
    GetNode("Label").Text = $"Counting {value}";
}
```

---

PropertyTweener tween_property(object: Object, property: NodePath, final_val: Variant, duration: float) 

Creates and appends a PropertyTweener. This method tweens a property of an object between an initial value and final_val in a span of time equal to duration, in seconds. The initial value by default is the property's value at the time the tweening of the PropertyTweener starts.

```
var tween = create_tween()
tween.tween_property($Sprite, "position", Vector2(100, 200), 1.0)
tween.tween_property($Sprite, "position", Vector2(200, 300), 1.0)
```

```
Tween tween = CreateTween();
tween.TweenProperty(GetNode("Sprite"), "position", new Vector2(100.0f, 200.0f), 1.0f);
tween.TweenProperty(GetNode("Sprite"), "position", new Vector2(200.0f, 300.0f), 1.0f);
```

will move the sprite to position (100, 200) and then to (200, 300). If you use PropertyTweener.from() or PropertyTweener.from_current(), the starting position will be overwritten by the given value instead. See other methods in PropertyTweener to see how the tweening can be tweaked further.

Note: You can find the correct property name by hovering over the property in the Inspector. You can also provide the components of a property directly by using "property:component" (eg. position:x), where it would only apply to that particular component.

Example: Moving an object twice from the same position, with different transition types:

```
var tween = create_tween()
tween.tween_property($Sprite, "position", Vector2.RIGHT * 300, 1.0).as_relative().set_trans(Tween.TRANS_SINE)
tween.tween_property($Sprite, "position", Vector2.RIGHT * 300, 1.0).as_relative().from_current().set_trans(Tween.TRANS_EXPO)
```

```
Tween tween = CreateTween();
tween.TweenProperty(GetNode("Sprite"), "position", Vector2.Right * 300.0f, 1.0f).AsRelative().SetTrans(Tween.TransitionType.Sine);
tween.TweenProperty(GetNode("Sprite"), "position", Vector2.Right * 300.0f, 1.0f).AsRelative().FromCurrent().SetTrans(Tween.TransitionType.Expo);
```

---

SubtweenTweener tween_subtween(subtween: Tween) 

Creates and appends a SubtweenTweener. This method can be used to nest subtween within this Tween, allowing for the creation of more complex and composable sequences.

```gdscript
# Subtween will rotate the object.
var subtween = create_tween()
subtween.tween_property(self, "rotation_degrees", 45.0, 1.0)
subtween.tween_property(self, "rotation_degrees", 0.0, 1.0)
# Parent tween will execute the subtween as one of its steps.
var tween = create_tween()
tween.tween_property(self, "position:x", 500, 3.0)
tween.tween_subtween(subtween)
tween.tween_property(self, "position:x", 300, 2.0)
```

Note: The methods pause(), stop(), and set_loops() can cause the parent Tween to get stuck on the subtween step; see the documentation for those methods for more information.

Note: The pause and process modes set by set_pause_mode() and set_process_mode() on subtween will be overridden by the parent Tween's settings.
# Tweener

Inherits: RefCounted < Object

Inherited By: AwaitTweener, CallbackTweener, IntervalTweener, MethodTweener, PropertyTweener, SubtweenTweener

Abstract class for all Tweeners used by Tween.

## Description

Tweeners are objects that perform a specific animating task, e.g. interpolating a property or calling a method at a given time. A Tweener can't be created manually, you need to use a dedicated method from Tween.

---

## Signals

finished() 

Emitted when the Tweener has just finished its job or became invalid (e.g. due to a freed object).
# UDPServer

Inherits: RefCounted < Object

Helper class to implement a UDP server.

## Description

A simple server that opens a UDP socket and returns connected PacketPeerUDP upon receiving new packets. See also PacketPeerUDP.connect_to_host().

After starting the server (listen()), you will need to poll() it at regular intervals (e.g. inside Node._process()) for it to process new packets, delivering them to the appropriate PacketPeerUDP, and taking new connections.

Below a small example of how it can be used:

```
# server_node.gd
class_name ServerNode
extends Node
var server = UDPServer.new()
var peers = []
func _ready():
    server.listen(4242)
func _process(delta):
    server.poll() # Important!
    if server.is_connection_available():
        var peer = server.take_connection()
        var packet = peer.get_packet()
        print("Accepted peer: %s:%s" % [peer.get_packet_ip(), peer.get_packet_port()])
        print("Received data: %s" % [packet.get_string_from_utf8()])
        # Reply so it knows we received the message.
        peer.put_packet(packet)
        # Keep a reference so we can keep contacting the remote peer.
        peers.append(peer)
    for i in range(0, peers.size()):
        pass # Do something with the connected peers.
```

```
// ServerNode.cs
using Godot;
using System.Collections.Generic;
public partial class ServerNode : Node
{
    private UdpServer _server = new UdpServer();
    private List _peers  = new List();
    public override void _Ready()
    {
        _server.Listen(4242);
    }
    public override void _Process(double delta)
    {
        _server.Poll(); // Important!
        if (_server.IsConnectionAvailable())
        {
            PacketPeerUdp peer = _server.TakeConnection();
            byte[] packet = peer.GetPacket();
            GD.Print($"Accepted Peer: {peer.GetPacketIP()}:{peer.GetPacketPort()}");
            GD.Print($"Received Data: {packet.GetStringFromUtf8()}");
            // Reply so it knows we received the message.
            peer.PutPacket(packet);
            // Keep a reference so we can keep contacting the remote peer.
            _peers.Add(peer);
        }
        foreach (var peer in _peers)
        {
            // Do something with the peers.
        }
    }
}
```

```
# client_node.gd
class_name ClientNode
extends Node
var udp = PacketPeerUDP.new()
var connected = false
func _ready():
    udp.connect_to_host("127.0.0.1", 4242)
func _process(delta):
    if !connected:
        # Try to contact server
        udp.put_packet("The answer is... 42!".to_utf8_buffer())
    if udp.get_available_packet_count() > 0:
        print("Connected: %s" % udp.get_packet().get_string_from_utf8())
        connected = true
```

```
// ClientNode.cs
using Godot;
public partial class ClientNode : Node
{
    private PacketPeerUdp _udp = new PacketPeerUdp();
    private bool _connected = false;
    public override void _Ready()
    {
        _udp.ConnectToHost("127.0.0.1", 4242);
    }
    public override void _Process(double delta)
    {
        if (!_connected)
        {
            // Try to contact server
            _udp.PutPacket("The Answer Is..42!".ToUtf8Buffer());
        }
        if (_udp.GetAvailablePacketCount() > 0)
        {
            GD.Print($"Connected: {_udp.GetPacket().GetStringFromUtf8()}");
            _connected = true;
        }
    }
}
```

## Properties

int | max_pending_connections | 16

## Methods

int | get_local_port() const
bool | is_connection_available() const
bool | is_listening() const
Error | listen(port: int, bind_address: String = "*")
Error | poll()
void | stop()
PacketPeerUDP | take_connection()

---

## Property Descriptions

int max_pending_connections = 16 

- void set_max_pending_connections(value: int)
- int get_max_pending_connections()

Define the maximum number of pending connections, during poll(), any new pending connection exceeding that value will be automatically dropped. Setting this value to 0 effectively prevents any new pending connection to be accepted (e.g. when all your players have connected).

---

## Method Descriptions

int get_local_port() const 

Returns the local port this server is listening to.

---

bool is_connection_available() const 

Returns true if a packet with a new address/port combination was received on the socket.

---

bool is_listening() const 

Returns true if the socket is open and listening on a port.

---

Error listen(port: int, bind_address: String = "*") 

Starts the server by opening a UDP socket listening on the given port. You can optionally specify a bind_address to only listen for packets sent to that address. See also PacketPeerUDP.bind().

---

Error poll() 

Call this method at regular intervals (e.g. inside Node._process()) to process new packets. Any packet from a known address/port pair will be delivered to the appropriate PacketPeerUDP, while any packet received from an unknown address/port pair will be added as a pending connection (see is_connection_available() and take_connection()). The maximum number of pending connections is defined via max_pending_connections.

---

void stop() 

Stops the server, closing the UDP socket if open. Will close all connected PacketPeerUDP accepted via take_connection() (remote peers will not be notified).

---

PacketPeerUDP take_connection() 

Returns the first pending connection (connected to the appropriate address/port). Will return null if no new connection is available. See also is_connection_available(), PacketPeerUDP.connect_to_host().
# UDSServer

Inherits: SocketServer < RefCounted < Object

A Unix Domain Socket (UDS) server.

## Description

A Unix Domain Socket (UDS) server. Listens to connections on a socket path and returns a StreamPeerUDS when it gets an incoming connection. Unix Domain Sockets provide inter-process communication on the same machine using the filesystem namespace.

Note: Unix Domain Sockets are only available on Unix-like systems (Linux, macOS, etc.) and are not supported on Windows.

## Methods

Error | listen(path: String)
StreamPeerUDS | take_connection()

---

## Method Descriptions

Error listen(path: String) 

Listens on the socket at path. The socket file will be created at the specified path.

Note: The socket file must not already exist at the specified path. You may need to remove any existing socket file before calling this method.

---

StreamPeerUDS take_connection() 

If a connection is available, returns a StreamPeerUDS with the connection.
# UndoRedo

Inherits: Object

Provides a high-level interface for implementing undo and redo operations.

## Description

UndoRedo works by registering methods and property changes inside "actions". You can create an action, then provide ways to do and undo this action using function calls and property changes, then commit the action.

When an action is committed, all of the do_* methods will run. If the undo() method is used, the undo_* methods will run. If the redo() method is used, once again, all of the do_* methods will run.

Here's an example on how to add an action:

```
var undo_redo = UndoRedo.new()
func do_something():
    pass # Put your code here.
func undo_something():
    pass # Put here the code that reverts what's done by "do_something()".
func _on_my_button_pressed():
    var node = get_node("MyNode2D")
    undo_redo.create_action("Move the node")
    undo_redo.add_do_method(do_something)
    undo_redo.add_undo_method(undo_something)
    undo_redo.add_do_property(node, "position", Vector2(100, 100))
    undo_redo.add_undo_property(node, "position", node.position)
    undo_redo.commit_action()
```

```
private UndoRedo _undoRedo;
public override void _Ready()
{
    _undoRedo = new UndoRedo();
}
public void DoSomething()
{
    // Put your code here.
}
public void UndoSomething()
{
    // Put here the code that reverts what's done by "DoSomething()".
}
private void OnMyButtonPressed()
{
    var node = GetNode("MyNode2D");
    _undoRedo.CreateAction("Move the node");
    _undoRedo.AddDoMethod(new Callable(this, MethodName.DoSomething));
    _undoRedo.AddUndoMethod(new Callable(this, MethodName.UndoSomething));
    _undoRedo.AddDoProperty(node, "position", new Vector2(100, 100));
    _undoRedo.AddUndoProperty(node, "position", node.Position);
    _undoRedo.CommitAction();
}
```

Before calling any of the add_(un)do_* methods, you need to first call create_action(). Afterwards you need to call commit_action().

If you don't need to register a method, you can leave add_do_method() and add_undo_method() out; the same goes for properties. You can also register more than one method/property.

If you are making an EditorPlugin and want to integrate into the editor's undo history, use EditorUndoRedoManager instead.

If you are registering multiple properties/method which depend on one another, be aware that by default undo operation are called in the same order they have been added. Therefore instead of grouping do operation with their undo operations it is better to group do on one side and undo on the other as shown below.

```
undo_redo.create_action("Add object")
# DO
undo_redo.add_do_method(_create_object)
undo_redo.add_do_method(_add_object_to_singleton)
# UNDO
undo_redo.add_undo_method(_remove_object_from_singleton)
undo_redo.add_undo_method(_destroy_that_object)
undo_redo.commit_action()
```

```
_undo_redo.CreateAction("Add object");
// DO
_undo_redo.AddDoMethod(new Callable(this, MethodName.CreateObject));
_undo_redo.AddDoMethod(new Callable(this, MethodName.AddObjectToSingleton));
// UNDO
_undo_redo.AddUndoMethod(new Callable(this, MethodName.RemoveObjectFromSingleton));
_undo_redo.AddUndoMethod(new Callable(this, MethodName.DestroyThatObject));
_undo_redo.CommitAction();
```

## Properties

int | max_steps | 0

## Methods

void | add_do_method(callable: Callable)
void | add_do_property(object: Object, property: StringName, value: Variant)
void | add_do_reference(object: Object)
void | add_undo_method(callable: Callable)
void | add_undo_property(object: Object, property: StringName, value: Variant)
void | add_undo_reference(object: Object)
void | clear_history(increase_version: bool = true)
void | commit_action(execute: bool = true)
void | create_action(name: String, merge_mode: MergeMode = 0, backward_undo_ops: bool = false)
void | end_force_keep_in_merge_ends()
String | get_action_name(id: int)
int | get_current_action()
String | get_current_action_name() const
int | get_history_count()
int | get_version() const
bool | has_redo() const
bool | has_undo() const
bool | is_committing_action() const
bool | redo()
void | start_force_keep_in_merge_ends()
bool | undo()

---

## Signals

version_changed() 

Called when undo() or redo() was called.

---

## Enumerations

enum MergeMode
MergeMode MERGE_DISABLE = 0

Makes "do"/"undo" operations stay in separate actions.

MergeMode MERGE_ENDS = 1

Merges this action with the previous one if they have the same name. Keeps only the first action's "undo" operations and the last action's "do" operations. Useful for sequential changes to a single value.

MergeMode MERGE_ALL = 2

Merges this action with the previous one if they have the same name.

---

## Property Descriptions

int max_steps = 0 

- void set_max_steps(value: int)
- int get_max_steps()

The maximum number of steps that can be stored in the undo/redo history. If the number of stored steps exceeds this limit, older steps are removed from history and can no longer be reached by calling undo(). A value of 0 or lower means no limit.

---

## Method Descriptions

void add_do_method(callable: Callable) 

Register a Callable that will be called when the action is committed.

---

void add_do_property(object: Object, property: StringName, value: Variant) 

Register a property that would change its value to value when the action is committed.

---

void add_do_reference(object: Object) 

Register a reference to an object that will be erased if the "do" history is deleted. This is useful for objects added by the "do" action and removed by the "undo" action.

When the "do" history is deleted, if the object is a RefCounted, it will be unreferenced. Otherwise, it will be freed. Do not use for resources.

```gdscript
var node = Node2D.new()
undo_redo.create_action("Add node")
undo_redo.add_do_method(add_child.bind(node))
undo_redo.add_do_reference(node)
undo_redo.add_undo_method(remove_child.bind(node))
undo_redo.commit_action()
```

---

void add_undo_method(callable: Callable) 

Register a Callable that will be called when the action is undone.

---

void add_undo_property(object: Object, property: StringName, value: Variant) 

Register a property that would change its value to value when the action is undone.

---

void add_undo_reference(object: Object) 

Register a reference to an object that will be erased if the "undo" history is deleted. This is useful for objects added by the "undo" action and removed by the "do" action.

When the "undo" history is deleted, if the object is a RefCounted, it will be unreferenced. Otherwise, it will be freed. Do not use for resources.

```gdscript
var node = $Node2D
undo_redo.create_action("Remove node")
undo_redo.add_do_method(remove_child.bind(node))
undo_redo.add_undo_method(add_child.bind(node))
undo_redo.add_undo_reference(node)
undo_redo.commit_action()
```

---

void clear_history(increase_version: bool = true) 

Clear the undo/redo history and associated references.

Passing false to increase_version will prevent the version number from increasing when the history is cleared.

---

void commit_action(execute: bool = true) 

Commit the action. If execute is true (which it is by default), all "do" methods/properties are called/set when this function is called.

---

void create_action(name: String, merge_mode: MergeMode = 0, backward_undo_ops: bool = false) 

Create a new action. After this is called, do all your calls to add_do_method(), add_undo_method(), add_do_property(), and add_undo_property(), then commit the action with commit_action().

The way actions are merged is dictated by merge_mode.

The way undo operation are ordered in actions is dictated by backward_undo_ops. When backward_undo_ops is false undo option are ordered in the same order they were added. Which means the first operation to be added will be the first to be undone.

---

void end_force_keep_in_merge_ends() 

Stops marking operations as to be processed even if the action gets merged with another in the MERGE_ENDS mode. See start_force_keep_in_merge_ends().

---

String get_action_name(id: int) 

Gets the action name from its index.

---

int get_current_action() 

Gets the index of the current action.

---

String get_current_action_name() const 

Gets the name of the current action, equivalent to get_action_name(get_current_action()).

---

int get_history_count() 

Returns how many elements are in the history.

---

int get_version() const 

Gets the version. Every time a new action is committed, the UndoRedo's version number is increased automatically.

This is useful mostly to check if something changed from a saved version.

---

bool has_redo() const 

Returns true if a "redo" action is available.

---

bool has_undo() const 

Returns true if an "undo" action is available.

---

bool is_committing_action() const 

Returns true if the UndoRedo is currently committing the action, i.e. running its "do" method or property change (see commit_action()).

---

bool redo() 

Redo the last action. Returns false if there was no action to redo.

---

void start_force_keep_in_merge_ends() 

Marks the next "do" and "undo" operations to be processed even if the action gets merged with another in the MERGE_ENDS mode. Return to normal operation using end_force_keep_in_merge_ends().

---

bool undo() 

Undo the last action. Returns false if there was no action to undo.
# UniformSetCacheRD

Inherits: Object

Uniform set cache manager for Rendering Device based renderers.

## Description

Uniform set cache manager for RenderingDevice-based renderers. Provides a way to create a uniform set and reuse it in subsequent calls for as long as the uniform set exists. Uniform set will automatically be cleaned up when dependent objects are freed.

## Methods

RID | get_cache(shader: RID, set: int, uniforms: Array[RDUniform]) static

---

## Method Descriptions

RID get_cache(shader: RID, set: int, uniforms: Array[RDUniform]) static 

Creates/returns a cached uniform set based on the provided uniforms for a given shader.
# UPNP

Inherits: RefCounted < Object

Universal Plug and Play (UPnP) functions for network device discovery, querying and port forwarding.

## Description

This class can be used to discover compatible UPNPDevices on the local network and execute commands on them, like managing port mappings (for port forwarding/NAT traversal) and querying the local and remote network IP address. Note that methods on this class are synchronous and block the calling thread.

To forward a specific port (here 7777, note both discover() and add_port_mapping() can return errors that should be checked):

```gdscript
var upnp = UPNP.new()
upnp.discover()
upnp.add_port_mapping(7777)
```

To close a specific port (e.g. after you have finished using it):

```gdscript
upnp.delete_port_mapping(port)
```

Note: UPnP discovery blocks the current thread. To perform discovery without blocking the main thread, use Threads like this:

```gdscript
# Emitted when UPnP port mapping setup is completed (regardless of success or failure).
signal upnp_completed(error)
# Replace this with your own server port number between 1024 and 65535.
const SERVER_PORT = 3928
var thread = null
func _upnp_setup(server_port):
    # UPNP queries take some time.
    var upnp = UPNP.new()
    var err = upnp.discover()
    if err != UPNP.UPNP_RESULT_SUCCESS:
        push_error(str(err))
        upnp_completed.emit(err)
        return
    if upnp.get_gateway() and upnp.get_gateway().is_valid_gateway():
        upnp.add_port_mapping(server_port, server_port, ProjectSettings.get_setting("application/config/name"), "UDP")
        upnp.add_port_mapping(server_port, server_port, ProjectSettings.get_setting("application/config/name"), "TCP")
        upnp_completed.emit(UPNP.UPNP_RESULT_SUCCESS)
func _ready():
    thread = Thread.new()
    thread.start(_upnp_setup.bind(SERVER_PORT))
func _exit_tree():
    # Wait for thread finish here to handle game exit while the thread is running.
    thread.wait_to_finish()
```

Terminology: In the context of UPnP networking, "gateway" (or "internet gateway device", short IGD) refers to network devices that allow computers in the local network to access the internet ("wide area network", WAN). These gateways are often also called "routers".

Pitfalls:

- As explained above, these calls are blocking and shouldn't be run on the main thread, especially as they can block for multiple seconds at a time. Use threading!
- Networking is physical and messy. Packets get lost in transit or get filtered, addresses, free ports and assigned mappings change, and devices may leave or join the network at any time. Be mindful of this, be diligent when checking and handling errors, and handle these gracefully if you can: add clear error UI, timeouts and re-try handling.
- Port mappings may change (and be removed) at any time, and the remote/external IP address of the gateway can change likewise. You should consider re-querying the external IP and try to update/refresh the port mapping periodically (for example, every 5 minutes and on networking failures).
- Not all devices support UPnP, and some users disable UPnP support. You need to handle this (e.g. documenting and requiring the user to manually forward ports, or adding alternative methods of NAT traversal, like a relay/mirror server, or NAT hole punching, STUN/TURN, etc.).
- Consider what happens on mapping conflicts. Maybe multiple users on the same network would like to play your game at the same time, or maybe another application uses the same port. Make the port configurable, and optimally choose a port automatically (re-trying with a different port on failure).

Further reading: If you want to know more about UPnP (and the Internet Gateway Device (IGD) and Port Control Protocol (PCP) specifically), Wikipedia [https://en.wikipedia.org/wiki/Universal_Plug_and_Play] is a good first stop, the specification can be found at the Open Connectivity Foundation [https://openconnectivity.org/developer/specifications/upnp-resources/upnp/] and Godot's implementation is based on the MiniUPnP client [https://github.com/miniupnp/miniupnp].

## Properties

bool | discover_ipv6 | false
int | discover_local_port | 0
String | discover_multicast_if | ""

## Methods

void | add_device(device: UPNPDevice)
int | add_port_mapping(port: int, port_internal: int = 0, desc: String = "", proto: String = "UDP", duration: int = 0) const
void | clear_devices()
int | delete_port_mapping(port: int, proto: String = "UDP") const
int | discover(timeout: int = 2000, ttl: int = 2, device_filter: String = "InternetGatewayDevice")
UPNPDevice | get_device(index: int) const
int | get_device_count() const
UPNPDevice | get_gateway() const
String | query_external_address() const
void | remove_device(index: int)
void | set_device(index: int, device: UPNPDevice)

---

## Enumerations

enum UPNPResult
UPNPResult UPNP_RESULT_SUCCESS = 0

UPNP command or discovery was successful.

UPNPResult UPNP_RESULT_NOT_AUTHORIZED = 1

Not authorized to use the command on the UPNPDevice. May be returned when the user disabled UPNP on their router.

UPNPResult UPNP_RESULT_PORT_MAPPING_NOT_FOUND = 2

No port mapping was found for the given port, protocol combination on the given UPNPDevice.

UPNPResult UPNP_RESULT_INCONSISTENT_PARAMETERS = 3

Inconsistent parameters.

UPNPResult UPNP_RESULT_NO_SUCH_ENTRY_IN_ARRAY = 4

No such entry in array. May be returned if a given port, protocol combination is not found on a UPNPDevice.

UPNPResult UPNP_RESULT_ACTION_FAILED = 5

The action failed.

UPNPResult UPNP_RESULT_SRC_IP_WILDCARD_NOT_PERMITTED = 6

The UPNPDevice does not allow wildcard values for the source IP address.

UPNPResult UPNP_RESULT_EXT_PORT_WILDCARD_NOT_PERMITTED = 7

The UPNPDevice does not allow wildcard values for the external port.

UPNPResult UPNP_RESULT_INT_PORT_WILDCARD_NOT_PERMITTED = 8

The UPNPDevice does not allow wildcard values for the internal port.

UPNPResult UPNP_RESULT_REMOTE_HOST_MUST_BE_WILDCARD = 9

The remote host value must be a wildcard.

UPNPResult UPNP_RESULT_EXT_PORT_MUST_BE_WILDCARD = 10

The external port value must be a wildcard.

UPNPResult UPNP_RESULT_NO_PORT_MAPS_AVAILABLE = 11

No port maps are available. May also be returned if port mapping functionality is not available.

UPNPResult UPNP_RESULT_CONFLICT_WITH_OTHER_MECHANISM = 12

Conflict with other mechanism. May be returned instead of UPNP_RESULT_CONFLICT_WITH_OTHER_MAPPING if a port mapping conflicts with an existing one.

UPNPResult UPNP_RESULT_CONFLICT_WITH_OTHER_MAPPING = 13

Conflict with an existing port mapping.

UPNPResult UPNP_RESULT_SAME_PORT_VALUES_REQUIRED = 14

External and internal port values must be the same.

UPNPResult UPNP_RESULT_ONLY_PERMANENT_LEASE_SUPPORTED = 15

Only permanent leases are supported. Do not use the duration parameter when adding port mappings.

UPNPResult UPNP_RESULT_INVALID_GATEWAY = 16

Invalid gateway.

UPNPResult UPNP_RESULT_INVALID_PORT = 17

Invalid port.

UPNPResult UPNP_RESULT_INVALID_PROTOCOL = 18

Invalid protocol.

UPNPResult UPNP_RESULT_INVALID_DURATION = 19

Invalid duration.

UPNPResult UPNP_RESULT_INVALID_ARGS = 20

Invalid arguments.

UPNPResult UPNP_RESULT_INVALID_RESPONSE = 21

Invalid response.

UPNPResult UPNP_RESULT_INVALID_PARAM = 22

Invalid parameter.

UPNPResult UPNP_RESULT_HTTP_ERROR = 23

HTTP error.

UPNPResult UPNP_RESULT_SOCKET_ERROR = 24

Socket error.

UPNPResult UPNP_RESULT_MEM_ALLOC_ERROR = 25

Error allocating memory.

UPNPResult UPNP_RESULT_NO_GATEWAY = 26

No gateway available. You may need to call discover() first, or discovery didn't detect any valid IGDs (InternetGatewayDevices).

UPNPResult UPNP_RESULT_NO_DEVICES = 27

No devices available. You may need to call discover() first, or discovery didn't detect any valid UPNPDevices.

UPNPResult UPNP_RESULT_UNKNOWN_ERROR = 28

Unknown error.

---

## Property Descriptions

bool discover_ipv6 = false 

- void set_discover_ipv6(value: bool)
- bool is_discover_ipv6()

If true, IPv6 is used for UPNPDevice discovery.

---

int discover_local_port = 0 

- void set_discover_local_port(value: int)
- int get_discover_local_port()

If 0, the local port to use for discovery is chosen automatically by the system. If 1, discovery will be done from the source port 1900 (same as destination port). Otherwise, the value will be used as the port.

---

String discover_multicast_if = "" 

- void set_discover_multicast_if(value: String)
- String get_discover_multicast_if()

Multicast interface to use for discovery. Uses the default multicast interface if empty.

---

## Method Descriptions

void add_device(device: UPNPDevice) 

Adds the given UPNPDevice to the list of discovered devices.

---

int add_port_mapping(port: int, port_internal: int = 0, desc: String = "", proto: String = "UDP", duration: int = 0) const 

Adds a mapping to forward the external port (between 1 and 65535, although recommended to use port 1024 or above) on the default gateway (see get_gateway()) to the port_internal on the local machine for the given protocol proto (either "TCP" or "UDP", with UDP being the default). If a port mapping for the given port and protocol combination already exists on that gateway device, this method tries to overwrite it. If that is not desired, you can retrieve the gateway manually with get_gateway() and call add_port_mapping() on it, if any. Note that forwarding a well-known port (below 1024) with UPnP may fail depending on the device.

Depending on the gateway device, if a mapping for that port already exists, it will either be updated or it will refuse this command due to that conflict, especially if the existing mapping for that port wasn't created via UPnP or points to a different network address (or device) than this one.

If port_internal is 0 (the default), the same port number is used for both the external and the internal port (the port value).

The description (desc) is shown in some routers management UIs and can be used to point out which application added the mapping.

The mapping's lease duration can be limited by specifying a duration in seconds. The default of 0 means no duration, i.e. a permanent lease and notably some devices only support these permanent leases. Note that whether permanent or not, this is only a request and the gateway may still decide at any point to remove the mapping (which usually happens on a reboot of the gateway, when its external IP address changes, or on some models when it detects a port mapping has become inactive, i.e. had no traffic for multiple minutes). If not 0 (permanent), the allowed range according to spec is between 120 (2 minutes) and 86400 seconds (24 hours).

See UPNPResult for possible return values.

---

void clear_devices() 

Clears the list of discovered devices.

---

int delete_port_mapping(port: int, proto: String = "UDP") const 

Deletes the port mapping for the given port and protocol combination on the default gateway (see get_gateway()) if one exists. port must be a valid port between 1 and 65535, proto can be either "TCP" or "UDP". May be refused for mappings pointing to addresses other than this one, for well-known ports (below 1024), or for mappings not added via UPnP. See UPNPResult for possible return values.

---

int discover(timeout: int = 2000, ttl: int = 2, device_filter: String = "InternetGatewayDevice") 

Discovers local UPNPDevices. Clears the list of previously discovered devices.

Filters for IGD (InternetGatewayDevice) type devices by default, as those manage port forwarding. timeout is the time to wait for responses in milliseconds. ttl is the time-to-live; only touch this if you know what you're doing.

See UPNPResult for possible return values.

---

UPNPDevice get_device(index: int) const 

Returns the UPNPDevice at the given index.

---

int get_device_count() const 

Returns the number of discovered UPNPDevices.

---

UPNPDevice get_gateway() const 

Returns the default gateway. That is the first discovered UPNPDevice that is also a valid IGD (InternetGatewayDevice).

---

String query_external_address() const 

Returns the external IP address of the default gateway (see get_gateway()) as string. Returns an empty string on error.

---

void remove_device(index: int) 

Removes the device at index from the list of discovered devices.

---

void set_device(index: int, device: UPNPDevice) 

Sets the device at index from the list of discovered devices to device.
# UPNPDevice

Inherits: RefCounted < Object

Universal Plug and Play (UPnP) device.

## Description

Universal Plug and Play (UPnP) device. See UPNP for UPnP discovery and utility functions. Provides low-level access to UPNP control commands. Allows to manage port mappings (port forwarding) and to query network information of the device (like local and external IP address and status). Note that methods on this class are synchronous and block the calling thread.

## Properties

String | description_url | ""
String | igd_control_url | ""
String | igd_our_addr | ""
String | igd_service_type | ""
IGDStatus | igd_status | 9
String | service_type | ""

## Methods

int | add_port_mapping(port: int, port_internal: int = 0, desc: String = "", proto: String = "UDP", duration: int = 0) const
int | delete_port_mapping(port: int, proto: String = "UDP") const
bool | is_valid_gateway() const
String | query_external_address() const

---

## Enumerations

enum IGDStatus
IGDStatus IGD_STATUS_OK = 0

OK.

IGDStatus IGD_STATUS_HTTP_ERROR = 1

HTTP error.

IGDStatus IGD_STATUS_HTTP_EMPTY = 2

Empty HTTP response.

IGDStatus IGD_STATUS_NO_URLS = 3

Deprecated: This value is no longer used.

Returned response contained no URLs.

IGDStatus IGD_STATUS_NO_IGD = 4

Not a valid IGD.

IGDStatus IGD_STATUS_DISCONNECTED = 5

Disconnected.

IGDStatus IGD_STATUS_UNKNOWN_DEVICE = 6

Unknown device.

IGDStatus IGD_STATUS_INVALID_CONTROL = 7

Invalid control.

IGDStatus IGD_STATUS_MALLOC_ERROR = 8

Deprecated: This value is no longer used.

Memory allocation error.

IGDStatus IGD_STATUS_UNKNOWN_ERROR = 9

Unknown error.

---

## Property Descriptions

String description_url = "" 

- void set_description_url(value: String)
- String get_description_url()

URL to the device description.

---

String igd_control_url = "" 

- void set_igd_control_url(value: String)
- String get_igd_control_url()

IDG control URL.

---

String igd_our_addr = "" 

- void set_igd_our_addr(value: String)
- String get_igd_our_addr()

Address of the local machine in the network connecting it to this UPNPDevice.

---

String igd_service_type = "" 

- void set_igd_service_type(value: String)
- String get_igd_service_type()

IGD service type.

---

IGDStatus igd_status = 9 

- void set_igd_status(value: IGDStatus)
- IGDStatus get_igd_status()

IGD status.

---

String service_type = "" 

- void set_service_type(value: String)
- String get_service_type()

Service type.

---

## Method Descriptions

int add_port_mapping(port: int, port_internal: int = 0, desc: String = "", proto: String = "UDP", duration: int = 0) const 

Adds a port mapping to forward the given external port on this UPNPDevice for the given protocol to the local machine. See UPNP.add_port_mapping().

---

int delete_port_mapping(port: int, proto: String = "UDP") const 

Deletes the port mapping identified by the given port and protocol combination on this device. See UPNP.delete_port_mapping().

---

bool is_valid_gateway() const 

Returns true if this is a valid IGD (InternetGatewayDevice) which potentially supports port forwarding.

---

String query_external_address() const 

Returns the external IP address of this UPNPDevice or an empty string.
# WeakRef

Inherits: RefCounted < Object

Holds an Object. If the object is RefCounted, it doesn't update the reference count.

## Description

A weakref can hold a RefCounted without contributing to the reference counter. A weakref can be created from an Object using @GlobalScope.weakref(). If this object is not a reference, weakref still works, however, it does not have any effect on the object. Weakrefs are useful in cases where multiple classes have variables that refer to each other. Without weakrefs, using these classes could lead to memory leaks, since both references keep each other from being released. Making part of the variables a weakref can prevent this cyclic dependency, and allows the references to be released.

## Methods

Variant | get_ref() const

---

## Method Descriptions

Variant get_ref() const 

Returns the Object this weakref is referring to. Returns null if that object no longer exists.
# WebRTCDataChannel

Inherits: PacketPeer < RefCounted < Object

Inherited By: WebRTCDataChannelExtension

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Properties

WriteMode | write_mode | 1

## Methods

void | close()
int | get_buffered_amount() const
int | get_id() const
String | get_label() const
int | get_max_packet_life_time() const
int | get_max_retransmits() const
String | get_protocol() const
ChannelState | get_ready_state() const
bool | is_negotiated() const
bool | is_ordered() const
Error | poll()
bool | was_string_packet() const

---

## Enumerations

enum WriteMode
WriteMode WRITE_MODE_TEXT = 0

Tells the channel to send data over this channel as text. An external peer (non-Godot) would receive this as a string.

WriteMode WRITE_MODE_BINARY = 1

Tells the channel to send data over this channel as binary. An external peer (non-Godot) would receive this as array buffer or blob.

---

enum ChannelState
ChannelState STATE_CONNECTING = 0

The channel was created, but it's still trying to connect.

ChannelState STATE_OPEN = 1

The channel is currently open, and data can flow over it.

ChannelState STATE_CLOSING = 2

The channel is being closed, no new messages will be accepted, but those already in queue will be flushed.

ChannelState STATE_CLOSED = 3

The channel was closed, or connection failed.

---

## Property Descriptions

WriteMode write_mode = 1 

- void set_write_mode(value: WriteMode)
- WriteMode get_write_mode()

The transfer mode to use when sending outgoing packet. Either text or binary.

---

## Method Descriptions

void close() 

Closes this data channel, notifying the other peer.

---

int get_buffered_amount() const 

Returns the number of bytes currently queued to be sent over this channel.

---

int get_id() const 

Returns the ID assigned to this channel during creation (or auto-assigned during negotiation).

If the channel is not negotiated out-of-band the ID will only be available after the connection is established (will return 65535 until then).

---

String get_label() const 

Returns the label assigned to this channel during creation.

---

int get_max_packet_life_time() const 

Returns the maxPacketLifeTime value assigned to this channel during creation.

Will be 65535 if not specified.

---

int get_max_retransmits() const 

Returns the maxRetransmits value assigned to this channel during creation.

Will be 65535 if not specified.

---

String get_protocol() const 

Returns the sub-protocol assigned to this channel during creation. An empty string if not specified.

---

ChannelState get_ready_state() const 

Returns the current state of this channel.

---

bool is_negotiated() const 

Returns true if this channel was created with out-of-band configuration.

---

bool is_ordered() const 

Returns true if this channel was created with ordering enabled (default).

---

Error poll() 

Reserved, but not used for now.

---

bool was_string_packet() const 

Returns true if the last received packet was transferred as text. See write_mode.
# WebRTCDataChannelExtension

Inherits: WebRTCDataChannel < PacketPeer < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

void | _close() virtual required
int | _get_available_packet_count() virtual required const
int | _get_buffered_amount() virtual required const
int | _get_id() virtual required const
String | _get_label() virtual required const
int | _get_max_packet_life_time() virtual required const
int | _get_max_packet_size() virtual required const
int | _get_max_retransmits() virtual required const
Error | _get_packet(r_buffer: const uint8_t **, r_buffer_size: int32_t*) virtual
String | _get_protocol() virtual required const
ChannelState | _get_ready_state() virtual required const
WriteMode | _get_write_mode() virtual required const
bool | _is_negotiated() virtual required const
bool | _is_ordered() virtual required const
Error | _poll() virtual required
Error | _put_packet(buffer: const uint8_t*, buffer_size: int) virtual
void | _set_write_mode(write_mode: WriteMode) virtual required
bool | _was_string_packet() virtual required const

---

## Method Descriptions

void _close() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_available_packet_count() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_buffered_amount() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_id() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _get_label() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_max_packet_life_time() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_max_packet_size() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_max_retransmits() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _get_packet(r_buffer: const uint8_t **, r_buffer_size: int32_t*) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _get_protocol() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

ChannelState _get_ready_state() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

WriteMode _get_write_mode() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_negotiated() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_ordered() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _poll() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _put_packet(buffer: const uint8_t*, buffer_size: int) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_write_mode(write_mode: WriteMode) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _was_string_packet() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# WebRTCMultiplayerPeer

Inherits: MultiplayerPeer < PacketPeer < RefCounted < Object

A simple interface to create a peer-to-peer mesh network composed of WebRTCPeerConnection that is compatible with the MultiplayerAPI.

## Description

This class constructs a full mesh of WebRTCPeerConnection (one connection for each peer) that can be used as a MultiplayerAPI.multiplayer_peer.

You can add each WebRTCPeerConnection via add_peer() or remove them via remove_peer(). Peers must be added in WebRTCPeerConnection.STATE_NEW state to allow it to create the appropriate channels. This class will not create offers nor set descriptions, it will only poll them, and notify connections and disconnections.

When creating the peer via create_client() or create_server() the MultiplayerPeer.is_server_relay_supported() method will return true enabling peer exchange and packet relaying when supported by the MultiplayerAPI implementation.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Methods

Error | add_peer(peer: WebRTCPeerConnection, peer_id: int, unreliable_lifetime: int = 1)
Error | create_client(peer_id: int, channels_config: Array = [])
Error | create_mesh(peer_id: int, channels_config: Array = [])
Error | create_server(channels_config: Array = [])
Dictionary | get_peer(peer_id: int)
Dictionary | get_peers()
bool | has_peer(peer_id: int)
void | remove_peer(peer_id: int)

---

## Method Descriptions

Error add_peer(peer: WebRTCPeerConnection, peer_id: int, unreliable_lifetime: int = 1) 

Add a new peer to the mesh with the given peer_id. The WebRTCPeerConnection must be in state WebRTCPeerConnection.STATE_NEW.

Three channels will be created for reliable, unreliable, and ordered transport. The value of unreliable_lifetime will be passed to the "maxPacketLifetime" option when creating unreliable and ordered channels (see WebRTCPeerConnection.create_data_channel()).

---

Error create_client(peer_id: int, channels_config: Array = []) 

Initialize the multiplayer peer as a client with the given peer_id (must be between 2 and 2147483647). In this mode, you should only call add_peer() once and with peer_id of 1. This mode enables MultiplayerPeer.is_server_relay_supported(), allowing the upper MultiplayerAPI layer to perform peer exchange and packet relaying.

You can optionally specify a channels_config array of TransferMode which will be used to create extra channels (WebRTC only supports one transfer mode per channel).

---

Error create_mesh(peer_id: int, channels_config: Array = []) 

Initialize the multiplayer peer as a mesh (i.e. all peers connect to each other) with the given peer_id (must be between 1 and 2147483647).

---

Error create_server(channels_config: Array = []) 

Initialize the multiplayer peer as a server (with unique ID of 1). This mode enables MultiplayerPeer.is_server_relay_supported(), allowing the upper MultiplayerAPI layer to perform peer exchange and packet relaying.

You can optionally specify a channels_config array of TransferMode which will be used to create extra channels (WebRTC only supports one transfer mode per channel).

---

Dictionary get_peer(peer_id: int) 

Returns a dictionary representation of the peer with given peer_id with three keys. "connection" containing the WebRTCPeerConnection to this peer, "channels" an array of three WebRTCDataChannel, and "connected" a boolean representing if the peer connection is currently connected (all three channels are open).

---

Dictionary get_peers() 

Returns a dictionary which keys are the peer ids and values the peer representation as in get_peer().

---

bool has_peer(peer_id: int) 

Returns true if the given peer_id is in the peers map (it might not be connected though).

---

void remove_peer(peer_id: int) 

Remove the peer with given peer_id from the mesh. If the peer was connected, and MultiplayerPeer.peer_connected was emitted for it, then MultiplayerPeer.peer_disconnected will be emitted.
# WebRTCPeerConnection

Inherits: RefCounted < Object

Inherited By: WebRTCPeerConnectionExtension

Interface to a WebRTC peer connection.

## Description

A WebRTC connection between the local computer and a remote peer. Provides an interface to connect, maintain, and monitor the connection.

Setting up a WebRTC connection between two peers may not seem a trivial task, but it can be broken down into 3 main steps:

- The peer that wants to initiate the connection (A from now on) creates an offer and sends it to the other peer (B from now on).
- B receives the offer, generates an answer, and sends it to A.
- A and B then generate and exchange ICE candidates with each other.

After these steps, the connection should be established. Refer to the linked tutorials for details.

## Tutorials

- WebRTC documentation
- High-level multiplayer

## Methods

Error | add_ice_candidate(media: String, index: int, name: String)
void | close()
WebRTCDataChannel | create_data_channel(label: String, options: Dictionary = {})
Error | create_offer()
ConnectionState | get_connection_state() const
GatheringState | get_gathering_state() const
SignalingState | get_signaling_state() const
Error | initialize(configuration: Dictionary = {})
Error | poll()
void | set_default_extension(extension_class: StringName) static
Error | set_local_description(type: String, sdp: String)
Error | set_remote_description(type: String, sdp: String)

---

## Signals

data_channel_received(channel: WebRTCDataChannel) 

Emitted when a new in-band channel is received, i.e. when the channel was created with negotiated: false (default).

The object will be an instance of WebRTCDataChannel. You must keep a reference of it or it will be closed automatically. See create_data_channel().

---

ice_candidate_created(media: String, index: int, name: String) 

Emitted when a new ICE candidate has been created. The three parameters are meant to be passed to the remote peer over the signaling server.

---

session_description_created(type: String, sdp: String) 

Emitted after a successful call to create_offer() or set_remote_description() (when it generates an answer). The parameters are meant to be passed to set_local_description() on this object, and sent to the remote peer over the signaling server.

---

## Enumerations

enum ConnectionState
ConnectionState STATE_NEW = 0

The connection is new, data channels and an offer can be created in this state.

ConnectionState STATE_CONNECTING = 1

The peer is connecting, ICE is in progress, none of the transports has failed.

ConnectionState STATE_CONNECTED = 2

The peer is connected, all ICE transports are connected.

ConnectionState STATE_DISCONNECTED = 3

At least one ICE transport is disconnected.

ConnectionState STATE_FAILED = 4

One or more of the ICE transports failed.

ConnectionState STATE_CLOSED = 5

The peer connection is closed (after calling close() for example).

---

enum GatheringState
GatheringState GATHERING_STATE_NEW = 0

The peer connection was just created and hasn't done any networking yet.

GatheringState GATHERING_STATE_GATHERING = 1

The ICE agent is in the process of gathering candidates for the connection.

GatheringState GATHERING_STATE_COMPLETE = 2

The ICE agent has finished gathering candidates. If something happens that requires collecting new candidates, such as a new interface being added or the addition of a new ICE server, the state will revert to gathering to gather those candidates.

---

enum SignalingState
SignalingState SIGNALING_STATE_STABLE = 0

There is no ongoing exchange of offer and answer underway. This may mean that the WebRTCPeerConnection is new (STATE_NEW) or that negotiation is complete and a connection has been established (STATE_CONNECTED).

SignalingState SIGNALING_STATE_HAVE_LOCAL_OFFER = 1

The local peer has called set_local_description(), passing in SDP representing an offer (usually created by calling create_offer()), and the offer has been applied successfully.

SignalingState SIGNALING_STATE_HAVE_REMOTE_OFFER = 2

The remote peer has created an offer and used the signaling server to deliver it to the local peer, which has set the offer as the remote description by calling set_remote_description().

SignalingState SIGNALING_STATE_HAVE_LOCAL_PRANSWER = 3

The offer sent by the remote peer has been applied and an answer has been created and applied by calling set_local_description(). This provisional answer describes the supported media formats and so forth, but may not have a complete set of ICE candidates included. Further candidates will be delivered separately later.

SignalingState SIGNALING_STATE_HAVE_REMOTE_PRANSWER = 4

A provisional answer has been received and successfully applied in response to an offer previously sent and established by calling set_local_description().

SignalingState SIGNALING_STATE_CLOSED = 5

The WebRTCPeerConnection has been closed.

---

## Method Descriptions

Error add_ice_candidate(media: String, index: int, name: String) 

Add an ice candidate generated by a remote peer (and received over the signaling server). See ice_candidate_created.

---

void close() 

Close the peer connection and all data channels associated with it.

Note: You cannot reuse this object for a new connection unless you call initialize().

---

WebRTCDataChannel create_data_channel(label: String, options: Dictionary = {}) 

Returns a new WebRTCDataChannel (or null on failure) with given label and optionally configured via the options dictionary. This method can only be called when the connection is in state STATE_NEW.

There are two ways to create a working data channel: either call create_data_channel() on only one of the peer and listen to data_channel_received on the other, or call create_data_channel() on both peers, with the same values, and the "negotiated" option set to true.

Valid options are:

```gdscript
{
    "negotiated": true, # When set to true (default off), means the channel is negotiated out of band. "id" must be set too. "data_channel_received" will not be called.
    "id": 1, # When "negotiated" is true this value must also be set to the same value on both peer.
    # Only one of maxRetransmits and maxPacketLifeTime can be specified, not both. They make the channel unreliable (but also better at real time).
    "maxRetransmits": 1, # Specify the maximum number of attempt the peer will make to retransmits packets if they are not acknowledged.
    "maxPacketLifeTime": 100, # Specify the maximum amount of time before giving up retransmitions of unacknowledged packets (in milliseconds).
    "ordered": true, # When in unreliable mode (i.e. either "maxRetransmits" or "maxPacketLifetime" is set), "ordered" (true by default) specify if packet ordering is to be enforced.
    "protocol": "my-custom-protocol", # A custom sub-protocol string for this channel.
}
```

Note: You must keep a reference to channels created this way, or it will be closed.

---

Error create_offer() 

Creates a new SDP offer to start a WebRTC connection with a remote peer. At least one WebRTCDataChannel must have been created before calling this method.

If this functions returns @GlobalScope.OK, session_description_created will be called when the session is ready to be sent.

---

ConnectionState get_connection_state() const 

Returns the connection state.

---

GatheringState get_gathering_state() const 

Returns the ICE GatheringState of the connection. This lets you detect, for example, when collection of ICE candidates has finished.

---

SignalingState get_signaling_state() const 

Returns the signaling state on the local end of the connection while connecting or reconnecting to another peer.

---

Error initialize(configuration: Dictionary = {}) 

Re-initialize this peer connection, closing any previously active connection, and going back to state STATE_NEW. A dictionary of configuration options can be passed to configure the peer connection.

Valid configuration options are:

```gdscript
{
    "iceServers": [
        {
            "urls": [ "stun:stun.example.com:3478" ], # One or more STUN servers.
        },
        {
            "urls": [ "turn:turn.example.com:3478" ], # One or more TURN servers.
            "username": "a_username", # Optional username for the TURN server.
            "credential": "a_password", # Optional password for the TURN server.
        }
    ]
}
```

---

Error poll() 

Call this method frequently (e.g. in Node._process() or Node._physics_process()) to properly receive signals.

---

void set_default_extension(extension_class: StringName) static 

Sets the extension_class as the default WebRTCPeerConnectionExtension returned when creating a new WebRTCPeerConnection.

---

Error set_local_description(type: String, sdp: String) 

Sets the SDP description of the local peer. This should be called in response to session_description_created.

After calling this function the peer will start emitting ice_candidate_created (unless an Error different from @GlobalScope.OK is returned).

---

Error set_remote_description(type: String, sdp: String) 

Sets the SDP description of the remote peer. This should be called with the values generated by a remote peer and received over the signaling server.

If type is "offer" the peer will emit session_description_created with the appropriate answer.

If type is "answer" the peer will start emitting ice_candidate_created.
# WebRTCPeerConnectionExtension

Inherits: WebRTCPeerConnection < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

Error | _add_ice_candidate(sdp_mid_name: String, sdp_mline_index: int, sdp_name: String) virtual required
void | _close() virtual required
WebRTCDataChannel | _create_data_channel(label: String, config: Dictionary) virtual required
Error | _create_offer() virtual required
ConnectionState | _get_connection_state() virtual required const
GatheringState | _get_gathering_state() virtual required const
SignalingState | _get_signaling_state() virtual required const
Error | _initialize(config: Dictionary) virtual required
Error | _poll() virtual required
Error | _set_local_description(type: String, sdp: String) virtual required
Error | _set_remote_description(type: String, sdp: String) virtual required

---

## Method Descriptions

Error _add_ice_candidate(sdp_mid_name: String, sdp_mline_index: int, sdp_name: String) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _close() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

WebRTCDataChannel _create_data_channel(label: String, config: Dictionary) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _create_offer() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

ConnectionState _get_connection_state() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

GatheringState _get_gathering_state() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

SignalingState _get_signaling_state() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _initialize(config: Dictionary) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _poll() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _set_local_description(type: String, sdp: String) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _set_remote_description(type: String, sdp: String) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# WebSocketMultiplayerPeer

Inherits: MultiplayerPeer < PacketPeer < RefCounted < Object

Base class for WebSocket server and client.

## Description

Base class for WebSocket server and client, allowing them to be used as multiplayer peer for the MultiplayerAPI.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Properties

PackedStringArray | handshake_headers | PackedStringArray()
float | handshake_timeout | 3.0
int | inbound_buffer_size | 65535
int | max_queued_packets | 4096
int | outbound_buffer_size | 65535
PackedStringArray | supported_protocols | PackedStringArray()

## Methods

Error | create_client(url: String, tls_client_options: TLSOptions = null)
Error | create_server(port: int, bind_address: String = "*", tls_server_options: TLSOptions = null)
WebSocketPeer | get_peer(peer_id: int) const
String | get_peer_address(id: int) const
int | get_peer_port(id: int) const

---

## Property Descriptions

PackedStringArray handshake_headers = PackedStringArray() 

- void set_handshake_headers(value: PackedStringArray)
- PackedStringArray get_handshake_headers()

The extra headers to use during handshake. See WebSocketPeer.handshake_headers for more details.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

float handshake_timeout = 3.0 

- void set_handshake_timeout(value: float)
- float get_handshake_timeout()

The maximum time each peer can stay in a connecting state before being dropped.

---

int inbound_buffer_size = 65535 

- void set_inbound_buffer_size(value: int)
- int get_inbound_buffer_size()

The inbound buffer size for connected peers. See WebSocketPeer.inbound_buffer_size for more details.

---

int max_queued_packets = 4096 

- void set_max_queued_packets(value: int)
- int get_max_queued_packets()

The maximum number of queued packets for connected peers. See WebSocketPeer.max_queued_packets for more details.

---

int outbound_buffer_size = 65535 

- void set_outbound_buffer_size(value: int)
- int get_outbound_buffer_size()

The outbound buffer size for connected peers. See WebSocketPeer.outbound_buffer_size for more details.

---

PackedStringArray supported_protocols = PackedStringArray() 

- void set_supported_protocols(value: PackedStringArray)
- PackedStringArray get_supported_protocols()

The supported WebSocket sub-protocols. See WebSocketPeer.supported_protocols for more details.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

## Method Descriptions

Error create_client(url: String, tls_client_options: TLSOptions = null) 

Starts a new multiplayer client connecting to the given url. TLS certificates will be verified against the hostname when connecting using the wss:// protocol. You can pass the optional tls_client_options parameter to customize the trusted certification authorities, or disable the common name verification. See TLSOptions.client() and TLSOptions.client_unsafe().

Note: It is recommended to specify the scheme part of the URL, i.e. the url should start with either ws:// or wss://.

---

Error create_server(port: int, bind_address: String = "*", tls_server_options: TLSOptions = null) 

Starts a new multiplayer server listening on the given port. You can optionally specify a bind_address, and provide valid tls_server_options to use TLS. See TLSOptions.server().

---

WebSocketPeer get_peer(peer_id: int) const 

Returns the WebSocketPeer associated to the given peer_id.

---

String get_peer_address(id: int) const 

Returns the IP address of the given peer.

---

int get_peer_port(id: int) const 

Returns the remote port of the given peer.
# WebSocketPeer

Inherits: PacketPeer < RefCounted < Object

A WebSocket connection.

## Description

This class represents WebSocket connection, and can be used as a WebSocket client (RFC 6455 [https://datatracker.ietf.org/doc/html/rfc6455]-compliant) or as a remote peer of a WebSocket server.

You can send WebSocket binary frames using PacketPeer.put_packet(), and WebSocket text frames using send() (prefer text frames when interacting with text-based API). You can check the frame type of the last packet via was_string_packet().

To start a WebSocket client, first call connect_to_url(), then regularly call poll() (e.g. during Node process). You can query the socket state via get_ready_state(), get the number of pending packets using PacketPeer.get_available_packet_count(), and retrieve them via PacketPeer.get_packet().

```
extends Node
var socket = WebSocketPeer.new()
func _ready():
    socket.connect_to_url("wss://example.com")
func _process(delta):
    socket.poll()
    var state = socket.get_ready_state()
    if state == WebSocketPeer.STATE_OPEN:
        while socket.get_available_packet_count():
            print("Packet: ", socket.get_packet())
    elif state == WebSocketPeer.STATE_CLOSING:
        # Keep polling to achieve proper close.
        pass
    elif state == WebSocketPeer.STATE_CLOSED:
        var code = socket.get_close_code()
        var reason = socket.get_close_reason()
        print("WebSocket closed with code: %d, reason %s. Clean: %s" % [code, reason, code != -1])
        set_process(false) # Stop processing.
```

To use the peer as part of a WebSocket server refer to accept_stream() and the online tutorial.

## Properties

PackedStringArray | handshake_headers | PackedStringArray()
float | heartbeat_interval | 0.0
int | inbound_buffer_size | 65535
int | max_queued_packets | 4096
int | outbound_buffer_size | 65535
PackedStringArray | supported_protocols | PackedStringArray()

## Methods

Error | accept_stream(stream: StreamPeer)
void | close(code: int = 1000, reason: String = "")
Error | connect_to_url(url: String, tls_client_options: TLSOptions = null)
int | get_close_code() const
String | get_close_reason() const
String | get_connected_host() const
int | get_connected_port() const
int | get_current_outbound_buffered_amount() const
State | get_ready_state() const
String | get_requested_url() const
String | get_selected_protocol() const
void | poll()
Error | send(message: PackedByteArray, write_mode: WriteMode = 1)
Error | send_text(message: String)
void | set_no_delay(enabled: bool)
bool | was_string_packet() const

---

## Enumerations

enum WriteMode
WriteMode WRITE_MODE_TEXT = 0

Specifies that WebSockets messages should be transferred as text payload (only valid UTF-8 is allowed).

WriteMode WRITE_MODE_BINARY = 1

Specifies that WebSockets messages should be transferred as binary payload (any byte combination is allowed).

---

enum State
State STATE_CONNECTING = 0

Socket has been created. The connection is not yet open.

State STATE_OPEN = 1

The connection is open and ready to communicate.

State STATE_CLOSING = 2

The connection is in the process of closing. This means a close request has been sent to the remote peer but confirmation has not been received.

State STATE_CLOSED = 3

The connection is closed or couldn't be opened.

---

## Property Descriptions

PackedStringArray handshake_headers = PackedStringArray() 

- void set_handshake_headers(value: PackedStringArray)
- PackedStringArray get_handshake_headers()

The extra HTTP headers to be sent during the WebSocket handshake.

Note: Not supported in Web exports due to browsers' restrictions.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

float heartbeat_interval = 0.0 

- void set_heartbeat_interval(value: float)
- float get_heartbeat_interval()

The interval (in seconds) at which the peer will automatically send WebSocket "ping" control frames. When set to 0, no "ping" control frames will be sent.

Note: Has no effect in Web exports due to browser restrictions.

---

int inbound_buffer_size = 65535 

- void set_inbound_buffer_size(value: int)
- int get_inbound_buffer_size()

The size of the input buffer in bytes (roughly the maximum amount of memory that will be allocated for the inbound packets).

---

int max_queued_packets = 4096 

- void set_max_queued_packets(value: int)
- int get_max_queued_packets()

The maximum amount of packets that will be allowed in the queues (both inbound and outbound).

---

int outbound_buffer_size = 65535 

- void set_outbound_buffer_size(value: int)
- int get_outbound_buffer_size()

The size of the input buffer in bytes (roughly the maximum amount of memory that will be allocated for the outbound packets).

---

PackedStringArray supported_protocols = PackedStringArray() 

- void set_supported_protocols(value: PackedStringArray)
- PackedStringArray get_supported_protocols()

The WebSocket sub-protocols allowed during the WebSocket handshake.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

## Method Descriptions

Error accept_stream(stream: StreamPeer) 

Accepts a peer connection performing the HTTP handshake as a WebSocket server. The stream must be a valid TCP stream retrieved via TCPServer.take_connection(), or a TLS stream accepted via StreamPeerTLS.accept_stream().

Note: Not supported in Web exports due to browsers' restrictions.

---

void close(code: int = 1000, reason: String = "") 

Closes this WebSocket connection.

code is the status code for the closure (see RFC 6455 section 7.4 [https://datatracker.ietf.org/doc/html/rfc6455#section-7.4.1] for a list of valid status codes). If code is negative, the connection will be closed immediately without notifying the remote peer.

reason is the human-readable reason for closing the connection. It can be any UTF-8 string that's smaller than 123 bytes.

Note: To achieve a clean closure, you will need to keep polling until STATE_CLOSED is reached.

Note: The Web export might not support all status codes. Please refer to browser-specific documentation for more details.

---

Error connect_to_url(url: String, tls_client_options: TLSOptions = null) 

Connects to the given URL. TLS certificates will be verified against the hostname when connecting using the wss:// protocol. You can pass the optional tls_client_options parameter to customize the trusted certification authorities, or disable the common name verification. See TLSOptions.client() and TLSOptions.client_unsafe().

Note: This method is non-blocking, and will return @GlobalScope.OK before the connection is established as long as the provided parameters are valid and the peer is not in an invalid state (e.g. already connected). Regularly call poll() (e.g. during Node process) and check the result of get_ready_state() to know whether the connection succeeds or fails.

Note: To avoid mixed content warnings or errors in Web, you may have to use a url that starts with wss:// (secure) instead of ws://. When doing so, make sure to use the fully qualified domain name that matches the one defined in the server's TLS certificate. Do not connect directly via the IP address for wss:// connections, as it won't match with the TLS certificate.

---

int get_close_code() const 

Returns the received WebSocket close frame status code, or -1 when the connection was not cleanly closed. Only call this method when get_ready_state() returns STATE_CLOSED.

---

String get_close_reason() const 

Returns the received WebSocket close frame status reason string. Only call this method when get_ready_state() returns STATE_CLOSED.

---

String get_connected_host() const 

Returns the IP address of the connected peer.

Note: Not available in the Web export.

---

int get_connected_port() const 

Returns the remote port of the connected peer.

Note: Not available in the Web export.

---

int get_current_outbound_buffered_amount() const 

Returns the current amount of data in the outbound websocket buffer. Note: Web exports use WebSocket.bufferedAmount, while other platforms use an internal buffer.

---

State get_ready_state() const 

Returns the ready state of the connection.

---

String get_requested_url() const 

Returns the URL requested by this peer. The URL is derived from the url passed to connect_to_url() or from the HTTP headers when acting as server (i.e. when using accept_stream()).

---

String get_selected_protocol() const 

Returns the selected WebSocket sub-protocol for this connection or an empty string if the sub-protocol has not been selected yet.

---

void poll() 

Updates the connection state and receive incoming packets. Call this function regularly to keep it in a clean state.

---

Error send(message: PackedByteArray, write_mode: WriteMode = 1) 

Sends the given message using the desired write_mode. When sending a String, prefer using send_text().

---

Error send_text(message: String) 

Sends the given message using WebSocket text mode. Prefer this method over PacketPeer.put_packet() when interacting with third-party text-based API (e.g. when using JSON formatted messages).

---

void set_no_delay(enabled: bool) 

Disable Nagle's algorithm on the underlying TCP socket (default). See StreamPeerTCP.set_no_delay() for more information.

Note: Not available in the Web export.

---

bool was_string_packet() const 

Returns true if the last received packet was sent as a text payload. See WriteMode.
# WebXRInterface

Inherits: XRInterface < RefCounted < Object

XR interface using WebXR.

## Description

WebXR is an open standard that allows creating VR and AR applications that run in the web browser.

As such, this interface is only available when running in Web exports.

WebXR supports a wide range of devices, from the very capable (like Valve Index, HTC Vive, Oculus Rift and Quest) down to the much less capable (like Google Cardboard, Oculus Go, GearVR, or plain smartphones).

Since WebXR is based on JavaScript, it makes extensive use of callbacks, which means that WebXRInterface is forced to use signals, where other XR interfaces would instead use functions that return a result immediately. This makes WebXRInterface quite a bit more complicated to initialize than other XR interfaces.

Here's the minimum code required to start an immersive VR session:

```gdscript
extends Node3D
var webxr_interface
var vr_supported = false
func _ready():
    # We assume this node has a button as a child.
    # This button is for the user to consent to entering immersive VR mode.
    $Button.pressed.connect(self._on_button_pressed)
    webxr_interface = XRServer.find_interface("WebXR")
    if webxr_interface:
        # WebXR uses a lot of asynchronous callbacks, so we connect to various
        # signals in order to receive them.
        webxr_interface.session_supported.connect(self._webxr_session_supported)
        webxr_interface.session_started.connect(self._webxr_session_started)
        webxr_interface.session_ended.connect(self._webxr_session_ended)
        webxr_interface.session_failed.connect(self._webxr_session_failed)
        # This returns immediately - our _webxr_session_supported() method
        # (which we connected to the "session_supported" signal above) will
        # be called sometime later to let us know if it's supported or not.
        webxr_interface.is_session_supported("immersive-vr")
func _webxr_session_supported(session_mode, supported):
    if session_mode == 'immersive-vr':
        vr_supported = supported
func _on_button_pressed():
    if not vr_supported:
        OS.alert("Your browser doesn't support VR")
        return
    # We want an immersive VR session, as opposed to AR ('immersive-ar') or a
    # simple 3DoF viewer ('viewer').
    webxr_interface.session_mode = 'immersive-vr'
    # 'bounded-floor' is room scale, 'local-floor' is a standing or sitting
    # experience (it puts you 1.6m above the ground if you have 3DoF headset),
    # whereas as 'local' puts you down at the XROrigin.
    # This list means it'll first try to request 'bounded-floor', then
    # fallback on 'local-floor' and ultimately 'local', if nothing else is
    # supported.
    webxr_interface.requested_reference_space_types = 'bounded-floor, local-floor, local'
    # In order to use 'local-floor' or 'bounded-floor' we must also
    # mark the features as required or optional. By including 'hand-tracking'
    # as an optional feature, it will be enabled if supported.
    webxr_interface.required_features = 'local-floor'
    webxr_interface.optional_features = 'bounded-floor, hand-tracking'
    # This will return false if we're unable to even request the session,
    # however, it can still fail asynchronously later in the process, so we
    # only know if it's really succeeded or failed when our
    # _webxr_session_started() or _webxr_session_failed() methods are called.
    if not webxr_interface.initialize():
        OS.alert("Failed to initialize")
        return
func _webxr_session_started():
    $Button.visible = false
    # This tells Godot to start rendering to the headset.
    get_viewport().use_xr = true
    # This will be the reference space type you ultimately got, out of the
    # types that you requested above. This is useful if you want the game to
    # work a little differently in 'bounded-floor' versus 'local-floor'.
    print("Reference space type: ", webxr_interface.reference_space_type)
    # This will be the list of features that were successfully enabled
    # (except on browsers that don't support this property).
    print("Enabled features: ", webxr_interface.enabled_features)
func _webxr_session_ended():
    $Button.visible = true
    # If the user exits immersive mode, then we tell Godot to render to the web
    # page again.
    get_viewport().use_xr = false
func _webxr_session_failed(message):
    OS.alert("Failed to initialize: " + message)
```

There are a couple ways to handle "controller" input:

- Using XRController3D nodes and their XRController3D.button_pressed and XRController3D.button_released signals. This is how controllers are typically handled in XR apps in Godot, however, this will only work with advanced VR controllers like the Oculus Touch or Index controllers, for example.
- Using the select, squeeze and related signals. This method will work for both advanced VR controllers, and non-traditional input sources like a tap on the screen, a spoken voice command or a button press on the device itself.

You can use both methods to allow your game or app to support a wider or narrower set of devices and input methods, or to allow more advanced interactions with more advanced devices.

## Tutorials

- How to make a VR game for WebXR with Godot 4 [https://www.snopekgames.com/tutorial/2023/how-make-vr-game-webxr-godot-4]

## Properties

String | enabled_features
String | optional_features
String | reference_space_type
String | requested_reference_space_types
String | required_features
String | session_mode
String | visibility_state

## Methods

Array | get_available_display_refresh_rates() const
float | get_display_refresh_rate() const
TargetRayMode | get_input_source_target_ray_mode(input_source_id: int) const
XRControllerTracker | get_input_source_tracker(input_source_id: int) const
bool | is_input_source_active(input_source_id: int) const
void | is_session_supported(session_mode: String)
void | set_display_refresh_rate(refresh_rate: float)

---

## Signals

display_refresh_rate_changed() 

Emitted after the display's refresh rate has changed.

---

reference_space_reset() 

Emitted to indicate that the reference space has been reset or reconfigured.

When (or whether) this is emitted depends on the user's browser or device, but may include when the user has changed the dimensions of their play space (which you may be able to access via XRInterface.get_play_area()) or pressed/held a button to recenter their position.

See WebXR's XRReferenceSpace reset event [https://developer.mozilla.org/en-US/docs/Web/API/XRReferenceSpace/reset_event] for more information.

---

select(input_source_id: int) 

Emitted after one of the input sources has finished its "primary action".

Use get_input_source_tracker() and get_input_source_target_ray_mode() to get more information about the input source.

---

selectend(input_source_id: int) 

Emitted when one of the input sources has finished its "primary action".

Use get_input_source_tracker() and get_input_source_target_ray_mode() to get more information about the input source.

---

selectstart(input_source_id: int) 

Emitted when one of the input source has started its "primary action".

Use get_input_source_tracker() and get_input_source_target_ray_mode() to get more information about the input source.

---

session_ended() 

Emitted when the user ends the WebXR session (which can be done using UI from the browser or device).

At this point, you should do get_viewport().use_xr = false to instruct Godot to resume rendering to the screen.

---

session_failed(message: String) 

Emitted by XRInterface.initialize() if the session fails to start.

message may optionally contain an error message from WebXR, or an empty string if no message is available.

---

session_started() 

Emitted by XRInterface.initialize() if the session is successfully started.

At this point, it's safe to do get_viewport().use_xr = true to instruct Godot to start rendering to the XR device.

---

session_supported(session_mode: String, supported: bool) 

Emitted by is_session_supported() to indicate if the given session_mode is supported or not.

---

squeeze(input_source_id: int) 

Emitted after one of the input sources has finished its "primary squeeze action".

Use get_input_source_tracker() and get_input_source_target_ray_mode() to get more information about the input source.

---

squeezeend(input_source_id: int) 

Emitted when one of the input sources has finished its "primary squeeze action".

Use get_input_source_tracker() and get_input_source_target_ray_mode() to get more information about the input source.

---

squeezestart(input_source_id: int) 

Emitted when one of the input sources has started its "primary squeeze action".

Use get_input_source_tracker() and get_input_source_target_ray_mode() to get more information about the input source.

---

visibility_state_changed() 

Emitted when visibility_state has changed.

---

## Enumerations

enum TargetRayMode
TargetRayMode TARGET_RAY_MODE_UNKNOWN = 0

We don't know the target ray mode.

TargetRayMode TARGET_RAY_MODE_GAZE = 1

Target ray originates at the viewer's eyes and points in the direction they are looking.

TargetRayMode TARGET_RAY_MODE_TRACKED_POINTER = 2

Target ray from a handheld pointer, most likely a VR touch controller.

TargetRayMode TARGET_RAY_MODE_SCREEN = 3

Target ray from touch screen, mouse or other tactile input device.

---

## Property Descriptions

String enabled_features 

- String get_enabled_features()

A comma-separated list of features that were successfully enabled by XRInterface.initialize() when setting up the WebXR session.

This may include features requested by setting required_features and optional_features, and will only be available after session_started has been emitted.

Note: This may not be support by all web browsers, in which case it will be an empty string.

---

String optional_features 

- void set_optional_features(value: String)
- String get_optional_features()

A comma-seperated list of optional features used by XRInterface.initialize() when setting up the WebXR session.

If a user's browser or device doesn't support one of the given features, initialization will continue, but you won't be able to use the requested feature.

This doesn't have any effect on the interface when already initialized.

See the MDN documentation on WebXR's session features [https://developer.mozilla.org/en-US/docs/Web/API/XRSystem/requestSession#session_features] for a list of possible values.

---

String reference_space_type 

- String get_reference_space_type()

The reference space type (from the list of requested types set in the requested_reference_space_types property), that was ultimately used by XRInterface.initialize() when setting up the WebXR session.

Possible values come from WebXR's XRReferenceSpaceType [https://developer.mozilla.org/en-US/docs/Web/API/XRReferenceSpaceType]. If you want to use a particular reference space type, it must be listed in either required_features or optional_features.

---

String requested_reference_space_types 

- void set_requested_reference_space_types(value: String)
- String get_requested_reference_space_types()

A comma-seperated list of reference space types used by XRInterface.initialize() when setting up the WebXR session.

The reference space types are requested in order, and the first one supported by the user's device or browser will be used. The reference_space_type property contains the reference space type that was ultimately selected.

This doesn't have any effect on the interface when already initialized.

Possible values come from WebXR's XRReferenceSpaceType [https://developer.mozilla.org/en-US/docs/Web/API/XRReferenceSpaceType]. If you want to use a particular reference space type, it must be listed in either required_features or optional_features.

---

String required_features 

- void set_required_features(value: String)
- String get_required_features()

A comma-seperated list of required features used by XRInterface.initialize() when setting up the WebXR session.

If a user's browser or device doesn't support one of the given features, initialization will fail and session_failed will be emitted.

This doesn't have any effect on the interface when already initialized.

See the MDN documentation on WebXR's session features [https://developer.mozilla.org/en-US/docs/Web/API/XRSystem/requestSession#session_features] for a list of possible values.

---

String session_mode 

- void set_session_mode(value: String)
- String get_session_mode()

The session mode used by XRInterface.initialize() when setting up the WebXR session.

This doesn't have any effect on the interface when already initialized.

Possible values come from WebXR's XRSessionMode [https://developer.mozilla.org/en-US/docs/Web/API/XRSessionMode], including: "immersive-vr", "immersive-ar", and "inline".

---

String visibility_state 

- String get_visibility_state()

Indicates if the WebXR session's imagery is visible to the user.

Possible values come from WebXR's XRVisibilityState [https://developer.mozilla.org/en-US/docs/Web/API/XRVisibilityState], including "hidden", "visible", and "visible-blurred".

---

## Method Descriptions

Array get_available_display_refresh_rates() const 

Returns display refresh rates supported by the current HMD. Only returned if this feature is supported by the web browser and after the interface has been initialized.

---

float get_display_refresh_rate() const 

Returns the display refresh rate for the current HMD. Not supported on all HMDs and browsers. It may not report an accurate value until after using set_display_refresh_rate().

---

TargetRayMode get_input_source_target_ray_mode(input_source_id: int) const 

Returns the target ray mode for the given input_source_id.

This can help interpret the input coming from that input source. See XRInputSource.targetRayMode [https://developer.mozilla.org/en-US/docs/Web/API/XRInputSource/targetRayMode] for more information.

---

XRControllerTracker get_input_source_tracker(input_source_id: int) const 

Gets an XRControllerTracker for the given input_source_id.

In the context of WebXR, an input source can be an advanced VR controller like the Oculus Touch or Index controllers, or even a tap on the screen, a spoken voice command or a button press on the device itself. When a non-traditional input source is used, interpret the position and orientation of the XRPositionalTracker as a ray pointing at the object the user wishes to interact with.

Use this method to get information about the input source that triggered one of these signals:

- selectstart
- select
- selectend
- squeezestart
- squeeze
- squeezestart

---

bool is_input_source_active(input_source_id: int) const 

Returns true if there is an active input source with the given input_source_id.

---

void is_session_supported(session_mode: String) 

Checks if the given session_mode is supported by the user's browser.

Possible values come from WebXR's XRSessionMode [https://developer.mozilla.org/en-US/docs/Web/API/XRSessionMode], including: "immersive-vr", "immersive-ar", and "inline".

This method returns nothing, instead it emits the session_supported signal with the result.

---

void set_display_refresh_rate(refresh_rate: float) 

Sets the display refresh rate for the current HMD. Not supported on all HMDs and browsers. It won't take effect right away until after display_refresh_rate_changed is emitted.
# WorkerThreadPool

Inherits: Object

A singleton that allocates some Threads on startup, used to offload tasks to these threads.

## Description

The WorkerThreadPool singleton allocates a set of Threads (called worker threads) on project startup and provides methods for offloading tasks to them. This can be used for simple multithreading without having to create Threads.

Tasks hold the Callable to be run by the threads. WorkerThreadPool can be used to create regular tasks, which will be taken by one worker thread, or group tasks, which can be distributed between multiple worker threads. Group tasks execute the Callable multiple times, which makes them useful for iterating over a lot of elements, such as the enemies in an arena.

Here's a sample on how to offload an expensive function to worker threads:

```
var enemies = [] # An array to be filled with enemies.
func process_enemy_ai(enemy_index):
    var processed_enemy = enemies[enemy_index]
    # Expensive logic...
func _process(delta):
    var task_id = WorkerThreadPool.add_group_task(process_enemy_ai, enemies.size())
    # Other code...
    WorkerThreadPool.wait_for_group_task_completion(task_id)
    # Other code that depends on the enemy AI already being processed.
```

```
private List _enemies = new List(); // A list to be filled with enemies.
private void ProcessEnemyAI(int enemyIndex)
{
    Node processedEnemy = _enemies[enemyIndex];
    // Expensive logic here.
}
public override void _Process(double delta)
{
    long taskId = WorkerThreadPool.AddGroupTask(Callable.From(ProcessEnemyAI), _enemies.Count);
    // Other code...
    WorkerThreadPool.WaitForGroupTaskCompletion(taskId);
    // Other code that depends on the enemy AI already being processed.
}
```

The above code relies on the number of elements in the enemies array remaining constant during the multithreaded part.

Note: Using this singleton could affect performance negatively if the task being distributed between threads is not computationally expensive.

## Tutorials

- Using multiple threads
- Thread-safe APIs

## Methods

int | add_group_task(action: Callable, elements: int, tasks_needed: int = -1, high_priority: bool = false, description: String = "")
int | add_task(action: Callable, high_priority: bool = false, description: String = "")
int | get_caller_group_id() const
int | get_caller_task_id() const
int | get_group_processed_element_count(group_id: int) const
bool | is_group_task_completed(group_id: int) const
bool | is_task_completed(task_id: int) const
void | wait_for_group_task_completion(group_id: int)
Error | wait_for_task_completion(task_id: int)

---

## Method Descriptions

int add_group_task(action: Callable, elements: int, tasks_needed: int = -1, high_priority: bool = false, description: String = "") 

Adds action as a group task to be executed by the worker threads. The Callable will be called a number of times based on elements, with the first thread calling it with the value 0 as a parameter, and each consecutive execution incrementing this value by 1 until it reaches element - 1.

The number of threads the task is distributed to is defined by tasks_needed, where the default value -1 means it is distributed to all worker threads. high_priority determines if the task has a high priority or a low priority (default). You can optionally provide a description to help with debugging.

Returns a group task ID that can be used by other methods.

Warning: Every task must be waited for completion using wait_for_task_completion() or wait_for_group_task_completion() at some point so that any allocated resources inside the task can be cleaned up.

---

int add_task(action: Callable, high_priority: bool = false, description: String = "") 

Adds action as a task to be executed by a worker thread. high_priority determines if the task has a high priority or a low priority (default). You can optionally provide a description to help with debugging.

Returns a task ID that can be used by other methods.

Warning: Every task must be waited for completion using wait_for_task_completion() or wait_for_group_task_completion() at some point so that any allocated resources inside the task can be cleaned up.

---

int get_caller_group_id() const 

Returns the task group ID of the current thread calling this method, or -1 if invalid or the current thread is not part of a task group.

---

int get_caller_task_id() const 

Returns the task ID of the current thread calling this method, or -1 if the task is a group task, invalid or the current thread is not part of the thread pool (e.g. the main thread).

Can be used by a task to get its own task ID, or to determine whether the current code is running inside the worker thread pool.

Note: Group tasks have their own IDs, so this method will return -1 for group tasks.

---

int get_group_processed_element_count(group_id: int) const 

Returns how many times the Callable of the group task with the given ID has already been executed by the worker threads.

Note: If a thread has started executing the Callable but is yet to finish, it won't be counted.

---

bool is_group_task_completed(group_id: int) const 

Returns true if the group task with the given ID is completed.

Note: You should only call this method between adding the group task and awaiting its completion.

---

bool is_task_completed(task_id: int) const 

Returns true if the task with the given ID is completed.

Note: You should only call this method between adding the task and awaiting its completion.

---

void wait_for_group_task_completion(group_id: int) 

Pauses the thread that calls this method until the group task with the given ID is completed.

---

Error wait_for_task_completion(task_id: int) 

Pauses the thread that calls this method until the task with the given ID is completed.

Returns @GlobalScope.OK if the task could be successfully awaited.

Returns @GlobalScope.ERR_INVALID_PARAMETER if a task with the passed ID does not exist (maybe because it was already awaited and disposed of).

Returns @GlobalScope.ERR_BUSY if the call is made from another running task and, due to task scheduling, there's potential for deadlocking (e.g., the task to await may be at a lower level in the call stack and therefore can't progress). This is an advanced situation that should only matter when some tasks depend on others (in the current implementation, the tricky case is a task trying to wait on an older one).
# XMLParser

Inherits: RefCounted < Object

Provides a low-level interface for creating parsers for XML files.

## Description

Provides a low-level interface for creating parsers for XML [https://en.wikipedia.org/wiki/XML] files. This class can serve as base to make custom XML parsers.

To parse XML, you must open a file with the open() method or a buffer with the open_buffer() method. Then, the read() method must be called to parse the next nodes. Most of the methods take into consideration the currently parsed node.

Here is an example of using XMLParser to parse an SVG file (which is based on XML), printing each element and its attributes as a dictionary:

```
var parser = XMLParser.new()
parser.open("path/to/file.svg")
while parser.read() != ERR_FILE_EOF:
    if parser.get_node_type() == XMLParser.NODE_ELEMENT:
        var node_name = parser.get_node_name()
        var attributes_dict = {}
        for idx in range(parser.get_attribute_count()):
            attributes_dict[parser.get_attribute_name(idx)] = parser.get_attribute_value(idx)
        print("The ", node_name, " element has the following attributes: ", attributes_dict)
```

```
var parser = new XmlParser();
parser.Open("path/to/file.svg");
while (parser.Read() != Error.FileEof)
{
    if (parser.GetNodeType() == XmlParser.NodeType.Element)
    {
        var nodeName = parser.GetNodeName();
        var attributesDict = new Godot.Collections.Dictionary();
        for (int idx = 0; idx < parser.GetAttributeCount(); idx++)
        {
            attributesDict[parser.GetAttributeName(idx)] = parser.GetAttributeValue(idx);
        }
        GD.Print($"The {nodeName} element has the following attributes: {attributesDict}");
    }
}
```

## Methods

int | get_attribute_count() const
String | get_attribute_name(idx: int) const
String | get_attribute_value(idx: int) const
int | get_current_line() const
String | get_named_attribute_value(name: String) const
String | get_named_attribute_value_safe(name: String) const
String | get_node_data() const
String | get_node_name() const
int | get_node_offset() const
NodeType | get_node_type()
bool | has_attribute(name: String) const
bool | is_empty() const
Error | open(file: String)
Error | open_buffer(buffer: PackedByteArray)
Error | read()
Error | seek(position: int)
void | skip_section()

---

## Enumerations

enum NodeType
NodeType NODE_NONE = 0

There's no node (no file or buffer opened).

NodeType NODE_ELEMENT = 1

An element node type, also known as a tag, e.g. .

NodeType NODE_ELEMENT_END = 2

An end of element node type, e.g. .

NodeType NODE_TEXT = 3

A text node type, i.e. text that is not inside an element. This includes whitespace.

NodeType NODE_COMMENT = 4

A comment node type, e.g. <!--A comment-->.

NodeType NODE_CDATA = 5

A node type for CDATA (Character Data) sections, e.g. <![CDATA[CDATA section]]>.

NodeType NODE_UNKNOWN = 6

An unknown node type.

---

## Method Descriptions

int get_attribute_count() const 

Returns the number of attributes in the currently parsed element.

Note: If this method is used while the currently parsed node is not NODE_ELEMENT or NODE_ELEMENT_END, this count will not be updated and will still reflect the last element.

---

String get_attribute_name(idx: int) const 

Returns the name of an attribute of the currently parsed element, specified by the idx index.

---

String get_attribute_value(idx: int) const 

Returns the value of an attribute of the currently parsed element, specified by the idx index.

---

int get_current_line() const 

Returns the current line in the parsed file, counting from 0.

---

String get_named_attribute_value(name: String) const 

Returns the value of an attribute of the currently parsed element, specified by its name. This method will raise an error if the element has no such attribute.

---

String get_named_attribute_value_safe(name: String) const 

Returns the value of an attribute of the currently parsed element, specified by its name. This method will return an empty string if the element has no such attribute.

---

String get_node_data() const 

Returns the contents of a text node. This method will raise an error if the current parsed node is of any other type.

---

String get_node_name() const 

Returns the name of a node. This method will raise an error if the currently parsed node is a text node.

Note: The content of a NODE_CDATA node and the comment string of a NODE_COMMENT node are also considered names.

---

int get_node_offset() const 

Returns the byte offset of the currently parsed node since the beginning of the file or buffer. This is usually equivalent to the number of characters before the read position.

---

NodeType get_node_type() 

Returns the type of the current node. Compare with NodeType constants.

---

bool has_attribute(name: String) const 

Returns true if the currently parsed element has an attribute with the name.

---

bool is_empty() const 

Returns true if the currently parsed element is empty, e.g. .

---

Error open(file: String) 

Opens an XML file for parsing. This method returns an error code.

---

Error open_buffer(buffer: PackedByteArray) 

Opens an XML raw buffer for parsing. This method returns an error code.

---

Error read() 

Parses the next node in the file. This method returns an error code.

---

Error seek(position: int) 

Moves the buffer cursor to a certain offset (since the beginning) and reads the next node there. This method returns an error code.

---

void skip_section() 

Skips the current section. If the currently parsed node contains more inner nodes, they will be ignored and the cursor will go to the closing of the current element.
# XRBodyTracker

Experimental: This class may be changed or removed in future versions.

Inherits: XRPositionalTracker < XRTracker < RefCounted < Object

A tracked body in XR.

## Description

A body tracking system will create an instance of this object and add it to the XRServer. This tracking system will then obtain skeleton data, convert it to the Godot Humanoid skeleton and store this data on the XRBodyTracker object.

Use XRBodyModifier3D to animate a body mesh using body tracking data.

## Tutorials

- XR documentation index

## Properties

BitField[BodyFlags] | body_flags | 0
bool | has_tracking_data | false
TrackerType | type | 32 (overrides XRTracker)

## Methods

BitField[JointFlags] | get_joint_flags(joint: Joint) const
Transform3D | get_joint_transform(joint: Joint) const
void | set_joint_flags(joint: Joint, flags: BitField[JointFlags])
void | set_joint_transform(joint: Joint, transform: Transform3D)

---

## Enumerations

flags BodyFlags: 

BodyFlags BODY_FLAG_UPPER_BODY_SUPPORTED = 1

Upper body tracking supported.

BodyFlags BODY_FLAG_LOWER_BODY_SUPPORTED = 2

Lower body tracking supported.

BodyFlags BODY_FLAG_HANDS_SUPPORTED = 4

Hand tracking supported.

---

enum Joint
Joint JOINT_ROOT = 0

Root joint.

Joint JOINT_HIPS = 1

Hips joint.

Joint JOINT_SPINE = 2

Spine joint.

Joint JOINT_CHEST = 3

Chest joint.

Joint JOINT_UPPER_CHEST = 4

Upper chest joint.

Joint JOINT_NECK = 5

Neck joint.

Joint JOINT_HEAD = 6

Head joint.

Joint JOINT_HEAD_TIP = 7

Head tip joint.

Joint JOINT_LEFT_SHOULDER = 8

Left shoulder joint.

Joint JOINT_LEFT_UPPER_ARM = 9

Left upper arm joint.

Joint JOINT_LEFT_LOWER_ARM = 10

Left lower arm joint.

Joint JOINT_RIGHT_SHOULDER = 11

Right shoulder joint.

Joint JOINT_RIGHT_UPPER_ARM = 12

Right upper arm joint.

Joint JOINT_RIGHT_LOWER_ARM = 13

Right lower arm joint.

Joint JOINT_LEFT_UPPER_LEG = 14

Left upper leg joint.

Joint JOINT_LEFT_LOWER_LEG = 15

Left lower leg joint.

Joint JOINT_LEFT_FOOT = 16

Left foot joint.

Joint JOINT_LEFT_TOES = 17

Left toes joint.

Joint JOINT_RIGHT_UPPER_LEG = 18

Right upper leg joint.

Joint JOINT_RIGHT_LOWER_LEG = 19

Right lower leg joint.

Joint JOINT_RIGHT_FOOT = 20

Right foot joint.

Joint JOINT_RIGHT_TOES = 21

Right toes joint.

Joint JOINT_LEFT_HAND = 22

Left hand joint.

Joint JOINT_LEFT_PALM = 23

Left palm joint.

Joint JOINT_LEFT_WRIST = 24

Left wrist joint.

Joint JOINT_LEFT_THUMB_METACARPAL = 25

Left thumb metacarpal joint.

Joint JOINT_LEFT_THUMB_PHALANX_PROXIMAL = 26

Left thumb phalanx proximal joint.

Joint JOINT_LEFT_THUMB_PHALANX_DISTAL = 27

Left thumb phalanx distal joint.

Joint JOINT_LEFT_THUMB_TIP = 28

Left thumb tip joint.

Joint JOINT_LEFT_INDEX_FINGER_METACARPAL = 29

Left index finger metacarpal joint.

Joint JOINT_LEFT_INDEX_FINGER_PHALANX_PROXIMAL = 30

Left index finger phalanx proximal joint.

Joint JOINT_LEFT_INDEX_FINGER_PHALANX_INTERMEDIATE = 31

Left index finger phalanx intermediate joint.

Joint JOINT_LEFT_INDEX_FINGER_PHALANX_DISTAL = 32

Left index finger phalanx distal joint.

Joint JOINT_LEFT_INDEX_FINGER_TIP = 33

Left index finger tip joint.

Joint JOINT_LEFT_MIDDLE_FINGER_METACARPAL = 34

Left middle finger metacarpal joint.

Joint JOINT_LEFT_MIDDLE_FINGER_PHALANX_PROXIMAL = 35

Left middle finger phalanx proximal joint.

Joint JOINT_LEFT_MIDDLE_FINGER_PHALANX_INTERMEDIATE = 36

Left middle finger phalanx intermediate joint.

Joint JOINT_LEFT_MIDDLE_FINGER_PHALANX_DISTAL = 37

Left middle finger phalanx distal joint.

Joint JOINT_LEFT_MIDDLE_FINGER_TIP = 38

Left middle finger tip joint.

Joint JOINT_LEFT_RING_FINGER_METACARPAL = 39

Left ring finger metacarpal joint.

Joint JOINT_LEFT_RING_FINGER_PHALANX_PROXIMAL = 40

Left ring finger phalanx proximal joint.

Joint JOINT_LEFT_RING_FINGER_PHALANX_INTERMEDIATE = 41

Left ring finger phalanx intermediate joint.

Joint JOINT_LEFT_RING_FINGER_PHALANX_DISTAL = 42

Left ring finger phalanx distal joint.

Joint JOINT_LEFT_RING_FINGER_TIP = 43

Left ring finger tip joint.

Joint JOINT_LEFT_PINKY_FINGER_METACARPAL = 44

Left pinky finger metacarpal joint.

Joint JOINT_LEFT_PINKY_FINGER_PHALANX_PROXIMAL = 45

Left pinky finger phalanx proximal joint.

Joint JOINT_LEFT_PINKY_FINGER_PHALANX_INTERMEDIATE = 46

Left pinky finger phalanx intermediate joint.

Joint JOINT_LEFT_PINKY_FINGER_PHALANX_DISTAL = 47

Left pinky finger phalanx distal joint.

Joint JOINT_LEFT_PINKY_FINGER_TIP = 48

Left pinky finger tip joint.

Joint JOINT_RIGHT_HAND = 49

Right hand joint.

Joint JOINT_RIGHT_PALM = 50

Right palm joint.

Joint JOINT_RIGHT_WRIST = 51

Right wrist joint.

Joint JOINT_RIGHT_THUMB_METACARPAL = 52

Right thumb metacarpal joint.

Joint JOINT_RIGHT_THUMB_PHALANX_PROXIMAL = 53

Right thumb phalanx proximal joint.

Joint JOINT_RIGHT_THUMB_PHALANX_DISTAL = 54

Right thumb phalanx distal joint.

Joint JOINT_RIGHT_THUMB_TIP = 55

Right thumb tip joint.

Joint JOINT_RIGHT_INDEX_FINGER_METACARPAL = 56

Right index finger metacarpal joint.

Joint JOINT_RIGHT_INDEX_FINGER_PHALANX_PROXIMAL = 57

Right index finger phalanx proximal joint.

Joint JOINT_RIGHT_INDEX_FINGER_PHALANX_INTERMEDIATE = 58

Right index finger phalanx intermediate joint.

Joint JOINT_RIGHT_INDEX_FINGER_PHALANX_DISTAL = 59

Right index finger phalanx distal joint.

Joint JOINT_RIGHT_INDEX_FINGER_TIP = 60

Right index finger tip joint.

Joint JOINT_RIGHT_MIDDLE_FINGER_METACARPAL = 61

Right middle finger metacarpal joint.

Joint JOINT_RIGHT_MIDDLE_FINGER_PHALANX_PROXIMAL = 62

Right middle finger phalanx proximal joint.

Joint JOINT_RIGHT_MIDDLE_FINGER_PHALANX_INTERMEDIATE = 63

Right middle finger phalanx intermediate joint.

Joint JOINT_RIGHT_MIDDLE_FINGER_PHALANX_DISTAL = 64

Right middle finger phalanx distal joint.

Joint JOINT_RIGHT_MIDDLE_FINGER_TIP = 65

Right middle finger tip joint.

Joint JOINT_RIGHT_RING_FINGER_METACARPAL = 66

Right ring finger metacarpal joint.

Joint JOINT_RIGHT_RING_FINGER_PHALANX_PROXIMAL = 67

Right ring finger phalanx proximal joint.

Joint JOINT_RIGHT_RING_FINGER_PHALANX_INTERMEDIATE = 68

Right ring finger phalanx intermediate joint.

Joint JOINT_RIGHT_RING_FINGER_PHALANX_DISTAL = 69

Right ring finger phalanx distal joint.

Joint JOINT_RIGHT_RING_FINGER_TIP = 70

Right ring finger tip joint.

Joint JOINT_RIGHT_PINKY_FINGER_METACARPAL = 71

Right pinky finger metacarpal joint.

Joint JOINT_RIGHT_PINKY_FINGER_PHALANX_PROXIMAL = 72

Right pinky finger phalanx proximal joint.

Joint JOINT_RIGHT_PINKY_FINGER_PHALANX_INTERMEDIATE = 73

Right pinky finger phalanx intermediate joint.

Joint JOINT_RIGHT_PINKY_FINGER_PHALANX_DISTAL = 74

Right pinky finger phalanx distal joint.

Joint JOINT_RIGHT_PINKY_FINGER_TIP = 75

Right pinky finger tip joint.

Joint JOINT_LOWER_CHEST = 76

Lower chest joint.

Joint JOINT_LEFT_SCAPULA = 77

Left scapula joint.

Joint JOINT_LEFT_WRIST_TWIST = 78

Left wrist twist joint.

Joint JOINT_RIGHT_SCAPULA = 79

Right scapula joint.

Joint JOINT_RIGHT_WRIST_TWIST = 80

Right wrist twist joint.

Joint JOINT_LEFT_FOOT_TWIST = 81

Left foot twist joint.

Joint JOINT_LEFT_HEEL = 82

Left heel joint.

Joint JOINT_LEFT_MIDDLE_FOOT = 83

Left middle foot joint.

Joint JOINT_RIGHT_FOOT_TWIST = 84

Right foot twist joint.

Joint JOINT_RIGHT_HEEL = 85

Right heel joint.

Joint JOINT_RIGHT_MIDDLE_FOOT = 86

Right middle foot joint.

Joint JOINT_MAX = 87

Represents the size of the Joint enum.

---

flags JointFlags: 

JointFlags JOINT_FLAG_ORIENTATION_VALID = 1

The joint's orientation data is valid.

JointFlags JOINT_FLAG_ORIENTATION_TRACKED = 2

The joint's orientation is actively tracked. May not be set if tracking has been temporarily lost.

JointFlags JOINT_FLAG_POSITION_VALID = 4

The joint's position data is valid.

JointFlags JOINT_FLAG_POSITION_TRACKED = 8

The joint's position is actively tracked. May not be set if tracking has been temporarily lost.

---

## Property Descriptions

BitField[BodyFlags] body_flags = 0 

- void set_body_flags(value: BitField[BodyFlags])
- BitField[BodyFlags] get_body_flags()

The type of body tracking data captured.

---

bool has_tracking_data = false 

- void set_has_tracking_data(value: bool)
- bool get_has_tracking_data()

If true, the body tracking data is valid.

---

## Method Descriptions

BitField[JointFlags] get_joint_flags(joint: Joint) const 

Returns flags about the validity of the tracking data for the given body joint.

---

Transform3D get_joint_transform(joint: Joint) const 

Returns the transform for the given body joint.

---

void set_joint_flags(joint: Joint, flags: BitField[JointFlags]) 

Sets flags about the validity of the tracking data for the given body joint.

---

void set_joint_transform(joint: Joint, transform: Transform3D) 

Sets the transform for the given body joint.
# XRControllerTracker

Inherits: XRPositionalTracker < XRTracker < RefCounted < Object

A tracked controller.

## Description

An instance of this object represents a controller that is tracked.

As controllers are turned on and the XRInterface detects them, instances of this object are automatically added to this list of active tracking objects accessible through the XRServer.

The XRController3D consumes objects of this type and should be used in your project.

## Tutorials

- XR documentation index

## Properties

TrackerType | type | 2 (overrides XRTracker)
# XRFaceTracker

Experimental: This class may be changed or removed in future versions.

Inherits: XRTracker < RefCounted < Object

A tracked face.

## Description

An instance of this object represents a tracked face and its corresponding blend shapes. The blend shapes come from the Unified Expressions [https://docs.vrcft.io/docs/tutorial-avatars/tutorial-avatars-extras/unified-blendshapes] standard, and contain extended details and visuals for each blend shape. Additionally the Tracking Standard Comparison [https://docs.vrcft.io/docs/tutorial-avatars/tutorial-avatars-extras/compatibility/overview] page documents the relationship between Unified Expressions and other standards.

As face trackers are turned on they are registered with the XRServer.

## Tutorials

- XR documentation index

## Properties

PackedFloat32Array | blend_shapes | PackedFloat32Array()
TrackerType | type | 64 (overrides XRTracker)

## Methods

float | get_blend_shape(blend_shape: BlendShapeEntry) const
void | set_blend_shape(blend_shape: BlendShapeEntry, weight: float)

---

## Enumerations

enum BlendShapeEntry
BlendShapeEntry FT_EYE_LOOK_OUT_RIGHT = 0

Right eye looks outwards.

BlendShapeEntry FT_EYE_LOOK_IN_RIGHT = 1

Right eye looks inwards.

BlendShapeEntry FT_EYE_LOOK_UP_RIGHT = 2

Right eye looks upwards.

BlendShapeEntry FT_EYE_LOOK_DOWN_RIGHT = 3

Right eye looks downwards.

BlendShapeEntry FT_EYE_LOOK_OUT_LEFT = 4

Left eye looks outwards.

BlendShapeEntry FT_EYE_LOOK_IN_LEFT = 5

Left eye looks inwards.

BlendShapeEntry FT_EYE_LOOK_UP_LEFT = 6

Left eye looks upwards.

BlendShapeEntry FT_EYE_LOOK_DOWN_LEFT = 7

Left eye looks downwards.

BlendShapeEntry FT_EYE_CLOSED_RIGHT = 8

Closes the right eyelid.

BlendShapeEntry FT_EYE_CLOSED_LEFT = 9

Closes the left eyelid.

BlendShapeEntry FT_EYE_SQUINT_RIGHT = 10

Squeezes the right eye socket muscles.

BlendShapeEntry FT_EYE_SQUINT_LEFT = 11

Squeezes the left eye socket muscles.

BlendShapeEntry FT_EYE_WIDE_RIGHT = 12

Right eyelid widens beyond relaxed.

BlendShapeEntry FT_EYE_WIDE_LEFT = 13

Left eyelid widens beyond relaxed.

BlendShapeEntry FT_EYE_DILATION_RIGHT = 14

Dilates the right eye pupil.

BlendShapeEntry FT_EYE_DILATION_LEFT = 15

Dilates the left eye pupil.

BlendShapeEntry FT_EYE_CONSTRICT_RIGHT = 16

Constricts the right eye pupil.

BlendShapeEntry FT_EYE_CONSTRICT_LEFT = 17

Constricts the left eye pupil.

BlendShapeEntry FT_BROW_PINCH_RIGHT = 18

Right eyebrow pinches in.

BlendShapeEntry FT_BROW_PINCH_LEFT = 19

Left eyebrow pinches in.

BlendShapeEntry FT_BROW_LOWERER_RIGHT = 20

Outer right eyebrow pulls down.

BlendShapeEntry FT_BROW_LOWERER_LEFT = 21

Outer left eyebrow pulls down.

BlendShapeEntry FT_BROW_INNER_UP_RIGHT = 22

Inner right eyebrow pulls up.

BlendShapeEntry FT_BROW_INNER_UP_LEFT = 23

Inner left eyebrow pulls up.

BlendShapeEntry FT_BROW_OUTER_UP_RIGHT = 24

Outer right eyebrow pulls up.

BlendShapeEntry FT_BROW_OUTER_UP_LEFT = 25

Outer left eyebrow pulls up.

BlendShapeEntry FT_NOSE_SNEER_RIGHT = 26

Right side face sneers.

BlendShapeEntry FT_NOSE_SNEER_LEFT = 27

Left side face sneers.

BlendShapeEntry FT_NASAL_DILATION_RIGHT = 28

Right side nose canal dilates.

BlendShapeEntry FT_NASAL_DILATION_LEFT = 29

Left side nose canal dilates.

BlendShapeEntry FT_NASAL_CONSTRICT_RIGHT = 30

Right side nose canal constricts.

BlendShapeEntry FT_NASAL_CONSTRICT_LEFT = 31

Left side nose canal constricts.

BlendShapeEntry FT_CHEEK_SQUINT_RIGHT = 32

Raises the right side cheek.

BlendShapeEntry FT_CHEEK_SQUINT_LEFT = 33

Raises the left side cheek.

BlendShapeEntry FT_CHEEK_PUFF_RIGHT = 34

Puffs the right side cheek.

BlendShapeEntry FT_CHEEK_PUFF_LEFT = 35

Puffs the left side cheek.

BlendShapeEntry FT_CHEEK_SUCK_RIGHT = 36

Sucks in the right side cheek.

BlendShapeEntry FT_CHEEK_SUCK_LEFT = 37

Sucks in the left side cheek.

BlendShapeEntry FT_JAW_OPEN = 38

Opens jawbone.

BlendShapeEntry FT_MOUTH_CLOSED = 39

Closes the mouth.

BlendShapeEntry FT_JAW_RIGHT = 40

Pushes jawbone right.

BlendShapeEntry FT_JAW_LEFT = 41

Pushes jawbone left.

BlendShapeEntry FT_JAW_FORWARD = 42

Pushes jawbone forward.

BlendShapeEntry FT_JAW_BACKWARD = 43

Pushes jawbone backward.

BlendShapeEntry FT_JAW_CLENCH = 44

Flexes jaw muscles.

BlendShapeEntry FT_JAW_MANDIBLE_RAISE = 45

Raises the jawbone.

BlendShapeEntry FT_LIP_SUCK_UPPER_RIGHT = 46

Upper right lip part tucks in the mouth.

BlendShapeEntry FT_LIP_SUCK_UPPER_LEFT = 47

Upper left lip part tucks in the mouth.

BlendShapeEntry FT_LIP_SUCK_LOWER_RIGHT = 48

Lower right lip part tucks in the mouth.

BlendShapeEntry FT_LIP_SUCK_LOWER_LEFT = 49

Lower left lip part tucks in the mouth.

BlendShapeEntry FT_LIP_SUCK_CORNER_RIGHT = 50

Right lip corner folds into the mouth.

BlendShapeEntry FT_LIP_SUCK_CORNER_LEFT = 51

Left lip corner folds into the mouth.

BlendShapeEntry FT_LIP_FUNNEL_UPPER_RIGHT = 52

Upper right lip part pushes into a funnel.

BlendShapeEntry FT_LIP_FUNNEL_UPPER_LEFT = 53

Upper left lip part pushes into a funnel.

BlendShapeEntry FT_LIP_FUNNEL_LOWER_RIGHT = 54

Lower right lip part pushes into a funnel.

BlendShapeEntry FT_LIP_FUNNEL_LOWER_LEFT = 55

Lower left lip part pushes into a funnel.

BlendShapeEntry FT_LIP_PUCKER_UPPER_RIGHT = 56

Upper right lip part pushes outwards.

BlendShapeEntry FT_LIP_PUCKER_UPPER_LEFT = 57

Upper left lip part pushes outwards.

BlendShapeEntry FT_LIP_PUCKER_LOWER_RIGHT = 58

Lower right lip part pushes outwards.

BlendShapeEntry FT_LIP_PUCKER_LOWER_LEFT = 59

Lower left lip part pushes outwards.

BlendShapeEntry FT_MOUTH_UPPER_UP_RIGHT = 60

Upper right part of the lip pulls up.

BlendShapeEntry FT_MOUTH_UPPER_UP_LEFT = 61

Upper left part of the lip pulls up.

BlendShapeEntry FT_MOUTH_LOWER_DOWN_RIGHT = 62

Lower right part of the lip pulls up.

BlendShapeEntry FT_MOUTH_LOWER_DOWN_LEFT = 63

Lower left part of the lip pulls up.

BlendShapeEntry FT_MOUTH_UPPER_DEEPEN_RIGHT = 64

Upper right lip part pushes in the cheek.

BlendShapeEntry FT_MOUTH_UPPER_DEEPEN_LEFT = 65

Upper left lip part pushes in the cheek.

BlendShapeEntry FT_MOUTH_UPPER_RIGHT = 66

Moves upper lip right.

BlendShapeEntry FT_MOUTH_UPPER_LEFT = 67

Moves upper lip left.

BlendShapeEntry FT_MOUTH_LOWER_RIGHT = 68

Moves lower lip right.

BlendShapeEntry FT_MOUTH_LOWER_LEFT = 69

Moves lower lip left.

BlendShapeEntry FT_MOUTH_CORNER_PULL_RIGHT = 70

Right lip corner pulls diagonally up and out.

BlendShapeEntry FT_MOUTH_CORNER_PULL_LEFT = 71

Left lip corner pulls diagonally up and out.

BlendShapeEntry FT_MOUTH_CORNER_SLANT_RIGHT = 72

Right corner lip slants up.

BlendShapeEntry FT_MOUTH_CORNER_SLANT_LEFT = 73

Left corner lip slants up.

BlendShapeEntry FT_MOUTH_FROWN_RIGHT = 74

Right corner lip pulls down.

BlendShapeEntry FT_MOUTH_FROWN_LEFT = 75

Left corner lip pulls down.

BlendShapeEntry FT_MOUTH_STRETCH_RIGHT = 76

Mouth corner lip pulls out and down.

BlendShapeEntry FT_MOUTH_STRETCH_LEFT = 77

Mouth corner lip pulls out and down.

BlendShapeEntry FT_MOUTH_DIMPLE_RIGHT = 78

Right lip corner is pushed backwards.

BlendShapeEntry FT_MOUTH_DIMPLE_LEFT = 79

Left lip corner is pushed backwards.

BlendShapeEntry FT_MOUTH_RAISER_UPPER = 80

Raises and slightly pushes out the upper mouth.

BlendShapeEntry FT_MOUTH_RAISER_LOWER = 81

Raises and slightly pushes out the lower mouth.

BlendShapeEntry FT_MOUTH_PRESS_RIGHT = 82

Right side lips press and flatten together vertically.

BlendShapeEntry FT_MOUTH_PRESS_LEFT = 83

Left side lips press and flatten together vertically.

BlendShapeEntry FT_MOUTH_TIGHTENER_RIGHT = 84

Right side lips squeeze together horizontally.

BlendShapeEntry FT_MOUTH_TIGHTENER_LEFT = 85

Left side lips squeeze together horizontally.

BlendShapeEntry FT_TONGUE_OUT = 86

Tongue visibly sticks out of the mouth.

BlendShapeEntry FT_TONGUE_UP = 87

Tongue points upwards.

BlendShapeEntry FT_TONGUE_DOWN = 88

Tongue points downwards.

BlendShapeEntry FT_TONGUE_RIGHT = 89

Tongue points right.

BlendShapeEntry FT_TONGUE_LEFT = 90

Tongue points left.

BlendShapeEntry FT_TONGUE_ROLL = 91

Sides of the tongue funnel, creating a roll.

BlendShapeEntry FT_TONGUE_BLEND_DOWN = 92

Tongue arches up then down inside the mouth.

BlendShapeEntry FT_TONGUE_CURL_UP = 93

Tongue arches down then up inside the mouth.

BlendShapeEntry FT_TONGUE_SQUISH = 94

Tongue squishes together and thickens.

BlendShapeEntry FT_TONGUE_FLAT = 95

Tongue flattens and thins out.

BlendShapeEntry FT_TONGUE_TWIST_RIGHT = 96

Tongue tip rotates clockwise, with the rest following gradually.

BlendShapeEntry FT_TONGUE_TWIST_LEFT = 97

Tongue tip rotates counter-clockwise, with the rest following gradually.

BlendShapeEntry FT_SOFT_PALATE_CLOSE = 98

Inner mouth throat closes.

BlendShapeEntry FT_THROAT_SWALLOW = 99

The Adam's apple visibly swallows.

BlendShapeEntry FT_NECK_FLEX_RIGHT = 100

Right side neck visibly flexes.

BlendShapeEntry FT_NECK_FLEX_LEFT = 101

Left side neck visibly flexes.

BlendShapeEntry FT_EYE_CLOSED = 102

Closes both eye lids.

BlendShapeEntry FT_EYE_WIDE = 103

Widens both eye lids.

BlendShapeEntry FT_EYE_SQUINT = 104

Squints both eye lids.

BlendShapeEntry FT_EYE_DILATION = 105

Dilates both pupils.

BlendShapeEntry FT_EYE_CONSTRICT = 106

Constricts both pupils.

BlendShapeEntry FT_BROW_DOWN_RIGHT = 107

Pulls the right eyebrow down and in.

BlendShapeEntry FT_BROW_DOWN_LEFT = 108

Pulls the left eyebrow down and in.

BlendShapeEntry FT_BROW_DOWN = 109

Pulls both eyebrows down and in.

BlendShapeEntry FT_BROW_UP_RIGHT = 110

Right brow appears worried.

BlendShapeEntry FT_BROW_UP_LEFT = 111

Left brow appears worried.

BlendShapeEntry FT_BROW_UP = 112

Both brows appear worried.

BlendShapeEntry FT_NOSE_SNEER = 113

Entire face sneers.

BlendShapeEntry FT_NASAL_DILATION = 114

Both nose canals dilate.

BlendShapeEntry FT_NASAL_CONSTRICT = 115

Both nose canals constrict.

BlendShapeEntry FT_CHEEK_PUFF = 116

Puffs both cheeks.

BlendShapeEntry FT_CHEEK_SUCK = 117

Sucks in both cheeks.

BlendShapeEntry FT_CHEEK_SQUINT = 118

Raises both cheeks.

BlendShapeEntry FT_LIP_SUCK_UPPER = 119

Tucks in the upper lips.

BlendShapeEntry FT_LIP_SUCK_LOWER = 120

Tucks in the lower lips.

BlendShapeEntry FT_LIP_SUCK = 121

Tucks in both lips.

BlendShapeEntry FT_LIP_FUNNEL_UPPER = 122

Funnels in the upper lips.

BlendShapeEntry FT_LIP_FUNNEL_LOWER = 123

Funnels in the lower lips.

BlendShapeEntry FT_LIP_FUNNEL = 124

Funnels in both lips.

BlendShapeEntry FT_LIP_PUCKER_UPPER = 125

Upper lip part pushes outwards.

BlendShapeEntry FT_LIP_PUCKER_LOWER = 126

Lower lip part pushes outwards.

BlendShapeEntry FT_LIP_PUCKER = 127

Lips push outwards.

BlendShapeEntry FT_MOUTH_UPPER_UP = 128

Raises the upper lips.

BlendShapeEntry FT_MOUTH_LOWER_DOWN = 129

Lowers the lower lips.

BlendShapeEntry FT_MOUTH_OPEN = 130

Mouth opens, revealing teeth.

BlendShapeEntry FT_MOUTH_RIGHT = 131

Moves mouth right.

BlendShapeEntry FT_MOUTH_LEFT = 132

Moves mouth left.

BlendShapeEntry FT_MOUTH_SMILE_RIGHT = 133

Right side of the mouth smiles.

BlendShapeEntry FT_MOUTH_SMILE_LEFT = 134

Left side of the mouth smiles.

BlendShapeEntry FT_MOUTH_SMILE = 135

Mouth expresses a smile.

BlendShapeEntry FT_MOUTH_SAD_RIGHT = 136

Right side of the mouth expresses sadness.

BlendShapeEntry FT_MOUTH_SAD_LEFT = 137

Left side of the mouth expresses sadness.

BlendShapeEntry FT_MOUTH_SAD = 138

Mouth expresses sadness.

BlendShapeEntry FT_MOUTH_STRETCH = 139

Mouth stretches.

BlendShapeEntry FT_MOUTH_DIMPLE = 140

Lip corners dimple.

BlendShapeEntry FT_MOUTH_TIGHTENER = 141

Mouth tightens.

BlendShapeEntry FT_MOUTH_PRESS = 142

Mouth presses together.

BlendShapeEntry FT_MAX = 143

Represents the size of the BlendShapeEntry enum.

---

## Property Descriptions

PackedFloat32Array blend_shapes = PackedFloat32Array() 

- void set_blend_shapes(value: PackedFloat32Array)
- PackedFloat32Array get_blend_shapes()

The array of face blend shape weights with indices corresponding to the BlendShapeEntry enum.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedFloat32Array for more details.

---

## Method Descriptions

float get_blend_shape(blend_shape: BlendShapeEntry) const 

Returns the requested face blend shape weight.

---

void set_blend_shape(blend_shape: BlendShapeEntry, weight: float) 

Sets a face blend shape weight.
# XRHandTracker

Inherits: XRPositionalTracker < XRTracker < RefCounted < Object

A tracked hand in XR.

## Description

A hand tracking system will create an instance of this object and add it to the XRServer. This tracking system will then obtain skeleton data, convert it to the Godot Humanoid hand skeleton and store this data on the XRHandTracker object.

Use XRHandModifier3D to animate a hand mesh using hand tracking data.

## Tutorials

- XR documentation index

## Properties

TrackerHand | hand | 1 (overrides XRPositionalTracker)
HandTrackingSource | hand_tracking_source | 0
bool | has_tracking_data | false
TrackerType | type | 16 (overrides XRTracker)

## Methods

Vector3 | get_hand_joint_angular_velocity(joint: HandJoint) const
BitField[HandJointFlags] | get_hand_joint_flags(joint: HandJoint) const
Vector3 | get_hand_joint_linear_velocity(joint: HandJoint) const
float | get_hand_joint_radius(joint: HandJoint) const
Transform3D | get_hand_joint_transform(joint: HandJoint) const
void | set_hand_joint_angular_velocity(joint: HandJoint, angular_velocity: Vector3)
void | set_hand_joint_flags(joint: HandJoint, flags: BitField[HandJointFlags])
void | set_hand_joint_linear_velocity(joint: HandJoint, linear_velocity: Vector3)
void | set_hand_joint_radius(joint: HandJoint, radius: float)
void | set_hand_joint_transform(joint: HandJoint, transform: Transform3D)

---

## Enumerations

enum HandTrackingSource
HandTrackingSource HAND_TRACKING_SOURCE_UNKNOWN = 0

The source of hand tracking data is unknown.

HandTrackingSource HAND_TRACKING_SOURCE_UNOBSTRUCTED = 1

The source of hand tracking data is unobstructed, meaning that an accurate method of hand tracking is used. These include optical hand tracking, data gloves, etc.

HandTrackingSource HAND_TRACKING_SOURCE_CONTROLLER = 2

The source of hand tracking data is a controller, meaning that joint positions are inferred from controller inputs.

HandTrackingSource HAND_TRACKING_SOURCE_NOT_TRACKED = 3

No hand tracking data is tracked, this either means the hand is obscured, the controller is turned off, or tracking is not supported for the current input type.

HandTrackingSource HAND_TRACKING_SOURCE_MAX = 4

Represents the size of the HandTrackingSource enum.

---

enum HandJoint
HandJoint HAND_JOINT_PALM = 0

Palm joint.

HandJoint HAND_JOINT_WRIST = 1

Wrist joint.

HandJoint HAND_JOINT_THUMB_METACARPAL = 2

Thumb metacarpal joint.

HandJoint HAND_JOINT_THUMB_PHALANX_PROXIMAL = 3

Thumb phalanx proximal joint.

HandJoint HAND_JOINT_THUMB_PHALANX_DISTAL = 4

Thumb phalanx distal joint.

HandJoint HAND_JOINT_THUMB_TIP = 5

Thumb tip joint.

HandJoint HAND_JOINT_INDEX_FINGER_METACARPAL = 6

Index finger metacarpal joint.

HandJoint HAND_JOINT_INDEX_FINGER_PHALANX_PROXIMAL = 7

Index finger phalanx proximal joint.

HandJoint HAND_JOINT_INDEX_FINGER_PHALANX_INTERMEDIATE = 8

Index finger phalanx intermediate joint.

HandJoint HAND_JOINT_INDEX_FINGER_PHALANX_DISTAL = 9

Index finger phalanx distal joint.

HandJoint HAND_JOINT_INDEX_FINGER_TIP = 10

Index finger tip joint.

HandJoint HAND_JOINT_MIDDLE_FINGER_METACARPAL = 11

Middle finger metacarpal joint.

HandJoint HAND_JOINT_MIDDLE_FINGER_PHALANX_PROXIMAL = 12

Middle finger phalanx proximal joint.

HandJoint HAND_JOINT_MIDDLE_FINGER_PHALANX_INTERMEDIATE = 13

Middle finger phalanx intermediate joint.

HandJoint HAND_JOINT_MIDDLE_FINGER_PHALANX_DISTAL = 14

Middle finger phalanx distal joint.

HandJoint HAND_JOINT_MIDDLE_FINGER_TIP = 15

Middle finger tip joint.

HandJoint HAND_JOINT_RING_FINGER_METACARPAL = 16

Ring finger metacarpal joint.

HandJoint HAND_JOINT_RING_FINGER_PHALANX_PROXIMAL = 17

Ring finger phalanx proximal joint.

HandJoint HAND_JOINT_RING_FINGER_PHALANX_INTERMEDIATE = 18

Ring finger phalanx intermediate joint.

HandJoint HAND_JOINT_RING_FINGER_PHALANX_DISTAL = 19

Ring finger phalanx distal joint.

HandJoint HAND_JOINT_RING_FINGER_TIP = 20

Ring finger tip joint.

HandJoint HAND_JOINT_PINKY_FINGER_METACARPAL = 21

Pinky finger metacarpal joint.

HandJoint HAND_JOINT_PINKY_FINGER_PHALANX_PROXIMAL = 22

Pinky finger phalanx proximal joint.

HandJoint HAND_JOINT_PINKY_FINGER_PHALANX_INTERMEDIATE = 23

Pinky finger phalanx intermediate joint.

HandJoint HAND_JOINT_PINKY_FINGER_PHALANX_DISTAL = 24

Pinky finger phalanx distal joint.

HandJoint HAND_JOINT_PINKY_FINGER_TIP = 25

Pinky finger tip joint.

HandJoint HAND_JOINT_MAX = 26

Represents the size of the HandJoint enum.

---

flags HandJointFlags: 

HandJointFlags HAND_JOINT_FLAG_ORIENTATION_VALID = 1

The hand joint's orientation data is valid.

HandJointFlags HAND_JOINT_FLAG_ORIENTATION_TRACKED = 2

The hand joint's orientation is actively tracked. May not be set if tracking has been temporarily lost.

HandJointFlags HAND_JOINT_FLAG_POSITION_VALID = 4

The hand joint's position data is valid.

HandJointFlags HAND_JOINT_FLAG_POSITION_TRACKED = 8

The hand joint's position is actively tracked. May not be set if tracking has been temporarily lost.

HandJointFlags HAND_JOINT_FLAG_LINEAR_VELOCITY_VALID = 16

The hand joint's linear velocity data is valid.

HandJointFlags HAND_JOINT_FLAG_ANGULAR_VELOCITY_VALID = 32

The hand joint's angular velocity data is valid.

---

## Property Descriptions

HandTrackingSource hand_tracking_source = 0 

- void set_hand_tracking_source(value: HandTrackingSource)
- HandTrackingSource get_hand_tracking_source()

The source of the hand tracking data.

---

bool has_tracking_data = false 

- void set_has_tracking_data(value: bool)
- bool get_has_tracking_data()

If true, the hand tracking data is valid.

---

## Method Descriptions

Vector3 get_hand_joint_angular_velocity(joint: HandJoint) const 

Returns the angular velocity for the given hand joint.

---

BitField[HandJointFlags] get_hand_joint_flags(joint: HandJoint) const 

Returns flags about the validity of the tracking data for the given hand joint.

---

Vector3 get_hand_joint_linear_velocity(joint: HandJoint) const 

Returns the linear velocity for the given hand joint.

---

float get_hand_joint_radius(joint: HandJoint) const 

Returns the radius of the given hand joint.

---

Transform3D get_hand_joint_transform(joint: HandJoint) const 

Returns the transform for the given hand joint.

---

void set_hand_joint_angular_velocity(joint: HandJoint, angular_velocity: Vector3) 

Sets the angular velocity for the given hand joint.

---

void set_hand_joint_flags(joint: HandJoint, flags: BitField[HandJointFlags]) 

Sets flags about the validity of the tracking data for the given hand joint.

---

void set_hand_joint_linear_velocity(joint: HandJoint, linear_velocity: Vector3) 

Sets the linear velocity for the given hand joint.

---

void set_hand_joint_radius(joint: HandJoint, radius: float) 

Sets the radius of the given hand joint.

---

void set_hand_joint_transform(joint: HandJoint, transform: Transform3D) 

Sets the transform for the given hand joint.
# XRInterface

Inherits: RefCounted < Object

Inherited By: MobileVRInterface, OpenXRInterface, WebXRInterface, XRInterfaceExtension

Base class for an XR interface implementation.

## Description

This class needs to be implemented to make an AR or VR platform available to Godot and these should be implemented as C++ modules or GDExtension modules. Part of the interface is exposed to GDScript so you can detect, enable and configure an AR or VR platform.

Interfaces should be written in such a way that simply enabling them will give us a working setup. You can query the available interfaces through XRServer.

## Tutorials

- XR documentation index

## Properties

bool | ar_is_anchor_detection_enabled | false
EnvironmentBlendMode | environment_blend_mode | 0
bool | interface_is_primary | false
PlayAreaMode | xr_play_area_mode | 0

## Methods

int | get_camera_feed_id()
int | get_capabilities() const
StringName | get_name() const
PackedVector3Array | get_play_area() const
Projection | get_projection_for_view(view: int, aspect: float, near: float, far: float)
Vector2 | get_render_target_size()
Array | get_supported_environment_blend_modes()
Dictionary | get_system_info()
TrackingStatus | get_tracking_status() const
Transform3D | get_transform_for_view(view: int, cam_transform: Transform3D)
int | get_view_count()
bool | initialize()
bool | is_initialized() const
bool | is_passthrough_enabled()
bool | is_passthrough_supported()
bool | set_environment_blend_mode(mode: EnvironmentBlendMode)
bool | set_play_area_mode(mode: PlayAreaMode)
bool | start_passthrough()
void | stop_passthrough()
bool | supports_play_area_mode(mode: PlayAreaMode)
void | trigger_haptic_pulse(action_name: String, tracker_name: StringName, frequency: float, amplitude: float, duration_sec: float, delay_sec: float)
void | uninitialize()

---

## Signals

play_area_changed(mode: int) 

Emitted when the play area is changed. This can be a result of the player resetting the boundary or entering a new play area, the player changing the play area mode, the world scale changing or the player resetting their headset orientation.

---

## Enumerations

enum Capabilities
Capabilities XR_NONE = 0

No XR capabilities.

Capabilities XR_MONO = 1

This interface can work with normal rendering output (non-HMD based AR).

Capabilities XR_STEREO = 2

This interface supports stereoscopic rendering.

Capabilities XR_QUAD = 4

This interface supports quad rendering (not yet supported by Godot).

Capabilities XR_VR = 8

This interface supports VR.

Capabilities XR_AR = 16

This interface supports AR (video background and real world tracking).

Capabilities XR_EXTERNAL = 32

This interface outputs to an external device. If the main viewport is used, the on screen output is an unmodified buffer of either the left or right eye (stretched if the viewport size is not changed to the same aspect ratio of get_render_target_size()). Using a separate viewport node frees up the main viewport for other purposes.

---

enum TrackingStatus
TrackingStatus XR_NORMAL_TRACKING = 0

Tracking is behaving as expected.

TrackingStatus XR_EXCESSIVE_MOTION = 1

Tracking is hindered by excessive motion (the player is moving faster than tracking can keep up).

TrackingStatus XR_INSUFFICIENT_FEATURES = 2

Tracking is hindered by insufficient features, it's too dark (for camera-based tracking), player is blocked, etc.

TrackingStatus XR_UNKNOWN_TRACKING = 3

We don't know the status of the tracking or this interface does not provide feedback.

TrackingStatus XR_NOT_TRACKING = 4

Tracking is not functional (camera not plugged in or obscured, lighthouses turned off, etc.).

---

enum PlayAreaMode
PlayAreaMode XR_PLAY_AREA_UNKNOWN = 0

Play area mode not set or not available.

PlayAreaMode XR_PLAY_AREA_3DOF = 1

Play area only supports orientation tracking, no positional tracking, area will center around player.

PlayAreaMode XR_PLAY_AREA_SITTING = 2

Player is in seated position, limited positional tracking, fixed guardian around player.

PlayAreaMode XR_PLAY_AREA_ROOMSCALE = 3

Player is free to move around, full positional tracking.

PlayAreaMode XR_PLAY_AREA_STAGE = 4

Same as XR_PLAY_AREA_ROOMSCALE but origin point is fixed to the center of the physical space. In this mode, system-level recentering may be disabled, requiring the use of XRServer.center_on_hmd().

PlayAreaMode XR_PLAY_AREA_CUSTOM = 2147483647

Custom play area set by a GDExtension.

---

enum EnvironmentBlendMode
EnvironmentBlendMode XR_ENV_BLEND_MODE_OPAQUE = 0

Opaque blend mode. This is typically used for VR devices.

EnvironmentBlendMode XR_ENV_BLEND_MODE_ADDITIVE = 1

Additive blend mode. This is typically used for AR devices or VR devices with passthrough.

EnvironmentBlendMode XR_ENV_BLEND_MODE_ALPHA_BLEND = 2

Alpha blend mode. This is typically used for AR or VR devices with passthrough capabilities. The alpha channel controls how much of the passthrough is visible. Alpha of 0.0 means the passthrough is visible and this pixel works in ADDITIVE mode. Alpha of 1.0 means that the passthrough is not visible and this pixel works in OPAQUE mode.

---

enum VRSTextureFormat
VRSTextureFormat XR_VRS_TEXTURE_FORMAT_UNIFIED = 0

The texture format is the same as returned by XRVRS.make_vrs_texture().

VRSTextureFormat XR_VRS_TEXTURE_FORMAT_FRAGMENT_SHADING_RATE = 1

The texture format is the same as expected by the Vulkan VK_KHR_fragment_shading_rate extension.

VRSTextureFormat XR_VRS_TEXTURE_FORMAT_FRAGMENT_DENSITY_MAP = 2

The texture format is the same as expected by the Vulkan VK_EXT_fragment_density_map extension.

---

## Property Descriptions

bool ar_is_anchor_detection_enabled = false 

- void set_anchor_detection_is_enabled(value: bool)
- bool get_anchor_detection_is_enabled()

On an AR interface, true if anchor detection is enabled.

---

EnvironmentBlendMode environment_blend_mode = 0 

- bool set_environment_blend_mode(mode: EnvironmentBlendMode)
- EnvironmentBlendMode get_environment_blend_mode()

Specify how XR should blend in the environment. This is specific to certain AR and passthrough devices where camera images are blended in by the XR compositor.

---

bool interface_is_primary = false 

- void set_primary(value: bool)
- bool is_primary()

true if this is the primary interface.

---

PlayAreaMode xr_play_area_mode = 0 

- bool set_play_area_mode(mode: PlayAreaMode)
- PlayAreaMode get_play_area_mode()

The play area mode for this interface.

---

## Method Descriptions

int get_camera_feed_id() 

If this is an AR interface that requires displaying a camera feed as the background, this method returns the feed ID in the CameraServer for this interface.

---

int get_capabilities() const 

Returns a combination of Capabilities flags providing information about the capabilities of this interface.

---

StringName get_name() const 

Returns the name of this interface ("OpenXR", "OpenVR", "OpenHMD", "ARKit", etc.).

---

PackedVector3Array get_play_area() const 

Returns an array of vectors that represent the physical play area mapped to the virtual space around the XROrigin3D point. The points form a convex polygon that can be used to react to or visualize the play area. This returns an empty array if this feature is not supported or if the information is not yet available.

---

Projection get_projection_for_view(view: int, aspect: float, near: float, far: float) 

Returns the projection matrix for a view/eye.

---

Vector2 get_render_target_size() 

Returns the resolution at which we should render our intermediate results before things like lens distortion are applied by the VR platform.

---

Array get_supported_environment_blend_modes() 

Returns the an array of supported environment blend modes, see EnvironmentBlendMode.

---

Dictionary get_system_info() 

Returns a Dictionary with extra system info. Interfaces are expected to return XRRuntimeName and XRRuntimeVersion providing info about the used XR runtime. Additional entries may be provided specific to an interface.

Note:This information may only be available after initialize() was successfully called.

---

TrackingStatus get_tracking_status() const 

If supported, returns the status of our tracking. This will allow you to provide feedback to the user whether there are issues with positional tracking.

---

Transform3D get_transform_for_view(view: int, cam_transform: Transform3D) 

Returns the transform for a view/eye.

view is the view/eye index.

cam_transform is the transform that maps device coordinates to scene coordinates, typically the Node3D.global_transform of the current XROrigin3D.

---

int get_view_count() 

Returns the number of views that need to be rendered for this device. 1 for Monoscopic, 2 for Stereoscopic.

---

bool initialize() 

Call this to initialize this interface. The first interface that is initialized is identified as the primary interface and it will be used for rendering output.

After initializing the interface you want to use you then need to enable the AR/VR mode of a viewport and rendering should commence.

Note: You must enable the XR mode on the main viewport for any device that uses the main output of Godot, such as for mobile VR.

If you do this for a platform that handles its own output (such as OpenVR) Godot will show just one eye without distortion on screen. Alternatively, you can add a separate viewport node to your scene and enable AR/VR on that viewport. It will be used to output to the HMD, leaving you free to do anything you like in the main window, such as using a separate camera as a spectator camera or rendering something completely different.

While currently not used, you can activate additional interfaces. You may wish to do this if you want to track controllers from other platforms. However, at this point in time only one interface can render to an HMD.

---

bool is_initialized() const 

Returns true if this interface has been initialized.

---

bool is_passthrough_enabled() 

Deprecated: Check if environment_blend_mode is XR_ENV_BLEND_MODE_ALPHA_BLEND, instead.

Returns true if passthrough is enabled.

---

bool is_passthrough_supported() 

Deprecated: Check that XR_ENV_BLEND_MODE_ALPHA_BLEND is supported using get_supported_environment_blend_modes(), instead.

Returns true if this interface supports passthrough.

---

bool set_environment_blend_mode(mode: EnvironmentBlendMode) 

Sets the active environment blend mode.

mode is the environment blend mode starting with the next frame.

Note: Not all runtimes support all environment blend modes, so it is important to check this at startup. For example:

```gdscript
func _ready():
    var xr_interface = XRServer.find_interface("OpenXR")
    if xr_interface and xr_interface.is_initialized():
        var vp = get_viewport()
        vp.use_xr = true
        var acceptable_modes = [XRInterface.XR_ENV_BLEND_MODE_OPAQUE, XRInterface.XR_ENV_BLEND_MODE_ADDITIVE]
        var modes = xr_interface.get_supported_environment_blend_modes()
        for mode in acceptable_modes:
            if mode in modes:
                xr_interface.set_environment_blend_mode(mode)
                break
```

---

bool set_play_area_mode(mode: PlayAreaMode) 

Sets the active play area mode, will return false if the mode can't be used with this interface.

Note: Changing this after the interface has already been initialized can be jarring for the player, so it's recommended to recenter on the HMD with XRServer.center_on_hmd() (if switching to XR_PLAY_AREA_STAGE) or make the switch during a scene change.

---

bool start_passthrough() 

Deprecated: Set the environment_blend_mode to XR_ENV_BLEND_MODE_ALPHA_BLEND, instead.

Starts passthrough, will return false if passthrough couldn't be started.

Note: The viewport used for XR must have a transparent background, otherwise passthrough may not properly render.

---

void stop_passthrough() 

Deprecated: Set the environment_blend_mode to XR_ENV_BLEND_MODE_OPAQUE, instead.

Stops passthrough.

---

bool supports_play_area_mode(mode: PlayAreaMode) 

Call this to find out if a given play area mode is supported by this interface.

---

void trigger_haptic_pulse(action_name: String, tracker_name: StringName, frequency: float, amplitude: float, duration_sec: float, delay_sec: float) 

Triggers a haptic pulse on a device associated with this interface.

action_name is the name of the action for this pulse.

tracker_name is optional and can be used to direct the pulse to a specific device provided that device is bound to this haptic.

frequency is the frequency of the pulse, set to 0.0 to have the system use a default frequency.

amplitude is the amplitude of the pulse between 0.0 and 1.0.

duration_sec is the duration of the pulse in seconds.

delay_sec is a delay in seconds before the pulse is given.

---

void uninitialize() 

Turns the interface off.
# XRInterfaceExtension

Inherits: XRInterface < RefCounted < Object

Base class for XR interface extensions (plugins).

## Description

External XR interface plugins should inherit from this class.

## Tutorials

- XR documentation index

## Methods

void | _end_frame() virtual
bool | _get_anchor_detection_is_enabled() virtual const
int | _get_camera_feed_id() virtual const
Transform3D | _get_camera_transform() virtual
int | _get_capabilities() virtual const
RID | _get_color_texture() virtual
RID | _get_depth_texture() virtual
StringName | _get_name() virtual const
PackedVector3Array | _get_play_area() virtual const
PlayAreaMode | _get_play_area_mode() virtual const
PackedFloat64Array | _get_projection_for_view(view: int, aspect: float, z_near: float, z_far: float) virtual
Vector2 | _get_render_target_size() virtual
PackedStringArray | _get_suggested_pose_names(tracker_name: StringName) virtual const
PackedStringArray | _get_suggested_tracker_names() virtual const
Dictionary | _get_system_info() virtual const
TrackingStatus | _get_tracking_status() virtual const
Transform3D | _get_transform_for_view(view: int, cam_transform: Transform3D) virtual
RID | _get_velocity_texture() virtual
int | _get_view_count() virtual
RID | _get_vrs_texture() virtual
VRSTextureFormat | _get_vrs_texture_format() virtual
bool | _initialize() virtual
bool | _is_initialized() virtual const
void | _post_draw_viewport(render_target: RID, screen_rect: Rect2) virtual
bool | _pre_draw_viewport(render_target: RID) virtual
void | _pre_render() virtual
void | _process() virtual
void | _set_anchor_detection_is_enabled(enabled: bool) virtual
bool | _set_play_area_mode(mode: PlayAreaMode) virtual const
bool | _supports_play_area_mode(mode: PlayAreaMode) virtual const
void | _trigger_haptic_pulse(action_name: String, tracker_name: StringName, frequency: float, amplitude: float, duration_sec: float, delay_sec: float) virtual
void | _uninitialize() virtual
void | add_blit(render_target: RID, src_rect: Rect2, dst_rect: Rect2i, use_layer: bool, layer: int, apply_lens_distortion: bool, eye_center: Vector2, k1: float, k2: float, upscale: float, aspect_ratio: float)
RID | get_color_texture()
RID | get_depth_texture()
RID | get_render_target_texture(render_target: RID)
RID | get_velocity_texture()

---

## Method Descriptions

void _end_frame() virtual 

Called if interface is active and queues have been submitted.

---

bool _get_anchor_detection_is_enabled() virtual const 

Return true if anchor detection is enabled for this interface.

---

int _get_camera_feed_id() virtual const 

Returns the camera feed ID for the CameraFeed registered with the CameraServer that should be presented as the background on an AR capable device (if applicable).

---

Transform3D _get_camera_transform() virtual 

Returns the Transform3D that positions the XRCamera3D in the world.

---

int _get_capabilities() virtual const 

Returns the capabilities of this interface.

---

RID _get_color_texture() virtual 

Return color texture into which to render (if applicable).

---

RID _get_depth_texture() virtual 

Return depth texture into which to render (if applicable).

---

StringName _get_name() virtual const 

Returns the name of this interface.

---

PackedVector3Array _get_play_area() virtual const 

Returns a PackedVector3Array that represents the play areas boundaries (if applicable).

---

PlayAreaMode _get_play_area_mode() virtual const 

Returns the play area mode that sets up our play area.

---

PackedFloat64Array _get_projection_for_view(view: int, aspect: float, z_near: float, z_far: float) virtual 

Returns the projection matrix for the given view as a PackedFloat64Array.

---

Vector2 _get_render_target_size() virtual 

Returns the size of our render target for this interface, this overrides the size of the Viewport marked as the xr viewport.

---

PackedStringArray _get_suggested_pose_names(tracker_name: StringName) virtual const 

Returns a PackedStringArray with pose names configured by this interface. Note that user configuration can override this list.

---

PackedStringArray _get_suggested_tracker_names() virtual const 

Returns a PackedStringArray with tracker names configured by this interface. Note that user configuration can override this list.

---

Dictionary _get_system_info() virtual const 

Returns a Dictionary with system information related to this interface.

---

TrackingStatus _get_tracking_status() virtual const 

Returns the current status of our tracking.

---

Transform3D _get_transform_for_view(view: int, cam_transform: Transform3D) virtual 

Returns a Transform3D for a given view.

---

RID _get_velocity_texture() virtual 

Return velocity texture into which to render (if applicable).

---

int _get_view_count() virtual 

Returns the number of views this interface requires, 1 for mono, 2 for stereoscopic.

---

RID _get_vrs_texture() virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

VRSTextureFormat _get_vrs_texture_format() virtual 

Returns the format of the texture returned by _get_vrs_texture().

---

bool _initialize() virtual 

Initializes the interface, returns true on success.

---

bool _is_initialized() virtual const 

Returns true if this interface has been initialized.

---

void _post_draw_viewport(render_target: RID, screen_rect: Rect2) virtual 

Called after the XR Viewport draw logic has completed.

---

bool _pre_draw_viewport(render_target: RID) virtual 

Called if this is our primary XRInterfaceExtension before we start processing a Viewport for every active XR Viewport, returns true if that viewport should be rendered. An XR interface may return false if the user has taken off their headset and we can pause rendering.

---

void _pre_render() virtual 

Called if this XRInterfaceExtension is active before rendering starts. Most XR interfaces will sync tracking at this point in time.

---

void _process() virtual 

Called if this XRInterfaceExtension is active before our physics and game process is called. Most XR interfaces will update its XRPositionalTrackers at this point in time.

---

void _set_anchor_detection_is_enabled(enabled: bool) virtual 

Enables anchor detection on this interface if supported.

---

bool _set_play_area_mode(mode: PlayAreaMode) virtual const 

Set the play area mode for this interface.

---

bool _supports_play_area_mode(mode: PlayAreaMode) virtual const 

Returns true if this interface supports this play area mode.

---

void _trigger_haptic_pulse(action_name: String, tracker_name: StringName, frequency: float, amplitude: float, duration_sec: float, delay_sec: float) virtual 

Triggers a haptic pulse to be emitted on the specified tracker.

---

void _uninitialize() virtual 

Uninitialize the interface.

---

void add_blit(render_target: RID, src_rect: Rect2, dst_rect: Rect2i, use_layer: bool, layer: int, apply_lens_distortion: bool, eye_center: Vector2, k1: float, k2: float, upscale: float, aspect_ratio: float) 

Blits our render results to screen optionally applying lens distortion. This can only be called while processing _commit_views.

---

RID get_color_texture() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID get_depth_texture() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID get_render_target_texture(render_target: RID) 

Returns a valid RID for a texture to which we should render the current frame if supported by the interface.

---

RID get_velocity_texture() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# XRPose

Inherits: RefCounted < Object

This object contains all data related to a pose on a tracked object.

## Description

XR runtimes often identify multiple locations on devices such as controllers that are spatially tracked.

Orientation, location, linear velocity and angular velocity are all provided for each pose by the XR runtime. This object contains this state of a pose.

## Tutorials

- XR documentation index

## Properties

Vector3 | angular_velocity | Vector3(0, 0, 0)
bool | has_tracking_data | false
Vector3 | linear_velocity | Vector3(0, 0, 0)
StringName | name | &""
TrackingConfidence | tracking_confidence | 0
Transform3D | transform | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)

## Methods

Transform3D | get_adjusted_transform() const

---

## Enumerations

enum TrackingConfidence
TrackingConfidence XR_TRACKING_CONFIDENCE_NONE = 0

No tracking information is available for this pose.

TrackingConfidence XR_TRACKING_CONFIDENCE_LOW = 1

Tracking information may be inaccurate or estimated. For example, with inside out tracking this would indicate a controller may be (partially) obscured.

TrackingConfidence XR_TRACKING_CONFIDENCE_HIGH = 2

Tracking information is considered accurate and up to date.

---

## Property Descriptions

Vector3 angular_velocity = Vector3(0, 0, 0) 

- void set_angular_velocity(value: Vector3)
- Vector3 get_angular_velocity()

The angular velocity for this pose.

---

bool has_tracking_data = false 

- void set_has_tracking_data(value: bool)
- bool get_has_tracking_data()

If true our tracking data is up to date. If false we're no longer receiving new tracking data and our state is whatever that last valid state was.

---

Vector3 linear_velocity = Vector3(0, 0, 0) 

- void set_linear_velocity(value: Vector3)
- Vector3 get_linear_velocity()

The linear velocity of this pose.

---

StringName name = &"" 

- void set_name(value: StringName)
- StringName get_name()

The name of this pose. Usually, this name is derived from an action map set up by the user. Godot also suggests some pose names that XRInterface objects are expected to implement:

- root is the root location, often used for tracked objects that do not have further nodes.
- aim is the tip of a controller with its orientation pointing outwards, often used for raycasts.
- grip is the location where the user grips the controller.
- skeleton is the root location for a hand mesh, when using hand tracking and an animated skeleton is supplied by the XR runtime.

---

TrackingConfidence tracking_confidence = 0 

- void set_tracking_confidence(value: TrackingConfidence)
- TrackingConfidence get_tracking_confidence()

The tracking confidence for this pose, provides insight on how accurate the spatial positioning of this record is.

---

Transform3D transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_transform(value: Transform3D)
- Transform3D get_transform()

The transform containing the original and transform as reported by the XR runtime.

---

## Method Descriptions

Transform3D get_adjusted_transform() const 

Returns the transform with world scale and our reference frame applied. This is the transform used to position XRNode3D objects.
# XRPositionalTracker

Inherits: XRTracker < RefCounted < Object

Inherited By: OpenXRSpatialEntityTracker, XRBodyTracker, XRControllerTracker, XRHandTracker

A tracked object.

## Description

An instance of this object represents a device that is tracked, such as a controller or anchor point. HMDs aren't represented here as they are handled internally.

As controllers are turned on and the XRInterface detects them, instances of this object are automatically added to this list of active tracking objects accessible through the XRServer.

The XRNode3D and XRAnchor3D both consume objects of this type and should be used in your project. The positional trackers are just under-the-hood objects that make this all work. These are mostly exposed so that GDExtension-based interfaces can interact with them.

## Tutorials

- XR documentation index

## Properties

TrackerHand | hand | 0
String | profile | ""

## Methods

Variant | get_input(name: StringName) const
XRPose | get_pose(name: StringName) const
bool | has_pose(name: StringName) const
void | invalidate_pose(name: StringName)
void | set_input(name: StringName, value: Variant)
void | set_pose(name: StringName, transform: Transform3D, linear_velocity: Vector3, angular_velocity: Vector3, tracking_confidence: TrackingConfidence)

---

## Signals

button_pressed(action_name: String) 

Emitted when a button on this tracker is pressed. Note that many XR runtimes allow other inputs to be mapped to buttons.

---

button_released(action_name: String) 

Emitted when a button on this tracker is released.

---

input_float_changed(action_name: String, value: float) 

Emitted when a trigger or similar input on this tracker changes value.

---

input_vector2_changed(action_name: String, vector: Vector2) 

Emitted when a thumbstick or thumbpad on this tracker moves.

---

pose_changed(pose: XRPose) 

Emitted when the state of a pose tracked by this tracker changes.

---

pose_lost_tracking(pose: XRPose) 

Emitted when a pose tracked by this tracker stops getting updated tracking data.

---

profile_changed(role: String) 

Emitted when the profile of our tracker changes.

---

## Enumerations

enum TrackerHand
TrackerHand TRACKER_HAND_UNKNOWN = 0

The hand this tracker is held in is unknown or not applicable.

TrackerHand TRACKER_HAND_LEFT = 1

This tracker is the left hand controller.

TrackerHand TRACKER_HAND_RIGHT = 2

This tracker is the right hand controller.

TrackerHand TRACKER_HAND_MAX = 3

Represents the size of the TrackerHand enum.

---

## Property Descriptions

TrackerHand hand = 0 

- void set_tracker_hand(value: TrackerHand)
- TrackerHand get_tracker_hand()

Defines which hand this tracker relates to.

---

String profile = "" 

- void set_tracker_profile(value: String)
- String get_tracker_profile()

The profile associated with this tracker, interface dependent but will indicate the type of controller being tracked.

---

## Method Descriptions

Variant get_input(name: StringName) const 

Deprecated: Use through XRControllerTracker.

Returns an input for this tracker. It can return a boolean, float or Vector2 value depending on whether the input is a button, trigger or thumbstick/thumbpad.

---

XRPose get_pose(name: StringName) const 

Returns the current XRPose state object for the bound name pose.

---

bool has_pose(name: StringName) const 

Returns true if the tracker is available and is currently tracking the bound name pose.

---

void invalidate_pose(name: StringName) 

Marks this pose as invalid, we don't clear the last reported state but it allows users to decide if trackers need to be hidden if we lose tracking or just remain at their last known position.

---

void set_input(name: StringName, value: Variant) 

Deprecated: Use through XRControllerTracker.

Changes the value for the given input. This method is called by an XRInterface implementation and should not be used directly.

---

void set_pose(name: StringName, transform: Transform3D, linear_velocity: Vector3, angular_velocity: Vector3, tracking_confidence: TrackingConfidence) 

Sets the transform, linear velocity, angular velocity and tracking confidence for the given pose. This method is called by an XRInterface implementation and should not be used directly.
# XRServer

Inherits: Object

Server for AR and VR features.

## Description

The AR/VR server is the heart of our Advanced and Virtual Reality solution and handles all the processing.

## Tutorials

- XR documentation index

## Properties

bool | camera_locked_to_origin | false
XRInterface | primary_interface |
Transform3D | world_origin | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)
float | world_scale | 1.0

## Methods

void | add_interface(interface: XRInterface)
void | add_tracker(tracker: XRTracker)
void | center_on_hmd(rotation_mode: RotationMode, keep_height: bool)
void | clear_reference_frame()
XRInterface | find_interface(name: String) const
Transform3D | get_hmd_transform()
XRInterface | get_interface(idx: int) const
int | get_interface_count() const
Array[Dictionary] | get_interfaces() const
Transform3D | get_reference_frame() const
XRTracker | get_tracker(tracker_name: StringName) const
Dictionary | get_trackers(tracker_types: int)
void | remove_interface(interface: XRInterface)
void | remove_tracker(tracker: XRTracker)

---

## Signals

interface_added(interface_name: StringName) 

Emitted when a new interface has been added.

---

interface_removed(interface_name: StringName) 

Emitted when an interface is removed.

---

reference_frame_changed() 

Emitted when the reference frame transform changes.

---

tracker_added(tracker_name: StringName, type: int) 

Emitted when a new tracker has been added. If you don't use a fixed number of controllers or if you're using XRAnchor3Ds for an AR solution, it is important to react to this signal to add the appropriate XRController3D or XRAnchor3D nodes related to this new tracker.

---

tracker_removed(tracker_name: StringName, type: int) 

Emitted when a tracker is removed. You should remove any XRController3D or XRAnchor3D points if applicable. This is not mandatory, the nodes simply become inactive and will be made active again when a new tracker becomes available (i.e. a new controller is switched on that takes the place of the previous one).

---

tracker_updated(tracker_name: StringName, type: int) 

Emitted when an existing tracker has been updated. This can happen if the user switches controllers.

---

world_origin_changed() 

Emitted when the world origin transform changes.

---

## Enumerations

enum TrackerType
TrackerType TRACKER_HEAD = 1

The tracker tracks the location of the player's head. This is usually a location centered between the player's eyes. Note that for handheld AR devices this can be the current location of the device.

TrackerType TRACKER_CONTROLLER = 2

The tracker tracks the location of a controller.

TrackerType TRACKER_BASESTATION = 4

The tracker tracks the location of a base station.

TrackerType TRACKER_ANCHOR = 8

The tracker tracks the location and size of an AR anchor.

TrackerType TRACKER_HAND = 16

The tracker tracks the location and joints of a hand.

TrackerType TRACKER_BODY = 32

The tracker tracks the location and joints of a body.

TrackerType TRACKER_FACE = 64

The tracker tracks the expressions of a face.

TrackerType TRACKER_ANY_KNOWN = 127

Used internally to filter trackers of any known type.

TrackerType TRACKER_UNKNOWN = 128

Used internally if we haven't set the tracker type yet.

TrackerType TRACKER_ANY = 255

Used internally to select all trackers.

---

enum RotationMode
RotationMode RESET_FULL_ROTATION = 0

Fully reset the orientation of the HMD. Regardless of what direction the user is looking to in the real world. The user will look dead ahead in the virtual world.

RotationMode RESET_BUT_KEEP_TILT = 1

Resets the orientation but keeps the tilt of the device. So if we're looking down, we keep looking down but heading will be reset.

RotationMode DONT_RESET_ROTATION = 2

Does not reset the orientation of the HMD, only the position of the player gets centered.

---

## Property Descriptions

bool camera_locked_to_origin = false 

- void set_camera_locked_to_origin(value: bool)
- bool is_camera_locked_to_origin()

If set to true, the scene will be rendered as if the camera is locked to the XROrigin3D.

Note: This doesn't provide a very comfortable experience for users. This setting exists for doing benchmarking or automated testing, where you want to control what is rendered via code.

---

XRInterface primary_interface 

- void set_primary_interface(value: XRInterface)
- XRInterface get_primary_interface()

The primary XRInterface currently bound to the XRServer.

---

Transform3D world_origin = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_world_origin(value: Transform3D)
- Transform3D get_world_origin()

The current origin of our tracking space in the virtual world. This is used by the renderer to properly position the camera with new tracking data.

Note: This property is managed by the current XROrigin3D node. It is exposed for access from GDExtensions.

---

float world_scale = 1.0 

- void set_world_scale(value: float)
- float get_world_scale()

The scale of the game world compared to the real world. By default, most AR/VR platforms assume that 1 game unit corresponds to 1 real world meter.

---

## Method Descriptions

void add_interface(interface: XRInterface) 

Registers an XRInterface object.

---

void add_tracker(tracker: XRTracker) 

Registers a new XRTracker that tracks a physical object.

---

void center_on_hmd(rotation_mode: RotationMode, keep_height: bool) 

This is an important function to understand correctly. AR and VR platforms all handle positioning slightly differently.

For platforms that do not offer spatial tracking, our origin point (0, 0, 0) is the location of our HMD, but you have little control over the direction the player is facing in the real world.

For platforms that do offer spatial tracking, our origin point depends very much on the system. For OpenVR, our origin point is usually the center of the tracking space, on the ground. For other platforms, it's often the location of the tracking camera.

This method allows you to center your tracker on the location of the HMD. It will take the current location of the HMD and use that to adjust all your tracking data; in essence, realigning the real world to your player's current position in the game world.

For this method to produce usable results, tracking information must be available. This often takes a few frames after starting your game.

You should call this method after a few seconds have passed. For example, when the user requests a realignment of the display holding a designated button on a controller for a short period of time, or when implementing a teleport mechanism.

---

void clear_reference_frame() 

Clears the reference frame that was set by previous calls to center_on_hmd().

---

XRInterface find_interface(name: String) const 

Finds an interface by its name. For example, if your project uses capabilities of an AR/VR platform, you can find the interface for that platform by name and initialize it.

---

Transform3D get_hmd_transform() 

Returns the primary interface's transformation.

---

XRInterface get_interface(idx: int) const 

Returns the interface registered at the given idx index in the list of interfaces.

---

int get_interface_count() const 

Returns the number of interfaces currently registered with the AR/VR server. If your project supports multiple AR/VR platforms, you can look through the available interface, and either present the user with a selection or simply try to initialize each interface and use the first one that returns true.

---

Array[Dictionary] get_interfaces() const 

Returns a list of available interfaces the ID and name of each interface.

---

Transform3D get_reference_frame() const 

Returns the reference frame transform. Mostly used internally and exposed for GDExtension build interfaces.

---

XRTracker get_tracker(tracker_name: StringName) const 

Returns the positional tracker with the given tracker_name.

---

Dictionary get_trackers(tracker_types: int) 

Returns a dictionary of trackers for tracker_types.

---

void remove_interface(interface: XRInterface) 

Removes this interface.

---

void remove_tracker(tracker: XRTracker) 

Removes this tracker.
# XRTracker

Inherits: RefCounted < Object

Inherited By: XRFaceTracker, XRPositionalTracker

A tracked object.

## Description

This object is the base of all XR trackers.

## Tutorials

- XR documentation index

## Properties

String | description | ""
StringName | name | &"Unknown"
TrackerType | type | 128

---

## Property Descriptions

String description = "" 

- void set_tracker_desc(value: String)
- String get_tracker_desc()

The description of this tracker.

---

StringName name = &"Unknown" 

- void set_tracker_name(value: StringName)
- StringName get_tracker_name()

The unique name of this tracker. The trackers that are available differ between various XR runtimes and can often be configured by the user. Godot maintains a number of reserved names that it expects the XRInterface to implement if applicable:

- "head" identifies the XRPositionalTracker of the player's head
- "left_hand" identifies the XRControllerTracker in the player's left hand
- "right_hand" identifies the XRControllerTracker in the player's right hand
- "/user/hand_tracker/left" identifies the XRHandTracker for the player's left hand
- "/user/hand_tracker/right" identifies the XRHandTracker for the player's right hand
- "/user/body_tracker" identifies the XRBodyTracker for the player's body
- "/user/face_tracker" identifies the XRFaceTracker for the player's face

---

TrackerType type = 128 

- void set_tracker_type(value: TrackerType)
- TrackerType get_tracker_type()

The type of tracker.
# XRVRS

Inherits: Object

Helper class for XR interfaces that generates VRS images.

## Description

This class is used by various XR interfaces to generate VRS textures that can be used to speed up rendering.

## Properties

float | vrs_min_radius | 20.0
Rect2i | vrs_render_region | Rect2i(0, 0, 0, 0)
float | vrs_strength | 1.0

## Methods

RID | make_vrs_texture(target_size: Vector2, eye_foci: PackedVector2Array)

---

## Property Descriptions

float vrs_min_radius = 20.0 

- void set_vrs_min_radius(value: float)
- float get_vrs_min_radius()

The minimum radius around the focal point where full quality is guaranteed if VRS is used as a percentage of screen size.

---

Rect2i vrs_render_region = Rect2i(0, 0, 0, 0) 

- void set_vrs_render_region(value: Rect2i)
- Rect2i get_vrs_render_region()

The render region that the VRS texture will be scaled to when generated.

---

float vrs_strength = 1.0 

- void set_vrs_strength(value: float)
- float get_vrs_strength()

The strength used to calculate the VRS density map. The greater this value, the more noticeable VRS is.

---

## Method Descriptions

RID make_vrs_texture(target_size: Vector2, eye_foci: PackedVector2Array) 

Generates the VRS texture based on a render target_size adjusted by our VRS tile size. For each eyes focal point passed in eye_foci a layer is created. Focal point should be in NDC.

The result will be cached, requesting a VRS texture with unchanged parameters and settings will return the cached RID.
# ZIPPacker

Inherits: RefCounted < Object

Allows the creation of ZIP files.

## Description

This class implements a writer that allows storing the multiple blobs in a ZIP archive. See also ZIPReader and PCKPacker.

```gdscript
# Create a ZIP archive with a single file at its root.
func write_zip_file():
    var writer = ZIPPacker.new()
    var err = writer.open("user://archive.zip")
    if err != OK:
        return err
    writer.start_file("hello.txt")
    writer.write_file("Hello World".to_utf8_buffer())
    writer.close_file()
    writer.close()
    return OK
```

## Properties

int | compression_level | -1

## Methods

Error | add_directory(path: String, permissions: BitField[UnixPermissionFlags] = 493, modified_time: int = 0)
Error | close()
Error | close_file()
Error | open(path: String, append: ZipAppend = 0)
Error | start_file(path: String, permissions: BitField[UnixPermissionFlags] = 420, modified_time: int = 0)
Error | write_file(data: PackedByteArray)

---

## Enumerations

enum ZipAppend
ZipAppend APPEND_CREATE = 0

Create a new zip archive at the given path.

ZipAppend APPEND_CREATEAFTER = 1

Append a new zip archive to the end of the already existing file at the given path.

ZipAppend APPEND_ADDINZIP = 2

Add new files to the existing zip archive at the given path.

---

enum CompressionLevel
CompressionLevel COMPRESSION_DEFAULT = -1

Start a file with the default Deflate compression level (6). This is a good compromise between speed and file size.

CompressionLevel COMPRESSION_NONE = 0

Start a file with no compression. This is also known as the "Store" compression mode and is the fastest method of packing files inside a ZIP archive. Consider using this mode for files that are already compressed (such as JPEG, PNG, MP3, or Ogg Vorbis files).

CompressionLevel COMPRESSION_FAST = 1

Start a file with the fastest Deflate compression level (1). This is fast to compress, but results in larger file sizes than COMPRESSION_DEFAULT. Decompression speed is generally unaffected by the chosen compression level.

CompressionLevel COMPRESSION_BEST = 9

Start a file with the best Deflate compression level (9). This is slow to compress, but results in smaller file sizes than COMPRESSION_DEFAULT. Decompression speed is generally unaffected by the chosen compression level.

---

## Property Descriptions

int compression_level = -1 

- void set_compression_level(value: int)
- int get_compression_level()

The compression level used when start_file() is called. Use CompressionLevel as a reference.

---

## Method Descriptions

Error add_directory(path: String, permissions: BitField[UnixPermissionFlags] = 493, modified_time: int = 0) 

Adds directory to the archive. If modified_time is set to 0, current system time is used.

Note: Directories are automatically created when start_file() is called, use this function before adding files to create directories with custom permissions and modification time.

---

Error close() 

Closes the underlying resources used by this instance.

---

Error close_file() 

Stops writing to a file within the archive.

It will fail if there is no open file.

---

Error open(path: String, append: ZipAppend = 0) 

Opens a zip file for writing at the given path using the specified write mode.

This must be called before everything else.

---

Error start_file(path: String, permissions: BitField[UnixPermissionFlags] = 420, modified_time: int = 0) 

Starts writing to a file within the archive. Only one file can be written at the same time. If modified_time is set to 0, current system time is used.

Must be called after open().

---

Error write_file(data: PackedByteArray) 

Write the given data to the file.

Needs to be called after start_file().
# ZIPReader

Inherits: RefCounted < Object

Allows reading the content of a ZIP file.

## Description

This class implements a reader that can extract the content of individual files inside a ZIP archive. See also ZIPPacker.

```gdscript
# Read a single file from a ZIP archive.
func read_zip_file():
    var reader = ZIPReader.new()
    var err = reader.open("user://archive.zip")
    if err != OK:
        return PackedByteArray()
    var res = reader.read_file("hello.txt")
    reader.close()
    return res
# Extract all files from a ZIP archive, preserving the directories within.
# This acts like the "Extract all" functionality from most archive managers.
func extract_all_from_zip():
    var reader = ZIPReader.new()
    reader.open("res://archive.zip")
    # Destination directory for the extracted files (this folder must exist before extraction).
    # Not all ZIP archives put everything in a single root folder,
    # which means several files/folders may be created in `root_dir` after extraction.
    var root_dir = DirAccess.open("user://")
    var files = reader.get_files()
    for file_path in files:
        # If the current entry is a directory.
        if file_path.ends_with("/"):
            root_dir.make_dir_recursive(file_path)
            continue
        # Write file contents, creating folders automatically when needed.
        # Not all ZIP archives are strictly ordered, so we need to do this in case
        # the file entry comes before the folder entry.
        root_dir.make_dir_recursive(root_dir.get_current_dir().path_join(file_path).get_base_dir())
        var file = FileAccess.open(root_dir.get_current_dir().path_join(file_path), FileAccess.WRITE)
        var buffer = reader.read_file(file_path)
        file.store_buffer(buffer)
```

## Methods

Error | close()
bool | file_exists(path: String, case_sensitive: bool = true)
int | get_compression_level(path: String, case_sensitive: bool = true)
PackedStringArray | get_files()
Error | open(path: String)
PackedByteArray | read_file(path: String, case_sensitive: bool = true)

---

## Method Descriptions

Error close() 

Closes the underlying resources used by this instance.

---

bool file_exists(path: String, case_sensitive: bool = true) 

Returns true if the file exists in the loaded zip archive.

Must be called after open().

---

int get_compression_level(path: String, case_sensitive: bool = true) 

Returns the compression level of the file in the loaded zip archive. Returns -1 if the file doesn't exist or any other error occurs. Must be called after open().

---

PackedStringArray get_files() 

Returns the list of names of all files in the loaded archive.

Must be called after open().

---

Error open(path: String) 

Opens the zip archive at the given path and reads its file index.

---

PackedByteArray read_file(path: String, case_sensitive: bool = true) 

Loads the whole content of a file in the loaded zip archive into memory and returns it.

Must be called after open().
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
