# Physics introduction

In game development, you often need to know when two objects in the game
intersect or come into contact. This is known as collision detection.
When a collision is detected, you typically want something to happen. This
is known as collision response.

Godot offers a number of collision objects in 2D and 3D to provide both collision detection
and response. Trying to decide which one to use for your project can be confusing.
You can avoid problems and simplify development if you understand how each works
and what their pros and cons are.

In this guide, you will learn:

- Godot's four collision object types
- How each collision object works
- When and why to choose one type over another

Note

This document's examples will use 2D objects. Every 2D physics object
and collision shape has a direct equivalent in 3D and in most cases
they work in much the same way.

Warning

Physics in Godot, regardless of physics engine, is not deterministic,
the nature of physics engine determinism is very complex and has to do with many factors,
this means physics is not guaranteed to run the same way for seemingly identical situations.

## Collision objects

Godot offers four kinds of collision objects which all extend CollisionObject2D.
The last three listed below are physics bodies and additionally extend PhysicsBody2D.

- Area2DArea2D nodes provide detection and influence. They can detect when
objects overlap and can emit signals when bodies enter or exit. An Area2D
can also be used to override physics properties, such as gravity or damping,
in a defined area.
- StaticBody2DA static body is one that is not moved by the physics engine. It participates
in collision detection, but does not move in response to the collision. They
are most often used for objects that are part of the environment or that do
not need to have any dynamic behavior.
- RigidBody2DThis is the node that implements simulated 2D physics. You do not control a
RigidBody2D directly, but instead you apply forces to it (gravity, impulses,
etc.) and the physics engine calculates the resulting movement.
Read more about using rigid bodies.
- CharacterBody2DA body that provides collision detection, but no physics. All movement and
collision response must be implemented in code.

### Physics material

Static bodies and rigid bodies can be configured to use a PhysicsMaterial. This allows adjusting the friction and bounce of an object,
and set if it's absorbent and/or rough.

### Collision shapes

A physics body can hold any number of Shape2D objects
as children. These shapes are used to define the object's collision bounds
and to detect contact with other objects.

Note

In order to detect collisions, at least one Shape2D must be
assigned to the object.

The most common way to assign a shape is by adding a CollisionShape2D
or CollisionPolygon2D as a child of the object.
These nodes allow you to draw the shape directly in the editor workspace.

Important

Be careful to never scale your collision shapes in the editor.
The "Scale" property in the Inspector should remain (1, 1). When changing
the size of the collision shape, you should always use the size handles, not
the Node2D scale handles. Scaling a shape can result in unexpected
collision behavior.

![../../_images/player_coll_shape.png](../../_images/player_coll_shape.png)

### Physics process callback

The physics engine runs at a fixed rate (a default of 60 iterations per second). This rate
is typically different from the frame rate which fluctuates based on what is rendered and
available resources.

It is important that all physics related code runs at this fixed rate. Therefore Godot
differentiates between physics and idle processing.
Code that runs each frame is called idle processing and code that runs on each physics
tick is called physics processing. Godot provides two different callbacks, one for each
of those processing rates.

The physics callback, Node._physics_process(),
is called before each physics step. Any code that needs to access a body's properties should
be run in here. This method will be passed a delta
parameter, which is a floating-point number equal to the time passed in
seconds since the last step. When using the default 60 Hz physics update rate,
it will typically be equal to 0.01666... (but not always, see below).

Note

It's recommended to always use the delta parameter when relevant in your
physics calculations, so that the game behaves correctly if you change the
physics update rate or if the player's device can't keep up.

### Collision layers and masks

One of the most powerful, but frequently misunderstood, collision features
is the collision layer system. This system allows you to build up complex
interactions between a variety of objects. The key concepts are layers
and masks. Each CollisionObject2D has 32 different physics layers
it can interact with.

Let's look at each of the properties in turn:

- collision_layerThis describes the layers that the object appears in. By default, all
bodies are on layer 1.
- collision_maskThis describes what layers the body will scan for collisions. If an
object isn't in one of the mask layers, the body will ignore it. By default,
all bodies scan layer 1.

These properties can be configured via code, or by editing them in the Inspector.

Keeping track of what you're using each layer for can be difficult, so you
may find it useful to assign names to the layers you're using. Names can
be assigned in Project Settings > Layer Names > 2D Physics.

![../../_images/physics_layer_names.png](../../_images/physics_layer_names.png)

#### GUI example

You have four node types in your game: Walls, Player, Enemy, and Coin. Both
Player and Enemy should collide with Walls. The Player node should detect
collisions with both Enemy and Coin, but Enemy and Coin should ignore each
other.

Start by naming layers 1-4 "walls", "player", "enemies", and "coins" and
place each node type in its respective layer using the "Layer" property.
Then set each node's "Mask" property by selecting the layers it should
interact with. For example, the Player's settings would look like this:

![../../_images/player_collision_layers.png](../../_images/player_collision_layers.png)

![../../_images/player_collision_mask.png](../../_images/player_collision_mask.png)

#### Code example

In function calls, layers are specified as a bitmask. Where a function enables
all layers by default, the layer mask will be given as 0xffffffff. Your code
can use binary, hexadecimal, or decimal notation for layer masks, depending
on your preference.

The code equivalent of the above example where layers 1, 3 and 4 were enabled
would be as follows:

```gdscript
# Example: Setting mask value for enabling layers 1, 3 and 4
# Binary - set the bit corresponding to the layers you want to enable (1, 3, and 4) to 1, set all other bits to 0.
# Note: Layer 32 is the first bit, layer 1 is the last. The mask for layers 4, 3 and 1 is therefore:
0b00000000_00000000_00000000_00001101
# (This can be shortened to 0b1101)
# Hexadecimal equivalent (1101 binary converted to hexadecimal).
0x000d
# (This value can be shortened to 0xd.)
# Decimal - Add the results of 2 to the power of (layer to be enabled - 1).
# (2^(1-1)) + (2^(3-1)) + (2^(4-1)) = 1 + 4 + 8 = 13
#
# We can use the `<<` operator to shift the bit to the left by the layer number we want to enable.
# This is a faster way to multiply by powers of 2 than `pow()`.
# Additionally, we use the `|` (binary OR) operator to combine the results of each layer.
# This ensures we don't add the same layer multiple times, which would behave incorrectly.
(1 << 1 - 1) | (1 << 3 - 1) | (1 << 4 - 1)
# The above can alternatively be written as:
# pow(2, 1 - 1) + pow(2, 3 - 1) + pow(2, 4 - 1)
```

You can also set bits independently by calling set_collision_layer_value(layer_number, value)
or set_collision_mask_value(layer_number, value) on any given CollisionObject2D as follows:

```gdscript
# Example: Setting mask value to enable layers 1, 3, and 4.
var collider: CollisionObject2D = $CollisionObject2D  # Any given collider.
collider.set_collision_mask_value(1, true)
collider.set_collision_mask_value(3, true)
collider.set_collision_mask_value(4, true)
```

Export annotations can be used to export bitmasks in the editor with a user-friendly GUI:

```gdscript
@export_flags_2d_physics var layers_2d_physics
```

Additional export annotations are available for render and navigation layers, in both 2D and 3D. See Exporting bit flags.

## Area2D

Area nodes provide detection and influence. They can detect when
objects overlap and emit signals when bodies enter or exit. Areas can also
be used to override physics properties, such as gravity or damping, in a
defined area.

There are three main uses for Area2D:

- Overriding physics parameters (such as gravity) in a given region.
- Detecting when other bodies enter or exit a region or what bodies are currently in a region.
- Checking other areas for overlap.

By default, areas also receive mouse and touchscreen input.

## StaticBody2D

A static body is one that is not moved by the physics engine. It participates
in collision detection, but does not move in response to the collision. However,
it can impart motion or rotation to a colliding body as if it were moving,
using its constant_linear_velocity and constant_angular_velocity properties.

StaticBody2D nodes are most often used for objects that are part of the environment
or that do not need to have any dynamic behavior.

Example uses for StaticBody2D:

- Platforms (including moving platforms)
- Conveyor belts
- Walls and other obstacles

## RigidBody2D

This is the node that implements simulated 2D physics. You do not control a
RigidBody2D directly. Instead, you apply forces
to it and the physics engine calculates the resulting movement, including
collisions with other bodies, and collision responses, such as bouncing,
rotating, etc.

You can modify a rigid body's behavior via properties such as "Mass",
"Friction", or "Bounce", which can be set in the Inspector.

The body's behavior is also affected by the world's properties, as set in
Project Settings > Physics, or by entering an Area2D
that is overriding the global physics properties.

When a rigid body is at rest and hasn't moved for a while, it goes to sleep.
A sleeping body acts like a static body, and its forces are not calculated by
the physics engine. The body will wake up when forces are applied, either by
a collision or via code.

### Using RigidBody2D

One of the benefits of using a rigid body is that a lot of behavior can be had
"for free" without writing any code. For example, if you were making an
"Angry Birds"-style game with falling blocks, you would only need to create
RigidBody2Ds and adjust their properties. Stacking, falling, and bouncing would
automatically be calculated by the physics engine.

However, if you do wish to have some control over the body, you should take
care - altering the position, linear_velocity, or other physics properties
of a rigid body can result in unexpected behavior. If you need to alter any
of the physics-related properties, you should use the _integrate_forces()
callback instead of _physics_process(). In this callback, you have access
to the body's PhysicsDirectBodyState2D,
which allows for safely changing properties and synchronizing them with
the physics engine.

For example, here is the code for an "Asteroids" style spaceship:

```
extends RigidBody2D
var thrust = Vector2(0, -250)
var torque = 20000
func _integrate_forces(state):
    if Input.is_action_pressed("ui_up"):
        state.apply_force(thrust.rotated(rotation))
    else:
        state.apply_force(Vector2())
    var rotation_direction = 0
    if Input.is_action_pressed("ui_right"):
        rotation_direction += 1
    if Input.is_action_pressed("ui_left"):
        rotation_direction -= 1
    state.apply_torque(rotation_direction * torque)
```

```
using Godot;
public partial class Spaceship : RigidBody2D
{
    private Vector2 _thrust = new Vector2(0, -250);
    private float _torque = 20000;
    public override void _IntegrateForces(PhysicsDirectBodyState2D state)
    {
        if (Input.IsActionPressed("ui_up"))
        {
            state.ApplyForce(_thrust.Rotated(Rotation));
        }
        else
        {
            state.ApplyForce(new Vector2());
        }
        var rotationDir = 0;
        if (Input.IsActionPressed("ui_right"))
        {
            rotationDir += 1;
        }
        if (Input.IsActionPressed("ui_left"))
        {
            rotationDir -= 1;
        }
        state.ApplyTorque(rotationDir * _torque);
    }
}
```

Note that we are not setting the linear_velocity or angular_velocity
properties directly, but rather applying forces (thrust and torque) to
the body and letting the physics engine calculate the resulting movement.

Note

When a rigid body goes to sleep, the _integrate_forces()
function will not be called. To override this behavior, you will
need to keep the body awake by creating a collision, applying a
force to it, or by disabling the can_sleep
property. Be aware that this can have a negative effect on performance.

### Contact reporting

By default, rigid bodies do not keep track of contacts, because this can
require a huge amount of memory if many bodies are in the scene. To enable
contact reporting, set the max_contacts_reported
property to a non-zero value. The contacts can then be obtained via
PhysicsDirectBodyState2D.get_contact_count()
and related functions.

Contact monitoring via signals can be enabled via the contact_monitor
property. See RigidBody2D for the list of available
signals.

## CharacterBody2D

CharacterBody2D bodies detect collisions with
other bodies, but are not affected by physics properties like gravity or friction.
Instead, they must be controlled by the user via code. The physics engine will
not move a character body.

When moving a character body, you should not set its position directly.
Instead, you use the move_and_collide() or move_and_slide() methods.
These methods move the body along a given vector, and it will instantly stop
if a collision is detected with another body. After the body has collided,
any collision response must be coded manually.

### Character collision response

After a collision, you may want the body to bounce, to slide along a wall,
or to alter the properties of the object it hit. The way you handle collision
response depends on which method you used to move the CharacterBody2D.

#### move_and_collide

When using move_and_collide(), the function returns a
KinematicCollision2D object, which contains
information about the collision and the colliding body. You can use this
information to determine the response.

For example, if you want to find the point in space where the collision
occurred:

```
extends PhysicsBody2D
var velocity = Vector2(250, 250)
func _physics_process(delta):
    var collision_info = move_and_collide(velocity * delta)
    if collision_info:
        var collision_point = collision_info.get_position()
```

```
using Godot;
public partial class Body : PhysicsBody2D
{
    private Vector2 _velocity = new Vector2(250, 250);
    public override void _PhysicsProcess(double delta)
    {
        var collisionInfo = MoveAndCollide(_velocity * (float)delta);
        if (collisionInfo != null)
        {
            var collisionPoint = collisionInfo.GetPosition();
        }
    }
}
```

Or to bounce off of the colliding object:

```
extends PhysicsBody2D
var velocity = Vector2(250, 250)
func _physics_process(delta):
    var collision_info = move_and_collide(velocity * delta)
    if collision_info:
        velocity = velocity.bounce(collision_info.get_normal())
```

```
using Godot;
public partial class Body : PhysicsBody2D
{
    private Vector2 _velocity = new Vector2(250, 250);
    public override void _PhysicsProcess(double delta)
    {
        var collisionInfo = MoveAndCollide(_velocity * (float)delta);
        if (collisionInfo != null)
        {
            _velocity = _velocity.Bounce(collisionInfo.GetNormal());
        }
    }
}
```

#### move_and_slide

Sliding is a common collision response; imagine a player moving along walls
in a top-down game or running up and down slopes in a platformer. While it's
possible to code this response yourself after using move_and_collide(),
move_and_slide() provides a convenient way to implement sliding movement
without writing much code.

Warning

move_and_slide() automatically includes the timestep in its
calculation, so you should not multiply the velocity vector
by delta. This does not apply to gravity as it is an
acceleration and is time dependent, and needs to be scaled by
delta.

For example, use the following code to make a character that can walk along
the ground (including slopes) and jump when standing on the ground:

```
extends CharacterBody2D
var run_speed = 350
var jump_speed = -1000
var gravity = 2500
func get_input():
    velocity.x = 0
    var right = Input.is_action_pressed('ui_right')
    var left = Input.is_action_pressed('ui_left')
    var jump = Input.is_action_just_pressed('ui_select')
    if is_on_floor() and jump:
        velocity.y = jump_speed
    if right:
        velocity.x += run_speed
    if left:
        velocity.x -= run_speed
func _physics_process(delta):
    velocity.y += gravity * delta
    get_input()
    move_and_slide()
```

```
using Godot;
public partial class Body : CharacterBody2D
{
    private float _runSpeed = 350;
    private float _jumpSpeed = -1000;
    private float _gravity = 2500;
    private void GetInput()
    {
        var velocity = Velocity;
        velocity.X = 0;
        var right = Input.IsActionPressed("ui_right");
        var left = Input.IsActionPressed("ui_left");
        var jump = Input.IsActionPressed("ui_select");
        if (IsOnFloor() && jump)
        {
            velocity.Y = _jumpSpeed;
        }
        if (right)
        {
            velocity.X += _runSpeed;
        }
        if (left)
        {
            velocity.X -= _runSpeed;
        }
        Velocity = velocity;
    }
    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;
        velocity.Y += _gravity * (float)delta;
        Velocity = velocity;
        GetInput();
        MoveAndSlide();
    }
}
```

See Kinematic character (2D) for more details on using move_and_slide(),
including a demo project with detailed code.
# Using Jolt Physics

## Introduction

