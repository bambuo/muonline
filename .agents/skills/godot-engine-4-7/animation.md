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
# Animation Track types

This page gives an overview of the track types available for Godot's animation
player node on top of the default property tracks.

See also

We assume you already read Introduction to the animation features, which covers
the basics, including property tracks.

![../../_images/track_types.png](../../_images/track_types.png)

## Property Track

The most basic track type. See Introduction to the animation features.

## Position 3D / Rotation 3D / Scale 3D Track

These 3D transform tracks control the location, rotation, and scale of a 3D object.
They make it easier to animate a 3D object's transform compared to using regular
property tracks.

It is designed for animations imported from external 3D models and can reduce resource capacity through compression.

## Blend Shape Track

A blend shape track is optimized for animating blend shape in MeshInstance3D.

It is designed for animations imported from external 3D models and can reduce resource capacity through compression.

## Call Method Track

A call method track allow you to call a function at a precise time from within an
animation. For example, you can call queue_free() to delete a node at the
end of a death animation.

Note

The events placed on the call method track are not executed when the animation is previewed in the editor for safety.

To create such a track in the editor, click "Add Track -> Call Method Track." Then, a window
opens and lets you select the node to associate with the track. To call one of
the node's methods, right-click the timeline and select "Insert Key". A window
opens with a list of available methods. Double-click one to finish creating the
keyframe.

![../../_images/node_methods.png](../../_images/node_methods.png)

To change the method call or its arguments, click on the key and head to the
inspector dock. There, you can change the method to call. If you expand the
"Args" section, you will see a list of arguments you can edit.

![../../_images/node_method_args.png](../../_images/node_method_args.png)

To create such a track through code, pass a dictionary that contains the target method's name
and parameters as the Variant for key in Animation.track_insert_key(). The keys and
their expected values are as follows:

Key | Value
"method" | The name of the method as a String
"args" | The arguments to pass to the function as an Array

```
# Create a call method track.
func create_method_animation_track():
    # Get or create the animation the target method will be called from.
    var animation = $AnimationPlayer.get_animation("idle")
    # Get or create the target method's animation track.
    var track_index = animation.add_track(Animation.TYPE_METHOD)
    # Make the arguments for the target method jump().
    var jump_velocity = -400.0
    var multiplier = randf_range(.8, 1.2)
    # Get or create a dictionary with the target method's name and arguments.
    var method_dictionary = {
        "method": "jump",
        "args": [jump_velocity, multiplier],
    }
    # Set scene-tree path to node with target method.
    animation.track_set_path(track_index, ".")
    # Add the dictionary as the animation method track's key.
    animation.track_insert_key(track_index, 0.6, method_dictionary, 0)
# The target method that will be called from the animation.
func jump(jump_velocity, multiplier):
    velocity.y = jump_velocity * multiplier
```

```
// Create a call method track.
public void CreateAnimationTrack()
{
    // Get reference to the AnimationPlayer.
    var animationPlayer = GetNode("AnimationPlayer");
    // Get or create the animation the target method will be called from.
    var animation = animationPlayer.GetAnimation("idle");
    // Get or create the target method's animation track.
    var trackIndex = animation.AddTrack(Animation.TrackType.Method);
    // Make the arguments for the target method Jump().
    var jumpVelocity = -400.0;
    var multiplier = GD.RandRange(.8, 1.2);
    // Get or create a dictionary with the target method's name and arguments.
    var methodDictionary = new Godot.Collections.Dictionary
    {
        { "method", MethodName.Jump },
        { "args", new Godot.Collections.Array { jumpVelocity, multiplier } }
    };
    // Set scene-tree path to node with target method.
    animation.TrackSetPath(trackIndex, ".");
    // Add the dictionary as the animation method track's key.
    animation.TrackInsertKey(trackIndex, 0.6, methodDictionary, 0);
}
// The target method that will be called from the animation.
private void Jump(float jumpVelocity, float multiplier)
{
    Velocity = new Vector2(Velocity.X, jumpVelocity * multiplier);
}
```

## Bezier Curve Track

A bezier curve track is similar to a property track, except it allows you to
animate a property's value using a bezier curve.

Note

Bezier curve track and property track cannot be blended in AnimationPlayer and AnimationTree.

To create one, click "Add Track -> Bezier Curve Track". As with property tracks,
you need to select a node and a property to animate. To open the bezier curve
editor, click the curve icon to the right of the animation track.

![../../_images/bezier_curve_icon.png](../../_images/bezier_curve_icon.png)

In the editor, keys are represented by filled diamonds and the outlined
diamonds connected to them by a line control curve's shape.

Tip

For better precision while manually working with curves, you might want to alter
the zoom levels of the editor. The slider on the bottom right of the editor can be used to
zoom in and out on the time axis, you can also do that with Ctrl + Shift + Mouse wheel.
Using Ctrl + Alt + Mouse wheel will zoom in and out on the Y axis

![../../_images/bezier_curves.png](../../_images/bezier_curves.png)

While a keyframe is selected (not the handle), in the right click panel of the
editor, you can select the handle mode:

- Free: Allows you to orient a manipulator in any direction without affecting the
other's position.
- Linear: Does not allow rotation of the manipulator and draws a linear graph.
- Balanced: Makes it so manipulators rotate together, but the distance between
the key and a manipulator is not mirrored.
- Mirrored: Makes the position of one manipulator perfectly mirror the other,
including their distance to the key.

![../../_images/manipulator_modes.png](../../_images/manipulator_modes.png)

## Audio Playback Track

If you want to create an animation with audio, you need to create an audio
playback track. To create one, your scene must have either an AudioStreamPlayer,
AudioStreamPlayer2D, or AudioStreamPlayer3D node. When creating the track, you
must select one of those nodes.

To play a sound in your animation, drag and drop an audio file from the file
system dock onto the animation track. You should see the waveform of your audio
file in the track.

![../../_images/audio_track.png](../../_images/audio_track.png)

To remove a sound from the animation, you can right-click it and select "Delete
Key(s)" or click on it and press the Del key.

The blend mode allows you to choose whether or not to adjust the audio volume when blending in the AnimationTree.

![../../_images/blend_mode.png](../../_images/blend_mode.png)

## Animation Playback Track

Animation playback tracks allow you to sequence the animations of other
animation player nodes in a scene. For example, you can use it to animate
several characters in a cut-scene.

To create an animation playback track, select "New Track -> Animation Playback
Track."

Then, select the animation player you want to associate with the track.

To add an animation to the track, right-click on it and insert a key. Select the
key you just created to select an animation in the inspector dock.

![../../_images/animation_player_animation.png](../../_images/animation_player_animation.png)

If an animation is already playing and you want to stop it early, you can create
a key and have it set to [STOP] in the inspector.

Note

If you instanced a scene that contains an animation player into your
scene, you need to enable "Editable Children" in the scene tree to
access its animation player. Also, an animation player cannot
reference itself.
# Cutout animation

## What is it?

