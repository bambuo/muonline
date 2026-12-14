# Vector math

## Introduction

This tutorial is a short and practical introduction to linear algebra as it
applies to game development. Linear algebra is the study of vectors and their
uses. Vectors have many applications in both 2D and 3D development and Godot
uses them extensively. Developing a good understanding of vector math is
essential to becoming a strong game developer.

Note

This tutorial is not a formal textbook on linear algebra. We will
only be looking at how it is applied to game development. For a
broader look at the mathematics, see
https://www.khanacademy.org/math/linear-algebra

## Coordinate systems (2D)

In 2D space, coordinates are defined using a horizontal axis (x) and a
vertical axis (y). A particular position in 2D space is written as a pair of
values such as (4, 3).

![../../_images/vector_axis1.png](../../_images/vector_axis1.png)

Note

If you're new to computer graphics, it might seem odd that the
positive y axis points downwards instead of upwards, as you
probably learned in math class. However, this is common in most
computer graphics applications.

Any position in the 2D plane can be identified by a pair of numbers in this way.
However, we can also think of the position (4, 3) as an offset from the
(0, 0) point, or origin. Draw an arrow pointing from the origin to the
point:

![../../_images/vector_xy1.png](../../_images/vector_xy1.png)

This is a vector. A vector represents a lot of useful information. As well
as telling us that the point is at (4, 3), we can also think of it as an
angle θ (theta) and a length (or magnitude) m. In this case, the arrow
is a position vector - it denotes a position in space, relative to the
origin.

A very important point to consider about vectors is that they only represent
relative direction and magnitude. There is no concept of a vector's
position. The following two vectors are identical:

![../../_images/vector_xy2.png](../../_images/vector_xy2.png)

Both vectors represent a point 4 units to the right and 3 units below some
starting point. It does not matter where on the plane you draw the vector, it
always represents a relative direction and magnitude.

## Vector operations

You can use either method (x and y coordinates or angle and magnitude) to refer
to a vector, but for convenience, programmers typically use the coordinate
notation. For example, in Godot, the origin is the top-left corner of the
screen, so to place a 2D node named Node2D 400 pixels to the right and 300
pixels down, use the following code:

```
$Node2D.position = Vector2(400, 300)
```

```
var node2D = GetNode("Node2D");
node2D.Position = new Vector2(400, 300);
```

Godot supports both Vector2 and Vector3 for 2D and 3D usage, respectively. The same mathematical rules
discussed in this article apply to both types, and wherever we link to
Vector2 methods in the class reference, you can also check out their
Vector3 counterparts.

### Member access

The individual components of the vector can be accessed directly by name.

```
# Create a vector with coordinates (2, 5).
var a = Vector2(2, 5)
# Create a vector and assign x and y manually.
var b = Vector2()
b.x = 3
b.y = 1
```

```
// Create a vector with coordinates (2, 5).
var a = new Vector2(2, 5);
// Create a vector and assign x and y manually.
var b = new Vector2();
b.X = 3;
b.Y = 1;
```

### Adding vectors

When adding or subtracting two vectors, the corresponding components are added:

```
var c = a + b  # (2, 5) + (3, 1) = (5, 6)
```

```
var c = a + b;  // (2, 5) + (3, 1) = (5, 6)
```

We can also see this visually by adding the second vector at the end of
the first:

![../../_images/vector_add1.png](../../_images/vector_add1.png)

Note that adding a + b gives the same result as b + a.

### Scalar multiplication

Note

Vectors represent both direction and magnitude. A value representing
only magnitude is called a scalar. Scalars use the
float type in Godot.

A vector can be multiplied by a scalar:

```
var c = a * 2  # (2, 5) * 2 = (4, 10)
var d = b / 3  # (3, 6) / 3 = (1, 2)
var e = d * -2 # (1, 2) * -2 = (-2, -4)
```

```
var c = a * 2;  // (2, 5) * 2 = (4, 10)
var d = b / 3;  // (3, 6) / 3 = (1, 2)
var e = d * -2; // (1, 2) * -2 = (-2, -4)
```

![../../_images/vector_mult1.png](../../_images/vector_mult1.png)

Note

Multiplying a vector by a positive scalar does not change its direction, only
its magnitude. Multiplying with a negative scalar results in a vector in the
opposite direction. This is how you scale a vector.

## Practical applications

Let's look at two common uses for vector addition and subtraction.

### Movement

A vector can represent any quantity with a magnitude and direction. Typical
examples are: position, velocity, acceleration, and force. In this image, the
spaceship at step 1 has a position vector of (1, 3) and a velocity vector of
(2, 1). The velocity vector represents how far the ship moves each step. We
can find the position for step 2 by adding the velocity to the current position.

![../../_images/vector_movement1.png](../../_images/vector_movement1.png)

Tip

Velocity measures the change in position per unit of time. The new
position is found by adding the velocity multiplied by the elapsed time
(here assumed to be one unit, e.g. 1 s) to the previous position.

In a typical 2D game scenario, you would have a velocity in pixels per
second, and multiply it by the delta parameter (time elapsed since
the previous frame) from the _process()
or _physics_process()
callbacks.

### Pointing toward a target

In this scenario, you have a tank that wishes to point its turret at a robot.
Subtracting the tank's position from the robot's position gives the vector
pointing from the tank to the robot.

![../../_images/vector_subtract2.png](../../_images/vector_subtract2.png)

Tip

To find a vector pointing from A to B, use B - A.

## Unit vectors

A vector with magnitude of 1 is called a unit vector. They are also
sometimes referred to as direction vectors or normals. Unit vectors are
helpful when you need to keep track of a direction.

### Normalization

Normalizing a vector means reducing its length to 1 while preserving its
direction. This is done by dividing each of its components by its magnitude.
Because this is such a common operation, Godot provides a dedicated
normalized() method for this:

```
a = a.normalized()
```

```
a = a.Normalized();
```

Warning

Because normalization involves dividing by the vector's length, you
cannot normalize a vector of length 0. Attempting to do so
would normally result in an error. In GDScript though, trying to
call the normalized() method on a vector of length 0 leaves the
value untouched and avoids the error for you.

### Reflection

A common use of unit vectors is to indicate normals. Normal vectors are unit
vectors aligned perpendicularly to a surface, defining its direction. They are
commonly used for lighting, collisions, and other operations involving surfaces.

For example, imagine we have a moving ball that we want to bounce off a wall or
other object:

![../../_images/vector_reflect1.png](../../_images/vector_reflect1.png)

The surface normal has a value of (0, -1) because this is a horizontal
surface. When the ball collides, we take its remaining motion (the amount left
over when it hits the surface) and reflect it using the normal. In Godot, there
is a bounce() method to handle this.
Here is a code example of the above diagram using a CharacterBody2D:

```
var collision: KinematicCollision2D = move_and_collide(velocity * delta)
if collision:
    var reflect = collision.get_remainder().bounce(collision.get_normal())
    velocity = velocity.bounce(collision.get_normal())
    move_and_collide(reflect)
```

```
KinematicCollision2D collision = MoveAndCollide(_velocity * (float)delta);
if (collision != null)
{
    var reflect = collision.GetRemainder().Bounce(collision.GetNormal());
    _velocity = _velocity.Bounce(collision.GetNormal());
    MoveAndCollide(reflect);
}
```

## Dot product

The dot product is one of the most important concepts in vector math, but is
often misunderstood. Dot product is an operation on two vectors that returns a
scalar. Unlike a vector, which contains both magnitude and direction, a
scalar value has only magnitude.

The formula for dot product takes two common forms:

![../../_images/vector_dot1.png](../../_images/vector_dot1.png)

and

![../../_images/vector_dot2.png](../../_images/vector_dot2.png)

The mathematical notation ||A|| represents the magnitude of vector A, and
Ax means the x component of vector A.

However, in most cases it is easiest to use the built-in dot() method. Note that the order of the two vectors does not matter:

```
var c = a.dot(b)
var d = b.dot(a)  # These are equivalent.
```

```
float c = a.Dot(b);
float d = b.Dot(a);  // These are equivalent.
```

The dot product is most useful when used with unit vectors, making the first
formula reduce to just cos(θ). This means we can use the dot product to tell
us something about the angle between two vectors:

![../../_images/vector_dot3.png](../../_images/vector_dot3.png)

When using unit vectors, the result will always be between -1 (180°) and
1 (0°).

### Facing

We can use this fact to detect whether an object is facing toward another
object. In the diagram below, the player P is trying to avoid the zombies
A and B. Assuming a zombie's field of view is 180°, can they see the
player?

![../../_images/vector_facing2.png](../../_images/vector_facing2.png)

The green arrows fA and fB are unit vectors representing the
zombie's facing direction and the blue semicircle represents its field of view.
For zombie A, we find the direction vector AP pointing to the player
using P - A and normalize it, however, Godot has a helper method to do this
called direction_to(). If the angle
between this vector and the facing vector is less than 90°, then the zombie can
see the player.

In code it would look like this:

```
var AP = A.direction_to(P)
if AP.dot(fA) > 0:
    print("A sees P!")
```

```
var AP = A.DirectionTo(P);
if (AP.Dot(fA) > 0)
{
    GD.Print("A sees P!");
}
```

## Cross product

Like the dot product, the cross product is an operation on two vectors.
However, the result of the cross product is a vector with a direction that is
perpendicular to both. Its magnitude depends on their relative angle. If two
vectors are parallel, the result of their cross product will be a null vector.

