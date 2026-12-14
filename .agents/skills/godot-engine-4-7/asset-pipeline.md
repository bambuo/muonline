# Godot 4.7 Asset Pipeline

## Import Process

### Importing Assets

Place assets (images, scenes, audio, fonts) in the project folder. Methods:
- Copy files manually with OS file manager
- Drag-and-drop resource files into the editor's FileSystem dock

Godot automatically imports files internally, storing imported resources in `res://.godot/imported/`. Access imported assets through `ResourceLoader` (not `FileAccess`, which breaks in exported projects).

### Import Configuration

Select a resource in the FileSystem dock to see import options in the Import dock. After adjusting parameters, click **Reimport**. Changes apply only to that specific asset.

Multiple assets can be reimported together with shared parameter changes using checkboxes next to each parameter.

### Files Generated

An `.import` file is created next to each source file (commit to version control). Additional files in `res://.godot/imported/` (do not commit).

### Changing Import Resource Type

Select different resource types in the Import dock:
- **Keep File (exported as is)**: Preserves file during export without import
- **Skip File (not exported)**: Ignores file during export

### Default Import Parameters

Change project-wide defaults via Import Defaults tab in Project Settings. Use Preset menu for predefined option sets.

### Ignoring Folders

Instruct Godot to ignore specific folders to prevent import, hide from FileSystem dock, and exclude from export.

---

## Importing Images

### Supported Formats

**Raster**: BMP, DDS, KTX, OpenEXR (.exr), Radiance HDR (.hdr), JPEG, PNG, TGA, WebP

**Vector**: SVG (rasterized at import-time using ThorVG library; can import as DPITexture for runtime rasterization)

### Import Types

- **Texture2D** (default): For 2D/3D surface display
- **BitMap**: 1-bit monochrome for click masks
- **Cubemap/CubemapArray**: For environment mapping and custom shaders
- **DPITexture**: SVG only; re-rasterizes at different scales for oversampling
- **Image**: Raw pixel access, not directly displayable
- **Texture2DArray/Texture3D**: For custom shaders, volumetric fog, particle attractors
- **TextureAtlas**: Reduces memory for animated 2D sprites
- **Font Data**: Bitmap font import

### Compression Modes

| Mode | Disk Size | Memory | Quality | Use Case |
|---|---|---|---|---|
| Lossless | Small | Large | Perfect | 2D assets, pixel art |
| Lossy | Very small | Large | Slight loss | Large 2D assets |
| VRAM Compressed | Small | Small | Moderate loss | 3D assets (default for 3D) |
| VRAM Uncompressed | Large | Large | Perfect | Formats that can't be compressed |
| Basis Universal | Very small | Small | Moderate loss | Cross-platform VRAM compression |

### Key Options

- **Mipmaps > Generate**: Enable for 3D textures; prevents graininess at distance. Increases memory by ~33%.
- **Compress > Normal Map**: Use RGTC compression for normal maps (better quality at same memory)
- **Compress > High Quality**: BPTC (desktop) / ASTC (mobile) for higher quality VRAM compression
- **Detect 3D**: Automatically enables mipmaps and VRAM compression when texture used in 3D
- **Process > Fix Alpha Border**: Fixes outline artifacts at transparent-opaque transitions
- **Process > Size Limit**: Limit max texture dimension (useful for mobile/web)

---

## Importing Audio Samples

### Supported Formats

| Format | Compression | CPU Usage | Best For |
|---|---|---|---|
| WAV | None/IMA ADPCM/Quite OK Audio | Very low | Short, repetitive sound effects |
| Ogg Vorbis | Strong lossy | Higher | Music, speech, long sounds |
| MP3 | Moderate lossy | Medium | Mobile/web with CPU constraints |

### WAV Import Options

