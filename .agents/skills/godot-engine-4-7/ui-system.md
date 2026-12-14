# Size and anchors

If a game was always going to be run on the same device and at the same
resolution, positioning controls would be a simple matter of setting the
position and size of each one of them. Unfortunately, that is rarely the
case.

While some configurations may be more common than others, devices like
phones, tablets and portable gaming consoles can vary greatly. Therefore,
we often have to account for different aspect ratios, resolutions and user
scaling.

There are several ways to account for this, but for now, let's just imagine
that the screen resolution has changed and the controls need to be
re-positioned. Some will need to follow the bottom of the screen, others
the top of the screen, or maybe the right or left margins.

![../../_images/anchors.png](../../_images/anchors.png)

This is done by editing the anchor offsets of controls, which behave similar
to a margin. To access these settings, you will first need to select the Custom
anchor preset.

Each control has four anchor offsets: left, right, bottom, and top, which correspond
to the respective edges of the control. By default, all of
them represent a distance in pixels relative to the top-left corner of
the parent control or (in case there is no parent control) the viewport.

![../../_images/offset.png](../../_images/offset.png)

So to make the control wider you can make the right offset larger and/or
make the left offset smaller. This lets you set the exact placement
and shape of the control.

The anchor properties adjust where the offsets are relative to.
Each offset has an individual anchor that can be adjusted from the
beginning to the end of the parent. So the vertical (top, bottom) anchors
adjust from 0.0 (top of parent) to 1.0 (bottom of parent) with 0.5 being
the center, and the control offsets will be placed relative to that
point. The horizontal (left, right) anchors similarly adjust from left to
right of the parent.

Note that when you wish the edge of a control to be above or left of the
anchor point, you must change the offset value to be negative.

For example: when horizontal anchors are changed to 1.0, the offset values
become relative to the top-right corner of the parent control or viewport.

![../../_images/offset_end.png](../../_images/offset_end.png)

Adjusting the two horizontal or the two vertical anchors to different
values will make the control change size when the parent control does.
Here, the control is set to anchor its bottom-right corner to the
parent's bottom-right, while the top-left control offsets are still
anchored to the top-left of the parent, so when re-sizing the parent,
the control will always cover it, leaving a 20 pixel offset:

![../../_images/offset_around.png](../../_images/offset_around.png)

## Centering a control

To center a control in its parent, set its anchors to 0.5 and each offset
to half of its relevant dimension. For example, the code below shows how
a TextureRect can be centered in its parent:

```
var rect = TextureRect.new()
rect.texture = load("res://icon.svg")
rect.anchor_left = 0.5
rect.anchor_right = 0.5
rect.anchor_top = 0.5
rect.anchor_bottom = 0.5
var texture_size = rect.texture.get_size()
rect.offset_left = -texture_size.x / 2
rect.offset_right = texture_size.x / 2
rect.offset_top = -texture_size.y / 2
rect.offset_bottom = texture_size.y / 2
add_child(rect)
```

```
var rect = new TextureRect();
rect.Texture = ResourceLoader.Load("res://icon.svg");
rect.AnchorLeft = 0.5f;
rect.AnchorRight = 0.5f;
rect.AnchorTop = 0.5f;
rect.AnchorBottom = 0.5f;
var textureSize = rect.Texture.GetSize();
rect.OffsetLeft = -textureSize.X / 2;
rect.OffsetRight = textureSize.X / 2;
rect.OffsetTop = -textureSize.Y / 2;
rect.OffsetBottom = textureSize.Y / 2;
AddChild(rect);
```

Setting each anchor to 0.5 moves the reference point for the offsets to
the center of its parent. From there, we set negative offsets so that
the control gets its natural size.

## Anchor Presets

Instead of manually adjusting the offset and anchor values, you can use the
toolbar's Anchor menu, above the viewport. Besides centering, it gives you many
options to align and resize control nodes.

![../../_images/anchor_presets.png](../../_images/anchor_presets.png)
# Using Containers

Anchors are an efficient way to handle
different aspect ratios for basic multiple resolution handling in GUIs.

For more complex user interfaces, they can become difficult to use.

This is often the case of games, such as RPGs, online chats, tycoons or simulations. Another
common case where more advanced layout features may be required is in-game tools (or simply just tools).

All these situations require a more capable OS-like user interface, with advanced layout and formatting.
For that, Containers are more useful.

## Container layout

Containers provide a huge amount of layout power (as an example, the Godot editor user interface is entirely done using them):

When a Container-derived node is used, all children Control nodes give up their
own positioning ability. This means the Container will control their positioning and any attempt to manually alter these
nodes will be either ignored or invalidated the next time their parent is resized.

Likewise, when a Container derived node is resized, all its children will be re-positioned according to it,
with a behavior based on the type of container used:

Example of HBoxContainer resizing children buttons.

The real strength of containers is that they can be nested (as nodes), allowing the creation of very complex layouts that resize effortlessly.

## Sizing options

When adding a node to a container, the way the container treats each child depends mainly on their container sizing options. These options
can be found by inspecting the layout of any Control that is a child of a Container.

Sizing options are independent for vertical and horizontal sizing and not all containers make use of them (but most do):

- Fill: Ensures the control fills the designated area within the container. No matter if
a control expands or not (see below), it will only fill the designated area when this is toggled on (it is by default).
- Expand: Attempts to use as much space as possible in the parent container (in each axis).
Controls that don't expand will be pushed away by those that do. Between expanding controls, the
amount of space they take from each other is determined by the Stretch Ratio (see below).
This option is only available when the parent Container is of the right type, for example the HBoxContainer has this option
for horizontal sizing.
- Shrink Begin When expanding, try to remain at the left or top of the expanded
area.
- Shrink Center When expanding, try to remain at the center of the expanded
area.
- Shrink End When expanding, try to remain at the right or bottom of the expanded
area.
- Stretch Ratio: The ratio of how much expanded controls take up the available space in relation to each
other. A control with "2", will take up twice as much available space as one with "1".

Experimenting with these flags and different containers is recommended to get a better grasp on how they work.

## Container types

Godot provides several container types out of the box as they serve different purposes:

### Box Containers

Arranges child controls vertically or horizontally (via HBoxContainer and
VBoxContainer). In the opposite of the designated direction
(as in, vertical for a horizontal container), it just expands the children.

These containers make use of the Stretch Ratio property for children with the Expand flag set.

### Grid Container

Arranges child controls in a grid layout (via GridContainer, amount
of columns must be specified). Uses both the vertical and horizontal expand flags.

### Margin Container

Child controls are expanded towards the bounds of this control (via
MarginContainer). Padding will be added on the margins
depending on the theme configuration.

Again, keep in mind that the margins are a Theme value, so they need to be edited from the
constants overrides section of each control:

### Tab Container

Allows you to place several child controls stacked on top of each other (via
TabContainer), with only the current one visible.

Changing the current one is done via tabs located at the top of the container, via clicking:

The titles are generated from the node names by default (although they can be overridden via TabContainer API).

Settings such as tab placement and StyleBox can be modified in the TabContainer theme overrides.

### Split Container

Arranges child controls vertically or horizontally and creates grabbers between them
(via HSplitContainer and VSplitContainer).
Respects both horizontal and vertical expand flags, as well as Stretch Ratio.

The grabbers can be dragged around to change the size relation between the children:

### PanelContainer

A container that draws a StyleBox, then expands children to cover its whole area
(via PanelContainer, respecting the StyleBox margins).
It respects both the horizontal and vertical sizing options.

This container is useful as a top-level control, or just to add custom backgrounds to sections of a layout.

### FoldableContainer

A container that can be expanded/collapsed
(via FoldableContainer).
Child controls are hidden when it is collapsed.

### ScrollContainer

Accepts a single child node. If the child node is bigger than the container, scrollbars will be added
to allow panning the node around (via ScrollContainer). Both
vertical and horizontal size options are respected, and the behavior can be turned on or off
per axis in the properties.

Mouse wheel and touch drag (when touch is available) are also valid ways to pan the child control around.

As in the example above, one of the most common ways to use this container is together with a VBoxContainer as child.

### AspectRatioContainer

A container type that arranges its child controls in a way that preserves their proportions
automatically when the container is resized.
(via AspectRatioContainer).
It has multiple stretch modes, providing options for adjusting the child controls' sizes concerning the container:
"fill," "width control height," "height control width," and "cover."

It is useful when you have a container that needs to be dynamic and responsive to different screen sizes,
and you want the child elements to scale proportionally without losing their intended shapes.

### FlowContainer

FlowContainer is a container that arranges its child controls either horizontally or vertically
(via HFlowContainer and via VFlowContainer).
When the available space runs out, it wraps the children to the next line or column, similar to how text wraps in a book.

It is useful for creating flexible layouts where the child controls adjust automatically to the available space without overlapping.

### CenterContainer

CenterContainer is a container that automatically keeps all of its child controls centered within it at their minimum size.
It ensures that the child controls are always aligned to the center, making it easier to create centered layouts without manual positioning
(via CenterContainer).

### SubViewportContainer

This is a special control that will only accept a single Viewport node as child, and it will display
it as if it was an image (via SubViewportContainer).

## Creating custom Containers

It is possible to create a custom container using a script.
Here is an example of a container that fits children to its size:

```
extends Container
func _notification(what):
    if what == NOTIFICATION_SORT_CHILDREN:
        # Must re-sort the children
        for c in get_children():
            # Fit to own size
            fit_child_in_rect(c, Rect2(Vector2(), size))
func set_some_setting():
    # Some setting changed, ask for children re-sort.
    queue_sort()
```

```
using Godot;
public partial class CustomContainer : Container
{
    public override void _Notification(int what)
    {
        if (what == NotificationSortChildren)
        {
            // Must re-sort the children
            foreach (Control c in GetChildren())
            {
                // Fit to own size
                FitChildInRect(c, new Rect2(new Vector2(), Size));
            }
        }
    }
    public void SetSomeSetting()
    {
        // Some setting changed, ask for children re-sort.
        QueueSort();
    }
}
```
# Custom GUI controls

## So many controls...

Yet there are never enough. Creating your own custom controls that act
just the way you want them to is an obsession of almost every GUI
programmer. Godot provides plenty of them, but they may not work exactly
the way you want. Before contacting the developers with a pull-request
to support diagonal scrollbars, at least it will be good to know how to
create these controls easily from script.

## Drawing

For drawing, it is recommended to check the Custom drawing in 2D tutorial.
The same applies. Some functions are worth mentioning due to their
usefulness when drawing, so they will be detailed next:

### Checking control size

Unlike 2D nodes, "size" is important with controls, as it helps to
organize them in proper layouts. For this, the
Control.size
property is provided. Checking it during _draw() is vital to ensure
everything is kept in-bounds.

### Checking focus

Some controls (such as buttons or text editors) might provide input
focus for keyboard or joypad input. Examples of this are entering text
or pressing a button. This is controlled with the
Control.focus_mode
property. When drawing, and if the control supports input focus, it is
always desired to show some sort of indicator (highlight, box, etc.) to
indicate that this is the currently focused control. To check for this
status, the Control.has_focus() method
exists. Example

```
func _draw():
    if has_focus():
         draw_selected()
    else:
         draw_normal()
```

```
public override void _Draw()
{
    if (HasFocus())
    {
        DrawSelected()
    }
    else
    {
        DrawNormal();
    }
}
```

## Sizing

As mentioned before, size is important to controls. This allows
them to lay out properly, when set into grids, containers, or anchored.
Controls, most of the time, provide a minimum size to help properly
lay them out. For example, if controls are placed vertically on top of
each other using a VBoxContainer,
the minimum size will make sure your custom control is not squished by
the other controls in the container.

To provide this callback, just override
Control._get_minimum_size(),
for example:

```
func _get_minimum_size():
    return Vector2(30, 30)
```

```
public override Vector2 _GetMinimumSize()
{
    return new Vector2(20, 20);
}
```

Alternatively, set it using a function:

```
func _ready():
    set_custom_minimum_size(Vector2(30, 30))
```

```
public override void _Ready()
{
    CustomMinimumSize = new Vector2(20, 20);
}
```

## Input

Controls provide a few helpers to make managing input events much easier
than regular nodes.

### Input events

There are a few tutorials about input before this one, but it's worth
mentioning that controls have a special input method that only works
when:

- The mouse pointer is over the control.
- The button was pressed over this control (control always
captures input until button is released)
- Control provides keyboard/joypad focus via
Control.focus_mode.

This function is
Control._gui_input().
To use it, override it in your control. No processing needs to be set.

```
extends Control
func _gui_input(event):
   if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT and event.pressed:
       print("Left mouse button was pressed!")
```

```
public override void _GuiInput(InputEvent @event)
{
    if (@event is InputEventMouseButton mbe && mbe.ButtonIndex == MouseButton.Left && mbe.Pressed)
    {
        GD.Print("Left mouse button was pressed!");
    }
}
```

For more information about events themselves, check the Using InputEvent
tutorial.

### Notifications

Controls also have many useful notifications for which no dedicated callback
exists, but which can be checked with the _notification callback:

```
func _notification(what):
    match what:
        NOTIFICATION_MOUSE_ENTER:
            pass # Mouse entered the area of this control.
        NOTIFICATION_MOUSE_EXIT:
            pass # Mouse exited the area of this control.
        NOTIFICATION_FOCUS_ENTER:
            pass # Control gained focus.
        NOTIFICATION_FOCUS_EXIT:
            pass # Control lost focus.
        NOTIFICATION_THEME_CHANGED:
            pass # Theme used to draw the control changed;
            # update and redraw is recommended if using a theme.
        NOTIFICATION_VISIBILITY_CHANGED:
            pass # Control became visible/invisible;
            # check new status with is_visible().
        NOTIFICATION_RESIZED:
            pass # Control changed size; check new size
            # with get_size().
        NOTIFICATION_MODAL_CLOSE:
            pass # For modal pop-ups, notification
            # that the pop-up was closed.
```

```
public override void _Notification(int what)
{
    switch (what)
    {
        case NotificationMouseEnter:
            // Mouse entered the area of this control.
            break;
        case NotificationMouseExit:
            // Mouse exited the area of this control.
            break;
        case NotificationFocusEnter:
            // Control gained focus.
            break;
        case NotificationFocusExit:
            // Control lost focus.
            break;
        case NotificationThemeChanged:
            // Theme used to draw the control changed;
            // update and redraw is recommended if using a theme.
            break;
        case NotificationVisibilityChanged:
            // Control became visible/invisible;
            // check new status with is_visible().
            break;
        case NotificationResized:
            // Control changed size; check new size with get_size().
            break;
        case NotificationModalClose:
            // For modal pop-ups, notification that the pop-up was closed.
            break;
    }
}
```
# Keyboard/Controller Navigation and Focus

It is a common requirement for a user interface to have full keyboard
and controller support for navigation and interaction. There are two main
reasons why this is beneficial for projects: improved accessibility (not everyone
can use mouse or touch controls for interactions), and getting your project
ready for consoles (or just for people who prefer to game with a controller on PC).

Navigating between UI elements with keyboard or controller is done by
changing which node is actively selected. This is also called changing UI focus.
Every Control node in Godot is capable of having focus.
By default, some control nodes have the ability to automatically grab focus
reacting to built-in UI actions such as ui_up, ui_down, ui_focus_next, etc.
These actions can be seen in the project settings in the input map and can be modified.

Warning

Because these actions are used for focus they should not be used for any
gameplay code.

## Node settings

In addition to the built-in logic, you can define what is known as focus neighbors
for each individual control node. This allows to finely tune the path the UI focus
takes across the user interface of your project. The settings for individual
nodes can be found in the Inspector dock, under the "Focus" category of the
"Control" section.

![../../_images/focus_settings.png](../../_images/focus_settings.png)

Neighbor options are used to define nodes for 4-directional navigation, such
as using arrow keys or a D-pad on a controller. For example, the bottom neighbor
will be used when navigating down with the down arrow or by pushing down on
the D-pad. The "Next" and "Previous" options are used with the focus shift button,
such as Tab on desktop operating systems.

Note

A node can lose focus if it becomes hidden.

The mode setting defines how a node can be focused. All means a node can
be focused by clicking on it with the mouse, or selecting it with a keyboard
or controller. Click means it can only be focused on by clicking on it.
Finally, None means it can't be focused at all. Different control nodes have
different default settings for this based on how they are typically used, for
example, Label nodes are set to "None" by default,
while buttons are set to "All".

