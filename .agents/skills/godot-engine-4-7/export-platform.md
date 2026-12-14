# Exporting projects

## Why export?

Originally, Godot did not have any means to export projects. The
developers would compile the proper binaries and build the packages for
each platform manually.

When more developers (and even non-programmers) started using it, and
when our company started taking more projects at the same time, it
became evident that this was a bottleneck.

### On PC

Distributing a game project on PC with Godot is rather easy. Drop
the Godot binary in the same directory as the project.godot file,
then compress the project directory and you are done.

It sounds simple, but there are probably a few reasons why the developer
may not want to do this. The first one is that it may not be desirable
to distribute loads of files. Some developers may not like curious users
peeking at how the game was made, others may find it inelegant, and so on.
Another reason is that the developer might prefer a specially-compiled
binary, which is smaller in size, more optimized and does not include
tools like the editor and debugger.

Finally, Godot has a simple but efficient system for
creating DLCs as extra package files.

### On mobile

The same scenario on mobile platforms is a little worse.
To distribute a project on those devices, a binary for each of
those platforms is built, then added to a native project together
with the game data.

This can be troublesome because it means that the developer must be
familiarized with the SDK of each platform before even being able to
export. While learning each SDK is always encouraged, it can be
frustrating to be forced to do it at an undesired time.

There is also another problem with this approach: different devices
prefer some data in different formats to run. The main example of this
is texture compression. All PC hardware uses S3TC (BC) compression and
that has been standardized for more than a decade, but mobile devices
use different formats for texture compression, such as ETC1 and ETC2.

## Export menu

After many attempts at different export workflows, the current one has
proven to work the best. At the time of this writing, not all platforms are
supported yet, but the supported platforms continue to grow.

To open the export menu, click the Export button:

![../../_images/export.png](../../_images/export.png)

The export menu will open. However, it will be completely empty.
This is because we need to add an export preset.

![../../_images/export_dialog.png](../../_images/export_dialog.png)

To create an export preset, click the Add… button at the top
of the export menu. This will open a drop-down list of platforms
to choose from for an export preset.

![../../_images/export_preset.png](../../_images/export_preset.png)

The default options are often enough to export, so tweaking them is
usually not necessary. However, many platforms require additional
tools (SDKs) to be installed to be able to export. Additionally, Godot
needs export templates installed to create packages. The export menu
will complain when something is missing and will not allow the user to
export for that platform until they resolve it:

![../../_images/export_error.png](../../_images/export_error.png)

At that time, the user is expected to come back to the documentation and follow
instructions on how to properly set up that platform.

The buttons at the bottom of the menu allow you to export the project in a few
different ways:

- Export All: Export the project as a playable build (Godot executable and project data)
for all the presets defined. All presets must have an Export Path defined for this
to work.
- Export Project: Export the project as a playable build
(Godot executable and project data) for the selected preset.
- Export PCK/ZIP: Export the project resources as a PCK or ZIP package.
This is not a playable build, it only exports the project data without a Godot executable.

### Export templates

Export templates must be installed to export projects. To manage your export
templates go to Editor > Manage Export Templates....

![../../_images/export_templates.png](../../_images/export_templates.png)

This will open the export template manager.

![../../_images/export_template_manager.png](../../_images/export_template_manager.png)

Here you can see all export templates that are and aren't installed. There are two
ways to install export templates. First, you can check the box for the platform and
architecture you want to use, then click the Install Selected Templates
button.

Note

If you're unsure which architecture you need, check your platform's export
page for a detailed description.

Below the platform options there's another option called ICU Data. This is required for
emojis and the following languages:

- Burmese
- Chinese
- Japanese
- Korean
- Central Khmer
- Lao
- Thai