- **Force > 8 Bit**: Reduces quality significantly; generally not recommended
- **Force > Mono**: Merges stereo to mono, halves file size
- **Force > Max Rate**: Limits sample rate to reduce file size
- **Edit > Trim**: Removes silence at beginning/end (below -50 dB)
- **Edit > Normalize**: Normalizes peak volume to 0 dB
- **Edit > Loop Mode**: Detect from WAV, Disabled, Forward, Ping-Pong, Backward
- **Compress > Mode**: PCM (Uncompressed), IMA ADPCM, or Quite OK Audio (default)

### Ogg Vorbis / MP3 Import Options

- **Loop**: Enable looping
- **Loop Offset**: Where to restart after reaching end (seconds)
- **BPM / Beat Count / Bar Beats**: For interactive music functionality

### Best Practices

- Use real-time audio effects (reverb, etc.) instead of baking them into audio files
- Voices can often be 22 kHz mono without noticeable quality loss
- No audible benefit to 24-bit or >48 kHz sample rates in games

---

## Importing Translations

Supported formats:
- **CSV**: Most spreadsheet editors can export this format. See Localization using spreadsheets.
- **gettext PO files**: More powerful format. See Localization using gettext.

Use unique IDs for strings (not source language text) for maintainability when working with many languages simultaneously.

---

## Importing 3D Scenes

### Available 3D Formats

| Format | Notes |
|---|---|
| **glTF 2.0** (recommended) | Text (.gltf) and binary (.glb). Best supported format. |
| **.blend** (Blender) | Requires Blender installed. Transparent glTF export. |
| **DAE** (COLLADA) | Older format, supported but not recommended for animations |
| **OBJ** (Wavefront) | Very limited (no pivots, skeletons, animations, UV2, PBR) |
| **FBX** | Via ufbx library (default in 4.3+) or FBX2glTF (legacy) |

### glTF Export from Blender

- **glTF binary (.glb)**: Smallest, includes mesh and textures
- **glTF text + binary (.gltf + .bin + textures)**: Good for version control
- Enable "Export Deformation Bones Only" if model has blend shapes
- Enable Backface Culling in Blender materials for better Godot performance

### Direct .blend Import

Requires Blender 3.0+ (3.5+ recommended). Configure path in Editor Settings (Filesystem > Import > Blender > Blender Path). The import converts to glTF transparently.

### FBX Import

Default method since Godot 4.3: ufbx (handles FBX natively). Legacy method: FBX2glTF (external converter, not recommended unless specific reason).

### Model Export Considerations

- Godot uses right-handed, Y-up coordinate system with -Z as camera forward
- Assets face +Z (opposite of camera); use `use_model_front` with `look_at`
- Triangulate meshes before export (add Triangulate modifier in Blender)
- Apply object transforms before export
- Reset skeleton to T-pose/rest pose before export
- Design lighting in Godot editor rather than importing from 3D software

---

## Node Type Customization Using Name Suffixes

Add suffixes to object names in 3D modeling software for automatic processing on import. Suffixes work with `-`, `$`, and `_` prefixes and are case-insensitive.

| Suffix | Effect |
|---|---|
| `-noimp` | Remove node/animation on import |
| `-col` | Add triangle mesh collision (StaticBody3D child) |
| `-convcol` | Add convex collision shape |
| `-colonly` | Replace mesh with StaticBody3D collision |
| `-convcolonly` | Replace mesh with convex decomposition collision |
| `-occ` | Create Occluder3D alongside mesh |
| `-occonly` | Replace mesh with Occluder3D |
| `-navmesh` | Convert mesh to navigation mesh |
| `-vehicle` | Import as VehicleBody3D child |
| `-wheel` | Import as VehicleWheel3D child |
| `-rigid` | Import as RigidBody3D |
| `-loop` / `-cycle` | Set animation loop flag |
| `-alpha` | Set material transparency to ALPHA mode |
| `-vcol` | Enable vertex color on material |

Disable with `nodes/use_node_type_suffixes = false` or `nodes/use_name_suffixes = false` in import options.

