# Using the Project Manager

When you launch Godot, the first window you see is the Project Manager. It lets
you create, remove, import, or play game projects:

![../../_images/editor_ui_intro_project_manager_01.png](../../_images/editor_ui_intro_project_manager_01.png)

To change the editors language click on the Settings Button in the top right
corner:

![../../_images/editor_ui_intro_project_manager_02.png](../../_images/editor_ui_intro_project_manager_02.png)

In Project Manager Settings, you can change the interface language from the language
dropdown menu, which is the system default language by default.

You can also change the theme and color preset of the editor,
the display scale for different interface
element sizes, and the availability of online functionality using network mode.
If network mode is online, Godot will also check and inform you about new versions of Godot.

The directory naming convention can also be changed to replace spaces according to the chosen format
when creating folders automatically.

![../../_images/editor_ui_intro_project_manager_10.png](../../_images/editor_ui_intro_project_manager_10.png)

## Creating and importing projects

To create a new project:

1. Click the Create button on the top-left of the window.
2. Give the project a name, then open the file browser using the Browse button,
and choose an empty folder on your computer to save the files. Alternatively,
you can enable Create Folder option to automatically create a new sub-folder
with the project name, following the directory naming convention set in the
settings. An empty folder will show a green tick on the right.
3. Select one of the renderers (this can also be changed later).
4. Click the Create button to create the project folder and open it in the editor.

![../../_images/editor_ui_intro_project_manager_04.png](../../_images/editor_ui_intro_project_manager_04.png)

Note

