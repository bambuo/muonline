# XR Terminology

This page defines how terms such as XR, VR, and AR are used within Godot.

These terms are not always used consistently across the industry. In Godot, we use clear
and practical definitions to avoid ambiguity and to better reflect how these technologies
are actually implemented.

## XR (Extended Reality)

XR is an umbrella term that covers all extended reality technologies supported by Godot.

In practice, XR refers to the complete system exposed through the
XRServer and related APIs. This system abstracts away platform
differences and provides a unified way to build XR applications.

XR includes:

- Virtual Reality (VR)
- Augmented Reality (AR)

From a development perspective, XR is the entry point for working with both fully
virtual experiences and those that combine virtual and real-world elements.

## VR (Virtual Reality)

Virtual Reality (VR) refers to fully immersive experiences where the user is placed
inside a completely virtual environment.

When using VR, the user does not see the real world. Instead, everything they see is
rendered by the application, and their movement is tracked and applied to the virtual
camera and controllers.

In Godot, VR typically involves:

- Head-mounted displays (HMDs)
- Fully virtual 3D scenes
- 6DOF (six degrees of freedom) tracking for head and controllers

This is the most common use of XR in Godot. See
Setting up XR for how to get started.

Note

Even in VR applications, passthrough can be used if supported by the headset.

In this case, passthrough is typically used to reveal specific real-world
elements, such as a keyboard, mouse, or other peripherals, while the rest
of the experience remains fully virtual.

This is a hybrid use case and differs from Augmented Reality, as passthrough
is not used to place virtual content into the real world, but to selectively
expose parts of the real world within a VR experience.

## AR (Augmented Reality)

Augmented Reality (AR) refers to experiences where virtual content is overlaid onto
the real world.

The user continues to see their physical surroundings, while virtual objects are rendered
in a way that makes them appear part of that environment.

In Godot, AR is treated as a single concept, regardless of the type of device used.
This includes XR headsets using camera passthrough, see-through glasses with displays, and handheld devices
such as phones and tablets.

For XR devices and AR glasses that support standards such as OpenXR or WebXR, AR
functionality is available through the XR system. In these cases, applications can run
across different devices with minimal changes. Passthrough on VR headsets is one example
of this, and is simply a technical method used to enable AR capabilities on such devices.

Outside of Godot, this type of experience is sometimes referred to as "Mixed Reality (MR)".
In Godot documentation, this is treated as Augmented Reality to avoid ambiguity.
Passthrough is considered an implementation detail, not a separate category.

See AR passthrough for an example of AR using the XR system.

Note

Handheld platforms such as phones and tablets currently do not provide OpenXR support.

Instead, AR functionality is exposed through proprietary APIs and requires
platform-specific plugins:

