# OpenXRExtensionWrapper

Inherits: Object

Inherited By: OpenXRAndroidThreadSettingsExtension, OpenXRExtensionWrapperExtension, OpenXRFrameSynthesisExtension, OpenXRFutureExtension, OpenXRRenderModelExtension, OpenXRSpatialAnchorCapability, OpenXRSpatialEntityExtension, OpenXRSpatialMarkerTrackingCapability, OpenXRSpatialPlaneTrackingCapability

Allows implementing OpenXR extensions with GDExtension.

## Description

OpenXRExtensionWrapper allows implementing OpenXR extensions with GDExtension. The extension should be registered with register_extension_wrapper().

When OpenXRInterface is initialized as the primary interface and any Viewport has Viewport.use_xr set to true, OpenXR will become involved in Godot's rendering process. If ProjectSettings.rendering/driver/threads/thread_model is set to "Separate", Godot's renderer will run on its own thread, and special care must be taken in all OpenXRExtensionWrappers in order to prevent crashes or unexpected behavior. Some virtual methods will be called on the render thread, and any data they access should not be directly written to on the main thread. This is to prevent two potential issues:

1. Changes intended for the next frame, taking effect on the current frame. When using the "Separate" thread model, the main thread will immediately start working on the next frame while the render thread may still be rendering the current frame. If the main thread changes anything used by the render thread directly, the change could end up being used one frame earlier than intended.
2. Reading and writing to the same data at the same time from different threads can lead to the render thread using data in an invalid state.

In most cases, the solution is to use RenderingServer.call_on_render_thread() to schedule Callables to write to any data used on the render thread. When using the "Separate" thread model, these Callables will run after the renderer finishes the current frame and before it starts rendering the next frame. When not using this mode, they'll run immediately, so it's recommended to always use RenderingServer.call_on_render_thread() in these cases, which will allow your code to do the right thing regardless of the thread model.

Any virtual methods that run on the render thread will be noted below.

## Methods

int | _get_composition_layer(index: int) virtual
int | _get_composition_layer_count() virtual
int | _get_composition_layer_order(index: int) virtual
Dictionary | _get_requested_extensions(xr_version: int) virtual
PackedStringArray | _get_suggested_tracker_names() virtual
Array[Dictionary] | _get_viewport_composition_layer_extension_properties() virtual
Dictionary | _get_viewport_composition_layer_extension_property_defaults() virtual
void | _on_before_instance_created() virtual
bool | _on_event_polled(event: const void*) virtual
void | _on_instance_created(instance: int) virtual
void | _on_instance_destroyed() virtual
void | _on_main_swapchains_created() virtual
void | _on_post_draw_viewport(viewport: RID) virtual
void | _on_pre_draw_viewport(viewport: RID) virtual
void | _on_pre_render() virtual
void | _on_process() virtual
void | _on_register_metadata(interaction_profile_metadata: OpenXRInteractionProfileMetadata) virtual
void | _on_session_created(session: int) virtual
void | _on_session_destroyed() virtual
void | _on_state_exiting() virtual
void | _on_state_focused() virtual
void | _on_state_idle() virtual
void | _on_state_loss_pending() virtual
void | _on_state_ready() virtual
void | _on_state_stopping() virtual
void | _on_state_synchronized() virtual
void | _on_state_visible() virtual
void | _on_sync_actions() virtual
void | _on_viewport_composition_layer_destroyed(layer: const void*) virtual
void | _prepare_view_configuration(view_count: int) virtual
void | _print_view_configuration_info(view: int) virtual const
int | _set_android_surface_swapchain_create_info_and_get_next_pointer(property_values: Dictionary, next_pointer: void*) virtual
int | _set_frame_end_info_and_get_next_pointer(next_pointer: void*) virtual
int | _set_frame_wait_info_and_get_next_pointer(next_pointer: void*) virtual
int | _set_hand_joint_locations_and_get_next_pointer(hand_index: int, next_pointer: void*) virtual
int | _set_instance_create_info_and_get_next_pointer(xr_version: int, next_pointer: void*) virtual
int | _set_projection_layer_and_get_next_pointer(next_pointer: void*) virtual
int | _set_projection_views_and_get_next_pointer(view_index: int, next_pointer: void*) virtual
int | _set_reference_space_create_info_and_get_next_pointer(reference_space_type: int, next_pointer: void*) virtual
int | _set_session_create_and_get_next_pointer(next_pointer: void*) virtual
int | _set_swapchain_create_info_and_get_next_pointer(next_pointer: void*) virtual
int | _set_system_properties_and_get_next_pointer(next_pointer: void*) virtual
int | _set_view_configuration_and_get_next_pointer(view: int, next_pointer: void*) virtual
int | _set_view_locate_info_and_get_next_pointer(next_pointer: void*) virtual
int | _set_viewport_composition_layer_and_get_next_pointer(layer: const void*, property_values: Dictionary, next_pointer: void*) virtual
OpenXRAPIExtension | get_openxr_api()
void | register_extension_wrapper()

---

## Method Descriptions

int _get_composition_layer(index: int) virtual 

Returns a pointer to an XrCompositionLayerBaseHeader struct to provide the given composition layer.

This will only be called if the extension previously registered itself with OpenXRAPIExtension.register_composition_layer_provider().

Note: This virtual method will be called on the render thread. Additionally, the data it returns will be used shortly after this method is called, so it needs to remain valid until the next time _on_pre_render() runs.

---

int _get_composition_layer_count() virtual 

Returns the number of composition layers this extension wrapper provides via _get_composition_layer().

This will only be called if the extension previously registered itself with OpenXRAPIExtension.register_composition_layer_provider().

Note: This virtual method will be called on the render thread. Additionally, the data it returns will be used shortly after this method is called, so it needs to remain valid until the next time _on_pre_render() runs.

---

int _get_composition_layer_order(index: int) virtual 

Returns an integer that will be used to sort the given composition layer provided via _get_composition_layer(). Lower numbers will move the layer to the front of the list, and higher numbers to the end. The default projection layer has an order of 0, so layers provided by this method should probably be above or below (but not exactly) 0.

This will only be called if the extension previously registered itself with OpenXRAPIExtension.register_composition_layer_provider().

Note: This virtual method will be called on the render thread. Additionally, the data it returns will be used shortly after this method is called, so it needs to remain valid until the next time _on_pre_render() runs.

---

Dictionary _get_requested_extensions(xr_version: int) virtual 

Returns a Dictionary of OpenXR extensions related to this extension. xr_version specifies the OpenXR version we're instantiating. This will be zero if the editor requests this list to flag supported features. The Dictionary should contain the name of the extension, mapped to a bool * cast to an integer:

- If the bool * is a nullptr this extension is mandatory.
- If the bool * points to a boolean, the boolean will be updated to true if the extension is enabled.

---

PackedStringArray _get_suggested_tracker_names() virtual 

Returns a PackedStringArray of positional tracker names that are used within the extension wrapper.

---

Array[Dictionary] _get_viewport_composition_layer_extension_properties() virtual 

Gets an array of Dictionarys that represent properties, just like Object._get_property_list(), that will be added to OpenXRCompositionLayer nodes.

Note: This virtual method will be called on the render thread.

---

Dictionary _get_viewport_composition_layer_extension_property_defaults() virtual 

Gets a Dictionary containing the default values for the properties returned by _get_viewport_composition_layer_extension_properties().

---

void _on_before_instance_created() virtual 

Called before the OpenXR instance is created.

Note: This virtual method will be called on the main thread, however, it will be called before OpenXR becomes involved in rendering, so it is safe to write to data that will be used by the render thread.

---

bool _on_event_polled(event: const void*) virtual 

Called when there is an OpenXR event to process. When implementing, return true if the event was handled, return false otherwise.

---

void _on_instance_created(instance: int) virtual 

Called right after the OpenXR instance is created.

Note: This virtual method will be called on the main thread, however, it will be called before OpenXR becomes involved in rendering, so it is safe to write to data that will be used by the render thread.

---

void _on_instance_destroyed() virtual 

Called right before the OpenXR instance is destroyed.

Note: This virtual method will be called on the main thread, however, it will be called after OpenXR is done being involved in rendering, so it is safe to write to data that was used by the render thread.

---

void _on_main_swapchains_created() virtual 

Called right after the main swapchains are (re)created.

Note: This virtual method will be called on the render thread.

---

void _on_post_draw_viewport(viewport: RID) virtual 

Called right after the given viewport is rendered.

Note: The draw commands might only be queued at this point, not executed.

Note: This virtual method will be called on the render thread.

---

void _on_pre_draw_viewport(viewport: RID) virtual 

Called right before the given viewport is rendered.

Note: This virtual method will be called on the render thread.

---

void _on_pre_render() virtual 

Called right before the XR viewports begin their rendering step.

Note: This virtual method will be called on the render thread.

---

void _on_process() virtual 

Called as part of the OpenXR process handling. This happens right before general and physics processing steps of the main loop. During this step controller data is queried and made available to game logic.

---

void _on_register_metadata(interaction_profile_metadata: OpenXRInteractionProfileMetadata) virtual 

Allows extensions to register additional controller metadata. This function is called even when the OpenXR API is not constructed as the metadata needs to be available to the editor.

Extensions should also provide metadata regardless of whether they are supported on the host system. The controller data is used to setup action maps for users who may have access to the relevant hardware.

---

void _on_session_created(session: int) virtual 

Called right after the OpenXR session is created.

Note: This virtual method will be called on the main thread, however, it will be called before OpenXR becomes involved in rendering, so it is safe to write to data that will be used by the render thread.

---

void _on_session_destroyed() virtual 

Called right before the OpenXR session is destroyed.

Note: This virtual method will be called on the main thread, however, it will be called after OpenXR is done being involved in rendering, so it is safe to write to data that was used by the render thread.

---

void _on_state_exiting() virtual 

Called when the OpenXR session state is changed to exiting.

---

void _on_state_focused() virtual 

Called when the OpenXR session state is changed to focused. This state is the active state when the game runs.

---

void _on_state_idle() virtual 

Called when the OpenXR session state is changed to idle.

---

void _on_state_loss_pending() virtual 

Called when the OpenXR session state is changed to loss pending.

---

void _on_state_ready() virtual 

Called when the OpenXR session state is changed to ready. This means OpenXR is ready to set up the session.

---

void _on_state_stopping() virtual 

Called when the OpenXR session state is changed to stopping.

---

void _on_state_synchronized() virtual 

Called when the OpenXR session state is changed to synchronized. OpenXR also returns to this state when the application loses focus.

---

void _on_state_visible() virtual 

Called when the OpenXR session state is changed to visible. This means OpenXR is now ready to receive frames.

---

void _on_sync_actions() virtual 

Called when OpenXR has performed its action sync.

---

void _on_viewport_composition_layer_destroyed(layer: const void*) virtual 

Called when a composition layer created via OpenXRCompositionLayer is destroyed.

layer is a pointer to an XrCompositionLayerBaseHeader struct.

---

void _prepare_view_configuration(view_count: int) virtual 

Called before _set_view_configuration_and_get_next_pointer() to allow the extension to reserve data for the given number of views.

---

void _print_view_configuration_info(view: int) virtual const 

Called to allow an extension to print additional information about its view configuration, if applicable. This will only be called if verbose output is enabled.

---

int _set_android_surface_swapchain_create_info_and_get_next_pointer(property_values: Dictionary, next_pointer: void*) virtual 

Add additional data structures to Android surface swapchains created by OpenXRCompositionLayer.

property_values contains the values of the properties returned by _get_viewport_composition_layer_extension_properties().

Note: This virtual method will be called on the render thread.

---

int _set_frame_end_info_and_get_next_pointer(next_pointer: void*) virtual 

Add additional data structures to XrFrameEndInfo.

This will only be called if the extension previously registered itself with OpenXRAPIExtension.register_frame_info_extension().

Note: This virtual method will be called on the render thread. Additionally, the data it returns will be used shortly after this method is called, so it needs to remain valid until the next time _on_pre_render() runs.

---

int _set_frame_wait_info_and_get_next_pointer(next_pointer: void*) virtual 

Add additional data structures to XrFrameWaitInfo.

This will only be called if the extension previously registered itself with OpenXRAPIExtension.register_frame_info_extension().

Note: This virtual method will be called on the render thread.

---

int _set_hand_joint_locations_and_get_next_pointer(hand_index: int, next_pointer: void*) virtual 

Add additional data structures when each hand tracker is created.

---

int _set_instance_create_info_and_get_next_pointer(xr_version: int, next_pointer: void*) virtual 

Add additional data structures when the OpenXR instance is created. xr_version specifies the OpenXR version we're instantiating.

---

int _set_projection_layer_and_get_next_pointer(next_pointer: void*) virtual 

Adds additional data structures to XrCompositionLayerProjection.

This will only be called if the extension previously registered itself with OpenXRAPIExtension.register_projection_layer_extension().

---

int _set_projection_views_and_get_next_pointer(view_index: int, next_pointer: void*) virtual 

Add additional data structures to the projection view of the given view_index.

Note: This virtual method will be called on the render thread. Additionally, the data it returns will be used shortly after this method is called, so it needs to remain valid until the next time _on_pre_render() runs.

---

int _set_reference_space_create_info_and_get_next_pointer(reference_space_type: int, next_pointer: void*) virtual 

Add additional data structures to XrReferenceSpaceCreateInfo.

---

int _set_session_create_and_get_next_pointer(next_pointer: void*) virtual 

Add additional data structures when the OpenXR session is created.

---

int _set_swapchain_create_info_and_get_next_pointer(next_pointer: void*) virtual 

Add additional data structures when creating OpenXR swapchains.

---

int _set_system_properties_and_get_next_pointer(next_pointer: void*) virtual 

Add additional data structures when querying OpenXR system abilities.

---

int _set_view_configuration_and_get_next_pointer(view: int, next_pointer: void*) virtual 

Add additional data structures when querying OpenXR view configuration.

---

int _set_view_locate_info_and_get_next_pointer(next_pointer: void*) virtual 

Add additional data structures to XrViewLocateInfo.

This will only be called if the extension previously registered itself with OpenXRAPIExtension.register_frame_info_extension().

Note: This virtual method will be called on the render thread. Additionally, the data it returns will be used shortly after this method is called, so it needs to remain valid until the next time _on_pre_render() runs.

---

int _set_viewport_composition_layer_and_get_next_pointer(layer: const void*, property_values: Dictionary, next_pointer: void*) virtual 

Add additional data structures to composition layers created by OpenXRCompositionLayer.

property_values contains the values of the properties returned by _get_viewport_composition_layer_extension_properties().

layer is a pointer to an XrCompositionLayerBaseHeader struct.

Note: This virtual method will be called on the render thread. Additionally, the data it returns will be used shortly after this method is called, so it needs to remain valid until the next time _on_pre_render() runs.

---

OpenXRAPIExtension get_openxr_api() 

Returns the created OpenXRAPIExtension, which can be used to access the OpenXR API.

---

void register_extension_wrapper() 

Registers the extension. This should happen at core module initialization level.

Note: This cannot be called once OpenXR has been initialized.
# OpenXRExtensionWrapperExtension

Deprecated: Use OpenXRExtensionWrapper instead.

Inherits: OpenXRExtensionWrapper < Object

Allows implementing OpenXR extensions with GDExtension.

## Description

OpenXRExtensionWrapperExtension allows implementing OpenXR extensions with GDExtension. The extension should be registered with OpenXRExtensionWrapper.register_extension_wrapper().
# OpenXRFrameSynthesisExtension

Inherits: OpenXRExtensionWrapper < Object

The OpenXR Frame synthesis extension allows for advanced reprojection at low(er) framerates.

## Description

This class implements the OpenXR Frame synthesis extension [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_EXT_frame_synthesis]. When enabled in the project settings and supported by the XR runtime in use, frame synthesis uses advanced reprojection techniques to inject additional frames so that your XR experience hits the full frame rate of the device.

## Properties

bool | enabled | false
bool | relax_frame_interval | false

## Methods

bool | is_available() const
void | skip_next_frame()

---

## Property Descriptions

bool enabled = false 

- void set_enabled(value: bool)
- bool is_enabled()

Enable frame synthesis. When true motion vector and depth data is provided to the XR runtime.

---

bool relax_frame_interval = false 

- void set_relax_frame_interval(value: bool)
- bool get_relax_frame_interval()

If true this informs the XR runtime we will be providing frames at a greatly reduced rate. Enable this when you expect your application to run at low framerates and wish to inject multiple reprojected frames.

---

## Method Descriptions

bool is_available() const 

Returns true if frame synthesis is enabled in the project settings and the current XR runtime supports frame synthesis. The value returned will only be valid once OpenXR has been initialized.

---

void skip_next_frame() 

Queues the next frame to be skipped when supplying motion vector and depth data. Call this after teleporting your player or a similar action has moved the player to prevent incorrect reprojection results due to this movement.
# OpenXRFutureExtension

Inherits: OpenXRExtensionWrapper < Object

The OpenXR Future extension allows for asynchronous APIs to be used.

## Description

This is a support extension in OpenXR that allows other OpenXR extensions to start asynchronous functions and get a callback after this function finishes. It is not intended for consumption within GDScript but can be accessed from GDExtension.

## Methods

void | cancel_future(future: int)
bool | is_active() const
OpenXRFutureResult | register_future(future: int, on_success: Callable = Callable())

---

## Method Descriptions

void cancel_future(future: int) 

Cancels an in-progress future. future must be an XrFutureEXT value previously returned by an API that started an asynchronous function.

---

bool is_active() const 

Returns true if futures are available in the OpenXR runtime used. This function will only return a usable result after OpenXR has been initialized.

---

OpenXRFutureResult register_future(future: int, on_success: Callable = Callable()) 

Register an OpenXR Future object so we monitor for completion. future must be an XrFutureEXT value previously returned by an API that started an asynchronous function.

You can optionally specify on_success, it will be invoked on successful completion of the future.

Or you can use the returned OpenXRFutureResult object to await its OpenXRFutureResult.completed signal.

```gdscript
var future_result = OpenXRFutureExtension.register_future(future)
await future_result.completed
if future_result.get_status() == OpenXRFutureResult.RESULT_FINISHED:
    # Handle your success
    pass
```
# OpenXRFutureResult

Inherits: RefCounted < Object

Result object tracking the asynchronous result of an OpenXR Future object.

## Description

Result object tracking the asynchronous result of an OpenXR Future object, you can use this object to track the result status.

## Methods

void | cancel_future()
int | get_future() const
Variant | get_result_value() const
ResultStatus | get_status() const
void | set_result_value(result_value: Variant)

---

## Signals

completed(result: OpenXRFutureResult) 

Emitted when the asynchronous function is finished or has been cancelled.

---

## Enumerations

enum ResultStatus
ResultStatus RESULT_RUNNING = 0

The asynchronous function is running.

ResultStatus RESULT_FINISHED = 1

The asynchronous function has finished.

ResultStatus RESULT_CANCELLED = 2

The asynchronous function has been cancelled.

---

## Method Descriptions

void cancel_future() 

Cancel this future, this will interrupt and stop the asynchronous function.

---

int get_future() const 

Return the XrFutureEXT value this result relates to.

---

Variant get_result_value() const 

Returns the result value of our asynchronous function (if set by the extension). The type of this result value depends on the function being called. Consult the documentation of the relevant function.

---

ResultStatus get_status() const 

Returns the status of this result.

---

void set_result_value(result_value: Variant) 

Stores the result value we expose to the user.

Note: This method should only be called by an OpenXR extension that implements an asynchronous function.
# OpenXRInteractionProfileMetadata

Inherits: Object

Meta class registering supported devices in OpenXR.

## Description

This class allows OpenXR core and extensions to register metadata relating to supported interaction devices such as controllers, trackers, haptic devices, etc. It is primarily used by the action map editor and to sanitize any action map by removing extension-dependent entries when applicable.

## Methods

void | register_interaction_profile(display_name: String, openxr_path: String, openxr_extension_names: String)
void | register_io_path(interaction_profile: String, display_name: String, toplevel_path: String, openxr_path: String, openxr_extension_names: String, action_type: ActionType)
void | register_path_rename(old_name: String, new_name: String)
void | register_profile_rename(old_name: String, new_name: String)
void | register_top_level_path(display_name: String, openxr_path: String, openxr_extension_names: String)

---

## Method Descriptions

void register_interaction_profile(display_name: String, openxr_path: String, openxr_extension_names: String) 

Registers an interaction profile using its OpenXR designation (e.g. /interaction_profiles/khr/simple_controller is the profile for OpenXR's simple controller profile).

display_name is the description shown to the user. openxr_path is the interaction profile path being registered. openxr_extension_names optionally restricts this profile to the given extension being enabled/available. If the extension is not available, the profile and all related entries used in an action map are filtered out.

---

void register_io_path(interaction_profile: String, display_name: String, toplevel_path: String, openxr_path: String, openxr_extension_names: String, action_type: ActionType) 

Registers an input/output path for the given interaction_profile. The profile should previously have been registered using register_interaction_profile(). display_name is the description shown to the user. toplevel_path specifies the bind path this input/output can be bound to (e.g. /user/hand/left or /user/hand/right). openxr_path is the action input/output being registered (e.g. /user/hand/left/input/aim/pose). openxr_extension_names restricts this input/output to an enabled/available extension, this doesn't need to repeat the extension on the profile but relates to overlapping extension (e.g. XR_EXT_palm_pose that introduces …/input/palm_ext/pose input paths). action_type defines the type of input or output provided by OpenXR.

---

void register_path_rename(old_name: String, new_name: String) 

Allows for renaming old input/output paths to new paths in order to load and process older action maps.

---

void register_profile_rename(old_name: String, new_name: String) 

Allows for renaming old interaction profile paths to new paths in order to load and process older action maps.

---

void register_top_level_path(display_name: String, openxr_path: String, openxr_extension_names: String) 

Registers a top level path to which profiles can be bound. For instance /user/hand/left refers to the bind point for the player's left hand. Extensions can register additional top level paths, for instance a haptic vest extension might register /user/body/vest.

display_name is the name shown to the user. openxr_path is the top level path being registered. openxr_extension_names is optional and ensures the top level path is only used if the specified extension is available/enabled.

When a top level path ends up being bound by OpenXR, an XRPositionalTracker is instantiated to manage the state of the device.
# OpenXRInterface

Inherits: XRInterface < RefCounted < Object

Our OpenXR interface.

## Description

The OpenXR interface allows Godot to interact with OpenXR runtimes and make it possible to create XR experiences and games.

Due to the needs of OpenXR this interface works slightly different than other plugin based XR interfaces. It needs to be initialized when Godot starts. You need to enable OpenXR, settings for this can be found in your games project settings under the XR heading. You do need to mark a viewport for use with XR in order for Godot to know which render result should be output to the headset.

## Tutorials

- Setting up XR

## Properties

float | display_refresh_rate | 0.0
bool | foveation_dynamic | false
int | foveation_level | 0
bool | foveation_with_subsampled_images | false
float | render_target_size_multiplier | 1.0
float | vrs_min_radius | 20.0
float | vrs_strength | 1.0

## Methods

Array | get_action_sets() const
Array | get_available_display_refresh_rates() const
Vector3 | get_hand_joint_angular_velocity(hand: Hand, joint: HandJoints) const
BitField[HandJointFlags] | get_hand_joint_flags(hand: Hand, joint: HandJoints) const
Vector3 | get_hand_joint_linear_velocity(hand: Hand, joint: HandJoints) const
Vector3 | get_hand_joint_position(hand: Hand, joint: HandJoints) const
float | get_hand_joint_radius(hand: Hand, joint: HandJoints) const
Quaternion | get_hand_joint_rotation(hand: Hand, joint: HandJoints) const
HandTrackedSource | get_hand_tracking_source(hand: Hand) const
HandMotionRange | get_motion_range(hand: Hand) const
SessionState | get_session_state()
bool | is_action_set_active(name: String) const
bool | is_eye_gaze_interaction_supported()
bool | is_foveation_supported() const
bool | is_hand_interaction_supported() const
bool | is_hand_tracking_supported()
bool | is_user_presence_supported() const
bool | is_user_present() const
void | set_action_set_active(name: String, active: bool)
void | set_cpu_level(level: PerfSettingsLevel)
void | set_gpu_level(level: PerfSettingsLevel)
void | set_motion_range(hand: Hand, motion_range: HandMotionRange)

---

## Signals

cpu_level_changed(sub_domain: int, from_level: int, to_level: int) 

Informs the device CPU performance level has changed in the specified subdomain.

---

gpu_level_changed(sub_domain: int, from_level: int, to_level: int) 

Informs the device GPU performance level has changed in the specified subdomain.

---

instance_exiting() 

Informs our OpenXR instance is exiting.

---

pose_recentered() 

Informs the user queued a recenter of the player position.

---

refresh_rate_changed(refresh_rate: float) 

Informs the user the HMD refresh rate has changed.

Note: Only emitted if XR runtime supports the refresh rate extension.

---

session_begun() 

Informs our OpenXR session has been started.

---

session_focussed() 

Informs our OpenXR session now has focus, for example output is sent to the HMD and we're receiving XR input.

---

session_loss_pending() 

Informs our OpenXR session is in the process of being lost.

---

session_stopping() 

Informs our OpenXR session is stopping.

---

session_synchronized() 

Informs our OpenXR session has been synchronized.

---

session_visible() 

Informs our OpenXR session is now visible, for example output is sent to the HMD but we don't receive XR input.

---

user_presence_changed(is_user_present: bool) 

Signal emitted when the user presence value changes.

Note: This signal will not be emitted during application startup and application shutdown. Developers should assume user presence is gained on startup and lost on shutdown.

---

## Enumerations

enum SessionState
SessionState SESSION_STATE_UNKNOWN = 0

The state of the session is unknown, we haven't tried setting up OpenXR yet.

SessionState SESSION_STATE_IDLE = 1

The initial state after the OpenXR session is created or after the session is destroyed.

SessionState SESSION_STATE_READY = 2

OpenXR is ready to begin our session. session_begun is emitted when we change to this state.

SessionState SESSION_STATE_SYNCHRONIZED = 3

The application has synched its frame loop with the runtime but we're not rendering anything. session_synchronized is emitted when we change to this state.

SessionState SESSION_STATE_VISIBLE = 4

The application has synched its frame loop with the runtime and we're rendering output to the user, however we receive no user input. session_visible is emitted when we change to this state.

Note: This is the current state just before we get the focused state, whenever the user opens a system menu, switches to another application, or takes off their headset.

SessionState SESSION_STATE_FOCUSED = 5

The application has synched its frame loop with the runtime, we're rendering output to the user and we're receiving XR input. session_focussed is emitted when we change to this state.

Note: This is the state OpenXR will be in when the user can fully interact with your game.

SessionState SESSION_STATE_STOPPING = 6

Our session is being stopped. session_stopping is emitted when we change to this state.

SessionState SESSION_STATE_LOSS_PENDING = 7

The session is about to be lost. session_loss_pending is emitted when we change to this state.

SessionState SESSION_STATE_EXITING = 8

The OpenXR instance is about to be destroyed and we're exiting. instance_exiting is emitted when we change to this state.

---

enum Hand
Hand HAND_LEFT = 0

Left hand.

Hand HAND_RIGHT = 1

Right hand.

Hand HAND_MAX = 2

Maximum value for the hand enum.

---

enum HandMotionRange
HandMotionRange HAND_MOTION_RANGE_UNOBSTRUCTED = 0

Full hand range, if user closes their hands, we make a full fist.

HandMotionRange HAND_MOTION_RANGE_CONFORM_TO_CONTROLLER = 1

Conform to controller, if user closes their hands, the tracked data conforms to the shape of the controller.

HandMotionRange HAND_MOTION_RANGE_MAX = 2

Maximum value for the motion range enum.

---

enum HandTrackedSource
HandTrackedSource HAND_TRACKED_SOURCE_UNKNOWN = 0

The source of hand tracking data is unknown (the extension is likely unsupported).

HandTrackedSource HAND_TRACKED_SOURCE_UNOBSTRUCTED = 1

The source of hand tracking is unobstructed, this means that an accurate method of hand tracking is used, e.g. optical hand tracking, data gloves, etc.

HandTrackedSource HAND_TRACKED_SOURCE_CONTROLLER = 2

The source of hand tracking is a controller, bone positions are inferred from controller inputs.

HandTrackedSource HAND_TRACKED_SOURCE_MAX = 3

Represents the size of the HandTrackedSource enum.

---

enum HandJoints
HandJoints HAND_JOINT_PALM = 0

Palm joint.

HandJoints HAND_JOINT_WRIST = 1

Wrist joint.

HandJoints HAND_JOINT_THUMB_METACARPAL = 2

Thumb metacarpal joint.

HandJoints HAND_JOINT_THUMB_PROXIMAL = 3

Thumb proximal joint.

HandJoints HAND_JOINT_THUMB_DISTAL = 4

Thumb distal joint.

HandJoints HAND_JOINT_THUMB_TIP = 5

Thumb tip joint.

HandJoints HAND_JOINT_INDEX_METACARPAL = 6

Index finger metacarpal joint.

HandJoints HAND_JOINT_INDEX_PROXIMAL = 7

Index finger phalanx proximal joint.

HandJoints HAND_JOINT_INDEX_INTERMEDIATE = 8

Index finger phalanx intermediate joint.

HandJoints HAND_JOINT_INDEX_DISTAL = 9

Index finger phalanx distal joint.

HandJoints HAND_JOINT_INDEX_TIP = 10

Index finger tip joint.

HandJoints HAND_JOINT_MIDDLE_METACARPAL = 11

Middle finger metacarpal joint.

HandJoints HAND_JOINT_MIDDLE_PROXIMAL = 12

Middle finger phalanx proximal joint.

HandJoints HAND_JOINT_MIDDLE_INTERMEDIATE = 13

Middle finger phalanx intermediate joint.

HandJoints HAND_JOINT_MIDDLE_DISTAL = 14

Middle finger phalanx distal joint.

HandJoints HAND_JOINT_MIDDLE_TIP = 15

Middle finger tip joint.

HandJoints HAND_JOINT_RING_METACARPAL = 16

Ring finger metacarpal joint.

HandJoints HAND_JOINT_RING_PROXIMAL = 17

Ring finger phalanx proximal joint.

HandJoints HAND_JOINT_RING_INTERMEDIATE = 18

Ring finger phalanx intermediate joint.

HandJoints HAND_JOINT_RING_DISTAL = 19

Ring finger phalanx distal joint.

HandJoints HAND_JOINT_RING_TIP = 20

Ring finger tip joint.

HandJoints HAND_JOINT_LITTLE_METACARPAL = 21

Pinky finger metacarpal joint.

HandJoints HAND_JOINT_LITTLE_PROXIMAL = 22

Pinky finger phalanx proximal joint.

HandJoints HAND_JOINT_LITTLE_INTERMEDIATE = 23

Pinky finger phalanx intermediate joint.

HandJoints HAND_JOINT_LITTLE_DISTAL = 24

Pinky finger phalanx distal joint.

HandJoints HAND_JOINT_LITTLE_TIP = 25

Pinky finger tip joint.

HandJoints HAND_JOINT_MAX = 26

Represents the size of the HandJoints enum.

---

enum PerfSettingsLevel
PerfSettingsLevel PERF_SETTINGS_LEVEL_POWER_SAVINGS = 0

The application has entered a non-XR section (head-locked / static screen), during which power savings are to be prioritized.

PerfSettingsLevel PERF_SETTINGS_LEVEL_SUSTAINED_LOW = 1

The application has entered a low and stable complexity section, during which reducing power is more important than occasional late rendering frames.

PerfSettingsLevel PERF_SETTINGS_LEVEL_SUSTAINED_HIGH = 2

The application has entered a high or dynamic complexity section, during which the XR Runtime strives for consistent XR compositing and frame rendering within a thermally sustainable range.

PerfSettingsLevel PERF_SETTINGS_LEVEL_BOOST = 3

The application has entered a section with very high complexity, during which the XR Runtime is allowed to step up beyond the thermally sustainable range.

---

enum PerfSettingsSubDomain
PerfSettingsSubDomain PERF_SETTINGS_SUB_DOMAIN_COMPOSITING = 0

The compositing performance within the runtime has reached a new level.

PerfSettingsSubDomain PERF_SETTINGS_SUB_DOMAIN_RENDERING = 1

The application rendering performance has reached a new level.

PerfSettingsSubDomain PERF_SETTINGS_SUB_DOMAIN_THERMAL = 2

The temperature of the device has reached a new level.

---

enum PerfSettingsNotificationLevel
PerfSettingsNotificationLevel PERF_SETTINGS_NOTIF_LEVEL_NORMAL = 0

The sub-domain has reached a level where no further actions other than currently applied are necessary.

PerfSettingsNotificationLevel PERF_SETTINGS_NOTIF_LEVEL_WARNING = 1

The sub-domain has reached an early warning level where the application should start proactive mitigation actions.

PerfSettingsNotificationLevel PERF_SETTINGS_NOTIF_LEVEL_IMPAIRED = 2

The sub-domain has reached a critical level where the application should start drastic mitigation actions.

---

flags HandJointFlags: 

HandJointFlags HAND_JOINT_NONE = 0

No flags are set.

HandJointFlags HAND_JOINT_ORIENTATION_VALID = 1

If set, the orientation data is valid, otherwise, the orientation data is unreliable and should not be used.

HandJointFlags HAND_JOINT_ORIENTATION_TRACKED = 2

If set, the orientation data comes from tracking data, otherwise, the orientation data contains predicted data.

HandJointFlags HAND_JOINT_POSITION_VALID = 4

If set, the positional data is valid, otherwise, the positional data is unreliable and should not be used.

HandJointFlags HAND_JOINT_POSITION_TRACKED = 8

If set, the positional data comes from tracking data, otherwise, the positional data contains predicted data.

HandJointFlags HAND_JOINT_LINEAR_VELOCITY_VALID = 16

If set, our linear velocity data is valid, otherwise, the linear velocity data is unreliable and should not be used.

HandJointFlags HAND_JOINT_ANGULAR_VELOCITY_VALID = 32

If set, our angular velocity data is valid, otherwise, the angular velocity data is unreliable and should not be used.

---

## Property Descriptions

float display_refresh_rate = 0.0 

- void set_display_refresh_rate(value: float)
- float get_display_refresh_rate()

The display refresh rate for the current HMD. Only functional if this feature is supported by the OpenXR runtime and after the interface has been initialized.

---

bool foveation_dynamic = false 

- void set_foveation_dynamic(value: bool)
- bool get_foveation_dynamic()

If true, enables dynamic foveation adjustment. The interface must be initialized before this is accessible. If enabled, foveation will automatically be adjusted between low and foveation_level.

---

int foveation_level = 0 

- void set_foveation_level(value: int)
- int get_foveation_level()

The foveation level, from 0 (off) to 3 (high). The interface must be initialized before this is accessible.

---

bool foveation_with_subsampled_images = false 

- void set_foveation_with_subsampled_images(value: bool)
- bool get_foveation_with_subsampled_images()

If true, enables subsampled images with foveation, which can provide a performance boost on Vulkan.

---

float render_target_size_multiplier = 1.0 

- void set_render_target_size_multiplier(value: float)
- float get_render_target_size_multiplier()

The render size multiplier for the current HMD. Must be set before the interface has been initialized.

---

float vrs_min_radius = 20.0 

- void set_vrs_min_radius(value: float)
- float get_vrs_min_radius()

The minimum radius around the focal point where full quality is guaranteed if VRS is used as a percentage of screen size.

Note: Mobile and Forward+ renderers only. Requires Viewport.vrs_mode to be set to Viewport.VRS_XR.

---

float vrs_strength = 1.0 

- void set_vrs_strength(value: float)
- float get_vrs_strength()

The strength used to calculate the VRS density map. The greater this value, the more noticeable VRS is. This improves performance at the cost of quality.

Note: Mobile and Forward+ renderers only. Requires Viewport.vrs_mode to be set to Viewport.VRS_XR.

---

## Method Descriptions

Array get_action_sets() const 

Returns a list of action sets registered with Godot (loaded from the action map at runtime).

---

Array get_available_display_refresh_rates() const 

Returns a list of display refresh rates supported by the current HMD. Only returned if this feature is supported by the OpenXR runtime and after the interface has been initialized.

---

Vector3 get_hand_joint_angular_velocity(hand: Hand, joint: HandJoints) const 

Deprecated: Use XRHandTracker.get_hand_joint_angular_velocity() obtained from XRServer.get_tracker() instead.

If handtracking is enabled, returns the angular velocity of a joint (joint) of a hand (hand) as provided by OpenXR. This is relative to XROrigin3D!

---

BitField[HandJointFlags] get_hand_joint_flags(hand: Hand, joint: HandJoints) const 

Deprecated: Use XRHandTracker.get_hand_joint_flags() obtained from XRServer.get_tracker() instead.

If handtracking is enabled, returns flags that inform us of the validity of the tracking data.

---

Vector3 get_hand_joint_linear_velocity(hand: Hand, joint: HandJoints) const 

Deprecated: Use XRHandTracker.get_hand_joint_linear_velocity() obtained from XRServer.get_tracker() instead.

If handtracking is enabled, returns the linear velocity of a joint (joint) of a hand (hand) as provided by OpenXR. This is relative to XROrigin3D without worldscale applied!

---

Vector3 get_hand_joint_position(hand: Hand, joint: HandJoints) const 

Deprecated: Use XRHandTracker.get_hand_joint_transform() obtained from XRServer.get_tracker() instead.

If handtracking is enabled, returns the position of a joint (joint) of a hand (hand) as provided by OpenXR. This is relative to XROrigin3D without worldscale applied!

---

float get_hand_joint_radius(hand: Hand, joint: HandJoints) const 

Deprecated: Use XRHandTracker.get_hand_joint_radius() obtained from XRServer.get_tracker() instead.

If handtracking is enabled, returns the radius of a joint (joint) of a hand (hand) as provided by OpenXR. This is without worldscale applied!

---

Quaternion get_hand_joint_rotation(hand: Hand, joint: HandJoints) const 

Deprecated: Use XRHandTracker.get_hand_joint_transform() obtained from XRServer.get_tracker() instead.

If handtracking is enabled, returns the rotation of a joint (joint) of a hand (hand) as provided by OpenXR.

---

HandTrackedSource get_hand_tracking_source(hand: Hand) const 

Deprecated: Use XRHandTracker.hand_tracking_source obtained from XRServer.get_tracker() instead.

If handtracking is enabled and hand tracking source is supported, gets the source of the hand tracking data for hand.

---

HandMotionRange get_motion_range(hand: Hand) const 

If handtracking is enabled and motion range is supported, gets the currently configured motion range for hand.

---

SessionState get_session_state() 

Returns the current state of our OpenXR session.

---

bool is_action_set_active(name: String) const 

Returns true if the given action set is active.

---

bool is_eye_gaze_interaction_supported() 

Returns the capabilities of the eye gaze interaction extension.

Note: This only returns a valid value after OpenXR has been initialized.

---

bool is_foveation_supported() const 

Returns true if OpenXR's foveation extension is supported. The interface must be initialized before this returns a valid value.

Note: When using the Vulkan rendering driver, Viewport.vrs_mode must be set to Viewport.VRS_XR to support foveation.

---

bool is_hand_interaction_supported() const 

Returns true if OpenXR's hand interaction profile is supported and enabled.

Note: This only returns a valid value after OpenXR has been initialized.

---

bool is_hand_tracking_supported() 

Returns true if OpenXR's hand tracking is supported and enabled.

Note: This only returns a valid value after OpenXR has been initialized.

---

bool is_user_presence_supported() const 

Returns true if OpenXR's user presence extension is supported and enabled.

Note: This only returns a valid value after OpenXR has been initialized.

---

bool is_user_present() const 

Returns true if system has detected the presence of a user in the XR experience.

---

void set_action_set_active(name: String, active: bool) 

Sets the given action set as active or inactive.

---

void set_cpu_level(level: PerfSettingsLevel) 

Sets the CPU performance level of the OpenXR device.

---

void set_gpu_level(level: PerfSettingsLevel) 

Sets the GPU performance level of the OpenXR device.

---

void set_motion_range(hand: Hand, motion_range: HandMotionRange) 

If handtracking is enabled and motion range is supported, sets the currently configured motion range for hand to motion_range.
# OpenXRMarkerTracker

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialEntityTracker < XRPositionalTracker < XRTracker < RefCounted < Object

Spatial entity tracker for our spatial entity marker tracking extension.

## Description

Spatial entity tracker for our OpenXR spatial entity marker tracking extension. These trackers identify entities in our real space detected by a visual marker such as a QRCode or Aruco code, and map their location to our virtual space.

## Properties

Vector2 | bounds_size | Vector2(0, 0)
int | marker_id | 0
MarkerType | marker_type | 0

## Methods

Variant | get_marker_data() const
void | set_marker_data(marker_data: Variant)

---

## Property Descriptions

Vector2 bounds_size = Vector2(0, 0) 

- void set_bounds_size(value: Vector2)
- Vector2 get_bounds_size()

The bounds size for this marker.

---

int marker_id = 0 

- void set_marker_id(value: int)
- int get_marker_id()

The marker ID for this marker, this is only returned for Aruco and April Tag markers. Call get_marker_data() for QRCode markers.

---

MarkerType marker_type = 0 

- void set_marker_type(value: MarkerType)
- MarkerType get_marker_type()

The type of marker.

---

## Method Descriptions

Variant get_marker_data() const 

Returns the marker data for this marker. This can return a String or PackedByteArray. Only applicable to QR Code based markers.

---

void set_marker_data(marker_data: Variant) 

Sets the marker data for this marker.

Note: This should only be set by marker discovery logic.
# OpenXRPlaneTracker

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialEntityTracker < XRPositionalTracker < XRTracker < RefCounted < Object

Spatial entity tracker for our spatial entity plane tracking extension.

## Description

Spatial entity tracker for our OpenXR spatial entity plane tracking extension. These trackers identify entities in our real space such as walls, floors, tables, etc. and map their location to our virtual space.

## Properties

Vector2 | bounds_size | Vector2(0, 0)
PlaneAlignment | plane_alignment | 0
String | plane_label | ""

## Methods

void | clear_mesh_data()
Mesh | get_mesh()
Transform3D | get_mesh_offset() const
Shape3D | get_shape(thickness: float = 0.01)
void | set_mesh_data(origin: Transform3D, vertices: PackedVector2Array, indices: PackedInt32Array = PackedInt32Array())

---

## Signals

mesh_changed() 

Emitted when our mesh data has changed the mesh instance and collision needs to be updated.

---

## Property Descriptions

Vector2 bounds_size = Vector2(0, 0) 

- void set_bounds_size(value: Vector2)
- Vector2 get_bounds_size()

The bounding size of the plane. This is a 2D size.

---

PlaneAlignment plane_alignment = 0 

- void set_plane_alignment(value: PlaneAlignment)
- PlaneAlignment get_plane_alignment()

The main alignment in space of this plane.

---

String plane_label = "" 

- void set_plane_label(value: String)
- String get_plane_label()

The semantic label for this plane.

---

## Method Descriptions

void clear_mesh_data() 

Clears the mesh data for this tracker. You should only call this if you are handling your own discovery logic.

---

Mesh get_mesh() 

Gets a mesh created from either the mesh data or from our bounding size for this plane.

---

Transform3D get_mesh_offset() const 

Gets the transform by which to offset the mesh and collision shape from our pose to display these correctly.

---

Shape3D get_shape(thickness: float = 0.01) 

Gets a collision shape built either from the mesh data or from our bounding size for this plane.

---

void set_mesh_data(origin: Transform3D, vertices: PackedVector2Array, indices: PackedInt32Array = PackedInt32Array()) 

Sets the mesh data for this plane. You should only call this if you are handling your own discovery logic.
# OpenXRRenderModelExtension

Inherits: OpenXRExtensionWrapper < Object

This class implements the OpenXR Render Model Extension.

## Description

This class implements the OpenXR Render Model Extension, if enabled it will maintain a list of active render models and provides an interface to the render model data.

## Methods

bool | is_active() const
RID | render_model_create(render_model_id: int)
void | render_model_destroy(render_model: RID)
Array[RID] | render_model_get_all()
int | render_model_get_animatable_node_count(render_model: RID) const
String | render_model_get_animatable_node_name(render_model: RID, index: int) const
Transform3D | render_model_get_animatable_node_transform(render_model: RID, index: int) const
TrackingConfidence | render_model_get_confidence(render_model: RID) const
Transform3D | render_model_get_root_transform(render_model: RID) const
PackedStringArray | render_model_get_subaction_paths(render_model: RID)
String | render_model_get_top_level_path(render_model: RID) const
bool | render_model_is_animatable_node_visible(render_model: RID, index: int) const
Node3D | render_model_new_scene_instance(render_model: RID) const

---

## Signals

render_model_added(render_model: RID) 

Emitted when a new render model is added.

---

render_model_removed(render_model: RID) 

Emitted when a render model is removed.

---

render_model_top_level_path_changed(render_model: RID) 

Emitted when the top level path associated with a render model changed.

---

## Method Descriptions

bool is_active() const 

Returns true if OpenXR's render model extension is supported and enabled.

Note: This only returns a valid value after OpenXR has been initialized.

---

RID render_model_create(render_model_id: int) 

Creates a render model object within OpenXR using a render model id.

Note: This function is exposed for dependent OpenXR extensions that provide render model ids to be used with the render model extension.

---

void render_model_destroy(render_model: RID) 

Destroys a render model object within OpenXR that was previously created with render_model_create().

Note: This function is exposed for dependent OpenXR extensions that provide render model ids to be used with the render model extension.

---

Array[RID] render_model_get_all() 

Returns an array of all currently active render models registered with this extension.

---

int render_model_get_animatable_node_count(render_model: RID) const 

Returns the number of animatable nodes this render model has.

---

String render_model_get_animatable_node_name(render_model: RID, index: int) const 

Returns the name of the given animatable node.

---

Transform3D render_model_get_animatable_node_transform(render_model: RID, index: int) const 

Returns the current local transform for an animatable node. This is updated every frame.

---

TrackingConfidence render_model_get_confidence(render_model: RID) const 

Returns the tracking confidence of the tracking data for the render model.

---

Transform3D render_model_get_root_transform(render_model: RID) const 

Returns the root transform of a render model. This is the tracked position relative to our XROrigin3D node.

---

PackedStringArray render_model_get_subaction_paths(render_model: RID) 

Returns a list of active subaction paths for this render_model.

Note: If different devices are bound to your actions than available in suggested interaction bindings, this information shows paths related to the interaction bindings being mimicked by that device.

---

String render_model_get_top_level_path(render_model: RID) const 

Returns the top level path associated with this render_model. If provided this identifies whether the render model is associated with the player's hands or other body part.

---

bool render_model_is_animatable_node_visible(render_model: RID, index: int) const 

Returns true if this animatable node should be visible.

---

Node3D render_model_new_scene_instance(render_model: RID) const 

Returns an instance of a subscene that contains all MeshInstance3D nodes that allow you to visualize the render model.
# OpenXRSpatialAnchorCapability

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRExtensionWrapper < Object

Implementation for handling spatial entity anchor logic.

## Description

This is an internal class that handles the OpenXR anchor spatial entity extension.

## Methods

OpenXRFutureResult | create_default_persistence_context(user_callback: Callable = Callable())
OpenXRAnchorTracker | create_new_anchor(transform: Transform3D, spatial_context: RID = RID(), next: OpenXRStructureBase = null)
OpenXRFutureResult | create_persistence_context(scope: PersistenceScope, user_callback: Callable = Callable())
void | do_entity_update(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null)
void | free_persistence_context(persistence_context: RID)
int | get_persistence_context_handle(persistence_context: RID) const
bool | is_persistence_scope_supported(scope: PersistenceScope)
bool | is_spatial_anchor_supported()
bool | is_spatial_persistence_supported()
OpenXRFutureResult | persist_anchor(anchor_tracker: OpenXRAnchorTracker, persistence_context: RID = RID(), user_callback: Callable = Callable())
void | remove_anchor(anchor_tracker: OpenXRAnchorTracker)
OpenXRFutureResult | start_entity_discovery(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null, user_callback: Callable = Callable())
OpenXRFutureResult | unpersist_anchor(anchor_tracker: OpenXRAnchorTracker, persistence_context: RID = RID(), user_callback: Callable = Callable())

---

## Enumerations

enum PersistenceScope
PersistenceScope PERSISTENCE_SCOPE_SYSTEM_MANAGED = 1

Provides the application with read-only access (i.e. application cannot modify this scope) to spatial entities persisted and managed by the system. The application can use the UUID in the persistence component for this scope to correlate entities across spatial contexts and device reboots.

PersistenceScope PERSISTENCE_SCOPE_LOCAL_ANCHORS = 1000781000

Persistence operations and data access is limited to spatial anchors, on the same device, for the same user and same app (using persist_anchor() and unpersist_anchor() functions)

---

## Method Descriptions

OpenXRFutureResult create_default_persistence_context(user_callback: Callable = Callable()) 

Calls create_persistence_context() with a configuration that likely works with the XR runtime.

user_callback is called when the context is created.

---

OpenXRAnchorTracker create_new_anchor(transform: Transform3D, spatial_context: RID = RID(), next: OpenXRStructureBase = null) 

Creates a new anchor that will be tracked by the XR runtime. The transform should be a transform in the local space of your XROrigin3D node. If spatial_context is not specified the default will be used, this requires ProjectSettings.xr/openxr/extensions/spatial_entity/enable_builtin_anchor_detection to be set. The returned tracker will track the location in case our reference space changes.

next must be a valid next object for the XrSpatialAnchorCreateInfoEXT chain.

---

OpenXRFutureResult create_persistence_context(scope: PersistenceScope, user_callback: Callable = Callable()) 

Creates a new persistence context for storing persistent data.

Note: This is an asynchronous method and returns an OpenXRFutureResult object with which to track the status, discarding this object will not cancel the creation process. On success user_callback will be called if specified. The result value for this function is the RID for our persistence context.

---

void do_entity_update(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null) 

Calls OpenXRSpatialEntityExtension.update_spatial_entities() and OpenXRSpatialEntityExtension.query_snapshot() with the anchor entities associated with spatial_context.

component_data are the OpenXRSpatialComponentDatas to update for this anchor capability.

If next_snapshot_create is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.update_spatial_entities().

If next_snapshot_query is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.query_snapshot().

---

void free_persistence_context(persistence_context: RID) 

Frees a persistence context previously created with create_persistence_context().

---

int get_persistence_context_handle(persistence_context: RID) const 

Returns the internal handle for this persistence context.

Note: For GDExtension implementations.

---

bool is_persistence_scope_supported(scope: PersistenceScope) 

Returns true if this persistence scope is supported by our spatial anchor capability.

Note: Only valid after an OpenXR instance has been created.

---

bool is_spatial_anchor_supported() 

Returns true if spatial anchors are supported by the hardware. Only returns a valid value after OpenXR has been initialized.

---

bool is_spatial_persistence_supported() 

Returns true if persistent spatial anchors are supported by the hardware. Only returns a valid value after OpenXR has been initialized.

---

OpenXRFutureResult persist_anchor(anchor_tracker: OpenXRAnchorTracker, persistence_context: RID = RID(), user_callback: Callable = Callable()) 

Changes this anchor into a persistent anchor. This means its location will be stored on the device and the anchor will be restored the next time your application starts. If persistence_context is not specified the default will be used, this requires ProjectSettings.xr/openxr/extensions/spatial_entity/enable_builtin_anchor_detection to be set.

Note: This is an asynchronous method and returns an OpenXRFutureResult object with which to track the status, discarding this object will not cancel the creation process. On success user_callback will be called if specified. The result value for this function is a boolean which will be set to true on successful completion.

---

void remove_anchor(anchor_tracker: OpenXRAnchorTracker) 

Remove an anchor previously created with create_new_anchor(). If this anchor was persistent you must first call unpersist_anchor() and await its callback.

---

OpenXRFutureResult start_entity_discovery(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null, user_callback: Callable = Callable()) 

Calls OpenXRSpatialEntityExtension.discover_spatial_entities() and OpenXRSpatialEntityExtension.query_snapshot() with the anchor entities associated with spatial_context.

component_data are the OpenXRSpatialComponentDatas to discover for this anchor capability.

If next_snapshot_create is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.discover_spatial_entities().

If next_snapshot_query is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.query_snapshot().

user_callback, when non-null, is called with two parameters usually twice. The first parameter is the RID of the discovery snapshot and the second parameter is a boolean where false indicates the discovery snapshot is about to be processed, and true indicates the discovery snapshot has been processed and component_data has valid data. The second call is skipped if an error was encountered.

The returned OpenXRFutureResult is identical to the return from OpenXRSpatialEntityExtension.discover_spatial_entities().

---

OpenXRFutureResult unpersist_anchor(anchor_tracker: OpenXRAnchorTracker, persistence_context: RID = RID(), user_callback: Callable = Callable()) 

Removes the persistent data from this anchor. The runtime will not recreate the anchor when your application restarts. If persistence_context is not specified the default will be used, this requires ProjectSettings.xr/openxr/extensions/spatial_entity/enabled to be set.

Note: This is an asynchronous method and returns an OpenXRFutureResult object with which to track the status, discarding this object will not cancel the creation process. On success user_callback will be called if specified. The result value for this function is a boolean which will be set to true on successful completion.
# OpenXRSpatialCapabilityConfigurationAnchor

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialCapabilityConfigurationBaseHeader < RefCounted < Object

Configuration header for spatial anchors.

## Description

Configuration header for spatial anchors. Pass this to OpenXRSpatialEntityExtension.create_spatial_context() to create a spatial context with spatial anchor capabilities.

## Methods

PackedInt64Array | get_enabled_components() const

---

## Method Descriptions

PackedInt64Array get_enabled_components() const 

Returns the components enabled by this configuration.

Note: Only valid after this configuration was used to create a spatial context.
# OpenXRSpatialCapabilityConfigurationAprilTag

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialCapabilityConfigurationBaseHeader < RefCounted < Object

Configuration header for April tag markers.

## Description

Configuration header for April tag markers. Pass this to OpenXRSpatialEntityExtension.create_spatial_context() to create a spatial context that can detect April tags.

## Properties

AprilTagDict | april_dict | 4

## Methods

PackedInt64Array | get_enabled_components() const

---

## Enumerations

enum AprilTagDict
AprilTagDict APRIL_TAG_DICT_16H5 = 1

4 by 4 bits, minimum Hamming distance between any two codes = 5, 30 codes.

AprilTagDict APRIL_TAG_DICT_25H9 = 2

5 by 5 bits, minimum Hamming distance between any two codes = 9, 35 codes.

AprilTagDict APRIL_TAG_DICT_36H10 = 3

6 by 6 bits, minimum Hamming distance between any two codes = 10, 2320 codes.

AprilTagDict APRIL_TAG_DICT_36H11 = 4

6 by 6 bits, minimum Hamming distance between any two codes = 11, 587 codes.

---

## Property Descriptions

AprilTagDict april_dict = 4 

- void set_april_dict(value: AprilTagDict)
- AprilTagDict get_april_dict()

Dictionary to use to decode April tags.

Note: Must be set before using this configuration to create a spatial context.

---

## Method Descriptions

PackedInt64Array get_enabled_components() const 

Returns the components enabled by this configuration.

Note: Only valid after this configuration was used to create a spatial context.
# OpenXRSpatialCapabilityConfigurationAruco

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialCapabilityConfigurationBaseHeader < RefCounted < Object

Configuration header for Aruco markers.

## Description

Configuration header for Aruco markers. Pass this to OpenXRSpatialEntityExtension.create_spatial_context() to create a spatial context that can detect Aruco markers.

## Properties

ArucoDict | aruco_dict | 16

## Methods

PackedInt64Array | get_enabled_components() const

---

## Enumerations

enum ArucoDict
ArucoDict ARUCO_DICT_4X4_50 = 1

4 by 4 pixel Aruco marker dictionary with 50 IDs.

ArucoDict ARUCO_DICT_4X4_100 = 2

4 by 4 pixel Aruco marker dictionary with 100 IDs.

ArucoDict ARUCO_DICT_4X4_250 = 3

4 by 4 pixel Aruco marker dictionary with 250 IDs.

ArucoDict ARUCO_DICT_4X4_1000 = 4

4 by 4 pixel Aruco marker dictionary with 1000 IDs.

ArucoDict ARUCO_DICT_5X5_50 = 5

5 by 5 pixel Aruco marker dictionary with 50 IDs.

ArucoDict ARUCO_DICT_5X5_100 = 6

5 by 5 pixel Aruco marker dictionary with 100 IDs.

ArucoDict ARUCO_DICT_5X5_250 = 7

5 by 5 pixel Aruco marker dictionary with 250 IDs.

ArucoDict ARUCO_DICT_5X5_1000 = 8

5 by 5 pixel Aruco marker dictionary with 1000 IDs.

ArucoDict ARUCO_DICT_6X6_50 = 9

6 by 6 pixel Aruco marker dictionary with 50 IDs.

ArucoDict ARUCO_DICT_6X6_100 = 10

6 by 6 pixel Aruco marker dictionary with 100 IDs.

ArucoDict ARUCO_DICT_6X6_250 = 11

6 by 6 pixel Aruco marker dictionary with 250 IDs.

ArucoDict ARUCO_DICT_6X6_1000 = 12

6 by 6 pixel Aruco marker dictionary with 1000 IDs.

ArucoDict ARUCO_DICT_7X7_50 = 13

7 by 7 pixel Aruco marker dictionary with 50 IDs.

ArucoDict ARUCO_DICT_7X7_100 = 14

7 by 7 pixel Aruco marker dictionary with 100 IDs.

ArucoDict ARUCO_DICT_7X7_250 = 15

7 by 7 pixel Aruco marker dictionary with 250 IDs.

ArucoDict ARUCO_DICT_7X7_1000 = 16

7 by 7 pixel Aruco marker dictionary with 1000 IDs.

---

## Property Descriptions

ArucoDict aruco_dict = 16 

- void set_aruco_dict(value: ArucoDict)
- ArucoDict get_aruco_dict()

Dictionary to use to decode Aruco markers.

Note: Must be set before using this configuration to create a spatial context.

---

## Method Descriptions

PackedInt64Array get_enabled_components() const 

Returns the components enabled by this configuration.

Note: Only valid after this configuration was used to create a spatial context.
# OpenXRSpatialCapabilityConfigurationBaseHeader

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Inherited By: OpenXRSpatialCapabilityConfigurationAnchor, OpenXRSpatialCapabilityConfigurationAprilTag, OpenXRSpatialCapabilityConfigurationAruco, OpenXRSpatialCapabilityConfigurationMicroQrCode, OpenXRSpatialCapabilityConfigurationPlaneTracking, OpenXRSpatialCapabilityConfigurationQrCode

Wrapper base class for OpenXR Spatial Capability Configuration headers.

## Description

Wrapper base class for OpenXR Spatial Capability Configuration headers. This class needs to be implemented for each capability configuration structure usable within OpenXR's spatial entities system.

## Methods

int | _get_configuration() virtual
bool | _has_valid_configuration() virtual const
int | get_configuration()
bool | has_valid_configuration() const

---

## Method Descriptions

int _get_configuration() virtual 

Return a pointer (encoded as an int64_t) to a struct holding the spatial capability configuration data. The memory for this struct should remain accessible as long as this object remains instantiated.

---

bool _has_valid_configuration() virtual const 

Return true if this object contains a valid configuration that can be retrieved when calling _get_configuration().

---

int get_configuration() 

Gets a pointer to the XrSpatialCapabilityConfigurationBaseHeaderEXT struct.

Note: This method is intended to be used from GDExtensions.

---

bool has_valid_configuration() const 

Returns true if this object contains a valid configuration that can be used when calling OpenXRSpatialEntityExtension.create_spatial_context().
# OpenXRSpatialCapabilityConfigurationMicroQrCode

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialCapabilityConfigurationBaseHeader < RefCounted < Object

Configuration header for QR code markers.

## Description

Configuration header for QR code markers. Pass this to OpenXRSpatialEntityExtension.create_spatial_context() to create a spatial context that can detect QR code markers.

## Methods

PackedInt64Array | get_enabled_components() const

---

## Method Descriptions

PackedInt64Array get_enabled_components() const 

Returns the components enabled by this configuration.

Note: Only valid after this configuration was used to create a spatial context.
# OpenXRSpatialCapabilityConfigurationPlaneTracking

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialCapabilityConfigurationBaseHeader < RefCounted < Object

Configuration header for plane tracking.

## Description

Configuration header for plane tracking. Pass this to OpenXRSpatialEntityExtension.create_spatial_context() to create a spatial context with plane tracking capabilities.

## Methods

PackedInt64Array | get_enabled_components() const
bool | supports_labels()
bool | supports_mesh_2d()
bool | supports_polygons()

---

## Method Descriptions

PackedInt64Array get_enabled_components() const 

Returns the components enabled by this configuration.

Note: Only valid after this configuration was used to create a spatial context.

---

bool supports_labels() 

Returns true if we support the plane semantic label component (only valid after the OpenXR session has started). You can query these using the OpenXRSpatialComponentPlaneSemanticLabelList data object.

---

bool supports_mesh_2d() 

Returns true if we support the mesh 2D component (only valid after the OpenXR session has started). You can query these using the OpenXRSpatialComponentMesh2DList data object.

---

bool supports_polygons() 

Returns true if we support the polygon 2D component (only valid after the OpenXR session has started). You can query these using the OpenXRSpatialComponentPolygon2DList data object.
# OpenXRSpatialCapabilityConfigurationQrCode

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialCapabilityConfigurationBaseHeader < RefCounted < Object

Configuration header for micro QR code markers.

## Description

Configuration header for micro QR code markers. Pass this to OpenXRSpatialEntityExtension.create_spatial_context() to create a spatial context that can detect micro QR code markers.

## Methods

PackedInt64Array | get_enabled_components() const

---

## Method Descriptions

PackedInt64Array get_enabled_components() const 

Returns the components enabled by this configuration.

Note: Only valid after this configuration was used to create a spatial context.
# OpenXRSpatialComponentAnchorList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries anchor result data.

## Description

Object for storing the queries anchor result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

Transform3D | get_entity_pose(index: int) const

---

## Method Descriptions

Transform3D get_entity_pose(index: int) const 

Returns the transform for the entity at this index.
# OpenXRSpatialComponentBounded2DList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries bounded2d result data.

## Description

Object for storing the queries 2D bounding rectangle result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

Transform3D | get_center_pose(index: int) const
Vector2 | get_size(index: int) const

---

## Method Descriptions

Transform3D get_center_pose(index: int) const 

Returns the center of our bounding rectangle for the entity at this index.

---

Vector2 get_size(index: int) const 

Returns the size of our bounding rectangle for the entity at this index.
# OpenXRSpatialComponentBounded3DList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries bounded3d result data.

## Description

Object for storing the queries 3d bounding box result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

Transform3D | get_center_pose(index: int) const
Vector3 | get_size(index: int) const

---

## Method Descriptions

Transform3D get_center_pose(index: int) const 

Returns the center of our bounding box for the entity at this index.

---

Vector3 get_size(index: int) const 

Returns the size of our bounding box for the entity at this index.
# OpenXRSpatialComponentData

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Inherited By: OpenXRSpatialComponentAnchorList, OpenXRSpatialComponentBounded2DList, OpenXRSpatialComponentBounded3DList, OpenXRSpatialComponentMarkerList, OpenXRSpatialComponentMesh2DList, OpenXRSpatialComponentMesh3DList, OpenXRSpatialComponentParentList, OpenXRSpatialComponentPersistenceList, OpenXRSpatialComponentPlaneAlignmentList, OpenXRSpatialComponentPlaneSemanticLabelList, OpenXRSpatialComponentPolygon2DList, OpenXRSpatialQueryResultData

Object for storing OpenXR spatial entity component data.

## Description

Object for storing OpenXR spatial entity component data.

## Methods

int | _get_component_type() virtual const
int | _get_structure_data(next: int) virtual
void | _set_capacity(capacity: int) virtual
int | get_component_type() const
void | set_capacity(capacity: int)

---

## Method Descriptions

int _get_component_type() virtual const 

Return the component type for the component we store data for.

---

int _get_structure_data(next: int) virtual 

Return a pointer to the structure data that will be submitted along with the snapshot query. This pointer must remain valid as long as this object is instantiated.

---

void _set_capacity(capacity: int) virtual 

Sets the expected capacity as provided by the spatial entities query system. Buffers should be initialized with the correct storage.

---

int get_component_type() const 

Gets this OpenXRSpatialComponentData's XrSpatialComponentTypeEXT.

---

void set_capacity(capacity: int) 

Sets the expected capacity as provided by the spatial entities query system. Buffers should be initialized with the correct storage.
# OpenXRSpatialComponentMarkerList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries marker result data.

## Description

Object for storing the queries marker result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

Variant | get_marker_data(snapshot: RID, index: int) const
int | get_marker_id(index: int) const
MarkerType | get_marker_type(index: int) const

---

## Enumerations

enum MarkerType
MarkerType MARKER_TYPE_UNKNOWN = 0

Unknown or unset marker type.

MarkerType MARKER_TYPE_QRCODE = 1

Marker based on a QR code.

MarkerType MARKER_TYPE_MICRO_QRCODE = 2

Marker based on a micro QR code.

MarkerType MARKER_TYPE_ARUCO = 3

Marker based on an Aruco code.

MarkerType MARKER_TYPE_APRIL_TAG = 4

Marker based on an April Tag.

MarkerType MARKER_TYPE_MAX = 5

Maximum value for this enum.

---

## Method Descriptions

Variant get_marker_data(snapshot: RID, index: int) const 

Returns either a String or a PackedByteArray buffer with data for the marker at this index. Only applicable for QR code markers.

---

int get_marker_id(index: int) const 

Returns the marker ID for the marker at this index. Only applicable for Aruco or April Tag markers.

---

MarkerType get_marker_type(index: int) const 

Returns the marker type for the marker at this index.
# OpenXRSpatialComponentMesh2DList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries mesh2d result data.

## Description

Object for storing the queries 2D mesh result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

PackedInt32Array | get_indices(snapshot: RID, index: int) const
Transform3D | get_transform(index: int) const
PackedVector2Array | get_vertices(snapshot: RID, index: int) const

---

## Method Descriptions

PackedInt32Array get_indices(snapshot: RID, index: int) const 

Returns the mesh indices for the entity at this index.

---

Transform3D get_transform(index: int) const 

Returns the transform for positioning our mesh for the entity at this index.

---

PackedVector2Array get_vertices(snapshot: RID, index: int) const 

Returns the mesh vertices for the entity at this index.
# OpenXRSpatialComponentMesh3DList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries mesh3d result data.

## Description

Object for storing the queries 3d mesh result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

Mesh | get_mesh(index: int) const
Transform3D | get_transform(index: int) const

---

## Method Descriptions

Mesh get_mesh(index: int) const 

Returns the mesh for the entity at this index.

---

Transform3D get_transform(index: int) const 

Returns the transform for positioning our mesh for the entity at this index.
# OpenXRSpatialComponentParentList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries parent result data.

## Description

Object for storing the queries parent result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

RID | get_parent(index: int) const

---

## Method Descriptions

RID get_parent(index: int) const 

Returns the RID for the parent entity at this index.
# OpenXRSpatialComponentPersistenceList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the query persistence result data.

## Description

Object for storing the query persistence result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

int | get_persistent_state(index: int) const
String | get_persistent_uuid(index: int) const

---

## Method Descriptions

int get_persistent_state(index: int) const 

Returns the persistent state (XrSpatialPersistenceStateEXT) for the entity at this index.

---

String get_persistent_uuid(index: int) const 

Returns the persistent uuid for the entity at this index.
# OpenXRSpatialComponentPlaneAlignmentList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries plane alignment result data.

## Description

Object for storing the queries plane alignment result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

PlaneAlignment | get_plane_alignment(index: int) const

---

## Enumerations

enum PlaneAlignment
PlaneAlignment PLANE_ALIGNMENT_HORIZONTAL_UPWARD = 0

Plane is facing upward.

PlaneAlignment PLANE_ALIGNMENT_HORIZONTAL_DOWNWARD = 1

Plane is facing downwards.

PlaneAlignment PLANE_ALIGNMENT_VERTICAL = 2

Plane is vertically aligned.

PlaneAlignment PLANE_ALIGNMENT_ARBITRARY = 3

Plane has an arbitrary alignment.

---

## Method Descriptions

PlaneAlignment get_plane_alignment(index: int) const 

Returns the plane alignment for the parent entity at this index.
# OpenXRSpatialComponentPlaneSemanticLabelList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries plane semantic label result data.

## Description

Object for storing the queries plane semantic label result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

PlaneSemanticLabel | get_plane_semantic_label(index: int) const

---

## Enumerations

enum PlaneSemanticLabel
PlaneSemanticLabel PLANE_SEMANTIC_LABEL_UNCATEGORIZED = 1

Uncategorized plane.

PlaneSemanticLabel PLANE_SEMANTIC_LABEL_FLOOR = 2

Plane represents a floor.

PlaneSemanticLabel PLANE_SEMANTIC_LABEL_WALL = 3

Plane represents a wall.

PlaneSemanticLabel PLANE_SEMANTIC_LABEL_CEILING = 4

Plane represents a ceiling.

PlaneSemanticLabel PLANE_SEMANTIC_LABEL_TABLE = 5

Plane represents the surface of a table.

---

## Method Descriptions

PlaneSemanticLabel get_plane_semantic_label(index: int) const 

Returns the plane semantic label for the parent entity at this index.
# OpenXRSpatialComponentPolygon2DList

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the queries polygon2d result data.

## Description

Object for storing the queries 2D polygon result data when calling OpenXRSpatialEntityExtension.query_snapshot().

## Methods

Transform3D | get_transform(index: int) const
PackedVector2Array | get_vertices(snapshot: RID, index: int) const

---

## Method Descriptions

Transform3D get_transform(index: int) const 

Returns the transform for positioning our polygon for the entity at this index.

---

PackedVector2Array get_vertices(snapshot: RID, index: int) const 

Returns the polygon vertices for the entity at this index.
# OpenXRSpatialContextPersistenceConfig

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRStructureBase < RefCounted < Object

Configuration header for spatial persistence.

## Description

Configuration header for spatial persistence. Pass this to OpenXRSpatialEntityExtension.create_spatial_context() as the next parameter to create a spatial context with spatial persistence capabilities.

## Methods

void | add_persistence_context(persistence_context: RID)
Array | get_persistence_contexts() const
void | remove_persistence_context(persistence_context: RID)

---

## Method Descriptions

void add_persistence_context(persistence_context: RID) 

Adds a persistence context to this configuration. You must add at least one persistence context to create a valid configuration. You can create a persistence context by calling OpenXRSpatialAnchorCapability.create_persistence_context().

---

Array get_persistence_contexts() const 

Gets the persistence context(s) (as RIDs) received by add_persistence_context().

---

void remove_persistence_context(persistence_context: RID) 

Removes a persistence context.
# OpenXRSpatialEntityExtension

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRExtensionWrapper < Object

OpenXR extension that handles spatial entities.

## Description

OpenXR extension that handles spatial entities and, when enabled, allows querying those spatial entities. This extension will also automatically manage XRTracker objects for static entities.

## Methods

RID | add_spatial_entity(spatial_context: RID, entity_id: int, entity: int)
OpenXRFutureResult | create_spatial_context(capability_configurations: Array[OpenXRSpatialCapabilityConfigurationBaseHeader], next: OpenXRStructureBase = null, user_callback: Callable = Callable())
OpenXRFutureResult | discover_spatial_entities(spatial_context: RID, component_types: PackedInt64Array, next: OpenXRStructureBase = null, user_callback: Callable = Callable())
OpenXRFutureResult | discover_spatial_entities_with_component_data(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next: OpenXRStructureBase = null, user_callback: Callable = Callable())
RID | find_spatial_entity(entity_id: int)
void | free_spatial_context(spatial_context: RID)
void | free_spatial_entity(entity: RID)
void | free_spatial_snapshot(spatial_snapshot: RID)
PackedFloat32Array | get_float_buffer(spatial_snapshot: RID, buffer_id: int) const
int | get_spatial_context_handle(spatial_context: RID) const
bool | get_spatial_context_ready(spatial_context: RID) const
RID | get_spatial_entity_context(entity: RID) const
int | get_spatial_entity_id(entity: RID) const
RID | get_spatial_snapshot_context(spatial_snapshot: RID) const
int | get_spatial_snapshot_handle(spatial_snapshot: RID) const
String | get_string(spatial_snapshot: RID, buffer_id: int) const
PackedByteArray | get_uint8_buffer(spatial_snapshot: RID, buffer_id: int) const
PackedInt32Array | get_uint16_buffer(spatial_snapshot: RID, buffer_id: int) const
PackedInt32Array | get_uint32_buffer(spatial_snapshot: RID, buffer_id: int) const
PackedVector2Array | get_vector2_buffer(spatial_snapshot: RID, buffer_id: int) const
PackedVector3Array | get_vector3_buffer(spatial_snapshot: RID, buffer_id: int) const
RID | make_spatial_entity(spatial_context: RID, entity_id: int)
bool | query_snapshot(spatial_snapshot: RID, component_data: Array[OpenXRSpatialComponentData], next: OpenXRStructureBase = null)
bool | supports_capability(capability: Capability)
bool | supports_component_type(capability: Capability, component_type: ComponentType)
RID | update_spatial_entities(spatial_context: RID, entities: Array[RID], component_types: PackedInt64Array, next: OpenXRStructureBase = null)

---

## Signals

spatial_discovery_recommended(spatial_context: RID) 

Emitted when OpenXR recommends running a discovery query because entities managed by this spatial context have (likely) changed.

---

## Enumerations

enum Capability
Capability CAPABILITY_PLANE_TRACKING = 1000741000

Plane tracking capability.

Capability CAPABILITY_MARKER_TRACKING_QR_CODE = 1000743000

QR code based marker tracking capability.

Capability CAPABILITY_MARKER_TRACKING_MICRO_QR_CODE = 1000743001

Micro QR code based marker tracking capability.

Capability CAPABILITY_MARKER_TRACKING_ARUCO_MARKER = 1000743002

Aruco marker based marker tracking capability.

Capability CAPABILITY_MARKER_TRACKING_APRIL_TAG = 1000743003

April tag based marker tracking capability.

Capability CAPABILITY_ANCHOR = 1000762000

Anchor capability.

---

enum ComponentType
ComponentType COMPONENT_TYPE_BOUNDED_2D = 1

Component that provides the 2D bounds for a spatial entity. The corresponding list structure is XrSpatialComponentBounded2DListEXT; the corresponding data structure is XrSpatialBounded2DDataEXT.

ComponentType COMPONENT_TYPE_BOUNDED_3D = 2

Component that provides the 3D bounds for a spatial entity. The corresponding list structure is XrSpatialComponentBounded3DListEXT; the corresponding data structure is XrBoxf.

ComponentType COMPONENT_TYPE_PARENT = 3

Component that provides the XrSpatialEntityIdEXT of the parent for a spatial entity. The corresponding list structure is XrSpatialComponentParentListEXT; the corresponding data structure is XrSpatialEntityIdEXT.

ComponentType COMPONENT_TYPE_MESH_3D = 4

Component that provides a 3D mesh for a spatial entity. The corresponding list structure is XrSpatialComponentMesh3DListEXT; the corresponding data structure is XrSpatialMeshDataEXT.

ComponentType COMPONENT_TYPE_PLANE_ALIGNMENT = 1000741000

Component that provides the plane alignment enum for a spatial entity. The corresponding list structure is XrSpatialComponentPlaneAlignmentListEXT; the corresponding data structure is XrSpatialPlaneAlignmentEXT (Added by the XR_EXT_spatial_plane_tracking extension).

ComponentType COMPONENT_TYPE_MESH_2D = 1000741001

Component that provides a 2D mesh for a spatial entity. The corresponding list structure is XrSpatialComponentMesh2DListEXT; the corresponding data structure is XrSpatialMeshDataEXT (Added by the XR_EXT_spatial_plane_tracking extension).

ComponentType COMPONENT_TYPE_POLYGON_2D = 1000741002

Component that provides a 2D boundary polygon for a spatial entity. The corresponding list structure is XrSpatialComponentPolygon2DListEXT; the corresponding data structure is XrSpatialPolygon2DDataEXT (Added by the XR_EXT_spatial_plane_tracking extension).

ComponentType COMPONENT_TYPE_PLANE_SEMANTIC_LABEL = 1000741003

Component that provides a semantic label for a plane. The corresponding list structure is XrSpatialComponentPlaneSemanticLabelListEXT; the corresponding data structure is XrSpatialPlaneSemanticLabelEXT (Added by the XR_EXT_spatial_plane_tracking extension).

ComponentType COMPONENT_TYPE_MARKER = 1000743000

A component describing the marker type, ID and location. The corresponding list structure is XrSpatialComponentMarkerListEXT; the corresponding data structure is XrSpatialMarkerDataEXT (Added by the XR_EXT_spatial_marker_tracking extension).

ComponentType COMPONENT_TYPE_ANCHOR = 1000762000

Component that provides the location for an anchor. The corresponding list structure is XrSpatialComponentAnchorListEXT; the corresponding data structure is XrPosef (Added by the XR_EXT_spatial_anchor extension).

ComponentType COMPONENT_TYPE_PERSISTENCE = 1000763000

Component that provides the persisted UUID for a spatial entity. The corresponding list structure is XrSpatialComponentPersistenceListEXT; the corresponding data structure is [code]XrSpatialPersistenceDataEXT (Added by the XR_EXT_spatial_persistence extension).

---

## Method Descriptions

RID add_spatial_entity(spatial_context: RID, entity_id: int, entity: int) 

Registers an entity that was created directly on the OpenXR runtime.

---

OpenXRFutureResult create_spatial_context(capability_configurations: Array[OpenXRSpatialCapabilityConfigurationBaseHeader], next: OpenXRStructureBase = null, user_callback: Callable = Callable()) 

Creates a new spatial context that handles entities for the provided capability configurations. capability_configurations is an array of OpenXRSpatialCapabilityConfigurationBaseHeader with the needed capability configuration data.

next is an optional parameter that can contain additional information for creating our spatial context.

Note: This is an asynchronous method and returns an OpenXRFutureResult object with which to track the status, discarding this object will not cancel the creation process. On success user_callback will be called if specified. The result data for this function is the RID for our spatial context.

---

OpenXRFutureResult discover_spatial_entities(spatial_context: RID, component_types: PackedInt64Array, next: OpenXRStructureBase = null, user_callback: Callable = Callable()) 

Starts a new discovery query, this will gather all objects tracked by the spatial_context that have at least one of the component types specified in component_types.

next is an optional parameter that can contain additional information for executing the discovery query.

Note: This is an asynchronous method and returns an OpenXRFutureResult object with which to track the status, discarding this object will not cancel the discovery process. On success user_callback will be called if specified. The result data for this function is the RID for our snapshot.

---

OpenXRFutureResult discover_spatial_entities_with_component_data(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next: OpenXRStructureBase = null, user_callback: Callable = Callable()) 

Convenience method when the caller only has an Array of OpenXRSpatialComponentData and needs to discover spatial entities.

---

RID find_spatial_entity(entity_id: int) 

Returns the RID for the specified spatial entity ID.

---

void free_spatial_context(spatial_context: RID) 

Frees a spatial context previously created when calling create_spatial_context(). If the spatial context creation is still ongoing, the asynchronous process is cancelled.

---

void free_spatial_entity(entity: RID) 

Frees an entity previously created when calling add_spatial_entity() or make_spatial_entity().

---

void free_spatial_snapshot(spatial_snapshot: RID) 

Frees a spatial snapshot previously created when calling discover_spatial_entities(). If the spatial snapshot creation is still ongoing, the asynchronous process is cancelled.

---

PackedFloat32Array get_float_buffer(spatial_snapshot: RID, buffer_id: int) const 

Returns a buffer with floats from a buffer that was retrieved when taking a snapshot.

---

int get_spatial_context_handle(spatial_context: RID) const 

Returns the OpenXR spatial context handle for this snapshot.

Note: This method is intended to be used from GDExtensions that implement spatial entity capability handlers.

---

bool get_spatial_context_ready(spatial_context: RID) const 

Returns true if the spatial context finished its creation and is ready to be used.

---

RID get_spatial_entity_context(entity: RID) const 

Returns the spatial context for this entity.

---

int get_spatial_entity_id(entity: RID) const 

Returns the internal XrSpatialEntityIdEXT associated with the entity.

---

RID get_spatial_snapshot_context(spatial_snapshot: RID) const 

Returns the spatial context related to this spatial snapshot.

---

int get_spatial_snapshot_handle(spatial_snapshot: RID) const 

Returns the OpenXR spatial snapshot handle for this snapshot.

Note: This method is intended to be used from GDExtensions that implement spatial entity capability handlers.

---

String get_string(spatial_snapshot: RID, buffer_id: int) const 

Returns a string from a buffer that was retrieved when taking a snapshot.

---

PackedByteArray get_uint8_buffer(spatial_snapshot: RID, buffer_id: int) const 

Returns a buffer with 8 bit ints from a buffer that was retrieved when taking a snapshot.

---

PackedInt32Array get_uint16_buffer(spatial_snapshot: RID, buffer_id: int) const 

Returns a buffer with 16 bit ints from a buffer that was retrieved when taking a snapshot.

---

PackedInt32Array get_uint32_buffer(spatial_snapshot: RID, buffer_id: int) const 

Returns a buffer with 32 bit ints from a buffer that was retrieved when taking a snapshot.

---

PackedVector2Array get_vector2_buffer(spatial_snapshot: RID, buffer_id: int) const 

Returns a buffer with Vector2 entries from a buffer that was retrieved when taking a snapshot.

---

PackedVector3Array get_vector3_buffer(spatial_snapshot: RID, buffer_id: int) const 

Returns a buffer with Vector3 entries from a buffer that was retrieved when taking a snapshot.

---

RID make_spatial_entity(spatial_context: RID, entity_id: int) 

Creates a new entity for this entity_id. The spatial_context should match the context that discovered the entity.

---

bool query_snapshot(spatial_snapshot: RID, component_data: Array[OpenXRSpatialComponentData], next: OpenXRStructureBase = null) 

Queries the snapshot data. This will find all entities in the snapshot that contain all requested components in component_data. The objects held within component_data will then be populated with the queried data. component_data must always have an object of OpenXRSpatialQueryResultData as the first entry.

next is an optional parameter that can contain additional information passed when setting our query conditions.

---

bool supports_capability(capability: Capability) 

Returns true if this spatial entity capability is supported by the hardware used.

---

bool supports_component_type(capability: Capability, component_type: ComponentType) 

Returns true if this capability supports the component_type.

---

RID update_spatial_entities(spatial_context: RID, entities: Array[RID], component_types: PackedInt64Array, next: OpenXRStructureBase = null) 

Performs a snapshot for a limited number of entities. This is NOT an asynchronous method and will return the snapshot immediately.
# OpenXRSpatialEntityTracker

Experimental: This class may be changed or removed in future versions.

Inherits: XRPositionalTracker < XRTracker < RefCounted < Object

Inherited By: OpenXRAnchorTracker, OpenXRMarkerTracker, OpenXRPlaneTracker

Base class for Positional trackers managed by OpenXR's spatial entity extensions.

## Description

These are trackers created and managed by OpenXR's spatial entity extensions that give access to specific data related to OpenXR's spatial entities. They will always be of type TRACKER_ANCHOR.

## Properties

RID | entity | RID()
EntityTrackingState | spatial_tracking_state | 2
TrackerType | type | 8 (overrides XRTracker)

## Methods

void | add_next(next: OpenXRStructureBase)
OpenXRStructureBase | get_next() const
RID | get_spatial_context() const
void | remove_next(next: OpenXRStructureBase)
void | set_spatial_context(spatial_context: RID)

---

## Signals

next_changed() 

Emitted when the next-chain changes, from either add_next() or remove_next().

---

spatial_tracking_state_changed(spatial_tracking_state: int) 

There is currently no description for this signal. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Enumerations

enum EntityTrackingState
EntityTrackingState ENTITY_TRACKING_STATE_STOPPED = 1

This anchor has stopped tracking.

EntityTrackingState ENTITY_TRACKING_STATE_PAUSED = 2

Tracking is currently paused.

EntityTrackingState ENTITY_TRACKING_STATE_TRACKING = 3

This anchor is currently being tracked.

---

## Property Descriptions

RID entity = RID() 

- void set_entity(value: RID)
- RID get_entity()

The spatial entity associated with this tracker.

---

EntityTrackingState spatial_tracking_state = 2 

- void set_spatial_tracking_state(value: EntityTrackingState)
- EntityTrackingState get_spatial_tracking_state()

The spatial tracking state for this tracker.

---

## Method Descriptions

void add_next(next: OpenXRStructureBase) 

Adds a new OpenXRStructureBase to the next-chain.

get_next() will return this next until either add_next() is called again or it's removed in remove_next().

---

OpenXRStructureBase get_next() const 

Gets the head OpenXRStructureBase in the next-chain.

See also add_next() and remove_next().

---

RID get_spatial_context() const 

Gets the spatial context used to create this OpenXRSpatialEntityTracker.

---

void remove_next(next: OpenXRStructureBase) 

Removes a next object previously added in add_next() from the next-chain.

---

void set_spatial_context(spatial_context: RID) 

Sets the spatial context used to create this tracker.
# OpenXRSpatialMarkerTrackingCapability

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRExtensionWrapper < Object

Implementation for handling spatial entity marker tracking logic.

## Description

This class handles the OpenXR marker tracking spatial entity extension.

## Methods

void | do_entity_update(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null)
bool | is_april_tag_supported()
bool | is_aruco_supported()
bool | is_micro_qrcode_supported()
bool | is_qrcode_supported()
OpenXRFutureResult | start_entity_discovery(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null, user_callback: Callable = Callable())

---

## Method Descriptions

void do_entity_update(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null) 

Calls OpenXRSpatialEntityExtension.update_spatial_entities() and OpenXRSpatialEntityExtension.query_snapshot() with the marker entities associated with spatial_context.

component_data are the OpenXRSpatialComponentDatas to update for this marker capability.

If next_snapshot_create is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.update_spatial_entities().

If next_snapshot_query is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.query_snapshot().

---

bool is_april_tag_supported() 

Returns true if April tag marker tracking is supported by the current device.

---

bool is_aruco_supported() 

Returns true if Aruco marker tracking is supported by the current device.

---

bool is_micro_qrcode_supported() 

Returns true if micro QR code marker tracking is supported by the current device.

---

bool is_qrcode_supported() 

Returns true if QR code marker tracking is supported by the current device.

---

OpenXRFutureResult start_entity_discovery(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null, user_callback: Callable = Callable()) 

Calls OpenXRSpatialEntityExtension.discover_spatial_entities() and OpenXRSpatialEntityExtension.query_snapshot() with the marker entities associated with spatial_context.

component_data are the OpenXRSpatialComponentDatas to discover for this marker capability.

If next_snapshot_create is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.discover_spatial_entities().

If next_snapshot_query is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.query_snapshot().

user_callback, when non-null, is called with two parameters usually twice. The first parameter is the RID of the discovery snapshot and the second parameter is a boolean where false indicates the discovery snapshot is about to be processed, and true indicates the discovery snapshot has been processed and component_data has valid data. The second call is skipped if an error was encountered.

The returned OpenXRFutureResult is identical to the return from OpenXRSpatialEntityExtension.discover_spatial_entities().
# OpenXRSpatialPlaneTrackingCapability

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRExtensionWrapper < Object

Implementation for handling spatial entity plane tracking logic.

## Description

This class handles the OpenXR plane tracking spatial entity extension.

## Methods

bool | is_supported()
OpenXRFutureResult | start_entity_discovery(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null, user_callback: Callable = Callable())

---

## Method Descriptions

bool is_supported() 

Returns true if plane tracking is supported by the current device.

---

OpenXRFutureResult start_entity_discovery(spatial_context: RID, component_data: Array[OpenXRSpatialComponentData], next_snapshot_create: OpenXRStructureBase = null, next_snapshot_query: OpenXRStructureBase = null, user_callback: Callable = Callable()) 

Calls OpenXRSpatialEntityExtension.discover_spatial_entities() and OpenXRSpatialEntityExtension.query_snapshot() with the plane entities associated with spatial_context.

component_data are the OpenXRSpatialComponentDatas to discover for this plane capability.

If next_snapshot_create is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.discover_spatial_entities().

If next_snapshot_query is non-null, then pass this to the next parameter in OpenXRSpatialEntityExtension.query_snapshot().

user_callback, when non-null, is called with two parameters usually twice. The first parameter is the RID of the discovery snapshot and the second parameter is a boolean where false indicates the discovery snapshot is about to be processed, and true indicates the discovery snapshot has been processed and component_data has valid data. The second call is skipped if an error was encountered.

The returned OpenXRFutureResult is identical to the return from OpenXRSpatialEntityExtension.discover_spatial_entities().
# OpenXRSpatialQueryResultData

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialComponentData < RefCounted < Object

Object for storing the main query result data.

## Description

Object for storing the main query result data when calling OpenXRSpatialEntityExtension.query_snapshot(). This must always be the first component requested.

## Methods

int | get_capacity() const
int | get_entity_id(index: int) const
EntityTrackingState | get_entity_state(index: int) const

---

## Method Descriptions

int get_capacity() const 

Returns the number of entities that were retrieved.

---

int get_entity_id(index: int) const 

Returns the entity id (XrSpatialEntityIdEXT) for the entity at this index.

---

EntityTrackingState get_entity_state(index: int) const 

Returns the entity state for the entity at this index.
# OpenXRStructureBase

Inherits: RefCounted < Object

Inherited By: OpenXRSpatialContextPersistenceConfig

Object for storing OpenXR structure data.

## Description

Object for storing OpenXR structure data that is passed when calling into OpenXR APIs.

## Properties

OpenXRStructureBase | next

## Methods

int | _get_header(next: int) virtual
int | get_structure_type()

---

## Property Descriptions

OpenXRStructureBase next 

- void set_next(value: OpenXRStructureBase)
- OpenXRStructureBase get_next()

Setting another structure object here chains these structures together to extend the API functionality. Consult the OpenXR documentation for which structures can be used with a given API call.

---

## Method Descriptions

int _get_header(next: int) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int get_structure_type() 

Returns the structure type (OpenXR XrStructureType) used for this structure.
# OS

Inherits: Object

Provides access to common operating system functionalities.

## Description

The OS class wraps the most common functionalities for communicating with the host operating system, such as the video driver, delays, environment variables, execution of binaries, command line, etc.

Note: In Godot 4, OS functions related to window management, clipboard, and TTS were moved to the DisplayServer singleton (and the Window class). Functions related to time were removed and are only available in the Time class.

## Tutorials

- Operating System Testing Demo [https://godotengine.org/asset-library/asset/2789]

## Properties

bool | delta_smoothing | true
bool | low_processor_usage_mode | false
int | low_processor_usage_mode_sleep_usec | 6900

## Methods

void | add_logger(logger: Logger)
void | alert(text: String, title: String = "Alert!")
void | close_midi_inputs()
void | crash(message: String)
int | create_instance(arguments: PackedStringArray)
int | create_process(path: String, arguments: PackedStringArray, open_console: bool = false)
void | delay_msec(msec: int) const
void | delay_usec(usec: int) const
int | execute(path: String, arguments: PackedStringArray, output: Array = [], read_stderr: bool = false, open_console: bool = false)
Dictionary | execute_with_pipe(path: String, arguments: PackedStringArray, blocking: bool = true)
Key | find_keycode_from_string(string: String) const
String | get_cache_dir() const
PackedStringArray | get_cmdline_args()
PackedStringArray | get_cmdline_user_args()
String | get_config_dir() const
PackedStringArray | get_connected_midi_inputs()
String | get_data_dir() const
String | get_distribution_name() const
PackedByteArray | get_entropy(size: int)
String | get_environment(variable: String) const
String | get_executable_path() const
PackedStringArray | get_granted_permissions() const
String | get_keycode_string(code: Key) const
String | get_locale() const
String | get_locale_language() const
int | get_main_thread_id() const
Dictionary | get_memory_info() const
String | get_model_name() const
String | get_name() const
int | get_process_exit_code(pid: int) const
int | get_process_id() const
int | get_processor_count() const
String | get_processor_name() const
PackedStringArray | get_restart_on_exit_arguments() const
int | get_static_memory_peak_usage() const
int | get_static_memory_usage() const
StdHandleType | get_stderr_type() const
StdHandleType | get_stdin_type() const
StdHandleType | get_stdout_type() const
String | get_system_ca_certificates()
String | get_system_dir(dir: SystemDir, shared_storage: bool = true) const
String | get_system_font_path(font_name: String, weight: int = 400, stretch: int = 100, italic: bool = false) const
PackedStringArray | get_system_font_path_for_text(font_name: String, text: String, locale: String = "", script: String = "", weight: int = 400, stretch: int = 100, italic: bool = false) const
PackedStringArray | get_system_fonts() const
String | get_temp_dir() const
int | get_thread_caller_id() const
String | get_unique_id() const
String | get_user_data_dir() const
String | get_version() const
String | get_version_alias() const
PackedStringArray | get_video_adapter_driver_info() const
bool | has_environment(variable: String) const
bool | has_feature(tag_name: String) const
bool | is_debug_build() const
bool | is_keycode_unicode(code: int) const
bool | is_process_running(pid: int) const
bool | is_restart_on_exit_set() const
bool | is_sandboxed() const
bool | is_stdout_verbose() const
bool | is_userfs_persistent() const
Error | kill(pid: int)
Error | move_to_trash(path: String) const
void | open_midi_inputs()
Error | open_with_program(program_path: String, paths: PackedStringArray)
PackedByteArray | read_buffer_from_stdin(buffer_size: int = 1024)
String | read_string_from_stdin(buffer_size: int = 1024)
void | remove_logger(logger: Logger)
bool | request_permission(name: String)
bool | request_permissions()
void | revoke_granted_permissions()
void | set_environment(variable: String, value: String) const
void | set_restart_on_exit(restart: bool, arguments: PackedStringArray = PackedStringArray())
Error | set_thread_name(name: String)
void | set_use_file_access_save_and_swap(enabled: bool)
Error | shell_open(uri: String)
Error | shell_show_in_file_manager(file_or_dir_path: String, open_folder: bool = true)
void | unset_environment(variable: String) const

---

## Enumerations

enum RenderingDriver
RenderingDriver RENDERING_DRIVER_VULKAN = 0

The Vulkan rendering driver. It requires Vulkan 1.0 support and automatically uses features from Vulkan 1.1, 1.2, and 1.3 if available.

RenderingDriver RENDERING_DRIVER_OPENGL3 = 1

The OpenGL 3 rendering driver. It uses OpenGL 3.3 Core Profile on desktop platforms, OpenGL ES 3.0 on mobile devices, and WebGL 2.0 on Web.

RenderingDriver RENDERING_DRIVER_D3D12 = 2

The Direct3D 12 rendering driver. It requires the 12_0 feature level and Shader Model 6.0 support.

RenderingDriver RENDERING_DRIVER_METAL = 3

The Metal rendering driver.

---

enum SystemDir
SystemDir SYSTEM_DIR_DESKTOP = 0

Refers to the Desktop directory path.

SystemDir SYSTEM_DIR_DCIM = 1

Refers to the DCIM (Digital Camera Images) directory path.

SystemDir SYSTEM_DIR_DOCUMENTS = 2

Refers to the Documents directory path.

SystemDir SYSTEM_DIR_DOWNLOADS = 3

Refers to the Downloads directory path.

SystemDir SYSTEM_DIR_MOVIES = 4

Refers to the Movies (or Videos) directory path.

SystemDir SYSTEM_DIR_MUSIC = 5

Refers to the Music directory path.

SystemDir SYSTEM_DIR_PICTURES = 6

Refers to the Pictures directory path.

SystemDir SYSTEM_DIR_RINGTONES = 7

Refers to the Ringtones directory path.

---

enum StdHandleType
StdHandleType STD_HANDLE_INVALID = 0

Standard I/O device is invalid. No data can be received from or sent to these standard I/O devices.

StdHandleType STD_HANDLE_CONSOLE = 1

Standard I/O device is a console. This typically occurs when Godot is run from a terminal with no redirection. This is also used for all standard I/O devices when running Godot from the editor, at least on desktop platforms.

StdHandleType STD_HANDLE_FILE = 2

Standard I/O device is a regular file. This typically occurs with redirection from a terminal, e.g. godot > stdout.txt, godot < stdin.txt or godot > stdout_stderr.txt 2>&1.

StdHandleType STD_HANDLE_PIPE = 3

Standard I/O device is a FIFO/pipe. This typically occurs with pipe usage from a terminal, e.g. echo "Hello" | godot.

StdHandleType STD_HANDLE_UNKNOWN = 4

Standard I/O device type is unknown.

---

## Property Descriptions

bool delta_smoothing = true 

- void set_delta_smoothing(value: bool)
- bool is_delta_smoothing_enabled()

If true, the engine filters the time delta measured between each frame, and attempts to compensate for random variation. This only works on systems where V-Sync is active.

Note: On start-up, this is the same as ProjectSettings.application/run/delta_smoothing.

---

bool low_processor_usage_mode = false 

- void set_low_processor_usage_mode(value: bool)
- bool is_in_low_processor_usage_mode()

If true, the engine optimizes for low processor usage by only refreshing the screen if needed. Can improve battery consumption on mobile.

Note: On start-up, this is the same as ProjectSettings.application/run/low_processor_mode.

---

int low_processor_usage_mode_sleep_usec = 6900 

- void set_low_processor_usage_mode_sleep_usec(value: int)
- int get_low_processor_usage_mode_sleep_usec()

The amount of sleeping between frames when the low-processor usage mode is enabled, in microseconds. Higher values will result in lower CPU usage. See also low_processor_usage_mode.

Note: On start-up, this is the same as ProjectSettings.application/run/low_processor_mode_sleep_usec.

---

## Method Descriptions

void add_logger(logger: Logger) 

Add a custom logger to intercept the internal message stream.

---

void alert(text: String, title: String = "Alert!") 

Displays a modal dialog box using the host platform's implementation. The engine execution is blocked until the dialog is closed.

---

void close_midi_inputs() 

Shuts down the system MIDI driver. Godot will no longer receive InputEventMIDI. See also open_midi_inputs() and get_connected_midi_inputs().

Note: This method is implemented on Linux, macOS, Windows, and Web.

---

void crash(message: String) 

Crashes the engine (or the editor if called within a @tool script). See also kill().

Note: This method should only be used for testing the system's crash handler, not for any other purpose. For general error reporting, use (in order of preference) @GDScript.assert(), @GlobalScope.push_error(), or alert().

---

int create_instance(arguments: PackedStringArray) 

Creates a new instance of Godot that runs independently. The arguments are used in the given order and separated by a space.

If the process is successfully created, this method returns the new process' ID, which you can use to monitor the process (and potentially terminate it with kill()). If the process cannot be created, this method returns -1.

See create_process() if you wish to run a different process.

Note: This method is implemented on Android, Linux, macOS and Windows.

---

int create_process(path: String, arguments: PackedStringArray, open_console: bool = false) 

Creates a new process that runs independently of Godot. It will not terminate when Godot terminates. The path specified in path must exist and be an executable file or macOS .app bundle. The path is resolved based on the current platform. The arguments are used in the given order and separated by a space.

On Windows, if open_console is true and the process is a console app, a new terminal window will be opened.

If the process is successfully created, this method returns its process ID, which you can use to monitor the process (and potentially terminate it with kill()). Otherwise, this method returns -1.

Example: Run another instance of the project:

```
var pid = OS.create_process(OS.get_executable_path(), [])
```

```
var pid = OS.CreateProcess(OS.GetExecutablePath(), []);
```

See execute() if you wish to run an external command and retrieve the results.

Note: This method is implemented on Android, Linux, macOS, and Windows.

Note: On macOS, sandboxed applications are limited to run only embedded helper executables, specified during export or system .app bundle, system .app bundles will ignore arguments.

---

void delay_msec(msec: int) const 

Delays execution of the current thread by msec milliseconds. msec must be greater than or equal to 0. Otherwise, delay_msec() does nothing and prints an error message.

Note: delay_msec() is a blocking way to delay code execution. To delay code execution in a non-blocking way, you may use SceneTree.create_timer(). Awaiting with SceneTreeTimer delays the execution of code placed below the await without affecting the rest of the project (or editor, for EditorPlugins and EditorScripts).

Note: When delay_msec() is called on the main thread, it will freeze the project and will prevent it from redrawing and registering input until the delay has passed. When using delay_msec() as part of an EditorPlugin or EditorScript, it will freeze the editor but won't freeze the project if it is currently running (since the project is an independent child process).

---

void delay_usec(usec: int) const 

Delays execution of the current thread by usec microseconds. usec must be greater than or equal to 0. Otherwise, delay_usec() does nothing and prints an error message.

Note: delay_usec() is a blocking way to delay code execution. To delay code execution in a non-blocking way, you may use SceneTree.create_timer(). Awaiting with a SceneTreeTimer delays the execution of code placed below the await without affecting the rest of the project (or editor, for EditorPlugins and EditorScripts).

Note: When delay_usec() is called on the main thread, it will freeze the project and will prevent it from redrawing and registering input until the delay has passed. When using delay_usec() as part of an EditorPlugin or EditorScript, it will freeze the editor but won't freeze the project if it is currently running (since the project is an independent child process).

---

int execute(path: String, arguments: PackedStringArray, output: Array = [], read_stderr: bool = false, open_console: bool = false) 

Executes the given process in a blocking way. The file specified in path must exist and be executable. The system path resolution will be used. The arguments are used in the given order, separated by spaces, and wrapped in quotes.

If an output array is provided, the complete shell output of the process is appended to output as a single String element. If read_stderr is true, the output to the standard error stream is also appended to the array.

On Windows, if open_console is true and the process is a console app, a new terminal window is opened.

This method returns the exit code of the command, or -1 if the process fails to execute.

Note: The main thread will be blocked until the executed command terminates. Use Thread to create a separate thread that will not block the main thread, or use create_process() to create a completely independent process.

For example, to retrieve a list of the working directory's contents:

```
var output = []
var exit_code = OS.execute("ls", ["-l", "/tmp"], output)
```

```
Godot.Collections.Array output = [];
int exitCode = OS.Execute("ls", ["-l", "/tmp"], output);
```

If you wish to access a shell built-in or execute a composite command, a platform-specific shell can be invoked. For example:

```
var output = []
OS.execute("CMD.exe", ["/C", "cd %TEMP% && dir"], output)
```

```
Godot.Collections.Array output = [];
OS.Execute("CMD.exe", ["/C", "cd %TEMP% && dir"], output);
```

Note: This method is implemented on Android, Linux, macOS, and Windows.

Note: To execute a Windows command interpreter built-in command, specify cmd.exe in path, /c as the first argument, and the desired command as the second argument.

Note: To execute a PowerShell built-in command, specify powershell.exe in path, -Command as the first argument, and the desired command as the second argument.

Note: To execute a Unix shell built-in command, specify shell executable name in path, -c as the first argument, and the desired command as the second argument.

Note: On macOS, sandboxed applications are limited to run only embedded helper executables, specified during export.

Note: On Android, system commands such as dumpsys can only be run on a rooted device.

---

Dictionary execute_with_pipe(path: String, arguments: PackedStringArray, blocking: bool = true) 

Creates a new process that runs independently of Godot with redirected IO. It will not terminate when Godot terminates. The path specified in path must exist and be an executable file or macOS .app bundle. The path is resolved based on the current platform. The arguments are used in the given order and separated by a space.

If blocking is false, created pipes work in non-blocking mode, i.e. read and write operations will return immediately. Use FileAccess.get_error() to check if the last read/write operation was successful.

If the process cannot be created, this method returns an empty Dictionary. Otherwise, this method returns a Dictionary with the following keys:

- "stdio" - FileAccess to access the process stdin and stdout pipes (read/write).
- "stderr" - FileAccess to access the process stderr pipe (read only).
- "pid" - Process ID as an int, which you can use to monitor the process (and potentially terminate it with kill()).

Note: This method is implemented on Android, Linux, macOS, and Windows.

Note: To execute a Windows command interpreter built-in command, specify cmd.exe in path, /c as the first argument, and the desired command as the second argument.

Note: To execute a PowerShell built-in command, specify powershell.exe in path, -Command as the first argument, and the desired command as the second argument.

Note: To execute a Unix shell built-in command, specify shell executable name in path, -c as the first argument, and the desired command as the second argument.

Note: On macOS, sandboxed applications are limited to run only embedded helper executables, specified during export or system .app bundle, system .app bundles will ignore arguments.

---

Key find_keycode_from_string(string: String) const 

Finds the keycode for the given string. The returned values are equivalent to the Key constants.

```
print(OS.find_keycode_from_string("C"))         # Prints 67 (KEY_C)
print(OS.find_keycode_from_string("Escape"))    # Prints 4194305 (KEY_ESCAPE)
print(OS.find_keycode_from_string("Shift+Tab")) # Prints 37748738 (KEY_MASK_SHIFT | KEY_TAB)
print(OS.find_keycode_from_string("Unknown"))   # Prints 0 (KEY_NONE)
```

```
GD.Print(OS.FindKeycodeFromString("C"));         // Prints C (Key.C)
GD.Print(OS.FindKeycodeFromString("Escape"));    // Prints Escape (Key.Escape)
GD.Print(OS.FindKeycodeFromString("Shift+Tab")); // Prints 37748738 (KeyModifierMask.MaskShift | Key.Tab)
GD.Print(OS.FindKeycodeFromString("Unknown"));   // Prints None (Key.None)
```

See also get_keycode_string().

---

String get_cache_dir() const 

Returns the global cache data directory according to the operating system's standards.

On the Linux/BSD platform, this path can be overridden by setting the XDG_CACHE_HOME environment variable before starting the project. See File paths in Godot projects in the documentation for more information. See also get_config_dir() and get_data_dir().

Not to be confused with get_user_data_dir(), which returns the project-specific user data path.

---

PackedStringArray get_cmdline_args() 

Returns the command-line arguments passed to the engine, excluding arguments processed by the engine, such as --headless and --fullscreen.

```gdscript
# Godot has been executed with the following command:
# godot --headless --verbose --scene my_scene.tscn --custom
OS.get_cmdline_args() # Returns ["--scene", "my_scene.tscn", "--custom"]
```

Command-line arguments can be written in any form, including both --key value and --key=value forms so they can be properly parsed, as long as custom command-line arguments do not conflict with engine arguments.

You can also incorporate environment variables using the get_environment() method.

You can set ProjectSettings.editor/run/main_run_args to define command-line arguments to be passed by the editor when running the project.

Example: Parse command-line arguments into a Dictionary using the --key=value form for arguments:

```
var arguments = {}
for argument in OS.get_cmdline_args():
    if argument.contains("="):
        var key_value = argument.split("=")
        arguments[key_value[0].trim_prefix("--")] = key_value[1]
    else:
        # Options without an argument will be present in the dictionary,
        # with the value set to an empty string.
        arguments[argument.trim_prefix("--")] = ""
```

```
var arguments = new Dictionary();
foreach (var argument in OS.GetCmdlineArgs())
{
    if (argument.Contains('='))
    {
        string[] keyValue = argument.Split("=");
        arguments[keyValue[0].TrimPrefix("--")] = keyValue[1];
    }
    else
    {
        // Options without an argument will be present in the dictionary,
        // with the value set to an empty string.
        arguments[argument.TrimPrefix("--")] = "";
    }
}
```

Note: Passing custom user arguments directly is not recommended, as the engine may discard or modify them. Instead, pass the standard UNIX double dash (--) and then the custom arguments, which the engine will ignore by design. These can be read via get_cmdline_user_args().

---

PackedStringArray get_cmdline_user_args() 

Returns the command-line user arguments passed to the engine. User arguments are ignored by the engine and reserved for the user. They are passed after the double dash -- argument. ++ may be used when -- is intercepted by another program (such as startx).

```gdscript
# Godot has been executed with the following command:
# godot --fullscreen --custom -- --level=2 --hardcore
OS.get_cmdline_args()      # Returns ["--custom"]
OS.get_cmdline_user_args() # Returns ["--level=2", "--hardcore"]
```

To get arguments passed before -- or ++, use get_cmdline_args().

---

String get_config_dir() const 

Returns the global user configuration directory according to the operating system's standards.

On the Linux/BSD platform, this path can be overridden by setting the XDG_CONFIG_HOME environment variable before starting the project. See File paths in Godot projects in the documentation for more information. See also get_cache_dir() and get_data_dir().

Not to be confused with get_user_data_dir(), which returns the project-specific user data path.

---

PackedStringArray get_connected_midi_inputs() 

Returns an array of connected MIDI device names, if they exist. Returns an empty array if the system MIDI driver has not previously been initialized with open_midi_inputs(). See also close_midi_inputs().

Note: This method is implemented on Linux, macOS, Windows, and Web.

Note: On the Web platform, Web MIDI needs to be supported by the browser. For the time being [https://caniuse.com/midi], it is currently supported by all major browsers, except Safari.

Note: On the Web platform, using MIDI input requires a browser permission to be granted first. This permission request is performed when calling open_midi_inputs(). The browser will refrain from processing MIDI input until the user accepts the permission request.

---

String get_data_dir() const 

Returns the global user data directory according to the operating system's standards.

On the Linux/BSD platform, this path can be overridden by setting the XDG_DATA_HOME environment variable before starting the project. See File paths in Godot projects in the documentation for more information. See also get_cache_dir() and get_config_dir().

Not to be confused with get_user_data_dir(), which returns the project-specific user data path.

---

String get_distribution_name() const 

Returns the name of the distribution for Linux and BSD platforms (e.g. "Ubuntu", "Manjaro", "OpenBSD", etc.).

Returns the same value as get_name() for stock Android ROMs, but attempts to return the custom ROM name for popular Android derivatives such as "LineageOS".

Returns the same value as get_name() for other platforms.

Note: This method is not supported on the Web platform. It returns an empty string.

---

PackedByteArray get_entropy(size: int) 

Generates a PackedByteArray of cryptographically secure random bytes with given size.

Note: Generating large quantities of bytes using this method can result in locking and entropy of lower quality on most platforms. Using Crypto.generate_random_bytes() is preferred in most cases.

---

String get_environment(variable: String) const 

Returns the value of the given environment variable, or an empty string if variable doesn't exist.

Note: Double-check the casing of variable. Environment variable names are case-sensitive on all platforms except Windows.

Note: On macOS, applications do not have access to shell environment variables.

---

String get_executable_path() const 

Returns the file path to the current engine executable.

Note: On macOS, if you want to launch another instance of Godot, always use create_instance() instead of relying on the executable path.

---

PackedStringArray get_granted_permissions() const 

On Android devices: Returns the list of dangerous permissions that have been granted.

On macOS: Returns the list of granted permissions and user selected folders accessible to the application (sandboxed applications only). Use the native file dialog to request folder access permission.

On iOS, visionOS: Returns the list of granted permissions.

---

String get_keycode_string(code: Key) const 

Returns the given keycode as a String.

```
print(OS.get_keycode_string(KEY_C))                    # Prints "C"
print(OS.get_keycode_string(KEY_ESCAPE))               # Prints "Escape"
print(OS.get_keycode_string(KEY_MASK_SHIFT | KEY_TAB)) # Prints "Shift+Tab"
```

```
GD.Print(OS.GetKeycodeString(Key.C));                                    // Prints "C"
GD.Print(OS.GetKeycodeString(Key.Escape));                               // Prints "Escape"
GD.Print(OS.GetKeycodeString((Key)KeyModifierMask.MaskShift | Key.Tab)); // Prints "Shift+Tab"
```

See also find_keycode_from_string(), InputEventKey.keycode, and InputEventKey.get_keycode_with_modifiers().

---

String get_locale() const 

Returns the host OS locale as a String of the form language_Script_COUNTRY_VARIANT@extra. Every substring after language is optional and may not exist.

- language - 2 or 3-letter language code [https://en.wikipedia.org/wiki/List_of_ISO_639-1_codes], in lower case.
- Script - 4-letter script code [https://en.wikipedia.org/wiki/ISO_15924], in title case.
- COUNTRY - 2 or 3-letter country code [https://en.wikipedia.org/wiki/ISO_3166-1], in upper case.
- VARIANT - language variant, region and sort order. The variant can have any number of underscored keywords.
- extra - semicolon separated list of additional key words. This may include currency, calendar, sort order and numbering system information.

If you want only the language code and not the fully specified locale from the OS, you can use get_locale_language().

---

String get_locale_language() const 

Returns the host OS locale's 2 or 3-letter language code [https://en.wikipedia.org/wiki/List_of_ISO_639-1_codes] as a string which should be consistent on all platforms. This is equivalent to extracting the language part of the get_locale() string.

This can be used to narrow down fully specified locale strings to only the "common" language code, when you don't need the additional information about country code or variants. For example, for a French Canadian user with fr_CA locale, this would return fr.

---

int get_main_thread_id() const 

Returns the ID of the main thread. See get_thread_caller_id().

Note: Thread IDs are not deterministic and may be reused across application restarts.

---

Dictionary get_memory_info() const 

Returns a Dictionary containing information about the current memory with the following entries:

- "physical" - total amount of usable physical memory in bytes. This value can be slightly less than the actual physical memory amount, since it does not include memory reserved by the kernel and devices.
- "free" - amount of physical memory, that can be immediately allocated without disk access or other costly operations, in bytes. The process might be able to allocate more physical memory, but this action will require moving inactive pages to disk, which can be expensive.
- "available" - amount of memory that can be allocated without extending the swap file(s), in bytes. This value includes both physical memory and swap.
- "stack" - size of the current thread stack in bytes.

Note: Each entry's value may be -1 if it is unknown.

---

String get_model_name() const 

Returns the model name of the current device.

Note: This method is implemented on Android, iOS, macOS, and Windows. Returns "GenericDevice" on unsupported platforms.

---

String get_name() const 

Returns the name of the host platform.

- On Windows, this is "Windows".
- On macOS, this is "macOS".
- On Linux-based operating systems, this is "Linux".
- On BSD-based operating systems, this is "FreeBSD", "NetBSD", "OpenBSD", or "BSD" as a fallback.
- On Android, this is "Android".
- On iOS, this is "iOS".
- On Web, this is "Web".

Note: Custom builds of the engine may support additional platforms, such as consoles, possibly returning other names.

```
match OS.get_name():
    "Windows":
        print("Welcome to Windows!")
    "macOS":
        print("Welcome to macOS!")
    "Linux", "FreeBSD", "NetBSD", "OpenBSD", "BSD":
        print("Welcome to Linux/BSD!")
    "Android":
        print("Welcome to Android!")
    "iOS":
        print("Welcome to iOS!")
    "Web":
        print("Welcome to the Web!")
```

```
switch (OS.GetName())
{
    case "Windows":
        GD.Print("Welcome to Windows");
        break;
    case "macOS":
        GD.Print("Welcome to macOS!");
        break;
    case "Linux":
    case "FreeBSD":
    case "NetBSD":
    case "OpenBSD":
    case "BSD":
        GD.Print("Welcome to Linux/BSD!");
        break;
    case "Android":
        GD.Print("Welcome to Android!");
        break;
    case "iOS":
        GD.Print("Welcome to iOS!");
        break;
    case "Web":
        GD.Print("Welcome to the Web!");
        break;
}
```

Note: On Web platforms, it is still possible to determine the host platform's OS with feature tags. See has_feature().

---

int get_process_exit_code(pid: int) const 

Returns the exit code of a spawned process once it has finished running (see is_process_running()).

Returns -1 if the pid is not a PID of a spawned child process, the process is still running, or the method is not implemented for the current platform.

Note: Returns -1 if the pid is a macOS bundled app process.

Note: This method is implemented on Android, Linux, macOS and Windows.

---

int get_process_id() const 

Returns the number used by the host machine to uniquely identify this application.

Note: On Web, this method always returns 0.

---

int get_processor_count() const 

Returns the number of logical CPU cores available on the host machine. On CPUs with HyperThreading enabled, this number will be greater than the number of physical CPU cores.

---

String get_processor_name() const 

Returns the full name of the CPU model on the host machine (e.g. "Intel(R) Core(TM) i7-6700K CPU @ 4.00GHz").

Note: This method is only implemented on Windows, macOS, Linux and iOS. On Android and Web, get_processor_name() returns an empty string.

---

PackedStringArray get_restart_on_exit_arguments() const 

Returns the list of command line arguments that will be used when the project automatically restarts using set_restart_on_exit(). See also is_restart_on_exit_set().

---

int get_static_memory_peak_usage() const 

Returns the maximum amount of static memory used. Only works in debug builds.

---

int get_static_memory_usage() const 

Returns the amount of static memory being used by the program in bytes. Only works in debug builds.

---

StdHandleType get_stderr_type() const 

Returns the type of the standard error device.

Note: This method is implemented on Linux, macOS, and Windows.

---

StdHandleType get_stdin_type() const 

Returns the type of the standard input device.

Note: This method is implemented on Linux, macOS, and Windows.

Note: On exported Windows builds, run the console wrapper executable to access the standard input. If you need a single executable with full console support, use a custom build compiled with the windows_subsystem=console flag.

---

StdHandleType get_stdout_type() const 

Returns the type of the standard output device.

Note: This method is implemented on Linux, macOS, and Windows.

---

String get_system_ca_certificates() 

Returns the list of certification authorities trusted by the operating system as a string of concatenated certificates in PEM format.

---

String get_system_dir(dir: SystemDir, shared_storage: bool = true) const 

Returns the path to commonly used folders across different platforms, as defined by dir. See the SystemDir constants for available locations.

Note: This method is implemented on Android, Linux, macOS and Windows.

Note: Shared storage is implemented on Android and allows to differentiate between app specific and shared directories, if shared_storage is true. Shared directories have additional restrictions on Android.

---

String get_system_font_path(font_name: String, weight: int = 400, stretch: int = 100, italic: bool = false) const 

Returns the path to the system font file with font_name and style. Returns an empty string if no matching fonts found.

The following aliases can be used to request default fonts: "sans-serif", "serif", "monospace", "cursive", and "fantasy".

Note: Returned font might have different style if the requested style is not available.

Note: This method is implemented on Android, iOS, Linux, macOS and Windows.

---

PackedStringArray get_system_font_path_for_text(font_name: String, text: String, locale: String = "", script: String = "", weight: int = 400, stretch: int = 100, italic: bool = false) const 

Returns an array of the system substitute font file paths, which are similar to the font with font_name and style for the specified text, locale, and script. Returns an empty array if no matching fonts found.

The following aliases can be used to request default fonts: "sans-serif", "serif", "monospace", "cursive", and "fantasy".

Note: Depending on OS, it's not guaranteed that any of the returned fonts will be suitable for rendering specified text. Fonts should be loaded and checked in the order they are returned, and the first suitable one used.

Note: Returned fonts might have different style if the requested style is not available or belong to a different font family.

Note: This method is implemented on Android, iOS, Linux, macOS and Windows.

---

PackedStringArray get_system_fonts() const 

Returns the list of font family names available.

Note: This method is implemented on Android, iOS, Linux, macOS and Windows.

---

String get_temp_dir() const 

Returns the global temporary data directory according to the operating system's standards.

---

int get_thread_caller_id() const 

Returns the ID of the current thread. This can be used in logs to ease debugging of multi-threaded applications.

Note: Thread IDs are not deterministic and may be reused across application restarts.

---

String get_unique_id() const 

Returns a string that is unique to the device.

Note: This string may change without notice if the user reinstalls their operating system, upgrades it, or modifies their hardware. This means it should generally not be used to encrypt persistent data, as the data saved before an unexpected ID change would become inaccessible. The returned string may also be falsified using external programs, so do not rely on the string returned by this method for security purposes.

Note: On Web, returns an empty string and generates an error, as this method cannot be implemented for security reasons.

---

String get_user_data_dir() const 

Returns the absolute directory path where user data is written (the user:// directory in Godot). The path depends on the project name and ProjectSettings.application/config/use_custom_user_dir.

- On Windows, this is %AppData%\Godot\app_userdata\[project_name], or %AppData%\[custom_name] if use_custom_user_dir is set. %AppData% expands to %UserProfile%\AppData\Roaming.
- On macOS, this is ~/Library/Application Support/Godot/app_userdata/[project_name], or ~/Library/Application Support/[custom_name] if use_custom_user_dir is set.
- On Linux and BSD, this is ~/.local/share/godot/app_userdata/[project_name], or ~/.local/share/[custom_name] if use_custom_user_dir is set.
- On Android and iOS, this is a sandboxed directory in either internal or external storage, depending on the user's configuration.
- On Web, this is a virtual directory managed by the browser.

If the project name is empty, [project_name] falls back to [unnamed project].

Not to be confused with get_data_dir(), which returns the global (non-project-specific) user home directory.

---

String get_version() const 

Returns the exact production and build version of the operating system. This is different from the branded version used in marketing. This helps to distinguish between different releases of operating systems, including minor versions, and insider and custom builds.

- For Windows, the major and minor version are returned, as well as the build number. For example, the returned string may look like 10.0.9926 for a build of Windows 10.
- For rolling distributions, such as Arch Linux, an empty string is returned.
- For macOS and iOS, the major and minor version are returned, as well as the patch number.
- For Android, the SDK version and the incremental build number are returned. If it's a custom ROM, it attempts to return its version instead.

Note: This method is not supported on the Web platform. It returns an empty string.

---

String get_version_alias() const 

Returns the branded version used in marketing, followed by the build number (on Windows), the version number (on macOS), or the SDK version and incremental build number (on Android). Examples include 11 (build 22000), Sequoia (15.0.0), and 15 (SDK 35 build abc528-11988f).

This value can then be appended to get_name() to get a full, human-readable operating system name and version combination for the operating system. Windows feature updates such as 24H2 are not contained in the resulting string, but Windows Server is recognized as such (e.g. 2025 (build 26100) for Windows Server 2025).

Note: This method is only supported on Windows, macOS, and Android. On other operating systems, it returns the same value as get_version().

---

PackedStringArray get_video_adapter_driver_info() const 

Returns the video adapter driver name and version for the user's currently active graphics card, as a PackedStringArray. See also RenderingServer.get_video_adapter_api_version().

The first element holds the driver name, such as nvidia, amdgpu, etc.

The second element holds the driver version. For example, on the nvidia driver on a Linux/BSD platform, the version is in the format 510.85.02. For Windows, the driver's format is 31.0.15.1659.

Note: This method is only supported on Linux/BSD and Windows when not running in headless mode. On other platforms, it returns an empty array.

Note: This method will run slowly the first time it is called in a session; it can take several seconds depending on the operating system and hardware. It is blocking if called on the main thread, so it's recommended to call it on a separate thread using Thread. This allows the engine to keep running while the information is being retrieved. However, get_video_adapter_driver_info() is not thread-safe, so it should not be called from multiple threads at the same time.

```
var thread = Thread.new()
func _ready():
    thread.start(
        func():
            var driver_info = OS.get_video_adapter_driver_info()
            if not driver_info.is_empty():
                print("Driver: %s %s" % [driver_info[0], driver_info[1]])
            else:
                print("Driver: (unknown)")
    )
func _exit_tree():
    thread.wait_to_finish()
```

---

bool has_environment(variable: String) const 

Returns true if the environment variable with the name variable exists.

Note: Double-check the casing of variable. Environment variable names are case-sensitive on all platforms except Windows.

---

bool has_feature(tag_name: String) const 

Returns true if the feature for the given feature tag is supported in the currently running instance, depending on the platform, build, etc. Can be used to check whether you're currently running a debug build, on a certain platform or arch, etc. Refer to the Feature Tags documentation for more details.

Note: Tag names are case-sensitive.

Note: On the Web platform, one of the following additional tags is defined to indicate the host platform: web_android, web_ios, web_linuxbsd, web_macos, or web_windows.

---

bool is_debug_build() const 

Returns true if the Godot binary used to run the project is a debug export template, or when running in the editor.

Returns false if the Godot binary used to run the project is a release export template.

Note: To check whether the Godot binary used to run the project is an export template (debug or release), use OS.has_feature("template") instead.

---

bool is_keycode_unicode(code: int) const 

Returns true if the input keycode corresponds to a Unicode character. For a list of codes, see the Key constants.

```
print(OS.is_keycode_unicode(KEY_G))      # Prints true
print(OS.is_keycode_unicode(KEY_KP_4))   # Prints true
print(OS.is_keycode_unicode(KEY_TAB))    # Prints false
print(OS.is_keycode_unicode(KEY_ESCAPE)) # Prints false
```

```
GD.Print(OS.IsKeycodeUnicode((long)Key.G));      // Prints True
GD.Print(OS.IsKeycodeUnicode((long)Key.Kp4));    // Prints True
GD.Print(OS.IsKeycodeUnicode((long)Key.Tab));    // Prints False
GD.Print(OS.IsKeycodeUnicode((long)Key.Escape)); // Prints False
```

---

bool is_process_running(pid: int) const 

Returns true if the child process ID (pid) is still running or false if it has terminated. pid must be a valid ID generated from create_process().

Note: This method is implemented on Android, iOS, Linux, macOS, and Windows.

---

bool is_restart_on_exit_set() const 

Returns true if the project will automatically restart when it exits for any reason, false otherwise. See also set_restart_on_exit() and get_restart_on_exit_arguments().

---

bool is_sandboxed() const 

Returns true if the application is running in the sandbox.

Note: This method is only implemented on macOS and Linux.

---

bool is_stdout_verbose() const 

Returns true if the engine was executed with the --verbose or -v command line argument, or if ProjectSettings.debug/settings/stdout/verbose_stdout is true. See also @GlobalScope.print_verbose().

---

bool is_userfs_persistent() const 

Returns true if the user:// file system is persistent, that is, its state is the same after a player quits and starts the game again. Relevant to the Web platform, where this persistence may be unavailable.

---

Error kill(pid: int) 

Kill (terminate) the process identified by the given process ID (pid), such as the ID returned by execute() in non-blocking mode. See also crash().

Note: This method can also be used to kill processes that were not spawned by the engine.

Note: This method is implemented on Android, iOS, Linux, macOS and Windows.

---

Error move_to_trash(path: String) const 

Moves the file or directory at the given path to the system's recycle bin. See also DirAccess.remove().

The method takes only global paths, so you may need to use ProjectSettings.globalize_path(). Do not use it for files in res:// as it will not work in exported projects.

Returns @GlobalScope.FAILED if the file or directory cannot be found, or the system does not support this method.

```
var file_to_remove = "user://slot1.save"
OS.move_to_trash(ProjectSettings.globalize_path(file_to_remove))
```

```
var fileToRemove = "user://slot1.save";
OS.MoveToTrash(ProjectSettings.GlobalizePath(fileToRemove));
```

Note: This method is implemented on Android, Linux, macOS and Windows.

Note: If the user has disabled the recycle bin on their system, the file will be permanently deleted instead.

---

void open_midi_inputs() 

Initializes the singleton for the system MIDI driver, allowing Godot to receive InputEventMIDI. See also get_connected_midi_inputs() and close_midi_inputs().

Note: This method is implemented on Linux, macOS, Windows, and Web.

Note: On the Web platform, Web MIDI needs to be supported by the browser. For the time being [https://caniuse.com/midi], it is currently supported by all major browsers, except Safari.

Note: On the Web platform, using MIDI input requires a browser permission to be granted first. This permission request is performed when calling open_midi_inputs(). The browser will refrain from processing MIDI input until the user accepts the permission request.

---

Error open_with_program(program_path: String, paths: PackedStringArray) 

Opens one or more files/directories with the specified application. The program_path specifies the path to the application to use for opening the files, and paths contains an array of file/directory paths to open.

Note: This method is mostly only relevant for macOS, where opening files using create_process() might fail. On other platforms, this falls back to using create_process().

Note: On macOS, program_path should ideally be the path to a .app bundle.

---

PackedByteArray read_buffer_from_stdin(buffer_size: int = 1024) 

Reads a user input as raw data from the standard input. This operation can be blocking, which causes the window to freeze if read_buffer_from_stdin() is called on the main thread.

- If standard input is console, this method will block until the program receives a line break in standard input (usually by the user pressing Enter).
- If standard input is pipe, this method will block until a specific amount of data is read or pipe is closed.
- If standard input is a file, this method will read a specific amount of data (or less if end-of-file is reached) and return immediately.

Note: This method is implemented on Linux, macOS, and Windows.

Note: On exported Windows builds, run the console wrapper executable to access the terminal. If standard input is console, calling this method without console wrapped will freeze permanently. If standard input is pipe or file, it can be used without console wrapper. If you need a single executable with full console support, use a custom build compiled with the windows_subsystem=console flag.

---

String read_string_from_stdin(buffer_size: int = 1024) 

Reads a user input as a UTF-8 encoded string from the standard input. This operation can be blocking, which causes the window to freeze if read_string_from_stdin() is called on the main thread.

- If standard input is console, this method will block until the program receives a line break in standard input (usually by the user pressing Enter).
- If standard input is pipe, this method will block until a specific amount of data is read or pipe is closed.
- If standard input is a file, this method will read a specific amount of data (or less if end-of-file is reached) and return immediately.

Note: This method automatically replaces \r\n line breaks with \n and removes them from the end of the string. Use read_buffer_from_stdin() to read the unprocessed data.

Note: This method is implemented on Linux, macOS, and Windows.

Note: On exported Windows builds, run the console wrapper executable to access the terminal. If standard input is console, calling this method without console wrapped will freeze permanently. If standard input is pipe or file, it can be used without console wrapper. If you need a single executable with full console support, use a custom build compiled with the windows_subsystem=console flag.

---

void remove_logger(logger: Logger) 

Remove a custom logger added by add_logger().

---

bool request_permission(name: String) 

Requests permission from the OS for the given name. Returns true if the permission has already been granted. See also MainLoop.on_request_permissions_result.

The name must be the full permission name. For example:

- OS.request_permission("android.permission.READ_EXTERNAL_STORAGE")
- OS.request_permission("android.permission.POST_NOTIFICATIONS")
- OS.request_permission("macos.permission.RECORD_SCREEN")
- OS.request_permission("appleembedded.permission.AUDIO_RECORD")

Note: On Android, permission must be checked during export.

Note: This method is implemented on Android, macOS, and visionOS platforms.

---

bool request_permissions() 

Requests dangerous permissions from the OS. Returns true if permissions have already been granted. See also MainLoop.on_request_permissions_result.

Note: Permissions must be checked during export.

Note: This method is only implemented on Android. Normal permissions are automatically granted at install time in Android applications.

---

void revoke_granted_permissions() 

On macOS (sandboxed applications only), this function clears list of user selected folders accessible to the application.

---

void set_environment(variable: String, value: String) const 

Sets the value of the environment variable variable to value. The environment variable will be set for the Godot process and any process executed with execute() after running set_environment(). The environment variable will not persist to processes run after the Godot process was terminated.

Note: Environment variable names are case-sensitive on all platforms except Windows. The variable name cannot be empty or include the = character. On Windows, there is a 32767 characters limit for the combined length of variable, value, and the = and null terminator characters that will be registered in the environment block.

---

void set_restart_on_exit(restart: bool, arguments: PackedStringArray = PackedStringArray()) 

If restart is true, restarts the project automatically when it is exited with SceneTree.quit() or Node.NOTIFICATION_WM_CLOSE_REQUEST. Command-line arguments can be supplied. To restart the project with the same command line arguments as originally used to run the project, pass get_cmdline_args() as the value for arguments.

This method can be used to apply setting changes that require a restart. See also is_restart_on_exit_set() and get_restart_on_exit_arguments().

Note: This method is only effective on desktop platforms, and only when the project isn't started from the editor. It will have no effect on mobile and Web platforms, or when the project is started from the editor.

Note: If the project process crashes or is killed by the user (by sending SIGKILL instead of the usual SIGTERM), the project won't restart automatically.

---

Error set_thread_name(name: String) 

Assigns the given name to the current thread. Returns @GlobalScope.ERR_UNAVAILABLE if unavailable on the current platform.

---

void set_use_file_access_save_and_swap(enabled: bool) 

If enabled is true, when opening a file for writing, a temporary file is used in its place. When closed, it is automatically applied to the target file.

This can useful when files may be opened by other applications, such as antiviruses, text editors, or even the Godot editor itself.

---

Error shell_open(uri: String) 

Requests the OS to open a resource identified by uri with the most appropriate program. For example:

- OS.shell_open("C:\\Users\\name\\Downloads") on Windows opens the file explorer at the user's Downloads folder.
- OS.shell_open("C:/Users/name/Downloads") also works on Windows and opens the file explorer at the user's Downloads folder.
- OS.shell_open("https://godotengine.org") opens the default web browser on the official Godot website.
- OS.shell_open("mailto:example@example.com") opens the default email client with the "To" field set to example@example.com. See RFC 2368 - The mailto URL scheme [https://datatracker.ietf.org/doc/html/rfc2368] for a list of fields that can be added.

Use ProjectSettings.globalize_path() to convert a res:// or user:// project path into a system path for use with this method.

Note: Use String.uri_encode() to encode characters within URLs in a URL-safe, portable way. This is especially required for line breaks. Otherwise, shell_open() may not work correctly in a project exported to the Web platform.

Note: This method is implemented on Android, iOS, Web, Linux, macOS and Windows.

---

Error shell_show_in_file_manager(file_or_dir_path: String, open_folder: bool = true) 

Requests the OS to open the file manager, navigate to the given file_or_dir_path and select the target file or folder.

If open_folder is true and file_or_dir_path is a valid directory path, the OS will open the file manager and navigate to the target folder without selecting anything.

Use ProjectSettings.globalize_path() to convert a res:// or user:// project path into a system path to use with this method.

Note: This method is currently only implemented on Windows and macOS. On other platforms, it will fallback to shell_open() with a directory path of file_or_dir_path prefixed with file://.

---

void unset_environment(variable: String) const 

Removes the given environment variable from the current environment, if it exists. The variable name cannot be empty or include the = character. The environment variable will be removed for the Godot process and any process executed with execute() after running unset_environment(). The removal of the environment variable will not persist to processes run after the Godot process was terminated.

Note: Environment variable names are case-sensitive on all platforms except Windows.
# PackedDataContainerRef

Deprecated: Use @GlobalScope.var_to_bytes() or FileAccess.store_var() instead. To enable data compression, use PackedByteArray.compress() or FileAccess.open_compressed().

Inherits: RefCounted < Object

An internal class used by PackedDataContainer to pack nested arrays and dictionaries.

## Description

When packing nested containers using PackedDataContainer, they are recursively packed into PackedDataContainerRef (only applies to Array and Dictionary). Their data can be retrieved the same way as from PackedDataContainer.

```gdscript
var packed = PackedDataContainer.new()
packed.pack([1, 2, 3, ["nested1", "nested2"], 4, 5, 6])
for element in packed:
    if element is PackedDataContainerRef:
        for subelement in element:
            print("::", subelement)
    else:
        print(element)
```

Prints:

```
1
2
3
::nested1
::nested2
4
5
6
```

## Methods

int | size() const

---

## Method Descriptions

int size() const 

Returns the size of the packed container (see Array.size() and Dictionary.size()).
# PacketPeer

Inherits: RefCounted < Object

Inherited By: ENetPacketPeer, MultiplayerPeer, PacketPeerDTLS, PacketPeerExtension, PacketPeerStream, PacketPeerUDP, WebRTCDataChannel, WebSocketPeer

Abstraction and base class for packet-based protocols.

## Description

PacketPeer is an abstraction and base class for packet-based protocols (such as UDP). It provides an API for sending and receiving packets both as raw data or variables. This makes it easy to transfer data over a protocol, without having to encode data as low-level bytes or having to worry about network ordering.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Properties

int | encode_buffer_max_size | 8388608

## Methods

int | get_available_packet_count() const
PackedByteArray | get_packet()
Error | get_packet_error() const
Variant | get_var(allow_objects: bool = false)
Error | put_packet(buffer: PackedByteArray)
Error | put_var(var: Variant, full_objects: bool = false)

---

## Property Descriptions

int encode_buffer_max_size = 8388608 

- void set_encode_buffer_max_size(value: int)
- int get_encode_buffer_max_size()

Maximum buffer size allowed when encoding Variants. Raise this value to support heavier memory allocations.

The put_var() method allocates memory on the stack, and the buffer used will grow automatically to the closest power of two to match the size of the Variant. If the Variant is bigger than encode_buffer_max_size, the method will error out with @GlobalScope.ERR_OUT_OF_MEMORY.

---

## Method Descriptions

int get_available_packet_count() const 

Returns the number of packets currently available in the ring-buffer.

---

PackedByteArray get_packet() 

Gets a raw packet.

---

Error get_packet_error() const 

Returns the error state of the last packet received (via get_packet() and get_var()).

---

Variant get_var(allow_objects: bool = false) 

Gets a Variant. If allow_objects is true, decoding objects is allowed.

Internally, this uses the same decoding mechanism as the @GlobalScope.bytes_to_var() method.

Warning: Deserialized objects can contain code which gets executed. Do not use this option if the serialized object comes from untrusted sources to avoid potential security threats such as remote code execution.

---

Error put_packet(buffer: PackedByteArray) 

Sends a raw packet.

---

Error put_var(var: Variant, full_objects: bool = false) 

Sends a Variant as a packet. If full_objects is true, encoding objects is allowed (and can potentially include code).

Internally, this uses the same encoding mechanism as the @GlobalScope.var_to_bytes() method.
# PacketPeerDTLS

Inherits: PacketPeer < RefCounted < Object

DTLS packet peer.

## Description

This class represents a DTLS peer connection. It can be used to connect to a DTLS server, and is returned by DTLSServer.take_connection().

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

Warning: TLS certificate revocation and certificate pinning are currently not supported. Revoked certificates are accepted as long as they are otherwise valid. If this is a concern, you may want to use automatically managed certificates with a short validity period.

## Methods

Error | connect_to_peer(packet_peer: PacketPeerUDP, hostname: String, client_options: TLSOptions = null)
void | disconnect_from_peer()
Status | get_status() const
void | poll()

---

## Enumerations

enum Status
Status STATUS_DISCONNECTED = 0

A status representing a PacketPeerDTLS that is disconnected.

Status STATUS_HANDSHAKING = 1

A status representing a PacketPeerDTLS that is currently performing the handshake with a remote peer.

Status STATUS_CONNECTED = 2

A status representing a PacketPeerDTLS that is connected to a remote peer.

Status STATUS_ERROR = 3

A status representing a PacketPeerDTLS in a generic error state.

Status STATUS_ERROR_HOSTNAME_MISMATCH = 4

An error status that shows a mismatch in the DTLS certificate domain presented by the host and the domain requested for validation.

---

## Method Descriptions

Error connect_to_peer(packet_peer: PacketPeerUDP, hostname: String, client_options: TLSOptions = null) 

Connects a packet_peer beginning the DTLS handshake using the underlying PacketPeerUDP which must be connected (see PacketPeerUDP.connect_to_host()). You can optionally specify the client_options to be used while verifying the TLS connections. See TLSOptions.client() and TLSOptions.client_unsafe().

---

void disconnect_from_peer() 

Disconnects this peer, terminating the DTLS session.

---

Status get_status() const 

Returns the status of the connection.

---

void poll() 

Poll the connection to check for incoming packets. Call this frequently to update the status and keep the connection working.
# PacketPeerExtension

Inherits: PacketPeer < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

int | _get_available_packet_count() virtual required const
int | _get_max_packet_size() virtual required const
Error | _get_packet(r_buffer: const uint8_t **, r_buffer_size: int32_t*) virtual
Error | _put_packet(buffer: const uint8_t*, buffer_size: int) virtual

---

## Method Descriptions

int _get_available_packet_count() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_max_packet_size() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _get_packet(r_buffer: const uint8_t **, r_buffer_size: int32_t*) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _put_packet(buffer: const uint8_t*, buffer_size: int) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# PacketPeerStream

Inherits: PacketPeer < RefCounted < Object

Wrapper to use a PacketPeer over a StreamPeer.

## Description

PacketStreamPeer provides a wrapper for working using packets over a stream. This allows for using packet based code with StreamPeers. PacketPeerStream implements a custom protocol over the StreamPeer, so the user should not read or write to the wrapped StreamPeer directly.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Properties

int | input_buffer_max_size | 65532
int | output_buffer_max_size | 65532
StreamPeer | stream_peer |

---

## Property Descriptions

int input_buffer_max_size = 65532 

- void set_input_buffer_max_size(value: int)
- int get_input_buffer_max_size()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int output_buffer_max_size = 65532 

- void set_output_buffer_max_size(value: int)
- int get_output_buffer_max_size()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

StreamPeer stream_peer 

- void set_stream_peer(value: StreamPeer)
- StreamPeer get_stream_peer()

The wrapped StreamPeer object.
# PacketPeerUDP

Inherits: PacketPeer < RefCounted < Object

UDP packet peer.

## Description

UDP packet peer. Can be used to send and receive raw UDP packets as well as Variants.

Example: Send a packet:

```gdscript
var peer = PacketPeerUDP.new()
# Optionally, you can select the local port used to send the packet.
peer.bind(4444)
peer.set_dest_address("1.1.1.1", 4433)
peer.put_packet("hello".to_utf8_buffer())
```

Example: Listen for packets:

```gdscript
var peer
func _ready():
    peer = PacketPeerUDP.new()
    peer.bind(4433)
func _process(_delta):
    if peer.get_available_packet_count() > 0:
        var array_bytes = peer.get_packet()
        var packet_string = array_bytes.get_string_from_ascii()
        print("Received message: ", packet_string)
```

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Methods

Error | bind(port: int, bind_address: String = "*", recv_buf_size: int = 65536)
void | close()
Error | connect_to_host(host: String, port: int)
int | get_local_port() const
String | get_packet_ip() const
int | get_packet_port() const
bool | is_bound() const
bool | is_socket_connected() const
Error | join_multicast_group(multicast_address: String, interface_name: String)
Error | leave_multicast_group(multicast_address: String, interface_name: String)
void | set_broadcast_enabled(enabled: bool)
Error | set_dest_address(host: String, port: int)
Error | wait()

---

## Method Descriptions

Error bind(port: int, bind_address: String = "*", recv_buf_size: int = 65536) 

Binds this PacketPeerUDP to the specified port and bind_address with a buffer size recv_buf_size, allowing it to receive incoming packets.

If bind_address is set to "*" (default), the peer will be bound on all available addresses (both IPv4 and IPv6).

If bind_address is set to "0.0.0.0" (for IPv4) or "::" (for IPv6), the peer will be bound to all available addresses matching that IP type.

If bind_address is set to any valid address (e.g. "192.168.1.101", "::1", etc.), the peer will only be bound to the interface with that address (or fail if no interface with the given address exists).

---

void close() 

Closes the PacketPeerUDP's underlying UDP socket.

---

Error connect_to_host(host: String, port: int) 

Calling this method connects this UDP peer to the given host/port pair. UDP is in reality connectionless, so this option only means that incoming packets from different addresses are automatically discarded, and that outgoing packets are always sent to the connected address (future calls to set_dest_address() are not allowed). This method does not send any data to the remote peer, to do that, use PacketPeer.put_var() or PacketPeer.put_packet() as usual. See also UDPServer.

Note: Connecting to the remote peer does not help to protect from malicious attacks like IP spoofing, etc. Think about using an encryption technique like TLS or DTLS if you feel like your application is transferring sensitive information.

---

int get_local_port() const 

Returns the local port to which this peer is bound.

---

String get_packet_ip() const 

Returns the IP of the remote peer that sent the last packet(that was received with PacketPeer.get_packet() or PacketPeer.get_var()).

---

int get_packet_port() const 

Returns the port of the remote peer that sent the last packet(that was received with PacketPeer.get_packet() or PacketPeer.get_var()).

---

bool is_bound() const 

Returns whether this PacketPeerUDP is bound to an address and can receive packets.

---

bool is_socket_connected() const 

Returns true if the UDP socket is open and has been connected to a remote address. See connect_to_host().

---

Error join_multicast_group(multicast_address: String, interface_name: String) 

Joins the multicast group specified by multicast_address using the interface identified by interface_name.

You can join the same multicast group with multiple interfaces. Use IP.get_local_interfaces() to know which are available.

Note: Some Android devices might require the CHANGE_WIFI_MULTICAST_STATE permission for multicast to work.

---

Error leave_multicast_group(multicast_address: String, interface_name: String) 

Removes the interface identified by interface_name from the multicast group specified by multicast_address.

---

void set_broadcast_enabled(enabled: bool) 

Enable or disable sending of broadcast packets (e.g. set_dest_address("255.255.255.255", 4343). This option is disabled by default.

Note: Some Android devices might require the CHANGE_WIFI_MULTICAST_STATE permission and this option to be enabled to receive broadcast packets too.

---

Error set_dest_address(host: String, port: int) 

Sets the destination address and port for sending packets and variables. A hostname will be resolved using DNS if needed.

Note: set_broadcast_enabled() must be enabled before sending packets to a broadcast address (e.g. 255.255.255.255).

---

Error wait() 

Waits for a packet to arrive on the bound address. See bind().

Note: wait() can't be interrupted once it has been called. This can be worked around by allowing the other party to send a specific "death pill" packet like this:

```
socket = PacketPeerUDP.new()
# Server
socket.set_dest_address("127.0.0.1", 789)
socket.put_packet("Time to stop".to_ascii_buffer())
# Client
while socket.wait() == OK:
    var data = socket.get_packet().get_string_from_ascii()
    if data == "Time to stop":
        return
```

```
var socket = new PacketPeerUdp();
// Server
socket.SetDestAddress("127.0.0.1", 789);
socket.PutPacket("Time to stop".ToAsciiBuffer());
// Client
while (socket.Wait() == OK)
{
    string data = socket.GetPacket().GetStringFromASCII();
    if (data == "Time to stop")
    {
        return;
    }
}
```
# PCKPacker

Inherits: RefCounted < Object

Creates packages that can be loaded into a running project.

## Description

The PCKPacker is used to create packages that can be loaded into a running project using ProjectSettings.load_resource_pack().

```
var packer = PCKPacker.new()
packer.pck_start("test.pck")
packer.add_file("res://text.txt", "text.txt")
packer.flush()
```

```
var packer = new PckPacker();
packer.PckStart("test.pck");
packer.AddFile("res://text.txt", "text.txt");
packer.Flush();
```

The above PCKPacker creates package test.pck, then adds a file named text.txt at the root of the package.

Note: PCK is Godot's own pack file format. To create ZIP archives that can be read by any program, use ZIPPacker instead.

## Methods

Error | add_file(target_path: String, source_path: String, encrypt: bool = false)
Error | add_file_from_buffer(target_path: String, data: PackedByteArray, encrypt: bool = false)
Error | add_file_removal(target_path: String)
Error | flush(verbose: bool = false)
Error | pck_start(pck_path: String, alignment: int = 32, key: String = "0000000000000000000000000000000000000000000000000000000000000000", encrypt_directory: bool = false)

---

## Method Descriptions

Error add_file(target_path: String, source_path: String, encrypt: bool = false) 

Adds the source_path file to the current PCK package at the target_path internal path. The res:// prefix for target_path is optional and stripped internally. File content is immediately written to the PCK.

---

Error add_file_from_buffer(target_path: String, data: PackedByteArray, encrypt: bool = false) 

Adds the data to the current PCK package at the target_path internal path. The res:// prefix for target_path is optional and stripped internally. File content is immediately written to the PCK.

---

Error add_file_removal(target_path: String) 

Registers a file removal of the target_path internal path to the PCK. This is mainly used for patches. If the file at this path has been loaded from a previous PCK, it will be removed. The res:// prefix for target_path is optional and stripped internally.

---

Error flush(verbose: bool = false) 

Writes the file directory and closes the PCK. If verbose is true, a list of files added will be printed to the console for easier debugging.

Note: PCKPacker will automatically flush when it's freed, which happens when it goes out of scope or when it gets assigned with null. In C# the reference must be disposed after use, either with the using statement or by calling the Dispose method directly.

---

Error pck_start(pck_path: String, alignment: int = 32, key: String = "0000000000000000000000000000000000000000000000000000000000000000", encrypt_directory: bool = false) 

Creates a new PCK file at the file path pck_path. The .pck file extension isn't added automatically, so it should be part of pck_path (even though it's not required).
# Performance

Inherits: Object

Exposes performance-related data.

## Description

This class provides access to a number of different monitors related to performance, such as memory usage, draw calls, and FPS. These are the same as the values displayed in the Monitor tab in the editor's Debugger panel. By using the get_monitor() method of this class, you can access this data from your code.

You can add custom monitors using the add_custom_monitor() method. Custom monitors are available in Monitor tab in the editor's Debugger panel together with built-in monitors.

Note: Some of the built-in monitors are only available in debug mode and will always return 0 when used in a project exported in release mode.

Note: Some of the built-in monitors are not updated in real-time for performance reasons, so there may be a delay of up to 1 second between changes.

Note: Custom monitors do not support negative values. Negative values are clamped to 0.

## Methods

void | add_custom_monitor(id: StringName, callable: Callable, arguments: Array = [], type: MonitorType = 0)
Variant | get_custom_monitor(id: StringName)
Array[StringName] | get_custom_monitor_names()
PackedInt32Array | get_custom_monitor_types()
float | get_monitor(monitor: Monitor) const
int | get_monitor_modification_time()
bool | has_custom_monitor(id: StringName)
void | remove_custom_monitor(id: StringName)

---

## Enumerations

enum Monitor
Monitor TIME_FPS = 0

The number of frames rendered in the last second. This metric is only updated once per second, even if queried more often. Higher is better.

Monitor TIME_PROCESS = 1

Time it took to complete one frame, in seconds. Lower is better.

Monitor TIME_PHYSICS_PROCESS = 2

Time it took to complete one physics frame, in seconds. Lower is better.

Monitor TIME_NAVIGATION_PROCESS = 3

Time it took to complete one navigation step, in seconds. This includes navigation map updates as well as agent avoidance calculations. Lower is better.

Monitor MEMORY_STATIC = 4

Static memory currently used, in bytes. Not available in release builds. Lower is better.

Monitor MEMORY_STATIC_MAX = 5

Available static memory. Not available in release builds. Lower is better.

Monitor MEMORY_MESSAGE_BUFFER_MAX = 6

Largest amount of memory the message queue buffer has used, in bytes. The message queue is used for deferred functions calls and notifications. Lower is better.

Monitor OBJECT_COUNT = 7

Number of objects currently instantiated (including nodes). Lower is better.

Monitor OBJECT_RESOURCE_COUNT = 8

Number of resources currently used. Lower is better.

Monitor OBJECT_NODE_COUNT = 9

Number of nodes currently instantiated in the scene tree. This also includes the root node. Lower is better.

Monitor OBJECT_ORPHAN_NODE_COUNT = 10

Number of orphan nodes, i.e. nodes which are not parented to a node of the scene tree. Lower is better.

Note: This is only available in debug mode and will always return 0 when used in a project exported in release mode.

Monitor RENDER_TOTAL_OBJECTS_IN_FRAME = 11

The total number of objects in the last rendered frame. This metric doesn't include culled objects (either via hiding nodes, frustum culling or occlusion culling). Lower is better.

Monitor RENDER_TOTAL_PRIMITIVES_IN_FRAME = 12

The total number of vertices or indices rendered in the last rendered frame. This metric doesn't include primitives from culled objects (either via hiding nodes, frustum culling or occlusion culling). Due to the depth prepass and shadow passes, the number of primitives is always higher than the actual number of vertices in the scene (typically double or triple the original vertex count). Lower is better.

Monitor RENDER_TOTAL_DRAW_CALLS_IN_FRAME = 13

The total number of draw calls performed in the last rendered frame. This metric doesn't include culled objects (either via hiding nodes, frustum culling or occlusion culling), since they do not result in draw calls. Lower is better.

Monitor RENDER_VIDEO_MEM_USED = 14

The amount of video memory used (texture and vertex memory combined, in bytes). Since this metric also includes miscellaneous allocations, this value is always greater than the sum of RENDER_TEXTURE_MEM_USED and RENDER_BUFFER_MEM_USED. Lower is better.

Monitor RENDER_TEXTURE_MEM_USED = 15

The amount of texture memory used (in bytes). Lower is better.

Monitor RENDER_BUFFER_MEM_USED = 16

The amount of render buffer memory used (in bytes). Lower is better.

Monitor PHYSICS_2D_ACTIVE_OBJECTS = 17

Number of active RigidBody2D nodes in the game. Lower is better.

Monitor PHYSICS_2D_COLLISION_PAIRS = 18

Number of collision pairs in the 2D physics engine. Lower is better.

Monitor PHYSICS_2D_ISLAND_COUNT = 19

Number of islands in the 2D physics engine. Lower is better.

Monitor PHYSICS_3D_ACTIVE_OBJECTS = 20

Number of active RigidBody3D and VehicleBody3D nodes in the game. Lower is better.

Monitor PHYSICS_3D_COLLISION_PAIRS = 21

Number of collision pairs in the 3D physics engine. Lower is better.

Monitor PHYSICS_3D_ISLAND_COUNT = 22

Number of islands in the 3D physics engine. Lower is better.

Monitor AUDIO_OUTPUT_LATENCY = 23

Output latency of the AudioServer. Equivalent to calling AudioServer.get_output_latency(), it is not recommended to call this every frame.

Monitor NAVIGATION_ACTIVE_MAPS = 24

Number of active navigation maps in NavigationServer2D and NavigationServer3D. This also includes the empty default navigation maps created by World2D and World3D instances.

Monitor NAVIGATION_REGION_COUNT = 25

Number of active navigation regions in NavigationServer2D and NavigationServer3D.

Monitor NAVIGATION_AGENT_COUNT = 26

Number of active navigation agents processing avoidance in NavigationServer2D and NavigationServer3D.

Monitor NAVIGATION_LINK_COUNT = 27

Number of active navigation links in NavigationServer2D and NavigationServer3D.

Monitor NAVIGATION_POLYGON_COUNT = 28

Number of navigation mesh polygons in NavigationServer2D and NavigationServer3D.

Monitor NAVIGATION_EDGE_COUNT = 29

Number of navigation mesh polygon edges in NavigationServer2D and NavigationServer3D.

Monitor NAVIGATION_EDGE_MERGE_COUNT = 30

Number of navigation mesh polygon edges that were merged due to edge key overlap in NavigationServer2D and NavigationServer3D.

Monitor NAVIGATION_EDGE_CONNECTION_COUNT = 31

Number of polygon edges that are considered connected by edge proximity NavigationServer2D and NavigationServer3D.

Monitor NAVIGATION_EDGE_FREE_COUNT = 32

Number of navigation mesh polygon edges that could not be merged in NavigationServer2D and NavigationServer3D. The edges still may be connected by edge proximity or with links.

Monitor NAVIGATION_OBSTACLE_COUNT = 33

Number of active navigation obstacles in the NavigationServer2D and NavigationServer3D.

Monitor PIPELINE_COMPILATIONS_CANVAS = 34

Number of pipeline compilations that were triggered by the 2D canvas renderer.

Monitor PIPELINE_COMPILATIONS_MESH = 35

Number of pipeline compilations that were triggered by loading meshes. These compilations will show up as longer loading times the first time a user runs the game and the pipeline is required.

Monitor PIPELINE_COMPILATIONS_SURFACE = 36

Number of pipeline compilations that were triggered by building the surface cache before rendering the scene. These compilations will show up as a stutter when loading a scene the first time a user runs the game and the pipeline is required.

Monitor PIPELINE_COMPILATIONS_DRAW = 37

Number of pipeline compilations that were triggered while drawing the scene. These compilations will show up as stutters during gameplay the first time a user runs the game and the pipeline is required.

Monitor PIPELINE_COMPILATIONS_SPECIALIZATION = 38

Number of pipeline compilations that were triggered to optimize the current scene. These compilations are done in the background and should not cause any stutters whatsoever.

Monitor NAVIGATION_2D_ACTIVE_MAPS = 39

Number of active navigation maps in the NavigationServer2D. This also includes the empty default navigation maps created by World2D instances.

Monitor NAVIGATION_2D_REGION_COUNT = 40

Number of active navigation regions in the NavigationServer2D.

Monitor NAVIGATION_2D_AGENT_COUNT = 41

Number of active navigation agents processing avoidance in the NavigationServer2D.

Monitor NAVIGATION_2D_LINK_COUNT = 42

Number of active navigation links in the NavigationServer2D.

Monitor NAVIGATION_2D_POLYGON_COUNT = 43

Number of navigation mesh polygons in the NavigationServer2D.

Monitor NAVIGATION_2D_EDGE_COUNT = 44

Number of navigation mesh polygon edges in the NavigationServer2D.

Monitor NAVIGATION_2D_EDGE_MERGE_COUNT = 45

Number of navigation mesh polygon edges that were merged due to edge key overlap in the NavigationServer2D.

Monitor NAVIGATION_2D_EDGE_CONNECTION_COUNT = 46

Number of polygon edges that are considered connected by edge proximity NavigationServer2D.

Monitor NAVIGATION_2D_EDGE_FREE_COUNT = 47

Number of navigation mesh polygon edges that could not be merged in the NavigationServer2D. The edges still may be connected by edge proximity or with links.

Monitor NAVIGATION_2D_OBSTACLE_COUNT = 48

Number of active navigation obstacles in the NavigationServer2D.

Monitor NAVIGATION_3D_ACTIVE_MAPS = 49

Number of active navigation maps in the NavigationServer3D. This also includes the empty default navigation maps created by World3D instances.

Monitor NAVIGATION_3D_REGION_COUNT = 50

Number of active navigation regions in the NavigationServer3D.

Monitor NAVIGATION_3D_AGENT_COUNT = 51

Number of active navigation agents processing avoidance in the NavigationServer3D.

Monitor NAVIGATION_3D_LINK_COUNT = 52

Number of active navigation links in the NavigationServer3D.

Monitor NAVIGATION_3D_POLYGON_COUNT = 53

Number of navigation mesh polygons in the NavigationServer3D.

Monitor NAVIGATION_3D_EDGE_COUNT = 54

Number of navigation mesh polygon edges in the NavigationServer3D.

Monitor NAVIGATION_3D_EDGE_MERGE_COUNT = 55

Number of navigation mesh polygon edges that were merged due to edge key overlap in the NavigationServer3D.

Monitor NAVIGATION_3D_EDGE_CONNECTION_COUNT = 56

Number of polygon edges that are considered connected by edge proximity NavigationServer3D.

Monitor NAVIGATION_3D_EDGE_FREE_COUNT = 57

Number of navigation mesh polygon edges that could not be merged in the NavigationServer3D. The edges still may be connected by edge proximity or with links.

Monitor NAVIGATION_3D_OBSTACLE_COUNT = 58

Number of active navigation obstacles in the NavigationServer3D.

Monitor MONITOR_MAX = 59

Represents the size of the Monitor enum.

---

enum MonitorType
MonitorType MONITOR_TYPE_QUANTITY = 0

Monitor output is formatted as an integer value.

MonitorType MONITOR_TYPE_MEMORY = 1

Monitor output is formatted as computer memory. Submitted values should represent a number of bytes.

MonitorType MONITOR_TYPE_TIME = 2

Monitor output is formatted as time in milliseconds. Submitted values should represent a time in seconds (not milliseconds).

MonitorType MONITOR_TYPE_PERCENTAGE = 3

Monitor output is formatted as a percentage. Submitted values should represent a fractional value rather than the percentage directly, e.g. 0.5 for 50.00%.

---

## Method Descriptions

void add_custom_monitor(id: StringName, callable: Callable, arguments: Array = [], type: MonitorType = 0) 

Adds a custom monitor with the name id. You can specify the category of the monitor using slash delimiters in id (for example: "Game/NumberOfNPCs"). If there is more than one slash delimiter, then the default category is used. The default category is "Custom". Prints an error if given id is already present.

```
func _ready():
    var monitor_value = Callable(self, "get_monitor_value")
    # Adds monitor with name "MyName" to category "MyCategory".
    Performance.add_custom_monitor("MyCategory/MyMonitor", monitor_value)
    # Adds monitor with name "MyName" to category "Custom".
    # Note: "MyCategory/MyMonitor" and "MyMonitor" have same name but different IDs, so the code is valid.
    Performance.add_custom_monitor("MyMonitor", monitor_value)
    # Adds monitor with name "MyName" to category "Custom".
    # Note: "MyMonitor" and "Custom/MyMonitor" have same name and same category but different IDs, so the code is valid.
    Performance.add_custom_monitor("Custom/MyMonitor", monitor_value)
    # Adds monitor with name "MyCategoryOne/MyCategoryTwo/MyMonitor" to category "Custom".
    Performance.add_custom_monitor("MyCategoryOne/MyCategoryTwo/MyMonitor", monitor_value)
func get_monitor_value():
    return randi() % 25
```

```
public override void _Ready()
{
    var monitorValue = new Callable(this, MethodName.GetMonitorValue);
    // Adds monitor with name "MyName" to category "MyCategory".
    Performance.AddCustomMonitor("MyCategory/MyMonitor", monitorValue);
    // Adds monitor with name "MyName" to category "Custom".
    // Note: "MyCategory/MyMonitor" and "MyMonitor" have same name but different ids so the code is valid.
    Performance.AddCustomMonitor("MyMonitor", monitorValue);
    // Adds monitor with name "MyName" to category "Custom".
    // Note: "MyMonitor" and "Custom/MyMonitor" have same name and same category but different ids so the code is valid.
    Performance.AddCustomMonitor("Custom/MyMonitor", monitorValue);
    // Adds monitor with name "MyCategoryOne/MyCategoryTwo/MyMonitor" to category "Custom".
    Performance.AddCustomMonitor("MyCategoryOne/MyCategoryTwo/MyMonitor", monitorValue);
}
public int GetMonitorValue()
{
    return GD.Randi() % 25;
}
```

The debugger calls the callable to get the value of custom monitor. The callable must return a zero or positive integer or floating-point number.

Callables are called with arguments supplied in argument array.

---

Variant get_custom_monitor(id: StringName) 

Returns the value of custom monitor with given id. The callable is called to get the value of custom monitor. See also has_custom_monitor(). Prints an error if the given id is absent.

---

Array[StringName] get_custom_monitor_names() 

Returns the names of active custom monitors in an Array.

---

PackedInt32Array get_custom_monitor_types() 

Returns the MonitorType values of active custom monitors in an Array.

---

float get_monitor(monitor: Monitor) const 

Returns the value of one of the available built-in monitors. You should provide one of the Monitor constants as the argument, like this:

```
print(Performance.get_monitor(Performance.TIME_FPS)) # Prints the FPS to the console.
```

```
GD.Print(Performance.GetMonitor(Performance.Monitor.TimeFps)); // Prints the FPS to the console.
```

See get_custom_monitor() to query custom performance monitors' values.

---

int get_monitor_modification_time() 

Returns the last tick in which custom monitor was added/removed (in microseconds since the engine started). This is set to Time.get_ticks_usec() when the monitor is updated.

---

bool has_custom_monitor(id: StringName) 

Returns true if custom monitor with the given id is present, false otherwise.

---

void remove_custom_monitor(id: StringName) 

Removes the custom monitor with given id. Prints an error if the given id is already absent.
# PhysicsDirectBodyState2D

Inherits: Object

Inherited By: PhysicsDirectBodyState2DExtension

Provides direct access to a physics body in the PhysicsServer2D.

## Description

Provides direct access to a physics body in the PhysicsServer2D, allowing safe changes to physics properties. This object is passed via the direct state callback of RigidBody2D, and is intended for changing the direct state of that body. See RigidBody2D._integrate_forces().

## Tutorials

- Physics introduction
- Ray-casting

## Properties

float | angular_velocity
Vector2 | center_of_mass
Vector2 | center_of_mass_local
int | collision_layer
int | collision_mask
float | inverse_inertia
float | inverse_mass
Vector2 | linear_velocity
bool | sleeping
float | step
float | total_angular_damp
Vector2 | total_gravity
float | total_linear_damp
Transform2D | transform

## Methods

void | add_constant_central_force(force: Vector2 = Vector2(0, 0))
void | add_constant_force(force: Vector2, position: Vector2 = Vector2(0, 0))
void | add_constant_torque(torque: float)
void | apply_central_force(force: Vector2 = Vector2(0, 0))
void | apply_central_impulse(impulse: Vector2)
void | apply_force(force: Vector2, position: Vector2 = Vector2(0, 0))
void | apply_impulse(impulse: Vector2, position: Vector2 = Vector2(0, 0))
void | apply_torque(torque: float)
void | apply_torque_impulse(impulse: float)
Vector2 | get_constant_force() const
float | get_constant_torque() const
RID | get_contact_collider(contact_idx: int) const
int | get_contact_collider_id(contact_idx: int) const
Object | get_contact_collider_object(contact_idx: int) const
Vector2 | get_contact_collider_position(contact_idx: int) const
int | get_contact_collider_shape(contact_idx: int) const
Vector2 | get_contact_collider_velocity_at_position(contact_idx: int) const
int | get_contact_count() const
Vector2 | get_contact_impulse(contact_idx: int) const
Vector2 | get_contact_local_normal(contact_idx: int) const
Vector2 | get_contact_local_position(contact_idx: int) const
int | get_contact_local_shape(contact_idx: int) const
Vector2 | get_contact_local_velocity_at_position(contact_idx: int) const
PhysicsDirectSpaceState2D | get_space_state()
Vector2 | get_velocity_at_local_position(local_position: Vector2) const
void | integrate_forces()
void | set_constant_force(force: Vector2)
void | set_constant_torque(torque: float)

---

## Property Descriptions

float angular_velocity 

- void set_angular_velocity(value: float)
- float get_angular_velocity()

The body's rotational velocity in radians per second.

---

Vector2 center_of_mass 

- Vector2 get_center_of_mass()

The body's center of mass position relative to the body's center in the global coordinate system.

---

Vector2 center_of_mass_local 

- Vector2 get_center_of_mass_local()

The body's center of mass position in the body's local coordinate system.

---

int collision_layer 

- void set_collision_layer(value: int)
- int get_collision_layer()

The body's collision layer.

---

int collision_mask 

- void set_collision_mask(value: int)
- int get_collision_mask()

The body's collision mask.

---

float inverse_inertia 

- float get_inverse_inertia()

The inverse of the inertia of the body.

---

float inverse_mass 

- float get_inverse_mass()

The inverse of the mass of the body.

---

Vector2 linear_velocity 

- void set_linear_velocity(value: Vector2)
- Vector2 get_linear_velocity()

The body's linear velocity in pixels per second.

---

bool sleeping 

- void set_sleep_state(value: bool)
- bool is_sleeping()

If true, this body is currently sleeping (not active).

---

float step 

- float get_step()

The timestep (delta) used for the simulation.

---

float total_angular_damp 

- float get_total_angular_damp()

The rate at which the body stops rotating, if there are not any other forces moving it.

---

Vector2 total_gravity 

- Vector2 get_total_gravity()

The total gravity vector being currently applied to this body.

---

float total_linear_damp 

- float get_total_linear_damp()

The rate at which the body stops moving, if there are not any other forces moving it.

---

Transform2D transform 

- void set_transform(value: Transform2D)
- Transform2D get_transform()

The body's transformation matrix.

---

## Method Descriptions

void add_constant_central_force(force: Vector2 = Vector2(0, 0)) 

Adds a constant directional force without affecting rotation that keeps being applied over time until cleared with constant_force = Vector2(0, 0).

This is equivalent to using add_constant_force() at the body's center of mass.

---

void add_constant_force(force: Vector2, position: Vector2 = Vector2(0, 0)) 

Adds a constant positioned force to the body that keeps being applied over time until cleared with constant_force = Vector2(0, 0).

position is the offset from the body origin in global coordinates.

---

void add_constant_torque(torque: float) 

Adds a constant rotational force without affecting position that keeps being applied over time until cleared with constant_torque = 0.

---

void apply_central_force(force: Vector2 = Vector2(0, 0)) 

Applies a directional force without affecting rotation. A force is time dependent and meant to be applied every physics update.

This is equivalent to using apply_force() at the body's center of mass.

---

void apply_central_impulse(impulse: Vector2) 

Applies a directional impulse without affecting rotation.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

This is equivalent to using apply_impulse() at the body's center of mass.

---

void apply_force(force: Vector2, position: Vector2 = Vector2(0, 0)) 

Applies a positioned force to the body. A force is time dependent and meant to be applied every physics update.

position is the offset from the body origin in global coordinates.

---

void apply_impulse(impulse: Vector2, position: Vector2 = Vector2(0, 0)) 

Applies a positioned impulse to the body.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

position is the offset from the body origin in global coordinates.

---

void apply_torque(torque: float) 

Applies a rotational force without affecting position. A force is time dependent and meant to be applied every physics update.

Note: inverse_inertia is required for this to work. To have inverse_inertia, an active CollisionShape2D must be a child of the node, or you can manually set inverse_inertia.

---

void apply_torque_impulse(impulse: float) 

Applies a rotational impulse to the body without affecting the position.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

Note: inverse_inertia is required for this to work. To have inverse_inertia, an active CollisionShape2D must be a child of the node, or you can manually set inverse_inertia.

---

Vector2 get_constant_force() const 

Returns the body's total constant positional forces applied during each physics update.

See add_constant_force() and add_constant_central_force().

---

float get_constant_torque() const 

Returns the body's total constant rotational forces applied during each physics update.

See add_constant_torque().

---

RID get_contact_collider(contact_idx: int) const 

Returns the collider's RID.

---

int get_contact_collider_id(contact_idx: int) const 

Returns the collider's object id.

---

Object get_contact_collider_object(contact_idx: int) const 

Returns the collider object. This depends on how it was created (will return a scene node if such was used to create it).

---

Vector2 get_contact_collider_position(contact_idx: int) const 

Returns the position of the contact point on the collider in the global coordinate system.

---

int get_contact_collider_shape(contact_idx: int) const 

Returns the collider's shape index.

---

Vector2 get_contact_collider_velocity_at_position(contact_idx: int) const 

Returns the velocity vector at the collider's contact point.

---

int get_contact_count() const 

Returns the number of contacts this body has with other bodies.

Note: By default, this returns 0 unless bodies are configured to monitor contacts. See RigidBody2D.contact_monitor.

---

Vector2 get_contact_impulse(contact_idx: int) const 

Returns the impulse created by the contact.

---

Vector2 get_contact_local_normal(contact_idx: int) const 

Returns the local normal at the contact point.

---

Vector2 get_contact_local_position(contact_idx: int) const 

Returns the position of the contact point on the body in the global coordinate system.

---

int get_contact_local_shape(contact_idx: int) const 

Returns the local shape index of the collision.

---

Vector2 get_contact_local_velocity_at_position(contact_idx: int) const 

Returns the velocity vector at the body's contact point.

---

PhysicsDirectSpaceState2D get_space_state() 

Returns the current state of the space, useful for queries.

---

Vector2 get_velocity_at_local_position(local_position: Vector2) const 

Returns the body's velocity at the given relative position.

local_position is the offset from the body origin in global coordinates.

---

void integrate_forces() 

Updates the body's linear and angular velocity by applying gravity and damping for the equivalent of one physics tick.

---

void set_constant_force(force: Vector2) 

Sets the body's total constant positional forces applied during each physics update.

See add_constant_force() and add_constant_central_force().

---

void set_constant_torque(torque: float) 

Sets the body's total constant rotational forces applied during each physics update.

See add_constant_torque().
# PhysicsDirectBodyState2DExtension

Inherits: PhysicsDirectBodyState2D < Object

Provides virtual methods that can be overridden to create custom PhysicsDirectBodyState2D implementations.

## Description

This class extends PhysicsDirectBodyState2D by providing additional virtual methods that can be overridden. When these methods are overridden, they will be called instead of the internal methods of the physics server.

Intended for use with GDExtension to create custom implementations of PhysicsDirectBodyState2D.

## Methods

void | _add_constant_central_force(force: Vector2) virtual required
void | _add_constant_force(force: Vector2, position: Vector2) virtual required
void | _add_constant_torque(torque: float) virtual required
void | _apply_central_force(force: Vector2) virtual required
void | _apply_central_impulse(impulse: Vector2) virtual required
void | _apply_force(force: Vector2, position: Vector2) virtual required
void | _apply_impulse(impulse: Vector2, position: Vector2) virtual required
void | _apply_torque(torque: float) virtual required
void | _apply_torque_impulse(impulse: float) virtual required
float | _get_angular_velocity() virtual required const
Vector2 | _get_center_of_mass() virtual required const
Vector2 | _get_center_of_mass_local() virtual required const
int | _get_collision_layer() virtual required const
int | _get_collision_mask() virtual required const
Vector2 | _get_constant_force() virtual required const
float | _get_constant_torque() virtual required const
RID | _get_contact_collider(contact_idx: int) virtual required const
int | _get_contact_collider_id(contact_idx: int) virtual required const
Object | _get_contact_collider_object(contact_idx: int) virtual required const
Vector2 | _get_contact_collider_position(contact_idx: int) virtual required const
int | _get_contact_collider_shape(contact_idx: int) virtual required const
Vector2 | _get_contact_collider_velocity_at_position(contact_idx: int) virtual required const
int | _get_contact_count() virtual required const
Vector2 | _get_contact_impulse(contact_idx: int) virtual required const
Vector2 | _get_contact_local_normal(contact_idx: int) virtual required const
Vector2 | _get_contact_local_position(contact_idx: int) virtual required const
int | _get_contact_local_shape(contact_idx: int) virtual required const
Vector2 | _get_contact_local_velocity_at_position(contact_idx: int) virtual required const
float | _get_inverse_inertia() virtual required const
float | _get_inverse_mass() virtual required const
Vector2 | _get_linear_velocity() virtual required const
PhysicsDirectSpaceState2D | _get_space_state() virtual required
float | _get_step() virtual required const
float | _get_total_angular_damp() virtual required const
Vector2 | _get_total_gravity() virtual required const
float | _get_total_linear_damp() virtual required const
Transform2D | _get_transform() virtual required const
Vector2 | _get_velocity_at_local_position(local_position: Vector2) virtual required const
void | _integrate_forces() virtual required
bool | _is_sleeping() virtual required const
void | _set_angular_velocity(velocity: float) virtual required
void | _set_collision_layer(layer: int) virtual required
void | _set_collision_mask(mask: int) virtual required
void | _set_constant_force(force: Vector2) virtual required
void | _set_constant_torque(torque: float) virtual required
void | _set_linear_velocity(velocity: Vector2) virtual required
void | _set_sleep_state(enabled: bool) virtual required
void | _set_transform(transform: Transform2D) virtual required

---

## Method Descriptions

void _add_constant_central_force(force: Vector2) virtual required 

Overridable version of PhysicsDirectBodyState2D.add_constant_central_force().

---

void _add_constant_force(force: Vector2, position: Vector2) virtual required 

Overridable version of PhysicsDirectBodyState2D.add_constant_force().

---

void _add_constant_torque(torque: float) virtual required 

Overridable version of PhysicsDirectBodyState2D.add_constant_torque().

---

void _apply_central_force(force: Vector2) virtual required 

Overridable version of PhysicsDirectBodyState2D.apply_central_force().

---

void _apply_central_impulse(impulse: Vector2) virtual required 

Overridable version of PhysicsDirectBodyState2D.apply_central_impulse().

---

void _apply_force(force: Vector2, position: Vector2) virtual required 

Overridable version of PhysicsDirectBodyState2D.apply_force().

---

void _apply_impulse(impulse: Vector2, position: Vector2) virtual required 

Overridable version of PhysicsDirectBodyState2D.apply_impulse().

---

void _apply_torque(torque: float) virtual required 

Overridable version of PhysicsDirectBodyState2D.apply_torque().

---

void _apply_torque_impulse(impulse: float) virtual required 

Overridable version of PhysicsDirectBodyState2D.apply_torque_impulse().

---

float _get_angular_velocity() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.angular_velocity and its respective getter.

---

Vector2 _get_center_of_mass() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.center_of_mass and its respective getter.

---

Vector2 _get_center_of_mass_local() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.center_of_mass_local and its respective getter.

---

int _get_collision_layer() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_collision_mask() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector2 _get_constant_force() virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_constant_force().

---

float _get_constant_torque() virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_constant_torque().

---

RID _get_contact_collider(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_collider().

---

int _get_contact_collider_id(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_collider_id().

---

Object _get_contact_collider_object(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_collider_object().

---

Vector2 _get_contact_collider_position(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_collider_position().

---

int _get_contact_collider_shape(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_collider_shape().

---

Vector2 _get_contact_collider_velocity_at_position(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_collider_velocity_at_position().

---

int _get_contact_count() virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_count().

---

Vector2 _get_contact_impulse(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_impulse().

---

Vector2 _get_contact_local_normal(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_local_normal().

---

Vector2 _get_contact_local_position(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_local_position().

---

int _get_contact_local_shape(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_local_shape().

---

Vector2 _get_contact_local_velocity_at_position(contact_idx: int) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_contact_local_velocity_at_position().

---

float _get_inverse_inertia() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.inverse_inertia and its respective getter.

---

float _get_inverse_mass() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.inverse_mass and its respective getter.

---

Vector2 _get_linear_velocity() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.linear_velocity and its respective getter.

---

PhysicsDirectSpaceState2D _get_space_state() virtual required 

Overridable version of PhysicsDirectBodyState2D.get_space_state().

---

float _get_step() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.step and its respective getter.

---

float _get_total_angular_damp() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.total_angular_damp and its respective getter.

---

Vector2 _get_total_gravity() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.total_gravity and its respective getter.

---

float _get_total_linear_damp() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.total_linear_damp and its respective getter.

---

Transform2D _get_transform() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.transform and its respective getter.

---

Vector2 _get_velocity_at_local_position(local_position: Vector2) virtual required const 

Overridable version of PhysicsDirectBodyState2D.get_velocity_at_local_position().

---

void _integrate_forces() virtual required 

Overridable version of PhysicsDirectBodyState2D.integrate_forces().

---

bool _is_sleeping() virtual required const 

Implement to override the behavior of PhysicsDirectBodyState2D.sleeping and its respective getter.

---

void _set_angular_velocity(velocity: float) virtual required 

Implement to override the behavior of PhysicsDirectBodyState2D.angular_velocity and its respective setter.

---

void _set_collision_layer(layer: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_collision_mask(mask: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_constant_force(force: Vector2) virtual required 

Overridable version of PhysicsDirectBodyState2D.set_constant_force().

---

void _set_constant_torque(torque: float) virtual required 

Overridable version of PhysicsDirectBodyState2D.set_constant_torque().

---

void _set_linear_velocity(velocity: Vector2) virtual required 

Implement to override the behavior of PhysicsDirectBodyState2D.linear_velocity and its respective setter.

---

void _set_sleep_state(enabled: bool) virtual required 

Implement to override the behavior of PhysicsDirectBodyState2D.sleeping and its respective setter.

---

void _set_transform(transform: Transform2D) virtual required 

Implement to override the behavior of PhysicsDirectBodyState2D.transform and its respective setter.
# PhysicsDirectBodyState3D

Inherits: Object

Inherited By: PhysicsDirectBodyState3DExtension

Provides direct access to a physics body in the PhysicsServer3D.

## Description

Provides direct access to a physics body in the PhysicsServer3D, allowing safe changes to physics properties. This object is passed via the direct state callback of RigidBody3D, and is intended for changing the direct state of that body. See RigidBody3D._integrate_forces().

## Tutorials

- Physics introduction
- Ray-casting

## Properties

Vector3 | angular_velocity
Vector3 | center_of_mass
Vector3 | center_of_mass_local
int | collision_layer
int | collision_mask
Vector3 | inverse_inertia
Basis | inverse_inertia_tensor
float | inverse_mass
Vector3 | linear_velocity
Basis | principal_inertia_axes
bool | sleeping
float | step
float | total_angular_damp
Vector3 | total_gravity
float | total_linear_damp
Transform3D | transform

## Methods

void | add_constant_central_force(force: Vector3 = Vector3(0, 0, 0))
void | add_constant_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | add_constant_torque(torque: Vector3)
void | apply_central_force(force: Vector3 = Vector3(0, 0, 0))
void | apply_central_impulse(impulse: Vector3 = Vector3(0, 0, 0))
void | apply_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | apply_impulse(impulse: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | apply_torque(torque: Vector3)
void | apply_torque_impulse(impulse: Vector3)
Vector3 | get_constant_force() const
Vector3 | get_constant_torque() const
RID | get_contact_collider(contact_idx: int) const
int | get_contact_collider_id(contact_idx: int) const
Object | get_contact_collider_object(contact_idx: int) const
Vector3 | get_contact_collider_position(contact_idx: int) const
int | get_contact_collider_shape(contact_idx: int) const
Vector3 | get_contact_collider_velocity_at_position(contact_idx: int) const
int | get_contact_count() const
Vector3 | get_contact_impulse(contact_idx: int) const
Vector3 | get_contact_local_normal(contact_idx: int) const
Vector3 | get_contact_local_position(contact_idx: int) const
int | get_contact_local_shape(contact_idx: int) const
Vector3 | get_contact_local_velocity_at_position(contact_idx: int) const
PhysicsDirectSpaceState3D | get_space_state()
Vector3 | get_velocity_at_local_position(local_position: Vector3) const
void | integrate_forces()
void | set_constant_force(force: Vector3)
void | set_constant_torque(torque: Vector3)

---

## Property Descriptions

Vector3 angular_velocity 

- void set_angular_velocity(value: Vector3)
- Vector3 get_angular_velocity()

The body's rotational velocity in radians per second.

---

Vector3 center_of_mass 

- Vector3 get_center_of_mass()

The body's center of mass position relative to the body's center in the global coordinate system.

---

Vector3 center_of_mass_local 

- Vector3 get_center_of_mass_local()

The body's center of mass position in the body's local coordinate system.

---

int collision_layer 

- void set_collision_layer(value: int)
- int get_collision_layer()

The body's collision layer.

---

int collision_mask 

- void set_collision_mask(value: int)
- int get_collision_mask()

The body's collision mask.

---

Vector3 inverse_inertia 

- Vector3 get_inverse_inertia()

The inverse of the inertia of the body.

---

Basis inverse_inertia_tensor 

- Basis get_inverse_inertia_tensor()

The inverse of the inertia tensor of the body.

---

float inverse_mass 

- float get_inverse_mass()

The inverse of the mass of the body.

---

Vector3 linear_velocity 

- void set_linear_velocity(value: Vector3)
- Vector3 get_linear_velocity()

The body's linear velocity in units per second.

---

Basis principal_inertia_axes 

- Basis get_principal_inertia_axes()

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool sleeping 

- void set_sleep_state(value: bool)
- bool is_sleeping()

If true, this body is currently sleeping (not active).

---

float step 

- float get_step()

The timestep (delta) used for the simulation.

---

float total_angular_damp 

- float get_total_angular_damp()

The rate at which the body stops rotating, if there are not any other forces moving it.

---

Vector3 total_gravity 

- Vector3 get_total_gravity()

The total gravity vector being currently applied to this body.

---

float total_linear_damp 

- float get_total_linear_damp()

The rate at which the body stops moving, if there are not any other forces moving it.

---

Transform3D transform 

- void set_transform(value: Transform3D)
- Transform3D get_transform()

The body's transformation matrix.

---

## Method Descriptions

void add_constant_central_force(force: Vector3 = Vector3(0, 0, 0)) 

Adds a constant directional force without affecting rotation that keeps being applied over time until cleared with constant_force = Vector3(0, 0, 0).

This is equivalent to using add_constant_force() at the body's center of mass.

---

void add_constant_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Adds a constant positioned force to the body that keeps being applied over time until cleared with constant_force = Vector3(0, 0, 0).

position is the offset from the body origin in global coordinates.

---

void add_constant_torque(torque: Vector3) 

Adds a constant rotational force without affecting position that keeps being applied over time until cleared with constant_torque = Vector3(0, 0, 0).

---

void apply_central_force(force: Vector3 = Vector3(0, 0, 0)) 

Applies a directional force without affecting rotation. A force is time dependent and meant to be applied every physics update.

This is equivalent to using apply_force() at the body's center of mass.

---

void apply_central_impulse(impulse: Vector3 = Vector3(0, 0, 0)) 

Applies a directional impulse without affecting rotation.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

This is equivalent to using apply_impulse() at the body's center of mass.

---

void apply_force(force: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Applies a positioned force to the body. A force is time dependent and meant to be applied every physics update.

position is the offset from the body origin in global coordinates.

---

void apply_impulse(impulse: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Applies a positioned impulse to the body.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

position is the offset from the body origin in global coordinates.

---

void apply_torque(torque: Vector3) 

Applies a rotational force without affecting position. A force is time dependent and meant to be applied every physics update.

Note: inverse_inertia is required for this to work. To have inverse_inertia, an active CollisionShape3D must be a child of the node, or you can manually set inverse_inertia.

---

void apply_torque_impulse(impulse: Vector3) 

Applies a rotational impulse to the body without affecting the position.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

Note: inverse_inertia is required for this to work. To have inverse_inertia, an active CollisionShape3D must be a child of the node, or you can manually set inverse_inertia.

---

Vector3 get_constant_force() const 

Returns the body's total constant positional forces applied during each physics update.

See add_constant_force() and add_constant_central_force().

---

Vector3 get_constant_torque() const 

Returns the body's total constant rotational forces applied during each physics update.

See add_constant_torque().

---

RID get_contact_collider(contact_idx: int) const 

Returns the collider's RID.

---

int get_contact_collider_id(contact_idx: int) const 

Returns the collider's object id.

---

Object get_contact_collider_object(contact_idx: int) const 

Returns the collider object.

---

Vector3 get_contact_collider_position(contact_idx: int) const 

Returns the position of the contact point on the collider in the global coordinate system.

---

int get_contact_collider_shape(contact_idx: int) const 

Returns the collider's shape index.

---

Vector3 get_contact_collider_velocity_at_position(contact_idx: int) const 

Returns the linear velocity vector at the collider's contact point.

---

int get_contact_count() const 

Returns the number of contacts this body has with other bodies.

Note: By default, this returns 0 unless bodies are configured to monitor contacts. See RigidBody3D.contact_monitor.

---

Vector3 get_contact_impulse(contact_idx: int) const 

Impulse created by the contact.

---

Vector3 get_contact_local_normal(contact_idx: int) const 

Returns the local normal at the contact point.

---

Vector3 get_contact_local_position(contact_idx: int) const 

Returns the position of the contact point on the body in the global coordinate system.

---

int get_contact_local_shape(contact_idx: int) const 

Returns the local shape index of the collision.

---

Vector3 get_contact_local_velocity_at_position(contact_idx: int) const 

Returns the linear velocity vector at the body's contact point.

---

PhysicsDirectSpaceState3D get_space_state() 

Returns the current state of the space, useful for queries.

---

Vector3 get_velocity_at_local_position(local_position: Vector3) const 

Returns the body's velocity at the given relative position.

local_position is the offset from the body origin in global coordinates.

---

void integrate_forces() 

Updates the body's linear and angular velocity by applying gravity and damping for the equivalent of one physics tick.

---

void set_constant_force(force: Vector3) 

Sets the body's total constant positional forces applied during each physics update.

See add_constant_force() and add_constant_central_force().

---

void set_constant_torque(torque: Vector3) 

Sets the body's total constant rotational forces applied during each physics update.

See add_constant_torque().
# PhysicsDirectBodyState3DExtension

Inherits: PhysicsDirectBodyState3D < Object

Provides virtual methods that can be overridden to create custom PhysicsDirectBodyState3D implementations.

## Description

This class extends PhysicsDirectBodyState3D by providing additional virtual methods that can be overridden. When these methods are overridden, they will be called instead of the internal methods of the physics server.

Intended for use with GDExtension to create custom implementations of PhysicsDirectBodyState3D.

## Methods

void | _add_constant_central_force(force: Vector3) virtual required
void | _add_constant_force(force: Vector3, position: Vector3) virtual required
void | _add_constant_torque(torque: Vector3) virtual required
void | _apply_central_force(force: Vector3) virtual required
void | _apply_central_impulse(impulse: Vector3) virtual required
void | _apply_force(force: Vector3, position: Vector3) virtual required
void | _apply_impulse(impulse: Vector3, position: Vector3) virtual required
void | _apply_torque(torque: Vector3) virtual required
void | _apply_torque_impulse(impulse: Vector3) virtual required
Vector3 | _get_angular_velocity() virtual required const
Vector3 | _get_center_of_mass() virtual required const
Vector3 | _get_center_of_mass_local() virtual required const
int | _get_collision_layer() virtual required const
int | _get_collision_mask() virtual required const
Vector3 | _get_constant_force() virtual required const
Vector3 | _get_constant_torque() virtual required const
RID | _get_contact_collider(contact_idx: int) virtual required const
int | _get_contact_collider_id(contact_idx: int) virtual required const
Object | _get_contact_collider_object(contact_idx: int) virtual required const
Vector3 | _get_contact_collider_position(contact_idx: int) virtual required const
int | _get_contact_collider_shape(contact_idx: int) virtual required const
Vector3 | _get_contact_collider_velocity_at_position(contact_idx: int) virtual required const
int | _get_contact_count() virtual required const
Vector3 | _get_contact_impulse(contact_idx: int) virtual required const
Vector3 | _get_contact_local_normal(contact_idx: int) virtual required const
Vector3 | _get_contact_local_position(contact_idx: int) virtual required const
int | _get_contact_local_shape(contact_idx: int) virtual required const
Vector3 | _get_contact_local_velocity_at_position(contact_idx: int) virtual required const
Vector3 | _get_inverse_inertia() virtual required const
Basis | _get_inverse_inertia_tensor() virtual required const
float | _get_inverse_mass() virtual required const
Vector3 | _get_linear_velocity() virtual required const
Basis | _get_principal_inertia_axes() virtual required const
PhysicsDirectSpaceState3D | _get_space_state() virtual required
float | _get_step() virtual required const
float | _get_total_angular_damp() virtual required const
Vector3 | _get_total_gravity() virtual required const
float | _get_total_linear_damp() virtual required const
Transform3D | _get_transform() virtual required const
Vector3 | _get_velocity_at_local_position(local_position: Vector3) virtual required const
void | _integrate_forces() virtual required
bool | _is_sleeping() virtual required const
void | _set_angular_velocity(velocity: Vector3) virtual required
void | _set_collision_layer(layer: int) virtual required
void | _set_collision_mask(mask: int) virtual required
void | _set_constant_force(force: Vector3) virtual required
void | _set_constant_torque(torque: Vector3) virtual required
void | _set_linear_velocity(velocity: Vector3) virtual required
void | _set_sleep_state(enabled: bool) virtual required
void | _set_transform(transform: Transform3D) virtual required

---

## Method Descriptions

void _add_constant_central_force(force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _add_constant_force(force: Vector3, position: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _add_constant_torque(torque: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _apply_central_force(force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _apply_central_impulse(impulse: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _apply_force(force: Vector3, position: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _apply_impulse(impulse: Vector3, position: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _apply_torque(torque: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _apply_torque_impulse(impulse: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_angular_velocity() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_center_of_mass() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_center_of_mass_local() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_collision_layer() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_collision_mask() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_constant_force() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_constant_torque() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _get_contact_collider(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_contact_collider_id(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Object _get_contact_collider_object(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_contact_collider_position(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_contact_collider_shape(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_contact_collider_velocity_at_position(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_contact_count() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_contact_impulse(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_contact_local_normal(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_contact_local_position(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_contact_local_shape(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_contact_local_velocity_at_position(contact_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_inverse_inertia() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Basis _get_inverse_inertia_tensor() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _get_inverse_mass() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_linear_velocity() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Basis _get_principal_inertia_axes() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PhysicsDirectSpaceState3D _get_space_state() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _get_step() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _get_total_angular_damp() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_total_gravity() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _get_total_linear_damp() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Transform3D _get_transform() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_velocity_at_local_position(local_position: Vector3) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _integrate_forces() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_sleeping() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_angular_velocity(velocity: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_collision_layer(layer: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_collision_mask(mask: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_constant_force(force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_constant_torque(torque: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_linear_velocity(velocity: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_sleep_state(enabled: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_transform(transform: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# PhysicsDirectSpaceState2D

Inherits: Object

Inherited By: PhysicsDirectSpaceState2DExtension

Provides direct access to a physics space in the PhysicsServer2D.

## Description

Provides direct access to a physics space in the PhysicsServer2D. It's used mainly to do queries against objects and areas residing in a given space.

Note: This class is not meant to be instantiated directly. Use World2D.direct_space_state to get the world's physics 2D space state.

## Tutorials

- Physics introduction
- Ray-casting

## Methods

PackedFloat32Array | cast_motion(parameters: PhysicsShapeQueryParameters2D)
Array[Vector2] | collide_shape(parameters: PhysicsShapeQueryParameters2D, max_results: int = 32)
Dictionary | get_rest_info(parameters: PhysicsShapeQueryParameters2D)
Array[Dictionary] | intersect_point(parameters: PhysicsPointQueryParameters2D, max_results: int = 32)
Dictionary | intersect_ray(parameters: PhysicsRayQueryParameters2D)
Array[Dictionary] | intersect_shape(parameters: PhysicsShapeQueryParameters2D, max_results: int = 32)

---

## Method Descriptions

PackedFloat32Array cast_motion(parameters: PhysicsShapeQueryParameters2D) 

Checks how far a Shape2D can move without colliding. All the parameters for the query, including the shape and the motion, are supplied through a PhysicsShapeQueryParameters2D object.

Returns an array with the safe and unsafe proportions (between 0 and 1) of the motion. The safe proportion is the maximum fraction of the motion that can be made without a collision. The unsafe proportion is the minimum fraction of the distance that must be moved for a collision. If no collision is detected a result of [1.0, 1.0] will be returned.

Note: Any Shape2Ds that the shape is already colliding with e.g. inside of, will be ignored. Use collide_shape() to determine the Shape2Ds that the shape is already colliding with.

---

Array[Vector2] collide_shape(parameters: PhysicsShapeQueryParameters2D, max_results: int = 32) 

Checks the intersections of a shape, given through a PhysicsShapeQueryParameters2D object, against the space. The resulting array contains a list of points where the shape intersects another. Like with intersect_shape(), the number of returned results can be limited to save processing time.

Returned points are a list of pairs of contact points. For each pair the first one is in the shape passed in PhysicsShapeQueryParameters2D object, second one is in the collided shape from the physics space.

---

Dictionary get_rest_info(parameters: PhysicsShapeQueryParameters2D) 

Checks the intersections of a shape, given through a PhysicsShapeQueryParameters2D object, against the space. If it collides with more than one shape, the nearest one is selected. The returned object is a dictionary containing the following fields:

collider_id: The colliding object's ID.

linear_velocity: The colliding object's velocity Vector2. If the object is an Area2D, the result is (0, 0).

normal: The collision normal of the query shape at the intersection point, pointing away from the intersecting object.

point: The intersection point.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

If the shape did not intersect anything, then an empty dictionary is returned instead.

---

Array[Dictionary] intersect_point(parameters: PhysicsPointQueryParameters2D, max_results: int = 32) 

Checks whether a point is inside any solid shape. Position and other parameters are defined through PhysicsPointQueryParameters2D. The shapes the point is inside of are returned in an array containing dictionaries with the following fields:

collider: The colliding object.

collider_id: The colliding object's ID.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

The number of intersections can be limited with the max_results parameter, to reduce the processing time.

Note: ConcavePolygonShape2Ds and CollisionPolygon2Ds in Segments build mode are not solid shapes. Therefore, they will not be detected.

---

Dictionary intersect_ray(parameters: PhysicsRayQueryParameters2D) 

Intersects a ray in a given space. Ray position and other parameters are defined through PhysicsRayQueryParameters2D. The returned object is a dictionary with the following fields:

collider: The colliding object.

collider_id: The colliding object's ID.

normal: The object's surface normal at the intersection point, or Vector2(0, 0) if the ray starts inside the shape and PhysicsRayQueryParameters2D.hit_from_inside is true.

position: The intersection point.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

If the ray did not intersect anything, then an empty dictionary is returned instead.

---

Array[Dictionary] intersect_shape(parameters: PhysicsShapeQueryParameters2D, max_results: int = 32) 

Checks the intersections of a shape, given through a PhysicsShapeQueryParameters2D object, against the space. The intersected shapes are returned in an array containing dictionaries with the following fields:

collider: The colliding object.

collider_id: The colliding object's ID.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

The number of intersections can be limited with the max_results parameter, to reduce the processing time.
# PhysicsDirectSpaceState2DExtension

Inherits: PhysicsDirectSpaceState2D < Object

Provides virtual methods that can be overridden to create custom PhysicsDirectSpaceState2D implementations.

## Description

This class extends PhysicsDirectSpaceState2D by providing additional virtual methods that can be overridden. When these methods are overridden, they will be called instead of the internal methods of the physics server.

Intended for use with GDExtension to create custom implementations of PhysicsDirectSpaceState2D.

## Methods

bool | _cast_motion(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_closest_safe: float*, r_closest_unsafe: float*) virtual required
bool | _collide_shape(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: void*, max_results: int, r_result_count: int32_t*) virtual required
int | _intersect_point(position: Vector2, canvas_instance_id: int, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: PhysicsServer2DExtensionShapeResult*, max_results: int) virtual required
bool | _intersect_ray(from: Vector2, to: Vector2, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, hit_from_inside: bool, r_result: PhysicsServer2DExtensionRayResult*) virtual required
int | _intersect_shape(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_result: PhysicsServer2DExtensionShapeResult*, max_results: int) virtual required
bool | _rest_info(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_rest_info: PhysicsServer2DExtensionShapeRestInfo*) virtual required
bool | is_body_excluded_from_query(body: RID) const

---

## Method Descriptions

bool _cast_motion(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_closest_safe: float*, r_closest_unsafe: float*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _collide_shape(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: void*, max_results: int, r_result_count: int32_t*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _intersect_point(position: Vector2, canvas_instance_id: int, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: PhysicsServer2DExtensionShapeResult*, max_results: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _intersect_ray(from: Vector2, to: Vector2, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, hit_from_inside: bool, r_result: PhysicsServer2DExtensionRayResult*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _intersect_shape(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_result: PhysicsServer2DExtensionShapeResult*, max_results: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _rest_info(shape_rid: RID, transform: Transform2D, motion: Vector2, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_rest_info: PhysicsServer2DExtensionShapeRestInfo*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool is_body_excluded_from_query(body: RID) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# PhysicsDirectSpaceState3D

Inherits: Object

Inherited By: PhysicsDirectSpaceState3DExtension

Provides direct access to a physics space in the PhysicsServer3D.

## Description

Provides direct access to a physics space in the PhysicsServer3D. It's used mainly to do queries against objects and areas residing in a given space.

Note: This class is not meant to be instantiated directly. Use World3D.direct_space_state to get the world's physics 3D space state.

## Tutorials

- Physics introduction
- Ray-casting

## Methods

PackedFloat32Array | cast_motion(parameters: PhysicsShapeQueryParameters3D)
Array[Vector3] | collide_shape(parameters: PhysicsShapeQueryParameters3D, max_results: int = 32)
Dictionary | get_rest_info(parameters: PhysicsShapeQueryParameters3D)
Array[Dictionary] | intersect_point(parameters: PhysicsPointQueryParameters3D, max_results: int = 32)
Dictionary | intersect_ray(parameters: PhysicsRayQueryParameters3D)
Array[Dictionary] | intersect_shape(parameters: PhysicsShapeQueryParameters3D, max_results: int = 32)

---

## Method Descriptions

PackedFloat32Array cast_motion(parameters: PhysicsShapeQueryParameters3D) 

Checks how far a Shape3D can move without colliding. All the parameters for the query, including the shape and the motion, are supplied through a PhysicsShapeQueryParameters3D object.

Returns an array with the safe and unsafe proportions (between 0 and 1) of the motion. The safe proportion is the maximum fraction of the motion that can be made without a collision. The unsafe proportion is the minimum fraction of the distance that must be moved for a collision. If no collision is detected a result of [1.0, 1.0] will be returned.

Note: Any Shape3Ds that the shape is already colliding with e.g. inside of, will be ignored. Use collide_shape() to determine the Shape3Ds that the shape is already colliding with.

---

Array[Vector3] collide_shape(parameters: PhysicsShapeQueryParameters3D, max_results: int = 32) 

Checks the intersections of a shape, given through a PhysicsShapeQueryParameters3D object, against the space. The resulting array contains a list of points where the shape intersects another. Like with intersect_shape(), the number of returned results can be limited to save processing time.

Returned points are a list of pairs of contact points. For each pair the first one is in the shape passed in PhysicsShapeQueryParameters3D object, second one is in the collided shape from the physics space.

Note: This method does not take into account the motion property of the object.

---

Dictionary get_rest_info(parameters: PhysicsShapeQueryParameters3D) 

Checks the intersections of a shape, given through a PhysicsShapeQueryParameters3D object, against the space. If it collides with more than one shape, the nearest one is selected. The returned object is a dictionary containing the following fields:

collider_id: The colliding object's ID.

linear_velocity: The colliding object's velocity Vector3. If the object is an Area3D, the result is (0, 0, 0).

normal: The collision normal of the query shape at the intersection point, pointing away from the intersecting object.

point: The intersection point.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

If the shape did not intersect anything, then an empty dictionary is returned instead.

Note: This method does not take into account the motion property of the object.

---

Array[Dictionary] intersect_point(parameters: PhysicsPointQueryParameters3D, max_results: int = 32) 

Checks whether a point is inside any solid shape. Position and other parameters are defined through PhysicsPointQueryParameters3D. The shapes the point is inside of are returned in an array containing dictionaries with the following fields:

collider: The colliding object.

collider_id: The colliding object's ID.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

The number of intersections can be limited with the max_results parameter, to reduce the processing time.

---

Dictionary intersect_ray(parameters: PhysicsRayQueryParameters3D) 

Intersects a ray in a given space. Ray position and other parameters are defined through PhysicsRayQueryParameters3D. The returned object is a dictionary with the following fields:

collider: The colliding object.

collider_id: The colliding object's ID.

normal: The object's surface normal at the intersection point, or Vector3(0, 0, 0) if the ray starts inside the shape and PhysicsRayQueryParameters3D.hit_from_inside is true.

position: The intersection point.

face_index: The face index at the intersection point.

Note: Returns a valid number only if the intersected shape is a ConcavePolygonShape3D. Otherwise, -1 is returned.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

If the ray did not intersect anything, then an empty dictionary is returned instead.

---

Array[Dictionary] intersect_shape(parameters: PhysicsShapeQueryParameters3D, max_results: int = 32) 

Checks the intersections of a shape, given through a PhysicsShapeQueryParameters3D object, against the space. The intersected shapes are returned in an array containing dictionaries with the following fields:

collider: The colliding object.

collider_id: The colliding object's ID.

rid: The intersecting object's RID.

shape: The shape index of the colliding shape.

The number of intersections can be limited with the max_results parameter, to reduce the processing time.

Note: This method does not take into account the motion property of the object.
# PhysicsDirectSpaceState3DExtension

Inherits: PhysicsDirectSpaceState3D < Object

Provides virtual methods that can be overridden to create custom PhysicsDirectSpaceState3D implementations.

## Description

This class extends PhysicsDirectSpaceState3D by providing additional virtual methods that can be overridden. When these methods are overridden, they will be called instead of the internal methods of the physics server.

Intended for use with GDExtension to create custom implementations of PhysicsDirectSpaceState3D.

## Methods

bool | _cast_motion(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_closest_safe: float*, r_closest_unsafe: float*, r_info: PhysicsServer3DExtensionShapeRestInfo*) virtual required
bool | _collide_shape(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: void*, max_results: int, r_result_count: int32_t*) virtual required
Vector3 | _get_closest_point_to_object_volume(object: RID, point: Vector3) virtual required const
int | _intersect_point(position: Vector3, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: PhysicsServer3DExtensionShapeResult*, max_results: int) virtual required
bool | _intersect_ray(from: Vector3, to: Vector3, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, hit_from_inside: bool, hit_back_faces: bool, pick_ray: bool, r_result: PhysicsServer3DExtensionRayResult*) virtual required
int | _intersect_shape(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_result_count: PhysicsServer3DExtensionShapeResult*, max_results: int) virtual required
bool | _rest_info(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_rest_info: PhysicsServer3DExtensionShapeRestInfo*) virtual required
bool | is_body_excluded_from_query(body: RID) const

---

## Method Descriptions

bool _cast_motion(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_closest_safe: float*, r_closest_unsafe: float*, r_info: PhysicsServer3DExtensionShapeRestInfo*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _collide_shape(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: void*, max_results: int, r_result_count: int32_t*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _get_closest_point_to_object_volume(object: RID, point: Vector3) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _intersect_point(position: Vector3, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_results: PhysicsServer3DExtensionShapeResult*, max_results: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _intersect_ray(from: Vector3, to: Vector3, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, hit_from_inside: bool, hit_back_faces: bool, pick_ray: bool, r_result: PhysicsServer3DExtensionRayResult*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _intersect_shape(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_result_count: PhysicsServer3DExtensionShapeResult*, max_results: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _rest_info(shape_rid: RID, transform: Transform3D, motion: Vector3, margin: float, collision_mask: int, collide_with_bodies: bool, collide_with_areas: bool, r_rest_info: PhysicsServer3DExtensionShapeRestInfo*) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool is_body_excluded_from_query(body: RID) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# PhysicsPointQueryParameters2D

Inherits: RefCounted < Object

Provides parameters for PhysicsDirectSpaceState2D.intersect_point().

## Description

By changing various properties of this object, such as the point position, you can configure the parameters for PhysicsDirectSpaceState2D.intersect_point().

## Properties

int | canvas_instance_id | 0
bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 4294967295
Array[RID] | exclude | []
Vector2 | position | Vector2(0, 0)

---

## Property Descriptions

int canvas_instance_id = 0 

- void set_canvas_instance_id(value: int)
- int get_canvas_instance_id()

If different from 0, restricts the query to a specific canvas layer specified by its instance ID. See Object.get_instance_id().

If 0, restricts the query to the Viewport's default canvas layer.

---

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, the query will take Area2Ds into account.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, the query will take PhysicsBody2Ds into account.

---

int collision_mask = 4294967295 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers the query will detect (as a bitmask). By default, all collision layers are detected. See Collision layers and masks in the documentation for more information.

---

Array[RID] exclude = [] 

- void set_exclude(value: Array[RID])
- Array[RID] get_exclude()

The list of object RIDs that will be excluded from collisions. Use CollisionObject2D.get_rid() to get the RID associated with a CollisionObject2D-derived node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then assign it to the property again.

---

Vector2 position = Vector2(0, 0) 

- void set_position(value: Vector2)
- Vector2 get_position()

The position being queried for, in global coordinates.
# PhysicsPointQueryParameters3D

Inherits: RefCounted < Object

Provides parameters for PhysicsDirectSpaceState3D.intersect_point().

## Description

By changing various properties of this object, such as the point position, you can configure the parameters for PhysicsDirectSpaceState3D.intersect_point().

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 4294967295
Array[RID] | exclude | []
Vector3 | position | Vector3(0, 0, 0)

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, the query will take Area3Ds into account.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, the query will take PhysicsBody3Ds into account.

---

int collision_mask = 4294967295 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers the query will detect (as a bitmask). By default, all collision layers are detected. See Collision layers and masks in the documentation for more information.

---

Array[RID] exclude = [] 

- void set_exclude(value: Array[RID])
- Array[RID] get_exclude()

The list of object RIDs that will be excluded from collisions. Use CollisionObject3D.get_rid() to get the RID associated with a CollisionObject3D-derived node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then assign it to the property again.

---

Vector3 position = Vector3(0, 0, 0) 

- void set_position(value: Vector3)
- Vector3 get_position()

The position being queried for, in global coordinates.
# PhysicsRayQueryParameters2D

Inherits: RefCounted < Object

Provides parameters for PhysicsDirectSpaceState2D.intersect_ray().

## Description

By changing various properties of this object, such as the ray position, you can configure the parameters for PhysicsDirectSpaceState2D.intersect_ray().

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 4294967295
Array[RID] | exclude | []
Vector2 | from | Vector2(0, 0)
bool | hit_from_inside | false
Vector2 | to | Vector2(0, 0)

## Methods

PhysicsRayQueryParameters2D | create(from: Vector2, to: Vector2, collision_mask: int = 4294967295, exclude: Array[RID] = []) static

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, the query will take Area2Ds into account.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, the query will take PhysicsBody2Ds into account.

---

int collision_mask = 4294967295 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers the query will detect (as a bitmask). By default, all collision layers are detected. See Collision layers and masks in the documentation for more information.

---

Array[RID] exclude = [] 

- void set_exclude(value: Array[RID])
- Array[RID] get_exclude()

The list of object RIDs that will be excluded from collisions. Use CollisionObject2D.get_rid() to get the RID associated with a CollisionObject2D-derived node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then assign it to the property again.

---

Vector2 from = Vector2(0, 0) 

- void set_from(value: Vector2)
- Vector2 get_from()

The starting point of the ray being queried for, in global coordinates.

---

bool hit_from_inside = false 

- void set_hit_from_inside(value: bool)
- bool is_hit_from_inside_enabled()

If true, the query will detect a hit when starting inside shapes. In this case the collision normal will be Vector2(0, 0). Does not affect concave polygon shapes.

---

Vector2 to = Vector2(0, 0) 

- void set_to(value: Vector2)
- Vector2 get_to()

The ending point of the ray being queried for, in global coordinates.

---

## Method Descriptions

PhysicsRayQueryParameters2D create(from: Vector2, to: Vector2, collision_mask: int = 4294967295, exclude: Array[RID] = []) static 

Returns a new, pre-configured PhysicsRayQueryParameters2D object. Use it to quickly create query parameters using the most common options.

```gdscript
var query = PhysicsRayQueryParameters2D.create(global_position, global_position + Vector2(0, 100))
var collision = get_world_2d().direct_space_state.intersect_ray(query)
```
# PhysicsRayQueryParameters3D

Inherits: RefCounted < Object

Provides parameters for PhysicsDirectSpaceState3D.intersect_ray().

## Description

By changing various properties of this object, such as the ray position, you can configure the parameters for PhysicsDirectSpaceState3D.intersect_ray().

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 4294967295
Array[RID] | exclude | []
Vector3 | from | Vector3(0, 0, 0)
bool | hit_back_faces | true
bool | hit_from_inside | false
Vector3 | to | Vector3(0, 0, 0)

## Methods

PhysicsRayQueryParameters3D | create(from: Vector3, to: Vector3, collision_mask: int = 4294967295, exclude: Array[RID] = []) static

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, the query will take Area3Ds into account.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, the query will take PhysicsBody3Ds into account.

---

int collision_mask = 4294967295 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers the query will detect (as a bitmask). By default, all collision layers are detected. See Collision layers and masks in the documentation for more information.

---

Array[RID] exclude = [] 

- void set_exclude(value: Array[RID])
- Array[RID] get_exclude()

The list of object RIDs that will be excluded from collisions. Use CollisionObject3D.get_rid() to get the RID associated with a CollisionObject3D-derived node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then assign it to the property again.

---

Vector3 from = Vector3(0, 0, 0) 

- void set_from(value: Vector3)
- Vector3 get_from()

The starting point of the ray being queried for, in global coordinates.

---

bool hit_back_faces = true 

- void set_hit_back_faces(value: bool)
- bool is_hit_back_faces_enabled()

If true, the query will hit back faces with concave polygon shapes with back face enabled or heightmap shapes.

---

bool hit_from_inside = false 

- void set_hit_from_inside(value: bool)
- bool is_hit_from_inside_enabled()

If true, the query will detect a hit when starting inside shapes. In this case the collision normal will be Vector3(0, 0, 0). Does not affect concave polygon shapes or heightmap shapes.

---

Vector3 to = Vector3(0, 0, 0) 

- void set_to(value: Vector3)
- Vector3 get_to()

The ending point of the ray being queried for, in global coordinates.

---

## Method Descriptions

PhysicsRayQueryParameters3D create(from: Vector3, to: Vector3, collision_mask: int = 4294967295, exclude: Array[RID] = []) static 

Returns a new, pre-configured PhysicsRayQueryParameters3D object. Use it to quickly create query parameters using the most common options.

```gdscript
var query = PhysicsRayQueryParameters3D.create(position, position + Vector3(0, -10, 0))
var collision = get_world_3d().direct_space_state.intersect_ray(query)
```
# PhysicsServer2D

Inherits: Object

Inherited By: PhysicsServer2DExtension

A server interface for low-level 2D physics access.

## Description

PhysicsServer2D is the server responsible for all 2D physics. It can directly create and manipulate all physics objects:

- A space is a self-contained world for a physics simulation. It contains bodies, areas, and joints. Its state can be queried for collision and intersection information, and several parameters of the simulation can be modified.
- A shape is a geometric shape such as a circle, a rectangle, a capsule, or a polygon. It can be used for collision detection by adding it to a body/area, possibly with an extra transformation relative to the body/area's origin. Bodies/areas can have multiple (transformed) shapes added to them, and a single shape can be added to bodies/areas multiple times with different local transformations.
- A body is a physical object which can be in static, kinematic, or rigid mode. Its state (such as position and velocity) can be queried and updated. A force integration callback can be set to customize the body's physics.
- An area is a region in space which can be used to detect bodies and areas entering and exiting it. A body monitoring callback can be set to report entering/exiting body shapes, and similarly an area monitoring callback can be set. Gravity and damping can be overridden within the area by setting area parameters.
- A joint is a constraint, either between two bodies or on one body relative to a point. Parameters such as the joint bias and the rest length of a spring joint can be adjusted.

Physics objects in PhysicsServer2D may be created and manipulated independently; they do not have to be tied to nodes in the scene tree.

Note: All the 2D physics nodes use the physics server internally. Adding a physics node to the scene tree will cause a corresponding physics object to be created in the physics server. A rigid body node registers a callback that updates the node's transform with the transform of the respective body object in the physics server (every physics update). An area node registers a callback to inform the area node about overlaps with the respective area object in the physics server. The raycast node queries the direct state of the relevant space in the physics server.

## Methods

void | area_add_shape(area: RID, shape: RID, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), disabled: bool = false)
void | area_attach_canvas_instance_id(area: RID, id: int)
void | area_attach_object_instance_id(area: RID, id: int)
void | area_clear_shapes(area: RID)
RID | area_create()
int | area_get_canvas_instance_id(area: RID) const
int | area_get_collision_layer(area: RID) const
int | area_get_collision_mask(area: RID) const
int | area_get_object_instance_id(area: RID) const
Variant | area_get_param(area: RID, param: AreaParameter) const
RID | area_get_shape(area: RID, shape_idx: int) const
int | area_get_shape_count(area: RID) const
Transform2D | area_get_shape_transform(area: RID, shape_idx: int) const
RID | area_get_space(area: RID) const
Transform2D | area_get_transform(area: RID) const
void | area_remove_shape(area: RID, shape_idx: int)
void | area_set_area_monitor_callback(area: RID, callback: Callable)
void | area_set_collision_layer(area: RID, layer: int)
void | area_set_collision_mask(area: RID, mask: int)
void | area_set_monitor_callback(area: RID, callback: Callable)
void | area_set_monitorable(area: RID, monitorable: bool)
void | area_set_param(area: RID, param: AreaParameter, value: Variant)
void | area_set_shape(area: RID, shape_idx: int, shape: RID)
void | area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool)
void | area_set_shape_transform(area: RID, shape_idx: int, transform: Transform2D)
void | area_set_space(area: RID, space: RID)
void | area_set_transform(area: RID, transform: Transform2D)
void | body_add_collision_exception(body: RID, excepted_body: RID)
void | body_add_constant_central_force(body: RID, force: Vector2)
void | body_add_constant_force(body: RID, force: Vector2, position: Vector2 = Vector2(0, 0))
void | body_add_constant_torque(body: RID, torque: float)
void | body_add_shape(body: RID, shape: RID, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), disabled: bool = false)
void | body_apply_central_force(body: RID, force: Vector2)
void | body_apply_central_impulse(body: RID, impulse: Vector2)
void | body_apply_force(body: RID, force: Vector2, position: Vector2 = Vector2(0, 0))
void | body_apply_impulse(body: RID, impulse: Vector2, position: Vector2 = Vector2(0, 0))
void | body_apply_torque(body: RID, torque: float)
void | body_apply_torque_impulse(body: RID, impulse: float)
void | body_attach_canvas_instance_id(body: RID, id: int)
void | body_attach_object_instance_id(body: RID, id: int)
void | body_clear_shapes(body: RID)
RID | body_create()
int | body_get_canvas_instance_id(body: RID) const
int | body_get_collision_layer(body: RID) const
int | body_get_collision_mask(body: RID) const
float | body_get_collision_priority(body: RID) const
Vector2 | body_get_constant_force(body: RID) const
float | body_get_constant_torque(body: RID) const
CCDMode | body_get_continuous_collision_detection_mode(body: RID) const
PhysicsDirectBodyState2D | body_get_direct_state(body: RID)
int | body_get_max_contacts_reported(body: RID) const
BodyMode | body_get_mode(body: RID) const
int | body_get_object_instance_id(body: RID) const
Variant | body_get_param(body: RID, param: BodyParameter) const
RID | body_get_shape(body: RID, shape_idx: int) const
int | body_get_shape_count(body: RID) const
Transform2D | body_get_shape_transform(body: RID, shape_idx: int) const
RID | body_get_space(body: RID) const
Variant | body_get_state(body: RID, state: BodyState) const
bool | body_is_omitting_force_integration(body: RID) const
void | body_remove_collision_exception(body: RID, excepted_body: RID)
void | body_remove_shape(body: RID, shape_idx: int)
void | body_reset_mass_properties(body: RID)
void | body_set_axis_velocity(body: RID, axis_velocity: Vector2)
void | body_set_collision_layer(body: RID, layer: int)
void | body_set_collision_mask(body: RID, mask: int)
void | body_set_collision_priority(body: RID, priority: float)
void | body_set_constant_force(body: RID, force: Vector2)
void | body_set_constant_torque(body: RID, torque: float)
void | body_set_continuous_collision_detection_mode(body: RID, mode: CCDMode)
void | body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant = null)
void | body_set_max_contacts_reported(body: RID, amount: int)
void | body_set_mode(body: RID, mode: BodyMode)
void | body_set_omit_force_integration(body: RID, enable: bool)
void | body_set_param(body: RID, param: BodyParameter, value: Variant)
void | body_set_shape(body: RID, shape_idx: int, shape: RID)
void | body_set_shape_as_one_way_collision(body: RID, shape_idx: int, enable: bool, margin: float, direction: Vector2 = Vector2(0, 1))
void | body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool)
void | body_set_shape_transform(body: RID, shape_idx: int, transform: Transform2D)
void | body_set_space(body: RID, space: RID)
void | body_set_state(body: RID, state: BodyState, value: Variant)
void | body_set_state_sync_callback(body: RID, callable: Callable)
bool | body_test_motion(body: RID, parameters: PhysicsTestMotionParameters2D, result: PhysicsTestMotionResult2D = null)
RID | capsule_shape_create()
RID | circle_shape_create()
RID | concave_polygon_shape_create()
RID | convex_polygon_shape_create()
float | damped_spring_joint_get_param(joint: RID, param: DampedSpringParam) const
void | damped_spring_joint_set_param(joint: RID, param: DampedSpringParam, value: float)
void | free_rid(rid: RID)
int | get_process_info(process_info: ProcessInfo)
void | joint_clear(joint: RID)
RID | joint_create()
void | joint_disable_collisions_between_bodies(joint: RID, disable: bool)
float | joint_get_param(joint: RID, param: JointParam) const
JointType | joint_get_type(joint: RID) const
bool | joint_is_disabled_collisions_between_bodies(joint: RID) const
void | joint_make_damped_spring(joint: RID, anchor_a: Vector2, anchor_b: Vector2, body_a: RID, body_b: RID = RID())
void | joint_make_groove(joint: RID, groove1_a: Vector2, groove2_a: Vector2, anchor_b: Vector2, body_a: RID = RID(), body_b: RID = RID())
void | joint_make_pin(joint: RID, anchor: Vector2, body_a: RID, body_b: RID = RID())
void | joint_set_param(joint: RID, param: JointParam, value: float)
bool | pin_joint_get_flag(joint: RID, flag: PinJointFlag) const
float | pin_joint_get_param(joint: RID, param: PinJointParam) const
void | pin_joint_set_flag(joint: RID, flag: PinJointFlag, enabled: bool)
void | pin_joint_set_param(joint: RID, param: PinJointParam, value: float)
RID | rectangle_shape_create()
RID | segment_shape_create()
RID | separation_ray_shape_create()
void | set_active(active: bool)
Variant | shape_get_data(shape: RID) const
ShapeType | shape_get_type(shape: RID) const
void | shape_set_data(shape: RID, data: Variant)
RID | space_create()
PhysicsDirectSpaceState2D | space_get_direct_state(space: RID)
float | space_get_param(space: RID, param: SpaceParameter) const
bool | space_is_active(space: RID) const
void | space_set_active(space: RID, active: bool)
void | space_set_param(space: RID, param: SpaceParameter, value: float)
RID | world_boundary_shape_create()

---

## Enumerations

enum SpaceParameter
SpaceParameter SPACE_PARAM_CONTACT_RECYCLE_RADIUS = 0

Constant to set/get the maximum distance a pair of bodies has to move before their collision status has to be recalculated. The default value of this parameter is ProjectSettings.physics/2d/solver/contact_recycle_radius.

SpaceParameter SPACE_PARAM_CONTACT_MAX_SEPARATION = 1

Constant to set/get the maximum distance a shape can be from another before they are considered separated and the contact is discarded. The default value of this parameter is ProjectSettings.physics/2d/solver/contact_max_separation.

SpaceParameter SPACE_PARAM_CONTACT_MAX_ALLOWED_PENETRATION = 2

Constant to set/get the maximum distance a shape can penetrate another shape before it is considered a collision. The default value of this parameter is ProjectSettings.physics/2d/solver/contact_max_allowed_penetration.

SpaceParameter SPACE_PARAM_CONTACT_DEFAULT_BIAS = 3

Constant to set/get the default solver bias for all physics contacts. A solver bias is a factor controlling how much two objects "rebound", after overlapping, to avoid leaving them in that state because of numerical imprecision. The default value of this parameter is ProjectSettings.physics/2d/solver/default_contact_bias.

SpaceParameter SPACE_PARAM_BODY_LINEAR_VELOCITY_SLEEP_THRESHOLD = 4

Constant to set/get the threshold linear velocity of activity. A body marked as potentially inactive for both linear and angular velocity will be put to sleep after the time given. The default value of this parameter is ProjectSettings.physics/2d/sleep_threshold_linear.

SpaceParameter SPACE_PARAM_BODY_ANGULAR_VELOCITY_SLEEP_THRESHOLD = 5

Constant to set/get the threshold angular velocity of activity. A body marked as potentially inactive for both linear and angular velocity will be put to sleep after the time given. The default value of this parameter is ProjectSettings.physics/2d/sleep_threshold_angular.

SpaceParameter SPACE_PARAM_BODY_TIME_TO_SLEEP = 6

Constant to set/get the maximum time of activity. A body marked as potentially inactive for both linear and angular velocity will be put to sleep after this time. The default value of this parameter is ProjectSettings.physics/2d/time_before_sleep.

SpaceParameter SPACE_PARAM_CONSTRAINT_DEFAULT_BIAS = 7

Constant to set/get the default solver bias for all physics constraints. A solver bias is a factor controlling how much two objects "rebound", after violating a constraint, to avoid leaving them in that state because of numerical imprecision. The default value of this parameter is ProjectSettings.physics/2d/solver/default_constraint_bias.

SpaceParameter SPACE_PARAM_SOLVER_ITERATIONS = 8

Constant to set/get the number of solver iterations for all contacts and constraints. The greater the number of iterations, the more accurate the collisions will be. However, a greater number of iterations requires more CPU power, which can decrease performance. The default value of this parameter is ProjectSettings.physics/2d/solver/solver_iterations.

---

enum ShapeType
ShapeType SHAPE_WORLD_BOUNDARY = 0

This is the constant for creating world boundary shapes. A world boundary shape is an infinite line with an origin point, and a normal. Thus, it can be used for front/behind checks.

ShapeType SHAPE_SEPARATION_RAY = 1

This is the constant for creating separation ray shapes. A separation ray is defined by a length and separates itself from what is touching its far endpoint. Useful for character controllers.

ShapeType SHAPE_SEGMENT = 2

This is the constant for creating segment shapes. A segment shape is a finite line from a point A to a point B. It can be checked for intersections.

ShapeType SHAPE_CIRCLE = 3

This is the constant for creating circle shapes. A circle shape only has a radius. It can be used for intersections and inside/outside checks.

ShapeType SHAPE_RECTANGLE = 4

This is the constant for creating rectangle shapes. A rectangle shape is defined by a width and a height. It can be used for intersections and inside/outside checks.

ShapeType SHAPE_CAPSULE = 5

This is the constant for creating capsule shapes. A capsule shape is defined by a radius and a length. It can be used for intersections and inside/outside checks.

ShapeType SHAPE_CONVEX_POLYGON = 6

This is the constant for creating convex polygon shapes. A polygon is defined by a list of points. It can be used for intersections and inside/outside checks.

ShapeType SHAPE_CONCAVE_POLYGON = 7

This is the constant for creating concave polygon shapes. A polygon is defined by a list of points. It can be used for intersections checks, but not for inside/outside checks.

ShapeType SHAPE_CUSTOM = 8

This constant is used internally by the engine. Any attempt to create this kind of shape results in an error.

---

enum AreaParameter
AreaParameter AREA_PARAM_GRAVITY_OVERRIDE_MODE = 0

Constant to set/get gravity override mode in an area. See AreaSpaceOverrideMode for possible values. The default value of this parameter is AREA_SPACE_OVERRIDE_DISABLED.

AreaParameter AREA_PARAM_GRAVITY = 1

Constant to set/get gravity strength in an area. The default value of this parameter is 9.80665.

AreaParameter AREA_PARAM_GRAVITY_VECTOR = 2

Constant to set/get gravity vector/center in an area. The default value of this parameter is Vector2(0, -1).

AreaParameter AREA_PARAM_GRAVITY_IS_POINT = 3

Constant to set/get whether the gravity vector of an area is a direction, or a center point. The default value of this parameter is false.

AreaParameter AREA_PARAM_GRAVITY_POINT_UNIT_DISTANCE = 4

Constant to set/get the distance at which the gravity strength is equal to the gravity controlled by AREA_PARAM_GRAVITY. For example, on a planet 100 pixels in radius with a surface gravity of 4.0 px/s², set the gravity to 4.0 and the unit distance to 100.0. The gravity will have falloff according to the inverse square law, so in the example, at 200 pixels from the center the gravity will be 1.0 px/s² (twice the distance, 1/4th the gravity), at 50 pixels it will be 16.0 px/s² (half the distance, 4x the gravity), and so on.

The above is true only when the unit distance is a positive number. When the unit distance is set to 0.0, the gravity will be constant regardless of distance. The default value of this parameter is 0.0.

AreaParameter AREA_PARAM_LINEAR_DAMP_OVERRIDE_MODE = 5

Constant to set/get linear damping override mode in an area. See AreaSpaceOverrideMode for possible values. The default value of this parameter is AREA_SPACE_OVERRIDE_DISABLED.

AreaParameter AREA_PARAM_LINEAR_DAMP = 6

Constant to set/get the linear damping factor of an area. The default value of this parameter is 0.1.

AreaParameter AREA_PARAM_ANGULAR_DAMP_OVERRIDE_MODE = 7

Constant to set/get angular damping override mode in an area. See AreaSpaceOverrideMode for possible values. The default value of this parameter is AREA_SPACE_OVERRIDE_DISABLED.

AreaParameter AREA_PARAM_ANGULAR_DAMP = 8

Constant to set/get the angular damping factor of an area. The default value of this parameter is 1.0.

AreaParameter AREA_PARAM_PRIORITY = 9

Constant to set/get the priority (order of processing) of an area. The default value of this parameter is 0.

---

enum AreaSpaceOverrideMode
AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_DISABLED = 0

This area does not affect gravity/damp. These are generally areas that exist only to detect collisions, and objects entering or exiting them.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_COMBINE = 1

This area adds its gravity/damp values to whatever has been calculated so far. This way, many overlapping areas can combine their physics to make interesting effects.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_COMBINE_REPLACE = 2

This area adds its gravity/damp values to whatever has been calculated so far. Then stops taking into account the rest of the areas, even the default one.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_REPLACE = 3

This area replaces any gravity/damp, even the default one, and stops taking into account the rest of the areas.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_REPLACE_COMBINE = 4

This area replaces any gravity/damp calculated so far, but keeps calculating the rest of the areas, down to the default one.

---

enum BodyMode
BodyMode BODY_MODE_STATIC = 0

Constant for static bodies. In this mode, a body can be only moved by user code and doesn't collide with other bodies along its path when moved.

BodyMode BODY_MODE_KINEMATIC = 1

Constant for kinematic bodies. In this mode, a body can be only moved by user code and collides with other bodies along its path.

BodyMode BODY_MODE_RIGID = 2

Constant for rigid bodies. In this mode, a body can be pushed by other bodies and has forces applied.

BodyMode BODY_MODE_RIGID_LINEAR = 3

Constant for linear rigid bodies. In this mode, a body can not rotate, and only its linear velocity is affected by external forces.

---

enum BodyParameter
BodyParameter BODY_PARAM_BOUNCE = 0

Constant to set/get a body's bounce factor. The default value of this parameter is 0.0.

BodyParameter BODY_PARAM_FRICTION = 1

Constant to set/get a body's friction. The default value of this parameter is 1.0.

BodyParameter BODY_PARAM_MASS = 2

Constant to set/get a body's mass. The default value of this parameter is 1.0. If the body's mode is set to BODY_MODE_RIGID, then setting this parameter will have the following additional effects:

- If the parameter BODY_PARAM_CENTER_OF_MASS has never been set explicitly, then the value of that parameter will be recalculated based on the body's shapes.
- If the parameter BODY_PARAM_INERTIA is set to a value <= 0.0, then the value of that parameter will be recalculated based on the body's shapes, mass, and center of mass.

BodyParameter BODY_PARAM_INERTIA = 3

Constant to set/get a body's inertia. The default value of this parameter is 0.0. If the body's inertia is set to a value <= 0.0, then the inertia will be recalculated based on the body's shapes, mass, and center of mass.

BodyParameter BODY_PARAM_CENTER_OF_MASS = 4

Constant to set/get a body's center of mass position in the body's local coordinate system. The default value of this parameter is Vector2(0, 0). If this parameter is never set explicitly, then it is recalculated based on the body's shapes when setting the parameter BODY_PARAM_MASS or when calling body_set_space().

BodyParameter BODY_PARAM_GRAVITY_SCALE = 5

Constant to set/get a body's gravity multiplier. The default value of this parameter is 1.0.

BodyParameter BODY_PARAM_LINEAR_DAMP_MODE = 6

Constant to set/get a body's linear damping mode. See BodyDampMode for possible values. The default value of this parameter is BODY_DAMP_MODE_COMBINE.

BodyParameter BODY_PARAM_ANGULAR_DAMP_MODE = 7

Constant to set/get a body's angular damping mode. See BodyDampMode for possible values. The default value of this parameter is BODY_DAMP_MODE_COMBINE.

BodyParameter BODY_PARAM_LINEAR_DAMP = 8

Constant to set/get a body's linear damping factor. The default value of this parameter is 0.0.

BodyParameter BODY_PARAM_ANGULAR_DAMP = 9

Constant to set/get a body's angular damping factor. The default value of this parameter is 0.0.

BodyParameter BODY_PARAM_MAX = 10

Represents the size of the BodyParameter enum.

---

enum BodyDampMode
BodyDampMode BODY_DAMP_MODE_COMBINE = 0

The body's damping value is added to any value set in areas or the default value.

BodyDampMode BODY_DAMP_MODE_REPLACE = 1

The body's damping value replaces any value set in areas or the default value.

---

enum BodyState
BodyState BODY_STATE_TRANSFORM = 0

Constant to set/get the current transform matrix of the body.

BodyState BODY_STATE_LINEAR_VELOCITY = 1

Constant to set/get the current linear velocity of the body.

BodyState BODY_STATE_ANGULAR_VELOCITY = 2

Constant to set/get the current angular velocity of the body.

BodyState BODY_STATE_SLEEPING = 3

Constant to sleep/wake up a body, or to get whether it is sleeping.

BodyState BODY_STATE_CAN_SLEEP = 4

Constant to set/get whether the body can sleep.

---

enum JointType
JointType JOINT_TYPE_PIN = 0

Constant to create pin joints.

JointType JOINT_TYPE_GROOVE = 1

Constant to create groove joints.

JointType JOINT_TYPE_DAMPED_SPRING = 2

Constant to create damped spring joints.

JointType JOINT_TYPE_MAX = 3

Represents the size of the JointType enum.

---

enum JointParam
JointParam JOINT_PARAM_BIAS = 0

Constant to set/get how fast the joint pulls the bodies back to satisfy the joint constraint. The lower the value, the more the two bodies can pull on the joint. The default value of this parameter is 0.0.

Note: In Godot Physics, this parameter is only used for pin joints and groove joints.

JointParam JOINT_PARAM_MAX_BIAS = 1

Constant to set/get the maximum speed with which the joint can apply corrections. The default value of this parameter is 3.40282e+38.

Note: In Godot Physics, this parameter is only used for groove joints.

JointParam JOINT_PARAM_MAX_FORCE = 2

Constant to set/get the maximum force that the joint can use to act on the two bodies. The default value of this parameter is 3.40282e+38.

Note: In Godot Physics, this parameter is only used for groove joints.

---

enum PinJointParam
PinJointParam PIN_JOINT_SOFTNESS = 0

Constant to set/get a how much the bond of the pin joint can flex. The default value of this parameter is 0.0.

PinJointParam PIN_JOINT_LIMIT_UPPER = 1

The maximum rotation around the pin.

PinJointParam PIN_JOINT_LIMIT_LOWER = 2

The minimum rotation around the pin.

PinJointParam PIN_JOINT_MOTOR_TARGET_VELOCITY = 3

Target speed for the motor. In radians per second.

---

enum PinJointFlag
PinJointFlag PIN_JOINT_FLAG_ANGULAR_LIMIT_ENABLED = 0

If true, the pin has a maximum and a minimum rotation.

PinJointFlag PIN_JOINT_FLAG_MOTOR_ENABLED = 1

If true, a motor turns the pin.

---

enum DampedSpringParam
DampedSpringParam DAMPED_SPRING_REST_LENGTH = 0

Sets the resting length of the spring joint. The joint will always try to go to back this length when pulled apart. The default value of this parameter is the distance between the joint's anchor points.

DampedSpringParam DAMPED_SPRING_STIFFNESS = 1

Sets the stiffness of the spring joint. The joint applies a force equal to the stiffness times the distance from its resting length. The default value of this parameter is 20.0.

DampedSpringParam DAMPED_SPRING_DAMPING = 2

Sets the damping ratio of the spring joint. A value of 0 indicates an undamped spring, while 1 causes the system to reach equilibrium as fast as possible (critical damping). The default value of this parameter is 1.5.

---

enum CCDMode
CCDMode CCD_MODE_DISABLED = 0

Disables continuous collision detection. This is the fastest way to detect body collisions, but it can miss small and/or fast-moving objects.

CCDMode CCD_MODE_CAST_RAY = 1

Enables continuous collision detection by raycasting. It is faster than shapecasting, but less precise.

CCDMode CCD_MODE_CAST_SHAPE = 2

Enables continuous collision detection by shapecasting. It is the slowest CCD method, and the most precise.

---

enum AreaBodyStatus
AreaBodyStatus AREA_BODY_ADDED = 0

The value of the first parameter and area callback function receives, when an object enters one of its shapes.

AreaBodyStatus AREA_BODY_REMOVED = 1

The value of the first parameter and area callback function receives, when an object exits one of its shapes.

---

enum ProcessInfo
ProcessInfo INFO_ACTIVE_OBJECTS = 0

Constant to get the number of objects that are not sleeping.

ProcessInfo INFO_COLLISION_PAIRS = 1

Constant to get the number of possible collisions.

ProcessInfo INFO_ISLAND_COUNT = 2

Constant to get the number of space regions where a collision could occur.

---

## Method Descriptions

void area_add_shape(area: RID, shape: RID, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), disabled: bool = false) 

Adds a shape to the area, with the given local transform. The shape (together with its transform and disabled properties) is added to an array of shapes, and the shapes of an area are usually referenced by their index in this array.

---

void area_attach_canvas_instance_id(area: RID, id: int) 

Attaches the ObjectID of a canvas to the area. Use Object.get_instance_id() to get the ObjectID of a CanvasLayer.

---

void area_attach_object_instance_id(area: RID, id: int) 

Attaches the ObjectID of an Object to the area. Use Object.get_instance_id() to get the ObjectID of a CollisionObject2D.

---

void area_clear_shapes(area: RID) 

Removes all shapes from the area. This does not delete the shapes themselves, so they can continue to be used elsewhere or added back later.

---

RID area_create() 

Creates a 2D area object in the physics server, and returns the RID that identifies it. The default settings for the created area include a collision layer and mask set to 1, and monitorable set to false.

Use area_add_shape() to add shapes to it, use area_set_transform() to set its transform, and use area_set_space() to add the area to a space. If you want the area to be detectable use area_set_monitorable().

---

int area_get_canvas_instance_id(area: RID) const 

Returns the ObjectID of the canvas attached to the area. Use @GlobalScope.instance_from_id() to retrieve a CanvasLayer from a nonzero ObjectID.

---

int area_get_collision_layer(area: RID) const 

Returns the physics layer or layers the area belongs to, as a bitmask.

---

int area_get_collision_mask(area: RID) const 

Returns the physics layer or layers the area can contact with, as a bitmask.

---

int area_get_object_instance_id(area: RID) const 

Returns the ObjectID attached to the area. Use @GlobalScope.instance_from_id() to retrieve an Object from a nonzero ObjectID.

---

Variant area_get_param(area: RID, param: AreaParameter) const 

Returns the value of the given area parameter.

---

RID area_get_shape(area: RID, shape_idx: int) const 

Returns the RID of the shape with the given index in the area's array of shapes.

---

int area_get_shape_count(area: RID) const 

Returns the number of shapes added to the area.

---

Transform2D area_get_shape_transform(area: RID, shape_idx: int) const 

Returns the local transform matrix of the shape with the given index in the area's array of shapes.

---

RID area_get_space(area: RID) const 

Returns the RID of the space assigned to the area. Returns an empty RID if no space is assigned.

---

Transform2D area_get_transform(area: RID) const 

Returns the transform matrix of the area.

---

void area_remove_shape(area: RID, shape_idx: int) 

Removes the shape with the given index from the area's array of shapes. The shape itself is not deleted, so it can continue to be used elsewhere or added back later. As a result of this operation, the area's shapes which used to have indices higher than shape_idx will have their index decreased by one.

---

void area_set_area_monitor_callback(area: RID, callback: Callable) 

Sets the area's area monitor callback. This callback will be called when any other (shape of an) area enters or exits (a shape of) the given area, and must take the following five parameters:

1. an integer status: either AREA_BODY_ADDED or AREA_BODY_REMOVED depending on whether the other area's shape entered or exited the area,
2. an RID area_rid: the RID of the other area that entered or exited the area,
3. an integer instance_id: the ObjectID attached to the other area,
4. an integer area_shape_idx: the index of the shape of the other area that entered or exited the area,
5. an integer self_shape_idx: the index of the shape of the area where the other area entered or exited.

By counting (or keeping track of) the shapes that enter and exit, it can be determined if an area (with all its shapes) is entering for the first time or exiting for the last time.

---

void area_set_collision_layer(area: RID, layer: int) 

Assigns the area to one or many physics layers, via a bitmask.

---

void area_set_collision_mask(area: RID, mask: int) 

Sets which physics layers the area will monitor, via a bitmask.

---

void area_set_monitor_callback(area: RID, callback: Callable) 

Sets the area's body monitor callback. This callback will be called when any other (shape of a) body enters or exits (a shape of) the given area, and must take the following five parameters:

1. an integer status: either AREA_BODY_ADDED or AREA_BODY_REMOVED depending on whether the other body shape entered or exited the area,
2. an RID body_rid: the RID of the body that entered or exited the area,
3. an integer instance_id: the ObjectID attached to the body,
4. an integer body_shape_idx: the index of the shape of the body that entered or exited the area,
5. an integer self_shape_idx: the index of the shape of the area where the body entered or exited.

By counting (or keeping track of) the shapes that enter and exit, it can be determined if a body (with all its shapes) is entering for the first time or exiting for the last time.

---

void area_set_monitorable(area: RID, monitorable: bool) 

Sets whether the area is monitorable or not. If monitorable is true, the area monitoring callback of other areas will be called when this area enters or exits them.

---

void area_set_param(area: RID, param: AreaParameter, value: Variant) 

Sets the value of the given area parameter.

---

void area_set_shape(area: RID, shape_idx: int, shape: RID) 

Replaces the area's shape at the given index by another shape, while not affecting the transform and disabled properties at the same index.

---

void area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool) 

Sets the disabled property of the area's shape with the given index. If disabled is true, then the shape will not detect any other shapes entering or exiting it.

---

void area_set_shape_transform(area: RID, shape_idx: int, transform: Transform2D) 

Sets the local transform matrix of the area's shape with the given index.

---

void area_set_space(area: RID, space: RID) 

Adds the area to the given space, after removing the area from the previously assigned space (if any).

Note: To remove an area from a space without immediately adding it back elsewhere, use PhysicsServer2D.area_set_space(area, RID()).

---

void area_set_transform(area: RID, transform: Transform2D) 

Sets the transform matrix of the area.

---

void body_add_collision_exception(body: RID, excepted_body: RID) 

Adds excepted_body to the body's list of collision exceptions, so that collisions with it are ignored.

---

void body_add_constant_central_force(body: RID, force: Vector2) 

Adds a constant directional force to the body. The force does not affect rotation. The force remains applied over time until cleared with PhysicsServer2D.body_set_constant_force(body, Vector2(0, 0)).

This is equivalent to using body_add_constant_force() at the body's center of mass.

---

void body_add_constant_force(body: RID, force: Vector2, position: Vector2 = Vector2(0, 0)) 

Adds a constant positioned force to the body. The force can affect rotation if position is different from the body's center of mass. The force remains applied over time until cleared with PhysicsServer2D.body_set_constant_force(body, Vector2(0, 0)).

position is the offset from the body origin in global coordinates.

---

void body_add_constant_torque(body: RID, torque: float) 

Adds a constant rotational force to the body. The force does not affect position. The force remains applied over time until cleared with PhysicsServer2D.body_set_constant_torque(body, 0).

---

void body_add_shape(body: RID, shape: RID, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), disabled: bool = false) 

Adds a shape to the area, with the given local transform. The shape (together with its transform and disabled properties) is added to an array of shapes, and the shapes of a body are usually referenced by their index in this array.

---

void body_apply_central_force(body: RID, force: Vector2) 

Applies a directional force to the body, at the body's center of mass. The force does not affect rotation. A force is time dependent and meant to be applied every physics update.

This is equivalent to using body_apply_force() at the body's center of mass.

---

void body_apply_central_impulse(body: RID, impulse: Vector2) 

Applies a directional impulse to the body, at the body's center of mass. The impulse does not affect rotation.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

This is equivalent to using body_apply_impulse() at the body's center of mass.

---

void body_apply_force(body: RID, force: Vector2, position: Vector2 = Vector2(0, 0)) 

Applies a positioned force to the body. The force can affect rotation if position is different from the body's center of mass. A force is time dependent and meant to be applied every physics update.

position is the offset from the body origin in global coordinates.

---

void body_apply_impulse(body: RID, impulse: Vector2, position: Vector2 = Vector2(0, 0)) 

Applies a positioned impulse to the body. The impulse can affect rotation if position is different from the body's center of mass.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

position is the offset from the body origin in global coordinates.

---

void body_apply_torque(body: RID, torque: float) 

Applies a rotational force to the body. The force does not affect position. A force is time dependent and meant to be applied every physics update.

---

void body_apply_torque_impulse(body: RID, impulse: float) 

Applies a rotational impulse to the body. The impulse does not affect position.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

---

void body_attach_canvas_instance_id(body: RID, id: int) 

Attaches the ObjectID of a canvas to the body. Use Object.get_instance_id() to get the ObjectID of a CanvasLayer.

---

void body_attach_object_instance_id(body: RID, id: int) 

Attaches the ObjectID of an Object to the body. Use Object.get_instance_id() to get the ObjectID of a CollisionObject2D.

---

void body_clear_shapes(body: RID) 

Removes all shapes from the body. This does not delete the shapes themselves, so they can continue to be used elsewhere or added back later.

---

RID body_create() 

Creates a 2D body object in the physics server, and returns the RID that identifies it. The default settings for the created area include a collision layer and mask set to 1, and body mode set to BODY_MODE_RIGID.

Use body_add_shape() to add shapes to it, use body_set_state() to set its transform, and use body_set_space() to add the body to a space.

---

int body_get_canvas_instance_id(body: RID) const 

Returns the ObjectID of the canvas attached to the body. Use @GlobalScope.instance_from_id() to retrieve a CanvasLayer from a nonzero ObjectID.

---

int body_get_collision_layer(body: RID) const 

Returns the physics layer or layers the body belongs to, as a bitmask.

---

int body_get_collision_mask(body: RID) const 

Returns the physics layer or layers the body can collide with, as a bitmask.

---

float body_get_collision_priority(body: RID) const 

Returns the body's collision priority. This is used in the depenetration phase of body_test_motion(). The higher the priority is, the lower the penetration into the body will be.

---

Vector2 body_get_constant_force(body: RID) const 

Returns the body's total constant positional force applied during each physics update.

See body_add_constant_force() and body_add_constant_central_force().

---

float body_get_constant_torque(body: RID) const 

Returns the body's total constant rotational force applied during each physics update.

See body_add_constant_torque().

---

CCDMode body_get_continuous_collision_detection_mode(body: RID) const 

Returns the body's continuous collision detection mode.

---

PhysicsDirectBodyState2D body_get_direct_state(body: RID) 

Returns the PhysicsDirectBodyState2D of the body. Returns null if the body is destroyed or not assigned to a space.

---

int body_get_max_contacts_reported(body: RID) const 

Returns the maximum number of contacts that the body can report. See body_set_max_contacts_reported().

---

BodyMode body_get_mode(body: RID) const 

Returns the body's mode.

---

int body_get_object_instance_id(body: RID) const 

Returns the ObjectID attached to the body. Use @GlobalScope.instance_from_id() to retrieve an Object from a nonzero ObjectID.

---

Variant body_get_param(body: RID, param: BodyParameter) const 

Returns the value of the given body parameter.

---

RID body_get_shape(body: RID, shape_idx: int) const 

Returns the RID of the shape with the given index in the body's array of shapes.

---

int body_get_shape_count(body: RID) const 

Returns the number of shapes added to the body.

---

Transform2D body_get_shape_transform(body: RID, shape_idx: int) const 

Returns the local transform matrix of the shape with the given index in the area's array of shapes.

---

RID body_get_space(body: RID) const 

Returns the RID of the space assigned to the body. Returns an empty RID if no space is assigned.

---

Variant body_get_state(body: RID, state: BodyState) const 

Returns the value of the given state of the body.

---

bool body_is_omitting_force_integration(body: RID) const 

Returns true if the body is omitting the standard force integration. See body_set_omit_force_integration().

---

void body_remove_collision_exception(body: RID, excepted_body: RID) 

Removes excepted_body from the body's list of collision exceptions, so that collisions with it are no longer ignored.

---

void body_remove_shape(body: RID, shape_idx: int) 

Removes the shape with the given index from the body's array of shapes. The shape itself is not deleted, so it can continue to be used elsewhere or added back later. As a result of this operation, the body's shapes which used to have indices higher than shape_idx will have their index decreased by one.

---

void body_reset_mass_properties(body: RID) 

Restores the default inertia and center of mass of the body based on its shapes. This undoes any custom values previously set using body_set_param().

---

void body_set_axis_velocity(body: RID, axis_velocity: Vector2) 

Modifies the body's linear velocity so that its projection to the axis axis_velocity.normalized() is exactly axis_velocity.length(). This is useful for jumping behavior.

---

void body_set_collision_layer(body: RID, layer: int) 

Sets the physics layer or layers the body belongs to, via a bitmask.

---

void body_set_collision_mask(body: RID, mask: int) 

Sets the physics layer or layers the body can collide with, via a bitmask.

---

void body_set_collision_priority(body: RID, priority: float) 

Sets the body's collision priority. This is used in the depenetration phase of body_test_motion(). The higher the priority is, the lower the penetration into the body will be.

---

void body_set_constant_force(body: RID, force: Vector2) 

Sets the body's total constant positional force applied during each physics update.

See body_add_constant_force() and body_add_constant_central_force().

---

void body_set_constant_torque(body: RID, torque: float) 

Sets the body's total constant rotational force applied during each physics update.

See body_add_constant_torque().

---

void body_set_continuous_collision_detection_mode(body: RID, mode: CCDMode) 

Sets the continuous collision detection mode.

Continuous collision detection tries to predict where a moving body would collide in between physics updates, instead of moving it and correcting its movement if it collided.

---

void body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant = null) 

Sets the body's custom force integration callback function to callable. Use an empty Callable (Callable()) to clear the custom callback.

The function callable will be called every physics tick, before the standard force integration (see body_set_omit_force_integration()). It can be used for example to update the body's linear and angular velocity based on contact with other bodies.

If userdata is not null, the function callable must take the following two parameters:

1. state: a PhysicsDirectBodyState2D used to retrieve and modify the body's state,
2. userdata: a Variant; its value will be the userdata passed into this method.

If userdata is null, then callable must take only the state parameter.

---

void body_set_max_contacts_reported(body: RID, amount: int) 

Sets the maximum number of contacts that the body can report. If amount is greater than zero, then the body will keep track of at most this many contacts with other bodies.

---

void body_set_mode(body: RID, mode: BodyMode) 

Sets the body's mode.

---

void body_set_omit_force_integration(body: RID, enable: bool) 

Sets whether the body omits the standard force integration. If enable is true, the body will not automatically use applied forces, torques, and damping to update the body's linear and angular velocity. In this case, body_set_force_integration_callback() can be used to manually update the linear and angular velocity instead.

This method is called when the property RigidBody2D.custom_integrator is set.

---

void body_set_param(body: RID, param: BodyParameter, value: Variant) 

Sets the value of the given body parameter.

---

void body_set_shape(body: RID, shape_idx: int, shape: RID) 

Replaces the body's shape at the given index by another shape, while not affecting the transform, disabled, and one-way collision properties at the same index.

---

void body_set_shape_as_one_way_collision(body: RID, shape_idx: int, enable: bool, margin: float, direction: Vector2 = Vector2(0, 1)) 

Sets the one-way collision properties of the body's shape with the given index. If enable is true, the one-way collision direction given by direction in the shape's local space (that is body_get_shape_transform(body, shape_idx).basis_xform(direction).normalized() in the body's local space) will be used to ignore collisions with the shape in the opposite direction, and to ensure depenetration of kinematic bodies happens in this direction.

---

void body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool) 

Sets the disabled property of the body's shape with the given index. If disabled is true, then the shape will be ignored in all collision detection.

---

void body_set_shape_transform(body: RID, shape_idx: int, transform: Transform2D) 

Sets the local transform matrix of the body's shape with the given index.

---

void body_set_space(body: RID, space: RID) 

Adds the body to the given space, after removing the body from the previously assigned space (if any). If the body's mode is set to BODY_MODE_RIGID, then adding the body to a space will have the following additional effects:

- If the parameter BODY_PARAM_CENTER_OF_MASS has never been set explicitly, then the value of that parameter will be recalculated based on the body's shapes.
- If the parameter BODY_PARAM_INERTIA is set to a value <= 0.0, then the value of that parameter will be recalculated based on the body's shapes, mass, and center of mass.

Note: To remove a body from a space without immediately adding it back elsewhere, use PhysicsServer2D.body_set_space(body, RID()).

---

void body_set_state(body: RID, state: BodyState, value: Variant) 

Sets the value of a body's state.

Note: The state change doesn't take effect immediately. The state will change on the next physics frame.

---

void body_set_state_sync_callback(body: RID, callable: Callable) 

Sets the body's state synchronization callback function to callable. Use an empty Callable (Callable()) to clear the callback.

The function callable will be called every physics frame, assuming that the body was active during the previous physics tick, and can be used to fetch the latest state from the physics server.

The function callable must take the following parameters:

1. state: a PhysicsDirectBodyState2D, used to retrieve the body's state.

---

bool body_test_motion(body: RID, parameters: PhysicsTestMotionParameters2D, result: PhysicsTestMotionResult2D = null) 

Returns true if a collision would result from moving the body along a motion vector from a given point in space. See PhysicsTestMotionParameters2D for the available motion parameters. Optionally a PhysicsTestMotionResult2D object can be passed, which will be used to store the information about the resulting collision.

---

RID capsule_shape_create() 

Creates a 2D capsule shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the capsule's height and radius.

---

RID circle_shape_create() 

Creates a 2D circle shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the circle's radius.

---

RID concave_polygon_shape_create() 

Creates a 2D concave polygon shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the concave polygon's segments.

---

RID convex_polygon_shape_create() 

Creates a 2D convex polygon shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the convex polygon's points.

---

float damped_spring_joint_get_param(joint: RID, param: DampedSpringParam) const 

Returns the value of the given damped spring joint parameter.

---

void damped_spring_joint_set_param(joint: RID, param: DampedSpringParam, value: float) 

Sets the value of the given damped spring joint parameter.

---

void free_rid(rid: RID) 

Destroys any of the objects created by PhysicsServer2D. If the RID passed is not one of the objects that can be created by PhysicsServer2D, an error will be printed to the console.

---

int get_process_info(process_info: ProcessInfo) 

Returns the value of a physics engine state specified by process_info.

---

void joint_clear(joint: RID) 

Destroys the joint with the given RID, creates a new uninitialized joint, and makes the RID refer to this new joint.

---

RID joint_create() 

Creates a 2D joint in the physics server, and returns the RID that identifies it. To set the joint type, use joint_make_damped_spring(), joint_make_groove() or joint_make_pin(). Use joint_set_param() to set generic joint parameters.

---

void joint_disable_collisions_between_bodies(joint: RID, disable: bool) 

Sets whether the bodies attached to the Joint2D will collide with each other.

---

float joint_get_param(joint: RID, param: JointParam) const 

Returns the value of the given joint parameter.

---

JointType joint_get_type(joint: RID) const 

Returns the joint's type.

---

bool joint_is_disabled_collisions_between_bodies(joint: RID) const 

Returns whether the bodies attached to the Joint2D will collide with each other.

---

void joint_make_damped_spring(joint: RID, anchor_a: Vector2, anchor_b: Vector2, body_a: RID, body_b: RID = RID()) 

Makes the joint a damped spring joint, attached at the point anchor_a (given in global coordinates) on the body body_a and at the point anchor_b (given in global coordinates) on the body body_b. To set the parameters which are specific to the damped spring, see damped_spring_joint_set_param().

---

void joint_make_groove(joint: RID, groove1_a: Vector2, groove2_a: Vector2, anchor_b: Vector2, body_a: RID = RID(), body_b: RID = RID()) 

Makes the joint a groove joint.

---

void joint_make_pin(joint: RID, anchor: Vector2, body_a: RID, body_b: RID = RID()) 

Makes the joint a pin joint. If body_b is an empty RID, then body_a is pinned to the point anchor (given in global coordinates); otherwise, body_a is pinned to body_b at the point anchor (given in global coordinates). To set the parameters which are specific to the pin joint, see pin_joint_set_param().

---

void joint_set_param(joint: RID, param: JointParam, value: float) 

Sets the value of the given joint parameter.

---

bool pin_joint_get_flag(joint: RID, flag: PinJointFlag) const 

Gets a pin joint flag.

---

float pin_joint_get_param(joint: RID, param: PinJointParam) const 

Returns the value of a pin joint parameter.

---

void pin_joint_set_flag(joint: RID, flag: PinJointFlag, enabled: bool) 

Sets a pin joint flag.

---

void pin_joint_set_param(joint: RID, param: PinJointParam, value: float) 

Sets a pin joint parameter.

---

RID rectangle_shape_create() 

Creates a 2D rectangle shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the rectangle's half-extents.

---

RID segment_shape_create() 

Creates a 2D segment shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the segment's start and end points.

---

RID separation_ray_shape_create() 

Creates a 2D separation ray shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the shape's length and slide_on_slope properties.

---

void set_active(active: bool) 

Activates or deactivates the 2D physics server. If active is false, then the physics server will not do anything in its physics step.

---

Variant shape_get_data(shape: RID) const 

Returns the shape data that defines the configuration of the shape, such as the half-extents of a rectangle or the segments of a concave shape. See shape_set_data() for the precise format of this data in each case.

---

ShapeType shape_get_type(shape: RID) const 

Returns the shape's type.

---

void shape_set_data(shape: RID, data: Variant) 

Sets the shape data that defines the configuration of the shape. The data to be passed depends on the shape's type (see shape_get_type()):

- SHAPE_WORLD_BOUNDARY: an array of length two containing a Vector2 normal direction and a float distance d,
- SHAPE_SEPARATION_RAY: a dictionary containing the key length with a float value and the key slide_on_slope with a bool value,
- SHAPE_SEGMENT: a Rect2 rect containing the first point of the segment in rect.position and the second point of the segment in rect.size,
- SHAPE_CIRCLE: a float radius,
- SHAPE_RECTANGLE: a Vector2 half_extents,
- SHAPE_CAPSULE: an array of length two (or a Vector2) containing a float height and a float radius,
- SHAPE_CONVEX_POLYGON: either a PackedVector2Array of points defining a convex polygon in counterclockwise order (the clockwise outward normal of each segment formed by consecutive points is calculated internally), or a PackedFloat32Array of length divisible by four so that every 4-tuple of floats contains the coordinates of a point followed by the coordinates of the clockwise outward normal vector to the segment between the current point and the next point,
- SHAPE_CONCAVE_POLYGON: a PackedVector2Array of length divisible by two (each pair of points forms one segment).

Warning: In the case of SHAPE_CONVEX_POLYGON, this method does not check if the points supplied actually form a convex polygon (unlike the CollisionPolygon2D.polygon property).

---

RID space_create() 

Creates a 2D space in the physics server, and returns the RID that identifies it. A space contains bodies and areas, and controls the stepping of the physics simulation of the objects in it.

---

PhysicsDirectSpaceState2D space_get_direct_state(space: RID) 

Returns the state of a space, a PhysicsDirectSpaceState2D. This object can be used for collision/intersection queries.

---

float space_get_param(space: RID, param: SpaceParameter) const 

Returns the value of the given space parameter.

---

bool space_is_active(space: RID) const 

Returns true if the space is active.

---

void space_set_active(space: RID, active: bool) 

Activates or deactivates the space. If active is false, then the physics server will not do anything with this space in its physics step.

---

void space_set_param(space: RID, param: SpaceParameter, value: float) 

Sets the value of the given space parameter.

---

RID world_boundary_shape_create() 

Creates a 2D world boundary shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the shape's normal direction and distance properties.
# PhysicsServer2DExtension

Inherits: PhysicsServer2D < Object

Provides virtual methods that can be overridden to create custom PhysicsServer2D implementations.

## Description

This class extends PhysicsServer2D by providing additional virtual methods that can be overridden. When these methods are overridden, they will be called instead of the internal methods of the physics server.

Intended for use with GDExtension to create custom implementations of PhysicsServer2D.

## Methods

void | _area_add_shape(area: RID, shape: RID, transform: Transform2D, disabled: bool) virtual required
void | _area_attach_canvas_instance_id(area: RID, id: int) virtual required
void | _area_attach_object_instance_id(area: RID, id: int) virtual required
void | _area_clear_shapes(area: RID) virtual required
RID | _area_create() virtual required
int | _area_get_canvas_instance_id(area: RID) virtual required const
int | _area_get_collision_layer(area: RID) virtual required const
int | _area_get_collision_mask(area: RID) virtual required const
int | _area_get_object_instance_id(area: RID) virtual required const
Variant | _area_get_param(area: RID, param: AreaParameter) virtual required const
RID | _area_get_shape(area: RID, shape_idx: int) virtual required const
int | _area_get_shape_count(area: RID) virtual required const
Transform2D | _area_get_shape_transform(area: RID, shape_idx: int) virtual required const
RID | _area_get_space(area: RID) virtual required const
Transform2D | _area_get_transform(area: RID) virtual required const
void | _area_remove_shape(area: RID, shape_idx: int) virtual required
void | _area_set_area_monitor_callback(area: RID, callback: Callable) virtual required
void | _area_set_collision_layer(area: RID, layer: int) virtual required
void | _area_set_collision_mask(area: RID, mask: int) virtual required
void | _area_set_monitor_callback(area: RID, callback: Callable) virtual required
void | _area_set_monitorable(area: RID, monitorable: bool) virtual required
void | _area_set_param(area: RID, param: AreaParameter, value: Variant) virtual required
void | _area_set_pickable(area: RID, pickable: bool) virtual required
void | _area_set_shape(area: RID, shape_idx: int, shape: RID) virtual required
void | _area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool) virtual required
void | _area_set_shape_transform(area: RID, shape_idx: int, transform: Transform2D) virtual required
void | _area_set_space(area: RID, space: RID) virtual required
void | _area_set_transform(area: RID, transform: Transform2D) virtual required
void | _body_add_collision_exception(body: RID, excepted_body: RID) virtual required
void | _body_add_constant_central_force(body: RID, force: Vector2) virtual required
void | _body_add_constant_force(body: RID, force: Vector2, position: Vector2) virtual required
void | _body_add_constant_torque(body: RID, torque: float) virtual required
void | _body_add_shape(body: RID, shape: RID, transform: Transform2D, disabled: bool) virtual required
void | _body_apply_central_force(body: RID, force: Vector2) virtual required
void | _body_apply_central_impulse(body: RID, impulse: Vector2) virtual required
void | _body_apply_force(body: RID, force: Vector2, position: Vector2) virtual required
void | _body_apply_impulse(body: RID, impulse: Vector2, position: Vector2) virtual required
void | _body_apply_torque(body: RID, torque: float) virtual required
void | _body_apply_torque_impulse(body: RID, impulse: float) virtual required
void | _body_attach_canvas_instance_id(body: RID, id: int) virtual required
void | _body_attach_object_instance_id(body: RID, id: int) virtual required
void | _body_clear_shapes(body: RID) virtual required
bool | _body_collide_shape(body: RID, body_shape: int, shape: RID, shape_xform: Transform2D, motion: Vector2, r_results: void*, result_max: int, r_result_count: int32_t*) virtual required
RID | _body_create() virtual required
int | _body_get_canvas_instance_id(body: RID) virtual required const
Array[RID] | _body_get_collision_exceptions(body: RID) virtual required const
int | _body_get_collision_layer(body: RID) virtual required const
int | _body_get_collision_mask(body: RID) virtual required const
float | _body_get_collision_priority(body: RID) virtual required const
Vector2 | _body_get_constant_force(body: RID) virtual required const
float | _body_get_constant_torque(body: RID) virtual required const
float | _body_get_contacts_reported_depth_threshold(body: RID) virtual required const
CCDMode | _body_get_continuous_collision_detection_mode(body: RID) virtual required const
PhysicsDirectBodyState2D | _body_get_direct_state(body: RID) virtual required
int | _body_get_max_contacts_reported(body: RID) virtual required const
BodyMode | _body_get_mode(body: RID) virtual required const
int | _body_get_object_instance_id(body: RID) virtual required const
Variant | _body_get_param(body: RID, param: BodyParameter) virtual required const
RID | _body_get_shape(body: RID, shape_idx: int) virtual required const
int | _body_get_shape_count(body: RID) virtual required const
Transform2D | _body_get_shape_transform(body: RID, shape_idx: int) virtual required const
RID | _body_get_space(body: RID) virtual required const
Variant | _body_get_state(body: RID, state: BodyState) virtual required const
bool | _body_is_omitting_force_integration(body: RID) virtual required const
void | _body_remove_collision_exception(body: RID, excepted_body: RID) virtual required
void | _body_remove_shape(body: RID, shape_idx: int) virtual required
void | _body_reset_mass_properties(body: RID) virtual required
void | _body_set_axis_velocity(body: RID, axis_velocity: Vector2) virtual required
void | _body_set_collision_layer(body: RID, layer: int) virtual required
void | _body_set_collision_mask(body: RID, mask: int) virtual required
void | _body_set_collision_priority(body: RID, priority: float) virtual required
void | _body_set_constant_force(body: RID, force: Vector2) virtual required
void | _body_set_constant_torque(body: RID, torque: float) virtual required
void | _body_set_contacts_reported_depth_threshold(body: RID, threshold: float) virtual required
void | _body_set_continuous_collision_detection_mode(body: RID, mode: CCDMode) virtual required
void | _body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant) virtual required
void | _body_set_max_contacts_reported(body: RID, amount: int) virtual required
void | _body_set_mode(body: RID, mode: BodyMode) virtual required
void | _body_set_omit_force_integration(body: RID, enable: bool) virtual required
void | _body_set_param(body: RID, param: BodyParameter, value: Variant) virtual required
void | _body_set_pickable(body: RID, pickable: bool) virtual required
void | _body_set_shape(body: RID, shape_idx: int, shape: RID) virtual required
void | _body_set_shape_as_one_way_collision(body: RID, shape_idx: int, enable: bool, margin: float, direction: Vector2) virtual required
void | _body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool) virtual required
void | _body_set_shape_transform(body: RID, shape_idx: int, transform: Transform2D) virtual required
void | _body_set_space(body: RID, space: RID) virtual required
void | _body_set_state(body: RID, state: BodyState, value: Variant) virtual required
void | _body_set_state_sync_callback(body: RID, callable: Callable) virtual required
bool | _body_test_motion(body: RID, from: Transform2D, motion: Vector2, margin: float, collide_separation_ray: bool, recovery_as_collision: bool, r_result: PhysicsServer2DExtensionMotionResult*) virtual required const
RID | _capsule_shape_create() virtual required
RID | _circle_shape_create() virtual required
RID | _concave_polygon_shape_create() virtual required
RID | _convex_polygon_shape_create() virtual required
float | _damped_spring_joint_get_param(joint: RID, param: DampedSpringParam) virtual required const
void | _damped_spring_joint_set_param(joint: RID, param: DampedSpringParam, value: float) virtual required
void | _end_sync() virtual required
void | _finish() virtual required
void | _flush_queries() virtual required
void | _free_rid(rid: RID) virtual required
int | _get_process_info(process_info: ProcessInfo) virtual required
void | _init() virtual required
bool | _is_flushing_queries() virtual required const
void | _joint_clear(joint: RID) virtual required
RID | _joint_create() virtual required
void | _joint_disable_collisions_between_bodies(joint: RID, disable: bool) virtual required
float | _joint_get_param(joint: RID, param: JointParam) virtual required const
JointType | _joint_get_type(joint: RID) virtual required const
bool | _joint_is_disabled_collisions_between_bodies(joint: RID) virtual required const
void | _joint_make_damped_spring(joint: RID, anchor_a: Vector2, anchor_b: Vector2, body_a: RID, body_b: RID) virtual required
void | _joint_make_groove(joint: RID, a_groove1: Vector2, a_groove2: Vector2, b_anchor: Vector2, body_a: RID, body_b: RID) virtual required
void | _joint_make_pin(joint: RID, anchor: Vector2, body_a: RID, body_b: RID) virtual required
void | _joint_set_param(joint: RID, param: JointParam, value: float) virtual required
bool | _pin_joint_get_flag(joint: RID, flag: PinJointFlag) virtual required const
float | _pin_joint_get_param(joint: RID, param: PinJointParam) virtual required const
void | _pin_joint_set_flag(joint: RID, flag: PinJointFlag, enabled: bool) virtual required
void | _pin_joint_set_param(joint: RID, param: PinJointParam, value: float) virtual required
RID | _rectangle_shape_create() virtual required
RID | _segment_shape_create() virtual required
RID | _separation_ray_shape_create() virtual required
void | _set_active(active: bool) virtual required
bool | _shape_collide(shape_A: RID, xform_A: Transform2D, motion_A: Vector2, shape_B: RID, xform_B: Transform2D, motion_B: Vector2, r_results: void*, result_max: int, r_result_count: int32_t*) virtual required
float | _shape_get_custom_solver_bias(shape: RID) virtual required const
Variant | _shape_get_data(shape: RID) virtual required const
ShapeType | _shape_get_type(shape: RID) virtual required const
void | _shape_set_custom_solver_bias(shape: RID, bias: float) virtual required
void | _shape_set_data(shape: RID, data: Variant) virtual required
RID | _space_create() virtual required
int | _space_get_contact_count(space: RID) virtual required const
PackedVector2Array | _space_get_contacts(space: RID) virtual required const
PhysicsDirectSpaceState2D | _space_get_direct_state(space: RID) virtual required
float | _space_get_param(space: RID, param: SpaceParameter) virtual required const
bool | _space_is_active(space: RID) virtual required const
void | _space_set_active(space: RID, active: bool) virtual required
void | _space_set_debug_contacts(space: RID, max_contacts: int) virtual required
void | _space_set_param(space: RID, param: SpaceParameter, value: float) virtual required
void | _step(step: float) virtual required
void | _sync() virtual required
RID | _world_boundary_shape_create() virtual required
bool | body_test_motion_is_excluding_body(body: RID) const
bool | body_test_motion_is_excluding_object(object: int) const

---

## Method Descriptions

void _area_add_shape(area: RID, shape: RID, transform: Transform2D, disabled: bool) virtual required 

Overridable version of PhysicsServer2D.area_add_shape().

---

void _area_attach_canvas_instance_id(area: RID, id: int) virtual required 

Overridable version of PhysicsServer2D.area_attach_canvas_instance_id().

---

void _area_attach_object_instance_id(area: RID, id: int) virtual required 

Overridable version of PhysicsServer2D.area_attach_object_instance_id().

---

void _area_clear_shapes(area: RID) virtual required 

Overridable version of PhysicsServer2D.area_clear_shapes().

---

RID _area_create() virtual required 

Overridable version of PhysicsServer2D.area_create().

---

int _area_get_canvas_instance_id(area: RID) virtual required const 

Overridable version of PhysicsServer2D.area_get_canvas_instance_id().

---

int _area_get_collision_layer(area: RID) virtual required const 

Overridable version of PhysicsServer2D.area_get_collision_layer().

---

int _area_get_collision_mask(area: RID) virtual required const 

Overridable version of PhysicsServer2D.area_get_collision_mask().

---

int _area_get_object_instance_id(area: RID) virtual required const 

Overridable version of PhysicsServer2D.area_get_object_instance_id().

---

Variant _area_get_param(area: RID, param: AreaParameter) virtual required const 

Overridable version of PhysicsServer2D.area_get_param().

---

RID _area_get_shape(area: RID, shape_idx: int) virtual required const 

Overridable version of PhysicsServer2D.area_get_shape().

---

int _area_get_shape_count(area: RID) virtual required const 

Overridable version of PhysicsServer2D.area_get_shape_count().

---

Transform2D _area_get_shape_transform(area: RID, shape_idx: int) virtual required const 

Overridable version of PhysicsServer2D.area_get_shape_transform().

---

RID _area_get_space(area: RID) virtual required const 

Overridable version of PhysicsServer2D.area_get_space().

---

Transform2D _area_get_transform(area: RID) virtual required const 

Overridable version of PhysicsServer2D.area_get_transform().

---

void _area_remove_shape(area: RID, shape_idx: int) virtual required 

Overridable version of PhysicsServer2D.area_remove_shape().

---

void _area_set_area_monitor_callback(area: RID, callback: Callable) virtual required 

Overridable version of PhysicsServer2D.area_set_area_monitor_callback().

---

void _area_set_collision_layer(area: RID, layer: int) virtual required 

Overridable version of PhysicsServer2D.area_set_collision_layer().

---

void _area_set_collision_mask(area: RID, mask: int) virtual required 

Overridable version of PhysicsServer2D.area_set_collision_mask().

---

void _area_set_monitor_callback(area: RID, callback: Callable) virtual required 

Overridable version of PhysicsServer2D.area_set_monitor_callback().

---

void _area_set_monitorable(area: RID, monitorable: bool) virtual required 

Overridable version of PhysicsServer2D.area_set_monitorable().

---

void _area_set_param(area: RID, param: AreaParameter, value: Variant) virtual required 

Overridable version of PhysicsServer2D.area_set_param().

---

void _area_set_pickable(area: RID, pickable: bool) virtual required 

If set to true, allows the area with the given RID to detect mouse inputs when the mouse cursor is hovering on it.

Overridable version of PhysicsServer2D's internal area_set_pickable method. Corresponds to CollisionObject2D.input_pickable.

---

void _area_set_shape(area: RID, shape_idx: int, shape: RID) virtual required 

Overridable version of PhysicsServer2D.area_set_shape().

---

void _area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool) virtual required 

Overridable version of PhysicsServer2D.area_set_shape_disabled().

---

void _area_set_shape_transform(area: RID, shape_idx: int, transform: Transform2D) virtual required 

Overridable version of PhysicsServer2D.area_set_shape_transform().

---

void _area_set_space(area: RID, space: RID) virtual required 

Overridable version of PhysicsServer2D.area_set_space().

---

void _area_set_transform(area: RID, transform: Transform2D) virtual required 

Overridable version of PhysicsServer2D.area_set_transform().

---

void _body_add_collision_exception(body: RID, excepted_body: RID) virtual required 

Overridable version of PhysicsServer2D.body_add_collision_exception().

---

void _body_add_constant_central_force(body: RID, force: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_add_constant_central_force().

---

void _body_add_constant_force(body: RID, force: Vector2, position: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_add_constant_force().

---

void _body_add_constant_torque(body: RID, torque: float) virtual required 

Overridable version of PhysicsServer2D.body_add_constant_torque().

---

void _body_add_shape(body: RID, shape: RID, transform: Transform2D, disabled: bool) virtual required 

Overridable version of PhysicsServer2D.body_add_shape().

---

void _body_apply_central_force(body: RID, force: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_apply_central_force().

---

void _body_apply_central_impulse(body: RID, impulse: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_apply_central_impulse().

---

void _body_apply_force(body: RID, force: Vector2, position: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_apply_force().

---

void _body_apply_impulse(body: RID, impulse: Vector2, position: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_apply_impulse().

---

void _body_apply_torque(body: RID, torque: float) virtual required 

Overridable version of PhysicsServer2D.body_apply_torque().

---

void _body_apply_torque_impulse(body: RID, impulse: float) virtual required 

Overridable version of PhysicsServer2D.body_apply_torque_impulse().

---

void _body_attach_canvas_instance_id(body: RID, id: int) virtual required 

Overridable version of PhysicsServer2D.body_attach_canvas_instance_id().

---

void _body_attach_object_instance_id(body: RID, id: int) virtual required 

Overridable version of PhysicsServer2D.body_attach_object_instance_id().

---

void _body_clear_shapes(body: RID) virtual required 

Overridable version of PhysicsServer2D.body_clear_shapes().

---

bool _body_collide_shape(body: RID, body_shape: int, shape: RID, shape_xform: Transform2D, motion: Vector2, r_results: void*, result_max: int, r_result_count: int32_t*) virtual required 

Given a body, a shape, and their respective parameters, this method should return true if a collision between the two would occur, with additional details passed in r_results.

Overridable version of PhysicsServer2D's internal shape_collide method. Corresponds to PhysicsDirectSpaceState2D.collide_shape().

---

RID _body_create() virtual required 

Overridable version of PhysicsServer2D.body_create().

---

int _body_get_canvas_instance_id(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_canvas_instance_id().

---

Array[RID] _body_get_collision_exceptions(body: RID) virtual required const 

Returns the RIDs of all bodies added as collision exceptions for the given body. See also _body_add_collision_exception() and _body_remove_collision_exception().

Overridable version of PhysicsServer2D's internal body_get_collision_exceptions method. Corresponds to PhysicsBody2D.get_collision_exceptions().

---

int _body_get_collision_layer(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_collision_layer().

---

int _body_get_collision_mask(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_collision_mask().

---

float _body_get_collision_priority(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_collision_priority().

---

Vector2 _body_get_constant_force(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_constant_force().

---

float _body_get_constant_torque(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_constant_torque().

---

float _body_get_contacts_reported_depth_threshold(body: RID) virtual required const 

Overridable version of PhysicsServer2D's internal body_get_contacts_reported_depth_threshold method.

Note: This method is currently unused by Godot's default physics implementation.

---

CCDMode _body_get_continuous_collision_detection_mode(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_continuous_collision_detection_mode().

---

PhysicsDirectBodyState2D _body_get_direct_state(body: RID) virtual required 

Overridable version of PhysicsServer2D.body_get_direct_state().

---

int _body_get_max_contacts_reported(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_max_contacts_reported().

---

BodyMode _body_get_mode(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_mode().

---

int _body_get_object_instance_id(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_object_instance_id().

---

Variant _body_get_param(body: RID, param: BodyParameter) virtual required const 

Overridable version of PhysicsServer2D.body_get_param().

---

RID _body_get_shape(body: RID, shape_idx: int) virtual required const 

Overridable version of PhysicsServer2D.body_get_shape().

---

int _body_get_shape_count(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_shape_count().

---

Transform2D _body_get_shape_transform(body: RID, shape_idx: int) virtual required const 

Overridable version of PhysicsServer2D.body_get_shape_transform().

---

RID _body_get_space(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_get_space().

---

Variant _body_get_state(body: RID, state: BodyState) virtual required const 

Overridable version of PhysicsServer2D.body_get_state().

---

bool _body_is_omitting_force_integration(body: RID) virtual required const 

Overridable version of PhysicsServer2D.body_is_omitting_force_integration().

---

void _body_remove_collision_exception(body: RID, excepted_body: RID) virtual required 

Overridable version of PhysicsServer2D.body_remove_collision_exception().

---

void _body_remove_shape(body: RID, shape_idx: int) virtual required 

Overridable version of PhysicsServer2D.body_remove_shape().

---

void _body_reset_mass_properties(body: RID) virtual required 

Overridable version of PhysicsServer2D.body_reset_mass_properties().

---

void _body_set_axis_velocity(body: RID, axis_velocity: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_set_axis_velocity().

---

void _body_set_collision_layer(body: RID, layer: int) virtual required 

Overridable version of PhysicsServer2D.body_set_collision_layer().

---

void _body_set_collision_mask(body: RID, mask: int) virtual required 

Overridable version of PhysicsServer2D.body_set_collision_mask().

---

void _body_set_collision_priority(body: RID, priority: float) virtual required 

Overridable version of PhysicsServer2D.body_set_collision_priority().

---

void _body_set_constant_force(body: RID, force: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_set_constant_force().

---

void _body_set_constant_torque(body: RID, torque: float) virtual required 

Overridable version of PhysicsServer2D.body_set_constant_torque().

---

void _body_set_contacts_reported_depth_threshold(body: RID, threshold: float) virtual required 

Overridable version of PhysicsServer2D's internal body_set_contacts_reported_depth_threshold method.

Note: This method is currently unused by Godot's default physics implementation.

---

void _body_set_continuous_collision_detection_mode(body: RID, mode: CCDMode) virtual required 

Overridable version of PhysicsServer2D.body_set_continuous_collision_detection_mode().

---

void _body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant) virtual required 

Overridable version of PhysicsServer2D.body_set_force_integration_callback().

---

void _body_set_max_contacts_reported(body: RID, amount: int) virtual required 

Overridable version of PhysicsServer2D.body_set_max_contacts_reported().

---

void _body_set_mode(body: RID, mode: BodyMode) virtual required 

Overridable version of PhysicsServer2D.body_set_mode().

---

void _body_set_omit_force_integration(body: RID, enable: bool) virtual required 

Overridable version of PhysicsServer2D.body_set_omit_force_integration().

---

void _body_set_param(body: RID, param: BodyParameter, value: Variant) virtual required 

Overridable version of PhysicsServer2D.body_set_param().

---

void _body_set_pickable(body: RID, pickable: bool) virtual required 

If set to true, allows the body with the given RID to detect mouse inputs when the mouse cursor is hovering on it.

Overridable version of PhysicsServer2D's internal body_set_pickable method. Corresponds to CollisionObject2D.input_pickable.

---

void _body_set_shape(body: RID, shape_idx: int, shape: RID) virtual required 

Overridable version of PhysicsServer2D.body_set_shape().

---

void _body_set_shape_as_one_way_collision(body: RID, shape_idx: int, enable: bool, margin: float, direction: Vector2) virtual required 

Overridable version of PhysicsServer2D.body_set_shape_as_one_way_collision().

---

void _body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool) virtual required 

Overridable version of PhysicsServer2D.body_set_shape_disabled().

---

void _body_set_shape_transform(body: RID, shape_idx: int, transform: Transform2D) virtual required 

Overridable version of PhysicsServer2D.body_set_shape_transform().

---

void _body_set_space(body: RID, space: RID) virtual required 

Overridable version of PhysicsServer2D.body_set_space().

---

void _body_set_state(body: RID, state: BodyState, value: Variant) virtual required 

Overridable version of PhysicsServer2D.body_set_state().

---

void _body_set_state_sync_callback(body: RID, callable: Callable) virtual required 

Assigns the body to call the given callable during the synchronization phase of the loop, before _step() is called. See also _sync().

Overridable version of PhysicsServer2D.body_set_state_sync_callback().

---

bool _body_test_motion(body: RID, from: Transform2D, motion: Vector2, margin: float, collide_separation_ray: bool, recovery_as_collision: bool, r_result: PhysicsServer2DExtensionMotionResult*) virtual required const 

Overridable version of PhysicsServer2D.body_test_motion(). Unlike the exposed implementation, this method does not receive all of the arguments inside a PhysicsTestMotionParameters2D.

---

RID _capsule_shape_create() virtual required 

Overridable version of PhysicsServer2D.capsule_shape_create().

---

RID _circle_shape_create() virtual required 

Overridable version of PhysicsServer2D.circle_shape_create().

---

RID _concave_polygon_shape_create() virtual required 

Overridable version of PhysicsServer2D.concave_polygon_shape_create().

---

RID _convex_polygon_shape_create() virtual required 

Overridable version of PhysicsServer2D.convex_polygon_shape_create().

---

float _damped_spring_joint_get_param(joint: RID, param: DampedSpringParam) virtual required const 

Overridable version of PhysicsServer2D.damped_spring_joint_get_param().

---

void _damped_spring_joint_set_param(joint: RID, param: DampedSpringParam, value: float) virtual required 

Overridable version of PhysicsServer2D.damped_spring_joint_set_param().

---

void _end_sync() virtual required 

Called to indicate that the physics server has stopped synchronizing. It is in the loop's iteration/physics phase, and can access physics objects even if running on a separate thread. See also _sync().

Overridable version of PhysicsServer2D's internal end_sync method.

---

void _finish() virtual required 

Called when the main loop finalizes to shut down the physics server. See also MainLoop._finalize() and _init().

Overridable version of PhysicsServer2D's internal finish method.

---

void _flush_queries() virtual required 

Called every physics step before _step() to process all remaining queries.

Overridable version of PhysicsServer2D's internal flush_queries method.

---

void _free_rid(rid: RID) virtual required 

Overridable version of PhysicsServer2D.free_rid().

---

int _get_process_info(process_info: ProcessInfo) virtual required 

Overridable version of PhysicsServer2D.get_process_info().

---

void _init() virtual required 

Called when the main loop is initialized and creates a new instance of this physics server. See also MainLoop._initialize() and _finish().

Overridable version of PhysicsServer2D's internal init method.

---

bool _is_flushing_queries() virtual required const 

Overridable method that should return true when the physics server is processing queries. See also _flush_queries().

Overridable version of PhysicsServer2D's internal is_flushing_queries method.

---

void _joint_clear(joint: RID) virtual required 

Overridable version of PhysicsServer2D.joint_clear().

---

RID _joint_create() virtual required 

Overridable version of PhysicsServer2D.joint_create().

---

void _joint_disable_collisions_between_bodies(joint: RID, disable: bool) virtual required 

Overridable version of PhysicsServer2D.joint_disable_collisions_between_bodies().

---

float _joint_get_param(joint: RID, param: JointParam) virtual required const 

Overridable version of PhysicsServer2D.joint_get_param().

---

JointType _joint_get_type(joint: RID) virtual required const 

Overridable version of PhysicsServer2D.joint_get_type().

---

bool _joint_is_disabled_collisions_between_bodies(joint: RID) virtual required const 

Overridable version of PhysicsServer2D.joint_is_disabled_collisions_between_bodies().

---

void _joint_make_damped_spring(joint: RID, anchor_a: Vector2, anchor_b: Vector2, body_a: RID, body_b: RID) virtual required 

Overridable version of PhysicsServer2D.joint_make_damped_spring().

---

void _joint_make_groove(joint: RID, a_groove1: Vector2, a_groove2: Vector2, b_anchor: Vector2, body_a: RID, body_b: RID) virtual required 

Overridable version of PhysicsServer2D.joint_make_groove().

---

void _joint_make_pin(joint: RID, anchor: Vector2, body_a: RID, body_b: RID) virtual required 

Overridable version of PhysicsServer2D.joint_make_pin().

---

void _joint_set_param(joint: RID, param: JointParam, value: float) virtual required 

Overridable version of PhysicsServer2D.joint_set_param().

---

bool _pin_joint_get_flag(joint: RID, flag: PinJointFlag) virtual required const 

Overridable version of PhysicsServer2D.pin_joint_get_flag().

---

float _pin_joint_get_param(joint: RID, param: PinJointParam) virtual required const 

Overridable version of PhysicsServer2D.pin_joint_get_param().

---

void _pin_joint_set_flag(joint: RID, flag: PinJointFlag, enabled: bool) virtual required 

Overridable version of PhysicsServer2D.pin_joint_set_flag().

---

void _pin_joint_set_param(joint: RID, param: PinJointParam, value: float) virtual required 

Overridable version of PhysicsServer2D.pin_joint_set_param().

---

RID _rectangle_shape_create() virtual required 

Overridable version of PhysicsServer2D.rectangle_shape_create().

---

RID _segment_shape_create() virtual required 

Overridable version of PhysicsServer2D.segment_shape_create().

---

RID _separation_ray_shape_create() virtual required 

Overridable version of PhysicsServer2D.separation_ray_shape_create().

---

void _set_active(active: bool) virtual required 

Overridable version of PhysicsServer2D.set_active().

---

bool _shape_collide(shape_A: RID, xform_A: Transform2D, motion_A: Vector2, shape_B: RID, xform_B: Transform2D, motion_B: Vector2, r_results: void*, result_max: int, r_result_count: int32_t*) virtual required 

Given two shapes and their parameters, should return true if a collision between the two would occur, with additional details passed in r_results.

Overridable version of PhysicsServer2D's internal shape_collide method. Corresponds to PhysicsDirectSpaceState2D.collide_shape().

---

float _shape_get_custom_solver_bias(shape: RID) virtual required const 

Should return the custom solver bias of the given shape, which defines how much bodies are forced to separate on contact when this shape is involved.

Overridable version of PhysicsServer2D's internal shape_get_custom_solver_bias method. Corresponds to Shape2D.custom_solver_bias.

---

Variant _shape_get_data(shape: RID) virtual required const 

Overridable version of PhysicsServer2D.shape_get_data().

---

ShapeType _shape_get_type(shape: RID) virtual required const 

Overridable version of PhysicsServer2D.shape_get_type().

---

void _shape_set_custom_solver_bias(shape: RID, bias: float) virtual required 

Should set the custom solver bias for the given shape. It defines how much bodies are forced to separate on contact.

Overridable version of PhysicsServer2D's internal shape_get_custom_solver_bias method. Corresponds to Shape2D.custom_solver_bias.

---

void _shape_set_data(shape: RID, data: Variant) virtual required 

Overridable version of PhysicsServer2D.shape_set_data().

---

RID _space_create() virtual required 

Overridable version of PhysicsServer2D.space_create().

---

int _space_get_contact_count(space: RID) virtual required const 

Should return how many contacts have occurred during the last physics step in the given space. See also _space_get_contacts() and _space_set_debug_contacts().

Overridable version of PhysicsServer2D's internal space_get_contact_count method.

---

PackedVector2Array _space_get_contacts(space: RID) virtual required const 

Should return the positions of all contacts that have occurred during the last physics step in the given space. See also _space_get_contact_count() and _space_set_debug_contacts().

Overridable version of PhysicsServer2D's internal space_get_contacts method.

---

PhysicsDirectSpaceState2D _space_get_direct_state(space: RID) virtual required 

Overridable version of PhysicsServer2D.space_get_direct_state().

---

float _space_get_param(space: RID, param: SpaceParameter) virtual required const 

Overridable version of PhysicsServer2D.space_get_param().

---

bool _space_is_active(space: RID) virtual required const 

Overridable version of PhysicsServer2D.space_is_active().

---

void _space_set_active(space: RID, active: bool) virtual required 

Overridable version of PhysicsServer2D.space_set_active().

---

void _space_set_debug_contacts(space: RID, max_contacts: int) virtual required 

Used internally to allow the given space to store contact points, up to max_contacts. This is automatically set for the main World2D's space when SceneTree.debug_collisions_hint is true, or by checking "Visible Collision Shapes" in the editor. Only works in debug builds.

Overridable version of PhysicsServer2D's internal space_set_debug_contacts method.

---

void _space_set_param(space: RID, param: SpaceParameter, value: float) virtual required 

Overridable version of PhysicsServer2D.space_set_param().

---

void _step(step: float) virtual required 

Called every physics step to process the physics simulation. step is the time elapsed since the last physics step, in seconds. It is usually the same as the value returned by Node.get_physics_process_delta_time().

Overridable version of PhysicsServer2D's internal step method.

---

void _sync() virtual required 

Called to indicate that the physics server is synchronizing and cannot access physics states if running on a separate thread. See also _end_sync().

Overridable version of PhysicsServer2D's internal sync method.

---

RID _world_boundary_shape_create() virtual required 

Overridable version of PhysicsServer2D.world_boundary_shape_create().

---

bool body_test_motion_is_excluding_body(body: RID) const 

Returns true if the body with the given RID is being excluded from _body_test_motion(). See also Object.get_instance_id().

---

bool body_test_motion_is_excluding_object(object: int) const 

Returns true if the object with the given instance ID is being excluded from _body_test_motion(). See also Object.get_instance_id().
# PhysicsServer2DManager

Inherits: Object

A singleton for managing PhysicsServer2D implementations.

## Description

PhysicsServer2DManager is the API for registering PhysicsServer2D implementations and for setting the default implementation.

Note: It is not possible to switch physics servers at runtime. This class is only used on startup at the server initialization level, by Godot itself and possibly by GDExtensions.

## Methods

void | register_server(name: String, create_callback: Callable)
void | set_default_server(name: String, priority: int)

---

## Method Descriptions

void register_server(name: String, create_callback: Callable) 

Register a PhysicsServer2D implementation by passing a name and a Callable that returns a PhysicsServer2D object.

---

void set_default_server(name: String, priority: int) 

Set the default PhysicsServer2D implementation to the one identified by name, if priority is greater than the priority of the current default implementation.
# PhysicsServer3D

Inherits: Object

Inherited By: PhysicsServer3DExtension

A server interface for low-level 3D physics access.

## Description

PhysicsServer3D is the server responsible for all 3D physics. It can directly create and manipulate all physics objects:

- A space is a self-contained world for a physics simulation. It contains bodies, areas, and joints. Its state can be queried for collision and intersection information, and several parameters of the simulation can be modified.
- A shape is a geometric shape such as a sphere, a box, a cylinder, or a polygon. It can be used for collision detection by adding it to a body/area, possibly with an extra transformation relative to the body/area's origin. Bodies/areas can have multiple (transformed) shapes added to them, and a single shape can be added to bodies/areas multiple times with different local transformations.
- A body is a physical object which can be in static, kinematic, or rigid mode. Its state (such as position and velocity) can be queried and updated. A force integration callback can be set to customize the body's physics.
- An area is a region in space which can be used to detect bodies and areas entering and exiting it. A body monitoring callback can be set to report entering/exiting body shapes, and similarly an area monitoring callback can be set. Gravity and damping can be overridden within the area by setting area parameters.
- A joint is a constraint, either between two bodies or on one body relative to a point. Parameters such as the joint bias and the rest length of a spring joint can be adjusted.

Physics objects in PhysicsServer3D may be created and manipulated independently; they do not have to be tied to nodes in the scene tree.

Note: All the 3D physics nodes use the physics server internally. Adding a physics node to the scene tree will cause a corresponding physics object to be created in the physics server. A rigid body node registers a callback that updates the node's transform with the transform of the respective body object in the physics server (every physics update). An area node registers a callback to inform the area node about overlaps with the respective area object in the physics server. The raycast node queries the direct state of the relevant space in the physics server.

## Methods

void | area_add_shape(area: RID, shape: RID, transform: Transform3D = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0), disabled: bool = false)
void | area_attach_object_instance_id(area: RID, id: int)
void | area_clear_shapes(area: RID)
RID | area_create()
int | area_get_collision_layer(area: RID) const
int | area_get_collision_mask(area: RID) const
int | area_get_object_instance_id(area: RID) const
Variant | area_get_param(area: RID, param: AreaParameter) const
RID | area_get_shape(area: RID, shape_idx: int) const
int | area_get_shape_count(area: RID) const
Transform3D | area_get_shape_transform(area: RID, shape_idx: int) const
RID | area_get_space(area: RID) const
Transform3D | area_get_transform(area: RID) const
void | area_remove_shape(area: RID, shape_idx: int)
void | area_set_area_monitor_callback(area: RID, callback: Callable)
void | area_set_collision_layer(area: RID, layer: int)
void | area_set_collision_mask(area: RID, mask: int)
void | area_set_monitor_callback(area: RID, callback: Callable)
void | area_set_monitorable(area: RID, monitorable: bool)
void | area_set_param(area: RID, param: AreaParameter, value: Variant)
void | area_set_ray_pickable(area: RID, enable: bool)
void | area_set_shape(area: RID, shape_idx: int, shape: RID)
void | area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool)
void | area_set_shape_transform(area: RID, shape_idx: int, transform: Transform3D)
void | area_set_space(area: RID, space: RID)
void | area_set_transform(area: RID, transform: Transform3D)
void | body_add_collision_exception(body: RID, excepted_body: RID)
void | body_add_constant_central_force(body: RID, force: Vector3)
void | body_add_constant_force(body: RID, force: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | body_add_constant_torque(body: RID, torque: Vector3)
void | body_add_shape(body: RID, shape: RID, transform: Transform3D = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0), disabled: bool = false)
void | body_apply_central_force(body: RID, force: Vector3)
void | body_apply_central_impulse(body: RID, impulse: Vector3)
void | body_apply_force(body: RID, force: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | body_apply_impulse(body: RID, impulse: Vector3, position: Vector3 = Vector3(0, 0, 0))
void | body_apply_torque(body: RID, torque: Vector3)
void | body_apply_torque_impulse(body: RID, impulse: Vector3)
void | body_attach_object_instance_id(body: RID, id: int)
void | body_clear_shapes(body: RID)
RID | body_create()
int | body_get_collision_layer(body: RID) const
int | body_get_collision_mask(body: RID) const
float | body_get_collision_priority(body: RID) const
Vector3 | body_get_constant_force(body: RID) const
Vector3 | body_get_constant_torque(body: RID) const
PhysicsDirectBodyState3D | body_get_direct_state(body: RID)
int | body_get_max_contacts_reported(body: RID) const
BodyMode | body_get_mode(body: RID) const
int | body_get_object_instance_id(body: RID) const
Variant | body_get_param(body: RID, param: BodyParameter) const
RID | body_get_shape(body: RID, shape_idx: int) const
int | body_get_shape_count(body: RID) const
Transform3D | body_get_shape_transform(body: RID, shape_idx: int) const
RID | body_get_space(body: RID) const
Variant | body_get_state(body: RID, state: BodyState) const
bool | body_is_axis_locked(body: RID, axis: BodyAxis) const
bool | body_is_continuous_collision_detection_enabled(body: RID) const
bool | body_is_omitting_force_integration(body: RID) const
void | body_remove_collision_exception(body: RID, excepted_body: RID)
void | body_remove_shape(body: RID, shape_idx: int)
void | body_reset_mass_properties(body: RID)
void | body_set_axis_lock(body: RID, axis: BodyAxis, lock: bool)
void | body_set_axis_velocity(body: RID, axis_velocity: Vector3)
void | body_set_collision_layer(body: RID, layer: int)
void | body_set_collision_mask(body: RID, mask: int)
void | body_set_collision_priority(body: RID, priority: float)
void | body_set_constant_force(body: RID, force: Vector3)
void | body_set_constant_torque(body: RID, torque: Vector3)
void | body_set_enable_continuous_collision_detection(body: RID, enable: bool)
void | body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant = null)
void | body_set_max_contacts_reported(body: RID, amount: int)
void | body_set_mode(body: RID, mode: BodyMode)
void | body_set_omit_force_integration(body: RID, enable: bool)
void | body_set_param(body: RID, param: BodyParameter, value: Variant)
void | body_set_ray_pickable(body: RID, enable: bool)
void | body_set_shape(body: RID, shape_idx: int, shape: RID)
void | body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool)
void | body_set_shape_transform(body: RID, shape_idx: int, transform: Transform3D)
void | body_set_space(body: RID, space: RID)
void | body_set_state(body: RID, state: BodyState, value: Variant)
void | body_set_state_sync_callback(body: RID, callable: Callable)
bool | body_test_motion(body: RID, parameters: PhysicsTestMotionParameters3D, result: PhysicsTestMotionResult3D = null)
RID | box_shape_create()
RID | capsule_shape_create()
RID | concave_polygon_shape_create()
float | cone_twist_joint_get_param(joint: RID, param: ConeTwistJointParam) const
void | cone_twist_joint_set_param(joint: RID, param: ConeTwistJointParam, value: float)
RID | convex_polygon_shape_create()
RID | custom_shape_create()
RID | cylinder_shape_create()
void | free_rid(rid: RID)
bool | generic_6dof_joint_get_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag) const
float | generic_6dof_joint_get_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam) const
void | generic_6dof_joint_set_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag, enable: bool)
void | generic_6dof_joint_set_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam, value: float)
int | get_process_info(process_info: ProcessInfo)
RID | heightmap_shape_create()
bool | hinge_joint_get_flag(joint: RID, flag: HingeJointFlag) const
float | hinge_joint_get_param(joint: RID, param: HingeJointParam) const
void | hinge_joint_set_flag(joint: RID, flag: HingeJointFlag, enabled: bool)
void | hinge_joint_set_param(joint: RID, param: HingeJointParam, value: float)
void | joint_clear(joint: RID)
RID | joint_create()
void | joint_disable_collisions_between_bodies(joint: RID, disable: bool)
int | joint_get_solver_priority(joint: RID) const
JointType | joint_get_type(joint: RID) const
bool | joint_is_disabled_collisions_between_bodies(joint: RID) const
void | joint_make_cone_twist(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D)
void | joint_make_generic_6dof(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D)
void | joint_make_hinge(joint: RID, body_A: RID, hinge_A: Transform3D, body_B: RID, hinge_B: Transform3D)
void | joint_make_pin(joint: RID, body_A: RID, local_A: Vector3, body_B: RID, local_B: Vector3)
void | joint_make_slider(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D)
void | joint_set_solver_priority(joint: RID, priority: int)
Vector3 | pin_joint_get_local_a(joint: RID) const
Vector3 | pin_joint_get_local_b(joint: RID) const
float | pin_joint_get_param(joint: RID, param: PinJointParam) const
void | pin_joint_set_local_a(joint: RID, local_A: Vector3)
void | pin_joint_set_local_b(joint: RID, local_B: Vector3)
void | pin_joint_set_param(joint: RID, param: PinJointParam, value: float)
RID | separation_ray_shape_create()
void | set_active(active: bool)
Variant | shape_get_data(shape: RID) const
float | shape_get_margin(shape: RID) const
ShapeType | shape_get_type(shape: RID) const
void | shape_set_data(shape: RID, data: Variant)
void | shape_set_margin(shape: RID, margin: float)
float | slider_joint_get_param(joint: RID, param: SliderJointParam) const
void | slider_joint_set_param(joint: RID, param: SliderJointParam, value: float)
void | soft_body_add_collision_exception(body: RID, body_b: RID)
void | soft_body_apply_central_force(body: RID, force: Vector3)
void | soft_body_apply_central_impulse(body: RID, impulse: Vector3)
void | soft_body_apply_point_force(body: RID, point_index: int, force: Vector3)
void | soft_body_apply_point_impulse(body: RID, point_index: int, impulse: Vector3)
RID | soft_body_create()
AABB | soft_body_get_bounds(body: RID) const
int | soft_body_get_collision_layer(body: RID) const
int | soft_body_get_collision_mask(body: RID) const
float | soft_body_get_damping_coefficient(body: RID) const
float | soft_body_get_drag_coefficient(body: RID) const
float | soft_body_get_linear_stiffness(body: RID) const
Vector3 | soft_body_get_point_global_position(body: RID, point_index: int) const
float | soft_body_get_pressure_coefficient(body: RID) const
float | soft_body_get_shrinking_factor(body: RID) const
int | soft_body_get_simulation_precision(body: RID) const
RID | soft_body_get_space(body: RID) const
Variant | soft_body_get_state(body: RID, state: BodyState) const
float | soft_body_get_total_mass(body: RID) const
bool | soft_body_is_point_pinned(body: RID, point_index: int) const
void | soft_body_move_point(body: RID, point_index: int, global_position: Vector3)
void | soft_body_pin_point(body: RID, point_index: int, pin: bool)
void | soft_body_remove_all_pinned_points(body: RID)
void | soft_body_remove_collision_exception(body: RID, body_b: RID)
void | soft_body_set_collision_layer(body: RID, layer: int)
void | soft_body_set_collision_mask(body: RID, mask: int)
void | soft_body_set_damping_coefficient(body: RID, damping_coefficient: float)
void | soft_body_set_drag_coefficient(body: RID, drag_coefficient: float)
void | soft_body_set_linear_stiffness(body: RID, stiffness: float)
void | soft_body_set_mesh(body: RID, mesh: RID)
void | soft_body_set_pressure_coefficient(body: RID, pressure_coefficient: float)
void | soft_body_set_ray_pickable(body: RID, enable: bool)
void | soft_body_set_shrinking_factor(body: RID, shrinking_factor: float)
void | soft_body_set_simulation_precision(body: RID, simulation_precision: int)
void | soft_body_set_space(body: RID, space: RID)
void | soft_body_set_state(body: RID, state: BodyState, variant: Variant)
void | soft_body_set_total_mass(body: RID, total_mass: float)
void | soft_body_set_transform(body: RID, transform: Transform3D)
void | soft_body_update_rendering_server(body: RID, rendering_server_handler: PhysicsServer3DRenderingServerHandler)
RID | space_create()
PhysicsDirectSpaceState3D | space_get_direct_state(space: RID)
float | space_get_param(space: RID, param: SpaceParameter) const
bool | space_is_active(space: RID) const
void | space_set_active(space: RID, active: bool)
void | space_set_param(space: RID, param: SpaceParameter, value: float)
RID | sphere_shape_create()
RID | world_boundary_shape_create()

---

## Enumerations

enum JointType
JointType JOINT_TYPE_PIN = 0

The Joint3D is a PinJoint3D.

JointType JOINT_TYPE_HINGE = 1

The Joint3D is a HingeJoint3D.

JointType JOINT_TYPE_SLIDER = 2

The Joint3D is a SliderJoint3D.

JointType JOINT_TYPE_CONE_TWIST = 3

The Joint3D is a ConeTwistJoint3D.

JointType JOINT_TYPE_6DOF = 4

The Joint3D is a Generic6DOFJoint3D.

JointType JOINT_TYPE_MAX = 5

Represents the size of the JointType enum.

---

enum PinJointParam
PinJointParam PIN_JOINT_BIAS = 0

The strength with which the pinned objects try to stay in positional relation to each other. The higher, the stronger.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

PinJointParam PIN_JOINT_DAMPING = 1

The strength with which the pinned objects try to stay in velocity relation to each other. The higher, the stronger.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

PinJointParam PIN_JOINT_IMPULSE_CLAMP = 2

If above 0, this value is the maximum value for an impulse that this Joint3D puts on its ends.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

---

enum HingeJointParam
HingeJointParam HINGE_JOINT_BIAS = 0

The speed with which the two bodies get pulled together when they move in different directions.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

HingeJointParam HINGE_JOINT_LIMIT_UPPER = 1

The maximum rotation across the Hinge.

HingeJointParam HINGE_JOINT_LIMIT_LOWER = 2

The minimum rotation across the Hinge.

HingeJointParam HINGE_JOINT_LIMIT_BIAS = 3

The speed with which the rotation across the axis perpendicular to the hinge gets corrected.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

HingeJointParam HINGE_JOINT_LIMIT_SOFTNESS = 4

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

HingeJointParam HINGE_JOINT_LIMIT_RELAXATION = 5

The lower this value, the more the rotation gets slowed down.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

HingeJointParam HINGE_JOINT_MOTOR_TARGET_VELOCITY = 6

Target speed for the motor.

HingeJointParam HINGE_JOINT_MOTOR_MAX_IMPULSE = 7

Maximum acceleration for the motor.

---

enum HingeJointFlag
HingeJointFlag HINGE_JOINT_FLAG_USE_LIMIT = 0

If true, the Hinge has a maximum and a minimum rotation.

HingeJointFlag HINGE_JOINT_FLAG_ENABLE_MOTOR = 1

If true, a motor turns the Hinge.

---

enum SliderJointParam
SliderJointParam SLIDER_JOINT_LINEAR_LIMIT_UPPER = 0

The maximum difference between the pivot points on their X axis before damping happens.

SliderJointParam SLIDER_JOINT_LINEAR_LIMIT_LOWER = 1

The minimum difference between the pivot points on their X axis before damping happens.

SliderJointParam SLIDER_JOINT_LINEAR_LIMIT_SOFTNESS = 2

A factor applied to the movement across the slider axis once the limits get surpassed. The lower, the slower the movement.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_LIMIT_RESTITUTION = 3

The amount of restitution once the limits are surpassed. The lower, the more velocity-energy gets lost.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_LIMIT_DAMPING = 4

The amount of damping once the slider limits are surpassed.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_MOTION_SOFTNESS = 5

A factor applied to the movement across the slider axis as long as the slider is in the limits. The lower, the slower the movement.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_MOTION_RESTITUTION = 6

The amount of restitution inside the slider limits.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_MOTION_DAMPING = 7

The amount of damping inside the slider limits.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_ORTHOGONAL_SOFTNESS = 8

A factor applied to the movement across axes orthogonal to the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_ORTHOGONAL_RESTITUTION = 9

The amount of restitution when movement is across axes orthogonal to the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_LINEAR_ORTHOGONAL_DAMPING = 10

The amount of damping when movement is across axes orthogonal to the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_LIMIT_UPPER = 11

The upper limit of rotation in the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_LIMIT_LOWER = 12

The lower limit of rotation in the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_LIMIT_SOFTNESS = 13

A factor applied to the all rotation once the limit is surpassed.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_LIMIT_RESTITUTION = 14

The amount of restitution of the rotation when the limit is surpassed.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_LIMIT_DAMPING = 15

The amount of damping of the rotation when the limit is surpassed.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_MOTION_SOFTNESS = 16

A factor that gets applied to the all rotation in the limits.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_MOTION_RESTITUTION = 17

The amount of restitution of the rotation in the limits.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_MOTION_DAMPING = 18

The amount of damping of the rotation in the limits.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_ORTHOGONAL_SOFTNESS = 19

A factor that gets applied to the all rotation across axes orthogonal to the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_ORTHOGONAL_RESTITUTION = 20

The amount of restitution of the rotation across axes orthogonal to the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_ANGULAR_ORTHOGONAL_DAMPING = 21

The amount of damping of the rotation across axes orthogonal to the slider.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SliderJointParam SLIDER_JOINT_MAX = 22

Represents the size of the SliderJointParam enum.

---

enum ConeTwistJointParam
ConeTwistJointParam CONE_TWIST_JOINT_SWING_SPAN = 0

Swing is rotation from side to side, around the axis perpendicular to the twist axis.

The swing span defines, how much rotation will not get corrected along the swing axis.

Could be defined as looseness in the ConeTwistJoint3D. If below 0.05, this behavior is locked.

ConeTwistJointParam CONE_TWIST_JOINT_TWIST_SPAN = 1

Twist is the rotation around the twist axis, this value defined how far the joint can twist. Twist is locked if below 0.05.

ConeTwistJointParam CONE_TWIST_JOINT_BIAS = 2

The speed with which the swing or twist will take place. The higher, the faster.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

ConeTwistJointParam CONE_TWIST_JOINT_SOFTNESS = 3

The ease with which the Joint3D twists, if it's too low, it takes more force to twist the joint.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

ConeTwistJointParam CONE_TWIST_JOINT_RELAXATION = 4

Defines, how fast the swing- and twist-speed-difference on both sides gets synced.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

---

enum G6DOFJointAxisParam
G6DOFJointAxisParam G6DOF_JOINT_LINEAR_LOWER_LIMIT = 0

The minimum difference between the pivot points' axes.

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_UPPER_LIMIT = 1

The maximum difference between the pivot points' axes.

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_LIMIT_SOFTNESS = 2

A factor that gets applied to the movement across the axes. The lower, the slower the movement.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_RESTITUTION = 3

The amount of restitution on the axes movement. The lower, the more velocity-energy gets lost.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_DAMPING = 4

The amount of damping that happens at the linear motion across the axes.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_MOTOR_TARGET_VELOCITY = 5

The velocity that the joint's linear motor will attempt to reach.

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_MOTOR_FORCE_LIMIT = 6

The maximum force that the linear motor can apply while trying to reach the target velocity.

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_SPRING_STIFFNESS = 7

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_SPRING_DAMPING = 8

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisParam G6DOF_JOINT_LINEAR_SPRING_EQUILIBRIUM_POINT = 9

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_LOWER_LIMIT = 10

The minimum rotation in negative direction to break loose and rotate around the axes.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_UPPER_LIMIT = 11

The minimum rotation in positive direction to break loose and rotate around the axes.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_LIMIT_SOFTNESS = 12

A factor that gets multiplied onto all rotations across the axes.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_DAMPING = 13

The amount of rotational damping across the axes. The lower, the more damping occurs.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_RESTITUTION = 14

The amount of rotational restitution across the axes. The lower, the more restitution occurs.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_FORCE_LIMIT = 15

The maximum amount of force that can occur, when rotating around the axes.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_ERP = 16

When correcting the crossing of limits in rotation across the axes, this error tolerance factor defines how much the correction gets slowed down. The lower, the slower.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_MOTOR_TARGET_VELOCITY = 17

Target speed for the motor at the axes.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_MOTOR_FORCE_LIMIT = 18

Maximum acceleration for the motor at the axes.

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_SPRING_STIFFNESS = 19

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_SPRING_DAMPING = 20

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisParam G6DOF_JOINT_ANGULAR_SPRING_EQUILIBRIUM_POINT = 21

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisParam G6DOF_JOINT_MAX = 22

Represents the size of the G6DOFJointAxisParam enum.

---

enum G6DOFJointAxisFlag
G6DOFJointAxisFlag G6DOF_JOINT_FLAG_ENABLE_LINEAR_LIMIT = 0

If set, linear motion is possible within the given limits.

G6DOFJointAxisFlag G6DOF_JOINT_FLAG_ENABLE_ANGULAR_LIMIT = 1

If set, rotational motion is possible.

G6DOFJointAxisFlag G6DOF_JOINT_FLAG_ENABLE_ANGULAR_SPRING = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisFlag G6DOF_JOINT_FLAG_ENABLE_LINEAR_SPRING = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

G6DOFJointAxisFlag G6DOF_JOINT_FLAG_ENABLE_MOTOR = 4

If set, there is a rotational motor across these axes.

G6DOFJointAxisFlag G6DOF_JOINT_FLAG_ENABLE_LINEAR_MOTOR = 5

If set, there is a linear motor on this axis that targets a specific velocity.

G6DOFJointAxisFlag G6DOF_JOINT_FLAG_MAX = 6

Represents the size of the G6DOFJointAxisFlag enum.

---

enum ShapeType
ShapeType SHAPE_WORLD_BOUNDARY = 0

Constant for creating a world boundary shape (used by the WorldBoundaryShape3D resource).

ShapeType SHAPE_SEPARATION_RAY = 1

Constant for creating a separation ray shape (used by the SeparationRayShape3D resource).

ShapeType SHAPE_SPHERE = 2

Constant for creating a sphere shape (used by the SphereShape3D resource).

ShapeType SHAPE_BOX = 3

Constant for creating a box shape (used by the BoxShape3D resource).

ShapeType SHAPE_CAPSULE = 4

Constant for creating a capsule shape (used by the CapsuleShape3D resource).

ShapeType SHAPE_CYLINDER = 5

Constant for creating a cylinder shape (used by the CylinderShape3D resource).

ShapeType SHAPE_CONVEX_POLYGON = 6

Constant for creating a convex polygon shape (used by the ConvexPolygonShape3D resource).

ShapeType SHAPE_CONCAVE_POLYGON = 7

Constant for creating a concave polygon (trimesh) shape (used by the ConcavePolygonShape3D resource).

ShapeType SHAPE_HEIGHTMAP = 8

Constant for creating a heightmap shape (used by the HeightMapShape3D resource).

ShapeType SHAPE_SOFT_BODY = 9

Constant used internally for a soft body shape. Any attempt to create this kind of shape results in an error.

ShapeType SHAPE_CUSTOM = 10

Constant used internally for a custom shape. Any attempt to create this kind of shape results in an error when using Godot Physics or Jolt Physics.

---

enum AreaParameter
AreaParameter AREA_PARAM_GRAVITY_OVERRIDE_MODE = 0

Constant to set/get gravity override mode in an area. See AreaSpaceOverrideMode for possible values.

AreaParameter AREA_PARAM_GRAVITY = 1

Constant to set/get gravity strength in an area.

AreaParameter AREA_PARAM_GRAVITY_VECTOR = 2

Constant to set/get gravity vector/center in an area.

AreaParameter AREA_PARAM_GRAVITY_IS_POINT = 3

Constant to set/get whether the gravity vector of an area is a direction, or a center point.

AreaParameter AREA_PARAM_GRAVITY_POINT_UNIT_DISTANCE = 4

Constant to set/get the distance at which the gravity strength is equal to the gravity controlled by AREA_PARAM_GRAVITY. For example, on a planet 100 meters in radius with a surface gravity of 4.0 m/s², set the gravity to 4.0 and the unit distance to 100.0. The gravity will have falloff according to the inverse square law, so in the example, at 200 meters from the center the gravity will be 1.0 m/s² (twice the distance, 1/4th the gravity), at 50 meters it will be 16.0 m/s² (half the distance, 4x the gravity), and so on.

The above is true only when the unit distance is a positive number. When this is set to 0.0, the gravity will be constant regardless of distance.

AreaParameter AREA_PARAM_LINEAR_DAMP_OVERRIDE_MODE = 5

Constant to set/get linear damping override mode in an area. See AreaSpaceOverrideMode for possible values.

AreaParameter AREA_PARAM_LINEAR_DAMP = 6

Constant to set/get the linear damping factor of an area.

AreaParameter AREA_PARAM_ANGULAR_DAMP_OVERRIDE_MODE = 7

Constant to set/get angular damping override mode in an area. See AreaSpaceOverrideMode for possible values.

AreaParameter AREA_PARAM_ANGULAR_DAMP = 8

Constant to set/get the angular damping factor of an area.

AreaParameter AREA_PARAM_PRIORITY = 9

Constant to set/get the priority (order of processing) of an area.

AreaParameter AREA_PARAM_WIND_FORCE_MAGNITUDE = 10

Constant to set/get the magnitude of area-specific wind force. This wind force only applies to SoftBody3D nodes. Other physics bodies are currently not affected by wind.

AreaParameter AREA_PARAM_WIND_SOURCE = 11

Constant to set/get the 3D vector that specifies the origin from which an area-specific wind blows.

AreaParameter AREA_PARAM_WIND_DIRECTION = 12

Constant to set/get the 3D vector that specifies the direction in which an area-specific wind blows.

AreaParameter AREA_PARAM_WIND_ATTENUATION_FACTOR = 13

Constant to set/get the exponential rate at which wind force decreases with distance from its origin.

---

enum AreaSpaceOverrideMode
AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_DISABLED = 0

This area does not affect gravity/damp. These are generally areas that exist only to detect collisions, and objects entering or exiting them.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_COMBINE = 1

This area adds its gravity/damp values to whatever has been calculated so far. This way, many overlapping areas can combine their physics to make interesting effects.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_COMBINE_REPLACE = 2

This area adds its gravity/damp values to whatever has been calculated so far. Then stops taking into account the rest of the areas, even the default one.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_REPLACE = 3

This area replaces any gravity/damp, even the default one, and stops taking into account the rest of the areas.

AreaSpaceOverrideMode AREA_SPACE_OVERRIDE_REPLACE_COMBINE = 4

This area replaces any gravity/damp calculated so far, but keeps calculating the rest of the areas, down to the default one.

---

enum BodyMode
BodyMode BODY_MODE_STATIC = 0

Constant for static bodies. In this mode, a body can be only moved by user code and doesn't collide with other bodies along its path when moved.

BodyMode BODY_MODE_KINEMATIC = 1

Constant for kinematic bodies. In this mode, a body can be only moved by user code and collides with other bodies along its path.

BodyMode BODY_MODE_RIGID = 2

Constant for rigid bodies. In this mode, a body can be pushed by other bodies and has forces applied.

BodyMode BODY_MODE_RIGID_LINEAR = 3

Constant for linear rigid bodies. In this mode, a body can not rotate, and only its linear velocity is affected by external forces.

---

enum BodyParameter
BodyParameter BODY_PARAM_BOUNCE = 0

Constant to set/get a body's bounce factor.

BodyParameter BODY_PARAM_FRICTION = 1

Constant to set/get a body's friction.

BodyParameter BODY_PARAM_MASS = 2

Constant to set/get a body's mass.

BodyParameter BODY_PARAM_INERTIA = 3

Constant to set/get a body's inertia.

BodyParameter BODY_PARAM_CENTER_OF_MASS = 4

Constant to set/get a body's center of mass position in the body's local coordinate system.

BodyParameter BODY_PARAM_GRAVITY_SCALE = 5

Constant to set/get a body's gravity multiplier.

BodyParameter BODY_PARAM_LINEAR_DAMP_MODE = 6

Constant to set/get a body's linear damping mode. See BodyDampMode for possible values.

BodyParameter BODY_PARAM_ANGULAR_DAMP_MODE = 7

Constant to set/get a body's angular damping mode. See BodyDampMode for possible values.

BodyParameter BODY_PARAM_LINEAR_DAMP = 8

Constant to set/get a body's linear damping factor.

BodyParameter BODY_PARAM_ANGULAR_DAMP = 9

Constant to set/get a body's angular damping factor.

BodyParameter BODY_PARAM_MAX = 10

Represents the size of the BodyParameter enum.

---

enum BodyDampMode
BodyDampMode BODY_DAMP_MODE_COMBINE = 0

The body's damping value is added to any value set in areas or the default value.

BodyDampMode BODY_DAMP_MODE_REPLACE = 1

The body's damping value replaces any value set in areas or the default value.

---

enum BodyState
BodyState BODY_STATE_TRANSFORM = 0

Constant to set/get the current transform matrix of the body.

BodyState BODY_STATE_LINEAR_VELOCITY = 1

Constant to set/get the current linear velocity of the body.

BodyState BODY_STATE_ANGULAR_VELOCITY = 2

Constant to set/get the current angular velocity of the body.

BodyState BODY_STATE_SLEEPING = 3

Constant to sleep/wake up a body, or to get whether it is sleeping.

BodyState BODY_STATE_CAN_SLEEP = 4

Constant to set/get whether the body can sleep.

---

enum AreaBodyStatus
AreaBodyStatus AREA_BODY_ADDED = 0

The value of the first parameter and area callback function receives, when an object enters one of its shapes.

AreaBodyStatus AREA_BODY_REMOVED = 1

The value of the first parameter and area callback function receives, when an object exits one of its shapes.

---

enum ProcessInfo
ProcessInfo INFO_ACTIVE_OBJECTS = 0

Constant to get the number of objects that are not sleeping.

ProcessInfo INFO_COLLISION_PAIRS = 1

Constant to get the number of possible collisions.

ProcessInfo INFO_ISLAND_COUNT = 2

Constant to get the number of space regions where a collision could occur.

---

enum SpaceParameter
SpaceParameter SPACE_PARAM_CONTACT_RECYCLE_RADIUS = 0

Constant to set/get the maximum distance a pair of bodies has to move before their collision status has to be recalculated.

SpaceParameter SPACE_PARAM_CONTACT_MAX_SEPARATION = 1

Constant to set/get the maximum distance a shape can be from another before they are considered separated and the contact is discarded.

SpaceParameter SPACE_PARAM_CONTACT_MAX_ALLOWED_PENETRATION = 2

Constant to set/get the maximum distance a shape can penetrate another shape before it is considered a collision.

SpaceParameter SPACE_PARAM_CONTACT_DEFAULT_BIAS = 3

Constant to set/get the default solver bias for all physics contacts. A solver bias is a factor controlling how much two objects "rebound", after overlapping, to avoid leaving them in that state because of numerical imprecision.

SpaceParameter SPACE_PARAM_BODY_LINEAR_VELOCITY_SLEEP_THRESHOLD = 4

Constant to set/get the threshold linear velocity of activity. A body marked as potentially inactive for both linear and angular velocity will be put to sleep after the time given.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SpaceParameter SPACE_PARAM_BODY_ANGULAR_VELOCITY_SLEEP_THRESHOLD = 5

Constant to set/get the threshold angular velocity of activity. A body marked as potentially inactive for both linear and angular velocity will be put to sleep after the time given.

Note: Only supported when using GodotPhysics3D. This parameter is ignored when using Jolt Physics.

SpaceParameter SPACE_PARAM_BODY_TIME_TO_SLEEP = 6

Constant to set/get the maximum time of activity. A body marked as potentially inactive for both linear and angular velocity will be put to sleep after this time.

SpaceParameter SPACE_PARAM_SOLVER_ITERATIONS = 7

Constant to set/get the number of solver iterations for contacts and constraints. The greater the number of iterations, the more accurate the collisions and constraints will be. However, a greater number of iterations requires more CPU power, which can decrease performance.

---

enum BodyAxis
BodyAxis BODY_AXIS_LINEAR_X = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

BodyAxis BODY_AXIS_LINEAR_Y = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

BodyAxis BODY_AXIS_LINEAR_Z = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

BodyAxis BODY_AXIS_ANGULAR_X = 8

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

BodyAxis BODY_AXIS_ANGULAR_Y = 16

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

BodyAxis BODY_AXIS_ANGULAR_Z = 32

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

void area_add_shape(area: RID, shape: RID, transform: Transform3D = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0), disabled: bool = false) 

Adds a shape to the area, along with a transform matrix. Shapes are usually referenced by their index, so you should track which shape has a given index.

---

void area_attach_object_instance_id(area: RID, id: int) 

Assigns the area to a descendant of Object, so it can exist in the node tree.

---

void area_clear_shapes(area: RID) 

Removes all shapes from an area. It does not delete the shapes, so they can be reassigned later.

---

RID area_create() 

Creates a 3D area object in the physics server, and returns the RID that identifies it. The default settings for the created area include a collision layer and mask set to 1, and monitorable set to false.

Use area_add_shape() to add shapes to it, use area_set_transform() to set its transform, and use area_set_space() to add the area to a space. If you want the area to be detectable use area_set_monitorable().

---

int area_get_collision_layer(area: RID) const 

Returns the physics layer or layers an area belongs to.

---

int area_get_collision_mask(area: RID) const 

Returns the physics layer or layers an area can contact with.

---

int area_get_object_instance_id(area: RID) const 

Gets the instance ID of the object the area is assigned to.

---

Variant area_get_param(area: RID, param: AreaParameter) const 

Returns an area parameter value. A list of available parameters is on the AreaParameter constants.

---

RID area_get_shape(area: RID, shape_idx: int) const 

Returns the RID of the nth shape of an area.

---

int area_get_shape_count(area: RID) const 

Returns the number of shapes assigned to an area.

---

Transform3D area_get_shape_transform(area: RID, shape_idx: int) const 

Returns the transform matrix of a shape within an area.

---

RID area_get_space(area: RID) const 

Returns the space assigned to the area.

---

Transform3D area_get_transform(area: RID) const 

Returns the transform matrix for an area.

---

void area_remove_shape(area: RID, shape_idx: int) 

Removes a shape from an area. It does not delete the shape, so it can be reassigned later.

---

void area_set_area_monitor_callback(area: RID, callback: Callable) 

Sets the area's area monitor callback. This callback will be called when any other (shape of an) area enters or exits (a shape of) the given area, and must take the following five parameters:

1. an integer status: either AREA_BODY_ADDED or AREA_BODY_REMOVED depending on whether the other area's shape entered or exited the area,
2. an RID area_rid: the RID of the other area that entered or exited the area,
3. an integer instance_id: the ObjectID attached to the other area,
4. an integer area_shape_idx: the index of the shape of the other area that entered or exited the area,
5. an integer self_shape_idx: the index of the shape of the area where the other area entered or exited.

By counting (or keeping track of) the shapes that enter and exit, it can be determined if an area (with all its shapes) is entering for the first time or exiting for the last time.

---

void area_set_collision_layer(area: RID, layer: int) 

Assigns the area to one or many physics layers.

---

void area_set_collision_mask(area: RID, mask: int) 

Sets which physics layers the area will monitor.

---

void area_set_monitor_callback(area: RID, callback: Callable) 

Sets the area's body monitor callback. This callback will be called when any other (shape of a) body enters or exits (a shape of) the given area, and must take the following five parameters:

1. an integer status: either AREA_BODY_ADDED or AREA_BODY_REMOVED depending on whether the other body shape entered or exited the area,
2. an RID body_rid: the RID of the body that entered or exited the area,
3. an integer instance_id: the ObjectID attached to the body,
4. an integer body_shape_idx: the index of the shape of the body that entered or exited the area,
5. an integer self_shape_idx: the index of the shape of the area where the body entered or exited.

By counting (or keeping track of) the shapes that enter and exit, it can be determined if a body (with all its shapes) is entering for the first time or exiting for the last time.

---

void area_set_monitorable(area: RID, monitorable: bool) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void area_set_param(area: RID, param: AreaParameter, value: Variant) 

Sets the value for an area parameter. A list of available parameters is on the AreaParameter constants.

---

void area_set_ray_pickable(area: RID, enable: bool) 

Sets object pickable with rays.

---

void area_set_shape(area: RID, shape_idx: int, shape: RID) 

Substitutes a given area shape by another. The old shape is selected by its index, the new one by its RID.

---

void area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void area_set_shape_transform(area: RID, shape_idx: int, transform: Transform3D) 

Sets the transform matrix for an area shape.

---

void area_set_space(area: RID, space: RID) 

Assigns a space to the area.

---

void area_set_transform(area: RID, transform: Transform3D) 

Sets the transform matrix for an area.

---

void body_add_collision_exception(body: RID, excepted_body: RID) 

Adds a body to the list of bodies exempt from collisions.

---

void body_add_constant_central_force(body: RID, force: Vector3) 

Adds a constant directional force without affecting rotation that keeps being applied over time until cleared with body_set_constant_force(body, Vector3(0, 0, 0)).

This is equivalent to using body_add_constant_force() at the body's center of mass.

---

void body_add_constant_force(body: RID, force: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Adds a constant positioned force to the body that keeps being applied over time until cleared with body_set_constant_force(body, Vector3(0, 0, 0)).

position is the offset from the body origin in global coordinates.

---

void body_add_constant_torque(body: RID, torque: Vector3) 

Adds a constant rotational force without affecting position that keeps being applied over time until cleared with body_set_constant_torque(body, Vector3(0, 0, 0)).

---

void body_add_shape(body: RID, shape: RID, transform: Transform3D = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0), disabled: bool = false) 

Adds a shape to the body, along with a transform matrix. Shapes are usually referenced by their index, so you should track which shape has a given index.

---

void body_apply_central_force(body: RID, force: Vector3) 

Applies a directional force without affecting rotation. A force is time dependent and meant to be applied every physics update.

This is equivalent to using body_apply_force() at the body's center of mass.

---

void body_apply_central_impulse(body: RID, impulse: Vector3) 

Applies a directional impulse without affecting rotation.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

This is equivalent to using body_apply_impulse() at the body's center of mass.

---

void body_apply_force(body: RID, force: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Applies a positioned force to the body. A force is time dependent and meant to be applied every physics update.

position is the offset from the body origin in global coordinates.

---

void body_apply_impulse(body: RID, impulse: Vector3, position: Vector3 = Vector3(0, 0, 0)) 

Applies a positioned impulse to the body.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

position is the offset from the body origin in global coordinates.

---

void body_apply_torque(body: RID, torque: Vector3) 

Applies a rotational force without affecting position. A force is time dependent and meant to be applied every physics update.

---

void body_apply_torque_impulse(body: RID, impulse: Vector3) 

Applies a rotational impulse to the body without affecting the position.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

---

void body_attach_object_instance_id(body: RID, id: int) 

Assigns the area to a descendant of Object, so it can exist in the node tree.

---

void body_clear_shapes(body: RID) 

Removes all shapes from a body.

---

RID body_create() 

Creates a 3D body object in the physics server, and returns the RID that identifies it. The default settings for the created area include a collision layer and mask set to 1, and body mode set to BODY_MODE_RIGID.

Use body_add_shape() to add shapes to it, use body_set_state() to set its transform, and use body_set_space() to add the body to a space.

---

int body_get_collision_layer(body: RID) const 

Returns the physics layer or layers a body belongs to.

---

int body_get_collision_mask(body: RID) const 

Returns the physics layer or layers a body can collide with.

---

float body_get_collision_priority(body: RID) const 

Returns the body's collision priority.

---

Vector3 body_get_constant_force(body: RID) const 

Returns the body's total constant positional forces applied during each physics update.

See body_add_constant_force() and body_add_constant_central_force().

---

Vector3 body_get_constant_torque(body: RID) const 

Returns the body's total constant rotational forces applied during each physics update.

See body_add_constant_torque().

---

PhysicsDirectBodyState3D body_get_direct_state(body: RID) 

Returns the PhysicsDirectBodyState3D of the body. Returns null if the body is destroyed or removed from the physics space.

---

int body_get_max_contacts_reported(body: RID) const 

Returns the maximum contacts that can be reported. See body_set_max_contacts_reported().

---

BodyMode body_get_mode(body: RID) const 

Returns the body mode.

---

int body_get_object_instance_id(body: RID) const 

Gets the instance ID of the object the area is assigned to.

---

Variant body_get_param(body: RID, param: BodyParameter) const 

Returns the value of a body parameter. A list of available parameters is on the BodyParameter constants.

---

RID body_get_shape(body: RID, shape_idx: int) const 

Returns the RID of the nth shape of a body.

---

int body_get_shape_count(body: RID) const 

Returns the number of shapes assigned to a body.

---

Transform3D body_get_shape_transform(body: RID, shape_idx: int) const 

Returns the transform matrix of a body shape.

---

RID body_get_space(body: RID) const 

Returns the RID of the space assigned to a body.

---

Variant body_get_state(body: RID, state: BodyState) const 

Returns a body state.

---

bool body_is_axis_locked(body: RID, axis: BodyAxis) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool body_is_continuous_collision_detection_enabled(body: RID) const 

If true, the continuous collision detection mode is enabled.

---

bool body_is_omitting_force_integration(body: RID) const 

Returns true if the body is omitting the standard force integration. See body_set_omit_force_integration().

---

void body_remove_collision_exception(body: RID, excepted_body: RID) 

Removes a body from the list of bodies exempt from collisions.

Continuous collision detection tries to predict where a moving body will collide, instead of moving it and correcting its movement if it collided.

---

void body_remove_shape(body: RID, shape_idx: int) 

Removes a shape from a body. The shape is not deleted, so it can be reused afterwards.

---

void body_reset_mass_properties(body: RID) 

Restores the default inertia and center of mass based on shapes to cancel any custom values previously set using body_set_param().

---

void body_set_axis_lock(body: RID, axis: BodyAxis, lock: bool) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void body_set_axis_velocity(body: RID, axis_velocity: Vector3) 

Sets an axis velocity. The velocity in the given vector axis will be set as the given vector length. This is useful for jumping behavior.

---

void body_set_collision_layer(body: RID, layer: int) 

Sets the physics layer or layers a body belongs to.

---

void body_set_collision_mask(body: RID, mask: int) 

Sets the physics layer or layers a body can collide with.

---

void body_set_collision_priority(body: RID, priority: float) 

Sets the body's collision priority.

---

void body_set_constant_force(body: RID, force: Vector3) 

Sets the body's total constant positional forces applied during each physics update.

See body_add_constant_force() and body_add_constant_central_force().

---

void body_set_constant_torque(body: RID, torque: Vector3) 

Sets the body's total constant rotational forces applied during each physics update.

See body_add_constant_torque().

---

void body_set_enable_continuous_collision_detection(body: RID, enable: bool) 

If true, the continuous collision detection mode is enabled.

Continuous collision detection tries to predict where a moving body will collide, instead of moving it and correcting its movement if it collided.

---

void body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant = null) 

Sets the body's custom force integration callback function to callable. Use an empty Callable (Callable()) to clear the custom callback.

The function callable will be called every physics tick, before the standard force integration (see body_set_omit_force_integration()). It can be used for example to update the body's linear and angular velocity based on contact with other bodies.

If userdata is not null, the function callable must take the following two parameters:

1. state: a PhysicsDirectBodyState3D, used to retrieve and modify the body's state,
2. userdata: a Variant; its value will be the userdata passed into this method.

If userdata is null, then callable must take only the state parameter.

---

void body_set_max_contacts_reported(body: RID, amount: int) 

Sets the maximum contacts to report. Bodies can keep a log of the contacts with other bodies. This is enabled by setting the maximum number of contacts reported to a number greater than 0.

---

void body_set_mode(body: RID, mode: BodyMode) 

Sets the body mode.

---

void body_set_omit_force_integration(body: RID, enable: bool) 

Sets whether the body omits the standard force integration. If enable is true, the body will not automatically use applied forces, torques, and damping to update the body's linear and angular velocity. In this case, body_set_force_integration_callback() can be used to manually update the linear and angular velocity instead.

This method is called when the property RigidBody3D.custom_integrator is set.

---

void body_set_param(body: RID, param: BodyParameter, value: Variant) 

Sets a body parameter. A list of available parameters is on the BodyParameter constants.

---

void body_set_ray_pickable(body: RID, enable: bool) 

Sets the body pickable with rays if enable is set.

---

void body_set_shape(body: RID, shape_idx: int, shape: RID) 

Substitutes a given body shape by another. The old shape is selected by its index, the new one by its RID.

---

void body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void body_set_shape_transform(body: RID, shape_idx: int, transform: Transform3D) 

Sets the transform matrix for a body shape.

---

void body_set_space(body: RID, space: RID) 

Assigns a space to the body (see space_create()).

---

void body_set_state(body: RID, state: BodyState, value: Variant) 

Sets a body state.

---

void body_set_state_sync_callback(body: RID, callable: Callable) 

Sets the body's state synchronization callback function to callable. Use an empty Callable (Callable()) to clear the callback.

The function callable will be called every physics frame, assuming that the body was active during the previous physics tick, and can be used to fetch the latest state from the physics server.

The function callable must take the following parameters:

1. state: a PhysicsDirectBodyState3D, used to retrieve the body's state.

---

bool body_test_motion(body: RID, parameters: PhysicsTestMotionParameters3D, result: PhysicsTestMotionResult3D = null) 

Returns true if a collision would result from moving along a motion vector from a given point in space. PhysicsTestMotionParameters3D is passed to set motion parameters. PhysicsTestMotionResult3D can be passed to return additional information.

---

RID box_shape_create() 

Creates a 3D box shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the box's half-extents.

---

RID capsule_shape_create() 

Creates a 3D capsule shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the capsule's height and radius.

---

RID concave_polygon_shape_create() 

Creates a 3D concave polygon shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the concave polygon's triangles.

---

float cone_twist_joint_get_param(joint: RID, param: ConeTwistJointParam) const 

Gets a cone twist joint parameter.

---

void cone_twist_joint_set_param(joint: RID, param: ConeTwistJointParam, value: float) 

Sets a cone twist joint parameter.

---

RID convex_polygon_shape_create() 

Creates a 3D convex polygon shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the convex polygon's points.

---

RID custom_shape_create() 

Creates a custom shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the shape's data.

Note: Custom shapes are not supported by the built-in physics servers, so calling this method always produces an error when using Godot Physics or Jolt Physics. Custom physics servers implemented as GDExtensions may support a custom shape.

---

RID cylinder_shape_create() 

Creates a 3D cylinder shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the cylinder's height and radius.

---

void free_rid(rid: RID) 

Destroys any of the objects created by PhysicsServer3D. If the RID passed is not one of the objects that can be created by PhysicsServer3D, an error will be sent to the console.

---

bool generic_6dof_joint_get_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag) const 

Returns the value of a generic 6DOF joint flag.

---

float generic_6dof_joint_get_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam) const 

Returns the value of a generic 6DOF joint parameter.

---

void generic_6dof_joint_set_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag, enable: bool) 

Sets the value of a given generic 6DOF joint flag.

---

void generic_6dof_joint_set_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam, value: float) 

Sets the value of a given generic 6DOF joint parameter.

---

int get_process_info(process_info: ProcessInfo) 

Returns the value of a physics engine state specified by process_info.

---

RID heightmap_shape_create() 

Creates a 3D heightmap shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the heightmap's data.

---

bool hinge_joint_get_flag(joint: RID, flag: HingeJointFlag) const 

Gets a hinge joint flag.

---

float hinge_joint_get_param(joint: RID, param: HingeJointParam) const 

Gets a hinge joint parameter.

---

void hinge_joint_set_flag(joint: RID, flag: HingeJointFlag, enabled: bool) 

Sets a hinge joint flag.

---

void hinge_joint_set_param(joint: RID, param: HingeJointParam, value: float) 

Sets a hinge joint parameter.

---

void joint_clear(joint: RID) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID joint_create() 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void joint_disable_collisions_between_bodies(joint: RID, disable: bool) 

Sets whether the bodies attached to the Joint3D will collide with each other.

---

int joint_get_solver_priority(joint: RID) const 

Gets the priority value of the Joint3D.

Note: Only supported when using GodotPhysics3D. This method always returns 1 when using Jolt Physics, as it does not support joint solver priority.

---

JointType joint_get_type(joint: RID) const 

Returns the type of the Joint3D.

---

bool joint_is_disabled_collisions_between_bodies(joint: RID) const 

Returns whether the bodies attached to the Joint3D will collide with each other.

---

void joint_make_cone_twist(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void joint_make_generic_6dof(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) 

Make the joint a generic six degrees of freedom (6DOF) joint. Use generic_6dof_joint_set_flag() and generic_6dof_joint_set_param() to set the joint's flags and parameters respectively.

---

void joint_make_hinge(joint: RID, body_A: RID, hinge_A: Transform3D, body_B: RID, hinge_B: Transform3D) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void joint_make_pin(joint: RID, body_A: RID, local_A: Vector3, body_B: RID, local_B: Vector3) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void joint_make_slider(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void joint_set_solver_priority(joint: RID, priority: int) 

Sets the priority value of the Joint3D.

Note: Only supported when using GodotPhysics3D. This method has no effect when using Jolt Physics, as it does not support joint solver priority.

---

Vector3 pin_joint_get_local_a(joint: RID) const 

Returns position of the joint in the local space of body a of the joint.

---

Vector3 pin_joint_get_local_b(joint: RID) const 

Returns position of the joint in the local space of body b of the joint.

---

float pin_joint_get_param(joint: RID, param: PinJointParam) const 

Gets a pin joint parameter.

---

void pin_joint_set_local_a(joint: RID, local_A: Vector3) 

Sets position of the joint in the local space of body a of the joint.

---

void pin_joint_set_local_b(joint: RID, local_B: Vector3) 

Sets position of the joint in the local space of body b of the joint.

---

void pin_joint_set_param(joint: RID, param: PinJointParam, value: float) 

Sets a pin joint parameter.

---

RID separation_ray_shape_create() 

Creates a 3D separation ray shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the shape's length and slide_on_slope properties.

---

void set_active(active: bool) 

Activates or deactivates the 3D physics engine.

---

Variant shape_get_data(shape: RID) const 

Returns the shape data that configures the shape, such as the half-extents of a box or the triangles of a concave (trimesh) shape. See shape_set_data() for the precise format of this data in each case.

---

float shape_get_margin(shape: RID) const 

Returns the collision margin for the shape.

Note: This is not used in Godot Physics, so will always return 0.

---

ShapeType shape_get_type(shape: RID) const 

Returns the shape's type.

---

void shape_set_data(shape: RID, data: Variant) 

Sets the shape data that configures the shape. The data to be passed depends on the shape's type (see shape_get_type()):

- SHAPE_WORLD_BOUNDARY: a Plane,
- SHAPE_SEPARATION_RAY: a dictionary containing the key "length" with a float value and the key "slide_on_slope" with a bool value,
- SHAPE_SPHERE: a float that is the radius of the sphere,
- SHAPE_BOX: a Vector3 containing the half-extents of the box,
- SHAPE_CAPSULE: a dictionary containing the keys "height" and "radius" with float values,
- SHAPE_CYLINDER: a dictionary containing the keys "height" and "radius" with float values,
- SHAPE_CONVEX_POLYGON: a PackedVector3Array of points defining a convex polygon (the shape will be the convex hull of the points),
- SHAPE_CONCAVE_POLYGON: a dictionary containing the key "faces" with a PackedVector3Array value (with a length divisible by 3, so that each 3-tuple of points forms a face) and the key "backface_collision" with a bool value,
- SHAPE_HEIGHTMAP: a dictionary containing the keys "width" and "depth" with int values, and the key "heights" with a value that is a packed array of floats of length width * depth (that is a PackedFloat32Array, or a PackedFloat64Array if Godot was compiled with the precision=double option), and optionally the keys "min_height" and "max_height" with float values,
- SHAPE_SOFT_BODY: the input data is ignored and this method has no effect,
- SHAPE_CUSTOM: the input data is interpreted by a custom physics server, if it supports custom shapes.

---

void shape_set_margin(shape: RID, margin: float) 

Sets the collision margin for the shape.

Note: This is not used in Godot Physics.

---

float slider_joint_get_param(joint: RID, param: SliderJointParam) const 

Gets a slider joint parameter.

---

void slider_joint_set_param(joint: RID, param: SliderJointParam, value: float) 

Gets a slider joint parameter.

---

void soft_body_add_collision_exception(body: RID, body_b: RID) 

Adds the given body to the list of bodies exempt from collisions.

---

void soft_body_apply_central_force(body: RID, force: Vector3) 

Distributes and applies a force to all points. A force is time dependent and meant to be applied every physics update.

---

void soft_body_apply_central_impulse(body: RID, impulse: Vector3) 

Distributes and applies an impulse to all points.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

---

void soft_body_apply_point_force(body: RID, point_index: int, force: Vector3) 

Applies a force to a point. A force is time dependent and meant to be applied every physics update.

---

void soft_body_apply_point_impulse(body: RID, point_index: int, impulse: Vector3) 

Applies an impulse to a point.

An impulse is time-independent! Applying an impulse every frame would result in a framerate-dependent force. For this reason, it should only be used when simulating one-time impacts (use the "_force" functions otherwise).

---

RID soft_body_create() 

Creates a new soft body and returns its internal RID.

---

AABB soft_body_get_bounds(body: RID) const 

Returns the bounds of the given soft body in global coordinates.

---

int soft_body_get_collision_layer(body: RID) const 

Returns the physics layer or layers that the given soft body belongs to.

---

int soft_body_get_collision_mask(body: RID) const 

Returns the physics layer or layers that the given soft body can collide with.

---

float soft_body_get_damping_coefficient(body: RID) const 

Returns the damping coefficient of the given soft body.

---

float soft_body_get_drag_coefficient(body: RID) const 

Returns the drag coefficient of the given soft body.

---

float soft_body_get_linear_stiffness(body: RID) const 

Returns the linear stiffness of the given soft body.

---

Vector3 soft_body_get_point_global_position(body: RID, point_index: int) const 

Returns the current position of the given soft body point in global coordinates.

---

float soft_body_get_pressure_coefficient(body: RID) const 

Returns the pressure coefficient of the given soft body.

---

float soft_body_get_shrinking_factor(body: RID) const 

Returns the shrinking factor of the given soft body.

---

int soft_body_get_simulation_precision(body: RID) const 

Returns the simulation precision of the given soft body.

---

RID soft_body_get_space(body: RID) const 

Returns the RID of the space assigned to the given soft body.

---

Variant soft_body_get_state(body: RID, state: BodyState) const 

Returns the given soft body state.

Note: Godot's default physics implementation does not support BODY_STATE_LINEAR_VELOCITY, BODY_STATE_ANGULAR_VELOCITY, BODY_STATE_SLEEPING, or BODY_STATE_CAN_SLEEP.

---

float soft_body_get_total_mass(body: RID) const 

Returns the total mass assigned to the given soft body.

---

bool soft_body_is_point_pinned(body: RID, point_index: int) const 

Returns whether the given soft body point is pinned.

---

void soft_body_move_point(body: RID, point_index: int, global_position: Vector3) 

Moves the given soft body point to a position in global coordinates.

---

void soft_body_pin_point(body: RID, point_index: int, pin: bool) 

Pins or unpins the given soft body point based on the value of pin.

Note: Pinning a point effectively makes it kinematic, preventing it from being affected by forces, but you can still move it using soft_body_move_point().

---

void soft_body_remove_all_pinned_points(body: RID) 

Unpins all points of the given soft body.

---

void soft_body_remove_collision_exception(body: RID, body_b: RID) 

Removes the given body from the list of bodies exempt from collisions.

---

void soft_body_set_collision_layer(body: RID, layer: int) 

Sets the physics layer or layers the given soft body belongs to.

---

void soft_body_set_collision_mask(body: RID, mask: int) 

Sets the physics layer or layers the given soft body can collide with.

---

void soft_body_set_damping_coefficient(body: RID, damping_coefficient: float) 

Sets the damping coefficient of the given soft body. Higher values will slow down the body more noticeably when forces are applied.

---

void soft_body_set_drag_coefficient(body: RID, drag_coefficient: float) 

Sets the drag coefficient of the given soft body. Higher values increase this body's air resistance.

Note: This value is currently unused by Godot's default physics implementation.

---

void soft_body_set_linear_stiffness(body: RID, stiffness: float) 

Sets the linear stiffness of the given soft body. Higher values will result in a stiffer body, while lower values will increase the body's ability to bend. The value can be between 0.0 and 1.0 (inclusive).

---

void soft_body_set_mesh(body: RID, mesh: RID) 

Sets the mesh of the given soft body.

---

void soft_body_set_pressure_coefficient(body: RID, pressure_coefficient: float) 

Sets the pressure coefficient of the given soft body. Simulates pressure build-up from inside this body. Higher values increase the strength of this effect.

---

void soft_body_set_ray_pickable(body: RID, enable: bool) 

Sets whether the given soft body will be pickable when using object picking.

---

void soft_body_set_shrinking_factor(body: RID, shrinking_factor: float) 

Sets the shrinking factor of the given soft body.

---

void soft_body_set_simulation_precision(body: RID, simulation_precision: int) 

Sets the simulation precision of the given soft body. Increasing this value will improve the resulting simulation, but can affect performance. Use with care.

---

void soft_body_set_space(body: RID, space: RID) 

Assigns a space to the given soft body (see space_create()).

---

void soft_body_set_state(body: RID, state: BodyState, variant: Variant) 

Sets the given body state for the given body.

Note: Godot's default physics implementation does not support BODY_STATE_LINEAR_VELOCITY, BODY_STATE_ANGULAR_VELOCITY, BODY_STATE_SLEEPING, or BODY_STATE_CAN_SLEEP.

---

void soft_body_set_total_mass(body: RID, total_mass: float) 

Sets the total mass for the given soft body.

---

void soft_body_set_transform(body: RID, transform: Transform3D) 

Sets the global transform of the given soft body.

---

void soft_body_update_rendering_server(body: RID, rendering_server_handler: PhysicsServer3DRenderingServerHandler) 

Requests that the physics server updates the rendering server with the latest positions of the given soft body's points through the rendering_server_handler interface.

---

RID space_create() 

Creates a space. A space is a collection of parameters for the physics engine that can be assigned to an area or a body. It can be assigned to an area with area_set_space(), or to a body with body_set_space().

---

PhysicsDirectSpaceState3D space_get_direct_state(space: RID) 

Returns the state of a space, a PhysicsDirectSpaceState3D. This object can be used to make collision/intersection queries.

---

float space_get_param(space: RID, param: SpaceParameter) const 

Returns the value of a space parameter.

---

bool space_is_active(space: RID) const 

Returns whether the space is active.

---

void space_set_active(space: RID, active: bool) 

Marks a space as active. It will not have an effect, unless it is assigned to an area or body.

---

void space_set_param(space: RID, param: SpaceParameter, value: float) 

Sets the value for a space parameter. A list of available parameters is on the SpaceParameter constants.

---

RID sphere_shape_create() 

Creates a 3D sphere shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the sphere's radius.

---

RID world_boundary_shape_create() 

Creates a 3D world boundary shape in the physics server, and returns the RID that identifies it. Use shape_set_data() to set the shape's normal direction and distance properties.
# PhysicsServer3DExtension

Inherits: PhysicsServer3D < Object

Provides virtual methods that can be overridden to create custom PhysicsServer3D implementations.

## Description

This class extends PhysicsServer3D by providing additional virtual methods that can be overridden. When these methods are overridden, they will be called instead of the internal methods of the physics server.

Intended for use with GDExtension to create custom implementations of PhysicsServer3D.

## Methods

void | _area_add_shape(area: RID, shape: RID, transform: Transform3D, disabled: bool) virtual required
void | _area_attach_object_instance_id(area: RID, id: int) virtual required
void | _area_clear_shapes(area: RID) virtual required
RID | _area_create() virtual required
int | _area_get_collision_layer(area: RID) virtual required const
int | _area_get_collision_mask(area: RID) virtual required const
int | _area_get_object_instance_id(area: RID) virtual required const
Variant | _area_get_param(area: RID, param: AreaParameter) virtual required const
RID | _area_get_shape(area: RID, shape_idx: int) virtual required const
int | _area_get_shape_count(area: RID) virtual required const
Transform3D | _area_get_shape_transform(area: RID, shape_idx: int) virtual required const
RID | _area_get_space(area: RID) virtual required const
Transform3D | _area_get_transform(area: RID) virtual required const
void | _area_remove_shape(area: RID, shape_idx: int) virtual required
void | _area_set_area_monitor_callback(area: RID, callback: Callable) virtual required
void | _area_set_collision_layer(area: RID, layer: int) virtual required
void | _area_set_collision_mask(area: RID, mask: int) virtual required
void | _area_set_monitor_callback(area: RID, callback: Callable) virtual required
void | _area_set_monitorable(area: RID, monitorable: bool) virtual required
void | _area_set_param(area: RID, param: AreaParameter, value: Variant) virtual required
void | _area_set_ray_pickable(area: RID, enable: bool) virtual required
void | _area_set_shape(area: RID, shape_idx: int, shape: RID) virtual required
void | _area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool) virtual required
void | _area_set_shape_transform(area: RID, shape_idx: int, transform: Transform3D) virtual required
void | _area_set_space(area: RID, space: RID) virtual required
void | _area_set_transform(area: RID, transform: Transform3D) virtual required
void | _body_add_collision_exception(body: RID, excepted_body: RID) virtual required
void | _body_add_constant_central_force(body: RID, force: Vector3) virtual required
void | _body_add_constant_force(body: RID, force: Vector3, position: Vector3) virtual required
void | _body_add_constant_torque(body: RID, torque: Vector3) virtual required
void | _body_add_shape(body: RID, shape: RID, transform: Transform3D, disabled: bool) virtual required
void | _body_apply_central_force(body: RID, force: Vector3) virtual required
void | _body_apply_central_impulse(body: RID, impulse: Vector3) virtual required
void | _body_apply_force(body: RID, force: Vector3, position: Vector3) virtual required
void | _body_apply_impulse(body: RID, impulse: Vector3, position: Vector3) virtual required
void | _body_apply_torque(body: RID, torque: Vector3) virtual required
void | _body_apply_torque_impulse(body: RID, impulse: Vector3) virtual required
void | _body_attach_object_instance_id(body: RID, id: int) virtual required
void | _body_clear_shapes(body: RID) virtual required
RID | _body_create() virtual required
Array[RID] | _body_get_collision_exceptions(body: RID) virtual required const
int | _body_get_collision_layer(body: RID) virtual required const
int | _body_get_collision_mask(body: RID) virtual required const
float | _body_get_collision_priority(body: RID) virtual required const
Vector3 | _body_get_constant_force(body: RID) virtual required const
Vector3 | _body_get_constant_torque(body: RID) virtual required const
float | _body_get_contacts_reported_depth_threshold(body: RID) virtual required const
PhysicsDirectBodyState3D | _body_get_direct_state(body: RID) virtual required
int | _body_get_max_contacts_reported(body: RID) virtual required const
BodyMode | _body_get_mode(body: RID) virtual required const
int | _body_get_object_instance_id(body: RID) virtual required const
Variant | _body_get_param(body: RID, param: BodyParameter) virtual required const
RID | _body_get_shape(body: RID, shape_idx: int) virtual required const
int | _body_get_shape_count(body: RID) virtual required const
Transform3D | _body_get_shape_transform(body: RID, shape_idx: int) virtual required const
RID | _body_get_space(body: RID) virtual required const
Variant | _body_get_state(body: RID, state: BodyState) virtual required const
int | _body_get_user_flags(body: RID) virtual required const
bool | _body_is_axis_locked(body: RID, axis: BodyAxis) virtual required const
bool | _body_is_continuous_collision_detection_enabled(body: RID) virtual required const
bool | _body_is_omitting_force_integration(body: RID) virtual required const
void | _body_remove_collision_exception(body: RID, excepted_body: RID) virtual required
void | _body_remove_shape(body: RID, shape_idx: int) virtual required
void | _body_reset_mass_properties(body: RID) virtual required
void | _body_set_axis_lock(body: RID, axis: BodyAxis, lock: bool) virtual required
void | _body_set_axis_velocity(body: RID, axis_velocity: Vector3) virtual required
void | _body_set_collision_layer(body: RID, layer: int) virtual required
void | _body_set_collision_mask(body: RID, mask: int) virtual required
void | _body_set_collision_priority(body: RID, priority: float) virtual required
void | _body_set_constant_force(body: RID, force: Vector3) virtual required
void | _body_set_constant_torque(body: RID, torque: Vector3) virtual required
void | _body_set_contacts_reported_depth_threshold(body: RID, threshold: float) virtual required
void | _body_set_enable_continuous_collision_detection(body: RID, enable: bool) virtual required
void | _body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant) virtual required
void | _body_set_max_contacts_reported(body: RID, amount: int) virtual required
void | _body_set_mode(body: RID, mode: BodyMode) virtual required
void | _body_set_omit_force_integration(body: RID, enable: bool) virtual required
void | _body_set_param(body: RID, param: BodyParameter, value: Variant) virtual required
void | _body_set_ray_pickable(body: RID, enable: bool) virtual required
void | _body_set_shape(body: RID, shape_idx: int, shape: RID) virtual required
void | _body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool) virtual required
void | _body_set_shape_transform(body: RID, shape_idx: int, transform: Transform3D) virtual required
void | _body_set_space(body: RID, space: RID) virtual required
void | _body_set_state(body: RID, state: BodyState, value: Variant) virtual required
void | _body_set_state_sync_callback(body: RID, callable: Callable) virtual required
void | _body_set_user_flags(body: RID, flags: int) virtual required
bool | _body_test_motion(body: RID, from: Transform3D, motion: Vector3, margin: float, max_collisions: int, collide_separation_ray: bool, recovery_as_collision: bool, r_result: PhysicsServer3DExtensionMotionResult*) virtual required const
RID | _box_shape_create() virtual required
RID | _capsule_shape_create() virtual required
RID | _concave_polygon_shape_create() virtual required
float | _cone_twist_joint_get_param(joint: RID, param: ConeTwistJointParam) virtual required const
void | _cone_twist_joint_set_param(joint: RID, param: ConeTwistJointParam, value: float) virtual required
RID | _convex_polygon_shape_create() virtual required
RID | _custom_shape_create() virtual required
RID | _cylinder_shape_create() virtual required
void | _end_sync() virtual required
void | _finish() virtual required
void | _flush_queries() virtual required
void | _free_rid(rid: RID) virtual required
bool | _generic_6dof_joint_get_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag) virtual required const
float | _generic_6dof_joint_get_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam) virtual required const
void | _generic_6dof_joint_set_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag, enable: bool) virtual required
void | _generic_6dof_joint_set_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam, value: float) virtual required
int | _get_process_info(process_info: ProcessInfo) virtual required
RID | _heightmap_shape_create() virtual required
bool | _hinge_joint_get_flag(joint: RID, flag: HingeJointFlag) virtual required const
float | _hinge_joint_get_param(joint: RID, param: HingeJointParam) virtual required const
void | _hinge_joint_set_flag(joint: RID, flag: HingeJointFlag, enabled: bool) virtual required
void | _hinge_joint_set_param(joint: RID, param: HingeJointParam, value: float) virtual required
void | _init() virtual required
bool | _is_flushing_queries() virtual required const
void | _joint_clear(joint: RID) virtual required
RID | _joint_create() virtual required
void | _joint_disable_collisions_between_bodies(joint: RID, disable: bool) virtual required
int | _joint_get_solver_priority(joint: RID) virtual required const
JointType | _joint_get_type(joint: RID) virtual required const
bool | _joint_is_disabled_collisions_between_bodies(joint: RID) virtual required const
void | _joint_make_cone_twist(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) virtual required
void | _joint_make_generic_6dof(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) virtual required
void | _joint_make_hinge(joint: RID, body_A: RID, hinge_A: Transform3D, body_B: RID, hinge_B: Transform3D) virtual required
void | _joint_make_hinge_simple(joint: RID, body_A: RID, pivot_A: Vector3, axis_A: Vector3, body_B: RID, pivot_B: Vector3, axis_B: Vector3) virtual required
void | _joint_make_pin(joint: RID, body_A: RID, local_A: Vector3, body_B: RID, local_B: Vector3) virtual required
void | _joint_make_slider(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) virtual required
void | _joint_set_solver_priority(joint: RID, priority: int) virtual required
Vector3 | _pin_joint_get_local_a(joint: RID) virtual required const
Vector3 | _pin_joint_get_local_b(joint: RID) virtual required const
float | _pin_joint_get_param(joint: RID, param: PinJointParam) virtual required const
void | _pin_joint_set_local_a(joint: RID, local_A: Vector3) virtual required
void | _pin_joint_set_local_b(joint: RID, local_B: Vector3) virtual required
void | _pin_joint_set_param(joint: RID, param: PinJointParam, value: float) virtual required
RID | _separation_ray_shape_create() virtual required
void | _set_active(active: bool) virtual required
float | _shape_get_custom_solver_bias(shape: RID) virtual required const
Variant | _shape_get_data(shape: RID) virtual required const
float | _shape_get_margin(shape: RID) virtual required const
ShapeType | _shape_get_type(shape: RID) virtual required const
void | _shape_set_custom_solver_bias(shape: RID, bias: float) virtual required
void | _shape_set_data(shape: RID, data: Variant) virtual required
void | _shape_set_margin(shape: RID, margin: float) virtual required
float | _slider_joint_get_param(joint: RID, param: SliderJointParam) virtual required const
void | _slider_joint_set_param(joint: RID, param: SliderJointParam, value: float) virtual required
void | _soft_body_add_collision_exception(body: RID, body_b: RID) virtual required
void | _soft_body_apply_central_force(body: RID, force: Vector3) virtual required
void | _soft_body_apply_central_impulse(body: RID, impulse: Vector3) virtual required
void | _soft_body_apply_point_force(body: RID, point_index: int, force: Vector3) virtual required
void | _soft_body_apply_point_impulse(body: RID, point_index: int, impulse: Vector3) virtual required
RID | _soft_body_create() virtual required
AABB | _soft_body_get_bounds(body: RID) virtual required const
Array[RID] | _soft_body_get_collision_exceptions(body: RID) virtual required const
int | _soft_body_get_collision_layer(body: RID) virtual required const
int | _soft_body_get_collision_mask(body: RID) virtual required const
float | _soft_body_get_damping_coefficient(body: RID) virtual required const
float | _soft_body_get_drag_coefficient(body: RID) virtual required const
float | _soft_body_get_linear_stiffness(body: RID) virtual required const
Vector3 | _soft_body_get_point_global_position(body: RID, point_index: int) virtual required const
float | _soft_body_get_pressure_coefficient(body: RID) virtual required const
float | _soft_body_get_shrinking_factor(body: RID) virtual required const
int | _soft_body_get_simulation_precision(body: RID) virtual required const
RID | _soft_body_get_space(body: RID) virtual required const
Variant | _soft_body_get_state(body: RID, state: BodyState) virtual required const
float | _soft_body_get_total_mass(body: RID) virtual required const
bool | _soft_body_is_point_pinned(body: RID, point_index: int) virtual required const
void | _soft_body_move_point(body: RID, point_index: int, global_position: Vector3) virtual required
void | _soft_body_pin_point(body: RID, point_index: int, pin: bool) virtual required
void | _soft_body_remove_all_pinned_points(body: RID) virtual required
void | _soft_body_remove_collision_exception(body: RID, body_b: RID) virtual required
void | _soft_body_set_collision_layer(body: RID, layer: int) virtual required
void | _soft_body_set_collision_mask(body: RID, mask: int) virtual required
void | _soft_body_set_damping_coefficient(body: RID, damping_coefficient: float) virtual required
void | _soft_body_set_drag_coefficient(body: RID, drag_coefficient: float) virtual required
void | _soft_body_set_linear_stiffness(body: RID, linear_stiffness: float) virtual required
void | _soft_body_set_mesh(body: RID, mesh: RID) virtual required
void | _soft_body_set_pressure_coefficient(body: RID, pressure_coefficient: float) virtual required
void | _soft_body_set_ray_pickable(body: RID, enable: bool) virtual required
void | _soft_body_set_shrinking_factor(body: RID, shrinking_factor: float) virtual required
void | _soft_body_set_simulation_precision(body: RID, simulation_precision: int) virtual required
void | _soft_body_set_space(body: RID, space: RID) virtual required
void | _soft_body_set_state(body: RID, state: BodyState, variant: Variant) virtual required
void | _soft_body_set_total_mass(body: RID, total_mass: float) virtual required
void | _soft_body_set_transform(body: RID, transform: Transform3D) virtual required
void | _soft_body_update_rendering_server(body: RID, rendering_server_handler: PhysicsServer3DRenderingServerHandler) virtual required
RID | _space_create() virtual required
int | _space_get_contact_count(space: RID) virtual required const
PackedVector3Array | _space_get_contacts(space: RID) virtual required const
PhysicsDirectSpaceState3D | _space_get_direct_state(space: RID) virtual required
float | _space_get_param(space: RID, param: SpaceParameter) virtual required const
bool | _space_is_active(space: RID) virtual required const
void | _space_set_active(space: RID, active: bool) virtual required
void | _space_set_debug_contacts(space: RID, max_contacts: int) virtual required
void | _space_set_param(space: RID, param: SpaceParameter, value: float) virtual required
RID | _sphere_shape_create() virtual required
void | _step(step: float) virtual required
void | _sync() virtual required
RID | _world_boundary_shape_create() virtual required
bool | body_test_motion_is_excluding_body(body: RID) const
bool | body_test_motion_is_excluding_object(object: int) const

---

## Method Descriptions

void _area_add_shape(area: RID, shape: RID, transform: Transform3D, disabled: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_attach_object_instance_id(area: RID, id: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_clear_shapes(area: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _area_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _area_get_collision_layer(area: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _area_get_collision_mask(area: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _area_get_object_instance_id(area: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _area_get_param(area: RID, param: AreaParameter) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _area_get_shape(area: RID, shape_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _area_get_shape_count(area: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Transform3D _area_get_shape_transform(area: RID, shape_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _area_get_space(area: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Transform3D _area_get_transform(area: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_remove_shape(area: RID, shape_idx: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_area_monitor_callback(area: RID, callback: Callable) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_collision_layer(area: RID, layer: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_collision_mask(area: RID, mask: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_monitor_callback(area: RID, callback: Callable) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_monitorable(area: RID, monitorable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_param(area: RID, param: AreaParameter, value: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_ray_pickable(area: RID, enable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_shape(area: RID, shape_idx: int, shape: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_shape_disabled(area: RID, shape_idx: int, disabled: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_shape_transform(area: RID, shape_idx: int, transform: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_space(area: RID, space: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _area_set_transform(area: RID, transform: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_add_collision_exception(body: RID, excepted_body: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_add_constant_central_force(body: RID, force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_add_constant_force(body: RID, force: Vector3, position: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_add_constant_torque(body: RID, torque: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_add_shape(body: RID, shape: RID, transform: Transform3D, disabled: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_apply_central_force(body: RID, force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_apply_central_impulse(body: RID, impulse: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_apply_force(body: RID, force: Vector3, position: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_apply_impulse(body: RID, impulse: Vector3, position: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_apply_torque(body: RID, torque: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_apply_torque_impulse(body: RID, impulse: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_attach_object_instance_id(body: RID, id: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_clear_shapes(body: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _body_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[RID] _body_get_collision_exceptions(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _body_get_collision_layer(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _body_get_collision_mask(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _body_get_collision_priority(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _body_get_constant_force(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _body_get_constant_torque(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _body_get_contacts_reported_depth_threshold(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PhysicsDirectBodyState3D _body_get_direct_state(body: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _body_get_max_contacts_reported(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

BodyMode _body_get_mode(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _body_get_object_instance_id(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _body_get_param(body: RID, param: BodyParameter) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _body_get_shape(body: RID, shape_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _body_get_shape_count(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Transform3D _body_get_shape_transform(body: RID, shape_idx: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _body_get_space(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _body_get_state(body: RID, state: BodyState) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _body_get_user_flags(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _body_is_axis_locked(body: RID, axis: BodyAxis) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _body_is_continuous_collision_detection_enabled(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _body_is_omitting_force_integration(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_remove_collision_exception(body: RID, excepted_body: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_remove_shape(body: RID, shape_idx: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_reset_mass_properties(body: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_axis_lock(body: RID, axis: BodyAxis, lock: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_axis_velocity(body: RID, axis_velocity: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_collision_layer(body: RID, layer: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_collision_mask(body: RID, mask: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_collision_priority(body: RID, priority: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_constant_force(body: RID, force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_constant_torque(body: RID, torque: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_contacts_reported_depth_threshold(body: RID, threshold: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_enable_continuous_collision_detection(body: RID, enable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_force_integration_callback(body: RID, callable: Callable, userdata: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_max_contacts_reported(body: RID, amount: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_mode(body: RID, mode: BodyMode) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_omit_force_integration(body: RID, enable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_param(body: RID, param: BodyParameter, value: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_ray_pickable(body: RID, enable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_shape(body: RID, shape_idx: int, shape: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_shape_disabled(body: RID, shape_idx: int, disabled: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_shape_transform(body: RID, shape_idx: int, transform: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_space(body: RID, space: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_state(body: RID, state: BodyState, value: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_state_sync_callback(body: RID, callable: Callable) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _body_set_user_flags(body: RID, flags: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _body_test_motion(body: RID, from: Transform3D, motion: Vector3, margin: float, max_collisions: int, collide_separation_ray: bool, recovery_as_collision: bool, r_result: PhysicsServer3DExtensionMotionResult*) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _box_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _capsule_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _concave_polygon_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _cone_twist_joint_get_param(joint: RID, param: ConeTwistJointParam) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _cone_twist_joint_set_param(joint: RID, param: ConeTwistJointParam, value: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _convex_polygon_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _custom_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _cylinder_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _end_sync() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _finish() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _flush_queries() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _free_rid(rid: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _generic_6dof_joint_get_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _generic_6dof_joint_get_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _generic_6dof_joint_set_flag(joint: RID, axis: Axis, flag: G6DOFJointAxisFlag, enable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _generic_6dof_joint_set_param(joint: RID, axis: Axis, param: G6DOFJointAxisParam, value: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _get_process_info(process_info: ProcessInfo) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _heightmap_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _hinge_joint_get_flag(joint: RID, flag: HingeJointFlag) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _hinge_joint_get_param(joint: RID, param: HingeJointParam) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _hinge_joint_set_flag(joint: RID, flag: HingeJointFlag, enabled: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _hinge_joint_set_param(joint: RID, param: HingeJointParam, value: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _init() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_flushing_queries() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_clear(joint: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _joint_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_disable_collisions_between_bodies(joint: RID, disable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _joint_get_solver_priority(joint: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

JointType _joint_get_type(joint: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _joint_is_disabled_collisions_between_bodies(joint: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_make_cone_twist(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_make_generic_6dof(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_make_hinge(joint: RID, body_A: RID, hinge_A: Transform3D, body_B: RID, hinge_B: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_make_hinge_simple(joint: RID, body_A: RID, pivot_A: Vector3, axis_A: Vector3, body_B: RID, pivot_B: Vector3, axis_B: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_make_pin(joint: RID, body_A: RID, local_A: Vector3, body_B: RID, local_B: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_make_slider(joint: RID, body_A: RID, local_ref_A: Transform3D, body_B: RID, local_ref_B: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _joint_set_solver_priority(joint: RID, priority: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _pin_joint_get_local_a(joint: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _pin_joint_get_local_b(joint: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _pin_joint_get_param(joint: RID, param: PinJointParam) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _pin_joint_set_local_a(joint: RID, local_A: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _pin_joint_set_local_b(joint: RID, local_B: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _pin_joint_set_param(joint: RID, param: PinJointParam, value: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _separation_ray_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _set_active(active: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _shape_get_custom_solver_bias(shape: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _shape_get_data(shape: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _shape_get_margin(shape: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

ShapeType _shape_get_type(shape: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _shape_set_custom_solver_bias(shape: RID, bias: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _shape_set_data(shape: RID, data: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _shape_set_margin(shape: RID, margin: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _slider_joint_get_param(joint: RID, param: SliderJointParam) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _slider_joint_set_param(joint: RID, param: SliderJointParam, value: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_add_collision_exception(body: RID, body_b: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_apply_central_force(body: RID, force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_apply_central_impulse(body: RID, impulse: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_apply_point_force(body: RID, point_index: int, force: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_apply_point_impulse(body: RID, point_index: int, impulse: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _soft_body_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

AABB _soft_body_get_bounds(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[RID] _soft_body_get_collision_exceptions(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _soft_body_get_collision_layer(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _soft_body_get_collision_mask(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _soft_body_get_damping_coefficient(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _soft_body_get_drag_coefficient(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _soft_body_get_linear_stiffness(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Vector3 _soft_body_get_point_global_position(body: RID, point_index: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _soft_body_get_pressure_coefficient(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _soft_body_get_shrinking_factor(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _soft_body_get_simulation_precision(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _soft_body_get_space(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Variant _soft_body_get_state(body: RID, state: BodyState) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _soft_body_get_total_mass(body: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _soft_body_is_point_pinned(body: RID, point_index: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_move_point(body: RID, point_index: int, global_position: Vector3) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_pin_point(body: RID, point_index: int, pin: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_remove_all_pinned_points(body: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_remove_collision_exception(body: RID, body_b: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_collision_layer(body: RID, layer: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_collision_mask(body: RID, mask: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_damping_coefficient(body: RID, damping_coefficient: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_drag_coefficient(body: RID, drag_coefficient: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_linear_stiffness(body: RID, linear_stiffness: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_mesh(body: RID, mesh: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_pressure_coefficient(body: RID, pressure_coefficient: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_ray_pickable(body: RID, enable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_shrinking_factor(body: RID, shrinking_factor: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_simulation_precision(body: RID, simulation_precision: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_space(body: RID, space: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_state(body: RID, state: BodyState, variant: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_total_mass(body: RID, total_mass: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_set_transform(body: RID, transform: Transform3D) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _soft_body_update_rendering_server(body: RID, rendering_server_handler: PhysicsServer3DRenderingServerHandler) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _space_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _space_get_contact_count(space: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedVector3Array _space_get_contacts(space: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PhysicsDirectSpaceState3D _space_get_direct_state(space: RID) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float _space_get_param(space: RID, param: SpaceParameter) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _space_is_active(space: RID) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _space_set_active(space: RID, active: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _space_set_debug_contacts(space: RID, max_contacts: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _space_set_param(space: RID, param: SpaceParameter, value: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _sphere_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _step(step: float) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _sync() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

RID _world_boundary_shape_create() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool body_test_motion_is_excluding_body(body: RID) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool body_test_motion_is_excluding_object(object: int) const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# PhysicsServer3DManager

Inherits: Object

A singleton for managing PhysicsServer3D implementations.

## Description

PhysicsServer3DManager is the API for registering PhysicsServer3D implementations and for setting the default implementation.

Note: It is not possible to switch physics servers at runtime. This class is only used on startup at the server initialization level, by Godot itself and possibly by GDExtensions.

## Methods

void | register_server(name: String, create_callback: Callable)
void | set_default_server(name: String, priority: int)

---

## Method Descriptions

void register_server(name: String, create_callback: Callable) 

Register a PhysicsServer3D implementation by passing a name and a Callable that returns a PhysicsServer3D object.

---

void set_default_server(name: String, priority: int) 

Set the default PhysicsServer3D implementation to the one identified by name, if priority is greater than the priority of the current default implementation.
# PhysicsServer3DRenderingServerHandler

Inherits: Object

A class used to provide PhysicsServer3DExtension._soft_body_update_rendering_server() with a rendering handler for soft bodies.

## Methods

void | _set_aabb(aabb: AABB) virtual required
void | _set_normal(vertex_id: int, normal: Vector3) virtual required
void | _set_vertex(vertex_id: int, vertex: Vector3) virtual required
void | set_aabb(aabb: AABB)
void | set_normal(vertex_id: int, normal: Vector3)
void | set_vertex(vertex_id: int, vertex: Vector3)

---

## Method Descriptions

void _set_aabb(aabb: AABB) virtual required 

Called by the PhysicsServer3D to set the bounding box for the SoftBody3D.

---

void _set_normal(vertex_id: int, normal: Vector3) virtual required 

Called by the PhysicsServer3D to set the normal for the SoftBody3D vertex at the index specified by vertex_id.

Note: The normal parameter used to be of type const void* prior to Godot 4.2.

---

void _set_vertex(vertex_id: int, vertex: Vector3) virtual required 

Called by the PhysicsServer3D to set the position for the SoftBody3D vertex at the index specified by vertex_id.

Note: The vertex parameter used to be of type const void* prior to Godot 4.2.

---

void set_aabb(aabb: AABB) 

Sets the bounding box for the SoftBody3D.

---

void set_normal(vertex_id: int, normal: Vector3) 

Sets the normal for the SoftBody3D vertex at the index specified by vertex_id.

---

void set_vertex(vertex_id: int, vertex: Vector3) 

Sets the position for the SoftBody3D vertex at the index specified by vertex_id.
# PhysicsShapeQueryParameters2D

Inherits: RefCounted < Object

Provides parameters for PhysicsDirectSpaceState2D's methods.

## Description

By changing various properties of this object, such as the shape, you can configure the parameters for PhysicsDirectSpaceState2D's methods.

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 4294967295
Array[RID] | exclude | []
float | margin | 0.0
Vector2 | motion | Vector2(0, 0)
Resource | shape |
RID | shape_rid | RID()
Transform2D | transform | Transform2D(1, 0, 0, 1, 0, 0)

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, the query will take Area2Ds into account.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, the query will take PhysicsBody2Ds into account.

---

int collision_mask = 4294967295 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers the query will detect (as a bitmask). By default, all collision layers are detected. See Collision layers and masks in the documentation for more information.

---

Array[RID] exclude = [] 

- void set_exclude(value: Array[RID])
- Array[RID] get_exclude()

The list of object RIDs that will be excluded from collisions. Use CollisionObject2D.get_rid() to get the RID associated with a CollisionObject2D-derived node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then assign it to the property again.

---

float margin = 0.0 

- void set_margin(value: float)
- float get_margin()

The collision margin for the shape.

---

Vector2 motion = Vector2(0, 0) 

- void set_motion(value: Vector2)
- Vector2 get_motion()

The motion of the shape being queried for.

---

Resource shape 

- void set_shape(value: Resource)
- Resource get_shape()

The Shape2D that will be used for collision/intersection queries. This stores the actual reference which avoids the shape to be released while being used for queries, so always prefer using this over shape_rid.

---

RID shape_rid = RID() 

- void set_shape_rid(value: RID)
- RID get_shape_rid()

The queried shape's RID that will be used for collision/intersection queries. Use this over shape if you want to optimize for performance using the Servers API:

```
var shape_rid = PhysicsServer2D.circle_shape_create()
var radius = 64
PhysicsServer2D.shape_set_data(shape_rid, radius)
var params = PhysicsShapeQueryParameters2D.new()
params.shape_rid = shape_rid
# Execute physics queries here...
# Release the shape when done with physics queries.
PhysicsServer2D.free_rid(shape_rid)
```

```
RID shapeRid = PhysicsServer2D.CircleShapeCreate();
int radius = 64;
PhysicsServer2D.ShapeSetData(shapeRid, radius);
var params = new PhysicsShapeQueryParameters2D();
params.ShapeRid = shapeRid;
// Execute physics queries here...
// Release the shape when done with physics queries.
PhysicsServer2D.FreeRid(shapeRid);
```

---

Transform2D transform = Transform2D(1, 0, 0, 1, 0, 0) 

- void set_transform(value: Transform2D)
- Transform2D get_transform()

The queried shape's transform matrix.
# PhysicsShapeQueryParameters3D

Inherits: RefCounted < Object

Provides parameters for PhysicsDirectSpaceState3D's methods.

## Description

By changing various properties of this object, such as the shape, you can configure the parameters for PhysicsDirectSpaceState3D's methods.

## Properties

bool | collide_with_areas | false
bool | collide_with_bodies | true
int | collision_mask | 4294967295
Array[RID] | exclude | []
float | margin | 0.0
Vector3 | motion | Vector3(0, 0, 0)
Resource | shape |
RID | shape_rid | RID()
Transform3D | transform | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)

---

## Property Descriptions

bool collide_with_areas = false 

- void set_collide_with_areas(value: bool)
- bool is_collide_with_areas_enabled()

If true, the query will take Area3Ds into account.

---

bool collide_with_bodies = true 

- void set_collide_with_bodies(value: bool)
- bool is_collide_with_bodies_enabled()

If true, the query will take PhysicsBody3Ds into account.

---

int collision_mask = 4294967295 

- void set_collision_mask(value: int)
- int get_collision_mask()

The physics layers the query will detect (as a bitmask). By default, all collision layers are detected. See Collision layers and masks in the documentation for more information.

---

Array[RID] exclude = [] 

- void set_exclude(value: Array[RID])
- Array[RID] get_exclude()

The list of object RIDs that will be excluded from collisions. Use CollisionObject3D.get_rid() to get the RID associated with a CollisionObject3D-derived node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then assign it to the property again.

---

float margin = 0.0 

- void set_margin(value: float)
- float get_margin()

The collision margin for the shape.

---

Vector3 motion = Vector3(0, 0, 0) 

- void set_motion(value: Vector3)
- Vector3 get_motion()

The motion of the shape being queried for.

---

Resource shape 

- void set_shape(value: Resource)
- Resource get_shape()

The Shape3D that will be used for collision/intersection queries. This stores the actual reference which avoids the shape to be released while being used for queries, so always prefer using this over shape_rid.

---

RID shape_rid = RID() 

- void set_shape_rid(value: RID)
- RID get_shape_rid()

The queried shape's RID that will be used for collision/intersection queries. Use this over shape if you want to optimize for performance using the Servers API:

```
var shape_rid = PhysicsServer3D.sphere_shape_create()
var radius = 2.0
PhysicsServer3D.shape_set_data(shape_rid, radius)
var params = PhysicsShapeQueryParameters3D.new()
params.shape_rid = shape_rid
# Execute physics queries here...
# Release the shape when done with physics queries.
PhysicsServer3D.free_rid(shape_rid)
```

```
RID shapeRid = PhysicsServer3D.SphereShapeCreate();
float radius = 2.0f;
PhysicsServer3D.ShapeSetData(shapeRid, radius);
var params = new PhysicsShapeQueryParameters3D();
params.ShapeRid = shapeRid;
// Execute physics queries here...
// Release the shape when done with physics queries.
PhysicsServer3D.FreeRid(shapeRid);
```

---

Transform3D transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_transform(value: Transform3D)
- Transform3D get_transform()

The queried shape's transform matrix.
# PhysicsTestMotionParameters2D

Inherits: RefCounted < Object

Provides parameters for PhysicsServer2D.body_test_motion().

## Description

By changing various properties of this object, such as the motion, you can configure the parameters for PhysicsServer2D.body_test_motion().

## Properties

bool | collide_separation_ray | false
Array[RID] | exclude_bodies | []
Array[int] | exclude_objects | []
Transform2D | from | Transform2D(1, 0, 0, 1, 0, 0)
float | margin | 0.08
Vector2 | motion | Vector2(0, 0)
bool | recovery_as_collision | false

---

## Property Descriptions

bool collide_separation_ray = false 

- void set_collide_separation_ray_enabled(value: bool)
- bool is_collide_separation_ray_enabled()

If set to true, shapes of type PhysicsServer2D.SHAPE_SEPARATION_RAY are used to detect collisions and can stop the motion. Can be useful when snapping to the ground.

If set to false, shapes of type PhysicsServer2D.SHAPE_SEPARATION_RAY are only used for separation when overlapping with other bodies. That's the main use for separation ray shapes.

---

Array[RID] exclude_bodies = [] 

- void set_exclude_bodies(value: Array[RID])
- Array[RID] get_exclude_bodies()

Optional array of body RID to exclude from collision. Use CollisionObject2D.get_rid() to get the RID associated with a CollisionObject2D-derived node.

---

Array[int] exclude_objects = [] 

- void set_exclude_objects(value: Array[int])
- Array[int] get_exclude_objects()

Optional array of object unique instance ID to exclude from collision. See Object.get_instance_id().

---

Transform2D from = Transform2D(1, 0, 0, 1, 0, 0) 

- void set_from(value: Transform2D)
- Transform2D get_from()

Transform in global space where the motion should start. Usually set to Node2D.global_transform for the current body's transform.

---

float margin = 0.08 

- void set_margin(value: float)
- float get_margin()

Increases the size of the shapes involved in the collision detection.

---

Vector2 motion = Vector2(0, 0) 

- void set_motion(value: Vector2)
- Vector2 get_motion()

Motion vector to define the length and direction of the motion to test.

---

bool recovery_as_collision = false 

- void set_recovery_as_collision_enabled(value: bool)
- bool is_recovery_as_collision_enabled()

If set to true, any depenetration from the recovery phase is reported as a collision; this is used e.g. by CharacterBody2D for improving floor detection during floor snapping.

If set to false, only collisions resulting from the motion are reported, which is generally the desired behavior.
# PhysicsTestMotionParameters3D

Inherits: RefCounted < Object

Provides parameters for PhysicsServer3D.body_test_motion().

## Description

By changing various properties of this object, such as the motion, you can configure the parameters for PhysicsServer3D.body_test_motion().

## Properties

bool | collide_separation_ray | false
Array[RID] | exclude_bodies | []
Array[int] | exclude_objects | []
Transform3D | from | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)
float | margin | 0.001
int | max_collisions | 1
Vector3 | motion | Vector3(0, 0, 0)
bool | recovery_as_collision | false

---

## Property Descriptions

bool collide_separation_ray = false 

- void set_collide_separation_ray_enabled(value: bool)
- bool is_collide_separation_ray_enabled()

If set to true, shapes of type PhysicsServer3D.SHAPE_SEPARATION_RAY are used to detect collisions and can stop the motion. Can be useful when snapping to the ground.

If set to false, shapes of type PhysicsServer3D.SHAPE_SEPARATION_RAY are only used for separation when overlapping with other bodies. That's the main use for separation ray shapes.

---

Array[RID] exclude_bodies = [] 

- void set_exclude_bodies(value: Array[RID])
- Array[RID] get_exclude_bodies()

Optional array of body RID to exclude from collision. Use CollisionObject3D.get_rid() to get the RID associated with a CollisionObject3D-derived node.

---

Array[int] exclude_objects = [] 

- void set_exclude_objects(value: Array[int])
- Array[int] get_exclude_objects()

Optional array of object unique instance ID to exclude from collision. See Object.get_instance_id().

---

Transform3D from = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_from(value: Transform3D)
- Transform3D get_from()

Transform in global space where the motion should start. Usually set to Node3D.global_transform for the current body's transform.

---

float margin = 0.001 

- void set_margin(value: float)
- float get_margin()

Increases the size of the shapes involved in the collision detection.

---

int max_collisions = 1 

- void set_max_collisions(value: int)
- int get_max_collisions()

Maximum number of returned collisions, between 1 and 32. Always returns the deepest detected collisions.

---

Vector3 motion = Vector3(0, 0, 0) 

- void set_motion(value: Vector3)
- Vector3 get_motion()

Motion vector to define the length and direction of the motion to test.

---

bool recovery_as_collision = false 

- void set_recovery_as_collision_enabled(value: bool)
- bool is_recovery_as_collision_enabled()

If set to true, any depenetration from the recovery phase is reported as a collision; this is used e.g. by CharacterBody3D for improving floor detection during floor snapping.

If set to false, only collisions resulting from the motion are reported, which is generally the desired behavior.
# PhysicsTestMotionResult2D

Inherits: RefCounted < Object

Describes the motion and collision result from PhysicsServer2D.body_test_motion().

## Description

Describes the motion and collision result from PhysicsServer2D.body_test_motion().

## Methods

Object | get_collider() const
int | get_collider_id() const
RID | get_collider_rid() const
int | get_collider_shape() const
Vector2 | get_collider_velocity() const
float | get_collision_depth() const
int | get_collision_local_shape() const
Vector2 | get_collision_normal() const
Vector2 | get_collision_point() const
float | get_collision_safe_fraction() const
float | get_collision_unsafe_fraction() const
Vector2 | get_remainder() const
Vector2 | get_travel() const

---

## Method Descriptions

Object get_collider() const 

Returns the colliding body's attached Object, if a collision occurred.

---

int get_collider_id() const 

Returns the unique instance ID of the colliding body's attached Object, if a collision occurred. See Object.get_instance_id().

---

RID get_collider_rid() const 

Returns the colliding body's RID used by the PhysicsServer2D, if a collision occurred.

---

int get_collider_shape() const 

Returns the colliding body's shape index, if a collision occurred. See CollisionObject2D.

---

Vector2 get_collider_velocity() const 

Returns the colliding body's velocity, if a collision occurred.

---

float get_collision_depth() const 

Returns the length of overlap along the collision normal, if a collision occurred.

---

int get_collision_local_shape() const 

Returns the moving object's colliding shape, if a collision occurred.

---

Vector2 get_collision_normal() const 

Returns the colliding body's shape's normal at the point of collision, if a collision occurred.

---

Vector2 get_collision_point() const 

Returns the point of collision in global coordinates, if a collision occurred.

---

float get_collision_safe_fraction() const 

Returns the maximum fraction of the motion that can occur without a collision, between 0 and 1.

---

float get_collision_unsafe_fraction() const 

Returns the minimum fraction of the motion needed to collide, if a collision occurred, between 0 and 1.

---

Vector2 get_remainder() const 

Returns the moving object's remaining movement vector.

---

Vector2 get_travel() const 

Returns the moving object's travel before collision.
# PhysicsTestMotionResult3D

Inherits: RefCounted < Object

Describes the motion and collision result from PhysicsServer3D.body_test_motion().

## Description

Describes the motion and collision result from PhysicsServer3D.body_test_motion().

## Methods

Object | get_collider(collision_index: int = 0) const
int | get_collider_id(collision_index: int = 0) const
RID | get_collider_rid(collision_index: int = 0) const
int | get_collider_shape(collision_index: int = 0) const
Vector3 | get_collider_velocity(collision_index: int = 0) const
int | get_collision_count() const
float | get_collision_depth(collision_index: int = 0) const
int | get_collision_local_shape(collision_index: int = 0) const
Vector3 | get_collision_normal(collision_index: int = 0) const
Vector3 | get_collision_point(collision_index: int = 0) const
float | get_collision_safe_fraction() const
float | get_collision_unsafe_fraction() const
Vector3 | get_remainder() const
Vector3 | get_travel() const

---

## Method Descriptions

Object get_collider(collision_index: int = 0) const 

Returns the colliding body's attached Object given a collision index (the deepest collision by default), if a collision occurred.

---

int get_collider_id(collision_index: int = 0) const 

Returns the unique instance ID of the colliding body's attached Object given a collision index (the deepest collision by default), if a collision occurred. See Object.get_instance_id().

---

RID get_collider_rid(collision_index: int = 0) const 

Returns the colliding body's RID used by the PhysicsServer3D given a collision index (the deepest collision by default), if a collision occurred.

---

int get_collider_shape(collision_index: int = 0) const 

Returns the colliding body's shape index given a collision index (the deepest collision by default), if a collision occurred. See CollisionObject3D.

---

Vector3 get_collider_velocity(collision_index: int = 0) const 

Returns the colliding body's velocity given a collision index (the deepest collision by default), if a collision occurred.

---

int get_collision_count() const 

Returns the number of detected collisions.

---

float get_collision_depth(collision_index: int = 0) const 

Returns the length of overlap along the collision normal given a collision index (the deepest collision by default), if a collision occurred.

---

int get_collision_local_shape(collision_index: int = 0) const 

Returns the moving object's colliding shape given a collision index (the deepest collision by default), if a collision occurred.

---

Vector3 get_collision_normal(collision_index: int = 0) const 

Returns the colliding body's shape's normal at the point of collision given a collision index (the deepest collision by default), if a collision occurred.

---

Vector3 get_collision_point(collision_index: int = 0) const 

Returns the point of collision in global coordinates given a collision index (the deepest collision by default), if a collision occurred.

---

float get_collision_safe_fraction() const 

Returns the maximum fraction of the motion that can occur without a collision, between 0 and 1.

---

float get_collision_unsafe_fraction() const 

Returns the minimum fraction of the motion needed to collide, if a collision occurred, between 0 and 1.

---

Vector3 get_remainder() const 

Returns the moving object's remaining movement vector.

---

Vector3 get_travel() const 

Returns the moving object's travel before collision.
# ProjectSettings

Inherits: Object

Stores globally-accessible variables.

## Description

Stores variables that can be accessed from everywhere. Use get_setting(), set_setting() or has_setting() to access them. Variables stored in project.godot are also loaded into ProjectSettings, making this object very useful for reading custom game configuration options.

When naming a Project Settings property, use the full path to the setting including the category. For example, "application/config/name" for the project name. Category and property names can be viewed in the Project Settings dialog.

Feature tags: Project settings can be overridden for specific platforms and configurations (debug, release, ...) using feature tags.

Overriding: Any project setting can be overridden by creating a file named override.cfg in the project's root directory. This file is in the same format as project.godot, and can also be written using ConfigFile. This can also be used in exported projects by placing this file in the same directory as the project binary. Overriding will still take the base project settings' feature tags in account. Therefore, make sure to also override the setting with the desired feature tags if you want them to override base project settings on all platforms and configurations.

## Tutorials

- Project Settings
- 3D Physics Tests Demo [https://godotengine.org/asset-library/asset/2747]
- 3D Platformer Demo [https://godotengine.org/asset-library/asset/2748]
- Operating System Testing Demo [https://godotengine.org/asset-library/asset/2789]

## Properties

String | accessibility/general/accessibility_driver | "accesskit"
int | accessibility/general/accessibility_support | 0
int | accessibility/general/updates_per_second | 60
bool | animation/compatibility/default_parent_skeleton_in_mesh_instance_3d | false
bool | animation/warnings/check_angle_interpolation_type_conflicting | true
bool | animation/warnings/check_invalid_skeleton_modifier_node_paths | true
bool | animation/warnings/check_invalid_track_paths | true
Color | application/boot_splash/bg_color | Color(0.14, 0.14, 0.14, 1)
String | application/boot_splash/image | ""
int | application/boot_splash/minimum_display_time | 0
bool | application/boot_splash/show_image | true
int | application/boot_splash/stretch_mode | 1
bool | application/boot_splash/use_filter | true
bool | application/config/auto_accept_quit | true
String | application/config/custom_user_dir_name | ""
String | application/config/description | ""
bool | application/config/disable_project_settings_override | false
String | application/config/icon | ""
String | application/config/macos_native_icon | ""
String | application/config/name | ""
Dictionary | application/config/name_localized | {}
String | application/config/project_settings_override | ""
bool | application/config/quit_on_go_back | true
bool | application/config/use_custom_user_dir | false
bool | application/config/use_hidden_project_data_directory | true
String | application/config/version | ""
String | application/config/windows_native_icon | ""
bool | application/run/delta_smoothing | true
bool | application/run/disable_stderr | false
bool | application/run/disable_stdout | false
bool | application/run/enable_alt_space_menu | false
bool | application/run/flush_stdout_on_print | false
bool | application/run/flush_stdout_on_print.debug | true
int | application/run/frame_delay_msec | 0
bool | application/run/load_shell_environment | false
bool | application/run/low_processor_mode | false
int | application/run/low_processor_mode_sleep_usec | 6900
String | application/run/main_loop_type | "SceneTree"
String | application/run/main_scene | ""
int | application/run/max_fps | 0
bool | application/run/print_header | true
float | audio/buses/channel_disable_threshold_db | -60.0
float | audio/buses/channel_disable_time | 2.0
String | audio/buses/default_bus_layout | "res://default_bus_layout.tres"
String | audio/driver/driver |
bool | audio/driver/enable_input | false
int | audio/driver/mix_rate | 44100
int | audio/driver/mix_rate.web | 0
int | audio/driver/output_latency | 15
int | audio/driver/output_latency.web | 50
float | audio/general/2d_panning_strength | 0.5
float | audio/general/3d_panning_strength | 0.5
int | audio/general/default_playback_type | 0
int | audio/general/default_playback_type.web | 1
bool | audio/general/ios/mix_with_others | false
int | audio/general/ios/session_category | 0
bool | audio/general/text_to_speech | false
int | audio/video/video_delay_compensation_ms | 0
bool | collada/use_ambient | false
int | compression/formats/gzip/compression_level | -1
int | compression/formats/zlib/compression_level | -1
int | compression/formats/zstd/compression_level | 3
bool | compression/formats/zstd/long_distance_matching | false
int | compression/formats/zstd/window_log_size | 27
Color | debug/canvas_items/debug_redraw_color | Color(1, 0.2, 0.2, 0.5)
float | debug/canvas_items/debug_redraw_time | 1.0
bool | debug/file_logging/enable_file_logging | false
bool | debug/file_logging/enable_file_logging.pc | true
String | debug/file_logging/log_path | "user://logs/godot.log"
int | debug/file_logging/max_log_files | 5
int | debug/gdscript/warnings/assert_always_false | 1
int | debug/gdscript/warnings/assert_always_true | 1
int | debug/gdscript/warnings/confusable_capture_reassignment | 1
int | debug/gdscript/warnings/confusable_identifier | 1
int | debug/gdscript/warnings/confusable_local_declaration | 1
int | debug/gdscript/warnings/confusable_local_usage | 1
int | debug/gdscript/warnings/confusable_temporary_modification | 1
int | debug/gdscript/warnings/deprecated_keyword | 1
Dictionary | debug/gdscript/warnings/directory_rules | { "res://addons": 0 }
int | debug/gdscript/warnings/empty_file | 1
bool | debug/gdscript/warnings/enable | true
int | debug/gdscript/warnings/enum_variable_without_default | 1
int | debug/gdscript/warnings/get_node_default_without_onready | 2
int | debug/gdscript/warnings/incompatible_ternary | 1
int | debug/gdscript/warnings/inference_on_variant | 2
int | debug/gdscript/warnings/inferred_declaration | 0
int | debug/gdscript/warnings/int_as_enum_without_cast | 1
int | debug/gdscript/warnings/int_as_enum_without_match | 1
int | debug/gdscript/warnings/integer_division | 1
int | debug/gdscript/warnings/missing_await | 0
int | debug/gdscript/warnings/missing_tool | 1
int | debug/gdscript/warnings/narrowing_conversion | 1
int | debug/gdscript/warnings/native_method_override | 2
int | debug/gdscript/warnings/onready_with_export | 2
int | debug/gdscript/warnings/redundant_await | 1
int | debug/gdscript/warnings/redundant_static_unload | 1
bool | debug/gdscript/warnings/renamed_in_godot_4_hint | true
int | debug/gdscript/warnings/return_value_discarded | 0
int | debug/gdscript/warnings/shadowed_global_identifier | 1
int | debug/gdscript/warnings/shadowed_variable | 1
int | debug/gdscript/warnings/shadowed_variable_base_class | 1
int | debug/gdscript/warnings/standalone_expression | 1
int | debug/gdscript/warnings/standalone_ternary | 1
int | debug/gdscript/warnings/static_called_on_instance | 1
int | debug/gdscript/warnings/unassigned_variable | 1
int | debug/gdscript/warnings/unassigned_variable_op_assign | 1
int | debug/gdscript/warnings/unreachable_code | 1
int | debug/gdscript/warnings/unreachable_pattern | 1
int | debug/gdscript/warnings/unsafe_call_argument | 0
int | debug/gdscript/warnings/unsafe_cast | 0
int | debug/gdscript/warnings/unsafe_method_access | 0
int | debug/gdscript/warnings/unsafe_property_access | 0
int | debug/gdscript/warnings/unsafe_void_return | 1
int | debug/gdscript/warnings/untyped_declaration | 0
int | debug/gdscript/warnings/unused_local_constant | 1
int | debug/gdscript/warnings/unused_parameter | 1
int | debug/gdscript/warnings/unused_private_class_variable | 1
int | debug/gdscript/warnings/unused_signal | 1
int | debug/gdscript/warnings/unused_variable | 1
String | debug/settings/crash_handler/message | "Please include this when reporting the bug to the project developer."
String | debug/settings/crash_handler/message.editor | "Please include this when reporting the bug on: https://github.com/godotengine/godot/issues"
bool | debug/settings/gdscript/always_track_call_stacks | false
bool | debug/settings/gdscript/always_track_local_variables | false
int | debug/settings/gdscript/max_call_stack | 1024
bool | debug/settings/physics_interpolation/enable_warnings | true
int | debug/settings/profiler/max_functions | 16384
int | debug/settings/profiler/max_timestamp_query_elements | 256
bool | debug/settings/stdout/print_fps | false
bool | debug/settings/stdout/print_gpu_profile | false
bool | debug/settings/stdout/verbose_stdout | false
bool | debug/shader_language/warnings/device_limit_exceeded | true
bool | debug/shader_language/warnings/enable | true
bool | debug/shader_language/warnings/float_comparison | true
bool | debug/shader_language/warnings/formatting_error | true
bool | debug/shader_language/warnings/magic_position_write | true
bool | debug/shader_language/warnings/treat_warnings_as_errors | false
bool | debug/shader_language/warnings/unused_constant | true
bool | debug/shader_language/warnings/unused_function | true
bool | debug/shader_language/warnings/unused_local_variable | true
bool | debug/shader_language/warnings/unused_struct | true
bool | debug/shader_language/warnings/unused_uniform | true
bool | debug/shader_language/warnings/unused_varying | true
Color | debug/shapes/avoidance/2d/agents_radius_color | Color(1, 1, 0, 0.25)
bool | debug/shapes/avoidance/2d/enable_agents_radius | true
bool | debug/shapes/avoidance/2d/enable_obstacles_radius | true
bool | debug/shapes/avoidance/2d/enable_obstacles_static | true
Color | debug/shapes/avoidance/2d/obstacles_radius_color | Color(1, 0.5, 0, 0.25)
Color | debug/shapes/avoidance/2d/obstacles_static_edge_pushin_color | Color(1, 0, 0, 1)
Color | debug/shapes/avoidance/2d/obstacles_static_edge_pushout_color | Color(1, 1, 0, 1)
Color | debug/shapes/avoidance/2d/obstacles_static_face_pushin_color | Color(1, 0, 0, 0)
Color | debug/shapes/avoidance/2d/obstacles_static_face_pushout_color | Color(1, 1, 0, 0.5)
Color | debug/shapes/avoidance/3d/agents_radius_color | Color(1, 1, 0, 0.25)
bool | debug/shapes/avoidance/3d/enable_agents_radius | true
bool | debug/shapes/avoidance/3d/enable_obstacles_radius | true
bool | debug/shapes/avoidance/3d/enable_obstacles_static | true
Color | debug/shapes/avoidance/3d/obstacles_radius_color | Color(1, 0.5, 0, 0.25)
Color | debug/shapes/avoidance/3d/obstacles_static_edge_pushin_color | Color(1, 0, 0, 1)
Color | debug/shapes/avoidance/3d/obstacles_static_edge_pushout_color | Color(1, 1, 0, 1)
Color | debug/shapes/avoidance/3d/obstacles_static_face_pushin_color | Color(1, 0, 0, 0)
Color | debug/shapes/avoidance/3d/obstacles_static_face_pushout_color | Color(1, 1, 0, 0.5)
Color | debug/shapes/collision/contact_color | Color(1, 0.2, 0.1, 0.8)
bool | debug/shapes/collision/draw_2d_outlines | true
int | debug/shapes/collision/max_contacts_displayed | 10000
Color | debug/shapes/collision/shape_color | Color(0, 0.6, 0.7, 0.42)
Color | debug/shapes/navigation/2d/agent_path_color | Color(1, 0, 0, 1)
float | debug/shapes/navigation/2d/agent_path_point_size | 4.0
Color | debug/shapes/navigation/2d/edge_connection_color | Color(1, 0, 1, 1)
bool | debug/shapes/navigation/2d/enable_agent_paths | true
bool | debug/shapes/navigation/2d/enable_edge_connections | true
bool | debug/shapes/navigation/2d/enable_edge_lines | true
bool | debug/shapes/navigation/2d/enable_geometry_face_random_color | true
bool | debug/shapes/navigation/2d/enable_link_connections | true
Color | debug/shapes/navigation/2d/geometry_edge_color | Color(0.5, 1, 1, 1)
Color | debug/shapes/navigation/2d/geometry_edge_disabled_color | Color(0.5, 0.5, 0.5, 1)
Color | debug/shapes/navigation/2d/geometry_face_color | Color(0.5, 1, 1, 0.4)
Color | debug/shapes/navigation/2d/geometry_face_disabled_color | Color(0.5, 0.5, 0.5, 0.4)
Color | debug/shapes/navigation/2d/link_connection_color | Color(1, 0.5, 1, 1)
Color | debug/shapes/navigation/2d/link_connection_disabled_color | Color(0.5, 0.5, 0.5, 1)
Color | debug/shapes/navigation/3d/agent_path_color | Color(1, 0, 0, 1)
float | debug/shapes/navigation/3d/agent_path_point_size | 4.0
Color | debug/shapes/navigation/3d/edge_connection_color | Color(1, 0, 1, 1)
bool | debug/shapes/navigation/3d/enable_agent_paths | true
bool | debug/shapes/navigation/3d/enable_agent_paths_xray | true
bool | debug/shapes/navigation/3d/enable_edge_connections | true
bool | debug/shapes/navigation/3d/enable_edge_connections_xray | true
bool | debug/shapes/navigation/3d/enable_edge_lines | true
bool | debug/shapes/navigation/3d/enable_edge_lines_xray | true
bool | debug/shapes/navigation/3d/enable_geometry_face_random_color | true
bool | debug/shapes/navigation/3d/enable_link_connections | true
bool | debug/shapes/navigation/3d/enable_link_connections_xray | true
Color | debug/shapes/navigation/3d/geometry_edge_color | Color(0.5, 1, 1, 1)
Color | debug/shapes/navigation/3d/geometry_edge_disabled_color | Color(0.5, 0.5, 0.5, 1)
Color | debug/shapes/navigation/3d/geometry_face_color | Color(0.5, 1, 1, 0.4)
Color | debug/shapes/navigation/3d/geometry_face_disabled_color | Color(0.5, 0.5, 0.5, 0.4)
Color | debug/shapes/navigation/3d/link_connection_color | Color(1, 0.5, 1, 1)
Color | debug/shapes/navigation/3d/link_connection_disabled_color | Color(0.5, 0.5, 0.5, 1)
Color | debug/shapes/paths/geometry_color | Color(0.1, 1, 0.7, 0.4)
float | debug/shapes/paths/geometry_width | 2.0
String | display/display_server/driver |
String | display/display_server/driver.android |
String | display/display_server/driver.ios |
String | display/display_server/driver.linuxbsd |
String | display/display_server/driver.macos |
String | display/display_server/driver.visionos |
String | display/display_server/driver.windows |
String | display/mouse_cursor/custom_image | ""
Vector2 | display/mouse_cursor/custom_image_hotspot | Vector2(0, 0)
Vector2 | display/mouse_cursor/tooltip_position_offset | Vector2(10, 10)
bool | display/window/dpi/allow_hidpi | true
bool | display/window/energy_saving/keep_screen_on | true
bool | display/window/frame_pacing/android/enable_frame_pacing | true
int | display/window/frame_pacing/android/swappy_mode | 2
int | display/window/handheld/orientation | 0
bool | display/window/hdr/request_hdr_output | false
bool | display/window/ios/allow_high_refresh_rate | true
bool | display/window/ios/hide_home_indicator | true
bool | display/window/ios/hide_status_bar | true
bool | display/window/ios/suppress_ui_gesture | true
bool | display/window/per_pixel_transparency/allowed | false
bool | display/window/size/always_on_top | false
bool | display/window/size/borderless | false
bool | display/window/size/extend_to_title | false
Vector2i | display/window/size/initial_position | Vector2i(0, 0)
int | display/window/size/initial_position_type | 1
int | display/window/size/initial_screen | 0
bool | display/window/size/maximize_disabled | false
bool | display/window/size/minimize_disabled | false
int | display/window/size/mode | 0
bool | display/window/size/no_focus | false
bool | display/window/size/resizable | true
bool | display/window/size/sharp_corners | false
bool | display/window/size/transparent | false
int | display/window/size/viewport_height | 648
int | display/window/size/viewport_width | 1152
int | display/window/size/window_height_override | 0
int | display/window/size/window_width_override | 0
String | display/window/stretch/aspect | "keep"
String | display/window/stretch/mode | "disabled"
float | display/window/stretch/scale | 1.0
String | display/window/stretch/scale_mode | "fractional"
bool | display/window/subwindows/embed_subwindows | true
int | display/window/vsync/vsync_mode | 1
String | dotnet/project/assembly_name | ""
int | dotnet/project/assembly_reload_attempts | 3
String | dotnet/project/solution_directory | ""
bool | editor/export/convert_text_resources_to_binary | true
int | editor/import/atlas_max_width | 2048
bool | editor/import/reimport_missing_imported_files | true
bool | editor/import/use_multiple_threads | true
int | editor/movie_writer/audio_bit_depth | 16
bool | editor/movie_writer/disable_vsync | false
int | editor/movie_writer/fps | 60
int | editor/movie_writer/mix_rate | 48000
String | editor/movie_writer/movie_file | ""
float | editor/movie_writer/ogv/audio_quality | 0.5
int | editor/movie_writer/ogv/encoding_speed | 4
int | editor/movie_writer/ogv/keyframe_interval | 64
int | editor/movie_writer/speaker_mode | 0
float | editor/movie_writer/video_quality | 0.75
String | editor/naming/default_signal_callback_name | "_on_{node_name}_{signal_name}"
String | editor/naming/default_signal_callback_to_self_name | "_on_{signal_name}"
int | editor/naming/node_name_casing | 0
int | editor/naming/node_name_num_separator | 0
int | editor/naming/scene_name_casing | 2
int | editor/naming/script_name_casing | 0
String | editor/run/main_run_args | ""
PackedStringArray | editor/script/search_in_file_extensions |
String | editor/script/templates_search_path | "res://script_templates"
bool | editor/version_control/autoload_on_startup | false
String | editor/version_control/plugin_name | ""
bool | filesystem/import/blender/enabled | true
bool | filesystem/import/blender/enabled.android | false
bool | filesystem/import/blender/enabled.web | false
bool | filesystem/import/fbx2gltf/enabled | true
bool | filesystem/import/fbx2gltf/enabled.android | false
bool | filesystem/import/fbx2gltf/enabled.web | false
int | gui/common/default_scroll_deadzone | 0
int | gui/common/drag_threshold | 10
int | gui/common/show_focus_state_on_pointer_event | 1
bool | gui/common/snap_controls_to_pixels | true
int | gui/common/swap_cancel_ok | 0
int | gui/common/text_edit_undo_stack_max_size | 1024
bool | gui/fonts/dynamic_fonts/use_oversampling | true
String | gui/theme/custom | ""
String | gui/theme/custom_font | ""
int | gui/theme/default_font_antialiasing | 1
bool | gui/theme/default_font_generate_mipmaps | false
int | gui/theme/default_font_hinting | 1
bool | gui/theme/default_font_multichannel_signed_distance_field | false
int | gui/theme/default_font_subpixel_positioning | 1
float | gui/theme/default_theme_scale | 1.0
int | gui/theme/lcd_subpixel_layout | 1
float | gui/timers/button_shortcut_feedback_highlight_time | 0.2
int | gui/timers/incremental_search_max_interval_msec | 2000
float | gui/timers/text_edit_idle_detect_sec | 3
float | gui/timers/tooltip_delay_sec | 0.5
float | gui/timers/tooltip_delay_sec.editor_hint | 0.5
Dictionary | input/ui_accept |
Dictionary | input/ui_accessibility_drag_and_drop |
Dictionary | input/ui_cancel |
Dictionary | input/ui_close_dialog |
Dictionary | input/ui_close_dialog.macos |
Dictionary | input/ui_colorpicker_delete_preset |
Dictionary | input/ui_copy |
Dictionary | input/ui_cut |
Dictionary | input/ui_down |
Dictionary | input/ui_end |
Dictionary | input/ui_filedialog_delete |
Dictionary | input/ui_filedialog_find |
Dictionary | input/ui_filedialog_focus_path |
Dictionary | input/ui_filedialog_focus_path.macos |
Dictionary | input/ui_filedialog_refresh |
Dictionary | input/ui_filedialog_show_hidden |
Dictionary | input/ui_filedialog_up_one_level |
Dictionary | input/ui_focus_mode |
Dictionary | input/ui_focus_next |
Dictionary | input/ui_focus_prev |
Dictionary | input/ui_graph_delete |
Dictionary | input/ui_graph_duplicate |
Dictionary | input/ui_graph_follow_left |
Dictionary | input/ui_graph_follow_left.macos |
Dictionary | input/ui_graph_follow_right |
Dictionary | input/ui_graph_follow_right.macos |
Dictionary | input/ui_home |
Dictionary | input/ui_left |
Dictionary | input/ui_menu |
Dictionary | input/ui_page_down |
Dictionary | input/ui_page_up |
Dictionary | input/ui_paste |
Dictionary | input/ui_redo |
Dictionary | input/ui_right |
Dictionary | input/ui_select |
Dictionary | input/ui_swap_input_direction |
Dictionary | input/ui_text_add_selection_for_next_occurrence |
Dictionary | input/ui_text_backspace |
Dictionary | input/ui_text_backspace_all_to_left |
Dictionary | input/ui_text_backspace_all_to_left.macos |
Dictionary | input/ui_text_backspace_word |
Dictionary | input/ui_text_backspace_word.macos |
Dictionary | input/ui_text_caret_add_above |
Dictionary | input/ui_text_caret_add_above.macos |
Dictionary | input/ui_text_caret_add_below |
Dictionary | input/ui_text_caret_add_below.macos |
Dictionary | input/ui_text_caret_document_end |
Dictionary | input/ui_text_caret_document_end.macos |
Dictionary | input/ui_text_caret_document_start |
Dictionary | input/ui_text_caret_document_start.macos |
Dictionary | input/ui_text_caret_down |
Dictionary | input/ui_text_caret_left |
Dictionary | input/ui_text_caret_line_end |
Dictionary | input/ui_text_caret_line_end.macos |
Dictionary | input/ui_text_caret_line_start |
Dictionary | input/ui_text_caret_line_start.macos |
Dictionary | input/ui_text_caret_page_down |
Dictionary | input/ui_text_caret_page_up |
Dictionary | input/ui_text_caret_right |
Dictionary | input/ui_text_caret_up |
Dictionary | input/ui_text_caret_word_left |
Dictionary | input/ui_text_caret_word_left.macos |
Dictionary | input/ui_text_caret_word_right |
Dictionary | input/ui_text_caret_word_right.macos |
Dictionary | input/ui_text_clear_carets_and_selection |
Dictionary | input/ui_text_completion_accept |
Dictionary | input/ui_text_completion_query |
Dictionary | input/ui_text_completion_replace |
Dictionary | input/ui_text_dedent |
Dictionary | input/ui_text_delete |
Dictionary | input/ui_text_delete_all_to_right |
Dictionary | input/ui_text_delete_all_to_right.macos |
Dictionary | input/ui_text_delete_word |
Dictionary | input/ui_text_delete_word.macos |
Dictionary | input/ui_text_indent |
Dictionary | input/ui_text_newline |
Dictionary | input/ui_text_newline_above |
Dictionary | input/ui_text_newline_blank |
Dictionary | input/ui_text_scroll_down |
Dictionary | input/ui_text_scroll_down.macos |
Dictionary | input/ui_text_scroll_up |
Dictionary | input/ui_text_scroll_up.macos |
Dictionary | input/ui_text_select_all |
Dictionary | input/ui_text_select_word_under_caret |
Dictionary | input/ui_text_select_word_under_caret.macos |
Dictionary | input/ui_text_skip_selection_for_next_occurrence |
Dictionary | input/ui_text_submit |
Dictionary | input/ui_text_toggle_insert_mode |
Dictionary | input/ui_undo |
Dictionary | input/ui_unicode_start |
Dictionary | input/ui_up |
bool | input_devices/buffering/agile_event_flushing | false
bool | input_devices/compatibility/legacy_just_pressed_behavior | false
bool | input_devices/joypads/ignore_joypad_on_unfocused_application | false
String | input_devices/pen_tablet/driver |
String | input_devices/pen_tablet/driver.windows |
bool | input_devices/pointing/android/disable_scroll_deadzone | false
bool | input_devices/pointing/android/enable_long_press_as_right_click | false
bool | input_devices/pointing/android/enable_pan_and_scale_gestures | false
bool | input_devices/pointing/android/override_volume_buttons | false
int | input_devices/pointing/android/rotary_input_scroll_axis | 1
bool | input_devices/pointing/emulate_mouse_from_touch | true
bool | input_devices/pointing/emulate_touch_from_mouse | false
bool | input_devices/sensors/enable_accelerometer | false
bool | input_devices/sensors/enable_gravity | false
bool | input_devices/sensors/enable_gyroscope | false
bool | input_devices/sensors/enable_magnetometer | false
String | internationalization/locale/fallback | "en"
bool | internationalization/locale/include_text_server_data | false
int | internationalization/locale/line_breaking_strictness | 0
String | internationalization/locale/test | ""
bool | internationalization/pseudolocalization/double_vowels | false
float | internationalization/pseudolocalization/expansion_ratio | 0.0
bool | internationalization/pseudolocalization/fake_bidi | false
bool | internationalization/pseudolocalization/override | false
String | internationalization/pseudolocalization/prefix | "["
bool | internationalization/pseudolocalization/replace_with_accents | true
bool | internationalization/pseudolocalization/skip_placeholders | true
String | internationalization/pseudolocalization/suffix | "]"
bool | internationalization/pseudolocalization/use_pseudolocalization | false
bool | internationalization/rendering/force_right_to_left_layout_direction | false
bool | internationalization/rendering/root_node_auto_translate | true
int | internationalization/rendering/root_node_layout_direction | 0
String | internationalization/rendering/text_driver | ""
String | layer_names/2d_navigation/layer_1 | ""
String | layer_names/2d_navigation/layer_2 | ""
String | layer_names/2d_navigation/layer_3 | ""
String | layer_names/2d_navigation/layer_4 | ""
String | layer_names/2d_navigation/layer_5 | ""
String | layer_names/2d_navigation/layer_6 | ""
String | layer_names/2d_navigation/layer_7 | ""
String | layer_names/2d_navigation/layer_8 | ""
String | layer_names/2d_navigation/layer_9 | ""
String | layer_names/2d_navigation/layer_10 | ""
String | layer_names/2d_navigation/layer_11 | ""
String | layer_names/2d_navigation/layer_12 | ""
String | layer_names/2d_navigation/layer_13 | ""
String | layer_names/2d_navigation/layer_14 | ""
String | layer_names/2d_navigation/layer_15 | ""
String | layer_names/2d_navigation/layer_16 | ""
String | layer_names/2d_navigation/layer_17 | ""
String | layer_names/2d_navigation/layer_18 | ""
String | layer_names/2d_navigation/layer_19 | ""
String | layer_names/2d_navigation/layer_20 | ""
String | layer_names/2d_navigation/layer_21 | ""
String | layer_names/2d_navigation/layer_22 | ""
String | layer_names/2d_navigation/layer_23 | ""
String | layer_names/2d_navigation/layer_24 | ""
String | layer_names/2d_navigation/layer_25 | ""
String | layer_names/2d_navigation/layer_26 | ""
String | layer_names/2d_navigation/layer_27 | ""
String | layer_names/2d_navigation/layer_28 | ""
String | layer_names/2d_navigation/layer_29 | ""
String | layer_names/2d_navigation/layer_30 | ""
String | layer_names/2d_navigation/layer_31 | ""
String | layer_names/2d_navigation/layer_32 | ""
String | layer_names/2d_physics/layer_1 | ""
String | layer_names/2d_physics/layer_2 | ""
String | layer_names/2d_physics/layer_3 | ""
String | layer_names/2d_physics/layer_4 | ""
String | layer_names/2d_physics/layer_5 | ""
String | layer_names/2d_physics/layer_6 | ""
String | layer_names/2d_physics/layer_7 | ""
String | layer_names/2d_physics/layer_8 | ""
String | layer_names/2d_physics/layer_9 | ""
String | layer_names/2d_physics/layer_10 | ""
String | layer_names/2d_physics/layer_11 | ""
String | layer_names/2d_physics/layer_12 | ""
String | layer_names/2d_physics/layer_13 | ""
String | layer_names/2d_physics/layer_14 | ""
String | layer_names/2d_physics/layer_15 | ""
String | layer_names/2d_physics/layer_16 | ""
String | layer_names/2d_physics/layer_17 | ""
String | layer_names/2d_physics/layer_18 | ""
String | layer_names/2d_physics/layer_19 | ""
String | layer_names/2d_physics/layer_20 | ""
String | layer_names/2d_physics/layer_21 | ""
String | layer_names/2d_physics/layer_22 | ""
String | layer_names/2d_physics/layer_23 | ""
String | layer_names/2d_physics/layer_24 | ""
String | layer_names/2d_physics/layer_25 | ""
String | layer_names/2d_physics/layer_26 | ""
String | layer_names/2d_physics/layer_27 | ""
String | layer_names/2d_physics/layer_28 | ""
String | layer_names/2d_physics/layer_29 | ""
String | layer_names/2d_physics/layer_30 | ""
String | layer_names/2d_physics/layer_31 | ""
String | layer_names/2d_physics/layer_32 | ""
String | layer_names/2d_render/layer_1 | ""
String | layer_names/2d_render/layer_2 | ""
String | layer_names/2d_render/layer_3 | ""
String | layer_names/2d_render/layer_4 | ""
String | layer_names/2d_render/layer_5 | ""
String | layer_names/2d_render/layer_6 | ""
String | layer_names/2d_render/layer_7 | ""
String | layer_names/2d_render/layer_8 | ""
String | layer_names/2d_render/layer_9 | ""
String | layer_names/2d_render/layer_10 | ""
String | layer_names/2d_render/layer_11 | ""
String | layer_names/2d_render/layer_12 | ""
String | layer_names/2d_render/layer_13 | ""
String | layer_names/2d_render/layer_14 | ""
String | layer_names/2d_render/layer_15 | ""
String | layer_names/2d_render/layer_16 | ""
String | layer_names/2d_render/layer_17 | ""
String | layer_names/2d_render/layer_18 | ""
String | layer_names/2d_render/layer_19 | ""
String | layer_names/2d_render/layer_20 | ""
String | layer_names/3d_navigation/layer_1 | ""
String | layer_names/3d_navigation/layer_2 | ""
String | layer_names/3d_navigation/layer_3 | ""
String | layer_names/3d_navigation/layer_4 | ""
String | layer_names/3d_navigation/layer_5 | ""
String | layer_names/3d_navigation/layer_6 | ""
String | layer_names/3d_navigation/layer_7 | ""
String | layer_names/3d_navigation/layer_8 | ""
String | layer_names/3d_navigation/layer_9 | ""
String | layer_names/3d_navigation/layer_10 | ""
String | layer_names/3d_navigation/layer_11 | ""
String | layer_names/3d_navigation/layer_12 | ""
String | layer_names/3d_navigation/layer_13 | ""
String | layer_names/3d_navigation/layer_14 | ""
String | layer_names/3d_navigation/layer_15 | ""
String | layer_names/3d_navigation/layer_16 | ""
String | layer_names/3d_navigation/layer_17 | ""
String | layer_names/3d_navigation/layer_18 | ""
String | layer_names/3d_navigation/layer_19 | ""
String | layer_names/3d_navigation/layer_20 | ""
String | layer_names/3d_navigation/layer_21 | ""
String | layer_names/3d_navigation/layer_22 | ""
String | layer_names/3d_navigation/layer_23 | ""
String | layer_names/3d_navigation/layer_24 | ""
String | layer_names/3d_navigation/layer_25 | ""
String | layer_names/3d_navigation/layer_26 | ""
String | layer_names/3d_navigation/layer_27 | ""
String | layer_names/3d_navigation/layer_28 | ""
String | layer_names/3d_navigation/layer_29 | ""
String | layer_names/3d_navigation/layer_30 | ""
String | layer_names/3d_navigation/layer_31 | ""
String | layer_names/3d_navigation/layer_32 | ""
String | layer_names/3d_physics/layer_1 | ""
String | layer_names/3d_physics/layer_2 | ""
String | layer_names/3d_physics/layer_3 | ""
String | layer_names/3d_physics/layer_4 | ""
String | layer_names/3d_physics/layer_5 | ""
String | layer_names/3d_physics/layer_6 | ""
String | layer_names/3d_physics/layer_7 | ""
String | layer_names/3d_physics/layer_8 | ""
String | layer_names/3d_physics/layer_9 | ""
String | layer_names/3d_physics/layer_10 | ""
String | layer_names/3d_physics/layer_11 | ""
String | layer_names/3d_physics/layer_12 | ""
String | layer_names/3d_physics/layer_13 | ""
String | layer_names/3d_physics/layer_14 | ""
String | layer_names/3d_physics/layer_15 | ""
String | layer_names/3d_physics/layer_16 | ""
String | layer_names/3d_physics/layer_17 | ""
String | layer_names/3d_physics/layer_18 | ""
String | layer_names/3d_physics/layer_19 | ""
String | layer_names/3d_physics/layer_20 | ""
String | layer_names/3d_physics/layer_21 | ""
String | layer_names/3d_physics/layer_22 | ""
String | layer_names/3d_physics/layer_23 | ""
String | layer_names/3d_physics/layer_24 | ""
String | layer_names/3d_physics/layer_25 | ""
String | layer_names/3d_physics/layer_26 | ""
String | layer_names/3d_physics/layer_27 | ""
String | layer_names/3d_physics/layer_28 | ""
String | layer_names/3d_physics/layer_29 | ""
String | layer_names/3d_physics/layer_30 | ""
String | layer_names/3d_physics/layer_31 | ""
String | layer_names/3d_physics/layer_32 | ""
String | layer_names/3d_render/layer_1 | ""
String | layer_names/3d_render/layer_2 | ""
String | layer_names/3d_render/layer_3 | ""
String | layer_names/3d_render/layer_4 | ""
String | layer_names/3d_render/layer_5 | ""
String | layer_names/3d_render/layer_6 | ""
String | layer_names/3d_render/layer_7 | ""
String | layer_names/3d_render/layer_8 | ""
String | layer_names/3d_render/layer_9 | ""
String | layer_names/3d_render/layer_10 | ""
String | layer_names/3d_render/layer_11 | ""
String | layer_names/3d_render/layer_12 | ""
String | layer_names/3d_render/layer_13 | ""
String | layer_names/3d_render/layer_14 | ""
String | layer_names/3d_render/layer_15 | ""
String | layer_names/3d_render/layer_16 | ""
String | layer_names/3d_render/layer_17 | ""
String | layer_names/3d_render/layer_18 | ""
String | layer_names/3d_render/layer_19 | ""
String | layer_names/3d_render/layer_20 | ""
String | layer_names/avoidance/layer_1 | ""
String | layer_names/avoidance/layer_2 | ""
String | layer_names/avoidance/layer_3 | ""
String | layer_names/avoidance/layer_4 | ""
String | layer_names/avoidance/layer_5 | ""
String | layer_names/avoidance/layer_6 | ""
String | layer_names/avoidance/layer_7 | ""
String | layer_names/avoidance/layer_8 | ""
String | layer_names/avoidance/layer_9 | ""
String | layer_names/avoidance/layer_10 | ""
String | layer_names/avoidance/layer_11 | ""
String | layer_names/avoidance/layer_12 | ""
String | layer_names/avoidance/layer_13 | ""
String | layer_names/avoidance/layer_14 | ""
String | layer_names/avoidance/layer_15 | ""
String | layer_names/avoidance/layer_16 | ""
String | layer_names/avoidance/layer_17 | ""
String | layer_names/avoidance/layer_18 | ""
String | layer_names/avoidance/layer_19 | ""
String | layer_names/avoidance/layer_20 | ""
String | layer_names/avoidance/layer_21 | ""
String | layer_names/avoidance/layer_22 | ""
String | layer_names/avoidance/layer_23 | ""
String | layer_names/avoidance/layer_24 | ""
String | layer_names/avoidance/layer_25 | ""
String | layer_names/avoidance/layer_26 | ""
String | layer_names/avoidance/layer_27 | ""
String | layer_names/avoidance/layer_28 | ""
String | layer_names/avoidance/layer_29 | ""
String | layer_names/avoidance/layer_30 | ""
String | layer_names/avoidance/layer_31 | ""
String | layer_names/avoidance/layer_32 | ""
int | memory/limits/message_queue/max_size_mb | 32
float | navigation/2d/default_cell_size | 1.0
float | navigation/2d/default_edge_connection_margin | 1.0
float | navigation/2d/default_link_connection_radius | 4.0
float | navigation/2d/merge_rasterizer_cell_scale | 1.0
String | navigation/2d/navigation_engine | "DEFAULT"
bool | navigation/2d/use_edge_connections | true
bool | navigation/2d/warnings/navmesh_cell_size_mismatch | true
bool | navigation/2d/warnings/navmesh_edge_merge_errors | true
float | navigation/3d/default_cell_height | 0.25
float | navigation/3d/default_cell_size | 0.25
float | navigation/3d/default_edge_connection_margin | 0.25
float | navigation/3d/default_link_connection_radius | 1.0
Vector3 | navigation/3d/default_up | Vector3(0, 1, 0)
float | navigation/3d/merge_rasterizer_cell_scale | 1.0
String | navigation/3d/navigation_engine | "DEFAULT"
bool | navigation/3d/use_edge_connections | true
bool | navigation/3d/warnings/navmesh_cell_size_mismatch | true
bool | navigation/3d/warnings/navmesh_edge_merge_errors | true
bool | navigation/avoidance/thread_model/avoidance_use_high_priority_threads | true
bool | navigation/avoidance/thread_model/avoidance_use_multiple_threads | true
bool | navigation/baking/thread_model/baking_use_high_priority_threads | true
bool | navigation/baking/thread_model/baking_use_multiple_threads | true
bool | navigation/baking/use_crash_prevention_checks | true
int | navigation/pathfinding/max_threads | 4
bool | navigation/world/map_use_async_iterations | true
bool | navigation/world/region_use_async_iterations | true
int | network/limits/debugger/max_chars_per_second | 32768
int | network/limits/debugger/max_errors_per_second | 400
int | network/limits/debugger/max_queued_messages | 2048
int | network/limits/debugger/max_warnings_per_second | 400
int | network/limits/packet_peer_stream/max_buffer_po2 | 16
int | network/limits/tcp/connect_timeout_seconds | 30
int | network/limits/unix/connect_timeout_seconds | 30
int | network/limits/webrtc/max_channel_in_buffer_kb | 64
String | network/tls/certificate_bundle_override | ""
bool | network/tls/enable_tls_v1.3 | true
float | physics/2d/default_angular_damp | 1.0
float | physics/2d/default_gravity | 980.0
Vector2 | physics/2d/default_gravity_vector | Vector2(0, 1)
float | physics/2d/default_linear_damp | 0.1
String | physics/2d/physics_engine | "DEFAULT"
bool | physics/2d/run_on_separate_thread | false
float | physics/2d/sleep_threshold_angular | 0.13962634
float | physics/2d/sleep_threshold_linear | 2.0
float | physics/2d/solver/contact_max_allowed_penetration | 0.3
float | physics/2d/solver/contact_max_separation | 1.5
float | physics/2d/solver/contact_recycle_radius | 1.0
float | physics/2d/solver/default_constraint_bias | 0.2
float | physics/2d/solver/default_contact_bias | 0.8
int | physics/2d/solver/solver_iterations | 16
float | physics/2d/time_before_sleep | 0.5
float | physics/3d/default_angular_damp | 0.1
float | physics/3d/default_gravity | 9.8
Vector3 | physics/3d/default_gravity_vector | Vector3(0, -1, 0)
float | physics/3d/default_linear_damp | 0.1
String | physics/3d/physics_engine | "DEFAULT"
String | physics/3d/physics_interpolation/scene_traversal | "DEFAULT"
bool | physics/3d/run_on_separate_thread | false
float | physics/3d/sleep_threshold_angular | 0.13962634
float | physics/3d/sleep_threshold_linear | 0.1
float | physics/3d/solver/contact_max_allowed_penetration | 0.01
float | physics/3d/solver/contact_max_separation | 0.05
float | physics/3d/solver/contact_recycle_radius | 0.01
float | physics/3d/solver/default_contact_bias | 0.8
int | physics/3d/solver/solver_iterations | 16
float | physics/3d/time_before_sleep | 0.5
bool | physics/common/enable_object_picking | true
int | physics/common/max_physics_steps_per_frame | 8
bool | physics/common/physics_interpolation | false
float | physics/common/physics_jitter_fix | 0.5
int | physics/common/physics_ticks_per_second | 60
float | physics/jolt_physics_3d/collisions/active_edge_threshold | 0.87266463
float | physics/jolt_physics_3d/collisions/collision_margin_fraction | 0.08
int | physics/jolt_physics_3d/joints/world_node | 0
float | physics/jolt_physics_3d/limits/max_angular_velocity | 47.12389
int | physics/jolt_physics_3d/limits/max_bodies | 10240
int | physics/jolt_physics_3d/limits/max_body_pairs | 65536
int | physics/jolt_physics_3d/limits/max_contact_constraints | 20480
float | physics/jolt_physics_3d/limits/max_linear_velocity | 500.0
int | physics/jolt_physics_3d/limits/temporary_memory_buffer_size | 32
float | physics/jolt_physics_3d/limits/world_boundary_shape_size | 2000.0
float | physics/jolt_physics_3d/motion_queries/recovery_amount | 0.4
int | physics/jolt_physics_3d/motion_queries/recovery_iterations | 4
bool | physics/jolt_physics_3d/motion_queries/use_enhanced_internal_edge_removal | true
bool | physics/jolt_physics_3d/queries/enable_ray_cast_face_index | false
bool | physics/jolt_physics_3d/queries/use_enhanced_internal_edge_removal | false
bool | physics/jolt_physics_3d/simulation/allow_sleep | true
float | physics/jolt_physics_3d/simulation/baumgarte_stabilization_factor | 0.2
float | physics/jolt_physics_3d/simulation/body_pair_contact_cache_angle_threshold | 0.034906585
float | physics/jolt_physics_3d/simulation/body_pair_contact_cache_distance_threshold | 0.001
bool | physics/jolt_physics_3d/simulation/body_pair_contact_cache_enabled | true
float | physics/jolt_physics_3d/simulation/bounce_velocity_threshold | 1.0
float | physics/jolt_physics_3d/simulation/continuous_cd_max_penetration | 0.25
float | physics/jolt_physics_3d/simulation/continuous_cd_movement_threshold | 0.75
bool | physics/jolt_physics_3d/simulation/generate_all_kinematic_contacts | false
float | physics/jolt_physics_3d/simulation/penetration_slop | 0.02
int | physics/jolt_physics_3d/simulation/position_steps | 2
float | physics/jolt_physics_3d/simulation/sleep_time_threshold | 0.5
float | physics/jolt_physics_3d/simulation/sleep_velocity_threshold | 0.03
float | physics/jolt_physics_3d/simulation/soft_body_point_radius | 0.01
float | physics/jolt_physics_3d/simulation/speculative_contact_distance | 0.02
bool | physics/jolt_physics_3d/simulation/use_enhanced_internal_edge_removal | true
int | physics/jolt_physics_3d/simulation/velocity_steps | 10
int | rendering/2d/batching/item_buffer_size | 16384
int | rendering/2d/batching/uniform_set_cache_size | 4096
int | rendering/2d/sdf/oversize | 1
int | rendering/2d/sdf/scale | 1
int | rendering/2d/shadow_atlas/size | 2048
bool | rendering/2d/snap/snap_2d_transforms_to_pixel | false
bool | rendering/2d/snap/snap_2d_vertices_to_pixel | false
int | rendering/anti_aliasing/quality/msaa_2d | 0
int | rendering/anti_aliasing/quality/msaa_3d | 0
int | rendering/anti_aliasing/quality/screen_space_aa | 0
float | rendering/anti_aliasing/quality/smaa_edge_detection_threshold | 0.05
bool | rendering/anti_aliasing/quality/use_debanding | false
bool | rendering/anti_aliasing/quality/use_taa | false
float | rendering/anti_aliasing/screen_space_roughness_limiter/amount | 0.25
bool | rendering/anti_aliasing/screen_space_roughness_limiter/enabled | true
float | rendering/anti_aliasing/screen_space_roughness_limiter/limit | 0.18
int | rendering/camera/depth_of_field/depth_of_field_bokeh_quality | 1
int | rendering/camera/depth_of_field/depth_of_field_bokeh_shape | 1
bool | rendering/camera/depth_of_field/depth_of_field_use_jitter | false
String | rendering/driver/depth_prepass/disable_for_vendors | "PowerVR,Mali,Adreno,Apple"
bool | rendering/driver/depth_prepass/enable | true
int | rendering/driver/threads/thread_model | 1
Color | rendering/environment/defaults/default_clear_color | Color(0.3, 0.3, 0.3, 1)
String | rendering/environment/defaults/default_environment | ""
bool | rendering/environment/fog/use_legacy_blending | false
int | rendering/environment/glow/upscale_mode | 1
int | rendering/environment/glow/upscale_mode.mobile | 0
bool | rendering/environment/screen_space_reflection/half_size | true
float | rendering/environment/ssao/adaptive_target | 0.5
int | rendering/environment/ssao/blur_passes | 2
float | rendering/environment/ssao/fadeout_from | 50.0
float | rendering/environment/ssao/fadeout_to | 300.0
bool | rendering/environment/ssao/half_size | true
int | rendering/environment/ssao/quality | 2
float | rendering/environment/ssil/adaptive_target | 0.5
int | rendering/environment/ssil/blur_passes | 4
float | rendering/environment/ssil/fadeout_from | 50.0
float | rendering/environment/ssil/fadeout_to | 300.0
bool | rendering/environment/ssil/half_size | true
int | rendering/environment/ssil/quality | 2
float | rendering/environment/subsurface_scattering/subsurface_scattering_depth_scale | 0.01
int | rendering/environment/subsurface_scattering/subsurface_scattering_quality | 1
float | rendering/environment/subsurface_scattering/subsurface_scattering_scale | 0.05
int | rendering/environment/volumetric_fog/use_filter | 1
int | rendering/environment/volumetric_fog/volume_depth | 64
int | rendering/environment/volumetric_fog/volume_size | 64
String | rendering/gl_compatibility/driver | "opengl3"
String | rendering/gl_compatibility/driver.android | "opengl3"
String | rendering/gl_compatibility/driver.ios | "opengl3"
String | rendering/gl_compatibility/driver.linuxbsd | "opengl3"
String | rendering/gl_compatibility/driver.macos | "opengl3"
String | rendering/gl_compatibility/driver.web | "opengl3"
String | rendering/gl_compatibility/driver.windows | "opengl3"
bool | rendering/gl_compatibility/fallback_to_angle | true
bool | rendering/gl_compatibility/fallback_to_gles | true
bool | rendering/gl_compatibility/fallback_to_native | true
Array | rendering/gl_compatibility/force_angle_on_devices |
int | rendering/gl_compatibility/item_buffer_size | 16384
bool | rendering/gl_compatibility/nvidia_disable_threaded_optimization | true
bool | rendering/global_illumination/gi/use_half_resolution | false
int | rendering/global_illumination/sdfgi/frames_to_converge | 5
int | rendering/global_illumination/sdfgi/frames_to_update_lights | 2
int | rendering/global_illumination/sdfgi/probe_ray_count | 1
int | rendering/global_illumination/voxel_gi/quality | 0
int | rendering/lightmapping/bake_performance/max_rays_per_pass | 4
int | rendering/lightmapping/bake_performance/max_rays_per_probe_pass | 64
int | rendering/lightmapping/bake_performance/max_transparency_rays | 8
int | rendering/lightmapping/bake_performance/region_size | 512
int | rendering/lightmapping/bake_quality/high_quality_probe_ray_count | 512
int | rendering/lightmapping/bake_quality/high_quality_ray_count | 512
int | rendering/lightmapping/bake_quality/low_quality_probe_ray_count | 64
int | rendering/lightmapping/bake_quality/low_quality_ray_count | 32
int | rendering/lightmapping/bake_quality/medium_quality_probe_ray_count | 256
int | rendering/lightmapping/bake_quality/medium_quality_ray_count | 128
int | rendering/lightmapping/bake_quality/ultra_quality_probe_ray_count | 2048
int | rendering/lightmapping/bake_quality/ultra_quality_ray_count | 2048
int | rendering/lightmapping/denoising/denoiser | 0
bool | rendering/lightmapping/lightmap_gi/use_bicubic_filter | true
float | rendering/lightmapping/primitive_meshes/texel_size | 0.2
float | rendering/lightmapping/probe_capture/update_speed | 15
bool | rendering/lights_and_shadows/directional_shadow/16_bits | true
int | rendering/lights_and_shadows/directional_shadow/size | 4096
int | rendering/lights_and_shadows/directional_shadow/size.mobile | 2048
int | rendering/lights_and_shadows/directional_shadow/soft_shadow_filter_quality | 2
int | rendering/lights_and_shadows/directional_shadow/soft_shadow_filter_quality.mobile | 0
bool | rendering/lights_and_shadows/positional_shadow/atlas_16_bits | true
int | rendering/lights_and_shadows/positional_shadow/atlas_quadrant_0_subdiv | 2
int | rendering/lights_and_shadows/positional_shadow/atlas_quadrant_1_subdiv | 2
int | rendering/lights_and_shadows/positional_shadow/atlas_quadrant_2_subdiv | 3
int | rendering/lights_and_shadows/positional_shadow/atlas_quadrant_3_subdiv | 4
int | rendering/lights_and_shadows/positional_shadow/atlas_size | 4096
int | rendering/lights_and_shadows/positional_shadow/atlas_size.mobile | 2048
int | rendering/lights_and_shadows/positional_shadow/soft_shadow_filter_quality | 2
int | rendering/lights_and_shadows/positional_shadow/soft_shadow_filter_quality.mobile | 0
bool | rendering/lights_and_shadows/tighter_shadow_caster_culling | true
bool | rendering/lights_and_shadows/use_physical_light_units | false
float | rendering/limits/cluster_builder/max_clustered_elements | 512
int | rendering/limits/global_shader_variables/buffer_size | 65536
int | rendering/limits/opengl/max_lights_per_object | 8
int | rendering/limits/opengl/max_renderable_elements | 65536
int | rendering/limits/opengl/max_renderable_lights | 32
int | rendering/limits/spatial_indexer/threaded_cull_minimum_instances | 1000
int | rendering/limits/spatial_indexer/update_iterations_per_frame | 10
float | rendering/limits/time/time_rollover_secs | 3600
float | rendering/mesh_lod/lod_change/threshold_pixels | 1.0
int | rendering/occlusion_culling/bvh_build_quality | 2
bool | rendering/occlusion_culling/jitter_projection | true
int | rendering/occlusion_culling/occlusion_rays_per_thread | 512
bool | rendering/occlusion_culling/use_occlusion_culling | false
int | rendering/reflections/reflection_atlas/reflection_count | 64
int | rendering/reflections/reflection_atlas/reflection_size | 256
int | rendering/reflections/reflection_atlas/reflection_size.mobile | 128
bool | rendering/reflections/sky_reflections/fast_filter_high_quality | false
int | rendering/reflections/sky_reflections/ggx_samples | 32
int | rendering/reflections/sky_reflections/ggx_samples.mobile | 16
int | rendering/reflections/sky_reflections/roughness_layers | 8
bool | rendering/reflections/sky_reflections/texture_array_reflections | true
bool | rendering/reflections/sky_reflections/texture_array_reflections.mobile | false
bool | rendering/reflections/specular_occlusion/enabled | true
String | rendering/renderer/rendering_method | "forward_plus"
String | rendering/renderer/rendering_method.mobile | "mobile"
String | rendering/renderer/rendering_method.web | "gl_compatibility"
int | rendering/rendering_device/d3d12/agility_sdk_version | 618
int | rendering/rendering_device/d3d12/max_resource_descriptors | 65536
int | rendering/rendering_device/d3d12/max_sampler_descriptors | 1024
String | rendering/rendering_device/driver | "vulkan"
String | rendering/rendering_device/driver.android | "vulkan"
String | rendering/rendering_device/driver.ios | "metal"
String | rendering/rendering_device/driver.linuxbsd | "vulkan"
String | rendering/rendering_device/driver.macos | "metal"
String | rendering/rendering_device/driver.visionos | "metal"
String | rendering/rendering_device/driver.windows | "vulkan"
bool | rendering/rendering_device/fallback_to_d3d12 | true
bool | rendering/rendering_device/fallback_to_opengl3 | true
bool | rendering/rendering_device/fallback_to_vulkan | true
bool | rendering/rendering_device/pipeline_cache/enable | true
float | rendering/rendering_device/pipeline_cache/save_chunk_size_mb | 3.0
int | rendering/rendering_device/staging_buffer/block_size_kb | 256
int | rendering/rendering_device/staging_buffer/max_size_mb | 128
int | rendering/rendering_device/staging_buffer/texture_download_region_size_px | 64
int | rendering/rendering_device/staging_buffer/texture_upload_region_size_px | 64
int | rendering/rendering_device/vsync/frame_queue_size | 2
int | rendering/rendering_device/vsync/swapchain_image_count | 3
int | rendering/rendering_device/vulkan/max_descriptors_per_pool | 64
float | rendering/scaling_3d/fsr_sharpness | 0.2
int | rendering/scaling_3d/mode | 0
int | rendering/scaling_3d/mode.ios |
int | rendering/scaling_3d/mode.macos |
float | rendering/scaling_3d/scale | 1.0
bool | rendering/shader_compiler/shader_cache/compress | true
bool | rendering/shader_compiler/shader_cache/enabled | true
bool | rendering/shader_compiler/shader_cache/strip_debug | false
bool | rendering/shader_compiler/shader_cache/strip_debug.release | true
bool | rendering/shader_compiler/shader_cache/use_zstd_compression | true
bool | rendering/shading/overrides/force_lambert_over_burley | false
bool | rendering/shading/overrides/force_lambert_over_burley.mobile | true
bool | rendering/shading/overrides/force_vertex_shading | false
int | rendering/textures/basis_universal/rdo_dict_size | 1024
bool | rendering/textures/basis_universal/zstd_supercompression | true
int | rendering/textures/basis_universal/zstd_supercompression_level | 6
int | rendering/textures/canvas_textures/default_texture_filter | 1
int | rendering/textures/canvas_textures/default_texture_repeat | 0
int | rendering/textures/decals/filter | 3
int | rendering/textures/default_filters/anisotropic_filtering_level | 2
float | rendering/textures/default_filters/texture_mipmap_bias | 0.0
bool | rendering/textures/default_filters/use_nearest_mipmap_filter | false
int | rendering/textures/light_projectors/filter | 3
bool | rendering/textures/lossless_compression/force_png | false
bool | rendering/textures/vram_compression/cache_gpu_compressor | true
bool | rendering/textures/vram_compression/compress_with_gpu | true
bool | rendering/textures/vram_compression/import_etc2_astc | false
bool | rendering/textures/vram_compression/import_s3tc_bptc | false
int | rendering/textures/webp_compression/compression_method | 2
float | rendering/textures/webp_compression/lossless_compression_factor | 25
bool | rendering/viewport/hdr_2d | false
bool | rendering/viewport/transparent_background | false
int | rendering/vrs/mode | 0
String | rendering/vrs/texture | ""
float | threading/worker_pool/low_priority_thread_ratio | 0.3
int | threading/worker_pool/max_threads | -1
bool | xr/openxr/binding_modifiers/analog_threshold | false
bool | xr/openxr/binding_modifiers/dpad_binding | false
String | xr/openxr/default_action_map | "res://openxr_action_map.tres"
bool | xr/openxr/enabled | false
int | xr/openxr/environment_blend_mode | "0"
int | xr/openxr/extensions/debug_message_types | "15"
int | xr/openxr/extensions/debug_utils | "0"
bool | xr/openxr/extensions/eye_gaze_interaction | false
bool | xr/openxr/extensions/frame_synthesis | false
bool | xr/openxr/extensions/hand_interaction_profile | false
bool | xr/openxr/extensions/hand_tracking | false
bool | xr/openxr/extensions/hand_tracking_controller_data_source | false
bool | xr/openxr/extensions/hand_tracking_unobstructed_data_source | false
bool | xr/openxr/extensions/render_model | false
int | xr/openxr/extensions/spatial_entity/april_tag_dict | "3"
int | xr/openxr/extensions/spatial_entity/aruco_dict | "15"
bool | xr/openxr/extensions/spatial_entity/enable_builtin_anchor_detection | false
bool | xr/openxr/extensions/spatial_entity/enable_builtin_marker_tracking | false
bool | xr/openxr/extensions/spatial_entity/enable_builtin_plane_detection | false
bool | xr/openxr/extensions/spatial_entity/enable_marker_tracking | false
bool | xr/openxr/extensions/spatial_entity/enable_persistent_anchors | false
bool | xr/openxr/extensions/spatial_entity/enable_plane_tracking | false
bool | xr/openxr/extensions/spatial_entity/enable_spatial_anchors | false
bool | xr/openxr/extensions/spatial_entity/enabled | false
bool | xr/openxr/extensions/user_presence | false
int | xr/openxr/form_factor | "0"
bool | xr/openxr/foveation_dynamic | false
bool | xr/openxr/foveation_eye_tracked | true
int | xr/openxr/foveation_level | "0"
bool | xr/openxr/foveation_with_subsampled_images | true
int | xr/openxr/reference_space | "1"
bool | xr/openxr/startup_alert | true
bool | xr/openxr/submit_depth_buffer | false
String | xr/openxr/target_api_version | ""
int | xr/openxr/view_configuration | "1"
bool | xr/shaders/enabled | false

## Methods

void | add_property_info(hint: Dictionary)
bool | check_changed_settings_in_group(setting_prefix: String) const
void | clear(name: String)
PackedStringArray | get_changed_settings() const
Array[Dictionary] | get_global_class_list()
int | get_order(name: String) const
Variant | get_setting(name: String, default_value: Variant = null) const
Variant | get_setting_with_override(name: StringName) const
Variant | get_setting_with_override_and_custom_features(name: StringName, features: PackedStringArray) const
String | globalize_path(path: String) const
bool | has_setting(name: String) const
bool | load_resource_pack(pack: String, replace_files: bool = true, offset: int = 0)
String | localize_path(path: String) const
Error | save()
Error | save_custom(file: String)
void | set_as_basic(name: String, basic: bool)
void | set_as_internal(name: String, internal: bool)
void | set_initial_value(name: String, value: Variant)
void | set_order(name: String, position: int)
void | set_restart_if_changed(name: String, restart: bool)
void | set_setting(name: String, value: Variant)

---

## Signals

settings_changed() 

Emitted when any setting is changed, up to once per process frame.

---

## Property Descriptions

String accessibility/general/accessibility_driver = "accesskit" 

Accessibility driver:

-accesskit (default): AccessKit driver.

-dummy: Dummy driver, screen reader support is disabled.

---

int accessibility/general/accessibility_support = 0 

Accessibility support mode:

- Auto (0): Accessibility support is enabled, but updates to the accessibility information are processed only if an assistive app (such as a screen reader or a Braille display) is active (default).
- Always Active (1): Accessibility support is enabled, and updates to the accessibility information are always processed, regardless of the status of assistive apps.
- Disabled (2): Accessibility support is fully disabled.

Note: Accessibility debugging tools, such as Accessibility Insights for Windows, Accessibility Inspector (macOS), or AT-SPI Browser (Linux/BSD), do not count as assistive apps. To test your project with these tools, use Always Active.

---

int accessibility/general/updates_per_second = 60 

The number of accessibility information updates per second.

---

bool animation/compatibility/default_parent_skeleton_in_mesh_instance_3d = false 

If true, MeshInstance3D.skeleton will point to the parent node (..) by default, which was the behavior before Godot 4.6. It's recommended to keep this setting disabled unless the old behavior is needed for compatibility.

Note: If you disable this option in an existing project, it's strongly recommended to use the Project > Tools > Upgrade Project Files... option to ensure existing scenes do not break.

---

bool animation/warnings/check_angle_interpolation_type_conflicting = true 

If true, AnimationMixer prints the warning of interpolation being forced to choose the shortest rotation path due to multiple angle interpolation types being mixed in the AnimationMixer cache.

---

bool animation/warnings/check_invalid_skeleton_modifier_node_paths = true 

If true, SkeletonModifier3D prints a warning if there's no matching object for the track path in the scene when assigning.

---

bool animation/warnings/check_invalid_track_paths = true 

If true, AnimationMixer prints the warning of no matching object of the track path in the scene.

---

Color application/boot_splash/bg_color = Color(0.14, 0.14, 0.14, 1) 

Background color for the boot splash.

---

String application/boot_splash/image = "" 

Path to an image used as the boot splash. If left empty, the default Godot Engine splash will be displayed instead.

Note: Only effective if application/boot_splash/show_image is true.

Note: The only supported format is PNG. Using another image format will result in an error.

Note: The image will also show when opening the project in the editor. If you want to display the default splash image in the editor, add an empty override for editor_hint feature.

---

int application/boot_splash/minimum_display_time = 0 

Minimum boot splash display time (in milliseconds). It is not recommended to set too high values for this setting.

---

bool application/boot_splash/show_image = true 

If true, displays the image specified in application/boot_splash/image when the engine starts. If false, only displays the plain color specified in application/boot_splash/bg_color.

---

int application/boot_splash/stretch_mode = 1 

Specifies how the splash image will be stretched. For the original size without stretching, set to disabled. See SplashStretchMode constants for more information.

---

bool application/boot_splash/use_filter = true 

If true, applies linear filtering when scaling the image (recommended for high-resolution artwork). If false, uses nearest-neighbor interpolation (recommended for pixel art).

---

bool application/config/auto_accept_quit = true 

If true, the application automatically accepts quitting requests.

---

String application/config/custom_user_dir_name = "" 

This user directory is used for storing persistent data (user:// filesystem). If a custom directory name is defined, this name will be appended to the system-specific user data directory (same parent folder as the Godot configuration folder documented in OS.get_user_data_dir()).

The application/config/use_custom_user_dir setting must be enabled for this to take effect.

Note: If application/config/custom_user_dir_name contains trailing periods, they will be stripped as folder names ending with a period are not allowed on Windows.

---

String application/config/description = "" 

The project's description, displayed as a tooltip in the Project Manager when hovering the project.

---

bool application/config/disable_project_settings_override = false 

If true, disables loading of project settings overrides (file defined in application/config/project_settings_override and res://override.cfg) and related CLI arguments.

---

String application/config/icon = "" 

Icon used for the project, set when project loads. Exporters will also use this icon as a fallback if necessary.

---

String application/config/macos_native_icon = "" 

Icon set in .icns format used on macOS to set the game's icon. This is done automatically on start by calling DisplayServer.set_native_icon().

---

String application/config/name = "" 

The project's name. It is used both by the Project Manager and by exporters. The project name can be translated by translating its value in localization files. The window title will be set to match the project name automatically on startup.

Note: Changing this value will also change the user data folder's path if application/config/use_custom_user_dir is false. After renaming the project, you will no longer be able to access existing data in user:// unless you rename the old folder to match the new project name. See Data paths in the documentation for more information.

---

Dictionary application/config/name_localized = {} 

Translations of the project's name. This setting is used by OS tools to translate application name on Android, iOS and macOS.

Note: When left empty, the application name is translated using the project translations.

---

String application/config/project_settings_override = "" 

Specifies a file to override project settings. For example: user://custom_settings.cfg. See "Overriding" in the ProjectSettings class description at the top for more information.

Note: Regardless of this setting's value, res://override.cfg will still be read to override the project settings.

---

bool application/config/quit_on_go_back = true 

If true, the application quits automatically when navigating back (e.g. using the system "Back" button on Android).

---

bool application/config/use_custom_user_dir = false 

If true, the project will save user data to its own user directory. If application/config/custom_user_dir_name is empty, / directory will be used. If false, the project will save user data to /Godot/app_userdata/.

See also File paths in Godot projects. This setting is only effective on desktop platforms.

---

bool application/config/use_hidden_project_data_directory = true 

If true, the project will use a hidden directory (.godot) for storing project-specific data (metadata, shader cache, etc.).

If false, a non-hidden directory (godot) will be used instead.

Note: Restart the application after changing this setting.

Note: Changing this value can help on platforms or with third-party tools where hidden directory patterns are disallowed. Only modify this setting if you know that your environment requires it, as changing the default can impact compatibility with some external tools or plugins which expect the default .godot folder.

---

String application/config/version = "" 

The project's human-readable version identifier. This is used by exporters if the version identifier isn't overridden there. If application/config/version is an empty string and the version identifier isn't overridden in an exporter, the exporter will use 1.0.0 as a version identifier.

---

String application/config/windows_native_icon = "" 

Icon set in .ico format used on Windows to set the game's icon. This is done automatically on start by calling DisplayServer.set_native_icon().

---

bool application/run/delta_smoothing = true 

Time samples for frame deltas are subject to random variation introduced by the platform, even when frames are displayed at regular intervals thanks to V-Sync. This can lead to jitter. Delta smoothing can often give a better result by filtering the input deltas to correct for minor fluctuations from the refresh rate.

Note: Delta smoothing is only attempted when display/window/vsync/vsync_mode is set to enabled, as it does not work well without V-Sync.

It may take several seconds at a stable frame rate before the smoothing is initially activated. It will only be active on machines where performance is adequate to render frames at the refresh rate.

---

bool application/run/disable_stderr = false 

If true, disables printing to standard error. If true, this also hides error and warning messages printed by @GlobalScope.push_error() and @GlobalScope.push_warning(). See also application/run/disable_stdout.

Changes to this setting will only be applied upon restarting the application. To control this at runtime, use Engine.print_error_messages.

---

bool application/run/disable_stdout = false 

If true, disables printing to standard output. This is equivalent to starting the editor or project with the --quiet command line argument. See also application/run/disable_stderr.

Changes to this setting will only be applied upon restarting the application. To control this at runtime, use Engine.print_to_stdout.

---

bool application/run/enable_alt_space_menu = false 

If true, allows the Alt + Space keys to display the window menu. This menu allows the user to perform various window management operations such as moving, resizing, or minimizing the window.

Note: When the menu is displayed, project execution will pause until the menu is fully closed due to Windows behavior. Consider this when enabling this setting in a networked multiplayer game. The menu is only considered fully closed when an option is selected, when the user clicks outside, or when Escape is pressed after bringing up the window menu and another key is pressed afterwards.

Note: This setting is implemented only on Windows.

---

bool application/run/flush_stdout_on_print = false 

If true, flushes the standard output stream every time a line is printed. This affects both terminal logging and file logging.

When running a project, this setting must be enabled if you want logs to be collected by service managers such as systemd/journalctl. This setting is disabled by default on release builds, since flushing on every printed line will negatively affect performance if lots of lines are printed in a rapid succession. Also, if this setting is enabled, logged files will still be written successfully if the application crashes or is otherwise killed by the user (without being closed "normally").

Note: Regardless of this setting, the standard error stream (stderr) is always flushed when a line is printed to it.

Changes to this setting will only be applied upon restarting the application.

---

bool application/run/flush_stdout_on_print.debug = true 

Debug build override for application/run/flush_stdout_on_print, as performance is less important during debugging.

Changes to this setting will only be applied upon restarting the application.

---

int application/run/frame_delay_msec = 0 

Forces a constant delay between frames in the main loop (in milliseconds). In most situations, application/run/max_fps should be preferred as an FPS limiter as it's more precise.

This setting can be overridden using the --frame-delay  command line argument.

---

bool application/run/load_shell_environment = false 

If true, loads the default shell and copies environment variables set by the shell startup scripts to the app environment.

Note: This setting is implemented on macOS for non-sandboxed applications only.

---

bool application/run/low_processor_mode = false 

If true, enables low-processor usage mode. When enabled, the engine takes longer to redraw, but only redraws the screen if necessary. This may lower power consumption, and is intended for editors or mobile applications. For most games, because the screen needs to be redrawn every frame, it is recommended to keep this setting disabled.

---

int application/run/low_processor_mode_sleep_usec = 6900 

Amount of sleeping between frames when the low-processor usage mode is enabled (in microseconds). Higher values will result in lower CPU usage.

---

String application/run/main_loop_type = "SceneTree" 

The name of the type implementing the engine's main loop.

---

String application/run/main_scene = "" 

Path to the main scene file that will be loaded when the project runs.

---

int application/run/max_fps = 0 

Maximum number of frames per second allowed. A value of 0 means "no limit". The actual number of frames per second may still be below this value if the CPU or GPU cannot keep up with the project logic and rendering.

Limiting the FPS can be useful to reduce system power consumption, which reduces heat and noise emissions (and improves battery life on mobile devices).

If display/window/vsync/vsync_mode is set to Enabled or Adaptive, it takes precedence and the forced FPS number cannot exceed the monitor's refresh rate. See also DisplayServer.screen_get_refresh_rate().

If display/window/vsync/vsync_mode is Enabled, on monitors with variable refresh rate enabled (G-Sync/FreeSync), using an FPS limit slightly lower than the monitor's refresh rate will reduce input lag while avoiding tearing [https://blurbusters.com/howto-low-lag-vsync-on/]. At higher refresh rates, the difference between the FPS limit and the monitor refresh rate should be increased to ensure frames to account for timing inaccuracies. The optimal formula for the FPS limit value in this scenario is r - (r * r) / 3600.0, where r is the monitor's refresh rate.

If display/window/vsync/vsync_mode is Disabled, limiting the FPS to a high value that can be consistently reached on the system can reduce input lag compared to an uncapped framerate. Since this works by ensuring the GPU load is lower than 100%, this latency reduction is only effective in GPU-bottlenecked scenarios, not CPU-bottlenecked scenarios.

See also physics/common/physics_ticks_per_second.

This setting can be overridden using the --max-fps  command line argument (including with a value of 0 for unlimited framerate).

Note: This property is only read when the project starts. To change the rendering FPS cap at runtime, set Engine.max_fps instead.

---

bool application/run/print_header = true 

If true, the engine header is printed in the console on startup. This header describes the current version of the engine, as well as the renderer being used. This behavior can also be disabled on the command line with the --no-header option.

---

float audio/buses/channel_disable_threshold_db = -60.0 

Audio buses will disable automatically when sound goes below a given dB threshold for a given time. This saves CPU as effects assigned to that bus will no longer do any processing.

---

float audio/buses/channel_disable_time = 2.0 

Audio buses will disable automatically when sound goes below a given dB threshold for a given time. This saves CPU as effects assigned to that bus will no longer do any processing.

---

String audio/buses/default_bus_layout = "res://default_bus_layout.tres" 

Default AudioBusLayout resource file to use in the project, unless overridden by the scene.

---

String audio/driver/driver 

Specifies the audio driver to use. This setting is platform-dependent as each platform supports different audio drivers. If left empty, the default audio driver will be used.

The Dummy audio driver disables all audio playback and recording, which is useful for non-game applications as it reduces CPU usage. It also prevents the engine from appearing as an application playing audio in the OS' audio mixer.

To query the value that is being used at run-time (which may be overridden by command-line arguments or headless mode), use AudioServer.get_driver_name().

Note: The driver in use can be overridden at runtime via the --audio-driver command line argument.

---

bool audio/driver/enable_input = false 

If true, microphone input will be allowed. This requires appropriate permissions to be set when exporting to Android or iOS.

Note: If the operating system blocks access to audio input devices (due to the user's privacy settings), audio capture will only return silence. On Windows, make sure that apps are allowed to access the microphone in the OS' privacy settings.

---

int audio/driver/mix_rate = 44100 

Target mixing rate used for audio (in Hz). In general, it's better to not touch this and leave it to the host operating system.

Note: On iOS and macOS, mixing rate is determined by audio driver, this value is ignored.

Note: Input and output mixing rates might be different. Use AudioServer.get_mix_rate() and AudioServer.get_input_mix_rate() to get actual values.

---

int audio/driver/mix_rate.web = 0 

Safer override for audio/driver/mix_rate in the Web platform. Here 0 means "let the browser choose" (since some browsers do not like forcing the mix rate).

---

int audio/driver/output_latency = 15 

Specifies the preferred output latency in milliseconds for audio. Lower values will result in lower audio latency at the cost of increased CPU usage. Low values may result in audible crackling on slower hardware.

Audio output latency may be constrained by the host operating system and audio hardware drivers. If the host can not provide the specified audio output latency then Godot will attempt to use the nearest latency allowed by the host. As such you should always use AudioServer.get_output_latency() to determine the actual audio output latency.

Audio output latency can be overridden using the --audio-output-latency  command line argument.

Note: This setting is ignored on Android.

---

int audio/driver/output_latency.web = 50 

Safer override for audio/driver/output_latency in the Web platform, to avoid audio issues especially on mobile devices.

---

float audio/general/2d_panning_strength = 0.5 

The base strength of the panning effect for all AudioStreamPlayer2D nodes. The panning strength can be further scaled on each Node using AudioStreamPlayer2D.panning_strength. A value of 0.0 disables stereo panning entirely, leaving only volume attenuation in place. A value of 1.0 completely mutes one of the channels if the sound is located exactly to the left (or right) of the listener.

The default value of 0.5 is tuned for headphones. When using speakers, you may find lower values to sound better as speakers have a lower stereo separation compared to headphones.

---

float audio/general/3d_panning_strength = 0.5 

The base strength of the panning effect for all AudioStreamPlayer3D nodes. The panning strength can be further scaled on each Node using AudioStreamPlayer3D.panning_strength. A value of 0.0 disables stereo panning entirely, leaving only volume attenuation in place. A value of 1.0 completely mutes one of the channels if the sound is located exactly to the left (or right) of the listener.

The default value of 0.5 is tuned for headphones which means that the opposite side channel goes no lower than 50% of the volume of the nearside channel. You may find that you can set this value higher for speakers to have the same effect since both ears can hear from each speaker.

---

int audio/general/default_playback_type = 0 

Experimental: This property may be changed or removed in future versions.

Specifies the default playback type of the platform.

The default value is set to Stream, as most platforms have no issues mixing streams.

---

int audio/general/default_playback_type.web = 1 

Experimental: This property may be changed or removed in future versions.

Specifies the default playback type of the Web platform.

The default value is set to Sample as the Web platform is not suited to mix audio streams outside of the Web Audio API, especially when exporting a single-threaded game. Sample allows for lower latency on the web platform at the cost of flexibility (AudioEffects are not supported).

Warning: Forcing Stream on the Web platform may cause high audio latency and crackling, especially when exporting a multi-threaded game.

---

bool audio/general/ios/mix_with_others = false 

Sets the mixWithOthers [https://developer.apple.com/documentation/avfaudio/avaudiosession/categoryoptions/1616611-mixwithothers] option for the AVAudioSession on iOS. This will override the mix behavior, if the category is set to Play and Record, Playback, or Multi Route.

Ambient always has this set per default.

---

int audio/general/ios/session_category = 0 

Sets the AVAudioSessionCategory [https://developer.apple.com/documentation/avfaudio/avaudiosessioncategory] on iOS. Use the Playback category to get sound output, even if the phone is in silent mode.

---

bool audio/general/text_to_speech = false 

If true, text-to-speech support is enabled on startup, otherwise it is enabled the first time any TTS method is used. See also DisplayServer.tts_get_voices() and DisplayServer.tts_speak().

Note: Enabling TTS can cause additional idle CPU usage and interfere with the sleep mode, so consider disabling it if TTS is not used.

---

int audio/video/video_delay_compensation_ms = 0 

Setting to hardcode audio delay when playing video. Best to leave this unchanged unless you know what you are doing.

---

bool collada/use_ambient = false 

If true, ambient lights will be imported from COLLADA models as DirectionalLight3D. If false, ambient lights will be ignored.

---

int compression/formats/gzip/compression_level = -1 

The default compression level for gzip. Affects compressed scenes and resources. Higher levels result in smaller files at the cost of compression speed. Decompression speed is mostly unaffected by the compression level. -1 uses the default gzip compression level, which is identical to 6 but could change in the future due to underlying zlib updates.

---

int compression/formats/zlib/compression_level = -1 

The default compression level for Zlib. Affects compressed scenes and resources. Higher levels result in smaller files at the cost of compression speed. Decompression speed is mostly unaffected by the compression level. -1 uses the default gzip compression level, which is identical to 6 but could change in the future due to underlying zlib updates.

---

int compression/formats/zstd/compression_level = 3 

The default compression level for Zstandard. Affects compressed scenes and resources. Higher levels result in smaller files at the cost of compression speed. Decompression speed is mostly unaffected by the compression level.

---

bool compression/formats/zstd/long_distance_matching = false 

Enables long-distance matching [https://github.com/facebook/zstd/releases/tag/v1.3.2] in Zstandard.

---

int compression/formats/zstd/window_log_size = 27 

Largest size limit (in power of 2) allowed when compressing using long-distance matching with Zstandard. Higher values can result in better compression, but will require more memory when compressing and decompressing.

---

Color debug/canvas_items/debug_redraw_color = Color(1, 0.2, 0.2, 0.5) 

If canvas item redraw debugging is active, this color will be flashed on canvas items when they redraw.

---

float debug/canvas_items/debug_redraw_time = 1.0 

If canvas item redraw debugging is active, this will be the time the flash will last each time they redraw.

---

bool debug/file_logging/enable_file_logging = false 

If true, logs all output and error messages to files. See also debug/file_logging/log_path, debug/file_logging/max_log_files, and application/run/flush_stdout_on_print.

---

bool debug/file_logging/enable_file_logging.pc = true 

Desktop override for debug/file_logging/enable_file_logging, as log files are not readily accessible on mobile/Web platforms.

---

String debug/file_logging/log_path = "user://logs/godot.log" 

Path at which to store log files for the project. Using a path under user:// is recommended.

This can be specified manually on the command line using the --log-file  command line argument. If this command line argument is specified, log rotation is automatically disabled (see debug/file_logging/max_log_files).

---

int debug/file_logging/max_log_files = 5 

Specifies the maximum number of log files allowed (used for rotation). Set to 1 to disable log file rotation.

If the --log-file  command line argument is used, log rotation is always disabled.

---

int debug/gdscript/warnings/assert_always_false = 1 

When set to Warn or Error, produces a warning or an error respectively when an assert call always evaluates to false.

---

int debug/gdscript/warnings/assert_always_true = 1 

When set to Warn or Error, produces a warning or an error respectively when an assert call always evaluates to true.

---

int debug/gdscript/warnings/confusable_capture_reassignment = 1 

When set to Warn or Error, produces a warning or an error respectively when a local variable captured by a lambda is reassigned, since this does not modify the outer local variable.

---

int debug/gdscript/warnings/confusable_identifier = 1 

When set to Warn or Error, produces a warning or an error respectively when an identifier contains characters that can be confused with something else, like when mixing different alphabets.

---

int debug/gdscript/warnings/confusable_local_declaration = 1 

When set to Warn or Error, produces a warning or an error respectively when an identifier declared in the nested block has the same name as an identifier declared below in the parent block.

---

int debug/gdscript/warnings/confusable_local_usage = 1 

When set to Warn or Error, produces a warning or an error respectively when an identifier that will be shadowed below in the block is used.

---

int debug/gdscript/warnings/confusable_temporary_modification = 1 

When set to Warn or Error, produces a warning or an error respectively when a built-in property of type Packed*Array is modified using a complex assignment chain or a non-const method call. In this case, you are only modifying a temporary value, and the property's value remains unchanged.

---

int debug/gdscript/warnings/deprecated_keyword = 1 

When set to Warn or Error, produces a warning or an error respectively when deprecated keywords are used.

Note: There are currently no deprecated keywords, so this warning is never produced.

---

Dictionary debug/gdscript/warnings/directory_rules = { "res://addons": 0 } 

The rules for including or excluding scripts when generating warnings, as a dictionary. Each rule is an entry consisting of a directory path (key) and a decision (value). When trying to generate a warning, the GDScript parser chooses the most specific rule, i.e. the most nested directory containing the script. If the decision is Exclude, warnings are not generated for this script. If the decision is Include or the script doesn't satisfy any of the rules, the warning configuration specified in the Project Settings is applied.

It is recommended to include your own addons/libraries, either project-specific or actively being developed at the moment. Third-party or project-agnostic addons/libraries should be excluded, as they may be incompatible with the project's warning configuration.

Note: It is not recommended to remove or change the rule for "res://addons" as the project's warning configuration may break third-party addons. Instead, consider including individual addons, if necessary.

Note: The editor does not check whether the specified paths are existing directories. It also does not automatically update these paths when directories are moved.

---

int debug/gdscript/warnings/empty_file = 1 

When set to Warn or Error, produces a warning or an error respectively when an empty file is parsed.

---

bool debug/gdscript/warnings/enable = true 

If true, enables specific GDScript warnings (see debug/gdscript/warnings/* settings). If false, disables all GDScript warnings.

---

int debug/gdscript/warnings/enum_variable_without_default = 1 

When set to Warn or Error, produces a warning or an error respectively when a variable has an enum type but no explicit default value, but only if the enum does not contain 0 as a valid value.

---

int debug/gdscript/warnings/get_node_default_without_onready = 2 

When set to Warn or Error, produces a warning or an error respectively when Node.get_node() (or the shorthand $) is used as default value of a class variable without the @onready annotation.

---

int debug/gdscript/warnings/incompatible_ternary = 1 

When set to Warn or Error, produces a warning or an error respectively when a ternary operator may emit values with incompatible types.

---

int debug/gdscript/warnings/inference_on_variant = 2 

When set to Warn or Error, produces a warning or an error respectively when a static inferred type uses a Variant as initial value, which makes the static type to also be Variant.

---

int debug/gdscript/warnings/inferred_declaration = 0 

When set to Warn or Error, produces a warning or an error respectively when a variable, constant, or parameter has an implicitly inferred static type. In GDScript, type inference is performed by declaring a variable with := instead of = and leaving out the type specifier. For example, var x := 1 will infer the int type, while var x: int = 1 explicitly declares the variable as int.

Note: This warning is recommended in addition to debug/gdscript/warnings/untyped_declaration if you want to always specify the type explicitly. Having INFERRED_DECLARATION warning level higher than UNTYPED_DECLARATION warning level makes little sense and is not recommended.

---

int debug/gdscript/warnings/int_as_enum_without_cast = 1 

When set to Warn or Error, produces a warning or an error respectively when trying to use an integer as an enum without an explicit cast.

---

int debug/gdscript/warnings/int_as_enum_without_match = 1 

When set to Warn or Error, produces a warning or an error respectively when trying to use an integer as an enum when there is no matching enum member for that numeric value.

---

int debug/gdscript/warnings/integer_division = 1 

When set to Warn or Error, produces a warning or an error respectively when dividing an integer by another integer (the decimal part will be discarded).

---

int debug/gdscript/warnings/missing_await = 0 

When set to Warn or Error, produces a warning or an error respectively when calling a coroutine without await.

---

int debug/gdscript/warnings/missing_tool = 1 

When set to Warn or Error, produces a warning or an error respectively when the base class script has the @tool annotation, but the current class script does not have it.

---

int debug/gdscript/warnings/narrowing_conversion = 1 

When set to Warn or Error, produces a warning or an error respectively when passing a floating-point value to a function that expects an integer (it will be converted and lose precision).

---

int debug/gdscript/warnings/native_method_override = 2 

When set to Warn or Error, produces a warning or an error respectively when a method in the script overrides a native method, because it may not behave as expected.

---

int debug/gdscript/warnings/onready_with_export = 2 

When set to Warn or Error, produces a warning or an error respectively when the @onready annotation is used together with the @export annotation, since it may not behave as expected.

---

int debug/gdscript/warnings/redundant_await = 1 

When set to Warn or Error, produces a warning or an error respectively when a function that is not a coroutine is called with await.

---

int debug/gdscript/warnings/redundant_static_unload = 1 

When set to Warn or Error, produces a warning or an error respectively when the @static_unload annotation is used in a script without any static variables.

---

bool debug/gdscript/warnings/renamed_in_godot_4_hint = true 

When enabled, using a property, enum, or function that was renamed since Godot 3 will produce a hint if an error occurs.

---

int debug/gdscript/warnings/return_value_discarded = 0 

When set to Warn or Error, produces a warning or an error respectively when calling a function without using its return value (by assigning it to a variable or using it as a function argument). These return values are sometimes used to indicate possible errors using the Error enum.

---

int debug/gdscript/warnings/shadowed_global_identifier = 1 

When set to Warn or Error, produces a warning or an error respectively when defining a local or member variable, signal, or enum that would have the same name as a built-in function or global class name, thus shadowing it.

---

int debug/gdscript/warnings/shadowed_variable = 1 

When set to Warn or Error, produces a warning or an error respectively when a local variable or local constant shadows a member declared in the current class.

---

int debug/gdscript/warnings/shadowed_variable_base_class = 1 

When set to Warn or Error, produces a warning or an error respectively when a local variable or local constant shadows a member declared in a base class.

---

int debug/gdscript/warnings/standalone_expression = 1 

When set to Warn or Error, produces a warning or an error respectively when calling an expression that may have no effect on the surrounding code, such as writing 2 + 2 as a statement.

---

int debug/gdscript/warnings/standalone_ternary = 1 

When set to Warn or Error, produces a warning or an error respectively when calling a ternary expression that may have no effect on the surrounding code, such as writing 42 if active else 0 as a statement.

---

int debug/gdscript/warnings/static_called_on_instance = 1 

When set to Warn or Error, produces a warning or an error respectively when calling a static method from an instance of a class instead of from the class directly.

---

int debug/gdscript/warnings/unassigned_variable = 1 

When set to Warn or Error, produces a warning or an error respectively when using a variable that wasn't previously assigned.

---

int debug/gdscript/warnings/unassigned_variable_op_assign = 1 

When set to Warn or Error, produces a warning or an error respectively when assigning a variable using an assignment operator like += if the variable wasn't previously assigned.

---

int debug/gdscript/warnings/unreachable_code = 1 

When set to Warn or Error, produces a warning or an error respectively when unreachable code is detected (such as after a return statement that will always be executed).

---

int debug/gdscript/warnings/unreachable_pattern = 1 

When set to Warn or Error, produces a warning or an error respectively when an unreachable match pattern is detected.

---

int debug/gdscript/warnings/unsafe_call_argument = 0 

When set to Warn or Error, produces a warning or an error respectively when using an expression whose type may not be compatible with the function parameter expected.

---

int debug/gdscript/warnings/unsafe_cast = 0 

When set to Warn or Error, produces a warning or an error respectively when a Variant value is cast to a non-Variant.

---

int debug/gdscript/warnings/unsafe_method_access = 0 

When set to Warn or Error, produces a warning or an error respectively when calling a method whose presence is not guaranteed at compile-time in the class.

---

int debug/gdscript/warnings/unsafe_property_access = 0 

When set to Warn or Error, produces a warning or an error respectively when accessing a property whose presence is not guaranteed at compile-time in the class.

---

int debug/gdscript/warnings/unsafe_void_return = 1 

When set to Warn or Error, produces a warning or an error respectively when returning a call from a void function when such call cannot be guaranteed to be also void.

---

int debug/gdscript/warnings/untyped_declaration = 0 

When set to Warn or Error, produces a warning or an error respectively when a variable or parameter has no static type, or if a function has no static return type.

Note: This warning is recommended together with EditorSettings.text_editor/completion/add_type_hints to help achieve type safety.

---

int debug/gdscript/warnings/unused_local_constant = 1 

When set to Warn or Error, produces a warning or an error respectively when a local constant is never used.

---

int debug/gdscript/warnings/unused_parameter = 1 

When set to Warn or Error, produces a warning or an error respectively when a function parameter is never used.

---

int debug/gdscript/warnings/unused_private_class_variable = 1 

When set to Warn or Error, produces a warning or an error respectively when a private member variable is never used.

---

int debug/gdscript/warnings/unused_signal = 1 

When set to Warn or Error, produces a warning or an error respectively when a signal is declared but never explicitly used in the class.

---

int debug/gdscript/warnings/unused_variable = 1 

When set to Warn or Error, produces a warning or an error respectively when a local variable is unused.

---

String debug/settings/crash_handler/message = "Please include this when reporting the bug to the project developer." 

Message to be displayed before the backtrace when the engine crashes. By default, this message is only used in exported projects due to the editor-only override applied to this setting.

---

String debug/settings/crash_handler/message.editor = "Please include this when reporting the bug on: https://github.com/godotengine/godot/issues" 

Editor-only override for debug/settings/crash_handler/message. Does not affect exported projects in debug or release mode.

---

bool debug/settings/gdscript/always_track_call_stacks = false 

Whether GDScript call stacks will be tracked in release builds, thus allowing Engine.capture_script_backtraces() to function.

Note: This setting has no effect on editor builds or debug builds, where GDScript call stacks are tracked regardless.

---

bool debug/settings/gdscript/always_track_local_variables = false 

Whether GDScript local variables will be tracked in all builds, including export builds, thus allowing Engine.capture_script_backtraces() to capture them when enabling its include_variables parameter.

Enabling this comes at the cost of roughly 50 bytes of memory per local variable, for every compiled class in the entire project, so can be several MiB in larger projects.

Note: This setting has no effect when running the game from the editor, where GDScript local variables are tracked regardless.

---

int debug/settings/gdscript/max_call_stack = 1024 

Maximum call stack allowed for debugging GDScript.

---

bool debug/settings/physics_interpolation/enable_warnings = true 

If true, enables warnings which can help pinpoint where nodes are being incorrectly updated, which will result in incorrect interpolation and visual glitches.

When a node is being interpolated, it is essential that the transform is set during Node._physics_process() (during a physics tick) rather than Node._process() (during a frame).

---

int debug/settings/profiler/max_functions = 16384 

Maximum number of functions per frame allowed when profiling.

---

int debug/settings/profiler/max_timestamp_query_elements = 256 

Maximum number of timestamp query elements allowed per frame for visual profiling.

---

bool debug/settings/stdout/print_fps = false 

Print frames per second to standard output every second.

---

bool debug/settings/stdout/print_gpu_profile = false 

Print GPU profile information to standard output every second. This includes how long each frame takes the GPU to render on average, broken down into different steps of the render pipeline, such as CanvasItems, shadows, glow, etc.

---

bool debug/settings/stdout/verbose_stdout = false 

Print more information to standard output when running. It displays information such as memory leaks, which scenes and resources are being loaded, etc. This can also be enabled using the --verbose or -v command line argument, even on an exported project. See also OS.is_stdout_verbose() and @GlobalScope.print_verbose().

---

bool debug/shader_language/warnings/device_limit_exceeded = true 

When set to true, produces a warning when the shader exceeds certain device limits. Currently, the only device limit checked is the limit on uniform buffer size. More device limits will be added in the future.

---

bool debug/shader_language/warnings/enable = true 

If true, enables specific shader warnings (see debug/shader_language/warnings/* settings). If false, disables all shader warnings.

---

bool debug/shader_language/warnings/float_comparison = true 

When set to true, produces a warning when two floating-point numbers are compared directly with the == operator or the != operator.

---

bool debug/shader_language/warnings/formatting_error = true 

When set to true, produces a warning upon encountering certain formatting errors. Currently this only checks for empty statements. More formatting errors may be added over time.

---

bool debug/shader_language/warnings/magic_position_write = true 

When set to true, produces a warning when the shader contains POSITION = vec4(vertex, as this was very common code written in Godot 4.2 and earlier that was paired with a QuadMesh to produce a full screen post processes pass. With the switch to reversed z in 4.3, this trick no longer works, as it implicitly relied on the VERTEX.z being 0.

---

bool debug/shader_language/warnings/treat_warnings_as_errors = false 

When set to true, warnings are treated as errors.

---

bool debug/shader_language/warnings/unused_constant = true 

When set to true, produces a warning when a constant is never used.

---

bool debug/shader_language/warnings/unused_function = true 

When set to true, produces a warning when a function is never used.

---

bool debug/shader_language/warnings/unused_local_variable = true 

When set to true, produces a warning when a local variable is never used.

---

bool debug/shader_language/warnings/unused_struct = true 

When set to true, produces a warning when a struct is never used.

---

bool debug/shader_language/warnings/unused_uniform = true 

When set to true, produces a warning when a uniform is never used.

---

bool debug/shader_language/warnings/unused_varying = true 

When set to true, produces a warning when a varying is never used.

---

Color debug/shapes/avoidance/2d/agents_radius_color = Color(1, 1, 0, 0.25) 

Color of the avoidance agents radius, visible when "Visible Avoidance" is enabled in the Debug menu.

---

bool debug/shapes/avoidance/2d/enable_agents_radius = true 

If enabled, displays avoidance agents radius when "Visible Avoidance" is enabled in the Debug menu.

---

bool debug/shapes/avoidance/2d/enable_obstacles_radius = true 

If enabled, displays avoidance obstacles radius when "Visible Avoidance" is enabled in the Debug menu.

---

bool debug/shapes/avoidance/2d/enable_obstacles_static = true 

If enabled, displays static avoidance obstacles when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/2d/obstacles_radius_color = Color(1, 0.5, 0, 0.25) 

Color of the avoidance obstacles radius, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/2d/obstacles_static_edge_pushin_color = Color(1, 0, 0, 1) 

Color of the static avoidance obstacles edges when their vertices are winded in order to push agents in, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/2d/obstacles_static_edge_pushout_color = Color(1, 1, 0, 1) 

Color of the static avoidance obstacles edges when their vertices are winded in order to push agents out, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/2d/obstacles_static_face_pushin_color = Color(1, 0, 0, 0) 

Color of the static avoidance obstacles faces when their vertices are winded in order to push agents in, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/2d/obstacles_static_face_pushout_color = Color(1, 1, 0, 0.5) 

Color of the static avoidance obstacles faces when their vertices are winded in order to push agents out, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/3d/agents_radius_color = Color(1, 1, 0, 0.25) 

Color of the avoidance agents radius, visible when "Visible Avoidance" is enabled in the Debug menu.

---

bool debug/shapes/avoidance/3d/enable_agents_radius = true 

If enabled, displays avoidance agents radius when "Visible Avoidance" is enabled in the Debug menu.

---

bool debug/shapes/avoidance/3d/enable_obstacles_radius = true 

If enabled, displays avoidance obstacles radius when "Visible Avoidance" is enabled in the Debug menu.

---

bool debug/shapes/avoidance/3d/enable_obstacles_static = true 

If enabled, displays static avoidance obstacles when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/3d/obstacles_radius_color = Color(1, 0.5, 0, 0.25) 

Color of the avoidance obstacles radius, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/3d/obstacles_static_edge_pushin_color = Color(1, 0, 0, 1) 

Color of the static avoidance obstacles edges when their vertices are winded in order to push agents in, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/3d/obstacles_static_edge_pushout_color = Color(1, 1, 0, 1) 

Color of the static avoidance obstacles edges when their vertices are winded in order to push agents out, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/3d/obstacles_static_face_pushin_color = Color(1, 0, 0, 0) 

Color of the static avoidance obstacles faces when their vertices are winded in order to push agents in, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/avoidance/3d/obstacles_static_face_pushout_color = Color(1, 1, 0, 0.5) 

Color of the static avoidance obstacles faces when their vertices are winded in order to push agents out, visible when "Visible Avoidance" is enabled in the Debug menu.

---

Color debug/shapes/collision/contact_color = Color(1, 0.2, 0.1, 0.8) 

Color of the contact points between collision shapes, visible when "Visible Collision Shapes" is enabled in the Debug menu.

---

bool debug/shapes/collision/draw_2d_outlines = true 

Sets whether 2D physics will display collision outlines in game when "Visible Collision Shapes" is enabled in the Debug menu.

---

int debug/shapes/collision/max_contacts_displayed = 10000 

Maximum number of contact points between collision shapes to display when "Visible Collision Shapes" is enabled in the Debug menu.

---

Color debug/shapes/collision/shape_color = Color(0, 0.6, 0.7, 0.42) 

Color of the collision shapes, visible when "Visible Collision Shapes" is enabled in the Debug menu.

---

Color debug/shapes/navigation/2d/agent_path_color = Color(1, 0, 0, 1) 

Color to display enabled navigation agent paths when an agent has debug enabled.

---

float debug/shapes/navigation/2d/agent_path_point_size = 4.0 

Rasterized size (pixel) used to render navigation agent path points when an agent has debug enabled.

---

Color debug/shapes/navigation/2d/edge_connection_color = Color(1, 0, 1, 1) 

Color to display edge connections between navigation regions, visible when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/2d/enable_agent_paths = true 

If enabled, displays navigation agent paths when an agent has debug enabled.

---

bool debug/shapes/navigation/2d/enable_edge_connections = true 

If enabled, displays edge connections between navigation regions when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/2d/enable_edge_lines = true 

If enabled, displays navigation mesh polygon edges when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/2d/enable_geometry_face_random_color = true 

If enabled, colorizes each navigation mesh polygon face with a random color when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/2d/enable_link_connections = true 

If enabled, displays navigation link connections when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/2d/geometry_edge_color = Color(0.5, 1, 1, 1) 

Color to display enabled navigation mesh polygon edges, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/2d/geometry_edge_disabled_color = Color(0.5, 0.5, 0.5, 1) 

Color to display disabled navigation mesh polygon edges, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/2d/geometry_face_color = Color(0.5, 1, 1, 0.4) 

Color to display enabled navigation mesh polygon faces, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/2d/geometry_face_disabled_color = Color(0.5, 0.5, 0.5, 0.4) 

Color to display disabled navigation mesh polygon faces, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/2d/link_connection_color = Color(1, 0.5, 1, 1) 

Color to use to display navigation link connections, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/2d/link_connection_disabled_color = Color(0.5, 0.5, 0.5, 1) 

Color to use to display disabled navigation link connections, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/3d/agent_path_color = Color(1, 0, 0, 1) 

Color to display enabled navigation agent paths when an agent has debug enabled.

---

float debug/shapes/navigation/3d/agent_path_point_size = 4.0 

Rasterized size (pixel) used to render navigation agent path points when an agent has debug enabled.

---

Color debug/shapes/navigation/3d/edge_connection_color = Color(1, 0, 1, 1) 

Color to display edge connections between navigation regions, visible when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/3d/enable_agent_paths = true 

If enabled, displays navigation agent paths when an agent has debug enabled.

---

bool debug/shapes/navigation/3d/enable_agent_paths_xray = true 

If enabled, displays navigation agent paths through geometry when an agent has debug enabled.

---

bool debug/shapes/navigation/3d/enable_edge_connections = true 

If enabled, displays edge connections between navigation regions when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/3d/enable_edge_connections_xray = true 

If enabled, displays edge connections between navigation regions through geometry when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/3d/enable_edge_lines = true 

If enabled, displays navigation mesh polygon edges when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/3d/enable_edge_lines_xray = true 

If enabled, displays navigation mesh polygon edges through geometry when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/3d/enable_geometry_face_random_color = true 

If enabled, colorizes each navigation mesh polygon face with a random color when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/3d/enable_link_connections = true 

If enabled, displays navigation link connections when "Visible Navigation" is enabled in the Debug menu.

---

bool debug/shapes/navigation/3d/enable_link_connections_xray = true 

If enabled, displays navigation link connections through geometry when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/3d/geometry_edge_color = Color(0.5, 1, 1, 1) 

Color to display enabled navigation mesh polygon edges, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/3d/geometry_edge_disabled_color = Color(0.5, 0.5, 0.5, 1) 

Color to display disabled navigation mesh polygon edges, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/3d/geometry_face_color = Color(0.5, 1, 1, 0.4) 

Color to display enabled navigation mesh polygon faces, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/3d/geometry_face_disabled_color = Color(0.5, 0.5, 0.5, 0.4) 

Color to display disabled navigation mesh polygon faces, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/3d/link_connection_color = Color(1, 0.5, 1, 1) 

Color to use to display navigation link connections, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/navigation/3d/link_connection_disabled_color = Color(0.5, 0.5, 0.5, 1) 

Color to use to display disabled navigation link connections, visible when "Visible Navigation" is enabled in the Debug menu.

---

Color debug/shapes/paths/geometry_color = Color(0.1, 1, 0.7, 0.4) 

Color of the curve path geometry, visible when "Visible Paths" is enabled in the Debug menu.

---

float debug/shapes/paths/geometry_width = 2.0 

Line width of the curve path geometry, visible when "Visible Paths" is enabled in the Debug menu.

---

String display/display_server/driver 

Sets the driver to be used by the display server. This property can not be edited directly, instead, set the driver using the platform-specific overrides.

---

String display/display_server/driver.android 

Android override for display/display_server/driver.

---

String display/display_server/driver.ios 

iOS override for display/display_server/driver.

---

String display/display_server/driver.linuxbsd 

LinuxBSD override for display/display_server/driver.

---

String display/display_server/driver.macos 

MacOS override for display/display_server/driver.

---

String display/display_server/driver.visionos 

visionOS override for display/display_server/driver.

---

String display/display_server/driver.windows 

Windows override for display/display_server/driver.

---

String display/mouse_cursor/custom_image = "" 

Custom image for the mouse cursor (limited to 256×256).

---

Vector2 display/mouse_cursor/custom_image_hotspot = Vector2(0, 0) 

Hotspot for the custom mouse cursor image.

---

Vector2 display/mouse_cursor/tooltip_position_offset = Vector2(10, 10) 

Position offset for tooltips, relative to the mouse cursor's hotspot.

---

bool display/window/dpi/allow_hidpi = true 

If true, allows HiDPI display on Windows, macOS, Android, iOS and Web. If false, the platform's low-DPI fallback will be used on HiDPI displays, which causes the window to be displayed in a blurry or pixelated manner (and can cause various window management bugs). Therefore, it is recommended to make your project scale to multiple resolutions instead of disabling this setting.

Note: This setting has no effect on Linux as DPI-awareness fallbacks are not supported there.

---

bool display/window/energy_saving/keep_screen_on = true 

If true, keeps the screen on (even in case of inactivity), so the screensaver does not take over. Works on desktop and mobile platforms.

---

bool display/window/frame_pacing/android/enable_frame_pacing = true 

Enable Swappy for stable frame pacing on Android. Highly recommended.

Note: This option will be forced off when using OpenXR.

---

int display/window/frame_pacing/android/swappy_mode = 2 

Swappy mode to use. The options are:

- pipeline_forced_on: Try to honor Engine.max_fps. Pipelining is always on. This is the same behavior as a desktop PC.
- auto_fps_pipeline_forced_on: Calculate the max FPS automatically. The actual max FPS will be between 0 and Engine.max_fps. While this sounds convenient, beware that Swappy will often downgrade the max FPS until it finds a value that can be maintained. That means, if your game runs between 40fps and 60fps on a 60hz screen, after some time Swappy will downgrade the max FPS so that the game renders at a perfect 30fps.
- auto_fps_auto_pipeline: Same as auto_fps_pipeline_forced_on, but if Swappy detects that rendering is very fast (for example it takes less than 8ms to render on a 60hz screen), Swappy will disable pipelining to minimize input latency. This is the default.

Note: If Engine.max_fps is 0, the actual max FPS will be considered to be the screen's refresh rate (often 60hz, 90hz, or 120hz, depending on device model and OS settings).

---

int display/window/handheld/orientation = 0 

The default screen orientation to use on mobile devices. See ScreenOrientation for possible values.

Note: When set to a portrait orientation, this project setting does not flip the project resolution's width and height automatically. Instead, you have to set display/window/size/viewport_width and display/window/size/viewport_height accordingly.

---

bool display/window/hdr/request_hdr_output = false 

If true, HDR output is requested for the main window and the editor. The main window and editor will automatically switch between HDR and SDR if it is moved between screens, screen capabilities change, or system settings are modified. This will internally force Viewport.use_hdr_2d to be enabled on the main Viewport. All other SubViewport of the Window must have their Viewport.use_hdr_2d property enabled to produce HDR output.

Note: This property is only read when the project starts. To change this property at runtime, set Window.hdr_output_requested.

---

bool display/window/ios/allow_high_refresh_rate = true 

If true, iOS devices that support high refresh rate/"ProMotion" will be allowed to render at up to 120 frames per second.

---

bool display/window/ios/hide_home_indicator = true 

If true, the home indicator is hidden automatically. This only affects iOS devices without a physical home button.

---

bool display/window/ios/hide_status_bar = true 

If true, the status bar is hidden while the app is running.

---

bool display/window/ios/suppress_ui_gesture = true 

If true, it will require two swipes to access iOS UI that uses gestures.

Note: This setting has no effect on the home indicator if hide_home_indicator is true.

---

bool display/window/per_pixel_transparency/allowed = false 

If true, allows per-pixel transparency for the window background. This affects performance, so leave it on false unless you need it. See also display/window/size/transparent and rendering/viewport/transparent_background.

---

bool display/window/size/always_on_top = false 

Forces the main window to be always on top.

Note: This setting is ignored on iOS, Android, and Web.

---

bool display/window/size/borderless = false 

Forces the main window to be borderless.

Note: This setting is ignored on iOS, Android, and Web.

---

bool display/window/size/extend_to_title = false 

Main window content is expanded to the full size of the window. Unlike a borderless window, the frame is left intact and can be used to resize the window, and the title bar is transparent, but has minimize/maximize/close buttons.

Note: This setting is implemented only on macOS.

---

Vector2i display/window/size/initial_position = Vector2i(0, 0) 

Main window initial position (in virtual desktop coordinates), this setting is used only if display/window/size/initial_position_type is set to "Absolute" (0).

Note: This setting only affects the exported project, or when the project is run from the command line. In the editor, the value of EditorSettings.run/window_placement/rect_custom_position is used instead.

---

int display/window/size/initial_position_type = 1 

Main window initial position.

0 - "Absolute", display/window/size/initial_position is used to set window position.

1 - "Primary Screen Center".

3 - "Other Screen Center", display/window/size/initial_screen is used to set the screen.

4 - "Center of Screen With Mouse Pointer".

5 - "Center of Screen With Keyboard Focus".

Note: This setting only affects the exported project, or when the project is run from the command line. In the editor, the value of EditorSettings.run/window_placement/rect is used instead.

---

int display/window/size/initial_screen = 0 

Main window initial screen, this setting is used only if display/window/size/initial_position_type is set to "Other Screen Center" (2).

Note: This setting only affects the exported project, or when the project is run from the command line. In the editor, the value of EditorSettings.run/window_placement/screen is used instead.

---

bool display/window/size/maximize_disabled = false 

If true, the main window's maximize button is disabled.

---

bool display/window/size/minimize_disabled = false 

If true, the main window's minimize button is disabled.

---

int display/window/size/mode = 0 

Main window mode. See WindowMode for possible values and how each mode behaves.

Note: Game embedding is available only in the "Windowed" mode.

---

bool display/window/size/no_focus = false 

Main window can't be focused. No-focus window will ignore all input, except mouse clicks.

---

bool display/window/size/resizable = true 

If true, allows the window to be resizable by default.

Note: This property is only read when the project starts. To change whether the window is resizable at runtime, set Window.unresizable instead on the root Window, which can be retrieved using get_viewport().get_window(). Window.unresizable takes the opposite value of this setting.

Note: Certain window managers can be configured to ignore the non-resizable status of a window. Do not rely on this setting as a guarantee that the window will never be resizable.

Note: This setting is ignored on iOS.

---

bool display/window/size/sharp_corners = false 

If true, the main window uses sharp corners by default.

Note: This property is implemented only on Windows (11).

---

bool display/window/size/transparent = false 

If true, enables a window manager hint that the main window background can be transparent. This does not make the background actually transparent. For the background to be transparent, the root viewport must also be made transparent by enabling rendering/viewport/transparent_background.

Note: To use a transparent splash screen, set application/boot_splash/bg_color to Color(0, 0, 0, 0).

Note: This setting has no effect if display/window/per_pixel_transparency/allowed is set to false.

Note: This setting has no effect on Android as transparency is controlled only via display/window/per_pixel_transparency/allowed.

---

int display/window/size/viewport_height = 648 

Sets the game's main viewport height. On desktop platforms, this is also the initial window height, represented by an indigo-colored rectangle in the 2D editor. Stretch mode settings also use this as a reference when using the canvas_items or viewport stretch modes. See also display/window/size/viewport_width, display/window/size/window_width_override and display/window/size/window_height_override.

---

int display/window/size/viewport_width = 1152 

Sets the game's main viewport width. On desktop platforms, this is also the initial window width, represented by an indigo-colored rectangle in the 2D editor. Stretch mode settings also use this as a reference when using the canvas_items or viewport stretch modes. See also display/window/size/viewport_height, display/window/size/window_width_override and display/window/size/window_height_override.

---

int display/window/size/window_height_override = 0 

On desktop platforms, overrides the game's initial window height. See also display/window/size/window_width_override, display/window/size/viewport_width and display/window/size/viewport_height.

Note: By default, or when set to 0, the initial window height is the display/window/size/viewport_height. This setting is ignored on iOS, Android, and Web.

---

int display/window/size/window_width_override = 0 

On desktop platforms, overrides the game's initial window width. See also display/window/size/window_height_override, display/window/size/viewport_width and display/window/size/viewport_height.

Note: By default, or when set to 0, the initial window width is the display/window/size/viewport_width. This setting is ignored on iOS, Android, and Web.

---

String display/window/stretch/aspect = "keep" 

Defines how the aspect ratio of the base size is preserved when stretching to fit the resolution of the window or screen.

"ignore": Ignore the aspect ratio when stretching the screen. This means that the original resolution will be stretched to exactly fill the screen, even if it's wider or narrower. This may result in non-uniform stretching: things looking wider or taller than designed.

"keep": Keep aspect ratio when stretching the screen. This means that the viewport retains its original size regardless of the screen resolution, and black bars will be added to the top/bottom of the screen ("letterboxing") or the sides ("pillarboxing").

"keep_width": Keep aspect ratio when stretching the screen. If the screen is wider than the base size, black bars are added at the left and right (pillarboxing). But if the screen is taller than the base resolution, the viewport will be grown in the vertical direction (and more content will be visible at the bottom). You can also think of this as "Expand Vertically".

"keep_height": Keep aspect ratio when stretching the screen. If the screen is taller than the base size, black bars are added at the top and bottom (letterboxing). But if the screen is wider than the base resolution, the viewport will be grown in the horizontal direction (and more content will be visible to the right). You can also think of this as "Expand Horizontally".

"expand": Keep aspect ratio when stretching the screen, but keep neither the base width nor height. Depending on the screen aspect ratio, the viewport will either be larger in the horizontal direction (if the screen is wider than the base size) or in the vertical direction (if the screen is taller than the original size). This is the default for projects created starting in Godot 4.7.

---

String display/window/stretch/mode = "disabled" 

Defines how the base size is stretched to fit the resolution of the window or screen.

"disabled": No stretching happens. One unit in the scene corresponds to one pixel on the screen. In this mode, display/window/stretch/aspect has no effect. Recommended for non-game applications.

"canvas_items": The base size specified in width and height in the project settings is stretched to cover the whole screen (taking display/window/stretch/aspect into account). This means that everything is rendered directly at the target resolution. 3D is unaffected, while in 2D, there is no longer a 1:1 correspondence between sprite pixels and screen pixels, which may result in scaling artifacts. Recommended for most games that don't use a pixel art aesthetic, although it is possible to use this stretch mode for pixel art games too (especially in 3D). This is the default for projects created starting in Godot 4.7.

"viewport": The size of the root Viewport is set precisely to the base size specified in the Project Settings' Display section. The scene is rendered to this viewport first. Finally, this viewport is scaled to fit the screen (taking display/window/stretch/aspect into account). Recommended for games that use a pixel art aesthetic.

---

float display/window/stretch/scale = 1.0 

The scale factor multiplier to use for 2D elements. This multiplies the final scale factor determined by display/window/stretch/mode. If using the Disabled stretch mode, this scale factor is applied as-is. This can be adjusted to make the UI easier to read on certain displays.

---

String display/window/stretch/scale_mode = "fractional" 

The policy to use to determine the final scale factor for 2D elements. This affects how display/window/stretch/scale is applied, in addition to the automatic scale factor determined by display/window/stretch/mode.

"fractional": The scale factor will not be modified.

"integer": The scale factor will be floored to an integer value, which means that the screen size will always be an integer multiple of the base viewport size. This provides a crisp pixel art appearance.

Note: When using integer scaling with a stretch mode, resizing the window to be smaller than the base viewport size will clip the contents. Consider preventing that by setting Window.min_size to the same value as the base viewport size defined in display/window/size/viewport_width and display/window/size/viewport_height.

---

bool display/window/subwindows/embed_subwindows = true 

If true, subwindows are embedded in the main window (this is also called single-window mode). Single-window mode can be faster as it does not need to create a separate window for every popup and tooltip, which can be a slow operation depending on the operating system and rendering method in use.

If false, subwindows are created as separate windows (this is also called multi-window mode). This allows them to be moved outside the main window and use native operating system window decorations.

This is equivalent to EditorSettings.interface/editor/display/single_window_mode in the editor.

---

int display/window/vsync/vsync_mode = 1 

Sets the V-Sync mode for the main game window. The editor's own V-Sync mode can be set using EditorSettings.interface/editor/display/vsync_mode.

See VSyncMode for possible values and how they affect the behavior of your application.

Depending on the platform and rendering method, the engine will fall back to Enabled if the desired mode is not supported.

V-Sync can be disabled on the command line using the --disable-vsync command line argument.

Note: The Adaptive and Mailbox V-Sync modes are only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: This property is only read when the project starts. To change the V-Sync mode at runtime, call DisplayServer.window_set_vsync_mode() instead.

---

String dotnet/project/assembly_name = "" 

Name of the .NET assembly. This name is used as the name of the .csproj and .sln files. By default, it's set to the name of the project (application/config/name) allowing to change it in the future without affecting the .NET assembly.

---

int dotnet/project/assembly_reload_attempts = 3 

Number of times to attempt assembly reloading after rebuilding .NET assemblies. Effectively also the timeout in seconds to wait for unloading of script assemblies to finish.

---

String dotnet/project/solution_directory = "" 

Directory that contains the .sln file. By default, the .sln files is in the root of the project directory, next to the project.godot and .csproj files.

Changing this value allows setting up a multi-project scenario where there are multiple .csproj. Keep in mind that the Godot project is considered one of the C# projects in the workspace and it's root directory should contain the project.godot and .csproj next to each other.

---

bool editor/export/convert_text_resources_to_binary = true 

If true, text resource (tres) and text scene (tscn) files are converted to their corresponding binary format on export. This decreases file sizes and speeds up loading slightly.

Note: Because a resource's file extension may change in an exported project, it is heavily recommended to use @GDScript.load() or ResourceLoader instead of FileAccess to load resources dynamically.

Note: The project settings file (project.godot) will always be converted to binary on export, regardless of this setting.

---

int editor/import/atlas_max_width = 2048 

The maximum width to use when importing textures as an atlas. The value will be rounded to the nearest power of two when used. Use this to prevent imported textures from growing too large in the other direction.

---

bool editor/import/reimport_missing_imported_files = true 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool editor/import/use_multiple_threads = true 

If true importing of resources is run on multiple threads.

---

int editor/movie_writer/audio_bit_depth = 16 

Number of bits per audio sample written to the .avi file. Only 16 and 32-bit are supported.

---

bool editor/movie_writer/disable_vsync = false 

If true, requests V-Sync to be disabled when writing a movie (similar to setting display/window/vsync/vsync_mode to Disabled). This can speed up video writing if the hardware is fast enough to render, encode and save the video at a framerate higher than the monitor's refresh rate.

Note: editor/movie_writer/disable_vsync has no effect if the operating system or graphics driver forces V-Sync with no way for applications to disable it.

---

int editor/movie_writer/fps = 60 

The number of frames per second to record in the video when writing a movie. Simulation speed will adjust to always match the specified framerate, which means the engine will appear to run slower at higher editor/movie_writer/fps values. Certain FPS values will require you to adjust editor/movie_writer/mix_rate to prevent audio from desynchronizing over time.

This can be specified manually on the command line using the --fixed-fps  command line argument.

---

int editor/movie_writer/mix_rate = 48000 

The audio mix rate to use in the recorded audio when writing a movie (in Hz). This can be different from audio/driver/mix_rate, but this value must be divisible by editor/movie_writer/fps to prevent audio from desynchronizing over time.

---

String editor/movie_writer/movie_file = "" 

The output path for the movie. The file extension determines the MovieWriter that will be used.

Godot has 3 built-in MovieWriters:

- OGV container with Theora for video and Vorbis for audio (.ogv file extension). Lossy compression, medium file sizes, fast encoding. The lossy compression quality can be adjusted by changing editor/movie_writer/video_quality and editor/movie_writer/ogv/audio_quality. The resulting file can be viewed in Godot with VideoStreamPlayer and most video players, but not web browsers as they don't support Theora.
- AVI container with MJPEG for video and uncompressed audio (.avi file extension). Lossy compression, medium file sizes, fast encoding. The lossy compression quality can be adjusted by changing editor/movie_writer/video_quality. The resulting file can be viewed in most video players, but it must be converted to another format for viewing on the web or by Godot with VideoStreamPlayer. MJPEG does not support transparency. AVI output is currently limited to a file of 4 GB in size at most.
- PNG image sequence for video and WAV for audio (.png file extension). Lossless compression, large file sizes, slow encoding. Designed to be encoded to a video file with another tool such as FFmpeg [https://ffmpeg.org/] after recording. Transparency is currently not supported, even if the root viewport is set to be transparent.

If you need to encode to a different format or pipe a stream through third-party software, you can extend this MovieWriter class to create your own movie writers.

When using PNG output, the frame number will be appended at the end of the file name. It starts from 0 and is padded with 8 digits to ensure correct sorting and easier processing. For example, if the output path is /tmp/hello.png, the first two frames will be /tmp/hello00000000.png and /tmp/hello00000001.png. The audio will be saved at /tmp/hello.wav.

---

float editor/movie_writer/ogv/audio_quality = 0.5 

The audio encoding quality to use when writing Vorbis audio to a file, between -0.1 and 1.0 (inclusive). Higher quality values result in better-sounding output at the cost of larger file sizes. Even at quality 1.0, compression remains lossy.

Note: This does not affect video quality, which is controlled by editor/movie_writer/video_quality instead.

---

int editor/movie_writer/ogv/encoding_speed = 4 

The tradeoff between encoding speed and compression efficiency. Speed 1 is the slowest but provides the best compression. Speed 4 is the fastest but provides the worst compression. Video quality is generally not affected significantly by this setting.

---

int editor/movie_writer/ogv/keyframe_interval = 64 

Forces keyframes at the specified interval (in frame count). Higher values can improve compression up to a certain level at the expense of higher latency when seeking.

---

int editor/movie_writer/speaker_mode = 0 

The speaker mode to use in the recorded audio when writing a movie. See SpeakerMode for possible values.

---

float editor/movie_writer/video_quality = 0.75 

The video encoding quality to use when writing a Theora or AVI (MJPEG) video to a file, between 0.0 and 1.0 (inclusive). Higher quality values result in better-looking output at the cost of larger file sizes. Recommended quality values are between 0.75 and 0.9. Even at quality 1.0, compression remains lossy.

---

String editor/naming/default_signal_callback_name = "_on_{node_name}_{signal_name}" 

The format of the default signal callback name (in the Signal Connection Dialog). The following substitutions are available: {NodeName}, {nodeName}, {node_name}, {SignalName}, {signalName}, and {signal_name}.

---

String editor/naming/default_signal_callback_to_self_name = "_on_{signal_name}" 

The format of the default signal callback name when a signal connects to the same node that emits it (in the Signal Connection Dialog). The following substitutions are available: {NodeName}, {nodeName}, {node_name}, {SignalName}, {signalName}, and {signal_name}.

---

int editor/naming/node_name_casing = 0 

When creating node names automatically, set the type of casing to use in this project. This is mostly an editor setting.

---

int editor/naming/node_name_num_separator = 0 

What to use to separate node name from number. This is mostly an editor setting.

---

int editor/naming/scene_name_casing = 2 

When generating scene file names from scene root node, set the type of casing to use in this project. This is mostly an editor setting.

---

int editor/naming/script_name_casing = 0 

When generating script file names from the selected node, set the type of casing to use in this project. This is mostly an editor setting.

---

String editor/run/main_run_args = "" 

The command-line arguments to append to Godot's own command line when running the project. This doesn't affect the editor itself.

It is possible to make another executable run Godot by using the %command% placeholder. The placeholder will be replaced with Godot's own command line. Program-specific arguments should be placed before the placeholder, whereas Godot-specific arguments should be placed after the placeholder.

For example, this can be used to force the project to run on the dedicated GPU in an NVIDIA Optimus system on Linux:

```
prime-run %command%
```

---

PackedStringArray editor/script/search_in_file_extensions 

Text-based file extensions to include in the script editor's "Find in Files" feature. You can add e.g. tscn if you wish to also parse your scene files, especially if you use built-in scripts which are serialized in the scene files.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

String editor/script/templates_search_path = "res://script_templates" 

Search path for project-specific script templates. Godot will search for script templates both in the editor-specific path and in this project-specific path.

---

bool editor/version_control/autoload_on_startup = false 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String editor/version_control/plugin_name = "" 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool filesystem/import/blender/enabled = true 

If true, Blender 3D scene files with the .blend extension will be imported by converting them to glTF 2.0.

This requires configuring a path to a Blender executable in the EditorSettings.filesystem/import/blender/blender_path setting. Blender 3.0 or later is required.

---

bool filesystem/import/blender/enabled.android = false 

Override for filesystem/import/blender/enabled on Android where Blender can't easily be accessed from Godot.

---

bool filesystem/import/blender/enabled.web = false 

Override for filesystem/import/blender/enabled on the Web where Blender can't easily be accessed from Godot.

---

bool filesystem/import/fbx2gltf/enabled = true 

If true, Autodesk FBX 3D scene files with the .fbx extension will be imported by converting them to glTF 2.0.

This requires configuring a path to an FBX2glTF executable in the editor settings at EditorSettings.filesystem/import/fbx/fbx2gltf_path.

---

bool filesystem/import/fbx2gltf/enabled.android = false 

Override for filesystem/import/fbx2gltf/enabled on Android where FBX2glTF can't easily be accessed from Godot.

---

bool filesystem/import/fbx2gltf/enabled.web = false 

Override for filesystem/import/fbx2gltf/enabled on the Web where FBX2glTF can't easily be accessed from Godot.

---

int gui/common/default_scroll_deadzone = 0 

Default value for ScrollContainer.scroll_deadzone, which will be used for all ScrollContainers unless overridden.

---

int gui/common/drag_threshold = 10 

The minimum distance the mouse cursor must move while pressed before a drag operation begins in the default viewport. For custom viewports see Viewport.gui_drag_threshold.

---

int gui/common/show_focus_state_on_pointer_event = 1 

Determines whether a Control should visually indicate focus when that focus is gained using a mouse or touch input.

- Never (0) show the focused state for mouse/touch input.
- Text Input Controls (1) show the focused state even if that focus was gained via mouse/touch input (similar to browser behavior).
- Always (2) show the focused state, even if that focus was gained via mouse/touch input.

---

bool gui/common/snap_controls_to_pixels = true 

If true, snaps Control node vertices to the nearest pixel to ensure they remain crisp even when the camera moves or zooms.

---

int gui/common/swap_cancel_ok = 0 

How to position the Cancel and OK buttons in the project's AcceptDialog windows. Different platforms have different conventions for this, which can be overridden through this setting.

- Auto follows the platform convention: OK first on Windows, KDE, and LXQt; Cancel first on macOS and other Linux desktop environments.
- Cancel First forces the Cancel/OK ordering.
- OK First forces the OK/Cancel ordering.

To check if these buttons are swapped at runtime, use DisplayServer.get_swap_cancel_ok().

Note: This doesn't affect native dialogs such as the ones spawned by DisplayServer.dialog_show().

---

int gui/common/text_edit_undo_stack_max_size = 1024 

Maximum undo/redo history size for TextEdit fields.

---

bool gui/fonts/dynamic_fonts/use_oversampling = true 

If set to true and display/window/stretch/mode is set to "canvas_items", font and DPITexture oversampling is enabled in the main window. Use Viewport.oversampling to control oversampling in other viewports and windows.

---

String gui/theme/custom = "" 

Path to a custom Theme resource file to use for the project (.theme or generic .tres/.res extension).

---

String gui/theme/custom_font = "" 

Path to a custom Font resource to use as default for all GUI elements of the project.

---

int gui/theme/default_font_antialiasing = 1 

Font anti-aliasing mode for the default project font. See FontFile.antialiasing.

Note: This setting does not affect custom Fonts used within the project. Use the Import dock for that instead (see ResourceImporterDynamicFont.antialiasing).

---

bool gui/theme/default_font_generate_mipmaps = false 

If set to true, the default font will have mipmaps generated. This prevents text from looking grainy when a Control is scaled down, or when a Label3D is viewed from a long distance (if Label3D.texture_filter is set to a mode that displays mipmaps).

Enabling gui/theme/default_font_generate_mipmaps increases font generation time and memory usage. Only enable this setting if you actually need it.

Note: This setting does not affect custom Fonts used within the project. Use the Import dock for that instead (see ResourceImporterDynamicFont.generate_mipmaps).

---

int gui/theme/default_font_hinting = 1 

Font hinting mode for the default project font. See FontFile.hinting.

Note: This setting does not affect custom Fonts used within the project. Use the Import dock for that instead (see ResourceImporterDynamicFont.hinting).

---

bool gui/theme/default_font_multichannel_signed_distance_field = false 

If set to true, the default font will use multichannel signed distance field (MSDF) for crisp rendering at any size. Since this approach does not rely on rasterizing the font every time its size changes, this allows for resizing the font in real-time without any performance penalty. Text will also not look grainy for Controls that are scaled down (or for Label3Ds viewed from a long distance).

MSDF font rendering can be combined with gui/theme/default_font_generate_mipmaps to further improve font rendering quality when scaled down.

Note: This setting does not affect custom Fonts used within the project. Use the Import dock for that instead (see ResourceImporterDynamicFont.multichannel_signed_distance_field).

---

int gui/theme/default_font_subpixel_positioning = 1 

Font glyph subpixel positioning mode for the default project font. See FontFile.subpixel_positioning.

Note: This setting does not affect custom Fonts used within the project. Use the Import dock for that instead (see ResourceImporterDynamicFont.subpixel_positioning).

---

float gui/theme/default_theme_scale = 1.0 

The default scale factor for Controls, when not overridden by a Theme.

Note: This property is only read when the project starts. To change the default theme scale at runtime, set ThemeDB.fallback_base_scale instead. However, to adjust the scale of all 2D elements at runtime, it's preferable to use Window.content_scale_factor on the root Window node instead (as this also affects overridden Themes). See Multiple resolutions in the documentation for details.

---

int gui/theme/lcd_subpixel_layout = 1 

LCD subpixel layout used for font anti-aliasing. See FontLCDSubpixelLayout.

---

float gui/timers/button_shortcut_feedback_highlight_time = 0.2 

When BaseButton.shortcut_feedback is enabled, this is the time the BaseButton will remain highlighted after a shortcut. This duration is not affected by Engine.time_scale.

---

int gui/timers/incremental_search_max_interval_msec = 2000 

Timer setting for incremental search in Tree, ItemList, etc. controls (in milliseconds).

---

float gui/timers/text_edit_idle_detect_sec = 3 

Timer for detecting idle in TextEdit (in seconds).

---

float gui/timers/tooltip_delay_sec = 0.5 

Default delay for tooltips (in seconds).

---

float gui/timers/tooltip_delay_sec.editor_hint = 0.5 

Delay for tooltips in the editor.

---

Dictionary input/ui_accept 

Default InputEventAction to confirm a focused button, menu or list item, or validate input.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_accessibility_drag_and_drop 

Default InputEventAction to start or end a drag-and-drop operation without using mouse.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_cancel 

Default InputEventAction to discard a modal or pending input.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_close_dialog 

Default InputEventAction to close a dialog window.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_close_dialog.macos 

macOS specific override for the shortcut to close a dialog window.

---

Dictionary input/ui_colorpicker_delete_preset 

Default InputEventAction to delete a color preset in a ColorPicker.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_copy 

Default InputEventAction to copy a selection to the clipboard.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_cut 

Default InputEventAction to cut a selection to the clipboard.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_down 

Default InputEventAction to move down in the UI.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_end 

Default InputEventAction to go to the end position of a Control (e.g. last item in an ItemList or a Tree), matching the behavior of @GlobalScope.KEY_END on typical desktop UI systems.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_filedialog_delete 

Default InputEventAction to delete the selected file in a FileDialog.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_filedialog_find 

Default InputEventAction to open file filter in a FileDialog.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_filedialog_focus_path 

Default InputEventAction to focus path edit field in a FileDialog.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_filedialog_focus_path.macos 

macOS specific override for the shortcut to focus path edit field in FileDialog.

---

Dictionary input/ui_filedialog_refresh 

Default InputEventAction to refresh the contents of the current directory of a FileDialog.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_filedialog_show_hidden 

Default InputEventAction to toggle showing hidden files and directories in a FileDialog.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_filedialog_up_one_level 

Default InputEventAction to go up one directory in a FileDialog.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_focus_mode 

Default InputEventAction to switch TextEdit input/ui_text_indent between moving keyboard focus to the next Control in the scene and inputting a Tab character.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_focus_next 

Default InputEventAction to focus the next Control in the scene. The focus behavior can be configured via Control.focus_next.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_focus_prev 

Default InputEventAction to focus the previous Control in the scene. The focus behavior can be configured via Control.focus_previous.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_graph_delete 

Default InputEventAction to delete a GraphNode in a GraphEdit.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_graph_duplicate 

Default InputEventAction to duplicate a GraphNode in a GraphEdit.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_graph_follow_left 

Default InputEventAction to follow a GraphNode input port connection.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_graph_follow_left.macos 

macOS specific override for the shortcut to follow a GraphNode input port connection.

---

Dictionary input/ui_graph_follow_right 

Default InputEventAction to follow a GraphNode output port connection.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_graph_follow_right.macos 

macOS specific override for the shortcut to follow a GraphNode output port connection.

---

Dictionary input/ui_home 

Default InputEventAction to go to the start position of a Control (e.g. first item in an ItemList or a Tree), matching the behavior of @GlobalScope.KEY_HOME on typical desktop UI systems.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_left 

Default InputEventAction to move left in the UI.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_menu 

Default InputEventAction to open a context menu in a text field.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_page_down 

Default InputEventAction to go down a page in a Control (e.g. in an ItemList or a Tree), matching the behavior of @GlobalScope.KEY_PAGEDOWN on typical desktop UI systems.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_page_up 

Default InputEventAction to go up a page in a Control (e.g. in an ItemList or a Tree), matching the behavior of @GlobalScope.KEY_PAGEUP on typical desktop UI systems.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_paste 

Default InputEventAction to paste from the clipboard.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_redo 

Default InputEventAction to redo an undone action.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_right 

Default InputEventAction to move right in the UI.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_select 

Default InputEventAction to select an item in a Control (e.g. in an ItemList or a Tree).

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_swap_input_direction 

Default InputEventAction to swap input direction, i.e. change between left-to-right to right-to-left modes. Affects text-editing controls (LineEdit, TextEdit).

---

Dictionary input/ui_text_add_selection_for_next_occurrence 

If a selection is currently active with the last caret in text fields, searches for the next occurrence of the selection, adds a caret and selects the next occurrence.

If no selection is currently active with the last caret in text fields, selects the word currently under the caret.

The action can be performed sequentially for all occurrences of the selection of the last caret and for all existing carets.

The viewport is adjusted to the latest newly added caret.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_backspace 

Default InputEventAction to delete the character before the text cursor.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_backspace_all_to_left 

Default InputEventAction to delete all text before the text cursor.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_backspace_all_to_left.macos 

macOS specific override for the shortcut to delete all text before the text cursor.

---

Dictionary input/ui_text_backspace_word 

Default InputEventAction to delete all characters before the cursor up until a whitespace or punctuation character.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_backspace_word.macos 

macOS specific override for the shortcut to delete a word.

---

Dictionary input/ui_text_caret_add_above 

Default InputEventAction to add an additional caret above every caret of a text.

---

Dictionary input/ui_text_caret_add_above.macos 

macOS specific override for the shortcut to add a caret above every caret.

---

Dictionary input/ui_text_caret_add_below 

Default InputEventAction to add an additional caret below every caret of a text.

---

Dictionary input/ui_text_caret_add_below.macos 

macOS specific override for the shortcut to add a caret below every caret.

---

Dictionary input/ui_text_caret_document_end 

Default InputEventAction to move the text cursor to the end of the text.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_document_end.macos 

macOS specific override for the shortcut to move the text cursor to the end of the text.

---

Dictionary input/ui_text_caret_document_start 

Default InputEventAction to move the text cursor to the start of the text.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_document_start.macos 

macOS specific override for the shortcut to move the text cursor to the start of the text.

---

Dictionary input/ui_text_caret_down 

Default InputEventAction to move the text cursor down.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_left 

Default InputEventAction to move the text cursor left.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_line_end 

Default InputEventAction to move the text cursor to the end of the line.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_line_end.macos 

macOS specific override for the shortcut to move the text cursor to the end of the line.

---

Dictionary input/ui_text_caret_line_start 

Default InputEventAction to move the text cursor to the start of the line.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_line_start.macos 

macOS specific override for the shortcut to move the text cursor to the start of the line.

---

Dictionary input/ui_text_caret_page_down 

Default InputEventAction to move the text cursor down one page.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_page_up 

Default InputEventAction to move the text cursor up one page.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_right 

Default InputEventAction to move the text cursor right.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_up 

Default InputEventAction to move the text cursor up.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_word_left 

Default InputEventAction to move the text cursor left to the next whitespace or punctuation.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_word_left.macos 

macOS specific override for the shortcut to move the text cursor back one word.

---

Dictionary input/ui_text_caret_word_right 

Default InputEventAction to move the text cursor right to the next whitespace or punctuation.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_caret_word_right.macos 

macOS specific override for the shortcut to move the text cursor forward one word.

---

Dictionary input/ui_text_clear_carets_and_selection 

If there's only one caret active and with a selection, clears the selection.

In case there's more than one caret active, removes the secondary carets and clears their selections.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_completion_accept 

Default InputEventAction to accept an autocompletion hint.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_completion_query 

Default InputEventAction to request autocompletion.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_completion_replace 

Default InputEventAction to accept an autocompletion hint, replacing existing text.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_dedent 

Default InputEventAction to unindent text.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_delete 

Default InputEventAction to delete the character after the text cursor.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_delete_all_to_right 

Default InputEventAction to delete all text after the text cursor.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_delete_all_to_right.macos 

macOS specific override for the shortcut to delete all text after the text cursor.

---

Dictionary input/ui_text_delete_word 

Default InputEventAction to delete all characters after the cursor up until a whitespace or punctuation character.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_delete_word.macos 

macOS specific override for the shortcut to delete a word after the text cursor.

---

Dictionary input/ui_text_indent 

Default InputEventAction to indent the current line.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_newline 

Default InputEventAction to insert a new line at the position of the text cursor.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_newline_above 

Default InputEventAction to insert a new line before the current one.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_newline_blank 

Default InputEventAction to insert a new line after the current one.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_scroll_down 

Default InputEventAction to scroll down one line of text.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_scroll_down.macos 

macOS specific override for the shortcut to scroll down one line.

---

Dictionary input/ui_text_scroll_up 

Default InputEventAction to scroll up one line of text.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_scroll_up.macos 

macOS specific override for the shortcut to scroll up one line.

---

Dictionary input/ui_text_select_all 

Default InputEventAction to select all text.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_select_word_under_caret 

If no selection is currently active, selects the word currently under the caret in text fields. If a selection is currently active, deselects the current selection.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_select_word_under_caret.macos 

macOS specific override for the shortcut to select the word currently under the caret.

---

Dictionary input/ui_text_skip_selection_for_next_occurrence 

If no selection is currently active with the last caret in text fields, searches for the next occurrence of the word currently under the caret and moves the caret to the next occurrence. The action can be performed sequentially for other occurrences of the word under the last caret.

If a selection is currently active with the last caret in text fields, searches for the next occurrence of the selection, adds a caret, selects the next occurrence then deselects the previous selection and its associated caret. The action can be performed sequentially for other occurrences of the selection of the last caret.

The viewport is adjusted to the latest newly added caret.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_submit 

Default InputEventAction to submit a text field.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_text_toggle_insert_mode 

Default InputEventAction to toggle insert mode in a text field. While in insert mode, inserting new text overrides the character after the cursor, unless the next character is a new line.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_undo 

Default InputEventAction to undo the most recent action.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_unicode_start 

Default InputEventAction to start Unicode character hexadecimal code input in a text field.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

Dictionary input/ui_up 

Default InputEventAction to move up in the UI.

Note: Default ui_* actions cannot be removed as they are necessary for the internal logic of several Controls. The events assigned to the action can however be modified.

---

bool input_devices/buffering/agile_event_flushing = false 

If true, key/touch/joystick events will be flushed just before every idle and physics frame.

If false, such events will be flushed only once per process frame, between iterations of the engine.

Enabling this can greatly improve the responsiveness to input, specially in devices that need to run multiple physics frames per visible (process) frame, because they can't run at the target frame rate.

Note: Currently implemented only on Android.

---

bool input_devices/compatibility/legacy_just_pressed_behavior = false 

If true, Input.is_action_just_pressed() and Input.is_action_just_released() will only return true if the action is still in the respective state, i.e. an action that is pressed and released on the same frame will be missed.

If false, no input will be lost.

Note: You should in nearly all cases prefer the false setting. The legacy behavior is to enable supporting old projects that rely on the old logic, without changes to script.

---

bool input_devices/joypads/ignore_joypad_on_unfocused_application = false 

If true, joypad input (including motion sensors) and LED light changes will be ignored and joypad vibration will be stopped when the application is not focused.

---

String input_devices/pen_tablet/driver 

Specifies the tablet driver to use. If left empty, the default driver will be used.

Note: The driver in use can be overridden at runtime via the --tablet-driver command line argument.

Note: Use DisplayServer.tablet_set_current_driver() to switch tablet driver in runtime.

---

String input_devices/pen_tablet/driver.windows 

Override for input_devices/pen_tablet/driver on Windows. Supported values are:

- auto (default), uses wintab if Windows Ink is disabled in the Wacom Tablet Properties or system settings, winink otherwise.
- winink, uses Windows native "Windows Ink" driver.
- wintab, uses Wacom "WinTab" driver.
- dummy, tablet input is disabled.

---

bool input_devices/pointing/android/disable_scroll_deadzone = false 

If true, disables the scroll deadzone on Android, allowing even very small scroll movements to be registered. This may increase scroll sensitivity but can also lead to unintended scrolling from slight finger movements.

---

bool input_devices/pointing/android/enable_long_press_as_right_click = false 

If true, long press events on an Android touchscreen are transformed into right click events.

---

bool input_devices/pointing/android/enable_pan_and_scale_gestures = false 

If true, multi-touch pan and scale gestures are enabled on Android devices.

---

bool input_devices/pointing/android/override_volume_buttons = false 

If true, system volume changes are disabled when the buttons are used within the app.

---

int input_devices/pointing/android/rotary_input_scroll_axis = 1 

On Wear OS devices, defines which axis of the mouse wheel rotary input is mapped to. This rotary input is usually performed by rotating the physical or virtual (touch-based) bezel on a smartwatch.

---

bool input_devices/pointing/emulate_mouse_from_touch = true 

If true, sends mouse input events when tapping or swiping on the touchscreen.

---

bool input_devices/pointing/emulate_touch_from_mouse = false 

If true, sends touch input events when clicking or dragging the mouse.

---

bool input_devices/sensors/enable_accelerometer = false 

If true, the accelerometer sensor is enabled and Input.get_accelerometer() returns valid data.

---

bool input_devices/sensors/enable_gravity = false 

If true, the gravity sensor is enabled and Input.get_gravity() returns valid data.

---

bool input_devices/sensors/enable_gyroscope = false 

If true, the gyroscope sensor is enabled and Input.get_gyroscope() returns valid data.

---

bool input_devices/sensors/enable_magnetometer = false 

If true, the magnetometer sensor is enabled and Input.get_magnetometer() returns valid data.

---

String internationalization/locale/fallback = "en" 

The locale to fall back to if a translation isn't available in a given language. If left empty, en (English) will be used.

Note: Not to be confused with TextServerFallback.

---

bool internationalization/locale/include_text_server_data = false 

If true, text server break iteration rule sets, dictionaries and other optional data are included in the exported project.

Note: "ICU / HarfBuzz / Graphite" text server data includes dictionaries for Burmese, Chinese, Japanese, Khmer, Lao and Thai as well as Unicode Standard Annex #29 and Unicode Standard Annex #14 word and line breaking rules. Data is about 4 MB large.

Note: TextServerFallback does not use additional data.

---

int internationalization/locale/line_breaking_strictness = 0 

Default strictness of line-breaking rules. Can be overridden by adding @lb={auto,loose,normal,strict} to the language code.

- Auto (0) - strictness is based on the length of the line.
- Loose (1) - the least restrictive set of line-breaking rules. Typically used for short lines.
- Normal (2) - the most common set of line-breaking rules.
- Strict (3) - the most stringent set of line-breaking rules.

See Line Breaking Strictness: the line-break property [https://www.w3.org/TR/css-text-3/#line-break-property] for more info.

---

String internationalization/locale/test = "" 

If non-empty, this locale will be used instead of the automatically detected system locale.

Note: This setting also applies to the exported project. To only affect testing within the editor, override this setting with an editor feature tag for localization testing purposes.

---

bool internationalization/pseudolocalization/double_vowels = false 

Double vowels in strings during pseudolocalization to simulate the lengthening of text due to localization.

---

float internationalization/pseudolocalization/expansion_ratio = 0.0 

The expansion ratio to use during pseudolocalization. A value of 0.3 is sufficient for most practical purposes, and will increase the length of each string by 30%.

---

bool internationalization/pseudolocalization/fake_bidi = false 

If true, emulate bidirectional (right-to-left) text when pseudolocalization is enabled. This can be used to spot issues with RTL layout and UI mirroring that will crop up if the project is localized to RTL languages such as Arabic or Hebrew. See also internationalization/rendering/force_right_to_left_layout_direction.

---

bool internationalization/pseudolocalization/override = false 

Replace all characters in the string with *. Useful for finding non-localizable strings.

---

String internationalization/pseudolocalization/prefix = "[" 

Prefix that will be prepended to the pseudolocalized string.

---

bool internationalization/pseudolocalization/replace_with_accents = true 

Replace all characters with their accented variants during pseudolocalization.

---

bool internationalization/pseudolocalization/skip_placeholders = true 

Skip placeholders for string formatting like %s or %f during pseudolocalization. Useful to identify strings which need additional control characters to display correctly.

---

String internationalization/pseudolocalization/suffix = "]" 

Suffix that will be appended to the pseudolocalized string.

---

bool internationalization/pseudolocalization/use_pseudolocalization = false 

If true, enables pseudolocalization for the project. This can be used to spot untranslatable strings or layout issues that may occur once the project is localized to languages that have longer strings than the source language.

Note: This property is only read when the project starts. To toggle pseudolocalization at run-time, use TranslationServer.pseudolocalization_enabled instead.

---

bool internationalization/rendering/force_right_to_left_layout_direction = false 

Force layout direction and text writing direction to RTL for all controls, even if the current locale is intended to use a left-to-right layout and text writing direction. This should be enabled for testing purposes only. See also internationalization/pseudolocalization/fake_bidi.

---

bool internationalization/rendering/root_node_auto_translate = true 

If true, root node will use Node.AUTO_TRANSLATE_MODE_ALWAYS, otherwise Node.AUTO_TRANSLATE_MODE_DISABLED will be used.

Note: This property is only read when the project starts. To change the auto translate mode at runtime, set Node.auto_translate_mode of SceneTree.root instead.

---

int internationalization/rendering/root_node_layout_direction = 0 

Root node default layout direction.

---

String internationalization/rendering/text_driver = "" 

Specifies the TextServer to use. If left empty, the default will be used.

"ICU / HarfBuzz / Graphite" (TextServerAdvanced) is the most advanced text driver, supporting right-to-left typesetting and complex scripts (for languages like Arabic, Hebrew, etc.). The "Fallback" text driver (TextServerFallback) does not support right-to-left typesetting and complex scripts.

Note: The driver in use can be overridden at runtime via the --text-driver command line argument.

Note: There is an additional Dummy text driver available, which disables all text rendering and font-related functionality. This driver is not listed in the project settings, but it can be enabled when running the editor or project using the --text-driver Dummy command line argument.

---

String layer_names/2d_navigation/layer_1 = "" 

Optional name for the 2D navigation layer 1. If left empty, the layer will display as "Layer 1".

---

String layer_names/2d_navigation/layer_2 = "" 

Optional name for the 2D navigation layer 2. If left empty, the layer will display as "Layer 2".

---

String layer_names/2d_navigation/layer_3 = "" 

Optional name for the 2D navigation layer 3. If left empty, the layer will display as "Layer 3".

---

String layer_names/2d_navigation/layer_4 = "" 

Optional name for the 2D navigation layer 4. If left empty, the layer will display as "Layer 4".

---

String layer_names/2d_navigation/layer_5 = "" 

Optional name for the 2D navigation layer 5. If left empty, the layer will display as "Layer 5".

---

String layer_names/2d_navigation/layer_6 = "" 

Optional name for the 2D navigation layer 6. If left empty, the layer will display as "Layer 6".

---

String layer_names/2d_navigation/layer_7 = "" 

Optional name for the 2D navigation layer 7. If left empty, the layer will display as "Layer 7".

---

String layer_names/2d_navigation/layer_8 = "" 

Optional name for the 2D navigation layer 8. If left empty, the layer will display as "Layer 8".

---

String layer_names/2d_navigation/layer_9 = "" 

Optional name for the 2D navigation layer 9. If left empty, the layer will display as "Layer 9".

---

String layer_names/2d_navigation/layer_10 = "" 

Optional name for the 2D navigation layer 10. If left empty, the layer will display as "Layer 10".

---

String layer_names/2d_navigation/layer_11 = "" 

Optional name for the 2D navigation layer 11. If left empty, the layer will display as "Layer 11".

---

String layer_names/2d_navigation/layer_12 = "" 

Optional name for the 2D navigation layer 12. If left empty, the layer will display as "Layer 12".

---

String layer_names/2d_navigation/layer_13 = "" 

Optional name for the 2D navigation layer 13. If left empty, the layer will display as "Layer 13".

---

String layer_names/2d_navigation/layer_14 = "" 

Optional name for the 2D navigation layer 14. If left empty, the layer will display as "Layer 14".

---

String layer_names/2d_navigation/layer_15 = "" 

Optional name for the 2D navigation layer 15. If left empty, the layer will display as "Layer 15".

---

String layer_names/2d_navigation/layer_16 = "" 

Optional name for the 2D navigation layer 16. If left empty, the layer will display as "Layer 16".

---

String layer_names/2d_navigation/layer_17 = "" 

Optional name for the 2D navigation layer 17. If left empty, the layer will display as "Layer 17".

---

String layer_names/2d_navigation/layer_18 = "" 

Optional name for the 2D navigation layer 18. If left empty, the layer will display as "Layer 18".

---

String layer_names/2d_navigation/layer_19 = "" 

Optional name for the 2D navigation layer 19. If left empty, the layer will display as "Layer 19".

---

String layer_names/2d_navigation/layer_20 = "" 

Optional name for the 2D navigation layer 20. If left empty, the layer will display as "Layer 20".

---

String layer_names/2d_navigation/layer_21 = "" 

Optional name for the 2D navigation layer 21. If left empty, the layer will display as "Layer 21".

---

String layer_names/2d_navigation/layer_22 = "" 

Optional name for the 2D navigation layer 22. If left empty, the layer will display as "Layer 22".

---

String layer_names/2d_navigation/layer_23 = "" 

Optional name for the 2D navigation layer 23. If left empty, the layer will display as "Layer 23".

---

String layer_names/2d_navigation/layer_24 = "" 

Optional name for the 2D navigation layer 24. If left empty, the layer will display as "Layer 24".

---

String layer_names/2d_navigation/layer_25 = "" 

Optional name for the 2D navigation layer 25. If left empty, the layer will display as "Layer 25".

---

String layer_names/2d_navigation/layer_26 = "" 

Optional name for the 2D navigation layer 26. If left empty, the layer will display as "Layer 26".

---

String layer_names/2d_navigation/layer_27 = "" 

Optional name for the 2D navigation layer 27. If left empty, the layer will display as "Layer 27".

---

String layer_names/2d_navigation/layer_28 = "" 

Optional name for the 2D navigation layer 28. If left empty, the layer will display as "Layer 28".

---

String layer_names/2d_navigation/layer_29 = "" 

Optional name for the 2D navigation layer 29. If left empty, the layer will display as "Layer 29".

---

String layer_names/2d_navigation/layer_30 = "" 

Optional name for the 2D navigation layer 30. If left empty, the layer will display as "Layer 30".

---

String layer_names/2d_navigation/layer_31 = "" 

Optional name for the 2D navigation layer 31. If left empty, the layer will display as "Layer 31".

---

String layer_names/2d_navigation/layer_32 = "" 

Optional name for the 2D navigation layer 32. If left empty, the layer will display as "Layer 32".

---

String layer_names/2d_physics/layer_1 = "" 

Optional name for the 2D physics layer 1. If left empty, the layer will display as "Layer 1".

---

String layer_names/2d_physics/layer_2 = "" 

Optional name for the 2D physics layer 2. If left empty, the layer will display as "Layer 2".

---

String layer_names/2d_physics/layer_3 = "" 

Optional name for the 2D physics layer 3. If left empty, the layer will display as "Layer 3".

---

String layer_names/2d_physics/layer_4 = "" 

Optional name for the 2D physics layer 4. If left empty, the layer will display as "Layer 4".

---

String layer_names/2d_physics/layer_5 = "" 

Optional name for the 2D physics layer 5. If left empty, the layer will display as "Layer 5".

---

String layer_names/2d_physics/layer_6 = "" 

Optional name for the 2D physics layer 6. If left empty, the layer will display as "Layer 6".

---

String layer_names/2d_physics/layer_7 = "" 

Optional name for the 2D physics layer 7. If left empty, the layer will display as "Layer 7".

---

String layer_names/2d_physics/layer_8 = "" 

Optional name for the 2D physics layer 8. If left empty, the layer will display as "Layer 8".

---

String layer_names/2d_physics/layer_9 = "" 

Optional name for the 2D physics layer 9. If left empty, the layer will display as "Layer 9".

---

String layer_names/2d_physics/layer_10 = "" 

Optional name for the 2D physics layer 10. If left empty, the layer will display as "Layer 10".

---

String layer_names/2d_physics/layer_11 = "" 

Optional name for the 2D physics layer 11. If left empty, the layer will display as "Layer 11".

---

String layer_names/2d_physics/layer_12 = "" 

Optional name for the 2D physics layer 12. If left empty, the layer will display as "Layer 12".

---

String layer_names/2d_physics/layer_13 = "" 

Optional name for the 2D physics layer 13. If left empty, the layer will display as "Layer 13".

---

String layer_names/2d_physics/layer_14 = "" 

Optional name for the 2D physics layer 14. If left empty, the layer will display as "Layer 14".

---

String layer_names/2d_physics/layer_15 = "" 

Optional name for the 2D physics layer 15. If left empty, the layer will display as "Layer 15".

---

String layer_names/2d_physics/layer_16 = "" 

Optional name for the 2D physics layer 16. If left empty, the layer will display as "Layer 16".

---

String layer_names/2d_physics/layer_17 = "" 

Optional name for the 2D physics layer 17. If left empty, the layer will display as "Layer 17".

---

String layer_names/2d_physics/layer_18 = "" 

Optional name for the 2D physics layer 18. If left empty, the layer will display as "Layer 18".

---

String layer_names/2d_physics/layer_19 = "" 

Optional name for the 2D physics layer 19. If left empty, the layer will display as "Layer 19".

---

String layer_names/2d_physics/layer_20 = "" 

Optional name for the 2D physics layer 20. If left empty, the layer will display as "Layer 20".

---

String layer_names/2d_physics/layer_21 = "" 

Optional name for the 2D physics layer 21. If left empty, the layer will display as "Layer 21".

---

String layer_names/2d_physics/layer_22 = "" 

Optional name for the 2D physics layer 22. If left empty, the layer will display as "Layer 22".

---

String layer_names/2d_physics/layer_23 = "" 

Optional name for the 2D physics layer 23. If left empty, the layer will display as "Layer 23".

---

String layer_names/2d_physics/layer_24 = "" 

Optional name for the 2D physics layer 24. If left empty, the layer will display as "Layer 24".

---

String layer_names/2d_physics/layer_25 = "" 

Optional name for the 2D physics layer 25. If left empty, the layer will display as "Layer 25".

---

String layer_names/2d_physics/layer_26 = "" 

Optional name for the 2D physics layer 26. If left empty, the layer will display as "Layer 26".

---

String layer_names/2d_physics/layer_27 = "" 

Optional name for the 2D physics layer 27. If left empty, the layer will display as "Layer 27".

---

String layer_names/2d_physics/layer_28 = "" 

Optional name for the 2D physics layer 28. If left empty, the layer will display as "Layer 28".

---

String layer_names/2d_physics/layer_29 = "" 

Optional name for the 2D physics layer 29. If left empty, the layer will display as "Layer 29".

---

String layer_names/2d_physics/layer_30 = "" 

Optional name for the 2D physics layer 30. If left empty, the layer will display as "Layer 30".

---

String layer_names/2d_physics/layer_31 = "" 

Optional name for the 2D physics layer 31. If left empty, the layer will display as "Layer 31".

---

String layer_names/2d_physics/layer_32 = "" 

Optional name for the 2D physics layer 32. If left empty, the layer will display as "Layer 32".

---

String layer_names/2d_render/layer_1 = "" 

Optional name for the 2D render layer 1. If left empty, the layer will display as "Layer 1".

---

String layer_names/2d_render/layer_2 = "" 

Optional name for the 2D render layer 2. If left empty, the layer will display as "Layer 2".

---

String layer_names/2d_render/layer_3 = "" 

Optional name for the 2D render layer 3. If left empty, the layer will display as "Layer 3".

---

String layer_names/2d_render/layer_4 = "" 

Optional name for the 2D render layer 4. If left empty, the layer will display as "Layer 4".

---

String layer_names/2d_render/layer_5 = "" 

Optional name for the 2D render layer 5. If left empty, the layer will display as "Layer 5".

---

String layer_names/2d_render/layer_6 = "" 

Optional name for the 2D render layer 6. If left empty, the layer will display as "Layer 6".

---

String layer_names/2d_render/layer_7 = "" 

Optional name for the 2D render layer 7. If left empty, the layer will display as "Layer 7".

---

String layer_names/2d_render/layer_8 = "" 

Optional name for the 2D render layer 8. If left empty, the layer will display as "Layer 8".

---

String layer_names/2d_render/layer_9 = "" 

Optional name for the 2D render layer 9. If left empty, the layer will display as "Layer 9".

---

String layer_names/2d_render/layer_10 = "" 

Optional name for the 2D render layer 10. If left empty, the layer will display as "Layer 10".

---

String layer_names/2d_render/layer_11 = "" 

Optional name for the 2D render layer 11. If left empty, the layer will display as "Layer 11".

---

String layer_names/2d_render/layer_12 = "" 

Optional name for the 2D render layer 12. If left empty, the layer will display as "Layer 12".

---

String layer_names/2d_render/layer_13 = "" 

Optional name for the 2D render layer 13. If left empty, the layer will display as "Layer 13".

---

String layer_names/2d_render/layer_14 = "" 

Optional name for the 2D render layer 14. If left empty, the layer will display as "Layer 14".

---

String layer_names/2d_render/layer_15 = "" 

Optional name for the 2D render layer 15. If left empty, the layer will display as "Layer 15".

---

String layer_names/2d_render/layer_16 = "" 

Optional name for the 2D render layer 16. If left empty, the layer will display as "Layer 16".

---

String layer_names/2d_render/layer_17 = "" 

Optional name for the 2D render layer 17. If left empty, the layer will display as "Layer 17".

---

String layer_names/2d_render/layer_18 = "" 

Optional name for the 2D render layer 18. If left empty, the layer will display as "Layer 18".

---

String layer_names/2d_render/layer_19 = "" 

Optional name for the 2D render layer 19. If left empty, the layer will display as "Layer 19".

---

String layer_names/2d_render/layer_20 = "" 

Optional name for the 2D render layer 20. If left empty, the layer will display as "Layer 20".

---

String layer_names/3d_navigation/layer_1 = "" 

Optional name for the 3D navigation layer 1. If left empty, the layer will display as "Layer 1".

---

String layer_names/3d_navigation/layer_2 = "" 

Optional name for the 3D navigation layer 2. If left empty, the layer will display as "Layer 2".

---

String layer_names/3d_navigation/layer_3 = "" 

Optional name for the 3D navigation layer 3. If left empty, the layer will display as "Layer 3".

---

String layer_names/3d_navigation/layer_4 = "" 

Optional name for the 3D navigation layer 4. If left empty, the layer will display as "Layer 4".

---

String layer_names/3d_navigation/layer_5 = "" 

Optional name for the 3D navigation layer 5. If left empty, the layer will display as "Layer 5".

---

String layer_names/3d_navigation/layer_6 = "" 

Optional name for the 3D navigation layer 6. If left empty, the layer will display as "Layer 6".

---

String layer_names/3d_navigation/layer_7 = "" 

Optional name for the 3D navigation layer 7. If left empty, the layer will display as "Layer 7".

---

String layer_names/3d_navigation/layer_8 = "" 

Optional name for the 3D navigation layer 8. If left empty, the layer will display as "Layer 8".

---

String layer_names/3d_navigation/layer_9 = "" 

Optional name for the 3D navigation layer 9. If left empty, the layer will display as "Layer 9".

---

String layer_names/3d_navigation/layer_10 = "" 

Optional name for the 3D navigation layer 10. If left empty, the layer will display as "Layer 10".

---

String layer_names/3d_navigation/layer_11 = "" 

Optional name for the 3D navigation layer 11. If left empty, the layer will display as "Layer 11".

---

String layer_names/3d_navigation/layer_12 = "" 

Optional name for the 3D navigation layer 12. If left empty, the layer will display as "Layer 12".

---

String layer_names/3d_navigation/layer_13 = "" 

Optional name for the 3D navigation layer 13. If left empty, the layer will display as "Layer 13".

---

String layer_names/3d_navigation/layer_14 = "" 

Optional name for the 3D navigation layer 14. If left empty, the layer will display as "Layer 14".

---

String layer_names/3d_navigation/layer_15 = "" 

Optional name for the 3D navigation layer 15. If left empty, the layer will display as "Layer 15".

---

String layer_names/3d_navigation/layer_16 = "" 

Optional name for the 3D navigation layer 16. If left empty, the layer will display as "Layer 16".

---

String layer_names/3d_navigation/layer_17 = "" 

Optional name for the 3D navigation layer 17. If left empty, the layer will display as "Layer 17".

---

String layer_names/3d_navigation/layer_18 = "" 

Optional name for the 3D navigation layer 18. If left empty, the layer will display as "Layer 18".

---

String layer_names/3d_navigation/layer_19 = "" 

Optional name for the 3D navigation layer 19. If left empty, the layer will display as "Layer 19".

---

String layer_names/3d_navigation/layer_20 = "" 

Optional name for the 3D navigation layer 20. If left empty, the layer will display as "Layer 20".

---

String layer_names/3d_navigation/layer_21 = "" 

Optional name for the 3D navigation layer 21. If left empty, the layer will display as "Layer 21".

---

String layer_names/3d_navigation/layer_22 = "" 

Optional name for the 3D navigation layer 22. If left empty, the layer will display as "Layer 22".

---

String layer_names/3d_navigation/layer_23 = "" 

Optional name for the 3D navigation layer 23. If left empty, the layer will display as "Layer 23".

---

String layer_names/3d_navigation/layer_24 = "" 

Optional name for the 3D navigation layer 24. If left empty, the layer will display as "Layer 24".

---

String layer_names/3d_navigation/layer_25 = "" 

Optional name for the 3D navigation layer 25. If left empty, the layer will display as "Layer 25".

---

String layer_names/3d_navigation/layer_26 = "" 

Optional name for the 3D navigation layer 26. If left empty, the layer will display as "Layer 26".

---

String layer_names/3d_navigation/layer_27 = "" 

Optional name for the 3D navigation layer 27. If left empty, the layer will display as "Layer 27".

---

String layer_names/3d_navigation/layer_28 = "" 

Optional name for the 3D navigation layer 28. If left empty, the layer will display as "Layer 28".

---

String layer_names/3d_navigation/layer_29 = "" 

Optional name for the 3D navigation layer 29. If left empty, the layer will display as "Layer 29".

---

String layer_names/3d_navigation/layer_30 = "" 

Optional name for the 3D navigation layer 30. If left empty, the layer will display as "Layer 30".

---

String layer_names/3d_navigation/layer_31 = "" 

Optional name for the 3D navigation layer 31. If left empty, the layer will display as "Layer 31".

---

String layer_names/3d_navigation/layer_32 = "" 

Optional name for the 3D navigation layer 32. If left empty, the layer will display as "Layer 32".

---

String layer_names/3d_physics/layer_1 = "" 

Optional name for the 3D physics layer 1. If left empty, the layer will display as "Layer 1".

---

String layer_names/3d_physics/layer_2 = "" 

Optional name for the 3D physics layer 2. If left empty, the layer will display as "Layer 2".

---

String layer_names/3d_physics/layer_3 = "" 

Optional name for the 3D physics layer 3. If left empty, the layer will display as "Layer 3".

---

String layer_names/3d_physics/layer_4 = "" 

Optional name for the 3D physics layer 4. If left empty, the layer will display as "Layer 4".

---

String layer_names/3d_physics/layer_5 = "" 

Optional name for the 3D physics layer 5. If left empty, the layer will display as "Layer 5".

---

String layer_names/3d_physics/layer_6 = "" 

Optional name for the 3D physics layer 6. If left empty, the layer will display as "Layer 6".

---

String layer_names/3d_physics/layer_7 = "" 

Optional name for the 3D physics layer 7. If left empty, the layer will display as "Layer 7".

---

String layer_names/3d_physics/layer_8 = "" 

Optional name for the 3D physics layer 8. If left empty, the layer will display as "Layer 8".

---

String layer_names/3d_physics/layer_9 = "" 

Optional name for the 3D physics layer 9. If left empty, the layer will display as "Layer 9".

---

String layer_names/3d_physics/layer_10 = "" 

Optional name for the 3D physics layer 10. If left empty, the layer will display as "Layer 10".

---

String layer_names/3d_physics/layer_11 = "" 

Optional name for the 3D physics layer 11. If left empty, the layer will display as "Layer 11".

---

String layer_names/3d_physics/layer_12 = "" 

Optional name for the 3D physics layer 12. If left empty, the layer will display as "Layer 12".

---

String layer_names/3d_physics/layer_13 = "" 

Optional name for the 3D physics layer 13. If left empty, the layer will display as "Layer 13".

---

String layer_names/3d_physics/layer_14 = "" 

Optional name for the 3D physics layer 14. If left empty, the layer will display as "Layer 14".

---

String layer_names/3d_physics/layer_15 = "" 

Optional name for the 3D physics layer 15. If left empty, the layer will display as "Layer 15".

---

String layer_names/3d_physics/layer_16 = "" 

Optional name for the 3D physics layer 16. If left empty, the layer will display as "Layer 16".

---

String layer_names/3d_physics/layer_17 = "" 

Optional name for the 3D physics layer 17. If left empty, the layer will display as "Layer 17".

---

String layer_names/3d_physics/layer_18 = "" 

Optional name for the 3D physics layer 18. If left empty, the layer will display as "Layer 18".

---

String layer_names/3d_physics/layer_19 = "" 

Optional name for the 3D physics layer 19. If left empty, the layer will display as "Layer 19".

---

String layer_names/3d_physics/layer_20 = "" 

Optional name for the 3D physics layer 20. If left empty, the layer will display as "Layer 20".

---

String layer_names/3d_physics/layer_21 = "" 

Optional name for the 3D physics layer 21. If left empty, the layer will display as "Layer 21".

---

String layer_names/3d_physics/layer_22 = "" 

Optional name for the 3D physics layer 22. If left empty, the layer will display as "Layer 22".

---

String layer_names/3d_physics/layer_23 = "" 

Optional name for the 3D physics layer 23. If left empty, the layer will display as "Layer 23".

---

String layer_names/3d_physics/layer_24 = "" 

Optional name for the 3D physics layer 24. If left empty, the layer will display as "Layer 24".

---

String layer_names/3d_physics/layer_25 = "" 

Optional name for the 3D physics layer 25. If left empty, the layer will display as "Layer 25".

---

String layer_names/3d_physics/layer_26 = "" 

Optional name for the 3D physics layer 26. If left empty, the layer will display as "Layer 26".

---

String layer_names/3d_physics/layer_27 = "" 

Optional name for the 3D physics layer 27. If left empty, the layer will display as "Layer 27".

---

String layer_names/3d_physics/layer_28 = "" 

Optional name for the 3D physics layer 28. If left empty, the layer will display as "Layer 28".

---

String layer_names/3d_physics/layer_29 = "" 

Optional name for the 3D physics layer 29. If left empty, the layer will display as "Layer 29".

---

String layer_names/3d_physics/layer_30 = "" 

Optional name for the 3D physics layer 30. If left empty, the layer will display as "Layer 30".

---

String layer_names/3d_physics/layer_31 = "" 

Optional name for the 3D physics layer 31. If left empty, the layer will display as "Layer 31".

---

String layer_names/3d_physics/layer_32 = "" 

Optional name for the 3D physics layer 32. If left empty, the layer will display as "Layer 32".

---

String layer_names/3d_render/layer_1 = "" 

Optional name for the 3D render layer 1. If left empty, the layer will display as "Layer 1".

---

String layer_names/3d_render/layer_2 = "" 

Optional name for the 3D render layer 2. If left empty, the layer will display as "Layer 2".

---

String layer_names/3d_render/layer_3 = "" 

Optional name for the 3D render layer 3. If left empty, the layer will display as "Layer 3".

---

String layer_names/3d_render/layer_4 = "" 

Optional name for the 3D render layer 4. If left empty, the layer will display as "Layer 4".

---

String layer_names/3d_render/layer_5 = "" 

Optional name for the 3D render layer 5. If left empty, the layer will display as "Layer 5".

---

String layer_names/3d_render/layer_6 = "" 

Optional name for the 3D render layer 6. If left empty, the layer will display as "Layer 6".

---

String layer_names/3d_render/layer_7 = "" 

Optional name for the 3D render layer 7. If left empty, the layer will display as "Layer 7".

---

String layer_names/3d_render/layer_8 = "" 

Optional name for the 3D render layer 8. If left empty, the layer will display as "Layer 8".

---

String layer_names/3d_render/layer_9 = "" 

Optional name for the 3D render layer 9. If left empty, the layer will display as "Layer 9".

---

String layer_names/3d_render/layer_10 = "" 

Optional name for the 3D render layer 10. If left empty, the layer will display as "Layer 10".

---

String layer_names/3d_render/layer_11 = "" 

Optional name for the 3D render layer 11. If left empty, the layer will display as "Layer 11".

---

String layer_names/3d_render/layer_12 = "" 

Optional name for the 3D render layer 12. If left empty, the layer will display as "Layer 12".

---

String layer_names/3d_render/layer_13 = "" 

Optional name for the 3D render layer 13. If left empty, the layer will display as "Layer 13".

---

String layer_names/3d_render/layer_14 = "" 

Optional name for the 3D render layer 14. If left empty, the layer will display as "Layer 14".

---

String layer_names/3d_render/layer_15 = "" 

Optional name for the 3D render layer 15. If left empty, the layer will display as "Layer 15".

---

String layer_names/3d_render/layer_16 = "" 

Optional name for the 3D render layer 16. If left empty, the layer will display as "Layer 16".

---

String layer_names/3d_render/layer_17 = "" 

Optional name for the 3D render layer 17. If left empty, the layer will display as "Layer 17".

---

String layer_names/3d_render/layer_18 = "" 

Optional name for the 3D render layer 18. If left empty, the layer will display as "Layer 18".

---

String layer_names/3d_render/layer_19 = "" 

Optional name for the 3D render layer 19. If left empty, the layer will display as "Layer 19".

---

String layer_names/3d_render/layer_20 = "" 

Optional name for the 3D render layer 20. If left empty, the layer will display as "Layer 20".

---

String layer_names/avoidance/layer_1 = "" 

Optional name for the navigation avoidance layer 1. If left empty, the layer will display as "Layer 1".

---

String layer_names/avoidance/layer_2 = "" 

Optional name for the navigation avoidance layer 2. If left empty, the layer will display as "Layer 2".

---

String layer_names/avoidance/layer_3 = "" 

Optional name for the navigation avoidance layer 3. If left empty, the layer will display as "Layer 3".

---

String layer_names/avoidance/layer_4 = "" 

Optional name for the navigation avoidance layer 4. If left empty, the layer will display as "Layer 4".

---

String layer_names/avoidance/layer_5 = "" 

Optional name for the navigation avoidance layer 5. If left empty, the layer will display as "Layer 5".

---

String layer_names/avoidance/layer_6 = "" 

Optional name for the navigation avoidance layer 6. If left empty, the layer will display as "Layer 6".

---

String layer_names/avoidance/layer_7 = "" 

Optional name for the navigation avoidance layer 7. If left empty, the layer will display as "Layer 7".

---

String layer_names/avoidance/layer_8 = "" 

Optional name for the navigation avoidance layer 8. If left empty, the layer will display as "Layer 8".

---

String layer_names/avoidance/layer_9 = "" 

Optional name for the navigation avoidance layer 9. If left empty, the layer will display as "Layer 9".

---

String layer_names/avoidance/layer_10 = "" 

Optional name for the navigation avoidance layer 10. If left empty, the layer will display as "Layer 10".

---

String layer_names/avoidance/layer_11 = "" 

Optional name for the navigation avoidance layer 11. If left empty, the layer will display as "Layer 11".

---

String layer_names/avoidance/layer_12 = "" 

Optional name for the navigation avoidance layer 12. If left empty, the layer will display as "Layer 12".

---

String layer_names/avoidance/layer_13 = "" 

Optional name for the navigation avoidance layer 13. If left empty, the layer will display as "Layer 13".

---

String layer_names/avoidance/layer_14 = "" 

Optional name for the navigation avoidance layer 14. If left empty, the layer will display as "Layer 14".

---

String layer_names/avoidance/layer_15 = "" 

Optional name for the navigation avoidance layer 15. If left empty, the layer will display as "Layer 15".

---

String layer_names/avoidance/layer_16 = "" 

Optional name for the navigation avoidance layer 16. If left empty, the layer will display as "Layer 16".

---

String layer_names/avoidance/layer_17 = "" 

Optional name for the navigation avoidance layer 17. If left empty, the layer will display as "Layer 17".

---

String layer_names/avoidance/layer_18 = "" 

Optional name for the navigation avoidance layer 18. If left empty, the layer will display as "Layer 18".

---

String layer_names/avoidance/layer_19 = "" 

Optional name for the navigation avoidance layer 19. If left empty, the layer will display as "Layer 19".

---

String layer_names/avoidance/layer_20 = "" 

Optional name for the navigation avoidance layer 20. If left empty, the layer will display as "Layer 20".

---

String layer_names/avoidance/layer_21 = "" 

Optional name for the navigation avoidance layer 21. If left empty, the layer will display as "Layer 21".

---

String layer_names/avoidance/layer_22 = "" 

Optional name for the navigation avoidance layer 22. If left empty, the layer will display as "Layer 22".

---

String layer_names/avoidance/layer_23 = "" 

Optional name for the navigation avoidance layer 23. If left empty, the layer will display as "Layer 23".

---

String layer_names/avoidance/layer_24 = "" 

Optional name for the navigation avoidance layer 24. If left empty, the layer will display as "Layer 24".

---

String layer_names/avoidance/layer_25 = "" 

Optional name for the navigation avoidance layer 25. If left empty, the layer will display as "Layer 25".

---

String layer_names/avoidance/layer_26 = "" 

Optional name for the navigation avoidance layer 26. If left empty, the layer will display as "Layer 26".

---

String layer_names/avoidance/layer_27 = "" 

Optional name for the navigation avoidance layer 27. If left empty, the layer will display as "Layer 27".

---

String layer_names/avoidance/layer_28 = "" 

Optional name for the navigation avoidance layer 28. If left empty, the layer will display as "Layer 28".

---

String layer_names/avoidance/layer_29 = "" 

Optional name for the navigation avoidance layer 29. If left empty, the layer will display as "Layer 29".

---

String layer_names/avoidance/layer_30 = "" 

Optional name for the navigation avoidance layer 30. If left empty, the layer will display as "Layer 30".

---

String layer_names/avoidance/layer_31 = "" 

Optional name for the navigation avoidance layer 31. If left empty, the layer will display as "Layer 31".

---

String layer_names/avoidance/layer_32 = "" 

Optional name for the navigation avoidance layer 32. If left empty, the layer will display as "Layer 32".

---

int memory/limits/message_queue/max_size_mb = 32 

Godot uses a message queue to defer some function calls. If you run out of space on it (you will see an error), you can increase the size here.

---

float navigation/2d/default_cell_size = 1.0 

Default cell size for 2D navigation maps. See NavigationServer2D.map_set_cell_size().

---

float navigation/2d/default_edge_connection_margin = 1.0 

Default edge connection margin for 2D navigation maps. See NavigationServer2D.map_set_edge_connection_margin().

---

float navigation/2d/default_link_connection_radius = 4.0 

Default link connection radius for 2D navigation maps. See NavigationServer2D.map_set_link_connection_radius().

---

float navigation/2d/merge_rasterizer_cell_scale = 1.0 

Default merge rasterizer cell scale for 2D navigation maps. See NavigationServer2D.map_set_merge_rasterizer_cell_scale().

---

String navigation/2d/navigation_engine = "DEFAULT" 

Sets which navigation engine to use for 2D navigation.

DEFAULT is equivalent to GodotNavigation2D, but may change in future releases. Select an explicit implementation if you want to ensure that your project stays on the same engine.

GodotNavigation2D is Godot's internal 2D navigation engine.

Dummy is a 2D navigation server that does nothing and returns only dummy values, effectively disabling all 2D navigation functionality.

Third-party modules can add other navigation engines to select with this setting.

---

bool navigation/2d/use_edge_connections = true 

If enabled 2D navigation regions will use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin. This setting only affects World2D default navigation maps.

---

bool navigation/2d/warnings/navmesh_cell_size_mismatch = true 

If true, the navigation system will print warnings when a navigation mesh with a small cell size is used on a navigation map with a larger size as this commonly causes rasterization errors.

---

bool navigation/2d/warnings/navmesh_edge_merge_errors = true 

If true, the navigation system will print warnings about navigation mesh edge merge errors occurring in navigation regions or maps.

---

float navigation/3d/default_cell_height = 0.25 

Default cell height for 3D navigation maps. See NavigationServer3D.map_set_cell_height().

---

float navigation/3d/default_cell_size = 0.25 

Default cell size for 3D navigation maps. See NavigationServer3D.map_set_cell_size().

---

float navigation/3d/default_edge_connection_margin = 0.25 

Default edge connection margin for 3D navigation maps. See NavigationServer3D.map_set_edge_connection_margin().

---

float navigation/3d/default_link_connection_radius = 1.0 

Default link connection radius for 3D navigation maps. See NavigationServer3D.map_set_link_connection_radius().

---

Vector3 navigation/3d/default_up = Vector3(0, 1, 0) 

Default up orientation for 3D navigation maps. See NavigationServer3D.map_set_up().

---

float navigation/3d/merge_rasterizer_cell_scale = 1.0 

Default merge rasterizer cell scale for 3D navigation maps. See NavigationServer3D.map_set_merge_rasterizer_cell_scale().

---

String navigation/3d/navigation_engine = "DEFAULT" 

Sets which navigation engine to use for 3D navigation.

DEFAULT is equivalent to GodotNavigation3D, but may change in future releases. Select an explicit implementation if you want to ensure that your project stays on the same engine.

GodotNavigation3D is Godot's internal 3D navigation engine.

Dummy is a 3D navigation server that does nothing and returns only dummy values, effectively disabling all 3D navigation functionality.

Third-party modules can add other navigation engines to select with this setting.

---

bool navigation/3d/use_edge_connections = true 

If enabled 3D navigation regions will use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin. This setting only affects World3D default navigation maps.

---

bool navigation/3d/warnings/navmesh_cell_size_mismatch = true 

If true, the navigation system will print warnings when a navigation mesh with a small cell size (or in 3D height) is used on a navigation map with a larger size as this commonly causes rasterization errors.

---

bool navigation/3d/warnings/navmesh_edge_merge_errors = true 

If true, the navigation system will print warnings about navigation mesh edge merge errors occurring in navigation regions or maps.

---

bool navigation/avoidance/thread_model/avoidance_use_high_priority_threads = true 

If enabled and avoidance calculations use multiple threads the threads run with high priority.

---

bool navigation/avoidance/thread_model/avoidance_use_multiple_threads = true 

If enabled the avoidance calculations use multiple threads.

---

bool navigation/baking/thread_model/baking_use_high_priority_threads = true 

If enabled and async navmesh baking uses multiple threads the threads run with high priority.

---

bool navigation/baking/thread_model/baking_use_multiple_threads = true 

If enabled the async navmesh baking uses multiple threads.

---

bool navigation/baking/use_crash_prevention_checks = true 

If enabled, and baking would potentially lead to an engine crash, the baking will be interrupted and an error message with explanation will be raised.

---

int navigation/pathfinding/max_threads = 4 

Maximum number of threads that can run pathfinding queries simultaneously on the same pathfinding graph, for example the same navigation map. Additional threads increase memory consumption and synchronization time due to the need for extra data copies prepared for each thread. A value of -1 means unlimited and the maximum available OS processor count is used. Defaults to 1 when the OS does not support threads.

---

bool navigation/world/map_use_async_iterations = true 

If enabled, navigation map synchronization uses an async process that runs on a background thread. This avoids stalling the main thread but adds an additional delay to any navigation map change.

---

bool navigation/world/region_use_async_iterations = true 

If enabled, navigation region synchronization uses an async process that runs on a background thread. This avoids stalling the main thread but adds an additional delay to any navigation region change.

---

int network/limits/debugger/max_chars_per_second = 32768 

Maximum number of characters allowed to send as output from the debugger. Over this value, content is dropped. This helps not to stall the debugger connection.

---

int network/limits/debugger/max_errors_per_second = 400 

Maximum number of errors allowed to be sent from the debugger. Over this value, content is dropped. This helps not to stall the debugger connection.

---

int network/limits/debugger/max_queued_messages = 2048 

Maximum number of messages in the debugger queue. Over this value, content is dropped. This helps to limit the debugger memory usage.

---

int network/limits/debugger/max_warnings_per_second = 400 

Maximum number of warnings allowed to be sent from the debugger. Over this value, content is dropped. This helps not to stall the debugger connection.

---

int network/limits/packet_peer_stream/max_buffer_po2 = 16 

Default size of packet peer stream for deserializing Godot data (in bytes, specified as a power of two). The default value 16 is equal to 65,536 bytes. Over this size, data is dropped.

---

int network/limits/tcp/connect_timeout_seconds = 30 

Timeout (in seconds) for connection attempts using TCP.

---

int network/limits/unix/connect_timeout_seconds = 30 

Timeout (in seconds) for connection attempts using UNIX domain socket.

---

int network/limits/webrtc/max_channel_in_buffer_kb = 64 

Maximum size (in kiB) for the WebRTCDataChannel input buffer.

---

String network/tls/certificate_bundle_override = "" 

The CA certificates bundle to use for TLS connections. If this is set to a non-empty value, this will override Godot's default Mozilla certificate bundle [https://github.com/godotengine/godot/blob/master/thirdparty/certs/ca-bundle.crt]. If left empty, the default certificate bundle will be used.

If in doubt, leave this setting empty.

---

bool network/tls/enable_tls_v1.3 = true 

If true, enable TLSv1.3 negotiation.

Note: Only supported when using Mbed TLS 3.0 or later (Linux distribution packages may be compiled against older system Mbed TLS packages), otherwise the maximum supported TLS version is always TLSv1.2.

---

float physics/2d/default_angular_damp = 1.0 

The default rotational motion damping in 2D. Damping is used to gradually slow down physical objects over time. RigidBodies will fall back to this value when combining their own damping values and no area damping value is present.

Suggested values are in the range 0 to 30. At value 0 objects will keep moving with the same velocity. Greater values will stop the object faster. A value equal to or greater than the physics tick rate (physics/common/physics_ticks_per_second) will bring the object to a stop in one iteration.

Note: Godot damping calculations are velocity-dependent, meaning bodies moving faster will take a longer time to come to rest. They do not simulate inertia, friction, or air resistance. Therefore heavier or larger bodies will lose speed at the same proportional rate as lighter or smaller bodies.

During each physics tick, Godot will multiply the linear velocity of RigidBodies by 1.0 - combined_damp / physics_ticks_per_second. By default, bodies combine damp factors: combined_damp is the sum of the damp value of the body and this value or the area's value the body is in. See DampMode.

Warning: Godot's damping calculations are simulation tick rate dependent. Changing physics/common/physics_ticks_per_second may significantly change the outcomes and feel of your simulation. This is true for the entire range of damping values greater than 0. To get back to a similar feel, you also need to change your damp values. This needed change is not proportional and differs from case to case.

---

float physics/2d/default_gravity = 980.0 

The default gravity strength in 2D (in pixels per second squared).

Note: This property is only read when the project starts. To change the default gravity at runtime, use the following code sample:

```
# Set the default gravity strength to 980.
PhysicsServer2D.area_set_param(get_viewport().find_world_2d().space, PhysicsServer2D.AREA_PARAM_GRAVITY, 980)
```

```
// Set the default gravity strength to 980.
PhysicsServer2D.AreaSetParam(GetViewport().FindWorld2D().Space, PhysicsServer2D.AreaParameter.Gravity, 980);
```

---

Vector2 physics/2d/default_gravity_vector = Vector2(0, 1) 

The default gravity direction in 2D.

Note: This property is only read when the project starts. To change the default gravity vector at runtime, use the following code sample:

```
# Set the default gravity direction to `Vector2(0, 1)`.
PhysicsServer2D.area_set_param(get_viewport().find_world_2d().space, PhysicsServer2D.AREA_PARAM_GRAVITY_VECTOR, Vector2.DOWN)
```

```
// Set the default gravity direction to `Vector2(0, 1)`.
PhysicsServer2D.AreaSetParam(GetViewport().FindWorld2D().Space, PhysicsServer2D.AreaParameter.GravityVector, Vector2.Down)
```

---

float physics/2d/default_linear_damp = 0.1 

The default linear motion damping in 2D. Damping is used to gradually slow down physical objects over time. RigidBodies will fall back to this value when combining their own damping values and no area damping value is present.

Suggested values are in the range 0 to 30. At value 0 objects will keep moving with the same velocity. Greater values will stop the object faster. A value equal to or greater than the physics tick rate (physics/common/physics_ticks_per_second) will bring the object to a stop in one iteration.

Note: Godot damping calculations are velocity-dependent, meaning bodies moving faster will take a longer time to come to rest. They do not simulate inertia, friction, or air resistance. Therefore heavier or larger bodies will lose speed at the same proportional rate as lighter or smaller bodies.

During each physics tick, Godot will multiply the linear velocity of RigidBodies by 1.0 - combined_damp / physics_ticks_per_second, where combined_damp is the sum of the linear damp of the body and this value, or the area's value the body is in, assuming the body defaults to combine damp values. See DampMode.

Warning: Godot's damping calculations are simulation tick rate dependent. Changing physics/common/physics_ticks_per_second may significantly change the outcomes and feel of your simulation. This is true for the entire range of damping values greater than 0. To get back to a similar feel, you also need to change your damp values. This needed change is not proportional and differs from case to case.

---

String physics/2d/physics_engine = "DEFAULT" 

Sets which physics engine to use for 2D physics.

DEFAULT is currently equivalent to GodotPhysics2D, but may change in future releases. Select an explicit implementation if you want to ensure that your project stays on the same engine.

GodotPhysics2D is Godot's internal 2D physics engine.

Dummy is a 2D physics server that does nothing and returns only dummy values, effectively disabling all 2D physics functionality.

Third-party extensions and modules can add other physics engines to select with this setting.

---

bool physics/2d/run_on_separate_thread = false 

If true, the 2D physics server runs on a separate thread, making better use of multi-core CPUs. If false, the 2D physics server runs on the main thread. Running the physics server on a separate thread can increase performance, but restricts API access to only physics process.

---

float physics/2d/sleep_threshold_angular = 0.13962634 

Threshold angular velocity under which a 2D physics body will be considered inactive. See PhysicsServer2D.SPACE_PARAM_BODY_ANGULAR_VELOCITY_SLEEP_THRESHOLD.

---

float physics/2d/sleep_threshold_linear = 2.0 

Threshold linear velocity under which a 2D physics body will be considered inactive. See PhysicsServer2D.SPACE_PARAM_BODY_LINEAR_VELOCITY_SLEEP_THRESHOLD.

Note: Only supported when using GodotPhysics3D. This project setting is ignored when using Jolt Physics.

---

float physics/2d/solver/contact_max_allowed_penetration = 0.3 

Maximum distance a shape can penetrate another shape before it is considered a collision. See PhysicsServer2D.SPACE_PARAM_CONTACT_MAX_ALLOWED_PENETRATION.

Note: Only supported when using GodotPhysics3D. This project setting is ignored when using Jolt Physics.

---

float physics/2d/solver/contact_max_separation = 1.5 

Maximum distance a shape can be from another before they are considered separated and the contact is discarded. See PhysicsServer2D.SPACE_PARAM_CONTACT_MAX_SEPARATION.

---

float physics/2d/solver/contact_recycle_radius = 1.0 

Maximum distance a pair of bodies has to move before their collision status has to be recalculated. See PhysicsServer2D.SPACE_PARAM_CONTACT_RECYCLE_RADIUS.

---

float physics/2d/solver/default_constraint_bias = 0.2 

Default solver bias for all physics constraints. Defines how much bodies react to enforce constraints. See PhysicsServer2D.SPACE_PARAM_CONSTRAINT_DEFAULT_BIAS.

Individual constraints can have a specific bias value (see Joint2D.bias).

---

float physics/2d/solver/default_contact_bias = 0.8 

Default solver bias for all physics contacts. Defines how much bodies react to enforce contact separation. See PhysicsServer2D.SPACE_PARAM_CONTACT_DEFAULT_BIAS.

Individual shapes can have a specific bias value (see Shape2D.custom_solver_bias).

---

int physics/2d/solver/solver_iterations = 16 

Number of solver iterations for all contacts and constraints. The greater the number of iterations, the more accurate the collisions will be. However, a greater number of iterations requires more CPU power, which can decrease performance. See PhysicsServer2D.SPACE_PARAM_SOLVER_ITERATIONS.

---

float physics/2d/time_before_sleep = 0.5 

Time (in seconds) of inactivity before which a 2D physics body will put to sleep. See PhysicsServer2D.SPACE_PARAM_BODY_TIME_TO_SLEEP.

---

float physics/3d/default_angular_damp = 0.1 

The default rotational motion damping in 3D. Damping is used to gradually slow down physical objects over time. RigidBodies will fall back to this value when combining their own damping values and no area damping value is present.

Suggested values are in the range 0 to 30. At value 0 objects will keep moving with the same velocity. Greater values will stop the object faster. A value equal to or greater than the physics tick rate (physics/common/physics_ticks_per_second) will bring the object to a stop in one iteration.

Note: Godot damping calculations are velocity-dependent, meaning bodies moving faster will take a longer time to come to rest. They do not simulate inertia, friction, or air resistance. Therefore heavier or larger bodies will lose speed at the same proportional rate as lighter or smaller bodies.

During each physics tick, Godot will multiply the angular velocity of RigidBodies by 1.0 - combined_damp / physics_ticks_per_second. By default, bodies combine damp factors: combined_damp is the sum of the damp value of the body and this value or the area's value the body is in. See DampMode.

Warning: Godot's damping calculations are simulation tick rate dependent. Changing physics/common/physics_ticks_per_second may significantly change the outcomes and feel of your simulation. This is true for the entire range of damping values greater than 0. To get back to a similar feel, you also need to change your damp values. This needed change is not proportional and differs from case to case.

---

float physics/3d/default_gravity = 9.8 

The default gravity strength in 3D (in meters per second squared).

Note: This property is only read when the project starts. To change the default gravity at runtime, use the following code sample:

```
# Set the default gravity strength to 9.8.
PhysicsServer3D.area_set_param(get_viewport().find_world_3d().space, PhysicsServer3D.AREA_PARAM_GRAVITY, 9.8)
```

```
// Set the default gravity strength to 9.8.
PhysicsServer3D.AreaSetParam(GetViewport().FindWorld3D().Space, PhysicsServer3D.AreaParameter.Gravity, 9.8);
```

---

Vector3 physics/3d/default_gravity_vector = Vector3(0, -1, 0) 

The default gravity direction in 3D.

Note: This property is only read when the project starts. To change the default gravity vector at runtime, use the following code sample:

```
# Set the default gravity direction to `Vector3(0, -1, 0)`.
PhysicsServer3D.area_set_param(get_viewport().find_world_3d().space, PhysicsServer3D.AREA_PARAM_GRAVITY_VECTOR, Vector3.DOWN)
```

```
// Set the default gravity direction to `Vector3(0, -1, 0)`.
PhysicsServer3D.AreaSetParam(GetViewport().FindWorld3D().Space, PhysicsServer3D.AreaParameter.GravityVector, Vector3.Down)
```

---

float physics/3d/default_linear_damp = 0.1 

The default linear motion damping in 3D. Damping is used to gradually slow down physical objects over time. RigidBodies will fall back to this value when combining their own damping values and no area damping value is present.

Suggested values are in the range 0 to 30. At value 0 objects will keep moving with the same velocity. Greater values will stop the object faster. A value equal to or greater than the physics tick rate (physics/common/physics_ticks_per_second) will bring the object to a stop in one iteration.

Note: Godot damping calculations are velocity-dependent, meaning bodies moving faster will take a longer time to come to rest. They do not simulate inertia, friction, or air resistance. Therefore heavier or larger bodies will lose speed at the same proportional rate as lighter or smaller bodies.

During each physics tick, Godot will multiply the linear velocity of RigidBodies by 1.0 - combined_damp / physics_ticks_per_second. By default, bodies combine damp factors: combined_damp is the sum of the damp value of the body and this value or the area's value the body is in. See DampMode.

Warning: Godot's damping calculations are simulation tick rate dependent. Changing physics/common/physics_ticks_per_second may significantly change the outcomes and feel of your simulation. This is true for the entire range of damping values greater than 0. To get back to a similar feel, you also need to change your damp values. This needed change is not proportional and differs from case to case.

---

String physics/3d/physics_engine = "DEFAULT" 

Sets which physics engine to use for 3D physics.

DEFAULT is currently equivalent to GodotPhysics3D, but may change in future releases. Select an explicit implementation if you want to ensure that your project stays on the same engine.

GodotPhysics3D is Godot's internal 3D physics engine.

Jolt Physics is an alternative physics engine that is generally faster and more reliable than GodotPhysics3D. Jolt Physics is the default for projects created starting in Godot 4.6.

Dummy is a 3D physics server that does nothing and returns only dummy values, effectively disabling all 3D physics functionality.

Third-party extensions and modules can add other physics engines to select with this setting.

---

String physics/3d/physics_interpolation/scene_traversal = "DEFAULT" 

The approach used for 3D scene traversal when physics interpolation is enabled.

- DEFAULT: The default optimized method.
- Legacy: The previous reference method used for scene tree traversal, which is slower.
- Debug: Swaps between DEFAULT and Legacy methods on alternating frames, and provides logging information (which in turn makes it slower). Intended for debugging only; you should use the DEFAULT method in most cases.

---

bool physics/3d/run_on_separate_thread = false 

If true, the 3D physics server runs on a separate thread, making better use of multi-core CPUs. If false, the 3D physics server runs on the main thread. Running the physics server on a separate thread can increase performance, but restricts API access to only physics process.

Note: When physics/3d/physics_engine is set to Jolt Physics, enabling this setting will prevent the 3D physics server from being able to provide any context when reporting errors and warnings, and will instead always refer to nodes as .

---

float physics/3d/sleep_threshold_angular = 0.13962634 

Threshold angular velocity under which a 3D physics body will be considered inactive. See PhysicsServer3D.SPACE_PARAM_BODY_ANGULAR_VELOCITY_SLEEP_THRESHOLD.

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

float physics/3d/sleep_threshold_linear = 0.1 

Threshold linear velocity under which a 3D physics body will be considered inactive. See PhysicsServer3D.SPACE_PARAM_BODY_LINEAR_VELOCITY_SLEEP_THRESHOLD.

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

float physics/3d/solver/contact_max_allowed_penetration = 0.01 

Maximum distance a shape can penetrate another shape before it is considered a collision. See PhysicsServer3D.SPACE_PARAM_CONTACT_MAX_ALLOWED_PENETRATION.

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

float physics/3d/solver/contact_max_separation = 0.05 

Maximum distance a shape can be from another before they are considered separated and the contact is discarded. See PhysicsServer3D.SPACE_PARAM_CONTACT_MAX_SEPARATION.

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

float physics/3d/solver/contact_recycle_radius = 0.01 

Maximum distance a pair of bodies has to move before their collision status has to be recalculated. See PhysicsServer3D.SPACE_PARAM_CONTACT_RECYCLE_RADIUS.

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

float physics/3d/solver/default_contact_bias = 0.8 

Default solver bias for all physics contacts. Defines how much bodies react to enforce contact separation. See PhysicsServer3D.SPACE_PARAM_CONTACT_DEFAULT_BIAS.

Individual shapes can have a specific bias value (see Shape3D.custom_solver_bias).

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

int physics/3d/solver/solver_iterations = 16 

Number of solver iterations for all contacts and constraints. The greater the number of iterations, the more accurate the collisions will be. However, a greater number of iterations requires more CPU power, which can decrease performance. See PhysicsServer3D.SPACE_PARAM_SOLVER_ITERATIONS.

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

float physics/3d/time_before_sleep = 0.5 

Time (in seconds) of inactivity before which a 3D physics body will put to sleep. See PhysicsServer3D.SPACE_PARAM_BODY_TIME_TO_SLEEP.

Note: This project setting is only effective when using GodotPhysics3D. It has no effect when using Jolt Physics.

---

bool physics/common/enable_object_picking = true 

Enables Viewport.physics_object_picking on the root viewport.

---

int physics/common/max_physics_steps_per_frame = 8 

Controls the maximum number of physics steps that can be simulated each rendered frame. The default value is tuned to avoid situations where the framerate suddenly drops to a very low value beyond a certain amount of physics simulation. This occurs because the physics engine can't keep up with the expected simulation rate. In this case, the framerate will start dropping, but the engine is only allowed to simulate a certain number of physics steps per rendered frame. This snowballs into a situation where framerate keeps dropping until it reaches a very low framerate (typically 1-2 FPS) and is called the physics spiral of death.

However, the game will appear to slow down if the rendering FPS is less than 1 / max_physics_steps_per_frame of physics/common/physics_ticks_per_second. This occurs even if delta is consistently used in physics calculations. To avoid this, increase physics/common/max_physics_steps_per_frame if you have increased physics/common/physics_ticks_per_second significantly above its default value.

Note: This property is only read when the project starts. To change the maximum number of simulated physics steps per frame at runtime, set Engine.max_physics_steps_per_frame instead.

---

bool physics/common/physics_interpolation = false 

If true, the renderer will interpolate the transforms of objects (both physics and non-physics) between the last two transforms, so that smooth motion is seen even when physics ticks do not coincide with rendered frames. See also Node.reset_physics_interpolation().

Note: Although this is a global setting, finer control of individual branches of the SceneTree is possible using Node.physics_interpolation_mode.

Note: This property is only read when the project starts. To toggle physics interpolation at runtime, set SceneTree.physics_interpolation instead.

Note: Property physics/common/physics_jitter_fix is automatically disabled if physics/common/physics_interpolation is set to true, as the two methods are incompatible.

---

float physics/common/physics_jitter_fix = 0.5 

Controls how much physics ticks are synchronized with real time. For 0 or less, the ticks are synchronized. Such values are recommended for network games, where clock synchronization matters. Higher values cause higher deviation of in-game clock and real clock, but allows smoothing out framerate jitters. The default value of 0.5 should be good enough for most; values above 2 could cause the game to react to dropped frames with a noticeable delay and are not recommended.

Note: Jitter fix is automatically disabled at runtime when physics/common/physics_interpolation is enabled.

Note: When using a custom physics interpolation solution, the physics jitter fix should be disabled by setting physics/common/physics_jitter_fix to 0.0.

Note: This property is only read when the project starts. To change the physics jitter fix at runtime, set Engine.physics_jitter_fix instead.

---

int physics/common/physics_ticks_per_second = 60 

The number of fixed iterations per second. This controls how often physics simulation and the Node._physics_process() method are run.

CPU usage scales approximately with the physics tick rate. However, at very low tick rates (usually below 30), physics behavior can break down. Input can also become less responsive at low tick rates as there can be a gap between input being registered, and the response on the next physics tick. High tick rates give more accurate physics simulation, particularly for fast moving objects. For example, racing games may benefit from increasing the tick rate above the default 60.

See also application/run/max_fps.

Note: This property is only read when the project starts. To change the physics FPS at runtime, set Engine.physics_ticks_per_second instead.

Note: Only physics/common/max_physics_steps_per_frame physics ticks may be simulated per rendered frame at most. If more physics ticks have to be simulated per rendered frame to keep up with rendering, the project will appear to slow down (even if delta is used consistently in physics calculations). Therefore, it is recommended to also increase physics/common/max_physics_steps_per_frame if increasing physics/common/physics_ticks_per_second significantly above its default value.

Note: Consider enabling physics interpolation if you change physics/common/physics_ticks_per_second to a value that is not a multiple of 60. Using physics interpolation will avoid jittering when the monitor refresh rate and physics update rate don't exactly match.

---

float physics/jolt_physics_3d/collisions/active_edge_threshold = 0.87266463 

The maximum angle, in radians, between two adjacent triangles in a ConcavePolygonShape3D or HeightMapShape3D for which the edge between those triangles is considered inactive.

Collisions against an inactive edge will have its normal overridden to instead be the surface normal of the triangle. This can help alleviate ghost collisions.

Note: Setting this too high can result in objects not depenetrating properly.

Note: This applies to all shape queries, as well as physics bodies within the simulation.

Note: This does not apply when enabling Jolt's enhanced internal edge removal, which supersedes this.

---

float physics/jolt_physics_3d/collisions/collision_margin_fraction = 0.08 

The amount of collision margin to use for certain convex collision shapes, such as BoxShape3D, CylinderShape3D and ConvexPolygonShape3D, as a fraction of the shape's shortest axis, with Shape3D.margin as the upper bound. This is mainly used to speed up collision detection with convex shapes.

Note: Collision margins in Jolt do not add any extra size to the shape. Instead the shape is first shrunk by the margin and then expanded by the same amount, resulting in a shape with rounded corners.

Note: Setting this value too close to 0.0 may also negatively affect the accuracy of the collision detection with convex shapes.

---

int physics/jolt_physics_3d/joints/world_node = 0 

Which of the two nodes bound by a joint should represent the world when one of the two is omitted, as either Joint3D.node_a or Joint3D.node_b. This can be thought of as having the omitted node be a StaticBody3D at the joint's position. Joint limits are more easily expressed when Joint3D.node_a represents the world.

Note: In Godot Physics, only Joint3D.node_b can represent the world.

---

float physics/jolt_physics_3d/limits/max_angular_velocity = 47.12389 

The maximum angular velocity that a RigidBody3D can reach, in radians per second.

This is mainly used as a fail-safe, to prevent the simulation from exploding, as fast-moving objects colliding with complex physics structures can otherwise cause them to go out of control. Fast-moving objects can also cause a lot of stress on the collision detection system, which can slow down the simulation considerably.

---

int physics/jolt_physics_3d/limits/max_bodies = 10240 

The maximum number of PhysicsBody3D to support at the same time, awake or sleeping. When this limit is exceeded, an error is reported and anything past that point is undefined behavior.

Note: This limit also applies within the editor.

---

int physics/jolt_physics_3d/limits/max_body_pairs = 65536 

The maximum number of body pairs to allow processing of. When this limit is exceeded, a warning is reported and collisions will randomly be ignored while bodies pass through each other.

---

int physics/jolt_physics_3d/limits/max_contact_constraints = 20480 

The maximum number of contact constraints to allow processing of. When this limit is exceeded, a warning is reported and collisions will randomly be ignored while bodies pass through each other.

---

float physics/jolt_physics_3d/limits/max_linear_velocity = 500.0 

The maximum linear velocity that a RigidBody3D can reach, in meters per second.

This is mainly used as a fail-safe, to prevent the simulation from exploding, as fast-moving objects colliding with complex physics structures can otherwise cause them to go out of control. Fast-moving objects can also cause a lot of stress on the collision detection system, which can slow down the simulation considerably.

---

int physics/jolt_physics_3d/limits/temporary_memory_buffer_size = 32 

The amount of memory to pre-allocate for the stack allocator used within Jolt, in MiB. This allocator is used within the physics step to store things that are only needed during it, like which bodies are in contact, how they form islands and the data needed to solve the contacts.

---

float physics/jolt_physics_3d/limits/world_boundary_shape_size = 2000.0 

The size of WorldBoundaryShape3D boundaries, for all three dimensions. The plane is effectively centered within a box of this size, and anything outside of the box will not collide with it. This is necessary as WorldBoundaryShape3D is not unbounded when using Jolt, in order to prevent precision issues.

Note: Setting this value too high can make collision detection less accurate.

Note: Collisions against the effective edges of a WorldBoundaryShape3D will be inconsistent.

---

float physics/jolt_physics_3d/motion_queries/recovery_amount = 0.4 

Fraction of the total penetration to depenetrate per iteration during motion queries.

Note: This affects methods CharacterBody3D.move_and_slide(), PhysicsBody3D.move_and_collide(), PhysicsBody3D.test_move() and PhysicsServer3D.body_test_motion().

---

int physics/jolt_physics_3d/motion_queries/recovery_iterations = 4 

The number of iterations to run when depenetrating during motion queries.

Note: This affects methods CharacterBody3D.move_and_slide(), PhysicsBody3D.move_and_collide(), PhysicsBody3D.test_move() and PhysicsServer3D.body_test_motion().

---

bool physics/jolt_physics_3d/motion_queries/use_enhanced_internal_edge_removal = true 

If true, enables Jolt's enhanced internal edge removal during motion queries. This can help alleviate ghost collisions, but only with edges within a single body, meaning edges between separate bodies can still cause ghost collisions.

Note: This affects methods CharacterBody3D.move_and_slide(), PhysicsBody3D.move_and_collide(), PhysicsBody3D.test_move() and PhysicsServer3D.body_test_motion().

---

bool physics/jolt_physics_3d/queries/enable_ray_cast_face_index = false 

If true, populates the face_index field in the results of PhysicsDirectSpaceState3D.intersect_ray(), also accessed through RayCast3D.get_collision_face_index(). If false, the face_index field will be left at its default value of -1.

Note: Enabling this setting will increase Jolt's memory usage for ConcavePolygonShape3D by around 25%.

---

bool physics/jolt_physics_3d/queries/use_enhanced_internal_edge_removal = false 

If true, enables Jolt's enhanced internal edge removal during shape queries. This can help alleviate ghost collisions when using shape queries for things like character movement, but only with edges within a single body, meaning edges between separate bodies can still cause ghost collisions.

Note: This affects methods PhysicsDirectSpaceState3D.cast_motion(), PhysicsDirectSpaceState3D.collide_shape(), PhysicsDirectSpaceState3D.get_rest_info() and PhysicsDirectSpaceState3D.intersect_shape().

Note: Enabling this setting can cause certain shapes to be culled from the results entirely, but you will get at least one intersection per body.

---

bool physics/jolt_physics_3d/simulation/allow_sleep = true 

If true, RigidBody3D nodes are allowed to go to sleep if their velocity is below the threshold defined in physics/jolt_physics_3d/simulation/sleep_velocity_threshold for the duration set in physics/jolt_physics_3d/simulation/sleep_time_threshold. This can improve physics simulation performance when there are non-moving RigidBody3D nodes, at the cost of some nodes possibly failing to wake up in certain scenarios. Consider disabling this temporarily to troubleshoot RigidBody3D nodes not moving when they should.

---

float physics/jolt_physics_3d/simulation/baumgarte_stabilization_factor = 0.2 

How much of the position error of a RigidBody3D to fix during a physics step, where 0.0 is none and 1.0 is the full amount. This affects things like how quickly bodies depenetrate.

Note: Setting this value too high can make RigidBody3D nodes unstable.

---

float physics/jolt_physics_3d/simulation/body_pair_contact_cache_angle_threshold = 0.034906585 

The maximum relative angle by which a body pair can move and still reuse the collision results from the previous physics step, in radians.

---

float physics/jolt_physics_3d/simulation/body_pair_contact_cache_distance_threshold = 0.001 

The maximum relative distance by which a body pair can move and still reuse the collision results from the previous physics step, in meters.

---

bool physics/jolt_physics_3d/simulation/body_pair_contact_cache_enabled = true 

If true, enables the body pair contact cache, which removes the need for potentially expensive collision detection when the relative orientation between two bodies hasn't changed much.

---

float physics/jolt_physics_3d/simulation/bounce_velocity_threshold = 1.0 

The minimum velocity needed before a collision can be bouncy, in meters per second.

---

float physics/jolt_physics_3d/simulation/continuous_cd_max_penetration = 0.25 

Fraction of a body's inner radius that may penetrate another body while using continuous collision detection.

---

float physics/jolt_physics_3d/simulation/continuous_cd_movement_threshold = 0.75 

Fraction of a body's inner radius that the body must move per step to make use of continuous collision detection.

---

bool physics/jolt_physics_3d/simulation/generate_all_kinematic_contacts = false 

If true, a RigidBody3D frozen with RigidBody3D.FREEZE_MODE_KINEMATIC is able to collide with other kinematic and static bodies, and therefore generate contacts for them.

Note: This setting can come at a heavy CPU and memory cost if you allow many/large frozen kinematic bodies with a non-zero RigidBody3D.max_contacts_reported to overlap with complex static geometry, such as ConcavePolygonShape3D or HeightMapShape3D.

---

float physics/jolt_physics_3d/simulation/penetration_slop = 0.02 

How much bodies are allowed to penetrate each other, in meters.

---

int physics/jolt_physics_3d/simulation/position_steps = 2 

Number of solver position iterations. The greater the number of iterations, the more accurate the simulation will be, at the cost of CPU performance.

---

float physics/jolt_physics_3d/simulation/sleep_time_threshold = 0.5 

Time in seconds a RigidBody3D will spend below the sleep velocity threshold before going to sleep.

---

float physics/jolt_physics_3d/simulation/sleep_velocity_threshold = 0.03 

The linear velocity of specific points on the bounding box of a RigidBody3D, below which it can be put to sleep, in meters per second. These points help capture both the linear and angular motion of a RigidBody3D.

---

float physics/jolt_physics_3d/simulation/soft_body_point_radius = 0.01 

How big the points of a SoftBody3D are, in meters. A higher value can prevent behavior such as cloth laying perfectly flush against other surfaces and causing Z-fighting.

---

float physics/jolt_physics_3d/simulation/speculative_contact_distance = 0.02 

Radius around physics bodies, inside which speculative contact points will be detected, in meters. This is mainly used to prevent tunneling/penetration for RigidBody3D nodes during simulation.

Note: Setting this too high may result in ghost collisions, as speculative contacts are based on the closest points during the collision detection step which may not be the actual closest points by the time the two bodies hit.

---

bool physics/jolt_physics_3d/simulation/use_enhanced_internal_edge_removal = true 

If true, enables Jolt's enhanced internal edge removal for RigidBody3D. This can help alleviate ghost collisions when, for example, a RigidBody3D collides with the edges of two perfectly joined BoxShape3D. The removal only applies to edges internal to a single body, meaning edges between separate bodies can still cause ghost collisions.

---

int physics/jolt_physics_3d/simulation/velocity_steps = 10 

Number of solver velocity iterations. The greater the number of iterations, the more accurate the simulation will be, at the cost of CPU performance.

Note: This needs to be at least 2 in order for friction to work, as friction is applied using the non-penetration impulse from the previous iteration.

---

int rendering/2d/batching/item_buffer_size = 16384 

Maximum number of canvas item commands that can be batched into a single draw call.

---

int rendering/2d/batching/uniform_set_cache_size = 4096 

Maximum number of uniform sets that will be cached by the 2D renderer when batching draw calls.

Note: Increasing this value can improve performance if the project renders many unique sprite textures every frame.

---

int rendering/2d/sdf/oversize = 1 

Controls how much of the original viewport size should be covered by the 2D signed distance field. This SDF can be sampled in CanvasItem shaders and is used for GPUParticles2D collision. Higher values allow portions of occluders located outside the viewport to still be taken into account in the generated signed distance field, at the cost of performance. If you notice particles falling through LightOccluder2Ds as the occluders leave the viewport, increase this setting.

The percentage specified is added on each axis and on both sides. For example, with the default setting of 120%, the signed distance field will cover 20% of the viewport's size outside the viewport on each side (top, right, bottom, left).

Note: This property is only read when the project starts. To change the 2D SDF oversizing percentage at runtime, use RenderingServer.viewport_set_sdf_oversize_and_scale() instead.

---

int rendering/2d/sdf/scale = 1 

The resolution scale to use for the 2D signed distance field. Higher values lead to a more precise and more stable signed distance field as the camera moves, at the cost of performance. The default value (50%) renders at half the resolution of the viewport size on each axis, which means the SDF is generated with 25% of the viewport's pixel count.

Note: This property is only read when the project starts. To change the 2D SDF resolution scale at runtime, use RenderingServer.viewport_set_sdf_oversize_and_scale() instead.

---

int rendering/2d/shadow_atlas/size = 2048 

The size of the 2D shadow atlas in pixels. Higher values result in more precise Light2D shadows, at the cost of performance and video memory usage. The specified value is rounded up to the nearest power of 2.

Note: This property is only read when the project starts. To change the 2D shadow atlas size at runtime, use RenderingServer.canvas_set_shadow_texture_size() instead.

---

bool rendering/2d/snap/snap_2d_transforms_to_pixel = false 

If true, CanvasItem nodes will internally snap to full pixels. Useful for low-resolution pixel art games. Their position can still be sub-pixel, but the decimals will not have effect as the position is rounded. This can lead to a crisper appearance at the cost of less smooth movement, especially when Camera2D smoothing is enabled.

Note: This property is only read when the project starts. To toggle 2D transform snapping at runtime, use RenderingServer.viewport_set_snap_2d_transforms_to_pixel() on the root Viewport instead.

Note: Control nodes are snapped to the nearest pixel by default. This is controlled by gui/common/snap_controls_to_pixels.

Note: It is not recommended to use this setting together with rendering/2d/snap/snap_2d_vertices_to_pixel, as movement may appear even less smooth. Prefer only enabling this setting instead.

---

bool rendering/2d/snap/snap_2d_vertices_to_pixel = false 

If true, vertices of CanvasItem nodes will snap to full pixels. Useful for low-resolution pixel art games. Only affects the final vertex positions, not the transforms. This can lead to a crisper appearance at the cost of less smooth movement, especially when Camera2D smoothing is enabled.

Note: This property is only read when the project starts. To toggle 2D vertex snapping at runtime, use RenderingServer.viewport_set_snap_2d_vertices_to_pixel() on the root Viewport instead.

Note: Control nodes are snapped to the nearest pixel by default. This is controlled by gui/common/snap_controls_to_pixels.

Note: It is not recommended to use this setting together with rendering/2d/snap/snap_2d_transforms_to_pixel, as movement may appear even less smooth. Prefer only enabling that setting instead.

---

int rendering/anti_aliasing/quality/msaa_2d = 0 

Sets the number of multisample antialiasing (MSAA) samples to use for 2D/Canvas rendering (as a power of two). MSAA is used to reduce aliasing around the edges of polygons. A higher MSAA value results in smoother edges but can be significantly slower on some hardware, especially integrated graphics due to their limited memory bandwidth. This has no effect on shader-induced aliasing or texture aliasing.

Note: MSAA is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: This property is only read when the project starts. To set the number of 2D MSAA samples at runtime, set Viewport.msaa_2d or use RenderingServer.viewport_set_msaa_2d().

---

int rendering/anti_aliasing/quality/msaa_3d = 0 

Sets the number of multisample antialiasing (MSAA) samples to use for 3D rendering (as a power of two). MSAA is used to reduce aliasing around the edges of polygons. A higher MSAA value results in smoother edges but can be significantly slower on some hardware, especially integrated graphics due to their limited memory bandwidth. See also rendering/scaling_3d/mode for supersampling, which provides higher quality but is much more expensive. This has no effect on shader-induced aliasing or texture aliasing.

Note: This property is only read when the project starts. To set the number of 3D MSAA samples at runtime, set Viewport.msaa_3d or use RenderingServer.viewport_set_msaa_3d().

---

int rendering/anti_aliasing/quality/screen_space_aa = 0 

Sets the screen-space antialiasing mode for the default screen Viewport. Screen-space antialiasing works by selectively blurring edges in a post-process shader. It differs from MSAA which takes multiple coverage samples while rendering objects. Screen-space AA methods are typically faster than MSAA and will smooth out specular aliasing, but tend to make scenes appear blurry. The blurriness is partially counteracted by automatically using a negative mipmap LOD bias (see rendering/textures/default_filters/texture_mipmap_bias).

Another way to combat specular aliasing is to enable rendering/anti_aliasing/screen_space_roughness_limiter/enabled.

Note: Screen-space antialiasing is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: This property is only read when the project starts. To set the screen-space antialiasing mode at runtime, set Viewport.screen_space_aa on the root Viewport instead, or use RenderingServer.viewport_set_screen_space_aa().

---

float rendering/anti_aliasing/quality/smaa_edge_detection_threshold = 0.05 

Sets the sensitivity to edges when using SMAA for antialiasing. Lower values will catch more edges, at a potentially higher performance cost.

Note: This property is only read when the project starts. There is currently no way to change this setting at run-time.

---

bool rendering/anti_aliasing/quality/use_debanding = false 

If true, uses a fast dithering filter just before transforming floating point color values to integer color values to make banding significantly less visible. Debanding is applied at different steps of the rendering process depending on the rendering method and rendering/viewport/hdr_2d setting.

In some cases, debanding may introduce a slightly noticeable dithering pattern. It's recommended to enable debanding only when actually needed since the dithering pattern will make lossless-compressed screenshots larger.

Note: This property is only read when the project starts and configures RenderingServer.material_set_use_debanding() and Viewport.use_debanding of the root Viewport. When rendering/viewport/hdr_2d is disabled, you should additionally set the Viewport.use_debanding of other viewports in your project. To set debanding at run-time, the property that should be set depends on the renderer: Forward+ only uses Viewport.use_debanding and Mobile uses both RenderingServer.material_set_use_debanding() and Viewport.use_debanding.

---

bool rendering/anti_aliasing/quality/use_taa = false 

Enables temporal antialiasing for the default screen Viewport. TAA works by jittering the camera and accumulating the images of the last rendered frames, motion vector rendering is used to account for camera and object motion. Enabling TAA can make the image blurrier, which is partially counteracted by automatically using a negative mipmap LOD bias (see rendering/textures/default_filters/texture_mipmap_bias).

Note: The implementation is not complete yet. Some visual instances such as particles and skinned meshes may show ghosting artifacts in motion.

Note: TAA is only supported in the Forward+ rendering method, not Mobile or Compatibility.

Note: This property is only read when the project starts. To set TAA at runtime, set Viewport.use_taa on the root Viewport instead, or use RenderingServer.viewport_set_use_taa().

---

float rendering/anti_aliasing/screen_space_roughness_limiter/amount = 0.25 

Note: This property is only read when the project starts. To control the screen-space roughness limiter at runtime, call RenderingServer.screen_space_roughness_limiter_set_active() instead.

---

bool rendering/anti_aliasing/screen_space_roughness_limiter/enabled = true 

If true, enables a spatial filter to limit roughness in areas with high-frequency detail. This can help reduce specular aliasing to an extent, though not as much as enabling rendering/anti_aliasing/quality/use_taa. This filter has a small performance cost, so consider disabling it if it doesn't benefit your scene noticeably.

Note: The screen-space roughness limiter is only supported in the Forward+ and Mobile rendering methods, not Compatibility.

Note: This property is only read when the project starts. To control the screen-space roughness limiter at runtime, call RenderingServer.screen_space_roughness_limiter_set_active() instead.

---

float rendering/anti_aliasing/screen_space_roughness_limiter/limit = 0.18 

Note: This property is only read when the project starts. To control the screen-space roughness limiter at runtime, call RenderingServer.screen_space_roughness_limiter_set_active() instead.

---

int rendering/camera/depth_of_field/depth_of_field_bokeh_quality = 1 

Sets the quality of the depth of field effect. Higher quality takes more samples, which is slower but looks smoother.

---

int rendering/camera/depth_of_field/depth_of_field_bokeh_shape = 1 

Sets the depth of field shape. Can be Box, Hexagon, or Circle. Box is the fastest. Circle is the most realistic, but also the most expensive to compute.

---

bool rendering/camera/depth_of_field/depth_of_field_use_jitter = false 

If true, jitters DOF samples to make effect slightly blurrier and hide lines created from low sample rates. This can result in a slightly grainy appearance when used with a low number of samples.

---

String rendering/driver/depth_prepass/disable_for_vendors = "PowerVR,Mali,Adreno,Apple" 

Disables rendering/driver/depth_prepass/enable conditionally for certain vendors. By default, disables the depth prepass for mobile devices as mobile devices do not benefit from the depth prepass due to their unique architecture.

---

bool rendering/driver/depth_prepass/enable = true 

If true, performs a previous depth pass before rendering 3D materials. This increases performance significantly in scenes with high overdraw, when complex materials and lighting are used. However, in scenes with few occluded surfaces, the depth prepass may reduce performance. If your game is viewed from a fixed angle that makes it easy to avoid overdraw (such as top-down or side-scrolling perspective), consider disabling the depth prepass to improve performance. This setting can be changed at run-time to optimize performance depending on the scene currently being viewed.

Note: Depth prepass is only supported when using the Forward+ or Compatibility rendering method. When using the Mobile rendering method, there is no depth prepass performed.

---

int rendering/driver/threads/thread_model = 1 

Experimental: This setting has several known bugs which can lead to crashing, especially when using particles or resizing the window. Not recommended for use in production at this stage.

The thread model to use for rendering. Rendering on a thread may improve performance, but synchronizing to the main thread can cause a bit more jitter.

---

Color rendering/environment/defaults/default_clear_color = Color(0.3, 0.3, 0.3, 1) 

Default background clear color. Overridable per Viewport using its Environment. See Environment.background_mode and Environment.background_color in particular. To change this default color programmatically, use RenderingServer.set_default_clear_color().

---

String rendering/environment/defaults/default_environment = "" 

Environment that will be used as a fallback environment in case a scene does not specify its own environment. The default environment is loaded in at scene load time regardless of whether you have set an environment or not. If you do not rely on the fallback environment, you do not need to set this property.

---

bool rendering/environment/fog/use_legacy_blending = false 

Enables legacy fog blending behavior from version 4.5 and earlier. This is intended for users who are developing on pre-4.6 versions and want to upgrade to 4.6 with the smallest possible change to their visuals.

---

int rendering/environment/glow/upscale_mode = 1 

Sets how the glow effect is upscaled before being copied onto the screen. Linear is faster, but looks blocky. Bicubic is slower but looks smooth.

Note: rendering/environment/glow/upscale_mode is only effective when using the Forward+ or Mobile rendering methods, as Compatibility uses a different glow implementation.

---

int rendering/environment/glow/upscale_mode.mobile = 0 

Lower-end override for rendering/environment/glow/upscale_mode on mobile devices, due to performance concerns or driver support.

---

bool rendering/environment/screen_space_reflection/half_size = true 

If true, screen-space reflections will be rendered at half size and then upscaled before being added to the scene. This is faster but may look pixelated or cause flickering. If false, screen-space reflections will be rendered at full size.

---

float rendering/environment/ssao/adaptive_target = 0.5 

Quality target to use when rendering/environment/ssao/quality is set to Ultra. A value of 0.0 provides a quality and speed similar to Medium while a value of 1.0 provides much higher quality than any of the other settings at the cost of performance.

---

int rendering/environment/ssao/blur_passes = 2 

Number of blur passes to use when computing screen-space ambient occlusion. A higher number will result in a smoother look, but will be slower to compute and will have less high-frequency detail.

---

float rendering/environment/ssao/fadeout_from = 50.0 

Distance at which the screen-space ambient occlusion effect starts to fade out. Use this hide ambient occlusion from far away.

---

float rendering/environment/ssao/fadeout_to = 300.0 

Distance at which the screen-space ambient occlusion is fully faded out. Use this hide ambient occlusion from far away.

---

bool rendering/environment/ssao/half_size = true 

If true, screen-space ambient occlusion will be rendered at half size and then upscaled before being added to the scene. This is significantly faster but may miss small details. If false, screen-space ambient occlusion will be rendered at full size.

---

int rendering/environment/ssao/quality = 2 

Sets the quality of the screen-space ambient occlusion effect. Higher values take more samples and so will result in better quality, at the cost of performance. Setting to Ultra will use the rendering/environment/ssao/adaptive_target setting.

---

float rendering/environment/ssil/adaptive_target = 0.5 

Quality target to use when rendering/environment/ssil/quality is set to Ultra. A value of 0.0 provides a quality and speed similar to Medium while a value of 1.0 provides much higher quality than any of the other settings at the cost of performance. When using the adaptive target, the performance cost scales with the complexity of the scene.

---

int rendering/environment/ssil/blur_passes = 4 

Number of blur passes to use when computing screen-space indirect lighting. A higher number will result in a smoother look, but will be slower to compute and will have less high-frequency detail.

---

float rendering/environment/ssil/fadeout_from = 50.0 

Distance at which the screen-space indirect lighting effect starts to fade out. Use this to hide screen-space indirect lighting from far away.

---

float rendering/environment/ssil/fadeout_to = 300.0 

Distance at which the screen-space indirect lighting is fully faded out. Use this to hide screen-space indirect lighting from far away.

---

bool rendering/environment/ssil/half_size = true 

If true, screen-space indirect lighting will be rendered at half size and then upscaled before being added to the scene. This is significantly faster but may miss small details and may result in some objects appearing to glow at their edges.

---

int rendering/environment/ssil/quality = 2 

Sets the quality of the screen-space indirect lighting effect. Higher values take more samples and so will result in better quality, at the cost of performance. Setting to Ultra will use the rendering/environment/ssil/adaptive_target setting.

---

float rendering/environment/subsurface_scattering/subsurface_scattering_depth_scale = 0.01 

Scales the depth over which the subsurface scattering effect is applied. A high value may allow light to scatter into a part of the mesh or another mesh that is close in screen space but far in depth. See also rendering/environment/subsurface_scattering/subsurface_scattering_scale.

Note: This property is only read when the project starts. To set the subsurface scattering depth scale at runtime, call RenderingServer.sub_surface_scattering_set_scale() instead.

---

int rendering/environment/subsurface_scattering/subsurface_scattering_quality = 1 

Sets the quality of the subsurface scattering effect. Higher values are slower but look nicer. This affects the rendering of materials that have BaseMaterial3D.subsurf_scatter_enabled set to true, along with ShaderMaterials that set SSS_STRENGTH.

Note: This property is only read when the project starts. To set the subsurface scattering quality at runtime, call RenderingServer.sub_surface_scattering_set_quality() instead.

---

float rendering/environment/subsurface_scattering/subsurface_scattering_scale = 0.05 

Scales the distance over which samples are taken for subsurface scattering effect. Changing this does not impact performance, but higher values will result in significant artifacts as the samples will become obviously spread out. A lower value results in a smaller spread of scattered light. See also rendering/environment/subsurface_scattering/subsurface_scattering_depth_scale.

Note: This property is only read when the project starts. To set the subsurface scattering scale at runtime, call RenderingServer.sub_surface_scattering_set_scale() instead.

---

int rendering/environment/volumetric_fog/use_filter = 1 

Enables filtering of the volumetric fog effect prior to integration. This substantially blurs the fog which reduces fine details but also smooths out harsh edges and aliasing artifacts. Disable when more detail is required.

---

int rendering/environment/volumetric_fog/volume_depth = 64 

Number of slices to use along the depth of the froxel buffer for volumetric fog. A lower number will be more efficient but may result in artifacts appearing during camera movement. See also Environment.volumetric_fog_length.

---

int rendering/environment/volumetric_fog/volume_size = 64 

Base size used to determine size of froxel buffer in the camera X-axis and Y-axis. The final size is scaled by the aspect ratio of the screen, so actual values may differ from what is set. Set a larger size for more detailed fog, set a smaller size for better performance.

---

String rendering/gl_compatibility/driver = "opengl3" 

Sets the driver to be used by the renderer when using the Compatibility renderer. Editing this property has no effect in the default configuration, as first-party platforms each have platform-specific overrides. Use those overrides to configure the driver for each platform.

This can be overridden using the --rendering-driver  command line argument.

Supported values are:

- opengl3, OpenGL 3.3 on desktop platforms, OpenGL ES 3.0 on mobile platforms, WebGL 2.0 on web.
- opengl3_angle, OpenGL ES 3.0 using the ANGLE compatibility layer, supported on macOS (over native OpenGL) and Windows (over Direct3D 11).
- opengl3_es, OpenGL ES 3.0 on Linux/BSD.

Note: The availability of these options depends on whether the engine was compiled with support for them (determined by SCons options opengl3 and angle_libs).

Note: The actual rendering driver may be automatically changed by the engine as a result of a fallback, or a user-specified command line argument. To get the actual rendering driver that is used at runtime, use RenderingServer.get_current_rendering_driver_name() instead of reading this project setting's value.

---

String rendering/gl_compatibility/driver.android = "opengl3" 

Android override for rendering/gl_compatibility/driver.

Only one option is supported:

- opengl3, OpenGL ES 3.0 from native drivers.

---

String rendering/gl_compatibility/driver.ios = "opengl3" 

iOS override for rendering/gl_compatibility/driver.

Only one option is supported:

- opengl3, OpenGL ES 3.0 from native drivers.

---

String rendering/gl_compatibility/driver.linuxbsd = "opengl3" 

LinuxBSD override for rendering/gl_compatibility/driver.

Two options are supported:

- opengl3 (default), OpenGL 3.3 from native drivers.
- opengl3_es, OpenGL ES 3.0 from native drivers. If rendering/gl_compatibility/fallback_to_gles is enabled, this is used as a fallback if OpenGL 3.3 is not supported.

---

String rendering/gl_compatibility/driver.macos = "opengl3" 

macOS override for rendering/gl_compatibility/driver.

Two options are supported:

- opengl3 (default), OpenGL 3.3 from native drivers. If rendering/gl_compatibility/fallback_to_native is enabled, this is used as a fallback if ANGLE is configured as the preferred driver but not supported.
- opengl3_angle, OpenGL ES 3.0 using the ANGLE compatibility layer over native OpenGL drivers. If rendering/gl_compatibility/fallback_to_angle is enabled, this is used as a fallback if OpenGL 3.3 is not supported.

---

String rendering/gl_compatibility/driver.web = "opengl3" 

Web override for rendering/gl_compatibility/driver.

Only one option is supported:

- opengl3, WebGL 2.0. The underlying native API depends on the target OS, browser, and browser configuration.

---

String rendering/gl_compatibility/driver.windows = "opengl3" 

Windows override for rendering/gl_compatibility/driver.

Two options are supported:

- opengl3 (default), OpenGL 3.3 from native drivers. If rendering/gl_compatibility/fallback_to_native is enabled, this is used as a fallback if ANGLE is configured as the preferred driver but not supported.
- opengl3_angle, OpenGL ES 3.0 using the ANGLE compatibility layer over native Direct3D 11 drivers. If rendering/gl_compatibility/fallback_to_angle is enabled, this is used as a fallback if OpenGL 3.3 is not supported. By default, ANGLE is used as the default driver for some devices listed in rendering/gl_compatibility/force_angle_on_devices.

---

bool rendering/gl_compatibility/fallback_to_angle = true 

If true, the Compatibility renderer will fall back to ANGLE if native OpenGL is not supported or the device is listed in rendering/gl_compatibility/force_angle_on_devices.

Note: This setting is implemented only on Windows.

---

bool rendering/gl_compatibility/fallback_to_gles = true 

If true, the Compatibility renderer will fall back to OpenGLES if desktop OpenGL is not supported.

Note: This setting is implemented only on Linux/X11.

---

bool rendering/gl_compatibility/fallback_to_native = true 

If true, the Compatibility renderer will fall back to native OpenGL if ANGLE is not supported, or ANGLE dynamic libraries aren't found.

Note: This setting is implemented on macOS and Windows.

---

Array rendering/gl_compatibility/force_angle_on_devices 

An Array of devices which should always use the ANGLE renderer.

Each entry is a Dictionary with the following keys: vendor and name. name can be set to * to add all devices with the specified vendor.

Note: This setting is implemented only on Windows.

---

int rendering/gl_compatibility/item_buffer_size = 16384 

Maximum number of canvas items commands that can be drawn in a single viewport update. If more render commands are issued they will be ignored. Decreasing this limit may improve performance on bandwidth limited devices. Increase this limit if you find that not all objects are being drawn in a frame.

---

bool rendering/gl_compatibility/nvidia_disable_threaded_optimization = true 

If true, disables the threaded optimization feature from the NVIDIA drivers, which are known to cause stuttering in most OpenGL applications.

Note: This setting only works on Windows, as threaded optimization is disabled by default on other platforms.

---

bool rendering/global_illumination/gi/use_half_resolution = false 

If true, renders VoxelGI and SDFGI (Environment.sdfgi_enabled) buffers at halved resolution (e.g. 960×540 when the viewport size is 1920×1080). This improves performance significantly when VoxelGI or SDFGI is enabled, at the cost of artifacts that may be visible on polygon edges. The loss in quality becomes less noticeable as the viewport resolution increases. LightmapGI rendering is not affected by this setting.

Note: This property is only read when the project starts. To set half-resolution GI at run-time, call RenderingServer.gi_set_use_half_resolution() instead.

---

int rendering/global_illumination/sdfgi/frames_to_converge = 5 

The number of frames to use for converging signed distance field global illumination. Higher values lead to a less noisy result, at the cost of taking a longer time to fully converge. This means the scene's global illumination will be too dark for a longer period of time, especially when the camera moves fast. The actual convergence speed depends on rendered framerate. For example, with the default setting of 30 frames, rendering at 60 FPS will make SDFGI fully converge after 0.5 seconds. See also rendering/global_illumination/sdfgi/frames_to_update_lights and rendering/global_illumination/sdfgi/probe_ray_count.

Note: This property is only read when the project starts. To control SDFGI convergence speed at runtime, call RenderingServer.environment_set_sdfgi_frames_to_converge() instead.

---

int rendering/global_illumination/sdfgi/frames_to_update_lights = 2 

The number of frames over which dynamic lights should be updated in signed distance field global illumination. Higher values take more time to update indirect lighting coming from dynamic lights, but result in better performance when many dynamic lights are present. See also rendering/global_illumination/sdfgi/frames_to_converge and rendering/global_illumination/sdfgi/probe_ray_count.

Note: This only affects Light3D nodes whose Light3D.light_bake_mode is Light3D.BAKE_DYNAMIC (which is the default). Consider making non-moving lights use the Light3D.BAKE_STATIC bake mode to improve performance.

Note: This property is only read when the project starts. To control SDFGI light update speed at runtime, call RenderingServer.environment_set_sdfgi_frames_to_update_light() instead.

---

int rendering/global_illumination/sdfgi/probe_ray_count = 1 

The number of rays to throw per frame when computing signed distance field global illumination. Higher values lead to a less noisy result, at the cost of performance. See also rendering/global_illumination/sdfgi/frames_to_converge and rendering/global_illumination/sdfgi/frames_to_update_lights.

Note: This property is only read when the project starts. To control SDFGI quality at runtime, call RenderingServer.environment_set_sdfgi_ray_count() instead.

---

int rendering/global_illumination/voxel_gi/quality = 0 

The VoxelGI quality to use. High quality leads to more precise lighting and better reflections, but is slower to render. This setting does not affect the baked data and doesn't require baking the VoxelGI again to apply.

Note: This property is only read when the project starts. To control VoxelGI quality at runtime, call RenderingServer.voxel_gi_set_quality() instead.

---

int rendering/lightmapping/bake_performance/max_rays_per_pass = 4 

The maximum number of rays that can be thrown per pass when baking lightmaps with LightmapGI. Depending on the scene, adjusting this value may result in higher GPU utilization when baking lightmaps, leading to faster bake times.

Note: Using a value that is too high for your system can cause crashes due to the GPU being unresponsive for long periods of time, and the graphics driver being reset by the OS.

---

int rendering/lightmapping/bake_performance/max_rays_per_probe_pass = 64 

The maximum number of rays that can be thrown per pass when baking dynamic object lighting in LightmapProbes with LightmapGI. Depending on the scene, adjusting this value may result in higher GPU utilization when baking lightmaps, leading to faster bake times.

Note: Using a value that is too high for your system can cause crashes due to the GPU being unresponsive for long periods of time, and the graphics driver being reset by the OS.

---

int rendering/lightmapping/bake_performance/max_transparency_rays = 8 

The maximum number of retry rays that can be thrown per pass when hitting a transparent surface when baking lightmaps with LightmapGI. Depending on the scene, reducing this value may lead to faster bake times.

Note: Using a value that is too high for your system can cause crashes due to the GPU being unresponsive for long periods of time, and the graphics driver being reset by the OS.

---

int rendering/lightmapping/bake_performance/region_size = 512 

The region size to use when baking lightmaps with LightmapGI. The specified value is rounded up to the nearest power of 2.

Note: Using a value that is too high for your system can cause crashes due to the GPU being unresponsive for long periods of time, and the graphics driver being reset by the OS.

---

int rendering/lightmapping/bake_quality/high_quality_probe_ray_count = 512 

The number of rays to use for baking dynamic object lighting in LightmapProbes when LightmapGI.quality is LightmapGI.BAKE_QUALITY_HIGH.

---

int rendering/lightmapping/bake_quality/high_quality_ray_count = 512 

The number of rays to use for baking lightmaps with LightmapGI when LightmapGI.quality is LightmapGI.BAKE_QUALITY_HIGH.

---

int rendering/lightmapping/bake_quality/low_quality_probe_ray_count = 64 

The number of rays to use for baking dynamic object lighting in LightmapProbes when LightmapGI.quality is LightmapGI.BAKE_QUALITY_LOW.

---

int rendering/lightmapping/bake_quality/low_quality_ray_count = 32 

The number of rays to use for baking lightmaps with LightmapGI when LightmapGI.quality is LightmapGI.BAKE_QUALITY_LOW.

---

int rendering/lightmapping/bake_quality/medium_quality_probe_ray_count = 256 

The number of rays to use for baking dynamic object lighting in LightmapProbes when LightmapGI.quality is LightmapGI.BAKE_QUALITY_MEDIUM.

---

int rendering/lightmapping/bake_quality/medium_quality_ray_count = 128 

The number of rays to use for baking lightmaps with LightmapGI when LightmapGI.quality is LightmapGI.BAKE_QUALITY_MEDIUM.

---

int rendering/lightmapping/bake_quality/ultra_quality_probe_ray_count = 2048 

The number of rays to use for baking dynamic object lighting in LightmapProbes when LightmapGI.quality is LightmapGI.BAKE_QUALITY_ULTRA.

---

int rendering/lightmapping/bake_quality/ultra_quality_ray_count = 2048 

The number of rays to use for baking lightmaps with LightmapGI when LightmapGI.quality is LightmapGI.BAKE_QUALITY_ULTRA.

---

int rendering/lightmapping/denoising/denoiser = 0 

Denoiser tool used for denoising lightmaps.

Using OpenImageDenoise [https://www.openimagedenoise.org/] (OIDN) requires configuring a path to an OIDN executable in the editor settings at EditorSettings.filesystem/tools/oidn/oidn_denoise_path. OIDN can be downloaded from OpenImageDenoise's downloads page [https://www.openimagedenoise.org/downloads.html].

OIDN will use GPU acceleration when available. Unlike JNLM which uses compute shaders for acceleration, OIDN uses vendor-specific acceleration methods. For GPU acceleration to be available, the following libraries must be installed on the system depending on your GPU:

- NVIDIA GPUs: CUDA libraries
- AMD GPUs: HIP libraries
- Intel GPUs: SYCL libraries

If no GPU acceleration is configured on the system, multi-threaded CPU-based denoising will be performed instead. This CPU-based denoising is significantly slower than the JNLM denoiser in most cases.

---

bool rendering/lightmapping/lightmap_gi/use_bicubic_filter = true 

If true, applies a bicubic filter during lightmap sampling. This makes lightmaps look much smoother, at a moderate performance cost.

Note: The bicubic filter exaggerates the 'bleeding' effect that occurs when a lightmap's resolution is low enough.

---

float rendering/lightmapping/primitive_meshes/texel_size = 0.2 

The texel_size that is used to calculate the Mesh.lightmap_size_hint on PrimitiveMesh resources if PrimitiveMesh.add_uv2 is enabled.

---

float rendering/lightmapping/probe_capture/update_speed = 15 

The framerate-independent update speed when representing dynamic object lighting from LightmapProbes. Higher values make dynamic object lighting update faster. Higher values can prevent fast-moving objects from having "outdated" indirect lighting displayed on them, at the cost of possible flickering when an object moves from a bright area to a shaded area.

Note: This property is only read when the project starts. To adjust the BVH build quality at runtime, use RenderingServer.lightmap_set_probe_capture_update_speed().

---

bool rendering/lights_and_shadows/directional_shadow/16_bits = true 

Use 16 bits for the directional shadow depth map. Enabling this results in shadows having less precision and may result in shadow acne, but can lead to performance improvements on some devices.

---

int rendering/lights_and_shadows/directional_shadow/size = 4096 

The directional shadow's size in pixels. Higher values will result in sharper shadows, at the cost of performance. The value is rounded up to the nearest power of 2.

---

int rendering/lights_and_shadows/directional_shadow/size.mobile = 2048 

Lower-end override for rendering/lights_and_shadows/directional_shadow/size on mobile devices, due to performance concerns or driver support.

---

int rendering/lights_and_shadows/directional_shadow/soft_shadow_filter_quality = 2 

Quality setting for shadows cast by DirectionalLight3Ds. Higher quality settings use more samples when reading from shadow maps and are thus slower. Low quality settings may result in shadows looking grainy.

Note: The Soft Very Low setting will automatically multiply constant shadow blur by 0.75x to reduce the amount of noise visible. This automatic blur change only affects the constant blur factor defined in Light3D.shadow_blur, not the variable blur performed by DirectionalLight3Ds' Light3D.light_angular_distance.

Note: The Soft High and Soft Ultra settings will automatically multiply constant shadow blur by 1.5× and 2× respectively to make better use of the increased sample count. This increased blur also improves stability of dynamic object shadows.

---

int rendering/lights_and_shadows/directional_shadow/soft_shadow_filter_quality.mobile = 0 

Lower-end override for rendering/lights_and_shadows/directional_shadow/soft_shadow_filter_quality on mobile devices, due to performance concerns or driver support.

---

bool rendering/lights_and_shadows/positional_shadow/atlas_16_bits = true 

Use 16 bits for the omni/spot shadow depth map. Enabling this results in shadows having less precision and may result in shadow acne, but can lead to performance improvements on some devices.

---

int rendering/lights_and_shadows/positional_shadow/atlas_quadrant_0_subdiv = 2 

The subdivision amount of the first quadrant on the shadow atlas. See the documentation for more information.

---

int rendering/lights_and_shadows/positional_shadow/atlas_quadrant_1_subdiv = 2 

The subdivision amount of the second quadrant on the shadow atlas. See the documentation for more information.

---

int rendering/lights_and_shadows/positional_shadow/atlas_quadrant_2_subdiv = 3 

The subdivision amount of the third quadrant on the shadow atlas. See the documentation for more information.

---

int rendering/lights_and_shadows/positional_shadow/atlas_quadrant_3_subdiv = 4 

The subdivision amount of the fourth quadrant on the shadow atlas. See the documentation for more information.

---

int rendering/lights_and_shadows/positional_shadow/atlas_size = 4096 

The size of the shadow atlas used for OmniLight3D and SpotLight3D nodes. See the documentation for more information.

---

int rendering/lights_and_shadows/positional_shadow/atlas_size.mobile = 2048 

Lower-end override for rendering/lights_and_shadows/positional_shadow/atlas_size on mobile devices, due to performance concerns or driver support.

---

int rendering/lights_and_shadows/positional_shadow/soft_shadow_filter_quality = 2 

Quality setting for shadows cast by OmniLight3Ds and SpotLight3Ds. Higher quality settings use more samples when reading from shadow maps and are thus slower. Low quality settings may result in shadows looking grainy.

Note: The Soft Very Low setting will automatically multiply constant shadow blur by 0.75x to reduce the amount of noise visible. This automatic blur change only affects the constant blur factor defined in Light3D.shadow_blur, not the variable blur performed by DirectionalLight3Ds' Light3D.light_angular_distance.

Note: The Soft High and Soft Ultra settings will automatically multiply shadow blur by 1.5× and 2× respectively to make better use of the increased sample count. This increased blur also improves stability of dynamic object shadows.

---

int rendering/lights_and_shadows/positional_shadow/soft_shadow_filter_quality.mobile = 0 

Lower-end override for rendering/lights_and_shadows/positional_shadow/soft_shadow_filter_quality on mobile devices, due to performance concerns or driver support.

---

bool rendering/lights_and_shadows/tighter_shadow_caster_culling = true 

If true, items that cannot cast shadows into the view frustum will not be rendered into shadow maps.

This can increase performance.

---

bool rendering/lights_and_shadows/use_physical_light_units = false 

Enables the use of physically based units for light sources. Physically based units tend to be much larger than the arbitrary units used by Godot, but they can be used to match lighting within Godot to real-world lighting. Due to the large dynamic range of lighting conditions present in nature, Godot bakes exposure into the various lighting quantities before rendering. Most light sources bake exposure automatically at run time based on the active CameraAttributes resource, but LightmapGI and VoxelGI require a CameraAttributes resource to be set at bake time to reduce the dynamic range. At run time, Godot will automatically reconcile the baked exposure with the active exposure to ensure lighting remains consistent.

---

float rendering/limits/cluster_builder/max_clustered_elements = 512 

The maximum number of clustered elements (OmniLight3D + SpotLight3D + Decal + ReflectionProbe) that can be rendered at once in the camera view. If there are more clustered elements present in the camera view, some of them will not be rendered (leading to pop-in during camera movement). Enabling distance fade on lights and decals (Light3D.distance_fade_enabled, Decal.distance_fade_enabled) can help avoid reaching this limit.

Decreasing this value may improve GPU performance on certain setups, even if the maximum number of clustered elements is never reached in the project.

Note: This setting is only effective when using the Forward+ rendering method, not Mobile and Compatibility.

---

int rendering/limits/global_shader_variables/buffer_size = 65536 

The maximum number of uniforms that can be used by the global shader uniform buffer. Each item takes up one slot. In other words, a single uniform float and a uniform vec4 will take the same amount of space in the buffer.

Note: When using the Compatibility renderer, most mobile devices (and all web exports) will be limited to a maximum size of 1024 due to hardware constraints.

---

int rendering/limits/opengl/max_lights_per_object = 8 

Max number of omnilights and spotlights renderable per object. At the default value of 8, this means that each surface can be affected by up to 8 omnilights and 8 spotlights. This is further limited by hardware support and rendering/limits/opengl/max_renderable_lights. Setting this low will slightly reduce memory usage, may decrease shader compile times, and may result in faster rendering on low-end, mobile, or web devices.

Note: This setting is only effective when using the Compatibility rendering method, not Forward+ and Mobile.

---

int rendering/limits/opengl/max_renderable_elements = 65536 

Max number of elements renderable in a frame. If more elements than this are visible per frame, they will not be drawn. Keep in mind elements refer to mesh surfaces and not meshes themselves. Setting this low will slightly reduce memory usage and may decrease shader compile times, particularly on web. For most uses, the default value is suitable, but consider lowering as much as possible on web export.

Note: This setting is only effective when using the Compatibility rendering method, not Forward+ and Mobile.

---

int rendering/limits/opengl/max_renderable_lights = 32 

Max number of positional lights renderable in a frame. If more lights than this number are used, they will be ignored. Setting this low will slightly reduce memory usage and may decrease shader compile times, particularly on web. For most uses, the default value is suitable, but consider lowering as much as possible on web export.

Note: This setting is only effective when using the Compatibility rendering method, not Forward+ and Mobile.

---

int rendering/limits/spatial_indexer/threaded_cull_minimum_instances = 1000 

The minimum number of instances that must be present in a scene to enable culling computations on multiple threads. If a scene has fewer instances than this number, culling is done on a single thread.

---

int rendering/limits/spatial_indexer/update_iterations_per_frame = 10 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

float rendering/limits/time/time_rollover_secs = 3600 

Maximum time (in seconds) before the TIME shader built-in variable rolls over. The TIME variable increments by delta each frame, and when it exceeds this value, it rolls over to 0.0. Since large floating-point values are less precise than small floating-point values, this should be set as low as possible to maximize the precision of the TIME built-in variable in shaders. This is especially important on mobile platforms where precision in shaders is significantly reduced. However, if this is set too low, shader animations may appear to restart from the beginning while the project is running.

On desktop platforms, values below 4096 are recommended, ideally below 2048. On mobile platforms, values below 64 are recommended, ideally below 32.

---

float rendering/mesh_lod/lod_change/threshold_pixels = 1.0 

The automatic LOD bias to use for meshes rendered within the ReflectionProbe. Higher values will use less detailed versions of meshes that have LOD variations generated. If set to 0.0, automatic LOD is disabled. Increase rendering/mesh_lod/lod_change/threshold_pixels to improve performance at the cost of geometry detail.

Note: Depending on the mesh's attributes (vertex colors, blend shapes, ...), a mesh may have fewer levels of LOD generated to avoid visible distortion of the mesh once it is affected by vertex colors or blend shapes. Meshes with a very low vertex count will also not have any LODs generated, which means this setting will not affect them at all. In general, this setting makes the largest impact on static meshes with a high vertex count.

Note: rendering/mesh_lod/lod_change/threshold_pixels does not affect GeometryInstance3D visibility ranges (also known as "manual" LOD or hierarchical LOD).

Note: This property is only read when the project starts. To adjust the automatic LOD threshold at runtime, set Viewport.mesh_lod_threshold on the root Viewport.

---

int rendering/occlusion_culling/bvh_build_quality = 2 

The Bounding Volume Hierarchy [https://en.wikipedia.org/wiki/Bounding_volume_hierarchy] quality to use when rendering the occlusion culling buffer. Higher values will result in more accurate occlusion culling, at the cost of higher CPU usage. See also rendering/occlusion_culling/occlusion_rays_per_thread.

Note: This property is only read when the project starts. To adjust the BVH build quality at runtime, use RenderingServer.viewport_set_occlusion_culling_build_quality().

---

bool rendering/occlusion_culling/jitter_projection = true 

If true, the projection used for rendering the occlusion buffer will be jittered. This can help prevent objects being incorrectly culled when visible through small gaps.

---

int rendering/occlusion_culling/occlusion_rays_per_thread = 512 

The number of occlusion rays traced per CPU thread. Higher values will result in more accurate occlusion culling, at the cost of higher CPU usage. The occlusion culling buffer's pixel count is roughly equal to occlusion_rays_per_thread * number_of_logical_cpu_cores, so it will depend on the system's CPU. Therefore, CPUs with fewer cores will use a lower resolution to attempt keeping performance costs even across devices. See also rendering/occlusion_culling/bvh_build_quality.

Note: This property is only read when the project starts. To adjust the number of occlusion rays traced per thread at runtime, use RenderingServer.viewport_set_occlusion_rays_per_thread().

---

bool rendering/occlusion_culling/use_occlusion_culling = false 

If true, OccluderInstance3D nodes will be usable for occlusion culling in 3D in the root viewport. In custom viewports, Viewport.use_occlusion_culling must be set to true instead.

Note: Enabling occlusion culling has a cost on the CPU. Only enable occlusion culling if you actually plan to use it. Large open scenes with few or no objects blocking the view will generally not benefit much from occlusion culling. Large open scenes generally benefit more from mesh LOD and visibility ranges (GeometryInstance3D.visibility_range_begin and GeometryInstance3D.visibility_range_end) compared to occlusion culling.

Note: Due to memory constraints, occlusion culling is not supported by default in Web export templates. It can be enabled by compiling custom Web export templates with module_raycast_enabled=yes.

---

int rendering/reflections/reflection_atlas/reflection_count = 64 

Number of cubemaps to store in the reflection atlas. The number of ReflectionProbes in a scene will be limited by this amount. A higher number requires more VRAM.

---

int rendering/reflections/reflection_atlas/reflection_size = 256 

Size of cubemap faces for ReflectionProbes. A higher number requires more VRAM and may make reflection probe updating slower.

---

int rendering/reflections/reflection_atlas/reflection_size.mobile = 128 

Lower-end override for rendering/reflections/reflection_atlas/reflection_size on mobile devices, due to performance concerns or driver support.

---

bool rendering/reflections/sky_reflections/fast_filter_high_quality = false 

Use a higher quality variant of the fast filtering algorithm. Significantly slower than using default quality, but results in smoother reflections. Should only be used when the scene is especially detailed.

---

int rendering/reflections/sky_reflections/ggx_samples = 32 

Sets the number of samples to take when using importance sampling for Skys and ReflectionProbes. A higher value will result in smoother, higher quality reflections, but increases time to calculate radiance maps. In general, fewer samples are needed for simpler, low dynamic range environments while more samples are needed for HDR environments and environments with a high level of detail.

---

int rendering/reflections/sky_reflections/ggx_samples.mobile = 16 

Lower-end override for rendering/reflections/sky_reflections/ggx_samples on mobile devices, due to performance concerns or driver support.

---

int rendering/reflections/sky_reflections/roughness_layers = 8 

Limits the number of layers to use in radiance maps when using importance sampling. A lower number will be slightly faster and take up less VRAM.

---

bool rendering/reflections/sky_reflections/texture_array_reflections = true 

If true, uses texture arrays instead of mipmaps for reflection probes and panorama backgrounds (sky). This reduces jitter noise and upscaling artifacts on reflections, but is significantly slower to compute and uses rendering/reflections/sky_reflections/roughness_layers times more memory.

Note: Texture array reflections are always disabled on macOS on Intel GPUs due to driver bugs.

---

bool rendering/reflections/sky_reflections/texture_array_reflections.mobile = false 

Lower-end override for rendering/reflections/sky_reflections/texture_array_reflections on mobile devices, due to performance concerns or driver support.

---

bool rendering/reflections/specular_occlusion/enabled = true 

If true, reduces reflections based on ambient light.

---

String rendering/renderer/rendering_method = "forward_plus" 

Sets the renderer that will be used by the project. Options are:

forward_plus (Forward+): High-end renderer designed for desktop devices. Has a higher base overhead, but scales well with complex scenes. Not suitable for older devices or mobile.

mobile (Mobile): Modern renderer designed for mobile devices. Has a lower base overhead than Forward+, but does not scale as well to large scenes with many elements.

gl_compatibility (Compatibility): Low-end renderer designed for older devices. Based on the limitations of the OpenGL 3.3 / OpenGL ES 3.0 / WebGL 2 APIs. Lighting calculations are performed on nonlinear sRGB-encoded color data, which produces inaccurate results that may look acceptable for some games.

This can be overridden using the --rendering-method  command line argument.

Note: The actual rendering method may be automatically changed by the engine as a result of a fallback, or a user-specified command line argument. To get the actual rendering method that is used at runtime, use RenderingServer.get_current_rendering_method() instead of reading this project setting's value.

---

String rendering/renderer/rendering_method.mobile = "mobile" 

Override for rendering/renderer/rendering_method on mobile devices.

---

String rendering/renderer/rendering_method.web = "gl_compatibility" 

Override for rendering/renderer/rendering_method on web.

---

int rendering/rendering_device/d3d12/agility_sdk_version = 618 

Version code of the Direct3D 12 Agility SDK [https://devblogs.microsoft.com/directx/directx12agility/] to use (D3D12SDKVersion). This must match the minor version that is installed next to the editor binary and in the export templates directory for the current editor version. For example, if you have 1.618.5 installed, you need to input 618 here.

---

int rendering/rendering_device/d3d12/max_resource_descriptors = 65536 

The number of entries in the resource descriptor heap the Direct3D 12 rendering driver uses for most rendering operations.

Depending on the complexity of scenes, this value may be lowered or may need to be raised.

---

int rendering/rendering_device/d3d12/max_sampler_descriptors = 1024 

The number of entries in the sampler descriptor heap the Direct3D 12 rendering driver uses for most rendering operations.

Depending on the complexity of scenes, this value may be lowered or may need to be raised.

---

String rendering/rendering_device/driver = "vulkan" 

Sets the driver to be used by the renderer when using a RenderingDevice-based renderer like the Forward+ or Mobile renderers. Editing this property has no effect in the default configuration, as first-party platforms each have platform-specific overrides. Use those overrides to configure the driver for each platform.

This can be overridden using the --rendering-driver  command line argument.

Supported values are:

- metal, Metal (supported on Apple Silicon Macs and iOS).
- vulkan, Vulkan (supported on all desktop and mobile platforms).
- d3d12, Direct3D 12 (supported on Windows).

Note: The availability of these options depends on whether the engine was compiled with support for them (determined by SCons options vulkan, metal, and d3d12).

Note: If a given platform has no registered drivers, it can fall back to the Compatibility renderer (OpenGL 3) if rendering/rendering_device/fallback_to_opengl3 is enabled. This fallback happens automatically for the Web platform regardless of that property.

Note: The actual rendering driver may be automatically changed by the engine as a result of a fallback, or a user-specified command line argument. To get the actual rendering driver that is used at runtime, use RenderingServer.get_current_rendering_driver_name() instead of reading this project setting's value.

---

String rendering/rendering_device/driver.android = "vulkan" 

Android override for rendering/rendering_device/driver.

Only one option is supported:

- vulkan, Vulkan from native drivers.

Note: If Vulkan was disabled at compile time, there is no alternative RenderingDevice driver.

---

String rendering/rendering_device/driver.ios = "metal" 

iOS override for rendering/rendering_device/driver.

Two options are supported:

- metal (default), Metal from native drivers.
- vulkan, Vulkan over Metal via MoltenVK.

---

String rendering/rendering_device/driver.linuxbsd = "vulkan" 

LinuxBSD override for rendering/rendering_device/driver.

Only one option is supported:

- vulkan, Vulkan from native drivers.

Note: If Vulkan was disabled at compile time, there is no alternative RenderingDevice driver.

---

String rendering/rendering_device/driver.macos = "metal" 

macOS override for rendering/rendering_device/driver.

Two options are supported:

- metal (default), Metal from native drivers, only supported on Apple Silicon Macs. On Intel Macs, it will automatically fall back to vulkan as Metal support is not implemented.
- vulkan, Vulkan over Metal via MoltenVK, supported on both Apple Silicon and Intel Macs.

---

String rendering/rendering_device/driver.visionos = "metal" 

visionOS override for rendering/rendering_device/driver.

Only one option is supported:

- metal (default), Metal from native drivers.

---

String rendering/rendering_device/driver.windows = "vulkan" 

Windows override for rendering/rendering_device/driver.

Two options are supported:

- vulkan (default), Vulkan from native drivers. If rendering/rendering_device/fallback_to_vulkan is enabled, this is used as a fallback if Direct3D 12 is not supported.
- d3d12, Direct3D 12 from native drivers. If rendering/rendering_device/fallback_to_d3d12 is enabled, this is used as a fallback if Vulkan is not supported.

Note: Starting with Godot 4.6, new projects are configured by default to use d3d12 on Windows. Projects created before Godot 4.6 keep vulkan for compatibility reasons, but it is recommended to switch them manually to d3d12.

---

bool rendering/rendering_device/fallback_to_d3d12 = true 

If true, the Forward+ renderer will fall back to Direct3D 12 if Vulkan is not supported. The fallback is always attempted regardless of this setting if Vulkan driver support was disabled at compile time.

Note: This setting is implemented only on Windows.

---

bool rendering/rendering_device/fallback_to_opengl3 = true 

If true, the Forward+ renderer will fall back to OpenGL 3 if Direct3D 12, Metal, and Vulkan are not supported.

Note: This setting is implemented on Windows, Android, macOS, iOS, and Linux/X11.

---

bool rendering/rendering_device/fallback_to_vulkan = true 

If true, the Forward+ renderer will fall back to Vulkan if Direct3D 12 (on Windows) or Metal (on macOS x86_64) are not supported. The fallback is always attempted regardless of this setting if Direct3D 12 (Windows) or Metal (macOS) driver support was disabled at compile time.

Note: This setting is implemented on Windows and macOS.

---

bool rendering/rendering_device/pipeline_cache/enable = true 

Enable the pipeline cache that is saved to disk if the graphics API supports it.

Note: This property is unable to control the pipeline caching the GPU driver itself does. Only turn this off along with deleting the contents of the driver's cache if you wish to simulate the experience a user will get when starting the game for the first time.

---

float rendering/rendering_device/pipeline_cache/save_chunk_size_mb = 3.0 

Determines at which interval pipeline cache is saved to disk. The lower the value, the more often it is saved.

---

int rendering/rendering_device/staging_buffer/block_size_kb = 256 

The size of a block allocated in the staging buffers. Staging buffers are the intermediate resources the engine uses to upload or download data to the GPU. This setting determines the max amount of data that can be transferred in a copy operation. Increasing this will result in faster data transfers at the cost of extra memory.

Note: This property is only read when the project starts. There is currently no way to change this value at run-time.

---

int rendering/rendering_device/staging_buffer/max_size_mb = 128 

The maximum amount of memory allowed to be used by staging buffers. If the amount of data being uploaded or downloaded exceeds this amount, the GPU will stall and wait for previous frames to finish.

Note: This property is only read when the project starts. There is currently no way to change this value at run-time.

---

int rendering/rendering_device/staging_buffer/texture_download_region_size_px = 64 

The region size in pixels used to download texture data from the GPU when using methods like RenderingDevice.texture_get_data_async().

Note: This property's upper limit is controlled by rendering/rendering_device/staging_buffer/block_size_kb and whether it's possible to allocate a single block of texture data with this region size in the format that is requested.

Note: This property is only read when the project starts. There is currently no way to change this value at run-time.

---

int rendering/rendering_device/staging_buffer/texture_upload_region_size_px = 64 

The region size in pixels used to upload texture data from the GPU when using methods like RenderingDevice.texture_update().

Note: This property's upper limit is controlled by rendering/rendering_device/staging_buffer/block_size_kb and whether it's possible to allocate a single block of texture data with this region size in the format that is requested.

Note: This property is only read when the project starts. There is currently no way to change this value at run-time.

---

int rendering/rendering_device/vsync/frame_queue_size = 2 

The number of frames to track on the CPU side before stalling to wait for the GPU.

Try the V-Sync Simulator [https://darksylinc.github.io/vsync_simulator/], an interactive interface that simulates presentation to better understand how it is affected by different variables under various conditions.

Note: This property is only read when the project starts. There is currently no way to change this value at run-time.

---

int rendering/rendering_device/vsync/swapchain_image_count = 3 

The number of images the swapchain will consist of (back buffers + front buffer).

2 corresponds to double-buffering and 3 to triple-buffering.

Double-buffering may give you the lowest lag/latency but if V-Sync is on and the system can't render at 60 fps, the framerate will go down in multiples of it (e.g. 30 fps, 15, 7.5, etc.). Triple buffering gives you higher framerate (specially if the system can't reach a constant 60 fps) at the cost of up to 1 frame of latency, with DisplayServer.VSYNC_ENABLED (FIFO).

Use double-buffering with DisplayServer.VSYNC_ENABLED. Triple-buffering is a must if you plan on using DisplayServer.VSYNC_MAILBOX mode.

Try the V-Sync Simulator [https://darksylinc.github.io/vsync_simulator/], an interactive interface that simulates presentation to better understand how it is affected by different variables under various conditions.

Note: Changes to this setting will only be applied on startup or when the swapchain is recreated (e.g. when setting the V-Sync mode).

Note: Some platforms may restrict the actual value.

---

int rendering/rendering_device/vulkan/max_descriptors_per_pool = 64 

The number of descriptors per pool. Godot's Vulkan backend uses linear pools for descriptors that will be created and destroyed within a single frame. Instead of destroying every single descriptor every frame, they all can be destroyed at once by resetting the pool they belong to.

A larger number is more efficient up to a limit, after that it will only waste RAM (maximum efficiency is achieved when there is no more than 1 pool per frame). A small number could end up with one pool per descriptor, which negatively impacts performance.

Note: Changing this property requires a restart to take effect.

---

float rendering/scaling_3d/fsr_sharpness = 0.2 

Determines how sharp the upscaled image will be when using the FSR upscaling mode. Sharpness halves with every whole number. Values go from 0.0 (sharpest) to 2.0. Values above 2.0 won't make a visible difference.

---

int rendering/scaling_3d/mode = 0 

Sets the scaling 3D mode. Bilinear scaling renders at different resolution to either undersample or supersample the viewport. FidelityFX Super Resolution 1.0, abbreviated to FSR, is an upscaling technology that produces high quality images at fast framerates by using a spatially-aware upscaling algorithm. FSR is slightly more expensive than bilinear, but it produces significantly higher image quality. On particularly low-end GPUs, the added cost of FSR may not be worth it (compared to using bilinear scaling with a slightly higher resolution scale to match performance).

Note: FSR is only effective when using the Forward+ rendering method, not Mobile or Compatibility. If using an incompatible rendering method, FSR will fall back to bilinear scaling.

---

int rendering/scaling_3d/mode.ios 

iOS override for rendering/scaling_3d/mode. This allows selecting the MetalFX spatial and MetalFX temporal scaling modes, which are exclusive to platforms where the Metal rendering driver is used.

---

int rendering/scaling_3d/mode.macos 

macOS override for rendering/scaling_3d/mode. This allows selecting the MetalFX spatial and MetalFX temporal scaling modes, which are exclusive to platforms where the Metal rendering driver is used.

---

float rendering/scaling_3d/scale = 1.0 

Scales the 3D render buffer based on the viewport size uses an image filter specified in rendering/scaling_3d/mode to scale the output image to the full viewport size. Values lower than 1.0 can be used to speed up 3D rendering at the cost of quality (undersampling). Values greater than 1.0 are only valid for bilinear mode and can be used to improve 3D rendering quality at a high performance cost (supersampling). See also rendering/anti_aliasing/quality/msaa_3d for multi-sample antialiasing, which is significantly cheaper but only smooths the edges of polygons.

Note: When using the Nearest scaling mode, to avoid uneven pixel scaling, it's highly recommended to use a value equal to an integer divisor with a dividend of 1. For example, it's best to use a scale of 0.5 (1/2), 0.3333 (1/3), 0.25 (1/4), 0.2 (1/5), and so on.

---

bool rendering/shader_compiler/shader_cache/compress = true 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool rendering/shader_compiler/shader_cache/enabled = true 

Enable the shader cache, which stores compiled shaders to disk to prevent stuttering from shader compilation the next time the shader is needed.

---

bool rendering/shader_compiler/shader_cache/strip_debug = false 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool rendering/shader_compiler/shader_cache/strip_debug.release = true 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool rendering/shader_compiler/shader_cache/use_zstd_compression = true 

There is currently no description for this property. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool rendering/shading/overrides/force_lambert_over_burley = false 

If true, uses faster but lower-quality Lambert material lighting model instead of Burley.

---

bool rendering/shading/overrides/force_lambert_over_burley.mobile = true 

Lower-end override for rendering/shading/overrides/force_lambert_over_burley on mobile devices, due to performance concerns or driver support.

---

bool rendering/shading/overrides/force_vertex_shading = false 

If true, forces vertex shading for all rendering. This can increase performance a lot, but also reduces quality immensely. Can be used to optimize performance on low-end mobile devices.

---

int rendering/textures/basis_universal/rdo_dict_size = 1024 

The dictionary size for Rate-Distortion Optimization (RDO) when importing textures as Basis Universal and when RDO is enabled, ranging from 64 to 65536. Higher values reduce the file sizes further, but make encoding times significantly longer.

---

bool rendering/textures/basis_universal/zstd_supercompression = true 

If true, enables Zstandard supercompression to reduce file size when importing textures as Basis Universal.

Note: Basis Universal textures need to be compressed to gain the benefit of smaller file sizes, otherwise they are as large as VRAM-compressed textures.

---

int rendering/textures/basis_universal/zstd_supercompression_level = 6 

Specify the compression level for Basis Universal Zstandard supercompression, ranging from 1 to 22.

---

int rendering/textures/canvas_textures/default_texture_filter = 1 

The default texture filtering mode to use for CanvasItems built-in texture. In shaders, this texture is accessed as TEXTURE.

Note: For pixel art aesthetics, see also rendering/2d/snap/snap_2d_vertices_to_pixel and rendering/2d/snap/snap_2d_transforms_to_pixel.

---

int rendering/textures/canvas_textures/default_texture_repeat = 0 

The default texture repeating mode to use for CanvasItems built-in texture. In shaders, this texture is accessed as TEXTURE.

---

int rendering/textures/decals/filter = 3 

The filtering quality to use for Decal nodes. When using one of the anisotropic filtering modes, the anisotropic filtering level is controlled by rendering/textures/default_filters/anisotropic_filtering_level.

---

int rendering/textures/default_filters/anisotropic_filtering_level = 2 

Sets the maximum number of samples to take when using anisotropic filtering on textures (as a power of two). A higher sample count will result in sharper textures at oblique angles, but is more expensive to compute. A value of 0 forcibly disables anisotropic filtering, even on materials where it is enabled.

The anisotropic filtering level also affects decals and light projectors if they are configured to use anisotropic filtering. See rendering/textures/decals/filter and rendering/textures/light_projectors/filter.

Note: In 3D, for this setting to have an effect, set BaseMaterial3D.texture_filter to BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC or BaseMaterial3D.TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC on materials.

Note: In 2D, for this setting to have an effect, set CanvasItem.texture_filter to CanvasItem.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC or CanvasItem.TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC on the CanvasItem node displaying the texture (or in CanvasTexture). However, anisotropic filtering is rarely useful in 2D, so only enable it for textures in 2D if it makes a meaningful visual difference.

Note: This property is only read when the project starts. To change the anisotropic filtering level at runtime, set Viewport.anisotropic_filtering_level on the root Viewport instead.

---

float rendering/textures/default_filters/texture_mipmap_bias = 0.0 

Affects the final texture sharpness by reading from a lower or higher mipmap (also called "texture LOD bias"). Negative values make mipmapped textures sharper but grainier when viewed at a distance, while positive values make mipmapped textures blurrier (even when up close).

Enabling temporal antialiasing (rendering/anti_aliasing/quality/use_taa) will automatically apply a -0.5 offset to this value, while enabling FXAA (rendering/anti_aliasing/quality/screen_space_aa) will automatically apply a -0.25 offset to this value. If both TAA and FXAA are enabled at the same time, an offset of -0.75 is applied to this value.

Note: If rendering/scaling_3d/scale is lower than 1.0 (exclusive), rendering/textures/default_filters/texture_mipmap_bias is used to adjust the automatic mipmap bias which is calculated internally based on the scale factor. The formula for this is log2(scaling_3d_scale) + mipmap_bias.

Note: This property is only supported in the Forward+ and Mobile renderers, not Compatibility. In Compatibility, this property is always treated as if it was set to 0.0.

---

bool rendering/textures/default_filters/use_nearest_mipmap_filter = false 

If true, uses nearest-neighbor mipmap filtering when using mipmaps (also called "bilinear filtering"), which will result in visible seams appearing between mipmap stages. This may increase performance in mobile as less memory bandwidth is used. If false, linear mipmap filtering (also called "trilinear filtering") is used.

Note: This property is only read when the project starts. There is currently no way to change this setting at run-time.

---

int rendering/textures/light_projectors/filter = 3 

The filtering quality to use for OmniLight3D and SpotLight3D projectors. When using one of the anisotropic filtering modes, the anisotropic filtering level is controlled by rendering/textures/default_filters/anisotropic_filtering_level.

---

bool rendering/textures/lossless_compression/force_png = false 

If true, the texture importer will import lossless textures using the PNG format. Otherwise, it will default to using WebP.

---

bool rendering/textures/vram_compression/cache_gpu_compressor = true 

If true, the GPU texture compressor will cache the local RenderingDevice and its resources (shaders and pipelines), making subsequent imports faster at the cost of increased memory usage.

---

bool rendering/textures/vram_compression/compress_with_gpu = true 

If true, the texture importer will utilize the GPU for compressing textures, improving the import time of large images.

Note: This only functions on a device which supports either Vulkan, Direct3D 12, or Metal as a rendering driver.

Note: Currently this only affects certain compressed formats (BC1, BC3, BC4, BC5, and BC6), all of which are exclusive to desktop platforms and consoles.

---

bool rendering/textures/vram_compression/import_etc2_astc = false 

If true, the texture importer will import VRAM-compressed textures using the Ericsson Texture Compression 2 algorithm for lower quality textures and normal maps and Adaptable Scalable Texture Compression algorithm for high quality textures (in 4×4 block size).

Note: This setting is an override. The texture importer will always import the format the host platform needs, even if this is set to false.

Note: Changing this setting does not impact textures that were already imported before. To make this setting apply to textures that were already imported, exit the editor, remove the .godot/imported/ folder located inside the project folder then restart the editor (see application/config/use_hidden_project_data_directory).

---

bool rendering/textures/vram_compression/import_s3tc_bptc = false 

If true, the texture importer will import VRAM-compressed textures using the S3 Texture Compression algorithm (DXT1-5) for lower quality textures and the BPTC algorithm (BC6H and BC7) for high quality textures. This algorithm is only supported on PC desktop platforms and consoles.

Note: This setting is an override. The texture importer will always import the format the host platform needs, even if this is set to false.

Note: Changing this setting does not impact textures that were already imported before. To make this setting apply to textures that were already imported, exit the editor, remove the .godot/imported/ folder located inside the project folder then restart the editor (see application/config/use_hidden_project_data_directory).

---

int rendering/textures/webp_compression/compression_method = 2 

The default compression method for WebP. Affects both lossy and lossless WebP. A higher value results in smaller files at the cost of compression speed. Decompression speed is mostly unaffected by the compression method. Supported values are 0 to 6. Note that compression methods above 4 are very slow and offer very little savings.

---

float rendering/textures/webp_compression/lossless_compression_factor = 25 

The default compression factor for lossless WebP. Decompression speed is mostly unaffected by the compression factor. Supported values are 0 to 100.

---

bool rendering/viewport/hdr_2d = false 

If true, enables Viewport.use_hdr_2d on the root Viewport. 2D rendering will use a high dynamic range (HDR) RGBA16 format framebuffer. Additionally, 2D rendering will be performed on linear values and will be converted using the appropriate transfer function immediately before blitting to the screen.

Practically speaking, this means that the end result of the Viewport will not be clamped to the 0-1 range and can be used in 3D rendering without color encoding adjustments. This allows 2D rendering to take advantage of effects requiring high dynamic range (e.g. 2D glow) as well as substantially improves the appearance of effects requiring highly detailed gradients.

Note: This property is only read when the project starts. To toggle HDR 2D at runtime, set Viewport.use_hdr_2d on the root Viewport.

---

bool rendering/viewport/transparent_background = false 

If true, enables Viewport.transparent_bg on the root viewport. This allows per-pixel transparency to be effective after also enabling display/window/size/transparent and display/window/per_pixel_transparency/allowed.

---

int rendering/vrs/mode = 0 

Set the default Variable Rate Shading (VRS) mode for the main viewport. See Viewport.vrs_mode to change this at runtime, and VRSMode for possible values.

---

String rendering/vrs/texture = "" 

If rendering/vrs/mode is set to Texture, this is the path to default texture loaded as the VRS image.

The texture must use a lossless compression format so that colors can be matched precisely. The following VRS densities are mapped to various colors, with brighter colors representing a lower level of shading precision:

```
- 1×1 = rgb(0, 0, 0)     - #000000
- 1×2 = rgb(0, 85, 0)    - #005500
- 2×1 = rgb(85, 0, 0)    - #550000
- 2×2 = rgb(85, 85, 0)   - #555500
- 2×4 = rgb(85, 170, 0)  - #55aa00
- 4×2 = rgb(170, 85, 0)  - #aa5500
- 4×4 = rgb(170, 170, 0) - #aaaa00
- 4×8 = rgb(170, 255, 0) - #aaff00 - Not supported on most hardware
- 8×4 = rgb(255, 170, 0) - #ffaa00 - Not supported on most hardware
- 8×8 = rgb(255, 255, 0) - #ffff00 - Not supported on most hardware
```

---

float threading/worker_pool/low_priority_thread_ratio = 0.3 

The ratio of WorkerThreadPool's threads that will be reserved for low-priority tasks. For example, if 10 threads are available and this value is set to 0.3, 3 of the worker threads will be reserved for low-priority tasks. The actual value won't exceed the number of CPU cores minus one, and if possible, at least one worker thread will be dedicated to low-priority tasks.

---

int threading/worker_pool/max_threads = -1 

Maximum number of threads to be used by WorkerThreadPool. On Web, a value of -1 means 1. On other platforms, it means all logical CPU cores available (see OS.get_processor_count()).

---

bool xr/openxr/binding_modifiers/analog_threshold = false 

If true, enables the analog threshold binding modifier if supported by the XR runtime.

---

bool xr/openxr/binding_modifiers/dpad_binding = false 

If true, enables the D-pad binding modifier if supported by the XR runtime.

---

String xr/openxr/default_action_map = "res://openxr_action_map.tres" 

Action map configuration to load by default.

---

bool xr/openxr/enabled = false 

If true, Godot will setup and initialize OpenXR on startup.

---

int xr/openxr/environment_blend_mode = "0" 

Specify how OpenXR should blend in the environment. This is specific to certain AR and passthrough devices where camera images are blended in by the XR compositor.

---

int xr/openxr/extensions/debug_message_types = "15" 

Specifies the message types for which we request debug messages. Requires xr/openxr/extensions/debug_utils to be set and the extension to be supported by the XR runtime.

---

int xr/openxr/extensions/debug_utils = "0" 

Enables debug utilities on XR runtimes that supports the debug utils extension. Sets the maximum severity being reported (0 = disabled, 1 = error, 2 = warning, 3 = info, 4 = verbose).

---

bool xr/openxr/extensions/eye_gaze_interaction = false 

Specify whether to enable eye tracking for this project. Depending on the platform, additional export configuration may be needed.

---

bool xr/openxr/extensions/frame_synthesis = false 

If true the frame synthesis extension will be activated if supported by the platform.

Note: This feature should not be enabled in conjunction with Application Space Warp, if supported this replaces ASW.

---

bool xr/openxr/extensions/hand_interaction_profile = false 

If true the hand interaction profile extension will be activated if supported by the platform.

---

bool xr/openxr/extensions/hand_tracking = false 

If true, the hand tracking extension is enabled if available.

Note: By default hand tracking will only work for data sources chosen by the XR runtime. For SteamVR this is the controller inferred data source, for most other runtimes this is the unobstructed data source. There is no way to query this. If a runtime supports the OpenXR data source extension you can use the xr/openxr/extensions/hand_tracking_controller_data_source and/or xr/openxr/extensions/hand_tracking_unobstructed_data_source to indicate you wish to enable these data sources. If neither is selected the data source extension is not enabled and the XR runtimes default behavior persists.

---

bool xr/openxr/extensions/hand_tracking_controller_data_source = false 

If true, support for the controller inferred data source is requested. If supported, you will receive hand tracking data even if the user has a controller in hand, with finger positions automatically inferred from controller input and/or sensors.

Note: This requires the OpenXR data source extension and controller inferred handtracking to be supported by the XR runtime. If not supported this setting will be ignored. xr/openxr/extensions/hand_tracking must be enabled for this setting to be used.

---

bool xr/openxr/extensions/hand_tracking_unobstructed_data_source = false 

If true, support for the unobstructed data source is requested. If supported, you will receive hand tracking data based on the actual finger positions of the user often determined by optical tracking.

Note: This requires the OpenXR data source extension and unobstructed handtracking to be supported by the XR runtime. If not supported this setting will be ignored. xr/openxr/extensions/hand_tracking must be enabled for this setting to be used.

---

bool xr/openxr/extensions/render_model = false 

If true we enable the render model extension if available.

Note: This relates to the core OpenXR render model extension and has no relation to any vendor render model extensions.

---

int xr/openxr/extensions/spatial_entity/april_tag_dict = "3" 

The April Tag marker types the built-in marker tracking is set to recognize (if April Tag marker tracking is available and enabled).

---

int xr/openxr/extensions/spatial_entity/aruco_dict = "15" 

The ArUco marker types the built-in marker tracking is set to recognize (if ArUco marker tracking is available and enabled).

---

bool xr/openxr/extensions/spatial_entity/enable_builtin_anchor_detection = false 

If true, we enable the built-in logic for handling anchors. Godot will query (persistent) anchors and manage OpenXRAnchorTracker instances for you. If disabled you'll need to create your own spatial and persistence context and perform your own discovery queries.

Note: This functionality requires that spatial anchors are supported and enabled.

---

bool xr/openxr/extensions/spatial_entity/enable_builtin_marker_tracking = false 

If true, we enable the built-in logic for handling marker tracking. Godot will query markers and manage OpenXRMarkerTracker instances for you. If disabled you'll need to create your own spatial context and perform your own discovery queries.

Note: This functionality requires that marker tracking is supported and enabled.

---

bool xr/openxr/extensions/spatial_entity/enable_builtin_plane_detection = false 

If true, we enable the built-in logic for handling plane detection. Godot will query detected planes (walls, floors, ceilings, etc.) and manage OpenXRPlaneTracker instances for you. If disabled you'll need to create your own spatial context and perform your own discovery queries.

Note: This functionality requires that plane tracking is supported and enabled.

---

bool xr/openxr/extensions/spatial_entity/enable_marker_tracking = false 

If true, support for the marker tracking extension is requested. If supported, you will be able to query information about markers detected by the XR runtime, e.g. QR codes, aruca markers and april tags.

Note: This requires that the OpenXR spatial entities and marker tracking extensions are supported by the XR runtime. If not supported this setting will be ignored. xr/openxr/extensions/spatial_entity/enabled must be enabled for this setting to be used.

---

bool xr/openxr/extensions/spatial_entity/enable_persistent_anchors = false 

If true, support for the persistent anchors extension is requested. If supported, you will be able to store spatial anchors and they will be restored on application startup.

Note: This requires that the OpenXR spatial entities, spatial anchors, and spatial persistence extensions are supported by the XR runtime. If not supported this setting will be ignored. xr/openxr/extensions/spatial_entity/enabled and xr/openxr/extensions/spatial_entity/enable_spatial_anchors must be enabled for this setting to be used.

---

bool xr/openxr/extensions/spatial_entity/enable_plane_tracking = false 

If true, support for the plane tracking extension is requested. If supported, you will be able to query information about planes detected by the XR runtime, e.g. walls, floors, etc.

Note: This requires that the OpenXR spatial entities and plane tracking extensions are supported by the XR runtime. If not supported this setting will be ignored. xr/openxr/extensions/spatial_entity/enabled must be enabled for this setting to be used.

---

bool xr/openxr/extensions/spatial_entity/enable_spatial_anchors = false 

If true, support for the spatial anchors extension is requested. If supported, you will be able to register anchor locations in the real world that the XR runtime will adjust as needed and/or potentially share with other headsets.

Note: This requires that the OpenXR spatial entities and spatial anchors extensions are supported by the XR runtime. If not supported this setting will be ignored. xr/openxr/extensions/spatial_entity/enabled must be enabled for this setting to be used.

---

bool xr/openxr/extensions/spatial_entity/enabled = false 

If true, support for the spatial entity extension is requested. If supported, you will be able to access spatial information about the real environment around you. What information is available is dependent on additional extensions.

Note: This requires that the OpenXR spatial entities extension is supported by the XR runtime. If not supported this setting will be ignored.

---

bool xr/openxr/extensions/user_presence = false 

If true, the user presence extension is enabled if available.

---

int xr/openxr/form_factor = "0" 

Specify whether OpenXR should be configured for an HMD or a hand held device.

---

bool xr/openxr/foveation_dynamic = false 

If true and foveation is supported, will automatically adjust foveation level based on framerate up to the level set on xr/openxr/foveation_level.

---

bool xr/openxr/foveation_eye_tracked = true 

If true and foveation level is set to anything other than "Disabled", eye-tracked foveation will be used, so long as it's supported by the headset.

---

int xr/openxr/foveation_level = "0" 

Applied foveation level if supported.

Note: On platforms other than Android, if rendering/anti_aliasing/quality/msaa_3d is enabled, this feature will be disabled.

---

bool xr/openxr/foveation_with_subsampled_images = true 

If true and foveation is also enabled, subsampled images will be used on Vulkan. This can improve the performance gain from foveated rendering, especially when using high foveation levels.

Note:: Using subsampled images is incompatible with many screen-space rendering features or post-processing effects like FXAA or glow. If any such effects are enabled, subsampled images will automatically be disabled and a warning shown in the log.

---

int xr/openxr/reference_space = "1" 

Specify the default reference space.

---

bool xr/openxr/startup_alert = true 

If true, Godot will display an alert modal when OpenXR initialization fails on startup.

---

bool xr/openxr/submit_depth_buffer = false 

If true, OpenXR will manage the depth buffer and use the depth buffer for advanced reprojection provided this is supported by the XR runtime. Note that some rendering features in Godot can't be used with this feature.

---

String xr/openxr/target_api_version = "" 

Optionally sets a specific API version of OpenXR to initialize in major.minor.patch notation. Some XR runtimes gate old behavior behind version checks. This is non-standard OpenXR behavior.

---

int xr/openxr/view_configuration = "1" 

Specify the view configuration with which to configure OpenXR setting up either Mono or Stereo rendering.

---

bool xr/shaders/enabled = false 

If true, Godot will compile shaders required for XR.

---

## Method Descriptions

void add_property_info(hint: Dictionary) 

Adds a custom property info to a property. The dictionary must contain:

- "name": String (the property's name)
- "type": int (see Variant.Type)
- optionally "hint": int (see PropertyHint) and "hint_string": String

```
ProjectSettings.set("category/property_name", 0)
var property_info = {
    "name": "category/property_name",
    "type": TYPE_INT,
    "hint": PROPERTY_HINT_ENUM,
    "hint_string": "one,two,three"
}
ProjectSettings.add_property_info(property_info)
```

```
ProjectSettings.Singleton.Set("category/property_name", 0);
var propertyInfo = new Godot.Collections.Dictionary
{
    { "name", "category/propertyName" },
    { "type", (int)Variant.Type.Int },
    { "hint", (int)PropertyHint.Enum },
    { "hint_string", "one,two,three" },
};
ProjectSettings.AddPropertyInfo(propertyInfo);
```

Note: Setting "usage" for the property is not supported. Use set_as_basic(), set_restart_if_changed(), and set_as_internal() to modify usage flags.

---

bool check_changed_settings_in_group(setting_prefix: String) const 

Checks if any settings with the prefix setting_prefix exist in the set of changed settings. See also get_changed_settings().

---

void clear(name: String) 

Clears the whole configuration (not recommended, may break things).

---

PackedStringArray get_changed_settings() const 

Gets an array of the settings which have been changed since the last save. Note that internally changed_settings is cleared after a successful save, so generally the most appropriate place to use this method is when processing settings_changed.

---

Array[Dictionary] get_global_class_list() 

Returns an Array of registered global classes. Each global class is represented as a Dictionary that contains the following entries:

- base is a name of the base class;
- class is a name of the registered global class;
- icon is a path to a custom icon of the global class, if it has any;
- language is a name of a programming language in which the global class is written;
- path is a path to a file containing the global class.

Note: Both the script and the icon paths are local to the project filesystem, i.e. they start with res://.

---

int get_order(name: String) const 

Returns the order of a configuration value (influences when saved to the config file).

---

Variant get_setting(name: String, default_value: Variant = null) const 

Returns the value of the setting identified by name. If the setting doesn't exist and default_value is specified, the value of default_value is returned. Otherwise, null is returned.

```
print(ProjectSettings.get_setting("application/config/name"))
print(ProjectSettings.get_setting("application/config/custom_description", "No description specified."))
```

```
GD.Print(ProjectSettings.GetSetting("application/config/name"));
GD.Print(ProjectSettings.GetSetting("application/config/custom_description", "No description specified."));
```

Note: This method doesn't take potential feature overrides into account automatically. Use get_setting_with_override() to handle seamlessly.

See also has_setting() to check whether a setting exists.

---

Variant get_setting_with_override(name: StringName) const 

Similar to get_setting(), but applies feature tag overrides if any exists and is valid.

Example: If the setting override "application/config/name.windows" exists, and the following code is executed on a Windows operating system, the overridden setting is printed instead:

```
print(ProjectSettings.get_setting_with_override("application/config/name"))
```

```
GD.Print(ProjectSettings.GetSettingWithOverride("application/config/name"));
```

---

Variant get_setting_with_override_and_custom_features(name: StringName, features: PackedStringArray) const 

Similar to get_setting_with_override(), but applies feature tag overrides instead of current OS features.

---

String globalize_path(path: String) const 

Returns the absolute, native OS path corresponding to the localized path (starting with res:// or user://). The returned path will vary depending on the operating system and user preferences. See File paths in Godot projects to see what those paths convert to. See also localize_path().

Note: globalize_path() with res:// will not work in an exported project. Instead, prepend the executable's base directory to the path when running from an exported project:

```gdscript
var path = ""
if OS.has_feature("editor"):
    # Running from an editor binary.
    # `path` will contain the absolute path to `hello.txt` located in the project root.
    path = ProjectSettings.globalize_path("res://hello.txt")
else:
    # Running from an exported project.
    # `path` will contain the absolute path to `hello.txt` next to the executable.
    # This is *not* identical to using `ProjectSettings.globalize_path()` with a `res://` path,
    # but is close enough in spirit.
    path = OS.get_executable_path().get_base_dir().path_join("hello.txt")
```

---

bool has_setting(name: String) const 

Returns true if a configuration value is present.

Note: In order to be be detected, custom settings have to be either defined with set_setting(), or exist in the project.godot file. This is especially relevant when using set_initial_value().

---

bool load_resource_pack(pack: String, replace_files: bool = true, offset: int = 0) 

Loads the contents of the .pck or .zip file specified by pack into the resource filesystem (res://). Returns true on success.

Note: If a file from pack shares the same path as a file already in the resource filesystem, any attempts to load that file will use the file from pack unless replace_files is set to false.

Note: The optional offset parameter can be used to specify the offset in bytes to the start of the resource pack. This is only supported for .pck files.

Note: DirAccess will not show changes made to the contents of res:// after calling this function.

---

String localize_path(path: String) const 

Returns the localized path (starting with res://) corresponding to the absolute, native OS path. See also globalize_path().

---

Error save() 

Saves the configuration to the project.godot file.

Note: This method is intended to be used by editor plugins, as modified ProjectSettings can't be loaded back in the running app. If you want to change project settings in exported projects, use save_custom() to save an override.cfg file.

---

Error save_custom(file: String) 

Saves the configuration to a custom file. The file extension must be .godot (to save in text-based ConfigFile format) or .binary (to save in binary format). You can also save an override.cfg file, which is also text, but can be used in exported projects unlike other formats.

---

void set_as_basic(name: String, basic: bool) 

Defines if the specified setting is considered basic or advanced. Basic settings will always be shown in the project settings. Advanced settings will only be shown if the user enables the "Advanced Settings" option.

---

void set_as_internal(name: String, internal: bool) 

Defines if the specified setting is considered internal. An internal setting won't show up in the Project Settings dialog. This is mostly useful for addons that need to store their own internal settings without exposing them directly to the user.

---

void set_initial_value(name: String, value: Variant) 

Sets the specified setting's initial value. This is the value the setting reverts to. The setting should already exist before calling this method. Note that project settings equal to their default value are not saved, so your code needs to account for that.

```gdscript
extends EditorPlugin
const SETTING_NAME = "addons/my_setting"
const SETTING_DEFAULT = 10.0
func _enter_tree():
    if not ProjectSettings.has_setting(SETTING_NAME):
        ProjectSettings.set_setting(SETTING_NAME, SETTING_DEFAULT)
    ProjectSettings.set_initial_value(SETTING_NAME, SETTING_DEFAULT)
```

If you have a project setting defined by an EditorPlugin, but want to use it in a running project, you will need a similar code at runtime.

---

void set_order(name: String, position: int) 

Sets the order of a configuration value (influences when saved to the config file).

---

void set_restart_if_changed(name: String, restart: bool) 

Sets whether a setting requires restarting the editor to properly take effect.

Note: This is just a hint to display to the user that the editor must be restarted for changes to take effect. Enabling set_restart_if_changed() does not delay the setting being set when changed.

---

void set_setting(name: String, value: Variant) 

Sets the value of a setting.

```
ProjectSettings.set_setting("application/config/name", "Example")
```

```
ProjectSettings.SetSetting("application/config/name", "Example");
```

This can also be used to erase custom project settings. To do this change the setting value to null.
# PropertyTweener

Inherits: Tweener < RefCounted < Object

Interpolates an Object's property over time.

## Description

PropertyTweener is used to interpolate a property in an object. See Tween.tween_property() for more usage information.

The tweener will finish automatically if the target object is freed.

Note: Tween.tween_property() is the only correct way to create PropertyTweener. Any PropertyTweener created manually will not function correctly.

## Methods

PropertyTweener | as_relative()
PropertyTweener | from(value: Variant)
PropertyTweener | from_current()
PropertyTweener | set_custom_interpolator(interpolator_method: Callable)
PropertyTweener | set_delay(delay: float)
PropertyTweener | set_ease(ease: EaseType)
PropertyTweener | set_trans(trans: TransitionType)

---

## Method Descriptions

PropertyTweener as_relative() 

When called, the final value will be used as a relative value instead.

Example: Move the node by 100 pixels to the right.

```
var tween = get_tree().create_tween()
tween.tween_property(self, "position", Vector2.RIGHT * 100, 1).as_relative()
```

```
Tween tween = GetTree().CreateTween();
tween.TweenProperty(this, "position", Vector2.Right * 100.0f, 1.0f).AsRelative();
```

---

PropertyTweener from(value: Variant) 

Sets a custom initial value to the PropertyTweener.

Example: Move the node from position (100, 100) to (200, 100).

```
var tween = get_tree().create_tween()
tween.tween_property(self, "position", Vector2(200, 100), 1).from(Vector2(100, 100))
```

```
Tween tween = GetTree().CreateTween();
tween.TweenProperty(this, "position", new Vector2(200.0f, 100.0f), 1.0f).From(new Vector2(100.0f, 100.0f));
```

---

PropertyTweener from_current() 

Makes the PropertyTweener use the current property value (i.e. at the time of creating this PropertyTweener) as a starting point. This is equivalent of using from() with the current value. These two calls will do the same:

```
tween.tween_property(self, "position", Vector2(200, 100), 1).from(position)
tween.tween_property(self, "position", Vector2(200, 100), 1).from_current()
```

```
tween.TweenProperty(this, "position", new Vector2(200.0f, 100.0f), 1.0f).From(Position);
tween.TweenProperty(this, "position", new Vector2(200.0f, 100.0f), 1.0f).FromCurrent();
```

---

PropertyTweener set_custom_interpolator(interpolator_method: Callable) 

Allows interpolating the value with a custom easing function. The provided interpolator_method will be called with a value ranging from 0.0 to 1.0 and is expected to return a value within the same range (values outside the range can be used for overshoot). The return value of the method is then used for interpolation between initial and final value. Note that the parameter passed to the method is still subject to the tweener's own easing.

```
@export var curve: Curve
func _ready():
    var tween = create_tween()
    # Interpolate the value using a custom curve.
    tween.tween_property(self, "position:x", 300, 1).as_relative().set_custom_interpolator(tween_curve)
func tween_curve(v):
    return curve.sample_baked(v)
```

```
[Export]
public Curve Curve { get; set; }
public override void _Ready()
{
    Tween tween = CreateTween();
    // Interpolate the value using a custom curve.
    Callable tweenCurveCallable = Callable.From(TweenCurve);
    tween.TweenProperty(this, "position:x", 300.0f, 1.0f).AsRelative().SetCustomInterpolator(tweenCurveCallable);
}
private float TweenCurve(float value)
{
    return Curve.SampleBaked(value);
}
```

---

PropertyTweener set_delay(delay: float) 

Sets the time in seconds after which the PropertyTweener will start interpolating. By default there's no delay.

---

PropertyTweener set_ease(ease: EaseType) 

Sets the type of used easing from EaseType. If not set, the default easing is used from the Tween that contains this Tweener.

---

PropertyTweener set_trans(trans: TransitionType) 

Sets the type of used transition from TransitionType. If not set, the default transition is used from the Tween that contains this Tweener.
# RandomNumberGenerator

Inherits: RefCounted < Object

Provides methods for generating pseudo-random numbers.

## Description

RandomNumberGenerator is a class for generating pseudo-random numbers. It currently uses PCG32 [https://www.pcg-random.org/].

Note: The underlying algorithm is an implementation detail and should not be depended upon.

To generate a random float number (within a given range) based on a time-dependent seed:

```gdscript
var rng = RandomNumberGenerator.new()
func _ready():
    var my_random_number = rng.randf_range(-10.0, 10.0)
```

## Tutorials

- Random number generation

## Properties

int | seed | 0
int | state | 0

## Methods

int | rand_weighted(weights: PackedFloat32Array)
float | randf()
float | randf_range(from: float, to: float)
float | randfn(mean: float = 0.0, deviation: float = 1.0)
int | randi()
int | randi_range(from: int, to: int)
void | randomize()

---

## Property Descriptions

int seed = 0 

- void set_seed(value: int)
- int get_seed()

Initializes the random number generator state based on the given seed value. A given seed will give a reproducible sequence of pseudo-random numbers.

Note: The RNG does not have an avalanche effect, and can output similar random streams given similar seeds. Consider using a hash function to improve your seed quality if they're sourced externally.

Note: The default value of this property is pseudo-random, and changes when calling randomize(). The 0 value documented here is a placeholder, and not the actual default seed.

Note: Setting this property produces a side effect of changing the internal state, so make sure to initialize the seed before modifying the state:

```gdscript
var rng = RandomNumberGenerator.new()
rng.seed = hash("Godot")
rng.state = 100 # Restore to some previously saved state.
```

---

int state = 0 

- void set_state(value: int)
- int get_state()

The current state of the random number generator. Save and restore this property to restore the generator to a previous state:

```gdscript
var rng = RandomNumberGenerator.new()
print(rng.randf())
var saved_state = rng.state # Store current state.
print(rng.randf()) # Advance internal state.
rng.state = saved_state # Restore the state.
print(rng.randf()) # Prints the same value as previously.
```

Note: Do not set state to arbitrary values, since the random number generator requires the state to have certain qualities to behave properly. It should only be set to values that came from the state property itself. To initialize the random number generator with arbitrary input, use seed instead.

Note: The default value of this property is pseudo-random, and changes when calling randomize(). The 0 value documented here is a placeholder, and not the actual default state.

---

## Method Descriptions

int rand_weighted(weights: PackedFloat32Array) 

Returns a random integer between 0 and the size of the array that is passed as a parameter. Each value in the array should be a floating-point number that represents the relative likelihood that it will be returned as an index. A higher value means the value is more likely to be returned as an index, while a value of 0 means it will never be returned as an index.

For example, if [0.5, 1, 1, 2] is passed as a parameter, then the method is twice as likely to return 3 (the index of the value 2) and twice as unlikely to return 0 (the index of the value 0.5) compared to the indices 1 and 2.

Prints an error and returns -1 if the array is empty.

```
var rng = RandomNumberGenerator.new()
var my_array = ["one", "two", "three", "four"]
var weights = PackedFloat32Array([0.5, 1, 1, 2])
# Prints one of the four elements in `my_array`.
# It is more likely to print "four", and less likely to print "one".
print(my_array[rng.rand_weighted(weights)])
```

---

float randf() 

Returns a pseudo-random float between 0.0 and 1.0 (inclusive).

---

float randf_range(from: float, to: float) 

Returns a pseudo-random float between from and to (inclusive).

---

float randfn(mean: float = 0.0, deviation: float = 1.0) 

Returns a normally-distributed [https://en.wikipedia.org/wiki/Normal_distribution], pseudo-random floating-point number from the specified mean and a standard deviation. This is also known as a Gaussian distribution.

Note: This method uses the Box-Muller transform [https://en.wikipedia.org/wiki/Box%E2%80%93Muller_transform] algorithm.

---

int randi() 

Returns a pseudo-random 32-bit unsigned integer between 0 and 4294967295 (inclusive).

---

int randi_range(from: int, to: int) 

Returns a pseudo-random 32-bit signed integer between from and to (inclusive).

---

void randomize() 

Sets up a time-based seed for this RandomNumberGenerator instance. Unlike the @GlobalScope random number generation functions, different RandomNumberGenerator instances can use different seeds.
# RDAccelerationStructureGeometry

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Acceleration structure geometry (used by RenderingDevice).

## Description

RDAccelerationStructureGeometry describes a set of triangles used as raytracing geometry in the RenderingDevice.blas_create() method.

The geometry is always in triangle list form, either indexed or non-indexed. Triangle strips are not supported.

## Properties

BitField[AccelerationStructureGeometryFlagBits] | flags | 0
RID | index_buffer | RID()
int | index_count | 0
int | index_offset | 0
RID | vertex_buffer | RID()
int | vertex_count | 0
DataFormat | vertex_format | 232
int | vertex_offset | 0
int | vertex_stride | 0

---

## Property Descriptions

BitField[AccelerationStructureGeometryFlagBits] flags = 0 

- void set_flags(value: BitField[AccelerationStructureGeometryFlagBits])
- BitField[AccelerationStructureGeometryFlagBits] get_flags()

Flags for the geometry.

---

RID index_buffer = RID() 

- void set_index_buffer(value: RID)
- RID get_index_buffer()

Buffer containing vertex indices. If null, triangles are non-indexed.

---

int index_count = 0 

- void set_index_count(value: int)
- int get_index_count()

Number of indices used by this geometry in index_buffer.

---

int index_offset = 0 

- void set_index_offset(value: int)
- int get_index_offset()

Byte offset of the first index in index_buffer.

---

RID vertex_buffer = RID() 

- void set_vertex_buffer(value: RID)
- RID get_vertex_buffer()

Buffer containing vertices.

---

int vertex_count = 0 

- void set_vertex_count(value: int)
- int get_vertex_count()

Number of vertices used by this geometry in vertex_buffer.

---

DataFormat vertex_format = 232 

- void set_vertex_format(value: DataFormat)
- DataFormat get_vertex_format()

Format of the vertices in vertex_buffer.

---

int vertex_offset = 0 

- void set_vertex_offset(value: int)
- int get_vertex_offset()

Byte offset of the first vertex in vertex_buffer.

---

int vertex_stride = 0 

- void set_vertex_stride(value: int)
- int get_vertex_stride()

Number of bytes between each vertex in vertex_buffer.
# RDAccelerationStructureInstance

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Acceleration structure instance (used by RenderingDevice).

## Description

RDAccelerationStructureInstance describes an instance of a Bottom-Level Acceleration Structure (BLAS) used in the RenderingDevice.tlas_build() method.

## Properties

RID | blas | RID()
BitField[AccelerationStructureInstanceFlagBits] | flags | 0
int | hit_sbt_range | 0
int | id | 0
int | mask | 255
Transform3D | transform | Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0)

---

## Property Descriptions

RID blas = RID() 

- void set_blas(value: RID)
- RID get_blas()

The BLAS referenced by this instance. If null, the instance is treated as a placeholder but still contributes to gl_InstanceIndex in GLSL.

---

BitField[AccelerationStructureInstanceFlagBits] flags = 0 

- void set_flags(value: BitField[AccelerationStructureInstanceFlagBits])
- BitField[AccelerationStructureInstanceFlagBits] get_flags()

Flags for the instance.

---

int hit_sbt_range = 0 

- void set_hit_sbt_range(value: int)
- int get_hit_sbt_range()

Hit shader binding table range used for this instance, allocated using the RenderingDevice.hit_sbt_range_alloc() method.

---

int id = 0 

- void set_id(value: int)
- int get_id()

Custom instance ID that can be accessed in GLSL using gl_InstanceCustomIndexEXT.

---

int mask = 255 

- void set_mask(value: int)
- int get_mask()

Visibility mask used to control which rays can intersect this instance.

---

Transform3D transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0) 

- void set_transform(value: Transform3D)
- Transform3D get_transform()

Transform applied to the referenced BLAS for this instance.
# RDAttachmentFormat

Inherits: RefCounted < Object

Attachment format (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

DataFormat | format | 36
TextureSamples | samples | 0
int | usage_flags | 0

---

## Property Descriptions

DataFormat format = 36 

- void set_format(value: DataFormat)
- DataFormat get_format()

The attachment's data format.

---

TextureSamples samples = 0 

- void set_samples(value: TextureSamples)
- TextureSamples get_samples()

The number of samples used when sampling the attachment.

---

int usage_flags = 0 

- void set_usage_flags(value: int)
- int get_usage_flags()

The attachment's usage flags, which determine what can be done with it.
# RDFramebufferPass

Inherits: RefCounted < Object

Framebuffer pass attachment description (used by RenderingDevice).

## Description

This class contains the list of attachment descriptions for a framebuffer pass. Each points with an index to a previously supplied list of texture attachments.

Multipass framebuffers can optimize some configurations in mobile. On desktop, they provide little to no advantage.

This object is used by RenderingDevice.

## Properties

PackedInt32Array | color_attachments | PackedInt32Array()
int | depth_attachment | -1
PackedInt32Array | input_attachments | PackedInt32Array()
PackedInt32Array | preserve_attachments | PackedInt32Array()
PackedInt32Array | resolve_attachments | PackedInt32Array()

---

## Constants

ATTACHMENT_UNUSED = -1 

Attachment is unused.

---

## Property Descriptions

PackedInt32Array color_attachments = PackedInt32Array() 

- void set_color_attachments(value: PackedInt32Array)
- PackedInt32Array get_color_attachments()

Color attachments in order starting from 0. If this attachment is not used by the shader, pass ATTACHMENT_UNUSED to skip.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

int depth_attachment = -1 

- void set_depth_attachment(value: int)
- int get_depth_attachment()

Depth attachment. ATTACHMENT_UNUSED should be used if no depth buffer is required for this pass.

---

PackedInt32Array input_attachments = PackedInt32Array() 

- void set_input_attachments(value: PackedInt32Array)
- PackedInt32Array get_input_attachments()

Used for multipass framebuffers (more than one render pass). Converts an attachment to an input. Make sure to also supply it properly in the RDUniform for the uniform set.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

PackedInt32Array preserve_attachments = PackedInt32Array() 

- void set_preserve_attachments(value: PackedInt32Array)
- PackedInt32Array get_preserve_attachments()

Attachments to preserve in this pass (otherwise they are erased).

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

PackedInt32Array resolve_attachments = PackedInt32Array() 

- void set_resolve_attachments(value: PackedInt32Array)
- PackedInt32Array get_resolve_attachments()

If the color attachments are multisampled, non-multisampled resolve attachments can be provided.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.
# RDHitGroup

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Hit group (used by RenderingDevice).

## Description

Defines a hit group for use with RenderingDevice.raytracing_pipeline_create().

A hit group combines shaders that are executed when a ray intersects geometry. It may include a closest-hit shader, any-hit shader, and intersection shader.

Hit groups are referenced by index when populating hit shader binding tables using RenderingDevice.hit_sbt_range_update().

## Properties

RDPipelineShader | any_hit_shader
RDPipelineShader | closest_hit_shader
RDPipelineShader | intersection_shader

---

## Property Descriptions

RDPipelineShader any_hit_shader 

- void set_any_hit_shader(value: RDPipelineShader)
- RDPipelineShader get_any_hit_shader()

Any-hit shader for this hit group. Executed for each potential intersection. Can be null.

---

RDPipelineShader closest_hit_shader 

- void set_closest_hit_shader(value: RDPipelineShader)
- RDPipelineShader get_closest_hit_shader()

Closest-hit shader for this hit group. Executed for the closest intersection. Can be null.

---

RDPipelineShader intersection_shader 

- void set_intersection_shader(value: RDPipelineShader)
- RDPipelineShader get_intersection_shader()

Intersection shader for this hit group. Required for non-triangle geometry. Must be null when using for triangle geometry.
# RDPipelineColorBlendState

Inherits: RefCounted < Object

Pipeline color blend state (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

Array[RDPipelineColorBlendStateAttachment] | attachments | []
Color | blend_constant | Color(0, 0, 0, 1)
bool | enable_logic_op | false
LogicOperation | logic_op | 0

---

## Property Descriptions

Array[RDPipelineColorBlendStateAttachment] attachments = [] 

- void set_attachments(value: Array[RDPipelineColorBlendStateAttachment])
- Array[RDPipelineColorBlendStateAttachment] get_attachments()

The attachments that are blended together.

---

Color blend_constant = Color(0, 0, 0, 1) 

- void set_blend_constant(value: Color)
- Color get_blend_constant()

The constant color to blend with. See also RenderingDevice.draw_list_set_blend_constants().

---

bool enable_logic_op = false 

- void set_enable_logic_op(value: bool)
- bool get_enable_logic_op()

If true, performs the logic operation defined in logic_op.

---

LogicOperation logic_op = 0 

- void set_logic_op(value: LogicOperation)
- LogicOperation get_logic_op()

The logic operation to perform for blending. Only effective if enable_logic_op is true.