---

## Import Configuration

### Import Dock Options

- **Root Type/Name**: Node type and name for root node
- **Apply Root Scale**: Apply scale to meshes directly vs. root node
- **Meshes > Generate LODs**: Auto-generate level-of-detail variants
- **Meshes > Create Shadow Meshes**: Optimize shadow rendering by welding vertices
- **Meshes > Light Baking**: Configure GI mode (Static/Static Lightmaps)
- **Animation > Import/FPS/Trimming**: Control animation import behavior
- **Import Script > Path**: Post-import script for custom processing

### Import Script

```gdscript
@tool
extends EditorScenePostImport

func _post_import(scene):
    iterate(scene)
    return scene

func iterate(node):
    if node != null:
        node.name = "modified_" + node.name
        for child in node.get_children():
            iterate(child)
```

### Animation Libraries

Import only animations from glTF by changing import mode to "Animation Library" in Import dock. Useful for sharing animations across multiple characters.

### Scene Inheritance

Open an imported scene to create an inherited scene. Allows adding nodes and modifying properties without losing changes on reimport. Cannot remove base scene nodes or edit subresources inline.

---

## Advanced Import Settings

Access via double-clicking a 3D scene or clicking "Advanced..." in Import dock.

### Per-Node Options

- **Skip Import**: Exclude node from imported scene
- **Generate > Physics**: Create PhysicsBody3D with collision shapes (Static/Dynamic/Area)
- **Generate > NavMesh**: Create NavigationRegion3D (Mesh+NavMesh or NavMesh Only)
- **Generate > Occluder**: Create OccluderInstance3D (Mesh+Occluder or Occluder Only)
- **Physics > Shape Type**: Trimesh (static only), primitive shapes, or convex decomposition

### Per-Mesh Options

- **Save to File**: Export mesh as separate .res file
- **Generate > Shadow Meshes/Lightmap UV/LODs**: Per-mesh overrides for scene-wide settings

### Material Extraction

Use Actions > Extract Materials to save materials as external .tres files for customization in Godot editor. Extracted materials persist across reimports.

---

## Retargeting 3D Skeletons

### Purpose

Share animations between different skeletal models by unifying bone names and rest poses.

### BoneMap Setup

1. Select Skeleton3D in Advanced Import Settings
2. Set BoneMap with SkeletonProfile (use SkeletonProfileHumanoid preset for humanoid models)
3. Auto-mapping uses pattern matching on bone names (use common English names)

### Key Options

- **Remove Tracks > Except Bone Transform**: Remove non-bone tracks (for shared AnimationLibraries)
- **Remove Tracks > Unimportant Positions**: Remove Position tracks except root/hips
- **Remove Tracks > Unmapped Bones**: Remove tracks for bones not in BoneMap
- **Bone Renamer > Rename Bones**: Rename mapped bones to match profile
- **Rest Fixer > Overwrite Axis**: Unify Bone Rests to match reference poses (most important for animation sharing)
- **Rest Fixer > Fix Silhouette**: Match model silhouette to reference (enable for A-pose models)
- **Rest Fixer > Normalize Position Tracks**: Normalize based on scale_base_bone height for consistent stride

### Reference Pose Rules (SkeletonProfileHumanoid)

- T-pose facing +Z in right-handed Y-up coordinates
- No Transform on Node
- +Y axis from parent to child joint
- +X rotation bends like muscle contraction

---

## Exporting 3D Scenes

Export scenes as glTF 2.0 via Scene > Export As > glTF 2.0 Scene. Supports binary (.glb) and text+binary formats.

**Limitations:**
- No particle export
- No ShaderMaterial export
- No 2D scene support

Requires Blender 2.83+ for reimporting Godot-exported glTF files.

---

## Blender ESCN Exporter

The Godot Blender Exporter plugin is not maintained for Godot 4.x. Use glTF 2.0, .blend direct import, or FBX formats instead.