> ARCore plugin (Android) [https://github.com/godotvr/godot_arcore]

This results in platform-specific implementations that are not fully portable.

OpenXR is capable of supporting handheld AR. If adopted by platform vendors, this would
allow AR applications to run across phones, headsets, and glasses using a shared codebase.
# Setting up XR

## Introduction to the XR system in Godot

Godot provides a modular XR system that abstracts many of the different XR platform specifics away from the user.
At the core sits the XRServer which acts as a central interface to the XR system that allows users to discover interfaces and interact with the components of the XR system.

Each supported XR platform is implemented as an XRInterface.
A list of supported platforms can be found on the list of features page here.
Supported interfaces register themselves with the XRServer
and can be queried with the find_interface method on the XRServer.
When the desired interface is found it can be initialized by calling initialize
on the interface.

Warning

A registered interface means nothing more than that the interface is available, if the interface is not supported by the host system, initialization may fail and return false. This can have many reasons and sadly the reasons differ from platform to platform. It can be because the user hasn't installed the required software, or that the user simply hasn't plugged in their headset. You as a developer must thus react properly on an interface failing to initialize.

Due to the special requirements for output in XR, especially for head mounted devices that supply different images to each eye, the XRServer in Godot will override various features in the rendering system. For stand-alone devices this means the final output is handled by the XRInterface and Godot's usual output system is disabled. For desktop XR devices that work as a second screen it is possible to dedicate a separate Viewport to handle the XR output, leaving the main Godot window available for displaying alternative content.

Note

Note that only one interface can be responsible for handling the output to an XR device, this is known as the primary interface and by default will be the first interface that is initialized. Godot currently thus only supports implementations with a single headset.
It is possible, but increasingly uncommon, to have a secondary interface, for example to add tracking to an otherwise 3DOF only device.

There are three XR specific node types that you will find in nearly all XR applications:

- XROrigin3D represents, for all intents and purposes, the center point of your play space. That is an oversimplified statement but we'll go into more detail later. All objects tracked in physical space by the XR platform are positioned in relation to this point.
- XRCamera3D represents the (stereo) camera that is used when rendering output for the XR device. The positioning of this node is controlled by the XR system and updated automatically using the tracking information provided by the XR platform.
- XRController3D represents a controller used by the player, commonly there are two, one held in each hand. These nodes give access to various states on these controllers and send out signals when the player presses buttons on them. The positioning of this node is controlled by the XR system and updated automatically using the tracking information provided by the XR platform.

There are other XR related nodes and there is much more to say about these three nodes, but we'll get into that later on.

## Which Renderer to use

Godot has 3 renderer options for projects: Compatibility, Mobile, and Forward+.
The current recommendation is to use the Mobile renderer for any desktop VR project,
and use the Compatibility renderer for any project running on a standalone headset
like the Meta Quest 3. XR projects will run with the Forward+ renderer, but it isn't
well optimized for XR right now compared to the other two.

## OpenXR

OpenXR is a new industry standard that allows different XR platforms to present themselves through a standardized API to XR applications. This standard is an open standard maintained by the Khronos Group and thus aligns very well with Godot's interests.

The Vulkan implementation of OpenXR is closely integrated with Vulkan, taking over part of the Vulkan system. This requires tight integration of certain core graphics features in the Vulkan renderer which are needed before the XR system is setup. This was one of the main deciding factors to include OpenXR as a core interface.

This also means OpenXR needs to be enabled when Godot starts in order to set things
up correctly. Check the Enabled
setting in your project settings under XR > OpenXR.

![../../_images/openxr_enabled.png](../../_images/openxr_enabled.png)

You can find several other settings related to OpenXR here as well. These can't be
changed while your application is running. The default settings will get us started,
but for more information on what's here see OpenXR Settings.

You'll also need to go to XR > Shaders in the project settings and check the
Enabled
box to enable them. Once you've done that click the Save & Restart button.

![../../_images/xr_shaders.png](../../_images/xr_shaders.png)

Warning

Many post process effects have not yet been updated to support stereoscopic rendering. Using these will have adverse effects.

## Setting up the XR scene

Every XR application needs at least an XROrigin3D and an XRCamera3D node. Most will have two XRController3D, one for the left hand and one for the right. Keep in mind that the camera and controller nodes should be children of the origin node. Add these nodes to a new scene and rename the controller nodes to LeftHand and RightHand, your scene should look something like this:

![../../_images/xr_basic_scene.png](../../_images/xr_basic_scene.png)

The warning icons are expected and should go away after you configure the
controllers. Select the left hand and set it up as follows:

![../../_images/xr_left_hand.png](../../_images/xr_left_hand.png)

And the right hand:

![../../_images/xr_right_hand.png](../../_images/xr_right_hand.png)

Right now all these nodes are on the floor, they will be positioned correctly in runtime. To help during development, it can be helpful to move the camera upwards so its y is set to 1.7, and move the controller nodes to -0.5, 1.0, -0.5 and 0.5, 1.0, -0.5 for respectively the left and right hand.

Next we need to add a script to our root node. Add the following code into this script:

```
extends Node3D
var xr_interface: XRInterface
func _ready():
    xr_interface = XRServer.find_interface("OpenXR")
    if xr_interface and xr_interface.is_initialized():
        print("OpenXR initialized successfully")
        # Turn off v-sync!
        DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED)
        # Change our main viewport to output to the HMD
        get_viewport().use_xr = true
    else:
        print("OpenXR not initialized, please check if your headset is connected")
```

```
using Godot;
public partial class MyNode3D : Node3D
{
    private XRInterface _xrInterface;
    public override void _Ready()
    {
        _xrInterface = XRServer.FindInterface("OpenXR");
        if(_xrInterface != null && _xrInterface.IsInitialized())
        {
            GD.Print("OpenXR initialized successfully");
            // Turn off v-sync!
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            // Change our main viewport to output to the HMD
            GetViewport().UseXR = true;
        }
        else
        {
            GD.Print("OpenXR not initialized, please check if your headset is connected");
        }
    }
}
```

This code fragment assumes we are using OpenXR, if you wish to use any of the other interfaces you can change the find_interface call.

Warning

As you can see in the code snippet above, we turn off v-sync.
When using OpenXR you are outputting the rendering results to an HMD that often requires us to run at 90Hz or higher.
If your monitor is a 60hz monitor and v-sync is turned on, you will limit the output to 60 frames per second.

XR interfaces like OpenXR perform their own sync.

Also note that by default the physics engine runs at 60Hz as well and this can result in choppy physics.
You should set Engine.physics_ticks_per_second to a higher value.

If you run your project at this point in time, everything will work but you will be in a dark world. So to finish off our starting point add a DirectionalLight3D and a WorldEnvironment node to your scene.
You may wish to also add a mesh instance as a child to each controller node just to temporarily visualise them.
Make sure you configure a sky in your world environment.

Now run your project, you should be floating somewhere in space and be able to look around.

Note

While traditional level switching can definitely be used with XR applications, where this scene setup is repeated in each level, most find it easier to set this up once and loading levels as a subscene. If you do switch scenes and replicate the XR setup in each one, do make sure you do not run initialize multiple times. The effect can be unpredictable depending on the XR interface used.

For the rest of this basic tutorial series we will create a game that uses a single scene.
# Deploying to Android

## Setup

Most standalone headsets run on Android and OpenXR support is making its way to these platforms.

Before following the OpenXR-specific instructions here, you'll need to first setup your system to export to Android in general, including:

- Installing OpenJDK 17
- Installing Android Studio
- Configuring the location of the Android SDK in Godot

See Exporting for Android for the full details, and return here when you've finished these steps.

Warning

While the Mobile Vulkan renderer has many optimizations targeted at mobile devices, we're still working out the kinks.
It is highly advisable to use the compatibility renderer (OpenGL) for the time being when targeting Android based XR devices.

## Gradle Android build

Note

Official support for the Android platform wasn't added to the OpenXR specification initially resulting in various vendors creating custom loaders to make OpenXR available on their headsets.
While the long term expectation is that all vendors will adopt the official OpenXR loader, for now these loaders need to be added to your project.

In order to include the vendor-specific OpenXR loader into your project, you will need to setup a gradle Android build.

Select Install Android Build Template... from the Project menu:

![../../_images/android_gradle_build.png](../../_images/android_gradle_build.png)

This will create a folder called android inside of your project that contains all the runtime files needed on Android. You can now customize this installation. Godot won't show this in the editor but you can find it with a file browser.

You can read more about gradle builds here: Gradle builds for Android.

## Installing the vendors plugin

The vendors plugin can be downloaded from the Asset Store, search for "OpenXR
vendors".

![../../_images/openxr_loader_asset_lib.png](../../_images/openxr_loader_asset_lib.png)

You will find the installed files inside the addons folder. Alternatively you
can manually install the vendors plugin by downloading it from the release page here [https://github.com/GodotVR/godot_openxr_vendors/releases].
You will need to copy the assets/addons/godotopenxrvendors folder from the zip
file into your projects addons folder.

You can find the main repository of the vendors plugin here [https://github.com/GodotVR/godot_openxr_vendors].

Note

From Godot 4.6 onwards, the vendor plugin is now an optional but recommended plugin.
Godot can export directly to most Android-compatible devices.
This can be useful for demonstration and tutorial projects where a single APK can be deployed to multiple devices.
The vendor plugin unlocks vendor specific implementations and settings, and may be required to release on app stores.

## Creating the export presets

You will need to setup a separate export preset for each device, as each device will need its own loader included.

Open Project and select Export...
Click on Add.. and select Android.
Next change the name of the export preset for the device you're setting this up for, say Meta Quest.
And enable Use Gradle Build.
Next change the XR Mode to OpenXR.
If you want to use one-click deploy (described below), ensure that Runnable is enabled.

If you've installed the vendor plugin you will also find entries for the different headsets under XR Features.
Select the entry for your headset, if you see one.
Otherwise, enable the Khronos plugin.

![../../_images/android_meta_quest.png](../../_images/android_meta_quest.png)

Scroll to the bottom of the list and you'll find additional XR feature sections,
currently only Meta XR Features, Pico XR Features, Magicleap XR Features
and Khronos XR Features for HTC are available. You will need to select the
appropriate settings if you wish to use these features.

## Running on your device from the Godot editor

If you've setup your export settings as described above, and your headset is connected to your computer and correctly recognized, you can launch it directly from the Godot editor using One-click deploy:

![../../_images/android_one_click_deploy.png](../../_images/android_one_click_deploy.png)

For some devices on some platforms, you may need to perform some extra steps in order for your device to be recognized correctly, so be sure to check the developer documentation from your headset vendor.

For example, with the Meta Quest 2, you need to enable developer mode on the headset, and if you're on Windows, you'll need to install special ADB drivers. See the official Meta Quest developer documentation [https://developer.oculus.com/documentation/native/android/mobile-device-setup/] for more details.

If you're having any issues with one-click deploy, check the Troubleshooting section.
# A better XR start script

In Setting up XR we introduced a startup script that initialises our setup which we used as our script on our main node.
This script performs the minimum steps required for any given interface.

When using OpenXR there are a number of improvements we should do here.
For this we've created a more elaborate starting script.
You will find these used in our demo projects.

Alternatively, if you are using XR Tools (see Introducing XR tools) it contains a version of this script updated with some features related to XR tools.

Below we will detail out the script used in our demos and explain the parts that are added.

## Signals for our script

We are introducing 3 signals to our script so that our game can add further logic:

- focus_lost is emitted when the player takes off their headset or when the player enters the menu system of the headset.
- focus_gained is emitted when the player puts their headset back on or exits the menu system and returns to the game.
- pose_recentered is emitted when the headset requests the player's position to be reset.

Our game should react accordingly to these signals.

```
extends Node3D
signal focus_lost
signal focus_gained
signal pose_recentered
...
```

```
using Godot;
public partial class MyNode3D : Node3D
{
    [Signal]
    public delegate void FocusLostEventHandler();
    [Signal]
    public delegate void FocusGainedEventHandler();
    [Signal]
    public delegate void PoseRecenteredEventHandler();
...
```

## Variables for our script

We introduce a few new variables to our script as well:

- maximum_refresh_rate will control the headsets refresh rate if this is supported by the headset.
- xr_interface holds a reference to our XR interface, this already existed but we now type it to get full access to our XRInterface API.
- xr_is_focussed will be set to true whenever our game has focus.

```
...
@export var maximum_refresh_rate : int = 90
var xr_interface : OpenXRInterface
var xr_is_focussed = false
...
```

```
...
    [Export]
    public int MaximumRefreshRate { get; set; } = 90;
    private OpenXRInterface _xrInterface;
    private bool _xrIsFocused;
...
```

## Our updated ready function

We add a few things to the ready function.

If we're using the mobile or forward+ renderer we set the viewport's vrs_mode to VRS_XR.
On platforms that support this, this will enable foveated rendering.

If we're using the compatibility renderer, we check if the OpenXR foveated rendering settings
are configured and if not, we output a warning.
See OpenXR Settings for further details.

We hook up a number of signals that will be emitted by the XRInterface.
We'll provide more detail about these signals as we implement them.

We also quit our application if we couldn't successfully initialise OpenXR.
Now this can be a choice.
If you are making a mixed mode game you setup the VR mode of your game on success,
and setup the non-VR mode of your game on failure.
However, when running a VR only application on a standalone headset,
it is nicer to exit on failure than to hang the system.

```
...
# Called when the node enters the scene tree for the first time.
func _ready():
    xr_interface = XRServer.find_interface("OpenXR")
    if xr_interface and xr_interface.is_initialized():
        print("OpenXR instantiated successfully.")
        var vp : Viewport = get_viewport()
        # Enable XR on our viewport
        vp.use_xr = true
        # Make sure v-sync is off, v-sync is handled by OpenXR
        DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED)
        # Enable VRS
        if RenderingServer.get_rendering_device():
            vp.vrs_mode = Viewport.VRS_XR
        elif int(ProjectSettings.get_setting("xr/openxr/foveation_level")) == 0:
            push_warning("OpenXR: Recommend setting Foveation level to High in Project Settings")
        # Connect the OpenXR events
        xr_interface.session_begun.connect(_on_openxr_session_begun)
        xr_interface.session_visible.connect(_on_openxr_visible_state)
        xr_interface.session_focussed.connect(_on_openxr_focused_state)
        xr_interface.session_stopping.connect(_on_openxr_stopping)
        xr_interface.pose_recentered.connect(_on_openxr_pose_recentered)
    else:
        # We couldn't start OpenXR.
        print("OpenXR not instantiated!")
        get_tree().quit()
...
```

```
...
    /// 
    /// Called when the node enters the scene tree for the first time.
    /// 
    public override void _Ready()
    {
        _xrInterface = (OpenXRInterface)XRServer.FindInterface("OpenXR");
        if (_xrInterface != null && _xrInterface.IsInitialized())
        {
            GD.Print("OpenXR instantiated successfully.");
            var vp = GetViewport();
            // Enable XR on our viewport
            vp.UseXR = true;
            // Make sure v-sync is off, v-sync is handled by OpenXR
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            // Enable VRS
            if (RenderingServer.GetRenderingDevice() != null)
            {
                vp.VrsMode = Viewport.VrsModeEnum.XR;
            }
            else if ((int)ProjectSettings.GetSetting("xr/openxr/foveation_level") == 0)
            {
                GD.PushWarning("OpenXR: Recommend setting Foveation level to High in Project Settings");
            }
            // Connect the OpenXR events
            _xrInterface.SessionBegun += OnOpenXRSessionBegun;
            _xrInterface.SessionVisible += OnOpenXRVisibleState;
            _xrInterface.SessionFocussed += OnOpenXRFocusedState;
            _xrInterface.SessionStopping += OnOpenXRStopping;
            _xrInterface.PoseRecentered += OnOpenXRPoseRecentered;
        }
        else
        {
            // We couldn't start OpenXR.
            GD.Print("OpenXR not instantiated!");
            GetTree().Quit();
        }
    }
...
```

## On session begun

This signal is emitted by OpenXR when our session is setup.
This means the headset has run through setting everything up and is ready to begin receiving content from us.
Only at this time various information is properly available.

The main thing we do here is to check our headset's refresh rate.
We also check the available refresh rates reported by the XR runtime to determine if we want to set our headset to a higher refresh rate.

Finally we match our physics update rate to our headset update rate.
Godot runs at a physics update rate of 60 updates per second by default while headsets run at a minimum of 72,
and for modern headsets often up to 144 frames per second.
Not matching the physics update rate will cause stuttering as frames are rendered without objects moving.

```
...
# Handle OpenXR session ready
func _on_openxr_session_begun() -> void:
    # Get the reported refresh rate
    var current_refresh_rate = xr_interface.get_display_refresh_rate()
    if current_refresh_rate > 0:
        print("OpenXR: Refresh rate reported as ", str(current_refresh_rate))
    else:
        print("OpenXR: No refresh rate given by XR runtime")
    # See if we have a better refresh rate available
    var new_rate = current_refresh_rate
    var available_rates : Array = xr_interface.get_available_display_refresh_rates()
    if available_rates.size() == 0:
        print("OpenXR: Target does not support refresh rate extension")
    elif available_rates.size() == 1:
        # Only one available, so use it
        new_rate = available_rates[0]
    else:
        for rate in available_rates:
            if rate > new_rate and rate <= maximum_refresh_rate:
                new_rate = rate
    # Did we find a better rate?
    if current_refresh_rate != new_rate:
        print("OpenXR: Setting refresh rate to ", str(new_rate))
        xr_interface.set_display_refresh_rate(new_rate)
        current_refresh_rate = new_rate
    # Now match our physics rate
    Engine.physics_ticks_per_second = current_refresh_rate
...
```

```
...
    /// 
    /// Handle OpenXR session ready
    /// 
    private void OnOpenXRSessionBegun()
    {
        // Get the reported refresh rate
        var currentRefreshRate = _xrInterface.DisplayRefreshRate;
        GD.Print(currentRefreshRate > 0.0F
            ? $"OpenXR: Refresh rate reported as {currentRefreshRate}"
            : "OpenXR: No refresh rate given by XR runtime");
        // See if we have a better refresh rate available
        var newRate = currentRefreshRate;
        var availableRates = _xrInterface.GetAvailableDisplayRefreshRates();
        if (availableRates.Count == 0)
        {
            GD.Print("OpenXR: Target does not support refresh rate extension");
        }
        else if (availableRates.Count == 1)
        {
            // Only one available, so use it
            newRate = (float)availableRates[0];
        }
        else
        {
            GD.Print("OpenXR: Available refresh rates: ", availableRates);
            foreach (float rate in availableRates)
            {
                if (rate > newRate && rate <= MaximumRefreshRate)
                {
                    newRate = rate;
                }
            }
        }
        // Did we find a better rate?
        if (currentRefreshRate != newRate)
        {
            GD.Print($"OpenXR: Setting refresh rate to {newRate}");
            _xrInterface.DisplayRefreshRate = newRate;
            currentRefreshRate = newRate;
        }
        // Now match our physics rate
        Engine.PhysicsTicksPerSecond = (int)currentRefreshRate;
    }
...
```

## On visible state

This signal is emitted by OpenXR when our game becomes visible but is not focused.
This is a bit of a weird description in OpenXR but it basically means that our game has just started
and we're about to switch to the focused state next,
that the user has opened a system menu or the user has just took their headset off.

On receiving this signal we'll update our focused state,
we'll change the process mode of our node to disabled which will pause processing on this node and its children,
and emit our focus_lost signal.

If you've added this script to your root node,
this means your game will automatically pause when required.
If you haven't, you can connect a method to the signal that performs additional changes.

Note

While your game is in visible state because the user has opened a system menu,
Godot will keep rendering frames and head tracking will remain active so your game will remain visible in the background.
However controller and hand tracking will be disabled until the user exits the system menu.

```
...
# Handle OpenXR visible state
func _on_openxr_visible_state() -> void:
    # We always pass this state at startup,
    # but the second time we get this it means our player took off their headset
    if xr_is_focussed:
        print("OpenXR lost focus")
        xr_is_focussed = false
        # pause our game
        get_tree().paused = true
        emit_signal("focus_lost")
...
```

```
...
    /// 
    /// Handle OpenXR visible state
    /// 
    private void OnOpenXRVisibleState()
    {
        // We always pass this state at startup,
        // but the second time we get this it means our player took off their headset
        if (_xrIsFocused)
        {
            GD.Print("OpenXR lost focus");
            _xrIsFocused = false;
            // Pause our game
            GetTree().Paused = true;
            EmitSignal(SignalName.FocusLost);
        }
    }
...
```

## On focussed state

This signal is emitted by OpenXR when our game gets focus.
This is done at the completion of our startup,
but it can also be emitted when the user exits a system menu, or put their headset back on.

Note also that when your game starts while the user is not wearing their headset,
the game stays in 'visible' state until the user puts their headset on.

Warning

It is thus important to keep your game paused while in visible mode.
If you don't the game will keep on running while your user isn't interacting with your game.
Also when the game returns to the focused mode,
suddenly all controller and hand tracking is re-enabled and could have game breaking consequences
if you do not react to this accordingly.
Be sure to test this behavior in your game!

While handling our signal we will update the focuses state, unpause our node and emit our focus_gained signal.

```
...
# Handle OpenXR focused state
func _on_openxr_focused_state() -> void:
    print("OpenXR gained focus")
    xr_is_focussed = true
    # unpause our game
    get_tree().paused = false
    emit_signal("focus_gained")
...
```

```
...
    /// 
    /// Handle OpenXR focused state
    /// 
    private void OnOpenXRFocusedState()
    {
        GD.Print("OpenXR gained focus");
        _xrIsFocused = true;
        // Un-pause our game
        GetTree().Paused = false;
        EmitSignal(SignalName.FocusGained);
    }
...
```

## On stopping state

This signal is emitted by OpenXR when we enter our stop state.
There are some differences between platforms when this happens.
On some platforms this is only emitted when the game is being closed.
But on other platforms this will also be emitted every time the player takes off their headset.

For now this method is only a place holder.

```
...
# Handle OpenXR stopping state
func _on_openxr_stopping() -> void:
    # Our session is being stopped.
    print("OpenXR is stopping")
...
```

```
...
    /// 
    /// Handle OpenXR stopping state
    /// 
    private void OnOpenXRStopping()
    {
        // Our session is being stopped.
        GD.Print("OpenXR is stopping");
    }
...
```

## On pose recentered

This signal is emitted by OpenXR when the user requests their view to be recentered.
Basically this communicates to your game that the user is now facing forward
and you should re-orient the player so they are facing forward in the virtual world.

As doing so is dependent on your game, your game needs to react accordingly.

All we do here is emit the pose_recentered signal.
You can connect to this signal and implement the actual recenter code.
Often it is enough to call center_on_hmd().

```
...
# Handle OpenXR pose recentered signal
func _on_openxr_pose_recentered() -> void:
    # User recentered view, we have to react to this by recentering the view.
    # This is game implementation dependent.
    emit_signal("pose_recentered")
```

```
...
    /// 
    /// Handle OpenXR pose recentered signal
    /// 
    private void OnOpenXRPoseRecentered()
    {
        // User recentered view, we have to react to this by recentering the view.
        // This is game implementation dependent.
        EmitSignal(SignalName.PoseRecentered);
    }
}
```

And that finished our script. It was written so that it can be re-used over multiple projects.
Just add it as the script on your main node (and extend it if needed)
or add it on a child node specific for this script.
# AR / Passthrough

Augmented Reality is supported through various methods depending on the capabilities of the hardware.

Headsets such as the Magic Leap and glasses such as TiltFive show the rendered result on
see-through displays [https://en.wikipedia.org/wiki/See-through_display] allowing the user
to see the real world.

Headsets such as the Quest, HTC Elite, and Lynx R1 implement this through a technique called video passthrough,
where cameras record the real world and these images are used as the background on top of which our rendered
result is used.

Note

Passthrough is implemented very differently across platforms.

In Godot 4.3 we have implemented a unified approach that is explained on this help page
so you don't need to worry about these differences, the XRInterface
implementation is now responsible for applying the correct platform-dependent method [1].

For headsets such as the Meta Quest and HTC Elite you will need to use the
OpenXR vendors plugin v3.0.0 [https://github.com/GodotVR/godot_openxr_vendors/releases]
or later to enable video passthrough.

For backwards compatibility the old API for passthrough is still available but it is recommended
to follow the new instructions below.

## Environment blend modes

The way we configure VR or AR functionality is through setting the environment blend mode.
This mode determines how the (real world) environment is blended with the virtual world.

Blend mode | Description
XR_ENV_BLEND_MODE_OPAQUE | The rendered image is opaque, we do not see the real world. We're in VR mode.
This will turn off passthrough if video-passthrough is used.
XR_ENV_BLEND_MODE_ADDITIVE | The rendered image is added to the real world and will look semi transparent.
This mode is generally used with see-through devices that are unable to obscure
the real world.
This will turn on passthrough if video-passthrough is used.
XR_ENV_BLEND_MODE_ALPHA_BLEND | The rendered image is alpha blended with the real world.
On see-through devices that support this, the alpha will control the translucency
of the optics.
On video-passthrough devices alpha blending is applied with the video image.
passthrough will also be enabled if applicable.

You can set the environment blend mode for your application through the environment_blend_mode
property of the XRInterface instance.

You can query the supported blend modes on the hardware using the
get_supported_environment_blend_modes property on the same instance.

## Configuring your background

When setting the blend mode to XR_ENV_BLEND_MODE_ALPHA_BLEND you must set
the transparent_bg property on Viewport to true.
When using the XR_ENV_BLEND_MODE_ADDITIVE blend mode you should set your
background color to black.

Either solution will result in the background rendering not contributing to lighting.
It is thus also recommended you adjust your environment settings accordingly and ensure
there is adequate ambient light set to illuminate your scene.

Note

Some AR SDKs do provide ambient lighting information or even provide a full radiance
map to allow for real world reflections in your virtual objects.
The core Godot XR functionality doesn't currently have support for this, however this
functionality can be exposed through plugins.

## OpenXR specific

In OpenXR you can configure the default blend mode you want to use.
Godot will select this blend mode at startup if available.
If not available Godot will default to the first supported blend mode provided
by the XR runtime.

![../../_images/openxr_default_blend_mode.png](../../_images/openxr_default_blend_mode.png)

For passthrough devices OpenXR requires additional settings to be configured.
These settings are platform-dependent and provided through the OpenXR vendors plugin.

For example, these are the settings required on Meta Quest:

![../../_images/openxr_export_passthrough.png](../../_images/openxr_export_passthrough.png)

The Passthrough setting defines whether passthrough is supported or even required.

The Boundary Mode allows you to define whether the guardian is needed,
disabling this fully requires passthrough to be enabled at all times.

## Putting it together

Putting the above together we can use the following code as a base:

```gdscript
@onready var viewport : Viewport = get_viewport()
@onready var environment : Environment = $WorldEnvironment.environment
func switch_to_ar() -> bool:
    var xr_interface: XRInterface = XRServer.primary_interface
    if xr_interface:
        var modes = xr_interface.get_supported_environment_blend_modes()
        if XRInterface.XR_ENV_BLEND_MODE_ALPHA_BLEND in modes:
            xr_interface.environment_blend_mode = XRInterface.XR_ENV_BLEND_MODE_ALPHA_BLEND
            viewport.transparent_bg = true
        elif XRInterface.XR_ENV_BLEND_MODE_ADDITIVE in modes:
            xr_interface.environment_blend_mode = XRInterface.XR_ENV_BLEND_MODE_ADDITIVE
            viewport.transparent_bg = false
    else:
        return false
    environment.background_mode = Environment.BG_COLOR
    environment.background_color = Color(0.0, 0.0, 0.0, 0.0)
    environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    return true
func switch_to_vr() -> bool:
    var xr_interface: XRInterface = XRServer.primary_interface
    if xr_interface:
        var modes = xr_interface.get_supported_environment_blend_modes()
        if XRInterface.XR_ENV_BLEND_MODE_OPAQUE in modes:
            xr_interface.environment_blend_mode = XRInterface.XR_ENV_BLEND_MODE_OPAQUE
        else:
            return false
    viewport.transparent_bg = false
    environment.background_mode = Environment.BG_SKY
    environment.ambient_light_source = Environment.AMBIENT_SOURCE_BG
    return true
```

## Shadow to opacity

Shadow to opacity is a render mode for Godot spatial shaders
that was introduced in Godot 3 specifically for AR.
It is a special render mode where the more a surface is in shadow,
the more opaque the surface becomes. When a surface is fully lit,
the surface becomes fully transparent and thus shows the real world.

However the surface is rendered during the opaque state effectively.
This has two consequences:

- As both the depth buffer and color buffer are written to, we occlude
any geometry behind our surface even when fully transparent.
- As we are making the surface opaque if in shadow, we can have virtual
objects cast shadows on real world objects [2].

![Image showing shadow to opacity being used to show the user's desk.](../../_images/xr_passthrough_example.png)

Image showing shadow to opacity being used to show the user's desk.

This enabled the following use cases:

- You can render a box mesh around a real world table, this ensures the
table remains visible even if a virtual object is placed underneath it.
The virtual object will be correctly occluded.
Placing a virtual object on top of the real world table, will result in
a shadow being cast on the table.
- You can use a shader with this render mode when render a hand mesh
using the hand tracking functionality, and ensure your hands properly
occlude virtual objects.

The following shader code is a good base for this functionality:

```glsl
shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, shadow_to_opacity;
void fragment() {
    ALBEDO = vec3(0.0, 0.0, 0.0);
}
```

[1]
Restrictions may apply depending on XR interface implementation.

[2]
This feature is still being perfected.
# Where to go from here

Now that we have the basics covered there are several options to look at for your XR game dev journey:

- You can take a look at the Advanced topics section.
- You can look at a number of XR demos here [https://github.com/godotengine/godot-demo-projects/tree/master/xr].
- You can find 3rd party tutorials on our Tutorials and resources page.

## Godot OpenXR vendor plugin

The vendor plugin isn't just for deploying to Android.
In the vendor plugin, we implement many OpenXR vendor extensions that unlock unique features on certain devices,
or features that are new enough that a standardized implementation is not available yet.

Together with the OpenXR working group we maintain a
client support matrix [https://github.khronos.org/OpenXR-Inventory/extension_support.html#client_matrix] that lists
all the OpenXR extensions Godot supports and whether they require the vendor plugin.

## XR Toolkits

There are various XR toolkits available that implement more complex XR logic ready for you to use.
We have a small introduction to Godot XR Tools that you can look at,
a toolkit developed by core contributors of Godot.

There are more toolkits available for Godot:

- Godot XR handtracking toolkit [https://github.com/RevolNoom/godot_xr_handtracking] (GDScript)
- Godot XR Kit [https://github.com/patrykkalinowski/godot-xr-kit] (GDScript)
- Godot XR Tools [https://github.com/godotvr/godot-xr-tools] (GDScript)
- NXR [https://github.com/stumpynub/NXR] (C#)
# OpenXR Settings

OpenXR has its own set of settings that are applied when OpenXR starts.
While it is possible for OpenXR extensions implemented through Godot plugins to add additional settings,
we will only discuss the settings in the core of Godot here.

![../../_images/openxr_settings.png](../../_images/openxr_settings.png)

## General settings

### Enabled

This setting enables the OpenXR module when Godot starts.
This is required when the Vulkan backend is used.
For other backends you can enable OpenXR at any time by calling initialize on the OpenXRInterface.

This also needs to be enabled to get access to the action map editor.

You can use the --xr-mode on command line switch to force this to on.

### Default Action Map

This specifies the path of the action map file that OpenXR will load and communicate to the XR Runtime.

### Form Factor

This specifies whether your game is designed for:

- Head Mounted devices such as a Meta Quest, Valve Index, or Magic Leap,
- Handheld devices such as phones.

If the device on which you run your game does not match the selection here, OpenXR will fail to initialise.

### View Configuration

This specifies the view configuration your game is designed for:

- Mono, your game provides a single image output. E.g. phone based AR;
- Stereo, your game provides stereo image output. E.g. head mounted devices.

If the device on which you run your game does not match the selection here, OpenXR will fail to initialise.

Note

OpenXR has additional view configurations for very specific devices that Godot doesn't support yet.
For instance, Varjo headsets have a quad view configuration that outputs two sets of stereo images.
These may be supported in the near future.

### Reference Space

Within XR all elements like the player's head and hands are tracked within a tracking volume.
At the base of this tracking volume is our origin point, which maps our virtual space to the real space.
There are however different scenarios that place this point in different locations,
depending on the XR system used.
In OpenXR these scenarios are well defined and selected by setting a reference space.

#### Local

The local reference space places our origin point at the player's head by default.
Some XR runtimes will do this each time your game starts, others will make the position persist over sessions.

This reference space however does not prevent the user from walking away so you will need to detect if the user does so
if you wish to prevent the user from leaving the vehicle they are controlling, which could potentially be game breaking.

This reference space is the best option for games like flight simulators or racing simulators
where we want to place the XROrigin3D node where the player's head should be.

When the user enacts the recenter option on their headset, the method of which is different per XR runtime,
the XR runtime will move the XRCamera3D to the XROrigin3D node.
The OpenXRInterface will also emit the pose_recentered signal
so your game can react accordingly.

Note

Any other XR tracked elements such as controllers or anchors will also be adjusted accordingly.

Warning

You should not call center_on_hmd when using this reference space.

#### Stage

The stage reference space is our default reference space and places our origin point at the center of our play space.
For XR runtimes that allow you to draw out a guardian boundary this location and its orientation is often set by the user.
Other XR runtimes may decide on the placement of this point by other means.
It is however a stationary point in the real world.

This reference space is the best option for room scale games where the user is expected to walk around a larger space,
or for games where there is a need to switch between game modes.
See Room Scale for more information.

When the user enacts the recenter option on their headset, the method of which is different per XR runtime,
the XR runtime will not change the origin point.
The OpenXRInterface will emit the pose_recentered signal
and it is up to the game to react appropriately.
Not doing so will prevent your game from being accepted on various stores.

In Godot you can do this by calling the center_on_hmd function on the XRServer:

- Calling XRServer.center_on_hmd(XRServer.RESET_BUT_KEEP_TILT, false) will move the XRCamera3D node
to the XROrigin3D node similar to the Local reference space.
- Calling XRServer.center_on_hmd(XRServer.RESET_BUT_KEEP_TILT, true) will move the XRCamera3D node
above the XROrigin3D node keeping the player's height, similar to the Local Floor reference space.

Note

Any other XR tracked elements such as controllers or anchors will also be adjusted accordingly.

#### Local Floor

The local floor reference space is similar to the local reference space as it positions the origin point where the player is.
In this mode however the height of the player is kept.
Same as with the local reference space, some XR runtimes will persist this location over sessions.

It is thus not guaranteed the player will be standing on the origin point,
the only guarantee is that they were standing there when the user last recentered.
The player is thus also free to walk away.

This reference space is the best option of games where the user is expected to stand in the same location
or for AR type games where the user's interface elements are bound to the origin node
and are quickly placed at the player's location on recenter.

When the user enacts the recenter option on their headset, the method of which is different per XR runtime,
the XR runtime will move the XRCamera3D above the XROrigin3D node
but keeping the player's height.
The OpenXRInterface will also emit the pose_recentered signal
so your game can react accordingly.

Warning

Be careful using this mode in combination with virtual movement of the player.
The user recentering in this scenario can be unpredictable unless you counter the move when handling the recenter signal.
This can even be game breaking as the effect in this scenario would be the player teleporting to whatever abstract location
the origin point was placed at during virtual movement, including the ability for players teleporting into
locations that should be off limits.
It is better to use the Stage mode in this scenario and limit resetting to orientation only when a pose_recentered signal is received.

Note

Any other XR tracked elements such as controllers or anchors will also be adjusted accordingly.

Warning

You should not call center_on_hmd when using this reference space.

### Environment Blend Mode

The environment blend mode defines how our rendered output is blended into "the real world" provided this is supported by the headset.

- Opaque means our output obscures the real world, we are in VR mode.
- Additive means our output is added to the real world,
this is an AR mode where optics do not allow us to fully obscure the real world (e.g. Hololens),
- Alpha means our output is blended with the real world using the alpha output (viewport should have transparent background enabled),
this is an AR mode where optics can fully obscure the real world (Magic Leap, all pass through devices, etc.).

If a mode is selected that is not supported by the headset, the first available mode will be selected.

Note

Some OpenXR devices have separate systems for enabling/disabling passthrough.
From Godot 4.3 onwards selecting the alpha blend mode will also perform these extra steps.
This does require the latest vendor plugin to be installed.

### Foveation Level

Sets the foveation level used when rendering provided this feature is supported by the hardware used.
Foveation is a technique where the further away from the center of the viewport we render content, the lower resolution we render at.
Most XR runtimes only support fixed foveation, but some will take eye tracking into account and use the focal point for this effect.

The higher the level, the better the performance gains, but also the more reduction in quality there is in the user's peripheral vision.

Note

Compatibility renderer only,
for Mobile and Forward+ renderer, set the vrs_mode property on Viewport to VRS_XR.

Warning

This feature is disabled if post effects are used such as glow, bloom, or DOF.

### Foveation Dynamic

When enabled the foveation level will be adjusted automatically depending on current GPU load.
It will be adjusted between low and the select foveation level in the previous setting.
It is therefore best to combine this setting with foveation level set to high.

Note

Compatibility renderer only

### Submit Depth Buffer

If enabled an OpenXR supplied depth buffer will be used while rendering which is submitted alongside the rendered image.
The XR runtime can use this for improved reprojection.

Note

Enabling this feature will disable stencil support during rendering.
Not many XR runtimes make use of this,
it is advised to leave this setting off unless it provides noticeable benefits for your use case.

### Startup Alert

If enabled, this will result in an alert message presented to the user if OpenXR fails to start.
We don't always receive feedback from the XR system as to why starting fails. If we do, we log this to the console.
Common failure reasons are:

- No OpenXR runtime is installed on the host system.
- Microsoft's WMR OpenXR runtime is currently active, this only supports DirectX and will fail if OpenGL or Vulkan is used.
- SteamVR is used but no headset is connected/turned on.

Disable this if you support a fallback mode in your game so it can be played in desktop mode when no VR headset is connected,
or if you're handling the failure condition yourself by checking OpenXRInterface.is_initialized().

## Extensions

This subsection allows you to enable to various optional OpenXR extensions. Keep in
mind that the extensions will only work if the OpenXR runtime (SteamVR, Oculus, etc)
the project is ran with supports them.

### Debug Utils

Enabling this will log debug messages from the XR runtime.

### Debug Message Types

This allows you to choose which debug messages are logged.

### Frame Synthesis

When enabled, provided it's supported by the XR runtime, lower resolution motion
vector and depth buffers are rendered and provided to the XR runtime. The XR
runtime can now inject reprojection frames and compensate for lower framerates.

It currently has the following limitations:

- Does NOT work in the Forward+ renderer.
- Only works with stereo rendering.

### Hand Tracking

This enables the hand tracking extension when supported by the device used. This is on by default for legacy reasons.
The hand tracking extension provides access to data that allows you to visualise the user's hands with correct finger positions.
Depending on platform capabilities the hand tracking data can be inferred from controller inputs, come from data gloves,
come from optical hand tracking sensors or any other applicable source.

If your game only supports controllers this should be turned off.

See the page on hand tracking for additional details.

### Hand Tracking Unobstructed Data Source

Enabling this means hand tracking may use the exact position of fingers, usually
what a headset camera sees.

### Hand Tracking Controller Data Source

Enabling this means hand tracking may use the controller itself, and infer where
fingers are based on controller input or sensors on the controller.

### Hand Interaction Profile

Enabling this extension allows the use of two new hand tracking poses. Pinch pose
which is the location between the thumb and index finger pointing forward, and poke
pose which is at the tip of the index finger.

This also allows 3 more gesture based inputs. Pinch, when the user pinches their
thumb and index finger together. Aim activation, when the index finger is fully
extended. And Grasps, when the user makes a fist.

When a hand interaction profile and controller interaction profile are supplied, the
runtime will switch between profiles depending on if optical tracking is used or if
the user is holding a controller.

If only a hand interaction profile is supplied any runtime should use hand
interaction even if a controller is being held.

### Spatial Entities

This extension and its settings are used to obtain and interact with
information about the user's real world environment. You can find more detailed
information on how it works on the spatial entities page.

### Eye Gaze Interaction

This enables the eye gaze interaction extension when supported by the device used.
When enabled we will get feedback from eye tracking through a pose situated between the user's eyes
orientated in the direction the user is looking. This will be a unified orientation.

In order to use this functionality you need to edit your action map and add a new pose action,
say eye_pose.
Now add a new interaction profile for the eye gaze interaction and map the eye_pose:

![../../_images/openxr_eye_gaze_interaction.png](../../_images/openxr_eye_gaze_interaction.png)

Don't forget to save!

Next add a new XRController3D node to your origin node
and set its tracker property to /user/eyes_ext
and set its pose property to eye_pose.

Now you can add things to this controller node such as a raycast, and control things with your eyes.

### Render Models

This extension is used to query the XR runtime for 3D assets of the hardware being
used, usually a controller, as well as the position of that hardware. You can find a
detailed guide on how to use it here.

## Binding Modifiers

These control whether or not binding modifiers can be used. Binding modifiers are
used to apply thresholds or offset values. You can find information on how to use
and set them up on the XR action map page here.

### Analog Threshold

Allow analog threshold binding modifiers.

### Dpad Binding

Allow D-pad binding modifiers.
# The XR action map

Godot has an action map feature as part of the XR system.
At this point in time this system is part of the OpenXR module.
There are plans to encompass WebXR into this in the near future hence we call it
the XR action map system in this document.
It implements the built-in action map system of OpenXR mostly exactly as it is offered.

The XR action map system exposes input, positional data and output for XR controllers
to your game/application.
It does this by exposing named actions that can be tailored to your game/application
and binding these to the actual inputs and outputs on your XR devices.

As the XR action map is currently part of the OpenXR module, OpenXR needs to be enabled
in your project settings to expose it:

![../../_images/openxr_enabled.png](../../_images/openxr_enabled.png)

You will then find the XR Action Map interface in the bottom of the screen:

![../../_images/xr_action_map.png](../../_images/xr_action_map.png)

Note

Godot's built-in input system has many things in common with the XR action map system.
In fact our original idea was to add functionality to the existing input system and
expose the data to the OpenXR action map system.
We may revisit that idea at some point but as it turns out there were just too many
problems to overcome.
To name a few:

> Godot's input system mainly centers around button inputs, XR adds triggers, axis,
> poses and haptics (output) into the mix.
> This would greatly complicate the input system with features that won't work for
> normal controllers or contrast with the current approach.
> It was felt this would lead to confusion for the majority of Godot users.
> Godot's input system works with raw input data that is parsed and triggers emitting
> actions.
> This input data is made available to the end user.
> OpenXR completely hides raw data and does all the parsing for us, we only get
> access to already parsed action data.
> This inconsistency is likely to lead to bugs when an unsuspecting user tries to use
> an XR device as a normal input device.
> Godot's input system allows changes to what inputs are bound to actions in runtime,
> OpenXR does not.
> Godot's input system is based on device ids which are meaningless in OpenXR.

This does mean that a game/application that mixes traditional inputs with XR
controllers will have a separation.
For most applications either one or the other is used and this is not seen as a problem.
In the end, it's a limitation of the system.

## The default action map

Godot will automatically create a default action map if no action map file is found.

Warning

This default map was designed to help developers port their XR games/applications from
Godot 3 to Godot 4.
As a result this map essentially binds all known inputs on all controllers supported by
default, to actions one on one.
This is not a good example of setting up an action map.
It does allow a new developer to have a starting point when they want to become
familiar with Godot XR.
It prevents having to design a proper action map for their game/application first.

For this walkthrough we're going to start with a blank action map.
You can delete the "Godot action set" entry at the top by pressing the trash can icon.
This will clear out all actions.
You might also want to remove the controllers that you do not wish to setup,
more on this later.

## Action sets

Note

Before we dive in, you will see the term XR runtime used throughout this document.
With XR runtime we mean the software that is controlling and interacting with
the AR or VR headset.
The XR runtime then exposes this to us through an API such as OpenXR.
So:

> for Steam this is SteamVR,
> for Meta on desktop this is the Oculus Client (including when using Quest link),
> for Meta on Quest this is the Quest's native OpenXR client,
> on Linux this could be Monado, etc.

The action map allows us to organize our actions in sets.
Each set can be enabled or disabled on its own.

The concept here is that you could have different sets that provide bindings
in different scenarios.
You could have:

> a Character control set for when you're walking around,
> a Vehicle control set for when you're operating a vehicle,
> a Menu set for when a menu is open.

Only the action set applicable to the current state of your game/application
can then be enabled.

This is especially important if you wish to bind the same input on a controller
to a different action.
For instance:

> in your Character control set you may have an action Jump,
> in your Vehicle control set you may have an action Accelerate,
> in your Menu set you may have an action Select.

All are bound to the trigger on your controller.

OpenXR will only bind an input or output to a single action.
If the same input or output is bound to multiple actions the one in the active action set
with the highest priority will be the one updated/used.
So in our above example it will thus be important that only one action set is active.

For your first XR game/application we highly recommend starting with just
a single action set and to not over-engineer things.

For our walkthrough in this document we will thus create a single action set
called my_first_action_set.
We do this by pressing the Add action set button:

![../../_images/xr_my_first_action_set.png](../../_images/xr_my_first_action_set.png)

The columns in our table are as follows:

Col | Value | Description
1 | my_first_action_set | This is the internal name of the action set.
OpenXR doesn't specify specific restrictions on this name other than size, however
some XR runtimes will not like spaces or special characters.
2 | My first action set | This is a human-readable name for the action set.
Some XR runtimes will display this name to the end user, for example in
configuration dialogs.
3 | 0 | This is the priority of the action set.
If multiple active action sets have actions bound to the same controller's inputs or
outputs, the action set with the highest priority value will determine the action
that is updated.

## Actions

In the XR action map, actions are the entities that your game/application will
interact with.
For instance, we can define an action Shoot and the input bound to that action will
trigger the button_pressed signal on the relevant XRController3D
node in your scene with Shoot as the name parameter of the signal.

You can also poll the current state of an action.
XRController3D for instance has
an is_button_pressed method.

Actions can be used for both input and output and each action has a type that defines
its behavior.

- The Bool type is used for discrete input like buttons.
- The Float type is used for analogue input like triggers.

These two are special as they are the only ones that are interchangeable.
OpenXR will handle conversions between Bool and Float inputs and actions.
You can get the value of a Float type action by calling the method get_float on
your XRController3D node.
It emits the input_float_changed signal when changed.

Note

Where analogue inputs are queried as buttons a threshold is applied.
This threshold is currently managed exclusively by the XR runtime.
There are plans to extend Godot to provide some level of control over these thresholds
in the future.

The Vector2 type defines the input as an axis input.
Touchpads, thumbsticks and similar inputs are exposed as vectors.
You can get the value of a Vector2 type action by calling the method get_vector2
on your XRController3D node.
It emits the input_vector2_changed signal when changed.

The Pose type defines a spatially tracked input.
Multiple "pose" inputs are available in OpenXR: aim, grip and palm.
Your XRController3D node is automatically positioned based
on the pose action assigned to pose property of this node.
More about poses later.

Note

The OpenXR implementation in Godot also exposes a special pose called Skeleton.
This is part of the hand tracking implementation.
This pose is exposed through the skeleton action that is supported outside of the
action map system.
It is thus always present if hand tracking is supported.
You don't need to bind actions to this pose to use it.

Finally, the only output type is Haptic and it allows us to set the intensity of
haptic feedback, such as controller vibration.
Controllers can have multiple haptic outputs and support for haptic vests is coming
to OpenXR.

So lets add an action for our aim pose, we do this by clicking on the + button for
our action set:

![../../_images/xr_aim_pose.png](../../_images/xr_aim_pose.png)

The columns in our table are as follows:

Col | Value | Description
1 | aim_pose | This is the internal name of the action.
OpenXR doesn't specify specific restrictions on this name other then size, however
some XR runtimes will not like spaces or special characters.
2 | Aim pose | This is a human-readable name for the action.
Some XR runtimes will display this name to the end user, for example in
configuration dialogs.
3 | Pose | The type of this action.

OpenXR defines a number of bindable input poses that are commonly available
for controllers.
There are no rules for which poses are supported for different controllers.
The poses OpenXR currently defines are:

> The aim pose on most controllers is positioned slightly in front of the controller
> and aims forward.
> This is a great pose to use for laser pointers or to align the muzzle of a weapon
> with.
> The grip pose on most controllers is positioned where the grip button is placed on
> the controller.
> The orientation of this pose differs between controllers and can differ for the same
> controller on different XR runtimes.
> The palm pose on most controllers is positioned in the center of the palm of the hand
> holding the controller.
> This is a new pose that is not available on all XR runtimes.

Note

If hand tracking is used, there are currently big differences in implementations
between the different XR runtimes.
As a result the action map is currently not suitable for hand tracking. Work is being
done on this so stay tuned.

Let's complete our list of actions for a very simple shooting game/application:

![../../_images/xr_all_actions.png](../../_images/xr_all_actions.png)

The actions we have added are:

> movement, which allows the user to move around outside of normal room scale tracking.
> grab, which detects that the user wants to hold something.
> shoot, which detects that the user wants to fire the weapon they are holding.
> haptic, which allows us to output haptic feedback.

Now note that we don't distinguish between the left and right hand.
This is something that is determined at the next stage.
We've implemented the action system in such a way that you can bind the same action
to both hands.
The appropriate XRController3D node will emit the signal.

Warning

For both grab and shoot we've used the Bool type.
As mentioned before, OpenXR does automatic conversions from an analogue controls
however not all XR Runtimes currently apply sensible thresholds.

We recommend as a workaround to use the Float type when interacting with triggers
and grip buttons and apply your own threshold.

For buttons like A/B/X/Y and similar where there is no analogue option, the Bool
type works fine.

Note

You can bind the same action to multiple inputs for the same controller on the same
profile.
In this case the XR runtime will attempt to combine the inputs.

- For Bool inputs, this will perform an OR operation between the buttons.
- For Float inputs, this will take the highest value of the bound inputs.
- The behavior for Pose inputs is undefined, but the first bound input is likely to
be used.

You shouldn't bind multiple actions of the same action set to the same controller input.
If you do this, or if actions are bound from multiple action sets but they have
overlapping priorities, the behavior is undefined.
The XR runtime may simply not accept your action map, or it may take this on a first
come first serve basis.

We are still investigating the restrictions around binding multiple actions to the same
output as this scenario makes sense.
The OpenXR specification seems to not allow this.

Now that we have our basic actions defined, it's time to hook them up.

## Profiles

In OpenXR controller bindings are captured in so-called "Interaction Profiles".
We've shortened it to "Profiles" because it takes up less space.

This generic name is chosen because controllers don't cover the entire system.
Currently there are also profiles for trackers, remotes and tracked pens.
There are also provisions for devices such as treadmills, haptic vests and such even though those are not part of the specification yet.

Warning

It is important to know that OpenXR has strict checking on supported devices.
The core specification identifies a number of controllers and similar devices with
their supported inputs and outputs.
Every XR runtime must accept these interaction profiles even if they aren't applicable.

New devices are added through extensions and XR runtimes must specify which ones they
support.
XR runtimes that do not support a device added through extensions will not accept these
profiles.
XR runtimes that do not support added input or output types will often crash if
supplied.

As such Godot keeps meta data of all available devices, their inputs and outputs and
which extension adds support for them.
You can create interaction profiles for all devices you wish to support.
Godot will filter out those not supported by the XR runtime the user is using.

This does mean that in order to support new devices, you might need to update to a more
recent version of Godot.

It is however also important to note that the action map has been designed
with this in mind.
When new devices enter the market, or when your users use devices that you
do not have access to, the action map system relies on the XR runtime.
It is the XR runtime's job to choose the best fitting interaction profile that has
been specified and adapt it for the controller the user is using.

How the XR runtime does this is left to the implementation of the runtime and there
are thus vast differences between the runtimes.
Some runtimes might even permit users to edit the bindings themselves.

A common approach for a runtime is to look for a matching interaction profile first.
If this is not found it will check the most common profiles such as that of
the "Touch controller" and do a conversion.
If all else fails, it will check the generic "Simple controller".

Note

There is an important conclusion to be made here:
When a controller is found, and the action map is applied to it, the XR runtime is not
limited to the exact configurations you set up in Godot's action map editor.
While the runtime will generally choose a suitable mapping based on one of the bindings
you set up in the action map, it can deviate from it.

For example, when the Touch controller profile is used any of the following scenarios
could be true:

> we could be using a Quest 1 controller,
> we could be using a Quest 2 controller,
> we could be using a Quest Pro controller but no Quest Pro profile was given or the
> XR runtime being used does not support the Quest Pro controller,
> it could be a completely different controller for which no profile was given but
> the XR runtime is using the touch bindings as a base.

Ergo, there currently is no way to know with certainty,
which controller the user is actually using.

Warning

Finally, and this trips up a lot of people, the bindings aren't set in stone.
It is fully allowed, and even expected, that an XR runtime allows a user
to customise the bindings.

At the moment none of the XR runtimes offer this functionality though SteamVR has
an existing UI from OpenVRs action map system that is still accessible.
This is actively being worked on however.

## Our first controller binding

Let's set up our first controller binding, using the Touch controller as an example.

Press "Add profile", find the Touch controller, and add it.
If it is not in the list, then it may already have been added.

![../../_images/xr_add_touch_controller.png](../../_images/xr_add_touch_controller.png)

Our UI now shows panels for both the left and right controllers.
The panels contain all of the possible inputs and outputs for each controller.
We can use the + next to each entry to bind it to an action:

![../../_images/xr_select_action.png](../../_images/xr_select_action.png)

Let's finish our configuration:

![../../_images/xr_touch_completed.png](../../_images/xr_touch_completed.png)

Each action is bound the given input or output for both controllers to indicate that
we support the action on either controller.
The exception is the movement action which is bound only to the right hand controller.
It is likely that we would want to use the left hand thumbstick for a different purpose,
say a teleport function.

In developing your game/application you have to account for the possibility that
the user changes the binding and binds the movement to the left hand thumbstick.

Also note that our shoot and grab boolean actions are linked to inputs of type Float.
As mentioned before OpenXR will do conversions between the two, but do read the warning
given on that subject earlier in this document.

Note

Some of the inputs seem to appear in our list multiple times.

For instance we can find the X button twice, once as X click and then
as X touch.
This is due to the Touch controller having a capacitive sensor.

- X touch will be true if the user is merely touching the X button.
- X click will be true when the user is actually pressing down on the button.

Similarly for the thumbstick we have:

- Thumbstick touch which will be true if the user is touching the thumbstick.
- Thumbstick which gives a value for the direction the thumbstick is pushed to.
- Thumbstick click which is true when the user is pressing down on the thumbstick.

It is important to note that only a select number of XR controllers support
touch sensors or have click features on thumbsticks.
Keep that in mind when designing your game/application.
Make sure these are used for optional features of your game/application.

## The simple controller

The "Simple controller" is a generic controller that OpenXR offers as a fallback.
We'll apply our mapping:

![../../_images/xr_simple_controller.png](../../_images/xr_simple_controller.png)

As becomes painfully clear, the simple controller is often far too simple
and falls short for anything but the simplest of VR games/applications.

This is why many XR runtimes only use it as a last resort and will attempt
to use bindings from one of the more popular systems as a fallback first.

Note

Due to the simple controller likely not covering the needs of your game,
it is tempting to provide bindings for every controller supported by OpenXR.
The default action map seems to suggest this as a valid course of action.
As mentioned before, the default action map was designed for ease of migration
from Godot 3.

It is the recommendation from the OpenXR Working Group that only bindings
for controllers actually tested by the developer are setup.
The XR runtimes are designed with this in mind.
They can perform a better job of rebinding a provided binding than
a developer can make educated guesses.
Especially as the developer can't test if this leads to a comfortable experience
for the end user.

This is our advice as well: limit your action map to the interaction profiles
for devices you have actually tested your game with.
The Oculus Touch controller is widely used as a fallback controller by many runtimes.
If you are able to test your game using a Meta Rift or Quest and add this profile
there is a high probability your game will work with other headsets.

## Binding Modifiers

One of the main goals of the action map is to remove the need for the application
to know the hardware used.
However, sometimes the hardware has physical differences that require inputs to
be altered in ways other than how they are bound to actions.
This need ranges from setting thresholds, to altering the inputs available
on a controller.

Binding modifiers are not enabled by default and require enabling in
the OpenXR project settings.
Also there is no guarantee that these modifiers are supported by every runtime.
You will need to consult the support for the runtimes you are targeting
and decide whether to rely on the modifiers or implement some form of fallback mechanism.

If you are targeting multiple runtimes that have support for the same controllers,
you may need to create separate action maps for each runtime.
You can control which action map Godot uses by using different export templates
for each runtime and using a custom feature tag
to set the action map.

In Godot, binding modifiers are divided into two groups:
modifiers that work on the interaction profile level,
and modifiers that work on individual bindings.

### Binding modifiers on an interaction profile

Binding modifiers that are applied to the whole interaction profile can be accessed
through the modifier button on the right side of the interaction profile editor.

![../../_images/openxr_ip_binding_modifier.png](../../_images/openxr_ip_binding_modifier.png)

You can add a new modifier by pressing the Add binding modifier button.

Warning

As Godot doesn't know which controllers and runtimes support a modifier,
there is no restriction to adding modifiers.
Unsupported modifiers will be ignored.

#### Dpad Binding modifier

The dpad binding modifier adds new inputs to an interaction profile for each joystick
and thumbpad input on this controller.
It turns the input into a dpad with separate up, down, left and right inputs
that are exposed as buttons:

![../../_images/openxr_thumbstick_dpad.png](../../_images/openxr_thumbstick_dpad.png)

Note

Inputs related to extensions are denoted with an asterix.

In order to use the dpad binding modifier you need to enable
the dpad binding modifier extension in project settings:

![../../_images/openxr_project_settings_dpad_modifier.png](../../_images/openxr_project_settings_dpad_modifier.png)

Enabling the extension is enough to make this functionality work using default settings.

Adding the modifier is optional and allows you to fine tune the way
the dpad functionality behaves.
You can add the modifier multiple times to set different settings for different inputs.

![../../_images/openxr_dpad_modifier.png](../../_images/openxr_dpad_modifier.png)

These settings are used as follows:

> Action Set defines the action set to which these settings are applied.
> Input Path defines the original input that is mapped to the new dpad inputs.
> Threshold specifies the threshold value that will enable a dpad action,
> e.g. a value of 0.6 means that if the distance from center goes above 0.6
> the dpad action is pressed.
> Threshold Released specifies the threshold value that will disable a dpad action,
> e.g. a value of 0.4 means that if the distance from center goes below 0.4
> the dpad action is released.
> Center Region specifies the distance from center that enabled the center action,
> this is only supported for trackpads.
> Wedge Angle specifies the angle of each wedge.
> A value of 90 degrees or lower means that up, down, left and right each have
> a separate slice in which they are in the pressed state.
> A value above 90 degrees means that the slices overlap and that multiple
> actions can be in the pressed state.
> Is Sticky, when enabled means that an action stays in the pressed state until
> the thumbstick or trackpad moves into another wedge even if it has left the wedge
> for that action.
> On Haptic lets us define a haptic output that is automatically activated
> when an action becomes pressed.
> Off Haptic lets us define a haptic output that is automatically activated
> when an action is released.

### Binding modifiers on individual bindings

Binding modifiers that are applied to individual bindings can be accessed through
the binding modifier button next to action attached to an input:

![../../_images/openxr_action_binding_modifier.png](../../_images/openxr_action_binding_modifier.png)

You can add a new modifier by pressing the Add binding modifier button.

Warning

As Godot doesn't know which inputs on each runtime support a modifier,
there is no restriction to adding modifiers.
If the modifier extension is unsupported, modifiers will be filtered out at runtime.
Modifiers added to the wrong input may result in a runtime error.

You should test your action map on the actual hardware and runtime to verify
the proper setup.

#### Analog threshold modifier

The analog threshold modifier allows you to specify the thresholds used for any analog
input, like the trigger, that has a boolean input. This controls when the input is in
the pressed state.

In order to use this modifier you must enable the analog threshold extension in
the project settings:

![../../_images/openxr_project_settings_analog_threshold_modifier.png](../../_images/openxr_project_settings_analog_threshold_modifier.png)

The analog threshold modifier has the following settings:

![../../_images/openxr_analog_threshold_modifier.png](../../_images/openxr_analog_threshold_modifier.png)

These are defined as follows:

> On Threshold specifies the threshold value that will enable the action,
> e.g. a value of 0.6 means that when the analog value gets above 0.6
> the action is set to the pressed state.
> Off Threshold specifies the threshold value that will disable the action,
> e.g. a value of 0.4 means that when the analog value goes below 0.4
> the action is set in to the released state.
> On Haptic lets us define a haptic output that is automatically activated
> when the input is pressed.
> Off Haptic lets us define a haptic output that is automatically activated
> when the input is released.

### Haptics on modifiers

Modifiers can support automatic haptic output that is triggered when thresholds
are reached.

Note

Currently both available modifiers support this feature however there is no rule future
modifiers also have this capability.
Only one type of haptic feedback is supported but in the future other options
may become available.

#### Haptic vibration

The haptic vibration allows us to specify a simple haptic pulse:

![../../_images/openxr_haptic_vibration.png](../../_images/openxr_haptic_vibration.png)

It has the following options:

> Duration is the duration of the pulse in nanoseconds. -1 lets the runtime
> choose an optimal value for a short pulse suitable for the current hardware.
> Frequency is the frequency of the pulse in Hz. 0 lets the runtime choose
> an optimal frequency for a short pulse suitable for the current hardware.
> Amplitude is the amplitude of the pulse.
# Room scale in XR

One of the staples of XR projects is the ability to walk around freely in a large space.
This space is often constrained by the room the player is physically in with tracking sensors placed within this space.
With the advent of inside out tracking however ever larger play spaces are possible.

As a developer this introduces a number of interesting challenges.
In this document we will look at a number of the challenges you may face and outline some solutions.
We'll discuss the issues and challenges for seated XR games in another document.

Note

Often developers sit behind their desk while building the foundation to their game.
In this mode the issues with developing for room scale don't show themselves until it is too late.
The advice here is to start testing while standing up and walking around as early as possible.
Once you are happy your foundation is solid, you can develop in comfort while remaining seated.

In traditional first person games a player is represented by a CharacterBody3D node.
This node is moved by processing traditional controller, mouse or keyboard input.
A camera is attached to this node at a location roughly where the player's head will be.

Applying this model to the XR setup, we add an XROrigin3D node as a child of the character body,
and add an XRCamera3D as a child of the origin node. At face value this seems to work.
However, upon closer examination this model does not take into account that there are two forms of movement in XR.
The movement through controller input, and the physical movement of the player in the real world.

As a result, the origin node does not represent the position of the player.
It represents the center, or start of, the tracking space in which the player can physically move.
As the player moves around their room this movement is represented through the tracking of the player's headset.
In game this translates to the camera node's position being updated accordingly.
For all intents and purposes, we are tracking a disembodied head.
Unless body tracking is available, we have no knowledge of the position or orientation of the player's body.

![../../_images/XRRoomCenterWalk.gif](../../_images/XRRoomCenterWalk.gif)

The first problem this causes is fairly obvious.
When the player moves with controller input, we can use the same approach in normal games and move the player in a forward direction.
However the player isn't where we think they are and as we move forward we're checking collisions in the wrong location.

![../../_images/XRRoomWalkOffCliff.gif](../../_images/XRRoomWalkOffCliff.gif)

The second problem really shows itself when the player walks further away from the center of the tracking space and uses controller input to turn.
If we rotate our character body, the player will be moved around the room in a circular fashion.

![../../_images/XRRoomRotateOrigin.gif](../../_images/XRRoomRotateOrigin.gif)

If we fix the above issues, we will find a third issue.
When the path for the player is blocked in the virtual world, the player can still physically move forward.

![../../_images/XRRoomWalkWall.gif](../../_images/XRRoomWalkWall.gif)

We will look at solving the first two problem with two separate solutions, and then discuss dealing with the third.

## Origin centric solution

Looking at the first approach for solving this we are going to change our structure.
This is the approach currently implemented in XR Tools.

![../../_images/xr_room_scale_origin_body.png](../../_images/xr_room_scale_origin_body.png)

In this setup we mark the character body as top level so it does not move with the origin.

We also have a helper node that tells us where our neck joint is in relation to our camera.
We use this to determine where our body center is.

Processing our character movement is now done in three steps.

Note

The Origin centric movement demo [https://github.com/godotengine/godot-demo-projects/tree/master/xr/openxr_origin_centric_movement] contains a more elaborate example of the technique described below.

## Step 1

In the first step we're going to process the physical movement of the player.
We determine where the player is right now, and attempt to move our character body there.

```gdscript
func _process_on_physical_movement(delta):
  # Remember our current velocity, we'll apply that later
  var current_velocity = $CharacterBody3D.velocity
  # Remember where our player body currently is
  var org_player_body: Vector3 = $CharacterBody3D.global_transform.origin
  # Determine where our player body should be
  var player_body_location: Vector3 = $XRCamera3D.transform * $XRCamera3D/Neck.transform.origin
  player_body_location.y = 0.0
  player_body_location = global_transform * player_body_location
  # Attempt to move our character
  $CharacterBody3D.velocity = (player_body_location - org_player_body) / delta
  $CharacterBody3D.move_and_slide()
  # Set back to our current value
  $CharacterBody3D.velocity = current_velocity
  # Check if we managed to move all the way, ignoring height change
  var movement_left = player_body_location - $CharacterBody3D.global_transform.origin
  movement_left.y = 0.0
  if (movement_left).length() > 0.01:
    # We'll talk more about what we'll do here later on
    return true
  else:
    return false
func _physics_process(delta):
  var is_colliding = _process_on_physical_movement(delta)
```

Note that we're returning true from our _process_on_physical_movement function when we couldn't move our player all the way.

## Step 2

The second step is to handle rotation of the player as a result of user input.

As the input used can differ based on your needs we are simply calling the function _get_rotational_input.
This function should obtain the necessary input and return the rotational speed in radians per second.

Note

For our example we are going to keep this simple and straight forward.
We are not going to worry about comfort features such as snap turning and applying a vignette.
We highly recommend implementing such comfort features.

```gdscript
func _get_rotational_input() -> float:
  # Implement this function to return rotation in radians per second.
  return 0.0
func _copy_player_rotation_to_character_body():
  # We only copy our forward direction to our character body, we ignore tilt
  var camera_forward: Vector3 = -$XRCamera3D.global_transform.basis.z
  var body_forward: Vector3 = Vector3(camera_forward.x, 0.0, camera_forward.z)
  $CharacterBody3D.global_transform.basis = Basis.looking_at(body_forward, Vector3.UP)
func _process_rotation_on_input(delta):
  var t1 := Transform3D()
  var t2 := Transform3D()
  var rot := Transform3D()
  # We are going to rotate the origin around the player
  var player_position = $CharacterBody3D.global_transform.origin - global_transform.origin
  t1.origin = -player_position
  t2.origin = player_position
  rot = rot.rotated(Vector3(0.0, 1.0, 0.0), _get_rotational_input() * delta)
  global_transform = (global_transform * t2 * rot * t1).orthonormalized()
  # Now ensure our player body is facing the correct way as well
  _copy_player_rotation_to_character_body()
func _physics_process(delta):
  var is_colliding = _process_on_physical_movement(delta)
  if !is_colliding:
    _process_rotation_on_input(delta)
```

Note

We've added the call for processing our rotation to our physics process but we are only executing this if we were able to move our player fully.
This means that if the player moves somewhere they shouldn't, we don't process further movement.

## Step 3

The third and final step is moving the player forwards, backwards or sideways as a result of user input.

Just like with the rotation the inputs differ from project to project so we are simply calling the function _get_movement_input.
This function should obtain the necessary input and return a directional vector scaled to the required velocity.

Note

Just like with rotation we're keeping it simple. Here too it is advisable to look at adding comfort settings.

```gdscript
var gravity = ProjectSettings.get_setting("physics/3d/default_gravity")
func _get_movement_input() -> Vector2:
  # Implement this to return requested directional movement in meters per second.
  return Vector2()
func _process_movement_on_input(delta):
  # Remember where our player body currently is
  var org_player_body: Vector3 = $CharacterBody3D.global_transform.origin
  # We start with applying gravity
  $CharacterBody3D.velocity.y -= gravity * delta
  # Now we add in our movement
  var input: Vector2 = _get_movement_input()
  var movement: Vector3 = ($CharacterBody3D.global_transform.basis * Vector3(input.x, 0, input.y))
  $CharacterBody3D.velocity.x = movement.x
  $CharacterBody3D.velocity.z = movement.z
  # Attempt to move our player
  $CharacterBody3D.move_and_slide()
  # And now apply the actual movement to our origin
  global_transform.origin += $CharacterBody3D.global_transform.origin - org_player_body
func _physics_process(delta):
  var is_colliding = _process_on_physical_movement(delta)
  if !is_colliding:
    _process_rotation_on_input(delta)
    _process_movement_on_input(delta)
```

## Character body centric solution

In this setup we are going to keep our character body as our root node and as such is easier to combine with traditional game mechanics.

![../../_images/xr_room_scale_character_body.png](../../_images/xr_room_scale_character_body.png)

Here we have a standard character body with collision shape, and our XR origin node and camera as normal children.
We also have our neck helper node.

Processing our character movement is done in the same three steps but implemented slightly differently.

Note

The Character centric movement demo [https://github.com/godotengine/godot-demo-projects/tree/master/xr/openxr_character_centric_movement] contains a more elaborate example of the technique described below.

## Step 1

In this approach step 1 is where all the magic happens.
Just like with our previous approach we will be applying our physical movement to the character body,
but we will counter that movement on the origin node.

This will ensure that the player's location stays in sync with the character body's location.

```gdscript
# Helper variables to keep our code readable
@onready var origin_node = $XROrigin3D
@onready var camera_node = $XROrigin3D/XRCamera3D
@onready var neck_position_node = $XROrigin3D/XRCamera3D/Neck
func _process_on_physical_movement(delta) -> bool:
  # Remember our current velocity, we'll apply that later
  var current_velocity = velocity
  # Start by rotating the player to face the same way our real player is
  var camera_basis: Basis = origin_node.transform.basis * camera_node.transform.basis
  var forward: Vector2 = Vector2(camera_basis.z.x, camera_basis.z.z)
  var angle: float = forward.angle_to(Vector2(0.0, 1.0))
  # Rotate our character body
  transform.basis = transform.basis.rotated(Vector3.UP, angle)
  # Reverse this rotation our origin node
  origin_node.transform = Transform3D().rotated(Vector3.UP, -angle) * origin_node.transform
  # Now apply movement, first move our player body to the right location
  var org_player_body: Vector3 = global_transform.origin
  var player_body_location: Vector3 = origin_node.transform * camera_node.transform * neck_position_node.transform.origin
  player_body_location.y = 0.0
  player_body_location = global_transform * player_body_location
  velocity = (player_body_location - org_player_body) / delta
  move_and_slide()
  # Now move our XROrigin back
  var delta_movement = global_transform.origin - org_player_body
  origin_node.global_transform.origin -= delta_movement
  # Return our value
  velocity = current_velocity
  if (player_body_location - global_transform.origin).length() > 0.01:
    # We'll talk more about what we'll do here later on
    return true
  else:
    return false
func _physics_process(delta):
  var is_colliding = _process_on_physical_movement(delta)
```

In essence the code above will move the character body to where the player is, and then move the origin node back in equal amounts.
The result is that the player stays centered above the character body.

We start with applying the rotation.
The character body should be facing where the player was looking the previous frame.
We calculate our camera orientation in the space of the character body.
We can now calculate the angle by which the player has rotated their head.
We rotate our character body by the same amount so our character body faces the same direction as the player.
And then we reverse the rotation on the origin node so the camera ends up aligned with the player again.

For the movement we do much the same.
The character body should be where the player was standing the previous frame.
We calculate by how much the player has moved from this location.
Then we attempt to move the character body to this location.

As the player may hit a collision body and be stopped, we only move the origin point back by the amount we actually moved the character body.
The player may thus move away from this location but that will be reflected in the positioning of the player.

As with our previous solution we return true if this is the case.

## Step 2

In this step we again apply the rotation based on controller input.
However in this case the code is nearly identical to how one would implement this in a normal first person game.

As the input used can differ based on your needs we are simply calling the function _get_rotational_input.
This function should obtain the necessary input and return the rotational speed in radians per second.

```gdscript
func _get_rotational_input() -> float:
  # Implement this function to return rotation in radians per second.
  return 0.0
func _process_rotation_on_input(delta):
  rotation.y += _get_rotational_input() * delta
func _physics_process(delta):
  var is_colliding = _process_on_physical_movement(delta)
  if !is_colliding:
    _process_rotation_on_input(delta)
```

## Step 3

For step three we again apply the movement based on controller input.
However just like at step 2, we can now implement this as we would in a normal first person game.

Just like with the rotation the inputs differ from project to project so we are simply calling the function _get_movement_input.
This function should obtain the necessary input and return a directional vector scaled to the required velocity.

```gdscript
func _get_movement_input() -> Vector2:
  # Implement this to return requested directional movement in meters per second.
  return Vector2()
func _process_movement_on_input(delta):
  var movement_input = _get_movement_input()
  var direction = global_transform.basis * Vector3(movement_input.x, 0, movement_input.y)
  if direction:
    velocity.x = direction.x
    velocity.z = direction.z
  else:
    velocity.x = move_toward(velocity.x, 0, delta)
    velocity.z = move_toward(velocity.z, 0, delta)
  move_and_slide()
func _physics_process(delta):
  var is_colliding = _process_on_physical_movement(delta)
  if !is_colliding:
    _process_rotation_on_input(delta)
    _process_movement_on_input(delta)
```

## When the player walks to somewhere they shouldn't

Think of a situation where the player is outside a locked room.
You don't want the player to go into that room until the door is unlocked.
You also don't want the player to see what is in this room.

The logic for moving the player through controller input nicely prevents this.
The player encounters a static body, and the code prevents the player from moving into the room.

However with XR, nothing is preventing the player from taking a real step forward.

With both the approaches worked out up above we will prevent the character body from moving where the player can't go.
As the player has physically moved to this location, the camera will now have moved into the room.

The logical solution would be to prevent the movement altogether
and adjust the placement of the XR origin point so the player stays outside of the room.

The problem with this approach is that physical movement is now not replicated in the virtual space.
This will cause nausea for the player.

What many XR games do instead, is to measure the distance between where the player physically is,
and where the player's virtual body has been left behind.
As this distance increases, usually to a distance of a few centimeters, the screen slowly blacks out.

Our solutions up above would allow us to add this logic into the code at the end of step 1.

Further improvements to the code presented could be:

> allowing controller input as long as this distance is still small,
> still applying gravity to the player even when controller input is disabled.

Note

The movement demos in our demo repository contain an example of blacking out the screen when a user walks into restricted areas.

## Further suggestions for improvements

The above provides two good options as starting points for implementing room scale XR games.

A few more things that are worth pointing out that you will likely want to implement:

> The height of the camera can be used to detect whether the player is standing up, crouching, jumping or lying down.
> You can adjust the size and orientation of the collision shape accordingly.
> Extra bonus points for adding multiple collision shapes so the head and body have their own, more accurately sized, shapes.
> When a scene first loads, the player may be far away from the center of the tracking space.
> This could result in the player spawning into a different room than our origin point.
> The game will now attempt, and fail, to move the player body from the starting point to where the player is standing.
> You should implement a reset function that moves the origin point so the player is in the correct starting position.

Both of the above improvements require the player to be ready and standing up straight.
There is no guarantee as the player may still be putting their headset on.

Many games, including XR Tools, solve this by introducing an intro screen or loading screen where the player must press a button when they are ready.
This starting environment is often a large location where the positioning of the player has little impact on what the player sees.
When the player is ready, and presses the button, this is the moment you record the position and height of the camera.
# XR full screen effects

When adding custom full screen effects to your XR application, one approach is
using a full screen quad and applying effects to that quad's shader.
Add a MeshInstance3D node
to your scene as a child of your XRCamera3D,
and set the mesh property to a QuadMesh.
Set the width and height of the quad to 2.

![../../_images/xr_full_screen_effects_starting_quad.png](../../_images/xr_full_screen_effects_starting_quad.png)

You can then add a shader to your quad to make it cover the screen. This is done by setting the
vertex shader's POSITION built-in to vec4(VERTEX.xy, 1.0, 1.0).
However, when creating an effect that is centered straight ahead in the user's view
(such as a vignette effect), the end result may look incorrect in XR.

Below shows captures of the right-eye view with a vignette shader, both from the headset and the render target itself.
The left captures are an unmodified shader; the right captures adjust the full screen quad using the projection matrix.
While the capture on the left is centered in the render target, it is off-center in the headset view.
But, after applying the projection matrix, we see that the effect is centered in the headset itself.

![../../_images/xr_full_screen_effects_vignette_before_after.png](../../_images/xr_full_screen_effects_vignette_before_after.png)

## Applying the projection matrix

To properly center the effect, the POSITION of the full screen quad
needs to take the asymmetric field of view into account. To do this while also ensuring the quad
has full coverage of the entire render target, we can subdivide the quad and apply the projection matrix
to the inner vertices. Let's increase the subdivide width and depth of the quad.

![../../_images/xr_full_screen_effects_ending_quad.png](../../_images/xr_full_screen_effects_ending_quad.png)

Then, in the vertex function of our shader, we apply an offset from the projection matrix to
the inner vertices. Here's an example of how you might do this with the above simple vignette shader:

```glsl
shader_type spatial;
render_mode depth_test_disabled, skip_vertex_transform, unshaded, cull_disabled;
// Modify VERTEX.xy using the projection matrix to correctly center the effect.
void vertex() {
        vec2 vert_pos = VERTEX.xy;
        if (length(vert_pos) < 0.99) {
                vec4 offset = PROJECTION_MATRIX * vec4(0.0, 0.0, 1.0, 1.0);
                vert_pos += (offset.xy / offset.w);
        }
        POSITION = vec4(vert_pos, 1.0, 1.0);
}
void fragment() {
        ALBEDO = vec3(0.0);
        ALPHA = dot(UV * 2.0 - 1.0, UV * 2.0 - 1.0) * 2.0;
}
```

Note

For more info on asymmetric FOV and its purpose, see this
Meta Asymmetric Field of View FAQ [https://developers.meta.com/horizon/documentation/unity/unity-asymmetric-fov-faq/].

## Limitations

This full screen effect method has no performance concerns for per-pixel effects such as the above vignette shader.
However, it is not recommended to read from the screen texture when using this technique.
Full screen effects that require reading from the screen texture effectively disable all rendering performance optimizations in XR.
This is because, when reading from the screen texture, Godot makes a full copy of the render buffer;
this drastically increases the workload for the GPU and can create performance concerns.
# OpenXR composition layers

## Introduction

In XR games you generally want to create user interactions that happen in 3D space
and involve users touching objects as if they are touching them in real life.

Sometimes however creating a more traditional 2D interface is unavoidable.
In XR however you can't just add 2D components to your scene.
Godot needs depth information to properly position these elements so they appear at
a comfortable place for the user.
Even with depth information there are headsets with slanted displays that make it impossible
for the standard 2D pipeline to correctly render the 2D elements.

The solution then is to render the UI to a SubViewport
and display the result of this using a ViewportTexture on a 3D mesh.
The QuadMesh is a suitable option for this.

Note

See the GUI in 3D [https://github.com/godotengine/godot-demo-projects/tree/master/viewport/gui_in_3d]
example project for an example of this approach.

The problem with displaying the viewport in this way is that the rendered result
is sampled for lens distortion by the XR runtime and the resulting quality loss
can make UI text hard to read.

OpenXR offers a solution to this problem through composition layers.
With composition layers it is possible for the contents of a viewport to be projected
on a surface after lens distortion resulting in a much higher quality end result.

Note

As not all XR runtimes support all composition layer types,
Godot implements a fallback solution where we render the viewport
as part of the normal scene but with the aforementioned quality
limitations.

Warning

When the composition layer is supported,
it is the XR runtime that presents the subviewport.
This means the UI is only visible in the headset,
it will not be accessible by Godot and will thus
not be shown when you have a spectator view on the desktop.

There are currently 3 nodes that expose this functionality:

- OpenXRCompositionLayerCylinder shows the contents of the SubViewport on the inside of a cylinder (or "slice" of a cylinder).
- OpenXRCompositionLayerEquirect shows the contents of the SubViewport on the interior of a sphere (or "slice" of a sphere).
- OpenXRCompositionLayerQuad shows the contents of the SubViewport on a flat rectangle.

## Setting up the SubViewport

The first step is adding a SubViewport for our 2D UI,
this doesn't require any specific steps.
For our example we do mark the viewport as transparent.

You can now create the 2D UI by adding child nodes to the SubViewport as you normally would.
It is advisable to save the 2D UI in a subscene, this makes it easier to do your layout.

![../../_images/openxr_composition_layer_subviewport.png](../../_images/openxr_composition_layer_subviewport.png)

Warning

The update mode "When Visible" will not work as Godot can't determine whether
the viewport is visible to the user.
When assigning our viewport to a composition layer Godot will automatically adjust this.

## Adding a composition layer

The second step is adding our composition layer.
We can add the correct composition layer node as a child node of
our XROrigin3D node.
This is very important as the XR runtime positions everything in relation to our origin.

We want to position the composition layer so it is at eye height and roughly 1 to 1.5 meters
away from the player.

We now assign the SubViewport to the Layer Viewport property and enable Alpha Blend.

![../../_images/openxr_composition_layer_quad.png](../../_images/openxr_composition_layer_quad.png)

Note

As the player can walk away from the origin point,
you will want to reposition the composition layer when the player recenters the view.
Using the reference space Local Floor will apply this logic automatically.

## Making the interface work

So far we're only displaying our UI, to make it work we need to add some code.
For this example we're going to keep things simple and
make one of the controllers work as a pointer.
We'll then simulate mouse actions with this pointer.

This code also requires a MeshInstance3D node called Pointer to be added
as a child to our OpenXRCompositionLayerQuad node.
We configure a SphereMesh with a radius 0.01 meters.
We'll be using this as a helper to visualize where the user is pointing.

The main function that drives this functionality is the intersects_ray
function on our composition layer node.
This function takes the global position and orientation of our pointer and returns
the UV where our ray intersects our viewport.
It returns Vector2(-1.0, -1.0) if we're not pointing at our viewport.

We start with setting up some variables, important here are the export variables
which identify our controller node with which we point to our screen.

```gdscript
extends OpenXRCompositionLayerQuad
const NO_INTERSECTION = Vector2(-1.0, -1.0)
@export var controller : XRController3D
@export var button_action : String = "trigger_click"
var was_pressed : bool = false
var was_intersect : Vector2 = NO_INTERSECTION
...
```

Next we define a helper function that takes the value returned from intersects_ray
and gives us the global position for that intersection point.
This implementation only works for our OpenXRCompositionLayerQuad node.

```gdscript
...
func _intersect_to_global_pos(intersect : Vector2) -> Vector3:
    if intersect != NO_INTERSECTION:
        var local_pos : Vector2 = (intersect - Vector2(0.5, 0.5)) * quad_size
        return global_transform * Vector3(local_pos.x, -local_pos.y, 0.0)
    else:
        return Vector3()
...
```

We also define a helper function that takes our intersect value and
returns our location in the viewport's local coordinate system:

```gdscript
...
func _intersect_to_viewport_pos(intersect : Vector2) -> Vector2i:
    if layer_viewport and intersect != NO_INTERSECTION:
        var pos : Vector2 = intersect * Vector2(layer_viewport.size)
        return Vector2i(pos)
    else:
        return Vector2i(-1, -1)
...
```

The main logic happens in our _process function.
Here we start by hiding our pointer,
we then check if we have a valid controller and viewport,
and we call intersects_ray with the position and orientation of our controller:

```gdscript
...
# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(_delta):
    # Hide our pointer, we'll make it visible if we're interacting with the viewport.
    $Pointer.visible = false
    if controller and layer_viewport:
        var controller_t : Transform3D = controller.global_transform
        var intersect : Vector2 = intersects_ray(controller_t.origin, -controller_t.basis.z)
...
```

Next we check if we're intersecting with our viewport.
If so, we check if our button is pressed and place our pointer at our intersection point.

```gdscript
...
        if intersect != NO_INTERSECTION:
            var is_pressed : bool = controller.is_button_pressed(button_action)
            # Place our pointer where we're pointing
            var pos : Vector3 = _intersect_to_global_pos(intersect)
            $Pointer.visible = true
            $Pointer.global_position = pos
...
```

If we were intersecting in our previous process call and our pointer has moved,
we prepare an InputEventMouseMotion object
to simulate our mouse moving and send that to our viewport for further processing.

```gdscript
...
            if was_intersect != NO_INTERSECTION and intersect != was_intersect:
                # Pointer moved
                var event : InputEventMouseMotion = InputEventMouseMotion.new()
                var from : Vector2 = _intersect_to_viewport_pos(was_intersect)
                var to : Vector2 = _intersect_to_viewport_pos(intersect)
                if was_pressed:
                    event.button_mask = MOUSE_BUTTON_MASK_LEFT
                event.relative = to - from
                event.position = to
                layer_viewport.push_input(event)
...
```

If we've just released our button we also prepare
an InputEventMouseButton object
to simulate a button release and send that to our viewport for further processing.

```gdscript
...
            if not is_pressed and was_pressed:
                # Button was let go?
                var event : InputEventMouseButton = InputEventMouseButton.new()
                event.button_index = 1
                event.pressed = false
                event.position = _intersect_to_viewport_pos(intersect)
                layer_viewport.push_input(event)
...
```

Or if we've just pressed our button we prepare
an InputEventMouseButton object
to simulate a button press and send that to our viewport for further processing.

```gdscript
...
            elif is_pressed and not was_pressed:
                # Button was pressed?
                var event : InputEventMouseButton = InputEventMouseButton.new()
                event.button_index = 1
                event.button_mask = MOUSE_BUTTON_MASK_LEFT
                event.pressed = true
                event.position = _intersect_to_viewport_pos(intersect)
                layer_viewport.push_input(event)
...
```

Next we remember our state for next frame.

```gdscript
...
            was_pressed = is_pressed
            was_intersect = intersect
...
```

Finally, if we aren't intersecting, we clear our state.

```gdscript
...
        else:
            was_pressed = false
            was_intersect = NO_INTERSECTION
```

## Hole punching

As the composition layer is composited on top of the render result,
it can be rendered in front of objects that are actually forward of the viewport.

By enabling hole punch you instruct Godot to render a transparent object
where our viewport is displayed.
It does this in a way that fills the depth buffer and clears the current rendering result.
Anything behind our viewport will now be cleared,
while anything in front of our viewport will be rendered as usual.

You also need to set Sort Order to a negative value,
the XR compositor will now draw the viewport first, and then overlay our rendering result.

![../../_images/openxr_composition_layer_hole_punch.png](../../_images/openxr_composition_layer_hole_punch.png)

Use case showing how the user's hand is incorrectly obscured
by a composition layer when hole punching is not used.
# OpenXR hand tracking

## Introduction

Note

This page focuses specifically on the feature set exposed through OpenXR.
Parts of the functionality presented here also applies to WebXR and can by provided
by other XR interfaces.

When discussing hand tracking it is important to know that there are differences of opinion as to where lines are drawn.
The practical result of this is that there are differences in implementation between the different OpenXR runtimes.
You may find yourself in a place where chosen hardware doesn't support a piece of the puzzle or does things differently
enough from the other platforms that you need to do extra work.

That said, recent improvements to the OpenXR specification are closing these gaps and as platforms implement
these improvements we are getting closer to a future where we have either full portability between platforms
or at least a clear way to detect the capabilities of a platform.

When we look at the early days of VR the focus of the major platforms was on tracked controller based input.
Here we are tracking a physical device that also has buttons for further input.
From the tracking data we can infer the location of the player's hands but no further information is known,
traditionally it was left up to the game to implement a mechanism to display the player's hand and animate
the fingers based on further input from the controller, be it due to buttons being pressed or through proximity
sensors.
Often fingers are also placed based on context, what the user is holding, and what action a user is performing.

More recently optical hand tracking has become a popular solution, where cameras track the user's hands
and full tracking data for the hand and finger positions becomes available.
Many vendors saw this as completely separate from controller tracking and introduced independent APIs to
access hand and finger positions and orientation data.
When handling input, it was up to the game developer to implement a gesture detection mechanism.

This split also exists in OpenXR, where controller tracking is handled primarily by the action map system,
while optical hand tracking is primarily handled by the hand tracking API extension.

However, the world is not that black and white and we're seeing a number of scenarios
where we cross the line:

> Devices that fit in both categories, such as tracked gloves
> and controllers such as the Index controller that also perform finger tracking.
> XR Runtimes that implement inferred hand tracking from controller data as a means
> to solve proper finger placement for multiple controllers.
> XR applications that wish to seamlessly switch between controller and hand tracking
> offering the same user experience regardless of approach used.

OpenXR is answering this call by introducing further extensions that lets us query the capabilities of
the XR runtime/hardware or that add further functionality across this divide.
The problem that currently does remain is that there are gaps in adopting these extensions,
with some platforms thus not reporting capabilities to their full extent.
As such you may need to test for the features available on specific hardware
and adjust your approach accordingly.

## Demo project

The information presented on this page was used to create a demo project that can be found
here [https://github.com/godotengine/godot-demo-projects/tree/master/xr/openxr_hand_tracking_demo].

## The Hand Tracking API

As mentioned in our introduction, the hand tracking API is primarily used with optical hand tracking
and on many platforms only works when the user is not holding a controller.
Some platforms support controller inferred hand tracking meaning that you will get hand tracking data
even if the user is holding a controller.
This includes SteamVR, Meta Quest (currently native only but Meta link support is likely coming),
and hopefully soon others as well.

The hand tracking implementation in Godot has been standardized around the Godot Humanoid Skeleton
and works both in OpenXR and WebXR. The instructions below will thus work in both environments.

In order to use the hand tracking API with OpenXR you first need to enable it.
This can be done in the project settings:

![../../_images/xr_enable_handtracking.png](../../_images/xr_enable_handtracking.png)

For some standalone XR devices you also need to configure the hand tracking extension in export settings,
for instance for Meta Quest:

![../../_images/openxr_enable_hand_tracking_meta.png](../../_images/openxr_enable_hand_tracking_meta.png)

Now you need to add 3 components into your scene for each hand:

> A tracked node to position the hand.
> A properly skinned hand mesh with skeleton.
> A skeleton modifier that applies finger tracking data to the skeleton.

![../../_images/openxr_hand_tracking_nodes.png](../../_images/openxr_hand_tracking_nodes.png)

### Hand tracking node

The hand tracking system uses separate hand trackers to track the position of the player's hands
within our tracking space.

This information has been separated out for the following use cases:

> Tracking happens in the local space of the XROrigin3D node.
> This node must be a child of the XROrigin3D node in order to be correctly placed.
> This node can be used as an IK target when an upper body mesh with arms is used instead
> of separate hand meshes.
> Actual placement of the hands may be loosely bound to the tracking in scenarios such as
> avatar creation UIs, fake mirrors, or similar situations
> resulting in the hand mesh and finger tracking being localized elsewhere.

We'll concentrate on the first use case only.

For this you need to add an XRNode3D node to your XROrigin3D node.

> On this node the tracker should be set to /user/hand_tracker/left or /user/hand_tracker/right
> for the left or right hand respectively.
> The pose should remain set to default, no other option will work here.
> The checkbox Show When Tracked will automatically hide this node if no tracking data is available,
> or make this node visible if tracking data is available.

### Rigged hand mesh

In order to display our hand we need a hand mesh that is properly rigged and skinned.
For this Godot uses the hand bone structure as defined for the Godot Humanoid
but optionally supporting an extra tip bone for each finger.

The OpenXR hand tracking demo [https://github.com/godotengine/godot-demo-projects/tree/master/xr/openxr_hand_tracking_demo]
contains example glTF files of properly rigged hands.

We will be using those here and add them as a child to our XRNode3D node.
We also need to enable editable children to gain access to our Skeleton3D node.

### The hand skeleton modifier

Finally we need to add an XRHandModifier3D node as a child to our Skeleton3D node.
This node will obtain the finger tracking data from OpenXR and apply it the hand model.

You need to set the Hand Tracker property to either /user/hand_tracker/left or /user/hand_tracker/right
depending on whether we are apply the tracking data of respectively the left or right hand.

You can also set the Bone Update mode on this node.

> Full applies the hand tracking data fully.
> This does mean that the skeleton positioning will potentially reflect the size of the actual hand of the user.
> This can lead to scrunching effect if meshes aren't weighted properly to account for this.
> Make sure you test your game with players of all sizes when optical hand tracking is used!
> Rotation Only will only apply rotation to the bones of the hands and keep the bone length as is.
> In this mode the size of the hand mesh doesn't change.

With this added, when we run the project we should see the hand correctly displayed if hand tracking is supported.

## The hand tracking data source

This is an OpenXR extension that provides information about the source of the hand tracking data.
At this moment only a few runtimes implement it but if it is available, Godot will activate it.

If this extension is not supported and thus unknown is returned, you can make the following assumptions:

> If you are using SteamVR (including Steam link), only controller based hand tracking is supported.
> For any other runtime, if hand tracking is supported, only optical hand tracking is supported
> (Note, Meta Link currently fall into this category).
> In all other cases, no hand tracking is supported at all.

You can access this information through code:

```gdscript
var hand_tracker : XRHandTracker = XRServer.get_tracker('/user/hand_tracker/left')
if hand_tracker:
    if hand_tracker.has_tracking_data:
        if hand_tracker.hand_tracking_source == XRHandTracker.HAND_TRACKING_SOURCE_UNKNOWN:
            print("Hand tracking source unknown")
        elif hand_tracker.hand_tracking_source == XRHandTracker.HAND_TRACKING_SOURCE_UNOBSTRUCTED:
            print("Hand tracking source is optical hand tracking")
        elif hand_tracker.hand_tracking_source == XRHandTracker.HAND_TRACKING_SOURCE_CONTROLLER:
            print("Hand tracking data is inferred from controller data")
        else:
            print("Unknown hand tracking source ", hand_tracker.hand_tracking_source)
    else:
        print("Hand is currently not being tracked")
else:
    print("No hand tracker registered")
```

This example logs the state for the left hand.

If in this example no hand tracker is returned by get_tracker,
this means the hand tracking API is not supported on the XR runtime at all.

If there is a tracker but has_tracking_data is false, the user's hand is currently not being tracked.
This is likely caused by one of the following reasons:

> The player's hand is not visible by any of the tracking cameras on the headset
> The player is currently using a controller and the headset only supports optical hand tracking
> The controller is turned off and only controller hand tracking is supported.

## Handling user input

Reacting to actions performed by the user is handled through The XR action map
if controllers are used.
In the action map you can map various inputs like the trigger or joystick on the controller
to an action. This can then drive logic in your game.

When hand tracking is used we originally had no such inputs,
inputs are driven by gestures made by the user such as making a fist to grab
or pinching the thumb and index finger together to select something.
It was up to the game developer to implement this.

Recognizing that there is an increasing demand for applications that can switch seamlessly
between controller and hand tracking and the need some form of basic input capability,
a number of extensions were added to the specification that provide some basic gesture recognition
and can be used with the action map.

### The hand interaction profile

The hand interaction profile extension [https://github.khronos.org/OpenXR-Inventory/extension_support.html#XR_EXT_hand_interaction]
is a new core extension which supports pinch, grasp, and poke gestures and related poses.
There is still limited support for this extension but it should become available in more
runtimes in the near future.

![../../_images/openxr_hand_interaction_profile.png](../../_images/openxr_hand_interaction_profile.png)

The pinch gesture is triggered by pinching your thumb and index finger together.
This is often used as a select gesture for menu systems, similar to using your controller
to point at an object and press the trigger to select and is thus often mapped as such.

> The pinch pose is a pose positioned in the middle between the tip of the thumb and
> the tip of the index finger and oriented such that a ray cast can be used to identify a target.
> The pinch float input is a value between 0.0 (the tip of the thumb and index finger are apart)
> and 1.0 (the tip of the thumb and index finger are touching).
> The pinch ready input is true when the tips of the fingers are (close to) touching.

The grasp gesture is triggered by making a fist and is often used to pick items up,
similar to engaging the squeeze input on controllers.

> The grasp float input is a value between 0.0 (open hand) and 1.0 (fist).
> The grasp ready input is true when the user made a fist.

The poke gesture is triggered by extending your index finger, this one is a bit
of an exception as the pose at the tip of your index finger is often used to poke
an interactable object. The poke pose is a pose positioned on the tip of the index finger.

Finally the aim activate (ready) input is defined as an input that is 1.0/true
when the index finger is extended and pointing at a target that can be activated.
How runtimes interpret this, is not clear.

With this setup the normal left_hand and right_hand trackers are used and you can
thus seamlessly switch between controller and hand tracking input.

Note

You need to enable the hand interaction profile extension in the OpenXR project settings.

### Microsoft hand interaction profile

The Microsoft hand interaction profile extension [https://github.khronos.org/OpenXR-Inventory/extension_support.html#XR_MSFT_hand_interaction]
was introduced by Microsoft and loosely mimics the simple controller profile.
Meta has also added support for this extension but only on their native OpenXR client,
it is currently not available over Meta Link.

![../../_images/openxr_msft_hand_interaction_profile.png](../../_images/openxr_msft_hand_interaction_profile.png)

Pinch support is exposed through the select input, the value of which
is 0.0 when the tip of the thumb and index finger are apart
and 1.0 when they are together.

Note that in this profile the aim pose is redefined as a pose between thumb
and index finger, oriented so a ray cast can be used to identify a target.

Grasp support is exposed through the squeeze input, the value of which
is 0.0 when the hand is open, and 1.0 when a fist is made.

With this setup the normal left_hand and right_hand trackers are used and you can
thus seamlessly switch between controller and hand tracking input.

### HTC hand interaction profile

The HTC hand interaction profile extension [https://github.khronos.org/OpenXR-Inventory/extension_support.html#XR_HTC_hand_interaction]
was introduced by HTC and is defined similarly to the Microsoft extension.
It is only supported by HTC for the Focus 3 and Elite XR headsets.

![../../_images/openxr_htc_hand_interaction_profile.png](../../_images/openxr_htc_hand_interaction_profile.png)

See the Microsoft hand interaction profile for the gesture support.

The defining difference is that this extension introduces two new trackers,
/user/hand_htc/left and /user/hand_htc/right.
This means that extra logic needs to be implemented to switch between the default trackers
and the HTC specific trackers when the user puts down, or picks up, their controller.

### Simple controller profile

The simple controller profile is a standard core profile defined as a fallback profile
when a controller is used for which no profile exists.

There are a number of OpenXR runtimes that will mimic controllers through
the simple controller profile when hand tracking is used.

Unfortunately there is no sound way to determine whether an unknown controller is used
or whether hand tracking is emulating a controller through this profile.

![../../_images/openxr_simple_controller_hand.png](../../_images/openxr_simple_controller_hand.png)

XR runtimes are free to define how the simple controller profile operates,
so there is also no certainty to how this profile is mapped to gestures.

The most common mapping seems to be that select click is true
when the tip of the thumb and index fingers are touching while the
user's palm is facing away from the user.
menu click will be true when tip of the thumb and index fingers
are touching while the user's palm is facing towards the user.

With this setup the normal left_hand and right_hand trackers are used and you can
thus seamlessly switch between controller and hand tracking input.

Note

As some of these interaction profiles have overlap it is important to know
that you can add each profile to your action map and the XR runtime will choose
the best fitting profile.

For instance, a Meta Quest supports both the Microsoft hand interaction profile
and simple controller profile.
If both are specified the Microsoft hand interaction profile will take precedence
and will be used.

The expectation is that once Meta supports the core hand interaction profile
extension, that profile will take precedence over both Microsoft
and simple controller profiles.

### Gesture based input

If the platform doesn't support any interaction profiles when hand tracking is used,
or if you're building an application where you need more complicated gesture support
you're going to need to build your own gesture recognition system.

You can obtain the full hand tracking data through the XRHandTracker
resource for each hand. You can obtain the hand tracker by calling XRServer.get_tracker
and using either /user/hand_tracker/left or /user/hand_tracker/left as the tracker.
This resource provides access to all the joint information for the given hand.

Detailing out a full gesture recognition algorithm goes beyond the scope of this manual
however there are a number of community projects you can look at:

> Julian Todd's Auto hands library [https://github.com/Godot-Dojo/Godot-XR-AH]
> Malcolm Nixons Hand Pose Detector [https://github.com/Malcolmnixon/GodotXRHandPoseDetector]
# OpenXR body tracking

Support for full body tracking in OpenXR is only just becoming available for a select few platforms.
As support solidifies information will be added to this page.

## HTC Tracker support

An option that has been available for some time is doing full body tracking using HTC trackers.
These are currently supported through SteamVR and on HTC Elite XR headsets.
They are exposed through the action map system.

These trackers are identified by their roles which are assigned to them when configured.
Simply add XRController3D nodes as children to
the XROrigin3D node and assign one of the following trackers:

/user/vive_tracker_htcx/role/handheld_object
/user/vive_tracker_htcx/role/left_foot
/user/vive_tracker_htcx/role/right_foot
/user/vive_tracker_htcx/role/left_shoulder
/user/vive_tracker_htcx/role/right_shoulder
/user/vive_tracker_htcx/role/left_elbow
/user/vive_tracker_htcx/role/right_elbow
/user/vive_tracker_htcx/role/left_knee
/user/vive_tracker_htcx/role/right_knee
/user/vive_tracker_htcx/role/waist
/user/vive_tracker_htcx/role/chest
/user/vive_tracker_htcx/role/camera
/user/vive_tracker_htcx/role/keyboard

You can now use these as targets for IK modifiers on a full body avatar.
# OpenXR Render Models

A cornerstone of OpenXR's API design is being as platform agnostic as possible.
A great example of this is OpenXR's action map system where XR runtimes
have to support core interaction profiles to fall back on,
if no interaction profile exists for the hardware being used.
This ensures that OpenXR applications keep functioning even when used on
hardware that didn't exist when the application was released,
or that the developers of the application did not have access too.

A consequence of this is that the application developer doesn't know with any
certainty what hardware is being used, as the XR runtime could be mimicking
other hardware.
The application developer thus can't show anything in relation to the actual
hardware used, the most common use case being showing the controllers the user
is currently holding.

Showing the correct controller models and having these models
correctly positioned is important to a proper sense of immersion.

This is where OpenXR's render models API [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_EXT_render_models] comes in.
This API allows us to query the XR runtime for 3D assets that are correct
for the physical hardware being used.
The API also allows us to query the position of this hardware within the
tracking volume and the correct positioning of subcomponents of this hardware.

For instance, we can correctly position and animate the trigger or show buttons
being pressed.

For those runtimes that support the
controller data source for hand tracking [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_EXT_hand_tracking_data_source]
, we can also correctly position the user's fingers and hand according to the
shape of the controller.
Do note that this works in combination with the
hand joints motion range extension [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_EXT_hand_joints_motion_range]
to prevent clipping of the fingers.

## OpenXR Render models node

The OpenXRRenderModelManager
node can be used to automate most of the render models functionality.
This node keeps track of the active render models currently made
available by the XR runtime.

It will create child nodes for each active render model resulting in
that render model being displayed.

This node must have an XROrigin3D node as an
ancestor.

If tracker is set to Any our node will show all render models
currently being tracked. In this scenario this node must be a direct
child of our XROrigin3D node.

If tracker is set to None set our node will only show render
models for which no tracker has been identified. In this scenario this
node must also be a direct child of our
XROrigin3D node.

If tracker is set to Left Hand or Right Hand our node will
only show render models related to our left or right hand respectively.
In this scenario, our node can be placed deeper in the scene tree.

Warning

For most XR runtimes this means the render model represents a controller
that is actually being held by the user but this is not a guarantee.
Some XR runtimes will always set the tracker to either the left or right
hand even if the controller is not currently held but is being tracked.
You should always test this as this will lead to unwanted behavior.

In this scenario we can also specify an action for a pose in the action map
by setting the make_local_to_pose property to the pose action.
Use this in combination with an XRController3D
node that is using the same pose and you can now add a layer that allows
you to deviate from the tracked position of both your controller and the
related render model (see example below).

Note

Combining the above with hand tracking does introduce the problem
that hand tracking is completely independent from the action map
system. You will need to combine the hand tracking and controller
tracking poses to properly offset the render models.

This falls beyond the scope of this documentation.

### Render model manager example

You can download our render models demo [https://github.com/godotengine/godot-demo-projects/tree/master/xr/openxr_render_models]
which implements the setup described below.

![../../_images/openxr_render_models_setup.png](../../_images/openxr_render_models_setup.png)

In this setup we find an OpenXRRenderModelManager
node directly underneath our XROrigin3D node.
On this node our target property is set to None set and will handle
showing all render models that are currently not related to our left or
right hand controllers.

We then see the same setup for our left and right hand so we'll focus on
just the left hand.

We have an XRController3D that will track the
location of our hand.

Note

We are using the grip pose in this example. The palm pose is
arguably more suitable and predictable however it is not supported
by all XR runtimes. See the hand tracking demo project for a
solution to switching between these poses based on what is supported.

As a child of the node we have an AnimatableBody3D
node that follows the tracked location of the hand but will interact
with physics objects to stop the player's hand from going through walls etc.
This node has a collision shape that encapsulates the hand.

Note

It is important to set the physics priority so that this logic runs
after any physics logic that moves the XROrigin3D node or the hand
will lag a frame behind.

The script below shows a basic implementation for this that you can build
upon.

```gdscript
class_name CollisionHands3D
extends AnimatableBody3D
func _ready():
    # Make sure these are set correctly.
    top_level = true
    sync_to_physics = false
    process_physics_priority = -90
func _physics_process(_delta):
    # Follow our parent node around.
    var dest_transform = get_parent().global_transform
    # We just apply rotation for this example.
    global_basis = dest_transform.basis
    # Attempt to move to where our tracked hand is.
    move_and_collide(dest_transform.origin - global_position)
```

Finally we see another OpenXRRenderModelManager
node, this one with target set to the appropriate hand and
make_local_to_pose set to the correct pose.
This will ensure that the render models related to this hand are properly
shown and offset if our collision handler has altered the location.

## Render model node

The OpenXRRenderModel node implements
all the logic to display and position a given render model provided by
the render models API.

Instances of this node are added by the render model manager node we used up
above but you can interact with these directly if you wish.

Whenever Godot obtains information about a new render model an RID is
created to reference that render model.

By assigning that RID to the render_model property on this node,
the node will start displaying the render model and manage both the
transform that places the render model in the correct place and
animates all the sub objects.

The get_top_level_path function will return the top level path
associated with this render model. This will point to either the
left or right hand. As the top level path can be set or cleared
depending on whether the user picks up, or puts down, the controller
you can connect to the render_model_top_level_path_changes signal
and react to these changes.

Depending on your setup of the
OpenXRRenderModelManager nodes,
render models will be removed or added as their top level path changes.

## Backend access

The nodes we've detailed out above handle all the display logic
for us but it is possible to interact with the data that drives
this directly and create your own implementation.

For this you can access the
OpenXRRenderModelExtension
singleton.

This object also lets you query whether render models are
supported and enabled on the device currently being used by
calling the is_active function on this object.

The built-in logic implements the
interaction render model API [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_EXT_interaction_render_model]
that lists all render models related to controllers and similar
devices that are present in the action map.
It will automatically create and remove render model entities
that are exposed through this API.

As other extensions become available these can be implemented
in a GDExtension plugin. Such a plugin can call
render_model_create and render_model_destroy to
create the object that will provide access to that render
model through the core render models API.

You should not destroy a render model outside of this logic.

You can connect to the render_model_added and
render_model_removed signals to be informed when new render
models are added or removed.

The core methods for working with this API are listed
below:

Function | Description
render_model_get_all | Provides an array of RIDs for all render models
that are being tracked.
render_model_new_scene_instance | Provides a new scene that contains all meshes
needed to display the render model.
render_model_get_subaction_paths | Provides a list of subaction paths from your
action map related to this render mode.
render_model_get_top_level_path | Returns the top level path associated with this
render model (if any).
Use the render_model_top_level_path_changed
signal to react to this changing.
render_model_get_confidence | Returns the tracking confidence for the tracking
data for this render model.
render_model_get_root_transform | Returns the root transform for this render model
within our current reference space. This can be
used to place the render model in space.
render_model_get_animatable_node_count | Returns the number of nodes in our render model
scene that can be animated
render_model_get_animatable_node_name | Returns the name of the node that we can animate.
Note that this node can be any number of levels
deep within the scene.
render_model_is_animatable_node_visible | Returns true if this animatable node should be
visible
render_model_get_animatable_node_transform | Returns the transform for this animatable node.
This is a local transform that can be directly
applied.
# OpenXR spatial entities

For any sort of augmented reality application you need to access real world information, and be able to
track real world locations. OpenXR's spatial entities API was introduced for this exact purpose.

It has a very modular design. The core of the API defines how real world entities are structured,
how they are found, and how information about them is stored and accessed.

Various extensions are added on top, which implement specific systems such as marker tracking,
plane tracking, and anchors. These are referred to as spatial capabilities.

Each entity that can be handled by the system is broken up into smaller components, which makes it easy
to extend the system and add new capabilities.

Vendors have the ability to implement and expose additional capabilities and component types that can be
used with the core API. For Godot these can be implemented in extensions. These implementations
however fall outside of the scope of this manual.

Finally it is important to note that the spatial entity system makes use of asynchronous functions.
This means that you can start a process, and then get informed of it finishing later on.

## Setup

In order to use spatial entities you need to enable the related project settings.
You can find these in the OpenXR section:

![../../_images/openxr_spatial_entities_project_settings.png](../../_images/openxr_spatial_entities_project_settings.png)

Setting | Description
Enabled | Enables the core of the spatial entities system. This must be enabled for any of the spatial
entities systems to work.
Enable spatial anchors | Enables the spatial anchors capability that allow creating and tracking spatial anchors.
Enable persistent anchors | Enables the ability to make spatial anchors persistent. This means that their location is stored
and can be retrieved in subsequent sessions.
Enable built-in anchor detection | Enables our built-in anchor detection logic, this will automatically retrieve persistent anchors
and adjust the positioning of anchors when tracking is updated.
Enable plane tracking | Enables the plane tracking capability that allows detection of surfaces such as floors, walls,
ceilings, and tables.
Enable built-in plane detection | Enables our built-in plane detection logic, this will automatically react to new plane data
becoming available.
Enable marker tracking | Enables our marker tracking capability that allows detection of markers such as QR codes,
Aruco markers, and April tags.
Enable built-in marker tracking | Enables our built-in marker detection logic, this will automatically react to new markers being
found or markers being moved around the player's space.

Note

Note that various XR devices also require permission flags to be set. These will need to be
enabled in the export preset settings.

Enabling the different capabilities activates the related OpenXR APIs, but additional logic is needed
to interact with this data.
For each core system we have built-in logic that can be enabled that will do this for you.

We'll discuss the spatial entities system under the assumption that the built-in logic is enabled first.
We will then take a look at the underlying APIs and how you can implement this yourself, however it
should be noted that this is often overkill and that the underlying APIs are mostly exposed to allow
GDExtension plugins to implement additional capabilities.

## Creating our spatial manager

When spatial entities are detected or created an
OpenXRSpatialEntityTracker
object is instantiated and registered with the XRServer.

Each type of spatial entity will implement its own subclass and we can thus react differently to
each type of entity.

Generally speaking we will instance different subscenes for each type of entity.
As the tracker objects can be used with XRAnchor3D nodes, these subscenes
should have such a node as their root node.

All entity trackers will expose their location through the default pose.

We can automate creating these subscenes and adding them to our scene tree by creating a manager
object. As all locations are local to the XROrigin3D node, we should create
our manager as a child node of our origin node.

Below is the basis of the script that implements our manager logic:

```gdscript
class_name SpatialEntitiesManager
extends Node3D
## Signals a new spatial entity node was added.
signal added_spatial_entity(node: XRNode3D)
## Signals a spatial entity node is about to be removed.
signal removed_spatial_entity(node: XRNode3D)
## Scene to instantiate for spatial anchor entities.
@export var spatial_anchor_scene: PackedScene
## Scene to instantiate for plane tracking spatial entities.
@export var plane_tracker_scene: PackedScene
## Scene to instantiate for marker tracking spatial entities.
@export var marker_tracker_scene: PackedScene
# Trackers we manage nodes for.
var _managed_nodes: Dictionary[XRTracker, XRAnchor3D]
# Enter tree is called whenever our node is added to our scene.
func _enter_tree():
    # Connect to signals that inform us about tracker changes.
    XRServer.tracker_added.connect(_on_tracker_added)
    XRServer.tracker_updated.connect(_on_tracker_updated)
    XRServer.tracker_removed.connect(_on_tracker_removed)
    # Set up existing trackers.
    var trackers : Dictionary = XRServer.get_trackers(XRServer.TRACKER_ANCHOR)
    for tracker_name in trackers:
        var tracker: XRTracker = trackers[tracker_name]
        if tracker and tracker is OpenXRSpatialEntityTracker:
            _add_tracker(tracker)
# Exit tree is called whenever our node is removed from our scene.
func _exit_tree():
    # Clean up our signals.
    XRServer.tracker_added.disconnect(_on_tracker_added)
    XRServer.tracker_updated.disconnect(_on_tracker_updated)
    XRServer.tracker_removed.disconnect(_on_tracker_removed)
    # Clean up trackers.
    for tracker in _managed_nodes:
        removed_spatial_entity.emit(_managed_nodes[tracker])
        remove_child(_managed_nodes[tracker])
        _managed_nodes[tracker].queue_free()
    _managed_nodes.clear()
# See if this tracker should be managed by us and add it.
func _add_tracker(tracker: OpenXRSpatialEntityTracker):
    var new_node: XRAnchor3D
    if _managed_nodes.has(tracker):
        # Already being managed by us!
        return
    if tracker is OpenXRAnchorTracker:
        # Note: Generally spatial anchors are controlled by the developer and
        # are unlikely to be handled by our manager.
        # But just for completeness we'll add it in.
        if spatial_anchor_scene:
            var new_scene = spatial_anchor_scene.instantiate()
            if new_scene is XRAnchor3D:
                new_node = new_scene
            else:
                push_error("Spatial anchor scene doesn't have an XRAnchor3D as a root node and can't be used!")
                new_scene.free()
    elif tracker is OpenXRPlaneTracker:
        if plane_tracker_scene:
            var new_scene = plane_tracker_scene.instantiate()
            if new_scene is XRAnchor3D:
                new_node = new_scene
            else:
                push_error("Plane tracking scene doesn't have an XRAnchor3D as a root node and can't be used!")
                new_scene.free()
    elif tracker is OpenXRMarkerTracker:
        if marker_tracker_scene:
            var new_scene = marker_tracker_scene.instantiate()
            if new_scene is XRAnchor3D:
                new_node = new_scene
            else:
                push_error("Marker tracking scene doesn't have an XRAnchor3D as a root node and can't be used!")
                new_scene.free()
    else:
        # Type of spatial entity tracker we're not supporting?
        push_warning("OpenXR Spatial Entities: Unsupported anchor tracker " + tracker.get_name() + " of type " + tracker.get_class())
    if not new_node:
        # No scene defined or able to be instantiated? We're done!
        return
    # Set up and add to our scene.
    new_node.tracker = tracker.name
    new_node.pose = "default"
    _managed_nodes[tracker] = new_node
    add_child(new_node)
    added_spatial_entity.emit(new_node)
# A new tracker was added to our XRServer.
func _on_tracker_added(tracker_name: StringName, type: int):
    if type == XRServer.TRACKER_ANCHOR:
        var tracker: XRTracker = XRServer.get_tracker(tracker_name)
        if tracker and tracker is OpenXRSpatialEntityTracker:
            _add_tracker(tracker)
# A tracked managed by XRServer was changed.
func _on_tracker_updated(_tracker_name: StringName, _type: int):
    # For now we ignore this, there aren't any changes here we need to react
    # to and the instanced scene can react to this itself if needed.
    pass
# A tracker was removed from our XRServer.
func _on_tracker_removed(tracker_name: StringName, type: int):
    if type == XRServer.TRACKER_ANCHOR:
        var tracker: XRTracker = XRServer.get_tracker(tracker_name)
        if _managed_nodes.has(tracker):
            # We emit this right before we remove it!
            removed_spatial_entity.emit(_managed_nodes[tracker])
            # Remove the node.
            remove_child(_managed_nodes[tracker])
            # Queue free the node.
            _managed_nodes[tracker].queue_free()
            # And remove from our managed nodes.
            _managed_nodes.erase(tracker)
```

## Spatial anchors

Spatial anchors allow us to map real world locations in our virtual world in such a way that the
XR runtime will keep track of these locations and adjust them as needed.
If supported, anchors can be made persistent which means the anchors will be recreated in the correct
location when your application starts again.

You can think of use cases such as:
- placing virtual windows around your space that are recreated when your application restarts
- placing virtual objects on your table or on your walls and have them recreated

Spatial anchors are tracked using OpenXRAnchorTracker objects
registered with the XRServer.

When needed, the location of the spatial anchor will be updated automatically; the pose on the
related tracker will be updated and thus the XRAnchor3D node will
reposition.

When a spatial anchor has been made persistent, a Universally Unique Identifier (or UUID) is
assigned to the anchor. You will need to store this with whatever information you need to
reconstruct the scene.
In our example code below we'll simply call set_scene_path and get_scene_path, but you
will need to supply your own implementations for these functions.

In order to create a persistent anchor you need to follow a specific flow:
- Create the spatial anchor
- Wait until the tracking status changes to ENTITY_TRACKING_STATE_TRACKING
- Make the anchor persistent
- Obtain the UUID and save it

When an existing persistent anchor is found a new tracker is added that has the UUID already
set. It is this difference in workflow that allows us to correctly react to new and existing
persistent anchors.

Note

If you unpersist an anchor, the UUID is destroyed but the anchor is not
removed automatically.
You will need to react to the completion of unpersisting an anchor and then clean it up.
Also you will get an error if you try to destroy an anchor that is still persistent.

To complete our anchor system we start by creating a scene that we'll set as the scene
to instantiate for anchors on our spatial manager node.

This scene should have an XRAnchor3D node as the root but nothing
else. We will add a script to it that will load a subscene that contains the actual visual
aspect of our anchor so we can create different anchors in our scene.
We'll assume the intention is to make these anchors persistent and save the path to this
subscene as metadata for our UUID.

```gdscript
class_name OpenXRSpatialAnchor3D
extends XRAnchor3D
var anchor_tracker: OpenXRAnchorTracker
var child_scene: Node
var made_persistent: bool = false
## Return the scene path for our UUID.
func get_scene_path(p_uuid: String) -> String:
    # Placeholder, implement this.
    return ""
## Store our scene path for our UUID.
func set_scene_path(p_uuid: String, p_scene_path: String):
    # Placeholder, implement this.
    pass
## Remove info related to our UUID.
func remove_uuid(p_uuid: String):
    # Placeholder, implement this.
    pass
## Set our child scene for this anchor, call this when creating a new anchor.
func set_child_scene(p_child_scene_path: String):
    var packed_scene: PackedScene = load(p_child_scene_path)
    if not packed_scene:
        return
    child_scene = packed_scene.instantiate()
    if not child_scene:
        return
    add_child(child_scene)
# Called when our tracking state changes.
func _on_spatial_tracking_state_changed(new_state) -> void:
    if new_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_TRACKING and not made_persistent:
        # Only attempt to do this once.
        made_persistent = true
        # This warning is optional if you don't want to rely on persistence.
        if not OpenXRSpatialAnchorCapability.is_spatial_persistence_supported():
            push_warning("Persistent spatial anchors are not supported on this device!")
            return
        # Make this persistent, this will notify that the UUID changed on the anchor,
        # we can then store our scene path which we've already applied to our
        # tracked scene.
        OpenXRSpatialAnchorCapability.persist_anchor(anchor_tracker, RID(), Callable())
func _on_uuid_changed() -> void:
    if anchor_tracker.uuid != "":
        made_persistent = true
        if child_scene:
            # If we already have a subscene, save that with the UUID.
            set_scene_path(anchor_tracker.uuid, child_scene.scene_file_path)
        else:
            # If we do not, look up the UUID in our stored cache.
            var scene_path: String = get_scene_path(anchor_tracker.uuid)
            if scene_path.is_empty():
                # Give a warning that we don't have a scene file stored for this UUID.
                push_warning("Unknown UUID given, can't determine child scene.")
                # Load a default scene so we can at least see something.
                set_child_scene("res://unknown_anchor.tscn")
                return
            set_child_scene(scene_path)
func _ready():
    anchor_tracker = XRServer.get_tracker(tracker)
    if anchor_tracker:
        _on_uuid_changed()
        anchor_tracker.spatial_tracking_state_changed.connect(_on_spatial_tracking_state_changed)
        anchor_tracker.uuid_changed.connect(_on_uuid_changed)
```

With our anchor scene in place we can add a couple of functions to our spatial manager script
to create or remove anchors:

```gdscript
...
## Create a new spatial anchor with the associated child scene.
## If persistent anchors are supported, this will be created as a persistent node
## and we will store the child scene path with the anchor's UUID for future recreation.
func create_spatial_anchor(p_transform: Transform3D, p_child_scene_path: String):
    # Do we have anchor support?
    if not OpenXRSpatialAnchorCapability.is_spatial_anchor_supported():
        push_error("Spatial anchors are not supported on this device!")
        return
    # Adjust our transform to local space.
    var t: Transform3D = global_transform.inverse() * p_transform
    # Create anchor on our current manager.
    var new_anchor = OpenXRSpatialAnchorCapability.create_new_anchor(t, RID())
    if not new_anchor:
        push_error("Couldn't create an anchor for %s." % [ p_child_scene_path ])
        return
    # Creating a new anchor should have resulted in an XRAnchor being added to the scene
    # by our manager. We can thus continue assuming this has happened.
    var anchor_scene = get_tracked_scene(new_anchor)
    if not anchor_scene:
        push_error("Couldn't locate anchor scene for %s, has the manager been configured with an applicable anchor scene?" % [ new_anchor.name ])
        return
    if not anchor_scene is OpenXRSpatialAnchor3D:
        push_error("Anchor scene for %s is not an OpenXRSpatialAnchor3D scene, has the manager been configured with an applicable anchor scene?" % [ new_anchor.name ])
        return
    anchor_scene.set_child_scene(p_child_scene_path)
## Removes this spatial anchor from our scene.
## If the spatial anchor is persistent, the associated UUID will be cleared.
func remove_spatial_anchor(p_anchor: XRAnchor3D):
    # Do we have anchor support?
    if not OpenXRSpatialAnchorCapability.is_spatial_anchor_supported():
        push_error("Spatial anchors are not supported on this device!")
        return
    var tracker: XRTracker = XRServer.get_tracker(p_anchor.tracker)
    if tracker and tracker is OpenXRAnchorTracker:
        var anchor_tracker: OpenXRAnchorTracker = tracker
        if anchor_tracker.has_uuid() and OpenXRSpatialAnchorCapability.is_spatial_persistence_supported():
            # If we have a UUID we should first make the anchor unpersistent
            # and then remove it on its callback.
            remove_uuid(anchor_tracker.uuid)
            OpenXRSpatialAnchorCapability.unpersist_anchor(anchor_tracker, RID(), _on_unpersist_complete)
        else:
            # Otherwise we can just remove it.
            # This will remove it from the XRServer, which in turn will trigger cleaning up our node.
            OpenXRSpatialAnchorCapability.remove_anchor(tracker)
func _on_unpersist_complete(p_tracker: XRTracker):
    # Our tracker is now no longer persistent, we can remove it.
    OpenXRSpatialAnchorCapability.remove_anchor(p_tracker)
## Retrieve the scene we've added for a given tracker (if any).
func get_tracked_scene(p_tracker: XRTracker) -> XRNode3D:
    for node in get_children():
        if node is XRNode3D and node.tracker == p_tracker.name:
            return node
    return null
```

Note

There seems to be a bit of magic going on in the code above.
Whenever a spatial anchor is created or removed on our anchor capability,
the related tracker object is created or destroyed.
This results in the spatial manager adding or removing the child scene for this
anchor. Hence we can rely on this here.

## Plane tracking

Plane tracking allows us to detect surfaces such as walls, floors, ceilings, and tables in
the player's vicinity. This data could come from a room capture performed by the user at
any time in the past, or detected live by optical sensors.
The plane tracking extension doesn't make a distinction here.

Note

Some XR runtimes do require vendor extensions to enable and/or configure this process
but the data will be exposed through this extension.

The code we wrote up above for the spatial manager will already detect our new planes.
We do need to set up a new scene and assign that scene to the spatial manager.

The root node for this scene must be an XRAnchor3D node.
We'll add a StaticBody3D node as a child and add a
CollisionShape3D and MeshInstance3D
node as children of the static body.

![../../_images/openxr_plane_anchor.png](../../_images/openxr_plane_anchor.png)

The static body and collision shape will allow us to make the plane interactable.

The mesh instance node allows us to apply a "hole punch" material to the plane,
when combined with passthrough this turns our plane into a visual occluder.
Alternatively we can assign a material that will visualize the plane for debugging.

We configure this material as the material_override material on our MeshInstance3D.
For our "hole punch" material, create a ShaderMaterial
and use the following code as the shader code:

```glsl
shader_type spatial;
render_mode unshaded, shadow_to_opacity;
void fragment() {
    ALBEDO = vec3(0.0, 0.0, 0.0);
}
```

We also need to add a script to our scene to ensure our collision and mesh are applied.

```gdscript
extends XRAnchor3D
var plane_tracker: OpenXRPlaneTracker
func _update_mesh_and_collision():
    if plane_tracker:
        # Place our static body using our offset so both collision
        # and mesh are positioned correctly.
        $StaticBody3D.transform = plane_tracker.get_mesh_offset()
        # Set our mesh so we can occlude the surface.
        $StaticBody3D/MeshInstance3D.mesh = plane_tracker.get_mesh()
        # And set our shape so we can have things collide things with our surface.
        $StaticBody3D/CollisionShape3D.shape = plane_tracker.get_shape()
func _ready():
    plane_tracker = XRServer.get_tracker(tracker)
    if plane_tracker:
        _update_mesh_and_collision()
        plane_tracker.mesh_changed.connect(_update_mesh_and_collision)
```

If supported by the XR runtime there is additional metadata you can query on the plane tracker
object.
Of specific note is the plane_label property that, if available, identifies the type of surface.
Please consult the OpenXRPlaneTracker class documentation for
further information.

## Marker tracking

Marker tracking detects specific markers in the real world. These are usually printed images such
as QR codes.

The API exposes support for 4 different codes, QR codes, Micro QR codes, Aruco codes, and April tags,
however XR runtimes are not required to support them all.

When markers are detected, OpenXRMarkerTracker objects are
instantiated and registered with the XRServer.

Our existing spatial manager code already detects these, all we need to do is create a scene
with an XRAnchor3D node at the root, save this, and assign it to the
spatial manager as the scene to instantiate for markers.

The marker tracker should be fully configured when assigned, so all that is needed is a
_ready function that reacts to the marker data. Below is a template for the
required code:

```gdscript
extends XRAnchor3D
var marker_tracker: OpenXRMarkerTracker
func _ready():
    marker_tracker = XRServer.get_tracker(tracker)
    if marker_tracker:
        match marker_tracker.marker_type:
            OpenXRSpatialComponentMarkerList.MARKER_TYPE_QRCODE:
                var data = marker_tracker.get_marker_data()
                if data is String:
                    # Data is a QR code as a string, usually a URL.
                    pass
                elif data is PackedByteArray:
                    # Data is binary, can be anything.
                    pass
            OpenXRSpatialComponentMarkerList.MARKER_TYPE_MICRO_QRCODE:
                var data = marker_tracker.get_marker_data()
                if data is String:
                    # Data is a QR code as a string, usually a URL.
                    pass
                elif data is PackedByteArray:
                    # Data is binary, can be anything.
                    pass
            OpenXRSpatialComponentMarkerList.MARKER_TYPE_ARUCO:
                # Use marker_tracker.marker_id to identify the marker.
                pass
            OpenXRSpatialComponentMarkerList.MARKER_TYPE_APRIL_TAG:
                # Use marker_tracker.marker_id to identify the marker.
                pass
```

As we can see, QR Codes provide a data block that is either a string or a byte array.
Aruco and April tags provide an ID that is read from the code.

It's up to your use case how best to link the marker data to the scene that needs to be loaded.
An example would be to encode the name of the asset you wish to display in a QR code.

## Backend access

For most purposes the core system, along with any vendor extensions, should be what most
users would use as provided.

For those who are implementing vendor extensions, or those for whom the built-in logic doesn't
suffice, backend access is provided through a set of singleton objects.

These objects can also be used to query what capabilities are supported by the headset in use.
We've already added code that checks for these in our spatial manager and spatial anchor code
in the sections above.

Note

The spatial entities system will encapsulate many OpenXR entities in resources that are
returned as RIDs.

### Spatial entity core

The core spatial entity functionality is exposed through the
OpenXRSpatialEntityExtension singleton.

Specific logic is exposed through capabilities that introduce specialised component types,
and give access to specific types of entities, however they all use the same mechanisms
for accessing the entity data managed by the spatial entity system.

We'll start by having a look at the individual components that make up the core system.

#### Spatial contexts

A spatial context is the main object through which we query the spatial entities system.
Spatial contexts allow us to configure how we interact with one or more capabilities.

It's recommended to create a spatial context for each capability that you wish to interact
with, in fact, this is what Godot does for its built-in logic.

We start by setting the capability configuration objects for the capabilities we wish to
access.
Each capability will enable the components we support for that capability.
Settings can determine which components will be enabled.
We'll look at these configuration objects in more detail as we look at each supported capability.

Creating a spatial context is an asynchronous action. This means we ask the XR runtime to
create a spatial context, and at a point in the future the XR runtime will provide us
with the result.

The following script is the start of our example and can be added as a node to your scene.
It shows the creation of a spatial context for plane tracking,
and sets up our entity discovery.

```gdscript
extends Node
var spatial_context: RID
func _set_up_spatial_context():
    # Already set up?
    if spatial_context:
        return
    # Not supported or we're not yet ready?
    if not OpenXRSpatialPlaneTrackingCapability.is_supported():
        return
    # We'll use plane tracking as an example here, our configuration object
    # here does not have any additional configuration. It just needs to exist.
    var plane_capability : OpenXRSpatialCapabilityConfigurationPlaneTracking = OpenXRSpatialCapabilityConfigurationPlaneTracking.new()
    var future_result : OpenXRFutureResult = OpenXRSpatialEntityExtension.create_spatial_context([ plane_capability ])
    # Wait for async completion.
    await future_result.completed
    # Obtain our result.
    spatial_context = future_result.get_spatial_context()
    if spatial_context:
        # Connect to our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.connect(_on_perform_discovery)
        # Perform our initial discovery.
        _on_perform_discovery(spatial_context)
func _enter_tree():
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        # Just in case our session hasn't started yet,
        # call our spatial context creation on start.
        openxr_interface.session_begun.connect(_set_up_spatial_context)
        # And in case it is already up and running, call it already,
        # it will exit if we've called it too early.
        _set_up_spatial_context()
func _exit_tree():
    if spatial_context:
        # Disconnect from our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.disconnect(_on_perform_discovery)
        # Free our spatial context, this will clean it up.
        OpenXRSpatialEntityExtension.free_spatial_context(spatial_context)
        spatial_context = RID()
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        openxr_interface.session_begun.disconnect(_set_up_spatial_context)
func _on_perform_discovery(p_spatial_context):
    # See next section.
    pass
```

#### Discovery snapshots

Once our spatial context has been created the XR runtime will start managing spatial entities
according to the configuration of the specified capabilities.

In order to find new entities, or to get information about our current entities, we can create
a discovery snapshot. This will tell the XR runtime to gather specific data related to all
the spatial entities currently managed by the spatial context.

This function is asynchronous as it may take some time to gather this data and offer its results.
Generally speaking you will want to perform a discovery snapshot when new entities are found.
OpenXR emits an event when there are new entities to be processed, this results in the
spatial_discovery_recommended signal being emitted by our
OpenXRSpatialEntityExtension singleton.

Note in the example code shown above, we're already connecting to this signal and calling the
_on_perform_discovery method on our node. Let's implement this:

```gdscript
...
var discovery_result : OpenXRFutureResult
func _on_perform_discovery(p_spatial_context):
    # We get this signal for all spatial contexts, so exit if this is not for us.
    if p_spatial_context != spatial_context:
        return
    # If we currently have an ongoing discovery result, cancel it.
    if discovery_result:
        discovery_result.cancel_discovery()
    # Perform our discovery.
    discovery_result = OpenXRSpatialEntityExtension.discover_spatial_entities(spatial_context, [ \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_BOUNDED_2D, \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_PLANE_ALIGNMENT \
        ])
    # Wait for async completion.
    await discovery_result.completed
    var snapshot : RID = discovery_result.get_spatial_snapshot()
    if snapshot:
        # Process our snapshot result.
        _process_snapshot(snapshot)
        # And clean up our snapshot.
        OpenXRSpatialEntityExtension.free_spatial_snapshot(snapshot)
func _process_snapshot(p_snapshot):
    # See further down.
    pass
```

Note that when calling discover_spatial_entities we specify a list of components.
The discovery query will find any entity that is managed by the spatial context and has
at least one of the specified components.

#### Update snapshots

Performing an update snapshot allows us to get updated information about entities
we already found previously with our discovery snapshot.
This function is synchronous, and is mainly meant to obtain status and positioning data
and can be run every frame.

Generally speaking you would only perform update snapshots when it's likely entities
change or have a lifetime process. A good example of this are persistent anchors and
markers. Consult the documentation about a capability to determine if this is needed.

It is not needed for plane tracking however to complete our example, here is an example
of what an update snapshot would look like for plane tracking if we needed one:

```gdscript
...
func _process(_delta):
    if not spatial_context:
        return
    if entities.is_empty():
        return
    var entity_rids: Array[RID]
    for entity_id in entities:
        entity_rids.push_back(entities[entity_id].entity)
    var snapshot : RID = OpenXRSpatialEntityExtension.update_spatial_entities(spatial_context, entity_rids, [ \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_BOUNDED_2D, \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_PLANE_ALIGNMENT \
        ])
    if snapshot:
        # Process our snapshot.
        _process_snapshot(snapshot)
        # And clean up our snapshot.
        OpenXRSpatialEntityExtension.free_spatial_snapshot(snapshot)
```

Note that in our example here we're using the same _process_snapshot function to process the snapshot.
This makes sense in most situations. However if the components you've specified when creating the snapshot
are different between your discovery snapshot and your update snapshot,
you have to take the different components into account.

#### Querying snapshots

Once we have a snapshot we can run queries over that snapshot to obtain the data held within.
The snapshot is guaranteed to remain unchanged until you free it.

For each component we've added to our snapshot we have an accompanying data object.
This data object has a double function, adding it to your query ensures we query that component type,
and it is the object into which the queried data is loaded.

There is one special data object that must always be added to our request list as the very first
entry and that is OpenXRSpatialQueryResultData.
This object will hold an entry for every returned entity with its unique ID and the current state
of the entity.

Completing our discovery logic we add the following:

```gdscript
...
var entities : Dictionary[int, OpenXRSpatialEntityTracker]
func _process_snapshot(p_snapshot):
    # Always include our query result data.
    var query_result_data : OpenXRSpatialQueryResultData = OpenXRSpatialQueryResultData.new()
    # Add our bounded 2D component data.
    var bounded2d_list : OpenXRSpatialComponentBounded2DList = OpenXRSpatialComponentBounded2DList.new()
    # And our plane alignment component data.
    var alignment_list : OpenXRSpatialComponentPlaneAlignmentList = OpenXRSpatialComponentPlaneAlignmentList.new()
    if OpenXRSpatialEntityExtension.query_snapshot(p_snapshot, [ query_result_data, bounded2d_list, alignment_list]):
        for i in query_result_data.get_entity_id_size():
            var entity_id = query_result_data.get_entity_id(i)
            var entity_state = query_result_data.get_entity_state(i)
            if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_STOPPED:
                # This state should only appear when doing an update snapshot
                # and tells us this entity is no longer tracked.
                # We thus remove it from our dictionary which should result
                # in the entity being cleaned up.
                if entities.has(entity_id):
                    var entity_tracker : OpenXRSpatialEntityTracker = entities[entity_id]
                    entity_tracker.spatial_tracking_state = entity_state
                    XRServer.remove_tracker(entity_tracker)
                    entities.erase(entity_id)
            else:
                var entity_tracker : OpenXRSpatialEntityTracker
                var register_with_xr_server : bool = false
                if entities.has(entity_id):
                    entity_tracker = entities[entity_id]
                else:
                    entity_tracker = OpenXRSpatialEntityTracker.new()
                    entity_tracker.entity = OpenXRSpatialEntityExtension.make_spatial_entity(spatial_context, entity_id)
                    entities[entity_id] = entity_tracker
                    register_with_xr_server = true
                # Copy the state.
                entity_tracker.spatial_tracking_state = entity_state
                # If we're tracking, we should query the rest of our components.
                if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_TRACKING:
                    var center_pose : Transform3D = bounded2d_list.get_center_pose(i)
                    entity_tracker.set_pose("default", center_pose, Vector3(), Vector3(), XRPose.XR_TRACKING_CONFIDENCE_HIGH)
                    # For this example I'm using OpenXRSpatialEntityTracker which does not
                    # hold further data. You should extend this class to store the additional
                    # state retrieved. For plane tracking this would be OpenXRPlaneTracker
                    # and we can store the following data in the tracker:
                    var size : Vector2 = bounded2d_list.get_size(i)
                    var alignment = alignment_list.get_plane_alignment(i)
                else:
                    entity_tracker.invalidate_pose("default")
                # We don't register our tracker until after we've set our initial data.
                if register_with_xr_server:
                    XRServer.add_tracker(entity_tracker)
```

Note

In the above example we're relying on ENTITY_TRACKING_STATE_STOPPED to clean up
spatial entities that are no longer being tracked. This is only available with update snapshots.

For capabilities that only rely on discovery snapshots you may wish to do a cleanup based on
entities that are no longer part of the snapshot instead of relying on the state change.

#### Spatial entities

With the above information we now know how to query our spatial entities and get information about
them, but there is a little more we need to look at when it comes to the entities themselves.

In theory we're getting all our data from our snapshots, however OpenXR has an extra API
where we create a spatial entity object from our entity ID.
While this object exists the XR runtime knows that we are using this entity and that the
entity is not cleaned up early. This is a prerequisite for performing an update query on
this entity.

In our example code we do so by calling OpenXRSpatialEntityExtension.make_spatial_entity.

Some spatial entity APIs will automatically create the object for us.
In this case we need to call OpenXRSpatialEntityExtension.add_spatial_entity to register
the created object with our implementation.

Both functions return an RID that we can use in further functions that require our entity object.

When we're done we can call OpenXRSpatialEntityExtension.free_spatial_entity.

Note that we didn't do so in our example code. This is automatically handled when our
OpenXRSpatialEntityTracker instance is destroyed.

### Spatial anchor capability

Spatial anchors are managed by our OpenXRSpatialAnchorCapability
singleton object.
After the OpenXR session has been created you can call OpenXRSpatialAnchorCapability.is_spatial_anchor_supported
to check if the spatial anchor feature is supported on your hardware.

The spatial anchor capability breaks the mold a little from what we've shown above.

The spatial anchor system allows us to identify, track, persist, and share a physical location.
What makes this different is that we're creating and destroying the anchor and are thus
managing its lifecycle.

We thus only use the discovery system to discover anchors created and persisted in previous sessions,
or anchors shared with us.

Note

Sharing of anchors is currently not supported in the spatial entities specification.

As we showed in our example before we always start with creating a spatial context but now using the
OpenXRSpatialCapabilityConfigurationAnchor
configuration object.
We'll show an example of this code after we discuss persistence scopes.
First we'll look at managing local anchors.

There is no difference in creating spatial anchors from what we've discussed around the built-in
logic. The only important thing is to pass your own spatial context as a parameter to
OpenXRSpatialAnchorCapability.create_new_anchor.

Making an anchor persistent requires you to wait until the anchor is tracking, this means that you
must perform update queries for any anchor you create so you can process state changes.

In order to enable making anchors persistent you also have to set up a persistence scope.
In the core of OpenXR two types of persistence scopes are supported:

Enum | Description
PERSISTENCE_SCOPE_SYSTEM_MANAGED | Provides the application with read-only access (i.e. applications cannot modify this store)
to spatial entities persisted and managed by the system.
The application can use the UUID in the persistence component for this store to correlate
entities across spatial contexts and device reboots.
PERSISTENCE_SCOPE_LOCAL_ANCHORS | Persistence operations and data access is limited to spatial anchors, on the same device,
for the same user and app (using persist_anchor and
unpersist_anchor functions)

We'll start with a new script that handles our spatial anchors. It will be similar to the
script presented earlier but with a few differences.

The first being the creation of our persistence scope.

```gdscript
extends Node
var persistence_context : RID
func _set_up_persistence_context():
    # Already set up?
    if persistence_context:
        # Check our spatial context.
        _set_up_spatial_context()
        return
    # Not supported or we're not yet ready? Just exit.
    if not OpenXRSpatialAnchorCapability.is_spatial_anchor_supported():
        return
    # If we can't use a persistence scope, just create our spatial context without one.
    if not OpenXRSpatialAnchorCapability.is_spatial_persistence_supported():
        _set_up_spatial_context()
        return
    var scope : int = 0
    if OpenXRSpatialAnchorCapability.is_persistence_scope_supported(OpenXRSpatialAnchorCapability.PERSISTENCE_SCOPE_LOCAL_ANCHORS):
        scope = OpenXRSpatialAnchorCapability.PERSISTENCE_SCOPE_LOCAL_ANCHORS
    elif OpenXRSpatialAnchorCapability.is_persistence_scope_supported(OpenXRSpatialAnchorCapability.PERSISTENCE_SCOPE_SYSTEM_MANAGED):
        scope = OpenXRSpatialAnchorCapability.PERSISTENCE_SCOPE_SYSTEM_MANAGED
    else:
        # Don't have a known persistence scope, report and just set up without it.
        push_error("No known persistence scope is supported.")
        _set_up_spatial_context()
        return
    # Create our persistence scope.
    var future_result : OpenXRFutureResult = OpenXRSpatialAnchorCapability.create_persistence_context(scope)
    if not future:
        # Couldn't create persistence scope? Just set up without it.
        _set_up_spatial_context()
        return
    # Now wait for our process to complete.
    await future_result.completed
    # Get our result.
    persistence_context = future_result.get_result()
    if persistence_context:
        # Now set up our spatial context.
        _set_up_spatial_context()
func _enter_tree():
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        # Just in case our session hasn't started yet,
        # call our context creation on start beginning with our persistence scope.
        openxr_interface.session_begun.connect(_set_up_persistence_context)
        # And in case it is already up and running, call it already,
        # it will exit if we've called it too early.
        _set_up_persistence_context()
func _exit_tree():
    if spatial_context:
        # Disconnect from our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.disconnect(_on_perform_discovery)
        # Free our spatial context, this will clean it up.
        OpenXRSpatialEntityExtension.free_spatial_context(spatial_context)
        spatial_context = RID()
    if persistence_context:
        # Free our persistence context...
        OpenXRSpatialAnchorCapability.free_persistence_context(persistence_context)
        persistence_context = RID()
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        openxr_interface.session_begun.disconnect(_set_up_persistence_context)
```

With our persistence scope created, we can now create our spatial context.

```gdscript
...
var spatial_context: RID
func _set_up_spatial_context():
    # Already set up?
    if spatial_context:
        return
    # Not supported or we're not yet set up.
    if not OpenXRSpatialAnchorCapability.is_spatial_anchor_supported():
        return
    # Create our anchor capability.
    var anchor_capability : OpenXRSpatialCapabilityConfigurationAnchor = OpenXRSpatialCapabilityConfigurationAnchor.new()
    # And set up our persistence configuration object (if needed).
    var persistence_config : OpenXRSpatialContextPersistenceConfig
    if persistence_context:
        persistence_config = OpenXRSpatialContextPersistenceConfig.new()
        persistence_config.add_persistence_context(persistence_context)
    var future_result : OpenXRFutureResultg = OpenXRSpatialEntityExtension.create_spatial_context([ anchor_capability ], persistence_config)
    # Wait for async completion.
    await future_result.completed
    # Obtain our result.
    spatial_context = future_result.get_spatial_context()
    if spatial_context:
        # Connect to our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.connect(_on_perform_discovery)
        # Perform our initial discovery.
        _on_perform_discovery(spatial_context)
```

Creating our discovery snapshot for our anchors is nearly the same as we did before, however it only makes sense
to create our snapshot for persistent anchors. We already know the anchors we created during our session, we
just want access to those coming from the XR runtime.

We also want to perform regular update queries, here we are only interested in the state so we do want to
process our snapshot slightly differently.

The anchor system gives us access to two components:

Component | Data class | Description
COMPONENT_TYPE_ANCHOR | OpenXRSpatialComponentAnchorList | Provides us with the pose (location + orientation) of each anchor
COMPONENT_TYPE_PERSISTENCE | OpenXRSpatialComponentPersistenceList | Provides us with the persistence state and UUID of each anchor

```gdscript
...
var discovery_result : OpenXRFutureResult
var entities : Dictionary[int, OpenXRAnchorTracker]
func _on_perform_discovery(p_spatial_context):
    # We get this signal for all spatial contexts, so exit if this is not for us.
    if p_spatial_context != spatial_context:
        return
    # Skip this if we don't have a persistence context.
    if not persistence_context:
        return
    # If we currently have an ongoing discovery result, cancel it.
    if discovery_result:
        discovery_result.cancel_discovery()
    # Perform our discovery.
    discovery_result = OpenXRSpatialEntityExtension.discover_spatial_entities(spatial_context, [ \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_ANCHOR, \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_PERSISTENCE \
        ])
    # Wait for async completion.
    await discovery_result.completed
    var snapshot : RID = discovery_result.get_spatial_snapshot()
    if snapshot:
        # Process our snapshot result.
        _process_snapshot(snapshot, true)
        # And clean up our snapshot.
        OpenXRSpatialEntityExtension.free_spatial_snapshot(snapshot)
func _process(_delta):
    if not spatial_context:
        return
    if entities.is_empty():
        return
    var entity_rids: Array[RID]
    for entity_id in entities:
        entity_rids.push_back(entities[entity_id].entity)
    # We just want our anchor component here.
    var snapshot : RID = OpenXRSpatialEntityExtension.update_spatial_entities(spatial_context, entity_rids, [ \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_ANCHOR, \
        ])
    if snapshot:
        # Process our snapshot.
        _process_snapshot(snapshot)
        # And clean up our snapshot.
        OpenXRSpatialEntityExtension.free_spatial_snapshot(snapshot)
func _process_snapshot(p_snapshot, p_get_uuids):
    pass
```

Finally we can process our snapshot. Note that we are using OpenXRAnchorTracker
as our tracker class as this already has all the support for anchors built in.

```gdscript
...
func _process_snapshot(p_snapshot, p_get_uuids):
    var result_data : Array
    # Always include our query result data.
    var query_result_data : OpenXRSpatialQueryResultData = OpenXRSpatialQueryResultData.new()
    result_data.push_back(query_result_data)
    # Add our anchor component data.
    var anchor_list : OpenXRSpatialComponentAnchorList = OpenXRSpatialComponentAnchorList.new()
    result_data.push_back(anchor_list)
    # And our persistent component data.
    var persistent_list : OpenXRSpatialComponentPersistenceList
    if p_get_uuids:
        # Only add this when we need it.
        persistent_list = OpenXRSpatialComponentPersistenceList.new()
        result_data.push_back(persistent_list)
    if OpenXRSpatialEntityExtension.query_snapshot(p_snapshot, result_data):
        for i in query_result_data.get_entity_id_size():
            var entity_id = query_result_data.get_entity_id(i)
            var entity_state = query_result_data.get_entity_state(i)
            if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_STOPPED:
                # This state should only appear when doing an update snapshot
                # and tells us this entity is no longer tracked.
                # We thus remove it from our dictionary which should result
                # in the entity being cleaned up.
                if entities.has(entity_id):
                    var entity_tracker : OpenXRAnchorTracker = entities[entity_id]
                    entity_tracker.spatial_tracking_state = entity_state
                    XRServer.remove_tracker(entity_tracker)
                    entities.erase(entity_id)
            else:
                var entity_tracker : OpenXRAnchorTracker
                var register_with_xr_server : bool = false
                if entities.has(entity_id):
                    entity_tracker = entities[entity_id]
                else:
                    entity_tracker = OpenXRAnchorTracker.new()
                    entity_tracker.entity = OpenXRSpatialEntityExtension.make_spatial_entity(spatial_context, entity_id)
                    entities[entity_id] = entity_tracker
                    register_with_xr_server = true
                # Copy the state.
                entity_tracker.spatial_tracking_state = entity_state
                # If we're tracking, we update our position.
                if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_TRACKING:
                    var anchor_transform = anchor_list.get_entity_pose(i)
                    entity_tracker.set_pose("default", anchor_transform, Vector3(), Vector3(), XRPose.XR_TRACKING_CONFIDENCE_HIGH)
                else:
                    entity_tracker.invalidate_pose("default")
                # But persistence data is a big exception, it can be provided even if we're not tracking.
                if p_get_uuids:
                    var persistent_state = persistent_list.get_persistent_state(i)
                    if persistent_state == 1:
                        entity_tracker.uuid = persistent_list.get_persistent_uuid(i)
                # We don't register our tracker until after we've set our initial data.
                if register_with_xr_server:
                    XRServer.add_tracker(entity_tracker)
```

### Plane tracking capability

Plane tracking is handled by the
OpenXRSpatialPlaneTrackingCapability
singleton class.

After the OpenXR session has been created you can call OpenXRSpatialPlaneTrackingCapability.is_supported
to check if the plane tracking feature is supported on your hardware.

While we've provided most of the code for plane tracking up above, we'll present the full implementation below
as it has a few small tweaks.
There is no need to update snapshots here, we just do our discovery snapshot and implement our process function.

Plane tracking gives access to two components that are guaranteed to be supported, and three optional components.

Component | Data class | Description
COMPONENT_TYPE_BOUNDED_2D | OpenXRSpatialComponentBounded2DList | Provides us with the center pose and bounding rectangle for each plane.
COMPONENT_TYPE_PLANE_ALIGNMENT | OpenXRSpatialComponentPlaneAlignmentList | Provides us with the alignment of each plane
COMPONENT_TYPE_MESH_2D | OpenXRSpatialComponentMesh2DList | Provides us with a 2D mesh that shapes each plane
COMPONENT_TYPE_POLYGON_2D | OpenXRSpatialComponentPolygon2DList | Provides us with a 2D polygon that shapes each plane
COMPONENT_TYPE_PLANE_SEMANTIC_LABEL | OpenXRSpatialComponentPlaneSemanticLabelList | Provides us with a type identification of each plane

Our plane tracking configuration object already enables all supported components, but we'll need to interrogate
it so we'll store our instance in a member variable.
We can use our OpenXRPlaneTracker tracker object to store our component data.

```gdscript
extends Node
var plane_capability : OpenXRSpatialCapabilityConfigurationPlaneTracking
var spatial_context: RID
var discovery_result : OpenXRFutureResult
var entities : Dictionary[int, OpenXRPlaneTracker]
func _set_up_spatial_context():
    # Already set up?
    if spatial_context:
        return
    # Not supported or we're not yet ready?
    if not OpenXRSpatialPlaneTrackingCapability.is_supported():
        return
    # We'll use plane tracking as an example here, our configuration object
    # here does not have any additional configuration. It just needs to exist.
    plane_capability = OpenXRSpatialCapabilityConfigurationPlaneTracking.new()
    var future_result : OpenXRFutureResult = OpenXRSpatialEntityExtension.create_spatial_context([ plane_capability ])
    # Wait for async completion.
    await future_result.completed
    # Obtain our result.
    spatial_context = future_result.get_spatial_context()
    if spatial_context:
        # Connect to our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.connect(_on_perform_discovery)
        # Perform our initial discovery.
        _on_perform_discovery(spatial_context)
func _enter_tree():
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        # Just in case our session hasn't started yet,
        # call our spatial context creation on start.
        openxr_interface.session_begun.connect(_set_up_spatial_context)
        # And in case it is already up and running, call it already,
        # it will exit if we've called it too early.
        _set_up_spatial_context()
func _exit_tree():
    if spatial_context:
        # Disconnect from our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.disconnect(_on_perform_discovery)
        # Free our spatial context, this will clean it up.
        OpenXRSpatialEntityExtension.free_spatial_context(spatial_context)
        spatial_context = RID()
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        openxr_interface.session_begun.disconnect(_set_up_spatial_context)
func _on_perform_discovery(p_spatial_context):
    # We get this signal for all spatial contexts, so exit if this is not for us.
    if p_spatial_context != spatial_context:
        return
    # If we currently have an ongoing discovery result, cancel it.
    if discovery_result:
        discovery_result.cancel_discovery()
    # Perform our discovery.
    discovery_result = OpenXRSpatialEntityExtension.discover_spatial_entities(spatial_context, \
            plane_capability.get_enabled_components())
    # Wait for async completion.
    await discovery_result.completed
    var snapshot : RID = discovery_result.get_spatial_snapshot()
    if snapshot:
        # Process our snapshot result.
        _process_snapshot(snapshot)
        # And clean up our snapshot.
        OpenXRSpatialEntityExtension.free_spatial_snapshot(snapshot)
func _process_snapshot(p_snapshot):
    var result_data : Array
    # Make a copy of the entities we've currently found.
    var org_entities : PackedInt64Array
    for entity_id in entities:
        org_entities.push_back(entity_id)
    # Always include our query result data.
    var query_result_data : OpenXRSpatialQueryResultData = OpenXRSpatialQueryResultData.new()
    result_data.push_back(query_result_data)
    # Add our bounded 2D component data.
    var bounded2d_list : OpenXRSpatialComponentBounded2DList = OpenXRSpatialComponentBounded2DList.new()
    result_data.push_back(bounded2d_list)
    # And our plane alignment component data.
    var alignment_list : OpenXRSpatialComponentPlaneAlignmentList = OpenXRSpatialComponentPlaneAlignmentList.new()
    result_data.push_back(alignment_list)
    # We need either a Mesh2D or a Polygon2D, we don't need both.
    var mesh2d_list : OpenXRSpatialComponentMesh2DList
    var polygon2d_list : OpenXRSpatialComponentPolygon2DList
    if plane_capability.get_supports_mesh_2d():
        mesh2d_list = OpenXRSpatialComponentMesh2DList.new()
        result_data.push_back(mesh2d_list)
    elif plane_capability.get_supports_polygons():
        polygon2d_list = OpenXRSpatialComponentPolygon2DList.new()
        result_data.push_back(polygon2d_list)
    # And add our semantic labels if supported.
    var label_list : OpenXRSpatialComponentPlaneSemanticLabelList
    if plane_capability.get_supports_labels():
        label_list = OpenXRSpatialComponentPlaneSemanticLabelList.new()
        result_data.push_back(label_list)
    if OpenXRSpatialEntityExtension.query_snapshot(p_snapshot, result_data):
        for i in query_result_data.get_entity_id_size():
            var entity_id = query_result_data.get_entity_id(i)
            var entity_state = query_result_data.get_entity_state(i)
            # Remove the entity from our original list.
            if org_entities.has(entity_id):
                org_entities.erase(entity_id)
            if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_STOPPED:
                # We're not doing update snapshots so we shouldn't get this,
                # but just to future proof:
                if entities.has(entity_id):
                    var entity_tracker : OpenXRPlaneTracker = entities[entity_id]
                    entity_tracker.spatial_tracking_state = entity_state
                    XRServer.remove_tracker(entity_tracker)
                    entities.erase(entity_id)
            else:
                var entity_tracker : OpenXRPlaneTracker
                var register_with_xr_server : bool = false
                if entities.has(entity_id):
                    entity_tracker = entities[entity_id]
                else:
                    entity_tracker = OpenXRPlaneTracker.new()
                    entity_tracker.entity = OpenXRSpatialEntityExtension.make_spatial_entity(spatial_context, entity_id)
                    entities[entity_id] = entity_tracker
                    register_with_xr_server = true
                # Copy the state.
                entity_tracker.spatial_tracking_state = entity_state
                # If we're tracking, we should query the rest of our components.
                if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_TRACKING:
                    var center_pose : Transform3D = bounded2d_list.get_center_pose(i)
                    entity_tracker.set_pose("default", center_pose, Vector3(), Vector3(), XRPose.XR_TRACKING_CONFIDENCE_HIGH)
                    entity_tracker.bounds_size = bounded2d_list.get_size(i)
                    entity_tracker.plane_alignment = alignment_list.get_plane_alignment(i)
                    if mesh2d_list:
                        entity_tracker.set_mesh_data( \
                                mesh2d_list.get_transform(i), \
                                mesh2d_list.get_vertices(p_snapshot, i), \
                                mesh2d_list.get_indices(p_snapshot, i))
                    elif polygon2d_list:
                        # The logic in our tracker will convert the polygon to a mesh.
                        entity_tracker.set_mesh_data( \
                                polygon2d_list.get_transform(i), \
                                polygon2d_list.get_vertices(p_snapshot, i))
                    else:
                        entity_tracker.clear_mesh_data()
                    if label_list:
                        entity_tracker.plane_label = label_list.get_plane_semantic_label(i)
                else:
                    entity_tracker.invalidate_pose("default")
                # We don't register our tracker until after we've set our initial data.
                if register_with_xr_server:
                    XRServer.add_tracker(entity_tracker)
    # Any entities we've got left over, we can remove.
    for entity_id in org_entities:
        var entity_tracker : OpenXRPlaneTracker = entities[entity_id]
        entity_tracker.spatial_tracking_state = OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_STOPPED
        XRServer.remove_tracker(entity_tracker)
        entities.erase(entity_id)
```

### Marker tracking capability

Marker tracking is handled by the
OpenXRSpatialMarkerTrackingCapability
singleton class.

Marker tracking works similarly to plane tracking, however we're now tracking specific entities in
the real world based on some code printed on an object like a piece of paper.

There are various different marker tracking options. OpenXR supports 4 out of the box, the following
table provides more information and the function name with which to check if your headset supports
a given option:

Option | Check for support | Configuration object
April tag | april_tag_is_supported | OpenXRSpatialCapabilityConfigurationAprilTag
Aruco | aruco_is_supported | OpenXRSpatialCapabilityConfigurationAruco
QR code | qrcode_is_supported | OpenXRSpatialCapabilityConfigurationQrCode
Micro QR code | micro_qrcode_is_supported | OpenXRSpatialCapabilityConfigurationMicroQrCode

Each option has its own configuration object that you can use when creating a spatial entity.

QR codes allow you to encode a string which is decoded by the XR runtime and accessible when a marker is found.
With April tags and Aruco markers, binary data is encoded which you again can access when a marker is found,
however you need to configure the detection with the correct decoding format.

As an example we'll create a spatial context that will find QR codes and Aruco markers.

```gdscript
extends Node
var qrcode_config : OpenXRSpatialCapabilityConfigurationQrCode
var aruco_config : OpenXRSpatialCapabilityConfigurationAruco
var spatial_context: RID
func _set_up_spatial_context():
    # Already set up?
    if spatial_context:
        return
    var configurations : Array
    # Add our QR code configuration.
    if not OpenXRSpatialMarkerTrackingCapability.qrcode_is_supported():
        qrcode_config = OpenXRSpatialCapabilityConfigurationQrCode.new()
        configurations.push_back(qrcode_config)
    # Add our Aruco marker configuration.
    if not OpenXRSpatialMarkerTrackingCapability.aruco_is_supported():
        aruco_config = OpenXRSpatialCapabilityConfigurationAruco.new()
        aruco_config.aruco_dict = OpenXRSpatialCapabilityConfigurationAruco.ARUCO_DICT_7X7_1000
        configurations.push_back(aruco_config)
    # Nothing supported?
    if configurations.is_empty():
        return
    var future_result : OpenXRFutureResult = OpenXRSpatialEntityExtension.create_spatial_context(configurations)
    # Wait for async completion.
    await future_result.completed
    # Obtain our result.
    spatial_context = future_result.get_spatial_context()
    if spatial_context:
        # Connect to our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.connect(_on_perform_discovery)
        # Perform our initial discovery.
        _on_perform_discovery(spatial_context)
func _enter_tree():
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        # Just in case our session hasn't started yet,
        # call our spatial context creation on start.
        openxr_interface.session_begun.connect(_set_up_spatial_context)
        # And in case it is already up and running, call it already,
        # it will exit if we've called it too early.
        _set_up_spatial_context()
func _exit_tree():
    if spatial_context:
        # Disconnect from our discovery signal.
        OpenXRSpatialEntityExtension.spatial_discovery_recommended.disconnect(_on_perform_discovery)
        # Free our spatial context, this will clean it up.
        OpenXRSpatialEntityExtension.free_spatial_context(spatial_context)
        spatial_context = RID()
    var openxr_interface : OpenXRInterface = XRServer.find_interface("OpenXR")
    if openxr_interface and openxr_interface.is_initialized():
        openxr_interface.session_begun.disconnect(_set_up_spatial_context)
```

Every marker regardless of typer will consist of two components:

Component | Data class | Description
COMPONENT_TYPE_MARKER | OpenXRSpatialComponentMarkerList | Provides us with the type, ID (Aruco and April Tag), and/or data (QR Code) for each marker.
COMPONENT_TYPE_BOUNDED_2D | OpenXRSpatialComponentBounded2DList | Provides us with the center pose and bounding rectangle for each plane.

We add our discovery implementation:

```gdscript
...
var discovery_result : OpenXRFutureResult
var entities : Dictionary[int, OpenXRMarkerTracker]
func _on_perform_discovery(p_spatial_context):
    # We get this signal for all spatial contexts, so exit if this is not for us.
    if p_spatial_context != spatial_context:
        return
    # If we currently have an ongoing discovery result, cancel it.
    if discovery_result:
        discovery_result.cancel_discovery()
    # Perform our discovery.
    discovery_result = OpenXRSpatialEntityExtension.discover_spatial_entities(spatial_context, [\
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_MARKER, \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_BOUNDED_2D \
        ])
    # Wait for async completion.
    await discovery_result.completed
    var snapshot : RID = discovery_result.get_spatial_snapshot()
    if snapshot:
        # Process our snapshot result.
        _process_snapshot(snapshot, true)
        # And clean up our snapshot.
        OpenXRSpatialEntityExtension.free_spatial_snapshot(snapshot)
func _process_snapshot(p_snapshot, bool p_is_discovery):
    var result_data : Array
    # Make a copy of the entities we've currently found.
    var org_entities : PackedInt64Array
    if p_is_discovery:
        # Only on discovery will we check if we have untracked entities to clean up.
        for entity_id in entities:
            org_entities.push_back(entity_id)
    # Always include our query result data.
    var query_result_data : OpenXRSpatialQueryResultData = OpenXRSpatialQueryResultData.new()
    result_data.push_back(query_result_data)
    # And our marker component data.
    var marker_list : OpenXRSpatialComponentMarkerList
    if p_is_discovery:
        # Only on discovery do we check our marker data
        marker_list = OpenXRSpatialComponentMarkerList.new()
        result_data.push_back(marker_list)
    # Add our bounded 2D component data.
    var bounded2d_list : OpenXRSpatialComponentBounded2DList = OpenXRSpatialComponentBounded2DList.new()
    result_data.push_back(bounded2d_list)
    if OpenXRSpatialEntityExtension.query_snapshot(p_snapshot, result_data):
        for i in query_result_data.get_entity_id_size():
            var entity_id = query_result_data.get_entity_id(i)
            var entity_state = query_result_data.get_entity_state(i)
            # Remove the entity from our original list.
            if org_entities.has(entity_id):
                org_entities.erase(entity_id)
            if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_STOPPED:
                # We should only get this when doing an update,
                # and we'll remove our marker in that case.
                if entities.has(entity_id):
                    var entity_tracker : OpenXRMarkerTracker = entities[entity_id]
                    entity_tracker.spatial_tracking_state = entity_state
                    XRServer.remove_tracker(entity_tracker)
                    entities.erase(entity_id)
            else:
                var entity_tracker : OpenXRMarkerTracker
                var register_with_xr_server : bool = false
                if entities.has(entity_id):
                    entity_tracker = entities[entity_id]
                else:
                    entity_tracker = OpenXRMarkerTracker.new()
                    entity_tracker.entity = OpenXRSpatialEntityExtension.make_spatial_entity(spatial_context, entity_id)
                    entities[entity_id] = entity_tracker
                    register_with_xr_server = true
                # Copy the state.
                entity_tracker.spatial_tracking_state = entity_state
                # If we're tracking, we should query the rest of our components.
                if entity_state == OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_TRACKING:
                    var center_pose : Transform3D = bounded2d_list.get_center_pose(i)
                    entity_tracker.set_pose("default", center_pose, Vector3(), Vector3(), XRPose.XR_TRACKING_CONFIDENCE_HIGH)
                    entity_tracker.bounds_size = bounded2d_list.get_size(i)
                    if p_is_discovery:
                        entity_tracker.marker_type = marker_list.get_marker_type(i)
                        entity_tracker.marker_id = marker_list.get_marker_id(i)
                        entity_tracker.marker_data = marker_list.get_marker_data(p_snapshot, i)
                else:
                    entity_tracker.invalidate_pose("default")
                # We don't register our tracker until after we've set our initial data.
                if register_with_xr_server:
                    XRServer.add_tracker(entity_tracker)
    if p_is_discovery:
        # Any entities we've got left over, we can remove.
        for entity_id in org_entities:
            var entity_tracker : OpenXRMarkerTracker = entities[entity_id]
            entity_tracker.spatial_tracking_state = OpenXRSpatialEntityTracker.ENTITY_TRACKING_STATE_STOPPED
            XRServer.remove_tracker(entity_tracker)
            entities.erase(entity_id)
```

And we add our update functionality:

```gdscript
...
func _process(_delta):
    if not spatial_context:
        return
    if entities.is_empty():
        return
    var entity_rids: Array[RID]
    for entity_id in entities:
        entity_rids.push_back(entities[entity_id].entity)
    # We just want our anchor component here.
    var snapshot : RID = OpenXRSpatialEntityExtension.update_spatial_entities(spatial_context, entity_rids, [ \
            OpenXRSpatialEntityExtension.COMPONENT_TYPE_BOUNDED_2D, \
        ])
    if snapshot:
        # Process our snapshot.
        _process_snapshot(snapshot, false)
        # And clean up our snapshot.
        OpenXRSpatialEntityExtension.free_spatial_snapshot(snapshot)
```
# Introducing XR tools

Out of the box Godot gives you all the basic support to setup an XR project.
XR specific game mechanics however need to be implemented on top of this foundation.
While Godot makes this relatively easy this can still be a daunting task.

For this reason Godot has developed a toolkit called Godot XR Tools [https://github.com/GodotVR/godot-xr-tools]
that implements many of the basic mechanics found in XR games, from locomotion to object interaction to UI interaction.

This toolkit is designed to work with both OpenXR and WebXR runtimes.
We'll be using this as a base for our documentation here.
It helps developers hit the ground running but for more specific use cases building your own logic is just as valid.
In that case XR tools can help in providing inspiration.

## Installing XR Tools

Continuing on from our project we started in Setting up XR we want to add in the Godot XR Tools library.
This can be downloaded from the Godot XR Tools releases page [https://github.com/GodotVR/godot-xr-tools/releases].
Find the latest release for Godot 4, and under Assets, download the
godot-xr-tools.zip file. You can also find it in the asset library with the
title "Godot XR Tools for Godot 4".

If you're using the zip file, once it's downloaded unzip it.
You will notice the files are held within a godot-xr-tools subfolder.
Inside of this folder you will find an addons folder.
It is this folder that you want to copy in its entirety to your Godot project folder. Your project should now look something like this:

![../../_images/godot_xr_tools_root_folder.png](../../_images/godot_xr_tools_root_folder.png)

Now open up your project in Godot, if you haven't already, and give it a minute or
so to import all the resources of the plugin. If it asks for a path to Blender to
be set you can just click the option to disable blender import and restart the
editor.

After the import finishes you may notice that several "failed to load script"
messages popped up, that's normal, the plugin just needs to be enabled in the
project settings.

Next open the Project menu and select Project Settings...
Now go to the Plugins tab and enable the plugin.

![../../_images/godot_xr_tools_enable.png](../../_images/godot_xr_tools_enable.png)

After doing that you need to close and re-open your project so everything is
properly enabled.

## Basic hands

Just to get a feel of things we're going to add a few standard components that dress up our scene starting with hands for our player.

OpenXR supports full hand tracking however there currently are significant differences in capabilities between the different XR Runtimes.

As a reliable alternative Godot XR Tools comes with a number of rigged hand scenes that react on trigger and grip inputs of your controller.
These hands come in low and high poly versions, come in a few configurations, a number of animation files to control finger positions and a number of different textures.

In your scene tree select your left hand XRController3D node.
Now click on the instantiate Child Scene button to add a child scene. Click the
addons toggle so the addons folder can be searched. Then search for left_hand_low.tscn,
and select it.

As you can see from the path of this scene, low poly models are in the lowpoly subfolder while high poly models are in the highpoly subfolder.
You will want to use the low poly versions if you plan to release your game on mobile devices.

The default hand we chose is just a hand. The other options are:

> tac_glove - the hand is wearing a glove with fingers exposed
> full_glove - the hand is wearing a glove that covers the entire hand

Finally each hand comes in a physics version.
This exposes all the bones.
We'll look at how that can be used in another tutorial.

We repeat the same for the right hand.

![../../_images/xr_tools_basic_hands.png](../../_images/xr_tools_basic_hands.png)

## More information

We'll continue with adding features to our tutorial project using Godot XR tools in the next couple of pages.
More detailed information about the toolkit can be found on the toolkits help pages [https://godotvr.github.io/godot-xr-tools/].
# Basic XR Locomotion

For basic locomotion we're going to continue using our Godot XR Tools library. The library contains both basic movement features as more advanced features.

## Adding our player body

The first step we need to do is to add a helper node to our XROrigin3D node.
Because XR supports roomscale tracking you can't simply add your XR setup to a CharacterBody3D node and expect things to work.
You will run into trouble when the user moves around their physical space and is no longer standing in the center of their room.
Godot XR Tools embeds the needed logic into a helper node called PlayerBody.

Select your XROrigin3D node and click on the Instantiate Child Scene button to add a child scene.
Select addons/godot-xr-tools/player/player_body.tscn and add this node.

## Adding a floor

This node governs the in game movement of your character and will immediately react to gravity.
So to prevent our player from infinitely falling down we'll quickly add a floor to our scene.

We start by adding a StaticBody3D node to our root node and we rename this to Floor.
We add a MeshInstance3D node as a child node for our Floor.
Then create a new PlaneMesh as its mesh.
For now we set the size of the mesh to 100 x 100 meters.
Next we add a CollisionShape3D node as a child node for our Floor.
Then create a BoxShape as our shape.
We set the size of this box shape to 100 x 1 x 100 meters.
We also need to move our collision shape down by 0.5 meters so the top of our box is flush with the floor.

To make it easier to see that we're actually moving around our world, a white floor
isn't going to do it. Create a texture using Wahooneys excellent free texture generator [https://wahooney.itch.io/texture-grid-generator].
Once you've created the texture add it to your project. Then create a new material
for the MeshInstance3D node, add your texture as the albedo, and enable
Triplaner under UV1 in the material properties.

![../../_images/godot_xr_tools_floor.png](../../_images/godot_xr_tools_floor.png)

## Direct movement

We're going to start adding some basic direct movement to our setup.
This allows the user to move through the virtual world using joystick input.

Note

It is important to note that moving through the virtual world while the player is standing still in the real world, can be nausea inducing especially for players who are new to VR.
The default settings on our movement functions are fairly conservative.
We advise you to stick to these defaults but offer features in game to enable less comfortable settings for more experienced users who are used to playing VR games.

We want to enable this on the right hand controller.
We do this by adding a subscene to the right hand XRController3D node.
Select addons/godot-xr-tools/functions/movement_direct.tscn as the scene to add.

This function adds forward and backwards movement to the player by using the joystick on the right hand controller.
It has an option to also add left/right strafe but by default this is disabled.

Instead, we are going to add the ability for the player to also turn with this joystick.
We will add another subscene to our controller node, select addons/godot-xr-tools/functions/movement_turn.tscn for this.

The turn system by default uses a snap turn approach.
This means that turning happens in steps.
This may seem jarring however it is a tried and tested method of combating motion sickness.
You can easily switch to a mode that offers smooth turning by changing the mode property on the turn node.

If you run your game at this point in time you will find that you can move through the world freely using the right hand joystick.

## Teleport

An alternative to direct movement that some users find more pleasant is the ability to teleport to another location within your game world.
Godot XR Tools supports this through the teleport function and we will be adding this to our left hand controller.

Add a new child scene to your left hand XRController3D node by selecting the addons/godot-xr-tools/functions/function_teleport.tscn scene.

With this scene added the player will be able to teleport around the world by pressing the trigger on the left hand controller, pointing where they want to go, and then releasing the trigger.
The player can also adjust the orientation by using the left hand controller's joystick.

If you've followed all instructions correctly your scene should now look something like this:

![../../_images/godot_xr_tools_basic_movement.png](../../_images/godot_xr_tools_basic_movement.png)

## More advanced movement features

Godot XR Tools adds many more movement features such as gliding, a grapple hook implementation, a jetpack, climbing mechanics, etc.

Most work similarly to the basic movement features we've handled so far, simply add the relevant subscene from the plugin to the controller that implements it.

We'll look at some of these in more detail later on in this tutorial where additional setup is required (such as climbing) but for others please look at Godot XR Tools own help pages for details.
# Engine architecture

This section introduces the global organization of Godot Engine's
source code, and give useful tips for extending and fixing the engine on the C++ side.

- Godot's architecture overview
- Common engine methods and macros
- Core types
- Variant class
- Object class
- Inheritance class tree
- Internal rendering architecture
- 2D coordinate systems and 2D transforms
- Unit testing
