# How to read the Godot API

On this page, you'll learn how to read the class reference for the Godot API.

The API, or Application Programming Interface, is an index of what Godot offers
users. It provides a brief summary of which classes exist, how they are
related to each other, what features they have, and how to use them.

## Inheritance

![../../_images/class_api_inheritance.png](../../_images/class_api_inheritance.png)

At the top of each file, you will see the name of the class.

The "Inherits" section lists each class the current one inherits.
Here CanvasItem inherits Node and Node inherits Object.

The "Inherited By" section lists each class which directly inherits the
current class. Here Control and Node2D both inherit CanvasItem.

## Brief Description

![../../_images/class_api_brief_description.png](../../_images/class_api_brief_description.png)

Next a brief description of the class. This text appears in Godot Editor
popups for creating Nodes, Resources, and other types.

## Description

![../../_images/class_api_description.png](../../_images/class_api_description.png)

Next a more detailed description the class, its features, and its use case(s).

Things you may find here:

1. Specifics of how the class works.
2. Code samples of common use cases.
3. Usage details which are shared between each of the class's methods.
4. Warnings about required dependencies or configuration.
5. Links to other related parts of the Godot API.

## Tutorials

![../../_images/class_api_tutorials.png](../../_images/class_api_tutorials.png)

The page then provides links to parts of the manual which mention or make use
of the current class.

## Properties

![../../_images/class_api_properties_table.png](../../_images/class_api_properties_table.png)

The Properties table lists the variables which belong to each instance of the
class, also known as the "properties."

The left column contains the data type of the property. The text is also a
link to that data type's Godot API page.

The center column contains the name of the property. The text is also a link
to that property's full description on the page. Use this name to get the
property's data or set a new value to it.

The right column contains the default value of the property. To initialize it
with a different value, you must set a different value via script or the
Inspector.

## Methods

![../../_images/class_api_methods_table.png](../../_images/class_api_methods_table.png)

The Methods table lists the functions which belong to each instance of the
class, also known as the "methods."

The left column contains the data type of the method's return value.

The right column contains the name, parameters, and qualifiers of the method.
The name is the text before the opening parenthesis. It is also a link to the
method's full description on the page. Use this name to call the method.

For each parameter, the page details its data type, name, and default value,
if any.

Possible qualifiers include...

- const: the method does not change any data in the class instance.
- virtual: the method does nothing but wait for a script to override it.
- vararg: the method can accept an arbitrary number of arguments.

## Signals

![../../_images/class_api_signals.png](../../_images/class_api_signals.png)

The Signals list details the names and parameters of events which "signal" a
change in game state to other class instances.

Like the Methods table, any parameters will include their data type and name.

Each signal also has a detailed explanation of when the signal is emitted.

## Enumerations

![../../_images/class_api_enumerations.png](../../_images/class_api_enumerations.png)

The Enumerations list details the enumerable data types associated with the
current class.

For each enumeration, the page states its name and then lists its possible
values.

For each enumeration value, the page states its name, its integer value, and
an explanation of its use case(s) and/or affects.

## Constants

![../../_images/class_api_constants.png](../../_images/class_api_constants.png)

The Constants list details named integer constants in the current class.

For each constant, the page states its name, its integer value, and an
explanation of its use case(s) and/or affects.

NOTIFICATION_* constants' descriptions will state which engine event
triggers the notification.

## Property Descriptions

![../../_images/class_api_property_descriptions.png](../../_images/class_api_property_descriptions.png)

The Property Descriptions list details everything about each property.

It restates the data type and name of the property.

Every property in the Godot API is bound to a pair of setter and getter
functions. Using either is equivalent. They are listed here.

Below that is a detailed summary of what the property's data represents, its
use case(s) and/or the affects of changing it. It may include code samples
and/or links to relevant parts of the Godot API.

Note

Knowing the setter and getter names is useful when one must bind a
method name or Callable to something.

## Method Descriptions

![../../_images/class_api_method_descriptions.png](../../_images/class_api_method_descriptions.png)

The Method Descriptions list details everything about each method.

It restates the method's return data type, parameter names/types/defaults, and
qualifiers.

Below that is a detailed summary of what the method does and its use case(s).
It may include code samples and/or links to relevant parts of the Godot API.
# Overview of debugging tools

This guide will give you an overview of the available debugging tools in the
engine.

Godot comes with a powerful debugger and profilers to track down bugs, inspect
your game at runtime, monitor essential metrics, and measure performances.
It also offers options to visualize collision boxes and navigation polygons
in the running game.

Finally, you have options to debug the game running on a remote device
and to reload changes to your scenes or your code while the game is running.

## Output Panel

The output panel allows you to see text printed by the project, but also by the editor (e.g. from @tool scripts).
You can find information about in Output panel.

## Debugger Panel

Many of Godot's debugging tools are part of the Debugger panel, which you can
find information about in Debugger panel.

## Debug menu options

There are a few common debug options you can toggle on or off when running
your game in the editor, which can help you in debugging your game.

You can find these options in the Debug editor menu.

![../../../_images/overview_debug.png](../../../_images/overview_debug.png)

Here are the descriptions of the options:

### Deploy with Remote Debug

When this option is enabled, using one-click deploy will make the executable
attempt to connect to this computer's IP so the running project can be debugged.
This option is intended to be used for remote debugging (typically with a mobile
device).
You don't need to enable it to use the GDScript debugger locally.

### Small Deploy with Network Filesystem

This option speeds up testing for games with a large footprint on remote devices.

When Small Deploy with Network Filesystem is on, instead of exporting the
full game, deploying the game builds a minimal executable. The editor then
provides files from the project over the network.

Also, on Android, the game is deployed using the USB cable to speed up
deployment.

### Visible Collision Shapes

When this option is enabled, collision shapes and raycast nodes (for 2D and 3D)
will be visible in the running project.

### Visible Paths

When this option is enabled, curve resources used by path nodes will be visible
in the running project.

### Visible Navigation

When this option is enabled, navigation meshes, and polygons will be visible in
the running project.

### Visible Avoidance

When this option is enabled, avoidance object shapes, radiuses, and velocities
will be visible in the running project.

### Debug CanvasItem Redraws

When this option is enabled, redraw requests of 2D objects will become visible
(as a short flash) in the running project.
This is useful to troubleshoot low processor mode.

### Synchronize Scene Changes

When this option is enabled, any changes made to the scene in the editor will be
replicated in the running project.
When used remotely on a device, this is more efficient when the network
filesystem option is enabled.

### Synchronize Script Changes

When this option is enabled, any changes made to the script in the editor will
be reloaded in the running project. When used
remotely on a device, this is more efficient with the network filesystem.

### Keep Debug Server Open

When this option is enabled, the editor debug server will stay open and listen
for new sessions started outside of the editor itself.

### Customize Run Instances...

This opens a dialog allowing you to tell Godot to run multiple instances of the
game at once, and to specify the command line arguments for each instance. This
is especially useful when building and debugging multiplayer games.

![../../../_images/customize_run_instances.png](../../../_images/customize_run_instances.png)

#### Enable Multiple Instances

When this option is enabled, the editor will run multiple instances of the
project at once when you Run Project.

Below this checkbox is a selector to pick how many instances to run.

Checking the box and setting this to only 1 is the same as not checking this box
at all.

#### Main Run Args

These are the arguments that will be passed to every instance of the project
when you Run Project, unless you select "Enabled" under "Override Main Run Args"
for a specific instance.

Note that these arguments are space-separated.

Tip

These arguments can be accessed in your script by using
get_cmdline_args.

Warning

Even if you uncheck "Enable Multiple Instances" these arguments will be
passed when you Run Project.

#### Main Feature Tags

These are the feature tags that will be passed to every instance of the
project when you Run Project, unless you select "Enabled" under "Override Main
Tags" for a specific instance.

#### Override Main Run Args

When this is enabled, the arguments in the "Main Run Args" field will not be
passed to this specific instance of the project when you Run Project.

#### Launch Arguments

These are the arguments that will be passed to this specific instance of the
project when you Run Project. They will be combined with the "Main Run Args"
unless you select "Enabled" under "Override Main Run Args".

#### Override Main Tags

When this is enabled, the tags in the "Main Feature Tags" field will not be
passed to this specific instance of the project when you Run Project.

#### Feature Tags

These are the feature tags that will be passed to this specific instance of the
project when you Run Project. They will be combined with the "Main Feature
Tags" unless you select "Enabled" under "Override Main Tags".

Warning

If you want to pass "User" arguments, that can be accessed with
get_cmdline_user_args then you
must prefix them with two dashes and a space like -- one two three.

Be aware that these dashes will apply to arguments added later in the
"Launch Arguments" on a per instance basis, which can cause some confusion
when combining the Main Run Args and Launch Arguments.

If you place -- one two three in the "Main Run Args" and -- four five
six in the "Launch Arguments" then the final command line arguments will be
one two three -- four five six. This is because the -- is repeated in
the "Launch Arguments".

## Script editor debug tools and options

The script editor has its own set of debug tools for use with breakpoints and
two options. The breakpoint tools can also be found in the Debugger tab
of the debugger.

Tip

You can create a breakpoint by clicking the gutter in the left of the script
editor (on the left of the line numbers). When hovering this gutter, you
will see a transparent red dot appearing, which turns into an opaque red dot
after the breakpoint is placed by clicking. Click the red dot again to
remove the breakpoint. Breakpoints created this way persist across editor
restarts, even if the script wasn't saved when exiting the editor.

You can also use the breakpoint keyword in GDScript to create a
breakpoint that is stored in the script itself. Unlike breakpoints created by
clicking in the gutter, this keyword-based breakpoint is persistent across
different machines when using version control.

![../../../_images/overview_script_editor.png](../../../_images/overview_script_editor.png)

The Break button causes a break in the script like a breakpoint would.
Continue makes the game continue after pausing at a breakpoint.
Step Over goes to the next line of code, and Step Into goes into
a function if possible. Otherwise, it does the same thing as Step Over.

The Debug with External Editor option lets you debug your game with an external editor.
You can set a shortcut for it in Editor Settings > Shortcuts > Debugger.

When the debugger breaks on a breakpoint, a green triangle arrow is visible in
the script editor's gutter. This arrow indicates the line of code the debugger
broke on.

## Debug project settings

In the project settings, there is a Debug category with subcategories which
control different things. Enable Advanced Settings to change these settings.

### Settings

These are some general settings such as printing the current FPS
to the Output panel, the maximum amount of functions when profiling
and others.

### File Logging

These settings allow you to log console output and error messages to files.

### GDScript

These settings allow you to toggle specific GDScript warnings, such as for
unused variables. You can also turn off warnings completely. See
GDScript warning system for more information.

### Shader Language

These settings allow you to toggle specific shader warnings, such as for
unused variables. You can also turn off warnings completely.

### Canvas Items

These settings are for canvas item redraw debugging.

### Shapes

Shapes are where you can adjust the color of shapes that only appear for
debugging purposes, such as collision and navigation shapes.

## Remote in scene dock

When running a game in the editor two options appear at the top of the Scene
dock, Remote and Local. While using Remote you can inspect or change
the nodes' parameters in the running project.

![../../../_images/overview_remote.png](../../../_images/overview_remote.png)

Note

Some editor settings related to debugging can be found inside
the Editor Settings, under the Network > Debug and Debugger sections.
# Output panel

The output panel is found at the bottom of the screen. Click on Output to open it.

![../../../_images/overview_output.png](../../../_images/overview_output.png)

The output panel provides several features to make viewing text printed by the
project (and editor) easier.

Note

The output panel automatically opens when running a project by default.
You can control this behavior by changing the Run > Bottom Panel > Action on Play
editor setting.

## Message categories

Four message categories are available:

- Log: Standard messages printed by the project. Displayed in white or black
(depending on the editor theme).
- Error: Messages printed by the project or editor that indicate a failure
of some kind. Displayed in red.
- Warning: Messages printed by the project or editor that report important
information, but do not indicate a failure. Displayed in yellow.
- Editor: Messages printed by the editor, typically intended to be traces of
undo/redo actions. Displayed in gray.

## Filtering messages

By clicking on the buttons on the right, you can hide certain message categories.
This can make it easier to find specific messages you're looking for.

You can also filter messages by their text content using the Filter Messages box
at the bottom of the Output panel.

## Clearing messages

When running the project, existing messages are automatically cleared by default. This
is controlled by the Run > Output > Always Clear Output on Play editor setting.
Additionally, you can manually clear messages by clicking the "cleaning brush" icon
in the top-right corner of the Output panel.

## Printing messages

Several methods are available to print messages:

- print(): Prints a message.
This method accepts multiple arguments which are concatenated together upon printing.
This method has variants that separate arguments with tabs and spaces respectively:
printt() and prints().
- print_rich(): Same as print(),
but BBCode can be used to format the text that is printed (see below).
- push_error(): Prints an error message.
When an error is printed in a running project, it's displayed in the Debugger > Errors
tab instead.
- push_warning(): Prints a warning message.
When a warning is printed in a running project, it's displayed in the Debugger > Errors
tab instead.

For more complex use cases, these can be used:

