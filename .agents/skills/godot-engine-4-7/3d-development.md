# 3D

- Introduction to 3D
- Using 3D transforms
- Procedural geometry
- 3D text

## Rendering

- 3D rendering limitations
- Standard Material 3D and ORM Material 3D
- 3D lights and shadows
- Using decals
- Physical light and camera units
- Particle systems (3D)
- High dynamic range lighting
- Global illumination
- Environment and post-processing
- Volumetric fog and fog volumes
- 3D antialiasing

## Optimization

- Using MultiMeshInstance3D
- Mesh level of detail (LOD)
- Visibility ranges (HLOD)
- Occlusion culling
- Resolution scaling
- Variable rate shading

## Tools

- Prototyping levels with CSG
- Using GridMaps
- Third-person camera with spring arm
# Introduction to 3D

Creating a 3D game can be challenging. That extra Z coordinate makes
many of the common techniques that helped to make 2D games simpler no
longer work. To aid in this transition, it is worth mentioning that
Godot uses similar APIs for 2D and 3D. Most nodes are the same and
are present in both 2D and 3D versions. In fact, it is worth checking
the 3D platformer tutorial, or the 3D kinematic character tutorials,
which are almost identical to their 2D counterparts.

![An example 3D game demo created using Godot](../../_images/godot-tps-demo.png)

Godot Third Person Shooter (TPS) Demo, available on the
Github repository [https://github.com/godotengine/tps-demo] or the
Asset Library.

In 3D, math is a little more complex than in 2D. For an introduction to the
relevant math written for game developers, not mathemeticians or engineers,
check out Vector math and Using 3D transforms.

## 3D workspace

Editing 3D scenes is done in the 3D workspace. This workspace can be selected
manually, but it will be automatically selected when a Node3D node is
selected.

![../../_images/tuto_3d3.png](../../_images/tuto_3d3.png)

Similar to 2D, the tabs below the workspace selector are used to change between
currently opened scenes or create a new one using the plus (+) button. The left and
right docks should be familiar from editor introduction.

Below the scene selector, the main toolbar is visible, and beneath the main toolbar
is the 3D viewport.

### Main toolbar

Some buttons in the main toolbar are the same as those in the 2D workspace. A brief explanation
is given with the shortcut if the mouse cursor is hovered over a button for one second.
Some buttons may have additional functionality if another keypress is performed. A recap
of main functionality of each button with its default shortcut is provided below from
left to right:

![../../_images/3d_toolbar.png](../../_images/3d_toolbar.png)

- Transform Mode (Q): Enables a combined move + rotation mode for the selected nodes.
- Move Mode (W): Enables move (or translate) mode for the selected nodes.
See Space and manipulation gizmos for more details.
- Rotate Mode (E): Enables rotation mode for the selected nodes. See
Space and manipulation gizmos for more details.
- Scale Mode (R): Enables scaling and displays scaling gizmos in different
axes for the selected nodes. See Space and manipulation gizmos
for more details.
- Select Mode (Q): Allows selection of nodes in the viewport. Left clicking
on a node to select one. Left clicking and dragging a rectangle selects all
nodes within the rectangle's boundaries, once released.
Holding Shift while selecting adds more nodes to the selection.
Clicking on a selected node while holding Shift deselects the node.
In this mode, you can use the gizmos to perform movement or rotation.
- Show the list of selectable nodes at the clicked position: As the description suggests,
this provides a list of selectable nodes at the clicked position as a context menu,
if there is more than one node in the clicked area.
- Lock (Ctrl + L) the selected nodes, preventing selection and movement in the viewport.
Clicking the button again (or using Ctrl + Shift + L) unlocks the selected nodes.
Locked nodes can only be selected in the scene tree.
They can easily be identified with a padlock next to their node names in the scene tree.
Clicking on this padlock also unlocks the nodes.
- Group selected nodes (Ctrl + G). This allows selection of the root node if
any of the children are selected.
Using Ctrl + G ungroups them. Additionally, clicking the ungroup button in
the scene tree performs the same action.
- Ruler Mode (M): When enabled you can click and drag to measure distance in the scene
in meters.
- Use Local Space (T): If enabled, gizmos of a node are drawn using the current node's
rotation angle instead of the global viewport axes.
- Use Snap (Y): If enabled, movement, and rotation snap to grid. Snapping can also
temporarily be activated using Ctrl while performing the action.
The settings for changing snap options are explained below.
- Use Trackball (U): When enabled, dragging the center of a node (represented by a
subtle ray disc highlight) will rotate the node like a physical trackball.
- Preserve Children Transform (P): When enabled, transforming a node will preserve the
global transform of its children.
- Toggle preview sunlight: If no DirectionalLight3D exist in the scene, a preview
of sunlight can be used as a light source. See
Preview environment and light for more details.
- Toggle preview environment: If no WorldEnvironment exists in the scene, a preview of the
environment can be used as a placeholder. See
Preview environment and light for more details.
- Edit Sun and Environment Settings (three dots): Opens the menu to configure preview
sunlight and environment settings. See Preview environment and light
for more details.
- Transform menu: It has three options:

Snap Object to Floor: Snaps an object to a solid floor.
Transform Dialog: Opens a dialog to adjust transform parameters (translate, rotate, scale,
and transform) manually.
Snap Settings: Allows you to change transform, rotate snap (in degrees), and scale snap
(in percent) settings.
- View menu: Controls the view options and enables additional viewports:

![../../_images/tuto_3d6.png](../../_images/tuto_3d6.png)

In this menu, you can also show/hide grids, which are set to 1x1 meter by default,
and the origin, where the blue, green, and red axis lines intersect.
Moreover, specific types of gizmos can be toggled in this menu.

![../../_images/tuto_3d6_2.png](../../_images/tuto_3d6_2.png)

An open eye means that the gizmo is visible, a closed eye means it is hidden.
A half-open eye means that it is also visible through opaque surfaces.

Clicking on Settings in this view menu opens a window to change the
Vertical Field of View (VFOV) parameter
(in degrees), Z-Near, and Z-Far values.

Next to the View menu, additional buttons may be visible. In the toolbar image
at the beginning of this chapter, an additional Mesh button appears because a
MeshInstance3D is selected. This menu provides some quick actions or tools to
work on a specific node or selection.

### View menu of viewport

Below the Select tool, in the 3D viewport, clicking on the three dots opens the
View menu for the viewport.
Hiding all shown gizmos in the editor's 3D view can also be performed through
this menu:

![../../_images/tuto_3d6_1.png](../../_images/tuto_3d6_1.png)

This menu also displays the current view type and enables quick adjustment of the
viewport's viewing angle. Additionally, it offers options to modify the appearance of
nodes within the viewport.

### Coordinate system

Godot uses the metric [https://en.wikipedia.org/wiki/Metric_system]
system for everything in 3D, with 1 unit being equal to 1 meter.
Physics and other areas are tuned for this scale. Therefore, attempting to use a
different scale is usually a bad idea (unless you know what you are doing).

When working with 3D assets, it's always best to work in the correct scale (set
the unit to metric in your 3D modeling software). Godot allows scaling
post-import and, while this works in most cases, in rare situations it may
introduce floating-point precision issues (and thus, glitches or artifacts) in
delicate areas such as rendering or physics. Make sure your artists always work
in the right scale!

The Y coordinate is used for "up". As for the horizontal X/Z axes, Godot uses a
right-handed coordinate system. This means that for most objects that need
alignment (such as lights or cameras), the Z axis is used as a "pointing
towards" direction. This convention roughly means that:

- X is sides
- Y is up/down
- Z is front/back

See this chart for comparison with other 3D software:

![3D coordinate systems comparison chart](../../_images/introduction_to_3d_coordinate_systems.png)

Image by Freya Holmér [https://twitter.com/FreyaHolmer]

### Space and manipulation gizmos

Moving, rotating, and scaling objects in the 3D view is done through the
manipulator gizmos.
Each axis is represented by a color: Red, Green, Blue represent X, Y, Z
respectively. This convention applies to the grid and other gizmos too
(and also to the shader language, ordering of components for
Vector3, Color, etc.).

![../../_images/tuto_3d5.png](../../_images/tuto_3d5.png)

Some useful keybindings:

- To snap placement or rotation, press Ctrl while moving, scaling,
or rotating.
- To center the view on the selected object, press F.

In the viewport, the arrows can be clicked and held to move the object on an axis.
The arcs can be clicked and held to rotate the object.
To lock one axis and move the object freely in the other two axes, the colored rectangles
can be clicked, held, and dragged.

If the transform mode is changed from Select Mode to Scale Mode, the arrows will be
replaced by cubes, which can be dragged to scale an object as if the object is being moved.

### Navigating the 3D environment

In 3D environments, it is often important to adjust the viewpoint or angle
from which you are viewing the scene.
In Godot, navigating the 3D environment in the viewport (or spatial editor)
can be done in multiple ways.

The default 3D scene navigation controls are similar to Blender (aiming to
have some sort of consistency in the free software pipeline), but
options are included to customize mouse buttons and behavior to be
similar to other tools in the Editor Settings. To change the controls
to Maya or Modo controls, you can navigate to Editor Settings > Editors > 3D.
Then, under Navigation, search for Navigation Scheme.

![../../_images/tuto_3d4.png](../../_images/tuto_3d4.png)

Using the default settings, the following shortcuts control how one can
navigate in the viewport:

Pressing the middle mouse button and dragging the mouse allows you to orbit around
the center of what is on the screen.

It is also possible to left-click and hold the manipulator gizmo located
on the top right of the viewport to orbit around the center:

![../../_images/tuto_3d_gizmo.png](../../_images/tuto_3d_gizmo.png)

Left-clicking on one of the colored circles will set the view to the chosen
orthogonal and the viewport's view menu will be updated accordingly.

![../../_images/tuto_3d_updated_view_menu.png](../../_images/tuto_3d_updated_view_menu.png)

If the Perspective view is enabled on the viewport (can be seen on the viewport's View menu,
not the View menu on the main toolbar), holding down the right mouse button on the viewport
or pressing Shift + F switches to "free-look" mode.
In this mode you can move the mouse to look around, use the W A
S D keys to fly around the view, E to go up, and Q to
go down. To disable this mode, release the right mouse button or press
Shift + F again.

In the free-look mode, you can temporarily increase the flying
speed using Shift or decrease it using Alt. To change and keep the
speed modifier use mouse wheel up or mouse wheel down, to increase or
decrease it, respectively.

In orthogonal mode, holding the right mouse button will pan the view instead.
Use Keypad 5 to toggle between perspective and orthogonal view.

### Using Blender-style transform shortcuts

Since Godot 4.2, you can enable Blender-style shortcuts for translating,
rotating and scaling nodes. In Blender, these shortcuts are:

- G for translating
- R for rotating
- S for scaling

After pressing a shortcut key while focusing on the 3D editor viewport,
move the mouse or enter a number to move the selected node(s) by the
specified amount in 3D units. You can constrain movement to a specific
axis by specifying the axis as a letter, then the distance (if entering a
value with the keyboard).

For instance, to move the selection upwards by 2.5 units, enter the
following sequence in order (Y+ is upwards in Godot):

G-Y-2-.-5-Enter

To use Blender-style transform shortcuts in Godot, go to the Editor Settings'
Shortcuts tab, then in the Spatial Editor section:

- Bind Begin Translate Transformation to G.
- Bind Begin Rotate Transformation to R.
- Bind Begin Scale Transformation to S.
- Finally, unbind Scale Mode so that its shortcut won't conflict with
Begin Rotate Transformation.

## Node3D node

Node2D is the base node for 2D.
Control is the base node for everything GUI.
Following this reasoning, the 3D engine uses the Node3D
node for everything 3D.

![../../_images/tuto_3d1.png](../../_images/tuto_3d1.png)

Node3Ds have a local transform, which is relative to the parent
node (as long as the parent node is also of or inherits from the type
Node3D). This transform can be accessed as a 3×4
Transform3D, or as 3 Vector3
members representing location, Euler rotation (X, Y and Z angles) and
scale.

![../../_images/tuto_3d2.png](../../_images/tuto_3d2.png)

## 3D content

Unlike 2D, where loading image content and drawing is straightforward, 3D is a
little more difficult. The content needs to be created with special 3D tools
(also called Digital Content Creation tools, or DCCs) and exported to an
exchange file format to be imported in Godot. This is required since 3D formats
are not as standardized as images.

### Manually authored models (using 3D modeling software)

It is possible to import 3D models in Godot created in external tools.
Depending on the format, you can import entire scenes (exactly as they look in
the 3D modeling software), including animation, skeletal rigs, blend shapes, or
as simple resources.

See also

See Importing 3D scenes for more on importing.

### Generated geometry

It is possible to create custom geometry by using the
ArrayMesh resource directly. Simply create your arrays
and use the ArrayMesh.add_surface_from_arrays()
function. A helper class is also available, SurfaceTool,
which provides a more straightforward API and helpers for indexing,
generating normals, tangents, etc.

In any case, this method is meant for generating static geometry (models
that will not be updated often), as creating vertex arrays and
submitting them to the 3D API has a significant performance cost.

Note

To learn about prototyping inside Godot or using external tools, see
Prototyping levels with CSG.

### Immediate geometry

If, instead, you need to generate simple geometry that will be updated often,
Godot provides a special ImmediateMesh resource
that can be used in a MeshInstance3D node.
This provides an OpenGL 1.x-style immediate-mode API to create points, lines,
triangles, etc.

### 2D in 3D

While Godot packs a powerful 2D engine, many types of games use 2D in a
3D environment. By using a fixed camera (either orthogonal or
perspective) that does not rotate, nodes such as
Sprite3D and
AnimatedSprite3D
can be used to create 2D games that take advantage of mixing with 3D
backgrounds, more realistic parallax, lighting/shadow effects, etc.

The disadvantage is, of course, that added complexity and reduced
performance in comparison to plain 2D, as well as the lack of reference
of working in pixels.

## Environment

Besides editing a scene, it is often common to edit the environment.
Godot provides a WorldEnvironment
node that allows changing the background color, mode (as in, put a
skybox), and applying several types of built-in post-processing effects.
Environments can also be overridden in the Camera.

### Preview environment and light

By default, any 3D scene that doesn't have a WorldEnvironment
node, or a DirectionalLight3D, will have
a preview turned on for what it's missing to light the scene.

The preview light and environment will only be visible in the scene while
in the editor. If you run the scene or export the project they will not
affect the scene.

The preview light and environment can be turned on or off from the top menu
by clicking on their respective icon.

![../../_images/tuto_3d8.png](../../_images/tuto_3d8.png)

The three dots dropdown menu next to those icons can be used to adjust the properties
of the preview environment and light if they are enabled.

![../../_images/tuto_3d9.png](../../_images/tuto_3d9.png)

The same preview sun and environment is used for every scene in the same project,
So only make adjustments that would apply to all of the scenes you will need a preview
light and environment for.

### Cameras

No matter how many objects are placed in the 3D space, nothing will be
displayed unless a Camera3D is
also added to the scene. Cameras can work in either orthogonal or
perspective projections:

![../../_images/tuto_3d10.png](../../_images/tuto_3d10.png)

Cameras are associated with (and only display to) a parent or grandparent
viewport. Since the root of the scene tree is a viewport, cameras will
display on it by default, but if sub-viewports (either as render target
or picture-in-picture) are desired, they need their own children cameras
to display.

![../../_images/tuto_3d11.png](../../_images/tuto_3d11.png)

When dealing with multiple cameras, the following rules are enforced for
each viewport:

- If no cameras are present in the scene tree, the first one that
enters it will become the active camera. Further cameras entering the
scene will be ignored (unless they are set as current).
- If a camera has the "current" property set, it will be used
regardless of any other camera in the scene. If the property is set,
it will become active, replacing the previous camera.
- If an active camera leaves the scene tree, the first camera in
tree-order will take its place.

### Lights

The background environment emits some ambient light which appears on surfaces.
Still, without any light sources placed in the scene, the scene will appear
quite dark unless the background environment is very bright.

Most outdoor scenes have a directional light (the sun or moon), while indoor
scenes typically have several positional lights (lamps, torches, …).
See 3D lights and shadows for more information on setting up lights in Godot.
# Using 3D transforms

## Introduction

If you have never made 3D games before, working with rotations in three dimensions can be confusing at first.
Coming from 2D, the natural way of thinking is along the lines of "Oh, it's just like rotating in 2D, except now rotations happen in X, Y and Z".

At first, this seems easy. For simple games, this way of thinking may even be enough. Unfortunately, it's often incorrect.

Angles in three dimensions are most commonly referred to as "Euler Angles".

![../../_images/transforms_euler.png](../../_images/transforms_euler.png)

Euler angles were introduced by mathematician Leonhard Euler in the early 1700s.

![../../_images/transforms_euler_himself.png](../../_images/transforms_euler_himself.png)

This way of representing 3D rotations was groundbreaking at the time, but it has several shortcomings when used in game development (which is to be expected from a guy with a funny
hat).
The idea of this document is to explain why, as well as outlining best practices for dealing with transforms when programming 3D games.

## Problems of Euler angles

While it may seem intuitive that each axis has a rotation, the truth is that it's just not practical.

### Axis order

The main reason for this is that there isn't a unique way to construct an orientation from the angles. There isn't a standard mathematical function that
takes all the angles together and produces an actual 3D rotation. The only way an orientation can be produced from angles is to rotate the object angle
by angle, in an arbitrary order.

This could be done by first rotating in X, then Y and then in Z. Alternatively, you could first rotate in Y, then in Z and finally in X. Anything works,
but depending on the order, the final orientation of the object will not necessarily be the same. Indeed, this means that there are several ways to construct an orientation
from 3 different angles, depending on the order of the rotations.

Following is a visualization of rotation axes (in X, Y, Z order) in a gimbal (from Wikipedia). As you can see, the orientation of each axis depends on the rotation of the previous one:

![../../_images/transforms_gimbal.gif](../../_images/transforms_gimbal.gif)

You may be wondering how this affects you. Let's look at a practical example:

Imagine you are working on a first-person controller (e.g. an FPS game). Moving the mouse left and right controls your view angle parallel to the ground, while moving it up and down moves the player's view up and down.

In this case to achieve the desired effect, rotation must be applied first in the Y axis ("up" in this case, since Godot uses a "Y-Up" orientation), followed by rotation in the X axis.

![../../_images/transforms_rotate1.gif](../../_images/transforms_rotate1.gif)

If we were to apply rotation in the X axis first, and then in Y, the effect would be undesired:

![../../_images/transforms_rotate2.gif](../../_images/transforms_rotate2.gif)

Depending on the type of game or effect desired, the order in which you want axis rotations to be applied may differ. Therefore, applying rotations in X, Y, and Z is not enough: you also need a rotation order.

### Interpolation

Another problem with using Euler angles is interpolation. Imagine you want to transition between two different camera or enemy positions (including rotations). One logical way to approach this is to interpolate the angles from one position to the next. One would expect it to look like this:

![../../_images/transforms_interpolate1.gif](../../_images/transforms_interpolate1.gif)

But this does not always have the expected effect when using angles:

![../../_images/transforms_interpolate2.gif](../../_images/transforms_interpolate2.gif)

The camera actually rotated the opposite direction!

There are a few reasons this may happen:

- Rotations don't map linearly to orientation, so interpolating them does not always result in the shortest path (i.e., to go from 270 to 0 degrees is not the same as going from 270 to 360, even though the angles are equivalent).
- Gimbal lock is at play (first and last rotated axis align, so a degree of freedom is lost). See Wikipedia's page on Gimbal Lock [https://en.wikipedia.org/wiki/Gimbal_lock] for a detailed explanation of this problem.

### Say no to Euler angles

The result of all this is that you should not use the rotation property of Node3D nodes in Godot for games. It's there to be used mainly in the editor, for coherence with the 2D engine, and for simple rotations (generally just one axis, or even two in limited cases). As much as you may be tempted, don't use it.

Instead, there is a better way to solve your rotation problems.

## Introducing transforms

Godot uses the Transform3D datatype for orientations. Each Node3D node contains a transform property which is relative to the parent's transform, if the parent is a Node3D-derived type.

It is also possible to access the world coordinate transform via the global_transform property.

A transform has a Basis (transform.basis sub-property), which consists of three Vector3 vectors. These are accessed via the transform.basis property and can be accessed directly by transform.basis.x, transform.basis.y, and transform.basis.z. Each vector points in the direction its axis has been rotated, so they effectively describe the node's total rotation. The scale (as long as it's uniform) can also be inferred from the length of the axes. A basis can also be interpreted as a 3x3 matrix and used as transform.basis[x][y].

A default basis (unmodified) is akin to:

```
var basis = Basis()
# Contains the following default values:
basis.x = Vector3(1, 0, 0) # Vector pointing along the X axis
basis.y = Vector3(0, 1, 0) # Vector pointing along the Y axis
basis.z = Vector3(0, 0, 1) # Vector pointing along the Z axis
```

```
// Due to technical limitations on structs in C# the default
// constructor will contain zero values for all fields.
var defaultBasis = new Basis();
GD.Print(defaultBasis); // prints: ((0, 0, 0), (0, 0, 0), (0, 0, 0))
// Instead we can use the Identity property.
var identityBasis = Basis.Identity;
GD.Print(identityBasis.X); // prints: (1, 0, 0)
GD.Print(identityBasis.Y); // prints: (0, 1, 0)
GD.Print(identityBasis.Z); // prints: (0, 0, 1)
// The Identity basis is equivalent to:
var basis = new Basis(Vector3.Right, Vector3.Up, Vector3.Back);
GD.Print(basis); // prints: ((1, 0, 0), (0, 1, 0), (0, 0, 1))
```

This is also an analog of a 3x3 identity matrix.

Following the OpenGL convention, X is the Right axis, Y is the Up axis and Z is the Forward axis.

Together with the basis, a transform also has an origin. This is a Vector3 specifying how far away from the actual origin (0, 0, 0) this transform is. Combining the basis with the origin, a transform efficiently represents a unique translation, rotation, and scale in space.

![../../_images/transforms_camera.png](../../_images/transforms_camera.png)

One way to visualize a transform is to look at an object's 3D gizmo while in "local space" mode.

![../../_images/transforms_local_space.png](../../_images/transforms_local_space.png)

The gizmo's arrows show the X, Y, and Z axes (in red, green, and blue respectively) of the basis, while the gizmo's center is at the object's origin.

![../../_images/transforms_gizmo.png](../../_images/transforms_gizmo.png)

For more information on the mathematics of vectors and transforms, please read the Vector math tutorials.

### Manipulating transforms

Of course, transforms are not as straightforward to manipulate as angles and have problems of their own.

It is possible to rotate a transform, either by multiplying its basis by another (this is called accumulation), or by using the rotation methods.

```
var axis = Vector3(1, 0, 0) # Or Vector3.RIGHT
var rotation_amount = 0.1
# Rotate the transform around the X axis by 0.1 radians.
transform.basis = Basis(axis, rotation_amount) * transform.basis
# shortened
transform.basis = transform.basis.rotated(axis, rotation_amount)
```

```
Transform3D transform = Transform;
Vector3 axis = new Vector3(1, 0, 0); // Or Vector3.Right
float rotationAmount = 0.1f;
// Rotate the transform around the X axis by 0.1 radians.
transform.Basis = new Basis(axis, rotationAmount) * transform.Basis;
// shortened
transform.Basis = transform.Basis.Rotated(axis, rotationAmount);
Transform = transform;
```

A method in Node3D simplifies this:

```
# Rotate the transform around the X axis by 0.1 radians.
rotate(Vector3(1, 0, 0), 0.1)
# shortened
rotate_x(0.1)
```

```
// Rotate the transform around the X axis by 0.1 radians.
Rotate(new Vector3(1, 0, 0), 0.1f);
// shortened
RotateX(0.1f);
```

This rotates the node relative to the parent node.

To rotate relative to object space (the node's own transform), use the following:

```
# Rotate around the object's local X axis by 0.1 radians.
rotate_object_local(Vector3(1, 0, 0), 0.1)
```

```
// Rotate around the object's local X axis by 0.1 radians.
RotateObjectLocal(new Vector3(1, 0, 0), 0.1f);
```

The axis should be defined in the local coordinate system of the object. For example, to rotate around the object's local X, Y, or Z axes, use Vector3.RIGHT for the X-axis, Vector3.UP for the Y-axis, and Vector3.FORWARD for the Z-axis.

### Precision errors

Doing successive operations on transforms will result in a loss of precision due to floating-point error. This means the scale of each axis may no longer be exactly 1.0, and they may not be exactly 90 degrees from each other.

If a transform is rotated every frame, it will eventually start deforming over time. This is unavoidable.

There are two different ways to handle this. The first is to orthonormalize the transform after some time (maybe once per frame if you modify it every frame):

```
transform = transform.orthonormalized()
```

```
transform = transform.Orthonormalized();
```

This will make all axes have 1.0 length again and be 90 degrees from each other. However, any scale applied to the transform will be lost.

It is recommended you not scale nodes that are going to be manipulated; scale their children nodes instead (such as MeshInstance3D). If you absolutely must scale the node, then re-apply it at the end:

```
transform = transform.orthonormalized()
transform = transform.scaled(scale)
```

```
transform = transform.Orthonormalized();
transform = transform.Scaled(scale);
```

### Obtaining information

You might be thinking at this point: "Ok, but how do I get angles from a transform?". The answer again is: you don't. You must do your best to stop thinking in angles.

Imagine you need to shoot a bullet in the direction your player is facing. Just use the forward axis.

```
# On RigidBody3D.
# Keep in mind that -Z is forward.
bullet.transform = transform
bullet.linear_velocity = -transform.basis.z * BULLET_SPEED
```

```
// On RigidBody3D.
// Keep in mind that -Z is forward.
bullet.Transform = Transform;
bullet.LinearVelocity = -Transform.Basis.Z * BulletSpeed;
```

Is the enemy looking at the player? Use the dot product for this (see the Vector math tutorial for an explanation of the dot product):

```
# Get the direction vector from player to enemy
var direction = enemy.transform.origin - player.transform.origin
if direction.dot(enemy.transform.basis.z) > 0:
    enemy.im_watching_you(player)
```

```
// Get the direction vector from player to enemy
Vector3 direction = enemy.Transform.Origin - player.Transform.Origin;
if (direction.Dot(enemy.Transform.Basis.Z) > 0)
{
    enemy.ImWatchingYou(player);
}
```

Strafe left:

```
# On CharacterBody3D.
# Keep in mind that -X is left.
if Input.is_action_pressed("strafe_left"):
    velocity = -transform.basis.x * MOVE_SPEED
move_and_slide()
```

```
// On CharacterBody3D.
// Keep in mind that -X is left.
if (Input.IsActionPressed("strafe_left"))
{
    Velocity = -Transform.Basis.X * MoveSpeed;
}
MoveAndSlide();
```

Jump:

```
# On CharacterBody3D.
# Keep in mind that +Y is up.
if Input.is_action_just_pressed("jump"):
    velocity.y = JUMP_SPEED
move_and_slide()
```

```
// On CharacterBody3D.
// Keep in mind that +Y is up.
if (Input.IsActionJustPressed("jump"))
{
    Velocity = Vector3.Up * JumpSpeed;
}
MoveAndSlide();
```

All common behaviors and logic can be done with just vectors.

### Setting information

There are, of course, cases where you want to set information to a transform. Imagine a first person controller or orbiting camera. Those are definitely done using angles, because you do want the transforms to happen in a specific order.

For such cases, keep the angles and rotations outside the transform and set them every frame. Don't try to retrieve and reuse them because the transform is not meant to be used this way.

Example of looking around, FPS style:

```
# accumulators
var rot_x = 0
var rot_y = 0
func _input(event):
    if event is InputEventMouseMotion and event.button_mask & 1:
        # modify accumulated mouse rotation
        rot_x -= event.screen_relative.x * LOOKAROUND_SPEED
        rot_y -= event.screen_relative.y * LOOKAROUND_SPEED
        transform.basis = Basis() # reset rotation
        rotate_object_local(Vector3(0, 1, 0), rot_x) # first rotate in Y
        rotate_object_local(Vector3(1, 0, 0), rot_y) # then rotate in X
```

```
// accumulators
private float _rotationX = 0f;
private float _rotationY = 0f;
public override void _Input(InputEvent @event)
{
    if (@event is InputEventMouseMotion mouseMotion)
    {
        // modify accumulated mouse rotation
        _rotationX -= mouseMotion.ScreenRelative.X * LookAroundSpeed;
        _rotationY -= mouseMotion.ScreenRelative.Y * LookAroundSpeed;
        // reset rotation
        Transform3D transform = Transform;
        transform.Basis = Basis.Identity;
        Transform = transform;
        RotateObjectLocal(Vector3.Up, _rotationX); // first rotate about Y
        RotateObjectLocal(Vector3.Right, _rotationY); // then rotate about X
    }
}
```

As you can see, in such cases it's even simpler to keep the rotation outside, then use the transform as the final orientation.

### Interpolating with quaternions

Interpolating between two transforms can efficiently be done with quaternions. More information about how quaternions work can be found in other places around the Internet. For practical use, it's enough to understand that pretty much their main use is doing a closest path interpolation. As in, if you have two rotations, a quaternion will smoothly allow interpolation between them using the closest axis.

Converting a rotation to quaternion is straightforward.

```
# Convert basis to quaternion, keep in mind scale is lost
var a = Quaternion(transform.basis)
var b = Quaternion(transform2.basis)
# Interpolate using spherical-linear interpolation (SLERP).
var c = a.slerp(b,0.5) # find halfway point between a and b
# Apply back
transform.basis = Basis(c)
```

```
// Convert basis to quaternion, keep in mind scale is lost
var a = new Quaternion(transform.Basis);
var b = new Quaternion(transform2.Basis);
// Interpolate using spherical-linear interpolation (SLERP).
var c = a.Slerp(b, 0.5f); // find halfway point between a and b
// Apply back
transform.Basis = new Basis(c);
```

The Quaternion type reference has more information on the datatype (it
can also do transform accumulation, transform points, etc., though this is used
less often). If you interpolate or apply operations to quaternions many times,
keep in mind they need to be eventually normalized. Otherwise, they will also
suffer from numerical precision errors.

Quaternions are useful when doing camera/path/etc. interpolations, as the result will always be correct and smooth.

## Transforms are your friend

For most beginners, getting used to working with transforms can take some time. However, once you get used to them, you will appreciate their simplicity and power.

Don't hesitate to ask for help on this topic in any of Godot's online communities [https://godotengine.org/community] and, once you become confident enough, please help others!
# Procedural geometry

There are many ways to procedurally generate geometry in Godot. In this tutorial series,
we will explore a few of them. Each technique has its own benefits and drawbacks, so
it is best to understand each one and how it can be useful in a given situation.

- Using the ArrayMesh
- Using the MeshDataTool
- Using the SurfaceTool
- Using ImmediateMesh

Note

All the procedural geometry generation methods described here run on the
CPU. Godot doesn't support generating geometry on the GPU yet.

## What is geometry?

Geometry is a fancy way of saying shape. In computer graphics, geometry is typically represented
by an array of positions called "vertices". In Godot, geometry is represented by Meshes.

## What is a Mesh?

Many things in Godot have mesh in their name: the Mesh, the
ArrayMesh, the ImmediateMesh, the MeshInstance3D, the
MultiMesh, and the MultiMeshInstance3D. While they are all related, they have slightly
different uses.

Meshes and ArrayMeshes are resources that are drawn using a MeshInstance3D node. Resources like
Meshes and ArrayMeshes cannot be added to the scene directly. A MeshInstance3D represents one
instance of a mesh in your scene. You can reuse a single mesh in multiple MeshInstance3Ds
to draw it in different parts of your scene with different materials or transformations (scale,
rotation, position etc.).

If you are going to draw the same object many times, it can be helpful to use a MultiMesh with
a MultiMeshInstance3D. MultiMeshInstance3Ds draw meshes thousands of times very
cheaply by taking advantage of hardware instancing. The drawback with
using a MultiMeshInstance3D is that each of your mesh's surfaces are limited to one material for
all instances. It uses an instance array to store different colors and transformations for each
instance, but all the instances of each surface use the same material.

## What a Mesh is

A Mesh is composed of one or more surfaces. A surface is an array composed of multiple sub-arrays
containing vertices, normals, UVs, etc. Normally the process of constructing surfaces and meshes is
hidden from the user in the RenderingServer, but with ArrayMeshes, the user can construct a Mesh
manually by passing in an array containing the surface information.

### Surfaces

Each surface has its own material. Alternatively, you can override the material for all surfaces
in the Mesh when you use a MeshInstance3D using the material_override property.

### Surface array

The surface array is an array of length ArrayMesh.ARRAY_MAX. Each position in the array is
filled with a sub-array containing per-vertex information. For example, the array located at
ArrayMesh.ARRAY_NORMAL is a PackedVector3Array of vertex normals.
See Mesh.ArrayType for more information.

The surface array can be indexed or non-indexed. Creating a non-indexed array is as easy as not assigning
an array at the index ArrayMesh.ARRAY_INDEX. A non-indexed array stores unique vertex information for
every triangle, meaning that when two triangles share a vertex, the vertex is duplicated in the array. An
indexed surface array only stores vertex information for each unique vertex and then also stores an array
of indices which maps out how to construct the triangles from the vertex array. In general, using an indexed
array is faster, but it means you have to share vertex data between triangles, which is not always desired
(e.g. when you want per-face normals).

## Tools

Godot provides different ways of accessing and working with geometry. More information on each will
be provided in the following tutorials.

### ArrayMesh

The ArrayMesh resource extends Mesh to add a few different quality of life functions and, most
importantly, the ability to construct a Mesh surface through scripting.

For more information about the ArrayMesh, please see the ArrayMesh tutorial.

### MeshDataTool

The MeshDataTool is a resource that converts Mesh data into arrays of vertices, faces, and edges that can
be modified at runtime.

For more information about the MeshDataTool, please see the MeshDataTool tutorial.

### SurfaceTool

The SurfaceTool allows the creation of Meshes using an OpenGL 1.x immediate mode style interface.

For more information about the SurfaceTool, please see the SurfaceTool tutorial.

### ImmediateMesh

ImmediateMesh is a mesh that uses an immediate mode style interface (like
SurfaceTool) to draw objects. The difference between ImmediateMesh and the
SurfaceTool is that ImmediateMesh is drawn directly with code dynamically, while
the SurfaceTool is used to generate a Mesh that you can do whatever you want
with.

ImmediateMesh is useful for prototyping because of its straightforward API, but
it is slow because the geometry is rebuilt each time you make a change. It is
most useful for adding simple geometry for visual debugging (e.g. by drawing
lines to visualize physics raycasts etc.).

For more information about ImmediateMesh, please see the ImmediateMesh tutorial.

## Which one should I use?

Which approach you use depends on what you are trying to do and what kind of procedure you are comfortable with.

Both SurfaceTool and ArrayMesh are excellent for generating static geometry (meshes) that don't change over time.

Using an ArrayMesh is slightly faster than using a SurfaceTool, but the API is a little more challenging.
Additionally, SurfaceTool has a few quality of life methods such as generate_normals() and index().

ImmediateMesh is more limited than both ArrayMesh and SurfaceTool. However, if
you need the geometry to change every frame anyway, it provides a much easier
interface that can be slightly faster than generating an ArrayMesh every frame.

The MeshDataTool is not fast, but it gives you access to all kinds of properties of the mesh that you don't get with the others
(edges, faces, etc.). It is incredibly useful when you need that sort of data to transform the mesh, but it is not a good idea
to use it if that extra information is not needed. The MeshDataTool is best used if you are going to be using an algorithm that requires
access to the face or edge array.
# Using the ArrayMesh

This tutorial will present the basics of using an ArrayMesh.

To do so, we will use the function add_surface_from_arrays(),
which takes up to five parameters. The first two are required, while the last three are optional.

The first parameter is the PrimitiveType, an OpenGL concept that instructs the GPU
how to arrange the primitive based on the vertices given, i.e. whether they represent triangles,
lines, points, etc. See Mesh.PrimitiveType for the options available.

The second parameter, arrays, is the actual Array that stores the mesh information. The array is a normal Godot array that
is constructed with empty brackets []. It stores a Packed**Array (e.g. PackedVector3Array,
PackedInt32Array, etc.) for each type of information that will be used to build the surface.

Common elements of arrays are listed below, together with the position they must have within arrays.
See Mesh.ArrayType for a full list.

Index | Mesh.ArrayType Enum | Array type
0 | ARRAY_VERTEX | PackedVector3Array or PackedVector2Array
1 | ARRAY_NORMAL | PackedVector3Array
2 | ARRAY_TANGENT | PackedFloat32Array or PackedFloat64Array of groups of 4 floats. The first 3 floats determine the tangent, and the last float the binormal
direction as -1 or 1.
3 | ARRAY_COLOR | PackedColorArray
4 | ARRAY_TEX_UV | PackedVector2Array or PackedVector3Array
5 | ARRAY_TEX_UV2 | PackedVector2Array or PackedVector3Array
10 | ARRAY_BONES | PackedFloat32Array of groups of 4 floats or PackedInt32Array of groups of 4 ints. Each group lists indexes of 4 bones that affects a given vertex.
11 | ARRAY_WEIGHTS | PackedFloat32Array or PackedFloat64Array of groups of 4 floats. Each float lists the amount of weight the corresponding bone in ARRAY_BONES has on a given vertex.
12 | ARRAY_INDEX | PackedInt32Array

In most cases when creating a mesh, we define it by its vertex positions. So usually, the array of vertices (at index 0) is required, while the index array (at index 12) is optional and
will only be used if included. It is also possible to create a mesh with only the index array and no vertex array, but that's beyond the scope of this tutorial.

All the other arrays carry information about the vertices. They are optional and will only be used if included. Some of these arrays (e.g. ARRAY_COLOR)
use one entry per vertex to provide extra information about vertices. They must have the same size as the vertex array. Other arrays (e.g. ARRAY_TANGENT) use
four entries to describe a single vertex. These must be exactly four times larger than the vertex array.

For normal usage, the last three parameters in add_surface_from_arrays() are typically left empty.

## Setting up the ArrayMesh

In the editor, create a MeshInstance3D and add an ArrayMesh to it in the Inspector.
Normally, adding an ArrayMesh in the editor is not useful, but in this case it allows us to access the ArrayMesh
from code without creating one.

Next, add a script to the MeshInstance3D.

Under _ready(), create a new Array.

```
var surface_array = []
```

```
Godot.Collections.Array surfaceArray = [];
```

This will be the array that we keep our surface information in - it will hold
all the arrays of data that the surface needs. Godot will expect it to be of
size Mesh.ARRAY_MAX, so resize it accordingly.

```
var surface_array = []
surface_array.resize(Mesh.ARRAY_MAX)
```

```
Godot.Collections.Array surfaceArray = [];
surfaceArray.Resize((int)Mesh.ArrayType.Max);
```

Next create the arrays for each data type you will use.

```
var verts = PackedVector3Array()
var uvs = PackedVector2Array()
var normals = PackedVector3Array()
var indices = PackedInt32Array()
```

```
List verts = [];
List uvs = [];
List normals = [];
List indices = [];
```

Once you have filled your data arrays with your geometry you can create a mesh
by adding each array to surface_array and then committing to the mesh.

```
surface_array[Mesh.ARRAY_VERTEX] = verts
surface_array[Mesh.ARRAY_TEX_UV] = uvs
surface_array[Mesh.ARRAY_NORMAL] = normals
surface_array[Mesh.ARRAY_INDEX] = indices
# No blendshapes, lods, or compression used.
mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, surface_array)
```

```
surfaceArray[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
surfaceArray[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
surfaceArray[(int)Mesh.ArrayType.Normal] = normals.ToArray();
surfaceArray[(int)Mesh.ArrayType.Index] = indices.ToArray();
var arrMesh = Mesh as ArrayMesh;
if (arrMesh != null)
{
    // No blendshapes, lods, or compression used.
    arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surfaceArray);
}
```

Note

In this example, we used Mesh.PRIMITIVE_TRIANGLES, but you can use any primitive type
available from mesh.

Put together, the full code looks like:

```
extends MeshInstance3D
func _ready():
    var surface_array = []
    surface_array.resize(Mesh.ARRAY_MAX)
    # PackedVector**Arrays for mesh construction.
    var verts = PackedVector3Array()
    var uvs = PackedVector2Array()
    var normals = PackedVector3Array()
    var indices = PackedInt32Array()
    #######################################
    ## Insert code here to generate mesh ##
    #######################################
    # Assign arrays to surface array.
    surface_array[Mesh.ARRAY_VERTEX] = verts
    surface_array[Mesh.ARRAY_TEX_UV] = uvs
    surface_array[Mesh.ARRAY_NORMAL] = normals
    surface_array[Mesh.ARRAY_INDEX] = indices
    # Create mesh surface from mesh array.
    # No blendshapes, lods, or compression used.
    mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, surface_array)
```

```
public partial class MyMeshInstance3D : MeshInstance3D
{
    public override void _Ready()
    {
        Godot.Collections.Array surfaceArray = [];
        surfaceArray.Resize((int)Mesh.ArrayType.Max);
        // C# arrays cannot be resized or expanded, so use Lists to create geometry.
        List verts = [];
        List uvs = [];
        List normals = [];
        List indices = [];
        /***********************************
        * Insert code here to generate mesh.
        * *********************************/
        // Convert Lists to arrays and assign to surface array
        surfaceArray[(int)Mesh.ArrayType.Vertex] = verts.ToArray();
        surfaceArray[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Normal] = normals.ToArray();
        surfaceArray[(int)Mesh.ArrayType.Index] = indices.ToArray();
        var arrMesh = Mesh as ArrayMesh;
        if (arrMesh != null)
        {
            // Create mesh surface from mesh array
            // No blendshapes, lods, or compression used.
            arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surfaceArray);
        }
    }
}
```

The code that goes in the middle can be whatever you want. Below we will present some
example code for generating shapes, starting with a rectangle.

## Generating a rectangle

Since we are using Mesh.PRIMITIVE_TRIANGLES to render, we will construct a rectangle
with triangles.

A rectangle is formed by two triangles sharing four vertices. For our example, we will create
a rectangle with its top left point at (0, 0, 0) with a width and length of one as shown below:

![A rectangle made of two triangles sharing four vertices.](../../../_images/array_mesh_rectangle_as_triangles.png)

To draw this rectangle, define the coordinates of each vertex in the verts array.

```
verts = PackedVector3Array([
        Vector3(0, 0, 0),
        Vector3(0, 0, 1),
        Vector3(1, 0, 0),
        Vector3(1, 0, 1),
    ])
```

```
verts.AddRange(new Vector3[]
{
    new Vector3(0, 0, 0),
    new Vector3(0, 0, 1),
    new Vector3(1, 0, 0),
    new Vector3(1, 0, 1),
});
```

The uvs array helps describe where parts of a texture should go onto the mesh. The values
range from 0 to 1. Depending on your texture, you may want to change these values.

```
uvs = PackedVector2Array([
        Vector2(0, 0),
        Vector2(1, 0),
        Vector2(0, 1),
        Vector2(1, 1),
    ])
```

```
uvs.AddRange(new Vector2[]
{
    new Vector2(0, 0),
    new Vector2(1, 0),
    new Vector2(0, 1),
    new Vector2(1, 1),
});
```

The normals array is used to describe the direction the vertices face and is
used in lighting calculations. For this example, we will default to the Vector3.UP
direction.

```
normals = PackedVector3Array([
        Vector3.UP,
        Vector3.UP,
        Vector3.UP,
        Vector3.UP,
    ])
```

```
normals.AddRange(new Vector3[]
{
    Vector3.Up,
    Vector3.Up,
    Vector3.Up,
    Vector3.Up,
});
```

The indices array defines the order vertices are drawn. Godot
renders in a clockwise direction, meaning that we must specify the vertices
of a triangle we want to draw in clockwise order.

For example, to draw the first triangle, we will want to draw the vertices (0, 0, 0),
(1, 0, 0), and (0, 0, 1) in that order. This is the same as drawing vert[0], vert[2], and
vert[1], i.e., indices 0, 2, and 1, in the verts array. These index values are what the
indices array defines.

Index | verts[Index] | uvs[Index] | normals[Index]
0 | (0, 0, 0) | (0, 0) | Vector3.UP
1 | (0, 0, 1) | (1, 0) | Vector3.UP
2 | (1, 0, 0) | (0, 1) | Vector3.UP
3 | (1, 0, 1) | (1, 1) | Vector3.UP

```
indices = PackedInt32Array([
        0, 2, 1, # Draw the first triangle.
        2, 3, 1, # Draw the second triangle.
    ])
```

```
indices.AddRange(new int[]
{
    0, 2, 1, // Draw the first triangle.
    2, 3, 1, // Draw the second triangle.
});
```

Put together, the rectangle generation code looks like:

```
extends MeshInstance3D
func _ready():
  # Insert setting up the PackedVector**Arrays here.
  verts = PackedVector3Array([
          Vector3(0, 0, 0),
          Vector3(0, 0, 1),
          Vector3(1, 0, 0),
          Vector3(1, 0, 1),
      ])
  uvs = PackedVector2Array([
          Vector2(0, 0),
          Vector2(1, 0),
          Vector2(0, 1),
          Vector2(1, 1),
      ])
  normals = PackedVector3Array([
          Vector3.UP,
          Vector3.UP,
          Vector3.UP,
          Vector3.UP,
      ])
  indices = PackedInt32Array([
          0, 2, 1,
          2, 3, 1,
      ])
  # Insert committing to the ArrayMesh here.
```

```
using System.Collections.Generic;
public partial class MeshInstance3d : MeshInstance3D
{
  public override void _Ready()
  {
      // Insert setting up the surface array and lists here.
      verts.AddRange(new Vector3[]
      {
          new Vector3(0, 0, 0),
          new Vector3(0, 0, 1),
          new Vector3(1, 0, 0),
          new Vector3(1, 0, 1),
      });
      uvs.AddRange(new Vector2[]
      {
          new Vector2(0, 0),
          new Vector2(1, 0),
          new Vector2(0, 1),
          new Vector2(1, 1),
      });
      normals.AddRange(new Vector3[]
      {
          Vector3.Up,
          Vector3.Up,
          Vector3.Up,
          Vector3.Up,
      });
      indices.AddRange(new int[]
      {
          0, 2, 1,
          2, 3, 1,
      });
      // Insert committing to the ArrayMesh here.
  }
}
```

For a more complex example, see the sphere generation section below.

## Generating a sphere

Here is sample code for generating a sphere. Although the code is presented in
GDScript, there is nothing Godot specific about the approach to generating it.
This implementation has nothing in particular to do with ArrayMeshes and is just a
generic approach to generating a sphere. If you are having trouble understanding it
or want to learn more about procedural geometry in general, you can use any tutorial
that you find online.

```
extends MeshInstance3D
var rings = 50
var radial_segments = 50
var radius = 1
func _ready():
    # Insert setting up the PackedVector**Arrays here.
    # Vertex indices.
    var thisrow = 0
    var prevrow = 0
    var point = 0
    # Loop over rings.
    for i in range(rings + 1):
        var v = float(i) / rings
        var w = sin(PI * v)
        var y = cos(PI * v)
        # Loop over segments in ring.
        for j in range(radial_segments + 1):
            var u = float(j) / radial_segments
            var x = sin(u * PI * 2.0)
            var z = cos(u * PI * 2.0)
            var vert = Vector3(x * radius * w, y * radius, z * radius * w)
            verts.append(vert)
            normals.append(vert.normalized())
            uvs.append(Vector2(u, v))
            point += 1
            # Create triangles in ring using indices.
            if i > 0 and j > 0:
                indices.append(prevrow + j - 1)
                indices.append(prevrow + j)
                indices.append(thisrow + j - 1)
                indices.append(prevrow + j)
                indices.append(thisrow + j)
                indices.append(thisrow + j - 1)
        prevrow = thisrow
        thisrow = point
  # Insert committing to the ArrayMesh here.
```

```
public partial class MyMeshInstance3D : MeshInstance3D
{
    private int _rings = 50;
    private int _radialSegments = 50;
    private float _radius = 1;
    public override void _Ready()
    {
        // Insert setting up the surface array and lists here.
        // Vertex indices.
        var thisRow = 0;
        var prevRow = 0;
        var point = 0;
        // Loop over rings.
        for (var i = 0; i < _rings + 1; i++)
        {
            var v = ((float)i) / _rings;
            var w = Mathf.Sin(Mathf.Pi * v);
            var y = Mathf.Cos(Mathf.Pi * v);
            // Loop over segments in ring.
            for (var j = 0; j < _radialSegments + 1; j++)
            {
                var u = ((float)j) / _radialSegments;
                var x = Mathf.Sin(u * Mathf.Pi * 2);
                var z = Mathf.Cos(u * Mathf.Pi * 2);
                var vert = new Vector3(x * _radius * w, y * _radius, z * _radius * w);
                verts.Add(vert);
                normals.Add(vert.Normalized());
                uvs.Add(new Vector2(u, v));
                point += 1;
                // Create triangles in ring using indices.
                if (i > 0 && j > 0)
                {
                    indices.Add(prevRow + j - 1);
                    indices.Add(prevRow + j);
                    indices.Add(thisRow + j - 1);
                    indices.Add(prevRow + j);
                    indices.Add(thisRow + j);
                    indices.Add(thisRow + j - 1);
                }
            }
            prevRow = thisRow;
            thisRow = point;
        }
        // Insert committing to the ArrayMesh here.
    }
}
```

## Saving

Finally, we can use the ResourceSaver class to save the ArrayMesh.
This is useful when you want to generate a mesh and then use it later without having to re-generate it.

```
# Saves mesh to a .tres file with compression enabled.
ResourceSaver.save(mesh, "res://sphere.tres", ResourceSaver.FLAG_COMPRESS)
```

```
// Saves mesh to a .tres file with compression enabled.
ResourceSaver.Save(Mesh, "res://sphere.tres", ResourceSaver.SaverFlags.Compress);
```
# Using the MeshDataTool

The MeshDataTool is not used to generate geometry. But it is helpful for dynamically altering geometry, for example
if you want to write a script to tessellate, simplify, or deform meshes.

The MeshDataTool is not as fast as altering arrays directly using ArrayMesh. However, it provides more information
and tools to work with meshes than the ArrayMesh does. When the MeshDataTool
is used, it calculates mesh data that is not available in ArrayMeshes such as faces and edges, which are necessary
for certain mesh algorithms. If you do not need this extra information then it may be better to use an ArrayMesh.

Note

MeshDataTool can only be used on Meshes that use the PrimitiveType Mesh.PRIMITIVE_TRIANGLES.

We initialize the MeshDataTool from an ArrayMesh by calling create_from_surface(). If there is already data initialized in the MeshDataTool,
calling create_from_surface() will clear it for you. Alternatively, you can call clear() yourself before re-using the MeshDataTool.

In the examples below, assume an ArrayMesh called mesh has already been created. See ArrayMesh tutorial for an example of mesh generation.

```
var mdt = MeshDataTool.new()
mdt.create_from_surface(mesh, 0)
```

```
var mdt = new MeshDataTool();
mdt.CreateFromSurface(mesh, 0);
```

create_from_surface() uses the vertex arrays from the ArrayMesh to calculate two additional arrays,
one for edges and one for faces, for a total of three arrays.

An edge is a connection between any two vertices. Each edge in the edge array contains a reference to
the two vertices it is composed of, and up to two faces that it is contained within.

A face is a triangle made up of three vertices and three corresponding edges. Each face in the face array contains
a reference to the three vertices and three edges it is composed of.

The vertex array contains edge, face, normal, color, tangent, uv, uv2, bone, and weight information connected
with each vertex.

To access information from these arrays you use a function of the form get_****():

```
mdt.get_vertex_count() # Returns the number of vertices in the vertex array.
mdt.get_vertex_faces(0) # Returns an array of faces that contain vertex[0].
mdt.get_face_normal(1) # Calculates and returns the face normal of the second face.
mdt.get_edge_vertex(10, 1) # Returns the second vertex comprising the edge at index 10.
```

```
mdt.GetVertexCount(); // Returns the number of vertices in the vertex array.
mdt.GetVertexFaces(0); // Returns an array of faces that contain vertex[0].
mdt.GetFaceNormal(1); // Calculates and returns the face normal of the second face.
mdt.GetEdgeVertex(10, 1); // Returns the second vertex comprising the edge at index 10.
```

What you choose to do with these functions is up to you. A common use case is to iterate over all vertices
and transform them in some way:

```
for i in range(mdt.get_vertex_count()):
    var vert = mdt.get_vertex(i)
    vert *= 2.0 # Scales the vertex by doubling its size.
    mdt.set_vertex(i, vert)
```

```
for (var i = 0; i < mdt.GetVertexCount(); i++)
{
    Vector3 vert = mdt.GetVertex(i);
    vert *= 2.0f; // Scales the vertex by doubling its size.
    mdt.SetVertex(i, vert);
}
```

These modifications are not done in place on the ArrayMesh. If you are dynamically updating an existing ArrayMesh,
first delete the existing surface before adding a new one using commit_to_surface():

```
mesh.clear_surfaces() # Deletes all of the mesh's surfaces.
mdt.commit_to_surface(mesh)
```

```
mesh.ClearSurfaces(); // Deletes all of the mesh's surfaces.
mdt.CommitToSurface(mesh);
```

Below is a complete example that turns a spherical mesh called mesh into a randomly deformed blob complete with updated normals and vertex colors.
See ArrayMesh tutorial for how to generate the base mesh.

```
extends MeshInstance3D
var fnl = FastNoiseLite.new()
var mdt = MeshDataTool.new()
func _ready():
    fnl.frequency = 0.7
    mdt.create_from_surface(mesh, 0)
    for i in range(mdt.get_vertex_count()):
        var vertex = mdt.get_vertex(i).normalized()
        # Scale the vertices using noise.
        vertex = vertex * (fnl.get_noise_3dv(vertex) * 0.5 + 0.75)
        mdt.set_vertex(i, vertex)
    # Calculate the vertex normals, face-by-face.
    for i in range(mdt.get_face_count()):
        # Get the index in the vertex array.
        var a = mdt.get_face_vertex(i, 0)
        var b = mdt.get_face_vertex(i, 1)
        var c = mdt.get_face_vertex(i, 2)
        # Get the vertex position using the vertex index.
        var ap = mdt.get_vertex(a)
        var bp = mdt.get_vertex(b)
        var cp = mdt.get_vertex(c)
        # Calculate the normal of the face.
        var n = (bp - cp).cross(ap - bp).normalized()
        # Add this face normal to the current vertex normals.
        # This will not result in perfect normals, but it will be close.
        mdt.set_vertex_normal(a, n + mdt.get_vertex_normal(a))
        mdt.set_vertex_normal(b, n + mdt.get_vertex_normal(b))
        mdt.set_vertex_normal(c, n + mdt.get_vertex_normal(c))
    # Run through the vertices one last time to normalize their normals and
    # set the vertex colors to these new normals.
    for i in range(mdt.get_vertex_count()):
        var v = mdt.get_vertex_normal(i).normalized()
        mdt.set_vertex_normal(i, v)
        mdt.set_vertex_color(i, Color(v.x, v.y, v.z))
    mesh.clear_surfaces()
    mdt.commit_to_surface(mesh)
```

```
using Godot;
public partial class MyMeshInstance3D : MeshInstance3D
{
    MeshDataTool mdt = new MeshDataTool();
    FastNoiseLite fnl = new FastNoiseLite();
    public override void _Ready()
    {
        fnl.Frequency = 0.7f;
        ArrayMesh mesh = Mesh as ArrayMesh; // The mesh assigned the MeshInstance3D needs to be an ArrayMesh.
        mdt.CreateFromSurface(mesh, 0);
        for (var i = 0; i < mdt.GetVertexCount(); i++)
        {
            Vector3 vertex = mdt.GetVertex(i).Normalized();
            // Scale the vertices using noise.
            vertex = vertex * (fnl.GetNoise3Dv(vertex) * 0.5f + 0.75f);
            mdt.SetVertex(i, vertex);
        }
        // Calculate the vertex normals, face-by-face.
        for (var i = 0; i < mdt.GetFaceCount(); i++)
        {
            // Get the index in the vertex array.
            var a = mdt.GetFaceVertex(i, 0);
            var b = mdt.GetFaceVertex(i, 1);
            var c = mdt.GetFaceVertex(i, 2);
            // Get the vertex position using the vertex index.
            var ap = mdt.GetVertex(a);
            var bp = mdt.GetVertex(b);
            var cp = mdt.GetVertex(c);
            // Calculate the normal of the face.
            var n = (bp - cp).Cross(ap - bp).Normalized();
            // Add this face normal to the current vertex normals.
            // This will not result in perfect normals, but it will be close.
            mdt.SetVertexNormal(a, n + mdt.GetVertexNormal(a));
            mdt.SetVertexNormal(b, n + mdt.GetVertexNormal(b));
            mdt.SetVertexNormal(c, n + mdt.GetVertexNormal(c));
        }
        // Run through the vertices one last time to normalize their normals and
        // set the vertex colors to these new normals.
        for (var i = 0; i < mdt.GetVertexCount(); i++)
        {
            var v = mdt.GetVertexNormal(i).Normalized();
            mdt.SetVertexNormal(i, v);
            mdt.SetVertexColor(i, new Color(v.X, v.Y, v.Z));
        }
        mesh.ClearSurfaces();
        mdt.CommitToSurface(mesh);
    }
}
```
# Using the SurfaceTool

The SurfaceTool provides a useful interface for constructing geometry.
The interface is similar to the ImmediateMesh class. You
set each per-vertex attribute (e.g. normal, uv, color) and then when you add a vertex it
captures the attributes.

The SurfaceTool also provides some useful helper functions like index() and generate_normals().

Attributes are added before each vertex is added:

```
var st = SurfaceTool.new()
st.begin(Mesh.PRIMITIVE_TRIANGLES)
st.set_normal() # Overwritten by normal below.
st.set_normal() # Added to next vertex.
st.set_color() # Added to next vertex.
st.add_vertex() # Captures normal and color above.
st.set_normal() # Normal never added to a vertex.
```

```
st.SetNormal(); // Overwritten by normal below.
st.SetNormal(); // Added to next vertex.
st.SetColor(); // Added to next vertex.
st.AddVertex(); // Captures normal and color above.
st.SetNormal(); // Normal never added to a vertex.
```

When finished generating your geometry with the SurfaceTool,
call commit() to finish generating the mesh. If an ArrayMesh is passed
to commit(), then it appends a new surface to the end of the ArrayMesh. While if nothing is passed
in, commit() returns an ArrayMesh.

```
# Add surface to existing ArrayMesh.
st.commit(mesh)
# -- Or Alternatively --
# Create new ArrayMesh.
var mesh = st.commit()
```

```
st.Commit(mesh);
// Or:
var mesh = st.Commit();
```

The code below creates a triangle without indices.

```
var st = SurfaceTool.new()
st.begin(Mesh.PRIMITIVE_TRIANGLES)
# Prepare attributes for add_vertex.
st.set_normal(Vector3(0, 0, 1))
st.set_uv(Vector2(0, 0))
# Call last for each vertex, adds the above attributes.
st.add_vertex(Vector3(-1, -1, 0))
st.set_normal(Vector3(0, 0, 1))
st.set_uv(Vector2(0, 1))
st.add_vertex(Vector3(-1, 1, 0))
st.set_normal(Vector3(0, 0, 1))
st.set_uv(Vector2(1, 1))
st.add_vertex(Vector3(1, 1, 0))
# Commit to a mesh.
var mesh = st.commit()
```

```
var st = new SurfaceTool();
st.Begin(Mesh.PrimitiveType.Triangles);
// Prepare attributes for AddVertex.
st.SetNormal(new Vector3(0, 0, 1));
st.SetUV(new Vector2(0, 0));
// Call last for each vertex, adds the above attributes.
st.AddVertex(new Vector3(-1, -1, 0));
st.SetNormal(new Vector3(0, 0, 1));
st.SetUV(new Vector2(0, 1));
st.AddVertex(new Vector3(-1, 1, 0));
st.SetNormal(new Vector3(0, 0, 1));
st.SetUV(new Vector2(1, 1));
st.AddVertex(new Vector3(1, 1, 0));
// Commit to a mesh.
var mesh = st.Commit();
```

You can optionally add an index array, either by calling add_index() and adding
vertices to the index array manually, or by calling index() once,
which generates the index array automatically and
shrinks the vertex array to remove duplicate vertices.

```
# Suppose we have a quad defined by 6 vertices as follows
st.add_vertex(Vector3(-1, 1, 0))
st.add_vertex(Vector3(1, 1, 0))
st.add_vertex(Vector3(-1, -1, 0))
st.add_vertex(Vector3(1, 1, 0))
st.add_vertex(Vector3(1, -1, 0))
st.add_vertex(Vector3(-1, -1, 0))
# We can make the quad more efficient by using an index array and only utilizing 4 vertices:
st.add_vertex(Vector3(-1, 1, 0))
st.add_vertex(Vector3(1, 1, 0))
st.add_vertex(Vector3(-1, -1, 0))
st.add_vertex(Vector3(1, -1, 0))
# Creates a quad from four corner vertices.
# add_index() can be called before or after add_vertex()
# since it's not an attribute of a vertex itself.
st.add_index(0)
st.add_index(1)
st.add_index(2)
st.add_index(1)
st.add_index(3)
st.add_index(2)
# Alternatively we can use ``st.index()`` which will create the quad for us and remove the duplicate vertices
st.index()
```

```
// Suppose we have a quad defined by 6 vertices as follows.
st.AddVertex(new Vector3(-1, 1, 0));
st.AddVertex(new Vector3(1, 1, 0));
st.AddVertex(new Vector3(-1, -1, 0));
st.AddVertex(new Vector3(1, 1, 0));
st.AddVertex(new Vector3(1, -1, 0));
st.AddVertex(new Vector3(-1, -1, 0));
// We can make the quad more efficient by using an index array and only utilizing 4 vertices:
st.AddVertex(new Vector3(-1, -1, 0));
st.AddVertex(new Vector3(1, 1, 0));
st.AddVertex(new Vector3(-1, -1, 0));
st.AddVertex(new Vector3(1, 1, 0));
// Creates a quad from four corner vertices.
// AddIndex does not need to be called before AddVertex.
st.AddIndex(0);
st.AddIndex(1);
st.AddIndex(2);
st.AddIndex(1);
st.AddIndex(3);
st.AddIndex(2);
// Alternatively we can use `st.Index()` which will create the quad for us and remove the duplicate vertices.
st.Index();
```

Similarly, if you have an index array, but you want each vertex to be unique (e.g. because
you want to use unique normals or colors per face instead of per-vertex), you can call deindex().

```
st.deindex()
```

```
st.Deindex();
```

If you don't add custom normals yourself, you can add them using generate_normals(), which should
be called after generating geometry and before committing the mesh using commit() or
commit_to_arrays(). Calling generate_normals(true) will flip the resulting normals. As a side
note, generate_normals() only works if the primitive type is set to Mesh.PRIMITIVE_TRIANGLES.

You may notice that normal mapping or other material properties look broken on
the generated mesh. This is because normal mapping requires the mesh to
feature tangents, which are separate from normals. You can either add custom
tangents manually, or generate them automatically with
generate_tangents(). This method requires that each vertex have UVs and
normals set already.

```
st.generate_normals()
st.generate_tangents()
st.commit(mesh)
```

```
st.GenerateNormals();
st.GenerateTangents();
```

By default, when generating normals, they will be calculated on a per-vertex basis (i.e. they will
be "smooth normals"). If you want flat vertex normals (i.e. a single normal vector per face), when
adding vertices, call add_smooth_group(i) where i is a unique number per vertex.
add_smooth_group() needs to be called while building the geometry, e.g. before the call to
add_vertex().
# Using ImmediateMesh

The ImmediateMesh is a convenient tool to create
dynamic geometry using an OpenGL 1.x-style API. Which makes it both approachable
to use and efficient for meshes which need to be updated every frame.

Generating complex geometry (several thousand vertices) with this tool is inefficient, even if it's
done only once. Instead, it is designed to generate simple geometry that changes every frame.

First, you need to create a MeshInstance3D and add
an ImmediateMesh to it in the Inspector.

Next, add a script to the MeshInstance3D. The code for the ImmediateMesh should
go in the _process() function if you want it to update each frame, or in the
_ready() function if you want to create the mesh once and not update it. If
you only generate a surface once, the ImmediateMesh is just as efficient as any
other kind of mesh as the generated mesh is cached and reused.

To begin generating geometry you must call surface_begin().
surface_begin() takes a PrimitiveType as an argument. PrimitiveType
instructs the GPU how to arrange the primitive based on the vertices given
whether it is triangles, lines, points, etc. A complete list can be found under
the Mesh class reference page.

Once you have called surface_begin() you are ready to start adding vertices.
You add vertices one at a time. First you add vertex specific attributes such as
normals or UVs using surface_set_****() (e.g. surface_set_normal()).
Then you call surface_add_vertex() to add a vertex with those attributes.
For example:

```
# Add a vertex with normal and uv.
surface_set_normal(Vector3(0, 1, 0))
surface_set_uv(Vector2(1, 1))
surface_add_vertex(Vector3(0, 0, 1))
```

Only attributes added before the call to surface_add_vertex() will be
included in that vertex. If you add an attribute twice before calling
surface_add_vertex(), only the second call will be used.

Finally, once you have added all your vertices call surface_end() to signal
that you have finished generating the surface. You can call surface_begin()
and surface_end() multiple times to generate multiple surfaces for the mesh.

The example code below draws a single triangle in the _ready() function.

```
extends MeshInstance3D
func _ready():
    # Begin draw.
    mesh.surface_begin(Mesh.PRIMITIVE_TRIANGLES)
    # Prepare attributes for add_vertex.
    mesh.surface_set_normal(Vector3(0, 0, 1))
    mesh.surface_set_uv(Vector2(0, 0))
    # Call last for each vertex, adds the above attributes.
    mesh.surface_add_vertex(Vector3(-1, -1, 0))
    mesh.surface_set_normal(Vector3(0, 0, 1))
    mesh.surface_set_uv(Vector2(0, 1))
    mesh.surface_add_vertex(Vector3(-1, 1, 0))
    mesh.surface_set_normal(Vector3(0, 0, 1))
    mesh.surface_set_uv(Vector2(1, 1))
    mesh.surface_add_vertex(Vector3(1, 1, 0))
    # End drawing.
    mesh.surface_end()
```

The ImmediateMesh can also be used across frames. Each time you call
surface_begin() and surface_end(), you are adding a new surface to the
ImmediateMesh. If you want to recreate the mesh from scratch each frame, call
clear_surfaces() before calling surface_begin().

```
extends MeshInstance3D
func _process(delta):
    # Clean up before drawing.
    mesh.clear_surfaces()
    # Begin draw.
    mesh.surface_begin(Mesh.PRIMITIVE_TRIANGLES)
    # Draw mesh.
    # End drawing.
    mesh.surface_end()
```

The above code will dynamically create and draw a single surface each frame.
# 3D text

## Introduction

In a project, there may be times when text needs to be created as part of a 3D
scene and not just in the HUD. Godot provides 2 methods to do this: the
Label3D node and the TextMesh resource for a MeshInstance3D node.

Additionally, Godot makes it possible to position Control nodes according to a
3D point's position on the camera. This can be used as an alternative to "true"
3D text in situations where Label3D and TextMesh aren't flexible enough.

See also

You can see 3D text in action using the
3D Labels and Texts demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/labels_and_texts].

This page does not cover how to display a GUI scene within a 3D
environment. For information on how to achieve that, see the
GUI in 3D [https://github.com/godotengine/godot-demo-projects/tree/master/viewport/gui_in_3d]
demo project.

## Label3D

![../../_images/label_3d.png](../../_images/label_3d.png)

Label3D behaves like a Label node, but in 3D space. Unlike the Label node, this
Label3D node does not inherit properties of a GUI theme. However, its look
remains customizable and uses the same font subresource as Control nodes
(including support for MSDF font
rendering).

### Advantages

- Label3D is faster to generate than TextMesh. While both use a caching
mechanism to only render new glyphs once, Label3D will still be faster to
(re)generate, especially for long text. This can avoid stuttering during
gameplay on low-end CPUs or mobile.
- Label3D can use bitmap fonts and dynamic fonts (with and without
MSDF or mipmaps). This makes it
more flexible on that aspect compared to TextMesh, especially for rendering
fonts with self-intersecting outlines or colored fonts (emoji).

See also

See Using Fonts for guidelines on configuring font imports.

### Limitations

By default, Label3D has limited interaction with a 3D environment. It can be
occluded by geometry and lit by light sources if the Shaded flag is enabled.
However, it will not cast shadows even if Cast Shadow is set to On in
the Label3D's GeometryInstance3D properties. This is because the node internally
generates a quad mesh (one glyph per quad) with transparent textures and has the
same limitations as Sprite3D. Transparency sorting issues can also become apparent
when several Label3Ds overlap, especially if they have outlines.

This can be mitigated by setting the Label3D's transparency mode to Alpha
Cut, at the cost of less smooth text rendering. The Opaque Pre-Pass
transparency mode can preserve text smoothness while allowing the Label3D to
cast shadows, but some transparency sorting issues will remain.

See Transparency sorting
section in the 3D rendering limitations page for more information.

Text rendering quality can also suffer when the Label3D is viewed at a distance. To improve
text rendering quality, enable mipmaps on the font or
switch the font to use MSDF rendering.

## TextMesh

![../../_images/text_mesh.png](../../_images/text_mesh.png)

The TextMesh resource has similarities to Label3D. They both display text in a
3D scene, and will use the same font subresource. However, instead of generating
transparent quads, TextMesh generates 3D geometry that represents the glyphs'
contours and has the properties of a mesh. As a result, a TextMesh is shaded by
default and automatically casts shadows onto the environment. A TextMesh can
also have a material applied to it (including custom shaders).

Here is an example of a texture and how it's applied to the mesh. You can use
the texture below as a reference for the generated mesh's UV map:

![../../_images/text_mesh_texture.png](../../_images/text_mesh_texture.png)

![../../_images/text_mesh_textured.png](../../_images/text_mesh_textured.png)

### Advantages

TextMesh has a few advantages over Label3D:

- TextMesh can use a texture to modify text color on a per-side basis.
- TextMesh geometry can have actual depth to it, giving glyphs a 3D look.
- TextMesh can use custom shaders, unlike Label3D.

### Limitations

There are some limitations to TextMesh:

- No built-in outline support, unlike Label3D. This can be simulated using custom
shaders though.
- Only dynamic fonts are supported (.ttf, .otf, .woff, .woff2).
Bitmap fonts in the .fnt or .font formats are not supported.
- Fonts with self-intersecting outlines will not render correctly.
If you notice rendering issues on fonts downloaded from websites such as
Google Fonts, try downloading the font from the font author's official
website instead.
- Antialiasing the text rendering requires a full-scene antialiasing method to
be enabled such as MSAA, FXAA and temporal antialiasing (TAA). If no
antialiasing method is enabled, text will appear grainy, especially at a
distance. See 3D antialiasing for more information.

## Projected Label node (or any other Control)

There is a last solution that is more complex to set up, but provides the most
flexibility: projecting a 2D node onto 3D space. This can be achieved using the
return value of unproject_position
method on a Camera3D node in a script's _process() function. This return value
should then be used to set the position property of a Control node.

See the 3D waypoints [https://github.com/godotengine/godot-demo-projects/tree/master/3d/waypoints]
demo for an example of this.

### Advantages

- Any Control node can be used, including Label, RichTextLabel or even nodes such
as Button. This allows for powerful formatting and GUI interaction.
- The script-based approach allows for complete freedom in positioning.
For example, this makes it considerably easier to pin Controls to the screen's
edges when they go off-screen (for in-game 3D markers).
- Control theming is obeyed. This allows for easier customization that globally
applies to the project.

### Limitations

- Projected Controls cannot be occluded by 3D geometry in any way. You can use a
RayCast to fully hide the control if its target position is occluded by a
collider, but this doesn't allow for partially hiding the control behind a
wall.
- Changing text size depending on distance by adjusting the Control's scale
property is possible, but it needs to be done manually. Label3D and TextMesh
automatically take care of this, at the cost of less flexibility (can't set a
minimum/maximum text size in pixels).
- Handling resolution and aspect ratio changes must be taken into account in the
script, which can be challenging.

## Should I use Label3D, TextMesh or a projected Control?

In most scenarios, Label3D is recommended as it's easier to set up and provides
higher rendering quality (especially if 3D antialiasing is disabled).

For advanced use cases, TextMesh is more flexible as it allows styling the text
with custom shaders. Custom shaders allow for modifying the final geometry, such
as curving the text along a surface. Since the text is actual 3D geometry, the
text can optionally have depth to it and can also contribute to global
illumination.

If you need features such as BBCode or Control theming support, then using a projected
RichTextLabel node is the only way to go.
# 3D rendering limitations

## Introduction

Due to their focus on performance, real-time rendering engines have many
limitations. Godot's renderer is no exception. To work effectively with those
limitations, you need to understand them.

## Texture size limits

On desktops and laptops, textures larger than 8192×8192 may not be supported on
older devices. You can check your target GPU's limitations on
GPUinfo.org [https://www.gpuinfo.org/].

Mobile GPUs are typically limited to 4096×4096 textures. Also, some mobile GPUs
don't support repeating non-power-of-two-sized textures. Therefore, if you want
your texture to display correctly on all platforms, you should avoid using
textures larger than 4096×4096 and use a power of two size if the texture needs
to repeat.

To limit the size of a specific texture that may be too large to render, you can
set the Process > Size Limit import option to a value greater than 0.
This will reduce the texture's dimensions on import (preserving aspect ratio)
without affecting the source file.

## Color banding

When using the Forward+ or Mobile rendering methods, Godot's 3D engine
renders internally in HDR. However, the rendering output will typically be
written to a lower precision buffer. This can result in
visible banding, especially when using untextured materials. For performance
reasons, color precision is also lower when using the Mobile rendering method
compared to Forward+.

When using the Compatibility rendering method, internal HDR rendering is not
used and the color precision is the lowest of all rendering methods. This also applies to 2D
rendering, where banding may be visible when using smooth gradient textures.

There are two main ways to alleviate banding:

- If using the Forward+ or Forward Mobile rendering methods, enable
Use Debanding
in Project Settings > Rendering > Anti Aliasing. This applies a fullscreen debanding
shader as a post-processing effect and is very cheap.
- Alternatively, bake some noise into your textures. This is mainly effective in
2D, e.g. for vignetting effects. In 3D, you can also use a custom debanding
shader [https://github.com/fractilegames/godot-gles2-debanding-material] to
be applied on your materials. This technique works even if your project is
rendered with low color precision, which means it will work when using the
Mobile and Compatibility rendering methods.

![Color banding comparison (contrast increased for more visibility)](../../_images/3d_rendering_limitations_banding.png)

Color banding comparison (contrast increased for more visibility)

See also

See Banding in Games: A Noisy Rant (PDF) [https://loopit.dk/banding_in_games.pdf]
for more details about banding and ways to combat it.

## Depth buffer precision

To sort objects in 3D space, rendering engines rely on a depth buffer (also
called Z-buffer). This buffer has a finite precision: 32-bit on desktop
platforms, 24-bit on mobile platforms (for performance reasons). If two
different objects end up on the same buffer value, then Z-fighting will occur.
This will materialize as textures flickering back and forth as the camera moves
or rotates.

To make the depth buffer more precise over the rendered area, you should
increase the Camera node's Near property. However, be careful: if you set
it too high, players will be able to see through nearby geometry. You should
also decrease the Camera node's Far property to the lowest permissible value
for your use case, though keep in mind it won't impact precision as much as the
Near property.

If you only need high precision when the player can see far away, you could
change it dynamically based on the game conditions. For instance, if the player
enters an airplane, the Near property can be temporarily increased to avoid
Z-fighting in the distance. It can then be decreased once the player leaves the
airplane.

Depending on the scene and viewing conditions, you may also be able to move the
Z-fighting objects further apart without the difference being visible to the
player.

![Z-fighting comparison (before and after tweaking the scene by offsetting the Label3D away from the floor)](../../_images/3d_rendering_limitations_z_fighting.png)

Z-fighting comparison (before and after tweaking the scene by offsetting the Label3D away from the floor)

## Transparency sorting

In Godot, transparent materials are drawn after opaque materials. Transparent
objects are sorted back to front before being drawn based on the Node3D's
position, not the vertex position in world space. Due to this, overlapping
objects may often be sorted out of order. To fix improperly sorted objects,
tweak the material's
Render Priority
property or the node's
Sorting Offset.
Render Priority will force specific materials to appear in front of or behind
other transparent materials, while Sorting Offset will move the object
forward or backward for the purpose of sorting. Even then, these may not
always be sufficient.

Transparent objects are not rendered to the normal-roughness buffer, as they are
drawn after opaque geometry. As a result, features that rely on the normal-roughness
buffer will not affect transparent materials.

Some rendering engines feature order-independent transparency techniques to
alleviate this, but this is costly on the GPU. Godot currently doesn't provide
this feature. There are still several ways to avoid this problem:

- Only make materials transparent if you actually need it. If a material only
has a small transparent part, consider splitting it into a separate material.
This will allow the opaque part to cast shadows and will also improve performance.
- If your texture mostly has fully opaque and fully transparent areas, you can
use alpha testing instead of alpha blending. This transparency mode is faster
to render and doesn't suffer from transparency issues. Enable Transparency >
Transparency to Alpha Scissor in StandardMaterial3D, and adjust
Transparency > Alpha Scissor Threshold accordingly if needed. Note that
MSAA will not antialias the texture's edges unless alpha antialiasing is
enabled in the material's properties. However, FXAA, TAA and supersampling
will be able to antialias the texture's edges regardless of whether alpha
antialiasing is enabled on the material.
- If you need to render semi-transparent areas of the texture, alpha scissor
isn't suitable. Instead, setting the StandardMaterial3D's
Transparency > Transparency property to Depth Pre-Pass can sometimes
work (at a performance cost). You can also try the Alpha Hash mode.
- If you want a material to fade with distance, use the StandardMaterial3D
distance fade mode Pixel Dither or Object Dither instead of
Pixel Alpha. This will make the material opaque, which also speeds up rendering.

![Transparency sorting comparison (alpha-blended materials on the left, alpha scissor materials on the right)](../../_images/3d_rendering_limitations_transparency_sorting.png)

Transparency sorting comparison (alpha-blended materials on the left, alpha scissor materials on the right)
# Standard Material 3D and ORM Material 3D

## Introduction

StandardMaterial3D and ORMMaterial3D (Occlusion, Roughness, Metallic)
are default 3D materials that aim to provide most of the features artists look
for in a material, without the need for writing shader code. However, they can
be converted to shader code if additional functionality is needed.

This tutorial explains the parameters present in both materials.

There are 4 ways to add these materials to an object. A material can be added in
the Material property of the mesh. It can be added in the Material property of
the node using the mesh (such as a MeshInstance3D node), the Material Override property
of the node using the mesh, and the Material Overlay.

![../../_images/add_material.png](../../_images/add_material.png)

If you add a material to the mesh itself, every time that mesh is used it will have that
material. If you add a material to the node using the mesh, the material will only be used
by that node, it will also override the material property of the mesh. If a material is
added in the Material Override property of the node, it will only be used by that node.
It will also override the regular material property of the node and the material property of
the mesh.

The Material Overlay property will render a material over the current one being used by
the mesh. As an example, this can be used to put a transparent shield effect on a mesh.

## BaseMaterial 3D settings

StandardMaterial3D has many settings that determine the look of a material. All of these are
under the BaseMaterial3D category

![../../_images/spatial_material1.png](../../_images/spatial_material1.png)

ORM materials are almost exactly the same with one difference. Instead of separate settings
and textures for occlusion, roughness, and metallic, there is a single ORM texture. The different
color channels of that texture are used for each parameter. Programs such as Substance Painter
and Armor Paint will give you the option to export in this format, for these two programs it's
with the export preset for unreal engine, which also uses ORM textures.

## Transparency

By default, materials in Godot are opaque. This is fast to render, but it means
the material can't be seen through even if you use a transparent texture in the
Albedo > Texture property (or set Albedo > Color to a transparent color).

To be able to see through a material, the material needs to be made transparent.
Godot offers several transparency modes:

- Disabled: Material is opaque. This is the fastest to render, with all
rendering features supported.
- Alpha: Material is transparent. Semi-transparent areas are drawn with
blending. This is slow to render, but it allows for partial transparency (also
known as translucency). Materials using alpha blending also can't cast
shadows, and are not visible in screen-space reflections.

Alpha is a good fit for particle effects and VFX.
  - Alpha is a good fit for particle effects and VFX.

- Alpha Scissor: Material is transparent. Semi-transparent areas whose
opacity is below Alpha Scissor Threshold are not drawn (above this
opacity, these are drawn as opaque). This is faster to render than Alpha and
doesn't exhibit transparency sorting issues. The downside is that this results
in "all or nothing" transparency, with no intermediate values possible.
Materials using alpha scissor can cast shadows.

Alpha Scissor is ideal for foliage and fences, since these have hard
edges and require correct sorting to look good.
  - Alpha Scissor is ideal for foliage and fences, since these have hard
edges and require correct sorting to look good.

- Alpha Hash: Material is transparent. Semi-transparent areas are drawn
using dithering. This is also "all or nothing" transparency, but dithering
helps represent partially opaque areas with limited precision depending on
viewport resolution. Materials using alpha hash can cast shadows.

Alpha Hash is suited for realistic-looking hair, although stylized hair
may work better with alpha scissor.
  - Alpha Hash is suited for realistic-looking hair, although stylized hair
may work better with alpha scissor.

- Depth Pre-Pass: This renders the object's fully opaque pixels via the
opaque pipeline first, then renders the rest with alpha blending. This allows
transparency sorting to be mostly correct (albeit not fully so, as partially
transparent regions may still exhibit incorrect sorting). Materials using
depth prepass can cast shadows.

Note

Godot will automatically force the material to be transparent with alpha
blending if any of these conditions is met:

- Setting the transparency mode to Alpha (as described here).
- Setting a blend mode other than the default Mix
- Enabling Refraction, Proximity Fade, or Distance Fade.

Comparison between alpha blending (left) and alpha scissor (right) transparency:

![../../_images/spatial_material12.png](../../_images/spatial_material12.png)

Warning

Alpha-blended transparency has several
limitations:

- Alpha-blended materials are significantly slower to render, especially if
they overlap.
- Alpha-blended materials may exhibit sorting issues when transparent
surfaces overlap each other. This means that surfaces may render in the
incorrect order, with surfaces in the back appearing to be in front of
those which are actually closer to the camera.
- Alpha-blended materials don't cast shadows, although they can receive shadows.
- Alpha-blended materials don't appear in any reflections (other than
reflection probes).
- Screen-space reflections and sharp SDFGI reflections don't appear on
alpha-blended materials. When SDFGI is enabled, rough reflections are used
as a fallback regardless of material roughness.

Before using the Alpha transparency mode, always consider whether
another transparency mode is more suited for your needs.

### Alpha Antialiasing

Note

This property is only visible when the transparency mode is
Alpha Scissor or Alpha Hash.

While alpha scissor and alpha hash materials are faster to render than
alpha-blended materials, they exhibit hard edges between opaque and transparent
regions. While it's possible to use post-processing-based antialiasing
techniques such as FXAA and TAA, this is not always
desired as these techniques tend to make the final result look blurrier or
exhibit ghosting artifacts.

There are 3 alpha antialiasing modes available:

- Disabled: No alpha antialiasing. Edges of transparent materials will
appear aliased unless a post-processing-based antialiasing solution is used.
- Alpha Edge Blend: Results in a smooth transition between opaque and
transparent areas. Also known as "alpha to coverage".
- Alpha Edge Clip: Results in a sharp, but still antialiased transition
between opaque and transparent areas. Also known as "alpha to coverage + alpha
to one".

When the alpha antialiasing mode is set to Alpha Edge Blend or Alpha Edge
Clip, a new Alpha Antialiasing Edge property becomes visible below in the
inspector. This property controls the threshold below which pixels should be
made transparent. While you've already defined an alpha scissor threshold (when
using Alpha Scissor only), this additional threshold is used to smoothly
transition between opaque and transparent pixels. Alpha Antialiasing Edge
must always be set to a value that is strictly below the alpha scissor
threshold. The default of 0.3 is a sensible value with an alpha scissor of
threshold of 0.5, but remember to adjust this alpha antialiasing edge when
modifying the alpha scissor threshold.

If you find the antialiasing effect not effective enough, try increasing Alpha
Antialiasing Edge while making sure it's below Alpha Scissor Threshold (if
the material uses alpha scissor). On the other hand, if you notice the texture's
appearance visibly changing as the camera moves closer to the material, try
decreasing Alpha Antialiasing Edge.

Important

For best results, MSAA 3D should be set to at least 2× in the Project
Settings when using alpha antialiasing. This is because this feature relies
on alpha to coverage, which is a feature provided by MSAA.

Without MSAA, a fixed dithering pattern is applied on the material's edges,
which isn't very effective at smoothing out edges (although it can still
help a little).

### Blend Mode

Controls the blend mode for the material. Keep in mind that any mode
other than Mix forces the object to go through the transparent pipeline.

- Mix: Default blend mode, alpha controls how much the object is visible.
- Add: The final color of the object is added to the color of the screen,
nice for flares or some fire-like effects.
- Subtract: The final color of the object is subtracted from the color of the
screen.
- Multiply: The final color of the object is multiplied with the color of the
screen.
- Premultiplied Alpha: The color of the object is expected to have already been
multiplied by the alpha. This behaves like Add when the alpha is 0.0
(fully transparent) and like Mix when the alpha is 1.0 (opaque).

![../../_images/spatial_material8.png](../../_images/spatial_material8.png)

### Cull Mode

Determines which side of the object is not drawn when backfaces are rendered:

- Back: The back of the object is culled when not visible (default).
- Front: The front of the object is culled when not visible.
- Disabled: Used for objects that are double-sided (no culling is performed).

Note

By default, Blender has backface culling disabled on materials and will
export materials to match how they render in Blender. This means that
materials in Godot will have their cull mode set to Disabled. This can
decrease performance since backfaces will be rendered, even when they are
being culled by other faces. To resolve this, enable Backface Culling in
Blender's Materials tab, then export the scene to glTF again.

### Depth Draw Mode

Specifies when depth rendering must take place.

- Opaque Only (default): Depth is only drawn for opaque objects.
- Always: Depth draw is drawn for both opaque and transparent objects.
- Never: No depth draw takes place
(do not confuse this with the No Depth Test option below).
- Depth Pre-Pass: For transparent objects, an opaque pass is made first
with the opaque parts, then transparency is drawn above.
Use this option with transparent grass or tree foliage.

![../../_images/material_depth_draw.png](../../_images/material_depth_draw.png)

### No Depth Test

In order for close objects to appear over far away objects, depth testing
is performed. Disabling it has the result of objects appearing over
(or under) everything else.

Disabling this makes the most sense for drawing indicators in world space,
and works very well with the Render Priority property of Material
(see the bottom of this page).

![../../_images/spatial_material3.png](../../_images/spatial_material3.png)

### Depth Test

This can be used to invert the standard depth test. When set to Inverted,
the object will only appear when occluded, and will be hidden otherwise.

This has no effect if No Depth Test is enabled.

![../../_images/material_depth_test.png](../../_images/material_depth_test.png)

## Shading

### Shading mode

Materials support three shading modes: Per-Pixel, Per-Vertex, and
Unshaded.

![Three spheres showing the Per-Pixel, Per-Vertex, and Unshaded modes.](../../_images/standard_material_shading_modes.png)

The Per-Pixel shading mode calculates lighting for each pixel, and is a good
fit for most use cases. However, in some cases you may want to increase
performance by using another shading mode.

The Per-Vertex shading mode, often called "vertex shading" or "vertex lighting",
instead calculates lighting once for each vertex, and interpolates the result
between each pixel.

On low-end or mobile devices, using per-vertex lighting can considerably increase
rendering performance. When rendering several layers of transparency,
such as when using particle systems, using per-vertex shading can improve
performance, especially when the camera is close to particles.

You can also use per-vertex lighting to achieve a retro look.

![Two cubes with a brick texture, one shaded and one unshaded.](../../_images/standard_material_shading_modes_textured.png)

Texture from AmbientCG [https://ambientcg.com/view?id=Bricks051]

The Unshaded shading mode does not calculate lighting at all. Instead, the
Albedo color is output directly. Lights will not affect the material at all,
and unshaded materials will tend to appear considerably brighter than shaded
materials.

Rendering unshaded is useful for some specific visual effects. If maximum
performance is needed, it can also be used for particles, or low-end or
mobile devices.

### Diffuse Mode

Specifies the algorithm used by diffuse scattering of light when hitting
the object. The default is Burley. Other modes are also available:

- Burley: Default mode, the original Disney Principled PBS diffuse algorithm.
- Lambert: Is not affected by roughness.
- Lambert Wrap: Extends Lambert to cover more than 90 degrees when
roughness increases. Works great for hair and simulating cheap
subsurface scattering. This implementation is energy conserving.
- Toon: Provides a hard cut for lighting, with smoothing affected by roughness.
It is recommended you disable sky contribution from your environment's
ambient light settings or disable ambient light in the StandardMaterial3D
to achieve a better effect.

![../../_images/spatial_material6.png](../../_images/spatial_material6.png)

### Specular Mode

Specifies how the specular blob will be rendered. The specular blob
represents the shape of a light source reflected in the object.

- SchlickGGX: The most common blob used by PBR 3D engines nowadays.
- Toon: Creates a toon blob, which changes size depending on roughness.
- Disabled: Sometimes the blob gets in the way. Begone!

![../../_images/spatial_material7.png](../../_images/spatial_material7.png)

### Disable Ambient Light

Makes the object not receive any kind of ambient lighting that would
otherwise light it.

### Disable Fog

Makes the object unaffected by depth-based or volumetric fog. This is useful for particles or other additively blended materials that would otherwise show the shape of the mesh (even in places where it would be invisible without the fog).

### Disable Specular Occlusion

Makes the object not have its reflections reduced where they would usually be occluded.

## Vertex Color

This setting allows choosing what is done by default to vertex colors that come
from your 3D modeling application. By default, they are ignored.

![../../_images/spatial_material4.png](../../_images/spatial_material4.png)

### Use as Albedo

Choosing this option means vertex color is used as albedo color.

### Is sRGB

Most 3D modeling software will likely export vertex colors as sRGB, so toggling
this option on will help them look correct.

## Albedo

Albedo is the base color for the material, on which all the other settings
operate. When set to Unshaded, this is the only color that is visible. In
previous versions of Godot, this channel was named Diffuse. The change
of name mainly happened because, in PBR (Physically Based Rendering), this color affects many
more calculations than just the diffuse lighting path.

Albedo color and texture can be used together as they are multiplied.

Alpha channel in albedo color and texture is also used for the
object transparency. If you use a color or texture with alpha channel,
make sure to either enable transparency or alpha scissoring for it to work.

## Metallic

Godot uses a metallic model over competing models due to its simplicity.
This parameter defines how reflective the material is. The more reflective, the
less diffuse/ambient light affects the material and the more light is reflected.
This model is called "energy-conserving".

The Specular parameter is a general amount for the reflectivity (unlike
Metallic, this is not energy-conserving, so leave it at 0.5 and don't touch
it unless you need to).

The minimum internal reflectivity is 0.04, so it's impossible to make a
material completely unreflective, just like in real life.

![../../_images/spatial_material13.png](../../_images/spatial_material13.png)

## Roughness

Roughness affects the way reflection happens. A value of 0 makes it a
perfect mirror while a value of 1 completely blurs the reflection (simulating
natural microsurfacing). Most common types of materials can be achieved with
the right combination of Metallic and Roughness.

![../../_images/spatial_material14.png](../../_images/spatial_material14.png)

## Emission

Emission specifies how much light is emitted by the material (keep in mind this
does not include light surrounding geometry unless VoxelGI
or SDFGI are used). This value is added to the resulting
final image and is not affected by other lighting in the scene.

![../../_images/spatial_material15.png](../../_images/spatial_material15.png)

## Normal map

Normal mapping allows you to set a texture that represents finer shape detail.
This does not modify geometry, only the incident angle for light. In Godot,
only the red and green channels of normal maps are used for better compression
and wider compatibility.

![../../_images/spatial_material16.png](../../_images/spatial_material16.png)

Note

Godot requires the normal map to use the X+, Y+ and Z+ coordinates, this is
known as OpenGL style. If you've imported a material made to be used with
another engine it may be DirectX style, in which case the normal map needs to
be converted so its Y axis is flipped.

More information about normal maps (including a coordinate order table for
popular engines) can be found
here [http://wiki.polycount.com/wiki/Normal_Map_Technical_Details].

## Bent normal map

A bent normal map describes the average direction of ambient lighting. Unlike a
regular normal map, this is used to improve how a material reacts to lighting
rather than add surface detail.

This is achieved in two ways:

- Indirect diffuse lighting is made to match global illumination more closely.
- If specular occlusion is enabled, it is calculated using the bent normals and
ambient occlusion instead of just from ambient light.
This includes screen-space ambient occlusion (SSAO) and other sources of
ambient occlusion.

![../../_images/spatial_material_bentnormals.png](../../_images/spatial_material_bentnormals.png)

Godot only uses the red and green channels of a bent normal map for better
compression and wider compatibility.

When creating a bent normal map, there are three things required for it to
work correctly in Godot:

- A cosine distribution of rays has to be used when baking.
- The texture must be created in tangent space.
- The bent normal map needs to use the X+, Y+, and Z+ coordinates, this is
known as OpenGL style. If you've imported a material made to be used with
another engine it may be DirectX style, in which case the bent normal map
needs to be converted so its Y axis is flipped. This can be achieved by
setting the green channel under the Channel Remap section to
Inverted Green in the import dock.

Note

A bent normal map is different from a regular normal map. The two are not
interchangeable.

## Rim

Some fabrics have small micro-fur that causes light to scatter around it. Godot
emulates this with the Rim parameter. Unlike other rim lighting implementations,
which just use the emission channel, this one actually takes light into account
(no light means no rim). This makes the effect considerably more believable.

![../../_images/spatial_material17.png](../../_images/spatial_material17.png)

Rim size depends on roughness, and there is a special parameter to specify how
it must be colored. If Tint is 0, the color of the light is used for the
rim. If Tint is 1, then the albedo of the material is used. Using
intermediate values generally works best.

## Clearcoat

The Clearcoat parameter is used to add a secondary pass of transparent coat
to the material. This is common in car paint and toys. In practice, it's a
smaller specular blob added on top of the existing material.

![../../_images/clearcoat_comparison.png](../../_images/clearcoat_comparison.png)

## Anisotropy

This changes the shape of the specular blob and aligns it to tangent space.
Anisotropy is commonly used with hair, or to make materials such as brushed
aluminum more realistic. It works especially well when combined with flowmaps.

![../../_images/spatial_material18.png](../../_images/spatial_material18.png)

## Ambient Occlusion

It is possible to specify a baked ambient occlusion map. This map affects how
much ambient light reaches each surface of the object (it does not affect direct
light by default). While it is possible to use Screen-Space Ambient Occlusion
(SSAO) to generate ambient occlusion, nothing beats the quality of a well-baked
AO map. It is recommended to bake ambient occlusion whenever possible.

![../../_images/spatial_material19.png](../../_images/spatial_material19.png)

## Height

Setting a height map on a material produces a ray-marched search to emulate the
proper displacement of cavities along the view direction. This only creates an
illusion of depth, and does not add real geometry — for a height map shape used
for physics collision (such as terrain), see HeightMapShape3D. It
may not work for complex objects, but it produces a realistic depth effect for
textures. For best results, Height should be used together with normal
mapping.

![../../_images/spatial_material20.png](../../_images/spatial_material20.png)

## Subsurface Scattering

This is only available in the Forward+ renderer, not the Mobile or Compatibility
renderers.

This effect emulates light that penetrates an object's surface, is scattered,
and then comes out. It is useful to create realistic skin, marble, colored
liquids, etc.

![../../_images/spatial_material21.png](../../_images/spatial_material21.png)

## Back Lighting

This controls how much light from the lit side (visible to light) is transferred
to the dark side (opposite from the light). This works well for thin objects
such as plant leaves, grass, human ears, etc.

![../../_images/spatial_material22.png](../../_images/spatial_material22.png)

## Refraction

When refraction is enabled, Godot attempts to fetch information from behind the
object being rendered. This allows distorting the transparency in a way similar
to refraction in real life.

Remember to use a transparent albedo texture (or reduce the albedo color's alpha
channel) to make refraction visible, as refraction relies on transparency to
have a visible effect.

Refraction also takes the material roughness into account. Higher roughness
values will make the objects behind the refraction look blurrier, which
simulates real life behavior. If you can't see behind the object when refraction
is enabled and albedo transparency is reduced, decrease the material's
Roughness value.

A normal map can optionally be specified in the Refraction Texture property
to allow distorting the refraction's direction on a per-pixel basis.

![../../_images/spatial_material23.png](../../_images/spatial_material23.png)

Note

Refraction is implemented as a screen-space effect and forces the material
to be transparent. This makes the effect relatively fast, but this results
in some limitations:

- Transparency sorting
issues may occur.
- The refractive material cannot refract onto itself, or onto other
transparent materials. A refractive material behind another transparent
material will be invisible.
- Off-screen objects cannot appear in the refraction. This is most
noticeable with high refraction strength values.
- Opaque materials in front of the refractive material will appear to have
"refracted" edges, even though they shouldn't.

## Detail

Godot allows using secondary albedo and normal maps to generate a detail
texture, which can be blended in many ways. By combining this with secondary
UV or triplanar modes, many interesting textures can be achieved.

![../../_images/spatial_material24.png](../../_images/spatial_material24.png)

There are several settings that control how detail is used.

Mask: The detail mask is a black and white image used to control where the
blending takes place on a texture. White is for the detail textures, Black
is for the regular material textures, different shades of gray are for
partial blending of the material textures and detail textures.

Blend Mode: These four modes control how the textures are blended together.

- Mix: Combines pixel values of both textures. At black, only show the material texture,
at white, only show the detail texture. Values of gray create a smooth blend between
the two.
- Add: Adds pixel values of one Texture with the other. Unlike mix mode
both textures are completely mixed at white parts of a mask and not at gray
parts. The original texture is mostly unchanged at black
- Sub: Subtracts pixel values of one texture with the other. The second
texture is completely subtracted at white parts of a mask with only a little
subtraction in black parts, gray parts being different levels of subtraction
based on the exact texture.
- Mul: Multiplies the RGB channel numbers for each pixel from the top texture
with the values for the corresponding pixel from the bottom texture.

Albedo: This is where you put an albedo texture you want to blend. If nothing
is in this slot it will be interpreted as white by default.

Normal: This is where you put a normal texture you want to blend. If nothing is
in this slot it will be interpreted as a flat normal map. This can still be used
even if the material does not have normal map enabled.

## UV1 and UV2

Godot supports two UV channels per material. Secondary UV is often useful for
ambient occlusion or emission (baked light). UVs can be scaled and offset,
which is useful when using repeating textures.

### Triplanar Mapping

Triplanar mapping is supported for both UV1 and UV2. This is an alternative way
to obtain texture coordinates, sometimes called "Autotexture". Textures are
sampled in X, Y and Z and blended by the normal. Triplanar mapping can be
performed in either world space or object space.

In the image below, you can see how all primitives share the same material with
world triplanar, so the brick texture continues smoothly between them.

![../../_images/spatial_material25.png](../../_images/spatial_material25.png)

### World Triplanar

When using triplanar mapping, it is computed in object local space. This
option makes it use world space instead.

## Sampling

### Filter

The filtering method for the textures used by the material. See this page
for a full list of options and their description.

### Repeat

if the textures used by the material repeat, and how they repeat. See this page
for a full list of options and their description.

## Shadows

### Disable Receive Shadows

Makes the object not receive any kind of shadow that would otherwise
be cast onto it.

### Shadow to Opacity

Lighting modifies the alpha so shadowed areas are opaque and non-shadowed
areas are transparent. Useful for overlaying shadows onto a camera feed in AR.

## Billboard

### Billboard Mode

Enables billboard mode for drawing materials. This controls how the object
faces the camera:

- Disabled: Billboard mode is disabled.
- Enabled: Billboard mode is enabled. The object's -Z axis will always
face the camera's viewing plane.
- Y-Billboard: The object's X axis will always be aligned with the camera's viewing plane.
- Particle Billboard: Most suited for particle systems, because it allows
specifying flipbook animation.

![../../_images/spatial_material9.png](../../_images/spatial_material9.png)

The Particles Anim section is only visible when the billboard mode is Particle Billboard.

### Billboard Keep Scale

Enables scaling a mesh in billboard mode.

## Grow

Grows the object vertices in the direction pointed by their normals:

![../../_images/spatial_material10.png](../../_images/spatial_material10.png)

This is commonly used to create cheap outlines. Add a second material pass,
make it black and unshaded, reverse culling (Cull Front), and add some grow:

![../../_images/spatial_material11.png](../../_images/spatial_material11.png)

Note

For Grow to work as expected, the mesh must have connected faces with shared
vertices, or "smooth shading". If the mesh has disconnected faces with unique
vertices, or "flat shading", the mesh will appear to have gaps when using Grow.

Note that in Godot 4.5 onwards, stencil buffer-based outlines are available
using the Outline stencil mode.
This can be used as an alternative to Grow for outlines.

## Transform

### Fixed Size

This causes the object to be rendered at the same size no matter the distance.
This is useful mostly for indicators (no depth test and high render priority)
and some types of billboards.

### Use Point Size

This option is only effective when the geometry rendered is made of points
(generally it's made of triangles when imported from 3D modeling software). If
so, then those points can be resized (see below).

### Point Size

When drawing points, specify the point size in pixels.

### Use Particle Trails

This is only available in the Forward+ and Mobile renderers, not the Compatibility
renderer.

If true, enables parts of the shader required for GPUParticles3D trails to function.
This also requires using a mesh with appropriate skinning, such as RibbonTrailMesh
or TubeTrailMesh. Enabling this feature outside of materials used in GPUParticles3D
meshes will break material rendering.

### Use Z Clip Scale

Scales the object being rendered towards the camera to avoid clipping into things
like walls. This is intended to be used for objects that are fixed with respect to
the camera like player arms, tools, etc. Lighting and shadows will continue to work
correctly when this setting is adjusted, but screen-space effects like SSAO and SSR
may break with lower scales. Therefore, try to keep this setting as close to 1.0 as
possible.

### Use FOV Override

Overrides the Camera3D's field of view angle (in degrees).

Note

This behaves as if the field of view is set on a Camera3D with
Camera3D.keep_aspect set to Camera3D.KEEP_HEIGHT. Additionally, it may not
look correct on a non-perspective camera where the field of view setting is
ignored.

## Proximity and Distance Fade

Godot allows materials to fade by proximity to each other as well as depending
on the distance from the viewer. Proximity fade is useful for effects such as
soft particles or a mass of water with a smooth blending to the shores.

![../../_images/spatial_material_proxfade.gif](../../_images/spatial_material_proxfade.gif)

Distance fade is useful for light shafts or indicators that are only present
after a given distance.

Keep in mind enabling proximity fade or distance fade with Pixel Alpha mode
enables alpha blending. Alpha blending is more GPU-intensive and can cause
transparency sorting issues. Alpha blending also disables many material
features such as the ability to cast shadows.

Note

To hide a character when they get too close to the camera, consider using
Pixel Dither or better, Object Dither (which is even faster than
Pixel Dither).

Pixel Alpha mode: The actual transparency of a pixel of the object changes
with distance to the camera. This is the most effect, but forces the material
into the transparency pipeline (which leads, for example, to no shadows).

![../../_images/standart_material_distance_fade_pixel_alpha_mode.png](../../_images/standart_material_distance_fade_pixel_alpha_mode.png)

Pixel Dither mode: What this does is sort of approximate the transparency
by only having a fraction of the pixels rendered.

![../../_images/standart_material_distance_fade_pixel_dither_mode.png](../../_images/standart_material_distance_fade_pixel_dither_mode.png)

Object Dither mode: Like the previous mode, but the calculated transparency
is the same across the entire object's surface.

![../../_images/standart_material_distance_fade_object_dither_mode.png](../../_images/standart_material_distance_fade_object_dither_mode.png)

## Stencil

Since Godot 4.5, Godot allows materials to make use of the stencil buffer.
This feature is commonly used to create outlines and X-ray effects,
which can be useful to highlight objects, especially behind walls.

The Outline and X-Ray modes assign a preconfigured stencil material
in the material's Next Pass property. The Custom mode can be used for
advanced effects.

![../../_images/material_stencil.png](../../_images/material_stencil.png)

Materials that write to the stencil buffer are always drawn in the transparent pass,
so they are subject to the usual
transparency limitations.

Note

Like with the Grow property, for the
stencil outline to work as expected, the mesh must have connected faces with
shared vertices, or "smooth shading". If the mesh has disconnected faces with
unique vertices, or "flat shading", the mesh will appear to have gaps when using
a stencil outline.

Stencil outlines render similarly to the Grow property, but won't look identical
in every scenario, especially when intersections with opaque surfaces are involved.

## Material Settings

## Render priority

The rendering order of objects can be changed, although this is mostly
useful for transparent objects (or opaque objects that perform depth draw
but no color draw, such as cracks on the floor).

Objects are sorted by an opaque/transparent queue, then render_priority,
with higher priority being drawn later. Transparent objects are also sorted by depth.

Depth testing overrules priority. Priority alone cannot force opaque objects to be drawn over each other.

## Next Pass

Setting next_pass on a material
will cause an object to be rendered again with that next material.

Materials are sorted by an opaque/transparent queue, then render_priority,
with higher priority being drawn later.

![../../_images/next_pass.png](../../_images/next_pass.png)

Depth will test equal between both materials unless the grow setting or other vertex transformations are used.
Multiple transparent passes should use render_priority to ensure correct ordering.
# 3D lights and shadows

## Introduction

Light sources emit light that mixes with the materials and produces a visible
result. Light can come from several types of sources in a scene:

- From the material itself, in the form of the emission color (though it does
not affect nearby objects unless baked or screen-space indirect lighting is enabled).
- Light nodes: DirectionalLight3D, OmniLight3D and SpotLight3D.
- Ambient light in the Environment or
Reflection probes.
- Global illumination (LightmapGI,
VoxelGI or SDFGI).

The emission color is a material property. You can read more about it
in the Standard Material 3D and ORM Material 3D tutorial.

See also

You can compare various types of lights in action using the
3D Lights and Shadows demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/lights_and_shadows].

## Light nodes

There are three types of light nodes: DirectionalLight3D,
OmniLight3D and SpotLight3D. Let's take a look at the common
parameters for lights:

![../../_images/light_params.png](../../_images/light_params.png)

Each property has a specific function:

- Color: Base color for emitted light.
- Energy: Energy multiplier. This is useful for saturating lights or working with High dynamic range lighting.
- Indirect Energy: Secondary multiplier used with indirect light (light bounces). This works with Using Lightmap global illumination, VoxelGI or SDFGI.
- Volumetric Fog Energy: Secondary multiplier used with volumetric fog. This only has an effect when volumetric fog is enabled.
- Negative: Light becomes subtractive instead of additive. It's sometimes useful to manually compensate some dark corners.
- Specular: Affects the intensity of the specular blob in objects affected by this light. At zero, this light becomes a pure diffuse light.
- Bake Mode: Sets the bake mode for the light. See Using Lightmap global illumination.
- Cull Mask: Objects that are in the selected layers below will be affected by this light.
Note that objects disabled via this cull mask will still cast shadows.
If you don't want disabled objects to cast shadows, adjust the Cast Shadow
property on the GeometryInstance3D to the desired value.

See also

See Physical light and camera units if you wish to use real world
units to configure your lights' intensity and color temperature.

## Light number limits

When using the Forward+ renderer, Godot uses a clustering approach for
real-time lighting. As many lights as desired can be added (as long as
performance allows). However, there's still a default limit of 512 clustered
elements that can be present in the current camera view. A clustered element is
an omni light, a spot light, a decal or a
reflection probe. This limit can be increased by adjusting
Max Clustered Elements
in Project Settings > Rendering > Limits > Cluster Builder.

When using the Mobile renderer, there is a limitation of 8 OmniLights + 8 SpotLights
per mesh resource. There is also a limit of 256 OmniLights + 256 SpotLights that
can be rendered in the current camera view. These limits currently cannot be changed.

When using the Compatibility renderer, up to 8 OmniLights + 8 SpotLights can be
rendered per mesh resource. This limit can be increased in the advanced Project
Settings by adjusting
Max Renderable Elements
and/or Max Lights per Object
in Rendering > Limits > OpenGL, at the cost of performance and longer shader
compilation times. The limit can also be decreased to reduce shader compilation
times and improve performance slightly.

With all rendering methods, up to 8 DirectionalLights can be visible at a time.
However, each additional DirectionalLight with shadows enabled will reduce the
effective shadow resolution of each DirectionalLight. This is because
directional shadow atlas is shared between all lights.

If the rendering limit is exceeded, lights will start popping in and out during
camera movement, which can be distracting. Enabling Distance Fade on light
nodes can help reduce this issue while also improving performance. Splitting
your meshes into smaller portions can also help, especially for level geometry
(which also improves culling efficiency).

If you need to render more lights than possible in a given renderer,
consider using baked lightmaps with lights' bake
mode set to Static. This allows lights to be fully baked, which also makes
them much faster to render. You can also use emissive materials with any
global illumination technique
as a replacement for light nodes that emit light over a large area.

## Shadow mapping

Lights can optionally cast shadows. This gives them greater realism (light does
not reach occluded areas), but it can incur a bigger performance cost.
There is a list of generic shadow parameters, each also has a specific function:

- Enabled: Check to enable shadow mapping in this light.
- Opacity: Areas occluded are darkened by this opacity factor. Shadows are
fully opaque by default, but this can be changed to make shadows translucent
for a given light.
- Bias: When this parameter is too low, self-shadowing occurs. When too
high, shadows separate from the casters. Tweak to what works best for you.
- Normal Bias: When this parameter is too low, self-shadowing occurs. When too
high, shadows appear misaligned from the casters. Tweak to what works best for you.
- Transmittance Bias: When this parameter is too low, self-shadowing
occurs on materials that have transmittance enabled. When too high, shadows
will not affect materials that have transmittance enabled consistently. Tweak
to what works best for you.
- Reverse Cull Face: Some scenes work better when shadow mapping is rendered
with face-culling inverted.
- Blur: Multiplies the shadow blur radius for this light. This works with
both traditional shadow mapping and contact-hardening shadows (lights with
Angular Distance or Size greater than 0.0). Higher values result
in softer shadows, which will also appear to be more temporally stable for
moving objects. The downside of increasing shadow blur is that it will make
the grainy pattern used for filtering more noticeable.
See also Shadow filter mode.
- Caster Mask: Shadows are only cast by objects in these layers. Note that
this mask does not affect which objects shadows are cast onto.

![../../_images/lights_and_shadows_blur.png](../../_images/lights_and_shadows_blur.png)

### Tweaking shadow bias

Below is an image of what tweaking bias looks like. Default values work for most
cases, but in general, it depends on the size and complexity of geometry.

If the Shadow Bias or Shadow Normal Bias is set too low for a given light,
the shadow will be "smeared" onto the objects. This will cause the light's
intended appearance to darken, and is called shadow acne:

![../../_images/lights_and_shadows_acne.png](../../_images/lights_and_shadows_acne.png)

On the other hand, if the Shadow Bias or Shadow Normal Bias is set too
high for a given light, the shadow may appear to be disconnected from the
object. This is called peter-panning:

![../../_images/lights_and_shadows_peter_panning.png](../../_images/lights_and_shadows_peter_panning.png)

In general, increasing Shadow Normal Bias is preferred over increasing
Shadow Bias. Increasing Shadow Normal Bias does not cause as much
peter-panning as increasing Shadow Bias, but it can still resolve
most shadow acne issues efficiently. The downside of increasing Shadow Normal
Bias is that it can make shadows appear thinner for certain objects.

Any sort of bias issues can be fixed by
increasing the shadow map resolution,
at the cost of decreased performance.

Note

Tweaking shadow mapping settings is an art – there are no "one size fits
all" settings. To achieve the best visuals, you may need to use different
shadow bias values on a per-light basis.

Note on Appearance Changes: When enabling shadows on a light, be aware that the light's
appearance might change compared to when it's rendered without shadows in the compatibility
renderer. Due to limitations with older mobile devices, shadows are implemented using a multi-pass
rendering approach so lights with shadows are rendered in sRGB space instead of linear space.
This change in rendering space can sometimes drastically alter the light's appearance. To achieve a similar
appearance to an unshadowed light, you may need to adjust the light's energy setting.

## Directional light

This is the most common type of light and represents a light source very far
away (such as the sun). It is also the cheapest light to compute and should be
used whenever possible (although it's not the cheapest shadow-map to compute,
but more on that later).

Directional light models an infinite number of parallel light rays
covering the whole scene. The directional light node is represented by a big arrow which
indicates the direction of the light rays. However, the position of the node
does not affect the lighting at all and can be anywhere.

![../../_images/light_directional.png](../../_images/light_directional.png)

Every face whose front-side is hit by the light rays is lit, while the others
stay dark. Unlike most other light types, directional lights don't have specific
parameters.

The directional light also offers an Angular Distance property, which
determines the light's angular size in degrees. Increasing this above 0.0
will make shadows softer at greater distances from the caster, while also
affecting the sun's appearance in procedural sky materials. This is called a
contact-hardening shadow (also known as PCSS).

For reference, the angular distance of the Sun viewed from the Earth is
approximately 0.5. This kind of shadow is expensive, so check the
recommendations in PCSS recommendations if setting
this value above 0.0 on lights with shadows enabled.

### Directional shadow mapping

To compute shadow maps, the scene is rendered (only depth) from an orthogonal
point of view that covers the whole scene (or up to the max distance). There is,
however, a problem with this approach because objects closer to the camera
receive low-resolution shadows that may appear blocky.

To fix this, a technique named Parallel Split Shadow Maps (PSSM) is used.
This splits the view frustum in 2 or 4 areas. Each area gets its own shadow map.
This allows small areas close to the viewer to have the same shadow resolution
as a huge, far-away area. When shadows are enabled for DirectionalLight3D, the
default shadow mode is PSSM with 4 splits. In scenarios where an object is large
enough to appear in all four splits, it results in increased draw calls. Specifically,
such an object will be rendered five times in total: once for each of the four shadow
splits and once for the final scene rendering. This can impact performance, understanding
this behavior is important for optimizing your scene and managing performance expectations.

![../../_images/lights_and_shadows_pssm_explained.png](../../_images/lights_and_shadows_pssm_explained.png)

With this, shadows become more detailed:

![../../_images/lights_and_shadows_directional_mode.png](../../_images/lights_and_shadows_directional_mode.png)

To control PSSM, a number of parameters are exposed:

![../../_images/lights_and_shadows_directional_shadow_params.png](../../_images/lights_and_shadows_directional_shadow_params.png)

Each split distance is controlled relative to the camera far (or shadow
Max Distance if greater than 0.0). 0.0 is the eye position and
1.0 is where the shadow ends at a distance. Splits are in-between.
Default values generally work well, but tweaking the first split a bit is common
to give more detail to close objects (like a character in a third-person game).

Always make sure to set a shadow Max Distance according to what the scene
needs. A lower maximum distance will result in better-looking shadows and better
performance, as fewer objects will need to be included in shadow rendering. You
can also adjust Fade Start to control how aggressive the shadow fade-out
should be at a distance. For scenes where the Max Distance fully covers the
scene at any given camera position, you can increase Fade Start to 1.0
to prevent the shadow from fading at a distance. This should not be done in
scenes where Max Distance doesn't fully cover the scene, as the shadow will
appear to be suddenly cut off at a distance.

Sometimes, the transition between a split and the next can look bad. To fix
this, the Blend Splits option can be turned on, which sacrifices detail and
performance in exchange for smoother transitions:

![../../_images/blend_splits.png](../../_images/blend_splits.png)

The Shadow > Normal Bias parameter can be used to fix special cases of
self-shadowing when objects are perpendicular to the light. The only downside is
that it makes the shadow a bit thinner. Consider increasing Shadow > Normal
Bias before increasing Shadow > Bias in most situations.

Lastly, Pancake Size is a property that can be adjusted to fix missing
shadows when using large objects with unsubdivided meshes. Only change this
value if you notice missing shadows that are not related to shadow biasing
issues.

## Omni light

Omni light is a point source that emits light spherically in all directions up to a given
radius.

![../../_images/light_omni.png](../../_images/light_omni.png)

In real life, light attenuation is an inverse function, which means omni lights don't have a radius.
This is a problem because it means computing several omni lights would become demanding.

To solve this, a Range parameter is introduced together with an attenuation function.

![../../_images/light_omni_params.png](../../_images/light_omni_params.png)

These two parameters allow tweaking how this works visually in order to find aesthetically pleasing results.

![../../_images/light_attenuation.png](../../_images/light_attenuation.png)

A Size parameter is also available in OmniLight3D. Increasing this value
will make the light fade out slower and shadows appear blurrier when far away
from the caster. This can be used to simulate area lights to an extent. This is
called a contact-hardening shadow (also known as PCSS). This kind of shadow is
expensive, so check the recommendations in
PCSS recommendations if setting this value above
0.0 on lights with shadows enabled.

![../../_images/lights_and_shadows_pcss.png](../../_images/lights_and_shadows_pcss.png)

### Omni shadow mapping

Omni light shadow mapping is relatively straightforward. The main issue that
needs to be considered is the algorithm used to render it.

Omni Shadows can be rendered as either Dual Paraboloid or Cube mapped.
Dual Paraboloid renders quickly, but can cause deformations, while Cube
is more correct, but slower. The default is Cube, but consider changing it
to Dual Paraboloid for lights where it doesn't make much of a visual
difference.

![../../_images/lights_and_shadows_dual_parabolid_vs_cubemap.png](../../_images/lights_and_shadows_dual_parabolid_vs_cubemap.png)

If the objects being rendered are mostly irregular and subdivided, Dual
Paraboloid is usually enough. In any case, as these shadows are cached in a
shadow atlas (more on that at the end), it may not make a difference in
performance for most scenes.

Omni lights with shadows enabled can make use of projectors. The projector
texture will multiply the light's color by the color at a given point on the
texture. As a result, lights will usually appear to be darker once a projector
texture is assigned; you can increase Energy to compensate for this.

Omni light projector textures require a special 360° panorama mapping, similar
to PanoramaSkyMaterial textures.

With the projector texture below, the following result is obtained:

![../../_images/lights_and_shadows_omni_projector_example.png](../../_images/lights_and_shadows_omni_projector_example.png)

![../../_images/lights_and_shadows_omni_projector.png](../../_images/lights_and_shadows_omni_projector.png)

Tip

If you've acquired omni projectors in the form of cubemap images, you can use
this web-based conversion tool [https://danilw.github.io/GLSL-howto/cubemap_to_panorama_js/cubemap_to_panorama.html]
to convert them to a single panorama image.

## Spot light

Spot lights are similar to omni lights, except they emit light only into a cone
(or "cutoff"). They are useful to simulate flashlights,
car lights, reflectors, spots, etc. This type of light is also attenuated towards the
opposite direction it points to.

Spot lights share the same Range, Attenuation and Size as OmniLight3D,
and add two extra parameters:

- Angle: The aperture angle of the light.
- Angle Attenuation: The cone attenuation, which helps soften the cone borders.

### Spot shadow mapping

Spots feature the same parameters as omni lights for shadow mapping. Rendering
spot shadow maps is significantly faster compared to omni lights, as only one
shadow texture needs to be rendered (instead of rendering 6 faces, or 2 in dual
paraboloid mode).

Spot lights with shadows enabled can make use of projectors. The projector
texture will multiply the light's color by the color at a given point on the
texture. As a result, lights will usually appear to be darker once a projector
texture is assigned; you can increase Energy to compensate for this.

Unlike omni light projectors, a spot light projector texture doesn't need to
follow a special format to look correct. It will be mapped in a way similar to a
decal.

With the projector texture below, the following result is obtained:

![../../_images/lights_and_shadows_spot_projector_example.png](../../_images/lights_and_shadows_spot_projector_example.png)

![../../_images/lights_and_shadows_spot_projector.png](../../_images/lights_and_shadows_spot_projector.png)

Note

Spot lights with wide angles will have lower-quality shadows than spot
lights with narrow angles, as the shadow map is spread over a larger
surface. At angles wider than 89 degrees, spot light shadows will stop
working entirely. If you need shadows for wider lights, use an omni light
instead.

## Area light

Sometimes, you want lighting to come from a large area instead of a single
point. Area lights are useful for simulating soft, diffuse lighting, such as
light coming from a window or a lit billboard.

Godot provides the AreaLight3D node for this purpose, which emits
light from a rectangular area. The node only emits light and has no other visual
representation in the scene. The screenshots below use a Sprite3D
node as a child of the area light for visualization purposes.

Warning

This type of light is the most expensive to render in real-time. It should
be used sparingly, especially when shadows are enabled.
Consider using them only for cinematics or when targeting high-end devices.

In Forward+, as soon as one area light is visible in the view frustum, it
incurs an additional performance cost on all rendered objects in the
scene, even those that are not reached by an area light. This tradeoff
allows for a greater number of area lights to be rendered (clustered
lighting).

In Mobile and Compatibility, only objects that are reached by an area light
incur an additional performance cost.

Area lights can also cast shadows, with variable penumbra simulated using
PCSS by default. The size
of this penumbra can be controlled with the Light3D Size property. This
effect can be quite demanding, so it can be turned off by setting Size to
0.0.

Note

Shadows cast by an area light may look incorrect if the object casting shadows
doesn't have enough subdivisions and it's very close to the area light.
This is the same limitation as Dual Paraboloid shadow mode on an omni light.

![../../_images/lights_and_shadows_area_example.png](../../_images/lights_and_shadows_area_example.png)

Note

Since area lights are difficult to simulate in a real-time rasterized
renderer, they come with a number of limitations.

For small light sources, you will likely get better results when using point
lights. Shadows from area lights are crude approximations, as they are
calculated as if they were point lights, and may appear to be distorted at
the edges. To get a better result, make sure the meshes in the light's range
are sufficiently subdivided.

Area lights suffer from light leaking on the backside of geometry closely in
front of them at grazing angles, so be careful with where you place them.

Lastly, not all material features are fully supported; area lights are
practically limited to Lambertian diffuse and GGX specular shading, while
anisotropic materials will appear as if isotropic. Vertex shading is also
not implemented for area lights.

Area lights emit light in a rectangular area defined by the Area > Size
property (not to be confused with the generic Light3D Size property). To get
a physically accurate result, you should resize this area to match the size of
the real-life light source you are trying to simulate. For example, if you are
simulating a 1-meter neon tube that is 10 centimeters wide, set the area
size to (1, 0.1) and adjust the energy accordingly.

By default, the light's energy is normalized: the larger the area, the weaker
the light. This allows you to change the area size without needing to adjust the
energy to compensate, which is useful for animation. You can disable this
behavior by unchecking Area > Normalize Energy if you want the energy to be
independent of the area size.

The rectangular area can optionally be textured. This can be effectively used to
change the light's shape into any 2D shape, or tint it in different colors. The
texture's alpha channel is treated as black (no light coming through). The area
light's texture will be visible in reflections according to the surface's
roughness. This behavior is different from omni/spot projectors, as it does not
project the texture directly onto all diffuse lighting.

When using a textures that are transparent or black toward the edges, you might
want to leave a gap of a few pixels to make sure the texture is blurred
smoothly.

![../../_images/lights_and_shadows_area_texture.png](../../_images/lights_and_shadows_area_texture.png)

Note

Changing the area light's texture at runtime can be expensive, especially if
the texture is large.

To reduce the performance impact of switching textures at runtime, make sure
each dimension of an area texture is either a multiple of 128 pixels, or a
power of two. This removes the need for a scaling pass, which slows down
texture changes. The textures don't necessarily have to be square to be
optimal. Examples of optimal texture sizes include 32×64, 128×128, and
256×384.

Textured area lights are not supported in the Compatibility renderer.

## Shadow atlas

Unlike Directional lights, which have their own shadow texture, omni and spot
lights are assigned to slots of a shadow atlas. This atlas can be configured in
the advanced Project Settings (Rendering > Lights And Shadows > Positional Shadow).

The resolution applies to the whole shadow atlas. This atlas is divided into four quadrants:

![../../_images/lights_and_shadows_shadow_quadrants.png](../../_images/lights_and_shadows_shadow_quadrants.png)

Each quadrant can be subdivided to allocate any number of shadow maps; the following is the default subdivision:

![../../_images/lights_and_shadows_shadow_quadrants2.png](../../_images/lights_and_shadows_shadow_quadrants2.png)

The shadow atlas allocates space as follows:

- The biggest shadow map size (when no subdivision is used) represents a light the size of the screen (or bigger).
- Subdivisions (smaller maps) represent shadows for lights that are further away from view and proportionally smaller.

Every frame, the following procedure is performed for all lights:

1. Check if the light is on a slot of the right size. If not, re-render it and move it to a larger/smaller slot.
2. Check if any object affecting the shadow map has changed. If it did, re-render the light.
3. If neither of the above has happened, nothing is done, and the shadow is left untouched.

If the slots in a quadrant are full, lights are pushed back to smaller slots,
depending on size and distance. If all slots in all quadrants are full, some
lights will not be able to render shadows even if shadows are enabled on them.

The default shadow allocation strategy allows rendering up to 88 lights with
shadows enabled in the camera frustum (4 + 4 + 16 + 64):

1. The first and most detailed quadrant can store 4 shadows.
2. The second quadrant can store 4 other shadows.
3. The third quadrant can store 16 shadows, with less detail.
4. The fourth and least detailed quadrant can store 64 shadows, with even less detail.

Using a higher number of shadows per quadrant allows supporting a greater amount
of total lights with shadows enabled, while also improving performance (as
shadows will be rendered at a lower resolution for each light). However,
increasing the number of shadows per quadrant comes at the cost of lower shadow
quality.

In some cases, you may want to use a different allocation strategy. For example,
in a top-down game where all lights are around the same size, you may want to
set all quadrants to have the same subdivision so that all lights have shadows
of similar quality level.

## Balancing performance and quality

Shadow rendering is a critical topic in 3D rendering performance. It's important
to make the right choices here to avoid creating bottlenecks.

Directional shadow quality settings can be changed at runtime by calling the
appropriate RenderingServer methods.

Positional (omni/spot) shadow quality settings can be changed at runtime on the
root Viewport.

### Shadow map size

High shadow resolutions result in sharper shadows, but at a significant
performance cost. It should also be noted that sharper shadows are not always
more realistic. In most cases, this should be kept at its default value of
4096 or decreased to 2048 for low-end GPUs.

If positional shadows become too blurry after decreasing the shadow map size,
you can counteract this by adjusting the
shadow atlas quadrants to contain
fewer shadows. This will allow each shadow to be rendered at a higher resolution.

### Shadow filter mode

Several shadow map quality settings can be chosen here. The default Soft Low
is a good balance between performance and quality for scenes with detailed
textures, as the texture detail will help make the dithering pattern less noticeable.

However, in projects with less detailed textures, the shadow dithering pattern
may be more visible. To hide this pattern, you can either enable
Temporal antialiasing (TAA), AMD FidelityFX Super Resolution 2.2 (FSR2),
Fast approximate antialiasing (FXAA), or increase the shadow filter quality to
Soft Medium or higher.

The Soft Very Low setting will automatically decrease shadow blur to make
artifacts from the low sample count less visible. Conversely, the Soft High
and Soft Ultra settings will automatically increase shadow blur to better
make use of the increased sample count.

![../../_images/lights_and_shadows_filter_quality.png](../../_images/lights_and_shadows_filter_quality.png)

### 16-bits versus 32-bit

By default, Godot uses 16-bit depth textures for shadow map rendering. This is
recommended in most cases as it performs better without a noticeable difference
in quality.

If 16 Bits is disabled, 32-bit depth textures will be used instead. This
can result in less artifacting in large scenes and large lights with shadows
enabled. However, the difference is often barely visible, yet this can have a
significant performance cost.

### Light/shadow distance fade

OmniLight3D and SpotLight3D offer several properties to hide distant lights.
This can improve performance significantly in large scenes with dozens of lights
or more.

- Enabled: Controls whether distance fade (a form of LOD)
is enabled. The light will fade out over Begin + Length, after which it
will be culled and not sent to the shader at all. Use this to reduce the number
of active lights in a scene and thus improve performance.
- Begin: The distance from the camera at which the light begins to fade away
(in 3D units).
- Shadow: The distance from the camera at which the shadow begins to fade away
(in 3D units). This can be used to fade out shadows sooner compared to the light,
further improving performance. Only available if shadows are enabled for the light.
- Length: The distance over which the light and shadow fades (in 3D units).
The light becomes slowly more transparent over this distance and is completely
invisible at the end. Higher values result in a smoother fade-out transition,
which is more suited when the camera moves fast.

### PCSS recommendations

Percentage-closer soft shadows (PCSS) provide a more realistic shadow mapping
appearance, with the penumbra size varying depending on the distance between the
caster and the surface receiving the shadow. This comes at a high performance
cost, especially for directional lights.

To avoid performance issues, it's recommended to:

- Only use a handful of lights with PCSS shadows enabled at a given time. The
effect is generally most visible on large, bright lights. Secondary light
sources that are more faint usually don't benefit much from using PCSS
shadows.
- Provide a setting for users to disable PCSS shadows. On directional lights,
this can be done by setting the DirectionalLight3D's
light_angular_distance property to 0.0 in a script. On positional
lights, this can be done by setting the OmniLight3D or SpotLight3D's
light_size property to 0.0 in a script.

### Projector filter mode

The way projectors are rendered also has an impact on performance. The
Rendering > Textures > Light Projectors > Filter advanced project setting
lets you control how projector textures should be filtered. Nearest/Linear do
not use mipmaps, which makes them faster to render. However, projectors will
look grainy at distance. Nearest/Linear Mipmaps will look smoother at a
distance, but projectors will look blurry when viewed from oblique angles. This
can be resolved by using Nearest/Linear Mipmaps Anisotropic, which is the
highest-quality mode, but also the most expensive.

If your project has a pixel art style, consider setting the filter to one of the
Nearest values so that projectors use nearest-neighbor filtering. Otherwise,
stick to Linear.
# Using decals

Note

Decals are only supported in the Forward+ and Mobile renderers, not the
Compatibility renderer.

If using the Compatibility renderer, consider using Sprite3D as an alternative
for projecting decals onto (mostly) flat surfaces.

Decals are projected textures that apply on opaque or transparent surfaces in
3D. This projection happens in real-time and doesn't rely on mesh generation.
This allows you to move decals every frame with only a small performance impact,
even when applied on complex meshes.

While decals cannot add actual geometry detail onto the projected surface,
decals can still make use of physically-based rendering to provide similar
properties to full-blown PBR materials.

On this page, you'll learn:

- How to set up decals in the 3D editor.
- How to create decals during gameplay in a 3D scene (such as bullet impacts).
- How to balance decal configuration between performance and quality.

See also

The Godot demo projects repository contains a
3D decals demo [https://github.com/godotengine/godot-demo-projects/tree/master/3d/decals].

If you're looking to write arbitrary 3D text on top of a surface, use
3D text placed close to a surface instead of a Decal node.

## Use cases

### Static decoration

Sometimes, the fastest way to add texture detail to a scene is to use decals.
This is especially the case for organic detail, such as patches of dirt or sand
scattered on a large surface. Decals can help break up texture repetition in
scenes and make patterns look more natural. On a smaller scale, decals can also
be used to create detail variations for objects. For example, decals can be used
to add nuts and bolts on top of hard-surface geometry.

Since decals can inject their own PBR
properties on top of the projected surfaces, they can also be used to create
footprints or wet puddles.

![Dirt added on top of level geometry using decals](../../_images/decals_dirt.png)

Dirt added on top of level geometry using decals

### Dynamic gameplay elements

Decals can represent temporary or persistent gameplay effects such as bullet
impacts and explosion scorches.

Using an AnimationPlayer node or a script, decals can be made to fade over time
(and then be removed using queue_free()) to improve performance.

### Blob shadows

Blob shadows are frequently used in mobile projects (or to follow a retro art
style), as real-time lighting tends to be too expensive on low-end mobile
devices. However, when relying on baked lightmaps with fully baked lights,
dynamic objects will not cast any shadow from those lights. This makes dynamic
objects in lightmapped scenes look flat in comparison to real-time lighting,
with dynamic objects almost looking like they're floating.

Thanks to blob shadows, dynamic objects can still cast an approximative shadow.
Not only this helps with depth perception in the scene, but this can also be a
gameplay element, especially in 3D platformers. The blob shadow's length can be
extended to let the player know where they will land if they fall straight down.

Even with real-time lighting, blob shadows can still be useful as a form of
ambient occlusion for situations where SSAO is too expensive or too unstable due
to its screen-space nature. For example, vehicles' underside shadows are
well-represented using blob shadows.

![Blob shadow under object comparison](../../_images/decals_blob_shadow.png)

Blob shadow under object comparison

## Quick start guide

### Creating decals in the editor

1. Create a Decal node in the 3D editor.
2. In the inspector, expand the Textures section and load a texture in
Textures > Albedo.
3. Move the Decal node towards an object, then rotate it so the decal is visible
(and in the right orientation). If the decal appears mirrored, try to rotate
it by 180 degrees. You can double-check whether it's in the right orientation
by increasing Parameters > Normal Fade to 0.5. This will prevent the Decal
from being projected on surfaces that are not facing the decal.
4. If your decal is meant to affect static objects only, configure it to prevent
affecting dynamic objects (or vice versa). To do so, change the decal's
Cull Mask property to exclude certain layers. After doing this, modify
your dynamic objects' MeshInstance3D nodes to change their visibility layers.
For instance, you can move them from layer 1 to layer 2, then disable layer 2
in the decal's Cull Mask property.

## Decal node properties

- Extents: The size of the decal. The Y axis determines the length of the
decal's projection. Keep the projection length as short as possible to improve
culling opportunities, therefore improving performance.

### Textures

- Albedo: The albedo (diffuse/color) map to use for the decal. In
most situations, this is the texture you want to set first. If using a normal
or ORM map, an albedo map must be set to provide an alpha channel. This
alpha channel will be used as a mask to determine how much the normal/ORM maps
will affect the underlying surface.
- Normal: The normal map to use for the decal. This can be used
to increase perceived detail on the decal by modifying how light reacts to it.
The impact of this texture is multiplied by the albedo texture's alpha channel
(but not Albedo Mix).
- ORM: The Occlusion/Roughness/Metallic map to use for the decal.
This is an optimized format for storing PBR material maps. Ambient Occlusion
map is stored in the red channel, roughness map in the green channel, metallic
map in the blue channel. The impact of this texture is multiplied by the
albedo texture's alpha channel (but not Albedo Mix).
- Emission: The emission texture to use for the decal. Unlike
Albedo, this texture will appear to glow in the dark.

### Parameters

- Emission Energy: The brightness of the emission texture.
- Modulate: Multiplies the color of the albedo and emission textures. Use
this to tint decals (e.g. for paint decals, or to increase variation by
randomizing each decal's modulation).
- Albedo Mix: The opacity of the albedo texture. Unlike using an albedo
texture with a more transparent alpha channel, decreasing this value below
1.0 does not reduce the impact of the normal/ORM texture on the
underlying surface. Set this to 0.0 when creating normal/ORM-only decals
such as footsteps or wet puddles.
- Normal Fade: Fades the Decal if the angle between the Decal's
AABB and the target surface becomes too large.
A value of 0.0 projects the decal regardless of angle, while a value of 0.999
limits the decal to surfaces that are nearly perpendicular. Setting Normal
Fade to a value greater than 0.0 has a small performance cost due to the
added normal angle computations.

### Vertical Fade

- Upper Fade: The curve over which the decal will fade as the surface gets
further from the center of the AABB
(towards the decal's projection angle). Only positive values are valid.
- Lower Fade: The curve over which the decal will fade as the surface gets
further from the center of the AABB (away
from the decal's projection angle). Only positive values are valid.

### Distance Fade

- Enabled: Controls whether distance fade (a form of LOD)
is enabled. The decal will fade out over Begin + Length, after which it
will be culled and not sent to the shader at all. Use this to reduce the number
of active decals in a scene and thus improve performance.
- Begin: The distance from the camera at which the decal begins to fade away
(in 3D units).
- Length: The distance over which the decal fades (in 3D units). The decal
becomes slowly more transparent over this distance and is completely invisible
at the end. Higher values result in a smoother fade-out transition, which is
more suited when the camera moves fast.

### Cull Mask

- Cull Mask: Specifies which VisualInstance3D layers this decal will project
on. By default, decals affect all layers. This is used so you can specify which
types of objects receive the decal and which do not. This is especially useful
so you can ensure that dynamic objects don't accidentally receive a Decal
intended for the terrain under them.

## Decal rendering order

By default, decals are ordered based on the size of their AABB and the distance to the camera. AABBs that are
closer to the camera are rendered first, which means that decal rendering order
can sometimes appear to change depending on camera position if some decals are
positioned at the same location.

To resolve this, you can adjust the Sorting Offset property in the
VisualInstance3D section of the Decal node inspector. This offset is not a
strict priority order, but a guideline that the renderer will use as the AABB
size still affects how decal sorting works. Therefore, higher values will
always result in the decal being drawn above other decals with a lower sorting
offset.

If you want to ensure a decal is always rendered on top of other decals,
you need to set its Sorting Offset property to a positive value greater than
the AABB length of the largest decal that may overlap it. To make this decal
drawn behind other decals instead, set the Sorting Offset to the same
negative value.

![VisualInstance3D Sorting Offset comparison on Decals](../../_images/decals_sorting_offset.png)

VisualInstance3D Sorting Offset comparison on Decals

## Tweaking performance and quality

Decal rendering performance is mostly determined by their screen coverage, but
also their number. In general, a few large decals that cover up most of the
screen will be more expensive to render than many small decals that are
scattered around.

To improve rendering performance, you can enable the Distance Fade property
as described above. This will make distant decals fade out when they are far
away from the camera (and may have little to no impact on the final scene
rendering). Using node groups, you can also prevent non-essential decorative
decals from spawning based on user configuration.

The way decals are rendered also has an impact on performance. The
Rendering > Textures > Decals > Filter
advanced project setting lets you control how decal
textures should be filtered. Nearest/Linear does not use mipmaps. However,
decals will look grainy at a distance. Nearest/Linear Mipmaps will look
smoother at a distance, but decals will look blurry when viewed from oblique
angles. This can be resolved by using Nearest/Linear Mipmaps Anisotropic,
which provides the highest quality, but is also slower to render.

If your project has a pixel art style, consider setting the filter to one of the
Nearest values so that decals use nearest-neighbor filtering. Otherwise,
stick to Linear.

## Limitations

Decals cannot affect material properties other than the ones listed above,
such as height (for parallax mapping).

For performance reasons, decals use purely fixed rendering logic. This means
decals cannot use custom shaders. However, custom shaders on the projected
surfaces are able to read the information that is overridden by decals on top of
them, such as roughness and metallic.

When using the Forward+ renderer, Godot uses a clustering approach for
decal rendering. As many decals as desired can be added (as long as
performance allows). However, there's still a default limit of 512 clustered
elements that can be present in the current camera view. A clustered element is
an omni light, a spot light, a decal or a
reflection probe. This limit can be increased by adjusting
Max Clustered Elements
in Project Settings > Rendering > Limits > Cluster Builder.

When using the Mobile renderer, only 8 decals can be applied on each
individual Mesh resource. If there are more decals affecting a single mesh,
not all of them will be rendered on the mesh.
# Physical light and camera units

## Why use physical light and camera units?

Godot uses arbitrary units for many physical properties that apply to light like
color, energy, camera field of view, and exposure. By default, these properties
use arbitrary units, because using accurate physical units comes with a few
tradeoffs that aren't worth it for many games. As Godot favors ease of use by
default, physical light units are disabled by default.

### Advantages of physical units

If you aim for photorealism in your project, using real world units as a basis
can help make things easier to adjust. References for real world materials,
lights and scene brightness are wildly available on websites such as
Physically Based [https://physicallybased.info/].

Using real world units in Godot can also be useful when porting a scene from
other 3D software that uses physical light units (such as Blender).

### Disadvantages of physical units

The biggest disadvantage of using physical light units is you will have to pay
close attention to the dynamic range in use at a given time. You can run into
floating point precision errors when mixing very high light intensities with
very low light intensities.

In practice, this means that you will have to manually manage your exposure
settings to ensure that you aren't over-exposing or under-exposing your scene
too much. Auto-exposure can help you balance the light in a scene to bring it
into a normal range, but it can't recover lost precision from a dynamic range
that is too high.

Using physical light and camera units will not automatically make your project
look better. Sometimes, moving away from realism can actually make a scene
look better to the human eye. Also, using physical units requires a greater
amount of rigor compared to non-physical units. Most benefits of physical units
can only be obtained if the units are correctly set to match real world
reference.

Note

Physical light units are only available in 3D rendering, not 2D.

## Setting up physical light units

Physical light units can be enabled separately from physical camera units.

To enable physical light units correctly, there are 4 steps required:

1. Enable the project setting.
2. Configure the camera.
3. Configure the environment.
4. Configure Light3D nodes.

Since physical light and camera units only require a handful of calculations to
handle unit conversion, enabling them doesn't have any noticeable performance
impact on the CPU. However, on the GPU side, physical camera units currently
enforce depth of field. This has a moderate performance impact. To alleviate
this performance impact, depth of field quality can be decreased in the advanced
Project Settings.

### Enable the project setting

Open the Project Settings, enable the Advanced toggle then enable
Rendering > Lights And Shadows > Use Physical Light Units. Restart the editor.

### Configure the camera

Warning

When physical light units are enabled and if you have a WorldEnvironment
node in your scene (i.e. the editor Environment is disabled), you must
have a CameraAttributes resource assigned to the
WorldEnvironment node. Otherwise, the 3D editor viewport will appear
extremely bright if you have a visible DirectionalLight3D node.

On the Camera3D node, you can add a CameraAttributes
resource to its Attributes property. This resource is used to control the
camera's depth of field and exposure. When using
CameraAttributesPhysical, its focal length property is also used to
adjust the camera's field of view.

When physical light units are enabled, the following additional properties
become available in CameraAttributesPhysical's Exposure section:

- Aperture: The size of the aperture of the camera, measured in f-stops. An
f-stop is a unitless ratio between the focal length of the camera and the
diameter of the aperture. A high aperture setting will result in a smaller
aperture which leads to a dimmer image and sharper focus. A low aperture
results in a wide aperture which lets in more light resulting in a brighter,
less-focused image.
- Shutter Speed: The time for shutter to open and close, measured in
inverse seconds (1/N). A lower value will let in more light leading to a
brighter image, while a higher value will let in less light leading to a
darker image. When getting or setting this property with a script, the unit
is in seconds instead of inverse seconds.
- Sensitivity: The sensitivity of camera sensors, measured in ISO. A higher
sensitivity results in a brighter image. When auto exposure is enabled, this
can be used as a method of exposure compensation. Doubling the value will
increase the exposure value (measured in EV100) by 1 stop.
- Multiplier: A non-physical exposure multiplier. Higher values will
increase the scene's brightness. This can be used for post-processing
adjustments or for animation purposes.

The default Aperture value of 16 f-stops is appropriate for outdoors at
daytime (i.e. for use with a default DirectionalLight3D). For indoor lighting, a
value between 2 and 4 is more appropriate.

Typical shutter speed used in photography and movie production is 1/50 (0.02
seconds). Night-time photography generally uses a shutter around 1/10 (0.1
seconds), while sports photography uses a shutter speed between 1/250 (0.004
seconds) and 1/1000 (0.001 seconds) to reduce motion blur.

In real life, sensitivity is usually set between 50 ISO and 400 ISO for daytime
outdoor photography depending on weather conditions. Higher values are used for
indoor or night-time photography.

Note

Unlike real life cameras, the adverse effects of increasing ISO sensitivity
or decreasing shutter speed (such as visible grain or light trails) are not
simulated in Godot.

See Setting up physical camera units
for a description of CameraAttributesPhysical properties that are also available when
not using physical light units.

### Configure the environment

Warning

The default configuration is designed for daytime outdoor scenes. Night-time
and indoor scenes will need adjustments to the DirectionalLight3D and
WorldEnvironment background intensity to look correct. Otherwise, positional
lights will be barely visible at their default intensity.

If you haven't added a WorldEnvironment and Camera3D
node to the current scene yet, do so now by clicking the 3 vertical dots at the
top of the 3D editor viewport. Click Add Sun to Scene, open the dialog again
then click Add Environment to Scene.

After enabling physical light units, a new property becomes available to edit in
the Environment resource:

- Background Intensity: The background sky's intensity in
nits [https://en.wikipedia.org/wiki/Candela_per_square_metre]
(candelas per square meter). This also affects ambient and reflected light if
their respective modes are set to Background. If a custom Background Energy
is set, this energy is multiplied by the intensity.

### Configure the light nodes

After enabling physical light units, 2 new properties become available in Light3D nodes:

- Intensity: The light's intensity in lux [https://en.wikipedia.org/wiki/Lux] (DirectionalLight3D) or
lumens [https://en.wikipedia.org/wiki/Lumen_(unit)] (OmniLight3D/SpotLight3D).
If a custom Energy is set, this energy is multiplied by the intensity.
- Temperature: The light's color temperature defined in Kelvin.
If a custom Color is set, this color is multiplied by the color temperature.

OmniLight3D/SpotLight3D intensity

Lumens are a measure of luminous flux, which is the total amount of visible
light emitted by a light source per unit of time.

For SpotLight3Ds, we assume that the area outside the visible cone is surrounded
by a perfect light absorbing material. Accordingly, the apparent brightness of
the cone area does not change as the cone increases and decreases in size.

A typical household lightbulb can range from around 600 lumens to 1200 lumens.
A candle is about 13 lumens, while a streetlight can be approximately 60000 lumens.

DirectionalLight3D intensity

Lux is a measure pf luminous flux per unit area, it is equal to one lumen per
square metre. Lux is the measure of how much light hits a surface at a given
time.

With DirectionalLight3D, on a clear sunny day, a surface in direct sunlight may
receive approximately 100000 lux. A typical room in a home may receive
approximately 50 lux, while the moonlit ground may receive approximately 0.1
lux.

Color temperature

6500 Kelvin is white. Higher values result in colder (bluer) colors, while lower
values result in warmer (more orange) colors.

The sun on a cloudy day is approximately 6500 Kelvin. On a clear day, the sun is
between 5500 to 6000 Kelvin. On a clear day at sunrise or sunset, the sun ranges
to around 1850 Kelvin.

![Color temperature chart from 1,000 Kelvin (left) to 12,500 Kelvin (right)](../../_images/physical_light_units_color_temperature_chart.png)

Color temperature chart from 1,000 Kelvin (left) to 12,500 Kelvin (right)

Other Light3D properties such as Energy and Color remain editable for
animation purposes, and when you occasionally need to create lights with
non-realistic properties.

## Setting up physical camera units

Physical camera units can be enabled separately from physical light units.

After adding a CameraAttributesPhysical resource to the Camera
Attributes property of a Camera3D nodes, some properties such as FOV will
no longer be editable. Instead, these properties are now governed by the
CameraAttributesPhysical's properties, such as focal length and aperture.

CameraAttributesPhysical offers the following properties in its Frustum section:

- Focus Distance: Distance from camera of object that will be in focus,
measured in meters. Internally, this will be clamped to be at least 1
millimeter larger than the Focal Length.
- Focal Length: Distance between camera lens and camera aperture, measured
in millimeters. Controls field of view and depth of field. A larger focal
length will result in a smaller field of view and a narrower depth of field
meaning fewer objects will be in focus. A smaller focal length will result in
a wider field of view and a larger depth of field, which means more objects will be
in focus. This property overrides the Camera3D's FOV and Keep Aspect
properties, making them read-only in the inspector.
- Near/Far: The near and far clip distances in meters. These behave the same
as the Camera3D properties of the same name. Lower Near values allow the
camera to display objects that are very close, at the cost of potential
precision (Z-fighting) issues in the distance. Higher Far values allow the
camera to see further away, also at the cost of potential precision
(Z-fighting) issues in the distance.

The default focal length of 35 mm corresponds to a wide angle lens. It still
results in a field of view that is noticeably narrower compared to the default
"practical" vertical FOV of 75 degrees. This is because non-gaming use cases
such as filmmaking and photography favor using a narrower field of view for a
more cinematic appearance.

Common focal length values used in filmmaking and photography are:

- Fisheye (ultrawide angle): Below 15 mm. Nearly no depth of field visible.
- Wide angle: Between 15 mm and 50 mm. Reduced depth of field.
- Standard: Between 50 mm and 100 mm. Standard depth of field.
- Telephoto: Greater than 100 mm. Increased depth of field.

Like when using the Keep Height aspect mode, the effective field of view
depends on the viewport's aspect ratio, with wider aspect ratios automatically
resulting in a wider horizontal field of view.

Automatic exposure adjustment based on the camera's average brightness level can
also be enabled in the Auto Exposure section, with the following properties:

- Min Sensitivity: The darkest brightness the camera is allowed to get to,
measured in EV100.
- Max Sensitivity: The brightest the camera is allowed to get to, measured in EV100.
- Speed: The speed of the auto exposure effect. Affects the time needed for
the camera to perform auto exposure. Higher values allow for faster
transitions, but the resulting adjustments may look distracting depending on
the scene.
- Scale: The scale of the auto exposure effect. Affects the intensity of
auto exposure.

EV100 is an exposure value (EV) measured at an ISO sensitivity of 100. See
this table [https://en.wikipedia.org/wiki/Exposure_value#Tabulated_exposure_values]
for common EV100 values found in real life.
# Particle systems (3D)

This section of the tutorial covers (3D) GPU-accelerated particle systems. Most of the things
discussed here apply to CPU particles as well.

## Introduction

You can use particle systems to simulate complex physical effects like fire, sparks,
smoke, magical effects, and many more. They are very well suited for creating dynamic and organic
behavior and adding "life" to your scenes.

The idea is that a particle is emitted at a fixed interval and with a fixed lifetime. During
its lifetime, every particle will have the same base behavior. What makes each particle different
from the others and creates the organic look is the randomness that you can add to most of its
parameters and behaviors.

Every particle system you create in Godot consists of two main parts: particles and emitters.

### Particles

A particle is the visible part of a particle system. It's what you see on the screen when a particle
system is active: The tiny specks of dust, the flames of a fire, the glowing orbs of a magical
effect. You can have anywhere between a couple hundred and tens of thousands of particles in a
single system. You can randomize a particle's size, its speed and movement direction, and change its
color over the course of its lifetime. When you think of a fire, you can think of all the little
embers flying away from it as individual particles.

### Emitters

An emitter is what's creating the particles. Emitters are usually not visible, but they can have
a shape. That shape controls where and how particles are spawned, for example whether they should fill
a room like dust or shoot away from a single point like a fountain. Going back to the fire example,
an emitter would be the heat at the center of the fire that creates the embers and the flames.

### Node overview

![A list of nodes related to 3D particles](../../../_images/particle_nodes.png)

All 3D particle nodes available in Godot

There are two types of 3D particle systems in Godot: GPUParticles3D, which are processed on the GPU,
and CPUParticles3D, which are processed on the CPU.

CPU particle systems are less flexible than their GPU counterpart, but they work on a wider range of hardware and
provide better support for older devices and mobile phones. Because they are processed on the CPU,
they are not as performant as GPU particle systems and can't render as many individual particles.
In addition they currently do not have all the available options GPU particles have for control.

GPU particle systems run on the GPU and can render hundreds of thousands of particles on modern
hardware. You can write custom particle shaders for them, which makes them very flexible. You can
also make them interact with the environment by using attractor and collision nodes.

There are three particle attractor nodes: GPUParticlesAttractorBox3D, GPUParticlesAttractorSphere3D,
and GPUParticlesAttractorVectorField3D. An attractor node applies a force to all particles
in its reach and pulls them closer or pushes them away based on the direction of that force.

There are several particle collision nodes. GPUParticlesCollisionBox3D and
GPUParticlesCollisionSphere3D are the simple ones. You can use them to create basic
shapes like boxes, a floor, or a wall that particles collide with. The other two nodes provide
more complex collision behavior. The GPUParticlesCollisionSDF3D is useful when you want
indoor scenes to collide with particles without having to create all the individual box and sphere
colliders by hand. If you want particles to collide with large outdoor scenes, you would use the
GPUParticlesCollisionHeightField3D node. It creates a heightmap of your world and the
objects in it and uses that for large-scale particle collisions.

## Basic usage

- Creating a 3D particle system
- 3D Particle system properties
- Process material properties
- Particle flags
- Spawn
- Accelerations
- Display
- Collision
- Sub-emitter
- Customizing the process material

## Advanced topics

- Particle sub-emitters
- 3D Particle trails
- Particle turbulence
- 3D Particle attractors
- 3D Particle collisions
- Complex emission shapes
# Creating a 3D particle system

![../../../_images/particle_node_new.png](../../../_images/particle_node_new.png)

Required particle node properties

To get started with particles, the first thing we need to do is add a GPUParticles3D
node to the scene. Before we can actually see any particles, we have to set up two parameters on the node:
the Process Material and at least one Draw Pass.

## The process material

To add a process material to your particles node, go to Process Material in the inspector panel.
Click on the box next to Process Material and from the dropdown menu select New ParticleProcessMaterial.

![../../../_images/particle_new_process_material.png](../../../_images/particle_new_process_material.png)

Creating a process material

ParticleProcessMaterial is a special kind of material. We don't use it to draw any objects.
We use it to update particle data and behavior on the GPU instead of the CPU, which comes with a massive performance
boost. A click on the newly added material displays a long list of properties that you can set to
control each particle's behavior.

## Draw passes

![../../../_images/particle_first_draw_pass.png](../../../_images/particle_first_draw_pass.png)

At least one draw pass is required

In order to render any particles, at least one draw pass needs to be defined. To do that, go to
Draw Passes in the inspector panel. Click on the box next to Pass 1 and select New QuadMesh
from the dropdown menu. After that, click on the mesh and set its Size to 0.1 for both x
and y. Reducing the mesh's size makes it a little easier to tell the individual particle
meshes apart at this stage.

You can use up to 4 draw passes per particle system. Each pass can render a different
mesh with its own unique material. All draw passes use the data that is computed by the process material,
which is an efficient method for composing complex effects: Compute particle
behavior once and feed it to multiple render passes.

![tutorials/3d/particles/img/particle_two_draw_passes.png](tutorials/3d/particles/img/particle_two_draw_passes.png)

Using multiple draw passes: yellow rectangles (pass1) and blue spheres (pass 2)

If you followed the steps above, your particle system should now be emitting particles in a waterfall-like fashion,
making them move downwards and disappear after a few seconds. This is the foundation for all
particle effects. Take a look at the documentation for particle and
particle material properties to
learn how to make particle effects more interesting.

![tutorials/3d/particles/img/particle_basic_system.png](tutorials/3d/particles/img/particle_basic_system.png)

## Particle conversion

![../../../_images/particle_convert_cpu.png](../../../_images/particle_convert_cpu.png)

Turning GPU into CPU particles

You can convert GPU particles to CPU particles at any time using the entry in the viewport
menu. When you do so, keep in mind that not every feature of GPU particles is available for
CPU particles, so the resulting particle system will look and behave differently from the
original.

You can also convert CPU particles to GPU particles if you no longer need to use CPU particles.
This is also done from the viewport menu.

Some of the most notable features that are lost during the conversion include:

- multiple draw passes
- turbulence
- sub-emitters
- trails
- attractors
- collision

You also lose the following properties:

- Amount Ratio
- Interp to End
- Damping as Friction
- Emission Shape Offset
- Emission Shape Scale
- Inherit Velocity Ratio
- Velocity Pivot
- Directional Velocity
- Radial Velocity
- Velocity Limit
- Scale Over Velocity

Converting GPU particles to CPU particles can become necessary when you want to release a game
on older devices that don't support modern graphics APIs.
# 3D Particle system properties

## Emitter properties

![../../../_images/particle_props_emitter.png](../../../_images/particle_props_emitter.png)

The checkbox next to the Emitting property activates and deactivates the particle system. Particles will
only be processed and rendered if the box is checked. You can set this property at runtime if you
want to activate or deactivate particle systems dynamically.

The Amount property controls the maximum number of particles visible at any given time. Increase the
value to spawn more particles at the cost of performance.

The Amount Ratio property is the ratio of particles compared to the amount that will be emitted.
If it's less than 1.0, the amount of particles emitted through the lifetime will be the Amount *
Amount Ratio. Changing this value while emitted doesn't affect already created particles and doesn't
cause the particle system to restart. It's useful for making effects where the number of emitted particles
varies over time.

You can set another particle node as a Sub Emitter, which will be spawned as a child of each
particle. See the Sub-emitters section in this manual for a detailed explanation of how
to add a sub-emitter to a particle system.

## Time properties

![../../../_images/particle_props_time.png](../../../_images/particle_props_time.png)

The Lifetime property controls how long each particle exists before it disappears again. It
is measured in seconds. A lot of particle properties can be set to change over the particle's
lifetime and blend smoothly from one value to another.

Lifetime and Amount are related. They determine the particle system's emission rate.
Whenever you want to know how many particles are spawned per second, this is the formula you
would use:

```
\[Particles per second = \frac{Amount}{Lifetime}\]
```

Example: Emitting 32 particles with a lifetime of 4 seconds each would mean the system emits
8 particles per second.

The Interp to End property causes all the particles in the node to interpolate towards
the end of their lifetime.

If the checkbox next to the One Shot property is checked, the particle system will emit amount particles
and then disable itself. It "runs" only once. This property is unchecked by default, so the system will
keep emitting particles until it is disabled or destroyed manually. One-shot particles are a good fit for
effects that react to a single event, like item pickups or splinters that burst away when a bullet hits a wall.

The Preprocess property is a way to fast-forward to a point in the middle of the
particle system's lifetime and start rendering from there. It is measured in seconds. A value of
1 means that when the particle system starts, it will look as if it has been
running for one second already.

This can be useful if you want the particle system to look like it has been active for a while even
though it was just loaded into the scene. Consider the example below. Both particle systems simulate
dust flying around in the area. With a preprocess value of 0, there wouldn't be any dust for the
first couple of seconds because the system has not yet emitted enough particles for the effect to
become noticeable. This can be seen in the video on the left. Compare that to the video on the
right where the particle system is preprocessed for 4 seconds. The dust is fully visible from
the very beginning because we skipped the first four seconds of "setup" time.

![tutorials/3d/particles/img/particle_preprocess.png](tutorials/3d/particles/img/particle_preprocess.png)

No preprocess (left) vs. 4 seconds of preprocess (right)

You can slow down or speed up the particle system with the Speed Scale property. This applies
to processing the data as well as rendering the particles. Set it to 0 to pause the particle
system completely or set it to something like 2 to make it move twice as fast.

![tutorials/3d/particles/img/particle_speed_scale.png](tutorials/3d/particles/img/particle_speed_scale.png)

Different speed scale values: 0.1 (left), 0.5 (middle), 1.0 (right)

The Explosiveness property controls whether particles are emitted sequentially or simultaneously.
A value of 0 means that particles emit one after the other.
A value of 1 means that all amount particles emit at the same time, giving
the effect a more "explosive" appearance.

The Randomness property adds some randomness to the particle emission timing. When set to 0,
there is no randomness at all and the interval between the emission of one particle and
the next is always the same: the particles are emitted at regular intervals. A Randomness
value of 1 makes the interval completely random. You can use this property to break
up some of the uniformity in your effects. When Explosiveness is set to 1, this
property has no effect.

![Particles running at low FPS](tutorials/3d/particles/img/particle_interpolate.png)

Interpolation off (left) vs. on (right)

The Fixed FPS property limits how often the particle system is processed. This includes
property updates as well as collision and attractors. This can improve performance a lot,
especially in scenes that make heavy use of particle collision. Note that this does not
change the speed at which particles move or rotate. You would use the Speed Scale
property for that.

When you set Fixed FPS to very low values, you will notice that
the particle animation starts to look choppy. This can sometimes be desired if it fits
the art direction, but most of the time, you'll want particle systems to animate smoothly.
That's what the Interpolate property does. It blends particle properties between
updates so that even a particle system running at 10 FPS appears as smooth as
running at 60.

Note

When using particle collision, tunneling can occur
if the particles move fast and colliders are thin. This can be remedied by increasing
Fixed FPS (at a performance cost).

## Collision properties

See also

Setting up particle collision requires following further steps described in
3D Particle collisions.

The Base Size property defines each particle's default collision size, which is used
to check whether a particle is currently colliding with the environment. You would usually want this
to be about the same size as the particle. It can make sense to increase this value
for particles that are very small and move very fast to prevent them from clipping
through the collision geometry.

## Drawing properties

![Particle drawing properties](../../../_images/particle_drawing.png)

The Visibility AABB property defines a box around the particle system's origin.
As long as any part of this box is in the camera's field of view, the particle system
is visible. As soon as it leaves the camera's field of view, the particle system stops
being rendered at all. You can use this property to boost performance by keeping the
box as small as possible.

One thing to keep in mind when you set a size for the Visibility AABB is that particles
that are outside of its bounds disappear instantly when it leaves the camera's field of view.
Particle collision will also not occur outside the Visibility AABB.
While not technically a bug, this can have a negative effect on the visual experience.

When the Local Coords property is checked, all particle calculations use the local
coordinate system to determine things like up and down, gravity, and movement direction.
Up and down, for example, would follow the particle system's or its parent node's rotation.
When the property is unchecked, the global world space is used for these calculations:
Down will always be -Y in world space, regardless of the particle system's rotation.

![tutorials/3d/particles/img/particle_coords.png](tutorials/3d/particles/img/particle_coords.png)

Local space coordinates (left) vs. world space coordinates (right)

The Draw Order property controls the order in which individual particles are drawn. Index means
that they are drawn in the order of emission: particles that are spawned later are drawn
on top of earlier ones. Lifetime means that they are drawn in the order of their
remaining lifetime. Reverse Lifetime reverses the Lifetime draw order. View Depth
means particles are drawn according to their distance from the camera: The ones closer
to the camera on top of those farther away.

The Transform Align property controls the particle's default rotation. Disabled
means they don't align in any
particular way. Instead, their rotation is determined by the values set in the process
material. Z-Billboard means that the particles will always face the camera. This is
similar to the Billboard property in the Standard Material.
Y to Velocity means that each particle's Y-axis aligns with its movement
direction. This can be useful for things like bullets or arrows, where you want particles
to always point "forward". Z-Billboard + Y to Velocity combines the previous two modes.
Each particle's Z-axis will point towards the camera while its Y-axis will align with
their velocity.

## Trail properties

![Particle trails](../../../_images/particle_trail.png)

Particle trail properties

The Enabled property controls whether particles are rendered as trails. The box needs
to be checked if you want to make use of particle trails.

The Length Secs property controls for how long a trail should be emitted. The longer
this duration is, the longer the trail will be.

See the Particle trails section in this manual for a detailed
explanation of how particle trails work and how to set them up.
# Process material properties

![ParticleProcessMaterial properties](../../../_images/particle_minmaxcurve1.png)

Min, max, and curve properties

The properties in this material control how particles behave and change over their lifetime.
A lot of them have Min, Max, and Curve values that allow you to fine-tune
their behavior. The relationship between these values is this: When a particle is spawned,
the property is set with a random value between Min and Max. If Min and Max are
the same, the value will always be the same for every particle. If the Curve is also set,
the value of the property will be multiplied by the value of the curve at the current point
in a particle's lifetime. Use the curve to change a property over the particle lifetime. Very
complex behavior can be expressed this way.

Note

This page covers how to use ParticleProcessMaterial for 3D scenes specifically.
For information on how to use it in a 2D Scene see ParticleProcessMaterial 2D Usage.

## Time

The Lifetime Randomness property controls how much randomness to apply to each particle's
lifetime. A value of 0 means there is no randomness at all and all particles live for
the same amount of time, set by the Lifetime property. A value of 1 means
that a particle's lifetime is completely random within the range of [0.0, Lifetime].

# Particle flags

The Align Y property aligns each particle's Y-axis with its velocity. Enabling this
property is the same as setting the Transform Align property to
Y to Velocity.

The Rotate Y property works with the properties in the Angle and
Angular Velocity groups to control particle rotation. Rotate Y
has to be enabled if you want to apply any rotation to particles. The exception to this
is any particle that uses the Standard Material
where the Billboard property is set to Particle Billboard. In that case, particles
rotate even without Rotate Y enabled.

When the Disable Z property is enabled, particles will not move along the Z-axis.
Whether that is going to be the particle system's local Z-axis or the world Z-axis is
determined by the Local Coords property.

The Damping as Friction property changes the behavior of damping from a constant
deceleration to a deceleration based on speed.

# Spawn

## Emission shape

Particles can emit from a single point in space or in a way that they fill out a shape.
The Shape property controls that shape. Point is the default value. All
particles emit from a single point in the center of the particle system. When set to Sphere
or Box, particles emit in a way that they fill out a sphere or a box shape evenly.
You have full control over the size of these shapes. Sphere Surface works like Sphere,
but instead of filling it out, all particles spawn on the sphere's surface.

![Simple particle emission shapes](../../../_images/particle_shapes_simple.png)

Particles emitting from a point (left), in a sphere (middle), and in a box (right)

![Ring-shaped particle system](../../../_images/particle_ring.png)

A ring-shaped particle system

The Ring emission shape makes particles emit in the shape of a ring. You can control the ring's
direction by changing the Ring Axis property. Ring Height controls the thickness
of the ring along its axis. Ring Radius and Ring Inner Radius control how wide
the ring is and how large the hole in the middle should be. The image shows a particle
system with a radius of 2 and an inner radius of 1.5, the axis points along the
global Z-axis.

In addition to these relatively simple shapes, you can select the Points or
Directed Points option to create highly complex emission shapes. See the
Complex emission shapes section for a detailed
explanation of how to set these up.

## Angle

The Angle property controls a particle's starting rotation as described above.
In order to have an actual effect on the particle, you have to enable one of two properties: Rotate Y
rotates the particle around the particle system's Y-axis. The Billboard property in
the Standard Material, if it is set to Particle Billboard, rotates
the particle around the axis that points from the particle to the camera.

## Direction

Note

The Direction property alone is not enough to see any particle movement. Whatever
values you set here only take effect once velocity or acceleration properties are set, too.

The Direction property is a vector that controls each particle's direction of movement
at the moment it is spawned. A value of (X=1,Y=0,Z=0) would make all particles move
sideways along the X-axis. For something like a fountain where particles shoot out up in the
air, a value of (X=0,Y=1,Z=0) would be a good starting point.

![Different values for particle direction](tutorials/3d/particles/img/particle_direction.png)

Different direction values: Y-axis only (left), equal values for X and Y (middle), X and Y with gravity enabled (right)

After setting a direction, you will notice that all particles move in the same direction in
a straight line. The Spread property adds some variation and randomness to each particle's
direction. The higher the value, the stronger the deviation from the original path. A value
of 0 means there is no spread at all while a value of 180 makes particles shoot out in
every direction. You could use this for something like pieces of debris during an explosion effect.

![Different values for particle spread](tutorials/3d/particles/img/particle_spread.png)

No spread (left), 45 degree angle (middle), full 180 degrees (right)

The Flatness property limits the spread along the Y-axis. A value of 0 means there
is no limit and a value of 1 will eliminate all particle movement along the Y-axis. The
particles will spread out completely "flat".

You won't see any actual movement until you also set some values for the velocity and
acceleration properties below, so let's take a look at those next.

## Initial velocity

While the Direction property controls a particle's movement direction, the Initial Velocity
controls how fast it goes. It's separated into Velocity Min and Velocity Max, both
set to 0 by default, which is why you don't see any movement initially. As soon as you set
values for either of these properties as described above, the
particles begin to move. The direction is multiplied by these values, so you can make particles
move in the opposite direction by setting a negative velocity.

# Accelerations

## Gravity

The next few property groups work closely together to control particle movement and rotation.
Gravity drags particles in the direction it points at, which is straight down at the strength
of Earth's gravity by default. Gravity affects all particle movement.
If your game uses physics and the world's gravity can change at runtime, you can use this property
to keep the game's gravity in sync with particle gravity. A Gravity value of (X=0,Y=0,Z=0) means
no particle will ever move at all if none of the other movement properties are set.

![Different values for particle gravity](tutorials/3d/particles/img/particle_gravity.png)

Left: (X=0,Y=-9.8,Z=0), middle: (X=0,Y=9.8,Z=0), right: (X=4,Y=2,Z=0).

## Angular velocity

Angular Velocity controls a particle's speed of rotation as described above.
You can reverse the direction by using negative numbers for Velocity Min or Velocity Max. Like the
Angle property, the rotation will only be visible if the Rotate Y flag is set
or the Particle Billboard mode is selected in the Standard Material.

Note

The Damping property has no effect on the angular velocity.

## Linear acceleration

A particle's velocity is a constant value: once it's set, it doesn't change and the particle will
always move at the same speed. You can use the Linear Accel property to
change the speed of movement over a particle's lifetime as described above.
Positive values will speed up the particle and make it move faster. Negative values will slow it
down until it stops and starts moving in the other direction.

![Different values for particle linear acceleration](tutorials/3d/particles/img/particle_accel_linear.png)

Negative (top) and positive (bottom) linear acceleration

It's important to keep in mind that when we change acceleration, we're not changing the velocity
directly, we're changing the change in velocity. A value of 0 on the acceleration curve
does not stop the particle's movement, it stops the change in the particle's movement. Whatever
its velocity was at that moment, it will keep moving at that velocity until the acceleration is
changed again.

## Radial acceleration

The Radial Accel property adds a gravity-like force to all particles, with the origin
of that force at the particle system's current location. Negative values make particles move
towards the center, like the force of gravity from a planet on objects in its orbit. Positive
values make particles move away from the center.

![Different values for particle radial acceleration](tutorials/3d/particles/img/particle_accel_radial.png)

Negative (left) and positive (right) radial acceleration

## Tangential acceleration

![Tangents on a circle](../../../_images/particle_tangent.png)

Tangents on a circle

This property adds particle acceleration in the direction of the tangent to a circle on the particle
system's XZ-plane with the origin at the system's center and a radius the distance between each
particle's current location and the system's center projected onto that plane.

Let's unpack that.

A tangent to a circle is a straight line that "touches" the circle in a right angle to the circle's
radius at the touch point. A circle on the particle system's XZ-plane is the circle that you see
when you look straight down at the particle system from above.

![Tangential acceleration from above](tutorials/3d/particles/img/particle_accel_tangent.png)

Tangential acceleration from above

Tangential Accel is always limited to that plane and never move particles along the system's Y-axis.
A particle's location is enough to define such a circle where the distance to the system's center is
the radius if we ignore the vector's Y component.

The Tangential Accel property will make particles orbit the particle system's center, but the
radius will increase constantly. Viewed from above, particles will move away from the center
in a spiral. Negative values reverse the direction.

## Damping

The Damping property gradually stops all movement. Each frame, a particle's movement
is slowed down a little unless the total acceleration is greater than the damping effect. If
it isn't, the particle will keep slowing down until it doesn't move at all. The greater the value, the less
time it takes to bring particles to a complete halt.

## Attractor interaction

If you want the particle system to interact with particle attractors,
you have to check the Enabled property. When it is disabled, the particle system
ignores all particle attractors.

# Display

## Scale

Scale controls a particle's size as described above. You can set
different values for Scale Min and Scale Max to randomize each particle's size. Negative values
are not allowed, so you won't be able to flip particles with this property. If you emit particles as
billboards, the Keep Size property on the Standard Material
in your draw passes has to be enabled for any scaling to have an effect.

## Color

The Color property controls a particle's initial color. It will have an effect only after the
Use As Albedo property in the Vertex Color group of the Standard Material
is enabled. This property is multiplied with color coming from the particle material's
own Color or Texture property.

![Particle color ramp](../../../_images/particle_ramp.png)

Setting up a color ramp

There are two Ramp properties in the Color group. These allow you to define a range of colors
that are used to set the particle's color. The Color Ramp property changes a particle's color
over the course of its lifetime. It moves through the entire range of colors you defined.
The Color Initial Ramp property selects the particle's initial color from a random
position on the color ramp.

To set up a color ramp, click on the box next to the property name and from the dropdown menu
select New GradientTexture1D. Click on the box again to open the texture's details.
Find the Gradient property, click on the box next to it and select New Gradient.
Click on that box again and you will see a color range. Click anywhere on that range
to insert a new marker. You can move the marker with the mouse and delete it by clicking
the right mouse button. When a marker is selected, you can use the color picker next to
the range to change its color.

## Hue variation

Like the Color property, Hue Variation controls a particle's color, but in a
different way. It does so not by setting color values directly, but by
shifting the color's hue.

Hue describes a color's pigment: red, orange, yellow, green and so on. It does not
tell you anything about how bright or how saturated the color is. The Hue Variation
property controls the range of available hues as described above.

It works on top of the particle's current color. The values you set for
Variation Min and Variation Max control how far the hue is allowed to shift
in either direction. A higher value leads to more color variation while a low value
limits the available colors to the closest neighbors of the original color.

![Different values for hue variation](../../../_images/particle_hue.png)

Different values for hue variation, both times with blue as base color: 0.6 (left) and 0.1 (right)

## Animation

The Animation property group controls the behavior of sprite
sheet animations in the particle's Standard Material.
The Min, Max, and Curve values work as described above.

An animated sprite sheet is a texture that contains several smaller images aligned on a grid.
The images are shown one after the other so fast that they combine to play a short
animation, like a flipbook. You can use them for animated particles like smoke or fire.
These are the steps to create an animated particle system:

![A sprite sheet](../../../_images/particle_sprite.png)

An 8x8 animated smoke sprite sheet

1. Import a sprite sheet texture into the engine. If you don't have one at hand, you can download the high-res version of the example image.
2. Set up a particle system with at least one draw pass and assign a Standard Material to the mesh in that draw pass.
3. Assign the sprite sheet to the Texture property in the Albedo group
4. Set the material's Billboard property to Particle Billboard. Doing so makes the Particles Anim group available in the material.
5. Set H Frames to the number of columns and V Frames to the number of rows in the sprite sheet.
6. Check Loop if you want the animation to keep repeating.

That's it for the Standard Material. You won't see any animation right away. This is
where the Animation properties come in. The Speed properties control how fast
the sprite sheet animates. Set Speed Min and Speed Max to 1 and you should see the
animation playing. The Offset properties control where the animation starts on a
newly spawned particle. By default, it will always be the first image in the sequence.
You can add some variety by changing Offset Min and Offset Max to randomize
the starting position.

![Animated particles](tutorials/3d/particles/img/particle_animate.png)

Three different particle systems using the same smoke sprite sheet

Depending on how many images your sprite sheet contains and for how long your
particle is alive, the animation might not look smooth. The relationship between
particle lifetime, animation speed, and number of images in the sprite sheet is
this:

Note

At an animation speed of 1.0, the animation will reach the last image
in the sequence just as the particle's lifetime ends.

```
\[Animation\ FPS = \frac{Number\ of\ images}{Lifetime}\]
```

If your sprite sheet contains
64 (8x8) images and the particle's lifetime is set to 1 second, the animation
will be very smooth at 64 FPS (1 second / 64 images). if the lifetime is set to 2 seconds, it
will still be fairly smooth at 32 FPS. But if the particle is alive for
8 seconds, the animation will be visibly choppy at 8 FPS. In order to make the
animation smooth again, you need to increase the animation speed to something like 3
to reach an acceptable framerate.

![Animated particles lifetimes](tutorials/3d/particles/img/particle_animate_lifetime.png)

The same particle system at different lifetimes: 1 second (left), 2 seconds (middle), 8 seconds (right)

Note that the GPUParticles3D node's Fixed FPS also affects animation
playback. For smooth animation playback, it's recommended to set it to 0 so that
the particle is simulated on every rendered frame. If this is not an option for
your use case, set Fixed FPS to be equal to the effective framerate used by
the flipbook animation (see above for the formula).

## Turbulence

Turbulence adds noise to particle movement, creating interesting and lively patterns.
Check the box next to the Enabled property to activate it. A number
of new properties show up that control the movement speed, noise pattern and overall influence
on the particle system. You can find a detailed explanation of these in the section on
particle turbulence.

# Collision

The Mode property controls how and if emitters collide with particle collision nodes. Set it
to Disabled to disable any collision for this particle system. Set it to Hide On Contact
if you want particles to disappear as soon as they collide. Set it to Constant to make
particles collide and bounce around. You will see two new properties appear in the inspector.
They control how particles behave during collision events.

A high Friction value will reduce sliding along surfaces. This is especially
helpful if particles collide with sloped surfaces and you want them to stay in
place instead of sliding all the way to the bottom, like snow falling on a mountain.
A high Bounce value will make particles bounce off surfaces they collide with,
like rubber balls on a solid floor.

If the Use Scale property is enabled, the collision base size
is multiplied by the particle's current scale. You can use this to
make sure that the rendered size and the collision size match for particles
with random scale or scale that varies over time.

You can learn more about particle collisions in the Collisions
section in this manual.

# Sub-emitter

![Sub-emitter modes](../../../_images/particle_sub_mode.png)

The available sub-emitter modes

The Mode property controls how and when sub-emitters are spawned. Set it to Disabled
and no sub-emitters will ever be spawned. Set it to Constant to make sub-emitters
spawn continuously at a constant rate. The Frequency property controls how often
that happens within the span of one second. Set the mode to At End to make the sub-emitter
spawn at the end of the parent particle's lifetime, right before it is destroyed. The
Amount At End property controls how many sub-emitters will be spawned. Set the
mode to At Collision to make sub-emitters spawn when a particle collides with the
environment. The Amount At Collision property controls how many sub-emitters will be spawned.

When the Keep Velocity property is enabled, the newly spawned sub-emitter starts off
with the parent particle's velocity at the time the sub-emitter is created.

See the Sub-emitters section in this manual for a detailed explanation of how
to add a sub-emitter to a particle system.

# Customizing the process material

If you need to change or implement new behaviors in shader code, you can do so by converting
the current ParticleProcessMaterial to a ShaderMaterial. Existing properties
are preserved by the conversion process. Features that are enabled will also affect
what's present in the converted shader code.

To do so, right-click on the material in the FileSystem dock and choose
Convert to ShaderMaterial. You can also do so by right-clicking on any
property holding a reference to the material in the inspector.
# Particle sub-emitters

![Chained sub-emitters](tutorials/3d/particles/img/particle_sub_chain.png)

Sometimes a visual effect cannot be created with a single particle system alone.
Sometimes a particle system needs to be spawned as a response to something that happens in
another particle system. Fireworks are a good example of that. They usually consist of
several stages of explosions that happen in sequence. Sub-emitters are a good way to achieve
this kind of effect.

![Assign sub-emitter](../../../_images/particle_sub_assign.png)

Click to assign a sub-emitter...

![List particle systems](../../../_images/particle_sub_list.png)

...and select one from the scene

A sub-emitter is a particle system that spawns as a child of another particle system.
You can add sub-emitters to sub-emitters, chaining particle effects as deep as you like.

To create a sub-emitter, you need at least two particle systems in the same scene. One of them will be the
parent and one will be set as the child. Find the Sub Emitter property on the parent
and click the box next to it to assign the sub-emitter. You will see a list of available particle
systems in the scene. Select one and click the confirmation button.

Particle systems from instanced scenes can be set as sub-emitters too, as long as the
Editable Children property is enabled on the instanced scene. This also works the other
way around: You can assign a sub-emitter to a particle system in an instanced scene,
even one coming from a different instanced scene.

Note

When you set a particle system as the sub-emitter of another, the system stops
emitting, even if the Emitting property was checked. Don't worry, it didn't break. This happens
to every particle system as soon as it becomes a sub-emitter. You also won't be able to
re-enable the property as long as the particle system is used as a sub-emitter.

Warning

Even though the parent particle system can be selected from the list of available particle
systems, a particle system which is its own sub-emitter does not work in Godot. It will
simply not spawn. The same is true for any other kind of recursive or self-referential
sub-emitter setup.

## Emitter mode

When you assign a sub-emitter, you don't see it spawn right away. Emitting is disabled
by default and needs to be enabled first. Set the Mode property in the Sub Emitter group
of the ParticleProcessMaterial to something other than Disabled.

The emitter mode also determines how many sub-emitter particles are spawned. Constant
spawns a single particle at a frequency set by the Frequency property. For At End
and At Collision you can set the amount directly with the Amount At End and the
Amount At Collision properties.

## Limitations

One thing to keep in mind is that the total number of active particles from the sub-emitter
is always capped by the Amount property on the sub-emitter particle system. If you find
that there are not enough particles spawned from the sub-emitter, you might have to increase
the amount in the particle system.

Some emitter properties are ignored when a particle system is spawned as a sub-emitter.
The Explosiveness property, for example, has no effect. Depending on the emitter mode,
the particles are either spawned sequentially at fixed intervals or explosively all at once.
# 3D Particle trails

Note

Particle trails are only supported in the Forward+ and Mobile renderers,
not Compatibility.

![Particle trails](tutorials/3d/particles/img/particle_trails.png)

![Particle trail params](../../../_images/particle_trail_params.png)

Setting up particle trails

Godot provides several types of trails you can add to a particle system. Before you can
work with trails, you need to set up a couple of parameters first. Create a new particle
system and assign a process material as described before.
In the Trails group of the particle system, check the box next to Enabled and
increase the emission duration by setting Lifetime to something like 0.8. On
the process material, set Direction to (X=0,Y=1.0,Z=0) and Initial Velocity to
10.0 for both Min and Max.

The only thing that's still missing is a mesh for the draw pass. The type of mesh that you
set here controls what kind of particle trail you will end up with.

## Ribbon trails

![Particle ribbon](../../../_images/particle_ribbon_mesh.png)

Important ribbon mesh parameters

The simplest type of particle trail is the ribbon trail. Navigate to the Draw Passes
section and select New RibbonTrailMesh from the options for Pass 1. A
RibbonTrailMesh is a simple quad that is divided into
sections and then stretched and repeated along those sections.

Assign a new Standard Material to the Material
property and enable Use Particle Trails in the Transform property group. The
particles should now be emitting in trails.

You have two options for the ribbon mesh Shape parameter. Cross creates two
perpendicular quads, making the particle trail a little more three-dimensional. This
really only makes sense if you don't draw the trails in Particle Billboard mode
and helps when looking at the particles from different angles. The Flat option
limits the mesh to a single quad and works best with billboard particles.

The Size parameter controls the trail's width. Use it to make trails wider or
more narrow.

Sections, Section Length and Section Segments all work together to
control how smooth the particle trail looks. When a particle trail does not travel
in a straight line, the more sections it has the smoother it looks as it bends and swirls.
Section Length controls the length of each section. Multiply this value by
the number of sections to know the trail's total length.

![Particle ribbon sections](../../../_images/particle_ribbon_sections.png)

3 sections, 1m section length (left) vs. 12 sections, 0.25m section length (right). Notice how the total length of the trails stays the same.

The Section Segments parameter further subdivides each section into segments.
It has no effect on the smoothness of the trail's sections, though. Instead, it controls
the smoothness of the particle trail's overall shape. The Curve property defines
this shape. Click the box next to Curve and assign or create a new curve. The
trail will be shaped just like the curve with the curve's value at 0.0 at the
trail's head and the curve's value at 1.0 at the trail's tail.

![Particle ribbon curves](../../../_images/particle_ribbon_curve.png)

Particle trails shaped by different curves. The trails move from left to right.

Depending on the complexity of the curve, the particle trail's shape will not look
very smooth when the number of sections is low. This is where the Section Segments property
comes in. Increasing the amount of section segments adds more vertices to the trail's
sides so that it can follow the curve more closely.

![Particle ribbon segments](../../../_images/particle_ribbon_segments.png)

Particle trail shape smoothness: 1 segment per section (top), 12 segments per section (bottom)

## Tube trails

Tube trails share a lot of their properties with ribbon trails. The big difference between them
is that tube trails emit cylindrical meshes instead of quads.

![Particle tube trails](../../../_images/particle_tube.png)

Tube trails emit cylindrical particles

To create a tube trail, navigate to the Draw Passes section and select New TubeTrailMesh
from the options for Pass 1. A TubeTrailMesh is a cylinder
that is divided into sections and then stretched and repeated along those sections. Assign a
new Standard Material to the Material property and enable
Use Particle Trails in the Transform property group. The particles should now be emitting
in long, cylindrical trails.

![Particle tube](../../../_images/particle_tube_mesh.png)

Important tube mesh parameters

The Radius and Radial Steps properties are to tube trails what Size is to ribbon trails.
Radius defines the radius of the tube and increases or decreases its overall size. Radial Steps
controls the number of sides around the tube's circumference. A higher value increases the resolution
of the tube's cap.

Sections and Section Length work the same for tube trails and ribbon trails. They control how
smooth the tube trail looks when it is bending and twisting instead of moving in a straight line.
Increasing the number of sections will make it look smoother. Change the Section Length property
to change the length of each section and with it the total length of the trail. Section Rings
is the tube equivalent of the Section Segments property for ribbons. It subdivides the sections
and adds more geometry to the tube to better fit the custom shape defined in the Curve property.

You can shape tube trails with curves, just as you can with ribbon trails. Click the box next to the
Curve property and assign or create a new curve. The trail will be shaped like the curve with
the curve's value at 0.0 at the trail's head and the curve's value at 1.0 at the trail's tail.

![Particle tubes](tutorials/3d/particles/img/particle_tube_curve.png)

Particle tube trails with a custom curve shape: 4 radial steps, 3 sections, 1 section ring (left),
12 radial steps, 9 sections, 3 section rings (right)

An important property you might want to set is Transform Align in the particle
system's Drawing group. If you leave it as is, the tubes will not preserve volume; they
flatten out as they move because their Y-axis keeps pointing up even as they change direction.
This can cause a lot of rendering artifacts. Set the property to Y to Velocity instead
and each particle trail keeps its Y-axis aligned along the direction of its movement.

![Particle tubes aligned](tutorials/3d/particles/img/particle_tube_align.png)

Particle tube trails without alignment (left) and with Y-axis aligned to velocity (right)
# Particle turbulence

![Particle turbulence](tutorials/3d/particles/img/particle_turbulence.png)

Turbulence uses a noise texture to add variation and interesting patterns to particle movement.
It can be combined with particle attractors and
collision nodes to create even more complex looking behavior.

![Turbulence properties](../../../_images/particle_turbulence_properties.png)

Particle turbulence properties

There are two things you have to do before turbulence has any effect on a particle system. First you must
add movement to the particle system. Turbulence modifies a particle's movement
direction and speed, but it doesn't create any. It is enough to give the particle system some
gravity, but you can just as well create a number of attractors if you want the particles
to follow a more complex movement path. Second, you need to enable turbulence in the particle process material.
Once enabled, you have access to all the turbulence properties.

Warning

Turbulence makes use of 3D noise, which has a high performance cost on the GPU.
Only enable turbulence on a few particle systems on screen at most.
Using turbulence is not recommended when targeting mobile/web platforms.

## Noise properties

The basis for particle turbulence is a noise pattern. There are several
properties that allow you to manipulate different attributes of this pattern.

The Noise Strength property controls the pattern's contrast, which affects the overall turbulence
sharpness. A lower value creates a softer pattern where individual movement paths are
not as sharply separated from another. Set this to a higher number to make the pattern more
distinct.

![Turbulence noise strength](../../../_images/particle_turbulence_strength.png)

At a value of 1 (left), the noise strength produces softer turbulence patterns than at 20 (right)

The Noise Scale property controls the pattern's frequency. It basically changes the noise texture's UV scale
where a smaller value produces finer detail, but repeating patterns become noticeable faster. A larger value
results in a weaker turbulence pattern overall, but the particle system can cover a larger area before repetition
starts to become an issue.

![Turbulence noise scale](../../../_images/particle_turbulence_scale.png)

Turbulence noise scale produces finer details at a value of 1.5 (left) than at 6 (right)

The Noise Speed property takes a vector and controls the noise panning speed and direction.
This allows you to move the noise pattern over time, which adds another layer of movement
variation to the particle system.

Warning

Don't mix up particle movement speed and noise panning speed! They are two different things.
Particle movement is determined by a number of properties, including the turbulence noise.
The Noise Speed property moves the pattern itself, which in turn changes where the
noise affects the particles.

At a value of (X=0,Y=0,Z=0), the noise pattern doesn't move at all. The influence on particle
movement stays the same at any given point. Set the speed to (X=1,Y=0,Z=0) instead, and the
noise pattern moves along the X-axis.

![Turbulence noise speed](tutorials/3d/particles/img/particle_turbulence_speed.png)

Different noise speed values. Left: (X=0,Y=0,Z=0), middle: (X=0.5,Y=0.5,Z=0.5), right: (X=0,Y=-2,Z=0).

The Noise Speed Random property adds some randomness to the noise panning speed. This helps
with breaking up visible patterns, especially at higher panning speeds when repetition becomes
noticeable faster.

## Influence properties

The influence properties determine how much each particle is affected by turbulence. Use
Influence Min to set a minimum value and Influence Max to set a maximum value. When a
particle spawns, the influence is randomly chosen from within this range. You can
also set up a curve with the Influence Over Life property that modifies that value
over each particle's lifetime. These three properties together control the strength of
the turbulence's effect on the particle system as described before.

Since these properties affect the overall influence of the turbulence over a particle system,
both movement direction and speed change as you set different values. A stronger influence causes
a particle to move faster and all particles to follow along narrower paths as a result of that.

![Turbulence influence](../../../_images/particle_turbulence_influence.png)

Notice how the particle paths are more narrow and less spread out at high influence values (right)

## Displacement properties

Displacement changes a particle's starting position. Use Initial Displacement Min to set a
lower limit and Initial Displacement Max to set an upper limit. When a particle spawns, the
amount of displacement is randomly chosen from within this range and multiplied by a random
direction.

Displacement is very useful to break up regular shapes or to create complex shapes from simpler
ones. The only difference between the particle systems in the screenshot below is the value
given to the displacement properties.

![Turbulence displacement](../../../_images/particle_turbulence_displacement.png)

No displacement (left), displacement value of 5 (middle), displacement range [-20, 20] (right)
# 3D Particle attractors

![Particle attractors](tutorials/3d/particles/img/particle_attractor.png)

Particle attractors are nodes that apply a force to all particles within their reach. They pull
particles closer or push them away based on the direction of that force. There are three types
of attractors: GPUParticlesAttractorBox3D, GPUParticlesAttractorSphere3D,
and GPUParticlesAttractorVectorField3D. You can instantiate them at runtime and
change their properties from gameplay code; you can even animate and combine them for complex
attraction effects.

Note

Particle attractors are not yet implemented for 2D particle systems.

The first thing you have to do if you want to use attractors is enable the Attractor Interaction
property on the ParticleProcessMaterial. Do this for every particle system that needs to react to attractors.
Like most properties in Godot, you can also change this at runtime.

## Common properties

![Common particle attractor properties](../../../_images/particle_attractor_common.png)

Common attractor properties

There are some properties that you can find on all attractors. They're located in the
GPUParticlesAttractor3D section in the inspector.

Strength controls how strong the attractor force is. A positive value pulls particles
closer to the attractor's center, while a negative value pushes them away.

Attenuation controls the strength falloff within the attractor's influence region. Every
particle attractor has a boundary. Its strength is weakest at the border of this boundary
and strongest at its center. Particles outside of the boundary are not affected by the attractor
at all. The attenuation curve controls how the strength weakens over that distance. A straight
line means that the strength is proportional to the distance: if a particle is halfway
between the boundary and the center, the attractor strength will be half of what it is
at the center. Different curve shapes change how fast particles accelerate towards the
attractor.

![Different attractor attenuation curves](../../../_images/particle_attractor_curve.png)

Strength increase variations: constantly over the distance to the attractor (left), fast
at the boundary border and slowly at the center (middle), slowly at the boundary and
fast at the center (right).

The Directionality property changes the direction towards which particles are pulled.
At a value of 0.0, there is no directionality, which means that particles are pulled towards
the attractor's center. At 1.0, the attractor is fully directional, which means particles
will be pulled along the attractor's local -Z-axis. You can change the global direction
by rotating the attractor. If Strength is negative, particles are instead pulled along
the +Z-axis.

![Different attractor directionality values](tutorials/3d/particles/img/particle_attractor_direction.png)

No directionality (left) vs. full directionality (right). Notice how the particles move along
the attractor's local Z-axis.

The Cull Mask property controls which particle systems are affected by an attractor based
on each system's visibility layers. A particle system is only
affected by an attractor if at least one of the system's visibility layers is enabled in the
attractor's cull mask.

## Box attractors

![Particle attractor box](../../../_images/particle_attractor_box_entry.png)

Box attractor in the node list

Box attractors have a box-shaped influence region. You control their size with the Extents
property. Box extents always measure half of the sides of its bounds, so a value of
(X=1.0,Y=1.0,Z=1.0) creates a box with an influence region that is 2 meters wide on each side.

To create a box attractor, add a new child node to your scene and select GPUParticlesAttractorBox3D
from the list of available nodes. You can animate the box position or attach it to a
moving node for more dynamic effects.

![Box attractor parts particle field](tutorials/3d/particles/img/particle_attractor_box.png)

A box attractor with a negative strength value parts a particle field as it moves through it.

## Sphere attractors

![Particle attractor sphere](../../../_images/particle_attractor_sphere_entry.png)

Sphere attractor in the node list

Sphere attractors have a spherical influence region. You control their size with the Radius
property. While box attractors don't have to be perfect cubes, sphere attractors will always be
spheres: You can't set width independently from height. If you want to use a sphere attractor for
elongated shapes, you have to change its Scale in the attractor's Node3D section.

To create a sphere attractor, add a new child node to your scene and select GPUParticlesAttractorSphere3D
from the list of available nodes. You can animate the sphere position or attach it to a
moving node for more dynamic effects.

![Sphere attractor parts particle field](tutorials/3d/particles/img/particle_attractor_sphere.png)

A sphere attractor with a negative strength value parts a particle field as it moves through it.

## Vector field attractors

![Particle attractor vector field](../../../_images/particle_attractor_vector_entry.png)

Vector field attractor in the node list

A vector field is a 3D area that contains vectors positioned on a grid. The grid density controls
how many vectors there are and how far they're spread apart. Each vector in a vector field points
in a specific direction. This can be completely random or aligned in a way that forms distinct
patterns and paths.

When particles interact with a vector field, their movement direction changes to match the nearest vector
in the field. As a particle moves closer to the next vector in the field, it changes
direction to match that vector's direction. The particle's speed depends on the vector's length.

Like box attractors, vector field attractors have a box-shaped influence region. You control their size with the Extents
property, where a value of (X=1.0,Y=1.0,Z=1.0) creates a box with an influence region that is
2 meters wide on each side. The Texture property takes a 3D texture
where every pixel represents a vector with the pixel's color interpreted as the vector's direction and size.

Note

When a texture is used as a vector field, there are two types of conversion you need to be aware of:

1. The texture coordinates map to the attractor bounds. The image below shows which part of the texture
corresponds to which part of the vector field volume. For example, the bottom half of the texture
affects the top half of the vector field attractor because +Y points down in the texture UV space,
but up in Godot's world space.
2. The pixel color values map to direction vectors in space. The image below provides an overview. Since
particles can move in two directions along each axis, the lower half of the color range represents
negative direction values while the upper half represents positive direction values. So a yellow pixel
(R=1,G=1,B=0) maps to the vector (X=1,Y=1,Z=-1) while a neutral gray (R=0.5,G=0.5,B=0.5)
results in no movement at all.

![Mapping from texture to vector field](../../../_images/particle_attractor_vector_mapping.png)

To create a vector field attractor, add a new child node to your scene and select GPUParticlesAttractorVectorField3D
from the list of available nodes. You can animate the attractor's position or attach it to a
moving node for more dynamic effects.

Tip

If you don't have external tools to create vector field textures, you can use
a NoiseTexture3D with a Color Ramp attached as a vector field texture. The
Color Ramp can be modified to adjust how much each coordinate is affected by
the vector field.

![Vector field attractor in a field of particles](tutorials/3d/particles/img/particle_attractor_vector.png)

Two particle systems are affected by the same vector field attractor. Click here to download the 3D texture.
# 3D Particle collisions

![Particle collisions](tutorials/3d/particles/img/particle_collision.png)

Since GPU particles are processed entirely on the GPU, they don't have access to the game's physical
world. If you need particles to collide with the environment, you have to set up particle collision nodes.
There are four of them: GPUParticlesCollisionBox3D, GPUParticlesCollisionSphere3D,
GPUParticlesCollisionSDF3D, and GPUParticlesCollisionHeightField3D.

## Common properties

![Common particle collision properties](../../../_images/particle_collision_common.png)

Common collision properties

There are some properties that you can find on all collision nodes. They're located in the
GPUParticlesCollision3D section in the inspector.

The Cull Mask property controls which particle systems are affected by a collision node based
on each system's visibility layers. A particle system collides with a
collision node only if at least one of the system's visibility layers is enabled in the
collider's cull mask.

## Box collision

![Particle collision box](../../../_images/particle_collision_box_entry.png)

Box collision in the node list

Box collision nodes are shaped like a solid, rectangular box. You control their size with the Extents
property. Box extents always measure half of the sides of its bounds, so a value of (X=1.0,Y=1.0,Z=1.0)
creates a box that is 2 meters wide on each side. Box collision nodes are useful for simulating floor
and wall geometry that particles should collide against.

To create a box collision node, add a new child node to your scene and select GPUParticlesCollisionBox3D
from the list of available nodes. You can animate the box position or attach it to a
moving node for more dynamic effects.

![Box collision with particle systems](tutorials/3d/particles/img/particle_collision_box.png)

Two particle systems collide with a box collision node

## Sphere collision

![Particle collision sphere](../../../_images/particle_collision_sphere_entry.png)

Sphere collision in the node list

Sphere collision nodes are shaped like a solid sphere. The Radius property controls the size of the sphere.
While box collision nodes don't have to be perfect cubes, sphere collision nodes will always be
spheres. If you want to set width independently from height, you have to change the Scale
property in the Node3D section.

To create a sphere collision node, add a new child node to your scene and select GPUParticlesCollisionSphere3D
from the list of available nodes. You can animate the sphere's position or attach it to a
moving node for more dynamic effects.

![Sphere collision with particle systems](tutorials/3d/particles/img/particle_collision_sphere.png)

Two particle systems collide with a sphere collision node

## Height field collision

![Particle collision height field](../../../_images/particle_collision_height.png)

Height field collision in the node list

Height field particle collision is very useful for large outdoor areas that need to collide with particles.
At runtime, the node creates a height field from all the meshes within its bounds that match its cull mask.
Particles collide against the mesh that this height field represents. Since the height field generation is
done dynamically, it can follow the player camera around and react to changes in the level. Different
settings for the height field density offer a wide range of performance adjustments.

To create a height field collision node, add a new child node to your scene and select GPUParticlesCollisionHeightField3D
from the list of available nodes.

A height field collision node is shaped like a box. The Extents property controls its size. Extents
always measure half of the sides of its bounds, so a value of (X=1.0,Y=1.0,Z=1.0) creates a box that
is 2 meters wide on each side. Anything outside of the node's extents is ignored for height field creation.

The Resolution property controls how detailed the height field is. A lower resolution performs faster
at the cost of accuracy. If the height field resolution is too low, it may look like particles penetrate level geometry
or get stuck in the air during collision events. They might also ignore some smaller meshes completely.

![Height field resolutions](tutorials/3d/particles/img/particle_heightfield_res.png)

At low resolutions, height field collision misses some finer details (left)

The Update Mode property controls when the height field is recreated from the meshes within its
bounds. Set it to When Moved to make it refresh only when it moves. This performs well and is
suited for static scenes that don't change very often. If you need particles to collide with dynamic objects
that change position frequently, you can select Always to refresh every frame. This comes with a
cost to performance and should only be used when necessary.

Note

It's important to remember that when Update Mode is set to When Moved, it is the height field node
whose movement triggers an update. The height field is not updated when one of the meshes inside it moves.

The Follow Camera Enabled property makes the height field follow the current camera when enabled. It will
update whenever the camera moves. This property can be used to make sure that there is always particle collision
around the player while not wasting performance on regions that are out of sight or too far away.

## SDF collision

Note

Particle SDF collision is only supported in the Forward+ and Mobile renderers,
not Compatibility.

![Particle collision SDF](../../../_images/particle_collision_sdf_entry.png)

SDF collision in the node list

SDF collision nodes create a signed distance field [https://www.reddit.com/r/explainlikeimfive/comments/k2zbos/eli5_what_are_distance_fields_in_graphics]
that particles can collide with. SDF collision is similar to height field collision in that it turns multiple
meshes within its bounds into a single collision volume for particles. A major difference is that signed distance
fields can represent holes, tunnels and overhangs, which is impossible to do with height fields alone. The
performance overhead is larger compared to height fields, so they're best suited for small-to-medium-sized environments.

To create an SDF collision node, add a new child node to your scene and select GPUParticlesCollisionSDF3D
from the list of available nodes. SDF collision nodes have to be baked in order to have any effect on particles
in the level. To do that, click the Bake SDF button in the viewport toolbar
while the SDF collision node is selected and choose a directory to store the baked data. Since SDF collision needs
to be baked in the editor, it's static and cannot change at runtime.

![SDF particle collision](tutorials/3d/particles/img/particle_collision_sdf.png)

SDF particle collision allows for very detailed 3-dimensional collision shapes

An SDF collision node is shaped like a box. The Extents property controls its size. Extents
always measure half of the sides of its bounds, so a value of (X=1.0,Y=1.0,Z=1.0) creates a box that
is 2 meters wide on each side. Anything outside of the node's extents is ignored for collision.

The Resolution property controls how detailed the distance field is. A lower resolution performs faster
at the cost of accuracy. If the resolution is too low, it may look like particles penetrate level geometry
or get stuck in the air during collision events. They might also ignore some smaller meshes completely.

![Resolution comparison](../../../_images/particle_collision_sdf_res.png)

The same area covered by a signed distance field at different resolutions: 16 (left) and 256 (right)

The Thickness property gives the distance field, which is usually hollow on the inside, a thickness to
prevent particles from penetrating at high speeds. If you find that some particles don't collide with the
level geometry and instead shoot right through it, try setting this property to a higher value.

The Bake Mask property controls which meshes will be considered when the SDF is baked. Only meshes that
render on the active layers in the bake mask contribute to particle collision.

## Troubleshooting

For particle collision to work, the particle's visibility AABB
must overlap with the collider's AABB. If collisions appear to be not working
despite colliders being set up, generate an updated visibility AABB by selecting
the GPUParticles3D node and choosing GPUParticles3D > Generate Visibility AABB…
at the top of the 3D editor viewport.

If the particles move fast and colliders are thin. There are two solutions for this:

- Make the colliders thicker. For instance, if particles cannot get below a
solid floor, you could make the collider representing the floor thicker than
its actual visual representation. The heightfield collider automatically
handles this by design, as heightfields cannot represent "room over room"
collision.
- Increased Fixed FPS in the GPUParticles3D node, which will perform collision
checks more often. This comes at a performance cost, so avoid setting this too high.
# Complex emission shapes

![Complex emission shapes](tutorials/3d/particles/img/particle_complex_emission.png)

When it is not enough to emit particles from one of the simple shapes available
in the process material, Godot provides
a way to emit particles from arbitrary, complex shapes. The shapes are generated from
meshes in the scene and stored as textures in the particle process material. This is a
very versatile workflow that has allowed users to use particle systems for things that
go beyond traditional use cases, like foliage, leaves on a tree, or complex
holographic effects.

Note

When you create emission points from meshes, you can only select a single node as
emission source. If you want particles to emit from multiple shapes, you either
have to create several particle systems or combine the meshes into one in an
external DCC software.

![Creating emission points](../../../_images/particle_create_emission_points.png)

Create particle emission points...

![Select mesh for emission](../../../_images/particle_select_emission_mesh.png)

...from a mesh instance as the source

![Set emission density](../../../_images/particle_emission_density.png)

More points = higher particle density

To make use of this feature, start by creating a particle system in the current scene.
Add a mesh instance that serves as the source of the particle emission points. With the
particle system selected, navigate to the viewport menu and select the GPUParticles3D
entry. From there, select Create Emission Points From Node.

A dialog window will pop up and ask you to select a node as the emission source.
Choose one of the mesh instances in the scene and confirm your selection. The next
dialog window deals with the amount of points and how to generate them.

Emission Points controls the total number of points that you are about to generate.
Particles will spawn from these points, so what to enter here depends on the
size of the source mesh (how much area you have to cover) and the desired density of
the particles.

Emission Source offers 3 different options for how the points are generated.
Select Surface Points if all you want to do is distribute the emission points across the
surface of the mesh. Select Surface Points + Normal (Directed) if you also want to
generate information about the surface normals and make particles move in the direction
that the normals point at. The last option, Volume, creates emission points everywhere
inside the mesh, not just across its surface.

The emission points are stored in the particle system's local coordinate system, so
you can move the particle node around and the emission points will follow. This might be
useful when you want to use the same particle system in several different places. On the
other hand, you might have to regenerate the emission points when you move either
the particle system or the source mesh.

## Emission shape textures

![Emission textures](../../../_images/particle_emission_textures.png)

The available emission shape textures

All the data for complex particle emission shapes is stored in a set of textures. How
many, depends on the type of emission shape you use. If you set the Shape property
in the Emission Shape group on the particle process material to Points, you
have access to 2 texture properties, the Point Texture and the Color Texture.
Set it to Directed Points and there is a third property called Normal Texture.

Point Texture contains all possible emission points that were generated in the
previous step. A point is randomly selected for every particle when it spawns.
Normal Texture, if it exists, provides a direction vector at that same location.
If the Color Texture property is also set, it provides color for the particle,
sampled at the same location as the other two textures and modulating any other color
that was set up on the process material.

There is also the Point Count property that you can use to change the number of
emission points at any time after creating the emission shape. This includes dynamically
at runtime while the playing the game.
# High dynamic range lighting

## Introduction

Normally, an artist does all the 3D modeling, then all the texturing, looks at
their awesome looking model in the 3D modeling software and says "looks
fantastic, ready for integration!" then goes into the game, lighting is setup
and the game runs.

So at what point does all this "HDR" business come into play? To understand
the answer, we need to look at how displays behave.

Your display outputs linear light ratios from some maximum to some minimum
intensity. Modern game engines perform complex math on linear light values in
their respective scenes. So what's the problem?

The display has a limited range of intensity, depending on the display type.
The game engine renders to an unlimited range of intensity values, however.
While "maximum intensity" means something to an sRGB display, it has no bearing
in the game engine; there is only a potentially infinitely wide range
of intensity values generated per frame of rendering.

This means that some transformation of the scene light intensity, also known
as scene-referred light ratios, need to be transformed and mapped to fit
within the particular output range of the chosen display. This can be most
easily understood if we consider virtually photographing our game engine scene
through a virtual camera. Here, our virtual camera would apply a particular
camera rendering transform to the scene data, and the output would be ready
for display on a particular display type.

Note

Godot supports high dynamic range output. You can read more about this
on the HDR output page.

For advanced users, it possible to get a non-tonemapped image
of the viewport with full HDR data, which can then be saved to an OpenEXR file.

## Computer displays

Almost all displays require a nonlinear encoding for the code values sent
to them. The display in turn, using its unique transfer characteristic,
"decodes" the code value into linear light ratios of output, and projects
the ratios out of the uniquely colored lights at each reddish, greenish,
and blueish emission site.

For a majority of computer displays, the specifications of the display are
outlined in accordance with IEC 61966-2-1, also known as the
1996 sRGB specification. This specification outlines how an sRGB display
is to behave, including the color of the lights in the LED pixels as well as
the transfer characteristics of the input (OETF) and output (EOTF).

Not all displays use the same OETF and EOTF as a computer display.
For example, television broadcast displays use the BT.1886 EOTF.
However, Godot only supports sRGB and HDR displays.

The sRGB standard is based around the nonlinear relationship between the current
to light output of common desktop computing CRT displays.

![../../_images/hdr_gamma.png](../../_images/hdr_gamma.png)

The mathematics of a scene-referred model require that we multiply the scene by
different values to adjust the intensities and exposure to different
light ranges. The transfer function of the display can't appropriately render
the wider dynamic range of the game engine's scene output using the simple
transfer function of the display. A more complex approach to encoding
is required.

## Scene linear & asset pipelines

Working in scene-linear sRGB is more complex than pressing a single switch. First,
imported image assets must be converted to linear light ratios on import. Even
when linearized, those assets may not be perfectly well-suited for use
as textures, depending on how they were generated.

There are two ways to do this:

### sRGB transfer function to display linear ratios on image import

This is the easiest method of using sRGB assets, but it's not the most ideal.
One issue with this is loss of quality. Using 8 bits per channel to represent
linear light ratios is not sufficient to quantize the values correctly.
These textures may also be compressed later, which can exacerbate the problem.

### Hardware sRGB transfer function to display linear conversion

The GPU will do the conversion after reading the texel using floating-point.
This works fine on PC and consoles, but most mobile devices don't support it,
or they don't support it on compressed texture formats (iOS for example).

### Scene linear to display-referred nonlinear

After all the rendering is done, the scene linear render requires transforming
to a suitable output such as an sRGB display. To do this, enable sRGB conversion
in the current Environment (more on that below).

Keep in mind that the sRGB -> Display Linear and Display Linear -> sRGB
conversions must always be both enabled. Failing to enable one of them will
result in horrible visuals suitable only for avant-garde experimental
indie games.

## Parameters of HDR

HDR settings can be found in the Environment
resource. Most of the time, these are found inside a
WorldEnvironment
node or set in a Camera node. For more information, see
Environment and post-processing.
# Global illumination

- Introduction to global illumination
- Using Voxel global illumination
- Signed distance field global illumination (SDFGI)
- Using Lightmap global illumination
- Reflection probes
- Faking global illumination
# Introduction to global illumination

## What is global illumination?

Global illumination is a catch-all term used to describe a system of lighting
that uses both direct light (light that comes directly from a light source) and
indirect light (light that bounces from a surface). In a 3D rendering engine,
global illumination is one of the most important elements to achieving
realistic lighting. Global illumination aims to mimic how light behaves
in real life, such as light bouncing on surfaces and light being emitted
from emissive materials.

In the example below, the entire scene is illuminated by an emissive material
(the white square at the top). The white wall and ceiling on the back is tinted
red and green close to the walls, as the light bouncing on the colored walls is
being reflected back onto the rest of the scene.

![../../../_images/global_illumination_example.png](../../../_images/global_illumination_example.png)

Global illumination is composed of several key concepts:

### Indirect diffuse lighting

This is the lighting that does not change depending on the camera's angle.
There are two main sources of indirect diffuse lighting:

- Light bouncing on surfaces. This bounced lighting is multiplied with the
material's albedo color. The bounced lighting can then be reflected by other
surfaces, with decreasing impact due to light attenuation. In real life,
light bounces an infinite number of times. However, for performance
reasons, this can't be simulated in a game engine. Instead, the number of
bounces is typically limited to 1 or 2 (or up to 16 when baking lightmaps). A
greater number of bounces will lead to more realistic light falloff in shaded
areas, at the cost of lower performance or greater bake times.
- Emissive materials can also emit light that can be bounced on surfaces.
This acts as a form of area lighting. Instead of having an infinitely
small point emit light using an OmniLight3D or SpotLight3D node,
an area of a determined size will emit light using its own surface.

Direct diffuse lighting is already handled by the light nodes themselves, which
means that global illumination algorithms only try to represent indirect
lighting.

Different global illumination techniques offer varying levels of accuracy
to represent indirect diffuse lighting. See the comparison table at the bottom
of this page for more information.

To provide more accurate ambient occlusion for small objects, screen-space ambient occlusion
(SSAO) can be enabled in the environment
settings. SSAO has a significant performance cost, so make sure to disable
it when targeting low-end hardware.

Note

Indirect diffuse lighting may be a source of color banding in scenes with no
detailed textures. This results in light gradients not being smooth, but
having a visible "stepping" effect instead. See the
Color banding section in the 3D rendering
limitations documentation for ways to reduce this effect.

### Specular lighting

Specular lighting is also referred to as reflections.
This is the lighting that changes in intensity depending on the camera's angle.
This specular lighting can be direct or indirect.

Most global illumination techniques offer a way to render specular lighting.
However, the degree of accuracy at which specular lighting is rendered varies
greatly from technique to technique. See the comparison table at the bottom
of this page for more information.

To provide more accurate reflections for small objects, screen-space reflections (SSR)
can be enabled in the environment settings.
SSR has a significant performance cost (even more so than SSAO), so make sure to disable
it when targeting low-end hardware.

## Which global illumination technique should I use?

When determining a global illumination (GI) technique to use,
there are several criteria to keep in mind:

- Performance. Real-time GI techniques are usually more expensive
compared to semi-real-time or baked techniques. Note that most of the cost in
GI rendering is spent on the GPU, rather than the CPU.
- Visuals. On top of not performing the best, real-time GI techniques
generally don't provide the best visual output. This is especially the case in
a mostly static scene where the dynamic nature of real-time GI is not easily
noticeable. If maximizing visual quality is your goal, baked techniques will
often look better and will result in fewer light leaks.
- Real-time ability. Some GI techniques are fully real-time,
whereas others are only semi-real-time or aren't real-time at all.
Semi-real-time techniques have restrictions that fully real-time techniques don't.
For instance, dynamic objects may not contribute emissive lighting to the scene.
Non-real-time techniques do not support any form of dynamic GI,
so it must be faked using other techniques if needed (such as placing positional lights
near emissive surfaces).
Real-time ability also affects the GI technique's viability in procedurally
generated levels.
- User work needed. Some GI techniques are fully automatic, whereas others
require careful planning and manual work on the user's side. Depending on your
time budget, some GI techniques may be preferable to others.

Here's a comparison of all the global illumination techniques available in Godot:

### Performance

In order of performance from fastest to slowest:

- ReflectionProbe:

ReflectionProbes with their update mode set to Always are much more
expensive than probes with their update mode set to Once (the default).
Suited for integrated graphics when using the Once update mode.
Available in all renderers.
  - ReflectionProbes with their update mode set to Always are much more
expensive than probes with their update mode set to Once (the default).
Suited for integrated graphics when using the Once update mode.
Available in all renderers.

- LightmapGI:

Lights can be baked with indirect lighting only, or fully baked on a
per-light basis to further improve performance. Hybrid setups can be used
(such as having a real-time directional light and fully baked positional lights).
Directional information can be enabled before baking to improve visuals at
a small performance cost (and at the cost of larger file sizes).
Suited for integrated graphics.
Available in all renderers. However, baking lightmaps requires hardware
with RenderingDevice support.
  - Lights can be baked with indirect lighting only, or fully baked on a
per-light basis to further improve performance. Hybrid setups can be used
(such as having a real-time directional light and fully baked positional lights).
Directional information can be enabled before baking to improve visuals at
a small performance cost (and at the cost of larger file sizes).
Suited for integrated graphics.
Available in all renderers. However, baking lightmaps requires hardware
with RenderingDevice support.

- VoxelGI:

The bake's number of subdivisions can be adjusted to balance between performance and quality.
The VoxelGI rendering quality can be adjusted in the Project Settings.
The rendering can optionally be performed at half resolution
(and then linearly scaled) to improve performance significantly.
Not available when using the Mobile or Compatibility renderers.
  - The bake's number of subdivisions can be adjusted to balance between performance and quality.
The VoxelGI rendering quality can be adjusted in the Project Settings.
The rendering can optionally be performed at half resolution
(and then linearly scaled) to improve performance significantly.
Not available when using the Mobile or Compatibility renderers.

- Screen-space indirect lighting (SSIL):

The SSIL quality and number of blur passes can be adjusted in the Project Settings.
By default, SSIL rendering is performed at half resolution (and then linearly scaled)
to ensure a reasonable performance level.
Not available when using the Mobile or Compatibility renderers.
  - The SSIL quality and number of blur passes can be adjusted in the Project Settings.
By default, SSIL rendering is performed at half resolution (and then linearly scaled)
to ensure a reasonable performance level.
Not available when using the Mobile or Compatibility renderers.

- SDFGI:

The number of cascades can be adjusted to balance performance and quality.
The number of rays thrown per frame can be adjusted in the Project Settings.
The rendering can optionally be performed at half resolution
(and then linearly scaled) to improve performance significantly.
Not available when using the Mobile or Compatibility renderers.
  - The number of cascades can be adjusted to balance performance and quality.
The number of rays thrown per frame can be adjusted in the Project Settings.
The rendering can optionally be performed at half resolution
(and then linearly scaled) to improve performance significantly.
Not available when using the Mobile or Compatibility renderers.

### Visuals

For comparison, here's a 3D scene with no global illumination options used:

![A 3D scene without any form of global illumination (only constant environment lighting). The box and sphere near the camera are both dynamic objects.](../../../_images/gi_none.png)

A 3D scene without any form of global illumination (only constant environment lighting). The box and sphere near the camera are both dynamic objects.

Here's how Godot's various global illumination techniques compare:

- VoxelGI:  Good reflections and indirect lighting, but beware of leaks.

Due to its voxel-based nature, VoxelGI will exhibit light leaks if walls and floors are too thin.
It's recommended to make sure all solid surfaces are at least as thick as one voxel.
Streaking artifacts may also be visible on sloped surfaces. In this case,
tweaking the bias properties or rotating the VoxelGI node can help combat
this.

VoxelGI in action.
  - Due to its voxel-based nature, VoxelGI will exhibit light leaks if walls and floors are too thin.
It's recommended to make sure all solid surfaces are at least as thick as one voxel.
Streaking artifacts may also be visible on sloped surfaces. In this case,
tweaking the bias properties or rotating the VoxelGI node can help combat
this.

VoxelGI in action.

- SDFGI:  Good reflections and indirect lighting, but beware of leaks and visible cascade shifts.

GI level of detail varies depending on the distance
between the camera and surface.
Leaks can be reduced significantly by enabling the Use Occlusion
property. This has a small performance cost, but it often results in fewer
leaks compared to VoxelGI.
Cascade shifts may be visible when the camera moves fast. This can be made
less noticeable by adjusting the cascade sizes or using fog.

SDFGI in action.
  - GI level of detail varies depending on the distance
between the camera and surface.
Leaks can be reduced significantly by enabling the Use Occlusion
property. This has a small performance cost, but it often results in fewer
leaks compared to VoxelGI.
Cascade shifts may be visible when the camera moves fast. This can be made
less noticeable by adjusting the cascade sizes or using fog.

SDFGI in action.

- Screen-space indirect lighting (SSIL):  Good secondary source of indirect lighting, but no reflections.

SSIL is designed to be used as a complement to another GI technique such as
VoxelGI, SDFGI or LightmapGI. SSIL works best for small-scale details, as it
cannot provide accurate indirect lighting for large structures on its own.
SSIL can provide real-time indirect lighting in situations where other GI
techniques fail to capture small-scale details or dynamic objects. Its
screen-space nature will result in some artifacts, especially when objects
enter and leave the screen. SSIL works using the last frame's color (before
post-processing) which means that emissive decals and custom shaders are
included (as long as they're present on screen).

SSIL in action (without any other GI technique). Notice the emissive lighting around the yellow box.
  - SSIL is designed to be used as a complement to another GI technique such as
VoxelGI, SDFGI or LightmapGI. SSIL works best for small-scale details, as it
cannot provide accurate indirect lighting for large structures on its own.
SSIL can provide real-time indirect lighting in situations where other GI
techniques fail to capture small-scale details or dynamic objects. Its
screen-space nature will result in some artifacts, especially when objects
enter and leave the screen. SSIL works using the last frame's color (before
post-processing) which means that emissive decals and custom shaders are
included (as long as they're present on screen).

SSIL in action (without any other GI technique). Notice the emissive lighting around the yellow box.

- LightmapGI:  Excellent indirect lighting, decent reflections (optional).

This is the only technique where the number of light bounces
can be pushed above 2 (up to 16). When directional information
is enabled, spherical harmonics (SH) are used
to provide blurry reflections.

LightmapGI in action. Only indirect lighting is baked here, but direct light can also be baked.
  - This is the only technique where the number of light bounces
can be pushed above 2 (up to 16). When directional information
is enabled, spherical harmonics (SH) are used
to provide blurry reflections.

LightmapGI in action. Only indirect lighting is baked here, but direct light can also be baked.

- ReflectionProbe:  Good reflections, but poor indirect lighting.

Indirect lighting can be disabled, set to a constant color spread throughout
the probe, or automatically read from the probe's environment (and applied
as a cubemap). This essentially acts as local ambient lighting. Reflections
and indirect lighting are blended with other nearby probes.

ReflectionProbe in action (without any other GI technique). Notice the reflective sphere.
  - Indirect lighting can be disabled, set to a constant color spread throughout
the probe, or automatically read from the probe's environment (and applied
as a cubemap). This essentially acts as local ambient lighting. Reflections
and indirect lighting are blended with other nearby probes.

ReflectionProbe in action (without any other GI technique). Notice the reflective sphere.

### Real-time ability

- VoxelGI:  Fully real-time.

Indirect lighting and reflections are fully real-time. Dynamic objects can
receive GI and contribute to it with their emissive surfaces. Custom
shaders can also emit their own light, which will be emitted accurately.
Viable for procedurally generated levels if they are generated in advance
(and not during gameplay). Baking requires several seconds or more to complete,
but it can be done from both the editor and an exported project.
  - Indirect lighting and reflections are fully real-time. Dynamic objects can
receive GI and contribute to it with their emissive surfaces. Custom
shaders can also emit their own light, which will be emitted accurately.
Viable for procedurally generated levels if they are generated in advance
(and not during gameplay). Baking requires several seconds or more to complete,
but it can be done from both the editor and an exported project.

- SDFGI:  Semi-real-time.

Cascades are generated in real-time, making SDFGI
viable for procedurally generated levels (including when structures are generated
during gameplay).
Dynamic objects can receive GI, but not contribute to it. Emissive lighting
will only update when an object enters a cascade, so it may still work for
slow-moving objects.
  - Cascades are generated in real-time, making SDFGI
viable for procedurally generated levels (including when structures are generated
during gameplay).
Dynamic objects can receive GI, but not contribute to it. Emissive lighting
will only update when an object enters a cascade, so it may still work for
slow-moving objects.

- Screen-space indirect lighting (SSIL):  Fully real-time.

SSIL works with both static and dynamic lights. It also works with both
static and dynamic occluders (including emissive materials).
  - SSIL works with both static and dynamic lights. It also works with both
static and dynamic occluders (including emissive materials).

- LightmapGI:  Baked, and therefore not real-time.

Both indirect lighting and SH reflections are baked and can't be changed at
runtime. Real-time GI must be
simulated via other means,
such as real-time positional lights. Dynamic objects receive indirect lighting
via light probes, which can be placed automatically or manually by the user
(LightmapProbe node). Not viable for procedurally generated levels,
as baking lightmaps is only possible from the editor.
  - Both indirect lighting and SH reflections are baked and can't be changed at
runtime. Real-time GI must be
simulated via other means,
such as real-time positional lights. Dynamic objects receive indirect lighting
via light probes, which can be placed automatically or manually by the user
(LightmapProbe node). Not viable for procedurally generated levels,
as baking lightmaps is only possible from the editor.

- ReflectionProbe:  Optionally real-time.

By default, reflections update when the probe is moved.
They update as often as possible if the update mode
is set to Always (which is expensive).
Indirect lighting must be configured manually by the user, but can be changed
at runtime without causing an expensive computation to happen behind the scenes.
This makes ReflectionProbes viable for procedurally generated levels.
  - By default, reflections update when the probe is moved.
They update as often as possible if the update mode
is set to Always (which is expensive).
  - Indirect lighting must be configured manually by the user, but can be changed
at runtime without causing an expensive computation to happen behind the scenes.
This makes ReflectionProbes viable for procedurally generated levels.

### User work needed

- VoxelGI: One or more VoxelGI nodes need to be created and baked.

Adjusting extents correctly is required to get good results. Additionally
rotating the node and baking again can help combat leaks or streaking
artifacts in certain situations. Bake times are fast – usually below
10 seconds for a scene of medium complexity.
  - Adjusting extents correctly is required to get good results. Additionally
rotating the node and baking again can help combat leaks or streaking
artifacts in certain situations. Bake times are fast – usually below
10 seconds for a scene of medium complexity.

- SDFGI: Very little.

SDFGI is fully automatic; it only needs to be enabled in the Environment resource.
The only manual work required is to set MeshInstances' bake mode property correctly.
No node needs to be created, and no baking is required.
  - SDFGI is fully automatic; it only needs to be enabled in the Environment resource.
The only manual work required is to set MeshInstances' bake mode property correctly.
No node needs to be created, and no baking is required.

- Screen-space indirect lighting (SSIL): Very little.

SSIL is fully automatic; it only needs to be enabled in the Environment resource.
No node needs to be created, and no baking is required.
  - SSIL is fully automatic; it only needs to be enabled in the Environment resource.
No node needs to be created, and no baking is required.

- LightmapGI: Requires UV2 setup and baking.

Static meshes must be reimported with UV2 and lightmap generation enabled.
On a dedicated GPU, bake times are relatively fast thanks to the GPU-based
lightmap baking – usually below 1 minute for a scene of medium complexity.
  - Static meshes must be reimported with UV2 and lightmap generation enabled.
On a dedicated GPU, bake times are relatively fast thanks to the GPU-based
lightmap baking – usually below 1 minute for a scene of medium complexity.

- ReflectionProbe: Placed manually by the user.

### Summary

If you are unsure about which GI technique to use:

- For desktop games, it's a good idea to start with SDFGI
first as it requires the least amount of setup. Move to other GI techniques
later if needed. To improve performance on low-end GPUs and integrated
graphics, consider adding an option to disable SDFGI or VoxelGI in your game's settings. SDFGI can be disabled in the
Environment resource, and VoxelGI can be disabled by hiding the VoxelGI
node(s). To further improve visuals on high-end setups, add an option to
enable SSIL in your game's settings.
- For mobile games, LightmapGI and
ReflectionProbes are the only supported options.
See also Alternatives to GI techniques.

See also

You can compare global illumination techniques in action using the
Global Illumination demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/global_illumination].

### Which global illumination mode should I use on meshes and lights?

Regardless of which global illumination technique you use, there is no
universally "better" global illumination mode. Still, here are some
recommendations for meshes:

- For static level geometry, use the Static global illumination mode (default).
- For small dynamic geometry and players/enemies, use the Disabled global
illumination mode. Small dynamic geometry will not be able to contribute a significant
amount of indirect lighting, due to the geometry being smaller than a voxel.
If you need indirect lighting for small dynamic objects, it can be simulated
using an OmniLight3D or SpotLight3D node parented to the object.
- For large dynamic level geometry (such as a moving train), use the
Dynamic global illumination mode. Note that this only has an effect with
VoxelGI, as SDFGI and LightmapGI do not support global illumination with
dynamic objects.

Here are some recommendations for light bake modes:

- For static level lighting, use the Static bake mode.
The Static mode is also suitable for dynamic lights that don't change
much during gameplay, such as a flickering torch.
- For short-lived dynamic effects (such as a weapon), use the Disabled
bake mode to improve performance.
- For long-lived dynamic effects (such as a rotating alarm light), use the
Dynamic bake mode to improve quality (default). Note that this only has
an effect with VoxelGI and SDFGI, as LightmapGI does not support global
illumination with dynamic lights.

## Alternatives to GI techniques

If none of the GI techniques mentioned above fits, it's still possible to
simulate GI by placing additional lights manually.
This requires more manual work, but it can offer good performance and good
visuals if done right. This approach is still used in many modern games to this
day.

When targeting low-end hardware in situations where using LightmapGI is not
viable (such as procedurally generated levels), relying on environment lighting
alone or a constant ambient light factor may be a necessity. This may result in
flatter visuals, but adjusting the ambient light color and sky contribution
still makes it possible to achieve acceptable results in most cases.
# Using Voxel global illumination

VoxelGI is a form of fully real-time global illumination, intended to be used
for small/medium-scale 3D scenes. VoxelGI is fairly demanding on the GPU, so
it's best used when targeting dedicated graphics cards.

Important

VoxelGI is only supported when using the Forward+ renderer, not the Mobile or
Compatibility renderers.

See also

Not sure if VoxelGI is suited to your needs?
See Which global illumination technique should I use?
for a comparison of GI techniques available in Godot 4.

## Visual comparison

![VoxelGI disabled.](../../../_images/gi_none.png)

VoxelGI disabled.

![VoxelGI enabled.](../../../_images/gi_voxel_gi.png)

VoxelGI enabled.

## Setting up VoxelGI

1. Make sure your static level geometry is imported with the Light Baking option
set to Static or Static Lightmaps in the Import dock.
For manually added MeshInstance3D nodes, make sure the Global Illumination > Mode
property is set to Static in the inspector.
2. Create a VoxelGI node in the Scene tree dock.
3. Move the VoxelGI node to the center of the area you want it to cover by
dragging the manipulation gizmo in the 3D viewport. Then adjust the VoxelGI's
extents by dragging the red points in the 3D viewport (or enter values in the
inspector). Make sure the VoxelGI's extents aren't unnecessarily large, or
quality will suffer.
4. Select the VoxelGI node and click Bake at the top of the 3D editor viewport.
This will take at least a few seconds to complete (depending on the number of VoxelGI
subdivisions and scene complexity).

If at least one mesh contained within the VoxelGI's extents has its global
illumination mode set to Static, you should see indirect lighting appear
within the scene.

Note

To avoid bloating text-based scene files with large amounts of binary data,
make sure the VoxelGIData resource is always saved to an external binary file.
This file must be saved with a .res (binary resource) extension instead of
.tres (text-based resource).
Using an external binary resource for VoxelGIData will keep your text-based
scene small while ensuring it loads and saves quickly.

## VoxelGI node properties

The following properties can be adjusted in the VoxelGI node inspector before
baking:

- Subdiv: Higher values result in more precise indirect lighting, at the cost
of lower performance, longer bake times and increased storage requirements.
- Extents: Represents the size of the box in which indirect lighting should
be baked. Extents are centered around the VoxelGI node's origin.

The following properties can be adjusted in the VoxelGIData resource that is
contained within a VoxelGI node after it has been baked:

- Dynamic Range: The maximum brightness that can be represented in indirect lighting.
Higher values make it possible to represent brighter indirect light,
at the cost of lower precision (which can result in visible banding).
If in doubt, leave this unchanged.
- Energy: The indirect lighting's overall energy. This also effects the energy
of direct lighting emitted by meshes with emissive materials.
- Bias: Optional bias added to lookups into the voxel buffer at runtime.
This helps avoid self-occlusion artifacts.
- Normal Bias: Similar to Bias, but offsets the lookup into the voxel buffer
by the surface normal. This also helps avoid self-occlusion artifacts. Higher
values reduce self-reflections visible in non-rough materials, at the cost of
more visible light leaking and flatter-looking indirect lighting. To
prioritize hiding self-reflections over lighting quality, set Bias to
0.0 and Normal Bias to a value between 1.0 and 2.0.
- Propagation: The energy factor to use for bounced indirect lighting.
Higher values will result in brighter, more diffuse lighting
(which may end up looking too flat). When Use Two Bounces is enabled,
you may want to decrease Propagation to compensate for the overall brighter
indirect lighting.
- Use Two Bounces: If enabled, lighting will bounce twice instead of just once.
This results in more realistic-looking indirect lighting, and makes indirect lighting
visible in reflections as well. Enabling this generally has no noticeable performance cost.
- Interior: If enabled, environment sky lighting will not be taken into account by VoxelGI.
This should be enabled in indoor scenes to avoid light leaking from the environment.

## VoxelGI interaction with lights and objects

To ensure correct visuals when using VoxelGI, you must configure your meshes
and lights' global illumination properties according to their purpose in the
scene (static or dynamic).

There are 3 global illumination modes available for meshes:

- Disabled: The mesh won't be taken into account for VoxelGI baking.
The mesh will receive indirect lighting from the scene, but it will not
contribute indirect lighting to the scene.
- Static (default): The mesh will be taken into account for VoxelGI baking. The mesh will
both receive and contribute indirect lighting to the scene. If the mesh
is changed in any way after baking, the VoxelGI node must be baked again.
Otherwise, indirect lighting will look incorrect.
- Dynamic: The mesh won't be taken into account for VoxelGI baking, but it will
still receive and contribute indirect lighting to the scene in real-time.
This option is much slower compared to Static. Only use the Dynamic
global illumination mode on large meshes that will change significantly during gameplay.

Note

For meshes with the Static bake mode, the VoxelGI baking system is not able
to make use of custom shaders (ShaderMaterial). These meshes will be
considered to be pure black, only acting as light blockers. You can make
VoxelGI take custom shaders into account by using the Dynamic bake mode
for these objects, but this has a performance cost.

For BaseMaterial3D, some properties are currently ignored during baking.
This can impact visuals if the material's albedo or emission texture was designed
around using certain UV mappings:

- UV1 > Offset
- UV1 > Scale
- UV1 > Triplanar
- Emission > On UV2

Additionally, there are 3 bake modes available for lights
(DirectionalLight3D, OmniLight3D and SpotLight3D):

- Disabled: The light won't be taken into account for VoxelGI baking.
The light won't contribute indirect lighting to the scene.
- Static: The light will be taken into account for VoxelGI baking.
The light will contribute indirect lighting to the scene. If the light
is changed in any way after baking, the VoxelGI node must be baked again or
indirect lighting will look incorrect. If in doubt, use this mode for level lighting.
- Dynamic (default): The light won't be taken into account for VoxelGI baking,
but it will still contribute indirect lighting to the scene in real-time.
This option is slower compared to Static. Only use the Dynamic global
illumination mode on lights that will change significantly during gameplay.

Note

The amount of indirect energy emitted by a light depends on its color,
energy and indirect energy properties. To make a specific light emit more
or less indirect energy without affecting the amount of direct light emitted
by the light, adjust the Indirect Energy property in the Light3D inspector.

See also

See Which global illumination mode should I use on meshes and lights?
for general usage recommendations.

## Adjusting VoxelGI performance and quality

Since VoxelGI is relatively demanding, it will perform best on systems with recent
dedicated GPUs. On older dedicated GPUs and integrated graphics,
tweaking the settings is necessary to achieve reasonable performance.

In the Project Settings' Rendering > Global Illumination section,
VoxelGI quality can also be adjusted in two ways:

- Voxel Gi > Quality: If set to Low
instead of High, voxel cone tracing will only use 4 taps instead of 6.
This speeds up rendering at the cost of less pronounced ambient occlusion.
- Gi > Use Half Resolution: If enabled, both VoxelGI and SDFGI will have
their GI buffer rendering at halved resolution. For instance, when rendering
in 3840×2160, the GI buffer will be computed at a 1920×1080 resolution.
Enabling this option saves a lot of GPU time, but it can introduce visible
aliasing around thin details.

Note that the Advanced toggle must be enabled in the project settings dialog
for the above settings to be visible.

Additionally, VoxelGI can be disabled entirely by hiding the VoxelGI node.
This can be used for comparison purposes or to improve performance on low-end systems.

## Reducing VoxelGI light leaks and artifacts

After baking VoxelGI, you may notice indirect light is leaking at some spots
in your level geometry. This can be remedied in several ways:

- For both light leaking and artifacts, try moving or rotating the VoxelGI node
then bake it again.
- To combat light leaking in general, ensure your level geometry is fully sealed.
This is best done in the 3D modeling software used to design the level,
but primitive MeshInstance3D nodes with their global illumination mode set to
Static can also be used.
- To combat light leaking with thin geometry, it's recommended to make the geometry
in question thicker. If this is not possible, then add a primitive MeshInstance3D
node with its global illumination mode set to Static. Bake VoxelGI again,
then hide the primitive MeshInstance3D node (it will still be taken into account by VoxelGI).
For optimal results, the MeshInstance3D should have a material whose color
matches the original thin geometry.
- To combat artifacts that can appear on reflective surfaces, try increasing
Bias and/or Normal Bias in the VoxelGIData resource as described above.
Do not increase these values too high, or light leaking will become more pronounced.

If you notice VoxelGI nodes popping in and out of existence as the camera moves,
this is most likely because the engine is rendering too many VoxelGI instances
at once. Godot is limited to rendering 8 VoxelGI nodes at once, which means up
to 8 instances can be in the camera view before some of them will start
flickering.

Additionally, for performance reasons, Godot can only blend between 2 VoxelGI
nodes at a given pixel on the screen. If you have more than 2 VoxelGI nodes
overlapping, global illumination may appear to flicker as the camera moves or
rotates.
# Signed distance field global illumination (SDFGI)

Signed distance field global illumination (SDFGI) is a novel technique available
in Godot. It provides semi-real-time global illumination that scales to any
world size and works with procedurally generated levels.

SDFGI supports dynamic lights, but not dynamic occluders or dynamic emissive surfaces.
Therefore, SDFGI provides better real-time ability than
baked lightmaps, but worse real-time ability than
VoxelGI.

From a performance standpoint, SDFGI is one of the most demanding global illumination
techniques in Godot. Like with VoxelGI, there are still many settings available to tweak
its performance requirements at the cost of quality.

Important

SDFGI is only supported when using the Forward+ renderer, not the Mobile or
Compatibility renderers.

See also

Not sure if SDFGI is suited to your needs?
See Which global illumination technique should I use?
for a comparison of GI techniques available in Godot 4.

## Visual comparison

![SDFGI disabled.](../../../_images/gi_none.png)

SDFGI disabled.

![SDFGI enabled.](../../../_images/gi_sdfgi.png)

SDFGI enabled.

## Setting up SDFGI

In Godot, SDFGI is the global illumination technique with the fewest required
steps to enable:

1. Make sure your MeshInstance nodes have their Global Illumination > Mode
property set to Static in the inspector.

> For imported 3D scenes, the bake mode can be configured in the Import dock
> after selecting the 3D scene file in the FileSystem dock.

1. Add a WorldEnvironment node and create an Environment resource for it.
2. Edit the Environment resource, scroll down to the SDFGI section and unfold it.
3. Enable SDFGI > Enabled. SDFGI will automatically follow the camera when it
moves, so you do not need to configure extents (unlike VoxelGI).

## Environment SDFGI properties

In the Environment resource, there are several properties available to adjust
SDFGI appearance and quality:

- Use Occlusion: If enabled, SDFGI will throw additional rays to find and
reduce light leaks. This has a performance cost, so only enable this property
if you actually need it.
- Read Sky Light: If enabled, the environment lighting is represented in the
global illumination. This should be enabled in outdoor scenes and disabled in
fully indoor scenes.
- Bounce Feedback: By default, indirect lighting only bounces once when
using SDFGI. Setting this value above 0.0 will cause SDFGI to bounce more
than once, which provides more realistic indirect lighting at a small
performance cost. Sensible values are usually between 0.3 and 1.0
depending on the scene. Note that in some scenes, values above 0.5 can
cause infinite feedback loops to happen, causing the scene to become extremely
bright in a few seconds' time.
If your indirect lighting looks "splotchy", consider increasing this value above
0.0 to get more uniform-looking lighting. If your lighting ends up looking
too bright as a result, decrease Energy to compensate.
- Cascades: Higher values result in more detailed GI information
(and/or greater maximum distance), but are significantly more expensive on the
CPU and GPU. The performance cost of having more cascades especially increases
when the camera moves fast, so consider decreasing this to 4 or lower
if your camera moves fast.
- Min Cell Size: The minimum SDFGI cell size to use for the nearest, most detailed
cascade. Lower values result in more accurate indirect lighting and reflection
at the cost of lower performance.
Adjusting this setting also affects Cascade 0 Distance and Max Distance automatically.
- Cascade 0 Distance: The distance at which the nearest, most detailed
cascade ends. Greater values make the nearest cascade transition less noticeable,
at the cost of reducing the level of detail in the nearest cascade.
Adjusting this setting also affects Min Cell Size and Max Distance automatically.
- Max Distance: Controls how far away the signed distance field will be computed
(for the least detailed cascade). SDFGI will not have any effect past this distance.
This value should always be set below the Camera's Far value, as there is no benefit
in computing SDFGI past the viewing distance.
Adjusting this setting also affects Min Cell Size and Cascade 0 Distance automatically.
- Y Scale: Controls how far apart SDFGI probes are spread vertically.
By default, vertical spread is the same as horizontal. However, since most
game scenes aren't highly vertical, setting the Y Scale to
75% or even 50% can provide better quality and reduce light leaks
without impacting performance.
- Energy: The brightness multiplier for SDFGI's indirect lighting.
- Normal Bias: The normal bias to use for SDFGI's probe ray bounces.
Unlike Probe Bias, this only increases the value in relation to the
mesh's normals. This makes the bias adjustment more nuanced and avoids
increasing the bias too much for no reason. Increase this
value if you notice striping artifacts in indirect lighting or reflections.
- Probe Bias: The bias to use for SDFGI's probe ray bounces. Increase this
value if you notice striping artifacts in indirect lighting or reflections.

## SDFGI interaction with lights and objects

The amount of indirect energy emitted by a light is governed by its color,
energy and indirect energy properties. To make a specific light emit more
or less indirect energy without affecting the amount of direct light emitted
by the light, adjust the Indirect Energy property in the Light3D inspector.

To ensure correct visuals when using SDFGI, you must configure your meshes
and lights' global illumination properties according to their purpose in the
scene (static or dynamic).

There are 3 global illumination modes available for meshes:

- Disabled: The mesh won't be taken into account in SDFGI generation.
The mesh will receive indirect lighting from the scene, but it will not
contribute indirect lighting to the scene.
- Static (default): The mesh will be taken into account in SDFGI generation.
The mesh will both receive and contribute indirect lighting to the scene. If
the mesh is changed in any way after SDFGI is generated, the camera must move
away from the object then move back close to it for SDFGI to regenerate.
Alternatively, SDFGI can be toggled off and back on. If neither is done,
indirect lighting will look incorrect.
- Dynamic (not supported with SDFGI): The mesh won't be taken into account in SDFGI generation.
The mesh will receive indirect lighting from the scene, but it will not
contribute indirect lighting to the scene.
This acts identical to the **Disabled* bake mode when using SDFGI.*

Additionally, there are 3 bake modes available for lights
(DirectionalLight3D, OmniLight3D and SpotLight3D):

- Disabled: The light won't be taken into account for SDFGI baking.
The light won't contribute indirect lighting to the scene.
- Static: The light will be taken into account for SDFGI baking. The light
will contribute indirect lighting to the scene. If the light is changed in any
way after baking, indirect lighting will look incorrect until the camera moves
away from the light and back (which causes SDFGI to be baked again). will look
incorrect. If in doubt, use this mode for level lighting.
- Dynamic (default): The light won't be taken into account for SDFGI baking,
but it will still contribute indirect lighting to the scene in real-time.
This option is slower compared to Static. Only use the Dynamic global
illumination mode on lights that will change significantly during gameplay.

Note

The amount of indirect energy emitted by a light depends on its color,
energy and indirect energy properties. To make a specific light emit more
or less indirect energy without affecting the amount of direct light emitted
by the light, adjust the Indirect Energy property in the Light3D inspector.

See also

See Which global illumination mode should I use on meshes and lights?
for general usage recommendations.

## Adjusting SDFGI performance and quality

Since SDFGI is relatively demanding, it will perform best on systems with recent
dedicated GPUs. On older dedicated GPUs and integrated graphics,
tweaking the settings is necessary to achieve reasonable performance.

In the Project Settings' Rendering > Global Illumination section,
SDFGI quality can also be adjusted in several ways:

- Sdfgi > Probe Ray Count: Higher values result in better quality,
at the cost of higher GPU usage. If this value is set too low,
this can cause surfaces to have visible "splotches" of indirect lighting on
them due to the number of rays thrown being very low.
- Sdfgi > Frames To Converge: Higher values result in better quality, but GI will take
more time to fully converge. The effect of this setting is especially noticeable when first
loading a scene, or when lights with a bake mode other than Disabled are moving fast.
If this value is set too low, this can cause surfaces to have visible "splotches"
of indirect lighting on them due to the number of rays thrown being very low.
If your scene's lighting doesn't have fast-moving lights that contribute to GI,
consider setting this to 30 to improve quality without impacting performance.
- Sdfgi > Frames To Update Light: Lower values result in moving lights being
reflected faster, at the cost of higher GPU usage. If your scene's lighting
doesn't have fast-moving lights that contribute to GI, consider setting this
to 16 to improve performance.
- Gi > Use Half Resolution: If enabled, both SDFGI and VoxelGI will have
their GI buffer rendering at halved resolution. For instance, when rendering
in 3840×2160, the GI buffer will be computed at a 1920×1080 resolution.
Enabling this option saves a lot of GPU time, but it can introduce visible
aliasing around thin details.

SDFGI rendering performance also depends on the number of cascades and
the cell size chosen in the Environment resource (see above).

## SDFGI caveats

SDFGI has some downsides due to its cascaded nature. When the camera moves,
cascade shifts may be visible in indirect lighting. This can be alleviated
by adjusting the cascade size, but also by adding fog (which will make distant
cascade shifts less noticeable).

Additionally, performance will suffer if the camera moves too fast.
This can be fixed in two ways:

- Ensuring the camera doesn't move too fast in any given situation.
- Temporarily disabling SDFGI in the Environment resource if the camera needs
to be moved at a high speed, then enabling SDFGI once the camera speed slows down.

When SDFGI is enabled, it will also take some time for global illumination
to be fully converged (25 frames by default). This can create a noticeable transition
effect while GI is still converging. To hide this, you can use a ColorRect node
that spans the whole viewport and fade it out when switching scenes using an
AnimationPlayer node.

The signed distance field is only updated when the camera moves in and out of a
cascade. This means that if geometry is modified in the distance, the global
illumination appearance will be correct once the camera gets closer. However, if
a nearby object with a bake mode set to Static or Dynamic is moved (such
as a door), the global illumination will appear incorrect until the camera moves
away from the object.

SDFGI's sharp reflections are only visible on opaque materials. Transparent
materials will only use rough reflections, even if the material's roughness is
lower than 0.2.
# Using Lightmap global illumination

Baked lightmaps are a workflow for adding indirect (or fully baked)
lighting to a scene. Unlike the VoxelGI and
SDFGI approaches, baked lightmaps work fine on low-end PCs
and mobile devices, as they consume almost no resources at runtime. Also unlike
VoxelGI and SDFGI, baked lightmaps can optionally be used to store direct
lighting, which provides even further performance gains.

Unlike VoxelGI and SDFGI, baked lightmaps are completely static. Once baked, they
can't be modified at all. They also don't provide the scene with reflections, so
using Reflection probes together with it on interiors (or using a Sky
on exteriors) is a requirement to get good quality.

As they are baked, they have fewer problems than VoxelGI and SDFGI regarding
light bleeding, and indirect light will often look better. The downside is that
baking lightmaps takes longer compared to baking VoxelGI. While baking VoxelGI
can be done in a matter of seconds, baking lightmaps can take several minutes if
not more. This can slow down iteration speed significantly, so it is recommended
to bake lightmaps only when you actually need to see changes in lighting.
Lightmaps are baked on the GPU, making light baking faster if you have a
mid-range or high-end dedicated GPU.

Baking lightmaps will also reserve baked materials' UV2 slot, which means you can
no longer use it for other purposes in materials (either in the built-in
Standard Material 3D and ORM Material 3D or in custom shaders).

Despite their lack of flexibility, baked lightmaps typically offer both the best
quality and performance at the same time in (mostly) static scenes. This makes
lightmaps still popular in game development, despite lightmaps being the
oldest technique for global illumination in video games.

See also

Not sure if LightmapGI is suited to your needs?
See Which global illumination technique should I use?
for a comparison of GI techniques available in Godot 4.

## Visual comparison

![LightmapGI disabled.](../../../_images/gi_none.png)

LightmapGI disabled.

![LightmapGI enabled (with indirect light baked only).](../../../_images/gi_lightmap_gi_indirect_only.png)

LightmapGI enabled (with indirect light baked only). Direct light is still
real-time, allowing for subtle changes during gameplay.

![LightmapGI enabled (with direct and indirect light baked).](../../../_images/gi_lightmap_gi_direct_and_indirect.png)

LightmapGI enabled (with direct and indirect light baked). Best performance,
but lower quality visuals. Notice the blurrier sun shadow in the top-right
corner.

Here are some comparisons of how LightmapGI vs. VoxelGI look. Notice that
lightmaps are more accurate, but also suffer from the fact
that lighting is on an unwrapped texture, so transitions and resolution may not
be that good. VoxelGI looks less accurate (as it's an approximation), but
smoother overall.

![../../../_images/lightmap_gi_comparison.png](../../../_images/lightmap_gi_comparison.png)

SDFGI is also less accurate compared to LightmapGI. However, SDFGI can support
large open worlds without any need for baking.

## Setting up

Warning

Baking lightmaps in the web editors is not supported due to
graphics API limitations. On the web platform, only rendering lightmaps
that were baked on a different platform is supported.

Note

The LightmapGI node only bakes nodes that are on the same level as the
LightmapGI node (siblings), or nodes that are children of the
LightmapGI node. This allows you to use several LightmapGI nodes to bake
different parts of the scene, independently from each other.

First of all, before the lightmapper can do anything, the objects to be baked need
a UV2 layer and a texture size. A UV2 layer is a set of secondary texture coordinates
that ensures any face in the object has its own place in the UV map. Faces must
not share pixels in the texture.

There are a few ways to ensure your object has a unique UV2 layer and texture size:

### Unwrap on scene import (recommended)

In most scenarios, this is the best approach to use. The only downside is that,
on large models, unwrapping can take a while on import. Nonetheless, Godot will
cache the UV2 across reimports, so it will only be regenerated when needed.

Select the imported scene in the filesystem dock, then go to the Import dock.
There, the following option can be modified:

![../../../_images/lightmap_gi_import.png](../../../_images/lightmap_gi_import.png)

The Meshes > Light Baking option must be set to Static Lightmaps (VoxelGI/SDFGI/LightmapGI):

![../../../_images/lightmap_gi_mesh_import_meshes.png](../../../_images/lightmap_gi_mesh_import_meshes.png)

When unwrapping on import, you can adjust the texture size using the Meshes > Lightmap
Texel Size option. Lower values will result in more detailed lightmaps,
possibly resulting in higher visual quality at the cost of longer bake times and
larger lightmap file sizes. The default value of 0.2 is suited for
small/medium-sized scenes, but you may want to increase it to 0.5 or even
more for larger scenes. This is especially the case if you're baking indirect
lighting only, as indirect light is low-frequency data (which means it doesn't
need high-resolution textures to be accurately represented).

The effect of setting this option is that all meshes within the scene will have
their UV2 maps properly generated.

Warning

When reusing a mesh within a scene, keep in mind that UVs will be generated
for the first instance found. If the mesh is re-used with different scales
(and the scales are wildly different, more than half or twice), this will
result in inefficient lightmaps. To avoid this, adjust the Lightmap
Scale property in the GeometryInstance3D section of a MeshInstance3D node.
This lets you increase the level of lightmap detail for specific
MeshInstance3D nodes (but not decrease it).

Also, the *.unwrap_cache files should not be ignored in version control
as these files guarantee that UV2 reimports are consistent across platforms
and engine versions.

### Unwrap from within Godot

Warning

If this Mesh menu operation is used on an imported 3D scene, the generated
UV2 will be lost when the scene is reloaded.

Godot has an option to unwrap meshes and visualize the UV channels. After
selecting a MeshInstance3D node, it can be found in the Mesh menu at the top
of the 3D editor viewport:

![../../../_images/lightmap_gi_mesh_menu.png](../../../_images/lightmap_gi_mesh_menu.png)

This will generate a second set of UV2 coordinates which can be used for baking.
It will also set the texture size automatically.

### Unwrap from your 3D modeling software

The last option is to do it from your favorite 3D app. This approach is
generally not recommended, but it's explained so that you know it exists.
The main advantage is that, on complex objects that you may want to re-import a
lot, the texture generation process can be quite costly within Godot, so having
it unwrapped before import can be faster.

Simply do an unwrap on the second UV2 layer.

![../../../_images/lightmap_gi_blender.png](../../../_images/lightmap_gi_blender.png)

Then import the 3D scene normally. Remember you will need to set the texture
size on the mesh after import.

![../../../_images/lightmap_gi_lmsize.png](../../../_images/lightmap_gi_lmsize.png)

If you use external meshes on import, the size will be kept. Be wary that most
unwrappers in 3D modeling software are not quality-oriented, as they are meant
to work quickly. You will mostly need to use seams or other techniques to create
better unwrapping.

### Generating UV2 for primitive meshes

Note

This option is only available for primitive meshes such as BoxMesh,
CylinderMesh, PlaneMesh, etc.

Enabling UV2 on primitive meshes allows you to make them receive and contribute
to baked lighting. This can be used in certain lighting setups. For instance,
you could hide a torus that has an emissive material after baking lightmaps to
create an area light that follows the shape of a torus.

By default, primitive meshes do not have UV2 generated to save resources (as
these meshes may be created during gameplay). You can edit a primitive mesh in
the inspector and enable Add UV2 to make the engine procedurally generate
UV2 for a primitive mesh. The default UV2 Padding value is tuned to avoid
most lightmap bleeding, without wasting too much space on the edges. If you
notice lightmap bleeding on a specific primitive mesh only, you may have to
increase UV2 Padding.

Lightmap Size Hint represents the size taken by a single mesh on the
lightmap texture, which varies depending on the mesh's size properties and the
UV2 Padding value. Lightmap Size Hint should not be manually changed, as
any modifications will be lost when the scene is reloaded.

### Generating UV2 for CSG nodes

Since Godot 4.4, you can
convert a CSG node and its children to a MeshInstance3D.
This can be used to bake lightmaps on a CSG node by following these steps:

- Select the root CSG node and choose CSG > Bake Mesh Instance at the top of the 3D editor viewport.
- Hide the root CSG node that was just baked (it is not hidden automatically).
- Select the newly created MeshInstance3D node and choose Mesh > Unwrap UV2 for Lightmap/AO.
- Bake lightmaps.

Tip

Remember to keep the original CSG node in the scene tree, so that you can
perform changes to the geometry later if needed. To make changes to the
geometry, remove the MeshInstance3D node and make the root CSG node visible
again.

### Checking UV2

In the Mesh menu mentioned before, the UV2 texture coordinates can be visualized.
If something is failing, double-check that the meshes have these UV2 coordinates:

![../../../_images/lightmap_gi_uvchannel.png](../../../_images/lightmap_gi_uvchannel.png)

## Setting up the scene

Before anything is done, a LightmapGI node needs to be added to a scene.
This will enable light baking on all nodes (and sub-nodes) in that scene, even
on instanced scenes.

![../../../_images/lightmap_gi_scene.png](../../../_images/lightmap_gi_scene.png)

A sub-scene can be instanced several times, as this is supported by the baker.
Each instance will be assigned a lightmap of its own. To avoid issues with
inconsistent lightmap texel scaling, make sure to respect the rule about mesh
scaling mentioned before.

### Setting up meshes

For a MeshInstance3D node to take part in the baking process, it needs to have
its bake mode set to Static. Meshes that have their bake mode set to Disabled
or Dynamic will be ignored by the lightmapper.

![../../../_images/lightmap_gi_use.png](../../../_images/lightmap_gi_use.png)

When auto-generating lightmaps on scene import, this is enabled automatically.

### Setting up lights

Lights are baked with indirect light only by default. This means that shadowmapping
and lighting are still dynamic and affect moving objects, but light bounces from
that light will be baked.

Lights can be disabled (no bake) or be fully baked (direct and indirect). This
can be controlled from the Bake Mode menu in lights:

![../../../_images/lightmap_gi_bake_mode.png](../../../_images/lightmap_gi_bake_mode.png)

The modes are:

### Disabled

The light is ignored when baking lightmaps. This is the mode to use for dynamic
lighting effects such as explosions and weapon effects.

Warning

Hiding a light has no effect on the resulting lightmap bake. This means
you must use the Disabled bake mode instead of hiding the Light node by
disabling its Visible property.

### Dynamic

This is the default mode, and is a compromise between performance and real-time
friendliness. Only indirect lighting will be baked. Direct light and shadows are
still real-time, as they would be without LightmapGI.

This mode allows performing subtle changes to a light's color, energy and
position while still looking fairly correct. For example, you can use this
to create flickering static torches that have their indirect light baked.

Depending on the value of Shadowmask Mode, it is possible to still get
distant baked shadows for DirectionalLight3D. This allows shadows up close to be
real-time and show dynamic objects, while allowing static objects in the
distance to still cast shadows.

### Static

Both indirect and direct lighting will be baked. Since static surfaces can skip
lighting and shadow computations entirely, this mode provides the best
performance along with smooth shadows that never fade based on distance. The
real-time light will not affect baked surfaces anymore, but it will still affect
dynamic objects. When using the All bake mode on a light, dynamic objects
will not cast real-time shadows onto baked surfaces, so you need to use a
different approach such as blob shadows instead. Blob shadows can be implemented
with a Decal node.

The light will not be adjustable at all during gameplay. Moving the light or
changing its color (or energy) will not have any effect on static surfaces.

Since bake modes can be adjusted on a per-light basis, it is possible to create
hybrid baked light setups. One popular option is to use a real-time
DirectionalLight with its bake mode set to Dynamic, and use the Static
bake mode for OmniLights and SpotLights. This provides good performance while
still allowing dynamic objects to cast real-time shadows in outdoor areas.

Fully baked lights can also make use of light nodes' Size (omni/spot) or
Angular Distance (directional) properties. This allows for shadows with
realistic penumbra that increases in size as the distance between the caster and
the shadow increases. This also has a lower performance cost compared to
real-time PCSS shadows, as only dynamic objects have real-time shadows rendered
on them.

![../../../_images/lightmap_gi_omnilight_size.png](../../../_images/lightmap_gi_omnilight_size.png)

## Baking

To begin the bake process, click the Bake Lightmaps button at the top of the
3D editor viewport when selecting the LightmapGI node:

![../../../_images/lightmap_gi_bake.png](../../../_images/lightmap_gi_bake.png)

This can take from seconds to minutes (or hours) depending on scene size, bake
method and quality selected.

Warning

Baking lightmaps is a process that can require a lot of video memory,
especially if the resulting texture is large. Due to internal limitations,
the engine may also crash if the generated texture size is too large (even
on systems with a lot of video memory).

To avoid crashes, make sure the lightmap texel size in the Import dock is
set to a high enough value.

### Tweaks

- Quality: Four bake quality modes are provided: Low, Medium, High, and
Ultra. Higher quality takes more time, but result in a better-looking lightmap
with less noise. The difference is especially noticeable with emissive
materials or areas that get little to no direct lighting. Each bake quality
mode can be further adjusted in the Project Settings.
- Supersampling: This creates the lightmap at a higher resolution and then
downsamples it. This reduces noise and light leaking, and produces better
shadows with small scale details. However, using it will increase bake times and
memory usage during lightmap baking. The Supersampling Factor changes the size
the lightmap is rendered at before downsampling.
- Bounces: The number of bounces to use for indirect lighting. The default
value (3) is a good compromise between bake times and quality. Higher
values will make light bounce around more times before it stops, which makes
indirect lighting look smoother (but also possibly brighter depending on
materials and geometry).
- Bounce Indirect Energy: The global multiplier to use when baking lights'
indirect energy. This multiplies each light's own Indirect Energy value.
Values different from 1.0 are not physically accurate, but can be used for
artistic effect.
- Directional: If enabled, stores directional information for lightmaps.
This improves normal mapped materials' appearance for baked surfaces,
especially with fully baked lights (since they also have direct light baked).
The downside is that directional lightmaps are slightly more expensive to render.
They also require more time to bake and result in larger file sizes.
- Shadowmask Mode: If set to a mode other than None, the first DirectionalLight3D
in the scene with the Dynamic global illumination mode will have its static shadows
baked to a separate texture called a shadowmask. This can be used to allow distant
static objects to cast shadows onto other static objects regardless of the distance
from the camera. See the section on shadowmasking
for further details.
- Interior: If enabled, environment lighting will not be sourced. Use this
for purely indoor scenes to avoid light leaks.
- Use Texture for Bounces: If enabled, a texture with the lighting
information will be generated to speed up the generation of indirect lighting
at the cost of some accuracy. The geometry might exhibit extra light leak
artifacts when using low resolution lightmaps or UVs that stretch the lightmap
significantly across surfaces. Leave this enabled if unsure.
- Use Denoiser: If enabled, uses a denoising algorithm to make the lightmap
significantly less noisy. This increases bake times and can occasionally
introduce artifacts, but the result is often worth it. See
Denoising for more information.
- Denoiser Strength: The strength of denoising step applied to the generated
lightmaps. Higher values are more effective at removing noise, but can reduce
shadow detail for static shadows. Only effective if denoising is enabled and
the denoising method is JNLM
(OIDN does not have a denoiser strength setting).
- Bias: The offset value to use for shadows in 3D units. You generally don't
need to change this value, except if you run into issues with light bleeding or
dark spots in your lightmap after baking. This setting does not affect real-time
shadows casted on baked surfaces (for lights with Dynamic bake mode).
- Max Texture Size: The maximum texture size for the generated texture
atlas. Higher values will result in fewer slices being generated, but may not
work on all hardware as a result of hardware limitations on texture sizes.
Leave this at its default value of 16384 if unsure.
- Environment > Mode: Controls how environment lighting is sourced when
baking lightmaps. The default value of Scene is suited for levels with
visible exterior parts. For purely indoor scenes, set this to Disabled to
avoid light leaks and speed up baking. This can also be set to Custom Sky
or Custom Color to use environment lighting that differs from the actual
scene's environment sky.
- Gen Probes > Subdiv: See Dynamic objects.
- Data > Light Data: See Lightmap data.

## Using shadowmasking for distant directional shadows

When using a DirectionalLight3D, the maximum distance at which it can draw
real-time shadows is limited by its Shadow Max Distance property. This can
be an issue in large scenes, as distant objects won't appear to have any shadows
from the DirectionalLight3D. While this can be resolved by using the Static
global illumination mode on the DirectionalLight3D, this has several downsides:

- Since both direct and indirect light are baked, there is no way for dynamic
objects to cast shadows onto static surfaces in a realistic manner. Godot skips
shadow sampling entirely in this case to avoid "double lighting" artifacts.
- Static shadows up close lack in detail, as they only rely on the lightmap texture
and not on real-time shadow cascades.

We can avoid these downsides while still benefiting from distant shadows by
using shadowmasking. While dynamic objects won't receive shadows from the
shadowmask, it still greatly improves visuals since most scenes are primarily
comprised of static objects.

Since the lightmap texture alone doesn't contain shadow information, we can bake
this shadow information to a separate texture called a shadowmask.

Shadowmasking only affects the first DirectionalLight3D in the scene (determined
by tree order) that has the Dynamic global illumination mode. It is not
possible to use shadowmasking with the Static global illumination mode, as
this mode skips shadow sampling on static objects entirely. This is because the
Static global illumination mode bakes both direct and indirect light.

Three shadowmasking modes are available:

- None (default): Don't bake a shadowmask texture. Directional shadows will
not be visible outside the range specified by the DirectionalLight3D's
Shadow Max Distance property.
- Replace: Bakes a shadowmask texture, and uses it to draw directional
shadows when outside the range specified by the DirectionalLight3D's Shadow
Max Distance property. Shadows within this range remain fully real-time.
This option generally makes the most sense for most scenes, as it can deal
well with static objects that exhibit subtle motion (e.g. foliage shadows).
- Overlay: Bakes a shadowmask texture, and uses it to draw directional
shadows regardless of the distance from the camera. Shadows within the range
of the DirectionalLight3D's Shadow Max Distance property will be overlaid
with real-time shadows. This can make the transition between real-time and
baked shadows less jarring, at the cost of a "smearing" effect present on
static object shadows depending on lightmap texel density. Also, this mode
can't deal as well with static objects that exhibit subtle motion (such as
foliage), as the baked shadows can't be animated over time. Still, for scenes
where the camera moves quickly, this may be a better choice than Replace.

Here's a visual comparison of the shadowmask modes with a scene where the
Shadow Max Distance was set very low for comparison purposes. The blue boxes
are dynamic objects, while the rest of the scene is a static object. There is
only a single DirectionalLight3D in the scene with the Dynamic global
illumination mode:

![Comparison between shadowmask modes](../../../_images/lightmap_gi_shadowmask.png)

Comparison between shadowmask modes

Note

It is possible to switch between the Replace and Overlay shadowmask
modes without having to bake lightmaps again.

## Balancing bake times with quality

Since high-quality bakes can take very long (up to dozens of minutes for large
complex scenes), it is recommended to use lower quality settings at first. Then,
once you are confident with your scene's lighting setup, raise the quality
settings and perform a "final" bake before exporting your project.

Reducing the lightmap resolution by increasing Lightmap Texel Size on the
imported 3D scenes will also speed up baking significantly. However, this will
require you to reimport all lightmapped 3D scenes before you can bake lightmaps
again.

## Denoising

Since baking lightmaps relies on raytracing, there will always be visible noise
in the "raw" baked lightmap. Noise is especially visible in areas that are
difficult to reach by bounced light, such as indoor areas with small openings
where the sunlight can enter. Noise can be reduced by increasing bake quality,
but doing so will increase bake times significantly.

![Comparison between denoising disabled and enabled](../../../_images/lightmap_gi_denoiser_comparison.png)

Comparison between denoising disabled and enabled (with the default JNLM denoiser).

To combat noise without increasing bake times too much, a denoiser can be used.
A denoiser is an algorithm that runs on the final baked lightmap, detects patterns of
noise and softens them while attempting to best preserve detail.
Godot offers two denoising algorithms:

### JNLM (Non-Local Means with Joint Filtering)

JNLM is the default denoising method and is included in Godot. It uses a simple
but efficient denoising algorithm known as non-local means. JNLM runs on the
GPU using a compute shader, and is compatible with any GPU that can run Godot
4's RenderingDevice-based renderers. No additional setup is required.

JNLM's denoising can be adjusted using the Denoiser Strength property that
is visible when Use Denoiser enabled. Higher values can be more effective at
removing noise, at the cost of suppressing shadow detail for static shadows.

![Comparison between JNLM denoiser strength values](../../../_images/lightmap_gi_denoiser_jnlm_strength.png)

Comparison between JNLM denoiser strength values. Higher values can reduce detail.

### OIDN (Open Image Denoise)

Unlike JNLM, OIDN uses a machine learning approach to denoising lightmaps. It
features a model specifically trained to remove noise from lightmaps while
preserving more shadow detail in most scenes compared to JNLM.

OIDN can run on the GPU if hardware acceleration is configured. With a modern
high-end GPU, this can provide a speedup of over 50× over CPU-based denoising:

- On AMD GPUs, HIP must be installed and configured.
- On NVIDIA GPUs, CUDA must be installed and configured. This may automatically
be done by the NVIDIA installer, but on Linux, CUDA libraries may not be
installed by default. Double-check that the CUDA packages from your Linux
distribution are installed.
- On Intel GPUs, SYCL must be installed and configured.

If hardware acceleration is not available, OIDN will fall back to multithreaded
CPU-based denoising. To confirm whether GPU-based denoising is working, use a
GPU utilization monitor while baking lightmaps and look at the GPU utilization
percentage and VRAM utilization while the denoising step is shown in the Godot
editor. The nvidia-smi command line tool can be useful for this.

OIDN is not included with Godot due to its relatively large download size. You
can download precompiled OIDN binary packages from its
website [https://www.openimagedenoise.org/downloads.html].
Extract the package to a location on your PC, then specify the path to the
oidnDenoise executable in the Editor Settings (FileSystem > Tools > OIDN >
OIDN Denoise Path). This executable is located within the bin folder of
the binary package you extracted.

After specifying the path to the OIDN denoising executable, change the denoising
method in the project settings by setting Rendering > Lightmapping >
Denoiser to OIDN. This will affect all lightmap bakes on this project
after the setting is changed.

Note

The denoising method is configured in the project settings instead of the
editor settings. This is done so that different team members working on the
same project are assured to be using the same denoising method for
consistent results.

![Comparison between JNLM and OIDN denoisers](../../../_images/lightmap_gi_denoiser_jnlm_vs_oidn.png)

Comparison between JNLM and OIDN denoisers.
Notice how OIDN better preserves detail and reduces seams across different objects.

## Dynamic objects

Unlike VoxelGI and SDFGI, dynamic objects receive indirect lighting differently
compared to static objects. This is because lightmapping is only performed on
static objects.

To display indirect lighting on dynamic objects, a 3D probe system is used, with
light probes being spread throughout the scene. When baking lightmaps, the
lightmapper will calculate the amount of indirect light received by the probe.
Direct light is not stored within light probes, even for lights that have their
bake mode set to Static (as dynamic objects continue to be lit in
real-time).

There are 2 ways to add light probes to a scene:

- Automatic: Set Gen Probes > Subdiv to a value other than Disabled,
then bake lightmaps. The default is 8, but you can choose a greater value
to improve precision at the cost of longer bake times and larger output file
size.
- Manual: In addition or as an alternative to generating probes
automatically, you can add light probes manually by adding LightmapProbe
nodes to the scene. This can be used to improve lighting detail in areas frequently
travelled by dynamic objects. After placing LightmapProbe nodes in the scene,
you must bake lightmaps again for them to be effective.

Note

After baking lightmaps, you will notice white spheres in the 3D scene that
represent how baked lighting will affect dynamic objects. These spheres do
not appear in the running project.

If you want to hide these spheres in the editor, toggle View > Gizmos >
LightmapGI at the top of the 3D editor (a "closed eye" icon indicates the
gizmo is hidden).

## Lightmap data

The Data > Light Data property in the LightmapGI node contains the lightmap
data after baking. Textures are saved to disk, but this also contains the
capture data for dynamic objects, which can be heavy. If you are using a scene
in .tscn format, you should save this resource to an external binary
.lmbake file to avoid bloating the .tscn scene with binary data encoded
in Base64.

Tip

The generated EXR file can be viewed and even edited using an image editor
to perform post-processing if needed. However, keep in mind that changes to
the EXR file will be lost when baking lightmaps again.

## Reducing LightmapGI artifacts

If you notice LightmapGI nodes popping in and out of existence as the camera
moves, this is most likely because the engine is rendering too many LightmapGI
instances at once. Godot is limited to rendering 8 LightmapGI nodes at once,
which means up to 8 instances can be in the camera view before some of them will
start flickering.
# Reflection probes

As stated in the Standard Material 3D and ORM Material 3D, objects can show reflected and/or
diffuse light. Reflection probes are used as a source of reflected and ambient
light for objects inside their area of influence. They can be used to provide
more accurate reflections than VoxelGI and
SDFGI while being fairly cheap on system resources.

Since reflection probes can also store ambient light, they can be used as a
low-end alternative to VoxelGI and SDFGI when baked lightmaps aren't viable (e.g. in procedurally generated levels).

Reflection probes can also be used at the same time as screen-space reflections
to provide reflections for off-screen objects. In this case, Godot will blend
together the screen-space reflections and reflections from reflection probes.

See also

Not sure if ReflectionProbe is suited to your needs?
See Which global illumination technique should I use?
for a comparison of GI techniques available in Godot 4.

## Visual comparison

![Reflection probe disabled. Environment sky is used as a fallback.](../../../_images/gi_none.png)

Reflection probe disabled. Environment sky is used as a fallback.

![Reflection probe enabled.](../../../_images/gi_none_reflection_probe.png)

Reflection probe enabled.

![Reflection probe enabled.](../../../_images/gi_lightmap_gi_indirect_only_reflection_probe.png)

Reflection probe enabled with LightmapGI used at the same time. The lightmap appears in the reflection.

By combining reflection probes with screen-space reflections, you can get the
best of both worlds: high-quality reflections for general room structure (that
remain present when off-screen), while also having real-time reflections for
small details.

![Reflections in a room using ReflectionProbe only.](../../../_images/reflection_probes_reflection_probe.png)

Reflections in a room using ReflectionProbe only. Notice how small details
don't have any reflections.

![Reflections in a room using screen-space reflections only.](../../../_images/reflection_probes_ssr.png)

Reflections in a room using screen-space reflections only. Notice how the
reflection on the sides of the room's walls is partly missing due to being
off-screen.

![Reflections in a room using ReflectionProbe and screen-space reflections together.](../../../_images/reflection_probes_reflection_probe_ssr.png)

Reflections in a room using ReflectionProbe and screen-space reflections together.
The screen-space reflections are blended with the reflection probe,
acting as a fallback in situations where the reflection probe fails to display
any reflection.

## Setting up a ReflectionProbe

- Add a ReflectionProbe node.
- Configure the ReflectionProbe's extents in the inspector to fit your scene. To
get reasonably accurate reflections, you should generally have one
ReflectionProbe node per room (sometimes more for large rooms).

Tip

Remember that ReflectionProbe extents don't have to be square, and you can
even rotate the ReflectionProbe node to fit rooms that aren't aligned with
the X/Z grid. Use this to your advantage to better cover rooms without
having to place too many ReflectionProbe nodes.

## ReflectionProbe properties

- Update Mode: Controls when the reflection probe updates.
Once only renders the scene once every time the ReflectionProbe is moved.
This makes it much faster to render compared to the Always update mode,
which forces the probe to re-render everything around it every frame.
Leave this property on Once (default) unless you need the reflection probe
to update every frame.
- Intensity: The brightness of the reflections and ambient lighting. This
usually doesn't need to be changed from its default value of 1.0, but you
can decrease it 1.0 if you find that reflections look too strong.
- Max Distance: Controls the maximum distance used by the ReflectionProbe's
internal camera. The distance is always at least equal to the Extents, but
this can be increased to make objects located outside the extents visible in
reflections. This property does not affect the maximum distance at which the
ReflectionProbe itself is visible.
- Extents: The area that will be affected by the ReflectionProbe's lighting
and reflections.
- Origin Offset: The origin to use for the internal camera used for
reflection probe rendering. This must always be constrained within the
Extents. If needed, adjust this to prevent the reflection from being
obstructed by a solid object located exactly at the center of the
ReflectionProbe.
- Box Projection: Controls whether parallax correction should be used when
rendering the reflection probe. This adjusts the reflection's appearance
depending on the camera's position (relative to the reflection probe). This
has a small performance cost, but the quality increase is often worth it in
box-shaped rooms. Note that this effect doesn't work quite as well in rooms
with less regular shapes (such as ellipse-shaped rooms).
- Interior: If enabled, ambient lighting will not be sourced from the
environment sky, and the background sky won't be rendered onto the reflection
probe.
- Enable Shadows: Controls whether real-time light shadows should be
rendered within the reflection probe. Enable this to improve reflection
quality at the cost of performance. This should be left disabled for
reflection probes with the Always mode, as it's very expensive to render
reflections with shadows every frame. Fully baked light
shadows are not affected by this setting and will be rendered in the
reflection probe regardless.
- Cull Mask: Controls which objects are visible in the reflection. This can
be used to improve performance by excluding small objects from the reflection.
This can also be used to prevent an object from having self-reflection
artifacts in situations where Origin Offset can't be used.
- Mesh LOD Threshold: The automatic level of detail threshold to use for
rendering meshes within the reflection. This only affects meshes that have
automatic LODs generated for them. Higher values can improve performance by
using less detailed geometry, especially for objects that are far away from
the reflection's origin. The visual difference of using less detailed objects
is usually not very noticeable during gameplay, especially in rough
reflections.

The Ambient category features several properties to adjust ambient lighting
rendered by the ReflectionProbe:

- Mode: If set to Disabled, no ambient light is added by the probe. If
set to Environment, the ambient light color is automatically sampled from
the environment sky (if Interior is disabled) and the reflection's average
color. If set to Constant Color, the color specified in the Color
property is used instead. The Constant Color mode can be used as an
approximation of area lighting.
- Color: The color to use when the ambient light mode is set to Constant Mode.
- Color Energy: The multiplier to use for the ambient light custom
Color. This only has an effect when the ambient light mode is Custom
Color.

## ReflectionProbe blending

To make transitions between reflection sources smoother, Godot supports automatic
probe blending:

- Up to 4 ReflectionProbes can be blended together at a given location.
A ReflectionProbe will also fade out smoothly back to environment lighting
when it isn't touching any other ReflectionProbe node.
- SDFGI and VoxelGI will blend in smoothly with ReflectionProbes if used.
This allows placing ReflectionProbes strategically to get more accurate (or fully real-time)
reflections where needed, while still having rough reflections available in the
VoxelGI or SDFGI's area of influence.

To make several ReflectionProbes blend with each other, you need to have part of
each ReflectionProbe overlap each other's area. The extents should only overlap
as little possible with other reflection probes to improve rendering performance
(typically a few units in 3D space).

## Limitations

When using the Forward+ renderer, Godot uses a clustering approach for
reflection probe rendering. As many reflection probes as desired can be added (as long as
performance allows). However, there's still a default limit of 512 clustered
elements that can be present in the current camera view. A clustered element is
an omni light, a spot light, a decal or a
reflection probe. This limit can be increased by adjusting
Max Clustered Elements
in Project Settings > Rendering > Limits > Cluster Builder.

When using the Mobile renderer, only 8 reflection probes can be applied on each
individual Mesh resource. If there are more reflection probes affecting a single mesh,
not all of them will be rendered on the mesh.

Similarly, when using the Compatibility renderer, up to 2 reflection probes can
be applied per mesh. If more than 2 reflection probes affect a single mesh,
additional probes will not be rendered.
# Faking global illumination

## Why fake global illumination?

Godot provides several global illumination (GI) techniques, all with their advantages
and drawbacks. Nonetheless, it remains possible to avoid using any GI technique
and use a handmade approach instead. There are a few reasons for using a
"handmade" approach to global illumination instead of VoxelGI, SDFGI or
baked lightmaps:

- You need to have good rendering performance, but can't afford going through
a potentially cumbersome lightmap baking process.
- You need an approach to GI that is fully real-time and works in procedurally
generated levels.
- You need an approach to GI that is fully real-time and does not suffer from
significant light leaks.

The approaches described below only cover indirect diffuse lighting, not
specular lighting. For specular lighting, consider using ReflectionProbes which
are usually cheap enough to be used in conjunction with this fake GI approach.

See also

Not sure if faking global illumination with lights is suited to your needs?
See Which global illumination technique should I use? for a
comparison of GI techniques available in Godot 4.

## Faking DirectionalLight3D global illumination

While the sky provides its own directional lighting, the scene's main DirectionalLight3D
node typically emits a large amount of light. When using a GI technique, this light
would be reflected on solid surfaces and would bounce back on most outdoors shaded surfaces.

We can fake this by adding a second DirectionalLight3D node with the following changes:

- Rotate the light by 180 degrees. This allows it to represent lighting bounced
by the main DirectionalLight3D node.
- Set Shadows to Off. This reduces the secondary light's performance burden
while also allowing shaded areas to receive some lighting (which is what we want here).
- Set Energy to 10-40% of the original value. There is no "perfect" value,
so experiment with various energy values depending on the light and your typical
material colors.
- Set Specular to 0.0. Indirect lighting shouldn't emit visible specular
lobes, so we need to disable specular lighting entirely for the secondary light.

Note

This approach works best in scenes that are mostly outdoors. When going indoors,
the secondary DirectionalLight3D's light will still be visible as this light
has shadows disabled.

This can be worked around by smoothly decreasing the secondary DirectionalLight3D's
energy when entering an indoor area (and doing the opposite when leaving the indoor area).
For instance, this can be achieved using an Area3D node and AnimationPlayer.

## Faking positional light global illumination

It's possible to follow the same approach as DirectionalLight3D for positional
lights (OmniLight3D and SpotLight3D). However, this will require more manual
work as this operation needs to be repeated for every positional light node in
the scene to look good.

In an ideal scenario, additional OmniLight3Ds should be added at every location
where a significant amount of light hits a bright enough surface. However, due
to time constraints, this isn't always easily feasible (especially when
performing procedural level generation).

If you're in a hurry, you can place a secondary OmniLight3D node at the same position
as the main OmniLight3D node.
You can add this node as a child of the main OmniLight3D node to make it easy to
move and hide both nodes at the same time.

In the secondary OmniLight3D node, perform the following changes:

- Increase the light's Range by 25-50%. This allows the secondary light to lighten
what was previously not lit by the original light.
- Set Shadows to Off. This reduces the secondary light's performance burden
while also allowing shaded areas to receive some lighting (which is what we want here).
- Set Energy to 10-40% of the original value. There is no "perfect" value,
so experiment with various energy values depending on the light and its surroundings.
- Set Specular to 0. Indirect lighting shouldn't emit visible specular lobes,
so we need to disable specular lighting entirely for the secondary light.

For SpotLight3D, the same trick can be used. In this case, the secondary OmniLight3D
should be placed in a way that reflects where most light will be bounced.
This is usually close to the SpotLight3D's primary impact location.

In the example below, a SpotLight3D node is used to light up the room's floor.
However, since there is no indirect lighting, the rest of the room remains
entirely dark. In real life, the room's walls and ceiling would be lit up by
light bouncing around. Using an OmniLight3D node positioned between the
SpotLight3D's origin and the floor allows simulating this effect:

![../../../_images/faking_global_illumination_comparison.png](../../../_images/faking_global_illumination_comparison.png)
# Environment and post-processing

Godot 4 provides a redesigned Environment resource, as well as a new
post-processing system with many available effects right out of the box.

Note

As of Godot 4, Environment performance/quality settings are defined in the
project settings instead of in the Environment resource. This makes global
adjustments easier, as you no longer have to tweak Environment resources
individually to suit various hardware configurations.

Note that most Environment performance/quality settings are only visible
after enabling the Advanced toggle in the Project Settings.

## Environment

The Environment resource stores all the information required for
controlling the 2D and 3D rendering environment. This includes the sky, ambient
lighting, tone mapping, effects, and adjustments. By itself, it does nothing,
but you can enable it by using it in one of the following locations, in order
of priority:

### Camera3D node (high priority)

An Environment can be set to a Camera3D node. It will have priority over any
other setting.

![../../_images/environment_camera.png](../../_images/environment_camera.png)

This is mostly useful when you want to override an existing environment,
but in general it's a better idea to use the option below.

### WorldEnvironment node (medium priority, recommended)

The WorldEnvironment node can be added to any scene, but only one can exist per
active scene tree. Adding more than one will result in a warning.

![../../_images/environment_world.png](../../_images/environment_world.png)

Any Environment added has higher priority than the default Environment
(explained below). This means it can be overridden on a per-scene basis,
which makes it quite useful.

### Preview environment and sun (low priority)

Note

Since Godot 4, the preview environment and sun system replace the
default_env.tres file that was used in Godot 3 projects.

If no WorldEnvironment node or DirectionalLight3D node is present in the current
scene, the editor will display a preview environment and sun instead. This can
be disabled using the buttons at the top of the 3D editor:

![../../_images/environment_preview_sun_sky_toggle.png](../../_images/environment_preview_sun_sky_toggle.png)

Clicking on the 3 vertical dots on the right will display a dialog which allows
you to customize the appearance of the preview environment:

![../../_images/environment_preview_sun_sky_dialog.png](../../_images/environment_preview_sun_sky_dialog.png)

The preview sun and sky is only visible in the editor, not in the running
project. Using the buttons at the bottom of the dialog, you can add the
preview sun and sky into the scene as nodes.

Tip

If you hold Shift while clicking Add Sun to Scene or Add
Environment to Scene in the preview environment editor, this will add both
a preview sun and environment to the current scene (as if you clicked both
buttons separately). Use this to speed up project setup and prototyping.

## Camera attributes

Note

In Godot 4, exposure and depth of field information was split from the
Environment resource into a separate CameraAttributes resource. This allows
adjusting those properties independently of other Environment settings more
easily.

The CameraAttributes resource stores exposure and depth of field
information. It also allows enabling automatic exposure adjustments depending on
scene brightness.

There are two kinds of CameraAttribute resources available:

- CameraAttributesPractical: Features are exposed using arbitrary units,
which are easier to reason about for most game use cases.
- CameraAttributesPhysical: Features are exposed using real world units,
similar to a digital camera. For example, field of view is set using a focal
length in millimeters instead of a value in degrees. Recommended when physical
accuracy is important, such as for photorealistic rendering.

Both CameraAttribute resource types allow you to use the same features, but they
are configured differently. If you don't know which one to choose, use
CameraAttributesPractical.

Note

Using a CameraAttributesPhysical on a Camera3D node will lock
out FOV and aspect adjustments in that Camera3D, as field of view is
adjusted in the CameraAttributesPhysical resource instead. If used in a
WorldEnvironment, the CameraAttributesPhysical will not override any
Camera3D in the scene.

A CameraAttributes resource can be added to a Camera3D or a WorldEnvironment
node. When the current camera has a CameraAttributes set, it will override the
one set in WorldEnvironment (if any).

In most situations, setting the CameraAttributes resource on the Camera3D node
instead of the WorldEnvironment is recommended. Unlike WorldEnvironment,
assigning the CameraAttributes resource to the Camera3D node prevents depth of
field from displaying in the 3D editor viewport, unless the camera is being
previewed.

## Environment options

The following is a detailed description of all environment options and how
they are intended to be used.

### Background

The Background section contains settings on how to fill the background (parts of
the screen where objects were not drawn). The background not only serves the
purpose of displaying an image or color. By default, it also affects how objects
are affected by ambient and reflected light. This is called image-based lighting
(IBL).

As a result, the background sky may greatly impact your scene's overall
appearance, even if the sky is never directly visible on screen. This should be
taken into account when tweaking lighting in your scene.

![../../_images/environment_background1.png](../../_images/environment_background1.png)

There are several background modes available:

- Clear Color uses the default clear color defined in the project settings.
The background will be a constant color.
- Custom Color is like Clear Color, but with a custom color value.
- Sky lets you define a background sky material (see below). By default,
objects in the scene will reflect this sky material and absorb ambient light
from it.
- Canvas displays the 2D scene as a background to the 3D scene. This can be used
to make environment effects visible on 2D rendering, such as
glow in 2D.
- Keep does not draw any sky, keeping what was present on previous frames
instead. This improves performance in purely indoor scenes, but creates a
"hall of mirrors" visual glitch if the sky is visible at any time.
- Camera Feed displays a CameraFeed from a physical camera as the
background, useful for AR games on mobile devices.

### Sky materials

When using the Sky background mode (or the ambient/reflected light mode is
set to Sky), a Sky subresource becomes available to edit in the Environment
resource. Editing this subresource allows you to create a SkyMaterial resource
within the Sky.

There are 3 built-in sky materials to choose from:

- PanoramaSkyMaterial: Use a 360 degree panorama sky image (2:1 aspect ratio
recommended). To benefit from high dynamic range, the panorama image must be
in an HDR-compatible format such as .hdr or .exr rather than a
standard dynamic range format like .png or .jpg.
- ProceduralSkyMaterial: Use a procedurally generated sky with adjustable
ground, sun, sky and horizon colors. This is the type of sky used in the
editor preview. The sun's position is automatically derived from the first 4
DirectionalLight3D nodes present in the scene. There can be up to 4 suns at a
given time.
- PhysicalSkyMaterial: Use a physically-based procedural sky with adjustable
scattering parameters. The sun's position is automatically derived from the
first DirectionalLight3D node present in the scene. PhysicalSkyMaterial is
slightly more expensive to render compared to ProceduralSkyMaterial. There can
be up to 1 sun at a given time.

Panorama sky images are sometimes called HDRIs (High Dynamic Range Images).
You can find freely licensed HDRIs on Poly Haven [https://polyhaven.com/hdris].

Note

HDR PanoramaSkyMaterial textures with very bright spots (such as real life
photos with the sun visible) may result in visible sparkles on ambient and
specular reflections. This is caused by the texture's peak exposure being
too high.

To resolve this, select the panorama texture in the FileSystem dock, go to
the Import dock, enable HDR Clamp Exposure then click Reimport.

If you need a custom sky material (e.g. for procedural clouds), you can
create a custom sky shader.

### Ambient light

Ambient light (as defined here) is a type of light that affects every piece of
geometry with the same intensity. It is global and independent of lights that
might be added to the scene. Ambient light is one of the two components of
image-based lighting. Unlike reflected light, ambient light does not vary
depending on the camera's position and viewing angle.

There are several types of ambient light to choose from:

- Background: Source ambient light from the background, such as the sky,
custom color or clear color (default). Ambient light intensity will vary
depending on the sky image's contents, which can result in more visually
appealing ambient lighting. A sky must be set as background for this mode to
be visible.
- Disabled: Do not use any ambient light. Useful for purely indoor scenes.
- Color: Use a constant color for ambient light, ignoring the background
sky. Ambient light intensity will be the same on all sides, which may result
in the scene's lighting looking more flat. Useful for indoor scenes where
pitch black shadows may be too dark, or to maximize performance on low-end
devices.
- Sky: Source ambient light from a specified sky, even if the background is
set to a mode other than Sky. If the background mode is already Sky,
this mode behaves identically to Background.

When the ambient light mode is set to Sky or Background (and background is set
to Sky), it's possible to blend between the ambient color and sky using the
Sky Contribution property. This value is set to 1.0 by default, which
means that only the ambient sky is used. The ambient color is ignored unless
Sky Contribution is decreased below 1.0.

Here is a comparison of how different ambient light affects a scene:

![../../_images/environment_ambient2.png](../../_images/environment_ambient2.png)

Finally, there is an Energy setting which is a multiplier. It's useful when
working with HDR.

In general, you should only rely on ambient light alone for simple scenes or
large exteriors. You may also do so to boost performance. Ambient light is fast
to render, but it doesn't provide the best lighting quality. It's better to
generate ambient light from ReflectionProbe,
VoxelGI or SDFGI, as these
will simulate how indirect light propagates more accurately. Below is a comparison,
in terms of quality, between using a flat ambient color and a VoxelGI:

![../../_images/environment_ambient_comparison.png](../../_images/environment_ambient_comparison.png)

Using one of the methods described above will replace constant ambient
lighting with ambient lighting from the probes.

### Reflected light

Reflected light (also called specular light) is the other of the two components
of image-based lighting.

Reflected light can be set to one of 3 modes:

- Background: Reflect from the background, such as the sky, custom color or
clear color (default).
- Disabled: Do not reflect any light from the environment. Useful for purely
indoor scenes, or to maximize performance on low-end devices.
- Sky: Reflect from the background sky, even if the background is set to a
mode other than Sky. If the background mode is already Sky, this mode
behaves identically to Background.

### Tonemap

Tonemap selects the tonemapping algorithm that will be applied to the scene, from a
list of standard algorithms used in the film and game industries. Tonemapping modes
other than Linear are used to make light and dark areas more homogeneous,
while also avoiding clipping of bright highlights. Each algorithm has a different
performance characteristic that should be considered when choosing your tonemapper.

The tone mapping options are:

- Mode: The tonemapping mode to use.

Linear: Does not modify color data, resulting in a linear tonemapping
curve which unnaturally clips bright values, causing bright lighting to
look blown out. The simplest and fastest tonemapper.
Reinhard: A simple tonemapping curve that rolls off bright values to
prevent clipping. This results in an image that can appear dull and low
contrast. Slower than Linear. When White is left at the default
value of 1.0, Reinhard produces an identical image to Linear.
Filmic: Uses a film-like tonemapping curve to prevent clipping of
bright values and provide better contrast than Reinhard. Slightly slower
than Reinhard.
ACES: Uses a high-contrast film-like tonemapping curve and desaturates
bright values for a more realistic appearance. Slightly slower than Filmic.
AgX: Uses a film-like tonemapping curve and desaturates bright values
for a more realistic appearance. Better than other tonemappers at
maintaining the hue of colors as they become brighter. The slowest
tonemapping option.
  - Linear: Does not modify color data, resulting in a linear tonemapping
curve which unnaturally clips bright values, causing bright lighting to
look blown out. The simplest and fastest tonemapper.
  - Reinhard: A simple tonemapping curve that rolls off bright values to
prevent clipping. This results in an image that can appear dull and low
contrast. Slower than Linear. When White is left at the default
value of 1.0, Reinhard produces an identical image to Linear.
  - Filmic: Uses a film-like tonemapping curve to prevent clipping of
bright values and provide better contrast than Reinhard. Slightly slower
than Reinhard.
  - ACES: Uses a high-contrast film-like tonemapping curve and desaturates
bright values for a more realistic appearance. Slightly slower than Filmic.
  - AgX: Uses a film-like tonemapping curve and desaturates bright values
for a more realistic appearance. Better than other tonemappers at
maintaining the hue of colors as they become brighter. The slowest
tonemapping option.

- Exposure: Adjusts the brightness of values before they are provided to
the tonemapper. Higher Exposure values result in a brighter image.
Values provided to the tonemapper will also be multiplied by 2.0
and 1.8 for Filmic and ACES respectively to produce a similar
apparent brightness as Linear.
- White: The white reference value for tonemapping, which indicates where
bright white is located in the scale of values provided to the tonemapper.
For photorealistic lighting, recommended values are between 6.0 and
8.0. Higher values result in less blown out highlights, but may make the
scene appear lower contrast. White is not available when using
Linear. If you're using AgX, the mobile renderer, and HDR 2D is disabled,
then the value set here will be ignored, and a value of 2.0 will be used
instead.
- AGX Contrast: Only available when using AgX. Increasing this makes dark values
darker, and bright values brighter. It creates better results than the contrast
option in the adjustment section at no additional performance cost.

## Mid- and post-processing effects

The Environment resource supports many popular mid- and post-processing effects.

Note

Screen-space effects such as SSR,
SSAO,
SSIL and glow do not operate on
geometry that is located outside the camera view or is occluded by other
opaque geometry. Consider this when tweaking their settings to avoid
distracting changes during gameplay.

### Screen-Space Reflections (SSR)

This feature is only available when using the Forward+ renderer, not
Mobile or Compatibility.

While Godot supports several sources of reflection data such as
Reflection probes, they may not provide enough detail for all
situations. Scenarios where screen-space reflections make the most sense are
when objects are in contact with each other (object over floor, over a table,
floating on water, etc).

![../../_images/environment_ssr.png](../../_images/environment_ssr.png)

On top of providing more detail, screen-space reflections also work in real-time
(while other types of reflections are usually precomputed). This can be used to
make characters, cars, etc. reflect on surrounding surfaces when moving around.

Screen-space reflections can be used at the same time as other reflection
sources to benefit from detailed reflections when possible, while having a
fallback when screen-space reflections cannot be used (for example, to reflect
off-screen objects).

A few user-controlled parameters are available to better tweak the technique:

- Max Steps: Determines the maximum length of the reflection. The bigger this
number, the more costly it is to compute.
- Fade In: Allows adjusting the fade-in curve, which is useful to make the
contact area softer.
- Fade Out: Allows adjusting the fade-out curve, so the step limit fades out
softly.
- Depth Tolerance: Can be used to allow screen-space rays to pass behind
objects. The rays will treat each object as if it has this depth in
determining if it can pass behind the object. Higher values will make
screen-space reflections exhibit fewer "breakups", at the cost of some objects
creating physically incorrect reflections.

Additionally, you can adjust the quality of SSR in the project settings
by toggling Rendering > Environment > Screen Space Reflection > Half Size.
By default, screen-space reflections are rendered at half resolution for
performance reasons. Disabling this setting will make the effect render at
full resolution, which improves quality at the cost of increased GPU utilization.

Note

Keep in mind that screen-space reflections only work for reflecting opaque
geometry. Transparent materials won't be reflected, as they don't write to the depth buffer.
This also applies to shaders that use hint_screen_texture or hint_depth_texture
uniforms.

### Screen-Space Ambient Occlusion (SSAO)

This feature is only available when using the Forward+ and Compatibility renderers,
not Mobile.

As mentioned in the Ambient section, areas where light from light nodes
does not reach (either because it's outside the radius or shadowed) are lit
with ambient light. Godot can simulate this using VoxelGI, ReflectionProbe,
the Sky, or a constant ambient color. The problem, however, is that all the
methods proposed previously act more on a larger scale (large regions) than at the
smaller geometry level.

Constant ambient color and Sky are the same everywhere, while GI and
Reflection probes have more local detail, but not enough to simulate situations
where light is not able to fill inside hollow or concave features.

This can be simulated with Screen Space Ambient Occlusion. As you can see in the
image below, its purpose is to make sure concave areas are darker, simulating
a narrower path for the light to enter:

![../../_images/environment_ssao.png](../../_images/environment_ssao.png)

It is a common mistake to enable this effect, turn on a light, and not be able to
appreciate it. This is because SSAO
only acts on ambient light. It does not affect direct light.

This is why, in the image above, the effect is less noticeable under the direct
light (on the left). If you want to force
SSAO to work with direct light too,
use the Light Affect parameter. Even though this is not physically correct,
some artists like how it looks.

SSAO looks best when combined with a
real source of indirect light, like VoxelGI:

![../../_images/environment_ssao2.png](../../_images/environment_ssao2.png)

Tweaking SSAO is possible with several
parameters:

![../../_images/environment_ssao_parameters.png](../../_images/environment_ssao_parameters.png)

- Radius: The distance at which objects can occlude each other when
calculating screen-space ambient occlusion. Higher values will result in
occlusion over a greater distance at the cost of performance and quality.
- Intensity: The primary screen-space ambient occlusion intensity. Acts as a
multiplier for the screen-space ambient occlusion effect. A higher value
results in darker occlusion.
Since SSAO is a screen-space effect,
it's recommended to remain conservative with this value.
SSAO that is too strong can be
distracting during gameplay.
- Power: The distribution of occlusion. A higher value results in darker
occlusion, similar to Intensity, but with a sharper falloff.
- Detail: Sets the strength of the additional level of detail for the
screen-space ambient occlusion effect. A high value makes the detail pass more
prominent, but it may contribute to aliasing in your final image.
- Horizon: The threshold for considering whether a given point on a surface
is occluded or not represented as an angle from the horizon mapped into the
0.0-1.0 range. A value of 1.0 results in no occlusion.
- Sharpness: The amount that the screen-space ambient occlusion effect is
allowed to blur over the edges of objects. Setting too high will result in
aliasing around the edges of objects. Setting too low will make object edges
appear blurry.
- Light Affect: The screen-space ambient occlusion intensity in direct
light. In real life, ambient occlusion only applies to indirect light, which
means its effects can't be seen in direct light. Values higher than 0 will
make the SSAO effect visible in
direct light. Values above 0.0 are not physically accurate, but some
artists prefer this effect.
- AO Channel Affect The screen-space ambient occlusion intensity on
materials that have an AO texture defined. Values higher than 0.0 will
make the SSAO effect visible in areas darkened by AO textures.

Additionally, you can adjust the quality of SSAO in the project settings'
Rendering > Environment > SSAO section:

- Quality: Sets the quality of the screen-space ambient occlusion effect.
Higher values take more samples and so will result in better quality at the
cost of performance. Setting this to Ultra will use the Adaptive Target setting
(see below).
- Half Size: If true, screen-space ambient occlusion will be rendered at
half size and then upscaled before being added to the scene. This is
significantly faster but may miss small details. If false, screen-space
ambient occlusion will be rendered at full size.
- Adaptive Target: Quality target to use when Quality is set to
Ultra. A value of 0.0 provides a quality and speed similar to Medium
while a value of 1.0 provides much higher quality than any of the other
settings at the cost of performance.
- Blur Passes: Number of blur passes to use when computing screen-space
ambient occlusion. A higher number will result in a smoother look, but will be
slower to compute and will have less high-frequency detail.
- Fadeout From: Distance at which the screen-space ambient occlusion effect
starts to fade out. Use this hide ambient occlusion from far away.
- Fadeout To: Distance at which the screen-space ambient occlusion is fully
faded out. Use this hide ambient occlusion from far away.

Note

Since Godot 4.6, a simplified version of SSAO is available in the Compatibility
renderer. This implementation has a different look, but should perform
significantly better on low-end devices compared to SSAO in Forward+.

When using the Compatibility renderer, only the Radius and Intensity
parameters can be adjusted.

### Screen-Space Indirect Lighting (SSIL)

This feature is only available when using the Forward+ renderer, not
Mobile or Compatibility.

SSIL provides indirect lighting for
small details or dynamic geometry that other global illumination techniques
cannot cover. This applies to bounced diffuse lighting, but also emissive
materials. When SSIL is enabled on its
own, the effect may not be that noticeable, which is intended.

Instead, SSIL is meant to be used as a
complement to other global illumination techniques such as VoxelGI, SDFGI and
LightmapGI. SSIL also provides
a subtle ambient occlusion effect, similar to SSAO, but with less detail.

This feature only provides indirect lighting. It is not a full global illumination
solution. This makes it different from screen-space global illumination (SSGI)
offered by other 3D engines. SSIL
can be combined with SSR and/or
SSAO for greater visual quality
(at the cost of performance).

Tweaking SSIL is possible with several parameters:

- Radius: The distance that bounced lighting can travel when using the
screen space indirect lighting effect. A larger value will result in light
bouncing further in a scene, but may result in under-sampling artifacts which
look like long spikes surrounding light sources.
- Intensity: The brightness multiplier for the screen-space indirect
lighting effect. A higher value will result in brighter light.
- Sharpness: The amount that the screen-space indirect lighting effect is
allowed to blur over the edges of objects. Setting too high will result in
aliasing around the edges of objects. Setting too low will make object edges
appear blurry.
- Normal Rejection: Amount of normal rejection used when calculating
screen-space indirect lighting. Normal rejection uses the normal of a given
sample point to reject samples that are facing away from the current pixel.
Normal rejection is necessary to avoid light leaking when only one side of an
object is illuminated. However, normal rejection can be disabled if light
leaking is desirable, such as when the scene mostly contains emissive objects
that emit light from faces that cannot be seen from the camera.

Additionally, you can adjust the quality of SSIL in the project settings'
Rendering > Environment > SSIL section:

- Quality: Sets the quality of the screen-space ambient occlusion effect.
Higher values take more samples and so will result in better quality, at the
cost of performance. Setting to Ultra will use the Adaptive Target setting
(see below).
- Half Size: If true, screen-space ambient occlusion will be rendered at
half size and then upscaled before being added to the scene. This is
significantly faster but may miss small details. If false, screen-space
ambient occlusion will be rendered at full size.
- Adaptive Target: Quality target to use when Quality is set to
Ultra. A value of 0.0 provides a quality and speed similar to Medium
while a value of 1.0 provides much higher quality than any of the other
settings at the cost of performance. When using the adaptive target, the
performance cost scales with the complexity of the scene.
- Blur Passes: Number of blur passes to use when computing screen-space
indirect lighting. A higher number will result in a smoother look, but will be
slower to compute and will have less high-frequency detail.
- Fadeout From: Distance at which the screen-space indirect lighting effect
starts to fade out. Use this to hide screen-space indirect lighting from far
away.
- Fadeout To: Distance at which the screen-space indirect lighting is fully
faded out. Use this to hide screen-space indirect lighting from far away.

![../../_images/environment_ssil.png](../../_images/environment_ssil.png)

### Signed Distance Field Global Illumination (SDFGI)

This feature is only available when using the Forward+ renderer, not
Mobile or Compatibility.

Signed distance field global illumination (SDFGI) is a form of real-time global
illumination. It is not a screen-space effect, which means it can provide global
illumination for off-screen elements (unlike SSIL).

See also

See Signed distance field global illumination (SDFGI) for instructions on setting up this global
illumination technique.

![../../_images/environment_sdfgi.png](../../_images/environment_sdfgi.png)

### Glow

Note

When using the Compatibility rendering method, glow uses a different
implementation with some properties being unavailable and hidden from the
inspector: Levels, Normalized, Strength, Blend Mode,
Mix, Map, and Map Strength.

This implementation is optimized to run on low-end devices and is less
flexible as a result.

In photography and film, when light amount exceeds the maximum luminance
(brightness) supported by the media, it generally bleeds outwards to darker
regions of the image. This is simulated in Godot with the Glow effect.

![../../_images/environment_glow1.png](../../_images/environment_glow1.png)

By default, even if the effect is enabled, it will be weak or invisible. One of
two conditions need to happen for it to actually show:

- The light in a pixel surpasses the HDR Threshold (where 0 is all light
surpasses it, and 1.0 is light over the tonemapper White value).
Normally, this value is expected to be at 1.0, but it can be lowered to
allow more light to bleed. There is also an extra parameter, HDR Scale,
that allows scaling (making brighter or darker) the light surpassing the
threshold.
  1. The light in a pixel surpasses the HDR Threshold (where 0 is all light
surpasses it, and 1.0 is light over the tonemapper White value).
Normally, this value is expected to be at 1.0, but it can be lowered to
allow more light to bleed. There is also an extra parameter, HDR Scale,
that allows scaling (making brighter or darker) the light surpassing the
threshold.

![../../_images/environment_glow_threshold.png](../../_images/environment_glow_threshold.png)

- The Bloom property has a value greater than 0.0. As it increases,
it sends the whole screen to the glow processor at higher amounts.
  1. The Bloom property has a value greater than 0.0. As it increases,
it sends the whole screen to the glow processor at higher amounts.

![../../_images/environment_glow_bloom.png](../../_images/environment_glow_bloom.png)

Both will cause the light to start bleeding out of the brighter areas.

Once glow is visible, it can be controlled with a few extra parameters:

- Intensity is an overall scale for the effect, it can be made stronger or
weaker (0.0 removes it).
- Strength is how strong the gaussian filter kernel is processed. Greater
values make the filter saturate and expand outwards. In general, changing this
is not needed, as the size can be adjusted more efficiently with the Levels.

The Blend Mode of the effect can also be changed:

- Additive is the strongest one, as it only adds the glow effect over the
image with no blending involved. In general, it's too strong to be used, but
can look good with low-intensity Bloom (produces a dream-like effect).
- Screen ensures glow never brightens more than itself and it works great as
an all around.
- Softlight is the default and weakest one, producing only a subtle color
disturbance around the objects. This mode works best on dark scenes.
- Replace can be used to
blur the whole screen
or debug the effect. It only shows the glow effect without the image below.
- Mix mixes the glow effect with the main image. This can be used for
greater artistic control. The mix factor is controlled by the Mix property
which appears above the blend mode (only when the blend mode is set to Mix).
High mix factor values will appear to darken the image unless Bloom is
increased.

To change the glow effect size and shape, Godot provides Levels. Smaller
levels are strong glows that appear around objects, while large levels are hazy
glows covering the whole screen:

![../../_images/environment_glow_layers.png](../../_images/environment_glow_layers.png)

The real strength of this system, though, is to combine levels to create more
interesting glow patterns:

![../../_images/environment_glow_layers2.png](../../_images/environment_glow_layers2.png)

Finally, the glow effect can be controlled using a glow map, which is a
texture that determines how bright glow should be on each part of the screen.
This texture can optionally be colored to tint the glow effect to the glow map's
color. The texture is stretched to fit the viewport, so using an aspect ratio
that matches your viewport's most common aspect ratio (such as 16:9) is recommended
to avoid visible distortion.

There are 2 main use cases for a glow map texture:

- Create a "lens dirt" effect using a dirt pattern texture.
- Make glow less strong on specific parts of the screen by using a gradient texture.

![../../_images/environment_glow_map.png](../../_images/environment_glow_map.png)

By default, glow uses a bicubic scaling filter on desktop platforms and a
bilinear scaling filter on mobile platforms. The bicubic scaling filter results
in higher quality with a less blocky appearance, but it has a performance cost
on the GPU which can be significant on integrated graphics.
The scale mode can be controlled using the
Rendering > Environment > Glow > Upscale Mode project setting.
This setting is only effective when using the Forward+ or Mobile renderers,
as Compatibility uses a different glow implementation.

![../../_images/environment_and_post_processing_glow_scale_mode.png](../../_images/environment_and_post_processing_glow_scale_mode.png)

### Using glow in 2D

There are 2 ways to use glow in 2D:

- Since Godot 4.2, you can enable HDR for 2D rendering when using the Forward+
and Mobile rendering methods. This has a performance cost, but it allows for a
greater dynamic range. This also allows you to control which objects glow
using their individual Modulate or Self Modulate properties (use the
Intensity slider in the color picker). Enabling HDR can also reduce banding in the 2D
rendering output.

To enable HDR in 2D, open the Project Settings, enable
Rendering > Viewport > HDR 2D
then restart the editor.
  - To enable HDR in 2D, open the Project Settings, enable
Rendering > Viewport > HDR 2D
then restart the editor.

- If you want to maximize performance, you can leave HDR disabled for 2D
rendering. However, you will have less control on which objects glow.

Enable glow, set the environment background mode to Canvas then decrease
Glow HDR Threshold so that pixels that are not overbright will still
glow. To prevent UI elements from glowing, make them children of a
CanvasLayer node. You can control which layers are affected by
glow using the Background > Canvas Max Layer property of the Environment
resource.
  - Enable glow, set the environment background mode to Canvas then decrease
Glow HDR Threshold so that pixels that are not overbright will still
glow. To prevent UI elements from glowing, make them children of a
CanvasLayer node. You can control which layers are affected by
glow using the Background > Canvas Max Layer property of the Environment
resource.

![Example of using glow in a 2D scene](../../_images/environment_and_post_processing_glow_in_2d.png)

Example of using glow in a 2D scene. HDR 2D is enabled, while coins and the
bullet have their Modulate property increased to overbright values using the
Intensity slider in the color picker.

Warning

The 2D renderer renders in linear color space if the
Rendering > Viewport > HDR 2D
project setting is enabled, so the source_color hint must also be used
for uniform samplers that are used as color input in canvas_item shaders.
If this is not done, the texture will appear washed out.

If 2D HDR is disabled, source_color will keep working correctly in
canvas_item shaders, so it's recommend to use it when relevant either
way.

Using linear color space also means that alpha blending will change. Sprites
with low opacity values generally become more visible, and font rendering will
look bolder due to the low-opacity pixels from the font antialiasing becoming
more visible. This also affects the editor's own rendering.

### Using glow to blur the screen

Glow can be used to blur the whole viewport, which is useful for background blur
when a menu is open. Only 3D rendering will be affected unless the environment's
background mode is set to Canvas. To prevent UI elements from being blurred
when using the Canvas background mode, make them children of a CanvasLayer
node. You can control which layers are affected by this blurring effect using the
Background > Canvas Max Layer property of the Environment resource.

To use glow as a blurring solution:

- Enable Normalized and adjust levels according to preference. Increasing
higher level indices will result in a more blurred image. It's recommended to
leave a single glow level at 1.0 and leave all other glow levels at
0.0, but this is not required. Note that the final appearance will vary
depending on viewport resolution.
- Set Intensity to 1.0 and Bloom to 1.0.
- Set the blend mode to Replace and HDR Luminance Cap to 1.0.

![Example of using glow to blur the 2D rendering in the menu's background](../../_images/environment_and_post_processing_glow_blur.png)

Example of using glow to blur the 2D rendering in the menu's background

### Fog

Note

This section refers to non-volumetric fog only.
It is possible to use both non-volumetric fog and Volumetric fog and fog volumes
at the same time.

Fog, as in real life, makes distant objects fade away into a uniform color.
There are two kinds of fog in Godot:

- Depth Fog: This one is applied based on the distance from the camera.
- Height Fog: This one is applied to any objects below (or above) a certain
height, regardless of the distance from the camera.

![../../_images/environment_fog_depth_height.png](../../_images/environment_fog_depth_height.png)

Both of these fog types can have their curves tweaked, making their transition more or less sharp.

Two properties can be tweaked to make the fog effect more interesting:

The first is Sun Scatter, which makes use of the DirectionalLight3D's color
and energy in the current scene. When looking toward the directional light
(usually a sun), the fog will be tinted according to the light's color to
simulate the sunlight passing through the fog.

The second is Aerial Perspective, which tints the fog color according to the
sky color to better blend the sky with the background. Higher values will result
in more tinting, with 1.0 fully replacing the regular fog color with aerial
perspective. This can be used in large open world levels to provide a better
sense of depth, or to avoid color discontinuities between the sky and fog colors.

If both Sun Scatter and Aerial Perspective are greater than 0.0, sun
scattering is applied on top of aerial perspective.

Note

Fog can cause banding to appear on the viewport, especially at
higher density levels. See Color banding
for guidance on reducing banding.

### Volumetric Fog

Volumetric fog provides a realistic fog effect to the scene, with fog color
being affected by the lights that traverse the fog.

See also

See Volumetric fog and fog volumes for documentation on setting up volumetric fog.

### Adjustments

At the end of processing, Godot offers the possibility to do some standard
image adjustments.

![../../_images/environment_adjustments.png](../../_images/environment_adjustments.png)

Basic BCS adjustments

The first adjustment is being able to change the typical Brightness, Contrast,
and Saturation properties:

![../../_images/environment_adjustments_bcs.png](../../_images/environment_adjustments_bcs.png)

Color correction using a 1D gradient

The second adjustment is by supplying a color correction gradient. This can be
done by assigning a GradientTexture1D resource to the Color Correction
property, or by loading a texture containing a horizontal gradient. The leftmost
part of the gradient represents black in the source image, whereas the rightmost
part of the gradient represents white in the source image.

A linear black-to-white gradient like the following one will produce no effect:

![../../_images/environment_adjustments_default_gradient.png](../../_images/environment_adjustments_default_gradient.png)

But creating custom ones will allow to map each channel to a different color:

![../../_images/environment_adjustments_custom_gradient.png](../../_images/environment_adjustments_custom_gradient.png)

Color correction using a 3D LUT

A 3D look-up-texture (LUT) can also be used for color correction. This is a
special texture used to modify each color channel separately from one another
(red, green, blue). This image can be of any resolution, but since color
correction is low-frequency data, sticking to low resolutions is recommended for
performance reasons. A LUT texture's resolution is typically 17×17×17, 33×33×33,
51×51×51 or 65×65×65 (the odd size allows for better interpolation).

For this to work, the look-up texture's import mode must be set to Texture3D
in the Import dock (instead of being imported as a regular Texture2D):

![../../_images/environment_adjustments_3d_lut_import.png](../../_images/environment_adjustments_3d_lut_import.png)

Make sure to configure the number of horizontal and vertical slices to import as
well. If you don't do this, the LUT texture will not affect the viewport
correctly when used. You can preview how the 3D texture was imported by
double-clicking it, in the FileSystem dock, then going to the inspector to flip
through the texture's layers.

You can use this neutral 33×33×33 LUT template as a base (right-click and choose
Save as…):

![../../_images/environment_adjustments_3d_lut_template.png](../../_images/environment_adjustments_3d_lut_template.png)

With the above LUT template, after changing its import mode to Texture3D,
set its number of Horizontal slices to 33 in the Import dock then click
Reimport. If you load this LUT into the Color Correction property, you
won't see any visible difference for now since this texture is designed to be a
neutral starting point.

This LUT template can be modified in an image editor to provide a different
mood to the image. A common workflow is to place the LUT image next to a
screenshot of the project's 3D viewport, then use an image editor to modify both
the LUT image and the screenshot at the same time. The LUT can then be saved and
applied to the game engine to perform the same color correction in real-time.

For example, modifying the LUT template in an image editor to give it a
"sepia" look results in the image on the right:

![../../_images/environment_adjustments_3d_lut_comparison.png](../../_images/environment_adjustments_3d_lut_comparison.png)

Note

Adjustments and color correction are applied after tonemapping.
This means the tonemapping properties defined above still have an effect
when adjustments are enabled.

## Camera attribute options

Godot has two kinds of camera attributes, physical and practical. When using
CameraAttributesPhysical instead of CameraAttributesPractical, depth of field is
automatically computed from the camera attributes' focus distance, focal length, and
aperture. In addition, Frustum options are available.

### Depth of Field / Far Blur

This effect simulates focal distance on cameras. It blurs objects behind
a given range. It has an initial Distance with a Transition region
(in world units):

![../../_images/environment_dof_far.png](../../_images/environment_dof_far.png)

The Amount parameter controls the amount of blur. For larger blurs, tweaking
the depth of field quality in the advanced project settings may be needed to
avoid artifacts.

### Depth of Field / Near Blur

This effect simulates focal distance on cameras. It blurs objects close
to the camera (acts in the opposite direction as far blur).
It has an initial Distance with a Transition region (in world units):

![../../_images/environment_dof_near.png](../../_images/environment_dof_near.png)

The Amount parameter controls the amount of blur. For larger blurs, tweaking
the depth of field quality in the advanced project settings may be needed to
avoid artifacts.

It is common to use both blurs together to focus the viewer's attention on a
given object, or create a so-called
"tilt shift" effect [https://en.wikipedia.org/wiki/Miniature_faking].

![../../_images/environment_mixed_blur.png](../../_images/environment_mixed_blur.png)

### Exposure

This multiplies the overall scene brightness visible from the camera. Higher
values result in a visually brighter scene.

### Auto Exposure

This feature is only available when using the Forward+ renderer, not
Mobile or Compatibility.

Even though, in most cases, lighting and texturing are heavily artist controlled,
Godot supports a basic high dynamic range implementation with the auto exposure
mechanism. This is generally used to add realism when combining interior areas
with low light and bright outdoor areas. Auto exposure simulates the camera
(or eye) in an effort to adapt between light and dark locations and their
different amounts of light.

Note

Auto exposure needs to evaluate the scene's brightness every frame, which
has a moderate performance cost. Therefore, it's recommended to leave Auto
Exposure disabled if it doesn't make much of a difference in your scene.

![tutorials/3d/img/environment_hdr_autoexp.png](tutorials/3d/img/environment_hdr_autoexp.png)

The simplest way to use auto exposure is to make sure outdoor lights (or other
strong lights) have energy beyond 1.0. This is done by tweaking their Energy
multiplier (on the Light itself). To make it consistent, the Sky usually
needs to use the energy multiplier too, to match with the directional light.
Normally, values between 3.0 and 6.0 are enough to simulate indoor-outdoor conditions.

By combining Auto Exposure with Glow
post-processing, pixels that go over the tonemap White will bleed to the
glow buffer, creating the typical bloom effect in photography.

![../../_images/environment_hdr_bloom.png](../../_images/environment_hdr_bloom.png)

The user-controllable values in the Auto Exposure section come with sensible
defaults, but you can still tweak them:

![../../_images/environment_hdr.png](../../_images/environment_hdr.png)

- Scale: Value to scale the lighting. Higher values produce brighter
images, and lower values produce darker ones.
- Min Sensitivity / Min Exposure Value: Minimum luminance that auto exposure
will aim to adjust for (in ISO when using CameraAttributesPractical, or in
EV100 when using CameraAttributesPhysical). Luminance is the average of the
light in all the pixels of the screen.
- Max Sensitivity / Max Exposure Value: Maximum luminance that auto exposure
will aim to adjust for (in ISO when using CameraAttributesPractical, or in
EV100 when using CameraAttributesPhysical).
- Speed: Speed at which luminance corrects itself. The higher the value, the
faster luminance correction happens. High values may be more suited to
fast-paced games, but can be distracting in some scenarios.

When using CameraAttributesPractical, exposure is set using sensitivity
defined in ISO instead of an exposure value in EV100. Typical ISO values are
between 50 and 3200, with higher values resulting in higher final exposure. In
real life, daytime photography generally uses ISO values between 100 and 800.

See also

See Physical light and camera units if you wish to use real world
units to configure your camera's exposure, field of view and depth of field.
# Volumetric fog and fog volumes

Note

Volumetric fog is only supported in the Forward+ renderer, not the Mobile or
Compatibility renderers.

As described in Environment and post-processing, Godot supports
various visual effects including two types of fog: traditional (non-volumetric)
fog and volumetric fog. Traditional fog affects the entire scene at once and
cannot be customized with Fog shaders.

Volumetric fog can be used at the same time as non-volumetric fog if desired.

On this page, you'll learn:

- How to set up volumetric fog in Godot.
- What fog volumes are and how they differ from "global" volumetric fog.

See also

You can see how volumetric fog works in action using the
Volumetric Fog demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/volumetric_fog].

Here is a comparison between traditional fog (which does not interact with lighting)
and volumetric fog, which is able to interact with lighting:

![../../_images/volumetric_fog_comparison.png](../../_images/volumetric_fog_comparison.png)

## Volumetric fog properties

After enabling volumetric fog in the WorldEnvironment node's Environment
resource, you can edit the following properties:

- Density: The base exponential density of the volumetric fog. Set this to
the lowest density you want to have globally. FogVolumes can be used to add to
or subtract from this density in specific areas. A value of 0.0 disables
global volumetric fog while allowing FogVolumes to display volumetric fog in
specific areas. Fog rendering is exponential as in real life.
- Albedo: The Color of the volumetric fog when interacting with lights. Mist
and fog have an albedo close to white (Color(1, 1, 1, 1)) while smoke
has a darker albedo.
- Emission: The emitted light from the volumetric fog. Even with emission,
volumetric fog will not cast light onto other surfaces. Emission is useful to
establish an ambient color. As the volumetric fog effect uses
single-scattering only, fog tends to need a little bit of emission to soften
the harsh shadows.
- Emission Energy: The brightness of the emitted light from the volumetric
fog.
- GI Inject: Scales the strength of Global Illumination used in the
volumetric fog's albedo color. A value of 0.0 means that Global
Illumination will not impact the volumetric fog. This has a small performance
cost when set above 0.0.
- Anisotropy: The direction of scattered light as it goes through the
volumetric fog. A value close to 1.0 means almost all light is scattered
forward. A value close to 0.0 means light is scattered equally in all
directions. A value close to -1.0 means light is scattered mostly
backward. Fog and mist scatter light slightly forward, while smoke scatters
light equally in all directions.
- Length: The distance over which the volumetric fog is computed. Increase
to compute fog over a greater range, decrease to add more detail when a long
range is not needed. For best quality fog, keep this as low as possible.
- Detail Spread: The distribution of size down the length of the froxel
buffer. A higher value compresses the froxels closer to the camera and places
more detail closer to the camera.
- Ambient Inject: Scales the strength of ambient light used in the
volumetric fog. A value of 0.0 means that ambient light will not impact
the volumetric fog. This has a small performance cost when set above 0.0.
- Sky Affect: Controls how much volumetric fog should be drawn onto the
background sky. If set to 0.0, volumetric fog won't affect sky rendering
at all (including FogVolumes).

Two additional properties are offered in the Temporal Reprojection section:

- Temporal Reprojection > Enabled: Enables temporal reprojection in the
volumetric fog. Temporal reprojection blends the current frame's volumetric
fog with the last frame's volumetric fog to smooth out jagged edges. The
performance cost is minimal, however it does lead to moving FogVolumes and
Light3Ds "ghosting" and leaving a trail behind them. When temporal
reprojection is enabled, try to avoid moving FogVolumes or Light3Ds too fast.
Short-lived dynamic lighting effects should have Volumetric Fog Energy set
to 0.0 to avoid ghosting.
- Temporal Reprojection > Amount: The amount by which to blend the last
frame with the current frame. A higher number results in smoother volumetric
fog, but makes "ghosting" much worse. A lower value reduces ghosting but can
result in the per-frame temporal jitter becoming visible.

Note

Unlike non-volumetric fog, volumetric fog has a finite range. This means
volumetric fog cannot entirely cover a large world, as it will eventually
stop being rendered in the distance.

If you wish to hide distant areas from the player, it's recommended to
enable both non-volumetric fog and volumetric fog at the same time, and
adjust their density accordingly.

## Light interaction with volumetric fog

To simulate fog light scattering behavior in real life, all light types will
interact with volumetric fog. How much each light will affect volumetric fog can
be adjusted using the Volumetric Fog Energy property on each light. Enabling
shadows on a light will also make those shadows visible on volumetric fog.

If fog light interaction is not desired for artistic reasons, this can be
globally disabled by setting Volumetric Fog > Albedo to a pure black color
in the Environment resource. Fog light interaction can also be disabled for
specific lights by setting its Volumetric Fog Energy to 0. Doing so will
also improve performance slightly by excluding the light from volumetric fog
computations.

## Using volumetric fog as a volumetric lighting solution

While not physically accurate, it is possible to tune volumetric fog's settings
to work as volumetric lighting solution. This means that unlit parts of the
environment will not be darkened anymore by fog, but light will still be able to
make fog brighter in specific areas.

This can be done by setting volumetric fog density to the lowest permitted value
greater than zero (0.0001), then increasing the Volumetric Fog Energy
property on lights to much higher values than the default to compensate. Values
between 200.0 and 5000.0 usually work well for this.

![../../_images/volumetric_fog_lighting.png](../../_images/volumetric_fog_lighting.png)

## Balancing performance and quality

There are a few project settings available to adjust volumetric fog performance
and quality:

- Rendering > Environment > Volumetric Fog > Volume Size: Base size used to
determine size of froxel buffer in the camera X-axis and Y-axis. The final
size is scaled by the aspect ratio of the screen, so actual values may differ
from what is set. Set a larger size for more detailed fog, set a smaller size
for better performance.
- Rendering > Environment > Volumetric Fog > Volume Depth: Number of slices
to use along the depth of the froxel buffer for volumetric fog. A lower number
will be more efficient, but may result in artifacts appearing during camera
movement.
- Rendering > Environment > Volumetric Fog > Use Filter: Enables filtering
of the volumetric fog effect prior to integration. This substantially blurs
the fog which reduces fine details, but also smooths out harsh edges and
aliasing artifacts. Disable when more detail is required.

Note

Volumetric fog can cause banding to appear on the viewport, especially at
higher density levels. See Color banding
for guidance on reducing banding.

## Using fog volumes for local volumetric fog

Sometimes, you want fog to be constrained to specific areas. Conversely, you may
want to have global volumetric fog, but fog should be excluded from certain
areas. Both approaches can be followed using FogVolume nodes.

Here's a quick start guide to using FogVolumes:

- Make sure Volumetric Fog is enabled in the Environment properties. If
global volumetric fog is undesired, set its Density to 0.0.
- Create a FogVolume node.
- Assign a new FogMaterial to the FogVolume node's Material property.
- In the FogMaterial, set Density to a positive value to increase density
within the FogVolume, or a negative value to subtract the density from global
volumetric fog.
- Configure the FogVolume's extents and shape as needed.

Note

Thin fog volumes may appear to flicker when the camera moves or rotates.
This can be alleviated by increasing the
Rendering > Environment > Volumetric Fog > Volume Depth project setting
(at a performance cost) or by decreasing Length in the Environment
volumetric fog properties (at no performance cost, but at the cost of lower
fog range). Alternatively, the FogVolume can be made thicker and use a lower
density in the Material.

## FogVolume properties

- Extents: The size of the FogVolume when Shape is Ellipsoid,
Cone, Cylinder or Box. If Shape is Cone or Cylinder,
the cone/cylinder will be adjusted to fit within the extents. Non-uniform
scaling of cone/cylinder shapes via the Extents property is not supported,
but you can scale the FogVolume node instead.
- Shape: The shape of the FogVolume. This can be set to Ellipsoid,
Cone, Cylinder, Box or World (acts as global volumetric fog).
- Material: The material used by the FogVolume. Can be either a
built-in FogMaterial or a custom ShaderMaterial (Fog shaders).

After choosing New FogMaterial in the Material property, you can adjust
the following properties in FogMaterial:

- Density: The density of the FogVolume. Denser objects are more opaque, but
may suffer from under-sampling artifacts that look like stripes. Negative
values can be used to subtract fog from other FogVolumes or global volumetric
fog.
- Albedo: The single-scattering Color of the FogVolume. Internally, member
albedo is converted into single-scattering, which is additively blended with
other FogVolumes and global volumetric fog's Albedo.
- Emission: The Color of the light emitted by the FogVolume. Emitted light
will not cast light or shadows on other objects, but can be useful for
modulating the Color of the FogVolume independently from light sources.
- Height Falloff: The rate by which the height-based fog decreases in
density as height increases in world space. A high falloff will result in a
sharp transition, while a low falloff will result in a smoother transition.
A value of 0.0 results in uniform-density fog. The height threshold is
determined by the height of the associated FogVolume.
- Edge Fade: The hardness of the edges of the FogVolume. A higher value will
result in softer edges, while a lower value will result in harder edges.
- Density Texture: The 3D texture that is used to scale the member density
of the FogVolume. This can be used to vary fog density within the FogVolume
with any kind of static pattern. For animated effects, consider using a custom
fog shader.
You can import any image as a 3D texture by
changing its import type in the Import dock.

### Using 3D noise density textures

Since Godot 4.1, there is a NoiseTexture3D resource that can be used to
procedurally generate 3D noise. This is well-suited to FogMaterial density
textures, which can result in more detailed fog effects:

![FogMaterial comparison (without and with density texture)](../../_images/volumetric_fog_fog_material_density_texture.png)

Screenshot taken with Volume Size project setting set to 192 to make
high-frequency detail more visible in the fog.

To do so, select the Density Texture property and choose New NoiseTexture3D.
Edit this NoiseTexture3D by clicking it, then click Noise at the bottom of the
NoiseTexture3D properties and choose New FastNoiseLite. Adjust the noise texture's
width, height and depth according to your fog volume's dimensions.

To improve performance, it's recommended to use low texture sizes (64×64×64 or lower),
as high-frequency detail is difficult to notice in a FogVolume. If you wish to represent
more detailed density variations, you will need to increase
Rendering > Environment > Volumetric Fog > Volume Size in the project settings,
which has a performance cost.

Note

NoiseTexture3D's Color Ramp affects FogMaterial density textures, but
since only the texture's red channel is sampled, only the color ramp's red
channel will affect the resulting density.

However, using a color ramp will not tint the fog volume according to the
texture. You would need to use a custom shader that reads a Texture3D to
achieve this.

## Custom FogVolume shaders

This page only covers the built-in settings offered by FogMaterial. If you need
to customize fog behavior within a FogVolume node (such as creating animated fog),
FogVolume nodes' appearance can be customized using Fog shaders.

## Faking volumetric fog using quads

In some cases, it may be better to use specially configured QuadMeshes as an
alternative to volumetric fog:

- Quads work with any rendering method, including Mobile and Compatibility.
- Quads do not require temporal reprojection to look smooth, which makes
them suited to fast-moving dynamic effects such as lasers. They can also
represent small details which volumetric fog cannot do efficiently.
- Quads generally have a lower performance cost than volumetric fog.

This approach has a few downsides though:

- The fog effect has less realistic falloff, especially if the camera enters the fog.
- Transparency sorting issues may occur when sprites overlap.
- Performance will not necessarily be better than volumetric fog if there are
lots of sprites close to the camera.

To create a QuadMesh-based fog sprite:

1. Create a MeshInstance3D node with a QuadMesh resource in the Mesh
property. Set the size as desired.
2. Create a new StandardMaterial3D in the mesh's Material property.
3. In the StandardMaterial3D, set Shading > Shading Mode to Unshaded,
Billboard > Mode to Enabled, enable Proximity Fade and set
Distance Fade to Pixel Alpha.
4. Set the Albedo > Texture to the texture below (right-click and choose Save as…):
5. After setting the albedo texture, go to the Import dock, select the texture
and change its compression mode to Lossless to improve quality.

The fog's color is set using the Albedo > Color property; its density is set
using the color's alpha channel. For best results, you will have to adjust
Proximity Fade > Distance and Distance Fade > Max Distance depending on
the size of your QuadMesh.

Optionally, billboarding may be left disabled if you place the quad in a way
where all of its corners are in solid geometry. This can be useful for fogging
large planes that the camera cannot enter, such as bottomless pits.
# 3D antialiasing

See also

Godot also supports antialiasing in 2D rendering. This is covered on the
2D antialiasing page.

## Introduction

Due to their limited resolution, scenes rendered in 3D can exhibit aliasing
artifacts. These artifacts commonly manifest as a "staircase" effect on surface
edges (edge aliasing) and as flickering and/or sparkles on reflective surfaces
(specular aliasing).

In the example below, you can notice how
edges have a blocky appearance. The vegetation is also flickering in and out,
and thin lines on top of the box have almost disappeared:

![Image is scaled by 2× with nearest-neighbor filtering to make aliasing more noticeable.](../../_images/antialiasing_none_scaled1.png)

Image is scaled by 2× with nearest-neighbor filtering to make aliasing more noticeable.

To combat this, various antialiasing techniques can be used in Godot. These are
detailed below.

See also

You can compare antialiasing algorithms in action using the
3D Antialiasing demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/antialiasing].

## Multisample antialiasing (MSAA)

This is available in all renderers.

This technique is the "historical" way of dealing with aliasing. MSAA is very
effective on geometry edges (especially at higher levels). MSAA does not
introduce any blurriness whatsoever.

MSAA is available in 3 levels: 2×, 4×, 8×. Higher levels are more effective at
antialiasing edges, but are significantly more demanding. In games with modern
visuals, sticking to 2× or 4× MSAA is highly recommended as 8× MSAA is usually
too demanding.

The downside of MSAA is that it only operates on edges. This is because MSAA
increases the number of coverage samples, but not the number of color
samples. However, since the number of color samples did not increase, fragment
shaders are still run for each pixel only once. Therefore, MSAA does not reduce
transparency aliasing for materials using the Alpha Scissor transparency
mode (1-bit transparency). MSAA is also ineffective on specular aliasing.

To mitigate aliasing on alpha scissor materials,
alpha antialiasing
(also called alpha to coverage) can be enabled on specific materials in the
StandardMaterial3D or ORMMaterial3D properties. Alpha to coverage has a
moderate performance cost, but it's effective at reducing aliasing on
transparent materials without introducing any blurriness.

To make specular aliasing less noticeable, use the Screen-space roughness limiter,
which is enabled by default.

MSAA can be enabled in the Project Settings by changing the value of the
Rendering > Anti Aliasing > Quality > MSAA 3D
setting. It's important to change the value of the MSAA 3D setting and not MSAA 2D, as these are entirely
separate settings.

Comparison between no antialiasing (left) and various MSAA levels (right).
Note that alpha antialiasing is not used here:

![../../_images/antialiasing_msaa_2x1.png](../../_images/antialiasing_msaa_2x1.png)

![../../_images/antialiasing_msaa_4x1.png](../../_images/antialiasing_msaa_4x1.png)

![../../_images/antialiasing_msaa_8x1.png](../../_images/antialiasing_msaa_8x1.png)

## Temporal antialiasing (TAA)

This is only available in the Forward+ renderer, not the Mobile or Compatibility
renderers.

Temporal antialiasing works by converging the result of previously rendered
frames into a single, high-quality frame. This is a continuous process that
works by jittering the position of all vertices in the scene every frame. This
jittering is done to capture sub-pixel detail and should be unnoticeable except
in extreme situations.

This technique is commonly used in modern games, as it provides the most
effective form of antialiasing against specular aliasing and other
shader-induced artifacts. TAA also provides full support for transparency
antialiasing.

TAA introduces a small amount of blur when enabled in still scenes, but this
blurring effect becomes more pronounced when the camera is moving. Another
downside of TAA is that it can exhibit ghosting artifacts behind moving
objects. Rendering at a higher framerate will allow TAA to converge faster,
therefore making those ghosting artifacts less visible.

Temporal antialiasing can be enabled in the Project Settings by changing the value of the
Rendering > Anti Aliasing > Quality > TAA
setting.

Comparison between no antialiasing (left) and TAA (right):

![../../_images/antialiasing_taa.png](../../_images/antialiasing_taa.png)

## AMD FidelityFX Super Resolution 2.2 (FSR2)

This is only available in the Forward+ renderer, not the Mobile or Compatibility
renderers.

Since Godot 4.2, there is built-in support for
AMD FidelityFX Super Resolution [https://www.amd.com/en/products/graphics/technologies/fidelityfx/super-resolution.html]
2.2. This is an upscaling method
compatible with all recent GPUs from any vendor. FSR2 is normally designed to
improve performance by lowering the internal 3D rendering resolution,
then upscaling to the output resolution.

However, unlike FSR1, FSR2 also provides temporal antialiasing. This means FSR2
can be used at native resolution for high-quality antialiasing, with the input
resolution being equal to the output resolution. In this situation, enabling
FSR2 will actually decrease performance, but it will significantly improve
rendering quality.

Using FSR2 at native resolution is more demanding than using TAA at native
resolution, so its use is only recommended if you have significant GPU headroom.
On the bright side, FSR2 provides better antialiasing coverage with less
blurriness compared to TAA, especially in motion.

Comparison between no antialiasing (left) and FSR2 at native resolution (right):

![../../_images/antialiasing_fsr2_native.png](../../_images/antialiasing_fsr2_native.png)

Note

By default, the FSR Sharpness project setting is set to 0.2 (higher
values result in less sharpening). For the purposes of comparison, FSR
sharpening has been disabled by setting it to 2.0 on the above screenshot.

## Fast approximate antialiasing (FXAA)

This is only available in the Forward+ and Mobile renderers, not the Compatibility
renderer.

Fast approximate antialiasing is a post-processing antialiasing solution. It is
faster to run than any other antialiasing technique and also supports
antialiasing transparency. However, since it lacks temporal information, it will
not do much against specular aliasing.

This technique is still sometimes used in mobile games. However, on desktop
platforms, FXAA generally fell out of fashion in favor of temporal antialiasing,
which is much more effective against specular aliasing. Nonetheless, exposing FXAA
as an in-game option may still be worthwhile for players with low-end GPUs.

FXAA introduces a moderate amount of blur when enabled (more than TAA when
still, but less than TAA when the camera is moving).

FXAA can be enabled in the Project Settings by changing the value of the
Rendering > Anti Aliasing > Quality > Screen Space AA
setting to FXAA.

Comparison between no antialiasing (left) and FXAA (right):

![../../_images/antialiasing_fxaa.png](../../_images/antialiasing_fxaa.png)

## Sub-pixel Morphological Antialiasing (SMAA 1x)

This is only available in the Forward+ and Mobile renderers, not the Compatibility
renderer.

Sub-pixel Morphological Antialiasing is a post-processing antialiasing solution.
It runs slightly slower than FXAA, but produces less blurriness. This is very helpful
when the screen resolution is 1080p or below. Just like FXAA, SMAA 1x lacks temporal
information and will therefore not do much against specular aliasing.

Use SMAA 1x if you can't afford MSAA, but find FXAA too blurry.

Combine it with TAA, or even FSR2, to maximize antialiasing at a higher GPU cost
and some added blurriness. This is most beneficial in fast-moving scenes or just
after a camera cut, especially at lower FPS.

SMAA 1x can be enabled in the Project Settings by changing the value of the
Rendering > Anti Aliasing > Quality > Screen Space AA
setting to SMAA.

Comparison between no antialiasing (left) and SMAA 1x (right):

![../../_images/antialiasing_smaa.png](../../_images/antialiasing_smaa.png)

## Supersample antialiasing (SSAA)

This is available in all renderers.

Supersampling provides the highest quality of antialiasing possible, but it's
also the most expensive. It works by shading every pixel in the scene multiple
times. This allows SSAA to antialias edges, transparency and specular aliasing
at the same time, without introducing potential ghosting artifacts.

The downside of SSAA is its extremely high cost. This cost generally makes
SSAA difficult to use for game purposes, but you may still find supersampling
useful for offline rendering.

Supersample antialiasing is performed by increasing the
Rendering > Scaling 3D > Scale
advanced project setting above 1.0 while ensuring
Rendering > Scaling 3D > Mode
is set to Bilinear (the default).
Since the scale factor is defined per-axis, a scale factor of 1.5 will result
in 2.25× SSAA while a scale factor of 2.0 will result in 4× SSAA. Since Godot
uses the hardware's own bilinear filtering to perform the downsampling, the result
will look crisper at integer scale factors (namely, 2.0).

Comparison between no antialiasing (left) and various SSAA levels (right):

![../../_images/antialiasing_ssaa_2.25x.png](../../_images/antialiasing_ssaa_2.25x.png)

![../../_images/antialiasing_ssaa_4x.png](../../_images/antialiasing_ssaa_4x.png)

Warning

Supersampling also has high video RAM requirements, since it needs to render
in the target resolution then downscale to the window size. For example,
displaying a project in 3840×2160 (4K resolution) with 4× SSAA will require
rendering the scene in 7680×4320 (8K resolution), which is 4 times more
pixels.

If you are using a high window size such as 4K, you may find that increasing
the resolution scale past a certain value will cause a heavy slowdown (or
even a crash) due to running out of VRAM.

## Screen-space roughness limiter

This is only available in the Forward+ and Mobile renderers, not the Compatibility
renderer.

This is not an edge antialiasing method, but it is a way of reducing specular
aliasing in 3D.

The screen-space roughness limiter works best on detailed geometry. While it has
an effect on roughness map rendering itself, its impact is limited there.

The screen-space roughness limiter is enabled by default; it doesn't require
any manual setup. It has a small performance impact, so consider disabling it
if your project isn't affected by specular aliasing much. You can disable it
with the Rendering > Quality > Screen Space Filters > Screen Space Roughness Limiter
project setting.

## Texture roughness limiter on import

Like the screen-space roughness limiter, this is not an edge antialiasing
method, but it is a way of reducing specular aliasing in 3D.

Roughness limiting on import works by specifying a normal map to use as a guide
for limiting roughness. This is done by selecting the roughness map in the
FileSystem dock, then going to the Import dock and setting Roughness > Mode
to the color channel the roughness map is stored in (typically Green), then
setting the path to the material's normal map. Remember to click Reimport
at the bottom of the Import dock after setting the path to the normal map.

Since this processing occurs purely on import, it has no performance cost
whatsoever. However, its visual impact is limited. Limiting roughness on import
only helps reduce specular aliasing within textures, not the aliasing that
occurs on geometry edges on detailed meshes.

## Which antialiasing technique should I use?

There is no "one size fits all" antialiasing technique. Since antialiasing is
often demanding on the GPU or can introduce unwanted blurriness, you'll want to
add a setting to allow players to disable antialiasing.

For projects with a photorealistic art direction, TAA is generally the most
suitable option. While TAA can introduce ghosting artifacts, there is no other
technique that combats specular aliasing as well as TAA does. The screen-space
roughness limiter helps a little, but is far less effective against specular
aliasing overall. If you have spare GPU power, you can use FSR2 at native
resolution for a better-looking form of temporal antialiasing compared to
standard TAA.

For projects with a low amount of reflective surfaces (such as a cartoon
artstyle), MSAA can work well. MSAA is also a good option if avoiding blurriness
and temporal artifacts is important, such as in competitive games.

When targeting low-end platforms such as mobile or integrated graphics, FXAA is
usually the only viable option. 2× MSAA may be usable in some circumstances,
but higher MSAA levels are unlikely to run smoothly on mobile GPUs.

Godot allows using multiple antialiasing techniques at the same time. This is
usually unnecessary, but it can provide better visuals on high-end GPUs or for
non-real-time rendering. For example, to make
moving edges look better when TAA is enabled, you can also enable MSAA at the
same time.

### Antialiasing comparison

Feature | MSAA | TAA | FSR2 | FXAA | SMAA 1x | SSAA | SSRL
Edge antialiasing | 🟢 Yes | 🟢 Yes | 🟢 Yes | 🟢 Yes | 🟢 Yes | 🟢 Yes | 🔴 No
Specular antialiasing | 🟡 Some | 🟢 Yes | 🟢 Yes | 🟡 Some | 🟡 Some | 🟢 Yes | 🟢 Yes
Transparency antialiasing | 🟡 Some [1] | 🟢 Yes [2] | 🟢 Yes [2] | 🟢 Yes | 🟢 Yes | 🟢 Yes | 🔴 No
Added blur | 🟢 None | 🟡 Some | 🟡 Some | 🟡 Some | 🟢 Low | 🟡 Some [3] | 🟢 None
Ghosting artifacts | 🟢 None | 🔴 Yes | 🔴 Yes | 🟢 None | 🟢 None | 🟢 None | 🟢 None
Performance cost | 🟡 Medium | 🟡 Medium | 🔴 High | 🟢 Very Low | 🟢 Low | 🔴 Very High | 🟢 Low
Forward+ | ✔️ Yes | ✔️ Yes | ✔️ Yes | ✔️ Yes | ✔️ Yes | ✔️ Yes | ✔️ Yes
Mobile | ✔️ Yes | ❌ No | ❌ No | ✔️ Yes | ✔️ Yes | ✔️ Yes | ✔️ Yes
Compatibility | ✔️ Yes | ❌ No | ❌ No | ❌ No | ❌ No | ✔️ Yes | ❌ No

[1]
MSAA does not work well with materials with Alpha Scissor (1-bit transparency).
This can be mitigated by enabling alpha antialiasing on the material.

[2](1,2)
TAA/FSR2 transparency antialiasing is most effective when using Alpha Scissor.

[3]
SSAA has some blur from bilinear downscaling. This can be mitigated by
using an integer scaling factor of 2.0.
# Using MultiMeshInstance3D

## Introduction

In a normal scenario, you would use a MeshInstance3D
node to display a 3D mesh like a human model for the main character, but in some
cases, you would like to create multiple instances of the same mesh in a scene.
You could duplicate the same node multiple times and adjust the transforms
manually. This may be a tedious process and the result may look mechanical.
Also, this method is not conducive to rapid iterations.
MultiMeshInstance3D is one of the possible
solutions to this problem.

MultiMeshInstance3D, as the name suggests, creates multiple copies of a
MeshInstance over a surface of a specific mesh. An example would be having a
tree mesh populate a landscape mesh with trees of random scales and orientations.

## Setting up the nodes

The basic setup requires three nodes: the MultiMeshInstance3D node
and two MeshInstance3D nodes.

One node is used as the target, the surface mesh that you want to place multiple meshes
on. In the tree example, this would be the landscape.

The other node is used as the source, the mesh that you want to have duplicated.
In the tree case, this would be the tree itself.

In our example, we would use a Node3D node as the root node of
the scene. Your scene tree would look like this:

![../../_images/multimesh_scene_tree.png](../../_images/multimesh_scene_tree.png)

Note

For simplicity's sake, this tutorial uses built-in primitives.

Now you have everything ready. Select the MultiMeshInstance3D node and look at the
toolbar, you should see an extra button called MultiMesh next to View.
Click it and select Populate surface in the dropdown menu. A new window titled
Populate MultiMesh will pop up.

![../../_images/multimesh_toolbar.png](../../_images/multimesh_toolbar.png)

![../../_images/multimesh_settings.png](../../_images/multimesh_settings.png)

## MultiMesh settings

Below are descriptions of the options.

### Target Surface

The mesh used as the target surface on which to place copies of your
source mesh.

### Source Mesh

The mesh you want duplicated on the target surface.

### Mesh Up Axis

The axis used as the up axis of the source mesh.

### Random Rotation

Randomizing the rotation around the up axis of the source mesh.

### Random Tilt

Randomizing the overall rotation of the source mesh.

### Random Scale

Randomizing the scale of the source mesh.

### Scale

The scale of the source mesh that will be placed over the target surface.

### Amount

The amount of mesh instances placed over the target surface.

Select the target surface. In the tree case, this should be the landscape node.
The source mesh should be the tree node. Adjust the other parameters
according to your preference. Press Populate and multiple copies of the
source mesh will be placed over the target mesh. If you are satisfied with the
result, you can delete the mesh instance used as the source mesh.

The end result should look like this:

![../../_images/multimesh_result.png](../../_images/multimesh_result.png)

To change the result, repeat the previous steps with different parameters.
# Mesh level of detail (LOD)

Level of detail (LOD) is one of the most important ways to optimize rendering
performance in a 3D project, along with Occlusion culling.

On this page, you'll learn:

- How mesh LOD can improve your 3D project's rendering performance.
- How to set up mesh LOD in Godot.
- How to measure mesh LOD's effectiveness in your project
(and alternatives you can explore if it doesn't meet your expectations).

See also

You can see how mesh LOD works in action using the
Occlusion Culling and Mesh LOD demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/occlusion_culling_mesh_lod].

## Introduction

Historically, level of detail in 3D games involved manually authoring meshes
with lower geometry density, then configuring the distance thresholds at which
these lower-detailed meshes should be drawn. This approach is still used today
when increased control is needed.

However, in projects that have a large amount of detailed 3D assets, setting up
LOD manually can be a very time-consuming process. As a result, automatic mesh
decimation and LOD configuration is becoming increasingly popular.

Godot provides a way to automatically generate less detailed meshes for LOD
usage on import, then use those LOD meshes when needed automatically. This is
completely transparent to the user.
The meshoptimizer [https://meshoptimizer.org/] library is used for LOD mesh
generation behind the scenes.

Mesh LOD works with any node that draws 3D meshes. This includes MeshInstance3D,
MultiMeshInstance3D, GPUParticles3D and CPUParticles3D.

## Visual comparison

Here is an example of LOD meshes generated on import. Lower detailed meshes
will be used when the camera is far away from the object:

![From most detailed (left) to least detailed (right), shaded view](../../_images/mesh_lod_comparison_shaded.png)

From most detailed (left) to least detailed (right), shaded view

Here's the same image with wireframe rendering to make the decimation easier to see:

![From most detailed (left) to least detailed (right), wireframe view](../../_images/mesh_lod_comparison_wireframe.png)

From most detailed (left) to least detailed (right), wireframe view

See also

If you need to manually configure level of detail with artist-created meshes,
use Visibility ranges (HLOD) instead of automatic mesh LOD.

## Generating mesh LOD

By default, mesh LOD generation happens automatically for imported 3D scenes
(glTF, .blend, Collada, FBX). Once LOD meshes are generated, they will
automatically be used when rendering the scene. You don't need to configure
anything manually.

However, mesh LOD generation does not automatically happen for imported 3D
meshes (OBJ). This is because OBJ files are not imported as full 3D scenes by
default, but only as individual mesh resources to load into a MeshInstance3D
node (or GPUParticles3D, CPUParticles3D, ...).

To make an OBJ file have mesh LOD generated for it, select it in the FileSystem
dock, go to the Import dock, change its Import As option to Scene then
click Reimport:

![Changing the import type on an OBJ file in the Import dock](../../_images/mesh_lod_obj_import.png)

Changing the import type on an OBJ file in the Import dock

This will require restarting the editor after clicking Reimport.

Note

The mesh LOD generation process is not perfect, and may occasionally
introduce rendering issues (especially in skinned meshes). Mesh LOD
generation can also take a while on complex meshes.

If mesh LOD causes a specific mesh to look broken, you can disable LOD
generation for it in the Import dock. This will also speed up resource
importing. This can be done globally in the 3D scene's import options, or on
a per-mesh basis using the Advanced Import Settings dialog.

See Importing 3D scenes
for more information.

## Comparing mesh LOD visuals and performance

To disable mesh LOD in the editor for comparison purposes, use the
Disable Mesh LOD advanced debug draw mode. This can be done using the menu
in the top-left corner of the 3D viewport (labeled Perspective or
Orthogonal depending on camera mode):

![Disabling mesh LOD in the 3D viewport's top-left menu](../../_images/mesh_lod_disable_lod.png)

Disabling mesh LOD in the 3D viewport's top-left menu

Enable View Frame Time in the same menu to view FPS in the top-right corner.
Also enable View Information in the same menu to view the number of primitives
(vertices + indices) rendered in the bottom-right corner.

If mesh LOD is working correctly in your scene and your camera is far away
enough from the mesh, you should notice the number of drawn primitives
decreasing and FPS increasing when mesh LOD is left enabled (unless you are
CPU-bottlenecked).

To see mesh LOD decimation in action, change the debug draw mode to
Display Wireframe in the menu specified above, then adjust the
Rendering > Mesh LOD > LOD Change > Threshold Pixels project setting.

## Configuring mesh LOD performance and quality

You can adjust how aggressive mesh LOD transitions should be in the root viewport
by changing the Rendering > Mesh LOD > LOD Change > Threshold Pixels project
setting. To change this value at runtime, set mesh_lod_threshold on the
root viewport as follows:

```
get_tree().root.mesh_lod_threshold = 4.0
```

```
GetTree().Root.MeshLodThreshold = 4.0f;
```

Each viewport has its own mesh_lod_threshold property, which can be set
independently from other viewports.

The default mesh LOD threshold of 1 pixel is tuned to look perceptually
lossless; it provides a significant performance gain with an unnoticeable loss
in quality. Higher values will make LOD transitions happen sooner when the
camera moves away, resulting in higher performance, but lower quality.

If you need to perform per-object adjustments to mesh LOD, you can adjust how
aggressive LOD transitions should be by adjusting the LOD Bias property on
any node that inherits from GeometryInstance3D. Values above 1.0 will make
LOD transitions happen later than usual (resulting in higher quality, but lower
performance). Values below 1.0 will make LOD transitions happen sooner than
usual (resulting in lower quality, but higher performance).

Additionally, ReflectionProbe nodes have their own Mesh LOD Threshold property
that can be adjusted to improve rendering performance when the reflection probe
updates. This is especially important for ReflectionProbes that use the Always
update mode.

Note

When rendering the scene, mesh LOD selection uses a screen-space metric.
This means it automatically takes camera field of view and viewport
resolution into account. Higher camera FOV and lower viewport resolutions
will make LOD selection more aggressive; the engine will display heavily
decimated models earlier when the camera moves away.

As a result, unlike Visibility ranges (HLOD), you don't need to do
anything specific in your project to take camera FOV and viewport resolution
into account.

## Using mesh LOD with MultiMesh and particles

For LOD selection, the point of the node's AABB
that is the closest to the camera is used as a basis. This applies to any kind
of mesh LOD (including for individual MeshInstance3D)s, but this has some implications
for nodes that display multiple meshes at once, such as MultiMeshInstance3D,
CPUParticles3D, and GPUParticles3D. Most importantly, this means that all
instances will be drawn with the same LOD level at a given time.

If you are noticing incorrect LOD selection with GPUParticles3D, make sure
the node's visibility AABB is configured by selecting the GPUParticles3D
node and using GPUParticles3D > Generate AABB at the top of the 3D
viewport.

If you have instances in a MultiMesh that are far away from each other, they
should be placed in a separate MultiMeshInstance3D node. Doing so will also
improve rendering performance, as frustum and occlusion culling will be able to
cull individual nodes (while they can't cull individual instances in a
MultiMesh).
# Visibility ranges (HLOD)

Along with Mesh level of detail (LOD) and Occlusion culling,
visibility ranges are another tool to improve performance in large,
complex 3D scenes.

On this page, you'll learn:

- What visibility ranges can do and which scenarios they are useful in.
- How to set up visibility ranges (manual LOD) in Godot.
- How to tune visibility ranges for best performance and quality.

See also

If you only need meshes to become less detailed over distance, but don't have
manually authored LOD meshes, consider relying on automatic
Mesh level of detail (LOD) instead.

Note that automatic mesh LOD and visibility ranges can be used at the same
time, even on the same mesh.

## How it works

Visibility ranges can be used with any node that inherits from GeometryInstance3D.
This means they can be used not only with MeshInstance3D and MultiMeshInstance3D
for artist-controlled HLOD, but also
GPUParticles3D, CPUParticles3D, Label3D, Sprite3D, AnimatedSprite3D and CSGShape3D.

Since visibility ranges are configured on a per-node basis, this makes it possible
to use different node types as part of a LOD system.
For example, you could display a MeshInstance3D representing a tree when up close,
and replace it with a Sprite3D impostor in the distance to improve performance.

The benefit of HLOD over a traditional
LOD system is its hierarchical nature. A single larger
mesh can replace several smaller meshes, so that the number of draw calls can be
reduced at a distance, but culling opportunities can be preserved when up close.
For example, you can have a group of houses that uses individual MeshInstance3D
nodes (one for each house) when up close, but turns into a single MeshInstance3D
that represents a less detailed group of houses (or use a MultiMeshInstance3D).

Lastly, visibility ranges can also be used to fade certain objects entirely when
the camera gets too close or too far. This can be used for gameplay purposes,
but also to reduce visual clutter. For example, Label3D nodes can be faded using
visibility ranges when they're too far away to be readable or relevant to the
player.

## Setting up visibility range

This is a quick-start guide for configuring a basic LOD system. After following
this guide, this LOD system will display a SphereMesh when up close and a
BoxMesh when the camera is far away enough. A small hysteresis margin is also
configured via the Begin Margin and End Margin properties. This prevents
LODs from popping back and forth too quickly when the camera is moving at the
"edge" of the LOD transition.

The visibility range properties can be found in the Visibility Range section
of the GeometryInstance3D inspector after selecting the MeshInstance3D Node.

- Add a Node3D node that will be used to group the two MeshInstance3D nodes
together.
- Add a first MeshInstance3D node as a child of the Node3D. Assign a new
SphereMesh to its Mesh property.
- Set the first MeshInstance3D's visibility range End to 10.0 and End
Margin to 1.0.
- Add a second MeshInstance3D node as a child of the Node3D. Assign a new
BoxMesh to its Mesh property.
- Set the second MeshInstance3D's visibility range Begin to 10.0 and
Begin Margin to 1.0.
- Move the camera away and back towards the object. Notice how the object will
transition from a sphere to a box as the camera moves away.

## Visibility range properties

In the inspector of any node that inherits from GeometryInstance3D, you can adjust
the following properties in the GeometryInstance3D's Visibility Range section:

- Begin: The instance will be hidden when the camera is closer to the
center of the instance's AABB (axis-aligned bounding box) than this value (in 3D units).
- Begin Margin: The hysteresis or alpha fade transition distance to use for
the close-up transition (in 3D units). The behavior of this property depends
on Fade Mode.
- End: The instance will be hidden when the camera is further away from the
center of the instance's AABB than this value (in 3D units).
- End Margin: The hysteresis or alpha fade transition distance to use for
the far-away transition (in 3D units). The behavior of this property depends
on Fade Mode.
- Fade Mode: Controls how the transition between LOD levels should be performed.
See below for details.

### Fade mode

Note

The fade mode chosen only has a visible impact if either
Visibility Range > Begin Margin or Visibility Range > End Margin is
greater than 0.0.

In the inspector's Visibility Range section, there are 3 fade modes to
choose from:

- Disabled: Uses hysteresis to switch between LOD levels instantly. This
prevents situations where LOD levels are switched back and forth quickly when
the player moves forward and then backward at the LOD transition point. The
hysteresis distance is determined by Visibility Range > Begin Margin and
Visibility Range > End Margin. This mode provides the best performance as
it doesn't force rendering to become transparent during the fade transition.
- Self: Uses alpha blending to smoothly fade between LOD levels. The node
will fade-out itself when reaching the limits of its own visibility range. The
fade transition distance is determined by Visibility Range > Begin Margin
and Visibility Range > End Margin. This mode forces transparent rendering
on the object during its fade transition, so it has a performance impact.
- Dependencies: Uses alpha blending to smoothly fade between LOD levels. The
node will fade-in its dependencies when reaching the limits of its own
visibility range. The fade transition distance is determined by Visibility
Range > Begin Margin and Visibility Range > End Margin. This mode forces
transparent rendering on the object during its fade transition, so it has a
performance impact. This mode is intended for hierarchical LOD systems using
Visibility parent. It acts
the same as Self if visibility ranges are used to perform non-hierarchical
LOD.

### Visibility parent

The Visibility Parent property makes it easier to set up
HLOD. It allows automatically hiding
child nodes if its parent is visible given its current visibility range properties.

Note

The target of Visibility Parent must inherit from
GeometryInstance3D.

Despite its name, the Visibility Parent property can point to a node
that is not a parent of the node in the scene tree. However, it is
impossible to point Visibility Parent towards a child node, as this
creates a dependency cycle which is not supported. You will get an error
message in the Output panel if a dependency cycle occurs.

Given the following scene tree (where all nodes inherit from GeometryInstance3D):

```gdscript
┖╴BatchOfHouses
    ┠╴House1
    ┠╴House2
    ┠╴House3
    ┖╴House4
```

In this example, BatchOfHouses is a large mesh designed to represent all child
nodes when viewed at a distance. House1 to House4 are smaller
MeshInstance3Ds representing individual houses. To configure HLOD in this
example, we only need to configure two things:

- Set Visibility Range Begin to a number greater than 0.0 so that
BatchOfHouses only appears when far away enough from the camera. Below this
distance, we want House1 to House4 to be displayed instead.
- On House1 to House4, assign the Visibility Parent property to BatchOfHouses.

This makes it easier to perform further adjustments, as you don't need to adjust
the Visibility Range Begin of BatchOfHouses and Visibility Range End
of House1 to House4.

Fade mode is automatically handled by the Visibility Parent property, so
that the child nodes only become hidden once the parent node is fully faded out.
This is done to minimize visible pop-in. Depending on your HLOD setup, you may want to try both the Self and
Dependencies fade modes.

Note

Nodes hidden via the Visible property are essentially removed from the
visibility dependency tree, so dependent instances will not take the hidden
node or its ancestors into account.

In practice, this means that if the target of the Visibility Parent node
is hidden by setting its Visible property to false, the node will
not be hidden according to the Visibility Range Begin value specified in
the visibility parent.

## Configuration tips

### Use simpler materials at a distance to improve performance

One way to further improve performance is to use simpler materials for distant
LOD meshes. While using LOD meshes will reduce the number of vertices that need
to be rendered, the per-pixel shading load for materials remains identical.
However, per-pixel shading load is regularly a bottleneck on the GPU in complex
3D scenes. One way to reduce this shading load on the GPU is to use simpler
materials when they don't make much of a visual difference.

Performance gains when doing so should be carefully measured, as
increasing the number of unique materials in a scene has a performance cost on
its own. Still, using simpler materials for distant LOD meshes can still result
in a net performance gain as a result of the fewer per-pixel calculations
required.

For example, on the materials used by distant LOD meshes, you can disable
expensive material features such as:

- Normal Map (especially on mobile platforms)
- Rim
- Clearcoat
- Anisotropy
- Height
- Subsurface Scattering
- Back Lighting
- Refraction
- Proximity Fade

### Use dithering for LOD transitions

Godot currently only supports alpha-based fading for visibility ranges. You can
however use dithering instead by using several different materials for different
LOD levels.

There are two advantages to using dithering over alpha blending for LOD transitions:

- Higher performance, as dithering transparency is faster to render compared to
alpha blending.
- No visual glitches due to
transparency sorting issues
during LOD transitions.

The downside of dithering is that a "noisy" pattern is visible during LOD fade
transitions. This may not be as noticeable at higher viewport resolutions or
when temporal antialiasing is enabled.

Also, as distance fade in BaseMaterial3D only supports fading up close or
fading when far away, this setup is best used with only two LODs as part of the
setup.

- Ensure Begin Margin and End Margin is set to 0.0 on both
MeshInstance3D nodes, as hysteresis or alpha fade are not desired here.
- On both MeshInstance3D nodes, decrease Begin by the desired fade transition
distance and increase End by the same distance. This is required for the
dithering transition to actually be visible.
- On the MeshInstance3D that is displayed up close, edit its material in the inspector.
Set its Distance Fade mode to Object Dither. Set Min Distance to
the same value as the visibility range End. Set Max Distance to the
same value minus the fade transition distance.
- On the MeshInstance3D that is displayed far away, edit its material in the inspector.
Set its Distance Fade mode to Object Dither. Set Min Distance to
the same value as the visibility range Begin. Set Max Distance to the
same value plus the fade transition distance.
# Occlusion culling

In a 3D rendering engine, occlusion culling is the process of performing
hidden geometry removal.

On this page, you'll learn:

- What are the advantages and pitfalls of occlusion culling.
- How to set up occlusion culling in Godot.
- Troubleshooting common issues with occlusion culling.

See also

You can see how occlusion culling works in action using the
Occlusion Culling and Mesh LOD demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/occlusion_culling_mesh_lod].

## Why use occlusion culling

In this example scene with hundreds of rooms stacked next to each other, a
dynamic object (red sphere) is hidden behind the wall in the lit room (on the
left of the door):

![Example scene with an occlusion culling-friendly layout](../../_images/occlusion_culling_scene_example.png)

Example scene with an occlusion culling-friendly layout

With occlusion culling disabled, all the rooms behind the lit room have to be
rendered. The dynamic object also has to be rendered:

![Example scene with occlusion culling disabled (wireframe)](../../_images/occlusion_culling_disabled.png)

Example scene with occlusion culling disabled (wireframe)

With occlusion culling enabled, only the rooms that are actually visible have to
be rendered. The dynamic object is also occluded by the wall, and therefore no
longer has to be rendered:

![Example scene with occlusion culling enabled (wireframe)](../../_images/occlusion_culling_enabled.png)

Example scene with occlusion culling enabled (wireframe)

Since the engine has less work to do (fewer vertices to render and fewer draw calls),
performance will increase as long as there are enough occlusion culling opportunities
in the scene. This means occlusion culling is most effective in indoor scenes,
preferably with many smaller rooms instead of fewer larger rooms. Combine
this with Mesh level of detail (LOD) and Visibility ranges (HLOD) to further improve
performance gains.

Note

When using the Forward+ renderer, the engine already
performs a depth prepass. This consists in rendering a depth-only version
of the scene before rendering the scene's actual materials. This is used to
ensure each opaque pixel is only shaded once, reducing the cost of overdraw
significantly.

The greatest performance benefits can be observed when using the Mobile
renderer, as it does not feature a depth prepass for performance reasons. As
a result, occlusion culling will actively decrease shading overdraw with
that renderer.

Nonetheless, even when using a depth prepass, there is still a noticeable
benefit to occlusion culling in complex 3D scenes. However, in scenes with
few occlusion culling opportunities, occlusion culling may not be worth the
added setup and CPU usage.

## How occlusion culling works in Godot

Note

"occluder" refers to the shape blocking the view, while "occludee" refers to
the object being hidden.

In Godot, occlusion culling works by rasterizing the scene's occluder geometry
to a low-resolution buffer on the CPU. This is done using
the software raytracing library Embree [https://github.com/embree/embree].

The engine then uses this low-resolution buffer to test the occludee's
AABB against the occluder shapes.
The occludee's AABB must be fully occluded
by the occluder shape to be culled.

As a result, smaller objects are more likely to be effectively culled than
larger objects. Larger occluders (such as walls) also tend to be much more
effective than smaller ones (such as decoration props).

## Setting up occlusion culling

The first step to using occlusion culling is to enable the
Rendering > **Occlusion Culling > Use Occlusion Culling project setting.
(Make sure the Advanced toggle is enabled in the Project Settings dialog to
be able to see it.)

This project setting applies immediately, so you don't need to restart the editor.

After enabling the project setting, you still need to create some occluders. For
performance reasons, the engine doesn't automatically use all visible geometry
as a basis for occlusion culling. Instead, the engine requires a simplified
representation of the scene with only static objects to be baked.

There are two ways to set up occluders in a scene:

### Automatically baking occluders (recommended)

Note

Only MeshInstance3D nodes are currently taken into account in the occluder
baking process. MultiMeshInstance3D, GPUParticles3D, CPUParticles3D and CSG
nodes are not taken into account when baking occluders. If you wish
those to be treated as occluders, you have to manually create occluder
shapes that (roughly) match their geometry.

Since Godot 4.4, CSG nodes can be taken into account in the baking process if they are
converted to a MeshInstance3D
before baking occluders.

This restriction does not apply to occludees. Any node type that inherits
from GeometryInstance3D can be occluded.

After enabling the occlusion culling project setting mentioned above, add an
OccluderInstance3D node to the scene containing your 3D level.

Select the OccluderInstance3D node, then click Bake Occluders at the top of
the 3D editor viewport. After baking, the OccluderInstance3D node will contain
an Occluder3D resource that stores a simplified version of your level's
geometry. This occluder geometry appears as purple wireframe lines in the 3D view
(as long as View Gizmos is enabled in the Perspective menu).
This geometry is then used to provide occlusion culling for both static and
dynamic occludees.

After baking, you may notice that your dynamic objects (such as the player,
enemies, etc…) are included in the baked mesh. To prevent this, set the
Bake > Cull Mask property on the OccluderInstance3D to exclude certain visual
layers from being baked.

For example, you can disable layer 2 on the cull mask, then configure your
dynamic objects' MeshInstance3D nodes to be located on the visual layer 2
(instead of layer 1). To do so, select the MeshInstance3D node in question, then
on the VisualInstance3D > Layers property, uncheck layer 1 then check layer
2. After configuring both cull mask and layers, bake occluders again by
following the above process.

### Manually placing occluders

This approach is more suited for specialized use cases, such as creating occlusion
for MultiMeshInstance3D setups or CSG nodes (due to the aforementioned limitation).

After enabling the occlusion culling project setting mentioned above, add an
OccluderInstance3D node to the scene containing your 3D level. Select the
OccluderInstance3D node, then choose an occluder type to add in the Occluder
property:

- QuadOccluder3D (a single plane)
- BoxOccluder3D (a cuboid)
- SphereOccluder3D (a sphere-shaped occluder)
- PolygonOccluder3D (a 2D polygon with as many points as you want)

There is also ArrayOccluder3D, whose points can't be modified in the editor but
can be useful for procedural generation from a script.

## Previewing occlusion culling

You can enable a debug draw mode to preview what the occlusion culling is
actually "seeing". In the top-left corner of the 3D editor viewport, click the
Perspective button (or Orthogonal depending on your current camera
mode), then choose Display Advanced… > Occlusion Culling Buffer. This will
display the low-resolution buffer that is used by the engine for occlusion
culling.

In the same menu, you can also enable View Information and View Frame
Time to view the number of draw calls and rendered primitives (vertices +
indices) in the bottom-right corner, along with the number of frames per second
rendered in the top-right corner.

If you toggle occlusion culling in the project settings while this information
is displayed, you can see how much occlusion culling improves performance in
your scene. Note that the performance benefit highly depends on the 3D editor
camera's view angle, as occlusion culling is only effective if there are
occluders in front of the camera.

To toggle occlusion culling at runtime, set use_occlusion_culling on the
root viewport as follows:

```
get_tree().root.use_occlusion_culling = true
```

```
GetTree().Root.UseOcclusionCulling = true;
```

Toggling occlusion culling at runtime is useful to compare performance on a
running project.

## Performance considerations

### Design your levels to take advantage of occlusion culling

This is the most important guideline. A good level design is not just about
what the gameplay demands; it should also be built with occlusion in mind.

For indoor environments, add opaque walls to "break" the line of sight at
regular intervals and ensure not too much of the scene can be seen at once.

For large open scenes, use a pyramid-like structure for the terrain's elevation
when possible. This provides the greatest culling opportunities compared to any
other terrain shape.

### Avoid moving OccluderInstance3D nodes during gameplay

This includes moving the parents of OccluderInstance3D nodes, as this will cause
the nodes themselves to move in global space, therefore requiring the BVH to be rebuilt.

Toggling an OccluderInstance3D's visibility (or one of its parents' visibility)
is not as expensive, as the update only needs to happen once (rather than
continuously).

For example, if you have a sliding or rotating door, you can make the
OccluderInstance3D node not be a child of the door itself (so that the occluder
never moves), but you can hide the OccluderInstance3D visibility once the door
starts opening. You can then reshow the OccluderInstance3D once the door is
fully closed.

If you absolutely have to move an OccluderInstance3D node during gameplay, use a
primitive Occluder3D shape for it instead of a complex baked shape.

### Use the simplest possible occluder shapes

If you notice low performance or stuttering in complex 3D scenes, it may mean
that the CPU is overloaded as a result of rendering detailed occluders.
Select the OccluderInstance3D node,
increase the Bake > Simplification property then bake occluders again.

Remember to keep the simplification value reasonable. Values that are too high
for the level's geometry may cause incorrect occlusion culling to occur, as in
My occludee is being culled when it shouldn't be.

If this still doesn't lead to low enough CPU usage,
you can try adjusting the Rendering > Occlusion Culling > BVH Build Quality
project setting and/or decreasing
Rendering > Occlusion Culling > Occlusion Rays Per Thread.
You'll need to enable the Advanced toggle in the Project Settings dialog to
see those settings.

## Troubleshooting

### My occludee isn't being culled when it should be

On the occluder side:

First, double-check that the Bake > Cull Mask property in the
OccluderInstance3D is set to allow baking the meshes you'd like. The visibility
layer of the MeshInstance3D nodes must be present within the cull mask for the
mesh to be included in the bake.

Also note that occluder baking only takes meshes with opaque materials into
account. Surfaces will transparent materials will not be included in the
bake, even if the texture applied on them is fully opaque.

Lastly, remember that MultiMeshInstance3D, GPUParticles3D, CPUParticles3D and CSG
nodes are not taken into account when baking occluders. As a workaround, you
can add OccluderInstance3D nodes for those manually.

On the occludee side:

Make sure Extra Cull Margin is set as low as possible (it should usually be
0.0), and that Ignore Occlusion Culling is disabled in the object's
GeometryInstance3D section.

Also, check the AABB's size (which is represented by an orange box when
selecting the node). This axis-aligned bounding box must be fully occluded by
the occluder shapes for the occludee to be hidden.

### My occludee is being culled when it shouldn't be

The most likely cause for this is that objects that were included in the
occluder bake have been moved after baking occluders. For instance, this can
occur when moving your level geometry around or rearranging its layout. To fix
this, select the OccluderInstance3D node and bake occluders again.

This can also happen because dynamic objects were included in the bake, even
though they shouldn't be. Use the
occlusion culling debug draw mode to look
for occluder shapes that shouldn't be present, then
adjust the bake cull mask accordingly.

The last possible cause for this is overly aggressive mesh simplification during
the occluder baking process. Select the OccluderInstance3D node,
decrease the Bake > Simplification property then bake occluders again.

As a last resort, you can enable the Ignore Occlusion Culling property on
the occludee. This will negate the performance improvements of occlusion culling
for that object, but it makes sense to do this for objects that will never be
culled (such as a first-person view model).
# Resolution scaling

## Why use resolution scaling?

With the ever-increasing rendering complexity of modern games, rendering at
native resolution isn't always viable anymore, especially on lower-end GPUs.

Resolution scaling is one of the most direct ways to influence the GPU
requirements of a scene. In scenes that are bottlenecked by the GPU (rather than
by the CPU), decreasing the resolution scale can improve performance
significantly. Resolution scaling is particularly important on mobile GPUs where
performance and power budgets are limited.

While resolution scaling is an important tool to have, remember that resolution
scaling is not intended to be a replacement for decreasing graphics settings on
lower-end hardware. Consider exposing both resolution scale and graphics
settings in your in-game menus.

See also

You can compare resolution scaling modes and factors in action using the
3D Antialiasing demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/antialiasing].

Note

Resolution scaling is currently not available for 2D rendering, but it can be
simulated using the viewport stretch mode. See Multiple resolutions
for more information.

## Resolution scaling options

In the advanced Project Settings' Rendering > Scaling 3D section, you can
find several options for 3D resolution scaling:

### Scaling mode

- Bilinear: Standard bilinear filtering (default). This is used as a fallback
when the current renderer doesn't support FSR 1.0 or FSR 2.2. Available in
all renderers.
- FSR 1.0: AMD FidelityFX Super Resolution 1.0 [https://gpuopen.com/fidelityfx-superresolution/].
Slower, but higher quality compared to bilinear scaling. On very slow GPUs,
the cost of FSR1 may be too expensive to be worth using it over bilinear
scaling. Only available when using the Forward+ renderer.
- FSR 2.2: AMD FidelityFX Super Resolution 2.2 (since Godot 4.2). Slowest,
but even higher quality compared to FSR1 and bilinear scaling. On slow GPUs,
the cost of FSR2 may be too expensive to be worth using it over bilinear
scaling or FSR1. To match FSR2 performance with FSR1, you need to use a lower
resolution scale factor. Only available when using the Forward+ renderer.

Here are comparison images between native resolution, bilinear scaling with 50%
resolution scale, FSR1, and FSR2 scaling with 50% resolution scale:

![../../_images/resolution_scaling_bilinear_0.5.png](../../_images/resolution_scaling_bilinear_0.5.png)

![../../_images/resolution_scaling_fsr1_0.5.png](../../_images/resolution_scaling_fsr1_0.5.png)

![../../_images/resolution_scaling_fsr2_0.5.png](../../_images/resolution_scaling_fsr2_0.5.png)

FSR1 upscaling works best when coupled with another form of antialiasing.
Temporal antialiasing (TAA) or multisample antialiasing (MSAA) should preferably
be used in this case, as FXAA does not add temporal information and introduces
more blurring to the image.

On the other hand, FSR2 provides its own temporal antialiasing. This means you
don't need to enable other antialiasing methods for the resulting image to look
smooth. The Use TAA project setting is ignored when FSR2 is used as the 3D
scaling method, since FSR2's temporal antialiasing takes priority.

Here's the same comparison, but with 4× MSAA enabled on all images:

![../../_images/resolution_scaling_bilinear_msaa_4x_0.5.png](../../_images/resolution_scaling_bilinear_msaa_4x_0.5.png)

![../../_images/resolution_scaling_fsr1_msaa_4x_0.5.png](../../_images/resolution_scaling_fsr1_msaa_4x_0.5.png)

![../../_images/resolution_scaling_fsr2_msaa_4x_0.5.png](../../_images/resolution_scaling_fsr2_msaa_4x_0.5.png)

Notice how the edge upscaling of FSR1 becomes much more convincing once 4×
MSAA is enabled. However, FSR2 doesn't benefit much from enabling MSAA since it
already performs temporal antialiasing.

### Rendering scale

The Rendering > Scaling 3D > Scale setting adjusts the resolution scale.
1.0 represents the full resolution scale, with the 3D rendering resolution
matching the 2D rendering resolution. Resolution scales below 1.0 can be
used to speed up rendering, at the cost of a blurrier final image and more aliasing.

The rendering scale can be adjusted at runtime by changing the scaling_3d_scale
property on a Viewport node.

Resolution scales above 1.0 can be used for supersample antialiasing
(SSAA). This will provide antialiasing at a very high performance cost, and is
not recommended for most use cases. See 3D antialiasing for more
information.

The tables below list common screen resolutions, the resulting 3D rendering
resolution and the number of megapixels that need to be rendered each frame
depending on the rendering scale option. Rows are sorted from fastest to slowest
in each table.

Note

The resolution scale is defined on a per-axis basis. For example, this
means that halving the resolution scale factor will reduce the number of
rendered megapixels per frame by a factor of 4, not 2. Therefore, very low
or very high resolution scale factors can have a greater performance impact
than expected.

1920×1080 (Full HD)

Resolution scale factor | 3D rendering resolution | Megapixels rendered per frame
0.50 | 960×540 | 0.52 MPix
0.67 | 1286×723 | 0.93 MPix
0.75 | 1440×810 | 1.17 MPix
0.85 | 1632×918 | 1.50 MPix
1.00 (native) | 1920×1080 | 2.07 MPix
1.33 (supersampling) | 2553×1436 | 3.67 MPix
1.50 (supersampling) | 2880×1620 | 4.67 MPix
2.00 (supersampling) | 3840×2160 | 8.29 MPix

2560×1440 (QHD)

Resolution scale factor | 3D rendering resolution | Megapixels rendered per frame
0.50 | 1280×720 | 0.92 MPix
0.67 | 1715×964 | 1.65 MPix
0.75 | 1920×1080 | 2.07 MPix
0.85 | 2176×1224 | 2.66 MPix
1.00 (native) | 2560×1440 | 3.69 MPix
1.33 (supersampling) | 3404×1915 | 6.52 MPix
1.50 (supersampling) | 3840×2160 | 8.29 MPix
2.00 (supersampling) | 5120×2880 | 14.75 MPix

3840×2160 (Ultra HD "4K")

Resolution scale factor | 3D rendering resolution | Megapixels rendered per frame
0.50 | 1920×1080 | 2.07 MPix
0.67 | 2572×1447 | 3.72 MPix
0.75 | 2880×1620 | 4.67 MPix
0.85 | 3264×1836 | 5.99 MPix
1.00 (native) | 3840×2160 | 8.29 MPix
1.33 (supersampling) | 5107×2872 | 14.67 MPix
1.50 (supersampling) | 5760×3240 | 18.66 MPix
2.00 (supersampling) | 7680×4320 | 33.18 MPix

### FSR Sharpness

This is only available in the Forward+ renderer, not the Mobile or Compatibility
renderers.

When using the FSR1 or FSR2 scaling modes, the sharpness can be controlled using the
Rendering > Scaling 3D > FSR Sharpness advanced project setting.

The intensity is inverted compared to most other sharpness sliders: lower
values will result in a sharper final image, while higher values will reduce
the impact of the sharpening filter. 0.0 is the sharpest, while 2.0 is
the least sharp. The default value of 0.2 provides a balance between
preserving the original image's sharpness and avoiding additional aliasing due
to oversharpening.

Note

If you wish to use sharpening when rendering at native resolution, Godot
currently doesn't allow using the sharpening component of FSR1 (RCAS)
independently from the upscaling component (EASU).

As a workaround, you can set the 3D rendering scale to 0.99, set the
scaling mode to FSR 1.0 then adjust FSR sharpness as needed. This allows
using FSR1 while rendering at a near-native resolution.

Alternatively, you can set the scaling mode to FSR 2.2 with the 3D
rendering scale set to 1.0 if you have enough GPU headroom. This also
provides high-quality temporal antialiasing. The FSR Sharpness setting
remains functional in this case.

### Mipmap bias

This is only available in the Forward+ and Mobile renderers, not the Compatibility
renderer.

Godot automatically uses a negative texture mipmap bias when the 3D resolution
scale is set below 1.0. This allows for better preservation of texture
detail at the cost of a grainy appearance on detailed textures.

The texture LOD bias currently affects both 2D and 3D rendering in the same way.
However, keep in mind it only has an effect on textures with mipmaps enabled.
Textures used in 2D don't have mipmaps enabled by default, which means only 3D
rendering is affected unless you enabled mipmaps on 2D textures in the Import
dock.

The formula used to determine the texture mipmap bias is:
log2f(min(scaling_3d_scale, 1.0)) + custom_texture_mipmap_bias

To counteract the blurriness added by some antialiasing methods, Godot also adds
a -0.25 offset when FXAA is enabled, and a -0.5 offset when TAA is
enabled. If both are enabled at the same time, a -0.75 offset is used. This
mipmap bias offset is applied before the resolution scaling offset, so it does
not change depending on resolution scale.

The texture LOD bias can manually be changed by adjusting the Rendering >
Textures > Default Filters > Texture Mipmap Bias advanced project setting. It
can also be changed at runtime on Viewports by
adjusting the texture_mipmap_bias property.

Warning

Adjusting the mipmap LOD bias manually can be useful in certain scenarios,
but this should be done carefully to prevent the final image from looking
grainy in motion.

Negative mipmap LOD bias can also decrease performance due to
higher-resolution mips having to be sampled further away. Recommended values
for a manual offset are between -0.5 and 0.0.

Positive mipmap LOD bias will make mipmapped textures appear blurrier than
intended. This may improve performance slightly, but is otherwise not
recommended as the loss in visual quality is usually not worth the
performance gain.

The example below shows an extreme case, with a mipmap LOD bias of -1.0 and
anisotropic filtering disabled to make the difference more noticeable:

![../../_images/resolution_scaling_texture_mipmap_bias_comparison.png](../../_images/resolution_scaling_texture_mipmap_bias_comparison.png)

## Troubleshooting

### Performance does not increase much when decreasing resolution scale

If performance doesn't increase much when decreasing resolution scale to a value
like 0.5, it likely means the performance bottleneck is elsewhere in your
scene. For example, your scene could have too many draw calls, causing a CPU
bottleneck to occur. Likewise, you may have too many graphics effects enabled
for your GPU to handle (such as SDFGI, SSAO or SSR).

See the Performance tutorials for more information.
# Variable rate shading

## What is variable rate shading?

In modern 3D rendering engines, shaders are much more complex compared to
before. The advent of physically-based rendering, real-time global illumination
and screen-space effects has increased the number of per-pixel shading that
must be performed to render each frame. Additionally, screen resolutions also
have increased a lot, with 1440p and 4K now being common target resolutions.
As a result, the total shading cost in scene rendering usually represents
a significant amount of the time taken to render each frame.

Variable rate shading (VRS) is a method of decreasing this shading cost by
reducing the resolution of per-pixel shading (also called fragment shading),
while keeping the original resolution for rendering geometry. This means geometry
edges remain as sharp as they would without VRS. VRS can be combined with any
3D antialiasing technique (MSAA, FXAA, TAA, SSAA).

VRS allows specifying the shading quality in a local manner, which makes it
possible to have certain parts of the viewport receive more detailed shading
than others. This is particularly useful in virtual reality (VR) to achieve
foveated rendering, where the center of the viewport is more detailed than the
edges.

Here's a scene rendered with rate shading disabled then enabled, using the
density map linked at the bottom of this page:

![Variable rate shading disabled in textured scene](../../_images/variable_rate_shading_textured_disabled.png)

Variable rate shading disabled in textured scene

![Variable rate shading enabled in textured scene (lower quality, but higher performance)](../../_images/variable_rate_shading_textured_enabled.png)

Variable rate shading enabled in textured scene (lower quality, but higher performance)

When used in scenes with low-frequency detail (such as scenes with a
stylized/low-poly aesthetic), it's possible to achieve similar performance gains,
but with less reduction in visual quality:

![Variable rate shading disabled in untextured scene](../../_images/variable_rate_shading_untextured_disabled.png)

Variable rate shading disabled in untextured scene

![Variable rate shading enabled in untextured scene (lower quality, but higher performance)](../../_images/variable_rate_shading_untextured_enabled.png)

Variable rate shading enabled in untextured scene (lower quality, but higher performance)

## Hardware support

Variable rate shading is only supported on specific GPUs:

Desktop:

- NVIDIA Turing and newer (including GTX 1600 series)
- AMD RDNA2 and newer (both integrated and dedicated GPUs – including Steam Deck)
- Intel Arc Alchemist and newer (dedicated GPUs only)

Intel integrated graphics do not support variable rate shading.
  - Intel integrated graphics do not support variable rate shading.

Mobile SoCs:

- Snapdragon 888 and newer
- MediaTek Dimensity 9000 and newer
- ARM Mali-G615 and newer

As of January 2023, Apple and Raspberry Pi GPUs do not support variable rate shading.

## Using variable rate shading in Godot

Note

Both Forward+ and Mobile renderers support variable rate
shading. VRS can be used in both pancake (non-XR) and XR display modes.

The Compatibility renderer does not support variable rate shading.
For XR, you can use foveation level
as an alternative.

In the advanced Project Settings, the Rendering > VRS section offers settings
to control variable rate shading on the root viewport:

- Mode: Controls the variable rate shading mode. Disabled disables
variable rate shading. Texture uses a manually authored texture to set
shading density (see the property below). XR automatically generates a
texture suited for foveated rendering in virtual/augmented reality.
- Texture: The texture to use to control shading density on the root
viewport. Only used if Mode is Texture.

For custom viewports, the VRS mode and texture must be set manually to the
Viewport node.

Note

On unsupported hardware, there is no visual difference when variable rate
shading is enabled. You can check whether hardware supports variable rate
shading by running the editor or project with the --verbose
command line argument.

### Creating a VRS density map

If using the Texture VRS mode, you must set a texture to be used as a
density map. Otherwise, no effect will be visible.

You can create your own VRS density map manually using an image editor, or
generate it using another method (e.g. on the CPU using the Image class, or on
the GPU using a shader). However, beware of performance implications when
generating a VRS image dynamically. If opting for dynamic generation, make sure
the VRS image generation process is fast enough to avoid outweighing the
performance gains from VRS.

The texture must follow these rules:

- The texture must use a lossless compression format so that colors can be
matched precisely.
- The following VRS densities are mapped to various colors, with brighter colors
representing a lower level of shading precision:

Density | Color | Comment
1×1 (highest detail) | rgb(0, 0, 0) - #000000 |
1×2 | rgb(0, 85, 0) - #005500 |
2×1 | rgb(85, 0, 0) - #550000 |
2×2 | rgb(85, 85, 0) - #555500 |
2×4 | rgb(85, 170, 0) - #55aa00 |
4×2 | rgb(170, 85, 0) - #aa5500 |
4×4 | rgb(170, 170, 0) - #aaaa00 |
4×8 | rgb(170, 255, 0) - #aaff00 | Not supported on most hardware.
8×4 | rgb(255, 170, 0) - #ffaa00 | Not supported on most hardware.
8×8 (lowest detail) | rgb(255, 255, 0) - #ffff00 | Not supported on most hardware.

For example, this VRS density texture provides the highest shading density in
the center of the viewport, and the lowest shading density in the corners:

![Example VRS density map texture, simulating foveated rendering](../../_images/variable_rate_shading_texture_example.png)

Example VRS density map texture, simulating foveated rendering

There are no size or aspect ratio requirements for the VRS density texture.
However, there is no benefit to using a VRS density map that is larger than the
viewport resolution divided by the GPU's tile size. The tile size is what
determines the smallest area of pixels where the shading density can be changed
separately from other tiles. On most GPUs, this tile size is 8×8 pixels. You can
view the tile size by running Godot with the --verbose command line
argument, as it's printed in the VRS debugging information.

Therefore, sticking to a relatively low resolution such as 256×256 (square) or
480×270 (16:9) is recommended. Depending on your use cases, a square texture may
be more suited compared to a texture that matches the most common viewport
aspect ratio in your project (such as 16:9).

Tip

When using variable rate shading, you can use a negative
texture mipmap LOD bias
to reduce blurriness in areas with reduced shading rate.

Note that the texture LOD bias is set globally, so this will also affect
areas of the viewport with full shading rate. Don't use values that are too
low, or textures will appear grainy.

### Performance comparison

To give an idea of how much VRS can improve performance in theory, here's a
performance comparison with the textured example scene shown at the top of this
page. The VRS density map example present on this page is used.

Results were captured on a GeForce RTX 4090 with the NVIDIA 525.60.11 driver.

Resolution | VRS disabled | VRS enabled | Performance improvement
1920×1080 (Full HD) | 2832 FPS | 3136 FPS | +10.7%
2560×1440 (QHD) | 2008 FPS | 2256 FPS | +12.3%
3840×2160 (4K) | 1236 FPS | 1436 FPS | +16.2%
7680×4320 (8K) | 384 FPS | 473 FPS | +23.1%

In terms of performance improvements, variable rate shading is more beneficial
at higher target resolutions. The reduction in visual quality is also less
noticeable at high resolutions.

Note

For non-VR games, you will probably have to use a less aggressive VRS texture
than what was used in this example. As a result, the effective performance
gains will be lower.
# Prototyping levels with CSG

CSG stands for Constructive Solid Geometry, and is a tool to combine basic
shapes or custom meshes to create more complex shapes. In 3D modeling software,
CSG is mostly known as "Boolean Operators".

Level prototyping is one of the main uses of CSG in Godot. This technique allows
users to create the most common shapes by combining primitives.
Interior environments can be created by using inverted primitives.

Note

The CSG nodes in Godot are mainly intended for prototyping. There is
no built-in support for UV mapping or editing 3D polygons (though
extruded 2D polygons can be used with the CSGPolygon3D node).

If you're looking for an easy to use level design tool for a project,
you may want to use FuncGodot [https://github.com/func-godot/func_godot_plugin]
or Cyclops Level Builder [https://github.com/blackears/cyclopsLevelBuilder]
instead.

See also

You can check how to use CSG nodes to build various shapes (such as stairs or roads) using the
Constructive Solid Geometry demo project [https://github.com/godotengine/godot-demo-projects/tree/master/3d/csg].

## Introduction to CSG nodes

Like other features of Godot, CSG is supported in the form of nodes. These are
the CSG nodes:

- CSGBox3D
- CSGCylinder3D (also supports cone)
- CSGSphere3D
- CSGTorus3D
- CSGPolygon3D
- CSGMesh3D
- CSGCombiner3D

![../../_images/csg_nodes.png](../../_images/csg_nodes.png)

![../../_images/csg_mesh.png](../../_images/csg_mesh.png)

### CSG tools features

Every CSG node supports 3 kinds of boolean operations:

- Union: Geometry of both primitives is merged, intersecting geometry
is removed.
- Intersection: Only intersecting geometry remains, the rest is removed.
- Subtraction: The second shape is subtracted from the first, leaving a dent
with its shape.

![../../_images/csg_operation_menu.png](../../_images/csg_operation_menu.png)

![../../_images/csg_operation.png](../../_images/csg_operation.png)

### CSGPolygon

The CSGPolygon3D node extrude along a Polygon drawn in
2D (in X, Y coordinates) in the following ways:

- Depth: Extruded back a given amount.
- Spin: Extruded while spinning around its origin.
- Path: Extruded along a Path node. This operation is commonly called
lofting.

![../../_images/csg_poly_mode.png](../../_images/csg_poly_mode.png)

![../../_images/csg_poly.png](../../_images/csg_poly.png)

Note

The Path mode must be provided with a Path3D
node to work. In the Path node, draw the path and the polygon in
CSGPolygon3D will extrude along the given path.

### Custom meshes

Custom meshes can be used for CSGMesh3D as long as the
mesh is manifold. The mesh can be modeled in other software and imported into
Godot. Multiple materials are supported.

For a mesh to be used as a CSG mesh, it is required to:

- be closed
- have each edge connect to only two faces
- have volume

And it is recommended to avoid:

- negative volume
- self-intersection
- interior faces

Godot uses the manifold [https://github.com/elalish/manifold] library to
implement CSG meshes. The technical definition of "manifold" used by Godot is
the following, adapted from that library's definition of "manifold" [https://github.com/elalish/manifold/wiki/Manifold-Library#manifoldness-definition]:

> Every edge of every triangle must contain the same two vertices (by index) as
> exactly one other triangle edge, and the start and end vertices must switch
> places between these two edges. The triangle vertices must appear in clockwise
> order when viewed from the outside of the Godot Engine manifold mesh.

![../../_images/csg_custom_mesh.png](../../_images/csg_custom_mesh.png)

#### Making an existing mesh manifold with Blender

If you have an existing mesh that is not already manifold, you can make it
manifold using Blender.

In Blender, install and enable the
3D Print Toolbox [https://extensions.blender.org/add-ons/print3d-toolbox/]
addon.

Select the mesh you want to make manifold. Open the sidebar by clicking on the arrow:

![../../_images/csg_manifold_step_1.png](../../_images/csg_manifold_step_1.png)

In the 3D Print tab, under Clean Up, click the Make Manifold button:

![../../_images/csg_manifold_step_2.png](../../_images/csg_manifold_step_2.png)

The mesh should now be manifold, and can be used as a custom mesh.

### CSGCombiner3D

The CSGCombiner3D node is an empty shape used for
organization. It will only combine children nodes.

### Processing order

Every CSG node will first process its children nodes and their operations:
union, intersection, or subtraction, in tree order, and apply them to itself one
after the other.

Note

In the interest of performance, make sure CSG geometry remains
relatively simple, as complex meshes can take a while to process.
If adding objects together (such as table and room objects), create
them as separate CSG trees. Forcing too many objects in a single tree
will eventually start affecting performance.
Only use binary operations where you actually need them.

## Prototyping a level

We will prototype a room to practice the use of CSG tools.

Tip

Working in Orthogonal projection gives a better view when combining
the CSG shapes.

Our level will contain these objects:

- a room,
- a bed,
- a lamp,
- a desk,
- a bookshelf.

Create a scene with a Node3D node as root node.

Tip

The default lighting of the environment doesn't provide clear shading
at some angles. Change the display mode using Display Overdraw in
the 3D viewport menu, or add a DirectionalLight node to help you see
clearly.

![../../_images/csg_overdraw.png](../../_images/csg_overdraw.png)

Create a CSGBox3D and name it room, enable Invert Faces and change the
dimensions of your room.

![../../_images/csg_room.png](../../_images/csg_room.png)

![../../_images/csg_room_invert.png](../../_images/csg_room_invert.png)

Next, create a CSGCombiner3D and name it desk.

A desk has one surface and 4 legs:

- Create 1 CSGBox3D children node in Union mode for the surface
and adjust the dimensions.
- Create 4 CSGBox3D children nodes in Union mode for the legs
and adjust the dimensions.

Adjust their placement to resemble a desk.

![../../_images/csg_desk.png](../../_images/csg_desk.png)

Note

CSG nodes inside a CSGCombiner3D will only process their operation
within the combiner. Therefore, CSGCombiner3Ds are used to organize
CSG nodes.

Create a CSGCombiner3D and name it bed.

Our bed consists of 3 parts: the bed, the mattress and a pillow. Create a CSGBox3D
and adjust its dimension for the bed. Create another CSGBox3D and adjust its
dimension for the mattress.

![../../_images/csg_bed_mat.png](../../_images/csg_bed_mat.png)

We will create another CSGCombiner3D named pillow as the child of  bed.
The scene tree should look like this:

![../../_images/csg_bed_tree.png](../../_images/csg_bed_tree.png)

We will combine 3 CSGSphere3D nodes in Union mode to form a pillow. Scale the
Y axis of the spheres and enable Smooth Faces.

![../../_images/csg_pillow_smooth.png](../../_images/csg_pillow_smooth.png)

Select the pillow node and switch the mode to Subtraction; the combined
spheres will cut a hole into the mattress.

![../../_images/csg_pillow_hole.png](../../_images/csg_pillow_hole.png)

Try to re-parent the pillow node to the root Node3D node; the hole will
disappear.

Note

This is to illustrate the effect of CSG processing order.
Since the root node is not a CSG node, the CSGCombiner3D nodes are
the end of the operations; this shows the use of CSGCombiner3D to
organize the CSG scene.

Undo the re-parent after observing the effect. The bed you've built should look
like this:

![../../_images/csg_bed.png](../../_images/csg_bed.png)

Create a CSGCombiner3D and name it lamp.

A lamp consists of 3 parts: the stand, the pole and the lampshade.
Create a CSGCylinder3D, enable the Cone option and make it the stand. Create
another CSGCylinder3D and adjust the dimensions to use it as a pole.

![../../_images/csg_lamp_pole_stand.png](../../_images/csg_lamp_pole_stand.png)

We will use a CSGPolygon3D for the lampshade. Use the Spin mode for the
CSGPolygon3D and draw a trapezoid [https://en.wikipedia.org/wiki/Trapezoid]
while in Front View (numeric keypad 1); this shape will extrude around the
origin and form the lampshade.

![../../_images/csg_lamp_spin.png](../../_images/csg_lamp_spin.png)

![../../_images/csg_lamp_polygon.png](../../_images/csg_lamp_polygon.png)

![../../_images/csg_lamp_extrude.png](../../_images/csg_lamp_extrude.png)

Adjust the placement of the 3 parts to make it look like a lamp.

![../../_images/csg_lamp.png](../../_images/csg_lamp.png)

Create a CSGCombiner3D and name it bookshelf.

We will use 3 CSGBox3D nodes for the bookshelf. Create a CSGBox3D and adjust its
dimensions; this will be the size of the bookshelf.

![../../_images/csg_shelf_big.png](../../_images/csg_shelf_big.png)

Duplicate the CSGBox3D and shorten the dimensions of each axis and change the mode
to Subtraction.

![../../_images/csg_shelf_subtract.png](../../_images/csg_shelf_subtract.png)

![../../_images/csg_shelf_subtract_menu.png](../../_images/csg_shelf_subtract_menu.png)

You've almost built a shelf. Create one more CSGBox3D for dividing the shelf into
two levels.

![../../_images/csg_shelf.png](../../_images/csg_shelf.png)

Position your furniture in your room as you like and your scene should look
this:

![../../_images/csg_room_result.png](../../_images/csg_room_result.png)

You've successfully prototyped a room level with the CSG tools in Godot.
CSG tools can be used for designing all kinds of levels, such as a maze
or a city; explore its limitations when designing your game.

## Using prototype textures

Godot's Standard Material 3D and ORM Material 3D supports triplanar mapping, which can be
used to automatically apply a texture to arbitrary objects without distortion.
This is handy when using CSG as Godot doesn't support editing UV maps on CSG
nodes yet. Triplanar mapping is relatively slow, which usually restricts its
usage to organic surfaces like terrain. Still, when prototyping, it can be used
to quickly apply textures to CSG-based levels.

Note

If you need some textures for prototyping, Kenney made a
set of CC0-licensed prototype textures [https://kenney.nl/assets/prototype-textures].

There are two ways to apply a material to a CSG node:

- Applying it to a CSGCombiner3D node as a material override
(Geometry > Material Override in the Inspector). This will affect its
children automatically, but will make it impossible to change the material in
individual children.
- Applying a material to individual nodes (Material in the Inspector). This
way, each CSG node can have its own appearance. Subtractive CSG nodes will
apply their material to the nodes they're "digging" into.

To apply triplanar mapping to a CSG node, select it, go to the Inspector, click
the [empty] text next to Material Override (or Material for
individual CSG nodes). Choose New StandardMaterial3D. Click the newly created
material's icon to edit it. Unfold the Albedo section and load a texture
into the Texture property. Now, unfold the Uv1 section and check
Triplanar. You can change the texture offset and scale on each axis by
playing with the Scale and Offset properties just above. Higher values
in the Scale property will cause the texture to repeat more often.

Tip

You can copy a StandardMaterial3D to reuse it across CSG nodes. To do so,
click the dropdown arrow next to a material property in the Inspector
and choose Copy. To paste it, select the node you'd like to apply
the material onto, click the dropdown arrow next to its material
property then choose Paste.

## Converting to MeshInstance3D

Since Godot 4.4, you can convert a CSG node and its children to a MeshInstance3D node.

This has several benefits:

- Bake lightmaps, since UV2 can be generated on a MeshInstance3D.
- Bake occlusion culling, since the occlusion culling bake process only takes MeshInstance3D into account.
- Faster loading times, since the CSG mesh no longer needs to be rebuilt when the scene loads.
- Better performance when updating the node's transform if using the mesh within another CSG node.

To convert a CSG node to a MeshInstance3D node, select it, then choose
CSG > Bake Mesh Instance in the toolbar. The MeshInstance3D node
will be created as a sibling. Note that the CSG node that was used for baking is not hidden
automatically, so remember to hide it to prevent its geometry from overlapping with the newly created
MeshInstance3D.

You can also create a trimesh collision shape using CSG > Bake Collision Shape.
The generated CollisionShape3D node must be a child of a StaticBody3D
or AnimatableBody3D node to be effective.

Tip

Remember to keep the original CSG node in the scene tree, so that you can
perform changes to the geometry later if needed. To make changes to the
geometry, remove the MeshInstance3D node and make the root CSG node visible
again.

## Exporting as glTF

It can be useful to block out a level using CSG, then export it as a 3d model, to
import into 3D modeling software. You can do this by selecting Scene > Export As... >
glTF 2.0 Scene.

![../../_images/export_as_gltf.png](../../_images/export_as_gltf.png)
# Using GridMaps

## Introduction

Gridmaps are a tool for creating 3D
game levels, similar to the way TileMap
works in 2D. You start with a predefined collection of 3D meshes (a
MeshLibrary) that can be placed on a grid,
as if you were building a level with an unlimited amount of Lego blocks.

Collisions and navigation can also be added to the meshes, just like you
would do with the tiles of a tilemap.

## Example project

To learn how GridMaps work, start by downloading the sample project:
gridmap_starter.zip [https://github.com/godotengine/godot-docs-project-starters/releases/download/latest-4.x/gridmap_starter.zip].

Unzip this project and add it to the Project Manager using the "Import"
button. You may get a popup saying that it needs to be converted to a newer Godot
version, click Convert project.godot.

## Creating a MeshLibrary

To begin, you need a MeshLibrary, which is a collection
of individual meshes that can be used in the gridmap. Open the "mesh_library_source.tscn"
scene to see an example of how to set up the mesh library.

![../../_images/gridmap_meshlibrary1.png](../../_images/gridmap_meshlibrary1.png)

As you can see, this scene has a Node3D node as its root, and
a number of MeshInstance3D node children.

If you don't need any physics in your scene, then you're done. However, in most
cases you'll want to assign collision bodies to the meshes.

## Collisions

You can manually assign a StaticBody3D and
CollisionShape3D to each mesh. Alternatively, you can use the "Mesh" menu
to automatically create the collision body based on the mesh data.

![../../_images/gridmap_create_body.png](../../_images/gridmap_create_body.png)

Note that a "Convex" collision body will work better for simple meshes. For more
complex shapes, select "Create Trimesh Static Body". Once each mesh has
a physics body and collision shape assigned, your mesh library is ready to
be used.

![../../_images/gridmap_mesh_scene.png](../../_images/gridmap_mesh_scene.png)

## Materials

Only the materials from within the meshes are used when generating the mesh
library. Materials set on the node will be ignored.

## NavigationMeshes

Like all mesh instances, MeshLibrary items can be assigned a NavigationMesh
resource, which can be created manually, or baked as described below.

To create the NavigationMesh from a MeshLibrary scene export, place a
NavigationRegion3D child node below the main MeshInstance3D for the GridMap
item. Add a valid NavigationMesh resource to the NavigationRegion3D and some source
geometry nodes below and bake the NavigationMesh.

Note

With small grid cells it is often necessary to reduce the NavigationMesh properties
for agent radius and region minimum size.

![../../_images/meshlibrary_scene.png](../../_images/meshlibrary_scene.png)

Nodes below the NavigationRegion3D are ignored for the MeshLibrary scene export, so
additional nodes can be added as source geometry just for baking the navmesh.

Warning

The baked cell size of the NavigationMesh must match the NavigationServer map cell
size to properly merge the navigation meshes of different grid cells.

## Lightmaps

It is possible to bake lightmaps onto a GridMap. Lightmap UV2 data will be reused
from meshes if already present. If UV2 data is not present, then it will be
automatically generated on bake with a lightmap texel size of 0.1 units.
To generate UV2 data with a different lightmap texel size, you can set the
global illumination mode in the Import dock to Static Lightmaps
and specify the texel size there. This option must be changed before the scene
is converted to a MeshLibrary, as changing it later on will not affect
the existing MeshLibrary data.

Aside from this peculiarity, the lightmap baking process is the same as for any other 3D scene.
See Using Lightmap global illumination for more information about lightmap baking.

## MeshLibrary format

To summarize the specific constraints of the MeshLibrary format, a MeshLibrary
scene has a Node3D as the root node, and several child nodes which will become
MeshLibrary items. Each child of the root node should:

- Be a MeshInstance3D, which will become the MeshLibrary item. Only
this visual mesh will be exported.
- Have a material, in the mesh's material slot, not the MeshInstance3D's
material slots.
- Have up to one StaticBody3D child, for collision. The
StaticBody3D should have one or more CollisionShape3D children.
- Have up to one NavigationRegion3D child, for navigation. The
NavigationRegion3D can have one or more additional MeshInstance3D
children, which can be baked for navigation, but won't be exported as a visual
mesh.

Only this specific format is recognized. Other node types placed as children
will not be recognized and exported. GridMap is not a general-purpose system for
placing nodes on a grid, but rather a specific, optimized system, designed to
place meshes with collisions and navigation.

## Exporting the MeshLibrary

To export the library, click on Scene > Export As... > MeshLibrary..., and save it
as a resource.

![../../_images/gridmap_export.png](../../_images/gridmap_export.png)

You can find an already exported MeshLibrary in the project named MeshLibrary.tres.

## Using GridMap

Create a new scene and add a GridMap node. Add the mesh library by dragging
the resource file from the FileSystem dock and dropping it in the Mesh Library
property in the Inspector.

![../../_images/gridmap_mesh_library_inspector.png](../../_images/gridmap_mesh_library_inspector.png)

### Inspector properties

The Physics Material setting allows you to override the physics material for
every mesh in the NavigationMesh.

Under Cells, the Size property should be set to the size of your meshes. You
can leave it at the default value for the demo. Uncheck the Center Y property.

The Collision options allow you to set the collision layer, collision mask, and
priority for the entire grid. For more information on how those work see the
Physics section.

Under Navigation is the "Bake Navigation" option. If enabled it creates a
navigation region for each cell that uses a mesh library item with a navigation
mesh.

If you click on the MeshLibrary itself in the inspector you can adjust settings for
individual meshes, such as their navigation mesh, navigation layers, or if the mesh
casts shadows.

![../../_images/gridmap_mesh_library_settings.png](../../_images/gridmap_mesh_library_settings.png)

### GridMap panel

At the bottom of the editor is the GridMap panel, which should have opened
automatically when you added the GridMap node.

![../../_images/gridmap_panel.png](../../_images/gridmap_panel.png)

From left to right in the toolbar:

- Transform: Adds a gizmo to the scene that allows you to change the
relative position and rotation of the gridmap in the scene.
- Selection: While active you can select an area in the viewport, click and drag
to select more than one space on the grid.
- Erase: While active, click in the viewport and delete meshes.
- Paint: While active, click in the viewport and add whatever mesh is currently
selected in the GridMap panel to the scene.
- Pick: While active, clicking on a gridmap mesh in the viewport will cause
it to be selected in the GridMap panel.
- Fill: Fill the area that has been selected in the viewport with whatever mesh
is selected in the GridMap bottom panel.
- Move: Move whatever mesh or meshes are currently selected in the viewport.
- Duplicate: Create a copy of whatever the selected mesh or meshes in the
GridMap are.
- Delete: Similar to erase, but for the entire selected area.
- Cursor Rotate X: While the paint tool is selected, this will rotate the mesh
that will be painted on the X-axis. This will also rotate selected areas if they
are being moved.
- Cursor Rotate Y: While the paint tool is selected, this will rotate the mesh
that will be painted on the Y-axis. This will also rotate selected areas if they
are being moved.
- Cursor Rotate Z: While the paint tool is selected, this will rotate the mesh
that will be painted on the Z-axis. This will also rotate selected areas if they
are being moved.
- Change Grid Floor: Adjusts what floor is currently being worked on. Can be
changed with the arrows, typing a value in the field, or Ctrl + Mouse wheel.
- Filter Meshes: Used to search for a specific mesh in the bottom panel.
- Zoom: Controls the zoom level on meshes in the bottom panel.
- Layout toggles: These two buttons toggle between different layouts for meshes
in the bottom panel.
- Tools dropdown: This button opens a dropdown menu with a few more options.

![../../_images/gridmap_dropdown.png](../../_images/gridmap_dropdown.png)

Clicking on Settings in that dropdown brings up a window that allows you to
change the Pick Distance, which is the maximum distance at which tiles can be placed
on a GridMap, relative to the camera position (in meters).

## Using GridMap in code

See GridMap for details on the node's methods and member variables.
# Third-person camera with spring arm

## Introduction

3D games will often have a third-person camera that follows and
rotates around something such as a player character or a vehicle.

In Godot, this can be done by setting a Camera3D as a child of a node.
However, if you try this without any extra steps, you'll notice that the camera clips through geometry and hides the scene.

This is where the SpringArm3D node comes in.

## What is a spring arm?

A spring arm has two main components that affect its behavior.

The "length" of the spring arm is how far from its global position to check for collisions:

![../../_images/spring_arm_position_length.png](../../_images/spring_arm_position_length.png)

The "shape" of the spring arm is what it uses to check for collisions. The spring arm will "sweep" this shape from its origin out towards its length.

![../../_images/spring_arm_shape.png](../../_images/spring_arm_shape.png)

The spring arm tries to keep all of its children at the end of its length. When the shape collides with something, the children are instead placed at or near that collision point:

![../../_images/spring_arm_children.png](../../_images/spring_arm_children.png)

## Spring arm with a camera

When a camera is placed as a child of a spring arm, a pyramid representing the camera will be used as the shape.

This pyramid represents the near plane of the camera:

![../../_images/spring_arm_camera_shape.png](../../_images/spring_arm_camera_shape.png)

Note

If the spring arm is given a specific shape, then that shape will always be used.

The camera's shape is only used if the camera is a direct child of the spring arm.

If no shape is provided and the camera is not a direct child, the spring arm will fall back to using a ray cast which is inaccurate for camera collisions and not recommended.

Every physics process frame, the spring arm will perform a motion cast to check if anything is collided with:

![../../_images/spring_arm_camera_motion_cast.png](../../_images/spring_arm_camera_motion_cast.png)

When the shape hits something, the camera will be placed at or near the collision point:

![../../_images/spring_arm_camera_collision.png](../../_images/spring_arm_camera_collision.png)

## Setting up the spring arm and camera

Let's add a spring arm camera setup to the platformer demo.

Note

You can download the Platformer 3D demo on GitHub [https://github.com/godotengine/godot-demo-projects/tree/master/3d/platformer] or using the Asset Library [https://godotengine.org/asset-library/asset/2748].

In general, for a third-person camera setup, you will have three nodes as children of the node that you're following:

- Node3D (the "pivot point" for the camera)

SpringArm3D

Camera3D

Open the player/player.tscn scene. Set these up as children of our player and give them unique names so we can find them in our script. Make sure to delete the existing camera node!

![../../_images/spring_arm_editor_setup.png](../../_images/spring_arm_editor_setup.png)

Let's move the pivot point up by 2 on the Y-axis so that it's not on the ground:

![../../_images/spring_arm_pivot_setup.png](../../_images/spring_arm_pivot_setup.png)

Give the spring arm a length of 3 so that it is placed behind the character:

![../../_images/spring_arm_length_setup.png](../../_images/spring_arm_length_setup.png)

Note

Leave the Shape of the spring arm as . This way, it will use the camera's pyramid shape.

If you want, you can also try other shapes - a sphere is a common choice since it slides smoothly along edges.

Update the top of player/player.gd to grab the camera and the pivot points by their unique names:

player/player.gd
```gdscript
# Comment out this existing camera line.
# @onready var _camera := $Target/Camera3D as Camera3D
@onready var _camera := %Camera3D as Camera3D
@onready var _camera_pivot := %CameraPivot as Node3D
```

Add an _unhandled_input function to check for camera movement and then rotate the pivot point accordingly:

player/player.gd
```gdscript
@export_range(0.0, 1.0) var mouse_sensitivity = 0.01
@export var tilt_limit = deg_to_rad(75)
func _unhandled_input(event: InputEvent) -> void:
    # Mouselook implemented using `screen_relative` for resolution-independent sensitivity.
    if event is InputEventMouseMotion:
        _camera_pivot.rotation.x -= event.screen_relative.y * mouse_sensitivity
        # Prevent the camera from rotating too far up or down.
        _camera_pivot.rotation.x = clampf(_camera_pivot.rotation.x, -tilt_limit, tilt_limit)
        _camera_pivot.rotation.y += -event.screen_relative.x * mouse_sensitivity
```

By rotating the pivot point, the spring arm will also be rotated and it will change where the camera is positioned.
Run the game and notice that mouse movement now rotates the camera around the character. If the camera moves into a wall, it collides with it.
# Animation

This section of the tutorial covers using the two animation nodes in Godot
and the animation editor.

- Introduction to the animation features
- Animation Track types
- Cutout animation
- 2D skeletons
- Using AnimationTree
- Playing videos
- Creating movies

See Importing 3D scenes for information on importing animations from a 3D model.
# Introduction to the animation features

The AnimationPlayer node allows you to create anything
from simple to complex animations.

In this guide you learn to:

- Work with the Animation Panel
- Animate any property of any node
- Create a simple animation

In Godot, you can animate anything available in the Inspector, such as
Node transforms, sprites, UI elements, particles, visibility and color
of materials, and so on. You can also modify values of script variables
and even call functions.

## Create an AnimationPlayer node

To use the animation tools we first have to create an
AnimationPlayer node.

The AnimationPlayer node type is the data container for your animations.
One AnimationPlayer node can hold multiple animations, which can
automatically transition to one another.

![The AnimationPlayer node](../../_images/animation_create_animationplayer.png)

The AnimationPlayer node

After you create an AnimationPlayer node, click on it to
open the Animation Panel at the bottom of the viewport.

![The animation panel position](../../_images/animation_animation_panel.png)

The animation panel position

The animation panel consists of four parts:

![The animation panel](../../_images/animation_animation_panel_overview.png)

The animation panel

- Animation controls (i.e. add, load, save, and delete animations)
- The tracks listing
- The timeline with keyframes
- The timeline and track controls, where you can zoom the timeline and
edit tracks, for example.

## Computer animation relies on keyframes

A keyframe defines the value of a property at a point in time.

Diamond shapes represent keyframes in the timeline. A line between two
keyframes indicates that the value doesn't change between them.

![Keyframes in Godot](../../_images/animation_keyframes.png)

Keyframes in Godot

You set values of a node's properties and create animation keyframes for them.
When the animation runs, the engine will interpolate the values between the
keyframes, resulting in them gradually changing over time.

![Two keyframes are all it takes to obtain a smooth motion](../../_images/animation_illustration.png)

Two keyframes are all it takes to obtain a smooth motion

The timeline defines how long the animation will take. You can insert keyframes
at various points, and change their timing.

![The timeline in the animation panel](../../_images/animation_timeline.png)

The timeline in the animation panel

Each line in the Animation Panel is an animation track that references a
Normal or Transform property of a node. Each track stores a path to
a node and its affected property. For example, the position track
in the illustration refers to the position property of the Sprite2D
node.

![Example of Normal animation tracks](../../_images/animation_normal_track.png)

Example of Normal animation tracks

Tip

![Play from beginning](../../_images/animation_play_from_beginning.png)

## Tutorial: Creating a simple animation

### Scene setup

For this tutorial, we'll create a Sprite node with an AnimationPlayer as
its child. We will animate the sprite to move between two points on the screen.

![Our scene setup](../../_images/animation_animation_player_tree.png)

Our scene setup

Warning

AnimationPlayer inherits from Node instead of Node2D or Node3D, which means
that the child nodes will not inherit the transform from the parent nodes
due to a bare Node being present in the hierarchy.

Therefore, it is not recommended to add nodes that have a 2D/3D transform
as a child of an AnimationPlayer node.

The sprite holds an image texture. For this tutorial, select the Sprite2D node,
click Texture in the Inspector, and then click Load. Select the default Godot
icon for the sprite's texture.

### Adding an animation

![Add Animation](../../_images/animation_add.png)

![Add a new animation](../../_images/animation_create_new_animation.png)

Add a new animation

### Managing animation libraries

For reusability, the animation is registered in a list in the animation library resource. If you add an animation to AnimationPlayer without specifying any particular settings, the animation will be registered in the [Global] animation library that AnimationPlayer has by default.

![Manage animations](../../_images/animation_library.png)

Manage animations

If there are multiple animation libraries and you try to add an animation, a dialog box will appear with options.

![Add a new animation with library option](../../_images/animation_library_dialog.png)

Add a new animation with library option

### Adding a track

To add a new track for our sprite, select it and take a look at the
toolbar:

![Convenience buttons](../../_images/animation_convenience_buttons.png)

Convenience buttons

These switches and buttons allow you to add keyframes for the selected
node's location, rotation, and scale. Since we are only animating the sprite's
position, make sure that only the location switch is selected. The selected
switches are blue.

Click on the key button to create the first keyframe. Since we don't have a
track set up for the Position property yet, Godot will offer to
create it for us. Click Create.

Godot will create a new track and insert our first keyframe at the beginning of
the timeline:

![The sprite track](../../_images/animation_track.png)

The sprite track

### The second keyframe

We need to set our sprite's end location and how long it will take for it to get there.

Let's say we want it to take two seconds to move between the points. By
default, the animation is set to last only one second, so change the animation
length to 2 in the controls on the right side of the animation panel's timeline
header.

![Animation length](../../_images/animation_set_length.png)

Animation length

Now, move the sprite right, to its final position. You can use the Move tool in the
toolbar or set the Position's X value in the Inspector.

Click on the timeline header near the two-second mark in the animation panel
and then click the key button in the toolbar to create the second keyframe.

### Run the animation

![Play from beginning](../../_images/animation_play_from_beginning.png)

Yay! Our animation runs:

![The animation](../../_images/animation_simple.gif)

The animation

### Autoplay on load

You can make it so an animation plays automatically when the AnimationPlayer nodes
scene starts, or joins another scene. To do this click the "Autoplay on load"
button in the animation editor, it's right next to the edit button.

![../../_images/autoplay_on_load.png](../../_images/autoplay_on_load.png)

The icon for it will also appear in front of the name of the animation, so you can
easily identify which one is the autoplay animation.

### Back and forth

Godot has an interesting feature that we can use in animations. When Animation
Looping is set but there's no keyframe specified at the end of the animation,
the first keyframe is also the last.

This means we can extend the animation length to four seconds now, and Godot
will also calculate the frames from the last keyframe to the first, moving
our sprite back and forth.

![Animation loop](../../_images/animation_loop.png)

Animation loop

You can change this behavior by changing the track's loop mode. This is covered
in the next chapter.

### Track settings

Each property track has a settings panel at the end, where you can set its update
mode, track interpolation, and loop mode.

![Track settings](../../_images/animation_track_settings.png)

Track settings

The update mode of a track tells Godot when to update the property
values. This can be:

- Continuous: Update the property on each frame
- Discrete: Only update the property on keyframes
- Capture: if the first keyframe's time is greater than 0.0, the
current value of the property will be remembered and
will be blended with the first animation key. For example, you
could use the Capture mode to move a node that's located anywhere
to a specific location.

![Track mode](../../_images/animation_track_rate.png)

Track mode

You will usually use "Continuous" mode. The other types are used to
script complex animations.

Track interpolation tells Godot how to calculate the frame values between
keyframes. These interpolation modes are supported:

- Nearest: Set the nearest keyframe value
- Linear: Set the value based on a linear function calculation between
the two keyframes
- Cubic: Set the value based on a cubic function calculation between
the two keyframes
- Linear Angle (Only appears in rotation property): Linear mode with shortest path rotation
- Cubic Angle (Only appears in rotation property): Cubic mode with shortest path rotation

![Track interpolation](../../_images/animation_track_interpolation.png)

Track interpolation

With Cubic interpolation, animation is slower at keyframes and faster between
them, which leads to more natural movement. Cubic interpolation is commonly
used for character animation. Linear interpolation animates changes at a fixed
pace, resulting in a more robotic effect.

Godot supports two loop modes, which affect the animation when it's set to
loop:

![Loop modes](../../_images/animation_track_loop_modes.png)

Loop modes

- Clamp loop interpolation: When this is selected, the animation stops
after the last keyframe for this track. When the first keyframe is
reached again, the animation will reset to its values.
- Wrap loop interpolation: When this is selected, Godot calculates the
animation after the last keyframe to reach the values of the first
keyframe again.

## Keyframes for other properties

Godot's animation system isn't restricted to position, rotation, and scale.
You can animate any property.

If you select your sprite while the animation panel is visible, Godot will
display a small keyframe button in the Inspector for each of the sprite's
properties. Click on one of these buttons to add a track and keyframe to
the current animation.

![Keyframes for other properties](../../_images/animation_properties_keyframe.png)

Keyframes for other properties

## Edit keyframes

You can click on a keyframe in the animation timeline to display and
edit its value in the Inspector.

![Keyframe editor editing a key](../../_images/animation_keyframe_editor_key.png)

Keyframe editor editing a key

You can also edit the easing value for a keyframe here by clicking and dragging
its easing curve. This tells Godot how to interpolate the animated property when it
reaches this keyframe.

You can tweak your animations this way until the movement "looks right."

## Using RESET tracks

You can set up a special RESET animation to contain the "default pose".
This is used to ensure that the default pose is restored when you save
the scene and open it again in the editor.

For existing tracks, you can add an animation called "RESET" (case-sensitive),
then add tracks for each property that you want to reset.
The only keyframe should be at time 0, and give it the desired default value
for each track.

If AnimationPlayer's Reset On Save property is set to true,
the scene will be saved with the effects of the reset animation applied
(as if it had been seeked to time 0.0).
This only affects the saved file – the property tracks in the editor stay
where they were.

If you want to reset the tracks in the editor, select the AnimationPlayer node,
open the Animation bottom panel then choose Apply Reset in the
animation editor's Edit dropdown menu.

When using the keyframe icon next to a property in the inspector the editor will
ask you to automatically create a RESET track.

Note

RESET tracks are also used as reference values for blending. See also For better blending.

## Onion Skinning

Godot's animation editor allows you use onion skinning while creating an
animation. To turn this feature on click on the onion icon in the top right
of the animation editor. Now there will be transparent red copies of what
is being animated in its previous positions in the animation.

![../../_images/onion_skin.png](../../_images/onion_skin.png)

The three dots button next to the onion skinning button opens a dropdown
menu that lets you adjust how it works, including the ability to use
onion skinning for future frames.

## Animation Markers

Animation markers can be used to play a specific part of an animation rather than
the whole thing. Here is a use case example, there's an animation file that has a
character doing two distinct actions, and the project requires the whole animation,
as well as both actions individually. Instead of making two additional animations,
markers can be placed on the timeline, and both actions can now be played
individually.

To add a marker to an animation right click the space above the timeline and select
Insert Marker....

![../../_images/animation_marker_click_area.png](../../_images/animation_marker_click_area.png)

All markers require a unique name within the animation. You can also set the color
of the markers for improved organization.

To play the part of the animation between two markers use the play_section_with_markers()
and play_section_with_markers_backwards()
methods. If no start marker is specified then the beginning of the animation is
used, and if no end marker is specified, then the end of the animation is used.

If the end marker is after the end of the animation then the AnimationPlayer will
clamp the end of the section so it does not go past the end of the animation.

To preview the animation between two markers use Shift + Click to
select the markers. When two are selected the space between them should be
highlighted in red.

![../../_images/animation_marker_selected.png](../../_images/animation_marker_selected.png)

Now all of the play animation buttons will act as if the selected
area is the whole animation. Play Animation from Start will treat the first
marker as the start of the animation, Play Animation Backwards from End
will treat the second marker as the end, and so on.
