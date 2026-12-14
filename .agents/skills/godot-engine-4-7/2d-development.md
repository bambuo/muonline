# Godot 4.7 - 2D Development

## 2D Workspace and Editor

### Coordinate System
- Two axes: x (horizontal) and y (vertical). The viewing angle is fixed.
- Going right and down are positive directions.
- Origin is at x: 0, y: 0 where the red (x-axis) and green (y-axis) lines intersect.
- A root node's origin is placed at this position once added.

### Main Toolbar Shortcuts
- **Select Mode (Q)**: Select nodes by left-clicking or rectangle-dragging. Hold Shift to add/remove from selection. Ctrl switches temporarily to rotation mode. Red circles allow scaling.
- **Move Mode (W)**: Translate selected nodes. Drag green line for y-axis only, red line for x-axis only.
- **Rotate Mode (E)**: Rotate selected nodes.
- **Scale Mode (S)**: Scale with gizmos. Dragging in a negative direction flips the node.
- **Pan Mode (G)**: Navigate viewport without selecting nodes. Also available via Space + left drag in other modes.
- **Ruler Mode (R)**: Click to display global coordinates. Drag to measure distances in pixels. Shows triangle with x, y, and total distance plus angles when dragging diagonally.
- **Lock (Ctrl+L)**: Lock selected nodes (prevents selection/movement in viewport). Unlock with Ctrl+Shift+L.
- **Group (Ctrl+G)**: Group selected nodes. Allows selecting root when children are clicked.
- **Rotation Pivot**: Sets a custom rotation pivot. Shift+click to center on selected nodes.

### Snapping Options
- **Smart Snap**: Snap to Parent, Node Anchor, Node Sides, Node Center, Other Nodes, Guides.
- **Grid Snap**: Snap to configured grid.
- **Rotation Snap**: Snap rotation to configured degree step (e.g. 15 degrees).
- **Scale Snap**: Snap scaling to configured step (e.g. 0.1).
- **Snap Relative**: Snaps relative to the selected node's current transform.
- **Pixel Snap**: Integer positions only. For runtime: Project Settings > Rendering > 2D > Snapping (Node2D) and Project Settings > GUI > General > Snap Controls to Pixels (Control).

### Configure Snap Dialog
- **Grid Offset**: Shift grids from origin (x, y separately).
- **Grid Step**: Distance between grid lines in pixels.
- **Primary Line Every**: Number of grids between main lines.
- **Rotation Offset**: Offset for rotational snapping.
- **Rotation Step**: Snapping degree increment.
- **Scale Step**: Scaling increment factor.

### 2D Viewport
- **Panning**: Middle-click + drag, scrollbars, G or Space key. Enable `Editor Settings > Editors > Panning > Simple Panning` for Space-only panning.
- **Zoom**: Middle-mouse scroll (up = zoom in, down = zoom out). +/- buttons. Click percentage to reset to 100%.
- **Rulers**: Black bars at left and top edges show pixel coordinates at 100px steps by default.
- **Guides**: Drag from rulers to viewport to create purple guides. Drag from ruler intersection to create both horizontal and vertical guides simultaneously. Remove by dragging back to ruler. Toggle visibility with Y key.
- **Right-click**: Options to create node or instantiate scene at position.

### View Menu Options
- **Grid**: Show always, only when snapping, or never.
- **Show Helpers**: Outline showing previous transform properties during transform operations.
- **Show Rulers/Guides/Origin/Viewport**: Toggle visibility.
- **Gizmos**: Toggle Position, Lock, Groups, Transformation indicators.
- **Center Selection (F)**: Center selected node(s) in view.
- **Frame to Selection (Shift+F)**: Center and zoom to fit selection.
- **Clear Guides**: Delete all guides.
- **Preview Canvas Scale**: Preview scaling in editor.
- **Preview Theme**: Preview control themes without running.

### Drag and Drop Behavior
- Default: Adds as sibling of selected node (or child of root).
- **Shift**: Adds as child of selected node.
- **Alt**: Adds as child of root node.
- **Alt+Shift**: Choose node type if applicable.

### Skeleton Options
- **Show Bones**: Toggle bone visibility for selected node.
- **Make Bone2D Node(s) from Node(s)**: Convert selected nodes to Bone2D.

---

## Node Hierarchy for 2D

- **CanvasItem**: Base node for all 2D nodes.
  - **Node2D**: Base for 2D game objects.
  - **Control**: Base for GUI elements.
- For 3D, Godot uses **Node3D** (separate hierarchy).

### Displaying 3D in 2D
Use a **SubViewport** to display 3D nodes in a 2D scene. See the "3D in 2D Viewport" demo.

---

## Canvas Layers

### CanvasItem Transform Hierarchy
- CanvasItem nodes inherit parent transforms: when the parent moves, children move too.
- CanvasItem nodes are direct or indirect children of a Viewport that displays them.
- `Viewport.canvas_transform` applies a custom `Transform2D` to the CanvasItem hierarchy it contains. Camera2D works by changing this transform.
- Manipulating canvas_transform for scrolling is more efficient than moving the root canvas item and entire scene.

### CanvasLayer Node
- Adds a separate 2D rendering layer for all children and grand-children.
- Viewport children draw by default at layer "0".
- CanvasLayer draws at any numeric layer. Higher layer numbers draw above lower ones.
- CanvasLayers have their own transform independent of other layers.
- Independent of tree order -- only depend on their layer number.

**Use cases:**
- Parallax backgrounds at layer "-1"
- HUD/UI at layer "1"
- Transition effects at fixed screen positions

### Drawing Order Control
- Standard method: Manipulate node order in Scene panel (topmost nodes draw behind lower ones).
- `CanvasItem.z_index` property controls drawing order.
- CanvasLayers for layer-based separation.

---

## Viewport and Canvas Transforms

