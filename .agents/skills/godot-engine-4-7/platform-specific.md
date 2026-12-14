# Platform-Specific Development

## Linux: Wayland/X11

### Overview

Linux has two display server options: X11 (older, being phased out) and Wayland (modern replacement with more robust security model). Applications running on X11 can still work on Wayland through Xwayland compatibility layer. Godot's Wayland support is still a work in progress; X11 remains the default setting for projects.

### When to Use Wayland

Use Wayland if you are an engine developer improving support, or if Xwayland is causing visual glitches. Otherwise stick with X11 for now. X11 applications can run on Wayland, but the reverse is not true.

Distributions using Wayland by default (as of June 2026): SteamOS, Bazzite, CachyOS, Fedora, Fedora Silverblue, Ubuntu, OpenSUSE. Some users may have manually changed to X11.

### Changing the Display Server Setting

Via Project Settings:
- Click Project > Project Settings > Display Server
- Change `driver.linuxbsd` option to `wayland`

Via command line:
```
--display-server <server>
```

**Fallback behavior:** If configured for Wayland, automatically falls back to X11 if Wayland is unavailable. If configured for X11, falls back to Wayland if X11 is unavailable (i.e., Xwayland not present).

### Disabling libdecor Loading

libdecor loading on Wayland has quirks. To disable it, set the `GODOT_WAYLAND_DISABLE_LIBDECOR` environment variable:

```gdscript
OS.set_environment("GODOT_WAYLAND_DISABLE_LIBDECOR", "1")
```

### High Dynamic Range (HDR) Support

Godot supports HDR output on Linux since 4.7. Due to display server limitations, HDR output is only supported on Wayland, not on X11 (even through Xwayland). You must set the display server to Wayland for HDR output.

**Note:** GNOME versions prior to 50 have a bug preventing HDR output on Wayland. Upgrade to version 50 or later.

---

## Android: Godot Android Library

### Architecture

The Godot Engine for Android is designed as an Android library (AAR archive file). Key capabilities:
- Integration with Gradle build system within Godot Editor
- Portability and embeddability (enables Godot Editor port to Android/mobile XR, integration into existing codebases)

The library is hosted on MavenCentral: https://central.sonatype.com/artifact/org.godotengine/godot
Documentation: https://javadoc.io/doc/org.godotengine/godot/latest/index.html

### Embedding Godot in Existing Android Projects

**Warnings:**
- Only a single instance of the Godot Engine is supported per process. Use `android:process` attribute to configure the process.
- Automatic resizing / orientation configuration events are not supported and may crash. Disable by locking orientation via `android:screenOrientation` or declaring config changes via `android:configChanges`.

#### Step 1: Create the Android App

1. Set up an Android application project (new or existing)
2. Add Maven dependency for the Godot Android library:

```gradle
implementation("org.godotengine:godot:<version>")
```

3. Include aaptOptions configuration for hidden directories:

```gradle
android {
  defaultConfig {
      aaptOptions {
          ignoreAssetsPattern "!.svn:!.git:!.gitignore:!.ds_store:!*.scc:_*:!CVS:!thumbs.db:!picasa.ini:!*~"
      }
    ...
  }
}
```

Alternatively, deselect `Application > Config > Use Hidden Project Data Directory` in Project Settings.

4. Create/update the hosting Activity implementing the `GodotHost` interface:

```kotlin
private var godotFragment: GodotFragment? = null

override fun onCreate(savedInstanceState: Bundle?) {
    super.onCreate(savedInstanceState)
    setContentView(R.layout.activity_main)

    val currentGodotFragment = supportFragmentManager.findFragmentById(R.id.godot_fragment_container)
    if (currentGodotFragment is GodotFragment) {
        godotFragment = currentGodotFragment
    } else {
        godotFragment = GodotFragment()
        supportFragmentManager.beginTransaction()
            .replace(R.id.godot_fragment_container, godotFragment!!)
            .commitNowAllowingStateLoss()
    }
    ...
}
```

**Available hosting components:**
- `GodotFragment` - Fragment component for hosting Godot Engine
- `GodotActivity` - Activity component that can be extended
- `Godot` class - Direct instance creation for manual hosting

5. Use `GodotHost#getHostPlugins(...)` to create runtime `GodotPlugin` instances for sending signals to GDScript logic.

6. Configure `AndroidManifest.xml`:

```xml
<activity
    android:screenOrientation="..."
    android:configChanges="...">
    ...
</activity>
```

#### Step 2: Create the Godot Project

Godot project files are exported to the Android app's `assets` directory. Create the Godot project directly in the `assets` directory, or export as PCK/ZIP with `--main-pack` argument:

```java
@Override
public List<String> getCommandLine() {
    List<String> results = new ArrayList<>();
    results.addAll(super.getCommandLine());
    results.add("--main-pack");
    results.add("res://foo.pck");
    return results;
}
```

**Configuration requirements:**
- Orientation must match the Android app's manifest setting
- `textures/vram_compression/import_etc2_astc` must be `true` for Android

#### GDScript Integration Example

```gdscript
extends Node3D

var current_gltf_node: Node3D = null

func _ready():
  _load_gltf("res://gltfs/food_kit/turkey.glb")
  var appPlugin = Engine.get_singleton("AppPlugin")
  if appPlugin:
    print("App plugin is available")
    appPlugin.connect("show_gltf", _load_gltf)
  else:
    print("App plugin is not available")

func _load_gltf(gltf_path: String):
  if current_gltf_node != null:
    remove_child(current_gltf_node)
  current_gltf_node = load(gltf_path).instantiate()
  add_child(current_gltf_node)
```

#### Step 3: Build and Run

Build and run the Android app. The host Activity initializes the embedded Godot Engine on startup. Use Android logcat for debugging errors or crashes.