Traditionally, cutout animation [https://en.wikipedia.org/wiki/Cutout_animation]
is a type of stop motion animation [https://en.wikipedia.org/wiki/Stop_motion]
in which pieces of paper (or other thin material) are cut into special shapes
and arranged in two-dimensional representations of characters and objects.
Characters' bodies are usually made out of several pieces. The pieces are
arranged and photographed once for each frame of the film. The animator moves
and rotates the parts in small increments between each shot to create the
illusion of movement when the images are played back quickly in sequence.

Simulations of cutout animation can now be created using software as seen in
South Park [https://en.wikipedia.org/wiki/South_Park] and Jake and the Never
Land Pirates [https://en.wikipedia.org/wiki/Jake_and_the_Never_Land_Pirates].

In video games, this technique has also become popular. Examples of
this are Paper Mario [https://en.wikipedia.org/wiki/Super_Paper_Mario] or
Rayman Origins [https://en.wikipedia.org/wiki/Rayman_Origins] .

## Cutout animation in Godot

Godot provides tools for working with cutout rigs, and is ideal for the workflow:

- The animation system is fully integrated with the engine: This
means animations can control much more than just motion of objects. Textures,
sprite sizes, pivots, opacity, color modulation, and more, can all be animated
and blended.
- Combine animation styles: AnimatedSprite2D allows traditional cel animation
to be used alongside cutout animation. In cel animation different animation
frames use entirely different drawings rather than the same pieces positioned
differently. In an otherwise cutout-based animation, cel animation can be used
selectively for complex parts such as hands, feet, changing facial expressions,
etc.
- Custom Shaped Elements: Custom shapes can be created with
Polygon2D
allowing UV animation, deformations, etc.
- Particle Systems: A cutout animation rig can be combined with particle
systems. This can be useful for magic effects, jetpacks, etc.
- Custom Colliders: Set colliders and influence areas in different
parts of the skeletons, great for bosses and fighting games.
- Animation Tree: Allows complex combinations and blending between
several animations, the same way it works in 3D.

And much more!

## Making of GBot

For this tutorial, we will use as demo content the pieces of the
GBot [https://www.youtube.com/watch?v=S13FrWuBMx4&list=UUckpus81gNin1aV8WSffRKw]
character, created by Andreas Esau.

![../../_images/tuto_cutout_walk.gif](../../_images/tuto_cutout_walk.gif)

Get your assets:
cutout_animation_assets.zip [https://github.com/godotengine/godot-docs-project-starters/releases/download/latest-4.x/cutout_animation_assets.zip].

## Setting up the rig

Create an empty Node2D as root of the scene, we will work under it:

![../../_images/tuto_cutout1.png](../../_images/tuto_cutout1.png)

The first node of the model is the hip.
Generally, both in 2D and 3D, the hip is the root of the skeleton. This
makes it easier to animate:

![../../_images/tuto_cutout2.png](../../_images/tuto_cutout2.png)

Next will be the torso. The torso needs to be a child of the hip, so
create a child sprite and load the torso texture, later accommodate it properly:

![../../_images/tuto_cutout3.png](../../_images/tuto_cutout3.png)

This looks good. Let's see if our hierarchy works as a skeleton by
rotating the torso. We can do this be pressing E to enter rotate mode,
and dragging with the left mouse button. To exit rotate mode hit ESC.

![../../_images/tutovec_torso1.gif](../../_images/tutovec_torso1.gif)

The rotation pivot is wrong and needs to be adjusted.

This small cross in the middle of the Sprite2D is
the rotation pivot:

![../../_images/tuto_cutout4.png](../../_images/tuto_cutout4.png)

## Adjusting the pivot

The pivot can be adjusted by changing the offset property in the
Sprite2D:

![../../_images/tuto_cutout5.png](../../_images/tuto_cutout5.png)

The pivot can also be adjusted visually. While hovering over the
desired pivot point,  press V to move the pivot there for the
selected Sprite2D. There is also a tool in the tool bar that has a
similar function.

![../../_images/tutovec_torso2.gif](../../_images/tutovec_torso2.gif)

Continue adding body pieces, starting with the
right arm. Make sure to put each sprite in its correct place in the hierarchy,
so its rotations and translations are relative to its parent:

![../../_images/tuto_cutout6.png](../../_images/tuto_cutout6.png)

With the left arm there's a problem. In 2D, child nodes appear in front of
their parents:

![../../_images/tuto_cutout7.png](../../_images/tuto_cutout7.png)

We want the left arm to appear behind
the hip and the torso. We could move the left arm nodes behind the hip (above
the hip node in the scene hierarchy), but then the left arm is no longer in its
proper place in the hierarchy. This means it wouldn't be affected by the movement
of the torso. We'll fix this problem with RemoteTransform2D nodes.

Note

You can also fix depth ordering problems by adjusting the Z property
of any node inheriting from Node2D.

## RemoteTransform2D node

The RemoteTransform2D node transforms nodes
somewhere else in the hierarchy. This node applies its own transform (including
any transformation it inherits from its parents) to the remote node it targets.

This allows us to correct the visibility order of our elements, independently of
the locations of those parts in the cutout hierarchy.

Create a RemoteTransform2D node as a child of the torso. Call it remote_arm_l.
Create another RemoteTransform2D node inside the first and call it remote_hand_l.
Use the Remote Path property of the two new nodes to target the arm_l and
hand_l sprites respectively:

![../../_images/tuto_cutout9.png](../../_images/tuto_cutout9.png)

Moving the RemoteTransform2D nodes now moves the sprites. So we can create
animations by adjusting the RemoteTransform2D transforms:

![../../_images/tutovec_torso4.gif](../../_images/tutovec_torso4.gif)

## Completing the skeleton

Complete the skeleton by following the same steps for the rest of the
parts. The resulting scene should look similar to this:

![../../_images/tuto_cutout10.png](../../_images/tuto_cutout10.png)

The resulting rig will be easy to animate. By selecting the nodes and
rotating them you can animate forward kinematics (FK) efficiently.

For simple objects and rigs this is fine, but there are limitations:

- Selecting sprites in the main viewport can become difficult in complex rigs.
The scene tree ends up being used to select parts instead, which can be slower.
- Inverse Kinematics (IK) is useful for animating extremities like hands and
feet, and can't be used with our rig in its current state.

To solve these problems we'll use Godot's skeletons.

## Skeletons

In Godot there is a helper to create "bones" between nodes. The bone-linked
nodes are called skeletons.

As an example, let's turn the right arm into a skeleton. To create
a skeleton, a chain of nodes must be selected from top to bottom:

![../../_images/tuto_cutout11.png](../../_images/tuto_cutout11.png)

Then, click on the Skeleton menu and select Make Bones.

![../../_images/tuto_cutout12.png](../../_images/tuto_cutout12.png)

This will add bones covering the arm, but the result may be surprising.

![../../_images/tuto_cutout13.png](../../_images/tuto_cutout13.png)

Why does the hand lack a bone? In Godot, a bone connects a
node with its parent. And there's currently no child of the hand node.
With this knowledge let's try again.

The first step is creating an endpoint node. Any kind of node will do,
but Marker2D is preferred because it's
visible in the editor. The endpoint node will ensure that the last bone
has orientation.

![../../_images/tuto_cutout14.png](../../_images/tuto_cutout14.png)

Now select the whole chain, from the endpoint to the arm and create
bones:

![../../_images/tuto_cutout15.png](../../_images/tuto_cutout15.png)

The result resembles a skeleton a lot more, and now the arm and forearm
can be selected and animated.

Create endpoints for all important extremities. Generate bones for all
articulable parts of the cutout, with the hip as the ultimate connection
between all of them.

You may notice that an extra bone is created when connecting the hip and torso.
Godot has connected the hip node to the scene root with a bone, and we don't
want that. To fix this, select the root and hip node, open the Skeleton menu,
click clear bones.

![../../_images/tuto_cutout15_2.png](../../_images/tuto_cutout15_2.png)

Your final skeleton should look something like this:

![../../_images/tuto_cutout16.png](../../_images/tuto_cutout16.png)

You might have noticed a second set of endpoints in the hands. This will make
sense soon.

Now that the whole figure is rigged, the next step is setting up the IK
chains. IK chains allow for more natural control of extremities.

## IK chains

IK stands for inverse kinematics. It's a convenient technique for animating the
position of hands, feet and other extremities of rigs like the one we've made.
Imagine you want to pose a character's foot in a specific position on the ground.
Without IK chains, each motion of the foot would require rotating and positioning
several other bones (the shin and the thigh at least). This would be quite
complex and lead to imprecise results. IK allows us to move the foot directly
while the shin and thigh self-adjust.

Note

IK chains in Godot currently work in the editor only, not
at runtime. They are intended to ease the process of setting keyframes, and are
not currently useful for techniques like procedural animation.

To create an IK chain, select a chain of bones from endpoint to
the base for the chain. For example, to create an IK chain for the right
leg, select the following:

![../../_images/tuto_cutout17.png](../../_images/tuto_cutout17.png)

Then enable this chain for IK. Go to Edit > Make IK Chain.

![../../_images/tuto_cutout18.png](../../_images/tuto_cutout18.png)

As a result, the base of the chain will turn Yellow.

![../../_images/tuto_cutout19.png](../../_images/tuto_cutout19.png)

Once the IK chain is set up, grab any child or grand-child of the base of the
chain (e.g. a foot), and move it. You'll see the rest of the chain adjust as you
adjust its position.

![../../_images/tutovec_torso5.gif](../../_images/tutovec_torso5.gif)

## Animation tips

The following section will be a collection of tips for creating animation for
your cutout rigs. For more information on how the animation system in Godot
works, see Introduction to the animation features.

### Setting keyframes and excluding properties

Special contextual elements appear in the top toolbar when the animation editor
window is open:

![../../_images/tuto_cutout20.png](../../_images/tuto_cutout20.png)

The key button inserts location, rotation, and scale keyframes for the
selected objects or bones at the current playhead position.

The "loc", "rot", and "scl" toggle buttons to the left of the key button modify
its function, allowing you to specify which of the three properties keyframes
will be created for.

Here's an illustration of how this can be useful: Imagine you have a node which
already has two keyframes animating its scale only. You want to add an
overlapping rotation movement to the same node. The rotation movement should
begin and end at different times from the scale change that's already set up.
You can use the toggle buttons to have only rotation information added when you
add a new keyframe. This way, you can avoid adding unwanted scale keyframes
which would disrupt the existing scale animation.

## Creating a rest pose

Think of a rest pose as a default pose that your cutout rig should be set to
when no other pose is active in your game. Create a rest pose as follows:

1. Make sure the rig parts are positioned in what looks like a "resting"
arrangement.

1. Create a new animation, rename it "rest".
2. Select all nodes in your rig (box selection should work fine).

4. Make sure the "loc", "rot", and "scl" toggle buttons are all active in the
toolbar.

5. Press the key button. Keys will be inserted for all selected parts storing
their current arrangement. This pose can now be recalled when necessary in
your game by playing the "rest" animation you've created.

![../../_images/tuto_cutout21.png](../../_images/tuto_cutout21.png)

## Modifying rotation only

When animating a cutout rig, often it's only the rotation of the nodes that
needs to change.
Location and scale are rarely used.

So when inserting keys, you might find it convenient to have only the "rot"
toggle active most of the time:

![../../_images/tuto_cutout22.png](../../_images/tuto_cutout22.png)

This will avoid the creation of unwanted animation tracks for position
and scale.

## Keyframing IK chains

When editing IK chains, it's not necessary to select the whole chain to
add keyframes. Selecting the endpoint of the chain and inserting a
keyframe will automatically insert keyframes for all other parts of the chain too.

## Visually move a sprite behind its parent

Sometimes it is necessary to have a node change its visual depth relative to
its parent node during an animation. Think of a character facing the camera,
who pulls something out from behind his back and holds it out in front of him.
During this animation the whole arm and the object in his hand would need to
change their visual depth relative to the body of the character.

To help with this there's a keyframable "Behind Parent" property on all
Node2D-inheriting nodes. When planning your rig, think about the movements it
will need to perform and give some thought to how you'll use "Behind Parent"
and/or RemoteTransform2D nodes. They provide overlapping functionality.

![../../_images/tuto_cutout23.png](../../_images/tuto_cutout23.png)

## Setting easing curves for multiple keys

To apply the same easing curve to multiple keyframes at once:

1. Select the relevant keys.
2. Click on the pencil icon in the bottom right of the animation panel. This
will open the transition editor.
3. In the transition editor, click on the desired curve to apply it.

![../../_images/tuto_cutout24.png](../../_images/tuto_cutout24.png)

## 2D Skeletal deform

Skeletal deform can be used to augment a cutout rig, allowing single pieces to
deform organically (e.g. antennae that wobble as an insect character walks).

This process is described in a separate tutorial.
# 2D skeletons

## Introduction

When working with 3D, skeletal deforms are common for characters and creatures
and most 3D modeling applications support it. For 2D, as this function is not
used as often, it's difficult to find mainstream software aimed for this.

One option is to create animations in third-party software such as Spine or
Dragonbones. This functionality is also supported built-in.

Why would you want to do skeletal animations directly in Godot? The answer is
that there are many advantages to it:

- Better integration with the engine, so less hassle importing and editing from
an external tool.
- Ability to control particle systems, shaders, sounds, call scripts, colors,
transparency, etc. in animations.
- The built-in skeletal system in Godot is very efficient and designed for
performance.

The following tutorial will, then, explain 2D skeletal deformations.

## Setup

See also

Before starting, we recommend you to go through the
Cutout animation tutorial to gain a general understanding of
animating within Godot.

For this tutorial, we will be using a single image to construct our character.
Download it from gBot_pieces.png or save the
image below.

![../../_images/gBot_pieces.png](../../_images/gBot_pieces.png)

It is also advised to download the final character image
gBot_complete.png to have a good reference
for putting the different pieces together.

![../../_images/gBot_complete.png](../../_images/gBot_complete.png)

## Creating the polygons

Create a new scene for your model (if it's going to be an animated character,
you may want to use a CharacterBody2D). For ease of use, an empty 2D node is
created as a root for the polygons.

Begin with a Polygon2D node. There is no need to place it anywhere in the
scene for now, so simply create it like this:

![../../_images/skel2d1.png](../../_images/skel2d1.png)

Select it and assign the texture with the character pieces you have downloaded
before:

![../../_images/skel2d2.png](../../_images/skel2d2.png)

Drawing a polygon directly is not advised. Instead, open the "UV" dialog for the
polygon:

![../../_images/skel2d3.png](../../_images/skel2d3.png)

Head over to the Points mode, select the pencil and draw a polygon around the
desired piece:

![../../_images/skel2d4.png](../../_images/skel2d4.png)

Duplicate the polygon node and give it a proper name. Then, enter the "UV"
dialog again and replace the old polygon with another one in the new desired
piece.

When you duplicate nodes and the next piece has a similar shape, you can edit
the previous polygon instead of drawing a new one.

After moving the polygon, remember to update the UV by selecting
Edit > Copy Polygon to UV in the Polygon 2D UV Editor.

![../../_images/skel2d5.png](../../_images/skel2d5.png)

Keep doing this until you mapped all pieces.

![../../_images/skel2d6.png](../../_images/skel2d6.png)

You will notice that pieces for nodes appear in the same layout as they do in
the original texture. This is because by default, when you draw a polygon, the
UV and points are the same.

Rearrange the pieces and build the character. This should be pretty quick. There
is no need to change pivots, so don't bother making sure rotation pivots for
each piece are right; you can leave them be for now.

![../../_images/skel2d7.png](../../_images/skel2d7.png)

Ah, the visual order of the pieces is not correct yet, as some are covering
wrong pieces. Rearrange the order of the nodes to fix this:

![../../_images/skel2d8.png](../../_images/skel2d8.png)

And there you go! It was definitely much easier than in the cutout tutorial.

## Creating the skeleton

Create a Skeleton2D node as a child of the root node. This will be the base
of our skeleton:

![../../_images/skel2d9.png](../../_images/skel2d9.png)

Create a Bone2D node as a child of the skeleton. Put it on the hip (usually
skeletons start here). The bone will be pointing to the right, but you can
ignore this for now.

![../../_images/skel2d10.png](../../_images/skel2d10.png)

Keep creating bones in hierarchy and naming them accordingly.

![../../_images/skel2d11.png](../../_images/skel2d11.png)

At the end of this chain, there will be a jaw node. It is, again, very short
and pointing to the right. This is normal for bones without children. The length
of tip bones can be changed with a property in the inspector:

![../../_images/skel2d12.png](../../_images/skel2d12.png)

In this case, we don't need to rotate the bone (coincidentally the jaw points
right in the sprite), but in case you need to, feel free to do it. Again, this
is only really needed for tip bones as nodes with children don't usually need a
length or a specific rotation.

Keep going and build the whole skeleton:

![../../_images/skel2d13.png](../../_images/skel2d13.png)

You will notice that all bones raise a warning about a missing rest pose. A rest
pose is the default pose for a skeleton, you can come back to it anytime you want
(which is very handy for animating). To set one click on the skeleton node in
the scene tree, then click on the Skeleton2D button in the toolbar, and select
Overwrite Rest Pose from the dropdown menu.

![../../_images/skel2d14.png](../../_images/skel2d14.png)

The warnings will go away. If you modify the skeleton (add/remove bones) you
will need to set the rest pose again.

## Deforming the polygons

Select the previously created polygons and assign the skeleton node to their
Skeleton property. This will ensure that they can eventually be deformed by
it.

![../../_images/skel2d15.png](../../_images/skel2d15.png)

Click the property highlighted above and select the skeleton node:

![../../_images/skel2d16.png](../../_images/skel2d16.png)

Again, open the UV editor for the polygon and go to the Bones section.

![../../_images/skel2d17.png](../../_images/skel2d17.png)

You will not be able to paint weights yet. For this you need to synchronize the
list of bones from the skeleton with the polygon. This step is done only once
and manually (unless you modify the skeleton by adding/removing/renaming bones).
It ensures that your rigging information is kept in the polygon, even if a
skeleton node is accidentally lost or the skeleton modified. Push the "Sync
Bones to Polygon" button to sync the list.

![../../_images/skel2d18.png](../../_images/skel2d18.png)

The list of bones will automatically appear. By default, your polygon has no
weight assigned to any of them. Select the bones you want to assign weight to
and paint them:

![../../_images/skel2d19.png](../../_images/skel2d19.png)

Points in white have a full weight assigned, while points in black are not
influenced by the bone. If the same point is painted white for multiple bones,
the influence will be distributed amongst them (so usually there is not that
much need to use shades in-between unless you want to polish the bending
effect).

![../../_images/skel2d20.gif](../../_images/skel2d20.gif)

After painting the weights, animating the bones (NOT the polygons!) will have
the desired effect of modifying and bending the polygons accordingly. As you
only need to animate bones in this approach, work becomes much easier!

But it's not all roses. Trying to animate bones that bend the polygon will often
yield unexpected results:

![../../_images/skel2d21.gif](../../_images/skel2d21.gif)

This happens because Godot generates internal triangles that connect the points
when drawing the polygon. They don't always bend the way you would expect. To
solve this, you need to set hints in the geometry to clarify how you expect it
to deform.

## Internal vertices

Open the UV menu for each bone again and go to the Points section. Add some
internal vertices in the regions where you expect the geometry to bend:

![../../_images/skel2d22.png](../../_images/skel2d22.png)

Now, go to the Polygon section and redraw your own polygons with more detail.
Imagine that, as your polygons bend, you need to make sure they deform the least
possible, so experiment a bit to find the right setup.

![../../_images/skel2d23.png](../../_images/skel2d23.png)

Once you start drawing, the original polygon will disappear and you will be free
to create your own:

![../../_images/skel2d24.png](../../_images/skel2d24.png)

This amount of detail is usually fine, though you may want to have more
fine-grained control over where triangles go. Experiment by yourself until you
get the results you like.

Note: Don't forget that your newly added internal vertices also need weight
painting! Go to the Bones section again to assign them to the right bones.

Once you are all set, you will get much better results:

![../../_images/skel2d25.gif](../../_images/skel2d25.gif)
# Using AnimationTree

## Introduction

With AnimationPlayer, Godot has one of the most flexible animation systems that you can find in any game engine.
It is pretty much unique in its ability to animate almost any property in any node or resource, and its dedicated transform, bezier,
function calling, audio, and sub-animation tracks.

However, the support for blending those animations via AnimationPlayer is limited, as you can only set a fixed cross-fade transition time.

AnimationTree is a node designed to deal with advanced transitions.

## AnimationTree and AnimationPlayer

Before starting, know that an AnimationTree node does not contain its own animations.
Instead, it uses animations contained in an AnimationPlayer node. You create, edit, or import your animations in an AnimationPlayer
and then use an AnimationTree to control the playback.

AnimationPlayer and AnimationTree can be used in both 2D and 3D scenes. When importing 3D scenes and their animations, you can use
name suffixes [https://docs.godotengine.org/en/stable/tutorials/assets_pipeline/importing_3d_scenes/node_type_customization.html#animation-loop-loop-cycle]
to simplify the process and import with the correct properties. At the end, the imported Godot scene will contain the animations in an AnimationPlayer node.
Since you rarely use imported scenes directly in Godot (they are either instantiated or inherited from), you can place the AnimationTree node in your
new scene which contains the imported one. Afterwards, point the AnimationTree node to the AnimationPlayer that was created in the imported scene.

This is how it's done in the Third Person Shooter demo [https://godotengine.org/asset-library/asset/2710], for reference:

![../../_images/animtree_treeandplayersetup.png](../../_images/animtree_treeandplayersetup.png)

A new scene was created for the player with a CharacterBody3D as root. Inside this scene, the original .dae (Collada) file was instantiated
and an AnimationTree node was created.

## Creating a tree

To use an AnimationTree, you have to set a root node. An animation root node is a class that contains and evaluates sub-nodes and outputs an animation.
There are 3 types of sub-nodes:

1. Animation nodes, which reference an animation from the linked AnimationPlayer.
2. Animation Root nodes, which are used to blend sub-nodes and can be nested.
3. Animation Blend nodes, which are used in an AnimationNodeBlendTree, a 2D graph of nodes. Blend nodes take multiple input ports and give one output port.

A few types of root nodes are available:

![../../_images/animtree_rootnodes.png](../../_images/animtree_rootnodes.png)

- AnimationNodeAnimation: Selects an animation from the list and plays it. This is the simplest root node, and generally not used as a root.
- AnimationNodeBlendTree: Contains multiple nodes as children in a graph. Many blend nodes are available, such as mix, blend2, blend3, one shot, etc.
- AnimationNodeBlendSpace1D: Allows linear blending between two animation nodes. Control the blend position in a 1D blend space to mix between animations.
- AnimationNodeBlendSpace2D: Allows linear blending between three animation nodes. Control the blend position in a 2D blend space to mix between animations.
- AnimationNodeStateMachine: Contains multiple nodes as children in a graph. Each node is used as a state, with multiple functions used to alternate between states.

## Blend tree

When you make an AnimationNodeBlendTree, you get an empty 2d graph in the bottom panel, under the AnimationTree tab. It contains only an Output
node by default.

![../../_images/animtree_emptyblendtree.png](../../_images/animtree_emptyblendtree.png)

In order for animations to play, a node has to be connected to the output. You can add nodes from the Add Node.. menu or by right clicking an empty space:

![../../_images/animtree_blendnodes.png](../../_images/animtree_blendnodes.png)

The simplest connection to make is to connect an Animation node to the output directly, which will just play back the animation.

![../../_images/animtree_animtooutput.png](../../_images/animtree_animtooutput.png)

Following is a description of the other available nodes:

### Blend2 / Blend3

These nodes will blend between two or three inputs by a user-specified blend value:

![../../_images/animtree_blend2.gif](../../_images/animtree_blend2.gif)

Blending can use filters to control individually which tracks get blended and which do not. This can be useful for layering animations on top of each other.

![../../_images/animtree_filtering.png](../../_images/animtree_filtering.png)

For more complex blending, it is recommended to use blend spaces instead.

### OneShot

This node will execute an animation once and return when it finishes. You can customize blend times for fading in and out, as well as filters.

![../../_images/animtree_oneshot.gif](../../_images/animtree_oneshot.gif)

```
# Play child animation connected to "shot" port.
animation_tree.set("parameters/OneShot/request", AnimationNodeOneShot.ONE_SHOT_REQUEST_FIRE)
# Alternative syntax (same result).
animation_tree["parameters/OneShot/request"] = AnimationNodeOneShot.ONE_SHOT_REQUEST_FIRE
# Abort child animation connected to "shot" port.
animation_tree.set("parameters/OneShot/request", AnimationNodeOneShot.ONE_SHOT_REQUEST_ABORT)
# Alternative syntax (same result).
animation_tree["parameters/OneShot/request"] = AnimationNodeOneShot.ONE_SHOT_REQUEST_ABORT
# Get current state (read-only).
animation_tree.get("parameters/OneShot/active"))
# Alternative syntax (same result).
animation_tree["parameters/OneShot/active"]
```

```
// Play child animation connected to "shot" port.
animationTree.Set("parameters/OneShot/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
// Abort child animation connected to "shot" port.
animationTree.Set("parameters/OneShot/request", (int)AnimationNodeOneShot.OneShotRequest.Abort);
// Get current state (read-only).
animationTree.Get("parameters/OneShot/active");
```

### TimeSeek

This node allows you to seek to a time in the animation connected to its in input. Use this node to play an Animation starting from a certain playback position.
Note that the seek request value is measured in seconds, so if you would like to play an animation from the beginning, set the value to 0.0, or if you would like
to play an animation from 3 seconds in, set the value to 3.0.

![../../_images/animtree_timeseek.png](../../_images/animtree_timeseek.png)

```
# Play child animation from the start.
animation_tree.set("parameters/TimeSeek/seek_request", 0.0)
# Alternative syntax (same result).
animation_tree["parameters/TimeSeek/seek_request"] = 0.0
# Play child animation from 12 second timestamp.
animation_tree.set("parameters/TimeSeek/seek_request", 12.0)
# Alternative syntax (same result).
animation_tree["parameters/TimeSeek/seek_request"] = 12.0
```

```
// Play child animation from the start.
animationTree.Set("parameters/TimeSeek/seek_request", 0.0);
// Play child animation from 12 second timestamp.
animationTree.Set("parameters/TimeSeek/seek_request", 12.0);
```

### TimeScale

This node allows you to scale the speed of the animation connected to its in input. The speed of the animation will be multiplied by the number in the scale
parameter. Setting the scale to 0 will pause the animation. Setting the scale to a negative number will play the animation backwards.

![../../_images/animtree_timescale.png](../../_images/animtree_timescale.png)

### Transition

This node is a simplified version of a StateMachine. You connect animations to the inputs, and the current state index determines which animation to play.
You may specify a crossfade transition time. In the Inspector, you may change the number of input ports, rearrange inputs, or delete inputs.

![../../_images/animtree_transition.png](../../_images/animtree_transition.png)

```
# Play child animation connected to "state_2" port.
animation_tree.set("parameters/Transition/transition_request", "state_2")
# Alternative syntax (same result).
animation_tree["parameters/Transition/transition_request"] = "state_2"
# Get current state name (read-only).
animation_tree.get("parameters/Transition/current_state")
# Alternative syntax (same result).
animation_tree["parameters/Transition/current_state"]
# Get current state index (read-only).
animation_tree.get("parameters/Transition/current_index"))
# Alternative syntax (same result).
animation_tree["parameters/Transition/current_index"]
```

```
// Play child animation connected to "state_2" port.
animationTree.Set("parameters/Transition/transition_request", "state_2");
// Get current state name (read-only).
animationTree.Get("parameters/Transition/current_state");
// Get current state index (read-only).
animationTree.Get("parameters/Transition/current_index");
```

### StateMachine

When you make an AnimationNodeStateMachine, you get an empty 2d graph in the bottom panel, under the AnimationTree tab. It contains a Start and End
state by default.

![../../_images/animtree_emptystatemachine.png](../../_images/animtree_emptystatemachine.png)

To add states, right click or use the create new nodes button, whose icon is a plus in a box. You can add animations, blendspaces, blendtrees, or even
another StateMachine. To edit one of these more complex sub-nodes, click on the pencil icon on the right of the state. To return to the original StateMachine,
click Root on the top left of the panel.

Before the StateMachine can do anything useful, the states must be connected with transitions. To add a transition, click the connect nodes button, which is
a line with a right-facing arrow, and drag between two states. You can create 2 transitions between states, one going in each direction.

![../../_images/animtree_connections.gif](../../_images/animtree_connections.gif)

There are 3 types of transitions:

![../../_images/animtree_transitiontypes.png](../../_images/animtree_transitiontypes.png)

- Immediate: Will switch to the next state immediately.
- Sync: Will switch to the next state immediately, but will seek the new state to the playback position of the old state.
- At End: Will wait for the current state playback to end, then switch to the beginning of the next state animation.

Transitions also have a few properties. Click a transition and it will be displayed in the inspector:

![../../_images/animtree_statemachinetransitionproperties.png](../../_images/animtree_statemachinetransitionproperties.png)

- Xfade Time is the time to cross-fade between this state and the next.
- Xfade Curve is a cross-fade following a curve rather than a linear blend.
- Reset determines whether the state you are switching into plays from the beginning (true) or not (false).
- Priority is used together with the travel() function from code (more on this later). Lower priority transitions are preferred when travelling through the tree.
- Switch Mode is the transition type (see above). It can be changed after creation here.
- Advance Mode determines the advance mode. If Disabled, the transition will not be used. If Enabled, the transition will only be used during travel(). If Auto, the transition will be used if the advance condition and expression are true, or if there are no advance conditions/expressions.

#### Advance Condition and Advance Expression

The last 2 properties in a StateMachine transition are Advance Condition and Advance Expression. When the Advance Mode is set to Auto, these
determine if the transition will advance or not.

Advance Condition is a true/false check. You may put a custom variable name in the text field, and when the StateMachine reaches this transition,
it will check if your variable is true. If so, the transition continues. Note that the advance condition only checks if a variable is true,
and it cannot check for falseness.

This gives the Advance Condition a very limited capability. If you wanted to make a transition back and forth based on one property, you would need to make
2 variables that have opposite values, and check if either of them are true. This is why, in Godot 4, the Advance Expression was added.

The Advance Expression works similar to the Advance Condition, but instead of checking if one variable is true, it evaluates any expression. An expression
is anything you could put in an if statement. These are all examples of expressions that would work in the Advance Expression:

- is_walking
- is_walking == true (behaves the same as the one above)
- is_walking && !is_idle
- velocity > 0
- player.is_on_floor()

Warning

The expression is case-sensitive. If you reference engine properties,
such as velocity on a CharacterBody3D node, you should use
snake_case naming conventions. If you reference script properties,
you should match the style used in the script, which is typically
snake_case in GDScript and PascalCase in C#.

Here is an example of an improperly-set-up StateMachine transition using Advance Condition:

![../../_images/animtree_badanimcondition.png](../../_images/animtree_badanimcondition.png)

![../../_images/animtree_badanimcondition.gif](../../_images/animtree_badanimcondition.gif)

This is not working because there is a ! variable in the Advance Condition, which cannot be checked.

Here is the same example, set up properly, using two opposite variables:

![../../_images/animtree_goodanimcondition.png](../../_images/animtree_goodanimcondition.png)

![../../_images/animtree_goodanimcondition.gif](../../_images/animtree_goodanimcondition.gif)

Here is the same example, but using Advance Expression rather than Advance Condition, which eliminates the need for two variables:

![../../_images/animtree_goodanimexpression.png](../../_images/animtree_goodanimexpression.png)

![../../_images/animtree_goodanimexpression2.png](../../_images/animtree_goodanimexpression2.png)

![../../_images/animtree_goodanimexpression.gif](../../_images/animtree_goodanimexpression.gif)

In order to use Advance Expressions, the Advance Expression Base Node has to be set from the Inspector of the AnimationTree node. By default, it is set
to the AnimationTree node itself, but it needs to point to whatever node contains the script with your animation variables.

See also

The Advance Expression is evaluated using Godot's Expression class.
See Evaluating expressions for more information on writing expressions.

#### StateMachine travel

One of the nice features in Godot's StateMachine implementation is the ability to travel. You can instruct the graph to go from the
current state to another one, while visiting all the intermediate ones. This is done via the A* algorithm.
If there is no path of transitions starting at the current state and finishing at the destination state, the graph teleports to the destination state.

To use the travel ability, you should first retrieve the AnimationNodeStateMachinePlayback
object from the AnimationTree node (it is exported as a property), and then call one of its many functions:

```
var state_machine = animation_tree["parameters/playback"]
state_machine.travel("SomeState")
```

```
AnimationNodeStateMachinePlayback stateMachine = (AnimationNodeStateMachinePlayback)animationTree.Get("parameters/playback");
stateMachine.Travel("SomeState");
```

The StateMachine must be running before you can travel. Make sure to either call start() or connect a node to Start.

## BlendSpace2D and BlendSpace1D

BlendSpace2D is a node to do advanced blending in two dimensions. Points representing animations are added to a 2D space and then a position between them
is controlled to determine the blending:

![../../_images/animtree_blendspace2d.gif](../../_images/animtree_blendspace2d.gif)

You may place these points anywhere on the graph by right clicking or using the add point button, whose icon is a pen and point.
Wherever you place the points, the triangle between them will be generated automatically using Delaunay.
You may also control and label the ranges in X and Y.

![../../_images/animtree_blendspacepoints.gif](../../_images/animtree_blendspacepoints.gif)

Finally, you may also change the blend mode. By default, blending happens by interpolating points inside the closest triangle. When dealing with 2D
animations (frame by frame), you may want to switch to Discrete mode. Alternatively, if you want to keep the current play position when switching
between discrete animations, there is a Carry mode. This mode can be changed in the Blend menu:

![../../_images/animtree_blendmode.png](../../_images/animtree_blendmode.png)

BlendSpace1D works just like BlendSpace2D, but in one dimension (a line). Triangles are not used.

![../../_images/animtree_blendspace1d.png](../../_images/animtree_blendspace1d.png)

### Sync mode

Both BlendSpace1D and BlendSpace2D have a Sync Mode property that controls how animations advance when they are blended.
This replaces the older boolean sync property and offers more precise control.

![../../_images/animtree_syncmode_mutable.png](../../_images/animtree_syncmode_mutable.png)

There are four modes available:

- None (default): Inactive animations are frozen and do not advance. Only the currently active (highest-weight) animation moves forward.
- Independent: Inactive animations advance with a weight of 0. This matches the behavior of the old sync = true setting.
- Cyclic Mutable: All animations are time-scaled so their phases stay aligned. The shared cycle length is computed dynamically from the active blend weights,
which means a single unblended animation plays at its normal speed. This is useful when all your animations have the same logical cycle (e.g. locomotion loops)
but may differ slightly in length.
- Cyclic Constant: All animations are time-scaled to complete one full cycle in exactly Cyclic Length seconds, regardless of their individual lengths.
Set the cyclic_length property to your desired cycle duration (must be greater than 0).

Warning

Cyclic sync modes require that all blend points use AnimationNodeAnimation
with a finite, immutable length. If any blend point uses a different node type, a warning will be shown
and cyclic sync will not take effect:

![../../_images/animtree_syncmode_warning.png](../../_images/animtree_syncmode_warning.png)

Note

When using either cyclic mode with animations of different lengths, applying an
AnimationNodeTimeSeek to the output will break synchronization.
In that case, use AnimationNodeAnimation.use_custom_timeline
to normalize animation lengths before syncing.

## For better blending

For the blending results to be deterministic (reproducible and always consistent),
the blended property values must have a specific initial value.
For example, in the case of two animations to be blended, if one animation has a property track and the other does not,
the blended animation is calculated as if the latter animation had a property track with the initial value.

When using Position/Rotation/Scale 3D tracks for Skeleton3D bones, the initial value is Bone Rest.
For other properties, the initial value is 0 and if the track is present in the RESET animation,
the value of its first keyframe is used instead.

For example, the following AnimationPlayer has two animations, but one of them lacks a Property track for Position.

![../../_images/blending1.png](../../_images/blending1.png)

This means that the animation lacking that will treat those Positions as Vector2(0, 0).

![tutorials/animation/img/blending2.png](tutorials/animation/img/blending2.png)

This problem can be solved by adding a Property track for Position as an initial value to the RESET animation.

![../../_images/blending3.png](../../_images/blending3.png)

![tutorials/animation/img/blending4.png](tutorials/animation/img/blending4.png)

Note

Be aware that the RESET animation exists to define the default pose when loading an object originally.
It is assumed to have only one frame and is not expected to be played back using the timeline.

Also keep in mind that the Rotation 3D tracks and the Property tracks for 2D rotation
with Interpolation Type set to Linear Angle or Cubic Angle will prevent rotations greater than 180 degrees
from the initial value as blended animation.

This can be useful for Skeleton3Ds to prevent the bones penetrating the body when blending animations.
Therefore, Skeleton3D's Bone Rest values should be as close to the midpoint of the movable range as possible.
This means that for humanoid models, it is preferable to import them in a T-pose.

![tutorials/animation/img/blending5.png](tutorials/animation/img/blending5.png)

You can see that the shortest rotation path from Bone Rests is prioritized rather than the shortest rotation path between animations.

If you need to rotate Skeleton3D itself more than 180 degrees by blend animations for movement, you can use Root Motion.

## Root motion

When working with 3D animations, a popular technique is for animators to use the root skeleton bone to give motion to the rest of the skeleton.
This allows animating characters in a way where steps actually match the floor below. It also allows precise interaction with objects during cinematics.

When playing back the animation in Godot, it is possible to select this bone as the root motion track. Doing so will cancel the bone
transformation visually (the animation will stay in place).

![../../_images/animtree_rootmotiontrack.png](../../_images/animtree_rootmotiontrack.png)

Afterwards, the actual motion can be retrieved via the AnimationTree API as a transform:

```
# Get the motion delta.
animation_tree.get_root_motion_position()
animation_tree.get_root_motion_rotation()
animation_tree.get_root_motion_scale()
# Get the actual blended value of the animation.
animation_tree.get_root_motion_position_accumulator()
animation_tree.get_root_motion_rotation_accumulator()
animation_tree.get_root_motion_scale_accumulator()
```

```
// Get the motion delta.
animationTree.GetRootMotionPosition();
animationTree.GetRootMotionRotation();
animationTree.GetRootMotionScale();
// Get the actual blended value of the animation.
animationTree.GetRootMotionPositionAccumulator();
animationTree.GetRootMotionRotationAccumulator();
animationTree.GetRootMotionScaleAccumulator();
```

This can be fed to functions such as CharacterBody3D.move_and_slide to control the character movement.

There is also a tool node, RootMotionView, you can place a scene that will act as a custom floor for your
character and animations (this node is disabled by default during the game).

![../../_images/animtree15.gif](../../_images/animtree15.gif)

## Controlling from code

After building the tree and previewing it, the only question remaining is "How is all this controlled from code?".

Keep in mind that the animation nodes are just resources, so they are shared between all instances using them.
Setting values in the nodes directly will affect all instances of the scene that uses this AnimationTree.
This is generally undesirable, but does have some cool use cases, e.g. you can copy and paste parts of your animation tree,
or reuse nodes with a complex layout (such as a StateMachine or blend space) in different animation trees.

The actual animation data is contained in the AnimationTree node and is accessed via properties.
Check the "Parameters" section of the AnimationTree node to see all the parameters that can be modified in real-time:

![../../_images/animtree_parameters.png](../../_images/animtree_parameters.png)

This is handy because it makes it possible to animate them from an AnimationPlayer, or even the AnimationTree itself,
allowing very complex animation logic.

To modify these values from code, you must obtain the property path. You can find them by hovering your mouse over any of the parameters:

![../../_images/animtree_propertypath.png](../../_images/animtree_propertypath.png)

Then you can set or read them:

```
animation_tree.set("parameters/eye_blend/blend_amount", 1.0)
# Alternate syntax (same result)
animation_tree["parameters/eye_blend/blend_amount"] = 1.0
```

```
animationTree.Set("parameters/eye_blend/blend_amount", 1.0);
```

Note

Advance Expressions from a StateMachine will not be found under the parameters. This is because they are held in another script rather than the
AnimationTree itself. Advance Conditions will be found under parameters.
# Playing videos

Godot supports video playback with the VideoStreamPlayer node.

## Supported playback formats

The only supported format in core is Ogg Theora (not to be confused with
Ogg Vorbis audio) with optional Ogg Vorbis audio tracks. It's possible for
extensions to bring support for additional formats.

H.264 and H.265 cannot be supported in core Godot, as they are both encumbered
by software patents. AV1 is royalty-free, but it remains slow to decode on the
CPU and hardware decoding support isn't readily available on all GPUs in use
yet.

WebM was supported in core in Godot 3.x, but support for it was removed in 4.0
as it was too buggy and difficult to maintain.

Note

You may find videos with a .ogg or .ogx extensions, which are generic
extensions for data within an Ogg container.

Renaming these file extensions to .ogv may allow the videos to be
imported in Godot. However, not all files with .ogg or .ogx
extensions are videos - some of them may only contain audio.

## Setting up VideoStreamPlayer

1. Create a VideoStreamPlayer node using the Create New Node dialog.
2. Select the VideoStreamPlayer node in the scene tree dock, go to the inspector
and load a .ogv file in the Stream property.

If you don't have your video in Ogg Theora format yet, jump to
Recommended Theora encoding settings.
  - If you don't have your video in Ogg Theora format yet, jump to
Recommended Theora encoding settings.

3. If you want the video to play as soon as the scene is loaded, check
Autoplay in the inspector. If not, leave Autoplay disabled and call
play() on the VideoStreamPlayer node in a script to start playback when
desired.

### Handling resizing and different aspect ratios

By default, the VideoStreamPlayer will automatically be resized to match
the video's resolution. You can make it follow usual Control sizing
by enabling Expand on the VideoStreamPlayer node.

To adjust how the VideoStreamPlayer node resizes depending on window size,
adjust the anchors using the Layout menu at the top of the 2D editor
viewport. However, this setup may not be powerful enough to handle all use
cases, such as playing fullscreen videos without distorting the video (but with
empty space on the edges instead). For more control, you can use an
AspectRatioContainer node, which is designed to handle this kind of
use case:

Add an AspectRatioContainer node. Make sure it is not a child of any other
container node. Select the AspectRatioContainer node, then set its Layout at
the top of the 2D editor to Full Rect. Set Ratio in the
AspectRatioContainer node to match your video's aspect ratio. You can use math
formulas in the inspector to help yourself. Remember to make one of the operands
a float. Otherwise, the division's result will always be an integer.

![AspectRatioContainer's Ratio property being modified in the editor inspector](../../_images/playing_videos_aspect_ratio_container.png)

This will evaluate to (approximately) 1.777778

Once you've configured the AspectRatioContainer, reparent your VideoStreamPlayer
node to be a child of the AspectRatioContainer node. Make sure Expand is
enabled on the VideoStreamPlayer. Your video should now scale automatically
to fit the whole screen while avoiding distortion.

See also

See Multiple resolutions for more tips on supporting multiple
aspect ratios in your project.

### Displaying a video on a 3D surface

Using a VideoStreamPlayer node as a child of a SubViewport node,
it's possible to display any 2D node on a 3D surface. For example, this can be
used to display animated billboards when frame-by-frame animation would require
too much memory.

This can be done with the following steps:

1. Create a SubViewport node. Set its size to match your video's size
in pixels.
2. Create a VideoStreamPlayer node as a child of the SubViewport node and specify
a video path in it. Make sure Expand is disabled, and enable Autoplay if needed.
3. Create a MeshInstance3D node with a PlaneMesh or QuadMesh resource in its Mesh property.
Resize the mesh to match the video's aspect ratio (otherwise, it will appear distorted).
4. Create a new StandardMaterial3D resource in the Material Override property
in the GeometryInstance3D section.
5. Enable Local To Scene in the StandardMaterial3D's Resource section (at the bottom).
This is required before you can use a ViewportTexture in its Albedo Texture property.
6. In the StandardMaterial3D, set the Albedo > Texture property to New ViewportTexture.
Edit the new resource by clicking it, then specify the path to the SubViewport node
in the Viewport Path property.
7. Enable Albedo Texture Force sRGB in the StandardMaterial3D to prevent colors
from being washed out.
8. If the billboard is supposed to emit its own light,
set Shading Mode to Unshaded to improve rendering performance.

See Using Viewports and the
GUI in 3D demo [https://github.com/godotengine/godot-demo-projects/tree/master/viewport/gui_in_3d]
for more information on setting this up.

### Looping a video

For looping a video, the Loop property can be enabled. This will seamlessly
restart the video when it reaches its end.

Note that setting the project setting Video Delay Compensation to a non-zero
value might cause your loop to not be seamless, because the synchronization of
audio and video takes place at the start of each loop causing occasional missed
frames. Set Video Delay Compensation in your project settings to 0 to
avoid frame drop issues.

## Video decoding conditions and recommended resolutions

Video decoding is performed on the CPU, as GPUs don't have hardware acceleration
for decoding Theora videos. Modern desktop CPUs can decode Ogg Theora videos at
1440p @ 60 FPS or more, but low-end mobile CPUs will likely struggle with
high-resolution videos.

To ensure your videos decode smoothly on varied hardware:

- When developing games for desktop platforms, it's recommended to encode in
1080p at most (preferably at 30 FPS). Most people are still using 1080p or
lower resolution displays, so encoding higher-resolution videos may not be
worth the increased file size and CPU requirements.
- When developing games for mobile or web platforms, it's recommended to encode
in 720p at most (preferably at 30 FPS or even lower). The visual difference
between 720p and 1080p videos on a mobile device is usually not that
noticeable.

## Playback limitations

There are some limitations with the current implementation of video playback in Godot:

- Streaming a video from a URL is not supported.
- Only mono and stereo audio output is supported. Videos with 4, 5.1 and 7.1
audio channels are supported but down-mixed to stereo.

## Recommended Theora encoding settings

A word of advice is to avoid relying on built-in Ogg Theora exporters (most of the time).
There are 2 reasons you may want to favor using an external program to encode your video:

- Some programs such as Blender can render to Ogg Theora. However, the default
quality presets are usually very low by today's standards. You may be able to
increase the quality options in the software you're using, but you may find
the output quality to remain less than ideal (given the increased file size).
This usually means that the software only supports encoding to constant bit
rate (CBR), instead of variable bit rate (VBR). VBR encoding should be
preferred in most scenarios as it provides a better quality to file size
ratio.
- Some other programs can't render to Ogg Theora at all.

In this case, you can render the video to an intermediate high-quality format
(such as a high-bitrate H.264 video) then re-encode it to Ogg Theora. Ideally,
you should use a lossless or uncompressed format as an intermediate format to
maximize the quality of the output Ogg Theora video, but this can require a lot
of disk space.

FFmpeg [https://ffmpeg.org/] (CLI) is a popular open source tool
for this purpose. FFmpeg has a steep learning curve, but it's a powerful tool.

Here are example FFmpeg commands to convert an MP4 video to Ogg Theora. Since
FFmpeg supports a lot of input formats, you should be able to use the commands
below with almost any input video format (AVI, MOV, WebM, …).

Note

Make sure your copy of FFmpeg is compiled with libtheora and libvorbis support.
You can check this by running ffmpeg without any arguments, then looking
at the configuration: line in the command output.

Warning

Current official FFmpeg releases have some bugs in their Ogg/Theora
multiplexer. It's highly recommended to use one of the latest static daily
builds, or build from their master branch to get the latest fixes.

On Windows, make sure to use 32-bit builds of FFmpeg. Windows 64-bit builds
have known issues with Theora encoding, which result in artifacts in the
output file.

### Balancing quality and file size

The video quality level (-q:v) must be between 1 and 10. Quality
6 is a good compromise between quality and file size. If encoding at a high
resolution (such as 1440p or 4K), you will probably want to decrease -q:v to
5 to keep file sizes reasonable. Since pixel density is higher on a 1440p or
4K video, lower quality presets at higher resolutions will look as good or
better compared to low-resolution videos.

The audio quality level (-q:a) must be between -1 and 10. Quality
6 provides a good compromise between quality and file size. In contrast to
video quality, increasing audio quality doesn't increase the output file size
nearly as much. Therefore, if you want the cleanest audio possible, you can
increase this to 9 to get perceptually lossless audio. This is especially
valuable if your input file already uses lossy audio compression. Higher quality
audio does increase the CPU usage of the decoder, so it might lead to audio
dropouts in case of high system load. See
this page [https://wiki.hydrogenaud.io/index.php?title=Recommended_Ogg_Vorbis#Recommended_Encoder_Settings]
for a table listing Ogg Vorbis audio quality presets and their respective
variable bitrates.

The GOP (Group of Pictures) size (-g:v) is the max interval between
keyframes. Increasing this value can improve compression with almost no impact
on quality. The default size (12) is too low for most types of content,
it's therefore recommended using higher GOP values before reducing video
quality. Compression benefits will fade away as the GOP size increases though.
Values between 64 and 512 usually give the best compression.

Note

Higher GOP sizes will increase max seek times with a sudden increase when
going beyond powers of two starting at 64. Max seek times with GOP size
65 can be almost twice as long as with GOP size 64, depending on
decoding speed.

### FFmpeg: Convert while preserving original video resolution

The following command converts the video while keeping its original resolution.
The video and audio's bitrate will be variable to maximize quality while saving
space in parts of the video/audio that don't require a high bitrate (such as
static scenes).

```gdscript
ffmpeg -i input.mp4 -q:v 6 -q:a 6 -g:v 64 output.ogv
```

### FFmpeg: Resize the video then convert it

The following command resizes a video to be 720 pixels tall (720p), while
preserving its existing aspect ratio. This helps decrease the file size
significantly if the source is recorded at a higher resolution than 720p:

```gdscript
ffmpeg -i input.mp4 -vf "scale=-1:720" -q:v 6 -q:a 6 -g:v 64 output.ogv
```

## Chroma Key Videos

Chroma key, commonly known as the "green screen" or "blue screen" effect, allows you to remove a specific color from an image or video and replace it with another background. This effect is widely used in video production to composite different elements together seamlessly.

We will achieve the chroma key effect by writing a custom shader in GDScript and using a VideoStreamPlayer node to display the video content.

### Scene Setup

Ensure that the scene contains a VideoStreamPlayer node to play the video and a Control node to hold the UI elements for controlling the chroma key effect.

### Writing the Custom Shader

To implement the chroma key effect, follow these steps:

1. Select the VideoStreamPlayer node in the scene and go to its properties. Under CanvasItem > Material, create a new shader named "ChromaKeyShader.gdshader."
2. In the "ChromaKeyShader.gdshader" file, write the custom shader code as shown below:

```glsl
shader_type canvas_item;
// Uniform variables for chroma key effect
uniform vec3 chroma_key_color : source_color = vec3(0.0, 1.0, 0.0);
uniform float pickup_range : hint_range(0.0, 1.0) = 0.1;
uniform float fade_amount : hint_range(0.0, 1.0) = 0.1;
void fragment() {
    // Get the color from the texture at the given UV coordinates
    vec4 color = texture(TEXTURE, UV);
    // Calculate the distance between the current color and the chroma key color
    float distance = length(color.rgb - chroma_key_color);
    // If the distance is within the pickup range, discard the pixel
    // the lesser the distance more likely the colors are
    if (distance <= pickup_range) {
        discard;
    }
    // Calculate the fade factor based on the pickup range and fade amount
    float fade_factor = smoothstep(pickup_range, pickup_range + fade_amount, distance);
    // Set the output color with the original RGB values and the calculated fade factor
    COLOR = vec4(color.rgb, fade_factor);
}
```

The shader uses the distance calculation to identify pixels close to the chroma key color and discards them,
effectively removing the selected color. Pixels that are slightly further away from the chroma key color are
faded based on the fade_factor, blending them smoothly with the surrounding colors.
This process creates the desired chroma key effect, making it appear as if the background has been replaced with
another image or video.

The code above represents a simple demonstration of the Chroma Key shader,
and users can customize it according to their specific requirements.

### UI Controls

To allow users to manipulate the chroma key effect in real-time, we created sliders in the Control node. The Control node's script contains the following functions:

```
 extends Control
 func _on_color_picker_button_color_changed(color):
     # Update the "chroma_key_color" shader parameter of the VideoStreamPlayer's material.
     $VideoStreamPlayer.material.set("shader_parameter/chroma_key_color", color)
 func _on_h_slider_value_changed(value):
     # Update the "pickup_range" shader parameter of the VideoStreamPlayer's material.
     $VideoStreamPlayer.material.set("shader_parameter/pickup_range", value)
 func _on_h_slider_2_value_changed(value):
     # Update the "fade_amount" shader parameter of the VideoStreamPlayer's material.
     $VideoStreamPlayer.material.set("shader_parameter/fade_amount", value)
func _on_video_stream_player_finished():
     # Restart the video playback when it's finished.
     $VideoStreamPlayer.play()
```

```
using Godot;
public partial class MyControl : Control
{
    private VideoStreamPlayer _videoStreamPlayer;
    public override void _Ready()
    {
        _videoStreamPlayer = GetNode("VideoStreamPlayer");
    }
    private void OnColorPickerButtonColorChanged(Color color)
    {
        // Update the "chroma_key_color" shader parameter of the VideoStreamPlayer's material.
        _videoStreamPlayer.Material.Set("shader_parameter/chroma_key_color", color);
    }
    private void OnHSliderValueChanged(double value)
    {
        // Update the "pickup_range" shader parameter of the VideoStreamPlayer's material.
        _videoStreamPlayer.Material.Set("shader_parameter/pickup_range", value);
    }
    private void OnHSlider2ValueChanged(double value)
    {
        // Update the "fade_amount" shader parameter of the VideoStreamPlayer's material.
        _videoStreamPlayer.Material.Set("shader_parameter/fade_amount", value);
    }
    private void OnVideoStreamPlayerFinished()
    {
        // Restart the video playback when it's finished.
        _videoStreamPlayer.Play();
    }
}
```

also make sure that the range of the sliders are appropriate, our settings are :

### Signal Handling

Connect the appropriate signal from the UI elements to the Control node's script.
you created in the Control node's script to control the chroma key effect.
These signal handlers will update the shader's uniform variables
in response to user input.

Save and run the scene to see the chroma key effect in action! With the provided UI controls,
you can now adjust the chroma key color, pickup range, and fade amount in real-time, achieving the desired
chroma key functionality for your video content.
# Creating movies

Godot can record non-real-time video and audio from any 2D or 3D project.
This kind of recording is also called offline rendering.
There are many scenarios where this is useful:

- Recording game trailers for promotional use.
- Recording cutscenes that will be displayed as pre-recorded videos
in the final game. This allows for using higher quality settings
(at the cost of file size), regardless of the player's hardware.
- Recording procedurally generated animations or motion design. User interaction
remains possible during video recording, and audio can be included as well
(although you won't be able to hear it while the video is recording).
- Comparing the visual output of graphics settings, shaders, or rendering techniques
in an animated scene.

With Godot's animation features such as the AnimationPlayer node, Tweeners,
particles and shaders, it can effectively be used to create any kind of 2D and
3D animations (and still images).

If you are already used to Godot's workflow, you may find yourself more
productive by using Godot for video rendering compared to Blender. That said,
renderers designed for non-real-time usage such as Cycles and Eevee can result
in better visuals (at the cost of longer rendering times).

Compared to real-time video recording, some advantages of non-real-time recording include:

- Use any graphics settings (including extremely demanding settings) regardless
of your hardware's capabilities. The output video will always have perfect
frame pacing; it will never exhibit dropped frames or stuttering.
Faster hardware will allow you to render a given animation in less time, but
the visual output remains identical.
- Render at a higher resolution than the screen resolution, without having to
rely on driver-specific tools such as NVIDIA's Dynamic Super Resolution or
AMD's Virtual Super Resolution.
- Render at a higher framerate than the video's target framerate, then
post-process to generate high-quality motion blur.
This also makes effects that converge over several frames (such as temporal antialiasing,
SDFGI and volumetric fog) look better.

Warning

This feature is not designed for capturing real-time footage during gameplay.

Players should use something like OBS Studio [https://obsproject.com/] or
SimpleScreenRecorder [https://www.maartenbaert.be/simplescreenrecorder/]
to record gameplay videos, as they do a much better job at intercepting the
compositor than Godot can do using Vulkan or OpenGL natively.

That said, if your game runs at near-real-time speeds when capturing,
you can still use this feature (but it will lack audible sound playback,
as sound is saved directly to the video file).

## Enabling Movie Maker mode

To enable Movie Maker mode, click the "movie reel" button in the top-right
corner of the editor before running the project:

![Movie Maker mode is disabled, click the "movie reel" icon to enable](../../_images/creating_movies_enable_movie_maker_mode.png)

Movie Maker mode is disabled, click the "movie reel" icon to enable

A menu will be displayed with options to enable Movie Maker mode and to go to
the settings. The icon gets a background matching the accent color when Movie
Maker mode is enabled:

![Movie Maker mode is enabled, click the "movie reel" icon again to disable](../../_images/creating_movies_disable_movie_maker_mode.png)

Movie Maker mode is enabled, click the "movie reel" icon again to disable

Movie Maker status is not persisted when the editor quits, so you must
re-enable Movie Maker mode again after restarting the editor if needed.

Note

Toggling Movie Maker mode while running the project will not have any
effect until the project is restarted.

Before you can record video by running the project, you still need to configure
the output file path. This path can be set for all scenes in the Project Settings:

![Movie Maker project settings (with Advanced toggle enabled)](../../_images/creating_movies_project_settings.png)

Movie Maker project settings (with Advanced toggle enabled)

Alternatively, you can set the output file path on a per-scene basis by adding a
String metadata with the name movie_file to the scene's root node. This
is only used when the main scene is set to the scene in question, or when
running the scene directly by pressing F6 (Cmd + R on macOS).

![Inspector view after creating a ``movie_file`` metadata of type String](../../_images/creating_movies_set_per_scene_metadata.png)

Inspector view after creating a movie_file metadata of type String

The path specified in the project settings or metadata can be either absolute,
or relative to the project root.

Once you've configured and enabled Movie Maker mode, it will be automatically used
when running the project from the editor.

### Command line usage

Movie Maker can also be enabled from the command line:

```gdscript
godot --path /path/to/your_project --write-movie output.avi
```

If the output path is relative, then it is relative to the project folder,
not the current working directory. In the above example, the file will be
written to /path/to/your_project/output.avi. This behavior is similar to the
--export-release command line argument.

Since Movie Maker's output resolution is set by the viewport size, you can
adjust the window size on startup to override it if the project uses the
disabled or canvas_items stretch mode:

```gdscript
godot --path /path/to/your_project --write-movie output.avi --resolution 1280x720
```

Note that the window size is clamped by your display's resolution. See
Rendering at a higher resolution than the screen resolution if you need to record
a video at a higher resolution than the screen resolution.

The recording FPS can also be overridden on the command line,
without having to edit the Project Settings:

```gdscript
godot --path /path/to/your_project --write-movie output.avi --fixed-fps 30
```

Note

The --write-movie and --fixed-fps command line arguments are both available
in exported projects. Movie Maker mode cannot be toggled while the project is running,
but you can use the OS.execute() method to
run a second instance of the exported project that will record a video file.

## Choosing an output format

Output formats are provided by the MovieWriter class.
Godot has 3 built-in MovieWriters, and more can be
implemented by extensions:

### OGV (recommended)

OGV container with Theora for video and Vorbis for audio. Features lossy video
and audio compression with a good balance of file size and encoding speed, with
a better image quality than MJPEG. It has 4 speed levels that can be adjusted
by changing Editor > Movie Writer > Encoding Speed with the fastest one
being around as fast as AVI with better compression. At slower speed levels, it
can compress even better while keeping the same image quality. The lossy
compression quality can be adjusted by changing Editor > Movie Writer > Video
Quality for video and Editor > Movie Writer > Audio Quality for audio.

The Keyframe Interval can be adjusted by changing Editor > Movie Writer >
Keyframe Interval. In some cases, increasing this setting can improve
compression efficiency without downsides.

The resulting file can be viewed in Godot with VideoStreamPlayer and most video players but not web browsers. OGV
does not support transparency.

To use OGV, specify a path to a .ogv file to be created in the Editor >
Movie Writer > Movie File project setting.

Note

OGV can only be recorded in editor builds.
On the other hand, OGV playback
is possible in both editor and export template builds.

### AVI

AVI container with MJPEG for video and uncompressed audio. Features lossy video
compression, resulting in medium file sizes and fast encoding. The lossy
compression quality can be adjusted by changing
Editor > Movie Writer > Video Quality.

The resulting file can be viewed in most video players, but it must be converted
to another format for viewing on the web or by Godot with the VideoStreamPlayer
node. MJPEG does not support transparency. AVI output is currently limited to a
file of 4 GB in size at most.

To use AVI, specify a path to a .avi file to be created in the
Editor > Movie Writer > Movie File project setting.

### PNG

PNG image sequence for video and WAV for audio. Features lossless video
compression, at the cost of large file sizes and slow encoding. This is designed
to be
encoded to a video file with an external tool after recording.

Transparency is supported, but the root viewport must have its
transparent_bg property set to true for transparency to be visible on
the output image. This can be achieved by enabling the Rendering > Transparent
Background advanced project setting. Display > Window > Size > Transparent
and Display > Window > Per Pixel Transparency > Enabled can optionally be
enabled to allow transparency to be previewed while recording the video, but
they do not have to be enabled for the output image to contain transparency.

To use PNG, specify a .png file to be created in the
Editor > Movie Writer > Movie File project setting. The generated .wav
file will have the same name as the .png file (minus the extension).

### Custom

If you need to encode directly to a different format or pipe a stream through
third-party software, you can extend the MovieWriter class to create your own
movie writers. This should typically be done using GDExtension for performance
reasons.

## Configuration

In the Editor > Movie Writer section of the Project Settings, there are
several options you can configure. Some of them are only visible after enabling
the Advanced toggle in the top-right corner of the Project Settings dialog.

- Mix Rate Hz: The audio mix rate to use in the recorded audio when writing
a movie. This can be different from the project's mix rate, but this
value must be divisible by the recorded FPS to prevent audio from
desynchronizing over time.
- Speaker Mode: The speaker mode to use in the recorded audio when writing
a movie (stereo, 5.1 surround or 7.1 surround).
- Video Quality: The image quality to use when writing a video to an OGV or
AVI file, between 0.01 and 1.0 (inclusive). Higher quality values result
in better-looking output at the cost of larger file sizes. Recommended quality
values are between 0.75 and 0.9. Even at quality 1.0, compression
remains lossy. This setting does not affect audio quality and is ignored when
writing to a PNG image sequence.
- Movie File: The output path for the movie. This can be absolute or
relative to the project root.
- Disable V-Sync: If enabled, requests V-Sync to be disabled when writing a
movie. This can speed up video writing if the hardware is fast enough to
render, encode and save the video at a framerate higher than the monitor's
refresh rate. This setting has no effect if the operating system or graphics
driver forces V-Sync with no way for applications to disable it.
- FPS: The rendered frames per second in the output movie. Higher values
result in smoother animation, at the cost of longer rendering times and larger
output file sizes. Most video hosting platforms do not support FPS values
higher than 60, but you can use a higher value and use that to generate motion
blur.
- Audio Quality: The audio quality to use when writing a video to an OGV
file, between -0.1 and 1.0 (inclusive). Higher quality values result
in better audio quality at the cost of very slightly larger file sizes.
Recommended quality values are between 0.3 and 0.5. Even at quality
1.0, compression remains lossy.
- Encoding Speed: The speed level to use when writing a video to an OGV
file. Faster speed levels have less compression efficiency. The image quality
stays barely the same.
- Keyframe Interval: Also known as GOP (Group Of Pictures), the maximum
number of inter-frames to use when writing to an OGV file. Higher values can
improve compression efficiency without quality loss but at the cost of slower
video seeks.

Note

When using the disabled or 2d stretch modes,
the output file's resolution is set by the window size. Make sure to resize
the window before the splash screen has ended. For this purpose, it's
recommended to adjust the
Display > Window > Size > Window Width Override and
Window Height Override advanced project settings.

See also Rendering at a higher resolution than the screen resolution.

## Quitting Movie Maker mode

To safely quit a project that is using Movie Maker mode, use the X button at the
top of the window, or call get_tree().quit() in a script. You can also use
the --quit-after N command line argument where N is the number of frames
to render before quitting.

Pressing F8 (Cmd + . on macOS) or pressing Ctrl + C on the
terminal running Godot is not recommended, as it will result in an
improperly formatted AVI file with no duration information. For PNG image
sequences, PNG images will not be negatively altered, but the associated WAV
file will still lack duration information. OGV files might end up with slightly
different duration video and audio tracks but still valid.

Some video players may still be able to play the AVI or WAV file with working
video and audio. However, software that makes use of the AVI or WAV file such as
video editors may not be able to open the file.
Using a video converter program
can help in those cases.

If you're using an AnimationPlayer to control a "main action" in the scene (such
as camera movement), you can enable the Movie Quit On Finish property on the
AnimationPlayer node in question. When enabled, this property will make Godot
quit on its own when an animation is done playing and the engine is running in
Movie Maker mode. Note that this property has no effect on looping animations.
Therefore, you need to make sure that the animation is set as non-looping.

## Using high-quality graphics settings

The movie feature tag can be used to override
specific project settings. This is useful to enable high-quality graphics settings
that wouldn't be fast enough to run in real-time speeds on your hardware.
Remember that putting every setting to its maximum value can still slow down
movie saving speed, especially when recording at higher resolutions. Therefore,
it's still recommended to only increase graphics settings if they make a meaningful
difference in the output image.

This feature tag can also be queried in a script to increase quality settings
that are set in the Environment resource. For example, to further improve SDFGI
detail and reduce light leaking:

```
extends Node3D
func _ready():
    if OS.has_feature("movie"):
        # When recording a movie, improve SDFGI cell density
        # without decreasing its maximum distance.
        get_viewport().world_3d.environment.sdfgi_min_cell_size *= 0.25
        get_viewport().world_3d.environment.sdfgi_cascades = 8
```

```
using Godot;
public partial class MyNode3D : Node3D
{
    public override void _Ready()
    {
        if (OS.HasFeature("movie"))
        {
            // When recording a movie, improve SDFGI cell density
            // without decreasing its maximum distance.
            GetViewport().World3D.Environment.SdfgiMinCellSize *= 0.25f;
            GetViewport().World3D.Environment.SdfgiCascades = 8;
        }
    }
}
```

## Rendering at a higher resolution than the screen resolution

The overall rendering quality can be improved significantly by rendering at high
resolutions such as 4K or 8K.

Note

For 3D rendering, Godot provides a Rendering > Scaling 3D > Scale
advanced project setting, which can be set above 1.0 to obtain
supersample antialiasing. The 3D rendering is then downsampled when it's
drawn on the viewport. This provides an expensive but high-quality form of
antialiasing, without increasing the final output resolution.

Consider using this project setting first, as it avoids slowing down movie
writing speeds and increasing output file size compared to actually
increasing the output resolution.

If you wish to render 2D at a higher resolution, or if you actually need the
higher raw pixel output for 3D rendering, you can increase the resolution above
what the screen allows.

By default, Godot uses the disabled stretch modes
in projects. If using disabled or canvas_items stretch mode,
the window size dictates the output video resolution.

On the other hand, if the project is configured to use the viewport stretch
mode, the viewport resolution dictates the output video resolution. The viewport
resolution is set using the Display > Window > Size > Viewport Width and
Viewport Height project settings. This can be used to render a video at a
higher resolution than the screen resolution.

To make the window smaller during recording without affecting the output video
resolution, you can set the Display > Window > Size > Window Width Override
and Window Height Override advanced project settings to values greater than
0.

To apply a resolution override only when recording a movie, you can override
those settings with the movie feature tag.

## Post-processing steps

Some common post-processing steps are listed below.

Note

When using several post-processing steps, try to perform all of them in a
single FFmpeg command. This will save encoding time and improve quality by
avoiding multiple lossy encoding steps.

### Converting OGV/AVI video to MP4

While some platforms such as YouTube support uploading the AVI file directly, many
others will require a conversion step beforehand. HandBrake [https://handbrake.fr/]
(GUI) and FFmpeg [https://ffmpeg.org/] (CLI) are popular open source tools
for this purpose. FFmpeg has a steeper learning curve, but it's more powerful.

The command below converts an OGV/AVI video to an MP4 (H.264) video with a
Constant Rate Factor (CRF) of 15. This results in a relatively large file, but
is well-suited for platforms that will re-encode your videos to reduce their
size (such as most video sharing websites):

```gdscript
ffmpeg -i input.avi -crf 15 output.mp4
```

To get a smaller file at the cost of quality, increase the CRF value in the
above command.

To get a file with a better size/quality ratio (at the cost of slower encoding
times), add -preset veryslow before -crf 15 in the above command. On the
contrary, -preset veryfast can be used to achieve faster encoding at the
cost of a worse size/quality ratio.

### Converting PNG image sequence + WAV audio to a video

If you chose to record a PNG image sequence with a WAV file beside it,
you need to convert it to a video before you can use it elsewhere.

The filename for the PNG image sequence generated by Godot always contains 8
digits, starting at 0 with zero-padded numbers. If you specify an output
path folder/example.png, Godot will write folder/example00000000.png,
folder/example00000001.png, and so on in that folder. The audio will be saved
at folder/example.wav.

The FPS is specified using the -r argument. It should match the FPS
specified during recording. Otherwise, the video will appear to be slowed down
or sped up, and audio will be out of sync with the video.

```gdscript
ffmpeg -r 60 -i input%08d.png -i input.wav -crf 15 output.mp4
```

If you recorded a PNG image sequence with transparency enabled, you need to use
a video format that supports storing transparency. MP4/H.264 doesn't support
storing transparency, so you can use WebM/VP9 as an alternative:

```gdscript
ffmpeg -r 60 -i input%08d.png -i input.wav -c:v libvpx-vp9 -crf 15 -pix_fmt yuva420p output.webm
```

### Cutting video

You can trim parts of the video you don't want to keep after the video is
recorded. For example, to discard everything before 12.1 seconds and keep
only 5.2 seconds of video after that point:

```gdscript
ffmpeg -i input.avi -ss 00:00:12.10 -t 00:00:05.20 -crf 15 output.mp4
```

Cutting videos can also be done with the GUI tool
LosslessCut [https://losslesscut.app/].

### Resizing video

The following command resizes a video to be 1080 pixels tall (1080p),
while preserving its existing aspect ratio:

```gdscript
ffmpeg -i input.avi -vf "scale=-1:1080" -crf 15 output.mp4
```

### Reducing framerate

The following command changes a video's framerate to 30 FPS, dropping some of
the original frames if there are more in the input video:

```gdscript
ffmpeg -i input.avi -r 30 -crf 15 output.mp4
```

### Generating accumulation motion blur with FFmpeg

Godot does not have built-in support for motion blur, but it can still be
created in recorded videos.

If you record the video at a multiple of the original framerate, you can blend
the frames together then reduce the frameate to produce a video with
accumulation motion blur. This motion blur can look very good, but it can take
a long time to generate since you have to render many more frames per second (on
top of the time spent on post-processing).

Example with a 240 FPS source video, generating 4× motion blur and decreasing
its output framerate to 60 FPS:

```gdscript
ffmpeg -i input.avi -vf "tmix=frames=4, fps=60" -crf 15 output.mp4
```

This also makes effects that converge over several frames (such as temporal
antialiasing, SDFGI and volumetric fog) converge faster and therefore look
better, since they'll be able to work with more data at a given time.
See Reducing framerate if you want to get this benefit
without adding motion blur.