### Transform Chain (local to screen)
The chain of transforms to convert CanvasItem local coordinates to screen coordinates:
1. **CanvasItem local transform** -> via `get_global_transform()`
2. **Canvas Layer transform** -> `Transform2D` per layer
3. **Global Canvas transform** -> Master transform on Viewport, affects all Canvas Layers
4. **Stretch transform** -> Used for screen resizing/stretching (see Multiple Resolutions)
5. **Window transform** -> Handles aspect ratio, black bars

### Transform Functions

```gdscript
# Convert local to canvas coordinates
canvas_pos = get_global_transform() * local_pos
local_pos = get_global_transform().affine_inverse() * canvas_pos

# Convert local to screen coordinates (full chain)
var screen_coord = get_viewport().get_screen_transform() * get_global_transform_with_canvas() * local_pos
```

```csharp
// Convert local to canvas coordinates
canvasPos = GetGlobalTransform() * localPos;
localPos = GetGlobalTransform().AffineInverse() * canvasPos;

// Convert local to screen coordinates (full chain)
var screenCoord = GetViewport().GetScreenTransform() * GetGlobalTransformWithCanvas() * localPos;
```

**Recommendation**: Work in Canvas coordinates (`CanvasItem.get_global_transform()`) to allow automatic screen resolution resizing.

### Feeding Custom Input Events

```gdscript
var local_pos = Vector2(10, 20) # Local to Control/Node2D.
var ie = InputEventMouseButton.new()
ie.button_index = MOUSE_BUTTON_LEFT
ie.position = get_viewport().get_screen_transform() * get_global_transform_with_canvas() * local_pos
Input.parse_input_event(ie)
```

```csharp
var localPos = new Vector2(10, 20); // Local to Control/Node2D.
var ie = new InputEventMouseButton()
{
    ButtonIndex = MouseButton.Left,
    Position = GetViewport().GetScreenTransform() * GetGlobalTransformWithCanvas() * localPos,
};
Input.ParseInputEvent(ie);
```

### CanvasItem.make_input_local()
Convenience function to convert InputEvent coordinates to local CanvasItem coordinates (accounts for stretch transform).

---

## 2D Lights and Shadows

### Node Types

| Node | Purpose |
|------|---------|
| **CanvasModulate** | Darkens the rest of the scene; specifies base "ambient" color for areas not reached by lights |
| **PointLight2D** | Omnidirectional or spot lights (torches, fire, projectiles) |
| **DirectionalLight2D** | Sunlight or moonlight (parallel rays) |
| **LightOccluder2D** | Shadow casters; define which parts cast shadows |
| **Sprite2D** / **TileMapLayer** | Nodes that receive lighting |

**Important**: The background color does not receive lighting. Add a Sprite2D as a visual background representation.

### PointLight2D Properties
- **Texture**: Light source texture. Size determines light size. Alpha channel useful for Mix blend mode.
- **Offset**: Offset for light texture. Changing offset does not cause shadows to move (unlike moving the node).
- **Texture Scale**: Multiplier for light size. Larger lights cost more performance.
- **Height**: Virtual height for normal mapping. Default is very close to surfaces. Increase for visible normal-mapped lighting.

**Creating light textures procedurally**: Assign `New GradientTexture2D`, set Fill > fill mode to Radial, adjust gradient from opaque white to transparent white, center the starting location.

### DirectionalLight2D Properties
- **Height**: Virtual height for normal mapping (0.0 = parallel, 1.0 = perpendicular). Default is fully parallel.
- **Max Distance**: Maximum distance from camera center before shadows are culled (pixels). Camera2D zoom is not taken into account.

**Limitation**: Directional shadows always appear infinitely long. For finite directional shadows, disable shadows on the DirectionalLight2D and use a custom shader reading from the 2D signed distance field (auto-generated from LightOccluder2D nodes).

### Common Light2D Properties (Base Class)
- **Enabled**: Toggle light visibility without hiding children.
- **Editor Only**: Light visible only in editor, auto-disabled at runtime.
- **Color**: Light color.
- **Energy**: Intensity multiplier.
- **Blend Mode**: Add (default), Subtract (negative lights), Mix (linear interpolation).
- **Range > Z Min / Z Max**: Lowest/highest Z index affected by light.
- **Range > Layer Min / Layer Max**: Lowest/highest visual layer affected.
- **Range > Item Cull Mask**: Controls which nodes receive light based on their Occluder Light Mask.

### Shadow Setup

Enable `Shadow > Enabled` on PointLight2D or DirectionalLight2D, then add LightOccluder2D nodes with occluder polygons matching sprite outlines.

#### LightOccluder2D Properties
- **SDF Collision**: Part of real-time signed distance field for custom shaders. Enabled by default (no cost if not using SDF shaders).
- **Occluder Light Mask**: Used with light's `Shadow > Item Cull Mask` to control which objects cast shadows per light.

#### Creating Occluders
1. **Automatically**: Select Sprite2D > Sprite2D menu > Create LightOccluder2D Sibling. Adjust Grow/Shrink pixels.
2. **Manually**: Add LightOccluder2D node > click "+" > create polygon resource > draw points.

#### Shadow Properties (on lights)
- **Color**: Color of shaded areas. Default fully black. Alpha controls tint amount.
- **Filter**: None (fastest, pixel-art), PCF5 (soft), PCF13 (softest, most expensive).
- **Filter Smooth**: Softening amount for PCF5/PCF13. Higher = softer but may cause banding.
- **Item Cull Mask**: Controls which LightOccluder2D nodes cast shadows.

### Pixel Art Lighting Shader
Snap lighting to a pixel grid for pixelated lighting/shadows:

