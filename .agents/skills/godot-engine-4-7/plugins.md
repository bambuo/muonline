# Installing plugins

Godot features an editor plugin system with numerous plugins developed by the
community. Plugins can extend the editor's functionality with new nodes,
additional docks, convenience features, and more.

## Finding plugins

The preferred way to find Godot plugins is to use the
Asset Library [https://godotengine.org/asset-library/]. While it can be
browsed online, it's more convenient to use it directly from the editor.
To do so, click the AssetLib tab at the top of the editor:

![../../../_images/installing_plugins_assetlib_tab.png](../../../_images/installing_plugins_assetlib_tab.png)

You can also find assets on code hosting websites such as GitHub.

Note

Some repositories describe themselves as "plugins" but may not actually be
editor plugins. This is especially the case for scripts that are intended
to be used in a running project. You don't need to enable such plugins to
use them. Download them and extract the files in your project folder.

One way to distinguish editor plugins from non-editor plugins is to look for
a plugin.cfg file in the repository that hosts the plugin. If the
repository contains a plugin.cfg file in a folder placed in the
addons/ folder, then it is an editor plugin.

## Installing a plugin

To install a plugin, download it as a ZIP archive. On the Asset Library, this
can be done using the Download button, either from the editor or using the
Web interface.

On GitHub, if a plugin has tags (versions) declared, go to the Releases
tab to download a stable release. This ensures you download a version that was
declared to be stable by its author.

On GitHub, if the plugin doesn't have any tags declared, use the Download ZIP
button to download a ZIP of the latest revision:

![../../../_images/installing_plugins_github_download_zip.png](../../../_images/installing_plugins_github_download_zip.png)

Extract the ZIP archive and move the addons/ folder it contains into your
project folder. If your project already contains an addons/ folder, move the
plugin's addons/ folder into your project folder to merge the new folder
contents with the existing one. Your file manager may ask you whether to write
into the folder; answer Yes. No files will be overwritten in the process.

## Enabling a plugin

To enable the freshly installed plugin, open Project > Project Settings at
the top of the editor then go the Plugins tab. If the plugin was packaged
correctly, you should see it in the list of plugins. Click on the
Enable checkbox to enable the plugin.

![../../../_images/installing_plugins_project_settings.png](../../../_images/installing_plugins_project_settings.png)

You can use the plugin immediately after enabling it; there's no need to restart
the editor. Likewise, disabling a plugin can be done without having to restart
the editor.
# Making plugins

## About plugins

A plugin is a great way to extend the editor with useful tools. It can be made
entirely with GDScript and standard scenes, without even reloading the editor.
Unlike modules, you don't need to create C++ code nor recompile the engine.
While this makes plugins less powerful, there are still many things you can
do with them. Note that a plugin is similar to any scene you can already
make, except it is created using a script to add editor functionality.

This tutorial will guide you through the creation of two plugins so
you can understand how they work and be able to develop your own. The first
is a custom node that you can add to any scene in the project, and the
other is a custom dock added to the editor.

## Creating a plugin

Before starting, create a new empty project wherever you want. This will serve
as a base to develop and test the plugins.

The first thing you need for the editor to identify a new plugin is to
create two files: a plugin.cfg for configuration and a tool script with the
functionality. Plugins have a standard path like addons/plugin_name inside
the project folder. Godot provides a dialog for generating those files and
placing them where they need to be.

In the main toolbar, click the Project dropdown. Then click
Project Settings.... Go to the Plugins tab and then click
on the Create New Plugin button in the top-right.

You will see the dialog appear, like so:

![../../../_images/making_plugins-create_plugin_dialog.png](../../../_images/making_plugins-create_plugin_dialog.png)

The placeholder text in each field describes how it affects the plugin's
creation of the files and the config file's values.

To continue with the example, use the following values:

```
Plugin Name: My Custom Node
Subfolder: my_custom_node
Description: A custom node made to extend the Godot Engine.
Author: Your Name Here
Version: 1.0.0
Language: GDScript
Script Name: custom_node.gd
```

```
Plugin Name: My Custom Node
Subfolder: MyCustomNode
Description: A custom node made to extend the Godot Engine.
Author: Your Name Here
Version: 1.0.0
Language: C#
Script Name: CustomNode.cs
```

Warning

In C#, the EditorPlugin script needs to be compiled, which
requires building the project. After building the project the plugin can be
enabled in the Plugins tab of Project Settings.

You should end up with a directory structure like this:

![../../../_images/making_plugins-my_custom_mode_folder.png](../../../_images/making_plugins-my_custom_mode_folder.png)

plugin.cfg is an INI file with metadata about your plugin.
The name and description help people understand what it does.
Your name helps you get properly credited for your work.
The version number helps others know if they have an outdated version;
if you are unsure on how to come up with the version number, check out Semantic Versioning [https://semver.org/].
The main script file will instruct Godot what your plugin does in the editor
once it is active.

### The script file

Upon creation of the plugin, the dialog will automatically open the
EditorPlugin script for you. The script has two requirements that you cannot
change: it must be a @tool script, or else it will not load properly in the
editor, and it must inherit from EditorPlugin.

Warning

In addition to the EditorPlugin script, any other GDScript that your plugin uses
must also be a tool. Any GDScript without @tool used by the editor
will act like an empty file!

It's important to deal with initialization and clean-up of resources.
A good practice is to use the virtual function
_enter_tree() to initialize your plugin and
_exit_tree() to clean it up. Thankfully,
the dialog generates these callbacks for you. Your script should look something
like this:

```
@tool
extends EditorPlugin
func _enter_tree():
    # Initialization of the plugin goes here.
    pass
func _exit_tree():
    # Clean-up of the plugin goes here.
    pass
```

```
#if TOOLS
using Godot;
[Tool]
public partial class CustomNode : EditorPlugin
{
    public override void _EnterTree()
    {
        // Initialization of the plugin goes here.
    }
    public override void _ExitTree()
    {
        // Clean-up of the plugin goes here.
    }
}
#endif
```

This is a good template to use when creating new plugins.

## A custom node

Sometimes you want a certain behavior in many nodes, such as a custom scene
or control that can be reused. Instancing is helpful in a lot of cases, but
sometimes it can be cumbersome, especially if you're using it in many
projects. A good solution to this is to make a plugin that adds a node with a
custom behavior.

For this tutorial, we'll create a button that prints a message when
clicked. For that, we'll need a script that extends from
Button. It could also extend
BaseButton if you prefer:

```
# Optional, add to execute in the editor.
@tool
# Icons are optional.
# Alternatively, you may use the UID of the icon or the absolute path.
@icon("icon.svg")
# Automatically register the node in the Create New Node dialog
# and make it available for use with other scripts.
class_name MyButton
extends Button
func _enter_tree():
    pressed.connect(clicked)
func clicked():
    print("You clicked me!")
```

```
using Godot;
// Optional, add to execute in the editor.
[Tool]
// Icons are optional.
// Alternatively, you may use the UID of the icon or the absolute path.
[Icon("icon.svg")]
// Automatically register the node in the Create New Node dialog
// and make it available for use with other scripts.
[GlobalClass]
public partial class MyButton : Button
{
    public override void _EnterTree()
    {
        Pressed += Clicked;
    }
    public void Clicked()
    {
        GD.Print("You clicked me!");
    }
}
```

That's it for our basic button. You can save this as my_button.gd inside the
plugin folder. You may have a 16×16 icon to show in the scene tree. If you
don't have one, you can grab the default one from the engine and save it in your
addons/my_custom_node folder as icon.svg, or use the default Godot logo
(@icon("res://icon.svg")).

Tip

SVG images that are used as custom node icons should have the
Editor > Scale With Editor Scale and Editor > Convert Colors With Editor Theme
import options enabled. This allows
icons to follow the editor's scale and theming settings if the icons are designed with
the same color palette as Godot's own icons.

![../../../_images/making_plugins-custom_node_icon.png](../../../_images/making_plugins-custom_node_icon.png)

With that done, the plugin should already be available in the plugin list in the
Project Settings, so activate it as explained in Checking the results.

Then try it out by adding your new node:

![../../../_images/making_plugins-custom_node_create.png](../../../_images/making_plugins-custom_node_create.png)

When you add the node, you can see that it already has the script you created
attached to it. Set a text to the button, save and run the scene. When you
click the button, you can see some text in the console:

![../../../_images/making_plugins-custom_node_console.png](../../../_images/making_plugins-custom_node_console.png)

## A custom dock

Sometimes, you need to extend the editor and add tools that are always available.
An easy way to do it is to add a new dock with a plugin. Docks are just scenes
based on Control, so they are created in a way similar to usual GUI scenes.

Creating a custom dock is done just like a custom node. Create a new
plugin.cfg file in the addons/my_custom_dock folder, then
add the following content to it:

```
[plugin]
name="My Custom Dock"
description="A custom dock made so I can learn how to make plugins."
author="Your Name Here"
version="1.0"
script="custom_dock.gd"
```

```
[plugin]
name="My Custom Dock"
description="A custom dock made so I can learn how to make plugins."
author="Your Name Here"
version="1.0"
script="CustomDock.cs"
```

Then create the script custom_dock.gd in the same folder. Fill it with the
template we've seen before to get a
good start.

Since we're trying to add a new custom dock, we need to create the contents of
the dock. This is nothing more than a standard Godot scene: just create
a new scene in the editor then edit it.

For an editor dock, the root node must be a Control
or one of its child classes. For this tutorial, you can create a single button.
Don't forget to add some text to your button.

![../../../_images/making_plugins-my_custom_dock_scene.png](../../../_images/making_plugins-my_custom_dock_scene.png)

Save this scene as my_dock.tscn. Now, we need to grab the scene we created
then add it as a dock in the editor. For this, you can rely on the function
add_dock() from the
EditorPlugin class.

You need to select a dock position and define the control to add
(which is the scene you just created). Don't forget to
remove the dock when the plugin is deactivated.
The script could look like this:

```
@tool
extends EditorPlugin
# A class member to hold the dock during the plugin life cycle.
var dock
func _enter_tree():
    # Initialization of the plugin goes here.
    # Load the dock scene and instantiate it.
    var dock_scene = preload("res://addons/my_custom_dock/my_dock.tscn").instantiate()
    # Create the dock and add the loaded scene to it.
    dock = EditorDock.new()
    dock.add_child(dock_scene)
    dock.title = "My Dock"
    # Note that LEFT_UL means the left of the editor, upper-left dock.
    dock.default_slot = DOCK_SLOT_LEFT_UL
    # Allow the dock to be on the left or right of the editor, and to be made floating.
    dock.available_layouts = EditorDock.DOCK_LAYOUT_VERTICAL | EditorDock.DOCK_LAYOUT_FLOATING
    add_dock(dock)
func _exit_tree():
    # Clean-up of the plugin goes here.
    # Remove the dock.
    remove_dock(dock)
    # Erase the control from the memory.
    dock.queue_free()
```

```
#if TOOLS
using Godot;
[Tool]
public partial class CustomDock : EditorPlugin
{
    private EditorDock _dock;
    public override void _EnterTree()
    {
        var _dock_scene = GD.Load("res://addons/MyCustomDock/MyDock.tscn").Instantiate();
        // Create the dock and add the loaded scene to it.
        _dock = new EditorDock();
        _dock.AddChild(dock_scene);
        _dock.Title = "My Dock";
        // Note that LeftUl means the left of the editor, upper-left dock.
        _dock.DefaultSlot = DockSlot.LeftUl;
        // Allow the dock to be on the left or right of the editor, and to be made floating.
        _dock.AvailableLayouts = DockLayout.Horizontal | DockLayout.Floating;
        AddDock(_dock);
    }
    public override void _ExitTree()
    {
        // Clean-up of the plugin goes here.
        // Remove the dock.
        RemoveDock(_dock);
        // Erase the control from the memory.
        _dock.QueueFree();
    }
}
#endif
```

Note that, while the dock will initially appear at its specified position,
the user can freely change its position and save the resulting layout.

### Checking the results

It's now time to check the results of your work. Open the Project
Settings and click on the Plugins tab. Your plugin should be the only one
on the list.

![../../../_images/making_plugins-project_settings.png](../../../_images/making_plugins-project_settings.png)

You can see the plugin is not enabled.
Click the Enable checkbox to activate the plugin.
The dock should become visible before you even close
the settings window. You should now have a custom dock:

![../../../_images/making_plugins-custom_dock.png](../../../_images/making_plugins-custom_dock.png)

## Registering autoloads/singletons in plugins

It is possible for editor plugins to automatically register
autoloads when the plugin is enabled.
This also includes unregistering the autoload when the plugin is disabled.

This makes setting up plugins faster for users, as they no longer have to manually
add autoloads to their project settings if your editor plugin requires the use of
an autoload.

Use the following code to register a singleton from an editor plugin:

```
@tool
extends EditorPlugin
# Replace this value with a PascalCase autoload name, as per the GDScript style guide.
const AUTOLOAD_NAME = "SomeAutoload"
func _enable_plugin():
    # The autoload can be a scene or script file.
    add_autoload_singleton(AUTOLOAD_NAME, "res://addons/my_addon/some_autoload.tscn")
func _disable_plugin():
    remove_autoload_singleton(AUTOLOAD_NAME)
```

```
#if TOOLS
using Godot;
[Tool]
public partial class MyEditorPlugin : EditorPlugin
{
    // Replace this value with a PascalCase autoload name.
    private const string AutoloadName = "SomeAutoload";
    public override void _EnablePlugin()
    {
        // The autoload can be a scene or script file.
        AddAutoloadSingleton(AutoloadName, "res://addons/MyAddon/SomeAutoload.tscn");
    }
    public override void _DisablePlugin()
    {
        RemoveAutoloadSingleton(AutoloadName);
    }
}
#endif
```

## Using sub-plugins

Often a plugin adds multiple things, for example a custom node and a panel.
In those cases it might be easier to have a separate plugin script for each of those features.
Sub-plugins can be used for this.

First create all plugins and sub plugins as normal plugins:

![../../../_images/sub_plugin_creation.png](../../../_images/sub_plugin_creation.png)

Then move the sub plugins into the main plugin folder:

![../../../_images/sub_plugin_moved.png](../../../_images/sub_plugin_moved.png)

Godot will hide sub-plugins from the plugin list, so that a user can't enable or disable them.
Instead the main plugin script should enable and disable sub-plugins like this:

```
@tool
extends EditorPlugin
# The main plugin is located at res://addons/my_plugin/
const PLUGIN_NAME = "my_plugin"
func _enable_plugin():
    EditorInterface.set_plugin_enabled(PLUGIN_NAME + "/node", true)
    EditorInterface.set_plugin_enabled(PLUGIN_NAME + "/panel", true)
func _disable_plugin():
    EditorInterface.set_plugin_enabled(PLUGIN_NAME + "/node", false)
    EditorInterface.set_plugin_enabled(PLUGIN_NAME + "/panel", false)
```

## Going beyond

Now that you've learned how to make basic plugins, you can extend the editor in
several ways. Lots of functionality can be added to the editor with GDScript;
it is a powerful way to create specialized editors without having to delve into
C++ modules.

You can make your own plugins to help yourself and share them in the
Asset Library [https://godotengine.org/asset-library/] so that people
can benefit from your work.
# Making main screen plugins

## What this tutorial covers

Main screen plugins allow you to create
new UIs in the central part of the editor, which appear next to the
"2D", "3D", "Script", "Game", and "AssetLib" buttons. Such editor plugins are
referred as "Main screen plugins".

This tutorial leads you through the creation of a basic main screen plugin.
For the sake of simplicity, our main screen plugin will contain a single
button that prints text to the console.

## Initializing the plugin

First create a new plugin from the Plugins menu. For this tutorial, we'll put
it in a folder called main_screen, but you can use any name you'd like.

The plugin script will come with _enter_tree() and _exit_tree()
methods, but for a main screen plugin we need to add a few extra methods.
Add four extra methods such that the script looks like this:

```
@tool
extends EditorPlugin
func _enter_tree():
    pass
func _exit_tree():
    pass
func _has_main_screen():
    return true
func _make_visible(visible):
    pass
func _get_plugin_name():
    return "Main Screen Plugin"
func _get_plugin_icon():
    return EditorInterface.get_editor_theme().get_icon("Node", "EditorIcons")
```

```
#if TOOLS
using Godot;
[Tool]
public partial class MainScreenPlugin : EditorPlugin
{
    public override void _EnterTree()
    {
    }
    public override void _ExitTree()
    {
    }
    public override bool _HasMainScreen()
    {
        return true;
    }
    public override void _MakeVisible(bool visible)
    {
    }
    public override string _GetPluginName()
    {
        return "Main Screen Plugin";
    }
    public override Texture2D _GetPluginIcon()
    {
        return EditorInterface.Singleton.GetEditorTheme().GetIcon("Node", "EditorIcons");
    }
}
#endif
```

The important part in this script is the _has_main_screen() function,
which is overloaded so it returns true. This function is automatically
called by the editor on plugin activation, to tell it that this plugin
adds a new center view to the editor. For now, we'll leave this script
as-is and we'll come back to it later.

## Main screen scene

Create a new scene with a root node derived from Control (for this
example plugin, we'll make the root node a CenterContainer).
Select this root node, and in the viewport, click the Layout menu
and select Full Rect. You also need to enable the Expand
vertical size flag in the inspector.
The panel now uses all the space available in the main viewport.

Next, let's add a button to our example main screen plugin.
Add a Button node, and set the text to "Print Hello" or similar.
Add a script to the button like this:

```
@tool
extends Button
func _on_print_hello_pressed():
    print("Hello from the main screen plugin!")
```

```
using Godot;
[Tool]
public partial class PrintHello : Button
{
    private void OnPrintHelloPressed()
    {
        GD.Print("Hello from the main screen plugin!");
    }
}
```

Then connect the "pressed" signal to itself. If you need help with signals,
see the Using signals article.

We are done with the main screen panel. Save the scene as main_panel.tscn.

## Update the plugin script

We need to update the main_screen_plugin.gd script so the plugin
instances our main panel scene and places it where it needs to be.
Here is the full plugin script:

```
@tool
extends EditorPlugin
const MainPanel = preload("res://addons/main_screen/main_panel.tscn")
var main_panel_instance
func _enter_tree():
    main_panel_instance = MainPanel.instantiate()
    # Add the main panel to the editor's main viewport.
    EditorInterface.get_editor_main_screen().add_child(main_panel_instance)
    # Hide the main panel. Very much required.
    _make_visible(false)
func _exit_tree():
    if main_panel_instance:
        main_panel_instance.queue_free()
func _has_main_screen():
    return true
func _make_visible(visible):
    if main_panel_instance:
        main_panel_instance.visible = visible
func _get_plugin_name():
    return "Main Screen Plugin"
func _get_plugin_icon():
    # Must return some kind of Texture for the icon.
    return EditorInterface.get_editor_theme().get_icon("Node", "EditorIcons")
```

```
#if TOOLS
using Godot;
[Tool]
public partial class MainScreenPlugin : EditorPlugin
{
    PackedScene MainPanel = ResourceLoader.Load("res://addons/main_screen/main_panel.tscn");
    Control MainPanelInstance;
    public override void _EnterTree()
    {
        MainPanelInstance = (Control)MainPanel.Instantiate();
        // Add the main panel to the editor's main viewport.
        EditorInterface.Singleton.GetEditorMainScreen().AddChild(MainPanelInstance);
        // Hide the main panel. Very much required.
        _MakeVisible(false);
    }
    public override void _ExitTree()
    {
        if (MainPanelInstance != null)
        {
            MainPanelInstance.QueueFree();
        }
    }
    public override bool _HasMainScreen()
    {
        return true;
    }
    public override void _MakeVisible(bool visible)
    {
        if (MainPanelInstance != null)
        {
            MainPanelInstance.Visible = visible;
        }
    }
    public override string _GetPluginName()
    {
        return "Main Screen Plugin";
    }
    public override Texture2D _GetPluginIcon()
    {
        // Must return some kind of Texture for the icon.
        return EditorInterface.Singleton.GetEditorTheme().GetIcon("Node", "EditorIcons");
    }
}
#endif
```

A couple of specific lines were added. MainPanel is a constant that holds
a reference to the scene, and we instance it into main_panel_instance.

The _enter_tree() function is called before _ready(). This is where
we instance the main panel scene, and add them as children of specific parts
of the editor. We use EditorInterface.get_editor_main_screen() to
obtain the main editor screen and add our main panel instance as a child to it.
We call the _make_visible(false) function to hide the main panel so
it doesn't compete for space when first activating the plugin.

The _exit_tree() function is called when the plugin is deactivated.
If the main screen still exists, we call queue_free() to free the
instance and remove it from memory.

The _make_visible() function is overridden to hide or show the main
panel as needed. This function is automatically called by the editor when the
user clicks on the main viewport buttons at the top of the editor.

The _get_plugin_name() and _get_plugin_icon() functions control
the displayed name and icon for the plugin's main viewport button.

Another function you can add is the handles() function, which
allows you to handle a node type, automatically focusing the main
screen when the type is selected. This is similar to how clicking
on a 3D node will automatically switch to the 3D viewport.

## Try the plugin

Activate the plugin in the Project Settings. You'll observe a new button next
to 2D, 3D, Script above the main viewport. Clicking it will take you to your
new main screen plugin, and the button in the middle will print text.

If you would like to try a finished version of this plugin,
check out the plugin demos here:
https://github.com/godotengine/godot-demo-projects/tree/master/plugins

If you would like to see a more complete example of what main screen plugins
are capable of, check out the 2.5D demo projects here:
https://github.com/godotengine/godot-demo-projects/tree/master/misc/2.5d
# Import plugins

Note

This tutorial assumes you already know how to make generic plugins. If
in doubt, refer to the Making plugins page. This also
assumes you are acquainted with Godot's import system.

## Introduction

An import plugin is a special type of editor tool that allows custom resources
to be imported by Godot and be treated as first-class resources. The editor
itself comes bundled with a lot of import plugins to handle the common resources
like PNG images, Collada and glTF models, Ogg Vorbis sounds, and many more.

This tutorial shows how to create an import plugin to load a
custom text file as a material resource. This text file will contain three
numeric values separated by comma, which represents the three channels of a
color, and the resulting color will be used as the albedo (main color) of the
imported material. In this example it contains the pure blue color
(zero red, zero green, and full blue):

```
0,0,255
```

## Configuration

First we need a generic plugin that will handle the initialization and
destruction of our import plugin. Let's add the plugin.cfg file first:

```
[plugin]
name="Silly Material Importer"
description="Imports a 3D Material from an external text file."
author="Yours Truly"
version="1.0"
script="material_import.gd"
```

Then we need the material_import.gd file to add and remove the import plugin
when needed:

```gdscript
# material_import.gd
@tool
extends EditorPlugin
var import_plugin
func _enter_tree():
    import_plugin = preload("import_plugin.gd").new()
    add_import_plugin(import_plugin)
func _exit_tree():
    remove_import_plugin(import_plugin)
    import_plugin = null
```

When this plugin is activated, it will create a new instance of the import
plugin (which we'll soon make) and add it to the editor using the
add_import_plugin() method. We store
a reference to it in a class member import_plugin so we can refer to it
later when removing it. The
remove_import_plugin() method is
called when the plugin is deactivated to clean up the memory and let the editor
know the import plugin isn't available anymore.

Note that the import plugin is a reference type, so it doesn't need to be
explicitly released from memory with the free() function. It will be
released automatically by the engine when it goes out of scope.

## The EditorImportPlugin class

The main character of the show is the
EditorImportPlugin class. It is responsible for
implementing the methods that are called by Godot when it needs to know how to deal
with files.

Let's begin to code our plugin, one method at time:

```gdscript
# import_plugin.gd
@tool
extends EditorImportPlugin
func _get_importer_name():
    return "demos.sillymaterial"
```

The first method is the
_get_importer_name(). This is a
unique name for your plugin that is used by Godot to know which import was used
in a certain file. When the files needs to be reimported, the editor will know
which plugin to call.

```gdscript
func _get_visible_name():
    return "Silly Material"
```

The _get_visible_name() method is
responsible for returning the name of the type it imports and it will be shown to the
user in the Import dock.

You should choose this name as a continuation to "Import as", e.g. "Import as
Silly Material". You can name it whatever you want but we recommend a
descriptive name for your plugin.

```gdscript
func _get_recognized_extensions():
    return ["mtxt"]
```

Godot's import system detects file types by their extension. In the
_get_recognized_extensions()
method you return an array of strings to represent each extension that this
plugin can understand. If an extension is recognized by more than one plugin,
the user can select which one to use when importing the files.

Tip

Common extensions like .json and .txt might be used by many
plugins. Also, there could be files in the project that are just data
for the game and should not be imported. You have to be careful when
importing to validate the data. Never expect the file to be well-formed.

```gdscript
func _get_save_extension():
    return "material"
```

The imported files are saved in the .import folder at the project's root.
Their extension should match the type of resource you are importing, but since
Godot can't tell what you'll use (because there might be multiple valid
extensions for the same resource), you need to declare what will be used in
the import.

Since we're importing a Material, we'll use the special extension for such
resource types. If you are importing a scene, you can use scn. Generic
resources can use the res extension. However, this is not enforced in any
way by the engine.

```gdscript
func _get_resource_type():
    return "StandardMaterial3D"
```

The imported resource has a specific type, so the editor can know which property
slot it belongs to. This allows drag and drop from the FileSystem dock to a
property in the Inspector.

In our case it's a StandardMaterial3D, which can be applied to 3D
objects.

Note

If you need to import different types from the same extension, you
have to create multiple import plugins. You can abstract the import
code on another file to avoid duplication in this regard.

## Options and presets

Your plugin can provide different options to allow the user to control how the
resource will be imported. If a set of selected options is common, you can also
create different presets to make it easier for the user. The following image
shows how the options will appear in the editor:

![../../../_images/import_plugin_options.png](../../../_images/import_plugin_options.png)

Since there might be many presets and they are identified with a number, it's a
good practice to use an enum so you can refer to them using names.

```gdscript
@tool
extends EditorImportPlugin
enum Presets { DEFAULT }
...
```

Now that the enum is defined, let's keep looking at the methods of an import
plugin:

```gdscript
func _get_preset_count():
    return Presets.size()
```

The _get_preset_count() method
returns the amount of presets that this plugins defines. We only have one preset
now, but we can make this method future-proof by returning the size of our
Presets enumeration.

```gdscript
func _get_preset_name(preset_index):
    match preset_index:
        Presets.DEFAULT:
            return "Default"
        _:
            return "Unknown"
```

Here we have the
_get_preset_name() method, which
gives names to the presets as they will be presented to the user, so be sure to
use short and clear names.

We can use the match statement here to make the code more structured. This
way it's easy to add new presets in the future. We use the catch all pattern to
return something too. Although Godot won't ask for presets beyond the preset
count you defined, it's always better to be on the safe side.

If you have only one preset you could simply return its name directly, but if
you do this you have to be careful when you add more presets.

```gdscript
func _get_import_options(path, preset_index):
    match preset_index:
        Presets.DEFAULT:
            return [{
                       "name": "use_red_anyway",
                       "default_value": false
                    }]
        _:
            return []
```

This is the method which defines the available options.
_get_import_options() returns
an array of dictionaries, and each dictionary contains a few keys that are
checked to customize the option as it's shown to the user. The following table
shows the possible keys:

Key | Type | Description
name | String | The name of the option. When showed, underscores become spaces and first letters are capitalized.
default_value | Any | The default value of the option for this preset.
property_hint | Enum value | One of the PropertyHint values to use as hint.
hint_string | String | The hint text of the property. The same as you'd add in the export statement in GDScript.
usage | Enum value | One of the PropertyUsageFlags values to define the usage.

The name and default_value keys are mandatory, the rest are optional.

Note that the _get_import_options method receives the preset number, so you
can configure the options for each different preset (especially the default
value). In this example we use the match statement, but if you have lots of
options and the presets only change the value you may want to create the array
of options first and then change it based on the preset.

Warning

The _get_import_options method is called even if you don't
define presets (by making _get_preset_count return zero). You
have to return an array even it's empty, otherwise you can get
errors.

```gdscript
func _get_option_visibility(path, option_name, options):
    return true
```

For the
_get_option_visibility()
method, we simply return true because all of our options (i.e. the single
one we defined) are visible all the time.

If you need to make certain option visible only if another is set with a certain
value, you can add the logic in this method.

## The import method

The heavy part of the process, responsible for converting the files into
resources, is covered by the _import()
method. Our sample code is a bit long, so let's split in a few parts:

```gdscript
func _import(source_file, save_path, options, r_platform_variants, r_gen_files):
    var file = FileAccess.open(source_file, FileAccess.READ)
    if file == null:
        return FileAccess.get_open_error()
    var line = file.get_line()
```

The first part of our import method opens and reads the source file. We use the
FileAccess class to do that, passing the source_file
parameter which is provided by the editor.

If there's an error when opening the file, we return it to let the editor know
that the import wasn't successful.

```gdscript
var channels = line.split(",")
if channels.size() != 3:
    return ERR_PARSE_ERROR
var color
if options.use_red_anyway:
    color = Color.from_rgba8(255, 0, 0)
else:
    color = Color.from_rgba8(int(channels[0]), int(channels[1]), int(channels[2]))
```

This code takes the line of the file it read before and splits it in pieces
that are separated by a comma. If there are more or less than the three values,
it considers the file invalid and reports an error.

Then it creates a new Color variable and sets its values
according to the input file. If the use_red_anyway option is enabled, then
it sets the color as a pure red instead.

```gdscript
var material = StandardMaterial3D.new()
material.albedo_color = color
```

This part makes a new StandardMaterial3D that is the
imported resource. We create a new instance of it and then set its albedo color
as the value we got before.

```gdscript
return ResourceSaver.save(material, "%s.%s" % [save_path, _get_save_extension()])
```

This is the last part and quite an important one, because here we save the made
resource to the disk. The path of the saved file is generated and informed by
the editor via the save_path parameter. Note that this comes without the
extension, so we add it using string formatting. For
this we call the _get_save_extension method that we defined earlier, so we
can be sure that they won't get out of sync.

We also return the result from the
ResourceSaver.save() method, so if there's an
error in this step, the editor will know about it.

## Platform variants and generated files

You may have noticed that our plugin ignored two arguments of the import
method. Those are return arguments (hence the r at the beginning of their
name), which means that the editor will read from them after calling your import
method. Both of them are arrays that you can fill with information.

The r_platform_variants argument is used if you need to import the resource
differently depending on the target platform. While it's called platform
variants, it is based on the presence of feature tags,
so even the same platform can have multiple variants depending on the setup.

To import a platform variant, you need to save it with the feature tag before
the extension, and then push the tag to the r_platform_variants array so the
editor can know that you did.

For example, let's say we save a different material for a mobile platform. We
would need to do something like the following:

```gdscript
r_platform_variants.push_back("mobile")
return ResourceSaver.save(mobile_material, "%s.%s.%s" % [save_path, "mobile", _get_save_extension()])
```

The r_gen_files argument is meant for extra files that are generated during
your import process and need to be kept. The editor will look at it to
understand the dependencies and make sure the extra file is not inadvertently
deleted.

This is also an array and should be filled with full paths of the files you
save. As an example, let's create another material for the next pass and save it
in a different file:

```gdscript
var next_pass = StandardMaterial3D.new()
next_pass.albedo_color = color.inverted()
var next_pass_path = "%s.next_pass.%s" % [save_path, _get_save_extension()]
err = ResourceSaver.save(next_pass, next_pass_path)
if err != OK:
    return err
r_gen_files.push_back(next_pass_path)
```

## Trying the plugin

This has been theoretical, but now that the import plugin is done, let's
test it. Make sure you created the sample file (with the contents described in
the introduction section) and save it as test.mtxt. Then activate the plugin
in the Project Settings.

If everything goes well, the import plugin is added to the editor and the file
system is scanned, making the custom resource appear on the FileSystem dock. If
you select it and focus the Import dock, you can see the only option to select
there.

Create a MeshInstance3D node in the scene, and for its Mesh property set up a new
SphereMesh. Unfold the Material section in the Inspector and then drag the file
from the FileSystem dock to the material property. The object will update in the
viewport with the blue color of the imported material.

![../../../_images/import_plugin_trying.png](../../../_images/import_plugin_trying.png)

Go to Import dock, enable the "Use Red Anyway" option, and click on "Reimport".
This will update the imported material and should automatically update the view
showing the red color instead.

And that's it! Your first import plugin is done! Now get creative and make
plugins for your own beloved formats. This can be quite useful to write your
data in a custom format and then use it in Godot as if they were native
resources. This shows how the import system is powerful and extendable.
# 3D gizmo plugins

## Introduction

3D gizmo plugins are used by the editor and custom plugins to define the
gizmos attached to any kind of Node3D node.

This tutorial shows the two main approaches to defining your own custom
gizmos. The first option works well for simple gizmos and creates less clutter in
your plugin structure, and the second one will let you store some per-gizmo data.

Note

This tutorial assumes you already know how to make generic plugins. If
in doubt, refer to the Making plugins page.

## The EditorNode3DGizmoPlugin

Regardless of the approach we choose, we will need to create a new
EditorNode3DGizmoPlugin. This will allow
us to set a name for the new gizmo type and define other behaviors such as whether
the gizmo can be hidden or not.

This would be a basic setup:

```gdscript
# my_custom_gizmo_plugin.gd
extends EditorNode3DGizmoPlugin
func _get_gizmo_name():
    return "CustomNode"
```

```gdscript
# MyCustomEditorPlugin.gd
@tool
extends EditorPlugin
const MyCustomGizmoPlugin = preload("res://addons/my-addon/my_custom_gizmo_plugin.gd")
var gizmo_plugin = MyCustomGizmoPlugin.new()
func _enter_tree():
    add_node_3d_gizmo_plugin(gizmo_plugin)
func _exit_tree():
    remove_node_3d_gizmo_plugin(gizmo_plugin)
```

For simple gizmos, inheriting EditorNode3DGizmoPlugin
is enough. If you want to store some per-gizmo data, you should go with the second approach.

## Simple approach

The first step is to, in our custom gizmo plugin, override the _has_gizmo()
method so that it returns true when the node parameter is of our target type.

```gdscript
# ...
func _has_gizmo(node):
    return node is MyCustomNode3D
# ...
```

Then we can override methods like _redraw()
or all the handle related ones.

```gdscript
# ...
func _init():
    create_material("main", Color(1, 0, 0))
    create_handle_material("handles")
func _redraw(gizmo):
    gizmo.clear()
    var node3d = gizmo.get_node_3d()
    var lines = PackedVector3Array()
    lines.push_back(Vector3(0, 1, 0))
    lines.push_back(Vector3(0, node3d.my_custom_value, 0))
    var handles = PackedVector3Array()
    handles.push_back(Vector3(0, 1, 0))
    handles.push_back(Vector3(0, node3d.my_custom_value, 0))
    gizmo.add_lines(lines, get_material("main", gizmo), false)
    gizmo.add_handles(handles, get_material("handles", gizmo), [])
# ...
```

Note that we created a material in the _init method, and retrieved it in the _redraw
method using get_material(). This
method retrieves one of the material's variants depending on the state of the gizmo
(selected and/or editable).

So the final plugin would look somewhat like this:

```gdscript
extends EditorNode3DGizmoPlugin
const MyCustomNode3D = preload("res://addons/my-addon/my_custom_node_3d.gd")
func _init():
    create_material("main", Color(1,0,0))
    create_handle_material("handles")
func _has_gizmo(node):
    return node is MyCustomNode3D
func _redraw(gizmo):
    gizmo.clear()
    var node3d = gizmo.get_node_3d()
    var lines = PackedVector3Array()
    lines.push_back(Vector3(0, 1, 0))
    lines.push_back(Vector3(0, node3d.my_custom_value, 0))
    var handles = PackedVector3Array()
    handles.push_back(Vector3(0, 1, 0))
    handles.push_back(Vector3(0, node3d.my_custom_value, 0))
    gizmo.add_lines(lines, get_material("main", gizmo), false)
    gizmo.add_handles(handles, get_material("handles", gizmo), [])
# You should implement the rest of handle-related callbacks
# (_get_handle_name(), _get_handle_value(), _commit_handle(), ...).
```

Note that we just added some handles in the _redraw method, but we still need to implement
the rest of handle-related callbacks in EditorNode3DGizmoPlugin
to get properly working handles.

## Alternative approach

In some cases we want to provide our own implementation of EditorNode3DGizmo,
maybe because we want to have some state stored in each gizmo or because we are porting
an old gizmo plugin and we don't want to go through the rewriting process.

In these cases all we need to do is, in our new gizmo plugin, override
_create_gizmo(), so it returns our custom gizmo implementation
for the Node3D nodes we want to target.

```gdscript
# my_custom_gizmo_plugin.gd
extends EditorNode3DGizmoPlugin
const MyCustomNode3D = preload("res://addons/my-addon/my_custom_node_3d.gd")
const MyCustomGizmo = preload("res://addons/my-addon/my_custom_gizmo.gd")
func _init():
    create_material("main", Color(1, 0, 0))
    create_handle_material("handles")
func _create_gizmo(node):
    if node is MyCustomNode3D:
        return MyCustomGizmo.new()
    else:
        return null
```

This way all the gizmo logic and drawing methods can be implemented in a new class extending
EditorNode3DGizmo, like so:

```gdscript
# my_custom_gizmo.gd
extends EditorNode3DGizmo
# You can store data in the gizmo itself (more useful when working with handles).
var gizmo_size = 3.0
func _redraw():
    clear()
    var node3d = get_node_3d()
    var lines = PackedVector3Array()
    lines.push_back(Vector3(0, 1, 0))
    lines.push_back(Vector3(gizmo_size, node3d.my_custom_value, 0))
    var handles = PackedVector3Array()
    handles.push_back(Vector3(0, 1, 0))
    handles.push_back(Vector3(gizmo_size, node3d.my_custom_value, 0))
    var material = get_plugin().get_material("main", self)
    add_lines(lines, material, false)
    var handles_material = get_plugin().get_material("handles", self)
    add_handles(handles, handles_material, [])
# You should implement the rest of handle-related callbacks
# (_get_handle_name(), _get_handle_value(), _commit_handle(), ...).
```

Note that we just added some handles in the _redraw method, but we still need to implement
the rest of handle-related callbacks in EditorNode3DGizmo
to get properly working handles.
# Inspector plugins

The inspector dock allows you to create custom widgets to edit properties
through plugins. This can be beneficial when working with custom datatypes and
resources, although you can use the feature to change the inspector widgets for
built-in types. You can design custom controls for specific properties, entire
objects, and even separate controls associated with particular datatypes.

This guide explains how to use the EditorInspectorPlugin and
EditorProperty classes to create a custom interface for integers,
replacing the default behavior with a button that generates random values
between 0 and 99.

![../../../_images/inspector_plugin_example.png](../../../_images/inspector_plugin_example.png)

The default behavior on the left and the end result on the right.

## Setting up your plugin

Create a new empty plugin to get started.

See also

See Making plugins guide to set up your new plugin.

Let's assume you've called your plugin folder my_inspector_plugin. If so,
you should end up with a new addons/my_inspector_plugin folder that contains
two files: plugin.cfg and plugin.gd.

As before, plugin.gd is a script extending EditorPlugin and you
need to introduce new code for its _enter_tree and _exit_tree methods.
To set up your inspector plugin, you must load its script, then create and add
the instance by calling add_inspector_plugin(). If the plugin is disabled,
you should remove the instance you have added by calling
remove_inspector_plugin().

Note

Here, you are loading a script and not a packed scene. Therefore you
should use new() instead of instantiate().

```
# plugin.gd
@tool
extends EditorPlugin
var plugin
func _enter_tree():
    plugin = preload("res://addons/my_inspector_plugin/my_inspector_plugin.gd").new()
    add_inspector_plugin(plugin)
func _exit_tree():
    remove_inspector_plugin(plugin)
```

```
// Plugin.cs
#if TOOLS
using Godot;
[Tool]
public partial class Plugin : EditorPlugin
{
    private MyInspectorPlugin _plugin;
    public override void _EnterTree()
    {
        _plugin = new MyInspectorPlugin();
        AddInspectorPlugin(_plugin);
    }
    public override void _ExitTree()
    {
        RemoveInspectorPlugin(_plugin);
    }
}
#endif
```

## Interacting with the inspector

To interact with the inspector dock, your my_inspector_plugin.gd script must
extend the EditorInspectorPlugin class. This class provides several
virtual methods that affect how the inspector handles properties.

To have any effect at all, the script must implement the _can_handle()
method. This function is called for each edited Object and must
return true if this plugin should handle the object or its properties.

Note

This includes any Resource attached to the object.

You can implement four other methods to add controls to the inspector at
specific positions. The _parse_begin() and _parse_end() methods are called
only once at the beginning and the end of parsing for each object, respectively.
They can add controls at the top or bottom of the inspector layout by calling
add_custom_control().

As the editor parses the object, it calls the _parse_category() and
_parse_property() methods. There, in addition to add_custom_control(),
you can call both add_property_editor() and
add_property_editor_for_multiple_properties(). Use these last two methods to
specifically add EditorProperty-based controls.

```
# my_inspector_plugin.gd
extends EditorInspectorPlugin
var RandomIntEditor = preload("res://addons/my_inspector_plugin/random_int_editor.gd")
func _can_handle(object):
    # We support all objects in this example.
    return true
func _parse_property(object, type, name, hint_type, hint_string, usage_flags, wide):
    # We handle properties of type integer.
    if type == TYPE_INT:
        # Create an instance of the custom property editor and register
        # it to a specific property path.
        add_property_editor(name, RandomIntEditor.new())
        # Inform the editor to remove the default property editor for
        # this property type.
        return true
    else:
        return false
```

```
// MyInspectorPlugin.cs
#if TOOLS
using Godot;
public partial class MyInspectorPlugin : EditorInspectorPlugin
{
    public override bool _CanHandle(GodotObject @object)
    {
        // We support all objects in this example.
        return true;
    }
    public override bool _ParseProperty(GodotObject @object, Variant.Type type,
        string name, PropertyHint hintType, string hintString,
        PropertyUsageFlags usageFlags, bool wide)
    {
        // We handle properties of type integer.
        if (type == Variant.Type.Int)
        {
            // Create an instance of the custom property editor and register
            // it to a specific property path.
            AddPropertyEditor(name, new RandomIntEditor());
            // Inform the editor to remove the default property editor for
            // this property type.
            return true;
        }
        return false;
    }
}
#endif
```

## Adding an interface to edit properties

The EditorProperty class is a special type of Control
that can interact with the inspector dock's edited objects. It doesn't display
anything but can house any other control nodes, including complex scenes.

There are three essential parts to the script extending
EditorProperty:

1. You must define the _init() method to set up the control nodes'
structure.
2. You should implement the _update_property() to handle changes to the data
from the outside.
3. A signal must be emitted at some point to inform the inspector that the
control has changed the property using emit_changed.

You can display your custom widget in two ways. Use just the default add_child()
method to display it to the right of the property name, and use add_child()
followed by set_bottom_editor() to position it below the name.

```
# random_int_editor.gd
extends EditorProperty
# The main control for editing the property.
var property_control = Button.new()
# An internal value of the property.
var current_value = 0
# A guard against internal changes when the property is updated.
var updating = false
func _init():
    # Add the control as a direct child of EditorProperty node.
    add_child(property_control)
    # Make sure the control is able to retain the focus.
    add_focusable(property_control)
    # Setup the initial state and connect to the signal to track changes.
    refresh_control_text()
    property_control.pressed.connect(_on_button_pressed)
func _on_button_pressed():
    # Ignore the signal if the property is currently being updated.
    if (updating):
        return
    # Generate a new random integer between 0 and 99.
    current_value = randi() % 100
    refresh_control_text()
    emit_changed(get_edited_property(), current_value)
func _update_property():
    # Read the current value from the property.
    var new_value = get_edited_object()[get_edited_property()]
    if (new_value == current_value):
        return
    # Update the control with the new value.
    updating = true
    current_value = new_value
    refresh_control_text()
    updating = false
func refresh_control_text():
    property_control.text = "Value: " + str(current_value)
```

```
// RandomIntEditor.cs
#if TOOLS
using Godot;
public partial class RandomIntEditor : EditorProperty
{
    // The main control for editing the property.
    private Button _propertyControl = new Button();
    // An internal value of the property.
    private int _currentValue = 0;
    // A guard against internal changes when the property is updated.
    private bool _updating = false;
    public RandomIntEditor()
    {
        // Add the control as a direct child of EditorProperty node.
        AddChild(_propertyControl);
        // Make sure the control is able to retain the focus.
        AddFocusable(_propertyControl);
        // Setup the initial state and connect to the signal to track changes.
        RefreshControlText();
        _propertyControl.Pressed += OnButtonPressed;
    }
    private void OnButtonPressed()
    {
        // Ignore the signal if the property is currently being updated.
        if (_updating)
        {
            return;
        }
        // Generate a new random integer between 0 and 99.
        _currentValue = (int)GD.Randi() % 100;
        RefreshControlText();
        EmitChanged(GetEditedProperty(), _currentValue);
    }
    public override void _UpdateProperty()
    {
        // Read the current value from the property.
        var newValue = (int)GetEditedObject().Get(GetEditedProperty());
        if (newValue == _currentValue)
        {
            return;
        }
        // Update the control with the new value.
        _updating = true;
        _currentValue = newValue;
        RefreshControlText();
        _updating = false;
    }
    private void RefreshControlText()
    {
        _propertyControl.Text = $"Value: {_currentValue}";
    }
}
#endif
```

Using the example code above you should be able to make a custom widget that
replaces the default SpinBox control for integers with a
Button that generates random values.
# Visual Shader plugins

Visual Shader plugins are used to create custom VisualShader nodes
in GDScript.

The creation process is different from usual editor plugins. You do not need to
create a plugin.cfg file to register it; instead, create and save a script
file and it will be ready to use, provided the custom node is registered with
class_name.

This short tutorial will explain how to make a Perlin-3D noise node (original
code from this GPU noise shaders plugin [https://github.com/curly-brace/Godot-3.0-Noise-Shaders/blob/master/assets/gpu_noise_shaders/classic_perlin3d.tres].

Create a Sprite2D and assign a ShaderMaterial to its material slot:

![../../../_images/visual_shader_plugins_start.png](../../../_images/visual_shader_plugins_start.png)

Assign VisualShader to the shader slot of the material:

![../../../_images/visual_shader_plugins_start2.png](../../../_images/visual_shader_plugins_start2.png)

Don't forget to change its mode to "CanvasItem" (if you are using a Sprite2D):

![../../../_images/visual_shader_plugins_start3.png](../../../_images/visual_shader_plugins_start3.png)

Create a script which derives from VisualShaderNodeCustom. This is
all you need to initialize your plugin.

```gdscript
# perlin_noise_3d.gd
@tool
extends VisualShaderNodeCustom
class_name VisualShaderNodePerlinNoise3D
func _get_name():
    # This must be a valid identifier and should follow PascalCase naming conventions.
    # The name must start with a letter, and spaces in the name are *not* allowed.
    return "PerlinNoise3D"
func _get_category():
    # This must be a valid identifier and should follow PascalCase naming conventions.
    # The category must start with a letter, and spaces in the category are *not* allowed.
    return "MyShaderNodes"
func _get_description():
    return "Classic Perlin-Noise-3D function (by Curly-Brace)"
func _init():
    set_input_port_default_value(2, 0.0)
func _get_return_icon_type():
    return VisualShaderNode.PORT_TYPE_SCALAR
func _get_input_port_count():
    return 4
func _get_input_port_name(port):
    match port:
        0:
            return "uv"
        1:
            return "offset"
        2:
            return "scale"
        3:
            return "time"
func _get_input_port_type(port):
    match port:
        0:
            return VisualShaderNode.PORT_TYPE_VECTOR_3D
        1:
            return VisualShaderNode.PORT_TYPE_VECTOR_3D
        2:
            return VisualShaderNode.PORT_TYPE_SCALAR
        3:
            return VisualShaderNode.PORT_TYPE_SCALAR
func _get_output_port_count():
    return 1
func _get_output_port_name(port):
    return "result"
func _get_output_port_type(port):
    return VisualShaderNode.PORT_TYPE_SCALAR
func _get_global_code(mode):
    return """
        vec3 mod289_3(vec3 x) {
            return x - floor(x * (1.0 / 289.0)) * 289.0;
        }
        vec4 mod289_4(vec4 x) {
            return x - floor(x * (1.0 / 289.0)) * 289.0;
        }
        vec4 permute(vec4 x) {
            return mod289_4(((x * 34.0) + 1.0) * x);
        }
        vec4 taylorInvSqrt(vec4 r) {
            return 1.79284291400159 - 0.85373472095314 * r;
        }
        vec3 fade(vec3 t) {
            return t * t * t * (t * (t * 6.0 - 15.0) + 10.0);
        }
        // Classic Perlin noise.
        float cnoise(vec3 P) {
            vec3 Pi0 = floor(P); // Integer part for indexing.
            vec3 Pi1 = Pi0 + vec3(1.0); // Integer part + 1.
            Pi0 = mod289_3(Pi0);
            Pi1 = mod289_3(Pi1);
            vec3 Pf0 = fract(P); // Fractional part for interpolation.
            vec3 Pf1 = Pf0 - vec3(1.0); // Fractional part - 1.0.
            vec4 ix = vec4(Pi0.x, Pi1.x, Pi0.x, Pi1.x);
            vec4 iy = vec4(Pi0.yy, Pi1.yy);
            vec4 iz0 = vec4(Pi0.z);
            vec4 iz1 = vec4(Pi1.z);
            vec4 ixy = permute(permute(ix) + iy);
            vec4 ixy0 = permute(ixy + iz0);
            vec4 ixy1 = permute(ixy + iz1);
            vec4 gx0 = ixy0 * (1.0 / 7.0);
            vec4 gy0 = fract(floor(gx0) * (1.0 / 7.0)) - 0.5;
            gx0 = fract(gx0);
            vec4 gz0 = vec4(0.5) - abs(gx0) - abs(gy0);
            vec4 sz0 = step(gz0, vec4(0.0));
            gx0 -= sz0 * (step(0.0, gx0) - 0.5);
            gy0 -= sz0 * (step(0.0, gy0) - 0.5);
            vec4 gx1 = ixy1 * (1.0 / 7.0);
            vec4 gy1 = fract(floor(gx1) * (1.0 / 7.0)) - 0.5;
            gx1 = fract(gx1);
            vec4 gz1 = vec4(0.5) - abs(gx1) - abs(gy1);
            vec4 sz1 = step(gz1, vec4(0.0));
            gx1 -= sz1 * (step(0.0, gx1) - 0.5);
            gy1 -= sz1 * (step(0.0, gy1) - 0.5);
            vec3 g000 = vec3(gx0.x, gy0.x, gz0.x);
            vec3 g100 = vec3(gx0.y, gy0.y, gz0.y);
            vec3 g010 = vec3(gx0.z, gy0.z, gz0.z);
            vec3 g110 = vec3(gx0.w, gy0.w, gz0.w);
            vec3 g001 = vec3(gx1.x, gy1.x, gz1.x);
            vec3 g101 = vec3(gx1.y, gy1.y, gz1.y);
            vec3 g011 = vec3(gx1.z, gy1.z, gz1.z);
            vec3 g111 = vec3(gx1.w, gy1.w, gz1.w);
            vec4 norm0 = taylorInvSqrt(vec4(dot(g000, g000), dot(g010, g010), dot(g100, g100), dot(g110, g110)));
            g000 *= norm0.x;
            g010 *= norm0.y;
            g100 *= norm0.z;
            g110 *= norm0.w;
            vec4 norm1 = taylorInvSqrt(vec4(dot(g001, g001), dot(g011, g011), dot(g101, g101), dot(g111, g111)));
            g001 *= norm1.x;
            g011 *= norm1.y;
            g101 *= norm1.z;
            g111 *= norm1.w;
            float n000 = dot(g000, Pf0);
            float n100 = dot(g100, vec3(Pf1.x, Pf0.yz));
            float n010 = dot(g010, vec3(Pf0.x, Pf1.y, Pf0.z));
            float n110 = dot(g110, vec3(Pf1.xy, Pf0.z));
            float n001 = dot(g001, vec3(Pf0.xy, Pf1.z));
            float n101 = dot(g101, vec3(Pf1.x, Pf0.y, Pf1.z));
            float n011 = dot(g011, vec3(Pf0.x, Pf1.yz));
            float n111 = dot(g111, Pf1);
            vec3 fade_xyz = fade(Pf0);
            vec4 n_z = mix(vec4(n000, n100, n010, n110), vec4(n001, n101, n011, n111), fade_xyz.z);
            vec2 n_yz = mix(n_z.xy, n_z.zw, fade_xyz.y);
            float n_xyz = mix(n_yz.x, n_yz.y, fade_xyz.x);
            return 2.2 * n_xyz;
        }
    """
func _get_code(input_vars, output_vars, mode, type):
    return output_vars[0] + " = cnoise(vec3((%s.xy + %s.xy) * %s, %s)) * 0.5 + 0.5;" % [input_vars[0], input_vars[1], input_vars[2], input_vars[3]]
```

Save it and open the Visual Shader. You should see your new node type within the member's dialog under the Addons category (if you can't see your new node, try restarting the editor):

![../../../_images/visual_shader_plugins_result1.png](../../../_images/visual_shader_plugins_result1.png)

Place it on a graph and connect the required ports:

![../../../_images/visual_shader_plugins_result2.png](../../../_images/visual_shader_plugins_result2.png)

That is everything you need to do, as you can see it is easy to create your own custom VisualShader nodes!
# Running code in the editor

## What is @tool?

@tool is a powerful line of code that, when added at the top of your script,
makes it execute in the editor. You can also decide which parts of the script
execute in the editor, which in game, and which in both.

You can use it for doing many things, but it is mostly useful in level design
for visually presenting things that are hard to predict ourselves. Here are some
use cases:

- If you have a cannon that shoots cannonballs affected by physics (gravity),
you can draw the cannonball's trajectory in the editor, making level design a
lot easier.
- If you have jumppads with varying jump heights, you can draw the maximum jump
height a player would reach if it jumped on one, also making level design
easier.
- If your player doesn't use a sprite, but draws itself using code, you can make
that drawing code execute in the editor to see your player.

Danger

@tool scripts run inside the editor, and let you access the scene tree
of the currently edited scene. This is a powerful feature which also comes
with caveats, as the editor does not include protections for potential
misuse of @tool scripts.
Be extremely cautious when manipulating the scene tree, especially via
Node.queue_free, as it can cause
crashes if you free a node while the editor runs logic involving it.

## How to use @tool

To turn a script into a tool, add the @tool annotation at the top of your code.

To check if you are currently in the editor, use: Engine.is_editor_hint().

For example, if you want to execute some code only in the editor, use:

```
if Engine.is_editor_hint():
    # Code to execute when in editor.
```

```
if (Engine.IsEditorHint())
{
    // Code to execute when in editor.
}
```

On the other hand, if you want to execute code only in game, simply negate the
same statement:

```
if not Engine.is_editor_hint():
    # Code to execute when in game.
```

```
if (!Engine.IsEditorHint())
{
    // Code to execute when in game.
}
```

Pieces of code that do not have either of the 2 conditions above will run both
in-editor and in-game.

Here is how a _process() function might look for you:

```
func _process(delta):
    if Engine.is_editor_hint():
        # Code to execute in editor.
    if not Engine.is_editor_hint():
        # Code to execute in game.
    # Code to execute both in editor and in game.
```

```
public override void _Process(double delta)
{
    if (Engine.IsEditorHint())
    {
        // Code to execute in editor.
    }
    if (!Engine.IsEditorHint())
    {
        // Code to execute in game.
    }
    // Code to execute both in editor and in game.
}
```

## Important information

The general rule is that any other GDScript that your tool script uses must
*also* be a tool. The editor is not able to construct instances from GDScript
files without @tool, which means you cannot call methods or reference member
variables from them otherwise. However, since static methods, constants and
enums can be used without creating an instance, it is possible to call them or
reference them from a @tool script onto other non-tool scripts. One exception to
this are static variables.
If you try to read a static variable's value in a script that does not have
@tool, it will always return null but won't print a warning or error
when doing so. This restriction does not apply to static methods, which can be
called regardless of whether the target script is in tool mode.

Extending a @tool script does not automatically make the extending script
a @tool. Omitting @tool from the extending script will disable tool
behavior from the super class. Therefore, the extending script should also
specify the @tool annotation.

Modifications in the editor are permanent, with no undo/redo possible. For
example, in the next section when we remove the script, the node will keep its
rotation. Be careful to avoid making unwanted modifications. Consider setting up
version control to avoid losing work in
case you make a mistake.

## Debugging

While the debugger and breakpoints cannot be used directly with tool scripts, it is possible
to launch a new instance of the editor and debug from there. To do this, navigate to
Debug > Customize Run Instances... and specify --editor in Main Run Args.

See Overview of debugging tools for more information.

Additionally, you can use print statements to display the contents of variables instead.

## Try @tool out

Add a Sprite2D node to your scene and set the texture to Godot icon. Attach
and open a script, and change it to this:

```
@tool
extends Sprite2D
func _process(delta):
    rotation += PI * delta
```

```
using Godot;
[Tool]
public partial class MySprite : Sprite2D
{
    public override void _Process(double delta)
    {
        Rotation += Mathf.Pi * (float)delta;
    }
}
```

Save the script and return to the editor. You should now see your object rotate.
If you run the game, it will also rotate.

Warning

You may need to restart the editor. This is a known bug found in all Godot 4 versions:
GH-66381 [https://github.com/godotengine/godot/issues/66381].

![../../_images/rotating_in_editor.gif](../../_images/rotating_in_editor.gif)

Note

If you don't see the changes, reload the scene (close it and open it again).

Now let's choose which code runs when. Modify your _process() function to
look like this:

```
func _process(delta):
    if Engine.is_editor_hint():
        rotation += PI * delta
    else:
        rotation -= PI * delta
```

```
public override void _Process(double delta)
{
    if (Engine.IsEditorHint())
    {
        Rotation += Mathf.Pi * (float)delta;
    }
    else
    {
        Rotation -= Mathf.Pi * (float)delta;
    }
}
```

Save the script. Now the object will spin clockwise in the editor, but if you
run the game, it will spin counter-clockwise.

## Editing variables

Add and export a variable speed to the script. To update the speed and also reset the rotation
angle add a setter set(new_speed) which is executed with the input from the inspector. Modify
_process() to include the rotation speed.

```
@tool
extends Sprite2D
@export var speed = 1:
    # Update speed and reset the rotation.
    set(new_speed):
        speed = new_speed
        rotation = 0
func _process(delta):
    rotation += PI * delta * speed
```

```
using Godot;
[Tool]
public partial class MySprite : Sprite2D
{
    private float _speed = 1;
    [Export]
    public float Speed
    {
        get => _speed;
        set
        {
            // Update speed and reset the rotation.
            _speed = value;
            Rotation = 0;
        }
    }
    public override void _Process(double delta)
    {
        Rotation += Mathf.Pi * (float)delta * _speed;
    }
}
```

Note

Code from other nodes doesn't run in the editor. Your access to other nodes
is limited. You can access the tree and nodes, and their default properties,
but you can't access user variables. If you want to do so, other nodes have
to run in the editor too.

## Getting notified when arrays or dictionaries change

You can use an Array or Dictionary as an @export variable. In a @tool
script, you can react to any changes to that collection by using a setter.
Normally, at runtime, such a setter is only called when you assign to the
variable, but when you modify an Array or Dictionary in the inspector, the
setter will also be called.

```
@tool
class_name MyTool
extends Node
@export var my_array = []:
    set(new_array):
        my_array = new_array
        print("My array just changed!")
@export var my_dictionary = {}:
    set(new_dictionary):
        my_dictionary = new_dictionary
        print("My dictionary just changed!")
```

```
using Godot;
[Tool]
public partial class MyTool : Node
{
    private Array _myArray = new();
    private Dictionary _myDictionary = new();
    [Export]
    public Array MyArray
    {
        get => _myArray;
        set
        {
            _myArray = value;
            GD.Print("My array just changed!");
        }
    }
    [Export]
    public Dictionary MyDictionary
    {
        get => _myDictionary;
        set
        {
            _myDictionary = value;
            GD.Print("My dictionary just changed!");
        }
    }
}
```

## Getting notified when resources change

Sometimes you want your tool to use a resource. However, when you change a
property of that resource in the editor, the set() method of your tool will
not be called.

```
@tool
class_name MyTool
extends Node
@export var resource: MyResource:
    set(new_resource):
        resource = new_resource
        _on_resource_set()
# This will only be called when you create, delete, or paste a resource.
# You will not get an update when tweaking properties of it.
func _on_resource_set():
    print("My resource was set!")
```

```
using Godot;
[Tool]
public partial class MyTool : Node
{
    private MyResource _resource;
    [Export]
    public MyResource Resource
    {
        get => _resource;
        set
        {
            _resource = value;
            OnResourceSet();
        }
    }
    // This will only be called when you create, delete, or paste a resource.
    // You will not get an update when tweaking properties of it.
    private void OnResourceSet()
    {
        GD.Print("My resource was set!");
    }
}
```

To get around this problem you first have to make your resource a tool and make it
emit the changed signal whenever a property is set:

```
# Make Your Resource a tool.
@tool
class_name MyResource
extends Resource
@export var property = 1:
    set(new_setting):
        property = new_setting
        # Emit a signal when the property is changed.
        changed.emit()
```

```
using Godot;
[Tool]
public partial class MyResource : Resource
{
    private float _property = 1;
    [Export]
    public float Property
    {
        get => _property;
        set
        {
            _property = value;
            // Emit a signal when the property is changed.
            EmitChanged();
        }
    }
}
```

You then want to connect the signal when a new resource is set:

```
@tool
class_name MyTool
extends Node
@export var resource: MyResource:
    set(new_resource):
        resource = new_resource
        # Connect the changed signal as soon as a new resource is being added.
        if resource != null:
            resource.changed.connect(_on_resource_changed)
func _on_resource_changed():
    print("My resource just changed!")
```

```
using Godot;
[Tool]
public partial class MyTool : Node
{
    private MyResource _resource;
    [Export]
    public MyResource Resource
    {
        get => _resource;
        set
        {
            _resource = value;
            // Connect the changed signal as soon as a new resource is being added.
            if (_resource != null)
            {
                _resource.Changed += OnResourceChanged;
            }
        }
    }
    private void OnResourceChanged()
    {
        GD.Print("My resource just changed!");
    }
}
```

Lastly, remember to disconnect the signal as the old resource being used and changed somewhere else
would cause unneeded updates.

```
@export var resource: MyResource:
    set(new_resource):
        # Disconnect the signal if the previous resource was not null.
        if resource != null:
            resource.changed.disconnect(_on_resource_changed)
        resource = new_resource
        if resource != null:
            resource.changed.connect(_on_resource_changed)
```

```
[Export]
public MyResource Resource
{
    get => _resource;
    set
    {
        // Disconnect the signal if the previous resource was not null.
        if (_resource != null)
        {
            _resource.Changed -= OnResourceChanged;
        }
        _resource = value;
        if (_resource != null)
        {
            _resource.Changed += OnResourceChanged;
        }
    }
}
```

## Reporting node configuration warnings

Godot uses a node configuration warning system to warn users about incorrectly
configured nodes. When a node isn't configured correctly, a yellow warning sign
appears next to the node's name in the Scene dock. When you hover or click on
the icon, a warning message pops up. You can use this feature in your scripts to
help you and your team avoid mistakes when setting up scenes.

When using node configuration warnings, when any value that should affect or
remove the warning changes, you need to call
update_configuration_warnings .
By default, the warning only updates when closing and reopening the scene.

```
# Use setters to update the configuration warning automatically.
@export var title = "":
    set(p_title):
        if p_title != title:
            title = p_title
            update_configuration_warnings()
@export var description = "":
    set(p_description):
        if p_description != description:
            description = p_description
            update_configuration_warnings()
func _get_configuration_warnings():
    var warnings = []
    if title == "":
        warnings.append("Please set `title` to a non-empty value.")
    if description.length() >= 100:
        warnings.append("`description` should be less than 100 characters long.")
    # Returning an empty array means "no warning".
    return warnings
```

## Running one-off scripts using EditorScript

Sometimes, you need to run code just one time to automate a certain task that is
not available in the editor out of the box. Some examples might be:

- Use as a playground for GDScript or C# scripting without having to run a project.
print() output is displayed in the editor Output panel.
- Scale all light nodes in the currently edited scene, as you noticed your level
ends up looking too dark or too bright after placing lights where desired.
- Replace nodes that were copy-pasted with scene instances to make them easier
to modify later.

This is available in Godot by extending EditorScript in a script.
This provides a way to run individual scripts in the editor without having to
create an editor plugin.

To create an EditorScript, right-click a folder or empty space in the FileSystem
dock then choose New > Script.... In the script creation dialog, click the
tree icon to choose an object to extend from (or enter EditorScript directly
in the field on the left, though note this is case-sensitive):

![Creating an editor script in the script editor creation dialog](../../_images/running_code_in_the_editor_creating_editor_script.png)

Creating an editor script in the script editor creation dialog

This will automatically select a script template that is suited for
EditorScripts, with a _run() method already inserted:

```
@tool
extends EditorScript
# Called when the script is executed (using File -> Run in Script Editor).
func _run():
    pass
```

```
using Godot;
[Tool]
public partial class MyEditorScript : EditorScript
{
    // Called when the script is executed (right-click on Script -> Run in FileSystem dock).
    public override void _Run()
    {
        // ...
    }
}
```

This _run() method is executed when you use any of the 4 approaches that can be
used to run an EditorScript:

- Use File > Run at the top of the script editor with the EditorScript
being the current tab.
- Press the keyboard shortcut Ctrl + Shift + X while the EditorScript is
the current tab. This keyboard shortcut is only effective when focused on the
script editor.
- Right-click the script in the FileSystem dock and choose Run.
- Add a class_name  at the top of the script, bring up the command
palette by pressing Ctrl + Shift + P, and enter the class name to run
it. The entry will be named according to the class name, with automatic
capitalization applied.

Scripts that extend EditorScript must be @tool scripts to function.

Note

EditorScripts can only be run from the Godot script editor. If you are using
an external editor, use one of the last two approaches to run the script.

Note

C# EditorScripts cannot be run from the script editor as it only supports
GDScript. Please refer to the above alternative approaches to run custom C#
EditorScripts.

Keep in mind C# tool scripts will only appear in the command palette when
denoted by the GlobalClass
attribute.

Danger

EditorScripts have no undo/redo functionality, so make sure to save your
scene before running one if the script is designed to modify any data.

To access nodes in the currently edited scene, use the
EditorInterface.get_edited_scene_root()
method which returns the root Node of the currently edited scene. Here's an
example that recursively gets all nodes in the currently edited scene and
doubles the range of all OmniLight3D nodes:

```
@tool
# Thanks to the class name, we can run this script by bringing up
# the command palette and searching "Scale Omni Lights".
class_name ScaleOmniLights
extends EditorScript
func _run():
    for node in EditorInterface.get_edited_scene_root().find_children("", "OmniLight3D"):
        # Don't operate on instanced subscene children, as changes are lost
        # when reloading the scene.
        # See the "Instancing scenes" section below for a description of `owner`.
        var is_instanced_subscene_child = node != get_scene() and node.owner != get_scene()
        if not is_instanced_subscene_child:
            node.omni_range *= 2.0
            EditorInterface.mark_scene_as_unsaved()
```

```
using Godot;
[GlobalClass, Tool]
// Thanks to the GlobalClass attribute, we can run this script by bringing up
// the command palette and searching "Scale Omni Lights".
public partial class ScaleOmniLights : EditorScript
{
    public override void _Run()
    {
        var sceneNode = EditorInterface.Singleton.GetEditedSceneRoot();
        foreach (OmniLight3D node in sceneNode.FindChildren("", "OmniLight3D"))
        {
            // Don't operate on instanced subscene children, as changes are lost
            // when reloading the scene.
            // See the "Instancing scenes" section below for a description of `owner`.
            var isInstancedSubsceneChild = node != sceneNode && node.Owner != sceneNode;
            if (!isInstancedSubsceneChild)
            {
                node.OmniRange *= 2.0f;
                EditorInterface.Singleton.MarkSceneAsUnsaved();
            }
        }
    }
}
```

In the above example, we also call
EditorScript.mark_scene_as_unsaved()
after any modification that affects the scene's state. This allows the editor to
display the scene as "unsaved" (i.e. with an asterisk next to the name). This way,
you also get a confirmation when trying to close the scene with unsaved changes.

Tip

You can change the currently edited scene at the top of the editor even
while the Script view is open. This will affect the return value of
EditorInterface.get_edited_scene_root,
so make sure you've selected the scene you intend to iterate upon before
running the script.

## Instancing scenes

You can instantiate packed scenes normally and add them to the scene currently
opened in the editor. By default, nodes or scenes added with
Node.add_child(node) are not visible
in the Scene tree dock and are not persisted to disk. If you wish the node
or scene to be visible in the scene tree dock and persisted to disk when saving
the scene, you need to set the child node's owner
property to the currently edited scene root.

If you are using @tool:

```
func _ready():
    var node = Node3D.new()
    add_child(node) # Parent could be any node in the scene
    # The line below is required to make the node visible in the Scene tree dock
    # and persist changes made by the tool script to the saved scene file.
    node.owner = get_tree().edited_scene_root
```

```
public override void _Ready()
{
    var node = new Node3D();
    AddChild(node); // Parent could be any node in the scene
    // The line below is required to make the node visible in the Scene tree dock
    // and persist changes made by the tool script to the saved scene file.
    node.Owner = GetTree().EditedSceneRoot;
}
```

If you are using EditorScript:

```
func _run():
    # `parent` could be any node in the scene.
    var parent = get_scene().get_node("Parent")
    var node = Node3D.new()
    parent.add_child(node)
    # The line below is required to make the node visible in the Scene tree dock
    # and persist changes made by the tool script to the saved scene file.
    node.owner = get_scene()
```

```
public override void _Run()
{
    // `parent` could be any node in the scene.
    var parent = GetScene().GetNode("Parent");
    var node = new Node3D();
    parent.AddChild(node);
    // The line below is required to make the node visible in the Scene tree dock
    // and persist changes made by the tool script to the saved scene file.
    node.Owner = GetScene();
}
```

Note

Changes made by tool scripts and EditorScript (such as adding nodes or modifying properties)
do not automatically mark the scene as unsaved. To show the asterisk (*)
and prevent accidental data loss, call
EditorInterface.mark_scene_as_unsaved()
after modifications, or use EditorUndoRedoManager for undo support.

Warning

Using @tool improperly can yield many errors. It is advised to first
write the code how you want it, and only then add the @tool annotation to
the top. Also, make sure to separate code that runs in-editor from code that
runs in-game. This way, you can find bugs more easily.