The Jolt physics engine was added as an alternative to the existing Godot Physics
physics engine in 4.4. Jolt is developed by Jorrit Rouwe with a focus on games and
VR applications. Previously it was available as an extension but is now built into
Godot. By default, new projects will use it as the physics engine.

The existing extension is now considered in maintenance mode. That means bug fixes
will be merged, and it will be kept compatible with new versions of Godot until
the built-in module has feature parity with the extension. The only thing missing at
this point is related joints, which you can read about on this page. The extension
can be found here on GitHub [https://github.com/godot-jolt/godot-jolt] and in
Godot's asset library.

To change the 3D physics engine to be Jolt Physics, set
Project Settings > Physics > 3D > Physics Engine
to Jolt Physics. Once you've done that, click the Save & Restart button.
When the editor opens again, 3D scenes should now be using Jolt for physics.

## Notable differences to Godot Physics

There are many differences between the existing Godot Physics engine and Jolt.

### Joint properties

The current interfaces for the 3D joint nodes don't quite line up with the interface
of Jolt's own joints. As such, there are a number of joint properties that are not
supported, mainly ones related to configuring the joint's soft limits.

The unsupported properties are:

- PinJoint3D: bias, damping, impulse_clamp
- HingeJoint3D: bias, softness, relaxation
- SliderJoint3D: angular_\*, \*_limit/softness, \*_limit/restitution, \*_limit/damping
- ConeTwistJoint3D: bias, relaxation, softness
- Generic6DOFJoint3D: *_limit_*/softness, *_limit_*/restitution, *_limit_*/damping, *_limit_*/erp

Currently a warning is emitted if you set these properties to anything but their
default values.

### Single-body joints

You can, in Godot, omit one of the joint bodies for a two-body joint and effectively
have "the world" be the other body. However, the node path that you assign your body
to (node_a vs node_b)
is ignored. Godot Physics will always behave as if you
assigned it to node_a, and since node_a is also what defines the frame of reference
for the joint limits, you end up with inverted limits and a potentially strange
limit shape, especially if your limits allow both linear and angular degrees of
freedom.

Jolt will behave as if you assigned the body to node_b instead, with node_a
representing "the world". There is a project setting called Physics > Jolt Physics 3D > Joints > World Node
that lets you toggle this behavior, if you need compatibility for an existing project.

### Collision margins

Jolt (and other similar physics engines) uses something that Jolt refers to as
"convex radius" to help improve the performance and behavior of the types of
collision detection that Jolt relies on for convex shapes. Other physics engines
(Godot included) might refer to these as "collision margins" instead. Godot exposes
these as the margin property on every Shape3D-derived class, but Godot Physics
itself does not use them for anything.

What these collision margins sometimes do in other engines (as described in Godot's
documentation) is effectively add a "shell" around the shape, slightly increasing
its size while also rounding off any edges/corners. In Jolt however, these margins
are first used to shrink the shape, and then the "shell" is applied, resulting in
edges/corners being similarly rounded off, but without increasing the size of the
shape.

To prevent having to tweak this margin property manually, since its default value
can be problematic for smaller shapes, the Jolt module exposes a project setting
called Physics > Jolt Physics 3D > Collisions > Collision Margin Fraction
which is multiplied with the smallest axis of the shape's AABB to calculate the
actual margin. The margin property of the shape is then instead used as an upper
bound.

These margins should, for most use-cases, be more or less transparent, but can
sometimes result in odd collision normals when performing shape queries. You can
lower the above mentioned project setting to mitigate some of this, including
setting it to 0.0, but too small of a margin can also cause odd collision results,
so is generally not recommended.

### Baumgarte stabilization

Baumgarte stabilization is a method to resolve penetrating bodies and push them to a
state where they are just touching. In Godot Physics this works like a spring. This
means that bodies can accelerate and may cause the bodies to overshoot and separate
completely. With Jolt, the stabilization is only applied to the position and not to
the velocity of the body. This means it cannot overshoot but it may take longer to
resolve the penetration.

The strength of this stabilization can be tweaked using the project setting
Physics > Jolt Physics 3D > Simulation > Baumgarte Stabilization Factor.
Setting this project setting to 0.0 will turn Baumgarte stabilization off.
Setting it to 1.0 will resolve penetration in 1 simulation step. This is fast
but often also unstable.

### Ghost collisions

Jolt employs two techniques to mitigate ghost collisions, meaning collisions with
internal edges of shapes/bodies that result in collision normals that oppose the
direction of movement.

The first technique, called "active edge detection", marks edges of triangles in
ConcavePolygonShape3D or HeightMapShape3D as either "active" or "inactive", based on
the angle to the neighboring triangle. When a collision happens with an inactive
edge the collision normal will be replaced with the triangle's normal instead, to
lessen the effect of ghost collisions.

The angle threshold for this active edge detection is configurable through the
project setting Physics >Jolt Physics 3D > Collisions > Active Edge Threshold.

The second technique, called "enhanced internal edge removal", instead adds runtime
checks to detect whether an edge is active or inactive, based on the contact points
of the two bodies. This has the benefit of applying not only to collisions with
ConcavePolygonShape3D and HeightMapShape3D, but also edges between any shapes within
the same body.

Enhanced internal edge removal can be toggled on and off for the various contexts to
which it's applied, using the Physics >Jolt Physics 3D > Simulation > Use Enhanced Internal Edge Removal,
project setting, and the similar settings for queries
and motion queries.

Note that neither the active edge detection nor enhanced internal edge removal apply
when dealing with ghost collisions between two different bodies.

### Memory usage

Jolt uses a stack allocator for temporary allocations within its simulation step.
This stack allocator requires allocating a set amount of memory up front, which can
be configured using the Physics > Jolt Physics 3D > Limits > Temporary Memory Buffer Size
project setting.

### Ray-cast face index

The face_index property returned in the results of intersect_ray()
and RayCast3D will by default always be -1 with Jolt. The project setting Physics > Jolt Physics 3D > Queries > Enable Ray Cast Face Index
will enable them.

Note that enabling this setting will increase the memory requirement of ConcavePolygonShape3D
with about 25%.

### Kinematic RigidBody3D contacts

When using Jolt, a RigidBody3D frozen with FREEZE_MODE_KINEMATIC
will by default not report contacts from collisions with other static/kinematic
bodies, for performance reasons, even when setting a non-zero max_contacts_reported.
If you have many/large kinematic bodies overlapping with complex static geometry,
such as ConcavePolygonShape3D or HeightMapShape3D, you can
end up wasting a significant amount of CPU performance and memory without realizing
it.

For this reason this behavior is opt-in through the project setting
Physics > Jolt Physics 3D > Simulation > Generate All Kinematic Contacts.

### Contact impulses

Due to limitations internal to Jolt, the contact impulses provided by PhysicsDirectBodyState3D.get_contact_impulse()
are estimated ahead of time based on things like the contact manifold and velocities
of the colliding bodies. This means that the reported impulses will only be accurate
in cases where the two bodies in question are not colliding with any other bodies.

### Area3D and SoftBody3D

Jolt supports the same type of interactions between SoftBody3D and
Area3D as Godot Physics, such as the wind and gravity properties found
on Area3D. Unlike Godot Physics however, Jolt also supports the various
overlap signals and methods found on Area3D, for when a SoftBody3D
enters or exits an overlap with it, such as body_entered.

To revert back to the behavior of Godot Physics, where no overlap signals are
emitted, you need to configure the area's collision_mask
such that there's no overlap with the soft body's collision_layer.
You can also filter out any SoftBody3D in the signal connection yourself.

### WorldBoundaryShape3D

WorldBoundaryShape3D, which is meant to represent an infinite plane, is
implemented a bit differently in Jolt compared to Godot Physics. Both engines have
an upper limit for how big the effective size of this plane can be, but this size is
much smaller when using Jolt, in order to avoid precision issues.

You can configure this size using the Physics > Jolt Physics 3D > Limits > World Boundary Shape Size
project setting.

## Notable differences to the Godot Jolt extension

While the built-in Jolt module is largely a straight port of the Godot Jolt
extension, there are a few things that are different.

### Project settings

All project settings have been moved from the physics/jolt_3d category to
physics/jolt_physics_3d.

On top of that, there's been some renaming and refactoring of the individual project
settings as well. These include:

- sleep/enabled is now simulation/allow_sleep.
- sleep/velocity_threshold is now simulation/sleep_velocity_threshold.
- sleep/time_threshold is now simulation/sleep_time_threshold.
- collisions/use_shape_margins is now collisions/collision_margin_fraction,
where a value of 0 is equivalent to disabling it.
- collisions/use_enhanced_internal_edge_removal is now simulation/use_enhanced_internal_edge_removal.
- collisions/areas_detect_static_bodies is now simulation/areas_detect_static_bodies.
- collisions/report_all_kinematic_contacts is now simulation/generate_all_kinematic_contacts.
- collisions/soft_body_point_margin is now simulation/soft_body_point_radius.
- collisions/body_pair_cache_enabled is now simulation/body_pair_contact_cache_enabled.
- collisions/body_pair_cache_distance_threshold is now simulation/body_pair_contact_cache_distance_threshold.
- collisions/body_pair_cache_angle_threshold is now simulation/body_pair_contact_cache_angle_threshold.
- continuous_cd/movement_threshold is now simulation/continuous_cd_movement_threshold,
but expressed as a fraction instead of a percentage.
- continuous_cd/max_penetration is now simulation/continuous_cd_max_penetration,
but expressed as a fraction instead of a percentage.
- kinematics/use_enhanced_internal_edge_removal is now motion_queries/use_enhanced_internal_edge_removal.
- kinematics/recovery_iterations is now motion_queries/recovery_iterations,
but expressed as a fraction instead of a percentage.
- kinematics/recovery_amount is now motion_queries/recovery_amount.
- queries/use_legacy_ray_casting has been removed.
- solver/position_iterations is now simulation/position_steps.
- solver/velocity_iterations is now simulation/velocity_steps.
- solver/position_correction is now simulation/baumgarte_stabilization_factor,
but expressed as a fraction instead of a percentage.
- solver/active_edge_threshold is now collisions/active_edge_threshold.
- solver/bounce_velocity_threshold is now simulation/bounce_velocity_threshold.
- solver/contact_speculative_distance is now simulation/speculative_contact_distance.
- solver/contact_allowed_penetration is now simulation/penetration_slop.
- limits/max_angular_velocity is now stored as radians instead.
- limits/max_temporary_memory is now limits/temporary_memory_buffer_size.

### Joint nodes

The joint nodes that are exposed in the Godot Jolt extension (JoltPinJoint3D,
JoltHingeJoint3D, JoltSliderJoint3D, JoltConeTwistJoint3D, and JoltGeneric6DOFJoint)
have not been included in the Jolt module.

### Thread safety

Unlike the Godot Jolt extension, the Jolt module does have thread-safety,
including support for the Physics > 3D > Run On Separate Thread
project setting. However this has not been tested very thoroughly, so it should be
considered experimental.
# Using RigidBody

## What is a rigid body?

A rigid body is one that is directly controlled by the physics engine in order to simulate the behavior of physical objects.
In order to define the shape of the body, it must have one or more Shape3D objects assigned. Note that setting the position of these shapes will affect the body's center of mass.

## How to control a rigid body

A rigid body's behavior can be altered by setting its properties, such as mass and weight.
A physics material needs to be added to the rigid body to adjust its friction and bounce,
and set if it's absorbent and/or rough. These properties can be set in the Inspector or via code.
See RigidBody3D and PhysicsMaterial for
the full list of properties and their effects.

There are several ways to control a rigid body's movement, depending on your desired application.

If you only need to place a rigid body once, for example to set its initial location, you can use the methods provided by the Node3D node, such as set_global_transform() or look_at(). However, these methods cannot be called every frame or the physics engine will not be able to correctly simulate the body's state.
As an example, consider a rigid body that you want to rotate so that it points towards another object. A common mistake when implementing this kind of behavior is to use look_at() every frame, which breaks the physics simulation. Below, we'll demonstrate how to implement this correctly.

The fact that you can't use set_global_transform() or look_at() methods doesn't mean that you can't have full control of a rigid body. Instead, you can control it by using the _integrate_forces() callback. In this method, you can add forces, apply impulses, or set the velocity in order to achieve any movement you desire.

## The "look at" method

As described above, using the Node3D's look_at() method can't be used each frame to follow a target.
Here is a custom look_at() method called look_follow() that will work with rigid bodies:

```
extends RigidBody3D
var speed: float = 0.1
func look_follow(state: PhysicsDirectBodyState3D, current_transform: Transform3D, target_position: Vector3) -> void:
    var forward_local_axis: Vector3 = Vector3(1, 0, 0)
    var forward_dir: Vector3 = (current_transform.basis * forward_local_axis).normalized()
    var target_dir: Vector3 = (target_position - current_transform.origin).normalized()
    var local_speed: float = clampf(speed, 0, acos(forward_dir.dot(target_dir)))
    if forward_dir.dot(target_dir) > 1e-4:
        state.angular_velocity = local_speed * forward_dir.cross(target_dir) / state.step
func _integrate_forces(state):
    var target_position = $my_target_node3d_node.global_transform.origin
    look_follow(state, global_transform, target_position)
```

```
using Godot;
public partial class MyRigidBody3D : RigidBody3D
{
    private float _speed = 0.1f;
    private void LookFollow(PhysicsDirectBodyState3D state, Transform3D currentTransform, Vector3 targetPosition)
    {
        Vector3 forwardLocalAxis = new Vector3(1, 0, 0);
        Vector3 forwardDir = (currentTransform.Basis * forwardLocalAxis).Normalized();
        Vector3 targetDir = (targetPosition - currentTransform.Origin).Normalized();
        float localSpeed = Mathf.Clamp(_speed, 0.0f, Mathf.Acos(forwardDir.Dot(targetDir)));
        if (forwardDir.Dot(targetDir) > 1e-4)
        {
            state.AngularVelocity = forwardDir.Cross(targetDir) * localSpeed / state.Step;
        }
    }
    public override void _IntegrateForces(PhysicsDirectBodyState3D state)
    {
        Vector3 targetPosition = GetNode("MyTargetNode3DNode").GlobalTransform.Origin;
        LookFollow(state, GlobalTransform, targetPosition);
    }
}
```

This method uses the rigid body's angular_velocity property to rotate the body.
The axis to rotate around is given by the cross product between the current forward direction and the direction one wants to look in.
The clamp is a simple method used to prevent the amount of rotation from going past the direction which is wanted to be looked in,
as the total amount of rotation needed is given by the arccosine of the dot product.
This method can be used with axis_lock_angular_* as well. If more precise control is needed, solutions such as ones relying on Quaternion may be required,
as discussed in Using 3D transforms.
# Using Area2D

## Introduction

Godot offers a number of collision objects to provide both collision detection
and response. Trying to decide which one to use for your project can be confusing.
You can avoid problems and simplify development if you understand how each of them
works and what their pros and cons are. In this tutorial, we'll look at the
Area2D node and show some examples of how it can be used.

Note

This document assumes you're familiar with Godot's various physics
bodies. Please read Physics introduction first.

## What is an area?

An Area2D defines a region of 2D space. In this space you can detect other
CollisionObject2D nodes overlapping, entering,
and exiting. Areas also allow for overriding local physics properties. We'll
explore each of these functions below.

## Area properties

Areas have many properties you can use to customize their behavior.

![../../_images/area2d_properties.png](../../_images/area2d_properties.png)

The Gravity, Linear Damp, and Angular Damp sections
are used to configure the area's physics override behavior.
We'll look at how to use those in the Area influence section below.

Monitoring and Monitorable are used to enable and disable the area.

The Audio Bus section allows you to override audio in the area, for example to
apply an audio effect when the player moves through.

Note that Area2D extends CollisionObject2D, so it
also provides properties inherited from that class.
The Collision section of CollisionObject2D is where you configure the
area's collision layer(s) and mask(s).

## Overlap detection

Perhaps the most common use of Area2D nodes is for contact and overlap detection.
When you need to know that two objects have touched, but don't need physical
collision, you can use an area to notify you of the contact.

For example, let's say we're making a coin for the player to pick up. The coin is
not a solid object - the player can't stand on it or push it - we just want it
to disappear when the player touches it.

Here's the node setup for the coin:

![../../_images/area2d_coin_nodes.png](../../_images/area2d_coin_nodes.png)

To detect the overlap, we'll connect the appropriate signal on the Area2D. Which
signal to use depends on the player's node type. If the player is another area,
use area_entered. However, let's assume our player is a CharacterBody2D
(and therefore a CollisionObject2D type), so we'll connect the
body_entered signal.

Note

If you're not familiar with using signals, see Using signals for
an introduction.

```
extends Area2D
func _on_coin_body_entered(body):
    queue_free()
```

```
using Godot;
public partial class Coin : Area2D
{
    private void OnCoinBodyEntered(PhysicsBody2D body)
    {
        QueueFree();
    }
}
```

Now our player can collect the coins!

Some other usage examples:

- Areas are great for bullets and other projectiles that hit and deal damage, but don't need any other physics such as bouncing.
- Use a large circular area around an enemy to define its "detect" radius. When the player is outside the area, the enemy can't "see" it.
- "Security cameras" - In a large level with multiple cameras, attach areas to each camera and activate them when the player enters.

See the Your first 2D game for an example of using Area2D in a game.

## Area influence

The second major use for area nodes is to alter physics. By default, the area
won't do this, but you can enable this with the Space Override property. When
areas overlap, they are processed in Priority order (higher priority areas are
processed first). There are four options for override:

- Combine - The area adds its values to what has been calculated so far.
- Replace - The area replaces physics properties, and lower priority areas are ignored.
- Combine-Replace - The area adds its gravity/damping values to whatever has been calculated so far (in priority order), ignoring any lower priority areas.
- Replace-Combine - The area replaces any gravity/damping calculated so far, but keeps calculating the rest of the areas.

Using these properties, you can create very complex behavior with multiple
overlapping areas.

The physics properties that can be overridden are:

- Gravity - Gravity's strength inside the area.
- Gravity Direction - This vector does not need to be normalized.
- Linear Damp - How quickly objects stop moving - linear velocity lost per second.
- Angular Damp - How quickly objects stop spinning - angular velocity lost per second.

### Point gravity

The Gravity Point property allows you to create an "attractor". Gravity in the
area will be calculated towards a point, given by the Point Center property.
Values are relative to the Area2D, so for example using (0, 0) will attract
objects to the center of the area.

### Examples

The example project attached below has three areas demonstrating physics
override.

![../../_images/area2d_override.gif](../../_images/area2d_override.gif)

You can download this project here:
area_2d_starter.zip [https://github.com/godotengine/godot-docs-project-starters/releases/download/latest-4.x/area_2d_starter.zip]
# Using CharacterBody2D/3D

## Introduction

Godot offers several collision objects to provide both collision detection
and response. Trying to decide which one to use for your project can be confusing.
You can avoid problems and simplify development if you understand how each of them
works and what their pros and cons are. In this tutorial, we'll look at the
CharacterBody2D node and show some examples
of how to use it.

Note

While this document uses CharacterBody2D in its examples, the same
concepts apply in 3D as well.

## What is a character body?

CharacterBody2D is for implementing bodies that are controlled via code.
Character bodies detect collisions with other bodies when moving, but are not affected by
engine physics properties, like gravity or friction. While this means that you
have to write some code to create their behavior, it also means you have more
precise control over how they move and react.

Despite its name CharacterBody2D, it can also be used for other physics objects that require
precise manual movement logic and detailed collision information, such as moving
platforms or complex projectiles.

Note

This document assumes you're familiar with Godot's various physics
bodies. Please read Physics introduction first, for an overview
of the physics options.

Tip

A CharacterBody2D can be affected by gravity and other forces,
but you must calculate the movement in code. The physics engine will
not move a CharacterBody2D.

## Movement and collision

When moving a CharacterBody2D, you should not set its position property
directly. Instead, you use the move_and_collide() or move_and_slide() methods.
These methods move the body along a given vector and detect collisions.

Warning

You should handle physics body movement in the _physics_process() callback.

The two movement methods serve different purposes, and later in this tutorial, you'll
see examples of how they work.

### move_and_collide

This method takes one required parameter: a Vector2 indicating
the body's relative movement. Typically, this is your velocity vector multiplied by the
frame timestep (delta). If the engine detects a collision anywhere along
this vector, the body will immediately stop moving. If this happens, the
method will return a KinematicCollision2D object.

KinematicCollision2D is an object containing data about the collision
and the colliding object. Using this data, you can calculate your collision
response.

move_and_collide is most useful when you just want to move the body and
detect collision, but don't need any automatic collision response. For example,
if you need a bullet that ricochets off a wall, you can directly change the angle
of the velocity when you detect a collision. See below for an example.

### move_and_slide

The move_and_slide() method is intended to simplify the collision
response in the common case where you want one body to slide along the other.
It is especially useful in platformers or top-down games, for example.

When calling move_and_slide(), the function uses a number of node properties
to calculate its slide behavior. These properties can be found in the Inspector,
or set in code.

- velocity - default value: Vector2( 0, 0 )

This property represents the body's velocity vector in pixels per second.
move_and_slide() will modify this value automatically when colliding.
- motion_mode - default value: MOTION_MODE_GROUNDED

This property is typically used to distinguish between side-scrolling and
top-down movement. When using the default value, you can use the is_on_floor(),
is_on_wall(), and is_on_ceiling() methods to detect what type of
surface the body is in contact with, and the body will interact with slopes.
When using MOTION_MODE_FLOATING, all collisions will be considered "walls".
- up_direction - default value: Vector2( 0, -1 )

This property allows you to define what surfaces the engine should consider
being the floor. Its value lets you use the is_on_floor(), is_on_wall(),
and is_on_ceiling() methods to detect what type of surface the body is
in contact with. The default value means that the top side of horizontal surfaces
will be considered "ground".
- floor_stop_on_slope - default value: true

This parameter prevents a body from sliding down slopes when standing still.
- wall_min_slide_angle - default value: 0.261799 (in radians, equivalent to 15 degrees)

This is the minimum angle where the body is allowed to slide when it hits a
slope.
- floor_max_angle - default value: 0.785398 (in radians, equivalent to 45 degrees)

This parameter is the maximum angle before a surface is no longer considered a "floor."

There are many other properties that can be used to modify the body's behavior under
specific circumstances. See the CharacterBody2D docs
for full details.

## Detecting collisions

When using move_and_collide() the function returns a KinematicCollision2D
directly, and you can use this in your code.

When using move_and_slide() it's possible to have multiple collisions occur,
as the slide response is calculated. To process these collisions, use get_slide_collision_count()
and get_slide_collision():

```
# Using move_and_collide.
var collision = move_and_collide(velocity * delta)
if collision:
    print("I collided with ", collision.get_collider().name)
# Using move_and_slide.
move_and_slide()
for i in get_slide_collision_count():
    var collision = get_slide_collision(i)
    print("I collided with ", collision.get_collider().name)
```

```
// Using MoveAndCollide.
var collision = MoveAndCollide(Velocity * (float)delta);
if (collision != null)
{
    GD.Print("I collided with ", ((Node)collision.GetCollider()).Name);
}
// Using MoveAndSlide.
MoveAndSlide();
for (int i = 0; i < GetSlideCollisionCount(); i++)
{
    var collision = GetSlideCollision(i);
    GD.Print("I collided with ", ((Node)collision.GetCollider()).Name);
}
```

Note

get_slide_collision_count() only counts times the body has collided and changed direction.

See KinematicCollision2D for details on what
collision data is returned.

## Which movement method to use?

A common question from new Godot users is: "How do you decide which movement
function to use?" Often, the response is to use move_and_slide() because
it seems simpler, but this is not necessarily the case. One way to think of it
is that move_and_slide() is a special case, and move_and_collide()
is more general. For example, the following two code snippets result in
the same collision response:

![../../_images/k2d_compare.gif](../../_images/k2d_compare.gif)

```
# using move_and_collide
var collision = move_and_collide(velocity * delta)
if collision:
    velocity = velocity.slide(collision.get_normal())
# using move_and_slide
move_and_slide()
```

```
// using MoveAndCollide
var collision = MoveAndCollide(Velocity * (float)delta);
if (collision != null)
{
    Velocity = Velocity.Slide(collision.GetNormal());
}
// using MoveAndSlide
MoveAndSlide();
```

Anything you do with move_and_slide() can also be done with move_and_collide(),
but it might take a little more code. However, as we'll see in the examples below,
there are cases where move_and_slide() doesn't provide the response you want.

In the example above, move_and_slide() automatically alters the velocity
variable. This is because when the character collides with the environment,
the function recalculates the speed internally to reflect
the slowdown.

For example, if your character fell on the floor, you don't want it to
accumulate vertical speed due to the effect of gravity. Instead, you want its
vertical speed to reset to zero.

move_and_slide() may also recalculate the kinematic body's velocity several
times in a loop as, to produce a smooth motion, it moves the character and
collides up to five times by default. At the end of the process, the character's
new velocity is available for use on the next frame.

## Examples

To see these examples in action, download the sample project:
character_body_2d_starter.zip [https://github.com/godotengine/godot-docs-project-starters/releases/download/latest-4.x/character_body_2d_starter.zip]

### Movement and walls

If you've downloaded the sample project, this example is in "basic_movement.tscn".

For this example, add a CharacterBody2D with two children: a Sprite2D and a
CollisionShape2D. Use the Godot "icon.svg" as the Sprite2D's texture (drag it
from the Filesystem dock to the Texture property of the Sprite2D). In the
CollisionShape2D's Shape property, select "New RectangleShape2D" and
size the rectangle to fit over the sprite image.

Note

See 2D movement overview for examples of implementing 2D movement schemes.

Attach a script to the CharacterBody2D and add the following code:

```
extends CharacterBody2D
var speed = 300
func get_input():
    var input_dir = Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")
    velocity = input_dir * speed
func _physics_process(delta):
    get_input()
    move_and_collide(velocity * delta)
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    private int _speed = 300;
    public void GetInput()
    {
        Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Velocity = inputDir * _speed;
    }
    public override void _PhysicsProcess(double delta)
    {
        GetInput();
        MoveAndCollide(Velocity * (float)delta);
    }
}
```

Run this scene and you'll see that move_and_collide() works as expected, moving
the body along the velocity vector. Now let's see what happens when you add
some obstacles. Add a StaticBody2D with a
rectangular collision shape. For visibility, you can use a Sprite2D, a
Polygon2D, or turn on "Visible Collision Shapes" from the "Debug" menu.

Run the scene again and try moving into the obstacle. You'll see that the CharacterBody2D
can't penetrate the obstacle. However, try moving into the obstacle at an angle and
you'll find that the obstacle acts like glue - it feels like the body gets stuck.

This happens because there is no collision response. move_and_collide() stops
the body's movement when a collision occurs. We need to code whatever response we
want from the collision.

Try changing the function to move_and_slide() and running again.

move_and_slide() provides a default collision response of sliding the body along the
collision object. This is useful for a great many game types, and may be all you need
to get the behavior you want.

### Bouncing/reflecting

What if you don't want a sliding collision response? For this example ("bounce_and_collide.tscn"
in the sample project), we have a character shooting bullets and we want the bullets to
bounce off the walls.

This example uses three scenes. The main scene contains the Player and Walls.
The Bullet and Wall are separate scenes so that they can be instanced.

The Player is controlled by the w and s keys for forward and back. Aiming
uses the mouse pointer. Here is the code for the Player, using move_and_slide():

```
extends CharacterBody2D
var Bullet = preload("res://bullet.tscn")
var speed = 200
func get_input():
    # Add these actions in Project Settings -> Input Map.
    var input_dir = Input.get_axis("backward", "forward")
    velocity = transform.x * input_dir * speed
    if Input.is_action_just_pressed("shoot"):
        shoot()
func shoot():
    # "Muzzle" is a Marker2D placed at the barrel of the gun.
    var b = Bullet.instantiate()
    b.start($Muzzle.global_position, rotation)
    get_tree().root.add_child(b)
func _physics_process(delta):
    get_input()
    var dir = get_global_mouse_position() - global_position
    # Don't move if too close to the mouse pointer.
    if dir.length() > 5:
        rotation = dir.angle()
        move_and_slide()
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    private PackedScene _bullet = GD.Load("res://Bullet.tscn");
    private int _speed = 200;
    public void GetInput()
    {
        // Add these actions in Project Settings -> Input Map.
        float inputDir = Input.GetAxis("backward", "forward");
        Velocity = Transform.X * inputDir * _speed;
        if (Input.IsActionPressed("shoot"))
        {
            Shoot();
        }
    }
    public void Shoot()
    {
        // "Muzzle" is a Marker2D placed at the barrel of the gun.
        var b = (Bullet)_bullet.Instantiate();
        b.Start(GetNode("Muzzle").GlobalPosition, Rotation);
        GetTree().Root.AddChild(b);
    }
    public override void _PhysicsProcess(double delta)
    {
        GetInput();
        var dir = GetGlobalMousePosition() - GlobalPosition;
        // Don't move if too close to the mouse pointer.
        if (dir.Length() > 5)
        {
            Rotation = dir.Angle();
            MoveAndSlide();
        }
    }
}
```

And the code for the Bullet:

```
extends CharacterBody2D
var speed = 750
func start(_position, _direction):
    rotation = _direction
    position = _position
    velocity = Vector2(speed, 0).rotated(rotation)
func _physics_process(delta):
    var collision = move_and_collide(velocity * delta)
    if collision:
        velocity = velocity.bounce(collision.get_normal())
        if collision.get_collider().has_method("hit"):
            collision.get_collider().hit()
func _on_VisibilityNotifier2D_screen_exited():
    # Deletes the bullet when it exits the screen.
    queue_free()
```

```
using Godot;
public partial class Bullet : CharacterBody2D
{
    public int _speed = 750;
    public void Start(Vector2 position, float direction)
    {
        Rotation = direction;
        Position = position;
        Velocity = new Vector2(speed, 0).Rotated(Rotation);
    }
    public override void _PhysicsProcess(double delta)
    {
        var collision = MoveAndCollide(Velocity * (float)delta);
        if (collision != null)
        {
            Velocity = Velocity.Bounce(collision.GetNormal());
            if (collision.GetCollider().HasMethod("Hit"))
            {
                collision.GetCollider().Call("Hit");
            }
        }
    }
    private void OnVisibilityNotifier2DScreenExited()
    {
        // Deletes the bullet when it exits the screen.
        QueueFree();
    }
}
```

The action happens in _physics_process(). After using move_and_collide(), if a
collision occurs, a KinematicCollision2D object is returned (otherwise, the return
is null).

If there is a returned collision, we use the normal of the collision to reflect
the bullet's velocity with the Vector2.bounce() method.

If the colliding object (collider) has a hit method,
we also call it. In the example project, we've added a flashing color effect to
the Wall to demonstrate this.

![../../_images/k2d_bullet_bounce.gif](../../_images/k2d_bullet_bounce.gif)

### Platformer movement

Let's try one more popular example: the 2D platformer. move_and_slide()
is ideal for quickly getting a functional character controller up and running.
If you've downloaded the sample project, you can find this in "platformer.tscn".

For this example, we'll assume you have a level made of one or more StaticBody2D
objects. They can be any shape and size. In the sample project, we're using
Polygon2D to create the platform shapes.

Here's the code for the player body:

```
extends CharacterBody2D
var speed = 300.0
var jump_speed = -400.0
func _physics_process(delta):
    # Add the gravity.
    velocity += get_gravity() * delta
    # Handle Jump.
    if Input.is_action_just_pressed("jump") and is_on_floor():
        velocity.y = jump_speed
    # Get the input direction.
    var direction = Input.get_axis("ui_left", "ui_right")
    velocity.x = direction * speed
    move_and_slide()
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    private float _speed = 100.0f;
    private float _jumpSpeed = -400.0f;
    // Get the gravity from the project settings so you can sync with rigid body nodes.
    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;
        // Add the gravity.
        velocity += GetGravity() * (float)delta;
        // Handle jump.
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = _jumpSpeed;
        }
        // Get the input direction.
        float direction = Input.GetAxis("ui_left", "ui_right");
        velocity.X = direction * _speed;
        Velocity = velocity;
        MoveAndSlide();
    }
}
```

![../../_images/k2d_platform.gif](../../_images/k2d_platform.gif)

In this code we're using move_and_slide() as described above - to move the body
along its velocity vector, sliding along any collision surfaces such as the ground
or a platform. We're also using is_on_floor() to check if a jump should be
allowed. Without this, you'd be able to "jump" in midair; great if you're making
Flappy Bird, but not for a platformer game.

There is a lot more that goes into a complete platformer character: acceleration,
double-jumps, coyote-time, and many more. The code above is just a starting point.
You can use it as a base to expand into whatever movement behavior you need for
your own projects.
# Ray-casting

## Introduction

One of the most common tasks in game development is casting a ray (or
custom shaped object) and checking what it hits. This enables complex
behaviors, AI, etc. to take place. This tutorial will explain how to
do this in 2D and 3D.

Godot stores all the low-level game information in servers, while the
scene is only a frontend. As such, ray casting is generally a
lower-level task. For simple raycasts, nodes like
RayCast3D and RayCast2D
will work, as they return every frame what the result of a raycast
is.

Many times, though, ray-casting needs to be a more interactive process
so a way to do this by code must exist.

## Space

In the physics world, Godot stores all the low-level collision and
physics information in a space. The current 2d space (for 2D Physics)
can be obtained by accessing
CanvasItem.get_world_2d().space.
For 3D, it's Node3D.get_world_3d().space.

The resulting space RID can be used in
PhysicsServer3D and
PhysicsServer2D respectively for 3D and 2D.

## Accessing space

Godot physics runs by default in the same thread as game logic, but may
be set to run on a separate thread to work more efficiently. Due to
this, the only time accessing space is safe is during the
Node._physics_process()
callback. Accessing it from outside this function may result in an error
due to space being locked.

To perform queries into physics space, the
PhysicsDirectSpaceState2D
and PhysicsDirectSpaceState3D
must be used.

Use the following code in 2D:

```
func _physics_process(delta):
    var space_rid = get_world_2d().space
    var space_state = PhysicsServer2D.space_get_direct_state(space_rid)
```

```
public override void _PhysicsProcess(double delta)
{
    var spaceRid = GetWorld2D().Space;
    var spaceState = PhysicsServer2D.SpaceGetDirectState(spaceRid);
}
```

Or more directly:

```
func _physics_process(delta):
    var space_state = get_world_2d().direct_space_state
```

```
public override void _PhysicsProcess(double delta)
{
    var spaceState = GetWorld2D().DirectSpaceState;
}
```

And in 3D:

```
func _physics_process(delta):
    var space_state = get_world_3d().direct_space_state
```

```
public override void _PhysicsProcess(double delta)
{
    var spaceState = GetWorld3D().DirectSpaceState;
}
```

## Raycast query

For performing a 2D raycast query, the method
PhysicsDirectSpaceState2D.intersect_ray()
may be used. For example:

```
func _physics_process(delta):
    var space_state = get_world_2d().direct_space_state
    # use global coordinates, not local to node
    var query = PhysicsRayQueryParameters2D.create(Vector2(0, 0), Vector2(50, 100))
    var result = space_state.intersect_ray(query)
```

```
public override void _PhysicsProcess(double delta)
{
    var spaceState = GetWorld2D().DirectSpaceState;
    // use global coordinates, not local to node
    var query = PhysicsRayQueryParameters2D.Create(Vector2.Zero, new Vector2(50, 100));
    var result = spaceState.IntersectRay(query);
}
```

The result is a dictionary. If the ray didn't hit anything, the dictionary will
be empty. If it did hit something, it will contain collision information:

```
if result:
    print("Hit at point: ", result.position)
```

```
if (result.Count > 0)
{
    GD.Print("Hit at point: ", result["position"]);
}
```

The result dictionary when a collision occurs contains the following
data:

```gdscript
{
   position: Vector2 # point in world space for collision
   normal: Vector2 # normal in world space for collision
   collider: Object # Object collided or null (if unassociated)
   collider_id: ObjectID # Object it collided against
   rid: RID # RID it collided against
   shape: int # shape index of collider
   metadata: Variant() # metadata of collider
}
```

The data is similar in 3D space, using Vector3 coordinates. Note that to enable collisions
with Area3D, the boolean parameter collide_with_areas must be set to true.

```
const RAY_LENGTH = 1000
func _physics_process(delta):
    var space_state = get_world_3d().direct_space_state
    var cam = $Camera3D
    var mousepos = get_viewport().get_mouse_position()
    var origin = cam.project_ray_origin(mousepos)
    var end = origin + cam.project_ray_normal(mousepos) * RAY_LENGTH
    var query = PhysicsRayQueryParameters3D.create(origin, end)
    query.collide_with_areas = true
    var result = space_state.intersect_ray(query)
```

```
private const int RayLength = 1000;
public override void _PhysicsProcess(double delta)
{
    var spaceState = GetWorld3D().DirectSpaceState;
    var cam = GetNode("Camera3D");
    var mousePos = GetViewport().GetMousePosition();
    var origin = cam.ProjectRayOrigin(mousePos);
    var end = origin + cam.ProjectRayNormal(mousePos) * RayLength;
    var query = PhysicsRayQueryParameters3D.Create(origin, end);
    query.CollideWithAreas = true;
    var result = spaceState.IntersectRay(query);
}
```

## Collision exceptions

A common use case for ray casting is to enable a character to gather data
about the world around it. One problem with this is that the same character
has a collider, so the ray will only detect its parent's collider,
as shown in the following image:

![../../_images/raycast_falsepositive.png](../../_images/raycast_falsepositive.png)

To avoid self-intersection, the intersect_ray() parameters object can take an
array of exceptions via its exclude property. This is an example of how to use it
from a CharacterBody2D or any other collision object node:

```
extends CharacterBody2D
func _physics_process(delta):
    var space_state = get_world_2d().direct_space_state
    var query = PhysicsRayQueryParameters2D.create(global_position, player_position)
    query.exclude = [self]
    var result = space_state.intersect_ray(query)
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    public override void _PhysicsProcess(double delta)
    {
        var spaceState = GetWorld2D().DirectSpaceState;
        var query = PhysicsRayQueryParameters2D.Create(globalPosition, playerPosition);
        query.Exclude = [GetRid()];
        var result = spaceState.IntersectRay(query);
    }
}
```

The exceptions array can contain objects or RIDs.

## Collision Mask

While the exceptions method works fine for excluding the parent body, it becomes
very inconvenient if you need a large and/or dynamic list of exceptions. In
this case, it is much more efficient to use the collision layer/mask system.

The intersect_ray() parameters object can also be supplied a collision mask.
For example, to use the same mask as the parent body, use the collision_mask
member variable. The array of exceptions can be supplied as the last argument as well:

```
extends CharacterBody2D
func _physics_process(delta):
    var space_state = get_world_2d().direct_space_state
    var query = PhysicsRayQueryParameters2D.create(global_position, target_position,
        collision_mask, [self])
    var result = space_state.intersect_ray(query)
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    public override void _PhysicsProcess(double delta)
    {
        var spaceState = GetWorld2D().DirectSpaceState;
        var query = PhysicsRayQueryParameters2D.Create(globalPosition, targetPosition,
            CollisionMask, [GetRid()]);
        var result = spaceState.IntersectRay(query);
    }
}
```

See Code example for details on how to set the collision mask.

## 3D ray casting from screen

Casting a ray from screen to 3D physics space is useful for object
picking. There is not much need to do this because
CollisionObject3D
has an "input_event" signal that will let you know when it was clicked,
but in case there is any desire to do it manually, here's how.

To cast a ray from the screen, you need a Camera3D
node. A Camera3D can be in two projection modes: perspective and
orthogonal. Because of this, both the ray origin and direction must be
obtained. This is because origin changes in orthogonal mode, while
normal changes in perspective mode:

![../../_images/raycast_projection.png](../../_images/raycast_projection.png)

To obtain it using a camera, the following code can be used:

```
const RAY_LENGTH = 1000.0
func _input(event):
    if event is InputEventMouseButton and event.pressed and event.button_index == 1:
        var camera3d = $Camera3D
        var from = camera3d.project_ray_origin(event.position)
        var to = from + camera3d.project_ray_normal(event.position) * RAY_LENGTH
```

```
private const float RayLength = 1000.0f;
public override void _Input(InputEvent @event)
{
    if (@event is InputEventMouseButton eventMouseButton && eventMouseButton.Pressed && eventMouseButton.ButtonIndex == MouseButton.Left)
    {
        var camera3D = GetNode("Camera3D");
        var from = camera3D.ProjectRayOrigin(eventMouseButton.Position);
        var to = from + camera3D.ProjectRayNormal(eventMouseButton.Position) * RayLength;
    }
}
```

Remember that during _input(), the space may be locked, so in practice
this query should be run in _physics_process().
# Ragdoll system

## Introduction

Godot supports ragdoll physics. Ragdolls rely on physics simulation to create
realistic procedural animation. They are used for death animations in many games.

In this tutorial, we will be using the Platformer 3D demo to set up a ragdoll.

Note

You can download the Platformer 3D demo on
GitHub [https://github.com/godotengine/godot-demo-projects/tree/master/3d/platformer]
or using the Asset Library [https://godotengine.org/asset-library/asset/2748].

You can also check out an example of a complete ragdoll setup in the
Ragdoll Physics demo [https://github.com/godotengine/godot-demo-projects/tree/master/3d/ragdoll_physics].

## Setting up the ragdoll

### Creating physical bones

Like many other features in the engine, there are two nodes which are used
to set up a ragdoll:

- A PhysicalBoneSimulator3D node.
This node is the parent of all physical bones and is responsible
for controlling the simulation.
- One or more PhysicalBone3D children.
Each node represents a single bone in the ragdoll.

Open the platformer demo in Godot, and then the player/player.tscn scene.
Select the Skeleton3D node. A skeleton button appears at the top of the
3D editor viewport:

![Creating a physical skeleton in the editor](../../_images/ragdoll_system_create_physical_skeleton.png)

Creating a physical skeleton in the editor

Click it and select the Create Physical Skeleton option. Godot will generate
PhysicalBone3D nodes and collision shapes for each bone in the skeleton and
pin joints to connect them together:

![Scene tree of the player scene after creating a physical skeleton](../../_images/ragdoll_system_skeleton_scene_tree.png)

Scene tree of the player scene after creating a physical skeleton

Some of the generated bones aren't necessary, such as the MASTER bone in this scene.
We're going to clean up the skeleton by removing them.

### Clean up and optimize the skeleton

For each PhysicalBone3D the engine needs to simulate, there is a performance cost.
You'll want to remove every bone that is too small to make a difference in the simulation,
as well as all utility bones.

For example, if we take a humanoid, you don't need to have physical bones for each finger.
You can use a single bone for the entire hand instead, or one for the palm, one for the thumb,
and a last one for the other four fingers.

Remove these PhysicalBone3D nodes: MASTER, waist, neck, headtracker.
This gives us an optimized skeleton and makes it easier to control the ragdoll.

### Adjust joints and constraints

Once you adjusted the collision shapes, your ragdoll is almost ready. Now, you need
to adjust the pin joints to get a better simulation. PhysicalBone3D nodes have an
unconstrained pin joint assigned to them by default. To change the pin joint,
select a PhysicalBone3D node and change the constraint type in the Joint section
of the inspector. There, you can change the constraint's orientation and its limits.

Joints have a gizmo visible in the 3D editor as well, so you can see their constraints
in action.

![Adjusting joints in the inspector after selecting a PhysicalBone3D node](../../_images/ragdoll_system_adjust_joints_inspector.png)

Adjusting joints in the inspector after selecting a PhysicalBone3D node

Tip

To get a better view when editing joints and collision shapes, you can do the following:

- Hide PhysicalBone3D nodes you aren't currently working on, so you can focus
on the ones you're adjusting.
- Hide the MeshInstance3D of the character by clicking the eye icon next to it
in the scene tree dock.
- Hide the Skeleton3D gizmos, so that the orange triangles that represent the skeleton
don't clutter the viewport while leaving the rest visible.
To do so, click View > Gizmos > Skeleton3D at the top of the 3D editor
viewport until the eye icon appears closed.
- Disable the preview environment by clicking the globe icon at the top of
the 3D editor viewport.
- Set the Default Clear Color project setting to pure black in the Project Settings.
This is only effective if the preview environment is disabled.
- Change the debug draw mode using the Perspective button
in the top-left corner of the 3D editor viewport. The Display Wireframe
and Display Overdraw options are particularly useful when adjusting
collision shapes, as they allow you to see through the original mesh.
- Use the orthographic camera by clicking the X/Y/Z
buttons in the top-right corner of the 3D editor viewport.

Here is the list of joints available:

- None: Does not perform any constraint.
- ConeJoint: Ball-and-socket. Useful for shoulders, hips, neck.
- HingeJoint: Provides an angular constraint; think of it like a door hinge.
Useful for elbows and knees.
- PinJoint: Keeps two bodies connected (default).
Leads to "crumpling" of the bones, so it's recommended to use other joint types
for most characters instead.
- SliderJoint: Slides one bone along another on a specific axis.
- 6DOFJoint: Most powerful joint, offering both linear and angular constraints,
but also the most complex to configure.

If in doubt, start with HingeJoint and ConeJoint, as they cover most use cases:

- For HingeJoint, make sure to enable Angular Limit in the
Joint Constraints section of the inspector. After enabling it,
you can see the angle that it's being constrained to in the viewport.
You can rotate the PhysicalBone3D to change the axis where the joint
is constrained, then adjust the angles.
- For ConeJoint, it's usually best to limit Swing Span between 20 and
90 degrees, and the Twist Span between 20 and 45 degrees.

### Adjust collision shapes

The next task is adjusting the collision shape and the size of the physical bones
to match the part of the body that each bone should simulate.

It's recommended to adjust collision shapes after adjusting joints and constraints,
as rotating a joint will also rotate the collision shape. To avoid having
to adjust collision shapes twice, it's better to adjust joints first.

Note that it's possible to have multiple collision shapes as a child of a
PhysicalBone3D node. This can be useful to represent particularly complex
shapes of limbs that are otherwise rigid.

Tip

To pause animation playback while adjusting the ragdoll, select the
AnimationTree node and disable the Active property in the Inspector.
Remember to enable it again when you're done, as it controls animation playback
during gameplay.

![Adjusting collision shapes in the 3D editor](../../_images/ragdoll_system_adjust_collision_shapes.png)

Adjusting collision shapes in the 3D editor

This is the final result:

![Result after adjusting joints and collision shapes (player mesh is hidden for visibility)](../../_images/ragdoll_system_result.png)

Result after adjusting joints and collision shapes (player mesh is hidden for visibility)

## Simulate the ragdoll

The ragdoll is now ready to use. To start the simulation and play the ragdoll animation,
you need to call the
PhysicalBoneSimulator3D.physical_bones_start_simulation()
method. Attach a script to the PhysicalBoneSimulator3D node
that is the parent of all the PhysicalBone3D nodes in our scene, then call it in the script's
_ready method:

```
func _ready():
    physical_bones_start_simulation()
```

```
public override void _Ready()
{
    PhysicalBonesStartSimulation();
}
```

To stop the simulation, call the
PhysicalBoneSimulator3D.physical_bones_stop_simulation()
method.

You can also limit the simulation to only a few bones. This can be useful
to create effects such as ragdoll limbs or attachments that can interact
with the world. To do so, pass the bone names (not the PhysicalBone3D
node names) as a parameter. To see the bone name, look at the
Bone Name property in the inspector after selecting a PhysicalBone3D node.

Tip

When using an automatically generated physical skeleton as shown in this tutorial,
the bone name is also contained in the node name. For example, in
Physical Bone l-arm, l-arm is the bone name.

```
func _ready():
    physical_bones_start_simulation(["l-arm", "r-arm"])
```

```
public override void _Ready()
{
    PhysicalBonesStartSimulation(["l-arm", "r-arm"]);
}
```

Note that nonexistent bone names will not print any error or warning. If
nothing happens when starting the simulation (or if the whole body is ragdolled
instead of only specific bones), double-check the list of provided bones.

Here's an example of partial ragdoll simulation:

Tip

To control how strongly the partial ragdoll simulation affects the overall animation,
you can adjust the Influence property in the
PhysicalBoneSimulator3D node that is the
parent of all PhysicalBone3D nodes. By default, it's set to 1.0, which means
the ragdoll simulation fully overrides the rest of the animation.

### Collision layer and mask

Make sure to set up your collision layers and masks properly so the
CharacterBody3D's capsule doesn't get in the way of the physics simulation.
Remember to adjust the collision layer and mask in the coin scene
as well, so that the player can still collect coins:

![Layers and masks must be adjusted to these values in the inspector for each node](../../_images/ragdoll_system_collision_layers_masks.png)

Layers and masks must be adjusted to these values in the inspector for each node

You can find the GridMap in the 3D platformer demo in stage/grid_map.scn.
The coin's Area3D node (on which the layers and masks must be adjusted)
can be found at coin/coin.tscn.

Tip

To select all PhysicalBone3D nodes quickly, enter t:PhysicalBone3D in the
search bar at the top of the scene tree dock. This filters the scene tree
to only show PhysicalBone3D nodes, which allows you to select them all at once
using Shift + Left mouse button on the first and last entries.

If this is not done, collision will behave incorrectly as the player will collide
with its own (inactive) ragdoll. This can cause the player to wildly
bounce around or get stuck.

Like RigidBody3D, PhysicalBone3D supports collision exceptions through code
using the physical_bones_add_collision_exception()
and physical_bones_remove_collision_exception()
methods. This can be used to prevent collisions with a specific object
without relying on layers and masks.

See also

For more information, see Collision layers and masks.
# Kinematic character (2D)

## Introduction

Yes, the name sounds strange. "Kinematic Character". What is that?
The reason for the name is that, when physics engines came out, they were called
"Dynamics" engines (because they dealt mainly with collision
responses). Many attempts were made to create a character controller
using the dynamics engines, but it wasn't as easy as it seemed. Godot
has one of the best implementations of dynamic character controller
you can find (as it can be seen in the 2d/platformer demo), but using
it requires a considerable level of skill and understanding of
physics engines (or a lot of patience with trial and error).

Some physics engines, such as Havok seem to swear by dynamic character
controllers as the best option, while others (PhysX) would rather
promote the kinematic one.

So, what is the difference?:

- A dynamic character controller uses a rigid body with an infinite
inertia tensor. It's a rigid body that can't rotate.
Physics engines always let objects move and collide, then solve their
collisions all together. This makes dynamic character controllers
able to interact with other physics objects seamlessly, as seen in
the platformer demo. However, these interactions are not always
predictable. Collisions can take more than one frame to be
solved, so a few collisions may seem to displace a tiny bit. Those
problems can be fixed, but require a certain amount of skill.
- A kinematic character controller is assumed to always begin in a
non-colliding state, and will always move to a non-colliding state.
If it starts in a colliding state, it will try to free itself like
rigid bodies do, but this is the exception, not the rule. This makes
their control and motion a lot more predictable and easier to
program. However, as a downside, they can't directly interact with
other physics objects, unless done by hand in code.

This short tutorial focuses on the kinematic character controller.
It uses the old-school way of handling collisions, which is not
necessarily simpler under the hood, but well hidden and presented as an API.

## Physics process

To manage the logic of a kinematic body or character, it is always
advised to use physics process,
because it's called before physics step and its execution is
in sync with physics server, also it is called the same amount of times
per second, always. This makes physics and motion calculation work in a
more predictable way than using regular process, which might have spikes
or lose precision if the frame rate is too high or too low.

```
extends CharacterBody2D
func _physics_process(delta):
    pass
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    public override void _PhysicsProcess(double delta)
    {
    }
}
```

## Scene setup

To have something to test, here's the scene (from the tilemap tutorial):
kinematic_character_2d_starter.zip [https://github.com/godotengine/godot-docs-project-starters/releases/download/latest-4.x/kinematic_character_2d_starter.zip].
We'll be creating a new scene for the character. Use the robot sprite and
create a scene like this:

![../../_images/kbscene.png](../../_images/kbscene.png)

You'll notice that there's a warning icon next to our CollisionShape2D node;
that's because we haven't defined a shape for it. Create a new CircleShape2D
in the shape property of CollisionShape2D. Click on  to go to the
options for it, and set the radius to 30:

![../../_images/kbradius.png](../../_images/kbradius.png)

Note: As mentioned before in the physics tutorial, the physics engine
can't handle scale on most types of shapes (only collision polygons,
planes and segments work), so always change the parameters (such as
radius) of the shape instead of scaling it. The same is also true for
the kinematic/rigid/static bodies themselves, as their scale affects the
shape scale.

Now, create a script for the character, the one used as an example
above should work as a base.

Finally, instance that character scene in the tilemap, and make the
map scene the main one, so it runs when pressing play.

![../../_images/kbinstance.png](../../_images/kbinstance.png)

## Moving the kinematic character

Go back to the character scene, and open the script, the magic begins
now! Kinematic body will do nothing by default, but it has a
useful function called CharacterBody2D.move_and_collide().
This function takes a Vector2 as
an argument, and tries to apply that motion to the kinematic body. If a
collision happens, it stops right at the moment of the collision.

So, let's move our sprite downwards until it hits the floor:

```
extends CharacterBody2D
func _physics_process(delta):
    move_and_collide(Vector2(0, 1)) # Move down 1 pixel per physics frame
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    public override void _PhysicsProcess(double delta)
    {
        // Move down 1 pixel per physics frame
        MoveAndCollide(new Vector2(0, 1));
    }
}
```

The result is that the character will move, but stop right when
hitting the floor. Pretty cool, huh?

The next step will be adding gravity to the mix, this way it behaves a
little more like a regular game character:

```
extends CharacterBody2D
const GRAVITY = 200.0
func _physics_process(delta):
    velocity.y += delta * GRAVITY
    var motion = velocity * delta
    move_and_collide(motion)
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    private const float Gravity = 200.0f;
    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;
        velocity.Y += (float)delta * Gravity;
        Velocity = velocity;
        var motion = velocity * (float)delta;
        MoveAndCollide(motion);
    }
}
```

Now the character falls smoothly. Let's make it walk to the sides, left
and right when touching the directional keys. Remember that the values
being used (for speed at least) are pixels/second.

This adds basic support for walking when pressing left and right:

```
extends CharacterBody2D
const GRAVITY = 200.0
const WALK_SPEED = 200
func _physics_process(delta):
    velocity.y += delta * GRAVITY
    if Input.is_action_pressed("ui_left"):
        velocity.x = -WALK_SPEED
    elif Input.is_action_pressed("ui_right"):
        velocity.x =  WALK_SPEED
    else:
        velocity.x = 0
    # "move_and_slide" already takes delta time into account.
    move_and_slide()
```

```
using Godot;
public partial class MyCharacterBody2D : CharacterBody2D
{
    private const float Gravity = 200.0f;
    private const int WalkSpeed = 200;
    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;
        velocity.Y += (float)delta * Gravity;
        if (Input.IsActionPressed("ui_left"))
        {
            velocity.X = -WalkSpeed;
        }
        else if (Input.IsActionPressed("ui_right"))
        {
            velocity.X = WalkSpeed;
        }
        else
        {
            velocity.X = 0;
        }
        Velocity = velocity;
        // "MoveAndSlide" already takes delta time into account.
        MoveAndSlide();
    }
}
```

And give it a try.

This is a good starting point for a platformer. A more complete demo can be found in the demo zip distributed with the
engine, or in the
https://github.com/godotengine/godot-demo-projects/tree/master/2d/kinematic_character.
# Using SoftBody3D

Soft bodies (or soft-body dynamics) simulate movement, changing shape and other
physical properties of deformable objects. For example, this can be used to simulate
cloth or to create more realistic characters.

## Physics engine considerations

Support for soft bodies is generally more robust in Jolt Physics compared to GodotPhysics3D.
You can switch physics engines by changing Physics > 3D > Physics Engine
in the Project Settings. Projects created in Godot 4.6 and later use Jolt Physics
by default, but existing projects will have to be switched over manually.

Additionally, physics interpolation currently
does not affect soft bodies. If you want soft body simulation to look smoother at
higher framerates, you'll have to increase the Physics > Common > Physics Ticks per Second
project setting, which comes at a performance cost.

## Basic setup

A SoftBody3D node is used for soft body simulations.
Unlike other physics body nodes like RigidBody3D
or StaticBody3D, it does not have a
CollisionShape3D or a MeshInstance3D
child node. Instead, the collision shape is derived from the mesh assigned to the node.
This mesh is also directly used for rendering, which means you don't need to
create any child nodes for a functional, visible setup.

We will create a bouncy cube to demonstrate the setup of a soft body.

Create a new scene with a Node3D node as root. Then, create a SoftBody3D node.
Add a BoxMesh in the Mesh property of the node in the inspector
and increase the subdivision of the mesh for simulation.

The subdivision level determines the precision level of the deformation,
with higher values allowing for smaller and more detailed deformations,
at the cost of performance. In this example, we'll set it to 3 on each axis:

![Adjusting BoxMesh properties in the inspector](../../_images/soft_body_box_mesh.png)

Adjusting BoxMesh properties in the inspector

Now, set the parameters to obtain the type of soft body you aim for.
Try to keep the Simulation Precision above 5; otherwise,
the soft body may collapse.

![Adjusting SoftBody3D simulation properties in the inspector](../../_images/soft_body_inspector.png)

Adjusting SoftBody3D simulation properties in the inspector

Note

Handle some parameters with care, as some values can lead to strange results.
For example, if the shape is not completely closed and you set pressure
to a value greater than 0.0, the soft body will fly around like a plastic bag
under strong wind.

Run the scene to view the simulation. Here's an example of what it should look like:

Tip

To improve the simulation's result, increase the Simulation Precision.
This can give a significant improvement at the cost of performance.

Alternatively, you can increase the Physics > Common > Physics Ticks per Second
project setting, which will also affect soft body simulation quality.

## Cloak simulation

Let's make a cloak in the Platformer 3D demo.

Note

You can download the Platformer 3D demo on
GitHub [https://github.com/godotengine/godot-demo-projects/tree/master/3d/platformer]
or the Asset Library [https://godotengine.org/asset-library/asset/2748].

Open the player/player.tscn scene, add a SoftBody3D node below the root node,
then assign a PlaneMesh resource to it in its Mesh property.

Open the PlaneMesh's properties and set the size to (0.5, 1.0),
then set Subdivide Width and Subdivide Depth to 5. Adjust the
SoftBody3D node's position and rotation so that the plane appears to be close to
the character's back. You should end up with something like this:

![Subdividing the PlaneMesh and placing it on the character's back](../../_images/soft_body_cloak_subdivide.png)

Subdividing the PlaneMesh and placing it on the character's back

Tip

Subdivision generates a more tessellated mesh for better simulations.
However, higher subdivision levels will impact performance. Try
to find a balance between performance and quality. This depends on the number
of soft body simulations that you expect to be active at a given time,
as well as the distance between the camera and the soft body.

Add a BoneAttachment3D node under the skeleton
node and select the Neck bone to attach the cloak to the character skeleton.

Note

The BoneAttachment3D node is used to attach objects to a bone of an armature.
The attached object will follow the bone's movement. For example, a character's
held weapon can be attached this way.

Do not move the SoftBody3D node under the BoneAttachment3D node as of now.
Instead, we'll configure its pinned points to follow the BoneAttachment3D node.

![Configuring the BoneAttachment3D node in the inspector](../../_images/soft_body_cloak_bone_attach.png)

Configuring the BoneAttachment3D node in the inspector

To create pinned points, select the upper vertices in the SoftBody3D node. A pinned
point appears blue in the 3D editor viewport:

![Pinning the SoftBody3D's points in the inspector](../../_images/soft_body_cloak_pinned.png)

Pinning the SoftBody3D's points in the inspector

The pinned joints can be found in SoftBody3D's Attachments section,
which is under the Collision section that must be expanded first.
Choose the BoneAttachment3D node as the Spatial Attachment Path for each
pinned joint. The pinned joints are now attached to the neck.

Tip

To assign the properties faster, you can drag-and-drop the BoneAttachment3D node
from the scene tree dock to the Spatial Attachment Path property field.

Note that you may have to deselect then reselect the SoftBody3D node for the
Attachments section to appear.

![Configuring pinned points to be attached to the BoneAttachment3D node in the SoftBody3D inspector](../../_images/soft_body_cloak_pinned_attach.png)

Configuring pinned points to be attached to the BoneAttachment3D node in the SoftBody3D inspector

The last step is to avoid clipping by adding the CharacterBody3D Player (the scene's root node)
to the Parent Collision Ignore property of the SoftBody3D.

![Setting up the collision exception in the SoftBody3D inspector](../../_images/soft_body_cloak_ignore.png)

Setting up the collision exception in the SoftBody3D inspector

Play the scene and the cloak should simulate correctly.

![Final result when running the project's main scene](../../_images/soft_body_cloak_finish.png)

Final result when running the project's main scene

This covers the basic settings of a soft body simulation. Experiment with the parameters
to achieve the effect you are aiming for when making your game.

Note

The cloak will not appear when viewed from certain angles due to backface culling.
To resolve this, you can disable backface culling by assigning a new StandardMaterial3D,
then setting its cull mode to Disabled. This will make the material render
both sides of the plane.

## Using imported meshes

The Save to File option in the Advanced Import Settings dialog allows you
to save a mesh to a standalone resource file that you can then attach to
SoftBody3D nodes.

You may also want to disable LOD generation or change the LOD generation options
when importing a mesh for use with SoftBody3D. The default import settings
will produce an LOD that merges adjacent faces that are nearly flat with
respect to each other, even at very close render distances. This works well for
static meshes, but is often undesirable for use with SoftBody3D if you want
these faces to be able to bend and move with respect to each other, instead of
being rendered as a single plane.

See Import configuration and Mesh level of detail (LOD)
for more details.
# Collision shapes (2D)

This guide explains:

- The types of collision shapes available in 2D in Godot.
- Using an image converted to a polygon as a collision shape.
- Performance considerations regarding 2D collisions.

Godot provides many kinds of collision shapes, with different performance and
accuracy tradeoffs.

You can define the shape of a PhysicsBody2D by adding one or more
CollisionShape2Ds or
CollisionPolygon2Ds as direct child nodes.
Indirect child nodes (i.e. children of child nodes) will be ignored and won't be
used as collision shapes. Also, note that you must add a Shape2D
resource to collision shape nodes in the Inspector dock.

Note

When you add multiple collision shapes to a single PhysicsBody2D, you don't
have to worry about them overlapping. They won't "collide" with each other.

## Primitive collision shapes

Godot provides the following primitive collision shape types:

- RectangleShape2D
- CircleShape2D
- CapsuleShape2D
- SegmentShape2D
- SeparationRayShape2D (designed for characters)
- WorldBoundaryShape2D (infinite plane)

You can represent the collision of most smaller objects using one or more
primitive shapes. However, for more complex objects, such as a large ship or a
whole level, you may need convex or concave shapes instead. More on that below.

We recommend favoring primitive shapes for dynamic objects such as RigidBodies
and CharacterBodies as their behavior is the most reliable. They often provide
better performance as well.

## Convex collision shapes

Warning

Godot currently doesn't offer a built-in way to create 2D convex collision
shapes. This section is mainly here for reference purposes.

Convex collision shapes are a compromise
between primitive collision shapes and concave collision shapes. They can
represent shapes of any complexity, but with an important caveat. As their name
implies, an individual shape can only represent a convex shape. For instance,
a pyramid is convex, but a hollow box is concave. To define a concave object
with a single collision shape, you need to use a concave collision shape.

Depending on the object's complexity, you may get better performance by using
multiple convex shapes instead of a concave collision shape. Godot lets you use
convex decomposition to generate convex shapes that roughly match a hollow
object. Note this performance advantage no longer applies after a certain amount
of convex shapes. For large and complex objects such as a whole level, we
recommend using concave shapes instead.

## Concave or trimesh collision shapes

Concave collision shapes, also called trimesh
collision shapes, can take any form, from a few triangles to thousands of
triangles. Concave shapes are the slowest option but are also the most accurate
in Godot. You can only use concave shapes within StaticBodies. They will not
work with CharacterBodies or RigidBodies unless the RigidBody's mode is Static.

Note

Even though concave shapes offer the most accurate collision, contact
reporting can be less precise than primitive shapes.

When not using TileMaps for level design, concave shapes are the best approach
for a level's collision.

You can configure the CollisionPolygon2D node's build mode in the inspector.
If it is set to Solids (the default), collisions will include the polygon
and its contained area. If it is set to Segments, collisions will only
include the polygon edges.

You can generate a concave collision shape from the editor by selecting a Sprite2D
and using the Sprite2D menu at the top of the 2D viewport. The Sprite2D menu
dropdown exposes an option called Create CollisionPolygon2D Sibling.
Once you click it, it displays a menu with 3 settings:

- Simplification: Higher values will result in a less detailed shape, which
improves performance at the cost of accuracy.
- Shrink (Pixels): Higher values will shrink the generated collision polygon
relative to the sprite's edges.
- Grow (Pixels): Higher values will grow the generated collision polygon
relative to the sprite's edges. Note that setting Grow and Shrink to equal
values may yield different results than leaving both of them on 0.

Note

If you have an image with many small details, it's recommended to create a
simplified version and use it to generate the collision polygon. This
can result in better performance and game feel, since the player won't
be blocked by small, decorative details.

To use a separate image for collision polygon generation, create another
Sprite2D, generate a collision polygon sibling from it then remove the Sprite2D
node. This way, you can exclude small details from the generated collision.

## Performance caveats

You aren't limited to a single collision shape per PhysicsBody. Still, we
recommend keeping the number of shapes as low as possible to improve
performance, especially for dynamic objects like RigidBodies and
CharacterBodies. On top of that, avoid translating, rotating, or scaling
CollisionShapes to benefit from the physics engine's internal optimizations.

When using a single non-transformed collision shape in a StaticBody, the
engine's broad phase algorithm can discard inactive PhysicsBodies. The narrow
phase will then only have to take into account the active bodies' shapes. If a
StaticBody has many collision shapes, the broad phase will fail. The narrow
phase, which is slower, must then perform a collision check against each shape.

If you run into performance issues, you may have to make tradeoffs in terms of
accuracy. Most games out there don't have a 100% accurate collision. They find
creative ways to hide it or otherwise make it unnoticeable during normal
gameplay.
# Collision shapes (3D)

This guide explains:

- The types of collision shapes available in 3D in Godot.
- Using a convex or a concave mesh as a collision shape.
- Performance considerations regarding 3D collisions.

Godot provides many kinds of collision shapes, with different performance and
accuracy tradeoffs.

You can define the shape of a PhysicsBody3D by adding one or more
CollisionShape3Ds as direct child nodes.
Indirect child nodes (i.e. children of child nodes) will be ignored and won't be
used as collision shapes. Also, note that you must add a Shape3D
resource to collision shape nodes in the Inspector dock.

Note

When you add multiple collision shapes to a single PhysicsBody, you don't
have to worry about them overlapping. They won't "collide" with each other.

## Primitive collision shapes

Godot provides the following primitive collision shape types:

- BoxShape3D
- SphereShape3D
- CapsuleShape3D
- CylinderShape3D

You can represent the collision of most smaller objects using one or more
primitive shapes. However, for more complex objects, such as a large ship or a
whole level, you may need convex or concave shapes instead. More on that below.

We recommend favoring primitive shapes for dynamic objects such as RigidBodies
and CharacterBodies as their behavior is the most reliable. They often provide
better performance as well.

## Convex collision shapes

Convex collision shapes are a compromise
between primitive collision shapes and concave collision shapes. They can
represent shapes of any complexity, but with an important caveat. As their name
implies, an individual shape can only represent a convex shape. For instance,
a pyramid is convex, but a hollow box is concave. To define a concave object
with a single collision shape, you need to use a concave collision shape.

Depending on the object's complexity, you may get better performance by using
multiple convex shapes instead of a concave collision shape. Godot lets you use
convex decomposition to generate convex shapes that roughly match a hollow
object. Note this performance advantage no longer applies after a certain amount
of convex shapes. For large and complex objects such as a whole level, we
recommend using concave shapes instead.

You can generate one or several convex collision shapes from the editor by
selecting a MeshInstance3D and using the Mesh menu at the top of the 3D
viewport. The editor exposes two generation modes:

- Create Single Convex Collision Sibling uses the Quickhull algorithm. It
creates one CollisionShape node with an automatically generated convex
collision shape. Since it only generates a single shape, it provides good
performance and is ideal for small objects.
- Create Multiple Convex Collision Siblings uses the V-HACD algorithm. It
creates several CollisionShape nodes, each with a convex shape. Since it
generates multiple shapes, it is more accurate for concave objects at the cost
of performance. For objects with medium complexity, it will likely be faster
than using a single concave collision shape.

## Concave or trimesh collision shapes

Concave collision shapes, also called trimesh
collision shapes, can take any form, from a few triangles to thousands of
triangles. Concave shapes are the slowest option but are also the most accurate
in Godot. You can only use concave shapes within StaticBodies. They will not
work with CharacterBodies or RigidBodies unless the RigidBody's mode is Static.

Note

Even though concave shapes offer the most accurate collision, contact
reporting can be less precise than primitive shapes.

When not using GridMaps for level design, concave shapes are the best approach
for a level's collision. That said, if your level has small details, you may
want to exclude those from collision for performance and game feel. To do so,
you can build a simplified collision mesh in a 3D modeler and have Godot
generate a collision shape for it automatically. More on that below

Note that unlike primitive and convex shapes, a concave collision shape doesn't
have an actual "volume". You can place objects both outside of the shape as
well as inside.

You can generate a concave collision shape from the editor by selecting a
MeshInstance3D and using the Mesh menu at the top of the 3D viewport. The
editor exposes two options:

- Create Trimesh Static Body is a convenient option. It creates a StaticBody
containing a concave shape matching the mesh's geometry.
- Create Trimesh Collision Sibling creates a CollisionShape node with a
concave shape matching the mesh's geometry.

See also

See Importing 3D scenes for information on how to export models
for Godot and automatically generate collision shapes on import.

## Performance caveats

You aren't limited to a single collision shape per PhysicsBody. Still, we
recommend keeping the number of shapes as low as possible to improve
performance, especially for dynamic objects like RigidBodies and
CharacterBodies. On top of that, avoid translating, rotating, or scaling
CollisionShapes to benefit from the physics engine's internal optimizations.

When using a single non-transformed collision shape in a StaticBody, the
engine's broad phase algorithm can discard inactive PhysicsBodies. The narrow
phase will then only have to take into account the active bodies' shapes. If a
StaticBody has many collision shapes, the broad phase will fail. The narrow
phase, which is slower, must then perform a collision check against each shape.

If you run into performance issues, you may have to make tradeoffs in terms of
accuracy. Most games out there don't have a 100% accurate collision. They find
creative ways to hide it or otherwise make it unnoticeable during normal
gameplay.
# Large world coordinates

Note

Large world coordinates are mainly useful in 3D projects; they are rarely
required in 2D projects. Also, unlike 3D rendering, 2D rendering currently
doesn't benefit from increased precision when large world coordinates are
enabled.

## Why use large world coordinates?

In Godot, physics simulation and rendering both rely on floating-point numbers.
However, in computing, floating-point numbers have limited precision and range.
This can be a problem for games with huge worlds, such as space or planetary-scale
simulation games.

Precision is the greatest when the value is close to 0.0. Precision becomes
gradually lower as the value increases or decreases away from 0.0. This
occurs every time the floating-point number's exponent increases, which
happens when the floating-point number surpasses a power of 2 value (2, 4, 8,
16, …). Every time this occurs, the number's minimum step will increase,
resulting in a loss of precision.

In practice, this means that as the player moves away from the world origin
(Vector2(0, 0) in 2D games or Vector3(0, 0, 0) in 3D games), precision
will decrease.

This loss of precision can result in objects appearing to "vibrate" when far
away from the world origin, as the model's position will snap to the
nearest value that can be represented in a floating-point number. This can also
result in physics glitches that only occur when the player is far from the world
origin.

The range determines the minimum and maximum values that can be stored in the
number. If the player tries to move past this range, they will simply not be
able to. However, in practice, floating-point precision almost always becomes
a problem before the range does.

The range and precision (minimum step between two exponent intervals) are
determined by the floating-point number type. The theoretical range allows
extremely high values to be stored in single-precision floats, but with very low
precision. In practice, a floating-point type that cannot represent all integer
values is not very useful. At extreme values, precision becomes so low that the
number cannot even distinguish two separate integer values from each other.

This is the range where individual integer values can be represented in a
floating-point number:

- Single-precision float range (represent all integers): Between -16,777,216 and 16,777,216
- Double-precision float range (represent all integers): Between -9 quadrillion and 9 quadrillion

Range | Single step | Double step | Comment
[1; 2] | ~0.0000001 | ~1e-15 | Precision becomes greater near 0.0 (this table is abbreviated).
[2; 4] | ~0.0000002 | ~1e-15 |
[4; 8] | ~0.0000005 | ~1e-15 |
[8; 16] | ~0.000001 | ~1e-14 |
[16; 32] | ~0.000002 | ~1e-14 |
[32; 64] | ~0.000004 | ~1e-14 |
[64; 128] | ~0.000008 | ~1e-13 |
[128; 256] | ~0.000015 | ~1e-13 |
[256; 512] | ~0.00003 | ~1e-13 |
[512; 1024] | ~0.00006 | ~1e-12 |
[1024; 2048] | ~0.0001 | ~1e-12 |
[2048; 4096] | ~0.0002 | ~1e-12 | Maximum recommended single-precision range for a first-person 3D game
without rendering artifacts or physics glitches.
[4096; 8192] | ~0.0005 | ~1e-12 | Maximum recommended single-precision range for a third-person 3D game
without rendering artifacts or physics glitches.
[8192; 16384] | ~0.001 | ~1e-12 |
[16384; 32768] | ~0.0019 | ~1e-11 | Maximum recommended single-precision range for a top-down 3D game
without rendering artifacts or physics glitches.
[32768; 65536] | ~0.0039 | ~1e-11 | Maximum recommended single-precision range for any 3D game. Double
precision (large world coordinates) is usually required past this point.
[65536; 131072] | ~0.0078 | ~1e-11 |
[131072; 262144] | ~0.0156 | ~1e-10 |
> 262144 | > ~0.0313 | ~1e-10 (0.0000000001) | Double-precision remains far more precise than single-precision
past this value.

When using single-precision floats, it is possible to go past the suggested
ranges, but more visible artifacting will occur and physics glitches will be
more common (such as the player not walking straight in certain directions).

See also

See the Demystifying Floating Point Precision [https://blog.demofox.org/2017/11/21/]
article for more information.

## How large world coordinates work

Large world coordinates (also known as double-precision physics) increase
the precision level of all floating-point computations within the engine.

By default, float is 64-bit in GDScript, but Vector2,
Vector3 and Vector4 are 32-bit. This means that the
precision of vector types is much more limited. To resolve this, we can increase
the number of bits used to represent a floating-point number in a Vector type.
This results in an exponential increase in precision, which means the final
value is not just twice as precise, but potentially thousands of times more
precise at high values. The maximum value that can be represented is also
greatly increased by going from a single-precision float to a double-precision
float.

To avoid model snapping issues when far away from the world origin, Godot's 3D
rendering engine will increase its precision for rendering operations when large
world coordinates are enabled. The shaders do not use double-precision floats
for performance reasons, but an alternative solution [https://github.com/godotengine/godot/pull/66178]
is used to emulate double precision for rendering using single-precision floats.

Note

Enabling large world coordinates comes with a performance and memory usage
penalty, especially on 32-bit CPUs. Only enable large world coordinates if
you actually need them.

This feature is tailored towards mid-range/high-end desktop platforms. Large
world coordinates may not perform well on low-end mobile devices, unless you
take steps to reduce CPU usage with other means (such as decreasing the
number of physics ticks per second).

On low-end platforms, an origin shifting approach can be used instead to
allow for large worlds without using double-precision physics and rendering.
Origin shifting works with single-precision floats, but it introduces more
complexity to game logic, especially in multiplayer games. Therefore, origin
shifting is not detailed on this page.

## Who are large world coordinates for?

Large world coordinates are typically required for 3D space or planetary-scale
simulation games. This extends to games that require supporting very fast
movement speeds, but also very slow and precise movements at times.

On the other hand, it's important to only use large world coordinates when
actually required (for performance reasons). Large world coordinates are usually
not required for:

- 2D games, as precision issues are usually less noticeable.
- Games with small-scale or medium-scale worlds.
- Games with large worlds, but split into different levels with loading
sequences in between. You can center each level portion around the world
origin to avoid precision issues without a performance penalty.
- Open world games with a playable on-foot area not exceeding 8192×8192 meters
(centered around the world origin). As shown in the above table, the level of
precision remains acceptable within that range, even for a first-person game.

If in doubt, you probably don't need to use large world coordinates in your
project. For reference, most modern AAA open world titles don't use a large
world coordinates system and still rely on single-precision floats for both
rendering and physics.

## Enabling large world coordinates

This process requires recompiling the editor and all export template binaries
you intend to use. If you only intend to export your project in release mode,
you can skip the compilation of debug export templates. In any case, you'll need
to compile an editor build so you can test your large precision world without
having to export the project every time.

See the Compiling section for compiling
instructions for each target platform. You will need to add the precision=double
SCons option when compiling the editor and export templates.

The resulting binaries will be named with a .double suffix to distinguish
them from single-precision binaries (which lack any precision suffix). You can
then specify the binaries as custom export templates in your project's export
presets in the Export dialog.

## Compatibility between single-precision and double-precision builds

When saving a binary resource using the ResourceSaver singleton,
a special flag is stored in the file if the resource was saved using a build
that uses double-precision numbers. As a result, all binary resources will
change on disk when you switch to a double-precision build and save over them.

Both single-precision and double-precision builds support using the
ResourceLoader singleton on resources that use this special flag.
This means single-precision builds can load resources saved using
double-precision builds and vice versa. Text-based resources don't store a
double-precision flag, as they don't require such a flag for correct reading.

### Known incompatibilities

- In a networked multiplayer game, the server and all clients should be using
the same build type to ensure precision remains consistent across clients.
Using different build types may work, but various issues can occur.
- The GDExtension API changes in an incompatible way in double-precision builds.
This means extensions must be rebuilt to work with double-precision
builds. On the extension developer's end, the REAL_T_IS_DOUBLE define is
enabled when building a GDExtension with precision=double.
real_t can be used as an alias for float in single-precision builds,
and double in double-precision builds.

## Limitations

Since 3D rendering shaders don't actually use double-precision floats, there are
some limitations when it comes to 3D rendering precision:

- Triplanar mapping doesn't
benefit from increased precision. Materials using triplanar mapping will exhibit
visible jittering when far away from the world origin.
- GPUParticles3D nodes with Local Coords disabled will not benefit
from increased precision. This can cause visible particle snapping to occur
when far away from the world origin. Nodes with Local Coords enabled,
as well as CPUParticles3D nodes, will still benefit from increased precision.
- Shaders using the skip_vertex_transform or world_vertex_coords render modes
don't benefit from increased precision.
- In double-precision builds, world space coordinates in a shader fragment()
function can't be reconstructed from view space, for example:
vec3 world = (INV_VIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;

Instead, calculate the world space coordinates in the vertex() function and
pass them using a varying, for example:
varying vec3 world;
void vertex() {
    world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

2D rendering currently doesn't benefit from increased precision when large world
coordinates are enabled. This can cause visible model snapping to occur when
far away from the world origin (starting from a few million pixels at typical
zoom levels). 2D physics calculations will still benefit from increased
precision though.
# Physics Interpolation

- Quick start guide
- Introduction
- Using physics interpolation
- Advanced physics interpolation
- 2D and 3D physics interpolation
# Quick start guide

- Turn on physics interpolation: Project Settings > Physics > Common > Physics Interpolation
- Make sure you move objects and run your game logic in _physics_process()
rather than _process(). This includes moving objects directly and
indirectly (by e.g. moving a parent, or using another mechanism to automatically
move nodes).
- Be sure to call Node.reset_physics_interpolation
on nodes after you first position or teleport them, to prevent "streaking".
- Temporarily try setting Project Settings > Physics > Common > Physics Ticks per Second
to 10 to see the difference with and without interpolation.
# Introduction

## Physics ticks and rendered frames

One key concept to understand in Godot is the distinction between physics ticks
(sometimes referred to as iterations or physics frames), and rendered frames. The
physics proceeds at a fixed tick rate (set in Project Settings > Physics > Common > Physics Tick per Second),
which defaults to 60 ticks per second.

However, the engine does not necessarily render at the same rate. Although many
monitors refresh at 60 Hz (cycles per second), many refresh at completely different
frequencies (e.g. 75 Hz, 144 Hz, 240 Hz or more). Even though a monitor may be able
to show a new frame e.g. 60 times a second, there is no guarantee that the CPU and
GPU will be able to supply frames at this rate. For instance, when running with
V-Sync, the computer may be too slow for 60 and only reach the deadlines for 30
FPS, in which case the frames you see will change at 30 FPS (resulting in
stuttering).

But there is a problem here. What happens if the physics ticks do not coincide with
frames? What happens if the physics tick rate is out of phase with the frame rate?
Or worse, what happens if the physics tick rate is lower than the rendered frame
rate?

This problem is easier to understand if we consider an extreme scenario. If you set
the physics tick rate to 10 ticks per second, in a simple game with a rendered
frame rate of 60 FPS. If we plot a graph of the positions of an object against the
rendered frames, you can see that the positions will appear to "jump" every 1/10th
of a second, rather than giving a smooth motion. When the physics calculates a new
position for a new object, it is not rendered in this position for just one frame,
but for 6 frames.

![../../../_images/fti_graph_fixed_ticks.png](../../../_images/fti_graph_fixed_ticks.png)

This jump can be seen in other combinations of tick / frame rate as glitches, or
jitter, caused by this staircasing effect due to the discrepancy between physics
tick time and rendered frame time.

## What can we do about frames and ticks being out of sync?

### Lock the tick / frame rate together?

The most obvious solution is to get rid of the problem, by ensuring there is a
physics tick that coincides with every frame. This used to be the approach on old
consoles and fixed hardware computers. If you know that every player will be using
the same hardware, you can ensure it is fast enough to calculate ticks and frames
at e.g. 50 FPS, and you will be sure it will work great for everybody.

However, modern games are often no longer made for fixed hardware. You will often
be planning to release on desktop computers, mobiles, and more. All of which have
huge variations in performance, as well as different monitor refresh rates. We need
to come up with a better way of dealing with the problem.

### Adapt the tick rate?

Instead of designing the game at a fixed physics tick rate, we could allow the tick
rate to scale according to the end user's hardware. We could for example use a fixed
tick rate that works for that hardware, or even vary the duration of each physics
tick to match a particular frame duration.

This works, but there is a problem. Physics (and game logic, which is often also
run in the _physics_process) work best and most consistently when run at a
fixed, predetermined tick rate. If you attempt to run a racing game physics
that has been designed for 60 TPS (ticks per second) at e.g. 10 TPS, the physics
will behave completely differently. Controls may be less responsive, collisions /
trajectories can be completely different. You may test your game thoroughly at 60
TPS, then find it breaks on end users' machines when it runs at a different tick
rate.

This can make quality assurance difficult with hard to reproduce bugs, especially
in AAA games where problems of this sort can be very costly. This can also be
problematic for multiplayer games for competitive integrity, as running the game at
certain tick rates may be more advantageous than others.

### Lock the tick rate, but use interpolation to smooth frames in between physics ticks

This has become one of the most popular approaches to deal with the problem,
although it is optional and disabled by default.

We have established that the most desirable physics/game logic arrangement for
consistency and predictability is a physics tick rate that is fixed at design-time.
The problem is the discrepancy between the physics position recorded, and where we
"want" a physics object to be shown on a frame to give smooth motion.

The answer turns out to be simple, but can be a little hard to get your head around
at first.

Instead of keeping track of just the current position of a physics object in the
engine, we keep track of both the current position of the object, and the previous
position on the previous physics tick.

Why do we need the previous position (in fact the entire transform, including
rotation and scaling)? By using a little math magic, we can use interpolation
to calculate what the transform of the object would be between those two points, in
our ideal world of smooth continuous movement.

![../../../_images/fti_graph_interpolated.png](../../../_images/fti_graph_interpolated.png)

### Linear interpolation

The simplest way to achieve this is linear interpolation, or lerping, which you may
have used before.

Let us consider only the position, and a situation where we know that the previous
physics tick X coordinate was 10 units, and the current physics tick X coordinate
is 30 units.

Note

Although the maths is explained here, you do not have to worry about the
details, as this step will be performed for you. Under the hood, Godot
may use more complex forms of interpolation, but linear interpolation is
the easiest in terms of explanation.

### The physics interpolation fraction

If our physics ticks are happening 10 times per second (for this example), what
happens if our rendered frame takes place at time 0.12 seconds? We can do some math
to figure out where the object would be to obtain a smooth motion between the two
ticks.

First of all, we have to calculate how far through the physics tick we want the
object to be. If the last physics tick took place at 0.1 seconds, we are 0.02
seconds (0.12 - 0.1) through a tick that we know will take 0.1 seconds (10 ticks
per second). The fraction through the tick is thus:

```gdscript
fraction = 0.02 / 0.10
fraction = 0.2
```

This is called the physics interpolation fraction, and is handily calculated
for you by Godot. It can be retrieved on any frame by calling Engine.get_physics_interpolation_fraction.

### Calculating the interpolated position

Once we have the interpolation fraction, we can insert it into a standard linear
interpolation equation. The X coordinate would thus be:

```gdscript
x_interpolated = x_prev + ((x_curr - x_prev) * 0.2)
```

So substituting our x_prev as 10, and x_curr as 30:

```gdscript
x_interpolated = 10 + ((30 - 10) * 0.2)
x_interpolated = 10 + 4
x_interpolated = 14
```

Let's break that down:

- We know the X starts from the coordinate on the previous tick (x_prev) which
is 10 units.
- We know that after the full tick, the difference between the current tick and the
previous tick will have been added (x_curr - x_prev) (which is 20 units).
- The only thing we need to vary is the proportion of this difference we add,
according to how far we are through the physics tick.

Note

Although this example interpolates the position, the same thing can be
done with the rotation and scale of objects. It is not necessary to know
the details as Godot will do all this for you.

### Smoothed transformations between physics ticks?

Putting all this together shows that it should be possible to have a nice smooth
estimation of the transform of objects between the current and previous physics
tick.

But wait, you may have noticed something. If we are interpolating between the
current and previous ticks, we are not estimating the position of the object now,
we are estimating the position of the object in the past. To be exact, we are
estimating the position of the object between 1 and 2 ticks into the past.

### In the past

What does this mean? This scheme does work, but it does mean we are effectively
introducing a delay between what we see on the screen, and where the objects
should be.

In practice, most people won't notice this delay, or rather, it is typically not
objectionable. There are already significant delays involved in games, we just
don't typically notice them. The most significant effect is there can be a slight
delay to input, which can be a factor in fast twitch games. In some of these fast
input situations, you may wish to turn off physics interpolation and use a
different scheme, or use a high tick rate, which mitigates these delays.

### Why look into the past? Why not predict the future?

There is an alternative to this scheme, which is: instead of interpolating between
the previous and current tick, we use maths to extrapolate into the future. We
try to predict where the object will be, rather than show it where it was. This
can be done and may be offered as an option in future, but there are some
significant downsides:

- The prediction may not be correct, especially when an object collides with
another object during the physics tick.
- Where a prediction was incorrect, the object may extrapolate into an "impossible"
position, like inside a wall.
- Providing the movement speed is slow, these incorrect predictions may not be too
much of a problem.
- When a prediction was incorrect, the object may have to jump or snap back onto
the corrected path. This can be visually jarring.

### Fixed timestep interpolation

In Godot this whole system is referred to as physics interpolation, but you may
also hear it referred to as "fixed timestep interpolation", as it is
interpolating between objects moved with a fixed timestep (physics ticks per
second). In some ways the second term is more accurate, because it can also be used
to interpolate objects that are not driven by physics.

Tip

Although physics interpolation is usually a good choice, there are
exceptions where you may choose not to use Godot's built-in physics
interpolation (or use it in a limited fashion). An example category is
internet multiplayer games. Multiplayer games often receive tick or timing
based information from other players or a server and these may not
coincide with local physics ticks, so a custom interpolation technique can
often be a better fit.
# Using physics interpolation

How do we incorporate physics interpolation into a Godot game? Are there any
caveats?

We have tried to make the system as easy to use as possible, and many existing
games will work with few changes. That said there are some situations which require
special treatment, and these will be described.

## Turn on the physics interpolation setting

The first step is to turn on physics interpolation in
Project Settings > Physics > Common > Physics Interpolation
You can now run your game.

It is likely that nothing looks hugely different, particularly if you are running
physics at 60 TPS or a multiple of it. However, quite a bit more is happening
behind the scenes.

Tip

To convert an existing game to use interpolation, it is highly recommended that
you temporarily set
Project Settings > Physics > Common > Physics Tick per Second
to a low value such as 10, which will make interpolation problems more obvious.

## Move (almost) all game logic from _process to _physics_process

The most fundamental requirement for physics interpolation (which you may be doing
already) is that you should be moving and performing game logic on your objects
within _physics_process (which runs at a physics tick) rather than _process
(which runs on a rendered frame). This means your scripts should typically be doing
the bulk of their processing within _physics_process, including responding to
input and AI.

Setting the transform of objects only within physics ticks allows the automatic
interpolation to deal with transforms between physics ticks, and ensures the game
will run the same whatever machine it is run on. As a bonus, this also reduces CPU
usage if the game is rendering at high FPS, since AI logic (for example) will no
longer run on every rendered frame.

Note

If you attempt to set the transform of interpolated objects outside the
physics tick, the calculations for the interpolated position will be
incorrect, and you will get jitter. This jitter may not be visible on
your machine, but it will occur for some players. For this reason,
setting the transform of interpolated objects should be avoided outside
of the physics tick. Godot will attempt to produce warnings in the editor
if this case is detected.

Tip

This is only a soft rule. There are some occasions where you might want
to teleport objects outside of the physics tick (for instance when
starting a level, or respawning objects). Still, in general, you should be
applying transforms from the physics tick.

## Ensure that all indirect movement happens during physics ticks

Consider that in Godot, nodes can be moved not just directly in your own scripts,
but also by automatic methods such as tweening, animation, and navigation. All
these methods should also have their timing set to operate on the physics tick
rather than each frame ("idle"), if you are using them to move objects (these
methods can also be used to control properties that are not interpolated).

Note

Also consider that nodes can be moved not just by moving themselves, but
also by moving parent nodes in the SceneTree. The
movement of parents should therefore also only occur during physics ticks.

## Choose a physics tick rate

When using physics interpolation, the rendering is decoupled from physics, and you
can choose any value that makes sense for your game. You are no longer limited to
values that are multiples of the user's monitor refresh rate (for stutter-free
gameplay if the target FPS is reached).

As a rough guide:

Low tick rates (10-30) | Medium tick rates (30-60) | High tick rates (60+)
Better CPU performance | Good physics behavior in complex scenes | Good with fast physics
Add some delay to input | Good for first person games | Good for racing games
Simple physics behaviour |  |

Note

You can always change the tick rate as you develop, it is as simple as
changing the project setting.

## Call reset_physics_interpolation() when teleporting objects

Most of the time, interpolation is what you want between two physics ticks.
However, there is one situation in which it may not be what you want. That is
when you are initially placing objects, or moving them to a new location. Here, you
don't want a smooth motion between where the object was (e.g. the origin) and the
initial position - you want an instantaneous move.

The solution to this is to call the Node.reset_physics_interpolation
function. What this function does under the hood is set the internally stored
previous transform of the object to be equal to the current transform. This
ensures that when interpolating between these two equal transforms, there will be
no movement.

Even if you forget to call this, it will usually not be a problem in most
situations (especially at high tick rates). This is something you can easily leave
to the polishing phase of your game. The worst that will happen is seeing a
streaking motion for a frame or so when you move them - you will know when you need
it!

There are actually two ways to use reset_physics_interpolation():

Standing start (e.g. player)

1. Set the initial transform
2. Call reset_physics_interpolation()

The previous and current transforms will be identical, resulting in no initial
movement.

Moving start (e.g. bullet)

1. Set the initial transform
2. Call reset_physics_interpolation()
3. Immediately set the transform expected after the first tick of motion

The previous transform will be the starting position, and the current transform
will act as though a tick of simulation has already taken place. This will
immediately start moving the object, instead of having a tick delay standing still.

Important

Make sure you set the transform and call
reset_physics_interpolation() in the correct order as shown
above, otherwise you will see unwanted "streaking".

## Testing and debugging tips

Even if you intend to run physics at 60 TPS, in order to thoroughly test your
interpolation and get the smoothest gameplay, it is highly recommended to
temporarily set the physics tick rate to a low value such as 10 TPS.

The gameplay may not work perfectly, but it should enable you to more easily see
cases where you should be calling Node.reset_physics_interpolation,
or where you should be using your own custom interpolation on e.g. a
Camera3D. Once you have these cases fixed, you can set the
physics tick rate back to the desired setting.

The other great advantage to testing at a low tick rate is you can often notice
other game systems that are synchronized to the physics tick and creating glitches
which you may want to work around. Typical examples include setting animation blend
values, which you may decide to set in _process() and interpolate manually.

Note

In 2D, the position of visible collision shapes shown by the
Debug > Visible Collision Shapes
option will take physics interpolation into account.

By contrast, in 3D, the position of visible collision shapes will not
take physics interpolation into account. This means the visible collision
shapes can appear to move less smoothly and appear slightly in front of the
object's visual representation when the object is moving. This is not a bug,
but a consequence of how physics interpolation is implemented in 3D.
# Advanced physics interpolation

Although the previous instructions will give satisfactory results in a lot of games,
in some cases you will want to go a stage further to get the best possible results
and the smoothest possible experience.

## Exceptions to automatic physics interpolation

Even with physics interpolation active, there may be some local situations where
you would benefit from disabling automatic interpolation for a
Node (or branch of the SceneTree), and
have the finer control of performing interpolation manually.

This is possible using the Node.physics_interpolation_mode
property which is present in all Nodes. If you for example, turn off interpolation
for a Node, the children will recursively also be affected (as they default to
inheriting the parent setting). This means you can easily disable interpolation for
an entire subscene.

![../../../_images/physics_interpolation_mode.png](../../../_images/physics_interpolation_mode.png)

It is worth noting that, both in 2D and 3D, physics interpolation is performed
on the local transform of each instance. During rendering, interpolated local
transforms are passed down to children.

This means that if a parent has physics_interpolation_mode set to On,
but the child is set to Off, the child will still be interpolated if the parent
is moving. Only the child's local transform is uninterpolated.
Controlling the on / off behavior of nodes therefore requires some
thought and planning.

The most common situation where you may want to perform your own interpolation is
Cameras.

### Cameras

In many cases, a Camera3D can use automatic interpolation
just like any other node. However, for best results, especially at low physics tick
rates, it is recommended that you take a manual approach to camera interpolation.

This is because viewers are very sensitive to camera movement. For instance, a
Camera3D that realigns slightly every 1/10th of a second (at 10tps tick rate) will
often be noticeable. You can get a much smoother result by moving the camera each
frame in _process, and following an interpolated target manually.

### Manual camera interpolation

#### Ensure the camera is using global coordinate space

The very first step when performing manual camera interpolation is to make sure the
Camera3D transform is specified in global space rather than inheriting the
transform of a moving parent. This is because feedback can occur between the
movement of a parent node of a Camera3D and the movement of the camera Node itself,
which can mess up the interpolation.

There are two ways of doing this:

1. Move the Camera3D so it is independent on its own branch, rather than being a child of a moving object.

![../../../_images/fti_camera_worldspace.png](../../../_images/fti_camera_worldspace.png)

1. Call Node3D.top_level and set this to true, which will make the Camera ignore the transform of its parent.

#### Typical example

A typical example of a custom approach is to use the look_at function in the
Camera3D every frame in _process() to look at a target node (such as the player).

But there is a problem. If we use the traditional get_global_transform() on a
Camera3D "target" node, this transform will only focus the Camera3D on the target at
the current physics tick. This is not what we want, as the camera will jump
about on each physics tick as the target moves. Even though the camera may be
updated each frame, this does not help give smooth motion if the target is only
changing each physics tick.

#### get_global_transform_interpolated()

What we really want to focus the camera on, is not the position of the target on
the physics tick, but the interpolated position, i.e. the position at which the
target will be rendered.

We can do this using the Node3D.get_global_transform_interpolated
function. This acts exactly like getting Node3D.global_transform
but it gives you the interpolated transform (during a _process() call).

Important

get_global_transform_interpolated() should only be used once or
twice for special cases such as cameras. It should not be used
all over the place in your code (both for performance reasons, and
to give correct gameplay).

Note

Aside from exceptions like the camera, in most cases, your game logic
should be in _physics_process(). In game logic you should be calling
get_global_transform() or get_transform(), which will give the
current physics transform (in global or local space respectively), which
is usually what you will want for gameplay code.

#### Example manual camera script

Here is an example of a simple fixed camera which follows an interpolated target:

```gdscript
extends Camera3D
# Node that the camera will follow
var _target
# We will smoothly lerp to follow the target
# rather than follow exactly
var _target_pos : Vector3 = Vector3()
func _ready() -> void:
    # Find the target node
    _target = get_node("../Player")
    # Turn off automatic physics interpolation for the Camera3D,
    # we will be doing this manually
    set_physics_interpolation_mode(Node.PHYSICS_INTERPOLATION_MODE_OFF)
func _process(delta: float) -> void:
    # Find the current interpolated transform of the target
    var tr : Transform = _target.get_global_transform_interpolated()
    # Provide some delayed smoothed lerping towards the target position
    _target_pos = lerp(_target_pos, tr.origin, min(delta, 1.0))
    # Fixed camera position, but it will follow the target
    look_at(_target_pos, Vector3(0, 1, 0))
```

#### Mouse look

Mouse look is a very common way of controlling cameras. But there is a problem.
Unlike keyboard input which can be sampled periodically on the physics tick, mouse
move events can come in continuously. The camera will be expected to react and
follow these mouse movements on the next frame, rather than waiting until the next
physics tick.

In this situation, it can be better to disable physics interpolation for the camera
node (using Node.physics_interpolation_mode)
and directly apply the mouse input to the camera rotation, rather than apply it in
_physics_process.

Sometimes, especially with cameras, you will want to use a combination of
interpolation and non-interpolation:

- A first person camera may position the camera at a player location (perhaps using
Node3D.get_global_transform_interpolated),
but control the Camera rotation from mouse look without interpolation.
- A third person camera may similarly determine the look at (target location) of the camera using
Node3D.get_global_transform_interpolated,
but position the camera using mouse look without interpolation.

There are many permutations and variations of camera types, but it should be clear
that in many cases, disabling automatic physics interpolation and handling this
yourself can give a better result.

### Disabling interpolation on other nodes

Although cameras are the most common example, there are a number of cases when you
may wish other nodes to control their own interpolation, or be non-interpolated.
Consider for example, a player in a top view game whose rotation is controlled by
mouse look. Disabling physics rotation allows the player rotation to match the
mouse in real-time.

### MultiMeshes

Although most visual Nodes follow the single Node single visual instance paradigm,
MultiMeshes can control several instances from the same Node. Therefore, they have
some extra functions for controlling interpolation functionality on a
per-instance basis. You should explore these functions if you are using
interpolated MultiMeshes.

- MultiMesh.reset_instance_physics_interpolation
- MultiMesh.set_buffer_interpolated

Full details are in the MultiMesh documentation.
# 2D and 3D physics interpolation

Generally 2D and 3D physics interpolation work in very similar ways. However, there
are a few differences, which will be described here.

## 2D Particles

Currently only CPUParticles2D are supported for physics interpolation in 2D. It
is recommended to use a physics tick rate of at least 20-30 ticks per second to
keep particles looking fluid.

Particles2D (GPU particles) are not yet interpolated, so for now it is
recommended to convert to CPUParticles2D (but keep a backup of your
Particles2D in case we get these working).

## Other

- get_global_transform_interpolated() is currently only available for 3D.
- MultiMeshes are supported in both 2D and 3D.
- Physics interpolation in 2D is implemented on the server side, which means it's
effective on physics bodies created using low-level servers.
In contrast, physics interpolation in 3D is implemented on the scene side.
This means it does not affect physics bodies created using servers. These must be
interpolated manually instead. See the
pull request description [https://github.com/godotengine/godot/pull/104269]
for the rationale on this design decision.
# Troubleshooting physics issues

When working with a physics engine, you may encounter unexpected results.

While many of these issues can be resolved through configuration, some of them
are the result of engine bugs. For known issues related to the physics engine,
see
open physics-related issues on GitHub [https://github.com/godotengine/godot/issues?q=is%3Aopen+is%3Aissue+label%3Atopic%3Aphysics].
Looking through closed issues [https://github.com/godotengine/godot/issues?q=+is%3Aclosed+is%3Aissue+label%3Atopic%3Aphysics]
can also help answer questions related to physics engine behavior.

## Objects are passing through each other at high speeds

This is known as tunneling. Enabling Continuous CD (Continuous Collision Detection) in the RigidBody
properties can sometimes resolve this issue. If this does not help, there are
other solutions you can try:

- Make your static collision shapes thicker. For example, if you have a thin
floor that the player can't get below in some way, you can make the collider
thicker than the floor's visual representation.
- Modify your fast-moving object's collision shape depending on its movement
speed. The faster the object moves, the larger the collision shape should
extend outside of the object to ensure it can collide with thin walls more
reliably.
- Increase Physics Ticks per Second
in the advanced Project Settings. While
this has other benefits (such as more stable simulation and reduced input
lag), this increases CPU utilization and may not be viable for mobile/web
platforms. Multipliers of the default value of 60 (such as 120, 180
or 240) should be preferred for a smooth appearance on most displays.

## Stacked objects are unstable and wobbly

Despite seeming like a simple problem, stable RigidBody simulation with stacked
objects is difficult to implement in a physics engine. This is caused by
integrating forces going against each other. The more stacked objects are
present, the stronger the forces will be against each other. This eventually
causes the simulation to become wobbly, making the objects unable to rest on top
of each other without moving.

Increasing the physics simulation rate can help alleviate this issue. To do so,
increase Physics Ticks per Second
in the advanced Project Settings. Note
that increases CPU utilization and may not be viable for mobile/web platforms.
Multipliers of the default value of 60 (such as 120, 180 or 240)
should be preferred for a smooth appearance on most displays.

In 3D, switching the physics engine from the default GodotPhysics to Jolt
can also improve stability. See Using Jolt Physics for more information.

## Scaled physics bodies or collision shapes do not collide correctly

Godot does not currently support scaling of physics bodies or collision shapes.
As a workaround, change the collision shape's extents instead of changing its
scale. If you want the visual representation's scale to change as well, change
the scale of the underlying visual representation (Sprite2D, MeshInstance3D, …)
and change the collision shape's extents separately. Make sure the collision
shape is not a child of the visual representation in this case.

Since resources are shared by default, you'll have to make the collision shape
resource unique if you don't want the change to be applied to all nodes using
the same collision shape resource in the scene. This can be done in two ways:

- In the editor, by clicking Make Unique in the CollisionShape
resource dropdown in the inspector, then changing its size.
- In a script, by calling duplicate() in a script on the collision shape
resource before changing its size.

## Thin objects are wobbly when resting on the floor

This can be due to one of two causes:

- The floor's collision shape is too thin.
- The RigidBody's collision shape is too thin.

In the first case, this can be alleviated by making the floor's collision shape
thicker. For example, if you have a thin floor that the player can't get below
in some way, you can make the collider thicker than the floor's visual
representation.

In the second case, this can usually only be resolved by increasing the physics
simulation rate (as making the shape thicker would cause a disconnect between
the RigidBody's visual representation and its collision).

In both cases, increasing the physics simulation rate can also help alleviate
this issue. To do so, increase
Physics Ticks per Second
in the advanced
Project Settings. Note that this increases CPU utilization and may not be viable
for mobile/web platforms. Multipliers of the default value of 60 (such as
120, 180 or 240) should be preferred for a smooth appearance on most
displays.

## Cylinder collision shapes are unstable

Switching the physics engine from the default GodotPhysics to Jolt
should make cylinder collision shapes more reliable.
See Using Jolt Physics for more information.

During the transition from Bullet to GodotPhysics in Godot 4, cylinder collision
shapes had to be reimplemented from scratch. However, cylinder collision shapes
are one of the most difficult shapes to support, which is why many other physics
engines don't provide any support for them. There are several known bugs with
cylinder collision shapes currently.

If you are sticking to GodotPhysics, we recommend using box or capsule collision
shapes for characters for now. Boxes generally provide the best reliability,
but have the downside of making the character take more space diagonally.
Capsule collision shapes do not have this downside, but their shape can make
precision platforming more difficult.

## VehicleBody simulation is unstable, especially at high speeds

When a physics body moves at a high speed, it travels a large distance between
each physics step. For instance, when using the 1 unit = 1 meter convention in
3D, a vehicle moving at 360 km/h will travel 100 units per second. With the
default physics simulation rate of 60 Hz, the vehicle moves by ~1.67 units each
physics tick. This means that small objects may be ignored entirely by the
vehicle (due to tunneling), but also that the simulation has little data to work
with in general at such a high speed.

Fast-moving vehicles can benefit a lot from an increased physics simulation
rate. To do so, increase
Physics Ticks per Second
in the advanced Project
Settings. Note that this increases CPU utilization and may not be viable for
mobile/web platforms. Multipliers of the default value of 60 (such as
120, 180 or 240) should be preferred for a smooth appearance on most
displays.

## Collision results in bumps when an object moves across tiles

This is a known issue in the physics engine caused by the object bumping on a
shape's edges, even though that edge is covered by another shape. This can occur
in both 2D and 3D.

The best way to work around this issue is to create a "composite" collider. This
means that instead of individual tiles having their collision, you create a
single collision shape representing the collision for a group of tiles.
Typically, you should split composite colliders on a per-island basis (which
means each group of touching tiles gets its own collider).

Using a composite collider can also improve physics simulation performance in
certain cases. However, since the composite collision shape is much more
complex, this may not be a net performance win in all cases.

Tip

In Godot 4.5 and later, creating a composite collider is automatically done
when using a TileMapLayer node. The chunk size (16 tiles on each axis
by default) can be set using the Physics Quadrant Size property in the
TileMapLayer inspector. Larger values provide more reliable collision,
at the cost of slower updates when the TileMap is changed.

## Framerate drops when an object touches another object

This is likely due to one of the objects using a collision shape that is too
complex. Convex collision shapes should use a number of shapes as low as
possible for performance reasons. When relying on Godot's automatic generation,
it's possible that you ended up with dozens if not hundreds of shapes created
for a single convex shape collision resource.

In some cases, replacing a convex collider with a couple of primitive collision
shapes (box, sphere, or capsule) can deliver better performance.

This issue can also occur with StaticBodies that use very detailed trimesh
(concave) collisions. In this case, use a simplified representation of the level
geometry as a collider. Not only this will improve physics simulation
performance significantly, but this can also improve stability by letting you
remove small fixtures and crevices from being considered by collision.

In 3D, switching the physics engine from the default GodotPhysics to Jolt
can also improve performance. See Using Jolt Physics for more information.

## Framerate suddenly drops to a very low value beyond a certain amount of physics simulation

This occurs because the physics engine can't keep up with the expected
simulation rate. In this case, the framerate will start dropping, but the engine
is only allowed to simulate a certain number of physics steps per rendered
frame. This snowballs into a situation where framerate keeps dropping until it
reaches a very low framerate (typically 1-2 FPS) and is called the physics
spiral of death.

To avoid this, you should check for situations in your project that can cause
excessive number of physics simulations to occur at the same time (or with
excessively complex collision shapes). If these situations cannot be avoided,
you can increase the Max Physics Steps per Frame project setting and/or
reduce Physics Ticks per Second to alleviate this.

## Physics simulation is unreliable when far away from the world origin

This is caused by floating-point precision errors, which become more pronounced
as the physics simulation occurs further away from the world origin. This issue
also affects rendering, which results in wobbly camera movement when far away
from the world origin. See Large world coordinates for more
information.
# Platform-specific

Godot supports both running the editor and exporting projects on several
platforms. Usage of the engine is generally similar across platforms, but there
are some platform-specific considerations, which are covered in this section.

See also

For platform-specific versions of the editor, see Using the XR editor,
Using the Android editor, and Using the Web editor. For
exporting to specific platforms, see the Export section.

- Linux
- Android
- iOS plugins
- Web