```glsl
shader_type canvas_item;
uniform float pixel_size = 4.0;
void fragment() {
    // Snap lighting and shadows to pixel grid.
    LIGHT_VERTEX.xy = floor(LIGHT_VERTEX.xy / pixel_size) * pixel_size;
    SHADOW_VERTEX = floor(SHADOW_VERTEX / pixel_size) * pixel_size;
    // Normal rendering.
    COLOR = texture(TEXTURE, UV);
}
```

### Normal and Specular Maps

Both PointLight2D and DirectionalLight2D support normal and specular mapping on any 2D element (Node2D or Control based).

**Setup**: Create a `CanvasTexture` resource for the node's texture property (e.g. on Sprite2D):
- **Diffuse > Texture**: Base color texture (the sprite itself).
- **Normal Map > Texture**: Normal map generated from height map.
- **Specular > Texture**: Specular map (usually grayscale, can contain color).
- **Specular > Color**: Color multiplier for reflections.
- **Specular > Shininess**: Specular exponent. Lower = brighter/diffuse, higher = localized (wet-looking).
- **Texture > Filter**: Override texture filtering mode.
- **Texture > Repeat**: Override texture repeat mode.

**Tip**: Generate normal/specular maps using Laigter (free/open source).

After enabling normal mapping, increase the light's Height and Energy properties.

### Additive Sprites as Light Alternative
Replace some lights with Sprite2D nodes using additive blending for better performance:
- Much faster rendering (no separate pipeline).
- Works with AnimatedSprite2D or Sprite2D + AnimationPlayer for animated "lights".

**Setup**: Sprite2D > CanvasItem > Material > New CanvasItemMaterial > Blend Mode > Add.

**Downsides**: Inaccurate blending formula, cannot cast shadows, ignore normal/specular maps.

---

## 2D Meshes

### Overview
- 2D meshes contain two-dimensional geometry (Z omitted or ignored).
- Create via `SurfaceTool` in code and display in `MeshInstance2D`.
- In editor: import OBJ file as mesh, or convert from Sprite2D.

### Optimizing Pixels Drawn
- Large images with transparency: Godot draws the entire quad including transparent areas.
- Converting to mesh ensures only opaque parts are drawn.
- Especially beneficial on mobile, for screen-sized images, or layered images with large transparent areas (e.g. ParallaxBackground).

### Converting Sprite2D to MeshInstance2D
1. Select Sprite2D with transparency on edges.
2. Menu: "Convert to MeshInstance2D".
3. Adjust growth and simplification in dialog.
4. Click "Convert 2D Mesh".

---

## 2D Sprite Animation

### AnimatedSprite2D (Individual Images)

**Scene setup**: CharacterBody2D > AnimatedSprite2D + CollisionShape2D

**Steps**:
1. Select AnimatedSprite2D > SpriteFrames property > "New SpriteFrames".
2. Drag individual images into the SpriteFrames panel center.
3. Rename animation (e.g. "default" to "run").
4. Adjust Speed (FPS) in SpriteFrames panel (e.g. 10).

**Code control**:

```gdscript
extends CharacterBody2D
@onready var _animated_sprite = $AnimatedSprite2D
func _process(_delta):
    if Input.is_action_pressed("ui_right"):
        _animated_sprite.play("run")
    else:
        _animated_sprite.stop()
```

```csharp
using Godot;
public partial class Character : CharacterBody2D
{
    private AnimatedSprite2D _animatedSprite;
    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }
    public override void _Process(double delta)
    {
        if (Input.IsActionPressed("ui_right"))
        {
            _animatedSprite.Play("run");
        }
        else
        {
            _animatedSprite.Stop();
        }
    }
}
```

### AnimatedSprite2D (Sprite Sheet)
1. Select AnimatedSprite2D > SpriteFrames > "New SpriteFrames".
2. Click "Add frames from a Sprite Sheet".
3. Set horizontal and vertical image count.
4. Select frames and click "Add N frames".
5. Rename animation.

### Sprite2D + AnimationPlayer (Sprite Sheet)

**Scene setup**: CharacterBody2D > Sprite2D + AnimationPlayer + CollisionShape2D

**Steps**:
1. Drag spritesheet into Sprite2D's Texture property.
2. Set **Animation > Hframes** (horizontal frames) and **Vframes** (vertical frames).
3. The **Frame** property (0 to total-1) selects the displayed frame.
4. In AnimationPlayer: create new animation, set length (e.g. 0.6s), enable Loop.
5. Keyframe the Sprite2D's Frame property at each time step.

**Code control**:

```gdscript
extends CharacterBody2D
@onready var _animation_player = $AnimationPlayer
func _process(_delta):
    if Input.is_action_pressed("ui_right"):
        _animation_player.play("walk")
    else:
        _animation_player.stop()
```

```csharp
using Godot;
public partial class Character : CharacterBody2D
{
    private AnimationPlayer _animationPlayer;
    public override void _Ready()
    {
        _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
    }
    public override void _Process(double delta)
    {
        if (Input.IsActionPressed("ui_right"))
        {
            _animationPlayer.Play("walk");
        }
        else
        {
            _animationPlayer.Stop();
        }
    }
}
```

**Important**: `play()` is not applied instantly; it is applied the next time AnimationPlayer is processed. If updating other properties simultaneously (e.g. h_flip), call `advance(0)` after `play()` to avoid a glitch frame.

### AnimatedSprite2D vs AnimationPlayer
- **AnimatedSprite2D**: Simpler, manages sprite frames directly.
- **AnimationPlayer**: More complex but can animate other properties (position, scale, etc.). Can also be used with AnimatedSprite2D.

---

## 2D Particle Systems

### Particle Nodes
| Node | Description |
|------|-------------|
| **GPUParticles2D** | GPU-driven, more advanced, recommended for most cases |
| **CPUParticles2D** | CPU-driven, near-feature parity (no trail settings), better on low-end/GPU-bottlenecked systems |