---

## Android: Godot Android Plugins

### Plugin Architecture (v2)

Starting in Godot 4.2, v1 Android plugins are deprecated in favor of v2 architecture. A v2 plugin is an Android library with:
- Dependency on the Godot Android library
- Custom Android library manifest
- Init class extending `GodotPlugin`

**Capabilities:**
- Android platform APIs
- Android libraries
- Kotlin and Java libraries
- Native libraries (via JNI)
- GDExtension libraries

The `GodotPlugin` class provides APIs to access the running Godot instance and hook into its lifecycle. It is loaded at runtime by the Godot engine.

### v2 Packaging Format

v2 plugins use the `EditorExportPlugin` packaging format instead of the deprecated `.gdap` configuration files.

### Building a v2 Android Plugin

**GitHub template:** https://github.com/m4gr3d/Godot-Android-Plugin-Template

1. Create an Android library module
2. Add Godot Android library dependency:

```gradle
dependencies {
    implementation("org.godotengine:godot:4.2.0.stable")
}
```

3. Create init class extending `GodotPlugin`:
   - Methods callable from GDScript must be annotated with `@UsedByGodot`
   - Method names in GDScript must match exactly (no snake_case to camelCase coercion)
   - Override `GodotPlugin::getPluginSignals()` for signals
   - Use `GodotPlugin::emitSignal(...)` to emit signals

**Accessing from GDScript:**
```gdscript
if Engine.has_singleton("MyPlugin"):
    var singleton = Engine.get_singleton("MyPlugin")
    print(singleton.myPluginFunction("World"))
```

4. Update the plugin `AndroidManifest.xml` with meta-data:
   - `PluginName` = name of the plugin
   - `plugin.init.ClassFullName` = full component name (e.g., `org.godotengine.plugin.android.template.GodotAndroidPlugin`)

5. Create `EditorExportPlugin` configuration

### Export Plugin Tool Script

```gdscript
@tool
extends EditorPlugin

var export_plugin : AndroidExportPlugin

func _enter_tree():
    export_plugin = AndroidExportPlugin.new()
    add_export_plugin(export_plugin)

func _exit_tree():
    remove_export_plugin(export_plugin)
    export_plugin = null

class AndroidExportPlugin extends EditorExportPlugin:
    var _plugin_name = "<PluginName>"

    func _supports_platform(platform):
        if platform is EditorExportPlatformAndroid:
            return true
        return false

    func _get_android_libraries(platform, debug):
        if debug:
            return PackedStringArray(["<path_to_debug_aar>"])
        else:
            return PackedStringArray(["<path_to_release_aar>"])

    func _get_name():
        return _plugin_name
```

**Key EditorExportPlugin APIs:**
- `_supports_platform` - returns `true` for `EditorExportPlatformAndroid`
- `_get_android_libraries` - retrieve local paths of AAR files
- `_get_android_dependencies` - retrieve Maven dependencies (e.g., `org.godot.example:my-plugin:0.0.0`)
- `_get_android_dependencies_maven_repos` - retrieve Maven repo URLs
- `_get_android_manifest_activity_element_contents` - update `<activity>` element
- `_get_android_manifest_application_element_contents` - update `<application>` element
- `_get_android_manifest_element_contents` - update `<manifest>` element

### plugin.cfg Format

```ini
[plugin]
name="<plugin_name>"
description="<plugin_description>"
author="<plugin_author>"
version="<plugin_version>"
script="<path_to_export_plugin_script>"
```

### Folder Structure

Standard plugin:
```
export_scripts_template/
|
+--export_plugin.gd         # export plugin tool script
|
+--plugin.cfg               # plugin INI file
```

GDExtension plugin:
```
export_scripts_template/
|
+--export_plugin.gd         # export plugin tool script
|
+--plugin.cfg               # plugin INI file
|
+--plugin.gdextension       # GDExtension config file
```

### GDExtension Plugin Config

```ini
[configuration]
entry_symbol = "plugin_library_init"
compatibility_minimum = "4.2"
android_aar_plugin = true

[libraries]
android.debug.arm64 = "res://addons/GDExtensionAndroidPluginTemplate/bin/debug/arm64-v8a/libGDExtensionAndroidPluginTemplate.so"
android.release.arm64 = "res://addons/GDExtensionAndroidPluginTemplate/bin/release/arm64-v8a/libGDExtensionAndroidPluginTemplate.so"
...
```

The `android_aar_plugin = true` field indicates native shared libraries are exported by the Android plugin AAR binaries.