Make sure to properly configure your scenes for focus and navigation. If a node has
no focus neighbor configured, the engine will try to guess the next control automatically.
This may result in unintended behavior, especially in a complex user interface that doesn't
have well-defined vertical or horizontal navigation flow.

## Necessary code

For keyboard and controller navigation to work correctly, any node must be focused by
using code when the scene starts. Without doing this, pressing buttons or keys won't
do anything.

You can use the Control.grab_focus() method
to focus a control. Here is a basic example of setting initial focus with code:

```
func _ready():
    $StartButton.grab_focus.call_deferred()
```

```
public override void _Ready()
{
    GetNode("StartButton").GrabFocus.CallDeferred();
}
```

Now when the scene starts, the "Start Button" node will be focused, and the keyboard
or a controller can be used to navigate between it and other UI elements.
# Control node gallery

Here is a list of common Control nodes with their name next to them:

![../../_images/control_gallery.png](../../_images/control_gallery.png)

The Control Gallery demo pictured above can be found
on GitHub [https://github.com/godotengine/godot-demo-projects/tree/master/gui/control_gallery].
# Introduction to GUI skinning

It is essential for a game to provide clear, informative, and yet visually
pleasing user interface to its players. While Control
nodes come with a decently functional look out of the box, there is always
room for uniqueness and case-specific tuning. For this purpose Godot engine
includes a system for GUI skinning (or theming), which allows you to customize
the look of every control in your user interface, including your custom controls.

Here is an example of this system in action — a game with the GUI that is
radically different from the default UI theme of the engine:

![../../_images/tank-kings-by-winterpixel-games.png](../../_images/tank-kings-by-winterpixel-games.png)

A "Gear Up!" screen in Tank Kings, courtesy of Winterpixel Games

Beyond achieving a unique look for your game, this system also enables developers
to provide customization options to the end users, including accessibility settings.
UI themes are applied in a cascading manner (i.e. they propagate from parent
controls to their children), which means that font settings or adjustments for
colorblind users can be applied in a single place and affect the entire UI tree.
Of course this system can also be used for gameplay purposes: your hero-based game
can change its style for the selected player character, or you can give different
flavors to the sides in your team-based project.

## Basics of themes

The skinning system is driven by the Theme resource. Every
Godot project has an inherent default theme that contains the settings used by
the built-in control nodes. This is what gives the controls their distinct look
out of the box. A theme only describes the configuration, however, and it is still
the job of each individual control to use that configuration in the way it requires
to display itself. This is important to remember when implementing
your own custom controls.

Note

Even the Godot editor itself relies on the default theme. But it doesn't look the
same as a Godot project, because it applies its own heavily customized theme on top
of the default one. In principle, this works exactly like it would in your game
as explained below.

### Theme items

The configuration that is stored in a theme consists of theme items. Each item has
a unique name and must be one of the following data types:

- Color
A color value, which is often used for fonts
and backgrounds. Colors can also be used for modulation of controls
and icons.
- Constant
An integer value, which can be used either for numeric properties of
controls (such as the item separation in a BoxContainer),
or for boolean flags (such as the drawing of relationship lines in a Tree).
- Font
A font resource, which is used by controls that
display text. Fonts contain most text rendering settings, except for
its size and color. On top of that, alignment and text direction are
controlled by individual controls.
- Font size
An integer value, which is used alongside a font to determine the
size at which the text should be displayed.
- Icon
A texture resource, which is normally used
to display an icon (on a Button, for example).
- StyleBox
A StyleBox resource, a collection of configuration
options which define the way a UI panel should be displayed. This is
not limited to the Panel control, as styleboxes
are used by many controls for their backgrounds and overlays.
Different controls will apply StyleBoxes in a different manner. Most notably,
focus styleboxes are drawn as an overlay to other styleboxes (such as
normal or pressed) to allow the base stylebox to remain visible.
This means the focus stylebox should be designed as an outline or translucent
box, so that its background can remain visible.

### Theme types

To help with the organization of its items each theme is separated into types,
and each item must belong to a single type. In other words, each theme item
is defined by its name, its data type and its theme type. This combination
must be unique within the theme. For example, there cannot be two color items named
font_color in a type called Label, but there can be another font_color
item in a type LineEdit.

The default Godot theme comes with multiple theme types already defined,
one for every built-in control node that uses UI skinning. The example above
contains actual theme items present in the default theme. You can refer to the
Theme Properties section in the class reference for each control to see
which items are available to it and its child classes.

Note

Child classes can use theme items defined for their parent class (Button
and its derivatives being a good example of that). In fact, every control can
use every theme item of any theme type, if it needs to (but for the clarity and
predictability we try to avoid that in the engine).

It is important to remember that for child classes that process is automated.
Whenever a built-in control requests a theme item from the theme it can omit
the theme type, and its class name will be used instead. On top of that,
the class names of its parent classes will also be used in turn. This allows
changes to the parent class, such as Button, to affect all derived
classes without the need to customize every one of them.

You can also define your own theme types, and additionally customize both built-in
controls and your own controls. Because built-in controls have no knowledge of
your custom theme types, you must utilize scripts to access those items. All control
nodes have several methods that allow you to fetch theme items from the theme that
is applied to them. Those methods accept the theme type as one of the arguments.

```
var accent_color = get_theme_color("accent_color", "MyType")
label.add_theme_color_override("font_color", accent_color)
```

```
Color accentColor = GetThemeColor("accent_color", "MyType");
label.AddThemeColorOverride("font_color", accentColor);
```

To give more customization opportunities types can also be linked together as
type variations. This is another use-case for custom theme types. For example,
a theme can contain a type Header which can be marked as a variation of
the base Label type. An individual Label control can then be set to
use the Header variation for its type, and every time a theme item is
requested from a theme this variation will be used before any other type. This
allows to store various presets of theme items for the same class of the
control node in the single Theme resource.

Warning

Only variations available from the default theme or defined in the custom
project theme are shown in the Inspector dock as options. You can still
input manually the name of a variation that is defined outside of those
two places, but it is recommended to keep all variations to the project theme.

You can learn more about creating and using theme type variations in a
dedicated article.

## Customizing a control

Each control node can be customized directly without the use of themes. This
is called local overrides. Every theme property from the control's class
reference can be overridden directly on the control itself, using either
the Inspector dock, or scripts. This allows to make granular changes to a
particular part of the UI, while not affecting anything else in the project,
including this control's children.

![../../_images/themecheck.png](../../_images/themecheck.png)

Local overrides are less useful for the visual flair of your user interface,
especially if you aim for consistency. However, for layout nodes these are
essential. Nodes such as BoxContainer and
GridContainer use theme constants for defining
separation between their children, and MarginContainer
stores its customizable margins in its theme items.

Whenever a control has a local theme item override, this is the value that
it uses. Values provided by the theme are ignored.

## Customizing a project

Out of the box each project adopts the default project theme provided by Godot. The
default theme itself is constant and cannot be changed, but its items can be overridden
with a custom theme. Custom themes can be applied in two ways: as a project setting,
and as a node property throughout the tree of control nodes.

There are two project settings that can be adjusted to affect your entire project:
GUI > Theme > Custom allows you to
set a custom project-wide theme, and GUI > Theme > Custom Font
does the same to the default fallback font. When a theme item is requested by a control
node the custom project theme, if present, is checked first. Only if it doesn't have
the item the default theme is checked.

This allows you to configure the default look of every Godot control with a single
theme resource, but you can go more granular than that. Every control node also has
a theme property, which allows you to set a
custom theme for the branch of nodes starting with that control. This means that the
control and all of its children, and their children in turn, would first check that
custom theme resource before falling back on the project and the default themes.

Note

Instead of changing the project setting you can set the custom theme resource to the
root-most control node of your entire UI branch to almost the same effect. While in the
running project it will behave as expected, individual scenes will still display
using the default theme when previewing or running them directly. To fix that you
can set the same theme resource to the root control of each individual scene.

For example, you can have a certain style for buttons in your project theme, but want
a different look for buttons inside of a popup dialog. You can set a custom theme
resource to the root control of your popup and define a different style for buttons
within that resource. As long as the chain of control nodes between the root of
the popup and the buttons is uninterrupted, those buttons will use the styles defined
in the theme resource that is closest to them. All other controls will still be styled
using the project-wide theme and the default theme styles.

To sum it up, for an arbitrary control its theme item lookup would look something
like this:

1. Check for local overrides of the same data type and name.
2. Using control's type variation, class name and parent class names:

Check every control starting from itself and see if it has a theme property set;
If it does, check that theme for the matching item of the same name, data and theme type;
If there is no custom theme or it doesn't have the item, move to the parent control;
Repeat steps a-c. until the root of the tree is reached, or a non-control node is reached.
  1. Check every control starting from itself and see if it has a theme property set;
  2. If it does, check that theme for the matching item of the same name, data and theme type;
  3. If there is no custom theme or it doesn't have the item, move to the parent control;
  4. Repeat steps a-c. until the root of the tree is reached, or a non-control node is reached.

3. Using control's type variation, class name and parent class names check the project-wide theme, if it's present.
4. Using control's type variation, class name and parent class names check the default theme.

Even if the item doesn't exist in any theme, a corresponding default value for that
data type will be returned.

## Beyond controls

Naturally, themes are an ideal type of resource for storing configuration for
something visual. While the support for theming is built into control nodes,
other nodes can use them as well, just like any other resource.

An example of using themes for something beyond controls can be a modulation
of sprites for the same units on different teams in a strategy game. A theme
resource can define a collection of colors, and sprites (with a help from scripts)
can use those colors to draw the texture. The main benefit being that you
could make different themes using the same theme items for red, blue, and
green teams, and swap them with a single resource change.
# Using the theme editor

This article explains how to create and manage UI themes using the Godot
editor and its theme editor tool. We recommend getting familiar with the
basics behind GUI skinning/theming by reading Introduction to GUI skinning before starting.

The theme editor is a bottom panel tool that activates automatically, when
a Theme resource is selected for editing. It contains
the necessary UI for adding, removing, and adjusting theme types and theme
items. It features a preview section for testing your changes live, as well
as a window dialog for doing bulk operations of the theme items.

## Creating a theme

Like any other resources, themes can be created directly in the file system dock
by right-clicking and selecting New Resource..., then selecting Theme
and clicking Create. This is especially useful for creating project-wide
themes.

Themes also can be created from any control node. Select a control node in the scene
hierarchy, then in the inspector go to the theme property. From there you can
select New Theme.

![../../_images/new_theme.png](../../_images/new_theme.png)

This will create an empty theme and open up the theme editor. Keep in mind that
resources created this way are bundled with the scene by default. Use the context
menu to save the new theme to a file instead.

While the theme editor provides the tools to manage theme types and items, themes also
include the default, fallback font that you can edit only using the Inspector dock.
Same applies to the contents of complex resource types, such as StyleBoxes
and icons — they open for editing in the Inspector.

![../../_images/default_font.png](../../_images/default_font.png)

## Theme editor overview

![../../_images/theme_editor.png](../../_images/theme_editor.png)

The theme editor has two main parts. The main theme editor, located at the bottom of
the Godot editor, aims to provide users with tools to quickly create, edit, and delete
theme items and types. It gives visual tools for picking and changing controls, abstracting
the underlying theme concepts. The Manage Theme Items dialog, on the other hand,
tries to address the needs of those who want to change themes manually. It's also
useful for creating a new editor theme.

### Theme previews

The left-hand side of the main editor has a set of preview tabs. The Default Preview
tab is visible out of the box and contains most of the frequently used controls in various
states. Previews are interactive, so intermediate states (e.g. hover) can be previewed as well.

![../../_images/default_preview.png](../../_images/default_preview.png)

Additional tabs can be created from arbitrary scenes in your project. The scene
must have a control node as its root to function as a preview. To add a new tab
click the Add Preview button and select the saved scene from your file system.

![../../_images/scene_preview.png](../../_images/scene_preview.png)

If you make changes to the scene, they will not be reflected in the preview
automatically. To update the preview click the reload button on the toolbar.

Previews can also be used to quickly select the theme type to edit. Select the
picker tool from the toolbar and hover over the preview area to highlight control
nodes. Highlighted control nodes display their class name, or type variation if available.
Clicking on the highlighted control opens it for editing on the right-hand side.

![../../_images/theme_preview_picker.png](../../_images/theme_preview_picker.png)

### Theme types and items

The right-hand side of the theme editor provides a list of theme types available
in the edited theme resource, and the contents of the selected type. The list of
type's items is divided into several tabs, corresponding to each data type available
in the theme (colors, constants, styles, etc.). If the Show Default option is
enabled, then for each built-in type its default theme values are displayed, greyed
out. If the option is disabled, only the items available in the edited theme itself
are displayed.

![../../_images/theme_type_editor.png](../../_images/theme_type_editor.png)

Individual items from the default theme can be added to the current theme by
clicking on the Override button next to the item. You can also override all
the default items of the selected theme type by clicking on the Override All
button. Overridden properties can then be removed with the Remove Item button.
Properties can also be renamed using the Rename Item button, and completely
custom properties can be added to the list using the text field below it.

Overridden theme items can be edited directly in the right-hand panel, unless they
are resources. Resources have rudimentary controls available for them, but must be
edited in the Inspector dock instead.

![../../_images/theme_item_inspector.png](../../_images/theme_item_inspector.png)

Styleboxes have a unique feature available, where you can pin an individual
stylebox from the list. Pinned stylebox acts like the leader of the pack, and
all styleboxes of the same type are updated alongside it when you change its
properties. This allows you to edit properties of several styleboxes at the
same time.

![../../_images/theme_pin_the_stylebox.png](../../_images/theme_pin_the_stylebox.png)

While theme types can be picked from a preview, they can also be added manually.
Clicking the plus button next to the type list opens the Add item Type menu.
In that menu you can either select a type from the list, or you can enter an
arbitrary name to create a custom type. Text field also filters the list of control
nodes.

![../../_images/add_item_type.png](../../_images/add_item_type.png)

## Manage and import items

Clicking the Manage Items button brings up the Manage Theme Items dialog.

![../../_images/manage_items_button.png](../../_images/manage_items_button.png)

In the Edit Items tab you can view and add theme types, as well as view and edit
the theme items of the selected type.

![../../_images/manage_items.png](../../_images/manage_items.png)

You can create, rename and remove individual theme items here by clicking the
corresponding Add X Item and specifying their name. You can also mass delete
theme items either by their data type (using the brush icon in the list) or by
their quality. Remove Class Items will remove all built-in theme items you
have customized for a control node type. Remove Custom Items will remove all
the custom theme items for the selected type. Finally, Remove All Items will
remove everything from the type.

From the Import Items tab you can import theme items from other themes. You can
import items from the default Godot theme, the Godot editor theme, or another custom
theme. You can import individual or multiple items, and you can decide whether to
copy or omit their data as well. There are several ways you can select and deselect the
items, including by hand, by hierarchy, by data type, and everything. Opting to
include the data will copy all theme items as they are to your theme. Omitting the data
will create the items of the corresponding data type and name, but will leave them empty,
creating a template of a theme in a way.

![../../_images/import_items.png](../../_images/import_items.png)
# Theme type variations

When designing a user interface there may be times when a Control node
needs to have a different look than what is normally defined by a Theme.
Every control node has theme property overrides, which allow you to redefine the styling for
each individual UI element.

![../../_images/themecheck.png](../../_images/themecheck.png)

This approach quickly becomes hard to manage, if you need to share the same custom look
between several controls. Imagine that you use gray, blue, and red variants of Button
throughout your project. Setting it up every time you add a new button element to your interface
is a tedious task.

To help with the organization and to better utilize the power of themes
you can use theme type variations. These work like normal theme types, but instead
of being self-sufficient and standalone they extend another, base type.

Following the previous example, your theme can have some styles, colors, and fonts
defined for the Button type, customizing the looks of every button element in your UI.
To then have a gray, red, or blue button you would create a new type, e.g. GrayButton, and
mark it as a variation of the base Button type.

Type variations can replace some aspects of the base type, but keep others.
They can also define properties that the base style hasn't defined. For example,
your GrayButton can override the normal style from the base Button
and add font_color that Button has never defined. The control will use
a combination of both types giving priority to the type variation.

Note

The way controls resolve what theme items they use from each type and each
theme is better described in the Customizing a project
section of the "Introduction to GUI skinning" article.

## Creating a type variation

To create a type variation open the theme editor, then click the plus icon
next to the Type dropdown on the right side of the editor. Type in what
you want to name your theme type variation in the text box, then click Add Type.

Below the Type dropdown are the property tabs. Switch to the tab with a wrench
and screwdriver icon.

![../../_images/base_type.png](../../_images/base_type.png)

Click on the plus icon next to the Base Type field. You can select the base type
there, which would typically be the name of a control node class (e.g., Button, Label, etc).
Type variations can also chain and extend other type variations. This works in the
same way control nodes inherit styling of their base class. For example, CheckButton
inherits styles from Button because corresponding node types extend each other.

After you select the base type, you should now be able to see its properties on the other
tabs in the theme editor. You can edit them as usual.

## Using a type variation

Now that a type variation has been created you can apply it to your nodes.
In the inspector dock, under the Theme property of a control node,
you can find the Theme Type Variation property. It is empty by default,
which means that only the base type has an effect on this node.

You can either select a type variation from a dropdown list, or input its name
manually. Variations appear on the list only if the type variation belongs to
the project-wide theme, which you can configure in the project settings. For
any other case you have to input the name of the variation manually. Click on
the pencil icon to the right. Then type in the name of the type variation and click the
check mark icon or press enter. If a type variation with that name exists it
will now be used by the node.
# Using Fonts

Godot allows you to set specific fonts for different UI nodes.

There are three different places where you can setup font usage.
The first is the theme editor. Choose the node you want to set the
font for and select the font tab. The second is in the inspector
for control nodes under Theme Overrides > Fonts. Lastly, in
the inspector settings for themes under Default Font.

If no font override is specified anywhere,
Open Sans [https://fonts.google.com/specimen/Open+Sans] SemiBold
is used as the default project font.

Note

Since Godot 4.0, font sizes are no longer defined in the font itself but are
instead defined in the node that uses the font. This is done in the
Theme Overrides > Font Sizes section of the inspector.

This allows changing the font size without having to duplicate the font
resource for every different font size.

There are 2 kinds of font files: dynamic (TTF/OTF/WOFF/WOFF2 formats) and
bitmap (BMFont .fnt format or monospaced image). Dynamic fonts are the
most commonly used option, as they can be resized and still look crisp at higher
sizes. Thanks to their vector-based nature, they can also contain a lot more
glyphs while keeping a reasonable file size compared to bitmap fonts. Dynamic
fonts also support some advanced features that bitmap fonts cannot support, such
as ligatures (several characters transforming into a single different design).

Tip

You can find freely licensed font files on websites such as Google Fonts [https://fonts.google.com/] and Font Library [https://fontlibrary.org/].

Fonts are covered by copyright. Double-check the license of a font before
using it, as not all fonts allow commercial use without purchasing a license.

See also

You can see how fonts work in action using the
BiDI and Font Features demo project [https://github.com/godotengine/godot-demo-projects/tree/master/gui/bidi_and_font_features].

## Dynamic fonts

Godot supports the following dynamic font formats:

- TrueType Font or Collection (.ttf, .ttc)
- OpenType Font or Collection (.otf, .otc)
- Web Open Font Format 1 (.woff)
- Web Open Font Format 2 (.woff2)

While .woff and especially .woff2 tend to result in smaller file sizes,
there is no universally "better" font format. In most situations, it's
recommended to use the font format that was shipped on the font developer's
website.

## Bitmap fonts

Godot supports the BMFont (.fnt) bitmap font format. This is a format created
by the BMFont [https://www.angelcode.com/products/bmfont/] program. Many
BMFont-compatible programs also exist, like BMGlyph [https://www.bmglyph.com/] or web-based fontcutter [https://github.com/fabienbk/fontcutter].

Alternatively, you can import any image to be used as a bitmap font.
To do so, select the image in the FileSystem dock, go to the
Import dock, change its import type to Font Data (Image Font) then
click Reimport:

![Changing import type to Font Data (Image Font)](../../_images/using_fonts_bitmap_font_from_image_import_options.png)

Changing import type to Font Data (Image Font)

The font's character set layout can be in any order, but orders that match
standard Unicode are recommended as they'll require far less configuration to
import. For example, the bitmap font below contains
ASCII [https://en.wikipedia.org/wiki/ASCII] characters and follows standard ASCII ordering:

![Bitmap font example](../../_images/using_fonts_monospace_bitmap_font_example.png)

Credit: LibreQuake [https://github.com/MissLav/LibreQuake/blob/master/lq1/gfx-wad/CONCHARS.png]
(scaled and cropped to exclude extended range)

The following import options can be used to import the above font image
successfully:

![Import options to use for the above example font](../../_images/using_fonts_bitmap_font_from_image_example_configuration.png)

Import options to use for the above example font

The Character Ranges option is an array that maps each position on the image
(in tile coordinates, not pixels). The font atlas is traversed from left to
right and top to bottom. Characters can be specified with decimal numbers
(127), hexadecimal numbers (0x007f) or between single quotes
('~'). Ranges can be specified with a hyphen between characters.

For instance, 0-127 (or 0x0000-0x007f) denotes the full ASCII range.
As another example, ' '-'~' is equivalent to 32-127 and denotes the range
of printable (visible) ASCII characters.

Make sure the Character Ranges option doesn't exceed the number of
Columns × Rows defined. Otherwise, the font will fail to import.

If your font image contains margins not used for font glyphs (such as
attribution information), try adjusting Image Margin. This is a margin
applied only once around the whole image.

If your font image contains guides (in the form of lines between glyphs) or
if spacing between characters appears incorrect, try adjusting Character
Margin. This margin is applied for every imported glyph.

If you need finer control over character spacing than
what the Character Margin options provide, you have more options.

For one, Character Ranges supports 3 additional arguments after the
specified range of characters.
These additional arguments control their positioning and spacing.
They represent space advance, X axis offset, and Y axis offset in that order.
They will change the space advance and offset of each character
by the amount of pixels written. Space advance is most useful if, for example,
your lowercase letters are thinner than your uppercase letters.

![Diagram showing the advance and offset values being used in character ranges.](../../_images/using_fonts_bitmap_font_advance_offsets_diagram.png)

Do note that the offsets can cause your text to be cropped off the edge of your label boundaries.

Secondly, you can also set up Kerning Pairs for individual characters.
Specify your kerning pair by typing two sets of characters separated by a space,
then followed by another space, a number to specify how many extra/less pixels to
space those two sets of characters when placed next to each other.

![../../_images/using_fonts_bitmap_kerning_pairs_example.png](../../_images/using_fonts_bitmap_kerning_pairs_example.png)

If needed, your kerning pair characters can be specified by Unicode character code
by entering \uXXXX where XXXX is the hexadecimal value of the Unicode character.

## Loading a font file

To load a font file (dynamic or bitmap), use the resource dropdown's
Quick Load or Load option next to a font property, then navigate to the
font file in question:

![../../_images/using_fonts_load_font.png](../../_images/using_fonts_load_font.png)

Loading a font file

You can also drag-and-drop a font file from the FileSystem dock to the inspector
property that accepts a Font resource.

Warning

In Godot 4.0 and later, texture filter and repeat properties are defined in
the location where the texture is used, rather than on the texture itself.
This also applies to fonts (both dynamic fonts and bitmap fonts).

Fonts that have a pixel art appearance should have bilinear filtering disabled
by changing the Rendering > Textures > Canvas Textures > Default Texture Filter
project setting to Nearest.

The font size must also be an integer multiple of the design size (which
varies on a per-font basis), and the Control node using the font must be
scaled by an integer multiple as well. Otherwise, the font may look blurry.
Font sizes in Godot are specified in pixels (px), not points (pt). Keep this
in mind when comparing font sizes across different software.

The texture filter mode can also be set on individual nodes that inherit from CanvasItem
by setting CanvasItem.texture_filter.

## Font outlines and shadows

Font outlines and shadows can be used to improve readability when the background
color isn't known in advance. For instance, this is the case for HUD elements
that are drawn over a 2D/3D scene.

Font outlines are available in most nodes that derive from Control, in addition
to Label3D.

To enable outline for a font on a given node, configure the theme overrides
Font Outline Color and Outline Size in the inspector. The result should
look like this:

![Font outline example](../../_images/using_fonts_outline_example.png)

Font outline example

Note

If using a font with MSDF rendering, its MSDF Pixel Range import option
be set to at least twice the value of the outline size for outline
rendering to look correct. Otherwise, the outline may appear to be cut off
earlier than intended.

Support for font shadows is more limited: they are only available in
Label and RichTextLabel. Additionally, font shadows
always have a hard edge (but you can reduce their opacity to make them look more
subtle). To enable font shadows on a given node, configure the Font Shadow
Color, Shadow Offset X, and Shadow Offset Y theme overrides in a Label
or RichTextLabel node accordingly:

![Configuring font shadow in a Label node](../../_images/using_fonts_shadow.png)

Configuring font shadow in a Label node

The result should look like this:

![Font shadow example](../../_images/using_fonts_shadow_example.png)

Font shadow example

Tip

You can create local overrides to font display in Label nodes by creating a
LabelSettings resource that you reuse across Label nodes. This
resource takes priority over theme properties.

## Advanced font features

### Antialiasing

You can adjust how the font should be smoothed out when rendering by adjusting
antialiasing and hinting. These are different properties, with different use
cases.

Antialiasing controls how glyph edges should be smoothed out when rasterizing
the font. The default antialiasing method (Grayscale) works well on every
display technology. However, at small sizes, grayscale antialiasing may result
in fonts looking blurry.

The antialiasing sharpness can be improved by using LCD subpixel optimization,
which exploits the subpixel patterns of most LCD displays by offsetting the font
antialiasing on a per-channel basis (red/green/blue). The downside is that this
can introduce "fringing" on edges, especially on display technologies that don't
use standard RGB subpixels (such as OLED displays).

In most games, it's recommended to stick to the default Grayscale
antialiasing. For non-game applications, LCD subpixel optimization is worth
exploring.

![Font antialiasing comparison](../../_images/using_fonts_antialiasing_comparison.png)

From top to bottom: Disabled, Grayscale, LCD Subpixel (RGB)

Note

Antialiasing cannot be changed on MSDF-rendered fonts
– these are always rendered with grayscale antialiasing.

### Hinting

Hinting controls how aggressively glyph edges should be snapped to pixels when
rasterizing the font. None results in the smoothest appearance, which can
make the font look blurry at small sizes. Light (default) is sharper by
snapping glyph edges to pixels on the Y axis only, while Full is even sharper
by snapping glyph edges to pixels on both X and Y axes. Depending on personal
preference, you may prefer using one hinting mode over the other.

![Font hinting comparison](../../_images/using_fonts_hinting_comparison.png)

From top to bottom: None, Light, Full hinting

Note

If changing the hinting mode has no visible effect after clicking
Reimport, it's usually because the font doesn't include hinting
instructions. This can be resolved by looking for a version of the font file
that includes hinting instructions, or enabling Force Autohinter in the
Import dock. This will use FreeType [https://freetype.org/]'s autohinter
to automatically add hinting instructions to the imported font.

### Subpixel positioning

Subpixel positioning can be adjusted. This is a FreeType [https://freetype.org/]
feature that allows glyphs to be rendered more closely to their intended form.
The default setting of Auto automatically enables subpixel positioning at
small sizes, but disables it at large font sizes to improve rasterization
performance.

You can force the subpixel positioning mode to Disabled, One half of a
pixel or One quarter of a pixel. One quarter of a pixel provides the
best quality, at the cost of longer rasterization times.

Changing antialiasing, hinting and subpixel positioning has the most visible
effect at smaller font sizes.

Warning

Fonts that have a pixel art appearance should have their subpixel positioning
mode set to Disabled. Otherwise, the font may appear to have uneven pixel
sizes.

This step is not required for bitmap fonts, as subpixel positioning is only
relevant for dynamic fonts (which are usually made of vector elements).

### Mipmaps

By default, fonts do not have mipmaps generated to reduce memory usage and speed
up rasterization. However, this can cause downscaled fonts to become grainy. This
can be especially noticeable with 3D text that doesn't have Fixed
Size enabled. This can also occur when displaying text with a traditional rasterized
(non-MSDF) font in a Control node that has its scale
lower than (1, 1).

After selecting a font in the FileSystem dock, you can enable the Mipmaps in
the Import dock to improve downscaled font rendering appearance.

Mipmaps can be enabled on MSDF fonts as well. This can improve font rendering
quality a little at smaller-than-default sizes, but MSDF fonts are already
resistant to graininess out of the box.

### MSDF font rendering

Multi-channel signed distance field (MSDF) font rendering allows rendering fonts
at any size, without having to re-rasterize them when their size changes.

MSDF font rendering has 2 upsides over traditional font rasterization, which
Godot uses by default:

- The font will always look crisp, even at huge sizes.
- There is less stuttering when rendering characters at large font sizes for
the first time, as there is no rasterization performed.

The downsides of MSDF font rendering are:

- Higher baseline cost for font rendering. This is usually not noticeable on
desktop platforms, but it can have an impact on low-end mobile devices.
- Fonts at small sizes will not look as clear as rasterized fonts, due to the
lack of hinting.
- Rendering new glyphs for the first time at small font sizes may be more
expensive compared to traditional rasterized fonts.
Font prerendering can be used to alleviate this.
- LCD subpixel optimization cannot be enabled for MSDF fonts.
- Fonts with self-intersecting outlines will not render correctly in MSDF mode.
If you notice rendering issues on fonts downloaded from websites such as
Google Fonts [https://fonts.google.com], try downloading the font from the
font author's official website instead.

![Comparison of font rasterization methods](../../_images/using_fonts_rasterized_vs_msdf_comparison.png)

Comparison of font rasterization methods.
From top to bottom: rasterized without oversampling, rasterized with oversampling, MSDF

To enable MSDF rendering for a given font, select it in the FileSystem dock, go
to the Import dock, enable Multichannel Signed Distance Field, then click
Reimport:

![Enabling MSDF in the font's import options](../../_images/using_fonts_msdf_import_options.png)

Enabling MSDF in the font's import options

### Using emoji

Godot has limited support for emoji fonts:

- CBDT/CBLC (embedded PNGs) and SVG emoji fonts are supported.
- COLR/CPAL emoji fonts (custom vector format) are not supported.
- EMJC bitmap image compression (used by iOS' system emoji font) is not supported.
This means that to support emoji on iOS, you must use a custom font that
uses SVG or PNG bitmap compression instead.

For Godot to be able to display emoji, the font used (or one of its
fallbacks) needs to include them.
Otherwise, emoji won't be displayed and placeholder "tofu" characters will
appear instead:

![Default appearance when trying to use emoji in a label](../../_images/using_fonts_emoji_placeholder_characters.png)

Default appearance when trying to use emoji in a label

After adding a font to display emoji such as
Noto Color Emoji [https://fonts.google.com/noto/specimen/Noto+Color+Emoji],
you get the expected result:

![Correct appearance after adding an emoji font to the label](../../_images/using_fonts_emoji_correct_characters.png)

Correct appearance after adding an emoji font to the label

To use a regular font alongside emoji, it's recommended to specify a
fallback font that points to the
emoji font in the regular font's advanced import options. If you wish to use
the default project font while displaying emoji, leave the Base Font
property in FontVariation empty while adding a font fallback pointing to the
emoji font:

Tip

Emoji fonts are quite large in size, so you may want to load a system
font to provide emoji glyphs rather than
bundling it with your project. This allows providing full emoji support in
your project without increasing the size of its exported PCK. The downside
is that emoji will look different depending on the platform, and loading
system fonts is not supported on all platforms.

It's possible to use a system font as a fallback font too.

### Using icon fonts

Tools like Fontello [https://fontello.com/] can be used to generate font
files containing vectors imported from SVG files. This can be used to render
custom vector elements as part of your text, or to create extruded 3D icons
with 3D text and TextMesh.

Note

Fontello currently does not support creating multicolored fonts (which Godot
can render). As of November 2022, support for multicolored fonts in icon
font generation tools remains scarce.

Depending on your use cases, this may lead to better results compared to using
the img tag in RichTextLabel. Unlike
bitmap images (including SVGs which are rasterized on import by Godot),
true vector data can be resized to any size without losing quality.

After downloading the generated font file, load it in your Godot project then
specify it as a custom font for a Label, RichTextLabel or Label3D node. Switch
over to the Fontello web interface, then copy the character by selecting it then
pressing Ctrl + C (Cmd + C on macOS). Paste the character in the
Text property of your Label node. The character will appear as a placeholder
glyph in the inspector, but it should appear correctly in the 2D/3D viewport.

To use an icon font alongside a traditional font in the same Control, you can
specify the icon font as a fallback.
This works because icon fonts use the Unicode private use area, which is
reserved for use by custom fonts and doesn't contain standard glyphs by design.

Note

Several modern icon fonts such as Font Awesome 6 [https://fontawesome.com/download]
have a desktop variant that uses ligatures to specify icons. This allows you to
specify icons by entering their name directly in the Text property of any
node that can display fonts. Once the icon's name is fully entered as text
(such as house), it will be replaced by the icon.

While easier to use, this approach cannot be used with font fallbacks as the main
font's characters will take priority over the fallback font's ligatures.

### Font fallbacks

Godot supports defining one or more fallbacks when the main font lacks a glyph
to be displayed. There are 2 main use cases for defining font fallbacks:

- Use a font that only supports Latin character sets, but use another font to
be able to display text another character set such as Cyrillic.
- Use a font to render text, and another font to render emoji or icons.

Open the Advanced Import Settings dialog by double-clicking the font file in the
FileSystem dock. You can also select the font in the FileSystem dock, go to the
Import dock then choose Advanced… at the bottom:

![../../_images/using_fonts_advanced_import_settings.png](../../_images/using_fonts_advanced_import_settings.png)

Import dock

In the dialog that appears, look for Fallbacks section
on the sidebar on the right, click the Array[Font] (size 0) text to expand
the property, then click Add Element:

![../../_images/using_fonts_font_fallbacks_add.png](../../_images/using_fonts_font_fallbacks_add.png)

Adding font fallback

Click the dropdown arrow on the new element, then choose a font file using the
Quick Load or Load options:

![../../_images/using_fonts_font_fallbacks_load.png](../../_images/using_fonts_font_fallbacks_load.png)

Loading font fallback

It is possible to add fallback fonts while using the default project font. To do
so, leave the Base Font property empty while adding one or more font
fallbacks.

Note

Font fallbacks can also be defined on a local basis similar to
OpenType font features, but this is not covered here
for brevity reasons.

### Variable fonts

Godot has full support for variable fonts [https://variablefonts.io/], which
allow you to use a single font file to represent various font weights and styles
(regular, bold, italic, …). This must be supported by the font file you're using.

To use a variable font, create a FontVariation resource in the
location where you intend to use the font, then load a font file within the
FontVariation resource:

![../../_images/using_fonts_font_variation_create.png](../../_images/using_fonts_font_variation_create.png)

Creating a FontVariation resource

![../../_images/using_fonts_font_variation_load.png](../../_images/using_fonts_font_variation_load.png)

Loading a font file into the FontVariation resource

Scroll down to the FontVariation's Variation section, then click the
Variation Coordinates text to expand the list of axes that can be adjusted:

![../../_images/using_fonts_font_variation_variable_font.png](../../_images/using_fonts_font_variation_variable_font.png)

List of variation axes

The set of axes you can adjust depends on the font loaded. Some variable fonts
only support one axis of adjustment (typically weight or slant), while
others may support multiple axes of adjustment.

For example, here's the Inter V [https://rsms.me/inter/] font with a
weight of 900 and a slant of -10:

![../../_images/using_fonts_font_variation_variable_font_example.png](../../_images/using_fonts_font_variation_variable_font_example.png)

Variable font example (Inter V)

Tip

While variable font axis names and scales aren't standardized,
some common conventions are usually followed by font designers.
The weight axis is standardized in OpenType to work as follows:

Axis value | Effective font weight
100 | Thin (Hairline)
200 | Extra Light (Ultra Light)
300 | Light
400 | Regular (Normal)
500 | Medium
600 | Semi-Bold (Demi-Bold)
700 | Bold
800 | Extra Bold (Ultra Bold)
900 | Black (Heavy)
950 | Extra Black (Ultra Black)

You can save the FontVariation to a .tres resource file to reuse it in other
places:

![../../_images/using_fonts_font_variation_save_to_file.png](../../_images/using_fonts_font_variation_save_to_file.png)

Saving FontVariation to an external resource file

### Faux bold and italic

When writing text in bold or italic, using font variants specifically designed
for this looks better. Spacing between glyphs will be more consistent when using
a bold font, and certain glyphs' shapes may change entirely in italic variants
(compare "a" and "a").

However, real bold and italic fonts require shipping more font files, which
increases distribution size. A single variable font
file can also be used, but this file will be larger than a single non-variable font.
While file size is usually not an issue for desktop projects, it can be a concern
for mobile/web projects that strive to keep distribution size as low as possible.

To allow bold and italic fonts to be displayed without having to ship additional
fonts (or use a variable font that is larger in size), Godot supports faux
bold and italic.

![Faux bold/italic (top), real bold/italic (bottom). Normal font used: Open Sans SemiBold](../../_images/using_fonts_faux_bold_italic_vs_real_bold_italic.png)

Faux bold/italic (top), real bold/italic (bottom). Normal font used: Open Sans SemiBold

Faux bold and italic is automatically used in RichTextLabel's bold
and italic tags if no custom fonts are provided for bold and/or italic.

To use faux bold, create a FontVariation resource in a property where a Font
resource is expected. Set Variation > Embolden to a positive value to make a
font bolder, or to a negative value to make it less bold. Recommended values are
between 0.5 and 1.2 depending on the font.

Faux italic is created by skewing the text, which is done by modifying the
per-character transform. This is also provided in FontVariation using the
Variation > Transform property. Setting the yx component of the
character transform to a positive value will italicize the text. Recommended
values are between 0.2 and 0.4 depending on the font.

### Adjusting font spacing

For stylistic purposes or for better readability, you may want to adjust how a
font is presented in Godot.

Create a FontVariation resource in a property where a Font resource is expected.
There are 4 properties available in the Variation > Extra Spacing section,
which accept positive and negative values:

- Glyph: Additional spacing between every glyph.
- Space: Additional spacing between words.
- Top: Additional spacing above glyphs. This is used for multiline text,
but also to calculate the minimum size of controls such as Label
and Button.
- Bottom: Additional spacing below glyphs. This is used for multiline text,
but also to calculate the minimum size of controls such as Label
and Button.

The Variation > Transform property can also be adjusted to stretch
characters horizontally or vertically. This is specifically done by adjusting
the xx (horizontal scale) and yy (vertical scale) components. Remember
to adjust glyph spacing to account for any changes, as glyph transform doesn't
affect how much space each glyph takes in the text. Non-uniform scaling of this
kind should be used sparingly, as fonts are generally not designed to be
displayed with stretching.

### OpenType font features

Godot supports enabling OpenType font features, which are a standardized way to
define alternate characters that can be toggled without having to swap font
files entirely. Despite being named OpenType font features, these are also
supported in TrueType (.ttf) and WOFF/WOFF2 font files.

Support for OpenType features highly depends on the font used. Some fonts don't
support any OpenType features, while other fonts can support dozens of
toggleable features.

There are 2 ways to use OpenType font features:

Globally on a font file

Open the Advanced Import Settings dialog by double-clicking the font file in the
FileSystem dock. You can also select the font in the FileSystem dock, go to the
Import dock then choose Advanced… at the bottom:

![../../_images/using_fonts_advanced_import_settings.png](../../_images/using_fonts_advanced_import_settings.png)

Import dock

In the dialog that appears, look for the Metadata Overrides > OpenType
Features section on the sidebar on the right, click the
Features (0 of N set) text to expand the property, then click
Add Feature:

![../../_images/using_fonts_advanced_import_settings_opentype_features.png](../../_images/using_fonts_advanced_import_settings_opentype_features.png)

OpenType feature overrides in Advanced Import Settings

In a specific font usage (FontVariation)

To use a font feature, create a FontVariation resource like you would do for a
variable font, then load a font file
within the FontVariation resource:

![../../_images/using_fonts_font_variation_create.png](../../_images/using_fonts_font_variation_create.png)

Creating a FontVariation resource

![../../_images/using_fonts_font_variation_load.png](../../_images/using_fonts_font_variation_load.png)

Loading a font file into a FontVariation resource

Scroll down to the FontVariation's OpenType Features section, click the
Features (0 of N set) text to expand the property, then click Add Feature
and select the desired feature in the dropdown:

![../../_images/using_fonts_font_variation_opentype_features.png](../../_images/using_fonts_font_variation_opentype_features.png)

Specifying OpenType features in a FontVariation resource

For example, here's the Inter [https://rsms.me/inter/] font without the
Slashed Zero feature (top), then with the Slashed Zero OpenType feature enabled
(bottom):

![../../_images/using_fonts_font_variation_slashed_zero.png](../../_images/using_fonts_font_variation_slashed_zero.png)

OpenType feature comparison (Inter)

You can disable ligatures and/or kerning for a specific font by adding OpenType
features, then unchecking them in the inspector:

![../../_images/using_fonts_font_variation_disable_ligatures.png](../../_images/using_fonts_font_variation_disable_ligatures.png)

Disabling ligatures and kerning for a font

### System fonts

Warning

Loading system fonts is only supported on Windows, macOS, Linux, Android and iOS.

However, loading system fonts on Android is unreliable as there is no
official API for doing so. Godot has to rely on parsing system configuration
files, which can be modified by third-party Android vendors. This may result
in non-functional system font loading.

System fonts are a different type of resource compared to imported fonts. They
are never actually imported into the project, but are loaded at runtime. This
has 2 benefits:

- The fonts are not included within the exported PCK file, leading to a smaller
file size for the exported project.
- Since fonts are not included with the exported project, this avoids licensing
issues that would occur if proprietary system fonts were distributed alongside
the project.

The engine automatically uses system fonts as fallback fonts, which makes it
possible to display CJK characters and emoji without having to load a custom
font. There are some restrictions that apply though, as mentioned in the
Using emoji section.

Create a SystemFont resource in the location where you desire to
use the system font:

![../../_images/using_fonts_system_font_create.png](../../_images/using_fonts_system_font_create.png)

Creating a SystemFont resource

![../../_images/using_fonts_system_font_specify.png](../../_images/using_fonts_system_font_specify.png)

Specifying a font name to use in a SystemFont resource

You can either specify one or more font names explicitly (such as Arial), or
specify the name of a font alias that maps to a "standard" default font for
the system:

Font alias | Windows | macOS/iOS | Linux | Android
sans-serif | Arial | Helvetica | Handled by fontconfig | Roboto / Noto Sans
serif | Times New Roman | Times | Handled by fontconfig | Noto Serif
monospace | Courier New | Courier | Handled by fontconfig | Droid Sans Mono
cursive | Comic Sans MS | Apple Chancery | Handled by fontconfig | Dancing Script
fantasy | Gabriola | Papyrus | Handled by fontconfig | Droid Sans Mono

On Android, Roboto is used for Latin/Cyrillic text and Noto Sans is used for
other languages' glyphs such as CJK. On third-party Android distributions, the
exact font selection may differ.

If specifying more than one font, the first font that is found on the system
will be used (from top to bottom). Font names and aliases are case-insensitive
on all platforms.

Like for font variations, you can save the SystemFont arrangement to a resource
file to reuse it in other places.

Remember that different system fonts have different metrics, which means that
text that can fit within a rectangle on one platform may not be doing so on
another platform. Always reserve some additional space during development so
that labels can extend further if needed.

Note

Unlike Windows and macOS/iOS, the set of default fonts shipped on Linux
depends on the distribution. This means that on different Linux
distributions, different fonts may be displayed for a given system font name
or alias.

It is also possible to load fonts at runtime even if they aren't installed on the system.
See Runtime loading and saving
for details.

### Font prerendering

When using traditional rasterized fonts, Godot caches glyphs on a per-font and
per-size basis. This reduces stuttering, but it can still occur the first time a
glyph is displayed when running the project. This can be especially noticeable
at higher font sizes or on mobile devices.

When using MSDF fonts, they only need to be rasterized once to a special signed
distance field texture. This means caching can be done purely on a per-font
basis, without taking the font size into consideration. However, the initial
rendering of MSDF fonts is slower compared to a traditional rasterized font at a
medium size.

To avoid stuttering issues related to font rendering, it is possible to
prerender certain glyphs. This can be done for all glyphs you intend to use
(for optimal results), or only for common glyphs that are most likely to appear
during gameplay (to reduce file size). Glyphs that aren't pre-rendered will be
rasterized on-the-fly as usual.

Note

In both cases (traditional and MSDF), font rasterization is done on the CPU.
This means that the GPU performance doesn't affect how long it takes for fonts
to be rasterized.

Open the Advanced Import Settings dialog by double-clicking the font file in the
FileSystem dock. You can also select the font in the FileSystem dock, go to the
Import dock then choose Advanced… at the bottom:

![../../_images/using_fonts_advanced_import_settings.png](../../_images/using_fonts_advanced_import_settings.png)

Import dock

Move to the Pre-render Configurations tab of the Advanced Import Settings dialog,
then add a configuration by clicking the "plus" symbol:

![Adding a new prerendering configuration in the Advanced Import Settings dialog](../../_images/using_fonts_advanced_import_settings_prerender_new_configuration.png)

Adding a new prerendering configuration in the Advanced Import Settings dialog

After adding a configuration, make sure it is selected by clicking its name
once. You can also rename the configuration by double-clicking it.

There are 2 ways to add glyphs to be prerendered to a given configuration. It is
possible to use both approaches in a cumulative manner:

Using text from translations

For most projects, this approach is the most convenient to use, as it
automatically sources text from your language translations. The downside is that
it can only be used if your project supports
internationalization. Otherwise, stick to
the "Using custom text" approach described below.

After adding translations to the Project Settings, use the
Glyphs from the Translations tab to check translations by double-clicking them,
then click Shape All Strings in the Translations and Add Glyphs at the bottom:

![Enabling prerendering in the Advanced Import Settings dialog with the Glyphs from the Translations tab](../../_images/using_fonts_advanced_import_settings_prerender_translation.png)

Enabling prerendering in the Advanced Import Settings dialog with the Glyphs from the Translations tab

Note

The list of prerendered glyphs is not automatically updated when
translations are updated, so you need to repeat this process if your
translations have changed significantly.

Using custom text

While it requires manually specifying text that will appear in the game, this is
the most efficient approach for games which don't feature user text input. This
approach is worth exploring for mobile games to reduce the file size of the
distributed app.

To use existing text as a baseline for prerendering, go to the Glyphs from the
Text sub-tab of the Advanced Import Settings dialog, enter text in the window
on the right, then click Shape Text and Add Glyphs at the bottom of the
dialog:

![Enabling prerendering in the Advanced Import Settings dialog, Glyphs from the Text tab](../../_images/using_fonts_advanced_import_settings_prerender_text.png)

Enabling prerendering in the Advanced Import Settings dialog with the Glyphs from the Text tab

Tip

If your project supports internationalization,
you can paste the contents of your CSV or PO files in the above box to quickly
prerender all possible characters that may be rendered during gameplay
(excluding user-provided or non-translatable strings).

By enabling character sets

The second method requires less configuration and fewer updates if your game's
text changes, and is more suited to text-heavy games or multiplayer games with
chat. On the other hand, it may cause glyphs that never show up in the game to
be prerendered, which is less efficient in terms of file size.

To use existing text as a baseline for prerendering, go to the Glyphs from the
Character Map sub-tab of the Advanced Import Settings dialog, then
double-click character sets to be enabled on the right:

![Enabling prerendering in the Advanced Import Settings dialog, Glyphs from the Character Map tab](../../_images/using_fonts_advanced_import_settings_prerender_character_map.png)

Enabling prerendering in the Advanced Import Settings dialog with the Glyphs from the Character Map tab

To ensure full prerendering, the character sets you need to enable depend on
which languages are supported in your game. For English, only Basic Latin
needs to be enabled. Enabling Latin-1 Supplement as well allows fully
covering many more languages, such as French, German and Spanish. For Russian,
Cyrillic needs to be enabled, and so on.

### Default project font properties

In the GUI > Theme section of the advanced Project Settings, you can choose
how the default font should be rendered:

- Default Font Antialiasing: Controls the
antialiasing method used
for the default project font.
- Default Font Hinting: Controls the
hinting method used for
the default project font.
- Default Font Subpixel Positioning: Controls the
subpixel positioning
method for the default project font.
- Default Font Multichannel Signed Distance Field: If true, makes the
default project font use MSDF font rendering instead
of traditional rasterization.
- Default Font Generate Mipmaps: If true, enables
mipmap generation and
usage for the default project font.

Note

These project settings only affect the default project font (the one that
is hardcoded in the engine binary).

Custom fonts' properties are governed by their respective import options
instead. You can use the Import Defaults section of the Project Settings
dialog to override default import options for custom fonts.
# BBCode in RichTextLabel

## Introduction

Label nodes are great for displaying basic text, but they have limitations.
If you want to change the color of the text, or its alignment, you can only do that to
the entire label. You can't make a part of the text have another color, or have a part
of the text centered. To get around these limitations, you would use a RichTextLabel.

RichTextLabel allows for complex formatting of text using a markup syntax or
the built-in API. It uses BBCodes for the markup syntax, a system of tags that designate
formatting rules for a part of the text. You may be familiar with them if you ever used
forums (also known as bulletin boards, hence the "BB" in "BBCode").

Unlike Label, RichTextLabel also comes with its own vertical scrollbar. This
scrollbar is automatically displayed if the text does not fit within the
control's size. The scrollbar can be disabled by unchecking the
Scroll Active property in the RichTextLabel inspector.

Note that the BBCode tags can also be used to some extent for other use cases:

- BBCode can be used to format comments in the XML source of the class reference.
- BBCode can be used in GDScript documentation comments.
- BBCode can be used when printing rich text to the Output bottom panel.

See also

You can see how BBCode in RichTextLabel works in action using the
Rich Text Label with BBCode demo project [https://github.com/godotengine/godot-demo-projects/tree/master/gui/rich_text_bbcode].

## Using BBCode

By default, RichTextLabel functions like a normal Label.
It has the text property, which you can
edit to have uniformly formatted text. To be able to use BBCode for rich text formatting,
you need to turn on the BBCode mode by setting bbcode_enabled.
After that, you can edit the text
property using available tags. Both properties are located at the top of the inspector
after selecting a RichTextLabel node.

![../../_images/bbcode_in_richtextlabel_inspector.png](../../_images/bbcode_in_richtextlabel_inspector.png)

For example, BBCode [color=green]test[/color] would render the word "test" with
a green color.

![../../_images/bbcode_in_richtextlabel_basic_example.png](../../_images/bbcode_in_richtextlabel_basic_example.png)

Most BBCodes consist of 3 parts: the opening tag, the content and the closing
tag. The opening tag delimits the start of the formatted part, and can also
carry some configuration options. Some opening tags, like the color one
shown above, also require a value to work. Other opening tags may accept
multiple options (separated by spaces within the opening tag). The closing tag
delimits the end of the formatted part. In some cases, both the closing tag and
the content can be omitted.

Unlike BBCode in HTML, leading/trailing whitespace is not removed by a
RichTextLabel upon display. Duplicate spaces are also displayed as-is in the
final output. This means that when displaying a code block in a RichTextLabel,
you don't need to use a preformatted text tag.

```
[tag]content[/tag]
[tag=value]content[/tag]
[tag option1=value1 option2=value2]content[/tag]
[tag][/tag]
[tag]
```

Note

RichTextLabel doesn't support entangled BBCode tags. For example, instead of
using:

```gdscript
[b]bold[i]bold italic[/b]italic[/i]
```

Use:

```gdscript
[b]bold[i]bold italic[/i][/b][i]italic[/i]
```

## Handling user input safely

In a scenario where users may freely input text (such as chat in a multiplayer
game), you should make sure users cannot use arbitrary BBCode tags that will be
parsed by RichTextLabel. This is to avoid inappropriate use of formatting, which
can be problematic if [url] tags are handled by your RichTextLabel (as players
may be able to create clickable links to phishing sites or similar).

Using RichTextLabel's [lb] and/or [rb] tags, we can replace the opening and/or
closing brackets of any BBCode tag in a message with those escaped tags. This
prevents users from using BBCode that will be parsed as tags – instead, the
BBCode will be displayed as text.

![Example of unescaped user input resulting in BBCode injection (2nd line) and escaped user input (3rd line)](../../_images/bbcode_in_richtextlabel_escaping_user_input.png)

Example of unescaped user input resulting in BBCode injection (2nd line) and escaped user input (3rd line)

The above image was created using the following script:

```gdscript
extends RichTextLabel
func _ready():
    append_chat_line("Player 1", "Hello world!")
    append_chat_line("Player 2", "Hello [color=red]BBCode injection[/color] (no escaping)!")
    append_chat_line_escaped("Player 2", "Hello [color=red]BBCode injection[/color] (with escaping)!")
# Returns escaped BBCode that won't be parsed by RichTextLabel as tags.
func escape_bbcode(bbcode_text):
    # We only need to replace opening brackets to prevent tags from being parsed.
    return bbcode_text.replace("[", "[lb]")
# Appends the user's message as-is, without escaping. This is dangerous!
func append_chat_line(username, message):
    append_text("%s: [color=green]%s[/color]\n" % [username, message])
# Appends the user's message with escaping.
# Remember to escape both the player name and message contents.
func append_chat_line_escaped(username, message):
    append_text("%s: [color=green]%s[/color]\n" % [escape_bbcode(username), escape_bbcode(message)])
```

## Stripping BBCode tags

For certain use cases, it can be desired to remove BBCode tags from the string.
This is useful when displaying the RichTextLabel's text in another Control that
does not support BBCode (such as a tooltip):

```gdscript
extends RichTextLabel
func _ready():
    var regex = RegEx.new()
    regex.compile("\\[.*?\\]")
    var text_without_tags = regex.sub(text, "", true)
    # `text_without_tags` contains the text with all BBCode tags removed.
```

Note

Removing BBCode tags entirely isn't advised for user input, as it can
modify the displayed text without users understanding why part of their
message was removed.
Escaping user input
should be preferred instead.

## Performance

In most cases, you can use BBCode directly as-is since text formatting is rarely
a heavy task. However, with particularly large RichTextLabels (such as console
logs spanning thousands of lines), you may encounter stuttering during gameplay
when the RichTextLabel's text is updated.

There are several ways to alleviate this:

- Use the append_text() function instead of appending to the text
property. This function will only parse BBCode for the added text, rather than
parsing BBCode from the entire text property.
- Use push_[tag]() and pop() functions to add tags to RichTextLabel instead of
using BBCode.
- Enable the Threading > Threaded property in RichTextLabel. This won't
speed up processing, but it will prevent the main thread from blocking, which
avoids stuttering during gameplay. Only enable threading if it's actually
needed in your project, as threading has some overhead.

## Using push_[tag]() and pop() functions instead of BBCode

If you don't want to use BBCode for performance reasons, you can use functions
provided by RichTextLabel to create formatting tags without writing BBCode in
the text.

Every BBCode tag (including effects) has a push_[tag]() function (where
[tag] is the tag's name). There are also a few convenience functions
available, such as push_bold_italics() that combines both push_bold()
and push_italics() into a single tag. See the
RichTextLabel class reference for a complete list of
push_[tag]() functions.

The pop() function is used to end any tag. Since BBCode is a tag stack,
using pop() will close the most recently started tags first.

The following script will result in the same visual output as using
BBCode [color=green]test [i]example[/i][/color]:

```gdscript
extends RichTextLabel
func _ready():
    append_text("BBCode ")  # Trailing space separates words from each other.
    push_color(Color.GREEN)
    append_text("test ")  # Trailing space separates words from each other.
    push_italics()
    append_text("example")
    pop()  # Ends the tag opened by `push_italics()`.
    pop()  # Ends the tag opened by `push_color()`.
```

Warning

Do not set the text property directly when using formatting functions.
Appending to the text property will erase all modifications made to the
RichTextLabel using the append_text(), push_[tag]() and pop()
functions.

## Reference

See also

Some of these BBCode tags can be used in tooltips for @export script
variables as well as in the XML source of the class reference. For more
information, see Class reference BBCode.

Tag | Example
b
Makes {text} use the bold (or bold italics) font of RichTextLabel. | [b]{text}[/b]
i
Makes {text} use the italics (or bold italics) font of RichTextLabel. | [i]{text}[/i]
u
Makes {text} underlined. | [u]{text}[/u]
[u color={color}]{text}[/u]
s
Makes {text} strikethrough. | [s]{text}[/s]
[s color={color}]{text}[/s]
code
Makes {text} use the mono font of RichTextLabel. | [code]{text}[/code]
char
Adds Unicode character with hexadecimal UTF-32 {codepoint}. | [char={codepoint}]
p
Adds new paragraph with {text}. Supports configuration options,
see Paragraph options. | [p]{text}[/p]
[p {options}]{text}[/p]
br
Adds line break in a text, without adding a new paragraph.
If used within a list, this won't create a new list item,
but will add a line break within the current item instead. | [br]
hr
Adds new a horizontal rule to separate content. Supports configuration options,
see Horizontal rule options. | [hr]
[hr {options}]
center
Makes {text} horizontally centered.
Same as [p align=center]. | [center]{text}[/center]
left
Makes {text} horizontally left-aligned.
Same as [p align=left]. | [left]{text}[/left]
right
Makes {text} horizontally right-aligned.
Same as [p align=right]. | [right]{text}[/right]
fill
Makes {text} fill the full width of RichTextLabel.
Same as [p align=fill]. | [fill]{text}[/fill]
indent
Indents {text} once.
The indentation width is the same as with [ul] or [ol], but without a bullet point. | [indent]{text}[/indent]
url
Creates a hyperlink (underlined and clickable text). Can contain optional
{text} or display {link} as is. Supports configuration options,
see URL options.
Must be handled with the "meta_clicked" signal to have an effect, see Handling  tag clicks. | [url]{link}
{text}
{text}
hint
Creates a tooltip hint that is displayed when hovering the text with the mouse.
While not required, it's recommended to put tooltip text between double or single quotes.
Note that it is not possible to escape quotes using \" or \'. To use
single quotes for apostrophes in the hint string, you must use double quotes
to surround the string. | [hint="{tooltip text displayed on hover}"]{text}[/hint]
img
Inserts an image from the {path} (can be any valid Texture2D resource).
If {width} is provided, the image will try to fit that width maintaining
the aspect ratio.
If both {width} and {height} are provided, the image will be scaled
to that size.
Add % to the end of {width} or {height} value to specify it as percentages of the control width instead of pixels.
Add em to the end of {width} or {height} value to specify it as a ratio of the current font size. For example, height=1em will make the image as tall as the surrounding text.
If {valign} configuration is provided, the image will try to align to the
surrounding text, see Image and table vertical alignment.
Supports configuration options, see Image options. | [img]{path}[/img]
[img={width}]{path}[/img]
[img={width}x{height}]{path}[/img]
[img={valign}]{path}[/img]
[img {options}]{path}[/img]
font
Makes {text} use a font resource from the {path}.
Supports configuration options, see Font options. | [font={path}]{text}[/font]
[font {options}]{text}[/font]
font_size
Use custom font size for {text}. | [font_size={size}]{text}[/font_size]
dropcap
Use a different font size and color for {text}, while making the tag's contents
span multiple lines if it's large enough.
A drop cap [https://www.computerhope.com/jargon/d/dropcap.htm] is typically one
uppercase character, but [dropcap] supports containing multiple characters.
margins values are comma-separated and can be positive, zero or negative.
Values must not be separated by spaces; otherwise, the values won't be parsed correctly.
Negative top and bottom margins are particularly useful to allow the rest of
the paragraph to display below the dropcap. | [dropcap font={font} font_size={size} color={color} outline_size={size} outline_color={color} margins={left},{top},{right},{bottom}]{text}[/dropcap]
opentype_features
Enables custom OpenType font features for {text}. Features must be provided as
a comma-separated {list}. Values must not be separated by spaces;
otherwise, the list won't be parsed correctly. | [opentype_features={list}]
{text}
[/opentype_features]
lang
Overrides the language for {text} that is set by the BiDi > Language property
in RichTextLabel. {code} must be an ISO language code.
This can be used to enforce the use of a specific script for a language without
starting a new paragraph. Some font files may contain script-specific substitutes,
in which case they will be used. | [lang={code}]{text}[/lang]
color
Changes the color of {text}. Color must be provided by a common name (see
Named colors) or using the HEX format (e.g.
#ff00ff, see Hexadecimal color codes). | [color={code/name}]{text}[/color]
bgcolor
Draws the color behind {text}. This can be used to highlight text.
Accepts same values as the color tag.
By default, there is a slight padding which is controlled by the
text_highlight_h_padding and text_highlight_v_padding theme items
in the RichTextLabel node. Set padding to 0 to avoid potential overlapping
issues when there are background colors on neighboring lines/columns. | [bgcolor={code/name}]{text}[/bgcolor]
fgcolor
Draws the color in front of {text}. This can be used to "redact" text by using
an opaque foreground color. Accepts same values as the color tag.
By default, there is a slight padding which is controlled by the
text_highlight_h_padding and text_highlight_v_padding theme items
in the RichTextLabel node. Set padding to 0 to avoid potential overlapping
issues when there are foreground colors on neighboring lines/columns. | [fgcolor={code/name}]{text}[/fgcolor]
outline_size
Use custom font outline size for {text}. | [outline_size={size}]
{text}
[/outline_size]
outline_color
Use custom outline color for {text}. Accepts same values as the color tag. | [outline_color={code/name}]
{text}
[/outline_color]
table
Creates a table with the {number} of columns. Use the cell tag to define
table cells.
If {valign} configuration is provided, the table will try to align to the
surrounding text, see Image and table vertical alignment.
If baseline alignment is used, the table is aligned to the baseline of the row with index {alignment_row} (zero-based).
{name} is a table name for assistive apps (screen reader). | [table={number}]{cells}[/table]
[table={number},{valign}]{cells}[/table]
[table={number},{valign},{alignment_row}]{cells}[/table]
[table={number},{valign},{alignment_row} name={name}]{cells}[/table]
cell
Adds a cell with {text} to the table.
If {ratio} is provided, the cell will try to expand to that value proportionally
to other cells and their ratio values.
Supports configuration options, see Cell options. | [cell]{text}[/cell]
[cell={ratio}]{text}[/cell]
[cell {options}]{text}[/cell]
ul
Adds an unordered list. List {items} must be provided by putting one item per
line of text.
The bullet point can be customized using the {bullet} parameter,
see Unordered list bullet. | [ul]{items}[/ul]
[ul bullet={bullet}]{items}[/ul]
ol
Adds an ordered (numbered) list of the given {type} (see Ordered list types).
List {items} must be provided by putting one item per line of text. | [ol type={type}]{items}[/ol]
lb, rb
Adds [ and ] respectively. Allows escaping BBCode markup.
These are self-closing tags, which means you do not need to close them
(and there is no [/lb] or [/rb] closing tag). | [lb]b[rb]text[lb]/b[rb] will display as [b]text[/b].
Several Unicode control characters can be added using their own self-closing tags.
This can result in easier maintenance compared to pasting those
control characters directly in the text. | [lrm] (left-to-right mark), [rlm] (right-to-left mark), [lre] (left-to-right embedding),
[rle] (right-to-left embedding), [lro] (left-to-right override), [rlo] (right-to-left override),
[pdf] (pop directional formatting), [alm] (Arabic letter mark), [lri] (left-to-right isolate),
[rli] (right-to-left isolate), [fsi] (first strong isolate), [pdi] (pop directional isolate),
[zwj] (zero-width joiner), [zwnj] (zero-width non-joiner), [wj] (word joiner),
[shy] (soft hyphen)

Note

Tags for bold ([b]) and italics ([i]) formatting work best if the
appropriate custom fonts are set up in the RichTextLabelNode's theme
overrides. If no custom bold or italic fonts are defined,
faux bold and italic fonts [https://fonts.google.com/knowledge/glossary/faux_fake_pseudo_synthesized]
will be generated by Godot. These fonts rarely look good in comparison to hand-made bold/italic font variants.

The monospaced ([code]) tag only works if a custom font is set up in
the RichTextLabel node's theme overrides. Otherwise, monospaced text will use the regular font.

There are no BBCode tags to control vertical centering of text yet.

Options can be skipped for all tags.

### Paragraph options

- align

Values
left (or l), center (or c), right (or r), fill (or f)

Default
left

Text horizontal alignment.
- bidi_override, st

Values
default (of d), uri (or u), file (or f), email (or e), list (or l),
none (or n), custom (or c)

Default
default

Structured text override.
- justification_flags, jst

Values
Comma-separated list of the following values (no space after each comma):
kashida (or k), word (or w), trim (or tr), after_last_tab (or lt),
skip_last (or sl), skip_last_with_chars (or sv),  do_not_skip_single (or ns).

Default
word,kashida,skip_last,do_not_skip_single

Justification (fill alignment) option. See TextServer for more details.
- direction, dir

Values
ltr (or l), rtl (or r), auto (or a)

Default
Inherit

Base BiDi direction.
- language, lang

Values
ISO language codes. See Locale codes

Default
Inherit

Locale override. Some font files may contain script-specific substitutes, in which case they will be used.
- tab_stops

Values
List of floating-point numbers, e.g. 10.0,30.0

Default
Width of the space character in the font

Overrides the horizontal offsets for each tab character. When the end of the
list is reached, the tab stops will loop over. For example, if you set
tab_stops to 10.0,30.0, the first tab will be at 10 pixels, the
second tab will be at 10 + 30 = 40 pixels, and the third tab will be at
10 + 30 + 10 = 50 pixels from the origin of the RichTextLabel.

### Handling [url] tag clicks

By default, [url] tags do nothing when clicked. This is to allow flexible use
of [url] tags rather than limiting them to opening URLs in a web browser.

To handle clicked [url] tags, connect the RichTextLabel node's
meta_clicked signal to a script function.

For example, the following method can be connected to meta_clicked to open
clicked URLs using the user's default web browser:

```gdscript
# This assumes RichTextLabel's `meta_clicked` signal was connected to
# the function below using the signal connection dialog.
func _richtextlabel_on_meta_clicked(meta):
    # `meta` is not guaranteed to be a String, so convert it to a String
    # to avoid script errors at runtime.
    OS.shell_open(str(meta))
```

For more advanced use cases, it's also possible to store JSON in a [url]
tag's option and parse it in the function that handles the meta_clicked signal.
For example:

```
JSON
```

### Horizontal rule options

- color

Values
Color name or color in HEX format

Default
Color(1, 1, 1, 1)

Color tint of the rule (modulation).
- height

Values
Integer number

Default
2

Target height of the rule in pixels, add % to the end of value to specify it as percentages of the control width instead of pixels.
- width

Values
Integer number

Default
90%

Target width of the rule in pixels, add % to the end of value to specify it as percentages of the control width instead of pixels.
- align

Values
left (or l), center (or c), right (or r)

Default
center

Horizontal alignment.

### URL options

- underline

Values
always, never, hover

Default
always

URL underlining mode.
- tooltip

Values
String.

Default

URL tooltip.
- href

Values
String.

Default

URL target address.

### Image options

- color

Values
Color name or color in HEX format

Default
Inherit

Color tint of the image (modulation).
- height

Values
Floating-point number

Default
Inherit

Target height of the image in pixels.
Alternative units to pixels can be specified:

Add % to the end of the value to specify it as a percentage of the control width instead of pixels.
For example, height=50% will make the image half as tall as the control is wide.
Add em to the end of the value to specify it as a ratio of the surrounding font size instead of pixels.
For example, height=1em will make the image as tall as the surrounding text.
  - Add % to the end of the value to specify it as a percentage of the control width instead of pixels.
For example, height=50% will make the image half as tall as the control is wide.
  - Add em to the end of the value to specify it as a ratio of the surrounding font size instead of pixels.
For example, height=1em will make the image as tall as the surrounding text.

- width

Values
Floating-point number

Default
Inherit

Target width of the image in pixels.
Alternative units to pixels can be specified:

Add % to the end of the value to specify it as a percentage of the control width instead of pixels.
For example, width=50% will make the image take up half of the control width.
Add em to the end of the value to specify it as a ratio of the surrounding font size instead of pixels.
For example, width=1em will make the image as wide as the surrounding text is tall.
  - Add % to the end of the value to specify it as a percentage of the control width instead of pixels.
For example, width=50% will make the image take up half of the control width.
  - Add em to the end of the value to specify it as a ratio of the surrounding font size instead of pixels.
For example, width=1em will make the image as wide as the surrounding text is tall.

- region

Values
x,y,width,height in pixels

Default
Inherit

Region rect of the image. This can be used to display a single image from a spritesheet.
- pad

Values
false, true

Default
false

If set to true, and the image is smaller than the size specified by width and height, the image padding is added to match the size instead of upscaling.
- tooltip

Values
String

Default

Image tooltip.
- align

Values
see Image and table vertical alignment

Default
center,center

Image alignment to the surrounding text.
- alt

Values
String

Default

Image description for assistive apps (screen reader).

### Image and table vertical alignment

When a vertical alignment value is provided with the [img] or [table] tag
the image/table will try to align itself against the surrounding text. Alignment is
performed using a vertical point of the image and a vertical point of the text.
There are 3 possible points on the image (top, center, and bottom) and 4
possible points on the text and table (top, center, baseline, and bottom),
which can be used in any combination.

To specify both points, use their full or short names as a value of the image/table tag:

```
text [img=top,bottom]...[/img] text
text [img=center,center]...[/img] text
```

![../../_images/bbcode_in_richtextlabel_image_align.png](../../_images/bbcode_in_richtextlabel_image_align.png)

```
text [table=3,center]...[/table] text  # Center to center.
text [table=3,top,bottom]...[/table] text # Top of the table to the bottom of text.
text [table=3,baseline,baseline,1]...[/table] text # Baseline of the second row (rows use zero-based indexing) to the baseline of text.
```

![../../_images/bbcode_in_richtextlabel_table_align.png](../../_images/bbcode_in_richtextlabel_table_align.png)

You can also specify just one value (top, center, or bottom) to make
use of a corresponding preset (top-top, center-center, and bottom-bottom
respectively).

Short names for the values are t (top), c (center), l (baseline),
and b (bottom).

### Font options

- name, n

Values
A valid Font resource path.

Default
Inherit

Font resource path.
- size, s

Values
Number in pixels.

Default
Inherit

Custom font size.
- glyph_spacing, gl

Values
Number in pixels.

Default
Inherit

Extra spacing for each glyph.
- space_spacing, sp

Values
Number in pixels.

Default
Inherit

Extra spacing for the space character.
- top_spacing, top

Values
Number in pixels.

Default
Inherit

Extra spacing at the top of the line.
- bottom_spacing, bt

Values
Number in pixels.

Default
Inherit

Extra spacing at the bottom of the line.
- embolden, emb

Values
Floating-point number.

Default
0.0

Font embolden strength, if it is not equal to zero, emboldens the font outlines. Negative values reduce the outline thickness.
- face_index, fi

Values
Integer number.

Default
0

An active face index in the TrueType / OpenType collection.
- slant, sln

Values
Floating-point number.

Default
0.0

Font slant strength, positive values slant glyphs to the right. Negative values to the left.
- opentype_variation, otv

Values
Comma-separated list of the OpenType variation tags (no space after each comma).

Default

Font OpenType variation coordinates. See OpenType variation tags [https://docs.microsoft.com/en-us/typography/opentype/spec/dvaraxisreg].
Note: The value should be enclosed in " to allow using = inside it:

```
[font otv="wght=200,wdth=400"] # Sets variable font weight and width.
```

- opentype_features, otf

Values
Comma-separated list of the OpenType feature tags (no space after each comma).

Default

Font OpenType features. See OpenType features tags [https://docs.microsoft.com/en-us/typography/opentype/spec/featuretags].
Note: The value should be enclosed in " to allow using = inside it:

```
[font otf="calt=0,zero=1"] # Disable contextual alternates, enable slashed zero.
```

### Named colors

For tags that allow specifying a color by name, you can use names of the constants from
the built-in Color class. Named classes can be specified in a number of
styles using different casings: DARK_RED, DarkRed, and darkred will give
the same exact result.

See this image for a list of color constants:

![../../_images/color_constants.png](../../_images/color_constants.png)

View at full size [https://raw.githubusercontent.com/godotengine/godot-docs/master/img/color_constants.png]

### Hexadecimal color codes

For opaque RGB colors, any valid 6-digit hexadecimal code is supported, e.g.
[color=#ffffff]white[/color]. Shorthand RGB color codes such as #6f2
(equivalent to #66ff22) are also supported.

For transparent RGB colors, any RGBA 8-digit hexadecimal code can be used,
e.g. [color=#ffffff88]translucent white[/color]. Note that the alpha channel
is the last component of the color code, not the first one. Short RGBA
color codes such as #6f28 (equivalent to #66ff2288) are supported as well.

### Cell options

- shrink

Values
false, true

Default
true

If true, cell can shrink to its contents.
- expand

Values
Integer number

Default
1

Cell expansion ratio. This defines which cells will try to expand to
proportionally to other cells and their expansion ratios.
- border

Values
Color name or color in HEX format

Default
Inherit

Cell border color.
- bg

Values
Color name or color in HEX format

Default
Inherit

Cell background color. For alternating odd/even row backgrounds,
you can use bg=odd_color,even_color.
- padding

Values
4 comma-separated floating-point numbers (no space after each comma)

Default
0,0,0,0

Left, top, right, and bottom cell padding.

### Unordered list bullet

By default, the [ul] tag uses the U+2022 "Bullet" Unicode glyph as the
bullet character. This behavior is similar to web browsers. The bullet character
can be customized using [ul bullet={bullet}]. If provided, this {bullet}
parameter must be a string with no enclosing quotes (for example,
[bullet=*]). You can add trailing spaces after the bullet character
to increase the spacing between the bullet and the list item text.

See Bullet (typography) on Wikipedia [https://en.wikipedia.org/wiki/Bullet_(typography)]
for a list of common bullet characters that you can paste directly in the bullet parameter.

### Ordered list types

Ordered lists can be used to automatically mark items with numbers
or letters in ascending order. This tag supports the following
type options:

- 1 - Numbers, using language specific numbering system if possible.
- a, A - Lower and upper case Latin letters.
- i, I - Lower and upper case Roman numerals.

## Text effects

BBCode can also be used to create different text effects that can optionally be
animated. Several customizable effects are provided out of the box, and you can
easily create your own. By default, animated effects will pause
when the SceneTree is paused. You can change this
behavior by adjusting the RichTextLabel's Process > Mode property.

All examples below mention the default values for options in the listed tag format.

Note

Text effects that move characters' positions may result in characters being
clipped by the RichTextLabel node bounds.

You can resolve this by disabling Control > Layout > Clip Contents in
the inspector after selecting the RichTextLabel node, or ensuring there is
enough margin added around the text by using line breaks above and below the
line using the effect.

### Pulse

![../../_images/bbcode_in_richtextlabel_effect_pulse.png](../../_images/bbcode_in_richtextlabel_effect_pulse.png)

Pulse creates an animated pulsing effect that multiplies each character's
opacity and color. It can be used to bring attention to specific text. Its tag
format is [pulse freq=1.0 color=#ffffff40 ease=-2.0]{text}[/pulse].

freq controls the frequency of the half-pulsing cycle (higher is faster). A
full pulsing cycle takes 2 * (1.0 / freq) seconds. color is the target
color multiplier for blinking. The default mostly fades out text, but not
entirely. ease is the easing function exponent to use. Negative values
provide in-out easing, which is why the default is -2.0.

### Wave

![../../_images/bbcode_in_richtextlabel_effect_wave.png](../../_images/bbcode_in_richtextlabel_effect_wave.png)

Wave makes the text go up and down. Its tag format is
[wave amp=50.0 freq=5.0 connected=1]{text}[/wave].

amp controls how high and low the effect goes, and freq controls how
fast the text goes up and down. A freq value of 0 will result in no
visible waves, and negative freq values won't display any waves either. If
connected is 1 (default), glyphs with ligatures will be moved together.
If connected is 0, each glyph is moved individually even if they are
joined by ligatures. This can work around certain rendering issues with font
ligatures.

### Tornado

![../../_images/bbcode_in_richtextlabel_effect_tornado.png](../../_images/bbcode_in_richtextlabel_effect_tornado.png)

Tornado makes the text move around in a circle. Its tag format is
[tornado radius=10.0 freq=1.0 connected=1]{text}[/tornado].

radius is the radius of the circle that controls the offset, freq is how
fast the text moves in a circle. A freq value of 0 will pause the
animation, while negative freq will play the animation backwards. If
connected is 1 (default), glyphs with ligatures will be moved together.
If connected is 0, each glyph is moved individually even if they are
joined by ligatures. This can work around certain rendering issues with font
ligatures.

### Shake

![../../_images/bbcode_in_richtextlabel_effect_shake.png](../../_images/bbcode_in_richtextlabel_effect_shake.png)

Shake makes the text shake. Its tag format is
[shake rate=20.0 level=5 connected=1]{text}[/shake].

rate controls how fast the text shakes, level controls how far the text
is offset from the origin. If connected is 1 (default), glyphs with
ligatures will be moved together. If connected is 0, each glyph is moved
individually even if they are joined by ligatures. This can work around certain
rendering issues with font ligatures.

### Fade

![../../_images/bbcode_in_richtextlabel_effect_fade.png](../../_images/bbcode_in_richtextlabel_effect_fade.png)

Fade creates a static fade effect that multiplies each character's opacity.
Its tag format is [fade start=4 length=14]{text}[/fade].

start controls the starting position of the falloff relative to where the fade
command is inserted, length controls over how many characters should the fade
out take place.

### Rainbow

![../../_images/bbcode_in_richtextlabel_effect_rainbow.png](../../_images/bbcode_in_richtextlabel_effect_rainbow.png)

Rainbow gives the text a rainbow color that changes over time. Its tag format is
[rainbow freq=1.0 sat=0.8 val=0.8 speed=1.0]{text}[/rainbow].

freq determines how many letters the rainbow extends over before it repeats itself,
sat is the saturation of the rainbow, val is the value of the rainbow. speed
is the number of full rainbow cycles per second. A positive speed value will play
the animation forwards, a value of 0 will pause the animation, and a negative
speed value will play the animation backwards.

Font outlines are not affected by the rainbow effect (they keep their original color).
Existing font colors are overridden by the rainbow effect. However, CanvasItem's
Modulate and Self Modulate properties will affect how the rainbow effect
looks, as modulation multiplies its final colors.

## Custom BBCode tags and text effects

You can extend the RichTextEffect resource type to create your own custom
BBCode tags. Create a new script file that extends the RichTextEffect resource type
and give the script a class_name so that the effect can be selected in the inspector.
Add the @tool annotation to your GDScript file if you wish to have these custom effects
run within the editor itself. The RichTextLabel does not need to have a script attached,
nor does it need to be running in tool mode. The new effect can be registered in
the Inspector by adding it to the Markup > Custom Effects array, or in code with the
install_effect() method:

![Selecting a custom RichTextEffect after saving a script that extends RichTextEffect with a ``class_name``](../../_images/bbcode_in_richtextlabel_selecting_custom_richtexteffect.png)

Selecting a custom RichTextEffect after saving a script that extends RichTextEffect with a class_name

Warning

If the custom effect is not registered within the RichTextLabel's
Markup > Custom Effects property, no effect will be visible and the original
tag will be left as-is.

There is only one function that you need to extend: _process_custom_fx(char_fx).
Optionally, you can also provide a custom BBCode identifier by adding a member
name bbcode. The code will check the bbcode property automatically or will
use the name of the file to determine what the BBCode tag should be.

### _process_custom_fx

This is where the logic of each effect takes place and is called once per glyph
during the draw phase of text rendering. This passes in a CharFXTransform
object, which holds a few variables to control how the associated glyph is rendered:

- outline is true if effect is called for drawing text outline.
- range tells you how far into a given custom effect block you are in as an
index.
- elapsed_time is the total amount of time the text effect has been running.
- visible will tell you whether the glyph is visible or not and will also allow you
to hide a given portion of text.
- offset is an offset position relative to where the given glyph should render under
normal circumstances.
- color is the color of a given glyph.
- glyph_index and font is glyph being drawn and font data resource used to draw it.
- Finally, env is a Dictionary of parameters assigned to a given custom
effect. You can use get() with an optional default value
to retrieve each parameter, if specified by the user. For example [custom_fx spread=0.5
color=#FFFF00]test[/custom_fx] would have a float spread and Color color
parameters in its env Dictionary. See below for more usage examples.

The last thing to note about this function is that it is necessary to return a boolean
true value to verify that the effect processed correctly. This way, if there's a problem
with rendering a given glyph, it will back out of rendering custom effects entirely until
the user fixes whatever error cropped up in their custom effect logic.

Here are some examples of custom effects:

### Ghost

```gdscript
@tool
extends RichTextEffect
class_name RichTextGhost
# Syntax: [ghost freq=5.0 span=10.0][/ghost]
# Define the tag name.
var bbcode = "ghost"
func _process_custom_fx(char_fx):
    # Get parameters, or use the provided default value if missing.
    var speed = char_fx.env.get("freq", 5.0)
    var span = char_fx.env.get("span", 10.0)
    var alpha = sin(char_fx.elapsed_time * speed + (char_fx.range.x / span)) * 0.5 + 0.5
    char_fx.color.a = alpha
    return true
```

### Matrix

```gdscript
@tool
extends RichTextEffect
class_name RichTextMatrix
# Syntax: [matrix clean=2.0 dirty=1.0 span=50][/matrix]
# Define the tag name.
var bbcode = "matrix"
# Gets TextServer for retrieving font information.
func get_text_server():
    return TextServerManager.get_primary_interface()
func _process_custom_fx(char_fx):
    # Get parameters, or use the provided default value if missing.
    var clear_time = char_fx.env.get("clean", 2.0)
    var dirty_time = char_fx.env.get("dirty", 1.0)
    var text_span = char_fx.env.get("span", 50)
    var value = get_text_server().font_get_char_from_glyph_index(char_fx.font, 1, char_fx.glyph_index)
    var matrix_time = fmod(char_fx.elapsed_time + (char_fx.range.x / float(text_span)), \
                           clear_time + dirty_time)
    matrix_time = 0.0 if matrix_time < clear_time else \
                  (matrix_time - clear_time) / dirty_time
    if matrix_time > 0.0:
        value = int(1 * matrix_time * (126 - 65))
        value %= (126 - 65)
        value += 65
    char_fx.glyph_index = get_text_server().font_get_glyph_index(char_fx.font, 1, value, 0)
    return true
```

This will add a few new BBCode commands, which can be used like so:

```
[center][ghost]This is a custom [matrix]effect[/matrix][/ghost] made in
[pulse freq=5.0 height=2.0][pulse color=#00FFAA freq=2.0]GDScript[/pulse][/pulse].[/center]
```
# Creating applications

Godot features an extensive built-in UI system, and its small distribution
size can make it a suitable alternative to frameworks like Electron or Qt.

This page provides guidelines for creating non-game applications with Godot,
as well as instructions on performing common tasks to improve desktop integration.

Note

Godot is a game engine first and foremost. This means that creating
applications with Godot is a byproduct of its feature set, and not its
primary focus of development.

See also

Check out Material Maker [https://github.com/RodZill4/material-maker] and
Pixelorama [https://github.com/Orama-Interactive/Pixelorama] for examples of
open source applications made with Godot.

## Performing common tasks

### Spawning multiple windows

This is only supported on Windows, macOS, and Linux (X11/XWayland only,
not in native Wayland mode).

Additional windows can be created using the Window node.
Windows can be moved, resized, minimized, and closed independently
from the main application window.

However, if you close the main window, all other windows will also be closed
since closing the main window ends the process. You can avoid this by
minimizing the main window, setting its unfocusable
property to true (to hide it from the taskbar and task switcher),
then creating additional Window nodes immediately on startup. Remember
to provide an alternative means of exiting the application in this case,
such as a tray icon.

### Constraining the window size

Most applications can only render correctly starting from a certain minimum
window size. For more specific use cases, it may also be desired to force
a maximum window size.

Size limits can be enforced using the min_size
and max_size properties on a Window node.
Remember to multiply these size limits according to the application's scale factor
(see Scaling to hiDPI displays for details).

Tip

As a reminder, you can retrieve the root Window node to set properties
on it using get_window() on any Node.

### Using native file dialogs

This is only supported on Windows, macOS, Linux, and Android.

By default, Godot uses its own FileDialog implementation for file dialogs.
However, you can use the operating system's native file dialogs instead. This is
generally preferred by users, as native file dialogs better integrate with the
desktop environment and provide a more familiar experience.

You can opt into native file dialogs by
enabling the use_native_dialog
property on the FileDialog node. This must be done on each FileDialog node
used in the project, as there is no project setting to control this behavior
globally.

![Comparison between standard FileDialog (left) and native file dialog (right) on macOS](../../_images/creating_applications_native_file_dialog.png)

Comparison between standard FileDialog (left) and native file dialog (right) on macOS

Note

See the property description
for details on platform support.

Additionally, on macOS, native file dialogs are not supported when game embedding
is enabled in the editor. To test this functionality when running the project,
make sure you disable game embedding by switching to the Game screen,
clicking the rightmost icon in the bar at the top and unchecking
Embed Game on Next Play.

### Creating an icon in the system tray

This is only supported on Windows and macOS.

You can create one or more icons in the system tray (also known as the
notification area) using a StatusIndicator node.
In addition to a tooltip, this node can have a PopupMenu node assigned,
so that a dropdown can be shown when clicking the icon.

StatusIndicator also has a pressed
signal that is emitted when the icon is clicked. Use this to perform an action
without making a dropdown show up, or perform different actions depending on
which mouse button was pressed.

After creating a tray icon, you may also want to implement "minimize on close"
behavior. This means that when the user attempts to close the application using
the window manager X button, it will minimize to the tray instead. To do so,
attach this script to an Autoload
scene with a StatusIndicator as the root node:

```gdscript
extends StatusIndicator
# Disable this behavior when running from the editor with game embedding,
# as it doesn't cooperate well.
var tray_icon_supported = (
        DisplayServer.has_feature(DisplayServer.FEATURE_STATUS_INDICATOR)
        and not Engine.is_embedded_in_editor()
    )
func _ready():
    visible = false
    if tray_icon_supported:
        get_tree().auto_accept_quit = false
        get_window().focus_entered.connect(
                func():
                    # Hide the tray icon when the window gains focus,
                    # which means it was restored from its minimized state.
                    visible = false
            )
        pressed.connect(
                func(_mouse_button, _position):
                    # Restore the application when the tray icon is clicked.
                    get_window().mode = Window.MODE_WINDOWED
            )
func _notification(what):
    if not tray_icon_supported:
        return
    match what:
        NOTIFICATION_WM_CLOSE_REQUEST:
            get_window().mode = Window.MODE_MINIMIZED
            # Show the tray icon.
            visible = true
```

See Handling quit requests for details on overriding the behavior
when the user tries to close the application. This is important to handle
when the user has unsaved changes to avoid data loss.

Note

When multiple StatusIndicator nodes are present, their order in the
system tray is determined by the order in which they are added
to the scene tree.

### Using the global menu

This is only supported on macOS.

On macOS, applications can use the system's global menu bar instead of displaying
a menu bar inside the application window. This is also referred to as a native menu
in Godot.

![Comparison between standard MenuBar (left), MenuBar with native popups (middle), and native menu (right) on macOS](../../_images/creating_applications_native_menu.png)

Comparison between standard MenuBar (left), MenuBar with native popups (middle), and native menu (right) on macOS

Godot supports creating menus through the MenuBar node, which displays
its PopupMenu children as menus. You can enable the global menu
support on a given MenuBar node by enabling its
prefer_global_menu property
in the inspector. On macOS, this will cause the MenuBar node to disappear and take
no space, with its menus being displayed in the system's global menu bar instead.
If this property is disabled, the MenuBar node will display its menus inside the
application window as usual, but native popups are still used when supported by
the operating system.

Note

The app menu (with the project name in bold), as well as the Window and
Help menus are always present on macOS. You should not add these
to the global menu manually.

In Godot 4.6 and later, you can add new items within these menus by
changing the system_menu_id
property on the PopupMenu node. You can choose between Application Menu
(the first menu with the application name in bold), Window Menu,
Help Menu and Dock (shown when right-clicking the icon in the Dock).
Standard menu items that are already present in those menus will be preserved:

![Custom options added to the system Window menu on macOS](../../_images/creating_applications_native_menu_window.png)

Custom options added to the system Window menu on macOS

A project can have multiple MenuBar nodes. If multiple MenuBar nodes have the
Prefer Global Menu property enabled, the menu options will be added at the
index defined by the Start Index property when the MenuBar node is added to the
scene tree. This allows putting context-specific menus at the end of the menu bar,
so that the first menu options stay in place when the additional menu bar is
added or removed.

For more advanced use cases, you can also use the NativeMenu singleton
directly without using the MenuBar node.

Note

Global menu integration is not supported when game embedding
is enabled in the editor. To test this functionality when running the project,
make sure you disable game embedding by switching to the Game screen,
clicking the rightmost icon in the bar at the top and unchecking
Embed Game on Next Play.

### Using client-side decorations

This is only supported on macOS.

Many modern applications use client-side decorations (CSD) instead of relying
on the operating system's window manager to draw the title bar and window borders
(server-side decorations). This allows for a more customizable appearance and
better integration with the application's UI.

Godot currently only supports client-side decorations on macOS. This can be used
by enabling the
display/window/size/extend_to_title
project setting.

![Comparison between standard window decorations (top) and client-side decorations (bottom) on macOS](../../_images/creating_applications_client_side_decoration.png)

Comparison between standard window decorations (top) and client-side decorations (bottom) on macOS

After enabling client-side decorations, the window border will no longer display,
and minimize/maximize/close buttons will show as an overlay to the application.
You need to make sure the application provides enough of a margin at the top for
the buttons to display comfortably, while also displaying the window title using
a Label node or similar.

To conditionally adapt your UI according to whether client-side decorations
are enabled, use DisplayServer.has_feature
and also check the current value of
Window.extend_to_title
(which is what the project setting changes):

```gdscript
func _ready():
    if DisplayServer.has_feature(FEATURE_EXTEND_TO_TITLE) and get_window().extend_to_title:
        # Adjust UI for client-side decorations (a MarginContainer node
        # can be useful here). Also set the window title to be displayed
        # according to the native window title.
        $WindowTitle.visible = true
        $WindowTitle.text = get_window().title
        if OS.is_debug_build():
            $WindowTitle.text += " (DEBUG)"
```

To correctly position the window title, consider using
DisplayServer.window_get_safe_title_margins()
which returns a Vector3 where x is the left margin, y is the right
margin (will increase when the system uses right-to-left typesetting),
and z is the height. Additionally, you can call
DisplayServer.window_set_window_buttons_offset()
to adjust the position of the close/minimize/maximize buttons (usually to
vertically center them).

![Safe title margins when using client-side decorations on macOS](../../_images/creating_applications_client_side_decoration_margins.png)

Safe title margins when using client-side decorations on macOS

Note

On macOS, client-side decorations are not supported when game embedding
is enabled in the editor. To test this functionality when running the project,
make sure you disable game embedding by switching to the Game screen,
clicking the rightmost icon in the bar at the top and unchecking
Embed Game on Next Play.

### Displaying progress status on the taskbar/Dock

This is only supported on Windows and macOS.

It is possible for applications to report a progress status to the operating
system, which can be displayed on the taskbar or Dock icon. This status is
composed of a state (active, paused, error) and a completion percentage.
This can be used to show progress while the user is not focused
on the application.

![Progress reporting in the Dock on macOS](../../_images/creating_applications_progress_reporting.png)

Progress reporting in the Dock on macOS

This is often accomplished by synchronizing a ProgressBar node's
progress with the progress reported to the operating system:

```gdscript
func set_progress(value, indeterminate = false):
    $ProgressBar.value = value
    $ProgressBar.indeterminate = indeterminate
    if $ProgressBar.indeterminate:
        get_window().set_taskbar_progress_state(DisplayServer.PROGRESS_STATE_INDETERMINATE)
    else:
        get_window().set_taskbar_progress_state(DisplayServer.PROGRESS_STATE_NORMAL)
    # The taskbar progress value must be between `0.0` and `1.0`
    # (values outside this range are clamped).
    # ProgressBar provides a `ratio` property that represents its current progress
    # as a value between `0.0` and `1.0`.
    get_window().set_taskbar_progress_value($ProgressBar.ratio)
```

Several progress states are available: no progress (hides the progress bar),
indeterminate, normal, paused, error. Check the class reference for details.

You can also use
Window.request_attention()
to make the window flash in the taskbar (or bounce in the Dock on macOS).
For example, this can be used to attract the user's attention after a
long operation is completed.

Note

Reporting progress is not supported when game embedding is enabled
in the editor. To test this functionality when running the project,
make sure you disable game embedding by switching to the Game
screen, clicking the rightmost icon in the bar at the top and unchecking
Embed Game on Next Play.

### Sending desktop notifications

Godot currently does not have native support for sending desktop notifications.

However, on macOS and Linux, you can use the osascript and notify-send
command line utilities respectively to send desktop notifications:

```gdscript
func send_notification(title, message):
    var app_name = ProjectSettings.get_setting("application/config/name")
    if app_name.is_empty():
        app_name = "Unnamed Project"
    if OS.has_feature("macos") and not OS.is_sandboxed():
        # Note that this will not work if the project is exported in sandbox mode
        # (e.g. for the Mac App Store).
        OS.execute("osascript", [
                "-e",
                'display notification \\"%s\\" with title \\"%s\\" subtitle \\"%s\\"' % [
                    message,
                    app_name,
                    title,
                ]
            ])
    elif OS.has_feature("linuxbsd"):
        OS.execute("notify-send", ["--app-name", app_name, title, message])
func _ready():
    send_notification("Success", "Operation completed successfully.")
```

Unfortunately, there is no equivalent that's available out of the box on
Windows.

### Remembering window position and size across sessions

Godot doesn't have built-in support for remembering window position
and size across sessions, but it can be manually implemented using a script.
A basic example that supports multi-monitor setups would be an
Autoload with this script:

```gdscript
extends Node
# Use a dedicated configuration file for the window state.
# This way, the application's other configuration files are left
# untouched and can be put in version control without unnecessary diffs
# being produced.
const CONFIG_WINDOW_PATH = "user://window.ini"
var config_file = ConfigFile.new()
func _enter_tree():
    config_file.load(CONFIG_WINDOW_PATH)
    # Do not restore previous window state if running from the editor
    # with game embedding enabled.
    if not Engine.is_embedded_in_editor():
        var window_screen = config_file.get_value("main", "screen", -1)
        if window_screen is int:
            get_window().current_screen = window_screen
        var window_mode = config_file.get_value("main", "mode", -1)
        if window_mode is Window.Mode:
            get_window().mode = window_mode
        var window_position = config_file.get_value("main", "position", -1)
        if window_position is Vector2i:
            get_window().position = window_position
        var window_size = config_file.get_value("main", "size", -1)
        if window_size is Vector2i:
            get_window().size = window_size
func _exit_tree():
    # Save the current window state when the application is quit normally.
    # In a real world scenario, it's recommended to also save this information
    # regularly (e.g. with a Timer node), so that the window state can be
    # restored after a crash or when terminated externally.
    config_file.set_value("main", "screen", get_window().current_screen)
    config_file.set_value("main", "mode", get_window().mode)
    config_file.set_value("main", "position", get_window().position)
    config_file.set_value("main", "size", get_window().size)
    config_file.save(CONFIG_WINDOW_PATH)
```

Note

The above example only tracks the main window's position.
In applications that spawn multiple windows, you will need
to save and load each window position's and size separately.

### Hiding the window during the splash screen

For some applications, it may be preferred to hide the splash screen
to draw a custom splash screen with a progress bar instead (or even
no splash screen at all, if the application boots quickly).

Godot lacks native support for hiding the window during the splash screen,
but you can achieve this by using a very small transparent window in the
project settings, then resizing the window and disabling transparency once
the main scene is loaded.

To do so, project settings should be configured as follows:

- application/boot_splash/bg_color
set to a transparent black color (RGBA: 0, 0, 0, 0).
- application/boot_splash/show_image
disabled.
- display/window/size/borderless
enabled.
- display/window/size/no_focus
enabled.
- display/window/size/window_width_override
set to 1.
- display/window/size/window_height_override
set to 1.
- display/window/per_pixel_transparency/allowed
enabled.
- display/window/size/transparent
enabled.
- rendering/viewport/transparent_background
enabled.

This script can be used as an Autoload
to restore original settings once the splash screen is done displaying:

```gdscript
extends Node
func _enter_tree():
    # Wait a frame to be rendered before restoring the window properties.
    # Otherwise, properties will be restored too early and the window border
    # will show up around a transparent window.
    await get_tree().process_frame
    get_viewport().transparent_bg = false
    get_window().transparent = false
    get_window().borderless = false
    get_window().size = Vector2i(1152, 648)
```

### Displaying the application as an overlay

It is possible to display the application window as an overlay that stays
on top of other windows. This can be useful for applications like
widgets or system monitors.

To do so, enable all the following project settings:

- display/window/size/borderless
- display/window/per_pixel_transparency/allowed
- display/window/size/transparent
- rendering/viewport/transparent_background
- display/window/size/always_on_top
- display/window/size/no_focus

This prevents the overlay from receiving keyboard input,
and also hides from the taskbar and task switcher. Mouse input
can still be received by the overlay (see below).
  - This prevents the overlay from receiving keyboard input,
and also hides from the taskbar and task switcher. Mouse input
can still be received by the overlay (see below).

Remember to position and resize the window using scripts,
as a borderless window can generally not be moved by the user.

To allow mouse input to pass through to the background application,
set the mouse_passthrough
property to true on the Window that is being drawn as an overlay.
You can also define a polygon in
mouse_passthrough_polygon,
so that certain areas can still intercept mouse input on the overlay.

Additionally, you may want to set the
exclude_from_capture
property to true to prevent the overlay from appearing in screenshots or recordings.
This hint is implemented on Windows and macOS only, and it is on a best-effort
basis, so it should not be used as an absolute security measure or DRM.

Note

Displaying as an overlay is not supported when game embedding
is enabled in the editor. To test this functionality
when running the project, make sure you disable game embedding by
switching to the Game screen, clicking the rightmost icon
in the bar at the top and unchecking Embed Game on Next Play.

Additionally, keep in mind overlays cannot be shown on top
of another application if the application in question uses
exclusive fullscreen. Borderless fullscreen must be used
instead for overlays to be visible.

There are also known issues [https://github.com/godotengine/godot/issues/76167]
with transparent window display on Windows with hybrid GPU setups
(such as NVIDIA Optimus). Switching renderers may
help resolve the issue.

On Linux with X11, transparency will not work if the user
has disabled compositing in the window manager settings.

### Scaling to hiDPI displays

Modern displays vary a lot in terms of pixel density, which means
a different scaling factor is often needed to ensure UI elements
are readable. The scaling factor can also be provided as a manual
adjustment for the user, so that the application remains comfortable
to use.

Godot's multiple resolutions support is well-suited
to scaling applications when configured correctly. Follow the
instructions in the
non-game application section of the Multiple resolutions documentation.

Note

Godot currently only supports reading the screen scale factor
from the OS settings on macOS, Android, and Linux (Wayland only).
On Linux (X11) and Windows, you will need to provide a manual
scaling option for the user to adjust the UI scale as needed.

### Screen reader integration

Screen readers allow visually impaired people to use an application
by reading out the UI elements and providing navigation controls.
Braille displays are another approach that also rely on accessibility
information to function properly.

Godot automatically enables screen reader support if a screen reader
is detected as running. This can be configured in the Project Settings
using accessibility/general/accessibility_support
to disable it in situations where it is not desired. It can also be
forcibly enabled, which is useful when using accessibility debugging
tools that are not recognized as screen readers by Godot.

Godot uses the AccessKit [https://accesskit.dev/] library
for screen reader integration.

Tip

Since screen reader support uses the screen reader application itself
to play audio (rather than the Godot project), it will work
even if the audio driver is set to Dummy in the project settings
as described below.

It's strongly recommended to test your application with popular screen
readers on your target platforms to ensure a good user experience for
visually impaired users. Examples include
NVDA [https://www.nvaccess.org/download/] on Windows,
VoiceOver [https://www.apple.com/accessibility/features/?vision]
on macOS, and Orca [https://help.gnome.org/orca/] on Linux.

To get screen reader support to a good level of usability, significant
amounts of work are required. You need to define accessibility labels
using the Control.accessibility_name
and Control.accessibility_description
properties, and ensure the UI flows in a logical order when read by a screen reader.

See also

See also Text to speech for text-to-speech functionality
that is separate from screen readers.

## Recommended project settings

### Desktop integration

To allow the application to better integrate with the desktop environment,
you can set these project settings as follows:

- Enable application/config/use_custom_user_dir
and set application/config/custom_user_dir_name
to a suitable name for your application. This ensures user settings and
files are stored in a dedicated folder instead of the
default Godot folder.
By convention, it's a good idea to use normal case on Windows
(e.g. Application Name) and kebab-case (e.g. application-name)
on macOS and Linux.
- Configure native icons that match the operating system's design guidelines
using application/config/windows_native_icon
(in ICO format) and
application/config/macos_native_icon
(in ICNS format). By default, Godot will automatically generate native icons
based on the project icon, but this is not always optimal.

On Windows, using a manually designed ICO file allows you to use different
icons for different resolutions. This can be used to create a special design
at lower resolutions for better readability.
macOS has app icon guidelines [https://developer.apple.com/design/human-interface-guidelines/app-icons/]
that differ significantly from other platforms.
Using a tailored native icon design ensures the application better fits in
its desktop environment.
  - On Windows, using a manually designed ICO file allows you to use different
icons for different resolutions. This can be used to create a special design
at lower resolutions for better readability.
  - macOS has app icon guidelines [https://developer.apple.com/design/human-interface-guidelines/app-icons/]
that differ significantly from other platforms.
Using a tailored native icon design ensures the application better fits in
its desktop environment.

- Disable
display/window/subwindows/embed_subwindows,
so that additional windows use the operating system theming and are
seen as native operating system windows.

### Performance

Here are some project settings you can use to reduce CPU, GPU, and memory utilization:

- Use the Compatibility renderer if you don't need features that are exclusive
to Forward+ or Mobile. The Compatibility renderer has lower hardware requirements
and generally launches faster, which makes it a better option for applications.
Creating new windows is also faster with this renderer.
- Enable application/run/low_processor_mode
to decrease CPU and GPU usage. This makes the project only render a frame
if something on screen has changed.

Note that in certain cases, the project
has to redraw continuously (e.g. if an animation or shader using TIME
is visible). This will result in significant power draw if done for
a long time, which leads to reduced battery life and increased fan noise.
To troubleshoot situations where the project redraws continuously,
you can enable Debug > Debug Canvas Item Redraws at the top of
the editor, then run the project. Areas that are redrawn will be highlighted
in red for a second. The highlighting color and duration can be adjusted
using the debug/canvas_items/debug_redraw_time
and debug/canvas_items/debug_redraw_color
project settings.
The maximum framerate at which the application can draw is determined by
application/run/low_processor_mode_sleep_usec.
This value is expressed in microseconds per frame, so the maximum FPS
can be obtained using the formula 1000000.0 / sleep_usec. By default,
this is set to 6900, which corresponds to a maximum of approximately
145 FPS. You can increase this value to further reduce CPU and GPU usage,
at the cost of a less smooth experience.
  - Note that in certain cases, the project
has to redraw continuously (e.g. if an animation or shader using TIME
is visible). This will result in significant power draw if done for
a long time, which leads to reduced battery life and increased fan noise.
To troubleshoot situations where the project redraws continuously,
you can enable Debug > Debug Canvas Item Redraws at the top of
the editor, then run the project. Areas that are redrawn will be highlighted
in red for a second. The highlighting color and duration can be adjusted
using the debug/canvas_items/debug_redraw_time
and debug/canvas_items/debug_redraw_color
project settings.
  - The maximum framerate at which the application can draw is determined by
application/run/low_processor_mode_sleep_usec.
This value is expressed in microseconds per frame, so the maximum FPS
can be obtained using the formula 1000000.0 / sleep_usec. By default,
this is set to 6900, which corresponds to a maximum of approximately
145 FPS. You can increase this value to further reduce CPU and GPU usage,
at the cost of a less smooth experience.

- Disable display/window/energy_saving/keep_screen_on,
so that the screen can turn off according to the operating system's power
settings when the application is idle. This behavior is normally not desired
in a game (e.g. when watching cutscenes), but in applications, we want the
screen to turn off to save power when the user is not actively using the application.
- Set audio/driver/driver to Dummy (case-sensitive)
if your application does not require audio output or input. This prevents the audio
server from starting, which saves some CPU and memory resources. This also
prevents the application from showing up in the list of applications playing
audio in the operating system's audio mixer. On macOS, this also ensures the
application does not prevent the device from sleeping.
- Set physics/2d/physics_engine
and physics/3d/physics_engine to
Dummy if your application does not require physics simulation (including
object picking). This prevents the physics servers from starting,
which saves CPU and memory resources. This also allows the
engine compilation configuration editor
to automatically detect the fact that the project doesn't use physics.
- Consider setting display/window/vsync/vsync_mode
to Disabled to reduce input lag. This is particularly helpful in
latency-sensitive projects such as drawing applications.
This may increase power usage and cause screen tearing, so it's recommended
to provide an option for the user to toggle V-Sync as needed.

Check out Material Maker [https://github.com/RodZill4/material-maker] and
Pixelorama [https://github.com/Orama-Interactive/Pixelorama] for examples of
open source applications made with Godot.

### Mobile

When designing an application for mobile platforms, there are several settings
you can enable to improve usability:

Android:

- Enable input_devices/pointing/android/enable_long_press_as_right_click
to allow users to perform right-click actions using a long press gesture.
- Enable input_devices/pointing/android/enable_pan_and_scale_gestures
to allow users to pan and zoom using touch gestures. This will emulate
InputEventPanGesture and InputEventMagnifyGesture
events, which can be handled in your project's code and are normally
emitted by laptop trackpads.
- Disable Screen > Immersive Mode in the Android export preset
to show the system status and navigation bars while the application is active.
Additionally, enable Screen > Edge to Edge to make status bars and
navigation icons translucent and draw on top of the application. If you do so,
make sure your application leaves enough space available for the status bar
and navigation icons. You can use
DisplayServer.get_display_safe_area
and DisplayServer.get_display_cutouts
to query the area in which your application can safely draw.

iOS:

- Disable display/window/ios/hide_home_indicator
to show the home indicator on top of the application.
- Disable display/window/ios/hide_status_bar
to keep the status bar visible when the application is active.
- Disable display/window/ios/suppress_ui_gesture
to allow UI gestures to work immediately, without requiring them
to be done twice.

## Adding unit tests

In an application, there is often more value in having
a unit testing [https://en.wikipedia.org/wiki/Unit_testing]
setup compared to a game. This can be used to catch regressions
in an automated manner, which tends to be easier to do in an
application scenario where logic can be cleanly separated.

GDScript does not feature an integrated unit testing framework,
but several plugins for unit testing maintained by the community exist:

- Gut [https://github.com/bitwes/Gut]
- GdUnit4 [https://github.com/godot-gdunit-labs/gdUnit4] (also supports C#)

With C# and GDExtension (C++, Rust, etc.), you can use standard testing frameworks
such as NUnit or doctest [https://github.com/doctest/doctest].

## Optimizing distribution size

Since non-game applications generally avoid using large parts of the engine,
such as audio or 3D functionality, you can compile an optimized export template
to reduce its file size. This will also improve startup times,
especially on the web platform where binary size is directly linked to
initialization speeds.

The size reduction is often significant (relative to the project's size),
since applications contain fewer large assets compared to games.
See Optimizing a build for size for more information on how to do this.

## Creating a single-executable distribution

By default, Godot creates a PCK file containing the project data next to the
executable. This means that if the executable is moved without moving the PCK
file at the same time, the application will not run. This is not ideal for
applications, which are increasingly being distributed as a single executable
file.

To make the application entirely self-contained to a single executable, you can
enable Embed PCK in the export preset options. This will embed the PCK data
within the executable, so that the application can be moved around without
breaking. This also makes it possible to run the application directly from a ZIP
archive without having to extract it first.

Note

PCK embedding has a size limitation depending on the platform. Very large
applications (several GBs) may not be able to use this feature on all platforms.
Check the export documentation for the target platform for more details.

## Creating portable applications

An application is called portable when it can be run without installation, and
when its configuration is entirely self-contained to the folder it was extracted
to. This allows placing the application files on an USB drive or similar, and
running it on different machines without having to go through an installation
process.

The Godot editor's own self-contained mode
currently can't be used within projects. However, you can still choose to save
your own configuration files to the folder containing the executable as follows:

```gdscript
var config_path = OS.get_executable_path().get_base_dir().path_join("config.ini")
# Then use `config_path` to save/load configuration files using ConfigFile or similar.
```

You may want to make portable mode optional as it's not always desired.
Typically, this is performed by detecting the presence of a specific file in the
executable's folder (e.g. a file named portable.txt), and only using the
executable's folder for configuration if that file is present.

Warning

Remember that this will only work if the application is extracted to a
writable location. This will result in permission errors if the executable
is run from a read-only location, such as C:\Program Files on Windows.

## Creating installers

While games are typically installed through launchers such as Steam or downloaded
as a ZIP, applications are often distributed as installers for better desktop
integration. The installer can perform actions like adding shortcuts to the
Start Menu or desktop, setting up file associations, and more. Installers
can also be run automatically through the command line, which makes them
more desirable for corporate environments.

Godot does not have built-in support for creating installers for exported projects.
However, it is still possible to create your own installers using third-party tools.

Here is a non-exhaustive list of tools that can be used to create installers:

- Windows: Inno Setup [https://jrsoftware.org/isinfo.php],
NSIS [https://nsis.sourceforge.io/Main_Page]

If you have a code signing certificate, remember to sign both
the installer and project executable. To do so,
sign the exported project executable,
create the installer containing the exported project, then manually
sign the installer that you just created.
  - If you have a code signing certificate, remember to sign both
the installer and project executable. To do so,
sign the exported project executable,
create the installer containing the exported project, then manually
sign the installer that you just created.

- macOS: create-dmg [https://github.com/create-dmg/create-dmg]
- Linux: Flatpak [https://docs.flatpak.org/en/latest/first-build.html]

There is a Godot BaseApp [https://github.com/flathub/org.godotengine.Godot.BaseApp]
that can be used as a base for creating Flatpak packages for Godot projects.
See the Pixelorama Flatpak [https://github.com/flathub/com.orama_interactive.Pixelorama]
for an example Flatpak that makes use of this BaseApp.
  - There is a Godot BaseApp [https://github.com/flathub/org.godotengine.Godot.BaseApp]
that can be used as a base for creating Flatpak packages for Godot projects.
See the Pixelorama Flatpak [https://github.com/flathub/com.orama_interactive.Pixelorama]
for an example Flatpak that makes use of this BaseApp.

## Resources

These pages cover tasks commonly performed in non-game applications:

- Runtime file loading and saving
- Making HTTP requests
- ConfigFile (used to save user preferences)
# XR

This section of the manual covers everything related to XR (
Virtual Reality and Augmented Reality).

- XR Terminology

## Basic Tutorial

- Setting up XR
- Deploying to Android
- A better XR start script
- AR / Passthrough
- Where to go from here

## Advanced topics

- OpenXR Settings
- The XR action map
- Room scale in XR
- XR full screen effects
- OpenXR composition layers
- OpenXR hand tracking
- OpenXR body tracking
- OpenXR Render Models
- OpenXR spatial entities

## Godot XR Tools

- Introducing XR tools
- Basic XR Locomotion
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