- Convert: CPUParticles2D > toolbar > "Convert to GPUParticles2D" (or vice versa).
- GPUParticles2D configured via **ParticleProcessMaterial** (and optional custom shader).
- CPUParticles2D configured via node properties directly.
- No new features planned for CPUParticles2D.

### GPUParticles2D Setup
1. Add GPUParticles2D node (warning icon appears).
2. Inspector > Process Material > New ParticleProcessMaterial.
3. Assign a Texture for particle appearance.

### Texture and Flipbook Animation
- **Single texture**: Set via Texture property.
- **Flipbook**: Texture containing multiple animation frames.

**Flipbook setup**:
1. Create `New CanvasItemMaterial` in the GPUParticles2D Material section.
2. Enable **Particle Animation**, set **H Frames** and **V Frames** to match flipbook columns/rows.
3. Configure Animation section in ParticleProcessMaterial.
4. For linear playback: set Speed Min and Speed Max to 1.
5. For random texture per particle: keep Speed at 0, set Offset Max to 1.
6. If flipbook has black background: set blend mode to Add.

**Animation FPS formula**: `Number of images / Lifetime`

At animation speed 1.0, the animation reaches the last frame as the particle's lifetime ends.

### Time Parameters
- **Lifetime**: Time in seconds each particle stays alive (replaced when it ends).
- **One Shot**: Emit all particles once, then stop.
- **Preprocess**: Simulate N seconds before first draw (useful for torches, mist at scene load).
- **Speed Scale**: Default 1. Lower = slower, higher = faster.
- **Explosiveness**: 0 = emit at regular intervals (default). 1 = emit all simultaneously. Values between for bursts.
- **Randomness**: Formula: `initial_value = param_value + param_value * randomness` (range 0-1).
- **Fixed FPS**: Render particles at fixed framerate (e.g. 2 = 2 FPS). Does not slow down the system itself.
- **Fract Delta**: When true, fractional delta calculation for smoother particle display. Performance tradeoff with many particles.

### Drawing Parameters
- **Visibility Rect**: Controls on-screen visibility. W/H = width/height, X/Y = upper-left corner position relative to emitter. Auto-generate via toolbar: Particles > Generate Visibility Rect.
- **Generation Time (sec)**: Max 25 seconds for visibility rect generation.
- **Local Coords**: Off (default) = global space, existing particles unaffected by node movement. On = local space, particles move with node.
- **Draw Order**: Index (emission order, default) or Lifetime (remaining lifetime order).

### ParticleProcessMaterial Properties

Properties use Min, Max, and Curve values:
- Particle spawns with random value between Min and Max.
- If Curve set, property value multiplied by curve value at current lifetime point.

#### Lifetime Randomness
- 0 = no randomness (all particles same lifetime).
- 1 = fully random within [0.0, Lifetime].

#### Spawn Properties
- **Angle**: Initial angle in degrees. Mostly useful randomized.
- **Direction**: Base emission direction. Default Vector3(1, 0, 0) (right). With default gravity, particles go down.
- **Spread**: Angle in degrees randomly added to Direction (+/-). 180 = emit in all directions. Requires Initial Velocity > 0.
- **Flatness**: Only useful for 3D particles.
- **Initial Velocity**: Speed in pixels/sec at emission.

#### Animated Velocity
- **Angular Velocity**: Rotation speed around center (degrees/sec).
- **Orbit Velocity**: Makes particles orbit around their center.

#### Accelerations
- **Gravity**: Applied to every particle.
- **Linear Acceleration**: Applied to each particle.
- **Radial Acceleration**: Positive = away from center, negative = toward center.
- **Tangential Acceleration**: Uses tangent vector to center. Combines well with radial acceleration.
- **Damping**: Friction forcing particles to stop. Useful for sparks/explosions.

#### Display Properties
- **Scale**: Initial scale of particles.
- **Color**: Change particle color.
- **Hue Variation**: Initial hue variation and randomness ratio.

#### Animation (requires configured CanvasItemMaterial)
- **Speed Min/Max**: Set to 1 for linear playback.
- **Looping**: If disabled, particle keeps last frame after animation ends.
- **Offset Max**: Set to 1 for random texture per particle.

### Emission Shapes

Generate from textures: GPUParticles2D selected > Particles menu > Load Emission Mask.

**Types**:
- **Solid Pixels**: Spawn from any non-transparent area.
- **Border Pixels**: Spawn from outer edges only.
- **Directed Border Pixels**: Border pixels with direction information (particles emit away from borders). Requires Initial Velocity > 0.

**Emission Colors**: "Capture from Pixel" makes particles inherit color at spawn point.

Generated values appear under Spawn > Position in ParticleProcessMaterial. Do not manually edit Point Texture or Color Texture.

### Converting to ShaderMaterial
Right-click ParticleProcessMaterial in FileSystem dock > Convert to ShaderMaterial. Existing properties are preserved.

---

## 2D Antialiasing

### Method 1: Antialiased Property (Recommended)
- **Line2D**: Enable `Antialiased` property in inspector.
- **Custom drawing**: Pass `antialiased = true` parameter to drawing methods.
- Does not require MSAA. Low baseline performance cost.
- Works by generating additional geometry (may bottleneck if updating complex geometry every frame).
- Not available on Polygon2D, TextureProgressBar, and some custom drawing methods.

### Method 2: Multisample Antialiasing (MSAA)
- Available in **Forward+** and **Mobile** renderers only (not Compatibility).
- Enable in Project Settings > Rendering > Anti Aliasing > Quality > **MSAA 2D** (separate from MSAA 3D).
- Levels: 2x, 4x, 8x.

**MSAA 2D operates on**:
- Geometry edges (line and polygon drawing).
- Sprite edges only for pixels touching texture edges (linear and nearest-neighbor filtering).