For GDExtension plugins, override `GodotPlugin::getPluginGDExtensionLibrariesPaths()` to return paths to bundled `.gdextension` config files (relative to Android library's assets directory).

### Using a v2 Android Plugin

**Requirements:** Godot 4.2+, Gradle build process enabled.

1. Copy `addons/<plugin_name>/` to target Godot project
2. Open project in Godot Editor (auto-detects plugin)
3. Navigate to Project -> Project Settings... -> Plugins, enable plugin
4. Install Android build template: Project -> Install Android Build Template...
5. Navigate to Project -> Export..., create Android export preset
6. Set Gradle Build > Use Gradle Build to `true`
7. Update scripts:

```gdscript
if Engine.has_singleton("MyPlugin"):
    var singleton = Engine.get_singleton("MyPlugin")
    print(singleton.myPluginFunction("World"))
```

### Migrating v1 to v2

1. Update manifest: change `org.godotengine.plugin.v1` prefix to `org.godotengine.plugin.v2`
2. Update Godot Android library dependency to latest stable or MavenCentral
3. Resolve compile errors: `GodotPlugin::getGodot()` no longer has `android.content.Context`; use `GodotPlugin::getActivity()` instead
4. Delete `.gdap` files, set up EditorExportPlugin configuration

### GDScript Wrapper Pattern

```gdscript
class_name PluginInterface extends Object
## Interface used to access the functionality provided by this plugin.

var _plugin_name = "GDExtensionAndroidPluginTemplate"
var _plugin_singleton

func _init():
    if Engine.has_singleton(_plugin_name):
        _plugin_singleton = Engine.get_singleton(_plugin_name)
    else:
        printerr("Initialization error: unable to access the java logic")

func helloWorld():
    if _plugin_singleton:
        _plugin_singleton.helloWorld()
    else:
        printerr("Initialization error")
```

### Supported Data Types

All data types are supported. Common types are mapped to Godot equivalents (e.g., `String[]` to `PackedStringArray()`). For other types, use `JavaClassWrapper`.

### Reference Implementations

- Godot Android Plugins Samples: https://github.com/m4gr3d/Godot-Android-Samples/tree/master/plugins
- Godot Android Plugin Template: https://github.com/m4gr3d/Godot-Android-Plugin-Template
- GDExtension Android Plugin Template: https://github.com/m4gr3d/GDExtension-Android-Plugin-Template
- Godot OpenXR Loaders: https://github.com/GodotVR/godot_openxr_loaders

---

## Android: In-App Purchases

Godot offers GodotGooglePlayBilling Android plugin (compatible with Godot 4.2+) using the Google Play Billing library.

**Setup:** Enable Android Gradle Builds, follow installation instructions at https://github.com/godotengine/godot-google-play-billing

### Initialize the Plugin

```gdscript
var billing_client: BillingClient

func _ready():
    billing_client = BillingClient.new()
    billing_client.connected.connect(_on_connected)                                    # No params
    billing_client.disconnected.connect(_on_disconnected)                              # No params
    billing_client.connect_error.connect(_on_connect_error)                            # response_code: int, debug_message: String
    billing_client.query_product_details_response.connect(_on_query_product_details_response) # response: Dictionary
    billing_client.query_purchases_response.connect(_on_query_purchases_response)      # response: Dictionary
    billing_client.on_purchase_updated.connect(_on_purchase_updated)                   # response: Dictionary
    billing_client.consume_purchase_response.connect(_on_consume_purchase_response)     # response: Dictionary
    billing_client.acknowledge_purchase_response.connect(_on_acknowledge_purchase_response) # response: Dictionary
    billing_client.start_connection()
```

### ConnectionState Enum

```gdscript
# Access as: BillingClient.ConnectionState.CONNECTED
enum ConnectionState {
    DISCONNECTED, # Not yet connected or already closed
    CONNECTING,   # Currently connecting
    CONNECTED,    # Currently connected
    CLOSED,       # Already closed, shouldn't be used again
}
```

Use `is_ready()` to check if the plugin is ready. Use `get_connection_state()` for current connection state.

### Query Available Items

```gdscript
func _on_connected():
    billing_client.query_product_details(["my_iap_item"], BillingClient.ProductType.INAPP)
    # Use BillingClient.ProductType.SUBS for subscriptions

func _on_query_product_details_response(query_result: Dictionary):
    if query_result.response_code == BillingClient.BillingResponseCode.OK:
        for available_product in query_result.product_details:
            print(available_product)
    else:
        print("response_code: ", query_result.response_code, "debug_message: ", query_result.debug_message)
```

**Product types:** `BillingClient.ProductType.INAPP` (in-app purchases), `BillingClient.ProductType.SUBS` (subscriptions).

You must successfully complete a product details query before calling `purchase()`, `purchase_subscription()`, or `update_subscription()`.

### Query User Purchases

```gdscript
func _query_purchases():
    billing_client.query_purchases(BillingClient.ProductType.INAPP)

func _on_query_purchases_response(query_result: Dictionary):
    if query_result.response_code == BillingClient.BillingResponseCode.OK:
        for purchase in query_result.purchases:
            _process_purchase(purchase)
    else:
        print("response_code: ", query_result.response_code, "debug_message: ", query_result.debug_message)
```

Only active subscriptions and non-consumed one-time purchases are included.

### Purchase an Item

```gdscript
# In-app products:
var result = billing_client.purchase("my_iap_item")
# Subscriptions:
var result = billing_client.purchase_subscription("product_id", "base_plan_id")  # optional: offer_id
```

Both accept an optional boolean for personalized pricing.

Purchase result via `on_purchases_updated` signal:

```gdscript
func _on_purchases_updated(result: Dictionary):
    if result.response_code == BillingClient.BillingResponseCode.OK:
        for purchase in result.purchases:
            _process_purchase(purchase)
```

### Purchase Dictionary Fields

```gdscript
order_id: String
purchase_token: String
package_name: String
purchase_state: int
purchase_time: int          # milliseconds since epoch (Jan 1, 1970)
original_json: String
is_acknowledged: bool
is_auto_renewing: bool
quantity: int
signature: String
product_ids: PackedStringArray
```

### PurchaseState Enum

```gdscript
# Access as: BillingClient.PurchaseState.PURCHASED
enum PurchaseState {
    UNSPECIFIED,
    PURCHASED,
    PENDING,
}
```

If PENDING, do not award purchase contents until it reaches PURCHASED state.

### Consumable Items

```gdscript
func _process_purchase(purchase):
    if "my_consumable_iap_item" in purchase.product_ids and purchase.purchase_state == BillingClient.PurchaseState.PURCHASED:
        billing_client.consume_purchase(purchase.purchase_token)

func _on_consume_purchase_response(result: Dictionary):
    if result.response_code == BillingClient.BillingResponseCode.OK:
        _handle_purchase_token(result.token, true)
```

`consume_purchase()` automatically acknowledges the purchase. Consuming allows the user to repurchase.

### Acknowledging Purchases (One-Time)

```gdscript
func _process_purchase(purchase):
    if "my_one_time_iap_item" in purchase.product_ids and \
            purchase.purchase_state == BillingClient.PurchaseState.PURCHASED and \
            not purchase.is_acknowledged:
        billing_client.acknowledge_purchase(purchase.purchase_token)

func _on_acknowledge_purchase_response(result: Dictionary):
    if result.response_code == BillingClient.BillingResponseCode.OK:
        _handle_purchase_token(result.token, true)
```

**Important:** Unacknowledged purchases are automatically refunded after three days.

### Subscriptions

- Use `BillingClient.ProductType.SUBS` for product details and purchase queries
- Check `is_auto_renewing` to see if user cancelled auto-renewal
- Acknowledge new subscription purchases (not automatic renewals)
- Use `update_subscription()` for upgrades/downgrades

#### update_subscription() Parameters

1. `old_purchase_token` - Token of currently active subscription
2. `replacement_mode` - The replacement mode
3. `product_id` - Product ID of new subscription
4. `base_plan_id` - Base plan ID of target subscription
5. `offer_id` - Offer ID under base plan (optional)
6. `is_offer_personalized` - Personalized pricing flag (optional)

### ReplacementMode Enum

```gdscript
# Access as: BillingClient.ReplacementMode.WITH_TIME_PRORATION
enum ReplacementMode {
    UNKNOWN_REPLACEMENT_MODE = 0,
    WITH_TIME_PRORATION = 1,      # Default. Remaining time prorated and credited.
    CHARGE_PRORATED_PRICE = 2,    # Immediate, billing cycle unchanged.
    WITHOUT_PRORATION = 3,        # Immediate, new price on next recurrence.
    CHARGE_FULL_PRICE = 5,        # Immediate, full price + remaining prorated time.
    DEFERRED = 6,                 # New plan takes effect when old expires.
}
```

```gdscript
billing_client.update_subscription(
    _active_subscription_purchase.purchase_token,
    BillingClient.ReplacementMode.WITH_TIME_PRORATION,
    "new_sub_product_id",
    "base_plan_id"
)
```

---

## Android: Integrating with Android APIs

### Overview

The Android plugin system enables developers to create Godot Android plugins using Java or Kotlin, providing an interface to access Android APIs or third-party libraries from GDScript, C#, or GDExtension.

```kotlin
class MyAndroidSingleton(godot: Godot?) : GodotPlugin(godot) {
    @UsedByGodot
    fun doSomething(value: String) {
        // ...
    }
}
```

Godot 4.4 introduced tools to simplify access: `JavaClassWrapper` and `AndroidRuntime` plugin.

### JavaClassWrapper (Godot Singleton)

Allows creating instances of Java/Kotlin classes, implementing Java/Kotlin interfaces, and calling methods using only GDScript, C#, or GDExtension.

```gdscript
var LocalDateTime = JavaClassWrapper.wrap("java.time.LocalDateTime")
var DateTimeFormatter = JavaClassWrapper.wrap("java.time.format.DateTimeFormatter")
var datetime = LocalDateTime.now()
var formatter = DateTimeFormatter.ofPattern("dd-MM-yyyy HH:mm:ss")
print(datetime.format(formatter))
```

**Implementing Java interfaces from GDScript:**

```gdscript
class PrintProxy:
    func println(content: String) -> void:
        print(content)

var print_proxy = PrintProxy.new()
var printer_object = JavaClassWrapper.create_proxy(print_proxy, ["android.util.Printer"])
printer_object.println("Hello Godot World!")
```

### AndroidRuntime Plugin

Built-in Godot Android plugin that provides access to Android lifecycle/runtime objects.

**Benefits of combining JavaClassWrapper + AndroidRuntime:**
- No Java/Kotlin knowledge required for simple integrations
- Quick integration of Android functionality
- Create Godot addons using only GDScript and JavaClassWrapper

**Note:** For Gradle exports, Godot automatically includes `.jar` or `.aar` files found in the project `addons` directory. Drop a library file in `addons` and call its methods via JavaClassWrapper.

### Example: Show an Android Toast

```gdscript
var android_runtime = Engine.get_singleton("AndroidRuntime")
if android_runtime:
    var activity = android_runtime.getActivity()
    var toast_callable = func():
        var ToastClass = JavaClassWrapper.wrap("android.widget.Toast")
        ToastClass.makeText(activity, "This is a test", ToastClass.LENGTH_LONG).show()
    activity.runOnUiThread(android_runtime.createRunnableFromGodotCallable(toast_callable))
```

### Example: Vibrate the Device

```gdscript
var android_runtime = Engine.get_singleton("AndroidRuntime")
if android_runtime:
    var vibrator_service = android_runtime.getApplicationContext().getSystemService("vibrator")
    if vibrator_service and vibrator_service.hasVibrator():
        var VibrationEffect = JavaClassWrapper.wrap("android.os.VibrationEffect")
        var effect = VibrationEffect.createOneShot(500, VibrationEffect.DEFAULT_AMPLITUDE)
        vibrator_service.vibrate(effect)
```

### Example: Accessing Inner Classes

Java inner classes are accessed using the `$` sign:

```gdscript
var version = JavaClassWrapper.wrap("android.os.Build$VERSION")
var sdk_int = version.SDK_INT
if sdk_int == 30:
    # Do something specific on Android 11 devices
else:
    # All other devices
```

### Example: Calling a Constructor

Constructors are invoked by calling a method with the same name as the class:

```gdscript
var android_runtime = Engine.get_singleton("AndroidRuntime")
if android_runtime:
    var Intent = JavaClassWrapper.wrap("android.content.Intent")
    var activity = android_runtime.getActivity()
    var intent = Intent.Intent()  # Call the constructor
    intent.setAction(Intent.ACTION_SEND)
    intent.putExtra(Intent.EXTRA_TEXT, "This is a test message.")
    intent.setType("text/plain")
    activity.startActivity(intent)
```

### Example: Saving an Image to Android Gallery

```gdscript
var android_runtime = Engine.get_singleton("AndroidRuntime")
if android_runtime:
    var Intent = JavaClassWrapper.wrap("android.content.Intent")
    var activity = android_runtime.getActivity()
    var intent = Intent.Intent()
    var Uri = JavaClassWrapper.wrap("android.net.Uri")
    var File = JavaClassWrapper.wrap("java.io.File")
    var file = File.File(file_path_to_image_here)
    var uri = Uri.fromFile(file)
    intent.setAction(Intent.ACTION_MEDIA_SCANNER_SCAN_FILE)
    intent.setData(uri)
    activity.sendBroadcast(intent)
```

---

## Android: Resolving Crashes

### Native Debug Symbols

When your game crashes on Android, you see obfuscated stack traces in Play Console or Firebase Crashlytics. Native debug symbols make these human-readable.

### Getting Symbols for Official Templates

Download from the GitHub release page: https://github.com/godotengine/godot/releases/

Example for version 4.5.1.stable:
- Download `Godot_native_debug_symbols.4.5.1.stable.template_release.android.zip`

### Getting Symbols for Custom Builds

Your exported template and symbols must come from the same build. Add flags to scons:

```bash
scons platform=android target=template_release debug_symbols=yes separate_debug_symbols=yes generate_android_binaries=yes
```

For multiple architectures, include `separate_debug_symbols=yes` only in the last build:

```bash
scons platform=android arch=arm32 target=template_release debug_symbols=yes
scons platform=android arch=arm64 target=template_release debug_symbols=yes
scons platform=android arch=x86_32 target=template_release debug_symbols=yes
scons platform=android arch=x86_64 target=template_release debug_symbols=yes separate_debug_symbols=yes generate_android_binaries=yes
```

This generates `android-template-release-native-symbols.zip`.

### Uploading Symbols to Google Play Console

1. Open Play Console > select app
2. Navigate to Test and release > Latest releases and bundles
3. Choose the relevant bundle > Downloads tab > Assets section
4. Click upload arrow next to Native debug symbols
5. Upload the corresponding native debug symbols file

Alternative: Upload during release creation via three-dot menu > Upload native debug symbols (.zip).

### Manually Symbolicating Crash Logs

Use `ndk-stack` tool from Android NDK:

1. Extract native debug symbols zip
2. Save crash log to text file (e.g., `crash.txt`)
3. Ensure crash.txt starts with: `*** *** *** *** *** *** *** *** *** *** *** *** *** *** *** ***`
4. Run ndk-stack:

```bash
ndk-stack -sym path/to/native_debug_symbols/arm64-v8a/ -dump crash.txt
```

Output shows symbolicated trace with file names and line numbers.

---

## iOS: Creating iOS Plugins

### Overview

iOS plugins allow using third-party libraries and iOS-specific features (In-App Purchases, GameCenter, ARKit, etc.).

### Plugin Requirements

An iOS plugin requires:
- A `.gdip` configuration file
- A binary file (`.a` static library or `.xcframework` containing `.a` static libraries)
- Possible additional dependencies

### Loading and Using an Existing Plugin

1. Copy plugin files to `res://ios/plugins` directory (or subdirectory like `res://ios/plugins/my_plugin`)
2. Godot Editor auto-detects `.gdip` files in `res://ios/plugins` and subdirectories
3. Activate in Project -> Export... -> iOS -> Options tab -> Plugins section

```gdscript
if Engine.has_singleton("MyPlugin"):
    var singleton = Engine.get_singleton("MyPlugin")
    print(singleton.foo())
```

### Creating an iOS Plugin

**Core requirements:** iOS library (`.a` or `.xcframework`) with dependency on Godot engine headers and a `.gdip` configuration file.

**Resources:**
- Godot iOS Plugins: https://github.com/godotengine/godot-ios-plugins
- iOS plugin template: https://github.com/naithar/godot_ios_plugin

#### Build Steps

1. Create Objective-C static library in Xcode
2. Add Godot engine headers as dependency in `HEADER_SEARCH_PATHS`
   - Download source from GitHub, run SCons to generate headers
   - Use same headers for plugins and iOS export template
3. Set compilation flags in `OTHER_CFLAGS`:

```
-fcxx-modules -fmodules -DDEBUG
-DPTRCALL_ENABLED -DDEBUG_ENABLED -DDEBUG_MEMORY_ALLOC -DDISABLE_FORCED_INLINE -DTYPED_METHOD_BIND
```

4. Build library to generate `.a` file (debug and/or release)
   - Naming pattern for multitarget: `[PluginName].[TargetType].a`

5. Optionally generate `.xcframework`:

```bash
xcodebuild -create-xcframework -library [DeviceLibrary].a -library [SimulatorLibrary].a -output [PluginName].xcframework
```

6. Create `.gdip` configuration file

### .gdip Configuration File Format

```ini
[config]
name="MyPlugin"
binary="MyPlugin.a"

initialization="init_my_plugin"
deinitialization="deinit_my_plugin"

[dependencies]
linked=[]
embedded=[]
system=["Foundation.framework"]

capabilities=["arkit", "metal"]

files=["data.json"]

linker_flags=["-ObjC"]

[plist]
PlistKeyWithDefaultType="Some Info.plist key you might need"
StringPlistKey:string="String value"
IntegerPlistKey:integer=42
BooleanPlistKey:boolean=true
RawPlistKey:raw="
<array>
    <string>UIInterfaceOrientationPortrait</string>
</array>
"
StringPlistKeyToInput:string_input="Type something"
```

**[config] section (required):**
- `name` - Plugin name
- `binary` - Filepath to `.a` or `.xcframework` (relative to `.gdip` location, or absolute `res://` path)
  - Multitarget `.a`: use `MyPlugin.a`, files named `MyPlugin.release.a` / `MyPlugin.debug.a`
  - Multitarget `.xcframework`: use `MyPlugin.xcframework`, files named `MyPlugin.release.xcframework` / `MyPlugin.debug.xcframework`

**[dependencies] section (optional):**
- `linked` - iOS frameworks to link with
- `embedded` - iOS frameworks/libraries to link and embed
- `system` - Required iOS system frameworks
- `capabilities` - Required iOS capabilities (see Apple UIRequiredDeviceCapabilities)
- `files` - Files to copy on export (data files, images)
- `linker_flags` - Linker flags for Xcode project

**[plist] section (optional):**
- Key-value pairs for `Info.plist`
- Pattern: `KeyName:KeyType=KeyValue`
- Supported KeyTypes: `string`, `integer`, `boolean`, `raw`, `string_input`
- Default type (no type specified) is `string`
- `raw` type: value stored as-is in Info.plist
- `string_input` type: value editable in Export window

---

## Web: The JavaScriptBridge Singleton

### Overview

In web builds, the `JavaScriptBridge` singleton allows interaction with JavaScript and web browsers, implementing web-platform-unique functionalities.

### Interacting with JavaScript

`JavaScriptBridge.get_interface()` retrieves objects from the global scope:

```gdscript
extends Node

func _ready():
    var console = JavaScriptBridge.get_interface("console")
    console.log("test")
```

`JavaScriptBridge.create_object()` creates new objects via JavaScript `new` constructor:

```gdscript
extends Node

func _ready():
    # JS: new Array(10)
    var arr = JavaScriptBridge.create_object("Array", 10)
    arr[0] = 42
    arr.pop()
    print(arr.length)  # 9
```

**Type conversion:** Base types (int, floats, strings, booleans) are automatically converted. Floats may lose precision from Godot to JavaScript. Objects, arrays, and functions are wrapped as `JavaScriptObject`.

### Callbacks

JavaScript uses garbage collection; Godot uses reference counting. You must explicitly create callbacks and keep their references.

Arguments from JavaScript are passed as a single Godot `Array`.

```gdscript
extends Node

var _callback_ref = JavaScriptBridge.create_callback(_my_callback)

func _ready():
    var window = JavaScriptBridge.get_interface("window")
    window.onbeforeunload = _callback_ref

func _my_callback(args):
    var js_event = args[0]
    js_event.preventDefault()
    js_event.returnValue = ''
```

**Important:** Callback methods must take exactly one `Array` argument (the JavaScript `arguments` object converted to an array). Otherwise the callback will not be called.

### Notification Permission Example

```gdscript
extends Node

var _permission_callback = JavaScriptBridge.create_callback(_on_permissions)

func _ready():
    # Should be done in response to user input, not _ready()
    var notification = JavaScriptBridge.get_interface("Notification")
    notification.requestPermission().then(_permission_callback)

func _on_permissions(args):
    var permission = args[0]
    if permission == "granted":
        JavaScriptBridge.create_object("Notification", "Hi there!")
    else:
        print("No notification permission.")
```

### Using External Libraries

Include libraries via Head Include in export options or custom HTML template:

```html
<!-- Axios -->
<script src="https://cdn.jsdelivr.net/npm/axios/dist/axios.min.js"></script>

<!-- Custom function -->
<script>
function myFunc() {
    alert("My func!");
}
</script>
```

Access from GDScript:

```gdscript
extends Node

var _callback = JavaScriptBridge.create_callback(_on_get)

func _ready():
    var window = JavaScriptBridge.get_interface("window")
    window.myFunc()
    var axios = JavaScriptBridge.get_interface("axios")
    axios.get(window.location.toString()).then(_callback)

func _on_get(args):
    OS.alert("On Get")
```

### The eval Interface

Execute JavaScript code as a string:

```gdscript
func my_func():
    JavaScriptBridge.eval("alert('Calling JavaScript per GDScript!');")
```

```csharp
private void MyFunc()
{
    JavaScriptBridge.Eval("alert('Calling JavaScript per C#!');");
}
```

**Return type conversion:**
- JavaScript `number` -> `float`
- JavaScript `boolean` -> `bool`
- JavaScript `string` -> `String`
- JavaScript `ArrayBuffer`/`TypedArray`/`DataView` -> `PackedByteArray`
- Any other value -> `null`

```gdscript
func my_func2():
    var js_return = JavaScriptBridge.eval("var myNumber = 1; myNumber + 2;")
    print(js_return)  # prints '3.0'
```

**Global execution context:** Pass `true` as second argument to execute in global scope:

```gdscript
func my_func4():
    JavaScriptBridge.eval("var SomeGlobal = {};", true)
```

**Availability check:** Use the `web` feature tag:

```gdscript
func my_func3():
    if OS.has_feature('web'):
        JavaScriptBridge.eval("""
            console.log('The JavaScriptBridge singleton is available')
        """)
    else:
        print("The JavaScriptBridge singleton is NOT available")
```

HTML5 export templates may be built without singleton support for security. On non-web platforms, `eval` returns `null`.

### Downloading Files

`JavaScriptBridge.download_buffer()` downloads any generated buffer to the user's computer:

```gdscript
func _ready():
    JavaScriptBridge.download_buffer("Hello".to_utf8_buffer(), "hello.txt")
```

**Complete file download example:**

```gdscript
extends Node

func _download_file(path):
    var file = FileAccess.open(path, FileAccess.READ)
    if file == null:
        push_error("Failed to load file")
        return
    var fname = path.get_file()
    var buffer = file.get_buffer(file.get_len())
    JavaScriptBridge.download_buffer(buffer, fname)

func _ready():
    var config = ConfigFile.new()
    config.set_value("option", "one", false)
    config.save("/tmp/test.cfg")
    _download_file("/tmp/test.cfg")
```

---

## Web: HTML5 Shell Class Reference

### Engine Class

The `Engine()` class is exposed to JavaScript for fine control over the engine's startup process. API is asynchronous and requires understanding of Promises.

#### Static Methods

| Method | Description |
|--------|-------------|
| `Engine.load(basePath)` | Load engine from specified base path. Returns Promise. |
| `Engine.unload()` | Unload engine to free memory. Called automatically based on `unloadAfterInit`. |
| `Engine.isWebGLAvailable([majorVersion=1])` | Check WebGL availability. Returns boolean. |

#### Instance Methods

| Method | Description |
|--------|-------------|
| `engine.init([basePath])` | Initialize engine instance. Returns Promise. |
| `engine.preloadFile(file[, path])` | Load file for instance's file system. Must call before starting. Returns Promise. |
| `engine.start(override)` | Start engine with optional override config. Returns Promise. |
| `engine.startGame(override)` | Start game, auto-loads engine and preloads main pck. Returns Promise. |
| `engine.copyToFS(path, buffer)` | Create file at path with buffer content. |
| `engine.requestQuit()` | Request current instance quit. No effect if crashed or stuck. |

#### Constructor

```javascript
const engine = new Engine(initConfig);
```

`initConfig` is an `EngineConfig` object.

### EngineConfig Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `unloadAfterInit` | boolean | `true` | Unload engine after initialization |
| `canvas` | HTMLCanvasElement | `null` | HTML Canvas element (first on page if not specified) |
| `executable` | string | `""` | WASM file name without extension (set by export) |
| `mainPack` | string | `null` | Alternative game pck name |
| `locale` | string | `null` | Language code for localization |
| `canvasResizePolicy` | number | `2` | 0=no resize, 1=resize on start/window change, 2=match browser window |
| `args` | Array<string> | `[]` | Command line arguments. `startGame` always adds `--main-pack`. |

#### Callback Properties

| Callback | Parameters | Description |
|----------|-----------|-------------|
| `onExecute(path, args)` | path: string, args: Array<string> | Handle `OS.execute` calls |
| `onExit(status_code)` | status_code: number | Notified when instance quits (not on crash) |
| `onProgress(current, total)` | current: number, total: number | Download progress (total may be 0 if incalculable) |
| `onPrint([...var_args])` | var_args: * | Standard output (default: `console.log`) |
| `onPrintError([...var_args])` | var_args: * | Standard error (default: `console.error`) |

---

## Web: Custom HTML Page for Web Export

### Use Cases

- Loading files from a different directory
- Loading `.zip` instead of `.pck` as main pack
- Loading engine from different directory
- Adding click-to-play for fullscreen start
- Loading extra files before engine starts
- Passing custom command line arguments (e.g., `-s` for MainLoop script)

### Minimal Template

```html
<!DOCTYPE html>
<html>
    <head>
        <title>My Template</title>
        <script src="$GODOT_URL"></script>
    </head>
    <body>
        <canvas id="canvas"></canvas>
        <script>
            var engine = new Engine($GODOT_CONFIG);
            engine.startGame();
        </script>
    </body>
</html>
```

### Required Placeholders

| Placeholder | Description |
|-------------|-------------|
| `$GODOT_URL` | Main JavaScript file name providing `Engine()` class |
| `$GODOT_CONFIG` | JavaScript object with export options (see EngineConfig) |

### Optional Placeholders

| Placeholder | Description |
|-------------|-------------|
| `$GODOT_PROJECT_NAME` | Project name from Project Settings > Application > Config |
| `$GODOT_HEAD_INCLUDE` | Custom string before end of `<head>` tag (from export options Html / Head Include) |
| `$GODOT_SPLASH` | Path to boot splash image |
| `$GODOT_SPLASH_COLOR` | Splash background color as hex code |
| `$GODOT_SPLASH_CLASSES` | CSS class names based on splash settings: `show-image--true/false`, `fullsize--true/false`, `use-filter--true/false` |

Set custom page in export options: Html / Custom Html Shell.

### Starting the Project

**Simple start:**

```javascript
const engine = new Engine($GODOT_CONFIG);
engine.startGame({
    // optional overrides
    // unloadAfterInit: false,
    // canvasResizePolicy: 0,
});
```

**Manual control start:**

```javascript
const myWasm = 'mygame.wasm';
const myPck = 'mygame.pck';
const engine = new Engine();
Promise.all([
    engine.init(myWasm),
    engine.preloadFile(myPck),
]).then(() => {
    return engine.start({ args: ['--main-pack', myPck] });
}).then(() => {
    console.log('Engine has started!');
});
```

**Note:** Multiple instances cannot be spawned by default (engine unloaded after init). Set `unloadAfterInit: false` to prevent. Manual unload via `Engine.unload()`.

### Custom Canvas Element

```javascript
const canvasElement = document.querySelector("#my-canvas-element");
engine.startGame({ canvas: canvasElement });
```

### Loading Progress

```javascript
function printProgress(current, total) {
    console.log("Loaded " + current + " of " + total + " bytes");
}
engine.startGame({ onProgress: printProgress });
```

Total may be 0 when: using chunked compression, server-side compression on Chromium, or not all downloads started.

### Locale Override

Use `locale` option with valid language code. Consider using server-side logic (Accept-Language header or GeoIP).

### Debugging

```javascript
function print(text) {
    console.log(text);
}
function printError(text) {
    console.warn(text);
}
engine.startGame({ onPrint: print, onPrintError: printError });
```

---

## Asset Library

### About

The Godot Asset Library (AssetLib) is a repository of user-submitted addons, scripts, tools, and other resources. Available at https://godotengine.org/asset-library/asset and directly from within the engine.

**Key difference from other asset stores:** All assets are distributed free of charge under open source licenses (MIT, GPL, Boost Software License, etc.). Paid assets cannot be uploaded. Code repository: https://github.com/godotengine/godot-asset-library

### Types of Assets

| Type | Location | Description |
|------|----------|-------------|
| Templates, Projects, Demos | Asset Library tab in Project Manager | Standalone Godot projects |
| Other assets (Addons, tools, scripts) | Asset Library tab in Godot editor (next to 2D, 3D, Script) | Downloaded into existing projects |

### Using the Asset Library

#### Website (https://godotengine.org/asset-library/asset)

**Searching:** Filter by category (2D tools, scripts, demos), support level, engine version, license. Sort by license, name, or update date.

**Support levels:**
- **Featured** - Hand-picked resources recognized for community value
- **Community** - Submitted and maintained by community members
- **Testing** - Works-in-progress, may contain bugs (not for serious projects)

**Asset page breakdown:** Thumbnail/icon, name, version number, category/Godot version/support status, author, license, last update date, description, links (download, file list, issue tracker), images/videos.

**Registration:** Required for uploading. Not required for browsing/downloading.

#### In the Editor

- Project Manager AssetLib tab: Only Templates, Demos, Projects (standalone)
- Editor AssetLib tab: All categories except Templates, Demos, Projects
- Search results update in real-time (unlike website)
- Can only fetch assets for current Godot version
- Import button for asset archives obtained elsewhere

**Installation flow:** Click asset > Install button > Package Installer window (select/deselect files) > Install.

### Submitting to the Asset Library

**Requirements:**
- Asset must work in specified Godot version
- Must have proper `.gitignore` file
- No essential submodules (GitHub excludes them from ZIP downloads)
- License must match between asset listing and repository (LICENSE or LICENSE.md file required with text and copyright statement)
- Proper English for name and description
- Icon link must be direct (for GitHub: `raw.githubusercontent.com`, not `github.com`)

**Recommendations:**
- Place files in `addons/asset_name/` folder for non-project assets
- Fix or suppress all script warnings
- Follow official GDScript/C# style guides
- Place screenshots in subfolder with `.gdignore` file
- Include example files for library assets
- Add `.gitattributes` with `export-ignore` directives:

For Addons:
```
* text=auto eol=lf
/**        export-ignore
/addons    !export-ignore
/addons/** !export-ignore
```

- Include license and readme copies in plugin folder
- Host on GitHub

**Submission fields:** Asset Name, Category (Addons/Projects), Godot version, Version number, Repository host (GitHub/GitLab/Bitbucket), Repository URL, Issues URL, Download Commit (hash), Icon URL (min 128x128, square, PNG/JPG), License, Description, up to 3 image/video previews.

---

## Asset Store

### About

The Godot Asset Store (https://store.godotengine.org) is the successor to the Asset Library. Currently in beta. Bug reports: https://github.com/godotengine/godot-asset-store-tracker

Assets have not been automatically migrated from the old Asset Library; authors must re-upload.

### Types of Assets

| Type | Location | Description |
|------|----------|-------------|
| Templates | Asset Store tab in Project Manager | Standalone Godot projects |
| Other assets | Asset Store tab in Godot editor (next to 2D, 3D, Script) | Downloaded into existing projects |

### Using the Asset Store Website

**URL:** https://store.godotengine.org

**Searching:** Use search bar at top. Click tags to find related assets. Results are not real-time updated.

**Asset page:** Media display, 3 tabs (description, changelog, reviews), side panel (author, tags, license, source code link, download button, add to library). "Flag this Asset" button for reporting issues (copyright infringement, theft, impersonation -- not for bug reports).

**Registration:** Required for uploading, leaving reviews, and reporting. Not required for browsing/downloading. Login options: GitHub, GitLab, or new account.

### Using the Asset Store in the Engine

**Access points:**
- Project Manager: Asset Store tab (only standalone projects/Templates)
- Editor: Asset Store tab (all categories except Templates)

First-time internet access: Click "Go Online" button.

**Download flow:** Click asset > Download button > Configure Asset window (select/deselect files, red items with error messages) > Install button > Package installation complete.

Real-time search results (unlike website). Import button available for externally obtained archives.

### Submitting to the Asset Store

**Requirements:** Same as Asset Library (working asset, proper .gitignore, correct license, proper English, direct icon link, no essential submodules).

**Recommendations:** Same as Asset Library (addons folder structure, style guides, .gdignore for screenshots, .gitattributes, GitHub hosting).

**Submission fields:**
- Publisher (public name)
- Publisher Name (new publisher creation)
- Publisher URL Slug (e.g., "godot-xr" in URL)
- Asset Name
- Asset URL (e.g., "godot-xr-tools" in URL)

**Management pages:**
- **Overview** - Submit for review, view analytics (downloads, page visits, library additions), delete asset
- **Settings** - Summary, description, tags, type (Full Project/Addon), license, source code link, AI usage disclosure (mandatory if using AI)
- **Media** - Thumbnail, screenshots, featured image, YouTube video link
- **Versions** - Upload asset files per version, name, changelog, min/max Godot version, additional info. Max 1GB per version.
- **Pricing** - Donation links (Patreon, Ko-Fi). Paid assets not yet supported. Option to disable reviews.