![../../_images/vector_cross1.png](../../_images/vector_cross1.png)

![../../_images/vector_cross2.png](../../_images/vector_cross2.png)

The cross product is calculated like this:

```
var c = Vector3()
c.x = (a.y * b.z) - (a.z * b.y)
c.y = (a.z * b.x) - (a.x * b.z)
c.z = (a.x * b.y) - (a.y * b.x)
```

```
var c = new Vector3();
c.X = (a.Y * b.Z) - (a.Z * b.Y);
c.Y = (a.Z * b.X) - (a.X * b.Z);
c.Z = (a.X * b.Y) - (a.Y * b.X);
```

With Godot, you can use the built-in Vector3.cross()
method:

```
var c = a.cross(b)
```

```
var c = a.Cross(b);
```

The cross product is not mathematically defined in 2D. The Vector2.cross() method is a commonly used analog of the 3D cross
product for 2D vectors.

Note

In the cross product, order matters. a.cross(b) does not give the
same result as b.cross(a). The resulting vectors point in
opposite directions.

### Calculating normals

One common use of cross products is to find the surface normal of a plane or
surface in 3D space. If we have the triangle ABC we can use vector
subtraction to find two edges AB and AC. Using the cross product,
AB × AC produces a vector perpendicular to both: the surface normal.

Here is a function to calculate a triangle's normal:

```
func get_triangle_normal(a, b, c):
    # Find the surface normal given 3 vertices.
    var side1 = b - a
    var side2 = c - a
    var normal = side1.cross(side2)
    return normal
```

```
Vector3 GetTriangleNormal(Vector3 a, Vector3 b, Vector3 c)
{
    // Find the surface normal given 3 vertices.
    var side1 = b - a;
    var side2 = c - a;
    var normal = side1.Cross(side2);
    return normal;
}
```

### Pointing to a target

In the dot product section above, we saw how it could be used to find the angle
between two vectors. However, in 3D, this is not enough information. We also
need to know what axis to rotate around. We can find that by calculating the
cross product of the current facing direction and the target direction. The
resulting perpendicular vector is the axis of rotation.

## More information

For more information on using vector math in Godot, see the following articles:

- Advanced vector math
- Matrices and transforms
# Advanced vector math

## Planes

The dot product has another interesting property with unit vectors.
Imagine that perpendicular to that vector (and through the origin)
passes a plane. Planes divide the entire space into positive
(over the plane) and negative (under the plane), and (contrary to
popular belief) you can also use their math in 2D:

![../../_images/tutovec10.png](../../_images/tutovec10.png)

Unit vectors that are perpendicular to a surface (so, they describe the
orientation of the surface) are called unit normal vectors. Though,
usually they are just abbreviated as normals. Normals appear in
planes, 3D geometry (to determine where each face or vertex is siding),
etc. A normal is a unit vector, but it's called normal
because of its usage. (Just like we call (0,0) the Origin!).

The plane passes by the origin and the
surface of it is perpendicular to the unit vector (or normal). The
side the vector points to is the positive half-space, while the
other side is the negative half-space. In 3D this is exactly the same,
except that the plane is an infinite surface (imagine an infinite, flat
sheet of paper that you can orient and is pinned to the origin) instead
of a line.

### Distance to plane

Now that it's clear what a plane is, let's go back to the dot product.
The dot product between a unit vector and any point in space
(yes, this time we do dot product between vector and position), returns
the distance from the point to the plane:

```
var distance = normal.dot(point)
```

```
var distance = normal.Dot(point);
```

But not just the absolute distance, if the point is in the negative half
space the distance will be negative, too:

![../../_images/tutovec11.png](../../_images/tutovec11.png)

This allows us to tell which side of the plane a point is.

### Away from the origin

I know what you are thinking! So far this is nice, but real planes are
everywhere in space, not only passing through the origin. You want real
plane action and you want it now.

Remember that planes not only split space in two, but they also have
polarity. This means that it is possible to have perfectly overlapping
planes, but their negative and positive half-spaces are swapped.

With this in mind, let's describe a full plane as a normal N and a
distance from the origin scalar D. Thus, our plane is represented
by N and D. For example:

![../../_images/tutovec12.png](../../_images/tutovec12.png)

For 3D math, Godot provides a Plane
built-in type that handles this.

Basically, N and D can represent any plane in space, be it for 2D or 3D
(depending on the amount of dimensions of N) and the math is the same
for both. It's the same as before, but D is the distance from the origin
to the plane, travelling in N direction. As an example, imagine you want
to reach a point in the plane, you will just do:

```
var point_in_plane = N*D
```

```
var pointInPlane = N * D;
```

This will stretch (resize) the normal vector and make it touch the
plane. This math might seem confusing, but it's actually much simpler
than it seems. If we want to tell, again, the distance from the point to
the plane, we do the same but adjusting for distance:

```
var distance = N.dot(point) - D
```

```
var distance = N.Dot(point) - D;
```

The same thing, using a built-in function:

```
var distance = plane.distance_to(point)
```

```
var distance = plane.DistanceTo(point);
```

This will, again, return either a positive or negative distance.

Flipping the polarity of the plane can be done by negating both
N and D. This will result in a plane in the same position, but with
inverted negative and positive half spaces:

```
N = -N
D = -D
```

```
N = -N;
D = -D;
```

Godot also implements this operator in Plane.
So, using the format below will work as expected:

```
var inverted_plane = -plane
```

```
var invertedPlane = -plane;
```

So, remember, the plane's main practical use is that we can
calculate the distance to it. So, when is it useful to calculate the
distance from a point to a plane? Let's see some examples.

### Constructing a plane in 2D

Planes clearly don't come out of nowhere, so they must be built.
Constructing them in 2D is easy, this can be done from either a normal
(unit vector) and a point, or from two points in space.

In the case of a normal and a point, most of the work is done, as the
normal is already computed, so calculate D from the dot product of
the normal and the point.

```
var N = normal
var D = normal.dot(point)
```

```
var N = normal;
var D = normal.Dot(point);
```

For two points in space, there are actually two planes that pass through
them, sharing the same space but with normal pointing to the opposite
directions. To compute the normal from the two points, the direction
vector must be obtained first, and then it needs to be rotated 90
degrees to either side:

```
# Calculate vector from `a` to `b`.
var dvec = point_a.direction_to(point_b)
# Rotate 90 degrees.
var normal = Vector2(dvec.y, -dvec.x)
# Alternatively (depending the desired side of the normal):
# var normal = Vector2(-dvec.y, dvec.x)
```

```
// Calculate vector from `a` to `b`.
var dvec = pointA.DirectionTo(pointB);
// Rotate 90 degrees.
var normal = new Vector2(dvec.Y, -dvec.X);
// Alternatively (depending the desired side of the normal):
// var normal = new Vector2(-dvec.Y, dvec.X);
```

The rest is the same as the previous example. Either point_a or
point_b will work, as they are in the same plane:

```
var N = normal
var D = normal.dot(point_a)
# this works the same
# var D = normal.dot(point_b)
```

```
var N = normal;
var D = normal.Dot(pointA);
// this works the same
// var D = normal.Dot(pointB);
```

Doing the same in 3D is a little more complex and is explained
further down.

### Some examples of planes

Here is an example of what planes are useful for. Imagine you have
a convex [https://www.mathsisfun.com/definitions/convex.html]
polygon. For example, a rectangle, a trapezoid, a triangle, or just any
polygon where no faces bend inwards.

For every segment of the polygon, we compute the plane that passes by
that segment. Once we have the list of planes, we can do neat things,
for example checking if a point is inside the polygon.

We go through all planes, if we can find a plane where the distance to
the point is positive, then the point is outside the polygon. If we
can't, then the point is inside.

![../../_images/tutovec13.png](../../_images/tutovec13.png)

Code should be something like this:

```
var inside = true
for p in planes:
    # check if distance to plane is positive
    if (p.distance_to(point) > 0):
        inside = false
        break # with one that fails, it's enough
```

```
var inside = true;
foreach (var p in planes)
{
    // check if distance to plane is positive
    if (p.DistanceTo(point) > 0)
    {
        inside = false;
        break; // with one that fails, it's enough
    }
}
```

Pretty cool, huh? But this gets much better! With a little more effort,
similar logic will let us know when two convex polygons are overlapping
too. This is called the Separating Axis Theorem (or SAT) and most
physics engines use this to detect collision.

With a point, just checking if a plane
returns a positive distance is enough to tell if the point is outside.
With another polygon, we must find a plane where all the other
polygon points return a positive distance to it. This check is
performed with the planes of A against the points of B, and then with
the planes of B against the points of A:

![../../_images/tutovec14.png](../../_images/tutovec14.png)

Code should be something like this:

```
var overlapping = true
for p in planes_of_A:
    var all_out = true
    for v in points_of_B:
        if (p.distance_to(v) < 0):
            all_out = false
            break
    if (all_out):
        # a separating plane was found
        # do not continue testing
        overlapping = false
        break
if (overlapping):
    # only do this check if no separating plane
    # was found in planes of A
    for p in planes_of_B:
        var all_out = true
        for v in points_of_A:
            if (p.distance_to(v) < 0):
                all_out = false
                break
        if (all_out):
            overlapping = false
            break
if (overlapping):
    print("Polygons Collided!")
```

```
var overlapping = true;
foreach (Plane plane in planesOfA)
{
    var allOut = true;
    foreach (Vector3 point in pointsOfB)
    {
        if (plane.DistanceTo(point) < 0)
        {
            allOut = false;
            break;
        }
    }
    if (allOut)
    {
        // a separating plane was found
        // do not continue testing
        overlapping = false;
        break;
    }
}
if (overlapping)
{
    // only do this check if no separating plane
    // was found in planes of A
    foreach (Plane plane in planesOfB)
    {
        var allOut = true;
        foreach (Vector3 point in pointsOfA)
        {
            if (plane.DistanceTo(point) < 0)
            {
                allOut = false;
                break;
            }
        }
        if (allOut)
        {
            overlapping = false;
            break;
        }
    }
}
if (overlapping)
{
    GD.Print("Polygons Collided!");
}
```

As you can see, planes are quite useful, and this is the tip of the
iceberg. You might be wondering what happens with non convex polygons.
This is usually just handled by splitting the concave polygon into
smaller convex polygons, or using a technique such as BSP (which is not
used much nowadays).

## Collision detection in 3D

This is another bonus bit, a reward for being patient and keeping up
with this long tutorial. Here is another piece of wisdom. This might
not be something with a direct use case (Godot already does collision
detection pretty well) but it's used by almost all physics engines and collision
detection libraries :)