**MSAA 2D does NOT affect**:
- Aliasing within nearest-neighbor filtered textures (pixel art).
- Aliasing from custom 2D shaders.
- Specular aliasing with Light2D.
- Font rendering aliasing.
- Sprite edges created using transparency (only actual texture edges).

---

## Custom Drawing in 2D

### Basic Setup
Override `_draw()` on any CanvasItem-derived node (Control or Node2D based):

```gdscript
extends Node2D
func _draw():
    pass  # Your draw commands here.
```

```csharp
using Godot;
public partial class MyNode2D : Node2D
{
    public override void _Draw()
    {
        // Your draw commands here.
    }
}
```

### Updating Custom Drawings
- `_draw()` is called once, then cached.
- Call `queue_redraw()` to trigger a new `_draw()` call when something changes.
- For every-frame updates: call `queue_redraw()` from `_process()`.

```gdscript
extends Node2D
@export var texture : Texture2D:
    set(value):
        texture = value
        queue_redraw()
func _draw():
    draw_texture(texture, Vector2())
```

```csharp
using Godot;
public partial class MyNode2D : Node2D
{
    private Texture2D _texture;
    [Export]
    public Texture2D Texture
    {
        get => _texture;
        set
        {
            _texture = value;
            QueueRedraw();
        }
    }
    public override void _Draw()
    {
        DrawTexture(_texture, new Vector2());
    }
}
```

### Coordinate System and Line Width
- Drawing API uses the CanvasItem's coordinate system.
- Apply custom transform: `draw_set_transform()` or `draw_set_transform_matrix()`.
- **Odd-width lines**: Shift start/end positions by 0.5 to center the line.

```gdscript
func _draw():
    draw_line(Vector2(1.5, 1.0), Vector2(1.5, 4.0), Color.GREEN, 1.0)  # width 1 (odd)
    draw_line(Vector2(4.0, 1.0), Vector2(4.0, 4.0), Color.GREEN, 2.0)  # width 2 (even)
    draw_line(Vector2(7.5, 1.0), Vector2(7.5, 4.0), Color.GREEN, 3.0)  # width 3 (odd)
```

Same applies to `draw_rect()` with `filled = false`.

### Drawing Methods Reference

#### draw_polygon
Draws a filled polygon. Last point connects to first automatically.

```gdscript
func _draw():
    var godot_blue : Color = Color("478cbf")
    draw_polygon(head, [ godot_blue ])
```

#### draw_polyline
Draws connected lines (not closed). Single color for all points. Optional width and antialiasing.

```gdscript
func _draw():
    draw_polyline(mouth, Color.WHITE, 4.4)
```

#### draw_circle
Draws a filled circle: center (Vector2), radius (float), color (Color).

```gdscript
func _draw():
    draw_circle(Vector2(42.479, 65.4825), 9.3905, Color.WHITE)
```

#### draw_arc
Draws an arc (portion of circumference): center, radius, start_angle, end_angle, segments, color, width, antialiased.

```gdscript
func _draw():
    var center = Vector2((point2.x + point1.x) / 2, (point2.y + point1.y) / 2)
    var radius = point1.distance_to(point2) / 2
    var start_angle = (point2 - point1).angle()
    var end_angle = (point1 - point2).angle()
    if end_angle < 0:
        end_angle += TAU
    draw_arc(center, radius, start_angle, end_angle, segments, color, width, antialiasing)
```

#### draw_line
Draws a single line segment: from, to, color, width.

```gdscript
func _draw():
    draw_line(Vector2(64.273, 60.564), Vector2(64.273, 74.349), Color.WHITE, 5.8)
```

#### draw_multiline
Draws multiple unconnected lines in a single call for better performance.

#### draw_string
Draws text: font, position, text, horizontal_alignment, width, font_size.

```gdscript
var default_font : Font = ThemeDB.fallback_font
func _draw():
    draw_string(default_font, Vector2(20, 130), "GODOT",
                HORIZONTAL_ALIGNMENT_CENTER, 90, 22)
```

#### draw_texture
Draws a texture at a position.

```gdscript
func _draw():
    draw_texture(texture, Vector2())
```

#### draw_rect
Draws a rectangle: rect (Rect2), color, filled (bool), width.

```gdscript
func _draw():
    draw_rect(Rect2(1.0, 1.0, 3.0, 3.0), Color.GREEN)           # filled
    draw_rect(Rect2(5.5, 1.5, 2.0, 2.0), Color.GREEN, false, 1.0) # outline
```

### Antialiased Drawing
- Some methods accept an `antialiased` parameter.
- For methods without the parameter, use 2D MSAA (viewport-wide).

### Editor Preview with @tool
Use `@tool` annotation to show custom drawing in the editor:

```gdscript
@tool
extends Node2D
```

```csharp
using Godot;
[Tool]
public partial class MyNode2D : Node2D
```