If you click the button in the upper right of the window, you can install templates
from a TPZ file (essentially a ZIP archive). You can download a TPZ file of all
export templates from the download page of the website [https://www.godotengine.org/download].

There is no inherent advantage to using the TPZ file for all platforms,
functionality is identical, and it will take up more space compared to only
There is no inherent advantage to using the TPZ file for all platforms. It is functionally identical, and it will take up more space compared to only
selecting what you need.

### Resource options

When exporting, Godot makes a list of all the files to export and then
creates the package. There are 5 different modes for exporting:

- Export all resources in the project
- Export selected scenes (and dependencies)
- Export selected resources (and dependencies)
- Export all resources in the project except resources checked below
- Export as dedicated server

![../../_images/export_resources.png](../../_images/export_resources.png)

Export all resources in the project will export every resource in the
project. Export selected scenes and Export selected resources gives
you a list of the scenes or resources in the project, and you have to
select every scene or resource you want to export.

![../../_images/export_selected.png](../../_images/export_selected.png)

Export all resources in the project except resources checked below does
exactly what it says, everything will be exported except for what you select
in the list.

Export as dedicated server will remove all visuals from a project and replace
them with a placeholder. This includes Cubemap, CubemapArray, Material, Mesh,
Texture2D, Texture2DArray, Texture3D. You can also go into the list of files and
specify specific visual resources that you do wish to keep.

Note

Files and folders whose name begin with a period will never be included in
the exported project. This is done to prevent version control folders like
.git from being included in the exported PCK file.

Below the list of resources are two filters that can be setup. The first allows
non-resource files such as .txt, .json and .csv to be exported with
the project. The second filter can be used to exclude every file of a certain
type without manually deselecting every one. For example, .png files.

## Configuration files

The export configuration is stored in two files that can both be found in the project
directory:

- export_presets.cfg: This file contains the vast majority of the export
configuration and can be safely committed to version control. There is nothing
in here that you would normally have to keep secret.
- .godot/export_credentials.cfg: This file contains export options that are
considered confidential, like passwords and encryption keys. It should generally
not be committed to version control or shared with others unless you know
exactly what you are doing.

Since the credentials file is usually kept out of version control systems, some
export options will be missing if you clone the project to a new machine. The easiest
way to deal with this is to copy the file manually from the old location to the new one.

## Exporting from the command line

In production, it is useful to automate builds, and Godot supports this
with the --export-release and --export-debug command line parameters.
Exporting from the command line still requires an export preset to define
the export parameters. A basic invocation of the command would be:

```
godot --export-release "Windows Desktop" some_name.exe
```

This will export to some_name.exe, assuming there is a preset
called "Windows Desktop" and the template can be found. (The export preset name
must be written within quotes if it contains spaces or special characters.)
The output path is relative to the project path or absolute;
it does not respect the directory the command was invoked from.

The output file extension should match the one used by the Godot export process:

- Windows: .exe
- macOS: .app or .zip (or .dmg when exporting from macOS)
- Linux: Any extension (including none). .x86_64 is typically used for 64-bit x86 binaries.
- HTML5: .zip
- Android: .apk
- iOS: .zip

You can also configure it to export only the PCK or ZIP file, allowing
a single exported main pack file to be used with multiple Godot executables.
When doing so, the export preset name must still be specified on the command line:

```
godot --export-pack "Windows Desktop" some_name.pck
```

It is often useful to combine the --export-release flag with the --path
flag, so that you do not need to cd to the project folder before running
the command:

```
godot --path /path/to/project --export-release "Windows Desktop" some_name.exe
```

See also

See Command line tutorial for more information about using Godot
from the command line.

## PCK versus ZIP pack file formats

Each format has its upsides and downsides. PCK is the default and recommended
format for most use cases, but you may want to use a ZIP archive instead
depending on your needs.

PCK format:

- Uncompressed format. Larger file size, but faster to read/write.
- Not readable and writable using tools normally present on the user's
operating system, even though there are
third-party tools [https://github.com/hhyyrylainen/GodotPckTool]
to extract and create PCK files.

ZIP format:

- Compressed format. Smaller file size, but slower to read/write.
- Readable and writable using tools normally present on the user's operating system.
This can be useful to make modding easier (see also Exporting packs, patches, and mods).

Warning

Due to a known bug [https://github.com/godotengine/godot/pull/42123],
when using a ZIP file as a pack file, the exported binary will not try to use
it automatically. Therefore, you have to create a launcher script that
the player can double-click or run from a terminal to launch the project:

```
:: launch.bat (Windows)
@echo off
my_project.exe --main-pack my_project.zip
# launch.sh (Linux)
./my_project.x86_64 --main-pack my_project.zip
```

Save the launcher script and place it in the same folder as the exported binary.
On Linux, make sure to give executable permissions to the launcher script using
the command chmod +x launch.sh.
# Exporting packs, patches, and mods

## Use cases

Oftentimes, one would like to add functionality to one's game after it has been
deployed.

Examples of this include...

- Downloadable Content: the ability to add features and content to one's game.
- Patches: the ability to fix a bug that is present in a shipped product.
- Mods: grant other people the ability to create content for one's game.

These tools help developers to extend their development beyond the initial
release.

## Overview of PCK/ZIP files

Godot enables this via a feature called resource packs (PCK files,
with the .pck extension, or ZIP files).

Advantages:

- incremental updates/patches
- offer DLCs
- offer mod support
- no source code disclosure needed for mods
- more modular project structure
- users don't have to replace the entire game

The first part of using them involves exporting and delivering the project to
players. Then, when one wants to add functionality or content later on, they
just deliver the updates via PCK/ZIP files to the users.

PCK/ZIP files usually contain, but are not limited to:

- scripts
- scenes
- shaders
- models
- textures
- sound effects
- music
- any other asset suitable for import into the game

The PCK/ZIP files can even be an entirely different Godot project, which the
original game loads in at runtime.

It is possible to load both PCK and ZIP files as additional packs at the same time.
See PCK versus ZIP pack file formats for a comparison of the two formats.

See also

If you want to load loose files at runtime (not packed in a PCK or ZIP by Godot),
consider using Runtime file loading and saving instead.
This is useful for loading user-generated content that is not made with Godot,
without requiring users to pack their mods into a specific file format.

The downside of this approach is that it's less transparent to the game logic,
as it will not benefit from the same resource management as PCK/ZIP files.

## Security concerns

It is important to note that loading PCK files for patches, mods, or extra content
like expansions, will require you to code a system to automatically load files based
on their location, and possibly name. This is a security vulnerability in three
scenarios. One, a user downloads a mod with malicious code. Two, a malicious program
already exists on an end user's PC and has replaced the PCK file with a malicious
copy. Three, you are distributing patch PCK files through a game launcher and the
system has become compromised.

Take this into consideration when determining how to use PCK files in a project.
For situations where you have a patching system via a launcher, consider using
asymmetric cryptography. You could store the public key in the main PCK, and sign
patch or expansion PCK files with the private key. See the Crypto class
for more information.

## Copyright concerns

If you want to use PCK files to distribute extra paid content, such as expansions,
keep in mind that Godot provides no out-of-the-box way to prevent someone from
copying the PCK file, and putting it on another person's computer. Any kind of DRM
system is your responsibility to implement if that's what you want.

## Generating PCK files

In order to pack all resources of a project into a PCK file, open the project
and go to Project > Export, select an export preset, and click on
Export PCK/ZIP.

![../../_images/export_pck.png](../../_images/export_pck.png)

Another method would be to export from the command line
with --export-pack. The output file must with a .pck or .zip
file extension. The export process will build that type of file for the
chosen platform.

## Patch PCK files

### Generating Patch PCK files

To create a PCK file that only contains resources not present in the original
release of a project, you would create a patch PCK file. This could be used for
patches, mods, or expansions. For this to work you'll first need to have a PCK file
for your project at the point of its initial release.

To generate a patch PCK file, within the export menu, and with your desired preset
selected, click on the Patching tab. At the bottom is the Base Packs
section. Click on the Add Pack button, then navigate to the PCK file you
exported that contains everything in your project for its initial release.

Now, when you go to export a PCK file of your project again, if you have the
Export as Patch button selected, only resources that have changed
will be exported in the PCK file.

You can also add any patches you export to your base packs for future use. For
example, adding patch.pck will ensure that patch2.pck will not include any
resources from that first patch.

### Delta encoding

Patch PCK files can be made smaller through the use of delta encoding. This makes it
so that only the parts of a file that have been changed are updated. This does have a
drawback of longer load times for the resources that are updated, and each patch for
a resource cumulatively increases its load time.

There are two settings for delta encoding in addition to the filters:

- Delta Encoding Compression Level: Controls how much compression is applied to
the files. We do not recommend any more than the default of 19. Beyond that more
memory is needed for export and import for significantly fewer gains. Any positive
values will have the same decompression speed, however export will take
longer the higher the number is. Negative values enable fast mode, which
means larger files, but the decompression speed is higher.
- Delta Encoding Minimum Size Reduction: Controls how much size has to be saved
at minimum for compression to be used on an individual file. For example, at a
level of 10%, if the file size can only be reduced by 5%, then the file won't use
delta encoding.

The default compression level, 19, is the highest recommended level.

For the smallest patch size possible we recommend turning off compression for any
resources you want to patch. Even if your base PCK files were compressed that
shouldn't cause an issue.

There are several places compression can be disabled for different resources:

- Import settings related to compression on individually imported resources, such as
translation or 3D model files
- Compress Binary Resources in the editor settings
- GDScript Export Mode in the Scripts tab of an export preset

Note

After disabling Compress Binary Resources you must delete the contents of
your projects .godot/imported/ folder, then closing and open the project
again to re-generate it.

It's important to note that when you export a delta encoded patch on top of previous
patches, the packs you list under Base Packs in the Patching tab
must be the exact same files that are loaded by the game at runtime, in the exact
order they are loaded in. Re-exporting previous versions may end up being slightly
different, due to non-determinism in Godot's export process, which can cause the
patching to fail. This only applies to delta encoded patches, regular ones don't
have this issue.

## Opening PCK or ZIP files at runtime

To load a PCK or ZIP file, one uses the ProjectSettings singleton. The following
example expects a mod.pck file in the directory of the game's executable.
The PCK or ZIP file contains a mod_scene.tscn test scene in its root.

```
func _your_function():
    # This could fail if, for example, mod.pck cannot be found.
    var success = ProjectSettings.load_resource_pack(OS.get_executable_path().get_base_dir().path_join("mod.pck"))
    if success:
        # Now one can use the assets as if they had them in the project from the start.
        var imported_scene = load("res://mod_scene.tscn")
```

```
private void YourFunction()
{
    // This could fail if, for example, mod.pck cannot be found.
    var success = ProjectSettings.LoadResourcePack(OS.GetExecutablePath().GetBaseDir().PathJoin("mod.pck"));
    if (success)
    {
        // Now one can use the assets as if they had them in the project from the start.
        var importedScene = (PackedScene)ResourceLoader.Load("res://mod_scene.tscn");
    }
}
```

Warning

By default, if you import a file with the same file path/name as one you
already have in your project, the imported one will replace it. This is
something to watch out for when creating DLC or mods. You can solve this
problem by using a tool that isolates mods to a specific mods subfolder.

However, it is also a way of creating patches for one's own game. A PCK/ZIP
file of this kind can fix the content of a previously loaded PCK/ZIP
(therefore, the order in which packs are loaded matters).

To opt out of this behavior, pass false as the second argument to
ProjectSettings.load_resource_pack().

Note

For a C# project, you need to build the DLL and place it in the project directory first.
Then, before loading the resource pack, you need to load its DLL as follows:
Assembly.LoadFile("mod.dll")

### Troubleshooting

If you are loading a resource pack and are not noticing any changes, it may be
due to the pack being loaded too late. This is particularly the case with menu
scenes that may preload other scenes using
preload(). This means that loading
a pack in the menu will not affect the other scene that was already preloaded.

To avoid this, you need to load the pack as early as possible.
To do so, create a new autoload script and
call ProjectSettings.load_resource_pack()
in the autoload script's _init() function, rather than _enter_tree()
or _ready().

## Modding considerations

If one wishes to support mods for their game, they will need their users to
create similarly exported files. Assuming the original game expects a
certain structure for the PCK's resources, and/or a certain interface for
its scripts, then one of two things has to be done.

1. The developer must document these expected structures/interfaces, expect modders to install Godot Engine, and then also expect
those modders to conform to the documentation's defined API when building
mod content for the game (so that it will work). Users would then use
Godot's built in exporting tools to create a PCK file, as detailed
above.
2. The developer uses Godot to build a GUI tool for adding their exact APIcontent to a project. This Godot tool must either run on a tools-enabled
build of the engine or have access to one (distributed alongside or
perhaps in the original game's files). The tool can then use the Godot
executable to export a PCK file from the command line with
OS.execute(). The game itself shouldn't
use a tool-build of the engine (for security), so it's best to keep
the modding tool and game separate.
# Feature tags

## Introduction

Godot has a special system to tag availability of features.
Each feature is represented as a string, which can refer to many of the following:

- Platform name.
- Platform architecture (64-bit or 32-bit, x86 or ARM).
- Platform type (desktop, mobile, Web).
- Supported texture compression algorithms on the platform.
- Whether a build is debug or release (debug includes the editor).
- Whether the project is running from the editor or a "standalone" binary.
- Many more things.

Features can be queried at runtime from the singleton API by calling:

```
OS.has_feature(name)
```

```
OS.HasFeature(name);
```

OS feature tags are used by GDExtension to determine which libraries to load.
For example, a library for linux.debug.editor.x86_64 will be
loaded only on a debug editor build for Linux x86_64.

## Default features

Here is a list of most feature tags in Godot. Keep in mind they are case-sensitive:

Feature tag | Description
android | Running on Android (but not within a Web browser)
bsd | Running on *BSD (but not within a Web browser)
linux | Running on Linux (but not within a Web browser)
macos | Running on macOS (but not within a Web browser)
ios | Running on iOS (but not within a Web browser)
visionos | Running on visionOS (but not within a Web browser)
windows | Running on Windows
linuxbsd | Running on Linux or *BSD
debug | Running on a debug build (including the editor)
release | Running on a release build
editor | Running on an editor build
editor_hint | Running on an editor build, and inside the editor
editor_runtime | Running on an editor build, and running the project
template | Running on a non-editor (export template) build
double | Running on a double-precision build
single | Running on a single-precision build
64 | Running on a 64-bit build (any architecture)
32 | Running on a 32-bit build (any architecture)
x86_64 | Running on a 64-bit x86 build
x86_32 | Running on a 32-bit x86 build
x86 | Running on an x86 build (any bitness)
arm64 | Running on a 64-bit ARM build
arm32 | Running on a 32-bit ARM build
arm | Running on an ARM build (any bitness)
rv64 | Running on a 64-bit RISC-V build
riscv | Running on a RISC-V build (any bitness)
ppc64 | Running on a 64-bit PowerPC build
ppc32 | Running on a 32-bit PowerPC build
ppc | Running on a PowerPC build (any bitness)
wasm64 | Running on a 64-bit WebAssembly build (not yet possible)
wasm32 | Running on a 32-bit WebAssembly build
wasm | Running on a WebAssembly build (any bitness)
mobile | Host OS is a mobile platform
pc | Host OS is a PC platform (desktop/laptop)
web | Host OS is a Web browser
nothreads | Running without threading support
threads | Running with threading support
web_android | Host OS is a Web browser running on Android
web_ios | Host OS is a Web browser running on iOS
web_linuxbsd | Host OS is a Web browser running on Linux or *BSD
web_macos | Host OS is a Web browser running on macOS
web_windows | Host OS is a Web browser running on Windows
etc | Textures using ETC1 compression are supported
etc2 | Textures using ETC2 compression are supported
s3tc | Textures using S3TC (DXT/BC) compression are supported
movie | Movie Maker mode is active
shader_baker | Project was exported with shader baking
enabled (only applies to the exported project, not when running in the editor)
dedicated_server | Project was exported as a dedicated server
(only applies to the exported project, not when running in the editor)

Warning

With the exception of texture compression, web_ and
movie feature tags, default feature tags are immutable.
This means that they will not change depending on runtime conditions.
For example, OS.has_feature("mobile") will return false
when running a project exported to Web on a mobile device.

To check whether a project exported to Web is running on a mobile device,
use OS.has_feature("web_android") or OS.has_feature("web_ios").

## Custom features

It is possible to add custom features to a build; use the relevant
field in the export preset used to generate it:

![../../_images/feature_tags1.png](../../_images/feature_tags1.png)

Note

Custom feature tags are only used when running the exported project
(including with One-click deploy). They are not used when
running the project from the editor, even if the export preset marked as
Runnable for your current platform has custom feature tags defined.

Custom feature tags are also not used in EditorExportPlugin
scripts. Instead, feature tags in EditorExportPlugin
will reflect the device the editor is currently running on.

## Overriding project settings

Features can be used to override specific configuration values in the Project Settings.
This allows you to better customize any configuration when doing a build.

In the following example, a different icon is added for the demo build of the game (which was
customized in a special export preset, which, in turn, includes only demo levels).

![The Project Settings panel](../../_images/feature_tags2.png)

The desired configuration is selected, which effectively copies its properties to the panel above (1). The "demo_build" feature tag is selected (2). The configuration is added to the project settings (3).

After overriding, a new field is added for this specific configuration.

![../../_images/feature_tags3.png](../../_images/feature_tags3.png)

Note

When using the
project settings "override.cfg" functionality
(which is unrelated to feature tags), remember that feature tags still apply.
Therefore, make sure to also override the setting with the desired feature
tag(s) if you want them to override base project settings on all platforms
and configurations.

## Default overrides

There are already a lot of settings that come with overrides by default; they can be found
in many sections of the project settings.

![../../_images/feature_tags4.png](../../_images/feature_tags4.png)

## Taking feature tags into account when reading project settings

By default, feature tags are not taken into account when reading project settings
using the typical approaches (ProjectSettings.get_setting
or ProjectSettings.get).
Instead, you must use ProjectSettings.get_setting_with_override.

For example, with the following project settings:

```gdscript
[section]
subsection/example = "Release"
subsection/example.debug = "Debug"
```

Using ProjectSettings.get_setting("section/subsection/example") will return
"Release" regardless of whether a debug build is currently running. On the
other hand, ProjectSettings.get_setting_with_override("section/subsection/example")
will obey feature tags and will return "Debug" if using a debug build.

## Customizing the build

Feature tags can be used to customize a build process too, by writing a custom ExportPlugin.
They are also used to specify which shared library is loaded and exported in GDExtension.
# Exporting for Windows

See also

This page describes how to export a Godot project to Windows.
If you're looking to compile editor or export template binaries from source instead,
read Compiling for Windows.

The simplest way to distribute a game for PC is to copy the executable
(godot.exe), compress the folder and send it to someone else. However, this
is often not desired.

Godot offers a more elegant approach for PC distribution when using the export
system. When exporting for Windows, the exporter takes all the project files and
creates a data.pck file. This file is bundled with a specially optimized
binary that is smaller, faster and does not contain the editor and debugger.

## Architecture

There are 3 different processor architectures that exported Godot projects can run
on in Windows:

- x86_64
- x86_32
- arm64

The default is x86_64, this is the most common architecture of PC processors
today. All modern Intel and AMD processors as of writing this are x86_64.

x86_32 will give you a 32bit executable that can run on 32bit-only versions of
Windows as well as modern versions which are 64bit. It is not recommended to use
this option unless you are trying to get your project to run on an old 32bit version
of Windows. And it should be noted that no 32bit versions of Windows receive
Microsoft support anymore.

arm64 processors are modern but less common than x86_64, and run Windows on ARM.
Snapdragon X Elite is an example of a modern Windows ARM processor. Using this
export option will allow your project to run natively on arm processors without
Microsoft's Prism emulator. Executables made using this option will not run on
regular Windows with an x86_64 processor. If you're uploading your project to a
platform that allows multiple executables, such as itch.io, and are confident a
Snapdragon X Elite processor is powerful enough to run it, we would recommend
providing an ARM version. Prism emulation is far from perfect, and Godot does not
require you to build or design your game in any special way to run on ARM.

## Changing the executable icon

Godot will automatically use whatever image is set as your project's icon in the project
settings, and convert it to an ICO file for the exported project. If you want to
manually create an ICO file for greater control over how the icon looks at different
resolutions then see the Manually changing application icon for Windows page.

## PCK embedding

PCK embedding is only supported on executables up to ~3.89 GB in size. This
metric includes both the executable and embedded PCK size, so in practice,
the PCK file may only weigh up to ~3.75 GB. This can also vary depending on
build options when using a custom export template.

## Code signing

Godot is capable of automatic code signing on export. To do this you must have the
Windows SDK (on Windows) or osslsigncode [https://github.com/mtrojnar/osslsigncode]
(on any other OS) installed. You will also need a package signing certificate,
information on creating one can be found here [https://learn.microsoft.com/en-us/windows/msix/package/create-certificate-package-signing].

### Setup

Settings need to be changed in two places. First, in the editor settings, under
Export > Windows. Click on the folder next to the Sign Tool setting, if
you're using Windows navigate to and select SignTool.exe, if you're on a different
OS select osslsigncode.

![../../_images/windows_editor_settings.png](../../_images/windows_editor_settings.png)

The second location is the Windows export preset, which can be found in
Project > Export.... Add a windows desktop preset if you haven't already.
Under options there is a code signing category.

![../../_images/windows_export_codesign.png](../../_images/windows_export_codesign.png)

Enabled must be set to true, and Identity must be set to the signing
certificate. The other settings can be adjusted as needed. Once this is Done
Godot will sign your project on export.

## Environment variables

You can use the following environment variables to set export options outside of
the editor. During the export process, these override the values that you set in
the export menu.

Export option | Environment variable
Encryption / Encryption Key | GODOT_SCRIPT_ENCRYPTION_KEY
Options / Codesign / Identity Type | GODOT_WINDOWS_CODESIGN_IDENTITY_TYPE
Options / Codesign / Identity | GODOT_WINDOWS_CODESIGN_IDENTITY
Options / Codesign / Password | GODOT_WINDOWS_CODESIGN_PASSWORD

## Export options

You can find a full list of export options available in the
EditorExportPlatformWindows class reference.
# Exporting for Linux

See also

This page describes how to export a Godot project to Linux.
If you're looking to compile editor or export template binaries from source instead,
read Compiling for Linux, *BSD.

The simplest way to distribute a game for PC is to copy the executable
(godot), compress the folder and send it to someone else. However, this is
often not desired.

Godot offers a more elegant approach for PC distribution when using the export
system. When exporting for Linux, the exporter takes all the project files and
creates a data.pck file. This file is bundled with a specially optimized
binary that is smaller, faster and does not contain the editor and debugger.

## Architecture

There are 7 different processor architectures that exported Godot projects can run
on in Linux:

- x86_64
- x86_32
- arm64
- arm32
- rv64
- ppc64
- loongarch64

The default is x86_64, this is the most common architecture of PC processors
today. All modern Intel and AMD processors as of writing this are x86_64.

x86_32 will give you a 32bit executable that can run on 32bit only distributions
of Linux as well as some modern distributions that are 64bit. It is NOT recommended
to use this option unless you are trying to get your project to run on an old 32bit
distribution and processor. It should also be noted that several prominent
distributions, such as Fedora, have been discussing removing their 32bit libraries
which would prevent executables made this way from running on future versions of
that distribution.

arm64 executables can run on 64bit ARM processors. If you're familiar with the
Raspberry Pi, those have utilized 64bit ARM processors since the Pi 3 (older
versions used 32bit ARM processors). If you're uploading to a platform that
supports multiple executables, such as itch.io, and you're confident your game
could run on a common ARM computer, such as the Pi 5, then we'd recommend exporting
this version and providing it as an option.

arm32 executables are for older 32bit arm processors, such as what the Raspberry Pi 1
and 2 used. Given that they're not common at all these days we do not recommend
exporting for this unless you have a computer with one of these processors you know
you can, and want to have your game running on.

rv64 is for RISC-V processors, ppc64 is for 64bit PowerPC processors, and
loongarch64 is for 64bit LoongArch processors. All of these architectures are
substantially more niche when it comes to running videogames on them. And we only
recommend exporting for them if you have a reason to, such as if you're an
enthusiast who owns hardware. Official export templates are not provided by Godot,
you will have to create them on your own. Instructions for compiling the engine for
RISC-V and creating export templates can be found on the Compiling for Linux, *BSD
page.

## Environment variables

You can use the following environment variables to set export options outside of
the editor. During the export process, these override the values that you set in
the export menu.

Export option | Environment variable
Encryption / Encryption Key | GODOT_SCRIPT_ENCRYPTION_KEY

## Export options

You can find a full list of export options available in the
EditorExportPlatformLinuxBSD class reference.
# Exporting for macOS

See also

This page describes how to export a Godot project to macOS.
If you're looking to compile editor or export template binaries from source instead,
read Compiling for macOS.

macOS apps exported with the official export templates are exported as a single "Universal 2" binary .app bundle, a folder with a specific structure which stores the executable, libraries and all the project files.
This bundle can be exported as is, packed in a ZIP archive, or packed in a DMG disk image (only supported when exporting from macOS).
Universal binaries for macOS support both Intel x86_64 and ARM64 (Apple Silicon) architectures [https://developer.apple.com/documentation/apple-silicon/building-a-universal-macos-binary].

Warning

Due to file system limitations, .app bundles exported from Windows lack the
executable flag and won't run on macOS. Projects exported as .zip are not
affected by this issue. To run .app bundles exported from Windows on macOS,
transfer the .app to a device running macOS or Linux and use the
chmod +x {executable_name} terminal command to add the executable permission.
The main executable located in the Contents/MacOS/ subfolder, as well
as optional helper executables in the Contents/Helpers/ subfolder, should have
the executable permission for the .app bundle to be valid.

## Requirements

- Download the Godot export templates. Use the Godot menu: Editor > Manage Export Templates.
- A valid and unique Bundle identifier should be set in the Application section of the export options.

Note

A valid bundle ID can only contain alphanumeric characters, hyphens, and periods (A-Z, a-z, 0-9, -, and .).
Apple recommends using reverse-DNS format (e.g. com.example.your-game) of a domain you own, so that your bundle ID is guaranteed to be unique.
Bundle IDs are case-insensitive. See CFBundleIdentifier [https://developer.apple.com/documentation/bundleresources/information-property-list/cfbundleidentifier].

Warning

Projects exported without code signing and notarization will be blocked by Gatekeeper if they are downloaded from unknown sources, see the Running Godot apps on macOS page for more information.

## Code signing and notarization

By default, macOS will run only applications that are signed and notarized. If you use any other signing configuration, see Running Godot apps on macOS for workarounds.

To notarize an app, you must have a valid Apple Developer ID Certificate [https://developer.apple.com/].

### If you have an Apple Developer ID Certificate and exporting from macOS

Install Xcode [https://developer.apple.com/xcode/] command line tools and open Xcode at least once or run the sudo xcodebuild -license accept command to accept license agreement.

#### To sign exported app

- Select Xcode codesign in the Code Signing > Codesign option.
- Set valid Apple ID certificate identity (certificate "Common Name") in the Code Signing > Identity section.

#### To notarize exported app

- Select Xcode notarytool in the Notarization > Notarization option.
- Disable the Debugging entitlement.
- Set valid Apple ID login / app. specific password or App Store Connect [https://developer.apple.com/documentation/appstoreconnectapi] API UUID / Key in the Notarization section.

You can use the xcrun notarytool history command to check notarization status and use the xcrun notarytool log {ID} command to download the notarization log.

If you encounter notarization issues, see Resolving common notarization issues [https://developer.apple.com/documentation/security/notarizing_macos_software_before_distribution/resolving_common_notarization_issues] for more info.

After notarization is completed, staple the ticket [https://developer.apple.com/documentation/security/notarizing_macos_software_before_distribution/customizing_the_notarization_workflow] to the exported project.

### If you have an Apple Developer ID Certificate and exporting from Linux or Windows

Install rcodesign [https://github.com/indygreg/apple-platform-rs/tree/main/apple-codesign], and configure the path to rcodesign in the Editor Settings > Export > macOS > rcodesign option.

#### To sign exported app

- Select rcodesign in the Code Signing > Codesign option.
- Set valid Apple ID PKCS #12 certificate file and password in the Code Signing section.

#### To notarize exported app

- Select rcodesign in the Notarization > Notarization option.
- Disable the Debugging entitlement.
- Set valid App Store Connect [https://developer.apple.com/documentation/appstoreconnectapi] API UUID / Key in the Notarization section.

You can use the rcodesign notary-log command to check notarization status.

After notarization is completed, use the rcodesign staple command to staple the ticket to the exported project.

### If you do not have an Apple Developer ID Certificate

- Select Built-in (ad-hoc only) in the Code Signing > Codesign option.
- Select Disabled in the Notarization > Notarization option.

In this case Godot will use an ad-hoc signature, which will make running an exported app easier for the end users,
see the Running Godot apps on macOS page for more information.

### Signing Options

Option | Description
Codesign | Tool to use for code signing.
Identity | The "Full Name" or "Common Name" of the signing identity, store in the macOS keychain. [1]
Certificate File | The PKCS #12 certificate file. [2]
Certificate Password | Password for the certificate file. [2]
Custom Options | Array of command line arguments passed to the code signing tool.

[1]
This option is visible only when signing with Xcode codesign.

[2](1,2)
These options are visible only when signing with rcodesign.

### Notarization Options

Option | Description
Notarization | Tool to use for notarization.
Apple ID Name | Apple ID account name (email address). [3]
Apple ID Password | Apple ID app-specific password. See Using app-specific passwords [https://support.apple.com/en-us/HT204397] to enable two-factor authentication and create app password. [3]
Apple Team ID | Team ID ("Organization Unit"), if your Apple ID belongs to multiple teams (optional). [3]
API UUID | Apple App Store Connect [https://developer.apple.com/documentation/appstoreconnectapi] API issuer UUID.
API Key | Apple App Store Connect [https://developer.apple.com/documentation/appstoreconnectapi] API key.

Note

You should set either Apple ID Name/Password or App Store Connect API UUID/Key.

[3](1,2,3)
These options are visible only when notarizing with Xcode notarytool.

See Notarizing macOS Software Before Distribution [https://developer.apple.com/documentation/security/notarizing_macos_software_before_distribution?language=objc] for more info.

## Entitlements

### Hardened Runtime Entitlements

Hardened Runtime entitlements manage security options and resource access policy.
See Hardened Runtime [https://developer.apple.com/documentation/security/hardened_runtime?language=objc] for more info.

Entitlement | Description
Allow JIT Code Execution [4] | Allows creating writable and executable memory for JIT code. If you are using add-ons with dynamic or self-modifying native code, enable them according to the add-on documentation.
Allow Unsigned Executable Memory [4] | Allows creating writable and executable memory without JIT restrictions. If you are using add-ons with dynamic or self-modifying native code, enable them according to the add-on documentation.
Allow DYLD Environment Variables [4] | Allows app to uss dynamic linker environment variables to inject code. If you are using add-ons with dynamic or self-modifying native code, enable them according to the add-on documentation.
Disable Library Validation | Allows app to load arbitrary libraries and frameworks. Enable it if you are using GDExtension add-ons or ad-hoc signing, or want to support user-provided external add-ons.
Audio Input | Enable if you need to use the microphone or other audio input sources, if it's enabled you should also provide usage message in the privacy/microphone_usage_description option.
Camera | Enable if you need to use the camera, if it's enabled you should also provide usage message in the privacy/camera_usage_description option.
Location | Enable if you need to use location information from Location Services, if it's enabled you should also provide usage message in the privacy/location_usage_description option.
Address Book | [5] Enable to allow access contacts in the user's address book, if it's enabled you should also provide usage message in the privacy/address_book_usage_description option.
Calendars | [5] Enable to allow access to the user's calendar, if it's enabled you should also provide usage message in the privacy/calendar_usage_description option.
Photo Library | [5] Enable to allow access to the user's Photos library, if it's enabled you should also provide usage message in the privacy/photos_library_usage_description option.
Apple Events | [5] Enable to allow app to send Apple events to other apps.
Debugging | [6] You can temporarily enable this entitlement to use native debugger (GDB, LLDB) with the exported app. This entitlement should be disabled for production export.

[4](1,2,3)
The Allow JIT Code Execution, Allow Unsigned Executable Memory and Allow DYLD Environment Variables entitlements are always enabled for the Godot Mono exports, and are not visible in the export options.

[5](1,2,3,4)
These features aren't supported by Godot out of the box, enable them only if you are using add-ons which require them.

[6]
To notarize an app, you must disable the Debugging entitlement.

### App Sandbox Entitlement

The App Sandbox restricts access to user data, networking and devices.
Sandboxed apps can't access most of the file system, can't use custom file dialogs and execute binaries (using OS.execute and OS.create_process) outside the .app bundle.
See App Sandbox [https://developer.apple.com/documentation/security/app_sandbox?language=objc] for more info.

Note

To distribute an app through the App Store, you must enable the App Sandbox.

Entitlement | Description
Enabled | Enables App Sandbox.
Network Server | Enable to allow app to listen for incoming network connections.
Network Client | Enable to allow app to establish outgoing network connections.
Device USB | Enable to allow app to interact with USB devices. This entitlement is required to use wired controllers.
Device Bluetooth | Enable to allow app to interact with Bluetooth devices. This entitlement is required to use wireless controllers.
Files Downloads [7] | Allows read or write access to the user's "Downloads" folder.
Files Pictures [7] | Allows read or write access to the user's "Pictures" folder.
Files Music [7] | Allows read or write access to the user's "Music" folder.
Files Movies [7] | Allows read or write access to the user's "Movies" folder.
Files User Selected [7] | Allows read or write access to arbitrary folder. To gain access, a folder must be selected from the native file dialog by the user.
Helper Executable | List of helper executables to embedded to the app bundle. Sandboxed app are limited to execute only these executable.

[7](1,2,3,4,5)
You can optionally provide usage messages for various folders in the privacy/*_folder_usage_description options.

Note

You can override default entitlements by selecting custom entitlements file, in this case all other entitlement are ignored.

## Environment variables

You can use the following environment variables to set export options outside of
the editor. During the export process, these override the values that you set in
the export menu.

Export option | Environment variable
Encryption / Encryption Key | GODOT_SCRIPT_ENCRYPTION_KEY
Options / Codesign / Certificate File | GODOT_MACOS_CODESIGN_CERTIFICATE_FILE
Options / Codesign / Certificate Password | GODOT_MACOS_CODESIGN_CERTIFICATE_PASSWORD
Options / Codesign / Provisioning Profile | GODOT_MACOS_CODESIGN_PROVISIONING_PROFILE
Options / Notarization / API UUID | GODOT_MACOS_NOTARIZATION_API_UUID
Options / Notarization / API Key | GODOT_MACOS_NOTARIZATION_API_KEY
Options / Notarization / API Key ID | GODOT_MACOS_NOTARIZATION_API_KEY_ID
Options / Notarization / Apple ID Name | GODOT_MACOS_NOTARIZATION_APPLE_ID_NAME
Options / Notarization / Apple ID Password | GODOT_MACOS_NOTARIZATION_APPLE_ID_PASSWORD

## Export options

You can find a full list of export options available in the
EditorExportPlatformMacOS class reference.
# Exporting for Android

See also

This page describes how to export a Godot project to Android.
If you're looking to compile export template binaries from source instead,
read Compiling for Android.

Exporting for Android has fewer requirements than compiling Godot for Android.
The following steps detail what is needed to set up the Android SDK and the engine.

Attention

Projects written in C# can be exported to Android as of Godot 4.2, but support
is experimental and some limitations apply.

## Install OpenJDK 17

Download and install OpenJDK 17 [https://adoptium.net/temurin/releases/?variant=openjdk17&version=17&os=any&arch=any].

Note

Higher versions of the JDK are also supported, but we recommend using JDK 17 for optimal compatibility and stability.

## Download the Android SDK

Download and install the Android SDK.

- You can install the Android SDK using Android Studio Iguana (version 2023.2.1) or later [https://developer.android.com/studio/].

Run it once to complete the SDK setup using these instructions [https://developer.android.com/studio/intro/update#sdk-manager].
Ensure that the required packages [https://developer.android.com/studio/intro/update#required] are installed as well.

Android SDK Platform-Tools version 35.0.0 or later
Android SDK Build-Tools version 35.0.1
Android SDK Platform 35
Android SDK Command-line Tools (latest)

Ensure that the NDK and CMake are installed and configured [https://developer.android.com/studio/projects/install-ndk].

CMake version 3.10.2.4988404
NDK version r28b (28.1.13356709)
  - Run it once to complete the SDK setup using these instructions [https://developer.android.com/studio/intro/update#sdk-manager].
  - Ensure that the required packages [https://developer.android.com/studio/intro/update#required] are installed as well.

Android SDK Platform-Tools version 35.0.0 or later
Android SDK Build-Tools version 35.0.1
Android SDK Platform 35
Android SDK Command-line Tools (latest)
    - Android SDK Platform-Tools version 35.0.0 or later
    - Android SDK Build-Tools version 35.0.1
    - Android SDK Platform 35
    - Android SDK Command-line Tools (latest)

  - Ensure that the NDK and CMake are installed and configured [https://developer.android.com/studio/projects/install-ndk].

CMake version 3.10.2.4988404
NDK version r28b (28.1.13356709)
    - CMake version 3.10.2.4988404
    - NDK version r28b (28.1.13356709)

- Alternatively, you can install the Android SDK with the sdkmanager command line tool.

Install the command line tools package using these instructions [https://developer.android.com/tools/sdkmanager].
Once the command line tools are installed, run the following sdkmanager command to complete the setup process:
  - Install the command line tools package using these instructions [https://developer.android.com/tools/sdkmanager].
  - Once the command line tools are installed, run the following sdkmanager command to complete the setup process:

```gdscript
sdkmanager --sdk_root= "platform-tools" "build-tools;35.0.1" "platforms;android-35" "cmdline-tools;latest" "cmake;3.10.2.4988404" "ndk;28.1.13356709"
```

Note

If you are using Linux,
do not use an Android SDK provided by your distribution's repositories as it will often be outdated.

## Setting it up in Godot

Enter the Editor Settings screen (under the Godot tab for macOS, or the Editor tab
for other platforms). This screen contains the editor settings for the user
account in the computer (it's independent of the project).

![../../_images/editorsettings.png](../../_images/editorsettings.png)

Scroll down to the section where the Android settings are located:

![../../_images/android_editor_settings.png](../../_images/android_editor_settings.png)

In that screen, 2 paths need to be set:

- Java SDK Path should be the location where OpenJDK 17 was installed.
- Android SDK Path should be the location where the Android SDK was installed. This directory should contain platform-tools/adb.
- For example %LOCALAPPDATA%\Android\Sdk\ on Windows or /Users/$USER/Library/Android/sdk/ on macOS.

Once that is configured, everything is ready to export to Android!

Note

If you get an error saying "Could not install to device.", make sure
you do not have an application with the same Android package name already
installed on the device (but signed with a different key).

If you have an application with the same Android package name but a
different signing key already installed on the device, you must remove
the application in question from the Android device before exporting to
Android again.

## Providing launcher icons

Launcher icons are used by Android launcher apps to represent your application to users. Godot only requires high-resolution icons (for xxxhdpi density screens) and will automatically generate lower-resolution variants.

There are three types of icons:

- Main Icon: The "classic" icon. This will be used on all Android versions up to Android 8 (Oreo), exclusive. Must be at least 192×192 px.
- Adaptive Icons: Starting from Android 8 (inclusive), Adaptive Icons [https://developer.android.com/develop/ui/compose/system/icon_design_adaptive] were introduced. Applications will need to include separate background and foreground icons to have a native look. The user's launcher application will control the icon's animation and masking. Must be at least 432×432 px.
- Themed Icons (optional): Starting from Android 13 (inclusive), Themed Icons were introduced. Applications will need to include a monochrome icon to enable this feature. The user's launcher application will control the icon's theme. Must be at least 432×432 px.

See also

It's important to adhere to some rules when designing adaptive icons. Google Design has provided a nice article [https://medium.com/google-design/designing-adaptive-icons-515af294c783] that helps to understand those rules and some of the capabilities of adaptive icons.

Caution

The most important adaptive icon design rule is to have your icon critical elements inside the safe zone: a centered circle with a diameter of 66dp (264 pixels on xxxhdpi) to avoid being clipped by the launcher.

If you don't provide the requested icons (except for Monochrome), Godot will replace them using a fallback chain, trying the next in line when the current one fails:

- Main Icon: Provided main icon -> Project icon -> Default Godot main icon.
- Adaptive Icon Foreground: Provided foreground icon -> Provided main icon -> Project icon -> Default Godot foreground icon.
- Adaptive Icon Background: Provided background icon -> Default Godot background icon.

It's highly recommended to provide all the requested icons with their specified resolutions.
This way, your application will look great on all Android devices and versions.

## Exporting for Google Play Store

All new apps uploaded to Google Play after August 2021 must be an AAB (Android App Bundle)
file.

Uploading an AAB or APK to Google's Play Store requires you to sign using a non-debug
keystore file; such a file can be generated like this:

```
keytool -v -genkey -keystore mygame.keystore -alias mygame -keyalg RSA -validity 10000
```

This keystore and key are used to verify your developer identity, remember the password and keep it in a safe place!
It is suggested to use only upper and lowercase letters and numbers. Special characters may cause errors.
Use Google's Android Developer guides to learn more about app signing [https://developer.android.com/studio/publish/app-signing].

Now fill in the following forms in your Android Export Presets:

![../../_images/editor-export-presets-android.png](../../_images/editor-export-presets-android.png)

- Release: Enter the path to the keystore file you just generated.
- Release User: Replace with the key alias.
- Release Password: Key password. Note that the keystore password and the key password currently have to be the same.

Don't forget to uncheck the Export With Debug checkbox while exporting.

![../../_images/export-with-debug-button.png](../../_images/export-with-debug-button.png)

## Optimizing the file size

If you're working with APKs and not AABs, by default, the APK will contain native
libraries for both ARMv7 and ARMv8 architectures. This increases its size significantly.
To create a smaller file, uncheck either Armeabi-v 7a or Arm 64 -v 8a in
your project's Android export preset. This will create an APK that only contains
a library for a single architecture. Note that applications targeting ARMv7 can
also run on ARMv8 devices, but the opposite is not true. The reason you don't do
this to save space with AABs is that Google automatically splits up the AAB on their
backend, so the user only downloads what they need.

You can optimize the size further by compiling an Android export template with
only the features you need. See Optimizing a build for size for more
information.

## Environment variables

You can use the following environment variables to set export options outside of
the editor. During the export process, these override the values that you set in
the export menu.

Export option | Environment variable
Encryption / Encryption Key | GODOT_SCRIPT_ENCRYPTION_KEY
Options / Keystore / Debug | GODOT_ANDROID_KEYSTORE_DEBUG_PATH
Options / Keystore / Debug User | GODOT_ANDROID_KEYSTORE_DEBUG_USER
Options / Keystore / Debug Password | GODOT_ANDROID_KEYSTORE_DEBUG_PASSWORD
Options / Keystore / Release | GODOT_ANDROID_KEYSTORE_RELEASE_PATH
Options / Keystore / Release User | GODOT_ANDROID_KEYSTORE_RELEASE_USER
Options / Keystore / Release Password | GODOT_ANDROID_KEYSTORE_RELEASE_PASSWORD

## Export options

You can find a full list of export options available in the
EditorExportPlatformAndroid class reference.
# Exporting for iOS

See also

This page describes how to export a Godot project to iOS.
If you're looking to compile export template binaries from source instead,
read Compiling for iOS.

These are the steps to load a Godot project in Xcode. This allows you to
build and deploy to an iOS device, build a release for the App Store, and
do everything else you can normally do with Xcode.

Attention

Projects written in C# can be exported to iOS as of Godot 4.2, but support
is experimental and some limitations apply.

## Requirements

- You must export for iOS from a computer running macOS with Xcode installed.
- Download the Godot export templates. Use the Godot menu: Editor > Manage Export Templates

## Export a Godot project to Xcode

In the Godot editor, open the Export window from the Project menu. When the
Export window opens, click Add.. and select iOS.

The App Store Team ID and (Bundle) Identifier options in the Application category
are required. Leaving them blank will cause the exporter to throw an error. The bundle ID must be unique.

Note

A valid bundle ID can only contain alphanumeric characters, hyphens, and periods (A-Z, a-z, 0-9, -, and .).
Apple recommends using reverse-DNS format (e.g. com.example.your-game) of a domain you own, so that your bundle ID is guaranteed to be unique.
Bundle IDs are case-insensitive. See CFBundleIdentifier [https://developer.apple.com/documentation/bundleresources/information-property-list/cfbundleidentifier].

Note

`JSON text did not start with array or object and option to allow fragments not set`**App Store Team ID**`ABCDE12XYZ`*Signing & Capabilities*[developer.apple.com](https://developer.apple.com/account/resources/certificates/list)[https://developer.apple.com/account/resources/certificates/list]
After you click Export Project, there are still two important options left:

> Path is an empty folder that will contain the exported Xcode project files.
> File will be the name of the Xcode project and several project specific files and directories.

![../../_images/ios_export_file.png](../../_images/ios_export_file.png)

Note

This tutorial uses exported_xcode_project_name, but you will use your
project's name. When you see exported_xcode_project_name
in the following steps, replace it with the name you used instead.

Note

Avoid using spaces when you choose your exported_xcode_project_name as
this can lead to corruption in your XCode project file.

When the export completes, the output folder should look like this:

![../../_images/ios_export_output.png](../../_images/ios_export_output.png)

Warning

The iOS simulator only supports the Compatibility renderer.

Apple Silicon Macs can run iOS apps natively, so you can run exported iOS projects
directly on an Apple Silicon Mac without iOS simulator limitations.

Opening exported_xcode_project_name.xcodeproj lets you build and deploy
like any other iOS app.

## Active development considerations

The above method creates an exported project that you can build for
release, but you have to re-export every time you make a change in Godot.

While developing, you can speed this process up by linking your
Godot project files directly into your app.

In the following example:

> exported_xcode_project_name is the name of the exported iOS application (as above).
> godot_project_to_export is the name of the Godot project.

Note

godot_project_to_export must not be the same as exported_xcode_project_name
to prevent signing issues in Xcode.

### Steps to link a Godot project folder to Xcode

1. Start from an exported iOS project (follow the steps above).
2. In Finder, drag the Godot project folder into the Xcode file browser.

![../../_images/ios_export_add_dir.png](../../_images/ios_export_add_dir.png)

1. In the dialog, make sure to select Action: Reference files in place and Groups: Create folders. Uncheck Targets: exported_xcode_project_name.

![../../_images/ios_export_file_ref.png](../../_images/ios_export_file_ref.png)

1. See the godot_project_to_export folder in the Xcode file browser.
2. Select the godot project in the Project navigator. Then on the other side of the XCode window, in the File Inspector, make these selections:

> Location: Relative to Project
> Build Rules: Apply Once to Folder
> add your project to Target Membership

![../../_images/ios_export_file_inspector.png](../../_images/ios_export_file_inspector.png)

![../../_images/ios_export_target_membership.png](../../_images/ios_export_target_membership.png)

1. Delete exported_xcode_project_name.pck from the Xcode project in the project navigator.

![../../_images/ios_export_delete_pck.png](../../_images/ios_export_delete_pck.png)

8. Open exported_xcode_project_name-Info.plist and add a string property named
godot_path (this is the real key name) with a value godot_project_to_export
(this is the name of your project)

![../../_images/ios_export_set_path.png](../../_images/ios_export_set_path.png)

That's it! You can now edit your project in the Godot editor and build it
in Xcode when you want to run it on a device.

## Plugins for iOS

Special iOS plugins can be used in Godot. Check out the
Creating iOS plugins page.

## Environment variables

You can use the following environment variables to set export options outside of
the editor. During the export process, these override the values that you set in
the export menu.

Export option | Environment variable
Encryption / Encryption Key | GODOT_SCRIPT_ENCRYPTION_KEY
Options / Application / Provisioning Profile UUID Debug | GODOT_IOS_PROVISIONING_PROFILE_UUID_DEBUG
Options / Application / Provisioning Profile UUID Release | GODOT_IOS_PROVISIONING_PROFILE_UUID_RELEASE

## Troubleshooting

### xcode-select points at wrong SDK location

xcode-select is a tool that comes with Xcode and among other things points at iOS SDKs on your Mac.
If you have Xcode installed, opened it, agreed to the license agreement, and installed the command line tools,
xcode-select should point at the right location for the iPhone SDK.
If it somehow doesn't, Godot will fail exporting to iOS with an error that may look like this:

```gdscript
MSB3073: The command ""clang" 
"/Library/Developer/CommandLineTools/Platforms/iPhoneOS.platform/Developer/SDKs/iPhoneOS.sdk"" exited with code 1.
```

In this case, Godot is trying to find the Platforms folder containing the iPhone SDK inside the
/Library/Developer/CommandLineTools/ folder, but the Platforms folder with the iPhone SDK is
actually located under /Applications/Xcode.app/Contents/Developer. To verify this, you can open
up Terminal and run the following command to see what xcode-select points at:

```gdscript
xcode-select -p
```

To fix xcode-select pointing at a wrong location, enter this command in Terminal:

```gdscript
sudo xcode-select -switch /Applications/Xcode.app
```

After running this command, Godot should be able to successfully export to iOS.

## Export options

You can find a full list of export options available in the
EditorExportPlatformIOS class reference.
# Exporting for visionOS

See also

This page describes how to export a Godot project to visionOS.
If you're looking to compile export template binaries from source instead,
see Compiling for visionOS.

Exporting instructions for visionOS are currently identical to
Compiling for iOS, except you should add a visionOS
export preset instead of iOS. See the linked page for details.

Note

Note that currently, only exporting an application for use on a flat
plane within the headset is supported. Immersive experiences are not supported.
# Exporting for the Web

See also

This page describes how to export a Godot project to HTML5.
If you're looking to compile editor or export template binaries from source instead,
read Compiling for the Web.

HTML5 export allows publishing games made in Godot Engine to the browser.
This requires support for WebAssembly [https://webassembly.org/] and WebGL 2.0 [https://www.khronos.org/webgl/]
in the user's browser.

Attention

Projects written in C# using Godot 4 currently cannot be exported to the
web. See this blog post [https://godotengine.org/article/platform-state-in-csharp-for-godot-4-2/#web]
for more information.

To use C# on web platforms, use Godot 3 instead.

Tip

Use the browser-integrated developer console, usually opened
with F12 or Ctrl + Shift + I (Cmd + Option + I on macOS), to view
debug information like JavaScript, engine, and WebGL errors.

If the shortcut doesn't work, it's because Godot actually captures the input.
You can still open the developer console by accessing the browser's menu.

Note

Due to security concerns with SharedArrayBuffer due to various exploits,
the use of multiple threads for the Web platform has multiple drawbacks,
including requiring specific server-side headers and complete cross-origin isolation
(meaning no ads, nor third-party integrations on the website hosting your game).

Since Godot 4.3, Godot supports exporting your game on a single thread, which
solves this issue. While it has some drawbacks on its own (it cannot use threads, and is
not as performant as the multi-threaded export), it doesn't require as much overhead to install.
It is also more compatible overall with stores like itch.io [https://itch.io/] or Web publishers like
Poki [https://poki.com/] or CrazyGames [https://crazygames.com/]. The single-threaded export
works very well on macOS and iOS too, where it always had compatibility issues with multiple threads
exports.

For these reasons, it is the preferred and now default way to export your games on the Web.

For more information, see this blog post about single-threaded Web export [https://godotengine.org/article/progress-report-web-export-in-4-3/#single-threaded-web-export].

See also

See the
list of open issues on GitHub related to the web export [https://github.com/godotengine/godot/issues?q=is%3Aopen+is%3Aissue+label%3Aplatform%3Aweb]
for a list of known bugs.

## Export file name

We suggest users to export their Web projects with index.html as the file name.
index.html is usually the default file loaded by web servers when accessing the
parent directory, usually hiding the name of that file.

Attention

The Godot 4 Web export expects some files to be named the same name as the one set in the
initial export. Some issues could occur if some exported files are renamed, including the
main HTML file.

## WebGL version

Godot 4 can only target WebGL 2.0 (using the Compatibility rendering
method). Forward+/Mobile are not supported on the web platform, as these
rendering methods are designed around modern low-level graphics APIs. Godot
currently does not support WebGPU, which is a prerequisite for allowing
Forward+/Mobile to run on the web platform.

See Can I use WebGL 2.0 [https://caniuse.com/webgl2] for a list of browser
versions supporting WebGL 2.0. Note that Safari has several issues with WebGL
2.0 support that other browsers don't have, so we recommend using a
Chromium-based browser or Firefox if possible.

## Mobile considerations

The Web export can run on mobile platforms with some caveats. While native
Android and iOS
exports will always perform better by a significant margin, the Web export
allows people to run your project without going through app stores.

Remember that CPU and GPU performance is at a premium when running on mobile devices.
This is even more the case when running a project exported to Web (as it's
WebAssembly instead of native code). See Performance section of the
documentation for advice on optimizing your project. If your project runs on
platforms other than Web, you can use Feature tags to apply
low-end-oriented settings when running the project exported to Web.

To speed up loading times on mobile devices, you should also
compile an optimized export template
with unused features disabled. Depending on the features used by your project,
this can reduce the size of the WebAssembly payload significantly,
making it faster to download and initialize (even when cached).

## Audio playback

Since Godot 4.3, audio playback is done using the Web Audio API on the web
platform. This Sample playback mode allows for low latency even when the
project is exported without thread support, but it has several limitations:

- AudioEffects are not supported.
- Reverberation and doppler effects are not supported.
- Procedural audio generation is not supported.
- Positional audio may not always work correctly depending on the node's properties.

To use Godot's own audio playback system on the web platform, you can change the
default playback mode using the Audio > General > Default Playback Type.web
project setting, or change the Playback Type property to Stream on an
AudioStreamPlayer, AudioStreamPlayer2D or
AudioStreamPlayer3D node. This leads to increased latency
(especially when thread support is disabled), but it allows the full suite
of Godot's audio features to work.

## Export options

If a runnable web export template is available, a button appears between the
Stop scene and Play edited Scene buttons in the editor to quickly open the
game in the default browser for testing.

If your project uses GDExtension, Extension Support needs to be enabled.

If you plan to use VRAM compression make sure that
VRAM Texture Compression is enabled for the targeted platforms (enabling
both For Desktop and For Mobile will result in a bigger, but more
compatible export).

If a path to a Custom HTML shell file is given, it will be used instead of
the default HTML page. See Custom HTML page for Web export.

Head Include is appended into the  element of the generated
HTML page. This allows to, for example, load webfonts and third-party
JavaScript APIs, include CSS, or run JavaScript code.

The window size will automatically match the browser window size by default.
If you want to use a fixed size instead regardless of the browser window size,
change Canvas Resize Policy to None. This allows controlling the window
size with custom JavaScript code in the HTML shell. You can also set it to
Project to make it behave closer to a native export, according to the
project settings.

Important

Each project must generate their own HTML file. On export,
several text placeholders are replaced in the generated HTML
file specifically for the given export options. Any direct
modifications to that HTML file will be lost in future exports.
To customize the generated file, use the Custom HTML shell
option.

### Thread and extension support

If Thread Support is enabled, the exported project will be able to
make use of multithreading to improve
performance. This also allows for low-latency audio playback
when the playback type is set to Stream (instead of the default Sample
that is used in web exports). Enabling this feature requires the use of
cross-origin isolation headers, which are described in the
Serving the files section below.

If Extensions Support is enabled, GDExtensions
will be able to be loaded. Note that GDExtensions still need to be specifically
compiled for the web platform to work. Like thread support, enabling this feature
requires the use of cross-origin isolation headers.

### Exporting as a Progressive Web App (PWA)

If Progressive Web App > Enable is enabled, it will have several effects:

- Configure high-resolution icons, a display mode and screen orientation. These
are configured at the end of the Progressive Web App section in the export
options. These options are used if the user adds the project to their device's
homescreen, which is common on mobile platforms. This is also supported on
desktop platforms, albeit in a more limited capacity.
- Allow the project to be loaded without an Internet connection if it has been
loaded at least once beforehand. This works thanks to the service worker
that is installed when the project is first loaded in the user's browser. This
service worker provides a local fallback when no Internet connection is
available.

Note that web browsers can choose to evict the cached data if the user runs
low on disk space, or if the user hasn't opened the project for a while.
To ensure data is cached for a longer duration, the user can bookmark the page,
or ideally add it to their device's home screen.
If the offline data is not available because it was evicted from the cache,
you can configure an Offline Page that will be displayed in this case.
The page must be in HTML format and will be saved on the client's machine
the first time the project is loaded.
  - Note that web browsers can choose to evict the cached data if the user runs
low on disk space, or if the user hasn't opened the project for a while.
To ensure data is cached for a longer duration, the user can bookmark the page,
or ideally add it to their device's home screen.
  - If the offline data is not available because it was evicted from the cache,
you can configure an Offline Page that will be displayed in this case.
The page must be in HTML format and will be saved on the client's machine
the first time the project is loaded.

- Ensure cross-origin isolation headers are always present, even if the web
server hasn't been configured to send them. This allows exports with threads
enabled to work when hosted on any website, even if there is no way for you to
control the headers it sends.

This behavior can be disabled by unchecking Enable Cross Origin Isolation Headers
in the Progressive Web App section.
  - This behavior can be disabled by unchecking Enable Cross Origin Isolation Headers
in the Progressive Web App section.

## Limitations

For security and privacy reasons, many features that work effortlessly on
native platforms are more complicated on the web platform. Following is a list
of limitations you should be aware of when porting a Godot game to the web.

Important

Browser vendors are making more and more functionalities only
available in secure contexts [https://developer.mozilla.org/en-US/docs/Web/Security/Secure_Contexts],
this means that such features are only be available if the web
page is served via a secure HTTPS connection (localhost is
usually exempt from such requirement).

### Using cookies for data persistence

Users must allow cookies (specifically IndexedDB) if persistence of the
user:// file system is desired. When playing a game presented in an
iframe, third-party cookies must also be enabled. Incognito/private
browsing mode also prevents persistence.

The method OS.is_userfs_persistent() can be used to check if the
user:// file system is persistent, but can give false positives in some
cases.

### Background processing

The project will be paused by the browser when the tab is no longer the active
tab in the user's browser. This means functions such as _process() and
_physics_process() will no longer run until the tab is made active again by
the user (by switching back to the tab). This can cause networked games to
disconnect if the user switches tabs for a long duration.

This limitation does not apply to unfocused browser windows. Therefore, on the
user's side, this can be worked around by running the project in a separate
window instead of a separate tab.

### Full screen and mouse capture

Browsers do not allow arbitrarily entering full screen. The same goes for
capturing the cursor. Instead, these actions have to occur as a response to
a JavaScript input event. In Godot, this means entering full screen from within
a pressed input event callback such as _input or _unhandled_input.
Querying the Input singleton is not sufficient, the relevant
input event must currently be active.

For the same reason, the full screen project setting doesn't work unless the
engine is started from within a valid input event handler. This requires
customization of the HTML page.

### Audio

Some browsers restrict autoplay for audio on websites. The easiest way around this limitation is to request the
player to click, tap or press a key/button to enable audio, for instance when displaying a splash screen at the start of your game.

See also

Google offers additional information about their Web Audio autoplay
policies [https://www.chromium.org/audio-video/autoplay/].

Apple's Safari team also posted additional information about their Auto-Play Policy Changes for macOS [https://webkit.org/blog/7734/auto-play-policy-changes-for-macos/].

Warning

Access to microphone requires a
secure context.

Warning

Since Godot 4.3, by default Web exports will use samples instead of streams
to play audio.

This is due to the way browsers prefer to play audio and the lack of processing power
available when exporting Web games with the Use Threads export option off.

Please note that audio effects aren't yet implemented for samples.

### Networking

Low-level networking is not implemented due to lacking support in browsers.

Currently, only HTTP client,
HTTP requests,
WebSocket (client) and WebRTC are
supported.

The HTTP classes also have several restrictions on the HTML5 platform:

> Accessing or changing the StreamPeer is not possible
> Threaded/Blocking mode is not available
> Cannot progress more than once per frame, so polling in a loop will freeze
> No chunked responses
> Host verification cannot be disabled
> Subject to same-origin policy [https://developer.mozilla.org/en-US/docs/Web/Security/Same-origin_policy]

### Clipboard

Clipboard synchronization between engine and the operating system requires a
browser supporting the Clipboard API [https://developer.mozilla.org/en-US/docs/Web/API/Clipboard_API],
additionally, due to the API asynchronous nature might not be reliable when
accessed from GDScript.

Warning

Requires a secure context.

### Gamepads

Gamepads will not be detected until one of their button is pressed. Gamepads
might have the wrong mapping depending on the browser/OS/gamepad combination,
sadly the Gamepad API [https://developer.mozilla.org/en-US/docs/Web/API/Gamepad_API/Using_the_Gamepad_API]
does not provide a reliable way to detect the gamepad information necessary
to remap them based on model/vendor/OS due to privacy considerations.

Warning

Requires a secure context.

## Serving the files

Exporting for the web generates several files to be served from a web server,
including a default HTML page for presentation. A custom HTML file can be
used, see Custom HTML page for Web export.

Warning

Only when exporting with Use Threads, to ensure low audio latency and the
ability to use Thread in web exports, Godot 4 web exports use
SharedArrayBuffer [https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/SharedArrayBuffer].
This requires a secure context,
while also requiring the following CORS headers to be set when serving the files:

```gdscript
Cross-Origin-Opener-Policy: same-origin
Cross-Origin-Embedder-Policy: require-corp
```

If you don't control the web server or are unable to add response headers,
check Progressive Web App > Enable in the export options. This applies
a service worker-based workaround that allows the project to run by
simulating the presence of these response headers. A secure context
is still required in this case.

If the client doesn't receive the required response headers or the service
worker-based workaround is not applied, the project will not run.

The generated .html file can be used as DirectoryIndex in Apache
servers and can be renamed to e.g. index.html at any time. Its name is
never depended on by default.

The HTML page draws the game at maximum size within the browser window.
This way, it can be inserted into an  with the game's size, as is
common on most web game hosting sites.

The other exported files are served as they are, next to the .html file,
names unchanged. The .wasm file is a binary WebAssembly module implementing
the engine. The .pck file is the Godot main pack containing your game. The
.js file contains start-up code and is used by the .html file to access
the engine. The .png file contains the boot splash image.

The .pck file is binary, usually delivered with the MIME-type
application/octet-stream. The .wasm file is delivered as
application/wasm.

Warning

Delivering the WebAssembly module (.wasm) with a MIME-type
other than application/wasm can prevent some start-up
optimizations.

Delivering the files with server-side compression is recommended especially for
the .pck and .wasm files, which are usually large in size. The
WebAssembly module compresses particularly well, down to around a quarter of its
original size with gzip compression. Consider using Brotli precompression if
supported on your web server for further file size savings.

Hosts that provide on-the-fly compression: GitHub Pages (gzip)

Hosts that don't provide on-the-fly compression: itch.io, GitLab Pages
(supports manual gzip precompression [https://docs.gitlab.com/user/project/pages/introduction/#serving-compressed-assets])

Tip

The Godot repository includes a
Python script to host a local web server [https://raw.githubusercontent.com/godotengine/godot/master/platform/web/serve.py].
This script is intended for testing the web editor, but it can also be used to test exported projects.

Save the linked script to a file called serve.py, move this file to the
folder containing the exported project's index.html, then run the
following command in a command prompt within the same folder:

```gdscript
# You may need to replace `python` with `python3` on some platforms.
python serve.py --root .
```

On Windows, you can open a command prompt in the current folder by holding
Shift and right-clicking on empty space in Windows Explorer, then
choosing Open PowerShell window here.

This will serve the contents of the current folder and open the default web
browser automatically.

Note that for production use cases, this Python-based web server should not
be used. Instead, you should use an established web server such as Apache or
nginx.

## Interacting with the browser and JavaScript

See the dedicated page on how to interact
with JavaScript and access some unique Web browser features.

## Environment variables

You can use the following environment variables to set export options outside of
the editor. During the export process, these override the values that you set in
the export menu.

Export option | Environment variable
Encryption / Encryption Key | GODOT_SCRIPT_ENCRYPTION_KEY

## Troubleshooting

### Running the export locally shows another project instead

If you use one-click deploy in multiple projects, you may notice that one
of the projects you've previously deployed is shown instead of the project
you're currently working on. This is due to service worker caching which
currently lacks an automated cache busting mechanism.

As a workaround, you can manually unregister the current service worker
so that the cache is reset. This also allows a new service worker to be registered.
In Chromium-based browsers, open the Developer Tools by pressing
F12 or Ctrl + Shift + I (Cmd + Option + I on macOS),
then click on the Application tab in DevTools (it may be hidden behind a chevron
icon if the devtools pane is narrow). You can either check
Update on reload and reload the page, or click Unregister
next to the service worker that is currently registered, then reload the page.

![Unregistering the service worker in Chromium-based browsers' DevTools](../../_images/exporting_for_web_reset_unregister_service_worker_chromium.png)

Unregistering the service worker in Chromium-based browsers' DevTools

The procedure is similar in Firefox. Open developer tools by pressing
F12 or Ctrl + Shift + I (Cmd + Option + I on macOS),
click on the Application tab in DevTools (it may be hidden behind a chevron
icon if the devtools pane is narrow). Click Unregister next to the
service worker that is currently registered, then reload the page.

![Unregistering the service worker in Firefox's DevTools](../../_images/exporting_for_web_reset_unregister_service_worker_firefox.png)

Unregistering the service worker in Firefox's DevTools

## Export options

You can find a full list of export options available in the
EditorExportPlatformWeb class reference.
# Manually changing application icon for Windows

Windows applications use a Windows only format called ICO for their file icon and
taskbar icon. Since Godot 4.1, Godot can create an ICO file for you based on the
icon file defined in the Windows export preset. Supported formats are PNG, WebP,
and SVG. If no icon is defined in the Windows export preset, the
application/config/icon
project setting is used automatically instead.

This means you no longer need to follow the steps in this section to
manually create an ICO file, unless you wish to have control over the icon
design depending on its displayed size.

## Creating a custom ICO file

You can create your application icon in any program but you will have to convert it
to an ICO file using a program such as GIMP.

This video tutorial [https://www.youtube.com/watch?v=uqV3UfM-n5Y] goes over how to
export an ICO file with GIMP.

It is also possible to convert a PNG image to an hiDPI-friendly ICO file
using this ImageMagick [https://www.imagemagick.org/] command:

```
magick convert icon.png -define icon:auto-resize=256,128,64,48,32,16 icon.ico
```

Depending on which version of ImageMagick you installed, you might need to leave out the magick and run this command instead:

```
convert icon.png -define icon:auto-resize=256,128,64,48,32,16 icon.ico
```

Warning

For the ICO file to effectively replace the default Godot icon, it must
contain all the sizes included in the default Godot icon: 16×16, 32×32,
48×48, 64×64, 128×128, 256×256. If the ICO file does not contain all the sizes,
the default Godot icon will be kept for the sizes that weren't overridden.

The above ImageMagick command takes this into account.

## Changing the taskbar icon

The taskbar icon is the icon that shows up on the taskbar when your project
is running.

![../../_images/icon_taskbar_icon.png](../../_images/icon_taskbar_icon.png)

To change the taskbar icon, go to
Project > Project Settings > Application > Config, make sure
Advanced Settings are enabled to see the setting, then go to
Windows Native Icon. Click on the folder icon and select your ICO file.

![../../_images/icon_project_settings.png](../../_images/icon_project_settings.png)

This setting only changes the icon for your exported game on Windows.
To set the icon for macOS, use Macos Native Icon. And for any other platform,
use the Icon setting.

## Changing the file icon

The file icon is the icon of the executable that you click on to start
the project.

![../../_images/icon_file_icon.png](../../_images/icon_file_icon.png)

To do that, you will need to specify the icon when exporting.
Go to Project > Export. Assuming you have already created
a Windows Desktop preset, select your icon in ICO format in
the Application > Icon field.

![../../_images/icon_export_settings.png](../../_images/icon_export_settings.png)

## Testing the result

You can now export the project. If it worked correctly, you should see this:

![../../_images/icon_result.png](../../_images/icon_result.png)

Note

If your icon isn't showing up properly try clearing the icon
cache. To do so, open the Run dialog and enter ie4uinit.exe
-ClearIconCache or ie4uinit.exe -show.
# Running Godot apps on macOS

See also

This page covers running Godot projects on macOS.
If you haven't exported your project yet, read Exporting for macOS first.

By default, macOS will run only applications that are signed and notarized.

Note

When running an app from the Downloads folder or when still in quarantine,
Gatekeeper will perform path randomization as a security measure.
This breaks access to relative paths from the app, which the app relies upon to work.
To resolve this issue, move the app to the /Applications folder.

In general, macOS apps should avoid relying on relative paths from the
application folder.

Depending on the way a macOS app is signed and distributed, the following scenarios are possible:

## App is signed, notarized and distributed via App Store

Note

App developers need to join the Apple Developer Program, and configure signing and notarization options during export, then upload the app to the App Store.

The app should run out of the box, without extra user interaction required.

## App is signed, notarized and distributed outside App Store

Note

App developers need to join the Apple Developer Program, and configure signing and notarization options during export, then distribute the app as ".DMG" or ".ZIP" archive.

When you run the app for the first time, the following dialog is displayed:

![../../_images/signed_and_notarized_0.png](../../_images/signed_and_notarized_0.png)

Click Open to start the app.

If you see the following warning dialog, your Mac is set up to allow apps only from the App Store.

![../../_images/signed_and_notarized_1.png](../../_images/signed_and_notarized_1.png)

To allow third-party apps, open System Preferences, click Security & Privacy, then click General, unlock settings, and select App Store and identified developers.

![../../_images/sys_pref_0.png](../../_images/sys_pref_0.png)

## App is signed (including ad-hoc signatures) but not notarized

Note

App developer used self-signed certificate or ad-hoc signing (default Godot behavior for exported project).

When you run the app for the first time, the following dialog is displayed:

![../../_images/signed_0.png](../../_images/signed_0.png)

To run this app, you can temporarily override Gatekeeper:

- Either open System Preferences, click Security & Privacy, then click General, and click Open Anyway.
- Or, right-click (Control-click) on the app icon in the Finder window and select Open from the menu.
- Then click Open in the confirmation dialog.
- Enter your password if you're prompted.

Another option is to disable Gatekeeper entirely. Note that this does decrease
the security of your computer by allowing you to run any software you want.
To do this, run sudo spctl --master-disable in the Terminal, enter your
password, and then the Anywhere option will be available:

Note that Gatekeeper will re-enable itself when macOS updates.

## App is not signed, executable is linker-signed

Note

App is built using official export templates, but it is not signed.

When you run the app for the first time, the following dialog is displayed:

![../../_images/linker_signed_1.png](../../_images/linker_signed_1.png)

To run this app, you should remove the quarantine extended file attribute manually:

- Open Terminal.app (press Cmd + Space and enter Terminal).
- Navigate to the folder containing the target application.
Use the cd path_to_the_app_folder command, e.g. cd ~/Downloads/ if it's in the Downloads folder.
- Run the command xattr -dr com.apple.quarantine "Unsigned Game.app" (including quotation marks and .app extension).

## Neither app nor executable is signed (relevant for Apple Silicon Macs only)

Note

App is built using custom export templates, compiled using OSXCross, and it is not signed at all.

When you run the app for the first time, the following dialog is displayed:

![../../_images/unsigned_1.png](../../_images/unsigned_1.png)

To run this app, you can ad-hoc sign it yourself:

- Install Xcode for the App Store, start it and confirm command line tools installation.
- Open Terminal.app (press Cmd + Space and enter Terminal).
- Navigate to the folder containing the target application.
Use the cd path_to_the_app_folder command, e.g. cd ~/Downloads/ if it's in the Downloads folder.
- Run the following commands:
xattr -dr com.apple.quarantine "Unsigned Game.app" (including quotation marks and ".app" extension).
codesign -s - --force --deep "Unsigned Game.app" (including quotation marks and ".app" extension).
# Gradle builds for Android

Godot provides the option to build using the gradle buildsystem. Instead of
using the already pre-built template that ships with Godot, an Android
Java project gets installed into your project folder. Godot will then build it
and use it as an export template every time you export the project.

There are some reasons why you may want to do this:

- Modify the project before it's built.
- Add external SDKs that build with your project.

Configuring the gradle build is a fairly straightforward process. But first
you need to follow the steps in exporting for android
up to Setting it up in Godot. After doing that, follow the steps below.

## Set up the gradle build environment

Go to the Project menu, and install the Gradle Build template:

![../../_images/gradle_build_install_template.png](../../_images/gradle_build_install_template.png)

Make sure export templates are downloaded. If not, this menu will help you
download them.

A Gradle-based Android project will be created under res://android/build.
Editing these files is not needed unless you really need to modify the project.

## Enabling the gradle build and exporting

When setting up the Android project in the Project > Export dialog,
Gradle Build needs to be enabled:

![../../_images/gradle_build_enable.png](../../_images/gradle_build_enable.png)

From now on, attempting to export the project or one-click deploy will call the
Gradle [https://gradle.org/] build system to generate fresh templates (this
window will appear every time):

![../../_images/gradle_build_gradle.png](../../_images/gradle_build_gradle.png)

The templates built will be used automatically afterwards, so no further
configuration is needed.

Note

When using the gradle Android build system, assets that are placed within a
folder whose name begins with an underscore will not be included in the
generated APK. This does not apply to assets whose file name begins with
an underscore.

For example, _example/image.png will not be included as an asset,
but _image.png will.
# One-click deploy

## What is one-click deploy?

One-click deploy is a feature that is available once a platform is properly
configured and a supported device is connected to the computer. Since things can
go wrong at many levels (platform may not be configured correctly, SDK may be
incorrectly installed, device may be improperly configured, etc.), it's good to
let the user know that it exists.

After adding an Android export preset marked as Runnable, Godot can detect when
a USB device is connected to the computer and offer the user to automatically
export, install and run the project (in debug mode) on the device. This feature
is called one-click deploy.

Note

One-click deploy is only available once you've added an export template
marked as Runnable in the Export dialog. You can mark several export
presets as runnable, but only one preset per platform may be marked as
runnable. If you mark a second preset in a given platform as runnable, the
other preset will no longer be marked as runnable.

## Supported platforms

- Android: Exports the project with debugging enabled and runs it on the
connected device.

Make sure to follow the steps described in Exporting for Android.
Otherwise, the one-click deploy button won't appear.
If you have more than one device connected, Godot will ask you which device
the project should be exported to.
- iOS: Exports the project with debugging enabled and runs it on the
connected device.

Make sure to follow the steps described in Exporting for iOS.
Otherwise, the one-click deploy button won't appear.
For each new bundle identifier, export the project, open it in the
Xcode, and build at least once to create new provisioning profile or
create a provisioning profile in the Apple Developer account dashboard.
If you have more than one device connected, Godot will ask you which device
the project should be exported to.
- Desktop platforms: Exports the project with debugging enabled and runs it
on the remote computer via SSH.
- Web: Starts a local web server and runs the exported project by opening
the default web browser. This is only accessible on localhost by default.
See Troubleshooting
for making the exported project accessible on remote devices.

## Using one-click deploy

- Android:
Enable developer mode on your mobile device
then enable USB debugging in the device's settings.
After enabling USB debugging, connect the device to your PC using a USB
cable.

It's also possible to one-click deploy via wireless ADB instead of with a USB cable. In order to do this, it is necessary to:
Enable wireless debugging on the device: Settings > Developer options > Debugging
Connect to the same Wi-Fi network on your mobile device and PC.
Click Pair device with pairing code: (can be accessed via long press on wireless debugging) to display IP, port, and pairing code.
On your PC, enter the command adb pair : and provide the pairing code when prompted.
If adb is not recognized, you may need to add the android-sdk's platform-tools folder to your PATH or execute this command from there.
You can verify the ADB device is successfully connected by entering adb devices in the terminal.
- iOS:
Install Xcode, accept Xcode license and login with your Apple Developer
account.
If you are using Xcode 14 or earlier, install ios-deploy [https://github.com/ios-control/ios-deploy]
and set path to ios-deploy in the Editor Settings (see Export ⇾ iOS ⇾ iOS Deploy).

For running on device:
Pair your mobile device with a Mac.
Enable developer mode on your device.
Device can be connected via USB or local network.
Make sure the device is on the same local network and a correct network
interface is selected in the editor settings (see Network ⇾ Debug ⇾ Remote Host).
By default, the editor is listening for localhost connections only.

Device screen should be unlocked.
- Desktop platforms:
Enable SSH Remote Deploy and configure connection settings in the project
export setting.
- Make sure there is an export preset marked as Runnable for the target
platform (Android, iOS or Web).
- If everything is configured correctly and with no errors, platform-specific
icons will appear in the top-right corner of the editor.
- Click the button to export to the desired platform in one click.

![../../_images/remote_debug.png](../../_images/remote_debug.png)

## Troubleshooting

### Android

If you can't see the device in the list of devices when running the
adb devices command in a terminal, it will not be visible by Godot either.
To resolve this:

- Check if USB debugging is enabled and authorized on the device.
Try unlocking your device and accepting the authorization prompt if you see any.
If you can't see this prompt, running adb devices on your PC should make
the authorization prompt appear on the device.
- Try revoking the debugging authorization [https://stackoverflow.com/questions/23081263/adb-android-device-unauthorized]
in the device's developer settings, then follow the steps again.
- Try using USB debugging instead of wireless debugging or vice versa.
Sometimes, one of those can work better than the other.
- On Linux, you may be missing the required
udev rules [https://github.com/M0Rf30/android-udev-rules]
for your device to be recognized.

### Web

By default, the web server started by the editor is only accessible from
localhost. This means the web server can't be reached by other devices on
the local network or the Internet (if port forwarding is set up on the router).
This is done for security reasons, as you may not want other devices to be able
to access the exported project while you're testing it. Binding to localhost
also prevents a firewall popup from appearing when you use one-click deploy for
the web platform.

To make the local web server accessible over the local network, you'll need to
change the Export > Web > HTTP Host editor setting to 0.0.0.0. You will
also need to enable Export > Web > Use TLS as SharedArrayBuffer requires the
use of a secure connection to work, unless connecting to localhost.
However, since other clients will be connecting to a remote device, the use of
TLS is absolutely required here.

To make the local web server accessible over the Internet, you'll also need to
forward the Export > Web > HTTP Port port specified in the Editor Settings
(8060 by default) in TCP on your router. This is usually done by accessing
your router's web interface then adding a NAT rule for the port in question. For
IPv6 connections, you should allow the port in the router's IPv6 firewall
instead. Like for local network devices, you will also need to enable Export >
Web > Use TLS.

Note

When Use TLS is enabled, you will get a warning from your web browser as
Godot will use a temporary self-signed certificate. You can safely ignore it
and bypass the warning by clicking Advanced and then Proceed to
(address).

If you have an SSL/TLS certificate that is trusted by browsers, you can specify
the paths to the key and certificate files in the Export > Web > TLS Key
and Export > Web > TLS Certificate. This will only work if the project
is accessed through a domain name that is part of the TLS certificate.

Warning

When using one-click deploy on different projects, it's possible that
a previously edited project is being shown instead. This is due to service
worker caching not being cleared automatically. See
Troubleshooting for instructions on unregistering
the service worker, which will effectively clear the cache and resolve the issue.
# Exporting for dedicated servers

If you want to run a dedicated server for your project on a machine that doesn't
have a GPU or display server available, you'll need to run Godot with the headless
display server and Dummy audio driver.

Since Godot 4.0, this can be done by running a Godot binary on any platform with
the --headless command line argument, or running a project exported as
dedicated server. You do not need to use a specialized server binary anymore,
unlike Godot 3.x.

## Editor versus export template

It is possible to use either an editor or export template (debug or release)
binary in headless mode. Which one you should use depends on your use case:

- Export template: Use this one for running dedicated servers. It does not
contain editor functionality, and is therefore smaller and more optimized.
- Editor: This binary contains editor functionality and is intended to be
used for exporting projects. This binary can be used to run dedicated
servers, but it's not recommended as it's larger and less optimized.

## Export approaches

There are two ways to export a project for a server:

- Create a separate export preset for the platform that will host the server, then
export your project as usual.
- Export a PCK file only, preferably for the platform that matches the platform
that will host the server. Place this PCK file in the same folder as an export
template binary, rename the binary to have the same name as the PCK (minus the
file extension), then run the binary.

Both methods should result in identical output. The rest of the page will focus
on the first approach.

See Exporting projects for more information.

## Exporting a project for a dedicated server

If you export a project as usual when targeting a server, you will notice that
the PCK file is just as large as for the client. This is because it includes all
resources, including those the server doesn't need (such as texture data).
Additionally, headless mode won't be automatically used; the user will have to
specify --headless to make sure no window spawns.

Many resources such as textures can be stripped from the PCK file to greatly
reduce its size. Godot offers a way to do this for textures and materials in a way
that preserves references in scene or resource files (built-in or external).

To begin doing so, make sure you have a dedicated export preset for your server,
then select it, go to its Resources tab and change its export mode:

![Choosing the **Export as dedicated server** export mode in the export preset](../../_images/exporting_for_dedicated_servers_export_mode.png)

Choosing the Export as dedicated server export mode in the export preset

When this export mode is chosen, the dedicated_server feature tag is
automatically added to the exported project.

Note

If you do not wish to use this
export mode but still want the feature tag, you can write the name
dedicated_server in the Features tab of the export preset.
This will also force --headless when running the exported project.

After selecting this export mode, you will be presented with a list of resources
in the project:

![Choosing resources to keep, keep with stripped visuals or remove](../../_images/exporting_for_dedicated_servers_export_resources.png)

Choosing resources to keep, keep with stripped visuals or remove

Ticking a box allows you to override options for the specified file or folder.
Checking boxes does not affect which files are exported; this is done by the
options selected for each checkbox instead.

Files within a checked folder will automatically use the parent's option by
default, which is indicated by the (Inherited) suffix for the option name
(and the option name being grayed out). To change the option for a file whose
option is currently inherited, you must tick the box next to it first.

- Strip Visuals: Export this resource, with visual files (textures and materials)
replaced by placeholder classes. Placeholder classes store the image size
(as it's sometimes used to position elements in a 2D scene), but nothing else.
- Keep: Export this resource as usual, with visual files intact.
- Remove: The file is not included in the PCK. This is useful to ignore
scenes and resources that only the client needs. If you do so, make sure the
server doesn't reference these client-only scenes and resources in any way.

The general recommendation is to use Strip Visuals whenever possible, unless
the server needs to access image data such as pixels' colors. For example, if
your server generates collision data based on an image's contents, you need to
use Keep for that particular image.

Tip

To check the file structure of your exported PCK, use the Export
PCK/ZIP... button with a .zip file extension, then open the resulting
ZIP file in a file manager.

Warning

Be careful when using the Remove mode, as scenes/resources that reference
a removed file will no longer be able to load successfully.

If you wish to remove specific resources but make the scenes still be able
to load without them, you'll have to remove the reference in the scene file
and load the files to the nodes' properties using load() in a script.
This approach can be used to strip resources that Godot doesn't support
replacing with placeholders yet, such as audio.

Removing textures is often what makes the greatest impact on the PCK size,
so it is recommended to stick with Strip Visuals at first.

With the above options used, a PCK for the client (which exports all resources
normally) will look as follows:

```
.
├── .godot
│   ├── exported
│   │   └── 133200997
│   │       └── export-78c237d4bfdb4e1d02e0b5f38ddfd8bd-scene.scn
│   ├── global_script_class_cache.cfg
│   ├── imported
│   │   ├── map_data.png-ce840618f399a990343bfc7298195a13.ctex
│   │   ├── music.ogg-fa883da45ae49695a3d022f64e60aee2.oggvorbisstr
│   │   └── sprite.png-7958af25f91bb9dbae43f35388f8e840.ctex
│   └── uid_cache.bin
├── client
│   ├── music.ogg.import
│   └── sprite.png.import
├── server
│   └── map_data.png.import
├── test
│   └── scene.gd
└── unused
│   └── development_test.gd
├── project.binary
├── scene.gd
├── scene.tscn.remap
```

The PCK's file structure for the server will look as follows:

```
.
├── .godot
│   ├── exported
│   │   └── 3400186661
│   │       ├── export-78c237d4bfdb4e1d02e0b5f38ddfd8bd-scene.scn
│   │       ├── export-7958af25f91bb9dbae43f35388f8e840-sprite.res  # Placeholder texture
│   │       └── export-fa883da45ae49695a3d022f64e60aee2-music.res
│   ├── global_script_class_cache.cfg
│   ├── imported
│   │   └── map_data.png-ce840618f399a990343bfc7298195a13.ctex
│   └── uid_cache.bin
├── client
│   ├── music.ogg.import
│   └── sprite.png.import  # Points to placeholder texture
└── server
│   └── map_data.png.import
├── project.binary
├── scene.gd
├── scene.tscn.remap
```

## Starting the dedicated server

If both your client and server are part of the same Godot project, you will have
to add a way to start the server directly using a command-line argument.

If you exported the project
using the Export as dedicated server export mode (or have added
dedicated_server as a custom feature tag), you can use the dedicated_server
feature tag to detect whether a dedicated server PCK is being used:

```
# Note: Feature tags are case-sensitive.
if OS.has_feature("dedicated_server"):
    # Run your server startup code here...
    pass
```

```
// Note: Feature tags are case-sensitive.
if (OS.HasFeature("dedicated_server"))
{
    // Run your server startup code here...
}
```

If you also wish to host a server when using the built-in --headless command
line argument, this can be done by adding the following code snippet in your
main scene (or an autoload)'s _ready() method:

```
if DisplayServer.get_name() == "headless":
    # Run your server startup code here...
    #
    # Using this check, you can start a dedicated server by running
    # a Godot binary (editor or export template) with the `--headless`
    # command-line argument.
    pass
```

```
using System.Linq;
if (DisplayServer.GetName() == "headless")
{
    // Run your server startup code here...
    //
    // Using this check, you can start a dedicated server by running
    // a Godot binary (editor or export template) with the `--headless`
    // command-line argument.
}
```

If you wish to use a custom command line argument, this can be done by adding
the following code snippet in your main scene (or an autoload)'s _ready()
method:

```
if "--server" in OS.get_cmdline_user_args():
    # Run your server startup code here...
    #
    # Using this check, you can start a dedicated server by running
    # a Godot binary (editor or export template) with the `--server`
    # command-line argument.
    pass
```

```
using System.Linq;
if (OS.GetCmdlineUserArgs().Contains("--server"))
{
    // Run your server startup code here...
    //
    // Using this check, you can start a dedicated server by running
    // a Godot binary (editor or export template) with the `--server`
    // command-line argument.
}
```

It's a good idea to add at least one of the above command-line arguments to
start a server, as it can be used to test server functionality from the command
line without having to export the project.

If your client and server are separate Godot projects, your server should most
likely be configured in a way where running the main scene starts a server
automatically.

## Next steps

On Linux, to make your dedicated server restart after a crash or system reboot,
you can
create a systemd service [https://medium.com/@benmorel/creating-a-linux-service-with-systemd-611b5c8b91d6].
This also lets you view server logs in a more convenient fashion, with automatic
log rotation provided by systemd. When making your project hostable as a systemd service,
you should also enable the application/run/flush_stdout_on_print
project setting. This way, journald (the systemd logging service) can collect
logs while the process is running.

If you have experience with containers, you could also look into wrapping your
dedicated server in a Docker [https://www.docker.com/] container. This way,
it can be used more easily in an automatic scaling setup (which is outside the
scope of this tutorial).
# File and data I/O

- Background loading
- File paths in Godot projects
- Saving games
- Runtime file loading and saving
- Binary serialization API