Remember that converting a convex shape in 2D to an array of 2D planes
was useful for collision detection? You could detect if a point was
inside any convex shape, or if two 2D convex shapes were overlapping.

Well, this works in 3D too, if two 3D polyhedral shapes are colliding,
you won't be able to find a separating plane. If a separating plane is
found, then the shapes are definitely not colliding.

To refresh a bit a separating plane means that all vertices of polygon A
are in one side of the plane, and all vertices of polygon B are in the
other side. This plane is always one of the face-planes of either
polygon A or polygon B.

In 3D though, there is a problem to this approach, because it is
possible that, in some cases a separating plane can't be found. This is
an example of such situation:

![../../_images/tutovec22.png](../../_images/tutovec22.png)

To avoid it, some extra planes need to be tested as separators, these
planes are the cross product between the edges of polygon A and the
edges of polygon B

![../../_images/tutovec23.png](../../_images/tutovec23.png)

So the final algorithm is something like:

```
var overlapping = true
for p in planes_of_A:
    var all_out = true
    for v in points_of_B:
        if (p.distance_to(v) < 0):
            all_out = false
            break
    if (all_out):
        # a separating plane was found
        # do not continue testing
        overlapping = false
        break
if (overlapping):
    # only do this check if no separating plane
    # was found in planes of A
    for p in planes_of_B:
        var all_out = true
        for v in points_of_A:
            if (p.distance_to(v) < 0):
                all_out = false
                break
        if (all_out):
            overlapping = false
            break
if (overlapping):
    for ea in edges_of_A:
        for eb in edges_of_B:
            var n = ea.cross(eb)
            if (n.length() == 0):
                continue
            var max_A = -1e20 # tiny number
            var min_A = 1e20 # huge number
            # we are using the dot product directly
            # so we can map a maximum and minimum range
            # for each polygon, then check if they
            # overlap.
            for v in points_of_A:
                var d = n.dot(v)
                max_A = max(max_A, d)
                min_A = min(min_A, d)
            var max_B = -1e20 # tiny number
            var min_B = 1e20 # huge number
            for v in points_of_B:
                var d = n.dot(v)
                max_B = max(max_B, d)
                min_B = min(min_B, d)
            if (min_A > max_B or min_B > max_A):
                # not overlapping!
                overlapping = false
                break
        if (not overlapping):
            break
if (overlapping):
   print("Polygons collided!")
```

```
var overlapping = true;
foreach (Plane plane in planesOfA)
{
    var allOut = true;
    foreach (Vector3 point in pointsOfB)
    {
        if (plane.DistanceTo(point) < 0)
        {
            allOut = false;
            break;
        }
    }
    if (allOut)
    {
        // a separating plane was found
        // do not continue testing
        overlapping = false;
        break;
    }
}
if (overlapping)
{
    // only do this check if no separating plane
    // was found in planes of A
    foreach (Plane plane in planesOfB)
    {
        var allOut = true;
        foreach (Vector3 point in pointsOfA)
        {
            if (plane.DistanceTo(point) < 0)
            {
                allOut = false;
                break;
            }
        }
        if (allOut)
        {
            overlapping = false;
            break;
        }
    }
}
if (overlapping)
{
    foreach (Vector3 edgeA in edgesOfA)
    {
        foreach (Vector3 edgeB in edgesOfB)
        {
            var normal = edgeA.Cross(edgeB);
            if (normal.Length() == 0)
            {
                continue;
            }
            var maxA = float.MinValue; // tiny number
            var minA = float.MaxValue; // huge number
            // we are using the dot product directly
            // so we can map a maximum and minimum range
            // for each polygon, then check if they
            // overlap.
            foreach (Vector3 point in pointsOfA)
            {
                var distance = normal.Dot(point);
                maxA = Mathf.Max(maxA, distance);
                minA = Mathf.Min(minA, distance);
            }
            var maxB = float.MinValue; // tiny number
            var minB = float.MaxValue; // huge number
            foreach (Vector3 point in pointsOfB)
            {
                var distance = normal.Dot(point);
                maxB = Mathf.Max(maxB, distance);
                minB = Mathf.Min(minB, distance);
            }
            if (minA > maxB || minB > maxA)
            {
                // not overlapping!
                overlapping = false;
                break;
            }
        }
        if (!overlapping)
        {
            break;
        }
    }
}
if (overlapping)
{
    GD.Print("Polygons Collided!");
}
```

## More information

For more information on using vector math in Godot, see the following article:

- Matrices and transforms