- print_verbose(): Same as print(),
but only prints when verbose mode is enabled in the Project Settings
or the project is run with the --verbose command line argument.
- printerr(): Same as print(),
but prints to the standard error stream instead of the standard output string.
push_error() should be preferred in most cases.
- printraw(): Same as print(),
but prints without a blank line at the end. This is the only method
that does not print to the editor Output panel.
It prints to the standard output stream only, which means it's still included
in file logging.
- print_debug(): Same as print(),
but adds the current stack frame on a new line at the end. Only supported when
running from the editor, or when the project is exported in debug mode.
- print_stack(): Print a stack trace
from the current location. Only supported when running from the editor,
or when the project is exported in debug mode.
- print_tree(): Prints the scene tree
relative to the current node. Useful for debugging node structures created at runtime.
- print_tree_pretty(): Same as
print_tree(), but with Unicode characters for a more tree-like appearance. This relies on
box-drawing characters [https://en.wikipedia.org/wiki/Box-drawing_characters],
so it may not render correctly with all fonts.

To get more advanced formatting capabilities, consider using
GDScript format strings along with the above printing functions.

See also

The engine's logging facilities are covered in the logging
documentation.

### Printing rich text

Using print_rich(), you can print
rich text to the editor Output panel and standard output (visible when the user
runs the project from a terminal). This works by converting the BBCode to
ANSI escape codes [https://en.wikipedia.org/wiki/ANSI_escape_code] that the
terminal understands.

In the editor output, all BBCode tags are recognized as usual. In the terminal
output, only a subset of BBCode tags will work, as documented in the linked
print_rich() method description above. In the terminal, the colors will look
different depending on the user's theme, while colors in the editor will use the
same colors as they would in the project.

Note

ANSI escape code support varies across terminal emulators. The exact colors
displayed in terminal output also depend on the terminal theme chosen by the user.
# Debugger panel

Many of Godot's debugging tools, including the debugger, can be found in the
debugger panel at the bottom of the screen. Click on Debugger to open it.

![../../../_images/overview_debugger.png](../../../_images/overview_debugger.png)

The debugger panel is split into several tabs, each focusing on a specific task.

## Stack Trace

The Stack Trace tab opens automatically when the GDScript compiler reaches
a breakpoint in your code.

It gives you a stack trace [https://en.wikipedia.org/wiki/Stack_trace],
information about the state of the object, and buttons to control the program's
execution. When the debugger breaks on a breakpoint, a green triangle arrow is
visible in the script editor's gutter. This arrow indicates the line of code the
debugger broke on.

Tip

You can create a breakpoint by clicking the gutter in the left of the script
editor (on the left of the line numbers). When hovering this gutter, you
will see a transparent red dot appearing, which turns into an opaque red dot
after the breakpoint is placed by clicking. Click the red dot again to
remove the breakpoint. Breakpoints created this way persist across editor
restarts, even if the script wasn't saved when exiting the editor.

You can also use the breakpoint keyword in GDScript to create a
breakpoint that is stored in the script itself. Unlike breakpoints created by
clicking in the gutter, this keyword-based breakpoint is persistent across
different machines when using version control.

You can use the buttons in the top-right corner to:

- Skip all breakpoints. That way, you can save breakpoints for future
debugging sessions.
- Copy the current error message.
- Step Into the code. This button takes you to the next line of code,
and if it's a function, it steps line-by-line through the function.
- Step Over the code. This button goes to the next line of code,
but it doesn't step line-by-line through functions.
- Break. This button pauses the game's execution.
- Continue. This button resumes the game after a breakpoint or pause.

Note

Using the debugger and breakpoints on tool scripts
is not currently supported. Breakpoints placed in the script editor or using
the breakpoint keyword are ignored. You can use print statements to
display the contents of variables instead.

## Errors

This is where error and warning messages are printed while running the game.

You can disable specific warnings in Project Settings > Debug > GDScript.

## Evaluator

This tab contains an expression evaluator, also known as a REPL.
This is a more powerful complement to the Stack Variables tree available in the Stack Trace tab.

When the project is interrupted in the debugger (due to a breakpoint or script
error), you can enter an expression in the text field at the top. If the project
is running, the expression field won't be editable, so you will need to set a
breakpoint first. Expressions can be persisted across runs by unchecking Clear on Run,
although they will be lost when the editor quits.

Expressions are evaluated using Godot's expression language, which allows you to perform arithmetic and call
some functions within the expression. Expressions can refer to member variables,
or local variables within the same scope as the line the breakpoint is on. You
can also enter constant values, which makes it usable as a built-in calculator.

Consider the following script:

```gdscript
var counter = 0
func _process(delta):
    counter += 1
    if counter == 5:
        var text = "Some text"
        breakpoint
    elif counter >= 6:
        var other_text = "Some other text"
        breakpoint
```

If the debugger breaks on the first line containing breakpoint, the following
expressions return non-null values:

- Constant expression: 2 * PI + 5
- Member variable: counter, counter ** 2, sqrt(counter)
- Local variable or function parameter: delta, text, text.to_upper()

If the debugger breaks on the second line containing breakpoint, the following
expressions return non-null values:

- Constant expression: 2 * PI + 5
- Member variable: counter, counter ** 2, sqrt(counter)
- Local variable or function parameter: delta, other_text, other_text.to_upper()

## Profiler

The profiler is used to see what code is running while your project is in use,
and how that effects performance.

See also

A detailed explanation of how to use the profiler can be found in the
dedicated The Profiler page.

## Visual Profiler

The Visual Profiler can be used to monitor what is taking the most time when
rendering a frame on the CPU and GPU respectively. This allows tracking sources
of potential CPU and GPU bottlenecks caused by rendering.

Warning

The Visual Profiler only measures CPU time taken for rendering tasks, such
as performing draw calls. The Visual Profiler does not include CPU time
taken for other tasks such as scripting and physics. Use the standard
Profiler tab to track non-rendering-related CPU tasks.

To use the visual profiler, run the project, switch to the Visual Profiler
tab within the Debugger bottom panel, then click Start:

![Visual Profiler tab after clicking Start, waiting for a few seconds, then clicking Stop](../../../_images/debugger_visual_profiler_results.png)

Visual Profiler tab after clicking Start, waiting for a few seconds, then clicking Stop

Tip

You can also check Autostart, which will make the visual profiler automatically
start when the project is run the next time. Note that the Autostart
checkbox's state is not preserved across editor sessions.

You will see categories and results appearing as the profiler is running. Graph
lines also appear, with the left side being a CPU framegraph and the right side
being a GPU framegraph.

Click Stop to finish profiling, which will keep the results visible but
frozen in place. Results remain visible after stopping the running project, but
not after exiting the editor.

Click on result categories on the left to highlight them in the CPU and GPU
graphs on the right. You can also click on the graph to move the cursor to a
specific frame number and highlight the selected data type in the result
categories on the left.

You can switch the result display between a time value (in milliseconds per
frame) or a percentage of the target frametime. The
debugger/profiler_target_fps
editor setting controls the target frametime value according to the specified FPS.

If framerate spikes occur during profiling, this can cause the graph to be
poorly scaled. Disable Fit to Frame so that the graph will zoom onto the 60
FPS+ portion.

Note

Remember that Visual Profiler results can vary heavily based on
viewport resolution, which is determined by the window size if using the
disabled or canvas_items stretch modes.

When comparing results across different runs, make sure to use the same
viewport size for all runs.

Visual Profiler is supported when using any rendering method (Forward+, Mobile
or Compatibility), but the reported categories will vary depending on the
current rendering method as well as the enabled graphics features. For example,
when using Forward+, a simple 2D scene with shadow-casting lights will result in
the following categories appearing:

![Example results from a 2D scene in the Visual Profiler](../../../_images/debugger_visual_profiler_2d_example.png)

Example results from a 2D scene in the Visual Profiler

To give another example with Forward+, a 3D scene with shadow-casting lights and
various effects enabled will result in the following categories enabled:

![Example results from a 3D scene in the Visual Profiler](../../../_images/debugger_visual_profiler_3d_example.png)

Example results from a 3D scene in the Visual Profiler

Notice how in the 3D example, several of the categories have (Parallel)
appended to their name. This hints that multiple tasks are being performed in
parallel on the GPU. This generally means that disabling only one of the
features involved won't improve performance as much as anticipated, as the other
task still needs to be performed sequentially.

Note

The Visual Profiler is not supported when using the Compatibility renderer
on macOS, due to platform limitations.

## Network Profiler

The Network Profiler contains a list of all the nodes that communicate over the
multiplayer API and, for each one, some counters on the amount of incoming and
outgoing network interactions. It also features a bandwidth meter that displays
the total bandwidth usage at any given moment.

Note

The bandwidth meter does not take the High-level multiplayer
API's own compression system into account. This means that changing the
compression algorithm used will not change the metrics reported by the
bandwidth meter.

## Monitors

The monitors are graphs of several aspects of the game while it's running such as
FPS, memory usage, how many nodes are in a scene and more. All monitors keep
track of stats automatically, so even if one monitor isn't open while the game
is running, you can open it later and see how the values changed.

See also

In addition to the default performance monitors, you can also create
custom performance monitors
to track arbitrary values in your project.

## Video RAM

The Video RAM tab shows the video RAM usage of the game while it is running.
It provides a list of every resource using video RAM by resource path, the type
of resource it is, what format it is in, and how much Video RAM that resource is
using. There is also a total video RAM usage number at the top right of the panel.

![../../../_images/video_ram.png](../../../_images/video_ram.png)

## Misc

The Misc tab contains tools to identify the control nodes you are clicking
at runtime:

- Clicked Control tells you where the clicked node is in the scene tree.
- Clicked Control Type tells you the type of the node you clicked is.
# The Profiler

You run your game from Godot and play around. It's fun, it's becoming feature
complete, and you feel it's getting close to release.

But then, you open the skill tree, and it grinds to a halt as something snags in
your code. Watching the skill tree scroll by like it's a slide show is
unacceptable. What went wrong? Is it positioning the skill tree elements, the
UI, or rendering?

You could try to optimize everything and run the game repeatedly, but you can be
smarter about this and narrow down the possibilities. Enter Godot's profiler.

## An overview of the profiler

You can open the profiler by opening the Debugger panel and clicking on the
Profiler tab.

![../../../_images/profiler.png](../../../_images/profiler.png)

Godot's profiler does not automatically run because profiling is
performance-intensive. It has to continually measure everything happening in the
game and report back to the debugger, so it's off by default.

To begin profiling, run your game then focus back on the editor. Click on the
Start button in the top-left corner of the Profiler tab. You can also
check Autostart, which will make the profiler automatically start when the
project is run the next time. Note that the Autostart checkbox's state is not
preserved across editor sessions.

Note

The profiler does not currently support C# scripts. C# scripts can be profiled
using JetBrains Rider and JetBrains dotTrace with the Godot support plugin.

You can clear the data by clicking the Clear button anytime. Use the
Measure drop-down menu to change the type of data you measure. The
measurements panel and the graph will update accordingly.

## The measured data

The profiler's interface is split into two. There is a list of functions on the
left and the performance graph on the right.

The main measurements are frame time, physics frame, idle time, and physics time.

- The frame time is the time it takes Godot to execute all the logic for an
entire image, from physics to rendering.
- Physics frame is the time Godot has allocated between physics updates. In
an ideal scenario, the frame time is whatever you chose: 16.66 milliseconds by
default, which corresponds to 60FPS. It's a frame of reference you can use for
everything else around it.
- Idle time is the time Godot took to update logic other than physics, such
as code that lives in _process or timers and cameras set to update on
Idle.
- Physics time is the time Godot took to update physics tasks, like
_physics_process and built-in nodes set to Physics update.

Note

Frame Time includes rendering time. Say you find a mysterious
spike of lag in your game, but your physics and scripts are
all running fast. The delay could be due to the appearance of
particles or visual effects!

By default, Godot ticks on Frame Time and Physics Time. This gives you an
overview of how long each frame takes relative to the allocated desired physics
FPS. You can toggle functions on and off by clicking the checkboxes on the left.
Other facilities make appearances as you go down the list, like Physics 2D,
Physics, and Audio, before reaching Script functions, where your code appears.

If you click on the graph, you change which frame's information appears on the
left. In the top right, there is also a frame counter where you can manually
adjust the frame you are looking at more granularly.

## Scope of measurement and measurement windows

You can change what measurement you are looking at using the Measure
drop-down menu. By default, it starts with Frame Time and lists the time it
takes to go through the frame in milliseconds. The average time is the average
time any given function took when called more than once. For example, a function
that took 0.05 milliseconds to run five times should give you an average of 0.01
milliseconds.

If accurate milliseconds count is not important, and you want to see proportions
of time relative to the rest of the frame, use percentage measurements. Frame %
is relative to Frame Time, and Physics % is relative to Physics Time.

The last option is the scope of the time. Inclusive measures the time a
function took with any nested function calls. For example:

![../../../_images/split_curve.png](../../../_images/split_curve.png)

get_neighbors, find_nearest_neighbor and move_subject all took a lot of
time. You could be fooled into thinking that this is because all three of them
are slow.

But when changed to Self, Godot measures the time spent in the function body
without considering function calls it made itself.

![../../../_images/self_curve.png](../../../_images/self_curve.png)

You can see that get_neighbors and move_subject have lost a lot of their
importance. In effect, that means that get_neighbors and move_subject have
spent more time waiting for some other function call to finish than not, and
find_nearest_neighbor is actually slow.

## Debugging slow code with the profiler

Finding slow code with the profiler boils down to running your game and watching
the performance graph as it draws. When an unacceptable spike occurs in the
frame time, you can click on the graph to pause your game and narrow the _Frame
#_ to the spike's start. You may need to jump back and forth between frames and
functions to find the root cause.

Under the Script functions, turn on the checkboxes for some functions to find
which take time. These are the functions you need to review and optimize.

## Measuring manually in microseconds

If your function is complex, it could be challenging to figure out which part
needs optimization. Is it your math or the way you access other pieces of data
to do the math with? Is it the for loop? The if statements?

You can narrow down the measurement by manually counting ticks as the code runs
with some temporary functions. The two functions are part of the Time class
object. They are get_ticks_msec and get_ticks_usec. The first measures in
milliseconds (1,000 per second), and the second measures in microseconds
(1,000,000 per second).

Either one returns the amount of time since the game engine started in their respective
time frame.

If you wrap a piece of code with a start and end count of microseconds, the
difference between the two is the amount of time it took to run that piece of
code.

```
# Measuring the time it takes for worker_function() to run
var start = Time.get_ticks_usec()
worker_function()
var end = Time.get_ticks_usec()
var worker_time = (end-start)/1000000.0
# Measuring the time spent running a calculation over each element of an array
start = Time.get_ticks_usec()
for calc in calculations:
    result = pow(2, calc.power) * calc.product
end = Time.get_ticks_usec()
var loop_time = (end-start)/1000000.0
print("Worker time: %s\nLoop time: %s" % [worker_time, loop_time])
```

As you become a more experienced programmer, this technique becomes less
necessary. You begin to learn what parts of a running program are slow. Knowing
that loops and branches can be slow comes from experience, and you gain
experience by measuring and doing research.

But between the profiler and the ticks functions, you should have enough to get
started finding which parts of your code need optimization.
# Using the ObjectDB profiler

Since Godot 4.6, there is a new ObjectDB Profiler tab in the Debugger bottom panel.
This profiler allows you to take snapshots of the current state of the ObjectDB,
which is the database that contains all the Object-derived classes
currently allocated in memory. This is useful for identifying memory leaks and
understanding the memory usage of your project.

Additionally, this tool is able to visualize differences between two snapshots.
This can be used to identify improvements or regressions in memory usage after
making changes to your project. Reducing memory usage can lead to better performance,
even in cases where memory is not a bottleneck. By reducing memory usage,
you can perform fewer allocations, which can be a costly operation, especially
if performed in large amounts during gameplay.

See also

See When and how to avoid using nodes for everything for information on using lighter-weight
alternatives to nodes, which can help reduce memory usage in your project.

Warning

The ObjectDB profiler does not track every bit of memory used by the engine or
by external libraries. Native engine classes that are not exposed to the scripting
API will not appear in snapshots.

Consider using external memory profiling tools if you need access to this information.

## Usage

Open the ObjectDB Profiler tab in the Debugger bottom panel.
You will land on the summary page with no snapshots taken yet.

![ObjectDB profiler summary with no snapshots taken](../../../_images/objectdb_profiler_summary_no_snapshots.png)

ObjectDB profiler summary with no snapshots taken

Run the project, then get to a point where you'd like to take a snapshot
(for example, after loading a level). Click Take ObjectDB Snapshot
to take a snapshot at the current point in time. If the button appears grayed out,
make sure the project is running first.

![ObjectDB profiler summary with one snapshot taken](../../../_images/objectdb_profiler_summary_snapshot.png)

ObjectDB profiler summary with one snapshot taken

You can take multiple snapshots during a single run of the project.
Also, you can right-click a snapshot in the snapshot list to rename it,
show it in the file manager, or delete it.

Tip

It's a good idea to rename snapshots
after taking them to give them descriptive names (e.g., before_optimization,
after_optimization). Regardless of the name, the date at which the snapshot
was taken remains saved in the snapshot file itself.

Snapshot files have a .odb_snapshot extension and are located in
user://objectdb_snapshots/ (see Data paths
details). These can safely be copied across devices, as they're platform-independent.

### Viewing differences between snapshots

After taking at least two snapshots, the Diff Against dropdown becomes
available. Here, you can select another snapshot to compare the currently selected
snapshot with.

![Diff Against dropdown in the bottom-left corner of the ObjectDB profiler](../../../_images/objectdb_profiler_summary_diff_against.png)

Diff Against dropdown in the bottom-left corner of the ObjectDB profiler

The summary page will then show the differences between the two snapshots:

![Two snapshots being compared in the Summary tab](../../../_images/objectdb_profiler_summary_snapshot_diff.png)

Two snapshots being compared in the Summary tab

This also applies to every other tab in the ObjectDB profiler, which will show
the differences between the two snapshots in additional columns.

### Classes

In the Classes tab, you can view how many instances of each class have been
created at the moment the snapshot was taken:

![One snapshots being viewed in the Classes tab](../../../_images/objectdb_profiler_classes.png)

One snapshots being viewed in the Classes tab

When in diff mode, it will show the class instance count for the currently
selected snapshot (column A) and the snapshot that is being diffed against
(column B). It will also show the difference in instance count in the column Delta.

![Two snapshots being compared in the Classes tab. Here, column A is ``second_session``, column B is ``first_session``](../../../_images/objectdb_profiler_classes_diff.png)

Two snapshots being compared in the Classes tab. Here, column A is second_session, column B is first_session

You can click on a class in the list on the right to view it in the inspector.

![A selected class instance being viewed in the inspector](../../../_images/objectdb_profiler_classes_inspector.png)

A selected class instance being viewed in the inspector

Tip

Previewing instances in the inspector is also available in other tabs
(Nodes, Objects, and RefCounted).

### Objects

The Objects tab is similar, but differs in the way it presents data. Here,
every instance is listed in a linear fashion, instead of grouping them by class.
When selecting an object, you will see a list of other objects it references
on the right (Outbound References), as well as a list of objects
it's being referenced by (Inbound References).

This allows you to view objects either in a "top-down" manner (viewing
what objects a given object references) or in a "bottom-up" manner (viewing
what objects reference a given object).

![The Objects tab being used to view objects in a "top-down" manner](../../../_images/objectdb_profiler_objects_top_down.png)

The Objects tab being used to view objects in a "top-down" manner

In the above image, clicking the default_font object in the list will
switch the view to the perspective of that object. This object is being
referenced by a lot of other objects as well, which effectively switches
to a "bottom-up" perspective.

![The Objects tab being used to view objects in a "bottom-up" manner](../../../_images/objectdb_profiler_objects_bottom_up.png)

The Objects tab being used to view objects in a "bottom-up" manner

### Nodes

Next, the Nodes tab shows the scene tree at the time the snapshot was taken.

![The Nodes tab being used to view the scene tree](../../../_images/objectdb_profiler_nodes.png)

The Nodes tab being used to view the scene tree

This tab is particularly interesting in diff view, since it supports showing
the difference between the two snapshots in a more visual manner.
When Combined Diff is unchecked, you can see the differences side by side.

![Separate diff view in the Nodes tab](../../../_images/objectdb_profiler_nodes_diff_separate.png)

Separate diff view in the Nodes tab

When Combined Diff is checked, you can see the differences merged
into a single tree, with added nodes highlighted in green and removed nodes
highlighted in red.

![Combined diff view in the Nodes tab](../../../_images/objectdb_profiler_nodes_diff_combined.png)

Combined diff view in the Nodes tab

Additionally, you can view a list of orphan nodes (nodes that are not
attached to the scene tree root) at the end of the tree view. You can view
it more easily by collapsing the root node, since these are listed outside
the main scene tree.

![Orphan nodes at the end of the nodes tree in the ObjectDB profiler](../../../_images/objectdb_profiler_nodes_orphan.png)

Orphan nodes at the end of the nodes tree in the ObjectDB profiler

### RefCounted

The last tab is the RefCounted tab. This tab is similar to the Objects
tab, but it shows the reference counts of RefCounted-derived
classes directly in the table. The table has four columns:

- Native Refs: The number of native engine references to the object.
- ObjectDB Refs: The number of ObjectDB references to the object.
- Total Refs: The sum of native references and ObjectDB references.
- ObjectDB Cycles: The number of circular references detected.

When in diff view, snapshot B is always listed above snapshot A
if a RefCounted instance exists in both snapshots.

The list on the right shows details on the selected instance,
including a list of references and whether these are duplicates.

![The RefCounted tab being used to view RefCounted instances](../../../_images/objectdb_profiler_refcounted.png)

The RefCounted tab being used to view RefCounted instances

Note

The RefCounted tab does not list objects that derive directly from
Object, as these don't use reference counting.
# Custom performance monitors

## Introduction

As explained in the Debugger panel documentation, Godot features a
Debugger > Monitors bottom panel that allows tracking various values with
graphs showing their evolution over time. The data for those graphs is sourced
from the engine's Performance singleton.

Godot lets you declare custom values to be displayed in the Monitors tab.
Example use cases for custom performance monitors include:

- Displaying performance metrics that are specific to your project. For
instance, in a voxel game, you could create a performance monitor to track the
number of chunks that are loaded every second.
- Displaying in-game metrics that are not strictly related to performance, but
are still useful to graph for debugging purposes. For instance, you could
track the number of enemies present in the game to make sure your spawning
mechanic works as intended.

## Creating a custom performance monitor

In this example, we'll create a custom performance monitor to track how many
enemies are present in the currently running project.

The main scene features a Timer node with the following script attached:

```gdscript
extends Timer
func _ready():
    # The slash delimiter is used to determine the category of the monitor.
    # If there is no slash in the monitor name, a generic "Custom" category
    # will be used instead.
    Performance.add_custom_monitor("game/enemies", get_enemy_count)
    timeout.connect(_on_timeout)
    # Spawn 20 enemies per second.
    wait_time = 0.05
    start()
func _on_timeout():
    var enemy = preload("res://enemy.tscn").instantiate()
    get_parent().add_child(enemy)
# This function is called every time the performance monitor is queried
# (this occurs once per second in the editor, more if called manually).
# The function must return a number greater than or equal to 0 (int or float).
func get_enemy_count():
    return get_tree().get_nodes_in_group("enemies").size()
```

The second parameter of
Performance.add_custom_monitor
is a Callable.

enemy.tscn is a scene with a Node2D root node and Timer child node. The
Node2D has the following script attached:

```gdscript
extends Node2D
func _ready():
    add_to_group("enemies")
    $Timer.timeout.connect(_on_timer_timeout)
    # Despawn enemies 2.5 seconds after they spawn.
    $Timer.wait_time = 2.5
    $Timer.start()
func _on_timer_timeout():
    queue_free()
```

In this example, since we spawn 20 enemies per second, and each enemy despawns
2.5 seconds after they spawn, we expect the number of enemies present in the
scene to stabilize to 50. We can make sure about this by looking at the graph.

To visualize the graph created from this custom performance monitor, run the
project, switch to the editor while the project is running and open Debugger >
Monitors at the bottom of the editor window. Scroll down to the newly
available Game section and check Enemies. You should see a graph
appearing as follows:

![Example editor graph from a custom performance monitor](../../../_images/custom_performance_monitors_graph_example.png)

Example editor graph from a custom performance monitor

Note

The performance monitor handling code doesn't have to live in the same
script as the nodes themselves. You may choose to move the performance
monitor registration and getter function to an autoload instead.

## Querying a performance monitor in a project

If you wish to display the value of the performance monitor in the running
project's window (rather than the editor), use
Performance.get_custom_monitor("category/name") to fetch the value of the
custom monitor. You can display the value using a Label,
RichTextLabel, Custom drawing in 2D, 3D text,
etc.

This method can be used in exported projects as well (debug and release mode),
which allows you to create visualizations outside the editor.
# Idle and Physics Processing

Games run in a loop. Each frame, you need to update the state of your game world
before drawing it on screen. Godot provides two virtual methods in the Node
class to do so: Node._process() and
Node._physics_process(). If you
define either or both in a script, the engine will call them automatically.

There are two types of processing available to you:

1. Idle processing allows you to run code that updates a node every frame,
as often as possible.
2. Physics processing happens at a fixed rate, 60 times per second by
default. This is independent of your game's actual framerate, and keeps physics
running smoothly. You should use it for anything that involves the physics
engine, like moving a body that collides with the environment.

You can activate idle processing by defining the _process() method in a
script. You can turn it off and back on by calling Node.set_process().

The engine calls this method every time it draws a frame:

```
func _process(delta):
    # Do something...
    pass
```

```
public override void _Process(double delta)
{
    // Do something...
}
```

Keep in mind that the frequency at which the engine calls _process() depends
on your application's framerate, which varies over time and across devices.

The function's delta parameter is the time elapsed in seconds since the
previous call to _process(). Use this parameter to make calculations
independent of the framerate. For example, you should always multiply a speed
value by delta to animate a moving object.

Physics processing works with a similar virtual function:
_physics_process(). Use it for calculations that must happen before each
physics step, like moving a character that collides with the game world. As
mentioned above, _physics_process() runs at fixed time intervals as much as
possible to keep the physics interactions stable. You can change the interval
between physics steps in the Project Settings, under Physics -> Common ->
Physics Fps. By default, it's set to run 60 times per second.

The engine calls this method before every physics step:

```
func _physics_process(delta):
    # Do something...
    pass
```

```
public override void _PhysicsProcess(double delta)
{
    // Do something...
}
```

The function _process() is not synchronized with physics. Its rate depends on
hardware and game optimization. It also runs after the physics step in
single-threaded games.

You can see the _process() function at work by creating a scene with a
single Label node, with the following script attached to it:

```
extends Label
var time = 0
func _process(delta):
    time += delta
    text = str(time) # 'text' is a built-in Label property.
```

```
using Godot;
public partial class CustomLabel : Label
{
    private double _time;
    public override void _Process(double delta)
    {
        _time += delta;
        Text = _time.ToString(); // 'Text' is a built-in Label property.
    }
}
```

When you run the scene, you should see a counter increasing each frame.
# Groups

Groups in Godot work like tags in other software. You can add a node to as many
groups as you want. Then, in code, you can use the SceneTree to:

- Get a list of nodes in a group.
- Call a method on all nodes in a group.
- Send a notification to all nodes in a group.

This is a useful feature to organize large scenes and decouple code.

## Managing groups

Groups are created by adding a node to a new group name, and likewise they are
removed by removing all nodes from a given group.

There are two ways to add/remove nodes to groups:

- During design, by using the Groups dock in the editor, or the Groups tab in the Globals dock in project settings.
- During execution, by calling Node.add_to_group()
or Node.remove_from_group().

Tip

While not strictly required, it's recommended to use the snake_case naming
convention for group names.

### Using the Groups dock

You can create new groups using the Groups dock.

![../../_images/groups_dock.png](../../_images/groups_dock.png)

Select a node in the Scene dock then click the add button with the + symbol.

![../../_images/groups_add_new_group_button.png](../../_images/groups_add_new_group_button.png)

You should now see the Create New Group modal appear. Write the group name in the field.

You can optionally mark the option "Global", which will make the group visible project-wide,
and able to be reused in any project scene. This will also allow you to give it a description.

When done, press Ok to create it.

![../../_images/groups_add_new_group_modal.png](../../_images/groups_add_new_group_modal.png)

You should see the new groups appear in the Groups dock under Scene Groups if the Global option was
unmarked, or under Global Groups if that option was marked.

A selected Node from the Scene dock can be added into groups by marking the checkbox on the left side
of the groups in the Groups dock. The node you had selected when creating a new group will be automatically checked.

![../../_images/groups_dock_with_created_groups.png](../../_images/groups_dock_with_created_groups.png)

All groups present in the project that were marked as Global, created from any scene, will be visible under Global Groups.

Any other group derived from nodes in the current scene will appear under Scene Groups.

Warning

The same underlying logic is used for both Global and Scene groups.
Groups with the same name are considered one and the same. This feature is purely organizational.

![../../_images/groups_node_tab_with_multiple_types_of_groups.png](../../_images/groups_node_tab_with_multiple_types_of_groups.png)

You can manage Global Groups in the Groups tab of the Globals dock, inside Project Settings. There, you will be able to add new
global groups, or change existing groups' names and descriptions.

![../../_images/groups_global_groups_settings.png](../../_images/groups_global_groups_settings.png)

### Using code

You can also manage groups from scripts. The following code adds the node to
which you attach the script to the guards group as soon as it enters the
scene tree.

```
func _ready():
    add_to_group("guards")
```

```
public override void _Ready()
{
    base._Ready();
    AddToGroup("guards");
}
```

Imagine you're creating an infiltration game. When an
enemy spots the player, you want all guards and robots to be on alert.

In the fictional example below, we use SceneTree.call_group() to alert all
enemies that the player was spotted.

```
func _on_player_spotted():
    get_tree().call_group("guards", "enter_alert_mode")
```

```
public void _OnPlayerDiscovered()
{
    GetTree().CallGroup("guards", "enter_alert_mode");
}
```

The above code calls the function enter_alert_mode on every member of the
group guards.

To get the full list of nodes in the guards group as an array, you can call
SceneTree.get_nodes_in_group():

```
var guards = get_tree().get_nodes_in_group("guards")
```

```
var guards = GetTree().GetNodesInGroup("guards");
```

The SceneTree class provides many more useful methods
to interact with scenes, their node hierarchy, and groups. It allows you to
switch scenes easily or reload them, quit the game or pause and unpause it. It
also provides useful signals.
# Nodes and scene instances

This guide explains how to get nodes, create nodes, add them as a child, and
instantiate scenes from code.

See also

Check the Creating instances tutorial to learn about Godot's approach to scene instancing.

## Getting nodes

You can get a reference to a node by calling the Node.get_node() method. For this to work, the child node must be
present in the scene tree. Getting it in the parent node's _ready() function
guarantees that.

If, for example,  you have a scene tree like this, and you want to get a reference to the
Sprite2D and Camera2D nodes to access them in your script.

![../../_images/nodes_and_scene_instances_player_scene_example.png](../../_images/nodes_and_scene_instances_player_scene_example.png)

To do so, you can use the following code.

```
var sprite2d
var camera2d
func _ready():
    sprite2d = get_node("Sprite2D")
    camera2d = get_node("Camera2D")
```

```
private Sprite2D _sprite2D;
private Camera2D _camera2D;
public override void _Ready()
{
    base._Ready();
    _sprite2D = GetNode("Sprite2D");
    _camera2D = GetNode("Camera2D");
}
```

Note that you get nodes using their name, not their type. Above, "Sprite2D" and
"Camera2D" are the nodes' names in the scene.

![../../_images/nodes_and_scene_instances_sprite_node.png](../../_images/nodes_and_scene_instances_sprite_node.png)

If you rename the Sprite2D node as Skin in the Scene dock, you have to change the
line that gets the node to get_node("Skin") in the script.

![../../_images/nodes_and_scene_instances_sprite_node_renamed.png](../../_images/nodes_and_scene_instances_sprite_node_renamed.png)

## Node paths

When getting a reference to a node, you're not limited to getting a direct child. The get_node() function
supports paths, a bit like when working with a file browser. Add a slash to
separate nodes.

Take the following example scene, with the script attached to the UserInterface
node.

![../../_images/nodes_and_scene_instances_ui_scene_example.png](../../_images/nodes_and_scene_instances_ui_scene_example.png)

To get the AnimationPlayer node, you would use the following code.

```
var animation_player
func _ready():
    animation_player = get_node("ShieldBar/AnimationPlayer")
```

```
private AnimationPlayer _animationPlayer;
public override void _Ready()
{
    base._Ready();
    _animationPlayer = GetNode("ShieldBar/AnimationPlayer");
}
```

Note

As with file paths, you can use ".." to get a parent node. The best
practice is to avoid doing that though not to break encapsulation.
You can also start the path with a forward
slash to make it absolute, in which case your topmost node would be
"/root", the application's predefined root viewport.

### Syntactic sugar

You can use two shorthands to shorten your code in GDScript. Firstly, putting the
@onready annotation before a member variable makes it initialize right before
the _ready() callback.

```gdscript
@onready var sprite2d = get_node("Sprite2D")
```

There is also a short notation for get_node(): the dollar sign, "$". You
place it before the name or path of the node you want to get.

```gdscript
@onready var sprite2d = $Sprite2D
@onready var animation_player = $ShieldBar/AnimationPlayer
```

## Creating nodes

To create a node from code, call its new() method like for any other
class-based datatype.

You can store the newly created node's reference in a variable and call
add_child() to add it as a child of the node to which you attached the
script.

```
var sprite2d
func _ready():
    sprite2d = Sprite2D.new() # Create a new Sprite2D.
    add_child(sprite2d) # Add it as a child of this node.
```

```
private Sprite2D _sprite2D;
public override void _Ready()
{
    base._Ready();
    _sprite2D = new Sprite2D(); // Create a new Sprite2D.
    AddChild(_sprite2D); // Add it as a child of this node.
}
```

To delete a node and free it from memory, you can call its queue_free()
method. Doing so queues the node for deletion at the end of the current frame
after it has finished processing. At that point, the engine removes the node from
the scene and frees the object in memory.

```
sprite2d.queue_free()
```

```
_sprite2D.QueueFree();
```

Before calling sprite2d.queue_free(), the remote scene tree looks like this.

![../../_images/nodes_and_scene_instances_remote_tree_with_sprite.png](../../_images/nodes_and_scene_instances_remote_tree_with_sprite.png)

After the engine freed the node, the remote scene tree doesn't display the
sprite anymore.

![../../_images/nodes_and_scene_instances_remote_tree_no_sprite.png](../../_images/nodes_and_scene_instances_remote_tree_no_sprite.png)

You can alternatively call free() to immediately destroy the node. You
should do this with care as any reference to it will instantly become null.
We recommend using queue_free() unless you know what you're doing.

When you free a node, it also frees all its children. Thanks to this, to delete
an entire branch of the scene tree, you only have to free the topmost parent
node.

## Instancing scenes

Scenes are templates from which you can create as many reproductions as you'd
like. This operation is called instancing, and doing it from code happens in two
steps:

1. Loading the scene from the local drive.
2. Creating an instance of the loaded PackedScene
resource.

```
var scene = load("res://my_scene.tscn")
```

```
var scene = GD.Load("res://MyScene.tscn");
```

Preloading the scene can improve the user's experience as the load operation
happens when the compiler reads the script and not at runtime. This feature is
only available with GDScript.

```
var scene = preload("res://my_scene.tscn")
```

At that point, scene is a packed scene resource, not a node. To create the
actual node, you need to call PackedScene.instantiate(). It returns a tree of nodes that you can use
as a child of your current node.

```
var instance = scene.instantiate()
add_child(instance)
```

```
var instance = scene.Instantiate();
AddChild(instance);
```

The advantage of this two-step process is you can keep a packed scene loaded and
create new instances on the fly. For example, to quickly instance several
enemies or bullets.
# Overridable functions

Godot's Node class provides virtual functions you can override to update nodes
every frame or on specific events, like when they enter the scene tree.

This document presents the ones you'll use most often.

See also

Under the hood, these functions rely on Godot's low-level
notifications system. To learn more about it, see
Godot notifications.

Two functions allow you to initialize and get nodes besides the class's
constructor: _enter_tree() and _ready().

When the node enters the Scene Tree, it becomes active and the engine calls its
_enter_tree() method. That node's children may not be part of the active scene yet. As
you can remove and re-add nodes to the scene tree, this function may be called
multiple times throughout a node's lifetime.

Most of the time, you'll use _ready() instead. This function is called only
once in a node's lifetime, after _enter_tree(). _ready() ensures that all children
have entered the scene tree first, so you can safely call get_node() on them.

See also

To learn more about getting node references, read
Nodes and scene instances.

Another related callback is _exit_tree(), which the engine calls every time
a node is about to exit the scene tree. This can be when you call Node.remove_child() or when you free a node.

```
# Called every time the node enters the scene tree.
func _enter_tree():
    pass
# Called when both the node and its children have entered the scene tree.
func _ready():
    pass
# Called when the node is about to leave the scene tree, after all its
# children received the _exit_tree() callback.
func _exit_tree():
    pass
```

```
// Called every time the node enters the scene tree.
public override void _EnterTree()
{
    base._EnterTree();
}
// Called when both the node and its children have entered the scene tree.
public override void _Ready()
{
    base._Ready();
}
// Called when the node is about to leave the scene tree, after all its
// children.
public override void _ExitTree()
{
    base._ExitTree();
}
```

The two virtual methods _process() and _physics_process() allow you to
update the node, every frame and every physics frame respectively. For more
information, read the dedicated documentation:
Idle and Physics Processing.

```
# Called every frame.
func _process(delta):
    pass
# Called every physics frame.
func _physics_process(delta):
    pass
```

```
public override void _Process(double delta)
{
    // Called every frame.
    base._Process(delta);
}
public override void _PhysicsProcess(double delta)
{
    // Called every physics frame.
    base._PhysicsProcess(delta);
}
```

Two more essential built-in node callback functions are
Node._unhandled_input() and
Node._input(), which you use to both receive
and process individual input events. The _unhandled_input() method receives
every key press, mouse click, etc. that have not been handled already in an
_input() callback or in a user interface component. You want to use it for
gameplay input in general. The _input() callback allows you to intercept and
process input events before _unhandled_input() gets them.

To learn more about inputs in Godot, see the Input section.

```
# Called once for every event.
func _unhandled_input(event):
    pass
# Called once for every event before _unhandled_input(), allowing you to
# consume some events.
func _input(event):
    pass
```

```
// Called once for every event.
public override void _UnhandledInput(InputEvent @event)
{
    base._UnhandledInput(@event);
}
// Called once for every event before _UnhandledInput(), allowing you to
// consume some events.
public override void _Input(InputEvent @event)
{
    base._Input(@event);
}
```

There are some more overridable functions like
Node._get_configuration_warnings(). Specialized node types provide
more callbacks like CanvasItem._draw() to
draw programmatically or Control._gui_input() to handle clicks and input on UI elements.
# Cross-language scripting

Godot allows you to mix and match scripting languages to suit your needs.
This means a single project can define nodes in both C# and GDScript.
This page will go through the possible interactions between two nodes written
in different languages.

The following two scripts will be used as references throughout this page.

```
extends Node
var my_property: String = "my gdscript value":
    get:
        return my_property
    set(value):
        my_property = value
signal my_signal
signal my_signal_with_params(msg: String, n: int)
func print_node_name(node: Node) -> void:
    print(node.get_name())
func print_array(arr: Array) -> void:
    for element in arr:
        print(element)
func print_n_times(msg: String, n: int) -> void:
    for i in range(n):
        print(msg)
func my_signal_handler():
    print("The signal handler was called!")
func my_signal_with_params_handler(msg: String, n: int):
    print_n_times(msg, n)
```

```
using Godot;
public partial class MyCSharpNode : Node
{
    public string MyProperty { get; set; } = "my c# value";
    [Signal] public delegate void MySignalEventHandler();
    [Signal] public delegate void MySignalWithParamsEventHandler(string msg, int n);
    public void PrintNodeName(Node node)
    {
        GD.Print(node.Name);
    }
    public void PrintArray(string[] arr)
    {
        foreach (string element in arr)
        {
            GD.Print(element);
        }
    }
    public void PrintNTimes(string msg, int n)
    {
        for (int i = 0; i < n; ++i)
        {
            GD.Print(msg);
        }
    }
    public void MySignalHandler()
    {
        GD.Print("The signal handler was called!");
    }
    public void MySignalWithParamsHandler(string msg, int n)
    {
        PrintNTimes(msg, n);
    }
}
```

## Instantiating nodes

If you're not using nodes from the scene tree, you'll probably want to
instantiate nodes directly from the code.

### Instantiating C# nodes from GDScript

Using C# from GDScript doesn't need much work. Once loaded
(see Classes as resources), the script can be instantiated
with new().

```gdscript
var MyCSharpScript = load("res://Path/To/MyCSharpNode.cs")
var my_csharp_node = MyCSharpScript.new()
```

Warning

When creating .cs scripts, you should always keep in mind that the class
Godot will use is the one named like the .cs file itself. If that class
does not exist in the file, you'll see the following error:
Invalid call. Nonexistent function `new` in base.

For example, MyCoolNode.cs should contain a class named MyCoolNode.

The C# class needs to derive a Godot class, for example GodotObject.
Otherwise, the same error will occur.

You also need to check your .cs file is referenced in the project's
.csproj file. Otherwise, the same error will occur.

### Instantiating GDScript nodes from C#

From the C# side, everything work the same way. Once loaded, the GDScript can
be instantiated with GDScript.New().

```csharp
var myGDScript = GD.Load("res://path/to/my_gd_script.gd");
var myGDScriptNode = (GodotObject)myGDScript.New(); // This is a GodotObject.
```

Here we are using an Object, but you can use type conversion like
explained in Type conversion and casting.

## Accessing fields

### Accessing C# fields from GDScript

Accessing C# fields from GDScript is straightforward, you shouldn't have
anything to worry about.

```gdscript
# Output: "my c# value".
print(my_csharp_node.MyProperty)
my_csharp_node.MyProperty = "MY C# VALUE"
# Output: "MY C# VALUE".
print(my_csharp_node.MyProperty)
```

### Accessing GDScript fields from C#

As C# is statically typed, accessing GDScript from C# is a bit more
convoluted. You will have to use GodotObject.Get()
and GodotObject.Set(). The first argument is the name of the field you want to access.

```csharp
// Output: "my gdscript value".
GD.Print(myGDScriptNode.Get("my_property"));
myGDScriptNode.Set("my_property", "MY GDSCRIPT VALUE");
// Output: "MY GDSCRIPT VALUE".
GD.Print(myGDScriptNode.Get("my_property"));
```

Keep in mind that when setting a field value you should only use types the
GDScript side knows about.
Essentially, you want to work with built-in types as described in
Built-in types or classes extending Object.

## Calling methods

### Calling C# methods from GDScript

Again, calling C# methods from GDScript should be straightforward. The
marshalling process will do its best to cast the arguments to match
function signatures.
If that's impossible, you'll see the following error: Invalid call. Nonexistent function `FunctionName`.

```gdscript
# Output: "my_gd_script_node" (or name of node where this code is placed).
my_csharp_node.PrintNodeName(self)
# This line will fail.
# my_csharp_node.PrintNodeName()
# Outputs "Hello there!" twice, once per line.
my_csharp_node.PrintNTimes("Hello there!", 2)
# Output: "a", "b", "c" (one per line).
my_csharp_node.PrintArray(["a", "b", "c"])
# Output: "1", "2", "3"  (one per line).
my_csharp_node.PrintArray([1, 2, 3])
```

### Calling GDScript methods from C#

To call GDScript methods from C# you'll need to use
GodotObject.Call(). The first argument is the
name of the method you want to call. The following arguments will be passed
to said method.

```csharp
// Output: "MyCSharpNode" (or name of node where this code is placed).
myGDScriptNode.Call("print_node_name", this);
// This line will fail silently and won't error out.
// myGDScriptNode.Call("print_node_name");
// Outputs "Hello there!" twice, once per line.
myGDScriptNode.Call("print_n_times", "Hello there!", 2);
string[] arr = ["a", "b", "c"];
// Output: "a", "b", "c" (one per line).
myGDScriptNode.Call("print_array", arr);
// Output: "1", "2", "3"  (one per line).
myGDScriptNode.Call("print_array", new int[] { 1, 2, 3 });
// Note how the type of each array entry does not matter
// as long as it can be handled by the marshaller.
```

## Connecting to signals

### Connecting to C# signals from GDScript

Connecting to a C# signal from GDScript is the same as connecting to a signal
defined in GDScript:

```gdscript
my_csharp_node.MySignal.connect(my_signal_handler)
my_csharp_node.MySignalWithParams.connect(my_signal_with_params_handler)
```

### Connecting to GDScript signals from C#

Connecting to a GDScript signal from C# only works with the Connect method
because no C# static types exist for signals defined by GDScript:

```csharp
myGDScriptNode.Connect("my_signal", Callable.From(MySignalHandler));
myGDScriptNode.Connect("my_signal_with_params", Callable.From(MySignalWithParamsHandler));
```

## Inheritance

A GDScript file may not inherit from a C# script. Likewise, a C# script may not
inherit from a GDScript file. Due to how complex this would be to implement,
this limitation is unlikely to be lifted in the future. See
this GitHub issue [https://github.com/godotengine/godot/issues/38352]
for more information.
# Creating script templates

Godot provides a way to use script templates as seen in the
Script Create Dialog while creating a new script:

![../../_images/script_create_dialog_templates.png](../../_images/script_create_dialog_templates.png)

A set of built-in script templates are provided with the editor, but it is
also possible to create new ones and set them by default, both per project
and at editor scope.

Templates are linked to a specific node type, so when you create a script
you will only see the templates corresponding to that particular node, or
one of its parent types.
For example, if you are creating a script for a CharacterBody3D, you will
only see templates defined for CharacterBody3Ds, Node3Ds or Nodes.

## Locating the templates

There are two places where templates can be managed.

### Editor-defined templates

These are available globally throughout any project. The location of these
templates are determined per each OS:

- Windows: %APPDATA%\Godot\script_templates\
- Linux: $HOME/.config/godot/script_templates/
- macOS: $HOME/Library/Application Support/Godot/script_templates/

If you're getting Godot from somewhere other than the official website, such
as Steam, the folder might be in a different location. You can find it using
the Godot editor. Go to Editor > Open Editor Data/Settings Folder and it
will open a folder in your file browser, inside that folder is the
script_templates folder.

### Project-defined templates

The default path to search for templates is the
res://script_templates/ directory. The path can be changed by configuring the project setting
Editor > Script > Templates Search Path,
both via code and the editor.

If no script_templates directory is found within a project, it is simply
ignored.

### Template organization and naming

Both editor and project defined templates are organized in the following way:

```gdscript
template_path/node_type/file.extension
```

where:

- template_path is one of the 2 locations discussed in the previous two sections.
- node_type is the node it will apply to (for example, Node, or CharacterBody3D),
This is case-sensitive. If a script isn't in the proper node_type folder, it won't be detected.
- file is the custom name you can chose for the template (for example, platformer_movement or smooth_camera).
- extension indicates which language the template will apply to (it should be gd for GDScript or cs for C#).

For example:

- script_templates/Node/smooth_camera.gd
- script_templates/CharacterBody3D/platformer_movement.gd

## Default behavior and overriding it

By default:

- the template's name is the same as the file name (minus the extension, prettyfied)
- the description is empty
- the space indent is set to 4
- the template will not be set as the default for the given node

It is possible to customize this behavior by adding meta headers at the start
of your file, like this:

```
# meta-name: Platformer movement
# meta-description: Predefined movement for classical platformers
# meta-default: true
# meta-space-indent: 4
```

```
// meta-name: Platformer movement
// meta-description: Predefined movement for classical platformers
// meta-default: true
// meta-space-indent: 4
```

In this case, the name will be set to "Platformer movement", with the given custom description, and
it will be set as the default template for the node in which directory it has been saved.

This is an example of utilizing custom templates at editor and project level:

![../../_images/script_create_dialog_custom_templates.png](../../_images/script_create_dialog_custom_templates.png)

Note

The script templates have the same extension as the regular script
files. This may lead to an issue of a script parser treating those templates as
actual scripts within a project. To avoid this, make sure to ignore the
directory containing them by creating an empty .gdignore file. The directory won't be
visible throughout the project's filesystem anymore, yet the templates can be
modified by an external text editor anytime.

Tip

By default, every C# file inside the project directory is included in the compilation.
Script templates must be manually excluded from the C# project to avoid build errors.
See Exclude files from the build [https://learn.microsoft.com/en-us/visualstudio/msbuild/how-to-exclude-files-from-the-build] in the Microsoft documentation.

It is possible to create editor-level templates that have the same level as a project-specific
templates, and also that have the same name as a built-in one, all will be shown on the new script
dialog.

## Default template

To override the default template, create a custom template at editor or project level inside a
Node directory (or a more specific type, if only a subtype wants to be overridden) and start
the file with the meta-default: true header.

Only one template can be set as default at the same time for the same node type.

The Default templates for basic Nodes, for both GDScript and C#, are shown here so you can
use these as the base for creating other templates:

```
# meta-description: Base template for Node with default Godot cycle methods
extends _BASE_
# Called when the node enters the scene tree for the first time.
func _ready() -> void:
    pass # Replace with function body.
# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
    pass
```

```
// meta-description: Base template for Node with default Godot cycle methods
using _BINDINGS_NAMESPACE_;
using System;
public partial class _CLASS_ : _BASE_
{
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
    }
    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }
}
```

The Godot editor provides a set of useful built-in node-specific templates, such as
basic_movement for both CharacterBody2D and
CharacterBody3D and plugin for
EditorPlugin.

## List of template placeholders

The following describes the complete list of built-in template placeholders
which are currently implemented.

### Base placeholders

Placeholder | Description
_BINDINGS_NAMESPACE_ | The name of the Godot namespace (used in C# only).
_CLASS_ | The name of the new class.
_CLASS_SNAKE_CASE_ | The name of the new class as snake_case
(used in GDScript only).
_BASE_ | The base type a new script inherits from.
_TS_ | Indentation placeholder. The exact type and number
of whitespace characters used for indentation is
determined by the text_editor/indent/type and
text_editor/indent/size settings in the
EditorSettings
respectively. Can be overridden by the
meta-space-indent header on the template.

### Type placeholders

There used to be, in Godot 3.x, placeholders for GDScript type hints that
would get replaced whenever a template was used to create a new script, such as:
%INT_TYPE%, %STRING_TYPE%, %FLOAT_TYPE% or %VOID_RETURN%.

The placeholders no longer work for Godot 4.x, but if the setting
text_editor/completion/add_type_hints from
EditorSettings is disabled, type hints
for parameters and return types will be automatically removed for a few
base types:

- int
- String
- Array[String]
- float
- void
- := will be transformed into =
# Evaluating expressions

Godot provides an Expression class you can use to evaluate expressions.

An expression can be:

- A mathematical expression such as (2 + 4) * 16/4.0.
- A boolean expression such as true && false.
- A built-in method call like deg_to_rad(90).
- A method call on a user-provided script like update_health(),
if base_instance is set to a value other than null when calling
Expression.execute().

Note

The Expression class is independent from GDScript.
It's available even if you compile Godot with the GDScript module disabled.

## Basic usage

To evaluate a mathematical expression, use:

```gdscript
var expression = Expression.new()
expression.parse("20 + 10*2 - 5/2.0")
var result = expression.execute()
print(result)  # 37.5
```

The following operators are available:

Operator | Notes
Addition + | Can also be used to concatenate strings and arrays:
- "hello" + " world" = hello world
- [1, 2] + [3, 4] = [1, 2, 3, 4]
Subtraction (-) |
Multiplication (*) |
Division (/) | Performs and integer division if both operands are integers.
If at least one of them is a floating-point number, returns a floating-point value.
Remainder (%) | Returns the remainder of an integer division (modulo).
The result will always have the sign of the dividend.
Conjunction (&&) | Returns the result of a boolean AND.
Disjunction (||) | Returns the result of a boolean OR.
Negation (!) | Returns the result of a boolean NOT.

Spaces around operators are optional. Also, keep in mind the usual
order of operations [https://en.wikipedia.org/wiki/Order_of_operations]
applies. Use parentheses to override the order of operations if needed.

All the Variant types supported in Godot can be used: integers, floating-point
numbers, strings, arrays, dictionaries, colors, vectors, …

Arrays and dictionaries can be indexed like in GDScript:

```gdscript
# Returns 1.
[1, 2][0]
# Returns 3. Negative indices can be used to count from the end of the array.
[1, 3][-1]
# Returns "green".
{"favorite_color": "green"}["favorite_color"]
# All 3 lines below return 7.0 (Vector3 is floating-point).
Vector3(5, 6, 7)[2]
Vector3(5, 6, 7)["z"]
Vector3(5, 6, 7).z
```

## Passing variables to an expression

You can pass variables to an expression. These variables will then
become available in the expression's "context" and will be substituted when used
in the expression:

```gdscript
var expression = Expression.new()
# Define the variable names first in the second parameter of `parse()`.
# In this example, we use `x` for the variable name.
expression.parse("20 + 2 * x", ["x"])
# Then define the variable values in the first parameter of `execute()`.
# Here, `x` is assigned the integer value 5.
var result = expression.execute([5])
print(result)  # 30
```

Both the variable names and variable values must be specified as an array,
even if you only define one variable. Also, variable names are case-sensitive.

## Setting a base instance for the expression

By default, an expression has a base instance of null. This means the
expression has no base instance associated to it.

When calling Expression.execute(),
you can set the value of the base_instance parameter to a specific object
instance such as self, another script instance or even a singleton:

```gdscript
func double(number):
    return number * 2
func _ready():
    var expression = Expression.new()
    expression.parse("double(10)")
    # This won't work since we're not passing the current script as the base instance.
    var result = expression.execute([], null)
    print(result)  # null
    # This will work since we're passing the current script (i.e. self)
    # as the base instance.
    result = expression.execute([], self)
    print(result)  # 20
```

Associating a base instance allows doing the following:

- Reference the instance's constants (const) in the expression.
- Reference the instance's member variables (var) in the expression.
- Call methods defined in the instance and use their return values in the expression.

Warning

Setting a base instance to a value other than null allows referencing
constants, member variables, and calling all methods defined in the script
attached to the instance. Allowing users to enter expressions may allow
cheating in your game, or may even introduce security vulnerabilities if you
allow arbitrary clients to run expressions on other players' devices.

## Example script

The script below demonstrates what the Expression class is capable of:

```gdscript
const DAYS_IN_YEAR = 365
var script_member_variable = 1000
func _ready():
    # Constant boolean expression.
    evaluate("true && false")
    # Boolean expression with variables.
    evaluate("!(a && b)", ["a", "b"], [true, false])
    # Constant mathexpression.
    evaluate("2 + 2")
    # Math expression with variables.
    evaluate("x + y", ["x", "y"], [60, 100])
    # Call built-in method (built-in math function call).
    evaluate("deg_to_rad(90)")
    # Call user method (defined in the script).
    # We can do this because the expression execution is bound to `self`
    # in the `evaluate()` method.
    # Since this user method returns a value, we can use it in math expressions.
    evaluate("call_me() + DAYS_IN_YEAR + script_member_variable")
    evaluate("call_me(42)")
    evaluate("call_me('some string')")
func evaluate(command, variable_names = [], variable_values = []) -> void:
    var expression = Expression.new()
    var error = expression.parse(command, variable_names)
    if error != OK:
        push_error(expression.get_error_text())
        return
    var result = expression.execute(variable_values, self)
    if not expression.has_execute_failed():
        print(str(result))
func call_me(argument = null):
    print("\nYou called 'call_me()' in the expression text.")
    if argument:
        print("Argument passed: %s" % argument)
    # The method's return value is also the expression's return value.
    return 0
```

The output from the script will be:

```gdscript
false
true
4
160
1.5707963267949
You called 'call_me()' in the expression text.
1365
You called 'call_me()' in the expression text.
Argument passed: 42
0
You called 'call_me()' in the expression text.
Argument passed: some string
0
```

## Built-in functions

All methods in the Global Scope are available in the
Expression class, even if no base instance is bound to the expression.
The same parameters and return types are available.

However, unlike GDScript, parameters are always required even if they're
specified as being optional in the class reference. In contrast, this
restriction on arguments doesn't apply to user-made functions when you bind a
base instance to the expression.
# Change scenes manually

Sometimes it helps to have more control over how you swap scenes around.
A Viewport's child nodes will render to the image
it generates. This holds true even for nodes outside of the "current"
scene. Autoloads fall into this category, and also scenes which you
instantiate and add to the tree at runtime:

```
var simultaneous_scene = preload("res://levels/level2.tscn").instantiate()
func _add_a_scene_manually():
    # This is like autoloading the scene, only
    # it happens after already loading the main scene.
    get_tree().root.add_child(simultaneous_scene)
```

```
public Node simultaneousScene;
public MyClass()
{
    simultaneousScene = ResourceLoader.Load("res://levels/level2.tscn").Instantiate();
}
public void _AddASceneManually()
{
    // This is like autoloading the scene, only
    // it happens after already loading the main scene.
    GetTree().Root.AddChild(simultaneousScene);
}
```

To complete the cycle and swap out the new scene with the old one,
you have a choice to make. Many strategies exist for removing a scene
from view of the Viewport. The tradeoffs involve
balancing operation speed and memory consumption, as well as balancing data
access and integrity.

1. Delete the existing scene.
SceneTree.change_scene_to_file() and
SceneTree.change_scene_to_packed()
will delete the current scene immediately. You can also delete the
main scene. Assuming the root node's name is "Main", you could do
get_node("/root/Main").free() to delete the whole scene.

Unloads memory.

Pro: RAM is no longer dragging the dead weight.
Con: Returning to that scene is now more expensive since it must be
loaded back into memory again (takes time AND memory). Not a problem
if returning soon is unnecessary.
Con: No longer have access to that scene's data. Not a problem if
using that data soon is unnecessary.
Note: It can be useful to preserve the data in a soon-to-be-deleted
scene by re-attaching one or more of its nodes to a different scene,
or even directly to the SceneTree.

Processing stops.

Pro: No nodes means no processing, physics processing, or input
handling. The CPU is available to work on the new scene's contents.
Con: Those nodes' processing and input handling no longer operate.
Not a problem if using the updated data is unnecessary.
2. Hide the existing scene. By changing the visibility or collision
detection of the nodes, you can hide the entire node sub-tree from the
player's perspective. Use
CanvasItem.hide() to hide a scene and
CanvasItem.show() to show it again.

Memory still exists.

Pro: You can still access the data if needed.
Pro: There's no need to move any more nodes around to save data.
Con: More data is being kept in memory, which will be become a problem
on memory-sensitive platforms like web or mobile.

Processing continues.

Pro: Data continues to receive processing updates, so the scene will
keep any data within it that relies on delta time or frame data
updated.
Pro: Nodes are still members of groups (since groups belong to the
SceneTree).
Con: The CPU's attention is now divided between both scenes. Too much
load could result in low frame rates. You should be sure to test
performance as you go to ensure the target platform can support the
load from this approach.
3. Remove the existing scene from the tree. Assign a variable
to the existing scene's root node. Then use
Node.remove_child(Node) to detach the entire
scene from the tree. To attach it later, use
Node.add_child(Node).

Memory still exists (similar pros/cons as hiding it from view).
Processing stops (similar pros/cons as deleting it completely).
Pro: This variation of "hiding" it is much easier to show/hide. Rather
than potentially keeping track of multiple changes to the scene, you
only need to call the add/remove_child methods. This is similar to
disabling game objects in other engines.
Con: Unlike with hiding it from view only, the data contained within
the scene will become stale if it relies on delta time, input, groups,
or other data that is derived from SceneTree
access.

There are also cases where you may wish to have many scenes present at the same
time, such as adding your own singleton at runtime, or preserving
a scene's data between scene changes (adding the scene to the root node).

```
get_tree().root.add_child(scene)
```

```
GetTree().Root.AddChild(scene);
```

Another case may be displaying multiple scenes at the same time using
SubViewportContainers. This is optimal for
rendering different content in different parts of the screen (e.g. minimaps,
split-screen multiplayer).

Each option will have cases where it is best appropriate, so you must examine
the effects of each approach, and determine what path best fits your unique
situation.
# Instancing with signals

Signals provide a way to decouple game objects, allowing you to avoid forcing a
fixed arrangement of nodes. One sign that a signal might be called for is when
you find yourself using get_parent(). Referring directly to a node's parent
means that you can't easily move that node to another location in the scene tree.
This can be especially problematic when you are instancing objects at runtime
and may want to place them in an arbitrary location in the running scene tree.

Below we'll consider an example of such a situation: firing bullets.

## Shooting example

Consider a player character that can rotate and shoot towards the mouse. Every
time the mouse button is clicked, we create an instance of the bullet at the
player's location. See Creating instances for details.

We'll use an Area2D for the bullet, which moves in a straight line at a
given velocity:

```
extends Area2D
var velocity = Vector2.RIGHT
func _physics_process(delta):
    position += velocity * delta
```

```
using Godot;
public partial class Bullet : Area2D
{
    public Vector2 Velocity { get; set; } = Vector2.Right;
    public override void _PhysicsProcess(double delta)
    {
        Position += Velocity * (float)delta;
    }
}
```

However, if the bullets are added as children of the player, then they will
remain "attached" to the player as it rotates:

![../../_images/signals_shoot1.gif](../../_images/signals_shoot1.gif)

Instead, we need the bullets to be independent of the player's movement - once
fired, they should continue traveling in a straight line and the player can no
longer affect them. Instead of being added to the scene tree as a child of the
player, it makes more sense to add the bullet as a child of the "main" game
scene, which may be the player's parent or even further up the tree.

You could do this by adding the bullet to the main scene directly:

```
var bullet_instance = Bullet.instantiate()
get_parent().add_child(bullet_instance)
```

```
Node bulletInstance = Bullet.Instantiate();
GetParent().AddChild(bulletInstance);
```

However, this will lead to a different problem. Now if you try to test your
"Player" scene independently, it will crash on shooting, because there is no
parent node to access. This makes it a lot harder to test your player code
independently and also means that if you decide to change your main scene's
node structure, the player's parent may no longer be the appropriate node to
receive the bullets.

The solution to this is to use a signal to "emit" the bullets from the player.
The player then has no need to "know" what happens to the bullets after that -
whatever node is connected to the signal can "receive" the bullets and take the
appropriate action to spawn them.

Here is the code for the player using signals to emit the bullet:

```
extends Sprite2D
signal shoot(bullet, direction, location)
var Bullet = preload("res://bullet.tscn")
func _input(event):
    if event is InputEventMouseButton:
        if event.button_index == MOUSE_BUTTON_LEFT and event.pressed:
            shoot.emit(Bullet, rotation, position)
func _process(delta):
    look_at(get_global_mouse_position())
```

```
using Godot;
public partial class Player : Sprite2D
{
    [Signal]
    public delegate void ShootEventHandler(PackedScene bullet, float direction, Vector2 location);
    private PackedScene _bullet = GD.Load("res://Bullet.tscn");
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
            {
                EmitSignal(SignalName.Shoot, _bullet, Rotation, Position);
            }
        }
    }
    public override void _Process(double delta)
    {
        LookAt(GetGlobalMousePosition());
    }
}
```

In the main scene, we then connect the player's signal (it will appear in the
"Node" tab of the Inspector)

```
func _on_player_shoot(Bullet, direction, location):
    var spawned_bullet = Bullet.instantiate()
    add_child(spawned_bullet)
    spawned_bullet.rotation = direction
    spawned_bullet.position = location
    spawned_bullet.velocity = spawned_bullet.velocity.rotated(direction)
```

```
private void OnPlayerShoot(PackedScene bullet, float direction, Vector2 location)
{
    var spawnedBullet = bullet.Instantiate();
    AddChild(spawnedBullet);
    spawnedBullet.Rotation = direction;
    spawnedBullet.Position = location;
    spawnedBullet.Velocity = spawnedBullet.Velocity.Rotated(direction);
}
```

Now the bullets will maintain their own movement independent of the player's
rotation:

![../../_images/signals_shoot2.gif](../../_images/signals_shoot2.gif)
# Pausing games and process mode

## Introduction

In most games it is desirable to, at some point, interrupt the
game to do something else, such as taking a break or changing options.
Implementing a fine-grained control for what can be paused (and what cannot)
is a lot of work, so a simple framework for pausing is provided in
Godot.

## How pausing works

To pause the game the pause state must be set. This is done by assigning
true to the SceneTree.paused property:

```
get_tree().paused = true
```

```
GetTree().Paused = true;
```

Doing this will cause two things. First, 2D and 3D physics will be stopped
for all nodes. Second, the behavior of certain nodes will stop or start
depending on their process mode.

Note

The physics servers can be made active while the game is
paused by using their set_active methods.

## Process Modes

Each node in Godot has a "Process Mode" that defines when it processes. It can
be found and changed under a node's Node properties in the inspector.

![../../_images/pausemode.png](../../_images/pausemode.png)

You can also alter the property with code:

```
func _ready():
    process_mode = Node.PROCESS_MODE_PAUSABLE
```

```
public override void _Ready()
{
    ProcessMode = Node.ProcessModeEnum.Pausable;
}
```

This is what each mode tells a node to do:

- Inherit: Process depending on the state of the parent,
grandparent, etc. The first parent that has a non-Inherit state.
- Pausable: Process the node (and its children in Inherit
mode) only when the game is not paused.
- WhenPaused: Process the node (and its children in Inherit
mode) only when the game is paused.
- Always: Process the node (and its children in Inherit
mode) no matter what. Paused or not, this node will process.
- Disabled: The node (and its children in Inherit
mode) will not process at all.

By default, all nodes have this property in the "Inherit" state. If the
parent is set to "Inherit", then the grandparent will be checked and so
on. If a state can't be found in any of the grandparents, the pause state
in SceneTree is used. This means that, by default, when the game is paused
every node will be paused. Several things happen when a node stops processing.

The _process, _physics_process, _input, and _input_event functions
will not be called. However signals still work and cause their connected function to
run, even if that function's script is attached to a node that is not currently being processed.

Animation nodes will pause their current animation, audio nodes
will pause their current audio stream, and particles will pause. These resume
automatically when the game is no longer paused.

It is important to note that even if a node is processing while the game is
paused physics will NOT work for it by default. As stated earlier this is
because the physics servers are turned off. The physics servers can be made
active while the game is paused by using their set_active methods.

## Pause menu example

Start by creating a button that will be used to pause the game.

Create a menu containing a close button, set the Process Mode of the menu's root node
to When Paused, then hide the menu. Since the process mode is set to When Paused
on the root node, all its children and grandchildren will inherit that process mode.
This way, all the nodes in the menu will start processing when the game is paused.

Attach a script to the menu's root node, connect the pause button created earlier to a new method in
the script, and inside that method pause the game and show the pause menu.

```
func _on_pause_button_pressed():
    get_tree().paused = true
    show()
```

```
private void OnPauseButtonPressed()
{
    GetTree().Paused = true;
    Show();
}
```

Finally, connect the menu's close button to a new method in the script. Inside that method,
unpause the game and hide the pause menu.

```
func _on_close_button_pressed():
    hide()
    get_tree().paused = false
```

```
private void OnCloseButtonPressed()
{
    Hide();
    GetTree().Paused = false;
}
```

You should now have a working pause menu.
# File system

## Introduction

A file system manages how assets are stored and how they are accessed.
A well-designed file system also allows multiple developers to edit the
same source files and assets while collaborating. Godot stores
all assets as files in its file system.

## Implementation

The file system stores resources on disk. Anything, from a script, to a scene or a
PNG image is a resource to the engine. If a resource contains properties
that reference other resources on disk, the paths to those resources are also
included. If a resource has sub-resources that are built-in, the resource is
saved in a single file together with all the bundled sub-resources. For
example, a font resource is often bundled together with the font textures.

The Godot file system avoids using metadata files. Existing asset managers and VCSs
are better than anything we can implement, so Godot tries its best to play along
with Subversion, Git, Mercurial, etc.

Example of file system contents:

```
/project.godot
/enemy/enemy.tscn
/enemy/enemy.gd
/enemy/enemysprite.png
/player/player.gd
```

## project.godot

The project.godot file is the project description file, and it is always found
at the root of the project. In fact, its location defines where the root is. This
is the first file that Godot looks for when opening a project.

This file contains the project configuration in plain text, using the win.ini
format. Even an empty project.godot can function as a basic definition of
a blank project.

## Path delimiter

Godot only supports / as a path delimiter. This is done for
portability reasons. All operating systems support this, even Windows,
so a path such as C:\project\project.godot needs to be typed as
C:/project/project.godot.

## Resource path

When accessing resources, using the host OS file system layout can be
cumbersome and non-portable. To solve this problem, the special path
res:// was created.

The path res:// will always point at the project root (where
project.godot is located, so res://project.godot is always
valid).

This file system is read-write only when running the project locally from
the editor. When exported or when running on different devices (such as
phones or consoles, or running from DVD), the file system will become
read-only and writing will no longer be permitted.

## User path

Writing to disk is still needed for tasks such as saving game state or
downloading content packs. To this end, the engine ensures that there is a
special path user:// that is always writable. This path resolves
differently depending on the OS the project is running on. Local path
resolution is further explained in File paths in Godot projects.

## Host file system

Alternatively host file system paths can also be used, but this is not recommended
for a released product as these paths are not guaranteed to work on all platforms.
However, using host file system paths can be useful when writing development
tools in Godot.

## Drawbacks

There are some drawbacks to this file system design. The first issue is that
moving assets around (renaming them or moving them from one path to another inside
the project) will break existing references to these assets. These references will
have to be re-defined to point at the new asset location.

To avoid this, do all your move, delete and rename operations from within Godot, on
the FileSystem dock. When you delete files in Godot, it will prompt you with a confirmation dialog
listing all selected files and any scenes that depend on those files.
Never move assets from outside Godot, or dependencies will have
to be fixed manually (Godot detects this and helps you fix them anyway, but why
go the hard route?).

The second is that, under Windows and macOS, file and path names are case insensitive.
If a developer working in a case insensitive host file system saves an asset as myfile.PNG,
but then references it as myfile.png, it will work fine on their platform, but not
on other platforms, such as Linux, Android, etc. This may also apply to exported binaries,
which use a compressed package to store all files.

It is recommended that your team clearly define a naming convention for files when
working with Godot. One fool-proof convention is to only allow lowercase
file and path names.
# Resources

## Nodes and resources

Up to this tutorial, we focused on the Node
class in Godot as that's the one you use to code behavior and
most of the engine's features rely on it. There is
another datatype that is just as important:
Resource.

Nodes give you functionality: they draw sprites, 3D models, simulate physics,
arrange user interfaces, etc. Resources are data containers. They don't
do anything on their own: instead, nodes use the data contained in resources.

Anything Godot saves or loads from disk is a resource. Be it a scene (a .tscn
or a .scn file), an image, a script... Here are some Resource examples:

- Texture
- Script
- Mesh
- Animation
- AudioStream
- Font
- Translation

When the engine loads a resource from disk, it only loads it once. If a copy
of that resource is already in memory, trying to load the resource again will
return the same copy every time. As resources only contain data, there is no need
to duplicate them.

Every object, be it a Node or a Resource, can export properties. There are many
types of Properties, like String, integer, Vector2, etc., and any of these types
can become a resource. This means that both nodes and resources can contain
resources as properties:

![../../_images/nodes_resources.png](../../_images/nodes_resources.png)

## External vs built-in

There are two ways to save resources. They can be:

1. External to a scene, saved on the disk as individual files.
2. Built-in, saved inside the .tscn or the .scn file they're attached to.

To be more specific, here's a Texture2D
in a Sprite2D node:

![../../_images/spriteprop.png](../../_images/spriteprop.png)

Clicking the resource preview allows us to view the resource's properties.

![../../_images/resourcerobi.png](../../_images/resourcerobi.png)

The path property tells us where the resource comes from. In this case, it comes
from a PNG image called robi.png. When the resource comes from a file like
this, it is an external resource. If you erase the path or this path is empty,
it becomes a built-in resource.

The switch between built-in and external resources happens when you save the
scene. In the example above, if you erase the path "res://robi.png" and
save, Godot will save the image inside the .tscn scene file.

Note

Even if you save a built-in resource, when you instance a scene multiple
times, the engine will only load one copy of it.

## Loading resources from code

There are two ways to load resources from code. First, you can use the load() function anytime:

```
func _ready():
    # Godot loads the Resource when it reads this very line.
    var imported_resource = load("res://robi.png")
    $sprite.texture = imported_resource
```

```
public override void _Ready()
{
    // Godot loads the Resource when it executes this line.
    var texture = GD.Load("res://Robi.png");
    var sprite = GetNode("sprite");
    sprite.Texture = texture;
}
```

You can also preload resources. Unlike load, this function will read the
file from disk and load it at compile-time. As a result, you cannot call preload
with a variable path: you need to use a constant string.

```
func _ready():
    # Godot loads the resource at compile-time
    var imported_resource = preload("res://robi.png")
    get_node("sprite").texture = imported_resource
```

```
// 'preload()' is unavailable in C Sharp.
```

## Loading scenes

Scenes are also resources, but there is a catch. Scenes saved to disk are
resources of type PackedScene. The
scene is packed inside a Resource.

To get an instance of the scene, you have to use the
PackedScene.instantiate() method.

```
func _on_shoot():
        var bullet = preload("res://bullet.tscn").instantiate()
        add_child(bullet)
```

```
private PackedScene _bulletScene = GD.Load("res://Bullet.tscn");
private void OnShoot()
{
    Node bullet = _bulletScene.Instantiate();
    AddChild(bullet);
}
```

This method creates the nodes in the scene's hierarchy, configures them, and
returns the root node of the scene. You can then add it as a child of any other
node.

The approach has several advantages. As the PackedScene.instantiate() function is fast, you can create new
enemies, bullets, effects, etc. without having to load them again from disk each
time. Remember that, as always, images, meshes, etc. are all shared between the
scene instances.

## Freeing resources

When a Resource is no longer in use, it will automatically free itself.
Since, in most cases, Resources are contained in Nodes, when you free a node,
the engine frees all the resources it owns as well if no other node uses them.

## Creating your own resources

Like any Object in Godot, users can also script Resources. Resource scripts
inherit the ability to freely translate between object properties and serialized
text or binary data (*.tres, *.res). They also inherit the reference-counting
memory management from the RefCounted type.

This comes with many distinct advantages over alternative data
structures, such as JSON, CSV, or custom TXT files. Users can only import these
assets as a Dictionary (JSON) or as a
FileAccess to parse. What sets Resources apart is their
inheritance of Object, RefCounted,
and Resource features:

- They can define constants, so constants from other data fields or objects are not needed.
- They can define methods, including setter/getter methods for properties. This allows for abstraction and encapsulation of the underlying data. If the Resource script's structure needs to change, the game using the Resource need not also change.
- They can define signals, so Resources can trigger responses to changes in the data they manage.
- They have defined properties, so users know 100% that their data will exist.
- Resource auto-serialization and deserialization is a built-in Godot Engine feature. Users do not need to implement custom logic to import/export a resource file's data.
- Resources can even serialize sub-Resources recursively, meaning users can design even more sophisticated data structures.
- Users can save Resources as version-control-friendly text files (*.tres). Upon exporting a game, Godot serializes resource files as binary files (*.res) for increased speed and compression.
- Godot Engine's Inspector renders and edits Resource files out-of-the-box. As such, users often do not need to implement custom logic to visualize or edit their data. To do so, double-click the resource file in the FileSystem dock or click the folder icon in the Inspector and open the file in the dialog.
- They can extend other resource types besides just the base Resource.

Godot makes it easy to create custom Resources in the Inspector.

1. Create a new Resource object in the Inspector. This can even be a type that derives Resource, so long as your script is extending that type.
2. Set the script property in the Inspector to be your script.

The Inspector will now display your Resource script's custom properties. If one edits
those values and saves the resource, the Inspector serializes the custom properties
too! To save a resource from the Inspector, click the save icon at the top of the Inspector,
and select "Save" or "Save As...".

If the script's language supports script classes,
then it streamlines the process. Defining a name for your script alone will add it to
the Inspector's creation dialog. This will auto-add your script to the Resource
object you create.

Let's see some examples.
Create a Resource and name it bot_stats.
It should appear in your file tab with the full name bot_stats.tres.
Without a script, it's useless, so let's add some data and logic!
Attach a script to it named bot_stats.gd (or just create a new script, and then drag it to it).

Note

To make the new resource class appear in the Create Resource GUI you need to provide a class name for GDScript, or use the [GlobalClass] attribute in C#.

```
class_name BotStats
extends Resource
@export var health: int
@export var sub_resource: Resource
@export var strings: PackedStringArray
# Make sure that every parameter has a default value.
# Otherwise, there will be problems with creating and editing
# your resource via the inspector.
func _init(p_health = 0, p_sub_resource = null, p_strings = []):
    health = p_health
    sub_resource = p_sub_resource
    strings = p_strings
```

```
// BotStats.cs
using Godot;
namespace ExampleProject
{
    [GlobalClass]
    public partial class BotStats : Resource
    {
        [Export]
        public int Health { get; set; }
        [Export]
        public Resource SubResource { get; set; }
        [Export]
        public string[] Strings { get; set; }
        // Make sure you provide a parameterless constructor.
        // In C#, a parameterless constructor is different from a
        // constructor with all default values.
        // Without a parameterless constructor, Godot will have problems
        // creating and editing your resource via the inspector.
        public BotStats() : this(0, null, null) {}
        public BotStats(int health, Resource subResource, string[] strings)
        {
            Health = health;
            SubResource = subResource;
            Strings = strings ?? System.Array.Empty();
        }
    }
}
```

Now, create a CharacterBody3D, name it Bot, and add the following script to it:

```
extends CharacterBody3D
@export var stats: Resource
func _ready():
    # Uses an implicit, duck-typed interface for any 'health'-compatible resources.
    if stats:
        stats.health = 10
        print(stats.health)
        # Prints "10"
```

```
// Bot.cs
using Godot;
namespace ExampleProject
{
    public partial class Bot : CharacterBody3D
    {
        [Export]
        public Resource Stats;
        public override void _Ready()
        {
            if (Stats is BotStats botStats)
            {
                GD.Print(botStats.Health); // Prints '10'.
            }
        }
    }
}
```

Now, select the CharacterBody3D node which we named bot, and drag&drop the bot_stats.tres resource onto the Inspector. It should print 10! Obviously, this setup can be used for more advanced features than this, but as long you really understand how it all worked, you should figure out everything else related to Resources.

Note

Resource scripts are similar to Unity's ScriptableObjects. The Inspector
provides built-in support for custom resources. If desired though, users
can even design their own Control-based tool scripts and combine them
with an EditorPlugin to create custom
visualizations and editors for their data.

Unreal Engine's DataTables and CurveTables are also easy to recreate with
Resource scripts. DataTables are a String mapped to a custom struct, similar
to a Dictionary mapping a String to a secondary custom Resource script.

```
# bot_stats_table.gd
extends Resource
const BotStats = preload("bot_stats.gd")
var data = {
    "GodotBot": BotStats.new(10), # Creates instance with 10 health.
    "DifferentBot": BotStats.new(20) # A different one with 20 health.
}
func _init():
    print(data)
```

```
using Godot;
[GlobalClass]
public partial class BotStatsTable : Resource
{
    private Godot.Collections.Dictionary _stats = new Godot.Collections.Dictionary();
    public BotStatsTable()
    {
        _stats["GodotBot"] = new BotStats(10); // Creates instance with 10 health.
        _stats["DifferentBot"] = new BotStats(20); // A different one with 20 health.
        GD.Print(_stats);
    }
}
```

Instead of inlining the Dictionary values, one could also, alternatively:

1. Import a table of values from a spreadsheet and generate these key-value pairs.
2. Design a visualization within the editor and create a plugin that adds it
to the Inspector when you open these types of Resources.

CurveTables are the same thing, except mapped to an Array of float values
or a Curve/Curve2D resource object.

Warning

Beware that resource files (*.tres/*.res) will store the path of the script
they use in the file. When loaded, they will fetch and load this script as an
extension of their type. This means that trying to assign an
inner class of a script (i.e. using the class keyword in GDScript) won't
work. Godot will not serialize the custom properties on the script inner class properly.

In the example below, Godot would load the Node script, see that it doesn't
extend Resource, and then determine that the script failed to load for the
Resource object since the types are incompatible.

```
extends Node
class MyResource:
    extends Resource
    @export var value = 5
func _ready():
    var my_res = MyResource.new()
    # This will NOT serialize the 'value' property.
    ResourceSaver.save(my_res, "res://my_res.tres")
```

```
using Godot;
public partial class MyNode : Node
{
    [GlobalClass]
    public partial class MyResource : Resource
    {
        [Export]
        public int Value { get; set; } = 5;
    }
    public override void _Ready()
    {
        var res = new MyResource();
        // This will NOT serialize the 'Value' property.
        ResourceSaver.Save(res, "res://MyRes.tres");
    }
}
```
# Singletons (Autoload)

## Introduction

Godot's scene system, while powerful and flexible, has a drawback: there is no
method for storing information (e.g. a player's score or inventory) that is
needed by more than one scene.

It's possible to address this with some workarounds, but they come with their
own limitations:

- You can use a "master" scene that loads and unloads other scenes as
its children. However, this means you can no longer run those scenes
individually and expect them to work correctly.
- Information can be stored to disk in user:// and then loaded by scenes
that require it, but frequently saving and loading data is cumbersome and
may be slow.

The Singleton pattern [https://en.wikipedia.org/wiki/Singleton_pattern] is
a useful tool for solving the common use case where you need to store
persistent information between scenes. In our case, it's possible to reuse the
same scene or class for multiple singletons as long as they have different
names.

Using this concept, you can create objects that:

- Are always loaded, no matter which scene is currently running.
- Can store global variables such as player information.
- Can handle switching scenes and between-scene transitions.
- Act like a singleton, since GDScript does not support global variables by design.

Autoloading nodes and scripts can give us these characteristics.

Note

Godot won't make an Autoload a "true" singleton as per the singleton design
pattern. It may still be instanced more than once by the user if desired.

Tip

If you're creating an autoload as part of an editor plugin, consider
registering it automatically in the Project Settings
when the plugin is enabled.

## Autoload

You can create an Autoload to load a scene or a script that inherits from
Node.

Note

When autoloading a script, a Node will be created and the script will be
attached to it. This node will be added to the root viewport before any
other scenes are loaded.

![../../_images/singleton.png](../../_images/singleton.png)

To autoload a scene or script, start from the menu and navigate to
Project > Project Settings > Globals > Autoload.

![../../_images/autoload_tab.png](../../_images/autoload_tab.png)

Here you can add any number of scenes or scripts. Each entry in the list
requires a name, which is assigned as the node's name property. The order of
the entries as they are added to the global scene tree can be manipulated using
the up/down arrow keys. Like regular scenes, the engine will read these nodes
in top-to-bottom order.

![../../_images/autoload_example.png](../../_images/autoload_example.png)

If the Enable column is checked (which is the default), then the singleton can
be accessed directly in GDScript:

```
PlayerVariables.health -= 10
```

The Enable column has no effect in C# code. However, if the singleton is a
C# script, a similar effect can be achieved by including a static property
called Instance and assigning it in _Ready():

```
public partial class PlayerVariables : Node
{
    public static PlayerVariables Instance { get; private set; }
    public int Health { get; set; }
    public override void _Ready()
    {
        Instance = this;
    }
}
```

This allows the singleton to be accessed from C# code without GetNode() and
without a typecast:

```
PlayerVariables.Instance.Health -= 10;
```

Note that autoload objects (scripts and/or scenes) are accessed just like any
other node in the scene tree. In fact, if you look at the running scene tree,
you'll see the autoloaded nodes appear:

![../../_images/autoload_runtime.png](../../_images/autoload_runtime.png)

Warning

Autoloads must not be removed using free() or queue_free() at
runtime, or the engine will crash.

## Custom scene switcher

This tutorial will demonstrate building a scene switcher using autoloads.
For basic scene switching, you can use the
SceneTree.change_scene_to_file()
method (see Using SceneTree for details). However, if you need more
complex behavior when changing scenes, this method provides more functionality.

To begin, download the template from here:
singleton_autoload_starter.zip [https://github.com/godotengine/godot-docs-project-starters/releases/download/latest-4.x/singleton_autoload_starter.zip]
and open it in Godot.

A window notifying you that the project was last opened in an older Godot version
may appear, that's not an issue. Click Ok to open the project.

The project contains two scenes: scene_1.tscn and scene_2.tscn. Each
scene contains a label displaying the scene name and a button with its
pressed() signal connected. When you run the project, it starts in
scene_1.tscn. However, pressing the button does nothing.

### Creating the script

Open the Script window and create a new script called global.gd.
Make sure it inherits from Node:

![../../_images/autoload_script.png](../../_images/autoload_script.png)

The next step is to add this script to the autoload list.
Starting from the menu, open
Project > Project Settings > Globals > Autoload and
select the script by clicking the browse button or typing its path:
res://global.gd. Press Add to add it to the autoload list
and name it "Global", which is required for scripts to access it
by the name "Global":

![../../_images/autoload_tutorial1.png](../../_images/autoload_tutorial1.png)

Now whenever we run any scene in the project, this script will always be loaded.

Returning to the script, it needs to fetch the current scene in the
_ready() function. Both the current scene (the one with the button) and
global.gd are children of root, but autoloaded nodes are always first. This
means that the last child of root is always the loaded scene.

```
extends Node
var current_scene = null
func _ready():
    var root = get_tree().root
    # Using a negative index counts from the end, so this gets the last child node of `root`.
    current_scene = root.get_child(-1)
```

```
using Godot;
public partial class Global : Node
{
    public Node CurrentScene { get; set; }
    public override void _Ready()
    {
        Viewport root = GetTree().Root;
        // Using a negative index counts from the end, so this gets the last child node of `root`.
        CurrentScene = root.GetChild(-1);
    }
}
```

Now we need a function for changing the scene. This function needs to free the
current scene and replace it with the requested one.

```
func goto_scene(path):
    # This function will usually be called from a signal callback,
    # or some other function in the current scene.
    # Deleting the current scene at this point is
    # a bad idea, because it may still be executing code.
    # This will result in a crash or unexpected behavior.
    # The solution is to defer the load to a later time, when
    # we can be sure that no code from the current scene is running:
    _deferred_goto_scene.call_deferred(path)
func _deferred_goto_scene(path):
    # It is now safe to remove the current scene.
    current_scene.free()
    # Load the new scene.
    var s = ResourceLoader.load(path)
    # Instance the new scene.
    current_scene = s.instantiate()
    # Add it to the active scene, as child of root.
    get_tree().root.add_child(current_scene)
    # Optionally, to make it compatible with the SceneTree.change_scene_to_file() API.
    get_tree().current_scene = current_scene
```

```
public void GotoScene(string path)
{
    // This function will usually be called from a signal callback,
    // or some other function from the current scene.
    // Deleting the current scene at this point is
    // a bad idea, because it may still be executing code.
    // This will result in a crash or unexpected behavior.
    // The solution is to defer the load to a later time, when
    // we can be sure that no code from the current scene is running:
    CallDeferred(MethodName.DeferredGotoScene, path);
}
public void DeferredGotoScene(string path)
{
    // It is now safe to remove the current scene.
    CurrentScene.Free();
    // Load a new scene.
    var nextScene = GD.Load(path);
    // Instance the new scene.
    CurrentScene = nextScene.Instantiate();
    // Add it to the active scene, as child of root.
    GetTree().Root.AddChild(CurrentScene);
    // Optionally, to make it compatible with the SceneTree.change_scene_to_file() API.
    GetTree().CurrentScene = CurrentScene;
}
```

Using Object.call_deferred(),
the second function will only run once all code from the current scene has
completed. Thus, the current scene will not be removed while it is
still being used (i.e. its code is still running).

Finally, we need to fill the empty callback functions in the two scenes:

```
# Add to 'scene_1.gd'.
func _on_button_pressed():
    Global.goto_scene("res://scene_2.tscn")
```

```
// Add to 'Scene1.cs'.
private void OnButtonPressed()
{
    var global = GetNode("/root/Global");
    global.GotoScene("res://Scene2.tscn");
}
```

and

```
# Add to 'scene_2.gd'.
func _on_button_pressed():
    Global.goto_scene("res://scene_1.tscn")
```

```
// Add to 'Scene2.cs'.
private void OnButtonPressed()
{
    var global = GetNode("/root/Global");
    global.GotoScene("res://Scene1.tscn");
}
```

Run the project and test that you can switch between scenes by pressing
the button.

Note

When scenes are small, the transition is instantaneous. However, if your
scenes are more complex, they may take a noticeable amount of time to appear.
To learn how to handle this, see the next tutorial: Background loading.

Alternatively, if the loading time is relatively short (less than 3 seconds or so),
you can display a "loading plaque" by showing some kind of 2D element just before
changing the scene. You can then hide it just after the scene is changed. This can
be used to indicate to the player that a scene is being loaded.
# Using SceneTree

## Introduction

In previous tutorials, everything revolved around the concept of
nodes. Scenes are collections of nodes. They become active once
they enter the scene tree.

## MainLoop

The way Godot works internally is as follows. There is the
OS class,
which is the only instance that runs at the beginning. Afterwards, all
drivers, servers, scripting languages, scene system, etc are loaded.

When initialization is complete, OS needs to be
supplied a MainLoop
to run. Up to this point, all this is internals working (you can check
main/main.cpp file in the source code if you are ever interested to
see how this works internally).

The user program, or game, starts in the MainLoop. This class has a few
methods, for initialization, idle (frame-synchronized callback), fixed
(physics-synchronized callback), and input. Again, this is low
level and when making games in Godot, writing your own MainLoop seldom makes sense.

## SceneTree

One of the ways to explain how Godot works is that it's a high-level
game engine over a low-level middleware.

The scene system is the game engine, while the OS
and servers are the low-level API.

The scene system provides its own main loop to OS,
SceneTree.
This is automatically instanced and set when running a scene, no need
to do any extra work.

It's important to know that this class exists because it has a few
important uses:

- It contains the root Viewport, to which a
scene is added as a child when it's first opened to become
part of the Scene Tree (more on that next).
- It contains information about the groups and has the means to call all
nodes in a group or get a list of them.
- It contains some global state functionality, such as setting pause
mode or quitting the process.

When a node is part of the Scene Tree, the
SceneTree
singleton can be obtained by calling
Node.get_tree().

## Root viewport

The root Viewport
is always at the top of the scene. From a node, it can be obtained in
two different ways:

```
get_tree().root # Access via scene main loop.
get_node("/root") # Access via absolute path.
```

```
GetTree().Root // Access via scene main loop.
GetNode("/root"); // Access via absolute path.
```

This node contains the main viewport. Anything that is a child of a
Viewport
is drawn inside of it by default, so it makes sense that the top of all
nodes is always a node of this type otherwise nothing would be seen.

While other viewports can be created in the scene (for split-screen
effects and such), this one is the only one that is never created by the
user. It's created automatically inside SceneTree.

## Scene tree

When a node is connected, directly or indirectly, to the root
viewport, it becomes part of the scene tree.

This means that as explained in previous tutorials, it will get the
_enter_tree() and _ready() callbacks (as well as _exit_tree()).

![../../_images/activescene.png](../../_images/activescene.png)

When nodes enter the Scene Tree, they become active. They get access
to everything they need to process, get input, display 2D and 3D visuals,
receive and send notifications, play sounds, etc. When they are removed from the
scene tree, they lose these abilities.

## Tree order

Most node operations in Godot, such as drawing 2D, processing, or getting
notifications are done in tree order, or top to bottom as seen in the
editor (also known as pre-order traversal):

![../../_images/toptobottom.png](../../_images/toptobottom.png)

For example, the top node in a scene has its _process() function
called first, then the node below it has its _process() function called,
then the node below that and so on.

An important exception is the _ready() function: each parent node has its
_ready() function called only after all its child nodes have their
_ready() functions called, so that the parent knows its children are
completely ready to be accessed. This is also known as post-order traversal.
In the above image, NameLabel would be notified first (but only after its
children, if it had any!), followed by Name, etc., and Panel would be
notified last.

The order of operations can also be overridden using the process_priority
node property. Nodes with a lower number are called first. For example, nodes
with the priorities "0, 1, 2, 3" would be called in that order from left to right.

## "Becoming active" by entering the Scene Tree

1. A scene is loaded from disk or created by scripting.
2. The root node of that scene (only one root, remember?) is added as
either a child of the "root" Viewport (from SceneTree), or to any
of its descendants.
3. Every node of the newly added scene will receive the "enter_tree"
notification ( _enter_tree() callback in GDScript) in
top-to-bottom order (pre-order traversal).
4. Every node will receive the "ready" notification ( _ready()
callback in GDScript) for convenience, once all its children have
received the "ready" notification (post-order traversal).
5. When a scene (or part of it) is removed, they receive the "exit
scene" notification ( _exit_tree() callback in GDScript) in
bottom-to-top order (the exact reverse of top-to-bottom order).

## Changing current scene

After a scene is loaded, you may want to change this scene for
another one. One way to do this is to use the
SceneTree.change_scene_to_file()
function:

```
func _my_level_was_completed():
    get_tree().change_scene_to_file("res://levels/level2.tscn")
```

```
public void _MyLevelWasCompleted()
{
    GetTree().ChangeSceneToFile("res://levels/level2.tscn");
}
```

Rather than using file paths, one can also use ready-made
PackedScene resources using the equivalent
function
SceneTree.change_scene_to_packed(PackedScene scene):

```
var next_scene = preload("res://levels/level2.tscn")
func _my_level_was_completed():
    get_tree().change_scene_to_packed(next_scene)
```

```
public void _MyLevelWasCompleted()
{
    var nextScene = (PackedScene)ResourceLoader.Load("res://levels/level2.tscn");
    GetTree().ChangeSceneToPacked(nextScene);
}
```

These are quick and useful ways to switch scenes but have the drawback
that the game will stall until the new scene is loaded and running. At
some point in the development of your game, it may be preferable to create proper loading
screens with progress bar, animated indicators or threaded (background)
loading. This must be done manually using Singletons (Autoload)
and Background loading.
# Scene Unique Nodes

## Introduction

Using get_node() to reference nodes from a script can sometimes be fragile.
If you move a button in a UI scene from one panel to another, the button's node
path changes, and if a script uses get_node() with a hard-coded node path,
the script will not be able to find the button anymore.

In situations like this, the node can be turned into a scene
unique node to avoid having to update the script every time
the node's path is changed.

## Creation and usage

There are two ways to create a scene unique node.

In the Scene tree dock, right-click on a node and select
Access as Unique Name in the context menu.

![../../_images/unique_name.png](../../_images/unique_name.png)

After selecting the option, the node will now have a percent symbol (%) next
to its name in the scene tree:

![../../_images/percent.png](../../_images/percent.png)

You can also do this while renaming the node by adding "%" to the beginning of the name.
Once you confirm, the percent symbol will appear next to its name.

You can now use the node in your script. For example, you can reference it with
a get_node() method call by typing the % symbol, followed by the node's
name:

```
get_node("%RedButton").text = "Hello"
%RedButton.text = "Hello" # Shorter syntax
```

```
GetNode("%RedButton").Text = "Hello";
```

## Same-scene limitation

A scene unique node can only be retrieved by a node inside the same scene. To
demonstrate this limitation, consider this example Player scene that
instances a Sword scene:

![../../_images/unique_name_scene_instance_example.png](../../_images/unique_name_scene_instance_example.png)

Here are the results of get_node() calls inside the Player script:

- get_node("%Eyes") returns the Eyes node.
- get_node("%Hilt") returns null.

These are the results of get_node() calls inside the Sword script:

- get_node("%Eyes") returns null.
- get_node("%Hilt") returns the Hilt node.

If a script has access to a node in another scene, it can call get_node() on
that node to get scene unique nodes from that node's scene. This also works in a
node path, which avoids multiple get_node() calls. Here are two ways to get
the Hilt node from the Player script using scene unique nodes:

- get_node("Hand/Sword").get_node("%Hilt") returns the Hilt node.
- get_node("Hand/Sword/%Hilt") also returns the Hilt node.

Scene unique names don't only work at the end of a node path. They can be used
in the middle to navigate from one node to another. For example, the Sword node
is marked as a scene unique node in the Player scene, so this is possible:

- get_node("%Sword/%Hilt") returns the Hilt node.

## Alternatives

Scene unique nodes are a useful tool to navigate a scene. However, there are
some situations where other techniques may be better.

A Group allows locating a node (or a group of many nodes)
from any other node, no matter what scene the two nodes are located in.

A Singleton (Autoload) is an always loaded node
that can be accessed directly by any node regardless of the scene. These are useful
when some data or functionality is shared globally.

Node.find_child() finds a node by name
without knowing its full path. This seems similar to a scene unique node, but
this method is able to find nodes in nested scenes, and doesn't require marking
the node in the scene editor in any way. However, this method is slow. Scene
unique nodes are cached by Godot and are fast to retrieve, but each time the
method is called, find_child() needs to check every descendant (every child,
grandchild, and so on).
# Logging

Godot comes with several ways to organize and collect log messages.

## Printing messages

See also

See Printing messages for instructions on printing
messages. The printed output is generally identical to the logged output.

When running a project from the editor, the editor will display logged text
in the Output panel.

## Project settings

There are several project settings to control logging behavior in Godot:

- Application > Run > Disable stdout: Disables logging to standard output entirely.
This also affects what custom loggers receive. This can be controlled at runtime
by setting Engine.print_to_stdout.
- Application > Run > Disable stderr: Disables logging to standard error entirely.
This also affects what custom loggers receive. This can be controlled at runtime
by setting Engine.print_error_messages.
- Debug > Settings > stdout > Verbose stdout: Enables verbose logging to standard output.
Prints from print_verbose() are only
visible if verbose mode is enabled.
- Debug > Settings > stdout > Print FPS: Prints the frames per second every second,
as well as the V-Sync status on startup (as it can effectively cap the maximum framerate).
- Debug > Settings > stdout > Print GPU Profile: Prints a report of GPU utilization
every second, using the same data source as the Visual Profiler.

Some of these project settings can also be overridden using
command line arguments such as --quiet,
--verbose, and --print-fps.

The engine's own file logging is also configurable, as described in the section below.

## Built-in file logging

By default, Godot writes log files in user://logs/godot.log on desktop
platforms. You can change this location by modifying the
debug/file_logging/log_path project setting. Logs are rotated to keep older
files available for inspection. Each session creates a new log file, with the
old file renamed to contain the date at which it was rotated. Up to 5 log files
are kept by default, which can be adjusted using the
debug/file_logging/max_log_files project setting.

File logging can also be disabled completely using the
debug/file_logging/enable_file_logging project setting.

When the project crashes, crash logs are written to the same file as the log
file. The crash log will only contain a usable backtrace if the binary that was
run contains debugging symbols, or if it can find a debug symbols file that
matches the binary. Official binaries don't provide debugging symbols, so this
requires a custom build to work. See
Debugging symbols
for guidance on compiling binaries with debugging symbols enabled.

Note

Log files for print()
statements are updated when standard output is flushed by the engine.
Standard output is flushed on every print in debug builds only. In projects that
are exported in release mode, standard output is only flushed when the project exits
or crashes to improve performance, especially if the project is often printing
text to standard output.

On the other hand, the standard error stream
(used by printerr(),
push_error(), and
push_warning()) is always
flushed on every print, even in projects exported in release mode.

For some use cases like dedicated servers, it can be preferred to have release
builds always flush stdout on print, so that logging services like journald can
collect logs while the process is running. This can be done by enabling
application/run/flush_stdout_on_print in the Project Settings.

## Script backtraces

Since Godot 4.5, when GDScript code encounters an error, it will log a backtrace that points
to the origin of the error, while also containing the call stack leading to it. This behavior
is always enabled when running in the editor, or when the project is exported in debug mode.

In projects exported in release mode, backtraces are disabled by default for performance reasons.
You can enable them by checking Debug > Settings > GDScript > Always Track Call Stacks in
the Project Settings. If you use a custom logging system that reports exceptions to a remote
service, it's recommended to enable this to make reported errors more actionable.

## Crash backtraces

Warning

Crash backtraces are only useful if they were recorded in a build that
contains debugging symbols.
Official Godot binaries do not contain debugging symbols, so you must compile a
custom editor or export template binary to get useful crash backtraces.

When the project crashes, a crash backtrace is printed to the standard error stream. This is what
it can look like in a build with debug symbols:

```
================================================================
handle_crash: Program crashed with signal 4
Engine version: Godot Engine v4.5.beta.custom_build (6c9aa4c7d3b9b91cd50714c40eeb234874df7075)
Dumping the backtrace. Please include this when reporting the bug to the project developer.
[1] /lib64/libc.so.6(+0x1a070) [0x7f6e5e277070] (??:0)
[2] godot() [0x4da3358] (/path/to/godot/core/core_bind.cpp:336 (discriminator 2))
[3] godot() [0xdf5f2f] (/path/to/godot/modules/gdscript/gdscript.h:591)
[4] godot() [0xbffd46] (/path/to/godot/modules/gdscript/gdscript.cpp:2065 (discriminator 1))
[5] godot() [0x30f2ea4] (/path/to/godot/core/variant/variant.h:870)
[6] godot() [0x550d4e1] (/path/to/godot/core/object/object.cpp:933)
[7] godot() [0x30d996a] (/path/to/godot/scene/main/node.cpp:318 (discriminator 1))
[8] godot() [0x3131a7f] (/path/to/godot/core/templates/hash_map.h:465)
[9] godot() [0x424589] (/path/to/godot/platform/linuxbsd/os_linuxbsd.cpp:970)
[10] /lib64/libc.so.6(+0x3575) [0x7f6e5e260575] (??:0)
[11] /lib64/libc.so.6(__libc_start_main+0x88) [0x7f6e5e260628] (??:0)
[12] godot() [0x464df5] (??:?)
-- END OF C++ BACKTRACE --
================================================================
GDScript backtrace (most recent call first):
    [0] _ready (res://test.gd:5)
-- END OF GDSCRIPT BACKTRACE --
================================================================
```

On the other hand, without debug symbols, it will look like this instead:

```
================================================================
handle_crash: Program crashed with signal 4
Engine version: Godot Engine v4.5.beta.custom_build (6c9aa4c7d3b9b91cd50714c40eeb234874df7075)
Dumping the backtrace. Please include this when reporting the bug to the project developer.
[1] /lib64/libc.so.6(+0x1a070) [0x7fdfaf666070] (??:0)
[2] godot() [0x4da3358] (??:0)
[3] godot() [0xdf5f2f] (??:0)
[4] godot() [0xbffd46] (??:0)
[5] godot() [0x30f2ea4] (??:0)
[6] godot() [0x550d4e1] (??:0)
[7] godot() [0x30d996a] (??:0)
[8] godot() [0x3131a7f] (??:0)
[9] godot() [0x424589] (??:0)
[10] /lib64/libc.so.6(+0x3575) [0x7fdfaf64f575] (??:0)
[11] /lib64/libc.so.6(__libc_start_main+0x88) [0x7fdfaf64f628] (??:0)
[12] godot() [0x464df5] (??:0)
-- END OF C++ BACKTRACE --
================================================================
GDScript backtrace (most recent call first):
    [0] _ready (res://test.gd:5)
-- END OF GDSCRIPT BACKTRACE --
================================================================
```

This backtrace is also logged to the file for the current session, but it is not
visible in the editor Output panel. Since the engine's scripting system is not running
anymore when the engine is crashing, it is not possible to access it from scripting in
the same session. However, you can still read the crash backtrace on the next session
by loading log files and searching for the crash backtrace string
(Program crashed with signal) using FileAccess. This allows you to access
the backtrace information even after a crash, as long as the user restarts the project
and file logging is enabled:

```gdscript
# This script can be made an autoload, so that it runs when the project starts.
extends Node
func _ready() -> void:
  var log_dir: String = String(ProjectSettings.get_setting("debug/file_logging/log_path")).get_base_dir()
  # Get the last log file by alphabetical order.
  # Since the timestamp is featured in the file name, it should always be the most recent
  # log file that was rotated. The non-timestamped log file is for the current session,
  # so we don't want to read that one.
  var last_log_file: String = log_dir.path_join(DirAccess.get_files_at(log_dir)[-1])
  var last_long_contents: String = FileAccess.get_file_as_string(last_log_file)
  var crash_begin_idx: int = last_long_contents.find("Program crashed with signal")
  if crash_begin_idx != -1:
      print("The previous session has crashed with the following backtrace:\n")
      print(last_long_contents.substr(crash_begin_idx))
```

You can customize the message that appears at the top of the backtrace using the
Debug > Settings > Crash Handler > Message project setting. This can be used
to point to a URL or email address that users can report issues to.

## Creating custom loggers

Since Godot 4.5, it is possible to create custom loggers. This custom logging can
be used for many purposes:

- Show an in-game console with the same messages as printed by the engine,
without requiring other scripts to be modified.
- Report printed errors from the player's machine to a remote server.
This can make it easier for developers to fix bugs when the game is already released,
or during playtesting.
- Integrate a dedicated server export with monitoring platforms.

A custom logger can be registered by creating a class that inherits from Logger,
then passing an instance of this class to OS.add_logger,
in a script's _init() method. A good place to do this
is an autoload.

The class must define two methods: _log_message()
and _log_error().

Here is a minimal working example of a custom logger, with the script added as an autoload:

```gdscript
extends Node
class CustomLogger extends Logger:
    # Note that this method is not called for messages that use
    # `push_error()` and `push_warning()`, even though these are printed to stderr.
    func _log_message(message: String, error: bool) -> void:
        # Do something with `message`.
        # `error` is `true` for messages printed to the standard error stream (stderr) with `print_error()`.
        # Note that this method will be called from threads other than the main thread, possibly at the same
        # time, so you will need to have some kind of thread-safety as part of it, like a Mutex.
        pass
    func _log_error(
            function: String,
            file: String,
            line: int,
            code: String,
            rationale: String,
            editor_notify: bool,
            error_type: int,
            script_backtraces: Array[ScriptBacktrace]
    ) -> void:
        # Do something with the error. The error text is in `rationale`.
        # See the Logger class reference for details on other parameters.
        # Note that this method will be called from threads other than the main thread, possibly at the same
        # time, so you will need to have some kind of thread-safety as part of it, like a Mutex.
        pass
# Use `_init()` to initialize the logger as early as possible, which ensures that messages
# printed early are taken into account. However, even when using `_init()`, the engine's own
# initialization messages are not accessible.
func _init() -> void:
    OS.add_logger(CustomLogger.new())
```

Note that to avoid infinite recursion, you cannot effectively use
print() and its related methods in
_log_message(). You also can't effectively use
push_error()
or push_warning() in
_log_error(). Attempting to do so will print a message to the same stream
as the original message. This message is not available in the custom logger,
which is what prevents infinite recursion from occurring:

```
While attempting to print a message, another message was printed:
...
While attempting to print an error, another error was printed:
...
```

See also

You can find an example of an in-game console built with a custom logger in the
Custom Logging demo project [https://github.com/godotengine/godot-demo-projects/tree/master/misc/custom_logging].