After adding/removing `@tool`, save scene, rebuild (C# only), and reload scene via Scene > Reload Saved Scene.

### Animation with Custom Drawing

**Rotating via node transform**:

```gdscript
extends Node2D
@export var rotation_speed : float = 1  # radians/sec
func _ready():
    rotation = 0
func _process(delta: float):
    rotation -= rotation_speed * delta
```

**Using draw_set_transform for pivot adjustment**:

```gdscript
func _ready():
    rotation = 0
    position = Vector2(60, 60)
func _draw():
    draw_set_transform(Vector2(-60, -60))
    # ... drawing commands
```

**Animating drawing properties**:

```gdscript
var _mouth_width : float = 4.4
var _max_width : float = 7
var _time : float = 0
func _process(delta : float):
    _time += delta
    _mouth_width = abs(sin(_time) * _max_width)
    queue_redraw()
func _draw():
    draw_polyline(mouth, Color.WHITE, _mouth_width)
```

Properties used as drawing arguments can be animated with Tween or AnimationPlayer, but `queue_redraw()` must be called to apply changes visually.

### Dynamic Line Between 2 Points

```gdscript
extends Node2D
var point1 : Vector2 = Vector2(0, 0)
var width : int = 10
var color : Color = Color.GREEN
var _point2 : Vector2
func _process(_delta):
    var mouse_position = get_viewport().get_mouse_position()
    if mouse_position != _point2:
        _point2 = mouse_position
        queue_redraw()
func _draw():
    draw_line(point1, _point2, color, width)
```

---

## 2D Parallax

### Parallax2D Node (Recommended)
Preferred over the older ParallaxLayer and ParallaxBackground nodes.

**Setup**: Place child nodes (Sprite2D, etc.) under Parallax2D. Position textures so top-left is at (0, 0).

### Key Properties

#### scroll_scale
- Acts as a scroll-speed multiplier relative to the camera, per axis.
- **1**: Scrolls at camera speed (no parallax effect).
- **< 1**: Appears further away (slower scrolling).
- **0**: Completely stationary.
- **> 1**: Appears closer (faster scrolling).

**Example values for a 5-layer scene**:
- Forest: (0.7, 1)
- Hills: (0.5, 1)
- Lower Clouds: (0.3, 1)
- Higher Clouds: (0.2, 1)
- Sky: (0.1, 1)

#### repeat_size
- Snaps position forward/back when camera scrolls by the set value.
- Creates illusion of infinite repeating by adding a single repeat offset to child canvas items.
- Set to the size of your image/texture for seamless looping.

**Requirements for proper infinite repeat**:
- Image should be designed to tile seamlessly.
- Image should be same size or larger than viewport.
- Textures must start at (0, 0) and expand down/right.

#### scroll_offset
- Offsets where the infinite repeat canvas starts.
- Example: For 288x208 image, set to (-144, 0) or (144, 0) to start halfway.

#### repeat_times
- Adds extra repeats for when the image is too small (e.g. when camera zooms out).
- Value of 3 = one extra repeat behind and in front.
- Only needed when zoom levels make the base texture too small to cover the viewport.

### Fixing Common Issues

#### Texture too small for viewport
Options:
1. **Reduce viewport size**: Project Settings > Display > Window > Viewport Width/Height.
2. **Scale Parallax2D node**: All children scale with it.
3. **Scale child Sprite2D nodes**: Adjust repeat_size and region_rect to account for scale.
4. **Repeat the texture**: Set `texture_repeat` to `CanvasItem.TEXTURE_REPEAT_ENABLED`, enable `region_enabled`, set `region_rect` to a multiple of texture size.

#### Textures centered at (0,0) instead of top-left
The infinite repeat canvas starts at (0,0) and expands right/down. Centering textures at origin causes partial repeating. Always position textures so they start at (0,0).

### Split Screen Parallax
- Clone parallax nodes into each SubViewport.
- Use `visibility_layer` and `canvas_cull_mask` to isolate parallax per viewport:
  1. All parallax nodes: default visibility_layer of 1.
  2. SubViewport 1: canvas_cull_mask = layers 1 and 2.
  3. SubViewport 2: canvas_cull_mask = layers 1 and 3.
  4. Parallax parent in SubViewport 1: visibility_layer = 2.
  5. Parallax parent in SubViewport 2: visibility_layer = 3.

### Editor Preview
Prior to 4.3: use CanvasLayer with `follow_viewport_enabled` and scale individual layers.
Recommended addon: KoBeWi's "Parallax2D Preview" (provides multiple preview modes).

---

## 2D Movement Overview

All examples use **CharacterBody2D** with children **Sprite2D** and **CollisionShape2D**. Principles apply to Area2D, RigidBody2D as well.

### Input Setup
Open Project > Project Settings > Input Map tab. Add actions: `left`, `right`, `up`, `down`, `click`.

### 8-Way Movement

```gdscript
extends CharacterBody2D
@export var speed = 400
func get_input():
    var input_direction = Input.get_vector("left", "right", "up", "down")
    velocity = input_direction * speed
func _physics_process(delta):
    get_input()
    move_and_slide()
```

```csharp
using Godot;
public partial class Movement : CharacterBody2D
{
    [Export]
    public int Speed { get; set; } = 400;
    public void GetInput()
    {
        Vector2 inputDirection = Input.GetVector("left", "right", "up", "down");
        Velocity = inputDirection * Speed;
    }
    public override void _PhysicsProcess(double delta)
    {
        GetInput();
        MoveAndSlide();
    }
}
```

- `Input.get_vector()` checks four key events and returns a normalized direction vector.
- Multiply direction by speed for velocity.

### Rotation + Movement (Asteroids-Style)

```gdscript
extends CharacterBody2D
@export var speed = 400
@export var rotation_speed = 1.5
var rotation_direction = 0
func get_input():
    rotation_direction = Input.get_axis("left", "right")
    velocity = transform.x * Input.get_axis("down", "up") * speed
func _physics_process(delta):
    get_input()
    rotation += rotation_direction * rotation_speed * delta
    move_and_slide()
```

```csharp
using Godot;
public partial class Movement : CharacterBody2D
{
    [Export]
    public int Speed { get; set; } = 400;
    [Export]
    public float RotationSpeed { get; set; } = 1.5f;
    private float _rotationDirection;
    public void GetInput()
    {
        _rotationDirection = Input.GetAxis("left", "right");
        Velocity = Transform.X * Input.GetAxis("down", "up") * Speed;
    }
    public override void _PhysicsProcess(double delta)
    {
        GetInput();
        Rotation += _rotationDirection * RotationSpeed * (float)delta;
        MoveAndSlide();
    }
}
```

- Left/right rotates character; up/down moves forward/backward.
- `transform.x` is the body's forward direction vector.

### Rotation + Movement (Mouse)

```gdscript
extends CharacterBody2D
@export var speed = 400
func get_input():
    look_at(get_global_mouse_position())
    velocity = transform.x * Input.get_axis("down", "up") * speed
func _physics_process(delta):
    get_input()
    move_and_slide()
```

```csharp
using Godot;
public partial class Movement : CharacterBody2D
{
    [Export]
    public int Speed { get; set; } = 400;
    public void GetInput()
    {
        LookAt(GetGlobalMousePosition());
        Velocity = Transform.X * Input.GetAxis("down", "up") * Speed;
    }
    public override void _PhysicsProcess(double delta)
    {
        GetInput();
        MoveAndSlide();
    }
}
```

- `look_at()` points the player toward the mouse position.
- Equivalent manual calculation: `rotation = get_global_mouse_position().angle_to_point(position)`

### Click-and-Move

```gdscript
extends CharacterBody2D
@export var speed = 400
var target = position
func _input(event):
    if event.is_action_pressed(&"click"):
        target = get_global_mouse_position()
func _physics_process(delta):
    velocity = position.direction_to(target) * speed
    # look_at(target)
    if position.distance_to(target) > 10:
        move_and_slide()
```

```csharp
using Godot;
public partial class Movement : CharacterBody2D
{
    [Export]
    public int Speed { get; set; } = 400;
    private Vector2 _target;
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("click"))
        {
            _target = GetGlobalMousePosition();
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        Velocity = Position.DirectionTo(_target) * Speed;
        // LookAt(_target);
        if (Position.DistanceTo(_target) > 10)
        {
            MoveAndSlide();
        }
    }
}
```

- `distance_to()` check prevents jittering at the target position.
- Uncomment `look_at()` to face the movement direction.
- Can be used as basis for a "following" character by setting target to another object's position.

---

## TileSets

### Creating a TileSet

#### Using a Tilesheet
1. Create **TileMapLayer** node and create a new **TileSet** resource in the inspector.
2. Set tile shape: Square (default), Isometric, Half-Offset Square, or Hexagon.
3. Optionally adjust Tile Layout, Tile Offset Axis, Rendering > UV Clipping.
4. Set tile size (e.g. 64x64) to match tilesheet.
5. Open TileSet panel > drag tilesheet image onto panel > "Yes" to create tiles automatically.
6. Fully transparent parts will not generate tiles.
7. Use Eraser tool or right-click > Delete to remove unwanted tiles.

#### Atlas Properties
- **ID**: Unique identifier (used for sorting).
- **Name**: Human-readable name (e.g. "terrain", "decoration").
- **Margins**: Edge margins that should not be selectable (pixels).
- **Separation**: Separation between tiles (pixels). For tilesheets with guides.
- **Texture Region Size**: Size of each tile on atlas (usually matches TileMapLayer tile size).
- **Use Texture Padding**: 1-pixel transparent edge around each tile to prevent texture bleeding. Recommended to leave enabled.

#### Using Scene Collections
- Place actual scenes as tiles (any collection of nodes).
- Use cases: gameplay elements (shops), AudioStreamPlayer2D (ambient sounds), particle effects.
- Higher performance overhead (every scene instanced individually).
- Setup: TileSet editor > create "Scenes Collection" > add scene slot > load scene file.

### Merging Atlases
- Open atlas merging tool via "three vertical dots" menu.
- Select multiple atlases with Shift/Ctrl+click.
- "Merge" removes unmerged atlases; "Merge (Keep Original Atlases)" preserves them.
- Tile proxies automatically created during merge (mapping table for tile ID replacement).

### Physics Layers (Collision)
1. Select TileMapLayer > TileSet inspector > Physics Layers > Add Element.
2. In TileSet editor, select tile > Physics Layer section.
3. Press **F** to create default rectangle collision shape.
4. Polygon editing: create new polygon, edit existing, remove points. Right-click to remove point.
5. Supports triangle shapes (remove one corner from rectangle), complex custom shapes.

### Navigation Layers
Add in TileSet inspector > Navigation Layers > Add Element. Same polygon editing workflow as physics.

### Occlusion Layers
Add in TileSet inspector > Occlusion Layers > Add Element. Polygon editing in Rendering subsection of atlas inspector.

### Custom Data Layers
- Assign per-tile custom data (e.g. damage_per_second, destructible).
- All instances of placed tile share same custom data.
- Create variant with different data using alternative tiles.
- Setup: TileSet inspector > Custom Data Layers > Add Element.
- Reordering custom data layers does not break existing metadata.

### Terrain Sets (Autotiling)

**Terrain Set Modes**:
- **Match Corners and Sides**: Equivalent to Godot 3.x 3x3 bitmask.
- **Match Corners**: Equivalent to 2x2 bitmask.
- **Match Sides**: Equivalent to 3x3 minimal bitmask.

**Setup**:
1. TileMapLayer inspector > TileSet > Terrain Sets > Add Element.
2. Create terrains within the terrain set.
3. In TileSet editor Select mode, assign Terrain Set ID and Terrain ID to tiles.
4. Configure Terrain Peering Bits:
   - Peering bits determine tile placement based on neighbors.
   - -1 = empty space / no terrain.
   - All bits set to >= 0: tile appears only if all 8 neighbors use same terrain.
   - Top bits set to -1: tile appears when empty space is above.

### Assigning Properties to Multiple Tiles

#### Multiple Tile Selection
- Select mode > Shift+click or rectangle-drag to select multiple tiles.
- Edit properties in middle column inspector (only changed properties apply to all).

#### Tile Property Painting
- Configure a property in middle column > click/drag on tiles to apply.
- Especially useful for collision shapes.

### Alternative Tiles
- Same tile image, different configuration (rotated, flipped, modulated).
- Since Godot 4.2: rotate/flip any tile during placement without creating alternatives.
- Create: right-click base tile > "Create an Alternative Tile".
- Alternative tiles appear to the right of base tiles in TileSet editor.

**Alternative Tile Properties**:
- **Alternative ID**: Unique numerical identifier (changing breaks existing TileMaps).
- **Rendering > Flip H/V**: Horizontal/vertical flip.
- **Rendering > Transpose**: 90-degree counter-clockwise rotation + vertical flip.
  - 90 CW = Flip H + Transpose.
  - 180 CW = Flip H + Flip V.
  - 270 CW = Flip V + Transpose.
- **Rendering > Texture Origin**: Visual offset from base tile.
- **Rendering > Modulate**: Color multiplier.
- **Rendering > Material**: Custom blend mode or shaders.
- **Z Index**: Sorting order (higher = in front).
- **Y Sort Origin**: Vertical offset for Y-coordinate sorting (requires Y Sort Enabled on TileMapLayer).

**Note**: Alternative tiles do not inherit base tile properties. Set properties again manually.

---

## TileMaps (Using TileMapLayer)

### Specifying TileSet
- TileSet can be built into the TileMapLayer (for prototyping).
- **Recommended**: Save TileSet as external resource for reuse across multiple TileMapLayer nodes (click dropdown > Save).

### TileMapLayer Properties

#### Rendering
- **Y Sort Origin**: Vertical offset for Y-sorting per tile (pixels). Requires Y Sort Enabled.
- **X Draw Order Reversed**: Reverse tile draw order on X axis. Requires Y Sort Enabled.
- **Rendering Quadrant Size**: Group of tiles drawn together on single CanvasItem for optimization. Does not apply to Y-sorted layers.

#### Physics
- **Collision Enabled**: Enable/disable collision.
- **Use Kinematic Bodies**: When true, collision shapes instantiated as kinematic bodies.
- **Collision Visibility Mode**: Show/hide collision shapes. Default follows debug settings.

#### Navigation
- **Navigation Enabled**: Enable/disable navigation regions.
- **Navigation Visible**: Show/hide navigation meshes. Default follows debug settings.

**Tip**: TileMap built-in navigation has practical limitations. Consider baking to optimized navigation mesh using NavigationRegion2D or NavigationServer2D.

**Warning**: 2D navigation meshes cannot be layered/stacked. Stacking on same navigation map causes merge and logical errors.

### Multiple TileMapLayer Nodes
- Use multiple layers for organization (foreground/background).
- One tile per layer at a given location; overlap by using multiple layers.
- Reorder by drag-and-drop in Scene tab.
- Removing a layer removes all tiles on that layer.

### TileMap Editor

#### Opening
Select TileMapLayer node > open TileMap panel at bottom of editor.

#### Selecting Tiles
- Click tile in TileMap panel (bottom of editor).
- Hold left mouse to select multiple tiles (multi-tile painting).
- Hold Shift to append to selection.
- Non-contiguous selections leave empty space in painted pattern.
- Alternative tiles appear to right of base tiles.
- Scene tiles available from scenes collection.

### Painting Modes and Tools

#### Selection
- Click or rectangle-drag to select placed tiles (empty space cannot be selected).
- Shift to append, Ctrl to remove from selection.
- **Del**: Remove selected tiles.
- **Ctrl+C / Ctrl+V**: Copy and paste selections.
- Toggle temporarily in Paint mode with Ctrl.

#### Paint
- Left-click to place tiles; right-click to erase.
- **Shift**: Draw a line.
- **Ctrl+Shift**: Draw a rectangle.
- **Ctrl+click**: Pick existing tile (Picker).

#### Line
- Draw 1-tile-thick lines in any orientation.
- Right-click erases in a line.
- Toggle temporarily in Paint/Eraser mode with Shift.

#### Rectangle
- Draw axis-aligned rectangles.
- Right-click erases in rectangle.
- Toggle temporarily in Paint/Eraser mode with Ctrl+Shift.

#### Bucket Fill
- **Contiguous** (default): Replace matching tiles that touch the current selection (horizontal/vertical, not diagonal).
- **Non-contiguous**: Replace all matching tiles in entire TileMap.
- Right-click replaces matching tiles with empty.

#### Picker
- Ctrl+click to pick existing tile. Hold and drag for rectangle picking.
- Toggle temporarily in Paint mode with Ctrl.

#### Eraser
- Combines with any painting mode. Replaces tiles with empty on left-click.
- Toggle temporarily by right-clicking in any mode.

### Scattering and Randomization
- Enable randomization: random tile chosen from selected tiles when painting.
- Works with Paint, Line, Rectangle, Bucket Fill.
- **Scattering > 0**: Chance of placing no tile (for occasional detail like grass).
- Eraser mode ignores randomization/scattering.

### Patterns
- Save premade tile placements per TileMap.
- Create: Select mode > select tiles > Ctrl+C > click Patterns tab > Ctrl+V.
- Use: Click pattern in Patterns tab > switch to painting mode > left-click to place.
- Stored in TileSet resource (reusable across TileMapLayer nodes).

### Terrain Painting

Three painting modes:
1. **Connect**: Tiles connected to surrounding tiles on same TileMapLayer.
2. **Path**: Tiles connected to tiles in same stroke (until mouse release). Allows adjacent non-connected features.
3. **Tile-specific overrides**: Resolve conflicts or handle edge cases.

Any tile with at least one peering bit set to a terrain ID appears in the tile selection list.

### Handling Missing Tiles
- Placeholder displayed when referenced tiles removed from TileSet.
- Placeholders not visible at runtime; data persisted to disk.
- Re-adding tile with matching ID restores appearance.
- Placeholders may not be visible until selecting TileMapLayer and opening TileMap editor.