You can optionally choose a version control system. Currently, only
git [https://git-scm.com] is supported and it needs the Godot Git Plugin to be installed,
either manually or using the Asset Library. To learn more about the Godot Git Plugin, see its wiki [https://github.com/godotengine/godot-git-plugin/wiki].

### Using the file browser

From the Create New Project window, click the Browse button to open
Godot's file browser. You can pick a location or type the folder's path in the
Path field, after choosing a drive.

Left of the path field on the top row contains arrows to navigate backward and forward through the last
visited locations.
The up arrow navigates to parent folder.
On the right side of the path field, there are buttons to refresh the current folder's contents,
favorite/unfavorite the current folder, and show/hide hidden folders.

Next, the buttons to switch the display type of the folders and files between grid view and list view
are seen.

The last button on the right will create a new folder.

Favorited folders will be displayed on the left side under the Favorites section. You can sort the
favorites using the up and down buttons in this section.
Last chosen folders will be listed under the Recent list.

![../../_images/editor_ui_intro_project_manager_05.png](../../_images/editor_ui_intro_project_manager_05.png)

## Opening and importing projects

The next time you open the Project Manager, you'll see your new project in the
list. Double click on it to open it in the editor.

![../../_images/editor_ui_intro_project_manager_06.png](../../_images/editor_ui_intro_project_manager_06.png)

You can similarly import existing projects using the Import button. Locate the
folder that contains the project or the project.godot file to import and
edit it.

![../../_images/editor_ui_intro_project_manager_08.png](../../_images/editor_ui_intro_project_manager_08.png)

Alternatively, it is possible to choose a zip file to be automatically extracted by Godot.

When the folder path is correct, you'll see a green checkmark.

![../../_images/editor_ui_intro_project_manager_09.png](../../_images/editor_ui_intro_project_manager_09.png)

## Downloading demos and templates

From the Asset Library tab you can download open source project
templates and demos from the Asset Library to help
you get started faster.

The first time you open this tab you'll notice that it's asking you to go online.
For privacy reasons the project manager, and Godot editor, can't access the internet
by default. To enable accessing the internet click the Go Online button. This will
also allow project manager to notify you about updates. If you wish to turn this off
in the future go into project manager settings and change Network Mode to "Offline"

Now that Godot is connected to the internet you can download a demo or template, to
do this:

1. Click on its title.
2. On the page that opens, click the download button.
3. Once it finished downloading, click install and choose where you want to save
the project.

![../../_images/editor_ui_intro_project_manager_03.png](../../_images/editor_ui_intro_project_manager_03.png)

## Managing projects with tags

For users with a lot of projects on one PC it can be a lot to keep track of. To aid
in this Godot allows you to create project tags. To add a tag to a project click on the
project in the project manager, then click on the Manage Tags button

![../../_images/editor_ui_intro_project_manager_11.png](../../_images/editor_ui_intro_project_manager_11.png)

This will open up the manage project tags window. To add a tag click the plus button.

![../../_images/editor_ui_intro_project_manager_12.png](../../_images/editor_ui_intro_project_manager_12.png)

Type out the tag name, and click OK. Your project will now have a tag added to it.
These tags can be used for any other project in your project manager.

To show projects with a specific tag only, you can click on the tags or write tag:
and type the tag you would like to search for in the filter bar. To limit the results
using multiple tags, you can click on another tag or add tag: after
a space and type another tag in the filter bar.

In addition, tags will stay with projects. So if you tag your project, send it to
another machine, and import it into the project manager you will see the tags
you created.

To remove a tag from your project manager it must be removed from all the projects it's
used by. Once that's done close the project manager, open it up again, and the tag should
be gone.

## Recovery Mode

If a project is immediately crashing on startup, or crashing frequently during
editing it can be opened in recovery mode, to attempt to make it more stable
while looking for the source of the crashing to fix it.

Usually a project should open in recovery mode automatically when you re-open it
after a crash. If it doesn't you can manually open recovery mode by selecting the
project in the project manager, to do that select the project from your list of
projects, click the dropdown button next to the edit node, and select Edit in
recovery mode.

![../../_images/editor_ui_intro_project_manager_13.png](../../_images/editor_ui_intro_project_manager_13.png)

While in recovery mode the following are disabled:

- Tool scripts
- Editor plugins
- GDExtension addons
- Automatic scene restoring
- Running the project

It is recommended that you backup your project before editing it in recovery
mode.
# Inspector Dock

The Inspector dock lists all properties of an object, resource, or node.
It will update the list of the properties as you select a different node from the
Scene Tree dock, or if you use Open command from the FileSystem's context menu.

![../../_images/inspector_overview.png](../../_images/inspector_overview.png)

This page explains how the Inspector dock works in-depth. You will learn how to edit
properties, fold and unfold areas, use the search bar, and more.

## Usage

If the inspector dock is visible, clicking on a node in the scene tree will automatically
display its properties.
If it is not visible, you can show it by navigating to
Editor > Editor Docks > Inspector.

At the top of the dock are the file and navigation buttons.

![../../_images/inspector_top_buttons.png](../../_images/inspector_top_buttons.png)

From left to right:

- Opens a new window to select and create a resource in the memory and edit it.
- Opens a resource from the FileSystem to edit.
- Saves the currently edited resource to disk.
- Provides options to:

Edit Resource from Clipboard by pasting the copied resource.
Copy Resource to clipboard.
Show in FileSystem if the resource is already saved.
Make Resource Built-In to work in a built-in resource, not the one from the disk.
  - Edit Resource from Clipboard by pasting the copied resource.
  - Copy Resource to clipboard.
  - Show in FileSystem if the resource is already saved.
  - Make Resource Built-In to work in a built-in resource, not the one from the disk.

- The "<" and ">" arrows let you navigate through your edited object history.
- The button next to them opens the history list for a quicker navigation. If you created multiple
resources in the memory, you will also see them here.

Below, you can find the selected node's icon, its name, and the quick button to open
its documentation on the right side.
Clicking on the node's name itself will list the sub-resources of this node if there are any.

Then comes the search bar. Type anything in it to filter displayed properties.
Delete the text to clear the search.
This search is case insensitive and also searches letter by letter as you type.
For instance, if you type vsb, one of the results you see will be
Visibility property as this property contains all of these letters.

Before discussing the tool button next to the filter bar, it is worth mentioning
what you actually see below it and how it is structured.

![../../_images/inspector_dock_overlay.png](../../_images/inspector_dock_overlay.png)

Properties are grouped inside their respective classes as sections.
You can expand each section to view the related properties.

You can also open the documentation of each class by right-clicking on a class
and selecting Open Documentation.
Similarly, you can right click on a property and copy or paste its value,
copy the property path, favorite it to be shown on the top of the inspector, or open its
documentation page.

If you hover your mouse over a property, you will see the description of what
it does as well as how it can be called inside the script.

You can directly change the values by clicking, typing, or selecting from the menu.
If the property is a number or a slider, you can keep your left mouse button
pressed and drag to change the values.

![../../_images/inspector_dock_subresource.png](../../_images/inspector_dock_subresource.png)

If a node's property is a sub-resource, you can click on the down arrow to pick a
resource type, or load one using the Quick Load or Load options.
Alternatively, a supported resource can be dragged from the FileSystem.
Once you start dragging, the compatible property will be highlighted.
Simply drop it on the appropriate property's value.

After loading a sub-resource, you can click on it to see its properties or adjust them.

![undo](../../_images/inspector_dock_revert.png)

If you are changing a property a lot, you may consider favoriting it by right-clicking and
choosing Favorite Property. This will show it at the top of the inspector for all objects
of this class.

Now that we have a better understanding of the terms, we can proceed with the tool menu.
If you click the tool menu icon next to the filter bar, a drop-down menu will offer
various view and edit options.

![../../_images/inspector_tools_menu.png](../../_images/inspector_tools_menu.png)

- Expand All: Expands all sections showing all available properties.
- Collapse All: Collapses all properties showing only classes and the sections.
- Expand Non-Default: Only expands the sections where the original value is different
than the current value (the properties with a revert icon ()).
- Property Name Style: This section determines how the properties' text is displayed in
the inspector. Raw uses the property's own naming, Capitalized uses title
case by changing the initial letters of each word to uppercase and removing underscores,
Localized displays the translation of the properties if you are using the Editor
in a language other than English.
- Copy Properties: Copies all properties of the current node with their current values.
- Paste Properties: Pastes the copied properties from the clipboard. Useful to apply
the common properties of one node to another.
- Make Sub-Resources Unique: By default, a duplicated node shares the sub-resources of
the original node. Changing one parameter of the sub-resource in one node, affects
the other one.
Clicking this option makes each sub-resource used in this node unique, separated from
other nodes.

Tip

If a node has exported variables in its attached script, you will also see these
in the inspector. The first image in this section has one for the Player node:
Action Suffix. See GDScript exported properties for more on this topic.

See also

Refer to Customizing the interface for dock customization options.
# Project Settings

There are dozens of settings you can change to control a project's execution,
including physics, rendering, and windowing settings. These settings can be
changed from the Project Settings window, from code, or by manually editing
the project.godot file. You can see a full list of settings in the
ProjectSettings class.

Internally, Godot stores the settings for a project in a project.godot file,
a plain text file in INI format. While this is human-readable and version control
friendly, it's not the most convenient to edit. For that reason, the
Project Settings window is available to edit these settings. To open the
Project Settings, select Project > Project Settings from the main menu.

![../../_images/project_settings_basic.png](../../_images/project_settings_basic.png)

The Project Settings window

The Project Settings window is mainly used to change settings in the
General tab. Additionally, there are tabs for the
Input Map,
Localization,
Globals,
Plugins, and
Import Defaults. Usage of these other tabs is documented elsewhere.

## Changing project settings

The General tab of the project settings window works much like the inspector.
It displays a list of project settings which you can change, just like inspector
properties. There is a list of categories on the left, which you can use to select
related groups of settings. You can also search for a specific setting with the
Filter Settings field.

Each setting has a default value. Settings can be reset to their default values
by clicking the circular arrow Reset button next to each property.

### Changing project settings from code

You can use set_setting() to
change a setting's value from code:

```
ProjectSettings.set_setting("application/run/max_fps", 60)
ProjectSettings.set_setting("display/window/size/mode", DisplayServer.WINDOW_MODE_WINDOWED)
```

```
ProjectSettings.SetSetting("application/run/max_fps", 60);
ProjectSettings.SetSetting("display/window/size/mode", (int)DisplayServer.WindowMode.Windowed);
```

However, many project settings are only read once when the game starts. After
that, changing the setting with set_setting() will have no effect. Instead,
most settings have a corresponding property or method on a runtime class like
Engine or DisplayServer:

```
Engine.max_fps = 60
DisplayServer.window_set_mode(DisplayServer.WINDOW_MODE_WINDOWED)
```

```
Engine.MaxFps = 60;
DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
```

In general, project settings are duplicated at runtime in the
Engine, PhysicsServer2D,
PhysicsServer3D,
RenderingServer,
Viewport, or Window classes. In the
ProjectSettings class reference, settings
links to their equivalent runtime property or method.

## Reading project settings

You can read project settings with
get_setting() or
get_setting_with_override():

```
var max_fps = ProjectSettings.get_setting("application/run/max_fps")
var window_mode = ProjectSettings.get_setting("display/window/size/mode")
```

```
int maxFps = (int)ProjectSettings.GetSetting("application/run/max_fps");
var windowMode = (DisplayServer.WindowMode)(int)ProjectSettings.GetSetting("display/window/size/mode");
```

Since many project settings are only read once at startup, the value in the
project settings may no longer be accurate. In these cases, it's better to read
the value from the runtime equivalent property or method:

```
var max_fps = Engine.max_fps
var window_mode = DisplayServer.window_get_mode()
```

```
int maxFps = Engine.MaxFps;
DisplayServer.WindowMode windowMode = DisplayServer.WindowGetMode();
```

## Manually editing project.godot

You can open the project.godot file using a text editor and manually
change project settings. Note that if the project.godot file does not have a
stored value for a particular setting, it is implicitly the default value of
that setting. This means that if you are manually editing the file, you may
have to write in both the setting name and the value.

In general, it is recommended to use the Project Settings window rather than
manually edit project.godot.

## Advanced project settings

![../../_images/project_settings_advanced.png](../../_images/project_settings_advanced.png)

The advanced project settings

By default, only some project settings are shown. To see all the project
settings, enable the Advanced Settings toggle.
# Script Editor

## Introduction

Godot Engine's script editor is a powerful and fully-integrated text editor
that not only streamlines the process of writing and debugging code written in
GDScript but also allows for working with plain text files, providing
developers with a seamless environment for scripting game logic and behaviors.
It can highlight your code, automatically indent it, perform syntax checks,
and much more.
You can also create breakpoints to debug your project without switching to
another window.
The text editor also serves as an offline class reference viewer, which can
be accessed in several ways as described in the
Integrated class reference.

![../../_images/text_editor.png](../../_images/text_editor.png)

## Features

Some of the key features of the text editor are listed below:

- Fully-integrated code editor for GDScript.
- Syntax highlighting support for GDScript and JSON files.
- Syntax checking for GDScript and JSON files.
- Bookmark and breakpoint support.
- Automatic indentation.
- Code folding.
- Customizable theme.
- Multiple carets, which can be enabled using Alt + Left Click.
- Auto-completion of variables, functions, constants, etc.
- Inline refactoring of symbols by selecting them and using Ctrl + D.
- Mass find and replace across project files.

## Usage

If you are using GDScript in your project, the built-in text editor in
Godot provides everything you need, serving as a one-stop location to
fully utilize the Godot Engine. Nearly all parameters that can be adjusted via
the user interface can also be modified directly through code.

Note

If you would like to use an external text editor or prefer to use C#
in your project, see Using an external text editor and
Configuring an external editor.

Tip

Similar to many parts of the Godot's interface, the text editor can
also be customized by changing its settings to your liking. You can access
these settings by opening Editor > Editor Settings and going to the Text Editor
group.

![../../_images/editor_ui_script_editor_open.png](../../_images/editor_ui_script_editor_open.png)

You can open the Script Editor using the Script button in the workspace selector,
located at the top center of Godot's interface.
Alternatively, you can use the Open Script button next to a node in the
Scene Tree dock, or double-click on a .gd file or a recognized text file in
the FileSystem dock to open it directly in the Script Editor.

![../../_images/editor_ui_script_editor_menu.png](../../_images/editor_ui_script_editor_menu.png)

Once it is open, you will see the text editor menus at the top, below the scene
switcher. Next to the menus, you'll find buttons to open the online documentation
or search within the built-in class reference. To the right of these buttons are
two navigation arrows that allow you to navigate through your viewing history.
Finally, you can use the float button to
separate the text editor from Godot's window, which is useful if you are working
with multiple monitors.

Underneath the menus on the left, you will see the script panel. In the center,
adjacent to the script panel, is the coding area. Beneath the coding area is the
status bar, which displays the error and warning count in the code.
Clicking on the error or warning icons will show the list of errors with
the line numbers. Clicking on one will jump to that line.
You can also choose to ignore warnings by opening the list and
clicking Ignore.
The status bar also lets you change the zoom level of the code by clicking
the percentage value. You can also use Ctrl + Mouse Wheel
(Cmd + Mouse Wheel on Mac) to achieve the same effect.
The status bar also shows the current position of the caret in terms of line and
column, and whether the indentation is done using tabs, or spaces.

Many of the actions performed in the text editor can also be executed using
shortcuts. The actions show their corresponding shortcuts next to them.
Within Godot itself, you can find and rebind all shortcuts by going to
Editor > Editor Settings... > Shortcuts.

In the next sections, we will go through different aspects of the text editor.
You can also select a section below to jump to a specific topic:

- Script Panel
- Menus
- Coding area

### Script Panel

![../../_images/editor_ui_script_editor_script_panel.png](../../_images/editor_ui_script_editor_script_panel.png)

![script](../../_images/Script.png)

![scriptcsharp](../../_images/ScriptCSharp.png)

![documentation](../../_images/Documentation.png)

![toolscript](../../_images/ToolScript.png)

[tool annotation](../plugins/running_code_in_the_editor.xhtml) for more on this).
Hovering a file will show a tooltip with its relative location in the project folder.
On the status bar, clicking the left arrow hides the script panel, clicking
on the right arrow shows it.

If you did not change any settings, the file names may also have a different coloring.
This helps you identify the recently edited files by highlighting them. This behavior
can be changed in the Editor > Editor Settings by adjusting the Script Temperature
properties in the Text Editor section.

The filter bar above the file names introduces a handy case-insensitive search to
find a specific file. Even if you just type the letters of a file name into the
bar, files containing these letters in order will also appear. Assume that there
is a file named button.gd in the list. If you type btn into the filter bar,
this file will appear in the results. To reset the filter, clear the filter bar.

An asterisk (*) next to a file name indicates that the file has unsaved changes.

Tip

If you just enter "*" in the filter bar, you can display all unsaved files.

You can drag a file to change the ordering. Middle-clicking on a file closes it.
Right-clicking on a file provides several options to save or close files, or to
copy the relative path of the file. On this menu:

You can also use Move Up and Move Down to change the order of the file, or use Sort
to sort all files alphabetically. Toggle Scripts Panel hides the panel, which
can be displayed again using the right arrow on the status bar.
Close Docs closes all opened in-class reference documents leaving only
script files open. Show in FileSystem finds and highlights the file in the
FileSystem dock.

Below the file list, you'll see the name of the currently open file. The button
next to this switches the ordering of the methods defined in this file between
alphabetical and as they appear. Under this is the outline of the file. If this
is a script file, it will contain the list of defined methods. If, however, a
class reference page is open, this area will show the table of contents of this
document. Clicking on an item in this list will jump to the respective function
or section in the file. Similarly, the Filter Methods bar lets you search
for a specific function or section within the selected document with the same
behavior as filtering scripts.

### Menus

The text editor's menus lie below the scene switcher and allow you to access a
variety of tools and options, such as file management, search and replace, debugging
controls, and code formatting features.

Tip

An asterisk (*) next to an action means that this operation is also available
in the context menu, which can be opened by right-clicking in the code editor.

![../../_images/text_editor_menu.png](../../_images/text_editor_menu.png)

The File menu provides the following options:

![../../_images/text_editor_file_menu.png](../../_images/text_editor_file_menu.png)

- New Script...: Opens the new script dialog to create and add the script to
the project. If creation is successful, it will directly open it in the
text editor. Depending on the version of Godot (with C# support or not), you
can choose .gd or .cs as the extension.
- New Text File...: Opens the file dialog to create a plain text file with
one of the recognized formats. Godot can also highlight json files.
- Open...: Opens the file dialog to let you browse inside your computer and
choose any recognized text file to open it.
- Reopen Closed Script: Reopens the last closed scripts. You can use this
option multiple times to reopen other closed scripts if you closed more than one.
- Open Recent: Provides a list of last opened scripts. You can also clear the
list using the provided option at the bottom of the list.
- Save: Saves the currently selected script.
- Save As...: Opens the file dialog to save the currently open script
with a different name.
- Save All: Saves all unsaved open scripts in the text editor. Scripts with
unsaved changes will have an asterisk (*) next to their names in the script list.
- Soft Reload Tool Script: If the selected script is a
tool, reloads the script to execute it again.
- Copy Script Path: Copies the currently selected script's relative path in
the project using the res:// prefix.
- Show in FileSystem: Finds and highlights the selected file in the FileSystem
dock.
- History Previous: Changes the active script to the one that was previously
opened. This is useful when you have multiple scripts open and want to quickly navigate
back to the last script you were editing. If you also changed the caret position more than
10 lines, you will first move it to its previous location in the same file.
- History Next: After using History Previous to go back to an earlier script,
this feature allows you to move forward through the script history, switching to
scripts that were previously accessed. Similar to above, if you also changed the
caret position more than 10 lines, you will first move it to its next location in
the same file.
- Theme: Provides options to import an existing theme, save, or reload it. Changing
theme settings is performed via Editor Settings.
- Close: Closes the active script.
- Close All: Closes all open scripts and prompts to save if there are unsaved changes.
- Close Other Tabs: Closes all open scripts except the selected one.
- Close Docs: Closes the class reference documentation pages, leaving only the
scripts.
- Run: If the script extends EditorScript and
intended to be executed without running the project, this option runs the script.
See Running one-off scripts using EditorScript for more.
- Toggle Scripts Panel: Shows or hides the script panel located on the left side
of the text editor, allowing you to expand the available coding area. More on the
Scripts Panel is explained above.

The Edit menu provides several options for line operations:

![../../_images/text_editor_edit_menu.png](../../_images/text_editor_edit_menu.png)

- Undo*: Allows you to reverse the most recent action or series of actions, restoring
document or code to its previous state before the changes were made.
- Redo*: Allows you to reapply an action that was previously undone, effectively
redoing the last action that was reversed by the Undo function.
- Cut*: Cuts the selection to the clipboard.
- Copy*: Copies the selection to the clipboard.
- Paste*: Pastes the content of the clipboard if it contains text.
- Select All*: Selects the all code in the text editor.
- Duplicate Selection: Copies the selection and appends it next to the selection.
- Duplicate Lines: Duplicates the current line and adds it as a new line below the
current line.
- Evaluate Selection*: Computes the values of the selected text if it contains only
a mathematical expression, such as 83 * 3 or pow(2,3).
- Toggle Word Wrap: Disables the horizontal scrollbar by wrapping the long lines to
the next line. Note that this is just a visual change and no new linebreaks are added.
- Line: Provides a set of line operations. Depending on the opened file, the options
might also be directly in the Edit menu, instead of a submenu.

Move Up: Moves the current line or the selected line(s) one line up.
Move Down: Moves the current line or the selected line(s) one line down.
Indent*: Indents the text from the caret or the selected line(s), following the
indentation setting.
Unindent*: Unindents the text from the caret or the selected line(s), following the
indentation setting.
Delete Line: Deletes the current line or the selected line(s).
Toggle Comment*: Comments and uncomments the current line or the selected line(s).
You can perform the same action by selecting line(s) and choosing the same action
after right-clicking on the selected text.
  - Move Up: Moves the current line or the selected line(s) one line up.
  - Move Down: Moves the current line or the selected line(s) one line down.
  - Indent*: Indents the text from the caret or the selected line(s), following the
indentation setting.
  - Unindent*: Unindents the text from the caret or the selected line(s), following the
indentation setting.
  - Delete Line: Deletes the current line or the selected line(s).
  - Toggle Comment*: Comments and uncomments the current line or the selected line(s).
You can perform the same action by selecting line(s) and choosing the same action
after right-clicking on the selected text.

- Folding: Provides a set of folding options for the selected text. Depending on the
opened file, the options might also be directly in the Edit menu, instead of a submenu.

Fold/Unfold Line*: If the code in the current line has a code block or code region
beneath it, it hides this block by collapsing the lines. You can then unfold it using
this option again, using the ">" arrow next to the line number in the coding area,
or clicking on the ellipsis "..." icon at the end of the folded line.
Fold All Lines: Folds all code blocks or code regions in the open document.
Unfold All Lines: Unfolds all code blocks and code regions in the open document.
Create Code Region*: Wraps the selected text in a foldable code region to improve
the readability of larger scripts. See Built-in types for more.
  - Fold/Unfold Line*: If the code in the current line has a code block or code region
beneath it, it hides this block by collapsing the lines. You can then unfold it using
this option again, using the ">" arrow next to the line number in the coding area,
or clicking on the ellipsis "..." icon at the end of the folded line.
  - Fold All Lines: Folds all code blocks or code regions in the open document.
  - Unfold All Lines: Unfolds all code blocks and code regions in the open document.
  - Create Code Region*: Wraps the selected text in a foldable code region to improve
the readability of larger scripts. See Built-in types for more.

- Completion Query: Suggests from built-in or user created symbols to auto-complete the
partially written code. Up and Down arrows navigate up and down, pressing
Enter or Tab accepts and adds the highlighted symbol to the code. Tab will also replace existing text to the right of the caret.
- Trim Trailing Whitespaces: Removes extra spacing at the end of each line in the file.
- Trim Final Newlines: Removes the extra new lines at the end of the file.
- Indentation: Provides options for the indentation of the open file. Depending
on the opened file, the options might also be directly in the Edit menu, instead of a
submenu.

Convert Indent to Spaces: Converts all indentation in the file to spaces.
Convert Indent to Tabs: Converts all indentation in the file to tabs.
Auto Indent: Converts the indentation of the selected lines (or the entire file) following the
indentation setting.
  - Convert Indent to Spaces: Converts all indentation in the file to spaces.
  - Convert Indent to Tabs: Converts all indentation in the file to tabs.
  - Auto Indent: Converts the indentation of the selected lines (or the entire file) following the
indentation setting.

- Convert Case: Changes the case of the selected text to Upper Case*, Lower Case*, or
capitalizes each initial letter of the words.
- Syntax Highlighter: Allows you to choose the syntax highlighter.

Plain Text: Disables highlighting.
Standard: Default highlighting for C# scripts.
JSON: Syntax highlighting for JSON files.
GDScript: Syntax highlighting for GDScript files.
  - Plain Text: Disables highlighting.
  - Standard: Default highlighting for C# scripts.
  - JSON: Syntax highlighting for JSON files.
  - GDScript: Syntax highlighting for GDScript files.

The Search menu provides the following options:

![../../_images/text_editor_search_menu.png](../../_images/text_editor_search_menu.png)

- Find...: Opens the quick-find bar under the status bar to search for text in the open
file. You can navigate to the next match and previous match using the up and down arrows, respectively. Checking Match Case makes the search case-sensitive. Checking Whole Words means that the text must not have any letters or numbers next to it, only symbols and whitespace.
- Find Next: Similar to the down arrow, shows the next occurrence.
- Find Previous: Similar to the up arrow, shows the previous occurrence.
- Replace...: Opens the find and replace bar under the status bar to find text and replace it in the open file.  You can choose to replace them one
at a time or all at once. Additionally, you can limit the replacement to the selected
text by checking the Selection Only checkbox in the find and replace bar. You can also use Ctrl + D to
additionally select the next instance of the currently selected text, allowing you to perform an in-line replacement on multiple occurrences.
- Find in Files...: Opens a window to search for text within the files in the project
folder. Selecting "Find..." starts with the chosen folder, and includes the file extensions
checked in the filters. The results are shown in the bottom panel with the number of matches
and total number of files found, in the Search Results tab. Clicking on a result opens
the file and jumps to the respective line.
- Replace in Files...: Opens a window to search and replace text with different text within the
found files in the project folder. After clicking Replace..., you can select in which files to
replace using the Search Results tab in the bottom panel by (un)checking them and using
Replace All button.

![../../_images/editor_ui_script_editor_replaceinfiles.png](../../_images/editor_ui_script_editor_replaceinfiles.png)

Warning

Note that "Replace in Files" operation cannot be undone!

Tip

Both the Find in Files and Replace in Files windows share the Search...
and Replace... buttons. The only difference in the latter window is an additional text
field that automatically fills in the search results panel when the Replace... button
is clicked. The replacement operation is only executed if you click the Replace All
button in this bottom panel, allowing you to also edit the word to replace later within
this panel.

![../../_images/editor_ui_script_editor_replace_all.png](../../_images/editor_ui_script_editor_replace_all.png)

- Contextual Help*: Opens the list of built-in class reference similar to pressing F1
on a symbol, or choosing Lookup Symbol from the context menu.

The Go To menu lets you navigate within the code at ease with these options:

![../../_images/text_editor_goto_menu.png](../../_images/text_editor_goto_menu.png)

- Go to Function...: Opens the function list to jump to. You can achieve the same result
by typing in the filter methods bar in the script panel.
- Go to Line...: Jumps to the entered line number in the code editor.
- Bookmarks: Contains actions for the bookmark functionality, which you can use to find
your way through your code easier, such as an incomplete section. Bookmarked lines will
have a blue bookmark symbol left of the line number.

Toggle Bookmark*: Adds or removes the bookmark on the line where the caret is. You can
also right click on a line to achieve this.
Remove All Bookmarks: Removes all bookmarks in the open document.
Go to Next Bookmark: Jumps to the next bookmark in the open document.
Go to Previous Bookmark: Jumps to the previous bookmark in the open document.
Bookmarks menu will also contain the list of bookmarked lines, including their line
number and displaying the partial content in that line.
  - Toggle Bookmark*: Adds or removes the bookmark on the line where the caret is. You can
also right click on a line to achieve this.
  - Remove All Bookmarks: Removes all bookmarks in the open document.
  - Go to Next Bookmark: Jumps to the next bookmark in the open document.
  - Go to Previous Bookmark: Jumps to the previous bookmark in the open document.
  - Bookmarks menu will also contain the list of bookmarked lines, including their line
number and displaying the partial content in that line.

- Breakpoints: Breakpoints are helpful while debugging your code. Similar to Bookmarks
menu, this menu lets you add or remove breakpoints, navigate between them and directly
jump to a specific breakpoint. An easy way to add a breakpoint is hovering over the blank area
left of a line number. It will show a faded red circle. Clicking it will add a
breakpoint and the circle will stay there. Clicking on a circle removes the breakpoint.

Debug menu offers actions which can be used while debugging. See
Script editor debug tools and options for more.

### Coding area

Note

This section will only cover the basics of the coding area in terms of the user
interface. To learn more about scripting in Godot, refer to the GDScript or
Scripting documentation.

![../../_images/editor_ui_script_editor_coding_area.png](../../_images/editor_ui_script_editor_coding_area.png)

The coding area is where you will type your scripts if you are using the built-in text editor.
It offers highlighting and auto-completion features to help you while you code.

The coding area shows line numbers on the left side. Below the navigation arrows on the
right side, there is a clickable minimap that provides an overview of the entire script,
allowing you to scroll through it.

If a line of code is long enough (more than 80 characters, by default), the text editor
will display a vertical line that can be used as a soft guideline. For a hard guideline,
this value is set to 100 characters, by default. Both values can be changed, or the
display of the line can be toggled in the "Appearance" settings of the text editor.

![override](../../_images/override.png)

[override](../scripting/overridable_functions.xhtml) of an existing
function. Clicking it opens the documentation of the original function. The
![receiver](../../_images/receiver.png)

![foldable](../../_images/Foldable.png)

The example below summarizes the paragraph above. Lines 52, 56, and 58 are foldable blocks,
line 57 is a code region with the name "New Code Region," which you can also fold, and line
62 is a folded block.
Line 53 is a bookmark, which can quickly be jumped to using the Go To > Bookmarks menu.
Line 55 is a breakpoint that can be used in debugging.

![../../_images/text_editor_coding_area_indicators.png](../../_images/text_editor_coding_area_indicators.png)

Many of the colors of the text editor such as highlighting colors, or even breakpoint or
bookmark icon colors can be customized. You can experiment them by opening the text editor
settings navigating to Editor > Editor Settings > Text Editor section.
# Customizing the interface

Godot's interface lives in a single window by default. Since Godot 4.0, you can
split several elements to separate windows to better make use of multi-monitor
setups.

## Moving and resizing docks

Click and drag on the edge of any dock or panel to resize it horizontally or
vertically:

![Resizing a dock in the editor](../../_images/editor_ui_resize_dock.png)

Resizing a dock in the editor

Click the "3 vertical dots" icon at the top of any dock to change its location,
or split it to a separate window by choosing Make Floating in the submenu that appears:

![Moving a dock in the editor](../../_images/editor_ui_move_dock.png)

Moving a dock in the editor

To move a floating dock back to the editor window, close the dock window using
the × button in the top-right corner of the window (or in the top-left
corner on macOS). Alternatively, you can press Alt + F4 while the split
window is focused.

## Splitting the script or shader editor to its own window

Note

This feature is only available on platforms that support spawning multiple
windows: Windows, macOS and Linux.

This feature is also not available if Single Window Mode is enabled in
the Editor Settings.

Since Godot 4.1, you can split the script or shader editor to its own window.

To split the script editor to its own window, click the corresponding button in
the top-right corner of the script editor:

![Splitting the script editor to its own window](../../_images/editor_ui_split_script_editor.png)

Splitting the script editor to its own window

To split the shader editor to its own window, click the corresponding button in
the top-right corner of the script editor:

![Splitting the shader editor to its own window](../../_images/editor_ui_split_shader_editor.png)

Splitting the shader editor to its own window

To go back to the previous state (with the script/shader editor embedded in the
editor window), close the split window using the × button in the top-right
corner of the window (or in the top-left corner on macOS). Alternatively, you
can press Alt + F4 while the split window is focused.

## Customizing editor layouts

You may want to save and load a dock configuration depending on the kind of task
you're working on. For instance, when working on animating a character, it may
be more convenient to have docks laid out in a different fashion compared to
when you're designing a level.

For this purpose, Godot provides a way to save and restore editor layouts.
Before saving a layout, make changes to the docks you'd like to save. The
following changes are persisted to the saved layout:

- Moving a dock.
- Resizing a dock.
- Making a dock floating.
- Changing a floating dock's position or size.
- FileSystem dock properties: split mode, display mode, sorting order, file list
display mode, selected paths and unfolded paths.

After making changes, open the Editor menu at the top of the editor then
choose Editor Layouts > Save. Enter a name for the layout, then click
Save. If you've already saved an editor layout, you can choose to override
an existing layout using the list.

After making changes, open the Editor menu at the top of the editor then
choose Editor Layouts. In the dropdown list, you will see a list of saved
editor layouts, plus Default which is a hardcoded editor layout that can't
be removed. The default layout matches a fresh Godot installation with no
changes made to the docks' positions and sizes, and no floating docks.

You can remove a layout using the Delete option in the Editor Layouts
dropdown.

Tip

If you name the saved layout Default (case-sensitive), the default
editor layout will be overwritten. Note that the Default does not appear
in the list of layouts to overwrite until you overwrite it once, but you can
still write its name manually.

You can go back to the standard default layout by removing the Default
layout after overriding it. (This option does not appear if you haven't
overridden the default layout yet.)

Editor layouts are saved to a file named editor_layouts.cfg in
the configuration path of the Editor data paths.

## Customizing editor settings

In the Editor menu at the top of the editor, you can find an Editor
Settings option. This opens a window similar to the Project Settings, but with
settings used by the editor. These settings are shared across all projects and
are not saved in the project files.

![The Editor Settings window](../../_images/editor_settings.png)

The Editor Settings window

Some commonly changed settings are:

- Interface > Editor > Editor Language: Controls the language the editor
displays in. To make English tutorials easier to follow, you may want to
change this to English so that menu names are identical to names referred to
by tutorials. The language can also be changed in the top-right corner of the
project manager.
- Interface > Editor > Display Scale: Controls how large UI elements display
on screen. The default Auto setting finds a suitable value based on your
display's DPI and resolution. Due to engine limitations, it only takes the
display-provided scaling factor on macOS, not on Windows or Linux.
- Interface > Editor > Single Window Mode: If enabled, this forces the
editor to use a single window. This disables certain features such as
splitting the script/shaders editor to their own window. Single-window mode
can be more stable, especially on Linux when using Wayland.
- Interface > Theme > Preset: The editor theme preset to use. The Light theme
preset may be easier to read if you're outdoors or in a room with sunlight.
The Black (OLED) preset can reduce power consumption on OLED displays,
which are increasingly common in laptops and phones/tablets.
- FileSystem > Directories > Autoscan Project Path: This can be set to a
folder path that will be automatically scanned for projects in the project
manager every time it starts.
- FileSystem > Directories > Default Project Path: Controls the default
location where new projects are created in the project manager.
- Editors > 3D > Emulate Numpad: This allows using the top row 0-9 keys in
the 3D editor as their equivalent numpad keys. It's recommended to enable this
option if you don't have a number pad on your keyboard.
- Editors > 3D > Emulate 3 Button Mouse: This allows using the pan, zoom and
orbit modifiers in the 3D editor even when not holding down any mouse button.
It's recommended to enable this option if you're using a trackpad.

See the EditorSettings class reference for a complete description
of most editor settings. You can also hover an editor setting's name with the
mouse in the Editor Settings to show its description.
# Game embedding

Godot supports optionally running the game in the editor itself. This is enabled by default.

Note

The game always runs in a separate process, no matter the embedding mode used.
This means that if the game crashes, it will not crash the editor.

## Configuring game embedding

Game embedding can be in one of 3 states:

- Floating window (default): The game runs in a separate window, with a
Game bar at the top that allows you to adjust settings and select nodes in the
embedded game. Clicking the Game main screen button focuses the
floating window.
- Main window: The game runs in the editor, with a Game bar at the top that
allows you to adjust settings and select nodes in the embedded game. Clicking
the Game main screen button switches to the tab with the running
project.
- Disabled: The game runs in a separate window, as if it was an exported project.
The Game bar at the top is not present; selecting nodes in the embedded game is not possible.

To configure this functionality, click the Game main screen at the top of the editor:

![Accessing the Game embedding main screen](../../_images/game_embedding_main_screen.png)

Accessing the Game embedding main screen

Once on the Game main screen, click the dropdown menu in the top-right corner of the Game bar:

![Game embedding mode dropdown](../../_images/game_embedding_mode_dropdown.png)

Game embedding mode dropdown

Two options are available to configure the game embedding mode:

- Embed Game on Next Play: If enabled, game embedding is enabled and the
Game bar is available for use on the running game.
- Make Window Floating on Next Play: If enabled, the game runs in a floating window.
If disabled, the game runs in the main editor window.

### Embedded window sizing

As seen in the dropdown menu on the right of the Game bar, there are several
choices available to configure the embedded window size behavior. This affects
both the floating and main window embedding modes:

- Fixed Size (default): Set the viewport size to a fixed resolution, as configured in the Project Settings.
If both display/window/size/window_width_override
and display/window/size/window_height_override
are set above 0, this override is used instead.
- Keep Aspect Ratio: The viewport size stretches to match the game window size,
but always follows the aspect ratio defined by the width / height as configured
in the Project Settings.
- Stretch to Fit: The viewport size stretches to match the game window size,
and may use an aspect ratio different than the one defined by the width / height
as configured in the Project Settings. This matches the behavior when game
embedding is disabled.

These options have no effect when game embedding is disabled.

## Features

When game embedding is enabled, several features can be adjusted while the
project is running using the Game bar at the top.

![Game bar at the top of the embedded game window](../../_images/game_embedding_game_bar.png)

Game bar at the top of the embedded game window

In order from left to right:

### Pause (F9)

Pauses/resumes the game. When paused, the game will stop processing physics and
idle frames, but it will still render and process input. This allows you to
select nodes in the scene and
inspect their properties in the editor inspector while the game is running.

### Frame advance (F10)

Only available when the game is paused. Advances the game by one frame,
allowing you to inspect the state of the game at a specific moment in time.
This can be used to diagnose short-lived interactions (such as collisions)
that are hard to inspect when the game is running at full speed.

### Game speed

This option is a menu that can adjust the game speed. If the game sets
Engine.time_scale at runtime, it will
be multiplied by the value set here.

![Game speed dropdown on the left of the Game bar](../../_images/game_embedding_game_speed_dropdown.png)

Game speed dropdown on the left of the Game bar

This can be used to view interactions in slow motion, or speed up the game
significantly to test mechanics that normally take a long time to occur.

The reset button to the right of the dropdown resets the game speed to normal (1.0×).

Tip

When adjusting the game speed using this mechanism, the physics tick rate
(determined by the
physics/common/physics_ticks_per_second
project setting) is automatically multiplied by the game speed.
This allows the game logic to run at a different speed without affecting the
physics simulation. For example:

- If you set the game speed to 0.5, the physics tick rate is halved.
- If you set the game speed to 4.0, the physics tick rate is quadrupled.

The maximum number of physics steps per frame
is also increased to match the new physics tick rate, but it will not
decrease below the default value when running in slow motion.

### Interaction mode

This controls the behavior when clicking or pressing keys while the embedded game window
has focus.

- Input (default): Allow game input as usual.
- 2D: Disable game input and allow selecting Node2Ds, Controls, and
manipulating the 2D camera.
- 3D: Disable game input and allow selecting Node3Ds and manipulating the 3D camera.

Nodes that are selected in the 2D and 3D modes can be inspected in the editor's
inspector, just like if they were selected in the editor. This allows you to
inspect and modify properties of nodes in the running game.

Warning

Like in the Remote scene tree, changes made to the running game this way are
not preserved when the game is stopped.

To make changes that are preserved after stopping the game, you need to select
the nodes in the editor's Local scene tree and modify them from there while the game
is running instead. Make sure Debug > Synchronize Scene Changes is enabled
when doing this.

### Select mode

Only effective if the interaction mode is 2D or 3D, not Input.

When enabling this option, the "show list of selectable nodes at position
clicked" mode is disabled. However, you can still perform this action in select
mode by using Ctrl + Alt + Right mouse button at the desired location.

### Show list of selectable nodes at position clicked

Only effective if the interaction mode is 2D or 3D, not Input.

Like in the editor, this shows a list of selectable nodes at the position
clicked. This is useful when multiple nodes are overlapping and you want to
select a specific one. When enabling this option, select mode is disabled.

### Toggle selection visibility

Only effective if the interaction mode is 2D or 3D, not Input.

By default, the selected node in 2D or 3D interaction mode is highlighted with
an orange rectangle or box (like in the editor).

When this option is enabled, it appears as a closed eye icon. Future selections
will not be highlighted in the game view, but are still selected for inspection
in the inspector. This is useful to avoid visual clutter.

### Selection advanced options

Two advanced options are available in the dropdown menu next to the select mode icons:

- Don't Select Locked Nodes: When enabled, nodes that are locked in the
editor cannot be selected. This mimics editor behavior.
- Select Group over Children: When enabled, grouped nodes are selected
instead of their individual children. This mimics editor behavior.

### Mute game audio

This mutes game audio when enabled, without affecting the editor or other
applications. This is particularly useful on macOS and Android, which do not
come with a per-application volume slider out of the box.

### Camera override

When enabled, the camera stops following the game camera. You can then move the
2D/3D camera freely by switching to the 2D/3D interaction mode and using the
typical navigation controls:

- In the 2D interaction mode, use the middle mouse button (or
Space + Left mouse button) to pan around and the mouse wheel to zoom.
- In the 3D interaction mode, hold the right mouse button and press W,
A, S, and D to use freelook. Use the middle mouse button to
orbit, Shift + Middle mouse button to pan, and the mouse wheel to zoom.
Additionally, you can use Ctrl + Minus, Ctrl + Plus, and Ctrl + 0
to control the field of view (relative to the game's own camera FOV).

This is useful to inspect parts of the scene that are not visible from the game
camera's point of view, or to inspect the game camera itself. When the camera
override is disabled, the camera will snap back to the game camera's point of
view.

When disabling camera override, the overridden camera's position and rotation
are not reset. This allows you to quickly toggle back and forth between the game
camera and the overridden camera.

Note

If the camera override appears to be non-interactive, make sure to be in the
2D or 3D interaction mode. The camera override will keep working while in
the Input interaction mode, but you won't be able to move the overridden
camera while in that mode (unless using the Manipulate From Editors
camera override mode as described below).

When overriding the 2D/3D camera, the project's scripts are not aware of
this camera override. Keep this in mind when inspecting properties that
depend on the camera position, as they will account for the original camera
position instead.

### Camera override options

- Reset 2D/3D Camera: Resets the 2D/3D camera to the position and rotation
defined by the game. Note that the camera will still be frozen in place until
you disable camera override.
- Manipulate In-Game (default): The camera override is controlled from the game window.
This allows controlling the camera without needing to switch back to the editor.
- Manipulate From Editors: The camera override is controlled from the editor
window. This can be useful on multi-monitor setups where the editor can be
displayed side-by-side with the running project. Also, when using this option,
the camera override position can be remembered across project runs, since it
will reuse the editor camera position directly when enabled.

Note

The camera override may appear less smooth while using the
Manipulate From Editors camera override mode, as a result of using
local network communication between the editor and the game to
update the camera position.

## Limitations

Game embedding has a number of limitations to be aware of:

- In the Android editor, game embedding always uses a floating window.
By default, the floating window is kept on top of the editor using Android's
picture-in-picture functionality. This behavior can be disabled in the Game
bar by unchecking Keep on Top using PiP in the menu on the right of
the Game bar.
- Window mode changes (e.g. fullscreen) are not supported when using game embedding.
- When Debug > Customize Run Instances... is used to enable running with
multiple instances, only the first instance will use game embedding. Other
instances will spawn in their own windows, without the Game bar at the top.
# Using the XR editor

In 2024, we introduced the Godot XR editor [https://godotengine.org/article/godot-editor-horizon-store-early-access-release/],
a version of the Godot editor designed to run natively on XR devices, enabling the creation,
development and export of 2D, 3D, and XR apps and games directly on device.

The app can be downloaded from the Google Play Store [https://play.google.com/store/apps/details?id=org.godotengine.editor.v4],
Meta Horizon Store [https://www.meta.com/experiences/godot-game-engine/7713660705416473/],
or from the Godot download page [https://godotengine.org/download/preview/].

Note

The XR editor is in early access, while we continue to refine the experience. See Limitations & known issues below.

## XR devices support

For now, the Godot XR editor is only available for Android XR devices, and the
following Meta Quest [https://www.meta.com/quest/] devices running Meta Horizon OS v69 or higher:

> Meta Quest 2
> Meta Quest 3
> Meta Quest 3s
> Meta Quest Pro

Note

We are working to add support for more XR devices, including PCVR devices.

## Runtime Permissions

- All files access permission [https://developer.android.com/training/data-storage/manage-all-files#all-files-access]:
Enables the editor to create, import, and read project files from any file locations on the device.
Without this permission, the editor is still functional, but has limited access to the device's files and directories.
- REQUEST_INSTALL_PACKAGES [https://developer.android.com/reference/android/Manifest.permission#REQUEST_INSTALL_PACKAGES]: Enables the editor to install exported project APKs.
- RECORD_AUDIO [https://developer.android.com/reference/android/Manifest.permission#RECORD_AUDIO]: Requested when the audio/driver/enable_input [https://docs.godotengine.org/en/stable/classes/class_projectsettings.html#class-projectsettings-property-audio-driver-enable-input] project setting is enabled.
- USE_SCENE (META ONLY) [https://developers.meta.com/horizon/documentation/native/native-spatial-data-perm/]: Required to enable and access the scene APIs when running an XR project.

## Tips & Tricks

Input

- For the best experience and high level of productivity, connecting a bluetooth keyboard & mouse is recommended to interact with the XR editor.
The XR editor supports all of the usual shortcuts and key mappings [https://docs.godotengine.org/en/stable/tutorials/editor/default_key_mapping.html].
- When interacting with tracked controllers or tracked hands, you can toggle on the
interface/touchscreen/enable_long_press_as_right_click [https://docs.godotengine.org/en/stable/classes/class_editorsettings.html#class-editorsettings-property-interface-touchscreen-enable-long-press-as-right-click] editor setting to enable right-click by long press.
- When interacting with tracked controllers or tracked hands, you can increase the size of the scrollbar using the
interface/touchscreen/increase_scrollbar_touch_area [https://docs.godotengine.org/en/stable/classes/class_editorsettings.html#class-editorsettings-property-interface-touchscreen-increase-scrollbar-touch-area] editor setting.

Multi-tasking on Quest

- Theater View [https://www.meta.com/blog/quest/meta-quest-v67-update-new-window-layout-creator-content-horizon-feed/] can be used to fullscreen the Editor window.
- Enable Seamless Multitasking [https://www.uploadvr.com/seamless-multitasking-experimental-quest/], available in the Quest Experimental Settings,
to enable the ability to quickly transition between a running XR project and the Editor window.
- When developing a non-XR project, the Godot editor app icon will provide the ability to switch between the Editor window and the Play window when the latter is active, using Quest's App menu feature.
- When developing and running an XR project, you can bring back the Editor window by:

Pressing on the Meta button to invoke the menu bar
Clicking on the Godot editor app icon to summon the App menu, and select the Editor window tile.
  - Pressing on the Meta button to invoke the menu bar
  - Clicking on the Godot editor app icon to summon the App menu, and select the Editor window tile.

Projects sync

- Syncing projects via Git can be done by downloading an Android Git client. We recommend the Termux terminal [https://termux.dev/en/],
an Android terminal emulator which provides access to common terminal utilities such Git and SSH.

Note: To use Git with the Termux terminal, you'll need to grant WRITE permission to the terminal.
This can be done by running the following command [https://wiki.termux.com/wiki/Termux-setup-storage] from within the terminal: termux-setup-storage
  - Note: To use Git with the Termux terminal, you'll need to grant WRITE permission to the terminal.
This can be done by running the following command [https://wiki.termux.com/wiki/Termux-setup-storage] from within the terminal: termux-setup-storage

Plugins

- GDExtension plugins work as expected, but require the plugin developer to provide native Android binaries.

## Limitations & known issues

Here are the known limitations and issues of the XR editor:

- No C#/Mono support.
- No support for external script editors.
- While available, the Vulkan Forward+ renderer is not recommended due to severe performance issues.
# Using the Android editor

In 2023, we added an Android port of the editor [https://godotengine.org/article/android_godot_editor_play_store_beta_release/]
that can be used to create, develop, and export 2D and 3D projects on Android devices.

The app can be downloaded from the Godot download page [https://godotengine.org/download/android/]
or from the Google Play Store [https://play.google.com/store/apps/details?id=org.godotengine.editor.v4].

Note

The Android editor is in early access, while we continue to refine the experience. See Limitations & known issues below.

## Android devices support

The Android editor requires devices running Android 5 Lollipop or higher, with at least OpenGL 3 support. This includes (not exhaustive):

- Android tablets, foldables and large phones
- Android-powered netbooks
- Chromebooks supporting Android apps

## Runtime Permissions

- All files access permission [https://developer.android.com/training/data-storage/manage-all-files#all-files-access]:
Enables the editor to create, import, and read project files from any file locations on the device.
Without this permission, the editor is still functional, but has limited access to the device's files and directories.
- REQUEST_INSTALL_PACKAGES [https://developer.android.com/reference/android/Manifest.permission#REQUEST_INSTALL_PACKAGES]: Enables the editor to install exported project APKs.
- RECORD_AUDIO [https://developer.android.com/reference/android/Manifest.permission#RECORD_AUDIO]: Requested when the audio/driver/enable_input [https://docs.godotengine.org/en/stable/classes/class_projectsettings.html#class-projectsettings-property-audio-driver-enable-input] project setting is enabled.

## Tips & Tricks

Input

- For the best experience and high level of productivity, connecting a bluetooth keyboard & mouse is recommended to interact with the Android editor.
The Android editor supports all of the usual shortcuts and key mappings [https://docs.godotengine.org/en/stable/tutorials/editor/default_key_mapping.html].
- When interacting with keyboard & mouse, you can decrease the size of the scrollbar using the interface/touchscreen/increase_scrollbar_touch_area [https://docs.godotengine.org/en/stable/classes/class_editorsettings.html#class-editorsettings-property-interface-touchscreen-increase-scrollbar-touch-area] editor setting.
- For 2D projects, the block coding plugin [https://godotengine.org/asset-library/asset/3095] can provide a block-based visual alternative to composing scripts when lacking a connected hardware keyboard.

Multi-tasking

- On smaller devices, enabling and using picture-in-picture (PiP) mode provides the ability to easily transition between the Editor and the Play window.

PiP can be enabled via the run/window_placement/play_window_pip_mode [https://docs.godotengine.org/en/latest/classes/class_editorsettings.html#class-editorsettings-property-run-window-placement-play-window-pip-mode] editor setting.
The run/window_placement/android_window [https://docs.godotengine.org/en/latest/classes/class_editorsettings.html#class-editorsettings-property-run-window-placement-android-window] editor setting can be used to specify whether the Play window should always launch in PiP mode.
Note: In PiP mode, the Play window does not have input access.
  - PiP can be enabled via the run/window_placement/play_window_pip_mode [https://docs.godotengine.org/en/latest/classes/class_editorsettings.html#class-editorsettings-property-run-window-placement-play-window-pip-mode] editor setting.
  - The run/window_placement/android_window [https://docs.godotengine.org/en/latest/classes/class_editorsettings.html#class-editorsettings-property-run-window-placement-android-window] editor setting can be used to specify whether the Play window should always launch in PiP mode.
  - Note: In PiP mode, the Play window does not have input access.

Projects sync

- Syncing projects via Git can be done by downloading an Android Git client.
We recommend the Termux terminal [https://termux.dev/en/], an Android terminal emulator which provides access to common terminal utilities such Git and SSH.

Note: To use Git with the Termux terminal, you'll need to grant WRITE permission to the terminal.
This can be done by running the following command [https://wiki.termux.com/wiki/Termux-setup-storage] from within the terminal: termux-setup-storage
  - Note: To use Git with the Termux terminal, you'll need to grant WRITE permission to the terminal.
This can be done by running the following command [https://wiki.termux.com/wiki/Termux-setup-storage] from within the terminal: termux-setup-storage

Plugins

- GDExtension plugins work as expected, but require the plugin developer to provide native Android binaries.

## Limitations & known issues

Here are the known limitations and issues of the Android editor:

- No C#/Mono support.
- No support for external script editors.
- While available, the Forward+ renderer is not recommended due to severe performance issues.
- UX not optimized for Android phones form-factor.
- Android Go devices [https://developer.android.com/guide/topics/androidgo] lacks
the All files access permission required for device read/write access.
As a workaround, when using an Android Go device, it's recommended to create new projects only in the Android Documents or Downloads directories.
- The editor doesn't properly resume when Don't keep activities is enabled in the Developer Options.
- There is a bug [https://github.com/godotengine/godot/issues/70751] with the Samsung keyboard that causes random input to be inserted when writing scripts.
It's recommended to use the Google keyboard (Gboard) [https://play.google.com/store/apps/details?id=com.google.android.inputmethod.latin] instead.

See also

See the
list of open issues on GitHub related to the Android editor [https://github.com/godotengine/godot/issues?q=is%3Aopen+is%3Aissue+label%3Aplatform%3Aandroid+label%3Atopic%3Aeditor] for a list of known bugs.
# Using the Web editor

There is a Web editor [https://editor.godotengine.org/] you can use to work
on new or existing projects.

Note

The web editor is in a preliminary stage. While its feature set may be
sufficient for educational purposes, it is currently not recommended for
production work. See Limitations below.

## Browser support

The Web editor requires support for WebAssembly's SharedArrayBuffer. This
is in turn required to support threading in the browser.

See System requirements for a list of supported web browsers.
Mobile browsers are supported, but won't provide an ideal experience
due to performance and input limitations.

The web editor only supports the Compatibility renderer, as there is no
stable way to run Vulkan applications on the web yet.

Note

If you run into performance issues on Firefox, try using a Chromium-based
browser as these may perform better in WebGL applications.

## Limitations

Due to limitations on the Godot or Web platform side, the following features
are currently missing:

- No C#/Mono support.
- No GDExtension support.
- No debugging support. This means GDScript debugging/profiling, live scene
editing, the Remote Scene tree dock and other features that rely on the debugger
protocol will not work.
- No project exporting. As a workaround, you can download the project source
using Project > Tools > Download Project Source and export it using a
native version of the Godot editor [https://godotengine.org/download].
- The editor won't warn you when closing the tab with unsaved changes.
- No lightmap baking support. You can still use existing lightmaps if they were
baked with a native version of the Godot editor
(e.g. by importing an existing project).

The following features are unlikely to be supported due to inherent limitations
of the Web platform:

- No support for external script editors.
- No support for Android one-click deploy.

See also

See the
list of open issues on GitHub related to the web editor [https://github.com/godotengine/godot/issues?q=is%3Aopen+is%3Aissue+label%3Aplatform%3Aweb+label%3Atopic%3Aeditor]
for a list of known bugs.

## Importing a project

To import an existing project, the current process is as follows:

- Specify a ZIP file to preload on the HTML5 filesystem using the
Preload project ZIP input.
- Run the editor by clicking Start Godot editor.
The Godot Project Manager should appear after 10-20 seconds.
On slower machines or connections, loading may take up to a minute.
- In the dialog that appears at the middle of the window, specify a name for
the folder to create then click the Create Folder button
(it doesn't have to match the ZIP archive's name).
- Click Install & Edit and the project will open in the editor.

Attention

It's important to place the project folder somewhere in /home/web_user/.
If your project folder is placed outside /home/web_user/, you will
lose your project when closing the editor!

When you follow the steps described above, the project folder will always be
located in /home/web_user/projects, keeping it safe.

## Editing and running a project

Unlike the native version of Godot, the web editor is constrained to a single
window. Therefore, it cannot open a new window when running the project.
Instead, when you run the project by clicking the Run button or pressing
F5, it will appear to "replace" the editor window.

The web editor offers an alternative way to deal with the editor and game
windows (which are now "tabs"). You can switch between the Editor and
Game tabs using the buttons on the top. You can also close the running game
or editor by clicking the × button next to those tabs.

## Where are my project files?

Due to browser security limitations, the editor will save the project files to
the browser's IndexedDB storage. This storage isn't accessible as a regular folder
on your machine, but is abstracted away in a database.

You can download the project files as a ZIP archive by using
Project > Tools > Download Project Source. This can be used to export the
project using a native Godot editor [https://godotengine.org/download],
since exporting from the web editor isn't supported yet.

In the future, it may be possible to use the
HTML5 FileSystem API [https://developer.mozilla.org/en-US/docs/Web/API/FileSystem]
to store the project files on the user's filesystem as the native editor would do.
However, this isn't implemented yet.
# Command line tutorial

Some developers like using the command line extensively. Godot is
designed to be friendly to them, so here are the steps for working
entirely from the command line. Given the engine relies on almost no
external libraries, initialization times are pretty fast, making it
suitable for this workflow.

Note

On Windows and Linux, you can run a Godot binary in a terminal by specifying
its relative or absolute path.

On macOS, the process is different due to Godot being contained within a
.app bundle (which is a folder, not a file). To run a Godot binary
from a terminal on macOS, you have to cd to the folder where the Godot
application bundle is located, then run Godot.app/Contents/MacOS/Godot
followed by any command line arguments. If you've renamed the application
bundle from Godot to another name, make sure to edit this command line
accordingly.

## Command line reference

Legend

- Available in editor builds, debug export templates and release export templates.
- Available in editor builds and debug export templates only.
- Only available in editor builds, and export templates compiled with disable_path_overrides=false.
- Only available in editor builds.

Note that unknown command line arguments have no effect whatsoever. The engine
will not warn you when using a command line argument that doesn't exist with a
given build type.

General options

Command | Description
-h, --help | Display the list of command line options.
--version | Display the version string.
-v, --verbose | Use verbose stdout mode.
-q, --quiet | Quiet mode, silences stdout messages. Errors are still displayed.
--no-header | Do not print engine version and rendering method header on startup.

Run options

Command | Description
--, ++ | Separator for user-provided arguments. Following arguments are not used by the engine, but can be read from OS.get_cmdline_user_args().
-e, --editor | Start the editor instead of running the scene.
-p, --project-manager | Start the Project Manager, even if a project is auto-detected.
--recovery-mode | "Start the editor in recovery mode, which disables features that can typically cause startup crashes, such as tool scripts, editor plugins,
GDExtension addons, and others.
--debug-server  | Start the editor debug server (://[:], e.g. tcp://127.0.0.1:6007)
--dap-port  | Use the specified port for the GDScript Debug Adapter Protocol. Recommended port range [1024, 49151].
--lsp-port  | Use the specified port for the GDScript Language Server Protocol. Recommended port range [1024, 49151].
--quit | Quit after the first iteration.
--quit-after | Quit after the given number of iterations. Set to 0 to disable.
-l, --language  | Use a specific locale.  follows the format language_Script_COUNTRY_VARIANT where language is a 2 or 3-letter language code in
lowercase and the rest is optional. See Locale codes for more details.
--path  | Path to a project ( must contain a "project.godot" file).
--scene  | Path or UID of a scene in the project that should be started.
--main-pack  | Path to a pack (.pck) file to load.
--render-thread  | Render thread mode ("unsafe", "safe", "separate"). See Thread Model
for more details.
--remote-fs  | Remote filesystem ([:] address).
--remote-fs-password  | Password for remote filesystem.
--audio-driver  | Audio driver. Use --help first to display the list of available drivers.
--display-driver  | Display driver (and rendering driver). Use --help first to display the list of available drivers.
--audio-output-latency  | Override audio output latency in milliseconds (default is 15 ms). Lower values make sound playback more reactive but increase CPU usage, and may
result in audio cracking if the CPU can't keep up.
--rendering-method  | Renderer name. Valid values are forward_plus, mobile, and gl_compatibility. Requires driver support.
--rendering-driver  | Rendering driver (depends on display driver). Use --help first to display the list of available drivers.
--gpu-index  | Use a specific GPU (only available on the Forward+/Mobile renderers; run with --verbose to get available device list).
--text-driver  | Text driver (Fonts, BiDi, shaping).
--tablet-driver  | Pen tablet input driver.
--headless | Enable headless mode (--display-driver headless --audio-driver Dummy). Useful for servers and with --script.
--log-file | Write output/error log to the specified path instead of the default location defined by the project.  path should be absolute or
relative to the project directory.
--write-movie  | Run the engine in a way that a movie is written (usually with .avi or .png extension).
--fixed-fps is forced when enabled, but can be used to change movie FPS.
--disable-vsync can speed up movie writing but makes interaction more difficult.
--quit-after can be used to specify the number of frames to write.

Display options

Command | Description
-f, --fullscreen | Request fullscreen mode.
-m, --maximized | Request a maximized window.
-w, --windowed | Request windowed mode.
-t, --always-on-top | Request an always-on-top window.
--resolution x | Request window resolution.
--position , | Request window position.
--screen  | Request window screen.
--single-window | Use a single window (no separate subwindows).
--xr-mode  | Select XR mode ("default", "off", "on").
--wid  | Request parented to window.
--accessibility  | Select accessibility mode ['auto" (when screen reader is running,
default), "always", "disabled'].

Debug options

Command | Description
-d, --debug | Debug (local stdout debugger).
-b, --breakpoints | Breakpoint list as source::line comma-separated pairs, no spaces (use %20 instead).
--ignore-error-breaks | If debugger is connected, prevents sending error breakpoints.
--profiling | Enable profiling in the script debugger.
--gpu-profile | Show a GPU profile of the tasks that took the most time during frame rendering.
--gpu-validation | Enable graphics API validation layers for debugging.
--gpu-abort | Abort on GPU errors (usually validation layer errors), may help see the problem if your system freezes.
--generate-spirv-debug-info | Generate SPIR-V debug information. This allows source-level shader debugging with RenderDoc.
--extra-gpu-memory-tracking | Enables additional memory tracking (see class reference for
RenderingDevice.get_driver_and_device_memory_report() and linked methods). Currently only implemented for
Vulkan. Enabling this feature may cause crashes on some systems due to buggy drivers or bugs in the Vulkan
Loader. See https://github.com/godotengine/godot/issues/95967
--accurate-breadcrumbs | Force barriers between breadcrumbs. Useful for narrowing down a command causing GPU resets. Currently
only implemented for Vulkan.
--remote-debug  | Remote debug (://[:], e.g. tcp://127.0.0.1:6007).
--single-threaded-scene | Scene tree runs in single-threaded mode. Sub-thread groups are disabled and run on the main thread.
--debug-collisions | Show collision shapes when running the scene.
--debug-paths | Show path lines when running the scene.
--debug-navigation | Show navigation polygons when running the scene.
--debug-avoidance | Show navigation avoidance debug visuals when running the scene.
--debug-stringnames | Print all StringName allocations to stdout when the engine quits.
--debug-canvas-item-redraw | Display a rectangle each time a canvas item requests a redraw (useful to troubleshoot low processor
mode).
--max-fps  | Set a maximum number of frames per second rendered (can be used to limit power usage). A value of 0
results in unlimited framerate.
--frame-delay  | Simulate high CPU load (delay each frame by  milliseconds). Do not use as a FPS limiter; use
--max-fps instead.
--time-scale  | Force time scale (higher values are faster, 1.0 is normal speed).
--disable-vsync | Forces disabling of vertical synchronization, even if enabled in the project settings.
Does not override driver-level V-Sync enforcement.
--disable-render-loop | Disable render loop so rendering only occurs when called explicitly from script.
--disable-crash-handler | Disable crash handler when supported by the platform code.
--fixed-fps  | Force a fixed number of frames per second. This setting disables real-time synchronization.
--delta-smoothing  | Enable or disable frame delta smoothing ("enable", "disable").
--print-fps | Print the frames per second to the stdout.
--editor-pseudolocalization | Enable pseudolocalization for the editor and the project manager.

Standalone tools

Command | Description
-s, --script  | Run a script.  must be a resource path relative to the project (myscript.gd will be interpreted as res://my_script.gd)
or an absolute filesystem path (for example, on Windows: C:/tmp/my_script.gd).
--main-loop  | Run a MainLoop specified by its global class name.
--check-only | Only parse for errors and quit (use with --script).
--import | Starts the editor, waits for any resources to be imported, and then quits. Implies --editor and --quit.
--export-release   | Export the project in release mode using the given preset and output path. The preset name should match one defined in "export_presets.cfg".
 should be absolute or relative to the project directory, and include the filename for the binary (e.g. "builds/game.exe"). The target
directory must exist.
--export-debug   | Like --export-release, but use debug template. Implies --import.
--export-pack   | Like --export-release, but only export the game pack for the given preset. The  extension determines whether it will be in PCK
or ZIP format. Implies --import.
--export-patch   | Export pack with changed files only. See --export-pack description for other considerations.
--patches  | List of patches to use with --export-patch. The list is comma-separated.
--install-android-build-template | Install the Android build template. Used in conjunction with --export-release or --export-debug.
--convert-3to4 [] [] | Convert project from Godot 3.x to Godot 4.x.
--validate-conversion-3to4 [] [] | Show what elements will be renamed when converting project from Godot 3.x to Godot 4.x.
--doctool [] | Dump the engine API reference to the given  in XML format, merging if existing files are found.
--no-docbase | Disallow dumping the base types (used with --doctool).
--gdextension-docs | Rather than dumping the engine API, generate API reference from all the GDExtensions loaded in the current project (used with
--doctool).
--gdscript-docs  | Rather than dumping the engine API, generate API reference from the inline documentation in the GDScript files found in 
(used with --doctool).
--build-solutions | Build the scripting solutions (e.g. for C# projects). Implies --editor and requires a valid project to edit.
--dump-gdextension-interface | Generate GDExtension header file "gdextension_interface.h" in the current folder. This file is the base file required to implement
a GDExtension.
--dump-gdextension-interface-json | Generate a JSON dump of the GDExtension interface named "gdextension_interface.json" in the current folder.
--dump-extension-api | Generate JSON dump of the Godot API for GDExtension bindings named "extension_api.json" in the current folder.
--dump-extension-api-with-docs | Generate JSON dump of the Godot API like the previous option, but including documentation.
--validate-extension-api  | Validate an extension API file dumped (with the option above) from a previous version of the engine to ensure API compatibility.
If incompatibilities or errors are detected, the return code will be non-zero.
--benchmark | Benchmark the run time and print it to console.
--benchmark-file  | Benchmark the run time and save it to a given file in JSON format. The path should be absolute.
--test [--help] | Run unit tests (requires compiling the engine with tests=yes). Use --test --help for more information.

## Path

It is recommended to place your Godot editor binary in your PATH environment
variable, so it can be executed easily from any place by typing godot.
You can do so on Linux by placing the Godot binary in /usr/local/bin and
making sure it is called godot (case-sensitive).

To achieve this on Windows or macOS easily, you can install Godot using
Scoop [https://scoop.sh] (on Windows) or Homebrew [https://brew.sh]
(on macOS). This will automatically make the copy of Godot installed
available in the PATH:

```
# Add "Extras" bucket
scoop bucket add extras
# Standard editor:
scoop install godot
# Editor with C# support (will be available as `godot-mono` in `PATH`):
scoop install godot-mono
```

```
# Standard editor:
brew install godot
# Editor with C# support (will be available as `godot-mono` in `PATH`):
brew install godot-mono
```

## Setting the project path

Depending on where your Godot binary is located and what your current
working directory is, you may need to set the path to your project
for any of the following commands to work correctly.

When running the editor, this can be done by giving the path to the project.godot file
of your project as either the first argument, like this:

```
godot path_to_your_project/project.godot [other] [commands] [and] [args]
```

For all commands, this can be done by using the --path argument:

```
godot --path path_to_your_project [other] [commands] [and] [args]
```

For example, the full command for exporting your game (as explained below) might look like this:

```
godot --headless --path path_to_your_project --export-release my_export_preset_name game.exe
```

When starting from a subdirectory of your project, use the --upwards argument for Godot to
automatically find the project.godot file by recursively searching the parent directories.

For example, running a scene (as explained below) nested in a subdirectory might look like this
when your working directory is in the same path:

```
godot --upwards nested_scene.tscn
```

## Creating a project

Creating a project from the command line can be done by navigating the
shell to the desired place and making a project.godot file.

```
mkdir newgame
cd newgame
touch project.godot
```

The project can now be opened with Godot.

## Running the editor

Running the editor is done by executing Godot with the -e flag. This
must be done from within the project directory or by setting the project path as explained above,
otherwise the command is ignored and the Project Manager appears.

```
godot -e
```

When passing in the full path to the project.godot file, the -e flag may be omitted.

If a scene has been created and saved, it can be edited later by running
the same code with that scene as argument.

```
godot -e scene.tscn
```

## Erasing a scene

Godot is friends with your filesystem and will not create extra metadata files.
Use rm to erase a scene file. Make sure nothing references that scene.
Otherwise, an error will be thrown upon opening the project.

```
rm scene.tscn
```

## Running the game

To run the game, execute Godot within the project directory or with the project path as explained above.

```
godot
```

Note that passing in the project.godot file will always run the editor instead of running the game.

When a specific scene needs to be tested, pass that scene to the command line.

```
godot scene.tscn
```

## Debugging

Catching errors in the command line can be a difficult task because they
scroll quickly. For this, a command line debugger is provided by adding
-d. It works for running either the game or a single scene.

```
godot -d
```

```
godot -d scene.tscn
```

## Exporting

Exporting the project from the command line is also supported. This is
especially useful for continuous integration setups.

Note

Using the --headless command line argument is required on platforms
that do not have GPU access (such as continuous integration). On platforms
with GPU access, --headless prevents a window from spawning while the
project is exporting.

```
# `godot` must be a Godot editor binary, not an export template.
# Also, export templates must be installed for the editor
# (or a valid custom export template must be defined in the export preset).
godot --headless --export-release "Linux/X11" /var/builds/project
godot --headless --export-release Android /var/builds/project.apk
```

The preset name must match the name of an export preset defined in the
project's export_presets.cfg file. If the preset name contains spaces or
special characters (such as "Windows Desktop"), it must be surrounded with quotes.

To export a debug version of the game, use the --export-debug switch instead
of --export-release. Their parameters and usage are the same.

To export only a PCK file, use the --export-pack option followed by the
preset name and output path, with the file extension, instead of
--export-release or --export-debug. The output path extension determines
the package's format, either PCK or ZIP.

Warning

When specifying a relative path as the path for --export-release, --export-debug
or --export-pack, the path will be relative to the directory containing
the project.godot file, not relative to the current working directory.

## Running a script

It is possible to run a .gd script from the command line.
This feature is especially useful in large projects, e.g. for batch
conversion of assets or custom import/export.

The script must inherit from SceneTree or MainLoop.

Here is an example sayhello.gd, showing how it works:

```python
#!/usr/bin/env -S godot -s
extends SceneTree
func _init():
    print("Hello!")
    quit()
```

And how to run it:

```
# Prints "Hello!" to standard output.
godot -s sayhello.gd
```

If no project.godot exists at the path, current path is assumed to be the
current working directory (unless --path is specified).

The script path will be interpreted as a resource path relative to
the project, here res://sayhello.gd. You can also use an absolute
filesystem path instead, which is useful if the script is located
outside of the project directory.

The first line of sayhello.gd above is commonly referred to as
a shebang. If the Godot binary is in your PATH as godot,
it allows you to run the script as follows in modern Linux
distributions, as well as macOS:

```
# Mark script as executable.
chmod +x sayhello.gd
# Prints "Hello!" to standard output.
./sayhello.gd
```

If the above doesn't work in your current version of Linux or macOS, you can
always have the shebang run Godot straight from where it is located as follows:

```
#!/usr/bin/godot -s
```
# Using an external text editor

This page explains how to code using an external text editor.

Note

To code C# in an external editor, see
the C# guide to configure an external editor.

Godot can be used with an external text editor, such as Sublime Text or Visual
Studio Code. Browse to the relevant editor settings:
Editor > Editor Settings > Text Editor > External

![Text Editor > External section of the Editor Settings](../../_images/editor_external_editor_settings.png)

Text Editor > External section of the Editor Settings

There are two text fields: the executable path and command-line flags. The flags
allow you to integrate the editor with Godot, passing it the file path to open
and other relevant arguments. Godot will replace the following placeholders in
the flags string:

Field in Exec Flags | Is replaced with
{project} | The absolute path to the project directory
{file} | The absolute path to the file
{col} | The column number of the error
{line} | The line number of the error

Some example Exec Flags for various editors include:

Editor | Exec Flags
Geany/Kate | {file} --line {line} --column {col}
Atom | {file}:{line}
JetBrains Rider | {project} --line {line} {file}
Visual Studio Code | {project} --goto {file}:{line}:{col}
Vim (gVim) | "+call cursor({line}, {col})" {file}
Emacs | emacs +{line}:{col} {file}
Sublime Text/Zed | {project} {file}:{line}:{col}
Visual Studio* | /edit "{file}"

*: Arguments are not automatically detected, so you must fill them in manually.

Since Godot 4.5, Exec Flags are automatically detected for all editors
listed above (unless denoted with an asterisk). You don't need to paste them
from this page for it to work, unless your editor has an executable name not
recognized automatically (e.g. a fork of an editor listed here).

Note

For Visual Studio Code on Windows, you will have to point to the code.cmd
file.

For Emacs, you can call emacsclient instead of emacs if
you use the server mode.

For Visual Studio, you will have to open the solution file .sln
manually to get access to the IDE features. Additionally, it will not go to a specific line.

## Automatically reloading your changes

To have the Godot Editor automatically reload any script that has been changed by an external text editor,
enable Editor > Editor Settings > Text Editor > Behavior > Auto Reload Scripts on External Change.

## Using External Editor in Debugger

Using external editor in debugger is determined by a separate option in settings.
For details, see Script editor debug tools and options.

## Official editor plugins

We have official plugins for the following code editors:

- Visual Studio Code [https://github.com/godotengine/godot-vscode-plugin]
- Emacs [https://github.com/godotengine/emacs-gdscript-mode]

## LSP/DAP support

Godot supports the Language Server Protocol [https://microsoft.github.io/language-server-protocol/] (LSP) for code completion and the Debug Adapter Protocol [https://microsoft.github.io/debug-adapter-protocol/] (DAP) for debugging. You can check the LSP client list [https://microsoft.github.io/language-server-protocol/implementors/tools/] and DAP client list [https://microsoft.github.io/debug-adapter-protocol/implementors/tools/] to find if your editor supports them. If this is the case, you should be able to take advantage of these features without the need of a custom plugin.

To use these protocols, a Godot instance must be running on your current project. You should then configure your editor to communicate to the running adapter ports in Godot, which by default are 6005 for LSP, and 6006 for DAP. You can change these ports and other settings in the Editor Settings, under the Network > Language Server and Network > Debug Adapter sections respectively.

Below are some configuration steps for specific editors:

### Visual Studio Code

You need to install the official Visual Studio Code plugin [https://github.com/godotengine/godot-vscode-plugin].

For LSP, follow these instructions [https://github.com/godotengine/godot-vscode-plugin#gdscript_lsp_server_port] to change the default LSP port. The connection status can be checked on the status bar:

![../../_images/lsp_vscode_status.png](../../_images/lsp_vscode_status.png)

For DAP, specify the debugServer property in your launch.json file:

```javascript
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": "GDScript Godot",
            "type": "godot",
            "request": "launch",
            "project": "${workspaceFolder}",
            "port": 6007,
            "debugServer": 6006,
        }
    ]
}
```

### Emacs

Check the official instructions to configure LSP [https://github.com/godotengine/emacs-gdscript-mode#auto-completion-with-the-language-server-protocol-lsp], and DAP [https://github.com/godotengine/emacs-gdscript-mode#using-the-debugger].
# Using the engine compilation configuration editor

Godot comes with a large set of built-in features. While this is convenient,
this also means its binary size is larger than it could be, especially
for projects that only use a small portion of its feature set.

To help reduce binary size, it is possible to compile custom export templates
with certain features disabled. This is described in detail in Optimizing a build for size.
However, determining which features need to be disabled can be a tedious task.
The engine compilation configuration editor aims to address this
by providing an interface to view and manage these features easily,
while also being able to detect the features currently being used in the project.

The Project > Tools > Engine Compilation Configuration Editor
allows you to create and manage build profiles for your Godot project.

From now on, you have two possibilities:

- View the list and manually uncheck features that you don't need.
- Use the Detect from Project button to automatically detect features
currently used in the project and disable unused features. Note that this will
override the existing list of features, so if you have manually unchecked some
items, their state will be reset based on whether the project actually
uses the feature.

![Opening the Engine Compilation Configuration Editor](../../_images/engine_compilation_configuration_editor_detect.png)

Opening the Engine Compilation Configuration Editor

Once you click Detect from Project, the project detection step will run.
This can take from a few seconds up to several minutes depending on the project size.
Once detection is complete, you'll see an updated list of features with some features disabled:

![Updated features list after using feature detection (example from the 3D platformer demo)](../../_images/engine_compilation_configuration_editor_detected.png)

Updated features list after using feature detection (example from the 3D platformer demo)

Warning

Unchecking features in this dialog will not reduce binary size directly on export.
Since it is only possible to actually remove features from the binary at compile-time,
you still need to compile custom export templates with the build profile specified
to actually benefit from the engine compilation configuration editor.

You can now save the build profile by clicking Save As at the top.
The build profile can be saved in any location, but it's a good idea to
save it somewhere in your project folder and add it to version control to be able
to go back to it later when needed. This also allows using version control
to track changes to the build profile.

The build profile is a JSON file (and .gdbuild extension) that looks like this
after detection in the above example:

```gdscript
{
    "disabled_build_options": {
        "disable_navigation_3d": true,
        "disable_xr": true,
        "module_godot_physics_3d_enabled": false,
        "module_msdfgen_enabled": false,
        "module_openxr_enabled": false
    },
    "disabled_classes": [
        "AESContext",
        ...
        "ZIPReader"
    ],
    "type": "build_profile"
}
```

This file can be passed as a SCons option when compiling
export templates:

```gdscript
scons target=template_release build_profile=/path/to/profile.gdbuild
```

The buildsystem will use this to disable unused classes and reduce binary size as a result.

## Limitations

The Detect from Project functionality relies on reading the project's scenes and scripts.
It will not be able to detect used features in the following scenarios:

- Features that are used in GDScripts that are procedurally created then run at runtime.
- Features that are used in expressions.
- Features that are used in GDExtensions, unless the language binding
allows for defining used classes and the extension makes use of the functionality.
See GH-104129 [https://github.com/godotengine/godot/pull/104129] for details.
- Features that are used in external PCKs loaded at runtime.
- Certain edge cases may exist. If unsure, please
open an issue on GitHub [https://github.com/godotengine/godot/issues]
with a minimal reproduction project attached.

See also

You can achieve further size reductions by passing other options that reduce binary size.
See Optimizing a build for size for more information.
# Managing editor features

## Introduction

In certain situations, it may be desirable to limit what features can be used
in the Godot editor. For example, a UI designer on a team who doesn't need to
see 3D features, or an educator slowly introducing features to students. Godot
has a built-in system called "feature profiles" to do this.

With feature profiles, major features and nodes can be hidden from the editor.
This only hides parts of the interface and does not actually remove support for
these features, so scenes and scripts relying on those features will still work fine.
This also means feature profiles are not an optimization technique. For
information on how to optimize Godot see Performance.

## Creating a profile

To manage editor features go to Editor > Manage Editor Features. This
will open the Manage Editor Feature Profiles window. By default there
will be no profile. Click on Create Profile and give it a name. You will
then see a list of all the features in the Godot editor.

![../../_images/configure_profile.png](../../_images/configure_profile.png)

The first section allows major editor features to be removed, such as the 3D
editor or scripting editor. Below the main features is every class and node in
Godot, which can be disabled as well. Click on a node and all of its properties
and options will be listed in the Extra Items box, these can all be
individually disabled.

![../../_images/node_features.png](../../_images/node_features.png)

## Sharing a profile

To share profiles between editors click on the Export button. Save the custom
profile somewhere as a .profile file. To use this in another editor open that
editor's Manage Editor Feature Profiles window and click import, then select the
.profile file.

This process is potentially cumbersome however if a large amount of computers need
custom profiles. As an alternative, you can enable self-contained mode for Godot,
which allows putting all editor configuration in the same folder as the editor binary.
See Self-contained mode for details.