If you would like additional explanation, you should check out
3Blue1Brown's excellent video series
Essence of Linear Algebra [https://www.youtube.com/watch?v=fNk_zzaMoSs&list=PLZHQObOWTQDPD3MizzM2xVFitgF8hE_ab].
# Matrices and transforms

## Introduction

Before reading this tutorial, we recommend that you thoroughly read
and understand the Vector math tutorial, as this tutorial
requires a knowledge of vectors.

This tutorial is about transformations and how we represent them
in Godot using matrices. It is not a full in-depth guide to matrices.
Transformations are most of the time applied as translation, rotation,
and scale, so we will focus on how to represent those with matrices.

Most of this guide focuses on 2D, using Transform2D and
Vector2, but the way things work in 3D is very similar.

Note

As mentioned in the previous tutorial, it is important to
remember that in Godot, the Y axis points down in 2D.
This is the opposite of how most schools teach linear
algebra, with the Y axis pointing up.

Note

The convention is that the X axis is red, the Y axis is
green, and the Z axis is blue. This tutorial is color-coded
to match these conventions, but we will also represent
the origin vector with a blue color.

### Matrix components and the Identity matrix

The identity matrix represents a transform with no translation,
no rotation, and no scale. Let's start by looking at the identity
matrix and how its components relate to how it visually appears.

![../../_images/identity.png](../../_images/identity.png)

Matrices have rows and columns, and a transformation matrix has
specific conventions on what each does.

In the image above, we can see that the red X vector is represented
by the first column of the matrix, and the green Y vector is
likewise represented by the second column. A change to the columns
will change these vectors. We will see how they can be manipulated
in the next few examples.

You should not worry about manipulating rows directly, as we usually
work with columns. However, you can think of the rows of the matrix
as showing which vectors contribute to moving in a given direction.

When we refer to a value such as t.x.y, that's the Y component of
the X column vector. In other words, the bottom-left of the matrix.
Similarly, t.x.x is top-left, t.y.x is top-right, and t.y.y
is bottom-right, where t is the Transform2D.

### Scaling the transformation matrix

Applying a scale is one of the easiest operations to understand.
Let's start by placing the Godot logo underneath our vectors
so that we can visually see the effects on an object:

![../../_images/identity-godot.png](../../_images/identity-godot.png)

Now, to scale the matrix, all we need to do is multiply each
component by the scale we want. Let's scale it up by 2. 1 times 2
becomes 2, and 0 times 2 becomes 0, so we end up with this:

![../../_images/scale.png](../../_images/scale.png)

To do this in code, we multiply each of the vectors:

```
var t = Transform2D()
# Scale
t.x *= 2
t.y *= 2
transform = t # Change the node's transform to what we calculated.
```

```
Transform2D t = Transform2D.Identity;
// Scale
t.X *= 2;
t.Y *= 2;
Transform = t; // Change the node's transform to what we calculated.
```

If we wanted to return it to its original scale, we can multiply
each component by 0.5. That's pretty much all there is to scaling
a transformation matrix.

To calculate the object's scale from an existing transformation
matrix, you can use length() on each of the column vectors.

Note

In actual projects, you can use the scaled()
method to perform scaling.

### Rotating the transformation matrix

We'll start the same way as earlier, with the Godot logo underneath
the identity matrix:

![../../_images/identity-godot.png](../../_images/identity-godot.png)

As an example, let's say we want to rotate our Godot logo clockwise
by 90 degrees. Right now the X axis points right and the Y axis
points down. If we rotate these in our head, we would logically
see that the new X axis should point down and the new Y axis
should point left.

You can imagine that you grab both the Godot logo and its vectors,
and then spin it around the center. Wherever you finish spinning,
the orientation of the vectors determines what the matrix is.

We need to represent "down" and "left" in normal coordinates,
so means we'll set X to (0, 1) and Y to (-1, 0). These are
also the values of Vector2.DOWN and Vector2.LEFT.
When we do this, we get the desired result of rotating the object:

![../../_images/rotate1.png](../../_images/rotate1.png)

If you have trouble understanding the above, try this exercise:
Cut a square of paper, draw X and Y vectors on top of it, place
it on graph paper, then rotate it and note the endpoints.

To perform rotation in code, we need to be able to calculate
the values programmatically. This image shows the formulas needed
to calculate the transformation matrix from a rotation angle.
Don't worry if this part seems complicated, I promise it's the
hardest thing you need to know.

![../../_images/rotate2.png](../../_images/rotate2.png)

Note

Godot represents all rotations with radians, not degrees.
A full turn is TAU or PI*2 radians, and a quarter
turn of 90 degrees is TAU/4 or PI/2 radians. Working
with TAU usually results in more readable code.

Note

Fun fact: In addition to Y being down in Godot, rotation
is represented clockwise. This means that all the math and
trig functions behave the same as a Y-is-up CCW system,
since these differences "cancel out". You can think of
rotations in both systems being "from X to Y".

In order to perform a rotation of 0.5 radians (about 28.65 degrees),
we plug in a value of 0.5 to the formula above and evaluate
to find what the actual values should be:

![../../_images/rotate3.png](../../_images/rotate3.png)

Here's how that would be done in code (place the script on a Node2D):

```
var rot = 0.5 # The rotation to apply.
var t = Transform2D()
t.x.x = cos(rot)
t.y.y = cos(rot)
t.x.y = sin(rot)
t.y.x = -sin(rot)
transform = t # Change the node's transform to what we calculated.
```

```
float rot = 0.5f; // The rotation to apply.
Transform2D t = Transform2D.Identity;
t.X.X = t.Y.Y = Mathf.Cos(rot);
t.X.Y = t.Y.X = Mathf.Sin(rot);
t.Y.X *= -1;
Transform = t; // Change the node's transform to what we calculated.
```

To calculate the object's rotation from an existing transformation
matrix, you can use atan2(t.x.y, t.x.x), where t is the Transform2D.

Note

In actual projects, you can use the rotated()
method to perform rotations.

### Basis of the transformation matrix

So far we have only been working with the x and y, vectors, which
are in charge of representing rotation, scale, and/or shearing
(advanced, covered at the end). The X and Y vectors are together
called the basis of the transformation matrix. The terms "basis"
and "basis vectors" are important to know.

You might have noticed that Transform2D actually
has three Vector2 values: x, y, and origin.
The origin value is not part of the basis, but it is part of the
transform, and we need it to represent position. From now on we'll
keep track of the origin vector in all examples. You can think of
origin as another column, but it's often better to think of it as
completely separate.

Note that in 3D, Godot has a separate Basis structure
for holding the three Vector3 values of the basis,
since the code can get complex and it makes sense to separate
it from Transform3D (which is composed of one
Basis and one extra Vector3 for the origin).

### Translating the transformation matrix

Changing the origin vector is called translating the transformation
matrix. Translating is basically a technical term for "moving" the
object, but it explicitly does not involve any rotation.

Let's work through an example to help understand this. We will start
with the identity transform like last time, except we will keep track
of the origin vector this time.

![../../_images/identity-origin.png](../../_images/identity-origin.png)

If we want to move the object to a position of (1, 2), we need
to set its origin vector to (1, 2):

![../../_images/translate.png](../../_images/translate.png)

There is also a translated_local() method, which performs a different
operation to adding or changing origin directly. The translated_local()
method will translate the object relative to its own rotation.
For example, an object rotated 90 degrees clockwise will move to
the right when translated_local() with Vector2.UP. To translate
relative to the global/parent frame use translated() instead.

Note

Godot's 2D uses coordinates based on pixels, so in actual
projects you will want to translate by hundreds of units.

### Putting it all together

We're going to apply everything we mentioned so far onto one transform.
To follow along, create a project with a Sprite2D node and use the
Godot logo for the texture resource.

Let's set the translation to (350, 150), rotate by -0.5 rad, and scale by 3.
I've posted a screenshot, and the code to reproduce it, but I encourage
you to try and reproduce the screenshot without looking at the code!

![../../_images/putting-all-together.png](../../_images/putting-all-together.png)

```
var t = Transform2D()
# Translation
t.origin = Vector2(350, 150)
# Rotation
var rot = -0.5 # The rotation to apply.
t.x.x = cos(rot)
t.y.y = cos(rot)
t.x.y = sin(rot)
t.y.x = -sin(rot)
# Scale
t.x *= 3
t.y *= 3
transform = t # Change the node's transform to what we calculated.
```

```
Transform2D t = Transform2D.Identity;
// Translation
t.Origin = new Vector2(350, 150);
// Rotation
float rot = -0.5f; // The rotation to apply.
t.X.X = t.Y.Y = Mathf.Cos(rot);
t.X.Y = t.Y.X = Mathf.Sin(rot);
t.Y.X *= -1;
// Scale
t.X *= 3;
t.Y *= 3;
Transform = t; // Change the node's transform to what we calculated.
```

### Shearing the transformation matrix (advanced)

Note

If you are only looking for how to use transformation matrices,
feel free to skip this section of the tutorial. This section
explores an uncommonly used aspect of transformation matrices
for the purpose of building an understanding of them.

Node2D provides a shearing property out of the box.

You may have noticed that a transform has more degrees of freedom than
the combination of the above actions. The basis of a 2D transformation
matrix has four total numbers in two Vector2 values, while
a rotation value and a Vector2 for scale only has 3 numbers. The high-level
concept for the missing degree of freedom is called shearing.

Normally, you will always have the basis vectors perpendicular to each
other. However, shearing can be useful in some situations, and
understanding shearing helps you understand how transforms work.

To show you visually how it will look, let's overlay a grid onto the Godot
logo:

![../../_images/identity-grid.png](../../_images/identity-grid.png)

Each point on this grid is obtained by adding the basis vectors together.
The bottom-right corner is X + Y, while the top-right corner is X - Y.
If we change the basis vectors, the entire grid moves with it, as the
grid is composed of the basis vectors. All lines on the grid that are
currently parallel will remain parallel no matter what changes we make to
the basis vectors.

As an example, let's set Y to (1, 1):

![../../_images/shear.png](../../_images/shear.png)

```
var t = Transform2D()
# Shear by setting Y to (1, 1)
t.y = Vector2.ONE
transform = t # Change the node's transform to what we calculated.
```

```
Transform2D t = Transform2D.Identity;
// Shear by setting Y to (1, 1)
t.Y = Vector2.One;
Transform = t; // Change the node's transform to what we calculated.
```

Note

You can't set the raw values of a Transform2D in the editor,
so you must use code if you want to shear the object.

Due to the vectors no longer being perpendicular, the object has been
sheared. The bottom-center of the grid, which is (0, 1) relative
to itself, is now located at a world position of (1, 1).

The intra-object coordinates are called UV coordinates in textures,
so let's borrow that terminology for here. To find the world position
from a relative position, the formula is U * X + V * Y, where U and V
are numbers and X and Y are the basis vectors.

The bottom-right corner of the grid, which is always at the UV position
of (1, 1), is at the world position of (2, 1), which is calculated from
X*1 + Y*1, which is (1, 0) + (1, 1), or (1 + 1, 0 + 1), or (2, 1).
This matches up with our observation of where the bottom-right corner
of the image is.

Similarly, the top-right corner of the grid, which is always at the UV
position of (1, -1), is at the world position of (0, -1), which is calculated
from X*1 + Y*-1, which is (1, 0) - (1, 1), or (1 - 1, 0 - 1), or (0, -1).
This matches up with our observation of where the top-right corner
of the image is.

Hopefully you now fully understand how a transformation matrix affects
the object, and the relationship between the basis vectors and how the
object's "UV" or "intra-coordinates" have their world position changed.

Note

In Godot, all transform math is done relative to the parent node.
When we refer to "world position", that would be relative to the
node's parent instead, if the node had a parent.

If you would like additional explanation, you should check out
3Blue1Brown's excellent video about linear transformations:
https://www.youtube.com/watch?v=kYB8IZa5AuE

## Practical applications of transforms

In actual projects, you will usually be working with transforms inside
transforms by having multiple Node2D or Node3D
nodes parented to each other.

However, it's useful to understand how to manually calculate the values we
need. We will go over how you could use Transform2D or
Transform3D to manually calculate transforms of nodes.

### Converting positions between transforms

There are many cases where you'd want to convert a position in and out of
a transform. For example, if you have a position relative to the player
and would like to find the world (parent-relative) position, or if you
have a world position and want to know where it is relative to the player.

We can find what a vector relative to the player would be defined in
world space as using the * operator:

```
# World space vector 100 units below the player.
print(transform * Vector2(0, 100))
```

```
// World space vector 100 units below the player.
GD.Print(Transform * new Vector2(0, 100));
```

And we can use the * operator in the opposite order to find a what world
space position would be if it was defined relative to the player:

```
# Where is (0, 100) relative to the player?
print(Vector2(0, 100) * transform)
```

```
// Where is (0, 100) relative to the player?
GD.Print(new Vector2(0, 100) * Transform);
```

Note

If you know in advance that the transform is positioned at
(0, 0), you can use the "basis_xform" or "basis_xform_inv"
methods instead, which skip dealing with translation.

### Moving an object relative to itself

A common operation, especially in 3D games, is to move an object relative
to itself. For example, in first-person shooter games, you would want the
character to move forward (-Z axis) when you press W.

Since the basis vectors are the orientation relative to the parent,
and the origin vector is the position relative to the parent, we can
add multiples of the basis vectors to move an object relative to itself.

This code moves an object 100 units to its own right:

```
transform.origin += transform.x * 100
```

```
Transform2D t = Transform;
t.Origin += t.X * 100;
Transform = t;
```

For moving in 3D, you would need to replace "x" with "basis.x".

Note

In actual projects, you can use translate_object_local in 3D
or move_local_x and move_local_y in 2D to do this.

### Applying transforms onto transforms

One of the most important things to know about transforms is how you
can use several of them together. A parent node's transform affects
all of its children. Let's dissect an example.

In this image, the child node has a "2" after the component names
to distinguish them from the parent node. It might look a bit
overwhelming with so many numbers, but remember that each number
is displayed twice (next to the arrows and also in the matrices),
and that almost half of the numbers are zero.

![../../_images/apply.png](../../_images/apply.png)

The only transformations going on here are that the parent node has
been given a scale of (2, 1), the child has been given a scale of
(0.5, 0.5), and both nodes have been given positions.

All child transformations are affected by the parent transformations.
The child has a scale of (0.5, 0.5), so you would expect it to be
a 1:1 ratio square, and it is, but only relative to the parent.
The child's X vector ends up being (1, 0) in world space, because
it is scaled by the parent's basis vectors.
Similarly, the child node's origin vector is set to (1, 1), but this
actually moves it (2, 1) in world space, due to the parent node's
basis vectors.

To calculate a child transform's world space transform manually, this is
the code we would use:

```
# Set up transforms like in the image, except make positions be 100 times bigger.
var parent = Transform2D(Vector2(2, 0), Vector2(0, 1), Vector2(100, 200))
var child = Transform2D(Vector2(0.5, 0), Vector2(0, 0.5), Vector2(100, 100))
# Calculate the child's world space transform
# origin = (2, 0) * 100 + (0, 1) * 100 + (100, 200)
var origin = parent.x * child.origin.x + parent.y * child.origin.y + parent.origin
# basis_x = (2, 0) * 0.5 + (0, 1) * 0
var basis_x = parent.x * child.x.x + parent.y * child.x.y
# basis_y = (2, 0) * 0 + (0, 1) * 0.5
var basis_y = parent.x * child.y.x + parent.y * child.y.y
# Change the node's transform to what we calculated.
transform = Transform2D(basis_x, basis_y, origin)
```

```
// Set up transforms like in the image, except make positions be 100 times bigger.
Transform2D parent = new Transform2D(2, 0, 0, 1, 100, 200);
Transform2D child = new Transform2D(0.5f, 0, 0, 0.5f, 100, 100);
// Calculate the child's world space transform
// origin = (2, 0) * 100 + (0, 1) * 100 + (100, 200)
Vector2 origin = parent.X * child.Origin.X + parent.Y * child.Origin.Y + parent.Origin;
// basisX = (2, 0) * 0.5 + (0, 1) * 0 = (0.5, 0)
Vector2 basisX = parent.X * child.X.X + parent.Y * child.X.Y;
// basisY = (2, 0) * 0 + (0, 1) * 0.5 = (0.5, 0)
Vector2 basisY = parent.X * child.Y.X + parent.Y * child.Y.Y;
// Change the node's transform to what we calculated.
Transform = new Transform2D(basisX, basisY, origin);
```

In actual projects, we can find the world transform of the child by
applying one transform onto another using the * operator:

```
# Set up transforms like in the image, except make positions be 100 times bigger.
var parent = Transform2D(Vector2(2, 0), Vector2(0, 1), Vector2(100, 200))
var child = Transform2D(Vector2(0.5, 0), Vector2(0, 0.5), Vector2(100, 100))
# Change the node's transform to what would be the child's world transform.
transform = parent * child
```

```
// Set up transforms like in the image, except make positions be 100 times bigger.
Transform2D parent = new Transform2D(2, 0, 0, 1, 100, 200);
Transform2D child = new Transform2D(0.5f, 0, 0, 0.5f, 100, 100);
// Change the node's transform to what would be the child's world transform.
Transform = parent * child;
```

Note

When multiplying matrices, order matters! Don't mix them up.

Lastly, applying the identity transform will always do nothing.

If you would like additional explanation, you should check out
3Blue1Brown's excellent video about matrix composition:
https://www.youtube.com/watch?v=XkY2DOUCWMU

### Inverting a transformation matrix

The "affine_inverse" function returns a transform that "undoes" the
previous transform. This can be useful in some situations.
Let's take a look at a few examples.

Multiplying an inverse transform by the normal transform undoes all
transformations:

```
var ti = transform.affine_inverse()
var t = ti * transform
# The transform is the identity transform.
```

```
Transform2D ti = Transform.AffineInverse();
Transform2D t = ti * Transform;
// The transform is the identity transform.
```

Transforming a position by a transform and its inverse results in the
same position:

```
var ti = transform.affine_inverse()
position = transform * position
position = ti * position
# The position is the same as before.
```

```
Transform2D ti = Transform.AffineInverse();
Position = Transform * Position;
Position = ti * Position;
// The position is the same as before.
```

## How does it all work in 3D?

One of the great things about transformation matrices is that they
work very similarly between 2D and 3D transformations.
All the code and formulas used above for 2D work the same in 3D,
with 3 exceptions: the addition of a third axis, that each
axis is of type Vector3, and also that Godot stores
the Basis separately from the Transform3D,
since the math can get complex and it makes sense to separate it.

All of the concepts for how translation, rotation, scale, and shearing
work in 3D are all the same compared to 2D. To scale, we take each
component and multiply it; to rotate, we change where each basis vector
is pointing; to translate, we manipulate the origin; and to shear, we
change the basis vectors to be non-perpendicular.

![../../_images/3d-identity.png](../../_images/3d-identity.png)

If you would like, it's a good idea to play around with transforms
to get an understanding of how they work. Godot allows you to edit
3D transform matrices directly from the inspector. You can download
this project which has colored lines and cubes to help visualize the
Basis vectors and the origin in both 2D and 3D:
https://github.com/godotengine/godot-demo-projects/tree/master/misc/matrix_transform

Note

You cannot edit Node2D's transform matrix directly in Godot 4.0's
inspector. This may be changed in a future release of Godot.

If you would like additional explanation, you should check out
3Blue1Brown's excellent video about 3D linear transformations:
https://www.youtube.com/watch?v=rHLEWRxRGiM

### Representing rotation in 3D (advanced)

The biggest difference between 2D and 3D transformation matrices is
how you represent rotation by itself without the basis vectors.

With 2D, we have an easy way (atan2) to switch between a transformation
matrix and an angle. In 3D, rotation is too complex to represent as one
number. There is something called Euler angles, which can represent
rotations as a set of 3 numbers, however, they are limited and not very
useful, except for trivial cases.

In 3D we do not typically use angles, we either use a transformation basis
(used pretty much everywhere in Godot), or we use quaternions. Godot can
represent quaternions using the Quaternion struct. My suggestion
to you is to completely ignore how they work under-the-hood, because
they are very complicated and unintuitive.

However, if you really must know how it works, here are some great
resources, which you can follow in order:

https://www.youtube.com/watch?v=mvmuCPvRoWQ

https://www.youtube.com/watch?v=d4EgbgTm0Bg

https://eater.net/quaternions
# Interpolation

Interpolation is a common operation in graphics programming, which is used to
blend or transition between two values. Interpolation can also be used to smooth
movement, rotation, etc. It's good to become familiar with it in order to expand
your horizons as a game developer.

The basic idea is that you want to transition from A to B. A value t, represents the states in-between.

For example, if t is 0, then the state is A. If t is 1, then the state is B. Anything in-between is an interpolation.

Between two real (floating-point) numbers, an interpolation can be described as:

```gdscript
interpolation = A * (1 - t) + B * t
```

And often simplified to:

```gdscript
interpolation = A + (B - A) * t
```

The name of this type of interpolation, which transforms a value into another at constant speed is "linear". So, when you hear about Linear Interpolation, you know they are referring to this formula.

There are other types of interpolations, which will not be covered here. A recommended read afterwards is the Bezier page.

## Vector interpolation

Vector types (Vector2 and Vector3) can also be interpolated, they come with handy functions to do it
Vector2.lerp() and Vector3.lerp().

For cubic interpolation, there are also Vector2.cubic_interpolate() and Vector3.cubic_interpolate(), which do a Bezier style interpolation.

Here is example pseudo-code for going from point A to B using interpolation:

```
var t = 0.0
func _physics_process(delta):
    t += delta * 0.4
    $Sprite2D.position = $A.position.lerp($B.position, t)
```

```
private float _t = 0.0f;
public override void _PhysicsProcess(double delta)
{
    _t += (float)delta * 0.4f;
    Marker2D a = GetNode("A");
    Marker2D b = GetNode("B");
    Sprite2D sprite = GetNode("Sprite2D");
    sprite.Position = a.Position.Lerp(b.Position, _t);
}
```

It will produce the following motion:

![../../_images/interpolation_vector.gif](../../_images/interpolation_vector.gif)

## Transform interpolation

It is also possible to interpolate whole transforms (make sure they have either uniform scale or, at least, the same non-uniform scale).
For this, the function Transform3D.interpolate_with() can be used.

Here is an example of transforming a monkey from Position1 to Position2:

![../../_images/interpolation_positions.png](../../_images/interpolation_positions.png)

Using the following pseudocode:

```
var t = 0.0
func _physics_process(delta):
    t += delta
    $Monkey.transform = $Position1.transform.interpolate_with($Position2.transform, t)
```

```
private float _t = 0.0f;
public override void _PhysicsProcess(double delta)
{
    _t += (float)delta;
    Marker3D p1 = GetNode("Position1");
    Marker3D p2 = GetNode("Position2");
    CSGMesh3D monkey = GetNode("Monkey");
    monkey.Transform = p1.Transform.InterpolateWith(p2.Transform, _t);
}
```

And again, it will produce the following motion:

![../../_images/interpolation_monkey.gif](../../_images/interpolation_monkey.gif)

## Smoothing motion

Interpolation can be used to smoothly follow a moving target value, such as a
position or a rotation. Each frame, lerp() moves the current value towards
the target value by a fixed percentage of the remaining difference between the values.
The current value will smoothly move towards the target, slowing down as it gets
closer. Here is an example of a circle following the mouse using interpolation smoothing:

```
const FOLLOW_SPEED = 4.0
func _physics_process(delta):
    var mouse_pos = get_local_mouse_position()
    $Sprite2D.position = $Sprite2D.position.lerp(mouse_pos, delta * FOLLOW_SPEED)
```

```
private const float FollowSpeed = 4.0f;
public override void _PhysicsProcess(double delta)
{
    Vector2 mousePos = GetLocalMousePosition();
    Sprite2D sprite = GetNode("Sprite2D");
    sprite.Position = sprite.Position.Lerp(mousePos, (float)delta * FollowSpeed);
}
```

Here is how it looks:

![../../_images/interpolation_follow.gif](../../_images/interpolation_follow.gif)

This is useful for smoothing camera movement, for allies following the player
(ensuring they stay within a certain range), and for many other common game patterns.

Note

Despite using delta, the formula used above is framerate-dependent, because
the weight parameter of lerp() represents a percentage of the remaining
difference in values, not an absolute amount to change. In _physics_process(),
this is usually fine because physics is expected to maintain a constant framerate,
and therefore delta is expected to remain constant.

For a framerate-independent version of interpolation smoothing that can also
be used in process(), use the following formula instead:

```
const FOLLOW_SPEED = 4.0
func _process(delta):
    var mouse_pos = get_local_mouse_position()
    var weight = 1 - exp(-FOLLOW_SPEED * delta)
    $Sprite2D.position = $Sprite2D.position.lerp(mouse_pos, weight)
```

```
private const float FollowSpeed = 4.0f;
public override void _Process(double delta)
{
    Vector2 mousePos = GetLocalMousePosition();
    Sprite2D sprite = GetNode("Sprite2D");
    float weight = 1f - Mathf.Exp(-FollowSpeed * (float)delta);
    sprite.Position = sprite.Position.Lerp(mousePos, weight);
}
```

Deriving this formula is beyond the scope of this page. For an explanation,
see Improved Lerp Smoothing [https://www.gamedeveloper.com/programming/improved-lerp-smoothing-]
or watch Lerp smoothing is broken [https://www.youtube.com/watch?v=LSNQuFEDOyQ].
# Beziers, curves and paths

Bezier curves are a mathematical approximation of natural geometric shapes. We
use them to represent a curve with as little information as possible and with a
high level of flexibility.

Unlike more abstract mathematical concepts, Bezier curves were created for
industrial design. They are a popular tool in the graphics software industry.

They rely on interpolation, which we saw in the
previous article, combining multiple steps to create smooth curves. To better
understand how Bezier curves work, let's start from its simplest form: Quadratic
Bezier.

## Quadratic Bezier

Take three points, the minimum required for Quadratic Bezier to work:

![../../_images/bezier_quadratic_points.png](../../_images/bezier_quadratic_points.png)

To draw a curve between them, we first interpolate gradually over the two
vertices of each of the two segments formed by the three points, using values
ranging from 0 to 1. This gives us two points that move along the segments as we
change the value of t from 0 to 1.

```
func _quadratic_bezier(p0: Vector2, p1: Vector2, p2: Vector2, t: float):
    var q0 = p0.lerp(p1, t)
    var q1 = p1.lerp(p2, t)
```

```
private Vector2 QuadraticBezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
{
    Vector2 q0 = p0.Lerp(p1, t);
    Vector2 q1 = p1.Lerp(p2, t);
}
```

We then interpolate q0 and q1 to obtain a single point r that moves
along a curve.

```
var r = q0.lerp(q1, t)
return r
```

```
Vector2 r = q0.Lerp(q1, t);
return r;
```

This type of curve is called a Quadratic Bezier curve.

![../../_images/bezier_quadratic_points2.gif](../../_images/bezier_quadratic_points2.gif)

(Image credit: Wikipedia)

## Cubic Bezier

Building upon the previous example, we can get more control by interpolating
between four points.

![../../_images/bezier_cubic_points.png](../../_images/bezier_cubic_points.png)

We first use a function with four parameters to take four points as an input,
p0, p1, p2 and p3:

```
func _cubic_bezier(p0: Vector2, p1: Vector2, p2: Vector2, p3: Vector2, t: float):
```

```
public Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
{
}
```

We apply a linear interpolation to each couple of points to reduce them to
three:

```
var q0 = p0.lerp(p1, t)
var q1 = p1.lerp(p2, t)
var q2 = p2.lerp(p3, t)
```

```
Vector2 q0 = p0.Lerp(p1, t);
Vector2 q1 = p1.Lerp(p2, t);
Vector2 q2 = p2.Lerp(p3, t);
```

We then take our three points and reduce them to two:

```
var r0 = q0.lerp(q1, t)
var r1 = q1.lerp(q2, t)
```

```
Vector2 r0 = q0.Lerp(q1, t);
Vector2 r1 = q1.Lerp(q2, t);
```

And to one:

```
var s = r0.lerp(r1, t)
return s
```

```
Vector2 s = r0.Lerp(r1, t);
return s;
```

Here is the full function:

```
func _cubic_bezier(p0: Vector2, p1: Vector2, p2: Vector2, p3: Vector2, t: float):
    var q0 = p0.lerp(p1, t)
    var q1 = p1.lerp(p2, t)
    var q2 = p2.lerp(p3, t)
    var r0 = q0.lerp(q1, t)
    var r1 = q1.lerp(q2, t)
    var s = r0.lerp(r1, t)
    return s
```

```
private Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
{
    Vector2 q0 = p0.Lerp(p1, t);
    Vector2 q1 = p1.Lerp(p2, t);
    Vector2 q2 = p2.Lerp(p3, t);
    Vector2 r0 = q0.Lerp(q1, t);
    Vector2 r1 = q1.Lerp(q2, t);
    Vector2 s = r0.Lerp(r1, t);
    return s;
}
```

The result will be a smooth curve interpolating between all four points:

![../../_images/bezier_cubic_points.gif](../../_images/bezier_cubic_points.gif)

(Image credit: Wikipedia)

Note

Cubic Bezier interpolation works the same in 3D, just use Vector3
instead of Vector2.

## Adding control points

Building upon Cubic Bezier, we can change the way two of the points work to
control the shape of our curve freely. Instead of having p0, p1, p2
and p3, we will store them as:

- point0 = p0: Is the first point, the source
- control0 = p1 - p0: Is a vector relative to the first control point
- control1 = p3 - p2: Is a vector relative to the second control point
- point1 = p3: Is the second point, the destination

This way, we have two points and two control points which are relative vectors
to the respective points. If you've used graphics or animation software before,
this might look familiar:

![../../_images/bezier_cubic_handles.png](../../_images/bezier_cubic_handles.png)

This is how graphics software presents Bezier curves to the users, and how they
work and look in Godot.

## Curve2D, Curve3D, Path and Path2D

There are two objects that contain curves: Curve3D and Curve2D (for 3D and 2D respectively).

They can contain several points, allowing for longer paths. It is also possible to set them to nodes: Path3D and Path2D (also for 3D and 2D respectively):

![../../_images/bezier_path_2d.png](../../_images/bezier_path_2d.png)

Using them, however, may not be completely obvious, so following is a description of the most common use cases for Bezier curves.

## Evaluating

Only evaluating them may be an option, but in most cases it's not very useful. The big drawback with Bezier curves is that if you traverse them at constant speed, from t = 0 to t = 1, the actual interpolation will not move at constant speed. The speed is also an interpolation between the distances between points p0, p1, p2 and p3 and there is not a mathematically simple way to traverse the curve at constant speed.

Let's do an example with the following pseudocode:

```
var t = 0.0
func _process(delta):
    t += delta
    position = _cubic_bezier(p0, p1, p2, p3, t)
```

```
private float _t = 0.0f;
public override void _Process(double delta)
{
    _t += (float)delta;
    Position = CubicBezier(p0, p1, p2, p3, _t);
}
```

![../../_images/bezier_interpolation_speed.gif](../../_images/bezier_interpolation_speed.gif)

As you can see, the speed (in pixels per second) of the circle varies, even though t is increased at constant speed. This makes beziers difficult to use for anything practical out of the box.

## Drawing

Drawing beziers (or objects based on the curve) is a very common use case, but it's also not easy. For pretty much any case, Bezier curves need to be converted to some sort of segments. This is normally difficult, however, without creating a very high amount of them.

The reason is that some sections of a curve (specifically, corners) may require considerable amounts of points, while other sections may not:

![../../_images/bezier_point_amount.png](../../_images/bezier_point_amount.png)

Additionally, if both control points were 0, 0 (remember they are relative vectors), the Bezier curve would just be a straight line (so drawing a high amount of points would be wasteful).

Before drawing Bezier curves, tessellation is required. This is often done with a recursive or divide and conquer function that splits the curve until the curvature amount becomes less than a certain threshold.

The Curve classes provide this via the
Curve2D.tessellate() function (which receives optional stages of recursion and angle tolerance arguments). This way, drawing something based on a curve is easier.

## Traversal

The last common use case for the curves is to traverse them. Because of what was mentioned before regarding constant speed, this is also difficult.

To make this easier, the curves need to be baked into equidistant points. This way, they can be approximated with regular interpolation (which can be improved further with a cubic option). To do this, just use the Curve3D.sample_baked() method together with
Curve2D.get_baked_length(). The first call to either of them will bake the curve internally.

Traversal at constant speed, then, can be done with the following pseudo-code:

```
var t = 0.0
func _process(delta):
    t += delta
    position = curve.sample_baked(t * curve.get_baked_length(), true)
```

```
private float _t = 0.0f;
public override void _Process(double delta)
{
    _t += (float)delta;
    Position = curve.SampleBaked(_t * curve.GetBakedLength(), true);
}
```

And the output will, then, move at constant speed:

![../../_images/bezier_interpolation_baked.gif](../../_images/bezier_interpolation_baked.gif)
# Random number generation

Many games rely on randomness to implement core game mechanics. This page
guides you through common types of randomness and how to implement them in
Godot.

After giving you a brief overview of useful functions that generate random
numbers, you will learn how to get random elements from arrays, dictionaries,
and how to use a noise generator in GDScript. Lastly, we'll take a look at
cryptographically secure random number generation and how it differs from
typical random number generation.

Note

Computers cannot generate "true" random numbers. Instead, they rely on
pseudorandom number generators [https://en.wikipedia.org/wiki/Pseudorandom_number_generator] (PRNGs).

Godot internally uses the PCG Family [https://www.pcg-random.org/]
of pseudorandom number generators.

## Global scope versus RandomNumberGenerator class

Godot exposes two ways to generate random numbers: via global scope methods or
using the RandomNumberGenerator class.

Global scope methods are easier to set up, but they don't offer as much control.

RandomNumberGenerator requires more code to use, but allows creating
multiple instances, each with their own seed and state.

This tutorial uses global scope methods, except when the method only exists in
the RandomNumberGenerator class.

## The randomize() method

Note

Since Godot 4.0, the random seed is automatically set to a random value when
the project starts. This means you don't need to call randomize() in
_ready() anymore to ensure that results are random across project runs.
However, you can still use randomize() if you want to use a specific
seed number, or generate it using a different method.

In global scope, you can find a randomize() method. This method should be called only
once when your project starts to initialize the random seed. Calling it
multiple times is unnecessary and may impact performance negatively.

Putting it in your main scene script's _ready() method is a good choice:

```
func _ready():
    randomize()
```

```
public override void _Ready()
{
    GD.Randomize();
}
```

You can also set a fixed random seed instead using seed(). Doing so will give you deterministic results
across runs:

```
func _ready():
    seed(12345)
    # To use a string as a seed, you can hash it to a number.
    seed("Hello world".hash())
```

```
public override void _Ready()
{
    GD.Seed(12345);
    // To use a string as a seed, you can hash it to a number.
    GD.Seed("Hello world".Hash());
}
```

When using the RandomNumberGenerator class, you should call randomize() on
the instance since it has its own seed:

```
var random = RandomNumberGenerator.new()
random.randomize()
```

```
var random = new RandomNumberGenerator();
random.Randomize();
```

## Getting a random number

Let's look at some of the most commonly used functions and methods to generate
random numbers in Godot.

The function randi() returns a random
number between 0 and 2^32 - 1. Since the maximum value is huge, you most
likely want to use the modulo operator (%) to bound the result between 0 and
the denominator:

```
# Prints a random integer between 0 and 49.
print(randi() % 50)
# Prints a random integer between 10 and 60.
print(randi() % 51 + 10)
```

```
// Prints a random integer between 0 and 49.
GD.Print(GD.Randi() % 50);
// Prints a random integer between 10 and 60.
GD.Print(GD.Randi() % 51 + 10);
```

randf() returns a random floating-point
number between 0 and 1. This is useful to implement a
Weighted random probability system, among
other things.

randfn() returns a random
floating-point number following a normal distribution [https://en.wikipedia.org/wiki/Normal_distribution]. This means the returned
value is more likely to be around the mean (0.0 by default),
varying by the deviation (1.0 by default):

```
# Prints a random floating-point number from a normal distribution with a mean 0.0 and deviation 1.0.
print(randfn(0.0, 1.0))
```

```
// Prints a random floating-point number from a normal distribution with a mean 0.0 and deviation 1.0.
GD.Print(GD.Randfn(0.0, 1.0));
```

randf_range() takes two arguments
from and to, and returns a random floating-point number between from
and to:

```
# Prints a random floating-point number between -4 and 6.5.
print(randf_range(-4, 6.5))
```

```
// Prints a random floating-point number between -4 and 6.5.
GD.Print(GD.RandRange(-4.0, 6.5));
```

randi_range() takes two arguments from
and to, and returns a random integer between from and to:

```
# Prints a random integer between -10 and 10.
print(randi_range(-10, 10))
```

```
// Prints a random integer number between -10 and 10.
GD.Print(GD.RandRange(-10, 10));
```

## Get a random array element

We can use random integer generation to get a random element from an array,
or use the Array.pick_random method
to do it for us:

```
var _fruits = ["apple", "orange", "pear", "banana"]
func _ready():
    for i in range(100):
        # Pick 100 fruits randomly.
        print(get_fruit())
    for i in range(100):
        # Pick 100 fruits randomly, this time using the `Array.pick_random()`
        # helper method. This has the same behavior as `get_fruit()`.
        print(_fruits.pick_random())
func get_fruit():
    var random_fruit = _fruits[randi() % _fruits.size()]
    # Returns "apple", "orange", "pear", or "banana" every time the code runs.
    # We may get the same fruit multiple times in a row.
    return random_fruit
```

```
// Use Godot's Array type instead of a BCL type so we can use `PickRandom()` on it.
private Godot.Collections.Array _fruits = ["apple", "orange", "pear", "banana"];
public override void _Ready()
{
    for (int i = 0; i < 100; i++)
    {
        // Pick 100 fruits randomly.
        GD.Print(GetFruit());
    }
    for (int i = 0; i < 100; i++)
    {
        // Pick 100 fruits randomly, this time using the `Array.PickRandom()`
        // helper method. This has the same behavior as `GetFruit()`.
        GD.Print(_fruits.PickRandom());
    }
}
public string GetFruit()
{
    string randomFruit = _fruits[GD.Randi() % _fruits.Size()];
    // Returns "apple", "orange", "pear", or "banana" every time the code runs.
    // We may get the same fruit multiple times in a row.
    return randomFruit;
}
```

To prevent the same fruit from being picked more than once in a row, we can add
more logic to the above method. In this case, we can't use
Array.pick_random since it lacks a way to
prevent repetition:

```
var _fruits = ["apple", "orange", "pear", "banana"]
var _last_fruit = ""
func _ready():
    # Pick 100 fruits randomly.
    for i in range(100):
        print(get_fruit())
func get_fruit():
    var random_fruit = _fruits[randi() % _fruits.size()]
    while random_fruit == _last_fruit:
        # The last fruit was picked. Try again until we get a different fruit.
        random_fruit = _fruits[randi() % _fruits.size()]
    # Note: if the random element to pick is passed by reference,
    # such as an array or dictionary,
    # use `_last_fruit = random_fruit.duplicate()` instead.
    _last_fruit = random_fruit
    # Returns "apple", "orange", "pear", or "banana" every time the code runs.
    # The function will never return the same fruit more than once in a row.
    return random_fruit
```

```
private string[] _fruits = ["apple", "orange", "pear", "banana"];
private string _lastFruit = "";
public override void _Ready()
{
    for (int i = 0; i < 100; i++)
    {
        // Pick 100 fruits randomly.
        GD.Print(GetFruit());
    }
}
public string GetFruit()
{
    string randomFruit = _fruits[GD.Randi() % _fruits.Length];
    while (randomFruit == _lastFruit)
    {
        // The last fruit was picked. Try again until we get a different fruit.
        randomFruit = _fruits[GD.Randi() % _fruits.Length];
    }
    _lastFruit = randomFruit;
    // Returns "apple", "orange", "pear", or "banana" every time the code runs.
    // The function will never return the same fruit more than once in a row.
    return randomFruit;
}
```

This approach can be useful to make random number generation feel less
repetitive. Still, it doesn't prevent results from "ping-ponging" between a
limited set of values. To prevent this, use the shuffle bag pattern instead.

## Get a random dictionary value

We can apply similar logic from arrays to dictionaries as well:

```
var _metals = {
    "copper": {"quantity": 50, "price": 50},
    "silver": {"quantity": 20, "price": 150},
    "gold": {"quantity": 3, "price": 500},
}
func _ready():
    for i in range(20):
        print(get_metal())
func get_metal():
    var random_metal = _metals.values()[randi() % metals.size()]
    # Returns a random metal value dictionary every time the code runs.
    # The same metal may be selected multiple times in succession.
    return random_metal
```

```
private Godot.Collections.Dictionary> _metals = new()
{
    {"copper", new Godot.Collections.Dictionary{{"quantity", 50}, {"price", 50}}},
    {"silver", new Godot.Collections.Dictionary{{"quantity", 20}, {"price", 150}}},
    {"gold", new Godot.Collections.Dictionary{{"quantity", 3}, {"price", 500}}},
};
public override void _Ready()
{
    for (int i = 0; i < 20; i++)
    {
        GD.Print(GetMetal());
    }
}
public Godot.Collections.Dictionary GetMetal()
{
    var (_, randomMetal) = _metals.ElementAt((int)(GD.Randi() % _metals.Count));
    // Returns a random metal value dictionary every time the code runs.
    // The same metal may be selected multiple times in succession.
    return randomMetal;
}
```

## Weighted random probability

The randf() method returns a
floating-point number between 0.0 and 1.0. We can use this to create a
"weighted" probability where different outcomes have different likelihoods:

```
func _ready():
    for i in range(100):
        print(get_item_rarity())
func get_item_rarity():
    var random_float = randf()
    if random_float < 0.8:
        # 80% chance of being returned.
        return "Common"
    elif random_float < 0.95:
        # 15% chance of being returned.
        return "Uncommon"
    else:
        # 5% chance of being returned.
        return "Rare"
```

```
public override void _Ready()
{
    for (int i = 0; i < 100; i++)
    {
        GD.Print(GetItemRarity());
    }
}
public string GetItemRarity()
{
    float randomFloat = GD.Randf();
    if (randomFloat < 0.8f)
    {
        // 80% chance of being returned.
        return "Common";
    }
    else if (randomFloat < 0.95f)
    {
        // 15% chance of being returned.
        return "Uncommon";
    }
    else
    {
        // 5% chance of being returned.
        return "Rare";
    }
}
```

You can also get a weighted random index using the
rand_weighted() method
on a RandomNumberGenerator instance. This returns a random integer
between 0 and the size of the array that is passed as a parameter. Each value in the
array is a floating-point number that represents the relative likelihood that it
will be returned as an index. A higher value means the value is more likely to be
returned as an index, while a value of 0 means it will never be returned as an index.

For example, if [0.5, 1, 1, 2] is passed as a parameter, then the method is twice
as likely to return 3 (the index of the value 2) and twice as unlikely to return
0 (the index of the value 0.5) compared to the indices 1 and 2.

Since the returned value matches the array's size, it can be used as an index to
get a value from another array as follows:

```
# Prints a random element using the weighted index that is returned by `rand_weighted()`.
# Here, "apple" will be returned twice as rarely as "orange" and "pear".
# "banana" is twice as common as "orange" and "pear", and four times as common as "apple".
var fruits = ["apple", "orange", "pear", "banana"]
var probabilities = [0.5, 1, 1, 2];
var random = RandomNumberGenerator.new()
print(fruits[random.rand_weighted(probabilities)])
```

```
// Prints a random element using the weighted index that is returned by `RandWeighted()`.
// Here, "apple" will be returned twice as rarely as "orange" and "pear".
// "banana" is twice as common as "orange" and "pear", and four times as common as "apple".
string[] fruits = ["apple", "orange", "pear", "banana"];
float[] probabilities = [0.5f, 1, 1, 2];
var random = new RandomNumberGenerator();
GD.Print(fruits[random.RandWeighted(probabilities)]);
```

## "Better" randomness using shuffle bags

Taking the same example as above, we would like to pick fruits at random.
However, relying on random number generation every time a fruit is selected can
lead to a less uniform distribution. If the player is lucky (or unlucky), they
could get the same fruit three or more times in a row.

You can accomplish this using the shuffle bag pattern. It works by removing an
element from the array after choosing it. After multiple selections, the array
ends up empty. When that happens, you reinitialize it to its default value:

```
var _fruits = ["apple", "orange", "pear", "banana"]
# A copy of the fruits array so we can restore the original value into `fruits`.
var _fruits_full = []
func _ready():
    _fruits_full = _fruits.duplicate()
    _fruits.shuffle()
    for i in 100:
        print(get_fruit())
func get_fruit():
    if _fruits.is_empty():
        # Fill the fruits array again and shuffle it.
        _fruits = _fruits_full.duplicate()
        _fruits.shuffle()
    # Get a random fruit, since we shuffled the array,
    # and remove it from the `_fruits` array.
    var random_fruit = _fruits.pop_front()
    # Returns "apple", "orange", "pear", or "banana" every time the code runs, removing it from the array.
    # When all fruit are removed, it refills the array.
    return random_fruit
```

```
private Godot.Collections.Array _fruits = ["apple", "orange", "pear", "banana"];
// A copy of the fruits array so we can restore the original value into `fruits`.
private Godot.Collections.Array _fruitsFull;
public override void _Ready()
{
    _fruitsFull = _fruits.Duplicate();
    _fruits.Shuffle();
    for (int i = 0; i < 100; i++)
    {
        GD.Print(GetFruit());
    }
}
public string GetFruit()
{
    if(_fruits.Count == 0)
    {
        // Fill the fruits array again and shuffle it.
        _fruits = _fruitsFull.Duplicate();
        _fruits.Shuffle();
    }
    // Get a random fruit, since we shuffled the array,
    string randomFruit = _fruits[0];
    // and remove it from the `_fruits` array.
    _fruits.RemoveAt(0);
    // Returns "apple", "orange", "pear", or "banana" every time the code runs, removing it from the array.
    // When all fruit are removed, it refills the array.
    return randomFruit;
}
```

When running the above code, there is a chance to get the same fruit twice in a
row. Once we picked a fruit, it will no longer be a possible return value unless
the array is now empty. When the array is empty, we reset it back to its default
value, making it possible to have the same fruit again, but only once.

## Random noise

The random number generation shown above can show its limits when you need a
value that slowly changes depending on the input. The input can be a position,
time, or anything else.

To achieve this, you can use random noise functions. Noise functions are
especially popular in procedural generation to generate realistic-looking
terrain. Godot provides FastNoiseLite for this, which supports
1D, 2D and 3D noise. Here's an example with 1D noise:

```
var _noise = FastNoiseLite.new()
func _ready():
    # Configure the FastNoiseLite instance.
    _noise.noise_type = FastNoiseLite.NoiseType.TYPE_SIMPLEX_SMOOTH
    _noise.seed = randi()
    _noise.fractal_octaves = 4
    _noise.frequency = 1.0 / 20.0
    for i in 100:
        # Prints a slowly-changing series of floating-point numbers
        # between -1.0 and 1.0.
        print(_noise.get_noise_1d(i))
```

```
private FastNoiseLite _noise = new FastNoiseLite();
public override void _Ready()
{
    // Configure the FastNoiseLite instance.
    _noise.NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth;
    _noise.Seed = (int)GD.Randi();
    _noise.FractalOctaves = 4;
    _noise.Frequency = 1.0f / 20.0f;
    for (int i = 0; i < 100; i++)
    {
        GD.Print(_noise.GetNoise1D(i));
    }
}
```

## Cryptographically secure pseudorandom number generation

So far, the approaches mentioned above are not suitable for
cryptographically secure pseudorandom number generation (CSPRNG). This is fine
for games, but this is not sufficient for scenarios where encryption,
authentication or signing is involved.

Godot offers a Crypto class for this. This class can perform
asymmetric key encryption/decryption, signing/verification, while also
generating cryptographically secure random bytes, RSA keys, HMAC digests, and
self-signed X509Certificates.

The downside of CSPRNG
is that it's much slower than standard pseudorandom number generation. Its API
is also less convenient to use. As a result,
CSPRNG
should be avoided for gameplay elements.

Example of using the Crypto class to generate 2 random integers between 0
and 2^32 - 1 (inclusive):

```gdscript
var crypto := Crypto.new()
# Request as many bytes as you need, but try to minimize the amount
# of separate requests to improve performance.
# Each 32-bit integer requires 4 bytes, so we request 8 bytes.
var byte_array := crypto.generate_random_bytes(8)
# Use the ``decode_u32()`` method from PackedByteArray to decode a 32-bit unsigned integer
# from the beginning of `byte_array`. This method doesn't modify `byte_array`.
var random_int_1 := byte_array.decode_u32(0)
# Do the same as above, but with an offset of 4 bytes since we've already decoded
# the first 4 bytes previously.
var random_int_2 := byte_array.decode_u32(4)
prints("Random integers:", random_int_1, random_int_2)
```

See also

See PackedByteArray's documentation for other methods you can
use to decode the generated bytes into various types of data, such as
integers or floats.
# Navigation

- 2D navigation overview
- 3D navigation overview
- Using NavigationServer
- Using NavigationMaps
- Using NavigationRegions
- Using navigation meshes
- Using NavigationPaths
- Using NavigationPathQueryObjects
- Using NavigationAgents
- Using NavigationObstacles
- Using NavigationLinks
- Using NavigationLayers
- Navigation debug tools
- Connecting navigation meshes
- Support different actor types
- Support different actor locomotion
- Support different actor area access
- Optimizing Navigation Performance
